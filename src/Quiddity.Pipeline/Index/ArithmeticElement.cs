// Ported from Inform 7, inter/index-module: Chapter 3/Arithmetic Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>The Arithmetic element (Ar) of the index (upstream's <c>ArithmeticElement::</c>).</summary>
public static class ArithmeticElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.KindNodes, MakeSynopticModuleStage.ModuleOrder);
        InterNodeList.ArraySort(inv.MultiplicationRuleNodes, MakeSynopticModuleStage.ModuleOrder);
        html.Tag(OUT, "hr");

        // Index the rubric about quasinumerical kinds
        html.Open(OUT, "p");
        html.TagWith(OUT, "a", "calculator");
        html.BeginPlainHtmlTable(OUT);
        html.FirstHtmlColumn(OUT, 0);
        html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/calc2.png");
        f.WriteTo(OUT, "&nbsp;");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.Ar.Calculator"));
        html.EndHtmlRow(OUT);
        html.EndHtmlTable(OUT);
        html.Close(OUT, "p");

        // Index the table of quasinumerical kinds
        html.Open(OUT, "p");
        html.BeginPlainHtmlTable(OUT);

        html.FirstHtmlColumn(OUT, 0);
        Column(OUT, "KindColumn", LD, session);
        html.NextHtmlColumn(OUT, 0);
        Column(OUT, "MinimumColumn", LD, session);
        html.NextHtmlColumn(OUT, 0);
        Column(OUT, "MaximumColumn", LD, session);
        html.NextHtmlColumn(OUT, 0);
        Column(OUT, "DimensionsdColumn", LD, session);
        html.EndHtmlRow(OUT);

        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.KindNodes))
            if (Str.Len(Metadata.OptionalTextual(pack, Str.Literal("^min_value"))) > 0)
            {
                html.FirstHtmlColumn(OUT, 0);
                f.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, Str.Literal("^printed_name")));
                html.NextHtmlColumn(OUT, 0);
                f.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, Str.Literal("^min_value")));
                html.NextHtmlColumn(OUT, 0);
                f.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, Str.Literal("^max_value")));
                html.NextHtmlColumn(OUT, 0);
                // Dimensions column
                var dims = Metadata.OptionalTextual(pack, Str.Literal("^dimensions"));
                if (Str.Len(dims) > 0) f.WriteTo(OUT, "%S", dims);
                else loc.Italic(OUT, LD, Str.Literal("Index.Elements.Ar.Dimensionless"));
                html.EndHtmlRow(OUT);
            }
        html.EndHtmlTable(OUT);
        html.Close(OUT, "p");

        // Index the table of multiplication rules
        if (InterNodeList.ArrayLen(inv.MultiplicationRuleNodes) > 0)
        {
            html.Open(OUT, "p");
            f.WriteTo(OUT, "This is how multiplication changes kinds:");
            html.Close(OUT, "p");
            html.Open(OUT, "p");
            html.BeginPlainHtmlTable(OUT);
            foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.MultiplicationRuleNodes))
            {
                html.FirstHtmlColumn(OUT, 0);
                IndexUtilities.LinkPackage(OUT, pack, session);
                html.NextHtmlColumn(OUT, 0);
                WriteProduct(OUT, pack, "^left_operand", "^right_operand", "^result", session);
                f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;");
                html.NextHtmlColumn(OUT, 0);
                WriteProduct(OUT, pack, "^left_operand_benchmark", "^right_operand_benchmark",
                    "^result_benchmark", session);
                html.EndHtmlRow(OUT);
            }
            html.EndHtmlTable(OUT);
            html.Close(OUT, "p");
        }
    }

    private static void WriteProduct(TextStream? OUT, InterPackage pack, string left, string right,
        string result, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        f.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, Str.Literal(left)));
        html.BeginSpan(OUT, Str.Literal("indexgrey"));
        f.WriteTo(OUT, " x ");
        html.EndSpan(OUT);
        f.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, Str.Literal(right)));
        html.BeginSpan(OUT, Str.Literal("indexgrey"));
        f.WriteTo(OUT, " = ");
        html.EndSpan(OUT);
        f.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, Str.Literal(result)));
    }

    public static void Column(TextStream? OUT, string key, LocalisationDictionary LD, IndexSession session)
    {
        var full = Str.New();
        session.F.WriteTo(full, "Index.Elements.Ar.%s", key);
        session.HtmlModule.Localisation.Bold(OUT, LD, full);
        session.F.WriteTo(OUT, " ");
    }
}
