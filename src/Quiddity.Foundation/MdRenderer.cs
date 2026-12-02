// Ported from inweb, foundation module: Chapter 5/Markdown Rendering.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>Rendering Markdown trees as HTML (upstream's <c>MDRenderer::</c>).</summary>
/// <remarks>
/// <para>The <c>mode</c> passed down through the tree is a bitmap of <see cref="MdrMode"/>
/// values. The <c>state</c> is opaque here: upstream's literate module passes its weave
/// order through it.</para>
/// <para>Upstream renders some items differently when the literate module is present
/// (<c>#ifdef LITERATE_MODULE</c>). Those points are the hook properties below; while
/// they are unset, rendering is exactly that of upstream without the literate module.</para>
/// </remarks>
public sealed class MdRenderer(Markdown md)
{
    private FoundationModule F => md.F;

    private Html H => md.F.Html;

    // ------------------------------------------------------------------------
    // Hooks for the literate module

    /// <summary>
    /// Renders an unordered list as a carousel of images, returning true if it did so
    /// (upstream's <c>HTMLWeaving::render_ul_as_carousel</c>); consulted when the
    /// variation supports text as images.
    /// </summary>
    public Func<TextStream?, int, object?, MarkdownItem, MarkdownVariation, bool>? RenderUlAsCarousel { get; set; }

    /// <summary>
    /// Renders a code block with syntax colouring, given its text and rendered language
    /// (upstream's <c>HTMLWeaving::render_code_block</c>); used in place of the default
    /// rendering when the variation supports Inweb syntax colouring.
    /// </summary>
    public Action<TextStream?, int, object?, TextStream?, TextStream>? RenderCodeBlock { get; set; }

    /// <summary>
    /// Resolves the address of an Inweb link, writing its URL and title and returning
    /// whether it resolved and whether it is external (upstream's
    /// <c>Colonies::resolve_reference_in_weave_order</c>). Without it, Inweb links
    /// render as nothing.
    /// </summary>
    public Func<object?, TextStream, TextStream, TextStream, (bool Resolved, bool External)>? ResolveInwebLink { get; set; }

    /// <summary>
    /// Renders an image as text, returning true if it did so (upstream's
    /// <c>HTMLWeaving::render_text_as_image</c>); consulted when the variation supports
    /// text as images.
    /// </summary>
    public Func<TextStream?, int, object?, TextStream, TextStream, bool>? RenderTextAsImage { get; set; }

    /// <summary>Notified of each image URI rendered with a state (upstream's <c>HTMLWeaving::notify_image</c>).</summary>
    public Action<object?, TextStream>? NotifyImage { get; set; }

    /// <summary>
    /// Renders TeX maths matter, given the TeX and whether it is displayed (upstream's
    /// <c>HTMLWeaving::render_maths</c>). Without it, maths renders as nothing.
    /// </summary>
    public Action<TextStream?, object?, TextStream, bool, bool>? RenderMaths { get; set; }

    // ------------------------------------------------------------------------
    // Rendering

    public void RenderExtended(TextStream? output, object? state, MarkdownItem? tree, MarkdownVariation? variation, int extraModes)
    {
        variation ??= md.Variations.CommonMark;
        var defaultMode = MdrMode.Tags | MdrMode.Escapes | extraModes;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.Entities)) defaultMode |= MdrMode.Entities;
        Recurse(output, state, tree, defaultMode, variation);
    }

    public void Recurse(TextStream? output, object? state, MarkdownItem? item, int mode, MarkdownVariation variation)
    {
        if (item is null) return;
        if (md.Variations.InterveneInRendering(variation, output, item, mode)) return;
        switch (item.Type)
        {
            case Mit.OrderedList: RenderOrderedList(output, state, item, mode, variation); break;
            case Mit.OrderedListItem: RenderListItem(output, state, item, mode, variation); break;
            case Mit.UnorderedList: RenderUnorderedList(output, state, item, mode, variation); break;
            case Mit.UnorderedListItem: RenderListItem(output, state, item, mode, variation); break;

            case Mit.BlockQuote:
                if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "blockquote");
                F.WriteTo(output, "\n");
                RecurseChildren(output, state, item, mode, variation);
                if ((mode & MdrMode.Tags) != 0) H.Close(output, "blockquote");
                break;
            case Mit.Alert: RenderAlert(output, state, item, mode, variation); break;

            case Mit.Paragraph:
                if ((mode & MdrMode.Tags) != 0 && (mode & MdrMode.ExistingPar) == 0) H.OpenTag(output, "p");
                mode &= ~MdrMode.ExistingPar;
                RecurseChildren(output, state, item, mode, variation);
                if ((mode & MdrMode.Tags) != 0) H.Close(output, "p");
                break;
            case Mit.Tickbox: RenderTickbox(output, item, mode); break;
            case Mit.Heading: RenderHeading(output, state, item, mode, variation); break;
            case Mit.CodeBlock: RenderCodeBlockItem(output, state, item, mode, variation); break;
            case Mit.Html: RenderRawHtmlBlock(output, item, variation); break;
            case Mit.Thematic:
                if ((mode & MdrMode.Tags) != 0) F.WriteTo(output, "<hr />\n");
                break;
            case Mit.Table: RenderTable(output, state, item, mode, variation); break;
            case Mit.Empty: break;

            case Mit.Plain:
                Slice(output, item, mode);
                break;
            case Mit.LineBreak:
                if ((mode & MdrMode.Tags) != 0) F.WriteTo(output, "<br />\n");
                break;
            case Mit.SoftBreak:
                Char(output, '\n', mode);
                break;
            case Mit.Emphasis:
                if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "em");
                RecurseChildren(output, state, item, mode, variation);
                if ((mode & MdrMode.Tags) != 0) H.Close(output, "em");
                break;
            case Mit.Strong:
                if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "strong");
                RecurseChildren(output, state, item, mode, variation);
                if ((mode & MdrMode.Tags) != 0) H.Close(output, "strong");
                break;
            case Mit.Strikethrough:
                if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "del");
                RecurseChildren(output, state, item, mode, variation);
                if ((mode & MdrMode.Tags) != 0) H.Close(output, "del");
                break;
            case Mit.Tex: RenderMathsMatter(output, state, item, variation); break;
            case Mit.DisplayedTex: RenderMathsMatter(output, state, item, variation); break;
            case Mit.InwebLink: RenderInwebLink(output, state, item, variation); break;
            case Mit.Code:
                if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "code");
                mode &= ~MdrMode.Escapes;
                mode &= ~MdrMode.Entities;
                Slice(output, item, mode);
                if ((mode & MdrMode.Tags) != 0) H.Close(output, "code");
                break;

            case Mit.EmailAutolink:
            case Mit.XmppAutolink:
                {
                    TextStream? suppliedScheme = null;
                    if (Markdown.GetAddProtocolState(item))
                        suppliedScheme = Str.Literal(item.Type == Mit.XmppAutolink ? "xmpp:" : "mailto:");
                    RenderAutolink(output, item, mode, suppliedScheme);
                    break;
                }
            case Mit.UriAutolink:
                {
                    TextStream? suppliedScheme = null;
                    if (Markdown.GetAddProtocolState(item)) suppliedScheme = Str.Literal("http://");
                    RenderAutolink(output, item, mode, suppliedScheme);
                    break;
                }
            case Mit.InlineHtml:
                mode |= MdrMode.Raw;
                if (Markdown.GetFilteredState(item)) mode |= MdrMode.Filtered;
                mode &= ~MdrMode.Escapes;
                mode &= ~MdrMode.Entities;
                Slice(output, item, mode);
                break;

            case Mit.Link: RenderLink(output, state, item, mode, variation); break;
            case Mit.Image: RenderImage(output, state, item, mode, variation); break;
            case Mit.LinkDest:
                mode |= MdrMode.Uri;
                Slice(output, item.Down, mode);
                break;
            case Mit.LinkTitle: RecurseChildren(output, state, item, mode, variation); break;

            case Mit.FootnoteBody: RenderFootnoteBody(output, state, item, mode, variation); break;

            default: RecurseChildren(output, state, item, mode, variation); break;
        }
    }

    /// <summary>Renders the children of an item; only the first may render onto an existing paragraph.</summary>
    private void RecurseChildren(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var m = mode;
        for (var c = item.Down; c is not null; c = c.Next)
        {
            Recurse(output, state, c, m, variation);
            m &= ~MdrMode.ExistingPar;
        }
    }

    private void RenderOrderedList(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        if ((mode & MdrMode.Tags) != 0)
        {
            var start = Markdown.GetItemNumber(item.Down);
            if (start != 1) H.OpenWith(output, "ol", "start=\"%d\"", start);
            else H.OpenTag(output, "ol");
        }
        F.WriteTo(output, "\n");
        RecurseThroughList(output, state, item, mode, variation);
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "ol");
        F.WriteTo(output, "\n");
    }

    private void RenderUnorderedList(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var skipUlRendering = false;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.TextAsImages) && RenderUlAsCarousel is not null)
            skipUlRendering = RenderUlAsCarousel(output, mode, state, item, variation);
        if (!skipUlRendering)
        {
            if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "ul");
            F.WriteTo(output, "\n");
            RecurseThroughList(output, state, item, mode, variation);
            if ((mode & MdrMode.Tags) != 0) H.Close(output, "ul");
            F.WriteTo(output, "\n");
        }
    }

    /// <summary>A list is loose if white space follows any item but the last, or any block within one but the last.</summary>
    private void RecurseThroughList(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        mode &= ~MdrMode.Loose;
        for (var ch = item.Down; ch is not null; ch = ch.Next)
        {
            if (ch.Next is not null && ch.WhitespaceFollows) mode |= MdrMode.Loose;
            for (var gch = ch.Down; gch is not null; gch = gch.Next)
                if (gch.Next is not null && gch.WhitespaceFollows) mode |= MdrMode.Loose;
        }
        RecurseChildren(output, state, item, mode, variation);
    }

    private void RenderListItem(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "li");
        var nlIssued = false;
        for (var ch = item.Down; ch is not null; ch = ch.Next)
        {
            if ((mode & MdrMode.Loose) == 0 && ch.Type == Mit.Paragraph)
            {
                for (var gch = ch.Down; gch is not null; gch = gch.Next) Recurse(output, state, gch, mode, variation);
            }
            else
            {
                if (!nlIssued)
                {
                    nlIssued = true;
                    F.WriteTo(output, "\n");
                }
                Recurse(output, state, ch, mode, variation);
            }
        }
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "li");
        F.WriteTo(output, "\n");
    }

    private void RenderAlert(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var type = Markdown.GetAlertType(item);
        if ((mode & MdrMode.Tags) != 0)
        {
            switch (type)
            {
                case GhAlertForm.Note: H.OpenWith(output, "blockquote", "class=\"alertnote\""); break;
                case GhAlertForm.Tip: H.OpenWith(output, "blockquote", "class=\"alerttip\""); break;
                case GhAlertForm.Important: H.OpenWith(output, "blockquote", "class=\"alertimportant\""); break;
                case GhAlertForm.Warning: H.OpenWith(output, "blockquote", "class=\"alertwarning\""); break;
                case GhAlertForm.Caution: H.OpenWith(output, "blockquote", "class=\"alertcaution\""); break;
            }
        }
        F.WriteTo(output, "\n");
        if ((mode & MdrMode.Tags) != 0) H.OpenWith(output, "p", "class=\"alertheading\"");
        switch (type)
        {
            case GhAlertForm.Note: F.WriteTo(output, "%c Note", 0x24D8); break;
            case GhAlertForm.Tip: F.WriteTo(output, "%c Tip", 0x2602); break;
            case GhAlertForm.Important: F.WriteTo(output, "%c Important", 0x261E); break;
            case GhAlertForm.Warning: F.WriteTo(output, "%c Warning", 0x26A0); break;
            case GhAlertForm.Caution: F.WriteTo(output, "%c Caution", 0x26A0); break;
        }
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "p");
        RecurseChildren(output, state, item, mode, variation);
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "blockquote");
    }

    private void RenderTickbox(TextStream? output, MarkdownItem item, int mode)
    {
        if ((mode & MdrMode.Tags) == 0) return;
        if (Markdown.GetTickState(item)) F.WriteTo(output, "<input checked=\"\" disabled=\"\" type=\"checkbox\"> ");
        else F.WriteTo(output, "<input disabled=\"\" type=\"checkbox\"> ");
    }

    private void RenderHeading(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var h = Markdown.GetHeadingLevel(item) switch
        {
            1 => "h1",
            2 => "h2",
            3 => "h3",
            4 => "h4",
            5 => "h5",
            6 => "h6",
            _ => "p",
        };
        if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, h);
        var anchor = Streams.NewInMemory();
        var url = MarkdownVariations.UrlForHeading(item);
        for (var i = 0; i < Str.Len(url); i++)
            if (Str.GetAt(url, i) == '#')
                for (i++; i < Str.Len(url); i++)
                    Streams.PutC(Str.GetAt(url, i), anchor);
        if (Str.Len(anchor) > 0) H.OpenWith(output, "span", "id=%S", anchor);
        RecurseChildren(output, state, item, mode, variation);
        if (Str.Len(anchor) > 0) H.Close(output, "span");
        if ((mode & MdrMode.Tags) != 0) H.Close(output, h);
        F.WriteTo(output, "\n");
    }

    /// <summary>
    /// The first word of a fenced code block's info string is its language, rendered
    /// with entities but not escapes; the body respects neither. As upstream, rendering
    /// reuses the item's slice fields.
    /// </summary>
    private void RenderCodeBlockItem(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        mode = mode & ~MdrMode.Escapes & ~MdrMode.Entities;
        var language = Streams.NewInMemory();
        for (var i = 0; i < Str.Len(item.InfoString); i++)
        {
            var c = Str.GetAt(item.InfoString, i);
            if (c is ' ' or '\t') break;
            Streams.PutC(c, language);
        }
        var languageRendered = Streams.NewInMemory();
        if (Str.Len(language) > 0)
        {
            item.SlicedFrom = language;
            item.From = 0;
            item.To = Str.Len(language) - 1;
            if (MarkdownVariations.Supports(variation, MarkdownFeatures.Entities)) Slice(languageRendered, item, mode | MdrMode.Entities);
            else Slice(languageRendered, item, mode);
        }
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.InwebSyntaxColouring) && RenderCodeBlock is not null)
        {
            RenderCodeBlock(output, mode, state, item.Stashed, languageRendered);
            return;
        }
        if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "pre");
        if (Str.Len(languageRendered) > 0)
        {
            if ((mode & MdrMode.Tags) != 0) H.OpenWith(output, "code", "class=\"language-%S\"", languageRendered);
        }
        else if ((mode & MdrMode.Tags) != 0)
        {
            H.OpenTag(output, "code");
        }
        item.SlicedFrom = item.Stashed;
        item.From = 0;
        item.To = Str.Len(item.SlicedFrom) - 1;
        Slice(output, item, mode);
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "code");
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "pre");
        F.WriteTo(output, "\n");
    }

    private void RenderRawHtmlBlock(TextStream? output, MarkdownItem item, MarkdownVariation variation)
    {
        if (!MarkdownVariations.Supports(variation, MarkdownFeatures.DisallowedRawHtml))
        {
            F.WriteTo(output, "%S", item.Stashed);
            return;
        }
        for (var i = 0; i < Str.Len(item.Stashed); i++)
        {
            if (Str.GetAt(item.Stashed, i) == '<')
            {
                var tag = Streams.NewInMemory();
                for (var j = i + 1; j < Str.Len(item.Stashed); j++)
                {
                    if (!Characters.IsAsciiLetter(Str.GetAt(item.Stashed, j))) break;
                    Streams.PutC(Str.GetAt(item.Stashed, j), tag);
                }
                if (Markdown.TagShouldBeFiltered(tag)) F.WriteTo(output, "&lt;");
                else Streams.PutC('<', output);
            }
            else
            {
                Streams.PutC(Str.GetAt(item.Stashed, i), output);
            }
        }
    }

    private void RenderTable(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var alignmentMarkers = item.Down;
        if (alignmentMarkers is null) return;
        var rowCount = 0;
        for (var r = alignmentMarkers.Next; r is not null; r = r.Next) rowCount++;
        if (rowCount == 0) return;
        F.WriteTo(output, "<table>\n");
        F.WriteTo(output, "<thead>\n");
        var row = alignmentMarkers.Next;
        F.WriteTo(output, "<tr>\n");
        for (MarkdownItem? cell = row!.Down, top = alignmentMarkers.Down; cell is not null; cell = cell.Next, top = top!.Next)
        {
            switch (Markdown.GetAlignment(top))
            {
                case 0: F.WriteTo(output, "<th>"); break;
                case 1: F.WriteTo(output, "<th align=\"left\">"); break;
                case 2: F.WriteTo(output, "<th align=\"right\">"); break;
                case 3: F.WriteTo(output, "<th align=\"center\">"); break;
            }
            if (cell.Down is not null) Recurse(output, state, cell.Down, mode, variation);
            F.WriteTo(output, "</th>\n");
        }
        F.WriteTo(output, "</tr>\n");
        row = row.Next;
        F.WriteTo(output, "</thead>\n");
        if (rowCount > 1)
        {
            F.WriteTo(output, "<tbody>\n");
            while (row is not null)
            {
                F.WriteTo(output, "<tr>\n");
                for (MarkdownItem? cell = row.Down, top = alignmentMarkers.Down; cell is not null; cell = cell.Next, top = top!.Next)
                {
                    switch (Markdown.GetAlignment(top))
                    {
                        case 0: F.WriteTo(output, "<td>"); break;
                        case 1: F.WriteTo(output, "<td align=\"left\">"); break;
                        case 2: F.WriteTo(output, "<td align=\"right\">"); break;
                        case 3: F.WriteTo(output, "<td align=\"center\">"); break;
                    }
                    if (cell.Down is not null) Recurse(output, state, cell.Down, mode, variation);
                    F.WriteTo(output, "</td>\n");
                }
                F.WriteTo(output, "</tr>\n");
                row = row.Next;
            }
            F.WriteTo(output, "</tbody>\n");
        }
        F.WriteTo(output, "</table>\n");
    }

    private void RenderAutolink(TextStream? output, MarkdownItem item, int mode, TextStream? suppliedScheme)
    {
        var address = Streams.NewInMemory();
        Slice(address, item, (mode & ~MdrMode.Escapes) | MdrMode.Uri);
        if ((mode & MdrMode.Tags) != 0) H.OpenWith(output, "a", "href=\"%S%S\"", suppliedScheme, address);
        Slice(output, item, mode & ~MdrMode.Escapes);
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "a");
    }

    /// <summary>Collects a link's or image's destination and title from the items after its first child.</summary>
    private void DestinationAndTitle(TextStream uri, TextStream title, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var second = item.Down!.Next;
        if (second is null) return;
        if (second.Type == Mit.LinkDest)
        {
            Recurse(uri, state, second, mode, variation);
            if (second.Next is { Type: Mit.LinkTitle }) Recurse(title, state, second.Next, mode, variation);
        }
        else if (second.Type == Mit.LinkTitle)
        {
            Recurse(title, state, second, mode, variation);
        }
    }

    private void RenderLink(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var uri = Streams.NewInMemory();
        var title = Streams.NewInMemory();
        if (item.Details > 0) F.WriteTo(uri, "#fn:%d", item.Details);
        else DestinationAndTitle(uri, title, state, item, mode, variation);
        if (item.Details > 0)
        {
            if ((mode & MdrMode.Tags) != 0) H.OpenWith(output, "sup", "id=\"fnred:%d\"", item.Details);
            if ((mode & MdrMode.Tags) != 0) H.OpenWith(output, "a", "href=\"%S\" rel=\"footnote\"", uri);
        }
        else if (Str.Len(title) > 0)
        {
            if ((mode & MdrMode.Tags) != 0) H.OpenWith(output, "a", "href=\"%S\" title=\"%S\"", uri, title);
        }
        else if ((mode & MdrMode.Tags) != 0)
        {
            H.OpenWith(output, "a", "href=\"%S\"", uri);
        }
        Recurse(output, state, item.Down, mode, variation);
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "a");
        if (item.Details > 0 && (mode & MdrMode.Tags) != 0) H.Close(output, "sup");
    }

    private void RenderInwebLink(TextStream? output, object? state, MarkdownItem item, MarkdownVariation variation)
    {
        if (ResolveInwebLink is null) return;
        var address = Streams.NewInMemory();
        Recurse(address, state, item.Down, MdrMode.Raw, variation);
        var url = Streams.NewInMemory();
        var title = Streams.NewInMemory();
        var (resolved, external) = ResolveInwebLink(state, url, title, address);
        if (resolved)
        {
            H.BeginLinkWithClass(output, Str.Literal(external ? "external" : "internal"), url);
            F.WriteTo(output, "%S", title);
            H.EndLink(output);
        }
        else
        {
            H.OpenTag(output, "b");
            F.WriteTo(output, "[Unresolved link: %S]", address);
            H.Close(output, "b");
        }
    }

    private void RenderImage(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var uri = Streams.NewInMemory();
        var title = Streams.NewInMemory();
        var alt = Streams.NewInMemory();
        DestinationAndTitle(uri, title, state, item, mode, variation);
        Recurse(alt, state, item.Down, mode & ~MdrMode.Tags, variation);
        var skipImageRendering = false;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.TextAsImages) && RenderTextAsImage is not null)
            skipImageRendering = RenderTextAsImage(output, mode, state, alt, uri);
        if (skipImageRendering) return;

        int w = -1, h = -1;
        if (state is not null)
        {
            // A URI ending @W, @WxH or @xH gives dimensions.
            var j = 0;
            for (var i = 1; i < Str.Len(uri) - 1; i++)
                if (Str.GetAt(uri, i) == '@') j = i;
            if (j > 0)
            {
                var x = 0;
                for (var i = j + 1; i < Str.Len(uri); i++)
                    if (Str.GetAt(uri, i) == 'x') x = i;
                var bad = false;
                for (var i = j + 1; i < Str.Len(uri); i++)
                    if (i != x && !Characters.IsDigit(Str.GetAt(uri, i))) bad = true;
                if (!bad)
                {
                    if (x > 0)
                    {
                        if (x > j + 1) w = Str.Atoi(uri, j + 1);
                        if (x < Str.Len(uri) - 1) h = Str.Atoi(uri, x + 1);
                    }
                    else
                    {
                        w = Str.Atoi(uri, j + 1);
                    }
                    Str.Truncate(uri, j);
                }
            }
            NotifyImage?.Invoke(state, uri);
        }
        if ((mode & MdrMode.Tags) == 0)
        {
            F.WriteTo(output, "%S", alt);
        }
        else if (Str.Len(title) > 0)
        {
            if (w > 0 && h > 0) H.TagWith(output, "img", "src=\"%S\" alt=\"%S\" title=\"%S\" width=\"%d\" height=\"%d\" /", uri, alt, title, w, h);
            else if (w > 0) H.TagWith(output, "img", "src=\"%S\" alt=\"%S\" title=\"%S\" width=\"%d\" /", uri, alt, title, w);
            else if (h > 0) H.TagWith(output, "img", "src=\"%S\" alt=\"%S\" title=\"%S\" height=\"%d\" /", uri, alt, title, h);
            else H.TagWith(output, "img", "src=\"%S\" alt=\"%S\" title=\"%S\" /", uri, alt, title);
        }
        else
        {
            if (w > 0 && h > 0) H.TagWith(output, "img", "src=\"%S\" alt=\"%S\" width=\"%d\" height=\"%d\" /", uri, alt, w, h);
            else if (w > 0) H.TagWith(output, "img", "src=\"%S\" alt=\"%S\" width=\"%d\" /", uri, alt, w);
            else if (h > 0) H.TagWith(output, "img", "src=\"%S\" alt=\"%S\" height=\"%d\" /", uri, alt, h);
            else H.TagWith(output, "img", "src=\"%S\" alt=\"%S\" /", uri, alt);
        }
    }

    private void RenderMathsMatter(TextStream? output, object? state, MarkdownItem item, MarkdownVariation variation)
    {
        var tex = Streams.NewInMemory();
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.AltTex))
        {
            var m = MdrMode.Raw;
            for (var c = item.Down; c is not null; c = c.Next)
            {
                Recurse(tex, state, c, m, variation);
                m &= ~MdrMode.ExistingPar;
            }
        }
        else
        {
            for (var i = item.From; i <= item.To; i++) Streams.PutC(Markdown.GetAt(item, i), tex);
        }
        RenderMaths?.Invoke(output, state, tex, false, item.Type == Mit.DisplayedTex);
    }

    private void RenderFootnoteBody(TextStream? output, object? state, MarkdownItem item, int mode, MarkdownVariation variation)
    {
        var displayedNumber = item.Details;
        var tags = (mode & MdrMode.Tags) != 0;
        if (displayedNumber == 1) H.OpenWith(output, "ul", "class=\"inwebfootnotetexts\"");
        if (tags) H.OpenWith(output, "li", "class=\"footnote\" id=\"fn:%d\"", item.Details);
        if (tags) H.OpenWith(output, "p", "class=\"inwebfootnote\"");
        if (tags) H.OpenWith(output, "sup", "id=\"fnref:%d\"", item.Details);
        if (tags) H.OpenWith(output, "a", "href=\"#fn:%d\" rel=\"footnote\"", item.Details);
        F.WriteTo(output, "%d", displayedNumber);
        if (tags) H.Close(output, "a");
        if (tags) H.Close(output, "sup");
        F.WriteTo(output, "\n");
        var rFrom = item.Down;
        var reopenForReturnMarker = false;
        if (rFrom is { Type: Mit.Paragraph })
        {
            Recurse(output, state, rFrom.Down, mode, variation);
            rFrom = rFrom.Next;
            if (rFrom is not null)
            {
                if (tags) H.Close(output, "p");
                reopenForReturnMarker = true;
            }
        }
        var m = mode;
        for (var c = rFrom; c is not null; c = c.Next)
        {
            Recurse(output, state, c, m, variation);
            m &= ~MdrMode.ExistingPar;
        }
        if (reopenForReturnMarker && tags) H.Close(output, "p");
        if (tags) H.OpenWith(output, "a", "href=\"#fnref:%d\" title=\"return to text\"", item.Details);
        F.WriteTo(output, " &#x21A9;");
        if (tags) H.Close(output, "a");
        if (tags) H.Close(output, "p");
        if (tags) H.Close(output, "li");
        if ((item.Next is null || item.Next.Type != Mit.FootnoteBody) && tags) H.Close(output, "ul");
        F.WriteTo(output, "\n");
    }

    // ------------------------------------------------------------------------
    // Text

    /// <summary>
    /// Renders the slice of text in an inline item. With escapes, backslash before ASCII
    /// punctuation gives that character; with entities, a valid entity ending in a
    /// semicolon gives the characters it stands for.
    /// </summary>
    public void Slice(TextStream? output, MarkdownItem? item, int mode)
    {
        if (item is null) return;
        var angles = 0;
        for (var i = item.From; i <= item.To; i++)
        {
            var c = Markdown.GetAt(item, i);
            if ((mode & MdrMode.Escapes) != 0 && c == '\\' && i < item.To && Characters.IsAsciiPunctuation(Markdown.GetAt(item, i + 1)))
            {
                c = Markdown.GetAt(item, ++i);
            }
            else if ((mode & MdrMode.Entities) != 0 && c == '&' && i + 2 <= item.To)
            {
                var at = i;
                var entity = Streams.NewInMemory();
                var d = c;
                while (d != 0 && d != ';')
                {
                    if (at > item.To) break;
                    d = Markdown.GetAt(item, at++);
                    Streams.PutC(d, entity);
                }
                if (d == ';')
                {
                    uint a = 0, b = 0;
                    if (HtmlEntities.Parse(entity, ref a, ref b))
                    {
                        if (a == 0) a = 0xFFFD;
                        Char(output, a, mode);
                        if (b != 0) Char(output, b, mode);
                        i = at - 1;
                        continue;
                    }
                }
            }
            if (c == '<' && angles++ == 0 && (mode & MdrMode.Filtered) != 0) Char(output, c, 0);
            else Char(output, c, mode);
        }
    }

    public void Stream(TextStream? output, TextStream? stream, int mode)
    {
        for (var i = 0; i < Str.Len(stream); i++) Char(output, Str.GetAt(stream, i), mode);
    }

    /// <summary>Renders one character raw, as part of a URI, or as HTML text, according to the mode.</summary>
    public void Char(TextStream? output, uint c, int mode)
    {
        if ((mode & MdrMode.ToLower) != 0) c = Characters.ToLower(c);
        if ((mode & MdrMode.Raw) != 0)
        {
            Streams.PutC(c, output);
        }
        else if ((mode & MdrMode.Uri) != 0)
        {
            if (c >= 0x10000)
            {
                UriHex(output, 0xF0 + (uint)(byte)(c >> 18));
                UriHex(output, 0x80 + (uint)(byte)((c >> 12) & 0x3F));
                UriHex(output, 0x80 + (uint)(byte)((c >> 6) & 0x3F));
                UriHex(output, 0x80 + (uint)(byte)(c & 0x3F));
            }
            else if (c >= 0x800)
            {
                UriHex(output, 0xE0 + (uint)(byte)(c >> 12));
                UriHex(output, 0x80 + (uint)(byte)((c >> 6) & 0x3F));
                UriHex(output, 0x80 + (uint)(byte)(c & 0x3F));
            }
            else if (c >= 0x80)
            {
                UriHex(output, 0xC0 + (uint)(byte)(c >> 6));
                UriHex(output, 0x80 + (uint)(byte)(c & 0x3F));
            }
            else
            {
                switch (c)
                {
                    case '<': F.WriteTo(output, "&lt;"); break;
                    case '&': F.WriteTo(output, "&amp;"); break;
                    case '>': F.WriteTo(output, "&gt;"); break;
                    case '[': case '\\': case '"': case ']': case '`': case ' ': UriHex(output, (uint)(byte)c); break;
                    default: Streams.PutC(c, output); break;
                }
            }
        }
        else
        {
            switch (c)
            {
                case '<': F.WriteTo(output, "&lt;"); break;
                case '&': F.WriteTo(output, "&amp;"); break;
                case '>': F.WriteTo(output, "&gt;"); break;
                case '"': F.WriteTo(output, "&quot;"); break;
                default: Streams.PutC(c, output); break;
            }
        }
    }

    /// <summary>A percent-escape with upper-case hexadecimal, as CommonMark prefers (upstream's <c>MARKDOWN_URI_HEX</c>).</summary>
    private static void UriHex(TextStream? output, uint z)
    {
        Streams.PutC('%', output);
        HexDigit(output, z >> 4);
        HexDigit(output, z & 0x0F);
    }

    public static void HexDigit(TextStream? output, uint x)
    {
        x %= 16;
        if (x < 10) Streams.PutC('0' + x, output);
        else Streams.PutC('A' + (x - 10), output);
    }
}
