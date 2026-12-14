// Ported from Inform 7, lexicon module: Chapter 1/Lexicon Module.w and Chapter 1/Lexicon.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Lexicon;

/// <summary>
/// The state of the lexicon module for one run (upstream's globals in the lexicon
/// module), created after the <see cref="SyntaxModule"/>. Constructing it does what
/// upstream's <c>LexiconModule::start</c> does.
/// </summary>
/// <remarks>
/// The lexicon and the linguistics module call each other: the lexicon removes
/// articles and marks cardinals through <see cref="Linguistics"/>, which the
/// <see cref="Quiddity.Linguistics.LinguisticsModule"/> sets when it is created.
/// Where upstream compiles code only when a higher module is present (<c>CORE_MODULE</c>,
/// <c>KINDS_MODULE</c>) or defines a callback (<c>*_LEXICON_CALLBACK</c>), this has a
/// nullable hook; without it, the module behaves as in a tool which lacks the higher
/// module.
/// </remarks>
public sealed class LexiconModule
{
    /// <summary>Upstream's <c>EXCERPT_MEANINGS_DA</c> in every tool which imports this module; <c>EXCERPT_PARSING_DA</c> is the next.</summary>
    public const int DefaultFirstDebugAspect = 8;

    /// <summary>Upstream's <c>MAX_TOKENS_PER_EXCERPT_MEANING</c>.</summary>
    public const int MaxTokensPerExcerptMeaning = 32;

    /// <summary>Upstream's meaning codes defined by this module.</summary>
    public const uint MiscellaneousMC = 0x00000001;
    public const uint NounMC = 0x00000002;
    public const uint ExactNounMC = 0x00080000;
    public const uint AdjectiveMC = 0x00000004;

    /// <summary>Upstream's <c>ONE_WEIRD_TRICK_DISCOVERED_BY_A_MOM_MC</c>: the default parametrised parsing bitmap.</summary>
    public const uint OneWeirdTrickDiscoveredByAMomMC = 0x00000004;

    /// <summary>Upstream's <c>CAPITALISED_VARIANT_FORM</c>, a bit of an excerpt hash.</summary>
    public const int CapitalisedVariantForm = 1 << 30;

    /// <summary>Upstream's <c>TooLongName_LEXICONERROR</c>.</summary>
    public const int TooLongNameLexiconError = 1;

    /// <summary>
    /// Creates the module. <paramref name="meaningAnnotation"/> is the number of
    /// upstream's <c>meaning_ANNOT</c> in the tool: 8 in the services' test tools, 9
    /// in <c>inform7</c>.
    /// </summary>
    public LexiconModule(SyntaxModule syntax, Quiddity.Linguistics.LinguisticsNonterminals linguisticsNonterminals,
        int meaningAnnotation, int firstDebugAspect = DefaultFirstDebugAspect)
    {
        Syntax = syntax;
        LinguisticsNonterminals = linguisticsNonterminals;
        Words = syntax.Words;
        Foundation = syntax.Foundation;
        ExcerptMeaningsDA = firstDebugAspect;
        ExcerptParsingDA = firstDebugAspect + 1;
        MeaningAnnot = meaningAnnotation;
        Meaning = new ObjectAnnotation<ExcerptMeaning>(meaningAnnotation);
        Foundation.DebuggingLog.DeclareAspect(ExcerptMeaningsDA, "excerpt meanings", false, false);
        Foundation.DebuggingLog.DeclareAspect(ExcerptParsingDA, "excerpt parsing", false, false);
        Foundation.Writers.RegisterLogger('M', (stream, data) => ExcerptMeanings.Log(this, stream, (ExcerptMeaning?)data));
        Annotations.DeclareType(syntax, meaningAnnotation, WriteMeaningAnnot);
        // Upstream's VOCABULARY_MEANING_INITIALISER_WORDS_CALLBACK is compiled in, and so
        // applies to every vocabulary entry; entries made before this module started
        // are given their attachments now, in creation order.
        foreach (var ve in Foundation.Memory.LoopOver<VocabularyEntry>())
            ve.Means ??= ExcerptMeanings.NewVocabularyAttachment(this, ve);
        Words.Vocabulary.MeaningInitialiser = ve => ExcerptMeanings.NewVocabularyAttachment(this, ve);
    }

    public FoundationModule Foundation { get; }

    public WordsModule Words { get; }

    public SyntaxModule Syntax { get; }

    /// <summary>The linguistics module's nonterminals, which exist before either module.</summary>
    public Quiddity.Linguistics.LinguisticsNonterminals LinguisticsNonterminals { get; }

    /// <summary>The linguistics module, set when it is created.</summary>
    public Quiddity.Linguistics.LinguisticsModule Linguistics { get; internal set; } = null!;

    /// <summary>Upstream's <c>EXCERPT_MEANINGS_DA</c>.</summary>
    public int ExcerptMeaningsDA { get; }

    /// <summary>Upstream's <c>EXCERPT_PARSING_DA</c>.</summary>
    public int ExcerptParsingDA { get; }

    /// <summary>Upstream's <c>meaning_ANNOT</c>.</summary>
    public int MeaningAnnot { get; }

    /// <summary>Upstream's <c>Node::get_meaning</c> and <c>Node::set_meaning</c>.</summary>
    public ObjectAnnotation<ExcerptMeaning> Meaning { get; }

    /// <summary>Upstream's <c>EXACT_PARSING_BITMAP</c>, which <c>inform7</c> redefines.</summary>
    public uint ExactParsingBitmap { get; set; } = MiscellaneousMC + ExactNounMC;

    /// <summary>Upstream's <c>SUBSET_PARSING_BITMAP</c>.</summary>
    public uint SubsetParsingBitmap { get; set; } = NounMC;

    /// <summary>Upstream's <c>PARAMETRISED_PARSING_BITMAP</c>, which <c>inform7</c> redefines.</summary>
    public uint ParametrisedParsingBitmap { get; set; } = OneWeirdTrickDiscoveredByAMomMC;

    // ------------------------------------------------------------------------
    // State

    /// <summary>Upstream's <c>lexicon_in_maximal_mode</c>.</summary>
    internal bool LexiconInMaximalMode { get; set; }

    /// <summary>Upstream's <c>blank_says_p</c>: the meanings with a single blank token.</summary>
    internal ParseNode? BlankSaysP { get; set; }

    /// <summary>Upstream's <c>word_to_suppress_in_phrases</c>.</summary>
    public VocabularyEntry? WordToSuppressInPhrases { get; set; }

    internal int NoCallsToParseExcerpt;
    internal int NoMeaningsTried;
    internal int NoMeaningsTriedInDetail;
    internal int NoSuccessfulCallsToParseExcerpt;
    internal int NoMatchedEms;

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Whether the core module is present (upstream's <c>CORE_MODULE</c>): if so, registering
    /// a meaning warns the Preform cache of changes, and calls <see cref="RegistrationMarker"/>.
    /// </summary>
    public bool CoreModulePresent { get; set; }

    /// <summary>
    /// Called by <see cref="ExcerptMeanings.Register"/> in the core module's presence, with
    /// the meaning code and wording, to mark the words for the core's nonterminals (upstream
    /// marks nouns with <c>&lt;s-object-instance&gt;</c> and kinds with <c>&lt;k-kind&gt;</c>).
    /// </summary>
    public Action<uint, Wording>? RegistrationMarker { get; set; }

    /// <summary>
    /// Called first when a vocabulary entry is given its lexicon data (in upstream, with
    /// <c>KINDS_MODULE</c>, to flag kind variables with <c>KIND_FAST_MC</c>). The kinds
    /// module should also apply it to the entries which already exist when it starts.
    /// </summary>
    public Action<VocabularyEntry>? NewVocabularyAttachmentHook { get; set; }

    /// <summary>Upstream's <c>EM_ALLOW_BLANK_TEST_LEXICON_CALLBACK</c>.</summary>
    public Func<uint, bool>? AllowBlankTest { get; set; }

    /// <summary>Upstream's <c>EM_CASE_SENSITIVITY_TEST_LEXICON_CALLBACK</c>.</summary>
    public Func<uint, bool>? CaseSensitivityTest { get; set; }

    /// <summary>Upstream's <c>EM_IGNORE_DEFINITE_ARTICLE_TEST_LEXICON_CALLBACK</c>.</summary>
    public Func<uint, bool>? IgnoreDefiniteArticleTest { get; set; }

    /// <summary>Upstream's <c>PROBLEM_LEXICON_CALLBACK</c>.</summary>
    public Action<int, Wording, object?, int>? ProblemCallback { get; set; }

    /// <summary>Upstream's <c>PARSE_EXACTLY_LEXICON_CALLBACK</c>.</summary>
    public Func<ExcerptMeaning, bool>? ParseExactlyCallback { get; set; }

    /// <summary>
    /// Upstream's <c>PN_FROM_EM_LEXICON_CALLBACK</c>, which the linguistics module defines
    /// (as <c>Nouns::extract_noun_as_rvalue</c>), and installs when it is created.
    /// </summary>
    public Func<ExcerptMeaning, ParseNode>? PnFromEmCallback { get; set; }

    /// <summary>
    /// In the core module's presence (upstream's <c>CORE_MODULE</c>), whether the meaning
    /// of a phrase allows phrase options (upstream's <c>ToPhraseFamily::meaning_as_phrase</c>
    /// followed by <c>PhraseOptions::allows_options</c>).
    /// </summary>
    public Func<ExcerptMeaning, bool>? PhraseAllowsOptions { get; set; }

    /// <summary>The core module's <c>is_phrase_option_ANNOT</c>, needed with <see cref="PhraseAllowsOptions"/>.</summary>
    public int IsPhraseOptionAnnot { get; set; }

    private void WriteMeaningAnnot(TextStream? output, ParseNode p)
    {
        var em = Meaning.Get(p);
        if (em is not null)
        {
            Foundation.WriteTo(output, " {meaning: ");
            ExcerptMeanings.Log(this, output, em);
            Foundation.WriteTo(output, "}");
        }
    }
}

/// <summary>The lexicon (upstream's <c>Lexicon::</c>).</summary>
public static class Lexicon
{
    /// <summary>Registers a meaning for the text <paramref name="wd"/>.</summary>
    public static ExcerptMeaning Register(LexiconModule m, uint meaningCode, Wording wd, object? data)
    {
        if (Wordings.Empty(wd)) InternalErrorException.Raise("tried to register empty excerpt meaning", "services/lexicon-module/Chapter 1/Lexicon.w", 10);
        return ExcerptMeanings.Register(m, meaningCode, wd, data);
    }

    public static object? GetData(ExcerptMeaning em) => em.Data;

    /// <summary>The meanings of the text, as a list of alternatives, or null.</summary>
    public static ParseNode? Retrieve(LexiconModule m, uint mcBitmap, Wording wd)
    {
        if (mcBitmap == LexiconModule.NounMC + LexiconModule.ExactNounMC)
        {
            var p = FromLexicon.Parse(m, LexiconModule.ExactNounMC, wd);
            if (p is not null) return p;
            return FromLexicon.Parse(m, LexiconModule.NounMC, wd);
        }
        return FromLexicon.Parse(m, mcBitmap, wd);
    }

    public static ParseNode? RetrieveLongestInitialSegment(LexiconModule m, uint mcBitmap, Wording wd)
    {
        var s = m.LexiconInMaximalMode;
        m.LexiconInMaximalMode = true;
        var p = FromLexicon.Parse(m, mcBitmap, wd);
        m.LexiconInMaximalMode = s;
        return p;
    }

    public static int WordingHash(LexiconModule m, Wording wd) => ExcerptMeanings.HashCode(m, wd);
}

/// <summary>
/// The lexicon's data on each vocabulary entry (upstream's <c>vocabulary_lexicon_data</c>,
/// the <c>means</c> field of a <c>vocabulary_entry</c>), held in <see cref="VocabularyEntry.Means"/>.
/// </summary>
public sealed class VocabularyLexiconData
{
    /// <summary>The kind with this single-word name, if any (upstream's <c>one_word_kind</c>, with <c>KINDS_MODULE</c>).</summary>
    public object? OneWordKind { get; set; }

    /// <summary>Meanings starting with this word.</summary>
    public ParseNode? StartList { get; set; }

    /// <summary>Meanings ending with this word.</summary>
    public ParseNode? EndList { get; set; }

    /// <summary>Meanings with this word inside but at neither end.</summary>
    public ParseNode? MiddleList { get; set; }

    /// <summary>Meanings allowing subsets which include this word.</summary>
    public ParseNode? SubsetList { get; set; }

    public int SubsetListLength { get; set; }

    /// <summary>Used only for diagnostics.</summary>
    public bool ScannedAlready { get; set; }

    /// <summary>The lexicon data of a vocabulary entry.</summary>
    public static VocabularyLexiconData Of(VocabularyEntry ve) => (VocabularyLexiconData)ve.Means!;
}
