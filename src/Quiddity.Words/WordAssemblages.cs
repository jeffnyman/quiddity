// Ported from Inform 7, words module: Chapter 2/Word Assemblages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;
using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>Storage for the words of an assemblage.</summary>
[InlineArray(WordAssemblages.MaxWordsInAssemblage)]
public struct AssemblageWords
{
    private VocabularyEntry? element;
}

/// <summary>
/// A short sequence of vocabulary entries which need not occur together in the
/// source (upstream's <c>word_assemblage</c>). As upstream, this is a value type:
/// assigning one copies its words.
/// </summary>
public struct WordAssemblage
{
    /// <summary>The number of words, between 0 and <see cref="WordAssemblages.MaxWordsInAssemblage"/>.</summary>
    public int NoIndivWords;

    /// <summary>The words; some may be null.</summary>
    public AssemblageWords IndivWords;
}

/// <summary>Operations on word assemblages (upstream's <c>WordAssemblages::</c>).</summary>
/// <remarks>
/// Upstream passes assemblages by pointer to many of these functions, and some
/// accept a null pointer, treating it as empty. Here they are passed by reference,
/// and a caller with no assemblage passes an empty one.
/// </remarks>
public sealed class WordAssemblages(WordsModule w)
{
    public const int MaxWordsInAssemblage = 32;

    public static WordAssemblage NewAssemblage() => default;

    public WordAssemblage FromWording(Wording wd)
    {
        if (Wordings.Empty(wd) || Wordings.Length(wd) > MaxWordsInAssemblage)
            InternalErrorException.Raise("assemblage won't fit", "services/words-module/Chapter 2/Word Assemblages.w", 37);
        var wa = NewAssemblage();
        foreach (var i in wd.WordNumbers())
            wa.IndivWords[wa.NoIndivWords++] = w.Lexer.Word(i);
        return wa;
    }

    public static WordAssemblage Lit0() => NewAssemblage();

    public static WordAssemblage Lit1(VocabularyEntry? ve1)
    {
        var wa = NewAssemblage();
        if (ve1 is not null) wa.IndivWords[wa.NoIndivWords++] = ve1;
        return wa;
    }

    public static WordAssemblage Join(WordAssemblage wa1, WordAssemblage wa2)
    {
        if (wa1.NoIndivWords + wa2.NoIndivWords > MaxWordsInAssemblage)
            InternalErrorException.Raise("assemblage overflow", "services/words-module/Chapter 2/Word Assemblages.w", 62);
        var sum = NewAssemblage();
        for (var i = 0; i < wa1.NoIndivWords; i++) sum.IndivWords[sum.NoIndivWords++] = wa1.IndivWords[i];
        for (var i = 0; i < wa2.NoIndivWords; i++) sum.IndivWords[sum.NoIndivWords++] = wa2.IndivWords[i];
        return sum;
    }

    /// <summary>Feeds the words of an assemblage into the lexer, giving them word numbers.</summary>
    public Wording ToWording(in WordAssemblage wa)
    {
        if (wa.NoIndivWords == 0) return Wordings.EmptyWording;
        var id = w.Feeds.Begin();
        for (var i = 0; i < wa.NoIndivWords; i++)
        {
            var str = Str.New();
            w.Foundation.WriteTo(str, " %V ", wa.IndivWords[i]);
            w.Feeds.FeedText(str);
        }
        return w.Feeds.End(id);
    }

    /// <summary>Removes the first <paramref name="n"/> words.</summary>
    public static void Truncate(ref WordAssemblage wa, int n)
    {
        if (n <= wa.NoIndivWords)
        {
            for (var i = 0; i + n < wa.NoIndivWords; i++) wa.IndivWords[i] = wa.IndivWords[i + n];
            wa.NoIndivWords -= n;
        }
    }

    /// <summary>Keeps only the first <paramref name="n"/> words.</summary>
    public static void TruncateTo(ref WordAssemblage wa, int n)
    {
        if (n <= wa.NoIndivWords) wa.NoIndivWords = n;
    }

    public static bool Nonempty(WordAssemblage wa1) => wa1.NoIndivWords > 0;

    public static bool Empty(WordAssemblage wa1) => wa1.NoIndivWords <= 0;

    /// <summary>The <c>%A</c> writer: the argument is an assemblage, or null.</summary>
    public void Writer(TextStream output, string formatString, object? data)
    {
        if (data is not WordAssemblage wa) { w.Foundation.WriteTo(output, "<null-assemblage>"); return; }
        for (var i = 0; i < wa.NoIndivWords; i++)
        {
            if (i > 0) w.Foundation.WriteTo(output, " ");
            w.Foundation.WriteTo(output, "%V", wa.IndivWords[i]);
        }
    }

    /// <summary>The single word made by joining the words with hyphens, or null if there are more than nine.</summary>
    public VocabularyEntry? Hyphenated(in WordAssemblage wa)
    {
        if (wa.NoIndivWords > 9) return null;
        var str = Str.New();
        w.Foundation.WriteTo(str, " ");
        for (var i = 0; i < wa.NoIndivWords; i++)
        {
            if (i > 0) w.Foundation.WriteTo(str, "-");
            w.Foundation.WriteTo(str, "%V", wa.IndivWords[i]);
        }
        w.Foundation.WriteTo(str, " ");
        var wd = w.Feeds.FeedText(str);
        return w.Lexer.Word(Wordings.FirstWn(wd));
    }

    /// <summary>The words as an array, with the number in use (upstream's <c>WordAssemblages::as_array</c>).</summary>
    public static VocabularyEntry?[] AsArray(in WordAssemblage wa, out int len)
    {
        len = wa.NoIndivWords;
        var array = new VocabularyEntry?[MaxWordsInAssemblage];
        for (var i = 0; i < MaxWordsInAssemblage; i++) array[i] = wa.IndivWords[i];
        return array;
    }

    public static bool Eq(in WordAssemblage wa1, in WordAssemblage wa2)
    {
        if (wa1.NoIndivWords != wa2.NoIndivWords) return false;
        for (var i = 0; i < wa1.NoIndivWords; i++)
            if (wa1.IndivWords[i] != wa2.IndivWords[i]) return false;
        return true;
    }

    public bool CompareWithWording(in WordAssemblage wa, Wording wd)
    {
        if (Wordings.Empty(wd)) return false;
        if (wa.NoIndivWords != Wordings.Length(wd)) return false;
        for (var i = 0; i < wa.NoIndivWords; i++)
            if (wa.IndivWords[i] != w.Lexer.Word(Wordings.FirstWn(wd) + i)) return false;
        return true;
    }

    public int ParseAsStrictlyInitialText(Wording wd, in WordAssemblage wa) =>
        ParseAsWeaklyInitialText(wd, wa, Wordings.EmptyWording, true, false);

    /// <summary>
    /// Matches the assemblage against the start of a wording, returning the word number
    /// after the match, or -1. A paragraph break in the assemblage stands for <paramref name="s"/>.
    /// </summary>
    public int ParseAsWeaklyInitialText(Wording wd, in WordAssemblage wa, Wording s, bool allowUuc, bool allowToFill)
    {
        int k, i;
        for (i = 0, k = Wordings.FirstWn(wd); i < wa.NoIndivWords; i++)
        {
            if (wa.IndivWords[i] == w.Vocabulary.ParBreakV && Wordings.Nonempty(s))
            {
                if (!w.Wordings.StartsWith(Wordings.From(wd, k), s)) return -1;
                k += Wordings.Length(s);
            }
            else if (wa.IndivWords[i] is not null)
            {
                if (k > Wordings.LastWn(wd) || wa.IndivWords[i] != w.Lexer.Word(k)) return -1;
                if (!allowUuc && w.Word.UnexpectedlyUpperCase(k)) return -1;
                k++;
            }
        }
        if (k > Wordings.LastWn(wd) && !allowToFill) return -1;
        return k;
    }

    public bool IsAt(in WordAssemblage wa, int wn, int to)
    {
        if (wa.NoIndivWords > to - wn + 1) return false;
        for (var i = 0; i < wa.NoIndivWords; i++)
            if (wa.IndivWords[i] != w.Lexer.Word(wn + i)) return false;
        return true;
    }

    public static VocabularyEntry? LastWord(in WordAssemblage wa) =>
        wa.NoIndivWords == 0 ? null : wa.IndivWords[wa.NoIndivWords - 1];

    public static VocabularyEntry? FirstWord(in WordAssemblage wa) =>
        wa.NoIndivWords == 0 ? null : wa.IndivWords[0];

    public static int Length(in WordAssemblage wa) => wa.NoIndivWords;

    public static int Longer(in WordAssemblage wa1, in WordAssemblage wa2) => wa1.NoIndivWords - wa2.NoIndivWords;

    /// <summary>The <c>$f</c> logger: the argument is an assemblage, or null.</summary>
    public void Log(TextStream output, object? data)
    {
        if (data is not WordAssemblage wa) { w.Foundation.WriteTo(output, "<null-words>"); return; }
        var sp = false;
        for (var i = 0; i < wa.NoIndivWords; i++)
            if (wa.IndivWords[i] is not null)
            {
                if (sp) w.Foundation.WriteTo(output, " ");
                sp = true;
                w.Foundation.WriteTo(output, "%V", wa.IndivWords[i]);
            }
    }

    /// <summary>Writes the words each followed by a space, for the index.</summary>
    public void Index(TextStream? output, in WordAssemblage wa)
    {
        var sp = false;
        for (var i = 0; i < wa.NoIndivWords; i++)
            if (wa.IndivWords[i] is not null)
            {
                if (sp) w.Foundation.WriteTo(output, " ");
                sp = true;
                w.Foundation.WriteTo(output, "%V ", wa.IndivWords[i]);
            }
    }
}
