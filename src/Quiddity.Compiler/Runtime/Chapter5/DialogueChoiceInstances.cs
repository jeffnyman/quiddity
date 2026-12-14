// Ported from Inform 7, runtime module: Chapter 5/Dialogue Choice Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>dialogue_choice_compilation_data</c>.</summary>
public sealed class DialogueChoiceCompilationData
{
    public ParseNode? WhereCreated;
    public InterName? ChoiceArrayIname;
    public InterName? AvailableFnIname;
    public InterName? ActionMatchFnIname;
    public InterName? PerformanceFnIname;
}

/// <summary>Compiling dialogue choices (upstream's <c>RTDialogueChoices::</c>).</summary>
public static partial class RTDialogueChoices
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w";

    public static DialogueChoiceCompilationData? New(CompilerModule cm, ParseNode? PN, DialogueChoice? dc) =>
        new()
        {
            WhereCreated = PN,
            ChoiceArrayIname = null,
            AvailableFnIname = null,
            ActionMatchFnIname = null,
            PerformanceFnIname = null,
        };

    public static PackageRequest? Package(CompilerModule cm, DialogueChoice? dc)
    {
        if (dc!.AsInstance is null) InternalErrorException.Raise("not available yet", "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w", 28);
        return RTInstances.Package(cm, dc.AsInstance);
    }

    public static InterName? ChoiceArrayIname(CompilerModule cm, DialogueChoice? dc)
    {
        var cd = dc!.CompilationData;
        cd.ChoiceArrayIname ??= Hierarchy.MakeInameIn(cm, ChoiceArrayHl, Package(cm, dc));
        return cd.ChoiceArrayIname;
    }

    public static InterName? AvailableFnIname(CompilerModule cm, DialogueChoice? dc)
    {
        var cd = dc!.CompilationData;
        cd.AvailableFnIname ??= Hierarchy.MakeInameIn(cm, ChoiceAvailableFnHl, Package(cm, dc));
        return cd.AvailableFnIname;
    }

    public static InterName? ActionMatchFnIname(CompilerModule cm, DialogueChoice? dc)
    {
        var cd = dc!.CompilationData;
        cd.ActionMatchFnIname ??= Hierarchy.MakeInameIn(cm, ChoiceActionMatchFnHl, Package(cm, dc));
        return cd.ActionMatchFnIname;
    }

    public static InterName? PerformanceFnIname(CompilerModule cm, DialogueChoice? dc)
    {
        var cd = dc!.CompilationData;
        cd.PerformanceFnIname ??= Hierarchy.MakeInameIn(cm, ChoicePerformanceFnHl, Package(cm, dc));
        return cd.PerformanceFnIname;
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var dc in cm.Foundation.Memory.LoopOver<DialogueChoice>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "dialogue choice %d", dc.AllocationId);
            Sequence.Queue(cm, ChoiceCompilationAgent, dc, desc);
        }
    }

    public static void ChoiceCompilationAgent(CompilerModule cm, CompilationSubtask? ct)
    {
        var dc = (DialogueChoice)ct!.Data!;
        var KValue = cm.Kinds.KValue;
        var nts = cm.Words.Nonterminals;
        cm.Syntax.CurrentSentence = dc.CompilationData.WhereCreated;
        var PR = Package(cm, dc);
        var makeAvailabilityFunction = false;
        var APW = Wordings.EmptyWording;
        for (var clause = dc.ChoiceAt!.Down; clause is not null; clause = clause.Next)
        {
            if (Node.Is(clause, NodeType.DialogueClauseNt))
            {
                var c = Annotations.ReadInt(clause, CoreModule.DialogueChoiceClauseAnnot);
                if (c == IFModule.IfDcc || c == IFModule.UnlessDcc) makeAvailabilityFunction = true;
            }
        }

        var arrayIname = ChoiceArrayIname(cm, dc);
        Hierarchy.ApplyMetadataFromIname(cm, PR, ChoiceArrayMdHl, arrayIname);
        var save = EmitArrays.BeginWord(cm, arrayIname, KValue);
        EmitArrays.NumericEntry(cm, (uint)dc.SelectionType);
        if (makeAvailabilityFunction) EmitArrays.InameEntry(cm, AvailableFnIname(cm, dc));
        else EmitArrays.NumericEntry(cm, 0);
        {
            var CW = Node.GetText(dc.Selection);
            switch (dc.SelectionType)
            {
                case IFModule.TextualDsel:
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, CW) != 0)
                    {
                        var text = (ParseNode?)nts.MostRecentResultP;
                        CompileValues.ToArrayEntryOfKind(cm, text, cm.Kinds.KText);
                    }
                    else InternalErrorException.Raise("somehow not a literal text", "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w", 127);
                    break;
                case IFModule.PerformDsel:
                    if (dc.ToPerform is not null)
                        EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, dc.ToPerform.AsInstance));
                    else
                        EmitArrays.InameEntry(cm, PerformanceFnIname(cm, dc));
                    break;
                case IFModule.InsteadOfDsel:
                case IFModule.AfterDsel:
                case IFModule.BeforeDsel:
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.DialogueSelection, CW) != 0)
                    {
                        APW = cm.If.Nonterminals.DialogueSelection.GetRW(1);
                        EmitArrays.InameEntry(cm, ActionMatchFnIname(cm, dc));
                    }
                    else InternalErrorException.Raise("somehow didn't reparse", "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w", 143);
                    break;
                case IFModule.EndingDsel:
                case IFModule.EndingFinallyDsel:
                    EmitArrays.NumericEntry(cm, 3);
                    break;
                case IFModule.EndingSayingDsel:
                case IFModule.EndingFinallySayingDsel:
                    {
                        var EW = dc.SelectionParameter;
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, EW) != 0)
                        {
                            var text = (ParseNode?)nts.MostRecentResultP;
                            CompileValues.ToArrayEntry(cm, text);
                        }
                        else InternalErrorException.Raise("somehow not a literal text", "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w", 157);
                        break;
                    }
                default:
                    EmitArrays.NumericEntry(cm, 0);
                    break;
            }
        }
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);

        if (makeAvailabilityFunction)
        {
            var s2 = ImperativeFunctions.Begin(cm, AvailableFnIname(cm, dc));
            RTDialogueLines.CompileConditionClauses(cm, dc.ChoiceAt, CoreModule.DialogueChoiceClauseAnnot,
                IFModule.IfDcc, IFModule.UnlessDcc, cm.If.Nonterminals.DialogueChoiceClause, "choice", SectionFile, 207);
            EmitCode.Rtrue(cm);
            ImperativeFunctions.End(cm, s2);
        }
        if (dc.ToPerformExpression is not null)
        {
            var s2 = ImperativeFunctions.Begin(cm, PerformanceFnIname(cm, dc));
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            CompileValues.ToCodeValOfKind(cm, dc.ToPerformExpression, cm.If.KDialogueBeat);
            EmitCode.Up(cm);
            ImperativeFunctions.End(cm, s2);
        }
        if (Wordings.Nonempty(APW))
        {
            var s2 = ImperativeFunctions.Begin(cm, ActionMatchFnIname(cm, dc));
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.SActionPatternAsValue, APW) != 0)
            {
                var cond = (ParseNode?)nts.MostRecentResultP;
                if (Dash.CheckCondition(cm, cond) != 0)
                {
                    EmitCode.Inv(cm, IfBip);
                    EmitCode.Down(cm);
                    CompileValues.ToCodeValOfKind(cm, cond, cm.Kinds.KTruthState);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Rtrue(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
            }
            else
            {
                var pm = cm.Problems;
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, APW);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("...", SectionFile, 244));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "This dialogue choice (%1) seems to depend on the action '%2', " +
                    "but I can't make sense of what action that is.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            EmitCode.Rfalse(cm);
            ImperativeFunctions.End(cm, s2);
        }
    }
}
