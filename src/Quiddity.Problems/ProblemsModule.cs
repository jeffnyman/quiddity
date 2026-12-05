// Ported from Inform 7, problems module: Chapter 1/Problems Module.w
// (and the globals of the sections of Chapter 2)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Problems;

/// <summary>
/// Upstream's <c>FORMAT_CONSOLE_PROBLEMS_CALLBACK</c>: may switch on "silence is
/// golden" mode, change the width at which console text is wrapped, and give a file
/// to cite when a problem has no source reference.
/// </summary>
public delegate void FormatConsoleProblems(ref bool sigMode, ref int breakWidth, ref Filename? fallback);

/// <summary>
/// The state of the problems module for one run: upstream's globals in the problems
/// module. Constructing it does what upstream's <c>ProblemsModule::start</c> does,
/// and must follow the creation of the <see cref="SyntaxModule"/>.
/// </summary>
/// <remarks>
/// Upstream's <c>problem_count</c> is foundation's, so it is
/// <see cref="Errors.ProblemCount"/>. Where upstream compiles code only when the parent
/// tool defines a callback (<c>*_PROBLEMS_CALLBACK</c> and <c>PROBLEMS_HTML_EMITTER</c>,
/// all defined by <c>inform7</c>'s core module), this has a nullable hook which the
/// higher module installs; without it, the module behaves as in <c>problems-test</c>.
/// </remarks>
public sealed class ProblemsModule
{
    /// <summary>Upstream's <c>NO_HEADING_LEVELS</c>, which is 10 in every tool.</summary>
    public const int NoHeadingLevels = 10;

    /// <summary>
    /// Starts the module. Its one tree annotation, <c>problem_falls_under_ANNOT</c>, is
    /// numbered <paramref name="annotation"/>: 8 in every tool, since problems is imported
    /// straight after syntax.
    /// </summary>
    public ProblemsModule(WordsModule words, SyntaxModule syntax, int annotation = 8)
    {
        Words = words;
        Syntax = syntax;
        Foundation = words.Foundation;
        ProblemFallsUnderAnnot = annotation;
        ProblemFallsUnder = new ObjectAnnotation<ParseNode>(annotation);
        for (var i = 0; i < ProblemQuotations.Length; i++) ProblemQuotations[i] = new ProblemQuotation();
        ProblemsFile = Streams.NewInMemory();

        // A FORCE_NEW_PARA_CHAR in HTML starts a new paragraph when this module is present.
        Foundation.Html.ProblemsModulePresent = true;
        Annotations.AllowForCategory(syntax, NodeType.L2Ncat, annotation);
        Annotations.DeclareType(syntax, annotation, WriteProblemFallsUnderAnnot);
    }

    public FoundationModule Foundation { get; }

    public WordsModule Words { get; }

    public SyntaxModule Syntax { get; }

    /// <summary>Upstream's <c>problem_falls_under_ANNOT</c>.</summary>
    public int ProblemFallsUnderAnnot { get; }

    /// <summary>What heading a sentence (or heading) falls under (upstream's <c>Node::get_problem_falls_under</c>).</summary>
    public ObjectAnnotation<ParseNode> ProblemFallsUnder { get; }

    private void WriteProblemFallsUnderAnnot(TextStream? output, ParseNode p)
    {
        if (ProblemFallsUnder.Get(p) is not null)
            Foundation.WriteTo(output, "{under: '%W'}", Node.GetText(ProblemFallsUnder.Get(p)));
    }

    /// <summary>Upstream's <c>problem_count</c>, which is foundation's.</summary>
    public int ProblemCount
    {
        get => Foundation.Errors.ProblemCount;
        set => Foundation.Errors.ProblemCount = value;
    }

    // ------------------------------------------------------------------------
    // Level 0: sigils

    /// <summary>The sigil which <c>-require-problem</c> asks for, if any.</summary>
    public TextStream? SigilOfRequiredProblem { get; set; }

    public bool SigilOfRequiredProblemFound { get; set; }

    public bool EchoProblemMessageSigils { get; set; }

    public bool CrashOnAllProblems { get; set; }

    public TextStream? SigilOfLatestProblem { get; set; }

    public TextStream? SigilOfLatestUnlinkedProblem { get; set; }

    // ------------------------------------------------------------------------
    // Level 1: the buffer

    /// <summary>The problem message being put together (upstream's <c>PBUFF</c>).</summary>
    public TextStream? Pbuff { get; set; }

    internal ParseNode? RedirectedSentence { get; set; }

    internal ParseNode? RedirectedToA { get; set; }

    internal ParseNode? RedirectedToB { get; set; }

    internal int ProblemCountAtLastIn { get; set; } = 1;

    /// <summary>
    /// The report of problems, written as HTML (upstream's <c>problems_file</c>). Until a
    /// report is started this is a stream nothing reads, as upstream's is a stream which
    /// was never opened.
    /// </summary>
    public TextStream ProblemsFile { get; set; }

    /// <summary>Whether the report of problems is in use.</summary>
    public bool ProblemsFileActive { get; set; }

    public bool CurrentlyIssuingAWarning { get; set; }

    /// <summary>Where problem text currently goes, if not to the usual places.</summary>
    public TextStream? RedirectedProblemText { get; set; }

    internal bool TailOfReportWritten { get; set; }

    // ------------------------------------------------------------------------
    // Level 2: formatting

    internal ParseNode?[] LastProblemHeadings { get; } = new ParseNode?[NoHeadingLevels];

    public bool DoNotLocateProblems { get; set; }

    public int WarningCount { get; set; }

    /// <summary>
    /// The quotations <c>%1</c> to <c>%9</c>. Upstream's array has ten entries, but its
    /// range check allows an eleventh, so this has eleven.
    /// </summary>
    internal ProblemQuotation[] ProblemQuotations { get; } = new ProblemQuotation[11];

    internal bool ThisIsASubsequentUseOfProblem { get; set; }

    internal int ScanningProblemFor { get; set; } = Problems.AnyUseOfProblem;

    internal List<string?> Explanations { get; } = [];

    internal Wording AppendedSource { get; set; } = Wordings.EmptyWording;

    // ------------------------------------------------------------------------
    // Level 3: standard problems

    public bool InternalErrorThrown { get; set; }

    internal ParseNode? LatestSSubtree { get; set; }

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Changes the description of a source file in problem messages, given the
    /// description so far, the file (if known) and its name (upstream's
    /// <c>DESCRIBE_SOURCE_FILE_PROBLEMS_CALLBACK</c>).
    /// </summary>
    public Func<TextStream?, SourceFile?, TextStream, TextStream?>? DescribeSourceFile { get; set; }

    /// <summary>Adds a link to the documentation for a sigil (upstream's <c>DOCUMENTATION_REFERENCE_PROBLEMS_CALLBACK</c>).</summary>
    public Action<TextStream?, TextStream>? DocumentationReference { get; set; }

    /// <summary>Called as a problem message is about to end (upstream's <c>ENDING_MESSAGE_PROBLEMS_CALLBACK</c>).</summary>
    public Action? EndingMessage { get; set; }

    /// <summary>Called before the first problem of a run, with the report stream (upstream's <c>FIRST_PROBLEMS_CALLBACK</c>).</summary>
    public Action<TextStream>? FirstProblems { get; set; }

    /// <summary>Upstream's <c>FORMAT_CONSOLE_PROBLEMS_CALLBACK</c>.</summary>
    public FormatConsoleProblems? FormatConsole { get; set; }

    /// <summary>
    /// Glosses the source file of a heading, as "in the extension ..." (upstream's
    /// <c>GLOSS_EXTENSION_SOURCE_FILE_PROBLEMS_CALLBACK</c>).
    /// </summary>
    public Action<TextStream?, SourceFile>? GlossExtensionSourceFile { get; set; }

    /// <summary>
    /// Adds informational messages to the report, given whether disaster struck and the
    /// problem count (upstream's <c>INFORMATIONAL_ADDENDA_PROBLEMS_CALLBACK</c>).
    /// </summary>
    public Action<bool, int>? InformationalAddenda { get; set; }

    /// <summary>
    /// Opens the report of problems on a file and writes its header, returning the
    /// stream, which becomes <see cref="ProblemsFile"/> (upstream's
    /// <c>START_PROBLEM_FILE_PROBLEMS_CALLBACK</c>, which opens upstream's stream in place).
    /// </summary>
    public Func<Filename, TextStream?>? StartProblemFile { get; set; }

    /// <summary>
    /// Closes the report of problems (upstream's <c>END_PROBLEM_FILE_PROBLEMS_CALLBACK</c>);
    /// without it, the report's HTML footer is written.
    /// </summary>
    public Action<TextStream>? EndProblemFile { get; set; }

    /// <summary>The wording to cite for a heading (upstream's <c>WORDING_FOR_HEADING_NODE_PROBLEMS_CALLBACK</c>).</summary>
    public Func<ParseNode, Wording>? WordingForHeadingNode { get; set; }

    /// <summary>
    /// Writes one character of a problem to the HTML report (upstream's
    /// <c>PROBLEMS_HTML_EMITTER</c>, <c>HTML::put</c> in <c>inform7</c>); without it the
    /// character is written as it is.
    /// </summary>
    public Action<TextStream?, uint>? HtmlEmitter { get; set; }

    /// <summary>
    /// Quiddity's own: called with each problem or warning as it is issued, and with each
    /// part which continues one, unless problems are redirected to a stream. Upstream has
    /// no equivalent; what is printed is unchanged.
    /// </summary>
    public Action<IssuedProblem>? ProblemIssued { get; set; }

    /// <summary>Whether the problem being issued continues the one before (begun with asterisks).</summary>
    internal bool IssuingContinuation { get; set; }

    /// <summary>The sigil of the problem being issued, for <see cref="ProblemIssued"/>, until it is reported.</summary>
    internal string? SigilForReport { get; set; }
}

/// <summary>
/// A quotation which <c>%1</c> to <c>%9</c> expand to (upstream's <c>problem_quotation</c>):
/// either a wording, or an object with the function to write it.
/// </summary>
internal sealed class ProblemQuotation
{
    public char QuotationType;

    public bool WordingBased;

    public object? StructureQuoted;

    public Action<TextStream, object?>? Expander;

    public Wording TextQuoted;

    public TextStream? File;

    public int Line;
}
