// Ported from Inform 7, inbuild/supervisor-module: Chapter 6/Source Text.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Literate;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    // Upstream's globals in Source Text.

    /// <summary>The copy whose source text is being lexed (upstream's <c>currently_lexing_into</c>).</summary>
    internal InbuildCopy? CurrentlyLexingInto { get; set; }

    /// <summary>Upstream's <c>source_reader_in_documentation_only_mode</c>.</summary>
    internal bool SourceReaderInDocumentationOnlyMode { get; set; }

    /// <summary>
    /// The node types the supervisor defines (upstream's <c>BIBLIOGRAPHIC_NT</c> to
    /// <c>TRACE_NT</c>), numbered from the tool's first: <c>NodeType.EnumeratedNtBase</c>
    /// plus 17 in <c>inbuild</c>, plus 30 in <c>inform7</c>.
    /// </summary>
    public uint BibliographicNt { get; private set; }

    public uint ImperativeNt { get; private set; }

    public uint Inform6CodeNt { get; private set; }

    public uint TableNt { get; private set; }

    public uint EquationNt { get; private set; }

    public uint TraceNt { get; private set; }

    // ------------------------------------------------------------------------
    // Hooks for the core module (upstream's code under #ifdef CORE_MODULE)

    /// <summary>
    /// Whether console output about the files read is to be suppressed (upstream's
    /// <c>Main::silence_is_golden</c>). Consulted only if <see cref="CoreModulePresent"/>:
    /// without the core module, as in <c>inbuild</c>, nothing is printed.
    /// </summary>
    public Func<bool>? SilenceIsGolden { get; set; }

    private void SetNodeTypes(int firstNodeType)
    {
        var b = NodeType.EnumeratedNtBase + (uint)firstNodeType;
        BibliographicNt = b;
        ImperativeNt = b + 1;
        Inform6CodeNt = b + 2;
        TableNt = b + 3;
        EquationNt = b + 4;
        TraceNt = b + 5;
    }

    /// <summary>
    /// Installs the supervisor's callbacks in the words and syntax modules (upstream's
    /// <c>PROBLEM_WORDS_CALLBACK</c>, the <c>*_SYNTAX_CALLBACK</c> definitions in Source
    /// Text and Headings, and the constants <c>list_node_type</c> and
    /// <c>list_entry_node_type</c>).
    /// </summary>
    private void InstallSourceTextHooks()
    {
        Words.Lexer.ProblemCallback = (err, desc, word) => SourceText.LexerProblemHandler(this, err, desc, word);
        if (Literate is not null)
            Words.TextFromFiles.TangleWeb = (stream, web) => SourceText.TangleWebIntoSourceFile(this, stream, (LsWeb)web);
        var m = Syntax;
        m.SyntaxProblem = (errNo, w, reference, k) => SourceText.SyntaxProblemHandler(this, errNo, w, reference, k);
        m.ImperativeNt = ImperativeNt;
        m.ListNodeType = ImperativeNt;
        m.ListEntryNodeType = NodeType.UnknownNt;
        m.DetectControlStructure = w => ControlStructures.Detect(this, w) is not null;
        m.HeadingNonterminal = Nonterminals.Heading;
        m.BeginOrEndHere = (pn, reference) => SourceText.NewBeginend(this, pn, (InbuildCopy?)reference);
        m.DialogueWarning = () => Projects.DialoguePresent(this);
        m.LanguageElement = w => SourceText.NewLanguage(this, w);
        m.NewHeadingTree = t => Headings.InitialiseHeadingTree(this, t);
        m.NewHeading = (t, pn, proj) => Headings.Place(this, t, pn, (InformProject?)proj);
    }
}

/// <summary>Reading Inform 7 source text through the lexer and syntax modules (upstream's <c>SourceText::</c>).</summary>
public static class SourceText
{
    // ------------------------------------------------------------------------
    // Bridge to the lexer

    /// <summary>
    /// Converts a lexical error into a copy error attached to the copy being lexed
    /// (upstream's <c>SourceText::lexer_problem_handler</c>, its <c>PROBLEM_WORDS_CALLBACK</c>).
    /// </summary>
    public static void LexerProblemHandler(SupervisorModule s, int err, TextStream? desc, WideText word)
    {
        if (err == Lexer.MemoryOutLexerError)
            s.Foundation.Errors.Fatal("Out of memory: unable to create lexer workspace");
        if (s.CurrentlyLexingInto is not null)
        {
            var CE = CopyErrors.NewWT(CopyErrors.LexerCe, err, word, desc);
            Copies.AttachError(s, s.CurrentlyLexingInto, CE);
        }
    }

    public static bool ForDocumentationOnly(SupervisorModule s, bool state)
    {
        var oldState = s.SourceReaderInDocumentationOnlyMode;
        s.SourceReaderInDocumentationOnlyMode = state;
        return oldState;
    }

    /// <summary>
    /// Reads a file of source text, or a literate web, into the lexer for a project or
    /// extension copy (upstream's <c>SourceText::read_file</c>); the caller attaches the
    /// text to the copy.
    /// </summary>
    public static SourceFile? ReadFile(SupervisorModule s, InbuildCopy? C, LsWeb? W, Filename F, TextStream? synopsis,
        bool primary)
    {
        var f = s.Foundation;
        var documentationOnly = s.SourceReaderInDocumentationOnlyMode;

        s.CurrentlyLexingInto = C;
        object? reference = null;
        var leaf = Filenames.GetLeafname(F);
        if (primary) leaf = Str.Literal("main source text");
        var mode = UnicodeHandling.Unicode;
        var vm = Supervisor.CurrentVM(s);
        if (Quiddity.Arch.TargetVMs.Is16Bit(vm)) mode = UnicodeHandling.Zscii;

        var succeeded = false;
        SourceFile? sf = null;
        if (W is not null)
        {
            succeeded = true;
            s.Literate!.WebStructure.ReadWebSource(W, false, false);
            // Deal with literate source errors
            foreach (var Ch in W.Chapters)
                foreach (var S in Ch.Sections)
                    foreach (var error in S.LiterateSource.Errors)
                    {
                        var msg = Str.New();
                        s.Literate.WebErrors.Write(msg, error);
                        Copies.AttachError(s, C, CopyErrors.NewTF(CopyErrors.TangleErrorCe, -1, msg, F));
                        succeeded = false;
                    }
            if (succeeded)
                sf = s.Words.TextFromFiles.FeedOpenFileIntoLexer(F, null, W, leaf, documentationOnly, reference, mode,
                    false);
        }
        else
        {
            byte[]? contents = null;
            using (var handle = Filenames.OpenForReading(s.Foundation, F))
            {
                if (handle is not null)
                {
                    using var buffer = new MemoryStream();
                    handle.CopyTo(buffer);
                    contents = buffer.ToArray();
                }
            }
            if (contents is not null)
            {
                sf = s.Words.TextFromFiles.FeedOpenFileIntoLexer(F, contents, null, leaf, documentationOnly, reference,
                    mode, false);
                succeeded = true;
            }
        }
        if (s.CoreModulePresent && succeeded && !documentationOnly && !(s.SilenceIsGolden?.Invoke() ?? false))
        {
            // Tell console output about the file
            var message = "I've also read %S, which is %d words long.\n";
            if (primary) message = "I've now read %S, which is %d words long.\n";
            var wc = TextFromFiles.TotalWordCount(sf);
            f.WriteTo(f.StdOut, message, synopsis, wc);
            Streams.Flush(f.StdOut);
            f.Log(message, synopsis, wc);
        }
        s.CurrentlyLexingInto = null;
        return sf;
    }

    /// <summary>
    /// Writes the text of a literate web as a source file of Inform 7 (the code which
    /// upstream's words module compiles in <c>TextFromFiles::new_sf</c> when the literate
    /// module is present): a "begins here" sentence, the tangled web, and an "ends here".
    /// </summary>
    public static void TangleWebIntoSourceFile(SupervisorModule s, TextStream tangled, LsWeb W)
    {
        var f = s.Foundation;
        if (Str.Len(Bibliographic.GetDatum(W, Str.Literal("Version"))) > 0)
            f.WriteTo(tangled, "%S of %S by %S begins here.\n\n",
                Bibliographic.GetDatum(W, Str.Literal("Version")),
                Bibliographic.GetDatum(W, Str.Literal("Title")),
                Bibliographic.GetDatum(W, Str.Literal("Author")));
        else
            f.WriteTo(tangled, "%S by %S begins here.\n\n",
                Bibliographic.GetDatum(W, Str.Literal("Title")),
                Bibliographic.GetDatum(W, Str.Literal("Author")));
        if (Str.Len(Bibliographic.GetDatum(W, Str.Literal("Purpose"))) > 0)
            f.WriteTo(tangled, "\"%S\"\n\n", Bibliographic.GetDatum(W, Str.Literal("Purpose")));
        s.Literate!.Tangler.TangleWeb(tangled, W, null, TangleTargets.PrimaryTarget(W));
        f.WriteTo(tangled, "\n%S ends here.\n\n", Bibliographic.GetDatum(W, Str.Literal("Title")));
    }

    // ------------------------------------------------------------------------
    // Bridge to the problems system

    /// <summary>
    /// How problem messages describe a source file (upstream's
    /// <c>SourceText::describe_source_file</c>, its <c>DESCRIBE_SOURCE_FILE_PROBLEMS_CALLBACK</c>).
    /// </summary>
    public static TextStream? DescribeSourceFile(SupervisorModule s, TextStream? paraphrase, SourceFile? referred,
        TextStream? file)
    {
        paraphrase = Str.Literal("source text");
        InformExtension? E = null;
        if (referred is not null)
        {
            E = Extensions.CorrespondingTo(referred);
        }
        else
        {
            var matchedFilename = Str.New();
            foreach (var F in s.Foundation.Memory.LoopOver<InformExtension>())
            {
                if (F.ReadIntoFile is not null)
                {
                    Str.Clear(matchedFilename);
                    s.Foundation.WriteTo(matchedFilename, "%f", TextFromFiles.GetFilename(F.ReadIntoFile));
                    if (Str.Eq(matchedFilename, file)) E = F;
                }
            }
        }
        if (E is not null)
        {
            var work = E.AsCopy.Edition.Work;
            if (work is not null && Works.IsStandardRules(s, work))
                paraphrase = Str.Literal("the Standard Rules");
            else if (work is not null && Works.IsBasicInform(s, work))
                paraphrase = Str.Literal("Basic Inform");
            else
                paraphrase = file;
        }
        return paraphrase;
    }

    /// <summary>Upstream's <c>SourceText::gloss_extension</c>, its <c>GLOSS_EXTENSION_SOURCE_FILE_PROBLEMS_CALLBACK</c>.</summary>
    public static void GlossExtension(SupervisorModule s, TextStream? OUT, SourceFile? referred)
    {
        var E = Extensions.CorrespondingTo(referred);
        if (E is not null) s.Foundation.WriteTo(OUT, " in the extension %X", E.AsCopy.Edition.Work);
    }

    // ------------------------------------------------------------------------
    // Bridge to the syntax analyser

    /// <summary>Converts a syntax error into a copy error (upstream's <c>SourceText::syntax_problem_handler</c>).</summary>
    public static void SyntaxProblemHandler(SupervisorModule s, int errNo, Wording W, object? C, int k)
    {
        var CE = CopyErrors.NewN(CopyErrors.SyntaxCe, errNo, k);
        CopyErrors.SupplyWording(CE, W);
        Copies.AttachError(s, (InbuildCopy?)C, CE);
    }

    /// <summary>
    /// Creates the supervisor's node types, numbered as in <c>inbuild</c> (upstream's
    /// <c>SourceText::node_metadata</c>, its <c>NODE_METADATA_SETUP_SYNTAX_CALLBACK</c>).
    /// </summary>
    public static void NodeMetadata(SyntaxModule m) => NodeMetadataFrom(m, InbuildFirstNodeType);

    /// <summary>The index of the supervisor's first node type in <c>inbuild</c>.</summary>
    public const int InbuildFirstNodeType = 17;

    /// <summary>The index of the supervisor's first node type in <c>inform7</c>.</summary>
    public const int Inform7FirstNodeType = 30;

    /// <summary>As <see cref="NodeMetadata"/>, for a tool whose supervisor node types begin at a given index.</summary>
    public static void NodeMetadataFrom(SyntaxModule m, int firstNodeType)
    {
        var b = NodeType.EnumeratedNtBase + (uint)firstNodeType;
        NodeType.New(m, b, Str.Literal("BIBLIOGRAPHIC_NT"), 0, 0, NodeType.L2Ncat, 0);
        NodeType.New(m, b + 1, Str.Literal("IMPERATIVE_NT"), 0, NodeType.Infty, NodeType.L2Ncat, 0);
        NodeType.New(m, b + 2, Str.Literal("INFORM6CODE_NT"), 0, 0, NodeType.L2Ncat, 0);
        NodeType.New(m, b + 3, Str.Literal("TABLE_NT"), 0, 0, NodeType.L2Ncat, NodeType.TabbedNflag);
        NodeType.New(m, b + 4, Str.Literal("EQUATION_NT"), 0, 0, NodeType.L2Ncat, 0);
        NodeType.New(m, b + 5, Str.Literal("TRACE_NT"), 0, 0, NodeType.L2Ncat, 0);
    }

    /// <summary>
    /// Called at each BEGINHERE or ENDHERE node, the beginning or end of an extension
    /// (upstream's <c>SourceText::new_beginend</c>, its <c>BEGIN_OR_END_HERE_SYNTAX_CALLBACK</c>).
    /// </summary>
    public static void NewBeginend(SupervisorModule s, ParseNode pn, InbuildCopy? C)
    {
        var E = Extensions.FromCopy(C);
        if (Node.GetType(pn) == NodeType.BeginhereNt) Inclusions.CheckBeginsHere(s, pn, E!);
        if (Node.GetType(pn) == NodeType.EndhereNt) Inclusions.CheckEndsHere(s, pn, E!);
    }

    /// <summary>
    /// Called at a sentence such as "Use interactive fiction language element", a
    /// withdrawn feature (upstream's <c>SourceText::new_language</c>, its <c>LANGUAGE_ELEMENT_SYNTAX_CALLBACK</c>).
    /// </summary>
    public static void NewLanguage(SupervisorModule s, Wording W)
    {
        var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.UseElementWithdrawnSynerror);
        CopyErrors.SupplyNode(CE, s.Syntax.CurrentSentence);
        Copies.AttachError(s, (InbuildCopy?)s.Syntax.Sfsm.Ref, CE);
    }
}

public sealed partial class SupervisorNonterminals
{
    private SyntaxFsmState Sfsm => Supervisor!.Syntax.Sfsm;

    private int DividingSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int HeadingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 2; break;
            case 2: x = 3; break;
            case 3: x = 4; break;
            case 4: x = 6; break;
            case 5: x = 6; break;
            case 6: x = 7; break;
            case 7: x = 7; break;
            case 8: x = 5; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExtensionEndMarkerSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var sfsm = Sfsm;
        switch (r[0])
        {
            case 0:
                x = -1;
                // Check we can begin an extension here
                switch (sfsm.ExtPos)
                {
                    case 1: sfsm.ExtPos++; break;
                    case 2: SyntaxProblem(CopyErrors.ExtMultipleBeginsHereSynerror, w, sfsm.Ref); break;
                    case 3: SyntaxProblem(CopyErrors.ExtBeginsAfterEndsHereSynerror, w, sfsm.Ref); break;
                }
                break;
            case 1:
                x = -2;
                // Check we can end an extension here
                switch (sfsm.ExtPos)
                {
                    case 1: SyntaxProblem(CopyErrors.ExtEndsWithoutBeginsSynerror, w, sfsm.Ref); break;
                    case 2: sfsm.ExtPos++; break;
                    case 3: SyntaxProblem(CopyErrors.ExtMultipleEndsHereSynerror, w, sfsm.Ref); break;
                }
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>Upstream's <c>PROBLEM_SYNTAX_CALLBACK</c>, called directly by the grammar.</summary>
    private void SyntaxProblem(int errNo, Wording w, object? reference) =>
        SourceText.SyntaxProblemHandler(Supervisor!, errNo, w, reference, 0);

    private int StructuralSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var s = Supervisor!;
        var sfsm = Sfsm;
        switch (r[0])
        {
            case 0: x = 0; sfsm.Nt = s.BibliographicNt; break;
            case 1: x = 0; sfsm.Nt = s.BibliographicNt; break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: x = 0; sfsm.Nt = s.TraceNt; break;
            case 4: x = 0; sfsm.Nt = s.TraceNt; break;
            case 5: x = 0; sfsm.Nt = s.TableNt; break;
            case 6: x = 0; sfsm.Nt = s.EquationNt; break;
            case 7: x = 0; sfsm.Nt = NodeType.IncludeNt; break;
            case 8: x = 0; sfsm.Nt = NodeType.IncludeNt; break;
            case 9: x = 0; sfsm.Nt = s.Inform6CodeNt; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int CommaDivisibleSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int LanguageModifyingSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = -2; Sfsm.Nt = Supervisor!.Inform6CodeNt; break;
            case 1: x = -1; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}
