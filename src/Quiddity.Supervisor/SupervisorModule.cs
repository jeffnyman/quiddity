// Ported from Inform 7, inbuild/supervisor-module: Chapter 1/Supervisor Module.w
// (and the globals of the other sections of the module)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Literate;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// The state of the supervisor module for one run: upstream's globals in the
/// supervisor module. Constructing it does what upstream's
/// <c>SupervisorModule::start</c> does, which includes <c>Supervisor::start</c>:
/// creating the genres and the build skills, and entering the configuration phase.
/// </summary>
/// <remarks>
/// The class is partial: each section of the module that has globals keeps them in its
/// own part, beside its functions.
/// </remarks>
public sealed partial class SupervisorModule
{
    /// <summary>
    /// Starts the module. The debugging-log aspects (<c>EXTENSIONS_CENSUS_DA</c> and
    /// <c>HEADINGS_DA</c>) are numbered from <paramref name="firstDebugAspect"/>: 6 in
    /// <c>inbuild</c>, 26 in <c>inform7</c>; the tree annotations
    /// (<c>embodying_heading_ANNOT</c> and <c>inclusion_of_extension_ANNOT</c>) from
    /// <paramref name="firstAnnotation"/>: 8 in <c>inbuild</c>, 23 in <c>inform7</c>,
    /// as the tool also passes to <see cref="GrantAnnotationPermissions"/> when starting
    /// the syntax module; and its node types (<c>BIBLIOGRAPHIC_NT</c> and so on) from
    /// <paramref name="firstNodeType"/>, 17 in <c>inbuild</c> and 30 in <c>inform7</c>,
    /// as the tool's syntax setup creates them (<see cref="SourceText.NodeMetadataFrom"/>). <paramref name="pipelineVariables"/> is
    /// the dictionary of pipeline variables which the tool gives when the pipeline
    /// module is part of it (upstream's code under <c>#ifdef PIPELINE_MODULE</c>, in
    /// practice in <c>inform7</c>, which makes it with
    /// <c>ParsingPipelines::basic_dictionary(I"output.ulx")</c>); without it,
    /// <c>-variable</c> settings are checked but have no effect, as in <c>inbuild</c>.
    /// </summary>
    public SupervisorModule(FoundationModule foundation, WordsModule words, SyntaxModule syntax, HtmlModule html,
        ArchModule arch, SupervisorNonterminals nonterminals, LiterateModule? literate = null,
        Dict? pipelineVariables = null, int firstDebugAspect = 6, int firstAnnotation = 8,
        int firstNodeType = SourceText.InbuildFirstNodeType)
    {
        Foundation = foundation;
        Words = words;
        Syntax = syntax;
        Html = html;
        Nonterminals = nonterminals;
        nonterminals.Supervisor = this;
        EmbodyingHeading = new ObjectAnnotation<Heading>(firstAnnotation);
        InclusionOfExtension = new ObjectAnnotation<InformExtension>(firstAnnotation + 1);
        Arch = arch;
        Literate = literate;
        ExtensionsCensusDA = firstDebugAspect;
        HeadingsDA = firstDebugAspect + 1;
        pipelineVariablesIfPresent = pipelineVariables;

        // Upstream's RESULTS_SORTING_MREASON names a reason in memory usage reports,
        // which Quiddity does not keep.
        foundation.Writers.RegisterWriter('X', (stream, format, data) => Works.Writer(this, stream, format, (InbuildWork?)data));
        foundation.Writers.RegisterWriter('J', (stream, _, data) => Languages.Log(this, stream, data));
        foundation.DebuggingLog.DeclareAspect(ExtensionsCensusDA, "extensions census", false, false);
        foundation.DebuggingLog.DeclareAspect(HeadingsDA, "headings", false, false);
        html.InternalPath = () => Supervisor.InstalledFiles(this);
        // Upstream's PREFORM_LANGUAGE_FROM_NAME_WORDS_CALLBACK
        words.LoadPreform.LanguageFromName = name => Languages.PreformFind(this, name);
        Supervisor.Start(this);
        DeclareTheTreeAnnotations();
        SetNodeTypes(firstNodeType);
        InstallSourceTextHooks();
        InstallDocumentationHooks();
    }

    public FoundationModule Foundation { get; }

    public WordsModule Words { get; }

    public SyntaxModule Syntax { get; }

    public HtmlModule Html { get; }

    /// <summary>The supervisor's nonterminals.</summary>
    public SupervisorNonterminals Nonterminals { get; }

    public ArchModule Arch { get; }

    /// <summary>The literate module, which reads literate kits and extensions (absent in some tests).</summary>
    public LiterateModule? Literate { get; }

    public int ExtensionsCensusDA { get; }

    public int HeadingsDA { get; }

    /// <summary>
    /// Upstream's <c>SVEXPLAIN</c>: writes to standard output if the verbosity is at
    /// least <paramref name="level"/>.
    /// </summary>
    internal void Explain(int level, string format, params ReadOnlySpan<object?> args)
    {
        if (SupervisorVerbosity >= level) Foundation.Writers.Printf(Foundation.StdOut, format, args);
    }

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Hook for the pipeline module: builds a kit by running the <c>build-kit</c>
    /// pipeline in the current process (upstream's <c>InterSkill::build_kit_internally</c>
    /// with <c>PIPELINE_MODULE</c> defined). Without it, the skill cannot be performed
    /// internally, as in <c>inbuild</c>.
    /// </summary>
    public Func<BuildStep, BuildMethodology, List<InbuildNest>?, bool>? BuildKitInternally { get; set; }

    /// <summary>
    /// Hook for the pipeline and core modules: generates code from the Inter tree held
    /// in memory (upstream's <c>InterSkill::code_generate_internally</c>). Without it,
    /// the skill fails, as in <c>inbuild</c>.
    /// </summary>
    public Func<BuildStep, BuildMethodology, List<InbuildNest>?, bool>? CodeGenerateInternally { get; set; }

    /// <summary>
    /// Hook for the core module: compiles a project in the current process (upstream's
    /// <c>Task::carry_out</c>, called by <c>Inform7Skill::inform7_internally</c>).
    /// Without it, the skill fails, as in <c>inbuild</c>.
    /// </summary>
    public Func<BuildStep, bool>? CarryOutTask { get; set; }

    /// <summary>
    /// Whether the core module is part of the tool (upstream's <c>#ifdef CORE_MODULE</c>):
    /// if so, build steps do not echo their shell commands or report failures, since
    /// <c>inform7</c> is silent throughout.
    /// </summary>
    public bool CoreModulePresent { get; set; }

    // ------------------------------------------------------------------------
    // The tree annotations (upstream's Declare the tree annotations)

    /// <summary>The <c>heading</c> under which a parse node of a heading falls (upstream's <c>embodying_heading_ANNOT</c>).</summary>
    public ObjectAnnotation<Heading> EmbodyingHeading { get; }

    /// <summary>The extension a parse node of a heading includes (upstream's <c>inclusion_of_extension_ANNOT</c>).</summary>
    public ObjectAnnotation<InformExtension> InclusionOfExtension { get; }

    private void DeclareTheTreeAnnotations()
    {
        Annotations.DeclareType(Syntax, EmbodyingHeading.Id, WriteEmbodyingHeadingAnnot);
        Annotations.DeclareType(Syntax, InclusionOfExtension.Id, WriteInclusionOfExtensionAnnot);
    }

    private void WriteEmbodyingHeadingAnnot(TextStream? OUT, ParseNode p)
    {
        var H = EmbodyingHeading.Get(p);
        if (H is not null)
            Foundation.WriteTo(OUT, " {under: H%d'%W'}", H.Level, Node.GetText(H.SentenceDeclaring));
    }

    private void WriteInclusionOfExtensionAnnot(TextStream? OUT, ParseNode p)
    {
        var E = InclusionOfExtension.Get(p);
        if (E is not null)
        {
            Foundation.WriteTo(OUT, " {includes: ");
            Copies.WriteCopy(OUT, E.AsCopy);
            Foundation.WriteTo(OUT, " }");
        }
    }

    /// <summary>
    /// Allows the supervisor's annotations on heading nodes (upstream's
    /// <c>SupervisorModule::grant_annotation_permissions</c>, its
    /// <c>STILL_MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK</c>): the tool passes this to
    /// the syntax module when starting it, with the number of the first of the
    /// supervisor's annotations, which it also gives to the constructor.
    /// </summary>
    public static void GrantAnnotationPermissions(SyntaxModule m, int firstAnnotation = 8)
    {
        Annotations.Allow(m, NodeType.HeadingNt, firstAnnotation);
        Annotations.Allow(m, NodeType.HeadingNt, firstAnnotation + 1);
    }
}
