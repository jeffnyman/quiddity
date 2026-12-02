// Ported from Inform 7: services/words-test/Chapter 1/Unit Tests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Words.Tests;

/// <summary>
/// Upstream's <c>words-test</c> tool: <c>-test-lexer</c>, <c>-test-tokeniser</c> and
/// <c>-test-preform</c>. (Upstream's tool also starts the literate module, whose start
/// does nothing.)
/// </summary>
internal sealed class WordsUnitTests(FoundationModule f, WordsModule w, WordsTestGrammar grammar)
{
    private const uint SpottedMC = 0x00010000;

    public void TestLexer(string arg)
    {
        var file = Filenames.FromText(Str.Literal(arg));
        var sf = w.TextFromFiles.FeedIntoLexerExpanding(file, null);
        if (sf is null)
        {
            f.Print("File has failed to open\n");
            return;
        }
        f.Print("File contained %d lexer words\nWord counted at %d\n",
            Wordings.Length(sf.TextRead), sf.WordsOfSource);
        var c = 0;
        foreach (var wn in sf.TextRead.WordNumbers())
        {
            var ve = w.Lexer.Word(wn);
            if (ve is not null && Vocabulary.TestVFlags(ve, SpottedMC) == 0)
            {
                f.Print("%w ", ve.Exemplar);
                Vocabulary.SetFlags(ve, SpottedMC);
                c++;
            }
        }
        f.Print("\n");
        f.Print("File contained %d distinct words\n", c);
        f.Print("\n");
        var n = 0;
        foreach (var wn in sf.TextRead.WordNumbers())
            f.Print("%04d: %w\n", n++, w.Lexer.WordText(wn));
        f.Print("\n");
    }

    public void TestTokeniser(string arg)
    {
        var file = Filenames.FromText(Str.Literal(arg));
        var sf = w.TextFromFiles.FeedIntoLexerExpanding(file, null);
        if (sf is null)
        {
            f.Print("File has failed to open\n");
            return;
        }
        var n = 0;
        foreach (var wn in sf.TextRead.WordNumbers())
            f.Print("%04d: %w\n", n++, w.Lexer.WordText(wn));
        f.Print("\n");
    }

    public void TestPreform(string arg, string syntaxPreform)
    {
        w.LoadPreform.Load(Filenames.FromText(Str.Literal(syntaxPreform)), null);

        var file = Filenames.FromText(Str.Literal(arg));
        var sf = w.TextFromFiles.FeedIntoLexer(file, null);
        if (sf is null)
        {
            f.Print("File has failed to open\n");
            return;
        }
        var text = sf.TextRead;
        if (text.First < 0) return;
        for (var i = text.First; i <= text.Last; i++)
        {
            if (w.Lexer.Word(i) == w.Vocabulary.ParBreakV) continue;
            var j = i;
            while (j <= Wordings.LastWn(text) && w.Lexer.Word(j) != w.Vocabulary.ParBreakV) j++;
            var wd = Wordings.New(i, j - 1);
            i = j - 1;
            f.Print("command: %W: ", wd);
            if (w.Preform.ParseNtAgainstWordRange(grammar.Text, wd) == 0) f.Print("Failed Preform\n");
        }
    }
}

/// <summary>The nonterminals of <c>words-test</c>'s Unit Tests section, with their actions.</summary>
internal sealed class WordsTestGrammar(FoundationModule f)
{
    /// <summary>The words module, which exists only once the nonterminals are registered.</summary>
    public WordsModule? Words { get; set; }

    public Nonterminal Text { get; private set; } = null!;

    public Nonterminal Declaration { get; private set; } = null!;

    public Nonterminal Dominion { get; private set; } = null!;

    public void Register(Nonterminals nts)
    {
        Text = nts.RegisterNonterminal("<text>", TextC);
        Declaration = nts.RegisterNonterminal("<declaration>", DeclarationC);
        Dominion = nts.RegisterNonterminal("<dominion>", BasicNonterminals.PassProductionNumber);
    }

    private int TextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0:
                x = 1;
                f.Print("Invading %+W\n", Text.GetRW(1));
                break;
            case 1:
                x = 1;
                f.Print("It is now %d.\n", r[1]);
                break;
            case 2:
                x = 1;
                f.Print("Attention: %w.\n", Words!.Lexer.WordText(r[1]));
                break;
            case 3:
                x = 1;
                f.Print("Dominion %d now independent\n", r[1]);
                break;
            case 4:
                x = 0;
                f.Print("Unknown command\n");
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }

    private static int DeclarationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0:
                x = r[1];
                xp = rp[1];
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }
}
