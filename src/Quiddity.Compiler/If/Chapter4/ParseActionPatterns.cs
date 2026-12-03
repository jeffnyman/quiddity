// Ported from Inform 7, if module: Chapter 4/Parse Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int MiscPapf = 1; // MISC_PAPF
    public const int NoparticiplePapf = 2; // NOPARTICIPLE_PAPF
    public const int MixednounsPapf = 3; // MIXEDNOUNS_PAPF
    public const int WhenPapf = 4; // WHEN_PAPF
    public const int WhenokayPapf = 5; // WHENOKAY_PAPF
    public const int ImmisciblePapf = 6; // IMMISCIBLE_PAPF
    public const int PermitTryingOmission = 1; // PERMIT_TRYING_OMISSION
    public const int ForbidNonconstantActionParameters = 2; // FORBID_NONCONSTANT_ACTION_PARAMETERS
    public const int ScanningAnlOnly = 4; // SCANNING_ANL_ONLY
    public const int SuppressApParsing = 8; // SUPPRESS_AP_PARSING
    public const int ActorRequested = 0; // ACTOR_REQUESTED
    public const int ActorNamed = 1; // ACTOR_NAMED
    public const int ActorExpUniversal = 2; // ACTOR_EXP_UNIVERSAL
    public const int ActorExpPlayer = 3; // ACTOR_EXP_PLAYER
    public const int ActorImpPlayer = 4; // ACTOR_IMP_PLAYER
    public const int NoDefinedPapfValues = 6; // NO_DEFINED_PAPF_VALUES

    public int PapFailureReason; // pap_failure_reason
    public int ParseActionPatternMode; // parse_action_pattern_mode
    public int PrevailingApTense = 0 /* IS_TENSE */; // prevailing_ap_tense
    public Wording PronominalActionWording = Wordings.EmptyWording; // pronominal_action_wording
}

public sealed partial class IFNonterminals
{
    private int IfCanOmitTryingR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_can_omit_trying_NTMR");

    private int IfNonconstantActionContextR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_nonconstant_action_context_NTMR");

    private int SApParameterC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_ap_parameter_NTMC");

    private int SActionPatternAsValueR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_action_pattern_as_value_NTMR");

    private int SActionPatternAsConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_action_pattern_as_condition_NTMC");

    private int SActionPatternAsNegatedConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_action_pattern_as_negated_condition_NTMC");

    private int SPastActionPatternAsConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_past_action_pattern_as_condition_NTMC");

    private int SPastActionPatternAsNegatedConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_past_action_pattern_as_negated_condition_NTMC");

    private int ActionPatternC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_pattern_NTMC");

    private int WeAreActionPatternC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("we_are_action_pattern_NTMC");

    private int ActionPatternNegatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_pattern_negated_NTMC");

    private int ActionPatternPastC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_pattern_past_NTMC");

    private int ActionPatternPastNegatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_pattern_past_negated_NTMC");

    private int ActorDescriptionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("actor_description_NTMR");

    private int ApThreePresentR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("ap_three_present_NTMR");

    private int ApThreePastR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("ap_three_past_NTMR");

    private int ApFourPronominalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("ap_four_pronominal_NTMC");

    private int ApFiveC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("ap_five_NTMC");

    private int ApFiveConditionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("ap_five_condition_NTMR");

    private int ApSixR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("ap_six_NTMR");
}

public static partial class ParseActionPatterns
{
    public static int EnterMode(CompilerModule cm, int pm) =>
        throw Seam.NotPorted("ParseActionPatterns__enter_mode");

    public static int ExitMode(CompilerModule cm, int pm) =>
        throw Seam.NotPorted("ParseActionPatterns__exit_mode");

    public static void RestoreMode(CompilerModule cm, int saved) =>
        throw Seam.NotPorted("ParseActionPatterns__restore_mode");

    public static int ChangeTense(CompilerModule cm, int tense) =>
        throw Seam.NotPorted("ParseActionPatterns__change_tense");

    public static void RestoreTense(CompilerModule cm, int saved) =>
        throw Seam.NotPorted("ParseActionPatterns__restore_tense");

    public static int CurrentTense(CompilerModule cm) =>
        throw Seam.NotPorted("ParseActionPatterns__current_tense");

    public static ActionNameList? ListOfActionsOnly(CompilerModule cm, Wording W, ref int anyone) =>
        throw Seam.NotPorted("ParseActionPatterns__list_of_actions_only");

    public static ActionPattern? LevelThree(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("ParseActionPatterns__level_three");

    public static ActionPattern? LevelFour(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("ParseActionPatterns__level_four");
}
