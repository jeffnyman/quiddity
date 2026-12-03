// Ported from Inform 7, assertions module: the registration of its nonterminals.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// The nonterminals the assertions module defines, registered with the words module as
/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).
/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of
/// the sections defining them.
/// </summary>
public sealed partial class AssertionsNonterminals
{
    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>
    public CompilerModule? Module { get; set; }

    /// <summary><c>&lt;bootstrap-verb&gt;</c></summary>
    public Nonterminal BootstrapVerb { get; private set; } = null!;

    /// <summary><c>&lt;relation-names&gt;</c></summary>
    public Nonterminal RelationNames { get; private set; } = null!;

    /// <summary><c>&lt;no-primary-verb-diagnosis&gt;</c></summary>
    public Nonterminal NoPrimaryVerbDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;no-primary-verb-diagnosis-tail&gt;</c></summary>
    public Nonterminal NoPrimaryVerbDiagnosisTail { get; private set; } = null!;

    /// <summary><c>&lt;allow-of-x&gt;</c></summary>
    public Nonterminal AllowOfX { get; private set; } = null!;

    /// <summary><c>&lt;allow-of-y&gt;</c></summary>
    public Nonterminal AllowOfY { get; private set; } = null!;

    /// <summary><c>&lt;debugging-log-sentence-object&gt;</c></summary>
    public Nonterminal DebuggingLogSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;debugging-log-sentence-subject&gt;</c></summary>
    public Nonterminal DebuggingLogSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;debugging-log-request&gt;</c></summary>
    public Nonterminal DebuggingLogRequest { get; private set; } = null!;

    /// <summary><c>&lt;translation-target-language&gt;</c></summary>
    public Nonterminal TranslationTargetLanguage { get; private set; } = null!;

    /// <summary><c>&lt;translates-into-language-sentence-subject&gt;</c></summary>
    public Nonterminal TranslatesIntoLanguageSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;translation-target-unicode&gt;</c></summary>
    public Nonterminal TranslationTargetUnicode { get; private set; } = null!;

    /// <summary><c>&lt;translation-target-i6&gt;</c></summary>
    public Nonterminal TranslationTargetI6 { get; private set; } = null!;

    /// <summary><c>&lt;defined-by-inter-sentence-object&gt;</c></summary>
    public Nonterminal DefinedByInterSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;accessible-to-inter-sentence-object&gt;</c></summary>
    public Nonterminal AccessibleToInterSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;translates-into-i6-sentence-subject&gt;</c></summary>
    public Nonterminal TranslatesIntoI6SentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;translates-into-i6-sentence-object&gt;</c></summary>
    public Nonterminal TranslatesIntoI6SentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;extra-response&gt;</c></summary>
    public Nonterminal ExtraResponse { get; private set; } = null!;

    /// <summary><c>&lt;use-translates-as-sentence-subject&gt;</c></summary>
    public Nonterminal UseTranslatesAsSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;use-translates-as-sentence-object&gt;</c></summary>
    public Nonterminal UseTranslatesAsSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;use-translates-as-configuration&gt;</c></summary>
    public Nonterminal UseTranslatesAsConfiguration { get; private set; } = null!;

    /// <summary><c>&lt;test-sentence-subject&gt;</c></summary>
    public Nonterminal TestSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;internal-test-case-name&gt;</c></summary>
    public Nonterminal InternalTestCaseName { get; private set; } = null!;

    /// <summary><c>&lt;test-sentence-object&gt;</c></summary>
    public Nonterminal TestSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;test-case-circumstance-list&gt;</c></summary>
    public Nonterminal TestCaseCircumstanceList { get; private set; } = null!;

    /// <summary><c>&lt;test-case-circumstance&gt;</c></summary>
    public Nonterminal TestCaseCircumstance { get; private set; } = null!;

    /// <summary><c>&lt;listed-in-sentence-object&gt;</c></summary>
    public Nonterminal ListedInSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;nounphrase-rule-list&gt;</c></summary>
    public Nonterminal NounphraseRuleList { get; private set; } = null!;

    /// <summary><c>&lt;np-rule-tail&gt;</c></summary>
    public Nonterminal NpRuleTail { get; private set; } = null!;

    /// <summary><c>&lt;nounphrase-rule&gt;</c></summary>
    public Nonterminal NounphraseRule { get; private set; } = null!;

    /// <summary><c>&lt;substitutes-for-sentence-object&gt;</c></summary>
    public Nonterminal SubstitutesForSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;substitutes-for-sentence-subject&gt;</c></summary>
    public Nonterminal SubstitutesForSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;substitutes-for-sentence-object-inner&gt;</c></summary>
    public Nonterminal SubstitutesForSentenceObjectInner { get; private set; } = null!;

    /// <summary><c>&lt;does-nothing-sentence-object&gt;</c></summary>
    public Nonterminal DoesNothingSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;does-nothing-sentence-subject&gt;</c></summary>
    public Nonterminal DoesNothingSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;listed-in-sentence-subject&gt;</c></summary>
    public Nonterminal ListedInSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;listed-in-sentence-object-inner&gt;</c></summary>
    public Nonterminal ListedInSentenceObjectInner { get; private set; } = null!;

    /// <summary><c>&lt;destination-rulebook&gt;</c></summary>
    public Nonterminal DestinationRulebook { get; private set; } = null!;

    /// <summary><c>&lt;specifies-sentence-subject&gt;</c></summary>
    public Nonterminal SpecifiesSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;lp-group-list&gt;</c></summary>
    public Nonterminal LpGroupList { get; private set; } = null!;

    /// <summary><c>&lt;lp-group-tail&gt;</c></summary>
    public Nonterminal LpGroupTail { get; private set; } = null!;

    /// <summary><c>&lt;lp-group&gt;</c></summary>
    public Nonterminal LpGroup { get; private set; } = null!;

    /// <summary><c>&lt;specifies-sentence-object&gt;</c></summary>
    public Nonterminal SpecifiesSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;kind-specified-with-base&gt;</c></summary>
    public Nonterminal KindSpecifiedWithBase { get; private set; } = null!;

    /// <summary><c>&lt;number-base&gt;</c></summary>
    public Nonterminal NumberBase { get; private set; } = null!;

    /// <summary><c>&lt;lp-specification-tail&gt;</c></summary>
    public Nonterminal LpSpecificationTail { get; private set; } = null!;

    /// <summary><c>&lt;scaling-instruction&gt;</c></summary>
    public Nonterminal ScalingInstruction { get; private set; } = null!;

    /// <summary><c>&lt;scaling-amount&gt;</c></summary>
    public Nonterminal ScalingAmount { get; private set; } = null!;

    /// <summary><c>&lt;lp-part-list&gt;</c></summary>
    public Nonterminal LpPartList { get; private set; } = null!;

    /// <summary><c>&lt;lp-part&gt;</c></summary>
    public Nonterminal LpPart { get; private set; } = null!;

    /// <summary><c>&lt;lp-part-option-list&gt;</c></summary>
    public Nonterminal LpPartOptionList { get; private set; } = null!;

    /// <summary><c>&lt;lp-part-option-tail&gt;</c></summary>
    public Nonterminal LpPartOptionTail { get; private set; } = null!;

    /// <summary><c>&lt;lp-part-option&gt;</c></summary>
    public Nonterminal LpPartOption { get; private set; } = null!;

    /// <summary><c>&lt;new-relation-sentence-subject&gt;</c></summary>
    public Nonterminal NewRelationSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;new-relation-sentence-object&gt;</c></summary>
    public Nonterminal NewRelationSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;relates-sentence-left-object&gt;</c></summary>
    public Nonterminal RelatesSentenceLeftObject { get; private set; } = null!;

    /// <summary><c>&lt;relates-sentence-right-object&gt;</c></summary>
    public Nonterminal RelatesSentenceRightObject { get; private set; } = null!;

    /// <summary><c>&lt;relation-term-right-named&gt;</c></summary>
    public Nonterminal RelationTermRightNamed { get; private set; } = null!;

    /// <summary><c>&lt;relation-term-right&gt;</c></summary>
    public Nonterminal RelationTermRight { get; private set; } = null!;

    /// <summary><c>&lt;relation-term-basic&gt;</c></summary>
    public Nonterminal RelationTermBasic { get; private set; } = null!;

    /// <summary><c>&lt;relation-storage-construction&gt;</c></summary>
    public Nonterminal RelationStorageConstruction { get; private set; } = null!;

    /// <summary><c>&lt;relation-name-formal&gt;</c></summary>
    public Nonterminal RelationNameFormal { get; private set; } = null!;

    /// <summary><c>&lt;new-verb-sentence-object&gt;</c></summary>
    public Nonterminal NewVerbSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;new-verb-sentence-object-unarticled&gt;</c></summary>
    public Nonterminal NewVerbSentenceObjectUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;verb-means-sentence-subject&gt;</c></summary>
    public Nonterminal VerbMeansSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;verb-means-sentence-subject-unarticled&gt;</c></summary>
    public Nonterminal VerbMeansSentenceSubjectUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;verb-implies-sentence-subject&gt;</c></summary>
    public Nonterminal VerbImpliesSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;infinitive-declaration&gt;</c></summary>
    public Nonterminal InfinitiveDeclaration { get; private set; } = null!;

    /// <summary><c>&lt;infinitive-usage&gt;</c></summary>
    public Nonterminal InfinitiveUsage { get; private set; } = null!;

    /// <summary><c>&lt;verb-definition&gt;</c></summary>
    public Nonterminal VerbDefinition { get; private set; } = null!;

    /// <summary><c>&lt;conjugation&gt;</c></summary>
    public Nonterminal Conjugation { get; private set; } = null!;

    /// <summary><c>&lt;participle-like&gt;</c></summary>
    public Nonterminal ParticipleLike { get; private set; } = null!;

    /// <summary><c>&lt;inform6-inclusion-location&gt;</c></summary>
    public Nonterminal Inform6InclusionLocation { get; private set; } = null!;

    /// <summary><c>&lt;inclusion-side&gt;</c></summary>
    public Nonterminal InclusionSide { get; private set; } = null!;

    /// <summary><c>&lt;licence-sentence-subject&gt;</c></summary>
    public Nonterminal LicenceSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;licence-detail&gt;</c></summary>
    public Nonterminal LicenceDetail { get; private set; } = null!;

    /// <summary><c>&lt;licence-sentence-object&gt;</c></summary>
    public Nonterminal LicenceSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;assertion-np-as-value&gt;</c></summary>
    public Nonterminal AssertionNpAsValue { get; private set; } = null!;

    /// <summary><c>&lt;grammatical-gender-marker&gt;</c></summary>
    public Nonterminal GrammaticalGenderMarker { get; private set; } = null!;

    /// <summary><c>&lt;grammatical-gender-abbreviation&gt;</c></summary>
    public Nonterminal GrammaticalGenderAbbreviation { get; private set; } = null!;

    /// <summary><c>&lt;creation-problem-diagnosis&gt;</c></summary>
    public Nonterminal CreationProblemDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;backticked-material&gt;</c></summary>
    public Nonterminal BacktickedMaterial { get; private set; } = null!;

    /// <summary><c>&lt;text-ending-with-a-calling&gt;</c></summary>
    public Nonterminal TextEndingWithACalling { get; private set; } = null!;

    /// <summary><c>&lt;text-including-a-calling&gt;</c></summary>
    public Nonterminal TextIncludingACalling { get; private set; } = null!;

    /// <summary><c>&lt;unsuitable-name&gt;</c></summary>
    public Nonterminal UnsuitableName { get; private set; } = null!;

    /// <summary><c>&lt;unsuitable-name-for-locals&gt;</c></summary>
    public Nonterminal UnsuitableNameForLocals { get; private set; } = null!;

    /// <summary><c>&lt;unfortunate-name&gt;</c></summary>
    public Nonterminal UnfortunateName { get; private set; } = null!;

    /// <summary><c>&lt;something-loose-diagnosis&gt;</c></summary>
    public Nonterminal SomethingLooseDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;inline-phrase-definition&gt;</c></summary>
    public Nonterminal InlinePhraseDefinition { get; private set; } = null!;

    /// <summary><c>&lt;definition-preamble&gt;</c></summary>
    public Nonterminal DefinitionPreamble { get; private set; } = null!;

    /// <summary><c>&lt;definition-header&gt;</c></summary>
    public Nonterminal DefinitionHeader { get; private set; } = null!;

    /// <summary><c>&lt;adjective-definition&gt;</c></summary>
    public Nonterminal AdjectiveDefinition { get; private set; } = null!;

    /// <summary><c>&lt;adjective-domain&gt;</c></summary>
    public Nonterminal AdjectiveDomain { get; private set; } = null!;

    /// <summary><c>&lt;adjective-wording&gt;</c></summary>
    public Nonterminal AdjectiveWording { get; private set; } = null!;

    /// <summary><c>&lt;to-phrase-preamble&gt;</c></summary>
    public Nonterminal ToPhrasePreamble { get; private set; } = null!;

    /// <summary><c>&lt;now-phrase-preamble&gt;</c></summary>
    public Nonterminal NowPhrasePreamble { get; private set; } = null!;

    /// <summary><c>&lt;begin-phrase-preamble&gt;</c></summary>
    public Nonterminal BeginPhrasePreamble { get; private set; } = null!;

    /// <summary><c>&lt;to-return-data&gt;</c></summary>
    public Nonterminal ToReturnData { get; private set; } = null!;

    /// <summary><c>&lt;return-kind&gt;</c></summary>
    public Nonterminal ReturnKind { get; private set; } = null!;

    /// <summary><c>&lt;phrase-preamble&gt;</c></summary>
    public Nonterminal PhrasePreamble { get; private set; } = null!;

    /// <summary><c>&lt;to-preamble&gt;</c></summary>
    public Nonterminal ToPreamble { get; private set; } = null!;

    /// <summary><c>&lt;say-preamble&gt;</c></summary>
    public Nonterminal SayPreamble { get; private set; } = null!;

    /// <summary><c>&lt;phrase-vetting&gt;</c></summary>
    public Nonterminal PhraseVetting { get; private set; } = null!;

    /// <summary><c>&lt;phrase-definition-word-or-token&gt;</c></summary>
    public Nonterminal PhraseDefinitionWordOrToken { get; private set; } = null!;

    /// <summary><c>&lt;phrase-token-declaration&gt;</c></summary>
    public Nonterminal PhraseTokenDeclaration { get; private set; } = null!;

    /// <summary><c>&lt;s-kind-as-name-token&gt;</c></summary>
    public Nonterminal SKindAsNameToken { get; private set; } = null!;

    /// <summary><c>&lt;phrase-option&gt;</c></summary>
    public Nonterminal PhraseOption { get; private set; } = null!;

    /// <summary><c>&lt;phrase-option-decl-list&gt;</c></summary>
    public Nonterminal PhraseOptionDeclList { get; private set; } = null!;

    /// <summary><c>&lt;phrase-option-decl-tail&gt;</c></summary>
    public Nonterminal PhraseOptionDeclTail { get; private set; } = null!;

    /// <summary><c>&lt;phrase-option-decl-setting-entry&gt;</c></summary>
    public Nonterminal PhraseOptionDeclSettingEntry { get; private set; } = null!;

    /// <summary><c>&lt;phrase-option-list&gt;</c></summary>
    public Nonterminal PhraseOptionList { get; private set; } = null!;

    /// <summary><c>&lt;phrase-option-tail&gt;</c></summary>
    public Nonterminal PhraseOptionTail { get; private set; } = null!;

    /// <summary><c>&lt;phrase-option-setting-entry&gt;</c></summary>
    public Nonterminal PhraseOptionSettingEntry { get; private set; } = null!;

    /// <summary><c>&lt;rule-preamble&gt;</c></summary>
    public Nonterminal RulePreamble { get; private set; } = null!;

    /// <summary><c>&lt;rule-preamble-fine&gt;</c></summary>
    public Nonterminal RulePreambleFine { get; private set; } = null!;

    /// <summary><c>&lt;rule-preamble-finer&gt;</c></summary>
    public Nonterminal RulePreambleFiner { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-stem-embellished&gt;</c></summary>
    public Nonterminal RulebookStemEmbellished { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-bud&gt;</c></summary>
    public Nonterminal RulebookBud { get; private set; } = null!;

    /// <summary><c>&lt;unrecognised-rule-stem-diagnosis&gt;</c></summary>
    public Nonterminal UnrecognisedRuleStemDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;parametric-problem-diagnosis&gt;</c></summary>
    public Nonterminal ParametricProblemDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;action-problem-diagnosis&gt;</c></summary>
    public Nonterminal ActionProblemDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;action-when-diagnosis&gt;</c></summary>
    public Nonterminal ActionWhenDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;anl-diagnosis&gt;</c></summary>
    public Nonterminal AnlDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;anl-inner-diagnosis&gt;</c></summary>
    public Nonterminal AnlInnerDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;anl-tail-diagnosis&gt;</c></summary>
    public Nonterminal AnlTailDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;anl-entry-diagnosis&gt;</c></summary>
    public Nonterminal AnlEntryDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;run-time-context&gt;</c></summary>
    public Nonterminal RunTimeContext { get; private set; } = null!;

    /// <summary><c>&lt;activity-list-unnegated&gt;</c></summary>
    public Nonterminal ActivityListUnnegated { get; private set; } = null!;

    /// <summary><c>&lt;activity-tail&gt;</c></summary>
    public Nonterminal ActivityTail { get; private set; } = null!;

    /// <summary><c>&lt;activity-list-entry&gt;</c></summary>
    public Nonterminal ActivityListEntry { get; private set; } = null!;

    /// <summary><c>&lt;activity-operand&gt;</c></summary>
    public Nonterminal ActivityOperand { get; private set; } = null!;

    /// <summary><c>&lt;if-parsing-al-conditions&gt;</c></summary>
    public Nonterminal IfParsingAlConditions { get; private set; } = null!;

    /// <summary><c>&lt;named-rulebook-outcome&gt;</c></summary>
    public Nonterminal NamedRulebookOutcome { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-property&gt;</c></summary>
    public Nonterminal RulebookProperty { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-default-outcome&gt;</c></summary>
    public Nonterminal RulebookDefaultOutcome { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-outcome-list&gt;</c></summary>
    public Nonterminal RulebookOutcomeList { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-outcome-tail&gt;</c></summary>
    public Nonterminal RulebookOutcomeTail { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-outcome-setting-entry&gt;</c></summary>
    public Nonterminal RulebookOutcomeSettingEntry { get; private set; } = null!;

    /// <summary><c>&lt;form-of-named-rule-outcome&gt;</c></summary>
    public Nonterminal FormOfNamedRuleOutcome { get; private set; } = null!;

    /// <summary><c>&lt;rule-outcome&gt;</c></summary>
    public Nonterminal RuleOutcome { get; private set; } = null!;

    /// <summary><c>&lt;table-column-heading&gt;</c></summary>
    public Nonterminal TableColumnHeading { get; private set; } = null!;

    /// <summary><c>&lt;table-column-heading-bare&gt;</c></summary>
    public Nonterminal TableColumnHeadingBare { get; private set; } = null!;

    /// <summary><c>&lt;table-column-name-construction&gt;</c></summary>
    public Nonterminal TableColumnNameConstruction { get; private set; } = null!;

    /// <summary><c>&lt;table-header&gt;</c></summary>
    public Nonterminal TableHeader { get; private set; } = null!;

    /// <summary><c>&lt;table-new-name&gt;</c></summary>
    public Nonterminal TableNewName { get; private set; } = null!;

    /// <summary><c>&lt;table-names-construction&gt;</c></summary>
    public Nonterminal TableNamesConstruction { get; private set; } = null!;

    /// <summary><c>&lt;table-footer&gt;</c></summary>
    public Nonterminal TableFooter { get; private set; } = null!;

    /// <summary><c>&lt;table-cell&gt;</c></summary>
    public Nonterminal TableCell { get; private set; } = null!;

    /// <summary><c>&lt;table-cell-blank&gt;</c></summary>
    public Nonterminal TableCellBlank { get; private set; } = null!;

    /// <summary><c>&lt;table-cell-value&gt;</c></summary>
    public Nonterminal TableCellValue { get; private set; } = null!;

    /// <summary><c>&lt;list-of-double-quotes&gt;</c></summary>
    public Nonterminal ListOfDoubleQuotes { get; private set; } = null!;

    /// <summary><c>&lt;equation-name&gt;</c></summary>
    public Nonterminal EquationName { get; private set; } = null!;

    /// <summary><c>&lt;text-ending-in-comma&gt;</c></summary>
    public Nonterminal TextEndingInComma { get; private set; } = null!;

    /// <summary><c>&lt;equation-names-construction&gt;</c></summary>
    public Nonterminal EquationNamesConstruction { get; private set; } = null!;

    /// <summary><c>&lt;equation-where&gt;</c></summary>
    public Nonterminal EquationWhere { get; private set; } = null!;

    /// <summary><c>&lt;equation-where-list&gt;</c></summary>
    public Nonterminal EquationWhereList { get; private set; } = null!;

    /// <summary><c>&lt;equation-where-tail&gt;</c></summary>
    public Nonterminal EquationWhereTail { get; private set; } = null!;

    /// <summary><c>&lt;equation-where-setting-entry&gt;</c></summary>
    public Nonterminal EquationWhereSettingEntry { get; private set; } = null!;

    /// <summary><c>&lt;equation-where-setting&gt;</c></summary>
    public Nonterminal EquationWhereSetting { get; private set; } = null!;

    /// <summary><c>&lt;equation-symbol&gt;</c></summary>
    public Nonterminal EquationSymbol { get; private set; } = null!;

    /// <summary><c>&lt;valid-equation-symbol&gt;</c></summary>
    public Nonterminal ValidEquationSymbol { get; private set; } = null!;

    /// <summary><c>&lt;use-inter-pipeline&gt;</c></summary>
    public Nonterminal UseInterPipeline { get; private set; } = null!;

    /// <summary><c>&lt;use-index-language&gt;</c></summary>
    public Nonterminal UseIndexLanguage { get; private set; } = null!;

    /// <summary><c>&lt;use-memory-setting&gt;</c></summary>
    public Nonterminal UseMemorySetting { get; private set; } = null!;

    /// <summary><c>&lt;use-setting&gt;</c></summary>
    public Nonterminal UseSetting { get; private set; } = null!;

    /// <summary><c>&lt;rule-name-formal&gt;</c></summary>
    public Nonterminal RuleNameFormal { get; private set; } = null!;

    /// <summary><c>&lt;rule-name&gt;</c></summary>
    public Nonterminal RuleName { get; private set; } = null!;

    /// <summary><c>&lt;new-rulebook-name&gt;</c></summary>
    public Nonterminal NewRulebookName { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-name-construction&gt;</c></summary>
    public Nonterminal RulebookNameConstruction { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-name&gt;</c></summary>
    public Nonterminal RulebookName { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-stem&gt;</c></summary>
    public Nonterminal RulebookStem { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-stem-inner&gt;</c></summary>
    public Nonterminal RulebookStemInner { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-stem-inner-unarticled&gt;</c></summary>
    public Nonterminal RulebookStemInnerUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-stem-name&gt;</c></summary>
    public Nonterminal RulebookStemName { get; private set; } = null!;

    /// <summary><c>&lt;notable-rulebooks&gt;</c></summary>
    public Nonterminal NotableRulebooks { get; private set; } = null!;

    /// <summary><c>&lt;activity-sentence-subject&gt;</c></summary>
    public Nonterminal ActivitySentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;activity-note&gt;</c></summary>
    public Nonterminal ActivityNote { get; private set; } = null!;

    /// <summary><c>&lt;activity-new-name&gt;</c></summary>
    public Nonterminal ActivityNewName { get; private set; } = null!;

    /// <summary><c>&lt;activity-name-construction&gt;</c></summary>
    public Nonterminal ActivityNameConstruction { get; private set; } = null!;

    /// <summary><c>&lt;activity-rulebook-construction&gt;</c></summary>
    public Nonterminal ActivityRulebookConstruction { get; private set; } = null!;

    /// <summary><c>&lt;activity-name&gt;</c></summary>
    public Nonterminal ActivityName { get; private set; } = null!;

    /// <summary><c>&lt;prohibited-property-owners&gt;</c></summary>
    public Nonterminal ProhibitedPropertyOwners { get; private set; } = null!;

    /// <summary><c>&lt;action-name-formal&gt;</c></summary>
    public Nonterminal ActionNameFormal { get; private set; } = null!;

    /// <summary><c>&lt;activity-name-formal&gt;</c></summary>
    public Nonterminal ActivityNameFormal { get; private set; } = null!;

    /// <summary><c>&lt;rulebook-name-formal&gt;</c></summary>
    public Nonterminal RulebookNameFormal { get; private set; } = null!;

    /// <summary><c>&lt;has-properties-called-sentence-object&gt;</c></summary>
    public Nonterminal HasPropertiesCalledSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;has-property-name-tail&gt;</c></summary>
    public Nonterminal HasPropertyNameTail { get; private set; } = null!;

    /// <summary><c>&lt;has-property-name&gt;</c></summary>
    public Nonterminal HasPropertyName { get; private set; } = null!;

    /// <summary><c>&lt;verify-expanded-text-substitution&gt;</c></summary>
    public Nonterminal VerifyExpandedTextSubstitution { get; private set; } = null!;

    /// <summary><c>&lt;plural-sentence-subject&gt;</c></summary>
    public Nonterminal PluralSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;defined-by-sentence-object&gt;</c></summary>
    public Nonterminal DefinedBySentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;defined-by-sentence-object-inner&gt;</c></summary>
    public Nonterminal DefinedBySentenceObjectInner { get; private set; } = null!;

    /// <summary><c>&lt;defined-by-sentence-subject&gt;</c></summary>
    public Nonterminal DefinedBySentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;unfortunate-table-column-property&gt;</c></summary>
    public Nonterminal UnfortunateTableColumnProperty { get; private set; } = null!;

    /// <summary><c>&lt;bare-activity-sentence-object&gt;</c></summary>
    public Nonterminal BareActivitySentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;either-sentence-object&gt;</c></summary>
    public Nonterminal EitherSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;forbidden-property-owners&gt;</c></summary>
    public Nonterminal ForbiddenPropertyOwners { get; private set; } = null!;

    /// <summary><c>&lt;can-be-sentence-object&gt;</c></summary>
    public Nonterminal CanBeSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;condition-name&gt;</c></summary>
    public Nonterminal ConditionName { get; private set; } = null!;

    /// <summary><c>&lt;condition-name-inner&gt;</c></summary>
    public Nonterminal ConditionNameInner { get; private set; } = null!;

    /// <summary><c>&lt;condition-name-innermost&gt;</c></summary>
    public Nonterminal ConditionNameInnermost { get; private set; } = null!;

    /// <summary><c>&lt;new-adjective-sentence-object&gt;</c></summary>
    public Nonterminal NewAdjectiveSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;new-adjective-sentence-object-unarticled&gt;</c></summary>
    public Nonterminal NewAdjectiveSentenceObjectUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;adjective-definition-subject&gt;</c></summary>
    public Nonterminal AdjectiveDefinitionSubject { get; private set; } = null!;

    /// <summary><c>&lt;inform6-routine-adjective-definition&gt;</c></summary>
    public Nonterminal Inform6RoutineAdjectiveDefinition { get; private set; } = null!;

    /// <summary><c>&lt;inform6-condition-adjective-definition&gt;</c></summary>
    public Nonterminal Inform6ConditionAdjectiveDefinition { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        BootstrapVerb = nts.RegisterNonterminal("<bootstrap-verb>", BootstrapVerbC);
        RelationNames = nts.RegisterNonterminal("<relation-names>", RelationNamesC);
        NoPrimaryVerbDiagnosis = nts.RegisterNonterminal("<no-primary-verb-diagnosis>", NoPrimaryVerbDiagnosisC);
        NoPrimaryVerbDiagnosisTail = nts.RegisterNonterminal("<no-primary-verb-diagnosis-tail>", NoPrimaryVerbDiagnosisTailC);
        AllowOfX = nts.RegisterNonterminal("<allow-of-x>", AllowOfXC);
        AllowOfY = nts.RegisterNonterminal("<allow-of-y>", AllowOfYC);
        DebuggingLogSentenceObject = nts.RegisterNonterminal("<debugging-log-sentence-object>", DebuggingLogSentenceObjectC);
        DebuggingLogSentenceSubject = nts.RegisterNonterminal("<debugging-log-sentence-subject>", DebuggingLogSentenceSubjectC);
        DebuggingLogRequest = nts.RegisterNonterminal("<debugging-log-request>", DebuggingLogRequestC);
        TranslationTargetLanguage = nts.RegisterNonterminal("<translation-target-language>", TranslationTargetLanguageC);
        TranslatesIntoLanguageSentenceSubject = nts.RegisterNonterminal("<translates-into-language-sentence-subject>", TranslatesIntoLanguageSentenceSubjectC);
        TranslationTargetUnicode = nts.RegisterNonterminal("<translation-target-unicode>", TranslationTargetUnicodeC);
        TranslationTargetI6 = nts.RegisterNonterminal("<translation-target-i6>", TranslationTargetI6C);
        DefinedByInterSentenceObject = nts.RegisterNonterminal("<defined-by-inter-sentence-object>", DefinedByInterSentenceObjectC);
        AccessibleToInterSentenceObject = nts.RegisterNonterminal("<accessible-to-inter-sentence-object>", AccessibleToInterSentenceObjectC);
        TranslatesIntoI6SentenceSubject = nts.RegisterNonterminal("<translates-into-i6-sentence-subject>", TranslatesIntoI6SentenceSubjectC);
        TranslatesIntoI6SentenceObject = nts.RegisterNonterminal("<translates-into-i6-sentence-object>", TranslatesIntoI6SentenceObjectC);
        ExtraResponse = nts.RegisterNonterminal("<extra-response>", ExtraResponseC);
        UseTranslatesAsSentenceSubject = nts.RegisterNonterminal("<use-translates-as-sentence-subject>", UseTranslatesAsSentenceSubjectC);
        UseTranslatesAsSentenceObject = nts.RegisterNonterminal("<use-translates-as-sentence-object>", UseTranslatesAsSentenceObjectC);
        UseTranslatesAsConfiguration = nts.RegisterNonterminal("<use-translates-as-configuration>", UseTranslatesAsConfigurationC);
        TestSentenceSubject = nts.RegisterNonterminal("<test-sentence-subject>", TestSentenceSubjectC);
        InternalTestCaseName = nts.InternalNonterminal("<internal-test-case-name>", InternalTestCaseNameR, 1, Inf);
        TestSentenceObject = nts.RegisterNonterminal("<test-sentence-object>", TestSentenceObjectC);
        TestCaseCircumstanceList = nts.RegisterNonterminal("<test-case-circumstance-list>", TestCaseCircumstanceListC);
        TestCaseCircumstance = nts.RegisterNonterminal("<test-case-circumstance>", TestCaseCircumstanceC);
        ListedInSentenceObject = nts.RegisterNonterminal("<listed-in-sentence-object>", ListedInSentenceObjectC);
        NounphraseRuleList = nts.RegisterNonterminal("<nounphrase-rule-list>", NounphraseRuleListC);
        NpRuleTail = nts.RegisterNonterminal("<np-rule-tail>", NpRuleTailC);
        NounphraseRule = nts.RegisterNonterminal("<nounphrase-rule>", NounphraseRuleC);
        SubstitutesForSentenceObject = nts.RegisterNonterminal("<substitutes-for-sentence-object>", SubstitutesForSentenceObjectC);
        SubstitutesForSentenceSubject = nts.RegisterNonterminal("<substitutes-for-sentence-subject>", SubstitutesForSentenceSubjectC);
        SubstitutesForSentenceObjectInner = nts.RegisterNonterminal("<substitutes-for-sentence-object-inner>", SubstitutesForSentenceObjectInnerC);
        DoesNothingSentenceObject = nts.RegisterNonterminal("<does-nothing-sentence-object>", DoesNothingSentenceObjectC);
        DoesNothingSentenceSubject = nts.RegisterNonterminal("<does-nothing-sentence-subject>", DoesNothingSentenceSubjectC);
        ListedInSentenceSubject = nts.RegisterNonterminal("<listed-in-sentence-subject>", ListedInSentenceSubjectC);
        ListedInSentenceObjectInner = nts.RegisterNonterminal("<listed-in-sentence-object-inner>", ListedInSentenceObjectInnerC);
        DestinationRulebook = nts.RegisterNonterminal("<destination-rulebook>", DestinationRulebookC);
        SpecifiesSentenceSubject = nts.RegisterNonterminal("<specifies-sentence-subject>", SpecifiesSentenceSubjectC);
        LpGroupList = nts.RegisterNonterminal("<lp-group-list>", LpGroupListC);
        LpGroupTail = nts.RegisterNonterminal("<lp-group-tail>", LpGroupTailC);
        LpGroup = nts.RegisterNonterminal("<lp-group>", LpGroupC);
        SpecifiesSentenceObject = nts.RegisterNonterminal("<specifies-sentence-object>", SpecifiesSentenceObjectC);
        KindSpecifiedWithBase = nts.RegisterNonterminal("<kind-specified-with-base>", KindSpecifiedWithBaseC);
        NumberBase = nts.RegisterNonterminal("<number-base>", NumberBaseC);
        LpSpecificationTail = nts.RegisterNonterminal("<lp-specification-tail>", LpSpecificationTailC);
        ScalingInstruction = nts.RegisterNonterminal("<scaling-instruction>", ScalingInstructionC);
        ScalingAmount = nts.RegisterNonterminal("<scaling-amount>", ScalingAmountC);
        LpPartList = nts.RegisterNonterminal("<lp-part-list>", LpPartListC);
        LpPart = nts.RegisterNonterminal("<lp-part>", LpPartC);
        LpPartOptionList = nts.RegisterNonterminal("<lp-part-option-list>", LpPartOptionListC);
        LpPartOptionTail = nts.RegisterNonterminal("<lp-part-option-tail>", LpPartOptionTailC);
        LpPartOption = nts.RegisterNonterminal("<lp-part-option>", LpPartOptionC);
        NewRelationSentenceSubject = nts.RegisterNonterminal("<new-relation-sentence-subject>", NewRelationSentenceSubjectC);
        NewRelationSentenceObject = nts.RegisterNonterminal("<new-relation-sentence-object>", NewRelationSentenceObjectC);
        RelatesSentenceLeftObject = nts.RegisterNonterminal("<relates-sentence-left-object>", RelatesSentenceLeftObjectC);
        RelatesSentenceRightObject = nts.RegisterNonterminal("<relates-sentence-right-object>", RelatesSentenceRightObjectC);
        RelationTermRightNamed = nts.RegisterNonterminal("<relation-term-right-named>", RelationTermRightNamedC);
        RelationTermRight = nts.RegisterNonterminal("<relation-term-right>", RelationTermRightC);
        RelationTermBasic = nts.RegisterNonterminal("<relation-term-basic>", RelationTermBasicC);
        RelationStorageConstruction = nts.RegisterNonterminal("<relation-storage-construction>", RelationStorageConstructionC);
        RelationNameFormal = nts.RegisterNonterminal("<relation-name-formal>", RelationNameFormalC);
        NewVerbSentenceObject = nts.RegisterNonterminal("<new-verb-sentence-object>", NewVerbSentenceObjectC);
        NewVerbSentenceObjectUnarticled = nts.RegisterNonterminal("<new-verb-sentence-object-unarticled>", NewVerbSentenceObjectUnarticledC);
        VerbMeansSentenceSubject = nts.RegisterNonterminal("<verb-means-sentence-subject>", VerbMeansSentenceSubjectC);
        VerbMeansSentenceSubjectUnarticled = nts.RegisterNonterminal("<verb-means-sentence-subject-unarticled>", VerbMeansSentenceSubjectUnarticledC);
        VerbImpliesSentenceSubject = nts.RegisterNonterminal("<verb-implies-sentence-subject>", VerbImpliesSentenceSubjectC);
        InfinitiveDeclaration = nts.RegisterNonterminal("<infinitive-declaration>", InfinitiveDeclarationC);
        InfinitiveUsage = nts.RegisterNonterminal("<infinitive-usage>", InfinitiveUsageC);
        VerbDefinition = nts.RegisterNonterminal("<verb-definition>", VerbDefinitionC);
        Conjugation = nts.RegisterNonterminal("<conjugation>", ConjugationC);
        ParticipleLike = nts.RegisterNonterminal("<participle-like>", ParticipleLikeC);
        Inform6InclusionLocation = nts.RegisterNonterminal("<inform6-inclusion-location>", Inform6InclusionLocationC);
        InclusionSide = nts.RegisterNonterminal("<inclusion-side>", InclusionSideC);
        LicenceSentenceSubject = nts.RegisterNonterminal("<licence-sentence-subject>", LicenceSentenceSubjectC);
        LicenceDetail = nts.RegisterNonterminal("<licence-detail>", LicenceDetailC);
        LicenceSentenceObject = nts.RegisterNonterminal("<licence-sentence-object>", LicenceSentenceObjectC);
        AssertionNpAsValue = nts.RegisterNonterminal("<assertion-np-as-value>", AssertionNpAsValueC);
        GrammaticalGenderMarker = nts.RegisterNonterminal("<grammatical-gender-marker>", GrammaticalGenderMarkerC);
        GrammaticalGenderAbbreviation = nts.RegisterNonterminal("<grammatical-gender-abbreviation>", GrammaticalGenderAbbreviationC);
        CreationProblemDiagnosis = nts.RegisterNonterminal("<creation-problem-diagnosis>", CreationProblemDiagnosisC);
        BacktickedMaterial = nts.InternalNonterminal("<backticked-material>", BacktickedMaterialR, 1, Inf);
        TextEndingWithACalling = nts.RegisterNonterminal("<text-ending-with-a-calling>", TextEndingWithACallingC);
        TextIncludingACalling = nts.RegisterNonterminal("<text-including-a-calling>", TextIncludingACallingC);
        UnsuitableName = nts.RegisterNonterminal("<unsuitable-name>", UnsuitableNameC);
        UnsuitableNameForLocals = nts.RegisterNonterminal("<unsuitable-name-for-locals>", UnsuitableNameForLocalsC);
        UnfortunateName = nts.RegisterNonterminal("<unfortunate-name>", UnfortunateNameC);
        SomethingLooseDiagnosis = nts.RegisterNonterminal("<something-loose-diagnosis>", SomethingLooseDiagnosisC);
        InlinePhraseDefinition = nts.RegisterNonterminal("<inline-phrase-definition>", InlinePhraseDefinitionC);
        DefinitionPreamble = nts.RegisterNonterminal("<definition-preamble>", DefinitionPreambleC);
        DefinitionHeader = nts.RegisterNonterminal("<definition-header>", DefinitionHeaderC);
        AdjectiveDefinition = nts.RegisterNonterminal("<adjective-definition>", AdjectiveDefinitionC);
        AdjectiveDomain = nts.RegisterNonterminal("<adjective-domain>", AdjectiveDomainC);
        AdjectiveWording = nts.RegisterNonterminal("<adjective-wording>", AdjectiveWordingC);
        ToPhrasePreamble = nts.RegisterNonterminal("<to-phrase-preamble>", ToPhrasePreambleC);
        NowPhrasePreamble = nts.RegisterNonterminal("<now-phrase-preamble>", NowPhrasePreambleC);
        BeginPhrasePreamble = nts.RegisterNonterminal("<begin-phrase-preamble>", BeginPhrasePreambleC);
        ToReturnData = nts.RegisterNonterminal("<to-return-data>", ToReturnDataC);
        ReturnKind = nts.RegisterNonterminal("<return-kind>", ReturnKindC);
        PhrasePreamble = nts.RegisterNonterminal("<phrase-preamble>", PhrasePreambleC);
        ToPreamble = nts.RegisterNonterminal("<to-preamble>", ToPreambleC);
        SayPreamble = nts.RegisterNonterminal("<say-preamble>", SayPreambleC);
        PhraseVetting = nts.RegisterNonterminal("<phrase-vetting>", PhraseVettingC);
        PhraseDefinitionWordOrToken = nts.RegisterNonterminal("<phrase-definition-word-or-token>", PhraseDefinitionWordOrTokenC);
        PhraseTokenDeclaration = nts.RegisterNonterminal("<phrase-token-declaration>", PhraseTokenDeclarationC);
        SKindAsNameToken = nts.InternalNonterminal("<s-kind-as-name-token>", SKindAsNameTokenR, 1, Inf);
        PhraseOption = nts.InternalNonterminal("<phrase-option>", PhraseOptionR, 1, Inf);
        PhraseOptionDeclList = nts.RegisterNonterminal("<phrase-option-decl-list>", PhraseOptionDeclListC);
        PhraseOptionDeclTail = nts.RegisterNonterminal("<phrase-option-decl-tail>", PhraseOptionDeclTailC);
        PhraseOptionDeclSettingEntry = nts.RegisterNonterminal("<phrase-option-decl-setting-entry>", PhraseOptionDeclSettingEntryC);
        PhraseOptionList = nts.RegisterNonterminal("<phrase-option-list>", PhraseOptionListC);
        PhraseOptionTail = nts.RegisterNonterminal("<phrase-option-tail>", PhraseOptionTailC);
        PhraseOptionSettingEntry = nts.RegisterNonterminal("<phrase-option-setting-entry>", PhraseOptionSettingEntryC);
        RulePreamble = nts.RegisterNonterminal("<rule-preamble>", RulePreambleC);
        RulePreambleFine = nts.RegisterNonterminal("<rule-preamble-fine>", RulePreambleFineC);
        RulePreambleFiner = nts.RegisterNonterminal("<rule-preamble-finer>", RulePreambleFinerC);
        RulebookStemEmbellished = nts.RegisterNonterminal("<rulebook-stem-embellished>", RulebookStemEmbellishedC);
        RulebookBud = nts.RegisterNonterminal("<rulebook-bud>", RulebookBudC);
        UnrecognisedRuleStemDiagnosis = nts.RegisterNonterminal("<unrecognised-rule-stem-diagnosis>", UnrecognisedRuleStemDiagnosisC);
        ParametricProblemDiagnosis = nts.RegisterNonterminal("<parametric-problem-diagnosis>", ParametricProblemDiagnosisC);
        ActionProblemDiagnosis = nts.RegisterNonterminal("<action-problem-diagnosis>", ActionProblemDiagnosisC);
        ActionWhenDiagnosis = nts.RegisterNonterminal("<action-when-diagnosis>", ActionWhenDiagnosisC);
        AnlDiagnosis = nts.RegisterNonterminal("<anl-diagnosis>", AnlDiagnosisC);
        AnlInnerDiagnosis = nts.RegisterNonterminal("<anl-inner-diagnosis>", AnlInnerDiagnosisC);
        AnlTailDiagnosis = nts.RegisterNonterminal("<anl-tail-diagnosis>", AnlTailDiagnosisC);
        AnlEntryDiagnosis = nts.RegisterNonterminal("<anl-entry-diagnosis>", AnlEntryDiagnosisC);
        RunTimeContext = nts.RegisterNonterminal("<run-time-context>", RunTimeContextC);
        ActivityListUnnegated = nts.RegisterNonterminal("<activity-list-unnegated>", ActivityListUnnegatedC);
        ActivityTail = nts.RegisterNonterminal("<activity-tail>", ActivityTailC);
        ActivityListEntry = nts.RegisterNonterminal("<activity-list-entry>", ActivityListEntryC);
        ActivityOperand = nts.RegisterNonterminal("<activity-operand>", ActivityOperandC);
        IfParsingAlConditions = nts.InternalNonterminal("<if-parsing-al-conditions>", IfParsingAlConditionsR, 0, 0);
        NamedRulebookOutcome = nts.InternalNonterminal("<named-rulebook-outcome>", NamedRulebookOutcomeR, 1, Inf);
        RulebookProperty = nts.RegisterNonterminal("<rulebook-property>", RulebookPropertyC);
        RulebookDefaultOutcome = nts.RegisterNonterminal("<rulebook-default-outcome>", RulebookDefaultOutcomeC);
        RulebookOutcomeList = nts.RegisterNonterminal("<rulebook-outcome-list>", RulebookOutcomeListC);
        RulebookOutcomeTail = nts.RegisterNonterminal("<rulebook-outcome-tail>", RulebookOutcomeTailC);
        RulebookOutcomeSettingEntry = nts.RegisterNonterminal("<rulebook-outcome-setting-entry>", RulebookOutcomeSettingEntryC);
        FormOfNamedRuleOutcome = nts.RegisterNonterminal("<form-of-named-rule-outcome>", FormOfNamedRuleOutcomeC);
        RuleOutcome = nts.RegisterNonterminal("<rule-outcome>", RuleOutcomeC);
        TableColumnHeading = nts.RegisterNonterminal("<table-column-heading>", TableColumnHeadingC);
        TableColumnHeadingBare = nts.RegisterNonterminal("<table-column-heading-bare>", TableColumnHeadingBareC);
        TableColumnNameConstruction = nts.RegisterNonterminal("<table-column-name-construction>", TableColumnNameConstructionC);
        TableHeader = nts.RegisterNonterminal("<table-header>", TableHeaderC);
        TableNewName = nts.RegisterNonterminal("<table-new-name>", TableNewNameC);
        TableNamesConstruction = nts.RegisterNonterminal("<table-names-construction>", TableNamesConstructionC);
        TableFooter = nts.RegisterNonterminal("<table-footer>", TableFooterC);
        TableCell = nts.RegisterNonterminal("<table-cell>", TableCellC);
        TableCellBlank = nts.RegisterNonterminal("<table-cell-blank>", TableCellBlankC);
        TableCellValue = nts.RegisterNonterminal("<table-cell-value>", TableCellValueC);
        ListOfDoubleQuotes = nts.RegisterNonterminal("<list-of-double-quotes>", ListOfDoubleQuotesC);
        EquationName = nts.RegisterNonterminal("<equation-name>", EquationNameC);
        TextEndingInComma = nts.RegisterNonterminal("<text-ending-in-comma>", TextEndingInCommaC);
        EquationNamesConstruction = nts.RegisterNonterminal("<equation-names-construction>", EquationNamesConstructionC);
        EquationWhere = nts.RegisterNonterminal("<equation-where>", EquationWhereC);
        EquationWhereList = nts.RegisterNonterminal("<equation-where-list>", EquationWhereListC);
        EquationWhereTail = nts.RegisterNonterminal("<equation-where-tail>", EquationWhereTailC);
        EquationWhereSettingEntry = nts.RegisterNonterminal("<equation-where-setting-entry>", EquationWhereSettingEntryC);
        EquationWhereSetting = nts.RegisterNonterminal("<equation-where-setting>", EquationWhereSettingC);
        EquationSymbol = nts.RegisterNonterminal("<equation-symbol>", EquationSymbolC);
        ValidEquationSymbol = nts.InternalNonterminal("<valid-equation-symbol>", ValidEquationSymbolR, 1, Inf);
        UseInterPipeline = nts.RegisterNonterminal("<use-inter-pipeline>", UseInterPipelineC);
        UseIndexLanguage = nts.RegisterNonterminal("<use-index-language>", UseIndexLanguageC);
        UseMemorySetting = nts.RegisterNonterminal("<use-memory-setting>", UseMemorySettingC);
        UseSetting = nts.RegisterNonterminal("<use-setting>", UseSettingC);
        RuleNameFormal = nts.RegisterNonterminal("<rule-name-formal>", RuleNameFormalC);
        RuleName = nts.InternalNonterminal("<rule-name>", RuleNameR, 1, Inf);
        NewRulebookName = nts.RegisterNonterminal("<new-rulebook-name>", NewRulebookNameC);
        RulebookNameConstruction = nts.RegisterNonterminal("<rulebook-name-construction>", RulebookNameConstructionC);
        RulebookName = nts.InternalNonterminal("<rulebook-name>", RulebookNameR, 1, Inf);
        RulebookStem = nts.InternalNonterminal("<rulebook-stem>", RulebookStemR, 1, Inf, voracious: true);
        RulebookStemInner = nts.RegisterNonterminal("<rulebook-stem-inner>", RulebookStemInnerC);
        RulebookStemInnerUnarticled = nts.RegisterNonterminal("<rulebook-stem-inner-unarticled>", RulebookStemInnerUnarticledC);
        RulebookStemName = nts.RegisterNonterminal("<rulebook-stem-name>", RulebookStemNameC);
        NotableRulebooks = nts.RegisterNonterminal("<notable-rulebooks>", NotableRulebooksC);
        ActivitySentenceSubject = nts.RegisterNonterminal("<activity-sentence-subject>", ActivitySentenceSubjectC);
        ActivityNote = nts.RegisterNonterminal("<activity-note>", ActivityNoteC);
        ActivityNewName = nts.RegisterNonterminal("<activity-new-name>", ActivityNewNameC);
        ActivityNameConstruction = nts.RegisterNonterminal("<activity-name-construction>", ActivityNameConstructionC);
        ActivityRulebookConstruction = nts.RegisterNonterminal("<activity-rulebook-construction>", ActivityRulebookConstructionC);
        ActivityName = nts.InternalNonterminal("<activity-name>", ActivityNameR, 1, Inf);
        ProhibitedPropertyOwners = nts.RegisterNonterminal("<prohibited-property-owners>", ProhibitedPropertyOwnersC);
        ActionNameFormal = nts.RegisterNonterminal("<action-name-formal>", ActionNameFormalC);
        ActivityNameFormal = nts.RegisterNonterminal("<activity-name-formal>", ActivityNameFormalC);
        RulebookNameFormal = nts.RegisterNonterminal("<rulebook-name-formal>", RulebookNameFormalC);
        HasPropertiesCalledSentenceObject = nts.RegisterNonterminal("<has-properties-called-sentence-object>", HasPropertiesCalledSentenceObjectC);
        HasPropertyNameTail = nts.RegisterNonterminal("<has-property-name-tail>", HasPropertyNameTailC);
        HasPropertyName = nts.RegisterNonterminal("<has-property-name>", HasPropertyNameC);
        VerifyExpandedTextSubstitution = nts.RegisterNonterminal("<verify-expanded-text-substitution>", VerifyExpandedTextSubstitutionC);
        PluralSentenceSubject = nts.RegisterNonterminal("<plural-sentence-subject>", PluralSentenceSubjectC);
        DefinedBySentenceObject = nts.RegisterNonterminal("<defined-by-sentence-object>", DefinedBySentenceObjectC);
        DefinedBySentenceObjectInner = nts.RegisterNonterminal("<defined-by-sentence-object-inner>", DefinedBySentenceObjectInnerC);
        DefinedBySentenceSubject = nts.RegisterNonterminal("<defined-by-sentence-subject>", DefinedBySentenceSubjectC);
        UnfortunateTableColumnProperty = nts.RegisterNonterminal("<unfortunate-table-column-property>", UnfortunateTableColumnPropertyC);
        BareActivitySentenceObject = nts.RegisterNonterminal("<bare-activity-sentence-object>", BareActivitySentenceObjectC);
        EitherSentenceObject = nts.RegisterNonterminal("<either-sentence-object>", EitherSentenceObjectC);
        ForbiddenPropertyOwners = nts.RegisterNonterminal("<forbidden-property-owners>", ForbiddenPropertyOwnersC);
        CanBeSentenceObject = nts.RegisterNonterminal("<can-be-sentence-object>", CanBeSentenceObjectC);
        ConditionName = nts.RegisterNonterminal("<condition-name>", ConditionNameC);
        ConditionNameInner = nts.RegisterNonterminal("<condition-name-inner>", ConditionNameInnerC);
        ConditionNameInnermost = nts.RegisterNonterminal("<condition-name-innermost>", ConditionNameInnermostC);
        NewAdjectiveSentenceObject = nts.RegisterNonterminal("<new-adjective-sentence-object>", NewAdjectiveSentenceObjectC);
        NewAdjectiveSentenceObjectUnarticled = nts.RegisterNonterminal("<new-adjective-sentence-object-unarticled>", NewAdjectiveSentenceObjectUnarticledC);
        AdjectiveDefinitionSubject = nts.RegisterNonterminal("<adjective-definition-subject>", AdjectiveDefinitionSubjectC);
        Inform6RoutineAdjectiveDefinition = nts.RegisterNonterminal("<inform6-routine-adjective-definition>", Inform6RoutineAdjectiveDefinitionC);
        Inform6ConditionAdjectiveDefinition = nts.RegisterNonterminal("<inform6-condition-adjective-definition>", Inform6ConditionAdjectiveDefinitionC);
    }
}
