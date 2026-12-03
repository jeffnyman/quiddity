// Ported from Inform 7, linguistics module: Chapter 2/Nouns.w and Chapter 2/Pronouns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>A common or proper noun (upstream's <c>noun</c>).</summary>
public sealed class Noun : Allocated
{
    public LexicalCluster Names = null!;

    /// <summary>Either <see cref="Nouns.CommonNoun"/> or <see cref="Nouns.ProperNoun"/>.</summary>
    public int NounSubclass;

    /// <summary>What the noun means (upstream's <c>general_pointer</c>).</summary>
    public object? Meaning;

    public uint RegistrationCategory;

    public LinguisticStockItem InStock = null!;

    /// <summary>Upstream's <c>compilation_data</c>, with <c>NOUN_COMPILATION_LINGUISTICS_CALLBACK</c>.</summary>
    public object? CompilationData;

    /// <summary>Upstream's <c>name_resolution</c>, with <c>NOUN_DISAMBIGUATION_LINGUISTICS_CALLBACK</c>.</summary>
    public object? NameResolution;
}

/// <summary>What a lexicon search returns when text matches a form of a noun (upstream's <c>noun_usage</c>).</summary>
public sealed class NounUsage : Allocated
{
    public Noun NounUsed = null!;
    public GrammaticalUsage Usage = null!;
}

/// <summary>Nouns (upstream's <c>Nouns::</c>).</summary>
public static class Nouns
{
    public const int CommonNoun = 1;
    public const int ProperNoun = 2;

    /// <summary>Upstream's <c>ADD_TO_LEXICON_NTOPT</c>: register the names with the lexicon.</summary>
    public const int AddToLexiconNtopt = 1;

    /// <summary>Upstream's <c>WITH_PLURAL_FORMS_NTOPT</c>: add plurals.</summary>
    public const int WithPluralFormsNtopt = 2;

    public static void WriteUsage(LinguisticsModule m, TextStream? output, NounUsage nu)
    {
        if (nu.NounUsed.NounSubclass == CommonNoun) m.Foundation.WriteTo(output, " {common");
        if (nu.NounUsed.NounSubclass == ProperNoun) m.Foundation.WriteTo(output, " {proper");
        Stock.WriteUsage(m, output, nu.Usage, Lcon.GenderLcw + Lcon.NumberLcw + Lcon.CaseLcw);
        m.Foundation.WriteTo(output, "}");
    }

    internal static void CreateCategory(LinguisticsModule m)
    {
        m.NounsCategory = Stock.NewCategory(m, Str.Literal("noun"));
        m.NounsCategory.LogItem = (cat, data) =>
        {
            var n = (Noun)data!;
            if (n.NounSubclass == CommonNoun) m.Foundation.Log("common: ");
            else m.Foundation.Log("proper: ");
            Log(m, n);
        };
    }

    public static Noun NewProperNoun(LinguisticsModule m, Wording wd, int gender, int options, uint mc,
        ParseNode? val, object? lang)
    {
        object? owner = null;
        if (val is not null) owner = val;
        return NewInner(m, wd, owner, ProperNoun, options, mc, lang, gender);
    }

    public static Noun NewCommonNoun(LinguisticsModule m, Wording wd, int gender, int options, uint mc,
        object? owner, object? lang) =>
        NewInner(m, wd, owner, CommonNoun, options, mc, lang, gender);

    public static Noun NewInner(LinguisticsModule m, Wording wd, object? owner, int p, int options, uint mc,
        object? lang, int gender)
    {
        var n = m.Foundation.Memory.Create<Noun>();
        n.Meaning = owner;
        n.RegistrationCategory = mc;
        n.NounSubclass = p;
        n.Names = Clusters.New();
        n.InStock = Stock.New(m, m.NounsCategory, n);
        if (Wordings.Nonempty(wd)) SupplyText(m, n, wd, lang, gender, Lcon.SingularNumber, options);
        m.NounCompilationCallback?.Invoke(n);
        return n;
    }

    public static int Subclass(Noun? n) => n is null ? 0 : n.NounSubclass;

    public static bool IsProper(Noun? n) => n is not null && n.NounSubclass == ProperNoun;

    public static bool IsCommon(Noun? n) => n is not null && n.NounSubclass == CommonNoun;

    public static void Log(LinguisticsModule m, Noun? n) => Write(m, m.Foundation.DebugLog, n);

    /// <summary>The <c>$z</c> logger (upstream registers it with <c>REGISTER_WRITER</c>, which makes a logger).</summary>
    public static void Write(LinguisticsModule m, TextStream? output, Noun? n)
    {
        if (n is null)
        {
            m.Foundation.WriteTo(output, "<untagged>");
            return;
        }
        var wd = NominativeSingular(m, n);
        if (Wordings.Nonempty(wd)) m.Foundation.WriteTo(output, "'%W'", wd);
    }

    /// <summary>Adds names to a noun, registering them with the lexicon if asked.</summary>
    public static void SupplyText(LinguisticsModule m, Noun n, Wording wd, object? lang, int gender, int number, int options)
    {
        var l = Clusters.Add(m.Inflections, n.Names, wd, lang, gender, number, (options & WithPluralFormsNtopt) != 0);
        if ((options & AddToLexiconNtopt) != 0)
        {
            foreach (var inf in l)
            {
                // Register an individual form with the lexicon
                var c = Declensions.NoCases(m.Inflections, lang);
                var done = new bool[Lcon.MaxGrammaticalCases];
                for (var i = 0; i < c; i++) done[i] = false;
                for (var i = 0; i < c; i++)
                    if (!done[i])
                    {
                        var nu = m.Foundation.Memory.Create<NounUsage>();
                        nu.NounUsed = n;
                        nu.Usage = Stock.NewUsage(m, n.InStock, lang);
                        var w = Declensions.InCase(m.Inflections, inf.Declined, i);
                        for (var j = 0; j < c; j++)
                            if (m.Words.Wordings.MatchCs(w, Declensions.InCase(m.Inflections, inf.Declined, j)))
                            {
                                done[j] = true;
                                Stock.AddFormToUsage(nu.Usage, inf.Declined.LconCased[j]);
                            }
                        Quiddity.Lexicon.Lexicon.Register(m.Lexicon, n.RegistrationCategory, w, nu);
                    }
            }
        }
    }

    public static Wording NominativeSingular(LinguisticsModule m, Noun? n)
    {
        if (n is null) return Wordings.EmptyWording;
        return Clusters.GetForm(m.Inflections, n.Names, false);
    }

    public static bool NominativeSingularIncludes(LinguisticsModule m, Noun? n, VocabularyEntry? wd)
    {
        if (n is null) return false;
        var w = NominativeSingular(m, n);
        foreach (var i in w.WordNumbers())
            if (wd == m.Words.Lexer.Word(i))
                return true;
        return false;
    }

    public static Wording Nominative(LinguisticsModule m, Noun n, bool pluralFlag) =>
        Clusters.GetForm(m.Inflections, n.Names, pluralFlag);

    public static Wording NominativeInLanguage(LinguisticsModule m, Noun n, bool pluralFlag, object? lang) =>
        Clusters.GetFormInLanguage(m.Inflections, n.Names, pluralFlag, lang);

    public static void SetNominativePluralInLanguage(LinguisticsModule m, Noun n, Wording wd, object? lang) =>
        Clusters.SetPluralInLanguage(m.Inflections, n.Names, wd, lang);

    public static object? Meaning(Noun? n) => n?.Meaning;

    /// <summary>Chooses among the alternatives in a list of lexicon results.</summary>
    public static NounUsage? Disambiguate(LinguisticsModule m, ParseNode p, bool commonOnly)
    {
        NounUsage? firstNt = null;
        // If only one of the possible matches is eligible, return that
        var candidates = 0;
        for (var p2 = p; p2 is not null; p2 = p2.NextAlternative)
        {
            var nu = UsageFromExcerptMeaning(m.Lexicon.Meaning.Get(p2)!);
            if (IsEligibleMatch(nu.NounUsed, commonOnly))
            {
                firstNt = nu;
                candidates++;
            }
        }
        if (candidates <= 1) return firstNt;

        // If the callback can choose from multiple matches, return that
        if (m.NounDisambiguationCallback is not null)
        {
            var bestNt = m.NounDisambiguationCallback(p, commonOnly);
            if (bestNt is not null) return bestNt;
        }

        // Otherwise, return the first match
        return firstNt;
    }

    public static bool IsEligibleMatch(Noun nt, bool commonOnly) => !commonOnly || IsCommon(nt);

    /// <summary>Recognises a noun phrase node as a noun, if it is one.</summary>
    public static void Recognise(LinguisticsModule m, ParseNode p)
    {
        var q = Quiddity.Lexicon.Lexicon.Retrieve(m.Lexicon, LexiconModule.NounMC + LexiconModule.ExactNounMC, Node.GetText(p));
        if (q is not null) SetNodeToBeUsageOfNoun(m, p, Disambiguate(m, q, false)!);
    }

    public static void SetNodeToBeUsageOfNoun(LinguisticsModule m, ParseNode p, NounUsage nu)
    {
        if (nu.NounUsed.NounSubclass == CommonNoun) Node.SetType(p, Diagrams.CommonNounNt);
        else Node.SetType(p, Diagrams.ProperNounNt);
        m.Annot.Noun.Set(p, nu);
    }

    public static Noun FromExcerptMeaning(ExcerptMeaning em) => ((NounUsage)Quiddity.Lexicon.Lexicon.GetData(em)!).NounUsed;

    public static NounUsage UsageFromExcerptMeaning(ExcerptMeaning em) => (NounUsage)Quiddity.Lexicon.Lexicon.GetData(em)!;

    /// <summary>The lexicon's <c>PN_FROM_EM_LEXICON_CALLBACK</c>.</summary>
    public static ParseNode ExtractNounAsRvalue(LinguisticsModule m, ExcerptMeaning em)
    {
        var data = Quiddity.Lexicon.Lexicon.GetData(em);
        if (data is NounUsage nu) data = nu.NounUsed.Meaning;
        ParseNode thisResult;
        if (data is ParseNode val)
        {
            thisResult = Node.New(m.Syntax, NodeType.InvalidNt);
            Node.Copy(thisResult, val);
        }
        else
        {
            thisResult = Node.New(m.Syntax, em.MeaningCode);
        }
        m.Lexicon.Meaning.Set(thisResult, em);
        return thisResult;
    }
}

/// <summary>A pronoun (upstream's <c>pronoun</c>).</summary>
public sealed class Pronoun : Allocated
{
    public TextStream Name = null!;
    public LinguisticStockItem InStock = null!;
}

/// <summary>What a lexicon search returns when text matches a form of a pronoun (upstream's <c>pronoun_usage</c>).</summary>
public sealed class PronounUsage : Allocated
{
    public Pronoun PronounUsed = null!;
    public GrammaticalUsage Usage = null!;
}

/// <summary>Pronouns (upstream's <c>Pronouns::</c>).</summary>
public static class Pronouns
{
    /// <summary>Upstream's <c>PRONOUN_SWS_CAPACITY</c>.</summary>
    public const int PronounSwsCapacity = 4 * Lcon.NoKnownGenders * Lcon.NoKnownNumbers * Lcon.MaxGrammaticalCases;

    public static void WriteUsage(LinguisticsModule m, TextStream? output, PronounUsage pu)
    {
        m.Foundation.WriteTo(output, " {%S", pu.PronounUsed.Name);
        Stock.WriteUsage(m, output, pu.Usage, Lcon.PersonLcw + Lcon.GenderLcw + Lcon.NumberLcw + Lcon.CaseLcw);
        m.Foundation.WriteTo(output, "}");
    }

    internal static void CreateCategory(LinguisticsModule m)
    {
        m.PronounsCategory = Stock.NewCategory(m, Str.Literal("pronoun"));
        m.PronounsCategory.LogItem = (cat, data) => m.Foundation.Log("%S", ((Pronoun)data!).Name);
        m.FirstPersonPronoun = New(m, Str.Literal("first person pronoun"));
        m.SecondPersonPronoun = New(m, Str.Literal("second person pronoun"));
        m.ThirdPersonPronoun = New(m, Str.Literal("third person pronoun"));
        m.FirstPersonPossessivePronoun = New(m, Str.Literal("first person possessive pronoun"));
        m.SecondPersonPossessivePronoun = New(m, Str.Literal("second person possessive pronoun"));
        m.ThirdPersonPossessivePronoun = New(m, Str.Literal("third person possessive pronoun"));
        m.HerePronoun = New(m, Str.Literal("location pronoun"));
        m.ImpliedPronoun = New(m, Str.Literal("implied pronoun"));
    }

    public static Pronoun New(LinguisticsModule m, TextStream name)
    {
        var p = m.Foundation.Memory.Create<Pronoun>();
        p.Name = Str.Duplicate(name);
        p.InStock = Stock.New(m, m.PronounsCategory, p);
        return p;
    }

    public static PronounUsage? GetImplied(LinguisticsModule m) => m.ImpliedPronounUsage;

    public static void CreateSmallWordSets(LinguisticsModule m)
    {
        var nts = m.Nonterminals;
        m.PronounsSws = Stock.NewSws(m, PronounSwsCapacity);
        Add(m, m.PronounsSws, nts.FirstPersonPronounTable, -1, Lcon.FirstPerson, m.FirstPersonPronoun);
        Add(m, m.PronounsSws, nts.SecondPersonPronounTable, -1, Lcon.SecondPerson, m.SecondPersonPronoun);
        Add(m, m.PronounsSws, nts.ThirdPersonPronounTable, -1, Lcon.ThirdPerson, m.ThirdPersonPronoun);

        m.SubjectPronounsSws = Stock.NewSws(m, PronounSwsCapacity);
        Add(m, m.SubjectPronounsSws, nts.FirstPersonPronounTable, Lcon.NominativeCase, Lcon.FirstPerson, m.FirstPersonPronoun);
        Add(m, m.SubjectPronounsSws, nts.SecondPersonPronounTable, Lcon.NominativeCase, Lcon.SecondPerson, m.SecondPersonPronoun);
        Add(m, m.SubjectPronounsSws, nts.ThirdPersonPronounTable, Lcon.NominativeCase, Lcon.ThirdPerson, m.ThirdPersonPronoun);

        m.ObjectPronounsSws = Stock.NewSws(m, PronounSwsCapacity);
        Add(m, m.ObjectPronounsSws, nts.FirstPersonPronounTable, Lcon.AccusativeCase, Lcon.FirstPerson, m.FirstPersonPronoun);
        Add(m, m.ObjectPronounsSws, nts.SecondPersonPronounTable, Lcon.AccusativeCase, Lcon.SecondPerson, m.SecondPersonPronoun);
        Add(m, m.ObjectPronounsSws, nts.ThirdPersonPronounTable, Lcon.AccusativeCase, Lcon.ThirdPerson, m.ThirdPersonPronoun);

        m.PossessivePronounsSws = Stock.NewSws(m, PronounSwsCapacity);
        Add(m, m.PossessivePronounsSws, nts.FirstPersonPossessivePronounTable, -1, Lcon.FirstPerson, m.FirstPersonPossessivePronoun);
        Add(m, m.PossessivePronounsSws, nts.SecondPersonPossessivePronounTable, -1, Lcon.SecondPerson, m.SecondPersonPossessivePronoun);
        Add(m, m.PossessivePronounsSws, nts.ThirdPersonPossessivePronounTable, -1, Lcon.ThirdPerson, m.ThirdPersonPossessivePronoun);

        m.FirstPersonPossessivePronounsSws = Stock.NewSws(m, PronounSwsCapacity);
        Add(m, m.FirstPersonPossessivePronounsSws, nts.FirstPersonPossessivePronounTable, -1, Lcon.FirstPerson, m.FirstPersonPossessivePronoun);
        m.SecondPersonPossessivePronounsSws = Stock.NewSws(m, PronounSwsCapacity);
        Add(m, m.SecondPersonPossessivePronounsSws, nts.SecondPersonPossessivePronounTable, -1, Lcon.SecondPerson, m.SecondPersonPossessivePronoun);
        m.ThirdPersonPossessivePronounsSws = Stock.NewSws(m, PronounSwsCapacity);
        Add(m, m.ThirdPersonPossessivePronounsSws, nts.ThirdPersonPossessivePronounTable, -1, Lcon.ThirdPerson, m.ThirdPersonPossessivePronoun);

        m.HerePronounsSws = Stock.NewSws(m, PronounSwsCapacity);
        Add(m, m.HerePronounsSws, nts.HerePronounTable, -1, Lcon.ThirdPerson, m.HerePronoun);

        m.ImpliedPronounUsage = m.Foundation.Memory.Create<PronounUsage>();
        m.ImpliedPronounUsage.PronounUsed = m.ImpliedPronoun;
        m.ImpliedPronounUsage.Usage = Stock.NewUsage(m, m.ImpliedPronoun.InStock, null);
    }

    /// <summary>Extracts inflected forms from a nonterminal table into a small word set.</summary>
    public static SmallWordSet Add(LinguisticsModule m, SmallWordSet sws, Nonterminal nt, int filterCase, int person, Pronoun p)
    {
        foreach (var pl in nt.ProductionLists)
        {
            var c = 0;
            foreach (var pr in pl.Productions)
            {
                if (filterCase < 0 || filterCase == c)
                {
                    var t = 0;
                    for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
                    {
                        for (var alt = pt; alt is not null; alt = alt.AlternativePtoken)
                        {
                            if (alt.PtokenCategory != PToken.FixedWordPtc)
                                m.Words.PreformUtilities.ProductionError(nt, pr, "pronoun sets must contain single fixed words");
                            else
                            {
                                var pu = (PronounUsage?)Stock.FindInSws(sws, alt.VePt);
                                if (pu is null)
                                {
                                    pu = m.Foundation.Memory.Create<PronounUsage>();
                                    pu.PronounUsed = p;
                                    pu.Usage = Stock.NewUsage(m, p.InStock, null);
                                    Stock.AddToSws(sws, alt.VePt, pu);
                                }
                                var lcon = Stock.ToLcon(p.InStock);
                                lcon = Lcon.SetNumber(lcon, t % 2);
                                lcon = Lcon.SetGender(lcon, 1 + t / 2);
                                lcon = Lcon.SetCase(lcon, c);
                                lcon = Lcon.SetPerson(lcon, person);
                                Stock.AddFormToUsage(pu.Usage, lcon);
                            }
                        }
                        t++;
                    }
                }
                c++;
            }
            if (c != Declensions.NoCases(m.Inflections, pl.DefinitionLanguage))
                m.Words.PreformUtilities.ProductionError(nt, null, "wrong number of cases in pronoun set");
        }
        return sws;
    }

    internal static PronounUsage? Find(LinguisticsModule m, Func<LinguisticsModule, SmallWordSet?> which, Wording wd)
    {
        if (m.PronounsSws is null) CreateSmallWordSets(m);
        var ve = m.Words.Lexer.Word(Wordings.FirstWn(wd));
        return (PronounUsage?)Stock.FindInSws(which(m)!, ve);
    }

    /// <summary>The <c>linguistics-test</c> case <c>pronouns</c> calls this.</summary>
    public static void Test(LinguisticsModule m, TextStream? output)
    {
        var f = m.Foundation;
        f.WriteTo(output, "pronouns_sws:\n");
        WriteSws(m, output, m.PronounsSws!);
        f.WriteTo(output, "subject_pronouns_sws:\n");
        WriteSws(m, output, m.SubjectPronounsSws!);
        f.WriteTo(output, "object_pronouns_sws:\n");
        WriteSws(m, output, m.ObjectPronounsSws!);
        f.WriteTo(output, "possessive_pronouns_sws:\n");
        WriteSws(m, output, m.PossessivePronounsSws!);
        f.WriteTo(output, "first_person_possessive_pronouns_sws:\n");
        WriteSws(m, output, m.FirstPersonPossessivePronounsSws!);
        f.WriteTo(output, "second_person_possessive_pronouns_sws:\n");
        WriteSws(m, output, m.SecondPersonPossessivePronounsSws!);
        f.WriteTo(output, "third_person_possessive_pronouns_sws:\n");
        WriteSws(m, output, m.ThirdPersonPossessivePronounsSws!);
    }

    public static void WriteSws(LinguisticsModule m, TextStream? output, SmallWordSet sws)
    {
        for (var i = 0; i < sws.Used; i++)
        {
            m.Foundation.WriteTo(output, "(%d) %V:", i, sws.WordVe[i]);
            WriteUsage(m, output, (PronounUsage)sws.Results[i]!);
            m.Foundation.WriteTo(output, "\n");
        }
    }
}

public sealed partial class LinguisticsModule
{
    internal GrammaticalCategory NounsCategory { get; set; } = null!;

    internal GrammaticalCategory PronounsCategory { get; set; } = null!;

    public Pronoun FirstPersonPronoun { get; internal set; } = null!;
    public Pronoun SecondPersonPronoun { get; internal set; } = null!;
    public Pronoun ThirdPersonPronoun { get; internal set; } = null!;
    public Pronoun FirstPersonPossessivePronoun { get; internal set; } = null!;
    public Pronoun SecondPersonPossessivePronoun { get; internal set; } = null!;
    public Pronoun ThirdPersonPossessivePronoun { get; internal set; } = null!;
    public Pronoun HerePronoun { get; internal set; } = null!;
    public Pronoun ImpliedPronoun { get; internal set; } = null!;

    internal SmallWordSet? PronounsSws { get; set; }
    internal SmallWordSet? SubjectPronounsSws { get; set; }
    internal SmallWordSet? ObjectPronounsSws { get; set; }
    internal SmallWordSet? PossessivePronounsSws { get; set; }
    internal SmallWordSet? FirstPersonPossessivePronounsSws { get; set; }
    internal SmallWordSet? SecondPersonPossessivePronounsSws { get; set; }
    internal SmallWordSet? ThirdPersonPossessivePronounsSws { get; set; }
    internal SmallWordSet? HerePronounsSws { get; set; }
    internal PronounUsage? ImpliedPronounUsage { get; set; }
}
