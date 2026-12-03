// Ported from Inform 7, problems module: Chapter 2/Problems, Level 3.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Problems;

/// <summary>
/// Semi-standard problem messages, built with the functions of
/// <see cref="Problems"/> (upstream's <c>StandardProblems::</c>): internal errors, nodal
/// errors, handmade problems, limits, lexical and sentence problems, and the report's banner.
/// </summary>
/// <remarks>
/// Upstream's internal error macros pass the C source position (<c>__FILE__</c> and
/// <c>__LINE__</c>), which reaches the message; here callers pass the position as
/// upstream's tangled code has it, the <c>.w</c> file and line.
/// </remarks>
public static class StandardProblems
{
    /// <summary>The source of this section, as upstream's <c>__FILE__</c> gives it.</summary>
    public const string Level3File = "services/problems-module/Chapter 2/Problems, Level 3.w";

    public static bool InternalErrorsHaveOccurred(ProblemsModule m) => m.InternalErrorThrown;

    /// <summary>Ends an internal error: issues it, writes the reports, and exits with code 1 (or crashes, in debugger mode).</summary>
    public static void InternalErrorEnd(ProblemsModule m)
    {
        Problems.IssueProblemEnd(m);
        ProblemBuffer.WriteReports(m, true);
        if (m.Foundation.Errors.DebuggerMode) ProblemSigils.ForceCrash(m);
        ProblemSigils.Exit(m, 1);
    }

    /// <summary>An internal error citing the current sentence, if there is one.</summary>
    public static void InternalErrorFn(ProblemsModule m, ParseNodeTree? t, string p, string filename, int linenum)
    {
        m.InternalErrorThrown = true;
        if (m.Syntax.CurrentSentence is null)
        {
            InternalErrorTuFn(m, t, p, filename, linenum);
            return;
        }
        Problems.QuoteSource(m, 1, m.Syntax.CurrentSentence);
        Problems.QuoteText(m, 2, p);
        Problems.QuoteText(m, 3, filename);
        Problems.QuoteNumber(m, 4, linenum);
        Problems.IssueProblemBegin(m, t, p);
        Problems.IssueProblemSegment(m,
            "An internal error has occurred: %2. The current sentence is %1; the " +
            "error was detected at line %4 of \"%3\". This should never happen, " +
            "and I am now halting in abject failure.");
        InternalErrorEnd(m);
    }

    /// <summary>An internal error which does not cite a sentence, safe when the tree may be broken.</summary>
    public static void InternalErrorTuFn(ProblemsModule m, ParseNodeTree? t, string p, string filename, int linenum)
    {
        m.InternalErrorThrown = true;
        Problems.QuoteText(m, 1, p);
        Problems.QuoteText(m, 2, filename);
        Problems.QuoteNumber(m, 3, linenum);
        Problems.IssueProblemBegin(m, t, p);
        Problems.IssueProblemSegment(m,
            "An internal error has occurred: %1. The error was detected at " +
            "line %3 of \"%2\". This should never happen, and I am now halting " +
            "in abject failure.");
        InternalErrorEnd(m);
    }

    public static void InternalErrorTuFnS(ProblemsModule m, ParseNodeTree? t, TextStream? p, string filename, int linenum)
    {
        m.InternalErrorThrown = true;
        Problems.QuoteStream(m, 1, p);
        Problems.QuoteText(m, 2, filename);
        Problems.QuoteNumber(m, 3, linenum);
        Problems.IssueProblemBegin(m, t, "");
        Problems.IssueProblemSegment(m,
            "An internal error has occurred: %1. The error was detected at " +
            "line %3 of \"%2\". This should never happen, and I am now halting " +
            "in abject failure.");
        InternalErrorEnd(m);
    }

    // ------------------------------------------------------------------------
    // Nodal errors

    public static void NodalErrorFn(ProblemsModule m, ParseNodeTree? t, ParseNode? pn, string p, string filename, int linenum)
    {
        m.Foundation.Log("Internal nodal error at:\n");
        m.Foundation.Log("$T\n", pn);
        InternalErrorFn(m, t, p, filename, linenum);
    }

    public static void NodalErrorFnS(ProblemsModule m, ParseNodeTree? t, ParseNode? pn, TextStream? p, string filename, int linenum)
    {
        m.Foundation.Log("Internal nodal error at:\n");
        m.Foundation.Log("$T\n", pn);
        InternalErrorTuFnS(m, t, p, filename, linenum);
    }

    /// <summary>Checks that a node has the type required (upstream's <c>internal_error_if_node_type_wrong</c>).</summary>
    public static void NodalCheck(ProblemsModule m, ParseNodeTree? t, ParseNode? pn, uint nodeTypeRequired,
        string filename, int linenum)
    {
        var f = m.Foundation;
        if (pn is null)
        {
            var internalMessage = Str.New();
            f.WriteTo(internalMessage, "NULL node found where type %S expected",
                NodeType.GetName(m.Syntax, nodeTypeRequired));
            InternalErrorTuFnS(m, t, internalMessage, filename, linenum);
        }
        else if (Node.GetType(pn) != nodeTypeRequired)
        {
            var internalMessage = Str.New();
            f.WriteTo(internalMessage, "Node of type %S found where type %S expected",
                NodeType.GetName(m.Syntax, Node.GetType(pn)),
                NodeType.GetName(m.Syntax, nodeTypeRequired));
            NodalErrorFnS(m, t, pn, internalMessage, filename, linenum);
        }
    }

    /// <summary>Upstream's <c>internal_error_on_node_type</c>, for a node of a type not expected.</summary>
    public static void InternalErrorOnNodeTypeFn(ProblemsModule m, ParseNodeTree? t, ParseNode? pn,
        string filename, int linenum)
    {
        var internalMessage = Str.New();
        if (pn is null)
            InternalErrorTuFn(m, t, "Unexpected NULL node found", filename, linenum);
        m.Foundation.WriteTo(internalMessage, "Unexpectedly found node of type %S",
            NodeType.GetName(m.Syntax, Node.GetType(pn)));
        NodalErrorFnS(m, t, pn, internalMessage, filename, linenum);
    }

    public static void SSubtreeErrorSetPosition(ProblemsModule m, ParseNodeTree? t, ParseNode? p) => m.LatestSSubtree = p;

    public static void SSubtreeError(ProblemsModule m, ParseNodeTree? t, string mess)
    {
        var f = m.Foundation;
        var internalMessage = Str.New();
        f.WriteTo(internalMessage, "S-subtree error: %s", mess);
        f.Log("%S", internalMessage);
        if (m.LatestSSubtree is not null) f.Log("Applied to the subtree:\n$T", m.LatestSSubtree);
        InternalErrorTuFnS(m, t, internalMessage, Level3File, 182);
    }

    // ------------------------------------------------------------------------
    // Handmade problems

    /// <summary>Begins a problem whose text the caller writes in segments.</summary>
    public static void HandmadeProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.IssueProblemBegin(m, t, "");
    }

    public static void HandmadeWarning(ProblemsModule m, ParseNodeTree? t, Sigil sigil)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.IssueWarningBegin(m, t, "");
    }

    // ------------------------------------------------------------------------
    // Limit problems

    public static void LimitProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil, string whatHasRunOut, int howMany)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.QuoteText(m, 1, whatHasRunOut);
        Problems.QuoteNumber(m, 2, howMany);
        Problems.IssueProblemBegin(m, t, "");
        Problems.IssueProblemSegment(m,
            "I have run out of memory for %1 - there's room for %2, but no more. " +
            "This is a 'hard limit', hard in the sense of deadlines, or luck: " +
            "there is no getting around it. You will need to rewrite your source " +
            "text so that it needs fewer %1.");
        Problems.IssueProblemEnd(m);
        ProblemBuffer.WriteReports(m, false);
        ProblemSigils.Exit(m, 1);
    }

    public static void MemoryAllocationProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil, string whatHasRunOut)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.QuoteText(m, 1, whatHasRunOut);
        Problems.IssueProblemBegin(m, t, "");
        Problems.IssueProblemSegment(m,
            "I am unable to persuade this computer to let me have memory in " +
            "which to store the %1. This rarely happens on a modern desktop or laptop, " +
            "but might occur on a small handheld device - if so, it may be a " +
            "symptom that the device isn't powerful enough to run me. (See how " +
            "I pass the blame?)");
        Problems.IssueProblemEnd(m);
        ProblemBuffer.WriteReports(m, false);
        ProblemSigils.Exit(m, 1);
    }

    // ------------------------------------------------------------------------
    // Problems unlocated in the source text

    private const string LexicalExplanation =
        "This is a low-level problem happening when I am still reading in the " +
        "source. Such problems sometimes arise because I have been told to " +
        "read a source file which is not text at all.";

    /// <summary>A lexical problem, concerning a wide string or else the current sentence.</summary>
    public static void LexicalProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil, string message,
        string? concerning, string? exp)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        var lexicalExplanation = exp ?? LexicalExplanation;
        Problems.QuoteText(m, 1, message);
        if (concerning is not null) Problems.QuoteWideText(m, 2, concerning);
        else if (m.Syntax.CurrentSentence is not null) Problems.QuoteSource(m, 2, m.Syntax.CurrentSentence);
        else Problems.QuoteText(m, 2, "<text generated internally>");
        Problems.QuoteText(m, 3, lexicalExplanation);
        Problems.IssueProblemBegin(m, t, lexicalExplanation);
        Problems.IssueProblemSegment(m, "%1: %2.%L %3");
        Problems.IssueProblemEnd(m);
    }

    public static void LexicalProblemS(ProblemsModule m, ParseNodeTree? t, Sigil sigil, string message,
        TextStream? concerning, string? exp)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        var lexicalExplanation = exp ?? LexicalExplanation;
        Problems.QuoteText(m, 1, message);
        if (concerning is not null) Problems.QuoteStream(m, 2, concerning);
        else if (m.Syntax.CurrentSentence is not null) Problems.QuoteSource(m, 2, m.Syntax.CurrentSentence);
        else Problems.QuoteText(m, 2, "<text generated internally>");
        Problems.QuoteText(m, 3, lexicalExplanation);
        Problems.IssueProblemBegin(m, t, lexicalExplanation);
        Problems.IssueProblemSegment(m, "%1: %2.%L %3");
        Problems.IssueProblemEnd(m);
    }

    public static void UnlocatedProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil, string message)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        m.DoNotLocateProblems = true;
        Problems.IssueProblemBegin(m, t, message);
        Problems.IssueProblemSegment(m, message);
        Problems.IssueProblemEnd(m);
        m.DoNotLocateProblems = false;
    }

    public static void UnlocatedProblemOnFile(ProblemsModule m, ParseNodeTree? t, Sigil sigil, string message, Filename? file)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        m.DoNotLocateProblems = true;
        var fn = Str.New();
        m.Foundation.WriteTo(fn, "%f", file);
        Problems.QuoteStream(m, 1, fn);
        Problems.IssueProblemBegin(m, t, message);
        Problems.IssueProblemSegment(m, message);
        Problems.IssueProblemEnd(m);
        m.DoNotLocateProblems = false;
    }

    // ------------------------------------------------------------------------
    // Problems keyed to positions in the source text

    /// <summary>The most prolific problem: it quotes the current sentence and gives a message and explanation.</summary>
    public static void SentenceProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil, string message, string explanation)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.QuoteSource(m, 1, m.Syntax.CurrentSentence);
        Problems.QuoteText(m, 2, message);
        Problems.QuoteText(m, 3, explanation);
        Problems.IssueProblemBegin(m, t, explanation);
        Problems.IssueProblemSegment(m, "You wrote %1: %Sagain, %2.%Lbut %2, %3");
        Problems.IssueProblemEnd(m);
    }

    public static void SentenceProblemWithNote(ProblemsModule m, ParseNodeTree? t, Sigil sigil, string message,
        string explanation, string note)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.QuoteSource(m, 1, m.Syntax.CurrentSentence);
        Problems.QuoteText(m, 2, message);
        Problems.QuoteText(m, 3, explanation);
        Problems.QuoteText(m, 4, note);
        Problems.IssueProblemBegin(m, t, explanation);
        Problems.IssueProblemSegment(m, "You wrote %1: %Sagain, %2.%Lbut %2, %3 %P%4");
        Problems.IssueProblemEnd(m);
    }

    public static void SentenceInDetailProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil, Wording w,
        string message, string explanation)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.QuoteSource(m, 1, m.Syntax.CurrentSentence);
        Problems.QuoteText(m, 2, message);
        Problems.QuoteText(m, 3, explanation);
        Problems.QuoteWording(m, 4, w);
        Problems.IssueProblemBegin(m, t, explanation);
        Problems.IssueProblemSegment(m,
            "You wrote %1, and in particular '%4': %Sagain, %2.%Lbut %2, %3");
        Problems.IssueProblemEnd(m);
    }

    public static void NegativeSentenceProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil) =>
        SentenceProblem(m, t, sigil,
            "assertions about the initial state of play must be positive, not negative",
            "so 'The cat is an animal' is fine but not 'The cat is not a container'. " +
            "I have only very feeble powers of deduction - sometimes the implications " +
            "of a negative statement are obvious to a human reader, but not to me.");

    // ------------------------------------------------------------------------
    // Definition problems

    public static void DefinitionProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil, ParseNode? q,
        string message, string explanation)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.QuoteSource(m, 1, q);
        Problems.QuoteText(m, 2, message);
        Problems.QuoteText(m, 3, explanation);
        Problems.IssueProblemBegin(m, t, explanation);
        Problems.IssueProblemSegment(m,
            "You gave as a definition %1: %Sagain, %2.%Lbut %2, %3");
        Problems.IssueProblemEnd(m);
    }

    public static void AdjectiveProblem(ProblemsModule m, ParseNodeTree? t, Sigil sigil, Wording ix, Wording d,
        string message, string explanation)
    {
        ProblemSigils.ActOnSigil(m, sigil);
        Problems.QuoteWording(m, 1, ix);
        Problems.QuoteWording(m, 2, d);
        Problems.QuoteText(m, 3, message);
        Problems.QuoteText(m, 4, explanation);
        Problems.QuoteSource(m, 5, m.Syntax.CurrentSentence);
        Problems.IssueProblemBegin(m, t, explanation);
        Problems.IssueProblemSegment(m,
            "In %5 you defined an adjective by '%1' intending that " +
            "it would apply to '%2': %Sagain, %3.%Lbut %3, %4");
        Problems.IssueProblemEnd(m);
    }

    // ------------------------------------------------------------------------
    // The report of problems

    /// <summary>Starts the report of problems on a file, if one is given and the parent can open it.</summary>
    public static void StartProblemsReport(ProblemsModule m, Filename? file)
    {
        if (file is not null)
        {
            if (m.StartProblemFile is not null)
            {
                var stream = m.StartProblemFile(file);
                if (stream is not null) m.ProblemsFile = stream;
            }
            m.ProblemsFileActive = true;
        }
        else
        {
            m.ProblemsFileActive = false;
        }
    }

    /// <summary>Writes the banner at the top of the report, with its verdict.</summary>
    public static void IssueProblemsBanner(ProblemsModule m, TextStream? output, string verdict)
    {
        var f = m.Foundation;
        var html = f.Html;
        html.Comment(output, Str.Literal("BANNER BEGINS"));
        html.OpenWith(output, "table", "cellspacing=\"3\" border=\"0\" width=\"100%%\"");
        html.OpenWith(output, "tr", "id=\"surround0\"");
        html.OpenWith(output, "td", "style=\"width:100%%\"");
        html.Comment(output, Str.Literal("HEADING BEGINS"));
        var styling = Str.Literal("failed");
        if (verdict == "Succeeded") styling = Str.Literal("succeeded");
        html.OpenWith(output, "div", "class=\"headingpanellayout headingpanel%S\"", styling);
        html.OpenWith(output, "div", "class=\"headingtext\"");
        html.BeginSpan(output, Str.Literal("headingpaneltext"));
        f.WriteTo(output, "Report on Translation: %s", verdict);
        html.EndSpan(output);
        html.Close(output, "div");
        html.OpenWith(output, "div", "class=\"headingrubric\"");
        html.BeginSpan(output, Str.Literal("headingpanelrubric"));
        f.WriteTo(output, "Produced by %B", 0, 1);
        html.EndSpan(output);
        html.Close(output, "div");
        html.Close(output, "div");
        html.Comment(output, Str.Literal("HEADING ENDS"));
        html.Close(output, "td");
        html.Close(output, "tr");
        html.Close(output, "table");
        html.Comment(output, Str.Literal("BANNER ENDS"));
    }
}
