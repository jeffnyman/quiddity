// Ported from inweb, foundation module: Chapter 5/Inform-Flavoured Markdown.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>An example embedded in Inform documentation (upstream's <c>IFM_example</c>).</summary>
public sealed class IfmExample
{
    public TextStream? Name;
    public TextStream? Description;
    public MarkdownItem? Header;
    public MarkdownItem? SecondaryHeader;
    public MarkdownItem? Cue;
    public MarkdownItem? SecondaryCue;
    public TextStream? PrimaryLabel;
    public TextStream? SecondaryLabel;

    /// <summary>The difficulty rating, 0 to 4 stars.</summary>
    public int StarCount;

    public int Number;
    public TextStream Insignia = Str.New();
    public TextStream Url = Str.New();
    public TextStream ExIndex = Str.New();
    public TextStream ExSubtitle = Str.New();
}

/// <summary>
/// Inform-flavoured Markdown: GitHub-flavoured Markdown with the additions which
/// the Inform tools need for documentation (upstream's <c>InformFlavouredMarkdown::</c>).
/// </summary>
/// <remarks>
/// Upstream renders Inform code blocks with syntax colouring only when the literate
/// module is present (and adds paste buttons only when the html module is). Here those
/// modules are absent unless <see cref="CodeBlockRenderer"/> is installed, matching
/// upstream's foundation-only behavior, in which such code blocks render as nothing.
/// </remarks>
public sealed class InformFlavouredMarkdown(Markdown md)
{
    private readonly Markdown md = md;
    private MarkdownVariation? informFlavouredMarkdown;
    private Func<TextStream?, bool>? gatekeeper;
    private int uniqueDefnAnchorCount;

    /// <summary>
    /// Renders a code block, given its language (<c>inform</c>, <c>transcript</c>, or as
    /// declared in its info string). Upstream does this only when the literate module is
    /// present; that module installs this hook. When it is null, code blocks render as
    /// nothing, as in upstream's foundation-only build.
    /// </summary>
    public Action<TextStream?, MarkdownItem, TextStream, int>? CodeBlockRenderer { get; set; }

    /// <summary>
    /// Writes a paste button for the given code (upstream's <c>PasteButtons::paste_text_new_style</c>,
    /// which the code-block renderer calls when the html module is present; that module
    /// installs this hook). When it is null, no paste button is written.
    /// </summary>
    public Action<TextStream?, TextStream>? PasteTextNewStyle { get; set; }

    /// <summary>The Inform variation, created (with its features) on first use.</summary>
    public MarkdownVariation Variation()
    {
        if (informFlavouredMarkdown is not null) return informFlavouredMarkdown;
        var v = md.Variations.New(Str.Literal("Inform-flavoured Markdown"));
        informFlavouredMarkdown = v;

        MarkdownVariations.CopyFeaturesOf(v, md.Variations.GitHubFlavoredMarkdown);
        MarkdownVariations.RemoveFeature(v, MarkdownFeatures.HtmlBlocks);
        MarkdownVariations.RemoveFeature(v, MarkdownFeatures.InlineHtml);

        // Formatting errors
        var fe = md.Variations.NewFeature(Str.Literal("formatting errors"), MarkdownFeatures.FormattingErrors);
        MarkdownVariations.AddFeature(v, MarkdownFeatures.FormattingErrors);
        fe.Methods.Add(MarkdownMethods.RenderMarkdown, new RenderMarkdownMethod(RenderErrors));
        md.NewLeafBlockType(Mit.InformErrorMarker, "INFORM_ERROR_MARKER");

        // Old Indoc headings
        var oih = md.Variations.NewFeature(Str.Literal("old Indoc headings"), MarkdownFeatures.OldIndocHeadings);
        oih.Methods.Add(MarkdownMethods.PostPhaseI, new PostPhaseMarkdownMethod(OihInterveneAfterPhaseI));
        MarkdownVariations.AddFeature(v, MarkdownFeatures.OldIndocHeadings);

        // Descriptive headings
        var dh = md.Variations.NewFeature(Str.Literal("descriptive headings"), MarkdownFeatures.DescriptiveInformHeadings);
        dh.Methods.Add(MarkdownMethods.PostPhaseI, new PostPhaseMarkdownMethod(InformHeadingsInterveneAfterPhaseI));
        dh.Methods.Add(MarkdownMethods.RenderMarkdown, new RenderMarkdownMethod(RenderDescriptiveHeadings));
        MarkdownVariations.AddFeature(v, MarkdownFeatures.DescriptiveInformHeadings);

        // Embedded examples
        var ee = md.Variations.NewFeature(Str.Literal("embedded examples"), MarkdownFeatures.EmbeddedExamples);
        ee.Methods.Add(MarkdownMethods.PostPhaseI, new PostPhaseMarkdownMethod(EeInterveneAfterPhaseI));
        ee.Methods.Add(MarkdownMethods.RenderMarkdown, new RenderMarkdownMethod(EeRender));
        MarkdownVariations.AddFeature(v, MarkdownFeatures.EmbeddedExamples);
        md.NewContainerBlockType(Mit.InformExampleHeading, "INFORM_EXAMPLE_HEADING");

        // Paste buttons
        var pi = md.Variations.NewFeature(Str.Literal("paste buttons"), MarkdownFeatures.PasteButtons);
        pi.Methods.Add(MarkdownMethods.PostPhaseI, new PostPhaseMarkdownMethod(PasteButtonsInterveneAfterPhaseI));
        MarkdownVariations.AddFeature(v, MarkdownFeatures.PasteButtons);

        // Phrase definition boxes
        var pd = md.Variations.NewFeature(Str.Literal("phrase defn boxes"), MarkdownFeatures.PhraseDefnBoxes);
        pd.Methods.Add(MarkdownMethods.PostPhaseI, new PostPhaseMarkdownMethod(PdInterveneAfterPhaseI));
        pd.Methods.Add(MarkdownMethods.RenderMarkdown, new RenderMarkdownMethod(PdRender));
        MarkdownVariations.AddFeature(v, MarkdownFeatures.PhraseDefnBoxes);
        md.NewLeafBlockType(Mit.PhraseHeader, "PHRASE_HEADER");

        // Indexing marks
        md.Variations.NewFeature(Str.Literal("indexing marks"), MarkdownFeatures.IndexingMarks);
        MarkdownVariations.AddFeature(v, MarkdownFeatures.IndexingMarks);
        md.NewQuasiplainishInlineType(Mit.IndexMarker, "INDEX_MARKER");

        // Heading markers
        var hm = md.Variations.NewFeature(Str.Literal("heading markers"), MarkdownFeatures.HeadingMarkers);
        hm.Methods.Add(MarkdownMethods.PostPhaseI, new PostPhaseMarkdownMethod(HmInterveneAfterPhaseI));
        MarkdownVariations.AddFeature(v, MarkdownFeatures.HeadingMarkers);
        md.NewLeafBlockType(Mit.HeadingMarker, "HEADING_MARKER");

        // Paragraph gating
        var pg = md.Variations.NewFeature(Str.Literal("paragraph gating"), MarkdownFeatures.ParagraphGating);
        pg.Methods.Add(MarkdownMethods.PostPhaseI, new PostPhaseMarkdownMethod(PgInterveneAfterPhaseI));
        MarkdownVariations.AddFeature(v, MarkdownFeatures.ParagraphGating);
        pg.Methods.Add(MarkdownMethods.RenderMarkdown, new RenderMarkdownMethod(PgRender));
        md.NewContainerBlockType(Mit.Gate, "GATE");

        // Inform syntax-colouring
        var sc = md.Variations.NewFeature(Str.Literal("Inform syntax-colouring"), MarkdownFeatures.InformSyntaxColouring);
        sc.Methods.Add(MarkdownMethods.RenderMarkdown, new RenderMarkdownMethod(ScRender));
        MarkdownVariations.AddFeature(v, MarkdownFeatures.InformSyntaxColouring);

        return v;
    }

    // ------------------------------------------------------------------------
    // Formatting errors

    public MarkdownItem ErrorItem(TextStream? text)
    {
        var e = md.NewItem(Mit.InformErrorMarker);
        e.Stashed = Str.Duplicate(text);
        return e;
    }

    private MarkdownItem ErrorItem(string text) => ErrorItem(Str.Literal(text));

    private bool RenderErrors(MarkdownFeature feature, TextStream? output, MarkdownItem item, int mode)
    {
        if (item.Type != Mit.InformErrorMarker) return false;
        var html = md.F.Html;
        html.OpenWith(output, "p", "class=\"documentationerrorbox\"");
        html.BeginSpan(output, Str.Literal("documentationerror"));
        md.F.WriteTo(output, "Error: %S", item.Stashed);
        html.Close(output, "span");
        html.Close(output, "p");
        return true;
    }

    // ------------------------------------------------------------------------
    // Old-style Indoc headings

    private void OihInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem item, MdLinksDictionary? linkReferences)
    {
        if (item.Type == Mit.Paragraph)
        {
            var line = item.Stashed;
            var mr = new MatchResults();
            if (Regexp.Match(mr, line, "%[x%] *(%c+?)"))
            {
                md.BlockParser.ChangeType(null, item, Mit.Heading);
                Markdown.SetHeadingLevel(item, 2);
                Str.Clear(line);
                md.F.WriteTo(line, "%S", mr.Exp[0]);
            }
            else if (Regexp.Match(mr, line, "%[Chapter: *(%c+)%] *(%c+?)"))
            {
                md.BlockParser.ChangeType(null, item, Mit.Heading);
                Markdown.SetHeadingLevel(item, 1);
                Str.Clear(line);
                md.F.WriteTo(line, "%S", mr.Exp[0]);
                var sect = md.NewItem(Mit.Heading);
                Markdown.SetHeadingLevel(sect, 2);
                sect.Stashed = Str.Duplicate(mr.Exp[1]);
                sect.Next = item.Next;
                item.Next = sect;
            }
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) OihInterveneAfterPhaseI(feature, ch, linkReferences);
    }

    // ------------------------------------------------------------------------
    // Descriptive headings

    private void InformHeadingsInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem tree, MdLinksDictionary? linkReferences) =>
        InformHeadingsR(tree);

    private void InformHeadingsR(MarkdownItem item)
    {
        if (item.Type == Mit.Paragraph)
        {
            var line = item.Stashed;
            var mr = new MatchResults();
            if (Regexp.Match(mr, line, "Section *: *(%c+?)") || Regexp.Match(mr, line, "Section *- *(%c+?)"))
            {
                md.BlockParser.ChangeType(null, item, Mit.Heading);
                Markdown.SetHeadingLevel(item, 2);
                Str.Clear(line);
                md.F.WriteTo(line, "%S", mr.Exp[0]);
            }
            else if (Regexp.Match(mr, line, "Chapter *: *(%c+?)") || Regexp.Match(mr, line, "Chapter *- *(%c+?)"))
            {
                md.BlockParser.ChangeType(null, item, Mit.Heading);
                Markdown.SetHeadingLevel(item, 1);
                Str.Clear(line);
                md.F.WriteTo(line, "%S", mr.Exp[0]);
            }
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) InformHeadingsR(ch);
    }

    /// <summary>Numbers the level 1 and 2 headings as chapters and sections. Not called by default.</summary>
    public void NumberHeadings(MarkdownItem tree)
    {
        int sectionNumber = 0, chapterNumber = 0;
        var latest = Streams.NewInMemory();
        NumberHeadingsR(tree, ref sectionNumber, ref chapterNumber, latest, 0);
    }

    private void NumberHeadingsR(MarkdownItem item, ref int sectionNumber, ref int chapterNumber, TextStream latest, int level)
    {
        if (item.Type == Mit.Volume)
        {
            sectionNumber = 0;
            chapterNumber = 0;
        }
        if (item.Type == Mit.Heading)
        {
            switch (Markdown.GetHeadingLevel(item))
            {
                case 1:
                    if (level > 1)
                    {
                        md.BlockParser.ChangeType(null, item, Mit.Paragraph);
                    }
                    else
                    {
                        item.UserState = item.Stashed;
                        chapterNumber++;
                        sectionNumber = 0;
                        Str.Clear(latest);
                        md.F.WriteTo(latest, "Chapter %d: %S", chapterNumber, item.Stashed);
                        item.Stashed = Str.Duplicate(latest);
                    }
                    break;
                case 2:
                    if (level > 1)
                    {
                        md.BlockParser.ChangeType(null, item, Mit.Paragraph);
                    }
                    else
                    {
                        item.UserState = item.Stashed;
                        sectionNumber++;
                        Str.Clear(latest);
                        md.F.WriteTo(latest, "Section ");
                        if (chapterNumber > 0) md.F.WriteTo(latest, "%d.", chapterNumber);
                        md.F.WriteTo(latest, "%d: %S", sectionNumber, item.Stashed);
                        item.Stashed = Str.Duplicate(latest);
                    }
                    break;
            }
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next)
            NumberHeadingsR(ch, ref sectionNumber, ref chapterNumber, latest, level + 1);
    }

    /// <summary>The first level 1 or 2 heading whose title, after its numbering, is <paramref name="name"/>.</summary>
    public static MarkdownItem? FindSection(MarkdownItem? item, TextStream? name)
    {
        if (Str.Len(name) == 0) return null;
        MarkdownItem? result = null;
        if (item is not null) FindS(item, name, ref result);
        return result;
    }

    private static void FindS(MarkdownItem item, TextStream? name, ref MarkdownItem? result)
    {
        if (item.Type == Mit.Heading)
        {
            switch (Markdown.GetHeadingLevel(item))
            {
                case 1:
                case 2:
                    var i = 0;
                    for (; i < Str.Len(item.Stashed); i++)
                        if (Str.GetAt(item.Stashed, i) == ':') { i += 2; break; }
                    if (i + Str.Len(name) == Str.Len(item.Stashed))
                    {
                        var fail = false;
                        for (var j = 0; j < Str.Len(name); j++, i++)
                            if (Str.GetAt(name, j) != Str.GetAt(item.Stashed, i)) { fail = true; break; }
                        if (!fail && result is null) result = item;
                    }
                    break;
            }
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) FindS(ch, name, ref result);
    }

    private bool RenderDescriptiveHeadings(MarkdownFeature feature, TextStream? output, MarkdownItem item, int mode)
    {
        if (item.Type != Mit.Heading) return false;
        var html = md.F.Html;
        var l = Markdown.GetHeadingLevel(item);
        var tag = l switch { 1 => "h2", 2 => "h3", 3 => "h4", 4 => "h5", _ => "h6" };
        html.Open(output, tag);
        var anchor = Streams.NewInMemory();
        var url = MarkdownVariations.UrlForHeading(item);
        for (var i = 0; i < Str.Len(url); i++)
            if (Str.GetAt(url, i) == '#')
                for (i++; i < Str.Len(url); i++)
                    Streams.PutC(Str.GetAt(url, i), anchor);
        if (Str.Len(anchor) > 0) html.OpenWith(output, "span", "id=%S", anchor);
        else html.Open(output, "span");
        for (var ch = item.Down; ch is not null; ch = ch.Next) md.RenderExtended(output, ch, Variation());
        html.Close(output, "span");
        html.Close(output, tag);
        md.F.WriteTo(output, "\n");
        return true;
    }

    // ------------------------------------------------------------------------
    // Embedded examples

    private void EeInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem tree, MdLinksDictionary? linkReferences)
    {
        var exampleNumber = 0;
        DetectEmbeddedExamplesR(tree, ref exampleNumber);
        RegroupExamplesR(tree, ref exampleNumber);
    }

    private void DetectEmbeddedExamplesR(MarkdownItem item, ref int exampleNumber)
    {
        if (item.Type == Mit.Paragraph)
        {
            var line = item.Stashed;
            var mr = new MatchResults();
            if (Regexp.Match(mr, line, "Example *: *(%**) *(%c+?)") || Regexp.Match(mr, line, "Example *- *(%**) *(%c+?)"))
            {
                md.BlockParser.ChangeType(null, item, Mit.InformExampleHeading);
                var starCount = Str.Len(mr.Exp[0]);
                var newEg = NewExample(mr.Exp[1], null, starCount, ++exampleNumber);
                newEg.Cue = null;
                newEg.SecondaryCue = null;
                newEg.Header = item;
                if (starCount == 0)
                {
                    var e = ErrorItem("this example should be marked (before the title) '*', '**', '***' or '****' for difficulty");
                    e.Next = item.Next;
                    item.Next = e;
                }
                if (starCount > 4)
                {
                    var e = ErrorItem("four stars '****' is the maximum difficulty rating allowed");
                    e.Next = item.Next;
                    item.Next = e;
                }
                item.UserState = newEg;
            }
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) DetectEmbeddedExamplesR(ch, ref exampleNumber);
    }

    /// <summary>Moves the content after each example heading, up to the next chapter, section or example, below it.</summary>
    private static void RegroupExamplesR(MarkdownItem item, ref int exampleNumber)
    {
        if (item.Type == Mit.InformExampleHeading && item.Down is null)
        {
            var runFrom = item.Next;
            if (runFrom is not null)
            {
                MarkdownItem? runTo = runFrom, prev = null;
                while (runTo is not null)
                {
                    if (runTo.Type == Mit.InformExampleHeading) break;
                    if (runTo.Type == Mit.Heading && Markdown.GetHeadingLevel(runTo) <= 2) break;
                    prev = runTo;
                    runTo = runTo.Next;
                }
                if (prev is not null)
                {
                    item.Down = runFrom;
                    item.Next = runTo;
                    prev.Next = null;
                }
            }
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) RegroupExamplesR(ch, ref exampleNumber);
    }

    /// <summary>The example heading with this number (counting from 1), if any.</summary>
    public static MarkdownItem? FindExample(MarkdownItem tree, int eg)
    {
        if (eg <= 0) return null;
        MarkdownItem? result = null;
        var counter = 0;
        FindE(tree, eg, ref result, ref counter);
        return result;
    }

    private static void FindE(MarkdownItem item, int eg, ref MarkdownItem? result, ref int counter)
    {
        if (item.Type == Mit.InformExampleHeading)
        {
            counter++;
            if (counter == eg) result = item;
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) FindE(ch, eg, ref result, ref counter);
    }

    public IfmExample NewExample(TextStream? title, TextStream? desc, int starCount, int ecount)
    {
        var e = new IfmExample
        {
            Name = Str.Duplicate(title),
            Description = Str.Duplicate(desc),
            StarCount = starCount,
            Number = ecount,
        };
        md.F.WriteTo(e.Url, "eg_%d.html", ecount);
        md.F.WriteTo(e.Insignia, "e%d", ecount);
        return e;
    }

    private bool EeRender(MarkdownFeature feature, TextStream? output, MarkdownItem item, int mode)
    {
        if (item.Type != Mit.InformExampleHeading) return false;
        var e = (IfmExample)item.UserState!;
        RenderExampleHeading(output, e, item);
        if ((mode & MdrMode.ExampleBodies) != 0)
            for (var ch = item.Down; ch is not null; ch = ch.Next)
                md.Renderer.Recurse(output, null, ch, mode, Variation());
        return true;
    }

    /// <summary>Writes the standard display of an example heading.</summary>
    public void RenderExampleHeading(TextStream? output, IfmExample e, MarkdownItem? item)
    {
        var f = md.F;
        var html = f.Html;
        html.OpenWith(output, "div", "class=\"examplebox\"");

        var link = Streams.NewInMemory();
        var linkl = Streams.NewInMemory();
        var linkr = Streams.NewInMemory();
        var label = e.SecondaryLabel;
        if (item is null)
        {
            if (e.Cue is not null)
                f.WriteTo(linkl, "style=\"text-decoration: none\" href=\"%S\"", MarkdownVariations.UrlForHeading(e.Cue));
            if (e.SecondaryCue is not null)
                f.WriteTo(linkr, "style=\"text-decoration: none\" href=\"%S\"", MarkdownVariations.UrlForHeading(e.SecondaryCue));
        }
        else
        {
            f.WriteTo(link, "style=\"text-decoration: none\" href=\"%S\"", e.Url);
            if (item == e.Header && e.SecondaryCue is not null)
            {
                f.WriteTo(linkl, "%S", link);
                f.WriteTo(linkr, "style=\"text-decoration: none\" href=\"%S\"", MarkdownVariations.UrlForHeading(e.SecondaryCue));
                label = e.SecondaryLabel;
            }
            if (item == e.SecondaryHeader && e.Cue is not null)
            {
                f.WriteTo(linkl, "%S", link);
                f.WriteTo(linkr, "style=\"text-decoration: none\" href=\"%S\"", MarkdownVariations.UrlForHeading(e.Cue));
                label = e.PrimaryLabel;
            }
        }

        // Left hand cell: the oval icon
        html.OpenWith(output, "div", "class=\"exampleleft\"");
        html.OpenWith(output, "span", "id=eg%S", e.Insignia);
        if (Str.Len(linkl) > 0) html.OpenWith(output, "a", "%S", linkl);
        html.BeginSpan(output, Str.Literal("extensionexampleletter"));
        f.WriteTo(output, "%S", e.Insignia);
        html.EndSpan(output);
        if (Str.Len(linkl) > 0) html.Close(output, "a");
        html.Close(output, "span");
        html.Close(output, "div");

        // Middle cell: the asterisks and title, with rubric underneath
        html.OpenWith(output, "div", "class=\"examplemiddle\"");
        if (Str.Len(link) > 0) html.OpenWith(output, "a", "%S", link);
        html.BeginSpan(output, Str.Literal("examplestars"));
        for (var asterisk = 0; asterisk < e.StarCount; asterisk++) Streams.PutC(0x2605, output); // black star
        html.EndSpan(output);
        f.WriteTo(output, "&nbsp; ");
        html.Open(output, "b");
        html.BeginSpan(output, Str.Literal("exampleword"));
        f.WriteTo(output, "&nbsp;Example&nbsp;");
        html.EndSpan(output);
        html.BeginSpan(output, Str.Literal("examplename"));
        RenderText(output, e.Name);
        html.EndSpan(output);
        html.Close(output, "b");
        html.Tag(output, "br");
        html.BeginSpan(output, Str.Literal("exampledescription"));
        RenderText(output, e.Description);
        html.EndSpan(output);
        if (Str.Len(link) > 0) html.Close(output, "a");
        html.Close(output, "div");

        if (Str.Len(linkr) > 0)
        {
            // Right hand cell: the cross-reference
            html.OpenWith(output, "div", "class=\"exampleright\"");
            html.OpenWith(output, "span", "id=eg%S", e.Insignia);
            html.OpenWith(output, "a", "%S", linkr);
            html.BeginSpan(output, Str.Literal("extensionexampleseealso"));
            f.WriteTo(output, "%S", label);
            html.EndSpan(output);
            if (Str.Len(linkr) > 0) html.Close(output, "a");
            html.Close(output, "span");
            html.Close(output, "div");
        }

        html.Close(output, "div");
    }

    // ------------------------------------------------------------------------
    // Paste buttons

    private void PasteButtonsInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem tree, MdLinksDictionary? linkReferences) =>
        Pbiapi(tree);

    private void Pbiapi(MarkdownItem item)
    {
        MarkdownItem? currentSample = null;
        for (var ch = item.Down; ch is not null; ch = ch.Next)
        {
            if (ch.Type == Mit.CodeBlock && Str.PrefixEq(ch.Stashed, Str.Literal("{*}"), 3))
            {
                ch.UserState = ch;
                currentSample = ch;
                Str.DeleteFirstCharacter(ch.Stashed);
                Str.DeleteFirstCharacter(ch.Stashed);
                Str.DeleteFirstCharacter(ch.Stashed);
            }
            else if (ch.Type == Mit.CodeBlock && Str.PrefixEq(ch.Stashed, Str.Literal("{**}"), 3) && currentSample is not null)
            {
                ch.UserState = currentSample;
                Str.DeleteFirstCharacter(ch.Stashed);
                Str.DeleteFirstCharacter(ch.Stashed);
                Str.DeleteFirstCharacter(ch.Stashed);
                Str.DeleteFirstCharacter(ch.Stashed);
            }
            Pbiapi(ch);
            if (ch.Type == Mit.CodeBlock)
            {
                var detabbed = Streams.NewInMemory();
                for (int i = 0, margin = 0; i < Str.Len(ch.Stashed); i++)
                {
                    var c = Str.GetAt(ch.Stashed, i);
                    if (c == '\t')
                    {
                        Streams.PutC(' ', detabbed);
                        margin++;
                        while (margin % 4 != 0) { Streams.PutC(' ', detabbed); margin++; }
                    }
                    else if (c is ' ' or '\n')
                    {
                        Streams.PutC(c, detabbed);
                        margin++;
                        if (c == '\n') margin = 0;
                    }
                    else
                    {
                        Streams.PutC(c, detabbed);
                        for (i++; i < Str.Len(ch.Stashed); i++) Streams.PutC(Str.GetAt(ch.Stashed, i), detabbed);
                    }
                }
                Str.Clear(ch.Stashed);
                md.F.WriteTo(ch.Stashed, "%S", detabbed);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Phrase definition boxes

    private void PdInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem item, MdLinksDictionary? linkReferences)
    {
        MarkdownItem? lastSection = null;
        PdR(item, ref lastSection);
    }

    private void PdR(MarkdownItem item, ref MarkdownItem? lastSection)
    {
        if (item.Type == Mit.Heading && Markdown.GetHeadingLevel(item) == 2) lastSection = item;
        if (item.Type == Mit.BlockQuote && item.Down is { Type: Mit.Paragraph })
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, item.Down.Stashed, "phrase: *%{(%c*?)%} *(%c+?)") ||
                Regexp.Match(mr, item.Down.Stashed, "(phrase): *(%c+?)"))
            {
                MarkdownItem? joinTo = null;
                var phrase = Streams.NewInMemory();
                for (var i = 0; i < Str.Len(mr.Exp[1]); i++)
                {
                    if (Str.GetAt(mr.Exp[1], i) == '&')
                    {
                        InsertPhraseHeader(item, phrase, ref joinTo);
                        Str.Clear(phrase);
                    }
                    else
                    {
                        Streams.PutC(Str.GetAt(mr.Exp[1], i), phrase);
                    }
                }
                InsertPhraseHeader(item, phrase, ref joinTo);
                if (Str.Ne(mr.Exp[0], Str.Literal("phrase")) && lastSection is not null)
                {
                    var hmItem = md.NewItem(Mit.HeadingMarker);
                    hmItem.Stashed = Str.Duplicate(mr.Exp[0]);
                    Markdown.AddTo(hmItem, lastSection);
                }
            }
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) PdR(ch, ref lastSection);
    }

    private void InsertPhraseHeader(MarkdownItem item, TextStream phrase, ref MarkdownItem? joinTo)
    {
        Str.TrimWhiteSpace(phrase);
        if (Str.Len(phrase) == 0) return;
        var ph = md.NewItem(Mit.PhraseHeader);
        ph.Stashed = Str.Duplicate(phrase);
        if (joinTo is null)
        {
            ph.Next = item.Down!.Next;
            item.Down = ph;
        }
        else
        {
            ph.Next = joinTo.Next;
            joinTo.Next = ph;
        }
        joinTo = ph;

        var im = md.NewItem(Mit.IndexMarker);
        im.Stashed = Str.New();
        var category = Str.Literal("+to+");
        if (Str.BeginsWith(phrase, Str.Literal("if "))) category = Str.Literal("+toif+");
        if (Str.BeginsWith(phrase, Str.Literal("say "))) category = Str.Literal("+tosay+");
        md.F.WriteTo(im.Stashed, "%S%S", category, phrase);
        if (Str.GetLastChar(im.Stashed) == ':') Str.DeleteLastCharacter(im.Stashed);
        im.Details = 1;
        im.Next = joinTo.Next;
        joinTo.Next = im;
        joinTo = im;
    }

    private bool PdRender(MarkdownFeature feature, TextStream? output, MarkdownItem item, int mode)
    {
        var html = md.F.Html;
        if (item.Type == Mit.BlockQuote && item.Down is { Type: Mit.PhraseHeader })
        {
            html.OpenWith(output, "div", "class=\"definition\"");
            for (var ch = item.Down; ch is not null; ch = ch.Next) md.RenderExtended(output, ch, Variation());
            html.Close(output, "div");
            return true;
        }
        if (item.Type == Mit.PhraseHeader)
        {
            uniqueDefnAnchorCount++;
            var egComment = Streams.NewInMemory();
            md.F.WriteTo(egComment, "START PHRASE \"defn%d\"", uniqueDefnAnchorCount);
            html.Comment(output, egComment);
            html.OpenWith(output, "p", "class=\"defnprototype\"");
            html.OpenWith(output, "a", "id=\"defn%d\"", uniqueDefnAnchorCount);
            html.Close(output, "a");
            md.Renderer.Stream(output, item.Stashed, mode);
            html.Close(output, "p");
            html.Comment(output, Str.Literal("END PHRASE"));
            return true;
        }
        return false;
    }

    // ------------------------------------------------------------------------
    // Heading markers

    private void HmInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem item, MdLinksDictionary? linkReferences)
    {
        if (item.Type == Mit.Heading && Markdown.GetHeadingLevel(item) <= 2)
        {
            var line = item.Stashed;
            var mr = new MatchResults();
            while (Regexp.Match(mr, line, "(%c*) %{(%C+)%} *"))
            {
                var hmItem = md.NewItem(Mit.HeadingMarker);
                hmItem.Stashed = Str.Duplicate(mr.Exp[1]);
                Str.Clear(line);
                Str.Copy(line, mr.Exp[0]);
                Markdown.AddTo(hmItem, item);
            }
            Str.TrimWhiteSpace(line);
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) HmInterveneAfterPhaseI(feature, ch, linkReferences);
    }

    // ------------------------------------------------------------------------
    // Paragraph gating

    private void PgInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem item, MdLinksDictionary? linkReferences)
    {
        if (item.Type == Mit.Paragraph)
        {
            var line = item.Stashed;
            var mr = new MatchResults();
            if (Regexp.Match(mr, line, "%{(%C+?):%} *(%c*)"))
            {
                md.BlockParser.ChangeType(null, item, Mit.Gate);
                item.Details = 1;
                Str.Clear(line);
                Str.Copy(line, mr.Exp[0]);
                var gatedItem = md.NewItem(Mit.Paragraph);
                gatedItem.Stashed = Str.Duplicate(mr.Exp[1]);
                gatedItem.Down = item.Down;
                item.Down = gatedItem;
                ExpandGate(item);
            }
        }
        for (var ch = item.Down; ch is not null; ch = ch.Next) PgInterveneAfterPhaseI(feature, ch, linkReferences);
    }

    private void ExpandGate(MarkdownItem item)
    {
        if (Str.GetAt(item.Stashed, 0) == '^')
        {
            item.Details = 0;
            Str.DeleteFirstCharacter(item.Stashed);
        }
        for (var i = 0; i < Str.Len(item.Stashed); i++)
        {
            if (Str.GetAt(item.Stashed, i) != ',') continue;
            var subgateItem = md.NewItem(Mit.Gate);
            subgateItem.Stashed = Str.New();
            for (var j = i + 1; j < Str.Len(item.Stashed); j++) Streams.PutC(Str.GetAt(item.Stashed, j), subgateItem.Stashed);
            subgateItem.Details = 1;
            Str.Truncate(item.Stashed, i);
            subgateItem.Down = item.Down;
            item.Down = subgateItem;
            ExpandGate(subgateItem);
            break;
        }
    }

    /// <summary>Sets the function which decides whether gated paragraphs are rendered (null renders none, as upstream).</summary>
    public void SetGatekeeperFunction(Func<TextStream?, bool>? gatekeeperFunction) => gatekeeper = gatekeeperFunction;

    private bool PgRender(MarkdownFeature feature, TextStream? output, MarkdownItem item, int mode)
    {
        if (item.Type != Mit.Gate) return false;
        var decision = false;
        if (gatekeeper is not null) decision = gatekeeper(item.Stashed);
        if (item.Details == 0) decision = !decision;
        if (decision) md.RenderExtended(output, item.Down, Variation());
        return true;
    }

    // ------------------------------------------------------------------------
    // Syntax-colouring for the Inform family

    private bool ScRender(MarkdownFeature feature, TextStream? output, MarkdownItem item, int mode)
    {
        switch (item.Type)
        {
            case Mit.Code:
                RenderCodeSnippet(output, item, mode);
                return true;
            case Mit.CodeBlock:
                RenderCodeBlock(output, item, mode);
                return true;
        }
        return false;
    }

    /// <summary>
    /// Code backticked once is Inform source text; twice, a transcript (a command, if it
    /// has no lower case letters); more often, code in some other language.
    /// </summary>
    private void RenderCodeSnippet(TextStream? output, MarkdownItem item, int mode)
    {
        var html = md.F.Html;
        if ((mode & MdrMode.Tags) != 0)
        {
            if (Markdown.GetBacktickCount(item) == 1)
            {
                html.OpenWith(output, "code", "class=\"inlinesourcetext\"");
            }
            else if (Markdown.GetBacktickCount(item) == 2)
            {
                var lc = false;
                for (var i = item.From; i <= item.To; i++)
                    if (Characters.IsLower(Markdown.GetAt(item, i))) lc = true;
                if (lc)
                {
                    html.OpenWith(output, "code", "class=\"inlinetranscript\"");
                }
                else
                {
                    html.OpenWith(output, "code", "class=\"inlinetranscriptcommand\"");
                    mode |= MdrMode.ToLower;
                }
            }
            else
            {
                html.OpenWith(output, "code", "class=\"inlinecode\"");
            }
        }
        mode &= ~MdrMode.Escapes;
        mode &= ~MdrMode.Entities;
        md.Renderer.Slice(output, item, mode);
        if ((mode & MdrMode.Tags) != 0) html.Close(output, "code");
    }

    /// <summary>
    /// As is customary, the first word of a code block's info string names its language;
    /// failing that, it is <c>transcript</c> if a line begins with <c>&gt;</c>, and otherwise
    /// <c>inform</c>. Rendering then needs the literate module (see <see cref="CodeBlockRenderer"/>).
    /// </summary>
    private void RenderCodeBlock(TextStream? output, MarkdownItem item, int mode)
    {
        var languageText = Streams.NewInMemory();
        var language = Streams.NewInMemory();
        for (var i = 0; i < Str.Len(item.InfoString); i++)
        {
            var c = Str.GetAt(item.InfoString, i);
            if (c is ' ' or '\t') break;
            Streams.PutC(c, languageText);
        }
        if (Str.Len(languageText) > 0)
        {
            item.SlicedFrom = languageText;
            item.From = 0;
            item.To = Str.Len(languageText) - 1;
            md.Renderer.Slice(language, item, mode | MdrMode.Entities);
        }
        if (Str.Len(language) == 0)
        {
            for (var i = 0; i < Str.Len(item.Stashed); i++)
                if (Str.GetAt(item.Stashed, i) == '>' && (i == 0 || Str.GetAt(item.Stashed, i - 1) == '\n'))
                {
                    Str.Clear(language);
                    md.F.WriteTo(language, "transcript");
                }
            if (Str.Len(language) == 0) md.F.WriteTo(language, "inform");
        }
        CodeBlockRenderer?.Invoke(output, item, language, mode);
    }

    // ------------------------------------------------------------------------
    // Small inline texts

    /// <summary>Parses and renders a short text of inline content only.</summary>
    public void RenderText(TextStream? output, TextStream? text)
    {
        var item = md.ParseInline(text);
        md.F.Html.OpenWith(output, "span", "class=\"markdowncontent\"");
        md.RenderExtended(output, item, Variation());
        md.F.Html.Close(output, "span");
    }
}
