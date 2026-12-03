// Ported from Inform 7, if module: Chapter 3/Timed Rules.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>timed_rules_rfd_data</c>.</summary>
public sealed class TimedRulesRfdData : Allocated
{
    public int EventTime;
    public Wording EventName;
    public List<ParseNode>? UsesAsEvent;
}

public sealed partial class IFModule
{
    public const int NotATimedEvent = -1; // NOT_A_TIMED_EVENT
    public const int NoFixedTime = -2; // NO_FIXED_TIME
    public const int NotAnEvent = -3; // NOT_AN_EVENT
}

public sealed partial class IFNonterminals
{
    private int EventRulePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = IFModule.NoFixedTime; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), TimedRules.P("PM_AtTimeThat", 45),
                    "this seems to use 'that' where it should use 'when'",
                    "assuming it's trying to apply a rule to an event. (The convention is that any " +
                    "rule beginning 'At' is a timed one. The time can either be a fixed time, as in " +
                    "'At 11:10 AM: ...', or the time when some named event takes place, as in 'At the " +
                    "time when the clock chimes: ...'.)");
                break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), TimedRules.P("PM_AtWithoutTime", 53),
                    "'at' what time? No description of a time is given",
                    "which means that this rule can never have effect. (The convention is that any " +
                    "rule beginning 'At' is a timed one. The time can either be a fixed time, as in " +
                    "'At 11:10 AM: ...', or the time when some named event takes place, as in 'At the " +
                    "time when the clock chimes: ...'.)");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class TimedRules
{
    /// <summary>Upstream's <c>mark_event_used_ISINC</c>.</summary>
    public const int MarkEventUsedIsinc = 35;

    internal static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Timed Rules.w", line);

    /// <summary>Upstream's <c>RFD_FEATURE_DATA(timed_rules, rfd)</c>.</summary>
    private static TimedRulesRfdData? Data(CompilerModule cm, RuleFamilyData rfd) =>
        (TimedRulesRfdData?)rfd.FeatureRfd[cm.If.TimedRulesFeature!.AllocationId];

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.NewRuleDefnNotifyPlug,
            (Func<CompilerModule, ImperativeDefn?, RuleFamilyData?, int>)NewRuleDefnNotify);
        PluginCalls.Plug(cm, CoreModule.InlineAnnotationPlug, (Func<CompilerModule, int, ParseNode?, int>)InlineAnnotation);
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter5Cseq)
        {
            Sequence.Bench(cm, sequenceTimer, "RTRules__annotate_timed_rules_with_usage", RTRules.AnnotateTimedRulesWithUsage);
            Sequence.Bench(cm, sequenceTimer, "TimedRules__check_for_unused", CheckForUnused);
        }
        return 0;
    }

    public static int NewRuleDefnNotify(CompilerModule cm, ImperativeDefn? id, RuleFamilyData? rfd)
    {
        var m = cm.If;
        rfd!.FeatureRfd[m.TimedRulesFeature!.AllocationId] = NewRfdData(cm, rfd);
        var W = rfd.UsagePreamble;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.EventRulePreamble, W) != 0)
        {
            var t = cm.Words.Nonterminals.MostRecentResult;
            rfd.UsagePreamble = Wordings.EmptyWording;
            rfd.NotInRulebook = 1;
            Data(cm, rfd)!.EventTime = t;
            if (t == IFModule.NoFixedTime)
            {
                if (Wordings.Nonempty(rfd.ConstantName))
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NamedTimedEvent", 71),
                        "this rule tries to have two names at once",
                        "since it has an event-like name at the front and then also a " +
                        "'(this is...)' name at the back. That's not allowed: `(this is ...)` " +
                        "cannot be used with timed rules.");
                    rfd.ConstantName = Wordings.EmptyWording;
                }
                var EW = m.Nonterminals.EventRulePreamble.GetRW(1);
                EW = Articles.RemoveThe(cm.Linguistics, EW);
                Data(cm, rfd)!.EventName = EW;
                rfd.ConstantName = EW;
            }
        }
        return 0;
    }

    public static TimedRulesRfdData? NewRfdData(CompilerModule cm, RuleFamilyData? rfd)
    {
        var trfd = cm.Foundation.Memory.Create<TimedRulesRfdData>();
        trfd.EventTime = IFModule.NotATimedEvent;
        trfd.EventName = Wordings.EmptyWording;
        trfd.UsesAsEvent = [];
        return trfd;
    }

    public static List<ParseNode>? GetUsesAsEvent(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.RuleIdf) return null;
        var rfd = (RuleFamilyData)id.FamilySpecificData!;
        return Data(cm, rfd)!.UsesAsEvent;
    }

    public static int GetTimingOfEvent(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.RuleIdf) return IFModule.NotATimedEvent;
        var rfd = (RuleFamilyData)id.FamilySpecificData!;
        if (Data(cm, rfd) is null) return IFModule.NotATimedEvent;
        return Data(cm, rfd)!.EventTime;
    }

    public static Wording GetWordingOfEvent(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.RuleIdf) return Wordings.EmptyWording;
        var rfd = (RuleFamilyData)id.FamilySpecificData!;
        return Data(cm, rfd)!.EventName;
    }

    private static void NonconstantEvent(CompilerModule cm, ParseNode? supplied)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, Node.GetText(supplied));
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_NonconstantEvent", 158));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "You wrote %1, but '%2' isn't the name of any timed event that I know of. " +
            "(These need to be set up in a special way, like so - 'At the time when stuff " +
            "happens: ...' creates a timed event called 'stuff happens'.)");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    public static int InlineAnnotation(CompilerModule cm, int annot, ParseNode? supplied)
    {
        if (annot == MarkEventUsedIsinc)
        {
            if (Rvalues.IsCONSTANTConstruction(cm, supplied, cm.Kinds.ConRule) != 0)
            {
                var R = Rvalues.ToRule(cm, supplied);
                var id = Rules.GetImperativeDefinition(cm, R);
                if (id is not null)
                {
                    var t = GetTimingOfEvent(cm, id);
                    if (t == IFModule.NoFixedTime)
                    {
                        var L = GetUsesAsEvent(cm, id);
                        L!.Add(cm.Syntax.CurrentSentence!);
                    }
                    else NonconstantEvent(cm, supplied);
                }
                else NonconstantEvent(cm, supplied);
            }
            else NonconstantEvent(cm, supplied);
            return 1;
        }
        return 0;
    }

    public static void CheckForUnused(CompilerModule cm)
    {
        foreach (var id in cm.Foundation.Memory.LoopOver<ImperativeDefn>())
            if (GetTimingOfEvent(cm, id) == IFModule.NoFixedTime)
                if (GetUsesAsEvent(cm, id)!.Count == 0)
                {
                    cm.Syntax.CurrentSentence = id.At;
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_UnusedTimedEvent", 175),
                        "this sets up a timed event which is never used",
                        "since you never use any of the phrases which could cause it. (A timed " +
                        "event is just a name, and it needs other instructions elsewhere before " +
                        "it can have any effect.)");
                }
    }
}
