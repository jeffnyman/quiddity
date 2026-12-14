// Ported from inweb, foundation module: Chapter 5/Markdown Variations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>Markdown feature IDs (upstream's <c>*_MARKDOWNFEATURE</c> values), numbered as upstream.</summary>
public static class MarkdownFeatures
{
    public const int BlockQuotes = 0;
    public const int OrderedLists = 1;
    public const int UnorderedLists = 2;
    public const int IndentedCodeBlocks = 3;
    public const int FencedCodeBlocks = 4;
    public const int HtmlBlocks = 5;
    public const int ThematicMarkers = 6;
    public const int AtxHeadings = 7;
    public const int SetextHeadings = 8;
    public const int WebAutolinks = 9;
    public const int EmailAutolinks = 10;
    public const int InlineHtml = 11;
    public const int BacktickedCode = 12;
    public const int Links = 13;
    public const int Images = 14;
    public const int AsteriskEmphasis = 15;
    public const int UnderscoreEmphasis = 16;
    public const int Entities = 17;
    public const int Strikethrough = 18;
    public const int Tables = 19;
    public const int TaskListItems = 20;
    public const int ExtendedAutolinks = 21;
    public const int DisallowedRawHtml = 22;
    public const int Alerts = 23;
    public const int Tex = 24;
    public const int AltTex = 25;
    public const int InwebLinks = 26;
    public const int AltInwebLinks = 27;
    public const int InwebSyntaxColouring = 28;
    public const int TextAsImages = 29;
    public const int Footnotes = 30;
    public const int StrokedCode = 31;
    public const int FormattingErrors = 32;
    public const int OldIndocHeadings = 33;
    public const int DescriptiveInformHeadings = 34;
    public const int EmbeddedExamples = 35;
    public const int PasteButtons = 36;
    public const int PhraseDefnBoxes = 37;
    public const int IndexingMarks = 38;
    public const int HeadingMarkers = 39;
    public const int ParagraphGating = 40;
    public const int InformSyntaxColouring = 41;

    /// <summary>Upstream's <c>MAX_MARKDOWNFEATURES</c>.</summary>
    public const int Max = 256;
}

/// <summary>Method IDs for Markdown features (upstream's <c>*_MTID</c> values).</summary>
public static class MarkdownMethods
{
    /// <summary>A <see cref="RenderMarkdownMethod"/>.</summary>
    public const int RenderMarkdown = 2;

    /// <summary>A <see cref="PostPhaseMarkdownMethod"/>.</summary>
    public const int PostPhaseI = 3;

    /// <summary>A <see cref="PostPhaseMarkdownMethod"/>.</summary>
    public const int PostPhaseII = 4;

    /// <summary>A <see cref="MultifileMarkdownMethod"/>.</summary>
    public const int Multifile = 5;
}

/// <summary>Renders an item in place of the usual rendering, returning true if it did so.</summary>
public delegate bool RenderMarkdownMethod(MarkdownFeature feature, TextStream? output, MarkdownItem md, int mode);

/// <summary>Adjusts the tree after phase I or phase II of parsing.</summary>
public delegate void PostPhaseMarkdownMethod(MarkdownFeature feature, MarkdownItem tree, MdLinksDictionary? linkReferences);

/// <summary>Divides the tree into files, returning true if it did so.</summary>
public delegate bool MultifileMarkdownMethod(MarkdownFeature feature, MarkdownItem tree, MdLinksDictionary? linkReferences);

/// <summary>A dialect of Markdown: a set of active features (upstream's <c>markdown_variation</c>).</summary>
public sealed class MarkdownVariation
{
    public required TextStream Name { get; init; }

    internal bool[] ActiveBuiltInFeatures { get; } = new bool[MarkdownFeatures.Max];

    public MethodSet Methods { get; } = new();
}

/// <summary>A Markdown feature, which may have methods altering parsing or rendering (upstream's <c>markdown_feature</c>).</summary>
public sealed class MarkdownFeature
{
    public required TextStream Name { get; init; }

    public int FeatureId { get; init; }

    public MethodSet Methods { get; } = new();
}

/// <summary>The variations and features of Markdown (upstream's <c>MarkdownVariations::</c>).</summary>
public sealed class MarkdownVariations(Markdown md)
{
    private readonly MarkdownFeature?[] featureRegistry = new MarkdownFeature?[MarkdownFeatures.Max];

    /// <summary>The features in order of creation, which is the order their methods are consulted in.</summary>
    private readonly List<MarkdownFeature> features = [];

    public MarkdownVariation CommonMark { get; private set; } = null!;

    public MarkdownVariation GitHubFlavoredMarkdown { get; private set; } = null!;

    public MarkdownVariation InwebFlavouredMarkdown { get; private set; } = null!;

    public MarkdownVariation SimplifiedInwebFlavouredMarkdown { get; private set; } = null!;

    public MarkdownVariation TeXFlavouredMarkdown { get; private set; } = null!;

    internal void Start()
    {
        DefineCommonMark();
        DefineGfm();
        DefineIwfm();
    }

    public MarkdownVariation New(TextStream? name)
    {
        var variation = new MarkdownVariation { Name = Str.Duplicate(name) };
        MakeBaselineFeaturesActive(variation);
        return variation;
    }

    public static void AddFeature(MarkdownVariation variation, int featureId) => variation.ActiveBuiltInFeatures[featureId] = true;

    public static void RemoveFeature(MarkdownVariation variation, int featureId) => variation.ActiveBuiltInFeatures[featureId] = false;

    public static void CopyFeaturesOf(MarkdownVariation to, MarkdownVariation from) =>
        Array.Copy(from.ActiveBuiltInFeatures, to.ActiveBuiltInFeatures, MarkdownFeatures.Max);

    public MarkdownFeature NewFeature(TextStream? name, int id)
    {
        if (id >= MarkdownFeatures.Max) InternalErrorException.Raise("too many Markdown features", "inweb/foundation-module/Chapter 5/Markdown Variations.w", 99);
        var feature = new MarkdownFeature { Name = Str.Duplicate(name), FeatureId = id };
        if (featureRegistry[id] is not null) InternalErrorException.Raise("Markdown feature ID clash", "inweb/foundation-module/Chapter 5/Markdown Variations.w", 103);
        featureRegistry[id] = feature;
        features.Add(feature);
        return feature;
    }

    private MarkdownFeature NewFeature(string name, int id) => NewFeature(Str.Literal(name), id);

    /// <summary>The feature with this ID, if one has been created.</summary>
    public MarkdownFeature? Feature(int id) => featureRegistry[id];

    public static bool Supports(MarkdownVariation variation, int featureId) => variation.ActiveBuiltInFeatures[featureId];

    // ------------------------------------------------------------------------
    // The built-in variations

    private void DefineCommonMark()
    {
        NewFeature("block quotes", MarkdownFeatures.BlockQuotes);
        NewFeature("ordered lists", MarkdownFeatures.OrderedLists);
        NewFeature("unordered lists", MarkdownFeatures.UnorderedLists);
        NewFeature("indented code blocks", MarkdownFeatures.IndentedCodeBlocks);
        NewFeature("fenced code blocks", MarkdownFeatures.FencedCodeBlocks);
        NewFeature("HTML blocks", MarkdownFeatures.HtmlBlocks);
        NewFeature("thematic markers", MarkdownFeatures.ThematicMarkers);
        NewFeature("ATX headings", MarkdownFeatures.AtxHeadings);
        NewFeature("setext headings", MarkdownFeatures.SetextHeadings);

        NewFeature("web autolinks", MarkdownFeatures.WebAutolinks);
        NewFeature("email autolinks", MarkdownFeatures.EmailAutolinks);
        NewFeature("inline HTML", MarkdownFeatures.InlineHtml);
        NewFeature("backticked code", MarkdownFeatures.BacktickedCode);
        NewFeature("links", MarkdownFeatures.Links);
        NewFeature("images", MarkdownFeatures.Images);
        NewFeature("emphasis", MarkdownFeatures.AsteriskEmphasis);
        NewFeature("emphasis", MarkdownFeatures.UnderscoreEmphasis);

        NewFeature("entities", MarkdownFeatures.Entities);

        CommonMark = New(Str.Literal("CommonMark 0.30"));
    }

    public static void MakeBaselineFeaturesActive(MarkdownVariation variation)
    {
        for (var id = MarkdownFeatures.BlockQuotes; id <= MarkdownFeatures.Entities; id++) AddFeature(variation, id);
    }

    private void DefineGfm()
    {
        NewFeature("strikethrough", MarkdownFeatures.Strikethrough);
        NewFeature("tables", MarkdownFeatures.Tables);
        NewFeature("task list items", MarkdownFeatures.TaskListItems);
        NewFeature("extended autolinks", MarkdownFeatures.ExtendedAutolinks);
        NewFeature("disallowed raw HTML", MarkdownFeatures.DisallowedRawHtml);
        NewFeature("alerts", MarkdownFeatures.Alerts);

        GitHubFlavoredMarkdown = New(Str.Literal("GitHub-flavored Markdown 0.29"));
        MakeGitHubFeaturesActive(GitHubFlavoredMarkdown);
    }

    /// <summary>
    /// Adds the GitHub features to a variation. As upstream, this also adds the alert
    /// feature's method again each time it is called.
    /// </summary>
    public void MakeGitHubFeaturesActive(MarkdownVariation variation)
    {
        AddFeature(variation, MarkdownFeatures.Strikethrough);
        AddFeature(variation, MarkdownFeatures.Tables);
        AddFeature(variation, MarkdownFeatures.TaskListItems);
        AddFeature(variation, MarkdownFeatures.ExtendedAutolinks);
        AddFeature(variation, MarkdownFeatures.DisallowedRawHtml);
        AddFeature(variation, MarkdownFeatures.Alerts);
        featureRegistry[MarkdownFeatures.Alerts]!.Methods.Add(MarkdownMethods.PostPhaseI,
            new PostPhaseMarkdownMethod(GhInterveneAfterPhaseI));
    }

    private void GhInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem tree, MdLinksDictionary? linkReferences) =>
        FindAlertsR(tree);

    private static void FindAlertsR(MarkdownItem md)
    {
        for (var ch = md.Down; ch is not null; ch = ch.Next)
        {
            if (ch.Type == Mit.BlockQuote && ch.Down!.Type == Mit.Paragraph)
            {
                var opener = Streams.NewInMemory();
                var t = ch.Down.Stashed;
                int i = 0, phase = 1;
                var succeeded = true;
                for (; i < Str.Len(t); i++)
                {
                    var c = Str.GetAt(t, i);
                    if (c == '\n')
                    {
                        if (phase == 1) succeeded = false;
                        i++;
                        break;
                    }
                    if (Characters.IsWhitespace(c))
                    {
                        if (phase == 2) phase = 3;
                    }
                    else if (phase == 1)
                    {
                        phase = 2;
                        Streams.PutC(c, opener);
                    }
                    else if (phase == 2)
                    {
                        Streams.PutC(c, opener);
                    }
                    else
                    {
                        succeeded = false;
                        break;
                    }
                }
                if (succeeded)
                {
                    var form = -1;
                    if (Str.EqWideString(opener, "[!NOTE]")) form = GhAlertForm.Note;
                    if (Str.EqWideString(opener, "[!TIP]")) form = GhAlertForm.Tip;
                    if (Str.EqWideString(opener, "[!IMPORTANT]")) form = GhAlertForm.Important;
                    if (Str.EqWideString(opener, "[!WARNING]")) form = GhAlertForm.Warning;
                    if (Str.EqWideString(opener, "[!CAUTION]")) form = GhAlertForm.Caution;
                    if (form != -1)
                    {
                        ch.Type = Mit.Alert;
                        Markdown.SetAlertType(ch, form);
                        if (i < Str.Len(t))
                        {
                            for (var j = 0; i + j <= Str.Len(t); j++)
                                Str.PutAt(ch.Down.Stashed, j, Str.GetAt(ch.Down.Stashed, i + j));
                        }
                        else
                        {
                            ch.Down = ch.Down.Next;
                        }
                    }
                }
            }
            FindAlertsR(ch);
        }
    }

    private void DefineIwfm()
    {
        NewFeature("TeX", MarkdownFeatures.Tex);
        NewFeature("alt-TeX", MarkdownFeatures.AltTex);
        NewFeature("inweb links", MarkdownFeatures.InwebLinks);
        NewFeature("alt-inweb links", MarkdownFeatures.AltInwebLinks);
        NewFeature("inweb syntax-colouring", MarkdownFeatures.InwebSyntaxColouring);
        NewFeature("text as images", MarkdownFeatures.TextAsImages);
        NewFeature("inweb footnotes", MarkdownFeatures.Footnotes);
        NewFeature("stroked code", MarkdownFeatures.StrokedCode);

        InwebFlavouredMarkdown = New(Str.Literal("Inweb-flavoured Markdown"));
        MakeGitHubFeaturesActive(InwebFlavouredMarkdown);
        MakeInwebFeaturesActive(InwebFlavouredMarkdown);

        SimplifiedInwebFlavouredMarkdown = New(Str.Literal("Inweb-flavoured Markdown"));
        MakeSimplifiedInwebFeaturesActive(SimplifiedInwebFlavouredMarkdown);

        TeXFlavouredMarkdown = New(Str.Literal("TeX-flavoured Markdown"));
        MakeTeXFlavouredMarkdownFeaturesActive(TeXFlavouredMarkdown);
    }

    public static void MakeInwebFeaturesActive(MarkdownVariation variation)
    {
        AddFeature(variation, MarkdownFeatures.Tex);
        AddFeature(variation, MarkdownFeatures.InwebLinks);
        AddFeature(variation, MarkdownFeatures.Footnotes);
        AddFeature(variation, MarkdownFeatures.InwebSyntaxColouring);
        AddFeature(variation, MarkdownFeatures.TextAsImages);
        RemoveFeature(variation, MarkdownFeatures.ExtendedAutolinks);
    }

    public static void MakeSimplifiedInwebFeaturesActive(MarkdownVariation variation)
    {
        RemoveFeature(variation, MarkdownFeatures.BlockQuotes);
        RemoveFeature(variation, MarkdownFeatures.IndentedCodeBlocks);
        RemoveFeature(variation, MarkdownFeatures.FencedCodeBlocks);
        RemoveFeature(variation, MarkdownFeatures.HtmlBlocks);
        RemoveFeature(variation, MarkdownFeatures.ThematicMarkers);
        RemoveFeature(variation, MarkdownFeatures.AtxHeadings);
        RemoveFeature(variation, MarkdownFeatures.SetextHeadings);

        RemoveFeature(variation, MarkdownFeatures.WebAutolinks);
        RemoveFeature(variation, MarkdownFeatures.EmailAutolinks);
        RemoveFeature(variation, MarkdownFeatures.InlineHtml);
        RemoveFeature(variation, MarkdownFeatures.BacktickedCode);
        RemoveFeature(variation, MarkdownFeatures.Links);
        RemoveFeature(variation, MarkdownFeatures.Images);

        AddFeature(variation, MarkdownFeatures.Tex);
        AddFeature(variation, MarkdownFeatures.InwebLinks);
        AddFeature(variation, MarkdownFeatures.Footnotes);
        AddFeature(variation, MarkdownFeatures.StrokedCode);
    }

    public static void MakeTeXFlavouredMarkdownFeaturesActive(MarkdownVariation variation)
    {
        for (var id = MarkdownFeatures.BlockQuotes; id <= MarkdownFeatures.UnderscoreEmphasis; id++) RemoveFeature(variation, id);
        AddFeature(variation, MarkdownFeatures.Tex);
        AddFeature(variation, MarkdownFeatures.StrokedCode);
    }

    // ------------------------------------------------------------------------
    // Method calls

    /// <summary>Gives each supported feature, in order of creation, the chance to render an item.</summary>
    public bool InterveneInRendering(MarkdownVariation variation, TextStream? output, MarkdownItem item, int mode)
    {
        foreach (var feature in features)
        {
            if (!Supports(variation, feature.FeatureId)) continue;
            var rv = feature.Methods.IntCall<RenderMarkdownMethod>(MarkdownMethods.RenderMarkdown,
                m => m(feature, output, item, mode) ? 1 : 0);
            if (rv != 0) return true;
        }
        return false;
    }

    public void InterveneAfterPhaseI(MarkdownVariation variation, MarkdownItem tree, MdLinksDictionary? linkReferences)
    {
        foreach (var feature in features)
            if (Supports(variation, feature.FeatureId))
                feature.Methods.VoidCall<PostPhaseMarkdownMethod>(MarkdownMethods.PostPhaseI, m => m(feature, tree, linkReferences));
    }

    public void InterveneAfterPhaseII(MarkdownVariation variation, MarkdownItem tree, MdLinksDictionary? linkReferences)
    {
        foreach (var feature in features)
            if (Supports(variation, feature.FeatureId))
                feature.Methods.VoidCall<PostPhaseMarkdownMethod>(MarkdownMethods.PostPhaseII, m => m(feature, tree, linkReferences));
    }

    /// <summary>Asks the features whether the tree should be divided into files, and if so assigns URLs to its headings.</summary>
    public bool MultifileMode(MarkdownVariation variation, MarkdownItem tree, MdLinksDictionary? linkReferences)
    {
        if (tree.Down is null) return false;
        foreach (var feature in features)
        {
            if (!Supports(variation, feature.FeatureId)) continue;
            var rv = feature.Methods.IntCall<MultifileMarkdownMethod>(MarkdownMethods.Multifile,
                m => m(feature, tree, linkReferences) ? 1 : 0);
            if (rv != 0)
            {
                AssignUrlsToHeadings(tree, linkReferences);
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// The URL of the home page of a volume. Upstream asks the supervisor module, when
    /// present; otherwise it is <c>index.html</c>.
    /// </summary>
    public Func<MarkdownItem, TextStream>? HomeUrlAtVolumeItem { get; set; }

    /// <summary>Upstream's <c>MarkdownVariations::assign_URLs_to_headings</c>, which the supervisor module also calls.</summary>
    public void AssignUrlsToHeadings(MarkdownItem tree, MdLinksDictionary? linkReferences)
    {
        if (tree.Down!.Type != Mit.Volume)
        {
            var index = md.NewVolumeMarker(Str.Literal("all in one"));
            index.Next = tree.Down;
            tree.Down = index;
        }
        for (var item = tree.Down; item is not null; item = item.Next)
        {
            if (item.Type != Mit.Volume) continue;
            item.Down = item.Next;
            item.Next = null;
            MarkdownItem? ch = item.Down, prevCh = null;
            while (ch is not null && ch.Type != Mit.Volume) { prevCh = ch; ch = ch.Next; }
            if (ch is not null) { prevCh!.Next = null; item.Next = ch; }
        }
        for (var vol = tree.Down; vol is not null; vol = vol.Next)
        {
            if (vol.Type != Mit.Volume) continue;
            if (vol.Down is not null && vol.Down.Type != Mit.File)
            {
                var homeUrl = HomeUrlAtVolumeItem?.Invoke(vol) ?? Str.Literal("index.html");
                var index = md.NewFileMarker(Filenames.FromText(homeUrl));
                index.Next = vol.Down;
                vol.Down = index;
            }
            for (var item = vol.Down; item is not null; item = item.Next)
            {
                if (item.Type != Mit.File) continue;
                item.Down = item.Next;
                item.Next = null;
                MarkdownItem? ch = item.Down, prevCh = null;
                while (ch is not null && ch.Type != Mit.File && ch.Type != Mit.Volume) { prevCh = ch; ch = ch.Next; }
                if (ch is not null) { prevCh!.Next = null; item.Next = ch; }
            }
        }
        var headings = new MarkdownItem?[7];
        MultifileR(tree.Down, linkReferences, headings, null);
    }

    private void MultifileR(MarkdownItem? item, MdLinksDictionary? linkReferences, MarkdownItem?[] headings, MarkdownItem? fileItem)
    {
        var nonHeadingFound = false;
        var f = md.F;
        for (; item is not null; item = item.Next)
        {
            if (item.Type == Mit.Heading)
            {
                var l = Markdown.GetHeadingLevel(item);
                headings[l] = item;
                for (var i = l + 1; i <= 6; i++) headings[i] = null;
                var url = Str.New();
                if (fileItem is not null) f.WriteTo(url, "%f", Markdown.GetFilename(fileItem));
                var xref = Streams.NewInMemory();
                var anchor = Streams.NewInMemory();
                var mr = new MatchResults();
                if (Regexp.Match(mr, item.Stashed, "Chapter (%d+): *(%c*)"))
                {
                    f.WriteTo(xref, "%S", mr.Exp[1]);
                    f.WriteTo(anchor, "chapter%S", mr.Exp[0]);
                }
                else if (Regexp.Match(mr, item.Stashed, "Chapter (%d+)"))
                {
                    f.WriteTo(xref, "%S", item.Stashed);
                    f.WriteTo(anchor, "chapter%S", mr.Exp[0]);
                }
                else if (Regexp.Match(mr, item.Stashed, "Section (%d+).(%d+): *(%c*)"))
                {
                    f.WriteTo(xref, "%S", mr.Exp[2]);
                    f.WriteTo(anchor, "c%Ss%S", mr.Exp[0], mr.Exp[1]);
                }
                else if (Regexp.Match(mr, item.Stashed, "Section (%d+).(%d+)"))
                {
                    f.WriteTo(xref, "%S", item.Stashed);
                    f.WriteTo(anchor, "c%Ss%S", mr.Exp[0], mr.Exp[1]);
                }
                else if (Regexp.Match(mr, item.Stashed, "Section (%d+): *(%c*)"))
                {
                    f.WriteTo(xref, "%S", mr.Exp[1]);
                    f.WriteTo(anchor, "s%S", mr.Exp[0]);
                }
                else if (Regexp.Match(mr, item.Stashed, "Section (%d+)"))
                {
                    f.WriteTo(xref, "%S", item.Stashed);
                    f.WriteTo(anchor, "s%S", mr.Exp[0]);
                }
                else
                {
                    f.WriteTo(xref, "%S", item.Stashed);
                    f.WriteTo(anchor, "heading%d", item.Id);
                }
                if (nonHeadingFound) f.WriteTo(url, "#%S", anchor);
                item.UserState = url;
                md.Create(linkReferences, xref, url, item.Stashed);
            }
            else
            {
                nonHeadingFound = true;
            }
            MultifileR(item.Down, linkReferences, headings, item.Type == Mit.File ? item : null);
        }
    }

    /// <summary>The URL assigned to a heading of level 1 or 2 in multifile mode, if any.</summary>
    public static TextStream? UrlForHeading(MarkdownItem? item) =>
        item is { Type: Mit.Heading } && Markdown.GetHeadingLevel(item) <= 2 ? item.UserState as TextStream : null;
}
