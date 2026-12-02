using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// Tries and avinues, finite state machines, textual tables and the preprocessor,
/// compared with the transcript of the same calls made to upstream's foundation in
/// the oracle build (<c>Data/chapter4-probe.c</c>, output in <c>Data/chapter4-oracle.txt</c>).
/// Each test reproduces one section of the probe.
/// </summary>
public sealed class Chapter4Tests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Foundation.Tests", "Data");

    private static readonly Dictionary<string, string> Sections = ReadSections();

    private static Dictionary<string, string> ReadSections()
    {
        var text = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "chapter4-oracle.txt")));
        var sections = new Dictionary<string, string>();
        string? heading = null;
        var body = new StringBuilder();
        foreach (var line in text.Split('\n')[..^1])
        {
            if (line.StartsWith("== ", StringComparison.Ordinal))
            {
                if (heading is not null) sections[heading] = body.ToString();
                heading = line[3..];
                body.Clear();
            }
            body.Append(line).Append('\n');
        }
        if (heading is not null) sections[heading] = body.ToString();
        return sections;
    }

    private readonly TextStream output = Streams.NewInMemory();
    private readonly FoundationModule f;

    public Chapter4Tests() => f = new FoundationModule(output, output);

    private string Transcript => Encoding.UTF8.GetString(Streams.AsUtf8String(output));

    /// <summary>
    /// The probe makes its texts with <c>%s</c> from C strings, so each byte of a
    /// UTF-8 sequence becomes a character; the C# strings here are written that way.
    /// </summary>
    private static TextStream T(string s) => Str.NewFromWideString(s);

    // ------------------------------------------------------------------------
    // Tries

    private void Search(MatchAvinue a, string word)
    {
        var result = Tries.SearchAvinue(a, T(word));
        if (result is not null) f.WriteTo(f.StdOut, "search '%w' -> '%w'\n", word, result);
        else f.WriteTo(f.StdOut, "search '%w' -> none\n", word);
    }

    [Fact]
    public void TriesAndAvinues()
    {
        f.WriteTo(f.StdOut, "== tries\n");
        var plural = Tries.NewAvinue(Tries.TrieEnd);
        Tries.AddToAvinue(plural, T("*ch"), "0es");
        Tries.AddToAvinue(plural, T("*sh"), "0es");
        Tries.AddToAvinue(plural, T("*ss"), "0es");
        Tries.AddToAvinue(plural, T("*<aeiou>y"), "0s");
        Tries.AddToAvinue(plural, T("*y"), "1ies");
        Tries.AddToAvinue(plural, T("*<!aeiou>o"), "0es");
        Tries.AddToAvinue(plural, T("ox"), "0en");
        Tries.AddToAvinue(plural, T("*Fe"), "2ves");
        Tries.AddToAvinue(plural, T("*ch"), "duplicate");
        Tries.AddToAvinue(plural, T("*"), "0s");
        Tries.AddToAvinue(plural, T("cafÃ©"), "éx");
        string[] words = ["church", "box", "boy", "lady", "ox", "OX", "fox", "dish", "pass", "cat",
            "potato", "zoo", "knife", "", "big dog", "dog house", "y", "cafÃ©", "CAFÃ\u0089"];
        foreach (var w in words) Search(plural, w);

        var article = Tries.NewAvinue(Tries.TrieStart);
        Tries.AddToAvinue(article, T("hour*"), "an");
        Tries.AddToAvinue(article, T("eu*"), "a");
        Tries.AddToAvinue(article, T("un<!i>*"), "an");
        Tries.AddToAvinue(article, T("uni*"), "a");
        Tries.AddToAvinue(article, T("<aeiou>*"), "an");
        Tries.AddToAvinue(article, T("x"), "an");
        string[] words2 = ["apple", "hour", "hours", "Unicorn", "unhappy", "euro", "banana", "x", "xylophone",
            "egg nog", "u", ""];
        foreach (var w in words2) Search(article, w);

        var chain = Tries.DuplicateAvinue(article)!;
        chain.Next = Tries.NewAvinue(Tries.TrieEnd);
        Tries.AddToAvinue(chain.Next, T("*ing"), "gerund");
        Tries.AddToAvinue(chain.Next, T("*<0123456789>"), "digit");
        Tries.AddToAvinue(chain.Next, T("*<abc!>"), "notabc");
        string[] words3 = ["running", "apple", "track9", "sing", "pqr", "ab", "b"];
        foreach (var w in words3) Search(chain, w);

        Tries.LogAvinue(f, f.StdOut, plural);
        Tries.LogAvinue(f, f.StdOut, chain);

        Assert.Equal(Sections["tries"], Transcript);
    }

    [Fact]
    public void AvinueLoggerIsRegistered()
    {
        var a = Tries.NewAvinue(Tries.TrieStart);
        Tries.AddToAvinue(a, T("ab"), "x");
        var log = Streams.NewInMemory();
        Streams.EnableDebugging(log);
        f.WriteTo(log, "$a", a);
        Assert.Equal("Avinue:\n    Trie 1:\n        Start\n            a\n                b\n                    00\n                        Stop --> x\n",
            log.ToString());
    }

    // ------------------------------------------------------------------------
    // Finite state machines

    [Fact]
    public void FiniteStateMachines()
    {
        f.WriteTo(f.StdOut, "== fsm\n");
        var code = FSM.NewState(f, T("code"));
        var m = FSM.NewMachine(code);
        var str = FSM.NewState(f, T("string"));
        FSM.AddTransitionSpellingOut(f, code, T("\""), str);
        FSM.AddTransitionSpellingOut(f, str, T("\""), code);
        var esc = FSM.NewStateFrom(f, str);
        FSM.AddTransitionSpellingOut(f, str, T("\\"), esc);
        FSM.AddTransition(esc, 0, str);
        var com = FSM.NewState(f, T("comment"));
        FSM.AddTransitionSpellingOutWithEvents(f, code, T("/*"), com, 20, 10);
        FSM.AddTransitionSpellingOutWithEvents(f, com, T("*/"), code, FSM.NoFsmEvent, 11);
        var lc = FSM.NewState(f, T("linecomment"));
        FSM.AddTransitionSpellingOutWithEventsAndParameter(f, code, T("//"), lc, FSM.NoFsmEvent, 12, T("param"));
        FSM.AddTransitionWithEvent(lc, '\n', code, 13);
        FSM.AddEntryTransitionWithEvent(lc, 0, lc, 15);
        var ws = FSM.NewState(f, null);
        FSM.AddEntryTransition(code, '\n', ws);
        FSM.AddTransition(ws, ' ', ws);
        FSM.AddTransition(ws, '\t', ws);
        FSM.AddTransitionWithEvent(ws, 0, code, FSM.AgainFsmEvent);
        FSM.AddGeneralTransition(code, '#', code, 14, true, null, 1);
        FSM.AddTransition(code, '#', code);
        FSM.AddTransitionWithEvent(code, '#', code, 16);
        var loose = FSM.NewState(f, T("<<>>"));
        FSM.AddTransitionSpellingOutWithEvents(f, code, T("<<<"), loose, 21, 17);
        FSM.AddTransition(loose, 0, code);

        FSM.WriteFsm(f, f.StdOut, m);

        const string text = "#x = \"a\\\"b\" /* c */ y // d\n  z#\n#q/x<<y<<<z\n";
        for (var pass = 0; pass < 2; pass++)
        {
            FSM.ResetMachine(m);
            foreach (var ch in text)
            {
                var len = -1;
                var ev = pass == 0 ? FSM.CycleMachine(m, ch, ref len) : FSM.CycleMachine(m, ch);
                f.WriteTo(f.StdOut, "%d: %d %d %d ", (int)ch, ev, len, m.CyclesAtCurrentState);
                FSM.WriteState(f, f.StdOut, m.CurrentState);
                f.WriteTo(f.StdOut, " ");
                FSM.WriteState(f, f.StdOut, FSM.LastNonintermediateState(m));
                if (ev == 12) f.WriteTo(f.StdOut, " %S", (TextStream?)FSM.GetLastParameter(m));
                f.WriteTo(f.StdOut, "\n");
            }
        }

        Assert.Equal(Sections["fsm"], Transcript);
    }

    [Fact]
    public void FsmStatesBelongToOneMachine()
    {
        var a = FSM.NewState(f, T("a"));
        FSM.NewMachine(a);
        var b = FSM.NewState(f, T("b"));
        FSM.NewMachine(b);
        Assert.Throws<InternalErrorException>(() => FSM.AddTransition(a, 'x', b));
        var loose1 = FSM.NewState(f, T("l1"));
        var loose2 = FSM.NewState(f, T("l2"));
        Assert.Throws<InternalErrorException>(() => FSM.AddTransition(loose1, 'x', loose2));
    }

    // ------------------------------------------------------------------------
    // Textual tables

    private static void Row(TextualTable t, params string[] cells)
    {
        foreach (var c in cells) Writers.WriteLiteral(TextualTables.NextCell(t), c);
    }

    [Fact]
    public void TextualTablesTabulate()
    {
        f.WriteTo(f.StdOut, "== tables\n");
        var tt = TextualTables.NewTable();
        Row(tt, "name", "kind", "size");
        TextualTables.BeginRow(tt); Row(tt, "beta", "Dir", "10");
        TextualTables.BeginRow(tt); Row(tt, "Alpha", "file", "2");
        TextualTables.BeginRow(tt); Row(tt, "gamma", "file");
        TextualTables.BeginRow(tt); Row(tt, "delta", "", "3", "extra");
        TextualTables.BeginRow(tt); Row(tt, "alpha", "dir", "1");
        TextualTables.BeginFooterRow(tt); Row(tt, "total", "--", "16");
        for (var on = -1; on < 6; on++)
        {
            f.WriteTo(f.StdOut, "-- sorted on %d\n", on);
            TextualTables.TabulateSorted(f, f.StdOut, tt, on);
        }
        var t2 = TextualTables.NewTable();
        Row(t2, "a", "bb");
        TextualTables.BeginRow(t2); Row(t2, "ccc", "d");
        TextualTables.BeginRow(t2); Row(t2, "BB", "e");
        TextualTables.BeginRow(t2); Row(t2, "bb", "f");
        TextualTables.Tabulate(f, f.StdOut, t2);
        TextualTables.TabulateSorted(f, f.StdOut, t2, 0);
        var t3 = TextualTables.NewTable();
        TextualTables.Tabulate(f, f.StdOut, t3);
        Row(t3, "only");
        TextualTables.BeginFooterRow(t3); Row(t3, "foot");
        TextualTables.BeginRow(t3); Row(t3, "after footer");
        TextualTables.Tabulate(f, f.StdOut, t3);
        TextualTables.TabulateSorted(f, f.StdOut, t3, 0);

        Assert.Equal(Sections["tables"], Transcript);
    }

    // ------------------------------------------------------------------------
    // Preprocessor

    private void GreetExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] pv,
        PreprocessorLoop? loop, TextFilePosition? tfp) =>
        f.WriteTo(pps.Dest, "Hello, %S!", pv[0]);

    [Theory]
    [InlineData("basics.txt", '#')]
    [InlineData("define.txt", '#')]
    [InlineData("loops.txt", '#')]
    [InlineData("errors.txt", '#')]
    [InlineData("hash.txt", '/')]
    public void PreprocessorRuns(string leaf, char comment)
    {
        f.WriteTo(f.StdOut, "== preprocess %w\n", leaf);
        var l = new List<PreprocessorMacro>();
        Preprocessor.NewMacro(f, l, T("greet"), T("who: WHO"), GreetExpander, null);
        var mm = Preprocessor.NewMacro(f, l, T("spaced"), T("?who: WHO"), GreetExpander, null);
        Preprocessor.DoNotSuppressWhitespace(mm);
        var file = Filenames.In(Pathnames.FromText(T(Path.Combine(DataDirectory, "preprocessor"))), T(leaf));
        var errors = Preprocessor.Preprocess(f, file, null, T("[header]\n"), l, null, comment, TextEncoding.Utf8);
        foreach (var err in errors)
            f.WriteTo(f.StdOut, "error: line %d: %S\n", TextFiles.GetLineCount(err.At), err.Message);

        Assert.Equal(Sections["preprocess " + leaf], Transcript);
    }

    [Fact]
    public void PreprocessorWritesFiles()
    {
        var dir = Directory.CreateTempSubdirectory("quiddity-pp-");
        try
        {
            var to = Filenames.In(Pathnames.FromText(T(dir.FullName)), T("out.txt"));
            var file = Filenames.In(Pathnames.FromText(T(Path.Combine(DataDirectory, "preprocessor"))), T("loops.txt"));
            var errors = Preprocessor.Preprocess(f, file, to, null, null, null, '#', TextEncoding.IsoLatin1);
            Assert.Equal(2, errors.Count); // the special macro greet is not defined here
            var written = File.ReadAllText(Path.Combine(dir.FullName, "out.txt"), Encoding.Latin1);
            Assert.StartsWith("Welcome to the Black Sea.\nWelcome to the Caspian Sea.\n", written, StringComparison.Ordinal);
        }
        finally
        {
            dir.Delete(true);
        }
    }
}
