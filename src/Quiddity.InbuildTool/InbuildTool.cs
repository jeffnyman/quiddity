// Ported from Inform 7, inbuild: Chapter 1/Main.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Literate;
using Quiddity.Supervisor;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.InbuildTool;

/// <summary>
/// The <c>inbuild</c> tool: a command-line interface for the supervisor module's
/// functions which are not part of the normal operation of the compiler. One object is
/// one run of the tool (upstream's globals in <c>Main.w</c>), so a run can be made
/// in-process, as the tests do, with any foundation streams.
/// </summary>
public sealed class InbuildTool
{
    /// <summary>What the tool says about itself: its name in messages, and its <c>-version</c>.</summary>
    public static readonly ToolIdentity Identity = new("inbuild", "inbuild", "1", "Avignon", "");

    // The tasks
    public const int InspectTtask = 1;
    public const int GraphTtask = 2;
    public const int UseNeedsTtask = 3;
    public const int BuildNeedsTtask = 4;
    public const int UseLocateTtask = 5;
    public const int BuildLocateTtask = 6;
    public const int ArchiveTtask = 7;
    public const int ArchiveToTtask = 8;
    public const int UseMissingTtask = 9;
    public const int BuildMissingTtask = 10;
    public const int BuildTtask = 11;
    public const int RebuildTtask = 12;
    public const int CopyToTtask = 13;
    public const int SyncToTtask = 14;
    public const int DocumentTtask = 15;
    public const int ModerniseTtask = 16;

    // The tool's own switches and groups, numbered after the supervisor's
    private const int BuildClsw = 26;
    private const int RebuildClsw = 27;
    private const int GraphClsw = 28;
    private const int UseNeedsClsw = 29;
    private const int BuildNeedsClsw = 30;
    private const int UseLocateClsw = 31;
    private const int BuildLocateClsw = 32;
    private const int UseMissingClsw = 33;
    private const int BuildMissingClsw = 34;
    private const int ArchiveClsw = 35;
    private const int ArchiveToClsw = 36;
    private const int InspectClsw = 37;
    private const int DryClsw = 38;
    private const int BuildTraceClsw = 39;
    private const int ToolsClsw = 40;
    private const int ContentsOfClsw = 41;
    private const int RecursiveClsw = 42;
    private const int MatchingClsw = 43;
    private const int CopyToClsw = 44;
    private const int SyncToClsw = 45;
    private const int VersionsInFilenamesClsw = 46;
    private const int VerifyRegistryClsw = 47;
    private const int BuildRegistryClsw = 48;
    private const int PreprocessHtmlClsw = 49;
    private const int PreprocessHtmlToClsw = 50;
    private const int PreprocessAppClsw = 51;
    private const int RepairClsw = 52;
    private const int ResultsClsw = 53;
    private const int ConfirmedClsw = 54;
    private const int VerboseClsw = 55;
    private const int VerbosityClsw = 56;
    private const int JsonClsw = 57;
    private const int ModerniseClsw = 58;
    private const int AppManagementSuiteClsg = 5;
    private const int InstallClsw = 59;
    private const int UninstallClsw = 60;
    private const int ModerniserClsw = 61;
    private const int DocumentationSuiteClsg = 6;
    private const int DocumentClsw = 62;
    private const int DocumentFromClsw = 63;
    private const int DocumentSetClsw = 64;
    private const int DocumentSitemapClsw = 65;
    private const int DocumentToClsw = 66;
    private const int MarkdownSuiteClsg = 7;
    private const int MarkdownFromClsw = 67;
    private const int MarkdownToClsw = 68;
    private const int MarkdownFromDirClsw = 69;
    private const int MarkdownToDirClsw = 70;
    private const int MarkdownModelClsw = 71;
    private const int MarkdownVariationClsw = 72;
    private const int CreateClsw = 73; // Quiddity's
    private const int BrowserIndexClsw = 74; // Quiddity's

    /// <summary>The syntax module's setup in <c>inbuild</c>: its node types, categories and annotations.</summary>
    public static SyntaxSetup SyntaxSetup => new()
    {
        NoDefinedNtValues = 23,
        NoDefinedNcatValues = 4,
        NoDefinedAnnotValues = 9,
        NodeMetadataSetup = SourceText.NodeMetadata,
        StillMoreAnnotationPermissions = m => SupervisorModule.GrantAnnotationPermissions(m, 8),
    };

    private readonly FoundationModule f;
    private SupervisorModule s = null!;
    private WordsModule words = null!;

    // Settings variables, set at the command line
    private Pathname? pathToInbuild;
    private int inbuildTask = InspectTtask;
    private Pathname? pathToTools;

    /// <summary>Quiddity's: called on the runner of the other tools, when they run within this process.</summary>
    private Action<InProcessTools>? configureTools;
    private bool dryRunMode;
    private bool buildTraceMode;
    private bool confirmed;
    private bool contentsOfUsed;
    private bool recursive;
    private bool jsonFileFormat;
    private Filename? jsonFileToOutput;
    private InbuildNest? destinationNest;
    private InbuildRegistry? selectedRegistry;
    private TextStream? filterText;
    private Pathname? preprocessHtmlDestination;
    private TextStream? preprocessHtmlApp;
    private InbuildCopy? toInstall;
    private InbuildCopy? toUninstall;
    private InbuildCopy? toModernise;
    private Filename? documentationSource;
    private Pathname? documentationSet;
    private Filename? documentationSitemap;
    private Pathname? documentationDest;

    /// <summary>Quiddity's: the project bundle which <c>-create</c> makes, if any.</summary>
    private Pathname? toCreate;

    /// <summary>Quiddity's: whether <c>-browser-index</c> asks for the project's Index for browsers.</summary>
    private bool browserIndex;

    // Markdown settings
    private Filename? markdownFrom;
    private Filename? markdownTo;
    private Pathname? markdownFromDir;
    private Pathname? markdownToDir;
    private Filename? markdownModel;
    private MarkdownVariation? markdownVariation;

    /// <summary>The targets, with no copy occurring twice (upstream's <c>targets</c>).</summary>
    private List<InbuildCopy>? targets;

    private InbuildTool(FoundationModule f, Pathname? pathToInbuild)
    {
        this.f = f;
        if (pathToInbuild is not null) f.InstallationPathOverride = pathToInbuild;
    }

    /// <summary>Runs the tool from the console, as its executable does.</summary>
    public static int Main(string[] args)
    {
        var f = FoundationModule.ForConsole(Identity, args);
        return Run(f, args);
    }

    /// <summary>
    /// Runs the tool with the given arguments (excluding the program name), writing to
    /// <paramref name="f"/>'s streams, and returns the exit code. The tool expects to be
    /// installed at <paramref name="pathToInbuild"/>: by default, as upstream, where the
    /// executable is, or the <c>INBUILD_PATH</c> environment variable, or <c>inbuild</c>.
    /// It finds its own Preform grammar at <c>Tangled/Syntax.preform</c> there. The other
    /// tools a build needs are run as shell commands from <c>-tools</c> if that is given,
    /// and otherwise within this process (see <see cref="InProcessTools"/>), which
    /// <paramref name="configureTools"/> may then adjust.
    /// </summary>
    public static int Run(FoundationModule f, IReadOnlyList<string> args, Pathname? pathToInbuild = null,
        Action<SupervisorModule>? configure = null, Action<InProcessTools>? configureTools = null)
    {
        var tool = new InbuildTool(f, pathToInbuild) { configureTools = configureTools };
        int code;
        try
        {
            code = tool.Execute(args, configure);
        }
        catch (Exception e) when (e is FatalErrorException or InternalErrorException)
        {
            code = f.ExitCodeFor(e);
        }
        f.End();
        return code;
    }

    private int Execute(IReadOnlyList<string> args, Action<SupervisorModule>? configure)
    {
        // Start up the modules
        var literate = new LiterateModule(f);
        var syntaxNonterminals = new SyntaxNonterminals();
        var htmlNonterminals = new HtmlNonterminals();
        var supervisorNonterminals = new SupervisorNonterminals();
        words = new WordsModule(f, syntaxNonterminals.Register, htmlNonterminals.Register,
            supervisorNonterminals.Register);
        var syntax = new SyntaxModule(words, syntaxNonterminals, SyntaxSetup);
        var html = new HtmlModule(f, words, htmlNonterminals);
        var arch = new ArchModule(f);
        s = new SupervisorModule(f, words, syntax, html, arch, supervisorNonterminals, literate);
        configure?.Invoke(s);

        ReadTheCommandLine(args);
        f.CommandLine.PlayBackLog();
        if (toCreate is not null)
        {
            NewProjects.Create(s, toCreate);
            return f.Errors.HaveOccurred ? 1 : 0;
        }
        // Quiddity: a project about to be built is given an IFID if it lacks one
        s.CreateMissingIfid = inbuildTask is BuildTtask or RebuildTtask;
        CompleteTheListOfTargets();
        var P = Nests.GetLocation(Supervisor.Supervisor.Internal(s));
        if (P is null)
        {
            P = Pathnames.Down(null, Str.Literal("inform7"));
            P = Pathnames.Down(P, Str.Literal("Internal"));
        }
        f.SetPathToLPResources(P);
        if (toInstall is not null)
        {
            Supervisor.Supervisor.GoOperational(s);
            ExtensionInstaller.Install(s, toInstall, confirmed, pathToInbuild, Methodology());
        }
        else if (toUninstall is not null)
        {
            Supervisor.Supervisor.GoOperational(s);
            ExtensionInstaller.Uninstall(s, toUninstall, confirmed, pathToInbuild, Methodology());
        }
        else if (toModernise is not null)
        {
            Supervisor.Supervisor.GoOperational(s);
            ExtensionInstaller.Modernise(s, toModernise, confirmed, pathToInbuild, Methodology());
        }
        else if (markdownFrom is not null || markdownFromDir is not null)
        {
            MakeHtml();
        }
        else if (documentationSet is not null)
        {
            if (documentationDest is null) f.Errors.Fatal("need to specify '-document-to' directory");
            var cd = DocumentationCompiler.CompileFromPath(s, documentationSet, null, documentationSitemap);
            if (cd is not null) DocumentationRenderer.AsHtml(s, documentationDest, cd, null, null);
        }
        else if (documentationSource is not null)
        {
            if (documentationDest is null) f.Errors.Fatal("need to specify '-document-to' directory");
            var cd = DocumentationCompiler.CompileFromFile(s, documentationSource, null, documentationSitemap);
            if (cd is not null) DocumentationRenderer.AsHtml(s, documentationDest, cd, null, null);
        }
        else
        {
            ActOnTheTargets();
        }
        if (browserIndex && !f.Errors.HaveOccurred) WriteBrowserIndex();

        // Shutting down the modules does nothing.
        if (f.Errors.HaveOccurred) return 1;
        return 0;
    }

    /// <summary>Quiddity's: the work of <c>-browser-index</c>, after any build.</summary>
    private void WriteBrowserIndex()
    {
        var project = Supervisor.Supervisor.ProjectSetAtCommandLine(s);
        if (project is null)
        {
            f.Errors.Fatal("-browser-index needs a project, given with -project");
            return;
        }
        var P = Projects.Path(project)!;
        var M = Projects.MaterialsPath(project)!;
        try
        {
            var page = BrowserIndex.Write(f.HostPath(P), f.HostPath(M), destination =>
            {
                var set = Pathnames.FromText(Str.Literal(Path.Combine(BrowserIndex.ResourcesFolder, "Documentation").Replace('\\', '/')));
                var cd = DocumentationCompiler.CompileFromPath(s, set!, null, null);
                if (cd is not null)
                    DocumentationRenderer.AsHtml(s, Pathnames.FromText(Str.Literal(destination.Replace('\\', '/')))!, cd, null, null);
            });
            f.Print("Wrote the Index for browsers: open '%S'\n", Str.Literal(page.Replace('\\', '/')));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            f.Errors.WithText("could not write the Index for browsers: %S", Str.Literal(e.Message));
        }
    }

    private int Methodology() => dryRunMode ? BuildMethodologies.DryRunMethodology : BuildMethodologies.ShellMethodology;

    /// <summary>
    /// Completes the list of targets: those named at the command line are already in
    /// it; the project, however it was indicated, becomes both the supervisor's project
    /// and a target; and then come any search results for <c>-matching</c>.
    /// </summary>
    private void CompleteTheListOfTargets()
    {
        var L = ListOfTargets();
        InbuildCopy? D = null;
        var othersExist = false;
        foreach (var C in L)
        {
            if (C.Edition.Work.Genre == s.ProjectBundleGenre || C.Edition.Work.Genre == s.ProjectFileGenre) D = C;
            else othersExist = true;
        }
        if (!othersExist && D is not null)
        {
            if (D.LocationIfPath is not null) Supervisor.Supervisor.SetI7Bundle(s, D.LocationIfPath);
            if (D.LocationIfFile is not null) Supervisor.Supervisor.SetI7Source(s, D.LocationIfFile);
        }
        if ((s.UnsortedNests?.Count ?? 0) == 0 || (!othersExist && D is not null))
        {
            s.Explain(1, "(in absence of explicit -internal, inventing -internal %p)\n",
                Supervisor.Supervisor.DefaultInternalPath(s));
            if (pathToTools is not null) s.Explain(2, "(note that -tools is %p)\n", pathToTools);
            Supervisor.Supervisor.AddNest(s, Supervisor.Supervisor.DefaultInternalPath(s), Nests.InternalNestTag);
        }
        Supervisor.Supervisor.OptioneeringComplete(s, D, false, LoadPreform);
        foreach (var proj in f.Memory.LoopOver<InformProject>()) AddTarget(proj.AsCopy);
        var count = 0;
        foreach (var C in L)
            if (C.Edition.Work.Genre == s.ProjectBundleGenre || C.Edition.Work.Genre == s.ProjectFileGenre)
                count++;
        if (count > 1 && inbuildTask != InspectTtask)
            f.Errors.WithText("can only work on one project bundle at a time", null);
        if (Str.Len(filterText) > 0) AddSearchResultsAsTargets(filterText);
    }

    private void MakeHtml()
    {
        if (markdownFrom is not null)
            RTPPages.MakeOne(s, markdownModel, markdownFrom, markdownTo, markdownVariation);
        else if (markdownFromDir is not null)
            RTPPages.WorkThroughDirectory(s, markdownModel, markdownFromDir, markdownToDir, markdownVariation);
    }

    private void ActOnTheTargets()
    {
        Supervisor.Supervisor.GoOperational(s);
        var use = Methodology();
        BuildMethodology BM;
        if (pathToTools is not null) BM = BuildMethodologies.New(pathToTools, false, use);
        else
        {
            BM = BuildMethodologies.New(Pathnames.Up(pathToInbuild), true, use);
            // Quiddity: without -tools, the other tools are run within this process
            var inProcess = new InProcessTools(f, BM);
            configureTools?.Invoke(inProcess);
        }
        if (buildTraceMode) IncrementalBuild.EnableTrace(s);
        JsonValue? obj = null;
        if (jsonFileFormat) obj = Json.NewObject();
        var L = ListOfTargets();
        foreach (var C in L) CarryOutTheRequiredTaskOn(C, obj, BM);
        if (obj is not null)
        {
            ValidateJson(obj);
            if (jsonFileToOutput is not null)
            {
                var J = Streams.OpenToFile(f, jsonFileToOutput, TextEncoding.Utf8);
                if (J is null)
                    f.Errors.FatalWithFile("unable to open JSON file for output: %f", jsonFileToOutput);
                Json.Encode(J, obj);
                Streams.Close(J);
            }
            else
            {
                Json.Encode(f.StdOut, obj);
            }
        }
    }

    private void CarryOutTheRequiredTaskOn(InbuildCopy C, JsonValue? obj, BuildMethodology BM)
    {
        var OUT = f.StdOut;
        switch (inbuildTask)
        {
            case InspectTtask: Copies.Inspect(OUT, obj, C); break;
            case GraphTtask: Copies.ShowGraph(OUT, C); break;
            case UseNeedsTtask: Copies.ShowNeeds(OUT, C, true, false); break;
            case BuildNeedsTtask: Copies.ShowNeeds(OUT, C, false, false); break;
            case UseLocateTtask: Copies.ShowNeeds(OUT, C, true, true); break;
            case BuildLocateTtask: Copies.ShowNeeds(OUT, C, false, true); break;
            case ArchiveTtask:
                {
                    var c = 0;
                    foreach (var proj in f.Memory.LoopOver<InformProject>())
                    {
                        c++;
                        destinationNest = Projects.MaterialsNest(proj);
                    }
                    if (c == 0)
                        f.Errors.WithText("no -project in use, so ignoring -archive", null);
                    else if (c > 1)
                        f.Errors.WithText("multiple projects in use, so ignoring -archive", null);
                    else
                        Copies.Archive(OUT, C, destinationNest, BM);
                    break;
                }
            case ArchiveToTtask: Copies.Archive(OUT, C, destinationNest, BM); break;
            case UseMissingTtask: Copies.ShowMissing(OUT, C, true); break;
            case BuildMissingTtask: Copies.ShowMissing(OUT, C, false); break;
            case BuildTtask: Copies.Build(OUT, C, BM); break;
            case RebuildTtask: Copies.Rebuild(OUT, C, BM); break;
            case CopyToTtask: Copies.CopyTo(C, destinationNest, false, BM); break;
            case SyncToTtask: Copies.CopyTo(C, destinationNest, true, BM); break;
            case DocumentTtask:
                if (documentationDest is null) f.Errors.Fatal("need to specify '-document-to' directory");
                Copies.Document(C, documentationDest, documentationSitemap);
                break;
            case ModerniseTtask: Copies.Modernise(OUT, C); break;
        }
    }

    /// <summary>
    /// Loads Preform grammar for a language: the language bundle's own if <c>-internal</c>
    /// was used, and otherwise the coarser grammar in the installation of inbuild.
    /// </summary>
    private bool LoadPreform(InformLanguage L)
    {
        if (Supervisor.Supervisor.DashInternalWasUsed(s))
        {
            var F = Filenames.In(Quiddity.Supervisor.Languages.PathToBundle(L), Str.Literal("Syntax.preform"));
            return words.LoadPreform.Load(F, L) != 0;
        }
        var P = Pathnames.Down(pathToInbuild, Str.Literal("Tangled"));
        var S = Filenames.In(P, Str.Literal("Syntax.preform"));
        return words.LoadPreform.Load(S, null) != 0;
    }

    // ------------------------------------------------------------------------
    // Target list

    private void AddTarget(InbuildCopy toAdd)
    {
        targets ??= [];
        var found = false;
        foreach (var C in targets)
            if (C == toAdd)
                found = true;
        if (!found) targets.Add(toAdd);
    }

    /// <summary>The targets, sorted, as upstream sorts them with <c>qsort</c>.</summary>
    private List<InbuildCopy> ListOfTargets()
    {
        targets ??= [];
        if (targets.Count == 0) return targets;
        var sortedTargets = targets.ToArray();
        QSort.Sort(sortedTargets, Copies.Cmp);
        return [.. sortedTargets];
    }

    private void AddSearchResultsAsTargets(TextStream? reqText)
    {
        var errors = Str.New();
        var req = Requirements.FromText(s, reqText, errors);
        if (Str.Len(errors) > 0)
        {
            f.Errors.WithText("requirement malformed: %S", errors);
        }
        else
        {
            var L = new List<InbuildSearchResult>();
            Nests.SearchFor(s, req, Supervisor.Supervisor.SharedNestList(s), L);
            foreach (var R in L) AddTarget(R.Copy);
        }
    }

    private void AddDirectoryContentsTargets(Pathname? P)
    {
        var L = Directories.Listing(f, P);
        foreach (var entry in L)
        {
            var FILENAME = Str.New();
            f.WriteTo(FILENAME, "%p%c%S", P, Platform.FolderSeparator, entry);
            AddFileOrPathAsTarget(FILENAME, false);
        }
    }

    private InbuildCopy? FileOrPathToCopy(TextStream arg, bool throwingError)
    {
        var ext = Str.New();
        int pos = Str.Len(arg) - 1, dotpos = -1;
        while (pos >= 0)
        {
            var c = Str.GetAt(arg, pos);
            if (Platform.IsFolderSeparator(c)) break;
            if (c == '.') dotpos = pos;
            pos--;
        }
        if (dotpos >= 0) Str.Substr(ext, Str.At(arg, dotpos + 1), Str.End(arg));
        bool? directoryStatus = null;
        if (Platform.IsFolderSeparator(Str.GetLastChar(arg)))
        {
            Str.DeleteLastCharacter(arg);
            directoryStatus = true;
        }
        InbuildCopy? C = null;
        foreach (var G in f.Memory.LoopOver<InbuildGenre>())
            if (C is null)
                G.ClaimAsCopy?.Invoke(G, ref C, arg, ext, directoryStatus);
        if (C is null)
        {
            if (throwingError) f.Errors.WithText("unable to identify '%S'", arg);
            return null;
        }
        return C;
    }

    private void AddFileOrPathAsTarget(TextStream arg, bool throwingError)
    {
        var isFolder = Platform.IsFolderSeparator(Str.GetLastChar(arg));
        var C = FileOrPathToCopy(arg, throwingError);
        if (C is not null)
        {
            AddTarget(C);
        }
        else if (recursive && isFolder)
        {
            var P = Pathnames.FromText(arg);
            var L = Directories.Listing(f, P);
            foreach (var entry in L)
            {
                var FILENAME = Str.New();
                f.WriteTo(FILENAME, "%p%c%S", P, Platform.FolderSeparator, entry);
                AddFileOrPathAsTarget(FILENAME, throwingError);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Command line

    private void ReadTheCommandLine(IReadOnlyList<string> args)
    {
        var cl = f.CommandLine;
        cl.DeclareHeading("A simple build and package manager for the Inform tools.\n\nusage: inbuild [-TASK] TARGET1 TARGET2 ...\n");
        cl.DeclareSwitch(CopyToClsw, "copy-to", 2, "copy target(s) to nest X");
        cl.DeclareSwitch(SyncToClsw, "sync-to", 2, "forcibly copy target(s) to nest X, even if prior version already there");
        cl.DeclareBooleanSwitch(VersionsInFilenamesClsw, "versions-in-filenames", 1,
            "append _v number to destination filenames on -copy-to or -sync-to", true);
        cl.DeclareSwitch(BuildClsw, "build", 1, "incrementally build target(s)");
        cl.DeclareSwitch(CreateClsw, "create", 2, "create a new Inform project X, with source text to begin from");
        cl.DeclareSwitch(BrowserIndexClsw, "browser-index", 1,
            "write a copy of the project's Index which a web browser can show, into its materials folder");
        cl.DeclareSwitch(RebuildClsw, "rebuild", 1, "completely rebuild target(s)");
        cl.DeclareSwitch(InspectClsw, "inspect", 1, "show target(s) but take no action");
        cl.DeclareSwitch(GraphClsw, "graph", 1, "show dependency graph of target(s) but take no action");
        cl.DeclareSwitch(UseNeedsClsw, "use-needs", 1, "show all the extensions, kits and so on needed to use");
        cl.DeclareSwitch(BuildNeedsClsw, "build-needs", 1, "show all the extensions, kits and so on needed to build");
        cl.DeclareSwitch(UseLocateClsw, "use-locate", 1,
            "show file paths of all the extensions, kits and so on needed to use");
        cl.DeclareSwitch(BuildLocateClsw, "build-locate", 1,
            "show file paths of all the extensions, kits and so on needed to build");
        cl.DeclareSwitch(UseMissingClsw, "use-missing", 1,
            "show the extensions, kits and so on which are needed to use but missing");
        cl.DeclareSwitch(BuildMissingClsw, "build-missing", 1,
            "show the extensions, kits and so on which are needed to build but missing");
        cl.DeclareSwitch(ArchiveClsw, "archive", 1,
            "sync copies of all extensions, kits and so on needed for -project into Materials");
        cl.DeclareSwitch(ArchiveToClsw, "archive-to", 2, "sync copies of all extensions, kits and so on needed into nest X");
        cl.DeclareSwitch(ToolsClsw, "tools", 2, "make X the directory of intools executables");
        cl.DeclareBooleanSwitch(DryClsw, "dry", 1, "make this a dry run (print but do not execute shell commands)", false);
        cl.DeclareBooleanSwitch(BuildTraceClsw, "build-trace", 1, "show verbose reasoning during -build", false);
        cl.DeclareSwitch(MatchingClsw, "matching", 2, "apply to all works in nest(s) matching requirement X");
        cl.DeclareSwitch(ContentsOfClsw, "contents-of", 2, "apply to all targets in the directory X");
        cl.DeclareBooleanSwitch(RecursiveClsw, "recursive", 1,
            "run -contents-of recursively to look through subdirectories too", false);
        cl.DeclareSwitch(VerifyRegistryClsw, "verify-registry", 2,
            "verify roster.json metadata of registry in the directory X");
        cl.DeclareSwitch(BuildRegistryClsw, "build-registry", 2,
            "construct HTML menu pages for registry in the directory X");
        cl.DeclareSwitch(PreprocessHtmlClsw, "preprocess-html", 2, "construct HTML page based on X");
        cl.DeclareSwitch(PreprocessHtmlToClsw, "preprocess-html-to", 2, "set destination for -preprocess-html to be X");
        cl.DeclareSwitch(PreprocessAppClsw, "preprocess-app", 2,
            "use CSS suitable for app platform X (macos, windows, linux)");
        cl.DeclareBooleanSwitch(RepairClsw, "repair", 1, "quietly fix missing or incorrect extension metadata", true);
        cl.DeclareSwitch(ResultsClsw, "results", 2, "write HTML report file to X (for use within Inform GUI apps)");
        cl.DeclareBooleanSwitch(ConfirmedClsw, "confirmed", 1, "confirm installation in the Inform GUI apps", true);
        cl.DeclareBooleanSwitch(VerboseClsw, "verbose", 1, "equivalent to -verbosity=1", false);
        cl.DeclareNumericalSwitch(VerbosityClsw, "verbosity", 1,
            "how much explanation to print: lowest is 0 (default), highest is 3");
        cl.DeclareSwitch(JsonClsw, "json", 2, "write output of -inspect to a JSON file in X (or '-' for stdout)");
        cl.DeclareSwitch(ModerniseClsw, "modernise", 1, "update copies to the newest available format");

        cl.BeginGroup(AppManagementSuiteClsg,
            Str.Literal("for the use of the Inform GUI apps in managing extensions in materials folders"));
        cl.DeclareSwitch(InstallClsw, "install", 1, "install extension within the Inform GUI apps");
        cl.DeclareSwitch(UninstallClsw, "uninstall", 1, "remove extension within the Inform GUI apps");
        cl.DeclareSwitch(ModerniserClsw, "run-moderniser", 1, "like '-modernise' but for use within the Inform GUI apps only");
        cl.EndGroup();

        cl.BeginGroup(DocumentationSuiteClsg, Str.Literal("for generating extension or kit documentation"));
        cl.DeclareSwitch(DocumentClsw, "document", 1, "(re-)generate documentation on this within current project");
        cl.DeclareSwitch(DocumentFromClsw, "document-from", 2,
            "generate documentation from documentation in a single Markdown file X");
        cl.DeclareSwitch(DocumentSetClsw, "document-set", 2,
            "generate documentation from a full documentation set in the path X");
        cl.DeclareSwitch(DocumentSitemapClsw, "document-sitemap", 2,
            "use file X as the 'sitemap.txt' when generating documentation sets");
        cl.DeclareSwitch(DocumentToClsw, "document-to", 2, "divert generated documentation to directory X");
        cl.EndGroup();

        cl.BeginGroup(MarkdownSuiteClsg, Str.Literal("for generating HTML from Markdown"));
        cl.DeclareSwitch(MarkdownFromClsw, "markdown-from", 2, "generate HTML file from Markdown source file X");
        cl.DeclareSwitch(MarkdownToClsw, "markdown-to", 2, "set filename for single Markdown-generated HTML file to be X");
        cl.DeclareSwitch(MarkdownFromDirClsw, "markdown-from-dir", 2, "generate HTML files from all Markdown sources in X");
        cl.DeclareSwitch(MarkdownToDirClsw, "markdown-to-dir", 2, "generate HTML files from Markdown sources into X");
        cl.DeclareSwitch(MarkdownModelClsw, "markdown-model", 2,
            "use this model file when generating HTML from Markdown ('none' for none)");
        cl.DeclareSwitch(MarkdownVariationClsw, "markdown-variation", 2,
            "use dialect X of Markdown: 'CommonMark', 'GitHub', 'Inform', 'RTP'");
        cl.EndGroup();

        Supervisor.Supervisor.DeclareOptions(s);

        cl.Read(args, Option, Bareword);

        pathToInbuild = f.InstallationPath("INBUILD_PATH", Str.Literal("inbuild"));

        // Quiddity: without -internal, -tools, or inform7/Internal here, the resources are
        // those installed beside the executable, exactly as if given with -internal
        if (!Supervisor.Supervisor.DashInternalWasUsed(s) && pathToTools is null &&
            InstalledResources.Fallback(f) is { } installed)
            Supervisor.Supervisor.Option(s, Supervisor.Supervisor.InternalClsw, 0, Pathnames.ToText(installed));
    }

    /// <summary>Handles the options which the supervisor module does not, then passes every option to it.</summary>
    private void Option(int id, int val, TextStream? arg)
    {
        switch (id)
        {
            case BuildClsw: inbuildTask = BuildTtask; break;
            case RebuildClsw: inbuildTask = RebuildTtask; break;
            case InspectClsw: inbuildTask = InspectTtask; break;
            case GraphClsw: inbuildTask = GraphTtask; break;
            case UseNeedsClsw: inbuildTask = UseNeedsTtask; break;
            case BuildNeedsClsw: inbuildTask = BuildNeedsTtask; break;
            case UseLocateClsw: inbuildTask = UseLocateTtask; break;
            case BuildLocateClsw: inbuildTask = BuildLocateTtask; break;
            case DocumentClsw: inbuildTask = DocumentTtask; break;
            case ModerniseClsw: inbuildTask = ModerniseTtask; break;
            case CreateClsw: toCreate = Pathnames.FromText(arg); break;
            case BrowserIndexClsw: browserIndex = true; break;
            case ArchiveToClsw:
                destinationNest = Nests.New(Pathnames.FromText(arg));
                inbuildTask = ArchiveToTtask;
                break;
            case ArchiveClsw: inbuildTask = ArchiveTtask; break;
            case UseMissingClsw: inbuildTask = UseMissingTtask; break;
            case BuildMissingClsw: inbuildTask = BuildMissingTtask; break;
            case ToolsClsw:
                pathToTools = Pathnames.FromText(arg);
                Supervisor.Supervisor.SetToolsLocation(s, pathToTools);
                break;
            case MatchingClsw: filterText = Str.Duplicate(arg); break;
            case ContentsOfClsw:
                contentsOfUsed = true;
                AddDirectoryContentsTargets(Pathnames.FromText(arg));
                break;
            case RecursiveClsw:
                recursive = val != 0;
                if (contentsOfUsed) f.Errors.Fatal("-recursive must be used before -contents-of");
                break;
            case DryClsw: dryRunMode = val != 0; break;
            case BuildTraceClsw: buildTraceMode = val != 0; break;
            case CopyToClsw:
                inbuildTask = CopyToTtask;
                destinationNest = Nests.New(Pathnames.FromText(arg));
                break;
            case SyncToClsw:
                inbuildTask = SyncToTtask;
                destinationNest = Nests.New(Pathnames.FromText(arg));
                break;
            case VersionsInFilenamesClsw: Editions.SetCanonicalLeavesHaveVersions(s, val != 0); break;
            case VerifyRegistryClsw:
            case BuildRegistryClsw:
                selectedRegistry = Registries.New(s, Pathnames.FromText(arg));
                // Upstream calls exit(1) here
                if (!Registries.ReadRoster(selectedRegistry)) throw new FatalErrorException(1);
                if (id == BuildRegistryClsw) Registries.Build(selectedRegistry);
                break;
            case PreprocessHtmlToClsw:
                preprocessHtmlDestination = Pathnames.FromText(arg);
                break;
            case PreprocessAppClsw:
                preprocessHtmlApp = Str.Duplicate(arg);
                break;
            case PreprocessHtmlClsw:
                {
                    if (preprocessHtmlDestination is null)
                        f.Errors.Fatal("must specify -preprocess-html-to P to give destination path P first");
                    var F = Filenames.FromText(arg);
                    var T = Filenames.In(preprocessHtmlDestination, Filenames.GetLeafname(F));
                    Registries.PreprocessHtml(s, T, F, preprocessHtmlApp);
                    break;
                }
            case RepairClsw: s.RepairMode = val != 0; break;
            case InstallClsw: toInstall = FileOrPathToCopy(arg!, true); break;
            case UninstallClsw: toUninstall = FileOrPathToCopy(arg!, true); break;
            case ModerniserClsw: toModernise = FileOrPathToCopy(arg!, true); break;
            case ResultsClsw: ExtensionInstaller.SetFilename(s, Filenames.FromText(arg)); break;
            case ConfirmedClsw: confirmed = val != 0; break;
            case VerboseClsw: Supervisor.Supervisor.SetVerbosity(s, 1); break;
            case VerbosityClsw: Supervisor.Supervisor.SetVerbosity(s, val); break;
            case JsonClsw:
                jsonFileFormat = true;
                if (Str.Ne(arg, Str.Literal("-"))) jsonFileToOutput = Filenames.FromText(arg);
                break;
            case DocumentFromClsw: documentationSource = Filenames.FromText(arg); break;
            case DocumentSetClsw: documentationSet = Pathnames.FromText(arg); break;
            case DocumentSitemapClsw: documentationSitemap = Filenames.FromText(arg); break;
            case DocumentToClsw: documentationDest = Pathnames.FromText(arg); break;

            case MarkdownFromClsw: markdownFrom = Filenames.FromText(arg); break;
            case MarkdownToClsw: markdownTo = Filenames.FromText(arg); break;
            case MarkdownFromDirClsw: markdownFromDir = Pathnames.FromText(arg); break;
            case MarkdownToDirClsw: markdownToDir = Pathnames.FromText(arg); break;
            case MarkdownModelClsw: markdownModel = Filenames.FromText(arg); break;
            case MarkdownVariationClsw:
                if (Str.EqInsensitive(arg, Str.Literal("CommonMark")))
                    markdownVariation = f.Markdown.Variations.CommonMark;
                else if (Str.EqInsensitive(arg, Str.Literal("GitHub")))
                    markdownVariation = f.Markdown.Variations.GitHubFlavoredMarkdown;
                else if (Str.EqInsensitive(arg, Str.Literal("Inform")))
                    markdownVariation = f.Markdown.InformFlavoured.Variation();
                else if (Str.EqInsensitive(arg, Str.Literal("RTP")))
                    markdownVariation = RTPPages.RtpFlavouredMarkdown(s);
                else f.Errors.Fatal("unrecognised -markdown-variation");
                break;
        }
        Supervisor.Supervisor.Option(s, id, val, arg);
    }

    /// <summary>A command-line argument not subordinate to any switch is the name of a copy.</summary>
    private void Bareword(int id, TextStream arg) => AddFileOrPathAsTarget(arg, true);

    // ------------------------------------------------------------------------
    // JSON validation

    /// <summary>Checks that JSON output conforms to what the tool says it makes.</summary>
    private void ValidateJson(JsonValue obj)
    {
        var F = s.Html.InstalledFiles.Filename(InstalledFiles.InbuildJsonReqsIres);
        var D = Json.ReadRequirementsFile(f, null, F);
        var req = Json.LookUpRequirements(D, Str.Literal("inbuild-output"));
        var validationErrors = new List<TextStream>();
        if (!Json.Validate(obj, req, validationErrors))
            foreach (var err in validationErrors)
                f.WriteTo(f.StdErr, "warning: JSON generated did not validate: '%S'", err);
    }
}
