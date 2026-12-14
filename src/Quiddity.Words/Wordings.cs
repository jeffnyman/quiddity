// Ported from Inform 7, words module: Chapter 3/Wordings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>
/// A contiguous run of words in the lexer's word array, from <see cref="First"/> to
/// <see cref="Last"/> inclusive (upstream's <c>wording</c>, with fields
/// <c>word_A</c> and <c>word_B</c>). It is empty if <see cref="First"/> is negative
/// or <see cref="Last"/> is before it.
/// </summary>
public readonly record struct Wording(int First, int Last)
{
    /// <summary>The word numbers in the wording, in order (upstream's <c>LOOP_THROUGH_WORDING</c>).</summary>
    public IEnumerable<int> WordNumbers()
    {
        if (First >= 0)
            for (var i = First; i <= Last; i++)
                yield return i;
    }
}

/// <summary>
/// Operations on wordings (upstream's <c>Wordings::</c>). Those which only do
/// arithmetic on word numbers are static; those which look at the words themselves
/// need the lexer, so are instance methods on <see cref="WordsModule.Wordings"/>.
/// </summary>
public sealed class Wordings(WordsModule w)
{
    /// <summary>Upstream's <c>EMPTY_WORDING</c>.</summary>
    public static readonly Wording EmptyWording = new(-1, -1);

    /// <summary>Upstream's <c>STRING_TOLERANCE_LIMIT</c>, the longest quoted text written in full by <c>%&lt;W</c>.</summary>
    public const int StringToleranceLimit = 70;

    public static Wording New(int a, int b) => new(a, b);

    public static Wording OneWord(int a) => new(a, a);

    public static Wording UpTo(Wording w, int lastWn) => Empty(w) ? w : w with { Last = lastWn };

    public static Wording From(Wording w, int firstWn) => Empty(w) ? w : w with { First = firstWn };

    public static int Length(Wording w) => Empty(w) ? 0 : w.Last - w.First + 1;

    /// <summary>The number of words at the top level, that is, outside brackets and braces.</summary>
    public int PhrasualLength(Wording wd)
    {
        if (Empty(wd)) return 0;
        int bl = 0, n = 0;
        foreach (var i in wd.WordNumbers())
        {
            var ve = w.Lexer.Word(i);
            if (ve == w.Vocabulary.OpenBracketV || ve == w.Vocabulary.OpenBraceV) bl++;
            if (ve == w.Vocabulary.CloseBracketV || ve == w.Vocabulary.CloseBraceV) bl--;
            if (bl == 0) n++;
        }
        return n;
    }

    public static int FirstWn(Wording w) => w.First;

    public static int LastWn(Wording w) => w.Last;

    public static int Delta(Wording w1, Wording w2) => w1.First - w2.First;

    public static Wording Truncate(Wording w, int max) => Length(w) > max ? w with { Last = w.First + max - 1 } : w;

    public static Wording FirstWord(Wording w) => Empty(w) ? EmptyWording : w with { Last = w.First };

    public static Wording LastWord(Wording w) => Empty(w) ? EmptyWording : w with { First = w.Last };

    public static Wording TrimFirstWord(Wording w)
    {
        if (Empty(w)) return EmptyWording;
        w = w with { First = w.First + 1 };
        return w.First > w.Last ? EmptyWording : w;
    }

    public static Wording TrimLastWord(Wording w)
    {
        if (Empty(w)) return EmptyWording;
        w = w with { Last = w.Last - 1 };
        return w.First > w.Last ? EmptyWording : w;
    }

    public static Wording TrimBothEnds(Wording w)
    {
        if (Empty(w)) return EmptyWording;
        w = new Wording(w.First + 1, w.Last - 1);
        return w.First > w.Last ? EmptyWording : w;
    }

    /// <summary>The smallest wording containing both.</summary>
    public static Wording Union(Wording w1, Wording w2)
    {
        if (Empty(w1)) return w2;
        if (Empty(w2)) return w1;
        var a = w1.First; if (a > w2.First) a = w2.First;
        var b = w1.Last; if (b < w2.Last) b = w2.Last;
        return New(a, b);
    }

    public static bool Within(Wording small, Wording big) =>
        Nonempty(small) && Nonempty(big) && small.First >= big.First && small.Last <= big.Last;

    public SourceLocation Location(Wording wd) => w.Lexer.WordLocation(wd.First);

    public static bool Empty(Wording w) => !(w.First >= 0 && w.Last >= w.First);

    public static bool Nonempty(Wording w) => w.First >= 0 && w.Last >= w.First;

    /// <summary>Whether two wordings are the same words of source, not merely the same text.</summary>
    public static bool Eq(Wording w1, Wording w2) => w1.First == w2.First && w1.Last == w2.Last;

    /// <summary>Whether two wordings have the same text, ignoring case.</summary>
    public bool Match(Wording w1, Wording w2) =>
        w1.First >= 0 && w1.Last >= 0 && MatchInner(w1.First, w1.Last, w2.First, w2.Last);

    public bool StartsWith(Wording wd, Wording s) =>
        Nonempty(wd) && Nonempty(s) && Length(wd) >= Length(s) &&
        MatchInner(wd.First, wd.First + s.Last - s.First, s.First, s.Last);

    public bool MatchInner(int w1, int w2, int w3, int w4)
    {
        if (w4 - w3 != w2 - w1) return false;
        if (w1 < 0 || w3 < 0) return false;
        for (var j = 0; j <= w2 - w1; j++)
            if (!w.Lexer.CompareWords(w1 + j, w3 + j)) return false;
        return true;
    }

    /// <summary>Whether two wordings have the same text, case-sensitively.</summary>
    public bool MatchCs(Wording w1, Wording w2) =>
        w1.First >= 0 && w1.Last >= 0 && MatchCsInner(w1.First, w1.Last, w2.First, w2.Last);

    public bool MatchCsInner(int w1, int w2, int w3, int w4)
    {
        if (w4 - w3 != w2 - w1) return false;
        if (w1 < 0 || w3 < 0) return false;
        for (var j = 0; j <= w2 - w1; j++)
            if (!w.Lexer.CompareWordsCs(w1 + j, w3 + j)) return false;
        return true;
    }

    /// <summary>As <see cref="Match"/>, but quoted texts match if their raw texts are identical.</summary>
    public bool MatchPerhapsQuoted(Wording a, Wording b)
    {
        int w1 = a.First, w2 = a.Last, w3 = b.First, w4 = b.Last;
        if (w4 - w3 != w2 - w1) return false;
        if (w1 < 0 || w3 < 0) return false;
        for (var j = 0; j <= w2 - w1; j++)
        {
            if (!w.Lexer.CompareWords(w1 + j, w3 + j))
            {
                if (w.Vocabulary.TestFlags(w1 + j, Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0 &&
                    w.Vocabulary.TestFlags(w3 + j, Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0 &&
                    Wide.Cmp(w.Lexer.WordRawText(w1 + j).AsSpan(), w.Lexer.WordRawText(w3 + j).AsSpan()) == 0)
                    continue;
                return false;
            }
        }
        return true;
    }

    /// <summary>Compares the (normalized) texts word by word, then by length, in the manner of <c>strcmp</c>.</summary>
    public int Strcmp(Wording x, Wording y)
    {
        int x1 = x.First, x2 = x.Last, y1 = y.First, y2 = y.Last;
        if (x1 < 0) return y1 < 0 ? 0 : -1;
        if (y1 < 0) return 1;
        int l1 = x2 - x1 + 1;
        int l2 = y2 - y1 + 1;
        for (var n = 0; n < l1 && n < l2; n++)
        {
            var delta = Wide.Cmp(w.Lexer.WordText(x1 + n).AsSpan(), w.Lexer.WordText(y1 + n).AsSpan());
            if (delta != 0) return delta;
        }
        return l1 - l2;
    }

    public bool PairedBrackets(Wording wd) =>
        w.Lexer.Word(FirstWn(wd)) == w.Vocabulary.OpenBracketV &&
        w.Lexer.Word(LastWn(wd)) == w.Vocabulary.CloseBracketV &&
        !MismatchedBrackets(TrimBothEnds(wd));

    public bool MismatchedBrackets(Wording wd)
    {
        var bl = 0;
        foreach (var i in wd.WordNumbers())
        {
            var ve = w.Lexer.Word(i);
            if (ve == w.Vocabulary.OpenBracketV || ve == w.Vocabulary.OpenBraceV) bl++;
            if (ve == w.Vocabulary.CloseBracketV || ve == w.Vocabulary.CloseBraceV) bl--;
            if (bl < 0) return true;
        }
        return bl != 0;
    }

    public bool TopLevelComma(Wording wd)
    {
        var bl = 0;
        foreach (var i in wd.WordNumbers())
        {
            var ve = w.Lexer.Word(i);
            if (ve == w.Vocabulary.OpenBracketV || ve == w.Vocabulary.OpenBraceV) bl++;
            if (ve == w.Vocabulary.CloseBracketV || ve == w.Vocabulary.CloseBraceV) bl--;
            if (bl == 0 && ve == w.Vocabulary.CommaV) return true;
        }
        return false;
    }

    /// <summary>The last word of the first line of formatted text, or -1 if the wording is empty.</summary>
    public int LastWordOfFormattedText(Wording wd, bool tabFlag)
    {
        if (Empty(wd)) return -1;
        if (Length(wd) == 1) return FirstWn(wd);
        foreach (var i in wd.WordNumbers())
            if (i > FirstWn(wd))
                if ((tabFlag && w.Lexer.BreakBefore(i) == '\t') ||
                    w.Lexer.IndentationLevel(i) > 0 ||
                    w.Lexer.BreakBefore(i) == '\n')
                    return i - 1;
        return LastWn(wd);
    }

    /// <summary>The <c>%W</c> writer, with modifiers <c>-</c>, <c>+</c>, <c>&lt;</c> and <c>~</c>.</summary>
    public void Writer(TextStream output, string formatString, object? data)
    {
        var wd = (Wording)data!;
        var f = w.Foundation;
        switch (formatString[0])
        {
            case 'W':
            case '-':
                foreach (var j in wd.WordNumbers())
                {
                    f.WriteTo(output, "%N", j);
                    if (j < LastWn(wd)) f.WriteTo(output, " ");
                }
                break;
            case '+':
                foreach (var j in wd.WordNumbers())
                {
                    f.WriteTo(output, "%<N", j);
                    var space = false;
                    if (j < LastWn(wd))
                    {
                        space = true;
                        if (w.Lexer.CompareWord(j + 1, w.Vocabulary.CommaV)) space = false;
                        if (w.Lexer.CompareWord(j + 1, w.Vocabulary.ColonV)) space = false;
                        if (w.Lexer.CompareWord(j + 1, w.Vocabulary.CloseBracketV)) space = false;
                    }
                    if (w.Lexer.CompareWord(j, w.Vocabulary.OpenBracketV)) space = false;
                    if (space) f.WriteTo(output, " ");
                }
                break;
            case '<':
                WriteAbbreviated(output, wd);
                break;
            case '~':
                foreach (var j in wd.WordNumbers())
                {
                    var str = w.Lexer.WordRawText(j);
                    if (j > FirstWn(wd)) f.WriteTo(output, " ");
                    for (var k = 0; str[k] != 0; k++)
                    {
                        var c = str[k];
                        switch (c)
                        {
                            case '@': f.WriteTo(output, "@@"); break;
                            case '"': f.WriteTo(output, "~"); break;
                            case '^': f.WriteTo(output, "[cr]"); break;
                            case '\\': f.WriteTo(output, "[backslash]"); break;
                            default: Streams.PutC(c, output); break;
                        }
                    }
                }
                break;
            default:
                InternalErrorException.Raise("bad %W modifier", "services/words-module/Chapter 3/Wordings.w", 355);
                break;
        }
    }

    private void WriteAbbreviated(TextStream output, Wording wd)
    {
        var f = w.Foundation;
        var v = w.Vocabulary;
        if (Empty(wd))
        {
            f.WriteTo(output, "<no text>");
            return;
        }
        foreach (var i in wd.WordNumbers())
        {
            var space = true;
            if (i == FirstWn(wd)) space = false;
            else
            {
                if (w.Lexer.CompareWord(i, v.CommaV)) space = false;
                if (w.Lexer.CompareWord(i, v.ColonV)) space = false;
                if (w.Lexer.CompareWord(i, v.SemicolonV)) space = false;
                if (w.Lexer.CompareWord(i, v.CloseBraceV)) space = false;
                if (w.Lexer.CompareWord(i, v.CloseBracketV)) space = false;
                if (w.Lexer.CompareWord(i - 1, v.OpenBraceV)) space = false;
                if (w.Lexer.CompareWord(i - 1, v.OpenBracketV)) space = false;
            }
            if (space) f.WriteTo(output, " ");
            var p = w.Lexer.WordRawText(i);
            var l = p.Length;
            if (l > StringToleranceLimit + 5)
            {
                for (var j = 0; j < StringToleranceLimit / 2; j++) Streams.PutC(p[j], output);
                f.WriteTo(output, " [...] ");
                for (var j = StringToleranceLimit / 2; j > 0; j--) Streams.PutC(p[l - j], output);
            }
            else
            {
                f.WriteTo(output, "%w", p);
            }
            if (i >= FirstWn(wd) + 1 && w.Lexer.CompareWord(i - 1, v.OpenI6V))
                f.WriteTo(output, "-)");
        }
    }
}
