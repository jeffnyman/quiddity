// Ported from Inform 7, if module: Chapter 4/Going.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int GoingFromApClause = 8; // GOING_FROM_AP_CLAUSE
    public const int GoingToApClause = 9; // GOING_TO_AP_CLAUSE
    public const int GoingThroughApClause = 10; // GOING_THROUGH_AP_CLAUSE
    public const int GoingByApClause = 11; // GOING_BY_AP_CLAUSE
    public const int PushingApClause = 12; // PUSHING_AP_CLAUSE
    public const int GoingApca = 7; // GOING_APCA
    public const int NowhereApClauseOption = 1; // NOWHERE_AP_CLAUSE_OPTION
    public const int SomewhereApClauseOption = 2; // SOMEWHERE_AP_CLAUSE_OPTION
    public const int NoDefinedClauseValues = 13; // NO_DEFINED_CLAUSE_VALUES
    public const int NoDefinedApcaValues = 8; // NO_DEFINED_APCA_VALUES

    public ActionName? GoingAction; // going_action
    public ParseNode? PmGoingWrongKindIssuedAt; // PM_GoingWrongKind_issued_at
    public ParseNode? PmGoingWithoutObjectIssuedAt; // PM_GoingWithoutObject_issued_at
}

public sealed partial class IFNonterminals
{
    private int GoingActionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("going_action_NTMC");

    private int GoingActionIrregularOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("going_action_irregular_operand_NTMC");
}

public static partial class GoingPlugin
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("GoingPlugin__start");

    public static int NewActionNotify(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("GoingPlugin__new_action_notify");

    public static InterName? Id(CompilerModule cm) =>
        throw Seam.NotPorted("GoingPlugin__id");

    public static int WriteClauseID(CompilerModule cm, TextStream? OUT, int C) =>
        throw Seam.NotPorted("GoingPlugin__write_clause_ID");

    public static int Aspect(CompilerModule cm, int C, ref int A) =>
        throw Seam.NotPorted("GoingPlugin__aspect");

    public static int DivertClauseID(CompilerModule cm, SharedVariable? stv, ref int id) =>
        throw Seam.NotPorted("GoingPlugin__divert_clause_ID");

    public static int NewClause(CompilerModule cm, ActionPattern? ap, ApClause? apoc) =>
        throw Seam.NotPorted("GoingPlugin__new_clause");

    public static void GoNowhere(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("GoingPlugin__go_nowhere");

    public static int GoingNowhere(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("GoingPlugin__going_nowhere");

    public static void GoSomewhere(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("GoingPlugin__go_somewhere");

    public static int GoingSomewhere(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("GoingPlugin__going_somewhere");

    public static int ParseClause(CompilerModule cm, ActionName? an, AnlClause? c, ref int bits) =>
        throw Seam.NotPorted("GoingPlugin__parse_clause");

    public static int ActOnOptions(CompilerModule cm, AnlEntry? entry, int entryOptions, ref int fail) =>
        throw Seam.NotPorted("GoingPlugin__act_on_options");

    public static int Validate(CompilerModule cm, ActionName? an, AnlClause? c, ref int outcome) =>
        throw Seam.NotPorted("GoingPlugin__validate");

    public static int CheckClause(CompilerModule cm, ParseNode? spec, string? keyword, Kind? ka, Kind? kb) =>
        throw Seam.NotPorted("GoingPlugin__check_clause");

    public static int NeedToCheckDestinationExists(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("GoingPlugin__need_to_check_destination_exists");

    public static int CompareSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2, ref int rv, ref int ignoreIn) =>
        throw Seam.NotPorted("GoingPlugin__compare_specificity");
}
