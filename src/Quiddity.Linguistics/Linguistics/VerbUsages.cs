// Ported from Inform 7, linguistics module: Chapter 3/Verb Usages.w and Chapter 3/Prepositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>A form of a verb which the parser recognises, such as "is not" (upstream's <c>verb_usage</c>).</summary>
public sealed class VerbUsage : Allocated
{
    /// <summary>Includes verb, voice, tense, sense.</summary>
    public GrammaticalUsage Usage = null!;

    /// <summary>The text to recognise.</summary>
    public WordAssemblage VuText;

    /// <summary>For verbs like "to Hoover" or "to Google".</summary>
    public bool VuAllowUnexpectedUpperCase;

    /// <summary>Within a linked list of all usages in length order.</summary>
    public VerbUsage? NextInSearchList;

    /// <summary>Within the linked list for this tier.</summary>
    public VerbUsage? NextWithinTier;

    /// <summary>For use if problem messages are needed.</summary>
    public ParseNode? WhereVuCreated;

    public LinguisticStockItem? InStock;

    /// <summary>For use when indexing.</summary>
    public VerbConjugation? VuLexEntry;
}

/// <summary>A tier of verb usages with a common search priority (upstream's <c>verb_usage_tier</c>).</summary>
public sealed class VerbUsageTier : Allocated
{
    public int Priority;

    /// <summary>The head of the linked list for this tier.</summary>
    public VerbUsage? TierContents;

    public VerbUsageTier? NextTier;
}

/// <summary>Verb usages (upstream's <c>VerbUsages::</c>).</summary>
public static class VerbUsages
{
    /// <summary>Upstream's <c>MAX_POSSIBLE_VERB_USAGES</c>.</summary>
    public const int MaxPossibleVerbUsages = Lcon.NoKnownNumbers * Lcon.NoKnownPersons * Lcon.NoKnownTenses * Lcon.NoKnownSenses;

    public static void WriteUsage(LinguisticsModule m, TextStream? output, VerbUsage? vu)
    {
        var f = m.Foundation;
        if (vu is null)
        {
            f.WriteTo(output, "(null verb usage)");
            return;
        }
        f.WriteTo(output, " {verb");
        var v = GetVerb(m, vu);
        if (v is not null) f.WriteTo(output, " '%A'", v.Conjugation!.Infinitive);
        Stock.WriteUsage(m, output, vu.Usage, Lcon.SenseLcw + Lcon.VoiceLcw + Lcon.TenseLcw + Lcon.PersonLcw + Lcon.NumberLcw);
        f.WriteTo(output, "}");
    }

    public static void LogAll(LinguisticsModule m)
    {
        var f = m.Foundation;
        f.Log("The current S-grammar has the following verb and preposition usages:\n");
        foreach (var vu in f.Memory.LoopOver<VerbUsage>())
        {
            WriteUsage(m, f.DebugLog, vu);
            f.Log("\n");
        }
        foreach (var prep in f.Memory.LoopOver<Preposition>())
            f.Log("$p\n", prep);
    }

    /// <summary>Every usage, longest first (upstream's <c>LOOP_OVER_USAGES</c>).</summary>
    public static IEnumerable<VerbUsage> All(LinguisticsModule m)
    {
        for (var vu = m.VuSearchList; vu is not null; vu = vu.NextInSearchList)
            yield return vu;
    }

    public static VerbUsage? New(LinguisticsModule m, WordAssemblage wa, bool unexpectedUpperCasingUsed,
        GrammaticalUsage usage, ParseNode? where)
    {
        if (!WordAssemblages.Nonempty(wa)) return null;
        m.Foundation.LogIf(m.VerbUsagesDA, "new usage: '%A'\n", wa);
        MarkAsVerb(m, WordAssemblages.FirstWord(wa)!);
        var vu = m.Foundation.Memory.Create<VerbUsage>();
        vu.VuText = wa;
        vu.VuLexEntry = m.CurrentMainVerb;
        vu.WhereVuCreated = where;
        vu.Usage = usage;
        vu.VuAllowUnexpectedUpperCase = unexpectedUpperCasingUsed;
        vu.NextWithinTier = null;
        vu.NextInSearchList = null;
        // Add to the length-order search list
        if (m.VuSearchList is null) m.VuSearchList = vu;
        else
        {
            for (VerbUsage? evu = m.VuSearchList, prev = null; evu is not null; prev = evu, evu = evu.NextInSearchList)
            {
                if (WordAssemblages.Longer(wa, evu.VuText) > 0)
                {
                    vu.NextInSearchList = evu;
                    if (prev is null) m.VuSearchList = vu;
                    else prev.NextInSearchList = vu;
                    break;
                }
                if (evu.NextInSearchList is null)
                {
                    evu.NextInSearchList = vu;
                    break;
                }
            }
        }
        return vu;
    }

    /// <summary>Registers every usage of a verb, in every voice, tense, sense, person and number.</summary>
    public static void RegisterAllUsagesOfVerb(LinguisticsModule m, Verb vi, bool unexpectedUpperCasingUsed,
        int priority, ParseNode? where)
    {
        var vc = vi.Conjugation;
        if (vc is null) return;
        m.CurrentMainVerb = vc;
        RegisterVoicesOfVerb(m, vc, Lcon.ActiveVoice, vi, unexpectedUpperCasingUsed, priority, where);
        if (vi != m.CopularVerb)
        {
            RegisterVoicesOfVerb(m, vc, Lcon.PassiveVoice, vi, unexpectedUpperCasingUsed, priority, where);
            // Add present participle forms
            if (WordAssemblages.Nonempty(vc.PresentParticiple))
            {
                var prep = Prepositions.Make(m, vc.PresentParticiple, unexpectedUpperCasingUsed, where);
                Verbs.AddForm(m, m.CopularVerb, prep, null, VerbMeanings.Indirected(m, vi, false), Verbs.SvoFsBit);
            }
        }
    }

    public static void RegisterVoicesOfVerb(LinguisticsModule m, VerbConjugation vc, int voice, Verb vi,
        bool unexpectedUpperCasingUsed, int priority, ParseNode? where)
    {
        var vt = vc.Tabulations[voice];
        if (WordAssemblages.Nonempty(vt.ToBeAuxiliary))
        {
            var prep = Prepositions.Make(m, vt.ToBeAuxiliary, unexpectedUpperCasingUsed, where);
            Verbs.AddForm(m, m.CopularVerb, prep, null, VerbMeanings.Indirected(m, vi, voice == Lcon.PassiveVoice),
                Verbs.SvoFsBit);
            return;
        }
        var toDo = 0;
        var lconsToDo = new int[MaxPossibleVerbUsages];
        var prioritiesToDo = new int[MaxPossibleVerbUsages];
        var copularMarker = new int[MaxPossibleVerbUsages];
        var done = new bool[MaxPossibleVerbUsages];
        var waToDo = new WordAssemblage[MaxPossibleVerbUsages];

        void RegisterForTenseAndSense(int tense, int sense)
        {
            for (var number = 0; number < Lcon.NoKnownNumbers; number++)
                for (var person = 0; person < Lcon.NoKnownPersons; person++)
                {
                    var p = priority;
                    if (m.AllowVerbInAssertions is not null)
                    {
                        if (!m.AllowVerbInAssertions(vc, tense, sense, person)) p = 0;
                    }
                    else if (!AllowInAssertions(vc, tense, sense, person)) p = 0;
                    if (p == 0)
                    {
                        if (m.AllowVerb is not null)
                        {
                            if (!m.AllowVerb(vc, tense, sense, person)) p = -1;
                        }
                        else if (!AllowGenerally(vc, tense, sense, person)) p = -1;
                    }
                    if (p >= 0)
                    {
                        var l = Verbs.ToLcon(vi);
                        l = Lcon.SetVoice(l, voice);
                        l = Lcon.SetTense(l, tense);
                        l = Lcon.SetSense(l, sense);
                        l = Lcon.SetPerson(l, person);
                        l = Lcon.SetNumber(l, number);
                        lconsToDo[toDo] = l;
                        prioritiesToDo[toDo] = p;
                        done[toDo] = false;
                        waToDo[toDo] = vt.VcText[tense, sense, person, number];
                        copularMarker[toDo] = 0;
                        if (vi == m.CopularVerb)
                        {
                            if (tense == Lcon.IsTense && person == Lcon.ThirdPerson && number == Lcon.SingularNumber)
                            {
                                if (sense == 1) copularMarker[toDo] = -1;
                                else copularMarker[toDo] = 1;
                            }
                        }
                        toDo++;
                    }
                }
        }

        void RegisterPair(int t1, int t2)
        {
            for (var sense = 1; sense >= 0; sense--)
            {
                RegisterForTenseAndSense(t1, sense);
                RegisterForTenseAndSense(t2, sense);
            }
        }

        for (var tense = Lcon.WillbeTense; tense < Lcon.NoKnownTenses; tense++)
            for (var sense = 1; sense >= 0; sense--)
                RegisterForTenseAndSense(tense, sense);
        RegisterPair(Lcon.HasbeenTense, Lcon.HadbeenTense);
        RegisterPair(Lcon.IsTense, Lcon.WasTense);

        // Register the usages
        for (var i = 0; i < toDo; i++)
            if (!done[i])
            {
                var maxPriority = -1;
                var gu = Stock.NewUsage(m, vi.InStock, DefaultLanguage.Get(m.Inflections, null));
                for (var j = 0; j < toDo; j++)
                    if (WordAssemblages.Eq(waToDo[i], waToDo[j]))
                    {
                        done[j] = true;
                        Stock.AddFormToUsage(gu, lconsToDo[j]);
                        if (prioritiesToDo[j] > maxPriority) maxPriority = prioritiesToDo[j];
                    }
                var vu = New(m, waToDo[i], unexpectedUpperCasingUsed, gu, where);
                if (vu is not null) SetSearchPriority(m, vu, maxPriority);
                if (copularMarker[i] == 1) m.RegularToBe = vu;
                if (copularMarker[i] == -1) m.NegatedToBe = vu;
            }
    }

    public static bool AllowInAssertions(VerbConjugation vc, int tense, int sense, int person) =>
        tense == Lcon.IsTense && sense == Lcon.PositiveSense && person == Lcon.ThirdPerson;

    public static bool AllowGenerally(VerbConjugation vc, int tense, int sense, int person) =>
        (tense == Lcon.IsTense || tense == Lcon.WasTense || tense == Lcon.HasbeenTense || tense == Lcon.HadbeenTense) &&
        person == Lcon.ThirdPerson;

    public static void SetSearchPriority(LinguisticsModule m, VerbUsage vu, int p)
    {
        VerbUsageTier? tier = m.FirstSearchTier, lastTier = null;
        m.Foundation.LogIf(m.VerbUsagesDA, "Usage '%A' has priority %d\n", vu.VuText, p);
        while (tier is not null && tier.Priority <= p)
        {
            if (tier.Priority == p)
            {
                AddToTier(vu, tier);
                return;
            }
            lastTier = tier;
            tier = tier.NextTier;
        }
        tier = m.Foundation.Memory.Create<VerbUsageTier>();
        tier.Priority = p;
        tier.TierContents = null;
        AddToTier(vu, tier);
        if (lastTier is not null)
        {
            tier.NextTier = lastTier.NextTier;
            lastTier.NextTier = tier;
        }
        else
        {
            tier.NextTier = m.FirstSearchTier;
            m.FirstSearchTier = tier;
        }
    }

    public static void AddToTier(VerbUsage vu, VerbUsageTier tier)
    {
        var known = tier.TierContents;
        while (known?.NextWithinTier is not null) known = known.NextWithinTier;
        if (known is not null) known.NextWithinTier = vu;
        else tier.TierContents = vu;
        vu.NextWithinTier = null;
    }

    public static bool IsForeign(LinguisticsModule m, VerbUsage vu)
    {
        var v = GetVerb(m, vu);
        return v is not null && v.Conjugation!.DefinedIn is not null &&
            v.Conjugation.DefinedIn != DefaultLanguage.Get(m.Inflections, null);
    }

    public static IVerbMeaningRelation? GetRegularMeaning(LinguisticsModule m, VerbUsage? vu, Preposition? prep,
        Preposition? secondPrep)
    {
        if (vu is null) return null;
        var root = VerbMeanings.GetRegularMeaningOfForm(m, Verbs.FindForm(GetVerb(m, vu), prep, secondPrep));
        if (root is not null && GetVoice(vu) == Lcon.PassiveVoice && root != m.VerbMeaningEquality)
            root = VerbMeanings.ReverseVMT(m, root);
        return root;
    }

    public static Verb? GetVerb(LinguisticsModule m, VerbUsage? vu) =>
        vu is not null ? Verbs.FromLcon(m, Stock.FirstFormInUsage(vu.Usage)) : null;

    public static int GetVoice(VerbUsage vu) => Lcon.GetVoice(Stock.FirstFormInUsage(vu.Usage));

    public static int GetTenseUsed(VerbUsage vu) => Lcon.GetTense(Stock.FirstFormInUsage(vu.Usage));

    public static bool IsUsedNegatively(VerbUsage vu) => Lcon.GetSense(Stock.FirstFormInUsage(vu.Usage)) == Lcon.NegativeSense;

    /// <summary>The word number after the usage at the start of the text, or -1 if it is not there.</summary>
    public static int ParseAgainstVerb(LinguisticsModule m, Wording wd, VerbUsage vu)
    {
        if (!vu.VuAllowUnexpectedUpperCase && m.Words.Word.UnexpectedlyUpperCase(Wordings.FirstWn(wd))) return -1;
        return m.Words.WordAssemblages.ParseAsStrictlyInitialText(wd, vu.VuText);
    }

    public static void MarkAsVerb(LinguisticsModule m, VocabularyEntry ve)
    {
        var nti = m.Words.Nti;
        var nts = m.Nonterminals;
        nti.MarkVocabulary(ve, nts.NonimperativeVerb);
        nti.MarkVocabulary(ve, nts.CopularVerb);
        nti.MarkVocabulary(ve, nts.NegatedNoncopularVerbPresent);
        nti.MarkVocabulary(ve, nts.UniversalVerb);
        nti.MarkVocabulary(ve, nts.NegatedVerb);
        nti.MarkVocabulary(ve, nts.PastTenseVerb);
    }

    internal static void PreformOptimiser(LinguisticsModule m)
    {
        var nti = m.Words.Nti;
        var nts = m.Nonterminals;
        nti.FirstWordInMatchMustHaveMyNtiBit(nts.NonimperativeVerb);
        nti.FirstWordInMatchMustHaveMyNtiBit(nts.CopularVerb);
        nti.FirstWordInMatchMustHaveMyNtiBit(nts.NegatedNoncopularVerbPresent);
        nti.FirstWordInMatchMustHaveMyNtiBit(nts.UniversalVerb);
        nti.FirstWordInMatchMustHaveMyNtiBit(nts.NegatedVerb);
        nti.FirstWordInMatchMustHaveMyNtiBit(nts.PastTenseVerb);
    }

    public static int AdaptivePerson(LinguisticsModule m, object? x)
    {
        if (m.AdaptivePersonCallback is not null)
        {
            var n = m.AdaptivePersonCallback(x);
            if (n >= 0) return n;
        }
        return Lcon.FirstPerson;
    }

    public static int AdaptiveNumber(LinguisticsModule m, object? x)
    {
        if (m.AdaptiveNumberCallback is not null)
        {
            var n = m.AdaptiveNumberCallback(x);
            if (n >= 0) return n;
        }
        return Lcon.PluralNumber;
    }
}

/// <summary>A preposition, such as "on top of" (upstream's <c>preposition</c>).</summary>
public sealed class Preposition : Allocated
{
    public WordAssemblage PrepText;

    /// <summary>For use when indexing.</summary>
    public VerbConjugation? PrepLexEntry;

    /// <summary>For use if problem messages are needed.</summary>
    public ParseNode? WherePrepCreated;

    /// <summary>For prepositions like "in Cahoots With".</summary>
    public bool AllowUnexpectedUpperCase;

    public LinguisticStockItem InStock = null!;
}

/// <summary>Prepositions (upstream's <c>Prepositions::</c>).</summary>
public static class Prepositions
{
    internal static void CreateCategory(LinguisticsModule m)
    {
        m.PrepositionsCategory = Stock.NewCategory(m, Str.Literal("preposition"));
        m.PrepositionsCategory.LogItem = (cat, data) => m.Foundation.Log("%A", ((Preposition)data!).PrepText);
    }

    /// <summary>The <c>$p</c> logger.</summary>
    public static void Log(LinguisticsModule m, TextStream? output, Preposition? prep)
    {
        if (prep is null) m.Foundation.WriteTo(output, "___");
        else m.Foundation.WriteTo(output, "%A", prep.PrepText);
    }

    /// <summary>The preposition with this text, which is created if need be.</summary>
    public static Preposition Make(LinguisticsModule m, WordAssemblage wa, bool unexpectedUpperCasingUsed, ParseNode? where)
    {
        foreach (var existing in m.Foundation.Memory.LoopOver<Preposition>())
            if (WordAssemblages.Eq(existing.PrepText, wa))
                return existing;
        var prep = m.Foundation.Memory.Create<Preposition>();
        prep.PrepText = wa;
        prep.WherePrepCreated = where;
        prep.AllowUnexpectedUpperCase = unexpectedUpperCasingUsed;
        MarkAsPreposition(m, WordAssemblages.FirstWord(wa)!);
        prep.PrepLexEntry = m.CurrentMainVerb;
        prep.InStock = Stock.New(m, m.PrepositionsCategory, prep);
        m.Foundation.LogIf(m.VerbFormsDA, "New preposition: $p\n", prep);
        return prep;
    }

    public static ParseNode? GetWherePuCreated(Preposition prep) => prep.WherePrepCreated;

    public static int Length(Preposition? prep) => prep is null ? 0 : WordAssemblages.Length(prep.PrepText);

    public static int ParsePrepAgainst(LinguisticsModule m, Wording wd, Preposition prep) =>
        m.Words.WordAssemblages.ParseAsWeaklyInitialText(wd, prep.PrepText, Wordings.EmptyWording,
            prep.AllowUnexpectedUpperCase, true);

    internal static void MarkForPreform(LinguisticsModule m) =>
        Quiddity.Words.Nonterminals.FlagWordsWith(m.Nonterminals.RcMarker, LinguisticsModule.PrepositionMC);

    internal static void PreformOptimiser(LinguisticsModule m)
    {
        var nti = m.Words.Nti;
        nti.OneWordInMatchMustHaveMyNtiBit(m.Nonterminals.Preposition);
        nti.OneWordInMatchMustHaveMyNtiBit(m.Nonterminals.CopularPreposition);
        nti.OneWordInMatchMustHaveMyNtiBit(m.Nonterminals.PermittedPreposition);
    }

    public static void MarkAsPreposition(LinguisticsModule m, VocabularyEntry ve)
    {
        Vocabulary.SetFlags(ve, LinguisticsModule.PrepositionMC);
        m.Words.Nti.MarkVocabulary(ve, m.Nonterminals.Preposition);
        m.Words.Nti.MarkVocabulary(ve, m.Nonterminals.CopularPreposition);
        m.Words.Nti.MarkVocabulary(ve, m.Nonterminals.PermittedPreposition);
    }
}

/// <summary>Adverbs of certainty (upstream's <c>Certainty::</c>).</summary>
public static class Certainty
{
    public const int ImpossibleCe = -2;
    public const int UnlikelyCe = -1;
    public const int UnknownCe = 0;
    public const int LikelyCe = 1;
    public const int CertainCe = 2;
    public const int InitiallyCe = 3;

    public static void Write(FoundationModule f, TextStream? output, int level)
    {
        switch (level)
        {
            case ImpossibleCe: f.WriteTo(output, "impossible"); break;
            case UnlikelyCe: f.WriteTo(output, "unlikely"); break;
            case UnknownCe: f.WriteTo(output, "(no certainty level)"); break;
            case LikelyCe: f.WriteTo(output, "likely"); break;
            case CertainCe: f.WriteTo(output, "certain"); break;
            case InitiallyCe: f.WriteTo(output, "initial"); break;
        }
    }
}

/// <summary>A stipulation on how often something happens, such as "for the third time" (upstream's <c>time_period</c>).</summary>
public sealed class TimePeriod : Allocated
{
    /// <summary><see cref="Occurrence.TimesUnit"/> or <see cref="Occurrence.TurnsUnit"/>.</summary>
    public int Units;

    /// <summary>The duration, or else the lower limit of an interval.</summary>
    public int Length;

    /// <summary>-1, or else the upper limit of an interval.</summary>
    public int Until;

    /// <summary>One of the <c>*Repm</c> constants.</summary>
    public int TestOperator;

    public Wording UsedWording;

    public Wording UnusedWording;
}

/// <summary>Adverb phrases of occurrence (upstream's <c>Occurrence::</c>).</summary>
public static class Occurrence
{
    public const int TimesUnit = 1;
    public const int TurnsUnit = 2;

    public const int EqRepm = 1;
    public const int LtRepm = 2;
    public const int LeRepm = 3;
    public const int GtRepm = 4;
    public const int GeRepm = 5;
    public const int NoRepm = 6;

    /// <summary>The <c>$t</c> logger.</summary>
    public static void Log(LinguisticsModule m, TextStream? output, TimePeriod? tp)
    {
        var f = m.Foundation;
        f.WriteTo(output, "<");
        switch (tp!.TestOperator)
        {
            case EqRepm: f.WriteTo(output, "=="); break;
            case LtRepm: f.WriteTo(output, "<"); break;
            case LeRepm: f.WriteTo(output, "<="); break;
            case GtRepm: f.WriteTo(output, ">"); break;
            case GeRepm: f.WriteTo(output, ">="); break;
        }
        if (tp.Until >= 0) f.WriteTo(output, "%d", tp.Until);
        else f.WriteTo(output, "%d", tp.Length);
        switch (tp.Units)
        {
            case TurnsUnit: f.WriteTo(output, " turns"); break;
            case TimesUnit: f.WriteTo(output, " times"); break;
            default: f.WriteTo(output, ": <invalid-units>"); break;
        }
        f.WriteTo(output, ">");
    }

    public static int Operator(TimePeriod? tp) => tp is null ? NoRepm : tp.TestOperator;

    public static int Units(TimePeriod? tp) => tp is null ? TimesUnit : tp.Units;

    public static int Length(TimePeriod? tp) => tp is null ? -1 : tp.Length;

    public static int Until(TimePeriod? tp) => tp is null ? -1 : tp.Until;

    public static Wording UsedWording(TimePeriod? tp)
    {
        if (tp is null) InternalErrorException.Raise("no time period", "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w", 90);
        return tp!.UsedWording;
    }

    public static Wording UnusedWording(TimePeriod? tp)
    {
        if (tp is null) InternalErrorException.Raise("no time period", "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w", 95);
        return tp!.UnusedWording;
    }

    public static int CompareSpecificity(TimePeriod? tp1, TimePeriod? tp2)
    {
        if (tp1 is null && tp2 is null) return 0;
        if (tp1 is not null && tp2 is null) return 1;
        if (tp2 is not null && tp1 is null) return -1;
        var dc1 = SortingCount(tp1!);
        var dc2 = SortingCount(tp2!);
        if (dc1 > dc2) return -1;
        if (dc1 < dc2) return 1;
        return 0;
    }

    public static int SortingCount(TimePeriod tp)
    {
        var l = tp.Length;
        if (l < 0) l = 0;
        if (tp.Until >= 0) return tp.Until - l + 1;
        switch (tp.TestOperator)
        {
            case NoRepm: return 1;
            case EqRepm: return 1;
            case LtRepm: return l - 1;
            case LeRepm: return l;
            case GtRepm: return 1000000 - (l - 1);
            case GeRepm: return 1000000 - l;
        }
        return 0;
    }

    /// <summary>Looks for a time period at the end of the text.</summary>
    public static TimePeriod? Parse(LinguisticsModule m, Wording wd)
    {
        var preform = m.Words.Preform;
        var nts = m.Nonterminals;
        if (preform.ParseNtAgainstWordRange(nts.HistoricalReferencePossible, wd) != 0)
        {
            for (var k = Wordings.FirstWn(wd); Wordings.Nonempty(wd) && k <= Wordings.LastWn(wd); k++)
            {
                nts.ToNtmv = -1;
                var hw = Wordings.From(wd, k);
                if (preform.ParseNtAgainstWordRange(nts.HistoricalReference, hw) != 0)
                {
                    var tp = m.Foundation.Memory.Create<TimePeriod>();
                    tp.TestOperator = m.Words.Nonterminals.MostRecentResult;
                    tp.Length = nts.FromNtmv;
                    tp.Until = nts.ToNtmv;
                    tp.Units = nts.UnitNtmv;
                    tp.UsedWording = hw;
                    tp.UnusedWording = Wordings.UpTo(wd, k - 1);
                    m.Foundation.LogIf(m.TimePeriodsDA, "Parsed time period: <%W> = $t\n", hw, tp);
                    return tp;
                }
            }
        }
        return null;
    }
}

public sealed partial class LinguisticsModule
{
    internal GrammaticalCategory PrepositionsCategory { get; set; } = null!;

    /// <summary>Upstream's <c>vu_search_list</c>: every usage, longest first.</summary>
    public VerbUsage? VuSearchList { get; internal set; }

    /// <summary>Upstream's <c>first_search_tier</c>: tiers in increasing order of priority.</summary>
    public VerbUsageTier? FirstSearchTier { get; internal set; }

    /// <summary>Upstream's <c>current_main_verb</c>.</summary>
    public VerbConjugation? CurrentMainVerb { get; set; }

    /// <summary>Upstream's <c>regular_to_be</c>: "is".</summary>
    public VerbUsage? RegularToBe { get; internal set; }

    /// <summary>Upstream's <c>negated_to_be</c>: "is not".</summary>
    public VerbUsage? NegatedToBe { get; internal set; }

    /// <summary>Upstream's <c>permitted_verb</c>.</summary>
    public Verb? PermittedVerb { get; set; }
}
