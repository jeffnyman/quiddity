using System.Text;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Words.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/words-probe.c</c>, which
/// exercises the words module's vocabulary, lexer, feeds, source files, writers,
/// wordings, assemblages, numbered words, identifiers and lexer errors in the
/// reference build of <c>inter</c> (standard output and standard error together);
/// the transcripts must be identical (<c>Data/words-oracle.txt</c>).
/// </summary>
public sealed class WordsProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Words.Tests", "Data");

    private readonly FoundationModule f;
    private readonly WordsModule w;
    private readonly TextStream o;

    public WordsProbeTests()
    {
        o = Streams.NewInMemory();
        // The probe runs in the inter build, whose words module has no callbacks installed.
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", ""));
        w = new WordsModule(f);
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        Vocabulary();
        Feeds();
        Files(Path.Combine(DataDirectory, "files").Replace('\\', '/'));
        Writers();
        WordingsSection();
        Assemblages();
        Numbered();
        IdentifiersSection();
        Errors(Path.Combine(DataDirectory, "files").Replace('\\', '/'));
        Volume();

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "words-oracle.txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o));
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i], $"line {i + 1}:\nexpected <{expectedLines[i]}>\nactual   <{actualLines[i]}>");
        Assert.Equal(expected, actual);
    }

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    /// <summary>Text as the probe makes it, writing a C string with <c>%s</c> (so UTF-8 bytes become separate characters).</summary>
    private TextStream T(string s)
    {
        var text = Str.New();
        f.WriteTo(text, "%s", s);
        return text;
    }

    private WideText Wd(string s)
    {
        var text = T(s);
        var l = Str.Len(text);
        var p = new uint[l + 1];
        for (var i = 0; i < l; i++) p[i] = Str.GetAt(text, i);
        return new WideText(p, 0);
    }

    private static int Tri(bool? b) => b is null ? 2 : b.Value ? 1 : 0;

    private void DumpWords(Wording wd)
    {
        P("words %d\n", Wordings.Length(wd));
        var n = 0;
        foreach (var wn in wd.WordNumbers())
        {
            var ve = w.Lexer.Word(wn)!;
            P("%d\t<%+N>\t<%N>\t%02x\t%d\t%d\t%08x\t%d\n", n++, wn, wn,
                w.Lexer.BreakBefore(wn), w.Lexer.IndentationLevel(wn), w.Lexer.LineOfOrigin(wn),
                ve.Flags, ve.LiteralNumberValue);
        }
    }

    private void Vocabulary()
    {
        P("== vocabulary\n");
        string[] texts = ["0", "00", "-", "-5", "-0", "--", "12", "007", "1st", "22nd", "3rd",
            "4th", "11th", "0th", "21ST", "st", "1a", "x1", "twelve", "running", "ing", "sing", "\"hello\"",
            "\"a [b] c\"", "\"]\"", "\"[\"", " i6", "(-x", "(", "(-", "hello", "Hello", "2147483647",
            "2147483648", "99999999999", "1x", "café", "", "|__", "a b"];
        foreach (var t in texts)
        {
            var p = Wd(t);
            var h = Quiddity.Words.Vocabulary.HashCodeFromWord(p);
            var ve = w.Vocabulary.EntryForText(p);
            P("<%w>\thash=%d\tflags=%08x\tval=%d\tordinal=%d\twell=%d\tperhaps=%d\t",
                p, h, ve.Flags, ve.LiteralNumberValue, Quiddity.Words.Vocabulary.AnOrdinalNumber(p),
                Tri(Word.WellFormedTextRoutine(p)), Word.PerhapsIllFormedTextRoutine(p));
            w.Vocabulary.Log(o, ve);
            P("\t%V\t%+V\n", ve, ve);
        }
        var a = w.Vocabulary.EntryForText(Wd("hello"));
        var b = w.Vocabulary.EntryForText(Wd("hello"));
        P("same entry: %d\n", a == b);
        P("case sensitive before: %d\n", Quiddity.Words.Vocabulary.UsedCaseSensitively(a));
        var u = w.Vocabulary.MakeCaseSensitive(a);
        P("case sensitive after: %d %d %d same=%d lower=%d\n",
            Quiddity.Words.Vocabulary.UsedCaseSensitively(a), Quiddity.Words.Vocabulary.UsedCaseSensitively(u),
            u == a, w.Vocabulary.MakeCaseSensitive(a) == u, Quiddity.Words.Vocabulary.GetLowerCaseForm(u) == a);
        w.Vocabulary.Log(o, u); P("\n");
        w.Vocabulary.Log(o, null); P("\n");
        var partial = Wd("Mister Smith, esq.");
        for (var from = 0; from < 8; from += 3)
        {
            var pe = w.Vocabulary.EntryForPartialText(partial, from, from + 6);
            if (pe is not null) P("partial %d: %V\n", from, pe);
            else P("partial %d: none\n", from);
        }
        P("partial blank: %d\n", w.Vocabulary.EntryForPartialText(Wd("   "), 0, 2) is null);
    }

    private void Feeds()
    {
        P("== feeds\n");
        string[] texts = [
            "The cat sat on the mat.",
            "Numbers 3.14 and 1-2 and a.b and x,y; a/b c / d e/ 2.x x.2 (bracket) {brace} ok? yes! go: done.",
            "say \"Hello [name of player], welcome [if x is 1]in[otherwise]out[end if].\"",
            "\"click [link to `[player], JUMP`]here[end link] to jump\"",
            "Include (- [ Foo; print \"x\"; -) now. Also ( - not.",
            "[A comment [with nesting] here] after",
            "Line one\n\nLine two\n\n\nLine three",
            "\tIndented\n\t\tTwice\n\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\tMany\n  Spaced\nx\ty",
            "\"A string with\n   a line break   \n\n and   spaces\"",
            "---- documentation ---- after",
            "--> <- -> ---- -- |__ | + : ;",
            "12:30 3:45pm 1,000 -7 x-ray",
        ];
        for (var i = 0; i < texts.Length; i++)
        {
            P("-- plain %d\n", i);
            DumpWords(w.Feeds.FeedText(T(texts[i])));
            P("-- expanding %d\n", i);
            DumpWords(w.Feeds.FeedTextExpandingStrings(T(texts[i])));
        }
        P("-- punctuated\n");
        DumpWords(w.Feeds.FeedTextPunctuated(T("a-b c,d (- e -) f.g"), "-,"));
        P("-- C string\n");
        DumpWords(w.Feeds.FeedCString("one, two; (three)"));
        P("-- C string expanding\n");
        DumpWords(w.Feeds.FeedCStringExpandingStrings("\"a [b] c\""));
        P("-- C string slashes\n");
        DumpWords(w.Feeds.FeedCStringFull("a/b c/d/e 1/2", false, null, true));
        P("-- C string nonstandard\n");
        DumpWords(w.Feeds.FeedCStringFull("a/b c/d (-e-)", false, "/", false));
        P("-- empty\n");
        var e = w.Feeds.FeedText(T(""));
        P("empty: %d %d %d\n", Wordings.FirstWn(e), Wordings.LastWn(e), Wordings.Empty(e));
        P("-- spliced\n");
        var s = w.Feeds.FeedText(T("alpha beta gamma"));
        var id = w.Feeds.Begin();
        w.Feeds.FeedText(T("one"));
        w.Feeds.FeedText(T("two three"));
        var fw = w.Feeds.End(id);
        DumpWords(fw);
        var c = w.Feeds.FeedWording(s);
        DumpWords(c);
        P("copy distinct: %d eq: %d match: %d\n", Wordings.FirstWn(c) != Wordings.FirstWn(s),
            Wordings.Eq(c, s), w.Wordings.Match(c, s));
        P("-- long word\n");
        var l = Str.New();
        for (var i = 0; i < 128; i++) Streams.PutC((uint)('a' + i % 26), l);
        f.WriteTo(l, " \"");
        for (var i = 0; i < 200; i++) Streams.PutC((uint)('A' + i % 26), l);
        f.WriteTo(l, "\"");
        DumpWords(w.Feeds.FeedText(l));
    }

    private void Files(string dir)
    {
        P("== files\n");
        string[] names = ["crlf.txt", "cr.txt", "lfcr.txt", "bom.txt", "smart.txt", "invalid.txt",
            "tabs.txt", "torn.txt", "torn2.txt", "strings.txt", "i6.txt", "punct.txt", "numbers.txt",
            "empty.txt", "blanklines.txt", "missing.txt"];
        foreach (var name in names)
        {
            for (var expanding = 0; expanding < 2; expanding++)
            {
                var path = Str.New();
                f.WriteTo(path, "%s/%s", dir, name);
                var file = Filenames.FromText(path);
                var sf = expanding == 1 ? w.TextFromFiles.FeedIntoLexerExpanding(file, null) : w.TextFromFiles.FeedIntoLexer(file, null);
                P("-- file %s expanding=%d\n", name, expanding);
                if (sf is null) { P("failed to open\n"); continue; }
                P("source words %d total %d last %d\n", sf.WordsOfSource,
                    TextFromFiles.TotalWordCount(sf), TextFromFiles.LastLexedWord(sf) - Wordings.FirstWn(sf.TextRead));
                P("body <%S>\n", sf.BodyText);
                P("torn <%S>\n", TextFromFiles.TornOffDocumentation(sf));
                DumpWords(sf.TextRead);
                foreach (var wn in sf.TextRead.WordNumbers()) P("%d ", w.TextFromFiles.WordCount(wn));
                P("\n");
            }
        }
        var found = w.TextFromFiles.FilenameToSourceFile(T("tabs.txt"));
        P("found tabs: %d\n", found is not null && found == w.TextFromFiles.FilenameToSourceFile(T("s.txt")));
        P("found none: %d\n", w.TextFromFiles.FilenameToSourceFile(T("nothing.txt")) is null);
    }

    private void Writers()
    {
        P("== writers\n");
        string[] texts = [
            "The (red) box, which is open: \"Hello there.\" {x} ; done",
            "Include (- [ Foo; -) after",
            "\"This is a really very long quoted text which goes on and on well past the tolerance limit of seventy characters.\" end",
            "\"at @ sign ^ caret \\ backslash\" and 'apostrophe'",
            "",
        ];
        foreach (var text in texts)
        {
            var wd = w.Feeds.FeedText(T(text));
            P("W <%W>\n-W <%-W>\n+W <%+W>\n<W <%<W>\n~W <%~W>\n", wd, wd, wd, wd, wd);
            foreach (var wn in wd.WordNumbers()) P("[%N|%+N|%~N|%<N]", wn, wn, wn, wn);
            P("\n");
            var u = Str.New();
            Streams.EnableXmlEscapes(u);
            f.WriteTo(u, "%<W", wd);
            Streams.DisableXmlEscapes(u);
            P("xml <%S>\n", u);
        }
        P("out of range <%N> <%N>\n", -1, w.Lexer.LexerWordcount + 5);
        string[] dict = ["/", "a/b", "it's", "x^y", "a~b", "a@b", "o", "abcdefghijklmnopqrstuvwxyzabcdefghijklm"];
        foreach (var d in dict)
        {
            Word.CompileToI6Dictionary(f, o, Wd(d), false);
            P(" ");
            Word.CompileToI6Dictionary(f, o, Wd(d), true);
            P("\n");
        }
    }

    private void WordingsSection()
    {
        P("== wordings\n");
        var ws = w.Wordings;
        var a = w.Feeds.FeedText(T("The Big cat (in a box), with {brace} and \"Quoted\" text"));
        var b = w.Feeds.FeedText(T("the big CAT (in a box), with {brace} and \"quoted\" text"));
        var q = w.Feeds.FeedText(T("the big CAT (in a box), with {brace} and \"Quoted\" text"));
        var pw = w.Feeds.FeedText(T("(a (b) c)"));
        var m = w.Feeds.FeedText(T("(a b) (c)"));
        var u = w.Feeds.FeedText(T("a ) b ( c"));
        var n = w.Feeds.FeedText(T("one, (two, three), four"));
        var ow = w.Feeds.FeedText(T("one (two, three) four"));
        var x = w.Feeds.FeedText(T("The big"));
        var y = w.Feeds.FeedText(T("The bigger"));
        var empty = Wordings.EmptyWording;
        P("match %d %d %d\n", ws.Match(a, b), ws.MatchCs(a, b), ws.MatchCs(b, b));
        P("perhaps quoted %d %d\n", ws.MatchPerhapsQuoted(a, b), ws.MatchPerhapsQuoted(a, q));
        P("starts %d %d %d\n", ws.StartsWith(a, x), ws.StartsWith(x, a), ws.StartsWith(a, y));
        P("strcmp %d %d %d %d %d %d\n", ws.Strcmp(a, b), ws.Strcmp(x, y), ws.Strcmp(y, x),
            ws.Strcmp(x, a), ws.Strcmp(empty, x), ws.Strcmp(x, empty));
        P("strcmp empty %d\n", ws.Strcmp(empty, empty));
        Wording[] all = [a, pw, m, u, n, ow, x];
        foreach (var wd in all)
        {
            P("<%W> len %d phrasual %d paired %d mismatched %d comma %d formatted %d %d\n",
                wd, Wordings.Length(wd), ws.PhrasualLength(wd), ws.PairedBrackets(wd),
                ws.MismatchedBrackets(wd), ws.TopLevelComma(wd),
                ws.LastWordOfFormattedText(wd, false) - Wordings.FirstWn(wd),
                ws.LastWordOfFormattedText(wd, true) - Wordings.FirstWn(wd));
        }
        var fw = w.Feeds.FeedText(T("Title line\n\tTabbed text\nNext line\ttab"));
        P("formatted %d %d\n", ws.LastWordOfFormattedText(fw, false) - Wordings.FirstWn(fw),
            ws.LastWordOfFormattedText(fw, true) - Wordings.FirstWn(fw));
        var f2 = w.Feeds.FeedText(T("Title text\ttab"));
        P("formatted2 %d %d\n", ws.LastWordOfFormattedText(f2, false) - Wordings.FirstWn(f2),
            ws.LastWordOfFormattedText(f2, true) - Wordings.FirstWn(f2));
        var a0 = Wordings.FirstWn(a);
        Wording[] parts = [
            Wordings.New(a0 + 1, a0 + 3), Wordings.OneWord(a0 + 2), Wordings.UpTo(a, a0 + 2), Wordings.From(a, a0 + 4),
            Wordings.Truncate(a, 3), Wordings.FirstWord(a), Wordings.LastWord(a), Wordings.TrimFirstWord(a),
            Wordings.TrimLastWord(a), Wordings.TrimBothEnds(a), Wordings.TrimBothEnds(Wordings.New(a0, a0 + 1)),
            Wordings.TrimFirstWord(Wordings.OneWord(a0)), Wordings.Union(Wordings.New(a0 + 5, a0 + 6), Wordings.New(a0 + 1, a0 + 2)),
            Wordings.Union(empty, Wordings.OneWord(a0)), Wordings.UpTo(empty, 5),
            Wordings.FirstWord(empty)];
        for (var i = 0; i < parts.Length; i++)
        {
            var wd = parts[i];
            P("part %d: %d %d len %d empty %d <%W>\n", i,
                Wordings.FirstWn(wd) < 0 ? -1 : Wordings.FirstWn(wd) - a0,
                Wordings.LastWn(wd) < 0 ? -1 : Wordings.LastWn(wd) - a0,
                Wordings.Length(wd), Wordings.Empty(wd), wd);
        }
        P("within %d %d %d delta %d\n", Wordings.Within(Wordings.New(a0 + 1, a0 + 2), a),
            Wordings.Within(a, Wordings.New(a0 + 1, a0 + 2)), Wordings.Within(empty, a),
            Wordings.Delta(Wordings.New(a0 + 4, a0 + 5), a));
    }

    private void Assemblages()
    {
        P("== assemblages\n");
        var was = w.WordAssemblages;
        var wd = w.Feeds.FeedText(T("the Old Curiosity shop"));
        var wa = was.FromWording(wd);
        var one = WordAssemblages.Lit1(w.Lexer.Word(Wordings.FirstWn(wd)));
        var none = WordAssemblages.Lit0();
        var j = WordAssemblages.Join(one, wa);
        P("A <%A> <%A> <%A> <%A> <%A>\n", wa, one, none, j, null);
        was.Log(o, j); P("|");
        was.Log(o, null); P("|");
        was.Index(o, j); P("|\n");
        P("len %d %d %d longer %d %d nonempty %d %d empty %d %d\n",
            WordAssemblages.Length(wa), WordAssemblages.Length(none), 0,
            WordAssemblages.Longer(wa, one), WordAssemblages.Longer(none, j),
            WordAssemblages.Nonempty(wa), WordAssemblages.Nonempty(none),
            WordAssemblages.Empty(wa), WordAssemblages.Empty(none));
        P("first %V last %V\n", WordAssemblages.FirstWord(wa), WordAssemblages.LastWord(wa));
        P("eq %d %d %d cmp %d %d\n", WordAssemblages.Eq(wa, wa), WordAssemblages.Eq(wa, one),
            WordAssemblages.Eq(none, none), was.CompareWithWording(wa, wd), was.CompareWithWording(one, wd));
        var h = was.Hyphenated(wa)!;
        P("hyphenated %V %+V flags %08x\n", h, h, h.Flags);
        var tw = was.ToWording(j);
        P("to wording <%W> len %d\n", tw, Wordings.Length(tw));
        var te = was.ToWording(none);
        P("to wording empty %d\n", Wordings.Empty(te));
        var t = j;
        WordAssemblages.Truncate(ref t, 2);
        P("truncate <%A> orig <%A>\n", t, j);
        t = j;
        WordAssemblages.Truncate(ref t, 9);
        P("truncate big <%A>\n", t);
        t = j;
        WordAssemblages.TruncateTo(ref t, 2);
        P("truncate to <%A>\n", t);
        var s = w.Feeds.FeedText(T("the old curiosity shop is closed"));
        var s2 = w.Feeds.FeedText(T("The Old curiosity shop"));
        var s3 = w.Feeds.FeedText(T("the old"));
        var empty = Wordings.EmptyWording;
        P("initial %d %d %d %d\n",
            was.ParseAsStrictlyInitialText(s, wa) - Wordings.FirstWn(s),
            was.ParseAsStrictlyInitialText(s2, wa) - Wordings.FirstWn(s2),
            was.ParseAsWeaklyInitialText(s, wa, empty, false, false),
            was.ParseAsWeaklyInitialText(s3, wa, empty, true, true));
        var s4 = w.Feeds.FeedText(T("the Old Curiosity shop"));
        P("fill %d %d uuc %d\n",
            was.ParseAsWeaklyInitialText(s4, wa, empty, true, false),
            was.ParseAsWeaklyInitialText(s4, wa, empty, true, true) - Wordings.FirstWn(s4),
            was.ParseAsWeaklyInitialText(s4, wa, empty, false, true));
        var pb = WordAssemblages.Join(WordAssemblages.Lit1(w.Vocabulary.EntryForText("open")),
            WordAssemblages.Join(WordAssemblages.Lit1(w.Vocabulary.ParBreakV), WordAssemblages.Lit1(w.Vocabulary.EntryForText("now"))));
        var s5 = w.Feeds.FeedText(T("open the box now please"));
        var sb = w.Feeds.FeedText(T("the box"));
        P("with S %d\n", was.ParseAsWeaklyInitialText(s5, pb, sb, true, false) - Wordings.FirstWn(s5));
        var s5n = Wordings.FirstWn(s5);
        P("is at %d %d %d\n", was.IsAt(pb, s5n, s5n + 4),
            was.IsAt(one, Wordings.FirstWn(s), Wordings.FirstWn(s)),
            was.IsAt(wa, Wordings.FirstWn(s), Wordings.FirstWn(s) + 2));
        var array = WordAssemblages.AsArray(j, out var len);
        P("array %d %V\n", len, array[len - 1]);
        var ten = was.FromWording(w.Feeds.FeedText(T("a b c d e f g h i j")));
        P("ten hyphenated null %d\n", was.Hyphenated(ten) is null);
    }

    private void Numbered()
    {
        P("== numbered words\n");
        var wd = w.Feeds.FeedText(T("Alpha Beta. Gamma: Delta \"Quote.\" Echo \"Ask?\" Foxtrot \"Out.)\" Golf \"Done!'\" Hotel \"plain\" India 'single' 'left right' x"));
        foreach (var wn in wd.WordNumbers())
            P("%+N uuc %d sq %d end %d strcmp %d %d\n", wn, w.Word.UnexpectedlyUpperCase(wn),
                w.Word.SinglyQuoted(wn), w.Word.TextEndingSentence(wn),
                w.Word.CompareByStrcmp(wn, "alpha"), w.Word.CompareRawByStrcmp(wn, "Alpha"));
        var d = w.Feeds.FeedText(T("\"  Some quoted text  \" \"\" \"x\" plain \"[sub]\""));
        foreach (var wn in d.WordNumbers())
        {
            w.Word.Dequote(wn);
            P("dequoted <%N> raw <%+N> flags %08x\n", wn, wn, w.Lexer.Word(wn)!.Flags);
        }
        var c = w.Feeds.FeedText(T("Fish"));
        w.Vocabulary.ChangeTextOfWord(Wordings.FirstWn(c), WideText.FromString("changed"));
        P("changed <%N> <%+N> %V\n", Wordings.FirstWn(c), Wordings.FirstWn(c), w.Lexer.Word(Wordings.FirstWn(c)));
        P("disjunction %08x\n", w.Vocabulary.DisjunctionOfFlags(w.Feeds.FeedText(T("12 running \"t\" x"))));
    }

    private void IdentifiersSection()
    {
        P("== identifiers\n");
        string[] ids = ["", "x", "_x", "9x", "x9", "a-b", "abcdefghijklmnopqrstuvwxyz01234",
            "abcdefghijklmnopqrstuvwxyz012345", "café"];
        foreach (var id0 in ids) P("valid <%s> %d\n", id0, Identifiers.Valid(Wd(id0)));
        var id = Str.New();
        w.Identifiers.Compose(id, 'K', 17, w.Feeds.FeedText(T("the big red ball")));
        P("compose <%S>\n", id);
        w.Identifiers.Compose(id, 'I', 3, w.Feeds.FeedText(T("a very long name indeed which goes on and on and on")));
        P("compose <%S>\n", id);
        w.Identifiers.Compose(id, 'V', 0, Wordings.EmptyWording);
        P("compose <%S>\n", id);
        w.Identifiers.Compose(id, 'X', 42, w.Feeds.FeedText(T("supercalifragilisticexpialidociousness word, \"quoted\" (x)")));
        P("compose <%S>\n", id);
        var prefix = Str.New();
        f.WriteTo(prefix, "pre-fix");
        w.Identifiers.ComposeNumberless(id, prefix, w.Feeds.FeedText(T("café au lait")));
        P("numberless <%S>\n", id);
        w.Identifiers.ComposeNumberless(id, prefix, Wordings.EmptyWording);
        P("numberless <%S>\n", id);
    }

    private void Errors(string dir)
    {
        P("== errors\n");
        var l = Str.New();
        for (var i = 0; i < 130; i++) Streams.PutC((uint)('a' + i % 26), l);
        f.WriteTo(l, " ok");
        DumpWords(w.Feeds.FeedText(l));
        Str.Clear(l);
        f.WriteTo(l, "say \"");
        for (var i = 0; i < 8200; i++) Streams.PutC((uint)('A' + i % 26), l);
        f.WriteTo(l, "\" ok");
        var wd = w.Feeds.FeedText(l);
        P("long string %d words, length %d\n", Wordings.Length(wd), w.Lexer.WordText(Wordings.FirstWn(wd) + 1).Length);
        Str.Clear(l);
        f.WriteTo(l, "Include (- ");
        for (var i = 0; i < 200010; i++) Streams.PutC((uint)('a' + i % 26), l);
        f.WriteTo(l, " -) ok");
        wd = w.Feeds.FeedText(l);
        P("long I6 %d words, length %d\n", Wordings.Length(wd), w.Lexer.WordText(Wordings.FirstWn(wd) + 1).Length);
        DumpWords(w.Feeds.FeedText(T("unterminated \"string")));
        DumpWords(w.Feeds.FeedText(T("unterminated [comment")));
        DumpWords(w.Feeds.FeedText(T("unterminated (- inclusion")));
        for (var i = 0; i < 30; i++) w.Feeds.FeedText(T("filler"));
        DumpWords(w.Feeds.FeedText(T("late \"string")));
        w.Lexer.LexerProblemHandler(Lexer.StringNeverEndsLexerError, T("the description"), default);
        w.Lexer.LexerProblemHandler(Lexer.WordTooLongLexerError, null, WideText.FromString("xyzzy"));
        var path = Str.New();
        f.WriteTo(path, "%s/unterminated.txt", dir);
        var sf = w.TextFromFiles.FeedIntoLexer(Filenames.FromText(path), null)!;
        DumpWords(sf.TextRead);
    }

    private void Volume()
    {
        P("== volume\n");
        var v = Str.New();
        for (var i = 0; i < 90000; i++) f.WriteTo(v, "Word%d ", i * 7919 % 100003);
        var wd = w.Feeds.FeedText(v);
        P("volume %d words\n", Wordings.Length(wd));
        for (var i = 0; i < Wordings.Length(wd); i += 997)
            P("%d: %N %+N %08x\n", i, Wordings.FirstWn(wd) + i, Wordings.FirstWn(wd) + i,
                w.Lexer.Word(Wordings.FirstWn(wd) + i)!.Flags);
        var bad = 0;
        for (var i = 0; i < Wordings.Length(wd); i++)
        {
            var e = Str.New();
            f.WriteTo(e, "word%d", i * 7919 % 100003);
            var a = Str.New();
            f.WriteTo(a, "%N", Wordings.FirstWn(wd) + i);
            if (!Str.Eq(e, a)) bad++;
        }
        P("mismatches %d\n", bad);
        DumpWords(w.Feeds.FeedText(T("after the volume")));
        Assert.True(w.Lexer.LexerWorkspaceAllocated > Lexer.TextStorageChunkSize, "the volume should need a second chunk");
    }
}
