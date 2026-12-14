// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Index Terms.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// A term parsed from documentation source into its subterms, with its notations
/// identified but not yet acted on (upstream's <c>normalised_term</c>).
/// </summary>
public sealed class NormalisedTerm
{
    public int NoSubterms;
    public TextStream?[] Texts = new TextStream?[IndexTerms.MaxLemmaSubterms];
    public IndexingCategory?[] Categories = new IndexingCategory?[IndexTerms.MaxLemmaSubterms];
}

/// <summary>
/// A term whose categories have been acted on (upstream's <c>categorised_term</c>).
/// Upstream passes these by value; here they are objects, which nothing changes after
/// <see cref="IndexTerms.CategorisePrim"/> has made them.
/// </summary>
public sealed class CategorisedTerm
{
    public int NoSubterms;
    public TextStream?[] Texts = new TextStream?[IndexTerms.MaxLemmaSubterms];
    public IndexingCategory?[] Categories = new IndexingCategory?[IndexTerms.MaxLemmaSubterms];
    public bool Erroneous;
}

/// <summary>Upstream's <c>IndexTerms::</c>: hypothetical index entries.</summary>
public static class IndexTerms
{
    /// <summary>Upstream's <c>MAX_LEMMA_SUBTERMS</c>.</summary>
    public const int MaxLemmaSubterms = 5;

    public static NormalisedTerm NewNormalised() => new();

    public static NormalisedTerm ParseNormalised(CompiledDocumentation cd, TextStream? text)
    {
        var N = NewNormalised();
        ParseNormalisedPrim(N, cd, text, null);
        return N;
    }

    /// <summary>
    /// As <see cref="ParseNormalised"/>, but also removes the notation parsed from the
    /// plain Markdown node <paramref name="plainMd"/>, which follows an index marker
    /// whose words are also part of the body text.
    /// </summary>
    public static NormalisedTerm ParseNormalisedAdjusting(CompiledDocumentation cd, TextStream? text,
        MarkdownItem? plainMd)
    {
        var N = NewNormalised();
        ParseNormalisedPrim(N, cd, text, plainMd);
        return N;
    }

    public static void ParseNormalisedPrim(NormalisedTerm N, CompiledDocumentation cd, TextStream? text,
        MarkdownItem? plainMd)
    {
        var trimmed = Str.New();
        Str.Copy(trimmed, text);
        Str.TrimWhiteSpace(trimmed);
        var mr = new MatchResults();
        while (Regexp.Match(mr, trimmed, " *(%c+?) *: *(%c+) *"))
        {
            ParseNormalisedPrim(N, cd, mr.Exp[0], null);
            Str.Clear(trimmed);
            Str.Copy(trimmed, mr.Exp[1]);
            plainMd = null;
        }
        if (N.NoSubterms >= MaxLemmaSubterms) InternalErrorException.Raise("too deep", "inbuild/supervisor-module/Chapter 7/Index Terms.w", 66);
        var subterm = Str.New();
        N.Texts[N.NoSubterms] = subterm;
        var imn = IndexMarkupNotations.Match(cd, trimmed);
        if (imn is null) InternalErrorException.Raise("not exhaustive", "inbuild/supervisor-module/Chapter 7/Index Terms.w", 69);
        int L = IndexMarkupNotations.LeftWidth(imn), R = IndexMarkupNotations.RightWidth(imn);
        for (var j = L; j < Str.Len(trimmed) - R; j++)
            Streams.PutC(Str.GetAt(trimmed, j), subterm);
        N.Categories[N.NoSubterms] = IndexMarkupNotations.Category(imn!);
        if (plainMd is not null && plainMd.Type == Mit.Plain)
        {
            plainMd.From += L;
            plainMd.To -= R;
        }
        N.NoSubterms++;
    }

    public static CategorisedTerm NewCategorised() => new();

    public static CategorisedTerm Categorise(CompiledDocumentation cd, NormalisedTerm N) => CategorisePrim(cd, N, true);

    public static CategorisedTerm CategoriseUnrelocated(CompiledDocumentation cd, NormalisedTerm N) =>
        CategorisePrim(cd, N, false);

    public static CategorisedTerm CategorisePrim(CompiledDocumentation cd, NormalisedTerm N, bool allowRelocation)
    {
        var f = cd.Supervisor.Foundation;
        var P = NewCategorised();
        P.NoSubterms = N.NoSubterms;
        for (int i = 0, ip = 0; i < N.NoSubterms; i++, ip++)
        {
            var lemma = Str.Duplicate(N.Texts[i]);
            var ic = N.Categories[i]!;

            // Redirect category names starting with an exclamation mark, or suppress
            // them as unwanted if there is no redirection.
            if (Str.GetFirstChar(ic.CatName) == '!')
            {
                var redirected = Dictionaries.GetText(cd.Id.CategoriesRedirect, ic.CatName);
                if (Str.Len(redirected) > 0) Str.Copy(ic.CatName, redirected);
                else P.Erroneous = true;
            }

            // Perform name inversion as necessary: "Sir Robert Cecil" becomes "Cecil,
            // Sir Robert", but "Mary, Queen of Scots" is left alone.
            if (ic.CatInverted && !Regexp.Match(null, lemma, "%c*,%c*"))
            {
                var mr = new MatchResults();
                if (Regexp.Match(mr, lemma, "(%c*?) (%C+) *"))
                {
                    Str.Clear(lemma);
                    f.WriteTo(lemma, "%S, %S", mr.Exp[1], mr.Exp[0]);
                }
            }

            // Prefix and suffix as necessary.
            var rewritten = Str.New();
            f.WriteTo(rewritten, "%S%S%S", ic.CatPrefix, lemma, ic.CatSuffix);
            Str.Copy(lemma, rewritten);

            // Relocate under a headword as necessary.
            if (allowRelocation && i == 0 && Str.Len(ic.CatUnder) > 0)
            {
                var UN = ParseNormalised(cd, ic.CatUnder);
                P = CategoriseUnrelocated(cd, UN);
                ip = P.NoSubterms;
                P.NoSubterms += N.NoSubterms;
            }
            if (ip >= MaxLemmaSubterms) InternalErrorException.Raise("too deep", "inbuild/supervisor-module/Chapter 7/Index Terms.w", 127);
            P.Texts[ip] = lemma;
            P.Categories[ip] = ic;
        }
        return P;
    }

    public static CategorisedTerm Truncated(CategorisedTerm P, int to)
    {
        if (to >= P.NoSubterms) return P;
        var PT = new CategorisedTerm { NoSubterms = to };
        for (var j = 0; j < to; j++)
        {
            PT.Texts[j] = Str.Duplicate(P.Texts[j]);
            PT.Categories[j] = P.Categories[j];
        }
        PT.Erroneous = P.Erroneous;
        return PT;
    }

    public static void Serialise(FoundationModule f, TextStream? OUT, CompiledDocumentation cd, CategorisedTerm P)
    {
        for (var i = 0; i < P.NoSubterms; i++)
        {
            if (i > 0) f.WriteTo(OUT, ":");
            f.WriteTo(OUT, "%S=___=%S", P.Texts[i], P.Categories[i]!.CatName);
        }
    }

    public static void Paraphrase(FoundationModule f, TextStream? OUT, CompiledDocumentation cd, CategorisedTerm P)
    {
        for (var i = 0; i < P.NoSubterms; i++)
        {
            if (i > 0) f.WriteTo(OUT, ": ");
            f.WriteTo(OUT, "%S", P.Texts[i]);
        }
    }

    public static IndexingCategory? FinalCategory(CompiledDocumentation cd, CategorisedTerm P) =>
        P.NoSubterms > 0 ? P.Categories[P.NoSubterms - 1] : null;

    public static TextStream? FinalText(CompiledDocumentation cd, CategorisedTerm P) =>
        P.NoSubterms > 0 ? P.Texts[P.NoSubterms - 1] : null;

    public static int Subterms(CategorisedTerm P) => P.NoSubterms;

    public static bool IsErroneous(CategorisedTerm P) => P.Erroneous;
}
