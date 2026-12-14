// Ported from Inform 7, linguistics module: Chapter 1/Stock Control.w and
// Chapter 1/Cardinals and Ordinals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>A category of the linguistic stock, such as "noun" (upstream's <c>grammatical_category</c>).</summary>
public sealed class GrammaticalCategory : Allocated
{
    public TextStream Name = null!;

    /// <summary>Upstream's <c>LOG_GRAMMATICAL_CATEGORY_MTID</c> method, its only one.</summary>
    public Action<GrammaticalCategory, object?>? LogItem;

    public int NumberOfItems;
}

/// <summary>An item of the linguistic stock (upstream's <c>linguistic_stock_item</c>).</summary>
public sealed class LinguisticStockItem : Allocated
{
    public GrammaticalCategory Category = null!;

    /// <summary>The item itself: a noun, an adjective and so on (upstream's <c>general_pointer</c>).</summary>
    public object? Data;
}

/// <summary>
/// A disjunction of possible grammatical forms of a stock item, such as "either the
/// nominative or accusative case" (upstream's <c>grammatical_usage</c>).
/// </summary>
public sealed class GrammaticalUsage : Allocated
{
    /// <summary>Upstream's <c>MAX_GU_FORMS</c>.</summary>
    public const int MaxGuForms = 2 * Lcon.MaxGrammaticalCases;

    public LinguisticStockItem? Used;

    /// <summary>The natural language (upstream's <c>NATURAL_LANGUAGE_WORDS_TYPE</c>).</summary>
    public object? Language;

    public int NoPossibleForms;

    public int[] PossibleForms = new int[MaxGuForms];
}

/// <summary>A small set of words, each with a result, for fast parsing (upstream's <c>small_word_set</c>).</summary>
public sealed class SmallWordSet : Allocated
{
    public int Extent;
    public int Used;
    public VocabularyEntry?[] WordVe = [];
    public object?[] Results = [];
}

/// <summary>The linguistic stock (upstream's <c>Stock::</c>).</summary>
public static class Stock
{
    internal static void CreateCategories(LinguisticsModule m)
    {
        Adjectives.CreateCategory(m);
        Articles.CreateCategory(m);
        Nouns.CreateCategory(m);
        Pronouns.CreateCategory(m);
        Prepositions.CreateCategory(m);
        Quantifiers.CreateCategory(m);
        Verbs.CreateCategory(m);
        Verbs.CreateFormsCategory(m);
    }

    public static GrammaticalCategory NewCategory(LinguisticsModule m, TextStream name)
    {
        var cat = m.Foundation.Memory.Create<GrammaticalCategory>();
        cat.Name = Str.Duplicate(name);
        cat.LogItem = null;
        cat.NumberOfItems = 0;
        return cat;
    }

    public static LinguisticStockItem New(LinguisticsModule m, GrammaticalCategory cat, object? data)
    {
        var item = m.Foundation.Memory.Create<LinguisticStockItem>();
        item.Category = cat;
        item.Data = data;
        cat.NumberOfItems++;
        // Expand the stock array if it has run out of space
        if (m.Foundation.Memory.NumberCreated<LinguisticStockItem>() > m.FlatArrayOfStockExtent)
        {
            var newFaExtent = 4 * m.FlatArrayOfStockExtent;
            if (newFaExtent == 0) newFaExtent = 2048;
            var newFa = new LinguisticStockItem?[newFaExtent];
            for (var i = 0; i < newFaExtent; i++)
                newFa[i] = i < m.FlatArrayOfStockExtent ? m.FlatArrayOfStock![i] : null;
            m.FlatArrayOfStock = newFa;
            m.FlatArrayOfStockExtent = newFaExtent;
        }
        m.FlatArrayOfStock![item.AllocationId] = item;
        m.Foundation.LogIf(m.LinguisticStockDA, "Added to stock: ");
        if (m.Foundation.DebuggingLog.AspectSwitchedOn(m.LinguisticStockDA)) Log(m, item);
        return item;
    }

    public static void Log(LinguisticsModule m, LinguisticStockItem item)
    {
        m.Foundation.Log("%S: ", item.Category.Name);
        item.Category.LogItem?.Invoke(item.Category, item.Data);
        m.Foundation.Log("\n");
    }

    public static void LogAll(LinguisticsModule m)
    {
        var f = m.Foundation;
        foreach (var cat in f.Memory.LoopOver<GrammaticalCategory>())
            f.Log("%S: %d item%s\n", cat.Name, cat.NumberOfItems, cat.NumberOfItems == 1 ? "" : "s");
        f.Log("total in all categories: %d\n\n", f.Memory.NumberCreated<LinguisticStockItem>());
        foreach (var cat in f.Memory.LoopOver<GrammaticalCategory>())
        {
            foreach (var item in f.Memory.LoopOver<LinguisticStockItem>())
                if (item.Category == cat)
                    Log(m, item);
            f.Log("\n");
        }
    }

    /// <summary>A linguistic constant referring to the item (its ID plus one).</summary>
    public static int ToLcon(LinguisticStockItem item) => Lcon.OfId(1 + item.AllocationId);

    public static LinguisticStockItem? FromLcon(LinguisticsModule m, int l)
    {
        var id = Lcon.GetId(l) - 1;
        if (id < 0 || id >= m.FlatArrayOfStockExtent) return null;
        return m.FlatArrayOfStock![id];
    }

    public static GrammaticalUsage NewUsage(LinguisticsModule m, LinguisticStockItem? item, object? language)
    {
        var gu = m.Foundation.Memory.Create<GrammaticalUsage>();
        gu.Used = item;
        gu.Language = language;
        gu.NoPossibleForms = 0;
        return gu;
    }

    public static void AddFormToUsage(GrammaticalUsage gu, int f)
    {
        if (gu.Used is not null) f = Lcon.SetId(f, 1 + gu.Used.AllocationId);
        if (gu.NoPossibleForms >= GrammaticalUsage.MaxGuForms) InternalErrorException.Raise("too many forms", "services/linguistics-module/Chapter 1/Stock Control.w", 177);
        gu.PossibleForms[gu.NoPossibleForms++] = f;
    }

    public static int FirstFormInUsage(GrammaticalUsage gu)
    {
        if (gu.NoPossibleForms == 0) InternalErrorException.Raise("unformed usage", "services/linguistics-module/Chapter 1/Stock Control.w", 182);
        return gu.PossibleForms[0];
    }

    public static void WriteUsage(LinguisticsModule m, TextStream? output, GrammaticalUsage gu, int desiderata)
    {
        if (gu.NoPossibleForms == 0) m.Foundation.WriteTo(output, "<unformed usage>");
        Lcon.WriteSet(m.Foundation, output, gu.PossibleForms, gu.NoPossibleForms, desiderata);
    }

    public static bool UsageMightBeSingular(GrammaticalUsage? gu)
    {
        if (gu is not null)
            for (var i = 0; i < gu.NoPossibleForms; i++)
                if (Lcon.GetNumber(gu.PossibleForms[i]) == Lcon.SingularNumber)
                    return true;
        return false;
    }

    public static bool UsageMightBeThirdPerson(GrammaticalUsage? gu)
    {
        if (gu is not null)
            for (var i = 0; i < gu.NoPossibleForms; i++)
                if (Lcon.GetPerson(gu.PossibleForms[i]) == Lcon.ThirdPerson)
                    return true;
        return false;
    }

    public static SmallWordSet NewSws(LinguisticsModule m, int capacity)
    {
        var sws = m.Foundation.Memory.Create<SmallWordSet>();
        sws.Used = 0;
        sws.Extent = capacity;
        sws.WordVe = new VocabularyEntry?[sws.Extent];
        sws.Results = new object?[sws.Extent];
        return sws;
    }

    public static object? FindInSws(SmallWordSet sws, VocabularyEntry? ve)
    {
        for (var i = 0; i < sws.Used; i++)
            if (ve == sws.WordVe[i])
                return sws.Results[i];
        return null;
    }

    public static void AddToSws(SmallWordSet sws, VocabularyEntry? ve, object? res)
    {
        if (sws.Used >= sws.Extent) InternalErrorException.Raise("small word set exhausted", "services/linguistics-module/Chapter 1/Stock Control.w", 250);
        sws.WordVe[sws.Used] = ve;
        sws.Results[sws.Used] = res;
        sws.Used++;
    }
}

public sealed partial class LinguisticsModule
{
    /// <summary>Upstream's <c>flat_array_of_stock</c>, indexed by allocation ID.</summary>
    internal LinguisticStockItem?[]? FlatArrayOfStock { get; set; }

    internal int FlatArrayOfStockExtent { get; set; }
}

/// <summary>Cardinal and ordinal numbers (upstream's <c>Cardinals::</c>).</summary>
public static class Cardinals
{
    internal static void PreformOptimiser(LinguisticsModule m)
    {
        var nti = m.Words.Nti;
        nti.EveryWordInMatchMustHaveMyNtiBit(m.Nonterminals.CardinalNumber);
        nti.EveryWordInMatchMustHaveMyNtiBit(m.Nonterminals.OrdinalNumber);
        for (var wn = 0; wn < m.Words.Lexer.LexerWordcount; wn++)
        {
            if (m.Words.Vocabulary.TestFlags(wn, Vocabulary.NumberMC) != 0)
                MarkAsCardinal(m.Words, m.Nonterminals, m.Words.Lexer.Word(wn)!);
            if (m.Words.Vocabulary.TestFlags(wn, Vocabulary.OrdinalMC) != 0)
                MarkAsOrdinal(m.Words, m.Nonterminals, m.Words.Lexer.Word(wn)!);
        }
    }

    public static void MarkAsCardinal(WordsModule w, LinguisticsNonterminals nts, VocabularyEntry ve) =>
        w.Nti.MarkVocabulary(ve, nts.CardinalNumber);

    public static void MarkAsOrdinal(WordsModule w, LinguisticsNonterminals nts, VocabularyEntry ve) =>
        w.Nti.MarkVocabulary(ve, nts.OrdinalNumber);

    internal static void EnableInWordForm(LinguisticsModule m)
    {
        var nts = m.Nonterminals;
        Nti.GiveNtReservedIncidenceBit(nts.CardinalNumber, Nti.CardinalResNtBit);
        Nti.GiveNtReservedIncidenceBit(nts.OrdinalNumber, Nti.OrdinalResNtBit);
        Quiddity.Words.Nonterminals.MakeNumbering(nts.CardinalNumberInWords);
        Quiddity.Words.Nonterminals.FlagWordsWith(nts.CardinalNumberInWords, Vocabulary.NumberMC);
        Quiddity.Words.Nonterminals.MakeNumbering(nts.OrdinalNumberInWords);
        Quiddity.Words.Nonterminals.FlagWordsWith(nts.OrdinalNumberInWords, Vocabulary.OrdinalMC);
    }
}
