// Ported from Inform 7, inter/index-module: Chapter 3/Alphabetic Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>The Alphabetic actions element (A2) of the index (upstream's <c>AlphabeticElement::</c>).</summary>
public static class AlphabeticElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var LD = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.ActionNodes, AlphabeticalOrder);

        html.BeginHtmlTable(OUT, null, false, 0, 0, 0, 0, 0);
        html.FirstHtmlColumn(OUT, 0);
        Column(OUT, "ActionColumn", LD, session);
        html.NextHtmlColumn(OUT, 0);
        Column(OUT, "NounColumn", LD, session);
        html.NextHtmlColumn(OUT, 0);
        Column(OUT, "SecondColumn", LD, session);
        html.EndHtmlRow(OUT);
        foreach (var (anPack, _) in IndexUtilities.InventoryPackages(inv.ActionNodes))
        {
            var assim = Metadata.ReadOptionalNumeric(anPack, Str.Literal("^action_assimilated"));
            if (assim != 0) continue;
            var id = Metadata.ReadNumeric(anPack, Str.Literal("action_id"));
            var oow = Metadata.ReadNumeric(anPack, Str.Literal("^out_of_world"));
            var requiresLight = Metadata.ReadNumeric(anPack, Str.Literal("^requires_light"));
            var canHaveNoun = Metadata.ReadNumeric(anPack, Str.Literal("^can_have_noun"));
            var canHaveSecond = Metadata.ReadNumeric(anPack, Str.Literal("^can_have_second"));
            var nounAccess = Metadata.ReadNumeric(anPack, Str.Literal("^noun_access"));
            var secondAccess = Metadata.ReadNumeric(anPack, Str.Literal("^second_access"));
            var nounKind = Metadata.RequiredSymbol(anPack, Str.Literal("^noun_kind"));
            var secondKind = Metadata.RequiredSymbol(anPack, Str.Literal("^second_kind"));

            html.FirstHtmlColumn(OUT, 0);
            // Action column
            if (oow != 0) html.BeginSpan(OUT, Str.Literal("indexdullred"));
            f.WriteTo(OUT, "%S", Metadata.OptionalTextual(anPack, Str.Literal("^name")));
            if (oow != 0) html.EndSpan(OUT);
            IndexUtilities.DetailLink(OUT, "A", unchecked((int)id), true, session);
            if (requiresLight != 0) { f.WriteTo(OUT, " "); Note(OUT, "Light", LD, session); }
            html.NextHtmlColumn(OUT, 0);
            NounColumn(OUT, canHaveNoun, nounAccess, nounKind, LD, session);
            html.NextHtmlColumn(OUT, 0);
            NounColumn(OUT, canHaveSecond, secondAccess, secondKind, LD, session);
            html.EndHtmlRow(OUT);
        }
        html.EndHtmlTable(OUT);
    }

    private static void NounColumn(TextStream? OUT, uint canHave, uint access, InterSymbol? kind,
        LocalisationDictionary LD, IndexSession session)
    {
        if (canHave == 0)
        {
            session.F.WriteTo(OUT, "&mdash;");
        }
        else
        {
            if (access == SynopticActions.RequiresAccess) Note(OUT, "Touchable", LD, session);
            if (access == SynopticActions.RequiresPossession) Note(OUT, "Carried", LD, session);
            session.F.WriteTo(OUT, "<b>");
            IndexUtilities.KindName(OUT, InterPackage.Container(kind!.DefinitionNode), false, false, session);
            session.F.WriteTo(OUT, "</b>");
        }
    }

    public static void Column(TextStream? OUT, string key, LocalisationDictionary LD, IndexSession session)
    {
        var full = Str.New();
        session.F.WriteTo(full, "Index.Elements.A2.%s", key);
        session.HtmlModule.Localisation.Bold(OUT, LD, full);
    }

    public static void Note(TextStream? OUT, string key, LocalisationDictionary LD, IndexSession session)
    {
        var full = Str.New();
        session.F.WriteTo(full, "Index.Elements.A2.%s", key);
        session.HtmlModule.Localisation.Italic(OUT, LD, full);
        session.F.WriteTo(OUT, " ");
    }

    /// <summary>Sorts actions into alphabetical order of name.</summary>
    public static int AlphabeticalOrder(InaEntry E1, InaEntry E2)
    {
        var an1Pack = PackageInstruction.AtThisHead(E1.Node);
        var an2Pack = PackageInstruction.AtThisHead(E2.Node);
        var an1Name = Metadata.OptionalTextual(an1Pack, Str.Literal("^name"));
        var an2Name = Metadata.OptionalTextual(an2Pack, Str.Literal("^name"));
        return Str.Cmp(an1Name, an2Name);
    }
}
