// Ported from Inform 7, inbuild/supervisor-module: Chapter 5/Project Services.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// The metadata for a project, however it is stored (upstream's <c>inform_project</c>).
/// Created through the object registry, since the tools loop over all projects.
/// </summary>
public sealed class InformProject : Allocated
{
    public InbuildCopy AsCopy { get; internal set; } = null!;

    /// <summary>Whether this is a stand-alone file, rather than a <c>.inform</c> project bundle.</summary>
    public bool StandAlone { get; internal set; }

    public InbuildNest MaterialsNestOf { get; internal set; } = null!;
    public List<InbuildNest> SearchList { get; } = [];
    public Filename? PrimarySource { get; internal set; }
    public Filename? PrimaryOutput { get; internal set; }
    public SemanticVersionNumber Version;
    public List<BuildVertex> SourceVertices { get; } = [];
    public List<JsonValue> KitNamesToInclude { get; } = [];
    public List<KitDependency> KitsToInclude { get; internal set; } = [];
    public TextStream? NameOfLanguageOfPlay { get; internal set; }
    public InformLanguage? LanguageOfPlay { get; internal set; }
    public TextStream? NameOfLanguageOfSyntax { get; internal set; }
    public InformLanguage? LanguageOfSyntax { get; internal set; }
    public TextStream? NameOfLanguageOfIndex { get; internal set; }
    public InformLanguage? LanguageOfIndex { get; internal set; }
    public BuildVertex? UnblorbedVertex { get; internal set; }
    public BuildVertex? BlorbedVertex { get; internal set; }
    public BuildVertex? ChosenBuildTarget { get; internal set; }
    public ParseNodeTree SyntaxTree { get; internal set; } = null!;
    public List<InformExtension> ExtensionsIncluded { get; } = [];
    public List<ElementActivation> Activations { get; } = [];
    public int FixRng { get; internal set; }
    public bool CompileForRelease { get; internal set; }
    public bool CompileOnly { get; internal set; }
}

/// <summary>A kit which a project depends on, and why (upstream's <c>kit_dependency</c>).</summary>
public sealed class KitDependency
{
    public InformKit Kit { get; internal set; } = null!;
    public InformLanguage? BecauseOfLanguage { get; internal set; }
    public InformKit? BecauseOfKit { get; internal set; }
}

public sealed partial class SupervisorModule
{
    /// <summary>Whether <c>-basic</c> was used (upstream's <c>forcible_basic_mode</c>).</summary>
    internal bool ForcibleBasicMode;

    /// <summary>The project whose source text is being read (upstream's <c>project_being_scanned</c>).</summary>
    internal InformProject? ProjectBeingScanned;
}

/// <summary>Behaviour specific to copies of either of the project genres (upstream's <c>Projects::</c>).</summary>
public static class Projects
{
    /// <summary>
    /// Called as soon as a new copy of a project genre is created: the project starts with
    /// bland placeholders, but its Materials nest, bibliographic sentence and JSON metadata
    /// are read now.
    /// </summary>
    public static void Scan(InbuildCopy? C)
    {
        if (C is null) InternalErrorException.Raise("no copy to scan", "inbuild/supervisor-module/Chapter 5/Project Services.w", 46);
        var s = C!.Supervisor;
        var proj = s.Foundation.Memory.Create<InformProject>();
        proj.AsCopy = C;
        Copies.SetMetadata(C, proj);
        proj.StandAlone = false;
        proj.Version = VersionNumbers.Null();
        proj.NameOfLanguageOfPlay = Str.Literal("English");
        proj.LanguageOfPlay = null;
        proj.NameOfLanguageOfSyntax = Str.Literal("English");
        proj.LanguageOfSyntax = null;
        proj.NameOfLanguageOfIndex = null;
        proj.LanguageOfIndex = null;
        proj.ChosenBuildTarget = null;
        proj.UnblorbedVertex = null;
        proj.BlorbedVertex = null;
        proj.FixRng = 0;
        proj.CompileForRelease = false;
        proj.CompileOnly = false;
        proj.SyntaxTree = Quiddity.Syntax.SyntaxTree.New(s.Syntax);
        var P = Path(proj);
        Pathname M;
        if (proj.AsCopy.LocationIfPath is not null)
            M = MaterialisePathname(s, Pathnames.Up(P), Pathnames.DirectoryName(P));
        else
            M = MaterialisePathname(s, P, Filenames.GetLeafname(proj.AsCopy.LocationIfFile));
        proj.MaterialsNestOf = Supervisor.AddNest(s, M, Nests.MaterialsNestTag);
        proj.PrimarySource = null;
        ScanBibliographicData(proj);
        var F = Filenames.In(M, Str.Literal("project_metadata.json"));
        if (TextFiles.Exists(s.Foundation, F))
        {
            JsonMetadata.ReadMetadataFile(C, F, null, null);
            if (C.MetadataRecord is not null)
            {
                var isValue = Json.LookUpObject(C.MetadataRecord, Str.Literal("is"));
                if (isValue is not null)
                {
                    var version = Json.LookUpObject(isValue, Str.Literal("version"));
                    if (version is not null) proj.Version = VersionNumbers.FromText(version.IfString);
                }
                var activates = Json.LookUpObject(C.MetadataRecord, Str.Literal("activates"));
                if (activates is not null)
                    foreach (var E in activates.IfList!)
                        Activation(proj, E.IfString, true);
                var deactivates = Json.LookUpObject(C.MetadataRecord, Str.Literal("deactivates"));
                if (deactivates is not null)
                    foreach (var E in deactivates.IfList!)
                        Activation(proj, E.IfString, false);
                // The project details are not used, at present
                var needs = Json.LookUpObject(C.MetadataRecord, Str.Literal("needs"));
                if (needs is not null)
                    foreach (var E in needs.IfList!)
                        ExtractThisRequirement(proj, C, E);
            }
        }
        else
        {
            var isObject = Json.NewObject();
            Json.ChangeObject(isObject, Str.Literal("type"), Json.NewString(Str.Literal("project")));
            Json.ChangeObject(isObject, Str.Literal("title"), Json.NewString(C.Edition.Work.Title));
            Json.ChangeObject(isObject, Str.Literal("author"), Json.NewString(C.Edition.Work.AuthorName));
            if (!VersionNumbers.IsNull(C.Edition.Version))
            {
                var v = Str.New();
                s.Foundation.WriteTo(v, "%v", C.Edition.Version);
                Json.ChangeObject(isObject, Str.Literal("version"), Json.NewString(v));
            }
            C.MetadataRecord = Json.NewObject();
            Json.AddToObject(C.MetadataRecord, Str.Literal("is"), isObject);
            s.Explain(2, "(no JSON metadata file found at %f)\n", F);
        }
    }

    private static void MetadataError(InbuildCopy C, string text)
    {
        var err = Str.New();
        C.Supervisor.Foundation.WriteTo(err, "%s", text);
        Copies.AttachError(C.Supervisor, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
    }

    private static void ExtractThisRequirement(InformProject proj, InbuildCopy C, JsonValue E)
    {
        var ifClause = Json.LookUpObject(E, Str.Literal("if"));
        var unlessClause = Json.LookUpObject(E, Str.Literal("unless"));
        if (ifClause is not null || unlessClause is not null)
            MetadataError(C, "a project's needs must be unconditional");
        var needClause = Json.LookUpObject(E, Str.Literal("need"));
        if (needClause is not null)
        {
            var needType = Json.LookUpObject(needClause, Str.Literal("type"));
            var needVersionRange = Json.LookUpObject(needClause, Str.Literal("version-range"));
            if (needVersionRange is not null)
                MetadataError(C, "version ranges on project dependencies are not yet implemented");
            if (Str.EqWideString(needType!.IfString, "kit"))
                proj.KitNamesToInclude.Add(needClause);
            else if (Str.EqWideString(needType.IfString, "extension"))
            {
            }
            else
                MetadataError(C, "a project can only have kits or extensions as dependencies");
        }
    }

    /// <summary>Records that a language element should be activated or deactivated.</summary>
    public static void Activation(InformProject proj, TextStream? name, bool act) =>
        proj.Activations.Add(new ElementActivation { ElementName = Str.Duplicate(name), Activate = act });

    /// <summary>
    /// The Materials folder, which sits alongside the project and has the same name, but
    /// ending <c>.materials</c> instead of <c>.inform</c>.
    /// </summary>
    public static Pathname MaterialisePathname(SupervisorModule s, Pathname? inPath, TextStream? leaf)
    {
        var mf = Str.New();
        s.Foundation.WriteTo(mf, "%S", leaf);
        var i = Str.Len(mf) - 1;
        while (i > 0 && Str.GetAt(mf, i) != '.') i--;
        if (i > 0)
        {
            Str.Truncate(mf, i);
            s.Foundation.WriteTo(mf, ".materials");
        }
        return Pathnames.Down(inPath, mf);
    }

    /// <summary>Rewrites (or creates) the project's JSON metadata, optionally including its licence details.</summary>
    public static void UpdateMetadata(InformProject proj, bool writeLegal, TextStream? forceJsonWrite)
    {
        var C = proj.AsCopy;
        var f = C.Supervisor.Foundation;
        if (writeLegal)
            Json.ChangeObject(C.MetadataRecord, Str.Literal("rights"), Licences.ToJson(C.Licence));
        var F = Filenames.In(MaterialsPath(proj), Str.Literal("project_metadata.json"));
        if (TextFiles.Exists(proj.AsCopy.Supervisor.Foundation, F))
        {
            var OUT = Streams.OpenToFile(proj.AsCopy.Supervisor.Foundation, F, TextEncoding.Utf8);
            if (OUT is null)
            {
                MetadataError(C, "extension metadata file 'project_metadata.json' was missing " +
                    "or incorrect, and I was unable to write a better one");
            }
            else
            {
                Json.Encode(OUT, C.MetadataRecord);
                Streams.Close(OUT);
                f.WriteTo(f.StdErr, "(Writing JSON metadata file to %f, because %S)\n", F, forceJsonWrite);
            }
        }
    }

    /// <summary>True for a project arising from a single file, false for one in a <c>.inform</c> bundle.</summary>
    public static bool StandAlone(InformProject? proj) => proj is not null && proj.StandAlone;

    /// <summary>
    /// The bundle of a project made by the GUI apps; or, for a loose file of source text,
    /// the directory containing it.
    /// </summary>
    public static Pathname? Path(InformProject? proj)
    {
        if (proj is null) return null;
        if (proj.AsCopy.LocationIfPath is not null) return proj.AsCopy.LocationIfPath;
        return Filenames.Up(proj.AsCopy.LocationIfFile);
    }

    public static Pathname BuildPath(InformProject? proj) => Pathnames.Down(Path(proj), Str.Literal("Build"));

    public static InbuildNest? MaterialsNest(InformProject? proj) => proj?.MaterialsNestOf;

    public static Pathname? MaterialsPath(InformProject? proj) => proj?.MaterialsNestOf.Location;

    /// <summary>
    /// The project's search list of nests: its own Materials nest, then the shared nests.
    /// It is created on demand, for timing reasons.
    /// </summary>
    /// <remarks>
    /// Upstream gives the shared nests when there is no project; that needs the module,
    /// which is <see cref="NestList(SupervisorModule, InformProject?)"/>.
    /// </remarks>
    public static List<InbuildNest> NestList(InformProject? proj)
    {
        if (proj is null) InternalErrorException.Raise("no project: use Projects.NestList(s, null)");
        var s = proj!.AsCopy.Supervisor;
        Supervisor.RunOnlyFromPhase(s, Supervisor.NestedInbuildPhase);
        if (proj.SearchList.Count == 0)
        {
            proj.SearchList.Add(proj.MaterialsNestOf);
            foreach (var N in Supervisor.SharedNestList(s)) proj.SearchList.Add(N);
        }
        return proj.SearchList;
    }

    /// <summary>The search list for a project, or the shared nests if there is none.</summary>
    public static List<InbuildNest> NestList(SupervisorModule s, InformProject? proj) =>
        proj is null ? Supervisor.SharedNestList(s) : NestList(proj);

    public static void AddLanguageExtensionNest(InformProject proj)
    {
        if (proj.LanguageOfPlay is not null && proj.LanguageOfPlay.BelongsTo is not null)
        {
            var E = proj.LanguageOfPlay.BelongsTo;
            var N = Extensions.MaterialsNest(E);
            if (N is not null) proj.SearchList.Add(N);
        }
    }

    public static void AddStandardRulesNest(InformProject proj)
    {
        var s = proj.AsCopy.Supervisor;
        var SR = Extensions.FindByName(s, Str.Literal("Standard Rules"), Str.Literal("Graham Nelson"),
            NestList(proj), null);
        if (SR is not null)
        {
            var N = Extensions.MaterialsNest(SR);
            if (N is not null) proj.SearchList.Add(N);
        }
        else
        {
            s.Foundation.Log("Unable to locate Standard Rules\n");
        }
    }

    public static void AddBasicInformNest(InformProject proj)
    {
        var s = proj.AsCopy.Supervisor;
        var SR = Extensions.FindByName(s, Str.Literal("Basic Inform"), Str.Literal("Graham Nelson"),
            NestList(proj), null);
        if (SR is not null)
        {
            var N = Extensions.MaterialsNest(SR);
            if (N is not null) proj.SearchList.Add(N);
        }
        else
        {
            s.Foundation.Log("Unable to locate Basic Inform\n");
        }
    }

    /// <summary>The project of a copy of either of the two project genres.</summary>
    public static InformProject? FromCopy(InbuildCopy? C) =>
        ProjectBundleManager.FromCopy(C) ?? ProjectFileManager.FromCopy(C);

    // ------------------------------------------------------------------------
    // Files of source text

    public static void SetPrimarySource(InformProject proj, Filename? F) => proj.PrimarySource = F;

    public static Filename? GetPrimarySource(InformProject proj) => proj.PrimarySource;

    /// <summary>
    /// The vertices in the build graph for the source files, made on demand: the file set
    /// at the command line, if any, and otherwise the traditional <c>story.ni</c>.
    /// </summary>
    public static List<BuildVertex>? Source(InformProject? proj)
    {
        if (proj is null) return null;
        var s = proj.AsCopy.Supervisor;
        if (proj.SourceVertices.Count == 0)
        {
            if (proj.PrimarySource is not null)
            {
                var S = Graphs.FileVertex(s, proj.PrimarySource);
                S.SourceSource = Str.Literal("your source text");
                proj.SourceVertices.Add(S);
            }
        }
        if (proj.SourceVertices.Count == 0)
        {
            var F = proj.AsCopy.LocationIfFile;
            if (proj.AsCopy.LocationIfPath is not null)
                F = Filenames.In(Pathnames.Down(proj.AsCopy.LocationIfPath, Str.Literal("Source")),
                    Str.Literal("story.ni"));
            var S = Graphs.FileVertex(s, F);
            S.SourceSource = Str.Literal("your source text");
            proj.SourceVertices.Add(S);
        }
        return proj.SourceVertices;
    }

    /// <summary>Adds a source file named by a heading, in the <c>Source</c> subdirectory of the Materials folder.</summary>
    public static void AddHeadingSource(InformProject proj, TextStream? path)
    {
        Pathname? P = null;
        if (proj.AsCopy.LocationIfPath is not null)
            P = Pathnames.Down(MaterialsPath(proj), Str.Literal("Source"));
        if (P is not null)
        {
            var S = Graphs.FileVertex(proj.AsCopy.Supervisor, Filenames.In(P, path));
            S.SourceSource = Str.Duplicate(path);
            proj.SourceVertices.Add(S);
        }
    }

    /// <summary>Whether a source file belongs to the project.</summary>
    public static bool DrawsFromSourceFile(InformProject? proj, SourceFile? sf)
    {
        if (proj is null) return false;
        var L = Source(proj);
        if (L is null) return false;
        foreach (var S in L)
            if (sf == S.AsSourceFile)
                return true;
        return false;
    }

    // ------------------------------------------------------------------------
    // Version

    public static SemanticVersionNumber GetVersion(InformProject? proj) =>
        proj is null ? VersionNumbers.Null() : proj.Version;

    // ------------------------------------------------------------------------
    // The project's languages

    /// <summary>The "language of play", in which dialogue is printed and parsed at run-time.</summary>
    public static InformLanguage? GetLanguageOfPlay(InformProject? proj) => proj?.LanguageOfPlay;

    /// <summary>The "language of index", in which the Index of a project is written.</summary>
    public static void SetLanguageOfIndex(InformProject? proj, InformLanguage? L)
    {
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 5/Project Services.w", 435);
        proj!.LanguageOfIndex = L;
    }

    public static InformLanguage? GetLanguageOfIndex(InformProject? proj) => proj?.LanguageOfIndex;

    /// <summary>The "language of syntax", in which the source text is written.</summary>
    public static InformLanguage? GetLanguageOfSyntax(InformProject? proj) => proj?.LanguageOfSyntax;

    /// <summary>
    /// Sets the languages of play, syntax and index, once only, from the names found by
    /// <see cref="ScanBibliographicData"/>.
    /// </summary>
    public static void SetLanguages(InformProject? proj)
    {
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 5/Project Services.w", 458);
        var s = proj!.AsCopy.Supervisor;
        var name = proj.NameOfLanguageOfSyntax;
        var L = Languages.FindFor(s, name, NestList(proj));
        if (L is not null)
        {
            if (Languages.Supports(L, Languages.WrittenLsupport))
            {
                proj.LanguageOfSyntax = L;
                AddLanguageExtensionNest(proj);
            }
            else
            {
                LanguageDeficient(proj, "this project asks to be 'written in' a language which does not support that");
            }
        }
        else
        {
            NeedLanguage(proj, name);
        }

        name = proj.NameOfLanguageOfPlay;
        L = Languages.FindFor(s, name, NestList(proj));
        if (L is not null)
        {
            if (Languages.Supports(L, Languages.PlayedLsupport))
            {
                proj.LanguageOfPlay = L;
                AddLanguageExtensionNest(proj);
            }
            else
            {
                LanguageDeficient(proj, "this project asks to be 'played in' a language which does not support that");
            }
        }
        else
        {
            NeedLanguage(proj, name);
        }

        if (Str.Len(proj.NameOfLanguageOfIndex) == 0)
        {
            proj.LanguageOfIndex = proj.LanguageOfSyntax;
        }
        else
        {
            name = proj.NameOfLanguageOfIndex;
            L = Languages.FindFor(s, name, NestList(proj));
            if (L is not null)
            {
                if (Languages.Supports(L, Languages.IndexedLsupport))
                {
                    proj.LanguageOfIndex = L;
                    AddLanguageExtensionNest(proj);
                }
                else
                {
                    LanguageDeficient(proj, "this project asks to be 'indexed in' a language which does not support that");
                }
            }
            else
            {
                NeedLanguage(proj, name);
            }
        }
    }

    private static void LanguageDeficient(InformProject proj, string text)
    {
        var err = Str.New();
        proj.AsCopy.Supervisor.Foundation.WriteTo(err, "%s", text);
        Copies.AttachError(proj.AsCopy.Supervisor, proj.AsCopy, CopyErrors.NewT(CopyErrors.LanguageDeficientCe, -1, err));
    }

    private static void NeedLanguage(InformProject proj, TextStream? name)
    {
        var s = proj.AsCopy.Supervisor;
        var RV = Graphs.ReqVertex(s, Requirements.AnyVersionOf(Works.New(s.LanguageGenre, name, Str.Literal(""))));
        Graphs.NeedThisToBuild(proj.AsCopy.Vertex, RV);
    }

    // ------------------------------------------------------------------------
    // Miscellaneous metadata

    /// <summary>Transfers command-line options into settings for this project, and sets its languages.</summary>
    public static void SetCompilationOptions(InformProject proj, bool r, bool co, int rng)
    {
        proj.CompileForRelease = r;
        proj.CompileOnly = co;
        proj.FixRng = rng;
        SetLanguages(proj);
    }

    public static bool CurrentlyReleasing(InformProject? proj) => proj is not null && proj.CompileForRelease;

    // ------------------------------------------------------------------------
    // Kit dependencies

    /// <summary>
    /// Adds a dependency on a kit, if the project does not already have one, returning
    /// true if the kit can be found.
    /// </summary>
    public static bool AddKitDependency(InformProject project, TextStream? kitName, InformLanguage? becauseOfLanguage,
        InformKit? becauseOfKit, InbuildRequirement? req, List<InbuildNest>? nests)
    {
        var s = project.AsCopy.Supervisor;
        if (UsesKit(project, kitName)) return true;
        nests ??= NestList(project);
        var K = Kits.FindByName(s, kitName, nests, req);
        if (K is not null)
        {
            project.KitsToInclude.Add(new KitDependency
            {
                Kit = K,
                BecauseOfLanguage = becauseOfLanguage,
                BecauseOfKit = becauseOfKit,
            });
            return true;
        }
        var RV = Graphs.ReqVertex(s,
            Requirements.AnyVersionOf(Works.NewRaw(s.KitGenre, kitName, Str.Literal(""))));
        Graphs.NeedThisToBuild(project.AsCopy.Vertex, RV);
        s.Foundation.Log("Required but could not find kit %S\n", kitName);
        return false;
    }

    /// <summary>Whether the project uses the kit of this name.</summary>
    public static bool UsesKit(InformProject project, TextStream? name)
    {
        foreach (var kd in project.KitsToInclude)
            if (Str.Eq(kd.Kit.AsCopy.Edition.Work.Title, name))
                return true;
        return false;
    }

    public static void EnterForcibleBasicMode(SupervisorModule s) => s.ForcibleBasicMode = true;

    /// <summary>
    /// Decides which kits are included: those of the standard set and of the JSON
    /// metadata, then those required by "if this then that" rules, sorted by priority.
    /// </summary>
    public static void FinaliseKitDependencies(InformProject project)
    {
        var s = project.AsCopy.Supervisor;
        var f = s.Foundation;
        // Add dependencies for the standard kits
        AddBasicInformNest(project);
        var noWordFromJson = true;
        foreach (var need in project.KitNamesToInclude)
        {
            var needTitle = Json.LookUpObject(need, Str.Literal("title"));
            var work = Works.NewRaw(s.KitGenre, needTitle!.IfString, Str.Literal(""));
            var needVersion = Json.LookUpObject(need, Str.Literal("version"));
            InbuildRequirement req;
            if (needVersion is not null)
                req = Requirements.New(work,
                    VersionNumberRanges.CompatibilityRange(VersionNumbers.FromText(needVersion.IfString)));
            else
                req = Requirements.AnyVersionOf(work);
            AddKitDependency(project, needTitle.IfString, null, null, req, null);
        }
        if (project.KitsToInclude.Count > 0) noWordFromJson = false;
        AddKitDependency(project, Str.Literal("BasicInformKit"), null, null, null, null);

        if (TargetVMs.Is16Bit(Supervisor.CurrentVM(s)))
            AddKitDependency(project, Str.Literal("Architecture16Kit"), null, null, null, null);
        else
            AddKitDependency(project, Str.Literal("Architecture32Kit"), null, null, null, null);

        var L = project.LanguageOfPlay;
        if (L is not null)
            Languages.AddKitDependenciesToProject(L, project);
        else
            Copies.AttachError(s, project.AsCopy,
                CopyErrors.NewT(CopyErrors.LanguageUnavailableCe, -1, project.NameOfLanguageOfPlay));
        if (noWordFromJson && !s.ForcibleBasicMode)
        {
            AddStandardRulesNest(project);
            AddKitDependency(project, Str.Literal("CommandParserKit"), null, null, null, null);
        }

        PerformIfThisThenThat(project, true);
        PerformIfThisThenThat(project, false);

        // Sort the kit dependency list into priority order
        var sorted = new List<KitDependency>();
        for (var p = 0; p < 100; p++)
            foreach (var kd in project.KitsToInclude)
                if (kd.Kit.Priority == p)
                    sorted.Add(kd);
        project.KitsToInclude = sorted;

        // Log what the dependencies actually were
        foreach (var kd in project.KitsToInclude)
            f.Log("Using Inform kit '%S' (priority %d).\n", kd.Kit.AsCopy.Edition.Work.Title, kd.Kit.Priority);

        // Police forcible basic mode
        if (s.ForcibleBasicMode)
        {
            var basic = true;
            foreach (var kd in project.KitsToInclude)
                if (Str.EqWideString(kd.Kit.AsCopy.Edition.Work.Title, "CommandParserKit") ||
                    Str.EqWideString(kd.Kit.AsCopy.Edition.Work.Title, "WorldModelKit") ||
                    Str.EqWideString(kd.Kit.AsCopy.Edition.Work.Title, "DialogueKit"))
                    basic = false;
            if (!basic)
                MetadataError(project.AsCopy, "the project_metadata.json file shows this cannot be built in basic mode");
        }
    }

    /// <summary>
    /// Applies the kits' "if this then that" rules until nothing changes. As upstream's
    /// loop over the list, this sees kits added to the list while it runs.
    /// </summary>
    private static void PerformIfThisThenThat(InformProject project, bool parity)
    {
        var changesMade = true;
        while (changesMade)
        {
            changesMade = false;
            for (var i = 0; i < project.KitsToInclude.Count; i++)
                if (Kits.PerformIttt(project.KitsToInclude[i].Kit, project, parity))
                    changesMade = true;
        }
    }

    // ------------------------------------------------------------------------
    // Things to do with kits

    /// <summary>Loads the built-in kinds defined by every kit the project includes (for the core module).</summary>
    public static void LoadBuiltInKindConstructors(InformProject project)
    {
        foreach (var kd in project.KitsToInclude)
            Kits.LoadBuiltInKindConstructors(kd.Kit);
    }

    /// <summary>Activates the language elements the project and its kits ask for.</summary>
    public static void ActivateElements(InformProject project)
    {
        var s = project.AsCopy.Supervisor;
        var f = s.Foundation;
        var features = s.Arch.Features;
        features.ActivateBareMinimum();
        foreach (var EA in project.Activations)
        {
            var P = features.FromName(EA.ElementName);
            if (P is null)
            {
                var err = Str.New();
                f.WriteTo(err, "project metadata refers to unknown compiler feature '%S'", EA.ElementName);
                Copies.AttachError(s, project.AsCopy, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
            }
            else
            {
                if (EA.Activate) features.Activate(P);
                else if (!features.Deactivate(P))
                {
                    var err = Str.New();
                    f.WriteTo(err, "project metadata asks to deactivate mandatory compiler feature '%S'",
                        EA.ElementName);
                    Copies.AttachError(s, project.AsCopy, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
                }
            }
        }
        foreach (var kd in project.KitsToInclude.ToArray())
            Kits.ActivateElements(kd.Kit);
        f.Log("Included by the end of the kit stage: ");
        features.List(f.DebugLog, true, null);
        f.Log("\n");
    }

    public static void ActivateExtensionElements(InformProject project)
    {
        var s = project.AsCopy.Supervisor;
        var f = s.Foundation;
        var features = s.Arch.Features;
        foreach (var ext in project.ExtensionsIncluded.ToArray())
            Extensions.ActivateElements(ext, project);
        foreach (var kd in project.KitsToInclude.ToArray())
            Kits.ActivateElements(kd.Kit);

        f.Log("Included by the end of the extension stage: ");
        features.List(f.DebugLog, true, null);
        f.Log("\n");
        f.Log("Excluded: ");
        features.List(f.DebugLog, false, null);
        f.Log("\n");
    }

    /// <summary>Whether one of the kits already defines the <c>Main</c> function.</summary>
    public static bool MainDefined(InformProject project)
    {
        foreach (var kd in project.KitsToInclude)
            if (kd.Kit.DefinesMain)
                return true;
        return false;
    }

    /// <summary>The layout specification for the project's Index: the last kit to give one wins.</summary>
    public static TextStream? IndexStructure(InformProject project)
    {
        TextStream? I = null;
        foreach (var kd in project.KitsToInclude)
            if (kd.Kit.IndexStructure is not null)
                I = kd.Kit.IndexStructure;
        return I;
    }

    /// <summary>The kit of this name used by the project, if any.</summary>
    public static InformKit? GetLinkedKit(InformProject project, TextStream? name)
    {
        foreach (var kd in project.KitsToInclude)
        {
            var kit = kd.Kit;
            if (Str.EqInsensitive(kit.AsCopy.Edition.Work.Title, name))
                return kit;
        }
        return null;
    }

    /// <summary>Every configuration symbol of every kit the project uses.</summary>
    public static List<KitConfiguration> ListOfKitConfigurations(InformProject project)
    {
        var L = new List<KitConfiguration>();
        foreach (var kd in project.KitsToInclude)
            foreach (var kc in kd.Kit.Configurations)
                L.Add(kc);
        return L;
    }

    /// <summary>
    /// Writes the source text with which every project is prefixed, such as "Include Basic
    /// Inform by Graham Nelson.", as each kit asks.
    /// </summary>
    public static void EarlySourceText(TextStream? OUT, InformProject project)
    {
        foreach (var kd in project.KitsToInclude)
            Kits.EarlySourceText(OUT, kd.Kit);
    }

    /// <summary>
    /// The kits to link, as requirements for the pipeline module, made by
    /// <paramref name="newRequirement"/> from each kit's location and attachment point
    /// (upstream's code under <c>#ifdef PIPELINE_MODULE</c>, which calls
    /// <c>LoadBinaryKitsStage::new_requirement</c>).
    /// </summary>
    public static List<T> ListOfAttachmentInstructions<T>(InformProject project,
        Func<Pathname?, TextStream, T> newRequirement)
    {
        var requirementsList = new List<T>();
        foreach (var kd in project.KitsToInclude)
        {
            var K = kd.Kit;
            requirementsList.Add(newRequirement(K.AsCopy.LocationIfPath, K.AttachmentPoint));
        }
        return requirementsList;
    }

    // ------------------------------------------------------------------------
    // File to write to

    public static void SetPrimaryOutput(InformProject proj, Filename? F) => proj.PrimaryOutput = F;

    public static Filename GetPrimaryOutput(InformProject proj)
    {
        if (proj.PrimaryOutput is not null) return proj.PrimaryOutput;
        if (proj.StandAlone)
            return Filenames.SetExtension(proj.PrimarySource!,
                TargetVMs.GetTranspiledExtension(Supervisor.CurrentVM(proj.AsCopy.Supervisor)));
        var buildFolder = BuildPath(proj);
        return Filenames.In(buildFolder, Str.Literal("auto.inf"));
    }

    // ------------------------------------------------------------------------
    // Detecting dialogue

    /// <summary>
    /// Called by the syntax module the moment any dialogue matter is found: the project
    /// then depends on DialogueKit, which activates the dialogue feature.
    /// </summary>
    public static void DialoguePresent(SupervisorModule s)
    {
        var project = s.ProjectBeingScanned;
        if (project is not null)
        {
            AddKitDependency(project, Str.Literal("DialogueKit"), null, null, null, null);
            ActivateElements(project);
        }
    }

    // ------------------------------------------------------------------------
    // The full graph

    /// <summary>
    /// Constructs the project's graph: upstream of its vertex, the chain of ways to build or
    /// release it; downstream, its source text, kits and languages.
    /// </summary>
    public static void ConstructGraph(InformProject? proj)
    {
        if (proj is null) return;
        if (proj.ChosenBuildTarget is null)
        {
            var s = proj.AsCopy.Supervisor;
            FinaliseKitDependencies(proj);
            s.ProjectBeingScanned = proj;
            Copies.GetSourceText(proj.AsCopy, Str.Literal("graphing project"));
            s.ProjectBeingScanned = null;
            var V = proj.AsCopy.Vertex;
            ConstructTheGraphUpstream(proj, V);
            ConstructTheGraphDownstream(proj, V);
            CheckExtensionVersions(proj);
        }
    }

    /// <summary>
    /// The chain upstream of the project's vertex V:
    /// <c>Blorb package --&gt; Story file --&gt; I6 file --&gt; Inter in memory --&gt; Project</c>,
    /// and the chosen build target in it.
    /// </summary>
    private static void ConstructTheGraphUpstream(InformProject proj, BuildVertex V)
    {
        var s = proj.AsCopy.Supervisor;
        var f = s.Foundation;
        var VM = Supervisor.CurrentVM(s);
        var infF = GetPrimaryOutput(proj);

        // vertex for the inter code put together in memory
        var interV = Graphs.FileVertex(s, infF);
        Graphs.NeedThisToBuild(interV, V);
        BuildSteps.Attach(interV, s.CompileUsingInform7Skill, proj.CompileForRelease, VM, null, proj.AsCopy);

        // vertex for the final code file code-generated from that
        var infV = Graphs.FileVertex(s, infF);
        infV.AlwaysBuildDependencies = true;
        Graphs.NeedThisToBuild(infV, interV);
        BuildSteps.Attach(infV, s.CodeGenerateUsingInterSkill, proj.CompileForRelease, VM, null, proj.AsCopy);

        if (Str.EqWideString(TargetVMs.Family(VM), "Inform6"))
        {
            var buildFolder = BuildPath(proj);

            var storyFileLeafname = Str.New();
            f.WriteTo(storyFileLeafname, "output.%S", TargetVMs.GetUnblorbedExtension(VM));
            var unblorbedF = Filenames.In(buildFolder, storyFileLeafname);
            proj.UnblorbedVertex = Graphs.FileVertex(s, unblorbedF);
            Graphs.NeedThisToBuild(proj.UnblorbedVertex, infV);
            BuildSteps.Attach(proj.UnblorbedVertex, s.CompileUsingInform6Skill, proj.CompileForRelease, VM, null,
                proj.AsCopy);

            var storyFileLeafname2 = Str.New();
            f.WriteTo(storyFileLeafname2, "output.%S", TargetVMs.GetBlorbedExtension(VM));
            var blorbedF = Filenames.In(buildFolder, storyFileLeafname2);
            proj.BlorbedVertex = Graphs.FileVertex(s, blorbedF);
            proj.BlorbedVertex.AlwaysBuildThis = true;
            Graphs.NeedThisToBuild(proj.BlorbedVertex, proj.UnblorbedVertex);
            BuildSteps.Attach(proj.BlorbedVertex, s.PackageUsingInblorbSkill, proj.CompileForRelease, VM, null,
                proj.AsCopy);

            if (proj.CompileOnly)
            {
                proj.ChosenBuildTarget = infV;
                infV.AlwaysBuildThis = true;
            }
            else if (proj.CompileForRelease) proj.ChosenBuildTarget = proj.BlorbedVertex;
            else proj.ChosenBuildTarget = proj.UnblorbedVertex;
        }
        else
        {
            proj.ChosenBuildTarget = infV;
            infV.AlwaysBuildThis = true;
        }
    }

    /// <summary>
    /// The graph downstream of the project's vertex: its source text, kits and languages.
    /// (Its extensions were added when its source text was read.)
    /// </summary>
    private static void ConstructTheGraphDownstream(InformProject proj, BuildVertex V)
    {
        foreach (var S in Source(proj)!)
            Graphs.NeedThisToBuild(V, S);
        foreach (var kd in proj.KitsToInclude)
            if (kd.BecauseOfKit is null && kd.BecauseOfLanguage is null)
                GraphDependentKit(proj, V, kd, false);
        var L = proj.LanguageOfPlay;
        if (L is not null) GraphDependentLanguage(proj, V, L, false);
        L = proj.LanguageOfSyntax;
        if (L is not null) GraphDependentLanguage(proj, V, L, false);
        L = proj.LanguageOfIndex;
        if (L is not null) GraphDependentLanguage(proj, V, L, false);
    }

    /// <summary>If A uses B which uses C, the dependencies are A -&gt; B -&gt; C, not A -&gt; B and A -&gt; C.</summary>
    public static void GraphDependentKit(InformProject proj, BuildVertex V, KitDependency kd, bool use)
    {
        var s = proj.AsCopy.Supervisor;
        var KV = kd.Kit.AsCopy.Vertex;
        if (use) Graphs.NeedThisToUse(V, KV);
        else Graphs.NeedThisToBuild(V, KV);
        foreach (var req in kd.Kit.Extensions)
            Kits.AddExtensionDependency(s, KV, req);
        foreach (var kd2 in proj.KitsToInclude)
            if (kd2.BecauseOfKit == kd.Kit && kd2.BecauseOfLanguage is null)
                GraphDependentKit(proj, KV, kd2, true);
    }

    public static void GraphDependentLanguage(InformProject proj, BuildVertex V, InformLanguage L, bool use)
    {
        var LV = L.AsCopy.Vertex;
        if (use) Graphs.NeedThisToUse(V, LV);
        else Graphs.NeedThisToBuild(V, LV);
        foreach (var kd2 in proj.KitsToInclude)
            if (kd2.BecauseOfKit is null && kd2.BecauseOfLanguage == L)
                GraphDependentKit(proj, LV, kd2, true);
    }

    /// <summary>
    /// Checks each extension downstream against the intersection of all the version
    /// requirements placed on it, since it may have been included twice, for different
    /// reasons, with requirements which cannot both be met.
    /// </summary>
    public static void CheckExtensionVersions(InformProject proj) => CheckExtensionVersionsD(proj, proj.AsCopy.Vertex);

    public static void CheckExtensionVersionsD(InformProject proj, BuildVertex V)
    {
        var s = proj.AsCopy.Supervisor;
        if (V.AsCopy is not null && V.AsCopy.Edition.Work.Genre == s.ExtensionGenre)
        {
            var E = Extensions.FromCopy(V.AsCopy);
            if (!Extensions.Satisfies(E))
            {
                var CE = CopyErrors.NewT(CopyErrors.SyntaxCe, CopyErrors.ExtVersionTooLowSynerror,
                    Str.Literal("two incompatible versions"));
                CopyErrors.SupplyNode(CE, Extensions.GetInclusionSentence(E));
                Copies.AttachError(s, proj.AsCopy, CE);
            }
        }
        foreach (var W in V.BuildEdges)
            CheckExtensionVersionsD(proj, W);
        foreach (var W in V.UseEdges)
            CheckExtensionVersionsD(proj, W);
    }

    // ------------------------------------------------------------------------
    // Reading the source text

    /// <summary>
    /// Reads the source text of a project into its syntax tree, whose large-scale structure
    /// is: implied inclusions, then the source text from each file, then invented
    /// sentences, each under a level 0 heading. Include... sentences are then expanded.
    /// </summary>
    public static void ReadSourceTextFor(InformProject proj)
    {
        var s = proj.AsCopy.Supervisor;
        var E = Languages.FindFor(s, Str.Literal("English"), NestList(proj));
        if (E is null) return;
        Languages.ReadPreformDefinition(E, proj.SearchList);
        if (proj.LanguageOfSyntax is not null && proj.LanguageOfSyntax != E)
        {
            if (!Languages.ReadPreformDefinition(proj.LanguageOfSyntax, proj.SearchList))
            {
                var CE = CopyErrors.NewT(CopyErrors.SyntaxCe, CopyErrors.UnavailableLOSSynerror,
                    proj.LanguageOfSyntax.AsCopy.Edition.Work.Title);
                Copies.AttachError(s, proj.AsCopy, CE);
            }
        }
        Sentences.SetStartOfSource(s.Syntax.Sfsm, -1);

        FirstAnImpliedSuperHeading(proj);
        ThenTheSyntaxTreeFromTheActualSourceText(proj);
        LastlyAnImpliedHeadingForInventions(proj);
        PostProcessTheSyntaxTree(proj);

        if (!s.CoreModulePresent)
            Copies.ListAttachedErrors(s.Foundation.StdErr, proj.AsCopy);
    }

    /// <summary>
    /// Under the "Implied inclusions" heading come sentences to include the extensions
    /// required by kits, and any sentences in the user's <c>Options.txt</c> file.
    /// </summary>
    private static void FirstAnImpliedSuperHeading(InformProject proj)
    {
        var s = proj.AsCopy.Supervisor;
        var words = s.Words;
        var inclusionsHeading = Node.New(s.Syntax, NodeType.HeadingNt);
        Node.SetText(inclusionsHeading, words.Feeds.FeedCStringExpandingStrings("Implied inclusions"));
        Quiddity.Syntax.SyntaxTree.GraftSentence(proj.SyntaxTree, inclusionsHeading);
        Headings.PlaceImpliedLevel0(s, proj.SyntaxTree, inclusionsHeading, proj.AsCopy);

        var wc = words.Lexer.LexerWordcount;
        var early = Str.New();
        EarlySourceText(early, proj);
        if (Str.Len(early) > 0) words.Feeds.FeedText(early);
        var ext = Supervisor.External(s);
        if (ext is not null) OptionsFile.Read(s, Filenames.In(ext.Location, Str.Literal("Options.txt")));
        var earlyW = Wordings.New(wc, words.Lexer.LexerWordcount - 1);

        var l = Quiddity.Syntax.SyntaxTree.PushBud(proj.SyntaxTree, inclusionsHeading);
        Sentences.BreakIntoProjectCopy(proj.SyntaxTree, earlyW, proj.AsCopy, proj);
        Quiddity.Syntax.SyntaxTree.PopBud(proj.SyntaxTree, l);
    }

    /// <summary>
    /// The sentence-breaker makes an implied heading whenever source text comes from a
    /// different file. The "start of source" is the first word of the first file.
    /// </summary>
    private static void ThenTheSyntaxTreeFromTheActualSourceText(InformProject proj)
    {
        var s = proj.AsCopy.Supervisor;
        var words = s.Words;
        var wc = words.Lexer.LexerWordcount;
        var startSet = false;
        var L = Source(proj)!;
        foreach (var N in L)
        {
            var F = N.AsFile;
            if (!startSet)
            {
                startSet = true;
                Sentences.SetStartOfSource(s.Syntax.Sfsm, words.Lexer.LexerWordcount);
            }
            N.AsSourceFile = SourceText.ReadFile(s, proj.AsCopy, null, F!, N.SourceSource, true);
            s.Explain(1, "(from %f)\n", F);
        }
        var l = Quiddity.Syntax.SyntaxTree.PushBud(proj.SyntaxTree, proj.SyntaxTree.RootNode);
        Sentences.BreakIntoProjectCopy(proj.SyntaxTree, Wordings.New(wc, words.Lexer.LexerWordcount - 1),
            proj.AsCopy, proj);
        Quiddity.Syntax.SyntaxTree.PopBud(proj.SyntaxTree, l);
    }

    /// <summary>
    /// The compiler's inventions go under an implied heading, and the tree is left with its
    /// attachment point there, ready for them.
    /// </summary>
    private static void LastlyAnImpliedHeadingForInventions(InformProject proj)
    {
        var s = proj.AsCopy.Supervisor;
        var l = Quiddity.Syntax.SyntaxTree.PushBud(proj.SyntaxTree, proj.SyntaxTree.RootNode);
        var implicitHeading = Node.New(s.Syntax, NodeType.HeadingNt);
        Node.SetText(implicitHeading, s.Words.Feeds.FeedCStringExpandingStrings("Invented sentences"));
        Quiddity.Syntax.SyntaxTree.GraftSentence(proj.SyntaxTree, implicitHeading);
        Headings.PlaceImpliedLevel0(s, proj.SyntaxTree, implicitHeading, proj.AsCopy);
        Quiddity.Syntax.SyntaxTree.PopBud(proj.SyntaxTree, l);
        Quiddity.Syntax.SyntaxTree.PushBud(proj.SyntaxTree, implicitHeading); // never popped
    }

    /// <summary>
    /// The language elements in use must be known before looking for Include... sentences,
    /// and Include... in place of... instructions are performed after the inclusions.
    /// </summary>
    private static void PostProcessTheSyntaxTree(InformProject proj)
    {
        var s = proj.AsCopy.Supervisor;
        ActivateElements(proj);
        Inclusions.Traverse(s, proj.AsCopy, proj.SyntaxTree);
        Headings.SatisfyDependencies(s, proj, proj.SyntaxTree, proj.AsCopy);
        ActivateExtensionElements(proj);
    }

    // ------------------------------------------------------------------------
    // The bibliographic sentence

    /// <summary>
    /// Scans just the first sentence of the first source file, which can name the
    /// language of syntax, which must be known before Preform is used.
    /// </summary>
    public static void ScanBibliographicData(InformProject proj)
    {
        var L = Source(proj)!;
        foreach (var N in L)
        {
            var F = N.AsFile;
            using var fs = F is null ? null : Filenames.OpenForReadingCaseless(proj.AsCopy.Supervisor.Foundation, F);
            if (fs is null) break; // no source means no bibliographic data
            using var ms = new MemoryStream();
            fs.CopyTo(ms);
            ReadTheOpeningSentence(proj, new Utf8CharacterReader(ms.ToArray(), UnicodeHandling.None));
            break; // so that we look only at the first source file
        }
    }

    private static void ReadTheOpeningSentence(InformProject proj, Utf8CharacterReader SF)
    {
        var bibliographicSentence = Str.New();
        var bracketed = Str.New();
        CaptureTheOpeningSentence(SF, bibliographicSentence, bracketed);
        if (Str.Len(bibliographicSentence) > 0 && Str.GetFirstChar(bibliographicSentence) == '"')
            ScanTheBibliographicSentence(proj, bibliographicSentence, bracketed);
    }

    /// <summary>
    /// Writes, say, <c>"Bonjour Albertine" by Marcel Proust</c> to the sentence, and
    /// <c>in French</c> to the bracketed part, from <c>... (in French)</c>.
    /// </summary>
    private static void CaptureTheOpeningSentence(Utf8CharacterReader SF, TextStream bibliographicSentence,
        TextStream bracketed)
    {
        uint c;
        bool commented = false, quoted = false, rounded = false, contentFound = false;
        while ((c = SF.Next()) != TextFiles.EndOfFile)
        {
            if (c == 0xFEFF) continue; // skip the optional Unicode BOM pseudo-character
            if (commented)
            {
                if (c == ']') commented = false;
            }
            else
            {
                if (quoted)
                {
                    if (rounded) Streams.PutC(c, bracketed);
                    else Streams.PutC(c, bibliographicSentence);
                    if (c == '"') quoted = false;
                }
                else
                {
                    if (c == '[') commented = true;
                    else
                    {
                        if (!Characters.IsWhitespace(c)) contentFound = true;
                        if (rounded)
                        {
                            if (c == '"') quoted = true;
                            if (c == 0x0A || c == 0x0D || c == '\n') c = ' ';
                            if (c == ')') rounded = false;
                            else Streams.PutC(c, bracketed);
                        }
                        else
                        {
                            if (c == '(') rounded = true;
                            else
                            {
                                if (c == 0x0A || c == 0x0D || c == '\n')
                                {
                                    if (contentFound) break;
                                    c = ' ';
                                    Streams.PutC(c, bibliographicSentence);
                                }
                                else
                                {
                                    Streams.PutC(c, bibliographicSentence);
                                }
                                if (c == '"') quoted = true;
                            }
                        }
                    }
                }
            }
        }
        Str.TrimWhiteSpace(bibliographicSentence);
        Str.TrimWhiteSpace(bracketed);
        if (Str.GetLastChar(bibliographicSentence) == '.')
            Str.DeleteLastCharacter(bibliographicSentence);
    }

    /// <summary>
    /// The author is sometimes outside quotation marks, as in <c>"The Large Scale
    /// Structure of Space-Time" by Lindsay Lohan</c>, and sometimes not.
    /// </summary>
    private static void ScanTheBibliographicSentence(InformProject proj, TextStream bibliographicSentence,
        TextStream bracketed)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, bibliographicSentence, "\"([^\"]+)\" by \"([^\"]+)\""))
            SetTitleAndAuthor(proj, mr.Exp[0], mr.Exp[1]);
        else if (Regexp.Match(mr, bibliographicSentence, "\"([^\"]+)\" by ([^\"]+)"))
            SetTitleAndAuthor(proj, mr.Exp[0], mr.Exp[1]);
        else if (Regexp.Match(mr, bibliographicSentence, "\"([^\"]+)\""))
            SetTitleAndAuthor(proj, mr.Exp[0], null);
        else
            FlagBadBibliographicSentence(proj);
        if (Str.Len(bracketed) > 0)
        {
            var okay = true;
            var mr2 = new MatchResults();
            while (Regexp.Match(mr2, bracketed, "(%c+?),(%c+)"))
            {
                okay = okay && ParseLanguageClauses(proj, mr2.Exp[0]);
                bracketed = Str.Duplicate(mr2.Exp[1]);
            }
            okay = okay && ParseLanguageClauses(proj, bracketed);
            if (!okay) FlagBadBibliographicSentence(proj);
        }
    }

    private static void SetTitleAndAuthor(InformProject proj, TextStream? title, TextStream? author)
    {
        var f = proj.AsCopy.Supervisor.Foundation;
        if (Str.Len(title) > 0)
        {
            var T = proj.AsCopy.Edition.Work.Title;
            Str.Clear(T);
            f.WriteTo(T, "%S", title);
        }
        if (Str.Len(author) > 0)
        {
            var A = proj.AsCopy.Edition.Work.AuthorName;
            Str.Clear(A);
            f.WriteTo(A, "%S", author);
        }
    }

    private static void FlagBadBibliographicSentence(InformProject proj)
    {
        var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.BadTitleSentenceSynerror);
        Copies.AttachError(proj.AsCopy.Supervisor, proj.AsCopy, CE);
    }

    public static bool ParseLanguageClauses(InformProject proj, TextStream? clause)
    {
        var verdict = false;
        var mr = new MatchResults();
        if (Regexp.Match(mr, clause, "(%c+?) in (%c+)"))
        {
            var what = Str.Duplicate(mr.Exp[0]);
            var languageName = Str.Duplicate(mr.Exp[1]);
            verdict = ParseLanguageClause(proj, what, languageName);
        }
        else if (Regexp.Match(mr, clause, " *in (%c+)"))
        {
            var what = Str.Literal("played");
            var languageName = Str.Duplicate(mr.Exp[0]);
            verdict = ParseLanguageClause(proj, what, languageName);
        }
        else if (Regexp.Match(mr, clause, " *"))
        {
            verdict = true;
        }
        return verdict;
    }

    public static bool ParseLanguageClause(InformProject proj, TextStream? what, TextStream? languageName)
    {
        var mr = new MatchResults();
        var verdict = false;
        if (Regexp.Match(mr, what, "(%c+?), and (%c+)") || Regexp.Match(mr, what, "(%c+?), (%c+)") ||
            Regexp.Match(mr, what, "(%c+?) and (%c+)"))
        {
            var first = Str.Duplicate(mr.Exp[0]);
            var second = Str.Duplicate(mr.Exp[1]);
            verdict = ParseLanguageClause(proj, first, languageName) &&
                ParseLanguageClause(proj, second, languageName);
        }
        else
        {
            if (Regexp.Match(mr, what, " *written *"))
            {
                proj.NameOfLanguageOfSyntax = Str.Duplicate(languageName);
                Str.TrimWhiteSpace(proj.NameOfLanguageOfSyntax);
                verdict = true;
            }
            else if (Regexp.Match(mr, what, " *played *"))
            {
                proj.NameOfLanguageOfPlay = Str.Duplicate(languageName);
                Str.TrimWhiteSpace(proj.NameOfLanguageOfPlay);
                verdict = true;
            }
            else if (Regexp.Match(mr, what, " *indexed *"))
            {
                proj.NameOfLanguageOfIndex = Str.Duplicate(languageName);
                Str.TrimWhiteSpace(proj.NameOfLanguageOfIndex);
                verdict = true;
            }
        }
        return verdict;
    }

    // ------------------------------------------------------------------------
    // Performing the census

    /// <summary>
    /// All extensions normally visible to the project: those built in to Inform, and those
    /// installed in its Materials folder.
    /// </summary>
    public static List<InbuildSearchResult> PerformCensus(InformProject? proj)
    {
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 5/Project Services.w", 1437);
        var s = proj!.AsCopy.Supervisor;
        var searchList = new List<InbuildNest>();
        if (MaterialsNest(proj) is not null) searchList.Add(MaterialsNest(proj)!);
        if (Supervisor.Internal(s) is not null) searchList.Add(Supervisor.Internal(s)!);
        var census = new List<InbuildSearchResult>();
        var req = Requirements.AnythingOfGenre(s.ExtensionGenre);
        Nests.SearchFor(s, req, searchList, census);
        return census;
    }
}
