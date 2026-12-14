// Ported from Inform 7, inter/index-module: Chapter 2/Index Rules.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The rules of a rulebook to index: those taking effect with a given action, or
/// during a given scene, or (if neither) all of them (upstream's <c>rule_context</c>).
/// </summary>
public readonly record struct RuleContext(InterPackage? ActionContext, SimplifiedScene? SceneContext);

/// <summary>Utility functions for indexing rules, rulebooks and activities (upstream's <c>IndexRules::</c>).</summary>
public static class IndexRules
{
    // ------------------------------------------------------------------------
    // Marked rulebooks and activities

    public static InterPackage? FindRulebook(TreeInventory inv, TextStream? marker)
    {
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.RulebookNodes))
            if (Str.Eq(marker, Metadata.OptionalTextual(pack, Str.Literal("^index_id"))))
                return pack;
        return null;
    }

    public static InterPackage? FindActivity(TreeInventory inv, TextStream? marker)
    {
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.ActivityNodes))
            if (Str.Eq(marker, Metadata.OptionalTextual(pack, Str.Literal("^index_id"))))
                return pack;
        return null;
    }

    // ------------------------------------------------------------------------
    // Rule contexts

    public static RuleContext ActionContext(InterPackage? an) => new(an, null);

    public static RuleContext SceneContext(SimplifiedScene? s) => new(null, s);

    public static RuleContext NoRuleContext() => new(null, null);

    public static bool PhraseFitsRuleContext(InterTree I, InterPackage? rulePack, RuleContext rc)
    {
        if (rulePack is null) return false;
        if (rc.ActionContext is not null)
        {
            var passes = false;
            foreach (var relPack in InterTree.Subpackages(rulePack, Str.Literal("_relevant_action")))
            {
                var actDs = Metadata.RequiredSymbol(relPack, Str.Literal("^action"));
                if (InterPackage.Container(actDs!.DefinitionNode) == rc.ActionContext)
                    passes = true;
            }
            if (passes == false) return false;
        }
        if (rc.SceneContext is not null)
        {
            var sceneSymbol = Metadata.OptionalSymbol(rulePack, Str.Literal("^during"));
            if (sceneSymbol is null) return false;
            if (InterPackage.Container(sceneSymbol.DefinitionNode) != rc.SceneContext.Pack) return false;
        }
        return true;
    }

    /// <summary>True if the rulebook contains no rules which fit the context.</summary>
    public static bool IsContextuallyEmpty(InterTree I, InterPackage? rbPack, RuleContext rc)
    {
        if (rbPack is not null)
            foreach (var entry in InterTree.Subpackages(rbPack, Str.Literal("_rulebook_entry")))
                if (PhraseFitsRuleContext(I, entry, rc))
                    return false;
        return true;
    }

    public static bool IsEmpty(InterTree I, InterPackage? rbPack) =>
        !(rbPack is not null && NoRules(rbPack) > 0);

    public static int NoRules(InterPackage? rbPack) =>
        InterTree.NoSubpackages(rbPack, Str.Literal("_rulebook_entry"));

    // ------------------------------------------------------------------------
    // Rulebook boxes

    public static void RulebookBox(TextStream? OUT, TreeInventory inv, TextStream? titlingKey,
        TextStream? docLink, InterPackage? rbPack, TextStream? disclaimerInstead, int indent,
        bool placeInExpandableBox, IndexSession session)
    {
        if (rbPack is null) return;
        var f = session.F;
        var html = session.Html;
        var LD = Indexing.GetLocalisation(session);
        var loc = session.HtmlModule.Localisation;
        var textualName = Str.New();
        if (Str.Len(titlingKey) > 0) loc.Roman(textualName, LD, titlingKey);
        else loc.Roman(textualName, LD, Str.Literal("Index.Elements.RS.Nameless"));
        var start = Str.Start(textualName);
        Str.Put(start, Characters.ToLower(Str.Get(start)));

        var n = NoRules(rbPack);
        if (placeInExpandableBox)
        {
            var expandId = IndexUtilities.ExtraId(session);
            html.OpenIndentedP(OUT, indent + 1, "tight");
            IndexUtilities.ExtraLink(OUT, expandId, session);
            if (n == 0) html.BeginSpan(OUT, Str.Literal("indexgrey"));
            f.WriteTo(OUT, "%S", textualName);
            AddLinksToTitling(OUT, docLink, rbPack, session);
            f.WriteTo(OUT, " (%d rule%s)", n, n == 1 ? "" : "s");
            if (n == 0) html.EndSpan(OUT);
            html.Close(OUT, "p");
            IndexUtilities.ExtraDivOpen(OUT, expandId, indent + 1, Str.Literal("indexmorebox"), session);
            IndexContentsOfRulebookBox(OUT, inv, textualName, docLink, rbPack, disclaimerInstead, n, LD, session);
            IndexUtilities.ExtraDivClose(OUT, Str.Literal("indexmorebox"), session);
        }
        else
        {
            html.OpenIndentedP(OUT, indent, "");
            html.OpenColouredBox(OUT, Str.Literal("indexmorebox"), Quiddity.Foundation.Html.RoundBoxTop + Quiddity.Foundation.Html.RoundBoxBottom);
            IndexContentsOfRulebookBox(OUT, inv, textualName, docLink, rbPack, disclaimerInstead, n, LD, session);
            html.CloseColouredBox(OUT, Str.Literal("indexmorebox"), Quiddity.Foundation.Html.RoundBoxTop + Quiddity.Foundation.Html.RoundBoxBottom);
            html.Close(OUT, "p");
        }
    }

    private static void IndexContentsOfRulebookBox(TextStream? OUT, TreeInventory inv, TextStream textualName,
        TextStream? docLink, InterPackage rbPack, TextStream? disclaimerInstead, int n,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        html.BeginHtmlTable(OUT, null, true, 0, 4, 0, 0, 0);
        html.FirstHtmlColumn(OUT, 0);
        html.OpenIndentedP(OUT, 1, "tight");
        f.WriteTo(OUT, "<b>%S</b>", textualName);
        AddLinksToTitling(OUT, docLink, rbPack, session);
        html.Close(OUT, "p");
        html.NextHtmlColumnRightJustified(OUT, 0);
        html.OpenIndentedP(OUT, 1, "tight");
        session.HtmlModule.PasteButtons.PasteText(OUT, textualName);
        f.WriteTo(OUT, "&nbsp;<i>name</i>");
        html.Close(OUT, "p");
        html.EndHtmlRow(OUT);
        html.EndHtmlTable(OUT);

        if (n == 0)
        {
            html.OpenIndentedP(OUT, 2, "tight");
            session.HtmlModule.Localisation.Roman(OUT, LD, Str.Literal("Index.Elements.RS.Empty"));
            html.Close(OUT, "p");
        }
        else if (disclaimerInstead is not null)
        {
            html.OpenIndentedP(OUT, 2, "tight"); f.WriteTo(OUT, "%S", disclaimerInstead); html.Close(OUT, "p");
        }
        else
        {
            RulebookList(OUT, inv.OfTree, rbPack, null, NoRuleContext(), session);
        }
    }

    private static void AddLinksToTitling(TextStream? OUT, TextStream? docLink, InterPackage rbPack, IndexSession session)
    {
        if (Str.Len(docLink) > 0) session.HtmlModule.DocReferences.Link(OUT, docLink);
        session.F.WriteTo(OUT, " ... %S", Metadata.OptionalTextual(rbPack, Str.Literal("^focus")));
        IndexUtilities.LinkPackage(OUT, rbPack, session);
    }

    // ------------------------------------------------------------------------
    // Two ways to list a rulebook

    /// <summary>The whole contents of a rulebook, fitting the context.</summary>
    public static int RulebookList(TextStream? OUT, InterTree I, InterPackage? rbPack,
        TextStream? billing, RuleContext rc, IndexSession session)
    {
        var respCount = 0;
        var t = IndexRulebookInner(OUT, 0, I, rbPack, billing, rc, ref respCount, session);
        if (t > 0) session.Html.Close(OUT, "p");
        return respCount;
    }

    /// <summary>Just the contents of a rulebook relevant to a given action.</summary>
    public static int IndexActionRules(TextStream? OUT, TreeInventory inv, InterPackage? an,
        InterPackage? rb, TextStream? key, TextStream? desc, IndexSession session)
    {
        var respCount = 0;
        IndexUtilities.ListSuppressIndexedLinks(session);
        var t = IndexRulebookInner(OUT, 0, inv.OfTree, FindRulebook(inv, key), desc,
            ActionContext(an), ref respCount, session);
        if (rb is not null) t += IndexRulebookInner(OUT, t, inv.OfTree, rb, desc,
            NoRuleContext(), ref respCount, session);
        if (t > 0) session.Html.Close(OUT, "p");
        IndexUtilities.ListResumeIndexedLinks(session);
        return respCount;
    }

    public static int IndexRulebookInner(TextStream? OUT, int initialT, InterTree I,
        InterPackage? rbPack, TextStream? billing, RuleContext rc, ref int respCount, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var LD = Indexing.GetLocalisation(session);
        bool suppressOutcome = false;
        var count = initialT;
        if (rbPack is null) return 0;
        if (Str.Len(billing) > 0)
        {
            if (rc.ActionContext is not null) suppressOutcome = true;
            if (IsContextuallyEmpty(I, rbPack, rc)) suppressOutcome = true;
        }
        InterPackage? prev = null;
        foreach (var entry in InterTree.Subpackages(rbPack, Str.Literal("_rulebook_entry")))
        {
            if (PhraseFitsRuleContext(I, entry, rc))
            {
                if (count++ == 0) html.OpenIndentedP(OUT, 2, "indent");
                else f.WriteTo(OUT, "<br>");
                if (Str.Len(billing) > 0 && IndexUtilities.ShowingLinks(session))
                    ShowLinkageIcon(OUT, prev, session);
                f.WriteTo(OUT, "%S", billing);
                f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;");
                respCount += IndexRule(OUT, I, entry, rbPack, rc, session);
            }
            prev = entry;
        }
        if (suppressOutcome == false) IndexOutcomes(OUT, I, rbPack, LD, session);
        RbIndexPlacements(OUT, I, rbPack, LD, session);
        return count;
    }

    /// <summary>The notation showing the relative specificity of adjacent rules in a listing.</summary>
    private static void ShowLinkageIcon(TextStream? OUT, InterPackage? prev, IndexSession session)
    {
        TextStream? iconName = null;
        if (prev is null || Str.Len(Metadata.OptionalTextual(prev, Str.Literal("^tooltip"))) == 0)
        {
            session.Html.IconWithTooltip(OUT, Str.Literal("inform:/doc_images/rulenone.png"),
                Str.Literal("start of rulebook"), null);
        }
        else
        {
            switch (Metadata.ReadOptionalNumeric(prev, Str.Literal("^specificity")))
            {
                case 0: iconName = Str.Literal("inform:/doc_images/ruleless.png"); break;
                case 1: iconName = Str.Literal("inform:/doc_images/ruleequal.png"); break;
                case 2: iconName = Str.Literal("inform:/doc_images/rulemore.png"); break;
                default: InternalErrorException.Raise("unknown rule specificity", "inter/index-module/Chapter 2/Index Rules.w", 272); break;
            }
            session.Html.IconWithTooltip(OUT, iconName,
                Metadata.OptionalTextual(prev, Str.Literal("^tooltip")),
                Metadata.OptionalTextual(prev, Str.Literal("^law")));
        }
    }

    // ------------------------------------------------------------------------
    // Listing a single rule

    public static int IndexRule(TextStream? OUT, InterTree I, InterPackage R, InterPackage owner,
        RuleContext rc, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var noResponsesIndexed = 0;
        var responseBoxId = IndexUtilities.ExtraId(session);
        var name = Metadata.OptionalTextual(R, Str.Literal("^name"));
        var italicisedText = Metadata.OptionalTextual(R, Str.Literal("^index_name"));
        var firstLine = Metadata.OptionalTextual(R, Str.Literal("^first_line"));
        if (Str.Len(italicisedText) > 0) f.WriteTo(OUT, "<i>%S</i>&nbsp;&nbsp;", italicisedText);

        // Index the during condition
        if (rc.SceneContext is not null)
        {
            f.WriteTo(OUT, "<i>");
            loc.RomanT(OUT, LD, Str.Literal("Index.Elements.RS.During"), FauxScenes.SceneName(rc.SceneContext));
            f.WriteTo(OUT, "</i>&nbsp;&nbsp;");
        }
        else
        {
            var duringText = Metadata.OptionalTextual(R, Str.Literal("^during_text"));
            if (Str.Len(duringText) > 0)
            {
                f.WriteTo(OUT, "<i>");
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.RS.During"), duringText);
                f.WriteTo(OUT, "</i>&nbsp;&nbsp;");
            }
        }

        if (Str.Len(name) > 0)
        {
            // Index the rule name along with Javascript buttons
            html.BeginSpan(OUT, Str.Literal("indexdullred"));
            f.WriteTo(OUT, "%S", name);
            html.EndSpan(OUT);
            f.WriteTo(OUT, "&nbsp;&nbsp;");

            var S = Str.New();
            f.WriteTo(S, "%S", name);
            session.HtmlModule.PasteButtons.PasteText(OUT, S);
            f.WriteTo(OUT, "&nbsp;<i>name</i> ");

            Str.Clear(S);
            loc.RomanTT(S, LD, Str.Literal("Index.Elements.RS.Unlist"), name,
                Metadata.OptionalTextual(owner, Str.Literal("^printed_name")));
            session.HtmlModule.PasteButtons.PasteText(OUT, S);
            f.WriteTo(OUT, "&nbsp;<i>unlist</i>");

            var rSymbol = Metadata.OptionalSymbol(R, Str.Literal("^rule"));
            if (rSymbol is not null)
            {
                var c = InterTree.NoSubpackages(R, Str.Literal("_response"));
                if (c > 0)
                {
                    f.WriteTo(OUT, "&nbsp;&nbsp;");
                    IndexUtilities.ExtraLinkWith(OUT, responseBoxId, "responses", session);
                    f.WriteTo(OUT, "%d", c);
                }
            }
        }
        if (Str.Len(italicisedText) == 0 && Str.Len(name) == 0 && Str.Len(firstLine) > 0)
            f.WriteTo(OUT, "(%S)", firstLine);

        // Index a link to the first line of the rule's definition
        IndexUtilities.LinkPackage(OUT, R, session);

        // Index the small type rule numbering
        var id = Metadata.ReadOptionalNumeric(R, Str.Literal("^index_number"));
        if (id > 0)
        {
            f.WriteTo(OUT, " ");
            html.BeginSpan(OUT, Str.Literal("smaller"));
            if (id >= 2) f.WriteTo(OUT, "%d", id - 2); else f.WriteTo(OUT, "primitive");
            html.EndSpan(OUT);
        }

        // Index any applicability conditions
        if (Metadata.OptionalSymbol(R, Str.Literal("^rule")) is not null)
        {
            foreach (var acPack in InterTree.Subpackages(R, Str.Literal("_applicability_condition")))
            {
                html.Tag(OUT, "br");
                IndexUtilities.LinkPackage(OUT, acPack, session);
                f.WriteTo(OUT, "&nbsp;%S", Metadata.RequiredTextual(acPack, Str.Literal("^index_text")));
            }
        }

        // Index any response texts in the rule
        if (Metadata.OptionalSymbol(R, Str.Literal("^rule")) is not null)
        {
            var c = 0;
            foreach (var respPack in InterTree.Subpackages(R, Str.Literal("_response")))
            {
                if (c == 0) IndexUtilities.ExtraDivOpenNested(OUT, responseBoxId, 2, session);
                else html.Tag(OUT, "br");
                IndexResponse(OUT, R, respPack, LD, session);
                c++;
            }
            if (c > 0) IndexUtilities.ExtraDivCloseNested(OUT, session);
            noResponsesIndexed = c;
        }
        return noResponsesIndexed;
    }

    /// <summary>A response, with paste buttons for the source text to name or change it.</summary>
    public static void IndexResponse(TextStream? OUT, InterPackage rulePack, InterPackage respPack,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var marker = unchecked((int)Metadata.ReadNumeric(respPack, Str.Literal("^marker")));
        var text = Metadata.RequiredTextual(respPack, Str.Literal("^index_text"));
        f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;");
        html.BeginSpan(OUT, Str.Literal("indexresponseletter"));
        f.WriteTo(OUT, "&nbsp;&nbsp;%c&nbsp;&nbsp; ", 'A' + marker);
        html.EndSpan(OUT);
        html.BeginSpan(OUT, Str.Literal("indexresponsetext"));
        f.WriteTo(OUT, "%S", text);
        html.EndSpan(OUT);
        f.WriteTo(OUT, "&nbsp;&nbsp;");
        var S = Str.New();
        f.WriteTo(S, "%S response (%c)",
            Metadata.RequiredTextual(rulePack, Str.Literal("^name")), 'A' + marker);
        session.HtmlModule.PasteButtons.PasteText(OUT, S);
        f.WriteTo(OUT, "&nbsp;<i>name</i>");
        f.WriteTo(OUT, "&nbsp;");
        Str.Clear(S);
        var letter = Str.New();
        f.WriteTo(letter, "%c", 'A' + marker);
        session.HtmlModule.Localisation.RomanTT(S, LD, Str.Literal("Index.Elements.RS.Response"),
            Metadata.RequiredTextual(rulePack, Str.Literal("^name")), letter);
        session.HtmlModule.PasteButtons.PasteText(OUT, S);
        f.WriteTo(OUT, "&nbsp;<i>set</i>");
    }

    public static void IndexOutcomes(TextStream? OUT, InterTree I, InterPackage rbPack,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        foreach (var roPack in InterTree.Subpackages(rbPack, Str.Literal("_rulebook_outcome")))
        {
            html.OpenIndentedP(OUT, 2, "hanging");
            f.WriteTo(OUT, "<i>");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.RS.Outcome"));
            f.WriteTo(OUT, "</i>&nbsp;&nbsp;");
            var isDef = Metadata.ReadOptionalNumeric(roPack, Str.Literal("^is_default")) != 0;
            if (isDef) f.WriteTo(OUT, "<b>");
            f.WriteTo(OUT, "%S", Metadata.OptionalTextual(roPack, Str.Literal("^text")));
            if (isDef) f.WriteTo(OUT, "</b> (default)");
            f.WriteTo(OUT, " - <i>");
            if (Metadata.ReadOptionalNumeric(roPack, Str.Literal("^succeeds")) != 0)
                loc.Roman(OUT, LD, Str.Literal("Index.Elements.RS.Success"));
            else if (Metadata.ReadOptionalNumeric(roPack, Str.Literal("^fails")) != 0)
                loc.Roman(OUT, LD, Str.Literal("Index.Elements.RS.Failure"));
            else
                loc.Roman(OUT, LD, Str.Literal("Index.Elements.RS.NoOutcome"));
            f.WriteTo(OUT, "</i>");
            html.Close(OUT, "p");
        }

        if (Metadata.ReadOptionalNumeric(rbPack, Str.Literal("^default_succeeds")) != 0)
        {
            html.OpenIndentedP(OUT, 2, "hanging");
            f.WriteTo(OUT, "<i>");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.RS.DefaultSuccess"));
            f.WriteTo(OUT, "</i>");
            html.Close(OUT, "p");
        }
        if (Metadata.ReadOptionalNumeric(rbPack, Str.Literal("^default_fails")) != 0)
        {
            html.OpenIndentedP(OUT, 2, "hanging");
            f.WriteTo(OUT, "<i>");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.RS.DefaultFailure"));
            f.WriteTo(OUT, "</i>");
            html.Close(OUT, "p");
        }
    }

    public static void RbIndexPlacements(TextStream? OUT, InterTree I, InterPackage rbPack,
        LocalisationDictionary LD, IndexSession session)
    {
        foreach (var rpPack in InterTree.Subpackages(rbPack, Str.Literal("_rulebook_placement")))
        {
            session.F.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;");
            session.Html.BeginSpan(OUT, Str.Literal("smaller"));
            session.F.WriteTo(OUT, "<i>NB:</i> %S", Metadata.OptionalTextual(rpPack, Str.Literal("^text")));
            IndexUtilities.LinkPackage(OUT, rpPack, session);
            session.Html.EndSpan(OUT);
            session.Html.Tag(OUT, "br");
        }
    }

    // ------------------------------------------------------------------------
    // Activity boxes

    public static void ActivityBox(TextStream? OUT, InterTree I, InterPackage avPack, int indent,
        IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);

        var expandId = IndexUtilities.ExtraId(session);

        var beforeS = Metadata.RequiredSymbol(avPack, Str.Literal("^before_rulebook"));
        var forS = Metadata.RequiredSymbol(avPack, Str.Literal("^for_rulebook"));
        var afterS = Metadata.RequiredSymbol(avPack, Str.Literal("^after_rulebook"));
        var beforePack = InterPackage.Container(beforeS!.DefinitionNode);
        var forPack = InterPackage.Container(forS!.DefinitionNode);
        var afterPack = InterPackage.Container(afterS!.DefinitionNode);

        var n = NoRules(beforePack) + NoRules(forPack) + NoRules(afterPack);

        var textualName = Str.New();
        var name = Metadata.OptionalTextual(avPack, Str.Literal("^name"));
        if (Str.Len(name) > 0) f.WriteTo(textualName, "%S", name);
        else f.WriteTo(textualName, "nameless");
        var start = Str.Start(textualName);
        Str.Put(start, Characters.ToLower(Str.Get(start)));

        html.OpenIndentedP(OUT, indent + 1, "tight");
        IndexUtilities.ExtraLink(OUT, expandId, session);
        if (n == 0) html.BeginSpan(OUT, Str.Literal("indexgrey"));
        f.WriteTo(OUT, "%S", textualName);
        WriteActivityTitlingLine(OUT, avPack, LD, session);
        f.WriteTo(OUT, " (%d rule%s)", n, n == 1 ? "" : "s");
        if (n == 0) html.EndSpan(OUT);
        html.Close(OUT, "p");

        IndexUtilities.ExtraDivOpen(OUT, expandId, indent + 1, Str.Literal("indexactivitycontents"), session);

        html.BeginHtmlTable(OUT, null, true, 0, 4, 0, 0, 0);
        html.FirstHtmlColumn(OUT, 0);

        html.OpenIndentedP(OUT, 1, "tight");
        f.WriteTo(OUT, "<b>%S</b>", textualName);
        WriteActivityTitlingLine(OUT, avPack, LD, session);
        html.Close(OUT, "p");

        html.NextHtmlColumnRightJustified(OUT, 0);

        html.OpenIndentedP(OUT, 1, "tight");

        var skeleton = Str.New();
        loc.RomanT(skeleton, LD, Str.Literal("Index.Elements.RS.BeforeActivity"), textualName);
        session.HtmlModule.PasteButtons.PasteText(OUT, skeleton);
        f.WriteTo(OUT, ":&nbsp;<i>b</i> ");
        Str.Clear(skeleton);
        loc.RomanT(skeleton, LD, Str.Literal("Index.Elements.RS.ForActivity"), textualName);
        session.HtmlModule.PasteButtons.PasteText(OUT, skeleton);
        f.WriteTo(OUT, ":&nbsp;<i>f</i> ");
        Str.Clear(skeleton);
        loc.RomanT(skeleton, LD, Str.Literal("Index.Elements.RS.AfterActivity"), textualName);
        session.HtmlModule.PasteButtons.PasteText(OUT, skeleton);
        f.WriteTo(OUT, ":&nbsp;<i>a</i>");

        html.Close(OUT, "p");

        html.EndHtmlRow(OUT);
        html.EndHtmlTable(OUT);

        RulebookList(OUT, I, beforePack, Str.Literal("before"), NoRuleContext(), session);
        RulebookList(OUT, I, forPack, Str.Literal("for"), NoRuleContext(), session);
        RulebookList(OUT, I, afterPack, Str.Literal("after"), NoRuleContext(), session);

        foreach (var xrefPack in InterTree.Subpackages(avPack, Str.Literal("_activity_xref")))
        {
            html.OpenIndentedP(OUT, 2, "tight");
            f.WriteTo(OUT, "NB: %S", Metadata.OptionalTextual(xrefPack, Str.Literal("^text")));
            IndexUtilities.LinkPackage(OUT, xrefPack, session);
            html.Close(OUT, "p");
        }

        IndexUtilities.ExtraDivClose(OUT, Str.Literal("indexactivitycontents"), session);
    }

    private static void WriteActivityTitlingLine(TextStream? OUT, InterPackage avPack,
        LocalisationDictionary LD, IndexSession session)
    {
        IndexUtilities.LinkToDocumentation(OUT, avPack, session);
        session.F.WriteTo(OUT, " ... ");
        session.HtmlModule.Localisation.Roman(OUT, LD, Str.Literal("Index.Elements.RS.Activity"));
        IndexUtilities.LinkPackage(OUT, avPack, session);
    }
}
