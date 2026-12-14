// Ported from inweb, foundation module: Chapter 5/Markdown Phase I.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// A positional marker such as <c>&gt;</c>, <c>*</c> or <c>7)</c> at the start of a line
/// (upstream's <c>positional_marker</c>). Markers live in a fixed array in the
/// <see cref="MdDocState"/> and are cleared and reused in place, as upstream's are.
/// </summary>
public sealed class PositionalMarker
{
    /// <summary><see cref="Mit.BlockQuote"/>, <see cref="Mit.OrderedListItem"/>, <see cref="Mit.UnorderedListItem"/> or <see cref="Mit.FootnoteBody"/>; 0 if unused.</summary>
    public int ItemType;

    /// <summary>Minimum required indentation for subsequent lines to continue.</summary>
    public int Indent;

    /// <summary>Character position (not string index) of the start of the marker.</summary>
    public int At;

    /// <summary>For example, 2 for <c>7) </c>: the non-whitespace characters only.</summary>
    public int Width;

    /// <summary>For example, 7 for <c>7) </c>.</summary>
    public int ListItemValue;

    /// <summary>For example, <c>)</c> for <c>7) </c>.</summary>
    public uint ListItemFlavour;

    public bool ContinuesFromEarlierLine;
    public int BlankCounts;
}

/// <summary>State needed while parsing a fenced code block (upstream's <c>md_fencing_data</c>).</summary>
public sealed class MdFencingData
{
    /// <summary>The character used in the fence syntax, or 0 when no fenced code block is being parsed.</summary>
    public uint Material;
    public int Width;
    public MarkdownItem? FencedCode;

    /// <summary>Measured as a position, not a string index; -1 means none.</summary>
    public int LeftMargin;
}

/// <summary>The state of phase I parsing, kept between lines (upstream's <c>md_doc_state</c>).</summary>
public sealed class MdDocState
{
    public required MarkdownVariation Variation { get; init; }

    public required MarkdownItem TreeHead { get; init; }

    public MdLinksDictionary? LinkReferences { get; init; }

    /// <summary>The container stack: <see cref="Containers"/>[0] is the document head.</summary>
    public MarkdownItem?[] Containers { get; } = new MarkdownItem?[MdBlockParser.MaxMarkdownContainerDepth];

    public int ContainerSp;

    /// <summary>The marker stack, indexed from 1 to correspond with the container stack.</summary>
    public PositionalMarker[] Markers { get; } = CreateMarkers();

    public int MarkerSp;
    public int TemporaryMarkerLimit;

    public MarkdownItem? ReceivingParagraph;
    public MarkdownItem? ReceivingCodeItem;
    public MarkdownItem? ReceivingHtml;
    public TextStream BlankMatterAfterReceiver { get; set; } = Str.New();

    public MdFencingData Fencing { get; } = new();

    public int HtmlEndCondition;

    private static PositionalMarker[] CreateMarkers()
    {
        var markers = new PositionalMarker[MdBlockParser.MaxMarkdownContainerDepth];
        for (var i = 0; i < markers.Length; i++) markers[i] = new PositionalMarker();
        return markers;
    }
}

/// <summary>
/// Phase I of the Markdown parser: reading a series of lines into a tree of
/// container and leaf blocks (upstream's <c>MDBlockParser::</c>).
/// </summary>
public sealed class MdBlockParser(Markdown md)
{
    /// <summary>The hard maximum nesting depth of list items and block quotes (upstream's <c>MAX_MARKDOWN_CONTAINER_DEPTH</c>).</summary>
    public const int MaxMarkdownContainerDepth = 128;

    // Interpretations of a line (upstream's *_MDINTERPRETATION values).
    private const int NoMdInterpretations = 12;
    private const int WhitespaceMdInterpretation = 1;
    private const int ThematicMdInterpretation = 2;
    private const int AtxHeadingMdInterpretation = 3;
    private const int SetextUnderlineMdInterpretation = 4;
    private const int HtmlMdInterpretation = 5;
    private const int CodeFenceOpenMdInterpretation = 6;
    private const int CodeFenceCloseMdInterpretation = 7;
    private const int CodeBlockMdInterpretation = 8;
    private const int FencedCodeBlockMdInterpretation = 9;
    private const int HtmlContinuationMdInterpretation = 10;
    private const int LazyContinuationMdInterpretation = 11;

    // HTML block start and end conditions (upstream's *_MDHTMLC values): CommonMark types 1 to 7.
    private const int PreMdHtmlc = 1;
    private const int CommentMdHtmlc = 2;
    private const int QueryMdHtmlc = 3;
    private const int PlingMdHtmlc = 4;
    private const int CdataMdHtmlc = 5;
    private const int MiscSingleMdHtmlc = 6;
    private const int MiscPairMdHtmlc = 7;

    private const int NotApplicable = 2;

    private FoundationModule F => md.F;

    // ------------------------------------------------------------------------
    // State

    public MdDocState Initialise(MarkdownVariation variation, MarkdownItem tree, MdLinksDictionary dict)
    {
        var state = new MdDocState { Variation = variation, TreeHead = tree, LinkReferences = dict };

        state.MarkerSp = 0;
        for (var i = 0; i < MaxMarkdownContainerDepth; i++) ClearMarker(state.Markers[i]);
        LiftMarkerLimit(state);

        state.ContainerSp = 1;
        for (var i = 0; i < MaxMarkdownContainerDepth; i++) state.Containers[i] = null;
        state.Containers[0] = tree;

        state.ReceivingParagraph = null;
        state.ReceivingCodeItem = null;
        state.ReceivingHtml = null;
        state.BlankMatterAfterReceiver = Str.New();

        ClearFencingData(state);
        ClearHtmlData(state);

        OpenBlock(state, tree);
        return state;
    }

    // ------------------------------------------------------------------------
    // Receivers

    public static MarkdownItem? LatestParagraph(MdDocState state) => state.ReceivingParagraph;

    public static MarkdownItem? LatestHtmlBlock(MdDocState state) => state.ReceivingHtml;

    public static MarkdownItem? LatestCodeBlock(MdDocState state) => state.ReceivingCodeItem;

    public static MarkdownItem? LatestReceiver(MdDocState state, int type) => type switch
    {
        Mit.Paragraph => state.ReceivingParagraph,
        Mit.CodeBlock => state.ReceivingCodeItem,
        Mit.Html => state.ReceivingHtml,
        _ => null,
    };

    public static void MakeReceiver(MdDocState state, MarkdownItem? block)
    {
        if (block is not null)
        {
            switch (block.Type)
            {
                case Mit.Paragraph: state.ReceivingParagraph = block; break;
                case Mit.CodeBlock: state.ReceivingCodeItem = block; break;
                case Mit.Html: state.ReceivingHtml = block; break;
            }
        }
        Str.Clear(state.BlankMatterAfterReceiver);
    }

    public static void RemoveReceiver(MdDocState state, MarkdownItem? block)
    {
        if (block is null) return;
        switch (block.Type)
        {
            case Mit.Paragraph: state.ReceivingParagraph = null; break;
            case Mit.CodeBlock: state.ReceivingCodeItem = null; break;
            case Mit.Html: state.ReceivingHtml = null; break;
        }
    }

    public static void ClearFencingData(MdDocState state)
    {
        state.Fencing.Material = 0;
        state.Fencing.Width = 0;
        state.Fencing.FencedCode = null;
        state.Fencing.LeftMargin = -1;
    }

    public static void ClearHtmlData(MdDocState state) => state.HtmlEndCondition = 0;

    // ------------------------------------------------------------------------
    // Markers

    public static void ClearMarker(PositionalMarker marker)
    {
        marker.ItemType = 0;
        marker.Width = 0;
        marker.Indent = 0;
        marker.At = 0;
        marker.ContinuesFromEarlierLine = false;
        marker.ListItemValue = 0;
        marker.ListItemFlavour = 0;
        marker.BlankCounts = 0;
    }

    public static void ImposeMarkerLimit(MdDocState state, int limit) => state.TemporaryMarkerLimit = limit;

    public static void LiftMarkerLimit(MdDocState state) => state.TemporaryMarkerLimit = 100000000;

    /// <summary>Puts a new blank marker in place at level <paramref name="position"/>, counting from 1.</summary>
    public static PositionalMarker NewMarkerAt(MdDocState state, int position, int type)
    {
        if (type != Mit.BlockQuote && type != Mit.UnorderedListItem && type != Mit.OrderedListItem && type != Mit.FootnoteBody)
            InternalErrorException.Raise("bad type for marker stack", "inweb/foundation-module/Chapter 5/Markdown Phase I.w", 286);
        if (position <= 0 || position >= MaxMarkdownContainerDepth)
            InternalErrorException.Raise("marker out of range", "inweb/foundation-module/Chapter 5/Markdown Phase I.w", 288);
        var marker = state.Markers[position];
        ClearMarker(marker);
        marker.ItemType = type;
        return marker;
    }

    public static PositionalMarker? MarkerAt(MdDocState state, int position)
    {
        if (position <= 0 || position >= MaxMarkdownContainerDepth) return null;
        var marker = state.Markers[position];
        return marker.ItemType == 0 ? null : marker;
    }

    public void DebugPositionalStack(TextStream? output, MdDocState state)
    {
        for (var i = 1; i < MaxMarkdownContainerDepth; i++)
        {
            if (i == state.MarkerSp) F.WriteTo(output, "[top] ");
            if (i > state.MarkerSp && state.Markers[i].ItemType == 0) break;
            DebugMarker(output, state.Markers[i], i == state.MarkerSp - 1);
        }
        if (state.MarkerSp == 0) F.WriteTo(output, "empty");
        F.WriteTo(output, "\n");
    }

    public void DebugMarker(TextStream? output, PositionalMarker? marker, bool inFull)
    {
        if (marker is null) { F.WriteTo(output, "<no-marker>"); return; }
        if (marker.ContinuesFromEarlierLine) F.WriteTo(output, "continuing:");
        switch (marker.ItemType)
        {
            case Mit.BlockQuote: F.WriteTo(output, "> "); break;
            case Mit.FootnoteBody: F.WriteTo(output, "[%d] ", marker.ListItemValue); break;
            case Mit.UnorderedListItem: F.WriteTo(output, "(%c) ", marker.ListItemFlavour); break;
            case Mit.OrderedListItem: F.WriteTo(output, "%d%c ", marker.ListItemValue, marker.ListItemFlavour); break;
            default: F.WriteTo(output, "<invalid-marker>"); break;
        }
        if (inFull)
        {
            F.WriteTo(output, "[at=%d] ", marker.At);
            F.WriteTo(output, "[min-indent=%d] ", marker.Indent);
            if (marker.BlankCounts != 0) F.WriteTo(output, "[blanks=%d] ", marker.BlankCounts);
        }
    }

    /// <summary>A block quote marker is a <c>&gt;</c>; success is indicated by advancing the scanner.</summary>
    public static TabbedStringIterator BlockQuoteMarker(TabbedStringIterator lineScanner)
    {
        if (TabbedStr.GetCharacter(ref lineScanner) != '>') return lineScanner;
        TabbedStr.Advance(ref lineScanner);
        return lineScanner;
    }

    /// <summary>Bullet list markers are <c>-</c>, <c>+</c> or <c>*</c>, the character being the "flavour".</summary>
    public static TabbedStringIterator BulletListMarker(TabbedStringIterator lineScanner, ref uint flavour)
    {
        var old = lineScanner;
        if (ThematicMarker(lineScanner.Line, TabbedStr.GetIndex(ref lineScanner))) return old;
        var c = TabbedStr.GetCharacter(ref lineScanner);
        if (c is '-' or '+' or '*')
        {
            TabbedStr.Advance(ref lineScanner);
            flavour = c;
        }
        return lineScanner;
    }

    /// <summary>Ordered list markers are <c>N)</c> or <c>N.</c>, with up to 9 decimal digits.</summary>
    public static TabbedStringIterator OrderedListMarker(TabbedStringIterator lineScanner, ref int v, ref uint flavour)
    {
        var old = lineScanner;
        if (ThematicMarker(lineScanner.Line, TabbedStr.GetIndex(ref lineScanner))) return old;
        var c = TabbedStr.GetCharacter(ref lineScanner);
        int dc = 0, val = 0;
        while (Characters.IsAsciiDigit(c))
        {
            val = unchecked(10 * val + (int)(c - '0'));
            TabbedStr.Advance(ref lineScanner);
            dc++;
            c = TabbedStr.GetCharacter(ref lineScanner);
        }
        if (dc is < 1 or > 9) return old;
        c = TabbedStr.GetCharacter(ref lineScanner);
        if (c is '.' or ')')
        {
            flavour = c;
            v = val;
            TabbedStr.Advance(ref lineScanner);
            return lineScanner;
        }
        return old;
    }

    /// <summary>Footnote text markers are <c>[N]</c>, with up to 9 decimal digits, the first not 0.</summary>
    public static TabbedStringIterator FootnoteTextMarker(TabbedStringIterator lineScanner, ref int v)
    {
        var old = lineScanner;
        if (ThematicMarker(lineScanner.Line, TabbedStr.GetIndex(ref lineScanner))) return old;
        var c = TabbedStr.GetCharacter(ref lineScanner);
        if (c != '[') return old;
        TabbedStr.Advance(ref lineScanner);
        int dc = 0, val = 0;
        c = TabbedStr.GetCharacter(ref lineScanner);
        while (Characters.IsAsciiDigit(c))
        {
            if (c == '0' && val == 0) return old;
            val = unchecked(10 * val + (int)(c - '0'));
            TabbedStr.Advance(ref lineScanner);
            dc++;
            c = TabbedStr.GetCharacter(ref lineScanner);
        }
        if (dc is < 1 or > 9) return old;
        c = TabbedStr.GetCharacter(ref lineScanner);
        if (c == ']')
        {
            v = val;
            TabbedStr.Advance(ref lineScanner);
            return lineScanner;
        }
        return old;
    }

    /// <summary>Whether the line from <paramref name="index"/> is a thematic break such as <c>* * *</c>.</summary>
    public static bool ThematicMarker(TextStream? line, int index)
    {
        var c = Str.GetAt(line, index);
        if (c is '-' or '_' or '*')
        {
            var ornamentCount = 1;
            for (var j = index + 1; j < Str.Len(line); j++)
            {
                var d = Str.GetAt(line, j);
                if (d == c)
                {
                    if (ornamentCount > 0) ornamentCount++;
                }
                else if (d != ' ' && d != '\t')
                {
                    ornamentCount = 0;
                }
            }
            if (ornamentCount >= 3) return true;
        }
        return false;
    }

    /// <summary>
    /// Moves the scanner past the positional markers at the start of a line; returns the
    /// number of markers read plus 1.
    /// </summary>
    public static int ParsePositionalMarkers(MdDocState state, ref TabbedStringIterator lineScanner)
    {
        var sp = 1;
        var leftMargin = TabbedStr.SpacesAvailable(ref lineScanner);

        while (true)
        {
            if (sp >= MaxMarkdownContainerDepth) break;
            if (sp >= state.TemporaryMarkerLimit) break;

            var rewindPoint = lineScanner;

            var interruptsParagraph = LatestParagraph(state) is not null;
            if (sp < state.ContainerSp && state.Containers[sp]!.Type is Mit.UnorderedListItem or Mit.OrderedListItem)
                interruptsParagraph = false;

            var available = TabbedStr.SpacesAvailable(ref lineScanner);

            // Is there enough space here to be able to infer a continuation of a marker?
            var marker = MarkerAt(state, sp);
            if (sp < state.MarkerSp && marker is not null && marker.ItemType != Mit.BlockQuote &&
                (TabbedStr.BlankFromHere(ref lineScanner) || available >= marker.Indent))
            {
                TabbedStr.EatSpaces(state.Markers[sp].Indent, ref lineScanner);
                marker.ContinuesFromEarlierLine = true;
                sp++;
                continue;
            }

            // Is there an explicit marker here?
            if (available < 4)
            {
                TabbedStr.EatSpaces(available, ref lineScanner);
                var startsAt = lineScanner;

                if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.BlockQuotes))
                {
                    var adv = BlockQuoteMarker(startsAt);
                    var blackWidth = TabbedStr.GetPosition(ref adv) - TabbedStr.GetPosition(ref lineScanner);
                    if (blackWidth > 0)
                    {
                        TabbedStr.EatSpace(ref adv);
                        var whiteWidth = blackWidth;
                        lineScanner = adv;
                        var bqM = NewMarkerAt(state, sp, Mit.BlockQuote);
                        bqM.Width = blackWidth;
                        bqM.At = TabbedStr.GetPosition(ref startsAt);
                        bqM.Indent = whiteWidth + TabbedStr.SpacesAvailable(ref lineScanner);
                        if (sp == 1) bqM.Indent += leftMargin;
                        sp++;
                        continue;
                    }
                }

                if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.UnorderedLists))
                {
                    uint flavour = 0;
                    var adv = BulletListMarker(startsAt, ref flavour);
                    var blackWidth = TabbedStr.GetPosition(ref adv) - TabbedStr.GetPosition(ref lineScanner);
                    if (blackWidth > 0)
                    {
                        var next = TabbedStr.GetCharacter(ref adv);
                        if (next is ' ' or 0)
                        {
                            TabbedStr.EatSpace(ref adv);
                            var whiteWidth = TabbedStr.GetPosition(ref adv) - TabbedStr.GetPosition(ref lineScanner);
                            lineScanner = adv;
                            if (TabbedStr.BlankFromHere(ref lineScanner) && interruptsParagraph)
                            {
                                lineScanner = rewindPoint;
                            }
                            else
                            {
                                var liM = NewMarkerAt(state, sp, Mit.UnorderedListItem);
                                liM.Width = blackWidth;
                                liM.At = TabbedStr.GetPosition(ref startsAt);
                                liM.Indent = whiteWidth + TabbedStr.SpacesAvailable(ref lineScanner);
                                if (sp == 1) liM.Indent += leftMargin;
                                liM.ListItemFlavour = flavour;
                                sp++;
                                continue;
                            }
                        }
                    }
                }

                if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.OrderedLists))
                {
                    uint flavour = 0;
                    var val = 0;
                    var adv = OrderedListMarker(startsAt, ref val, ref flavour);
                    var blackWidth = TabbedStr.GetPosition(ref adv) - TabbedStr.GetPosition(ref lineScanner);
                    if (blackWidth > 0)
                    {
                        var next = TabbedStr.GetCharacter(ref adv);
                        if (next is ' ' or 0)
                        {
                            TabbedStr.EatSpace(ref adv);
                            var whiteWidth = TabbedStr.GetPosition(ref adv) - TabbedStr.GetPosition(ref lineScanner);
                            lineScanner = adv;
                            if ((TabbedStr.BlankFromHere(ref lineScanner) || val != 1) && interruptsParagraph)
                            {
                                lineScanner = rewindPoint;
                            }
                            else
                            {
                                var liM = NewMarkerAt(state, sp, Mit.OrderedListItem);
                                liM.Width = blackWidth;
                                liM.At = TabbedStr.GetPosition(ref startsAt);
                                liM.Indent = whiteWidth + TabbedStr.SpacesAvailable(ref lineScanner);
                                if (sp == 1) liM.Indent += leftMargin;
                                liM.ListItemFlavour = flavour;
                                liM.ListItemValue = val;
                                sp++;
                                continue;
                            }
                        }
                    }
                }

                if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.Footnotes))
                {
                    var val = 0;
                    var adv = FootnoteTextMarker(startsAt, ref val);
                    var blackWidth = TabbedStr.GetPosition(ref adv) - TabbedStr.GetPosition(ref lineScanner);
                    if (blackWidth > 0)
                    {
                        var next = TabbedStr.GetCharacter(ref adv);
                        if (next is ' ' or 0)
                        {
                            TabbedStr.EatSpace(ref adv);
                            var whiteWidth = TabbedStr.GetPosition(ref adv) - TabbedStr.GetPosition(ref lineScanner);
                            lineScanner = adv;
                            if ((TabbedStr.BlankFromHere(ref lineScanner) || val != 1) && interruptsParagraph)
                            {
                                lineScanner = rewindPoint;
                            }
                            else
                            {
                                var liM = NewMarkerAt(state, sp, Mit.FootnoteBody);
                                liM.Width = blackWidth;
                                liM.At = TabbedStr.GetPosition(ref startsAt);
                                liM.Indent = whiteWidth + TabbedStr.SpacesAvailable(ref lineScanner);
                                if (sp == 1) liM.Indent += leftMargin;
                                liM.ListItemValue = val;
                                sp++;
                                continue;
                            }
                        }
                    }
                }

                lineScanner = rewindPoint;
            }
            break;
        }
        return sp;
    }

    /// <summary>The innermost marker on the stack, or null.</summary>
    public static PositionalMarker? InnermostMarker(MdDocState state)
    {
        if (state.MarkerSp == 1) return null;
        return MarkerAt(state, state.MarkerSp - 1);
    }

    public static bool MarkerIsListEntry(PositionalMarker? marker) =>
        marker is { ItemType: Mit.OrderedListItem or Mit.UnorderedListItem };

    public static bool MarkerIsNewListEntry(PositionalMarker? marker) =>
        MarkerIsListEntry(marker) && !marker!.ContinuesFromEarlierLine;

    public static bool MarkerIsNewFootnoteBody(PositionalMarker? marker) =>
        marker is { ItemType: Mit.FootnoteBody, ContinuesFromEarlierLine: false };

    // ------------------------------------------------------------------------
    // Containers

    /// <summary>Changes a block's type, keeping the receivers straight; <paramref name="state"/> may be null.</summary>
    public void ChangeType(MdDocState? state, MarkdownItem? block, int t)
    {
        if (block is null) InternalErrorException.Raise("no block", "inweb/foundation-module/Chapter 5/Markdown Phase I.w", 702);
        if (md.Tracing)
        {
            F.Print("Change type: ");
            md.DebugItem(F.StdOut, block);
        }
        if (state is not null && block!.Open != 0) RemoveReceiver(state, block);
        block!.Type = t;
        if (state is not null && block.Open != 0) MakeReceiver(state, block);
        if (md.Tracing)
        {
            F.Print(" -> ");
            md.DebugItem(F.StdOut, block);
            F.Print("\n");
        }
    }

    /// <summary>Marks a block as being followed by white space line(s) in its own container.</summary>
    public void MarkBlockWithWs(MdDocState? state, MarkdownItem? block)
    {
        if (block is null) return;
        if (md.Tracing)
        {
            F.Print("Mark as whitespace-following: ");
            md.DebugItem(F.StdOut, block);
        }
        block.WhitespaceFollows = true;
    }

    public void OpenBlock(MdDocState state, MarkdownItem block)
    {
        if (block.Open == NotApplicable)
        {
            block.Open = 1;
            CloseBlock(state, LatestReceiver(state, block.Type));
            MakeReceiver(state, block);
        }
    }

    public void CloseBlock(MdDocState state, MarkdownItem? at)
    {
        if (at is null) return;
        if (at.Open != 1) return;
        if (md.Tracing)
        {
            F.Print("Closing: ");
            md.DebugItem(F.StdOut, at);
            F.Print("\n");
            Streams.Indent(F.StdOut);
        }
        at.Open = 0;
        for (var ch = at.Down; ch is not null; ch = ch.Next) CloseBlock(state, ch);
        if (md.Tracing) Streams.Outdent(F.StdOut);
        RemoveReceiver(state, at);
        RemoveLinkReferences(state, at);
    }

    /// <summary>Opens a new leaf block and joins it to the innermost container.</summary>
    public void TurnOverANewLeaf(MdDocState state, MarkdownItem block)
    {
        OpenBlock(state, block);
        Markdown.AddTo(block, state.Containers[state.ContainerSp - 1]!);
    }

    /// <summary>Whether the markers currently in place would cause a change in the container stack.</summary>
    public static bool ContainerWillChange(MdDocState state)
    {
        if (state.MarkerSp > state.ContainerSp) return true;
        for (var sp = 1; sp < state.MarkerSp; sp++)
        {
            var marker = MarkerAt(state, sp)!;
            if (marker.ItemType != state.Containers[sp]!.Type) return true;
            if (MarkerIsNewListEntry(marker)) return true;
            if (MarkerIsNewFootnoteBody(marker)) return true;
        }
        return false;
    }

    // ------------------------------------------------------------------------
    // The main function

    /// <summary>Adds one line of source to the document tree.</summary>
    public void AddToDocument(MdDocState state, TextStream line)
    {
        if (md.Tracing)
        {
            F.Print("=======\nAdding '%S' to tree:\n", line);
            md.DebugSubtree(F.StdOut, state.TreeHead);
            F.Print("Positional stack carried over: ");
            DebugPositionalStack(F.StdOut, state);
            if (state.TemporaryMarkerLimit < 100000000)
                F.Print("(Marker limit %d is in force)", state.TemporaryMarkerLimit);
        }

        var markerSpLeftOverFromLastLine = state.MarkerSp;

        var lineScanner = TabbedStr.New(line, 4);

        // Parse the left margin and the positional markers.
        state.MarkerSp = ParsePositionalMarkers(state, ref lineScanner);

        // Parse the white space between the markers and the content.
        var indentation = false;
    ReparseIntervening:
        var innermost = InnermostMarker(state);
        // If the line is blank from here on, some of it may still be content.
        if (TabbedStr.BlankFromHere(ref lineScanner) && innermost is not null && innermost.ContinuesFromEarlierLine)
            TabbedStr.Seek(ref lineScanner, innermost.At + innermost.Indent);

        var interveningSpaceWidth = TabbedStr.SpacesAvailable(ref lineScanner);

        if (interveningSpaceWidth >= 4 && MarkdownVariations.Supports(state.Variation, MarkdownFeatures.IndentedCodeBlocks))
        {
            // This line is indented enough to be part of an indented code block.
            indentation = true;
            interveningSpaceWidth = 4;
            if (MarkerIsNewListEntry(innermost) || MarkerIsNewFootnoteBody(innermost))
            {
                if (md.Tracing)
                    F.Print("Opening line is code rule applies, and sets pos indent[%d] = %d\n",
                        state.MarkerSp, innermost!.Width + 1);
                innermost!.Indent = innermost.Width + 1;
            }
        }

        if (TabbedStr.BlankFromHere(ref lineScanner))
        {
            if (MarkerIsNewListEntry(innermost))
            {
                // This line will open a list item with no content as yet.
                if (md.Tracing)
                    F.Print("Opening line is empty rule applies, and sets pos indent[%d] = %d\n",
                        state.MarkerSp, innermost!.Width + 1);
                innermost!.Indent = innermost.Width + 1;
                innermost.BlankCounts = 1;
            }
            else if (MarkerIsListEntry(innermost))
            {
                // But a list item cannot begin with two empty lines.
                if (innermost!.BlankCounts > 0)
                {
                    if (md.Tracing) F.Print("Blank after blank opening rule applies\n");
                    MarkBlockWithWs(state, state.Containers[state.MarkerSp - 1]);
                    state.MarkerSp--;
                    goto ReparseIntervening;
                }
            }
        }

        TabbedStr.EatSpaces(interveningSpaceWidth, ref lineScanner);

        if (md.Tracing)
        {
            F.Print("Line '%S' ", line);
            F.Print("\n");
            F.Print("New positional stack: ");
            DebugPositionalStack(F.StdOut, state);
        }

        ParseContent(state, line, ref lineScanner, indentation, markerSpLeftOverFromLastLine);
    }

    private void ParseContent(MdDocState state, TextStream line, ref TabbedStringIterator lineScanner,
        bool indentation, int markerSpLeftOverFromLastLine)
    {
        var contentIndex = TabbedStr.GetIndex(ref lineScanner);

        if (md.Tracing)
        {
            if (indentation) F.Print("Indentation present. ");
            F.Print("Content: '");
            for (var i = contentIndex; i < Str.Len(line); i++) md.DebugCharBriefly(F.StdOut, Str.GetAt(line, i));
            F.Print("'\n");
        }

        // Work out the possible interpretations of this content.
        var interpretations = new bool[NoMdInterpretations];
        var details = new int[NoMdInterpretations];
        for (var which = 0; which < NoMdInterpretations; which++)
            interpretations[which] = CanInterpretAs(state, line, indentation, contentIndex, which, null, ref details[which]);

        // Is this a lazy continuation?
        if (LatestParagraph(state) is not null && !ContainerWillChange(state))
        {
            var lazy = true;
            if (interpretations[SetextUnderlineMdInterpretation] && state.MarkerSp == state.ContainerSp)
                interpretations[ThematicMdInterpretation] = false;
            for (var which = 0; which < NoMdInterpretations; which++)
            {
                if (!interpretations[which]) continue;
                if (which == SetextUnderlineMdInterpretation) continue;
                if (which == HtmlMdInterpretation && details[which] == MiscPairMdHtmlc) continue;
                lazy = false;
            }
            interpretations[LazyContinuationMdInterpretation] = lazy;
        }
        if (!interpretations[LazyContinuationMdInterpretation])
            interpretations[SetextUnderlineMdInterpretation] = false;

        if (md.Tracing)
        {
            F.Print("interpretations: ");
            var c = 0;
            for (var which = 0; which < NoMdInterpretations; which++)
            {
                if (!interpretations[which]) continue;
                c++;
                switch (which)
                {
                    case WhitespaceMdInterpretation: F.Print("white? "); break;
                    case ThematicMdInterpretation: F.Print("thematic? "); break;
                    case AtxHeadingMdInterpretation: F.Print("atx? "); break;
                    case SetextUnderlineMdInterpretation: F.Print("setext? "); break;
                    case HtmlMdInterpretation: F.Print("html-open? "); break;
                    case CodeFenceOpenMdInterpretation: F.Print("fence-open? "); break;
                    case CodeFenceCloseMdInterpretation: F.Print("fence-close? "); break;
                    case CodeBlockMdInterpretation: F.Print("code? "); break;
                    case FencedCodeBlockMdInterpretation: F.Print("fenced-code? "); break;
                    case LazyContinuationMdInterpretation: F.Print("lazy-continuation? "); break;
                    case HtmlContinuationMdInterpretation: F.Print("html-continuation? "); break;
                }
            }
            if (c == 0) F.Print("(none)");
            F.Print("\n");
            if (ContainerWillChange(state)) F.Print("Container change coming\n");
        }

        if (interpretations[LazyContinuationMdInterpretation])
        {
            // This is a lazy continuation.
            var sp = state.MarkerSp;
            state.MarkerSp = markerSpLeftOverFromLastLine;

            if (sp == state.ContainerSp && interpretations[SetextUnderlineMdInterpretation])
            {
                // Line is a setext underline and turns the existing paragraph into a heading.
                var c = Str.GetAt(line, contentIndex);
                var headb = LatestParagraph(state);
                if (headb is not null)
                {
                    RemoveLinkReferences(state, headb);
                    if (headb.Type == Mit.Empty)
                    {
                        LineOpensANewParagraph(state, line, contentIndex);
                        return;
                    }
                    ChangeType(state, headb, Mit.Heading);
                    Markdown.SetHeadingLevel(headb, c == '=' ? 1 : 2);
                    Str.TrimWhiteSpace(headb.Stashed);
                }
                return;
            }

            // Line continues an existing paragraph.
            var parb = LatestParagraph(state);
            if (parb is { Type: Mit.Paragraph })
            {
                F.WriteTo(parb.Stashed, "\n");
                for (var i = contentIndex; i < Str.Len(line); i++) Streams.PutC(Str.GetAt(line, i), parb.Stashed);
            }
            else
            {
                InternalErrorException.Raise("no paragraph is open after all", "inweb/foundation-module/Chapter 5/Markdown Phase I.w", 1307);
            }
            return;
        }

        // This is not a lazy continuation.
        if (LatestParagraph(state) is not null) CloseBlock(state, LatestParagraph(state));
        if (LatestCodeBlock(state) is not null && !interpretations[CodeBlockMdInterpretation] &&
            !interpretations[WhitespaceMdInterpretation])
            CloseBlock(state, LatestCodeBlock(state));

        MakeContainerStackAgree(state, interpretations);

        if (interpretations[HtmlContinuationMdInterpretation])
        {
            // Line is part of HTML.
            var latest = LatestHtmlBlock(state);
            if (latest is null)
            {
                EndTheHtmlBlock(state);
            }
            else
            {
                var ends = TestForHtmlEndCondition(state, line);
                if (latest is not null && !(ends && state.HtmlEndCondition is MiscSingleMdHtmlc or MiscPairMdHtmlc))
                    AddTextOfLineToHtmlBlock(state, line, contentIndex);
                if (ends) EndTheHtmlBlock(state);
                return;
            }
        }

        if (interpretations[CodeFenceOpenMdInterpretation])
        {
            // Line is an opening code fence.
            var postCount = details[CodeFenceOpenMdInterpretation];
            var infoString = Str.New();
            var ignored = 0;
            CanInterpretAs(state, line, indentation, contentIndex, CodeFenceOpenMdInterpretation, infoString, ref ignored);
            var c = Str.GetAt(line, contentIndex);
            var cb = md.NewItem(Mit.CodeBlock);
            cb.Stashed = Str.New();
            cb.InfoString = infoString;
            TurnOverANewLeaf(state, cb);
            state.Fencing.LeftMargin = TabbedStr.GetPosition(ref lineScanner);
            state.Fencing.Material = c;
            state.Fencing.Width = postCount;
            state.Fencing.FencedCode = cb;
            MakeReceiver(state, cb);
            ImposeMarkerLimit(state, state.ContainerSp);
            return;
        }

        if (interpretations[CodeFenceCloseMdInterpretation])
        {
            // Line is a closing code fence.
            CloseTheCodeFence(state);
            return;
        }

        if (interpretations[FencedCodeBlockMdInterpretation])
        {
            // Line is part of a fenced code block.
            var codeBlock = state.Fencing.FencedCode!;
            if (state.Fencing.LeftMargin >= 0 && state.Fencing.LeftMargin < TabbedStr.GetPosition(ref lineScanner))
                TabbedStr.Seek(ref lineScanner, state.Fencing.LeftMargin);
            while (!TabbedStr.AtWholeCharacter(ref lineScanner))
            {
                Streams.PutC(' ', codeBlock.Stashed);
                TabbedStr.Advance(ref lineScanner);
            }
            for (var i = TabbedStr.GetIndex(ref lineScanner); i < Str.Len(line); i++)
                Streams.PutC(Str.GetAt(line, i), codeBlock.Stashed);
            Streams.PutC('\n', codeBlock.Stashed);
            return;
        }

        if (interpretations[WhitespaceMdInterpretation])
        {
            // Line is whitespace.
            var sp = state.ContainerSp - 1;
            if (state.Markers[sp].ContinuesFromEarlierLine)
            {
                if (state.Containers[sp]!.Down is not null)
                {
                    for (var ch = state.Containers[sp]!.Down; ch is not null; ch = ch.Next)
                        if (ch.Next is null && ch.Type != Mit.BlockQuote) MarkBlockWithWs(state, ch);
                }
                else
                {
                    MarkBlockWithWs(state, state.Containers[sp]);
                }
            }

            if (indentation)
                for (var i = contentIndex; i < Str.Len(line); i++)
                    Streams.PutC(Str.GetAt(line, i), state.BlankMatterAfterReceiver);
            Streams.PutC('\n', state.BlankMatterAfterReceiver);
            return;
        }

        if (interpretations[AtxHeadingMdInterpretation])
        {
            // Line is an ATX heading.
            var hashCount = details[AtxHeadingMdInterpretation];
            var headb = md.NewItem(Mit.Heading);
            Markdown.SetHeadingLevel(headb, hashCount);
            var h = Str.New();
            headb.Stashed = h;
            for (var i = contentIndex + hashCount; i < Str.Len(line); i++)
            {
                var c = Str.GetAt(line, i);
                if (Str.Len(h) == 0 && c is ' ' or '\t') continue;
                Streams.PutC(c, h);
            }
            while (Str.GetLastChar(h) is ' ' or '\t') Str.DeleteLastCharacter(h);
            for (var i = Str.Len(h) - 1; i >= 0; i--)
            {
                if (Str.GetAt(h, i) is ' ' or '\t')
                {
                    Str.Truncate(h, i);
                    break;
                }
                if (Str.GetAt(h, i) != '#') break;
                if (i == 0) Str.Clear(h);
            }
            while (Str.GetLastChar(h) is ' ' or '\t') Str.DeleteLastCharacter(h);
            TurnOverANewLeaf(state, headb);
            return;
        }

        if (interpretations[ThematicMdInterpretation])
        {
            // Line is a thematic break.
            var themb = md.NewItem(Mit.Thematic);
            TurnOverANewLeaf(state, themb);
            return;
        }

        if (interpretations[HtmlMdInterpretation])
        {
            // Line opens HTML.
            state.HtmlEndCondition = details[HtmlMdInterpretation];
            if (md.Tracing) F.Print("enter HTML with end_condition = %d\n", state.HtmlEndCondition);
            var htmlb = md.NewItem(Mit.Html);
            htmlb.Stashed = Str.New();
            TurnOverANewLeaf(state, htmlb);
            ImposeMarkerLimit(state, state.ContainerSp);
            AddTextOfLineToHtmlBlock(state, line, contentIndex);
            var ends = TestForHtmlEndCondition(state, line);
            if (ends) EndTheHtmlBlock(state);
            return;
        }

        if (interpretations[CodeBlockMdInterpretation])
        {
            // Line is part of an indented code block.
            var latest = LatestCodeBlock(state);
            if (latest is not null)
            {
                Streams.Copy(latest.Stashed, state.BlankMatterAfterReceiver);
                Str.Clear(state.BlankMatterAfterReceiver);
            }
            else
            {
                var cb = md.NewItem(Mit.CodeBlock);
                cb.Stashed = Str.New();
                state.Fencing.LeftMargin = -1;
                TurnOverANewLeaf(state, cb);
                latest = cb;
            }
            while (!TabbedStr.AtWholeCharacter(ref lineScanner))
            {
                Streams.PutC(' ', latest.Stashed);
                TabbedStr.Advance(ref lineScanner);
            }
            for (var i = TabbedStr.GetIndex(ref lineScanner); i < Str.Len(line); i++)
                Streams.PutC(Str.GetAt(line, i), latest.Stashed);
            Streams.PutC('\n', latest.Stashed);
            return;
        }

        LineOpensANewParagraph(state, line, contentIndex);
    }

    private void LineOpensANewParagraph(MdDocState state, TextStream line, int contentIndex)
    {
        var parb = md.NewItem(Mit.Paragraph);
        parb.Stashed = Str.New();
        TurnOverANewLeaf(state, parb);
        for (var i = contentIndex; i < Str.Len(line); i++) Streams.PutC(Str.GetAt(line, i), parb.Stashed);
    }

    /// <summary>Makes the container stack agree with the marker stack, closing and opening containers.</summary>
    private void MakeContainerStackAgree(MdDocState state, bool[] interpretations)
    {
        // Find the outermost point of current disagreement.
        int minSp = state.MarkerSp, maxSp = state.MarkerSp;
        if (state.ContainerSp < minSp) minSp = state.ContainerSp;
        if (state.ContainerSp > maxSp) maxSp = state.ContainerSp;
        var wipeDownToPos = minSp;
        for (var sp = 1; sp < minSp; sp++)
        {
            var marker = MarkerAt(state, sp);
            if (MarkerIsNewListEntry(marker) || MarkerIsNewFootnoteBody(marker))
            {
                wipeDownToPos = sp;
                break;
            }
        }
        if (md.Tracing)
        {
            F.Print("Stacks compared: ");
            if (wipeDownToPos == 1) F.Print(" WIPE");
            for (var sp = 1; sp < state.ContainerSp || sp < state.MarkerSp; sp++)
            {
                F.Print(" ");
                if (sp >= state.MarkerSp) F.Print("--");
                else DebugMarker(F.StdOut, MarkerAt(state, sp), true);
                F.Print(" vs ");
                if (sp >= state.ContainerSp) F.Print("--");
                else md.DebugItem(F.StdOut, state.Containers[sp]);
                if (sp + 1 == wipeDownToPos) F.Print(" WIPE");
            }
            F.Print("\n");
        }

        // Close all existing containers inside that point.
        for (var sp = state.ContainerSp - 1; sp >= wipeDownToPos; sp--)
        {
            CloseBlock(state, state.Containers[sp]);
            state.Containers[sp] = null;
        }
        state.ContainerSp = wipeDownToPos;
        if (state.ContainerSp < state.TemporaryMarkerLimit)
        {
            if (state.Fencing.Material != 0)
            {
                CloseTheCodeFence(state);
                interpretations[FencedCodeBlockMdInterpretation] = false;
            }
            else if (state.HtmlEndCondition != 0)
            {
                EndTheHtmlBlock(state);
                interpretations[HtmlContinuationMdInterpretation] = false;
            }
            LiftMarkerLimit(state);
        }

        // Open new containers as needed from that point to match the further markers.
        for (var sp = wipeDownToPos; sp < state.MarkerSp; sp++)
        {
            var marker = MarkerAt(state, sp)!;
            var newbq = md.NewItem(marker.ItemType);
            Markdown.SetItemNumberAndFlavour(newbq, marker.ListItemValue, marker.ListItemFlavour);
            Markdown.AddTo(newbq, state.Containers[sp - 1]!);
            state.Containers[state.ContainerSp++] = newbq;
            OpenBlock(state, newbq);
        }

        if (md.Tracing)
        {
            F.Print("Container stack:");
            for (var sp = 0; sp < state.ContainerSp; sp++)
            {
                F.Print(" -> ");
                md.DebugItem(F.StdOut, state.Containers[sp]);
            }
            F.Print("\n");
        }
    }

    private static void CloseTheCodeFence(MdDocState state)
    {
        ClearFencingData(state);
        LiftMarkerLimit(state);
    }

    private void EndTheHtmlBlock(MdDocState state)
    {
        var latest = LatestHtmlBlock(state);
        ClearHtmlData(state);
        LiftMarkerLimit(state);
        if (latest is not null) CloseBlock(state, latest);
    }

    private static void AddTextOfLineToHtmlBlock(MdDocState state, TextStream line, int contentIndex)
    {
        var latest = LatestHtmlBlock(state)!;
        var from = contentIndex;
        if (state.TemporaryMarkerLimit == 1) from = 0;
        for (var i = from; i < Str.Len(line); i++) Streams.PutC(Str.GetAt(line, i), latest.Stashed);
        Streams.PutC('\n', latest.Stashed);
    }

    private bool TestForHtmlEndCondition(MdDocState state, TextStream line)
    {
        var ends = false;
        if (LatestHtmlBlock(state) is null)
        {
            if (md.Tracing) F.Print("HTML forcibly ended by closure of container\n");
        }
        else
        {
            if (md.Tracing) F.Print("test '%S' for HTML_end_condition = %d\n", line, state.HtmlEndCondition);
            switch (state.HtmlEndCondition)
            {
                case PreMdHtmlc:
                    if (Str.IncludesInsensitive(line, Str.Literal("</pre>")) ||
                        Str.IncludesInsensitive(line, Str.Literal("</script>")) ||
                        Str.IncludesInsensitive(line, Str.Literal("</style>")) ||
                        Str.IncludesInsensitive(line, Str.Literal("</textarea>")))
                        ends = true;
                    break;
                case CommentMdHtmlc:
                    if (Str.Includes(line, Str.Literal("-->"))) ends = true;
                    break;
                case QueryMdHtmlc:
                    if (Str.Includes(line, Str.Literal("?>"))) ends = true;
                    break;
                case PlingMdHtmlc:
                    if (Str.Includes(line, Str.Literal("!>"))) ends = true;
                    break;
                case CdataMdHtmlc:
                    if (Str.Includes(line, Str.Literal("]]>"))) ends = true;
                    break;
                case MiscSingleMdHtmlc:
                case MiscPairMdHtmlc:
                    if (Str.IsWhitespace(line)) ends = true;
                    break;
            }
        }
        if (md.Tracing) F.Print("test outcome: %s\n", ends ? "yes" : "no");
        return ends;
    }

    // ------------------------------------------------------------------------
    // Finding interpretations

    /// <summary>
    /// Whether the content from <paramref name="contentIndex"/> can be read as the given
    /// interpretation. Lazy continuation is never tenable here: it is decided elsewhere.
    /// </summary>
    private bool CanInterpretAs(MdDocState state, TextStream line, bool indentation, int contentIndex, int which,
        TextStream? textDetails, ref int intDetail)
    {
        switch (which)
        {
            case WhitespaceMdInterpretation:
                for (var i = contentIndex; i < Str.Len(line); i++)
                    if (Str.GetAt(line, i) != ' ' && Str.GetAt(line, i) != '\t') return false;
                return true;

            case ThematicMdInterpretation:
                if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.IndentedCodeBlocks) && indentation) return false;
                if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.ThematicMarkers))
                    return ThematicMarker(line, contentIndex);
                return false;

            case AtxHeadingMdInterpretation:
                {
                    if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.IndentedCodeBlocks) && indentation) return false;
                    if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.AtxHeadings))
                    {
                        var hashCount = 0;
                        while (Str.GetAt(line, contentIndex + hashCount) == '#') hashCount++;
                        if (hashCount is >= 1 and <= 6 && Str.GetAt(line, contentIndex + hashCount) is ' ' or '\t' or 0)
                        {
                            intDetail = hashCount;
                            return true;
                        }
                    }
                    return false;
                }

            case SetextUnderlineMdInterpretation:
                {
                    if (LatestParagraph(state) is null) return false;
                    if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.IndentedCodeBlocks) && indentation) return false;
                    if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.SetextHeadings))
                    {
                        var c = Str.GetAt(line, contentIndex);
                        if (c is '-' or '=')
                        {
                            int ornamentCount = 1, extraneous = 0;
                            var j = contentIndex + 1;
                            for (; j < Str.Len(line); j++)
                            {
                                if (Str.GetAt(line, j) == c) ornamentCount++;
                                else break;
                            }
                            for (; j < Str.Len(line); j++)
                            {
                                var d = Str.GetAt(line, j);
                                if (d != ' ' && d != '\t') extraneous++;
                            }
                            if (ornamentCount > 0 && extraneous == 0) return true;
                        }
                    }
                    return false;
                }

            case CodeFenceOpenMdInterpretation:
            case CodeFenceCloseMdInterpretation:
                {
                    if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.IndentedCodeBlocks) && indentation) return false;
                    if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.FencedCodeBlocks))
                    {
                        if (which == CodeFenceOpenMdInterpretation && state.Fencing.Material != 0) return false;
                        if (which == CodeFenceCloseMdInterpretation && state.Fencing.Material == 0) return false;
                        var infoString = textDetails;
                        var c = Str.GetAt(line, contentIndex);
                        if (which == CodeFenceCloseMdInterpretation && state.Fencing.Material != c) return false;
                        if (c is '`' or '~')
                        {
                            var postCount = 0;
                            var j = contentIndex;
                            for (; j < Str.Len(line); j++)
                            {
                                if (Str.GetAt(line, j) == c) postCount++;
                                else break;
                            }
                            if (postCount >= 3)
                            {
                                if (which == CodeFenceCloseMdInterpretation && postCount < state.Fencing.Width) return false;
                                // Looks good so far, but what about the info string?
                                bool ambiguous = false, escaped = false;
                                var count = 0;
                                for (; j < Str.Len(line); j++)
                                {
                                    var d = Str.GetAt(line, j);
                                    if (!escaped && d == '\\' && Characters.IsAsciiPunctuation(Str.GetAt(line, j + 1)))
                                    {
                                        escaped = true;
                                    }
                                    else
                                    {
                                        if (!escaped && d == '`' && c == d) ambiguous = true;
                                        Streams.PutC(d, infoString);
                                        count++;
                                        escaped = false;
                                    }
                                }
                                Str.TrimWhiteSpace(infoString);
                                if (which == CodeFenceCloseMdInterpretation && count > 0) return false;
                                if (!ambiguous)
                                {
                                    intDetail = postCount;
                                    return true;
                                }
                            }
                        }
                    }
                    return false;
                }

            case HtmlMdInterpretation:
                {
                    if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.IndentedCodeBlocks) && indentation) return false;
                    if (!MarkdownVariations.Supports(state.Variation, MarkdownFeatures.HtmlBlocks)) return false;
                    if (Str.GetAt(line, contentIndex) != '<') return false;
                    var conditionType = HtmlStartCondition(line, contentIndex);
                    if (conditionType != 0)
                    {
                        intDetail = conditionType;
                        return true;
                    }
                    return false;
                }

            case CodeBlockMdInterpretation:
                if (LatestParagraph(state) is not null) return false;
                return indentation;

            case FencedCodeBlockMdInterpretation:
                return state.Fencing.Material != 0;

            case HtmlContinuationMdInterpretation:
                return LatestHtmlBlock(state) is not null && state.HtmlEndCondition != 0;

            case LazyContinuationMdInterpretation:
                return false;

            default:
                return false;
        }
    }

    /// <summary>
    /// Which of the seven CommonMark HTML block start conditions the line meets, testing
    /// type 5 before type 4 since type 4 implies type 5; 0 if none.
    /// </summary>
    private static int HtmlStartCondition(TextStream line, int contentIndex)
    {
        var i = contentIndex + 1; // the index after the <
        var tag = Streams.NewInMemory();
        for (; i < Str.Len(line); i++)
        {
            var c = Str.GetAt(line, i);
            if (c is ' ' or '\t' or '>') break;
            Streams.PutC(c, tag);
        }

        if (Str.EqInsensitive(tag, Str.Literal("pre")) || Str.EqInsensitive(tag, Str.Literal("script")) ||
            Str.EqInsensitive(tag, Str.Literal("style")) || Str.EqInsensitive(tag, Str.Literal("textarea")))
            return PreMdHtmlc;
        if (Str.BeginsWith(tag, Str.Literal("!--"))) return CommentMdHtmlc;
        if (Str.BeginsWith(tag, Str.Literal("?"))) return QueryMdHtmlc;
        if (Str.BeginsWith(tag, Str.Literal("![CDATA["))) return CdataMdHtmlc;
        if (Str.BeginsWith(tag, Str.Literal("!"))) return PlingMdHtmlc;

        if (Str.GetFirstChar(tag) == '/') Str.DeleteFirstCharacter(tag);
        for (var k = 0; k < Str.Len(tag); k++)
        {
            if (Str.GetAt(tag, k) == '>')
            {
                Str.PutAt(tag, k, 0);
                break;
            }
            if (Str.GetAt(tag, k) == '/' && Str.GetAt(tag, k + 1) == '>')
            {
                Str.PutAt(tag, k, 0);
                break;
            }
        }

        foreach (var name in MiscSingleTags)
            if (Str.EqInsensitive(tag, Str.Literal(name))) return MiscSingleMdHtmlc;

        if (IsMiscPairOpening(tag, line)) return MiscPairMdHtmlc;
        return 0;
    }

    private static readonly string[] MiscSingleTags =
    [
        "address", "article", "aside", "base", "basefont", "blockquote", "body", "caption", "center", "col",
        "colgroup", "dd", "details", "dialog", "dir", "div", "dl", "dt", "fieldset", "figcaption", "figure",
        "footer", "form", "frame", "frameset", "h1", "h2", "h3", "h4", "h5", "h6", "head", "header", "hr",
        "html", "iframe", "legend", "li", "link", "main", "menu", "menuitem", "nav", "noframes", "ol",
        "optgroup", "option", "p", "param", "section", "source", "summary", "table", "tbody", "td", "tfoot",
        "th", "thead", "title", "tr", "track", "ul",
    ];

    /// <summary>
    /// CommonMark type 7: a complete open or closing tag, not one of the type 1 tags, with
    /// attributes, and nothing but white space after it. Note that, as upstream, this
    /// reads the whole line, not just the content.
    /// </summary>
    private static bool IsMiscPairOpening(TextStream tag, TextStream line)
    {
        Str.Clear(tag);
        Streams.Copy(tag, line);
        Str.TrimWhiteSpace(tag);
        if (Str.GetFirstChar(tag) == '<')
        {
            Str.DeleteFirstCharacter(tag);
            Str.TrimWhiteSpace(tag);
        }
        bool valid = true, closing = false;
        if (Str.GetFirstChar(tag) == '/')
        {
            closing = true;
            Str.DeleteFirstCharacter(tag);
        }
        var tagName = Streams.NewInMemory();
        var i = 0;
        for (; i < Str.Len(tag); i++)
        {
            var c = Str.GetAt(tag, i);
            if (Characters.IsAsciiLetter(c) || (i > 0 && (Characters.IsAsciiDigit(c) || c == '-')))
                Streams.PutC(c, tagName);
            else break;
        }
        if (Str.Len(tagName) == 0) valid = false;
        if (Str.EqInsensitive(tagName, Str.Literal("pre")) || Str.EqInsensitive(tagName, Str.Literal("script")) ||
            Str.EqInsensitive(tagName, Str.Literal("style")) || Str.EqInsensitive(tagName, Str.Literal("textarea")))
            valid = false;
        if (!closing)
        {
            while (true)
            {
                var c = Str.GetAt(tag, i);
                if (c != ' ' && c != '\t') break;
                i = AdvancePastSpacing(tag, i);
                c = Str.GetAt(tag, i);
                if (c == '_' || c == ':' || Characters.IsAsciiLetter(c))
                {
                    i++;
                    c = Str.GetAt(tag, i);
                    while (c is '_' or ':' or '.' or '-' || Characters.IsAsciiLetter(c) || Characters.IsAsciiDigit(c))
                    {
                        i++;
                        c = Str.GetAt(tag, i);
                    }
                    i = AdvancePastSpacing(tag, i);
                    if (Str.GetAt(tag, i) == '=')
                    {
                        i++;
                        i = AdvancePastSpacing(tag, i);
                        var d = Str.GetAt(tag, i);
                        if (d == '\'')
                        {
                            i++;
                            d = Str.GetAt(tag, i);
                            while (d != 0 && d != '\'')
                            {
                                i++;
                                d = Str.GetAt(tag, i);
                            }
                            if (d == 0) valid = false;
                            i++;
                        }
                        else if (d == '"')
                        {
                            i++;
                            d = Str.GetAt(tag, i);
                            while (d != 0 && d != '"')
                            {
                                i++;
                                d = Str.GetAt(tag, i);
                            }
                            if (d == 0) valid = false;
                            i++;
                        }
                        else
                        {
                            var nc = 0;
                            while (d != 0 && d != ' ' && d != '\t' && d != '\n' && d != '"' &&
                                d != '\'' && d != '=' && d != '<' && d != '>' && d != '`')
                            {
                                nc++;
                                i++;
                                d = Str.GetAt(tag, i);
                            }
                            if (nc == 0) valid = false;
                            i++;
                        }
                        i = AdvancePastSpacing(tag, i);
                    }
                }
                else
                {
                    break;
                }
            }
        }
        if (!closing && Str.GetAt(tag, i) == '/') i++;
        if (Str.GetAt(tag, i) != '>') valid = false;
        i++;
        i = AdvancePastSpacing(tag, i);
        if (Str.GetAt(tag, i) != 0) valid = false;
        return valid;
    }

    /// <summary>Skips white space, but not an entire visually blank line.</summary>
    public static int AdvancePastSpacing(TextStream? tag, int i)
    {
        var newlines = 0;
        var c = Str.GetAt(tag, i);
        while (c is ' ' or '\t' or '\n')
        {
            if (c == '\n')
            {
                newlines++;
                if (newlines == 2) break;
            }
            i++;
            c = Str.GetAt(tag, i);
        }
        return i;
    }

    // ------------------------------------------------------------------------
    // Link references

    /// <summary>
    /// Excises link reference definitions from the start of a paragraph, possibly
    /// leaving an <see cref="Mit.Empty"/> item; then, if tables are supported, sees
    /// whether the paragraph is really a table. True if the paragraph became empty.
    /// </summary>
    public bool RemoveLinkReferences(MdDocState state, MarkdownItem at)
    {
        if (at.Type != Mit.Paragraph) return false;
        var matchedTo = 0;
        while (matchedTo >= 0)
        {
            matchedTo = TryToMatchASingleLinkReference(state, at.Stashed!);
            if (matchedTo > 0)
            {
                Str.DeleteNCharacters(at.Stashed, matchedTo);
                if (Str.Len(at.Stashed) == 0)
                {
                    ChangeType(state, at, Mit.Empty);
                    return true;
                }
            }
        }
        if (MarkdownVariations.Supports(state.Variation, MarkdownFeatures.Tables)) SeeIfThisIsReallyATable(state, at);
        return false;
    }

    /// <summary>The index just past a link reference definition at the start of <paramref name="x"/>, or -1.</summary>
    private int TryToMatchASingleLinkReference(MdDocState state, TextStream x)
    {
        var matchedTo = -1;
        var i = 0;
        while (Str.GetAt(x, i) is ' ' or '\t') i++;
        if (Str.GetAt(x, i) != '[') return matchedTo;
        i++;
        int count = 0, wsCount = 0;
        var label = Streams.NewInMemory();

        // Find the label text.
        for (; i < Str.Len(x); i++)
        {
            var c = Str.GetAt(x, i);
            if (c == '\\' && Characters.IsAsciiPunctuation(Str.GetAt(x, i + 1)))
            {
                i++;
                c = Str.GetAt(x, i);
            }
            else if (c == ']')
            {
                i++;
                break;
            }
            else if (c == '[')
            {
                count = 0;
                break;
            }
            if (c is ' ' or '\t' or '\n') wsCount++;
            Streams.PutC(c, label);
            count++;
        }

        if (Str.GetAt(x, i) == ':' && count <= 999 && wsCount < count)
        {
            i++;
            i = AdvancePastSpacing(x, i);

            var valid = true;
            var destination = Streams.NewInMemory();
            var title = Streams.NewInMemory();

            // Find the destination and title texts.
            var c = Str.GetAt(x, i);
            if (c == '<')
            {
                i++;
                c = Str.GetAt(x, i);
                while (c != 0 && c != '\n')
                {
                    if (c == '\\' && Characters.IsAsciiPunctuation(Str.GetAt(x, i + 1)))
                    {
                        i++;
                        c = Str.GetAt(x, i);
                    }
                    else if (c == '>')
                    {
                        break;
                    }
                    Streams.PutC(c, destination);
                    i++;
                    c = Str.GetAt(x, i);
                }
                if (Str.GetAt(x, i) == '>') i++;
                else valid = false;
            }
            else if (c != 0 && !Characters.IsControlCharacter(c))
            {
                var bl = 0;
                while (c != 0 && c != ' ' && !Characters.IsControlCharacter(c))
                {
                    if (c == '\\' && Characters.IsAsciiPunctuation(Str.GetAt(x, i + 1)))
                    {
                        i++;
                        c = Str.GetAt(x, i);
                    }
                    else if (c == '(')
                    {
                        bl++;
                    }
                    else if (c == ')')
                    {
                        bl--;
                        if (bl < 0) valid = false;
                    }
                    Streams.PutC(c, destination);
                    i++;
                    c = Str.GetAt(x, i);
                }
                if (bl != 0) valid = false;
            }
            else
            {
                valid = false;
            }

            wsCount = i;
            while (Str.GetAt(x, i) is ' ' or '\t') i++;
            var stopHere = -1;
            if (valid && Str.GetAt(x, i) == '\n') stopHere = i;
            i = AdvancePastSpacing(x, i);
            wsCount = i - wsCount;
            uint quot = 0;
            if (Str.GetAt(x, i) == '"') quot = '"';
            if (Str.GetAt(x, i) == '\'') quot = '\'';
            if (wsCount > 0 && quot != 0)
            {
                for (i++; i < Str.Len(x); i++)
                {
                    var d = Str.GetAt(x, i);
                    if (d == '\\' && Characters.IsAsciiPunctuation(Str.GetAt(x, i + 1)))
                    {
                        i++;
                        d = Str.GetAt(x, i);
                    }
                    else if (d == quot)
                    {
                        break;
                    }
                    Streams.PutC(d, title);
                }
                if (Str.GetAt(x, i) == quot) i++;
                else valid = false;
            }
            while (Str.GetAt(x, i) is ' ' or '\t') i++;
            if (Str.GetAt(x, i) != 0 && Str.GetAt(x, i) != '\n') valid = false;
            i++;

            if (!valid && stopHere >= 0)
            {
                valid = true;
                i = stopHere + 1;
            }

            if (valid)
            {
                md.Create(state.LinkReferences, label, destination, title);
                matchedTo = i;
            }
        }
        return matchedTo;
    }

    // ------------------------------------------------------------------------
    // Tables (a GitHub-flavored Markdown extension)

    private void SeeIfThisIsReallyATable(MdDocState state, MarkdownItem at)
    {
        var x = at.Stashed;
        var line1 = Streams.NewInMemory();
        var line2 = Streams.NewInMemory();
        var remainderAt = -1;
        for (int i = 0, counter = 1; i < Str.Len(x); i++)
        {
            var c = Str.GetAt(x, i);
            if (c == '\n') counter++;
            else if (counter == 1) Streams.PutC(c, line1);
            else if (counter == 2) Streams.PutC(c, line2);
            else if (counter == 3)
            {
                remainderAt = i;
                break;
            }
        }
        var cellCount1 = CountCells(line1, false, null);
        var cellCount2 = CountCells(line2, true, null);
        if (md.Tracing) F.Print("Try as table: cells %d, %d\n", cellCount1, cellCount2);

        if (cellCount1 == cellCount2 && cellCount1 > 0)
        {
            ChangeType(state, at, Mit.Table);
            Markdown.SetColumnCount(at, cellCount1);
            CountCells(line2, true, at);
            CountCells(line1, false, at);
            if (remainderAt > 0)
            {
                Str.Clear(line1);
                for (var i = remainderAt; i < Str.Len(x); i++)
                {
                    var c = Str.GetAt(x, i);
                    if (c == '\n')
                    {
                        CountCells(line1, false, at);
                        Str.Clear(line1);
                    }
                    else
                    {
                        Streams.PutC(c, line1);
                    }
                }
                CountCells(line1, false, at);
            }
        }
    }

    /// <summary>
    /// Counts the cells in a table row, or returns 0 if a delimiter row is malformed; if
    /// <paramref name="tableItem"/> is given, also adds the row to it.
    /// </summary>
    public int CountCells(TextStream? line, bool isDelimiterRow, MarkdownItem? tableItem)
    {
        var colCount = 0;
        if (tableItem is not null && !isDelimiterRow)
            for (var item = tableItem.Down!.Down; item is not null; item = item.Next) colCount++;
        MarkdownItem? rowItem = null;
        if (tableItem is not null)
        {
            rowItem = md.NewItem(Mit.TableRow);
            Markdown.AddTo(rowItem, tableItem);
        }
        int i = 0, edgePipes = 0;
        while (Str.GetAt(line, i) is ' ' or '\t') i++;
        if (Str.GetAt(line, i) == '|') { edgePipes++; i++; }
        var j = Str.Len(line) - 1;
        while (Str.GetAt(line, j) is ' ' or '\t') j--;
        if (Str.GetAt(line, j) == '|') { edgePipes++; j--; }
        int cellCount = 0, cellNumber = 0;
        var escaped = false;
        var cell = Streams.NewInMemory();
        for (var k = i; k <= j; k++)
        {
            var c = Str.GetAt(line, k);
            if (!escaped && c == '\\')
            {
                escaped = true;
            }
            else
            {
                if (!escaped && c == '|')
                {
                    if (cellCount == 0) cellCount = 2;
                    else cellCount++;
                    if (!DealWithCellContents(cell, isDelimiterRow, tableItem, rowItem, colCount, ref cellNumber)) return 0;
                    Str.Clear(cell);
                }
                else
                {
                    if (escaped) Streams.PutC('\\', cell);
                    Streams.PutC(c, cell);
                }
                escaped = false;
            }
        }
        if (!DealWithCellContents(cell, isDelimiterRow, tableItem, rowItem, colCount, ref cellNumber)) return 0;
        if (cellCount == 0 && edgePipes == 2) cellCount = 1;
        if (tableItem is not null && !isDelimiterRow)
        {
            for (; cellNumber < colCount; cellNumber++)
            {
                var cellItem = md.NewItem(Mit.TableColumn);
                cellItem.Stashed = Str.New();
                Markdown.AddTo(cellItem, rowItem!);
            }
        }
        return cellCount;
    }

    /// <summary>Processes one cell; false where upstream returns 0 from <c>count_cells</c> mid-row.</summary>
    private bool DealWithCellContents(TextStream cell, bool isDelimiterRow, MarkdownItem? tableItem, MarkdownItem? rowItem,
        int colCount, ref int cellNumber)
    {
        Str.TrimWhiteSpace(cell);
        int from = 0, to = Str.Len(cell) - 1, alignment = 0;
        if (isDelimiterRow)
        {
            if (Str.GetAt(cell, from) == ':')
            {
                from++;
                alignment = 1;
                if (Str.GetAt(cell, to) == ':')
                {
                    to--;
                    alignment = 3;
                }
            }
            else if (Str.GetAt(cell, to) == ':')
            {
                to--;
                alignment = 2;
            }
            for (var i = from; i <= to; i++)
                if (Str.GetAt(cell, i) != '-') return false;
            if (tableItem is not null)
            {
                var tc = md.NewItem(Mit.TableColumn);
                Markdown.SetAlignment(tc, alignment);
                Markdown.AddTo(tc, rowItem!);
            }
        }
        else if (tableItem is not null)
        {
            if (cellNumber < colCount)
            {
                var cellItem = md.NewItem(Mit.TableColumn);
                cellItem.Stashed = Str.Duplicate(cell);
                Markdown.AddTo(cellItem, rowItem!);
            }
        }
        cellNumber++;
        return true;
    }

    // ------------------------------------------------------------------------
    // The interstage

    /// <summary>Groups consecutive list items of the same flavour into list items.</summary>
    public void GatherLists(MdDocState state, MarkdownItem? at)
    {
        if (at is null) return;
        for (var c = at.Down; c is not null; c = c.Next) GatherLists(state, c);
        for (MarkdownItem? c = at.Down, d = null; c is not null; d = c, c = c.Next)
        {
            if (InSameList(c, c))
            {
                var type = c.Type == Mit.UnorderedListItem ? Mit.UnorderedList : Mit.OrderedList;
                var list = md.NewItem(type);
                if (d is not null) d.Next = list;
                else at.Down = list;
                list.Down = c;
                while (InSameList(c, c!.Next)) c = c.Next;
                list.Next = c!.Next;
                c.Next = null;
                c = list;
            }
        }
    }

    public static bool InSameList(MarkdownItem? a, MarkdownItem? b) =>
        a is not null && b is not null && Markdown.GetItemFlavour(a) != 0 &&
        Markdown.GetItemFlavour(a) == Markdown.GetItemFlavour(b);

    /// <summary>Marks containers whose last child is followed by white space, for detecting loose lists.</summary>
    public void PropagateWhiteSpaceFollows(MdDocState state, MarkdownItem? at)
    {
        if (at is null) return;
        for (var c = at.Down; c is not null; c = c.Next) PropagateWhiteSpaceFollows(state, c);
        for (var c = at.Down; c is not null; c = c.Next)
            if (c.Next is null && c.WhitespaceFollows) MarkBlockWithWs(state, at);
    }

    /// <summary>Detects GitHub task list items, such as <c>- [x] done</c>.</summary>
    public void TaskListItems(MdDocState state, MarkdownItem? at)
    {
        if (at is null) return;
        if (at.Type is Mit.OrderedListItem or Mit.UnorderedListItem && at.Down is { Type: Mit.Paragraph })
        {
            var x = at.Down.Stashed;
            var i = 0;
            while (Str.GetAt(x, i) is ' ' or '\t') i++;
            if (Str.GetAt(x, i) == '[' && Str.GetAt(x, i + 2) == ']')
            {
                var middle = Str.GetAt(x, i + 1);
                var ticked = NotApplicable;
                if (middle is 'x' or 'X') ticked = 1;
                if (middle is ' ' or '\t') ticked = 0;
                if (ticked != NotApplicable)
                {
                    var tickbox = md.NewItem(Mit.Tickbox);
                    Markdown.SetTickState(tickbox, ticked == 1);
                    at.Down.Down = tickbox;
                    i += 3;
                    while (Str.GetAt(x, i) is ' ' or '\t') i++;
                    Str.DeleteNCharacters(x, i);
                }
            }
        }
        for (var c = at.Down; c is not null; c = c.Next) TaskListItems(state, c);
    }
}
