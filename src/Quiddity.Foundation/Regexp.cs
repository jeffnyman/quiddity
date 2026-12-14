// Ported from inweb, foundation module: Chapter 4/Pattern Matching.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;

namespace Quiddity.Foundation;

/// <summary>The texts captured by a successful <see cref="Regexp.Match"/> (upstream's <c>match_results</c>).</summary>
public sealed class MatchResults
{
    /// <summary>How many bracketed subexpressions can be captured.</summary>
    public const int MaxBracketedSubexpressions = 5;

    /// <summary>The number of bracketed subexpressions captured by the latest match.</summary>
    public int NoMatchedTexts { get; internal set; }

    /// <summary>The captured texts, numbered from 0 (upstream's <c>mr.exp</c>).</summary>
    public TextStream?[] Exp { get; } = new TextStream?[MaxBracketedSubexpressions];

    /// <summary>The position in the matched text at which each capture began, or -1.</summary>
    public int[] ExpAt { get; } = [-1, -1, -1, -1, -1];

    /// <summary>Discards the captured texts.</summary>
    public void DisposeOf()
    {
        for (var i = 0; i < MaxBracketedSubexpressions; i++) Exp[i] = null;
        NoMatchedTexts = 0;
    }

    internal void Prepare()
    {
        NoMatchedTexts = 0;
        for (var i = 0; i < MaxBracketedSubexpressions; i++)
        {
            ExpAt[i] = -1;
            Exp[i] = Streams.NewInMemory();
        }
    }
}

/// <summary>
/// A deliberately minimal regular-expression matcher ("a worse PCRE"). A match must
/// cover the whole text. In patterns, a space means one or more white-space
/// characters; <c>%d</c> a digit; <c>%c</c> any character; <c>%C</c> any non-white-space
/// character; <c>%i</c> an identifier character; <c>%p</c> and <c>%P</c> Preform
/// name characters; <c>%t</c> a tab; <c>%q</c> anything but a double quote;
/// <c>%r</c> a newline; <c>%a</c> and <c>%z</c> the start and end of content.
/// Square brackets give alternatives and ranges, <c>^</c> negates, <c>*</c>, <c>+</c>
/// and <c>?</c> repeat as usual, and brackets capture up to five subexpressions.
/// </summary>
public static class Regexp
{
    public const int RepRepeating = 1;
    public const int RepAtStart = 2;

    private const int AnyCharclass = 1;
    private const int DigitCharclass = 2;
    private const int WhitespaceCharclass = 3;
    private const int NonwhitespaceCharclass = 4;
    private const int IdentifierCharclass = 5;
    private const int PreformCharclass = 6;
    private const int PreformcCharclass = 7;
    private const int LiteralCharclass = 8;
    private const int TabCharclass = 9;
    private const int QuoteCharclass = 10;
    private const int NewlineCharclass = 11;
    private const int BeginContentCharclass = 12;
    private const int EndContentCharclass = 13;

    [InlineArray(MatchResults.MaxBracketedSubexpressions)]
    private struct Brackets
    {
        private int element;
    }

    /// <summary>The matcher's state; copied by value as the search backtracks.</summary>
    private struct MatchPosition
    {
        public int Tpos;
        public int Ppos;
        public int Bc;
        public int Bl;
        public Brackets BracketNesting;
        public Brackets BracketsStart;
        public Brackets BracketsEnd;
    }

    public static bool WhiteSpace(uint c) => c is ' ' or '\t';

    /// <summary>Identifier characters, which here include <c>:</c>, as in InC.</summary>
    public static bool IdentifierChar(uint c) =>
        c is '_' or ':' or (>= 'A' and <= 'Z') or (>= 'a' and <= 'z') or (>= '0' and <= '9');

    /// <summary>The earliest substring delimited by the pairs <c>on1 on2</c> and <c>off1 off2</c>; -1 if none.</summary>
    public static int FindExpansion(TextStream? text, uint on1, uint on2, uint off1, uint off2, out int len)
    {
        for (var i = 0; i < Str.Len(text); i++)
            if (Str.GetAt(text, i) == on1 && Str.GetAt(text, i + 1) == on2)
                for (var j = i + 2; j < Str.Len(text); j++)
                    if (Str.GetAt(text, j) == off1 && Str.GetAt(text, j + 1) == off2)
                    {
                        len = j + 2 - i;
                        return i;
                    }
        len = 0;
        return -1;
    }

    public static int FindOpenBrace(TextStream? text)
    {
        for (var i = 0; i < Str.Len(text); i++)
            if (Str.GetAt(text, i) == '{') return i;
        return -1;
    }

    /// <summary>True if the text is empty or consists only of spaces and tabs.</summary>
    public static bool StringIsWhiteSpace(TextStream? text)
    {
        for (var i = 0; i < Str.Len(text); i++)
            if (!WhiteSpace(Str.GetAt(text, i))) return false;
        return true;
    }

    /// <summary>Matches the whole of <paramref name="text"/> against <paramref name="pattern"/>.</summary>
    public static bool Match(MatchResults? mr, TextStream? text, string pattern) => Match(mr, text, Wide.CodePoints(pattern));

    /// <summary>
    /// Matches the whole of <paramref name="text"/> against a pattern already held as
    /// code points, ending with a 0 (upstream's <c>inchar32_t *</c> patterns).
    /// </summary>
    public static bool Match(MatchResults? mr, TextStream? text, uint[] pattern)
    {
        mr?.Prepare();
        var rv = MatchR(mr, text, pattern, null, false) >= 0;
        if (mr is not null && !rv) mr.DisposeOf();
        return rv;
    }

    /// <summary>
    /// Matches from position <paramref name="x"/>, optionally allowing the match to
    /// stop short of the end of the text; returns the length matched (0 for no match).
    /// </summary>
    public static int MatchFrom(MatchResults? mr, TextStream? text, string pattern, int x, bool allowPartial)
    {
        var matchTo = x;
        if (x < Str.Len(text))
        {
            mr?.Prepare();
            var at = new MatchPosition { Tpos = x };
            matchTo = MatchR(mr, text, Wide.CodePoints(pattern), at, allowPartial);
            if (matchTo == -1)
            {
                matchTo = x;
                mr?.DisposeOf();
            }
        }
        return matchTo - x;
    }

    private static uint At(uint[] pattern, int i) => i < pattern.Length ? pattern[i] : 0;

    private static int MatchR(MatchResults? mr, TextStream? text, uint[] pattern, MatchPosition? scanFrom, bool allowPartial)
    {
        var at = scanFrom ?? default;
        while (Str.GetAt(text, at.Tpos) != 0 || At(pattern, at.Ppos) != 0)
        {
            if (allowPartial && At(pattern, at.Ppos) == 0) break;

            // Parentheses in the pattern set up substrings to extract.
            if (At(pattern, at.Ppos) == '(')
            {
                if (at.Bl < MatchResults.MaxBracketedSubexpressions) at.BracketNesting[at.Bl] = -1;
                if (at.Bc < MatchResults.MaxBracketedSubexpressions)
                {
                    if (at.Bl < MatchResults.MaxBracketedSubexpressions) at.BracketNesting[at.Bl] = at.Bc;
                    at.BracketsStart[at.Bc] = at.Tpos;
                    at.BracketsEnd[at.Bc] = -1;
                }
                at.Bl++; at.Bc++; at.Ppos++;
                continue;
            }
            if (At(pattern, at.Ppos) == ')')
            {
                at.Bl--;
                if (at.Bl >= 0 && at.Bl < MatchResults.MaxBracketedSubexpressions && at.BracketNesting[at.Bl] >= 0)
                    at.BracketsEnd[at.BracketNesting[at.Bl]] = at.Tpos - 1;
                at.Ppos++;
                continue;
            }

            // Extract the character class to match.
            if (At(pattern, at.Ppos) == 0) return -1;
            var chcl = GetCclass(pattern, at.Ppos, out var len, out var rangeFrom, out var rangeTo, out var reverse);
            if (at.Ppos + len > pattern.Length) InternalErrorException.Raise("Yikes", "inweb/foundation-module/Chapter 4/Pattern Matching.w", 273);
            else at.Ppos += len;

            if (chcl == BeginContentCharclass)
            {
                if (at.Tpos == 0) continue;
                if (Str.GetAt(text, at.Tpos - 1) == '\n') continue;
                return -1;
            }
            if (chcl == EndContentCharclass)
            {
                if (Str.GetAt(text, at.Tpos) == 0) continue;
                if (Str.GetAt(text, at.Tpos) == '\n') continue;
                return -1;
            }

            // Repetition markers.
            int repFrom = 1, repTo = 1;
            var greedy = true;
            if (chcl == WhitespaceCharclass)
            {
                repFrom = 1; repTo = Str.Len(text) - at.Tpos;
            }
            if (At(pattern, at.Ppos) == '+')
            {
                repFrom = 1; repTo = Str.Len(text) - at.Tpos; at.Ppos++;
            }
            else if (At(pattern, at.Ppos) == '*')
            {
                repFrom = 0; repTo = Str.Len(text) - at.Tpos; at.Ppos++;
            }
            if (At(pattern, at.Ppos) == '?') { greedy = false; at.Ppos++; }

            // Count how many repetitions can be made here.
            int reps;
            for (reps = 0; Str.GetAt(text, at.Tpos + reps) != 0 && reps < repTo; reps++)
                if (!TestCclass(Str.GetAt(text, at.Tpos + reps), chcl, rangeFrom, rangeTo, pattern, reverse))
                    break;
            if (reps < repFrom) return -1;

            if (repFrom == reps) { at.Tpos += reps; continue; }

            // Try all possible match lengths until one works.
            int from = repFrom, to = reps, dj = 1, fromTpos = at.Tpos;
            if (greedy) { from = reps; to = repFrom; dj = -1; }
            for (var j = from; j != to + dj; j += dj)
            {
                at.Tpos = fromTpos + j;
                var attempt = MatchR(mr, text, pattern, at, allowPartial);
                if (attempt >= 0) return attempt;
            }
            return -1;
        }

        // Copy the bracketed texts found into the results.
        if (mr is not null)
        {
            for (var i = 0; i < at.Bc && i < MatchResults.MaxBracketedSubexpressions; i++)
            {
                Str.Clear(mr.Exp[i]);
                for (var j = at.BracketsStart[i]; j <= at.BracketsEnd[i]; j++)
                    Streams.PutC(Str.GetAt(text, j), mr.Exp[i]);
                mr.ExpAt[i] = at.BracketsStart[i];
            }
            mr.NoMatchedTexts = at.Bc;
        }
        return at.Tpos;
    }

    private static int GetCclass(uint[] pattern, int ppos, out int len, out int from, out int to, out bool reverse)
    {
        from = to = 0;
        if (At(pattern, ppos) == '^') { ppos++; reverse = true; } else { reverse = false; }
        switch (At(pattern, ppos))
        {
            case '%':
                ppos++;
                len = 2;
                switch (At(pattern, ppos))
                {
                    case 'd': return DigitCharclass;
                    case 'c': return AnyCharclass;
                    case 'C': return NonwhitespaceCharclass;
                    case 'i': return IdentifierCharclass;
                    case 'p': return PreformCharclass;
                    case 'P': return PreformcCharclass;
                    case 'q': return QuoteCharclass;
                    case 't': return TabCharclass;
                    case 'r': return NewlineCharclass;
                    case 'a': return BeginContentCharclass;
                    case 'z': return EndContentCharclass;
                }
                from = ppos; to = ppos;
                return LiteralCharclass;
            case '[':
                from = ppos + 1;
                ppos += 2;
                while (At(pattern, ppos) != 0 && At(pattern, ppos) != ']') ppos++;
                to = ppos - 1;
                len = ppos - from + 2;
                return LiteralCharclass;
            case ' ':
                len = 1;
                return WhitespaceCharclass;
        }
        len = 1; from = ppos; to = ppos;
        return LiteralCharclass;
    }

    private static bool TestCclass(uint c, int chcl, int rangeFrom, int rangeTo, uint[] drawnFrom, bool reverse)
    {
        var match = false;
        switch (chcl)
        {
            case AnyCharclass: match = c != 0; break;
            case DigitCharclass: match = Characters.IsDigit(c); break;
            case WhitespaceCharclass: match = Characters.IsWhitespace(c); break;
            case NewlineCharclass: match = c == '\n'; break;
            case TabCharclass: match = c == '\t'; break;
            case NonwhitespaceCharclass: match = !Characters.IsWhitespace(c); break;
            case QuoteCharclass: match = c != '"'; break;
            case IdentifierCharclass: match = IdentifierChar(c); break;
            case PreformCharclass: match = c is '-' or '_' or (>= 'a' and <= 'z') or (>= '0' and <= '9'); break;
            case PreformcCharclass: match = c is '-' or '_' or ':' or (>= 'a' and <= 'z') or (>= '0' and <= '9'); break;
            case LiteralCharclass:
                if (rangeTo > rangeFrom && At(drawnFrom, rangeFrom) == '^')
                {
                    rangeFrom++;
                    reverse = !reverse;
                }
                for (var j = rangeFrom; j <= rangeTo; j++)
                {
                    uint c1 = At(drawnFrom, j), c2 = c1;
                    if (j + 1 < rangeTo && At(drawnFrom, j + 1) == '-') { c2 = At(drawnFrom, j + 2); j += 2; }
                    if (c >= c1 && c <= c2) { match = true; break; }
                }
                break;
        }
        return reverse ? !match : match;
    }

    /// <summary>
    /// Replaces matches of <paramref name="pattern"/> in <paramref name="text"/>, which
    /// here may begin anywhere. In the replacement, <c>%0</c> to <c>%4</c> stand for the
    /// captured subexpressions. Returns the number of replacements made.
    /// </summary>
    public static int Replace(TextStream? text, string pattern, string? replacement, int options)
    {
        var compiled = Wide.CodePoints(pattern);
        var rep = Wide.CodePoints(replacement);
        var altered = Streams.NewInMemory();
        var mr = new MatchResults();
        var changes = 0;
        for (int i = 0, l = Str.Len(text); i < l; i++)
        {
            var mp = new MatchPosition { Tpos = i };
            mr.Prepare();
            var attempt = MatchR(mr, text, compiled, mp, true);
            if (attempt >= 0)
            {
                for (var j = 0; j < rep.Length; j++)
                {
                    var c = rep[j];
                    if (c == '%')
                    {
                        j++;
                        var next = j < rep.Length ? rep[j] : 0;
                        var ind = unchecked(next - '0');
                        if (ind < MatchResults.MaxBracketedSubexpressions) Streams.Copy(altered, mr.Exp[ind]);
                        else Streams.PutC(next, altered);
                    }
                    else
                    {
                        Streams.PutC(c, altered);
                    }
                }
                var left = l - attempt;
                changes++;
                mr.DisposeOf();
                l = Str.Len(text);
                i = l - left - 1;
                if ((options & RepRepeating) == 0)
                {
                    for (i++; i < l; i++) Streams.PutC(Str.GetAt(text, i), altered);
                    break;
                }
                continue;
            }
            Streams.PutC(Str.GetAt(text, i), altered);
            if ((options & RepAtStart) != 0)
            {
                for (i++; i < l; i++) Streams.PutC(Str.GetAt(text, i), altered);
                break;
            }
        }
        mr.DisposeOf();
        if (changes > 0) Str.Copy(text, altered);
        return changes;
    }
}
