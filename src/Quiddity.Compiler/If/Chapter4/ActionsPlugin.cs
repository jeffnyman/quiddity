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
    private int WaitingActionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NewActionSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewActionSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = null; break;
            case 1: x = 1; xp = rp[1]; break;
            case 2:
                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                    ActionsSigils.P("PM_BadActionDeclaration", "Actions Plugin.w", 203),
                    "it is not sufficient to say that something is an 'action'",
                    "without giving the necessary details: for example, 'Unclamping " +
                    "is an action applying to one thing.'");
                x = 0; xp = null;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NounphraseActionableC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewUnparsedNoun(Module!.Linguistics, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int VariableCreationTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ActionSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    ActionsSigils.P("PM_ActionAlreadyExists", "Actions Plugin.w", 232),
                    "that seems to be an action already existing",
                    "so it cannot be redefined now. If you would like to reconfigure " +
                    "an action in the standard set - for instance if you prefer " +
                    "'unlocking' to apply to only one thing, not two - create a new " +
                    "action for what you need ('keyless unlocking', perhaps) and then " +
                    "change the grammar to use the new action rather than the old " +
                    "('Understand \"unlock [something]\" as keyless unlocking.').");
                return 0;
            case 1: x = 0; xp = Actions.ActNew(cm, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; break;
            case 1: x = 0; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    ActionsSigils.P("PM_ActionClauseUnknown", "Actions Plugin.w", 353),
                    "the action definition contained text I couldn't follow",
                    "and may be too complicated.");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionClausesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = null; return cm.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1: x = r[2]; ActionsPlugin.Clause(cm, r[2]); break;
            case 2: x = r[1]; ActionsPlugin.Clause(cm, r[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionClauseTerminatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // Shared by <action-clause> and <action-clause-diagnosing>: both read the irregular
    // past participle from <action-clause>'s range, as upstream does.
    private int ActionClauseOutcome(ref int x, int[] r)
    {
        var cm = Module!;
        var an = cm.If.AnBeingParsed;
        switch (r[0])
        {
            case 0: x = IFModule.OowActClause; IfActionSemantics.MakeActionOutOfWorld(cm, an); break;
            case 1: x = IFModule.AbbrevActClause; ActionNameNames.MakeAbbreviable(cm, an); break;
            case 2: x = IFModule.PpActClause; ActionNameNames.SetIrregularPast(cm, an, ActionClause.GetRW(1)); break;
            case 3: x = IFModule.ApplyingActClause; break;
            case 4: x = IFModule.LightActClause; IfActionSemantics.MakeActionRequireLight(cm, an); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        ActionClauseOutcome(ref x, r);

    // Shared by <action-applications> and <action-applications-diagnosing>.
    private int ActionApplicationsOutcome(ref int x, ref object? xp, int[] r, object?[] rp, bool diagnosing)
    {
        var cm = Module!;
        var an = cm.If.AnBeingParsed;
        switch (r[0])
        {
            case 1:
            case 2:
            case 3:
            case 4:
                IfActionSemantics.GiveActionTwoNouns(cm, an, r[1], (Kind?)rp[1], r[2], (Kind?)rp[2]);
                break;
            case 5: IfActionSemantics.GiveActionAnOptionalNoun(cm, an, r[1], (Kind?)rp[1]); break;
            case 6: IfActionSemantics.GiveActionOneNoun(cm, an, r[1], (Kind?)rp[1]); break;
            case 7: IfActionSemantics.GiveActionTwoNouns(cm, an, r[1], (Kind?)rp[1], r[1], (Kind?)rp[1]); break;
            case 8: IfActionSemantics.GiveActionOneNoun(cm, an, r[1], (Kind?)rp[1]); break;
            case 9 when diagnosing:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    ActionsSigils.P("PM_ActionMisapplied", "Actions Plugin.w", 359),
                    "an action cannot apply to that",
                    "and should apply instead to a kind such as 'thing' or 'number'.");
                x = IfActionSemantics.RequiresAccess; xp = cm.If.KThing;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionApplicationsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        ActionApplicationsOutcome(ref x, ref xp, r, rp, false);

    private int ActReqC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var A = r[1];
                    var K = (Kind?)rp[1];
                    if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KThing))
                    {
                        if (A == IfActionSemantics.UnrestrictedAccess) A = IfActionSemantics.RequiresAccess;
                        x = A; xp = cm.Kinds.KObject;
                    }
                    else if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K) &&
                        Latticework.Super(cm.Kinds, K) != cm.Kinds.KObject)
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            ActionsSigils.P("PM_ActionAppliedToSubkind", "Actions Plugin.w", 380),
                            "an action cannot apply to specific kinds of 'thing' such as 'person' or 'vehicle'",
                            "and if it is going to apply to objects at all then it should talk about them " +
                            "as 'things'. For example, 'Driving is an action applying to one touchable thing' " +
                            "might be the way to set up an action for driving, even if it makes sense only " +
                            "for a 'vehicle'. A rule like 'Check driving: if the noun is not a vehicle, ...' " +
                            "would then be a good idea.");
                        x = IfActionSemantics.RequiresAccess; xp = cm.If.KThing;
                    }
                    else if (A != IfActionSemantics.UnrestrictedAccess)
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            ActionsSigils.P("PM_ActionAppliedAccessToNonThing", "Actions Plugin.w", 391),
                            "an action cannot apply to objects which are 'visible', 'touchable' or 'carried' " +
                            "unless they are 'things'",
                            "so for example, 'Exploring is an action applying to one touchable room' " +
                            "is not allowed because rooms are not things.");
                        x = IfActionSemantics.RequiresAccess; xp = cm.If.KThing;
                    }
                    else
                    {
                        x = A; xp = K;
                    }
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActReqInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[2]; break;
            case 1: x = IfActionSemantics.UnrestrictedAccess; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionAccessC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = IfActionSemantics.DoesntRequireAccess; break;
            case 1: x = IfActionSemantics.RequiresAccess; break;
            case 2: x = IfActionSemantics.RequiresPossession; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionClausesDiagnosingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return Module!.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; break;
            case 2: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionClauseDiagnosingTerminatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionClauseDiagnosingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        ActionClauseOutcome(ref x, r);

    private int ActionApplicationsDiagnosingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        ActionApplicationsOutcome(ref x, ref xp, r, rp, true);
}

/// <summary>
/// The delegate types for the plugin functions of the actions features which take
/// arguments by reference, as <see cref="PluginCalls"/> calls them (with the compilation
/// first). Plugin functions without such arguments are plugged as <c>Func</c>s.
/// </summary>
public static class ActionPlugs
{
    public delegate int CompareConstant(CompilerModule cm, ParseNode? c1, ParseNode? c2, ref int rv);

    public delegate int PlaceRule(CompilerModule cm, Rule? R, Rulebook? originalOwner, ref Rulebook? newOwner);

    public delegate int CompileTestHead(CompilerModule cm, IdBody? idb, Rule? R, ref int tests);

    public delegate int DivertAPClauseID(CompilerModule cm, SharedVariable? stv, ref int id);

    public delegate int AspectOfAPClauseID(CompilerModule cm, int C, ref int A);

    public delegate int CompareAPSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2, ref int rv, ref int ignoreIn);

    /// <summary>For both <c>PARSE_AP_CLAUSE_PLUG</c> and <c>VALIDATE_AP_CLAUSE_PLUG</c>.</summary>
    public delegate int APClauseOutcome(CompilerModule cm, ActionName? an, AnlClause? c, ref int outcome);

    public delegate int ActOnANLEntryOptions(CompilerModule cm, AnlEntry? entry, int entryOptions, ref int fail);

    public delegate int SetPatternMatchRequirements(CompilerModule cm, ActionPattern? ap, ref int cpm, int[] needed, ApClause?[] neededApoc);
}

public static partial class ActionsPlugin
{
    public static void Start(CompilerModule cm)
    {
        ActionsNodes.NodesAndAnnotations(cm);
        PluginCalls.Plug(cm, CoreModule.MakeSpecialMeaningsPlug, (Func<CompilerModule, int>)MakeSpecialMeanings);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)ARvalues.NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.CompareConstantPlug, (ActionPlugs.CompareConstant)ARvalues.CompareCONSTANT);
        PluginCalls.Plug(cm, CoreModule.CompileConstantPlug,
            (Func<CompilerModule, ValueHolster?, Kind?, ParseNode?, int>)CompileRvalues.ActionKinds);
        PluginCalls.Plug(cm, CoreModule.CompileConditionPlug,
            (Func<CompilerModule, ValueHolster?, ParseNode?, int>)AConditions.CompileCondition);
        PluginCalls.Plug(cm, CoreModule.CreationPlug, (Func<CompilerModule, ParseNode?, ParseNode?, int>)ActionsNodes.Creation);
        PluginCalls.Plug(cm, CoreModule.UnusualPropertyValuePlug,
            (Func<CompilerModule, ParseNode?, int>)ActionsNodes.UnusualPropertyValueNode);
        PluginCalls.Plug(cm, CoreModule.OfferedPropertyPlug,
            (Func<CompilerModule, Kind?, ParseNode?, ParseNode?, int>)ActionVariables.ActionsOfferedProperty);
        PluginCalls.Plug(cm, CoreModule.OfferedSpecificationPlug,
            (Func<CompilerModule, ParseNode?, Wording, int>)ActionsOfferedSpecification);
        PluginCalls.Plug(cm, CoreModule.TypecheckEqualityPlug,
            (Func<CompilerModule, Kind?, Kind?, int>)ARvalues.ActionsTypecheckEquality);
        PluginCalls.Plug(cm, CoreModule.PlaceRulePlug, (ActionPlugs.PlaceRule)Actions.PlaceRule);
        PluginCalls.Plug(cm, CoreModule.RulePlacementNotifyPlug,
            (Func<CompilerModule, Rule?, Rulebook?, int, Rule?, int>)Actions.RulePlacementNotify);
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)CompleteModel);
        PluginCalls.Plug(cm, CoreModule.CompileTestHeadPlug, (ActionPlugs.CompileTestHead)RTRules.ActionsCompileTestHead);
        PluginCalls.Plug(cm, CoreModule.CompileTestTailPlug,
            (Func<CompilerModule, IdBody?, Rule?, int>)RTRules.ActionsCompileTestTail);
        PluginCalls.Plug(cm, CoreModule.NewRcdNotifyPlug,
            (Func<CompilerModule, IdRuntimeContextData?, int>)ActionRules.NewRcd);
        var voc = cm.Words.Vocabulary;
        Vocabulary.SetFlags(voc.EntryForText("doing"), (uint)ValuesModule.ActionParticipleMc);
        Vocabulary.SetFlags(voc.EntryForText("asking"), (uint)ValuesModule.ActionParticipleMc);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter1Cseq)
        {
            Sequence.Bench(cm, sequenceTimer, "RTActions__compile", RTActions.Compile);
            Sequence.Bench(cm, sequenceTimer, "RTNamedActionPatterns__compile", RTNamedActionPatterns.Compile);
        }
        return 0;
    }

    public static void NoticeNewActionName(CompilerModule cm, ActionName? an)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.WaitingAction, ActionNameNames.Tensed(cm, an, Lcon.IsTense)) != 0)
        {
            cm.If.WaitingAction ??= an;
        }
        PluginCalls.NewActionNotify(cm, an);
    }

    public static ActionName? DefaultActionName(CompilerModule cm)
    {
        if (cm.If.WaitingAction is null) InternalErrorException.Raise("wait action not ready", "inform7/if-module/Chapter 4/Actions Plugin.w", 98);
        return cm.If.WaitingAction;
    }

    public static int ActionsOfferedSpecification(CompilerModule cm, ParseNode? owner, Wording W)
    {
        if (Rvalues.IsCONSTANTOfKind(cm, owner, cm.If.KActionName) != 0)
        {
            RTActions.ActionsSetSpecificationText(cm, ARvalues.ToActionName(cm, owner), Wordings.FirstWn(W));
            return 1;
        }
        return 0;
    }

    public static int CompleteModel(CompilerModule cm, int stage)
    {
        if (stage == KnowledgeModule.WorldStageV)
        {
            cm.If.PActionBitmap = ValueProperties.NewNameless(cm, Str.Literal("action_bitmap"), cm.Kinds.KValue);
            Hierarchy.MakeAvailable(cm, RTProperties.Iname(cm, cm.If.PActionBitmap));
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
            {
                var subj = Instances.AsSubject(cm, I);
                AssertActionBitmap(cm, subj);
            }
            AssertActionBitmap(cm, KindSubjects.FromKind(cm, cm.If.KThing));
        }
        return 0;
    }

    // Upstream's "Assert the action bitmap property".
    private static void AssertActionBitmap(CompilerModule cm, InferenceSubject? subj)
    {
        if (cm.If.KRoom is null ||
            InferenceSubjects.IsWithin(cm, subj, KindSubjects.FromKind(cm, cm.If.KRoom)) == 0)
        {
            var S = RTActionBitmaps.CompileActionBitmapProperty(cm, subj);
            ValueProperties.Assert(cm, cm.If.PActionBitmap, subj, S, Certainty.CertainCe);
        }
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        BootVerbs.Declare(cm, NewActionSMF, "new-action", 2);
        return 0;
    }

    public static int NewActionSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var nts = cm.If.Nonterminals;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.NewActionSentenceObject, OW) != 0)
                {
                    if (cm.Words.Nonterminals.MostRecentResult == 0) return 0;
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                if (V!.Next is not null && V.Next.Next is not null)
                    if (cm.Words.Preform.ParseNtAgainstWordRange(nts.ActionSentenceSubject, Node.GetText(V.Next)) != 0)
                    {
                        cm.If.AnBeingParsed = (ActionName?)cm.Words.Nonterminals.MostRecentResultP;
                        cm.If.AnBeingParsed!.CompilationData.DesignersSpecification = V.Next.Next;
                        ClearClauses(cm);
                        cm.Words.Preform.ParseNtAgainstWordRange(nts.ActionSentenceObject, Node.GetText(V.Next.Next));
                    }
                break;
        }
        return 0;
    }

    public static void ClearClauses(CompilerModule cm)
    {
        for (var i = 1; i <= 5; i++) cm.If.AnClausesFilled[i] = 0;
    }

    public static void Clause(CompilerModule cm, int N)
    {
        if (cm.If.AnClausesFilled[N] != 0)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                ActionsSigils.P("PM_ActionClauseRepeated", "Actions Plugin.w", 416),
                "that seems to repeat a clause",
                "or to specify something twice over.");
        cm.If.AnClausesFilled[N] = 1;
    }
}
