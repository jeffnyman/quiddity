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
    private int DialogueChoiceClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("dialogue_choice_clause_NTMC");

    private int DialogueSelectionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("dialogue_selection_NTMC");
}

public static partial class DialogueChoices
{
    public static DialogueChoice? New(CompilerModule cm, ParseNode? PN) =>
        throw Seam.NotPorted("DialogueChoices__new");

    public static void WriteDcc(CompilerModule cm, TextStream? OUT, int c) =>
        throw Seam.NotPorted("DialogueChoices__write_dcc");

    public static int FlowDirection(CompilerModule cm, DialogueChoice? dc) =>
        throw Seam.NotPorted("DialogueChoices__flow_direction");

    public static void DecideChoicePerforms(CompilerModule cm) =>
        throw Seam.NotPorted("DialogueChoices__decide_choice_performs");

    public static void ParseProperty(CompilerModule cm, DialogueChoice? dc, ParseNode? AL) =>
        throw Seam.NotPorted("DialogueChoices__parse_property");

    public static void ApplyProperty(CompilerModule cm, DialogueChoice? dc, Property? prn) =>
        throw Seam.NotPorted("DialogueChoices__apply_property");

    public static void ApplyPropertyValue(CompilerModule cm, DialogueChoice? dc, ParseNode? val) =>
        throw Seam.NotPorted("DialogueChoices__apply_property_value");
}
