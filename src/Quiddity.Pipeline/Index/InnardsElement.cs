// Ported from Inform 7, inter/index-module: Chapter 3/Innards Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The Innards element (In) of the index, about the technical implementation of a
/// work (upstream's <c>InnardsElement::</c>).
/// </summary>
public static class InnardsElement
{
    public const int MainTextUoOrigin = 1;
    public const int OptionsFileUoOrigin = 2;
    public const int ExtensionUoOrigin = 3;

    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var I = Indexing.GetTree(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.UseOptionNodes, MakeSynopticModuleStage.ModuleOrder);

        // Show the virtual machine compiled for
        IndexUtilities.Anchor(OUT, Str.Literal("STORYFILE"), session);
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.Format"));
        f.WriteTo(OUT, ": ");
        var basics = InterPackage.FromUrl(I, Str.Literal("/main/completion/basics"));
        var VM = Metadata.OptionalTextual(basics, Str.Literal("^virtual_machine"));
        var vmIcon = Metadata.OptionalTextual(basics, Str.Literal("^virtual_machine_icon"));
        if (Str.Len(vmIcon) > 0)
        {
            html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/%S", vmIcon);
            f.WriteTo(OUT, "&nbsp;");
        }
        if (Str.Len(VM) > 0) f.WriteTo(OUT, "%S", VM);
        html.Close(OUT, "p");

        // Show the use options
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.ActiveUseOptions"));
        f.WriteTo(OUT, ":");
        html.Close(OUT, "p");
        IndexOptionsInForceFrom(OUT, inv, MainTextUoOrigin, null, LD, session);
        IndexOptionsInForceFrom(OUT, inv, OptionsFileUoOrigin, null, LD, session);
        foreach (var (E, _) in IndexUtilities.InventoryPackages(inv.ModuleNodes))
            IndexOptionsInForceFrom(OUT, inv, ExtensionUoOrigin, E, LD, session);
        var c = 0;
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.InactiveUseOptions"));
        f.WriteTo(OUT, ":");
        html.Close(OUT, "p");
        html.OpenIndentedP(OUT, 2, "tight");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.UseOptionNodes))
        {
            var set = Metadata.ReadNumeric(pack, Str.Literal("^active"));
            var sfs = Metadata.ReadNumeric(pack, Str.Literal("^source_file_scoped"));
            if (set == 0 && sfs == 0)
            {
                // Write in the index line for a use option not taken
                html.OpenWith(OUT, "span", "style=\"white-space:nowrap\";");
                var TEMP = Str.New();
                f.WriteTo(TEMP, "Use %S.", Metadata.RequiredTextual(pack, Str.Literal("^name")));
                session.HtmlModule.PasteButtons.PasteText(OUT, TEMP);
                f.WriteTo(OUT, "&nbsp;%S", Metadata.RequiredTextual(pack, Str.Literal("^name")));
                html.Close(OUT, "span");
                if (c++ > 0) f.WriteTo(OUT, ", ");
            }
        }
        if (c == 0) loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.NoUseOptions"));
        html.Close(OUT, "p");

        html.Open(OUT, "p");
        IndexUtilities.ExtraLink(OUT, 3, session);
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.Technicalities"));
        html.Close(OUT, "p");
        IndexUtilities.ExtraDivOpen(OUT, 3, 2, Str.Literal("indexmorebox"), session);
        html.Open(OUT, "p");
        IndexUtilities.Anchor(OUT, Str.Literal("CONFIG"), session);
        html.Close(OUT, "p");

        // Show the language elements used
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.LanguageDefinition"));
        f.WriteTo(OUT, ":");
        html.Close(OUT, "p");
        html.Open(OUT, "p");
        var used = Metadata.OptionalTextual(basics, Str.Literal("^language_elements_used"));
        var notUsed = Metadata.OptionalTextual(basics, Str.Literal("^language_elements_not_used"));
        if (Str.Len(used) > 0)
            loc.RomanT(OUT, LD, Str.Literal("Index.Elements.In.Included"), used);
        if (Str.Len(used) > 0 && Str.Len(notUsed) > 0) f.WriteTo(OUT, "<br>");
        if (Str.Len(notUsed) > 0)
            loc.RomanT(OUT, LD, Str.Literal("Index.Elements.In.Excluded"), notUsed);
        html.Close(OUT, "p");

        // Add some paste buttons for the debugging log
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.Log"));
        f.WriteTo(OUT, ":");
        html.Close(OUT, "p");
        html.Open(OUT, "p");
        foreach (var aspectPack in InterTree.Subpackages(basics, Str.Literal("_debugging_aspect")))
        {
            var IS = Str.New();
            f.WriteTo(IS, "Include %S in the debugging log.",
                Metadata.RequiredTextual(aspectPack, Str.Literal("^name")));
            session.HtmlModule.PasteButtons.PasteText(OUT, IS);
            f.WriteTo(OUT, "&nbsp;%S&nbsp;", IS);
            if (Metadata.ReadOptionalNumeric(aspectPack, Str.Literal("^used")) != 0)
                html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/tick.png");
            else
                html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/cross.png");
            html.Tag(OUT, "br");
        }
        html.Close(OUT, "p");
        IndexUtilities.ExtraDivClose(OUT, Str.Literal("indexmorebox"), session);
    }

    /// <summary>
    /// Was this option set in this way? <paramref name="E"/> matters only for
    /// <see cref="ExtensionUoOrigin"/>, when the question is whether it was set in E.
    /// </summary>
    public static bool UoSetFrom(InterPackage pack, int way, InterPackage? E)
    {
        switch (way)
        {
            case MainTextUoOrigin:
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^used_in_source_text")) != 0) return true;
                break;
            case OptionsFileUoOrigin:
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^used_in_options")) != 0) return true;
                break;
            case ExtensionUoOrigin:
                {
                    var id = Metadata.OptionalSymbol(pack, Str.Literal("^used_in_extension"));
                    if (id is not null)
                    {
                        var usedInE = InterPackage.Container(id.DefinitionNode);
                        if (usedInE is not null && usedInE == E) return true;
                    }
                    break;
                }
        }
        return false;
    }

    public static void IndexOptionsInForceFrom(TextStream? OUT, TreeInventory inv, int way,
        InterPackage? E, LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var N = 0;
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.UseOptionNodes))
        {
            var set = Metadata.ReadNumeric(pack, Str.Literal("^active"));
            var sfs = Metadata.ReadNumeric(pack, Str.Literal("^source_file_scoped"));
            if (set != 0 && sfs == 0)
            {
                if (UoSetFrom(pack, way, E))
                {
                    if (N++ == 0)
                    {
                        // Write in the use option subheading
                        html.OpenIndentedP(OUT, 2, "tight");
                        html.BeginSpan(OUT, Str.Literal("indexgrey"));
                        switch (way)
                        {
                            case MainTextUoOrigin:
                                loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.SetFromSource"));
                                break;
                            case OptionsFileUoOrigin:
                                loc.Roman(OUT, LD, Str.Literal("Index.Elements.In.SetAutomatically"));
                                break;
                            case ExtensionUoOrigin:
                                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.In.SetFrom"),
                                    Metadata.OptionalTextual(E, Str.Literal("^credit")));
                                break;
                        }
                        f.WriteTo(OUT, ":");
                        html.EndSpan(OUT);
                        html.Close(OUT, "p");
                    }

                    // Write in the index line for a use option taken
                    html.OpenIndentedP(OUT, 3, "tight");
                    f.WriteTo(OUT, "Use %S", Metadata.OptionalTextual(pack, Str.Literal("^name")));
                    var msv = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^minimum")));
                    if (msv > 0) f.WriteTo(OUT, " of at least %d", msv);
                    var at = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^used_at")));
                    if (at > 0) IndexUtilities.Link(OUT, at, session);
                    if (msv > 0)
                    {
                        f.WriteTo(OUT, "&nbsp;");
                        var TEMP = Str.New();
                        f.WriteTo(TEMP, "Use %S of at least %d.",
                            Metadata.OptionalTextual(pack, Str.Literal("^name")), 2 * msv);
                        session.HtmlModule.PasteButtons.PasteText(OUT, TEMP);
                        f.WriteTo(OUT, "&nbsp;");
                        loc.Italic(OUT, LD, Str.Literal("Index.Elements.In.Double"));
                    }
                    html.Close(OUT, "p");
                }
            }
        }
    }
}
