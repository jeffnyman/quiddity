// Ported from Inform 7: services/problems-test/Chapter 1/Program Control.w and Unit Tests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Problems.Tests;

/// <summary>
/// Upstream's <c>problems-test</c> tool, whose <c>-test-problems</c> reads a file, breaks
/// it into sentences, and issues a problem for each sentence which mentions a banana.
/// </summary>
internal sealed class ProblemsTestTool
{
    private ProblemsTestTool(FoundationModule f, WordsModule w, SyntaxModule s, ProblemsModule p, ProblemsTestGrammar g)
    {
        F = f;
        W = w;
        S = s;
        P = p;
        Grammar = g;
        g.Tool = this;
    }

    public FoundationModule F { get; }

    public WordsModule W { get; }

    public SyntaxModule S { get; }

    public ProblemsModule P { get; }

    public ProblemsTestGrammar Grammar { get; }

    /// <summary>Upstream's <c>syntax_tree</c>.</summary>
    public ParseNodeTree? SyntaxTree { get; set; }

    /// <summary>Starts the modules as upstream's <c>main</c> does.</summary>
    public static ProblemsTestTool Start(TextStream stdOut, TextStream stdErr)
    {
        var f = new FoundationModule(stdOut, stdErr, new ToolIdentity("problems-test", "problems-test", "", "", ""));
        var syntaxNts = new SyntaxNonterminals();
        var grammar = new ProblemsTestGrammar();
        var w = new WordsModule(f, syntaxNts.Register, grammar.Register);
        var s = new SyntaxModule(w, syntaxNts, new SyntaxSetup { NoDefinedAnnotValues = 8 });
        var p = new ProblemsModule(w, s);
        return new ProblemsTestTool(f, w, s, p, grammar);
    }

    /// <summary>Upstream's <c>Main::load</c>, given the grammar file to read.</summary>
    public void Load(string syntaxPreform) => W.LoadPreform.Load(Filenames.FromText(Str.Literal(syntaxPreform)), null);

    /// <summary>Upstream's <c>Unit::test_problems</c>.</summary>
    public void TestProblems(string arg)
    {
        var file = Filenames.FromText(Str.Literal(arg));
        var fd = W.Feeds.Begin();
        var sf = W.TextFromFiles.FeedIntoLexer(file, null);
        var wd = W.Feeds.End(fd);
        if (sf is null)
        {
            F.Print("File has failed to open\n");
            return;
        }
        SyntaxTree = Syntax.SyntaxTree.New(S);
        F.Print("Read %d words\n", Wordings.Length(wd));
        Sentences.Break(SyntaxTree, wd);

        Syntax.SyntaxTree.Traverse(SyntaxTree, ScanTree);
    }

    private void ScanTree(ParseNode p)
    {
        if (Node.GetType(p) == NodeType.SentenceNt)
        {
            var wd = Node.GetText(p);
            W.Preform.ParseNtAgainstWordRange(Grammar.ScanIndividualPhrase, wd);
        }
    }
}

/// <summary>
/// The grammar of <c>problems-test</c>'s Unit Tests section: only
/// <c>&lt;dividing-sentence&gt;</c> of the sentence-breaking nonterminals can ever
/// match, and <c>&lt;scan-individual-phrase&gt;</c> finds the bananas.
/// </summary>
internal sealed class ProblemsTestGrammar
{
    public ProblemsTestTool Tool { get; set; } = null!;

    public Nonterminal ScanIndividualPhrase { get; private set; } = null!;

    public void Register(Nonterminals nts)
    {
        nts.RegisterNonterminal("<dividing-sentence>", DividingSentenceC);
        nts.RegisterNonterminal("<structural-sentence>", FailC);
        nts.RegisterNonterminal("<language-modifying-sentence>", FailC);
        nts.RegisterNonterminal("<comma-divisible-sentence>", FailC);
        ScanIndividualPhrase = nts.RegisterNonterminal("<scan-individual-phrase>", ScanIndividualPhraseC);
    }

    private static int DividingSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 2; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int FailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        if (r[0] == 0) return Preform.FailNonterminal;
        x = r[0];
        return 1;
    }

    private int ScanIndividualPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        if (r[0] == 0)
        {
            // Issue PM_UnexpectedFruit problem.
            var m = Tool.P;
            Problems.QuoteWording(m, 1, wd);
            StandardProblems.HandmadeProblem(m, Tool.SyntaxTree,
                new Sigil("PM_UnexpectedFruit", "services/problems-test/Chapter 1/Unit Tests.w", 34));
            Problems.IssueProblemSegment(m,
                "The sentence '%1' contained an unexpected fruit item, and now supper " +
                "will be ruined.");
            Problems.IssueProblemEnd(m);
        }
        else
        {
            x = r[0];
        }
        return 1;
    }
}
