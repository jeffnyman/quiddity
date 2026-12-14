// Ported from Inform 7, words module: Chapter 4/Nonterminals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>
/// The code for a regular nonterminal, run when one of its productions matches
/// (upstream's compositor, generated from the actions after <c>==></c>).
/// <paramref name="r"/>[0] is the number of the production which matched, and
/// <paramref name="r"/>[1], ... and <paramref name="rp"/>[1], ... are the results of
/// the nonterminals in it; <paramref name="fw"/> holds the word ranges matched by
/// wildcards (upstream's <c>GET_RW</c>). The compositor sets the result
/// <paramref name="x"/> and <paramref name="xp"/>, and returns 0 to make the
/// production fail, a value in <see cref="Preform.FailNonterminal"/> and the 1000
/// values after it to make the whole nonterminal fail (skipping words in a lookahead),
/// or anything else to succeed.
/// </summary>
public delegate int CompositorFunction(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w);

/// <summary>
/// The code for an internal nonterminal, which matches text by code rather than by
/// grammar: it sets the result <paramref name="x"/> and <paramref name="xp"/> and
/// returns nonzero for a match. A voracious one returns the word number where its
/// match ends (negated to ask for backtracking).
/// </summary>
public delegate int InternalNonterminalFunction(Wording w, ref int x, ref object? xp);

/// <summary>The optimiser's data about a nonterminal (upstream's <c>nonterminal_optimisation_data</c>).</summary>
public sealed class NonterminalOptimisationData
{
    public bool OptimisedInThisPass;
    public LengthExtremes NtExtremes = LengthExtremes.AtLeastOneWord();
    public int NtIncidenceBit = -1;
    public NtiConstraint NtNtic = Nti.Unconstrained();
}

/// <summary>Counts of how a nonterminal has been used (upstream's <c>nonterminal_instrumentation_data</c>).</summary>
public sealed class NonterminalInstrumentationData
{
    public bool Watched;
    public int NonterminalTries;
    public int NonterminalMatches;
}

/// <summary>A Preform nonterminal such as <c>&lt;any-integer&gt;</c>.</summary>
public sealed class Nonterminal
{
    /// <summary>The maximum number of word ranges a production can capture (ranges 1 to 4; 0 is reserved).</summary>
    public const int MaxRangesPerProduction = 5;

    internal Nonterminal(VocabularyEntry id)
    {
        NonterminalId = id;
        for (var i = 0; i < MaxRangesPerProduction; i++) RangeResult[i] = Wordings.EmptyWording;
    }

    /// <summary>The name, for example <c>"&lt;any-integer&gt;"</c>, as a word.</summary>
    public VocabularyEntry NonterminalId { get; }

    /// <summary>Whether this has, or will be given, an internal definition.</summary>
    public bool MarkedInternal { get; set; }

    public InternalNonterminalFunction? InternalDefinition { get; set; }

    /// <summary>Whether this internal nonterminal scans the whole rest of the word range.</summary>
    public bool Voracious { get; set; }

    /// <summary>The grammar defining a regular nonterminal: one list of productions per natural language.</summary>
    public List<ProductionList> ProductionLists { get; } = [];

    public CompositorFunction? CompositorFn { get; set; }

    /// <summary>Whether matches are alternative syntax tree readings.</summary>
    public bool Multiplicitous { get; set; }

    /// <summary>Whether this parses names for numbers, like "huit" or "zwei".</summary>
    public bool NumberWordsByProduction { get; set; }

    /// <summary>Flags given to all the words in the productions.</summary>
    public uint FlagWordsInProduction { get; set; }

    /// <summary>The word ranges of the most recent successful match (upstream's <c>GET_RW</c>).</summary>
    public Wording[] RangeResult { get; } = new Wording[MaxRangesPerProduction];

    public NonterminalOptimisationData Opt { get; } = new();

    public NonterminalInstrumentationData Ins { get; } = new();

    /// <summary>Upstream's <c>GET_RW</c>.</summary>
    public Wording GetRW(int n) => RangeResult[n];

    /// <summary>Upstream's <c>PUT_RW</c>.</summary>
    public void PutRW(int n, Wording wd) => RangeResult[n] = wd;

    /// <summary>Upstream's <c>INHERIT_RANGES</c>.</summary>
    public static void InheritRanges(Nonterminal from, Nonterminal to)
    {
        for (var i = 1; i < MaxRangesPerProduction; i++) to.RangeResult[i] = from.RangeResult[i];
    }

    /// <summary>Upstream's <c>CLEAR_RW</c>.</summary>
    public void ClearRW()
    {
        for (var i = 0; i < MaxRangesPerProduction; i++) RangeResult[i] = Wordings.EmptyWording;
    }
}

/// <summary>
/// The registry of nonterminals for one run, in creation order (upstream's
/// <c>Nonterminals</c> section and the <c>nonterminal</c> class).
/// </summary>
/// <remarks>
/// Upstream registers every nonterminal in the program, from all modules, inside
/// <c>WordsModule::start</c>, in the order of the tool's tangled code: words' own
/// first, then each higher module's in import order. Quiddity's <see cref="WordsModule"/>
/// does the same: it registers its own and then calls, in the order given, the
/// registrars passed to its constructor, one per higher module (or test driver).
/// </remarks>
public sealed class Nonterminals(WordsModule w)
{
    private readonly List<Nonterminal> all = [];

    /// <summary>Every nonterminal, in creation order (upstream's <c>LOOP_OVER(nt, nonterminal)</c>).</summary>
    public IReadOnlyList<Nonterminal> All => all;

    /// <summary>The integer result of the most recent successful parse (upstream's <c>&lt;&lt;r&gt;&gt;</c>).</summary>
    public int MostRecentResult { get; set; }

    /// <summary>The pointer result of the most recent successful parse (upstream's <c>&lt;&lt;rp&gt;&gt;</c>).</summary>
    public object? MostRecentResultP { get; set; }

    /// <summary>Registers every nonterminal in the program (upstream's <c>Nonterminals::register</c>).</summary>
    internal void Register(IEnumerable<Action<Nonterminals>> registrars)
    {
        w.BasicNonterminals.Register(this);
        foreach (var registrar in registrars) registrar(this);
        foreach (var nt in all)
            if (nt.MarkedInternal && nt.InternalDefinition is null)
                InternalErrorException.Raise("internal nonterminal has no definition function", "services/words-module/Chapter 4/Nonterminals.w", 37);
    }

    /// <summary>Registers a regular nonterminal defined in code (upstream's <c>REGISTER_NONTERMINAL</c>).</summary>
    public Nonterminal RegisterNonterminal(string name, CompositorFunction compositor)
    {
        var nt = Find(w.Vocabulary.EntryForText(name));
        nt.CompositorFn = compositor;
        return nt;
    }

    /// <summary>Registers an internal nonterminal (upstream's <c>INTERNAL_NONTERMINAL</c>, then its voracity).</summary>
    public Nonterminal InternalNonterminal(string name, InternalNonterminalFunction definition, int min, int max, bool voracious = false)
    {
        var nt = Find(w.Vocabulary.EntryForText(name));
        nt.Opt.NtExtremes = LengthExtremes.New(min, max);
        nt.InternalDefinition = definition;
        nt.MarkedInternal = true;
        nt.Voracious = voracious;
        return nt;
    }

    public Nonterminal? Detect(VocabularyEntry? nameWord)
    {
        foreach (var nt in all)
            if (nameWord == nt.NonterminalId)
                return nt;
        return null;
    }

    public Nonterminal Find(VocabularyEntry nameWord)
    {
        var nt = Detect(nameWord);
        if (nt is null)
        {
            nt = new Nonterminal(nameWord);
            all.Add(nt);
        }
        return nt;
    }

    public static void MakeNumbering(Nonterminal nt) => nt.NumberWordsByProduction = true;

    public static void FlagWordsWith(Nonterminal nt, uint flags) => nt.FlagWordsInProduction = flags;

    public static void NoteWord(VocabularyEntry ve, Nonterminal nt, int pc)
    {
        ve.Flags |= nt.FlagWordsInProduction;
        if (nt.NumberWordsByProduction) ve.LiteralNumberValue = pc;
    }
}
