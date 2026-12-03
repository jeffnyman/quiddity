// Ported from Inform 7, linguistics module: the nonterminals of Chapters 1 to 4
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>
/// The nonterminals the linguistics module defines (the lexicon module defines none),
/// registered with the words module as upstream registers them in <c>WordsModule::start</c>:
/// pass <see cref="Register"/> to the <see cref="WordsModule"/> constructor in import order,
/// then give this object to the <see cref="Quiddity.Lexicon.LexiconModule"/> and the
/// <see cref="LinguisticsModule"/>. Their grammar (English's) comes from the tool's
/// <c>Syntax.preform</c>; the compositors and internal definitions are upstream's.
/// </summary>
public sealed partial class LinguisticsNonterminals
{
    /// <summary>The linguistics module, which exists only once the nonterminals are registered.</summary>
    public LinguisticsModule? Module { get; internal set; }

    private LinguisticsModule M => Module!;

    // Upstream's Preform variables <<from>>, <<to>> and <<unit>>
    internal int FromNtmv;
    internal int ToNtmv;
    internal int UnitNtmv;

    public Nonterminal CardinalNumberInWords { get; private set; } = null!;
    public Nonterminal OrdinalNumberInWords { get; private set; } = null!;
    public Nonterminal CardinalNumber { get; private set; } = null!;
    public Nonterminal OrdinalNumber { get; private set; } = null!;
    public Nonterminal CardinalNumberUnlimited { get; private set; } = null!;
    public Nonterminal AdjectiveName { get; private set; } = null!;
    public Nonterminal OptionalDefiniteArticle { get; private set; } = null!;
    public Nonterminal OptionalIndefiniteArticle { get; private set; } = null!;
    public Nonterminal OptionalArticle { get; private set; } = null!;
    public Nonterminal CompulsoryArticle { get; private set; } = null!;
    public Nonterminal Article { get; private set; } = null!;
    public Nonterminal DefiniteArticle { get; private set; } = null!;
    public Nonterminal IndefiniteArticle { get; private set; } = null!;
    public Nonterminal DefiniteArticleTable { get; private set; } = null!;
    public Nonterminal IndefiniteArticleTable { get; private set; } = null!;
    public Nonterminal DeterminerNames { get; private set; } = null!;
    public Nonterminal NegatedClause { get; private set; } = null!;
    public Nonterminal DeterminationOf { get; private set; } = null!;
    public Nonterminal ExcludedFromDeterminers { get; private set; } = null!;
    public Nonterminal AgentPronoun { get; private set; } = null!;
    public Nonterminal SubjectPronoun { get; private set; } = null!;
    public Nonterminal ObjectPronoun { get; private set; } = null!;
    public Nonterminal PossessivePronoun { get; private set; } = null!;
    public Nonterminal PossessiveFirstPerson { get; private set; } = null!;
    public Nonterminal PossessiveSecondPerson { get; private set; } = null!;
    public Nonterminal PossessiveThirdPerson { get; private set; } = null!;
    public Nonterminal HerePronoun { get; private set; } = null!;
    public Nonterminal FirstPersonPronounTable { get; private set; } = null!;
    public Nonterminal SecondPersonPronounTable { get; private set; } = null!;
    public Nonterminal ThirdPersonPronounTable { get; private set; } = null!;
    public Nonterminal FirstPersonPossessivePronounTable { get; private set; } = null!;
    public Nonterminal SecondPersonPossessivePronounTable { get; private set; } = null!;
    public Nonterminal ThirdPersonPossessivePronounTable { get; private set; } = null!;
    public Nonterminal HerePronounTable { get; private set; } = null!;
    public Nonterminal NonimperativeVerb { get; private set; } = null!;
    public Nonterminal CopularVerb { get; private set; } = null!;
    public Nonterminal NegatedNoncopularVerbPresent { get; private set; } = null!;
    public Nonterminal UniversalVerb { get; private set; } = null!;
    public Nonterminal NegatedVerb { get; private set; } = null!;
    public Nonterminal PastTenseVerb { get; private set; } = null!;
    public Nonterminal AdaptiveVerb { get; private set; } = null!;
    public Nonterminal AdaptiveVerbInfinitive { get; private set; } = null!;
    public Nonterminal InstanceOfVerb { get; private set; } = null!;
    public Nonterminal InstanceOfInfinitiveForm { get; private set; } = null!;
    public Nonterminal ModalVerb { get; private set; } = null!;
    public Nonterminal Preposition { get; private set; } = null!;
    public Nonterminal CopularPreposition { get; private set; } = null!;
    public Nonterminal PermittedPreposition { get; private set; } = null!;
    public Nonterminal Certainty { get; private set; } = null!;
    public Nonterminal HistoricalReferencePossible { get; private set; } = null!;
    public Nonterminal HistoricalReference { get; private set; } = null!;
    public Nonterminal RepetitionSpecification { get; private set; } = null!;
    public Nonterminal Repetitions { get; private set; } = null!;
    public Nonterminal IterationRepetitions { get; private set; } = null!;
    public Nonterminal TurnRepetitions { get; private set; } = null!;
    public Nonterminal Reps { get; private set; } = null!;
    public Nonterminal NpUnparsed { get; private set; } = null!;
    public Nonterminal NpUnparsedBal { get; private set; } = null!;
    public Nonterminal NpExistential { get; private set; } = null!;
    public Nonterminal NpArticled { get; private set; } = null!;
    public Nonterminal NpPronounOrArticled { get; private set; } = null!;
    public Nonterminal NpArticledBal { get; private set; } = null!;
    public Nonterminal NpArticledList { get; private set; } = null!;
    public Nonterminal NpArticledTail { get; private set; } = null!;
    public Nonterminal NpAlternativeList { get; private set; } = null!;
    public Nonterminal NpAlternativeTail { get; private set; } = null!;
    public Nonterminal NpAsSubject { get; private set; } = null!;
    public Nonterminal NpAsObject { get; private set; } = null!;
    public Nonterminal NpRelativePhraseLimited { get; private set; } = null!;
    public Nonterminal NpRelativePhraseUnlimited { get; private set; } = null!;
    public Nonterminal NonParticiples { get; private set; } = null!;
    public Nonterminal ProbableParticiple { get; private set; } = null!;
    public Nonterminal NpRelativePhraseImplicit { get; private set; } = null!;
    public Nonterminal NpRelativePhraseExplicit { get; private set; } = null!;
    public Nonterminal NpNonrelative { get; private set; } = null!;
    public Nonterminal NpOperand { get; private set; } = null!;
    public Nonterminal NpWithOrHavingTail { get; private set; } = null!;
    public Nonterminal NpNewPropertyList { get; private set; } = null!;
    public Nonterminal NpNewPropertyTail { get; private set; } = null!;
    public Nonterminal NpNewProperty { get; private set; } = null!;
    public Nonterminal NpAndTail { get; private set; } = null!;
    public Nonterminal NpKindPhrase { get; private set; } = null!;
    public Nonterminal NpKindPhraseUnarticled { get; private set; } = null!;
    public Nonterminal Sentence { get; private set; } = null!;
    public Nonterminal SentenceWithoutOccurrences { get; private set; } = null!;
    public Nonterminal PreVerbCertainty { get; private set; } = null!;
    public Nonterminal PostVerbCertainty { get; private set; } = null!;
    public Nonterminal RcMarker { get; private set; } = null!;
    public Nonterminal PreVerbRcMarker { get; private set; } = null!;
    public Nonterminal PhraseWithCalling { get; private set; } = null!;
    public Nonterminal NpXOfY { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in the order of upstream's <c>Inweb_InC_register_nonterminals</c>.</summary>
    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        CompositorFunction pass = BasicNonterminals.PassProductionNumber;
        CardinalNumberInWords = nts.RegisterNonterminal("<cardinal-number-in-words>", pass);
        OrdinalNumberInWords = nts.RegisterNonterminal("<ordinal-number-in-words>", pass);
        CardinalNumber = nts.InternalNonterminal("<cardinal-number>", CardinalNumberR, 1, 1);
        OrdinalNumber = nts.InternalNonterminal("<ordinal-number>", OrdinalNumberR, 1, 1);
        CardinalNumberUnlimited = nts.InternalNonterminal("<cardinal-number-unlimited>", CardinalNumberUnlimitedR, 1, 1);
        AdjectiveName = nts.InternalNonterminal("<adjective-name>", AdjectiveNameR, 1, Inf);
        OptionalDefiniteArticle = nts.RegisterNonterminal("<optional-definite-article>", PassFirstIfFirstC);
        OptionalIndefiniteArticle = nts.RegisterNonterminal("<optional-indefinite-article>", PassFirstIfFirstC);
        OptionalArticle = nts.RegisterNonterminal("<optional-article>", PassFirstIfFirstC);
        CompulsoryArticle = nts.RegisterNonterminal("<compulsory-article>", PassFirstIfFirstC);
        Article = nts.InternalNonterminal("<article>", ArticleR, 1, 1);
        DefiniteArticle = nts.InternalNonterminal("<definite-article>", DefiniteArticleR, 1, 1);
        IndefiniteArticle = nts.InternalNonterminal("<indefinite-article>", IndefiniteArticleR, 1, 1);
        DefiniteArticleTable = nts.RegisterNonterminal("<definite-article-table>", pass);
        IndefiniteArticleTable = nts.RegisterNonterminal("<indefinite-article-table>", pass);
        DeterminerNames = nts.RegisterNonterminal("<determiner-names>", pass);
        NegatedClause = nts.RegisterNonterminal("<negated-clause>", pass);
        DeterminationOf = nts.RegisterNonterminal("<determination-of>", DeterminationOfC);
        ExcludedFromDeterminers = nts.RegisterNonterminal("<excluded-from-determiners>", pass);
        AgentPronoun = nts.InternalNonterminal("<agent-pronoun>", (Wording w, ref int x, ref object? xp) => PronounR(m => m.PronounsSws, w, ref x, ref xp), 1, 1);
        SubjectPronoun = nts.InternalNonterminal("<subject-pronoun>", (Wording w, ref int x, ref object? xp) => PronounR(m => m.SubjectPronounsSws, w, ref x, ref xp), 1, 1);
        ObjectPronoun = nts.InternalNonterminal("<object-pronoun>", (Wording w, ref int x, ref object? xp) => PronounR(m => m.ObjectPronounsSws, w, ref x, ref xp), 1, 1);
        PossessivePronoun = nts.InternalNonterminal("<possessive-pronoun>", (Wording w, ref int x, ref object? xp) => PronounR(m => m.PossessivePronounsSws, w, ref x, ref xp), 1, 1);
        PossessiveFirstPerson = nts.InternalNonterminal("<possessive-first-person>", (Wording w, ref int x, ref object? xp) => PronounR(m => m.FirstPersonPossessivePronounsSws, w, ref x, ref xp), 1, 1);
        PossessiveSecondPerson = nts.InternalNonterminal("<possessive-second-person>", (Wording w, ref int x, ref object? xp) => PronounR(m => m.SecondPersonPossessivePronounsSws, w, ref x, ref xp), 1, 1);
        PossessiveThirdPerson = nts.InternalNonterminal("<possessive-third-person>", (Wording w, ref int x, ref object? xp) => PronounR(m => m.ThirdPersonPossessivePronounsSws, w, ref x, ref xp), 1, 1);
        HerePronoun = nts.InternalNonterminal("<here-pronoun>", (Wording w, ref int x, ref object? xp) => PronounR(m => m.HerePronounsSws, w, ref x, ref xp), 1, 1);
        FirstPersonPronounTable = nts.RegisterNonterminal("<first-person-pronoun-table>", pass);
        SecondPersonPronounTable = nts.RegisterNonterminal("<second-person-pronoun-table>", pass);
        ThirdPersonPronounTable = nts.RegisterNonterminal("<third-person-pronoun-table>", pass);
        FirstPersonPossessivePronounTable = nts.RegisterNonterminal("<first-person-possessive-pronoun-table>", pass);
        SecondPersonPossessivePronounTable = nts.RegisterNonterminal("<second-person-possessive-pronoun-table>", pass);
        ThirdPersonPossessivePronounTable = nts.RegisterNonterminal("<third-person-possessive-pronoun-table>", pass);
        HerePronounTable = nts.RegisterNonterminal("<here-pronoun-table>", pass);
        NonimperativeVerb = nts.InternalNonterminal("<nonimperative-verb>", NonimperativeVerbR, 1, Inf, true);
        CopularVerb = nts.InternalNonterminal("<copular-verb>", CopularVerbR, 1, Inf, true);
        NegatedNoncopularVerbPresent = nts.InternalNonterminal("<negated-noncopular-verb-present>", NegatedNoncopularVerbPresentR, 1, Inf, true);
        UniversalVerb = nts.InternalNonterminal("<universal-verb>", UniversalVerbR, 1, Inf, true);
        NegatedVerb = nts.InternalNonterminal("<negated-verb>", NegatedVerbR, 1, Inf, true);
        PastTenseVerb = nts.InternalNonterminal("<past-tense-verb>", PastTenseVerbR, 1, Inf, true);
        AdaptiveVerb = nts.InternalNonterminal("<adaptive-verb>", AdaptiveVerbR, 1, Inf);
        AdaptiveVerbInfinitive = nts.InternalNonterminal("<adaptive-verb-infinitive>", AdaptiveVerbInfinitiveR, 1, Inf);
        InstanceOfVerb = nts.InternalNonterminal("<instance-of-verb>", InstanceOfVerbR, 1, Inf);
        InstanceOfInfinitiveForm = nts.InternalNonterminal("<instance-of-infinitive-form>", InstanceOfInfinitiveFormR, 1, Inf);
        ModalVerb = nts.InternalNonterminal("<modal-verb>", ModalVerbR, 1, Inf);
        Preposition = nts.InternalNonterminal("<preposition>", PrepositionR, 1, Inf, true);
        CopularPreposition = nts.InternalNonterminal("<copular-preposition>", CopularPrepositionR, 1, Inf, true);
        PermittedPreposition = nts.InternalNonterminal("<permitted-preposition>", PermittedPrepositionR, 1, Inf, true);
        Certainty = nts.RegisterNonterminal("<certainty>", CertaintyC);
        HistoricalReferencePossible = nts.RegisterNonterminal("<historical-reference-possible>", pass);
        HistoricalReference = nts.RegisterNonterminal("<historical-reference>", HistoricalReferenceC);
        RepetitionSpecification = nts.RegisterNonterminal("<repetition-specification>", RepetitionSpecificationC);
        Repetitions = nts.RegisterNonterminal("<repetitions>", RepetitionsC);
        IterationRepetitions = nts.RegisterNonterminal("<iteration-repetitions>", IterationRepetitionsC);
        TurnRepetitions = nts.RegisterNonterminal("<turn-repetitions>", TurnRepetitionsC);
        Reps = nts.RegisterNonterminal("<reps>", RepsC);
        NpUnparsed = nts.RegisterNonterminal("<np-unparsed>", NpUnparsedC);
        NpUnparsedBal = nts.RegisterNonterminal("<np-unparsed-bal>", FailThenPassFirstC);
        NpExistential = nts.RegisterNonterminal("<np-existential>", NpExistentialC);
        NpArticled = nts.RegisterNonterminal("<np-articled>", NpArticledC);
        NpPronounOrArticled = nts.RegisterNonterminal("<np-pronoun-or-articled>", NpPronounOrArticledC);
        NpArticledBal = nts.RegisterNonterminal("<np-articled-bal>", FailThenPassFirstC);
        NpArticledList = nts.RegisterNonterminal("<np-articled-list>", ListC);
        NpArticledTail = nts.RegisterNonterminal("<np-articled-tail>", TailC);
        NpAlternativeList = nts.RegisterNonterminal("<np-alternative-list>", ListC);
        NpAlternativeTail = nts.RegisterNonterminal("<np-alternative-tail>", TailC);
        NpAsSubject = nts.RegisterNonterminal("<np-as-subject>", NpAsSubjectC);
        NpAsObject = nts.RegisterNonterminal("<np-as-object>", NpAsObjectC);
        NpRelativePhraseLimited = nts.RegisterNonterminal("<np-relative-phrase-limited>", NpRelativePhraseLimitedC);
        NpRelativePhraseUnlimited = nts.RegisterNonterminal("<np-relative-phrase-unlimited>", NpRelativePhraseUnlimitedC);
        NonParticiples = nts.RegisterNonterminal("<non-participles>", pass);
        ProbableParticiple = nts.InternalNonterminal("<probable-participle>", ProbableParticipleR, 1, 1);
        NpRelativePhraseImplicit = nts.RegisterNonterminal("<np-relative-phrase-implicit>", NpRelativePhraseImplicitC);
        NpRelativePhraseExplicit = nts.RegisterNonterminal("<np-relative-phrase-explicit>", NpRelativePhraseExplicitC);
        NpNonrelative = nts.RegisterNonterminal("<np-nonrelative>", NpNonrelativeC);
        NpOperand = nts.RegisterNonterminal("<np-operand>", NpOperandC);
        NpWithOrHavingTail = nts.RegisterNonterminal("<np-with-or-having-tail>", NpWithOrHavingTailC);
        NpNewPropertyList = nts.RegisterNonterminal("<np-new-property-list>", ListC);
        NpNewPropertyTail = nts.RegisterNonterminal("<np-new-property-tail>", TailC);
        NpNewProperty = nts.RegisterNonterminal("<np-new-property>", NpNewPropertyC);
        NpAndTail = nts.RegisterNonterminal("<np-and-tail>", TailC);
        NpKindPhrase = nts.RegisterNonterminal("<np-kind-phrase>", NpKindPhraseC);
        NpKindPhraseUnarticled = nts.RegisterNonterminal("<np-kind-phrase-unarticled>", NpKindPhraseUnarticledC);
        Sentence = nts.InternalNonterminal("<sentence>", SentenceR, 1, Inf);
        SentenceWithoutOccurrences = nts.InternalNonterminal("<sentence-without-occurrences>", SentenceWithoutOccurrencesR, 1, Inf);
        PreVerbCertainty = nts.RegisterNonterminal("<pre-verb-certainty>", PassFirstIfFirstIntC);
        PostVerbCertainty = nts.RegisterNonterminal("<post-verb-certainty>", PassFirstIfFirstIntC);
        RcMarker = nts.RegisterNonterminal("<rc-marker>", pass);
        PreVerbRcMarker = nts.RegisterNonterminal("<pre-verb-rc-marker>", pass);
        PhraseWithCalling = nts.RegisterNonterminal("<phrase-with-calling>", pass);
        NpXOfY = nts.RegisterNonterminal("<np-x-of-y>", pass);
    }

    // ------------------------------------------------------------------------
    // Shared compositors

    /// <summary>Production 0 passes on the results of its first nonterminal: <c>==&gt; { pass 1 }</c>.</summary>
    private static int PassFirstIfFirstC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>Production 0 passes on the integer result of its first nonterminal: <c>==&gt; { R[1], - }</c>.</summary>
    private static int PassFirstIfFirstIntC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>Production 0 fails the nonterminal; production 1 passes on its first result.</summary>
    private static int FailThenPassFirstC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>
    /// A list: production 0 succeeds only in lookahead mode, production 1 makes an
    /// <c>AND_NT</c> of its two results, and production 2 passes on its first.
    /// </summary>
    private int ListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return M.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; xp = Diagrams.NewAnd(M, r[2], (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>The tail of a list: the result is the word number of the conjunction, and the item.</summary>
    private static int TailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = Wordings.FirstWn(w); xp = rp[1]; break;
            case 1: x = Wordings.FirstWn(w); xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // ------------------------------------------------------------------------
    // Cardinals and Ordinals

    private int CardinalNumberR(Wording w, ref int x, ref object? xp) => NumberR(w, Vocabulary.NumberMC, true, ref x);

    private int OrdinalNumberR(Wording w, ref int x, ref object? xp) => NumberR(w, Vocabulary.OrdinalMC, true, ref x);

    private int CardinalNumberUnlimitedR(Wording w, ref int x, ref object? xp) => NumberR(w, Vocabulary.NumberMC, false, ref x);

    private int NumberR(Wording w, uint flag, bool vetoable, ref int x)
    {
        var words = M.Words;
        if (words.Vocabulary.TestFlags(Wordings.FirstWn(w), flag) != 0)
        {
            var n = Vocabulary.GetLiteralNumberValue(words.Lexer.Word(Wordings.FirstWn(w))!);
            // In Inform 7 only, check that the number is representable in the VM
            if (vetoable && M.CoreModulePresent && M.VetoNumber is not null && M.VetoNumber(n))
            {
                // to prevent repetitions:
                Vocabulary.SetLiteralNumberValue(words.Lexer.Word(Wordings.FirstWn(w))!, 1);
                return 0;
            }
            x = n;
            return 1;
        }
        return 0;
    }

    // ------------------------------------------------------------------------
    // Adjectives

    private int AdjectiveNameR(Wording w, ref int x, ref object? xp)
    {
        var p = Quiddity.Lexicon.Lexicon.Retrieve(M.Lexicon, Quiddity.Lexicon.LexiconModule.AdjectiveMC, w);
        if (p is not null)
        {
            var adj = (Adjective?)Quiddity.Lexicon.Lexicon.GetData(M.Lexicon.Meaning.Get(p)!);
            xp = adj;
            return 1;
        }
        return 0;
    }

    // ------------------------------------------------------------------------
    // Articles

    private int ArticleR(Wording w, ref int x, ref object? xp) => ArticleFromR(m => m.ArticleSws, w, ref x, ref xp);

    private int DefiniteArticleR(Wording w, ref int x, ref object? xp) => ArticleFromR(m => m.DefiniteArticleSws, w, ref x, ref xp);

    private int IndefiniteArticleR(Wording w, ref int x, ref object? xp) => ArticleFromR(m => m.IndefiniteArticleSws, w, ref x, ref xp);

    private int ArticleFromR(Func<LinguisticsModule, SmallWordSet?> which, Wording w, ref int x, ref object? xp)
    {
        var au = Articles.Find(M, which, w);
        if (au is not null)
        {
            x = 0;
            xp = au;
            return 1;
        }
        return 0;
    }

    // ------------------------------------------------------------------------
    // Determiners and Quantifiers

    private static int DeterminationOfC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: return Preform.FailNonterminal;
            case 2: x = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // ------------------------------------------------------------------------
    // Pronouns

    private int PronounR(Func<LinguisticsModule, SmallWordSet?> which, Wording w, ref int x, ref object? xp)
    {
        var pu = Pronouns.Find(M, which, w);
        if (pu is not null)
        {
            x = 0;
            xp = pu;
            return 1;
        }
        return 0;
    }

    // ------------------------------------------------------------------------
    // Verb Usages

    private int NonimperativeVerbR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        foreach (var vu in VerbUsages.All(m))
        {
            var vi = VerbUsages.GetVerb(m, vu)!;
            for (var vf = vi.FirstForm; vf is not null; vf = vf.NextForm)
                if (!VerbMeanings.IsMeaningless(vf.ListOfSenses!.Vm) &&
                    (vf.FormStructures & (Verbs.SvoFsBit + Verbs.SvooFsBit)) != 0)
                {
                    var i = VerbUsages.ParseAgainstVerb(m, w, vu);
                    if (i > Wordings.FirstWn(w) && i <= Wordings.LastWn(w))
                    {
                        if (vf.Preposition is null ||
                            m.Words.WordAssemblages.IsAt(vf.Preposition.PrepText, i, Wordings.LastWn(w)))
                        {
                            xp = vu;
                            m.PermittedVerb = VerbUsages.GetVerb(m, vu);
                            return i - 1;
                        }
                    }
                }
        }
        return 0;
    }

    /// <summary>
    /// The usages from which to search: all of them, or, when backtracking, those after
    /// the usage matched last time (upstream jumps into its loop just after the match).
    /// </summary>
    private VerbUsage? SearchStart()
    {
        if (M.Words.Preform.PreformBacktrack is VerbUsage backtrack) return backtrack.NextInSearchList;
        return M.VuSearchList;
    }

    private int BacktrackingVerbR(Wording w, ref object? xp, Func<VerbUsage, bool> test)
    {
        var m = M;
        for (var vu = SearchStart(); vu is not null; vu = vu.NextInSearchList)
        {
            if (test(vu))
            {
                var i = VerbUsages.ParseAgainstVerb(m, w, vu);
                if (i > Wordings.FirstWn(w) && i <= Wordings.LastWn(w))
                {
                    xp = vu;
                    return -(i - 1);
                }
            }
        }
        return 0;
    }

    private int CopularVerbR(Wording w, ref int x, ref object? xp) =>
        BacktrackingVerbR(w, ref xp, vu => VerbUsages.GetVerb(M, vu) == M.CopularVerb);

    private int NegatedNoncopularVerbPresentR(Wording w, ref int x, ref object? xp) =>
        BacktrackingVerbR(w, ref xp, vu =>
            VerbUsages.GetTenseUsed(vu) == Inflections.Lcon.IsTense &&
            VerbUsages.GetVerb(M, vu) != M.CopularVerb &&
            VerbUsages.IsUsedNegatively(vu));

    private int UniversalVerbR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        if (m.VerbMeaningUniversal is not null)
        {
            foreach (var vu in VerbUsages.All(m))
                if (VerbUsages.GetRegularMeaning(m, vu, null, null) == m.VerbMeaningUniversal())
                {
                    var i = VerbUsages.ParseAgainstVerb(m, w, vu);
                    if (i > Wordings.FirstWn(w) && i <= Wordings.LastWn(w))
                    {
                        xp = vu;
                        return i - 1;
                    }
                }
        }
        return 0;
    }

    private int NegatedVerbR(Wording w, ref int x, ref object? xp) =>
        BacktrackingVerbR(w, ref xp, VerbUsages.IsUsedNegatively);

    private int PastTenseVerbR(Wording w, ref int x, ref object? xp) =>
        BacktrackingVerbR(w, ref xp, vu => VerbUsages.GetTenseUsed(vu) != Inflections.Lcon.IsTense);

    private int AdaptiveVerbR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        foreach (var vc in m.Foundation.Memory.LoopOver<Inflections.VerbConjugation>())
            if (!vc.AuxiliaryOnly)
            {
                var p = VerbUsages.AdaptivePerson(m, vc.DefinedIn);
                var n = VerbUsages.AdaptiveNumber(m, vc.DefinedIn);
                var t = vc.Tabulations[Inflections.Lcon.ActiveVoice];
                if (m.Words.WordAssemblages.CompareWithWording(t.VcText[Inflections.Lcon.IsTense, Inflections.Lcon.PositiveSense, p, n], w))
                {
                    x = 0;
                    xp = vc;
                    return 1;
                }
                if (m.Words.WordAssemblages.CompareWithWording(t.VcText[Inflections.Lcon.IsTense, Inflections.Lcon.NegativeSense, p, n], w))
                {
                    x = 1;
                    xp = vc;
                    return 1;
                }
            }
        return 0;
    }

    private int AdaptiveVerbInfinitiveR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        foreach (var vc in m.Foundation.Memory.LoopOver<Inflections.VerbConjugation>())
            if (!vc.AuxiliaryOnly)
            {
                if (m.Words.WordAssemblages.CompareWithWording(vc.Infinitive, w))
                {
                    x = 0;
                    xp = vc;
                    return 1;
                }
            }
        return 0;
    }

    private int InstanceOfVerbR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        foreach (var vf in m.Foundation.Memory.LoopOver<VerbForm>())
        {
            var vc = vf.UnderlyingVerb.Conjugation;
            if (vc is not null && !vc.AuxiliaryOnly && vc.InstanceOfVerb)
            {
                if (m.Words.WordAssemblages.CompareWithWording(vf.PosReferenceText, w))
                {
                    x = 0;
                    xp = vf;
                    return 1;
                }
                if (m.Words.WordAssemblages.CompareWithWording(vf.NegReferenceText, w))
                {
                    x = 1;
                    xp = vf;
                    return 1;
                }
            }
        }
        return 0;
    }

    private int InstanceOfInfinitiveFormR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        foreach (var vf in m.Foundation.Memory.LoopOver<VerbForm>())
        {
            var vc = vf.UnderlyingVerb.Conjugation;
            if (vc is not null && !vc.AuxiliaryOnly && vc.InstanceOfVerb)
            {
                if (m.Words.WordAssemblages.CompareWithWording(vf.InfinitiveReferenceText, w))
                {
                    x = 0;
                    xp = vf;
                    return 1;
                }
            }
        }
        return 0;
    }

    private int ModalVerbR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        foreach (var vc in m.Foundation.Memory.LoopOver<Inflections.VerbConjugation>())
            if (!vc.AuxiliaryOnly)
            {
                var p = VerbUsages.AdaptivePerson(m, vc.DefinedIn);
                var n = VerbUsages.AdaptiveNumber(m, vc.DefinedIn);
                var t = vc.Tabulations[Inflections.Lcon.ActiveVoice];
                if (t.ModalAuxiliaryUsage[Inflections.Lcon.IsTense, Inflections.Lcon.PositiveSense, p, n] != 0)
                {
                    if (m.Words.WordAssemblages.CompareWithWording(t.VcText[Inflections.Lcon.IsTense, Inflections.Lcon.PositiveSense, p, n], w))
                    {
                        x = 0;
                        xp = vc;
                        return 1;
                    }
                    if (m.Words.WordAssemblages.CompareWithWording(t.VcText[Inflections.Lcon.IsTense, Inflections.Lcon.NegativeSense, p, n], w))
                    {
                        x = 1;
                        xp = vc;
                        return 1;
                    }
                }
            }
        return 0;
    }

    // ------------------------------------------------------------------------
    // Prepositions

    private int PrepositionR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        if (m.Words.Vocabulary.TestFlags(Wordings.FirstWn(w), LinguisticsModule.PrepositionMC) == 0) return 0;
        foreach (var prep in m.Foundation.Memory.LoopOver<Preposition>())
        {
            var i = Prepositions.ParsePrepAgainst(m, w, prep);
            if (i > Wordings.FirstWn(w) && i <= Wordings.LastWn(w) + 1)
            {
                xp = prep;
                return i - 1;
            }
        }
        return 0;
    }

    private int CopularPrepositionR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        if (m.CopularVerb is null) return 0;
        if (m.Words.Vocabulary.TestFlags(Wordings.FirstWn(w), LinguisticsModule.PrepositionMC) == 0) return 0;
        return FormPrepositionR(m.CopularVerb, w, ref xp);
    }

    private int PermittedPrepositionR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        if (m.Words.Vocabulary.TestFlags(Wordings.FirstWn(w), LinguisticsModule.PrepositionMC) == 0) return 0;
        if (m.PermittedVerb is not null) return FormPrepositionR(m.PermittedVerb, w, ref xp);
        return 0;
    }

    private int FormPrepositionR(Verb v, Wording w, ref object? xp)
    {
        var m = M;
        for (var vf = v.FirstForm; vf is not null; vf = vf.NextForm)
        {
            var prep = vf.Preposition;
            if (prep is not null && !VerbMeanings.IsMeaningless(vf.ListOfSenses!.Vm))
            {
                var i = Prepositions.ParsePrepAgainst(m, w, prep);
                if (i > Wordings.FirstWn(w) && i <= Wordings.LastWn(w) + 1)
                {
                    xp = prep;
                    return i - 1;
                }
            }
        }
        return 0;
    }

    // ------------------------------------------------------------------------
    // Adverbs of Certainty

    private static int CertaintyC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = Linguistics.Certainty.CertainCe; break;
            case 1: x = Linguistics.Certainty.LikelyCe; break;
            case 2: x = Linguistics.Certainty.UnlikelyCe; break;
            case 3: x = Linguistics.Certainty.ImpossibleCe; break;
            case 4: x = Linguistics.Certainty.InitiallyCe; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // ------------------------------------------------------------------------
    // Adverb Phrases of Occurrence

    private static int HistoricalReferenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; break;
            case 1: x = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int RepetitionSpecificationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = Occurrence.EqRepm; break;
            case 1: x = Occurrence.LeRepm; break;
            case 2: x = Occurrence.LtRepm; break;
            case 3: x = Occurrence.GeRepm; break;
            case 4: x = Occurrence.GtRepm; break;
            case 5: x = Occurrence.LtRepm; break;
            case 6: x = Occurrence.GtRepm; break;
            case 7: x = Occurrence.NoRepm; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RepetitionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; FromNtmv = r[1]; UnitNtmv = Occurrence.TimesUnit; break;
            case 1: x = 0; FromNtmv = r[1]; UnitNtmv = Occurrence.TurnsUnit; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int IterationRepetitionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 2; break;
            case 2: x = 3; break;
            case 3: x = r[1]; ToNtmv = r[2]; break;
            case 4: x = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TurnRepetitionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; ToNtmv = r[2]; break;
            case 1: x = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int RepsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; break;
            case 1: x = r[1]; break;
            case 2: x = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}
