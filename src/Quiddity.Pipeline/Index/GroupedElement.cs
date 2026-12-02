// Ported from Inform 7, inter/index-module: Chapter 3/Grouped Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The Grouped actions element (A1) of the index, and the detail pages for each
/// action linked from it (upstream's <c>GroupedElement::</c>).
/// </summary>
public static class GroupedElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.ActionNodes, MakeSynopticModuleStage.ModuleOrder);

        var fl = false;
        var currentArea = Str.Literal("___no_area___");
        var currentSubarea = Str.Literal("___no_sub_area___");
        foreach (var (anPack, _) in IndexUtilities.InventoryPackages(inv.ActionNodes))
        {
            var assim = Metadata.ReadOptionalNumeric(anPack, Str.Literal("^action_assimilated"));
            if (assim != 0) continue;
            var id = Metadata.ReadNumeric(anPack, Str.Literal("action_id"));
            var thisArea = Metadata.OptionalTextual(anPack, Str.Literal("^index_heading"));
            var suppressComma = false;
            if (Str.Eq(thisArea, currentArea) == false)
            {
                if (fl) html.Close(OUT, "p");
                html.Open(OUT, "p");
                f.WriteTo(OUT, "<b>%S</b>", thisArea);
                html.Close(OUT, "p");
                currentArea = thisArea;
                currentSubarea = Str.Literal("___no_sub_area___");
                fl = false;
                suppressComma = true;
            }
            var thisSubarea = Metadata.OptionalTextual(anPack, Str.Literal("^index_subheading"));
            if (Str.Eq(thisSubarea, currentSubarea) == false)
            {
                if (fl) html.Close(OUT, "p");
                html.Open(OUT, "p");
                f.WriteTo(OUT, "<b>%S</b><br>", thisSubarea);
                currentSubarea = thisSubarea;
                fl = true;
                suppressComma = true;
            }
            if (fl == false) html.Open(OUT, "p");
            if (fl && suppressComma == false) f.WriteTo(OUT, ", ");
            var oow = Metadata.ReadOptionalNumeric(anPack, Str.Literal("^out_of_world")) != 0;
            if (oow) html.BeginSpan(OUT, Str.Literal("indexdullred"));
            f.WriteTo(OUT, "%S", Metadata.OptionalTextual(anPack, Str.Literal("^name")));
            if (oow) html.EndSpan(OUT);
            IndexUtilities.LinkPackage(OUT, anPack, session);
            IndexUtilities.DetailLink(OUT, "A", unchecked((int)id), true, session);
            fl = true;
        }
        if (fl) html.Close(OUT, "p");
    }

    /// <summary>The detail pages, one for each action.</summary>
    public static void DetailPages(IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        var I = Indexing.GetTree(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.ActionNodes, MakeSynopticModuleStage.ModuleOrder);

        foreach (var (anPack, i) in IndexUtilities.InventoryPackages(inv.ActionNodes))
        {
            var assim = Metadata.ReadOptionalNumeric(anPack, Str.Literal("^action_assimilated"));
            if (assim != 0) continue;
            var id = Metadata.ReadNumeric(anPack, Str.Literal("action_id"));
            var OUT = InterpretIndex.OpenFile(null, Str.Literal("A.html"), Str.Literal("<Actions"),
                unchecked((int)id), session);
            WriteDetailsPage(OUT, inv, I, anPack, i, LD, session);
            InterpretIndex.CloseIndexFile(OUT, session);
        }
    }

    private static void WriteDetailsPage(TextStream? OUT, TreeInventory inv, InterTree I,
        InterPackage anPack, int i, Quiddity.Html.LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        IndexUtilities.BannerLine(OUT, null, 1, Str.Literal("^"), Str.Literal("Details"),
            Str.Literal("Index.Pages.ActionDetails.Heading"), "../Actions.html", LD, session);
        html.Tag(OUT, "hr");

        // Show the fancy navigate-similar-actions menu
        var thisArea = Metadata.OptionalTextual(anPack, Str.Literal("^index_heading"));
        var thisSubarea = Metadata.OptionalTextual(anPack, Str.Literal("^index_subheading"));
        html.Open(OUT, "p");
        f.WriteTo(OUT, "<b>%S - %S</b><br>", thisArea, thisSubarea);
        var c = 0;
        foreach (var (an2Pack, j) in IndexUtilities.InventoryPackages(inv.ActionNodes))
        {
            var thisArea2 = Metadata.OptionalTextual(an2Pack, Str.Literal("^index_heading"));
            var thisSubarea2 = Metadata.OptionalTextual(an2Pack, Str.Literal("^index_subheading"));
            if (Str.Eq(thisArea, thisArea2) && Str.Eq(thisSubarea, thisSubarea2))
            {
                if (c++ > 0) f.WriteTo(OUT, ", ");
                if (j == i) f.WriteTo(OUT, "<b>");
                f.WriteTo(OUT, "%S", Metadata.OptionalTextual(an2Pack, Str.Literal("^name")));
                if (j == i) f.WriteTo(OUT, "</b>");
                if (j != i) IndexUtilities.DetailLink(OUT, "A",
                    unchecked((int)Metadata.ReadNumeric(an2Pack, Str.Literal("action_id"))), false, session);
            }
        }
        html.Close(OUT, "p");
        html.Tag(OUT, "hr");

        // Show the heading
        {
            var oow = Metadata.ReadOptionalNumeric(anPack, Str.Literal("^out_of_world")) != 0;
            var requiresLight = Metadata.ReadNumeric(anPack, Str.Literal("^requires_light")) != 0;
            html.Open(OUT, "p");
            if (oow) html.BeginSpan(OUT, Str.Literal("indexdullred"));
            f.WriteTo(OUT, "<b>");
            f.WriteTo(OUT, "%S", Metadata.OptionalTextual(anPack, Str.Literal("^display_name")));
            if (oow) html.EndSpan(OUT);
            f.WriteTo(OUT, "</b>");
            IndexUtilities.LinkPackage(OUT, anPack, session);
            if (requiresLight)
            {
                f.WriteTo(OUT, " (");
                loc.Roman(OUT, LD, Str.Literal("Index.Elements.A1.RequiresLight"));
                f.WriteTo(OUT, ")");
            }
            f.WriteTo(OUT, " (");
            loc.Italic(OUT, LD, Str.Literal("Index.Elements.A1.PastTense"));
            f.WriteTo(OUT, " %S)", Metadata.OptionalTextual(anPack, Str.Literal("^past_name")));
            var spec = Metadata.OptionalTextual(anPack, Str.Literal("^specification"));
            if (Str.Len(spec) > 0) f.WriteTo(OUT, ": %S", spec);
            html.Close(OUT, "p");
            var desc = Metadata.OptionalTextual(anPack, Str.Literal("^description"));
            if (Str.Len(desc) > 0) { html.Open(OUT, "p"); f.WriteTo(OUT, "%S", desc); html.Close(OUT, "p"); }
        }
        html.Tag(OUT, "hr");

        // Show the commands
        html.Open(OUT, "p");
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.A1.CommandsHeading"));
        html.Close(OUT, "p");
        html.Open(OUT, "p");
        var producers = 0;
        foreach (var linePack in InterTree.Subpackages(anPack, Str.Literal("_cg_line")))
        {
            var xref = Metadata.RequiredSymbol(linePack, Str.Literal("^line"));
            CommandsElement.IndexGrammarLine(OUT, InterPackage.Container(xref!.DefinitionNode)!, null, LD, session);
            producers++;
        }
        if (producers == 0) loc.Bold(OUT, LD, Str.Literal("Index.Elements.A1.NoCommands"));
        html.Close(OUT, "p");

        // Show the action variables
        if (NoVars(anPack, I) > 0)
        {
            html.Open(OUT, "p");
            loc.Bold(OUT, LD, Str.Literal("Index.Elements.A1.ValuesHeading"));
            html.Close(OUT, "p");
            IndexShvSet(OUT, I, anPack, session);
        }

        // Show the rules relevant to this action
        html.Open(OUT, "p");
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.A1.RulesHeading"));
        html.Close(OUT, "p");
        html.Open(OUT, "p");
        var respCount = 0;
        var oow2 = Metadata.ReadOptionalNumeric(anPack, Str.Literal("^out_of_world"));
        if (oow2 == 0)
        {
            respCount += IndexRules.IndexActionRules(OUT, inv, anPack, null,
                Str.Literal("PERSUADE_RB"), Str.Literal("persuasion"), session);
            respCount += IndexRules.IndexActionRules(OUT, inv, anPack, null,
                Str.Literal("UNSUCCESSFUL_ATTEMPT_RB"), Str.Literal("unsuccessful attempt"), session);
            respCount += IndexRules.IndexActionRules(OUT, inv, anPack, null,
                Str.Literal("SETTING_ACTION_VARIABLES_RB"), Str.Literal("set action variables for"), session);
            respCount += IndexRules.IndexActionRules(OUT, inv, anPack, null,
                Str.Literal("BEFORE_RB"), Str.Literal("before"), session);
            respCount += IndexRules.IndexActionRules(OUT, inv, anPack, null,
                Str.Literal("INSTEAD_RB"), Str.Literal("instead of"), session);
        }
        var checkS = Metadata.RequiredSymbol(anPack, Str.Literal("^check_rulebook"));
        var carryOutS = Metadata.RequiredSymbol(anPack, Str.Literal("^carry_out_rulebook"));
        var reportS = Metadata.RequiredSymbol(anPack, Str.Literal("^report_rulebook"));
        var checkPack = InterPackage.Container(checkS!.DefinitionNode);
        var carryOutPack = InterPackage.Container(carryOutS!.DefinitionNode);
        var reportPack = InterPackage.Container(reportS!.DefinitionNode);

        respCount += IndexRules.IndexActionRules(OUT, inv, anPack, checkPack,
            Str.Literal("CHECK_RB"), Str.Literal("check"), session);
        respCount += IndexRules.IndexActionRules(OUT, inv, anPack, carryOutPack,
            Str.Literal("CARRY_OUT_RB"), Str.Literal("carry out"), session);
        if (oow2 == 0)
            respCount += IndexRules.IndexActionRules(OUT, inv, anPack, null,
                Str.Literal("after"), Str.Literal("after"), session);
        respCount += IndexRules.IndexActionRules(OUT, inv, anPack, reportPack,
            Str.Literal("REPORT_RB"), Str.Literal("report"), session);
        if (respCount > 1)
        {
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.A1.ResponseIcons"));
            f.WriteTo(OUT, ":&nbsp;");
            IndexUtilities.ExtraAllLinkWith(OUT, InterNodeList.ArrayLen(inv.RuleNodes), "responses", session);
            f.WriteTo(OUT, "%d", respCount);
        }
        html.Close(OUT, "p");
    }

    public static int NoVars(InterPackage set, InterTree I) =>
        InterTree.NoSubpackages(set, Str.Literal("_shared_variable"));

    public static void IndexShvSet(TextStream? OUT, InterTree I, InterPackage set, IndexSession session)
    {
        foreach (var varPack in InterTree.Subpackages(set, Str.Literal("_shared_variable")))
        {
            session.Html.OpenIndentedP(OUT, 2, "tight");
            session.F.WriteTo(OUT, "%S", Metadata.OptionalTextual(varPack, Str.Literal("^name")));
            IndexUtilities.LinkPackage(OUT, varPack, session);
            IndexUtilities.LinkToDocumentation(OUT, varPack, session);
            session.F.WriteTo(OUT, " - <i>%S</i>", Metadata.OptionalTextual(varPack, Str.Literal("^kind")));
            session.Html.Close(OUT, "p");
        }
    }
}
