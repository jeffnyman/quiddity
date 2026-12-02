// Ported from Inform 7, inter/index-module: Chapter 3/The Periodic Table.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>
/// The navigational "periodic table" at the top of each index page, and the
/// dispatcher which renders each element of content (upstream's <c>Elements::</c>).
/// </summary>
public static class Elements
{
    public static void PeriodicTable(TextStream? OUT, IndexPage? currentPage, TextStream? indexLeaf,
        IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var D = Indexing.GetLocalisation(session);
        var maxElements = 0;
        var L = Indexing.GetListOfPages(session);
        foreach (var ip in L)
            if (maxElements < ip.NoElements)
                maxElements = ip.NoElements;

        var welcome = Str.EqWideString(indexLeaf, "Welcome.html");
        html.OpenWith(OUT, "div", "id=\"periodictable\"");
        html.OpenWith(OUT, "table", "cellspacing=\"3\" border=\"0\" width=\"100%%\"");
        if (welcome) WriteHeadingRowOfSurround(OUT, maxElements, session);
        html.Close(OUT, "table");
        foreach (var ip in L)
            if ((welcome || ip == currentPage) &&
                Str.EqWideString(ip.PageLeafname, "Welcome") == false)
            {
                html.OpenWith(OUT, "table", "cellspacing=\"3\" border=\"0\" width=\"100%%\"");

                // Start a row of the periodic table
                if (welcome)
                {
                    html.Open(OUT, "tr");
                    html.OpenWith(OUT, "td", "onclick=\"window.location='%S.html'; return false;\"",
                        ip.PageLeafname);
                    html.OpenWith(OUT, "div", "class=\"periodictablesidebar periodictablesidebarcolour\"");
                    html.Close(OUT, "div");
                    html.Close(OUT, "td");
                }
                else
                {
                    html.OpenWith(OUT, "tr", "id=\"surround%d\"", ip.AllocationId + 1);
                    html.OpenWith(OUT, "td", "onclick=\"window.location='Welcome.html'; return false;\"");
                    html.OpenWith(OUT, "div", "class=\"periodictablesidebar periodictablesidebarcolour\"");
                    html.Close(OUT, "div");
                    html.Close(OUT, "td");
                }

                foreach (var ie in ip.Elements)
                {
                    // Write an element-box of the periodic table
                    if (ip == currentPage)
                        html.OpenWith(OUT, "td", "onclick=\"click_element_box('segment%d'); return false;\"",
                            ie.AtomicNumber);
                    else
                        html.OpenWith(OUT, "td", "onclick=\"window.location='%S.html?segment%d'; return false;\"",
                            ip.PageLeafname, ie.AtomicNumber);
                    html.OpenWith(OUT, "div", "id=\"box%d_%d\" class=\"elementbox\"",
                        ip.AllocationId + 1, ie.AtomicNumber);
                    html.OpenWith(OUT, "a", "class=\"elementlink\" title=\"%S\" href=\"#\"", ie.ElementName);
                    html.BeginSpan(OUT, Str.Literal("elementtext"));
                    f.WriteTo(OUT, "%S", ie.ChemicalSymbol);
                    html.EndSpan(OUT);
                    html.Close(OUT, "a"); f.WriteTo(OUT, "\n");
                    html.OpenWith(OUT, "div", "class=\"elementnumber\"");
                    html.BeginSpan(OUT, Str.Literal("elementnumbertext"));
                    f.WriteTo(OUT, "%d", ie.AtomicNumber);
                    html.EndSpan(OUT);
                    html.Close(OUT, "div");
                    html.OpenWith(OUT, "div", "class=\"elementtitle\"");
                    html.BeginSpan(OUT, Str.Literal("elementtitletext"));
                    f.WriteTo(OUT, "%S", ie.ElementName);
                    html.EndSpan(OUT);
                    html.Close(OUT, "div");
                    html.Close(OUT, "div");
                    html.Close(OUT, "td");
                }

                // End a row of the periodic table
                var tds = Str.New();
                if (ip == currentPage)
                    f.WriteTo(tds, "onclick=\"show_all_elements(); return false;\" ");
                else
                    f.WriteTo(tds, "onclick=\"window.location='%S.html'; return false;\" ", ip.PageLeafname);
                if (ip.NoElements < maxElements)
                    f.WriteTo(tds, "colspan=\"%d\" ", maxElements - ip.NoElements + 1);
                f.WriteTo(tds, "style=\"width:100%%\"");
                html.OpenWith(OUT, "td", "%S", tds);
                f.WriteTo(OUT, "\n");

                html.OpenWith(OUT, "div", "class=\"headingpanellayout headingpanel\"");
                html.OpenWith(OUT, "div", "class=\"headingtext\"");
                html.BeginSpan(OUT, Str.Literal("headingpaneltext"));
                f.WriteTo(OUT, "%S", ip.PageTitle);
                html.EndSpan(OUT);
                html.Close(OUT, "div");
                html.OpenWith(OUT, "div", "class=\"headingrubric\"");
                html.BeginSpan(OUT, Str.Literal("headingpanelrubric"));
                f.WriteTo(OUT, "%S", ip.PageExplanation);
                html.EndSpan(OUT);
                html.Close(OUT, "div");
                html.Close(OUT, "div");

                html.Close(OUT, "td");
                html.Close(OUT, "tr");

                html.Close(OUT, "table");
            }
        html.Close(OUT, "div");
        if (welcome == false)
        {
            // Write the index elements
            if (currentPage is not null)
            {
                foreach (var ie in currentPage.Elements)
                {
                    html.OpenWith(OUT, "div", "id=\"segment%d\"", ie.AtomicNumber);
                    html.Tag(OUT, "hr");
                    IndexUtilities.BannerLine(OUT, currentPage, ie.AtomicNumber, ie.ChemicalSymbol,
                        ie.ElementName, ie.ExplanationKey, null, D, session);
                    Render(OUT, ie.ChemicalSymbol, session);
                    html.Close(OUT, "div");
                }
            }
            html.Tag(OUT, "hr");
        }
    }

    private static void WriteHeadingRowOfSurround(TextStream? OUT, int maxElements, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        html.OpenWith(OUT, "tr", "id=\"surround0\"");
        html.Open(OUT, "td");
        html.Close(OUT, "td");
        html.OpenWith(OUT, "td", "colspan=\"2\"");
        html.TagWith(OUT, "img", "src='inform:/doc_images/index@2x.png' border=1 width=115 height=115");
        html.Close(OUT, "td");
        html.OpenWith(OUT, "td", "colspan=\"%d\" style=\"width:100%%;\"", maxElements - 1);
        html.OpenWith(OUT, "div", "class=\"headingpanellayoutdeeper headingpanel\"");
        html.BeginSpan(OUT, Str.Literal("headingpaneltext"));
        f.WriteTo(OUT, "Welcome to the Index");
        html.EndSpan(OUT);
        html.Close(OUT, "div");
        html.OpenWith(OUT, "div", "class=\"headingrubric\"");
        html.BeginSpan(OUT, Str.Literal("headingpanelrubric"));
        f.WriteTo(OUT, "A guide which grows with your project");
        html.EndSpan(OUT);
        html.Close(OUT, "div");
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
    }

    /// <summary>
    /// Writes the content of a single element as plain text, for testing. Upstream takes
    /// the element's name as a wording, written with <c>%+W</c>.
    /// </summary>
    public static void TestCard(TextStream? OUT, TextStream? elt, IndexSession session) =>
        Render(OUT, elt, session);

    public static void Render(TextStream? OUT, TextStream? elt, IndexSession session)
    {
        if (Str.EqWideString(elt, "A1")) { GroupedElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "A2")) { AlphabeticElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Ar")) { ArithmeticElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Bh")) { BehaviourElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "C")) { ContentsElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Cd")) { CardElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Ch")) { ChartElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Cm")) { CommandsElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Ev")) { EventsElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Fi")) { FiguresElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Gz")) { GazetteerElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "In")) { InnardsElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Lx")) { LexiconElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Mp")) { MapElement.Render(OUT, session, false); return; }
        if (Str.EqWideString(elt, "MT")) { MapElement.Render(OUT, session, true); return; }
        if (Str.EqWideString(elt, "Ph")) { PhrasebookElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Pl")) { PlotElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Rl")) { RelationsElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "RS")) { RulesForScenesElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "St")) { StandardsElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Tb")) { TablesElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "To")) { TokensElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Vb")) { VerbsElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Vl")) { ValuesElement.Render(OUT, session); return; }
        if (Str.EqWideString(elt, "Xt")) { ExtrasElement.Render(OUT, session); return; }

        session.Html.Open(OUT, "p"); session.F.WriteTo(OUT, "NO CONTENT"); session.Html.Close(OUT, "p");
    }
}
