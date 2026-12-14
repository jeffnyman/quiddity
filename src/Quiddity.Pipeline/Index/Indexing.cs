// Ported from Inform 7, inter/index-module: Chapter 1/Indexing API.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;
using Quiddity.Words;

namespace Quiddity.Index;

/// <summary>
/// How the parent tool asks for an Inter tree to be indexed (upstream's
/// <c>Indexing::</c>): open a session, localise it, make the products wanted, and
/// close it.
/// </summary>
public static class Indexing
{
    // ------------------------------------------------------------------------
    // Public API

    public static IndexSession OpenSession(IndexModule m, InterTree I) => NewSession(m, I);

    public static void SetLocalisationDictionary(IndexSession session, LocalisationDictionary LD)
    {
        CheckOpen(session);
        session.Localisation = LD;
    }

    public static void Localise(IndexSession session, Filename F)
    {
        CheckOpen(session);
        session.Module.HtmlOrFail.Localisation.StockFromFile(F, session.Localisation);
    }

    /// <summary>Makes an entire index mini-website, as the Inform apps show.</summary>
    public static void GenerateIndexWebsite(IndexSession session, TextStream? structure)
    {
        CheckOpen(session);
        InterpretIndex.Generate(structure, session);
    }

    /// <summary>
    /// Writes the content of one index element, without heading or surround (used only
    /// for testing). Upstream takes the element's name as a wording; here it is text.
    /// </summary>
    public static void GenerateOneElement(IndexSession session, TextStream? OUT, TextStream? elt)
    {
        CheckOpen(session);
        Elements.TestCard(OUT, elt, session);
    }

    /// <summary>
    /// Makes an EPS map, writing it to <paramref name="F_alt"/> if that is not null, and
    /// otherwise to a file at <paramref name="F"/>.
    /// </summary>
    public static void GenerateEpsMap(IndexSession session, Filename? F, TextStream? F_alt)
    {
        CheckOpen(session);
        RenderEpsMap.RenderMapAsEps(F, F_alt, session);
    }

    public static void CloseSession(IndexSession session)
    {
        CheckOpen(session);
        session.SessionClosed = true;
    }

    private static void CheckOpen(IndexSession? session)
    {
        if (session is null) InternalErrorException.Raise("no indexing session", "inter/index-module/Chapter 1/Indexing API.w", 89);
        if (session!.SessionClosed) InternalErrorException.Raise("closed indexing session", "inter/index-module/Chapter 1/Indexing API.w", 90);
    }

    // ------------------------------------------------------------------------
    // Sessions

    public static IndexSession NewSession(IndexModule m, InterTree? I)
    {
        if (I is null) InternalErrorException.Raise("no tree to index", "inter/index-module/Chapter 1/Indexing API.w", 117);
        var session = new IndexSession(m, I!, MakeSynopticModuleStage.TakeInventory(I!));
        session.GlobalMapScope = ConfigureIndexMap.GlobalSettings();
        session.Calc = SpatialMap.FreshData();
        for (var i = 0; i < FauxInstances.MaxDirections; i++)
            session.StoryDirToPageDir[i] = i;
        return session;
    }

    // ------------------------------------------------------------------------
    // Private API

    internal static InterTree GetTree(IndexSession session)
    {
        CheckOpen(session);
        return session.Tree;
    }

    internal static LocalisationDictionary GetLocalisation(IndexSession session)
    {
        CheckOpen(session);
        return session.Localisation;
    }

    internal static TreeInventory GetInventory(IndexSession session)
    {
        CheckOpen(session);
        return session.Inv;
    }

    internal static MapParameterScope GetGlobalMapScope(IndexSession session) => session.GlobalMapScope;

    internal static List<EpsMapLevel> GetListOfEpsMapLevels(IndexSession session)
    {
        CheckOpen(session);
        return session.ListOfEpsMapLevels;
    }

    internal static void AddEpsMapLevels(IndexSession session, EpsMapLevel eml)
    {
        CheckOpen(session);
        session.ListOfEpsMapLevels.Add(eml);
    }

    internal static List<ConnectedSubmap> GetListOfSubmaps(IndexSession session)
    {
        CheckOpen(session);
        return session.ListOfSubmaps;
    }

    internal static void AddSubmap(IndexSession session, ConnectedSubmap sub)
    {
        CheckOpen(session);
        session.ListOfSubmaps.Add(sub);
    }

    internal static void EmptyListOfPages(IndexSession session)
    {
        CheckOpen(session);
        session.ListOfPages.Clear();
    }

    internal static List<IndexPage> GetListOfPages(IndexSession session)
    {
        CheckOpen(session);
        return session.ListOfPages;
    }

    internal static void AddPage(IndexSession session, IndexPage page)
    {
        CheckOpen(session);
        session.ListOfPages.Add(page);
    }

    internal static IndexPage? LatestPage(IndexSession session)
    {
        CheckOpen(session);
        if (session.ListOfPages.Count == 0) return null;
        return session.ListOfPages[^1];
    }

    internal static InterLexicon GetLexicon(IndexSession session)
    {
        CheckOpen(session);
        session.Lexicon ??= IndexLexicon.Stock(session.Tree, session.Inv);
        return session.Lexicon;
    }

    internal static FauxInstanceSet GetSetOfInstances(IndexSession session)
    {
        CheckOpen(session);
        if (session.SetOfInstances is null) FauxInstances.MakeFaux(session);
        return session.SetOfInstances!;
    }

    internal static List<SimplifiedScene> GetListOfScenes(IndexSession session)
    {
        CheckOpen(session);
        if (session.ListOfScenes is null) FauxScenes.ListOfFauxScenes(session);
        return session.ListOfScenes!;
    }
}

/// <summary>
/// The workspace and caches needed to index an Inter tree (upstream's
/// <c>index_session</c>).
/// </summary>
public sealed class IndexSession
{
    internal IndexSession(IndexModule m, InterTree tree, TreeInventory inv)
    {
        Module = m;
        Tree = tree;
        Inv = inv;
    }

    public IndexModule Module { get; }
    internal FoundationModule F => Module.Foundation;
    internal Quiddity.Foundation.Html Html => Module.Foundation.Html;
    internal HtmlModule HtmlModule => Module.HtmlOrFail;

    internal InterTree Tree { get; }
    internal TreeInventory Inv { get; }
    internal InterLexicon? Lexicon { get; set; }
    internal FauxInstanceSet? SetOfInstances { get; set; }
    internal List<SimplifiedScene>? ListOfScenes { get; set; }
    internal LocalisationDictionary Localisation { get; set; } = Quiddity.Html.Localisation.New();
    internal List<EpsMapLevel> ListOfEpsMapLevels { get; } = [];
    internal List<ConnectedSubmap> ListOfSubmaps { get; } = [];
    internal List<IndexPage> ListOfPages { get; } = [];
    internal MapParameterScope GlobalMapScope { get; set; } = null!;
    internal bool ChangedGlobalRoomColour { get; set; }
    internal IndexPageData Page { get; } = new();
    internal MapCalculationData Calc { get; set; } = null!;
    internal int[] StoryDirToPageDir { get; } = new int[FauxInstances.MaxDirections];
    internal bool SessionClosed { get; set; }

    /// <summary>Upstream's <c>Lexer::word_location</c>, as the index uses it.</summary>
    internal SourceLocation WordLocation(int wn)
    {
        if (Module.WordLocation is not null) return Module.WordLocation(wn);
        return HtmlModule.Words.Lexer.WordLocation(wn);
    }
}
