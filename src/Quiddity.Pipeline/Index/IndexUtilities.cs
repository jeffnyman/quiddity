// Ported from Inform 7, inter/index-module: Chapter 2/Index Utilities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Words;

namespace Quiddity.Index;

/// <summary>Miscellaneous utility functions for producing index content (upstream's <c>IndexUtilities::</c>).</summary>
public static class IndexUtilities
{
    /// <summary>
    /// Upstream's <c>LOOP_OVER_INVENTORY_PACKAGES(pack, i, node_list)</c>: the packages
    /// whose heads are in the array, with their positions. The array is read afresh at
    /// each step, as upstream's loop reads it.
    /// </summary>
    internal static IEnumerable<(InterPackage pack, int i)> InventoryPackages(InterNodeArray list)
    {
        for (var i = 0; i < InterNodeList.ArrayLen(list); i++)
        {
            var pack = PackageInstruction.AtThisHead(list.List[i].Node);
            if (pack is not null) yield return (pack, i);
        }
    }

    // ------------------------------------------------------------------------
    // Element banner

    public static void BannerLine(TextStream? OUT, IndexPage? page, int N, TextStream? sym,
        TextStream? name, TextStream? exp, string? link, LocalisationDictionary D, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        html.OpenWith(OUT, "table", "cellspacing=\"3\" border=\"0\" class=\"elementbanner\"");
        html.Open(OUT, "tr");

        // Write the banner mini-element-box
        var reference = page is not null ? page.AllocationId + 1 : 1;
        html.OpenWith(OUT, "td", "valign=\"top\" align=\"left\"");
        html.OpenWith(OUT, "div", "id=\"minibox%d_%d\" class=\"smallelementbox\"", reference, N);
        var dets = Str.New();
        f.WriteTo(dets, "class=\"elementlink\" title=\"%S\" ", name);
        if (link is not null) f.WriteTo(dets, "href=\"%s\"", link);
        else f.WriteTo(dets, "href=\"#\" onclick=\"click_element_box('segment%d'); return false;\"", N);
        html.OpenWith(OUT, "a", "%S", dets);
        html.BeginSpan(OUT, Str.Literal("elementtext"));
        f.WriteTo(OUT, "%S", sym);
        html.EndSpan(OUT);
        html.Close(OUT, "a");
        html.OpenWith(OUT, "div", "class=\"elementnumber\"");
        html.BeginSpan(OUT, Str.Literal("elementnumbertext"));
        f.WriteTo(OUT, "%d\n", N);
        html.EndSpan(OUT);
        html.Close(OUT, "div");
        html.Close(OUT, "div");
        html.Close(OUT, "td");

        // Write the row titling element
        html.OpenWith(OUT, "td", "style=\"width:100%%;\" align=\"left\" valign=\"top\"");
        html.OpenWith(OUT, "p", "style=\"margin-top:0px;padding-top:0px;" +
            "margin-bottom:0px;padding-bottom:0px;line-height:150%%;\"");
        f.WriteTo(OUT, "<b>%S</b> &mdash; \n", name);
        session.HtmlModule.Localisation.Roman(OUT, D, exp);
        html.Close(OUT, "p");
        html.Close(OUT, "td");

        html.Close(OUT, "tr");
        html.Close(OUT, "table");
        f.WriteTo(OUT, "\n");
    }

    // ------------------------------------------------------------------------
    // Links to source

    public static void Link(TextStream? OUT, int wn, IndexSession session) =>
        LinkToLocation(OUT, session.WordLocation(wn), true, session);

    public static void LinkPackage(TextStream? OUT, InterPackage? pack, IndexSession session)
    {
        var at = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^at")));
        if (at > 0) Link(OUT, at, session);
    }

    public static void LinkLocation(TextStream? OUT, SourceLocation sl, IndexSession session) =>
        LinkToLocation(OUT, sl, true, session);

    public static void LinkTo(TextStream? OUT, int wn, bool nonbreakingSpace, IndexSession session) =>
        LinkToLocation(OUT, session.WordLocation(wn), nonbreakingSpace, session);

    public static void LinkToLocation(TextStream? OUT, SourceLocation sl, bool nonbreakingSpace, IndexSession session)
    {
        var E = session.Module.ExtensionOfSource?.Invoke(sl.FileOfOrigin);
        if (E is not null)
        {
            if (E.IsStandard == false)
            {
                session.F.WriteTo(OUT, nonbreakingSpace ? "&nbsp;" : " ");
                E.BeginLink(OUT);
                session.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/Revealext.png");
                E.EndLink(OUT);
            }
            return;
        }
        session.HtmlModule.SourceLinks.Link(OUT, sl, nonbreakingSpace);
    }

    // ------------------------------------------------------------------------
    // Links to documentation

    public static void LinkToDocumentation(TextStream? OUT, InterPackage? pack, IndexSession session)
    {
        var doc = Metadata.OptionalTextual(pack, Str.Literal("^documentation"));
        if (Str.Len(doc) > 0) session.HtmlModule.DocReferences.Link(OUT, doc);
    }

    // ------------------------------------------------------------------------
    // Links to detail pages

    public static void DetailLink(TextStream? OUT, string stub, int sub, bool down, IndexSession session)
    {
        session.F.WriteTo(OUT, "&nbsp;");
        session.Html.OpenWith(OUT, "a", "href=%s%d_%s.html", down ? "Details/" : "", sub, stub);
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/Beneath.png");
        session.Html.Close(OUT, "a");
    }

    // ------------------------------------------------------------------------
    // "See below" links

    public static void BelowLink(TextStream? OUT, TextStream? p, IndexSession session)
    {
        session.F.WriteTo(OUT, "&nbsp;");
        session.Html.OpenWith(OUT, "a", "href=#%S", p);
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/Below.png");
        session.Html.Close(OUT, "a");
    }

    public static void Anchor(TextStream? OUT, TextStream? p, IndexSession session)
    {
        session.Html.OpenWith(OUT, "a", "name=%S", p);
        session.Html.Close(OUT, "a");
    }

    public static void BelowLinkNumbered(TextStream? OUT, int n, IndexSession session)
    {
        session.F.WriteTo(OUT, "&nbsp;");
        session.Html.OpenWith(OUT, "a", "href=#A%d", n);
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/Below.png");
        session.Html.Close(OUT, "a");
    }

    public static void AnchorNumbered(TextStream? OUT, int n, IndexSession session)
    {
        session.Html.OpenWith(OUT, "a", "name=A%d", n);
        session.Html.Close(OUT, "a");
    }

    // ------------------------------------------------------------------------
    // "Show extra" links, and also a spacer of equivalent width

    public static void ExtraLink(TextStream? OUT, int id, IndexSession session)
    {
        session.Html.OpenWith(OUT, "a",
            "href=\"#\" onclick=\"showExtra('extra%d', 'plus%d'); return false;\"", id, id);
        session.Html.TagWith(OUT, "img", "border=0 id=\"plus%d\" src=inform:/doc_images/extra.png", id);
        session.Html.Close(OUT, "a");
        session.F.WriteTo(OUT, "&nbsp;");
    }

    public static void ExtraAllLinkWith(TextStream? OUT, int nr, string icon, IndexSession session)
    {
        session.Html.OpenWith(OUT, "a", "href=\"#\" onclick=\"showAllResp(%d); return false;\"", nr);
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/%s.png", icon);
        session.Html.Close(OUT, "a");
        session.F.WriteTo(OUT, "&nbsp;");
    }

    public static void ExtraLinkWith(TextStream? OUT, int id, string icon, IndexSession session)
    {
        session.Html.OpenWith(OUT, "a",
            "href=\"#\" onclick=\"showResp('extra%d', 'plus%d'); return false;\"", id, id);
        session.Html.TagWith(OUT, "img", "border=0 id=\"plus%d\" src=inform:/doc_images/%s.png", id, icon);
        session.Html.Close(OUT, "a");
        session.F.WriteTo(OUT, "&nbsp;");
    }

    public static void NoextraLink(TextStream? OUT, IndexSession session)
    {
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/noextra.png");
        session.F.WriteTo(OUT, "&nbsp;");
    }

    public static void ExtraDivOpen(TextStream? OUT, int id, int indent, TextStream? colour, IndexSession session)
    {
        session.Html.OpenWith(OUT, "div", "id=\"extra%d\" style=\"display: none;\"", id);
        session.Html.OpenIndentedP(OUT, indent, "");
        session.Html.OpenColouredBox(OUT, colour, Quiddity.Foundation.Html.RoundBoxTop + Quiddity.Foundation.Html.RoundBoxBottom);
    }

    public static void ExtraDivClose(TextStream? OUT, TextStream? colour, IndexSession session)
    {
        session.Html.CloseColouredBox(OUT, colour, Quiddity.Foundation.Html.RoundBoxTop + Quiddity.Foundation.Html.RoundBoxBottom);
        session.Html.Close(OUT, "p");
        session.Html.Close(OUT, "div");
    }

    public static void ExtraDivOpenNested(TextStream? OUT, int id, int indent, IndexSession session)
    {
        session.Html.OpenWith(OUT, "div", "id=\"extra%d\" style=\"display: none;\"", id);
        session.Html.OpenIndentedP(OUT, indent, "");
    }

    public static void ExtraDivCloseNested(TextStream? OUT, IndexSession session)
    {
        session.Html.Close(OUT, "p");
        session.Html.Close(OUT, "div");
    }

    // ------------------------------------------------------------------------
    // "Deprecation" icons

    public static void DeprecationIcon(TextStream? OUT, int id, IndexSession session)
    {
        session.Html.OpenWith(OUT, "a",
            "href=\"#\" onclick=\"showExtra('extra%d', 'plus%d'); return false;\"", id, id);
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/deprecated.png");
        session.Html.Close(OUT, "a");
        session.F.WriteTo(OUT, "&nbsp;");
    }

    // ------------------------------------------------------------------------
    // Miscellaneous utilities

    /// <summary>Prints a double-quoted word into the index, without its surrounding quotes.</summary>
    public static void Dequote(TextStream? OUT, WideText p, IndexSession session)
    {
        if (p[0] == 0 || p[1] == 0) return;
        for (var i = 1; p[i + 1] != 0; i++)
        {
            var c = p[i];
            switch (c)
            {
                case '"': session.F.WriteTo(OUT, "&quot;"); break;
                default: Streams.PutC(c, OUT); break;
            }
        }
    }

    /// <summary>The "definition area" for content, usually a heading inside an extension.</summary>
    public static void ShowDefinitionArea(TextStream? OUT, InterPackage? headingPack,
        bool showIfUnhyphenated, IndexSession session)
    {
        var parts = Metadata.ReadOptionalNumeric(headingPack, Str.Literal("^parts"));
        if (parts == 1 && showIfUnhyphenated == false) return;
        session.Html.Open(OUT, "b");
        switch (parts)
        {
            case 1:
                session.F.WriteTo(OUT, "%S", Metadata.OptionalTextual(headingPack, Str.Literal("^part1")));
                break;
            case 2:
                session.F.WriteTo(OUT, "%S", Metadata.OptionalTextual(headingPack, Str.Literal("^part2")));
                break;
            case 3:
                session.F.WriteTo(OUT, "%S - %S",
                    Metadata.OptionalTextual(headingPack, Str.Literal("^part2")),
                    Metadata.OptionalTextual(headingPack, Str.Literal("^part3")));
                break;
        }
        session.Html.Close(OUT, "b");
        session.Html.Tag(OUT, "br");
    }

    /// <summary>Writes the name of a kind, given the package of its kind constructor.</summary>
    public static void KindName(TextStream? OUT, InterPackage? pack, bool plural,
        bool withLinks, IndexSession session)
    {
        if (pack is null) return;
        var key = plural ? Str.Literal("^index_plural") : Str.Literal("^index_singular");
        session.F.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, key));
        if (withLinks) LinkPackage(OUT, pack, session);
    }

    // ------------------------------------------------------------------------
    // Page state

    /// <summary>Called whenever a new page is written.</summary>
    public static void ClearPageData(IndexSession session)
    {
        session.Page.RsUniqueXtraNo = 1;
        session.Page.IxShowIndexLinks = true;
        session.Page.RowStripe = false;
        session.Page.IndexingRoom = null;
    }

    public static int ExtraId(IndexSession session) => session.Page.RsUniqueXtraNo++;

    public static void ListSuppressIndexedLinks(IndexSession session) => session.Page.IxShowIndexLinks = false;

    public static void ListResumeIndexedLinks(IndexSession session) => session.Page.IxShowIndexLinks = true;

    public static bool ShowingLinks(IndexSession session) => session.Page.IxShowIndexLinks;

    public static bool Stripe(IndexSession session)
    {
        session.Page.RowStripe = !session.Page.RowStripe;
        return session.Page.RowStripe;
    }

    public static FauxInstance? RoomBeingIndexed(IndexSession session) => session.Page.IndexingRoom;

    public static void SetRoomBeingIndexed(FauxInstance? I, IndexSession session) => session.Page.IndexingRoom = I;
}

/// <summary>The state of the page being written (upstream's <c>index_page_data</c>).</summary>
internal sealed class IndexPageData
{
    public int RsUniqueXtraNo;
    public bool IxShowIndexLinks;
    public bool RowStripe;
    public FauxInstance? IndexingRoom;
}
