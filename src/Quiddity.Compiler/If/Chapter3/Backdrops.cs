// Ported from Inform 7, if module: Chapter 3/Backdrops.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>backdrops_data</c>.</summary>
public sealed class BackdropsData : Allocated
{
    public InterName? FoundInFnIname;
    public int ManyPlaces;
}

/// <summary>Upstream's <c>found_in_inference_data</c>.</summary>
public sealed class FoundInInferenceData : Allocated
{
    public InferenceSubject? Location;
}

public sealed partial class IFModule
{
    public Kind? KBackdrop; // K_backdrop
    public InferenceFamily? FoundInInf; // found_in_inf
    public InferenceFamily? FoundEverywhereInf; // found_everywhere_inf
    public Property? PScenery; // P_scenery
    public Property? PAbsent; // P_absent
}

public sealed partial class IFNonterminals
{
    private int NotableBackdropsKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_backdrops_kinds_NTMC");

    private int NotableBackdropsPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_backdrops_properties_NTMC");

    private int NotableBackdropsNounPhrasesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_backdrops_noun_phrases_NTMC");
}

public static partial class Backdrops
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Backdrops__start");

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Backdrops__new_subject_notify");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("Backdrops__new_base_kind_notify");

    public static int ObjectIsABackdrop(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Backdrops__object_is_a_backdrop");

    public static int NewPropertyNotify(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Backdrops__new_property_notify");

    public static int ObjectIsScenery(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Backdrops__object_is_scenery");

    public static int AssertRelations(CompilerModule cm, BinaryPredicate? relation, Instance? I0, Instance? I1) =>
        throw Seam.NotPorted("Backdrops__assert_relations");

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Backdrops__intervene_in_assertion");

    public static int CompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Backdrops__complete_model");

    public static void CreateInferenceFamilies(CompilerModule cm) =>
        throw Seam.NotPorted("Backdrops__create_inference_families");

    public static Inference? NewFoundInInference(CompilerModule cm, InferenceSubject? loc, int certitude) =>
        throw Seam.NotPorted("Backdrops__new_found_in_inference");

    public static void Log(CompilerModule cm, InferenceFamily? f, Inference? inf) =>
        throw Seam.NotPorted("Backdrops__log");

    public static int Cmp(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        throw Seam.NotPorted("Backdrops__cmp");

    public static Instance? GetInferredLocation(CompilerModule cm, Inference? i) =>
        throw Seam.NotPorted("Backdrops__get_inferred_location");

    public static void InferPresenceEverywhere(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Backdrops__infer_presence_everywhere");
}
