// Ported from Inform 7, inter/pipeline-module: Chapter 2/Running Pipelines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Final;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// Temporary data meaningful only while a pipeline runs (upstream's
/// <c>pipeline_ephemera</c>), reinitialised at the start of each run.
/// </summary>
public sealed class PipelineEphemera
{
    public InterTree? MemoryRepository;
    public readonly InterTree?[] Trees = new InterTree?[10];
    public readonly InterPackage?[] AssimilationModules = new InterPackage?[10];
    public readonly List<TextStream>[] ReplacementsList = new List<TextStream>[10];
}

/// <summary>
/// Temporary data meaningful only while a step runs (upstream's
/// <c>pipeline_step_ephemera</c>), reinitialised before each step.
/// </summary>
public sealed class PipelineStepEphemera
{
    public Filename? ParsedFilename;

    /// <summary>The kit being built, if one is involved.</summary>
    public Pathname? TheKit;
    public bool ToDebuggingLog;
    public bool FromMemory;
    public TextStream? ToStream;

    /// <summary>What the supervisor module asks to be attached (see Load Binary Kits).</summary>
    public List<AttachmentInstruction> RequirementsList = [];
    public InterTree? Tree;
    public InterPipeline? Pipeline;
    public TargetVM? ForVM;
    public readonly InterSymbol?[] CachedSymbols = new InterSymbol?[RunningPipelines.MaxRpsym];
    public InterPackage? PackageArgument;
    public readonly bool[] CachedSymbolsFetched = new bool[RunningPipelines.MaxRpsym];
}

/// <summary>Running pipelines of stages (upstream's <c>RunningPipelines::</c>).</summary>
public static class RunningPipelines
{
    public static void CleanPipeline(InterPipeline pl)
    {
        pl.Ephemera.MemoryRepository = null;
        for (var i = 0; i < 10; i++)
        {
            pl.Ephemera.Trees[i] = null;
            pl.Ephemera.AssimilationModules[i] = null;
            pl.Ephemera.ReplacementsList[i] = [];
        }
    }

    public static void CleanStep(PipelineStep step)
    {
        var e = step.Ephemera;
        e.ParsedFilename = null;
        e.ToStream = null;
        e.ToDebuggingLog = false;
        e.FromMemory = false;
        e.TheKit = null;
        e.Tree = null;
        e.Pipeline = null;
        e.RequirementsList = [];
        e.ForVM = null;
        e.PackageArgument = null;
        for (var i = 0; i < MaxRpsym; i++)
        {
            e.CachedSymbolsFetched[i] = false;
            e.CachedSymbols[i] = null;
        }
    }

    /// <summary>
    /// Runs the pipeline <paramref name="S"/>, timing each step. Steps run until one
    /// returns false or an error makes the pipeline inactive.
    /// </summary>
    public static void Run(Pathname? P, InterPipeline? S, InterTree? I, Pathname? theKit,
        List<AttachmentInstruction> requirementsList, TargetVM? VM, bool tracing)
    {
        if (S is null) return;
        var m = S.Module;
        var f = m.Foundation;
        if (I is not null) S.Ephemera.MemoryRepository = I;
        var within = m.OuterTimer;
        var pipelineTimer = f.Time.StartStopwatch(within, Str.Literal("running Inter pipeline"));
        int stepCount = 0, stepTotal = S.Steps.Count;
        var active = true;
        StopwatchTimer? prepTimer = null;
        foreach (var step in S.Steps)
        {
            if (!active) continue;
            f.ThrowIfCancelled();
            m.CurrentlyRunningPipelineStep = step;
            if (prepTimer is null)
                prepTimer = f.Time.StartStopwatch(pipelineTimer, Str.Literal("step preparation"));
            else
                f.Time.ResumeStopwatch(prepTimer);
            PrepareEphemeralData(step, S, theKit, requirementsList, VM, ref active);
            f.Time.StopStopwatch(prepTimer);
            var stageName = Str.New();
            f.WriteTo(stageName, "step %d/%d: ", ++stepCount, stepTotal);
            ParsingPipelines.WriteStep(f, stageName, step);
            f.DebuggingLog.NewStage(stageName);
            if (tracing) f.WriteTo(f.StdOut, "%S\n", stageName);
            var stepTimer = f.Time.StartStopwatch(pipelineTimer, stageName);
            if (active) RunStep(P, S, step, ref active);
            f.Time.StopStopwatch(stepTimer);
            m.CurrentlyRunningPipelineStep = null;
        }
        f.Time.StopStopwatch(pipelineTimer);
    }

    private static void PrepareEphemeralData(PipelineStep step, InterPipeline S, Pathname? theKit,
        List<AttachmentInstruction> requirementsList, TargetVM? VM, ref bool active)
    {
        var m = S.Module;
        CleanStep(step);
        step.Ephemera.TheKit = theKit;
        if (S.Ephemera.Trees[step.TreeArgument] is null)
        {
            S.Ephemera.Trees[step.TreeArgument] = InterTree.New(m.Bytecode);
            S.Ephemera.AssimilationModules[step.TreeArgument] = null;
        }
        var I = S.Ephemera.Trees[step.TreeArgument];
        if (I is null)
        {
            PipelineErrors.Error(m, step, "no Inter tree to apply this step to");
            active = false;
        }
        step.Ephemera.Tree = I;
        step.Ephemera.Pipeline = S;
        step.Ephemera.RequirementsList = requirementsList;
        step.Ephemera.ForVM = VM;
        if (VM is not null && step.TakeGeneratorArgumentFromVM)
        {
            step.GeneratorArgument = Generators.FindFor(m.Final!, VM);
            if (step.GeneratorArgument is null)
            {
                PipelineErrors.Error(m, step, "unable to guess a suitable code-generator");
                active = false;
            }
        }
        step.Ephemera.PackageArgument = null;
        if (Str.Len(step.PackageUrlArgument) > 0)
        {
            step.Ephemera.PackageArgument = InterPackage.FromUrl(step.Ephemera.Tree!, step.PackageUrlArgument);
            if (step.Ephemera.PackageArgument is null)
            {
                PipelineErrors.ErrorWith(m, step,
                    "pipeline step applied to package which does not exist: '%S'", step.PackageUrlArgument);
                active = false;
            }
        }
    }

    private static void RunStep(Pathname? P, InterPipeline S, PipelineStep step, ref bool active)
    {
        var m = S.Module;
        var f = m.Foundation;
        if (ParsingPipelines.WillWriteAFile(step))
        {
            if (Str.Len(step.StepArgument) == 0)
            {
                if (step.StepStage!.StageArg != ParsingPipelines.OptionalTextOutStageArg)
                {
                    PipelineErrors.Error(m, step, "no filename given in pipeline step");
                    active = false;
                }
            }
            else if (Str.EqWideString(step.StepArgument, "*log"))
            {
                step.Ephemera.ToStream = f.DebugLog;
                active = step.StepStage!.Execute(step);
            }
            else if (Str.EqWideString(step.StepArgument, "-"))
            {
                step.Ephemera.ToStream = f.StdOut;
                active = step.StepStage!.Execute(step);
            }
            else
            {
                WorkOutTheFilename(P, step);
                var T = Streams.OpenToFile(m.Foundation, step.Ephemera.ParsedFilename!, TextEncoding.Utf8);
                if (T is null)
                {
                    PipelineErrors.Error(m, step, "unable to open file named in pipeline step");
                    active = false;
                }
                else
                {
                    step.Ephemera.ToStream = T;
                    try
                    {
                        active = step.StepStage!.Execute(step);
                    }
                    finally
                    {
                        Streams.Close(T);
                    }
                }
            }
        }
        else if (ParsingPipelines.WillReadAFile(step))
        {
            if (Str.Len(step.StepArgument) == 0)
            {
                PipelineErrors.Error(m, step, "no filename given in pipeline step");
                active = false;
            }
            else if (Str.EqWideString(step.StepArgument, "*memory"))
            {
                if (!Str.EqWideString(step.StepStage!.StageName, "read"))
                {
                    PipelineErrors.Error(m, step, "'*memory' can be used only on reads");
                    active = false;
                }
                else
                {
                    // ...and the executor function is not called: this is the read.
                    S.Ephemera.Trees[step.TreeArgument] = S.Ephemera.MemoryRepository;
                }
            }
            else
            {
                WorkOutTheFilename(P, step);
                active = step.StepStage!.Execute(step);
            }
        }
        else
        {
            active = step.StepStage!.Execute(step);
        }
    }

    private static void WorkOutTheFilename(Pathname? P, PipelineStep step)
    {
        var containsSlash = false;
        for (var i = 0; i < Str.Len(step.StepArgument); i++)
            if (Str.GetAt(step.StepArgument, i) == '/')
                containsSlash = true;
        step.Ephemera.ParsedFilename = containsSlash
            ? Filenames.FromText(step.StepArgument)
            : Filenames.In(P, step.StepArgument);
    }

    /// <summary>The step now running, if any (upstream's <c>RunningPipelines::current_step</c>).</summary>
    public static PipelineStep? CurrentStep(PipelineModule m) => m.CurrentlyRunningPipelineStep;

    // ------------------------------------------------------------------------
    // Popular symbols cache

    public const int ObjectKindRpsym = 0;
    public const int DirectionKindRpsym = 1;
    public const int VerbDirectiveMetaRpsym = 2;
    public const int VerbDirectiveNounFilterRpsym = 3;
    public const int VerbDirectiveScopeFilterRpsym = 4;
    public const int VerbDirectiveReverseRpsym = 5;
    public const int VerbDirectiveSlashRpsym = 6;
    public const int VerbDirectiveDividerRpsym = 7;
    public const int VerbDirectiveResultRpsym = 8;
    public const int VerbDirectiveSpecialRpsym = 9;
    public const int VerbDirectiveNumberRpsym = 10;
    public const int VerbDirectiveNounRpsym = 11;
    public const int VerbDirectiveMultiRpsym = 12;
    public const int VerbDirectiveMultiinsideRpsym = 13;
    public const int VerbDirectiveMultiheldRpsym = 14;
    public const int VerbDirectiveHeldRpsym = 15;
    public const int VerbDirectiveCreatureRpsym = 16;
    public const int VerbDirectiveTopicRpsym = 17;
    public const int VerbDirectiveMultiexceptRpsym = 18;
    public const int CodePtypeRpsym = 19;
    public const int PlainPtypeRpsym = 20;
    public const int SubmodulePtypeRpsym = 21;
    public const int FunctionPtypeRpsym = 22;
    public const int ActionPtypeRpsym = 23;
    public const int CommandPtypeRpsym = 24;
    public const int PropertyPtypeRpsym = 25;
    public const int ToPhrasePtypeRpsym = 26;

    public const int MaxRpsym = 100;

    /// <summary>
    /// One of the symbols most often needed, cached on the step (and so forgotten
    /// when the step ends, since running a step can change the tree).
    /// </summary>
    public static InterSymbol? GetSymbol(PipelineStep? step, int id)
    {
        if (id < 0 || id >= MaxRpsym) InternalErrorException.Raise("bad ID", "inter/pipeline-module/Chapter 2/Running Pipelines.w", 256);
        if (step is null) return InternalErrorException.Raise<InterSymbol?>("no step", "inter/pipeline-module/Chapter 2/Running Pipelines.w", 257);
        var I = step.Ephemera.Tree!;
        var e = step.Ephemera;
        if (!e.CachedSymbolsFetched[id])
        {
            e.CachedSymbolsFetched[id] = true;
            string? ptype = id switch
            {
                CodePtypeRpsym => "_code",
                PlainPtypeRpsym => "_plain",
                SubmodulePtypeRpsym => "_submodule",
                FunctionPtypeRpsym => "_function",
                ActionPtypeRpsym => "_action",
                CommandPtypeRpsym => "_command",
                PropertyPtypeRpsym => "_property",
                ToPhrasePtypeRpsym => "_to_phrase",
                _ => null,
            };
            string? name = id switch
            {
                ObjectKindRpsym => "K_object",
                DirectionKindRpsym => "K3_direction",
                VerbDirectiveMetaRpsym => "VERB_DIRECTIVE_META",
                VerbDirectiveNounFilterRpsym => "VERB_DIRECTIVE_NOUN_FILTER",
                VerbDirectiveScopeFilterRpsym => "VERB_DIRECTIVE_SCOPE_FILTER",
                VerbDirectiveReverseRpsym => "VERB_DIRECTIVE_REVERSE",
                VerbDirectiveSlashRpsym => "VERB_DIRECTIVE_SLASH",
                VerbDirectiveDividerRpsym => "VERB_DIRECTIVE_DIVIDER",
                VerbDirectiveResultRpsym => "VERB_DIRECTIVE_RESULT",
                VerbDirectiveSpecialRpsym => "VERB_DIRECTIVE_SPECIAL",
                VerbDirectiveNumberRpsym => "VERB_DIRECTIVE_NUMBER",
                VerbDirectiveNounRpsym => "VERB_DIRECTIVE_NOUN",
                VerbDirectiveMultiRpsym => "VERB_DIRECTIVE_MULTI",
                VerbDirectiveMultiinsideRpsym => "VERB_DIRECTIVE_MULTIINSIDE",
                VerbDirectiveMultiheldRpsym => "VERB_DIRECTIVE_MULTIHELD",
                VerbDirectiveHeldRpsym => "VERB_DIRECTIVE_HELD",
                VerbDirectiveCreatureRpsym => "VERB_DIRECTIVE_CREATURE",
                VerbDirectiveTopicRpsym => "VERB_DIRECTIVE_TOPIC",
                VerbDirectiveMultiexceptRpsym => "VERB_DIRECTIVE_MULTIEXCEPT",
                _ => null,
            };
            if (ptype is not null) e.CachedSymbols[id] = LargeScale.PackageType(I, Str.Literal(ptype));
            else if (name is not null) e.CachedSymbols[id] = LargeScale.FindSymbolInTree(I, Str.Literal(name));
        }
        return e.CachedSymbols[id];
    }

    /// <summary>
    /// As <see cref="GetSymbol"/>, but if the symbol cannot be found, makes a plug for
    /// it, expecting the definition to be linked in later.
    /// </summary>
    public static InterSymbol EnsureSymbol(PipelineStep step, int id, TextStream? identifier)
    {
        var I = step.Ephemera.Tree!;
        var S = GetSymbol(step, id);
        if (S is not null) return S;
        step.Ephemera.CachedSymbols[id] = Wiring.Plug(I, identifier);
        return step.Ephemera.CachedSymbols[id]!;
    }
}
