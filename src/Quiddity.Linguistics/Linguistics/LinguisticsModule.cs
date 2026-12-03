// Ported from Inform 7, linguistics module: Chapter 1/Linguistics Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>
/// What a regular verb means (upstream's <c>VERB_MEANING_LINGUISTICS_TYPE</c>): in
/// <c>inform7</c> a binary predicate, in <c>linguistics-test</c> a <c>rel</c>. Sentence
/// diagrams print its name.
/// </summary>
public interface IVerbMeaningRelation
{
    /// <summary>Upstream's <c>debugging_log_name</c>.</summary>
    TextStream? DebuggingLogName { get; }
}

/// <summary>
/// The code for a special meaning of a verb (upstream's <c>special_meaning_fn</c>):
/// given a task (<see cref="SpecialMeanings.AcceptSmft"/>, or a higher module's), the
/// verb node and the noun phrases, it returns nonzero if it carries out the task.
/// </summary>
public delegate int SpecialMeaningFn(int task, ParseNode v, Wording[]? nps);

/// <summary>
/// The state of the linguistics module for one run (upstream's globals in the
/// linguistics module), created after the <see cref="LexiconModule"/>. Constructing it
/// does what upstream's <c>LinguisticsModule::start</c> does.
/// </summary>
/// <remarks>
/// Where upstream compiles code only when a higher module is present (<c>CORE_MODULE</c>,
/// <c>IF_MODULE</c>) or defines a callback or constant (<c>*_LINGUISTICS_CALLBACK</c>,
/// <c>VERB_MEANING_*</c>), this has a nullable hook or a property; without it, the
/// module behaves as in a tool which lacks the higher module.
/// </remarks>
public sealed partial class LinguisticsModule
{
    /// <summary>Upstream's <c>LINGUISTIC_STOCK_DA</c> in every tool which imports this module.</summary>
    public const int DefaultFirstDebugAspect = 10;

    /// <summary>Upstream's <c>PREPOSITION_MC</c>.</summary>
    public const uint PrepositionMC = 0x00800000;

    /// <summary>
    /// Creates the module. <paramref name="firstAnnotation"/> is the number of upstream's
    /// <c>verbal_certainty_ANNOT</c>, the first of the module's twelve annotations: one more
    /// than the lexicon's <c>meaning_ANNOT</c> (9 in the services' test tools, 10 in
    /// <c>inform7</c>); it must be the number given to <see cref="Diagrams.Permissions"/>.
    /// </summary>
    public LinguisticsModule(LexiconModule lexicon, InflectionsModule inflections, LinguisticsNonterminals nonterminals,
        int firstAnnotation, int firstDebugAspect = DefaultFirstDebugAspect)
    {
        Lexicon = lexicon;
        Inflections = inflections;
        Syntax = lexicon.Syntax;
        Words = lexicon.Words;
        Foundation = lexicon.Foundation;
        Nonterminals = nonterminals;
        nonterminals.Module = this;
        lexicon.Linguistics = this;
        lexicon.PnFromEmCallback = em => Nouns.ExtractNounAsRvalue(this, em);

        LinguisticStockDA = firstDebugAspect;
        TimePeriodsDA = firstDebugAspect + 1;
        VerbUsagesDA = firstDebugAspect + 2;
        VerbFormsDA = firstDebugAspect + 3;
        Annot = new DiagramAnnotations(firstAnnotation);

        // Declare the debugging log aspects
        Foundation.DebuggingLog.DeclareAspect(LinguisticStockDA, "linguistic stock", false, false);
        Foundation.DebuggingLog.DeclareAspect(TimePeriodsDA, "time periods", false, false);
        Foundation.DebuggingLog.DeclareAspect(VerbUsagesDA, "verb usages", false, true);
        Foundation.DebuggingLog.DeclareAspect(VerbFormsDA, "verb forms", false, true);

        // Declare the writers and loggers
        var writers = Foundation.Writers;
        writers.RegisterLogger('t', (stream, data) => Occurrence.Log(this, stream, (TimePeriod?)data));
        writers.RegisterLogger('p', (stream, data) => Prepositions.Log(this, stream, (Preposition?)data));
        writers.RegisterLogger('w', (stream, data) => Verbs.LogVerb(this, stream, (Verb?)data));
        writers.RegisterLogger('y', (stream, data) => VerbMeanings.Log(this, stream, (VerbMeaning?)data));
        writers.RegisterLogger('z', (stream, data) => Nouns.Write(this, stream, (Noun?)data));

        // Upstream names its memory reasons STOCK_MREASON and SWS_MREASON here, for
        // memory usage reports, which Quiddity does not make.

        Stock.CreateCategories(this);
        Cardinals.EnableInWordForm(this);
        Articles.MarkForPreform(this);
        Prepositions.MarkForPreform(this);
        Diagrams.DeclareAnnotations(this);

        Words.Nti.PreformOptimiser = () => PreformOptimiser();
    }

    public FoundationModule Foundation { get; }

    public WordsModule Words { get; }

    public SyntaxModule Syntax { get; }

    public InflectionsModule Inflections { get; }

    public LexiconModule Lexicon { get; }

    public LinguisticsNonterminals Nonterminals { get; }

    /// <summary>Upstream's <c>LINGUISTIC_STOCK_DA</c>.</summary>
    public int LinguisticStockDA { get; }

    /// <summary>Upstream's <c>TIME_PERIODS_DA</c>.</summary>
    public int TimePeriodsDA { get; }

    /// <summary>Upstream's <c>VERB_USAGES_DA</c>.</summary>
    public int VerbUsagesDA { get; }

    /// <summary>Upstream's <c>VERB_FORMS_DA</c>.</summary>
    public int VerbFormsDA { get; }

    /// <summary>The module's annotations of parse nodes.</summary>
    public DiagramAnnotations Annot { get; }

    /// <summary>Upstream's <c>preform_lookahead_mode</c>.</summary>
    internal bool PreformLookaheadMode => Words.Preform.PreformLookaheadMode;

    private bool firstRoundOfNtOptimisationMade;

    /// <summary>Upstream's <c>LinguisticsModule::preform_optimiser</c>, the words module's <c>PREFORM_OPTIMISER_WORDS_CALLBACK</c>.</summary>
    public void PreformOptimiser()
    {
        Cardinals.PreformOptimiser(this);
        VerbUsages.PreformOptimiser(this);
        Prepositions.PreformOptimiser(this);
        if (!firstRoundOfNtOptimisationMade)
        {
            firstRoundOfNtOptimisationMade = true;
            Quantifiers.MakeBuiltIn(this);
        }
    }

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Whether the core module is present (upstream's <c>CORE_MODULE</c>): if so, the
    /// <c>$y</c> logger names regular meanings, rather than writing "(regular)".
    /// </summary>
    public bool CoreModulePresent { get; set; }

    /// <summary>
    /// In the core module's presence, whether a literal number cannot be represented in
    /// the virtual machine (upstream's <c>Task::veto_number</c>).
    /// </summary>
    public Func<int, bool>? VetoNumber { get; set; }

    /// <summary>
    /// In the core module's presence, the Inter primitive for a quantifier's comparison
    /// operator (<c>"=="</c>, <c>"~="</c>, <c>"&gt;="</c>, <c>"&gt;"</c>, <c>"&lt;="</c> or
    /// <c>"&lt;"</c>), which upstream stores as <c>operator_prim</c>.
    /// </summary>
    public Func<string, uint>? QuantifierOperatorPrim { get; set; }

    /// <summary>Upstream's <c>ADJECTIVE_MEANING_LINGUISTICS_CALLBACK</c>.</summary>
    public Action<Adjective>? AdjectiveMeaningCallback { get; set; }

    /// <summary>Upstream's <c>ADJECTIVE_COMPILATION_LINGUISTICS_CALLBACK</c>.</summary>
    public Action<Adjective, Wording>? AdjectiveCompilationCallback { get; set; }

    /// <summary>Upstream's <c>ADJECTIVE_NAME_VETTING_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<Wording, bool>? AdjectiveNameVetting { get; set; }

    /// <summary>Upstream's <c>NOUN_COMPILATION_LINGUISTICS_CALLBACK</c>.</summary>
    public Action<Noun>? NounCompilationCallback { get; set; }

    /// <summary>Upstream's <c>NOUN_DISAMBIGUATION_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<ParseNode, bool, NounUsage?>? NounDisambiguationCallback { get; set; }

    /// <summary>Upstream's <c>VERB_COMPILATION_LINGUISTICS_CALLBACK</c>.</summary>
    public Action<Verb>? VerbCompilationCallback { get; set; }

    /// <summary>Upstream's <c>VERB_FORM_COMPILATION_LINGUISTICS_CALLBACK</c>.</summary>
    public Action<VerbForm>? VerbFormCompilationCallback { get; set; }

    /// <summary>Upstream's <c>VERB_MEANING_REVERSAL_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<IVerbMeaningRelation, IVerbMeaningRelation?>? VerbMeaningReversal { get; set; }

    /// <summary>Upstream's <c>VERB_MEANING_EQUALITY</c>: the meaning of "to be".</summary>
    public IVerbMeaningRelation? VerbMeaningEquality { get; set; }

    /// <summary>Upstream's <c>VERB_MEANING_POSSESSION</c>: the meaning of "to have".</summary>
    public IVerbMeaningRelation? VerbMeaningPossession { get; set; }

    /// <summary>
    /// Upstream's <c>VERB_MEANING_UNIVERSAL_CALCULUS_RELATION</c>, read when used: without it,
    /// <c>&lt;universal-verb&gt;</c> never matches.
    /// </summary>
    public Func<IVerbMeaningRelation?>? VerbMeaningUniversal { get; set; }

    /// <summary>Upstream's <c>ADAPTIVE_PERSON_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<object?, int>? AdaptivePersonCallback { get; set; }

    /// <summary>Upstream's <c>ADAPTIVE_NUMBER_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<object?, int>? AdaptiveNumberCallback { get; set; }

    /// <summary>Upstream's <c>ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<VerbConjugation, int, int, int, bool>? AllowVerbInAssertions { get; set; }

    /// <summary>Upstream's <c>ALLOW_VERB_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<VerbConjugation, int, int, int, bool>? AllowVerb { get; set; }

    /// <summary>Upstream's <c>TRACING_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<int, bool>? TracingCallback { get; set; }

    /// <summary>Upstream's <c>ALLOW_OF_LINGUISTICS_CALLBACK</c>.</summary>
    public Func<Wording, Wording, bool>? AllowOfCallback { get; set; }

    /// <summary>
    /// Whether the if module is present (upstream's <c>IF_MODULE</c>): if so, "worn" and
    /// "carried" are implied relationships with <see cref="RWearing"/> and <see cref="RCarrying"/>.
    /// </summary>
    public bool IfModulePresent { get; set; }

    /// <summary>The if module's <c>R_wearing</c>.</summary>
    public IVerbMeaningRelation? RWearing { get; set; }

    /// <summary>The if module's <c>R_carrying</c>.</summary>
    public IVerbMeaningRelation? RCarrying { get; set; }
}
