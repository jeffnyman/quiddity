// Ported from Inform 7, inbuild/supervisor-module: Chapter 5/Kit Services.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;
using Quiddity.Syntax;

namespace Quiddity.Supervisor;

/// <summary>The metadata for a kit (upstream's <c>inform_kit</c>).</summary>
public sealed class InformKit
{
    public InbuildCopy AsCopy { get; internal set; } = null!;

    /// <summary>Where in the Inter hierarchy to attach this.</summary>
    public TextStream AttachmentPoint { get; internal set; } = null!;

    /// <summary>Lower kits are attached before higher ones.</summary>
    public int Priority { get; internal set; }

    /// <summary>Additional source text to spool in.</summary>
    public TextStream? EarlySource { get; internal set; }

    public List<InformKitIttt> Ittt { get; } = [];
    public List<TextStream> KindDefinitions { get; } = [];
    public List<InbuildRequirement> Extensions { get; } = [];
    public List<ElementActivation> Activations { get; } = [];
    public List<KitConfiguration> Configurations { get; } = [];

    /// <summary>For indexing projects using this kit.</summary>
    public TextStream? IndexStructure { get; internal set; }

    /// <summary>Whether the Inter code in this kit defines the <c>Main</c> routine.</summary>
    public bool DefinesMain { get; internal set; }

    /// <summary>Whether the Inter code in this kit supports a natural language extension.</summary>
    public bool SupportsNl { get; internal set; }
}

/// <summary>An "if this then that" rule for including other kits (upstream's <c>inform_kit_ittt</c>).</summary>
public sealed class InformKitIttt
{
    public TextStream IfName { get; internal set; } = null!;
    public bool IfIncluded { get; internal set; }
    public TextStream ThenName { get; internal set; } = null!;
}

/// <summary>A request to activate or deactivate an element of the language (upstream's <c>element_activation</c>).</summary>
public sealed class ElementActivation
{
    public TextStream ElementName { get; internal set; } = null!;
    public bool Activate { get; internal set; }
}

/// <summary>A constant linked into a kit to configure it (upstream's <c>kit_configuration</c>).</summary>
public sealed class KitConfiguration
{
    public InformKit Owner { get; internal set; } = null!;
    public TextStream SymbolName { get; internal set; } = null!;
    public bool IsFlag { get; internal set; }
}

public sealed partial class SupervisorModule
{
    /// <summary>
    /// Hook for the bytecode module: whether an existing binary Inter file uses an
    /// obsolete version of Inter, in which case the kit is rebuilt whatever the
    /// timestamps say (upstream's code under <c>#ifdef BYTECODE_MODULE</c>, which also
    /// logs the reason). Without it, binaries are never thought obsolete.
    /// </summary>
    public Func<Filename, bool>? BinaryInterIsObsolete { get; set; }

    /// <summary>
    /// Hook for the core module: performs one command of a Neptune file defining built-in
    /// kinds (upstream's <c>NeptuneFiles::read_command</c>).
    /// </summary>
    public Action<TextStream, TextFilePosition>? ReadNeptuneCommand { get; set; }

    /// <summary>
    /// Hook for the core module: reports that a Neptune file could not be opened, as a
    /// problem message (upstream's <c>StandardProblems::unlocated_problem</c>).
    /// </summary>
    public Action? NeptuneFileUnopenable { get; set; }
}

/// <summary>Behaviour specific to copies of the kit genre (upstream's <c>Kits::</c>).</summary>
public static class Kits
{
    /// <summary>Called as soon as a new copy of the kit genre is created.</summary>
    public static void Scan(InbuildCopy? C)
    {
        var K = new InformKit();
        K.AsCopy = C!;
        if (C is null) InternalErrorException.Raise("no copy to scan", "inbuild/supervisor-module/Chapter 5/Kit Services.w", 66);
        var s = C!.Supervisor;
        var f = s.Foundation;
        Copies.SetMetadata(C, K);

        K.AttachmentPoint = Str.New();
        f.WriteTo(K.AttachmentPoint, "/main/%S", C.Edition.Work.Title);
        K.Priority = 10;

        K.EarlySource = null;
        K.IndexStructure = null;
        K.DefinesMain = false;
        K.SupportsNl = false;

        var F = Filenames.In(C.LocationIfPath, Str.Literal("kit_metadata.json"));
        if (!TextFiles.Exists(s.Foundation, F))
            s.Explain(2, "(no JSON metadata file found at %f)\n", F);
        JsonMetadata.ReadMetadataFile(C, F, null, null);

        if (C.MetadataRecord is not null)
        {
            ExtractActivations(K, C.MetadataRecord);
            var kitDetails = Json.LookUpObject(C.MetadataRecord, Str.Literal("kit-details"));
            if (kitDetails is not null) ExtractTheKitDetails(K, kitDetails);
            var needs = Json.LookUpObject(C.MetadataRecord, Str.Literal("needs"));
            if (needs is not null)
                foreach (var E in needs.IfList!)
                    ExtractThisPossiblyConditionalRequirement(K, C, E);
        }
    }

    private static void ExtractActivations(InformKit K, JsonValue record)
    {
        var activates = Json.LookUpObject(record, Str.Literal("activates"));
        if (activates is not null)
            foreach (var E in activates.IfList!)
                Activation(K, E.IfString, true);
        var deactivates = Json.LookUpObject(record, Str.Literal("deactivates"));
        if (deactivates is not null)
            foreach (var E in deactivates.IfList!)
                Activation(K, E.IfString, false);
    }

    private static void ExtractTheKitDetails(InformKit K, JsonValue kitDetails)
    {
        var hasPriority = Json.LookUpObject(kitDetails, Str.Literal("has-priority"));
        if (hasPriority is not null) K.Priority = hasPriority.IfInteger;
        var definesMain = Json.LookUpObject(kitDetails, Str.Literal("defines-Main"));
        if (definesMain is not null) K.DefinesMain = definesMain.IfBoolean != 0;
        var isLanguageKit = Json.LookUpObject(kitDetails, Str.Literal("is-language-kit"));
        if (isLanguageKit is not null) K.SupportsNl = isLanguageKit.IfBoolean != 0;
        var indexesWithStructure = Json.LookUpObject(kitDetails, Str.Literal("indexes-with-structure"));
        if (indexesWithStructure is not null) K.IndexStructure = indexesWithStructure.IfString;
        var providesKinds = Json.LookUpObject(kitDetails, Str.Literal("provides-kinds"));
        if (providesKinds is not null)
            foreach (var E in providesKinds.IfList!)
                K.KindDefinitions.Add(E.IfString!);
        var insertsSourceText = Json.LookUpObject(kitDetails, Str.Literal("inserts-source-text"));
        if (insertsSourceText is not null)
        {
            K.EarlySource = Str.Duplicate(insertsSourceText.IfString);
            K.AsCopy.Supervisor.Foundation.WriteTo(K.EarlySource, "\n\n");
        }
        var configs = Json.LookUpObject(kitDetails, Str.Literal("configuration-flags"));
        if (configs is not null) ExtractTheConfigurationSymbols(K, configs, true);
        configs = Json.LookUpObject(kitDetails, Str.Literal("configuration-values"));
        if (configs is not null) ExtractTheConfigurationSymbols(K, configs, false);
    }

    private static void ExtractTheConfigurationSymbols(InformKit K, JsonValue configs, bool f)
    {
        foreach (var E in configs.IfList!)
            K.Configurations.Add(new KitConfiguration { Owner = K, SymbolName = Str.Duplicate(E.IfString), IsFlag = f });
    }

    private static void MetadataError(InbuildCopy C, string text)
    {
        var err = Str.New();
        C.Supervisor.Foundation.WriteTo(err, "%s", text);
        Copies.AttachError(C.Supervisor, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
    }

    private static void ExtractThisPossiblyConditionalRequirement(InformKit K, InbuildCopy C, JsonValue E)
    {
        var s = C.Supervisor;
        var parity = true;
        var ifClause = Json.LookUpObject(E, Str.Literal("if"));
        var unlessClause = Json.LookUpObject(E, Str.Literal("unless"));
        if (unlessClause is not null)
        {
            ifClause = unlessClause; parity = false;
        }
        var needClause = Json.LookUpObject(E, Str.Literal("need"));
        if (needClause is not null)
        {
            var needType = Json.LookUpObject(needClause, Str.Literal("type"));
            var needTitle = Json.LookUpObject(needClause, Str.Literal("title"));
            var needAuthor = Json.LookUpObject(needClause, Str.Literal("author"));
            var needVersion = Json.LookUpObject(needClause, Str.Literal("version"));
            if (Str.EqWideString(needType!.IfString, "extension"))
            {
                if (ifClause is not null)
                    MetadataError(C, "a kit can only have an extension as a dependency unconditionally");
                var extensionTitle = needTitle!.IfString;
                var extensionAuthor = needAuthor?.IfString;
                var work = Works.New(s.ExtensionGenre, extensionTitle, extensionAuthor);
                if (needVersion is not null)
                {
                    var V = VersionNumbers.FromText(needVersion.IfString);
                    if (VersionNumbers.IsNull(V))
                    {
                        var err = Str.New();
                        s.Foundation.WriteTo(err, "cannot read version number '%S'", needVersion.IfString);
                        Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
                    }
                    else
                    {
                        K.Extensions.Add(Requirements.New(work, VersionNumberRanges.CompatibilityRange(V)));
                    }
                }
                else
                {
                    K.Extensions.Add(Requirements.AnyVersionOf(work));
                }
            }
            else if (Str.EqWideString(needType.IfString, "kit"))
            {
                var ifKit = C.Edition.Work.Title;
                if (ifClause is not null)
                {
                    var ifType = Json.LookUpObject(ifClause, Str.Literal("type"));
                    if (!Str.EqWideString(ifType!.IfString, "kit"))
                    {
                        MetadataError(C, "a kit dependency can only be conditional on other kits");
                    }
                    else
                    {
                        var ifTitle = Json.LookUpObject(ifClause, Str.Literal("title"));
                        if (ifTitle is not null) ifKit = ifTitle.IfString!; // a line for IF fans
                    }
                }
                Dependency(K, ifKit, parity, needTitle!.IfString);
            }
            else
            {
                MetadataError(C, "a kit can only have extensions and kits as dependencies");
            }
        }
    }

    /// <summary>"If this then that", where <paramref name="inc"/> is true; "if this then not that", where false.</summary>
    public static void Dependency(InformKit K, TextStream? ifText, bool inc, TextStream? thenText) =>
        K.Ittt.Add(new InformKitIttt { IfName = Str.Duplicate(ifText), IfIncluded = inc, ThenName = Str.Duplicate(thenText) });

    public static void Activation(InformKit K, TextStream? name, bool act) =>
        K.Activations.Add(new ElementActivation { ElementName = Str.Duplicate(name), Activate = act });

    // ------------------------------------------------------------------------
    // The kits included by a project

    /// <summary>The kit with a name such as <c>BasicInformKit</c>, found in the given nests.</summary>
    public static InformKit? FindByName(SupervisorModule s, TextStream? name, List<InbuildNest> nestList,
        InbuildRequirement? req)
    {
        req ??= Requirements.AnyVersionOf(Works.New(s.KitGenre, name, Str.Literal("")));
        var R = Nests.SearchForBest(s, req, nestList);
        if (R is null) return null;
        return KitManager.FromCopy(R.Copy);
    }

    /// <summary>
    /// Applies the kit's ITTT rules to a project: returns true if they added further kit
    /// dependencies, and false if there was nothing to do.
    /// </summary>
    public static bool PerformIttt(InformKit K, InformProject project, bool parity)
    {
        var changesMade = false;
        foreach (var ITTT in K.Ittt)
            if (ITTT.IfIncluded == parity &&
                !Projects.UsesKit(project, ITTT.ThenName) &&
                Projects.UsesKit(project, ITTT.IfName) == ITTT.IfIncluded)
            {
                Projects.AddKitDependency(project, ITTT.ThenName, null, K, null, null);
                changesMade = true;
            }
        return changesMade;
    }

    // ------------------------------------------------------------------------
    // Kind definitions (used only by the core module)

    /// <summary>Loads the base kinds a kit defines in Neptune files in its <c>kinds</c> subdirectory.</summary>
    public static void LoadBuiltInKindConstructors(InformKit K)
    {
        var f = K.AsCopy.Supervisor.Foundation;
        foreach (var segment in K.KindDefinitions)
        {
            var P = Pathnames.Down(K.AsCopy.LocationIfPath, Str.Literal("kinds"));
            var F = Filenames.In(P, segment);
            f.Log("Loading kinds definitions from %f\n", F);
            InterpretNeptune(K.AsCopy.Supervisor, F);
        }
    }

    /// <summary>
    /// A rudimentary interpreter of Neptune files, which are read as ISO Latin-1: each
    /// nonblank line which is not a comment, with its surrounding white space removed, is
    /// a command.
    /// </summary>
    public static void InterpretNeptune(SupervisorModule s, Filename? neptuneFile)
    {
        var f = s.Foundation;
        byte[]? input = null;
        var at = 0;
        int lc = 0;
        if (neptuneFile is not null)
        {
            using var fs = Filenames.OpenForReading(s.Foundation, neptuneFile);
            if (fs is null)
            {
                f.Log("Filename was %f\n", neptuneFile);
                s.NeptuneFileUnopenable?.Invoke();
            }
            else
            {
                using var ms = new MemoryStream();
                fs.CopyTo(ms);
                input = ms.ToArray();
            }
        }
        int Next() => input is not null && at < input.Length ? input[at++] : -1;
        var argument = Str.New();
        int cr;
        do
        {
            Str.Clear(argument);
            cr = Next();
            if (cr == -1) break;
            lc++;
            if (cr == 10 || cr == 13) continue; // skip blank lines here
            Str.Clear(argument);
            if (!Characters.IsSpaceOrTab((uint)cr)) Streams.PutC((uint)cr, argument);
            var atStart = true;
            while (true)
            {
                cr = Next();
                if (cr == 10 || cr == 13 || cr == -1) break;
                if (atStart && Characters.IsSpaceOrTab((uint)cr)) continue;
                Streams.PutC((uint)cr, argument);
                atStart = false;
            }
            while (Characters.IsSpaceOrTab(Str.GetLastChar(argument)))
                Str.DeleteLastCharacter(argument);
            if (Str.GetFirstChar(argument) == '!' || Str.GetFirstChar(argument) == 0) continue; // skip blanks and comments
            var tfp = TextFiles.At(neptuneFile, lc);
            var cs = s.Syntax.CurrentSentence;
            s.Syntax.CurrentSentence = null;
            s.ReadNeptuneCommand?.Invoke(argument, tfp);
            s.Syntax.CurrentSentence = cs;
        } while (cr != -1);
    }

    // ------------------------------------------------------------------------
    // Language element activation

    /// <summary>
    /// Activates or deactivates the compiler features this kit asks for; meaningful only
    /// in <c>inform7</c>.
    /// </summary>
    public static void ActivateElements(InformKit K)
    {
        var s = K.AsCopy.Supervisor;
        var features = s.Arch.Features;
        foreach (var EA in K.Activations)
        {
            var P = features.FromName(EA.ElementName);
            if (P is null)
            {
                var err = Str.New();
                s.Foundation.WriteTo(err, "kit metadata refers to unknown compiler feature '%S'", EA.ElementName);
                Copies.AttachError(s, K.AsCopy, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
            }
            else
            {
                if (EA.Activate) features.Activate(P);
                else if (!features.Deactivate(P))
                {
                    var err = Str.New();
                    s.Foundation.WriteTo(err, "kit metadata asks to deactivate mandatory compiler feature '%S'",
                        EA.ElementName);
                    Copies.AttachError(s, K.AsCopy, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
                }
            }
        }
    }

    // ------------------------------------------------------------------------
    // Early source

    /// <summary>
    /// Writes the sentences which any project using this kit must include: inclusions of
    /// the extensions it asks for, and any source text it inserts.
    /// </summary>
    public static void EarlySourceText(TextStream? OUT, InformKit K)
    {
        var f = K.AsCopy.Supervisor.Foundation;
        foreach (var req in K.Extensions)
        {
            f.WriteTo(OUT, "Include ");
            if (!VersionNumberRanges.IsAnyRange(req.VersionRange))
            {
                var V = req.VersionRange.Lower.EndValue;
                f.WriteTo(OUT, "version %v of ", V);
            }
            f.WriteTo(OUT, "%S by %S.\n\n", req.Work.Title, req.Work.AuthorName);
        }
        if (K.EarlySource is not null) f.WriteTo(OUT, "%S\n\n", K.EarlySource);
    }

    public static List<Pathname> InterPaths(List<InbuildNest> L)
    {
        var interPaths = new List<Pathname>();
        foreach (var N in L) interPaths.Add(KitManager.PathWithinNest(N));
        return interPaths;
    }

    // ------------------------------------------------------------------------
    // Build graph

    /// <summary>
    /// The graph of a kit: build edges to the binary for each compatible architecture,
    /// each of which depends on the contents page and every section of the kit's web.
    /// </summary>
    public static void ConstructGraph(SupervisorModule s, InformKit? K)
    {
        Supervisor.RunOnlyFromPhase(s, Supervisor.GraphConstructionInbuildPhase);
        if (K is null) return;
        var f = s.Foundation;
        var C = K.AsCopy;
        var P = C.LocationIfPath;
        var KV = C.Vertex; // the kit vertex
        var BVL = new List<BuildVertex>(); // the vertices for the binaries
        foreach (var A in s.Arch.Architectures.All)
            if (s.Arch.Compatibility.TestArchitecture(K.AsCopy.Edition.Compatibility, A))
            {
                var F = Architectures.CanonicalBinary(f, P, A);
                var BV = Graphs.FileVertex(s, F);
                if (C.NestOfOrigin is not null && Nests.IsProtected(C.NestOfOrigin))
                    BV.NeverBuildThis = true;
                else if (s.BinaryInterIsObsolete is not null && s.BinaryInterIsObsolete(F))
                    BV.AlwaysBuildThis = true;
                Graphs.NeedThisToBuild(KV, BV);
                BuildSteps.Attach(BV, s.BuildKitUsingInterSkill, false, null, A, K.AsCopy);
                BVL.Add(BV);
            }
        var D = s.Literate!.Wcl.ReadWeb(P, null);
        if (D is not null)
        {
            var Wm = Quiddity.Literate.WebStructure.FromDeclaration(D)!;

            var CV = Graphs.FileVertex(s, Wm.ContentsFilename); // the contents page vertex
            foreach (var BV in BVL) Graphs.NeedThisToBuild(BV, CV);

            foreach (var Cm in Wm.Chapters)
                foreach (var Sm in Cm.Sections)
                {
                    var SV = Graphs.FileVertex(s, Sm.SourceFileForSection);
                    foreach (var BV in BVL) Graphs.NeedThisToBuild(BV, SV);
                }

            foreach (var req in K.Extensions) AddExtensionDependency(s, KV, req);
        }
    }

    /// <summary>
    /// Gives the kit a use edge to an extension it needs: to the extension's vertex if a
    /// copy of it has been read, and otherwise to a requirement vertex.
    /// </summary>
    public static void AddExtensionDependency(SupervisorModule s, BuildVertex KV, InbuildRequirement req)
    {
        BuildVertex? RV = null;
        foreach (var E in s.Foundation.Memory.LoopOver<InformExtension>())
            if (Requirements.Meets(E.AsCopy.Edition, req))
            {
                RV = E.AsCopy.Vertex;
                for (var N = 0; N < KV.UseEdges.Count; N++)
                {
                    var V = KV.UseEdges[N];
                    if (V.Type == Graphs.RequirementVertexType &&
                        Requirements.Meets(E.AsCopy.Edition, V.AsRequirement))
                    {
                        KV.UseEdges.RemoveAt(N);
                        break;
                    }
                }
                break;
            }
        if (RV is null)
        {
            for (var N = 0; N < KV.UseEdges.Count; N++)
            {
                var V = KV.UseEdges[N];
                if (V.Type == Graphs.RequirementVertexType && Requirements.Trumps(req, V.AsRequirement))
                {
                    KV.UseEdges.RemoveAt(N);
                    break;
                }
            }
            RV = Graphs.ReqVertex(s, req);
        }
        Graphs.NeedThisToUse(KV, RV);
    }

    /// <summary>
    /// Whether a configuration symbol of the kit is a flag (true) or a value (false), or
    /// null if the kit has no such symbol.
    /// </summary>
    public static bool? ConfigurationIsAFlag(InformKit kit, TextStream? name)
    {
        foreach (var kc in kit.Configurations)
            if (Str.EqInsensitive(kc.SymbolName, name))
                return kc.IsFlag;
        return null;
    }
}
