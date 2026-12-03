// Ported from Inform 7, if module: Chapter 3/Regions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>regions_data</c>.</summary>
public sealed class RegionsData : Allocated
{
    public Instance? InRegion;
    public ParseNode? InRegionSetAt;
    public InterName? InRegionIname;
}

public sealed partial class IFModule
{
    public Kind? KRegion; // K_region
    public InferenceSubject? InfsRegion; // infs_region
    public BinaryPredicate? RRegionalContainment; // R_regional_containment
    public Property? PMapRegion; // P_map_region
}

public sealed partial class IFNonterminals
{
    private int NotableRegionsKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_regions_kinds_NTMC");

    private int NotableRegionsPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_regions_properties_NTMC");
}

public static partial class Regions
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Regions__start");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, string? textStream, Wording W) =>
        throw Seam.NotPorted("Regions__new_base_kind_notify");

    public static int CreateInferenceSubjects(CompilerModule cm) =>
        throw Seam.NotPorted("Regions__create_inference_subjects");

    public static int NameToEarlyInfs(CompilerModule cm, Wording W, ref InferenceSubject? infs) =>
        throw Seam.NotPorted("Regions__name_to_early_infs");

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super) =>
        throw Seam.NotPorted("Regions__set_subkind_notify");

    public static Instance? Enclosing(CompilerModule cm, Instance? reg) =>
        throw Seam.NotPorted("Regions__enclosing");

    public static int MoreSpecific(CompilerModule cm, Instance? I1, Instance? I2) =>
        throw Seam.NotPorted("Regions__more_specific");

    public static int ObjectIsARegion(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Regions__object_is_a_region");

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Regions__new_subject_notify");

    public static ParseNode? InRegionSetAt(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Regions__in_region_set_at");

    public static int NewPropertyNotify(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Regions__new_property_notify");

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Regions__intervene_in_assertion");

    public static int CompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Regions__complete_model");

    public static void CreateRelations(CompilerModule cm) =>
        throw Seam.NotPorted("Regions__create_relations");

    public static int AssertRelations(CompilerModule cm, BinaryPredicate? relation, Instance? I0, Instance? I1) =>
        throw Seam.NotPorted("Regions__assert_relations");
}
