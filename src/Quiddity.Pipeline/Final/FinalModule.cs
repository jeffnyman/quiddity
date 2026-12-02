// Ported from Inform 7, inter/final-module: Chapter 1/Final Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Final;

/// <summary>
/// The state of the final module for one run (upstream's globals in the final module),
/// created after the <see cref="PipelineModule"/>, to which it attaches itself.
/// Constructing it does what upstream's <c>FinalModule::start</c> does.
/// </summary>
public sealed class FinalModule
{
    /// <summary>
    /// Starts the module. The debugging-log aspect <c>PROPERTY_ALLOCATION_DA</c> is
    /// <paramref name="propertyAllocationDA"/>: 19 in the <c>inter</c> tool, 63 in
    /// <c>inform7</c>. <paramref name="vanillaFunctionClassId"/> is the tool's
    /// <c>vanilla_function_CLASS</c> (253 in <c>inter</c>, 413 in <c>inform7</c>), which
    /// upstream reports if a function's symbol has no Vanilla data.
    /// </summary>
    public FinalModule(PipelineModule pipeline, int propertyAllocationDA = 19, int vanillaFunctionClassId = 253)
    {
        Pipeline = pipeline;
        pipeline.Final = this;
        PropertyAllocationDA = propertyAllocationDA;
        VanillaFunctionClassId = vanillaFunctionClassId;
        // Upstream names its memory reason here; Quiddity keeps no memory report.
        Foundation.DebuggingLog.DeclareAspect(PropertyAllocationDA, "property allocation", false, false);
    }

    public PipelineModule Pipeline { get; }
    public FoundationModule Foundation => Pipeline.Foundation;

    public int PropertyAllocationDA { get; }

    /// <summary>Upstream's <c>vanilla_function_CLASS</c> in this tool.</summary>
    public int VanillaFunctionClassId { get; }

    // ------------------------------------------------------------------------
    // Upstream's globals in this module

    /// <summary>Upstream's <c>generators_have_been_made</c>.</summary>
    internal bool GeneratorsHaveBeenMade;

    /// <summary>Upstream's <c>ad_hoc_generation</c>: see <see cref="CodeGen.ValToText"/>.</summary>
    internal CodeGeneration? AdHocGeneration;

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Hook for the core module: warns that two dictionary words, the first given and
    /// the second compiled earlier, differ only after the dictionary resolution
    /// (upstream's <c>WM_LongWords</c> warning). Without it, a line is written to the
    /// debugging log instead, as in the <c>inter</c> tool.
    /// </summary>
    public Action<CodeGeneration, TextStream?, TextStream?>? LongWordsWarning { get; set; }

    /// <summary>
    /// Hook for the problems module: reports a fatal problem (upstream's
    /// <c>Problems::fatal</c>, compiled in when <c>PROBLEMS_MODULE</c> is present), for
    /// example an unknown compilation format option. Without it, a fatal error is
    /// reported instead, as in the <c>inter</c> tool. The hook does not return.
    /// </summary>
    public Action<string>? FatalProblem { get; set; }

    /// <summary>
    /// Hook for the problems module: reports a fatal problem about a file (upstream's
    /// <c>Problems::fatal_on_file</c>), such as the C generator's symbols header which
    /// cannot be opened. Without it, a fatal error is reported instead, as in the
    /// <c>inter</c> tool. The hook does not return.
    /// </summary>
    public Action<string, Filename>? FatalProblemOnFile { get; set; }
}
