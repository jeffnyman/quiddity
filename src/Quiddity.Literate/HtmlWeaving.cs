// Ported from inweb, literate module: Chapter 5/HTML Formats.w (the parts the Inform tools can reach)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// The parts of HTML weaving that foundation's Markdown renderer calls (upstream's
/// <c>HTMLWeaving::</c>), installed as its hooks by <see cref="InstallMarkdownHooks"/>.
/// </summary>
/// <remarks>
/// Upstream passes these functions the <c>weave_order</c> being woven, as the renderer's
/// state. Weave orders are made only by the weaver (<c>Swarm::weave_subset_inner</c>),
/// which the Inform tools never run, so in them the state is always null. Where upstream
/// then dereferences the null weave order, and so would crash, Quiddity reports an
/// internal error; a non-null state, which nothing in Quiddity can supply, is also an
/// internal error.
/// </remarks>
public sealed class HtmlWeaving(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    private Html H => F.Html;

    /// <summary>Installs the hooks which upstream's foundation calls when the literate module is present.</summary>
    public void InstallMarkdownHooks()
    {
        var renderer = F.Markdown.Renderer;
        renderer.RenderUlAsCarousel = RenderUlAsCarousel;
        renderer.RenderCodeBlock = RenderCodeBlock;
        renderer.ResolveInwebLink = ResolveInwebLink;
        renderer.RenderTextAsImage = RenderTextAsImage;
        renderer.NotifyImage = NotifyImage;
        renderer.RenderMaths = RenderMaths;
    }

    private static Exception NoWeaveOrder(string function) =>
        new InternalErrorException($"{function} needs a weave order, and the weaver is not part of Quiddity");

    private static void RequireNoState(object? state, string function)
    {
        if (state is not null) throw NoWeaveOrder(function);
    }

    /// <summary>Upstream's <c>HTMLWeaving::notify_image</c>, which dereferences its weave order.</summary>
    public void NotifyImage(object? state, TextStream image)
    {
        if (Str.IncludesCharacter(image, '/')) return;
        if (Str.IncludesCharacter(image, '\\')) return;
        throw NoWeaveOrder("HTMLWeaving::notify_image");
    }

    public void RenderMaths(TextStream? output, object? state, TextStream content, bool plain, bool displayed)
    {
        RequireNoState(state, "HTMLWeaving::render_maths");
        // With no weave order there is no pattern, and so no mathematics plugin.
        TextStream? pluginName = null;
        if (Str.Len(pluginName) == 0 || plain)
        {
            var r = Str.New();
            lit.TeXUtilities.RemoveMathMode(r, content);
            EscapeText(output, r);
        }
    }

    public void EscapeText(TextStream? output, TextStream? id)
    {
        for (var i = 0; i < Str.Len(id); i++)
        {
            var c = Str.GetAt(id, i);
            if (c == '&') F.WriteTo(output, "&amp;");
            else if (c == '<') F.WriteTo(output, "&lt;");
            else if (c == '>') F.WriteTo(output, "&gt;");
            else Streams.PutC(c, output);
        }
    }

    /// <summary>Upstream's <c>HTMLWeaving::render_code_block</c>, which begins by dereferencing its weave order.</summary>
    public void RenderCodeBlock(TextStream? output, int mode, object? state, TextStream? code, TextStream languageRendered) =>
        throw NoWeaveOrder("HTMLWeaving::render_code_block");

    /// <summary>
    /// Upstream's <c>Colonies::resolve_reference_in_weave_order</c>: resolves a link with
    /// no colony, web, file or line, since there is no weave order.
    /// </summary>
    public (bool Resolved, bool External) ResolveInwebLink(object? state, TextStream url, TextStream title, TextStream text)
    {
        RequireNoState(state, "Colonies::resolve_reference_in_weave_order");
        var r = lit.Colonies.ResolveReferenceInWeave(null, url, title, null, text, null, null, out var ext);
        return (r, ext);
    }

    /// <summary>
    /// Upstream's <c>HTMLWeaving::render_text_as_image</c>: an image whose description asks
    /// for special treatment is rendered from its weave order (dereferenced at once);
    /// any other image is rendered as usual.
    /// </summary>
    public bool RenderTextAsImage(TextStream? output, int mode, object? state, TextStream desc, TextStream path)
    {
        var mr = new MatchResults();
        TextStream? @as = null;
        if (Regexp.Match(mr, desc, "text as (%c+)")) @as = mr.Exp[0];
        if (Str.Eq(desc, Str.Literal("text"))) @as = Str.Literal("None");
        if (@as is not null) throw NoWeaveOrder("HTMLWeaving::render_text_as_image");
        if (Regexp.Match(mr, desc, "download: (%c+)") ||
            Str.EqInsensitive(desc, Str.Literal("HTML")) ||
            Str.Eq(desc, Str.Literal("video")) ||
            Regexp.Match(mr, desc, "video at (%d+) by (%d+)") ||
            Regexp.Match(mr, desc, "video at width (%d+)") ||
            Regexp.Match(mr, desc, "video at height (%d+)") ||
            Regexp.Match(mr, desc, "embedded (%c+) audio") ||
            Regexp.Match(mr, desc, "embedded (%c+) video") ||
            Regexp.Match(mr, desc, "embedded (%c+) audio at (%d+) by (%d+)") ||
            Regexp.Match(mr, desc, "embedded (%c+) video at (%d+) by (%d+)") ||
            Regexp.Match(mr, desc, "embedded (%c+) audio at height (%d+)") ||
            Regexp.Match(mr, desc, "embedded (%c+) video at height (%d+)") ||
            Regexp.Match(mr, desc, "embedded (%c+) audio at width (%d+)") ||
            Regexp.Match(mr, desc, "embedded (%c+) video at width (%d+)") ||
            Str.Eq(desc, Str.Literal("audio")))
            throw NoWeaveOrder("HTMLWeaving::render_text_as_image");
        return false;
    }

    /// <summary>
    /// Upstream's <c>HTMLWeaving::caption</c>: whether a list item is a carousel slide, and
    /// if so where its caption goes (0 on the slide, -1 below, 1 above).
    /// </summary>
    public static bool Caption(MatchResults mr, MarkdownItem item, ref int pos)
    {
        if (item.Type == Mit.UnorderedListItem && item.Down is not null && item.Down.Type == Mit.Paragraph)
        {
            if (Regexp.Match(mr, item.Down.Stashed, "%(carousel%)")) { pos = 0; return true; }
            if (Regexp.Match(mr, item.Down.Stashed, "%(carousel \"(%c+)\"%)")) { pos = 0; return true; }
            if (Regexp.Match(mr, item.Down.Stashed, "%(carousel \"(%c+)\" captioned below%)")) { pos = -1; return true; }
            if (Regexp.Match(mr, item.Down.Stashed, "%(carousel \"(%c+)\" captioned above%)")) { pos = 1; return true; }
        }
        return false;
    }

    /// <summary>
    /// Upstream's <c>HTMLWeaving::render_ul_as_carousel</c>: a list all of whose items are
    /// carousel slides is rendered as a carousel, which needs the weave order.
    /// </summary>
    public bool RenderUlAsCarousel(TextStream? output, int mode, object? state, MarkdownItem md, MarkdownVariation variation)
    {
        var mr = new MatchResults();
        var unused = 0;
        for (var item = md.Down; item is not null; item = item.Next)
            if (Caption(mr, item, ref unused) == false)
                return false;
        if (md.Down is not null) throw NoWeaveOrder("HTMLWeaving::render_carousel_top");
        return true;
    }
}
