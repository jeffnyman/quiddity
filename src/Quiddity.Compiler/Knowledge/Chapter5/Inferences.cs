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

// The methods of an inference family (upstream's LOG_DETAILS_INF_MTID and so on).
public delegate void InfLogDetailsMethod(CompilerModule cm, InferenceFamily? f, Inference? inf);
public delegate int InfCompareMethod(CompilerModule cm, InferenceFamily? f, Inference? inf1, Inference? inf2);
public delegate int InfExplainContradictionMethod(CompilerModule cm, InferenceFamily? f, Inference? A, Inference? B, int similarity, InferenceSubject? subj);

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
    /// <summary>Upstream's <c>PROTECTED_MODEL_PROCEDURE</c>.</summary>
    internal static void ProtectedModelProcedure(CompilerModule cm)
    {
        if (cm.Knowledge.AssertRecursionDepth == 0)
            InternalErrorException.Raise("protected model-affecting procedure used outside proposition assert");
    }

    public static Inference? CreateInference(CompilerModule cm, InferenceFamily? f, object? data, int certitude)
    {
        ProtectedModelProcedure(cm);
        if (f is null) InternalErrorException.Raise("inference orphaned", "inform7/knowledge-module/Chapter 5/Inferences.w", 33);
        if (certitude == Certainty.UnknownCe) certitude = Certainty.CertainCe;
        var newI = cm.Foundation.Memory.Create<Inference>();
        newI.Family = f;
        newI.Data = data;
        newI.Certainty = certitude;
        newI.InferredFrom = cm.Syntax.CurrentSentence;
        newI.DrawnDuringStage = World.CurrentBuildingStage(cm);
        newI.DrawnFromElsewhere = KnowledgeModule.InferenceDrawnFromSource;
        return newI;
    }

    public static InferenceFamily? GetInferenceType(CompilerModule cm, Inference? i) => i!.Family;

    public static ParseNode? WhereInferred(CompilerModule cm, Inference? i) => i!.InferredFrom;

    public static int GetCertainty(CompilerModule cm, Inference? i) => i!.Certainty;

    public static int DuringStage(CompilerModule cm, Inference? i) => i!.DrawnDuringStage;

    public static void RenderImpossible(CompilerModule cm, Inference? i) => i!.Certainty = Certainty.ImpossibleCe;

    public static int Cmp(CompilerModule cm, Inference? i1, Inference? i2)
    {
        if (i1 == i2) return KnowledgeModule.CiIdentical;
        if (i1 is null) return KnowledgeModule.CiDifferInExistence;
        if (i2 is null) return -KnowledgeModule.CiDifferInExistence;
        var c = MeasureFamily(cm, i1.Family) - MeasureFamily(cm, i2.Family);
        if (c > 0) return KnowledgeModule.CiDifferInFamily;
        if (c < 0) return -KnowledgeModule.CiDifferInFamily;
        c = FamilySpecificCmp(cm, i1, i2);
        if (c != 0) return c;
        c = MeasureInf(cm, i1) - MeasureInf(cm, i2);
        if (c > 0) return KnowledgeModule.CiDifferInCopyOnly;
        if (c < 0) return -KnowledgeModule.CiDifferInCopyOnly;
        return KnowledgeModule.CiIdentical;
    }

    public static int MeasureFamily(CompilerModule cm, InferenceFamily? F) => F is not null ? 1 + F.AllocationId : 0;

    public static int MeasureProperty(CompilerModule cm, Property? P) => P is not null ? 1 + P.AllocationId : 0;

    public static int MeasureInf(CompilerModule cm, Inference? I) => I is not null ? 1 + I.AllocationId : 0;

    public static int MeasureInfs(CompilerModule cm, InferenceSubject? IS) => IS is not null ? 1 + IS.AllocationId : 0;

    public static int MeasurePn(CompilerModule cm, ParseNode? N) => N is not null ? 1 + N.AllocationId : 0;

    public static void JoinInference(CompilerModule cm, Inference? inf, InferenceSubject? infs)
    {
        ProtectedModelProcedure(cm);
        if (inf is null) InternalErrorException.Raise("joining null inference", "inform7/knowledge-module/Chapter 5/Inferences.w", 187);
        if (infs is null) InternalErrorException.Raise("joining to null inference subject", "inform7/knowledge-module/Chapter 5/Inferences.w", 188);
        infs = InferenceSubjects.Divert(cm, infs);
        var SL = InferenceSubjects.GetInferences(cm, infs)!;
        var insertionPoint = 0;
        for (var ix = 0; ix < SL.Count; ix++)
        {
            var existing = SL[ix];
            var c = Cmp(cm, inf, existing);
            if (c == KnowledgeModule.CiIdentical) InternalErrorException.Raise("inference joined twice", "inform7/knowledge-module/Chapter 5/Inferences.w", 196);
            var levelOfDisagreement = Math.Abs(c);
            if (levelOfDisagreement > KnowledgeModule.CiDifferInTopic)
            {
                // Resolve this conflict
                var infSureness = Math.Abs(inf!.Certainty);
                var existingSureness = Math.Abs(existing.Certainty);
                if (existingSureness > infSureness)
                {
                    ReportInference(cm, inf, infs, "discarded (we already know better)");
                }
                else if (existingSureness < infSureness)
                {
                    SL[insertionPoint] = inf;
                    ReportInference(cm, inf, infs, "replaced existing less certain one");
                    PluginCalls.InferenceDrawn(cm, inf, infs);
                }
                else
                {
                    var contradictionFlag = 0;
                    // Determine whether the two inferences contradict each other
                    if (existing.Certainty > 0 && inf.Certainty > 0)
                    {
                        contradictionFlag = 0;
                        if (levelOfDisagreement == KnowledgeModule.CiDifferInContent ||
                            levelOfDisagreement == KnowledgeModule.CiDifferInBooleanContent)
                            contradictionFlag = 1;
                    }
                    if (existing.Certainty > 0 && inf.Certainty < 0)
                    {
                        contradictionFlag = 1;
                        if (levelOfDisagreement == KnowledgeModule.CiDifferInContent ||
                            levelOfDisagreement == KnowledgeModule.CiDifferInBooleanContent)
                            contradictionFlag = 0;
                    }
                    if (existing.Certainty < 0 && inf.Certainty > 0)
                    {
                        contradictionFlag = 1;
                        if (levelOfDisagreement == KnowledgeModule.CiDifferInContent ||
                            levelOfDisagreement == KnowledgeModule.CiDifferInBooleanContent)
                            contradictionFlag = 0;
                    }
                    if (existing.Certainty < 0 && inf.Certainty < 0)
                    {
                        contradictionFlag = 0;
                        if (levelOfDisagreement == KnowledgeModule.CiDifferInBooleanContent)
                            contradictionFlag = 1;
                    }
                    if (contradictionFlag != 0)
                    {
                        if (infSureness == Certainty.CertainCe)
                        {
                            // Issue a problem message for a contradiction
                            ReportInference(cm, inf, infs, "contradiction");
                            ReportInference(cm, existing, infs, "with");
                            if (ExplainContradiction(cm, existing, inf, levelOfDisagreement, infs) != 0)
                                return;
                            CoreStandardProblems.TwoSentencesProblem(cm,
                                KnowledgeSigils.P("PM_Contradiction", "Chapter 5/Inferences.w", 299),
                                existing.InferredFrom,
                                "this looks like a contradiction",
                                "which might be because I have misunderstood what was meant to be the subject " +
                                "of one or both of those sentences.");
                            return;
                        }
                        if (infSureness == Certainty.LikelyCe &&
                            InferenceSubjects.GetDefaultCertainty(cm, infs) == Certainty.LikelyCe)
                        {
                            // Replace an existing likely inference
                            SL[insertionPoint] = inf;
                            ReportInference(cm, inf, infs, "replaced existing also only likely one");
                            PluginCalls.InferenceDrawn(cm, inf, infs);
                            return;
                        }
                        ReportInference(cm, inf, infs, "discarded as a harmless contradiction");
                    }
                    else
                    {
                        ReportInference(cm, inf, infs, "discarded as redundant");
                    }
                }
                return;
            }
            if (c < 0)
            {
                SL.Insert(insertionPoint, inf!);
                ReportInference(cm, inf, infs, "drawn");
                PluginCalls.InferenceDrawn(cm, inf, infs);
                return;
            }
            insertionPoint++;
        }
        SL.Insert(insertionPoint, inf!);
        ReportInference(cm, inf, infs, "drawn");
        PluginCalls.InferenceDrawn(cm, inf, infs);
    }

    public static void ReportInference(CompilerModule cm, Inference? inf, InferenceSubject? infs, string? whatHappened) =>
        cm.Foundation.LogIf(KnowledgeModule.InferencesDa, ":::: %s: $j - $I\n", whatHappened, infs, inf);

    public static void LogFamily(CompilerModule cm, InferenceFamily? f) => LogFamilyTo(cm, cm.Foundation.DebugLog, f);

    private static void LogFamilyTo(CompilerModule cm, TextStream? OUT, InferenceFamily? f)
    {
        if (f is null) cm.Foundation.WriteTo(OUT, "<null inference family>");
        else cm.Foundation.WriteTo(OUT, "%S", f.LogName);
    }

    /// <summary>Upstream's <c>Inferences::log</c>, the <c>$I</c> logger: writes to the debugging log.</summary>
    public static void Log(CompilerModule cm, Inference? @in) => LogTo(cm, cm.Foundation.DebugLog, @in);

    /// <summary><c>$I</c> written to a given stream. Family-specific details are logged by the
    /// family's methods, which write to the debugging log, as upstream's do.</summary>
    public static void LogTo(CompilerModule cm, TextStream? OUT, Inference? @in)
    {
        var f = cm.Foundation;
        if (@in is null) { f.WriteTo(OUT, "<null-inference>"); return; }
        LogFamilyTo(cm, OUT, @in.Family);
        f.WriteTo(OUT, "-");
        switch (@in.Certainty)
        {
            case Certainty.ImpossibleCe: f.WriteTo(OUT, "Impossible "); break;
            case Certainty.UnlikelyCe: f.WriteTo(OUT, "Unlikely "); break;
            case Certainty.UnknownCe: f.WriteTo(OUT, "<No information> "); break;
            case Certainty.LikelyCe: f.WriteTo(OUT, "Likely "); break;
            case Certainty.CertainCe: f.WriteTo(OUT, "Certain "); break;
            default: f.WriteTo(OUT, "<unknown-certainty>"); break;
        }
        var save = f.DebugLog;
        f.DebugLog = OUT;
        try { LogFamilyDetails(cm, @in); }
        finally { f.DebugLog = save; }
    }

    public static InferenceFamily? NewFamily(CompilerModule cm, TextStream? name)
    {
        var f = cm.Foundation.Memory.Create<InferenceFamily>();
        f.Methods = new MethodSet();
        f.LogName = Str.Duplicate(name);
        return f;
    }

    public static void LogFamilyDetails(CompilerModule cm, Inference? inf)
    {
        var fam = inf!.Family;
        fam?.Methods?.VoidCall<InfLogDetailsMethod>(KnowledgeModule.LogDetailsInfMtid, fn => fn(cm, fam, inf));
    }

    public static int FamilySpecificCmp(CompilerModule cm, Inference? inf1, Inference? inf2)
    {
        var fam = inf1!.Family;
        return fam?.Methods?.IntCall<InfCompareMethod>(KnowledgeModule.CompareInfMtid, fn => fn(cm, fam, inf1, inf2)) ?? 0;
    }

    public static int ExplainContradiction(CompilerModule cm, Inference? A, Inference? B, int similarity, InferenceSubject? subj)
    {
        var fam = A!.Family;
        return fam?.Methods?.IntCall<InfExplainContradictionMethod>(KnowledgeModule.ExplainContradictionInfMtid,
            fn => fn(cm, fam, A, B, similarity, subj)) ?? 0;
    }
}
