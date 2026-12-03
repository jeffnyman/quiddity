// Ported from Inform 7, if module: Chapter 3/Scenes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>scene_end</c>.</summary>
public sealed class SceneEnd : Allocated
{
    public Wording EndNames;
    public Rulebook? EndRulebook;
    public DialogueBeat? AsBeat;
    public ParseNode? AnchorCondition;
    public SceneConnector? AnchorConnectors;
    public ParseNode? AnchorConditionSet;
}

/// <summary>Upstream's <c>scene</c>.</summary>
public sealed class Scene : Allocated
{
    public Instance? AsInstance;
    public int OnceOnly;
    public int StartOfPlay;
    public int Marker;
    public int NoEnds;
    public SceneEnd[] Ends = CArrays.New<SceneEnd>(32);
    public int Indexed;
}

/// <summary>Upstream's <c>scene_connector</c>.</summary>
public sealed class SceneConnector
{
    public Scene? ConnectTo;
    public int End;
    public SceneConnector? Next;
    public ParseNode? WhereSaid;
}

/// <summary>Upstream's <c>scenes_rcd_data</c>.</summary>
public sealed class ScenesRcdData : Allocated
{
    public ParseNode? DuringScene;
}

public sealed partial class IFModule
{
    public const int ConstantSceneAnnot = 121; // constant_scene_ANNOT

    public Kind? KScene; // K_scene
    public Property? PRecurring; // P_recurring
    public Scene? ScEntireGame; // SC_entire_game
    public Scene? SceneEndOfWhichParsed; // scene_end_of_which_parsed
}

public sealed partial class IFNonterminals
{
    private int NotableScenePropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_scene_properties_NTMC");

    private int NotableScenesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_scenes_NTMC");

    private int SceneEndsSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("scene_ends_sentence_subject_NTMC");

    private int SceneEndsSentenceAdverbC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("scene_ends_sentence_adverb_NTMC");

    private int SceneEndsSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("scene_ends_sentence_object_NTMC");

    private int SceneNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("scene_name_NTMC");

    private int SceneNameUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("scene_name_unarticled_NTMC");

    private int SceneEndNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("scene_end_name_NTMR");

    private int SceneEndNameCreatingR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("scene_end_name_creating_NTMR");

    private int SSceneDescriptionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_scene_description_NTMC");
}

public static partial class Scenes
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Scenes__start");

    public static void DeclareAnnotations(CompilerModule cm) =>
        throw Seam.NotPorted("Scenes__declare_annotations");

    public static void WriteConstantSceneANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("Scenes__write_constant_scene_ANNOT");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("Scenes__new_base_kind_notify");

    public static ParseNode? RvalueFromScene(CompilerModule cm, Scene? val) =>
        throw Seam.NotPorted("Scenes__rvalue_from_scene");

    public static Scene? RvalueToScene(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Scenes__rvalue_to_scene");

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv) =>
        throw Seam.NotPorted("Scenes__compare_CONSTANT");

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Scenes__new_named_instance_notify");

    public static int NewPropertyNotify(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Scenes__new_property_notify");

    public static Wording GetName(CompilerModule cm, Scene? sc) =>
        throw Seam.NotPorted("Scenes__get_name");

    public static Instance? GetInstance(CompilerModule cm, Scene? sc) =>
        throw Seam.NotPorted("Scenes__get_instance");

    public static void NewScene(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Scenes__new_scene");

    public static Scene? FromNamedConstant(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Scenes__from_named_constant");

    public static int IsEntireGame(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Scenes__is_entire_game");

    public static int ParseSceneEndName(CompilerModule cm, Scene? sc, Wording EW, int create) =>
        throw Seam.NotPorted("Scenes__parse_scene_end_name");

    public static void SetBeat(CompilerModule cm, Scene? sc, DialogueBeat? db) =>
        throw Seam.NotPorted("Scenes__set_beat");

    public static void NewSceneRulebook(CompilerModule cm, Scene? sc, int end) =>
        throw Seam.NotPorted("Scenes__new_scene_rulebook");

    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("Scenes__make_special_meanings");

    public static int BeginsWhenSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Scenes__begins_when_SMF");

    public static int EndsWhenSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Scenes__ends_when_SMF");

    public static void NewSceneAnchor(CompilerModule cm, ParseNode? p, int phase, int givenEnd) =>
        throw Seam.NotPorted("Scenes__new_scene_anchor");

    public static ScenesRcdData? NewRcdData(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("Scenes__new_rcd_data");

    public static int NewRcd(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("Scenes__new_rcd");

    public static void SetRcdSpec(CompilerModule cm, IdRuntimeContextData? idrcd, ParseNode? toMatch) =>
        throw Seam.NotPorted("Scenes__set_rcd_spec");

    public static ParseNode? GetRcdSpec(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("Scenes__get_rcd_spec");

    public static Scene? RcdScene(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("Scenes__rcd_scene");

    public static Wording DuringWording(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("Scenes__during_wording");
}
