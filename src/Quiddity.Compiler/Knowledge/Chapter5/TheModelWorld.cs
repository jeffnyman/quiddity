// Ported from Inform 7, knowledge module: Chapter 5/The Model World.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public const int WorldStageI = 1; // WORLD_STAGE_I
    public const int WorldStageIi = 2; // WORLD_STAGE_II
    public const int WorldStageIii = 3; // WORLD_STAGE_III
    public const int WorldStageIv = 4; // WORLD_STAGE_IV
    public const int WorldStageV = 5; // WORLD_STAGE_V

    public int CurrentModelWorldStage; // current_model_world_stage
}

public static partial class World
{
    public static void AskPluginsAtStage(CompilerModule cm, int S) =>
        throw Seam.NotPorted("World__ask_plugins_at_stage");

    public static int CurrentBuildingStage(CompilerModule cm) =>
        throw Seam.NotPorted("World__current_building_stage");

    public static void DeduceObjectInstanceKinds(CompilerModule cm) =>
        throw Seam.NotPorted("World__deduce_object_instance_kinds");

    public static void StagesIIAndIII(CompilerModule cm) =>
        throw Seam.NotPorted("World__stages_II_and_III");

    public static void StageIV(CompilerModule cm) =>
        throw Seam.NotPorted("World__stage_IV");

    public static void StageV(CompilerModule cm) =>
        throw Seam.NotPorted("World__stage_V");
}
