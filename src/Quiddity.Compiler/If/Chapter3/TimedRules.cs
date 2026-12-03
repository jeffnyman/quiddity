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
    private int EventRulePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("event_rule_preamble_NTMC");
}

public static partial class TimedRules
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("TimedRules__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("TimedRules__production_line");

    public static int NewRuleDefnNotify(CompilerModule cm, ImperativeDefn? id, RuleFamilyData? rfd) =>
        throw Seam.NotPorted("TimedRules__new_rule_defn_notify");

    public static TimedRulesRfdData? NewRfdData(CompilerModule cm, RuleFamilyData? rfd) =>
        throw Seam.NotPorted("TimedRules__new_rfd_data");

    public static List<object>? GetUsesAsEvent(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("TimedRules__get_uses_as_event");

    public static int GetTimingOfEvent(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("TimedRules__get_timing_of_event");

    public static Wording GetWordingOfEvent(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("TimedRules__get_wording_of_event");

    public static int InlineAnnotation(CompilerModule cm, int annot, ParseNode? supplied) =>
        throw Seam.NotPorted("TimedRules__inline_annotation");

    public static void CheckForUnused(CompilerModule cm) =>
        throw Seam.NotPorted("TimedRules__check_for_unused");
}
