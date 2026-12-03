// Ported from Inform 7, knowledge module: Chapter 5/Relation Inferences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>relation_inference_data</c>.</summary>
public sealed class RelationInferenceData : Allocated
{
    public InferenceSubject?[] TermsAsSubjects = new InferenceSubject?[2];
    public ParseNode?[] TermsAsValues = new ParseNode?[2];
}

public sealed partial class KnowledgeModule
{
    public InferenceFamily? RelationInf; // relation_inf
}

public static partial class RelationInferences
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("RelationInferences__start");

    public static Inference? New(CompilerModule cm, InferenceSubject? subj0, InferenceSubject? subj1, ParseNode? val0, ParseNode? val1) =>
        throw Seam.NotPorted("RelationInferences__new");

    public static void Draw(CompilerModule cm, BinaryPredicate? bp, InferenceSubject? subj0, InferenceSubject? subj1) =>
        throw Seam.NotPorted("RelationInferences__draw");

    public static void DrawSpec(CompilerModule cm, BinaryPredicate? bp, ParseNode? val0, ParseNode? val1) =>
        throw Seam.NotPorted("RelationInferences__draw_spec");

    public static void LogDetails(CompilerModule cm, InferenceFamily? f, Inference? inf) =>
        throw Seam.NotPorted("RelationInferences__log_details");

    public static int Cmp(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        throw Seam.NotPorted("RelationInferences__cmp");

    public static void GetTermSubjects(CompilerModule cm, Inference? i, ref InferenceSubject? subj1, ref InferenceSubject? infs2) =>
        throw Seam.NotPorted("RelationInferences__get_term_subjects");

    public static void GetTermSpecs(CompilerModule cm, Inference? i, ref ParseNode? val1, ref ParseNode? spec2) =>
        throw Seam.NotPorted("RelationInferences__get_term_specs");
}
