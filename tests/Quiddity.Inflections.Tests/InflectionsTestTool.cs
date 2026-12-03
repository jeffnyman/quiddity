// Ported from Inform 7: services/inflections-test/Chapter 1/Program Control.w and Unit Tests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Words;

namespace Quiddity.Inflections.Tests;

/// <summary>
/// Upstream's <c>inflections-test</c> tool: each <c>-test-X</c> switch loads the
/// grammar and runs one unit test over the words of a file.
/// </summary>
internal sealed class InflectionsTestTool
{
    private InflectionsTestTool(FoundationModule f, WordsModule w, InflectionsModule m)
    {
        F = f;
        W = w;
        M = m;
    }

    public FoundationModule F { get; }

    public WordsModule W { get; }

    public InflectionsModule M { get; }

    /// <summary>Starts the modules as upstream's <c>main</c> does, writing standard output and error to <paramref name="output"/>.</summary>
    public static InflectionsTestTool Start(TextStream output)
    {
        var f = new FoundationModule(output, output, new ToolIdentity("inflections-test", "inflections-test", "", "", ""));
        var nts = new InflectionsNonterminals();
        var w = new WordsModule(f, nts.Register);
        var m = new InflectionsModule(w, nts);
        return new InflectionsTestTool(f, w, m);
    }

    /// <summary>Upstream's <c>Main::load</c> and <c>Main::load_other</c>, given the grammar file to read.</summary>
    public void Load(string preform) => W.LoadPreform.Load(Filenames.FromText(Str.Literal(preform)), null);

    /// <summary>Runs the unit test for switch <c>-test-<paramref name="name"/></c> on the file <paramref name="arg"/>.</summary>
    public void Run(string name, string arg)
    {
        switch (name)
        {
            case "adjectives": TestAdjectives(arg); break;
            case "articles": TestArticles(arg); break;
            case "declensions": TestDeclensions(arg); break;
            case "participles": TestParticiples(arg); break;
            case "plurals": TestPlurals(arg); break;
            case "verbs": TestVerbs(arg); break;
            default: throw new ArgumentException("no such test: " + name, nameof(name));
        }
    }

    /// <summary>Feeds the file into the lexer, and returns its words other than paragraph breaks, or null if it cannot be opened.</summary>
    private IEnumerable<int>? Words(string arg)
    {
        var sf = W.TextFromFiles.FeedIntoLexer(Filenames.FromText(Str.Literal(arg)), null);
        if (sf is null)
        {
            F.Print("File has failed to open\n");
            return null;
        }
        return sf.TextRead.WordNumbers().Where(i => W.Lexer.Word(i) != W.Vocabulary.ParBreakV);
    }

    public void TestAdjectives(string arg)
    {
        var words = Words(arg);
        if (words is null) return;
        foreach (var i in words)
        {
            var wd = Wordings.OneWord(i);
            F.Print("%W --> ", wd);
            F.Print("comparative: %W, ", Grading.MakeComparative(M, wd, DefaultLanguage.Get(M, null)));
            F.Print("superlative: %W, ", Grading.MakeSuperlative(M, wd, DefaultLanguage.Get(M, null)));
            F.Print("quiddity: %W\n", Grading.MakeQuiddity(M, wd, DefaultLanguage.Get(M, null)));
        }
    }

    public void TestArticles(string arg)
    {
        var words = Words(arg);
        if (words is null) return;
        foreach (var i in words)
        {
            var wd = Wordings.OneWord(i);
            var t = Str.New();
            F.WriteTo(t, "%W", wd);
            var at = Str.New();
            ArticleInflection.PrefaceByArticle(M, at, t, DefaultLanguage.Get(M, null));
            F.Print("%S --> %S\n", t, at);
        }
    }

    public void TestDeclensions(string arg)
    {
        var mV = W.Vocabulary.EntryForText("m");
        var fV = W.Vocabulary.EntryForText("f");
        var nV = W.Vocabulary.EntryForText("n");
        var words = Words(arg);
        if (words is null) return;
        var pw = W.Feeds.FeedText(Str.Literal("der"));
        var gen = Lcon.NeuterGender;
        foreach (var i in words)
        {
            if (W.Lexer.Word(i) == mV) { gen = Lcon.MasculineGender; continue; }
            if (W.Lexer.Word(i) == fV) { gen = Lcon.FeminineGender; continue; }
            if (W.Lexer.Word(i) == nV) { gen = Lcon.NeuterGender; continue; }
            var wd = Wordings.OneWord(i);
            var d = Declensions.OfNoun(M, wd, DefaultLanguage.Get(M, null), gen, Lcon.SingularNumber);
            var ad = Declensions.OfArticle(M, pw, DefaultLanguage.Get(M, null), gen, Lcon.SingularNumber);
            F.Print("%W --> ", wd);
            Declensions.Writer(M, F.StdOut, d, ad);
            d = Declensions.OfNoun(M, wd, DefaultLanguage.Get(M, null), gen, Lcon.PluralNumber);
            ad = Declensions.OfArticle(M, pw, DefaultLanguage.Get(M, null), gen, Lcon.PluralNumber);
            F.Print("pl --> ");
            Declensions.Writer(M, F.StdOut, d, ad);
            F.Print("\n");
        }
    }

    public void TestParticiples(string arg)
    {
        var words = Words(arg);
        if (words is null) return;
        foreach (var i in words)
        {
            var wd = Wordings.OneWord(i);
            F.Print("%W --> %W\n", wd, PastParticiples.PasturiseWording(M, wd));
        }
    }

    public void TestPlurals(string arg)
    {
        var words = Words(arg);
        if (words is null) return;
        foreach (var i in words)
        {
            var wd = Wordings.OneWord(i);
            var g = Str.New();
            F.WriteTo(g, "%W", wd);
            var asagig = Str.New();
            Pluralisation.Regular(M, asagig, g, DefaultLanguage.Get(M, null));
            F.Print("%S --> %S\n", g, asagig);
        }
    }

    public void TestVerbs(string arg)
    {
        var words = Words(arg);
        if (words is null) return;
        var c = 0;
        foreach (var i in words)
        {
            var wd = Wordings.OneWord(i);
            if (c++ < 10)
            {
                F.Print("Verb %W -->\n", wd);
                var t = Str.New();
                Conjugation.Test(M, t, wd, DefaultLanguage.Get(M, null));
                Regexp.Replace(t, "%^", "\n", Regexp.RepRepeating);
                F.Print("%S\n", t);
            }
            else
            {
                Conjugation.TestParticiple(M, F.StdOut, wd);
            }
        }
    }
}
