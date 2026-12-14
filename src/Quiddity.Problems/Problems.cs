// Ported from Inform 7, problems module: Chapter 2/Problems, Level 2.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Problems;

/// <summary>
/// Assembling and formatting problem messages in the problem buffer (upstream's
/// <c>Problems::</c>): the location of a problem by headings, quotations, the short and
/// long forms of messages, and their beginnings, segments and ends.
/// </summary>
/// <remarks>
/// Upstream's messages are C strings (<c>char *</c>): here they are .NET strings, read
/// as upstream reads them, byte by byte in UTF-8 with each byte a signed <c>char</c>.
/// Upstream recognizes a message seen before by comparing pointers; the reference
/// build is compiled as a single translation unit, in which identical string literals
/// share one address, so comparing the texts gives the same answers.
/// </remarks>
public static class Problems
{
    public const int AnyUseOfProblem = 1;

    public const int FirstUseOfProblem = 2;

    public const int SubsequentUseOfProblem = 3;

    /// <summary>How many explanations are remembered before none are given (upstream's <c>PATIENCE_EXHAUSTION_POINT</c>).</summary>
    public const int PatienceExhaustionPoint = 100;

    // ------------------------------------------------------------------------
    // Locating problems by headings

    /// <summary>
    /// Finds the heading at each level which <paramref name="sentence"/> falls under, by
    /// traversing the tree up to it.
    /// </summary>
    public static void FindHeadingsAt(ProblemsModule m, ParseNodeTree t, ParseNode? sentence, ParseNode?[] problemHeadings)
    {
        for (var i = 0; i < ProblemsModule.NoHeadingLevels; i++) problemHeadings[i] = null;
        if (sentence is null) return;
        var x = sentence;
        SyntaxTree.TraverseToFind(t, (ParseNode p, ParseNode? from, ref ParseNode? s) => VisitForHeadings(m, p, from, ref s), ref x);
        var q = m.ProblemFallsUnder.Get(sentence);
        while (q is not null)
        {
            var l = Annotations.ReadInt(q, Annotations.HeadingLevelAnnot);
            problemHeadings[l] = q;
            q = m.ProblemFallsUnder.Get(q);
        }
    }

    private static bool VisitForHeadings(ProblemsModule m, ParseNode p, ParseNode? from, ref ParseNode? sentence)
    {
        if (p == sentence)
        {
            m.ProblemFallsUnder.Set(p, from);
            return true;
        }
        if (Node.GetType(p) == NodeType.HeadingNt) m.ProblemFallsUnder.Set(p, from);
        return false;
    }

    /// <summary>
    /// Begins a problem with the headings it falls under, if they differ from those of
    /// the previous problem; this mentions only the levels which have changed.
    /// </summary>
    public static void ShowProblemLocation(ProblemsModule m, ParseNodeTree? t)
    {
        var f = m.Foundation;
        var problemHeadings = new ParseNode?[ProblemsModule.NoHeadingLevels];
        int i;
        var found = false;
        if (m.ProblemCount + m.WarningCount == 0)
        {
            m.FirstProblems?.Invoke(m.ProblemsFile);
            for (i = 0; i < ProblemsModule.NoHeadingLevels; i++) m.LastProblemHeadings[i] = null;
        }
        if (t is null || m.DoNotLocateProblems) return;
        FindHeadingsAt(m, t, m.Syntax.CurrentSentence, problemHeadings);
        for (i = 0; i < ProblemsModule.NoHeadingLevels; i++) if (problemHeadings[i] is not null) found = true;
        if (found)
            for (i = 1; i < ProblemsModule.NoHeadingLevels; i++)
                if (m.LastProblemHeadings[i] != problemHeadings[i])
                {
                    // Print the heading position.
                    SourceFile? pos = null;
                    ProblemBuffer.Clear(m);
                    if (m.ProblemCount > 0) f.WriteTo(m.Pbuff, ">---> ");
                    f.WriteTo(m.Pbuff, "In");
                    var any = false;
                    for (; i < ProblemsModule.NoHeadingLevels; i++)
                        if (problemHeadings[i] is not null)
                        {
                            var w = Node.GetText(problemHeadings[i]);
                            if (m.WordingForHeadingNode is not null) w = m.WordingForHeadingNode(problemHeadings[i]!);
                            pos = m.Words.Lexer.FileOfOrigin(Wordings.FirstWn(w));
                            if (any) f.WriteTo(m.Pbuff, ", ");
                            else f.WriteTo(m.Pbuff, " ");
                            any = true;
                            ProblemBuffer.CopyText(m, w);
                        }
                    if (!any) f.WriteTo(m.Pbuff, " the main source text");
                    if (pos is not null) m.GlossExtensionSourceFile?.Invoke(m.Pbuff, pos);
                    f.WriteTo(m.Pbuff, ":");
                    ProblemBuffer.OutputProblemBuffer(m, 0);
                    ProblemBuffer.Clear(m);
                    break;
                }
        for (i = 0; i < ProblemsModule.NoHeadingLevels; i++) m.LastProblemHeadings[i] = problemHeadings[i];
    }

    // ------------------------------------------------------------------------
    // Quotations

    private static ProblemQuotation Quotation(ProblemsModule m, int t)
    {
        if (t < 0 || t > 10) InternalErrorException.Raise("problem quotation number out of range");
        return m.ProblemQuotations[t];
    }

    /// <summary>Quotes an object as <c>%t</c>, to be written by <paramref name="f"/>.</summary>
    public static void ProblemQuote(ProblemsModule m, int t, object? v, Action<TextStream, object?> f)
    {
        var q = Quotation(m, t);
        q.StructureQuoted = v;
        q.Expander = f;
        q.QuotationType = '?';
        q.WordingBased = false;
        q.TextQuoted = Wordings.EmptyWording;
        q.File = null;
        q.Line = 0;
    }

    public static void ProblemQuoteTinted(ProblemsModule m, int t, object? v, Action<TextStream, object?> f, char type)
    {
        var q = Quotation(m, t);
        q.StructureQuoted = v;
        q.Expander = f;
        q.QuotationType = type;
        q.WordingBased = false;
        q.TextQuoted = Wordings.EmptyWording;
        q.File = null;
        q.Line = 0;
    }

    public static void ProblemQuoteTextual(ProblemsModule m, int t, char type, Wording w)
    {
        var q = Quotation(m, t);
        q.StructureQuoted = null;
        q.QuotationType = type;
        q.WordingBased = true;
        q.TextQuoted = w;
        q.File = null;
        q.Line = 0;
    }

    public static void ProblemQuoteFile(ProblemsModule m, int t, TextStream? file, int line)
    {
        var q = Quotation(m, t);
        q.StructureQuoted = null;
        q.QuotationType = 'F';
        q.WordingBased = false;
        q.TextQuoted = Wordings.EmptyWording;
        q.File = Str.Duplicate(file);
        q.Line = line;
    }

    public static void QuoteSource(ProblemsModule m, int t, ParseNode? p)
    {
        if (p is null) ProblemQuoteTextual(m, t, 'S', Wordings.EmptyWording);
        else QuoteWordingAsSource(m, t, Node.GetText(p));
    }

    public static void QuoteSourceElidingBegin(ProblemsModule m, int t, ParseNode? p)
    {
        if (p is null) ProblemQuoteTextual(m, t, 'S', Wordings.EmptyWording);
        else ProblemQuoteTextual(m, t, 'S', Node.GetText(p));
    }

    public static void QuoteWording(ProblemsModule m, int t, Wording w) => ProblemQuoteTextual(m, t, 'W', w);

    public static void QuoteWordingTintedGreen(ProblemsModule m, int t, Wording w) => ProblemQuoteTextual(m, t, 'g', w);

    public static void QuoteWordingTintedRed(ProblemsModule m, int t, Wording w) => ProblemQuoteTextual(m, t, 'r', w);

    public static void QuoteWordingAsSource(ProblemsModule m, int t, Wording w) => ProblemQuoteTextual(m, t, 'S', w);

    /// <summary>Quotes a C string (upstream's <c>Problems::quote_text</c>).</summary>
    public static void QuoteText(ProblemsModule m, int t, string? p) =>
        ProblemQuote(m, t, p, (output, v) => m.Foundation.WriteTo(output, "%s", (string?)v));

    /// <summary>Quotes a wide string (upstream's <c>Problems::quote_wide_text</c>).</summary>
    public static void QuoteWideText(ProblemsModule m, int t, string? p) =>
        ProblemQuote(m, t, p, (output, v) => m.Foundation.WriteTo(output, "%w", (string?)v));

    /// <summary>Quotes the name of a nonterminal, with its angle brackets written as single quotes.</summary>
    public static void QuoteNonterminal(ProblemsModule m, int t, Nonterminal? nt) =>
        ProblemQuote(m, t, nt, (output, v) => ExpandNonterminal(m, output, (Nonterminal?)v));

    private static void ExpandNonterminal(ProblemsModule m, TextStream output, Nonterminal? nt)
    {
        if (nt is null)
        {
            m.Foundation.WriteTo(output, "(no nonterminal)");
            return;
        }
        var name = Str.New();
        m.Foundation.WriteTo(name, "%w", Vocabulary.GetExemplar(nt.NonterminalId, false));
        for (var i = 0; i < Str.Len(name); i++)
        {
            var c = Str.GetAt(name, i);
            if (c == '<' || c == '>') c = '\'';
            Streams.PutC(c, output);
        }
    }

    public static void QuoteStream(ProblemsModule m, int t, TextStream? p) =>
        ProblemQuote(m, t, p, (output, v) => m.Foundation.WriteTo(output, "%S", (TextStream?)v));

    public static void QuoteStreamTintedGreen(ProblemsModule m, int t, TextStream? p) =>
        ProblemQuoteTinted(m, t, p, (output, v) => m.Foundation.WriteTo(output, "%S", (TextStream?)v), 'g');

    public static void QuoteStreamTintedRed(ProblemsModule m, int t, TextStream? p) =>
        ProblemQuoteTinted(m, t, p, (output, v) => m.Foundation.WriteTo(output, "%S", (TextStream?)v), 'r');

    /// <summary>Quotes a word assemblage (upstream's <c>Problems::quote_wa</c>).</summary>
    public static void QuoteWa(ProblemsModule m, int t, WordAssemblage p) =>
        ProblemQuote(m, t, p, (output, v) => m.Foundation.WriteTo(output, "%A", v));

    /// <summary>Writes a wording, truncated to a tolerable length.</summary>
    public static void ExpandTextWithinReason(ProblemsModule m, TextStream? output, Wording w)
    {
        w = Wordings.Truncate(w, ProblemBuffer.QuotationToleranceLimit);
        m.Foundation.WriteTo(output, "%<W", w);
    }

    /// <summary>
    /// Quotes a number. (Upstream quotes a pointer to an integer, read when the message
    /// is written; every use writes the message before the integer changes.)
    /// </summary>
    public static void QuoteNumber(ProblemsModule m, int t, int p) =>
        ProblemQuote(m, t, p, (output, v) => m.Foundation.WriteTo(output, "%d", (int)v!));

    // ------------------------------------------------------------------------
    // Short and long forms

    /// <summary>
    /// Whether an explanation has been given before in this run, remembering it if not;
    /// once patience is exhausted, every explanation counts as given.
    /// </summary>
    public static bool ExplainedBefore(ProblemsModule m, string? explanation)
    {
        if (m.Explanations.Count == PatienceExhaustionPoint) return true;
        foreach (var e in m.Explanations)
            if (string.Equals(explanation, e, StringComparison.Ordinal))
                return true;
        m.Explanations.Add(explanation);
        return false;
    }

    public static bool WarningsOccurred(ProblemsModule m) => m.WarningCount > 0;

    // ------------------------------------------------------------------------
    // How problems begin and end

    public static void IssueProblemBegin(ProblemsModule m, ParseNodeTree? t, string? message) =>
        IssueAdvisoryBegin(m, t, message, true);

    public static void IssueWarningBegin(ProblemsModule m, ParseNodeTree? t, string? message) =>
        IssueAdvisoryBegin(m, t, message, false);

    /// <summary>
    /// Begins a problem or warning. A message of asterisks continues one already partly
    /// issued; otherwise the problem is located and counted, and the long or short form is
    /// chosen by whether its explanation has been given before.
    /// </summary>
    public static void IssueAdvisoryBegin(ProblemsModule m, ParseNodeTree? t, string? message, bool problematic)
    {
        var f = m.Foundation;
        m.CurrentlyIssuingAWarning = !problematic;
        m.IssuingContinuation = message is "*" or "**" or "***" or "****";
        ProblemBuffer.Clear(m);
        if (message == "*")
        {
            f.WriteTo(m.Pbuff, ">++>");
            m.ThisIsASubsequentUseOfProblem = false;
        }
        else if (message == "****")
        {
            f.WriteTo(m.Pbuff, ">++++>");
            m.ThisIsASubsequentUseOfProblem = false;
        }
        else if (message == "***")
        {
            f.WriteTo(m.Pbuff, ">+++>");
            m.ThisIsASubsequentUseOfProblem = false;
        }
        else if (message == "**")
        {
            m.ThisIsASubsequentUseOfProblem = false;
        }
        else
        {
            ShowProblemLocation(m, t);
            if (problematic) m.ProblemCount++;
            else m.WarningCount++;
            f.WriteTo(m.Pbuff, ">--> ");
            m.ThisIsASubsequentUseOfProblem = ExplainedBefore(m, message);
        }
        m.ScanningProblemFor = AnyUseOfProblem;
    }

    public static void IssueProblemEnd(ProblemsModule m)
    {
        m.EndingMessage?.Invoke();
        ReportIssuedProblem(m);
        ProblemBuffer.OutputProblemBuffer(m, 1);
        ProblemDocumentationLinks(m, m.ProblemsFile);
        if (m.CrashOnAllProblems) ProblemSigils.ForceCrash(m);
        m.CurrentlyIssuingAWarning = false;
    }

    public static void IssueWarningEnd(ProblemsModule m) => IssueProblemEnd(m);

    /// <summary>
    /// Quiddity's own: passes the problem in the buffer to <see cref="ProblemsModule.ProblemIssued"/>,
    /// with the sigil recorded for it, which a continuation does not repeat.
    /// </summary>
    private static void ReportIssuedProblem(ProblemsModule m)
    {
        var sigil = m.IssuingContinuation ? null : m.SigilForReport;
        if (!m.IssuingContinuation) m.SigilForReport = null;
        if (m.ProblemIssued is null || m.RedirectedProblemText is not null) return;
        var (text, references) = ProblemBuffer.PlainText(m);
        m.ProblemIssued(new IssuedProblem(m.CurrentlyIssuingAWarning, m.IssuingContinuation, sigil, text, references));
    }

    /// <summary>Links the latest problem not yet linked to the documentation, if the parent can.</summary>
    public static void ProblemDocumentationLinks(ProblemsModule m, TextStream? output)
    {
        if (Str.Len(m.SigilOfLatestUnlinkedProblem) == 0) return;
        m.DocumentationReference?.Invoke(output, m.SigilOfLatestUnlinkedProblem!);
        Str.Clear(m.SigilOfLatestUnlinkedProblem);
    }

    public static TextStream? LatestSigil(ProblemsModule m) => m.SigilOfLatestProblem;

    // ------------------------------------------------------------------------
    // Appending source

    public static void AppendSource(ProblemsModule m, Wording w) => m.AppendedSource = w;

    public static void TranscribeAppendedSource(ProblemsModule m)
    {
        if (Wordings.Nonempty(m.AppendedSource)) ProblemBuffer.CopySourceReference(m, m.AppendedSource);
    }

    // ------------------------------------------------------------------------
    // Issuing a segment of a problem message

    /// <summary>
    /// Appends a piece of a problem message to the buffer, acting on the escapes
    /// <c>%A</c>, <c>%L</c> and <c>%S</c> (text for any use, the first use only, or later
    /// uses only), <c>%P</c> (a paragraph break), <c>%%</c>, and <c>%1</c> to <c>%9</c>
    /// (the quotations).
    /// </summary>
    public static void IssueProblemSegment(ProblemsModule m, string message)
    {
        var f = m.Foundation;
        var bytes = Encoding.UTF8.GetBytes(message);
        // message[i], as a signed char; 0 past the end, as for a C string.
        int At(int i) => i < bytes.Length ? (sbyte)bytes[i] : 0;
        for (var i = 0; At(i) != 0; i++)
        {
            if (At(i) == '%')
            {
                switch (At(i + 1))
                {
                    case 'A': m.ScanningProblemFor = AnyUseOfProblem; i++; continue;
                    case 'L': m.ScanningProblemFor = FirstUseOfProblem; i++; continue;
                    case 'S': m.ScanningProblemFor = SubsequentUseOfProblem; i++; continue;
                }
            }
            if (m.ScanningProblemFor == SubsequentUseOfProblem && !m.ThisIsASubsequentUseOfProblem) continue;
            if (m.ScanningProblemFor == FirstUseOfProblem && m.ThisIsASubsequentUseOfProblem) continue;
            // Act on the problem message text, since it is now contextually allowed.
            if (At(i) == '%')
            {
                switch (At(i + 1))
                {
                    case 'P': Streams.PutC(Html.ForceNewParaChar, m.Pbuff); i++; continue;
                    case '%': Streams.PutC('%', m.Pbuff); i++; continue;
                }
                if (Characters.IsDigit(unchecked((uint)At(i + 1))))
                {
                    var t = At(i + 1) - '0';
                    i++;
                    if (t >= 1 && t <= 9)
                    {
                        var q = m.ProblemQuotations[t];
                        if (q.QuotationType == 'F') ProblemBuffer.CopyFileReference(m, q.File, q.Line);
                        else if (q.WordingBased) ExpandWordingBasedEscape(m, q);
                        else ExpandStructureBasedEscape(m, q);
                    }
                    continue;
                }
            }
            Streams.PutC(unchecked((uint)At(i)), m.Pbuff);
        }
    }

    public static void IssueWarningSegment(ProblemsModule m, string message) => IssueProblemSegment(m, message);

    private static void ExpandWordingBasedEscape(ProblemsModule m, ProblemQuotation q)
    {
        var f = m.Foundation;
        switch (q.QuotationType)
        {
            // Monochrome wording
            case 'S': ProblemBuffer.CopySourceReference(m, q.TextQuoted); break;
            case 'W': ProblemBuffer.CopyText(m, q.TextQuoted); break;
            // Tinted wording
            case 'r':
            case 'g':
                {
                    var output = Str.New();
                    f.Html.BeginSpan(output, Str.Literal(q.QuotationType == 'r' ? "problemred" : "problemgreen"));
                    f.WriteTo(output, "%W", q.TextQuoted);
                    f.Html.EndSpan(output);
                    Spool(m, output);
                    break;
                }
            default: InternalErrorException.Raise("unknown error token type", "services/problems-module/Chapter 2/Problems, Level 2.w", 482); break;
        }
    }

    private static void ExpandStructureBasedEscape(ProblemsModule m, ProblemQuotation q)
    {
        var f = m.Foundation;
        AppendSource(m, Wordings.EmptyWording);
        var output = Str.New();
        if (q.QuotationType == 'r') f.Html.BeginSpan(output, Str.Literal("problemred"));
        if (q.QuotationType == 'g') f.Html.BeginSpan(output, Str.Literal("problemgreen"));
        q.Expander!(output, q.StructureQuoted);
        if (q.QuotationType == 'r') f.Html.EndSpan(output);
        if (q.QuotationType == 'g') f.Html.EndSpan(output);
        Spool(m, output);
        TranscribeAppendedSource(m);
    }

    // Spools text to the buffer, protecting the characters which would otherwise be read as HTML.
    private static void Spool(ProblemsModule m, TextStream output)
    {
        for (var i = 0; i < Str.Len(output); i++)
        {
            var c = Str.GetAt(output, i);
            if (c == '<') c = ProblemBuffer.ProtectedLtChar;
            if (c == '>') c = ProblemBuffer.ProtectedGtChar;
            if (c == '"') c = ProblemBuffer.ProtectedQuotChar;
            Streams.PutC(c, m.Pbuff);
        }
    }

    /// <summary>Appends text to the buffer as it is, without acting on escapes.</summary>
    public static void IssueProblemSegmentFromStream(ProblemsModule m, TextStream? message) =>
        m.Foundation.WriteTo(m.Pbuff, "%S", message);

    // ------------------------------------------------------------------------
    // Fatalities

    public static void Fatal(ProblemsModule m, string message)
    {
        var f = m.Foundation;
        f.WriteTo(f.StdErr, message);
        f.WriteTo(f.StdErr, "\n");
        Streams.Flush(f.StdErr);
        if (m.CrashOnAllProblems) ProblemSigils.ForceCrash(m);
        ProblemSigils.Exit(m, 2);
    }

    public static void FatalOnFile(ProblemsModule m, string message, Filename? file)
    {
        var f = m.Foundation;
        f.WriteTo(f.StdErr, message);
        f.WriteTo(f.StdErr, "\nOffending filename: <%f>\n", file);
        Streams.Flush(f.StdErr);
        if (m.CrashOnAllProblems) ProblemSigils.ForceCrash(m);
        ProblemSigils.Exit(m, 2);
    }
}
