// Ported from Inform 7, assertions module: Chapter 2/Passes through Major Nodes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>pass_state</c>.</summary>
public sealed class PassState
{
    public int Pass;
    public int NearStartOfExtension;
    public ParseNode? AssemblyPosition;
    public InferenceSubject? ObjectOfSentences;
    public InferenceSubject? SubjectOfSentences;
    public int SubjectSeemsToBePlural;
}

public sealed partial class AssertionsModule
{
    public const int Pass1Smft = 1; // PASS_1_SMFT
    public const int Pass2Smft = 2; // PASS_2_SMFT

    public PassState GlobalPassState = new() { Pass = -1 }; // global_pass_state
}

public static partial class MajorNodes
{
    private const string SourceFile = "inform7/assertions-module/Chapter 2/Passes through Major Nodes.w";

    public static void PrePass(CompilerModule cm) => Traverse(cm, 0);

    public static void Pass1(CompilerModule cm) => Traverse(cm, 1);

    public static void Pass2(CompilerModule cm) => Traverse(cm, 2);

    public static void Traverse(CompilerModule cm, int pass)
    {
        var gps = cm.Assertions.GlobalPassState;
        gps.Pass = pass;
        gps.NearStartOfExtension = 0;
        gps.AssemblyPosition = null;
        gps.ObjectOfSentences = null;
        gps.SubjectOfSentences = null;
        gps.SubjectSeemsToBePlural = 0;
        var tree = Task.SyntaxTree(cm)!;
        Quiddity.Syntax.SyntaxTree.ClearTrace(tree);
        Anaphora.NewDiscussion(cm);

        ParseNode? last = null;
        Quiddity.Syntax.SyntaxTree.TraverseNodep(tree, (ParseNode p, ref ParseNode? l) => Visit(cm, p, ref l), ref last);

        if (pass == 1)
        {
            // Extend the pass to sentences needed when implicit kinds are set up
            var extras = last;
            Task.AddKindInventions(cm);
            cm.Syntax.CurrentSentence = extras;
            gps.AssemblyPosition = extras;
            gps.Pass = 0;
            Quiddity.Syntax.SyntaxTree.TraverseNodepFrom(extras, (ParseNode p, ref ParseNode? l) => Visit(cm, p, ref l), ref last);
            cm.Syntax.CurrentSentence = extras;
            gps.AssemblyPosition = extras;
            gps.Pass = 1;
            Quiddity.Syntax.SyntaxTree.TraverseNodepFrom(extras, (ParseNode p, ref ParseNode? l) => Visit(cm, p, ref l), ref last);
        }
        if (pass == 2)
        {
            // Extend pass 2 to sentences needed when implicit kinds are set up
            cm.Syntax.CurrentSentence = last;
            gps.AssemblyPosition = cm.Syntax.CurrentSentence;
            World.DeduceObjectInstanceKinds(cm);
            Quiddity.Syntax.SyntaxTree.TraverseNodepFrom(last, (ParseNode p, ref ParseNode? l) => Visit(cm, p, ref l), ref last);
        }
    }

    public static void Visit(CompilerModule cm, ParseNode? p, ref ParseNode? last)
    {
        var gps = cm.Assertions.GlobalPassState;
        var tree = Task.SyntaxTree(cm)!;
        gps.AssemblyPosition = cm.Syntax.CurrentSentence;
        last = p;
        var t = Node.GetType(p);
        var s = cm.Supervisor;
        if (Quiddity.Syntax.SyntaxTree.IsTraceSet(tree) && t != s.TraceNt)
            cm.Foundation.Log("\n[%W]\n", Node.GetText(p));

        if (t == NodeType.RootNt) { }
        else if (t == NodeType.HeadingNt)
        {
            Anaphora.NewDiscussion(cm);
            if (gps.Pass == 0)
                DialogueBeats.NoteHeading(cm, Quiddity.Supervisor.Headings.FromNode(s, p));
        }
        else if (t == NodeType.BeginhereNt)
        {
            Anaphora.NewDiscussion(cm);
            gps.NearStartOfExtension = 1;
        }
        else if (t == NodeType.EndhereNt)
        {
            Anaphora.NewDiscussion(cm);
            gps.NearStartOfExtension = 0;
        }
        else if (t == s.ImperativeNt)
        {
            // Pass through an IMPERATIVE node
            if (gps.Pass == 0)
                Quiddity.Syntax.SyntaxTree.TraverseRun(p, pn => ImperativeSubtrees.Accept(cm, pn), s.ImperativeNt);
        }
        else if (t == (uint)CoreModule.DefnContNt) { }
        else if (t == NodeType.SentenceNt) VisitSentence(cm, p!, tree);
        else if (t == s.TraceNt)
        {
            // Pass through a TRACE node
            Quiddity.Syntax.SyntaxTree.ToggleTrace(tree);
            TextStream? passName = null;
            switch (gps.Pass)
            {
                case 0: passName = Str.Literal("Pre-Pass"); break;
                case 1: passName = Str.Literal("Pass 1"); break;
                case 2: passName = Str.Literal("Pass 2"); break;
            }
            cm.Foundation.DebuggingLog.TracingOn(Quiddity.Syntax.SyntaxTree.IsTraceSet(tree), passName);
        }
        else if (t == s.TableNt)
        {
            if (gps.Pass == 0) Tables.CreateTable(cm, p);
        }
        else if (t == s.EquationNt)
        {
            if (gps.Pass == 0) Equations.NewAt(cm, p, 0);
        }
        else if (t == s.Inform6CodeNt)
        {
            if (gps.Pass == 2) InterventionRequests.Make(cm, p);
        }
        else if (t == s.BibliographicNt)
        {
            if (gps.Pass == 2) BibliographicData.BibliographicDataFn(cm, p);
        }
        else if (t == NodeType.DialogueCueNt)
        {
            if (gps.Pass == 0) DialogueBeats.New(cm, p);
            if (gps.Pass == 1) DialogueBeats.MakeTiedScene(cm, p);
        }
        else if (t == NodeType.DialogueChoiceNt)
        {
            if (gps.Pass == 0) DialogueChoices.New(cm, p);
        }
        else if (t == NodeType.DialogueLineNt)
        {
            if (gps.Pass == 0) DialogueLines.New(cm, p);
        }
        else if (t == (uint)CoreModule.InvocationListNt) { }
        else if (t == NodeType.UnknownNt) { }
        else
        {
            cm.Foundation.Log("$T\n", p);
            InternalErrorException.Raise("passed through major node of unexpected type", "inform7/assertions-module/Chapter 2/Passes through Major Nodes.w", 155);
        }
    }

    private static void VisitSentence(CompilerModule cm, ParseNode p, ParseNodeTree tree)
    {
        var gps = cm.Assertions.GlobalPassState;
        if (gps.Pass == 0)
        {
            Classifying.Sentence(cm, p);
            return;
        }
        if (Quiddity.Syntax.SyntaxTree.IsTraceSet(tree)) cm.Foundation.Log("$T", p);
        if (Annotations.ReadInt(p, Annotations.LanguageElementAnnot) == 0 &&
            Annotations.ReadInt(p, CoreModule.YouCanIgnoreAnnot) == 0)
        {
            if (Classifying.SentenceIsTextual(cm, p) != 0)
            {
                if (gps.Pass == 2)
                {
                    cm.Knowledge.PrevailingMood = Certainty.UnknownCe;
                    AssertionsAssertions.MakeAppearance(cm, p);
                }
            }
            else
            {
                if (p.Down is null) InternalErrorException.Raise("sentence misclassified", "inform7/assertions-module/Chapter 2/Passes through Major Nodes.w", 183);
                StandardProblems.NodalCheck(cm.Problems, tree, p.Down, Diagrams.VerbNt, SourceFile, 184);
                cm.Knowledge.PrevailingMood = Annotations.ReadInt(p.Down, cm.Linguistics.Annot.VerbalCertaintyAnnot);
                if (cm.Linguistics.Annot.SpecialMeaning.Get(p.Down) is not null)
                {
                    // Act on a special meaning
                    if (gps.Pass == 1) TrySpecialMeaning(cm, AssertionsModule.Pass1Smft, p.Down);
                    if (gps.Pass == 2) TrySpecialMeaning(cm, AssertionsModule.Pass2Smft, p.Down);
                }
                else
                {
                    // Act on a regular meaning
                    var px = p.Down!.Next;
                    var py = px!.Next;
                    if (gps.Pass > 1 || RefineParseTreeRefiner(cm, px, py))
                    {
                        if (Node.GetType(px) == Diagrams.DefectiveNounNt)
                        {
                            AssertionsAssertions.MakeExistential(cm, py);
                            if (Node.GetType(py) == Diagrams.WithNt)
                            {
                                px = py!.Down;
                                py = py.Down!.Next;
                                Annotations.WriteInt(cm.Syntax.CurrentSentence!.Down,
                                    cm.Linguistics.Annot.SentenceIsExistentialAnnot, 0);
                                AssertionsAssertions.MakeCoupling(cm, px, py);
                                Anaphora.ChangeDiscussionFromCoupling(cm, px, py);
                            }
                            else
                            {
                                Anaphora.ChangeDiscussionFromCoupling(cm, py, py);
                            }
                        }
                        else
                        {
                            AssertionsAssertions.MakeCoupling(cm, px, py);
                            Anaphora.ChangeDiscussionFromCoupling(cm, px, py);
                        }
                    }
                }
            }
        }
    }

    private static bool RefineParseTreeRefiner(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        Refiner.RefineCoupling(cm, px, py, 0) != 0;

    public static void TrySpecialMeaning(CompilerModule cm, int task, ParseNode? p) =>
        SpecialMeanings.Call(cm.Linguistics.Annot.SpecialMeaning.Get(p), task, p!, null);

    public static void ExtraSentence(CompilerModule cm, ParseNode? @new)
    {
        if (cm.Assertions.GlobalPassState.Pass >= 0) Classifying.Sentence(cm, @new);
    }

    public static int TraceParsing(CompilerModule cm, int A) =>
        Quiddity.Syntax.SyntaxTree.IsTraceSet(Task.SyntaxTree(cm)!) ? 1 : 0;
}
