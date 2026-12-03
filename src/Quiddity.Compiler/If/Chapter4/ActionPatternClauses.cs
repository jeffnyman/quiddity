// Ported from Inform 7, if module: Chapter 4/Action Pattern Clauses.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>ap_clause</c>.</summary>
public sealed class ApClause
{
    public int ClauseID;
    public SharedVariable? StvToMatch;
    public ParseNode? ClauseSpec;
    public int ClauseOptions;
    public ApClause? Next;
}

public sealed partial class IFModule
{
    public const int ParametricApClause = 0; // PARAMETRIC_AP_CLAUSE
    public const int ActorApClause = 1; // ACTOR_AP_CLAUSE
    public const int NounApClause = 2; // NOUN_AP_CLAUSE
    public const int SecondApClause = 3; // SECOND_AP_CLAUSE
    public const int InApClause = 4; // IN_AP_CLAUSE
    public const int InThePresenceOfApClause = 5; // IN_THE_PRESENCE_OF_AP_CLAUSE
    public const int WhenApClause = 6; // WHEN_AP_CLAUSE
    public const int TailApClause = 7; // TAIL_AP_CLAUSE
    public const int AllowRegionAsRoomApcopt = 1; // ALLOW_REGION_AS_ROOM_APCOPT
    public const int ActorIsNotPlayerApcopt = 2; // ACTOR_IS_NOT_PLAYER_APCOPT
    public const int RequestApcopt = 4; // REQUEST_APCOPT
    public const int ParametricApca = 0; // PARAMETRIC_APCA
    public const int PrimaryApca = 1; // PRIMARY_APCA
    public const int InApca = 2; // IN_APCA
    public const int PresenceApca = 3; // PRESENCE_APCA
    public const int WhenApca = 4; // WHEN_APCA
    public const int TailApca = 5; // TAIL_APCA
    public const int MiscApca = 6; // MISC_APCA
}

public static partial class APClauses
{
    public static int ClauseIDForActionVariable(CompilerModule cm, SharedVariable? stv) =>
        throw Seam.NotPorted("APClauses__clause_ID_for_action_variable");

    public static void WriteClauseID(CompilerModule cm, TextStream? OUT, int C, SharedVariable? stv) =>
        throw Seam.NotPorted("APClauses__write_clause_ID");

    public static ApClause? FindClause(CompilerModule cm, ActionPattern? ap, int C, int make) =>
        throw Seam.NotPorted("APClauses__find_clause");

    public static ApClause? Clause(CompilerModule cm, ActionPattern? ap, int C) =>
        throw Seam.NotPorted("APClauses__clause");

    public static ApClause? EnsureClause(CompilerModule cm, ActionPattern? ap, int C) =>
        throw Seam.NotPorted("APClauses__ensure_clause");

    public static ParseNode? Spec(CompilerModule cm, ActionPattern? ap, int C) =>
        throw Seam.NotPorted("APClauses__spec");

    public static void SetSpec(CompilerModule cm, ActionPattern? ap, int C, ParseNode? val) =>
        throw Seam.NotPorted("APClauses__set_spec");

    public static int Validate(CompilerModule cm, ApClause? apoc, Kind? K) =>
        throw Seam.NotPorted("APClauses__validate");

    public static int Opt(CompilerModule cm, ApClause? apoc, int opt) =>
        throw Seam.NotPorted("APClauses__opt");

    public static void SetOpt(CompilerModule cm, ApClause? apoc, int opt) =>
        throw Seam.NotPorted("APClauses__set_opt");

    public static void ClearOpt(CompilerModule cm, ApClause? apoc, int opt) =>
        throw Seam.NotPorted("APClauses__clear_opt");

    public static void Write(CompilerModule cm, TextStream? OUT, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__write");

    public static void MakeActorAnyoneExceptPlayer(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__make_actor_anyone_except_player");

    public static int ActorIsAnyoneExceptPlayer(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__actor_is_anyone_except_player");

    public static void SetRequest(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__set_request");

    public static void ClearRequest(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__clear_request");

    public static int IsRequest(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__is_request");

    public static void SetActionVariableSpec(CompilerModule cm, ActionPattern? ap, SharedVariable? stv, ParseNode? spec) =>
        throw Seam.NotPorted("APClauses__set_action_variable_spec");

    public static ApClause? AdvanceToNextAvClause(CompilerModule cm, ApClause? apoc) =>
        throw Seam.NotPorted("APClauses__advance_to_next_av_clause");

    public static int HasActionVariableClauses(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__has_action_variable_clauses");

    public static int CountActionVariableClauses(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__count_action_variable_clauses");

    public static int CompareSpecificityOfAvClauses(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2) =>
        throw Seam.NotPorted("APClauses__compare_specificity_of_av_clauses");

    public static int Aspect(CompilerModule cm, ApClause? apoc) =>
        throw Seam.NotPorted("APClauses__aspect");

    public static int NumberWithAspect(CompilerModule cm, ActionPattern? ap, int A) =>
        throw Seam.NotPorted("APClauses__number_with_aspect");

    public static int CountAspects(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__count_aspects");

    public static int ViableInPastTense(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("APClauses__viable_in_past_tense");

    public static int PtaAcceptable(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("APClauses__pta_acceptable");

    public static int CompareSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2) =>
        throw Seam.NotPorted("APClauses__compare_specificity");

    public static int CmpClause(CompilerModule cm, int C, ActionPattern? ap1, ActionPattern? ap2) =>
        throw Seam.NotPorted("APClauses__cmp_clause");

    public static int CmpClauses(CompilerModule cm, int C1, ActionPattern? ap1, int C2, ActionPattern? ap2) =>
        throw Seam.NotPorted("APClauses__cmp_clauses");
}
