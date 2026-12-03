// Ported from Inform 7, assertions module: Chapter 6/Rulebooks.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>rulebook</c>.</summary>
public sealed class Rulebook : Allocated
{
    public Wording PrimaryName;
    public Wording AlternativeName;
    public int ActionStemLength;
    public BookingList? Contents;
    public Focus MyFocus = new();
    public Outcomes MyOutcomes = new();
    public int RulesAlwaysTestActor;
    public int AutomaticallyGenerated;
    public int RunsDuringActivities;
    public SharedVariableSet? MyVariables;
    public SharedVariableAccessList? AccessibleVariables;
    public RulebookCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>rulebook_match</c>.</summary>
public sealed class RulebookMatch
{
    public Rulebook? MatchedRulebook;
    public int MatchFrom;
    public int MatchLength;
    public int AdvanceWords;
    public int TailWords;
    public Article? ArticleUsed;
    public int PlacementRequested;
}

public sealed partial class AssertionsModule
{
    public Rulebook? RbActionProcessing; // RB_action_processing
    public Rulebook? RbAfter; // RB_after
    public Rulebook? RbBefore; // RB_before
    public Rulebook? RbCarryOut; // RB_carry_out
    public Rulebook? RbCheck; // RB_check
    public Rulebook? RbInstead; // RB_instead
    public Rulebook? RbReport; // RB_report
    public Rulebook? RbSettingActionVariables; // RB_setting_action_variables
    public Rulebook? RbUnsuccessfulAttempt; // RB_unsuccessful_attempt
    public Rulebook? RbWhenSceneBegins; // RB_when_scene_begins
    public Rulebook? RbWhenSceneEnds; // RB_when_scene_ends
    public RulebookMatch ParsedRm = new(); // parsed_rm
    public int ParsedSceneStemLen; // parsed_scene_stem_len
    public Rulebook? ParsedSceneStemB; // parsed_scene_stem_B
}

public sealed partial class AssertionsNonterminals
{
    private int NewRulebookNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_rulebook_name_NTMC");

    private int RulebookNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_name_construction_NTMC");

    private int RulebookNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("rulebook_name_NTMR");

    private int RulebookStemR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("rulebook_stem_NTMR");

    private int RulebookStemInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_stem_inner_NTMC");

    private int RulebookStemInnerUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_stem_inner_unarticled_NTMC");

    private int RulebookStemNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_stem_name_NTMC");

    private int NotableRulebooksC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_rulebooks_NTMC");
}

public static partial class Rulebooks
{
    public static Rulebook? New(CompilerModule cm, Kind? createAs, Wording W, PackageRequest? R) =>
        throw Seam.NotPorted("Rulebooks__new");

    public static int ActionFocus(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__action_focus");

    public static Kind? GetFocusKind(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__get_focus_kind");

    public static void BaseOnNothing(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__base_on_nothing");

    public static Kind? GetOutcomeKind(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__get_outcome_kind");

    public static Outcomes? GetOutcomes(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__get_outcomes");

    public static Kind? KindFromContext(CompilerModule cm) =>
        throw Seam.NotPorted("Rulebooks__kind_from_context");

    public static Kind? ToKind(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__to_kind");

    public static Kind? ContainsKind(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__contains_kind");

    public static void SetAltName(CompilerModule cm, Rulebook? B, Wording AW) =>
        throw Seam.NotPorted("Rulebooks__set_alt_name");

    public static Rulebook? NewAutomatic(CompilerModule cm, Wording W, Kind? basis, int defaultOutcome, int alwaysTestActor, int forActivities, int stemLength, PackageRequest? R) =>
        throw Seam.NotPorted("Rulebooks__new_automatic");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("Rulebooks__translates");

    public static int RequiresSpecificAction(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__requires_specific_action");

    public static int IsEmpty(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__is_empty");

    public static int NoRules(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__no_rules");

    public static int RuleInRulebook(CompilerModule cm, Rule? R, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__rule_in_rulebook");

    public static Booking? FirstBooking(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__first_booking");

    public static int RunsDuringActivities(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__runs_during_activities");

    public static void ModifyRuleToSuitFocus(CompilerModule cm, Rulebook? B, Rule? R) =>
        throw Seam.NotPorted("Rulebooks__modify_rule_to_suit_focus");

    public static void LogNameOnly(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__log_name_only");

    public static void Log(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__log");

    public static SharedVariableSet? Variables(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__variables");

    public static SharedVariableAccessList? AccessibleVariables(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__accessible_variables");

    public static void AddVariable(CompilerModule cm, Rulebook? B, ParseNode? cnode) =>
        throw Seam.NotPorted("Rulebooks__add_variable");

    public static void GrantAccessToVariables(CompilerModule cm, Rulebook? B, SharedVariableSet? set) =>
        throw Seam.NotPorted("Rulebooks__grant_access_to_variables");

    public static void AttachRule(CompilerModule cm, Rulebook? B, Booking? br, int placing, int side, Rule? refRule) =>
        throw Seam.NotPorted("Rulebooks__attach_rule");

    public static void DetachRule(CompilerModule cm, Rulebook? B, Rule? R) =>
        throw Seam.NotPorted("Rulebooks__detach_rule");

    public static RulebookMatch? Match(CompilerModule cm) =>
        throw Seam.NotPorted("Rulebooks__match");

    public static int RbMatchFromDescription(CompilerModule cm, Wording W, Rulebook? SB, int len, RulebookMatch? rm) =>
        throw Seam.NotPorted("Rulebooks__rb_match_from_description");

    public static void DetectNotable(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("Rulebooks__detect_notable");
}
