// Ported from Inform 7, linguistics module: Chapter 2/Adjectives.w and Chapter 2/Articles.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>An adjective such as "empty" (upstream's <c>adjective</c>).</summary>
public sealed class Adjective : Allocated
{
    public LexicalCluster AdjectiveNames = null!;
    public LinguisticStockItem InStock = null!;

    /// <summary>Upstream's <c>adjective_compilation</c>, with <c>ADJECTIVE_COMPILATION_LINGUISTICS_CALLBACK</c>.</summary>
    public object? AdjectiveCompilation;

    /// <summary>Upstream's <c>adjective_meanings</c>, with <c>ADJECTIVE_MEANING_LINGUISTICS_CALLBACK</c>.</summary>
    public object? AdjectiveMeanings;
}

/// <summary>Adjectives (upstream's <c>Adjectives::</c>).</summary>
public static class Adjectives
{
    internal static void CreateCategory(LinguisticsModule m)
    {
        m.AdjectivesCategory = Stock.NewCategory(m, Str.Literal("adjective"));
        m.AdjectivesCategory.LogItem = (cat, data) => Log(m, (Adjective?)data);
    }

    public static Adjective? FromLcon(LinguisticsModule m, int lcon) => (Adjective?)Stock.FromLcon(m, lcon)?.Data;

    /// <summary>Declares an adjective, creating it only if it does not already exist.</summary>
    public static Adjective Declare(LinguisticsModule m, Wording wd, object? nl)
    {
        foreach (var existing in m.Foundation.Memory.LoopOver<Adjective>())
        {
            var c = Clusters.GetFormInLanguage(m.Inflections, existing.AdjectiveNames, false, nl);
            if (m.Words.Wordings.Match(c, wd)) return existing;
        }
        Adjective? adj = null;
        if (Wordings.Nonempty(wd)) adj = Parse(m, wd);
        if (adj is not null) return adj;
        adj = m.Foundation.Memory.Create<Adjective>();
        adj.AdjectiveNames = Clusters.New();
        Clusters.AddWithAgreements(m.Inflections, adj.AdjectiveNames, wd, nl);
        m.AdjectiveMeaningCallback?.Invoke(adj);
        m.AdjectiveCompilationCallback?.Invoke(adj, wd);
        // Register the new adjective with the lexicon module
        if (nl is null && Wordings.Nonempty(wd))
        {
            if (m.AdjectiveNameVetting is null || m.AdjectiveNameVetting(wd))
            {
                Quiddity.Lexicon.Lexicon.Register(m.Lexicon, LexiconModule.AdjectiveMC, wd, adj);
                foreach (var n in wd.WordNumbers()) m.Words.Nti.MarkWord(n, m.Nonterminals.AdjectiveName);
            }
        }
        adj.InStock = Stock.New(m, m.AdjectivesCategory, adj);
        return adj;
    }

    public static Wording GetNominativeSingular(LinguisticsModule m, Adjective adj) =>
        Clusters.GetForm(m.Inflections, adj.AdjectiveNames, false);

    public static Adjective? Parse(LinguisticsModule m, Wording wd)
    {
        if (m.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.AdjectiveName, wd) != 0)
            return (Adjective?)m.Words.Nonterminals.MostRecentResultP;
        return null;
    }

    /// <summary>Used in unit testing.</summary>
    public static void TestAdjective(LinguisticsModule m, TextStream? output, Wording wd)
    {
        var f = m.Foundation;
        var adj = Declare(m, wd, null);
        for (var g = Lcon.NeuterGender; g <= Lcon.FeminineGender; g++)
        {
            switch (g)
            {
                case Lcon.NeuterGender: f.WriteTo(output, "neuter "); break;
                case Lcon.MasculineGender: f.WriteTo(output, "masculine "); break;
                case Lcon.FeminineGender: f.WriteTo(output, "feminine "); break;
            }
            for (var n = 1; n <= 2; n++)
            {
                if (n == 1) f.WriteTo(output, "singular: ");
                else f.WriteTo(output, " / plural: ");
                var c = Clusters.GetFormGeneral(m.Inflections, adj.AdjectiveNames, null, n, g);
                f.WriteTo(output, "%W", c);
            }
            f.WriteTo(output, "^");
        }
    }

    public static void Log(LinguisticsModule m, Adjective? adj) => Write(m, m.Foundation.DebugLog, adj);

    public static void Write(LinguisticsModule m, TextStream? output, Adjective? adj)
    {
        if (adj is null)
        {
            m.Foundation.WriteTo(output, "<null adjectival phrase>");
            return;
        }
        var wd = GetNominativeSingular(m, adj);
        m.Foundation.WriteTo(output, "'%W'", wd);
    }
}

/// <summary>An article (upstream's <c>article</c>): in effect an enumeration of two.</summary>
public sealed class Article : Allocated
{
    public TextStream Name = null!;
    public LinguisticStockItem InStock = null!;
}

/// <summary>What a lexicon search returns when text matches a form of an article (upstream's <c>article_usage</c>).</summary>
public sealed class ArticleUsage : Allocated
{
    public Article ArticleUsed = null!;
    public VocabularyEntry? WordUsed;
    public GrammaticalUsage Usage = null!;
}

/// <summary>Articles (upstream's <c>Articles::</c>).</summary>
public static class Articles
{
    /// <summary>Upstream's <c>ARTICLE_SWS_CAPACITY</c>.</summary>
    public const int ArticleSwsCapacity = 4 * Lcon.NoKnownGenders * Lcon.NoKnownNumbers * Lcon.MaxGrammaticalCases;

    public static void WriteUsage(LinguisticsModule m, TextStream? output, ArticleUsage au)
    {
        m.Foundation.WriteTo(output, " {%S '%V'", au.ArticleUsed.Name, au.WordUsed);
        Stock.WriteUsage(m, output, au.Usage, Lcon.GenderLcw + Lcon.NumberLcw + Lcon.CaseLcw);
        m.Foundation.WriteTo(output, "}");
    }

    internal static void CreateCategory(LinguisticsModule m)
    {
        m.ArticlesCategory = Stock.NewCategory(m, Str.Literal("article"));
        m.ArticlesCategory.LogItem = (cat, data) => m.Foundation.Log("%S", ((Article)data!).Name);
        m.DefiniteArticle = New(m, Str.Literal("definite"));
        m.IndefiniteArticle = New(m, Str.Literal("indefinite"));
    }

    public static Article New(LinguisticsModule m, TextStream name)
    {
        var p = m.Foundation.Memory.Create<Article>();
        p.Name = Str.Duplicate(name);
        p.InStock = Stock.New(m, m.ArticlesCategory, p);
        return p;
    }

    public static Article? FromLcon(LinguisticsModule m, int lcon) => (Article?)Stock.FromLcon(m, lcon)?.Data;

    public static void WriteLcon(LinguisticsModule m, TextStream? output, int lcon)
    {
        var p = FromLcon(m, lcon)!;
        m.Foundation.WriteTo(output, " %S ", p.Name);
        Lcon.WriteNumber(m.Foundation, output, Lcon.GetNumber(lcon));
        Lcon.WriteGender(m.Foundation, output, Lcon.GetGender(lcon));
    }

    public static bool MayBeDefinite(LinguisticsModule m, ArticleUsage? au) =>
        au is not null && au.ArticleUsed == m.DefiniteArticle;

    internal static void MarkForPreform(LinguisticsModule m)
    {
        var nts = m.Nonterminals;
        Nti.GiveNtReservedIncidenceBit(nts.Article, Nti.ArticleResNtBit);
        Nti.GiveNtReservedIncidenceBit(nts.DefiniteArticle, Nti.ArticleResNtBit);
        Nti.GiveNtReservedIncidenceBit(nts.IndefiniteArticle, Nti.ArticleResNtBit);
        Nti.GiveNtReservedIncidenceBit(nts.DefiniteArticleTable, Nti.ArticleResNtBit);
        Nti.GiveNtReservedIncidenceBit(nts.IndefiniteArticleTable, Nti.ArticleResNtBit);
    }

    public static Wording RemoveThe(LinguisticsModule m, Wording wd)
    {
        if (Wordings.Length(wd) > 1 &&
            m.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.OptionalDefiniteArticle, wd) != 0)
            return m.Nonterminals.OptionalDefiniteArticle.GetRW(1);
        return wd;
    }

    public static Wording RemoveArticle(LinguisticsModule m, Wording wd)
    {
        if (Wordings.Nonempty(wd))
        {
            m.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.OptionalArticle, wd);
            return m.Nonterminals.OptionalArticle.GetRW(1);
        }
        return wd;
    }

    public static void CreateSmallWordSets(LinguisticsModule m)
    {
        var nts = m.Nonterminals;
        m.ArticleSws = Stock.NewSws(m, ArticleSwsCapacity);
        Add(m, m.ArticleSws, nts.DefiniteArticleTable, m.DefiniteArticle);
        Add(m, m.ArticleSws, nts.IndefiniteArticleTable, m.IndefiniteArticle);
        m.DefiniteArticleSws = Stock.NewSws(m, ArticleSwsCapacity);
        Add(m, m.DefiniteArticleSws, nts.DefiniteArticleTable, m.DefiniteArticle);
        m.IndefiniteArticleSws = Stock.NewSws(m, ArticleSwsCapacity);
        Add(m, m.IndefiniteArticleSws, nts.IndefiniteArticleTable, m.IndefiniteArticle);
    }

    /// <summary>Extracts inflected forms from a nonterminal table into a small word set.</summary>
    public static SmallWordSet Add(LinguisticsModule m, SmallWordSet sws, Nonterminal nt, Article a)
    {
        foreach (var pl in nt.ProductionLists)
        {
            var c = 0;
            foreach (var pr in pl.Productions)
            {
                var t = 0;
                for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
                {
                    for (var alt = pt; alt is not null; alt = alt.AlternativePtoken)
                    {
                        if (alt.PtokenCategory != PToken.FixedWordPtc)
                            m.Words.PreformUtilities.ProductionError(nt, pr, "article sets must contain single fixed words");
                        else
                        {
                            var au = (ArticleUsage?)Stock.FindInSws(sws, alt.VePt);
                            if (au is null)
                            {
                                au = m.Foundation.Memory.Create<ArticleUsage>();
                                au.ArticleUsed = a;
                                au.WordUsed = alt.VePt;
                                au.Usage = Stock.NewUsage(m, a.InStock, null);
                                Stock.AddToSws(sws, alt.VePt, au);
                            }
                            var lcon = Stock.ToLcon(a.InStock);
                            lcon = Lcon.SetNumber(lcon, t % 2);
                            lcon = Lcon.SetGender(lcon, 1 + t / 2);
                            lcon = Lcon.SetCase(lcon, c);
                            Stock.AddFormToUsage(au.Usage, lcon);
                        }
                    }
                    t++;
                }
                c++;
            }
            if (c != Declensions.NoCases(m.Inflections, pl.DefinitionLanguage))
                m.Words.PreformUtilities.ProductionError(nt, null, "wrong number of cases in article set");
        }
        return sws;
    }

    /// <summary>The <c>linguistics-test</c> case <c>articles</c> calls this.</summary>
    public static void Test(LinguisticsModule m, TextStream? output)
    {
        m.Foundation.WriteTo(output, "article_sws:\n");
        WriteSws(m, output, m.ArticleSws!);
        m.Foundation.WriteTo(output, "definite_article_sws:\n");
        WriteSws(m, output, m.DefiniteArticleSws!);
        m.Foundation.WriteTo(output, "indefinite_article_sws:\n");
        WriteSws(m, output, m.IndefiniteArticleSws!);
    }

    public static void WriteSws(LinguisticsModule m, TextStream? output, SmallWordSet sws)
    {
        for (var i = 0; i < sws.Used; i++)
        {
            m.Foundation.WriteTo(output, "(%d) %V:", i, sws.WordVe[i]);
            WriteUsage(m, output, (ArticleUsage)sws.Results[i]!);
            m.Foundation.WriteTo(output, "\n");
        }
    }

    internal static ArticleUsage? Find(LinguisticsModule m, Func<LinguisticsModule, SmallWordSet?> which, Wording wd)
    {
        if (m.ArticleSws is null) CreateSmallWordSets(m);
        var ve = m.Words.Lexer.Word(Wordings.FirstWn(wd));
        return (ArticleUsage?)Stock.FindInSws(which(m)!, ve);
    }
}

public sealed partial class LinguisticsModule
{
    internal GrammaticalCategory AdjectivesCategory { get; set; } = null!;

    internal GrammaticalCategory ArticlesCategory { get; set; } = null!;

    /// <summary>Upstream's <c>definite_article</c>.</summary>
    public Article DefiniteArticle { get; internal set; } = null!;

    /// <summary>Upstream's <c>indefinite_article</c>.</summary>
    public Article IndefiniteArticle { get; internal set; } = null!;

    internal SmallWordSet? ArticleSws { get; set; }

    internal SmallWordSet? DefiniteArticleSws { get; set; }

    internal SmallWordSet? IndefiniteArticleSws { get; set; }
}
