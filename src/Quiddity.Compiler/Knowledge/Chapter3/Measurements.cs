// Ported from Inform 7, knowledge module: Chapter 3/Measurements.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>measurement_definition</c>.</summary>
public sealed class MeasurementDefinition : Allocated
{
    public ParseNode? MeasurementNode;
    public Wording Headword;
    public AdjectiveMeaning? HeadwordAsAdjective;
    public Wording Superlative;
    public Property? Prop;
    public Wording NameOfPropertyToCompare;
    public int RegionShape;
    public int RegionThreshold;
    public Kind? RegionKind;
    public int RegionThresholdEvaluated;
    public Wording RegionThresholdText;
    public MeasurementCompilationData CompilationData = new();
}

public sealed partial class KnowledgeModule
{
    public const int MeasureTOrLess = -1; // MEASURE_T_OR_LESS
    public const int MeasureTExactly = 0; // MEASURE_T_EXACTLY
    public const int MeasureTOrMore = 1; // MEASURE_T_OR_MORE
}

public sealed partial class KnowledgeNonterminals
{
    private int ComparativePropertyConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("comparative_property_construction_NTMC");
}

public static partial class Measurements
{
    public static BinaryPredicate? WeakComparisonBp(CompilerModule cm, int shape) =>
        throw Seam.NotPorted("Measurements__weak_comparison_bp");

    public static string? StrictComparison(CompilerModule cm, int shape) =>
        throw Seam.NotPorted("Measurements__strict_comparison");

    public static MeasurementDefinition? New(CompilerModule cm, ParseNode? q, Wording AW, Wording THRESW, Property? prop, int shape, Wording PRW) =>
        throw Seam.NotPorted("Measurements__new");

    public static void ReadPropertyDetails(CompilerModule cm, MeasurementDefinition? mdef, ref Property? prn, ref int shape) =>
        throw Seam.NotPorted("Measurements__read_property_details");

    public static MeasurementDefinition? Retrieve(CompilerModule cm, Property? prn, int shape) =>
        throw Seam.NotPorted("Measurements__retrieve");

    public static void ValidateDefinitions(CompilerModule cm) =>
        throw Seam.NotPorted("Measurements__validate_definitions");

    public static void Validate(CompilerModule cm, MeasurementDefinition? mdef) =>
        throw Seam.NotPorted("Measurements__validate");

    public static int IsValid(CompilerModule cm, MeasurementDefinition? mdef) =>
        throw Seam.NotPorted("Measurements__is_valid");

    public static void CreateComparatives(CompilerModule cm) =>
        throw Seam.NotPorted("Measurements__create_comparatives");

    public static void RegisterComparative(CompilerModule cm, Wording W, BinaryPredicate? root) =>
        throw Seam.NotPorted("Measurements__register_comparative");
}
