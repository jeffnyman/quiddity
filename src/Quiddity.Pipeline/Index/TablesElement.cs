// Ported from Inform 7, inter/index-module: Chapter 3/Tables Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The Tables element (Tb) of the index, arranged as a block of tables for each
/// compilation module (upstream's <c>TablesElement::</c>).
/// </summary>
public static class TablesElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.TableNodes, MakeSynopticModuleStage.CategoryOrder);

        InterPackage? currentMod = null; int mc = 0; var firstExt = true;
        uint cat = 1, openCat = 0;
        for (uint withCat = 1; withCat <= 3; withCat++)
        {
            foreach (var (tablePack, _) in IndexUtilities.InventoryPackages(inv.TableNodes))
            {
                var mod = MakeSynopticModuleStage.ModuleContaining(tablePack.PackageHead);
                if (mod is not null)
                {
                    cat = Metadata.ReadOptionalNumeric(mod, Str.Literal("^category"));
                    if (cat == withCat)
                    {
                        if (mc == 0 || mod != currentMod)
                        {
                            CloseBlock(OUT, mc, openCat, session);
                            mc++; currentMod = mod;

                            // Open block of tables
                            if (cat > 1)
                            {
                                if (firstExt)
                                {
                                    html.Open(OUT, "p");
                                    IndexUtilities.ExtraLink(OUT, 2, session);
                                    if (mc > 1) loc.Roman(OUT, LD, Str.Literal("Index.Elements.Tb.ShowExtensionTables"));
                                    else loc.Roman(OUT, LD, Str.Literal("Index.Elements.Tb.ShowOnlyExtensionTables"));
                                    html.Close(OUT, "p");
                                    firstExt = false;
                                }
                                IndexUtilities.ExtraDivOpen(OUT, 2, 1, Str.Literal("indexmorebox"), session);
                                html.Open(OUT, "p");
                                session.F.WriteTo(OUT, "<i>%S</i>", Metadata.RequiredTextual(mod, Str.Literal("^title")));
                                html.Close(OUT, "p");
                            }
                            openCat = cat;
                            html.BeginPlainHtmlTable(OUT);
                        }
                        IndexThisTable(OUT, tablePack, LD, session);
                    }
                }
            }
        }
        CloseBlock(OUT, mc, openCat, session);
    }

    private static void CloseBlock(TextStream? OUT, int mc, uint openCat, IndexSession session)
    {
        if (mc > 0)
        {
            session.Html.EndHtmlTable(OUT);
            if (openCat > 1) IndexUtilities.ExtraDivClose(OUT, Str.Literal("indexmorebox"), session);
        }
    }

    private static void IndexThisTable(TextStream? OUT, InterPackage tablePack, LocalisationDictionary LD,
        IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var defines = unchecked((int)Metadata.ReadOptionalNumeric(tablePack, Str.Literal("^defines"))) != 0;

        // Produce a row about the name and extent of the table
        html.FirstHtmlColumnSpaced(OUT, 0);
        f.WriteTo(OUT, "<b>%S</b>", Metadata.RequiredTextual(tablePack, Str.Literal("^printed_name")));
        var ntc = 0;
        foreach (var contPack in InterTree.Subpackages(tablePack, Str.Literal("_table_contribution")))
        {
            if (ntc++ > 0) f.WriteTo(OUT, " +");
            IndexUtilities.LinkPackage(OUT, contPack, session);
        }
        html.NextHtmlColumnSpaced(OUT, 0);

        // Table extent column
        var nc = InterTree.NoSubpackages(tablePack, Str.Literal("_table_column_usage"));
        var nr = unchecked((int)Metadata.ReadNumeric(tablePack, Str.Literal("^rows")));
        var nb = unchecked((int)Metadata.ReadNumeric(tablePack, Str.Literal("^blank_rows")));
        var forEach = Metadata.OptionalTextual(tablePack, Str.Literal("^blank_rows_for_each"));
        f.WriteTo(OUT, "<i>");
        html.BeginSpan(OUT, Str.Literal("smaller"));
        if (defines)
        {
            if (nr == 1) loc.RomanI(OUT, LD, Str.Literal("Index.Elements.Tb.Definition"), nr);
            else loc.RomanI(OUT, LD, Str.Literal("Index.Elements.Tb.Definitions"), nr);
        }
        else
        {
            if (nc == 1) loc.RomanI(OUT, LD, Str.Literal("Index.Elements.Tb.Column"), nc);
            else loc.RomanI(OUT, LD, Str.Literal("Index.Elements.Tb.Columns"), nc);
            f.WriteTo(OUT, " x ");
            if (nr == 1) loc.RomanI(OUT, LD, Str.Literal("Index.Elements.Tb.Row"), nr);
            else loc.RomanI(OUT, LD, Str.Literal("Index.Elements.Tb.Rows"), nr);
        }
        if (nb > 0)
        {
            f.WriteTo(OUT, " (");
            loc.RomanI(OUT, LD, Str.Literal("Index.Elements.Tb.Blank"), nb);
            if (Str.Len(forEach) > 0)
            {
                f.WriteTo(OUT, ", ");
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Tb.BlankEach"), forEach);
            }
            f.WriteTo(OUT, ")");
        }
        html.EndSpan(OUT);
        f.WriteTo(OUT, "</i>");
        html.EndHtmlRow(OUT);

        var col = 0;
        foreach (var usagePack in InterTree.Subpackages(tablePack, Str.Literal("_table_column_usage")))
        {
            // Produce a row for this table usage
            var ID = Synoptic.GetDefinition(usagePack, "column_identity");
            InterSymbol? idS = null;
            var val = ConstantInstruction.Constant(ID);
            if (InterValuePairs.IsSymbolic(val))
                idS = InterValuePairs.ToSymbolIn(val, usagePack);
            if (idS is null) InternalErrorException.Raise("column_identity not specified", "inter/index-module/Chapter 3/Tables Element.w", 128);
            var colPack = InterPackage.Container(idS!.DefinitionNode);
            html.FirstHtmlColumn(OUT, 0);
            f.WriteTo(OUT, "&nbsp;&nbsp;");
            loc.RomanI(OUT, LD, Str.Literal("Index.Elements.Tb.Col"), col + 1);
            f.WriteTo(OUT, ":&nbsp;&nbsp;");

            // Give usage details
            var CW = Metadata.OptionalTextual(colPack, Str.Literal("^name"));
            if (defines && col == 0)
            {
                f.WriteTo(OUT, "%S", Metadata.OptionalTextual(tablePack, Str.Literal("^defines_text")));
                var at = unchecked((int)Metadata.ReadOptionalNumeric(tablePack, Str.Literal("^defines_at")));
                IndexUtilities.Link(OUT, at, session);
            }
            else
            {
                if (defines)
                {
                    loc.Italic(OUT, LD, Str.Literal("Index.Elements.Tb.Sets"));
                    f.WriteTo(OUT, " ");
                }
                f.WriteTo(OUT, "%S&nbsp;", CW);
                var TEMP = Str.New();
                if (defines) f.WriteTo(TEMP, "%S", CW);
                else loc.RomanT(TEMP, LD, Str.Literal("Index.Elements.Tb.Entry"), CW);
                session.HtmlModule.PasteButtons.PasteText(OUT, TEMP);
            }
            html.NextHtmlColumn(OUT, 0);

            // Give purpose details
            if (defines && col == 0)
                loc.Italic(OUT, LD, Str.Literal("Index.Elements.Tb.Names"));
            else if (defines)
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Tb.Property"),
                    Metadata.OptionalTextual(colPack, Str.Literal("^contents")));
            else
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Tb.Of"),
                    Metadata.OptionalTextual(colPack, Str.Literal("^contents")));
            html.EndHtmlRow(OUT);
            col++;
        }
    }
}
