// Ported from Inform 7, if module: Chapter 3/Spatial Model.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>spatial_data</c>.</summary>
public sealed class SpatialData : Allocated
{
    public Instance? Progenitor;
    public ParseNode? ProgenitorSetAt;
    public int PartFlag;
    public int HereFlag;
    public Instance? ObjectTreeParent;
    public Instance? ObjectTreeChild;
    public Instance? ObjectTreeSibling;
    public Instance? IncorpTreeParent;
    public Instance? IncorpTreeChild;
    public Instance? IncorpTreeSibling;
    public int DefinitionDepth;
}

public sealed partial class IFModule
{
    public Kind? KRoom; // K_room
    public Kind? KThing; // K_thing
    public Kind? KContainer; // K_container
    public Kind? KSupporter; // K_supporter
    public Kind? KPerson; // K_person
    public Kind? KPlayersHoldall; // K_players_holdall
    public InferenceSubject? InfsRoom; // infs_room
    public InferenceSubject? InfsThing; // infs_thing
    public InferenceSubject? InfsSupporter; // infs_supporter
    public InferenceSubject? InfsPerson; // infs_person
    public Property? PInitialAppearance; // P_initial_appearance
    public Property? PWearable; // P_wearable
    public Property? PFixedInPlace; // P_fixed_in_place
    public Property? PComponentParent; // P_component_parent
    public Property? PComponentChild; // P_component_child
    public Property? PComponentSibling; // P_component_sibling
    public Property? PWorn; // P_worn
    public Property? PMarkAsRoom; // P_mark_as_room
    public Property? PMarkAsThing; // P_mark_as_thing
    public Property? PContainer; // P_container
    public Property? PSupporter; // P_supporter
    public Property? PMatchingKey; // P_matching_key
    public Instance? ImpliedStageRoom; // implied_Stage_room
    public Instance? BenchmarkRoom; // benchmark_room
}

public sealed partial class IFNonterminals
{
    private int NotableSpatialKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_spatial_kinds_NTMC");

    private int NotableSpatialPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_spatial_properties_NTMC");

    private int SpatialSpecifyingNounsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("spatial_specifying_nouns_NTMC");

    private int NotableSpatialNounPhrasesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_spatial_noun_phrases_NTMC");

    private int ImpliedRoomNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("implied_room_name_NTMC");
}

public static partial class Spatial
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__start");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("Spatial__new_base_kind_notify");

    public static int SetKindNotify(CompilerModule cm, Instance? I, Kind? k) =>
        throw Seam.NotPorted("Spatial__set_kind_notify");

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super) =>
        throw Seam.NotPorted("Spatial__set_subkind_notify");

    public static int ObjectIsARoom(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Spatial__object_is_a_room");

    public static void GetWorldSize(CompilerModule cm, ref int rooms, ref int things) =>
        throw Seam.NotPorted("Spatial__get_world_size");

    public static int CreateInferenceSubjects(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__create_inference_subjects");

    public static int NameToEarlyInfs(CompilerModule cm, Wording W, ref InferenceSubject? infs) =>
        throw Seam.NotPorted("Spatial__name_to_early_infs");

    public static int NewPropertyNotify(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Spatial__new_property_notify");

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Spatial__new_subject_notify");

    public static int DefaultAppearance(CompilerModule cm, InferenceSubject? infs, ParseNode? txt) =>
        throw Seam.NotPorted("Spatial__default_appearance");

    public static int ParseCompositeNQs(CompilerModule cm, ref Wording W, ref Wording DW, ref Quantifier? quant, ref Kind? someKind) =>
        throw Seam.NotPorted("Spatial__parse_composite_NQs");

    public static int ActOnSpecialNPs(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Spatial__act_on_special_NPs");

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Spatial__intervene_in_assertion");

    public static void InferPresenceHere(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Spatial__infer_presence_here");

    public static void InferPresenceNowhere(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Spatial__infer_presence_nowhere");

    public static int IFCompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Spatial__IF_complete_model");

    public static int SpatialStageI(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__spatial_stage_I");

    public static Instance? Progenitor(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Spatial__progenitor");

    public static ParseNode? ProgenitorSetAt(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Spatial__progenitor_set_at");

    public static void SetProgenitor(CompilerModule cm, Instance? of, Instance? to, Inference? reason) =>
        throw Seam.NotPorted("Spatial__set_progenitor");

    public static void VoidProgenitor(CompilerModule cm, Instance? of) =>
        throw Seam.NotPorted("Spatial__void_progenitor");

    public static int SpatialStageII(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__spatial_stage_II");

    public static void SeekRoom(CompilerModule cm, ParseNode? sent, ref object? vI) =>
        throw Seam.NotPorted("Spatial__seek_room");

    public static void LogObjectTree(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__log_object_tree");

    public static void LogObjectTreeRecursively(CompilerModule cm, Instance? I, int depth) =>
        throw Seam.NotPorted("Spatial__log_object_tree_recursively");

    public static void AdoptObject(CompilerModule cm, Instance? orphan, Instance? foster) =>
        throw Seam.NotPorted("Spatial__adopt_object");

    public static void PartObject(CompilerModule cm, Instance? orphan) =>
        throw Seam.NotPorted("Spatial__part_object");

    public static int Encloses(CompilerModule cm, Instance? I1, Instance? I2) =>
        throw Seam.NotPorted("Spatial__encloses");

    public static int SpatialStageIII(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__spatial_stage_III");

    public static void AddToObjectSequence(CompilerModule cm, Instance? I, int depth) =>
        throw Seam.NotPorted("Spatial__add_to_object_sequence");

    public static int GetDefinitionDepth(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Spatial__get_definition_depth");

    public static int SpatialStageIV(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__spatial_stage_IV");

    public static int SpatialStageV(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__spatial_stage_V");

    public static Instance? GetBenchmarkRoom(CompilerModule cm) =>
        throw Seam.NotPorted("Spatial__get_benchmark_room");
}
