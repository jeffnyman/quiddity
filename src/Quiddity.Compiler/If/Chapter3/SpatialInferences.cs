// Ported from Inform 7, if module: Chapter 3/Spatial Inferences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>parentage_inference_data</c>.</summary>
public sealed class ParentageInferenceData : Allocated
{
    public InferenceSubject? Parent;
}

/// <summary>Upstream's <c>parentage_here_inference_data</c>.</summary>
public sealed class ParentageHereInferenceData : Allocated
{
    public InferenceSubject? Parent;
}

/// <summary>Upstream's <c>part_of_inference_data</c>.</summary>
public sealed class PartOfInferenceData : Allocated
{
    public InferenceSubject? Parent;
}

public sealed partial class IFModule
{
    public InferenceFamily? IsRoomInf; // is_room_inf
    public InferenceFamily? ContainsThingsInf; // contains_things_inf
    public InferenceFamily? ParentageInf; // parentage_inf
    public InferenceFamily? ParentageHereInf; // parentage_here_inf
    public InferenceFamily? ParentageNowhereInf; // parentage_nowhere_inf
    public InferenceFamily? PartOfInf; // part_of_inf
}

public static partial class SpatialInferences
{
    public static void Create(CompilerModule cm) =>
        throw Seam.NotPorted("SpatialInferences__create");

    public static void InferIsRoom(CompilerModule cm, InferenceSubject? R, int certitude) =>
        throw Seam.NotPorted("SpatialInferences__infer_is_room");

    public static int IsRoomExplainContradiction(CompilerModule cm, InferenceFamily? f, Inference? A, Inference? B, int similarity, InferenceSubject? subj) =>
        throw Seam.NotPorted("SpatialInferences__is_room_explain_contradiction");

    public static void InferContainsThings(CompilerModule cm, InferenceSubject? R, int certitude) =>
        throw Seam.NotPorted("SpatialInferences__infer_contains_things");

    public static void InferParentage(CompilerModule cm, InferenceSubject? inner, int certitude, InferenceSubject? outer) =>
        throw Seam.NotPorted("SpatialInferences__infer_parentage");

    public static void LogParentageInf(CompilerModule cm, InferenceFamily? f, Inference? inf) =>
        throw Seam.NotPorted("SpatialInferences__log_parentage_inf");

    public static int CmpParentageInf(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        throw Seam.NotPorted("SpatialInferences__cmp_parentage_inf");

    public static int ParentageExplainContradiction(CompilerModule cm, InferenceFamily? f, Inference? A, Inference? B, int similarity, InferenceSubject? subj) =>
        throw Seam.NotPorted("SpatialInferences__parentage_explain_contradiction");

    public static void InferParentageHere(CompilerModule cm, InferenceSubject? inner, int certitude, InferenceSubject? outer) =>
        throw Seam.NotPorted("SpatialInferences__infer_parentage_here");

    public static void LogParentageHere(CompilerModule cm, InferenceFamily? f, Inference? inf) =>
        throw Seam.NotPorted("SpatialInferences__log_parentage_here");

    public static int CmpParentageHere(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        throw Seam.NotPorted("SpatialInferences__cmp_parentage_here");

    public static void InferIsNowhere(CompilerModule cm, InferenceSubject? R, int certitude) =>
        throw Seam.NotPorted("SpatialInferences__infer_is_nowhere");

    public static void InferPartOf(CompilerModule cm, InferenceSubject? inner, int certitude, InferenceSubject? outer) =>
        throw Seam.NotPorted("SpatialInferences__infer_part_of");

    public static void LogPartOf(CompilerModule cm, InferenceFamily? f, Inference? inf) =>
        throw Seam.NotPorted("SpatialInferences__log_part_of");

    public static int CmpPartOf(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        throw Seam.NotPorted("SpatialInferences__cmp_part_of");

    public static Instance? GetInferredProgenitor(CompilerModule cm, Inference? inf) =>
        throw Seam.NotPorted("SpatialInferences__get_inferred_progenitor");
}
