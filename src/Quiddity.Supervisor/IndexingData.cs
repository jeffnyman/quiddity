// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Indexing Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// The indexing data for a set of compiled documentation (upstream's
/// <c>cd_indexing_data</c>): notations, categories, and lemmas.
/// </summary>
public sealed class CdIndexingData
{
    public List<IndexMarkupNotation> Notations { get; } = [];

    public Dict CategoriesByName { get; } = Dictionaries.New(25, false);

    public Dict CategoriesRedirect { get; } = Dictionaries.New(25, true);

    public Dict Lemmas { get; } = Dictionaries.New(100, false);

    public List<IndexLemma> LemmaList { get; } = [];

    /// <summary>The lemmas, sorted, or null if not yet sorted.</summary>
    public IndexLemma[]? SortedLemmaList { get; set; }

    /// <summary>Lemmas with unusual alphabetisations.</summary>
    public Dict AlphabetisationExceptions { get; } = Dictionaries.New(100, true);

    public bool[] LettersTaken { get; } = new bool[26];

    /// <summary>As opposed to word alphabetisation.</summary>
    public bool UseLetterAlphabetisation { get; set; } = true;

    public bool UseSimplifiedLetterRows { get; set; }
}

/// <summary>A category of index entry (upstream's <c>indexing_category</c>).</summary>
public sealed class IndexingCategory
{
    public TextStream CatName = null!;

    /// <summary>If set, print the style as a gloss.</summary>
    public TextStream CatGlossed = null!;

    /// <summary>Whether to apply name inversion.</summary>
    public bool CatInverted;

    public TextStream CatPrefix = null!;

    public TextStream CatSuffix = null!;

    /// <summary>Whether to apply the style to bracketed matter.</summary>
    public bool CatBracketed;

    /// <summary>Whether also to prune brackets.</summary>
    public bool CatUnbracketed;

    /// <summary>For automatic subentries.</summary>
    public TextStream CatUnder = null!;

    public bool CatAlsoUnder;
}

/// <summary>Upstream's <c>IndexingData::</c>.</summary>
public static class IndexingData
{
    public static CdIndexingData NewIndexingData() => new();

    /// <summary>
    /// Lemmas are stored by textual keys, which serialise their categorised terms: two
    /// terms are equal if and only if their serialisations are.
    /// </summary>
    public static IndexLemma? RetrieveLemma(CompiledDocumentation cd, CategorisedTerm P)
    {
        var serialised = Str.New();
        IndexTerms.Serialise(cd.Supervisor.Foundation, serialised, cd, P);
        IndexLemma? il = null;
        if (Dictionaries.Find(cd.Id.Lemmas, serialised) is not null)
            il = (IndexLemma?)Dictionaries.ReadValue(cd.Id.Lemmas, serialised);
        return il;
    }

    public static void StoreLemma(CompiledDocumentation cd, IndexLemma il)
    {
        if (cd.Id.SortedLemmaList is not null) InternalErrorException.Raise("too late for more index entries", "inbuild/supervisor-module/Chapter 7/Indexing Data.w", 53);
        var serialised = Str.New();
        IndexTerms.Serialise(cd.Supervisor.Foundation, serialised, cd, il.Term);
        Dictionaries.Create(cd.Id.Lemmas, serialised);
        Dictionaries.WriteValue(cd.Id.Lemmas, serialised, il);
        cd.Id.LemmaList.Add(il);
    }

    public static IndexLemma[] Sort(CompiledDocumentation cd, out int NL)
    {
        NL = cd.Id.LemmaList.Count;
        if (cd.Id.SortedLemmaList is null)
        {
            foreach (var il in cd.Id.LemmaList) IndexLemmas.MakeSortingKey(cd, il);
            var sorted = cd.Id.LemmaList.ToArray();
            QSort.Sort(sorted, IndexLemmas.Cmp);
            cd.Id.SortedLemmaList = sorted;
        }
        return cd.Id.SortedLemmaList;
    }

    /// <summary>
    /// The general index automatically contains an entry for every example, so it has
    /// more entries only if the source deliberately adds some.
    /// </summary>
    public static bool IndexingOccurred(CompiledDocumentation cd) => cd.Id.LemmaList.Count > cd.Examples.Count;

    /// <summary>Acts on an <c>index notation:</c> command in a contents file.</summary>
    public static bool ParseCategoryCommand(CompiledDocumentation cd, TextStream? command)
    {
        var success = true;
        var mr = new MatchResults();
        if (Regexp.Match(mr, command, "^{(%C*)headword(%C*)} = (%C+) *(%c*)"))
        {
            var ic = FindOrCreateCategory(cd, mr.Exp[2], mr.Exp[3]);
            IndexMarkupNotations.Add(cd, mr.Exp[0], mr.Exp[1], ic);
        }
        else if (Regexp.Match(mr, command, "definition = (%C+) *(%c*)"))
        {
            var ic = FindOrCreateCategory(cd, mr.Exp[0], mr.Exp[1]);
            RedirectCategory(cd, Str.Literal("!definition"), ic);
        }
        else if (Regexp.Match(mr, command, "(%C+)-definition = (%C+) *(%c*)"))
        {
            var ic = FindOrCreateCategory(cd, mr.Exp[1], mr.Exp[2]);
            var key = Str.New();
            cd.Supervisor.Foundation.WriteTo(key, "!%S-definition", mr.Exp[0]);
            RedirectCategory(cd, key, ic);
        }
        else if (Regexp.Match(mr, command, "example = (%C+) *(%c*)"))
        {
            var ic = FindOrCreateCategory(cd, mr.Exp[0], mr.Exp[1]);
            RedirectCategory(cd, Str.Literal("!example"), ic);
        }
        else
        {
            success = false;
        }
        return success;
    }

    /// <summary>
    /// Creates the two default categories, after all those in the contents file. The
    /// notation for <c>standard</c> is blank on both sides, so it matches any lemma.
    /// </summary>
    public static void AddDefaultCategories(CompiledDocumentation cd)
    {
        IndexMarkupNotations.Add(cd, Str.Literal("@"), null,
            FindOrCreateCategory(cd, Str.Literal("name"), Str.Literal("(invert)")));
        IndexMarkupNotations.Add(cd, null, null,
            FindOrCreateCategory(cd, Str.Literal("standard"), null));
    }

    public static IndexingCategory FindOrCreateCategory(CompiledDocumentation cd, TextStream? name,
        TextStream? suppliedOptions)
    {
        if (Dictionaries.Find(cd.Id.CategoriesByName, name) is not null)
            return (IndexingCategory)Dictionaries.ReadValue(cd.Id.CategoriesByName, name)!;
        var f = cd.Supervisor.Foundation;
        var ic = new IndexingCategory { CatName = Str.Duplicate(name) };
        Dictionaries.Create(cd.Id.CategoriesByName, ic.CatName);
        Dictionaries.WriteValue(cd.Id.CategoriesByName, ic.CatName, ic);
        var mr = new MatchResults();
        var options = Str.New();
        f.WriteTo(options, "%S", suppliedOptions);

        ic.CatGlossed = Str.New();
        if (Regexp.Match(mr, options, "(%c*?) *%(\"(%c*?)\"%) *(%c*)"))
        {
            ic.CatGlossed = Str.Duplicate(mr.Exp[1]);
            Str.Clear(options);
            f.WriteTo(options, "%S%S", mr.Exp[0], mr.Exp[2]);
        }
        ic.CatPrefix = Str.New();
        if (Regexp.Match(mr, options, "(%c*?) *%(prefix \"(%c*?)\"%) *(%c*)"))
        {
            ic.CatPrefix = Str.Duplicate(mr.Exp[1]);
            Str.Clear(options);
            f.WriteTo(options, "%S%S", mr.Exp[0], mr.Exp[2]);
        }
        ic.CatSuffix = Str.New();
        if (Regexp.Match(mr, options, "(%c*?) *%(suffix \"(%c*?)\"%) *(%c*)"))
        {
            ic.CatSuffix = Str.Duplicate(mr.Exp[1]);
            Str.Clear(options);
            f.WriteTo(options, "%S%S", mr.Exp[0], mr.Exp[2]);
        }
        ic.CatUnder = Str.New();
        if (Regexp.Match(mr, options, "(%c*?) *%(under {(%c*?)}%) *(%c*)"))
        {
            Str.Clear(options);
            f.WriteTo(options, "%S%S", mr.Exp[0], mr.Exp[2]);
            ic.CatUnder = Str.Duplicate(mr.Exp[1]);
        }
        ic.CatAlsoUnder = false;
        if (Regexp.Match(mr, options, "(%c*?) *%(also under {(%c*?)}%) *(%c*)"))
        {
            Str.Clear(options);
            f.WriteTo(options, "%S%S", mr.Exp[0], mr.Exp[2]);
            ic.CatUnder = Str.Duplicate(mr.Exp[1]);
            ic.CatAlsoUnder = true;
        }
        ic.CatInverted = false;
        if (Regexp.Match(mr, options, "(%c*?) *%(invert%) *(%c*)"))
        {
            ic.CatInverted = true;
            Str.Clear(options);
            f.WriteTo(options, "%S%S", mr.Exp[0], mr.Exp[1]);
        }
        ic.CatBracketed = false;
        if (Regexp.Match(mr, options, "(%c*?) *%(bracketed%) *(%c*)"))
        {
            ic.CatBracketed = true;
            Str.Clear(options);
            f.WriteTo(options, "%S%S", mr.Exp[0], mr.Exp[1]);
        }
        ic.CatUnbracketed = false;
        if (Regexp.Match(mr, options, "(%c*?) *%(unbracketed%) *(%c*)"))
        {
            ic.CatBracketed = true;
            ic.CatUnbracketed = true;
            Str.Clear(options);
            f.WriteTo(options, "%S%S", mr.Exp[0], mr.Exp[1]);
        }
        if (Regexp.Match(null, options, "%c*?%C%c*"))
            f.Errors.WithText("Unknown notation options: %S", options);
        return ic;
    }

    /// <summary>Makes a second name point to the same category.</summary>
    public static void RedirectCategory(CompiledDocumentation cd, TextStream from, IndexingCategory ic)
    {
        var val = Dictionaries.CreateText(cd.Id.CategoriesRedirect, from);
        Str.Copy(val, ic.CatName);
    }

    /// <summary>Alphabetisation exceptions are stored by the serialisation of their terms.</summary>
    public static void MakeException(CompiledDocumentation cd, CategorisedTerm P, TextStream? alphabetiseAs)
    {
        var key = Str.New();
        IndexTerms.Serialise(cd.Supervisor.Foundation, key, cd, P);
        var val = Dictionaries.CreateText(cd.Id.AlphabetisationExceptions, key);
        Str.Copy(val, alphabetiseAs);
    }

    public static TextStream? FindException(CompiledDocumentation cd, CategorisedTerm P)
    {
        var key = Str.New();
        IndexTerms.Serialise(cd.Supervisor.Foundation, key, cd, P);
        return Dictionaries.GetText(cd.Id.AlphabetisationExceptions, key);
    }
}
