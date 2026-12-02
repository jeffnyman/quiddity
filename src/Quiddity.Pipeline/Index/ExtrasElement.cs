// Ported from Inform 7, inter/index-module: Chapter 3/Extras Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The Extras element (Xt) of the index, sweeping up rulebooks and activities not
/// covered by other elements (upstream's <c>ExtrasElement::</c>).
/// </summary>
public static class ExtrasElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        var I = Indexing.GetTree(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.RulebookNodes, MakeSynopticModuleStage.ModuleOrder);
        InterNodeList.ArraySort(inv.ActivityNodes, MakeSynopticModuleStage.ModuleOrder);

        foreach (var (E, _) in IndexUtilities.InventoryPackages(inv.ModuleNodes))
            if (Metadata.ReadOptionalNumeric(E, Str.Literal("^category")) == 1)
                IndexRulebooksOccurringIn(OUT, E, inv, I, LD, session);
        foreach (var (E, _) in IndexUtilities.InventoryPackages(inv.ModuleNodes))
            if (Metadata.ReadOptionalNumeric(E, Str.Literal("^category")) == 2)
                IndexRulebooksOccurringIn(OUT, E, inv, I, LD, session);
    }

    private static void IndexRulebooksOccurringIn(TextStream? OUT, InterPackage E, TreeInventory inv,
        InterTree I, LocalisationDictionary LD, IndexSession session)
    {
        var c = 0;
        foreach (var (rbPack, _) in IndexUtilities.InventoryPackages(inv.RulebookNodes))
            if (MakeSynopticModuleStage.ModuleContaining(rbPack.PackageHead) == E)
            {
                if (Metadata.ReadOptionalNumeric(rbPack, Str.Literal("^automatically_generated")) != 0)
                    continue;
                if (c++ == 0) HeadingForThese(OUT, E, LD, session);
                IndexRules.RulebookBox(OUT, inv,
                    Metadata.OptionalTextual(rbPack, Str.Literal("^printed_name")),
                    null, rbPack, null, 1, true, session);
            }
        foreach (var (avPack, _) in IndexUtilities.InventoryPackages(inv.ActivityNodes))
            if (MakeSynopticModuleStage.ModuleContaining(avPack.PackageHead) == E)
            {
                if (c++ == 0) HeadingForThese(OUT, E, LD, session);
                IndexRules.ActivityBox(OUT, I, avPack, 1, session);
            }
    }

    private static void HeadingForThese(TextStream? OUT, InterPackage E, LocalisationDictionary LD,
        IndexSession session)
    {
        var loc = session.HtmlModule.Localisation;
        session.Html.Open(OUT, "p");
        session.F.WriteTo(OUT, "<b>");
        if (Metadata.ReadOptionalNumeric(E, Str.Literal("^category")) == 1)
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.Xt.FromSourceText"));
        else
            loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Xt.FromExtension"),
                Metadata.OptionalTextual(E, Str.Literal("^credit")));
        session.F.WriteTo(OUT, "</b>");
        session.Html.Close(OUT, "p");
    }
}
