// Ported from Inform 7, if module: Chapter 3/The Map.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>direction_inference_data</c>.</summary>
public sealed class DirectionInferenceData : Allocated
{
    public InferenceSubject? To;
    public InferenceSubject? Dir;
}

/// <summary>Upstream's <c>map_data</c>.</summary>
public sealed class MapData : Allocated
{
    public Instance? MapConnectionA;
    public Instance? MapConnectionB;
    public Instance? MapDirectionA;
    public Instance? MapDirectionB;
    public int DirectionIndex;
    public InterName? DirectionIname;
    public BinaryPredicate? DirectionRelation;
    public Instance?[] Exits = new Instance?[100];
    public ParseNode?[] ExitsSetAt = new ParseNode?[100];
}

public sealed partial class IFModule
{
    public const int MaxWordsInDirection = 28; // MAX_WORDS_IN_DIRECTION

    public InferenceFamily? DirectionInf; // direction_inf
    public Kind? KDirection; // K_direction
    public Kind? KDoor; // K_door
    public Instance? IUp; // I_up
    public Instance? IDown; // I_down
    public Property? POtherSide; // P_other_side
    public Property? POpposite; // P_opposite
    public Property? PDoor; // P_door
    public Property? PDoorDir; // P_door_dir
    public Property? PDoorTo; // P_door_to
    public Property? PRoomIndex; // P_room_index
    public Property? PFoundIn; // P_found_in
    public ParseNode?[] DirectionsNoticed = new ParseNode?[100]; // directions_noticed
    public BinaryPredicate?[] DirectionRelationsNoticed = new BinaryPredicate?[100]; // direction_relations_noticed
    public int NoDirectionsNoticed; // no_directions_noticed
    public int RegisteredDirections; // registered_directions
    public int OnewayMapConnectionsOnly; // oneway_map_connections_only
}

public sealed partial class IFNonterminals
{
    private int NotableMapKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_map_kinds_NTMC");

    private int NotableMapDirectionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_map_directions_NTMC");

    private int NotableMapPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_map_properties_NTMC");

    private int NotableMapNounPhrasesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_map_noun_phrases_NTMC");
}

public static partial class Map
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Map__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("Map__production_line");

    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("Map__make_special_meanings");

    public static int NoDirections(CompilerModule cm) =>
        throw Seam.NotPorted("Map__no_directions");

    public static int LookForDirectionCreation(CompilerModule cm, ParseNode? pn) =>
        throw Seam.NotPorted("Map__look_for_direction_creation");

    public static void CreateInference(CompilerModule cm) =>
        throw Seam.NotPorted("Map__create_inference");

    public static Inference? NewDirectionInference(CompilerModule cm, InferenceSubject? infsFrom, InferenceSubject? infsTo, Instance? oDir) =>
        throw Seam.NotPorted("Map__new_direction_inference");

    public static void InferDirection(CompilerModule cm, InferenceSubject? infsFrom, InferenceSubject? infsTo, Instance? oDir) =>
        throw Seam.NotPorted("Map__infer_direction");

    public static void LogDirectionInf(CompilerModule cm, InferenceFamily? f, Inference? inf) =>
        throw Seam.NotPorted("Map__log_direction_inf");

    public static int CmpDirectionInf(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2) =>
        throw Seam.NotPorted("Map__cmp_direction_inf");

    public static void GetMapReferences(CompilerModule cm, Inference? i, ref InferenceSubject? infs1, ref InferenceSubject? infs2) =>
        throw Seam.NotPorted("Map__get_map_references");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("Map__new_base_kind_notify");

    public static int ObjectIsADirection(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Map__object_is_a_direction");

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super) =>
        throw Seam.NotPorted("Map__set_subkind_notify");

    public static int SubjectIsADirection(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Map__subject_is_a_direction");

    public static int InstanceIsADirection(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Map__instance_is_a_direction");

    public static int SubjectIsADoor(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Map__subject_is_a_door");

    public static int InstanceIsADoor(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Map__instance_is_a_door");

    public static int NumberOfDirections(CompilerModule cm) =>
        throw Seam.NotPorted("Map__number_of_directions");

    public static int SetKindNotify(CompilerModule cm, Instance? I, Kind? k) =>
        throw Seam.NotPorted("Map__set_kind_notify");

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Map__new_subject_notify");

    public static int NewPropertyNotify(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Map__new_property_notify");

    public static void SetFoundIn(CompilerModule cm, Instance? I, ParseNode? val) =>
        throw Seam.NotPorted("Map__set_found_in");

    public static Instance? GetValueOfOppositeProperty(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Map__get_value_of_opposite_property");

    public static void BuildExitsArray(CompilerModule cm) =>
        throw Seam.NotPorted("Map__build_exits_array");

    public static int InferenceDrawn(CompilerModule cm, Inference? I, InferenceSubject? subj) =>
        throw Seam.NotPorted("Map__inference_drawn");

    public static int ActOnSpecialNPs(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Map__act_on_special_NPs");

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Map__intervene_in_assertion");

    public static void EnterOneWayMode(CompilerModule cm) =>
        throw Seam.NotPorted("Map__enter_one_way_mode");

    public static void ExitOneWayMode(CompilerModule cm) =>
        throw Seam.NotPorted("Map__exit_one_way_mode");

    public static void Connect(CompilerModule cm, InferenceSubject? iFrom, InferenceSubject? iTo, InferenceSubject? iDir) =>
        throw Seam.NotPorted("Map__connect");

    public static void OnewayMapConnection(CompilerModule cm, Instance? goFrom, Instance? goTo, Instance? forwardsDir, int certaintyLevel) =>
        throw Seam.NotPorted("Map__oneway_map_connection");

    public static int CompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Map__complete_model");
}
