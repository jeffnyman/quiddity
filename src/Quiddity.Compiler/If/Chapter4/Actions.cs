// Ported from Inform 7, if module: Chapter 4/Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_name</c>.</summary>
public sealed class ActionName : Allocated
{
    public ActionNamingData NamingData = new();
    public ActionSemantics Semantics = new();
    public Rulebook? CheckRules;
    public Rulebook? CarryOutRules;
    public Rulebook? ReportRules;
    public SharedVariableSet? ActionVariables;
    public CgLine? CommandParserGrammarProducingThis;
    public ActionCompilationData CompilationData = new();
}

public static partial class Actions
{
    public static ActionName? ActNew(CompilerModule cm, Wording W)
    {
        var an = cm.Foundation.Memory.Create<ActionName>();
        KindsBehaviour.NewEnumeratedValue(cm.Kinds, cm.If.KActionName);
        ActionNameNames.Baptise(cm, an, W);
        an.Semantics = IfActionSemantics.Default(cm)!;
        an.CommandParserGrammarProducingThis = null;
        an.CompilationData = RTActions.NewData(cm, W)!;
        an.CheckRules = NewRulebook(cm, an, RuntimeModule.CheckRbHl);
        an.CarryOutRules = NewRulebook(cm, an, RuntimeModule.CarryOutRbHl);
        an.ReportRules = NewRulebook(cm, an, RuntimeModule.ReportRbHl);
        an.ActionVariables = SharedVariables.NewSet(cm, RTActions.VariablesId(cm, an));
        cm.Foundation.LogIf(IFModule.ActionCreationsDa, "Created action: %W\n", W);
        return an;
    }

    public static Rulebook? NewRulebook(CompilerModule cm, ActionName? an, int RB)
    {
        var W = ActionNameNames.RulebookName(cm, an, RB);
        var prefixLength = Wordings.Length(W) -
            Wordings.Length(ActionNameNames.Tensed(cm, an, Lcon.IsTense));
        var R = Rulebooks.NewAutomatic(cm, W, cm.If.KActionName, AssertionsModule.NoOutcome,
            1, 0, prefixLength,
            Hierarchy.MakePackageIn(cm, RB, RTActions.Package(cm, an)));
        return R;
    }

    public static Rulebook? FragmentRulebook(CompilerModule cm, ActionName? an, Rulebook? rb)
    {
        var a = cm.Assertions;
        if (rb == a.RbCheck) return an!.CheckRules;
        if (rb == a.RbCarryOut) return an!.CarryOutRules;
        if (rb == a.RbReport) return an!.ReportRules;
        InternalErrorException.Raise("asked for peculiar fragmented rulebook", "inform7/if-module/Chapter 4/Actions.w", 83);
        return null;
    }

    public static Rulebook? DivertToAnotherActionsRulebook(CompilerModule cm, ActionName? newAn, Rulebook? oldRulebook)
    {
        if (newAn is not null)
        {
            foreach (var oldAn in cm.Foundation.Memory.LoopOver<ActionName>())
            {
                if (oldRulebook == oldAn.CheckRules) return newAn.CheckRules;
                if (oldRulebook == oldAn.CarryOutRules) return newAn.CarryOutRules;
                if (oldRulebook == oldAn.ReportRules) return newAn.ReportRules;
            }
        }
        return oldRulebook;
    }

    public static int PlaceRule(CompilerModule cm, Rule? R, Rulebook? originalOwner, ref Rulebook? newOwner)
    {
        var a = cm.Assertions;
        var id = Rules.GetImperativeDefinition(cm, R);
        if (id is null) return 0;
        var idb = id.BodyOfDefn!;
        if (Rulebooks.RequiresSpecificAction(cm, originalOwner) != 0)
        {
            var waiver = false;
            ActionName? an = null;
            var PW = RuleFamily.GetPrewhileText(cm, idb.HeadOfDefn);
            if (Wordings.Nonempty(PW))
            {
                for (var i = Wordings.FirstWn(PW); i <= Wordings.LastWn(PW); i++)
                    if (NamedActionPatterns.ByName(cm, Wordings.From(PW, i)) is not null)
                    {
                        MultipleCCRProblem(cm, PW);
                        return 0;
                    }
                var anyone = 0;
                var list = ParseActionPatterns.ListOfActionsOnly(cm, PW, ref anyone);
                cm.Foundation.LogIf(KnowledgeModule.RuleAttachmentsDa, "Looking at '%W' (anyone flag %d):\n$L\n",
                    PW, anyone, list);
                an = ActionNameLists.GetBestAction(cm, list);
                cm.Foundation.LogIf(KnowledgeModule.RuleAttachmentsDa, "Best action is $l\n", an);
                Rules.SetMarkedForAnyone(cm, R, anyone);
            }
            else
            {
                waiver = true;
                if (originalOwner == a.RbCheck) waiver = false;
                if (originalOwner == a.RbCarryOut) waiver = false;
                if (originalOwner == a.RbReport) waiver = false;
            }
            if (an is null && !waiver)
            {
                var unused = 0;
                an = ActionNameNames.LongestNounless(cm, PW, Lcon.IsTense, ref unused);
            }
            if (an is null && !waiver)
            {
                MultipleCCRProblem(cm, PW);
                return 0;
            }
            if (originalOwner == a.RbCheck)
            {
                newOwner = FragmentRulebook(cm, an, a.RbCheck);
                return 1;
            }
            else if (originalOwner == a.RbCarryOut)
            {
                newOwner = FragmentRulebook(cm, an, a.RbCarryOut);
                return 1;
            }
            else if (originalOwner == a.RbReport)
            {
                newOwner = FragmentRulebook(cm, an, a.RbReport);
                return 1;
            }
            else
            {
                newOwner = DivertToAnotherActionsRulebook(cm, an, originalOwner);
                return 1;
            }
        }
        return 0;
    }

    // Upstream's "Issue PM_MultipleCCR problem".
    private static void MultipleCCRProblem(CompilerModule cm, Wording PW)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, PW);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), ActionsSigils.P("PM_MultipleCCR", "Actions.w", 150));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "You wrote %1, but the situation this refers to ('%2') is not a single " +
            "action. Rules in the form of 'check', 'carry out' and 'report' are " +
            "tied to specific actions, and must give a single explicit action name - " +
            "even if they then go on to very complicated conditions about any nouns " +
            "also involved. So 'Check taking something: ...' is fine, but not 'Check " +
            "taking or dropping something: ...' or 'Check doing something: ...' - " +
            "the former names two actions, the latter none.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    public static int RulePlacementNotify(CompilerModule cm, Rule? R, Rulebook? B, int side, Rule? refRule)
    {
        var a = cm.Assertions;
        if (B == a.RbBefore || B == a.RbAfter || B == a.RbInstead)
        {
            var id = Rules.GetImperativeDefinition(cm, R);
            if (id is not null)
            {
                var idb = id.BodyOfDefn!;
                var an = ActionRules.RequiredAction(cm, idb.RuntimeContextData);
                if (an is not null && IfActionSemantics.IsOutOfWorld(cm, an) != 0)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        ActionsSigils.P("PM_OOWinIWRulebook", "Actions.w", 175),
                        "this rulebook has no effect on actions which happen out of world",
                        "so I'm not going to let you file this rule in it. ('Check', " +
                        "'Carry out' and 'Report' work fine for out of world actions: " +
                        "but 'Before', 'Instead' and 'After' have no effect on them.)");
            }
        }
        if (B == a.RbSettingActionVariables)
        {
            Rules.SetNeverTestActor(cm, R);
        }
        else
        {
            Rulebooks.ModifyRuleToSuitFocus(cm, B, R);
        }
        if (side == AssertionsModule.InsteadSide)
        {
            cm.Foundation.LogIf(KnowledgeModule.RuleAttachmentsDa, "Copying actor test flags from rule being replaced\n");
            Rules.CopyActorTestFlags(cm, R, refRule);
            if (Rulebooks.ActionFocus(cm, B) != 0)
                Rules.PutActionVariablesInScope(cm, refRule);
        }
        if (Rulebooks.ActionFocus(cm, B) != 0)
            Rules.PutActionVariablesInScope(cm, R);
        if (B!.ActionStemLength > 0)
            Rules.SuppressActionTesting(cm, R);
        return 0;
    }

    public static void AddGl(CompilerModule cm, ActionName? an, CgLine? cgl)
    {
        if (an!.CommandParserGrammarProducingThis is null)
            an.CommandParserGrammarProducingThis = cgl;
        else
            RTCommandGrammarLines.ListWithActionAdd(cm, an.CommandParserGrammarProducingThis, cgl);
    }

    public static void RemoveAllCommandGrammar(CompilerModule cm, ActionName? an)
    {
        an!.CommandParserGrammarProducingThis = null;
        foreach (var cg in cm.Foundation.Memory.LoopOver<CommandGrammar>()) CommandGrammars.RemoveAction(cm, cg, an);
    }

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionName, W) != 0)
        {
            RTActions.Translate(cm, (ActionName?)cm.Words.Nonterminals.MostRecentResultP, Node.GetText(p));
        }
        else
        {
            cm.Foundation.Log("Tried action name %W\n", W);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                ActionsSigils.P("PM_TranslatesNonAction", "Actions.w", 229),
                "this does not appear to be the name of an action",
                "so cannot be translated into I6 at all.");
        }
    }
}
