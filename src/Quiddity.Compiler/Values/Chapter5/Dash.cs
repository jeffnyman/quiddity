// Ported from Inform 7, values module: Chapter 5/Dash.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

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

public sealed partial class ValuesNonterminals
{
    private int StructuralPhraseProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("structural_phrase_problem_diagnosis_NTMC");

    private int FailedTextSubstitutionDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("failed_text_substitution_diagnosis_NTMC");

    private int ConditionProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("condition_problem_diagnosis_NTMC");

    private int ConditionProblemPartTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("condition_problem_part_tail_NTMC");

    private int ConditionProblemPartC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("condition_problem_part_NTMC");

    private int UnknownTextShapeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unknown_text_shape_NTMC");

    private int UnknownTextSubstitutionProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unknown_text_substitution_problem_diagnosis_NTMC");

    private int UnknownValueProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unknown_value_problem_diagnosis_NTMC");

    private int UnknownUseOptionDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unknown_use_option_diagnosis_NTMC");

    private int UnknownActivityDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unknown_activity_diagnosis_NTMC");
}

public static partial class Dash
{
    public static int ProblemsHaveBeenIssued(CompilerModule cm) =>
        throw Seam.NotPorted("Dash__problems_have_been_issued");

    public static int WorstCase(CompilerModule cm, int rv1, int rv2) =>
        throw Seam.NotPorted("Dash__worst_case");

    public static int CheckCondition(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Dash__check_condition");

    public static int CheckValue(CompilerModule cm, ParseNode? p, Kind? K) =>
        throw Seam.NotPorted("Dash__check_value");

    public static int CheckValueSilently(CompilerModule cm, ParseNode? p, Kind? K) =>
        throw Seam.NotPorted("Dash__check_value_silently");

    public static int CheckInvl(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Dash__check_invl");

    public static int FunnelToLevel2(CompilerModule cm, ParseNode? p, int silently) =>
        throw Seam.NotPorted("Dash__funnel_to_level_2");

    public static int TypecheckRecursive(CompilerModule cm, ParseNode? p, ParseNode? context, int considerAlternatives) =>
        throw Seam.NotPorted("Dash__typecheck_recursive");

    public static int TypecheckRecursiveInner(CompilerModule cm, ParseNode? p, ParseNode? context, int considerAlternatives) =>
        throw Seam.NotPorted("Dash__typecheck_recursive_inner");

    public static Kind? FixArithmeticOperand(CompilerModule cm, ParseNode? operand) =>
        throw Seam.NotPorted("Dash__fix_arithmetic_operand");

    public static int SetUpAnyLocalRequired(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Dash__set_up_any_local_required");

    public static int FailedOne(CompilerModule cm, ParseNode? inv, ParseNode? context, Kind? kindNeeded) =>
        throw Seam.NotPorted("Dash__failed_one");

    public static int Failed(CompilerModule cm, ref ParseNode? listOfPossibleReadings, int noOfPossibleReadings, ParseNode? context, Kind? kindNeeded) =>
        throw Seam.NotPorted("Dash__failed");

    public static void NoteInvTokenText(CompilerModule cm, ParseNode? p, int newName) =>
        throw Seam.NotPorted("Dash__note_inv_token_text");

    public static int TypecheckSingleNode(CompilerModule cm, ParseNode? p, Kind? kindExpected, int conditionContext) =>
        throw Seam.NotPorted("Dash__typecheck_single_node");

    public static int ReadingPassed(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Dash__reading_passed");

    public static string? VerdictToText(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Dash__verdict_to_text");

    public static string? QuickVerdictToText(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Dash__quick_verdict_to_text");

    public static void SetFlag(CompilerModule cm, ParseNode? p, int flag) =>
        throw Seam.NotPorted("Dash__set_flag");

    public static void ClearFlags(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Dash__clear_flags");

    public static void ClearFlag(CompilerModule cm, ParseNode? p, int flag) =>
        throw Seam.NotPorted("Dash__clear_flag");

    public static int TestFlag(CompilerModule cm, ParseNode? p, int flag) =>
        throw Seam.NotPorted("Dash__test_flag");

    public static int ValidateConditionalClause(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Dash__validate_conditional_clause");

    public static void ClearValidationCase(CompilerModule cm) =>
        throw Seam.NotPorted("Dash__clear_validation_case");

    public static int GetValidationCase(CompilerModule cm, ref ParseNode? spec, ref Kind? setK, ref Kind? setK2) =>
        throw Seam.NotPorted("Dash__get_validation_case");

    public static int ValidateParameter(CompilerModule cm, ParseNode? spec, Kind? K) =>
        throw Seam.NotPorted("Dash__validate_parameter");

    public static void TracingPhrases(CompilerModule cm, WideText text) =>
        throw Seam.NotPorted("Dash__tracing_phrases");

    public static List<object>? PhrasesToLog(CompilerModule cm) =>
        throw Seam.NotPorted("Dash__phrases_to_log");

    public static int CompatibleWithDescription(CompilerModule cm, ParseNode? fromSpec, ParseNode? toSpec) =>
        throw Seam.NotPorted("Dash__compatible_with_description");

    public static int AmbiguityJoin(CompilerModule cm, ParseNode? existing, ParseNode? reading) =>
        throw Seam.NotPorted("Dash__ambiguity_join");

    public static void AddPrInv(CompilerModule cm, ParseNode? E, ParseNode? reading) =>
        throw Seam.NotPorted("Dash__add_pr_inv");

    public static void AddSinglePrInv(CompilerModule cm, ParseNode? E, ParseNode? N) =>
        throw Seam.NotPorted("Dash__add_single_pr_inv");

    public static void PerformDashInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("Dash__perform_dash_internal_test");

    public static void PerformDashlogInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("Dash__perform_dashlog_internal_test");
}
