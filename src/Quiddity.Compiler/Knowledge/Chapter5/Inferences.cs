// Ported from Inform 7, knowledge module: Chapter 5/Inferences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>inference</c>.</summary>
public sealed class Inference : Allocated
{
    public InferenceFamily? Family;
    public object? Data;
    public int Certainty;
    public ParseNode? InferredFrom;
    public int DrawnDuringStage;
    public int DrawnFromElsewhere;
}

/// <summary>Upstream's <c>inference_family</c>.</summary>
public sealed class InferenceFamily : Allocated
{
    public MethodSet? Methods;
    public TextStream? LogName;
}

public sealed partial class KnowledgeModule
{
    public const int InferenceDrawnFromSource = 0; // INFERENCE_DRAWN_FROM_SOURCE
    public const int InferenceDrawnFromMetadata = 1; // INFERENCE_DRAWN_FROM_METADATA
    public const int InferenceDrawnFromDate = 2; // INFERENCE_DRAWN_FROM_DATE
    public const int InferenceDrawnFromIfid = 3; // INFERENCE_DRAWN_FROM_IFID
    public const int InferenceDrawnFromCompiler = 4; // INFERENCE_DRAWN_FROM_COMPILER
    public const int CiDifferInExistence = 1; // CI_DIFFER_IN_EXISTENCE
    public const int CiDifferInFamily = 2; // CI_DIFFER_IN_FAMILY
    public const int CiDifferInTopic = 3; // CI_DIFFER_IN_TOPIC
    public const int CiDifferInBooleanContent = 4; // CI_DIFFER_IN_BOOLEAN_CONTENT
    public const int CiDifferInContent = 5; // CI_DIFFER_IN_CONTENT
    public const int CiDifferInCopyOnly = 6; // CI_DIFFER_IN_COPY_ONLY
    public const int CiIdentical = 0; // CI_IDENTICAL
    public const int LogDetailsInfMtid = 100; // LOG_DETAILS_INF_MTID
    public const int CompareInfMtid = 101; // COMPARE_INF_MTID
    public const int ExplainContradictionInfMtid = 102; // EXPLAIN_CONTRADICTION_INF_MTID
    public const int NoDefinedSourceValues = 1; // NO_DEFINED_SOURCE_VALUES
}

public static partial class Inferences
{
    public static Inference? CreateInference(CompilerModule cm, InferenceFamily? f, object? data, int certitude) =>
        throw Seam.NotPorted("Inferences__create_inference");

    public static InferenceFamily? GetInferenceType(CompilerModule cm, Inference? i) =>
        throw Seam.NotPorted("Inferences__get_inference_type");

    public static ParseNode? WhereInferred(CompilerModule cm, Inference? i) =>
        throw Seam.NotPorted("Inferences__where_inferred");

    public static int GetCertainty(CompilerModule cm, Inference? i) =>
        throw Seam.NotPorted("Inferences__get_certainty");

    public static int DuringStage(CompilerModule cm, Inference? i) =>
        throw Seam.NotPorted("Inferences__during_stage");

    public static void RenderImpossible(CompilerModule cm, Inference? i) =>
        throw Seam.NotPorted("Inferences__render_impossible");

    public static int Cmp(CompilerModule cm, Inference? i1, Inference? i2) =>
        throw Seam.NotPorted("Inferences__cmp");

    public static int MeasureFamily(CompilerModule cm, InferenceFamily? F) =>
        throw Seam.NotPorted("Inferences__measure_family");

    public static int MeasureProperty(CompilerModule cm, Property? P) =>
        throw Seam.NotPorted("Inferences__measure_property");

    public static int MeasureInf(CompilerModule cm, Inference? I) =>
        throw Seam.NotPorted("Inferences__measure_inf");

    public static int MeasureInfs(CompilerModule cm, InferenceSubject? IS) =>
        throw Seam.NotPorted("Inferences__measure_infs");

    public static int MeasurePn(CompilerModule cm, ParseNode? N) =>
        throw Seam.NotPorted("Inferences__measure_pn");

    public static void JoinInference(CompilerModule cm, Inference? inf, InferenceSubject? infs) =>
        throw Seam.NotPorted("Inferences__join_inference");

    public static void ReportInference(CompilerModule cm, Inference? inf, InferenceSubject? infs, string? whatHappened) =>
        throw Seam.NotPorted("Inferences__report_inference");

    public static void LogFamily(CompilerModule cm, InferenceFamily? f) =>
        throw Seam.NotPorted("Inferences__log_family");

    public static void Log(CompilerModule cm, Inference? @in) =>
        throw Seam.NotPorted("Inferences__log");

    public static InferenceFamily? NewFamily(CompilerModule cm, TextStream? name) =>
        throw Seam.NotPorted("Inferences__new_family");

    public static void LogFamilyDetails(CompilerModule cm, Inference? inf) =>
        throw Seam.NotPorted("Inferences__log_family_details");

    public static int FamilySpecificCmp(CompilerModule cm, Inference? inf1, Inference? inf2) =>
        throw Seam.NotPorted("Inferences__family_specific_cmp");

    public static int ExplainContradiction(CompilerModule cm, Inference? A, Inference? B, int similarity, InferenceSubject? subj) =>
        throw Seam.NotPorted("Inferences__explain_contradiction");
}
