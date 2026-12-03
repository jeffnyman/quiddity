using System.Text;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Inflections.Tests;

/// <summary>
/// Makes the calls of <c>Data/inflections-probe.c</c>, a probe compiled with the
/// reference build's <c>inflections-test</c>, and compares the output with its
/// transcript (<c>Data/inflections-oracle.txt</c>): linguistic constants and their
/// sets, the plural dictionary, lexical clusters, English declensions, longer word
/// lists, every English conjugation, and a small French-like grammar.
/// </summary>
public sealed class InflectionsProbeTests
{
    private static readonly string DataDir = Path.Combine(AppContext.BaseDirectory, "Data");

    private readonly object languageL = new();
    private readonly InflectionsTestTool tool;
    private readonly FoundationModule f;
    private readonly WordsModule w;
    private readonly InflectionsModule m;
    private uint seed = 12345;

    public InflectionsProbeTests()
    {
        tool = InflectionsTestTool.Start(Streams.NewInMemory());
        f = tool.F;
        w = tool.W;
        m = tool.M;
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        tool.Load(InflectionsTestCases.Slashed(Path.Combine(GoldenMaster.Root, "inflections-test", "Syntax.preform")));
        w.LoadPreform.Load(DataFile("probe.preform"), languageL);
        ProbeLcon();
        ProbeWordLists();
        ProbeDictionaryAndClusters();
        ProbeDeclensions();
        ProbeConjugations();
        ProbeFrench();

        var expected = File.ReadAllText(Path.Combine(DataDir, "inflections-oracle.txt"), Encoding.UTF8);
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(f.StdOut));
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i],
                $"line {i + 1}:\nexpected: {expectedLines[i]}\nactual:   {actualLines[i]}");
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// The two errors in the grammar which end a run, for a language with none of its
    /// own: compared with the probe's transcripts, made with a third argument, and with
    /// the exit codes the reference build gives.
    /// </summary>
    [Theory]
    [InlineData("conjugation", 1)]
    [InlineData("declension", 2)]
    public void ErrorsEndTheRun(string which, int exitCode)
    {
        tool.Load(InflectionsTestCases.Slashed(Path.Combine(GoldenMaster.Root, "inflections-test", "Syntax.preform")));
        w.LoadPreform.Load(DataFile("probe.preform"), languageL);
        var languageM = new object();
        var code = 0;
        try
        {
            if (which == "conjugation")
                Conjugation.Conjugate(m, w.WordAssemblages.FromWording(Fed("bar")), languageM);
            else
                Declensions.OfNoun(m, Fed("bar"), languageM, Lcon.NeuterGender, Lcon.SingularNumber);
            P("not reached\n");
        }
        catch (Exception e) when (e is FatalErrorException or InternalErrorException)
        {
            code = f.ExitCodeFor(e);
        }

        var expected = File.ReadAllText(Path.Combine(DataDir, $"inflections-error-{which}.txt"), Encoding.UTF8);
        Assert.Equal(expected, Encoding.UTF8.GetString(Streams.AsUtf8String(f.StdOut)));
        Assert.Equal(exitCode, code);
    }

    /// <summary>The hooks for higher modules: the core module's error reporting, and runtime's compilation data.</summary>
    [Fact]
    public void HooksForHigherModules()
    {
        tool.Load(InflectionsTestCases.Slashed(Path.Combine(GoldenMaster.Root, "inflections-test", "Syntax.preform")));
        var reported = new List<string>();
        m.PreformErrorCallback = (nt, nl, err) =>
            reported.Add($"{Vocabulary.GetExemplar(nt!.NonterminalId, false)} {(nl == languageL ? "L" : "-")} {err}");
        m.VcCompilationCallback = vc => vc.CompilationData = "compiled " + vc.AllocationId;

        var d = Declensions.OfNoun(m, Fed("bar"), languageL, Lcon.NeuterGender, Lcon.SingularNumber);
        Assert.Equal(["<noun-declension> L noun declension table exists but was unterminated"], reported);
        Assert.Same(languageL, d.WithinLanguage);

        var vc = Conjugation.Conjugate(m, w.WordAssemblages.FromWording(Fed("take")), null);
        Assert.Equal("compiled " + vc.AllocationId, vc.CompilationData);
        Assert.All(f.Memory.LoopOver<VerbConjugation>(), c => Assert.NotNull(c.CompilationData));
        Assert.Equal(0, Str.Len(f.StdOut));
    }

    private void P(string format, params object?[] args) => f.Print(format, args);

    private Wording Fed(string s) => w.Feeds.FeedText(Str.Literal(s));

    private string Lang(object? nl) => nl is null ? "-" : nl == languageL ? "L" : "?";

    private int Rand(int n)
    {
        seed = unchecked(seed * 1103515245u + 12345u);
        return (int)((seed >> 16) & 0x7fff) % n;
    }

    private static Filename DataFile(string leaf) =>
        Filenames.FromText(Str.Literal(InflectionsTestCases.Slashed(Path.Combine(DataDir, leaf))));

    private List<int> FeedFile(string leaf)
    {
        var words = new List<int>();
        var sf = w.TextFromFiles.FeedIntoLexer(DataFile(leaf), null);
        if (sf is null) { P("File %s has failed to open\n", leaf); return words; }
        foreach (var i in sf.TextRead.WordNumbers())
            if (w.Lexer.Word(i) != w.Vocabulary.ParBreakV) words.Add(i);
        return words;
    }

    private List<Wording> FeedLines(string leaf)
    {
        var lines = new List<Wording>();
        foreach (var line in File.ReadAllLines(Path.Combine(DataDir, leaf)))
            if (line.Length > 0) lines.Add(Fed(line));
        return lines;
    }

    private void Lines(Wording wd)
    {
        P(" [");
        foreach (var i in wd.WordNumbers())
        {
            if (i > Wordings.FirstWn(wd)) P(" ");
            P("%d", w.Lexer.WordLocation(i).LineNumber);
        }
        P("]");
    }

    // ------------------------------------------------------------------------

    private void ProbeLcon()
    {
        P("== Lcon\n");
        int[] ids = [0, 1, 2, 100, 65535, 131071, -1, -5];
        foreach (var id in ids)
        {
            var l = Lcon.OfId(id);
            P("id %d: %d -> %d\n", id, l, Lcon.GetId(l));
            l = Lcon.SetGender(l, Lcon.FeminineGender);
            l = Lcon.SetPerson(l, Lcon.ThirdPerson);
            l = Lcon.SetNumber(l, Lcon.PluralNumber);
            l = Lcon.SetVoice(l, Lcon.PassiveVoice);
            l = Lcon.SetCase(l, 13);
            l = Lcon.SetTense(l, Lcon.Custom2Tense);
            l = Lcon.SetSense(l, Lcon.NegativeSense);
            P("  %d: %d %d %d %d %d %d %d %d:", l, Lcon.GetId(l), Lcon.GetGender(l), Lcon.GetPerson(l),
                Lcon.GetNumber(l), Lcon.GetVoice(l), Lcon.GetCase(l), Lcon.GetTense(l), Lcon.GetSense(l));
            Lcon.Write(f, f.StdOut, l, 127);
            l = Lcon.SetId(l, 77);
            l = Lcon.SetCase(l, Lcon.AccusativeCase);
            P(" / %d:", l);
            Lcon.Write(f, f.StdOut, l, Lcon.GenderLcw + Lcon.CaseLcw + Lcon.TenseLcw);
            P(" / %d %d %d\n", Lcon.SameButForCase(l, Lcon.SetCase(l, 3)),
                Lcon.SameButForCase(l, Lcon.SetTense(l, 3)),
                Lcon.SameButForValueOnAxis(Lcon.SenseLcw, l, Lcon.SetSense(l, 0)));
        }
        var set = new int[200];
        var n = 0;
        for (var num = 0; num < 2; num++)
            for (var p = 0; p < 3; p++)
                set[n++] = Lcon.SetNumber(Lcon.SetPerson(Lcon.Base(), p), num);
        P("set:"); Lcon.WriteSet(f, f.StdOut, set, n, Lcon.PersonLcw + Lcon.NumberLcw); P("\n");
        n = 5;
        P("set:"); Lcon.WriteSet(f, f.StdOut, set, n, Lcon.PersonLcw + Lcon.NumberLcw); P("\n");
        for (var k = 0; k < 40; k++)
        {
            var size = 1 + Rand(24);
            for (var j = 0; j < size; j++)
            {
                var l = Lcon.Base();
                l = Lcon.SetGender(l, 1 + Rand(3));
                l = Lcon.SetPerson(l, Rand(3));
                l = Lcon.SetNumber(l, Rand(2));
                l = Lcon.SetVoice(l, Rand(2));
                l = Lcon.SetCase(l, Rand(3));
                l = Lcon.SetTense(l, Rand(7));
                l = Lcon.SetSense(l, Rand(2));
                set[j] = l;
            }
            var desiderata = k < 20 ? 1 + Rand(127) : 127;
            P("set %d/%d:", size, desiderata);
            Lcon.WriteSet(f, f.StdOut, set, size, desiderata);
            P("\n");
        }
    }

    private void ProbeWordLists()
    {
        P("== Plurals\n");
        foreach (var i in FeedFile("nouns.txt"))
        {
            var wd = Wordings.OneWord(i);
            var g = Str.New();
            var pl = Str.New();
            f.WriteTo(g, "%W", wd);
            var r = Pluralisation.Regular(m, pl, g, null);
            var pde = Pluralisation.Make(m, wd, out var pw, null, null);
            P("%S --> %S (%d) %W%s", g, pl, r, pw, pde is not null ? " (dict)" : "");
            Lines(pw);
            P("\n");
        }
        P("== Articles\n");
        foreach (var i in FeedFile("articles.txt"))
        {
            var g = Str.New();
            var a = Str.New();
            f.WriteTo(g, "%W", Wordings.OneWord(i));
            ArticleInflection.PrefaceByArticle(m, a, g, null);
            P("%S --> %S\n", g, a);
        }
        P("== Adjectives\n");
        foreach (var i in FeedFile("adjectives.txt"))
        {
            var wd = Wordings.OneWord(i);
            P("%W --> %W, %W, %W\n", wd, Grading.MakeComparative(m, wd, null),
                Grading.MakeSuperlative(m, wd, null), Grading.MakeQuiddity(m, wd, null));
        }
        var q = Fed("\"quoted text\" big");
        P("%W --> %W, %W, %W\n", q, Grading.MakeComparative(m, q, null),
            Grading.MakeSuperlative(m, q, null), Grading.MakeQuiddity(m, q, null));
        P("== Participles\n");
        foreach (var i in FeedFile("participles.txt"))
        {
            var wd = Wordings.OneWord(i);
            P("%W --> %W\n", wd, PastParticiples.PasturiseWording(m, wd));
        }
        string[] phrases = ["turning away from", "the turning point", "\"going\" home",
            "carefully opening the door", "nothing at all", "keep running"];
        foreach (var phrase in phrases)
        {
            var wd = Fed(phrase);
            var pw = PastParticiples.PasturiseWording(m, wd);
            P("%W --> %W (%d)\n", wd, pw, Wordings.Length(pw));
        }
    }

    private void PrintPlurals(string s, object? nl)
    {
        var wd = Fed(s);
        P("plurals of %W (%s):", wd, Lang(nl));
        PluralDictionaryEntry? pde = null;
        do
        {
            pde = Pluralisation.Make(m, wd, out var pw, pde, nl);
            P(" <%W>", pw);
            if (pde is not null) P("#%d", pde.AllocationId);
        } while (pde is not null);
        P("\n");
    }

    private void PrintForms(LexicalCluster cl)
    {
        foreach (var inf in cl.Listed)
        {
            var wd = Clusters.GetNominativeOfForm(m, inf);
            P("  %W: %d n%d g%d %s", wd, Clusters.GetLconOfForm(inf), Clusters.GetNumberOfForm(inf),
                Clusters.GetGenderOfForm(inf), Lang(Clusters.LanguageOfForm(inf)));
            Lines(wd);
            P("\n");
        }
    }

    private void ProbeDictionaryAndClusters()
    {
        P("== Dictionary\n");
        Pluralisation.Register(m, Fed("person"), Fed("people"), null);
        Pluralisation.Register(m, Fed("person"), Fed("persons"), languageL);
        Pluralisation.Register(m, Fed("dwarf"), Fed("dwarves"), null);
        Pluralisation.Register(m, Fed("wicker basket"), Fed("wicker baskets of doom"), null);
        Pluralisation.Register(m, Fed("person"), Fed("peoples"), null);
        PrintPlurals("person", null);
        PrintPlurals("person", languageL);
        PrintPlurals("dwarf", null);
        PrintPlurals("wicker basket", null);
        PrintPlurals("large wicker basket", null);
        PrintPlurals("tall man", null);
        PrintPlurals("\"quoted\"", null);
        PrintPlurals("box of \"quoted\"", null);

        P("== Clusters\n");
        var words = FeedFile("nouns.txt");
        var cl = Clusters.New();
        var list = Clusters.Add(m, cl, Wordings.OneWord(words[0]), null, Lcon.NeuterGender, Lcon.SingularNumber, true);
        P("added %d\n", list.Count);
        list = Clusters.Add(m, cl, Wordings.OneWord(words[12]), languageL, Lcon.MasculineGender, Lcon.SingularNumber, true);
        P("added %d\n", list.Count);
        list = Clusters.Add(m, cl, Fed("tall man"), null, Lcon.FeminineGender, Lcon.PluralNumber, true);
        P("added %d\n", list.Count);
        PrintForms(cl);
        P("get_form: %W / %W\n", Clusters.GetForm(m, cl, false), Clusters.GetForm(m, cl, true));
        P("in L: %W / %W\n", Clusters.GetFormInLanguage(m, cl, false, languageL),
            Clusters.GetFormInLanguage(m, cl, true, languageL));
        P("general: %W / %W / %W / %W\n", Clusters.GetFormGeneral(m, cl, languageL, -1, -1),
            Clusters.GetFormGeneral(m, cl, null, Lcon.PluralNumber, -1),
            Clusters.GetFormGeneral(m, cl, null, -1, Lcon.FeminineGender),
            Clusters.GetFormGeneral(m, cl, null, Lcon.SingularNumber, Lcon.MasculineGender));
        Clusters.SetPluralInLanguage(m, cl, Fed("peoplez"), languageL);
        PrintForms(cl);
        var cl2 = Clusters.New();
        Clusters.Add(m, cl2, Fed("goose"), null, Lcon.NeuterGender, Lcon.SingularNumber, false);
        Clusters.SetPluralInLanguage(m, cl2, Fed("geese"), null);
        PrintForms(cl2);
        var cl3 = Clusters.New();
        Clusters.AddWithAgreements(m, cl3, Fed("big"), null);
        PrintForms(cl3);
        var cl4 = Clusters.New();
        Clusters.AddWithAgreements(m, cl4, Fed("grand old"), languageL);
        PrintForms(cl4);
    }

    private void ProbeDeclensions()
    {
        P("== Declensions\n");
        var words = FeedFile("nouns.txt");
        var the = Fed("the");
        for (var k = 0; k < words.Count; k += 7)
        {
            var wd = Wordings.OneWord(words[k]);
            for (var gen = 1; gen <= 3; gen++)
                for (var num = 0; num < 2; num++)
                {
                    var d = Declensions.OfNoun(m, wd, null, gen, num);
                    var ad = Declensions.OfArticle(m, the, null, gen, num);
                    P("%W g%d n%d:", wd, gen, num);
                    for (var c = 0; c < Declensions.NoCases(m, null); c++)
                    {
                        P(" %d", d.LconCased[c]);
                        Lines(d.WordingCased[c]);
                    }
                    P(" -- ");
                    Declensions.Writer(m, f.StdOut, d, ad);
                }
        }
        var dl = Declensions.OfNoun(m, Fed("wicker basket"), languageL, Lcon.NeuterGender, Lcon.PluralNumber);
        P("%W %s\n", Declensions.InCase(m, dl, Lcon.NominativeCase), Lang(dl.WithinLanguage));
    }

    private void PrintConjugation(VerbConjugation vc)
    {
        var t = Str.New();
        Conjugation.Write(f, t, vc);
        Regexp.Replace(t, "%^", "\n", Regexp.RepRepeating);
        P("%S", t);
        P("#%d aux %d inst %d lang %s\n", vc.AllocationId, vc.AuxiliaryOnly, vc.InstanceOfVerb, Lang(vc.DefinedIn));
        for (var v = 0; v < Lcon.NoKnownVoices; v++)
            for (var tense = 0; tense < Lcon.NoKnownTenses; tense++)
                for (var s = 0; s < Lcon.NoKnownSenses; s++)
                    for (var p = 0; p < Lcon.NoKnownPersons; p++)
                        for (var n = 0; n < Lcon.NoKnownNumbers; n++)
                            if (vc.Tabulations[v].ModalAuxiliaryUsage[tense, s, p, n] != 0)
                                P("modal %d%d%d%d%d = %d\n", v, tense, s, p, n,
                                    vc.Tabulations[v].ModalAuxiliaryUsage[tense, s, p, n]);
        if (WordAssemblages.Nonempty(vc.Tabulations[Lcon.ActiveVoice].ToBeAuxiliary))
            P("active tba %A\n", vc.Tabulations[Lcon.ActiveVoice].ToBeAuxiliary);
    }

    private void ProbeConjugations()
    {
        P("== Conjugations\n");
        foreach (var line in FeedLines("verbs.txt"))
        {
            P("Verb %W -->\n", line);
            PrintConjugation(Conjugation.Conjugate(m, w.WordAssemblages.FromWording(line), null));
        }
        var vc1 = Conjugation.Conjugate(m, w.WordAssemblages.FromWording(Fed("carry")), null);
        var prior = Conjugation.FindPrior(m, vc1);
        var inf = w.WordAssemblages.FromWording(Fed("carry"));
        var found = Conjugation.FindByInfinitive(m, inf);
        P("carry: #%d prior #%d found #%d eq %d\n", vc1.AllocationId,
            prior?.AllocationId ?? -1, found?.AllocationId ?? -1,
            prior is not null ? (Conjugation.Eq(vc1, prior) ? 1 : 0) : -1);
        var overrides = new WordAssemblage[4];
        overrides[0] = WordAssemblages.Lit0();
        overrides[1] = WordAssemblages.Lit0();
        overrides[2] = w.WordAssemblages.FromWording(Fed("blending-ish"));
        overrides[3] = w.WordAssemblages.FromWording(Fed("blent"));
        var bvc = Conjugation.ConjugateWithOverrides(m, w.WordAssemblages.FromWording(Fed("blend")), overrides, 4, null);
        PrintConjugation(bvc);
        var bvc2 = Conjugation.Conjugate(m, w.WordAssemblages.FromWording(Fed("blend")), null);
        prior = Conjugation.FindPrior(m, bvc2);
        P("blend: prior %d eq %d\n", prior?.AllocationId ?? -1, Conjugation.Eq(bvc, bvc2));
        var count = 0;
        foreach (var vc in f.Memory.LoopOver<VerbConjugation>())
        {
            if (count++ > 0) P(" ");
            P("%A", vc.Infinitive);
        }
        P("\n");
        var t = Str.New();
        Conjugation.Test(m, t, Fed("dance"), null);
        Conjugation.TestParticiple(m, t, Fed("waltz"));
        P("%S", t);
        P("count %d\n", f.Memory.NumberCreated<VerbConjugation>());
    }

    private void ProbeFrench()
    {
        P("== French\n");
        foreach (var line in FeedLines("french-verbs.txt"))
        {
            P("Verb %W -->\n", line);
            PrintConjugation(Conjugation.Conjugate(m, w.WordAssemblages.FromWording(line), languageL));
        }
    }
}
