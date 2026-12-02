// Ported from Inform 7, inter/pipeline-module: Chapter 1/Pipeline Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Final;
using Quiddity.Foundation;
using Quiddity.Index;
using Quiddity.Literate;

namespace Quiddity.Pipeline;

/// <summary>
/// The state of the pipeline module for one run (upstream's globals in the pipeline
/// module), created after the <see cref="BuildingModule"/> it works with. Constructing
/// it does what upstream's <c>PipelineModule::start</c> does. The final and index
/// modules, which share its project, attach themselves to it when they start
/// (<see cref="Final"/>, <see cref="Index"/>), so that a pipeline step reaches them
/// as <c>step.Pipeline.Module.Final</c>.
/// </summary>
public sealed class PipelineModule
{
    /// <summary>
    /// Starts the module. The debugging-log aspects (<c>TEMPLATE_READING_DA</c>,
    /// <c>RESOLVING_CONDITIONAL_COMPILATION_DA</c>, <c>EXTERNAL_SYMBOL_RESOLUTION_DA</c>,
    /// <c>ELIMINATION_DA</c>) are numbered from <paramref name="firstDebugAspect"/>: 15
    /// in the <c>inter</c> tool, 59 in <c>inform7</c>.
    /// </summary>
    public PipelineModule(BuildingModule building, ArchModule arch, LiterateModule? literate = null,
        int firstDebugAspect = 15)
    {
        Building = building;
        Arch = arch;
        Literate = literate;
        TemplateReadingDA = firstDebugAspect;
        ResolvingConditionalCompilationDA = firstDebugAspect + 1;
        ExternalSymbolResolutionDA = firstDebugAspect + 2;
        EliminationDA = firstDebugAspect + 3;

        var log = Foundation.DebuggingLog;
        log.DeclareAspect(TemplateReadingDA, "template reading", false, false);
        log.DeclareAspect(ResolvingConditionalCompilationDA, "resolving conditional compilation", false, false);
        log.DeclareAspect(ExternalSymbolResolutionDA, "external symbol resolution", false, false);
        log.DeclareAspect(EliminationDA, "code elimination", false, false);
    }

    public BuildingModule Building { get; }
    public BytecodeModule Bytecode => Building.Bytecode;
    public FoundationModule Foundation => Building.Foundation;
    public ArchModule Arch { get; }

    /// <summary>The literate module, which reads the sources of kits (absent in some tests).</summary>
    public LiterateModule? Literate { get; }

    /// <summary>The final module, once started (it attaches itself here).</summary>
    public FinalModule? Final { get; internal set; }

    /// <summary>The index module, once started (it attaches itself here).</summary>
    public IndexModule? Index { get; internal set; }

    public int TemplateReadingDA { get; }
    public int ResolvingConditionalCompilationDA { get; }
    public int ExternalSymbolResolutionDA { get; }
    public int EliminationDA { get; }

    // ------------------------------------------------------------------------
    // The architecture set at the command line

    /// <summary>Upstream's <c>architecture_set_at_command_line</c>.</summary>
    private InterArchitecture? architectureSetAtCommandLine;

    /// <summary>Upstream's <c>PipelineModule::set_architecture</c>: false if there is no such architecture.</summary>
    public bool SetArchitecture(TextStream? name)
    {
        architectureSetAtCommandLine = Arch.Architectures.FromCodename(name);
        return architectureSetAtCommandLine is not null;
    }

    public void SetArchitectureTo(InterArchitecture? A) => architectureSetAtCommandLine = A;

    public InterArchitecture? GetArchitecture() => architectureSetAtCommandLine;

    // ------------------------------------------------------------------------
    // Upstream's other globals in this module

    /// <summary>The stages, in creation order: see <see cref="ParsingPipelines.ParseStage"/>.</summary>
    internal readonly List<PipelineStage> Stages = [];

    /// <summary>Upstream's static <c>stages_made</c> in <c>ParsingPipelines::parse_stage</c>.</summary>
    internal bool StagesMade;

    /// <summary>Upstream's <c>currently_running_pipeline_step</c>.</summary>
    internal PipelineStep? CurrentlyRunningPipelineStep;

    /// <summary>Upstream's <c>ccs_count</c>, numbering the computed constants made by <c>compile-splats</c>.</summary>
    internal int CcsCount;

    /// <summary>Upstream's globals for compiling the synoptic module.</summary>
    public SynopticState SynopticState => synopticState ??= new SynopticState(this);

    private SynopticState? synopticState;

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Hook for the supervisor module: finds the file of a pipeline named in a
    /// <c>run pipeline X</c> instruction, searching the pipeline's search list
    /// (upstream's <c>InterSkill::filename_of_pipeline</c>, compiled only with the
    /// supervisor module). Without it, or when it returns null, the pipeline is looked
    /// for beside the one being read.
    /// </summary>
    public Func<TextStream?, object?, Filename?>? FilenameOfPipeline { get; set; }

    /// <summary>
    /// Hook for the core module: issues a syntax error in a pipeline as a problem
    /// message, given the position, the text of the step, the message as upstream's
    /// <c>erm</c>, and the message in full. Without it, the error is reported against
    /// the text file, as in upstream's <c>inter</c> tool.
    /// </summary>
    public Action<TextFilePosition?, TextStream? /*syntax*/, string /*erm*/, TextStream /*full*/>? SyntaxProblem { get; set; }

    /// <summary>
    /// Hook for the core module: issues an error while running a pipeline as a problem
    /// message, given the step (or null), upstream's <c>erm</c>, and the message in
    /// full. Without it, the error is fatal, as in upstream's <c>inter</c> tool.
    /// </summary>
    public Action<PipelineStep?, string /*erm*/, TextStream /*full*/>? ExecutionProblem { get; set; }

    /// <summary>
    /// Hook for the core module: the stopwatch within which pipelines are timed
    /// (upstream's <c>inform7_timer</c>).
    /// </summary>
    public StopwatchTimer? OuterTimer { get; set; }
}
