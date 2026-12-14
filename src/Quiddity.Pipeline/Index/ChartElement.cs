// Ported from Inform 7, inter/index-module: Chapter 3/Chart Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The Chart element (Ch) of the index: a table of kinds of value, followed by
/// descriptions of each (upstream's <c>ChartElement::</c>).
/// </summary>
public static class ChartElement
{
    public const int LowestIndexPriority = 100;

    /// <summary>This limitation exists just to catch errors.</summary>
    public const int MaxObjectIndexDepth = 10000;

    public static void Render(TextStream? OUT, IndexSession session)
    {
        var html = session.Html;
        var D = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.KindNodes, MakeSynopticModuleStage.ModuleOrder);
        InterNodeList.ArraySort(inv.InstanceNodes, MakeSynopticModuleStage.ModuleOrder);
        html.BeginWideHtmlTable(OUT);
        var pass = 1;
        DottyRow(OUT, session);
        TitlingRow(OUT, D, session);
        DottyRow(OUT, session);
        RubricBelowChart(OUT, D, session);
        RunThroughKindsInPriorityOrder(OUT, inv, pass, D, session);
        DottyRow(OUT, session);
        html.EndHtmlTable(OUT);
        pass = 2;
        RunThroughKindsInPriorityOrder(OUT, inv, pass, D, session);

        // Explain about covariance and contravariance
        html.Open(OUT, "p");
        html.TagWith(OUT, "a", "name=contra");
        html.BeginSpan(OUT, Str.Literal("smaller"));
        session.HtmlModule.Localisation.Roman(OUT, D, Str.Literal("Index.Elements.Ch.CovarianceGloss"));
        html.EndSpan(OUT);
        html.Close(OUT, "p");
    }

    /// <summary>
    /// Kinds are grouped in "priority" order: a lower number puts a kind higher up, and
    /// kinds with priority 0 do not appear at all.
    /// </summary>
    private static void RunThroughKindsInPriorityOrder(TextStream? OUT, TreeInventory inv, int pass,
        LocalisationDictionary D, IndexSession session)
    {
        for (var priority = 1; priority <= LowestIndexPriority; priority++)
        {
            foreach (var (pack, i) in IndexUtilities.InventoryPackages(inv.KindNodes))
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_subkind_of_object")) == 0 &&
                    priority == unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^index_priority"))))
                {
                    if (priority == 8 || Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_definite")) != 0)
                        IndexThisKindPackage(OUT, inv, pack, i, priority, pass, D, session);
                }
            if (priority == 1 || priority == 6 || priority == 7)
            {
                if (pass == 1)
                {
                    DottyRow(OUT, session);
                    if (priority == 7)
                    {
                        SecondTitlingRow(OUT, D, session);
                        DottyRow(OUT, session);
                    }
                }
                else session.Html.Tag(OUT, "hr");
            }
        }
    }

    private static void TitlingRow(TextStream? OUT, LocalisationDictionary D, IndexSession session)
    {
        var html = session.Html;
        html.FirstHtmlColumnNowrap(OUT, 0, Str.Literal("headingrow"));
        session.F.WriteTo(OUT, "<b>");
        session.HtmlModule.Localisation.Roman(OUT, D, Str.Literal("Index.Elements.Ch.BasicKinds"));
        session.F.WriteTo(OUT, "</b>");
        IndexKindColHead(OUT, Str.Literal("Index.Elements.Ch.DefaultColumn"), "default", D, session);
        IndexKindColHead(OUT, Str.Literal("Index.Elements.Ch.RepeatColumn"), "repeat", D, session);
        IndexKindColHead(OUT, Str.Literal("Index.Elements.Ch.PropsColumn"), "props", D, session);
        IndexKindColHead(OUT, Str.Literal("Index.Elements.Ch.UnderColumn"), "under", D, session);
        html.EndHtmlRow(OUT);
    }

    private static void SecondTitlingRow(TextStream? OUT, LocalisationDictionary D, IndexSession session)
    {
        var html = session.Html;
        html.FirstHtmlColumnNowrap(OUT, 0, Str.Literal("headingrow"));
        session.F.WriteTo(OUT, "<b>");
        session.HtmlModule.Localisation.Roman(OUT, D, Str.Literal("Index.Elements.Ch.NewKinds"));
        session.F.WriteTo(OUT, "</b>");
        IndexKindColHead(OUT, Str.Literal("Index.Elements.Ch.DefaultColumn"), "default", D, session);
        IndexKindColHead(OUT, null, null, D, session);
        IndexKindColHead(OUT, null, null, D, session);
        IndexKindColHead(OUT, null, null, D, session);
        html.EndHtmlRow(OUT);
    }

    private static void DottyRow(TextStream? OUT, IndexSession session)
    {
        var html = session.Html;
        html.OpenWith(OUT, "tr", "class=\"tintedrow\"");
        html.OpenWith(OUT, "td", "height=\"1\" colspan=\"5\" cellpadding=\"0\"");
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
    }

    private static void RubricBelowChart(TextStream? OUT, LocalisationDictionary D, IndexSession session)
    {
        foreach (var (id, key) in new[] {
            ("default", "Index.Elements.Ch.DefaultGloss"), ("repeat", "Index.Elements.Ch.RepeatGloss"),
            ("props", "Index.Elements.Ch.PropsGloss"), ("under", "Index.Elements.Ch.UnderGloss") })
        {
            var html = session.Html;
            html.OpenWith(OUT, "tr", "style=\"display:none\" id=\"%s\"", id);
            html.OpenWith(OUT, "td", "colspan=\"5\"");
            session.HtmlModule.Localisation.Roman(OUT, D, Str.Literal(key));
            html.Tag(OUT, "hr");
            html.Close(OUT, "td");
            html.Close(OUT, "tr");
        }
    }

    /// <summary>A kind, as a row of the table in pass 1, or as a paragraph of text in pass 2.</summary>
    private static void IndexThisKindPackage(TextStream? OUT, TreeInventory inv, InterPackage pack, int i,
        int priority, int pass, LocalisationDictionary D, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        switch (pass)
        {
            case 1:
                {
                    string? repeat = "cross", props = "cross", under = "cross";
                    var shaded = Metadata.ReadOptionalNumeric(pack, Str.Literal("^shaded_in_index")) != 0;
                    if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^finite_domain")) != 0) repeat = "tick";
                    if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^has_properties")) != 0) props = "tick";
                    if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^understandable")) != 0) under = "tick";
                    if (priority == 8) { repeat = null; props = null; under = null; }
                    BeginChartRow(OUT, session);
                    IndexKindNameCell(OUT, shaded, i, pack, session);
                    EndChartRow(OUT, shaded, pack, repeat, props, under, session);
                    break;
                }
            case 2:
                {
                    // Write heading for the detailed index entry for this kind
                    html.OpenIndentedP(OUT, 1, "halftight");
                    IndexUtilities.AnchorNumbered(OUT, i, session);
                    f.WriteTo(OUT, "<b>"); IndexUtilities.KindName(OUT, pack, false, true, session); f.WriteTo(OUT, "</b>");
                    f.WriteTo(OUT, " (");
                    loc.Italic(OUT, D, Str.Literal("Index.Elements.Ch.Plural"));
                    f.WriteTo(OUT, " ");
                    IndexUtilities.KindName(OUT, pack, true, false, session); f.WriteTo(OUT, ")");
                    IndexUtilities.LinkToDocumentation(OUT, pack, session);
                    html.Close(OUT, "p");
                    var variance = Metadata.OptionalTextual(pack, Str.Literal("^variance"));
                    if (Str.Len(variance) > 0)
                    {
                        html.OpenIndentedP(OUT, 1, "tight");
                        f.WriteTo(OUT, "<i>%S&nbsp;", variance);
                        html.OpenWith(OUT, "a", "href=#contra");
                        html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/shelp.png");
                        html.Close(OUT, "a");
                        f.WriteTo(OUT, "</i>");
                        html.Close(OUT, "p");
                    }

                    html.OpenIndentedP(OUT, 1, "tight");

                    // Index kinds of kinds matched by this kind
                    var fl = false;
                    f.WriteTo(OUT, "<i>Matches:</i> ");
                    foreach (var confPack in InterTree.Subpackages(pack, Str.Literal("_conformance")))
                    {
                        var xref = Metadata.OptionalSymbol(confPack, Str.Literal("^conformed_to"));
                        var other = InterPackage.Container(xref!.DefinitionNode);
                        if (fl) f.WriteTo(OUT, ", ");
                        IndexUtilities.KindName(OUT, other, false, true, session);
                        fl = true;
                    }
                    html.Tag(OUT, "br");

                    // Index explanatory text supplied for a kind
                    IndexInferences(OUT, pack, false, session);

                    // Index literal patterns which can specify this kind
                    var notation = Metadata.OptionalTextual(pack, Str.Literal("^notation"));
                    if (Str.Len(notation) > 0)
                    {
                        f.WriteTo(OUT, "%S", notation);
                        html.Tag(OUT, "br");
                    }

                    // Index possible values of an enumerated kind
                    if (Str.Ne(Metadata.RequiredTextual(pack, Str.Literal("^printed_name")), Str.Literal("object")))
                        if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^instance_count")) > 0)
                            IndexInstances(OUT, inv, pack, 1, session);
                    html.Close(OUT, "p");
                    break;
                }
        }
        if (Str.Eq(Metadata.RequiredTextual(pack, Str.Literal("^printed_name")), Str.Literal("object")))
            IndexSubkinds(OUT, inv, pack, 2, pass, session);
    }

    // ------------------------------------------------------------------------
    // Kind table construction

    /// <summary>The cell heading a column, linked to the part of the rubric explaining it.</summary>
    public static void IndexKindColHead(TextStream? OUT, TextStream? key, string? anchor,
        LocalisationDictionary D, IndexSession session)
    {
        var html = session.Html;
        html.NextHtmlColumnNowrap(OUT, 0);
        session.F.WriteTo(OUT, "<i>");
        if (Str.Len(key) > 0) session.HtmlModule.Localisation.Roman(OUT, D, key);
        session.F.WriteTo(OUT, "</i>&nbsp;");
        if (anchor is not null)
        {
            html.OpenWith(OUT, "a", "href=\"#\" onClick=\"showBasic('%s');\"", anchor);
            html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/shelp.png");
            html.Close(OUT, "a");
        }
    }

    public static void BeginChartRow(TextStream? OUT, IndexSession session)
    {
        var col = Str.Literal("stripeone");
        if (IndexUtilities.Stripe(session) == false) col = Str.Literal("stripetwo");
        session.Html.FirstHtmlColumnNowrap(OUT, 0, col);
    }

    public static bool IndexKindNameCell(TextStream? OUT, bool shaded, int posn, InterPackage pack,
        IndexSession session)
    {
        var html = session.Html;
        if (shaded) html.BeginSpan(OUT, Str.Literal("indexgrey"));
        IndexUtilities.KindName(OUT, pack, false, true, session);
        if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_quasinumerical")) != 0)
        {
            session.F.WriteTo(OUT, "&nbsp;");
            html.OpenWith(OUT, "a", "href=\"Kinds.html?segment2\"");
            html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/calc1.png");
            html.Close(OUT, "a");
        }
        IndexUtilities.LinkToDocumentation(OUT, pack, session);
        var i = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^instance_count")));
        if (i >= 1) session.F.WriteTo(OUT, " [%d]", i);
        IndexUtilities.BelowLinkNumbered(OUT, posn, session);
        if (shaded) html.EndSpan(OUT);
        return shaded;
    }

    public static void EndChartRow(TextStream? OUT, bool shaded, InterPackage pack,
        string? tick1, string? tick2, string? tick3, IndexSession session)
    {
        var html = session.Html;
        if (tick1 is not null) html.NextHtmlColumn(OUT, 0);
        else html.NextHtmlColumnSpanning(OUT, 0, 4);
        if (shaded) html.BeginSpan(OUT, Str.Literal("indexgrey"));
        session.F.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, Str.Literal("^index_default")));
        if (shaded) html.EndSpan(OUT);
        if (tick1 is not null)
        {
            html.NextHtmlColumnCentred(OUT, 0);
            html.TagWith(OUT, "img", "border=0 alt=\"%s\" src=inform:/doc_images/%s%s.png",
                tick1, shaded ? "grey" : "", tick1);
            html.NextHtmlColumnCentred(OUT, 0);
            if (tick2 is not null)
                html.TagWith(OUT, "img", "border=0 alt=\"%s\" src=inform:/doc_images/%s%s.png",
                    tick2, shaded ? "grey" : "", tick2);
            html.NextHtmlColumnCentred(OUT, 0);
            if (tick3 is not null)
                html.TagWith(OUT, "img", "border=0 alt=\"%s\" src=inform:/doc_images/%s%s.png",
                    tick3, shaded ? "grey" : "", tick3);
        }
        html.EndHtmlRow(OUT);
    }

    // ------------------------------------------------------------------------
    // Recursing through subkinds

    public static void IndexSubkinds(TextStream? OUT, TreeInventory inv, InterPackage pack,
        int depth, int pass, IndexSession session)
    {
        foreach (var (subkindPack, _) in IndexUtilities.InventoryPackages(inv.KindNodes))
            if (Metadata.ReadOptionalNumeric(subkindPack, Str.Literal("^is_subkind_of_object")) != 0)
            {
                var superWeak = Metadata.OptionalSymbol(subkindPack, Str.Literal("^superkind"));
                if (superWeak is not null && InterPackage.Container(superWeak.DefinitionNode) == pack)
                    IndexObjectKind(OUT, inv, subkindPack, depth, pass, session);
            }
    }

    public static void IndexObjectKind(TextStream? OUT, TreeInventory inv, InterPackage pack,
        int depth, int pass, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var D = Indexing.GetLocalisation(session);
        if (depth == MaxObjectIndexDepth) InternalErrorException.Raise("MAX_OBJECT_INDEX_DEPTH exceeded", "inter/index-module/Chapter 3/Chart Element.w", 312);
        var classS = Metadata.OptionalSymbol(pack, Str.Literal("^object_class"));
        if (classS is null) InternalErrorException.Raise("no class for object kind", "inter/index-module/Chapter 3/Chart Element.w", 314);
        var anchor = InterSymbol.Identifier(classS);
        var shaded = false;

        // Begin the object citation line
        if (pass == 1) BeginChartRow(OUT, session);
        if (pass == 2)
        {
            html.OpenIndentedP(OUT, depth, "halftight");
            IndexUtilities.Anchor(OUT, anchor, session);
        }

        // Index the name part of the object citation
        if (pass == 1)
        {
            var c = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^instance_count")));
            if (c == 0 && pass == 1) shaded = true;
            if (shaded) html.BeginSpan(OUT, Str.Literal("indexgrey"));
            QuoteObjectName(OUT, pack, pass, D, session);
            if (shaded) html.EndSpan(OUT);
            if (pass == 1 && c > 0) f.WriteTo(OUT, " [%d]", c);
        }
        else
        {
            QuoteObjectName(OUT, pack, pass, D, session);
        }

        // Index the link icons part of the object citation
        IndexUtilities.LinkPackage(OUT, pack, session);
        IndexUtilities.LinkToDocumentation(OUT, pack, session);
        if (pass == 1) IndexUtilities.BelowLink(OUT, anchor, session);

        // End the object citation line
        if (pass == 1) EndChartRow(OUT, shaded, pack, "tick", "tick", "tick", session);
        if (pass == 2) html.Close(OUT, "p");

        if (pass == 2)
        {
            // Add a subsidiary paragraph of details about this object
            html.OpenIndentedP(OUT, depth, "tight");
            IndexInferences(OUT, pack, true, session);
            html.Close(OUT, "p");
            IndexInstances(OUT, inv, pack, depth, session);
        }
        IndexSubkinds(OUT, inv, pack, depth + 1, pass, session);
    }

    private static void QuoteObjectName(TextStream? OUT, InterPackage pack, int pass,
        LocalisationDictionary D, IndexSession session)
    {
        var f = session.F;
        if (pass == 2) f.WriteTo(OUT, "<b>");
        IndexUtilities.KindName(OUT, pack, false, false, session);
        if (pass == 2) f.WriteTo(OUT, "</b>");
        if (pass == 2)
        {
            f.WriteTo(OUT, " (");
            session.HtmlModule.Localisation.Italic(OUT, D, Str.Literal("Index.Elements.Ch.Plural"));
            f.WriteTo(OUT, " ");
            IndexUtilities.KindName(OUT, pack, true, false, session);
            f.WriteTo(OUT, ")");
        }
    }

    public static void IndexInstances(TextStream? OUT, TreeInventory inv, InterPackage pack,
        int depth, IndexSession session)
    {
        var html = session.Html;
        html.OpenIndentedP(OUT, depth, "tight");
        var c = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^instance_count")));
        if (c >= 10)
        {
            var xtra = IndexUtilities.ExtraId(session);
            IndexUtilities.ExtraLink(OUT, xtra, session);
            html.BeginSpan(OUT, Str.Literal("indexgrey"));
            session.F.WriteTo(OUT, "%d ", c);
            IndexUtilities.KindName(OUT, pack, true, false, session);
            html.EndSpan(OUT);
            html.Close(OUT, "p");
            IndexUtilities.ExtraDivOpen(OUT, xtra, depth + 1, Str.Literal("indexmorebox"), session);
            ItemiseInstances(OUT, inv, pack, session);
            IndexUtilities.ExtraDivClose(OUT, Str.Literal("indexmorebox"), session);
        }
        else
        {
            ItemiseInstances(OUT, inv, pack, session);
            html.Close(OUT, "p");
        }
    }

    private static void ItemiseInstances(TextStream? OUT, TreeInventory inv, InterPackage pack,
        IndexSession session)
    {
        var c = 0;
        foreach (var (iPack, _) in IndexUtilities.InventoryPackages(inv.InstanceNodes))
        {
            var strongKindId = Metadata.OptionalSymbol(iPack, Str.Literal("^kind_xref"));
            if (strongKindId is not null && InterPackage.Container(strongKindId.DefinitionNode) == pack)
            {
                if (c > 0) session.F.WriteTo(OUT, ", ");
                c++;
                session.Html.BeginSpan(OUT, Str.Literal("indexgrey"));
                session.F.WriteTo(OUT, "%S", Metadata.OptionalTextual(iPack, Str.Literal("^name")));
                session.Html.EndSpan(OUT);
                IndexUtilities.LinkPackage(OUT, iPack, session);
            }
        }
    }

    /// <summary>Here the package can be either an instance or a kind package.</summary>
    public static void IndexInferences(TextStream? OUT, InterPackage pack, bool brief, IndexSession session)
    {
        var explanation = Metadata.OptionalTextual(pack, Str.Literal("^specification"));
        if (Str.Len(explanation) > 0)
        {
            session.F.WriteTo(OUT, "%S", explanation);
            session.Html.Tag(OUT, "br");
        }
        TextStream? material;
        if (brief) material = Metadata.OptionalTextual(pack, Str.Literal("^brief_inferences"));
        else material = Metadata.OptionalTextual(pack, Str.Literal("^inferences"));
        session.F.WriteTo(OUT, "%S", material);
    }
}
