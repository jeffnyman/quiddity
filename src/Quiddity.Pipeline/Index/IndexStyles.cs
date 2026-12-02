// Ported from Inform 7, inter/index-module: Chapter 2/Styles and Scripts.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>
/// CSS and JavaScript embedded into the heads of index pages (upstream's
/// <c>IndexStyles::</c>), through foundation's hook for additional scripting, which
/// acts only for pages the index opened with an <see cref="IndexPage"/> as state.
/// </summary>
public static class IndexStyles
{
    public static void Incorporate(TextStream? OUT, object? state)
    {
        if (state is not IndexPage currentPage) return;
        var session = currentPage.ForSession;
        IncorporateCss(OUT, session);
        IncorporateJavascript(OUT, currentPage, session);
    }

    private static void IncorporateCss(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        session.Html.OpenWith(OUT, "style", "type=\"text/css\" media=\"screen, print\"");
        foreach (var ip in Indexing.GetListOfPages(session))
        {
            foreach (var ie in ip.Elements)
            {
                f.WriteTo(OUT, "#box%d_%d {\n", ip.AllocationId + 1, ie.AtomicNumber);
                f.WriteTo(OUT, "    background: #%S;\n", ip.KeyColour);
                f.WriteTo(OUT, "}\n");
                f.WriteTo(OUT, "#minibox%d_%d {\n", ip.AllocationId + 1, ie.AtomicNumber);
                f.WriteTo(OUT, "    background: #%S;\n", ip.KeyColour);
                f.WriteTo(OUT, "}\n");
            }
        }
        session.Html.Close(OUT, "style");
    }

    private static void IncorporateJavascript(TextStream? OUT, IndexPage currentPage, IndexSession session)
    {
        var f = session.F;
        session.Html.OpenWith(OUT, "script", "type=\"text/javascript\"");
        f.WriteTo(OUT, "var qq; window.onload = function() {\n");
        f.WriteTo(OUT, "    if (location.search.length > 0) {\n");
        f.WriteTo(OUT, "        qq = location.search.substring(1, location.search.length);\n");
        f.WriteTo(OUT, "        show_only_one_element(qq);\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "}\n");

        // Clicking on an element box
        f.WriteTo(OUT, "function click_element_box(id) {\n");
        f.WriteTo(OUT, "    if (document.getElementById(id).style.display == 'none') {\n");
        f.WriteTo(OUT, "        show_only_one_element(id);\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "        var x = 0;\n");
        for (var i = 1; i <= currentPage.NoElements; i++)
            f.WriteTo(OUT, "        if (document.getElementById('segment%d').style.display == '') { x++; }\n", i);
        f.WriteTo(OUT, "        if (x == 1) { show_all_elements(); }\n");
        f.WriteTo(OUT, "        else { show_only_one_element(id); }\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "}\n");

        // Clicking on the sidebar
        f.WriteTo(OUT, "function click_sidebar() {\n");
        f.WriteTo(OUT, "    if (document.getElementById('surround0').style.display == 'none') {\n");
        f.WriteTo(OUT, "        enter_periodic_table();\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "        show_all_elements();\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "}\n");

        // Showing every element on the page
        f.WriteTo(OUT, "function show_all_elements() {\n");
        for (var i = 1; i <= currentPage.NoElements; i++)
        {
            f.WriteTo(OUT, "    show_element('segment%d');\n", i);
            f.WriteTo(OUT, "    light_up('segment%d');\n", i);
        }
        f.WriteTo(OUT, "	}\n");

        // Showing only one element on the page
        f.WriteTo(OUT, "function show_only_one_element(id) {\n");
        for (var i = 1; i <= currentPage.NoElements; i++)
        {
            f.WriteTo(OUT, "    hide_element('segment%d');\n", i);
            f.WriteTo(OUT, "    light_down('segment%d');\n", i);
        }
        f.WriteTo(OUT, "    show_element(id);\n");
        f.WriteTo(OUT, "    light_up(id);\n");
        f.WriteTo(OUT, "}\n");

        // Entering the periodic table display
        f.WriteTo(OUT, "function enter_periodic_table() {\n");
        for (var i = 1; i <= currentPage.NoElements; i++)
        {
            f.WriteTo(OUT, "    hide_element('segment%d');\n", i);
            f.WriteTo(OUT, "    light_up('segment%d');\n", i);
        }
        f.WriteTo(OUT, "}\n");

        // Showing and hiding a single element
        f.WriteTo(OUT, "function show_element(id) {\n");
        f.WriteTo(OUT, "    document.getElementById(id).style.display = '';\n");
        f.WriteTo(OUT, "}\n");
        f.WriteTo(OUT, "function hide_element(id) {\n");
        f.WriteTo(OUT, "    document.getElementById(id).style.display = 'none';\n");
        f.WriteTo(OUT, "}\n");

        // Lighting up or greying down an element box
        f.WriteTo(OUT, "function light_up(id) {\n");
        IconName(OUT, currentPage, session);
        f.WriteTo(OUT, "    document.getElementById(ic).style.background = '#%S';\n", currentPage.KeyColour);
        f.WriteTo(OUT, "}\n");
        f.WriteTo(OUT, "function light_down(id) {\n");
        IconName(OUT, currentPage, session);
        f.WriteTo(OUT, "    document.getElementById(ic).style.background = '#cccccc';\n");
        f.WriteTo(OUT, "}\n");
        session.Html.Close(OUT, "script");
    }

    private static void IconName(TextStream? OUT, IndexPage currentPage, IndexSession session)
    {
        var f = session.F;
        f.WriteTo(OUT, "    var ic = 'box%d_1';\n", currentPage.AllocationId + 1);
        for (var i = 2; i <= currentPage.NoElements; i++)
            f.WriteTo(OUT, "    if (id == 'segment%d') { ic = 'box%d_%d';}\n",
                i, currentPage.AllocationId + 1, i);
    }
}
