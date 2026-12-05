// Ported from Inform 7, inter/pipeline-module: Chapter 2/Read, Move, Stop Stages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>The stages <c>stop</c>, <c>read</c> and <c>move</c> (upstream's <c>SimpleStages::</c>).</summary>
public static class SimpleStages
{
    public static void CreatePipelineStages(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "stop", RunStopStage, ParsingPipelines.NoStageArg, false);
        ParsingPipelines.NewStage(m, "read", RunReadStage, ParsingPipelines.FileStageArg, true);
        ParsingPipelines.NewStage(m, "move", RunMoveStage, ParsingPipelines.GeneralStageArg, true);
    }

    public static bool RunReadStage(PipelineStep step)
    {
        var F = step.Ephemera.ParsedFilename!;
        if (BinaryInter.TestFile(step.Pipeline.Module.Foundation, F)) BinaryInter.Read(step.Ephemera.Tree!, F);
        else TextualInter.Read(step.Ephemera.Tree!, F);
        return true;
    }

    public static bool RunMoveStage(PipelineStep step)
    {
        var m = step.Pipeline.Module;
        var mr = new MatchResults();
        InterPackage? pack;
        if (Regexp.Match(mr, step.StepArgument, "(%d):(%c+)"))
        {
            var fromRep = Str.Atoi(mr.Exp[0], 0);
            if (step.Ephemera.Pipeline!.Ephemera.Trees[fromRep] is null)
            {
                PipelineErrors.ErrorWith(m, step, "there is no Inter tree in slot %S", mr.Exp[0]);
                return false;
            }
            pack = InterPackage.FromUrl(step.Ephemera.Pipeline.Ephemera.Trees[fromRep]!, mr.Exp[1]);
            if (pack is null)
            {
                PipelineErrors.ErrorWith(m, step, "that tree has no such package as '%S'", mr.Exp[1]);
                return false;
            }
        }
        else
        {
            PipelineErrors.ErrorWith(m, step, "destination should take the form 'N:URL', not '%S'", mr.Exp[1]);
            return false;
        }
        Transmigration.Move(pack, LargeScale.MainPackage(step.Ephemera.Tree)!, false);
        return true;
    }

    /// <summary>The <c>stop</c> stage always returns false, stopping the pipeline.</summary>
    public static bool RunStopStage(PipelineStep step) => false;
}
