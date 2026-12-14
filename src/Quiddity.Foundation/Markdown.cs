// Ported from inweb, foundation module: Chapter 5/Markdown.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// Markdown item types (upstream's <c>*_MIT</c> values). The numbering is upstream's,
/// including the types which Inform-flavoured Markdown adds.
/// </summary>
public static class Mit
{
    public const int Document = 1;
    public const int Volume = 2;
    public const int File = 3;
    public const int BlockQuote = 4;
    public const int Alert = 5;
    public const int UnorderedList = 6;
    public const int OrderedList = 7;
    public const int UnorderedListItem = 8;
    public const int OrderedListItem = 9;
    public const int Paragraph = 10;
    public const int Thematic = 11;
    public const int Heading = 12;
    public const int CodeBlock = 13;
    public const int Html = 14;
    public const int Empty = 15;
    public const int Material = 16;
    public const int Plain = 17;
    public const int LineBreak = 18;
    public const int SoftBreak = 19;
    public const int Emphasis = 20;
    public const int Strong = 21;
    public const int Code = 22;
    public const int UriAutolink = 23;
    public const int EmailAutolink = 24;
    public const int InlineHtml = 25;
    public const int Link = 26;
    public const int Image = 27;
    public const int LinkDest = 28;
    public const int LinkTitle = 29;
    public const int Table = 30;
    public const int TableColumn = 31;
    public const int TableRow = 32;
    public const int Tickbox = 33;
    public const int Strikethrough = 34;
    public const int XmppAutolink = 35;
    public const int Tex = 36;
    public const int DisplayedTex = 37;
    public const int InwebLink = 38;
    public const int FootnoteBody = 39;
    public const int InformErrorMarker = 40;
    public const int InformExampleHeading = 41;
    public const int PhraseHeader = 42;
    public const int IndexMarker = 43;
    public const int HeadingMarker = 44;
    public const int Gate = 45;

    /// <summary>Upstream's <c>NO_DEFINED_MIT_VALUES</c>.</summary>
    public const int NoDefined = 45;
}

/// <summary>The forms of GitHub alert (upstream's <c>*_GHALERTFORM</c> values).</summary>
public static class GhAlertForm
{
    public const int Note = 1;
    public const int Tip = 2;
    public const int Important = 3;
    public const int Warning = 4;
    public const int Caution = 5;
}

/// <summary>A node in a Markdown tree (upstream's <c>markdown_item</c>).</summary>
public sealed class MarkdownItem
{
    /// <summary>One of the <see cref="Mit"/> values.</summary>
    public int Type;

    /// <summary>For inline items: the text this item is a slice of, from <see cref="From"/> to <see cref="To"/> inclusive.</summary>
    public TextStream? SlicedFrom;
    public int From;
    public int To = -1;

    /// <summary>For block items: their text.</summary>
    public TextStream? Stashed;

    public bool WhitespaceFollows;
    public TextStream? InfoString;

    /// <summary>A type-dependent detail: heading level, list item number, and so on.</summary>
    public int Details;

    public int Invisible;

    /// <summary>1 (open), 0 (closed), or 2 (not applicable), as upstream.</summary>
    public int Open = 2;

    public MarkdownItem? Next;
    public MarkdownItem? Down;
    public MarkdownItem? CopiedFrom;

    /// <summary>For users of the Markdown code to annotate the tree.</summary>
    public object? UserState;

    /// <summary>Used only when tracing the tree.</summary>
    public int CycleCount;

    /// <summary>A serial number, used only when tracing the tree.</summary>
    public int Id;
}

/// <summary>A character position within a run of inline items (upstream's <c>md_charpos</c>).</summary>
public struct MdCharpos
{
    public MarkdownItem? Md;
    public int At;
}

/// <summary>Link reference definitions, by normalized label (upstream's <c>md_links_dictionary</c>).</summary>
public sealed class MdLinksDictionary
{
    public Dict Dict { get; } = Dictionaries.New(32, false);
}

public sealed class MdLinkDictionaryEntry
{
    public required TextStream Destination { get; init; }

    public required TextStream Title { get; init; }
}

/// <summary>
/// The Markdown parser and renderer (upstream's <c>Markdown::</c>), with the state
/// upstream keeps in globals: the registry of item types, the variations and
/// features, the item serial numbers, and the tracing switch.
/// </summary>
public sealed partial class Markdown
{
    private sealed class TypeMetadata
    {
        public TextStream Name = Str.Literal("?UNDEFINED");
        public bool IsContainer;
        public bool IsBlock;
        public bool IsInline;
        public bool IsPlainish;
        public bool IsQuasiplainish;
    }

    private readonly TypeMetadata[] registry = new TypeMetadata[Mit.NoDefined + 1];
    private int mdIds = 1;
    private int mdDbCycleCount = 1;

    public Markdown(FoundationModule f)
    {
        F = f;
        CreateItemTypes();
        Variations = new MarkdownVariations(this);
        BlockParser = new MdBlockParser(this);
        InlineParser = new MdInlineParser(this);
        Renderer = new MdRenderer(this);
        InformFlavoured = new InformFlavouredMarkdown(this);
        Variations.Start();
    }

    public FoundationModule F { get; }

    public MarkdownVariations Variations { get; }

    public MdBlockParser BlockParser { get; }

    public MdInlineParser InlineParser { get; }

    public MdRenderer Renderer { get; }

    public InformFlavouredMarkdown InformFlavoured { get; }

    /// <summary>Whether the parser narrates its work to standard output.</summary>
    public bool Tracing { get; set; }

    public void SetTracing(bool state) => Tracing = state;

    // ------------------------------------------------------------------------
    // Parsing

    public MarkdownItem Parse(TextStream? text) => ParseGeneral(null, text, null, true, true, null);

    public MarkdownItem ParseUsing(TextStream? text, MdLinksDictionary? dict) => ParseGeneral(null, text, dict, true, true, null);

    public MarkdownItem ParseBlockStructure(TextStream? text) => ParseGeneral(null, text, null, true, false, null);

    public MarkdownItem ParseBlockStructureUsing(TextStream? text, MdLinksDictionary? dict) =>
        ParseGeneral(null, text, dict, true, false, null);

    public MarkdownItem ParseInline(TextStream? text) => ParseGeneral(null, text, null, false, true, null);

    public MarkdownItem ParseInlineUsing(TextStream? text, MdLinksDictionary? dict) => ParseGeneral(null, text, dict, false, true, null);

    public MarkdownItem ParseAllBlocksInline(MarkdownItem? tree, TextStream? text) => ParseGeneral(tree, text, null, false, true, null);

    public MarkdownItem ParseAllBlocksInlineUsing(MarkdownItem? tree, TextStream? text, MdLinksDictionary? dict) =>
        ParseGeneral(tree, text, dict, false, true, null);

    public MarkdownItem ParseExtended(TextStream? text, MarkdownVariation? variation) =>
        ParseGeneral(null, text, null, true, true, variation);

    public MarkdownItem ParseUsingExtended(TextStream? text, MdLinksDictionary? dict, MarkdownVariation? variation) =>
        ParseGeneral(null, text, dict, true, true, variation);

    public MarkdownItem ParseBlockStructureExtended(TextStream? text, MarkdownVariation? variation) =>
        ParseGeneral(null, text, null, true, false, variation);

    public MarkdownItem ParseBlockStructureUsingExtended(TextStream? text, MdLinksDictionary? dict, MarkdownVariation? variation) =>
        ParseGeneral(null, text, dict, true, false, variation);

    public MarkdownItem ParseInlineExtended(TextStream? text, MarkdownVariation? variation) =>
        ParseGeneral(null, text, null, false, true, variation);

    public MarkdownItem ParseInlineUsingExtended(TextStream? text, MdLinksDictionary? dict, MarkdownVariation? variation) =>
        ParseGeneral(null, text, dict, false, true, variation);

    public MarkdownItem ParseAllBlocksInlineExtended(MarkdownItem? tree, TextStream? text, MarkdownVariation? variation) =>
        ParseGeneral(tree, text, null, false, true, variation);

    public MarkdownItem ParseAllBlocksInlineUsingExtended(MarkdownItem? tree, TextStream? text, MdLinksDictionary? dict,
        MarkdownVariation? variation) => ParseGeneral(tree, text, dict, false, true, variation);

    /// <summary>
    /// Parses in phase I (block structure) and/or phase II (inline content). Returns the
    /// tree supplied, if any; else for phase II alone, the inline material; else the
    /// whole new tree.
    /// </summary>
    public MarkdownItem ParseGeneral(MarkdownItem? tree, TextStream? text, MdLinksDictionary? dict,
        bool phaseI, bool phaseII, MarkdownVariation? variation)
    {
        variation ??= Variations.CommonMark;
        if (Tracing) F.Print("Syntax variation: %S\n", variation.Name);
        var treeSupplied = true;
        if (tree is null)
        {
            treeSupplied = false;
            tree = NewItem(Mit.Document);
        }
        if (phaseI)
        {
            if (Tracing) F.Print("Markdown parse, phase I\n");
            dict ??= NewLinksDictionary();
            var state = BlockParser.Initialise(variation, tree, dict);
            var line = Streams.NewInMemory();
            for (var i = 0; i < Str.Len(text); i++)
            {
                var c = Str.GetAt(text, i);
                if (c == '\n')
                {
                    BlockParser.AddToDocument(state, line);
                    Str.Clear(line);
                }
                else
                {
                    Streams.PutC(c, line);
                }
            }
            if (Str.Len(line) > 0) BlockParser.AddToDocument(state, line);
            BlockParser.CloseBlock(state, tree);
            if (Tracing) F.Print("======\nGathering lists\n");
            BlockParser.GatherLists(state, tree);
            BlockParser.PropagateWhiteSpaceFollows(state, tree);
            if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.TaskListItems))
                BlockParser.TaskListItems(state, tree);
            Variations.InterveneAfterPhaseI(variation, tree, dict);
            if (Tracing)
            {
                F.Print("Tree at end of phase I:\n");
                DebugSubtree(F.StdOut, tree);
                F.Print("======\nPhase II\n");
            }
        }
        else if (text is not null)
        {
            tree.Down = NewItem(Mit.Paragraph);
            tree.Down.Stashed = Str.Duplicate(text);
        }
        if (phaseII)
        {
            if (Tracing) F.Print("Markdown parse, phase II\n");
            InlineParser.InlineRecursion(variation, dict, tree);
            Variations.InterveneAfterPhaseII(variation, tree, dict);
            if (Tracing)
            {
                F.Print("======\nTree at end of phase II:\n");
                DebugSubtree(F.StdOut, tree);
            }
        }
        if (Tracing) F.Print("======\n");
        if (treeSupplied) return tree;
        if (!phaseI && phaseII) return tree.Down!.Down!;
        return tree;
    }

    // ------------------------------------------------------------------------
    // Rendering

    public void Render(TextStream? output, MarkdownItem? tree) =>
        Renderer.RenderExtended(output, null, tree, Variations.CommonMark, 0);

    public void RenderExtended(TextStream? output, MarkdownItem? tree, MarkdownVariation? variation) =>
        Renderer.RenderExtended(output, null, tree, variation, 0);

    public void RenderBodiedExtended(TextStream? output, MarkdownItem? tree, MarkdownVariation? variation) =>
        Renderer.RenderExtended(output, null, tree, variation, MdrMode.ExampleBodies);

    // ------------------------------------------------------------------------
    // Item types

    internal void NewItemType(int mit, string name) => registry[mit] = new TypeMetadata { Name = Str.Literal(name) };

    internal void NewContainerBlockType(int mit, string name)
    {
        NewItemType(mit, name);
        registry[mit].IsContainer = true;
        registry[mit].IsBlock = true;
    }

    internal void NewLeafBlockType(int mit, string name)
    {
        NewItemType(mit, name);
        registry[mit].IsBlock = true;
    }

    internal void NewInlineType(int mit, string name)
    {
        NewItemType(mit, name);
        registry[mit].IsInline = true;
    }

    internal void NewPlainishInlineType(int mit, string name)
    {
        NewItemType(mit, name);
        registry[mit].IsInline = true;
        registry[mit].IsPlainish = true;
        registry[mit].IsQuasiplainish = true;
    }

    internal void NewQuasiplainishInlineType(int mit, string name)
    {
        NewItemType(mit, name);
        registry[mit].IsInline = true;
        registry[mit].IsQuasiplainish = true;
    }

    private void CreateItemTypes()
    {
        for (var mit = 1; mit <= Mit.NoDefined; mit++) NewItemType(mit, "?UNDEFINED");

        NewContainerBlockType(Mit.Document, "DOCUMENT");
        NewContainerBlockType(Mit.Volume, "VOLUME");
        NewContainerBlockType(Mit.File, "FILE");

        NewContainerBlockType(Mit.BlockQuote, "BLOCK_QUOTE");
        NewContainerBlockType(Mit.Alert, "ALERT");
        NewContainerBlockType(Mit.UnorderedList, "UNORDERED_LIST");
        NewContainerBlockType(Mit.OrderedList, "ORDERED_LIST");
        NewContainerBlockType(Mit.UnorderedListItem, "UNORDERED_LIST_ITEM");
        NewContainerBlockType(Mit.OrderedListItem, "ORDERED_LIST_ITEM");

        NewLeafBlockType(Mit.Paragraph, "PARAGRAPH");
        NewLeafBlockType(Mit.Thematic, "THEMATIC");
        NewLeafBlockType(Mit.Heading, "HEADING");
        NewLeafBlockType(Mit.CodeBlock, "CODE_BLOCK");
        NewLeafBlockType(Mit.Html, "HTML");
        NewLeafBlockType(Mit.Empty, "EMPTY");

        NewInlineType(Mit.Material, "MATERIAL");

        NewPlainishInlineType(Mit.Plain, "PLAIN");
        NewPlainishInlineType(Mit.LineBreak, "LINE_BREAK");
        NewPlainishInlineType(Mit.SoftBreak, "SOFT_BREAK");

        NewQuasiplainishInlineType(Mit.InlineHtml, "INLINE_HTML");

        NewInlineType(Mit.Emphasis, "EMPHASIS");
        NewInlineType(Mit.Strong, "STRONG");
        NewInlineType(Mit.Code, "CODE");
        NewInlineType(Mit.UriAutolink, "URI_AUTOLINK");
        NewInlineType(Mit.EmailAutolink, "EMAIL_AUTOLINK");
        NewInlineType(Mit.Link, "LINK");
        NewInlineType(Mit.Image, "IMAGE");
        NewInlineType(Mit.LinkDest, "LINK_DEST");
        NewInlineType(Mit.LinkTitle, "LINK_TITLE");

        NewLeafBlockType(Mit.Table, "TABLE");
        NewLeafBlockType(Mit.TableColumn, "TABLE_COLUMN");
        NewLeafBlockType(Mit.TableRow, "TABLE_ROW");
        NewInlineType(Mit.Strikethrough, "STRIKETHROUGH");
        NewLeafBlockType(Mit.Tickbox, "TICKBOX");
        NewInlineType(Mit.XmppAutolink, "XMPP_AUTOLINK");

        NewInlineType(Mit.Tex, "TEX");
        NewInlineType(Mit.DisplayedTex, "DISPLAYED_TEX");
        NewInlineType(Mit.InwebLink, "INWEB_LINK");
        NewContainerBlockType(Mit.FootnoteBody, "FOOTNOTE_BODY");
    }

    private static bool InRange(int t) => t is >= 1 and <= Mit.NoDefined;

    public TextStream ItemTypeName(int t) => InRange(t) ? registry[t].Name : Str.Literal("<UNKNOWN>");

    public bool ItemTypeContainerBlock(int t) => InRange(t) && registry[t].IsContainer;

    public bool ItemTypeLeafBlock(int t) => InRange(t) && !registry[t].IsContainer && registry[t].IsBlock;

    public bool ItemTypeInline(int t) => InRange(t) && registry[t].IsInline;

    public bool Plainish(MarkdownItem? md) => md is not null && ItemTypePlainish(md.Type);

    public bool ItemTypePlainish(int t) => InRange(t) && registry[t].IsPlainish;

    public bool QuasiPlainish(MarkdownItem? md) => md is not null && ItemTypeQuasiPlainish(md.Type);

    public bool ItemTypeQuasiPlainish(int t) => InRange(t) && registry[t].IsQuasiplainish;

    // ------------------------------------------------------------------------
    // Items

    public MarkdownItem NewItem(int type) => new() { Type = type, Id = mdIds++ };

    /// <summary>A copy of an inline item and everything below it.</summary>
    public MarkdownItem DeepCopy(MarkdownItem? md)
    {
        if (md is null) InternalErrorException.Raise("cannot copy null node", "inweb/foundation-module/Chapter 5/Markdown.w", 567);
        if (!ItemTypeInline(md!.Type)) InternalErrorException.Raise("can only copy inline nodes", "inweb/foundation-module/Chapter 5/Markdown.w", 569);
        var copied = NewItem(md.Type);
        if (Str.Len(md.SlicedFrom) > 0) copied.SlicedFrom = Str.Duplicate(md.SlicedFrom);
        copied.From = md.From;
        copied.To = md.To;
        copied.Stashed = md.Stashed;
        copied.CopiedFrom = md;
        for (var c = md.Down; c is not null; c = c.Next) AddTo(DeepCopy(c), copied);
        copied.Details = md.Details;
        return copied;
    }

    /// <summary>Makes <paramref name="md"/> the last child of <paramref name="owner"/>.</summary>
    public static void AddTo(MarkdownItem md, MarkdownItem owner)
    {
        md.Next = null;
        if (owner.Down is null) { owner.Down = md; return; }
        for (var ch = owner.Down; ch is not null; ch = ch.Next)
            if (ch.Next is null) { ch.Next = md; return; }
    }

    public static int GetHeadingLevel(MarkdownItem? md) => md is { Type: Mit.Heading } ? md.Details : 0;

    public static void SetHeadingLevel(MarkdownItem? md, int l)
    {
        if (md is not { Type: Mit.Heading }) InternalErrorException.Raise("not a heading", "inweb/foundation-module/Chapter 5/Markdown.w", 603);
        if (l is < 1 or > 6) InternalErrorException.Raise("bad heading level", "inweb/foundation-module/Chapter 5/Markdown.w", 604);
        md!.Details = l;
    }

    public static int GetColumnCount(MarkdownItem? md) => md is { Type: Mit.Table } ? md.Details : 0;

    public static void SetColumnCount(MarkdownItem? md, int l)
    {
        if (md is not { Type: Mit.Table }) InternalErrorException.Raise("not a table", "inweb/foundation-module/Chapter 5/Markdown.w", 617);
        if (l < 1) InternalErrorException.Raise("bad column count", "inweb/foundation-module/Chapter 5/Markdown.w", 618);
        md!.Details = l;
    }

    public static int GetAlignment(MarkdownItem? md) => md is { Type: Mit.TableColumn } ? md.Details : 0;

    public static void SetAlignment(MarkdownItem? md, int l)
    {
        if (md is not { Type: Mit.TableColumn }) InternalErrorException.Raise("not a table col", "inweb/foundation-module/Chapter 5/Markdown.w", 631);
        if (l is < 0 or > 3) InternalErrorException.Raise("bad alignment", "inweb/foundation-module/Chapter 5/Markdown.w", 632);
        md!.Details = l;
    }

    public static bool GetFilteredState(MarkdownItem? md) => md is { Type: Mit.InlineHtml } && md.Details != 0;

    public static void SetFilteredState(MarkdownItem? md, bool l)
    {
        if (md is not { Type: Mit.InlineHtml }) InternalErrorException.Raise("not inline HTML", "inweb/foundation-module/Chapter 5/Markdown.w", 645);
        md!.Details = l ? 1 : 0;
    }

    /// <summary>Tags which GitHub's "disallowed raw HTML" extension filters out.</summary>
    public static bool TagShouldBeFiltered(TextStream? tag)
    {
        foreach (var t in new[] { "title", "textarea", "style", "xmp", "iframe", "noembed", "noframes", "script", "plaintext" })
            if (Str.EqInsensitive(tag, Str.Literal(t))) return true;
        return false;
    }

    private static bool IsAutolink(MarkdownItem? md) =>
        md is { Type: Mit.UriAutolink or Mit.EmailAutolink or Mit.XmppAutolink };

    public static bool GetAddProtocolState(MarkdownItem? md) => IsAutolink(md) && md!.Details != 0;

    public static void SetAddProtocolState(MarkdownItem? md, bool l)
    {
        if (!IsAutolink(md)) InternalErrorException.Raise("not an autolink", "inweb/foundation-module/Chapter 5/Markdown.w", 676);
        md!.Details = l ? 1 : 0;
    }

    public static bool GetTickState(MarkdownItem? md) => md is { Type: Mit.Tickbox } && md.Details != 0;

    public static void SetTickState(MarkdownItem? md, bool l)
    {
        if (md is not { Type: Mit.Tickbox }) InternalErrorException.Raise("not a tickbox", "inweb/foundation-module/Chapter 5/Markdown.w", 690);
        md!.Details = l ? 1 : 0;
    }

    public static int GetBacktickCount(MarkdownItem? md) => md is { Type: Mit.Code } ? md.Details : 0;

    public static void SetBacktickCount(MarkdownItem? md, int l)
    {
        if (md is not { Type: Mit.Code }) InternalErrorException.Raise("not a code item", "inweb/foundation-module/Chapter 5/Markdown.w", 705);
        if (l < 0) InternalErrorException.Raise("bad backtick count", "inweb/foundation-module/Chapter 5/Markdown.w", 706);
        md!.Details = l;
    }

    public static int GetItemNumber(MarkdownItem? md)
    {
        if (md is not { Type: Mit.OrderedListItem }) return 0;
        return md.Details < 0 ? -(md.Details + 1) : md.Details;
    }

    /// <summary>For an ordered item, <c>)</c> or <c>.</c>; for an unordered item, its bullet character.</summary>
    public static uint GetItemFlavour(MarkdownItem? md)
    {
        if (md is not { Type: Mit.OrderedListItem or Mit.UnorderedListItem }) return 0;
        if (md.Type == Mit.OrderedListItem) return md.Details >= 0 ? ')' : '.';
        return (uint)md.Details;
    }

    public static void SetItemNumberAndFlavour(MarkdownItem md, int l, uint f)
    {
        if (md.Type == Mit.OrderedListItem)
        {
            if (l < 0) InternalErrorException.Raise("bad list item number", "inweb/foundation-module/Chapter 5/Markdown.w", 732);
            md.Details = f == ')' ? l : -1 - l;
        }
        if (md.Type == Mit.UnorderedListItem)
        {
            if (l != 0) InternalErrorException.Raise("inappropriate list item number", "inweb/foundation-module/Chapter 5/Markdown.w", 737);
            md.Details = (int)f;
        }
        if (md.Type == Mit.FootnoteBody) md.Details = l;
    }

    public static int GetAlertType(MarkdownItem? md) => md is { Type: Mit.Alert } ? md.Details : 0;

    public static void SetAlertType(MarkdownItem? md, int l)
    {
        if (md is not { Type: Mit.Alert }) InternalErrorException.Raise("not an alert", "inweb/foundation-module/Chapter 5/Markdown.w", 760);
        if (l < 1) InternalErrorException.Raise("bad alert", "inweb/foundation-module/Chapter 5/Markdown.w", 761);
        md!.Details = l;
    }

    /// <summary>The character at an offset, or <c>a</c> if it is escaped by an odd number of backslashes.</summary>
    public uint GetUnescaped(MdCharpos pos, int offset)
    {
        var c = GetOffset(pos, offset);
        var precedingBackslashes = 0;
        while (GetOffset(pos, offset - 1 - precedingBackslashes) == '\\') precedingBackslashes++;
        return precedingBackslashes % 2 == 1 ? 'a' : c;
    }

    /// <summary>The length of an unescaped run of <paramref name="of"/> starting here, or 0 if the run started earlier.</summary>
    public int UnescapedRun(MdCharpos pos, uint of)
    {
        var count = 0;
        while (GetUnescaped(pos, count) == of) count++;
        if (GetUnescaped(pos, -1) == of) count = 0;
        return count;
    }

    public MarkdownItem NewVolumeMarker(TextStream? title)
    {
        var md = NewItem(Mit.Volume);
        md.Stashed = Str.Duplicate(title);
        return md;
    }

    public MarkdownItem NewFileMarker(Filename f)
    {
        var md = NewItem(Mit.File);
        md.UserState = f;
        return md;
    }

    public static Filename? GetFilename(MarkdownItem? md) => md is { Type: Mit.File } ? (Filename?)md.UserState : null;

    public MarkdownItem NewSlice(int type, TextStream? text, int from, int to)
    {
        var md = NewItem(type);
        md.SlicedFrom = text;
        md.From = from;
        md.To = to;
        return md;
    }

    public static uint GetAt(MarkdownItem? md, int at)
    {
        if (md is null) return 0;
        if (Str.Len(md.SlicedFrom) == 0) return 0;
        return Str.GetAt(md.SlicedFrom, at);
    }

    /// <summary>The number of characters an item and its children display as.</summary>
    public static int Width(MarkdownItem? md)
    {
        if (md is null) return 0;
        var width = 0;
        if (md.Type == Mit.Plain)
        {
            for (var i = md.From; i <= md.To; i++)
            {
                if (GetAt(md, i) == '\\') i++;
                width++;
            }
        }
        if (md.Type is Mit.Code or Mit.UriAutolink or Mit.EmailAutolink or Mit.InlineHtml)
            for (var i = md.From; i <= md.To; i++) width++;
        if (md.Type == Mit.LineBreak) width++;
        if (md.Type == Mit.SoftBreak) width++;
        for (var c = md.Down; c is not null; c = c.Next) width += Width(c);
        return width;
    }

    // ------------------------------------------------------------------------
    // Character positions

    public static MdCharpos Nowhere() => new() { Md = null, At = -1 };

    public static MdCharpos Pos(MarkdownItem? md, int at) => md is null ? Nowhere() : new MdCharpos { Md = md, At = at };

    public static bool Somewhere(MdCharpos pos) => pos.Md is not null;

    public static bool PosEq(MdCharpos a, MdCharpos b) =>
        (a.Md is not null && a.Md == b.Md && a.At == b.At) || (a.Md is null && b.Md is null);

    public static bool IsIn(MdCharpos pos, MarkdownItem? md) =>
        Somewhere(pos) && md is not null && md.SlicedFrom is not null && md.SlicedFrom == pos.Md!.SlicedFrom
        && pos.At >= md.From && pos.At <= md.To;

    public static MdCharpos LeftEdgeOf(MarkdownItem? md) => md is null ? Nowhere() : Pos(md, md.From);

    /// <summary>The next position, moving on through later plainish items.</summary>
    public MdCharpos Advance(MdCharpos pos)
    {
        if (Somewhere(pos))
        {
            if (pos.At < pos.Md!.To) { pos.At++; return pos; }
            pos.Md = pos.Md.Next;
            while (pos.Md is not null && !Plainish(pos.Md)) pos.Md = pos.Md.Next;
            if (pos.Md is not null) { pos.At = pos.Md.From; return pos; }
        }
        return Nowhere();
    }

    public MdCharpos AdvancePlainishOnly(MdCharpos pos)
    {
        if (Somewhere(pos))
        {
            if (pos.At < pos.Md!.To) { pos.At++; return pos; }
            pos.Md = pos.Md.Next;
            if (pos.Md is not null && Plainish(pos.Md)) { pos.At = pos.Md.From; return pos; }
        }
        return Nowhere();
    }

    public MdCharpos AdvanceQuasiPlainishOnly(MdCharpos pos)
    {
        if (Somewhere(pos))
        {
            if (pos.At < pos.Md!.To) { pos.At++; return pos; }
            pos.Md = pos.Md.Next;
            if (pos.Md is not null && QuasiPlainish(pos.Md)) { pos.At = pos.Md.From; return pos; }
        }
        return Nowhere();
    }

    private static bool AtOrBeyond(MdCharpos pos, MdCharpos end) =>
        Somewhere(end) && pos.Md!.SlicedFrom == end.Md!.SlicedFrom && pos.At >= end.At;

    public MdCharpos AdvanceUpTo(MdCharpos pos, MdCharpos end) => AtOrBeyond(pos, end) ? Nowhere() : Advance(pos);

    public MdCharpos AdvanceUpToPlainishOnly(MdCharpos pos, MdCharpos end) =>
        AtOrBeyond(pos, end) ? Nowhere() : AdvancePlainishOnly(pos);

    public MdCharpos AdvanceUpToQuasiPlainishOnly(MdCharpos pos, MdCharpos end) =>
        AtOrBeyond(pos, end) ? Nowhere() : AdvanceQuasiPlainishOnly(pos);

    public static uint Get(MdCharpos pos) => GetOffset(pos, 0);

    public static uint GetOffset(MdCharpos pos, int by) => Somewhere(pos) ? GetAt(pos.Md, pos.At + by) : 0;

    public static void Put(MdCharpos pos, uint c) => PutOffset(pos, 0, c);

    public static void PutOffset(MdCharpos pos, int by, uint c)
    {
        if (Somewhere(pos)) Str.PutAt(pos.Md!.SlicedFrom, pos.At + by, c);
    }

    /// <summary>Cuts a chain of items just before a position, splitting an item if need be.</summary>
    public void CutToJustBefore(MarkdownItem? chainFrom, MdCharpos cutPoint, out MarkdownItem? leftSegment, out MarkdownItem? rightSegment)
    {
        MarkdownItem? l = chainFrom, r = null;
        if (chainFrom is not null && Somewhere(cutPoint))
        {
            MarkdownItem? md, mdPrev = null;
            for (md = chainFrom; md is not null && !IsIn(cutPoint, md); mdPrev = md, md = md.Next) { }
            if (md is not null)
            {
                if (cutPoint.At <= md.From)
                {
                    if (mdPrev is not null) mdPrev.Next = null;
                    else l = null;
                    r = md;
                }
                else
                {
                    var oldTo = md.To;
                    md.To = cutPoint.At - 1;
                    var splinter = NewSlice(md.Type, md.SlicedFrom, cutPoint.At, oldTo);
                    splinter.Next = md.Next;
                    md.Next = null;
                    r = splinter;
                }
            }
        }
        leftSegment = l;
        rightSegment = r;
    }

    /// <summary>Cuts a chain of items just after a position, splitting an item if need be.</summary>
    public void CutToJustAt(MarkdownItem? chainFrom, MdCharpos cutPoint, out MarkdownItem? leftSegment, out MarkdownItem? rightSegment)
    {
        MarkdownItem? l = chainFrom, r = null;
        if (chainFrom is not null && Somewhere(cutPoint))
        {
            MarkdownItem? md;
            for (md = chainFrom; md is not null && !IsIn(cutPoint, md); md = md.Next) { }
            if (md is not null)
            {
                if (cutPoint.At >= md.To)
                {
                    r = md.Next;
                    md.Next = null;
                }
                else
                {
                    var oldTo = md.To;
                    md.To = cutPoint.At;
                    var splinter = NewSlice(md.Type, md.SlicedFrom, cutPoint.At + 1, oldTo);
                    splinter.Next = md.Next;
                    md.Next = null;
                    r = splinter;
                }
            }
        }
        leftSegment = l;
        rightSegment = r;
    }

    /// <summary>Cuts a chain into what lies before <paramref name="a"/>, from <paramref name="a"/> to <paramref name="b"/>, and after <paramref name="b"/>.</summary>
    public void CutInterval(MarkdownItem? chainFrom, MdCharpos a, MdCharpos b,
        out MarkdownItem? leftSegment, out MarkdownItem? middleSegment, out MarkdownItem? rightSegment)
    {
        CutToJustBefore(chainFrom, a, out leftSegment, out var interstitial);
        CutToJustAt(interstitial, b, out interstitial, out rightSegment);
        middleSegment = interstitial;
    }

    // ------------------------------------------------------------------------
    // Link references

    public static MdLinksDictionary NewLinksDictionary() => new();

    /// <summary>Records a link reference definition; the first definition of a label wins.</summary>
    public void Create(MdLinksDictionary? dict, TextStream label, TextStream? destination, TextStream? title)
    {
        if (dict is null) return;
        NormaliseLinkLabel(label);
        if (Tracing)
        {
            F.Print("[%S] := %S", label, destination);
            if (Str.Len(title) > 0) F.Print(" with title %S", title);
            F.Print("\n");
        }
        var linkRef = new MdLinkDictionaryEntry { Destination = Str.Duplicate(destination), Title = Str.Duplicate(title) };
        if (Dictionaries.Find(dict.Dict, label) is null) Dictionaries.Create(dict.Dict, label).Value = linkRef;
    }

    public MdLinkDictionaryEntry? LookUp(MdLinksDictionary? dict, TextStream label)
    {
        if (dict is null) return null;
        if (Str.IsWhitespace(label)) return null;
        if (Str.Len(label) > 999) return null;
        if (Tracing) F.Print("Looking up reference '%S' -> ", label);
        NormaliseLinkLabel(label);
        if (Tracing) F.Print("'%S'\n", label);
        return (MdLinkDictionaryEntry?)Dictionaries.Find(dict.Dict, label)?.Value;
    }

    /// <summary>Collapses runs of white space to single spaces and case-folds, as CommonMark requires of labels.</summary>
    public static void NormaliseLinkLabel(TextStream label)
    {
        var normal = Streams.NewInMemory();
        var folded = new uint[4];
        for (int i = 0, ws = 0; i < Str.Len(label); i++)
        {
            var c = Str.GetAt(label, i);
            if (c is ' ' or '\t' or '\n')
            {
                ws = 1;
                continue;
            }
            if (ws != 0) Streams.PutC(' ', normal);
            ws = 0;
            Characters.FullUnicodeFold(c, folded);
            for (var j = 0; j < 4; j++)
                if (folded[j] != 0) Streams.PutC(folded[j], normal);
        }
        Str.Clear(label);
        Streams.Copy(label, normal);
    }

    // ------------------------------------------------------------------------
    // Debugging

    public void DebugChar(TextStream? output, uint c)
    {
        switch (c)
        {
            case 0: F.WriteTo(output, "NULL"); break;
            case '\n': F.WriteTo(output, "NEWLINE"); break;
            case '\t': F.WriteTo(output, "TAB"); break;
            case ' ': F.WriteTo(output, "SPACE"); break;
            case 0xA0: F.WriteTo(output, "NONBREAKING-SPACE"); break;
            default: F.WriteTo(output, "'%c'", c); break;
        }
    }

    public void DebugCharBriefly(TextStream? output, uint c)
    {
        switch (c)
        {
            case 0: F.WriteTo(output, "\\x0000"); break;
            case '\n': F.WriteTo(output, "\\n"); break;
            case '\t': F.WriteTo(output, "\\t"); break;
            case '\\': F.WriteTo(output, "\\\\"); break;
            default: F.WriteTo(output, "%c", c); break;
        }
    }

    public void DebugPos(TextStream? output, MdCharpos a)
    {
        if (!Somewhere(a)) { F.WriteTo(output, "{nowhere}"); return; }
        F.WriteTo(output, "{");
        DebugItem(output, a.Md);
        F.WriteTo(output, " at %d = ", a.At);
        DebugChar(output, Get(a));
        F.WriteTo(output, "}");
    }

    public void DebugInterval(TextStream? output, MdCharpos a, MdCharpos b)
    {
        if (!Somewhere(a)) { F.WriteTo(output, "NONE\n"); return; }
        F.WriteTo(output, "[");
        DebugPos(output, a);
        F.WriteTo(output, "...");
        DebugPos(output, b);
        F.WriteTo(output, " - ");
        for (var pos = a; Somewhere(pos); pos = Advance(pos))
        {
            DebugChar(output, Get(pos));
            if (PosEq(pos, b)) break;
            F.WriteTo(output, ",");
        }
        F.WriteTo(output, "]\n");
    }

    public void DebugItem(TextStream? output, MarkdownItem? md)
    {
        if (md is null) { F.WriteTo(output, "<no-item>"); return; }
        if (md.Open == 1) F.WriteTo(output, "*");
        if (md.Open == 0) F.WriteTo(output, ".");
        F.WriteTo(output, "%S-", ItemTypeName(md.Type));
        F.WriteTo(output, "M%d", md.Id);
        if (md.CopiedFrom is not null) F.WriteTo(output, "<-M%d", md.CopiedFrom.Id);
        if (md.SlicedFrom is not null)
        {
            F.WriteTo(output, "(%d = '", md.From);
            for (var i = md.From; i <= md.To; i++) DebugCharBriefly(output, Str.GetAt(md.SlicedFrom, i));
            F.WriteTo(output, "' = %d", md.To);
            F.WriteTo(output, ")");
        }
        else if (Str.Len(md.Stashed) > 0)
        {
            F.WriteTo(output, " = (", md.From);
            for (var i = 0; i < Str.Len(md.Stashed); i++) DebugCharBriefly(output, Str.GetAt(md.Stashed, i));
            F.WriteTo(output, ")");
        }
        if (md.Type == Mit.Tickbox) F.WriteTo(output, GetTickState(md) ? "-ticked" : "-unticked");
        if (md.Type == Mit.File) F.WriteTo(output, ": %f", md.UserState);
        if (md.Type == Mit.Link && md.Details > 0) F.WriteTo(output, ": footnote cue %d", md.Details);
        if (md.Type == Mit.Gate) F.WriteTo(output, md.Details != 0 ? "-if-true" : "-if-false");
        if (md.Type == Mit.InlineHtml && GetFilteredState(md)) F.WriteTo(output, "-filtered");
        if (md.WhitespaceFollows) F.WriteTo(output, "+ws");
    }

    public void DebugSubtree(TextStream? output, MarkdownItem? md)
    {
        mdDbCycleCount++;
        DebugItemR(output, md);
    }

    public void DebugChain(TextStream? output, MarkdownItem? md) => DebugChainLabel(output, md, Str.Literal("CHAIN"));

    public void DebugChainLabel(TextStream? output, MarkdownItem? md, TextStream? label)
    {
        mdDbCycleCount++;
        F.WriteTo(output, "%S:\n", label);
        Streams.Indent(output);
        if (md is not null)
        {
            for (; md is not null; md = md.Next)
            {
                F.WriteTo(output, " -> ");
                DebugItemR(output, md);
            }
        }
        else
        {
            F.WriteTo(output, "<none>\n");
        }
        Streams.Outdent(output);
    }

    public void DebugItemR(TextStream? output, MarkdownItem? md)
    {
        if (md is null) return;
        DebugItem(output, md);
        if (md.CycleCount == mdDbCycleCount)
        {
            F.WriteTo(output, "AGAIN!\n");
        }
        else
        {
            md.CycleCount = mdDbCycleCount;
            F.WriteTo(output, "\n");
            Streams.Indent(output);
            for (var c = md.Down; c is not null; c = c.Next) DebugItemR(output, c);
            Streams.Outdent(output);
        }
    }
}

/// <summary>Rendering modes, combinable as bits (upstream's <c>*_MDRMODE</c> values).</summary>
public static class MdrMode
{
    public const int Tags = 0x0001;
    public const int Escapes = 0x0002;
    public const int Uri = 0x0004;
    public const int Raw = 0x0008;
    public const int Loose = 0x0010;
    public const int Entities = 0x0020;
    public const int Filtered = 0x0040;
    public const int ToLower = 0x0080;
    public const int ExampleBodies = 0x0100;
    public const int ExistingPar = 0x0200;
}
