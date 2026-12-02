// Ported from Inform 7, inter/index-module: Chapter 3/Events Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>The Events element (Ev) of the index (upstream's <c>EventsElement::</c>).</summary>
public static class EventsElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.RuleNodes, MakeSynopticModuleStage.ModuleOrder);

        int whenCount = 0, ttCount = 0;

        // Index events with no specific time
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.RuleNodes))
            if (Metadata.Exists(pack, Str.Literal("^timed")) &&
                Metadata.Exists(pack, Str.Literal("^timed_for")) == false)
            {
                if (whenCount == 0)
                {
                    html.Open(OUT, "p");
                    loc.Italic(OUT, LD, Str.Literal("Index.Elements.Ev.Timeless"));
                    html.Close(OUT, "p");
                }
                whenCount++;
                html.OpenWith(OUT, "p", "class=\"tightin2\"");
                f.WriteTo(OUT, "%S", Metadata.RequiredTextual(pack, Str.Literal("^preamble")));
                IndexUtilities.LinkPackage(OUT, pack, session);
                f.WriteTo(OUT, " (");
                loc.Roman(OUT, LD, Str.Literal("Index.Elements.Ev.WhereTriggered"));
                f.WriteTo(OUT, ": ");
                foreach (var entry in InterTree.Subpackages(pack, Str.Literal("_timed_rule_trigger")))
                {
                    var at = unchecked((int)Metadata.ReadOptionalNumeric(entry, Str.Literal("^used_at")));
                    if (at > 0) IndexUtilities.Link(OUT, at, session);
                }
                f.WriteTo(OUT, ")");
                html.Close(OUT, "p");
            }

        // Index timetabled events
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.RuleNodes))
            if (Metadata.Exists(pack, Str.Literal("^timed")) &&
                Metadata.Exists(pack, Str.Literal("^timed_for")))
            {
                if (ttCount == 0)
                {
                    html.Open(OUT, "p");
                    loc.Italic(OUT, LD, Str.Literal("Index.Elements.Ev.Timetable"));
                    html.Close(OUT, "p");
                }
                ttCount++;
                html.OpenWith(OUT, "p", "class=\"in2\"");
                f.WriteTo(OUT, "%S", Metadata.RequiredTextual(pack, Str.Literal("^preamble")));
                IndexUtilities.LinkPackage(OUT, pack, session);
                html.Close(OUT, "p");
            }

        if (whenCount == 0 && ttCount == 0)
        {
            html.Open(OUT, "p");
            loc.Italic(OUT, LD, Str.Literal("Index.Elements.Ev.None"));
            html.Close(OUT, "p");
        }
    }
}
