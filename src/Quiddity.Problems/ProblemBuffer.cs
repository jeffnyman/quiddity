// Ported from Inform 7, problems module: Chapter 2/Problems, Level 1.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Problems;

/// <summary>
/// The buffer in which a problem message is put together, and its rendering as plain
/// text or HTML (upstream's <c>ProblemBuffer::</c>).
/// </summary>
public static class ProblemBuffer
{
    /// <summary>The most words quoted from the source in one go (upstream's <c>QUOTATION_TOLERANCE_LIMIT</c>).</summary>
    public const int QuotationToleranceLimit = 100;

    /// <summary>Masks a <c>&lt;</c> which is not to be read as HTML (upstream's <c>PROTECTED_LT_CHAR</c>).</summary>
    public const uint ProtectedLtChar = 0x01;

    /// <summary>Masks a <c>&gt;</c> (upstream's <c>PROTECTED_GT_CHAR</c>).</summary>
    public const uint ProtectedGtChar = 0x02;

    /// <summary>Masks a <c>"</c> (upstream's <c>PROTECTED_QUOT_CHAR</c>).</summary>
    public const uint ProtectedQuotChar = 0x03;

    /// <summary>The width at which plain text is wrapped (upstream's <c>PROBLEM_WORD_WRAP_WIDTH</c>).</summary>
    public const int ProblemWordWrapWidth = 80;

    public static void Clear(ProblemsModule m)
    {
        if (m.Pbuff is null) m.Pbuff = Str.New();
        else Str.Clear(m.Pbuff);
    }

    /// <summary>Quotes a wording, truncated to a tolerable length, and with long words truncated too.</summary>
    public static void CopyText(ProblemsModule m, Wording w)
    {
        w = Wordings.Truncate(w, QuotationToleranceLimit);
        m.Foundation.WriteTo(m.Pbuff, "%<W", w);
    }

    /// <summary>
    /// Arranges that a quotation of the source of <paramref name="from"/> adds what it
    /// asserts: that <paramref name="a"/> is <paramref name="b"/>.
    /// </summary>
    public static void RedirectProblemSentence(ProblemsModule m, ParseNode? from, ParseNode? a, ParseNode? b)
    {
        m.RedirectedSentence = from;
        m.RedirectedToA = a;
        m.RedirectedToB = b;
    }

    /// <summary>
    /// Quotes a wording with a reference to its source position, written as the quoted
    /// text followed by <c>XparaphraseXfilenameXlineX</c>, where X is
    /// <see cref="Html.SourceRefChar"/>.
    /// </summary>
    public static void CopySourceReference(ProblemsModule m, Wording w)
    {
        var f = m.Foundation;
        if (Wordings.Empty(w))
        {
            f.WriteTo(m.Pbuff, "<no text>");
            return;
        }
        var referred = m.Words.Lexer.FileOfOrigin(Wordings.FirstWn(w));
        var file = Str.New();
        if (referred is not null)
        {
            f.WriteTo(file, "%f", TextFromFiles.GetFilename(referred));
            var proj = f.Html.GetLinkAbbreviationPath();
            if (proj is not null)
            {
                var projectPrefix = Str.New();
                f.WriteTo(projectPrefix, "%p", proj);
                if (Str.PrefixEq(file, projectPrefix, Str.Len(projectPrefix)))
                    Str.DeleteNCharacters(file, Str.Len(projectPrefix));
            }
        }
        else
        {
            f.WriteTo(file, "(no file)");
        }
        f.WriteTo(m.Pbuff, "'");
        CopyText(m, w);
        var paraphrase = file;
        if (m.DescribeSourceFile is not null) paraphrase = m.DescribeSourceFile(paraphrase, referred, file);
        f.WriteTo(m.Pbuff, "' %c%S%c%S%c%d%c",
            (int)Html.SourceRefChar, paraphrase,
            (int)Html.SourceRefChar, file,
            (int)Html.SourceRefChar, m.Words.Wordings.Location(w).LineNumber,
            (int)Html.SourceRefChar);
        if (m.RedirectedSentence is not null && m.RedirectedToA is not null && m.RedirectedToB is not null &&
            Wordings.Eq(Node.GetText(m.RedirectedSentence), w))
        {
            f.WriteTo(m.Pbuff, " (which asserts that ");
            CopySourceReference(m, Node.GetText(m.RedirectedToA));
            f.WriteTo(m.Pbuff, " is/are ");
            CopySourceReference(m, Node.GetText(m.RedirectedToB));
            f.WriteTo(m.Pbuff, ")");
        }
    }

    /// <summary>Writes a reference to a line of a file, in the same notation.</summary>
    public static void CopyFileReference(ProblemsModule m, TextStream? fileRef, int line)
    {
        var f = m.Foundation;
        var file = Str.New();
        f.WriteTo(file, "%S", fileRef);
        var proj = f.Html.GetLinkAbbreviationPath();
        if (proj is not null)
        {
            var projectPrefix = Str.New();
            f.WriteTo(projectPrefix, "%p", proj);
            if (Str.PrefixEq(file, projectPrefix, Str.Len(projectPrefix)))
                Str.DeleteNCharacters(file, Str.Len(projectPrefix));
        }
        else
        {
            f.WriteTo(file, "(no file)");
        }
        var paraphrase = file;
        if (m.DescribeSourceFile is not null) paraphrase = m.DescribeSourceFile(paraphrase, null, file);
        f.WriteTo(m.Pbuff, " %c%S%c%S%c%d%c",
            (int)Html.SourceRefChar, paraphrase,
            (int)Html.SourceRefChar, file,
            (int)Html.SourceRefChar, line,
            (int)Html.SourceRefChar);
    }

    // The tags removed from plain text.
    private static readonly string[] StrippedTags =
    [
        "<i>", "<b>", "<img>", "<a>", "<font>", "<i ", "<b ", "<img ", "<a ", "<font ", "<span ",
        "</i>", "</b>", "</img>", "</a>", "</span>", "</font>",
    ];

    /// <summary>
    /// Writes the buffer to a stream: as HTML if the stream is the report of problems,
    /// and otherwise as plain text, word-wrapped and indented.
    /// </summary>
    public static void OutputProblemBufferTo(ProblemsModule m, TextStream? output, int indentation)
    {
        var f = m.Foundation;
        var pbuff = m.Pbuff;
        int lineWidth = 0;
        var htmlFlag = false;
        var sigMode = false;
        var breakWidth = ProblemWordWrapWidth;
        Filename? fallback = null;
        m.FormatConsole?.Invoke(ref sigMode, ref breakWidth, ref fallback);
        if (output is not null && ReferenceEquals(output, m.ProblemsFile)) htmlFlag = true;

        if (!sigMode)
            for (var k = 0; k < indentation; k++)
            {
                f.WriteTo(output, "  ");
                lineWidth += 2;
            }
        var first = Str.New();
        var second = Str.New();
        var third = Str.New();
        // Extract details of the first source code reference, if there is one.
        for (int j = 0, fc = 0, len = Str.Len(pbuff); j < len; j++)
        {
            var ch = Str.GetAt(pbuff, j);
            if (ch == Html.SourceRefChar) fc++;
            else if (fc == 1) Streams.PutC(ch, first);
            else if (fc == 2) Streams.PutC(ch, second);
            else if (fc == 3) Streams.PutC(ch, third);
        }

        var i = 0;
        // In HTML mode, convert drawing-your-attention arrows.
        if (htmlFlag && Str.IncludesWideStringAt(pbuff, ">-->", i))
        {
            if (m.ProblemCount > m.ProblemCountAtLastIn) f.Html.TagPlain(output, "hr");
            f.Html.OpenWith(output, "p", "class=\"hang\"");
            if (m.CurrentlyIssuingAWarning) f.WriteTo(output, "<b>Warning.</b> ");
            else f.WriteTo(output, "<b>Problem.</b> ");
            i = 4;
        }
        else if (Str.IncludesWideStringAt(pbuff, ">++>", i))
        {
            if (htmlFlag) f.Html.OpenWith(output, "p", "class=\"in2\"");
            else f.WriteTo(output, "  ");
            i = 4;
        }
        else if (Str.IncludesWideStringAt(pbuff, ">--->", i))
        {
            if (htmlFlag)
            {
                f.Html.Close(output, "p");
                f.Html.TagPlain(output, "hr");
            }
            m.ProblemCountAtLastIn = m.ProblemCount + 1;
            i = 5;
        }
        else if (Str.IncludesWideStringAt(pbuff, ">+++>", i))
        {
            // Upstream's attribute here lacks its "class=\"", and is written so.
            if (htmlFlag) f.Html.OpenWith(output, "p", "halftightin3\"");
            else f.WriteTo(output, "  ");
            i = 5;
        }
        else if (Str.IncludesWideStringAt(pbuff, ">++++>", i))
        {
            if (htmlFlag) f.Html.OpenWith(output, "p", "class=\"tightin3\"");
            else f.WriteTo(output, "  ");
            i = 6;
        }
        else if (htmlFlag) f.Html.Open(output, "p");

        // In SIG mode, convert drawing-your-attention arrows.
        if (sigMode && Str.IncludesWideStringAt(pbuff, ">-->", i))
        {
            f.WriteTo(output, "\x1b[1m");
            if (Str.Len(second) > 0)
                f.WriteTo(output, "%p%S:%S: ", f.Html.GetLinkAbbreviationPath(), second, third);
            else if (fallback is not null)
                f.WriteTo(output, "%f:1: ", fallback);
            f.WriteTo(output, "\x1b[31m");
            f.WriteTo(output, "problem: ");
            f.WriteTo(output, "\x1b[0m");
            i = 4;
        }

        for (; i < Str.Len(pbuff); i++)
        {
            var c = Str.GetAt(pbuff, i);
            // In plain text mode, remove bold and italic HTML tags.
            if (!htmlFlag)
            {
                if (c == ProtectedLtChar)
                {
                    while (i < Str.Len(pbuff) && Str.GetAt(pbuff, i) != ProtectedGtChar) i++;
                    continue;
                }
                if (c == '<' && IsStrippedTag(pbuff, i))
                {
                    while (i < Str.Len(pbuff) && Str.GetAt(pbuff, i) != '>') i++;
                    continue;
                }
            }
            if (!htmlFlag && c == Html.SourceRefChar)
            {
                // Issue plain text paraphrase of source reference.
                f.WriteTo(output, "(");
                lineWidth++;
                while (Str.GetAt(pbuff, ++i) != Html.SourceRefChar)
                    if (!OutputSingleCharacter(m, output, pbuff, ref i, ref c, ref lineWidth, htmlFlag, breakWidth, indentation))
                        break;
                while (Str.GetAt(pbuff, ++i) != Html.SourceRefChar) { }
                f.WriteTo(output, ", line ");
                lineWidth += 7;
                while (Str.GetAt(pbuff, ++i) != Html.SourceRefChar)
                    if (!OutputSingleCharacter(m, output, pbuff, ref i, ref c, ref lineWidth, htmlFlag, breakWidth, indentation))
                        break;
                f.WriteTo(output, ")");
                lineWidth++;
            }
            else if (!OutputSingleCharacter(m, output, pbuff, ref i, ref c, ref lineWidth, htmlFlag, breakWidth, indentation))
            {
                break;
            }
        }
        if (htmlFlag) f.Html.Close(output, "p");
        else f.WriteTo(output, "\n");
    }

    /// <summary>
    /// Quiddity's own: the buffer as plain text, as <see cref="OutputProblemBufferTo"/>
    /// writes it to the console but without its arrow, indentation or wrapping, and with a
    /// line break for each paragraph break, which the console drops; and the source
    /// references in it.
    /// </summary>
    public static (string Text, List<ProblemSourceReference> References) PlainText(ProblemsModule m)
    {
        var pbuff = m.Pbuff;
        var len = Str.Len(pbuff);
        var text = new System.Text.StringBuilder();
        var references = new List<ProblemSourceReference>();
        var i = 0;
        foreach (var arrow in new[] { ">++++>", ">+++>", ">--->", ">-->", ">++>" })
            if (Str.IncludesWideStringAt(pbuff, arrow, 0))
            {
                i = arrow.Length;
                break;
            }
        // Paragraph breaks, which the console drops, are line breaks
        var pendingSpace = false;
        var pendingBreak = false;
        void Put(string s)
        {
            if (text.Length > 0)
            {
                if (pendingBreak) text.Append('\n');
                else if (pendingSpace) text.Append(' ');
            }
            pendingSpace = pendingBreak = false;
            text.Append(s);
        }
        string Field(ref int j)
        {
            var field = new System.Text.StringBuilder();
            while (++j < len && Str.GetAt(pbuff, j) != Html.SourceRefChar) field.Append(Character(Str.GetAt(pbuff, j)));
            return field.ToString();
        }
        for (; i < len; i++)
        {
            var c = Str.GetAt(pbuff, i);
            // As on the console, protected markup is for the HTML report only
            if (c == ProtectedLtChar)
            {
                while (i < len && Str.GetAt(pbuff, i) != ProtectedGtChar) i++;
                continue;
            }
            if (c == '<' && IsStrippedTag(pbuff, i))
            {
                while (i < len && Str.GetAt(pbuff, i) != '>') i++;
                continue;
            }
            if (c == Html.SourceRefChar)
            {
                var description = Field(ref i);
                var file = Field(ref i);
                var line = Field(ref i);
                Put("(" + description + ", line " + line + ")");
                references.Add(new ProblemSourceReference(description, file,
                    int.TryParse(line, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var n) ? n : 0));
            }
            else if (c == Html.ForceNewParaChar)
            {
                pendingBreak = true;
            }
            else if (Characters.IsWhitespace(c))
            {
                pendingSpace = true;
            }
            else
            {
                Put(Character(c));
            }
        }
        return (text.ToString(), references);
    }

    private static string Character(uint c) => c switch
    {
        ProtectedLtChar => "<",
        ProtectedGtChar => ">",
        ProtectedQuotChar => "\"",
        _ => char.ConvertFromUtf32((int)c),
    };

    private static bool IsStrippedTag(TextStream? pbuff, int i)
    {
        foreach (var tag in StrippedTags)
            if (Str.IncludesWideStringAtInsensitive(pbuff, tag, i))
                return true;
        return false;
    }

    // Upstream's "Output single character of problem message", which returns false where
    // upstream's code breaks out of the loop it is in, having found only trailing spaces.
    private static bool OutputSingleCharacter(ProblemsModule m, TextStream? output, TextStream? pbuff, ref int i,
        ref uint c, ref int lineWidth, bool htmlFlag, int breakWidth, int indentation)
    {
        var f = m.Foundation;
        c = Str.GetAt(pbuff, i);
        if (Characters.IsWhitespace(c))
        {
            // This starts a run of whitespace.
            var l = i;
            while (Characters.IsWhitespace(Str.GetAt(pbuff, l))) l++;
            if (Str.GetAt(pbuff, l) == 0) return false; // omit any trailing spaces
            i = l - 1; // skip to final whitespace character of the run
            if (htmlFlag)
            {
                Emit(m, output, ' ');
            }
            else
            {
                // In plain text mode, wrap the line or print a space as necessary.
                var wordWidth = 0;
                while (!Characters.IsWhitespace(Str.GetAt(pbuff, l)) && Str.GetAt(pbuff, l) != 0 &&
                    Str.GetAt(pbuff, l) != Html.SourceRefChar)
                {
                    l++;
                    wordWidth++;
                }
                if (lineWidth + wordWidth + 1 >= breakWidth)
                {
                    f.WriteTo(output, "\n");
                    lineWidth = 0;
                    for (l = 0; l < indentation + 1; l++)
                    {
                        lineWidth += 2;
                        f.WriteTo(output, "  ");
                    }
                }
                else
                {
                    f.WriteTo(output, " ");
                    lineWidth++;
                }
            }
        }
        else
        {
            lineWidth++;
            if (c == ProtectedLtChar) Streams.PutC('<', output);
            else if (c == ProtectedGtChar) Streams.PutC('>', output);
            else if (c == ProtectedQuotChar) Streams.PutC('"', output);
            else if (htmlFlag) Emit(m, output, c);
            else if (c != Html.SourceRefChar && c != Html.ForceNewParaChar) f.WriteTo(output, "%c", (int)c);
        }
        return true;
    }

    private static void Emit(ProblemsModule m, TextStream? output, uint c)
    {
        if (m.HtmlEmitter is not null) m.HtmlEmitter(output, c);
        else Streams.PutC(c, output);
    }

    /// <summary>Routes problem text to one stream only, or (given null) back to the usual places.</summary>
    public static TextStream? RedirectProblemStream(ProblemsModule m, TextStream? s)
    {
        m.RedirectedProblemText = s;
        return s;
    }

    /// <summary>
    /// Writes the buffer to the report of problems, standard error and the debugging
    /// log, or only to the stream problems are redirected to.
    /// </summary>
    public static void OutputProblemBuffer(ProblemsModule m, int indentation)
    {
        var f = m.Foundation;
        if (m.RedirectedProblemText is null)
        {
            OutputProblemBufferTo(m, m.ProblemsFile, indentation);
            f.WriteTo(m.ProblemsFile, "\n");
            OutputProblemBufferTo(m, f.StdErr, indentation);
            Streams.Flush(f.StdErr);
            f.WriteTo(f.DebugLog, "\n");
            OutputProblemBufferTo(m, f.DebugLog, indentation);
            f.WriteTo(f.DebugLog, "\n");
        }
        else
        {
            OutputProblemBufferTo(m, m.RedirectedProblemText, indentation);
        }
    }

    /// <summary>
    /// Finishes the report of problems, once only, letting the parent add informational
    /// messages which do not count as problems.
    /// </summary>
    public static void WriteReports(ProblemsModule m, bool disasterStruck)
    {
        if (m.TailOfReportWritten) return;
        m.TailOfReportWritten = true;

        m.CrashOnAllProblems = false;
        if (m.InformationalAddenda is not null)
        {
            var pc = m.ProblemCount;
            m.InformationalAddenda(disasterStruck, m.ProblemCount);
            m.ProblemCount = pc;
        }
        if (m.ProblemsFileActive)
        {
            if (m.EndProblemFile is not null) m.EndProblemFile(m.ProblemsFile);
            else m.Foundation.Html.Footer(m.ProblemsFile);
        }
    }
}
