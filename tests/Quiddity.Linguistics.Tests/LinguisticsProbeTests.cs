using System.Text;
using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics.Tests;

/// <summary>
/// Makes the calls of <c>Data/linguistics-probe.c</c>, a probe compiled with the reference
/// build's <c>linguistics-test</c>, and compares the output with its transcript
/// (<c>Data/linguistics-oracle.txt</c>): excerpt meanings in every parsing mode, nouns,
/// adjectives, numbers, determiners, pronouns, time periods, verbs and prepositions, noun
/// phrases and whole sentences, with the modules' debugging log aspects switched on.
/// </summary>
public sealed class LinguisticsProbeTests
{
    private static readonly string DataDir = Path.Combine(AppContext.BaseDirectory, "Data");
    private static readonly string Root = Path.Combine(GoldenMaster.Root, "linguistics-test");

    private readonly LinguisticsTestTool tool;
    private readonly FoundationModule f;
    private readonly WordsModule w;
    private readonly LinguisticsModule m;
    private readonly LexiconModule lex;
    private readonly LinguisticsNonterminals nts;
    private readonly TextStream output;

    public LinguisticsProbeTests()
    {
        // The probe's standard output is unbuffered, so its output and errors interleave.
        output = Streams.NewInMemory();
        tool = LinguisticsTestTool.Start(output, output);
        f = tool.F;
        w = tool.W;
        m = tool.M;
        lex = tool.Lex;
        nts = m.Nonterminals;
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        tool.Load(Slashed(Path.Combine(Root, "Syntax.preform")));
        f.DebugLog = f.StdOut;
        Streams.EnableDebugging(f.DebugLog);
        var log = f.DebuggingLog;
        log.SetAspect(m.LinguisticStockDA, true);
        log.SetAspect(m.VerbUsagesDA, true);
        log.SetAspect(m.VerbFormsDA, true);
        log.SetAspect(lex.ExcerptMeaningsDA, true);
        log.SetAspect(m.TimePeriodsDA, true);
        tool.LoadFromFile(Slashed(Path.Combine(Root, "vocabulary.txt")));
        log.SetAspect(lex.ExcerptParsingDA, true);
        ProbeLexicon();
        log.SetAspect(lex.ExcerptParsingDA, false);
        ProbeNouns();
        ProbeAdjectives();
        ProbeNumbers();
        ProbeDeterminers();
        ProbePronouns();
        ProbeOccurrences();
        ProbeVerbs();
        ProbeNounPhrases();
        ProbeSentences();
        Heading("stock");
        Stock.LogAll(m);
        P("lcon of nothing: %d\n", Stock.FromLcon(m, Lcon.OfId(100000)) is null);

        var expected = File.ReadAllText(Path.Combine(DataDir, "linguistics-oracle.txt"), Encoding.UTF8);
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output));
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i],
                $"line {i + 1}:\nexpected: {expectedLines[i]}\nactual:   {actualLines[i]}");
        Assert.Equal(expected, actual);
    }

    private static string Slashed(string path) => path.Replace(Path.DirectorySeparatorChar, '/');

    private void P(string format, params object?[] args) => f.Print(format, args);

    private Wording Fed(string s) => w.Feeds.FeedText(Str.Literal(s));

    private void Heading(string s) => P("\n== %s\n", s);

    private static TextStream Name(TextStream? s) => s ?? Str.Literal("-");

    private void Results(string s, uint mc, Wording wd, ParseNode? p)
    {
        P("%s <%W> mc %08x:", s, wd, mc);
        if (p is null)
        {
            P(" none\n");
            return;
        }
        P("\n");
        for (; p is not null; p = p.NextAlternative)
        {
            P("  score %d: ", Node.GetScore(p));
            Node.LogSubtree(tool.S, f.StdOut, p);
        }
    }

    private void Retrieve(uint mc, string s)
    {
        var wd = Fed(s);
        Results("retrieve", mc, wd, Quiddity.Lexicon.Lexicon.Retrieve(lex, mc, wd));
    }

    private void Longest(uint mc, string s)
    {
        var wd = Fed(s);
        Results("longest", mc, wd, Quiddity.Lexicon.Lexicon.RetrieveLongestInitialSegment(lex, mc, wd));
    }

    private int Parse(Nonterminal nt, string name, string s) => ParseR(nt, name, s, true);

    /// <summary>The integer result is shown only where the nonterminal sets it (upstream leaves it unset otherwise).</summary>
    private int ParseR(Nonterminal nt, string name, string s, bool showR)
    {
        var wd = Fed(s);
        var r = w.Preform.ParseNtAgainstWordRange(nt, wd);
        P("%s <%W>: %d", name, wd, r);
        if (r != 0)
        {
            if (showR) P(" (r %d", w.Nonterminals.MostRecentResult);
            else P(" (");
            for (var i = 1; i <= 2; i++)
            {
                var rw = nt.GetRW(i);
                if (Wordings.Nonempty(rw)) P(", rw%d <%W>", i, rw);
            }
            P(")");
        }
        P("\n");
        return r;
    }

    private void ParseTree(Nonterminal nt, string name, string s)
    {
        var r = Parse(nt, name, s);
        if (r != 0 && w.Nonterminals.MostRecentResultP is not null)
            for (var p = (ParseNode?)w.Nonterminals.MostRecentResultP; p is not null; p = p.Next)
                Node.LogSubtree(tool.S, f.StdOut, p);
    }

    private void ProbeLexicon()
    {
        Heading("lexicon");
        const uint Misc = LexiconModule.MiscellaneousMC, ExactNoun = LexiconModule.ExactNounMC,
            Adj = LexiconModule.AdjectiveMC, Noun = LexiconModule.NounMC;
        Quiddity.Lexicon.Lexicon.Register(lex, Misc, Fed("big red ball"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Misc, Fed("the big"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, ExactNoun, Fed("Mr Smith"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Misc, Fed("( x ) frobs"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Adj, Fed("put ( x ) on ( y )"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Adj, Fed("( x ) between ( y ) and ( z )"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Adj, Fed("( x ) fizzes"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Adj, Fed("a lot of ( x )"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Adj, Fed("swap ( ( x ) ) now"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Noun, Fed("green door"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Noun, Fed("door"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Noun, Fed("Chamber 11"), null);
        Quiddity.Lexicon.Lexicon.Register(lex, Noun, Fed("big green door"), null);
        ExcerptMeanings.LogAll(lex);
        Retrieve(Misc, "big red ball");
        Retrieve(Misc, "the big red ball");
        Retrieve(Misc, "big red");
        Retrieve(Misc, "(big red ball)");
        Retrieve(Misc, "the big");
        Retrieve(Misc, "big");
        Retrieve(Misc + ExactNoun, "Mr Smith");
        Retrieve(Noun + ExactNoun, "Mr Smith");
        Retrieve(Noun + ExactNoun, "green door");
        Retrieve(Noun, "door");
        Retrieve(Noun, "the door");
        Retrieve(Noun, "green");
        Retrieve(Noun, "door green");
        Retrieve(Noun, "11");
        Retrieve(Noun, "chamber");
        Retrieve(Noun, "a big door");
        Retrieve(Noun, "window");
        Retrieve(Adj, "the vase fizzes");
        Retrieve(Adj, "put the cup on the table");
        Retrieve(Adj, "put on the table");
        Retrieve(Adj, "put ( the cup on ) on the table");
        Retrieve(Adj, "the cup between the bowl and the plate");
        Retrieve(Adj, "the cup between the bowl");
        Retrieve(Adj, "a lot of fish");
        Retrieve(Adj, "swap ( red ) now");
        Retrieve(Adj, "fizzes");
        Longest(Misc, "big red ball and more");
        Longest(Misc, "the big thing");
        Longest(Noun, "green door ajar");
        P("hash of <big red ball>: %08x\n", Quiddity.Lexicon.Lexicon.WordingHash(lex, Fed("big red ball")));
        P("hash of <11 \"text\">: %08x\n", Quiddity.Lexicon.Lexicon.WordingHash(lex, Fed("11 \"text\"")));
        FromLexicon.Statistics(lex);
    }

    private void ProbeNouns()
    {
        Heading("nouns");
        const int AddPlural = Nouns.AddToLexiconNtopt + Nouns.WithPluralFormsNtopt;
        var n1 = Nouns.NewCommonNoun(m, Fed("blue box"), Lcon.NeuterGender, AddPlural, LexiconModule.NounMC, null, null);
        var n2 = Nouns.NewProperNoun(m, Fed("Blue Peter"), Lcon.MasculineGender, Nouns.AddToLexiconNtopt, LexiconModule.NounMC, null, null);
        var n3 = Nouns.NewCommonNoun(m, Fed("mouse"), Lcon.FeminineGender, AddPlural, LexiconModule.NounMC, null, null);
        var n4 = Nouns.NewCommonNoun(m, Wordings.EmptyWording, Lcon.NeuterGender, 0, LexiconModule.NounMC, null, null);
        Nouns.SupplyText(m, n4, Fed("wren"), null, Lcon.NeuterGender, Lcon.PluralNumber, Nouns.AddToLexiconNtopt);
        var n5 = Nouns.NewProperNoun(m, Fed("Blue"), Lcon.NeuterGender, AddPlural, LexiconModule.ExactNounMC, null, null);
        foreach (var n in new[] { n1, n2, n3, n4, n5 })
        {
            P("$z: subclass %d proper %d common %d sing <%W> pl <%W> incl-blue %d\n",
                n, Nouns.Subclass(n), Nouns.IsProper(n), Nouns.IsCommon(n),
                Nouns.Nominative(m, n, false), Nouns.Nominative(m, n, true),
                Nouns.NominativeSingularIncludes(m, n, w.Lexer.Word(Wordings.FirstWn(Fed("blue")))));
        }
        string[] probes = ["blue box", "blue boxes", "blue", "box", "mice", "the mouse", "Blue Peter", "peter", "wren", "Blue"];
        foreach (var probe in probes)
        {
            var wd = Fed(probe);
            var p = Quiddity.Lexicon.Lexicon.Retrieve(lex, LexiconModule.NounMC + LexiconModule.ExactNounMC, wd);
            Results("noun", LexiconModule.NounMC + LexiconModule.ExactNounMC, wd, p);
            if (p is not null)
            {
                var nu = Nouns.Disambiguate(m, p, false)!;
                P("  disambiguated: $z", nu.NounUsed);
                Nouns.WriteUsage(m, f.StdOut, nu);
                nu = Nouns.Disambiguate(m, p, true);
                if (nu is not null) P(" / common only: $z", nu.NounUsed);
                else P(" / common only: none");
                P("\n");
            }
            var q = Node.New(tool.S, Diagrams.UnparsedNounNt);
            Node.SetText(q, wd);
            Nouns.Recognise(m, q);
            Node.LogSubtree(tool.S, f.StdOut, q);
        }
    }

    private void ProbeAdjectives()
    {
        Heading("adjectives");
        var a1 = Adjectives.Declare(m, Fed("open"), null);
        var a2 = Adjectives.Declare(m, Fed("very heavy"), null);
        var a3 = Adjectives.Declare(m, Fed("open"), null);
        var a4 = Adjectives.Declare(m, Fed("empty"), null);
        P("same: %d %d\n", a1 == a3, a1 == a4);
        Adjectives.Write(m, f.StdOut, a1);
        P(" ");
        Adjectives.Write(m, f.StdOut, a2);
        P(" ");
        Adjectives.Write(m, f.StdOut, null);
        P("\n");
        Adjectives.TestAdjective(m, f.StdOut, Fed("tall"));
        P("\n");
        foreach (var probe in new[] { "open", "very heavy", "heavy", "empty", "tall", "closed" })
        {
            var adj = Adjectives.Parse(m, Fed(probe));
            P("adjective %s: ", probe);
            Adjectives.Write(m, f.StdOut, adj);
            if (adj is not null) P(" (lcon %d)", Adjectives.FromLcon(m, Stock.ToLcon(adj.InStock)) == adj);
            P("\n");
        }
    }

    private void ProbeNumbers()
    {
        Heading("numbers");
        foreach (var probe in new[] { "five", "5", "twelve", "thirteen", "-3", "fifth", "21st", "first", "0" })
        {
            Parse(nts.CardinalNumber, "<cardinal-number>", probe);
            Parse(nts.OrdinalNumber, "<ordinal-number>", probe);
            Parse(nts.CardinalNumberUnlimited, "<cardinal-number-unlimited>", probe);
        }
    }

    private void ProbeDeterminers()
    {
        Heading("determiners");
        string[] probes =
        [
            "all doors", "all of the doors", "not all doors", "not each door", "each door",
            "every man", "no door", "none of the doors", "some doors", "any door", "all but three doors",
            "all except 2 of the doors", "almost all doors", "almost no doors", "most of the people",
            "under half the people", "at least three doors", "at least 3", "at most four men",
            "exactly two men", "fewer than 5 apples", "not fewer than 5 apples", "less than six of the cats",
            "more than one door", "greater than 2 doors", "other than three doors", "three doors",
            "Three doors", "no one", "no one in particular", "the door", "not the door", "exactly",
        ];
        foreach (var probe in probes)
        {
            var wd = Fed(probe);
            var pp = -7;
            Quantifier? q = null;
            var x = Quantifiers.ParseAgainstText(m, wd, ref pp, ref q);
            P("%W: %d P %d ", wd, x, pp);
            Quantifiers.Log(m, f.StdOut, q, pp);
            if (q is not null)
            {
                P(" negation ");
                Quantifiers.Log(m, f.StdOut, Quantifiers.GetNegation(q), pp);
                P(" now %d assertions %d one-true %d", Quantifiers.IsNowAssertable(q),
                    Quantifiers.CanBeUsedInAssertions(q), Quantifiers.QuantRequiresAtLeastOneTrueCase(m, q, pp));
            }
            P("\n");
        }
    }

    private void ProbePronouns()
    {
        Heading("pronouns");
        string[] probes = ["he", "him", "they", "them", "it", "you", "i", "me", "my", "our", "your", "his", "her", "their", "its", "here", "she", "there"];
        Nonterminal[] list =
        [
            nts.AgentPronoun, nts.SubjectPronoun, nts.ObjectPronoun, nts.PossessivePronoun,
            nts.PossessiveFirstPerson, nts.PossessiveSecondPerson, nts.PossessiveThirdPerson, nts.HerePronoun,
        ];
        foreach (var probe in probes)
        {
            var wd = Fed(probe);
            P("%W:", wd);
            for (var j = 0; j < 8; j++)
            {
                if (w.Preform.ParseNtAgainstWordRange(list[j], wd) != 0)
                {
                    var pu = (PronounUsage)w.Nonterminals.MostRecentResultP!;
                    P(" [%d", j);
                    Pronouns.WriteUsage(m, f.StdOut, pu);
                    P("]");
                }
                else P(" [%d -]", j);
            }
            P("\n");
        }
        Pronouns.WriteUsage(m, f.StdOut, Pronouns.GetImplied(m)!);
        P("\n");
        P("article may be definite: %d %d\n",
            Articles.MayBeDefinite(m, (ArticleUsage?)Stock.FindInSws(m.ArticleSws!, w.Lexer.Word(Wordings.FirstWn(Fed("the"))))),
            Articles.MayBeDefinite(m, (ArticleUsage?)Stock.FindInSws(m.ArticleSws!, w.Lexer.Word(Wordings.FirstWn(Fed("an"))))));
        Articles.WriteLcon(m, f.StdOut, Stock.FirstFormInUsage(
            ((ArticleUsage)Stock.FindInSws(m.ArticleSws!, w.Lexer.Word(Wordings.FirstWn(Fed("some"))))!).Usage));
        P("\n");
    }

    private void ProbeOccurrences()
    {
        Heading("occurrences");
        string[] probes =
        [
            "for the third time", "the cat for the third time", "twice",
            "for only three times", "at most two turns", "for less than three turns", "at least once",
            "more than twice", "under 4 times", "over the second time", "for the second to fifth time",
            "for two to 4 turns", "thrice", "the third turn", "for 3 times", "the dog sleeps", "for times",
        ];
        var tps = new List<TimePeriod>();
        foreach (var probe in probes)
        {
            var wd = Fed(probe);
            var tp = Occurrence.Parse(m, wd);
            P("%W: ", wd);
            if (tp is not null)
            {
                P("$t op %d units %d length %d until %d used <%W> unused <%W> count %d\n", tp,
                    Occurrence.Operator(tp), Occurrence.Units(tp), Occurrence.Length(tp),
                    Occurrence.Until(tp), Occurrence.UsedWording(tp), Occurrence.UnusedWording(tp),
                    Occurrence.SortingCount(tp));
                tps.Add(tp);
            }
            else P("none\n");
        }
        foreach (var a in tps)
        {
            foreach (var b in tps) P("%d ", Occurrence.CompareSpecificity(a, b));
            P("%d %d\n", Occurrence.CompareSpecificity(a, null), Occurrence.CompareSpecificity(null, a));
        }
        P("%d %d %d %d\n", Occurrence.Operator(null), Occurrence.Units(null), Occurrence.Length(null), Occurrence.Until(null));
        for (var c = -2; c <= 3; c++)
        {
            Certainty.Write(f, f.StdOut, c);
            P("|");
        }
        P("\n");
    }

    private void ProbeVerbs()
    {
        Heading("verbs");
        VerbUsages.LogAll(m);
        foreach (var v in f.Memory.LoopOver<Verb>())
        {
            P("$w: base ", v);
            var vf = Verbs.BaseForm(v);
            if (vf is not null) Verbs.LogForm(m, vf);
            else P("none");
            P(" lcon %d\n", Verbs.FromLcon(m, Verbs.ToLcon(v)) == v);
            for (vf = v.FirstForm; vf is not null; vf = vf.NextForm)
            {
                P("  form ");
                Verbs.LogForm(m, vf);
                P(" inf <%A> pos <%A> neg <%A> special %d first-unspecial $y\n",
                    vf.InfinitiveReferenceText, vf.PosReferenceText, vf.NegReferenceText,
                    Verbs.HasSpecialMeanings(vf), Verbs.FirstUnspecialMeaningOfVerbForm(vf));
                for (var vs = vf.ListOfSenses; vs is not null; vs = vs.NextSense)
                {
                    P("    sense $y meaningless %d regular ", vs.Vm, VerbMeanings.IsMeaningless(vs.Vm));
                    var r = VerbMeanings.GetRegularMeaning(m, vs.Vm);
                    if (r is not null) P("%S", r.DebuggingLogName);
                    else P("-");
                    var smh = VerbMeanings.GetSpecialMeaning(vs.Vm);
                    P(" special %S (%d) reversed %d\n", Name(SpecialMeanings.GetName(smh)),
                        SpecialMeanings.GetMetadataN(smh), VerbMeanings.GetReversalStatusOfSmf(vs.Vm));
                }
            }
        }
        foreach (var vu in f.Memory.LoopOver<VerbUsage>())
        {
            VerbUsages.WriteUsage(m, f.StdOut, vu);
            var r = VerbUsages.GetRegularMeaning(m, vu, null, null);
            P(" voice %d tense %d negated %d foreign %d meaning %S\n", VerbUsages.GetVoice(vu),
                VerbUsages.GetTenseUsed(vu), VerbUsages.IsUsedNegatively(vu), VerbUsages.IsForeign(m, vu),
                Name(r?.DebuggingLogName));
        }
        for (var tier = m.FirstSearchTier; tier is not null; tier = tier.NextTier)
        {
            P("tier %d:", tier.Priority);
            for (var vu = tier.TierContents; vu is not null; vu = vu.NextWithinTier) P(" %A", vu.VuText);
            P("\n");
        }
        P("regular to be: ");
        VerbUsages.WriteUsage(m, f.StdOut, m.RegularToBe);
        P("\nnegated to be: ");
        VerbUsages.WriteUsage(m, f.StdOut, m.NegatedToBe);
        P("\n");
        foreach (var prep in f.Memory.LoopOver<Preposition>())
            P("$p length %d\n", prep, Prepositions.Length(prep));
        var ov = Verbs.NewOperatorVerb(m, VerbMeanings.Regular(m, tool.FindRel(Fed("KNOWS"))));
        P("operator verb $w: ", ov);
        Verbs.LogForm(m, ov.FirstForm!);
        P("\n");
        foreach (var smh in f.Memory.LoopOver<SpecialMeaningHolder>())
            P("special %S generic %d\n", SpecialMeanings.GetName(smh), SpecialMeanings.Is(smh, m.GenericSmfFunction));
        P("special <combines>: %S\n", SpecialMeanings.GetName(SpecialMeanings.FindFromWording(m, Fed("combines"))));
        P("special <nope>: %S\n", Name(SpecialMeanings.GetName(SpecialMeanings.FindFromWording(m, Fed("nope")))));

        string[] probes =
        [
            "is", "is not", "are", "carries", "carry", "does not carry", "carried",
            "has been", "was carried", "is carried by", "had", "will carry", "knows", "known", "greets",
            "is on", "is under", "be", "know", "Carries", "combines",
        ];
        (Nonterminal Nt, string Name)[] list =
        [
            (nts.NonimperativeVerb, "<nonimperative-verb>"), (nts.CopularVerb, "<copular-verb>"),
            (nts.NegatedNoncopularVerbPresent, "<negated-noncopular-verb-present>"),
            (nts.UniversalVerb, "<universal-verb>"), (nts.NegatedVerb, "<negated-verb>"),
            (nts.PastTenseVerb, "<past-tense-verb>"), (nts.AdaptiveVerb, "<adaptive-verb>"),
            (nts.AdaptiveVerbInfinitive, "<adaptive-verb-infinitive>"),
            (nts.InstanceOfVerb, "<instance-of-verb>"),
            (nts.InstanceOfInfinitiveForm, "<instance-of-infinitive-form>"),
            (nts.ModalVerb, "<modal-verb>"), (nts.Preposition, "<preposition>"),
            (nts.CopularPreposition, "<copular-preposition>"),
            (nts.PermittedPreposition, "<permitted-preposition>"),
        ];
        var k = 0;
        foreach (var vc in f.Memory.LoopOver<VerbConjugation>())
            if (k++ % 2 == 0) vc.InstanceOfVerb = true;
        foreach (var probe in probes)
        {
            var text = probe + " the table";
            for (var j = 0; j < 14; j++) ParseR(list[j].Nt, list[j].Name, text, j >= 6 && j < 11);
            for (var j = 6; j < 11; j++) Parse(list[j].Nt, list[j].Name, probe);
        }
    }

    private void ProbeNounPhrases()
    {
        Heading("noun phrases");
        m.PermittedVerb = m.CopularVerb;
        string[] probes =
        [
            "the box", "a box", "some boxes", "Beth", "An Apple", "the box and the bag",
            "the box, the bag and an apple", "the box, the bag, and an apple", "a box or a bag", "here", "they",
            "a container called the bin", "a box with capacity 2 and colour red", "a box with capacity 2, colour red",
            "a kind of container", "kinds of person", "worn", "carried", "initially carried", "on the table",
            "on the table and under the bed", "it with action", "a box having (b) carry", "under", "thing",
            "something carried", "running fast", "(the box) and the bag", "a box called (Fred) with weight 3",
        ];
        (Nonterminal Nt, string Name)[] list =
        [
            (nts.NpUnparsed, "<np-unparsed>"), (nts.NpArticled, "<np-articled>"),
            (nts.NpPronounOrArticled, "<np-pronoun-or-articled>"),
            (nts.NpArticledList, "<np-articled-list>"), (nts.NpAlternativeList, "<np-alternative-list>"),
            (nts.NpAsSubject, "<np-as-subject>"), (nts.NpAsObject, "<np-as-object>"),
            (nts.NpKindPhrase, "<np-kind-phrase>"), (nts.NpExistential, "<np-existential>"),
        ];
        foreach (var probe in probes)
            for (var j = 0; j < 9; j++) ParseTree(list[j].Nt, list[j].Name, probe);
        var raw = Diagrams.NewUnparsedNoun(m, Fed("the big box"))!;
        NounPhrases.AnnotateByArticles(m, raw);
        Node.LogSubtree(tool.S, f.StdOut, raw);
        var possession = (Rel)m.VerbMeaningPossession!;
        P("possessive: %d\n", Diagrams.IsPossessiveRelationship(m,
            Diagrams.NewRelationship(m, Fed("with"), possession, Diagrams.NewUnparsedNoun(m, Fed("x")))));
        P("possessive: %d\n", Diagrams.IsPossessiveRelationship(m,
            Diagrams.NewRelationship(m, Fed("with"), possession.Reversed, Diagrams.NewUnparsedNoun(m, Fed("x")))));
    }

    private void ProbeSentences()
    {
        Heading("sentences");
        tool.TraceDiagramsMode = true;
        string[] probes =
        [
            "Beth is a sailor for the third time", "Anna usually carries the table",
            "Anna carries the table rarely", "Usually Anna rarely carries the table",
            "Charles has been carrying the Ming vase twice", "The table is not carried by Beth",
            "Combine the man with the woman", "There is a woman who carries the table",
            "Beth greets the sailor", "a sailor who knows Beth is on the table",
            "Beth is a woman called Bee", "The description of the table is on the man",
        ];
        foreach (var probe in probes)
        {
            var wd = Fed(probe);
            P("-- %W\n", wd);
            ParseR(nts.Sentence, "<sentence>", probe, false);
            ParseR(nts.SentenceWithoutOccurrences, "<sentence-without-occurrences>", probe, false);
        }
        tool.TraceDiagramsMode = false;
    }
}
