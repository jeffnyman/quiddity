// Ported from Inform 7, inter/index-module: Chapter 3/Gazetteer Element.w,
// Lexicon Element.w, Phrasebook Element.w, Relations Element.w and
// Rules for Scenes Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>The Gazetteer element (Gz) of the index (upstream's <c>GazetteerElement::</c>).</summary>
public static class GazetteerElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        IndexLexicon.Listing(OUT, Indexing.GetLexicon(session), true, LD, session);
    }
}

/// <summary>The Lexicon element (Lx) of the index (upstream's <c>LexiconElement::</c>).</summary>
public static class LexiconElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        IndexUtilities.Anchor(OUT, Str.Literal("LEXICON"), session);
        session.Html.Open(OUT, "p");
        session.Html.BeginSpan(OUT, Str.Literal("smaller"));
        session.HtmlModule.Localisation.Roman(OUT, LD, Str.Literal("Index.Elements.Lx.Explanation"));
        session.Html.EndSpan(OUT);
        session.Html.Close(OUT, "p");
        IndexLexicon.Listing(OUT, Indexing.GetLexicon(session), false, LD, session);
    }
}

/// <summary>The Phrasebook element (Ph) of the index (upstream's <c>PhrasebookElement::</c>).</summary>
public static class PhrasebookElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var I = Indexing.GetTree(session);
        var pack = InterPackage.FromUrl(I, Str.Literal("/main/completion/phrases"));
        for (var pass = 1; pass <= 2; pass++)
        {
            var grandC = 0;
            foreach (var shPack in InterTree.Subpackages(pack, Str.Literal("_phrasebook_super_heading")))
            {
                if (pass == 2) html.Tag(OUT, "hr");
                html.OpenWith(OUT, "p", "class=\"in1\"");
                f.WriteTo(OUT, "<b>%S</b>", Metadata.RequiredTextual(shPack, Str.Literal("^text")));
                html.Close(OUT, "p");
                var c = 0;
                foreach (var hPack in InterTree.Subpackages(shPack, Str.Literal("_phrasebook_heading")))
                {
                    c++; grandC++;
                    if (pass == 1 && c > 1) f.WriteTo(OUT, ", ");
                    if (pass == 2)
                    {
                        IndexUtilities.AnchorNumbered(OUT, grandC, session);
                        html.OpenWith(OUT, "p", "class=\"in2\"");
                        f.WriteTo(OUT, "<b>");
                    }
                    f.WriteTo(OUT, "%S", Metadata.RequiredTextual(hPack, Str.Literal("^text")));
                    if (pass == 1) IndexUtilities.BelowLinkNumbered(OUT, grandC, session);
                    if (pass == 2)
                    {
                        f.WriteTo(OUT, "</b>");
                        html.Close(OUT, "p");
                    }
                    if (pass == 2)
                    {
                        foreach (var entryPack in InterTree.Subpackages(hPack, Str.Literal("_phrasebook_entry")))
                            f.WriteTo(OUT, "%S", Metadata.RequiredTextual(entryPack, Str.Literal("^text")));
                    }
                }
            }
        }
    }
}

/// <summary>The Relations element (Rl) of the index (upstream's <c>RelationsElement::</c>).</summary>
public static class RelationsElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.RelationNodes, MakeSynopticModuleStage.ModuleOrder);

        html.Open(OUT, "p");
        html.BeginPlainHtmlTable(OUT);
        html.FirstHtmlColumn(OUT, 0);
        loc.Italic(OUT, LD, Str.Literal("Index.Elements.Rl.NameColumn"));
        html.NextHtmlColumn(OUT, 0);
        loc.Italic(OUT, LD, Str.Literal("Index.Elements.Rl.CategoryColumn"));
        html.NextHtmlColumn(OUT, 0);
        loc.Italic(OUT, LD, Str.Literal("Index.Elements.Rl.FromColumn"));
        html.NextHtmlColumn(OUT, 0);
        loc.Italic(OUT, LD, Str.Literal("Index.Elements.Rl.ToColumn"));
        html.EndHtmlRow(OUT);
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.RelationNodes))
        {
            var name = Metadata.OptionalTextual(pack, Str.Literal("^name"));
            var type = Metadata.OptionalTextual(pack, Str.Literal("^description"));
            if (Str.Len(type) == 0 || Str.Len(name) == 0) continue;
            html.FirstHtmlColumn(OUT, 0);
            f.WriteTo(OUT, "%S", name);
            IndexUtilities.LinkPackage(OUT, pack, session);
            html.NextHtmlColumn(OUT, 0);
            if (Str.Len(type) > 0) f.WriteTo(OUT, "%S", type); else f.WriteTo(OUT, "--");
            html.NextHtmlColumn(OUT, 0);
            var term0 = Metadata.OptionalTextual(pack, Str.Literal("^term0"));
            if (Str.Len(term0) > 0) f.WriteTo(OUT, "%S", term0); else f.WriteTo(OUT, "--");
            html.NextHtmlColumn(OUT, 0);
            var term1 = Metadata.OptionalTextual(pack, Str.Literal("^term1"));
            if (Str.Len(term1) > 0) f.WriteTo(OUT, "%S", term1); else f.WriteTo(OUT, "--");
            html.EndHtmlRow(OUT);
        }
        html.EndHtmlTable(OUT);
        html.Close(OUT, "p");
    }
}

/// <summary>The Rules for Scenes element (RS) of the index (upstream's <c>RulesForScenesElement::</c>).</summary>
public static class RulesForScenesElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.RulebookNodes, MakeSynopticModuleStage.ModuleOrder);

        html.Open(OUT, "p");
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.RS.Machinery"));
        html.Close(OUT, "p");

        IndexRules.RulebookBox(OUT, inv, Str.Literal("Index.Elements.RS.SceneChanging"), null,
            IndexRules.FindRulebook(inv, Str.Literal("SCENE_CHANGING_RB")), null, 1, false, session);

        html.Open(OUT, "p");
        IndexUtilities.Anchor(OUT, Str.Literal("SRULES"), session);
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.RS.General"));
        html.Close(OUT, "p");

        IndexRules.RulebookBox(OUT, inv, Str.Literal("Index.Elements.RS.SceneBegins"), null,
            IndexRules.FindRulebook(inv, Str.Literal("WHEN_SCENE_BEGINS_RB")), null, 1, false, session);
        IndexRules.RulebookBox(OUT, inv, Str.Literal("Index.Elements.RS.SceneEnds"), null,
            IndexRules.FindRulebook(inv, Str.Literal("WHEN_SCENE_ENDS_RB")), null, 1, false, session);
    }
}
