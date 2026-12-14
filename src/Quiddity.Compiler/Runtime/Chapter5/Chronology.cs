// Ported from Inform 7, runtime module: Chapter 5/Chronology.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>past_tense_condition_record</c>.</summary>
public sealed class PastTenseConditionRecord : Allocated
{
    public ParseNode? Condition;
    public ActionPattern? ApToTest;
    public ParseNode? WherePtcTested;
    public PackageRequest? PtcPackage;
    public InterName? PtcIname;
}

/// <summary>Upstream's <c>action_history_condition_record</c>.</summary>
public sealed class ActionHistoryConditionRecord : Allocated
{
    public ActionPattern HistoricAction = new();
    public ParseNode? WhereAhcrTested;
    public PackageRequest? AhcrPackage;
    public InterName? AhcrIname;
}

public sealed partial class RuntimeModule
{
    public int PmPastTableEntriesOnceOnly = 1; // PM_PastTableEntries_once_only
    public int PmPastTableLookupOnceOnly = 1; // PM_PastTableLookup_once_only
}

/// <summary>Compiling conditions about the past (upstream's <c>Chronology::</c>).</summary>
public static partial class Chronology
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Chronology.w";

    public static void StartFeature(CompilerModule cm)
    {
    }

    public static void CompilePastTenseCondition(CompilerModule cm, ParseNode? tenseIndicator)
    {
        var duration = AssertionsNodeAnnotations.ConditionTense.Get(tenseIndicator);
        var gu = AssertionsNodeAnnotations.TenseMarker.Get(tenseIndicator);
        var tense = gu is not null ? Lcon.GetTense(Stock.FirstFormInUsage(gu)) : Lcon.IsTense;
        var cond = tenseIndicator!.Down;

        ActionPattern? ap = null;
        if (tense != Lcon.IsTense && AConditions.IsActionTESTVALUE(cm, cond) != 0)
        {
            ap = AConditions.PatternFromActionTESTVALUE(cm, cond);
            if (duration is not null && Occurrence.Units(duration) == Occurrence.TimesUnit &&
                Occurrence.Length(duration) >= 2)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_NoMoreRonNewcombMoment", SectionFile, 80),
                    "a condition like 'we have X', where X is an action, has either happened for " +
                    "one spell or never happened at all",
                    "so it can't make sense to ask if it has happened two or more times. For " +
                    "instance, at the start of play 'we have jumped' is false, but once the " +
                    "player types JUMP, 'we have jumped' will then be true for the rest of time. " +
                    "'We have jumped for the second time' doesn't mean the jumping happened " +
                    "twice, it means the having-jumped has happened twice, which is impossible.");
                return;
            }
            if (duration is null ||
                (Occurrence.Length(duration) == -1 && Occurrence.Until(duration) == -1))
            {
                CompileActionBitmapTest(cm, ap);
                return;
            }
            tense = Lcon.IsTense;
        }

        int turnsFlag = 0, perfectFlag = tense / 2 % 2, pastFlag = tense % 2;
        if (Occurrence.Units(duration) == Occurrence.TurnsUnit) turnsFlag = 1;
        var op = Occurrence.Operator(duration);
        if (op == Occurrence.NoRepm)
        {
            if (pastFlag == 0 && perfectFlag == 0) op = Occurrence.EqRepm;
            else op = Occurrence.GeRepm;
        }

        var ptc = cm.Foundation.Memory.Create<PastTenseConditionRecord>();
        ptc.WherePtcTested = cm.Syntax.CurrentSentence;
        if (ap is not null)
        {
            ptc.Condition = null;
            ptc.ApToTest = ap;
        }
        else
        {
            ptc.Condition = cond;
            ptc.ApToTest = null;
        }
        ptc.PtcPackage = Hierarchy.LocalPackage(cm, PastTenseCondsHap);
        ptc.PtcIname = null;
        var idIname = Hierarchy.MakeInameIn(cm, PtcIdHl, ptc.PtcPackage);
        Emit.NumericConstant(cm, idIname, 0);
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "past tense condition %d", ptc.AllocationId);
        Sequence.Queue(cm, PtcAgent, ptc, desc);

        var outputWanted = 1 + turnsFlag;
        if (duration is not null)
        {
            EmitComparisonOperator(cm, op);
            EmitCode.Down(cm);
        }
        EmitCode.Call(cm, Hierarchy.Find(cm, SynopticHierarchy.TestsinglepaststateHl));
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, (uint)pastFlag);
        EmitCode.ValIname(cm, cm.Kinds.KValue, idIname);
        EmitCode.ValNumber(cm, 0);
        EmitCode.ValNumber(cm, (uint)(outputWanted + 4 * perfectFlag));
        EmitCode.Up(cm);
        if (duration is not null)
        {
            EmitCode.ValNumber(cm, (uint)Occurrence.Length(duration));
            EmitCode.Up(cm);
        }
    }

    public static void PtcAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var ptc = (PastTenseConditionRecord)t!.Data!;
        cm.Syntax.CurrentSentence = ptc.WherePtcTested;
        ptc.PtcIname = Hierarchy.MakeInameIn(cm, PtcFnHl, ptc.PtcPackage);
        var save = ImperativeFunctions.Begin(cm, ptc.PtcIname);
        Frames.DeterminesThePast(cm);
        if (ptc.Condition is not null)
        {
            var cond = ptc.Condition;
            cm.Foundation.LogIf(cm.Linguistics.TimePeriodsDA, "Number %d: proposition $D\n",
                ptc.AllocationId, Specifications.ToProposition(cm, cond));
            if (CreationPredicates.ContainsCallings(cm, Specifications.ToProposition(cm, cond)) != 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PastCallings", SectionFile, 169),
                    "it's not safe to use '(called ...)' in a way referring to past history",
                    "because this would make a temporary value to hold the quantity in question, " +
                    "but at a different time from when it would be needed.");
            }
            else
            {
                EmitCode.Inv(cm, ReturnBip);
                EmitCode.Down(cm);
                CompileValues.ToCodeVal(cm, cond);
                EmitCode.Up(cm);
            }
        }
        else
        {
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            CompileActionBitmapTest(cm, ptc.ApToTest);
            EmitCode.Up(cm);
        }
        if (LocalVariables.AreWeUsingTableLookup(cm) != 0 && cm.Runtime.PmPastTableEntriesOnceOnly != 0)
        {
            cm.Runtime.PmPastTableEntriesOnceOnly = 0;
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PastTableEntries", SectionFile, 151),
                "it's not safe to look up table entries in a way referring to past history",
                "because it leads to dangerous ambiguities. For instance, does 'taking an item " +
                "listed in the Table of Treasure for the first time' mean that this is the " +
                "first time taking any of the things in the table, or only the first time " +
                "this one? And so on.");
        }
        ImperativeFunctions.End(cm, save);
        var mdIname = Hierarchy.MakeInameIn(cm, PtcValueMdHl, ptc.PtcPackage);
        Emit.InameConstant(cm, mdIname, cm.Kinds.KValue, ptc.PtcIname);
    }

    public static void CompileActionBitmapTest(CompilerModule cm, ActionPattern? ap)
    {
        var badForm = false;
        EmitCode.Call(cm, Hierarchy.Find(cm, TestactionbitmapHl));
        EmitCode.Down(cm);
        if (APClauses.Spec(cm, ap, IFModule.NounApClause) is null)
            EmitCode.ValNumber(cm, 0);
        else
            CompileValues.ToCodeVal(cm, APClauses.Spec(cm, ap, IFModule.NounApClause));
        var L = ActionNameLists.Length(cm, ap!.ActionList);
        if (L == 0)
            EmitCode.ValNumber(cm, unchecked((uint)-1));
        else
        {
            var item = ActionNameLists.FirstItem(cm, ap.ActionList);
            if (L >= 2) badForm = true;
            if (item!.ActionListed is null) badForm = true;
            else
            {
                if (IfActionSemantics.CanBeCompiledInPastTense(cm, item.ActionListed) == 0)
                    badForm = true;
                EmitCode.ValIname(cm, cm.Kinds.KValue, RTActions.DoubleSharp(cm, item.ActionListed));
            }
        }
        EmitCode.Up(cm);
        if (APClauses.ViableInPastTense(cm, ap) == 0) badForm = true;
        if (badForm)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PTAPTooComplex", SectionFile, 217),
                "that is too complex a past tense action",
                "at least for this version of Inform to handle: we may improve matters in later " +
                "releases. The restriction is that the actions used in the past tense may take at " +
                "most one object, and that this must be a physical thing (not a value, in other " +
                "words). And no details of where or what else was then happening can be specified.");
    }

    /// <summary>
    /// Upstream passes the action pattern by value, and keeps its own copy of it
    /// in the record it makes: here the record takes a field-by-field copy.
    /// </summary>
    public static void CompileActionHistoryCondition(CompilerModule cm, TimePeriod? duration, ActionPattern? ap)
    {
        var op = Occurrence.Operator(duration);
        if (op == Occurrence.NoRepm) op = Occurrence.EqRepm;
        var PR = Hierarchy.LocalPackage(cm, ActionHistoryCondsHap);
        var ahcFunction = Hierarchy.MakeInameIn(cm, AhcFnHl, PR);
        cm.Foundation.LogIf(cm.Linguistics.TimePeriodsDA,
            "Chronology__compile_action_history_condition on: $A\nat: $t\n", ap, duration);
        if (ActionPatterns.MakesCallings(cm, ap) != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PTAPMakesCallings", SectionFile, 250),
                "a description of an action cannot both refer to past history and also use " +
                "'(called ...)'",
                "because that would require Inform in general to remember too much information " +
                "about past events.");
        }

        var ahcr = cm.Foundation.Memory.Create<ActionHistoryConditionRecord>();
        ahcr.WhereAhcrTested = cm.Syntax.CurrentSentence;
        ahcr.HistoricAction = new ActionPattern
        {
            TextOfPattern = ap!.TextOfPattern,
            ActionList = ap.ActionList,
            ParameterKind = ap.ParameterKind,
            ApClauses = ap.ApClauses,
            Duration = ap.Duration,
        };
        ahcr.AhcrIname = ahcFunction;
        ahcr.AhcrPackage = PR;
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "past tense action %d", ahcr.AllocationId);
        Sequence.Queue(cm, AhcrAgent, ahcr, desc);
        var idIname = Hierarchy.MakeInameIn(cm, AhcIdHl, ahcr.AhcrPackage);
        Emit.NumericConstant(cm, idIname, 0);

        var KValue = cm.Kinds.KValue;
        EmitCode.Inv(cm, AndBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Indirect0Bip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, ahcFunction);
        EmitCode.Up(cm);

        int L = Occurrence.Length(duration), U = Occurrence.Until(duration), units = Occurrence.Units(duration);
        if (L < 0) L = 0;
        if (U >= 0)
        {
            if (units == Occurrence.TimesUnit)
            {
                EmitCode.Inv(cm, AndBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, LeBip);
                EmitCode.Down(cm);
                EmitCode.ValNumber(cm, (uint)L);
                EmitLookup(cm, TimesactionhashappenedHl, idIname);
                EmitCode.Up(cm);
                EmitCode.Inv(cm, AndBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, GeBip);
                EmitCode.Down(cm);
                EmitCode.ValNumber(cm, (uint)U);
                EmitLookup(cm, TimesactionhashappenedHl, idIname);
                EmitCode.Up(cm);
                EmitCurrentlyHappening(cm, idIname);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            else
            {
                EmitCode.Inv(cm, AndBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, LeBip);
                EmitCode.Down(cm);
                EmitCode.ValNumber(cm, (uint)L);
                EmitLookup(cm, TurnsactionhasbeenhappeningHl, idIname);
                EmitCode.Up(cm);
                EmitCode.Inv(cm, GeBip);
                EmitCode.Down(cm);
                EmitCode.ValNumber(cm, (uint)U);
                EmitLookup(cm, TurnsactionhasbeenhappeningHl, idIname);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }
        else
        {
            if (units == Occurrence.TimesUnit)
            {
                EmitCode.Inv(cm, AndBip);
                EmitCode.Down(cm);
                EmitComparisonOperator(cm, op);
                EmitCode.Down(cm);
                EmitLookup(cm, TimesactionhashappenedHl, idIname);
                EmitCode.ValNumber(cm, (uint)L);
                EmitCode.Up(cm);
                EmitCurrentlyHappening(cm, idIname);
                EmitCode.Up(cm);
            }
            else
            {
                EmitComparisonOperator(cm, op);
                EmitCode.Down(cm);
                EmitLookup(cm, TurnsactionhasbeenhappeningHl, idIname);
                EmitCode.ValNumber(cm, (uint)L);
                EmitCode.Up(cm);
            }
        }
        EmitCode.Up(cm);
    }

    private static void EmitLookup(CompilerModule cm, int arrayHl, InterName? idIname)
    {
        EmitCode.Inv(cm, LookupBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, arrayHl));
        EmitCode.ValIname(cm, cm.Kinds.KValue, idIname);
        EmitCode.Up(cm);
    }

    private static void EmitCurrentlyHappening(CompilerModule cm, InterName? idIname)
    {
        EmitCode.Inv(cm, LookupbyteBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, ActioncurrentlyhappeningflagHl));
        EmitCode.ValIname(cm, cm.Kinds.KValue, idIname);
        EmitCode.Up(cm);
    }

    public static void AhcrAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var ahcr = (ActionHistoryConditionRecord)t!.Data!;
        cm.Syntax.CurrentSentence = ahcr.WhereAhcrTested;
        var save = ImperativeFunctions.Begin(cm, ahcr.AhcrIname);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        ActionPatterns.ConvertToPresentTense(cm, ahcr.HistoricAction);
        RTActionPatterns.CompilePatternMatch(cm, ahcr.HistoricAction);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Rtrue(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Rfalse(cm);

        if (LocalVariables.AreWeUsingTableLookup(cm) != 0 && cm.Runtime.PmPastTableLookupOnceOnly != 0)
        {
            cm.Runtime.PmPastTableLookupOnceOnly = 0;
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PastTableLookup", SectionFile, 410),
                "it's not safe to look up table entries in a way referring to past history",
                "because it leads to dangerous ambiguities. For instance, does 'taking an item " +
                "listed in the Table of Treasure for the first time' mean that this is the " +
                "first time taking any of the things in the table, or only the first time " +
                "this one? And so on.");
        }

        ImperativeFunctions.End(cm, save);
        var mdIname = Hierarchy.MakeInameIn(cm, AhcValueMdHl, ahcr.AhcrPackage);
        Emit.InameConstant(cm, mdIname, cm.Kinds.KValue, ahcr.AhcrIname);
    }

    public static void EmitComparisonOperator(CompilerModule cm, int op)
    {
        switch (op)
        {
            case Occurrence.EqRepm: EmitCode.Inv(cm, EqBip); break;
            case Occurrence.LtRepm: EmitCode.Inv(cm, LtBip); break;
            case Occurrence.LeRepm: EmitCode.Inv(cm, LeBip); break;
            case Occurrence.GtRepm: EmitCode.Inv(cm, GtBip); break;
            case Occurrence.GeRepm: EmitCode.Inv(cm, GeBip); break;
            default: InternalErrorException.Raise("unimplemented operator", "inform7/runtime-module/Chapter 5/Chronology.w", 434); break;
        }
    }
}
