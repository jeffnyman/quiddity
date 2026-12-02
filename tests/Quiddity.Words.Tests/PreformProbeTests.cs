using System.Text;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Words.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/preform-probe.c</c>, which loads
/// crafted Preform grammar (<c>Data/preform</c>) into the reference build of
/// <c>inter</c>, then dumps the optimiser's results and parses many texts, with
/// tracing, errors, tries and a second natural language; and which also loads the
/// whole of <c>inform7</c>'s grammar and dumps the optimiser's results for it. The
/// transcripts (standard output, standard error and the debugging log together) must
/// be identical.
/// </summary>
public sealed class PreformProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Words.Tests", "Data");

    private readonly FoundationModule f;
    private readonly TextStream o;
    private WordsModule w = null!;

    private Nonterminal pCommand = null!;
    private Nonterminal pStopper = null!;

    /// <summary>A natural language, as the probe's <c>probe_language</c>.</summary>
    private sealed record ProbeLanguage(string Name);

    private static readonly ProbeLanguage LanguageB = new("Bish");

    public PreformProbeTests()
    {
        o = Streams.NewInMemory();
        // The probe runs in the inter build, whose words module has no callbacks installed.
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", ""));
    }

    private void Start(bool withProbeNonterminals)
    {
        w = new WordsModule(f, nts =>
        {
            // The inter build also registers the html module's two nonterminals.
            nts.RegisterNonterminal("<documentation-symbol-tail>", BasicNonterminals.PassProductionNumber);
            nts.RegisterNonterminal("<documentation-symbol>", BasicNonterminals.PassProductionNumber);
        });
        // The probe is linked with time() fixed at 0, so that traces show no time passing.
        w.Preform.Clock = static () => 0;
        f.DebugLog = o;
        f.Writers.RegisterWriter('J', (stream, fs, data) =>
        {
            if (data is ProbeLanguage l) f.WriteTo(stream, "%s", l.Name);
            else f.WriteTo(stream, "(any)");
        });
        if (withProbeNonterminals) RegisterProbeNonterminals();
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        Start(true);
        var dir = Path.Combine(DataDirectory, "preform").Replace('\\', '/');
        Grammar(dir);
        Parsing();
        Tracing();
        Utilities();
        Errors();
        Languages(dir);
        Compare("preform-oracle.txt");
    }

    [Fact]
    public void InformGrammarMatchesOracleTranscript()
    {
        Start(false);
        P("== full\n");
        var file = Path.Combine(GoldenMaster.RepositoryRoot, "upstream", "src", "inform7", "Syntax.preform").Replace('\\', '/');
        var n = w.LoadPreform.Load(Filenames.FromText(Str.Literal(file)), null);
        P("declarations: %d\n", n);
        DumpAll(true);
        Compare("preform-inform7-oracle.txt");
    }

    private void Compare(string oracle)
    {
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, oracle)));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o));
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i], $"line {i + 1}:\nexpected <{expectedLines[i]}>\nactual   <{actualLines[i]}>");
        Assert.Equal(expected, actual);
    }

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private Nonterminal NT(string name) => w.Nonterminals.Find(w.Vocabulary.EntryForText(name));

    private Wording Feed(string text) => w.Feeds.FeedCString(text);

    // ------------------------------------------------------------------------

    private int PCommandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0:
                x = 1000 + r[1];
                P("[seek <%W>]", fw[1]);
                break;
            case 1:
                if (Wordings.Length(fw[1]) % 2 == 1)
                {
                    P("[maybe odd]");
                    return 0;
                }
                x = 2000;
                break;
            case 2:
                x = 3000;
                P("[call <%W> by <%W>]", fw[1], fw[2]);
                break;
            case 3:
                x = r[1] * 10 + r[2];
                xp = rp[1];
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }

    private int PStopperC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0:
                P("[halt]");
                return Preform.FailNonterminal + 2;
            case 1:
                x = 7;
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }

    private int PGreedyR(Wording wd, ref int x, ref object? xp)
    {
        var n = 0;
        foreach (var i in wd.WordNumbers())
        {
            if (w.Word.CompareByStrcmp(i, "yum")) n++;
            else break;
        }
        if (w.Preform.PreformBacktrack is int previous) n = previous - 1;
        P("[greedy %d]", n);
        if (n <= 0) return 0;
        xp = n;
        x = n;
        var last = Wordings.FirstWn(wd) + n - 1;
        if (n >= 2) return -last;
        return last;
    }

    private int PPairR(Wording wd, ref int x, ref object? xp)
    {
        var w1 = Wordings.FirstWn(wd);
        if (w.Lexer.Word(w1) == w.Lexer.Word(w1 + 1))
        {
            x = w1;
            return 1;
        }
        return 0;
    }

    private void RegisterProbeNonterminals()
    {
        pCommand = NT("<p-command>");
        pCommand.CompositorFn = PCommandC;
        pStopper = NT("<p-stopper>");
        pStopper.CompositorFn = PStopperC;
        var pGreedy = NT("<p-greedy>");
        pGreedy.Opt.NtExtremes = LengthExtremes.New(1, LengthExtremes.InfiniteWordCount);
        pGreedy.InternalDefinition = PGreedyR;
        pGreedy.MarkedInternal = true;
        pGreedy.Voracious = true;
        var pPair = NT("<p-pair>");
        pPair.Opt.NtExtremes = LengthExtremes.New(2, 2);
        pPair.InternalDefinition = PPairR;
        pPair.MarkedInternal = true;
        pPair.Voracious = false;
    }

    // ------------------------------------------------------------------------

    private void DumpAll(bool detailed)
    {
        foreach (var nt in w.Nonterminals.All)
        {
            w.Instrumentation.LogNt(nt, detailed);
            f.Log("\n");
        }
    }

    private void DumpWord(string s)
    {
        var ve = w.Vocabulary.EntryForText(s);
        P("word %V: flags=%08x val=%d nti=%08x\n", ve, ve.Flags, ve.LiteralNumberValue, Vocabulary.GetNti(ve));
    }

    private void Grammar(string dir)
    {
        P("== grammar\n");
        Nonterminals.MakeNumbering(NT("<p-number>"));
        Nonterminals.FlagWordsWith(NT("<p-colour>"), 0x00010000);
        Nti.GiveNtReservedIncidenceBit(NT("<p-number>"), Nti.CardinalResNtBit);
        var n = w.LoadPreform.Load(Filenames.FromText(Str.Literal(dir + "/probe.preform")), null);
        P("declarations: %d\n", n);
        DumpAll(true);
        string[] words = ["red", "green", "vert", "sky", "navy", "box", "one", "two", "three",
            "un", "the", "put", "in", "into", "yum", "<p-colour>", "...", "::=", "k", "l"];
        foreach (var word in words) DumpWord(word);
    }

    // ------------------------------------------------------------------------

    private void TryParse(Nonterminal nt, Wording wd)
    {
        var r = -1;
        object? rp = null;
        var q = w.Preform.ParseNtAgainstWordRange(nt, wd, ref r, ref rp);
        P("%V <%W>: q=%d r=%d rp=%s mrr=%d", nt.NonterminalId, wd, q, r, rp is not null ? "set" : "-",
            w.Nonterminals.MostRecentResult);
        for (var i = 1; i < Nonterminal.MaxRangesPerProduction; i++) P(" rw%d=<%W>", i, nt.GetRW(i));
        P("\n");
    }

    private static readonly string[] Inputs = [
        "red", "vert", "sky blue", "navy", "Navy", "pale pink", "pale", "box", "the the box",
        "red box", "sky blue box", "box of red balls", "box of pale blue green balls",
        "put the box in the bag", "put box into bag", "put in bag", "take the ball", "take a ball",
        "drop now", "drop it now", "42 fish", "two fish", "say \"hello\"", "whisper \"hi [x]\"",
        "shout \"hi [x]\"", "whisper \"plain\"", "box is red", "the box is pale green",
        "( a ( b ) c )", "( a ) b )", "( a", "go to big house", "go to house",
        "red thing called fred", "pale x y thing called the big one", "a b wait c d", "wait",
        "count two", "count four", "not red here", "not box here", "not here",
        "shout Bob", "shout bob", "gobble yum yum yum", "gobble yum", "gobble nope",
        "feast yum yum yum done", "feast yum done", "munch yum yum yum x", "munch yum x", "pair x x end", "pair x y end",
        "list a , b", "list a b", "bal ( x ) y", "bal ( x", "empty \"\"", "empty \"x\"",
        "name <p-colour>", "name <nothing>", "third-labelled", "deep-labelled",
        "<p-colour> literal", "from a via b via c until d until e", "from a via b", "optional",
        "maybe optional", "x y optional", "ending", "anything at all ending", "zzz qqq",
        "seek a b halt", "seek a stop x", "seek a halt b c stop d", "maybe a", "maybe a b",
        "call x y by z", "box and ball", "red box and the ball",
        "put a b c d e f g h i j in k", "q r s t u v w x y z a b"];

    private void Parsing()
    {
        P("== parsing\n");
        Nonterminal[] nts = [NT("<p-sentence>"), NT("<p-command>"), NT("<p-noun>"), NT("<p-colour>"), NT("<p-opt>")];
        foreach (var input in Inputs)
        {
            var wd = Feed(input);
            foreach (var nt in nts) TryParse(nt, wd);
        }
        var w2 = Feed("x\n\nstart the game");
        P("fed %d words\n", Wordings.Length(w2));
        TryParse(NT("<p-sentence>"), Wordings.From(w2, Wordings.FirstWn(w2) + 2));
        TryParse(NT("<p-sentence>"), Wordings.From(w2, Wordings.FirstWn(w2) + 1));
        TryParse(NT("<p-opt>"), Wordings.EmptyWording);
        TryParse(NT("<p-sentence>"), Wordings.EmptyWording);
        TryParse(NT("<any-integer>"), Feed("17"));
        TryParse(NT("<any-integer>"), Feed("three"));
        // <preform-nonterminal> leaves its integer result unset, so only its pointer is shown.
        var r = -1;
        object? rp = null;
        var q = w.Preform.ParseNtAgainstWordRange(NT("<preform-nonterminal>"), Feed("<p-noun>"), ref r, ref rp);
        P("<preform-nonterminal>: q=%d rp=%V\n", q, ((Nonterminal)rp!).NonterminalId);
        w.Nonterminals.MostRecentResult = 0;
    }

    private void Tracing()
    {
        P("== tracing\n");
        Instrumentation.Watch(NT("<p-sentence>"), true);
        Instrumentation.Watch(NT("<p-command>"), true);
        Instrumentation.Watch(NT("<p-greedy>"), true);
        string[] traced = ["put the box in the bag", "seek a b halt c stop d",
            "feast yum yum yum done", "munch yum yum yum x", "a b wait c d", "zzz", "go to house", "red thing called fred",
            "box and ball", "maybe a"];
        foreach (var t in traced)
        {
            var wd = Feed(t);
            TryParse(NT("<p-sentence>"), wd);
            TryParse(NT("<p-command>"), wd);
        }
        Instrumentation.Watch(NT("<p-sentence>"), false);
        Instrumentation.Watch(NT("<p-command>"), false);
        Instrumentation.Watch(NT("<p-greedy>"), false);
    }

    // ------------------------------------------------------------------------

    private void Utilities()
    {
        P("== utilities\n");
        var col = NT("<p-colour>");
        for (var p = 0; p < 6; p++)
        {
            var wa = PreformUtilities.WordingOf(col, p);
            P("wording %d: <%A>\n", p, wa);
            wa = PreformUtilities.Merge(col, p, WordAssemblages.Lit1(w.Vocabulary.EntryForText("rose")));
            P("merge %d: <%A>\n", p, wa);
            var ve = PreformUtilities.Word(col, p);
            if (ve is not null) P("word %d: %V\n", p, ve);
            else P("word %d: none\n", p);
        }
        string[] numbers = ["one", "two", "three", "four"];
        foreach (var number in numbers)
            P("corresponding %s: %V\n", number,
                PreformUtilities.FindCorrespondingWord(w.Vocabulary.EntryForText(number), NT("<p-number>"), NT("<p-number-fr>")));
        var ave = w.PreformUtilities.DefineTrie(NT("<p-trie>"), Tries.TrieStart, null);
        string[] words = ["pony", "cats", "ox", "box", "children", "childish", "sky", "fish"];
        foreach (var word in words)
        {
            var t = Str.New();
            f.WriteTo(t, "%s", word);
            var result = Tries.SearchAvinue(ave, t);
            if (result is not null) P("trie %s: %w\n", word, result);
            else P("trie %s: none\n", word);
        }
        P("same avinue: %d\n", w.PreformUtilities.DefineTrie(NT("<p-trie>"), Tries.TrieStart, null) == ave);
        w.PreformUtilities.DefineTrie(NT("<p-trie-bad>"), Tries.TrieEnd, null);
    }

    // ------------------------------------------------------------------------

    private void Errors()
    {
        P("== errors\n");
        string[] bad = [
            "<e1> ::=\n a\n\n<e1> internal\n",
            "<e2> internal\n\n<e2> ::= b\n",
            "garbage words here\n",
            "<e3> ::= {...} ?7 x\n",
            "<e4> ::= <p-noun> ?12 x\n",
            "<e5> ::= <a> <a> <a> <a> <a> <a> <a> <a> <a> <a> <a>\n",
            "<e6> ::= a b c d e f g h i j k l m n o p q r s t u v w x y z aa bb cc dd ee ff gg hh\n",
            "language French\n<e7> ::= bonjour\n",
            "<e8> ::= ... a ... b ... c ### d ### e\n",
            "<e9> ::= {} x | {a b} ?0 y | x {a} ?4 | /b/ y | \\^ z | ^ _ <p-noun> | /qq/ w\n"];
        for (var i = 0; i < bad.Length; i++)
        {
            P("-- grammar %d\n", i);
            var t = Str.New();
            f.WriteTo(t, "%s", bad[i]);
            var n = w.LoadPreform.ParseText(t);
            P("declarations: %d\n", n);
        }
        w.Instrumentation.LogNt(NT("<e9>"), true);
        var e8 = NT("<e8>");
        w.PreformUtilities.Error(WordAssemblages.Lit1(w.Vocabulary.EntryForText("go")),
            e8, e8.ProductionLists[0].Productions[0], "a made-up problem");
        w.PreformUtilities.Error(WordAssemblages.Lit0(), null, null, "another");
        w.Nti.EveryWordInMatchMustHaveMyNtiBit(NT("<p-colour>"));
        w.Nti.FirstWordInMatchMustHaveMyNtiBit(NT("<p-colour>"));
        w.Nti.OneWordInMatchMustHaveMyNtiBit(NT("<p-noun>"));
        w.Nti.EveryWordInMatchMustHaveMyNtiBitOrThisOne(NT("<p-noun>"), 2);
        w.Instrumentation.LogNt(NT("<p-colour>"), false);
        w.Instrumentation.LogNt(NT("<p-noun>"), false);
        var wd = Feed("red green box");
        P("disjunction %08x conjunction %08x\n", w.Nti.GetRangeDisjunction(wd), w.Nti.GetRangeConjunction(wd));
        P("test %d %d\n", w.Nti.TestWord(Wordings.FirstWn(wd), NT("<p-colour>")),
            w.Nti.TestWord(Wordings.FirstWn(wd), NT("<p-number>")));
    }

    // ------------------------------------------------------------------------

    private void Languages(string dir)
    {
        P("== languages\n");
        var n = w.LoadPreform.Load(Filenames.FromText(Str.Literal(dir + "/probe-b.preform")), LanguageB);
        P("declarations: %d\n", n);
        string[] texts = ["rouge", "red", "bleu ciel", "pale x", "box", "bonjour monde"];
        foreach (var text in texts)
        {
            var wd = Feed(text);
            TryParse(NT("<p-colour>"), wd);
            TryParse(NT("<p-noun>"), wd);
            TryParse(NT("<p-only-b>"), wd);
        }
        w.LoadPreform.PrimaryPreformLanguage = null;
        foreach (var text in texts) TryParse(NT("<p-colour>"), Feed(text));
        P("== log\n");
        w.Instrumentation.Log();
    }
}
