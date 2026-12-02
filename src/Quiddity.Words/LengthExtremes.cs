// Ported from Inform 7, words module: Chapter 4/Length Extremes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Words;

/// <summary>The minimum and maximum number of words a grammar item can match.</summary>
public struct LengthExtremes
{
    /// <summary>Stands in for an unlimited number of words.</summary>
    public const int InfiniteWordCount = 1000000000;

    public int MinWords;
    public int MaxWords;

    public LengthExtremes(int min, int max)
    {
        MinWords = min;
        MaxWords = max;
    }

    public static LengthExtremes New(int min, int max) => new(min, max);

    public static LengthExtremes NoWordsAtAll() => new(0, 0);

    public static LengthExtremes AnyNumberOfWords() => new(0, InfiniteWordCount);

    public static LengthExtremes AtLeastOneWord() => new(1, InfiniteWordCount);

    public static LengthExtremes ExactlyOneWord() => new(1, 1);

    public static bool InBounds(int matchLength, LengthExtremes e) =>
        matchLength >= e.MinWords && matchLength <= e.MaxWords;

    /// <summary>The extremes for text matching <paramref name="x"/> followed by <paramref name="y"/>.</summary>
    public static LengthExtremes Concatenate(LengthExtremes x, LengthExtremes y)
    {
        var e = x;
        e.MinWords += y.MinWords;
        if (e.MinWords > InfiniteWordCount) e.MinWords = InfiniteWordCount;
        e.MaxWords += y.MaxWords;
        if (e.MaxWords > InfiniteWordCount) e.MaxWords = InfiniteWordCount;
        return e;
    }

    /// <summary>The extremes for text matching either <paramref name="x"/> or <paramref name="y"/>.</summary>
    public static LengthExtremes Union(LengthExtremes x, LengthExtremes y)
    {
        var e = x;
        if (y.MinWords < e.MinWords) e.MinWords = y.MinWords;
        if (y.MaxWords > e.MaxWords) e.MaxWords = y.MaxWords;
        return e;
    }

    public static LengthExtremes CalculateForNt(Optimiser optimiser, Nonterminal nt)
    {
        var e = NoWordsAtAll();
        var first = true;
        foreach (var pl in nt.ProductionLists)
            foreach (var pr in pl.Productions)
            {
                pr.Opt.PrExtremes = CalculateForPr(optimiser, pr);
                if (first)
                {
                    e = pr.Opt.PrExtremes;
                    first = false;
                }
                else
                {
                    e = Union(e, pr.Opt.PrExtremes);
                }
            }
        return e;
    }

    public static LengthExtremes CalculateForPr(Optimiser optimiser, Production pr)
    {
        var e = NoWordsAtAll();
        for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
            e = Concatenate(e, CalculateForPt(optimiser, pt));
        return e;
    }

    public static LengthExtremes CalculateForPt(Optimiser optimiser, PToken pt)
    {
        var e = ExactlyOneWord();
        if (pt.NegatedPtoken)
        {
            if (pt.PtokenCategory != PToken.FixedWordPtc) e = AnyNumberOfWords();
        }
        else
        {
            switch (pt.PtokenCategory)
            {
                case PToken.NonterminalPtc:
                    optimiser.OptimiseNonterminal(pt.NtPt!);
                    e = pt.NtPt!.Opt.NtExtremes;
                    break;
                case PToken.MultipleWildcardPtc:
                    e = AtLeastOneWord();
                    break;
                case PToken.PossiblyEmptyWildcardPtc:
                    e = AnyNumberOfWords();
                    break;
            }
        }
        return e;
    }
}
