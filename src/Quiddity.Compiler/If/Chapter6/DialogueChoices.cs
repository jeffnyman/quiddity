// Ported from Inform 7, if module: Chapter 6/Dialogue Choices.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>dialogue_choice</c>.</summary>
public sealed class DialogueChoice : Allocated
{
    public ParseNode? ChoiceAt;
    public Wording ChoiceName;
    public Instance? AsInstance;
    public DialogueNode? AsNode;
    public ParseNode? Selection;
    public Wording SelectionParameter;
    public DialogueBeat? ToPerform;
    public ParseNode? ToPerformExpression;
    public DialogueChoiceCompilationData CompilationData = new();
    public int SelectionType;
}

public sealed partial class IFModule
{
    public const int ChoiceNameDcc = 1; // CHOICE_NAME_DCC
    public const int IfDcc = 2; // IF_DCC
    public const int UnlessDcc = 3; // UNLESS_DCC
    public const int PropertyDcc = 4; // PROPERTY_DCC
    public const int AgainDsel = 1; // AGAIN_DSEL
    public const int AnotherChoiceDsel = 2; // ANOTHER_CHOICE_DSEL
    public const int PerformDsel = 3; // PERFORM_DSEL
    public const int StopDsel = 4; // STOP_DSEL
    public const int EndingDsel = 5; // ENDING_DSEL
    public const int EndingSayingDsel = 6; // ENDING_SAYING_DSEL
    public const int EndingFinallyDsel = 7; // ENDING_FINALLY_DSEL
    public const int EndingFinallySayingDsel = 8; // ENDING_FINALLY_SAYING_DSEL
    public const int TextualDsel = 9; // TEXTUAL_DSEL
    public const int BeforeDsel = 10; // BEFORE_DSEL
    public const int InsteadOfDsel = 11; // INSTEAD_OF_DSEL
    public const int AfterDsel = 12; // AFTER_DSEL
    public const int OtherwiseDsel = 13; // OTHERWISE_DSEL
    public const int ChooseRandomlyDsel = 14; // CHOOSE_RANDOMLY_DSEL
    public const int ShuffleThroughDsel = 15; // SHUFFLE_THROUGH_DSEL
    public const int CycleThroughDsel = 16; // CYCLE_THROUGH_DSEL
    public const int StepThroughDsel = 17; // STEP_THROUGH_DSEL
    public const int StepThroughAndStopDsel = 18; // STEP_THROUGH_AND_STOP_DSEL
    public const int OrDsel = 19; // OR_DSEL
    public const int DialogueNotFlowing = 0; // DIALOGUE_NOT_FLOWING
    public const int DialogueFlowingLeft = 1; // DIALOGUE_FLOWING_LEFT
    public const int DialogueFlowingRight = 2; // DIALOGUE_FLOWING_RIGHT
    public const int NoDefinedDccValues = 4; // NO_DEFINED_DCC_VALUES
    public const int NoDefinedDselValues = 19; // NO_DEFINED_DSEL_VALUES
}

public sealed partial class IFNonterminals
{
    private int DialogueChoiceClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = IFModule.ChoiceNameDcc; break;
            case 1: x = IFModule.IfDcc; break;
            case 2: x = IFModule.UnlessDcc; break;
            case 3: x = IFModule.PropertyDcc; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int DialogueSelectionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = IFModule.TextualDsel; break;
            case 1: x = IFModule.AnotherChoiceDsel; break;
            case 2: x = IFModule.StopDsel; break;
            case 3: x = IFModule.EndingDsel; break;
            case 4: x = IFModule.EndingFinallyDsel; break;
            case 5: x = IFModule.EndingSayingDsel; break;
            case 6: x = IFModule.EndingFinallyDsel; break;
            case 7: x = IFModule.EndingFinallySayingDsel; break;
            case 8: x = IFModule.OtherwiseDsel; break;
            case 9: x = IFModule.InsteadOfDsel; break;
            case 10: x = IFModule.AfterDsel; break;
            case 11: x = IFModule.BeforeDsel; break;
            case 12: x = IFModule.PerformDsel; break;
            case 13: x = IFModule.PerformDsel; break;
            case 14: x = IFModule.ChooseRandomlyDsel; break;
            case 15: x = IFModule.ShuffleThroughDsel; break;
            case 16: x = IFModule.CycleThroughDsel; break;
            case 17: x = IFModule.StepThroughDsel; break;
            case 18: x = IFModule.StepThroughAndStopDsel; break;
            case 19: x = IFModule.OrDsel; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class DialogueChoices
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 6/Dialogue Choices.w", line);

    public static DialogueChoice? New(CompilerModule cm, ParseNode? PN)
    {
        var m = cm.If;
        var f = cm.Foundation;
        var nts = m.Nonterminals;
        var pm = cm.Problems;
        var L = Annotations.ReadInt(PN, Annotations.DialogueLevelAnnot);
        if (L < 0) L = 0;
        var flowControl = false;
        var dc = f.Memory.Create<DialogueChoice>();
        // Initialise the choice
        dc.ChoiceAt = PN;
        dc.ChoiceName = Wordings.EmptyWording;
        dc.AsNode = null;
        dc.Selection = null;
        dc.SelectionParameter = Wordings.EmptyWording;
        dc.ToPerform = null;
        dc.ToPerformExpression = null;
        dc.SelectionType = IFModule.AgainDsel;
        dc.CompilationData = RTDialogueChoices.New(cm, PN, dc)!;
        // Parse the clauses
        {
            var failedAlready = false;
            for (var clause = PN!.Down; clause is not null; clause = clause.Next)
            {
                var CW = Node.GetText(clause);
                if (Node.Is(clause, NodeType.DialogueClauseNt))
                {
                    if (cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueChoiceClause, CW) != 0)
                    {
                        Annotations.WriteInt(clause, CoreModule.DialogueChoiceClauseAnnot,
                            cm.Words.Nonterminals.MostRecentResult);
                        if (cm.Words.Nonterminals.MostRecentResult == IFModule.ChoiceNameDcc)
                        {
                            var NW = nts.DialogueChoiceClause.GetRW(1);
                            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.Instance, NW) != 0)
                            {
                                var I = (Instance?)cm.Words.Nonterminals.MostRecentResultP;
                                DialogueBeats.NonUniqueInstanceProblem(cm, I, m.KDialogueChoice);
                            }
                            else
                            {
                                dc.ChoiceName = NW;
                            }
                        }
                    }
                }
                else if (Node.Is(clause, NodeType.DialogueSelectionNt))
                {
                    dc.Selection = clause;
                    if (cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueSelection, CW) != 0)
                    {
                        dc.SelectionType = cm.Words.Nonterminals.MostRecentResult;
                        switch (dc.SelectionType)
                        {
                            case IFModule.InsteadOfDsel:
                            case IFModule.AfterDsel:
                            case IFModule.BeforeDsel:
                            case IFModule.PerformDsel:
                            case IFModule.EndingDsel:
                            case IFModule.EndingSayingDsel:
                            case IFModule.EndingFinallyDsel:
                            case IFModule.EndingFinallySayingDsel:
                                dc.SelectionParameter = nts.DialogueSelection.GetRW(1);
                                break;
                        }
                    }
                    else
                    {
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteWording(pm, 2, CW);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            P("PM_ChoiceSelectionUnknown", 97));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "The dialogue choice offered by %1 is apparently '%2', but that " +
                            "isn't one of the possible ways to write a choice.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        failedAlready = true;
                    }
                }
                else InternalErrorException.Raise("damaged DIALOGUE_CHOICE_NT subtree", "inform7/if-module/Chapter 6/Dialogue Choices.w", 104);
            }
            if (!failedAlready)
            {
                // Check that the choice's opening symbol matches its flow
                bool leftArrow = false, rightArrow = false, dash = false;
                switch (FlowDirection(cm, dc))
                {
                    case IFModule.DialogueNotFlowing: dash = true; break;
                    case IFModule.DialogueFlowingLeft: leftArrow = true; break;
                    case IFModule.DialogueFlowingRight: rightArrow = true; break;
                }
                var symbol = cm.Words.Lexer.Word(Wordings.FirstWn(Node.GetText(PN)));
                var voc = cm.Words.Vocabulary;
                if (dash && symbol != voc.DoubleDashV)
                {
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        P("PM_ChoiceDashDashExpected", 119));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "The dialogue choice offered by %1 should open with '--', " +
                        "since it offers a choice, rather than '->' or '<-' which " +
                        "relate to the flow of the script.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
                if (leftArrow && symbol != voc.LeftArrowV)
                {
                    if (symbol == voc.DoubleDashV && PN.Down is not null && dc.Selection is null)
                    {
                        cm.Syntax.CurrentSentence = dc.ChoiceAt;
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_ChoiceSelectionMissing", 130));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "The dialogue choice offered by %1 doesn't say what the option actually is, " +
                            "which is allowed only if it is a simple '--' used as a divider. Here, it " +
                            "seems to have some bracketed annotations as well. That must be wrong.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                    else
                    {
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            P("PM_ChoiceLeftArrowExpected", 139));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "The dialogue choice offered by %1 should open with '<-', " +
                            "since it relates to backwards flow within the current beat, " +
                            "rather than '->' (forwards flow) or '--' (an option).");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                }
                if (rightArrow && symbol != voc.RightArrowV)
                {
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        P("PM_ChoiceRightArrowExpected", 150));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "The dialogue choice offered by %1 should open with '->', " +
                        "since it relates to flow out of the current beat, " +
                        "rather than '<-' (backwards flow) or '--' (an option).");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
                if (leftArrow || rightArrow) flowControl = true;
            }
        }
        // Create the choice as an instance of the kind dialogue choice
        {
            if (m.KDialogueChoice is null) InternalErrorException.Raise("DialogueKit has not created K_dialogue_choice", "inform7/if-module/Chapter 6/Dialogue Choices.w", 257);
            var W = dc.ChoiceName;
            if (Wordings.Empty(W))
            {
                var fauxName = Str.New();
                if (flowControl)
                    f.WriteTo(fauxName, "flow-%d", dc.AllocationId + 1);
                else
                    f.WriteTo(fauxName, "choice-%d", dc.AllocationId + 1);
                W = cm.Words.Feeds.FeedText(fauxName);
            }
            var prop = PropositionsAbstract.ToCreateSomething(cm, m.KDialogueChoice, W);
            Assert.True(cm, prop, Certainty.CertainCe);
            dc.AsInstance = Instances.Latest(cm);
        }
        dc.AsNode = DialogueNodes.AddToCurrentBeat(cm, L, null, dc);
        return dc;
    }

    public static void WriteDcc(CompilerModule cm, TextStream? OUT, int c)
    {
        var f = cm.Foundation;
        switch (c)
        {
            case IFModule.ChoiceNameDcc: f.WriteTo(OUT, "CHOICE_NAME"); break;
            case IFModule.IfDcc: f.WriteTo(OUT, "IF"); break;
            case IFModule.UnlessDcc: f.WriteTo(OUT, "UNLESS"); break;
            case IFModule.PropertyDcc: f.WriteTo(OUT, "PROPERTY"); break;
            default: f.WriteTo(OUT, "?"); break;
        }
    }

    public static int FlowDirection(CompilerModule cm, DialogueChoice? dc)
    {
        switch (dc!.SelectionType)
        {
            case IFModule.AgainDsel:
                return IFModule.DialogueFlowingLeft;
            case IFModule.PerformDsel:
            case IFModule.StopDsel:
            case IFModule.EndingDsel:
            case IFModule.EndingSayingDsel:
            case IFModule.EndingFinallyDsel:
            case IFModule.EndingFinallySayingDsel:
            case IFModule.AnotherChoiceDsel:
                return IFModule.DialogueFlowingRight;
        }
        return IFModule.DialogueNotFlowing;
    }

    public static void DecideChoicePerforms(CompilerModule cm)
    {
        var m = cm.If;
        var nts = m.Nonterminals;
        var pm = cm.Problems;
        foreach (var dc in cm.Foundation.Memory.LoopOver<DialogueChoice>())
        {
            cm.Syntax.CurrentSentence = dc.ChoiceAt;
            if (dc.SelectionType == IFModule.ChooseRandomlyDsel ||
                dc.SelectionType == IFModule.ShuffleThroughDsel ||
                dc.SelectionType == IFModule.CycleThroughDsel ||
                dc.SelectionType == IFModule.StepThroughDsel ||
                dc.SelectionType == IFModule.StepThroughAndStopDsel ||
                dc.SelectionType == IFModule.OrDsel)
            {
                var prop = AdjectivalPredicates.NewAtomOnX(cm,
                    EitherOrProperties.AsAdjective(cm, m.PRecurring), 0);
                prop = Propositions.Concatenate(cm.Calculus,
                    PropositionsAbstract.PropToSetKind(cm, m.KDialogueChoice), prop);
                var subj = Instances.AsSubject(cm, dc.AsInstance);
                Assert.TrueAbout(cm, prop, subj, Certainty.CertainCe);
            }
            for (var clause = dc.ChoiceAt!.Down; clause is not null; clause = clause.Next)
            {
                if (Node.Is(clause, NodeType.DialogueClauseNt))
                {
                    var CW = Node.GetText(clause);
                    var c = Annotations.ReadInt(clause, CoreModule.DialogueChoiceClauseAnnot);
                    switch (c)
                    {
                        case IFModule.PropertyDcc:
                            {
                                cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueChoiceClause, CW);
                                var A = nts.DialogueChoiceClause.GetRW(1);
                                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, A);
                                var AL = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                                ParseProperty(cm, dc, AL);
                                break;
                            }
                    }
                }
            }
            if (dc.SelectionType == IFModule.PerformDsel)
            {
                foreach (var db in cm.Foundation.Memory.LoopOver<DialogueBeat>())
                    if (cm.Words.Wordings.Match(dc.SelectionParameter, db.BeatName))
                        dc.ToPerform = db;
                if (dc.ToPerform is null)
                {
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, dc.SelectionParameter) != 0)
                    {
                        var val = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                        if (Dash.CheckValue(cm, val, m.KDialogueBeat) == Quiddity.Kinds.Kinds.AlwaysMatch)
                            dc.ToPerformExpression = val;
                    }
                    else
                    {
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteWording(pm, 2, dc.SelectionParameter);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            P("PM_ChoicePerformsUnknown", 325));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "The dialogue choice offered by %1 asks to perform the beat '%2', " +
                            "but I don't recognise that as the name of any beat in the story.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                }
            }
            if (dc.SelectionType == IFModule.OtherwiseDsel ||
                FlowDirection(cm, dc) != IFModule.DialogueNotFlowing)
                ApplyProperty(cm, dc, m.PRecurring);
        }
    }

    public static void ParseProperty(CompilerModule cm, DialogueChoice? dc, ParseNode? AL)
    {
        if (Node.Is(AL, Diagrams.AndNt))
        {
            ParseProperty(cm, dc, AL!.Down);
            ParseProperty(cm, dc, AL.Down!.Next);
        }
        else if (Node.Is(AL, Diagrams.UnparsedNounNt))
        {
            var A = Node.GetText(AL);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValueUncached, A) != 0)
            {
                var val = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                if (Rvalues.IsCONSTANTConstruction(cm, val, cm.Kinds.ConProperty) != 0)
                {
                    var prn = Rvalues.ToProperty(cm, val);
                    if (Properties.IsEitherOr(cm, prn) != 0)
                    {
                        ApplyProperty(cm, dc, prn);
                        return;
                    }
                }
                if (Specifications.IsDescription(cm, val) != 0 || Node.Is(val, (uint)CoreModule.TestValueNt))
                {
                    ApplyPropertyValue(cm, dc, val);
                    return;
                }
                cm.Foundation.Log("Unexpected prop: $T\n", val);
            }
            else
            {
                cm.Foundation.Log("Unrecognised prop: '%W'\n", A);
            }
            var pm = cm.Problems;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, A);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_ChoiceMarkupUnknown", 365));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The dialogue choice %1 should apparently be '%2', but that " +
                "isn't something I recognise as a property which a choice can have.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
        }
    }

    public static void ApplyProperty(CompilerModule cm, DialogueChoice? dc, Property? prn)
    {
        var subj = Instances.AsSubject(cm, dc!.AsInstance);
        var prop = AdjectivalPredicates.NewAtomOnX(cm,
            EitherOrProperties.AsAdjective(cm, prn), 0);
        prop = Propositions.Concatenate(cm.Calculus,
            PropositionsAbstract.PropToSetKind(cm, cm.If.KDialogueChoice), prop);
        Assert.TrueAbout(cm, prop, subj, Certainty.CertainCe);
    }

    public static void ApplyPropertyValue(CompilerModule cm, DialogueChoice? dc, ParseNode? val)
    {
        var subj = Instances.AsSubject(cm, dc!.AsInstance);
        var prop = Descriptions.ToProposition(cm, val);
        if (prop is not null)
        {
            prop = Propositions.Concatenate(cm.Calculus,
                PropositionsAbstract.PropToSetKind(cm, cm.If.KDialogueChoice), prop);
            Assert.TrueAbout(cm, prop, subj, Certainty.CertainCe);
        }
    }
}
