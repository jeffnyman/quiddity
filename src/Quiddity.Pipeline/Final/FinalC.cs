// Ported from Inform 7, inter/final-module: Chapter 5/Final C.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// The C generator's private data for one generation (upstream's
/// <c>C_generation_data</c>, with its component structures as nested objects).
/// </summary>
public sealed class CGenerationData
{
    public bool CompileMain;
    public bool CompileSymbols;
    public Dict SymbolsHeaderIdentifiers = null!;
    public readonly CAssembly.Data Asmdata = new();
    public readonly CMemoryModel.Data Memdata = new();
    public readonly CFunctionModel.Data Fndata = new();
    public readonly CObjectModel.Data Objdata = new();
    public readonly CLiteralsModel.Data Litdata = new();
    public readonly CGlobals.Data Vardata = new();
}

/// <summary>To generate ANSI C-99 code from intermediate code (upstream's <c>CTarget::</c>).</summary>
/// <remarks>
/// The C runtime library which the generated code includes, <c>inform7_clib.h</c> and
/// <c>inform7_clib.c</c>, is not generated here: upstream's sections C Miniglk, C
/// Utility Functions and parts of the others tangle it into files shipped with the
/// compiler's resources (<c>Internal/Miscellany</c>), and the generated code refers to
/// it only by name.
/// </remarks>
public static class CTarget
{
    // Segment IDs, numbered as upstream numbers them (after Inform 6's 1 to 14)
    public const int CHeaderInclusionI7cgs = 15;
    public const int CIdsAndMaximaI7cgs = 16;
    public const int CFunctionPredeclarationsI7cgs = 17;
    public const int CLibraryInclusionI7cgs = 18;
    public const int CPredeclarationsI7cgs = 19;
    public const int CActionsI7cgs = 20;
    public const int CQuotedTextI7cgs = 21;
    public const int CConstantsI7cgs = 22;
    public const int CTextLiteralsCodeI7cgs = 23;
    public const int CArraysI7cgs = 24;
    public const int CFunctionDeclarationsI7cgs = 25;
    public const int CVerbArraysI7cgs = 26;
    public const int CFunctionCallersI7cgs = 27;
    public const int CMemoryArrayI7cgs = 28;
    public const int CGlobalsArrayI7cgs = 29;
    public const int CInitialiserI7cgs = 30;
    public const int CInstancesSymbolsI7cgs = 31;
    public const int CEnumSymbolsI7cgs = 32;
    public const int CKindsSymbolsI7cgs = 33;
    public const int CActionsSymbolsI7cgs = 34;
    public const int CPropertySymbolsI7cgs = 35;
    public const int CVariableSymbolsI7cgs = 36;
    public const int CFunctionSymbolsI7cgs = 37;

    /// <summary>The segments of the main C file, in the order they are written.</summary>
    private static readonly int[] CTargetSegments =
    [
        CHeaderInclusionI7cgs,
        CIdsAndMaximaI7cgs,
        CFunctionPredeclarationsI7cgs,
        CLibraryInclusionI7cgs,
        CPredeclarationsI7cgs,
        CActionsI7cgs,
        CQuotedTextI7cgs,
        CConstantsI7cgs,
        CTextLiteralsCodeI7cgs,
        CArraysI7cgs,
        CFunctionDeclarationsI7cgs,
        CVerbArraysI7cgs,
        CFunctionCallersI7cgs,
        CMemoryArrayI7cgs,
        CGlobalsArrayI7cgs,
        CInitialiserI7cgs,
        -1,
    ];

    /// <summary>The segments of the optional symbols header file.</summary>
    private static readonly int[] CSymbolsHeaderSegments =
    [
        CInstancesSymbolsI7cgs,
        CEnumSymbolsI7cgs,
        CKindsSymbolsI7cgs,
        CActionsSymbolsI7cgs,
        CPropertySymbolsI7cgs,
        CVariableSymbolsI7cgs,
        CFunctionSymbolsI7cgs,
        -1,
    ];

    public static void CreateGenerator(FinalModule m)
    {
        var cGenerator = Generators.New(m, "c");
        cGenerator.BeginGeneration = BeginGeneration;
        cGenerator.EndGeneration = EndGeneration;

        CProgramControl.Initialise(cGenerator);
        CNamespace.Initialise(cGenerator);
        CMemoryModel.Initialise(cGenerator);
        CFunctionModel.Initialise(cGenerator);
        CObjectModel.Initialise(cGenerator);
        CLiteralsModel.Initialise(cGenerator);
        CGlobals.Initialise(cGenerator);
        CAssembly.Initialise(cGenerator);
        CInputOutputModel.Initialise(cGenerator);
    }

    /// <summary>Upstream's <c>C_GEN_DATA</c>.</summary>
    internal static CGenerationData Data(CodeGeneration gen) => (CGenerationData)gen.GeneratorPrivateData!;

    /// <summary>Writes formatted text, as upstream's <c>WRITE</c> and <c>WRITE_TO</c>.</summary>
    internal static void W(CodeGeneration gen, TextStream? OUT, string format, params ReadOnlySpan<object?> args) =>
        gen.Module.Foundation.WriteTo(OUT, format, args);

    /// <summary>Upstream's <c>VNODE_nC</c>: generates the <paramref name="n"/>th child of <paramref name="P"/>.</summary>
    internal static void VNode(CodeGeneration gen, InterTreeNode? P, int n) =>
        Vanilla.Node(gen, n switch
        {
            1 => InterTree.FirstChild(P),
            2 => InterTree.SecondChild(P),
            3 => InterTree.ThirdChild(P),
            4 => InterTree.FourthChild(P),
            5 => InterTree.FifthChild(P),
            6 => InterTree.SixthChild(P),
            7 => InterTree.SeventhChild(P),
            _ => InternalErrorException.Raise<InterTreeNode?>("no such child"),
        });

    public static void InitialiseData(CodeGeneration gen)
    {
        var d = Data(gen);
        d.CompileMain = true;
        d.CompileSymbols = false;
        d.SymbolsHeaderIdentifiers = Dictionaries.New(1024, true);
        CMemoryModel.InitialiseData(gen);
        CFunctionModel.InitialiseData(gen);
        CObjectModel.InitialiseData(gen);
        CLiteralsModel.InitialiseData(gen);
        CGlobals.InitialiseData(gen);
        CAssembly.InitialiseData(gen);
        CInputOutputModel.InitialiseData(gen);
    }

    public static bool BeginGeneration(CodeGenerator gtr, CodeGeneration gen)
    {
        CodeGen.CreateSegments(gen, new CGenerationData(), CTargetSegments);
        CodeGen.AdditionalSegments(gen, CSymbolsHeaderSegments);
        InitialiseData(gen);

        // Parse the C compilation options
        var opts = TargetVMs.OptionList(gen.ForVM);
        foreach (var opt in opts)
        {
            if (Str.EqInsensitive(opt, Str.Literal("main"))) Data(gen).CompileMain = true;
            else if (Str.EqInsensitive(opt, Str.Literal("no-main"))) Data(gen).CompileMain = false;
            else if (Str.EqInsensitive(opt, Str.Literal("symbols-header"))) Data(gen).CompileSymbols = true;
            else if (Str.EqInsensitive(opt, Str.Literal("no-symbols-header"))) Data(gen).CompileSymbols = false;
            else if (gen.Module.FatalProblem is { } fatal) fatal("Unknown compilation format option");
            else gen.Module.Foundation.Errors.Fatal("Unknown compilation format option");
        }

        // Compile the inclusion of the C library header
        {
            var saved = CodeGen.Select(gen, CHeaderInclusionI7cgs);
            var OUT = CodeGen.Current(gen);
            if (Architectures.DebugEnabled(TargetVMs.GetArchitecture(gen.ForVM)))
                W(gen, OUT, "#define DEBUG\n");
            W(gen, OUT, "#include \"inform7_clib.h\"\n");
            if (Data(gen).CompileMain)
                W(gen, OUT, "int main(int argc, char **argv) { return i7_default_main(argc, argv); }\n");
            W(gen, OUT, "#pragma clang diagnostic push\n");
            W(gen, OUT, "#pragma clang diagnostic ignored \"-Wunused-value\"\n");
            W(gen, OUT, "#pragma clang diagnostic ignored \"-Wparentheses-equality\"\n");
            CodeGen.Deselect(gen, saved);
        }

        // Compile the inclusion of the C library code
        {
            var saved = CodeGen.Select(gen, CLibraryInclusionI7cgs);
            var OUT = CodeGen.Current(gen);
            W(gen, OUT, "#include \"inform7_clib.c\"\n");
            CodeGen.Deselect(gen, saved);
        }

        // Default the dictionary resolution
        if (gen.DictionaryResolution < 0)
        {
            var saved = CodeGen.Select(gen, CIdsAndMaximaI7cgs);
            var OUT = CodeGen.Current(gen);
            W(gen, OUT, "#define ");
            CNamespace.Mangle(gtr, OUT, Str.Literal("DICT_WORD_SIZE"));
            W(gen, OUT, " 9\n");
            CodeGen.Deselect(gen, saved);
        }

        CNamespace.FixLocals(gen);
        CMemoryModel.Begin(gen);
        CFunctionModel.Begin(gen);
        CObjectModel.Begin(gen);
        CLiteralsModel.Begin(gen);
        CGlobals.Begin(gen);
        CAssembly.Begin(gen);
        CInputOutputModel.Begin(gen);

        return false;
    }

    public static bool EndGeneration(CodeGenerator gtr, CodeGeneration gen)
    {
        // Define a random function, if the kits do not
        if (!gen.DefinesRandom)
        {
            var saved = CodeGen.Select(gen, CHeaderInclusionI7cgs);
            var OUT = CodeGen.Current(gen);
            W(gen, OUT, "i7word_t i7_fn_random(i7process_t *proc, i7word_t x) {\n");
            W(gen, OUT, "    i7word_t r; i7_opcode_random(proc, x, &r); return r+1;\n");
            W(gen, OUT, "}\n");
            CodeGen.Deselect(gen, saved);
        }

        VanillaIF.CompileDictionaryTable(gen);
        VanillaIF.CompileVerbTable(gen);
        VanillaIF.CompileActionsTable(gen);
        CFunctionModel.End(gen);
        CObjectModel.End(gen);
        CLiteralsModel.End(gen);
        CGlobals.End(gen);
        CAssembly.End(gen);
        CInputOutputModel.End(gen);
        CMemoryModel.End(gen);

        // Complete the initialiser function
        {
            var saved = CodeGen.Select(gen, CInitialiserI7cgs);
            var OUT = CodeGen.Current(gen);
            W(gen, OUT, "#pragma clang diagnostic pop\n");
            CodeGen.Deselect(gen, saved);
        }

        var F = gen.ToFile;
        if (F is not null && Data(gen).CompileSymbols) WriteSymbolsHeader(gen, F);
        return false;
    }

    /// <summary>Writes the symbols header file, <c>inform7_symbols.h</c>, alongside the C file.</summary>
    private static void WriteSymbolsHeader(CodeGeneration gen, Filename F)
    {
        var f = gen.Module.Foundation;
        var G = Filenames.In(Filenames.Up(F), Str.Literal("inform7_symbols.h"));
        var HF = Streams.OpenToFile(f, G, TextEncoding.IsoLatin1);
        if (HF is null)
        {
            if (gen.Module.FatalProblemOnFile is { } fatal) fatal("Can't open output file", G);
            else f.Errors.FatalWithFile("Can't open output file", G);
        }
        var segs = gen.Segmentation.Segments;
        f.WriteTo(HF, "/* Symbols derived mechanically from Inform 7 source: do not edit */\n\n");
        f.WriteTo(HF, "/* (1) Instance IDs */\n\n");
        CodeGen.WriteSegment(f, HF, segs[CInstancesSymbolsI7cgs]!);
        f.WriteTo(HF, "\n/* (2) Values of enumerated kinds */\n\n");
        CodeGen.WriteSegment(f, HF, segs[CEnumSymbolsI7cgs]!);
        f.WriteTo(HF, "\n/* (3) Kind IDs */\n\n");
        CodeGen.WriteSegment(f, HF, segs[CKindsSymbolsI7cgs]!);
        f.WriteTo(HF, "\n/* (4) Action IDs */\n\n");
        CodeGen.WriteSegment(f, HF, segs[CActionsSymbolsI7cgs]!);
        f.WriteTo(HF, "\n/* (5) Property IDs */\n\n");
        CodeGen.WriteSegment(f, HF, segs[CPropertySymbolsI7cgs]!);
        f.WriteTo(HF, "\n/* (6) Variable IDs */\n\n");
        CodeGen.WriteSegment(f, HF, segs[CVariableSymbolsI7cgs]!);
        f.WriteTo(HF, "\n/* (7) Function IDs */\n\n");
        CodeGen.WriteSegment(f, HF, segs[CFunctionSymbolsI7cgs]!);
        Streams.Close(HF);
    }

    /// <summary>
    /// An identifier for the symbols header, made from <paramref name="raw"/> with a
    /// prefix, and made unique by a numerical suffix if need be.
    /// </summary>
    public static TextStream SymbolsHeaderIdentifier(CodeGeneration gen, string prefix, TextStream? raw)
    {
        var D = Data(gen).SymbolsHeaderIdentifiers;
        var key = Str.New();
        W(gen, key, "i7_%s_", prefix);
        for (var i = 0; i < Str.Len(raw); i++)
        {
            var c = Str.GetAt(raw, i);
            Streams.PutC(Characters.IsAlnum(c) ? c : '_', key);
        }
        var dv = Dictionaries.GetText(D, key);
        if (dv is not null)
        {
            var keyx = Str.New();
            var n = 2;
            while (true)
            {
                Str.Clear(keyx);
                W(gen, keyx, "%S_%d", key, n);
                if (Dictionaries.GetText(D, keyx) is null) break;
                n++;
            }
            W(gen, key, "_%d", n);
        }
        Dictionaries.CreateText(D, key);
        return key;
    }
}
