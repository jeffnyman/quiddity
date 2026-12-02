// Ported from Inform 7, inter/index-module: Chapter 3/Behaviour Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>The Behaviour element (Bh) of the index, itemising kinds of action (upstream's <c>BehaviourElement::</c>).</summary>
public static class BehaviourElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var I = Indexing.GetTree(session);
        var inv = Indexing.GetInventory(session);

        var numNaps = InterNodeList.ArrayLen(inv.NamedActionPatternNodes);

        if (numNaps == 0)
        {
            html.Open(OUT, "p");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.Bh.None"));
            html.Close(OUT, "p");
        }
        else
        {
            InterNodeList.ArraySort(inv.NamedActionPatternNodes, MakeSynopticModuleStage.ModuleOrder);
            foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.NamedActionPatternNodes))
            {
                var name = Metadata.OptionalTextual(pack, Str.Literal("^name"));
                html.Open(OUT, "p"); f.WriteTo(OUT, "<b>%S</b>", name);
                IndexUtilities.LinkPackage(OUT, pack, session);
                html.Tag(OUT, "br");
                f.WriteTo(OUT, "&nbsp;&nbsp;");
                loc.Italic(OUT, LD, Str.Literal("Index.Elements.Bh.Defined"));
                var D = InterPackage.Head(pack);
                foreach (var C in InterTree.Children(D))
                {
                    if (Inode.Is(C, InterInstruction.PackageIst))
                    {
                        var entry = PackageInstruction.AtThisHead(C);
                        if (InterPackage.Type(entry) ==
                            LargeScale.PackageType(I, Str.Literal("_named_action_pattern_entry")))
                        {
                            var text = Metadata.OptionalTextual(entry, Str.Literal("^text"));
                            html.Tag(OUT, "br");
                            f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;%S", text);
                            IndexUtilities.LinkPackage(OUT, entry, session);
                        }
                    }
                }
                html.Close(OUT, "p");
            }
        }
    }
}
