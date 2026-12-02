// Ported from Inform 7, inter/final-module: Chapter 4/Final Inform 6.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>The state an Inform 6 generation keeps while it works (upstream's <c>I6_generation_data</c>).</summary>
public sealed class I6GenerationData
{
    public int DiscretionaryAttributeSlotsUsed;
    public int TotalAttributeSlotsUsed;
    public bool ValueRangesNeeded;
    public bool ValuePropertyHoldersNeeded;
    public bool DebugAttributeSeen;
    public int SubterfugeCount;
    public bool WriteOrigSourceDirectives = true;
}

/// <summary>
/// The generator which produces Inform 6 source code, using the Vanilla algorithm
/// (upstream's <c>I6Target::</c>).
/// </summary>
public static class I6Target
{
    // The segments of the output, numbered as upstream's enumeration numbers them
    public const int ICLDirectivesI7cgs = 1;
    public const int CompilerVersioningMatterI7cgs = 2;
    public const int AttributesI7cgs = 3;
    public const int PropertiesI7cgs = 4;
    public const int GlobalVariablesI7cgs = 5;
    public const int GlobalVariablesArrayI7cgs = 6;
    public const int ConstantsI7cgs = 7;
    public const int FakeActionsI7cgs = 8;
    public const int ArraysI7cgs = 9;
    public const int ClassesI7cgs = 10;
    public const int ObjectsI7cgs = 11;
    public const int PropertyStubsI7cgs = 12;
    public const int FunctionsI7cgs = 13;
    public const int CommandGrammarI7cgs = 14;

    private static readonly int[] I6TargetSegments =
    [
        ICLDirectivesI7cgs,
        CompilerVersioningMatterI7cgs,
        AttributesI7cgs,
        PropertiesI7cgs,
        GlobalVariablesI7cgs,
        GlobalVariablesArrayI7cgs,
        ConstantsI7cgs,
        FakeActionsI7cgs,
        ArraysI7cgs,
        ClassesI7cgs,
        ObjectsI7cgs,
        PropertyStubsI7cgs,
        FunctionsI7cgs,
        CommandGrammarI7cgs,
        -1,
    ];

    /// <summary>
    /// The source position upstream writes, with <c>__FILE__</c> and <c>__LINE__</c>,
    /// into the <c>#OrigSource</c> directive before the replacement <c>OC__Cl</c>:
    /// recorded here as data, since it reaches the output.
    /// </summary>
    public const string VeneerOrigSourceFile = "inter/final-module/Chapter 4/Final Inform 6.w";
    public const int VeneerOrigSourceLine = 171;

    public static void CreateGenerator(FinalModule m)
    {
        var inform6Generator = Generators.New(m, "inform6");
        inform6Generator.BeginGeneration = BeginGeneration;
        inform6Generator.MangleIdentifier = Mangle;
        inform6Generator.OfferPragma = OfferPragma;
        inform6Generator.EndGeneration = EndGeneration;

        I6TargetCode.CreateGenerator(inform6Generator);
        I6TargetObjects.CreateGenerator(inform6Generator);
        I6TargetConstants.CreateGenerator(inform6Generator);
        I6TargetVariables.CreateGenerator(inform6Generator);
    }

    /// <summary>Upstream's <c>I6_GEN_DATA</c>.</summary>
    internal static I6GenerationData Data(CodeGeneration gen) => (I6GenerationData)gen.GeneratorPrivateData!;

    /// <summary>Returns false, so that the Vanilla algorithm manages the process.</summary>
    public static bool BeginGeneration(CodeGenerator gtr, CodeGeneration gen)
    {
        var f = gen.Module.Foundation;
        var omitUr = true;
        CodeGen.CreateSegments(gen, new I6GenerationData(), I6TargetSegments);

        // Parse the Inform compilation options
        foreach (var opt in TargetVMs.OptionList(gen.ForVM))
        {
            if (Str.EqInsensitive(opt, Str.Literal("omit-unused-routines"))) omitUr = true;
            else if (Str.EqInsensitive(opt, Str.Literal("no-omit-unused-routines"))) omitUr = false;
            else if (Str.EqInsensitive(opt, Str.Literal("orig-source-directives")))
                Data(gen).WriteOrigSourceDirectives = true;
            else if (Str.EqInsensitive(opt, Str.Literal("no-orig-source-directives")))
                Data(gen).WriteOrigSourceDirectives = false;
            else if (gen.Module.FatalProblem is { } fatal)
                fatal("Unknown compilation format option");
            else
                f.Errors.Fatal("Unknown compilation format option");
        }

        // Compile some I6 oddities
        {
            var saved = CodeGen.Select(gen, CompilerVersioningMatterI7cgs);
            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "#ifndef VN_1642;\n");
            f.WriteTo(OUT, "#message fatalerror \"Inform 7 generates code requiring Inform 6.42 or later\";\n");
            f.WriteTo(OUT, "#endif;\n");
            f.WriteTo(OUT, "Constant Grammar__Version 2;\n");
            f.WriteTo(OUT, "Global debug_flag;\n");
            f.WriteTo(OUT, "Global or_tmp_var;\n");
            CodeGen.Deselect(gen, saved);
            saved = CodeGen.Select(gen, ICLDirectivesI7cgs);
            OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "!%% -Cus\n");
            f.WriteTo(OUT, "!%% $ZCODE_LESS_DICT_DATA=1\n");
            f.WriteTo(OUT, "!%% $LONG_DICT_FLAG_BUG=0\n");
            f.WriteTo(OUT, "!%% $DICT_IMPLICIT_SINGULAR=1\n");
            f.WriteTo(OUT, "!%% $DICT_TRUNCATE_FLAG=1\n");
            if (omitUr) f.WriteTo(OUT, "!%% $OMIT_UNUSED_ROUTINES=1\n");
            if (!TargetVMs.Is16Bit(gen.ForVM))
                f.WriteTo(OUT, "!%% $DICT_CHAR_SIZE=4\n");
            CodeGen.Deselect(gen, saved);
        }

        // Compile some veneer replacement code: a better OC__Cl for the Z-machine
        {
            var saved = CodeGen.Select(gen, FunctionsI7cgs);
            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "#Ifdef TARGET_ZCODE;\n");
            if (Data(gen).WriteOrigSourceDirectives)
                f.WriteTo(OUT, "#OrigSource \"%s\" %d;\n", VeneerOrigSourceFile, VeneerOrigSourceLine);
            f.WriteTo(OUT, "Global max_z_object;\n");
            f.WriteTo(OUT, "#Ifdef Z__Region;\n");
            f.WriteTo(OUT, "[ OC__Cl obj cla j a n objflag;\n");
            Streams.Indent(OUT);
            f.WriteTo(OUT, "@jl obj 1 ?NotObj;\n");
            f.WriteTo(OUT, "@jg obj max_z_object ?NotObj;\n");
            f.WriteTo(OUT, "@inc objflag;\n");
            f.WriteTo(OUT, "#Ifdef K1_room;\n");
            f.WriteTo(OUT, "@je cla K1_room ?~NotRoom;\n");
            f.WriteTo(OUT, "@test_attr obj mark_as_room ?rtrue;\n");
            f.WriteTo(OUT, "@rfalse;\n");
            f.WriteTo(OUT, ".NotRoom;\n");
            f.WriteTo(OUT, "#Endif;\n");
            f.WriteTo(OUT, "#Ifdef K2_thing;\n");
            f.WriteTo(OUT, "@je cla K2_thing ?~NotObj;\n");
            f.WriteTo(OUT, "@test_attr obj mark_as_thing ?rtrue;\n");
            f.WriteTo(OUT, "@rfalse;\n");
            f.WriteTo(OUT, "#Endif;\n");
            f.WriteTo(OUT, ".NotObj;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, "@je cla Object Class ?ObjOrClass;\n");
            f.WriteTo(OUT, "@je cla Routine String ?RoutOrStr;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, "@jin cla 1 ?~Mistake;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, "@jz objflag ?rfalse;\n");
            f.WriteTo(OUT, "@get_prop_addr obj 2 -> a;\n");
            f.WriteTo(OUT, "@jz a ?rfalse;\n");
            f.WriteTo(OUT, "@get_prop_len a -> n;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, "@div n 2 -> n;\n");
            f.WriteTo(OUT, ".Loop;\n");
            f.WriteTo(OUT, "@loadw a j -> sp;\n");
            f.WriteTo(OUT, "@je sp cla ?rtrue;\n");
            f.WriteTo(OUT, "@inc j;\n");
            f.WriteTo(OUT, "@jl j n ?Loop;\n");
            f.WriteTo(OUT, "@rfalse;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, ".ObjOrClass;\n");
            f.WriteTo(OUT, "@jz objflag ?rfalse;\n");
            f.WriteTo(OUT, "@je cla Object ?JustObj;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, "! So now cla is Class\n");
            f.WriteTo(OUT, "@jg obj String ?~rtrue;\n");
            f.WriteTo(OUT, "@jin obj Class ?rtrue;\n");
            f.WriteTo(OUT, "@rfalse;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, ".JustObj;\n");
            f.WriteTo(OUT, "! So now cla is Object\n");
            f.WriteTo(OUT, "@jg obj String ?~rfalse;\n");
            f.WriteTo(OUT, "@jin obj Class ?rfalse;\n");
            f.WriteTo(OUT, "@rtrue;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, ".RoutOrStr;\n");
            f.WriteTo(OUT, "@jz objflag ?~rfalse;\n");
            f.WriteTo(OUT, "@call_2s Z__Region obj -> sp;\n");
            f.WriteTo(OUT, "@inc sp;\n");
            f.WriteTo(OUT, "@je sp cla ?rtrue;\n");
            f.WriteTo(OUT, "@rfalse;\n");
            f.WriteTo(OUT, "\n");
            f.WriteTo(OUT, ".Mistake;\n");
            f.WriteTo(OUT, "RT__Err(\"apply 'ofclass' for\", cla, -1);\n");
            f.WriteTo(OUT, "rfalse;\n");
            Streams.Outdent(OUT);
            f.WriteTo(OUT, "];\n");
            f.WriteTo(OUT, "#Endif;\n");
            if (Data(gen).WriteOrigSourceDirectives)
                f.WriteTo(OUT, "#OrigSource;\n");
            f.WriteTo(OUT, "#Endif;\n");
            CodeGen.Deselect(gen, saved);
        }
        return false;
    }

    /// <summary>
    /// Pragmas tagged <c>Inform6</c> are written as ICL directives, which Inform 6 reads
    /// from the lines beginning <c>!%</c> at the top of the file.
    /// </summary>
    public static void OfferPragma(CodeGenerator gtr, CodeGeneration gen, InterTreeNode P, TextStream? tag,
        TextStream? content)
    {
        if (Str.Eq(tag, Str.Literal("Inform6")))
        {
            var saved = CodeGen.Select(gen, ICLDirectivesI7cgs);
            var OUT = CodeGen.Current(gen);
            gen.Module.Foundation.WriteTo(OUT, "!%% %S\n", content);
            CodeGen.Deselect(gen, saved);
        }
    }

    /// <summary>Names are not mangled: all Inter identifiers are used as they are.</summary>
    public static void Mangle(CodeGenerator gtr, TextStream? OUT, TextStream? identifier) =>
        gtr.Module.Foundation.WriteTo(OUT, "%S", identifier);

    public static bool EndGeneration(CodeGenerator gtr, CodeGeneration gen)
    {
        if (gen.DefinesRandom)
        {
            var saved = CodeGen.Select(gen, CompilerVersioningMatterI7cgs);
            var OUT = CodeGen.Current(gen);
            gen.Module.Foundation.WriteTo(OUT, "Replace random;\n");
            CodeGen.Deselect(gen, saved);
        }
        I6TargetObjects.EndGeneration(gtr, gen);
        I6TargetCode.EndGeneration(gtr, gen);
        return false;
    }
}
