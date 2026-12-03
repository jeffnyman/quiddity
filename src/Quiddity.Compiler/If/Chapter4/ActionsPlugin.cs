// Ported from Inform 7, if module: Chapter 4/Actions Plugin.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int OowActClause = 1; // OOW_ACT_CLAUSE
    public const int PpActClause = 2; // PP_ACT_CLAUSE
    public const int ApplyingActClause = 3; // APPLYING_ACT_CLAUSE
    public const int LightActClause = 4; // LIGHT_ACT_CLAUSE
    public const int AbbrevActClause = 5; // ABBREV_ACT_CLAUSE

    public ActionName? WaitingAction; // waiting_action
    public Property? PActionBitmap; // P_action_bitmap
    public ActionName? AnBeingParsed; // an_being_parsed
    public int[] AnClausesFilled = new int[6]; // an_clauses_filled
}

public sealed partial class IFNonterminals
{
    private int WaitingActionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("waiting_action_NTMC");

    private int NewActionSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_action_sentence_object_NTMC");

    private int NewActionSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_action_sentence_object_unarticled_NTMC");

    private int NounphraseActionableC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("nounphrase_actionable_NTMC");

    private int VariableCreationTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("variable_creation_tail_NTMC");

    private int ActionSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_sentence_subject_NTMC");

    private int ActionSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_sentence_object_NTMC");

    private int ActionClausesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_clauses_NTMC");

    private int ActionClauseTerminatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_clause_terminated_NTMC");

    private int ActionClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_clause_NTMC");

    private int ActionApplicationsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_applications_NTMC");

    private int ActReqC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("act_req_NTMC");

    private int ActReqInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("act_req_inner_NTMC");

    private int ActionAccessC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_access_NTMC");

    private int ActionClausesDiagnosingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_clauses_diagnosing_NTMC");

    private int ActionClauseDiagnosingTerminatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_clause_diagnosing_terminated_NTMC");

    private int ActionClauseDiagnosingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_clause_diagnosing_NTMC");

    private int ActionApplicationsDiagnosingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_applications_diagnosing_NTMC");
}

public static partial class ActionsPlugin
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ActionsPlugin__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("ActionsPlugin__production_line");

    public static void NoticeNewActionName(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionsPlugin__notice_new_action_name");

    public static ActionName? DefaultActionName(CompilerModule cm) =>
        throw Seam.NotPorted("ActionsPlugin__default_action_name");

    public static int ActionsOfferedSpecification(CompilerModule cm, ParseNode? owner, Wording W) =>
        throw Seam.NotPorted("ActionsPlugin__actions_offered_specification");

    public static int CompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("ActionsPlugin__complete_model");

    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("ActionsPlugin__make_special_meanings");

    public static int NewActionSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("ActionsPlugin__new_action_SMF");

    public static void ClearClauses(CompilerModule cm) =>
        throw Seam.NotPorted("ActionsPlugin__clear_clauses");

    public static void Clause(CompilerModule cm, int N) =>
        throw Seam.NotPorted("ActionsPlugin__clause");
}
