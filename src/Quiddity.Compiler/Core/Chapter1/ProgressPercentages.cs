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

    /// <summary>Quiddity's own: the percentage last given to <see cref="CompilerModule.ProgressReported"/>.</summary>
    public int LastReportedPc = -1;
}

public static partial class ProgressBar
{
    public static void EnableOrDisable(CompilerModule cm, int which) => cm.Core.ShowProgressIndicator = which;

    public static void Update(CompilerModule cm, int stage, double proportion)
    {
        var core = cm.Core;
        int r1 = core.ProgressStageFrom[stage], r2 = core.ProgressStageFrom[stage + 1];
        // Upstream's proportion is a C float.
        var pc = r1 + (int)((float)proportion * (r2 - r1));
        cm.Foundation.ThrowIfCancelled();
        Report(cm, pc, core.ProgressStageName[stage]!);
        if (core.ShowProgressIndicator == 0) return;
        if (pc - core.LastProgressPc < 3) return;
        cm.Foundation.WriteTo(cm.Foundation.StdErr, "++ %d%% (%s)\n", pc, core.ProgressStageName[stage]);
        Streams.Flush(cm.Foundation.StdErr);
        core.LastProgressPc = pc;
    }

    /// <summary>Quiddity's own: tells <see cref="CompilerModule.ProgressReported"/> of a change of percentage.</summary>
    private static void Report(CompilerModule cm, int pc, string stage)
    {
        if (cm.ProgressReported is null || pc == cm.Core.LastReportedPc) return;
        cm.Core.LastReportedPc = pc;
        cm.ProgressReported(pc, stage);
    }

    public static void FinalStateOfProgressBar(CompilerModule cm)
    {
        Report(cm, 100, "Finishing work");
        if (cm.Core.ShowProgressIndicator != 0)
        {
            cm.Foundation.WriteTo(cm.Foundation.StdErr, "++ 100%% (Finishing work)\n");
            Streams.Flush(cm.Foundation.StdErr);
        }
    }

    public static TextStream? BeginOutcome(CompilerModule cm)
    {
        if (cm.Core.ShowProgressIndicator == 0) return null;
        cm.Foundation.WriteTo(cm.Foundation.StdErr, "++ Ended: ");
        return cm.Foundation.StdErr;
    }

    public static void EndOutcome(CompilerModule cm)
    {
        if (cm.Core.ShowProgressIndicator == 0) return;
        cm.Foundation.WriteTo(cm.Foundation.StdErr, "\n");
        Streams.Flush(cm.Foundation.StdErr);
    }
}
