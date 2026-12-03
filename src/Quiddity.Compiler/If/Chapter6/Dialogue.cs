// Ported from Inform 7, if module: Chapter 6/Dialogue.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int ConstantDialogueBeatAnnot = 128; // constant_dialogue_beat_ANNOT
    public const int ConstantDialogueLineAnnot = 129; // constant_dialogue_line_ANNOT
    public const int ConstantDialogueChoiceAnnot = 130; // constant_dialogue_choice_ANNOT

    public Kind? KDialogueBeat; // K_dialogue_beat
    public Kind? KDialogueLine; // K_dialogue_line
    public Kind? KDialogueChoice; // K_dialogue_choice
    public Property? PElaborated; // P_elaborated
    public Property? PPerformed; // P_performed
    public Activity? AvOfferingADialogueChoice; // AV_offering_a_dialogue_choice
    public Activity? AvPerformingDialogue; // AV_performing_dialogue
}

public sealed partial class IFNonterminals
{
    private int NotableDialoguePropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_dialogue_properties_NTMC");

    private int NotableDialogueActivitiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_dialogue_activities_NTMC");
}

public static partial class Dialogue
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Dialogue__start");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("Dialogue__new_base_kind_notify");

    public static int NewPropertyNotify(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Dialogue__new_property_notify");

    public static int NewActivityNotify(CompilerModule cm, Activity? av) =>
        throw Seam.NotPorted("Dialogue__new_activity_notify");

    public static ParseNode? RvalueFromDialogueBeat(CompilerModule cm, DialogueBeat? val) =>
        throw Seam.NotPorted("Dialogue__rvalue_from_dialogue_beat");

    public static DialogueBeat? RvalueToDialogueBeat(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Dialogue__rvalue_to_dialogue_beat");

    public static ParseNode? RvalueFromDialogueLine(CompilerModule cm, DialogueLine? val) =>
        throw Seam.NotPorted("Dialogue__rvalue_from_dialogue_line");

    public static DialogueLine? RvalueToDialogueLine(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Dialogue__rvalue_to_dialogue_line");

    public static ParseNode? RvalueFromDialogueChoice(CompilerModule cm, DialogueChoice? val) =>
        throw Seam.NotPorted("Dialogue__rvalue_from_dialogue_choice");

    public static DialogueChoice? RvalueToDialogueChoice(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Dialogue__rvalue_to_dialogue_choice");

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv) =>
        throw Seam.NotPorted("Dialogue__compare_CONSTANT");

    public static void DeclareAnnotations(CompilerModule cm) =>
        throw Seam.NotPorted("Dialogue__declare_annotations");

    public static void WriteConstantDialogueBeatANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("Dialogue__write_constant_dialogue_beat_ANNOT");

    public static void WriteConstantDialogueLineANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("Dialogue__write_constant_dialogue_line_ANNOT");

    public static void WriteConstantDialogueChoiceANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("Dialogue__write_constant_dialogue_choice_ANNOT");

    public static void AfterPass1(CompilerModule cm) =>
        throw Seam.NotPorted("Dialogue__after_pass_1");
}
