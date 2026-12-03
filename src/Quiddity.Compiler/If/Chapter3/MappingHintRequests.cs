// Ported from Inform 7, if module: Chapter 3/Mapping Hint Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>mapping_hint</c>.</summary>
public sealed class MappingHint : Allocated
{
    public Instance? From;
    public Instance? To;
    public Instance? Dir;
    public Instance? AsDir;
    public WideText Name;
    public int ScopeLevel;
    public Instance? ScopeI;
    public int IsInteger;
    public WideText PutString;
    public int PutInteger;
    public WideText Annotation;
    public int PointSize;
    public WideText Font;
    public WideText Colour;
    public int AtOffset;
    public Instance? OffsetFrom;
}

public sealed partial class IFModule
{
    public const int TraverseForMap1Smft = 6; // TRAVERSE_FOR_MAP1_SMFT
    public const int NoImw = 0; // NO_IMW
    public const int EpsfileImw = 1; // EPSFILE_IMW
    public const int MappedAsImw = 2; // MAPPED_AS_IMW
    public const int MappedImw = 3; // MAPPED_IMW
    public const int SettingImw = 4; // SETTING_IMW
    public const int RubricImw = 5; // RUBRIC_IMW
    public const int RubricSize = 1; // RUBRIC_SIZE
    public const int RubricFont = 2; // RUBRIC_FONT
    public const int RubricColour = 3; // RUBRIC_COLOUR
    public const int RubricOffset = 4; // RUBRIC_OFFSET
    public const int RubricPosition = 5; // RUBRIC_POSITION
    public const int FirstRoomMapScope = 1; // FIRST_ROOM_MAP_SCOPE
    public const int LevelMapScope = 2; // LEVEL_MAP_SCOPE
    public const int KindMapScope = 3; // KIND_MAP_SCOPE
    public const int InstanceMapScope = 4; // INSTANCE_MAP_SCOPE
    public const int EntireMapScope = 5; // ENTIRE_MAP_SCOPE
    public const int ErroneousOffsetValue = 100000000; // ERRONEOUS_OFFSET_VALUE

    public ParseNode? IndexMapWithP; // index_map_with_p
}

public sealed partial class IFNonterminals
{
    private int DirectionNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("direction_name_NTMC");

    private int IndexMapSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("index_map_sentence_subject_NTMC");

    private int MapPositioningC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("map_positioning_NTMC");

    private int MapSettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("map_setting_NTMC");

    private int MapSettingScopeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("map_setting_scope_NTMC");

    private int MapSettingScopeUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("map_setting_scope_unarticled_NTMC");

    private int MapParameterR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("map_parameter_NTMR");

    private int MapSettingValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("map_setting_value_NTMC");

    private int MapSettingBooleanC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("map_setting_boolean_NTMC");

    private int MapOffsetR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("map_offset_NTMR");

    private int MapRubricC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("map_rubric_NTMC");
}

public static partial class MappingHints
{
    public static void TraverseForMapParameters(CompilerModule cm) =>
        throw Seam.NotPorted("MappingHints__traverse_for_map_parameters");

    public static void LookForMapParameters(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("MappingHints__look_for_map_parameters");

    public static int IndexMapWithSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("MappingHints__index_map_with_SMF");

    public static int Setting(CompilerModule cm, int N) =>
        throw Seam.NotPorted("MappingHints__setting");

    public static void NewMapHintSentence(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("MappingHints__new_map_hint_sentence");

    public static MappingHint? NewHint(CompilerModule cm) =>
        throw Seam.NotPorted("MappingHints__new_hint");

    public static void MapDirectionAsIf(CompilerModule cm, Instance? I, Instance? I2) =>
        throw Seam.NotPorted("MappingHints__map_direction_as_if");

    public static void MapNextTo(CompilerModule cm, Instance? I, Instance? exit, Instance? I2) =>
        throw Seam.NotPorted("MappingHints__map_next_to");

    public static int ObjInRegion(CompilerModule cm, Instance? I, Instance? reg) =>
        throw Seam.NotPorted("MappingHints__obj_in_region");

    public static void PutMp(CompilerModule cm, WideText name, int scopeLevel, Instance? scopeI, Kind? scopeK, WideText putString, int putInteger) =>
        throw Seam.NotPorted("MappingHints__put_mp");

    public static void MakeRubric(CompilerModule cm, WideText annotation, int pointSize, WideText font, WideText colour, int atOffset, Instance? offsetFrom) =>
        throw Seam.NotPorted("MappingHints__make_rubric");

    public static int ParseEpsMapOffset(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("MappingHints__parse_eps_map_offset");
}
