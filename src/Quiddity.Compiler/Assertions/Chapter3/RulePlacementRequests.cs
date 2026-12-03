// Ported from Inform 7, assertions module: Chapter 3/Rule Placement Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int AnyRulePlacement = 1000001; // ANY_RULE_PLACEMENT
    public const int BadRulePlacement = 1000000; // BAD_RULE_PLACEMENT
}

public sealed partial class AssertionsNonterminals
{
    /// <summary>Upstream's Preform variable <c>&lt;&lt;rule:rel&gt;&gt;</c>.</summary>
    public Rule? RuleRel;

    private int ListedInSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            case 1: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NounphraseRuleListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = null; return cm.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; xp = Diagrams.NewAnd(cm.Linguistics, r[2], (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 2: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpRuleTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = Wordings.FirstWn(w); xp = rp[1]; break;
            case 1: x = Wordings.FirstWn(w); xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NounphraseRuleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewUnparsedNoun(Module!.Linguistics, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SubstitutesForSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = RulePlacement.NotApplicable; xp = rp[1]; break;
            case 1: x = 1; xp = rp[1]; ((ParseNode)rp[1]!).Next = (ParseNode?)rp[2]; break;
            case 2: x = 0; xp = rp[1]; ((ParseNode)rp[1]!).Next = (ParseNode?)rp[2]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SubstitutesForSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        RuleNameOrProblem(ref x, ref xp, r, rp, w);

    private int SubstitutesForSentenceObjectInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        RuleNameOrProblem(ref x, ref xp, r, rp, w);

    private int RuleNameOrProblem(ref int x, ref object? xp, int[] r, object?[] rp, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            case 1:
                RulePlacement.NoSuchRuleExistsProblem(Module!, w);
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int DoesNothingSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int DoesNothingSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        RuleNameOrProblem(ref x, ref xp, r, rp, w);

    private int ListedInSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        RuleNameOrProblem(ref x, ref xp, r, rp, w);

    private int ListedInSentenceObjectInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = AssertionsModule.AnyRulePlacement; break;
            case 1: x = AssertionsModule.MiddlePlacement + 1000 * AssertionsModule.InSide; xp = rp[1]; break;
            case 2: x = AssertionsModule.FirstPlacement + 1000 * AssertionsModule.InSide; xp = rp[1]; break;
            case 3: x = AssertionsModule.LastPlacement + 1000 * AssertionsModule.InSide; xp = rp[1]; break;
            case 4:
            case 5:
                {
                    var pm = cm.Problems;
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), RulePlacement.P("PM_CannotPlaceVeryFirst", 280));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In %1, you asked to change or impose a 'very first' or 'very last' " +
                        "rule for a rulebook. But those rules are restricted and can be written " +
                        "only alongside the rulebook itself, and cannot afterwards be changed " +
                        "with sentences like this one.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    x = AssertionsModule.BadRulePlacement;
                    break;
                }
            case 6: x = AssertionsModule.MiddlePlacement + 1000 * AssertionsModule.InsteadSide; xp = rp[2]; RuleRel = (Rule?)rp[1]; break;
            case 9: x = AssertionsModule.MiddlePlacement + 1000 * AssertionsModule.BeforeSide; xp = rp[2]; RuleRel = (Rule?)rp[1]; break;
            case 12: x = AssertionsModule.MiddlePlacement + 1000 * AssertionsModule.AfterSide; xp = rp[2]; RuleRel = (Rule?)rp[1]; break;
            case 7:
            case 10:
            case 13:
                RulePlacement.NoSuchRulebookPlacementProblem(cm, w);
                break;
            case 8:
            case 11:
            case 14:
                RulePlacement.NoSuchRuleExistsProblem(cm, w);
                x = 0;
                break;
            case 15:
            case 16:
            case 17:
                {
                    var pm = cm.Problems;
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), RulePlacement.P("PM_UnspecifiedRulebookPlacement", 291));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In %1, you didn't specify in which rulebook the rule was to " +
                        "be listed, only which existing rule it should go before or " +
                        "after.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    x = AssertionsModule.BadRulePlacement;
                    break;
                }
            case 18:
                RulePlacement.ImproperRulePlacementProblem(cm);
                x = AssertionsModule.BadRulePlacement;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int DestinationRulebookC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = rp[1]; break;
            case 1: RulePlacement.NoSuchRulebookPlacementProblem(Module!, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class RulePlacement
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/Rule Placement Requests.w";

    internal const int NotApplicable = 2;

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    internal static void NoSuchRuleExistsProblem(CompilerModule cm, Wording W)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_NoSuchRuleExists", 112));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "In %1, you gave '%2' where a rule was required.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    internal static void NoSuchRulebookPlacementProblem(CompilerModule cm, Wording W)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_NoSuchRulebookPlacement", 316));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "In %1, you gave '%2' where a rulebook was required.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    internal static void ImproperRulePlacementProblem(CompilerModule cm)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_ImproperRulePlacement", 305));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "In %1, you used the special verb 'to be listed' - which specifies " +
            "how rules are listed in rulebooks - in a way I didn't recognise. " +
            "The usual form is: 'The summer breeze rule is listed in the " +
            "meadow noises rulebook'.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    private static bool RuleList(CompilerModule cm, Wording SW) =>
        cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.NounphraseRuleList, SW) != 0;

    public static int ListedInSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (RuleList(cm, SW) &&
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.ListedInSentenceObject, OW) != 0)
                {
                    Annotations.WriteInt(V, CoreModule.RulePlacementSenseAnnot, cm.Words.Nonterminals.MostRecentResult);
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.TraverseForRuleFilingSmft:
                PlaceInRulebook(cm, V!.Next, V.Next!.Next,
                    Annotations.ReadInt(V, CoreModule.RulePlacementSenseAnnot));
                break;
        }
        return 0;
    }

    public static int SubstitutesForSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (RuleList(cm, SW) &&
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.SubstitutesForSentenceObject, OW) != 0)
                {
                    Annotations.WriteInt(V, CoreModule.RulePlacementSenseAnnot, cm.Words.Nonterminals.MostRecentResult);
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.TraverseForRuleFilingSmft:
                RequestSubstitute(cm, V!.Next, V.Next!.Next, V.Next.Next!.Next,
                    Annotations.ReadInt(V, CoreModule.RulePlacementSenseAnnot));
                break;
        }
        return 0;
    }

    public static void RequestSubstitute(CompilerModule cm, ParseNode? p1, ParseNode? p2, ParseNode? p3, int sense)
    {
        var nts = cm.Assertions.Nonterminals;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.SubstitutesForSentenceSubject, Node.GetText(p1));
        if (cm.Words.Nonterminals.MostRecentResult == 0) return;
        var newRule = (Rule?)cm.Words.Nonterminals.MostRecentResultP;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.SubstitutesForSentenceObjectInner, Node.GetText(p2));
        if (cm.Words.Nonterminals.MostRecentResult == 0) return;
        var oldRule = (Rule?)cm.Words.Nonterminals.MostRecentResultP;
        var CW = Wordings.EmptyWording;
        if (p3 is not null) CW = Node.GetText(p3);
        Rules.ImposeConstraint(cm, newRule, oldRule, CW, sense != 0 ? 0 : 1);
    }

    public static int DoesNothingSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (RuleList(cm, SW) &&
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.DoesNothingSentenceObject, OW) != 0)
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.TraverseForRuleFilingSmft:
                ConstrainEffect(cm, V!.Next, null, NotApplicable);
                break;
        }
        return 0;
    }

    public static int DoesNothingIfSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs) =>
        DoesNothingConditionally(cm, task, V, NPs, 0);

    public static int DoesNothingUnlessSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs) =>
        DoesNothingConditionally(cm, task, V, NPs, 1);

    private static int DoesNothingConditionally(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs, int sense)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[2] : Wordings.EmptyWording;
        var CW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (RuleList(cm, SW) &&
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.DoesNothingSentenceObject, OW) != 0)
                {
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, CW);
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.TraverseForRuleFilingSmft:
                ConstrainEffect(cm, V!.Next, V.Next!.Next, sense);
                break;
        }
        return 0;
    }

    public static void ConstrainEffect(CompilerModule cm, ParseNode? p1, ParseNode? p2, int sense)
    {
        if (Node.GetType(p1) == Diagrams.AndNt)
        {
            ConstrainEffect(cm, p1!.Down, p2, sense);
            ConstrainEffect(cm, p1.Down!.Next, p2, sense);
            return;
        }
        cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.DoesNothingSentenceSubject, Node.GetText(p1));
        if (cm.Words.Nonterminals.MostRecentResult == 0) return;
        var existingRule = (Rule?)cm.Words.Nonterminals.MostRecentResultP;
        if (p2 is not null)
            Rules.ImposeConstraint(cm, null, existingRule, Node.GetText(p2), sense);
        else
            Rules.ImposeConstraint(cm, null, existingRule, Wordings.EmptyWording, 0);
    }

    public static void PlaceInRulebook(CompilerModule cm, ParseNode? p1, ParseNode? p2, int sense)
    {
        if (Node.GetType(p1) == Diagrams.AndNt)
        {
            PlaceInRulebook(cm, p1!.Down, p2, sense);
            PlaceInRulebook(cm, p1.Down!.Next, p2, sense);
            return;
        }
        // Make single placement
        var f = cm.Foundation;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var nts = cm.Assertions.Nonterminals;
        f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Placement sentence (%d):\np1=$T\np2=$T\n", sense, p1, p2);
        int side, newRulePlacement;
        bool any;
        // Parse the wording to find how to place
        var pc = f.Errors.ProblemCount;
        nts.RuleRel = null;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.ListedInSentenceObjectInner, Node.GetText(p2));
        if (f.Errors.ProblemCount > pc || cm.Words.Nonterminals.MostRecentResult == AssertionsModule.BadRulePlacement) return;
        var givenRulebook = (Rulebook?)cm.Words.Nonterminals.MostRecentResultP;
        var relativeRule = nts.RuleRel;
        var pair = cm.Words.Nonterminals.MostRecentResult;
        any = false;
        if (pair == AssertionsModule.BadRulePlacement) return;
        if (pair == AssertionsModule.AnyRulePlacement)
        {
            any = true;
            if (sense == 1) { ImproperRulePlacementProblem(cm); return; }
            newRulePlacement = AssertionsModule.MiddlePlacement;
            side = AssertionsModule.InSide;
        }
        else
        {
            newRulePlacement = pair % 1000;
            side = pair / 1000;
        }
        cm.Words.Preform.ParseNtAgainstWordRange(nts.ListedInSentenceSubject, Node.GetText(p1));
        if (cm.Words.Nonterminals.MostRecentResult == 0) return;
        var givenRule = (Rule?)cm.Words.Nonterminals.MostRecentResultP;

        if (sense == 0 &&
            (newRulePlacement != AssertionsModule.MiddlePlacement || side != AssertionsModule.InSide))
        {
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            StandardProblems.HandmadeProblem(pm, tree, P("PM_BadRulePlacementNegation", 381));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "In %1, you used the special verb 'to be listed' - which specifies " +
                "how rules are listed in rulebooks - in a way too complicated to " +
                "be accompanied by 'not', so that the result was too vague. " +
                "The usual form is: 'The summer breeze rule is not listed in the " +
                "meadow noises rulebook'.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return;
        }
        if (any)
        {
            // Detach from all rulebooks
            foreach (var rb in f.Memory.LoopOver<Rulebook>()) Rulebooks.DetachRule(cm, rb, givenRule);
            return;
        }
        if (sense == 0)
        {
            // Detach only from this rulebook
            RTRulebooks.AffectedByPlacement(cm, givenRulebook, cm.Syntax.CurrentSentence);
            Rulebooks.DetachRule(cm, givenRulebook, givenRule);
            return;
        }
        var newRuleBooking = RuleBookings.New(cm, givenRule);
        Rules.SetKindFrom(cm, givenRule, givenRulebook);
        if (relativeRule is not null)
        {
            f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Relative to which = %W\n", relativeRule.Name);
            RTRulebooks.AffectedByPlacement(cm, givenRulebook, cm.Syntax.CurrentSentence);
            if (Rulebooks.RuleInRulebook(cm, relativeRule, givenRulebook) == 0)
            {
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, givenRulebook!.PrimaryName);
                Quiddity.Problems.Problems.QuoteWording(pm, 3, relativeRule.Name);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_PlaceWithMissingRule", 406));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In %1, you talk about the position of the rule '%3' " +
                    "in the rulebook '%2', but in fact that rule isn't in this " +
                    "rulebook, so the placing instruction makes no sense.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                return;
            }
        }
        Rulebooks.AttachRule(cm, givenRulebook, newRuleBooking, newRulePlacement,
            side, relativeRule);
    }
}
