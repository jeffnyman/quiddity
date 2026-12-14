// Ported from Inform 7, inter/index-module: Chapter 1/Index Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;
using Quiddity.Words;

namespace Quiddity.Index;

/// <summary>
/// The state of the index module for one run (upstream's globals in the index
/// module), created after the <see cref="PipelineModule"/>, to which it attaches
/// itself. Constructing it does what upstream's <c>IndexModule::start</c> does, and
/// installs foundation's hook for scripting in the heads of HTML pages, which upstream
/// defines as <c>ADDITIONAL_SCRIPTING_HTML_CALLBACK</c> in this module.
/// </summary>
public sealed class IndexModule
{
    /// <summary>
    /// Starts the module. The debugging-log aspects (<c>SPATIAL_MAP_DA</c>,
    /// <c>SPATIAL_MAP_WORKINGS_DA</c>) are numbered from
    /// <paramref name="firstDebugAspect"/>: 20 in the <c>inter</c> tool, 76 in
    /// <c>inform7</c>.
    /// </summary>
    public IndexModule(PipelineModule pipeline, int firstDebugAspect = 20)
    {
        Pipeline = pipeline;
        pipeline.Index = this;
        SpatialMapDA = firstDebugAspect;
        SpatialMapWorkingsDA = firstDebugAspect + 1;
        // Upstream names its memory reasons here; Quiddity keeps no memory report.
        Foundation.DebuggingLog.DeclareAspect(SpatialMapDA, "spatial map", false, false);
        Foundation.DebuggingLog.DeclareAspect(SpatialMapWorkingsDA, "spatial map workings", false, false);
        Foundation.Html.AdditionalScripting = (output, state) => IndexStyles.Incorporate(output, state);
    }

    public PipelineModule Pipeline { get; }
    public FoundationModule Foundation => Pipeline.Foundation;

    public int SpatialMapDA { get; }
    public int SpatialMapWorkingsDA { get; }

    /// <summary>
    /// The html module, which the index writes its pages with. It must be set before
    /// an indexing session produces anything. (Upstream links the html module into
    /// every tool which has this one.)
    /// </summary>
    public HtmlModule? Html { get; set; }

    internal HtmlModule HtmlOrFail =>
        Html ?? InternalErrorException.Raise<HtmlModule>("the index module has no html module");

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Hook for the supervisor (and core) modules: carries out the <c>index</c> stage on
    /// the step's tree, for the project being compiled (upstream's
    /// <c>IndexStage::run</c> under <c>#ifdef SUPERVISOR_MODULE</c>). Without it, as in
    /// the <c>inter</c> tool, the stage does nothing.
    /// </summary>
    public Action<PipelineStep>? RunStage { get; set; }

    /// <summary>
    /// The folder for the index mini-website (upstream's <c>PATH_INDEX_CALLBACK</c>,
    /// which the core module defines). Without it, the index is written to the current
    /// folder, as upstream's <c>IndexLocations::path</c> then returns null.
    /// </summary>
    public Func<Pathname?>? PathIndex { get; set; }

    /// <summary>
    /// The source location of a word, for links from the index to the source text
    /// (upstream calls <c>Lexer::word_location</c>). Without it, the html module's
    /// lexer is asked.
    /// </summary>
    public Func<int, SourceLocation>? WordLocation { get; set; }

    /// <summary>
    /// For the supervisor module: given a source file, the extension it belongs to, or
    /// null if none (upstream's <c>#ifdef SUPERVISOR_MODULE</c> code in
    /// <c>IndexUtilities::link_to_location</c>). Links to a location in an extension go
    /// to the extension's documentation instead of to the source.
    /// </summary>
    public Func<SourceFile?, IndexedExtension?>? ExtensionOfSource { get; set; }

    /// <summary>
    /// Set when the if module is present, as in <c>inform7</c>: the World index then
    /// shows spatial relationships and recurses through the spatial hierarchy
    /// (upstream's <c>#ifdef IF_MODULE</c> code in the Map element).
    /// </summary>
    public bool IfModulePresent { get; set; }

    /// <summary>
    /// For the core module: reports that an index file cannot be opened (upstream's
    /// <c>Problems::fatal_on_file</c>, under <c>#ifdef CORE_MODULE</c>). Without it, a
    /// fatal error is issued, as in the <c>inter</c> tool.
    /// </summary>
    public Action<string, Filename>? FatalOnFile { get; set; }

    // ------------------------------------------------------------------------
    // Upstream's global variables

    /// <summary>Upstream's <c>unique_Z_number</c>, which numbers zones in the spatial map.</summary>
    internal int UniqueZNumber { get; set; } = 1;

    /// <summary>Upstream's <c>saved_to</c> and <c>Saved_position</c>, for undoing a cooled exit.</summary>
    internal FauxInstance? SavedTo { get; set; }
    internal Vector SavedPosition { get; set; }

    /// <summary>Upstream's <c>room_grid</c>, <c>icon_grid</c> and <c>exit_grid</c>.</summary>
    internal FauxInstance?[] RoomGrid { get; set; } = [];
    internal int[] IconGrid { get; set; } = [];
    internal int[] ExitGrid { get; set; } = [];

    /// <summary>Upstream's <c>map_tables_begun</c>.</summary>
    internal int MapTablesBegun { get; set; } = 2;

    internal void Fatal(string problemMessage, string errorMessage, Filename file)
    {
        if (FatalOnFile is not null) FatalOnFile(problemMessage, file);
        else Foundation.Errors.FatalWithFile(errorMessage, file);
    }
}

/// <summary>
/// An extension as the index sees it: whether it is standard (built into Inform), and
/// how to begin and end a link to its documentation.
/// </summary>
public sealed record IndexedExtension(bool IsStandard, Action<TextStream?> BeginLink, Action<TextStream?> EndLink)
{
    /// <summary>
    /// Whether it was found among Inform's own resources rather than the project's or the
    /// user's (Quiddity's, for the Index as data).
    /// </summary>
    public bool BuiltIn { get; init; }
}
