// Ported from Inform 7, core module: Chapter 1/Progress Percentages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public int ShowProgressIndicator = 1; // show_progress_indicator
    public int LastProgressPc = -100; // last_progress_pc
    public int[] ProgressStageFrom = [0, 5, 15, 20, 40, 100]; // progress_stage_from
    public string?[] ProgressStageName = ["Reading text", "Analysing sentences", "Drawing inferences", "Binding rulebooks", "Generating code"]; // progress_stage_name
}

public static partial class ProgressBar
{
    public static void EnableOrDisable(CompilerModule cm, int which) =>
        throw Seam.NotPorted("ProgressBar__enable_or_disable");

    public static void Update(CompilerModule cm, int stage, double proportion) =>
        throw Seam.NotPorted("ProgressBar__update");

    public static void FinalStateOfProgressBar(CompilerModule cm) =>
        throw Seam.NotPorted("ProgressBar__final_state_of_progress_bar");

    public static TextStream? BeginOutcome(CompilerModule cm) =>
        throw Seam.NotPorted("ProgressBar__begin_outcome");

    public static void EndOutcome(CompilerModule cm) =>
        throw Seam.NotPorted("ProgressBar__end_outcome");
}
