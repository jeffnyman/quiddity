// Ported from inweb, literate module: Chapter 1/Literate Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// The state of the literate module for one run (upstream's globals in the literate
/// module), created after the <see cref="FoundationModule"/> it uses. Upstream's
/// <c>LiterateModule::start</c> does nothing, and neither does constructing this.
/// </summary>
public sealed class LiterateModule
{
    public LiterateModule(FoundationModule foundation)
    {
        Foundation = foundation;
        Wcl = new Wcl(this);
        Colonies = new Colonies(this);
        WebStructure = new WebStructure(this);
        Bibliographic = new Bibliographic(this);
        WebContents = new WebContents(this);
        SingleFileWebs = new SingleFileWebs(this);
        WebModules = new WebModules(this);
        Conventions = new Conventions(this);
        LiterateSource = new LiterateSource(this);
        LineClassification = new LineClassification(this);
        WebErrors = new WebErrors(this);
        WebNotation = new WebNotation(this);
        Holons = new Holons(this);
        CodeExcerpts = new CodeExcerpts(this);
        WebIndexing = new WebIndexing(this);
        Languages = new Languages(this);
        Patterns = new Patterns(this);
        BuildFiles = new BuildFiles(this);
        LanguageMethods = new LanguageMethods(this);
        Acme = new AcmeSupport(this);
        CLike = new CLike(this);
        InCSupport = new InCSupport(this);
        Functions = new Functions(this);
        Enumerations = new Enumerations(this);
        Tangler = new Tangler(this);
        PainterState = new PainterState(foundation);
        Colonies.CodeReferenceResolver = Functions.ResolveCodeReference;
        Assets = new Assets(this);
        WeavingFormats = new WeavingFormats();
        TeXUtilities = new TeXUtilities(this);
        HtmlWeaving = new HtmlWeaving(this);
        InformCodeBlocks = new InformCodeBlocks(this);
        // Upstream's foundation calls into this module wherever it is present.
        HtmlWeaving.InstallMarkdownHooks();
        InformCodeBlocks.InstallMarkdownHook();
    }

    public FoundationModule Foundation { get; }

    public Wcl Wcl { get; }

    public Colonies Colonies { get; }

    public WebStructure WebStructure { get; }

    public Bibliographic Bibliographic { get; }

    public WebContents WebContents { get; }

    public SingleFileWebs SingleFileWebs { get; }

    public WebModules WebModules { get; }

    public Conventions Conventions { get; }

    public LiterateSource LiterateSource { get; }

    public LineClassification LineClassification { get; }

    public WebErrors WebErrors { get; }

    public WebNotation WebNotation { get; }

    public Holons Holons { get; }

    public CodeExcerpts CodeExcerpts { get; }

    public WebIndexing WebIndexing { get; }

    public Languages Languages { get; }

    public Patterns Patterns { get; }

    public BuildFiles BuildFiles { get; }

    public LanguageMethods LanguageMethods { get; }

    /// <summary>Upstream's <c>ACMESupport::</c>.</summary>
    public AcmeSupport Acme { get; }

    public CLike CLike { get; }

    public InCSupport InCSupport { get; }

    public Functions Functions { get; }

    public Enumerations Enumerations { get; }

    public Tangler Tangler { get; }

    /// <summary>The painter's colouring state between calls (upstream's <c>colouring_state</c> and <c>painter_count</c>).</summary>
    public PainterState PainterState { get; }

    public Assets Assets { get; }

    public WeavingFormats WeavingFormats { get; }

    public TeXUtilities TeXUtilities { get; }

    public HtmlWeaving HtmlWeaving { get; }

    public InformCodeBlocks InformCodeBlocks { get; }
}
