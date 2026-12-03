// Ported from Inform 7: services/syntax-test/Chapter 1/Program Control.w and Unit Tests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Syntax.Tests;

/// <summary>
/// Upstream's <c>syntax-test</c> tool, whose <c>-test-tree</c> and <c>-test-dialogue</c>
/// both read a file, break it into sentences and log the syntax tree.
/// </summary>
internal sealed class SyntaxTestTool
{
    private SyntaxTestTool(FoundationModule f, WordsModule w, SyntaxModule s)
    {
        F = f;
        W = w;
        S = s;
    }

    public FoundationModule F { get; }

    public WordsModule W { get; }

    public SyntaxModule S { get; }

    /// <summary>Starts the modules as upstream's <c>main</c> does, writing standard output and error to <paramref name="output"/>.</summary>
    public static SyntaxTestTool Start(TextStream output)
    {
        var f = new FoundationModule(output, output, new ToolIdentity("syntax-test", "syntax-test", "", "", ""));
        var syntaxNts = new SyntaxNonterminals();
        var grammar = new SyntaxTestGrammar();
        var w = new WordsModule(f, syntaxNts.Register, grammar.Register);
        var s = new SyntaxModule(w, syntaxNts);
        return new SyntaxTestTool(f, w, s);
    }

    /// <summary>Upstream's <c>Main::load</c>, given the grammar file to read.</summary>
    public void Load(string syntaxPreform) => W.LoadPreform.Load(Filenames.FromText(Str.Literal(syntaxPreform)), null);

    /// <summary>Upstream's <c>Unit::test_tree</c>.</summary>
    public void TestTree(string arg)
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
        var tree = SyntaxTree.New(S);
        F.Print("Read %d words\n", Wordings.Length(wd));
        Sentences.Break(tree, wd);

        var saveDL = F.DebugLog;
        F.DebugLog = F.StdOut;
        Streams.EnableDebugging(F.DebugLog);
        Node.LogTree(S, F.DebugLog, tree.RootNode);
        F.DebugLog = saveDL;
    }
}

/// <summary>
/// The minimal grammar of <c>syntax-test</c>'s Unit Tests section: only
/// <c>&lt;dividing-sentence&gt;</c> can ever match, since the others match any text
/// but then fail.
/// </summary>
internal sealed class SyntaxTestGrammar
{
    public void Register(Nonterminals nts)
    {
        nts.RegisterNonterminal("<dividing-sentence>", DividingSentenceC);
        nts.RegisterNonterminal("<structural-sentence>", FailC);
        nts.RegisterNonterminal("<language-modifying-sentence>", FailC);
        nts.RegisterNonterminal("<comma-divisible-sentence>", FailC);
    }

    private static int DividingSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 2; break;
            case 2: x = 3; break;
            case 3: x = 4; break;
            case 4: x = 6; break;
            case 5: x = 6; break;
            case 6: x = 5; break;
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
}
