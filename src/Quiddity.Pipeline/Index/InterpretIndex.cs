// Ported from Inform 7, inter/index-module: Chapter 2/Index Interpreter.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Html;

namespace Quiddity.Index;

/// <summary>
/// Generates an index by interpreting an index structure file, which says which
/// elements go on which pages (upstream's <c>InterpretIndex::</c>).
/// </summary>
public static class InterpretIndex
{
    public static void Generate(TextStream? structure, IndexSession session)
    {
        var D = Indexing.GetLocalisation(session);
        Indexing.EmptyListOfPages(session);
        var indexStructure = session.HtmlModule.InstalledFiles.IndexStructureFile(structure);

        // Read the structure file line by line
        TextFiles.Read(session.F, indexStructure, false, "unable to read index structure file", true,
            ReadStructure, null, session);

        // Actually generate the index files
        foreach (var page in Indexing.GetListOfPages(session).ToList())
        {
            var leafname = Str.New();
            session.F.WriteTo(leafname, "%S.html", page.PageLeafname);
            var key = Str.New();
            session.F.WriteTo(key, "Index.Pages.%S.Title", page.PageLeafname);
            var OUT = OpenFile(page, leafname, Localisation.Read(D, key), -1, session);
            Elements.PeriodicTable(OUT, page, leafname, session);
            CloseIndexFile(OUT, session);
        }
        GroupedElement.DetailPages(session);
    }

    /// <summary>
    /// One line of the structure file: <c>page NAME COLOUR</c>, <c>contents NAME
    /// COLOUR</c> (the home page, which comes last), or <c>element SYMBOL</c>.
    /// </summary>
    public static void ReadStructure(TextStream text, TextFilePosition tfp, IndexSession session)
    {
        var D = Indexing.GetLocalisation(session);
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, "page (%C+) (%C+)")) RegisterPageFromLine(mr, D, session);
        else if (Regexp.Match(mr, text, "contents (%C+) (%C+)")) RegisterPageFromLine(mr, D, session);
        else if (Regexp.Match(mr, text, "element (%C+)"))
        {
            var latest = Indexing.LatestPage(session);
            if (latest is null) InternalErrorException.Raise("element without page", "inter/index-module/Chapter 2/Index Interpreter.w", 95);
            var elt = mr.Exp[0];
            var tkey = Str.New();
            var hkey = Str.New();
            session.F.WriteTo(tkey, "Index.Elements.%S.Title", elt);
            session.F.WriteTo(hkey, "Index.Elements.%S.Heading", elt);
            RegisterElement(elt, latest, Localisation.Read(D, tkey), hkey);
        }
        mr.DisposeOf();
    }

    private static void RegisterPageFromLine(MatchResults mr, LocalisationDictionary D, IndexSession session)
    {
        var col = mr.Exp[1];
        var key = mr.Exp[0];
        var path = Str.New();
        session.F.WriteTo(path, "Index.Pages.%S.Title", key);
        var heading = Localisation.Read(D, path);
        Str.Clear(path);
        session.F.WriteTo(path, "Index.Pages.%S.Caption", key);
        var explanation = Localisation.Read(D, path);
        RegisterPage(col, heading, explanation, key, session);
    }

    // ------------------------------------------------------------------------
    // Registering

    public static IndexPage RegisterPage(TextStream? col, TextStream? title, TextStream? exp,
        TextStream? leaf, IndexSession session)
    {
        var newPage = session.F.Memory.Create<IndexPage>();
        newPage.NoElements = 0;
        newPage.KeyColour = Str.Duplicate(col);
        newPage.PageTitle = Str.Duplicate(title);
        newPage.PageExplanation = Str.Duplicate(exp);
        newPage.PageLeafname = Str.Duplicate(leaf);
        newPage.ForSession = session;
        Indexing.AddPage(session, newPage);
        return newPage;
    }

    public static IndexElement RegisterElement(TextStream? abb, IndexPage? owner, TextStream? title,
        TextStream? explanation)
    {
        if (owner is null)
            InternalErrorException.Raise("template creates index elements improperly", "inter/index-module/Chapter 2/Index Interpreter.w", 164);
        if (Str.Len(abb) > 2)
            InternalErrorException.Raise("abbreviation for index element too long", "inter/index-module/Chapter 2/Index Interpreter.w", 166);
        var ie = new IndexElement
        {
            OwningPage = owner!,
            AtomicNumber = ++owner!.NoElements,
            ChemicalSymbol = Str.Duplicate(abb),
            ElementName = Str.Duplicate(title),
            ExplanationKey = Str.Duplicate(explanation),
        };
        owner.Elements.Add(ie);
        return ie;
    }

    // ------------------------------------------------------------------------
    // Opening and closing HTML files

    public static TextStream? OpenFile(IndexPage? page, TextStream? indexLeaf, TextStream? title,
        int sub, IndexSession session)
    {
        var F = IndexLocations.Filename(session.Module, indexLeaf, sub);
        var IF = Streams.OpenToFile(session.Module.Foundation, F, TextEncoding.Utf8);
        if (IF is null) session.Module.Fatal("Can't open index file", "can't open index file", F);
        session.HtmlModule.InformPages.Header(IF, title, InstalledFiles.JavascriptForStandardPagesIres, page);
        IndexUtilities.ClearPageData(session);
        return IF;
    }

    public static void CloseIndexFile(TextStream? ifl, IndexSession session)
    {
        session.HtmlModule.InformPages.Footer(ifl);
        Streams.Close(ifl);
    }
}

/// <summary>A page of the index (upstream's <c>index_page</c>), whose allocation ID reaches the HTML.</summary>
public sealed class IndexPage : Allocated
{
    public int NoElements;
    public TextStream? KeyColour;
    public TextStream? PageTitle;
    public TextStream? PageExplanation;
    public TextStream? PageLeafname;
    public List<IndexElement> Elements { get; } = [];
    public IndexSession ForSession = null!;
}

/// <summary>An element of content on an index page (upstream's <c>index_element</c>).</summary>
public sealed class IndexElement
{
    /// <summary>1, 2, 3, ..., within its page.</summary>
    public int AtomicNumber;
    public TextStream? ChemicalSymbol;
    public TextStream? ElementName;
    public TextStream? ExplanationKey;
    public IndexPage OwningPage = null!;
}
