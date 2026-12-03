// Ported from Inform 7, inflections module: Chapter 1/Inflections Module.w and
// Chapter 4/Default Language.w.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Inflections;

/// <summary>
/// The state of the inflections module for one run (upstream's globals in the
/// inflections module), created after the <see cref="WordsModule"/>. Constructing it
/// does what upstream's <c>InflectionsModule::start</c> does.
/// </summary>
/// <remarks>
/// Natural languages are opaque here, as upstream's <c>NATURAL_LANGUAGE_WORDS_TYPE</c>
/// is to this module: an <c>object</c>, which is null for "no language given" (and for
/// every language in a tool without the supervisor module, such as
/// <c>inflections-test</c>).
/// </remarks>
public sealed class InflectionsModule
{
    /// <summary>
    /// Upstream's <c>CONSTRUCTED_PAST_PARTICIPLES_DA</c>, 6 in every tool which imports
    /// this module (foundation's four and words' two come first); <c>CONSTRUCTED_PLURALS_DA</c>
    /// is the next.
    /// </summary>
    public const int DefaultFirstDebugAspect = 6;

    public InflectionsModule(WordsModule words, InflectionsNonterminals nonterminals,
        int firstDebugAspect = DefaultFirstDebugAspect)
    {
        Words = words;
        Foundation = words.Foundation;
        Nonterminals = nonterminals;
        ConstructedPastParticiplesDA = firstDebugAspect;
        ConstructedPluralsDA = firstDebugAspect + 1;
        Foundation.DebuggingLog.DeclareAspect(ConstructedPastParticiplesDA, "constructed past participles", false, false);
        Foundation.DebuggingLog.DeclareAspect(ConstructedPluralsDA, "constructed plurals", false, false);
    }

    public WordsModule Words { get; }

    public FoundationModule Foundation { get; }

    public InflectionsNonterminals Nonterminals { get; }

    /// <summary>Upstream's <c>CONSTRUCTED_PAST_PARTICIPLES_DA</c>.</summary>
    public int ConstructedPastParticiplesDA { get; }

    /// <summary>Upstream's <c>CONSTRUCTED_PLURALS_DA</c>.</summary>
    public int ConstructedPluralsDA { get; }

    /// <summary>Upstream's <c>default_language_for_linguistics</c>: see <see cref="DefaultLanguage"/>.</summary>
    internal object? DefaultLanguageForLinguistics { get; set; }

    /// <summary>Upstream's <c>indef_trie</c>, made when first needed by <see cref="ArticleInflection"/>.</summary>
    internal MatchAvinue? IndefTrie { get; set; }

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Upstream's <c>PREFORM_ERROR_INFLECTIONS_CALLBACK</c> (installed by core, as
    /// <c>CorePreform::inflections_problem</c>): reports an error in the declension
    /// grammar of the given nonterminal and language. Without it, the error is
    /// written to standard error and is an internal error.
    /// </summary>
    public Action<Nonterminal?, object?, TextStream>? PreformErrorCallback { get; set; }

    /// <summary>
    /// Upstream's <c>VC_COMPILATION_INFLECTIONS_CALLBACK</c> (installed by runtime, as
    /// <c>RTVerbs::initialise_verb_conjugation</c>): called on each new conjugation,
    /// which it can give <see cref="VerbConjugation.CompilationData"/>.
    /// </summary>
    public Action<VerbConjugation>? VcCompilationCallback { get; set; }
}

/// <summary>
/// The default natural language (upstream's <c>DefaultLanguage::</c>), which
/// linguistic functions use when given none.
/// </summary>
public static class DefaultLanguage
{
    public static void Set(InflectionsModule m, object? nl) => m.DefaultLanguageForLinguistics = nl;

    public static object? Get(InflectionsModule m, object? nl) => nl ?? m.DefaultLanguageForLinguistics;
}
