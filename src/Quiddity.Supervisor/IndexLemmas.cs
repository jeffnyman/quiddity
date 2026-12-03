// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Index Lemmas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>A position in documentation which an index entry can refer to (upstream's <c>cd_index_location</c>).</summary>
public struct CdIndexLocation
{
    public int VolumeNumber;
    public MarkdownItem? Latest;
    public IfmExample? Example;
}

/// <summary>
/// An actual index entry: a categorised term with locations at which it can be found
/// (upstream's <c>index_lemma</c>). Lemmas are created through the object registry,
/// because their allocation IDs reach the sorting order and the anchors in the index.
/// </summary>
public sealed class IndexLemma : Allocated
{
    public CategorisedTerm Term = null!;
    public List<IndexReference> References = [];
    public List<IndexCrossReference> CrossReferences = [];

    /// <summary>The final reading order is alphabetic on this.</summary>
    public TextStream SortingKey = null!;

    /// <summary>One of the <c>*LemmaSource</c> constants.</summary>
    public int LemmaSource;

    /// <summary>Display the last N categories of the term: normally 1, and 0 skips this lemma.</summary>
    public int CategoriesToShow;
}

public sealed class IndexReference
{
    public CdIndexLocation Posn;
}

/// <summary>
/// A cross-reference to another lemma, stored as a term so that it can refer to a lemma
/// not yet created.
/// </summary>
public sealed class IndexCrossReference
{
    public CategorisedTerm P = null!;
}

/// <summary>Upstream's <c>IndexLemmas::</c>: accumulating index lemmas from a Markdown tree.</summary>
public static class IndexLemmas
{
    public const int BodyLemmaSource = 0;
    public const int EgNameLemmaSource = 1;
    public const int EgAltLemmaSource = 2;

    public static CdIndexLocation Nowhere() => new() { VolumeNumber = -1, Example = null, Latest = null };

    public static bool Somewhere(CdIndexLocation posn) =>
        posn.VolumeNumber >= 0 && (posn.Example is not null || posn.Latest is not null);

    public static void AddReference(IndexLemma il, CdIndexLocation posn) =>
        il.References.Add(new IndexReference { Posn = posn });

    public static void AddCrossReference(IndexLemma il, CategorisedTerm see) =>
        il.CrossReferences.Add(new IndexCrossReference { P = see });

    /// <summary>
    /// Ensures that a lemma exists for the term and for each initial part of it, and
    /// returns the one for the whole term.
    /// </summary>
    public static IndexLemma? Ensure(CompiledDocumentation cd, CategorisedTerm P, int lemmaSource)
    {
        IndexLemma? il = null;
        var N = IndexTerms.Subterms(P);
        for (var i = 1; i <= N; i++)
        {
            var PT = IndexTerms.Truncated(P, i);
            il = IndexingData.RetrieveLemma(cd, PT);
            if (il is null)
            {
                il = cd.Supervisor.Foundation.Memory.Create<IndexLemma>();
                il.Term = PT;
                il.References = [];
                il.CrossReferences = [];
                il.SortingKey = Str.New();
                il.LemmaSource = lemmaSource;
                il.CategoriesToShow = 1;
                IndexingData.StoreLemma(cd, il);
            }
        }
        return il;
    }

    /// <summary>
    /// Scans the documentation tree, and then the trees of the examples: but the latter
    /// finds anything only for examples not placed in the main tree.
    /// </summary>
    public static void ScanDocumentation(CompiledDocumentation cd)
    {
        var posn = Nowhere();
        posn.Latest = cd.MarkdownContent;
        ScanDocumentationR(cd, cd.MarkdownContent!, ref posn);
        foreach (var E in cd.Examples)
        {
            var eposn = Nowhere();
            eposn.Latest = cd.MarkdownContent;
            eposn.Example = E;
            ScanDocumentationR(cd, E.Header, ref eposn);
        }
    }

    private static void ScanDocumentationR(CompiledDocumentation cd, MarkdownItem? md, ref CdIndexLocation posn)
    {
        if (md!.Type == Mit.InformExampleHeading && posn.Latest is not null)
        {
            var saveE = posn.Example;
            var E = (IfmExample)md.UserState!;
            IndexExampleHeader(cd, posn, E.Name, EgNameLemmaSource);
            if (Str.Len(E.ExIndex) > 0 && Str.Ne(E.ExIndex, E.Name))
                IndexExampleHeader(cd, posn, E.ExIndex, EgAltLemmaSource);
            posn.Example = E;
            for (var ch = md.Down; ch is not null; ch = ch.Next) ScanDocumentationR(cd, ch, ref posn);
            posn.Example = saveE;
        }
        else
        {
            switch (md.Type)
            {
                case Mit.Volume:
                    posn.VolumeNumber++;
                    break;
                case Mit.Heading:
                    if (Markdown.GetHeadingLevel(md) <= 2) posn.Latest = md;
                    break;
                case Mit.IndexMarker:
                    IndexMarker(cd, md, posn);
                    break;
            }
            for (var ch = md.Down; ch is not null; ch = ch.Next) ScanDocumentationR(cd, ch, ref posn);
        }
    }

    public static void IndexExampleHeader(CompiledDocumentation cd, CdIndexLocation posn, TextStream? text,
        int lemmaSource)
    {
        var N = IndexTerms.ParseNormalised(cd, text);
        Make(cd, N, posn, null, lemmaSource);
    }

    /// <summary>Acts on an index-marker node, made from <c>^{caret and braces}</c> in the source.</summary>
    public static void IndexMarker(CompiledDocumentation cd, MarkdownItem md, CdIndexLocation posn)
    {
        var carets = md.Details;
        var termToIndex = md.Stashed;
        var see = Str.New();
        var alphabetiseAs = Str.New();

        // Parse the alphabetisation and see: this changes the text stashed in the node.
        var mr = new MatchResults();
        if (Regexp.Match(mr, termToIndex, "(%c+?) *<-- *(%c+) *"))
        {
            Str.Copy(termToIndex, mr.Exp[0]);
            Str.Copy(see, mr.Exp[1]);
        }
        if (Regexp.Match(mr, termToIndex, "(%c+?) *--> *(%c+) *"))
        {
            Str.Copy(termToIndex, mr.Exp[0]);
            Str.Copy(alphabetiseAs, mr.Exp[1]);
        }

        NormalisedTerm N;
        if (carets == 1) N = IndexTerms.ParseNormalisedAdjusting(cd, termToIndex, md.Next);
        else N = IndexTerms.ParseNormalised(cd, termToIndex);
        if (carets < 3) Make(cd, N, posn, null, BodyLemmaSource);

        if (Str.Len(alphabetiseAs) > 0)
            IndexingData.MakeException(cd, IndexTerms.Categorise(cd, N), alphabetiseAs);

        var mr2 = new MatchResults();
        while (Regexp.Match(mr2, see, " *(%c+) *<-- *(%c+?) *"))
        {
            Str.Copy(see, mr2.Exp[0]);
            See(cd, mr2.Exp[1], N);
        }
        if (Str.Len(see) > 0) See(cd, see, N);
    }

    public static void See(CompiledDocumentation cd, TextStream? see, NormalisedTerm N)
    {
        var P = IndexTerms.Categorise(cd, N);
        var SN = IndexTerms.ParseNormalised(cd, see);
        Make(cd, SN, Nowhere(), P, BodyLemmaSource);
    }

    /// <summary>
    /// Makes the lemma for a term, and also for its unrelocated form if its category
    /// asks for it to appear in both places.
    /// </summary>
    public static void Make(CompiledDocumentation cd, NormalisedTerm N, CdIndexLocation posn, CategorisedTerm? see,
        int lemmaSource)
    {
        var P = IndexTerms.Categorise(cd, N);
        var ic = IndexTerms.FinalCategory(cd, P);
        if (ic is not null && ic.CatAlsoUnder)
            MakeAt(cd, IndexTerms.CategoriseUnrelocated(cd, N), posn, see, lemmaSource);
        MakeAt(cd, P, posn, see, lemmaSource);
    }

    private static void MakeAt(CompiledDocumentation cd, CategorisedTerm P, CdIndexLocation posn, CategorisedTerm? see,
        int lemmaSource)
    {
        if (!IndexTerms.IsErroneous(P))
        {
            var il = Ensure(cd, P, lemmaSource)!;
            if (Somewhere(posn)) AddReference(il, posn);
            if (see is not null) AddCrossReference(il, see);
        }
    }

    /// <summary>Makes the key on which lemmas are sorted into reading order.</summary>
    public static void MakeSortingKey(CompiledDocumentation cd, IndexLemma il)
    {
        var f = cd.Supervisor.Foundation;
        var sortKey = Str.New();
        var except = IndexingData.FindException(cd, il.Term);
        if (Str.Len(except) > 0)
            f.WriteTo(sortKey, "%S", except);
        else
            IndexTerms.Serialise(f, sortKey, cd, il.Term);
        // Ensure subentries follow main entries:
        if (Str.GetFirstChar(sortKey) != ':')
            Regexp.Replace(sortKey, ": *", "ZZZZZZZZZZZZZZZZZZZZZZ", Regexp.RepRepeating);
        ImproveAlphabetisation(cd, sortKey);
        var mr = new MatchResults();
        if (Regexp.Match(mr, sortKey, "a/%C+ (%c*)")) Str.Copy(sortKey, mr.Exp[0]);
        if (Regexp.Match(mr, sortKey, "the/%C+ (%c*)")) Str.Copy(sortKey, mr.Exp[0]);
        if (!cd.Id.UseLetterAlphabetisation)
            Regexp.Replace(sortKey, " ", "aaaaaaaaaaaaaaaaaaaaaa", Regexp.RepRepeating);
        var un = Str.New();
        Str.Copy(un, sortKey);
        if (!Str.BeginsWith(sortKey, Str.Literal("( )")) &&
            !Str.BeginsWith(sortKey, Str.Literal("((-")) &&
            !Str.BeginsWith(sortKey, Str.Literal("((+")))
            Regexp.Replace(un, "%(%c*?%)", null, Regexp.RepRepeating);
        Regexp.Replace(un, " ", null, Regexp.RepRepeating);
        if (Str.GetFirstChar(sortKey) != ',')
            Regexp.Replace(un, ",", null, Regexp.RepRepeating);
        uint fc = ' ';
        if (Characters.IsAlpha(Str.GetFirstChar(sortKey))) fc = Str.GetFirstChar(sortKey);
        f.WriteTo(il.SortingKey, "%c_%S=___=%S=___=%07d", fc, un, sortKey, il.AllocationId);
    }

    /// <summary>
    /// Flattens the casing, removes the singular articles, counts initial small numbers
    /// as words, and pads numbers with zeros so that alphabetical order agrees with
    /// numerical.
    /// </summary>
    public static void ImproveAlphabetisation(CompiledDocumentation cd, TextStream sortKey)
    {
        for (var i = 0; i < Str.Len(sortKey); i++)
            Str.PutAt(sortKey, i, Characters.ToLower(Str.GetAt(sortKey, i)));
        Regexp.Replace(sortKey, "a ", null, Regexp.RepAtStart);
        Regexp.Replace(sortKey, "an ", null, Regexp.RepAtStart);
        Regexp.Replace(sortKey, "the ", null, Regexp.RepAtStart);
        for (var i = 0; i < Str.Len(sortKey); i++)
            Str.PutAt(sortKey, i, Characters.ToLower(Characters.RemoveAccent(Str.GetAt(sortKey, i))));
        Regexp.Replace(sortKey, "%[ *%]", "____SQUARES____", Regexp.RepRepeating);
        Regexp.Replace(sortKey, "%[", null, Regexp.RepRepeating);
        Regexp.Replace(sortKey, "%]", null, Regexp.RepRepeating);
        Regexp.Replace(sortKey, "____SQUARES____", "[]", Regexp.RepRepeating);
        Regexp.Replace(sortKey, "%(", null, Regexp.RepRepeating);
        Regexp.Replace(sortKey, "%)", null, Regexp.RepRepeating);
        Regexp.Replace(sortKey, "1 ", "one ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "2 ", "two ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "3 ", "three ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "4 ", "four ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "5 ", "five ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "6 ", "six ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "7 ", "seven ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "8 ", "eight ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "9 ", "nine ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "10 ", "ten ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "11 ", "eleven ", Regexp.RepAtStart);
        Regexp.Replace(sortKey, "12 ", "twelve ", Regexp.RepAtStart);
        var f = cd.Supervisor.Foundation;
        var x = Str.New();
        Str.Copy(x, sortKey);
        Str.Clear(sortKey);
        var mr = new MatchResults();
        while (Regexp.Match(mr, x, "(%c*?)(%d+)(%c*)"))
        {
            f.WriteTo(sortKey, "%S", mr.Exp[0]);
            Str.Copy(x, mr.Exp[2]);
            f.WriteTo(sortKey, "%08d", Str.Atoi(mr.Exp[1], 0));
        }
        f.WriteTo(sortKey, "%S", x);
    }

    public static int Cmp(IndexLemma L1, IndexLemma L2) => Str.Cmp(L1.SortingKey, L2.SortingKey);

    public static bool HasReferences(IndexLemma il) => il.References.Count > 0 || il.CrossReferences.Count > 0;
}
