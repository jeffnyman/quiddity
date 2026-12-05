// Ported from Inform 7, inblorb: Chapter 3/Website Maker.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>
/// Making web pages from templates, including the source text typeset as a suite of
/// pages (upstream's <c>Websites::</c>).
/// </summary>
public sealed partial class InblorbTool
{
    private const int MaxSourceTextLines = 2000000000;

    private const int EmptyLevel = -1;
    private const int DullLevel = 0;
    private const int TableLevel = 1000;
    private const int DocLevel = 1001;
    private const int ExampleLevel = 1002;
    private const int DocChapterLevel = 1003;
    private const int DocSectionLevel = 1004;

    private sealed class SourceTable
    {
        public int Index;
        public int TableLineStart;
        public int TableLineEnd;
    }

    private sealed class Heading
    {
        public int Index;
        public int HeadingLine;
        public int HeadingLevel;
        public bool HeadingHasContent;
        public Segment? HeadingToSegment;
        public TextStream HeadingText = null!;
    }

    /// <summary>
    /// A segment of the source text, typeset as one web page. Upstream never creates the
    /// texts of a segment's URL, so these stay null, as there.
    /// </summary>
    private sealed class Segment
    {
        public int Index;
        public int BeginsAt;
        public int EndsAt;
        public bool Documentation;
        public TextFilePosition StartPositionInFile = null!;
        public Heading? MostRecentHeading;
        public SourceTable? MostRecentTable;
        public TextStream? SegmentUrl = null;
        public TextStream? LinkHome;
        public TextStream? LinkContents;
        public TextStream? LinkPrevious;
        public TextStream? LinkNext;
        public int PageNumber;
    }

    private readonly List<SourceTable> sourceTables = [];
    private readonly List<Heading> headings = [];
    private readonly List<Segment> segments = [];

    // Styling with CSS

    private void OpenStyle(TextStream? OUT, string? style)
    {
        if (style is null) return;
        if (useCssCodeStyles)
        {
            f.WriteTo(OUT, "<span class=\"%s\">", style);
        }
        else
        {
            if (style == "columnhead") f.WriteTo(OUT, "<u>");
            if (style == "comment") f.WriteTo(OUT, "<font color=#404040>");
            if (style == "filetype") f.WriteTo(OUT, "<small>");
            if (style == "heading") f.WriteTo(OUT, "<b>");
            if (style == "i6code") f.WriteTo(OUT, "<font color=#909090>");
            if (style == "notecue") f.WriteTo(OUT, "<font color=#404040><sup>");
            if (style == "notesheading") f.WriteTo(OUT, "<i>");
            if (style == "notetext") f.WriteTo(OUT, "<font color=#404040>");
            if (style == "quote") f.WriteTo(OUT, "<font color=#000080>");
            if (style == "substitution") f.WriteTo(OUT, "<font color=#000080>");
        }
    }

    private void CloseStyle(TextStream? OUT, string? style)
    {
        if (style is null) return;
        if (useCssCodeStyles)
        {
            f.WriteTo(OUT, "</span>");
        }
        else
        {
            if (style == "columnhead") f.WriteTo(OUT, "</u>");
            if (style == "comment") f.WriteTo(OUT, "</font>");
            if (style == "filetype") f.WriteTo(OUT, "</small>");
            if (style == "heading") f.WriteTo(OUT, "</b>");
            if (style == "i6code") f.WriteTo(OUT, "</font>");
            if (style == "notecue") f.WriteTo(OUT, "</sup></font>");
            if (style == "notesheading") f.WriteTo(OUT, "</i>");
            if (style == "notetext") f.WriteTo(OUT, "</font>");
            if (style == "quote") f.WriteTo(OUT, "</font>");
            if (style == "substitution") f.WriteTo(OUT, "</font>");
        }
    }

    /// <summary>The current type style: null for ordinary text, or a style name.</summary>
    private string? currentStyle;

    private void ChangeStyle(TextStream? OUT, string? style)
    {
        if (currentStyle is not null) CloseStyle(OUT, currentStyle);
        OpenStyle(OUT, style);
        currentStyle = style;
    }

    private void OpenCode(TextStream? OUT)
    {
        if (!useCssCodeStyles) f.WriteTo(OUT, "<p>");
    }

    private void CloseCode(TextStream? OUT)
    {
        if (!useCssCodeStyles) f.WriteTo(OUT, "</p>");
    }

    private void OpenCodeParagraph(TextStream? OUT, int indentation)
    {
        if (useCssCodeStyles)
        {
            var classname = indentation switch
            {
                0 => "indent0",
                1 => "indent1",
                2 => "indent2",
                3 => "indent3",
                4 => "indent4",
                5 => "indent5",
                6 => "indent6",
                7 => "indent7",
                8 => "indent8",
                _ => "indent9",
            };
            f.WriteTo(OUT, "<p class=\"%s\">", classname);
        }
        else
        {
            for (var i = 0; i < indentation; i++) f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;");
        }
    }

    private void CloseCodeParagraph(TextStream? OUT) =>
        f.WriteTo(OUT, useCssCodeStyles ? "</p>" : "<br>");

    private void OpenTableCell(TextStream? OUT) =>
        f.WriteTo(OUT, useCssCodeStyles ? "<td>" : "<td halign=\"left\" valign=\"top\">");

    private void CloseTableCell(TextStream? OUT) =>
        f.WriteTo(OUT, useCssCodeStyles ? "</td>" : "&nbsp;&nbsp;</td>");

    // Making an HTML page from a template

    private TextStream? COPYTO;

    private void WebCopy(Filename? from, Filename? to)
    {
        if (from is null || to is null || ReferenceEquals(from, to))
            BlorbFatal("files confused in website maker");
        COPYTO = Streams.OpenToFile(f, to!, TextEncoding.Utf8);
        if (COPYTO is null)
        {
            BlorbError1F("unable to open file to be written for web site", to);
            return;
        }

        htmlPagesCreated++;
        TextFiles.Read(f, from!, false, "can't open template file", false,
            (line, tfp, _) => CopyHtmlLine(line, tfp), null, 0);

        Streams.Close(COPYTO);
        COPYTO = null;
    }

    private void CopyHtmlLine(TextStream line, TextFilePosition tfp)
    {
        CopyHtmlLineR(line, tfp);
        Streams.PutC('\n', COPYTO);
    }

    /// <summary>
    /// Copies a line of a template, expanding placeholders; [INTERPRETERSCRIPTS] goes
    /// before <c>&lt;/head&gt;</c>.
    /// </summary>
    private void CopyHtmlLineR(TextStream line, TextFilePosition tfp)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(%c*?)%[(%c*?)%](%c*)"))
        {
            CopyHtmlLineR(mr.Exp[0]!, tfp);
            PlaceholdersWrite(COPYTO, mr.Exp[1]!);
            CopyHtmlLineR(mr.Exp[2]!, tfp);
            return;
        }
        if (Regexp.Match(mr, line, "(%c*?)</head>(%c*)"))
        {
            CopyHtmlLineR(mr.Exp[0]!, tfp);
            PlaceholdersWrite(COPYTO, Str.Literal("INTERPRETERSCRIPTS"));
            f.WriteTo(COPYTO, "</head>");
            CopyHtmlLineR(mr.Exp[1]!, tfp);
            return;
        }
        f.WriteTo(COPYTO, "%S", line);
    }

    // Rendering the source text as HTML pages

    private Filename? sourceText;

    private void WebCopySource(Filename? template, Pathname? websitePathname)
    {
        sourceText = Filenames.FromText(PlaceholdersRead(Str.Literal("SOURCELOCATION")));
        ScanSourceText();
        WriteSourceTextPages(template, websitePathname);
    }

    // Pass 1: scanning the source for tables and headings

    private bool withinATable;
    private bool scanQuotedMatter;
    private int scanCommentNesting;
    private TextFilePosition? latestLinePosition;
    private SourceTable? currentTable;
    private Heading? currentHeading;
    private Segment? currentSegment;
    private int positionOfDocumentationBar;

    private void ScanSourceText()
    {
        withinATable = false;
        scanCommentNesting = 0;
        scanQuotedMatter = false;
        latestLinePosition = null;
        currentTable = null;
        currentHeading = null;
        currentSegment = null;
        positionOfDocumentationBar = MaxSourceTextLines;

        TextFiles.Read(f, sourceText!, false, "can't open source text of project", true,
            (line, tfp, _) => ScanSourceLine(line, tfp), null, 0);

        // Adjust heading levels downwards as far as we can without losing relative hierarchy
        var minhl = 10;
        foreach (var h in headings)
            if (h.HeadingLevel < DocLevel)
                if (h.HeadingLevel < minhl)
                    minhl = h.HeadingLevel;
        foreach (var h in headings)
            if (h.HeadingLevel < DocLevel)
                h.HeadingLevel -= minhl;
    }

    private void ScanSourceLine(TextStream line, TextFilePosition tfp)
    {
        int lc = TextFiles.GetLineCount(tfp), lv = DullLevel;
        latestLinePosition = tfp;
        if (!scanQuotedMatter)
        {
            // Look at the first word on the line to find the level of our interest
            var mr = new MatchResults();
            if (Regexp.Match(mr, line, " *")) lv = EmptyLevel;
            else if (Regexp.Match(mr, line, " *(%C+)%c*?"))
            {
                if (Str.EqWideString(mr.Exp[0], "table")) lv = TableLevel;
                if (lc > positionOfDocumentationBar)
                {
                    if (Str.EqWideString(mr.Exp[0], "chapter:")) lv = DocChapterLevel;
                    if (Str.EqWideString(mr.Exp[0], "section:")) lv = DocSectionLevel;
                    if (Str.EqWideString(mr.Exp[0], "example:")) lv = ExampleLevel;
                }
                else
                {
                    if (Str.EqWideString(mr.Exp[0], "volume")) lv = 1;
                    if (Str.EqWideString(mr.Exp[0], "book")) lv = 2;
                    if (Str.EqWideString(mr.Exp[0], "part")) lv = 3;
                    if (Str.EqWideString(mr.Exp[0], "chapter")) lv = 4;
                    if (Str.EqWideString(mr.Exp[0], "section")) lv = 5;
                    if (Regexp.Match(mr, line, " *---- documentation ---- *")) lv = DocLevel;
                }
            }
        }
        if (scanCommentNesting > 0 && lv != EmptyLevel) lv = DullLevel;
        // Correct the comment nesting level ready for next time
        for (var i = 0; i < Str.Len(line); i++)
        {
            var c = Str.GetAt(line, i);
            if (c == '[') scanCommentNesting++;
            if (c == ']') scanCommentNesting--;
            if (scanCommentNesting == 0 && c == '"')
                scanQuotedMatter = !scanQuotedMatter;
        }
        if (lv == DullLevel && currentHeading is not null) currentHeading.HeadingHasContent = true;
        if (lv == EmptyLevel && withinATable)
        {
            // End a table here and return
            currentTable!.TableLineEnd = lc;
            withinATable = false;
            return;
        }
        if (lv == TableLevel)
        {
            // Start a new table here and return
            currentTable = new SourceTable { Index = sourceTables.Count, TableLineStart = lc, TableLineEnd = MaxSourceTextLines };
            sourceTables.Add(currentTable);
            withinATable = true;
            return;
        }
        if (lv == EmptyLevel || lv == DullLevel) return;
        if (lv == DocLevel) positionOfDocumentationBar = lc;
        // Place a new heading here
        var newH = new Heading
        {
            Index = headings.Count,
            HeadingText = Str.Duplicate(line),
            HeadingLevel = lv,
            HeadingLine = lc,
            HeadingHasContent = false,
        };
        headings.Add(newH);
        if (currentHeading is null || currentHeading.HeadingHasContent || lv == DocLevel)
        {
            if (currentSegment is not null) currentSegment.EndsAt = lc - 1;
            currentSegment = new Segment
            {
                Index = segments.Count,
                BeginsAt = lc,
                EndsAt = MaxSourceTextLines,
                StartPositionInFile = latestLinePosition.Clone(),
                MostRecentHeading = currentHeading,
                MostRecentTable = currentTable,
                Documentation = false,
            };
            segments.Add(currentSegment);
            if (lc >= positionOfDocumentationBar) currentSegment.Documentation = true;
        }
        newH.HeadingToSegment = currentSegment;
        currentHeading = newH;
    }

    // Pass 2: writing the source text pages

    private Segment? segmentBeingWritten;
    private int noDocFiles, noSrcFiles;

    private void WriteSourceTextPages(Filename? template, Pathname? websitePathname)
    {
        var contentsLeafname = Str.New();
        f.WriteTo(contentsLeafname, "%S.html", PlaceholdersRead(Str.Literal("SOURCEPREFIX")));
        var contentsPage = Filenames.In(websitePathname, contentsLeafname);

        // Devise URLs for the segments
        foreach (var seg in segments)
        {
            segmentBeingWritten = seg;
            if (seg.Documentation)
            {
                Str.Clear(seg.SegmentUrl);
                f.WriteTo(seg.SegmentUrl, "doc_%d.html", noDocFiles++);
                seg.PageNumber = noDocFiles;
            }
            else
            {
                Str.Clear(seg.SegmentUrl);
                f.WriteTo(seg.SegmentUrl, "%S_%d.html",
                    PlaceholdersRead(Str.Literal("SOURCEPREFIX")), noSrcFiles++);
                seg.PageNumber = noSrcFiles;
            }
        }

        // Work out how the segments link together
        Segment? firstDocSeg = null, firstSrcSeg = null;
        foreach (var seg in segments)
        {
            seg.LinkHome = null;
            seg.LinkContents = null;
            seg.LinkPrevious = null;
            seg.LinkNext = null;
            if (seg.Documentation)
            {
                firstDocSeg ??= seg;
            }
            else if (firstSrcSeg is null)
            {
                firstSrcSeg = seg;
                seg.LinkPrevious = contentsLeafname;
            }
        }
        foreach (var seg in segments)
        {
            seg.LinkHome = Str.Literal("index.html");
            seg.LinkContents = seg.Documentation ? firstDocSeg!.SegmentUrl : contentsLeafname;
            for (var b = seg.Index - 1; b >= 0; b--)
                if (segments[b].Documentation == seg.Documentation)
                {
                    seg.LinkPrevious = segments[b].SegmentUrl;
                    break;
                }
            for (var a = seg.Index + 1; a < segments.Count; a++)
                if (segments[a].Documentation == seg.Documentation)
                {
                    seg.LinkNext = segments[a].SegmentUrl;
                    break;
                }
        }

        // Generate the prefatory page, which isn't a segment
        segmentBeingWritten = null;
        sourceHtmlPagesCreated++;
        WebCopy(template, contentsPage);

        // Generate the segment pages
        foreach (var seg in segments)
        {
            var segmentPage = Filenames.In(websitePathname, seg.SegmentUrl);
            segmentBeingWritten = seg;
            sourceHtmlPagesCreated++;
            WebCopy(template, segmentPage);
            segmentBeingWritten = null;
        }
    }

    /// <summary>What [PAGENUMBER] becomes.</summary>
    private void ExpandPageNumberVariable()
    {
        var p = 1;
        if (segmentBeingWritten is not null)
        {
            p = segmentBeingWritten.PageNumber;
            if (!segmentBeingWritten.Documentation) p++;
        }
        f.WriteTo(COPYTO, "%d", p);
    }

    /// <summary>What [PAGEEXTENT] becomes.</summary>
    private void ExpandPageExtentVariable()
    {
        var n = noSrcFiles + 1;
        if (segmentBeingWritten is not null && segmentBeingWritten.Documentation)
            n = noDocFiles;
        if (n == 0) n = 1;
        f.WriteTo(COPYTO, "%d", n);
    }

    /// <summary>What [SOURCELINKS] becomes.</summary>
    private void ExpandSourceLinksVariable()
    {
        var seg = segmentBeingWritten;
        if (seg is not null)
        {
            if (seg.LinkHome is not null)
                f.WriteTo(COPYTO, "<li><a href=\"%S\">Home page</a></li>", seg.LinkHome);
            if (seg.LinkContents is not null)
                f.WriteTo(COPYTO, "<li><a href=\"%S\">Beginning</a></li>", seg.LinkContents);
            if (seg.LinkPrevious is not null)
                f.WriteTo(COPYTO, "<li><a href=\"%S\">Previous</a></li>", seg.LinkPrevious);
            if (seg.LinkNext is not null)
                f.WriteTo(COPYTO, "<li><a href=\"%S\">Next</a></li>", seg.LinkNext);
        }
        else
        {
            f.WriteTo(COPYTO, "<li><a href=\"index.html\">Home page</a></li>");
            f.WriteTo(COPYTO, "<li><a href=\"%S.txt\">Complete text</a></li>",
                PlaceholdersRead(Str.Literal("SOURCEPREFIX")));
        }
    }

    // Typesetting [SOURCE] and [SOURCENOTES]

    private TextStream? SPAGE;
    private bool sourceNotesMode;
    private bool quotedMatter;
    private bool i6Matter;
    private int commentNesting;
    private int footnoteCommentLevel;
    private int carryOverIndentation = -1;
    private int nextFootnoteNumber = 1;
    private Heading? latestHeading;
    private SourceTable? latestTable;

    private void ExpandSourceOrSourceNotesVariable(TextStream? OUT, bool SN)
    {
        if (SN)
        {
            // Typeset the little Notes subheading
            if (nextFootnoteNumber == 1) return;
            f.WriteTo(OUT, "<p>");
            OpenStyle(OUT, "notesheading");
            if (nextFootnoteNumber == 2) f.WriteTo(OUT, "Note");
            else f.WriteTo(OUT, "Notes");
            CloseStyle(OUT, "notesheading");
            f.WriteTo(OUT, "</p>\n");
        }
        OpenCode(OUT);
        // Initialise the variables to their state at the start of an HTML page
        nextFootnoteNumber = 1;
        SPAGE = OUT;
        sourceNotesMode = SN;
        quotedMatter = false;
        i6Matter = false;
        commentNesting = 0;
        footnoteCommentLevel = 0;
        carryOverIndentation = -1;
        currentStyle = null;
        latestHeading = headings.Count > 0 ? headings[0] : null;
        latestTable = sourceTables.Count > 0 ? sourceTables[0] : null;
        // Read the source text and feed it one line at a time to the line-writer
        TextFilePosition? start = null;
        if (segmentBeingWritten is not null)
        {
            start = segmentBeingWritten.StartPositionInFile;
            if (segmentBeingWritten.MostRecentHeading is not null)
                latestHeading = segmentBeingWritten.MostRecentHeading;
            if (segmentBeingWritten.MostRecentTable is not null)
                latestTable = segmentBeingWritten.MostRecentTable;
        }
        TextFiles.Read(f, sourceText!, false, "can't open source text", true,
            (line, tfp, _) =>
            {
                if (WriteSourceLine(line, tfp)) TextFiles.LoseInterest(tfp);
            }, start, 0);
        CloseCode(OUT);
    }

    /// <summary>Typesets one line of the source; returns true once the lines wanted are done.</summary>
    private bool WriteSourceLine(TextStream line, TextFilePosition tfp)
    {
        var lineCount = TextFiles.GetLineCount(tfp);
        if (segmentBeingWritten is null)
        {
            // Filter out lines for the preface
            var firstSegment = segments.Count > 0 ? segments[0] : null;
            if (firstSegment is not null && lineCount == firstSegment.BeginsAt - 1 && Str.Len(line) == 0)
                return false;
            if (firstSegment is not null && lineCount == firstSegment.BeginsAt)
            {
                if (!sourceNotesMode) TypesetContentsListing(true);
                return true;
            }
        }
        else
        {
            // Filter out lines for the segments
            if (lineCount < segmentBeingWritten.BeginsAt) return false;
            if (lineCount > segmentBeingWritten.EndsAt) return true;
            if (lineCount == positionOfDocumentationBar + 1)
                TypesetContentsListing(false);
        }
        if (sourceNotesMode) TypesetLineInSourceNotesMode(line);
        else TypesetLineInSourceMode(line, lineCount);
        return false;
    }

    /// <summary>In [SOURCENOTES] mode, footnotes (comments marked with asterisks) are typeset.</summary>
    private void TypesetLineInSourceNotesMode(TextStream line)
    {
        int L = Str.Len(line);
        for (var i = 0; i < L; i++)
        {
            if (Str.GetAt(line, i) == '[' && Str.GetAt(line, i + 1) == '*')
            {
                footnoteCommentLevel = 1;
                f.WriteTo(SPAGE, "<p><a name=\"note%d\"></a>", nextFootnoteNumber);
                OpenStyle(SPAGE, "notetext");
                f.WriteTo(SPAGE, "<a href=\"#note%dref\">[%d]</a>. ",
                    nextFootnoteNumber, nextFootnoteNumber);
                nextFootnoteNumber++;
                i += 2;
            }
            if (footnoteCommentLevel > 0)
            {
                if (Str.GetAt(line, i) == '[') footnoteCommentLevel++;
                if (Str.GetAt(line, i) == ']') footnoteCommentLevel--;
                if (footnoteCommentLevel == 0)
                {
                    CloseStyle(SPAGE, "notetext");
                    f.WriteTo(SPAGE, "</p>\n");
                }
                else
                {
                    f.WriteTo(SPAGE, "%c", Str.GetAt(line, i));
                }
            }
        }
        if (footnoteCommentLevel > 0) f.WriteTo(SPAGE, " ");
    }

    private void TypesetLineInSourceMode(TextStream line, int lineCount)
    {
        bool embolden = false, tabulate = false, underline = false;
        // Decide any typographic embellishments due to the line falling inside a table
        while (latestTable is not null && latestTable.TableLineEnd < lineCount)
            latestTable = latestTable.Index + 1 < sourceTables.Count ? sourceTables[latestTable.Index + 1] : null;
        if (latestTable is not null)
        {
            int from = latestTable.TableLineStart, to = latestTable.TableLineEnd;
            if (lineCount == from)
            {
                embolden = true;
            }
            else if (lineCount > from && lineCount < to)
            {
                tabulate = true;
                if (lineCount == from + 1)
                {
                    underline = true;
                    f.WriteTo(SPAGE, "<table>");
                }
            }
            else if (lineCount == to)
            {
                f.WriteTo(SPAGE, "</table>");
            }
        }
        // The top line of the preface or any segment is in bold
        if (lineCount == 1 || (segmentBeingWritten is not null && lineCount == segmentBeingWritten.BeginsAt))
            embolden = true;
        // Any heading line is in bold
        while (latestHeading is not null && latestHeading.HeadingLine < lineCount)
            latestHeading = latestHeading.Index + 1 < headings.Count ? headings[latestHeading.Index + 1] : null;
        if (latestHeading is not null && latestHeading.HeadingLine == lineCount)
            embolden = true;

        if (tabulate && !quotedMatter)
        {
            f.WriteTo(SPAGE, "<tr>");
            OpenTableCell(SPAGE);
        }

        var start = 0;

        if (footnoteCommentLevel > 0)
        {
            for (; Str.GetAt(line, start) != 0; start++)
            {
                if (Str.GetAt(line, start) == '[') footnoteCommentLevel++;
                if (Str.GetAt(line, start) == ']') footnoteCommentLevel--;
                if (footnoteCommentLevel == 0) { start++; break; }
            }
        }
        if (footnoteCommentLevel == 0 && Str.GetAt(line, start) != 0)
        {
            if (!tabulate)
            {
                var insteps = 0;
                for (; Str.GetAt(line, start) == '\t'; start++) insteps++;
                if (carryOverIndentation < 0) carryOverIndentation = insteps;
                OpenCodeParagraph(SPAGE, carryOverIndentation);
            }

            BeginTypographicEmbellishments(underline, embolden);
            // The documentation requires some corrections
            if (commentNesting == 0 && !quotedMatter && !i6Matter
                && Str.GetAt(line, start) == '*' && Str.GetAt(line, start + 1) == ':'
                && Str.GetAt(line, start + 2) == ' ')
                start += 3;
            if (lineCount == positionOfDocumentationBar) Str.Copy(line, Str.Literal("Documentation"));

            for (int i = start, L = Str.Len(line); i < L; i++)
                TypesetASingleCharacter(line, ref i, ref L, tabulate, underline, embolden);

            EndTypographicEmbellishments(underline, embolden);
            if (tabulate && !quotedMatter)
            {
                CloseTableCell(SPAGE);
                f.WriteTo(SPAGE, "</tr>\n");
            }
            else
            {
                CloseCodeParagraph(SPAGE);
            }
            if (!quotedMatter) carryOverIndentation = -1;
        }
    }

    private void BeginTypographicEmbellishments(bool underline, bool embolden)
    {
        if (underline) OpenStyle(SPAGE, "columnhead");
        if (embolden) OpenStyle(SPAGE, "heading");
        if (currentStyle is not null) OpenStyle(SPAGE, currentStyle);
    }

    private void EndTypographicEmbellishments(bool underline, bool embolden)
    {
        if (currentStyle is not null) CloseStyle(SPAGE, currentStyle);
        if (embolden) CloseStyle(SPAGE, "heading");
        if (underline) CloseStyle(SPAGE, "columnhead");
    }

    /// <summary>
    /// Typesets one character, escaping it for HTML and following comments, quoted text
    /// and I6 inclusions.
    /// </summary>
    private void TypesetASingleCharacter(TextStream line, ref int i, ref int L, bool tabulate, bool underline, bool embolden)
    {
        switch (Str.GetAt(line, i))
        {
            case '\t':
                // A multiple tab is equivalent to a single tab in Inform source text
                while (Str.GetAt(line, i + 1) == '\t') i++;
                if (tabulate)
                {
                    EndTypographicEmbellishments(underline, embolden);
                    CloseTableCell(SPAGE);
                    OpenTableCell(SPAGE);
                    BeginTypographicEmbellishments(underline, embolden);
                }
                else
                {
                    f.WriteTo(SPAGE, " ");
                }
                break;
            case '"':
                if (commentNesting > 0 || i6Matter)
                {
                    f.WriteTo(SPAGE, "&quot;");
                }
                else
                {
                    // Typeset a double quotation mark outside of a comment
                    if (quotedMatter) ChangeStyle(SPAGE, null);
                    f.WriteTo(SPAGE, "&quot;");
                    if (!quotedMatter) ChangeStyle(SPAGE, "quote");
                    quotedMatter = !quotedMatter;
                }
                break;
            case '[':
                if (quotedMatter)
                {
                    f.WriteTo(SPAGE, "[");
                    ChangeStyle(SPAGE, "substitution");
                }
                else if (i6Matter)
                {
                    f.WriteTo(SPAGE, "[");
                }
                else if (Str.GetAt(line, i + 1) == '*')
                {
                    // Advance past the end of the asterisked comment
                    footnoteCommentLevel++;
                    for (i += 2, L = Str.Len(line); i < L; ++i)
                    {
                        if (Str.GetAt(line, i) == '[') footnoteCommentLevel++;
                        if (Str.GetAt(line, i) == ']') footnoteCommentLevel--;
                        if (footnoteCommentLevel == 0) break;
                    }
                    if (Str.GetAt(line, i) == 0) i--;
                    // Typeset a footnote cue
                    f.WriteTo(SPAGE, "<a name=\"note%dref\"></a>", nextFootnoteNumber);
                    OpenStyle(SPAGE, "notecue");
                    f.WriteTo(SPAGE, "<a href=\"#note%d\">[%d]</a>",
                        nextFootnoteNumber, nextFootnoteNumber);
                    CloseStyle(SPAGE, "notecue");
                    nextFootnoteNumber++;
                }
                else
                {
                    commentNesting++;
                    if (commentNesting == 1) ChangeStyle(SPAGE, "comment");
                    f.WriteTo(SPAGE, "[");
                }
                break;
            case ']':
                if (quotedMatter)
                {
                    ChangeStyle(SPAGE, "quote");
                    f.WriteTo(SPAGE, "]");
                }
                else if (i6Matter)
                {
                    f.WriteTo(SPAGE, "]");
                }
                else
                {
                    f.WriteTo(SPAGE, "]");
                    commentNesting--;
                    if (commentNesting == 0) ChangeStyle(SPAGE, null);
                }
                break;
            case '(':
                if (commentNesting == 0 && !quotedMatter && !i6Matter && Str.GetAt(line, i + 1) == '-')
                {
                    i++;
                    f.WriteTo(SPAGE, "(-");
                    ChangeStyle(SPAGE, "i6code");
                    i6Matter = true;
                }
                else
                {
                    f.WriteTo(SPAGE, "(");
                }
                break;
            case '-':
                if (i6Matter && Str.GetAt(line, i + 1) == ')')
                {
                    i++;
                    ChangeStyle(SPAGE, null);
                    f.WriteTo(SPAGE, "-)");
                    i6Matter = false;
                }
                else
                {
                    f.WriteTo(SPAGE, "-");
                }
                break;
            case '<': f.WriteTo(SPAGE, "&lt;"); break;
            case '>': f.WriteTo(SPAGE, "&gt;"); break;
            case '&': f.WriteTo(SPAGE, "&amp;"); break;
            default: f.WriteTo(SPAGE, "%c", Str.GetAt(line, i)); break;
        }
    }

    /// <summary>The contents listing, for the source or for the documentation.</summary>
    private void TypesetContentsListing(bool sourceContents)
    {
        var benchmarkLevel = sourceContents ? 0 : DocChapterLevel;
        int currentLevel = benchmarkLevel - 1, newLevel;
        foreach (var h in headings)
            if ((sourceContents && h.HeadingLine < positionOfDocumentationBar)
                || (!sourceContents && h.HeadingLine > positionOfDocumentationBar))
            {
                newLevel = h.HeadingLevel;
                if (h.HeadingLevel == ExampleLevel) newLevel = DocChapterLevel;
                MoveToHeadingLevel(ref currentLevel, newLevel);
                f.WriteTo(SPAGE, "<li><a href=\"%S\">%S</a></li>\n",
                    h.HeadingToSegment!.SegmentUrl, h.HeadingText);
            }
        newLevel = benchmarkLevel - 1;
        MoveToHeadingLevel(ref currentLevel, newLevel);
    }

    private void MoveToHeadingLevel(ref int currentLevel, int newLevel)
    {
        while (newLevel > currentLevel) { f.WriteTo(SPAGE, "<ul>"); currentLevel++; }
        while (newLevel < currentLevel) { f.WriteTo(SPAGE, "</ul>"); currentLevel--; }
    }
}
