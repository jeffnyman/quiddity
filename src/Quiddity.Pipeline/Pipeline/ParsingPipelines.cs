// Ported from Inform 7, inter/pipeline-module: Chapter 2/Parsing Pipelines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Final;
using Quiddity.Foundation;
using Quiddity.Index;

namespace Quiddity.Pipeline;

/// <summary>
/// A pipeline (upstream's <c>inter_pipeline</c>): a list of steps, with the variables
/// used in parsing it and the ephemeral storage used while it runs.
/// </summary>
public sealed class InterPipeline
{
    public required PipelineModule Module { get; init; }
    public List<PipelineStep> Steps { get; } = [];
    public required Dict Variables { get; init; }

    /// <summary>True if a syntax error occurred when parsing this.</summary>
    public bool Erroneous { get; set; }

    /// <summary>Temporary storage when running.</summary>
    public PipelineEphemera Ephemera { get; } = new();

    /// <summary>Where the supervisor module looks for pipelines named in it (used when parsing only).</summary>
    public object? SearchList { get; init; }

    public Pathname? Local { get; init; }
    public int RunDepth { get; set; }
}

/// <summary>
/// A step of a pipeline (upstream's <c>pipeline_step</c>): a choice of stage, with its
/// arguments.
/// </summary>
public sealed class PipelineStep
{
    public required InterPipeline Pipeline { get; init; }
    public PipelineStage? StepStage { get; set; }
    public TextStream? StepArgument { get; set; }
    public CodeGenerator? GeneratorArgument { get; set; }
    public bool TakeGeneratorArgumentFromVM { get; set; }
    public TextStream? PackageUrlArgument { get; set; }
    public int TreeArgument { get; set; }

    /// <summary>Temporary storage when running.</summary>
    public PipelineStepEphemera Ephemera { get; } = new();
}

/// <summary>
/// A stage (upstream's <c>pipeline_stage</c>): something a step can do. The set of
/// stages is fixed, and they are created in upstream's order, which is observable.
/// </summary>
public sealed class PipelineStage : Allocated
{
    public TextStream StageName { get; internal set; } = null!;

    /// <summary>
    /// The function carrying the stage out. It returns false to stop the pipeline
    /// (upstream's <c>execute</c>).
    /// </summary>
    public Func<PipelineStep, bool> Execute { get; internal set; } = null!;

    /// <summary>One of the <c>*StageArg</c> values in <see cref="ParsingPipelines"/>.</summary>
    public int StageArg { get; internal set; }

    public bool TakesTree { get; internal set; }
}

/// <summary>Parsing pipelines from text (upstream's <c>ParsingPipelines::</c>).</summary>
public static class ParsingPipelines
{
    public const int NoStageArg = 1;
    public const int GeneralStageArg = 2;
    public const int FileStageArg = 3;
    public const int TextOutStageArg = 4;
    public const int OptionalTextOutStageArg = 5;
    public const int ExtFileStageArg = 6;
    public const int ExtTextOutStageArg = 7;
    public const int KitStageArg = 8;

    public static InterPipeline NewPipeline(PipelineModule m, Dict D, object? L, Pathname? local)
    {
        var S = new InterPipeline { Module = m, Variables = D, SearchList = L, Local = local };
        RunningPipelines.CleanPipeline(S);
        return S;
    }

    public static PipelineStep NewStep(InterPipeline pipeline)
    {
        var step = new PipelineStep { Pipeline = pipeline };
        RunningPipelines.CleanStep(step);
        return step;
    }

    /// <summary>
    /// Creates a stage (upstream's <c>ParsingPipelines::new_stage</c>). Stage-creation
    /// functions call this, in the order of <see cref="ParseStage"/>.
    /// </summary>
    public static PipelineStage NewStage(PipelineModule m, string name, Func<PipelineStep, bool> X, int arg, bool tr)
    {
        var stage = m.Foundation.Memory.Create<PipelineStage>();
        stage.StageName = Str.NewFromWideString(name);
        stage.Execute = X;
        stage.StageArg = arg;
        stage.TakesTree = tr;
        m.Stages.Add(stage);
        return stage;
    }

    public static bool WillReadAFile(PipelineStep step) =>
        step.StepStage!.StageArg is FileStageArg or ExtFileStageArg;

    public static bool WillWriteAFile(PipelineStep step) =>
        step.StepStage!.StageArg is TextOutStageArg or OptionalTextOutStageArg or ExtTextOutStageArg;

    // ------------------------------------------------------------------------
    // Parsing

    public static InterPipeline? FromFile(PipelineModule m, Filename F, Dict D, object? searchList)
    {
        var S = NewPipeline(m, D, searchList, Filenames.Up(F));
        TextFiles.Read(m.Foundation, F, false, "can't open inter pipeline file", true, ScanLine, null, S);
        if (S.Erroneous) return null;
        return S;
    }

    private static void ScanLine(TextStream line, TextFilePosition tfp, InterPipeline S) => ParseLine(S, line, tfp);

    public static InterPipeline? FromText(PipelineModule m, TextStream? instructions, Dict D)
    {
        var S = NewPipeline(m, D, null, null);
        ParseLine(S, instructions, null);
        if (S.Erroneous) return null;
        return S;
    }

    /// <summary>Breaks a line of description into instructions, divided by commas.</summary>
    public static void ParseLine(InterPipeline pipeline, TextStream? instructions, TextFilePosition? tfp)
    {
        var T = Str.New();
        for (var i = 0; i < Str.Len(instructions); i++)
        {
            var c = Str.GetAt(instructions, i);
            Streams.PutC(Characters.IsBabelWhitespace(c) ? ' ' : c, T);
        }
        var mr = new MatchResults();
        while (Regexp.Match(mr, T, " *(%c+?) *,+ *(%c*?) *"))
        {
            ParseInstruction(pipeline, mr.Exp[0], tfp);
            Str.Copy(T, mr.Exp[1]);
        }
        if (Regexp.Match(mr, T, " *(%c+?) *"))
            ParseInstruction(pipeline, mr.Exp[0], tfp);
    }

    /// <summary>
    /// Parses an instruction: a comment (beginning <c>!</c>), <c>run pipeline X</c>, or
    /// a step.
    /// </summary>
    public static void ParseInstruction(InterPipeline pipeline, TextStream? T, TextFilePosition? tfp)
    {
        var m = pipeline.Module;
        var mr = new MatchResults();
        if (Regexp.Match(mr, T, "!%c*"))
        {
        }
        else if (Regexp.Match(mr, T, "run pipeline (%c*)"))
        {
            Filename? F = null;
            if (m.FilenameOfPipeline is { } find) F = find(mr.Exp[0], pipeline.SearchList);
            if (F is null)
            {
                var leafname = Str.New();
                m.Foundation.WriteTo(leafname, "%S.interpipeline", mr.Exp[0]);
                F = Filenames.In(pipeline.Local, leafname);
            }
            // Upstream's test for F being null here can never succeed.
            if (pipeline.RunDepth++ > 100)
            {
                PipelineErrors.SyntaxWith(m, tfp, T, "pipeline seems to have become circular: '%S'", mr.Exp[0]);
                pipeline.Erroneous = true;
            }
            else
            {
                TextFiles.Read(m.Foundation, F, false, "can't open inter pipeline file", true, ScanLine, null, pipeline);
            }
            pipeline.RunDepth--;
        }
        else
        {
            var ST = ParseStep(pipeline, T, tfp);
            if (ST is not null) pipeline.Steps.Add(ST);
            else pipeline.Erroneous = true;
        }
    }

    /// <summary>Turns the textual description <paramref name="S"/> of a step into a step.</summary>
    public static PipelineStep? ParseStep(InterPipeline pipeline, TextStream? S, TextFilePosition? tfp)
    {
        var m = pipeline.Module;
        var D = pipeline.Variables;
        var step = NewStep(pipeline);
        var syntax = Str.Duplicate(S);
        var mr = new MatchResults();

        var allowUnknown = Regexp.Match(mr, S, "optionally-%c+");

        var leftArrowUsed = false;
        if (Regexp.Match(mr, S, "(%c+?) *<- *(%c*)"))
        {
            // Left arrow notation
            if (Str.Len(mr.Exp[1]) > 0)
            {
                step.StepArgument = TextArg(m, mr.Exp[1], D, tfp, syntax, allowUnknown);
                if (step.StepArgument is null) return null;
            }
            else
            {
                PipelineErrors.Syntax(m, tfp, syntax, "no source to right of arrow");
                return null;
            }
            Str.Copy(S, mr.Exp[0]);
            leftArrowUsed = true;
        }
        else if (Regexp.Match(mr, S, "(%c+?) (%C+) *-> *(%c*)"))
        {
            // Right arrow notation with generator
            var cgt = Generators.Find(m.Final!, mr.Exp[1]);
            if (cgt is null)
            {
                PipelineErrors.SyntaxWith(m, tfp, syntax, "no such code generation format as '%S'", mr.Exp[1]);
                return null;
            }
            step.GeneratorArgument = cgt;
            step.StepArgument = TextArg(m, mr.Exp[2], D, tfp, syntax, allowUnknown);
            if (step.StepArgument is null) return null;
            Str.Copy(S, mr.Exp[0]);
        }
        else if (Regexp.Match(mr, S, "(%c+?) *-> *(%c*)"))
        {
            // Right arrow notation without generator
            step.GeneratorArgument = null;
            step.TakeGeneratorArgumentFromVM = true;
            step.StepArgument = TextArg(m, mr.Exp[1], D, tfp, syntax, allowUnknown);
            if (step.StepArgument is null) return null;
            Str.Copy(S, mr.Exp[0]);
        }

        if (Regexp.Match(mr, S, "(%C+?) (%d)"))
        {
            // Tree number as argument
            step.TreeArgument = Str.Atoi(mr.Exp[1], 0);
            Str.Copy(S, mr.Exp[0]);
        }
        else if (Regexp.Match(mr, S, "(%C+?) (%d):(%c*)"))
        {
            // Tree number and package as arguments
            step.TreeArgument = Str.Atoi(mr.Exp[1], 0);
            if (Str.Len(mr.Exp[2]) > 0)
            {
                step.PackageUrlArgument = TextArg(m, mr.Exp[2], D, tfp, syntax, allowUnknown);
                if (step.PackageUrlArgument is null) return null;
            }
            Str.Copy(S, mr.Exp[0]);
        }
        else if (Regexp.Match(mr, S, "(%C+?) (%c+)"))
        {
            // Package as argument
            step.PackageUrlArgument = TextArg(m, mr.Exp[1], D, tfp, syntax, allowUnknown);
            if (step.PackageUrlArgument is null) return null;
            Str.Copy(S, mr.Exp[0]);
        }

        step.StepStage = ParseStage(m, S);

        // Make consistency checks
        if (step.StepStage is null)
        {
            PipelineErrors.SyntaxWith(m, tfp, syntax, "no such stage as '%S'", S);
            return null;
        }
        if (step.StepStage.TakesTree)
        {
            if (!leftArrowUsed)
            {
                PipelineErrors.Syntax(m, tfp, syntax, "this stage should take a left arrow and a source");
                return null;
            }
        }
        else if (leftArrowUsed)
        {
            PipelineErrors.Syntax(m, tfp, syntax, "this stage should not take a left arrow and a source");
            return null;
        }
        return step;
    }

    /// <summary>
    /// A textual argument: one beginning with an asterisk is the value of that
    /// variable, which must exist unless <paramref name="allowUnknown"/> is set (and
    /// then an empty text results). As upstream, a missing variable is reported but
    /// the argument is then its own name.
    /// </summary>
    public static TextStream? TextArg(PipelineModule m, TextStream? from, Dict D, TextFilePosition? tfp,
        TextStream? syntax, bool allowUnknown)
    {
        if (Str.GetFirstChar(from) == '*')
        {
            var find = Dictionaries.GetText(D, from);
            if (find is not null) return Str.Duplicate(find);
            if (!allowUnknown)
                PipelineErrors.SyntaxWith(m, tfp, syntax, "no such pipeline variable as '%S'", from);
            else
                return Str.Literal("");
        }
        return Str.Duplicate(from);
    }

    // ------------------------------------------------------------------------
    // Stages

    /// <summary>
    /// Finds a stage by name, first creating all the stages (in upstream's order,
    /// which is observable) if that has not yet been done.
    /// </summary>
    public static PipelineStage? ParseStage(PipelineModule m, TextStream? from)
    {
        if (!m.StagesMade)
        {
            m.StagesMade = true;
            SimpleStages.CreatePipelineStages(m);
            CodeGen.CreatePipelineStage(m);
            Pipeline.NewStage.CreatePipelineStage(m);
            LoadBinaryKitsStage.CreatePipelineStage(m);
            CompileSplatsStage.CreatePipelineStage(m);
            DetectIndirectCallsStage.CreatePipelineStage(m);
            EliminateRedundantMatterStage.CreatePipelineStage(m);
            ShortenWiringStage.CreatePipelineStage(m);
            EliminateRedundantLabelsStage.CreatePipelineStage(m);
            EliminateRedundantOperationsStage.CreatePipelineStage(m);
            MakeSynopticModuleStage.CreatePipelineStage(m);
            ParsingStages.CreatePipelineStage(m);
            ResolveConditionalsStage.CreatePipelineStage(m);
            ReconcileVerbsStage.CreatePipelineStage(m);
            MakeIdentifiersUniqueStage.CreatePipelineStage(m);
            IndexStage.CreatePipelineStage(m);
        }
        foreach (var stage in m.Foundation.Memory.LoopOver<PipelineStage>())
            if (Str.Eq(from, stage.StageName))
                return stage;
        return null;
    }

    // ------------------------------------------------------------------------
    // Variables

    /// <summary>
    /// A new dictionary of pipeline variables, with <c>*out</c> set to
    /// <paramref name="leafname"/> (if given) and <c>*log</c> to itself.
    /// </summary>
    public static Dict BasicDictionary(TextStream? leafname)
    {
        var D = Dictionaries.New(16, true);
        if (Str.Len(leafname) > 0) Str.Copy(Dictionaries.CreateText(D, Str.Literal("*out")), leafname);
        Str.Copy(Dictionaries.CreateText(D, Str.Literal("*log")), Str.Literal("*log"));
        return D;
    }

    // ------------------------------------------------------------------------
    // Back to text

    public static void WriteStep(FoundationModule f, TextStream? OUT, PipelineStep step)
    {
        f.WriteTo(OUT, "%S", step.StepStage!.StageName);
        if (step.StepStage.StageArg != NoStageArg)
        {
            if (step.TreeArgument > 0)
            {
                f.WriteTo(OUT, " %d", step.TreeArgument);
                if (Str.Len(step.PackageUrlArgument) > 0)
                    f.WriteTo(OUT, ":%S", step.PackageUrlArgument);
            }
            else if (Str.Len(step.PackageUrlArgument) > 0)
            {
                f.WriteTo(OUT, " %S", step.PackageUrlArgument);
            }
            if (step.StepStage.TakesTree)
                f.WriteTo(OUT, " <- %S", step.StepArgument);
            if (step.GeneratorArgument is not null)
                f.WriteTo(OUT, " %S -> %S", step.GeneratorArgument.GeneratorName, step.StepArgument);
        }
    }
}
