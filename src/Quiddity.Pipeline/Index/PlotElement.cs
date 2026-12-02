// Ported from Inform 7, inter/index-module: Chapter 3/Plot Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;

namespace Quiddity.Index;

/// <summary>The Plot element (Pl) of the index: the map of scenes in time (upstream's <c>PlotElement::</c>).</summary>
public static class PlotElement
{
    public const int StartOfPlayEnd = -1;
    public const int NeverHappensEnd = -2;

    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var inv = Indexing.GetInventory(session);
        var I = Indexing.GetTree(session);
        var LD = Indexing.GetLocalisation(session);
        var L = Indexing.GetListOfScenes(session);

        // Tabulate the scenes
        foreach (var ssc in L) ssc.IndexedAlready = false;
        foreach (var ssc in L)
            if (FauxScenes.StartsAtStartOfPlay(ssc) || FauxScenes.IsEntireGame(ssc))
                IndexFromScene(OUT, ssc, 0, StartOfPlayEnd, null, session);
        foreach (var ssc in L)
            if (FauxScenes.StartsOnCondition(ssc) && FauxScenes.IsEntireGame(ssc) == false)
                IndexFromScene(OUT, ssc, 0, StartOfPlayEnd, null, session);
        foreach (var ssc in L)
            if (ssc.IndexedAlready == false)
                IndexFromScene(OUT, ssc, 0, NeverHappensEnd, null, session);

        // Show the legend for the scene table icons
        html.Open(OUT, "p");
        loc.Italic(OUT, LD, Str.Literal("Index.Elements.Pl.LegendHeading"));
        f.WriteTo(OUT, ": ");
        SceneIconLegend(OUT, "WPB", LD, "Index.Elements.Pl.WPBLegend", session);
        f.WriteTo(OUT, "; ");
        SceneIconLegend(OUT, "WhenC", LD, "Index.Elements.Pl.WhenCLegend", session);
        f.WriteTo(OUT, "; ");
        SceneIconLegend(OUT, "Segue", LD, "Index.Elements.Pl.SegueLegend", session);
        f.WriteTo(OUT, "; ");
        SceneIconLegend(OUT, "Simul", LD, "Index.Elements.Pl.SimulLegend", session);
        f.WriteTo(OUT, "; ");
        SceneIconLegend(OUT, "WNever", LD, "Index.Elements.Pl.WNeverLegend", session);
        f.WriteTo(OUT, "; ");
        SceneIconLegend(OUT, "ENever", LD, "Index.Elements.Pl.ENeverLegend", session);
        f.WriteTo(OUT, "; ");
        SceneIconLegend(OUT, "Recurring", LD, "Index.Elements.Pl.RecurringLegend", session);
        f.WriteTo(OUT, ". ");
        loc.Italic(OUT, LD, Str.Literal("Index.Elements.Pl.LegendNote"));
        html.Close(OUT, "p");

        // Give details of each scene in turn
        IndexUtilities.Anchor(OUT, Str.Literal("SDETAILS"), session);
        foreach (var ssc in L)
        {
            html.Tag(OUT, "hr");
            GiveDetailsOfScene(OUT, ssc, inv, I, LD, session);
        }
    }

    private static void GiveDetailsOfScene(TextStream? OUT, SimplifiedScene ssc, Quiddity.Pipeline.TreeInventory inv,
        InterTree I, LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;

        // Index the name and recurrence status of the scene
        html.OpenIndentedP(OUT, 1, "hanging");
        IndexUtilities.AnchorNumbered(OUT, ssc.AllocationId, session);
        loc.BoldT(OUT, LD, Str.Literal("Index.Elements.Pl.SceneName"),
            Metadata.RequiredTextual(ssc.Pack, Str.Literal("^name")));
        IndexUtilities.LinkPackage(OUT, ssc.Pack, session);
        if (FauxScenes.Recurs(ssc))
        {
            f.WriteTo(OUT, "&nbsp;&nbsp;");
            loc.Italic(OUT, LD, Str.Literal("Index.Elements.Pl.Recurring"));
        }
        html.Close(OUT, "p");

        if (FauxScenes.IsEntireGame(ssc))
        {
            // Explain the Entire Game scene
            html.OpenIndentedP(OUT, 1, "tight");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.Pl.EntireGame"));
            html.Close(OUT, "p");
        }

        for (var end = 0; end < FauxScenes.NoEnds(ssc); end++)
        {
            if (end == 1 && FauxScenes.NoEnds(ssc) > 2 &&
                FauxScenes.HasAnchorCondition(ssc.Ends[1]!) == false &&
                ssc.Ends[1]!.AnchorConnectors is null)
                continue;
            IndexConditionsForEnd(OUT, ssc, end, LD, session);

            // Index the rules which apply when this scene end occurs
            var rb = FauxScenes.EndRulebook(ssc.Ends[end]!);
            var rbPack = InterPackage.Container(rb!.DefinitionNode);
            if (IndexRules.IsEmpty(I, rbPack) == false)
            {
                html.OpenIndentedP(OUT, 1, "hanging");
                loc.Italic(OUT, LD, Str.Literal("Index.Elements.Pl.WhatHappens"));
                f.WriteTo(OUT, ":"); html.Close(OUT, "p");
                IndexRules.RulebookList(OUT, I, rbPack, Str.Literal(""), IndexRules.NoRuleContext(), session);
            }

            if (end == 0)
            {
                // Index the rules which apply during this scene
                var rbc = 0;
                foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.RulebookNodes))
                    if (IndexRules.IsContextuallyEmpty(I, pack, IndexRules.SceneContext(ssc)) == false)
                    {
                        if (rbc++ == 0)
                        {
                            html.OpenIndentedP(OUT, 1, "hanging");
                            loc.Italic(OUT, LD, Str.Literal("Index.Elements.Pl.During"));
                            html.Close(OUT, "p");
                        }
                        html.OpenIndentedP(OUT, 2, "hanging");
                        f.WriteTo(OUT, "<i>%S</i>", Metadata.RequiredTextual(pack, Str.Literal("^printed_name")));
                        html.Close(OUT, "p");
                        IndexRules.RulebookList(OUT, I, pack, Str.Literal(""), IndexRules.SceneContext(ssc), session);
                    }
            }
        }
    }

    private static void IndexConditionsForEnd(TextStream? OUT, SimplifiedScene ssc, int end,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        html.OpenIndentedP(OUT, 1, "hanging");
        if (end == 0) loc.Italic(OUT, LD, Str.Literal("Index.Elements.Pl.BeginsWhen"));
        if (end == 1) loc.Italic(OUT, LD, Str.Literal("Index.Elements.Pl.EndsWhen"));
        if (end >= 2) loc.ItalicT(OUT, LD, Str.Literal("Index.Elements.Pl.EndsUnusuallyWhen"),
            FauxScenes.EndName(ssc.Ends[end]!));
        f.WriteTo(OUT, " ");
        var count = 0;

        // Index the play-begins condition
        if (end == 0 && FauxScenes.StartsAtStartOfPlay(ssc))
        {
            if (count > 0) OrWhen(OUT, LD, session);
            f.WriteTo(OUT, "<b>play begins</b>");
            count++;
        }

        // Index the I7 condition for a scene to end
        if (FauxScenes.HasAnchorCondition(ssc.Ends[end]!))
        {
            if (count > 0) OrWhen(OUT, LD, session);
            f.WriteTo(OUT, "%S", FauxScenes.AnchorCondition(ssc.Ends[end]!));
            var at = FauxScenes.AnchorConditionSetAt(ssc.Ends[end]!);
            if (at > 0) IndexUtilities.Link(OUT, at, session);
            count++;
        }

        // Index connections to other scene ends
        for (var scon = ssc.Ends[end]!.AnchorConnectors; scon is not null; scon = scon.Next)
        {
            if (count > 0) OrWhen(OUT, LD, session);
            var toSsc = FauxScenes.ConnectsTo(scon, session);
            var NW = FauxScenes.SceneName(toSsc);
            f.WriteTo(OUT, "<b>%S</b> <i>%s</i>", NW, FauxScenes.SconEnd(scon) == 0 ? "begins" : "ends");
            if (FauxScenes.SconEnd(scon) >= 2)
                f.WriteTo(OUT, " %S", FauxScenes.EndName(toSsc.Ends[FauxScenes.SconEnd(scon)]!));
            IndexUtilities.Link(OUT, FauxScenes.SconAt(scon), session);
            count++;
        }
        if (count == 0) loc.Bold(OUT, LD, Str.Literal("Index.Elements.Pl.Never"));
        html.Close(OUT, "p");
    }

    private static void OrWhen(TextStream? OUT, LocalisationDictionary LD, IndexSession session)
    {
        session.Html.Tag(OUT, "br");
        session.HtmlModule.Localisation.Italic(OUT, LD, Str.Literal("Index.Elements.Pl.OrWhen"));
        session.F.WriteTo(OUT, " ");
    }

    // ------------------------------------------------------------------------
    // Table of Scenes

    /// <summary>
    /// A scene entry in the table, reached through one of the ends of
    /// <paramref name="scFrom"/> (<paramref name="end"/> 0 for begins, 1 for ends, and
    /// so on), or at the top level through being active at the start of play, or
    /// through never happening.
    /// </summary>
    public static void IndexFromScene(TextStream? OUT, SimplifiedScene ssc, int depth, int end,
        SimplifiedScene? scFrom, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var L = Indexing.GetListOfScenes(session);
        html.OpenIndentedP(OUT, depth + 1, "tight");

        // Indicate the route by which this scene was reached
        switch (end)
        {
            case 0: SceneIcon(OUT, "Simul", session); break;
            case 1: SceneIcon(OUT, "Segue", session); break;
            case StartOfPlayEnd: break;
            case NeverHappensEnd: SceneIcon(OUT, "WNever", session); break;
            default:
                SceneIcon(OUT, "Segue", session);
                f.WriteTo(OUT, "[ends %S]&nbsp;", FauxScenes.EndName(scFrom!.Ends[end]!)); break;
        }
        if (ssc.IndexedAlready == false || depth == 0)
        {
            if (FauxScenes.IsEntireGame(ssc)) SceneIcon(OUT, "WPB", session);
            else if (FauxScenes.StartsOnCondition(ssc)) SceneIcon(OUT, "WhenC", session);
            if (FauxScenes.StartsAtStartOfPlay(ssc)) SceneIcon(OUT, "WPB", session);
        }

        // Name the scene in the table, italicised if we've seen it already
        if (ssc.IndexedAlready) f.WriteTo(OUT, "<i>");
        f.WriteTo(OUT, "%S", Metadata.RequiredTextual(ssc.Pack, Str.Literal("^name")));
        if (ssc.IndexedAlready) f.WriteTo(OUT, "</i>");
        else IndexUtilities.BelowLinkNumbered(OUT, ssc.AllocationId, session);

        if (ssc.IndexedAlready == false)
        {
            if (FauxScenes.NeverEnds(ssc)) SceneIconAppend(OUT, "ENever", session);
            if (FauxScenes.Recurs(ssc)) SceneIconAppend(OUT, "Recurring", session);
        }
        html.Close(OUT, "p");
        if (ssc.IndexedAlready) return;
        ssc.IndexedAlready = true;

        // Indent to tabulate other scenes connected to the ends of this one
        foreach (var ssc2 in L)
            for (var scon = ssc2.Ends[0]!.AnchorConnectors; scon is not null; scon = scon.Next)
                if (FauxScenes.ConnectsTo(scon, session) == ssc && FauxScenes.SconEnd(scon) >= 1)
                    IndexFromScene(OUT, ssc2, depth + 1, FauxScenes.SconEnd(scon), ssc, session);
        foreach (var ssc2 in L)
            for (var scon = ssc2.Ends[0]!.AnchorConnectors; scon is not null; scon = scon.Next)
                if (FauxScenes.ConnectsTo(scon, session) == ssc && FauxScenes.SconEnd(scon) == 0)
                    IndexFromScene(OUT, ssc2, depth, FauxScenes.SconEnd(scon), ssc, session);
    }

    public static void SceneIcon(TextStream? OUT, string si, IndexSession session)
    {
        SceneIconUnspaced(OUT, si, session); session.F.WriteTo(OUT, "&nbsp;&nbsp;");
    }

    public static void SceneIconAppend(TextStream? OUT, string si, IndexSession session)
    {
        session.F.WriteTo(OUT, "&nbsp;&nbsp;"); SceneIconUnspaced(OUT, si, session);
    }

    public static void SceneIconLegend(TextStream? OUT, string si, LocalisationDictionary LD, string gloss,
        IndexSession session)
    {
        SceneIconUnspaced(OUT, si, session);
        session.F.WriteTo(OUT, "&nbsp;");
        session.HtmlModule.Localisation.Italic(OUT, LD, Str.Literal(gloss));
    }

    public static void SceneIconUnspaced(TextStream? OUT, string si, IndexSession session) =>
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/scene_icons/%s.png", si);
}
