// Ported from Inform 7, if module: Chapter 6/Dialogue Beats.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>dialogue_beat</c>.</summary>
public sealed class DialogueBeat : Allocated
{
    public Wording BeatName;
    public ParseNode? CueAt;
    public Heading? UnderHeading;
    public Instance? AsInstance;
    public Wording SceneName;
    public Scene? AsScene;
    public Wording DuringSceneW;
    public Scene? DuringScene;
    public List<Instance>? Required;
    public int StartingBeat;
    public int RequiringNothing;
    public ParseNode? ImmediatelyAfter;
    public List<ParseNode>? SomeTimeAfter;
    public List<ParseNode>? SomeTimeBefore;
    public List<ParseNode>? AboutList;
    public DialogueNode? Root;
    public DialogueBeatCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int BeatNameDbc = 1; // BEAT_NAME_DBC
    public const int SceneNameDbc = 2; // SCENE_NAME_DBC
    public const int AboutDbc = 3; // ABOUT_DBC
    public const int IfDbc = 4; // IF_DBC
    public const int UnlessDbc = 5; // UNLESS_DBC
    public const int AfterDbc = 6; // AFTER_DBC
    public const int ImmediatelyAfterDbc = 7; // IMMEDIATELY_AFTER_DBC
    public const int BeforeDbc = 8; // BEFORE_DBC
    public const int RequiringNothingDbc = 9; // REQUIRING_NOTHING_DBC
    public const int RequiringDbc = 10; // REQUIRING_DBC
    public const int LaterDbc = 11; // LATER_DBC
    public const int NextDbc = 12; // NEXT_DBC
    public const int FullyRecurringDbc = 13; // FULLY_RECURRING_DBC
    public const int PropertyDbc = 14; // PROPERTY_DBC
    public const int NoDefinedDbcValues = 14; // NO_DEFINED_DBC_VALUES

    public Heading? DialogueSectionBeingScanned; // dialogue_section_being_scanned
    public DialogueBeat? PreviousDialogueBeat; // previous_dialogue_beat
    public DialogueBeat? CurrentDialogueBeat; // current_dialogue_beat
    public int DialogueSectionsArePresent; // dialogue_sections_are_present
}

public sealed partial class IFNonterminals
{
    private int DialogueBeatClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("dialogue_beat_clause_NTMC");

    private int DialogueBeatStartingNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("dialogue_beat_starting_name_NTMC");

    private int DialogueBeatNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("dialogue_beat_name_construction_NTMC");
}

public static partial class DialogueBeats
{
    public static void NoteHeading(CompilerModule cm, Heading? h) =>
        throw Seam.NotPorted("DialogueBeats__note_heading");

    public static int DialogueExists(CompilerModule cm) =>
        throw Seam.NotPorted("DialogueBeats__dialogue_exists");

    public static DialogueBeat? New(CompilerModule cm, ParseNode? PN) =>
        throw Seam.NotPorted("DialogueBeats__new");

    public static void WriteDbc(CompilerModule cm, TextStream? OUT, int c) =>
        throw Seam.NotPorted("DialogueBeats__write_dbc");

    public static void NonUniqueInstanceProblem(CompilerModule cm, Instance? I, Kind? K) =>
        throw Seam.NotPorted("DialogueBeats__non_unique_instance_problem");

    public static void MakeTiedScene(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("DialogueBeats__make_tied_scene");

    public static void DecideCueSequencing(CompilerModule cm) =>
        throw Seam.NotPorted("DialogueBeats__decide_cue_sequencing");

    public static void ParseBeatList(CompilerModule cm, int c, DialogueBeat? db, ParseNode? AL, ref int iac) =>
        throw Seam.NotPorted("DialogueBeats__parse_beat_list");

    public static void ParseRequiredSpeakerList(CompilerModule cm, DialogueBeat? db, ParseNode? AL) =>
        throw Seam.NotPorted("DialogueBeats__parse_required_speaker_list");

    public static ParseNode? ParseBeatName(CompilerModule cm, Wording CW) =>
        throw Seam.NotPorted("DialogueBeats__parse_beat_name");

    public static void DecideCueTopics(CompilerModule cm) =>
        throw Seam.NotPorted("DialogueBeats__decide_cue_topics");

    public static void ParseTopic(CompilerModule cm, List<object>? aboutList, ParseNode? AL, uint nt) =>
        throw Seam.NotPorted("DialogueBeats__parse_topic");

    public static void ParseProperty(CompilerModule cm, DialogueBeat? db, ParseNode? AL) =>
        throw Seam.NotPorted("DialogueBeats__parse_property");

    public static void ApplyProperty(CompilerModule cm, DialogueBeat? db, Property? prn) =>
        throw Seam.NotPorted("DialogueBeats__apply_property");

    public static void ApplyPropertyValue(CompilerModule cm, DialogueBeat? db, ParseNode? val) =>
        throw Seam.NotPorted("DialogueBeats__apply_property_value");

    public static void MakeFullyRecurring(CompilerModule cm, DialogueBeat? db) =>
        throw Seam.NotPorted("DialogueBeats__make_fully_recurring");

    public static void MakeFullyRecurringR(CompilerModule cm, DialogueNode? node) =>
        throw Seam.NotPorted("DialogueBeats__make_fully_recurring_r");
}
