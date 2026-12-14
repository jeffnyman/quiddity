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
    private const string SourceFile = "inform7/imperative-module/Chapter 2/Matching Action Patterns.w";

    public static void CompilePatternMatch(CompilerModule cm, ActionPattern? ap) =>
        CompilePatternMatchInner(cm, ap, 0);

    public static void CompilePatternMatchActorless(CompilerModule cm, ActionPattern? ap) =>
        CompilePatternMatchInner(cm, ap, 1);

    /// <summary>Upstream's <c>CPMC_NEEDED</c>, for this function and for plugins extending it.</summary>
    internal static void CpmcNeeded(ref int cpmCount, int[] needed, ApClause?[] neededApoc, int C, ApClause? A)
    {
        if (cpmCount >= ImperativeModule.MaxCpmClauses) InternalErrorException.Raise("action pattern grossly overcomplex");
        needed[cpmCount] = C;
        neededApoc[cpmCount] = A;
        cpmCount++;
    }

    public static void CompilePatternMatchInner(CompilerModule cm, ActionPattern? ap, int actorless)
    {
        if (ap is null) return;
        var f = cm.Foundation;
        f.LogIf(IFModule.ActionPatternCompilationDa, "Compiling action pattern:\n  $A\n", ap);

        if (ap.Duration is not null)
        {
            f.LogIf(IFModule.ActionPatternCompilationDa, "As past action\n");
            var copy = new ActionPattern
            {
                TextOfPattern = ap.TextOfPattern,
                ActionList = ap.ActionList,
                ParameterKind = ap.ParameterKind,
                ApClauses = ap.ApClauses,
                Duration = ap.Duration,
            };
            Chronology.CompileActionHistoryCondition(cm, ap.Duration, copy);
            return;
        }

        int cpmCount = 0;
        var needed = new int[ImperativeModule.MaxCpmClauses];
        var neededApoc = new ApClause?[ImperativeModule.MaxCpmClauses];
        void Need(int C, ApClause? A) => CpmcNeeded(ref cpmCount, needed, neededApoc, C, A);

        var KObject = cm.Kinds.KObject;
        var kindOfNoun = KObject;
        var kindOfSecond = KObject;

        // Work out the kind of the noun and second noun
        var item = ActionNameLists.FirstItem(cm, ap.ActionList);
        if (item is not null && item.ActionListed is not null)
        {
            kindOfNoun = IfActionSemantics.KindOfNoun(cm, item.ActionListed);
            if (kindOfNoun is null) kindOfNoun = KObject;
            kindOfSecond = IfActionSemantics.KindOfSecond(cm, item.ActionListed);
            if (kindOfSecond is null) kindOfSecond = KObject;
        }

        // Work out what clauses will be needed
        if (APClauses.Spec(cm, ap, IFModule.ParametricApClause) is not null)
            Need(ImperativeModule.ParameterMatchesCpmc, null);

        bool actorIsPlayer = false;
        if (actorless == 0)
        {
            bool testRequester = true;
            if (APClauses.ActorIsAnyoneExceptPlayer(cm, ap) == 0)
            {
                actorIsPlayer = true;
                var spec = APClauses.Spec(cm, ap, IFModule.ActorApClause);
                if (spec is not null)
                {
                    actorIsPlayer = false;
                    var var = Lvalues.GetNonlocalVariableIfAny(cm, spec);
                    if (var is not null && var == cm.If.PlayerVar) actorIsPlayer = true;
                    var I = Rvalues.ToObjectInstance(cm, spec);
                    if (I is not null && I == cm.If.IYourself) actorIsPlayer = true;
                }
                if (actorIsPlayer)
                {
                    Need(ImperativeModule.ActorIsPlayerCpmc, null);
                    testRequester = false;
                }
                else
                {
                    Need(ImperativeModule.ActorIsNotPlayerCpmc, null);
                    if (APClauses.Spec(cm, ap, IFModule.ActorApClause) is not null)
                        Need(ImperativeModule.ActorMatchesCpmc, null);
                }
            }
            if (testRequester)
            {
                if (APClauses.IsRequest(cm, ap) != 0)
                    Need(ImperativeModule.RequesterExistsCpmc, null);
                else
                    Need(ImperativeModule.RequesterDoesNotExistCpmc, null);
            }
        }

        if (ap.ActionList is not null && ActionNameLists.Testing(cm, ap.ActionList) != 0)
            Need(ImperativeModule.ActionMatchesCpmc, null);

        if (APClauses.Spec(cm, ap, IFModule.NounApClause) is not null)
        {
            if (ap.ActionList is null)
            {
                Need(ImperativeModule.NounExistsCpmc, null);
                Need(ImperativeModule.NounIsInp1Cpmc, null);
            }
            if (KindsBehaviour.IsObject(cm.Kinds, kindOfNoun))
                Need(ImperativeModule.NounMatchesAsObjectCpmc, null);
            else
                Need(ImperativeModule.NounMatchesAsValueCpmc, null);
        }

        if (APClauses.Spec(cm, ap, IFModule.SecondApClause) is not null)
        {
            if (ap.ActionList is null)
            {
                Need(ImperativeModule.SecondExistsCpmc, null);
                Need(ImperativeModule.SecondIsInp2Cpmc, null);
            }
            if (KindsBehaviour.IsObject(cm.Kinds, kindOfSecond))
                Need(ImperativeModule.SecondMatchesAsObjectCpmc, null);
            else
                Need(ImperativeModule.SecondMatchesAsValueCpmc, null);
        }

        if (APClauses.Spec(cm, ap, IFModule.InApClause) is not null)
        {
            if (actorIsPlayer)
            {
                Need(ImperativeModule.PlayerLocationMatchesCpmc, null);
            }
            else
            {
                Need(ImperativeModule.ActorIsSomewhereCpmc, null);
                Need(ImperativeModule.ActorLocationMatchesCpmc, null);
            }
        }

        {
            var whom = APClauses.Spec(cm, ap, IFModule.InThePresenceOfApClause);
            if (whom is not null)
            {
                var toBePresent = Specifications.ObjectExactlyDescribedIfAny(cm, whom);
                if (toBePresent is not null)
                {
                    Need(ImperativeModule.PresenceOfMatchesCpmc, null);
                    Need(ImperativeModule.PresenceOfInScopeCpmc, null);
                }
                else if (Wordings.Nonempty(Descriptions.GetCalling(cm, whom)))
                {
                    Need(ImperativeModule.LoopOverScopeCallingCpmc, null);
                }
                else
                {
                    Need(ImperativeModule.LoopOverScopeNotCallingCpmc, null);
                }
            }
        }

        for (var apoc = ap.ApClauses; apoc is not null; apoc = apoc.Next)
            if (apoc.StvToMatch is not null && apoc.ClauseSpec is not null)
                Need(ImperativeModule.OptionalClauseCpmc, apoc);

        PluginCalls.SetPatternMatchRequirements(cm, ap, ref cpmCount, needed, neededApoc);

        if (APClauses.Spec(cm, ap, IFModule.WhenApClause) is not null)
        {
            Need(ImperativeModule.SetSelfToActorCpmc, null);
            Need(ImperativeModule.WhenConditionHoldsCpmc, null);
        }

        // Compile the condition from these instructions
        var rangesFrom = new int[4];
        var rangesTo = new int[4];
        var count = new int[4];
        void CpmcRange(int ix, int F, int T)
        {
            rangesFrom[ix] = F; rangesTo[ix] = T; count[ix] = 0;
            for (int i = 0; i < cpmCount; i++)
                if (needed[i] >= F && needed[i] <= T)
                    count[ix]++;
        }
        CpmcRange(ImperativeModule.ActorCpmcrange, ImperativeModule.ActorIsPlayerCpmc, ImperativeModule.ActorMatchesCpmc);
        CpmcRange(ImperativeModule.ActionCpmcrange, ImperativeModule.ActionMatchesCpmc, ImperativeModule.ActionMatchesCpmc);
        CpmcRange(ImperativeModule.DetailsCpmcrange, ImperativeModule.NounExistsCpmc, ImperativeModule.NoDefinedCpmcValues);
        CpmcRange(ImperativeModule.WhenCpmcrange, ImperativeModule.SetSelfToActorCpmc, ImperativeModule.WhenConditionHoldsCpmc);

        void Subcondition(int range)
        {
            if (count[range] == 0) InternalErrorException.Raise("logic error in AP matcher", "inform7/imperative-module/Chapter 2/Matching Action Patterns.w", 456);
            int downs = 0;
            for (int i = 0, done = 0; i < cpmCount; i++)
            {
                int cpmc = needed[i];
                if (cpmc >= rangesFrom[range] && cpmc <= rangesTo[range])
                {
                    done++;
                    if (done < count[range])
                    {
                        EmitCode.Inv(cm, Primitives.AndBip);
                        EmitCode.Down(cm); downs++;
                    }
                    CompileClause(cm, ap, cpmc, neededApoc[i], kindOfNoun, kindOfSecond);
                }
            }
            while (downs > 0) { EmitCode.Up(cm); downs--; }
        }

        const int ACTOR = ImperativeModule.ActorCpmcrange, ACTION = ImperativeModule.ActionCpmcrange,
            DETAILS = ImperativeModule.DetailsCpmcrange, WHEN = ImperativeModule.WhenCpmcrange;
        CompileConditions.Begin(cm);
        if (ActionNameLists.ListwiseNegated(cm, ap.ActionList) != 0)
        {
            if (count[ACTOR] > 0)
            {
                EmitCode.Inv(cm, Primitives.AndBip);
                EmitCode.Down(cm);
                Subcondition(ACTOR);
            }
            if (count[WHEN] > 0)
            {
                EmitCode.Inv(cm, Primitives.AndBip);
                EmitCode.Down(cm);
            }
            EmitCode.Inv(cm, Primitives.NotBip);
            EmitCode.Down(cm);
            if (count[ACTION] == 0 && count[DETAILS] == 0)
            {
                EmitCode.ValFalse(cm);
            }
            else
            {
                if (count[ACTION] > 0 && count[DETAILS] > 0)
                {
                    EmitCode.Inv(cm, Primitives.AndBip);
                    EmitCode.Down(cm);
                }
                if (count[ACTION] > 0) Subcondition(ACTION);
                if (count[DETAILS] > 0) Subcondition(DETAILS);
                if (count[ACTION] > 0 && count[DETAILS] > 0) EmitCode.Up(cm);
            }
            EmitCode.Up(cm);
            if (count[WHEN] > 0)
            {
                Subcondition(WHEN);
                EmitCode.Up(cm);
            }
            if (count[ACTOR] > 0) EmitCode.Up(cm);
        }
        else
        {
            int downs = 0;
            if (count[ACTION] > 0)
            {
                if (count[ACTOR] + count[DETAILS] + count[WHEN] > 0)
                {
                    EmitCode.Inv(cm, Primitives.AndBip);
                    EmitCode.Down(cm); downs++;
                }
                Subcondition(ACTION);
            }
            if (count[ACTOR] > 0)
            {
                if (count[DETAILS] + count[WHEN] > 0)
                {
                    EmitCode.Inv(cm, Primitives.AndBip);
                    EmitCode.Down(cm); downs++;
                }
                Subcondition(ACTOR);
            }
            if (count[DETAILS] > 0)
            {
                if (count[WHEN] > 0)
                {
                    EmitCode.Inv(cm, Primitives.AndBip);
                    EmitCode.Down(cm); downs++;
                }
                Subcondition(DETAILS);
            }
            if (count[WHEN] > 0) Subcondition(WHEN);
            if (count[ACTOR] + count[ACTION] + count[DETAILS] + count[WHEN] == 0)
                EmitCode.ValTrue(cm);
            while (downs > 0) { EmitCode.Up(cm); downs--; }
        }
        CompileConditions.End(cm);
    }

    private static void CompileClause(CompilerModule cm, ActionPattern ap, int cpmc, ApClause? apoc,
        Kind? kindOfNoun, Kind? kindOfSecond)
    {
        if (PluginCalls.CompilePatternMatchClause(cm, ap, cpmc) != 0) return;
        var KObject = cm.Kinds.KObject;
        var KValue = cm.Kinds.KValue;
        InterName? H(int id) => Hierarchy.Find(cm, id);
        switch (cpmc)
        {
            case ImperativeModule.ActorIsPlayerCpmc:
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActorHl));
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.PlayerHl));
                EmitCode.Up(cm);
                break;
            case ImperativeModule.ActorIsNotPlayerCpmc:
                EmitCode.Inv(cm, Primitives.NeBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActorHl));
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.PlayerHl));
                EmitCode.Up(cm);
                break;
            case ImperativeModule.RequesterExistsCpmc:
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActRequesterHl));
                break;
            case ImperativeModule.RequesterDoesNotExistCpmc:
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActRequesterHl));
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                break;
            case ImperativeModule.ActorMatchesCpmc:
                VariableMatchesSpecification(cm, cm.If.InterActorVar,
                    APClauses.Spec(cm, ap, IFModule.ActorApClause), KObject, 0);
                break;
            case ImperativeModule.ActionMatchesCpmc:
                {
                    var head = ap.ActionList;
                    int C = ActionNameLists.Length(cm, head);
                    if (C > 0)
                    {
                        cm.Foundation.LogIf(IFModule.ActionPatternCompilationDa, "Emitting action name list: $L", head);
                        int neg = ActionNameLists.ItemwiseNegated(cm, head);
                        if (neg != 0) { EmitCode.Inv(cm, Primitives.NotBip); EmitCode.Down(cm); }
                        int N = 0, downs = 0;
                        for (var L = head?.Entries; L is not null; L = L.NextEntry)
                        {
                            N++;
                            if (N < C) { EmitCode.Inv(cm, Primitives.OrBip); EmitCode.Down(cm); downs++; }
                            if (L.Item.NapListed is not null)
                            {
                                EmitCode.Inv(cm, Primitives.Indirect0Bip);
                                EmitCode.Down(cm);
                                EmitCode.ValIname(cm, KValue, RTNamedActionPatterns.TestFnIname(cm, L.Item.NapListed));
                                EmitCode.Up(cm);
                            }
                            else
                            {
                                EmitCode.Inv(cm, Primitives.EqBip);
                                EmitCode.Down(cm);
                                EmitCode.ValIname(cm, KValue, H(KitHierarchy.ActionHl));
                                EmitCode.ValIname(cm, KValue, RTActions.DoubleSharp(cm, L.Item.ActionListed));
                                EmitCode.Up(cm);
                            }
                        }
                        while (downs > 0) { EmitCode.Up(cm); downs--; }
                        if (neg != 0) EmitCode.Up(cm);
                    }
                    else
                    {
                        EmitCode.ValTrue(cm);
                    }
                    break;
                }
            case ImperativeModule.NounExistsCpmc:
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.NounHl));
                break;
            case ImperativeModule.NounIsInp1Cpmc:
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.NounHl));
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.Inp1Hl));
                EmitCode.Up(cm);
                break;
            case ImperativeModule.NounMatchesAsObjectCpmc:
                VariableMatchesSpecification(cm, cm.If.InterNounVar,
                    APClauses.Spec(cm, ap, IFModule.NounApClause), kindOfNoun, 0);
                break;
            case ImperativeModule.NounMatchesAsValueCpmc:
                VariableMatchesSpecification(cm,
                    TemporaryVariables.FromIname(cm, H(KitHierarchy.ParsedNumberHl), kindOfNoun),
                    APClauses.Spec(cm, ap, IFModule.NounApClause), kindOfNoun, 0);
                break;
            case ImperativeModule.SecondExistsCpmc:
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.SecondHl));
                break;
            case ImperativeModule.SecondIsInp2Cpmc:
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.SecondHl));
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.Inp2Hl));
                EmitCode.Up(cm);
                break;
            case ImperativeModule.SecondMatchesAsObjectCpmc:
                VariableMatchesSpecification(cm, cm.If.InterSecondNounVar,
                    APClauses.Spec(cm, ap, IFModule.SecondApClause), kindOfSecond, 0);
                break;
            case ImperativeModule.SecondMatchesAsValueCpmc:
                VariableMatchesSpecification(cm,
                    TemporaryVariables.FromIname(cm, H(KitHierarchy.ParsedNumberHl), kindOfSecond),
                    APClauses.Spec(cm, ap, IFModule.SecondApClause), kindOfSecond, 0);
                break;
            case ImperativeModule.PlayerLocationMatchesCpmc:
                VariableMatchesSpecification(cm, cm.If.RealLocationVar,
                    APClauses.Spec(cm, ap, IFModule.InApClause), KObject, 1);
                break;
            case ImperativeModule.ActorIsSomewhereCpmc:
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefIname(cm, KObject, H(KitHierarchy.ActorLocationHl));
                EmitCode.Call(cm, H(KitHierarchy.LocationofHl));
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActorHl));
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                break;
            case ImperativeModule.ActorLocationMatchesCpmc:
                VariableMatchesSpecification(cm, cm.If.ActorLocationVar,
                    APClauses.Spec(cm, ap, IFModule.InApClause), KObject, 1);
                break;
            case ImperativeModule.ParameterMatchesCpmc:
                {
                    var parVar = NonlocalVariables.ParameterObjectVariable(cm);
                    var savedKind = NonlocalVariables.Kind(cm, parVar);
                    NonlocalVariables.SetKind(cm, parVar, ap.ParameterKind);
                    VariableMatchesSpecification(cm, parVar,
                        APClauses.Spec(cm, ap, IFModule.ParametricApClause), ap.ParameterKind, 0);
                    NonlocalVariables.SetKind(cm, parVar, savedKind);
                    break;
                }
            case ImperativeModule.OptionalClauseCpmc:
                {
                    var K = SharedVariables.GetKind(cm, apoc!.StvToMatch);
                    VariableMatchesSpecification(cm,
                        TemporaryVariables.FromExistingVariable(cm, apoc.StvToMatch!.UnderlyingVar, K),
                        apoc.ClauseSpec, K, APClauses.Opt(cm, apoc, IFModule.AllowRegionAsRoomApcopt));
                    break;
                }
            case ImperativeModule.PresenceOfMatchesCpmc:
                {
                    var whom = APClauses.Spec(cm, ap, IFModule.InThePresenceOfApClause);
                    var toBePresent = Specifications.ObjectExactlyDescribedIfAny(cm, whom);
                    VariableMatchesSpecification(cm,
                        TemporaryVariables.FromIname(cm, RTInstances.ValueIname(cm, toBePresent), KObject),
                        whom, KObject, 0);
                    break;
                }
            case ImperativeModule.PresenceOfInScopeCpmc:
                {
                    var whom = APClauses.Spec(cm, ap, IFModule.InThePresenceOfApClause);
                    var toBePresent = Specifications.ObjectExactlyDescribedIfAny(cm, whom);
                    EmitCode.Call(cm, H(KitHierarchy.TestscopeHl));
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KValue, RTInstances.ValueIname(cm, toBePresent));
                    EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActorHl));
                    EmitCode.Up(cm);
                    break;
                }
            case ImperativeModule.LoopOverScopeCallingCpmc:
                {
                    var whom = APClauses.Spec(cm, ap, IFModule.InThePresenceOfApClause);
                    var los = LoopingOverScope.New(cm, whom);
                    var PC = Descriptions.GetCalling(cm, whom);
                    var lvar = LocalVariables.EnsureCalling(cm, PC, Specifications.ToKind(cm, whom));
                    var lvarS = LocalVariables.Declare(cm, lvar);
                    EmitCode.Inv(cm, Primitives.SequentialBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KValue, H(KitHierarchy.LosRvHl));
                    EmitCode.ValNumber(cm, 0);
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.SequentialBip);
                    EmitCode.Down(cm);
                    EmitCode.Call(cm, H(KitHierarchy.LoopoverscopeHl));
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KValue, los!.LosIname);
                    EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActorHl));
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KValue, lvarS);
                    EmitCode.ValIname(cm, KValue, H(KitHierarchy.LosRvHl));
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    break;
                }
            case ImperativeModule.LoopOverScopeNotCallingCpmc:
                {
                    var whom = APClauses.Spec(cm, ap, IFModule.InThePresenceOfApClause);
                    var los = LoopingOverScope.New(cm, whom);
                    EmitCode.Inv(cm, Primitives.SequentialBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KValue, H(KitHierarchy.LosRvHl));
                    EmitCode.ValNumber(cm, 0);
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.SequentialBip);
                    EmitCode.Down(cm);
                    EmitCode.Call(cm, H(KitHierarchy.LoopoverscopeHl));
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KValue, los!.LosIname);
                    EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActorHl));
                    EmitCode.Up(cm);
                    EmitCode.ValIname(cm, KValue, H(KitHierarchy.LosRvHl));
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    break;
                }
            case ImperativeModule.SetSelfToActorCpmc:
                EmitCode.Inv(cm, Primitives.SequentialBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefIname(cm, KValue, H(RuntimeModule.SelfHl));
                EmitCode.ValIname(cm, KObject, H(KitHierarchy.ActorHl));
                EmitCode.Up(cm);
                EmitCode.ValTrue(cm);
                EmitCode.Up(cm);
                break;
            case ImperativeModule.WhenConditionHoldsCpmc:
                CompileValues.ToCodeVal(cm, APClauses.Spec(cm, ap, IFModule.WhenApClause));
                break;
        }
    }

    public static void VariableMatchesSpecification(CompilerModule cm, NonlocalVariable? i6GlobalVariable, ParseNode? spec, Kind? verifyAsKind, int adaptRegion)
    {
        if (i6GlobalVariable is null) InternalErrorException.Raise("no variable", "inform7/imperative-module/Chapter 2/Matching Action Patterns.w", 818);
        if (spec is null) InternalErrorException.Raise("no specification", "inform7/imperative-module/Chapter 2/Matching Action Patterns.w", 819);
        var val = Lvalues.NewActualNONLOCALVARIABLE(cm, i6GlobalVariable);
        int isParameter = 0;
        if (i6GlobalVariable == NonlocalVariables.ParameterObjectVariable(cm))
            isParameter = 1;
        ValueMatchesSpecification(cm, val, isParameter, spec, verifyAsKind, adaptRegion);
    }

    public static void ValueMatchesSpecification(CompilerModule cm, ParseNode? val, int isParameter, ParseNode? spec, Kind? verifyAsKind, int adaptRegion)
    {
        if (val is null) InternalErrorException.Raise("no variable", "inform7/imperative-module/Chapter 2/Matching Action Patterns.w", 846);
        cm.Foundation.LogIf(IFModule.ActionPatternCompilationDa, "[Value $P matches $P]\n", val, spec);

        // Make sure the specification is known and definite
        if (spec is null) InternalErrorException.Raise("no specification", "inform7/imperative-module/Chapter 2/Matching Action Patterns.w", 872);
        if (Node.Is(spec, NodeType.UnknownNt))
        {
            if (cm.Foundation.Errors.ProblemCount == 0) InternalErrorException.Raise("AP clause specification unknown", "inform7/imperative-module/Chapter 2/Matching Action Patterns.w", 874);
            return;
        }
        if (!KindsBehaviour.Definite(cm.Kinds, Specifications.ToKind(cm, spec)))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_APClauseIndefinite", SourceFile, 878),
                "that action seems to involve a value which is unclear about its kind",
                "and that's not allowed. For example, you're not allowed to just say 'Instead " +
                "of taking a value: ...' because the taking action applies to objects; the " +
                "vaguest you're allowed to be is 'Instead of taking an object: ...'.");
            return;
        }

        var C = Descriptions.GetCalling(cm, spec);
        var KValue = cm.Kinds.KValue;
        if (Wordings.Nonempty(C))
        {
            var lvar = LocalVariables.EnsureCalling(cm, C, Specifications.ToKind(cm, spec));
            CompileConditions.AddCalling(cm, lvar);
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            var lvarS = LocalVariables.Declare(cm, lvar);
            EmitCode.RefSymbol(cm, KValue, lvarS);
            CompileValues.ToCodeVal(cm, val);
            EmitCode.Up(cm);
        }

        // Match the value
        bool compiledAdHoc = false;
        var KRegion = cm.If.KRegion;
        if (Lvalues.IsLvalue(cm, spec) != 0)
        {
            if (Node.Is(spec, (uint)CoreModule.TableEntryNt))
            {
                if (Node.NoChildren(spec) != 2) InternalErrorException.Raise("MPE with bad no of args", "inform7/imperative-module/Chapter 2/Matching Action Patterns.w", 928);
                LocalVariables.AddTableLookup(cm);
                var ct0Lv = LocalVariables.FindInternal(cm, Str.Literal("ct_0"));
                var ct0S = LocalVariables.Declare(cm, ct0Lv);
                var ct1Lv = LocalVariables.FindInternal(cm, Str.Literal("ct_1"));
                var ct1S = LocalVariables.Declare(cm, ct1Lv);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, ct1S);
                EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ExiststablerowcorrHl));
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, ct0S);
                CompileValues.ToCodeVal(cm, spec!.Down!.Next);
                EmitCode.Up(cm);
                CompileValues.ToCodeVal(cm, spec.Down);
                CompileValues.ToCodeVal(cm, val);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                compiledAdHoc = true;
            }
        }
        else if (Rvalues.IsRvalue(cm, spec) != 0)
        {
            if (cm.Kinds.KUnderstanding is not null && Rvalues.IsCONSTANTOfKind(cm, spec, cm.Kinds.KUnderstanding) != 0)
            {
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.UnderstandingActionIrregularOperand,
                    Node.GetText(spec)) != 0)
                {
                    int r = cm.Words.Nonterminals.MostRecentResult;
                    if (r == 1) EmitCode.ValTrue(cm);
                    if (r == 0) EmitCode.ValFalse(cm);
                }
                else
                {
                    EmitCode.Inv(cm, Primitives.NeBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.Indirect2Bip);
                    EmitCode.Down(cm);
                    CompileValues.ToCodeVal(cm, spec);
                    EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KitHierarchy.ConsultFromHl));
                    EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KitHierarchy.ConsultWordsHl));
                    EmitCode.Up(cm);
                    EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KitHierarchy.GprFailHl));
                    EmitCode.Up(cm);
                }
                compiledAdHoc = true;
            }
            if (isParameter == 0 && Rvalues.IsObject(cm, spec) != 0)
            {
                var I = Specifications.ObjectExactlyDescribedIfAny(cm, spec);
                if (I is not null && Instances.OfKind(cm, I, KRegion) != 0)
                {
                    if (adaptRegion != 0)
                    {
                        RegionalContainmentTest(cm, val, spec);
                        compiledAdHoc = true;
                    }
                }
            }
        }
        else if (Specifications.IsDescription(cm, spec) != 0)
        {
            if (isParameter == 0 &&
                Descriptions.ToInstance(cm, spec) is not null &&
                adaptRegion != 0 &&
                Instances.OfKind(cm, Descriptions.ToInstance(cm, spec), KRegion) != 0)
            {
                RegionalContainmentTest(cm, val, spec);
                compiledAdHoc = true;
            }
        }
        if (compiledAdHoc)
        {
            cm.Foundation.LogIf(IFModule.ActionPatternCompilationDa, "[Value-matcher compiles ad-hoc code]\n");
        }
        else
        {
            var calc = cm.Calculus;
            PcalcProp? prop = null;
            if (Specifications.IsDescription(cm, spec) != 0) prop = Descriptions.ToProposition(cm, spec);
            if (prop is null) prop = SentencePropositions.FromSpec(calc, spec);
            if (prop is null) InternalErrorException.Raise("unable to force proposition", "inform7/imperative-module/Chapter 2/Matching Action Patterns.w", 984);
            if (verifyAsKind is not null)
            {
                prop = Propositions.Concatenate(calc, prop,
                    KindPredicates.NewAtom(calc, verifyAsKind, Terms.NewVariable(calc, 0)));
                CompilePropositions.VerifyDescriptive(cm, prop,
                    "an action or activity to apply to things matching a given description", spec);
            }
            cm.Foundation.LogIf(IFModule.ActionPatternCompilationDa, "[Value-matcher faces proposition: $D]\n", prop);
            TypecheckPropositions.TypeCheck(calc, prop, TypecheckPropositions.TcNoProblemReporting());
            CompilePropositions.ToTestAsCondition(cm, val, prop);
        }

        if (Wordings.Nonempty(C)) EmitCode.Up(cm);
    }

    private static void RegionalContainmentTest(CompilerModule cm, ParseNode? val, ParseNode? spec)
    {
        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.TestregionalcontainmentHl));
        EmitCode.Down(cm);
        CompileValues.ToCodeVal(cm, val);
        CompileValues.ToCodeVal(cm, spec);
        EmitCode.Up(cm);
    }
}
