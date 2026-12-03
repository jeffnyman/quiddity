// Ported from Inform 7, inflections module: Chapter 1/Inflections Module.w and
// Chapter 4/Default Language.w, with the nonterminals of Chapters 2 to 4.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Inflections;

/// <summary>
/// The nonterminals the inflections module defines, registered with the words module
/// as upstream registers them in <c>WordsModule::start</c>: pass <see cref="Register"/>
/// to the <see cref="WordsModule"/> constructor in import order, then give this object
/// to the <see cref="InflectionsModule"/>. Their grammar (English's) comes from the
/// tool's <c>Syntax.preform</c>; none has actions of its own, so each passes on its
/// production number, and the two internal ones never match: they are only markers
/// in verb conjugations.
/// </summary>
public sealed class InflectionsNonterminals
{
    /// <summary><c>&lt;comparative-construction&gt;</c>.</summary>
    public Nonterminal ComparativeConstruction { get; private set; } = null!;

    /// <summary><c>&lt;auxiliary-verb-only&gt;</c>.</summary>
    public Nonterminal AuxiliaryVerbOnly { get; private set; } = null!;

    /// <summary><c>&lt;not-instance-of-verb-at-run-time&gt;</c>.</summary>
    public Nonterminal NotInstanceOfVerbAtRunTime { get; private set; } = null!;

    /// <summary><c>&lt;singular-noun-to-its-indefinite-article&gt;</c>.</summary>
    public Nonterminal SingularNounToItsIndefiniteArticle { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-indef-a&gt;</c>.</summary>
    public Nonterminal EnTrieIndefA { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-indef-b&gt;</c>.</summary>
    public Nonterminal EnTrieIndefB { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-indef-c&gt;</c>.</summary>
    public Nonterminal EnTrieIndefC { get; private set; } = null!;

    /// <summary><c>&lt;singular-noun-to-its-plural&gt;</c>.</summary>
    public Nonterminal SingularNounToItsPlural { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-plural-uninflected&gt;</c>.</summary>
    public Nonterminal EnTriePluralUninflected { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-plural-pronouns&gt;</c>.</summary>
    public Nonterminal EnTriePluralPronouns { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-plural-irregular&gt;</c>.</summary>
    public Nonterminal EnTriePluralIrregular { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-plural-irregular-inflections&gt;</c>.</summary>
    public Nonterminal EnTriePluralIrregularInflections { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-plural-assimilated-classical-inflections&gt;</c>.</summary>
    public Nonterminal EnTriePluralAssimilatedClassicalInflections { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-plural-irregular-o-suffixes&gt;</c>.</summary>
    public Nonterminal EnTriePluralIrregularOSuffixes { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-plural-regular-inflections&gt;</c>.</summary>
    public Nonterminal EnTriePluralRegularInflections { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-plural-append-s&gt;</c>.</summary>
    public Nonterminal EnTriePluralAppendS { get; private set; } = null!;

    /// <summary><c>&lt;verb-conjugation-instructions&gt;</c>.</summary>
    public Nonterminal VerbConjugationInstructions { get; private set; } = null!;

    /// <summary><c>&lt;to-have-conjugation&gt;</c>.</summary>
    public Nonterminal ToHaveConjugation { get; private set; } = null!;

    /// <summary><c>&lt;to-have-tabulation&gt;</c>.</summary>
    public Nonterminal ToHaveTabulation { get; private set; } = null!;

    /// <summary><c>&lt;to-have-present&gt;</c>.</summary>
    public Nonterminal ToHavePresent { get; private set; } = null!;

    /// <summary><c>&lt;to-do-conjugation&gt;</c>.</summary>
    public Nonterminal ToDoConjugation { get; private set; } = null!;

    /// <summary><c>&lt;to-do-tabulation&gt;</c>.</summary>
    public Nonterminal ToDoTabulation { get; private set; } = null!;

    /// <summary><c>&lt;to-do-present&gt;</c>.</summary>
    public Nonterminal ToDoPresent { get; private set; } = null!;

    /// <summary><c>&lt;regular-verb-conjugation&gt;</c>.</summary>
    public Nonterminal RegularVerbConjugation { get; private set; } = null!;

    /// <summary><c>&lt;regular-verb-tabulation&gt;</c>.</summary>
    public Nonterminal RegularVerbTabulation { get; private set; } = null!;

    /// <summary><c>&lt;regular-verb-present&gt;</c>.</summary>
    public Nonterminal RegularVerbPresent { get; private set; } = null!;

    /// <summary><c>&lt;to-be-conjugation&gt;</c>.</summary>
    public Nonterminal ToBeConjugation { get; private set; } = null!;

    /// <summary><c>&lt;to-be-tabulation&gt;</c>.</summary>
    public Nonterminal ToBeTabulation { get; private set; } = null!;

    /// <summary><c>&lt;to-be-present&gt;</c>.</summary>
    public Nonterminal ToBePresent { get; private set; } = null!;

    /// <summary><c>&lt;to-be-past&gt;</c>.</summary>
    public Nonterminal ToBePast { get; private set; } = null!;

    /// <summary><c>&lt;to-be-able-to-conjugation&gt;</c>.</summary>
    public Nonterminal ToBeAbleToConjugation { get; private set; } = null!;

    /// <summary><c>&lt;to-be-able-to-tabulation&gt;</c>.</summary>
    public Nonterminal ToBeAbleToTabulation { get; private set; } = null!;

    /// <summary><c>&lt;to-be-able-to-auxiliary&gt;</c>.</summary>
    public Nonterminal ToBeAbleToAuxiliary { get; private set; } = null!;

    /// <summary><c>&lt;to-be-able-to-auxiliary-tabulation&gt;</c>.</summary>
    public Nonterminal ToBeAbleToAuxiliaryTabulation { get; private set; } = null!;

    /// <summary><c>&lt;modal-conjugation&gt;</c>.</summary>
    public Nonterminal ModalConjugation { get; private set; } = null!;

    /// <summary><c>&lt;modal-tabulation&gt;</c>.</summary>
    public Nonterminal ModalTabulation { get; private set; } = null!;

    /// <summary><c>&lt;contracted-to-be-conjugation&gt;</c>.</summary>
    public Nonterminal ContractedToBeConjugation { get; private set; } = null!;

    /// <summary><c>&lt;contracted-to-be-tabulation&gt;</c>.</summary>
    public Nonterminal ContractedToBeTabulation { get; private set; } = null!;

    /// <summary><c>&lt;contracted-to-be-present&gt;</c>.</summary>
    public Nonterminal ContractedToBePresent { get; private set; } = null!;

    /// <summary><c>&lt;contracted-to-be-past&gt;</c>.</summary>
    public Nonterminal ContractedToBePast { get; private set; } = null!;

    /// <summary><c>&lt;contracted-to-be-past-negated&gt;</c>.</summary>
    public Nonterminal ContractedToBePastNegated { get; private set; } = null!;

    /// <summary><c>&lt;contracted-to-have-conjugation&gt;</c>.</summary>
    public Nonterminal ContractedToHaveConjugation { get; private set; } = null!;

    /// <summary><c>&lt;contracted-to-have-tabulation&gt;</c>.</summary>
    public Nonterminal ContractedToHaveTabulation { get; private set; } = null!;

    /// <summary><c>&lt;contracted-to-have-present&gt;</c>.</summary>
    public Nonterminal ContractedToHavePresent { get; private set; } = null!;

    /// <summary><c>&lt;arent-conjugation&gt;</c>.</summary>
    public Nonterminal ArentConjugation { get; private set; } = null!;

    /// <summary><c>&lt;arent-tabulation&gt;</c>.</summary>
    public Nonterminal ArentTabulation { get; private set; } = null!;

    /// <summary><c>&lt;arent-present&gt;</c>.</summary>
    public Nonterminal ArentPresent { get; private set; } = null!;

    /// <summary><c>&lt;arent-past&gt;</c>.</summary>
    public Nonterminal ArentPast { get; private set; } = null!;

    /// <summary><c>&lt;arent-perfect&gt;</c>.</summary>
    public Nonterminal ArentPerfect { get; private set; } = null!;

    /// <summary><c>&lt;informal-negated-modal-conjugation&gt;</c>.</summary>
    public Nonterminal InformalNegatedModalConjugation { get; private set; } = null!;

    /// <summary><c>&lt;informal-negated-modal-tabulation&gt;</c>.</summary>
    public Nonterminal InformalNegatedModalTabulation { get; private set; } = null!;

    /// <summary><c>&lt;informal-negated-modal-present&gt;</c>.</summary>
    public Nonterminal InformalNegatedModalPresent { get; private set; } = null!;

    /// <summary><c>&lt;cant-modal-conjugation&gt;</c>.</summary>
    public Nonterminal CantModalConjugation { get; private set; } = null!;

    /// <summary><c>&lt;cant-modal-tabulation&gt;</c>.</summary>
    public Nonterminal CantModalTabulation { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-modal-contracted-present&gt;</c>.</summary>
    public Nonterminal EnTrieModalContractedPresent { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-modal-contracted-past&gt;</c>.</summary>
    public Nonterminal EnTrieModalContractedPast { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-modal-contracted-future&gt;</c>.</summary>
    public Nonterminal EnTrieModalContractedFuture { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-present-participle&gt;</c>.</summary>
    public Nonterminal EnTriePresentParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-irregular-present-participle&gt;</c>.</summary>
    public Nonterminal EnTrieIrregularPresentParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-irregular-compound-present-participle&gt;</c>.</summary>
    public Nonterminal EnTrieIrregularCompoundPresentParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-regular-a-present-participle&gt;</c>.</summary>
    public Nonterminal EnTrieRegularAPresentParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-regular-b-present-participle&gt;</c>.</summary>
    public Nonterminal EnTrieRegularBPresentParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-regular-c-present-participle&gt;</c>.</summary>
    public Nonterminal EnTrieRegularCPresentParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-past-participle&gt;</c>.</summary>
    public Nonterminal EnTriePastParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-irregular-past-participle&gt;</c>.</summary>
    public Nonterminal EnTrieIrregularPastParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-present-verb-form&gt;</c>.</summary>
    public Nonterminal EnTriePresentVerbForm { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-irregular-third-person-present&gt;</c>.</summary>
    public Nonterminal EnTrieIrregularThirdPersonPresent { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-past&gt;</c>.</summary>
    public Nonterminal EnTriePast { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-irregular-past&gt;</c>.</summary>
    public Nonterminal EnTrieIrregularPast { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-irregular-compound-past&gt;</c>.</summary>
    public Nonterminal EnTrieIrregularCompoundPast { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-regular-a-past&gt;</c>.</summary>
    public Nonterminal EnTrieRegularAPast { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-regular-b-past&gt;</c>.</summary>
    public Nonterminal EnTrieRegularBPast { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-regular-c-past&gt;</c>.</summary>
    public Nonterminal EnTrieRegularCPast { get; private set; } = null!;

    /// <summary><c>&lt;pasturise-participle&gt;</c>.</summary>
    public Nonterminal PasturiseParticiple { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-pasturise-exceptions&gt;</c>.</summary>
    public Nonterminal EnTriePasturiseExceptions { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-pasturise-regular-y&gt;</c>.</summary>
    public Nonterminal EnTriePasturiseRegularY { get; private set; } = null!;

    /// <summary><c>&lt;en-trie-pasturise-regular&gt;</c>.</summary>
    public Nonterminal EnTriePasturiseRegular { get; private set; } = null!;

    /// <summary><c>&lt;adjective-to-plural&gt;</c>.</summary>
    public Nonterminal AdjectiveToPlural { get; private set; } = null!;

    /// <summary><c>&lt;adjective-to-masculine-singular&gt;</c>.</summary>
    public Nonterminal AdjectiveToMasculineSingular { get; private set; } = null!;

    /// <summary><c>&lt;adjective-to-feminine-singular&gt;</c>.</summary>
    public Nonterminal AdjectiveToFeminineSingular { get; private set; } = null!;

    /// <summary><c>&lt;adjective-to-masculine-plural&gt;</c>.</summary>
    public Nonterminal AdjectiveToMasculinePlural { get; private set; } = null!;

    /// <summary><c>&lt;adjective-to-feminine-plural&gt;</c>.</summary>
    public Nonterminal AdjectiveToFemininePlural { get; private set; } = null!;

    /// <summary><c>&lt;adjective-to-comparative&gt;</c>.</summary>
    public Nonterminal AdjectiveToComparative { get; private set; } = null!;

    /// <summary><c>&lt;adjective-to-superlative&gt;</c>.</summary>
    public Nonterminal AdjectiveToSuperlative { get; private set; } = null!;

    /// <summary><c>&lt;adjective-to-quiddity&gt;</c>.</summary>
    public Nonterminal AdjectiveToQuiddity { get; private set; } = null!;

    /// <summary><c>&lt;grammatical-case-names&gt;</c>.</summary>
    public Nonterminal GrammaticalCaseNames { get; private set; } = null!;

    /// <summary><c>&lt;noun-declension&gt;</c>.</summary>
    public Nonterminal NounDeclension { get; private set; } = null!;

    /// <summary><c>&lt;en-noun-declension-group&gt;</c>.</summary>
    public Nonterminal EnNounDeclensionGroup { get; private set; } = null!;

    /// <summary><c>&lt;en-noun-declension-tables&gt;</c>.</summary>
    public Nonterminal EnNounDeclensionTables { get; private set; } = null!;

    /// <summary><c>&lt;en-noun-declension-uninflected&gt;</c>.</summary>
    public Nonterminal EnNounDeclensionUninflected { get; private set; } = null!;

    /// <summary><c>&lt;article-declension&gt;</c>.</summary>
    public Nonterminal ArticleDeclension { get; private set; } = null!;

    /// <summary><c>&lt;en-article-declension&gt;</c>.</summary>
    public Nonterminal EnArticleDeclension { get; private set; } = null!;

    public void Register(Nonterminals nts)
    {
        ComparativeConstruction = nts.RegisterNonterminal("<comparative-construction>", BasicNonterminals.PassProductionNumber);
        AuxiliaryVerbOnly = nts.InternalNonterminal("<auxiliary-verb-only>", FailM, 1, 1000000000);
        NotInstanceOfVerbAtRunTime = nts.InternalNonterminal("<not-instance-of-verb-at-run-time>", FailM, 1, 1000000000);
        SingularNounToItsIndefiniteArticle = nts.RegisterNonterminal("<singular-noun-to-its-indefinite-article>", BasicNonterminals.PassProductionNumber);
        EnTrieIndefA = nts.RegisterNonterminal("<en-trie-indef-a>", BasicNonterminals.PassProductionNumber);
        EnTrieIndefB = nts.RegisterNonterminal("<en-trie-indef-b>", BasicNonterminals.PassProductionNumber);
        EnTrieIndefC = nts.RegisterNonterminal("<en-trie-indef-c>", BasicNonterminals.PassProductionNumber);
        SingularNounToItsPlural = nts.RegisterNonterminal("<singular-noun-to-its-plural>", BasicNonterminals.PassProductionNumber);
        EnTriePluralUninflected = nts.RegisterNonterminal("<en-trie-plural-uninflected>", BasicNonterminals.PassProductionNumber);
        EnTriePluralPronouns = nts.RegisterNonterminal("<en-trie-plural-pronouns>", BasicNonterminals.PassProductionNumber);
        EnTriePluralIrregular = nts.RegisterNonterminal("<en-trie-plural-irregular>", BasicNonterminals.PassProductionNumber);
        EnTriePluralIrregularInflections = nts.RegisterNonterminal("<en-trie-plural-irregular-inflections>", BasicNonterminals.PassProductionNumber);
        EnTriePluralAssimilatedClassicalInflections = nts.RegisterNonterminal("<en-trie-plural-assimilated-classical-inflections>", BasicNonterminals.PassProductionNumber);
        EnTriePluralIrregularOSuffixes = nts.RegisterNonterminal("<en-trie-plural-irregular-o-suffixes>", BasicNonterminals.PassProductionNumber);
        EnTriePluralRegularInflections = nts.RegisterNonterminal("<en-trie-plural-regular-inflections>", BasicNonterminals.PassProductionNumber);
        EnTriePluralAppendS = nts.RegisterNonterminal("<en-trie-plural-append-s>", BasicNonterminals.PassProductionNumber);
        VerbConjugationInstructions = nts.RegisterNonterminal("<verb-conjugation-instructions>", BasicNonterminals.PassProductionNumber);
        ToHaveConjugation = nts.RegisterNonterminal("<to-have-conjugation>", BasicNonterminals.PassProductionNumber);
        ToHaveTabulation = nts.RegisterNonterminal("<to-have-tabulation>", BasicNonterminals.PassProductionNumber);
        ToHavePresent = nts.RegisterNonterminal("<to-have-present>", BasicNonterminals.PassProductionNumber);
        ToDoConjugation = nts.RegisterNonterminal("<to-do-conjugation>", BasicNonterminals.PassProductionNumber);
        ToDoTabulation = nts.RegisterNonterminal("<to-do-tabulation>", BasicNonterminals.PassProductionNumber);
        ToDoPresent = nts.RegisterNonterminal("<to-do-present>", BasicNonterminals.PassProductionNumber);
        RegularVerbConjugation = nts.RegisterNonterminal("<regular-verb-conjugation>", BasicNonterminals.PassProductionNumber);
        RegularVerbTabulation = nts.RegisterNonterminal("<regular-verb-tabulation>", BasicNonterminals.PassProductionNumber);
        RegularVerbPresent = nts.RegisterNonterminal("<regular-verb-present>", BasicNonterminals.PassProductionNumber);
        ToBeConjugation = nts.RegisterNonterminal("<to-be-conjugation>", BasicNonterminals.PassProductionNumber);
        ToBeTabulation = nts.RegisterNonterminal("<to-be-tabulation>", BasicNonterminals.PassProductionNumber);
        ToBePresent = nts.RegisterNonterminal("<to-be-present>", BasicNonterminals.PassProductionNumber);
        ToBePast = nts.RegisterNonterminal("<to-be-past>", BasicNonterminals.PassProductionNumber);
        ToBeAbleToConjugation = nts.RegisterNonterminal("<to-be-able-to-conjugation>", BasicNonterminals.PassProductionNumber);
        ToBeAbleToTabulation = nts.RegisterNonterminal("<to-be-able-to-tabulation>", BasicNonterminals.PassProductionNumber);
        ToBeAbleToAuxiliary = nts.RegisterNonterminal("<to-be-able-to-auxiliary>", BasicNonterminals.PassProductionNumber);
        ToBeAbleToAuxiliaryTabulation = nts.RegisterNonterminal("<to-be-able-to-auxiliary-tabulation>", BasicNonterminals.PassProductionNumber);
        ModalConjugation = nts.RegisterNonterminal("<modal-conjugation>", BasicNonterminals.PassProductionNumber);
        ModalTabulation = nts.RegisterNonterminal("<modal-tabulation>", BasicNonterminals.PassProductionNumber);
        ContractedToBeConjugation = nts.RegisterNonterminal("<contracted-to-be-conjugation>", BasicNonterminals.PassProductionNumber);
        ContractedToBeTabulation = nts.RegisterNonterminal("<contracted-to-be-tabulation>", BasicNonterminals.PassProductionNumber);
        ContractedToBePresent = nts.RegisterNonterminal("<contracted-to-be-present>", BasicNonterminals.PassProductionNumber);
        ContractedToBePast = nts.RegisterNonterminal("<contracted-to-be-past>", BasicNonterminals.PassProductionNumber);
        ContractedToBePastNegated = nts.RegisterNonterminal("<contracted-to-be-past-negated>", BasicNonterminals.PassProductionNumber);
        ContractedToHaveConjugation = nts.RegisterNonterminal("<contracted-to-have-conjugation>", BasicNonterminals.PassProductionNumber);
        ContractedToHaveTabulation = nts.RegisterNonterminal("<contracted-to-have-tabulation>", BasicNonterminals.PassProductionNumber);
        ContractedToHavePresent = nts.RegisterNonterminal("<contracted-to-have-present>", BasicNonterminals.PassProductionNumber);
        ArentConjugation = nts.RegisterNonterminal("<arent-conjugation>", BasicNonterminals.PassProductionNumber);
        ArentTabulation = nts.RegisterNonterminal("<arent-tabulation>", BasicNonterminals.PassProductionNumber);
        ArentPresent = nts.RegisterNonterminal("<arent-present>", BasicNonterminals.PassProductionNumber);
        ArentPast = nts.RegisterNonterminal("<arent-past>", BasicNonterminals.PassProductionNumber);
        ArentPerfect = nts.RegisterNonterminal("<arent-perfect>", BasicNonterminals.PassProductionNumber);
        InformalNegatedModalConjugation = nts.RegisterNonterminal("<informal-negated-modal-conjugation>", BasicNonterminals.PassProductionNumber);
        InformalNegatedModalTabulation = nts.RegisterNonterminal("<informal-negated-modal-tabulation>", BasicNonterminals.PassProductionNumber);
        InformalNegatedModalPresent = nts.RegisterNonterminal("<informal-negated-modal-present>", BasicNonterminals.PassProductionNumber);
        CantModalConjugation = nts.RegisterNonterminal("<cant-modal-conjugation>", BasicNonterminals.PassProductionNumber);
        CantModalTabulation = nts.RegisterNonterminal("<cant-modal-tabulation>", BasicNonterminals.PassProductionNumber);
        EnTrieModalContractedPresent = nts.RegisterNonterminal("<en-trie-modal-contracted-present>", BasicNonterminals.PassProductionNumber);
        EnTrieModalContractedPast = nts.RegisterNonterminal("<en-trie-modal-contracted-past>", BasicNonterminals.PassProductionNumber);
        EnTrieModalContractedFuture = nts.RegisterNonterminal("<en-trie-modal-contracted-future>", BasicNonterminals.PassProductionNumber);
        EnTriePresentParticiple = nts.RegisterNonterminal("<en-trie-present-participle>", BasicNonterminals.PassProductionNumber);
        EnTrieIrregularPresentParticiple = nts.RegisterNonterminal("<en-trie-irregular-present-participle>", BasicNonterminals.PassProductionNumber);
        EnTrieIrregularCompoundPresentParticiple = nts.RegisterNonterminal("<en-trie-irregular-compound-present-participle>", BasicNonterminals.PassProductionNumber);
        EnTrieRegularAPresentParticiple = nts.RegisterNonterminal("<en-trie-regular-a-present-participle>", BasicNonterminals.PassProductionNumber);
        EnTrieRegularBPresentParticiple = nts.RegisterNonterminal("<en-trie-regular-b-present-participle>", BasicNonterminals.PassProductionNumber);
        EnTrieRegularCPresentParticiple = nts.RegisterNonterminal("<en-trie-regular-c-present-participle>", BasicNonterminals.PassProductionNumber);
        EnTriePastParticiple = nts.RegisterNonterminal("<en-trie-past-participle>", BasicNonterminals.PassProductionNumber);
        EnTrieIrregularPastParticiple = nts.RegisterNonterminal("<en-trie-irregular-past-participle>", BasicNonterminals.PassProductionNumber);
        EnTriePresentVerbForm = nts.RegisterNonterminal("<en-trie-present-verb-form>", BasicNonterminals.PassProductionNumber);
        EnTrieIrregularThirdPersonPresent = nts.RegisterNonterminal("<en-trie-irregular-third-person-present>", BasicNonterminals.PassProductionNumber);
        EnTriePast = nts.RegisterNonterminal("<en-trie-past>", BasicNonterminals.PassProductionNumber);
        EnTrieIrregularPast = nts.RegisterNonterminal("<en-trie-irregular-past>", BasicNonterminals.PassProductionNumber);
        EnTrieIrregularCompoundPast = nts.RegisterNonterminal("<en-trie-irregular-compound-past>", BasicNonterminals.PassProductionNumber);
        EnTrieRegularAPast = nts.RegisterNonterminal("<en-trie-regular-a-past>", BasicNonterminals.PassProductionNumber);
        EnTrieRegularBPast = nts.RegisterNonterminal("<en-trie-regular-b-past>", BasicNonterminals.PassProductionNumber);
        EnTrieRegularCPast = nts.RegisterNonterminal("<en-trie-regular-c-past>", BasicNonterminals.PassProductionNumber);
        PasturiseParticiple = nts.RegisterNonterminal("<pasturise-participle>", BasicNonterminals.PassProductionNumber);
        EnTriePasturiseExceptions = nts.RegisterNonterminal("<en-trie-pasturise-exceptions>", BasicNonterminals.PassProductionNumber);
        EnTriePasturiseRegularY = nts.RegisterNonterminal("<en-trie-pasturise-regular-y>", BasicNonterminals.PassProductionNumber);
        EnTriePasturiseRegular = nts.RegisterNonterminal("<en-trie-pasturise-regular>", BasicNonterminals.PassProductionNumber);
        AdjectiveToPlural = nts.RegisterNonterminal("<adjective-to-plural>", BasicNonterminals.PassProductionNumber);
        AdjectiveToMasculineSingular = nts.RegisterNonterminal("<adjective-to-masculine-singular>", BasicNonterminals.PassProductionNumber);
        AdjectiveToFeminineSingular = nts.RegisterNonterminal("<adjective-to-feminine-singular>", BasicNonterminals.PassProductionNumber);
        AdjectiveToMasculinePlural = nts.RegisterNonterminal("<adjective-to-masculine-plural>", BasicNonterminals.PassProductionNumber);
        AdjectiveToFemininePlural = nts.RegisterNonterminal("<adjective-to-feminine-plural>", BasicNonterminals.PassProductionNumber);
        AdjectiveToComparative = nts.RegisterNonterminal("<adjective-to-comparative>", BasicNonterminals.PassProductionNumber);
        AdjectiveToSuperlative = nts.RegisterNonterminal("<adjective-to-superlative>", BasicNonterminals.PassProductionNumber);
        AdjectiveToQuiddity = nts.RegisterNonterminal("<adjective-to-quiddity>", BasicNonterminals.PassProductionNumber);
        GrammaticalCaseNames = nts.RegisterNonterminal("<grammatical-case-names>", BasicNonterminals.PassProductionNumber);
        NounDeclension = nts.RegisterNonterminal("<noun-declension>", BasicNonterminals.PassProductionNumber);
        EnNounDeclensionGroup = nts.RegisterNonterminal("<en-noun-declension-group>", BasicNonterminals.PassProductionNumber);
        EnNounDeclensionTables = nts.RegisterNonterminal("<en-noun-declension-tables>", BasicNonterminals.PassProductionNumber);
        EnNounDeclensionUninflected = nts.RegisterNonterminal("<en-noun-declension-uninflected>", BasicNonterminals.PassProductionNumber);
        ArticleDeclension = nts.RegisterNonterminal("<article-declension>", BasicNonterminals.PassProductionNumber);
        EnArticleDeclension = nts.RegisterNonterminal("<en-article-declension>", BasicNonterminals.PassProductionNumber);
    }

    private static int FailM(Wording wd, ref int x, ref object? xp) => 0;
}
