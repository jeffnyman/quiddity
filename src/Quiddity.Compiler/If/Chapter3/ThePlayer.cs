// Ported from Inform 7, if module: Chapter 3/The Player.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public NonlocalVariable? PlayerVar; // player_VAR
    public NonlocalVariable? TimeOfDayVar; // time_of_day_VAR
    public Instance? StartRoom; // start_room
    public Instance? StartObject; // start_object
    public Instance? PlayerCharacterObject; // player_character_object
    public Instance? IYourself; // I_yourself
}

public sealed partial class IFNonterminals
{
    private int NotablePlayerVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_player_variables_NTMC");

    private int NotablePlayerInstancesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_player_instances_NTMC");

    private int ImplicitPlayerRelationshipC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("implicit_player_relationship_NTMC");
}

public static partial class Player
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Player__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("Player__production_line");

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("Player__new_variable_notify");

    public static int NewInstanceNotify(CompilerModule cm, Instance? inst) =>
        throw Seam.NotPorted("Player__new_instance_notify");

    public static Instance? GetStartRoom(CompilerModule cm) =>
        throw Seam.NotPorted("Player__get_start_room");

    public static int VariableSetWarning(CompilerModule cm, NonlocalVariable? nlv, ParseNode? val) =>
        throw Seam.NotPorted("Player__variable_set_warning");

    public static int DetectBodysnatching(CompilerModule cm, InferenceSubject? body, ref int snatcher, ref InferenceSubject? counterpart) =>
        throw Seam.NotPorted("Player__detect_bodysnatching");

    public static int IrregularGenitive(CompilerModule cm, InferenceSubject? owner, TextStream? genitive, ref int propriety) =>
        throw Seam.NotPorted("Player__irregular_genitive");

    public static int RefineImplicitNoun(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Player__refine_implicit_noun");

    public static int CompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Player__complete_model");
}
