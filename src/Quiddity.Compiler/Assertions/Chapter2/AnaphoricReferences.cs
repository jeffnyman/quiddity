// Ported from Inform 7, assertions module: Chapter 2/Anaphoric References.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public static partial class Anaphora
{
    public static InferenceSubject? GetCurrentSubject(CompilerModule cm) =>
        cm.Assertions.GlobalPassState.SubjectOfSentences;

    public static InferenceSubject? GetCurrentObject(CompilerModule cm) =>
        cm.Assertions.GlobalPassState.ObjectOfSentences;

    public static int GetCurrentSubjectPlurality(CompilerModule cm) =>
        cm.Assertions.GlobalPassState.SubjectSeemsToBePlural;

    public static void NewDiscussion(CompilerModule cm)
    {
        var gps = cm.Assertions.GlobalPassState;
        if (gps.SubjectOfSentences is not null)
            cm.Foundation.LogIf(AssertionsModule.PronounsDa, "[Forgotten subject of sentences: $j]\n",
                gps.SubjectOfSentences);
        if (gps.SubjectOfSentences is not null)
            cm.Foundation.LogIf(AssertionsModule.PronounsDa, "[Forgotten object of sentences: $j]\n",
                gps.ObjectOfSentences);
        gps.SubjectOfSentences = null;
        gps.ObjectOfSentences = null;
        gps.SubjectSeemsToBePlural = 0;
    }

    public static void ChangeDiscussionFromCoupling(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        InferenceSubject? infsy = null;
        var infsx = DiscussedAtNode(cm, px);
        var infsyFull = DiscussedAtNode(cm, py);
        if (Node.GetType(py) != Diagrams.KindNt) infsy = NodeSubject(py);
        ChangeDiscussionTopic(cm, infsx, infsy, infsyFull);
        if (Node.GetType(px) == Diagrams.AndNt) SubjectOfDiscussionAList(cm);
        if (Annotations.ReadInt(cm.Syntax.CurrentSentence, CoreModule.ClearsPronounsAnnot) != 0)
            NewDiscussion(cm);
    }

    public static void ChangeDiscussionTopic(CompilerModule cm, InferenceSubject? infsx, InferenceSubject? infsy, InferenceSubject? infsyFull)
    {
        var gps = cm.Assertions.GlobalPassState;
        var oldSub = gps.SubjectOfSentences;
        var oldObj = gps.ObjectOfSentences;
        gps.SubjectSeemsToBePlural = 0;
        var cs = cm.Syntax.CurrentSentence;
        if (Wordings.Length(Node.GetText(cs)) > 1)
            gps.NearStartOfExtension = 0;
        Annotations.WriteObject(cs, CoreModule.InterpretationOfSubjectAnnot, gps.SubjectOfSentences);

        if (Annotations.NodeHas(cs, CoreModule.ImplicitInCreationOfAnnot))
            return;
        if (Map.SubjectIsADirection(cm, infsx) != 0 &&
            (InstanceSubjects.ToObjectInstance(cm, infsx) is null ||
             InstanceSubjects.ToObjectInstance(cm, infsyFull) is not null)) infsx = null;
        if (infsx is not null) gps.SubjectOfSentences = infsx;
        if (infsy is not null && KindSubjects.ToKind(cm, infsy) is null)
            gps.ObjectOfSentences = infsy;
        else if (infsx is not null) gps.ObjectOfSentences = infsx;

        if (gps.SubjectOfSentences != oldSub)
            cm.Foundation.LogIf(AssertionsModule.PronounsDa, "[Changed subject of sentences to $j]\n",
                gps.SubjectOfSentences);
        if (gps.ObjectOfSentences != oldObj)
            cm.Foundation.LogIf(AssertionsModule.PronounsDa, "[Changed object of sentences to $j]\n",
                gps.ObjectOfSentences);
    }

    public static InferenceSubject? DiscussedAtNode(CompilerModule cm, ParseNode? pn)
    {
        InferenceSubject? infs = null;
        if (Node.GetType(pn) != Diagrams.KindNt) infs = NodeSubject(pn);
        if (Node.GetType(pn) == Diagrams.RelationshipNt && pn!.Down is not null &&
            Node.GetType(pn.Down) == Diagrams.ProperNounNt)
            infs = NodeSubject(pn.Down);
        if (Node.GetType(pn) == Diagrams.WithNt && pn!.Down is not null &&
            Node.GetType(pn.Down) == Diagrams.ProperNounNt)
            infs = NodeSubject(pn.Down);
        return infs;
    }

    public static void SubjectOfDiscussionAList(CompilerModule cm) =>
        cm.Assertions.GlobalPassState.SubjectSeemsToBePlural = 1;

    /// <summary>Upstream's <c>Node::get_subject</c>.</summary>
    internal static InferenceSubject? NodeSubject(ParseNode? pn) =>
        Annotations.ReadObject(pn, CoreModule.SubjectAnnot) as InferenceSubject;
}
