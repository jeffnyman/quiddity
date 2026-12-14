// Ported from Inform 7, runtime module: Chapter 5/Dialogue Line Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>dialogue_line_compilation_data</c>.</summary>
public sealed class DialogueLineCompilationData
{
    public ParseNode? WhereCreated;
    public InterName? AvailableFnIname;
    public InterName? SpeakerFnIname;
    public InterName? InterlocutorFnIname;
    public InterName? MentioningFnIname;
    public InterName? ActionFnIname;
    public InterName? LineArrayIname;
}

public sealed partial class RuntimeNonterminals
{
    private int SilentlyModifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

/// <summary>Compiling dialogue lines (upstream's <c>RTDialogueLines::</c>).</summary>
public static partial class RTDialogueLines
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w";

    public static DialogueLineCompilationData? New(CompilerModule cm, ParseNode? PN, DialogueLine? dl) =>
        new()
        {
            WhereCreated = PN,
            AvailableFnIname = null,
            SpeakerFnIname = null,
            InterlocutorFnIname = null,
            MentioningFnIname = null,
            ActionFnIname = null,
            LineArrayIname = null,
        };

    public static PackageRequest? Package(CompilerModule cm, DialogueLine? dl)
    {
        if (dl!.AsInstance is null) InternalErrorException.Raise("not available yet", "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w", 32);
        return RTInstances.Package(cm, dl.AsInstance);
    }

    public static InterName? LineArrayIname(CompilerModule cm, DialogueLine? dl)
    {
        var cd = dl!.CompilationData;
        cd.LineArrayIname ??= Hierarchy.MakeInameIn(cm, LineArrayHl, Package(cm, dl));
        return cd.LineArrayIname;
    }

    public static InterName? AvailableFnIname(CompilerModule cm, DialogueLine? dl)
    {
        var cd = dl!.CompilationData;
        cd.AvailableFnIname ??= Hierarchy.MakeInameIn(cm, LineAvailableFnHl, Package(cm, dl));
        return cd.AvailableFnIname;
    }

    public static InterName? SpeakerFnIname(CompilerModule cm, DialogueLine? dl)
    {
        var cd = dl!.CompilationData;
        cd.SpeakerFnIname ??= Hierarchy.MakeInameIn(cm, LineSpeakerFnHl, Package(cm, dl));
        return cd.SpeakerFnIname;
    }

    public static InterName? InterlocutorFnIname(CompilerModule cm, DialogueLine? dl)
    {
        var cd = dl!.CompilationData;
        cd.InterlocutorFnIname ??= Hierarchy.MakeInameIn(cm, LineInterlocutorFnHl, Package(cm, dl));
        return cd.InterlocutorFnIname;
    }

    public static InterName? MentioningFnIname(CompilerModule cm, DialogueLine? dl)
    {
        var cd = dl!.CompilationData;
        cd.MentioningFnIname ??= Hierarchy.MakeInameIn(cm, LineMentioningFnHl, Package(cm, dl));
        return cd.MentioningFnIname;
    }

    public static InterName? ActionFnIname(CompilerModule cm, DialogueLine? dl)
    {
        var cd = dl!.CompilationData;
        cd.ActionFnIname ??= Hierarchy.MakeInameIn(cm, LineActionFnHl, Package(cm, dl));
        return cd.ActionFnIname;
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var dl in cm.Foundation.Memory.LoopOver<DialogueLine>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "dialogue line %d", dl.AllocationId);
            Sequence.Queue(cm, LineCompilationAgent, dl, desc);
        }
    }

    public static void LineCompilationAgent(CompilerModule cm, CompilationSubtask? ct)
    {
        var dl = (DialogueLine)ct!.Data!;
        var KValue = cm.Kinds.KValue;
        cm.Syntax.CurrentSentence = dl.CompilationData.WhereCreated;
        var PR = Package(cm, dl);
        var arrayIname = LineArrayIname(cm, dl);
        bool makeAvailabilityFunction = false, makeSpeakerFunction = false,
            makeInterlocutorFunction = false, makeMentioningFunction = false, makeActionFunction = false;
        var nowList = new List<ParseNode>();
        var beforeList = new List<ParseNode>();
        var afterList = new List<ParseNode>();
        for (var clause = dl.LineAt!.Down; clause is not null; clause = clause.Next)
        {
            if (Node.Is(clause, NodeType.DialogueClauseNt))
            {
                var c = Annotations.ReadInt(clause, CoreModule.DialogueLineClauseAnnot);
                switch (c)
                {
                    case IFModule.NowDlc: nowList.Add(clause); break;
                    case IFModule.BeforeDlc: beforeList.Add(clause); break;
                    case IFModule.AfterDlc: afterList.Add(clause); break;
                }
            }
        }
        Hierarchy.ApplyMetadataFromIname(cm, PR, LineArrayMdHl, arrayIname);
        var save = EmitArrays.BeginWord(cm, arrayIname, KValue);
        {
            var conditions = 0;
            for (var clause = dl.LineAt.Down; clause is not null; clause = clause.Next)
            {
                var c = Annotations.ReadInt(clause, CoreModule.DialogueLineClauseAnnot);
                if (c == IFModule.IfDlc || c == IFModule.UnlessDlc) conditions++;
            }
            if (conditions > 0)
            {
                makeAvailabilityFunction = true;
                EmitArrays.InameEntry(cm, AvailableFnIname(cm, dl));
            }
            else EmitArrays.NumericEntry(cm, 0);
        }
        if (dl.SpeakerDescription is not null)
        {
            var I = Rvalues.ToInstance(cm, dl.SpeakerDescription);
            if (I is not null) EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, I));
            else
            {
                makeSpeakerFunction = true;
                EmitArrays.InameEntry(cm, SpeakerFnIname(cm, dl));
            }
        }
        else if (dl.SpeakerIsPlayer != 0) EmitArrays.NumericEntry(cm, 1);
        else EmitArrays.NumericEntry(cm, 0);
        if (dl.InterlocutorDescription is not null)
        {
            var I = Rvalues.ToInstance(cm, dl.InterlocutorDescription);
            if (I is not null) EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, I));
            else
            {
                makeInterlocutorFunction = true;
                EmitArrays.InameEntry(cm, InterlocutorFnIname(cm, dl));
            }
        }
        else if (dl.InterlocutorIsPlayer != 0) EmitArrays.NumericEntry(cm, 1);
        else EmitArrays.NumericEntry(cm, 0);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Words.BasicNonterminals.QuotedTextWithSubs, dl.SpeechText) != 0)
        {
            var frame = Frames.NewNonphrasal(cm);
            frame!.SharedVariables = SharedVariables.NewAccessList(cm);
            if (cm.If.AvPerformingDialogue is not null)
                SharedVariables.AddSetToAccessList(cm, Frames.GetSharedVariableAccessList(cm),
                    cm.If.AvPerformingDialogue.ActivityVariables);
            var ts = TextSubstitutions.NewTextSubstitution(cm, dl.SpeechText, frame, null, -1);
            EmitArrays.InameEntry(cm, TextSubstitutions.ValueIname(cm, ts));
            Frames.RemoveNonphraseStackFrame(cm);
        }
        else
        {
            ParseNode? text = null;
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, dl.SpeechText) != 0)
                text = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            else InternalErrorException.Raise("somehow not a literal text", "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w", 199);
            CompileValues.ToArrayEntryOfKind(cm, text, cm.Kinds.KText);
        }
        if (dl.HowPerformed is not null && dl.HowPerformed.AsInstance is not null)
            EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, dl.HowPerformed.AsInstance));
        else
            EmitArrays.NumericEntry(cm, 0);
        {
            var L = dl.Mentioning!.Count;
            if (L == 0) EmitArrays.NumericEntry(cm, 0);
            else if (L == 1 && Rvalues.ToInstance(cm, dl.Mentioning[0]) is not null)
                EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, Rvalues.ToInstance(cm, dl.Mentioning[0])));
            else
            {
                makeMentioningFunction = true;
                EmitArrays.InameEntry(cm, MentioningFnIname(cm, dl));
            }
        }
        if (nowList.Count > 0 || beforeList.Count > 0 || afterList.Count > 0)
            makeActionFunction = true;
        if (makeActionFunction) EmitArrays.InameEntry(cm, ActionFnIname(cm, dl));
        else EmitArrays.NumericEntry(cm, 0);
        {
            uint flags = 0;
            if (dl.Narration != 0) flags |= 1;
            if (dl.WithoutSpeaking != 0) flags |= 2;
            EmitArrays.NumericEntry(cm, flags);
        }
        EmitArrays.End(cm, save);

        if (makeAvailabilityFunction)
        {
            var s2 = ImperativeFunctions.Begin(cm, AvailableFnIname(cm, dl));
            CompileConditionClauses(cm, dl.LineAt, CoreModule.DialogueLineClauseAnnot,
                IFModule.IfDlc, IFModule.UnlessDlc, cm.If.Nonterminals.DialogueBeatClause, "line", SectionFile, 277);
            EmitCode.Rtrue(cm);
            ImperativeFunctions.End(cm, s2);
        }
        if (makeSpeakerFunction)
        {
            var s2 = ImperativeFunctions.Begin(cm, SpeakerFnIname(cm, dl));
            var speaker = LocalVariables.NewInternalCommented(cm, Str.Literal("speaker"), Str.Literal("potential speaker"));
            FnBodyMatching(cm, speaker, dl.SpeakerDescription);
            ImperativeFunctions.End(cm, s2);
        }
        if (makeInterlocutorFunction)
        {
            var s2 = ImperativeFunctions.Begin(cm, InterlocutorFnIname(cm, dl));
            var interlocutor = LocalVariables.NewInternalCommented(cm, Str.Literal("interlocutor"), Str.Literal("potential interlocutor"));
            FnBodyMatching(cm, interlocutor, dl.InterlocutorDescription);
            ImperativeFunctions.End(cm, s2);
        }
        if (makeMentioningFunction)
        {
            var s2 = ImperativeFunctions.Begin(cm, MentioningFnIname(cm, dl));
            var obj = LocalVariables.NewInternalCommented(cm, Str.Literal("obj"), Str.Literal("mentioned object"));
            var obj_s = LocalVariables.Declare(cm, obj);
            foreach (var d in dl.Mentioning!)
            {
                var desc = d;
                var I = Rvalues.ToInstance(cm, desc);
                if (I is not null)
                {
                    EmitCode.Call(cm, Hierarchy.Find(cm, DirectorAddLiveSubjectListHl));
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KValue, RTInstances.ValueIname(cm, I));
                    EmitCode.Up(cm);
                }
                else
                {
                    if (Node.Is(desc, (uint)CoreModule.TestValueNt)) desc = desc.Down!;
                    CompileLoops.ThroughMatches(cm, desc, obj);
                    EmitCode.Call(cm, Hierarchy.Find(cm, DirectorAddLiveSubjectListHl));
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KValue, obj_s);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
            }
            ImperativeFunctions.End(cm, s2);
        }
        if (makeActionFunction) CompileActionFunction(cm, dl, nowList, beforeList, afterList);
    }

    private static void CompileActionFunction(CompilerModule cm, DialogueLine dl,
        List<ParseNode> nowList, List<ParseNode> beforeList, List<ParseNode> afterList)
    {
        var KValue = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, ActionFnIname(cm, dl));
        var task = LocalVariables.NewInternalCommented(cm, Str.Literal("task"), Str.Literal("what to do"));
        var task_s = LocalVariables.Declare(cm, task);
        var speaker = LocalVariables.NewInternalCommented(cm, Str.Literal("speaker"), Str.Literal("who says this"));
        LocalVariables.SetKind(cm, speaker, cm.Kinds.KObject);
        EmitCode.Inv(cm, SwitchBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, task_s);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        var clauseNt = cm.If.Nonterminals.DialogueLineClause;
        if (nowList.Count > 0)
        {
            EmitCode.Inv(cm, CaseBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, 1);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            foreach (var clause in nowList)
            {
                var CW = Node.GetText(clause);
                cm.Words.Preform.ParseNtAgainstWordRange(clauseNt, CW);
                var NW = clauseNt.GetRW(1);
                CompileBlocksAndLines.CompileANow(cm, NW);
            }
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        if (beforeList.Count > 0)
        {
            EmitCode.Inv(cm, CaseBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, 2);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            foreach (var clause in beforeList) CompileTryClause(cm, clause, speaker);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        if (afterList.Count > 0)
        {
            EmitCode.Inv(cm, CaseBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, 3);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            foreach (var clause in afterList) CompileTryClause(cm, clause, speaker);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Rtrue(cm);
        ImperativeFunctions.End(cm, save);
    }

    /// <summary>A "before" or "after" clause: trying an action, returning false if it fails.</summary>
    private static void CompileTryClause(CompilerModule cm, ParseNode clause, LocalVariable? speaker)
    {
        var CW = Node.GetText(clause);
        var nts = cm.Words.Nonterminals;
        cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.DialogueLineClause, CW);
        var AW = cm.If.Nonterminals.DialogueLineClause.GetRW(1);
        var silently = 0;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Runtime.Nonterminals.SilentlyModifier, AW) != 0)
        {
            silently = 1;
            AW = cm.Runtime.Nonterminals.SilentlyModifier.GetRW(1);
        }
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.SActionPatternAsValue, AW) != 0)
        {
            var supplied = (ParseNode?)nts.MostRecentResultP;
            var KStoredAction = cm.If.KStoredAction;
            if (Dash.CheckValue(cm, supplied, KStoredAction) != 0)
            {
                if (Rvalues.IsCONSTANTOfKind(cm, supplied, KStoredAction) != 0)
                {
                    var ea = AssertionsNodeAnnotations.ConstantExplicitAction.Get(supplied)!;
                    if (ea.Actor is null)
                    {
                        var actor = Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, speaker);
                        Dash.CheckValue(cm, actor, cm.Kinds.KObject);
                        ea.Actor = Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, speaker);
                    }
                    CSIInline.CompileTryAction(cm, ea, silently);
                }
                else
                {
                    EmitCode.Call(cm, Hierarchy.Find(cm, StoredActionTyTryHl));
                    EmitCode.Down(cm);
                    CompileValues.ToCodeValOfKind(cm, supplied, KStoredAction);
                    if (silently != 0) EmitCode.ValTrue(cm);
                    EmitCode.Up(cm);
                }
                EmitCode.Inv(cm, IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, NeBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, ReasonTheActionFailedHl));
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Rfalse(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            else InternalErrorException.Raise("oops", "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w", 431);
        }
        else
        {
            var pm = cm.Problems;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, AW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("...", SectionFile, 436));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "This dialogue line (%1) wants to try the action '%2', " +
                "but I can't make sense of that.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
        }
    }

    /// <summary>
    /// Compiles the tests for the "if" and "unless" clauses of a dialogue beat,
    /// line or choice: each makes the function return false if it fails. (Upstream
    /// repeats this code in each of the three sections.)
    /// </summary>
    internal static void CompileConditionClauses(CompilerModule cm, ParseNode? at, int annot,
        int ifCode, int unlessCode, Nonterminal clauseNt, string what, string sectionFile, int sigilLine)
    {
        cm.Syntax.CurrentSentence = at;
        for (var clause = at!.Down; clause is not null; clause = clause.Next)
        {
            var CW = Node.GetText(clause);
            var c = Annotations.ReadInt(clause, annot);
            if (c != ifCode && c != unlessCode) continue;
            cm.Words.Preform.ParseNtAgainstWordRange(clauseNt, CW);
            var A = clauseNt.GetRW(1);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SCondition, A) != 0)
            {
                var cond = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                if (Dash.ValidateConditionalClause(cm, cond) != 0)
                {
                    EmitCode.Inv(cm, IfBip);
                    EmitCode.Down(cm);
                    if (c == ifCode)
                    {
                        EmitCode.Inv(cm, NotBip);
                        EmitCode.Down(cm);
                    }
                    CompileValues.ToCodeValOfKind(cm, cond, cm.Kinds.KTruthState);
                    if (c == ifCode) EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Rfalse(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
            }
            else
            {
                var pm = cm.Problems;
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, A);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("...", sectionFile, sigilLine));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "This dialogue " + what + " (%1) seems to be performed depending " +
                    "on whether or not '%2', " +
                    "but I can't make sense of that condition.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
    }

    public static Instance? SpeakerInstance(CompilerModule cm, DialogueLine? dl)
    {
        if (dl is not null && dl.SpeakerDescription is not null)
            return Rvalues.ToInstance(cm, dl.SpeakerDescription);
        return null;
    }

    public static void FnBodyMatching(CompilerModule cm, LocalVariable? par, ParseNode? desc)
    {
        var KValue = cm.Kinds.KValue;
        var par_s = LocalVariables.Declare(cm, par);
        var I = Rvalues.ToInstance(cm, desc);
        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, par_s);
        EmitCode.ValFalse(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        if (I is not null)
        {
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, RTInstances.ValueIname(cm, I));
            EmitCode.Up(cm);
        }
        else if (!(Specifications.IsDescription(cm, desc) != 0 || Node.Is(desc, (uint)CoreModule.TestValueNt)))
        {
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, desc);
            EmitCode.Up(cm);
        }
        else EmitCode.Rtrue(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        if (I is not null)
        {
            EmitCode.Inv(cm, EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, par_s);
            EmitCode.ValIname(cm, KValue, RTInstances.ValueIname(cm, I));
            EmitCode.Up(cm);
        }
        else if (Specifications.IsDescription(cm, desc) != 0 || Node.Is(desc, (uint)CoreModule.TestValueNt))
        {
            var prop = Descriptions.ToUnboundProposition(cm, desc);
            if (prop is not null)
            {
                TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
                CompilePropositions.ToTestAsCondition(cm, Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, par), prop);
            }
            else InternalErrorException.Raise("cannot test", "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w", 503);
        }
        else
        {
            EmitCode.Inv(cm, EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, par_s);
            CompileValues.ToCodeVal(cm, desc);
            EmitCode.Up(cm);
        }
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Rtrue(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Rfalse(cm);
    }
}
