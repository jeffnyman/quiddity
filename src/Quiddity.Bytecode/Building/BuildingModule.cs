// Ported from Inform 7, inter/building-module: Chapter 1/Building Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Building;

/// <summary>
/// The state of the building module for one run, created after the
/// <see cref="BytecodeModule"/> it builds on. Constructing it does what upstream's
/// <c>BuildingModule::start</c> does, and attaches it to the bytecode module, so that
/// functions given a tree reach it as <c>I.Module.Building</c>.
/// </summary>
public sealed class BuildingModule
{
    /// <summary>
    /// Starts the module. The debugging-log aspects (<c>SCHEMA_COMPILATION_DA</c>,
    /// <c>SCHEMA_COMPILATION_DETAILS_DA</c>, <c>PACKAGING_DA</c>) are numbered from
    /// <paramref name="firstDebugAspect"/>: 12 in the <c>inter</c> tool, 66 in
    /// <c>inform7</c>. <paramref name="hierarchyLocations"/> and
    /// <paramref name="attachmentPoints"/> are the tool's <c>NO_DEFINED_HL_VALUES</c>
    /// (317 in <c>inter</c>, 989 in <c>inform7</c>) and <c>NO_DEFINED_HAP_VALUES</c>
    /// (1 and 81). The words module, if any, is the one whose lexer holds the wordings
    /// that become memos in Inter names.
    /// </summary>
    public BuildingModule(BytecodeModule bytecode, WordsModule? words = null, int firstDebugAspect = 12,
        int hierarchyLocations = 317, int attachmentPoints = 1)
    {
        Bytecode = bytecode;
        Words = words;
        SchemaCompilationDA = firstDebugAspect;
        SchemaCompilationDetailsDA = firstDebugAspect + 1;
        PackagingDA = firstDebugAspect + 2;
        NoDefinedHlValues = hierarchyLocations;
        NoDefinedHapValues = attachmentPoints;
        bytecode.Building = this;

        var f = bytecode.Foundation;
        f.Writers.RegisterWriter('n', (stream, format, data) => InterNames.Writer(stream, format, (InterName?)data));

        f.DebuggingLog.DeclareAspect(SchemaCompilationDA, "schema compilation", false, false);
        f.DebuggingLog.DeclareAspect(SchemaCompilationDetailsDA, "schema compilation details", false, false);
        f.DebuggingLog.DeclareAspect(PackagingDA, "packaging", false, false);

        Schemas = new ParsingSchemas(this); // registers the logger $1, as upstream does here
        f.Writers.RegisterLogger('X', (stream, data) => Packaging.Log(this, stream, (PackageRequest?)data));
    }

    public BytecodeModule Bytecode { get; }

    /// <summary>The state of schema parsing (Chapter 2) for this run.</summary>
    public ParsingSchemas Schemas { get; }
    public FoundationModule Foundation => Bytecode.Foundation;
    public WordsModule? Words { get; }

    public int SchemaCompilationDA { get; }
    public int SchemaCompilationDetailsDA { get; }
    public int PackagingDA { get; }

    /// <summary>Upstream's <c>NO_DEFINED_HL_VALUES</c> for this tool.</summary>
    public int NoDefinedHlValues { get; }

    /// <summary>Upstream's <c>NO_DEFINED_HAP_VALUES</c> for this tool.</summary>
    public int NoDefinedHapValues { get; }

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// The kind whose values need no declaration, upstream's <c>K_value</c>; the
    /// <c>inter</c> tool has none (its <c>K_value</c> is null). Kinds are opaque here.
    /// When <see cref="KValueProvider"/> is set, the kind is read from it each time, since
    /// upstream reads the kinds module's global, which is set only when the kinds are made.
    /// </summary>
    public object? KValue
    {
        get => KValueProvider is not null ? KValueProvider() : kValue;
        set => kValue = value;
    }

    private object? kValue;

    /// <summary>For the kinds module: supplies <see cref="KValue"/> as it is now.</summary>
    public Func<object?>? KValueProvider { get; set; }

    /// <summary>
    /// Hook for <c>Produce::kind_to_symbol</c>, which upstream compiles only with the
    /// core module (where it calls <c>RTKindDeclarations::iname</c>, returning null for
    /// <c>K_value</c> and intermediate kinds). Without it every kind gives no symbol.
    /// </summary>
    public Func<object?, InterSymbol?>? KindToSymbol { get; set; }

    /// <summary>
    /// Hook for <c>Hierarchy::exotic_package</c>, available only with the core module;
    /// without it, an exotic package is an internal error, as in upstream's
    /// <c>inter</c> tool.
    /// </summary>
    public Func<int, PackageRequest?>? ExoticPackage { get; set; }

    // ------------------------------------------------------------------------
    // Upstream's globals

    /// <summary>Upstream's <c>submodule_identity</c> objects, in creation order (it loops over them).</summary>
    internal readonly List<SubmoduleIdentity> SubmoduleIdentities = [];

    /// <summary>
    /// Whether upstream's <c>create_these_architectural_symbols_on_demand</c> dictionary
    /// exists yet: its contents never change, but until it is created, lookups in it fail.
    /// </summary>
    internal bool ArchitecturalDictionaryCreated;

    internal int ProblemCount => Foundation.Errors.ProblemCount;

    // ------------------------------------------------------------------------
    // Upstream's BuildingModule::clear_data

    /// <summary>Resets the building data which every tree carries (<c>BuildingModule::clear_data</c>).</summary>
    public static void ClearData(InterTree I)
    {
        LargeScale.ClearSiteData(I);
        HierarchyLocations.ClearSiteData(I);
        Produce.ClearSiteData(I);
        Packaging.ClearSiteData(I);
        Primitives.ClearSiteData(I);
        Origins.ClearSiteData(I);
    }

    /// <summary>The building module of a tree's run, which must exist.</summary>
    internal static BuildingModule Of(InterTree I) =>
        I.Module.Building ?? throw new InternalErrorException("the building module has not been started");
}

/// <summary>
/// The data which the building module keeps for each tree (upstream's
/// <c>building_site</c>, embedded in <c>inter_tree</c>). Upstream holds bookmarks here
/// by value, and passes pointers to them around; here each is an object whose identity
/// never changes, and assignments to it copy into it (<see cref="Bookmarks.Assign"/>).
/// </summary>
public sealed class BuildingSite
{
    // site_structure_data
    internal InterPackage? MainPackage;
    internal PackageRequest? MainRequest;
    internal InterPackage? ConnectorsPackage;
    internal PackageRequest? ConnectorsRequest;
    internal InterPackage? ArchitecturePackage;
    internal PackageRequest? ArchitectureRequest;
    internal readonly InterBookmark ArchitectureBookmark = new();
    internal readonly InterBookmark PragmasBookmark = new();
    internal readonly InterBookmark PackageTypesBookmark = new();
    internal readonly InterBookmark OriginsBookmark = new();
    internal Dict? ModulesIndexedByName;
    internal InterSymbol? TextLiteralS;

    // site_hierarchy_data
    internal Dict? HLsIndexedByName;
    internal HierarchyLocation?[] HLsIndexedById = [];
    internal HierarchyAttachmentPoint?[] HAPsIndexedById = [];

    // site_packaging_data
    internal PackagingState CurrentState;
    internal readonly InterBookmark[] PackagingEntryStack = NewBookmarks(Packaging.MaxPackagingEntryDepth);
    internal int PackagingEntrySp;

    // site_production_data
    internal readonly CodeInsertionPoint[] CipStack = [new(), new()];
    internal int CipSp;
    internal readonly InterBookmark FunctionBodyStartBookmark = new();
    internal readonly InterBookmark FunctionLocalsBookmark = new();
    internal readonly InterBookmark FunctionBodyCodeBookmark = new();
    internal InterPackage? CurrentInterFunction;

    // site_primitives_data
    internal readonly InterSymbol?[] PrimitivesByBip = new InterSymbol?[Primitives.MaxBips];

    // site_origins_data
    internal int OriginsCount;
    internal TextStream? LastFilename;
    internal InterSymbol? LastSymbol;
    internal Dict? FilenamesToSymbols;

    private static InterBookmark[] NewBookmarks(int n)
    {
        var a = new InterBookmark[n];
        for (var i = 0; i < n; i++) a[i] = new InterBookmark();
        return a;
    }
}

/// <summary>Copying bookmarks by value into storage which pointers may refer to.</summary>
internal static class Bookmarks
{
    /// <summary>Upstream's <c>*to = from</c> for an <c>inter_bookmark</c>.</summary>
    public static void Assign(InterBookmark to, InterBookmark from)
    {
        to.R = from.R;
        to.PlacementWrtR = from.PlacementWrtR;
    }
}
