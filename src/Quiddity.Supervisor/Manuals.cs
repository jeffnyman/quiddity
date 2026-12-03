// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/In-App Manuals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>Upstream's <c>Manuals::</c>: adapting documentation for rendering inside the apps.</summary>
public static class Manuals
{
    public static void DuplexContentsPage(TextStream? OUT, CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        WriteJavascriptForContentsButtons(OUT, cd);
        f.Html.OpenWith(OUT, "div", "class=\"midnight\"");
        f.Html.OpenWith(OUT, "table", "cellspacing=\"3\" border=\"0\" width=\"100%%\"");
        f.Html.OpenTag(OUT, "tr");
        f.Html.OpenWith(OUT, "td", "style=\"width:80px; height:120px;\"");
        f.Html.TagWith(OUT, "img", "src=\"inform:/doc_images/wwi_cover@2x.png\" class=\"thinbordered\" style=\"width:80px; height:120px;\"");
        f.Html.Close(OUT, "td");
        f.Html.OpenWith(OUT, "td", "style=\"width:80px; height:120px;\"");
        f.Html.TagWith(OUT, "img", "src=\"inform:/doc_images/irb_cover@2x.png\" class=\"thinbordered\" style=\"width:80px; height:120px;\"");
        f.Html.Close(OUT, "td");
        f.Html.OpenWith(OUT, "td", "style=\"width:100%%;\"");
        f.Html.OpenWith(OUT, "div", "class=\"headingboxhigh\"");
        f.Html.OpenWith(OUT, "div", "class=\"headingtext\"");
        f.WriteTo(OUT, "Documentation");
        f.Html.Close(OUT, "div");
        f.Html.OpenWith(OUT, "div", "class=\"headingrubric\"");
        f.WriteTo(OUT, "Two complete books about Inform:");
        f.Html.Tag(OUT, "br");
        f.WriteTo(OUT, "<i>Writing with Inform</i>, a comprehensive introduction");
        f.Html.Tag(OUT, "br");
        f.WriteTo(OUT, "<i>The Inform Recipe Book</i>, practical solutions for authors to use");
        f.Html.Close(OUT, "div");
        f.Html.Close(OUT, "div");
        f.Html.Close(OUT, "td");
        f.Html.Close(OUT, "tr");
        f.Html.Close(OUT, "table");
        var volumes = FirstTwoVolumes(cd);
        f.Html.OpenWith(OUT, "table", "class=\"fullwidth\"");
        for (var column = 0; column < 2; column++)
            if (volumes[column] is not null)
            {
                // Render this column of the contents:
                if (column == 0) f.Html.OpenWith(OUT, "td", "class=\"midnightlefthalfpage\"");
                else f.Html.OpenWith(OUT, "td", "class=\"midnightrighthalfpage\"");
                RenderHeavyweightColumn(OUT, cd, volumes[column]!, column);
                f.Html.Close(OUT, "td");
            }
        f.Html.Close(OUT, "table");
        f.Html.Close(OUT, "div");
    }

    private static CdVolume?[] FirstTwoVolumes(CompiledDocumentation cd)
    {
        var volumes = new CdVolume?[2];
        var column = 0;
        foreach (var V in cd.Volumes)
        {
            volumes[column++] = V;
            if (column == 2) break;
        }
        return volumes;
    }

    /// <summary>
    /// The links to the sections of a chapter are grouped into a <c>div</c> which can be
    /// hidden or revealed. This assumes fewer than 1000 chapters in each volume.
    /// </summary>
    private static void RenderHeavyweightColumn(TextStream? OUT, CompiledDocumentation cd, CdVolume V, int column)
    {
        var f = cd.Supervisor.Foundation;
        var extra = Str.New();
        AllExtrasLink(f, extra, V.Label);
        MidnightContentsColumnBanner(f, OUT, V.Title, V, extra);
        var extraCount = 0;
        DuplexR(cd.Supervisor, OUT, V.VolumeItem, column, ref extraCount);
        if (extraCount > 0) f.Html.EndDiv(OUT);
        for (var ix = 0; ix < DocumentationCompiler.NoCdIndexes; ix++)
            if ((column == 0 && (ix == 1 || ix == 3)) || (column == 1 && (ix == 0 || ix == 2)))
                if (cd.IncludeIndex[ix])
                    McLinkA(f, OUT, cd.IndexUrlPattern[ix], cd.IndexTitle[ix]);
        f.WriteTo(OUT, "\n");
    }

    public static void MidnightContentsColumnBanner(FoundationModule f, TextStream? OUT, TextStream? title, CdVolume V,
        TextStream? extra)
    {
        f.Html.OpenWith(OUT, "table", "class=\"fullwidth midnightblack\"");
        f.Html.OpenTag(OUT, "tr");
        f.Html.OpenWith(OUT, "td", "class=\"midnightbannerleftcell\"");
        f.WriteTo(OUT, "%S", extra);
        f.Html.Close(OUT, "td");
        f.Html.OpenWith(OUT, "td", "class=\"midnightbannercentrecell\"");
        f.Html.OpenWith(OUT, "span", "class=\"midnightbannertext\"");
        f.WriteTo(OUT, "%S", title);
        f.Html.Close(OUT, "span");
        f.Html.Close(OUT, "td");
        f.Html.Close(OUT, "tr");
        f.Html.Close(OUT, "table");
    }

    public static void DuplexR(SupervisorModule s, TextStream? OUT, MarkdownItem? md, int column, ref int extraCount)
    {
        if (md is null) return;
        var f = s.Foundation;
        if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 1)
        {
            if (extraCount > 0) f.Html.EndDiv(OUT);
            var id = column * 1000 + extraCount++;
            f.Html.OpenWith(OUT, "p", "class=\"midnightcontentsA\"");
            ExtraLink(f, OUT, id);
            DocumentationRenderer.LinkTo(f, OUT, md);
            for (var ch = md.Down; ch is not null; ch = ch.Next)
                f.Markdown.RenderExtended(OUT, ch, f.Markdown.InformFlavoured.Variation());
            f.Html.Close(OUT, "a");
            f.Html.Close(OUT, "p");
            ExtraDivOpen(f, OUT, id);
        }
        if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 2)
        {
            f.Html.OpenWith(OUT, "p", "class=\"midnightcontentsB\"");
            DocumentationRenderer.LinkTo(f, OUT, md);
            for (var ch = md.Down; ch is not null; ch = ch.Next)
                f.Markdown.RenderExtended(OUT, ch, f.Markdown.InformFlavoured.Variation());
            f.Html.Close(OUT, "a");
            f.Html.Close(OUT, "p");
        }
        for (var ch = md.Down; ch is not null; ch = ch.Next)
            DuplexR(s, OUT, ch, column, ref extraCount);
    }

    /// <summary>Each piece of content which can be revealed is in its own uniquely identified <c>div</c>.</summary>
    public static void ExtraDivOpen(FoundationModule f, TextStream? OUT, int id) =>
        f.Html.OpenWith(OUT, "div", "id=\"extra%d\" style=\"display: none;\"", id);

    public static void ExtraIcon(FoundationModule f, TextStream? OUT, string name) =>
        f.WriteTo(OUT, "inform:/doc_images/%s.png", name);

    public static void ExtraLink(FoundationModule f, TextStream? OUT, int id)
    {
        var onclick = Str.New();
        f.WriteTo(onclick, "showExtra('extra%d', 'plus%d'); return false;", id, id);
        f.Html.BeginLinkWithClassOnclick(OUT, null, Str.Literal("#"), onclick);
        var details = Str.New();
        f.WriteTo(details, "alt=\"show\" id=\"plus%d\" src=\"", id);
        ExtraIcon(f, details, "extra");
        f.WriteTo(details, "\"");
        f.Html.Tag(OUT, "img", details);
        f.Html.Close(OUT, "a");
        f.WriteTo(OUT, "&#160;");
    }

    public static void AllExtrasLink(FoundationModule f, TextStream? OUT, TextStream? from)
    {
        f.WriteTo(OUT, "&#160;");
        var onclick = Str.New();
        f.WriteTo(onclick, "showExtra%S(); return false;", from);
        f.Html.BeginLinkWithClassOnclick(OUT, null, Str.Literal("#"), onclick);
        var details = Str.New();
        f.WriteTo(details, "alt=\"show\" id=\"plus%S\" src=\"", from);
        ExtraIcon(f, details, "extrab");
        f.WriteTo(details, "\"");
        f.Html.Tag(OUT, "img", details);
        f.Html.Close(OUT, "a");
    }

    /// <summary>A level A contents entry link paragraph.</summary>
    public static void McLinkA(FoundationModule f, TextStream? OUT, TextStream? to, TextStream? text)
    {
        f.Html.OpenWith(OUT, "p", "class=\"midnightcontentsA\"");
        Indexes.GeneralLink(f, OUT, Str.Literal("standardlink"), to, text);
        f.Html.Close(OUT, "p");
    }

    /// <summary>A level B contents entry link paragraph.</summary>
    public static void McLinkB(FoundationModule f, TextStream? OUT, TextStream? to, TextStream? text)
    {
        f.Html.OpenWith(OUT, "p", "class=\"midnightcontentsB\"");
        Indexes.GeneralLink(f, OUT, Str.Literal("standardlink"), to, text);
        f.Html.Close(OUT, "p");
    }

    public static void MidnightSectionTitle(TextStream? OUT, CompiledDocumentation cd, Filename? linkleft,
        TextStream? title, Filename? linkright)
    {
        var f = cd.Supervisor.Foundation;
        f.Html.BeginDivWithClassS(OUT, Str.Literal("bookheader"),
            "inbuild/supervisor-module/Chapter 7/In-App Manuals.w", 196);
        var lf = Str.New();
        var rf = Str.New();
        f.WriteTo(lf, "%/f", linkleft);
        f.WriteTo(rf, "%/f", linkright);
        MidnightBanner(f, OUT, cd, title, cd.ContentsUrlPattern, lf, rf);
        f.Html.EndDiv(OUT);
    }

    public static void ImageWithId(FoundationModule f, TextStream? OUT, string name, string id)
    {
        var details = Str.New();
        f.WriteTo(details, "alt=\"%s\" src=\"inform:/doc_images/%s\" id=\"%s\"", name, name, id);
        f.Html.Tag(OUT, "img", details);
    }

    public static void MidnightBannerForIndexes(TextStream? OUT, CompiledDocumentation cd, TextStream? title) =>
        MidnightBanner(cd.Supervisor.Foundation, OUT, cd, title, null, null, null);

    public static void MidnightBanner(FoundationModule f, TextStream? OUT, CompiledDocumentation cd, TextStream? title,
        TextStream? linkcentre, TextStream? linkleft, TextStream? linkright)
    {
        f.Html.OpenWith(OUT, "div", "class=\"midnight\"");
        var url = Str.New();
        f.WriteTo(url, "%S", cd.ContentsUrlPattern);
        f.Html.OpenWith(OUT, "table", "class=\"fullwidth midnightblack\"");
        f.Html.OpenTag(OUT, "tr");
        f.Html.OpenWith(OUT, "td", "class=\"midnightbannerleftcell\"");
        if (Str.Len(linkleft) > 0)
        {
            var img = Str.New();
            ImageWithId(f, img, "Hookleft.png", "hookleft");
            Indexes.GeneralLink(f, OUT, Str.Literal("standardlink"), linkleft, img);
        }
        f.Html.Close(OUT, "td");
        f.Html.OpenWith(OUT, "td", "class=\"midnightbannercentrecell\"");
        if (Str.Len(linkcentre) > 0) f.Html.BeginLinkWithClass(OUT, Str.Literal("standardlink"), url);
        f.Html.OpenWith(OUT, "span", "class=\"midnightbannertext\"");
        f.WriteTo(OUT, "%S", title);
        f.Html.Close(OUT, "span");
        if (Str.Len(linkcentre) > 0) f.Html.EndLink(OUT);
        f.Html.Close(OUT, "td");
        f.Html.OpenWith(OUT, "td", "class=\"midnightbannerrightcell\"");
        var img2 = Str.New();
        ImageWithId(f, img2, "Hookup.png", "hookup");
        Indexes.GeneralLink(f, OUT, Str.Literal("standardlink"), url, img2);
        if (Str.Len(linkright) > 0)
        {
            var img3 = Str.New();
            ImageWithId(f, img3, "Hookright.png", "hookright");
            Indexes.GeneralLink(f, OUT, Str.Literal("standardlink"), linkright, img3);
        }
        f.Html.Close(OUT, "td");
        f.Html.Close(OUT, "tr");
        f.Html.Close(OUT, "table");
        f.Html.Close(OUT, "div");
    }

    public static void WriteJavascriptForContentsButtons(TextStream? OUT, CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        f.Html.OpenJavascript(OUT, false);
        f.WriteTo(OUT, "    function openExtra(id, imid) {\n");
        f.WriteTo(OUT, "        document.getElementById(id).style.display = 'block';\n");
        f.WriteTo(OUT, "        document.getElementById(imid).src = '");
        ExtraIcon(f, OUT, "extraclose");
        f.WriteTo(OUT, "';\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "    function closeExtra(id, imid) {\n");
        f.WriteTo(OUT, "        document.getElementById(id).style.display = 'none';\n");
        f.WriteTo(OUT, "        document.getElementById(imid).src = '");
        ExtraIcon(f, OUT, "extra");
        f.WriteTo(OUT, "';\n");
        f.WriteTo(OUT, "    }\n");
        var volumes = new CdVolume?[2];
        var counts = new int[2];
        var column = 0;
        foreach (var V in cd.Volumes)
        {
            counts[column] = ChapterCount(V);
            volumes[column++] = V;
            if (column == 2) break;
        }
        for (column = 0; column < 2; column++)
            if (volumes[column] is { } V)
            {
                f.WriteTo(OUT, "    function showExtra%S() {\n", V.Label);
                f.WriteTo(OUT, "        if (document.getElementById('plus%S').src.indexOf('", V.Label);
                ExtraIcon(f, OUT, "extrab");
                f.WriteTo(OUT, "') >= 0) {\n");
                for (var i = 0; i < counts[column]; i++)
                {
                    var bn = column * 1000 + i;
                    f.WriteTo(OUT, "            openExtra('extra%d', 'plus%d');\n", bn, bn);
                }
                f.WriteTo(OUT, "            document.getElementById('plus%S').src = '", V.Label);
                ExtraIcon(f, OUT, "extracloseb");
                f.WriteTo(OUT, "';\n");
                f.WriteTo(OUT, "        } else {\n");
                for (var i = 0; i < counts[column]; i++)
                {
                    var bn = column * 1000 + i;
                    f.WriteTo(OUT, "            closeExtra('extra%d', 'plus%d');\n", bn, bn);
                }
                f.WriteTo(OUT, "            document.getElementById('plus%S').src = '", V.Label);
                ExtraIcon(f, OUT, "extrab");
                f.WriteTo(OUT, "';\n");
                f.WriteTo(OUT, "        }\n");
                f.WriteTo(OUT, "\t}\n");
            }
        f.Html.CloseJavascript(OUT);
    }

    public static int ChapterCount(CdVolume V) => ChapterCountR(V.VolumeItem, 0);

    private static int ChapterCountR(MarkdownItem? md, int count)
    {
        if (md is not null)
        {
            if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 1) count++;
            if (md.Type == Mit.Material) return count;
            for (var ch = md.Down; ch is not null; ch = ch.Next)
                count = ChapterCountR(ch, count);
        }
        return count;
    }
}
