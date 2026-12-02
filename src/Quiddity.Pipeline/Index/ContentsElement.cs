// Ported from Inform 7, inter/index-module: Chapter 3/Contents Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>The Contents element (C) of the index (upstream's <c>ContentsElement::</c>).</summary>
public static class ContentsElement
{
    /// <summary>Upstream's <c>NOT_APPLICABLE</c>, used here as a third truth value.</summary>
    private const int NotApplicable = -1;

    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var I = Indexing.GetTree(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.ExtensionNodes, MakeSynopticModuleStage.CategoryOrder);
        InterNodeList.ArraySort(inv.HeadingNodes, MakeSynopticModuleStage.ModuleOrder);

        // Write a sort of half-title page
        html.Open(OUT, "p");
        f.WriteTo(OUT, "<b>");
        var pack = InterPackage.FromUrl(I, Str.Literal("/main/completion/bibliographic"));
        var title = Metadata.OptionalTextual(pack, Str.Literal("^title"));
        var author = Metadata.OptionalTextual(pack, Str.Literal("^author"));
        if (Str.Len(title) > 0)
        {
            if (Str.Len(author) > 0)
                loc.RomanTT(OUT, LD, Str.Literal("Index.Elements.C.Titling"), title, author);
            else
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.C.AnonymousTitling"), title);
        }
        f.WriteTo(OUT, "</b>");
        html.Close(OUT, "p");

        // Index the headings
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.C.ContentsHeading"));
        html.Close(OUT, "p");
        int minPositiveLevel = 10, entriesWritten = 0;
        foreach (var (headingPack, _) in IndexUtilities.InventoryPackages(inv.HeadingNodes))
            if (Metadata.ReadNumeric(headingPack, Str.Literal("^indexable")) != 0)
            {
                var L = unchecked((int)Metadata.ReadNumeric(headingPack, Str.Literal("^level")));
                if (L > 0 && L < minPositiveLevel) minPositiveLevel = L;
            }
        foreach (var (headingPack, _) in IndexUtilities.InventoryPackages(inv.HeadingNodes))
            if (Metadata.ReadNumeric(headingPack, Str.Literal("^indexable")) != 0)
            {
                IndexThisEntry(OUT, headingPack, minPositiveLevel, LD, session);
                entriesWritten++;
            }

        if (entriesWritten == 0)
        {
            html.Open(OUT, "p");
            f.WriteTo(OUT, "(");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.C.NoContents"));
            f.WriteTo(OUT, ")");
            html.Close(OUT, "p");
            f.WriteTo(OUT, "\n");
        }

        // Index the extensions
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.C.ExtensionsHeading"));
        html.Close(OUT, "p");
        IndexExtensionsIncludedBy(OUT, inv, null, 0, LD, session);
        foreach (var (extPack, _) in IndexUtilities.InventoryPackages(inv.ExtensionNodes))
        {
            var byId = Metadata.OptionalSymbol(extPack, Str.Literal("^included_by"));
            if (byId is not null) IndexExtensionsIncludedBy(OUT, inv, byId, NotApplicable, LD, session);
        }
        IndexExtensionsIncludedBy(OUT, inv, null, 1, LD, session);
    }

    private static void IndexThisEntry(TextStream? OUT, InterPackage headingPack, int minPositiveLevel,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var L = unchecked((int)Metadata.ReadNumeric(headingPack, Str.Literal("^level")));
        // indent to correct tab position
        html.OpenWith(OUT, "ul", "class=\"leaders\""); f.WriteTo(OUT, "\n");
        var indUsed = unchecked((int)Metadata.ReadNumeric(headingPack, Str.Literal("^indentation")));
        if (L == 0) indUsed = 1;
        html.OpenWith(OUT, "li", "class=\"leaded indent%d\"", indUsed);
        html.BeginSpan(OUT, null);
        f.WriteTo(OUT, "%S", Metadata.RequiredTextual(headingPack, Str.Literal("^text")));
        html.EndSpan(OUT);
        html.BeginSpan(OUT, null);
        if (L > minPositiveLevel) html.BeginSpan(OUT, Str.Literal("indexgrey"));
        WordCount(OUT, headingPack, LD, session);
        if (L > minPositiveLevel) html.EndSpan(OUT);
        // place a link to the relevant line of the primary source text
        IndexUtilities.LinkPackage(OUT, headingPack, session);
        html.EndSpan(OUT);
        html.Close(OUT, "li");
        html.Close(OUT, "ul");
        f.WriteTo(OUT, "\n");
        var summary = Metadata.OptionalTextual(headingPack, Str.Literal("^summary"));
        if (Str.Len(summary) > 0)
        {
            html.OpenIndentedP(OUT, indUsed + 1, "hanging");
            html.BeginSpan(OUT, Str.Literal("indexgrey"));
            f.WriteTo(OUT, "<i>%S</i>", summary);
            html.EndSpan(OUT);
            html.Close(OUT, "p");
        }
    }

    /// <summary>
    /// Shows how extensions have included each other: those included by
    /// <paramref name="ownerId"/>, filtered by <paramref name="autoIncluded"/> (1 for
    /// automatically, 0 from the source, or upstream's <c>NOT_APPLICABLE</c>).
    /// </summary>
    public static void IndexExtensionsIncludedBy(TextStream? OUT, TreeInventory inv,
        InterSymbol? ownerId, int autoIncluded, LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var showHead = true;
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.ExtensionNodes))
        {
            var byId = Metadata.OptionalSymbol(pack, Str.Literal("^included_by"));
            if (byId == ownerId)
            {
                if (autoIncluded != NotApplicable &&
                    unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^auto_included"))) != autoIncluded)
                    continue;
                if (showHead)
                {
                    html.OpenIndentedP(OUT, 2, "hanging");
                    html.BeginSpan(OUT, Str.Literal("indexgrey"));
                    if (autoIncluded == 1)
                        loc.Roman(OUT, LD, Str.Literal("Index.Elements.C.IncludedAutomatically"));
                    else if (autoIncluded == 0)
                        loc.Roman(OUT, LD, Str.Literal("Index.Elements.C.IncludedFromSource"));
                    else
                    {
                        var ownerPack = InterPackage.Container(ownerId!.DefinitionNode);
                        loc.RomanT(OUT, LD, Str.Literal("Index.Elements.C.IncludedBy"),
                            Metadata.OptionalTextual(ownerPack, Str.Literal("^title")));
                    }
                    html.EndSpan(OUT);
                    html.Close(OUT, "p");
                    showHead = false;
                }

                // Index this extension
                html.OpenWith(OUT, "ul", "class=\"leaders\"");
                html.OpenWith(OUT, "li", "class=\"leaded indent2\"");
                html.BeginSpan(OUT, null);
                f.WriteTo(OUT, "%S ", Metadata.RequiredTextual(pack, Str.Literal("^title")));
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^standard")) == 0)
                {
                    IndexUtilities.LinkPackage(OUT, pack, session); f.WriteTo(OUT, "&nbsp;&nbsp;");
                }

                if (autoIncluded != 1) f.WriteTo(OUT, "by %S ", Metadata.RequiredTextual(pack, Str.Literal("^author")));
                var v = Metadata.RequiredTextual(pack, Str.Literal("^version"));
                if (Str.Len(v) > 0)
                {
                    html.BeginSpan(OUT, Str.Literal("smaller"));
                    loc.RomanT(OUT, LD, Str.Literal("Index.Elements.C.Version"), v);
                    html.EndSpan(OUT);
                    f.WriteTo(OUT, " ");
                }
                var ec = Metadata.OptionalTextual(pack, Str.Literal("^extra_credit"));
                if (Str.Len(ec) > 0)
                {
                    html.BeginSpan(OUT, Str.Literal("smaller"));
                    f.WriteTo(OUT, "(%S) ", ec);
                    html.EndSpan(OUT);
                }
                html.EndSpan(OUT);
                html.BeginSpan(OUT, null);
                WordCount(OUT, pack, LD, session);
                if (byId is null)
                {
                    var at = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^included_at")));
                    if (at > 0) IndexUtilities.Link(OUT, at, session);
                }
                html.EndSpan(OUT);
                html.Close(OUT, "li");
                html.Close(OUT, "ul");
                f.WriteTo(OUT, "\n");
            }
        }
    }

    public static void WordCount(TextStream? OUT, InterPackage pack, LocalisationDictionary LD, IndexSession session) =>
        session.HtmlModule.Localisation.RomanI(OUT, LD, Str.Literal("Index.Elements.C.Words"),
            unchecked((int)Metadata.ReadNumeric(pack, Str.Literal("^word_count"))));
}
