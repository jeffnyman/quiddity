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
    public static void Start(CompilerModule cm)
    {
        var f = Inferences.NewFamily(cm, Str.Literal("relation_inf"))!;
        cm.Knowledge.RelationInf = f;
        f.Methods!.Add(KnowledgeModule.LogDetailsInfMtid, (InfLogDetailsMethod)LogDetails);
        f.Methods.Add(KnowledgeModule.CompareInfMtid, (InfCompareMethod)Cmp);
    }

    public static Inference? New(CompilerModule cm, InferenceSubject? subj0, InferenceSubject? subj1, ParseNode? val0, ParseNode? val1)
    {
        Inferences.ProtectedModelProcedure(cm);
        var data = cm.Foundation.Memory.Create<RelationInferenceData>();
        data.TermsAsSubjects[0] = InferenceSubjects.Divert(cm, subj0);
        data.TermsAsSubjects[1] = InferenceSubjects.Divert(cm, subj1);
        data.TermsAsValues[0] = val0;
        data.TermsAsValues[1] = val1;
        return Inferences.CreateInference(cm, cm.Knowledge.RelationInf, data, cm.Knowledge.PrevailingMood);
    }

    public static void Draw(CompilerModule cm, BinaryPredicate? bp, InferenceSubject? subj0, InferenceSubject? subj1)
    {
        var i = New(cm, subj0, subj1, null, null);
        Inferences.JoinInference(cm, i, RelationSubjects.FromBp(cm, bp));
    }

    public static void DrawSpec(CompilerModule cm, BinaryPredicate? bp, ParseNode? val0, ParseNode? val1)
    {
        if (val0 is null || val1 is null) InternalErrorException.Raise("malformed value relation", "inform7/knowledge-module/Chapter 5/Relation Inferences.w", 56);
        var i = New(cm, null, null, val0, val1);
        Inferences.JoinInference(cm, i, RelationSubjects.FromBp(cm, bp));
    }

    public static void LogDetails(CompilerModule cm, InferenceFamily? f, Inference? inf)
    {
        var data = (RelationInferenceData)inf!.Data!;
        var fm = cm.Foundation;
        if (data.TermsAsSubjects[0] is not null) fm.Log("-1:$j", data.TermsAsSubjects[0]);
        if (data.TermsAsSubjects[1] is not null) fm.Log("-2:$j", data.TermsAsSubjects[1]);
        if (data.TermsAsValues[0] is not null) fm.Log("-s1:$P", data.TermsAsValues[0]);
        if (data.TermsAsValues[1] is not null) fm.Log("-s2:$P", data.TermsAsValues[1]);
    }

    public static int Cmp(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2)
    {
        var data1 = (RelationInferenceData)i1!.Data!;
        var data2 = (RelationInferenceData)i2!.Data!;
        var c = Inferences.MeasureInfs(cm, data1.TermsAsSubjects[1]) - Inferences.MeasureInfs(cm, data2.TermsAsSubjects[1]);
        if (c > 0) return KnowledgeModule.CiDifferInTopic;
        if (c < 0) return -KnowledgeModule.CiDifferInTopic;
        c = Inferences.MeasureInfs(cm, data1.TermsAsSubjects[0]) - Inferences.MeasureInfs(cm, data2.TermsAsSubjects[0]);
        if (c > 0) return KnowledgeModule.CiDifferInTopic;
        if (c < 0) return -KnowledgeModule.CiDifferInTopic;
        c = Inferences.MeasurePn(cm, data1.TermsAsValues[1]) - Inferences.MeasurePn(cm, data2.TermsAsValues[1]);
        if (c > 0) return KnowledgeModule.CiDifferInTopic;
        if (c < 0) return -KnowledgeModule.CiDifferInTopic;
        c = Inferences.MeasurePn(cm, data1.TermsAsValues[0]) - Inferences.MeasurePn(cm, data2.TermsAsValues[0]);
        if (c > 0) return KnowledgeModule.CiDifferInTopic;
        if (c < 0) return -KnowledgeModule.CiDifferInTopic;
        c = Inferences.MeasureInf(cm, i1) - Inferences.MeasureInf(cm, i2);
        if (c > 0) return KnowledgeModule.CiDifferInCopyOnly;
        if (c < 0) return -KnowledgeModule.CiDifferInCopyOnly;
        return KnowledgeModule.CiIdentical;
    }

    public static void GetTermSubjects(CompilerModule cm, Inference? i, ref InferenceSubject? subj1, ref InferenceSubject? infs2)
    {
        if (i is null || i.Family != cm.Knowledge.RelationInf) InternalErrorException.Raise("not a relation inf", "inform7/knowledge-module/Chapter 5/Relation Inferences.w", 107);
        var data = (RelationInferenceData)i!.Data!;
        subj1 = data.TermsAsSubjects[0];
        infs2 = data.TermsAsSubjects[1];
    }

    public static void GetTermSpecs(CompilerModule cm, Inference? i, ref ParseNode? val1, ref ParseNode? spec2)
    {
        if (i is null || i.Family != cm.Knowledge.RelationInf) InternalErrorException.Raise("not a relation inf", "inform7/knowledge-module/Chapter 5/Relation Inferences.w", 115);
        var data = (RelationInferenceData)i!.Data!;
        val1 = data.TermsAsValues[0];
        spec2 = data.TermsAsValues[1];
    }
}
