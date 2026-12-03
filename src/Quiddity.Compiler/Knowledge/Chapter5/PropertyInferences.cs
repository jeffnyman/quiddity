// Ported from Inform 7, knowledge module: Chapter 5/Property Inferences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>property_inference_data</c>.</summary>
public sealed class PropertyInferenceData : Allocated
{
    public Property? InferredProperty;
    public ParseNode? InferredPropertyValue;
}

public sealed partial class KnowledgeModule
{
    public InferenceFamily? PropertyInf; // property_inf
}

public static partial class PropertyInferences
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("PropertyInferences__start");

    public static Inference? New(CompilerModule cm, InferenceSubject? subj, Property? prn, ParseNode? val) =>
        throw Seam.NotPorted("PropertyInferences__new");

    public static void Draw(CompilerModule cm, InferenceSubject? subj, Property? prn, ParseNode? val) =>
        throw Seam.NotPorted("PropertyInferences__draw");

    public static void DrawFromMetadata(CompilerModule cm, InferenceSubject? subj, Property? prn, ParseNode? val, int source) =>
        throw Seam.NotPorted("PropertyInferences__draw_from_metadata");

    public static void DrawNegated(CompilerModule cm, InferenceSubject? subj, Property? prn, ParseNode? val) =>
        throw Seam.NotPorted("PropertyInferences__draw_negated");

    public static void LogDetails(CompilerModule cm, InferenceFamily? f, Inference? inf) =>
        throw Seam.NotPorted("PropertyInferences__log_details");

    public static int Cmp(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        throw Seam.NotPorted("PropertyInferences__cmp");

    public static int ExplainContradiction(CompilerModule cm, InferenceFamily? f, Inference? A, Inference? B, int similarity, InferenceSubject? subj) =>
        throw Seam.NotPorted("PropertyInferences__explain_contradiction");

    public static Property? GetProperty(CompilerModule cm, Inference? i) =>
        throw Seam.NotPorted("PropertyInferences__get_property");

    public static ParseNode? GetValue(CompilerModule cm, Inference? i) =>
        throw Seam.NotPorted("PropertyInferences__get_value");

    public static ParseNode? SetValueKind(CompilerModule cm, Inference? i, Kind? K) =>
        throw Seam.NotPorted("PropertyInferences__set_value_kind");

    public static int EitherOrState(CompilerModule cm, InferenceSubject? subj, Property? prn) =>
        throw Seam.NotPorted("PropertyInferences__either_or_state");

    public static int EitherOrStateWithoutInheritance(CompilerModule cm, InferenceSubject? subj, Property? prn, ref ParseNode? where) =>
        throw Seam.NotPorted("PropertyInferences__either_or_state_without_inheritance");

    public static int HasOrCanHave(CompilerModule cm, InferenceSubject? subj, Property? prn) =>
        throw Seam.NotPorted("PropertyInferences__has_or_can_have");

    public static void VerifyPropStates(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("PropertyInferences__verify_prop_states");

    public static ParseNode? ValueOf(CompilerModule cm, InferenceSubject? subj, Property? prn) =>
        throw Seam.NotPorted("PropertyInferences__value_of");

    public static ParseNode? ValueAndWhere(CompilerModule cm, InferenceSubject? subj, Property? prn, ref ParseNode? where) =>
        throw Seam.NotPorted("PropertyInferences__value_and_where");

    public static ParseNode? ValueAndWhereWithoutInheritance(CompilerModule cm, InferenceSubject? subj, Property? prn, ref ParseNode? where) =>
        throw Seam.NotPorted("PropertyInferences__value_and_where_without_inheritance");

    public static ParseNode? PvalReader(CompilerModule cm, InferenceSubject? subj, Property? prn, ref ParseNode? where, int inherit) =>
        throw Seam.NotPorted("PropertyInferences__pval_reader");
}
