using System.Text;
using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Problems.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/problems-probe.c</c>, which is
/// compiled with the reference build's tangled <c>problems-test</c> (the problems module
/// with no parent callbacks) and issues problems of every standard kind, in plain text
/// and in an HTML report, with locations by headings, quotations of every sort, long
/// and short forms, continuations, warnings and sigils; and the fatal and internal
/// errors, each in a mode of its own. The transcripts (<c>Data/probe/problems-MODE.txt</c>,
/// ending with the exit code) must be identical.
/// </summary>
public sealed class ProblemsProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Problems.Tests", "Data");

    private readonly TextStream o;
    private readonly ProblemsTestTool tool;
    private readonly FoundationModule f;
    private readonly WordsModule w;
    private readonly SyntaxModule s;
    private readonly ProblemsModule m;
    private readonly List<ParseNode> sentences = [];
    private int visitCount;

    public ProblemsProbeTests()
    {
        o = Streams.NewInMemory();
        tool = ProblemsTestTool.Start(o, o);
        f = tool.F;
        w = tool.W;
        s = tool.S;
        m = tool.P;
    }

    public static TheoryData<string> Modes() =>
    [
        "api", "fatal", "fatalfile", "internal", "internal2", "nodal", "nodalnull", "onnodetype",
        "ssubtree", "limit", "memory", "require", "requirefound",
    ];

    [Theory]
    [MemberData(nameof(Modes))]
    public void MatchesOracleTranscript(string mode)
    {
        var exitCode = 0;
        try
        {
            Run(mode);
        }
        catch (Exception e) when (e is InternalErrorException or FatalErrorException)
        {
            exitCode = f.ExitCodeFor(e);
        }
        P("exit=%d\n", exitCode);

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "probe", $"problems-{mode}.txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o));
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i], $"line {i + 1}:\nexpected <{expectedLines[i]}>\nactual   <{actualLines[i]}>");
        Assert.Equal(expected, actual);
    }

    private void Run(string mode)
    {
        tool.Load(Path.Combine(GoldenMaster.Root, "problems-test", "Syntax.preform").Replace(Path.DirectorySeparatorChar, '/'));
        f.DebugLog = f.StdOut;
        Streams.EnableDebugging(f.DebugLog);

        var data = DataDirectory.Replace(Path.DirectorySeparatorChar, '/');
        f.Html.SetLinkAbbreviationPath(Pathnames.FromText(T(data)));
        var file = Filenames.In(Pathnames.FromText(T(data)), T("probe-source.txt"));
        var fd = w.Feeds.Begin();
        w.TextFromFiles.FeedIntoLexer(file!, null);
        var wd = w.Feeds.End(fd);
        tool.SyntaxTree = SyntaxTree.New(s);
        P("Read %d words\n", Wordings.Length(wd));
        Sentences.Break(tool.SyntaxTree, wd);
        if (mode == "api")
        {
            Api(data);
        }
        else
        {
            SyntaxTree.Traverse(tool.SyntaxTree, Collect);
            Failure(mode);
        }
    }

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private TextStream T(string text)
    {
        var t = Str.New();
        f.WriteTo(t, "%s", text);
        return t;
    }

    private static Sigil Sig(string name, int n) => new(name, "probe.w", n);

    private ParseNodeTree? Tree => tool.SyntaxTree;

    private void Collect(ParseNode p)
    {
        if (Node.GetType(p) == NodeType.SentenceNt && sentences.Count < 20) sentences.Add(p);
    }

    private void Counts(string where) =>
        P("[%s: problems=%d warnings=%d occurred=%d internal=%d latest=%S]\n", where,
            m.ProblemCount, m.WarningCount, Problems.WarningsOccurred(m) ? 1 : 0,
            StandardProblems.InternalErrorsHaveOccurred(m) ? 1 : 0, Problems.LatestSigil(m));

    // ------------------------------------------------------------------------

    private void IssueAt(ParseNode p)
    {
        if (Node.GetType(p) != NodeType.SentenceNt) return;
        visitCount++;
        var wd = Node.GetText(p);
        switch (visitCount)
        {
            case 1:
                StandardProblems.SentenceProblem(m, Tree, Sig("PM_First", 10),
                    "you cannot do that", "because it is wrong.");
                break;
            case 2:
                StandardProblems.SentenceProblem(m, Tree, Sig("PM_Second", 20),
                    "you cannot do that", "because it is wrong.");
                break;
            case 3:
                Problems.QuoteWording(m, 1, wd);
                Problems.QuoteText(m, 2, "<b>bold</b> text");
                Problems.QuoteStream(m, 3, T("a <tag> & \"quote\""));
                Problems.QuoteNumber(m, 4, 42);
                Problems.QuoteNonterminal(m, 5, tool.Grammar.ScanIndividualPhrase);
                Problems.QuoteNonterminal(m, 6, null);
                Problems.QuoteWideText(m, 7, "wide ☃ text");
                Problems.QuoteWa(m, 8, w.WordAssemblages.FromWording(wd));
                Problems.QuoteWordingTintedRed(m, 9, wd);
                StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Handmade", 30));
                Problems.IssueProblemSegment(m,
                    "In %1, %2 and %3; %4 %5 %6 %7 %8 %9 %0 100%% %Pnew para <i>it</i> " +
                    "<span class=\"x\">sp</span> <font>f</font> <img src=\"y\"> <a href=\"z\">l</a> " +
                    "<B>B</B> <I>I</I> <em>em</em> end   ");
                Problems.IssueProblemSegment(m, "%Lfirst only %Ssubsequent only %Aany%");
                Problems.IssueProblemEnd(m);
                Problems.QuoteWording(m, 1, wd);
                StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Handmade", 31));
                Problems.IssueProblemSegment(m, "%Lfirst only %Ssubsequent only %Aany, %1.");
                Problems.IssueProblemEnd(m);
                break;
            case 4:
                StandardProblems.SentenceInDetailProblem(m, Tree, Sig("PM_Detail", 40),
                    Wordings.FirstWord(wd), "the detail is wrong", "and must be put right.");
                break;
            case 5:
                StandardProblems.SentenceProblemWithNote(m, Tree, Sig("PM_Note", 50),
                    "this sentence is far too long to be read by anybody with a limited amount of patience",
                    "and it goes on, and on, and on: wrapping is needed here, at a width of eighty characters, " +
                    "and with an indentation of one level on the lines which follow the first one.",
                    "A note after a paragraph break, which is also long enough that it has to be wrapped onto a further line.");
                break;
            case 6:
                ProblemSigils.EchoSigils(m, true);
                Problems.QuoteStreamTintedGreen(m, 1, T("green <text>"));
                Problems.QuoteWordingTintedGreen(m, 2, wd);
                Problems.QuoteStreamTintedRed(m, 3, T("red"));
                StandardProblems.HandmadeWarning(m, Tree, Sig("WM_Warning", 60));
                Problems.IssueWarningSegment(m, "Be warned: %1, %2, %3.");
                Problems.IssueWarningEnd(m);
                StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Echoed", 61));
                Problems.IssueProblemSegment(m, "Echoed.");
                Problems.IssueProblemEnd(m);
                ProblemSigils.EchoSigils(m, false);
                break;
            case 7:
                StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Continued", 70));
                Problems.IssueProblemSegment(m, "A problem in several paragraphs.");
                Problems.IssueProblemEnd(m);
                Problems.IssueProblemBegin(m, Tree, "*");
                Problems.IssueProblemSegment(m, "A continuation, %Lwith long form, %Sshort form.");
                Problems.IssueProblemEnd(m);
                Problems.IssueProblemBegin(m, Tree, "**");
                Problems.IssueProblemSegment(m, "Another, with no arrow.");
                Problems.IssueProblemEnd(m);
                Problems.IssueProblemBegin(m, Tree, "***");
                Problems.IssueProblemSegment(m, "A third.");
                Problems.IssueProblemEnd(m);
                Problems.IssueProblemBegin(m, Tree, "****");
                Problems.IssueProblemSegment(m, "A fourth.");
                Problems.IssueProblemEnd(m);
                break;
            case 8:
                StandardProblems.LexicalProblem(m, Tree, Sig("PM_Lexical", 80),
                    "a lexical problem", null, null);
                StandardProblems.LexicalProblem(m, Tree, Sig("PM_Lexical", 81),
                    "a lexical problem", "zzz", "with an explanation of its own");
                StandardProblems.LexicalProblemS(m, Tree, Sig("PM_LexicalS", 82),
                    "another", T("yyy"), null);
                StandardProblems.DefinitionProblem(m, Tree, Sig("PM_Definition", 83),
                    sentences[0], "the definition fails", "and that is that.");
                StandardProblems.AdjectiveProblem(m, Tree, Sig("PM_Adjective", 84),
                    Wordings.FirstWord(wd), Wordings.LastWord(wd), "the adjective fails", "for reasons.");
                StandardProblems.NegativeSentenceProblem(m, Tree, Sig("PM_Negative", 85));
                StandardProblems.NegativeSentenceProblem(m, Tree, Sig("PM_Negative", 86));
                StandardProblems.UnlocatedProblem(m, Tree, Sig("PM_Unlocated", 87),
                    "An unlocated problem, which quotes %%1 as %1.");
                StandardProblems.UnlocatedProblemOnFile(m, Tree, Sig("PM_OnFile", 88),
                    "A problem with the file %1.", Filenames.FromText(T("some/folder/file.txt")));
                break;
        }
    }

    // ------------------------------------------------------------------------

    private void Api(string data)
    {
        m.ProblemsFile = Streams.NewInMemory();
        StandardProblems.StartProblemsReport(m, Filenames.FromText(T("Problems.html")));
        Counts("start");

        SyntaxTree.Traverse(Tree!, Collect);
        P("%d sentences\n", sentences.Count);
        SyntaxTree.Traverse(Tree!, IssueAt);
        Counts("after traverse");

        P("== located\n");
        for (var i = 0; i < sentences.Count; i++)
        {
            s.CurrentSentence = sentences[i];
            Problems.QuoteSource(m, 1, s.CurrentSentence);
            StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Located", 90));
            Problems.IssueProblemSegment(m, "Located at %1.");
            Problems.IssueProblemEnd(m);
            if (i == 4)
            {
                StandardProblems.HandmadeWarning(m, Tree, Sig("WM_Located", 91));
                Problems.IssueWarningSegment(m, "A warning here too.");
                Problems.IssueWarningEnd(m);
            }
        }
        s.CurrentSentence = null;

        P("== unlocated\n");
        StandardProblems.HandmadeProblem(m, null, Sig("PM_NoTree", 100));
        Problems.IssueProblemSegment(m, "No tree, so no location.");
        Problems.IssueProblemEnd(m);

        P("== redirected stream\n");
        var r = Str.New();
        ProblemBuffer.RedirectProblemStream(m, r);
        StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Redirected", 110));
        Problems.IssueProblemSegment(m, "This goes only to the redirected stream.");
        Problems.IssueProblemEnd(m);
        ProblemBuffer.RedirectProblemStream(m, null);
        P("redirected: <%S>\n", r);

        P("== redirected sentence\n");
        ProblemBuffer.RedirectProblemSentence(m, sentences[0], sentences[1], sentences[2]);
        Problems.QuoteSource(m, 1, sentences[0]);
        Problems.QuoteSource(m, 2, sentences[1]);
        Problems.QuoteSourceElidingBegin(m, 3, null);
        Problems.QuoteSource(m, 4, null);
        StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Asserts", 120));
        Problems.IssueProblemSegment(m, "Quoting %1, then %2, then %3 and %4.");
        Problems.IssueProblemEnd(m);
        ProblemBuffer.RedirectProblemSentence(m, null, null, null);

        P("== files\n");
        Problems.ProblemQuoteFile(m, 1, T(data), 7);
        Problems.ProblemQuoteFile(m, 2, T("elsewhere/x.txt"), 12);
        StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Files", 130));
        Problems.IssueProblemSegment(m, "See %1 and %2.");
        Problems.IssueProblemEnd(m);
        f.Html.SetLinkAbbreviationPath(null);
        Problems.ProblemQuoteFile(m, 1, T("elsewhere/x.txt"), 12);
        Problems.QuoteWordingAsSource(m, 2, w.Feeds.FeedText(T("Fed text here")));
        StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Files", 131));
        Problems.IssueProblemSegment(m, "Now without abbreviation: %1, and %2.");
        Problems.IssueProblemEnd(m);
        f.Html.SetLinkAbbreviationPath(Pathnames.FromText(T(data)));

        P("== truncation\n");
        var l = Str.New();
        for (var i = 0; i < 120; i++) f.WriteTo(l, "w%d ", i);
        f.WriteTo(l, "\"");
        for (var i = 0; i < 60; i++) f.WriteTo(l, "abcdefgh");
        f.WriteTo(l, "\"");
        var lw = w.Feeds.FeedText(l);
        Problems.QuoteWording(m, 1, lw);
        Problems.QuoteWording(m, 2, Wordings.LastWord(lw));
        StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Long", 140));
        Problems.IssueProblemSegment(m, "Long: %1. Long word: %2.");
        Problems.IssueProblemEnd(m);
        var e = Str.New();
        Problems.ExpandTextWithinReason(m, e, lw);
        P("within reason: %d characters\n", Str.Len(e));

        P("== from stream\n");
        StandardProblems.HandmadeProblem(m, Tree, Sig("PM_Stream", 150));
        Problems.IssueProblemSegmentFromStream(m, T("Text with %1 and <b>tags</b>, unexpanded."));
        Problems.IssueProblemEnd(m);

        P("== annotations\n");
        foreach (var sentence in sentences) f.Log("$P\n", sentence);

        Counts("end");
        ProblemBuffer.WriteReports(m, false);
        ProblemBuffer.WriteReports(m, false);

        P("== banner\n");
        f.Writers.RegisterWriter('B', (stream, _, d) => f.WriteTo(stream, "BUILD(%d)", d));
        StandardProblems.IssueProblemsBanner(m, f.StdOut, "Succeeded");
        StandardProblems.IssueProblemsBanner(m, f.StdOut, "Failed");

        P("== problems file\n%S== end\n", m.ProblemsFile);
    }

    private void Failure(string mode)
    {
        switch (mode)
        {
            case "fatal":
                Problems.Fatal(m, "A fatal problem.");
                break;
            case "fatalfile":
                Problems.FatalOnFile(m, "A fatal problem with a file.", Filenames.FromText(T("bad/file.txt")));
                break;
            case "internal":
                StandardProblems.InternalErrorFn(m, Tree, "something broke", "probe.w", 200);
                break;
            case "internal2":
                s.CurrentSentence = sentences[4];
                StandardProblems.InternalErrorFn(m, Tree, "something broke", "probe.w", 201);
                break;
            case "nodal":
                s.CurrentSentence = sentences[1];
                StandardProblems.NodalCheck(m, Tree, sentences[1], NodeType.HeadingNt, "probe.w", 202);
                break;
            case "nodalnull":
                StandardProblems.NodalCheck(m, Tree, null, NodeType.HeadingNt, "probe.w", 203);
                break;
            case "onnodetype":
                StandardProblems.InternalErrorOnNodeTypeFn(m, Tree, sentences[2], "probe.w", 204);
                break;
            case "ssubtree":
                StandardProblems.SSubtreeErrorSetPosition(m, Tree, sentences[3]);
                StandardProblems.SSubtreeError(m, Tree, "bad subtree");
                break;
            case "limit":
                StandardProblems.LimitProblem(m, Tree, Sig("PM_Limit", 210), "widgets", 17);
                break;
            case "memory":
                StandardProblems.MemoryAllocationProblem(m, Tree, Sig("PM_Memory", 211), "widgets");
                break;
            case "require":
                ProblemSigils.Require(m, T("PM_Missing"));
                StandardProblems.LimitProblem(m, Tree, Sig("PM_Limit", 212), "gadgets", 3);
                break;
            case "requirefound":
                ProblemSigils.Require(m, T("PM_Limit"));
                StandardProblems.LimitProblem(m, Tree, Sig("PM_Limit", 213), "gadgets", 3);
                break;
        }
        P("not exited\n");
    }
}
