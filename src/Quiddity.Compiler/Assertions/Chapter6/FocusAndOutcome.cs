// Ported from Inform 7, assertions module: Chapter 6/Focus and Outcome.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>focus</c>.</summary>
public sealed class Focus
{
    public Kind? FocusKind;
}

/// <summary>Upstream's <c>outcomes</c>.</summary>
public sealed class Outcomes
{
    public Kind? OutcomeKind;
    public int DefaultOutcomeDeclared;
    public int DefaultRuleOutcome;
    public RulebookOutcome? DefaultNamedOutcome;
    public List<RulebookOutcome>? NamedOutcomes;
}

/// <summary>Upstream's <c>rulebook_outcome</c>.</summary>
public sealed class RulebookOutcome : Allocated
{
    public NamedRulebookOutcome? OutcomeName;
    public int KindOfOutcome;
}

/// <summary>Upstream's <c>named_rulebook_outcome</c>.</summary>
public sealed class NamedRulebookOutcome : Allocated
{
    public Noun? Name;
    public NroCompilationData CompilationData = new();
}

public sealed partial class AssertionsModule
{
    public const int NoOutcome = 0; // NO_OUTCOME
    public const int SuccessOutcome = 1; // SUCCESS_OUTCOME
    public const int FailureOutcome = 2; // FAILURE_OUTCOME

    public Outcomes? OutcomesBeingParsed; // outcomes_being_parsed
}

public sealed partial class AssertionsNonterminals
{
    private int NamedRulebookOutcomeR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("named_rulebook_outcome_NTMR");

    private int RulebookPropertyC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_property_NTMC");

    private int RulebookDefaultOutcomeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_default_outcome_NTMC");

    private int RulebookOutcomeListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_outcome_list_NTMC");

    private int RulebookOutcomeTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_outcome_tail_NTMC");

    private int RulebookOutcomeSettingEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_outcome_setting_entry_NTMC");

    private int FormOfNamedRuleOutcomeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("form_of_named_rule_outcome_NTMC");

    private int RuleOutcomeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rule_outcome_NTMC");
}

public static partial class FocusAndOutcome
{
    public static int ActionFocus(CompilerModule cm, Focus? foc) =>
        throw Seam.NotPorted("FocusAndOutcome__action_focus");

    public static Kind? GetFocusParameterKind(CompilerModule cm, Focus? foc) =>
        throw Seam.NotPorted("FocusAndOutcome__get_focus_parameter_kind");

    public static void InitialiseFocus(CompilerModule cm, Focus? foc, Kind? K) =>
        throw Seam.NotPorted("FocusAndOutcome__initialise_focus");

    public static void FocusOnNothing(CompilerModule cm, Focus? foc) =>
        throw Seam.NotPorted("FocusAndOutcome__focus_on_nothing");

    public static RulebookOutcome? RboFromContext(CompilerModule cm, NamedRulebookOutcome? nro, IdBody? idb) =>
        throw Seam.NotPorted("FocusAndOutcome__rbo_from_context");

    public static Rulebook? RulebookNotSupporting(CompilerModule cm, NamedRulebookOutcome? nro, IdBody? idb) =>
        throw Seam.NotPorted("FocusAndOutcome__rulebook_not_supporting");

    public static void InitialiseOutcomes(CompilerModule cm, Outcomes? outs, Kind? K, int def) =>
        throw Seam.NotPorted("FocusAndOutcome__initialise_outcomes");

    public static void SetDefaultOutcome(CompilerModule cm, Outcomes? outs, int def) =>
        throw Seam.NotPorted("FocusAndOutcome__set_default_outcome");

    public static Kind? GetOutcomeKind(CompilerModule cm, Outcomes? outs) =>
        throw Seam.NotPorted("FocusAndOutcome__get_outcome_kind");

    public static NamedRulebookOutcome? RbnoByName(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("FocusAndOutcome__rbno_by_name");

    public static void FreshOutcome(CompilerModule cm, Outcomes? outs, Wording OW, int koo, int def) =>
        throw Seam.NotPorted("FocusAndOutcome__fresh_outcome");

    public static void ParseProperties(CompilerModule cm, Rulebook? B, Wording W) =>
        throw Seam.NotPorted("FocusAndOutcome__parse_properties");
}
