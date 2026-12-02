// Ported from Inform 7, inter/index-module: Chapter 2/Lexicon.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>An entry in the lexicon (upstream's <c>index_lexicon_entry</c>).</summary>
public sealed class IndexLexiconEntry
{
    public TextStream? Lemma;
    /// <summary>One of the <c>*Tlexe</c> parts of speech.</summary>
    public int PartOfSpeech;
    /// <summary>A textual description of the part of speech, such as <c>"adjective"</c>.</summary>
    public string? Category;
    /// <summary>A gloss on the definition, or null if none is provided.</summary>
    public string? GlossNote;
    public InterPackage? LexPackage;
    /// <summary>A word number in the source text.</summary>
    public int LinkTo;
    /// <summary>The text converted to lower case, for sorting.</summary>
    public TextStream ReducedToLowerCase = null!;
    /// <summary>The next in lexicographic order.</summary>
    public IndexLexiconEntry? SortedNext;
}

/// <summary>A set of lexicon entries, accumulated and then sorted (upstream's <c>inter_lexicon</c>).</summary>
public sealed class InterLexicon
{
    public List<IndexLexiconEntry> Unsorted { get; } = [];
    /// <summary>The head of the list in lexicographic order.</summary>
    public IndexLexiconEntry? First;
}

/// <summary>
/// A lexicon of the nouns, adjectives and verbs found in an Inter tree, as the index
/// lists them (upstream's <c>IndexLexicon::</c>).
/// </summary>
public static class IndexLexicon
{
    /// <summary>A kind.</summary>
    public const int CommonNounTlexe = 1;
    /// <summary>An instance of "object".</summary>
    public const int ProperNounTlexe = 2;
    /// <summary>The subject of a "Definition:".</summary>
    public const int AdjectivalPhraseTlexe = 3;
    /// <summary>For example "green", if colour is a kind of value and green a colour.</summary>
    public const int EnumeratedConstantTlexe = 4;
    /// <summary>An ordinary verb.</summary>
    public const int VerbTlexe = 5;
    /// <summary>A "to be upon..." sort of verb.</summary>
    public const int PrepTlexe = 7;
    /// <summary>A meaningless verb.</summary>
    public const int MverbTlexe = 9;

    public static InterLexicon Stock(InterTree I, TreeInventory inv)
    {
        var lexicon = new InterLexicon { First = null };

        // Add verb entries
        InterNodeList.ArraySort(inv.VerbNodes, MakeSynopticModuleStage.ModuleOrder);
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.VerbNodes))
        {
            IndexLexiconEntry lex;
            if (Metadata.ReadNumeric(pack, Str.Literal("^meaningless")) != 0)
                lex = NewEntryWithPackage(Metadata.RequiredTextual(pack, Str.Literal("^infinitive")), MverbTlexe, pack);
            else
                lex = NewEntryWithPackage(Metadata.RequiredTextual(pack, Str.Literal("^infinitive")), VerbTlexe, pack);
            lex.LinkTo = unchecked((int)Metadata.ReadNumeric(pack, Str.Literal("^at")));
            lexicon.Unsorted.Add(lex);
        }

        // Add preposition entries (which upstream makes but never adds to the lexicon)
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.PrepositionNodes))
        {
            var lex = NewEntryWithPackage(Metadata.RequiredTextual(pack, Str.Literal("^text")), PrepTlexe, pack);
            lex.LinkTo = unchecked((int)Metadata.ReadNumeric(pack, Str.Literal("^at")));
        }

        // Add adjective entries
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.AdjectiveNodes))
        {
            var lemma = Metadata.RequiredTextual(pack, Str.Literal("^text"));
            if (Str.Len(lemma) > 0)
            {
                var lex = NewEntry(lemma, AdjectivalPhraseTlexe);
                lex.Category = "adjective";
                lex.LexPackage = pack;
                lexicon.Unsorted.Add(lex);
            }
        }

        // Add common noun entries
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.KindNodes))
            if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_subkind_of_object")) != 0)
            {
                var lex = NewEntry(Metadata.RequiredTextual(pack, Str.Literal("^name")), CommonNounTlexe);
                lex.LinkTo = unchecked((int)Metadata.ReadNumeric(pack, Str.Literal("^at")));
                lex.Category = "noun";
                lex.LexPackage = pack;
                lexicon.Unsorted.Add(lex);
            }

        // Add proper noun entries
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.InstanceNodes))
        {
            var part = Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_object")) != 0
                ? ProperNounTlexe : EnumeratedConstantTlexe;
            var lex = NewEntry(Metadata.RequiredTextual(pack, Str.Literal("^name")), part);
            lex.LinkTo = unchecked((int)Metadata.ReadNumeric(pack, Str.Literal("^at")));
            lex.Category = "noun";
            lex.LexPackage = pack;
            lexicon.Unsorted.Add(lex);
        }

        // Create lower-case forms of all lexicon entries
        foreach (var lex in lexicon.Unsorted)
        {
            Str.Copy(lex.ReducedToLowerCase, lex.Lemma);
            for (var i = 0; i < Str.Len(lex.ReducedToLowerCase); i++)
                Str.PutAt(lex.ReducedToLowerCase, i, Characters.ToLower(Str.GetAt(lex.ReducedToLowerCase, i)));
        }

        // Sort the lexicon into alphabetical order, by insertion sort
        foreach (var lex in lexicon.Unsorted)
        {
            if (lexicon.First is null)
            {
                lexicon.First = lex; lex.SortedNext = null; continue;
            }
            IndexLexiconEntry? lastLex = null;
            var inserted = false;
            for (var lex2 = lexicon.First; lex2 is not null; lastLex = lex2, lex2 = lex2.SortedNext)
                if (Str.Cmp(lex.ReducedToLowerCase, lex2.ReducedToLowerCase) < 0)
                {
                    if (lastLex is null) lexicon.First = lex;
                    else lastLex.SortedNext = lex;
                    lex.SortedNext = lex2;
                    inserted = true;
                    break;
                }
            if (inserted) continue;
            lastLex!.SortedNext = lex; lex.SortedNext = null;
        }
        return lexicon;
    }

    public static IndexLexiconEntry NewEntry(TextStream? lemma, int part) => new()
    {
        Lemma = Str.Duplicate(lemma),
        PartOfSpeech = part,
        Category = null,
        GlossNote = null,
        ReducedToLowerCase = Str.New(),
        LexPackage = null,
        LinkTo = 0,
    };

    public static IndexLexiconEntry NewEntryWithDetails(TextStream? lemma, int pos, string? category, string? gloss)
    {
        var lex = NewEntry(lemma, pos);
        lex.Lemma = lemma;
        lex.Category = category; lex.GlossNote = gloss;
        return lex;
    }

    public static IndexLexiconEntry NewEntryWithPackage(TextStream? infinitive, int part, InterPackage pack)
    {
        var lex = NewEntry(null, part);
        lex.Lemma = infinitive;
        lex.Category = "verb";
        lex.LexPackage = pack;
        return lex;
    }

    // ------------------------------------------------------------------------
    // Listing a lexicon

    public static void Listing(TextStream? OUT, InterLexicon lexicon, bool properNounsOnly,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        uint currentInitialLetter = '?';
        int verbCount = 0, properNounCount = 0, c;
        for (var lex = lexicon.First; lex is not null; lex = lex.SortedNext)
            if (lex.PartOfSpeech == ProperNounTlexe)
                properNounCount++;
        if (properNounsOnly)
        {
            html.BeginHtmlTable(OUT, null, true, 0, 0, 0, 0, 0);
            html.FirstHtmlColumn(OUT, 0);
        }
        c = 0;
        for (var lex = lexicon.First; lex is not null; lex = lex.SortedNext)
        {
            if (properNounsOnly) { if (lex.PartOfSpeech != ProperNounTlexe) continue; }
            else { if (lex.PartOfSpeech == ProperNounTlexe) continue; }
            if (properNounsOnly && c == properNounCount / 2) html.NextHtmlColumn(OUT, 0);
            if (currentInitialLetter != Str.GetFirstChar(lex.ReducedToLowerCase))
            {
                if (c > 0) { html.Open(OUT, "p"); html.Close(OUT, "p"); }
                currentInitialLetter = Str.GetFirstChar(lex.ReducedToLowerCase);
            }
            c++;
            html.OpenWith(OUT, "p", "class=\"hang\"");

            // Text of the actual lexicon entry
            if (lex.PartOfSpeech == PrepTlexe)
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Lx.ToBe"), lex.Lemma);
            else
                f.WriteTo(OUT, "%S", lex.Lemma);

            // Icon with link to documentation, source or verb table, if any
            switch (lex.PartOfSpeech)
            {
                case CommonNounTlexe:
                    IndexUtilities.LinkToDocumentation(OUT, lex.LexPackage, session);
                    break;
                case VerbTlexe:
                case PrepTlexe:
                    IndexUtilities.BelowLinkNumbered(OUT, 10000 + verbCount++, session);
                    break;
            }
            if (lex.PartOfSpeech != AdjectivalPhraseTlexe && lex.LinkTo > 0)
                IndexUtilities.Link(OUT, lex.LinkTo, session);

            switch (lex.PartOfSpeech)
            {
                case AdjectivalPhraseTlexe:
                    BeginDefinitionText(OUT, lex, properNounsOnly, session);
                    f.WriteTo(OUT, ": %S", Metadata.RequiredTextual(lex.LexPackage, Str.Literal("^index_entry")));
                    f.WriteTo(OUT, "</i>");
                    break;
                case EnumeratedConstantTlexe:
                    BeginDefinitionText(OUT, lex, properNounsOnly, session);
                    f.WriteTo(OUT, ", ");
                    loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Lx.ValueOf"),
                        Metadata.OptionalTextual(lex.LexPackage, Str.Literal("^index_kind")));
                    f.WriteTo(OUT, "</i>");
                    break;
                case ProperNounTlexe:
                    BeginDefinitionText(OUT, lex, properNounsOnly, session);
                    f.WriteTo(OUT, "%S", Metadata.RequiredTextual(lex.LexPackage, Str.Literal("^index_kind")));
                    f.WriteTo(OUT, "</i>");
                    break;
                case CommonNounTlexe:
                    BeginDefinitionText(OUT, lex, properNounsOnly, session);
                    f.WriteTo(OUT, ", ");
                    loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Lx.KindOf"),
                        Metadata.OptionalTextual(lex.LexPackage, Str.Literal("^index_superkind")));
                    f.WriteTo(OUT, "</i>");
                    break;
            }
            if (lex.GlossNote is not null) f.WriteTo(OUT, " <i>%s</i>", lex.GlossNote);
            html.Close(OUT, "p");
        }
        if (properNounsOnly) { html.EndHtmlRow(OUT); html.EndHtmlTable(OUT); }
    }

    private static void BeginDefinitionText(TextStream? OUT, IndexLexiconEntry lex, bool properNounsOnly,
        IndexSession session)
    {
        session.F.WriteTo(OUT, " ... <i>");
        if (properNounsOnly == false && lex.Category is not null)
            session.F.WriteTo(OUT, "%s", lex.Category);
    }
}
