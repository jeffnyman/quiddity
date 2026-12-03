// Ported from Inform 7, imperative module: Chapter 2/Matching Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int ActorCpmcrange = 0; // ACTOR_CPMCRANGE
    public const int ActorIsPlayerCpmc = 1; // ACTOR_IS_PLAYER_CPMC
    public const int ActorIsNotPlayerCpmc = 2; // ACTOR_IS_NOT_PLAYER_CPMC
    public const int RequesterExistsCpmc = 3; // REQUESTER_EXISTS_CPMC
    public const int RequesterDoesNotExistCpmc = 4; // REQUESTER_DOES_NOT_EXIST_CPMC
    public const int ActorMatchesCpmc = 5; // ACTOR_MATCHES_CPMC
    public const int ActionCpmcrange = 1; // ACTION_CPMCRANGE
    public const int ActionMatchesCpmc = 6; // ACTION_MATCHES_CPMC
    public const int WhenCpmcrange = 3; // WHEN_CPMCRANGE
    public const int SetSelfToActorCpmc = 7; // SET_SELF_TO_ACTOR_CPMC
    public const int WhenConditionHoldsCpmc = 8; // WHEN_CONDITION_HOLDS_CPMC
    public const int DetailsCpmcrange = 2; // DETAILS_CPMCRANGE
    public const int NounExistsCpmc = 9; // NOUN_EXISTS_CPMC
    public const int NounIsInp1Cpmc = 10; // NOUN_IS_INP1_CPMC
    public const int SecondExistsCpmc = 11; // SECOND_EXISTS_CPMC
    public const int SecondIsInp2Cpmc = 12; // SECOND_IS_INP2_CPMC
    public const int NounMatchesAsObjectCpmc = 13; // NOUN_MATCHES_AS_OBJECT_CPMC
    public const int NounMatchesAsValueCpmc = 14; // NOUN_MATCHES_AS_VALUE_CPMC
    public const int SecondMatchesAsObjectCpmc = 15; // SECOND_MATCHES_AS_OBJECT_CPMC
    public const int SecondMatchesAsValueCpmc = 16; // SECOND_MATCHES_AS_VALUE_CPMC
    public const int PlayerLocationMatchesCpmc = 17; // PLAYER_LOCATION_MATCHES_CPMC
    public const int ActorIsSomewhereCpmc = 18; // ACTOR_IS_SOMEWHERE_CPMC
    public const int ActorLocationMatchesCpmc = 19; // ACTOR_LOCATION_MATCHES_CPMC
    public const int ParameterMatchesCpmc = 20; // PARAMETER_MATCHES_CPMC
    public const int OptionalClauseCpmc = 21; // OPTIONAL_CLAUSE_CPMC
    public const int PresenceOfMatchesCpmc = 22; // PRESENCE_OF_MATCHES_CPMC
    public const int PresenceOfInScopeCpmc = 23; // PRESENCE_OF_IN_SCOPE_CPMC
    public const int LoopOverScopeCallingCpmc = 24; // LOOP_OVER_SCOPE_CALLING_CPMC
    public const int LoopOverScopeNotCallingCpmc = 25; // LOOP_OVER_SCOPE_NOT_CALLING_CPMC
    public const int MaxCpmClauses = 256; // MAX_CPM_CLAUSES
}

public static partial class RTActionPatterns
{
    public static void CompilePatternMatch(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("RTActionPatterns__compile_pattern_match");

    public static void CompilePatternMatchActorless(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("RTActionPatterns__compile_pattern_match_actorless");

    public static void CompilePatternMatchInner(CompilerModule cm, ActionPattern? ap, int actorless) =>
        throw Seam.NotPorted("RTActionPatterns__compile_pattern_match_inner");

    public static void VariableMatchesSpecification(CompilerModule cm, NonlocalVariable? i6GlobalVariable, ParseNode? spec, Kind? verifyAsKind, int adaptRegion) =>
        throw Seam.NotPorted("RTActionPatterns__variable_matches_specification");

    public static void ValueMatchesSpecification(CompilerModule cm, ParseNode? val, int isParameter, ParseNode? spec, Kind? verifyAsKind, int adaptRegion) =>
        throw Seam.NotPorted("RTActionPatterns__value_matches_specification");
}
