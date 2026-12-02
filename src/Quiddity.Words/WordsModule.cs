// Ported from Inform 7, words module: Chapter 1/Words Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>
/// The state of the words module for one run (upstream's globals in the words
/// module), created after the <see cref="FoundationModule"/> it uses. Constructing
/// it does what upstream's <c>WordsModule::start</c> does.
/// </summary>
public sealed class WordsModule
{
    /// <summary>Upstream's <c>LEXICAL_OUTPUT_DA</c>, as numbered in <c>inform7</c>.</summary>
    public const int LexicalOutputDA = 4;

    /// <summary>Upstream's <c>VOCABULARY_DA</c>, as numbered in <c>inform7</c>.</summary>
    public const int VocabularyDA = 5;

    /// <summary>
    /// Starts the words module, registering its own nonterminals and then those of
    /// <paramref name="nonterminalRegistrars"/>, in order: one registrar for each higher
    /// module with nonterminals (or test driver), in the tool's import order, as
    /// upstream registers every nonterminal in the program at this point. See
    /// <see cref="Nonterminals"/>.
    /// </summary>
    public WordsModule(FoundationModule foundation, params IEnumerable<Action<Nonterminals>> nonterminalRegistrars)
    {
        Foundation = foundation;
        Vocabulary = new Vocabulary(this);
        Word = new Word(this);
        WordAssemblages = new WordAssemblages(this);
        Lexer = new Lexer(this);
        Wordings = new Wordings(this);
        Feeds = new Feeds(this);
        TextFromFiles = new TextFromFiles(this);
        Identifiers = new Identifiers(this);
        Nonterminals = new Nonterminals(this);
        BasicNonterminals = new BasicNonterminals(this);
        LoadPreform = new LoadPreform(this);
        Optimiser = new Optimiser(this);
        Nti = new Nti(this);
        Instrumentation = new Instrumentation(this);
        Preform = new Preform(this);
        PreformUtilities = new PreformUtilities(this);

        var writers = foundation.Writers;
        writers.RegisterWriter('A', WordAssemblages.Writer);
        writers.RegisterWriter('N', Lexer.Writer);
        writers.RegisterWriter('V', Vocabulary.Writer);
        writers.RegisterWriter('W', Wordings.Writer);

        foundation.DebuggingLog.DeclareAspect(LexicalOutputDA, "lexical output", false, false);
        foundation.DebuggingLog.DeclareAspect(VocabularyDA, "vocabulary", false, false);

        writers.RegisterLogger('f', WordAssemblages.Log);
        writers.RegisterLogger('v', Vocabulary.Log);

        // Source references in HTML are divided into fields when this module is present.
        foundation.Html.WordsModulePresent = true;

        Lexer.Start();
        Vocabulary.CreatePunctuation();
        LoadPreform.CreatePunctuation();
        Nonterminals.Register(nonterminalRegistrars);
    }

    public FoundationModule Foundation { get; }

    public Vocabulary Vocabulary { get; }

    public Word Word { get; }

    public WordAssemblages WordAssemblages { get; }

    public Lexer Lexer { get; }

    public Wordings Wordings { get; }

    public Feeds Feeds { get; }

    public TextFromFiles TextFromFiles { get; }

    public Identifiers Identifiers { get; }

    public Nonterminals Nonterminals { get; }

    public BasicNonterminals BasicNonterminals { get; }

    public LoadPreform LoadPreform { get; }

    public Optimiser Optimiser { get; }

    public Nti Nti { get; }

    public Instrumentation Instrumentation { get; }

    public Preform Preform { get; }

    public PreformUtilities PreformUtilities { get; }
}
