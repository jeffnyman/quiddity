// Ported from Inform 7, values module: Chapter 5/Dash.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using LP = Quiddity.Problems.Problems;
using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>inv_token_problem_token</c>.</summary>
public sealed class InvTokenProblemToken : Allocated
{
    public Wording ProblematicText;
    public ParseNode? AsParsed;
    public int AlreadyDescribed;
    public int NewName;
}

public sealed partial class ValuesModule
{
    public const int IssueProblemsDmode = 1; // ISSUE_PROBLEMS_DMODE
    public const int IssueLocalProblemsDmode = 2; // ISSUE_LOCAL_PROBLEMS_DMODE
    public const int IssueGrossProblemsDmode = 4; // ISSUE_GROSS_PROBLEMS_DMODE
    public const int IssueInterestingProblemsDmode = 8; // ISSUE_INTERESTING_PROBLEMS_DMODE
    public const int AbsoluteSilenceDmode = 16; // ABSOLUTE_SILENCE_DMODE
    public const int MaxDashRecursion = 10000; // MAX_DASH_RECURSION
    public const int SayUtshape = 1; // SAY_UTSHAPE
    public const int ListUtshape = 2; // LIST_UTSHAPE
    public const int NoUtshape = 3; // NO_UTSHAPE
    public const int InvalidCpBit = 1; // INVALID_CP_BIT
    public const int WhenwhileCpBit = 2; // WHENWHILE_CP_BIT
    public const int PassedDashflag = 1; // PASSED_DASHFLAG
    public const int UnprovenDashflag = 2; // UNPROVEN_DASHFLAG
    public const int GrosslyFailedDashflag = 4; // GROSSLY_FAILED_DASHFLAG
    public const int TestedDashflag = 8; // TESTED_DASHFLAG
    public const int InterestinglyFailedDashflag = 16; // INTERESTINGLY_FAILED_DASHFLAG

    public int DashMode = 1 /* ISSUE_PROBLEMS_DMODE */; // dash_mode

    /// <summary>
    /// Upstream's <c>kind_of_var_to_create</c>, a pointer to a <c>kind *</c> variable: here a
    /// one-element array standing for that variable, or null.
    /// </summary>
    public Kind?[]? KindOfVarToCreate; // kind_of_var_to_create
    public int DashRecursionCount; // dash_recursion_count
    public int NoGrossProblemsThrown; // no_gross_problems_thrown
    public int NoInterestingProblemsThrown; // no_interesting_problems_thrown
    public int InitialProblemCount; // initial_problem_count
    public int BacktracedProblemCount; // backtraced_problem_count
    public KindVariableDeclaration? MostRecentInterpretation; // most_recent_interpretation
    public ParseNode? DashAmbiguityList; // Dash_ambiguity_list
    public int UniqueDrCallIdentifier; // unique_DR_call_identifier
    public int DrCallCounter; // DR_call_counter
    public Wording PmBadIntermediateKindWording = Wordings.EmptyWording; // PM_BadIntermediateKind_wording
    public ParseNode? LastSpecFailingToValidate; // last_spec_failing_to_validate
    public Kind? LastKindFailingToValidate; // last_kind_failing_to_validate
    public Kind? LastKindFoundFailingToValidate; // last_kind_found_failing_to_validate
    public int VerboseCheckingState; // verbose_checking_state
    public List<object>? PackagesToLogInterFrom; // packages_to_log_inter_from
}

public static partial class Dash
{
    private const string DashW = "inform7/values-module/Chapter 5/Dash.w";
    private const int AlwaysMatch = QKinds.AlwaysMatch;
    private const int SometimesMatch = QKinds.SometimesMatch;
    private const int NeverMatch = QKinds.NeverMatch;

    private static Sigil Sig(string name, int line) => new(name, DashW, line);

    /// <summary>Upstream's <c>TEST_DASH_MODE</c>.</summary>
    private static bool TestMode(CompilerModule cm, int mode) => (cm.Values.DashMode & mode) != 0;

    /// <summary>The state which upstream's <c>BEGIN_DASH_MODE</c> saves and <c>END_DASH_MODE</c> restores.</summary>
    private readonly record struct SavedDashMode(int Mode, Kind?[]? KindOfVarToCreate, ParseNode? AmbiguityList);

    private static SavedDashMode BeginDashMode(CompilerModule cm) =>
        new(cm.Values.DashMode, cm.Values.KindOfVarToCreate, cm.Values.DashAmbiguityList);

    private static void EndDashMode(CompilerModule cm, SavedDashMode s)
    {
        cm.Values.DashMode = s.Mode;
        cm.Values.KindOfVarToCreate = s.KindOfVarToCreate;
        cm.Values.DashAmbiguityList = s.AmbiguityList;
    }

    private static Kind? KindRequiredByContext(ParseNode? p) =>
        (Kind?)Annotations.ReadObject(p, CoreModule.KindRequiredByContextAnnot);

    private static Kind? KindResulting(ParseNode? p) =>
        (Kind?)Annotations.ReadObject(p, CoreModule.KindResultingAnnot);

    private static IdBody? PhraseInvoked(ParseNode? p) =>
        (IdBody?)Annotations.ReadObject(p, CoreModule.PhraseInvokedAnnot);

    private static ParseNode? TokenToBeParsedAgainst(ParseNode? p) =>
        (ParseNode?)Annotations.ReadObject(p, CoreModule.TokenToBeParsedAgainstAnnot);

    private static Kind? KindOfValue(ParseNode? p) =>
        (Kind?)Annotations.ReadObject(p, CoreModule.KindOfValueAnnot);

    /// <summary>Upstream's <c>LOG_DASH</c>.</summary>
    private static void LogDash(CompilerModule cm, string stage, ParseNode? p) =>
        cm.Foundation.LogIf(cm.Kinds.MatchingDA, "[%d%s] %s $P\n",
            cm.Values.UniqueDrCallIdentifier,
            TestMode(cm, ValuesModule.IssueProblemsDmode) ? "" : "-silent", stage, p);

    /// <summary>Upstream's <c>LOG_DASH_LEFT</c>.</summary>
    private static void LogDashLeft(CompilerModule cm) =>
        cm.Foundation.LogIf(cm.Kinds.MatchingDA, "[%d%s] ",
            cm.Values.UniqueDrCallIdentifier,
            TestMode(cm, ValuesModule.IssueProblemsDmode) ? "" : "-silent");

    private static void LogIfMatching(CompilerModule cm, string format, params ReadOnlySpan<object?> args) =>
        cm.Foundation.LogIf(cm.Kinds.MatchingDA, format, args);

    public static int ProblemsHaveBeenIssued(CompilerModule cm)
    {
        if (cm.Values.InitialProblemCount < cm.Problems.ProblemCount) return 1;
        return 0;
    }

    public static int WorstCase(CompilerModule cm, int rv1, int rv2)
    {
        if (rv1 == NeverMatch || rv2 == NeverMatch) return NeverMatch;
        if (rv1 == SometimesMatch || rv2 == SometimesMatch) return SometimesMatch;
        return AlwaysMatch;
    }

    public static int CheckCondition(CompilerModule cm, ParseNode? p)
    {
        var cn = Node.New(cm.Syntax, (uint)CoreModule.ConditionContextNt);
        cn.Down = p;
        LogIfMatching(cm, "Dash (1): condition\n");
        return FunnelToLevel2(cm, cn, 0);
    }

    public static int CheckValue(CompilerModule cm, ParseNode? p, Kind? K)
    {
        var vn = Node.New(cm.Syntax, (uint)CoreModule.RvalueContextNt);
        if (K is not null) Annotations.WriteObject(vn, CoreModule.KindRequiredByContextAnnot, K);
        vn.Down = p;
        if (K is not null) LogIfMatching(cm, "Dash (1): value of kind %u\n", K);
        if (K is null) LogIfMatching(cm, "Dash (1): value\n");
        return FunnelToLevel2(cm, vn, 0);
    }

    public static int CheckValueSilently(CompilerModule cm, ParseNode? p, Kind? K)
    {
        var vn = Node.New(cm.Syntax, (uint)CoreModule.RvalueContextNt);
        if (K is not null) Annotations.WriteObject(vn, CoreModule.KindRequiredByContextAnnot, K);
        vn.Down = p;
        if (K is not null) LogIfMatching(cm, "Dash (1): value of kind %u\n", K);
        if (K is null) LogIfMatching(cm, "Dash (1): value\n");
        return FunnelToLevel2(cm, vn, 1);
    }

    public static int CheckInvl(CompilerModule cm, ParseNode? p)
    {
        LogIfMatching(cm, "Dash (1): invocation list '%W'\n", Node.GetText(p));
        LogIfMatching(cm, "p = $T\n", p);
        return FunnelToLevel2(cm, p, 0);
    }

    public static int FunnelToLevel2(CompilerModule cm, ParseNode? p, int silently)
    {
        var v = cm.Values;
        v.NoGrossProblemsThrown = 0;
        v.DashRecursionCount = 0;
        var saved = BeginDashMode(cm);
        if (silently == 0) v.DashMode |= ValuesModule.IssueProblemsDmode;
        v.InitialProblemCount = cm.Problems.ProblemCount;
        v.KindOfVarToCreate = null;
        Latticework.ShowFrameVariables(cm.Kinds);
        var rv = TypecheckRecursive(cm, p, null, 1);
        EndDashMode(cm, saved);
        return rv;
    }

    public static int TypecheckRecursive(CompilerModule cm, ParseNode? p, ParseNode? context, int considerAlternatives)
    {
        var v = cm.Values;
        var f = cm.Foundation;
        if (p is null) InternalErrorException.Raise("Dash on null node", "inform7/values-module/Chapter 5/Dash.w", 234);

        if (v.DashRecursionCount >= ValuesModule.MaxDashRecursion) return NeverMatch;
        v.DashRecursionCount++;

        var outerId = v.UniqueDrCallIdentifier;
        var problemCountBefore = cm.Problems.ProblemCount;
        v.UniqueDrCallIdentifier = v.DrCallCounter++;
        Streams.Indent(f.DebugLog);
        LogDash(cm, "(2)", p);
        var returnValue = TypecheckRecursiveInner(cm, p, context, considerAlternatives);

        switch (returnValue)
        {
            case AlwaysMatch: LogDashLeft(cm); LogIfMatching(cm, "== always\n"); break;
            case SometimesMatch: LogDashLeft(cm); LogIfMatching(cm, "== sometimes\n"); break;
            case NeverMatch: LogDashLeft(cm); LogIfMatching(cm, "== never\n"); break;
            default: InternalErrorException.Raise("impossible verdict from Dash", "inform7/values-module/Chapter 5/Dash.w", 250); break;
        }
        Streams.Outdent(f.DebugLog);

        if (cm.Problems.ProblemCount > problemCountBefore && considerAlternatives != 0)
            BacktrackAndExplain(cm, p!);

        v.UniqueDrCallIdentifier = outerId;
        return returnValue;
    }

    /// <summary>Upstream's paragraph "Consider adding further problem notes, if we have issued problems".</summary>
    private static void BacktrackAndExplain(CompilerModule cm, ParseNode p)
    {
        var v = cm.Values;
        if (cm.Problems.ProblemCount > v.BacktracedProblemCount)
        {
            if (p.Down is not null && Node.GetType(p) == (uint)CoreModule.InvocationListNt)
            {
                TextSubstitutions.ItIsNotWorthAdding(cm);
                ExplainInvocationListProblem(cm, p);
                TextSubstitutions.ItIsWorthAdding(cm);
                v.BacktracedProblemCount = cm.Problems.ProblemCount;
            }
        }
    }

    /// <summary>Upstream's paragraph "Backtrack and explain the problem, if we can".</summary>
    private static void ExplainInvocationListProblem(CompilerModule cm, ParseNode p)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        for (var inv = p.Down; inv is not null; inv = inv.NextAlternative) f.Log("$e\n", inv);

        var toShow = 0;
        for (var inv = p.Down; inv is not null; inv = inv.NextAlternative)
        {
            var idb = PhraseInvoked(inv);
            if (IDTypeData.IsASpareSayXPhrase(cm, idb!.TypeData) != 0) continue;
            toShow++;
        }

        var announce = true;
        var latest = LP.LatestSigil(pm);
        if (Str.EqWideString(latest, "PM_AllInvsFailed")) announce = false;

        if (announce)
        {
            LP.IssueProblemBegin(pm, tree, "*");
            if (toShow > 1)
                LP.IssueProblemSegment(pm, "I was trying to match one of these phrases:");
            else
                LP.IssueProblemSegment(pm, "I was trying to match this phrase:");
            LP.IssueProblemEnd(pm);
        }
        // Report on each of the possible invocations
        {
            var shown = 0;
            for (var inv = p.Down; inv is not null; inv = inv.NextAlternative)
            {
                var idb = PhraseInvoked(inv);
                if (IDTypeData.IsASpareSayXPhrase(cm, idb!.TypeData) != 0) continue;
                shown++;
                LP.QuoteNumber(pm, 1, shown);
                CoreProblems.QuoteInvocation(cm, 2, inv);
                if (!announce)
                {
                    LP.IssueProblemBegin(pm, tree, "***");
                    announce = true;
                }
                else
                {
                    LP.IssueProblemBegin(pm, tree, "****");
                }
                if (toShow > 1) LP.IssueProblemSegment(pm, "%1. %2");
                else LP.IssueProblemSegment(pm, "%2");
                LP.IssueProblemEnd(pm);
            }
        }
        var realFound = false;
        // Report on the recognised tokens
        {
            var any = false;
            foreach (var itpt in f.Memory.LoopOver<InvTokenProblemToken>())
                if (!Node.Is(itpt.AsParsed, NodeType.UnknownNt))
                    if (itpt.AlreadyDescribed == 0)
                    {
                        itpt.AlreadyDescribed = 1;
                        if (!any)
                        {
                            any = true;
                            LP.IssueProblemBegin(pm, tree, "*");
                            LP.IssueProblemSegment(pm, "I recognised:");
                            LP.IssueProblemEnd(pm);
                        }
                        ExplainRecognisedToken(cm, itpt, ref realFound);
                    }
        }
        // Report on the unrecognised tokens
        {
            var unknowns = 0;
            foreach (var itpt in f.Memory.LoopOver<InvTokenProblemToken>())
                if (Node.Is(itpt.AsParsed, NodeType.UnknownNt) && itpt.NewName == 0)
                    if (itpt.AlreadyDescribed == 0)
                    {
                        itpt.AlreadyDescribed = 1;
                        if (unknowns < 5)
                            LP.QuoteWordingTintedRed(pm, ++unknowns, itpt.ProblematicText);
                    }
            if (unknowns > 0)
            {
                LP.IssueProblemBegin(pm, tree, "*");
                var chunk = unknowns switch
                {
                    1 => "But I didn't recognise '%1'.",
                    2 => "But I didn't recognise '%1' or '%2'.",
                    3 => "But I didn't recognise '%1', '%2' or '%3'.",
                    4 => "But I didn't recognise '%1', '%2', '%3' or '%4'.",
                    _ => "But I didn't recognise '%1', '%2', '%3', '%4' and so on.",
                };
                LP.IssueProblemSegment(pm, chunk);
                LP.IssueProblemEnd(pm);
            }
        }
        // Report on the names not yet defined
        {
            var unknowns = 0;
            foreach (var itpt in f.Memory.LoopOver<InvTokenProblemToken>())
                if (Node.Is(itpt.AsParsed, NodeType.UnknownNt) && itpt.NewName != 0)
                    if (itpt.AlreadyDescribed == 0)
                    {
                        itpt.AlreadyDescribed = 1;
                        if (unknowns < 5)
                            LP.QuoteWordingTintedRed(pm, ++unknowns, itpt.ProblematicText);
                    }
            if (unknowns > 0)
            {
                LP.IssueProblemBegin(pm, tree, "*");
                var chunk = unknowns switch
                {
                    1 => "The name '%1' doesn't yet exist.",
                    2 => "The names '%1' and '%2' don't yet exist.",
                    3 => "The names '%1', '%2' and '%3' don't yet exist.",
                    4 => "The names '%1', '%2', '%3' and '%4' don't yet exist.",
                    _ => "The names '%1', '%2', '%3', '%4', and so on, don't yet exist.",
                };
                LP.IssueProblemSegment(pm, chunk);
                LP.IssueProblemEnd(pm);
            }
        }
        if (realFound)
        {
            LP.IssueProblemBegin(pm, tree, "*");
            LP.IssueProblemSegment(pm,
                " %PNote that Inform's kinds 'number' and 'real number' are not " +
                "interchangeable. A 'number' like 7 can be used where a 'real " +
                "number' is expected - it becomes 7.000 - but not vice versa. " +
                "Use 'R to the nearest whole number' if you want to make a " +
                "conversion.");
            LP.IssueProblemEnd(pm);
        }
    }

    /// <summary>Upstream's paragraph "Tell the author what we recognised this token as".</summary>
    private static void ExplainRecognisedToken(CompilerModule cm, InvTokenProblemToken itpt, ref bool realFound)
    {
        var pm = cm.Problems;
        LP.QuoteWordingTintedGreen(pm, 1, itpt.ProblematicText);
        CoreProblems.QuoteSpec(cm, 2, itpt.AsParsed);
        LP.IssueProblemBegin(pm, Task.SyntaxTree(cm), "****");
        if (Specifications.IsValue(cm, itpt.AsParsed) != 0)
        {
            var K = Specifications.ToKind(cm, itpt.AsParsed);
            var changed = false;
            K = QKinds.Substitute(cm.Kinds, K, null, ref changed, false);
            CoreProblems.QuoteKind(cm, 3, K);
            if (QKinds.Eq(K, cm.Kinds.KRealNumber)) realFound = true;
            if (Lvalues.IsLvalue(cm, itpt.AsParsed) != 0)
            {
                LP.IssueProblemSegment(pm, "%1 = %2, holding %3");
            }
            else if (Node.Is(itpt.AsParsed, (uint)CoreModule.PhraseToDecideValueNt))
            {
                var seg = "%1 = an instruction to work out %3";
                if (K is null) seg = "%1 = a phrase";
                var foundInvl = itpt.AsParsed!.Down;
                for (var inv = foundInvl; inv is not null; inv = inv.NextAlternative)
                {
                    cm.Foundation.Log("$e\n", inv);
                    if (ReadingPassed(cm, inv) == 0)
                    {
                        seg = "%1 = an instruction I think should work out %3, " +
                            "but which I can't make sense of";
                        for (var i = 0; i < Invocations.GetNoTokens(cm, inv); i++)
                        {
                            var tok = Invocations.GetTokenAsParsed(cm, inv, i);
                            if (Node.Is(tok, NodeType.UnknownNt))
                            {
                                LP.QuoteWording(pm, 4, Node.GetText(tok));
                                seg = "%1 = an instruction I think should work out %3, " +
                                    "but which I can't perform because '%4' doesn't make sense here";
                                break;
                            }
                        }
                    }
                }
                LP.IssueProblemSegment(pm, seg);
            }
            else
            {
                var seg = "%1 = %3";
                if (Rvalues.IsCONSTANTConstruction(cm, itpt.AsParsed, cm.Kinds.ConProperty) != 0)
                {
                    var prn = (Property?)Annotations.ReadObject(itpt.AsParsed, CoreModule.ConstantPropertyAnnot);
                    if (Properties.IsValueProperty(cm, prn) != 0)
                    {
                        var bp = ValueProperties.GetStoredRelation(cm, prn);
                        if (bp is not null)
                        {
                            seg = "%1 = %3, which is used to store %4, " +
                                "but is not the same thing as the relation itself";
                            CoreProblems.QuoteRelation(cm, 4, bp);
                        }
                    }
                }
                LP.IssueProblemSegment(pm, seg);
            }
        }
        else LP.IssueProblemSegment(pm, "%1 = %2");
        LP.IssueProblemEnd(pm);
    }

    /// <summary>Upstream's <c>THIS_IS_AN_ORDINARY_PROBLEM</c>: whether to go on and issue the problem.</summary>
    private static bool OrdinaryProblem(CompilerModule cm) => TestMode(cm, ValuesModule.IssueProblemsDmode);

    /// <summary>
    /// Upstream's <c>THIS_IS_A_GROSS_PROBLEM</c>: counts the problem, and says whether to go on
    /// and issue it.
    /// </summary>
    private static bool GrossProblem(CompilerModule cm)
    {
        cm.Values.NoGrossProblemsThrown++;
        return TestMode(cm, ValuesModule.IssueProblemsDmode) || TestMode(cm, ValuesModule.IssueGrossProblemsDmode);
    }

    /// <summary>Upstream's <c>THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM</c>.</summary>
    private static void GrosserThanGrossProblem(CompilerModule cm) => cm.Values.NoGrossProblemsThrown++;

    /// <summary>
    /// Upstream's <c>THIS_IS_AN_INTERESTING_PROBLEM</c>: sets the outcome to never, counts the
    /// problem, and says whether to issue it.
    /// </summary>
    private static bool InterestingProblem(CompilerModule cm, ref int outcome)
    {
        outcome = NeverMatch;
        cm.Values.NoInterestingProblemsThrown++;
        return TestMode(cm, ValuesModule.IssueInterestingProblemsDmode);
    }

    /// <summary>Upstream's <c>SWITCH_CONTEXT_AND_RECURSE</c>.</summary>
    private static int SwitchContextAndRecurse(CompilerModule cm, ParseNode p) => TypecheckRecursive(cm, p.Down, p, 1);

    public static int TypecheckRecursiveInner(CompilerModule cm, ParseNode? p, ParseNode? context, int considerAlternatives)
    {
        var pm = cm.Problems;
        LogDash(cm, "(3)", p);
        var nt = p!.NodeTypeId;
        if (nt == (uint)CoreModule.ConditionContextNt) return SwitchContextAndRecurse(cm, p);
        if (nt == (uint)CoreModule.RvalueContextNt) return SwitchContextAndRecurse(cm, p);
        if (nt == (uint)CoreModule.MatchingRvalueContextNt)
        {
            var rv = SwitchContextAndRecurse(cm, p);
            if (rv != NeverMatch)
                rv = WorstCase(cm, rv, CompatibleWithDescription(cm, p.Down, TokenToBeParsedAgainst(p)));
            return rv;
        }
        if (nt == (uint)CoreModule.SpecificRvalueContextNt)
        {
            var rv = SwitchContextAndRecurse(cm, p);
            if (rv != NeverMatch)
            {
                var K = Specifications.ToKind(cm, p.Down);
                if (!KindsBehaviour.UsesBlockValues(cm.Kinds, K) && Node.Is(p.Down, (uint)CoreModule.ConstantNt))
                {
                    var val = TokenToBeParsedAgainst(p);
                    if (Rvalues.CompareCONSTANT(cm, p.Down, val) == 0)
                    {
                        if (!OrdinaryProblem(cm)) return NeverMatch;
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, Node.GetText(p.Down));
                        CoreProblems.QuoteSpec(cm, 3, p.Down);
                        CoreProblems.QuoteSpec(cm, 4, val);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_NotExactValueWanted", 668));
                        LP.IssueProblemSegment(pm,
                            "In the sentence %1, I was expecting that '%2' would be the specific " +
                            "value '%4'.");
                        LP.IssueProblemEnd(pm);
                        return NeverMatch;
                    }
                }
                else
                {
                    rv = WorstCase(cm, rv, SometimesMatch);
                    LogIfMatching(cm, "dropping to sometimes level for value comparison\n");
                }
            }
            return rv;
        }
        if (nt == (uint)CoreModule.VoidContextNt)
        {
            var rv = SwitchContextAndRecurse(cm, p);
            if (rv != NeverMatch)
            {
                if (!Node.Is(p.Down, (uint)CoreModule.PhraseToDecideValueNt))
                {
                    if (!OrdinaryProblem(cm)) return NeverMatch;
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    LP.QuoteWording(pm, 2, Node.GetText(p.Down));
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("...", 679));
                    LP.IssueProblemSegment(pm,
                        "In the sentence %1, I was expecting that '%2' would be a phrase.");
                    LP.IssueProblemEnd(pm);
                    return NeverMatch;
                }
            }
            return rv;
        }
        if (nt == (uint)CoreModule.LvalueContextNt)
        {
            var rv = SwitchContextAndRecurse(cm, p);
            if (Lvalues.IsLvalue(cm, p.Down) == 0)
            {
                if (!OrdinaryProblem(cm)) return NeverMatch;
                LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                LP.QuoteWording(pm, 2, Node.GetText(p.Down));
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_ValueAsStorageItem", 622));
                LP.IssueProblemSegment(pm,
                    "You wrote %1, but '%2' is a value, not a place where a value is " +
                    "stored. " +
                    "%PFor example, if 'The tally is a number that varies.', then " +
                    "I can 'increment the tally', but I can't 'increment 37' - the " +
                    "number 37 is always what it is. Similarly, I can't 'increment " +
                    "the number of people'. Phrases like 'increment' work only on " +
                    "stored values, like values that vary, or table entries.");
                LP.IssueProblemEnd(pm);
                return NeverMatch;
            }
            return rv;
        }
        if (nt == (uint)CoreModule.LvalueTrContextNt)
        {
            var rv = SwitchContextAndRecurse(cm, p);
            if (!Node.Is(p.Down, (uint)CoreModule.TableEntryNt))
            {
                if (!OrdinaryProblem(cm)) return NeverMatch;
                LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                LP.QuoteWording(pm, 2, Node.GetText(p.Down));
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_ValueAsTableReference", 638));
                LP.IssueProblemSegment(pm,
                    "You wrote %1, but '%2' is a value, not a reference to an entry " +
                    "in a table.");
                LP.IssueProblemEnd(pm);
                return NeverMatch;
            }
            return rv;
        }
        if (nt == (uint)CoreModule.LvalueLocalContextNt)
        {
            var rv = SwitchContextAndRecurse(cm, p);
            if (!Node.Is(p.Down, (uint)CoreModule.LocalVariableNt))
            {
                if (TestMode(cm, ValuesModule.IssueLocalProblemsDmode))
                {
                    if (!OrdinaryProblem(cm)) return NeverMatch;
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    LP.QuoteWording(pm, 2, Node.GetText(p));
                    if (Specifications.IsKindLike(cm, p.Down) != 0)
                        LP.QuoteText(pm, 3, "a kind of value");
                    else
                        CoreProblems.QuoteKindOf(cm, 3, p.Down);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_ExistingVarNotFound", 654));
                    LP.IssueProblemSegment(pm,
                        "In the sentence %1, I was expecting that '%2' would be the " +
                        "name of a temporary value, but it turned out to be %3.");
                    LP.IssueProblemEnd(pm);
                }
                return NeverMatch;
            }
            return rv;
        }
        if (nt == (uint)CoreModule.NewLocalContextNt)
        {
            var K = KindRequiredByContext(p);
            var check = p.Down;
            if (Node.Is(check, NodeType.AmbiguityNt)) check = check!.Down;
            if (LocalVariables.PermitAsNewLocal(cm, check, 0) != 0)
            {
                if (cm.Values.KindOfVarToCreate is not null) cm.Values.KindOfVarToCreate[0] = K;
                return AlwaysMatch;
            }
            if (!OrdinaryProblem(cm)) return NeverMatch;
            LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            LP.QuoteWording(pm, 2, Node.GetText(p));
            if (Specifications.IsKindLike(cm, p.Down) != 0)
                LP.QuoteText(pm, 3, "a kind of value");
            else
                CoreProblems.QuoteKindOf(cm, 3, p.Down);
            CoreProblems.QuoteKind(cm, 4, K);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_KindOfVariable", 730));
            LP.IssueProblemSegment(pm,
                "In the sentence %1, I was expecting that '%2' would be a new " +
                "variable name (to hold %4), but it turned out to be %3.");
            LP.IssueProblemEnd(pm);
            return NeverMatch;
        }
        return TypecheckNonContextNode(cm, p, context, considerAlternatives);
    }

    /// <summary>Upstream's paragraph "Typecheck the node, which is not a context node" (the default case).</summary>
    private static int TypecheckNonContextNode(CompilerModule cm, ParseNode p, ParseNode? context, int considerAlternatives)
    {
        Kind? kindNeeded = null;
        var conditionContext = 0;
        if (context is not null)
        {
            kindNeeded = KindRequiredByContext(context);
            if (Node.Is(context, (uint)CoreModule.ConditionContextNt) ||
                Node.Is(context, (uint)CoreModule.LogicalAndNt) ||
                Node.Is(context, (uint)CoreModule.LogicalOrNt) ||
                Node.Is(context, (uint)CoreModule.LogicalNotNt) ||
                Node.Is(context, (uint)CoreModule.LogicalTenseNt))
                conditionContext = 1;
        }
        LogDash(cm, "(4)", p);

        var outcome = AlwaysMatch;
        if (considerAlternatives != 0 && p.NextAlternative is not null)
        {
            var r = ResolveAmbiguity(cm, ref p, context, kindNeeded, ref outcome, out var returned);
            if (returned) return r;
        }
        else
        {
            var nt = p.NodeTypeId;
            if (nt == (uint)CoreModule.PhraseToDecideValueNt)
            {
                outcome = TypecheckRecursive(cm, p.Down, context, 1);
            }
            else if (nt == (uint)CoreModule.InvocationListNt || nt == (uint)CoreModule.InvocationListSayNt ||
                nt == NodeType.AmbiguityNt)
            {
                if (p.Down is null)
                {
                    // Issue problem for an empty invocation list
                    if (!GrossProblem(cm)) return NeverMatch;
                    if (cm.Words.Preform.ParseNtAgainstWordRange(
                            cm.Values.Nonterminals.StructuralPhraseProblemDiagnosis, Node.GetText(p)) == 0)
                    {
                        if (cm.Words.Wordings.MismatchedBrackets(Node.GetText(p)))
                        {
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Sig("PM_UnpairedBrackets", 2076),
                                "this is a phrase which I don't recognise",
                                "perhaps because it uses brackets '(' and ')' or braces '{' and '}' " +
                                "in a way that doesn't make sense to me. Each open '(' or '{' has " +
                                "to have a matching ')' or '}'.");
                        }
                        else
                        {
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Sig("PM_UnknownPhrase", 2082),
                                "this is a phrase which I don't recognise",
                                "possibly because it is one you meant to define but never got round " +
                                "to, or because the wording is wrong (see the Phrasebook section of " +
                                "the Index to check). Alternatively, it may be that the text " +
                                "immediately previous to this was a definition whose ending, normally " +
                                "a full stop, is missing?");
                        }
                    }
                    return NeverMatch;
                }
                var saved = BeginDashMode(cm);
                cm.Values.DashAmbiguityList = p;
                outcome = TypecheckRecursive(cm, p.Down, context, 1);
                EndDashMode(cm, saved);
            }
            else if (nt == (uint)CoreModule.InvocationNt)
            {
                var r = TypecheckInvocation(cm, p, context, considerAlternatives, kindNeeded, ref outcome, out var returned);
                if (returned) return r;
            }
            else
            {
                var r = TypecheckOtherNode(cm, p, context, kindNeeded, conditionContext, ref outcome, out var returned);
                if (returned) return r;
            }
        }
        return outcome;
    }

    /// <summary>
    /// Upstream's paragraph "Resolve an ambiguous reading" (4A): returns with
    /// <paramref name="returned"/> set if upstream returns from the function here.
    /// </summary>
    private static int ResolveAmbiguity(CompilerModule cm, ref ParseNode p, ParseNode? context, Kind? kindNeeded,
        ref int outcome, out bool returned)
    {
        var v = cm.Values;
        var pm = cm.Problems;
        returned = true;
        LogDash(cm, "(4A)", p);
        var listOfPossibleReadings = new ParseNode?[ValuesModule.MaxInvocationsPerPhrase];
        var noOfPossibleReadings = 0;
        var noOfPassedReadings = 0;

        // (4A.a) Set up the list of possible readings
        {
            LogDash(cm, "(4A.a)", p);
            var defn = ImperativeFunctions.DefnBeingCompiled(cm);
            for (var pass = 1; pass <= 2; pass++)
                for (var alt = p; alt is not null; alt = alt.NextAlternative)
                {
                    var isInv = Node.Is(alt, (uint)CoreModule.InvocationNt) && PhraseInvoked(alt) != defn;
                    if (isInv != (pass == 1)) continue;
                    if (noOfPossibleReadings >= ValuesModule.MaxInvocationsPerPhrase)
                    {
                        if (!OrdinaryProblem(cm)) return NeverMatch;
                        LP.QuoteWording(pm, 1, Node.GetText(p));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_AmbiguitiesTooDeep", 845));
                        LP.IssueProblemSegment(pm,
                            "The phrase %1 is too complicated for me to disentangle without " +
                            "running very, very slowly as I check many ambiguities in it. There " +
                            "ought to be some way to simplify things for me?");
                        LP.IssueProblemEnd(pm);
                        return NeverMatch;
                    }
                    listOfPossibleReadings[noOfPossibleReadings++] = alt;
                    ClearFlags(cm, alt);
                }
            LogIfMatching(cm, "Resolving %d possible readings:\n", noOfPossibleReadings);
            for (var i = 0; i < noOfPossibleReadings; i++)
                LogIfMatching(cm, "Possibility (P%d) $e\n", i, listOfPossibleReadings[i]);
        }
        // (4A.b) Try each of the possible readings in turn
        {
            LogDash(cm, "(4A.b)", p);
            for (var reference = 0; reference < noOfPossibleReadings; reference++)
            {
                var inv = listOfPossibleReadings[reference];
                // Try this possible reading
                LogIfMatching(cm, "(P%d) Trying <%W>: $e\n", reference, Node.GetText(inv), inv);
                var saved = BeginDashMode(cm);
                v.DashMode &= ~ValuesModule.IssueProblemsDmode;
                var rv = TypecheckRecursive(cm, inv, context, 0);
                EndDashMode(cm, saved);
                SetFlag(cm, inv, ValuesModule.TestedDashflag);
                if (rv != NeverMatch)
                {
                    SetFlag(cm, inv, ValuesModule.PassedDashflag);
                    outcome = WorstCase(cm, outcome, rv);
                }
                LogIfMatching(cm, "(P%d) %s: $e\n", reference, VerdictToText(cm, inv), inv);

                if (TestFlag(cm, inv, ValuesModule.PassedDashflag) != 0)
                {
                    noOfPassedReadings++;
                    if (TestFlag(cm, inv, ValuesModule.UnprovenDashflag) == 0) break;
                }
                if (ProblemsHaveBeenIssued(cm) != 0) break;
            }
            LogIfMatching(cm, "List %s: ", noOfPassedReadings > 0 ? "passed" : "failed");
            for (var i = 0; i < noOfPossibleReadings; i++)
            {
                var inv = listOfPossibleReadings[i];
                LogIfMatching(cm, "%s ", QuickVerdictToText(cm, inv));
            }
            LogIfMatching(cm, "|\n");
        }
        if (ProblemsHaveBeenIssued(cm) != 0) return NeverMatch;
        if (noOfPassedReadings > 0)
        {
            LogDash(cm, "(4A.c)", p);
            // (4A.c.1) Winnow the reading list down to the survivors
            {
                LogDash(cm, "(4A.c.1)", p);
                var invocational = true;
                if (Node.Is(v.DashAmbiguityList, NodeType.AmbiguityNt)) invocational = false;

                LogIfMatching(cm, "Winnow %s from $T\n",
                    invocational ? "invocationally" : "regularly", v.DashAmbiguityList);

                if (invocational)
                {
                    var dubious = false;
                    for (var reference = 0; reference < noOfPossibleReadings; reference++)
                    {
                        var inv = listOfPossibleReadings[reference];
                        if (!Node.Is(inv, (uint)CoreModule.InvocationNt))
                            dubious = true;
                    }
                    if (dubious)
                    {
                        if (!OrdinaryProblem(cm)) return NeverMatch;
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteNumber(pm, 2, noOfPossibleReadings);
                        LP.QuoteWording(pm, 3, Node.GetText(listOfPossibleReadings[0]));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_DubiousAmbiguity", 991));
                        LP.IssueProblemSegment(pm,
                            "The phrase %1 is ambiguous in a way that I can't sort out. " +
                            "I can see %2 different meanings of '%3', and no good way to choose.");
                        LP.IssueProblemEnd(pm);
                        return NeverMatch;
                    }
                }

                if (invocational) v.DashAmbiguityList!.Down = null;

                ParseNode? lastSurvivor = null;
                for (var reference = 0; reference < noOfPossibleReadings; reference++)
                {
                    var inv = listOfPossibleReadings[reference]!;
                    inv.NextAlternative = null;
                    if (TestFlag(cm, inv, ValuesModule.PassedDashflag) != 0)
                    {
                        if (invocational)
                        {
                            if (lastSurvivor is not null) lastSurvivor.NextAlternative = inv;
                            else v.DashAmbiguityList!.Down = inv;
                            lastSurvivor = inv;
                        }
                        else
                        {
                            var link = v.DashAmbiguityList!.Next;
                            Node.Copy(v.DashAmbiguityList, inv);
                            v.DashAmbiguityList.Next = link;
                            v.DashAmbiguityList.NextAlternative = null;
                            break;
                        }
                    }
                }

                if (invocational)
                {
                    p = v.DashAmbiguityList!.Down!;
                    int nfi = -1;
                    var numberAmbiguity = false;
                    for (var inv = p; inv is not null; inv = inv.NextAlternative)
                        if (Node.Is(inv, (uint)CoreModule.InvocationNt))
                        {
                            var nti = Invocations.GetNoTokens(cm, inv);
                            if (nfi == -1) nfi = nti;
                            else if (nfi != nti) numberAmbiguity = true;
                        }

                    if (numberAmbiguity)
                    {
                        if (!OrdinaryProblem(cm)) return NeverMatch;
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_UnequalValueAmbiguity", 1009));
                        LP.IssueProblemSegment(pm,
                            "The phrase %1 is ambiguous in a way that I can't disentangle. " +
                            "It has more than one plausible interpretation, such that it " +
                            "would only be possible to tell which is valid at run-time: " +
                            "ordinarily that would be fine, but because the different " +
                            "interpretations are so different (and involve different " +
                            "numbers of values being used) there's no good way to cope. " +
                            "Try rewording one of the phrases which caused this clash: " +
                            "there's a good chance the problem will then go away.");
                        LP.IssueProblemEnd(pm);
                        return NeverMatch;
                    }
                }
                LogIfMatching(cm, "After winnowing, CS is $T\n", cm.Syntax.CurrentSentence);
            }
            // (4A.c.2) Set up any locals needed by the surviving invocations
            {
                LogDash(cm, "(4A.c.2)", p);
                for (var inv = p; inv is not null; inv = inv.NextAlternative)
                    if (Node.Is(inv, (uint)CoreModule.InvocationNt))
                        if (SetUpAnyLocalRequired(cm, inv) == NeverMatch)
                            return NeverMatch;
            }
        }
        else
        {
            // (4A.d) Issue a problem for every reading failing
            LogDash(cm, "(4A.d)", p);
            if (!OrdinaryProblem(cm)) return NeverMatch;
            if (InvocationLists.Length(cm, p) == 0) return NeverMatch;

            LogIfMatching(cm, "All possibilities failed: issuing problem\n");
            return Failed(cm, listOfPossibleReadings, noOfPossibleReadings, context, kindNeeded);
        }
        LogIfMatching(cm, "Ambiguity resolved to: $E", p);
        returned = false;
        return 0;
    }

    /// <summary>
    /// Upstream's paragraph "Typecheck an invocation" (4I): returns with
    /// <paramref name="returned"/> set if upstream returns from the function here.
    /// </summary>
    private static int TypecheckInvocation(CompilerModule cm, ParseNode p, ParseNode? context, int considerAlternatives,
        Kind? kindNeeded, ref int outcome, out bool returned)
    {
        var v = cm.Values;
        returned = true;
        LogDash(cm, "(4I)", p);
        var noGrossProblemsThrownBefore = v.NoGrossProblemsThrown;
        var noInterestingProblemsThrownBefore = v.NoInterestingProblemsThrown;
        var qualified = false;
        var inv = p;
        ParseInvocations.ParseWithinInv(cm, inv);
        SetFlag(cm, inv, ValuesModule.TestedDashflag);
        var idb = PhraseInvoked(inv);
        if (idb is not null)
        {
            Annotations.WriteObject(inv, CoreModule.KindResultingAnnot, IDTypeData.GetReturnKind(cm, idb.TypeData));

            if (outcome != NeverMatch) CheckArithmetic(cm, inv, idb, ref outcome);
            if (outcome != NeverMatch)
            {
                var r = CheckArguments(cm, p, inv, idb, context, ref outcome, ref qualified, out var ret);
                if (ret) return r;
            }
            if (outcome != NeverMatch) CheckKindVariables(cm, p, inv, idb, ref outcome);
            if (outcome != NeverMatch) CheckAssignment(cm, inv, idb, ref outcome);
            if (outcome != NeverMatch)
            {
                // (4I.e) Check the kind returned against the kind expected
                LogDash(cm, "(4I.e)", p);
                var outcomeTest = AlwaysMatch;
                if (kindNeeded is not null)
                {
                    LogIfMatching(cm, "Checking returned %u against desired %u\n", KindResulting(inv), kindNeeded);
                    outcomeTest = QKinds.Compatible(cm.Kinds, KindResulting(inv), kindNeeded);
                }
                switch (outcomeTest)
                {
                    case NeverMatch: outcome = NeverMatch; break;
                    case SometimesMatch: outcome = WorstCase(cm, outcome, SometimesMatch); break;
                }
            }
            if (outcome != NeverMatch)
            {
                // (4I.f) Check the phrase options
                LogDash(cm, "(4I.f)", p);
                if (outcome != NeverMatch && Annotations.ReadObject(inv, CoreModule.PhraseOptionsInvokedAnnot) is not null)
                {
                    var cso = PhraseOptions.ParseInvokedOptions(cm, inv,
                        TestMode(cm, ValuesModule.IssueProblemsDmode) ? 0 : 1);
                    if (cso == 0) outcome = NeverMatch;
                }
            }
            if (outcome != NeverMatch)
            {
                // (4I.g) Mark properties used in say phrases to be recorded as self
                LogDash(cm, "(4I.g)", p);
                if (IDTypeData.IsASayPhrase(cm, idb) != 0 &&
                    Invocations.GetNoTokens(cm, inv) == 1 &&
                    Lvalues.GetStorageForm(cm, Invocations.GetTokenAsParsed(cm, inv, 0)) == (uint)CoreModule.PropertyValueNt)
                {
                    Annotations.WriteInt(Invocations.GetTokenAsParsed(cm, inv, 0), CoreModule.RecordAsSelfAnnot, 1);
                    Invocations.MarkToSaveSelf(cm, inv);
                }
            }
            if (outcome != NeverMatch) CheckBlockContext(cm, p, idb, ref outcome);
            if (outcome != NeverMatch)
            {
                // (4I.i) Check for deprecated phrases
                if (cm.Core.GlobalCompilationSettings.NoDeprecatedFeatures != 0)
                {
                    LogDash(cm, "(4I.i)", p);
                    if (idb.TypeData.NowDeprecated != 0)
                    {
                        if (InterestingProblem(cm, ref outcome))
                        {
                            var pm = cm.Problems;
                            LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 1799));
                            LP.IssueProblemSegment(pm,
                                "'%1' uses a phrase which is now deprecated: you should rephrase " +
                                "to avoid the need for it. I'd normally allow this, but you have " +
                                "the 'Use no deprecated features' option set.");
                            LP.IssueProblemEnd(pm);
                        }
                    }
                }
            }

            if (outcome != NeverMatch && considerAlternatives != 0)
                outcome = WorstCase(cm, outcome, SetUpAnyLocalRequired(cm, inv));
        }

        if (outcome == NeverMatch)
        {
            // (4I.j) Note the failure
            LogDash(cm, "(4I.j) failure", p);
            if (v.NoGrossProblemsThrown > noGrossProblemsThrownBefore)
                SetFlag(cm, inv, ValuesModule.GrosslyFailedDashflag);
            else if (v.NoInterestingProblemsThrown > noInterestingProblemsThrownBefore)
                SetFlag(cm, inv, ValuesModule.InterestinglyFailedDashflag);
            if (considerAlternatives != 0 && TestMode(cm, ValuesModule.IssueProblemsDmode))
                FailedOne(cm, inv, context, kindNeeded);
        }
        else
        {
            // (4I.k) Note the success
            LogDash(cm, "(4I.k) success", p);
            SetFlag(cm, inv, ValuesModule.PassedDashflag);
            if (qualified)
            {
                SetFlag(cm, inv, ValuesModule.UnprovenDashflag);
                Invocations.MarkUnproven(cm, inv);
            }
            if (idb is not null)
            {
                var NW = ToPhraseFamily.DocRef(cm, idb.HeadOfDefn);
                if (Wordings.Nonempty(NW))
                {
                    var pds = Str.New();
                    cm.Foundation.WriteTo(pds, "%+W", Wordings.OneWord(Wordings.FirstWn(NW)));
                    if (cm.Foundation.DebuggingLog.AspectSwitchedOn(ValuesModule.PhraseUsageDa))
                        cm.Html.DocReferences.DocMarkUsed(pds, Wordings.FirstWn(Node.GetText(inv)));
                }
            }
        }
        returned = false;
        return 0;
    }

    /// <summary>Upstream's paragraph "(4I.a) Check arithmetic operations".</summary>
    private static void CheckArithmetic(CompilerModule cm, ParseNode inv, IdBody idb, ref int outcome)
    {
        var pm = cm.Problems;
        LogDash(cm, "(4I.a)", inv);
        if (IDTypeData.ArithmeticOperation(cm, idb) == KindsDimensions.TotalOperation)
        {
            LogDash(cm, "(4I.a.1)", inv);
            var P = Invocations.GetTokenAsParsed(cm, inv, 0);
            var rv = TypecheckRecursive(cm, P, null, 1);
            if (rv != NeverMatch && Rvalues.IsCONSTANTConstruction(cm, P, cm.Kinds.ConProperty) != 0)
            {
                var prn = Rvalues.ToProperty(cm, P);
                if (Properties.IsValueProperty(cm, prn) != 0)
                    Annotations.WriteObject(inv, CoreModule.KindResultingAnnot, ValueProperties.Kind(cm, prn));
                else
                {
                    if (InterestingProblem(cm, ref outcome))
                    {
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("PM_TotalEitherOr", 1126),
                            "this seems to be an attempt to total up an either/or property",
                            "and by definition such a property has nothing to total.");
                    }
                }
            }
            else
            {
                LogDash(cm, "(4I.a.1) failed as nonproperty", inv);
                if (QKinds.GetConstruct(KindOfValue(P)) == cm.Kinds.ConTableColumn)
                {
                    if (InterestingProblem(cm, ref outcome))
                    {
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("PM_TotalTableColumn", 1141),
                            "this seems to be an attempt to total up the column of a table",
                            "whereas it's only legal to use 'total' for properties.");
                    }
                }
                outcome = NeverMatch;
            }
        }
        else if (IDTypeData.IsArithmeticPhrase(cm, idb) != 0)
        {
            LogDash(cm, "(4I.a.2)", inv);
            var opNumber = IDTypeData.ArithmeticOperation(cm, idb);
            LogIfMatching(cm, "Arithmetic operation <op-%d>\n", opNumber);

            ParseNode? L, R;
            Kind? leftKind, rightKind, kindProduced;
            // Work out the kinds of the operands, and what we might produce
            L = Invocations.GetToken(cm, inv, 0);
            leftKind = FixArithmeticOperand(cm, L);
            if (KindsDimensions.ArithmeticOpIsUnary(opNumber))
            {
                R = null;
                rightKind = null;
            }
            else
            {
                R = Invocations.GetToken(cm, inv, 1);
                rightKind = FixArithmeticOperand(cm, R);
            }
            if ((leftKind is not null && !KindsBehaviour.IsQuasinumerical(cm.Kinds, leftKind)) ||
                (rightKind is not null && !KindsBehaviour.IsQuasinumerical(cm.Kinds, rightKind)))
                kindProduced = null;
            else
                kindProduced = KindsDimensions.ArithmeticOnKinds(cm.Kinds, leftKind, rightKind, opNumber);
            LogIfMatching(cm, "%u (~) %u = %u\n", leftKind, rightKind, kindProduced);

            if (kindProduced is not null) Annotations.WriteObject(inv, CoreModule.KindResultingAnnot, kindProduced);
            else
            {
                if (leftKind is not null && !QKinds.Eq(leftKind, cm.Kinds.KValue) &&
                    rightKind is not null && !QKinds.Eq(rightKind, cm.Kinds.KValue))
                {
                    if (InterestingProblem(cm, ref outcome))
                    {
                        cm.Foundation.Log("So the inv subtree is:\n$T\n", inv);
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, Node.GetText(L));
                        LP.QuoteWording(pm, 3, Node.GetText(R));
                        CoreProblems.QuoteKind(cm, 4, leftKind);
                        CoreProblems.QuoteKind(cm, 5, rightKind);
                        switch (opNumber)
                        {
                            case KindsDimensions.PlusOperation: LP.QuoteText(pm, 6, "adding"); LP.QuoteText(pm, 7, "to"); break;
                            case KindsDimensions.MinusOperation: LP.QuoteText(pm, 6, "subtracting"); LP.QuoteText(pm, 7, "from"); break;
                            case KindsDimensions.TimesOperation: LP.QuoteText(pm, 6, "multiplying"); LP.QuoteText(pm, 7, "by"); break;
                            case KindsDimensions.DivideOperation:
                            case KindsDimensions.RemainderOperation: LP.QuoteText(pm, 6, "dividing"); LP.QuoteText(pm, 7, "by"); break;
                            case KindsDimensions.ApproximateOperation: LP.QuoteText(pm, 6, "rounding"); LP.QuoteText(pm, 7, "to"); break;
                        }
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_BadArithmetic", 1204));
                        LP.IssueProblemSegment(pm,
                            "You wrote %1, but that seems to involve %6 %4 ('%2') %7 %5 ('%3'), " +
                            "which is not good arithmetic.");
                        LP.IssueProblemEnd(pm);
                    }
                }
                outcome = NeverMatch;
            }
        }
    }

    /// <summary>
    /// Upstream's paragraph "(4I.b) Check the arguments": returns with
    /// <paramref name="returned"/> set if upstream returns from the function here.
    /// </summary>
    private static int CheckArguments(CompilerModule cm, ParseNode p, ParseNode inv, IdBody idb, ParseNode? context,
        ref int outcome, ref bool qualified, out bool returned)
    {
        var pm = cm.Problems;
        var v = cm.Values;
        returned = true;
        if (IDTypeData.IsArithmeticPhrase(cm, idb) == 0)
        {
            LogDash(cm, "(4I.b)", p);
            var exitAtOnce = false;
            for (var i = 0; i < Invocations.GetNoTokens(cm, inv); i++)
            {
                LogIfMatching(cm, "(4I.b) trying argument %d (prior to this, best possible: %d)\n", i, outcome);
                Invocations.SetTokenCheckToDo(cm, inv, i, null);
                // Check the ith argument
                var ithSpec = idb.TypeData.TokenSequence[i].ToMatch;
                if (idb.TypeData.TokenSequence[i].Construct == AssertionsModule.KindNameIdtc && outcome != NeverMatch)
                {
                    // Check a name-of-kind argument
                    outcome = NeverMatch;
                    var ithToken = Invocations.GetTokenAsParsed(cm, inv, i);
                    LogIfMatching(cm, "(4I.b) thinking about reparsing: $P\n", ithToken);
                    var warnedAlready = false;
                    if (Node.Is(ithToken, NodeType.AmbiguityNt)) ithToken = ithToken!.Down;
                    if (Node.Is(ithToken, NodeType.UnknownNt) ||
                        Specifications.IsDescription(cm, ithToken) != 0 ||
                        Rvalues.IsCONSTANTConstruction(cm, ithToken, cm.Kinds.ConProperty) != 0 ||
                        Specifications.IsKindLike(cm, ithToken) != 0 ||
                        (IDTypeData.IsALetAssignment(cm, idb) == 0 &&
                            Node.Is(ithToken, (uint)CoreModule.PhraseToDecideValueNt)))
                    {
                        var W = Node.GetText(ithToken);
                        Kind? K = null;
                        ParseNode? reparsed = null;
                        var preform = cm.Words.Preform;
                        if (preform.ParseNtAgainstWordRange(v.Nonterminals.STypeExpression, W) != 0)
                            reparsed = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                        if (Specifications.IsKindLike(cm, reparsed) != 0)
                            K = Specifications.ToKind(cm, reparsed);
                        if (K is null && preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, W) != 0)
                            K = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                        if (K is null)
                        {
                            if (preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.ValuePropertyName, W) != 0 &&
                                ValueProperties.CoincidesWithKind(cm, (Property?)cm.Words.Nonterminals.MostRecentResultP) != 0)
                                K = ValueProperties.Kind(cm, (Property?)cm.Words.Nonterminals.MostRecentResultP);
                        }

                        LogIfMatching(cm, "(4I.b) reparsed as: %u (vs spec $P)\n", K, ithSpec);
                        if (K is not null && Specifications.IsKindLike(cm, ithSpec) != 0)
                        {
                            var ikind = Specifications.ToKind(cm, ithSpec);
                            if (KindsBehaviour.Definite(cm.Kinds, K))
                            {
                                if (QKinds.Compatible(cm.Kinds, K, ikind) == AlwaysMatch)
                                {
                                    LogIfMatching(cm, "(4I.b) allows name-of token: $P\n", reparsed);
                                    Invocations.SetTokenAsParsed(cm, inv, i, Node.Duplicate(reparsed!));
                                    outcome = AlwaysMatch;
                                }
                                else
                                {
                                    if (!OrdinaryProblem(cm)) return NeverMatch;
                                    warnedAlready = true;
                                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                                    LP.QuoteWording(pm, 2, W);
                                    CoreProblems.QuoteKind(cm, 3, ikind);
                                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_NameOfKindMismatch", 1357));
                                    LP.IssueProblemSegment(pm,
                                        "You wrote %1, but although '%2' is the name of a kind, " +
                                        "it isn't the name of a kind of %3, which this phrase needs.");
                                    LP.IssueProblemEnd(pm);
                                }
                            }
                            else
                            {
                                GrosserThanGrossProblem(cm);
                                warnedAlready = true;
                                LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                                LP.QuoteWording(pm, 2, W);
                                CoreProblems.QuoteKind(cm, 3, ikind);
                                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_BadLocalKOV", 1370));
                                LP.IssueProblemSegment(pm,
                                    "You wrote %1, but although '%2' is the name of a kind, " +
                                    "it isn't a definite kind and is instead a general " +
                                    "description which might apply to many different kinds. " +
                                    "(For example, 'let R be a relation' is vague because it doesn't " +
                                    "make clear what R will relate - 'let R be a relation of numbers' " +
                                    "would be fine.)");
                                LP.IssueProblemEnd(pm);
                            }
                        }
                    }
                    ithToken = Invocations.GetTokenAsParsed(cm, inv, i);
                    if (Specifications.IsKindLike(cm, ithToken) == 0 && !warnedAlready)
                    {
                        if (!OrdinaryProblem(cm)) return NeverMatch;
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, Node.GetText(ithToken));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_NameOfKindIsnt", 1388));
                        LP.IssueProblemSegment(pm,
                            "You wrote %1, but although '%2' does have a meaning, " +
                            "it isn't the name of a kind, which this phrase needs.");
                        LP.IssueProblemEnd(pm);
                    }
                }
                else
                {
                    var saveKcm = cm.Kinds.KindCheckerMode;
                    cm.Kinds.KindCheckerMode = Latticework.MatchKindVariablesAsUniversal;
                    var create = new Kind?[1];
                    var saved = BeginDashMode(cm);
                    v.DashMode &= ~ValuesModule.IssueProblemsDmode;
                    v.KindOfVarToCreate = create;
                    var rv = TypecheckRecursive(cm, Invocations.GetToken(cm, inv, i), context, 1);
                    EndDashMode(cm, saved);
                    switch (rv)
                    {
                        case NeverMatch:
                            LogIfMatching(cm, "(4I.b) on %W failed at token %d\n", Node.GetText(p), i);
                            outcome = NeverMatch;
                            if (ProblemsHaveBeenIssued(cm) != 0) exitAtOnce = true;
                            break;
                        case SometimesMatch:
                            LogIfMatching(cm, "(4I.b) on %W qualified at token %d\n", Node.GetText(p), i);
                            Invocations.SetTokenCheckToDo(cm, inv, i, ithSpec);
                            qualified = true;
                            break;
                    }
                    cm.Kinds.KindCheckerMode = saveKcm;
                    if (create[0] is not null)
                    {
                        if (CompileBlocksAndLines.CompilingSingleLineBlock(cm) != 0 &&
                            IDTypeData.IsALetAssignment(cm, idb) != 0)
                        {
                            if (InterestingProblem(cm, ref outcome))
                            {
                                LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_LetCreatedInIf", 1269));
                                LP.IssueProblemSegment(pm,
                                    "You wrote %1, but when a temporary value is created " +
                                    "inside an 'if ..., ...' or an 'otherwise ...', it only " +
                                    "lasts until that line is complete - which means it " +
                                    "can never be used for anything, because it goes away " +
                                    "as soon as created. To make something more durable, " +
                                    "create it before the 'if' or 'otherwise'.");
                                LP.IssueProblemEnd(pm);
                            }
                        }
                        Invocations.SetTokenVariableKind(cm, inv, i, create[0]);
                    }
                }
                if (exitAtOnce) break;
            }
            LogIfMatching(cm, "(4I.b) argument type matching %s\n", outcome == NeverMatch ? "failed" : "passed");
        }
        returned = false;
        return 0;
    }

    /// <summary>Upstream's paragraph "(4I.c) Check that any kind variables are consistent".</summary>
    private static void CheckKindVariables(CompilerModule cm, ParseNode p, ParseNode inv, IdBody idb, ref int outcome)
    {
        var v = cm.Values;
        var memory = cm.Foundation.Memory;
        LogDash(cm, "(4I.c)", p);
        var exitAtOnce = false;

        var kvdMarker = memory.Last<KindVariableDeclaration>();

        if (IDTypeData.ContainsVariables(cm, idb.TypeData) != 0)
        {
            var saveMostRecentInterpretation = v.MostRecentInterpretation;
            var saveKcm = cm.Kinds.KindCheckerMode;
            for (var pass = 1; pass <= 2; pass++)
            {
                LogIfMatching(cm, "(4I.c) prototype check pass %d\n", pass);
                if (cm.Foundation.DebuggingLog.AspectSwitchedOn(cm.Kinds.MatchingDA)) Latticework.ShowVariables(cm.Kinds);
                if (pass == 1) cm.Kinds.KindCheckerMode = Latticework.MatchKindVariablesInferringValues;
                else cm.Kinds.KindCheckerMode = Latticework.MatchKindVariablesAsValues;
                for (var i = 0; i < Invocations.GetNoTokens(cm, inv); i++)
                {
                    var Kt = IDTypeData.TokenKind(cm, idb.TypeData, i);
                    if (Kt is not null && idb.TypeData.TokenSequence[i].Construct != AssertionsModule.NewLocalIdtc)
                    {
                        var tokenSpec = Invocations.GetTokenAsParsed(cm, inv, i);
                        var kindRead = Specifications.ToKind(cm, tokenSpec);
                        LogIfMatching(cm, "Token %d: $P: kind %u: template %u\n", i, tokenSpec, kindRead, Kt);
                        switch (QKinds.Compatible(cm.Kinds, kindRead, Kt))
                        {
                            case NeverMatch:
                                LogIfMatching(cm, "(4I.c) failed at token %d\n", i);
                                outcome = NeverMatch;
                                if (ProblemsHaveBeenIssued(cm) != 0) exitAtOnce = true;
                                break;
                            case SometimesMatch:
                                outcome = WorstCase(cm, outcome, SometimesMatch);
                                LogIfMatching(cm, "(4I.c) dropping to sometimes at token %d\n", i);
                                break;
                            case AlwaysMatch:
                                break;
                        }
                    }
                    if (exitAtOnce) break;
                }
                if (exitAtOnce) break;
                if (pass == 1 && outcome != NeverMatch)
                {
                    LogIfMatching(cm, "(4I.c) prototype check passed\n");
                    v.MostRecentInterpretation = null;
                    var kvdm = kvdMarker;
                    if (kvdm is not null) kvdm = Memory.Next(kvdm);
                    else kvdm = memory.First<KindVariableDeclaration>();
                    while (kvdm is not null)
                    {
                        kvdm.Next = v.MostRecentInterpretation;
                        v.MostRecentInterpretation = kvdm;
                        kvdm = Memory.Next(kvdm);
                    }
                }
            }
            cm.Kinds.KindCheckerMode = saveKcm;
            if (outcome != NeverMatch)
                Annotations.WriteObject(inv, CoreModule.KindVariableDeclarationsAnnot, v.MostRecentInterpretation);
            v.MostRecentInterpretation = saveMostRecentInterpretation;
        }

        if (QKinds.Contains(KindResulting(inv), cm.Kinds.ConKindVariable))
        {
            var changed = false;
            var K = QKinds.Substitute(cm.Kinds, KindResulting(inv), null, ref changed, false);
            if (changed)
            {
                LogIfMatching(cm, "(4I.c) amended kind returned to %u\n", K);
                Annotations.WriteObject(inv, CoreModule.KindResultingAnnot, K);
            }
            else
            {
                var pm = cm.Problems;
                GrosserThanGrossProblem(cm);
                LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                LP.QuoteWording(pm, 2, Node.GetText(p));
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 1474));
                LP.IssueProblemSegment(pm,
                    "In the line %1, you seem to be using '%2' to produce a value, but " +
                    "it's not clear what kind of value this will be. It seems to use " +
                    "a phrase which has been declared wrongly, because the kind it decides " +
                    "is given only by a symbol which isn't otherwise defined.");
                LP.IssueProblemEnd(pm);
                outcome = NeverMatch;
            }
        }
    }

    /// <summary>Upstream's paragraph "(4I.d) Check assignments".</summary>
    private static void CheckAssignment(CompilerModule cm, ParseNode inv, IdBody idb, ref int outcome)
    {
        LogDash(cm, "(4I.d)", inv);
        if (IDTypeData.IsAssignmentPhrase(cm, idb) == 0) return;
        var pm = cm.Problems;
        var target = Invocations.GetTokenAsParsed(cm, inv, 0);
        var newValue = Invocations.GetTokenAsParsed(cm, inv, 1);

        var targetSpec = idb.TypeData.TokenSequence[0].ToMatch;
        var newValueSpec = idb.TypeData.TokenSequence[1].ToMatch;

        var lvar = Lvalues.GetLocalVariableIfAny(cm, target);
        if (lvar is not null && LocalVariables.Protected(cm, lvar) != 0)
        {
            outcome = NeverMatch;
            return;
        }
        if (KindsBehaviour.IsObject(cm.Kinds, Specifications.ToKind(cm, targetSpec)))
        {
            // (4I.d.1) Check an assignment of an either/or or enumerated property
            LogDash(cm, "(4I.d.1)", inv);
            var targetWo = Rvalues.ToObjectInstance(cm, target);
            Property? prn = null;
            var makeCheck = false;
            if (QKinds.Eq(KindOfValue(newValueSpec), cm.Kinds.KValue))
            {
                LogDash(cm, "(4I.d.1.a)", inv);
                var I = Rvalues.ToInstance(cm, newValue);
                if (I is null) outcome = NeverMatch;
                else
                {
                    prn = Properties.PropertyWithSameNameAs(cm, Instances.ToKind(cm, I));
                    if (prn is null) outcome = NeverMatch;
                    else makeCheck = true;
                }
            }
            if (Rvalues.IsCONSTANTConstruction(cm, newValueSpec, cm.Kinds.ConProperty) != 0)
            {
                LogDash(cm, "(4I.d.1.b)", inv);
                if (Rvalues.IsCONSTANTConstruction(cm, newValue, cm.Kinds.ConProperty) != 0)
                    prn = Rvalues.ToProperty(cm, newValue);
                else if (Descriptions.NumberOfAdjectivesAppliedTo(cm, newValue) == 1)
                {
                    var aph = AdjectivalPredicates.ToAdjective(cm, Descriptions.FirstUnaryPredicate(cm, newValue));
                    var sense = 0;
                    if (AdjectiveAmbiguity.HasEnumerativeMeaning(cm, aph) is not null)
                        prn = Properties.PropertyWithSameNameAs(cm,
                            Instances.ToKind(cm, AdjectiveAmbiguity.HasEnumerativeMeaning(cm, aph)));
                    else if (AdjectiveAmbiguity.HasEitherOrPropertyMeaning(cm, aph, ref sense) is not null)
                        prn = AdjectiveAmbiguity.HasEitherOrPropertyMeaning(cm, aph, ref sense);
                }
                makeCheck = true;
            }
            if (makeCheck)
            {
                LogIfMatching(cm, "Property appears to be $Y\n", prn);
                if (prn is null)
                {
                    if (InterestingProblem(cm, ref outcome))
                    {
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, Node.GetText(target));
                        LP.QuoteWording(pm, 3, Node.GetText(newValue));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 1620));
                        LP.IssueProblemSegment(pm,
                            "You wrote %1, asking to change the object '%2'. This would " +
                            "make sense if '%3' were an either/or property like 'open' " +
                            "(or perhaps a named property value like 'blue') - but it " +
                            "isn't, so the change makes no sense.");
                        LP.IssueProblemEnd(pm);
                    }
                }
                if (targetWo is not null && prn is not null &&
                    PropertyPermissions.Find(cm, Instances.AsSubject(cm, targetWo), prn, 1) is null)
                {
                    if (InterestingProblem(cm, ref outcome))
                    {
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, Node.GetText(target));
                        CoreProblems.QuoteProperty(cm, 3, prn);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 1635));
                        LP.IssueProblemSegment(pm,
                            "You wrote %1, but '%2' is not allowed to have the property '%3'.");
                        LP.IssueProblemEnd(pm);
                    }
                }
            }
        }

        if (idb.TypeData.TokenSequence[0].Construct != AssertionsModule.NewLocalIdtc)
        {
            // (4I.d.2) Check the kind of the new value against the kind of the storage
            LogIfMatching(cm, "Check assignment of $P to $P\n", newValue, target);
            switch (Lvalues.GetStorageForm(cm, targetSpec))
            {
                case (uint)CoreModule.LocalVariableNt: LP.QuoteText(pm, 6, "the name of"); break;
                case (uint)CoreModule.PropertyValueNt: LP.QuoteText(pm, 6, "a property whose kind of value is"); break;
                case (uint)CoreModule.NonlocalVariableNt: LP.QuoteText(pm, 6, "a variable whose kind of value is"); break;
                case (uint)CoreModule.TableEntryNt: LP.QuoteText(pm, 6, "a table entry whose kind of value is"); break;
                case (uint)CoreModule.ListEntryNt: LP.QuoteText(pm, 6, "an entry in a list whose kind of value is"); break;
                default: LP.QuoteText(pm, 6, "a stored value holding"); break;
            }
            var kindWanted = Specifications.ToKind(cm, target);
            if (IDTypeData.IsAssignmentPhrase(cm, idb) != 0)
                kindWanted = KindsDimensions.RelativeKind(cm.Kinds, kindWanted!);
            var kindFound = Specifications.ToKind(cm, newValue);

            var newInvl = newValue!.Down;
            if (Node.Is(newInvl, (uint)CoreModule.InvocationListNt))
            {
                ParseNode? newInv;
                for (newInv = newInvl; newInv is not null; newInv = newInv.NextAlternative)
                    if (TestFlag(cm, newInv, ValuesModule.PassedDashflag) != 0) break;
                if (newInv is not null) kindFound = KindResulting(newInv);
            }
            LogIfMatching(cm, "Kinds found: %u, wanted: %u\n", kindFound, kindWanted);

            if ((cm.Kinds.KUnderstanding is not null && QKinds.Eq(kindWanted, cm.Kinds.KUnderstanding) &&
                 !QKinds.Eq(kindFound, cm.Kinds.KUnderstanding))
                || QKinds.Compatible(cm.Kinds, kindFound, kindWanted) == NeverMatch)
            {
                if (InterestingProblem(cm, ref outcome))
                {
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    LP.QuoteWording(pm, 2, Node.GetText(target));
                    CoreProblems.QuoteKind(cm, 3, Specifications.ToKind(cm, target));
                    LP.QuoteWording(pm, 4, Node.GetText(newValue));
                    CoreProblems.QuoteKind(cm, 5, Specifications.ToKind(cm, newValue));
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_ChangeToWrongValue", 1681));
                    LP.IssueProblemSegment(pm,
                        "You wrote %1, but '%2' is supposed to be " +
                        "%6 %3, so it cannot be set equal to %4, whose kind is %5.");
                    LP.IssueProblemEnd(pm);
                }
            }
        }
    }

    /// <summary>Upstream's paragraph "(4I.h) Check phrases which can only be used in certain blocks".</summary>
    private static void CheckBlockContext(CompilerModule cm, ParseNode p, IdBody idb, ref int outcome)
    {
        var pm = cm.Problems;
        LogDash(cm, "(4I.h)", p);
        var requiredW = IDTypeData.OnlyIn(cm, idb);
        if (requiredW.IsNull) return;
        var required = requiredW.ToString();
        if (required == "loop")
        {
            LogIfMatching(cm, "Required to be inside loop body\n");
            if (CodeBlocks.InsideALoopBody(cm) == 0)
            {
                if (InterestingProblem(cm, ref outcome))
                {
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_CantUseOutsideLoop", 1769));
                    LP.IssueProblemSegment(pm,
                        "%1 makes sense only inside a 'while' or 'repeat' loop.");
                    LP.IssueProblemEnd(pm);
                }
            }
        }
        else
        {
            LogIfMatching(cm, "Required to be inside block '%w'\n", requiredW);
            var actualW = CodeBlocks.NameOfCurrentBlock(cm);
            string? actual = actualW.IsNull ? null : actualW.ToString();
            if (actual == "unless") actual = "if";
            if (actual is null || required != actual)
            {
                if (InterestingProblem(cm, ref outcome))
                {
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    LP.QuoteWideText(pm, 2, required);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_CantUseOutsideStructure", 1783));
                    LP.IssueProblemSegment(pm,
                        "%1 makes sense only inside a '%2' block.");
                    LP.IssueProblemEnd(pm);
                }
            }
        }
    }

    /// <summary>
    /// Upstream's paragraph "Typecheck a node of some other type" (4S): returns with
    /// <paramref name="returned"/> set if upstream returns from the function here.
    /// </summary>
    private static int TypecheckOtherNode(CompilerModule cm, ParseNode p, ParseNode? context, Kind? kindNeeded,
        int conditionContext, ref int outcome, out bool returned)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        returned = true;
        LogDash(cm, "(4S.a)", p);
        Streams.Indent(f.DebugLog);
        outcome = TypecheckSingleNode(cm, p, kindNeeded, conditionContext);
        Streams.Outdent(f.DebugLog);
        // Disallow a table entry with no explicit row in a value context
        if (Node.Is(p, (uint)CoreModule.TableEntryNt) &&
            Node.NoChildren(p) == 2 &&
            kindNeeded is not null &&
            !Node.Is(context, (uint)CoreModule.LvalueTrContextNt))
        {
            GrosserThanGrossProblem(cm);
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("PM_InexplicitTableEntryAsValue", 1878),
                "this form of table entry can only be used in certain special phrases",
                "because it doesn't explicitly refer to a single value. (You can see " +
                "which phrases in the Phrasebook index: it's allowed wherever a 'table " +
                "entry' is wanted.)");
            return NeverMatch;
        }

        LogDash(cm, "(4S.b)", p);
        for (var arg = p.Down; arg is not null; arg = arg.Next)
            outcome = WorstCase(cm, outcome, TypecheckRecursive(cm, arg, p, 1));
        if (outcome != NeverMatch && p.Down is not null)
        {
            if (Node.Is(p, (uint)CoreModule.ListEntryNt))
            {
                // (4S.c) Check a list entry
                LogDash(cm, "(4S.c)", p);
                var K1 = Specifications.ToKind(cm, p.Down);
                var K2 = Specifications.ToKind(cm, p.Down.Next);
                if (QKinds.UnaryConstructionMaterial(K1) is null)
                {
                    GrosserThanGrossProblem(cm);
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("PM_EntryOfNonList", 1894),
                        "that doesn't make sense to me as a list entry",
                        "since the entry is taken from something which isn't a list.");
                    return NeverMatch;
                }
                if (!QKinds.Eq(K2, cm.Kinds.KNumber))
                {
                    GrosserThanGrossProblem(cm);
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("PM_NonNumericListEntry", 1901),
                        "that doesn't make sense to me as a list entry",
                        "because the indication of which entry is not a number. " +
                        "For instance, 'entry 3 of L' is allowed, but not 'entry " +
                        "\"six\" of L'. (List entries are numbered 1, 2, 3, ...)");
                    return NeverMatch;
                }
            }
            if (Node.Is(p, (uint)CoreModule.PropertyValueNt))
            {
                var r = CheckPropertyValue(cm, p);
                if (r == NeverMatch) return NeverMatch;
            }
            if (Node.Is(p, (uint)CoreModule.TableEntryNt))
            {
                // (4S.e) Check a table entry
                LogDash(cm, "(4S.e)", p);
                if (Node.NoChildren(p) == 4)
                {
                    var colKind = Specifications.ToKind(cm, p.Down.Next);
                    var colContentsKind = QKinds.UnaryConstructionMaterial(colKind);
                    var keyKind = Specifications.ToKind(cm, p.Down.Next!.Next);
                    LogIfMatching(cm, "Kinds: col %u, contents %u, key %u\n", colKind, colContentsKind, keyKind);
                    if (QKinds.GetConstruct(colKind) != cm.Kinds.ConTableColumn || colContentsKind is null)
                    {
                        GrosserThanGrossProblem(cm);
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 2034),
                            "that doesn't make sense to me as a table entry",
                            "since the entry is taken from something which isn't a table.");
                        return NeverMatch;
                    }
                    if (cm.Kinds.KSnippet is not null &&
                        QKinds.Eq(keyKind, cm.Kinds.KSnippet) && QKinds.Eq(colContentsKind, cm.Kinds.KText))
                    {
                        GrosserThanGrossProblem(cm);
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        CoreProblems.QuoteKind(cm, 2, colContentsKind);
                        CoreProblems.QuoteKind(cm, 3, keyKind);
                        LP.QuoteWording(pm, 4, Node.GetText(p.Down.Next.Next));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_TableCorrFruitless2", 2046));
                        LP.IssueProblemSegment(pm,
                            "In the sentence %1, you seem to be looking up a corresponding " +
                            "entry in a table: but you're looking up a snippet of a command " +
                            "(%3) in a column of text. Although those look the same, they " +
                            "really aren't, and no match can be made. (You might be able to " +
                            "fix matters by converting the snippet to text, say writing '\"[%4]\"' " +
                            "in place of '%4'.)");
                        LP.IssueProblemEnd(pm);
                        return NeverMatch;
                    }
                    if (QKinds.Compatible(cm.Kinds, keyKind, colContentsKind) == NeverMatch)
                    {
                        GrosserThanGrossProblem(cm);
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        CoreProblems.QuoteKind(cm, 2, colContentsKind);
                        CoreProblems.QuoteKind(cm, 3, keyKind);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_TableCorrFruitless", 2062));
                        LP.IssueProblemSegment(pm,
                            "In the sentence %1, you seem to be looking up a corresponding " +
                            "entry in a table: but it's fruitless to go looking for %3 " +
                            "in a column where each entry contains %2.");
                        LP.IssueProblemEnd(pm);
                        return NeverMatch;
                    }
                }
            }
        }
        returned = false;
        return 0;
    }

    /// <summary>Upstream's paragraph "(4S.d) Check a property value": never if a problem was issued.</summary>
    private static int CheckPropertyValue(CompilerModule cm, ParseNode p)
    {
        var pm = cm.Problems;
        LogDash(cm, "(4S.d)", p);
        var theProperty = p.Down;
        var K1 = Specifications.ToKind(cm, theProperty);
        if (QKinds.GetConstruct(K1) != cm.Kinds.ConProperty)
        {
            GrosserThanGrossProblem(cm);
            LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            LP.QuoteWording(pm, 2, Node.GetText(p));
            LP.QuoteWording(pm, 3, Node.GetText(theProperty));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 1947));
            LP.IssueProblemSegment(pm,
                "In the sentence %1, it looks as if you intend '%2' to be a property " +
                "of something, but there is no such property as '%3'.");
            LP.IssueProblemEnd(pm);
            return NeverMatch;
        }
        var prn = Rvalues.ToProperty(cm, theProperty);
        if (prn is null)
            InternalErrorException.Raise("null property name in type checking", "inform7/values-module/Chapter 5/Dash.w", 1921);
        if (Properties.IsEitherOr(cm, prn) != 0)
        {
            GrosserThanGrossProblem(cm);
            LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            LP.QuoteWording(pm, 2, Node.GetText(p));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_EitherOrAsValue", 1958));
            LP.IssueProblemSegment(pm,
                "In the sentence %1, it looks as if you intend '%2' to be the value " +
                "of a property of something, but that property has no value: it's " +
                "something which an object either is or is not.");
            LP.IssueProblemEnd(pm);
            return NeverMatch;
        }

        var theOwner = p.Down!.Next;
        var K2 = Specifications.ToKind(cm, theOwner);
        if (K2 is null || Specifications.IsDescription(cm, theOwner) != 0)
        {
            GrosserThanGrossProblem(cm);
            LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            LP.QuoteWording(pm, 2, Node.GetText(p));
            var ownerQuoted = true;
            if (Specifications.ToKind(cm, theOwner) is not null &&
                Descriptions.GetQuantifier(cm, theOwner) is null)
                CoreProblems.QuoteKind(cm, 3, Specifications.ToKind(cm, theOwner));
            else if (Wordings.Nonempty(Node.GetText(theOwner)))
                LP.QuoteWording(pm, 3, Node.GetText(theOwner));
            else ownerQuoted = false;
            cm.Foundation.Log("Owner tree is $T\n", theOwner);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_PropertyOfKind2", 1978));
            if (ownerQuoted)
            {
                if (Wordings.Nonempty(Node.GetText(p)))
                    LP.IssueProblemSegment(pm,
                        "In the sentence %1, it looks as if you intend '%2' to be a property, " +
                        "but '%3' is not specific enough about who or what the owner is. ");
                else
                    LP.IssueProblemSegment(pm,
                        "In the sentence %1, it looks as if you intend to look up a property " +
                        "of something, but '%3' is not specific enough about who or what " +
                        "the owner is. ");
            }
            else
            {
                if (Wordings.Nonempty(Node.GetText(p)))
                    LP.IssueProblemSegment(pm,
                        "In the sentence %1, it looks as if you intend '%2' to be a property, " +
                        "but you're not specific enough about who or what the owner is. ");
                else
                    LP.IssueProblemSegment(pm,
                        "In the sentence %1, it looks as if you intend to look up a property " +
                        "of something, but you're not specific enough about who or what " +
                        "the owner is. ");
            }
            LP.IssueProblemSegment(pm,
                "%PSometimes this mistake is made because Inform mostly doesn't understand " +
                "the English language habit of referring to something indefinite by a " +
                "common noun - for instance, writing 'change the carrying capacity of " +
                "the container to 10' throws Inform because it doesn't understand " +
                "that 'the container' means one which has been discussed recently.");
            LP.IssueProblemEnd(pm);
            return NeverMatch;
        }

        var owningSubject = InferenceSubjects.FromSpecification(cm, theOwner) ?? KindSubjects.FromKind(cm, K2);
        if (PropertyPermissions.Find(cm, owningSubject, prn, 1) is null)
        {
            if (!KindsBehaviour.IsObject(cm.Kinds, K2) ||
                (Rvalues.IsObject(cm, theOwner) != 0 && Rvalues.IsSelfObjectConstant(cm, theOwner) == 0))
            {
                GrosserThanGrossProblem(cm);
                LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                LP.QuoteWording(pm, 2, prn!.Name);
                CoreProblems.QuoteSubject(cm, 3, owningSubject);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_LookedUpForbiddenProperty", 2014));
                LP.IssueProblemSegment(pm,
                    "In the sentence %1, you seem to be looking up the '%2' property, " +
                    "but '%3' is not allowed to have that property. ");
                LP.IssueProblemEnd(pm);
                return NeverMatch;
            }
        }
        return AlwaysMatch;
    }

    public static Kind? FixArithmeticOperand(CompilerModule cm, ParseNode? operand)
    {
        if (Node.Is(operand!.Down, NodeType.UnknownNt)) return null;
        if (Node.GetType(operand) != (uint)CoreModule.RvalueContextNt)
            InternalErrorException.Raise("arithmetic operand not an rvalue", "inform7/values-module/Chapter 5/Dash.w", 2117);
        Kind? expected = null;
        var check = operand.Down;
        if (Node.Is(check, NodeType.AmbiguityNt)) check = check!.Down;
        if (Rvalues.IsCONSTANTConstruction(cm, check, cm.Kinds.ConProperty) != 0)
        {
            var prn = Rvalues.ToProperty(cm, check);
            if (Properties.IsEitherOr(cm, prn) == 0)
                expected = ValueProperties.Kind(cm, prn);
        }
        var K = KindRequiredByContext(operand);
        Annotations.WriteObject(operand, CoreModule.KindRequiredByContextAnnot, expected);
        var saved = BeginDashMode(cm);
        cm.Values.DashMode &= ~ValuesModule.IssueProblemsDmode;
        cm.Values.KindOfVarToCreate = null;
        var rv = TypecheckRecursive(cm, operand, null, 1);
        EndDashMode(cm, saved);
        Annotations.WriteObject(operand, CoreModule.KindRequiredByContextAnnot, K);
        if (rv == NeverMatch) return null;
        return Specifications.ToKind(cm, operand.Down);
    }

    public static int SetUpAnyLocalRequired(CompilerModule cm, ParseNode? inv)
    {
        var pm = cm.Problems;
        for (int i = 0, N = Invocations.GetNoTokens(cm, inv); i < N; i++)
        {
            var K = Invocations.GetTokenVariableKind(cm, inv, i);
            if (K is not null)
            {
                if (i == 0 && N >= 2 && QKinds.Eq(K, cm.Kinds.KValue) &&
                    IDTypeData.IsALetAssignment(cm, PhraseInvoked(inv)) != 0)
                {
                    // Infer the kind of the new variable
                    var val = Invocations.GetTokenAsParsed(cm, inv, i);
                    var W = Node.GetText(val);
                    var initialValue = Invocations.GetTokenAsParsed(cm, inv, 1);
                    var ivSpec = PhraseInvoked(inv)!.TypeData.TokenSequence[1].ToMatch;
                    if (initialValue is not null)
                    {
                        Kind? seemsToBe = null;
                        if (Specifications.IsKindLike(cm, ivSpec) != 0 &&
                            Node.Is(initialValue, (uint)CoreModule.ConstantNt))
                        {
                            var IK = KindOfValue(initialValue);
                            if (QKinds.GetConstruct(IK) == cm.Kinds.ConDescription)
                            {
                                var DK = QKinds.UnaryConstructionMaterial(IK);
                                if (QKinds.GetConstruct(DK) == cm.Kinds.ConRelation) seemsToBe = DK;
                            }
                        }
                        seemsToBe ??= Specifications.ToKind(cm, initialValue);

                        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa,
                            "New variable %W from $P ($P) seems to be: %u\n", W, initialValue, ivSpec, seemsToBe);
                        if (seemsToBe is null)
                        {
                            if (!OrdinaryProblem(cm)) return NeverMatch;
                            LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            LP.QuoteWording(pm, 2, Node.GetText(initialValue));
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 2244));
                            LP.IssueProblemSegment(pm,
                                "The phrase %1 tries to use 'let' to give a temporary name to a value, " +
                                "but the value ('%2') is one that I can't understand.");
                            LP.IssueProblemEnd(pm);
                            return NeverMatch;
                        }

                        if (QKinds.GetConstruct(seemsToBe) == cm.Kinds.ConListOf &&
                            QKinds.Eq(QKinds.UnaryConstructionMaterial(seemsToBe), cm.Kinds.KNil))
                        {
                            if (!OrdinaryProblem(cm)) return NeverMatch;
                            var pc = pm.ProblemCount;
                            Lists.CheckOne(cm, Node.GetText(initialValue));
                            if (pc == pm.ProblemCount)
                            {
                                LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_CantLetEmptyList", 2261));
                                LP.IssueProblemSegment(pm,
                                    "The phrase %1 tries to use 'let' to give a temporary name to the " +
                                    "empty list '{ }', but because it's empty, I can't tell what kind of " +
                                    "value the list should have. Try 'let X be a list of numbers' (or " +
                                    "whatever) instead.");
                                LP.IssueProblemEnd(pm);
                            }
                            return NeverMatch;
                        }
                        if (!KindsBehaviour.Definite(cm.Kinds, seemsToBe))
                        {
                            if (!OrdinaryProblem(cm)) return NeverMatch;
                            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 2275),
                                "this isn't a definite kind",
                                "and is instead a general description which might apply to many " +
                                "different kinds, so I can't see how to create this named value. " +
                                "(For example, 'let R be a relation' is vague because it doesn't " +
                                "make clear what R will relate - 'let R be a relation of numbers' " +
                                "would be fine.)");
                            return NeverMatch;
                        }
                        LogIfMatching(cm, "(4A.c.1) Local variable seems to have kind: %u (kind-like: %d)\n",
                            seemsToBe, Specifications.IsKindLike(cm, initialValue));

                        K = seemsToBe;
                        if (Specifications.IsKindLike(cm, initialValue) == 0)
                            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                                while (!QKinds.Eq(Latticework.Super(cm.Kinds, K), cm.Kinds.KObject))
                                    K = Latticework.Super(cm.Kinds, K);
                        LogIfMatching(cm, "(4A.c.1) Local variable inferred to have kind: %u\n", K);
                    }
                }
                var changed = false;
                K = QKinds.Substitute(cm.Kinds, K, null, ref changed, false);
                if (changed) LogIfMatching(cm, "(4A.c.1) Local var amended to %u\n", K);
                Invocations.SetTokenVariableKind(cm, inv, i, K);
            }
        }
        return AlwaysMatch;
    }

    public static int FailedOne(CompilerModule cm, ParseNode? inv, ParseNode? context, Kind? kindNeeded) =>
        Failed(cm, [inv], 1, context, kindNeeded);

    /// <summary>
    /// Issues a problem for a list of possible readings all of which failed, choosing
    /// the reading most likely to have been intended and reporting on that.
    /// </summary>
    public static int Failed(CompilerModule cm, ParseNode?[] listOfPossibleReadings, int noOfPossibleReadings,
        ParseNode? context, Kind? kindNeeded)
    {
        var v = cm.Values;
        var pm = cm.Problems;
        if (ProblemsHaveBeenIssued(cm) != 0) return NeverMatch;

        ParseNode? firstInvInGroup = null;
        ParseNode? firstFailingInterestingly = null;
        ParseNode? firstNotFailingGrossly = null;
        var SW = Wordings.EmptyWording;
        var listIncludesLets = false;
        var nongrossCount = 0;
        // Scan through the readings
        for (var reference = 0; reference < noOfPossibleReadings; reference++)
        {
            var inv = listOfPossibleReadings[reference];
            if (TestFlag(cm, inv, ValuesModule.InterestinglyFailedDashflag) != 0 &&
                firstFailingInterestingly is null) firstFailingInterestingly = inv;
            firstInvInGroup ??= inv;
            var idb = PhraseInvoked(inv);
            if (idb is not null)
            {
                if (IDTypeData.IsALetAssignment(cm, idb) != 0) listIncludesLets = true;
                if (TestFlag(cm, inv, ValuesModule.GrosslyFailedDashflag) == 0)
                {
                    firstNotFailingGrossly = inv;
                    if (IDTypeData.IsASayXPhrase(cm, idb.TypeData) != 0) SW = Node.GetText(inv);
                    nongrossCount++;
                }
            }
        }

        ParseNode? mostLikelyToHaveBeenIntended = null;
        if (firstFailingInterestingly is not null)
            mostLikelyToHaveBeenIntended = firstFailingInterestingly;
        else if (nongrossCount > 1 && listIncludesLets)
            mostLikelyToHaveBeenIntended = firstNotFailingGrossly;
        else if (nongrossCount == 1)
            mostLikelyToHaveBeenIntended = firstNotFailingGrossly;
        else if (nongrossCount == 0 && firstInvInGroup is not null)
            mostLikelyToHaveBeenIntended = firstInvInGroup;

        var pcBefore = pm.ProblemCount;
        if (firstFailingInterestingly is not null)
        {
            // Re-typecheck the interesting failure, issuing its problems
            var saved = BeginDashMode(cm);
            v.DashMode |= ValuesModule.IssueInterestingProblemsDmode;
            v.KindOfVarToCreate = null;
            TypecheckRecursive(cm, firstFailingInterestingly, context, 0);
            EndDashMode(cm, saved);
        }
        else if (mostLikelyToHaveBeenIntended is not null)
        {
            // Re-typecheck the likeliest reading, issuing its problems
            var ec = pm.ProblemCount;
            var saved = BeginDashMode(cm);
            v.DashMode |= ValuesModule.IssueProblemsDmode;
            v.KindOfVarToCreate = null;
            for (var i = 0; i < Invocations.GetNoTokens(cm, mostLikelyToHaveBeenIntended); i++)
            {
                TypecheckRecursive(cm, Invocations.GetToken(cm, mostLikelyToHaveBeenIntended, i), context, 1);
                if (pm.ProblemCount > ec) break;
            }
            if (pm.ProblemCount == ec)
            {
                LogIfMatching(cm, "Try again in local problems mode\n");
                var saved2 = BeginDashMode(cm);
                v.DashMode |= ValuesModule.IssueLocalProblemsDmode;
                v.KindOfVarToCreate = null;
                for (var i = 0; i < Invocations.GetNoTokens(cm, mostLikelyToHaveBeenIntended); i++)
                {
                    TypecheckRecursive(cm, Invocations.GetToken(cm, mostLikelyToHaveBeenIntended, i), context, 1);
                    if (pm.ProblemCount > ec) break;
                }
                EndDashMode(cm, saved2);
            }
            EndDashMode(cm, saved);
            if (pm.ProblemCount == ec)
            {
                var K = KindResulting(mostLikelyToHaveBeenIntended);
                var W = kindNeeded;
                if (K is not null && W is not null && QKinds.Compatible(cm.Kinds, K, W) == NeverMatch)
                {
                    if (!OrdinaryProblem(cm)) return NeverMatch;
                    var PW = Node.GetText(listOfPossibleReadings[0]);
                    if (!Wordings.Eq(v.PmBadIntermediateKindWording, PW))
                    {
                        v.PmBadIntermediateKindWording = PW;
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, PW);
                        CoreProblems.QuoteKind(cm, 3, K);
                        CoreProblems.QuoteKind(cm, 4, W);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_BadIntermediateKind", 2399));
                        LP.IssueProblemSegment(pm,
                            "In %1, the phrase '%2' doesn't seem to fit: I was hoping it would " +
                            "be %4, but in fact it's %3.");
                        LP.IssueProblemEnd(pm);
                    }
                    return NeverMatch;
                }
                if (pm.ProblemCount == ec)
                {
                    LogIfMatching(cm, "Try again in gross problems mode\n$T\n", mostLikelyToHaveBeenIntended);
                    var saved3 = BeginDashMode(cm);
                    v.DashMode |= ValuesModule.IssueGrossProblemsDmode;
                    v.KindOfVarToCreate = null;
                    TypecheckRecursive(cm, mostLikelyToHaveBeenIntended, context, 0);
                    EndDashMode(cm, saved3);
                }
                if (pm.ProblemCount == 0)
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 2416),
                        "the ingredients in this phrase do not fit it",
                        "and I am confused enough by this that I can't give a very helpful " +
                        "problem message. Sorry about that.");
            }
        }
        if (pm.ProblemCount == pcBefore)
        {
            if (Wordings.Nonempty(SW))
                cm.Words.Preform.ParseNtAgainstWordRange(v.Nonterminals.FailedTextSubstitutionDiagnosis, SW);
            else
            {
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_AllInvsFailed", 2423));
                LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                LP.IssueProblemSegment(pm,
                    "You wrote %1, which I tried to match against several possible phrase " +
                    "definitions. None of them worked.");
                LP.IssueProblemEnd(pm);
            }
        }
        return NeverMatch;
    }

    public static void NoteInvTokenText(CompilerModule cm, ParseNode? p, int newName)
    {
        foreach (var existing in cm.Foundation.Memory.LoopOver<InvTokenProblemToken>())
            if (Wordings.Eq(existing.ProblematicText, Node.GetText(p)))
            {
                if (newName != 0) existing.NewName = 1;
                return;
            }
        var itpt = cm.Foundation.Memory.Create<InvTokenProblemToken>();
        itpt.ProblematicText = Node.GetText(p);
        itpt.NewName = newName;
        if (Node.Is(p, NodeType.AmbiguityNt)) p = p!.Down;
        itpt.AsParsed = p;
        itpt.AlreadyDescribed = 0;
        if (Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KNumber) != 0 ||
            Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KText) != 0) itpt.AlreadyDescribed = 1;
    }

    /// <summary>Typechecks a single node, without its children (5).</summary>
    public static int TypecheckSingleNode(CompilerModule cm, ParseNode? p, Kind? kindExpected, int conditionContext)
    {
        var pm = cm.Problems;
        var f = cm.Foundation;
        LogDash(cm, "(5)", p);
        LogIfMatching(cm, "Kind expected: %u, condition expected: %d\n", kindExpected, conditionContext);
        var outcome = AlwaysMatch;

        if (Rvalues.IsNothingObjectConstant(cm, p) != 0 &&
            kindExpected is not null && KindsBehaviour.IsSubkindOfObject(cm.Kinds, kindExpected))
        {
            if (!OrdinaryProblem(cm)) return NeverMatch;
            LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            LP.QuoteWording(pm, 2, Node.GetText(p));
            CoreProblems.QuoteKind(cm, 3, kindExpected);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_NothingForSomething", 2554));
            LP.IssueProblemSegment(pm,
                "You wrote %1, but '%2' is literally no thing, and it consequently does " +
                "not count as %3.");
            LP.IssueProblemEnd(pm);
            return NeverMatch;
        }

        // (5.a) Deal with unknown nodes
        LogDash(cm, "(5.a)", p);
        if (Node.Is(p, NodeType.UnknownNt))
        {
            if (!GrossProblem(cm)) return NeverMatch;
            f.Log("(5.a) problem message:\nfound: $Texpected: %u", p, kindExpected);
            if (QKinds.Eq(kindExpected, cm.If.KStoredAction))
            {
                // Issue a problem for an unknown action
                ParseNode? spec = null;
                Kind? K = null, K2 = null;
                ClearValidationCase(cm);
                cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionPattern, Node.GetText(p));
                if (GetValidationCase(cm, ref spec, ref K, ref K2) != 0)
                {
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_UnknownTryAction1", 2618));
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    LP.QuoteWording(pm, 2, Node.GetText(p));
                    LP.QuoteWording(pm, 3, Node.GetText(spec));
                    CoreProblems.QuoteKind(cm, 4, K);
                    CoreProblems.QuoteKind(cm, 5, K2);
                    LP.IssueProblemSegment(pm,
                        "You wrote %1, but '%2' is not an action I can try. This looks as " +
                        "if it might be because it contains something of the wrong kind. " +
                        "My best try involved seeing if '%3' could be %4, which might have " +
                        "made sense, but it turned out to be %5.");
                    LP.IssueProblemEnd(pm);
                }
                else
                {
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), Sig("PM_UnknownTryAction2", 2631),
                        "this is not an action I recognise",
                        "or else is malformed in a way I can't see how to sort out.");
                }
                return NeverMatch;
            }
            LP.QuoteSourceElidingBegin(pm, 1, cm.Syntax.CurrentSentence);
            LP.QuoteWording(pm, 2, Node.GetText(p));
            if (conditionContext != 0)
                LP.QuoteText(pm, 3, "a condition");
            else if (kindExpected is null)
                CoreProblems.QuoteKind(cm, 3, cm.Kinds.KValue);
            else
                CoreProblems.QuoteKind(cm, 3, kindExpected);

            var nts = cm.Values.Nonterminals;
            var preform = cm.Words.Preform;
            var shape = ValuesModule.NoUtshape;
            if (cm.Syntax.CurrentSentence is not null)
            {
                preform.ParseNtAgainstWordRange(nts.UnknownTextShape, Node.GetText(cm.Syntax.CurrentSentence));
                shape = cm.Words.Nonterminals.MostRecentResult;
            }
            if (shape == ValuesModule.NoUtshape)
            {
                preform.ParseNtAgainstWordRange(nts.UnknownTextShape, Node.GetText(p));
                shape = cm.Words.Nonterminals.MostRecentResult;
            }

            var preceding = Wordings.FirstWn(Node.GetText(p)) - 1;
            if (preceding >= 0 && cm.Syntax.CurrentSentence is not null &&
                (TextSubstitutions.CurrentlyCompiling(cm) != 0 || shape == ValuesModule.SayUtshape) &&
                (preceding == Wordings.FirstWn(Node.GetText(cm.Syntax.CurrentSentence)) ||
                 cm.Words.Lexer.Word(preceding) == cm.Words.Vocabulary.CommaV))
            {
                preform.ParseNtAgainstWordRange(nts.UnknownTextSubstitutionProblemDiagnosis, Node.GetText(p));
            }
            else if (conditionContext != 0 && shape == ValuesModule.ListUtshape)
            {
                // Issue a problem for a compound condition which failed
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_CompoundConditionFailed", 2735));
                LP.IssueProblemSegment(pm,
                    "In the sentence %1, I was expecting that '%2' would be a condition. " +
                    "It didn't make sense as one long phrase, but because it was divided up by " +
                    "'and'/'or', I tried breaking it down into smaller conditions, but " +
                    "that didn't work either. ");
                preform.ParseNtAgainstWordRange(nts.ConditionProblemDiagnosis, Node.GetText(p));
                var dubious = cm.Words.Nonterminals.MostRecentResult;
                if ((dubious & ValuesModule.InvalidCpBit) != 0)
                    LP.IssueProblemSegment(pm,
                        "so I ran out of ideas.");
                else
                    LP.IssueProblemSegment(pm,
                        "but that combination of conditions isn't allowed to be joined " +
                        "together with 'and' or 'or', because that would just be too confusing. " +
                        "%PFor example, 'if the player is carrying a container or a " +
                        "supporter' has an obvious meaning in English, but Inform reads " +
                        "it as two different conditions glued together: 'if the player is " +
                        "carrying a container', and also 'a supporter'. The meaning of " +
                        "the first is obvious. The second part is true if the current " +
                        "item under discussion is a supporter - for instance, the noun of " +
                        "the current action, or the item to which a definition applies. " +
                        "Both of these conditions are useful in different circumstances, " +
                        "but combining them in one condition like this makes a very " +
                        "misleading line of text. So Inform disallows it.");
                if ((dubious & ValuesModule.WhenwhileCpBit) != 0)
                    LP.IssueProblemSegment(pm,
                        "%PI notice there's a 'when' or 'while' being used as the opening " +
                        "word of one of those conditions, though; maybe that's the problem?");
                LP.IssueProblemEnd(pm);
            }
            else
            {
                if (QKinds.Eq(kindExpected, cm.Kinds.KUseOption))
                    preform.ParseNtAgainstWordRange(nts.UnknownUseOptionDiagnosis, Node.GetText(p));
                else if (QKinds.GetConstruct(kindExpected) == cm.Kinds.ConActivity)
                    preform.ParseNtAgainstWordRange(nts.UnknownActivityDiagnosis, Node.GetText(p));
                else
                    preform.ParseNtAgainstWordRange(nts.UnknownValueProblemDiagnosis, Node.GetText(p));
            }
            return NeverMatch;
        }

        // (5.b) Deal with property names used as values
        LogDash(cm, "(5.b)", p);
        if (QKinds.GetConstruct(kindExpected) != cm.Kinds.ConProperty)
        {
            var check = p;
            if (Node.Is(check, NodeType.AmbiguityNt)) check = check!.Down;
            if (Rvalues.IsCONSTANTConstruction(cm, check, cm.Kinds.ConProperty) != 0)
            {
                var prn = Rvalues.ToProperty(cm, check);
                LogDash(cm, "(5.b.2)", p);
                if (kindExpected is not null)
                {
                    LogDash(cm, "(5.b.2a)", p);
                    if (Properties.IsValueProperty(cm, prn) != 0)
                    {
                        LogDash(cm, "(5.b.2b)", p);
                        var kindIfCoerced = ValueProperties.Kind(cm, prn);
                        var verdict = QKinds.Compatible(cm.Kinds, kindIfCoerced, kindExpected);
                        if (verdict != NeverMatch)
                        {
                            LogDash(cm, "(5.b.2c)", p);
                            // Coerce into a property of the self object
                            var was = p!.NextAlternative;
                            var pr = Node.Duplicate(p);
                            pr.NextAlternative = null;
                            var become = Lvalues.NewPROPERTYVALUE(cm, pr, Rvalues.NewSelfObjectConstant(cm));
                            Node.Copy(p, become!);
                            p.NextAlternative = was;
                            LogIfMatching(cm, "(5.b) coercing PROPERTY to PROPERTY VALUE: $P\n", p);
                            return verdict;
                        }
                        if (QKinds.GetConstruct(kindExpected) == cm.Kinds.ConDescription &&
                            QKinds.GetConstruct(kindIfCoerced) != cm.Kinds.ConRelation)
                        {
                            LogIfMatching(cm, "(5.b.2) coercing to description\n");
                            var become = Specifications.FromKind(cm, kindIfCoerced);
                            Node.SetText(become, Node.GetText(p));
                            Node.CopyInPlace(p!, Descriptions.ToRvalue(cm, become)!);
                            p!.Down = null;
                        }
                        else
                        {
                            LogIfMatching(cm, "(5.b.2) declining to cast into property value form\n");
                            return verdict;
                        }
                    }
                }
            }
        }

        // (5.c) Check propositions
        {
            LogDash(cm, "(5.c)", p);
            string? desiredTo = null;
            if (Node.Is(p, (uint)CoreModule.TestPropositionNt)) desiredTo = "be a condition";
            if (Descriptions.IsComplex(cm, p) != 0) desiredTo = "be a description";

            if (desiredTo is not null)
            {
                if (TypecheckPropositions.TypeCheck(cm.Calculus, Specifications.ToProposition(cm, p),
                        TypecheckPropositions.TcNoProblemReporting()) == NeverMatch)
                {
                    LogIfMatching(cm, "(5.c) on $P failed proposition type-checking: $D\n",
                        p, Specifications.ToProposition(cm, p));
                    if (!GrossProblem(cm)) return NeverMatch;
                    TypecheckPropositions.TypeCheck(cm.Calculus, Specifications.ToProposition(cm, p),
                        TypecheckPropositions.TcProblemReporting(Node.GetText(p), desiredTo));
                    return NeverMatch;
                }
                LogDash(cm, "(5.c) Okay!", p);
            }
        }

        // (5.d) Coerce values to the kinds expected, where possible
        {
            // (5.d.1) Coerce actions
            LogDash(cm, "(5.d.1)", p);
            if (AConditions.IsActionTESTVALUE(cm, p) != 0 && kindExpected is not null &&
                QKinds.Compatible(cm.Kinds, cm.If.KStoredAction, kindExpected) != 0)
            {
                var ea = (ExplicitAction?)Annotations.ReadObject(p!.Down, IFModule.ConstantExplicitActionAnnot);
                if (ea is null)
                {
                    var ap = (ActionPattern?)Annotations.ReadObject(p.Down, IFModule.ConstantActionPatternAnnot);
                    var failureCode = 0;
                    ea = ExplicitActions.FromActionPattern(cm, ap, ref failureCode);

                    if (failureCode == IFModule.UnderspecificEaFailure)
                    {
                        GrosserThanGrossProblem(cm);
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, Node.GetText(p));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_ActionNotSpecific", 3006));
                        LP.IssueProblemSegment(pm,
                            "You wrote %1, but '%2' is too vague to describe a specific action. " +
                            "%PIt has to be an exact instruction about what is being done, and " +
                            "to what. For instance, 'taking the box' is fine, but 'dropping or " +
                            "taking something openable' is not.");
                        LP.IssueProblemEnd(pm);
                        return NeverMatch;
                    }
                    if (failureCode == IFModule.OverspecificEaFailure)
                    {
                        GrosserThanGrossProblem(cm);
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, Node.GetText(p));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_ActionTooSpecific", 3019));
                        LP.IssueProblemSegment(pm,
                            "You wrote %1, but '%2' imposes too many restrictions on the " +
                            "action to be carried out, by saying something about the " +
                            "circumstances which you can't guarantee will be true. " +
                            "%PSometimes this problem appears because I've misread text like " +
                            "'in ...' as a clause saying that the action takes place in a " +
                            "particular room, when in fact it was part of the name of one of " +
                            "the items involved. If that's the problem, try using 'let' to " +
                            "create a simpler name for it, and then rewrite the 'try' to use " +
                            "that simpler name - the ambiguity should then vanish.");
                        LP.IssueProblemEnd(pm);
                        return NeverMatch;
                    }
                }
                Node.CopyInPlace(p, p.Down!);
                p.Down = null;
                Annotations.WriteObject(p, CoreModule.KindOfValueAnnot, cm.If.KStoredAction);
                Annotations.WriteObject(p, IFModule.ConstantExplicitActionAnnot, ea);
                Annotations.WriteObject(p, IFModule.ConstantActionPatternAnnot, null);
                LogIfMatching(cm, "Coerced to sa: $P\n", p);
                return AlwaysMatch;
            }
            if (conditionContext != 0 && Node.Is(p, (uint)CoreModule.ConstantNt))
            {
                var E = Specifications.ToKind(cm, p);
                if (QKinds.Compatible(cm.Kinds, E, cm.If.KStoredAction) != 0)
                {
                    var val = Node.Duplicate(p!);
                    Node.CopyInPlace(p!, Node.New(cm.Syntax, (uint)CoreModule.TestValueNt));
                    Node.SetText(p, Node.GetText(val));
                    p!.Down = val;
                    LogIfMatching(cm, "Coerced back again to sa: $P\n", p);
                    return AlwaysMatch;
                }
            }

            // (5.d.2) Coerce text to understanding
            LogDash(cm, "(5.d.2)", p);
            if (Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KText) != 0 &&
                cm.Kinds.KUnderstanding is not null && QKinds.Eq(kindExpected, cm.Kinds.KUnderstanding))
            {
                Annotations.WriteObject(p, CoreModule.KindOfValueAnnot, cm.Kinds.KUnderstanding);
            }

            // (5.d.3) Coerce descriptions to description values
            LogDash(cm, "(5.d.3)", p);
            Kind? domain = null;
            if (QKinds.GetConstruct(kindExpected) == cm.Kinds.ConDescription)
                domain = QKinds.UnaryConstructionMaterial(kindExpected);
            if (domain is not null && Specifications.IsDescription(cm, p) != 0)
            {
                LogIfMatching(cm, "(5.d.3) requiring description of %u\n", domain);
                var K = Specifications.ToKind(cm, p) ?? cm.Kinds.KObject;
                LogIfMatching(cm, "(5.d.3) finding description of %u\n", K);
                var madeMatch = true;
                if (QKinds.Compatible(cm.Kinds, K, domain) == NeverMatch) madeMatch = false;
                if (!madeMatch)
                {
                    if (!OrdinaryProblem(cm)) return NeverMatch;
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    LP.QuoteWording(pm, 2, Node.GetText(p));
                    CoreProblems.QuoteKind(cm, 3, K);
                    CoreProblems.QuoteKind(cm, 4, domain);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 3130));
                    LP.IssueProblemSegment(pm,
                        "In the line %1, the text '%2' seems to be a description of %3, but " +
                        "a description of %4 was required.");
                    LP.IssueProblemEnd(pm);
                    return NeverMatch;
                }
                var q = Descriptions.GetQuantifier(cm, p);
                if (q is not null && q != cm.Linguistics.NotExistsQuantifier && q != cm.Linguistics.ForAllQuantifier)
                {
                    if (InterestingProblem(cm, ref outcome))
                    {
                        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        LP.QuoteWording(pm, 2, Node.GetText(p));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_BadQuantifierInDescription", 3108));
                        LP.IssueProblemSegment(pm,
                            "In %1 you wrote the description '%2' in the context of a value, " +
                            "but descriptions used that way are not allowed to talk about " +
                            "quantities. For example, it's okay to write 'an even number' " +
                            "as a description value, but not 'three numbers' or 'most numbers'.");
                        LP.IssueProblemEnd(pm);
                    }
                    return NeverMatch;
                }
                var asCon = Descriptions.ToRvalue(cm, p);
                if (asCon is null)
                {
                    if (!OrdinaryProblem(cm)) return NeverMatch;
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    LP.QuoteWording(pm, 2, Node.GetText(p));
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 3147));
                    LP.IssueProblemSegment(pm,
                        "In the line %1, the text '%2' is given where a description of a collection " +
                        "of things or values was required. For instance, 'rooms which contain " +
                        "something', or 'closed containers' - note that there is no need to say " +
                        "'all' or 'every' in this context, as that is understood already.");
                    LP.IssueProblemEnd(pm);
                    return NeverMatch;
                }
                Node.CopyInPlace(p!, asCon);
                p!.Down = null;
                return AlwaysMatch;
            }

            // (5.d.4) Reject lvalues with no kind
            if (Lvalues.IsLvalue(cm, p) != 0)
            {
                var K = Specifications.ToKind(cm, p);
                if (K is null)
                {
                    if (!OrdinaryProblem(cm)) return NeverMatch;
                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    LP.QuoteWording(pm, 2, Node.GetText(p));
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 3169));
                    LP.IssueProblemSegment(pm,
                        "In the line %1, '%2' ought to be a value, but isn't - there must be " +
                        "something fishy about the way it was created. %P" +
                        "Usually this happens because it is one of the named items in " +
                        "a phrase definition, but stood for a chunk of text which can't " +
                        "be a value - for instance, 'To marvel at (feat - an action)' " +
                        "doesn't make 'feat' a value. (Calling it a 'stored action' " +
                        "would have been fine; and similarly, if you want something " +
                        "which is either true or false, use 'truth state' not 'condition'.)");
                    LP.IssueProblemEnd(pm);
                    return NeverMatch;
                }
            }
        }

        // (5.e) Check the kind of the value, or that it is a condition
        {
            var exceptionalCase = false;
            LogDash(cm, "(5.e.2)", p);
            if (kindExpected is not null && Specifications.IsValue(cm, p) != 0)
            {
                if (Node.Is(p, (uint)CoreModule.PhraseToDecideValueNt))
                {
                    LogIfMatching(cm, "(5.e.2) exempting phrase from return value checking for now\n");
                }
                else
                {
                    switch (QKinds.Compatible(cm.Kinds, Specifications.ToKind(cm, p), kindExpected))
                    {
                        case NeverMatch:
                            return IssueMismatchProblem(cm, p!, kindExpected);
                        case SometimesMatch:
                            outcome = SometimesMatch;
                            LogIfMatching(cm, "dropping to sometimes level\n");
                            return outcome;
                        case AlwaysMatch: break;
                    }
                }
                exceptionalCase = true;
            }
            if (!exceptionalCase)
            {
                LogDash(cm, "(5.e.3)", p);
                if (kindExpected is not null || conditionContext != 0)
                {
                    var conditionFound = 0;
                    if (Specifications.IsCondition(cm, p) != 0) conditionFound = 1;
                    if (conditionFound != conditionContext)
                    {
                        if (Specifications.IsDescription(cm, p) != 0 && kindExpected is not null)
                        {
                            // Issue a problem for a description used as a value
                            if (Descriptions.IsComplex(cm, p) != 0)
                            {
                                if (InterestingProblem(cm, ref outcome))
                                {
                                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                                    LP.QuoteWording(pm, 2, Node.GetText(p));
                                    CoreProblems.QuoteKind(cm, 3, kindExpected);
                                    CoreProblems.QuoteKindOf(cm, 4, p);
                                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_GenericDescription", 3304));
                                    LP.IssueProblemSegment(pm,
                                        "You wrote %1, but '%2' is used in a context where I'd expect to see " +
                                        "a (single) specific example of %3. Although what you wrote did " +
                                        "make sense as a description, it could refer to many different " +
                                        "values or to none, so it wasn't specific enough.");
                                    LP.IssueProblemEnd(pm);
                                }
                            }
                            else
                            {
                                if (InterestingProblem(cm, ref outcome))
                                {
                                    LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                                    LP.QuoteWording(pm, 2, Node.GetText(p));
                                    CoreProblems.QuoteKind(cm, 3, kindExpected);
                                    CoreProblems.QuoteKindOf(cm, 4, p);
                                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_LiteralDescriptionAsValue", 3318));
                                    LP.IssueProblemSegment(pm,
                                        "You wrote %1, but '%2' is used in a context where I'd expect to see " +
                                        "a (single) specific example of %3, not a description.");
                                    if (Specifications.IsKindLike(cm, p) != 0 &&
                                        QKinds.Eq(Specifications.ToKind(cm, p), cm.Values.KTime))
                                        LP.IssueProblemSegment(pm,
                                            " %P(If you meant the current time, this is called 'time " +
                                            "of day' in Inform to avoid confusing it with the various " +
                                            "other meanings that the word 'time' can have.)");
                                    LP.IssueProblemEnd(pm);
                                }
                            }
                            return NeverMatch;
                        }
                        else
                        {
                            if (!OrdinaryProblem(cm)) return NeverMatch;
                            LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            LP.QuoteWording(pm, 2, Node.GetText(p));
                            CoreProblems.QuoteKind(cm, 3, kindExpected);
                            CoreProblems.QuoteKindOf(cm, 4, p);
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("BelievedImpossible", 3343));
                            LP.IssueProblemSegment(pm,
                                "You wrote %1, but '%2' seems to be %4, whereas I was expecting to " +
                                "find %3 there.");
                            LP.IssueProblemEnd(pm);
                            return NeverMatch;
                        }
                    }
                }
            }
        }
        return outcome;
    }

    /// <summary>Upstream's paragraph "Issue a problem for a value of the wrong kind" (in 5.e.2).</summary>
    private static int IssueMismatchProblem(CompilerModule cm, ParseNode p, Kind? kindExpected)
    {
        var pm = cm.Problems;
        if (!OrdinaryProblem(cm)) return NeverMatch;
        cm.Foundation.Log("Offending subtree: $T\n", p);
        LP.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        LP.QuoteWording(pm, 2, Node.GetText(p));
        CoreProblems.QuoteKind(cm, 3, kindExpected);

        if (Node.Is(p, (uint)CoreModule.LocalVariableNt))
        {
            var lvar = (LocalVariable?)Annotations.ReadObject(p, CoreModule.ConstantLocalVariableAnnot);
            CoreProblems.QuoteKind(cm, 4, LocalVariables.Kind(cm, lvar));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_LocalMismatch", 3245));
            LP.IssueProblemSegment(pm,
                "You wrote %1, but '%2' is a temporary name for %4 (created by 'let' " +
                "or 'repeat'), whereas I was expecting to find %3 there.");
            LP.IssueProblemEnd(pm);
        }
        else if (QKinds.Eq(kindExpected, cm.Kinds.KSayableValue))
        {
            CoreProblems.QuoteKind(cm, 4, Specifications.ToKind(cm, p));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_AllSayInvsFailed", 3252));
            if (Wordings.Empty(Node.GetText(p)))
                LP.IssueProblemSegment(pm,
                    "You wrote %1, but that only works for sayable values, that is, " +
                    "values which I can display in text form. '%2' isn't one of those " +
                    "values: it's %4, a kind which isn't sayable.");
            else
                LP.IssueProblemSegment(pm,
                    "You wrote %1, but that only works for sayable values, that is, " +
                    "values which I can display in text form. This isn't one of those " +
                    "values: it's %4, a kind which isn't sayable.");
            LP.IssueProblemEnd(pm);
        }
        else
        {
            cm.Foundation.Log("Found: %u; Expected: %u\n", Specifications.ToKind(cm, p), kindExpected);
            CoreProblems.QuoteKind(cm, 4, Specifications.ToKind(cm, p));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), Sig("PM_TypeMismatch", 3268));
            if (Wordings.Empty(Node.GetText(p)))
                LP.IssueProblemSegment(pm,
                    "You wrote %1, but that has the wrong kind of value: %4 rather than %3.");
            else
                LP.IssueProblemSegment(pm,
                    "You wrote %1, but '%2' has the wrong kind of value: %4 rather than %3.");
            LP.IssueProblemEnd(pm);
        }
        return NeverMatch;
    }

    public static int ReadingPassed(CompilerModule cm, ParseNode? p)
    {
        if (TestFlag(cm, p, ValuesModule.PassedDashflag) != 0) return 1;
        if (TestFlag(cm, p, ValuesModule.TestedDashflag) != 0) return 0;
        return 2; // NOT_APPLICABLE
    }

    public static string? VerdictToText(CompilerModule cm, ParseNode? p)
    {
        if (p is null) return "(no node)";
        var verdict = "untested";
        if (TestFlag(cm, p, ValuesModule.TestedDashflag) != 0) verdict = "failed";
        if (TestFlag(cm, p, ValuesModule.InterestinglyFailedDashflag) != 0) verdict = "interesting";
        if (TestFlag(cm, p, ValuesModule.GrosslyFailedDashflag) != 0) verdict = "gross";
        if (TestFlag(cm, p, ValuesModule.PassedDashflag) != 0) verdict = "proven";
        if (TestFlag(cm, p, ValuesModule.UnprovenDashflag) != 0) verdict = "unproven";
        return verdict;
    }

    public static string? QuickVerdictToText(CompilerModule cm, ParseNode? p)
    {
        if (p is null) return "?";
        var verdict = "-";
        if (TestFlag(cm, p, ValuesModule.TestedDashflag) != 0) verdict = "f";
        if (TestFlag(cm, p, ValuesModule.InterestinglyFailedDashflag) != 0) verdict = "i";
        if (TestFlag(cm, p, ValuesModule.GrosslyFailedDashflag) != 0) verdict = "g";
        if (TestFlag(cm, p, ValuesModule.PassedDashflag) != 0) verdict = "p";
        if (TestFlag(cm, p, ValuesModule.UnprovenDashflag) != 0) verdict = "u";
        return verdict;
    }

    public static void SetFlag(CompilerModule cm, ParseNode? p, int flag)
    {
        if (p is null) InternalErrorException.Raise("tried to set flag for null p", "inform7/values-module/Chapter 5/Dash.w", 3393);
        var bm = Annotations.ReadInt(p, CoreModule.EpistemologicalStatusAnnot);
        Annotations.WriteInt(p, CoreModule.EpistemologicalStatusAnnot, bm | flag);
    }

    public static void ClearFlags(CompilerModule cm, ParseNode? p)
    {
        if (p is null) InternalErrorException.Raise("tried to clear flags for null p", "inform7/values-module/Chapter 5/Dash.w", 3399);
        Annotations.WriteInt(p, CoreModule.EpistemologicalStatusAnnot, 0);
    }

    public static void ClearFlag(CompilerModule cm, ParseNode? p, int flag)
    {
        if (p is null) InternalErrorException.Raise("tried to clear flag for null p", "inform7/values-module/Chapter 5/Dash.w", 3404);
        var bm = Annotations.ReadInt(p, CoreModule.EpistemologicalStatusAnnot);
        Annotations.WriteInt(p, CoreModule.EpistemologicalStatusAnnot, bm & ~flag);
    }

    public static int TestFlag(CompilerModule cm, ParseNode? p, int flag)
    {
        var bm = p is not null ? Annotations.ReadInt(p, CoreModule.EpistemologicalStatusAnnot) : 0;
        if ((bm & flag) != 0) return 1;
        return 0;
    }

    public static int ValidateConditionalClause(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return 1;
        if (Node.Is(spec, NodeType.UnknownNt)) return 0;
        if (CheckCondition(cm, spec) == NeverMatch) return 0;
        return 1;
    }

    public static void ClearValidationCase(CompilerModule cm)
    {
        cm.Values.LastSpecFailingToValidate = null;
        cm.Values.LastKindFailingToValidate = null;
        cm.Values.LastKindFoundFailingToValidate = null;
    }

    public static int GetValidationCase(CompilerModule cm, ref ParseNode? spec, ref Kind? setK, ref Kind? setK2)
    {
        spec = cm.Values.LastSpecFailingToValidate;
        setK = cm.Values.LastKindFailingToValidate;
        setK2 = cm.Values.LastKindFoundFailingToValidate;
        if (spec is null || setK is null) return 0;
        return 1;
    }

    public static int ValidateParameter(CompilerModule cm, ParseNode? spec, Kind? K)
    {
        Kind? kindFound = null;
        if (spec is null) return 1;
        if (!Node.Is(spec, NodeType.UnknownNt))
        {
            if (Specifications.IsDescription(cm, spec) != 0)
            {
                var prop = Descriptions.ToProposition(cm, spec);
                if (prop is not null && Binding.NumberFree(cm.Calculus, prop) != 1) return 0;
            }

            if (Specifications.IsDescription(cm, spec) != 0) CheckCondition(cm, spec);
            else CheckValue(cm, spec, null);
            kindFound = Specifications.ToKind(cm, spec);
            if (QKinds.GetConstruct(kindFound) == cm.Kinds.ConProperty && KindsBehaviour.IsObject(cm.Kinds, K))
                return 1;
            var kU = cm.Kinds.KUnderstanding;
            if (kU is not null && QKinds.Eq(kindFound, cm.Kinds.KSnippet) && QKinds.Eq(K, kU))
                return 1;
            if (!(kU is not null && QKinds.Eq(K, kU) &&
                  !Node.Is(spec, (uint)CoreModule.ConstantNt) &&
                  QKinds.Eq(kindFound, cm.Kinds.KText)))
            {
                var vts = Specifications.FromKind(cm, K);
                if (CompatibleWithDescription(cm, spec, vts) != NeverMatch) return 1;
                if (kU is not null && QKinds.Eq(K, kU) && Node.Is(spec, (uint)CoreModule.ConstantNt))
                {
                    vts = Specifications.FromKind(cm, cm.Kinds.KSnippet);
                    if (CompatibleWithDescription(cm, spec, vts) != NeverMatch) return 1;
                }
                if (QKinds.Eq(kindFound, cm.Kinds.KValue)) return 1;
            }
        }
        // DontValidate:
        cm.Values.LastSpecFailingToValidate = Node.Duplicate(spec);
        cm.Values.LastKindFailingToValidate = K;
        cm.Values.LastKindFoundFailingToValidate = kindFound;
        return 0;
    }

    public static void TracingPhrases(CompilerModule cm, WideText text)
    {
        var v = cm.Values;
        var dl = cm.Foundation.DebuggingLog;
        if (!text.IsNull && text[0] != 0)
        {
            var LT = Str.New();
            cm.Foundation.WriteTo(LT, "%w", text);
            if (Str.EqInsensitive(LT, Str.Literal("inter")))
            {
                var pack = ImperativeFunctions.PackageBeingCompiled(cm);
                if (pack is not null)
                {
                    v.PackagesToLogInterFrom ??= [];
                    v.PackagesToLogInterFrom.Add(pack);
                }
            }
            else
            {
                dl.SetAspectFromCommandLine(LT, false);
            }
            v.VerboseCheckingState = 1;
        }
        else
        {
            v.VerboseCheckingState = v.VerboseCheckingState != 0 ? 0 : 1;
            if (v.VerboseCheckingState == 0)
            {
                dl.SetAllAspects(false);
            }
            else
            {
                dl.SetAspect(cm.Kinds.MatchingDA, true);
                dl.SetAspect(cm.Kinds.KindCheckingDA, true);
                dl.SetAspect(ImperativeModule.LocalVariablesDa, true);
            }
        }
    }

    public static List<object>? PhrasesToLog(CompilerModule cm) => cm.Values.PackagesToLogInterFrom;

    public static int CompatibleWithDescription(CompilerModule cm, ParseNode? fromSpec, ParseNode? toSpec)
    {
        var f = cm.Foundation;
        var kc = cm.Kinds.KindCheckingDA;
        f.LogIf(kc, "[Can we match from: $P to: $P?]\n", fromSpec, toSpec);

        var from = Specifications.ToKind(cm, fromSpec);
        var to = Specifications.ToKind(cm, toSpec);

        var result = NeverMatch;
        if (from is not null && to is not null) result = QKinds.Compatible(cm.Kinds, from, to);
        else if (to is not null) result = SometimesMatch;

        if (Descriptions.IsQualified(cm, toSpec) != 0 || Descriptions.ToInstance(cm, toSpec) is not null)
            result = WorstCase(cm, result, SometimesMatch);

        switch (result)
        {
            case AlwaysMatch: f.LogIf(kc, "[Always]\n"); break;
            case SometimesMatch: f.LogIf(kc, "[Sometimes]\n"); break;
            case NeverMatch: f.LogIf(kc, "[Never]\n"); break;
        }
        return result;
    }

    /// <summary>Upstream's <c>AMBIGUITY_JOIN_SYNTAX_CALLBACK</c>: merges phrasal readings into one invocation list.</summary>
    public static int AmbiguityJoin(CompilerModule cm, ParseNode? existing, ParseNode? reading)
    {
        if (Specifications.IsPhrasal(cm, reading) != 0 && Node.GetType(reading) == Node.GetType(existing))
        {
            AddPrInv(cm, existing, reading);
            return 1;
        }
        return 0;
    }

    public static void AddPrInv(CompilerModule cm, ParseNode? E, ParseNode? reading)
    {
        for (ParseNode? N = reading!.Down!.Down, nextN = N?.NextAlternative; N is not null;
            N = nextN, nextN = N?.NextAlternative)
            AddSinglePrInv(cm, E, N);
    }

    public static void AddSinglePrInv(CompilerModule cm, ParseNode? E, ParseNode? N)
    {
        E = E!.Down!.Down;
        if (Invocations.SamePhraseAndTokens(cm, E, N) != 0) return;
        while (E is not null && E.NextAlternative is not null)
        {
            E = E.NextAlternative;
            if (Invocations.SamePhraseAndTokens(cm, E, N) != 0) return;
        }
        E!.NextAlternative = N;
        N!.NextAlternative = null;
    }

    public static void PerformDashInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        PerformInternalTest(cm, itc!, false);

    public static void PerformDashlogInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        PerformInternalTest(cm, itc!, true);

    /// <summary>Upstream's paragraph "Perform an internal test of Dash".</summary>
    private static void PerformInternalTest(CompilerModule cm, InternalTestCase itc, bool full)
    {
        var f = cm.Foundation;
        var W = itc.TextSupplyingTheCase;
        Kind? K = null;
        ParseNode? testTree = null, lastAlt = null;
        var svu = cm.Values.Nonterminals.SValueUncached;
        var comma = cm.Supervisor.Nonterminals.PhraseWithCommaNotation;
        var preform = cm.Words.Preform;
        svu.Multiplicitous = true;
        svu.Ins.Watched = true;
        var n = 0;
        while (Wordings.Nonempty(W))
        {
            var T = W;
            if (preform.ParseNtAgainstWordRange(comma, W) != 0)
            {
                T = comma.GetRW(1);
                W = comma.GetRW(2);
            }
            else W = Wordings.EmptyWording;
            if (preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, T) != 0)
                K = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
            else if (preform.ParseNtAgainstWordRange(svu, T) != 0)
            {
                var p = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                if (lastAlt is not null) lastAlt.NextAlternative = p;
                else testTree = p;
                lastAlt = p;
                n++;
            }
            else f.Log("Failed to parse: %W\n", T);
        }
        svu.Multiplicitous = false;
        svu.Ins.Watched = false;
        if (n > 1)
        {
            var holder = Node.New(cm.Syntax, NodeType.AmbiguityNt);
            holder.Down = testTree;
            testTree = holder;
        }
        f.Log("$m\n", testTree);
        if (K is not null)
        {
            f.Log("Dash: value of kind %u\n", K);
            if (full) TracingPhrases(cm, default);
            var rv = CheckValue(cm, testTree, K);
            var trv = "ALWAYS";
            if (rv == SometimesMatch) trv = "SOMETIMES";
            if (rv == NeverMatch) trv = "NEVER";
            f.Log("Result: %s\n", trv);
            if (full) TracingPhrases(cm, default);
            f.Log("$m\n", testTree);
        }
    }
}

public sealed partial class ValuesNonterminals
{
    private const string DashW = "inform7/values-module/Chapter 5/Dash.w";

    private int StructuralPhraseProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), new Sigil("PM_WrongContinue", DashW, 2102),
                    "this is a phrase which I don't recognise",
                    "and which isn't defined. Perhaps you wanted the phrase which " +
                    "would skip to the next repetition of a loop, since that's " +
                    "written 'continue' in some programming languages (such as C " +
                    "and Inform 6)? If so, what you want is 'next'.");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int FailedTextSubstitutionDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceInDetailProblem(cm.Problems, Task.SyntaxTree(cm), new Sigil("PM_SayAList", DashW, 2439), w,
                    "this asked to say 'a list of...'",
                    "which I read as being a general description applying to some " +
                    "lists and not others, so it's not something which can be said. " +
                    "(Maybe you meant 'the list of...' instead? That normally makes " +
                    "a definite list of whatever matches the '...' part.)");
                break;
            case 1:
                StandardProblems.SentenceInDetailProblem(cm.Problems, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", DashW, 2447), w,
                    "this asked to say something which I do not recognise",
                    "either as a value or as one of the possible text substitutions.");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int ConditionProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] | r[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int ConditionProblemPartTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ConditionProblemPartC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        var lookahead = cm.Words.Preform.PreformLookaheadMode;
        switch (r[0])
        {
            case 0:
                x = 0;
                if (!lookahead)
                {
                    LP.QuoteWording(pm, 4, w);
                    LP.IssueProblemSegment(pm, "'%4' was okay; ");
                }
                break;
            case 1:
                x = ValuesModule.InvalidCpBit;
                if (!lookahead)
                {
                    LP.QuoteWording(pm, 4, w);
                    LP.IssueProblemSegment(pm,
                        "'%4' only made sense as a value, which can't be used as a condition; ");
                }
                break;
            case 2:
                x = ValuesModule.WhenwhileCpBit + ValuesModule.InvalidCpBit;
                if (!lookahead)
                {
                    LP.QuoteWording(pm, 4, w);
                    LP.IssueProblemSegment(pm,
                        "'%4' did not make sense as a condition, but looked as if it might " +
                        "be a way to specify a beginning or end for a scene - but such things " +
                        "can't be divided by 'or'; ");
                }
                break;
            case 3:
                x = ValuesModule.WhenwhileCpBit + ValuesModule.InvalidCpBit;
                if (!lookahead)
                {
                    LP.QuoteWording(pm, 4, w);
                    LP.IssueProblemSegment(pm, "'%4' did not make sense; ");
                }
                break;
            case 4:
                x = ValuesModule.InvalidCpBit;
                if (!lookahead)
                {
                    LP.QuoteWording(pm, 4, w);
                    LP.IssueProblemSegment(pm, "'%4' did not make sense; ");
                }
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int UnknownTextShapeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = ValuesModule.SayUtshape; break;
            case 1: x = ValuesModule.ListUtshape; break;
            case 2: x = ValuesModule.NoUtshape; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnknownTextSubstitutionProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        switch (r[0])
        {
            case 0:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_SayComma", DashW, 2655));
                LP.IssueProblemSegment(pm,
                    "In the line %1, I was expecting that '%2' would be something to " +
                    "'say', but unexpectedly it began with a comma. The usual form is " +
                    "just 'say \"text\"', perhaps with some substitutions in square " +
                    "brackets within the quoted text, but no commas.");
                LP.IssueProblemEnd(pm);
                break;
            case 1:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_SayUnicode", DashW, 2664));
                LP.IssueProblemSegment(pm,
                    "In the line %1, I was expecting that '%2' would be something to " +
                    "'say', but it didn't look like any form of 'say' that I know. " +
                    "So I tried to read '%2' as a Unicode character, which seemed " +
                    "likely because of the word 'unicode', but that didn't work either. " +
                    "%PUnicode characters can be written either using their decimal " +
                    "numbers - for instance, 'Unicode 2041' - or with their standard " +
                    "names - 'Unicode Latin small ligature oe'. For efficiency reasons " +
                    "these names are only available if you ask for them; to make them " +
                    "available, you need to 'Include Unicode Character Names by Graham " +
                    "Nelson' or, if you really need more, 'Include Unicode Full " +
                    "Character Names by Graham Nelson'.");
                LP.IssueProblemEnd(pm);
                break;
            case 2:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_SayUnknownCondition", DashW, 2689));
                LP.IssueProblemSegment(pm,
                    "In the line %1, I was expecting that '%2' would be something to " +
                    "'say', but it didn't look like any form of 'say' that I know. So " +
                    "I tried to read '%2' as a value of some kind (because it's legal " +
                    "to say values), but couldn't make sense of it that way either. " +
                    "%PSometimes this happens because punctuation has gone wrong - " +
                    "for instance, if you've omitted a semicolon or full stop at the " +
                    "end of the 'say' phrase.");
                LP.IssueProblemSegment(pm,
                    "%PNames which end in 'condition' often represent the current " +
                    "state of something which can be in any one of three or more " +
                    "states. This will only be the case if you have explicitly said " +
                    "so, with a line like 'The rocket is either dry, fuelled or launched.' - " +
                    "in which case the value 'rocket condition' will always be one " +
                    "of 'dry', 'fuelled' or 'launched'. Note that all of this only " +
                    "applies to a list of three or more possibilities - a thing can " +
                    "have any number of either/or properties. For instance, a " +
                    "container is open or closed, but it also transparent or opaque. " +
                    "Neither of these counts as its 'condition'.");
                LP.IssueProblemEnd(pm);
                break;
            case 3:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_SayElseMisplaced", DashW, 2680));
                LP.IssueProblemSegment(pm,
                    "In the line %1, I was expecting that '%2' would be something to " +
                    "'say', but unexpectedly I found an 'otherwise' (or 'else'). That " +
                    "would be fine inside an '[if ...]' part of the text, but doesn't " +
                    "make sense on its own.");
                LP.IssueProblemEnd(pm);
                break;
            case 4:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_SayUnknown", DashW, 2712));
                LP.IssueProblemSegment(pm,
                    "In the line %1, I was expecting that '%2' would be something to " +
                    "'say', but it didn't look like any form of 'say' that I know. So " +
                    "I tried to read '%2' as a value of some kind (because it's legal " +
                    "to say values), but couldn't make sense of it that way either. " +
                    "%PSometimes this happens because punctuation has gone wrong - " +
                    "for instance, if you've omitted a semicolon or full stop at the " +
                    "end of the 'say' phrase.");
                LP.IssueProblemEnd(pm);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>Upstream's paragraph "Issue a problem for an unknown value": the opening of the message.</summary>
    private static void UnknownValueOpening(CompilerModule cm) =>
        LP.IssueProblemSegment(cm.Problems,
            "In the sentence %1, I was expecting to read %3, but instead found some " +
            "text that I couldn't understand - '%2'. ");

    /// <summary>Upstream's paragraph "Issue PM_Unknown problem".</summary>
    private static void IssueUnknownProblem(CompilerModule cm)
    {
        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), new Sigil("PM_Unknown", DashW, 2860));
        UnknownValueOpening(cm);
        LP.IssueProblemEnd(cm.Problems);
    }

    private int UnknownValueProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        switch (r[0])
        {
            case 0:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_NumberOfTurns", DashW, 2787));
                UnknownValueOpening(cm);
                LP.IssueProblemSegment(pm,
                    "%PPerhaps by 'turns' you meant the number of turns of play to date? " +
                    "If so, try 'turn count' instead.");
                LP.IssueProblemEnd(pm);
                break;
            case 1:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_OutOfPlay", DashW, 2795));
                UnknownValueOpening(cm);
                LP.IssueProblemSegment(pm,
                    "%PPeople sometimes say that things or people removed from all " +
                    "rooms are 'out of play', but Inform uses the adjective " +
                    "'off-stage' - for instance, 'if the ball is off-stage'. " +
                    "If you would like 'out of play' to work, you could always " +
                    "write 'Definition: A thing is out of play if it is off-stage.' " +
                    "Then the two would be equivalent.");
                LP.IssueProblemEnd(pm);
                break;
            case 2:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_MidTextUnicode", DashW, 2827));
                UnknownValueOpening(cm);
                LP.IssueProblemSegment(pm,
                    "%PMaybe you intended this to produce a Unicode character? " +
                    "Unicode characters can be written either using their decimal " +
                    "numbers - for instance, 'Unicode 2041' - or with their standard " +
                    "names - 'Unicode Latin small ligature oe'. For the full list of " +
                    "those names, see the Unicode standard version 15.0.0.");
                LP.IssueProblemEnd(pm);
                break;
            case 3:
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_UnknownCondition", DashW, 2838));
                UnknownValueOpening(cm);
                LP.IssueProblemSegment(pm,
                    "%PNames which end in 'condition' often represent the current " +
                    "state of something which can be in any one of three or more " +
                    "states. Names like this only work if you've declared them, with " +
                    "a line like 'The rocket is either dry, fuelled or launched.' - " +
                    "in which case the value 'rocket condition' will always be one " +
                    "of 'dry', 'fuelled' or 'launched'. Maybe you forgot to declare " +
                    "something like this, or mis-spelled the name of the owner?");
                LP.IssueProblemEnd(pm);
                break;
            case 4:
                IssueUnknownProblem(cm);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnknownUseOptionDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        switch (r[0])
        {
            case 0:
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_OptionlessOption", DashW, 2807));
                UnknownValueOpening(cm);
                LP.IssueProblemSegment(pm,
                    "%PThe names of use options, on the rare occasions when they " +
                    "appear as values, always end with the word 'option' - for " +
                    "instance, we have to write 'American dialect option' not " +
                    "'American dialect'. As your text here doesn't end with the " +
                    "word 'option', perhaps you've forgotten this arcane rule?");
                LP.IssueProblemEnd(pm);
                break;
            case 1:
                IssueUnknownProblem(cm);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnknownActivityDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        switch (r[0])
        {
            case 0:
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_ActivityOf", DashW, 2818));
                UnknownValueOpening(cm);
                LP.IssueProblemSegment(pm,
                    "%PActivity names rarely end with 'of': for instance, when we talk " +
                    "about 'printing the name of something', properly speaking " +
                    "the activity is called 'printing the name'. Maybe that's it?");
                LP.IssueProblemEnd(pm);
                break;
            case 1:
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_ActivityWithFor", DashW, 2851));
                UnknownValueOpening(cm);
                LP.IssueProblemSegment(pm,
                    "%PWere you by any chance meaning to refer to an activity by name, " +
                    "and used the word 'for' at the end of that name? If so, try removing " +
                    "just the word 'for'.");
                LP.IssueProblemEnd(pm);
                break;
            case 2:
                IssueUnknownProblem(cm);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}
