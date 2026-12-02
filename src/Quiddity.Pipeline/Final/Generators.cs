// Ported from Inform 7, inter/final-module: Chapter 2/Code Generators.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;
using Quiddity.Arch;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// A code generator (upstream's <c>code_generator</c>): a target into which Inter can
/// be converted. Upstream's method set becomes one nullable delegate property per
/// method ID, set with <c>gtr.X = f</c> where upstream writes
/// <c>METHOD_ADD(gtr, X_MTID, f)</c>; no generator upstream adds two methods of one
/// kind. Every delegate receives the generator first, as upstream's methods do. A
/// method a generator does not provide does nothing, and an integer-valued one then
/// returns 0 (upstream's <c>INT_METHOD_CALL</c> starts from <c>FALSE</c>).
/// </summary>
/// <remarks>
/// Upstream's <c>segmentation_pos *saved</c> parameters, which may be null, are
/// <see cref="StrongBox{T}"/>s: a generator sets <c>saved.Value</c> where upstream
/// writes <c>*saved = ...</c>, and Vanilla passes null where upstream passes NULL.
/// </remarks>
public sealed class CodeGenerator : Allocated
{
    public TextStream GeneratorName { get; internal set; } = null!;

    /// <summary>The final module this generator belongs to.</summary>
    public FinalModule Module { get; internal set; } = null!;

    /// <summary><c>BEGIN_GENERATION_MTID</c>: return true if the generation is then complete.</summary>
    public Func<CodeGenerator, CodeGeneration, bool>? BeginGeneration { get; set; }

    /// <summary><c>END_GENERATION_MTID</c>: return true if the generator has written its own output.</summary>
    public Func<CodeGenerator, CodeGeneration, bool>? EndGeneration { get; set; }

    /// <summary><c>OFFER_PRAGMA_MTID</c>: (gen, P, tag, content).</summary>
    public Action<CodeGenerator, CodeGeneration, InterTreeNode, TextStream?, TextStream?>? OfferPragma { get; set; }

    /// <summary><c>PREDECLARE_FUNCTION_MTID</c>.</summary>
    public Action<CodeGenerator, CodeGeneration, VanillaFunction>? PredeclareFunction { get; set; }

    /// <summary><c>NEW_ACTION_MTID</c>: (gen, name, true action?, N).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream, bool, int>? NewAction { get; set; }

    /// <summary><c>PSEUDO_OBJECT_MTID</c>: (gen, object name).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?>? PseudoObject { get; set; }

    /// <summary><c>DECLARE_FUNCTION_MTID</c>.</summary>
    public Action<CodeGenerator, CodeGeneration, VanillaFunction>? DeclareFunction { get; set; }

    /// <summary>
    /// <c>BEGIN_ARRAY_MTID</c>: (gen, array name, array symbol or null, node or null,
    /// format, zero count, saved). Return true if the entries should then be given.
    /// </summary>
    public Func<CodeGenerator, CodeGeneration, TextStream?, InterSymbol?, InterTreeNode?, int, int,
        StrongBox<SegmentationPos>?, bool>? BeginArray
    { get; set; }

    /// <summary><c>ARRAY_ENTRY_MTID</c>: (gen, entry, format).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?, int>? ArrayEntry { get; set; }

    /// <summary><c>ARRAY_ENTRIES_MTID</c>: (gen, how many, format). Upstream never calls it.</summary>
    public Action<CodeGenerator, CodeGeneration, int, int>? ArrayEntries { get; set; }

    /// <summary><c>END_ARRAY_MTID</c>: (gen, format, zero count, saved).</summary>
    public Action<CodeGenerator, CodeGeneration, int, int, StrongBox<SegmentationPos>?>? EndArray { get; set; }

    /// <summary><c>DECLARE_CONSTANT_MTID</c>: (gen, constant, form, value).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, int, TextStream?>? DeclareConstant { get; set; }

    /// <summary><c>WORD_TO_BYTE_MTID</c>: (gen, to write, value, byte number).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?, TextStream?, int>? WordToByte { get; set; }

    /// <summary><c>PLACE_LABEL_MTID</c>: (gen, label name).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?>? PlaceLabel { get; set; }

    /// <summary><c>EVALUATE_LABEL_MTID</c>: (gen, label name).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?>? EvaluateLabel { get; set; }

    /// <summary><c>PLACE_PROVENANCE_MTID</c>: (gen, source location).</summary>
    public Action<CodeGenerator, CodeGeneration, TextProvenance>? PlaceProvenance { get; set; }

    /// <summary><c>INVOKE_PRIMITIVE_MTID</c>: (gen, primitive, P, void context?).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, InterTreeNode, bool>? InvokePrimitive { get; set; }

    /// <summary><c>INVOKE_FUNCTION_MTID</c>: (gen, P, function, void context?).</summary>
    public Action<CodeGenerator, CodeGeneration, InterTreeNode, VanillaFunction, bool>? InvokeFunction { get; set; }

    /// <summary>
    /// <c>INVOKE_OPCODE_MTID</c>: (gen, opcode, operand count, operands, label or null,
    /// label sense: 1, 0, or 2 for not applicable).
    /// </summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?, int, InterTreeNode[], InterTreeNode?, int>? InvokeOpcode { get; set; }

    /// <summary><c>ASSEMBLY_MARKER_MTID</c>: (gen, marker).</summary>
    public Action<CodeGenerator, CodeGeneration, uint>? AssemblyMarker { get; set; }

    /// <summary><c>MANGLE_IDENTIFIER_MTID</c>: (OUT, identifier); upstream passes no generation.</summary>
    public Action<CodeGenerator, TextStream?, TextStream?>? MangleIdentifier { get; set; }

    /// <summary><c>DECLARE_PROPERTY_MTID</c>: (gen, property, all forms of it).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, List<InterSymbol>>? DeclareProperty { get; set; }

    /// <summary><c>PREPARE_VARIABLE_MTID</c>: (gen, P, variable, k).</summary>
    public Func<CodeGenerator, CodeGeneration, InterTreeNode, InterSymbol, int, int>? PrepareVariable { get; set; }

    /// <summary><c>DECLARE_VARIABLE_MTID</c>: (gen, P, variable, k, of).</summary>
    public Func<CodeGenerator, CodeGeneration, InterTreeNode, InterSymbol, int, int, int>? DeclareVariable { get; set; }

    /// <summary><c>DECLARE_VARIABLES_MTID</c>: (gen, the global variables).</summary>
    public Action<CodeGenerator, CodeGeneration, List<InterSymbol>>? DeclareVariables { get; set; }

    /// <summary><c>EVALUATE_VARIABLE_MTID</c>: (gen, variable, as reference?).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, bool>? EvaluateVariable { get; set; }

    /// <summary><c>DECLARE_KIND_MTID</c>: (gen, kind, saved).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, StrongBox<SegmentationPos>?>? DeclareKind { get; set; }

    /// <summary><c>END_KIND_MTID</c>: (gen, kind, saved).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, SegmentationPos>? EndKind { get; set; }

    /// <summary><c>DECLARE_INSTANCE_MTID</c>: (gen, instance, kind, enumeration, saved).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, InterSymbol?, int, StrongBox<SegmentationPos>?>? DeclareInstance { get; set; }

    /// <summary><c>END_INSTANCE_MTID</c>: (gen, instance, kind, saved).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, InterSymbol?, SegmentationPos>? EndInstance { get; set; }

    /// <summary><c>ASSIGN_PROPERTY_MTID</c>: (gen, property, value, X).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol?, InterPair, InterTreeNode>? AssignProperty { get; set; }

    /// <summary><c>ASSIGN_PROPERTIES_MTID</c>: (gen, kind, property, array).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol, InterSymbol, TextStream>? AssignProperties { get; set; }

    /// <summary><c>COMPILE_DICTIONARY_WORD_MTID</c>: (gen, word, pluralise?).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?, bool>? CompileDictionaryWord { get; set; }

    /// <summary><c>COMPILE_LITERAL_NUMBER_MTID</c>: (gen, value, hex mode?).</summary>
    public Action<CodeGenerator, CodeGeneration, uint, bool>? CompileLiteralNumber { get; set; }

    /// <summary><c>COMPILE_LITERAL_REAL_MTID</c>: (gen, textual form).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?>? CompileLiteralReal { get; set; }

    /// <summary><c>COMPILE_LITERAL_SYMBOL_MTID</c>: (gen, symbol).</summary>
    public Action<CodeGenerator, CodeGeneration, InterSymbol>? CompileLiteralSymbol { get; set; }

    /// <summary><c>COMPILE_LITERAL_TEXT_MTID</c>: (gen, text, escape mode?).</summary>
    public Action<CodeGenerator, CodeGeneration, TextStream?, bool>? CompileLiteralText { get; set; }
}

/// <summary>Creating and calling code generators (upstream's <c>Generators::</c>).</summary>
public static class Generators
{
    // Array formats
    public const int WordArrayFormat = 1;
    public const int ByteArrayFormat = 2;
    public const int TableArrayFormat = 3;
    public const int BufferArrayFormat = 4;

    // Forms of constant declaration
    public const int DataGdcform = 1;
    public const int ComputedGdcform = 2;
    public const int LiteralTextGdcform = 3;
    public const int RawGdcform = 4;
    public const int MangledGdcform = 5;

    public static CodeGenerator New(FinalModule m, string name)
    {
        var generator = m.Foundation.Memory.Create<CodeGenerator>();
        generator.GeneratorName = Str.NewFromWideString(name);
        generator.Module = m;
        return generator;
    }

    /// <summary>
    /// Finds a generator by name, case-insensitively. Generators tied to target VMs
    /// have the names of the VMs' families.
    /// </summary>
    public static CodeGenerator? Find(FinalModule m, TextStream? name)
    {
        MakeAll(m);
        foreach (var generator in m.Foundation.Memory.LoopOver<CodeGenerator>())
            if (Str.EqInsensitive(generator.GeneratorName, name))
                return generator;
        return null;
    }

    public static CodeGenerator? FindFor(FinalModule m, TargetVM? VM) => Find(m, TargetVMs.Family(VM));

    public static void MakeAll(FinalModule m)
    {
        if (m.GeneratorsHaveBeenMade) return;
        m.GeneratorsHaveBeenMade = true;
        TextualTarget.CreateGenerator(m);
        BinaryTarget.CreateGenerator(m);
        InvTarget.CreateGenerator(m);
        I6Target.CreateGenerator(m);
        CTarget.CreateGenerator(m);
    }

    /// <summary>
    /// Carries out a generation: the generator's <c>BEGIN_GENERATION</c> method, then
    /// unless that completes the job, the Vanilla algorithm, <c>END_GENERATION</c>, and
    /// the writing of the segments.
    /// </summary>
    public static void Go(CodeGeneration gen)
    {
        CodeGen.ClearAllTransients(gen.From);
        var rv = gen.Generator.BeginGeneration?.Invoke(gen.Generator, gen) ?? false;
        if (rv) return;
        Vanilla.Go(gen);
        rv = gen.Generator.EndGeneration?.Invoke(gen.Generator, gen) ?? false;
        if (rv) return;
        CodeGen.WriteSegments(gen.ToStream, gen);
    }

    // ------------------------------------------------------------------------
    // Methods called by Vanilla

    public static void OfferPragma(CodeGeneration gen, InterTreeNode P, TextStream? tag, TextStream? content) =>
        gen.Generator.OfferPragma?.Invoke(gen.Generator, gen, P, tag, content);

    public static void PredeclareFunction(CodeGeneration gen, VanillaFunction vf) =>
        gen.Generator.PredeclareFunction?.Invoke(gen.Generator, gen, vf);

    public static void NewAction(CodeGeneration gen, TextStream name, bool trueAction, int N) =>
        gen.Generator.NewAction?.Invoke(gen.Generator, gen, name, trueAction, N);

    public static void PseudoObject(CodeGeneration gen, TextStream? objName) =>
        gen.Generator.PseudoObject?.Invoke(gen.Generator, gen, objName);

    public static void DeclareFunction(CodeGeneration gen, VanillaFunction vf) =>
        gen.Generator.DeclareFunction?.Invoke(gen.Generator, gen, vf);

    public static bool BeginArray(CodeGeneration gen, TextStream? constName, InterSymbol? arrayS, InterTreeNode? P,
        int format, int zeroCount, StrongBox<SegmentationPos>? saved) =>
        gen.Generator.BeginArray?.Invoke(gen.Generator, gen, constName, arrayS, P, format, zeroCount, saved) ?? false;

    public static void ArrayEntry(CodeGeneration gen, TextStream? entry, int format) =>
        gen.Generator.ArrayEntry?.Invoke(gen.Generator, gen, entry, format);

    public static void MangledArrayEntry(CodeGeneration gen, TextStream? entry, int format)
    {
        var mangled = Str.New();
        Mangle(gen, mangled, entry);
        gen.Generator.ArrayEntry?.Invoke(gen.Generator, gen, mangled, format);
    }

    public static void SymbolArrayEntry(CodeGeneration gen, InterSymbol? entry, int format) =>
        MangledArrayEntry(gen, InterSymbol.Trans(entry), format);

    public static void EndArray(CodeGeneration gen, int format, int zeroCount, StrongBox<SegmentationPos>? saved) =>
        gen.Generator.EndArray?.Invoke(gen.Generator, gen, format, zeroCount, saved);

    public static void DeclareConstant(CodeGeneration gen, InterSymbol constS, int form, TextStream? val) =>
        gen.Generator.DeclareConstant?.Invoke(gen.Generator, gen, constS, form, val);

    public static void WordToByte(CodeGeneration gen, TextStream? toWrite, TextStream? val, int b) =>
        gen.Generator.WordToByte?.Invoke(gen.Generator, gen, toWrite, val, b);

    public static void PlaceLabel(CodeGeneration gen, TextStream? labelName) =>
        gen.Generator.PlaceLabel?.Invoke(gen.Generator, gen, labelName);

    public static void EvaluateLabel(CodeGeneration gen, TextStream? labelName) =>
        gen.Generator.EvaluateLabel?.Invoke(gen.Generator, gen, labelName);

    public static void PlaceProvenance(CodeGeneration gen, TextProvenance sourceLoc) =>
        gen.Generator.PlaceProvenance?.Invoke(gen.Generator, gen, sourceLoc);

    public static void InvokePrimitive(CodeGeneration gen, InterSymbol primName, InterTreeNode P, bool voidContext) =>
        gen.Generator.InvokePrimitive?.Invoke(gen.Generator, gen, primName, P, voidContext);

    public static void InvokeFunction(CodeGeneration gen, InterTreeNode P, VanillaFunction vf, bool voidContext) =>
        gen.Generator.InvokeFunction?.Invoke(gen.Generator, gen, P, vf, voidContext);

    public static void InvokeOpcode(CodeGeneration gen, TextStream? opcode, int operandCount, InterTreeNode[] operands,
        InterTreeNode? label, int labelSense) =>
        gen.Generator.InvokeOpcode?.Invoke(gen.Generator, gen, opcode, operandCount, operands, label, labelSense);

    public static void AssemblyMarker(CodeGeneration gen, uint marker) =>
        gen.Generator.AssemblyMarker?.Invoke(gen.Generator, gen, marker);

    public static void Mangle(CodeGeneration gen, TextStream? OUT, TextStream? identifier) =>
        gen.Generator.MangleIdentifier?.Invoke(gen.Generator, OUT, identifier);

    public static void DeclareProperty(CodeGeneration gen, InterSymbol propName, List<InterSymbol> allForms) =>
        gen.Generator.DeclareProperty?.Invoke(gen.Generator, gen, propName, allForms);

    public static int PrepareVariable(CodeGeneration gen, InterTreeNode P, InterSymbol varName, int k) =>
        gen.Generator.PrepareVariable?.Invoke(gen.Generator, gen, P, varName, k) ?? 0;

    public static int DeclareVariable(CodeGeneration gen, InterTreeNode P, InterSymbol varName, int k, int of) =>
        gen.Generator.DeclareVariable?.Invoke(gen.Generator, gen, P, varName, k, of) ?? 0;

    public static void DeclareVariables(CodeGeneration gen, List<InterSymbol> L) =>
        gen.Generator.DeclareVariables?.Invoke(gen.Generator, gen, L);

    public static void EvaluateVariable(CodeGeneration gen, InterSymbol varName, bool asReference) =>
        gen.Generator.EvaluateVariable?.Invoke(gen.Generator, gen, varName, asReference);

    public static void DeclareKind(CodeGeneration gen, InterSymbol kindS, StrongBox<SegmentationPos>? saved) =>
        gen.Generator.DeclareKind?.Invoke(gen.Generator, gen, kindS, saved);

    public static void EndKind(CodeGeneration gen, InterSymbol kindS, SegmentationPos saved) =>
        gen.Generator.EndKind?.Invoke(gen.Generator, gen, kindS, saved);

    public static void DeclareInstance(CodeGeneration gen, InterSymbol instS, InterSymbol? kindS, int enumeration,
        StrongBox<SegmentationPos>? saved) =>
        gen.Generator.DeclareInstance?.Invoke(gen.Generator, gen, instS, kindS, enumeration, saved);

    public static void EndInstance(CodeGeneration gen, InterSymbol instS, InterSymbol? kindS, SegmentationPos saved) =>
        gen.Generator.EndInstance?.Invoke(gen.Generator, gen, instS, kindS, saved);

    public static void AssignProperty(CodeGeneration gen, InterSymbol? propName, InterPair val, InterTreeNode X) =>
        gen.Generator.AssignProperty?.Invoke(gen.Generator, gen, propName, val, X);

    public static void AssignProperties(CodeGeneration gen, InterSymbol kindName, InterSymbol propName, TextStream array) =>
        gen.Generator.AssignProperties?.Invoke(gen.Generator, gen, kindName, propName, array);

    // ------------------------------------------------------------------------
    // Methods used for compiling from Inter pairs

    public static void CompileLiteralNumber(CodeGeneration gen, uint val, bool hexMode) =>
        gen.Generator.CompileLiteralNumber?.Invoke(gen.Generator, gen, val, hexMode);

    public static void CompileLiteralReal(CodeGeneration gen, TextStream? textual) =>
        gen.Generator.CompileLiteralReal?.Invoke(gen.Generator, gen, textual);

    public static void CompileLiteralSymbol(CodeGeneration gen, InterSymbol aliased) =>
        gen.Generator.CompileLiteralSymbol?.Invoke(gen.Generator, gen, aliased);

    public static void CompileLiteralText(CodeGeneration gen, TextStream? S, bool escapeMode) =>
        gen.Generator.CompileLiteralText?.Invoke(gen.Generator, gen, S, escapeMode);

    /// <summary>
    /// Compiles a dictionary word, first noting any pair of words which differ only
    /// beyond the dictionary resolution (a warning with the core module, see
    /// <see cref="FinalModule.LongWordsWarning"/>; otherwise a line in the debugging log).
    /// </summary>
    public static void CompileDictionaryWord(CodeGeneration gen, TextStream? S, bool pluralise)
    {
        var m = gen.Module;
        if (Str.Len(S) > gen.DictionaryResolution && gen.DictionaryResolution >= 9)
        {
            var truncation = Str.New();
            m.Foundation.WriteTo(truncation, "%S", S);
            Str.Truncate(truncation, gen.DictionaryResolution);
            if (Dictionaries.Find(gen.LongWords, truncation) is null)
            {
                Dictionaries.Create(gen.LongWords, truncation);
                m.Foundation.WriteTo(Dictionaries.GetText(gen.LongWords, truncation), "%S", S);
            }
            else
            {
                var previous = Dictionaries.GetText(gen.LongWords, truncation);
                if (m.LongWordsWarning is { } warn)
                {
                    if (Str.NeInsensitive(previous, S) && Dictionaries.Find(gen.WarnedAboutWords, S) is null)
                    {
                        Dictionaries.Create(gen.WarnedAboutWords, S);
                        warn(gen, S, previous);
                    }
                }
                else
                {
                    m.Foundation.Log("%S could be mixed up with %S\n", S, previous);
                }
            }
        }
        gen.Generator.CompileDictionaryWord?.Invoke(gen.Generator, gen, S, pluralise);
    }
}
