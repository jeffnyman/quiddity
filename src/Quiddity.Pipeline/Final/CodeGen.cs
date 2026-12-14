// Ported from Inform 7, inter/final-module: Chapter 2/Code Generation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Final;

/// <summary>
/// A single act of translating Inter into final code (upstream's
/// <c>code_generation</c>), carried out by its generator.
/// </summary>
public sealed class CodeGeneration
{
    public required FinalModule Module { get; init; }
    public CodeGenerator Generator { get; set; } = null!;
    public PipelineStep? FromStep { get; init; }
    public TargetVM? ForVM { get; set; }

    /// <summary>The generator's own data, depending on the target (see <see cref="CodeGen.CreateSegments"/>).</summary>
    public object? GeneratorPrivateData { get; set; }

    /// <summary>The filename of the output, and/or...</summary>
    public Filename? ToFile { get; init; }

    /// <summary>...the stream for textual output.</summary>
    public TextStream? ToStream { get; init; }

    public required InterTree From { get; init; }
    public InterPackage? JustThisPackage { get; set; }

    public SegmentationData Segmentation { get; } = new();
    public int VoidLevel { get; set; } = -1;
    public int LiteralTextMode { get; set; } = CodeGen.RegularLtm;
    public List<InterSymbol> GlobalVariables { get; } = [];
    public List<TextLiteralHolder> TextLiterals { get; } = [];
    public List<InterSymbol> AssimilatedProperties { get; } = [];
    public List<InterSymbol> UnassimilatedProperties { get; } = [];
    public List<InterSymbol> Instances { get; } = [];
    public List<InterSymbol> Kinds { get; } = [];
    public List<InterSymbol> KindsInDeclarationOrder { get; } = [];
    public List<InterSymbol> InstancesInDeclarationOrder { get; } = [];
    public bool DefinesRandom { get; set; }

    public int TrueActionCount { get; set; }
    public int FakeActionCount { get; set; }
    public List<TextStream> Actions { get; } = [];
    public int DictionaryResolution { get; set; } = -1;
    public int DwordCount { get; set; }
    public List<VanillaDword> Words { get; } = [];
    public Dict DwordDictionary { get; } = Dictionaries.New(1024, false);
    public int VerbCount { get; set; }
    public List<VanillaDword> Verbs { get; } = [];
    public List<TextStream> VerbGrammar { get; } = [];

    /// <summary>Words which might push past the dictionary resolution.</summary>
    public Dict LongWords { get; } = Dictionaries.New(128, true);
    public Dict WarnedAboutWords { get; } = Dictionaries.New(128, true);
}

/// <summary>
/// A segment of generated text (upstream's <c>generated_segment</c>), divided into
/// numbered layers which are written out in order.
/// </summary>
public sealed class GeneratedSegment
{
    public int Layers { get; internal set; }
    public TextStream[] GeneratedCode { get; internal set; } = [];
}

/// <summary>Where output is going (upstream's <c>segmentation_pos</c>, a value copied by value).</summary>
public struct SegmentationPos
{
    /// <summary>The segment currently being written to.</summary>
    public GeneratedSegment? CurrentSegment;

    /// <summary>The layer within that segment: from 0 to its number of layers less 1.</summary>
    public int CurrentLayer;
}

/// <summary>
/// A generation's segments (upstream's <c>segmentation_data</c>): one slot for every
/// possible segment ID, null unless the generator creates that segment.
/// </summary>
public sealed class SegmentationData
{
    public GeneratedSegment?[] Segments { get; } = new GeneratedSegment?[CodeGen.NoDefinedI7cgsValues];
    public List<GeneratedSegment> SegmentSequence { get; set; } = [];
    public List<GeneratedSegment> AdditionalSegmentSequence { get; set; } = [];
    public TextStream? TemporarilyDivertedTo { get; set; }

    /// <summary>True when diverted to the temporary segment.</summary>
    public bool TemporarilyDiverted { get; set; }
    public SegmentationPos Pos = new() { CurrentSegment = null, CurrentLayer = 1 };
}

/// <summary>The <c>generate</c> stage, and generations (upstream's <c>CodeGen::</c>).</summary>
public static class CodeGen
{
    // Literal text modes
    public const int RegularLtm = 0;
    public const int BoxLtm = 1;
    public const int PrintingLtm = 2;

    /// <summary>
    /// Segment ID 0, meaning "not a segment" (upstream's <c>no_I7CGS</c>). The other IDs
    /// are defined by the generators which use them: 1 to 14 by Inform 6 and 15 to 37
    /// by C, numbered as upstream's enumeration numbers them.
    /// </summary>
    public const int NoI7cgs = 0;

    /// <summary>The number of segment IDs (upstream's <c>NO_DEFINED_I7CGS_VALUES</c>).</summary>
    public const int NoDefinedI7cgsValues = 38;

    public const int InitialLayersPerSegment = 16;

    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "generate", RunPipelineStage, ParsingPipelines.TextOutStageArg, false);
        ParsingPipelines.NewStage(m, "optionally-generate", RunPipelineStage,
            ParsingPipelines.OptionalTextOutStageArg, false);
    }

    public static bool RunPipelineStage(PipelineStep step)
    {
        if (step.GeneratorArgument is not null)
        {
            var gen = NewGeneration(step.Pipeline.Module.Final!, step, step.Ephemera.ParsedFilename,
                step.Ephemera.ToStream, step.Ephemera.Tree!, step.Ephemera.PackageArgument,
                step.GeneratorArgument, step.Ephemera.ForVM, false);
            Generators.Go(gen);
        }
        return true;
    }

    public static CodeGeneration NewGeneration(FinalModule m, PipelineStep? step, Filename? F, TextStream? T,
        InterTree I, InterPackage? just, CodeGenerator? generator, TargetVM? VM, bool temp)
    {
        if (VM is null && generator is null) InternalErrorException.Raise("no way to determine format", "inter/final-module/Chapter 2/Code Generation.w", 82);
        if (VM is null) VM = m.Pipeline.Arch.TargetVMs.Find(generator!.GeneratorName);
        var gen = new CodeGeneration
        {
            Module = m,
            FromStep = step,
            ToFile = F,
            ToStream = T,
            ForVM = VM,
            From = I,
            Generator = generator!,
            JustThisPackage = just ?? LargeScale.MainPackage(I),
        };
        if (!temp)
        {
            // Traverse for global bric-a-brac
            InterTree.Traverse(gen.From, GatherUp, gen, null, 0);
            SortSymbolList(gen.KindsInDeclarationOrder, gen.Kinds, InDeclarationMdOrder);
            SortSymbolList(gen.InstancesInDeclarationOrder, gen.Instances, InDeclarationMdOrder);
        }
        return gen;
    }

    public static void GatherUp(InterTree I, InterTreeNode P, object? state)
    {
        var gen = (CodeGeneration)state!;
        switch (Inode.GetConstructId(P))
        {
            case InterInstruction.ConstantIst:
                {
                    var constName = ConstantInstruction.Symbol(P);
                    if (Str.EqWideString(InterSymbol.Identifier(constName), "DICT_WORD_SIZE"))
                        gen.DictionaryResolution = ConstantInstruction.EvaluateToInt(constName!);
                    break;
                }
            case InterInstruction.VariableIst:
                gen.GlobalVariables.Add(VariableInstruction.Variable(P)!);
                break;
            case InterInstruction.PropertyIst:
                {
                    var propName = PropertyInstruction.Property(P)!;
                    if (SymbolAnnotation.GetB(propName, SymbolAnnotation.AssimilatedIann))
                        gen.AssimilatedProperties.Add(propName);
                    else
                        gen.UnassimilatedProperties.Add(propName);
                    break;
                }
            case InterInstruction.InstanceIst:
                gen.Instances.Add(InstanceInstruction.Instance(P)!);
                break;
            case InterInstruction.TypenameIst:
                gen.Kinds.Add(TypenameInstruction.Typename(P)!);
                break;
        }
    }

    /// <summary>
    /// Appends <paramref name="L"/>, sorted with C's <c>qsort</c> as upstream does, to
    /// <paramref name="toL"/>.
    /// </summary>
    public static void SortSymbolList(List<InterSymbol> toL, List<InterSymbol> L, Comparison<InterSymbol> sorter)
    {
        if (L.Count == 0) return;
        var array = L.ToArray();
        QSort.Sort(array, sorter);
        toL.AddRange(array);
    }

    // ------------------------------------------------------------------------
    // Sorting by annotation value (no longer used upstream, but kept)

    public static int InAnnotationOrder(InterSymbol? e1, InterSymbol? e2, uint annot)
    {
        if (e1 is null || e2 is null) InternalErrorException.Raise("Disaster while sorting kinds", "inter/final-module/Chapter 2/Code Generation.w", 187);
        var s1 = SequenceNumber(e1!, annot);
        var s2 = SequenceNumber(e2!, annot);
        if (s1 != s2) return s1 - s2;
        return InterSymbol.SortNumber(e1) - InterSymbol.SortNumber(e2);
    }

    public static int SequenceNumber(InterSymbol kindName, uint annot)
    {
        var N = SymbolAnnotation.GetI(kindName, annot);
        if (N >= 0) return N;
        return 100000000;
    }

    // ------------------------------------------------------------------------
    // Sorting by metadata value

    public static int InSourceMdOrder(InterSymbol? e1, InterSymbol? e2) => InMdOrder(e1, e2, Str.Literal("^source_order"));

    public static int InDeclarationMdOrder(InterSymbol? e1, InterSymbol? e2) =>
        InMdOrder(e1, e2, Str.Literal("^declaration_order"));

    public static int InMdOrder(InterSymbol? e1, InterSymbol? e2, TextStream key)
    {
        if (e1 is null || e2 is null) InternalErrorException.Raise("Disaster while sorting kinds", "inter/final-module/Chapter 2/Code Generation.w", 214);
        var s1 = MdNumber(e1!, key);
        var s2 = MdNumber(e2!, key);
        if (s1 != s2) return s1 - s2;
        return InterSymbol.SortNumber(e1) - InterSymbol.SortNumber(e2);
    }

    public static int MdNumber(InterSymbol ownerName, TextStream key)
    {
        var pack = InterSymbol.Package(ownerName);
        if (Metadata.Exists(pack, key)) return unchecked((int)Metadata.ReadOptionalNumeric(pack, key));
        return 100000000;
    }

    // ------------------------------------------------------------------------
    // Ad hoc generation

    /// <summary>
    /// Writes the expression for a single value pair, for the <c>(+ ... +)</c> feature
    /// of Inform 7, using one mock generation which is made once and reused (upstream's
    /// <c>ad_hoc_generation</c>).
    /// </summary>
    public static void ValToText(FinalModule m, TextStream? OUT, InterBookmark IBM, InterPair val, TargetVM? VM)
    {
        if (m.AdHocGeneration is null)
        {
            if (VM is null) InternalErrorException.Raise("no VM given", "inter/final-module/Chapter 2/Code Generation.w", 250);
            var g = Generators.FindFor(m, VM);
            if (g is null) InternalErrorException.Raise("VM family with no generator", "inter/final-module/Chapter 2/Code Generation.w", 252);
            m.AdHocGeneration = NewGeneration(m, null, null, null, InterBookmark.Tree(IBM)!, null, g, VM, true);
        }
        var generator = Generators.FindFor(m, VM);
        if (generator is null) InternalErrorException.Raise("VM family with no generator", "inter/final-module/Chapter 2/Code Generation.w", 258);
        m.AdHocGeneration.ForVM = VM;
        m.AdHocGeneration.Generator = generator!;

        SelectTemporary(m.AdHocGeneration, OUT);
        PairAtBookmark(m.AdHocGeneration, IBM, val);
        DeselectTemporary(m.AdHocGeneration);
    }

    public static void LtMode(CodeGeneration gen, int m) => gen.LiteralTextMode = m;

    // ------------------------------------------------------------------------
    // Segmentation

    public static GeneratedSegment NewSegment()
    {
        var seg = new GeneratedSegment
        {
            Layers = InitialLayersPerSegment,
            GeneratedCode = new TextStream[InitialLayersPerSegment],
        };
        for (var i = 0; i < seg.Layers; i++) seg.GeneratedCode[i] = Str.New();
        return seg;
    }

    public static void EnsureLayer(GeneratedSegment? seg, int layer)
    {
        if (seg is null) InternalErrorException.Raise("no segment", "inter/final-module/Chapter 2/Code Generation.w", 319);
        if (layer < seg!.Layers) return;
        var newLayers = seg.Layers;
        while (layer >= newLayers) newLayers *= 4;
        var oldArray = seg.GeneratedCode;
        seg.GeneratedCode = new TextStream[newLayers];
        for (var i = 0; i < newLayers; i++)
            seg.GeneratedCode[i] = i < seg.Layers ? oldArray[i] : Str.New();
        seg.Layers = newLayers;
    }

    /// <summary>
    /// Creates the segments a generator wants, in the order they will appear in the
    /// output, and records its private data. The list of IDs may end with a negative
    /// number, as upstream's does.
    /// </summary>
    public static void CreateSegments(CodeGeneration gen, object? data, int[] codes)
    {
        gen.Segmentation.SegmentSequence = [];
        foreach (var code in codes)
        {
            if (code < 0) break;
            if (code >= NoDefinedI7cgsValues || code == NoI7cgs) InternalErrorException.Raise("bad segment sequence", "inter/final-module/Chapter 2/Code Generation.w", 376);
            gen.Segmentation.Segments[code] = NewSegment();
            gen.Segmentation.SegmentSequence.Add(gen.Segmentation.Segments[code]!);
        }
        gen.GeneratorPrivateData = data;
    }

    /// <summary>Creates an optional additional set of segments.</summary>
    public static void AdditionalSegments(CodeGeneration gen, int[] codes)
    {
        gen.Segmentation.AdditionalSegmentSequence = [];
        foreach (var code in codes)
        {
            if (code < 0) break;
            if (code >= NoDefinedI7cgsValues || code == NoI7cgs) InternalErrorException.Raise("bad segment sequence", "inter/final-module/Chapter 2/Code Generation.w", 391);
            gen.Segmentation.Segments[code] = NewSegment();
            gen.Segmentation.AdditionalSegmentSequence.Add(gen.Segmentation.Segments[code]!);
        }
    }

    /// <summary>Switches output to a segment, returning the previous position for <see cref="Deselect"/>.</summary>
    public static SegmentationPos Select(CodeGeneration gen, int i) => SelectLayered(gen, i, 1);

    public static SegmentationPos SelectLayered(CodeGeneration gen, int i, int layer)
    {
        var previousPos = gen.Segmentation.Pos;
        if (gen.Segmentation.TemporarilyDiverted) InternalErrorException.Raise("poorly timed selection", "inter/final-module/Chapter 2/Code Generation.w", 410);
        if (i < 0 || i >= NoDefinedI7cgsValues) InternalErrorException.Raise("out of range", "inter/final-module/Chapter 2/Code Generation.w", 411);
        if (gen.Segmentation.Segments[i] is null) InternalErrorException.Raise("generator does not use this segment ID", "inter/final-module/Chapter 2/Code Generation.w", 413);
        EnsureLayer(gen.Segmentation.Segments[i], layer);
        gen.Segmentation.Pos.CurrentSegment = gen.Segmentation.Segments[i];
        gen.Segmentation.Pos.CurrentLayer = layer;
        return previousPos;
    }

    public static void Deselect(CodeGeneration gen, SegmentationPos saved)
    {
        if (gen.Segmentation.TemporarilyDiverted) InternalErrorException.Raise("poorly timed deselection", "inter/final-module/Chapter 2/Code Generation.w", 421);
        gen.Segmentation.Pos = saved;
    }

    /// <summary>Temporarily diverts all output to <paramref name="T"/>.</summary>
    public static void SelectTemporary(CodeGeneration gen, TextStream? T)
    {
        if (gen.Segmentation.TemporarilyDiverted) InternalErrorException.Raise("nested temporary segments", "inter/final-module/Chapter 2/Code Generation.w", 430);
        gen.Segmentation.TemporarilyDivertedTo = T;
        gen.Segmentation.TemporarilyDiverted = true;
    }

    public static void DeselectTemporary(CodeGeneration gen)
    {
        gen.Segmentation.TemporarilyDivertedTo = null;
        gen.Segmentation.TemporarilyDiverted = false;
    }

    /// <summary>The stream a generator should write to now.</summary>
    public static TextStream? Current(CodeGeneration gen)
    {
        if (gen.Segmentation.TemporarilyDiverted) return gen.Segmentation.TemporarilyDivertedTo;
        if (gen.Segmentation.Pos.CurrentSegment is null) return null;
        return gen.Segmentation.Pos.CurrentSegment.GeneratedCode[gen.Segmentation.Pos.CurrentLayer];
    }

    public static void WriteSegments(TextStream? OUT, CodeGeneration gen)
    {
        foreach (var seg in gen.Segmentation.SegmentSequence) WriteSegment(gen.Module.Foundation, OUT, seg);
    }

    public static void WriteAdditionalSegments(TextStream? OUT, CodeGeneration gen)
    {
        foreach (var seg in gen.Segmentation.AdditionalSegmentSequence) WriteSegment(gen.Module.Foundation, OUT, seg);
    }

    public static void WriteSegment(FoundationModule f, TextStream? OUT, GeneratedSegment seg)
    {
        for (var i = 0; i < seg.Layers; i++) f.WriteTo(OUT, "%S", seg.GeneratedCode[i]);
    }

    // ------------------------------------------------------------------------
    // Transients

    public static void ClearAllTransients(InterTree I) =>
        InterTree.Traverse(I, ClearTransients, null, null, (int)InterInstruction.PackageIst);

    public static void ClearTransients(InterTree I, InterTreeNode P, object? state)
    {
        var pack = PackageInstruction.AtThisHead(P);
        var T = InterPackage.Scope(pack);
        foreach (var S in InterSymbolsTable.Symbols(T)) InterSymbol.ClearTransientFlags(S);
    }

    public static bool Marked(InterSymbol? symbName) => InterSymbol.GetFlag(symbName, InterSymbol.TraverseMarkIsymf);

    public static void Mark(InterSymbol? symbName) => InterSymbol.SetFlag(symbName, InterSymbol.TraverseMarkIsymf);

    public static void Unmark(InterSymbol? symbName) => InterSymbol.ClearFlag(symbName, InterSymbol.TraverseMarkIsymf);

    // ------------------------------------------------------------------------
    // Value pairs

    public static void PairAtBookmark(CodeGeneration gen, InterBookmark? IBM, InterPair val) =>
        Pair(gen, IBM is not null ? InterBookmark.Scope(IBM) : null, val);

    public static void Pair(CodeGeneration gen, InterTreeNode? P, InterPair val) =>
        Pair(gen, P is not null ? InterPackage.ScopeOf(P) : null, val);

    private static void Pair(CodeGeneration gen, InterSymbolsTable? T, InterPair val)
    {
        var I = gen.From;
        var OUT = Current(gen);
        if (InterValuePairs.IsSymbolic(val))
        {
            var s = InterValuePairs.ToSymbol(val, T);
            if (s is null) InternalErrorException.Raise("bad symbol in Inter pair", "inter/final-module/Chapter 2/Code Generation.w", 526);
            Generators.CompileLiteralSymbol(gen, s!);
        }
        else if (InterValuePairs.IsNumber(val))
        {
            Generators.CompileLiteralNumber(gen, InterValuePairs.ToNumber(val), false);
        }
        else if (InterValuePairs.IsReal(val))
        {
            Generators.CompileLiteralReal(gen, InterValuePairs.ToTextualReal(I, val));
        }
        else if (InterValuePairs.IsSingularDword(val))
        {
            Generators.CompileDictionaryWord(gen, InterValuePairs.ToDictionaryWord(I, val), false);
        }
        else if (InterValuePairs.IsPluralDword(val))
        {
            Generators.CompileDictionaryWord(gen, InterValuePairs.ToDictionaryWord(I, val), true);
        }
        else if (InterValuePairs.IsText(val))
        {
            Generators.CompileLiteralText(gen, InterValuePairs.ToText(I, val), true);
        }
        else if (InterValuePairs.IsGlob(val))
        {
            gen.Module.Foundation.WriteTo(OUT, "%S", InterValuePairs.ToGlobText(I, val));
        }
        else
        {
            InternalErrorException.Raise("unimplemented data pair format", "inter/final-module/Chapter 2/Code Generation.w", 541);
        }
    }
}
