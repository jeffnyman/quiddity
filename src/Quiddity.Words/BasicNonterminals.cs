// Ported from Inform 7, words module: Chapter 4/Basic Nonterminals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Words;

/// <summary>The words module's own nonterminals, which are useful in grammar of every kind.</summary>
public sealed class BasicNonterminals(WordsModule w)
{
    /// <summary><c>&lt;preform-nonterminal&gt;</c>: the name of a nonterminal, whose result pointer is that nonterminal.</summary>
    public Nonterminal PreformNonterminal { get; private set; } = null!;

    /// <summary><c>&lt;if-start-of-paragraph&gt;</c>: matches no words, at the start of a paragraph.</summary>
    public Nonterminal IfStartOfParagraph { get; private set; } = null!;

    /// <summary><c>&lt;if-not-cap&gt;</c>: matches no words, before a word not unexpectedly in upper case.</summary>
    public Nonterminal IfNotCap { get; private set; } = null!;

    /// <summary><c>&lt;balanced-text&gt;</c>: text whose brackets and braces balance.</summary>
    public Nonterminal BalancedText { get; private set; } = null!;

    /// <summary><c>&lt;list-comma-division&gt;</c>: text divided by a comma.</summary>
    public Nonterminal ListCommaDivision { get; private set; } = null!;

    /// <summary><c>&lt;any-integer&gt;</c>: a literal number, whose result is its value.</summary>
    public Nonterminal AnyInteger { get; private set; } = null!;

    /// <summary><c>&lt;quoted-text&gt;</c>: double-quoted text, whose result is its word number.</summary>
    public Nonterminal QuotedText { get; private set; } = null!;

    /// <summary><c>&lt;quoted-text-with-subs&gt;</c>: double-quoted text containing substitutions.</summary>
    public Nonterminal QuotedTextWithSubs { get; private set; } = null!;

    /// <summary><c>&lt;quoted-text-without-subs&gt;</c>: double-quoted text with no substitutions.</summary>
    public Nonterminal QuotedTextWithoutSubs { get; private set; } = null!;

    /// <summary><c>&lt;empty-text&gt;</c>: the empty text <c>""</c>.</summary>
    public Nonterminal EmptyText { get; private set; } = null!;

    internal void Register(Nonterminals nts)
    {
        PreformNonterminal = nts.InternalNonterminal("<preform-nonterminal>", PreformNonterminalR, 1, 1);
        IfStartOfParagraph = nts.InternalNonterminal("<if-start-of-paragraph>", IfStartOfParagraphR, 0, 0);
        IfNotCap = nts.InternalNonterminal("<if-not-cap>", IfNotCapR, 0, 0);
        BalancedText = nts.RegisterNonterminal("<balanced-text>", PassProductionNumber);
        ListCommaDivision = nts.RegisterNonterminal("<list-comma-division>", PassProductionNumber);
        AnyInteger = nts.InternalNonterminal("<any-integer>", AnyIntegerR, 1, 1);
        QuotedText = nts.InternalNonterminal("<quoted-text>", QuotedTextR, 1, 1);
        QuotedTextWithSubs = nts.InternalNonterminal("<quoted-text-with-subs>", QuotedTextWithSubsR, 1, 1);
        QuotedTextWithoutSubs = nts.InternalNonterminal("<quoted-text-without-subs>", QuotedTextWithoutSubsR, 1, 1);
        EmptyText = nts.InternalNonterminal("<empty-text>", EmptyTextR, 1, 1);
    }

    /// <summary>The compositor of a nonterminal with no actions: the result is the production number.</summary>
    public static int PassProductionNumber(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        x = r[0];
        return 1;
    }

    private int PreformNonterminalR(Wording wd, ref int x, ref object? xp)
    {
        var nt = w.Nonterminals.Detect(w.Lexer.Word(Wordings.FirstWn(wd)));
        if (nt is not null)
        {
            xp = nt;
            return 1;
        }
        return 0;
    }

    private int IfStartOfParagraphR(Wording wd, ref int x, ref object? xp)
    {
        var w1 = Wordings.FirstWn(wd);
        if (w1 == 0 || w.Lexer.CompareWord(w1 - 1, w.Vocabulary.ParBreakV)) return 1;
        return 0;
    }

    private int IfNotCapR(Wording wd, ref int x, ref object? xp)
    {
        var w1 = Wordings.FirstWn(wd);
        if (!w.Word.UnexpectedlyUpperCase(w1)) return 1;
        return 0;
    }

    private int AnyIntegerR(Wording wd, ref int x, ref object? xp)
    {
        if (w.Vocabulary.TestFlags(Wordings.FirstWn(wd), Vocabulary.NumberMC) != 0)
        {
            x = Vocabulary.GetLiteralNumberValue(w.Lexer.Word(Wordings.FirstWn(wd))!);
            return 1;
        }
        return 0;
    }

    private int QuotedTextR(Wording wd, ref int x, ref object? xp)
    {
        if (Wordings.Nonempty(wd) &&
            w.Vocabulary.TestFlags(Wordings.FirstWn(wd), Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0)
        {
            x = Wordings.FirstWn(wd);
            return 1;
        }
        return 0;
    }

    private int QuotedTextWithSubsR(Wording wd, ref int x, ref object? xp)
    {
        if (Wordings.Nonempty(wd) && w.Vocabulary.TestFlags(Wordings.FirstWn(wd), Vocabulary.TextWithSubsMC) != 0)
        {
            x = Wordings.FirstWn(wd);
            return 1;
        }
        return 0;
    }

    private int QuotedTextWithoutSubsR(Wording wd, ref int x, ref object? xp)
    {
        if (Wordings.Nonempty(wd) && w.Vocabulary.TestFlags(Wordings.FirstWn(wd), Vocabulary.TextMC) != 0)
        {
            x = Wordings.FirstWn(wd);
            return 1;
        }
        return 0;
    }

    private int EmptyTextR(Wording wd, ref int x, ref object? xp)
    {
        if (Wordings.Nonempty(wd) && w.Word.CompareByStrcmp(Wordings.FirstWn(wd), "\"\""))
        {
            x = Wordings.FirstWn(wd);
            return 1;
        }
        return 0;
    }
}
