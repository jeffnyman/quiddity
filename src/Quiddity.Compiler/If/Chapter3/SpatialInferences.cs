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
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Spatial Inferences.w", line);

    public static void Create(CompilerModule cm)
    {
        var m = cm.If;
        m.IsRoomInf = Inferences.NewFamily(cm, Str.Literal("is_room_inf"))!;
        m.IsRoomInf.Methods!.Add(KnowledgeModule.ExplainContradictionInfMtid,
            (InfExplainContradictionMethod)IsRoomExplainContradiction);

        m.ContainsThingsInf = Inferences.NewFamily(cm, Str.Literal("contains_things_inf"));

        m.ParentageInf = Inferences.NewFamily(cm, Str.Literal("parentage_inf"))!;
        m.ParentageInf.Methods!.Add(KnowledgeModule.LogDetailsInfMtid, (InfLogDetailsMethod)LogParentageInf);
        m.ParentageInf.Methods.Add(KnowledgeModule.CompareInfMtid, (InfCompareMethod)CmpParentageInf);
        m.ParentageInf.Methods.Add(KnowledgeModule.ExplainContradictionInfMtid,
            (InfExplainContradictionMethod)ParentageExplainContradiction);

        m.ParentageHereInf = Inferences.NewFamily(cm, Str.Literal("parentage_here_inf"))!;
        m.ParentageHereInf.Methods!.Add(KnowledgeModule.LogDetailsInfMtid, (InfLogDetailsMethod)LogParentageHere);
        m.ParentageHereInf.Methods.Add(KnowledgeModule.CompareInfMtid, (InfCompareMethod)CmpParentageHere);

        m.ParentageNowhereInf = Inferences.NewFamily(cm, Str.Literal("parentage_nowhere_inf"));

        m.PartOfInf = Inferences.NewFamily(cm, Str.Literal("part_of_inf"))!;
        m.PartOfInf.Methods!.Add(KnowledgeModule.LogDetailsInfMtid, (InfLogDetailsMethod)LogPartOf);
        m.PartOfInf.Methods.Add(KnowledgeModule.CompareInfMtid, (InfCompareMethod)CmpPartOf);
    }

    public static void InferIsRoom(CompilerModule cm, InferenceSubject? R, int certitude) =>
        Inferences.JoinInference(cm, Inferences.CreateInference(cm, cm.If.IsRoomInf, null, certitude), R);

    public static int IsRoomExplainContradiction(CompilerModule cm, InferenceFamily? f, Inference? A, Inference? B, int similarity, InferenceSubject? subj)
    {
        CoreStandardProblems.TwoSentencesProblem(cm, P("PM_WhenIsARoomNotARoom", 51),
            A!.InferredFrom,
            "this looks like a contradiction",
            "because apparently something would have to be both a room and not a " +
            "room at the same time.");
        return 1;
    }

    public static void InferContainsThings(CompilerModule cm, InferenceSubject? R, int certitude) =>
        Inferences.JoinInference(cm, Inferences.CreateInference(cm, cm.If.ContainsThingsInf, null, certitude), R);

    public static void InferParentage(CompilerModule cm, InferenceSubject? inner, int certitude, InferenceSubject? outer)
    {
        var data = cm.Foundation.Memory.Create<ParentageInferenceData>();
        data.Parent = InferenceSubjects.Divert(cm, outer);
        var i = Inferences.CreateInference(cm, cm.If.ParentageInf, data, certitude);
        Inferences.JoinInference(cm, i, inner);
    }

    public static void LogParentageInf(CompilerModule cm, InferenceFamily? f, Inference? inf)
    {
        var data = (ParentageInferenceData)inf!.Data!;
        if (data.Parent is not null) cm.Foundation.Log(" parent:$j", data.Parent);
    }

    private static int CmpParents(CompilerModule cm, InferenceSubject? p1, InferenceSubject? p2, Inference? i1, Inference? i2)
    {
        var c = Inferences.MeasureInfs(cm, p1) - Inferences.MeasureInfs(cm, p2);
        if (c > 0) return KnowledgeModule.CiDifferInContent;
        if (c < 0) return -KnowledgeModule.CiDifferInContent;
        c = Inferences.MeasureInf(cm, i1) - Inferences.MeasureInf(cm, i2);
        if (c > 0) return KnowledgeModule.CiDifferInCopyOnly;
        if (c < 0) return -KnowledgeModule.CiDifferInCopyOnly;
        return KnowledgeModule.CiIdentical;
    }

    public static int CmpParentageInf(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        CmpParents(cm, ((ParentageInferenceData)i1!.Data!).Parent, ((ParentageInferenceData)i2!.Data!).Parent, i1, i2);

    public static int ParentageExplainContradiction(CompilerModule cm, InferenceFamily? f, Inference? A, Inference? B, int similarity, InferenceSubject? subj)
    {
        if (GetInferredProgenitor(cm, A) != GetInferredProgenitor(cm, B))
        {
            var pm = cm.Problems;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, Inferences.WhereInferred(cm, A));
            Quiddity.Problems.Problems.QuoteSource(pm, 2, Inferences.WhereInferred(cm, B));
            CoreProblems.QuoteSubject(cm, 3, subj);
            CoreProblems.QuoteObject(cm, 4, GetInferredProgenitor(cm, A));
            CoreProblems.QuoteObject(cm, 5, GetInferredProgenitor(cm, B));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_SpatialContradiction", 112));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "You wrote %1, but also %2: that seems to be saying that the same " +
                "object (%3) must be in two different places (%4 and %5). This " +
                "looks like a contradiction. %P" +
                "This sometimes happens as a result of a sentence like 'Every person " +
                "carries a bag', when Inform doesn't know 'bag' as the name of any " +
                "kind - so that it makes only a single thing called 'bag', and then " +
                "the sentence looks as if it says everyone is carrying the same bag.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return 1;
        }
        return 0;
    }

    public static void InferParentageHere(CompilerModule cm, InferenceSubject? inner, int certitude, InferenceSubject? outer)
    {
        var data = cm.Foundation.Memory.Create<ParentageHereInferenceData>();
        data.Parent = InferenceSubjects.Divert(cm, outer);
        var i = Inferences.CreateInference(cm, cm.If.ParentageHereInf, data, certitude);
        Inferences.JoinInference(cm, i, inner);
    }

    public static void LogParentageHere(CompilerModule cm, InferenceFamily? f, Inference? inf)
    {
        var data = (ParentageHereInferenceData)inf!.Data!;
        if (data.Parent is not null) cm.Foundation.Log(" parent:$j", data.Parent);
    }

    public static int CmpParentageHere(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        CmpParents(cm, ((ParentageHereInferenceData)i1!.Data!).Parent, ((ParentageHereInferenceData)i2!.Data!).Parent, i1, i2);

    public static void InferIsNowhere(CompilerModule cm, InferenceSubject? R, int certitude) =>
        Inferences.JoinInference(cm, Inferences.CreateInference(cm, cm.If.ParentageNowhereInf, null, certitude), R);

    public static void InferPartOf(CompilerModule cm, InferenceSubject? inner, int certitude, InferenceSubject? outer)
    {
        var data = cm.Foundation.Memory.Create<PartOfInferenceData>();
        data.Parent = InferenceSubjects.Divert(cm, outer);
        var i = Inferences.CreateInference(cm, cm.If.PartOfInf, data, certitude);
        Inferences.JoinInference(cm, i, inner);
    }

    public static void LogPartOf(CompilerModule cm, InferenceFamily? f, Inference? inf)
    {
        var data = (PartOfInferenceData)inf!.Data!;
        if (data.Parent is not null) cm.Foundation.Log(" part-of:$j", data.Parent);
    }

    public static int CmpPartOf(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        CmpParents(cm, ((PartOfInferenceData)i1!.Data!).Parent, ((PartOfInferenceData)i2!.Data!).Parent, i1, i2);

    public static Instance? GetInferredProgenitor(CompilerModule cm, Inference? inf)
    {
        var m = cm.If;
        if (inf!.Family == m.ParentageInf)
            return InstanceSubjects.ToObjectInstance(cm, ((ParentageInferenceData)inf.Data!).Parent);
        if (inf.Family == m.ParentageHereInf)
            return InstanceSubjects.ToObjectInstance(cm, ((ParentageHereInferenceData)inf.Data!).Parent);
        if (inf.Family == m.PartOfInf)
            return InstanceSubjects.ToObjectInstance(cm, ((PartOfInferenceData)inf.Data!).Parent);
        return null;
    }
}
