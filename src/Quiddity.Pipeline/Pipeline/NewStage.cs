// Ported from Inform 7, inter/pipeline-module: Chapter 2/New Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;

namespace Quiddity.Pipeline;

/// <summary>
/// The <c>new</c> stage, which equips an empty tree with the absolute basics (upstream's
/// <c>NewStage::</c>).
/// </summary>
public static class NewStage
{
    public static void CreatePipelineStage(PipelineModule m) =>
        ParsingPipelines.NewStage(m, "new", Run, ParsingPipelines.NoStageArg, false);

    public static bool Run(PipelineStep step)
    {
        var I = step.Ephemera.Tree!;
        LargeScale.BeginNewTree(I);
        LargeScale.MakeArchitecturalDefinitions(I, step.Pipeline.Module.GetArchitecture());
        return true;
    }
}
