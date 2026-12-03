// Ported from Inform 7, assertions module: Chapter 2/Classifying Sentences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int AllowInOptionsFileSmft = 3; // ALLOW_IN_OPTIONS_FILE_SMFT
}

public sealed partial class AssertionsNonterminals
{
    private const string ClassifyingW = "inform7/assertions-module/Chapter 2/Classifying Sentences.w";

    private int NoPrimaryVerbDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        switch (r[0])
        {
            case 1:
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_RuleWithoutColon", ClassifyingW, 222),
                    "I can't find a verb that I know how to deal with, so can't do anything " +
                    "with this sentence. It looks as if it might be a rule definition",
                    "but if so then it is lacking the necessary colon (or comma). " +
                    "The punctuation style for rules is 'Rule conditions: do this; " +
                    "do that; do some more.' Perhaps you used a full stop instead " +
                    "of the colon?");
                break;
            case 2:
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_IfOutsidePhrase", ClassifyingW, 231),
                    "I can't find a verb that I know how to deal with. This looks like an 'if' " +
                    "phrase which has slipped its moorings",
                    "so I am ignoring it. ('If' phrases, like all other such " +
                    "instructions, belong inside definitions of rules or phrases - " +
                    "not as sentences which have no context. Maybe a full stop or a " +
                    "skipped line was accidentally used instead of semicolon, so that you " +
                    "inadvertently ended the last rule early?)");
                break;
            case 3:
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_NoSuchVerbComma", ClassifyingW, 242));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In the sentence %1, I can't find a verb that I know how to deal with. " +
                    "(I notice there's a comma here, which is sometimes used to abbreviate " +
                    "rules which would normally be written with a colon - for instance, " +
                    "'Before taking: say \"You draw breath.\"' can be abbreviated to 'Before " +
                    "taking, say...' - but that's only allowed for Before, Instead and " +
                    "After rules. I mention all this in case you meant this sentence " +
                    "as a rule in some rulebook, but used a comma where there should " +
                    "have been a colon ':'?)");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                break;
            case 4:
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_NoSuchVerbNumberedColon", ClassifyingW, 256));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In the sentence %1, I can't find a verb that I know how to deal with. " +
                    "I notice there's a colon ':' with a number either side of it - this might " +
                    "have led to confusion because the usual convention that ':' divides a " +
                    "rule or phrase from its definition does not apply in this case, to avoid " +
                    "potential confusion with times of day like '2:15 PM'. If you put a line " +
                    "break after the ':' and before the second number, though, you can make " +
                    "sure I'm definitely reading it as punctuation.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                break;
            case 5:
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_NoSuchVerb", ClassifyingW, 269));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In the sentence %1, I can't find a verb that I know how to deal with.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }

    private int NoPrimaryVerbDiagnosisTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        var cs = cm.Syntax.CurrentSentence;
        switch (r[0])
        {
            case 0:
            case 1:
                x = 0;
                xp = null;
                return Preform.FailNonterminal + Wordings.Delta(NoPrimaryVerbDiagnosisTail.RangeResult[1], w);
            case 2:
                if (Annotations.ReadInt(cs, CoreModule.VerbProblemIssuedAnnot) == 0)
                {
                    Annotations.WriteInt(cs, CoreModule.VerbProblemIssuedAnnot, 1);
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_NonPresentTense", ClassifyingW, 277),
                        "assertions about the initial state of play must be given in the " +
                        "present tense",
                        "so 'The cat is in the basket' is fine but not 'The cat has been in " +
                        "the basket'. Time is presumed to start only when the game begins, so " +
                        "there is no anterior state which we can speak of.");
                }
                break;
            case 3:
                if (Annotations.ReadInt(cs, CoreModule.VerbProblemIssuedAnnot) == 0)
                {
                    Annotations.WriteInt(cs, CoreModule.VerbProblemIssuedAnnot, 1);
                    StandardProblems.NegativeSentenceProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_NegatedVerb1", ClassifyingW, 288));
                }
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }

    private int AllowOfXC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AllowOfYC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: return Preform.FailNonterminal;
            case 2: break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class Classifying
{
    private const string SourceFile = "inform7/assertions-module/Chapter 2/Classifying Sentences.w";

    public static int SentenceIsTextual(CompilerModule cm, ParseNode? p)
    {
        if (Wordings.Length(Node.GetText(p)) == 1 &&
            cm.Words.Vocabulary.TestFlags(Wordings.FirstWn(Node.GetText(p)),
                Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0)
            return 1;
        return 0;
    }

    public static void Sentence(CompilerModule cm, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.ClassifiedAnnot) != 0) return;
        Annotations.WriteInt(p, CoreModule.ClassifiedAnnot, 1);
        var save = cm.Syntax.CurrentSentence;
        cm.Syntax.CurrentSentence = p;
        if (SentenceIsTextual(cm, p) == 0)
        {
            var W = Node.GetText(p);
            var tree = Task.SyntaxTree(cm)!;
            var pm = cm.Problems;
            var ln = cm.Linguistics;
            if (cm.Words.Preform.ParseNtAgainstWordRange(ln.Nonterminals.SentenceWithoutOccurrences, W) != 0)
            {
                var VP_PN = (ParseNode)cm.Words.Nonterminals.MostRecentResultP!;
                switch (Annotations.ReadInt(VP_PN, ln.Annot.LinguisticErrorHereAnnot))
                {
                    case Diagrams.TwoLikelihoodsLinError:
                        StandardProblems.SentenceProblem(pm, tree,
                            new Sigil("PM_TwoLikelihoods", SourceFile, 71),
                            "this sentence seems to have a likelihood qualification on both " +
                            "sides of the verb",
                            "which is not allowed. 'The black door certainly is usually open' " +
                            "might possibly be grammatical English in some idioms, but Inform " +
                            "doesn't like a sentence in this shape because the 'certainly' " +
                            "on one side of the verb and the 'usually' on the other are " +
                            "rival indications of certainty.");
                        break;
                }
                Quiddity.Syntax.SyntaxTree.Graft(tree, VP_PN, p);
                if (Quiddity.Syntax.SyntaxTree.IsTraceSet(tree)) cm.Foundation.Log("$T\n", p);

                // Check that this is allowed, if it occurs in the Options file
                if (Wordings.Within(Node.GetText(p), cm.Supervisor.OptionsFileWording))
                {
                    var sm = ln.Annot.SpecialMeaning.Get(p!.Down);
                    if (sm is null ||
                        SpecialMeanings.Call(sm, AssertionsModule.AllowInOptionsFileSmft, null!, null) == 0)
                    {
                        StandardProblems.UnlocatedProblem(pm, tree,
                            new Sigil("BelievedImpossible", SourceFile, 91),
                            "The options file placed in this installation of Inform's folder " +
                            "is incorrect, making use of a sentence form which isn't allowed " +
                            "in that situation. The options file is only allowed to contain " +
                            "use options, Test ... with..., and Release along with... " +
                            "instructions.");
                        return;
                    }
                }

                PropertySentences.LookForPropertyCreation(cm, p);

                // Check that this is not an assertion with mismatched brackets
                if (VP_PN.Next is not null && VP_PN.Next.Next is not null)
                {
                    if (cm.Words.Wordings.MismatchedBrackets(Node.GetText(VP_PN.Next)) ||
                        cm.Words.Wordings.MismatchedBrackets(Node.GetText(VP_PN.Next.Next)))
                    {
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteWording(pm, 2,
                            Wordings.OneWord(Wordings.LastWn(Node.GetText(VP_PN.Next)) + 1));
                        Quiddity.Problems.Problems.QuoteWording(pm, 3, Node.GetText(VP_PN.Next));
                        Quiddity.Problems.Problems.QuoteWording(pm, 4, Node.GetText(VP_PN.Next.Next));
                        StandardProblems.HandmadeProblem(pm, tree,
                            new Sigil("BelievedImpossible", SourceFile, 114));
                        if (Wordings.Nonempty(Node.GetText(VP_PN.Next.Next)))
                            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                "I must be misreading the sentence %1. The verb " +
                                "looks to me like '%2', but then the brackets don't " +
                                "match in what I have left: '%3' and '%4'.");
                        else
                            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                "I must be misreading the sentence %1. The verb " +
                                "looks to me like '%2', but then the brackets don't " +
                                "match in what I have left: '%3'.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        return;
                    }
                }

                // Check that this is not an assertion with mismatched text quotes
                {
                    var sm = ln.Annot.SpecialMeaning.Get(VP_PN);
                    if (sm is null
                        && Wordings.Length(Node.GetText(VP_PN.Next)) > 1
                        && cm.Words.Vocabulary.TestFlags(
                            Wordings.FirstWn(Node.GetText(VP_PN.Next)),
                            Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0)
                    {
                        StandardProblems.SentenceProblem(pm, tree,
                            new Sigil("PM_TextNotClosing", SourceFile, 150),
                            "it looks as if perhaps you did not intend that to read as a " +
                            "single sentence",
                            "and possibly the text in quotes was supposed to stand as " +
                            "as a sentence on its own? (The convention is that if text " +
                            "ends in a full stop, exclamation or question mark, perhaps " +
                            "with a close bracket or quotation mark involved as well, then " +
                            "that punctuation mark also closes the sentence to which the " +
                            "text belongs: but otherwise the words following the quoted " +
                            "text are considered part of the same sentence.)");
                        return;
                    }
                }
                if (VP_PN.Next is not null && VP_PN.Next.Next is not null &&
                    Diagrams.IsPossessiveRelationship(ln, VP_PN.Next.Next))
                {
                    if (!ReinterpretHas(cm, VP_PN)) return;
                }
                PluginCalls.NewAssertionNotify(cm, p);
            }
            else
            {
                cm.Foundation.Log("$T\n", p);
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.NoPrimaryVerbDiagnosis, W);
            }
        }
        cm.Syntax.CurrentSentence = save;
    }

    /// <summary>
    /// Reinterpret the presence of a property: returns false where upstream's code
    /// returns from the classification early.
    /// </summary>
    private static bool ReinterpretHas(CompilerModule cm, ParseNode VP_PN)
    {
        var px = VP_PN.Next!;
        var py = VP_PN.Next!.Next!.Down!;
        var ln = cm.Linguistics;
        if (Node.GetType(py) == Diagrams.CalledNt)
        {
            if (cm.Words.Wordings.Match(Node.GetText(py.Down!.Next), Node.GetText(py.Down)))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_SuperfluousCalled", SourceFile, 172),
                    "'called' should be used only when the name is different from the kind",
                    "so this sentence should be simplified. For example, 'A door has a " +
                    "colour called colour' should be written more simply as 'A door has " +
                    "a colour'; but 'called' can be used for something like 'A door has " +
                    "a number called the street number'.");
                return false;
            }
            Node.SetType(py, (uint)CoreModule.PropertycalledNt);
            if (Node.GetType(py.Down) == Diagrams.AndNt)
            {
                int L = Node.LeftEdgeOf(py.Down!),
                    R = Node.RightEdgeOf(py.Down!);
                cm.Words.Preform.ParseNtAgainstWordRange(ln.Nonterminals.NpArticled, Wordings.New(L, R));
                var pn = (ParseNode)cm.Words.Nonterminals.MostRecentResultP!;
                pn.Next = py.Down!.Next;
                py.Down = pn;
            }
            px.Next = Node.New(cm.Syntax, (uint)CoreModule.AllowedNt);
            px.Next.Down = py;
            var prohibited = cm.Words.Preform.ParseNtAgainstWordRange(
                cm.Assertions.Nonterminals.ProhibitedPropertyOwners, Node.GetText(px));
            if (prohibited == 0)
            {
                cm.Words.Preform.ParseNtAgainstWordRange(ln.Nonterminals.NpArticledList, Node.GetText(py.Down!.Next));
                py.Down!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            }
        }
        else
        {
            Node.SetType(py, Diagrams.PropertyListNt);
        }
        return true;
    }

    public static int AllowOf(CompilerModule cm, Wording XW, Wording YW)
    {
        var nts = cm.Assertions.Nonterminals;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nts.AllowOfX, XW) != 0 &&
            cm.Words.Preform.ParseNtAgainstWordRange(nts.AllowOfY, YW) != 0) return 1;
        return 0;
    }

    public static void PerformRefineryInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc)
    {
        var W = itc!.TextSupplyingTheCase;
        var p = Node.New(cm.Syntax, NodeType.SentenceNt);
        Node.SetText(p, W);
        Sentence(cm, p);
        cm.Foundation.Log("Classification:\n$T", p);
        if (p.Down is not null && p.Down.Next is not null && p.Down.Next.Next is not null)
        {
            var px = p.Down.Next;
            var py = px.Next;
            Refiner.RefineCoupling(cm, px, py, 1);
            cm.Foundation.Log("After creation:\n$T", p);
        }
    }
}
