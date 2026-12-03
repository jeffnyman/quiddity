// Ported from Inform 7, values module: the registration of its nonterminals.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>
/// The nonterminals the values module defines, registered with the words module as
/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).
/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of
/// the sections defining them.
/// </summary>
public sealed partial class ValuesNonterminals
{
    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>
    public CompilerModule? Module { get; set; }

    /// <summary><c>&lt;lp-group-name&gt;</c></summary>
    public Nonterminal LpGroupName { get; private set; } = null!;

    /// <summary><c>&lt;s-literal-unit-notation&gt;</c></summary>
    public Nonterminal SLiteralUnitNotation { get; private set; } = null!;

    /// <summary><c>&lt;s-literal-real-number&gt;</c></summary>
    public Nonterminal SLiteralRealNumber { get; private set; } = null!;

    /// <summary><c>&lt;literal-real-in-digits&gt;</c></summary>
    public Nonterminal LiteralRealInDigits { get; private set; } = null!;

    /// <summary><c>&lt;s-unicode-character&gt;</c></summary>
    public Nonterminal SUnicodeCharacter { get; private set; } = null!;

    /// <summary><c>&lt;unicode-character-name&gt;</c></summary>
    public Nonterminal UnicodeCharacterName { get; private set; } = null!;

    /// <summary><c>&lt;s-constant-value&gt;</c></summary>
    public Nonterminal SConstantValue { get; private set; } = null!;

    /// <summary><c>&lt;s-miscellaneous-proper-noun&gt;</c></summary>
    public Nonterminal SMiscellaneousProperNoun { get; private set; } = null!;

    /// <summary><c>&lt;s-named-constant&gt;</c></summary>
    public Nonterminal SNamedConstant { get; private set; } = null!;

    /// <summary><c>&lt;s-rulebook-outcome-name&gt;</c></summary>
    public Nonterminal SRulebookOutcomeName { get; private set; } = null!;

    /// <summary><c>&lt;s-use-option-name&gt;</c></summary>
    public Nonterminal SUseOptionName { get; private set; } = null!;

    /// <summary><c>&lt;s-rule-name&gt;</c></summary>
    public Nonterminal SRuleName { get; private set; } = null!;

    /// <summary><c>&lt;s-table-column-name&gt;</c></summary>
    public Nonterminal STableColumnName { get; private set; } = null!;

    /// <summary><c>&lt;property-name-as-noun-phrase&gt;</c></summary>
    public Nonterminal PropertyNameAsNounPhrase { get; private set; } = null!;

    /// <summary><c>&lt;s-property-name&gt;</c></summary>
    public Nonterminal SPropertyName { get; private set; } = null!;

    /// <summary><c>&lt;s-adjective-list-as-desc&gt;</c></summary>
    public Nonterminal SAdjectiveListAsDesc { get; private set; } = null!;

    /// <summary><c>&lt;s-adjective-list&gt;</c></summary>
    public Nonterminal SAdjectiveList { get; private set; } = null!;

    /// <summary><c>&lt;s-adjective-list-unarticled&gt;</c></summary>
    public Nonterminal SAdjectiveListUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;s-adjective&gt;</c></summary>
    public Nonterminal SAdjective { get; private set; } = null!;

    /// <summary><c>&lt;s-qualifiable-noun&gt;</c></summary>
    public Nonterminal SQualifiableNoun { get; private set; } = null!;

    /// <summary><c>&lt;s-qualifiable-common-noun&gt;</c></summary>
    public Nonterminal SQualifiableCommonNoun { get; private set; } = null!;

    /// <summary><c>&lt;s-qualifiable-proper-noun&gt;</c></summary>
    public Nonterminal SQualifiableProperNoun { get; private set; } = null!;

    /// <summary><c>&lt;s-applicable-adjective-list&gt;</c></summary>
    public Nonterminal SApplicableAdjectiveList { get; private set; } = null!;

    /// <summary><c>&lt;s-description&gt;</c></summary>
    public Nonterminal SDescription { get; private set; } = null!;

    /// <summary><c>&lt;s-desc-uncomposite&gt;</c></summary>
    public Nonterminal SDescUncomposite { get; private set; } = null!;

    /// <summary><c>&lt;s-desc-uncomposite-inner&gt;</c></summary>
    public Nonterminal SDescUncompositeInner { get; private set; } = null!;

    /// <summary><c>&lt;s-desc-uncalled&gt;</c></summary>
    public Nonterminal SDescUncalled { get; private set; } = null!;

    /// <summary><c>&lt;s-desc-unspecified&gt;</c></summary>
    public Nonterminal SDescUnspecified { get; private set; } = null!;

    /// <summary><c>&lt;s-common-desc-unspecified&gt;</c></summary>
    public Nonterminal SCommonDescUnspecified { get; private set; } = null!;

    /// <summary><c>&lt;s-proper-desc-unspecified&gt;</c></summary>
    public Nonterminal SProperDescUnspecified { get; private set; } = null!;

    /// <summary><c>&lt;if-multiplicitous&gt;</c></summary>
    public Nonterminal IfMultiplicitous { get; private set; } = null!;

    /// <summary><c>&lt;s-desc-nounless&gt;</c></summary>
    public Nonterminal SDescNounless { get; private set; } = null!;

    /// <summary><c>&lt;s-desc-nounless-uncomposite&gt;</c></summary>
    public Nonterminal SDescNounlessUncomposite { get; private set; } = null!;

    /// <summary><c>&lt;s-desc-nounless-uncalled&gt;</c></summary>
    public Nonterminal SDescNounlessUncalled { get; private set; } = null!;

    /// <summary><c>&lt;s-desc-nounless-unspecified&gt;</c></summary>
    public Nonterminal SDescNounlessUnspecified { get; private set; } = null!;

    /// <summary><c>&lt;s-calling-name&gt;</c></summary>
    public Nonterminal SCallingName { get; private set; } = null!;

    /// <summary><c>&lt;s-specifier&gt;</c></summary>
    public Nonterminal SSpecifier { get; private set; } = null!;

    /// <summary><c>&lt;s-specifying-noun&gt;</c></summary>
    public Nonterminal SSpecifyingNoun { get; private set; } = null!;

    /// <summary><c>&lt;structural-phrase-problem-diagnosis&gt;</c></summary>
    public Nonterminal StructuralPhraseProblemDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;failed-text-substitution-diagnosis&gt;</c></summary>
    public Nonterminal FailedTextSubstitutionDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;condition-problem-diagnosis&gt;</c></summary>
    public Nonterminal ConditionProblemDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;condition-problem-part-tail&gt;</c></summary>
    public Nonterminal ConditionProblemPartTail { get; private set; } = null!;

    /// <summary><c>&lt;condition-problem-part&gt;</c></summary>
    public Nonterminal ConditionProblemPart { get; private set; } = null!;

    /// <summary><c>&lt;unknown-text-shape&gt;</c></summary>
    public Nonterminal UnknownTextShape { get; private set; } = null!;

    /// <summary><c>&lt;unknown-text-substitution-problem-diagnosis&gt;</c></summary>
    public Nonterminal UnknownTextSubstitutionProblemDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;unknown-value-problem-diagnosis&gt;</c></summary>
    public Nonterminal UnknownValueProblemDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;unknown-use-option-diagnosis&gt;</c></summary>
    public Nonterminal UnknownUseOptionDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;unknown-activity-diagnosis&gt;</c></summary>
    public Nonterminal UnknownActivityDiagnosis { get; private set; } = null!;

    /// <summary><c>&lt;s-literal-list&gt;</c></summary>
    public Nonterminal SLiteralList { get; private set; } = null!;

    /// <summary><c>&lt;list-conts&gt;</c></summary>
    public Nonterminal ListConts { get; private set; } = null!;

    /// <summary><c>&lt;list-entry&gt;</c></summary>
    public Nonterminal ListEntry { get; private set; } = null!;

    /// <summary><c>&lt;s-literal-time&gt;</c></summary>
    public Nonterminal SLiteralTime { get; private set; } = null!;

    /// <summary><c>&lt;elapsed-time&gt;</c></summary>
    public Nonterminal ElapsedTime { get; private set; } = null!;

    /// <summary><c>&lt;clock-time&gt;</c></summary>
    public Nonterminal ClockTime { get; private set; } = null!;

    /// <summary><c>&lt;am-pm&gt;</c></summary>
    public Nonterminal AmPm { get; private set; } = null!;

    /// <summary><c>&lt;digital-clock-time&gt;</c></summary>
    public Nonterminal DigitalClockTime { get; private set; } = null!;

    /// <summary><c>&lt;continental-clock-time&gt;</c></summary>
    public Nonterminal ContinentalClockTime { get; private set; } = null!;

    /// <summary><c>&lt;s-plain-text&gt;</c></summary>
    public Nonterminal SPlainText { get; private set; } = null!;

    /// <summary><c>&lt;s-plain-text-with-equals&gt;</c></summary>
    public Nonterminal SPlainTextWithEquals { get; private set; } = null!;

    /// <summary><c>&lt;s-value&gt;</c></summary>
    public Nonterminal SValue { get; private set; } = null!;

    /// <summary><c>&lt;s-condition&gt;</c></summary>
    public Nonterminal SCondition { get; private set; } = null!;

    /// <summary><c>&lt;s-non-action-condition&gt;</c></summary>
    public Nonterminal SNonActionCondition { get; private set; } = null!;

    /// <summary><c>&lt;s-type-expression&gt;</c></summary>
    public Nonterminal STypeExpression { get; private set; } = null!;

    /// <summary><c>&lt;s-descriptive-type-expression&gt;</c></summary>
    public Nonterminal SDescriptiveTypeExpression { get; private set; } = null!;

    /// <summary><c>&lt;s-phrase-token-type&gt;</c></summary>
    public Nonterminal SPhraseTokenType { get; private set; } = null!;

    /// <summary><c>&lt;s-type-expression-or-value&gt;</c></summary>
    public Nonterminal STypeExpressionOrValue { get; private set; } = null!;

    /// <summary><c>&lt;s-explicit-action&gt;</c></summary>
    public Nonterminal SExplicitAction { get; private set; } = null!;

    /// <summary><c>&lt;s-constant-action&gt;</c></summary>
    public Nonterminal SConstantAction { get; private set; } = null!;

    /// <summary><c>&lt;s-type-expression-uncached&gt;</c></summary>
    public Nonterminal STypeExpressionUncached { get; private set; } = null!;

    /// <summary><c>&lt;s-type-expression-unarticled&gt;</c></summary>
    public Nonterminal STypeExpressionUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;s-descriptive-type-expression-uncached&gt;</c></summary>
    public Nonterminal SDescriptiveTypeExpressionUncached { get; private set; } = null!;

    /// <summary><c>&lt;s-descriptive-type-expression-unarticled&gt;</c></summary>
    public Nonterminal SDescriptiveTypeExpressionUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;s-variable-scope&gt;</c></summary>
    public Nonterminal SVariableScope { get; private set; } = null!;

    /// <summary><c>&lt;s-variable-contents&gt;</c></summary>
    public Nonterminal SVariableContents { get; private set; } = null!;

    /// <summary><c>&lt;if-let-equation-mode&gt;</c></summary>
    public Nonterminal IfLetEquationMode { get; private set; } = null!;

    /// <summary><c>&lt;if-pronoun-present&gt;</c></summary>
    public Nonterminal IfPronounPresent { get; private set; } = null!;

    /// <summary><c>&lt;if-table-column-expected&gt;</c></summary>
    public Nonterminal IfTableColumnExpected { get; private set; } = null!;

    /// <summary><c>&lt;if-property-name-expected&gt;</c></summary>
    public Nonterminal IfPropertyNameExpected { get; private set; } = null!;

    /// <summary><c>&lt;s-value-uncached&gt;</c></summary>
    public Nonterminal SValueUncached { get; private set; } = null!;

    /// <summary><c>&lt;s-equation-usage&gt;</c></summary>
    public Nonterminal SEquationUsage { get; private set; } = null!;

    /// <summary><c>&lt;s-variable&gt;</c></summary>
    public Nonterminal SVariable { get; private set; } = null!;

    /// <summary><c>&lt;s-nonglobal-variable&gt;</c></summary>
    public Nonterminal SNonglobalVariable { get; private set; } = null!;

    /// <summary><c>&lt;s-variable-as-value&gt;</c></summary>
    public Nonterminal SVariableAsValue { get; private set; } = null!;

    /// <summary><c>&lt;s-local-variable&gt;</c></summary>
    public Nonterminal SLocalVariable { get; private set; } = null!;

    /// <summary><c>&lt;s-stacked-variable&gt;</c></summary>
    public Nonterminal SStackedVariable { get; private set; } = null!;

    /// <summary><c>&lt;s-global-variable&gt;</c></summary>
    public Nonterminal SGlobalVariable { get; private set; } = null!;

    /// <summary><c>&lt;property-of-shape&gt;</c></summary>
    public Nonterminal PropertyOfShape { get; private set; } = null!;

    /// <summary><c>&lt;s-value-phrase-non-of&gt;</c></summary>
    public Nonterminal SValuePhraseNonOf { get; private set; } = null!;

    /// <summary><c>&lt;s-value-phrase&gt;</c></summary>
    public Nonterminal SValuePhrase { get; private set; } = null!;

    /// <summary><c>&lt;s-table-reference&gt;</c></summary>
    public Nonterminal STableReference { get; private set; } = null!;

    /// <summary><c>&lt;s-sentence&gt;</c></summary>
    public Nonterminal SSentence { get; private set; } = null!;

    /// <summary><c>&lt;s-existential-verb-tail&gt;</c></summary>
    public Nonterminal SExistentialVerbTail { get; private set; } = null!;

    /// <summary><c>&lt;s-general-verb-tail&gt;</c></summary>
    public Nonterminal SGeneralVerbTail { get; private set; } = null!;

    /// <summary><c>&lt;s-universal-term&gt;</c></summary>
    public Nonterminal SUniversalTerm { get; private set; } = null!;

    /// <summary><c>&lt;s-np-with-relative-clause&gt;</c></summary>
    public Nonterminal SNpWithRelativeClause { get; private set; } = null!;

    /// <summary><c>&lt;s-implied-relative-verb-tail&gt;</c></summary>
    public Nonterminal SImpliedRelativeVerbTail { get; private set; } = null!;

    /// <summary><c>&lt;s-relative-verb-tail&gt;</c></summary>
    public Nonterminal SRelativeVerbTail { get; private set; } = null!;

    /// <summary><c>&lt;s-purely-physical-description&gt;</c></summary>
    public Nonterminal SPurelyPhysicalDescription { get; private set; } = null!;

    /// <summary><c>&lt;if-forced-physical&gt;</c></summary>
    public Nonterminal IfForcedPhysical { get; private set; } = null!;

    /// <summary><c>&lt;s-noun-phrase&gt;</c></summary>
    public Nonterminal SNounPhrase { get; private set; } = null!;

    /// <summary><c>&lt;s-noun-phrase-nounless&gt;</c></summary>
    public Nonterminal SNounPhraseNounless { get; private set; } = null!;

    /// <summary><c>&lt;s-descriptive-np&gt;</c></summary>
    public Nonterminal SDescriptiveNp { get; private set; } = null!;

    /// <summary><c>&lt;s-condition-uncached&gt;</c></summary>
    public Nonterminal SConditionUncached { get; private set; } = null!;

    /// <summary><c>&lt;s-cond-pure&gt;</c></summary>
    public Nonterminal SCondPure { get; private set; } = null!;

    /// <summary><c>&lt;s-cond-with-chronology&gt;</c></summary>
    public Nonterminal SCondWithChronology { get; private set; } = null!;

    /// <summary><c>&lt;s-cond-atomic&gt;</c></summary>
    public Nonterminal SCondAtomic { get; private set; } = null!;

    /// <summary><c>&lt;s-nonexistential-phrase-to-decide&gt;</c></summary>
    public Nonterminal SNonexistentialPhraseToDecide { get; private set; } = null!;

    /// <summary><c>&lt;s-existential-phrase-to-decide&gt;</c></summary>
    public Nonterminal SExistentialPhraseToDecide { get; private set; } = null!;

    /// <summary><c>&lt;existential-verb-phrase&gt;</c></summary>
    public Nonterminal ExistentialVerbPhrase { get; private set; } = null!;

    /// <summary><c>&lt;s-phrase-to-decide&gt;</c></summary>
    public Nonterminal SPhraseToDecide { get; private set; } = null!;

    /// <summary><c>&lt;s-phrase-option-in-use&gt;</c></summary>
    public Nonterminal SPhraseOptionInUse { get; private set; } = null!;

    /// <summary><c>&lt;s-command&gt;</c></summary>
    public Nonterminal SCommand { get; private set; } = null!;

    /// <summary><c>&lt;s-say-command&gt;</c></summary>
    public Nonterminal SSayCommand { get; private set; } = null!;

    /// <summary><c>&lt;s-adaptive-text&gt;</c></summary>
    public Nonterminal SAdaptiveText { get; private set; } = null!;

    /// <summary><c>&lt;adaptive-adjective&gt;</c></summary>
    public Nonterminal AdaptiveAdjective { get; private set; } = null!;

    /// <summary><c>&lt;s-to-phrase&gt;</c></summary>
    public Nonterminal SToPhrase { get; private set; } = null!;

    /// <summary><c>&lt;s-text-substitution&gt;</c></summary>
    public Nonterminal STextSubstitution { get; private set; } = null!;

    /// <summary><c>&lt;s-literal&gt;</c></summary>
    public Nonterminal SLiteral { get; private set; } = null!;

    /// <summary><c>&lt;response-letter&gt;</c></summary>
    public Nonterminal ResponseLetter { get; private set; } = null!;

    /// <summary><c>&lt;s-literal-truth-state&gt;</c></summary>
    public Nonterminal SLiteralTruthState { get; private set; } = null!;

    /// <summary><c>&lt;hexadecimal-number&gt;</c></summary>
    public Nonterminal HexadecimalNumber { get; private set; } = null!;

    /// <summary><c>&lt;octal-number&gt;</c></summary>
    public Nonterminal OctalNumber { get; private set; } = null!;

    /// <summary><c>&lt;binary-number&gt;</c></summary>
    public Nonterminal BinaryNumber { get; private set; } = null!;

    /// <summary><c>&lt;s-literal-version-number&gt;</c></summary>
    public Nonterminal SLiteralVersionNumber { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        LpGroupName = nts.InternalNonterminal("<lp-group-name>", LpGroupNameR, 1, Inf);
        SLiteralUnitNotation = nts.InternalNonterminal("<s-literal-unit-notation>", SLiteralUnitNotationR, 1, Inf);
        SLiteralRealNumber = nts.RegisterNonterminal("<s-literal-real-number>", SLiteralRealNumberC);
        LiteralRealInDigits = nts.InternalNonterminal("<literal-real-in-digits>", LiteralRealInDigitsR, 1, Inf);
        SUnicodeCharacter = nts.RegisterNonterminal("<s-unicode-character>", SUnicodeCharacterC);
        UnicodeCharacterName = nts.InternalNonterminal("<unicode-character-name>", UnicodeCharacterNameR, 1, Inf);
        SConstantValue = nts.RegisterNonterminal("<s-constant-value>", SConstantValueC);
        SMiscellaneousProperNoun = nts.InternalNonterminal("<s-miscellaneous-proper-noun>", SMiscellaneousProperNounR, 1, Inf);
        SNamedConstant = nts.InternalNonterminal("<s-named-constant>", SNamedConstantR, 1, Inf);
        SRulebookOutcomeName = nts.InternalNonterminal("<s-rulebook-outcome-name>", SRulebookOutcomeNameR, 1, Inf);
        SUseOptionName = nts.InternalNonterminal("<s-use-option-name>", SUseOptionNameR, 1, Inf);
        SRuleName = nts.InternalNonterminal("<s-rule-name>", SRuleNameR, 1, Inf);
        STableColumnName = nts.InternalNonterminal("<s-table-column-name>", STableColumnNameR, 1, Inf);
        PropertyNameAsNounPhrase = nts.RegisterNonterminal("<property-name-as-noun-phrase>", PropertyNameAsNounPhraseC);
        SPropertyName = nts.InternalNonterminal("<s-property-name>", SPropertyNameR, 1, Inf);
        SAdjectiveListAsDesc = nts.RegisterNonterminal("<s-adjective-list-as-desc>", SAdjectiveListAsDescC);
        SAdjectiveList = nts.RegisterNonterminal("<s-adjective-list>", SAdjectiveListC);
        SAdjectiveListUnarticled = nts.RegisterNonterminal("<s-adjective-list-unarticled>", SAdjectiveListUnarticledC);
        SAdjective = nts.InternalNonterminal("<s-adjective>", SAdjectiveR, 1, Inf, voracious: true);
        SQualifiableNoun = nts.RegisterNonterminal("<s-qualifiable-noun>", SQualifiableNounC);
        SQualifiableCommonNoun = nts.RegisterNonterminal("<s-qualifiable-common-noun>", SQualifiableCommonNounC);
        SQualifiableProperNoun = nts.RegisterNonterminal("<s-qualifiable-proper-noun>", SQualifiableProperNounC);
        SApplicableAdjectiveList = nts.RegisterNonterminal("<s-applicable-adjective-list>", SApplicableAdjectiveListC);
        SDescription = nts.RegisterNonterminal("<s-description>", SDescriptionC);
        SDescUncomposite = nts.RegisterNonterminal("<s-desc-uncomposite>", SDescUncompositeC);
        SDescUncompositeInner = nts.RegisterNonterminal("<s-desc-uncomposite-inner>", SDescUncompositeInnerC);
        SDescUncalled = nts.RegisterNonterminal("<s-desc-uncalled>", SDescUncalledC);
        SDescUnspecified = nts.RegisterNonterminal("<s-desc-unspecified>", SDescUnspecifiedC);
        SCommonDescUnspecified = nts.RegisterNonterminal("<s-common-desc-unspecified>", SCommonDescUnspecifiedC);
        SProperDescUnspecified = nts.RegisterNonterminal("<s-proper-desc-unspecified>", SProperDescUnspecifiedC);
        IfMultiplicitous = nts.InternalNonterminal("<if-multiplicitous>", IfMultiplicitousR, 0, 0);
        SDescNounless = nts.RegisterNonterminal("<s-desc-nounless>", SDescNounlessC);
        SDescNounlessUncomposite = nts.RegisterNonterminal("<s-desc-nounless-uncomposite>", SDescNounlessUncompositeC);
        SDescNounlessUncalled = nts.RegisterNonterminal("<s-desc-nounless-uncalled>", SDescNounlessUncalledC);
        SDescNounlessUnspecified = nts.RegisterNonterminal("<s-desc-nounless-unspecified>", SDescNounlessUnspecifiedC);
        SCallingName = nts.RegisterNonterminal("<s-calling-name>", SCallingNameC);
        SSpecifier = nts.InternalNonterminal("<s-specifier>", SSpecifierR, 1, Inf, voracious: true);
        SSpecifyingNoun = nts.InternalNonterminal("<s-specifying-noun>", SSpecifyingNounR, 1, Inf, voracious: true);
        StructuralPhraseProblemDiagnosis = nts.RegisterNonterminal("<structural-phrase-problem-diagnosis>", StructuralPhraseProblemDiagnosisC);
        FailedTextSubstitutionDiagnosis = nts.RegisterNonterminal("<failed-text-substitution-diagnosis>", FailedTextSubstitutionDiagnosisC);
        ConditionProblemDiagnosis = nts.RegisterNonterminal("<condition-problem-diagnosis>", ConditionProblemDiagnosisC);
        ConditionProblemPartTail = nts.RegisterNonterminal("<condition-problem-part-tail>", ConditionProblemPartTailC);
        ConditionProblemPart = nts.RegisterNonterminal("<condition-problem-part>", ConditionProblemPartC);
        UnknownTextShape = nts.RegisterNonterminal("<unknown-text-shape>", UnknownTextShapeC);
        UnknownTextSubstitutionProblemDiagnosis = nts.RegisterNonterminal("<unknown-text-substitution-problem-diagnosis>", UnknownTextSubstitutionProblemDiagnosisC);
        UnknownValueProblemDiagnosis = nts.RegisterNonterminal("<unknown-value-problem-diagnosis>", UnknownValueProblemDiagnosisC);
        UnknownUseOptionDiagnosis = nts.RegisterNonterminal("<unknown-use-option-diagnosis>", UnknownUseOptionDiagnosisC);
        UnknownActivityDiagnosis = nts.RegisterNonterminal("<unknown-activity-diagnosis>", UnknownActivityDiagnosisC);
        SLiteralList = nts.RegisterNonterminal("<s-literal-list>", SLiteralListC);
        ListConts = nts.RegisterNonterminal("<list-conts>", ListContsC);
        ListEntry = nts.RegisterNonterminal("<list-entry>", ListEntryC);
        SLiteralTime = nts.RegisterNonterminal("<s-literal-time>", SLiteralTimeC);
        ElapsedTime = nts.RegisterNonterminal("<elapsed-time>", ElapsedTimeC);
        ClockTime = nts.RegisterNonterminal("<clock-time>", ClockTimeC);
        AmPm = nts.RegisterNonterminal("<am-pm>", AmPmC);
        DigitalClockTime = nts.InternalNonterminal("<digital-clock-time>", DigitalClockTimeR, 1, 1);
        ContinentalClockTime = nts.InternalNonterminal("<continental-clock-time>", ContinentalClockTimeR, 1, 1);
        SPlainText = nts.InternalNonterminal("<s-plain-text>", SPlainTextR, 1, Inf);
        SPlainTextWithEquals = nts.InternalNonterminal("<s-plain-text-with-equals>", SPlainTextWithEqualsR, 1, Inf);
        SValue = nts.InternalNonterminal("<s-value>", SValueR, 1, Inf);
        SCondition = nts.InternalNonterminal("<s-condition>", SConditionR, 1, Inf);
        SNonActionCondition = nts.InternalNonterminal("<s-non-action-condition>", SNonActionConditionR, 1, Inf);
        STypeExpression = nts.InternalNonterminal("<s-type-expression>", STypeExpressionR, 1, Inf);
        SDescriptiveTypeExpression = nts.InternalNonterminal("<s-descriptive-type-expression>", SDescriptiveTypeExpressionR, 1, Inf);
        SPhraseTokenType = nts.InternalNonterminal("<s-phrase-token-type>", SPhraseTokenTypeR, 1, Inf);
        STypeExpressionOrValue = nts.RegisterNonterminal("<s-type-expression-or-value>", STypeExpressionOrValueC);
        SExplicitAction = nts.InternalNonterminal("<s-explicit-action>", SExplicitActionR, 1, Inf);
        SConstantAction = nts.InternalNonterminal("<s-constant-action>", SConstantActionR, 1, Inf);
        STypeExpressionUncached = nts.RegisterNonterminal("<s-type-expression-uncached>", STypeExpressionUncachedC);
        STypeExpressionUnarticled = nts.RegisterNonterminal("<s-type-expression-unarticled>", STypeExpressionUnarticledC);
        SDescriptiveTypeExpressionUncached = nts.RegisterNonterminal("<s-descriptive-type-expression-uncached>", SDescriptiveTypeExpressionUncachedC);
        SDescriptiveTypeExpressionUnarticled = nts.RegisterNonterminal("<s-descriptive-type-expression-unarticled>", SDescriptiveTypeExpressionUnarticledC);
        SVariableScope = nts.RegisterNonterminal("<s-variable-scope>", SVariableScopeC);
        SVariableContents = nts.RegisterNonterminal("<s-variable-contents>", SVariableContentsC);
        IfLetEquationMode = nts.InternalNonterminal("<if-let-equation-mode>", IfLetEquationModeR, 0, 0);
        IfPronounPresent = nts.InternalNonterminal("<if-pronoun-present>", IfPronounPresentR, 0, 0);
        IfTableColumnExpected = nts.InternalNonterminal("<if-table-column-expected>", IfTableColumnExpectedR, 0, 0);
        IfPropertyNameExpected = nts.InternalNonterminal("<if-property-name-expected>", IfPropertyNameExpectedR, 0, 0);
        SValueUncached = nts.RegisterNonterminal("<s-value-uncached>", SValueUncachedC);
        SEquationUsage = nts.RegisterNonterminal("<s-equation-usage>", SEquationUsageC);
        SVariable = nts.RegisterNonterminal("<s-variable>", SVariableC);
        SNonglobalVariable = nts.RegisterNonterminal("<s-nonglobal-variable>", SNonglobalVariableC);
        SVariableAsValue = nts.RegisterNonterminal("<s-variable-as-value>", SVariableAsValueC);
        SLocalVariable = nts.InternalNonterminal("<s-local-variable>", SLocalVariableR, 1, Inf);
        SStackedVariable = nts.InternalNonterminal("<s-stacked-variable>", SStackedVariableR, 1, Inf);
        SGlobalVariable = nts.InternalNonterminal("<s-global-variable>", SGlobalVariableR, 1, Inf);
        PropertyOfShape = nts.RegisterNonterminal("<property-of-shape>", PropertyOfShapeC);
        SValuePhraseNonOf = nts.InternalNonterminal("<s-value-phrase-non-of>", SValuePhraseNonOfR, 1, Inf);
        SValuePhrase = nts.InternalNonterminal("<s-value-phrase>", SValuePhraseR, 1, Inf);
        STableReference = nts.RegisterNonterminal("<s-table-reference>", STableReferenceC);
        SSentence = nts.RegisterNonterminal("<s-sentence>", SSentenceC);
        SExistentialVerbTail = nts.RegisterNonterminal("<s-existential-verb-tail>", SExistentialVerbTailC);
        SGeneralVerbTail = nts.RegisterNonterminal("<s-general-verb-tail>", SGeneralVerbTailC);
        SUniversalTerm = nts.RegisterNonterminal("<s-universal-term>", SUniversalTermC);
        SNpWithRelativeClause = nts.RegisterNonterminal("<s-np-with-relative-clause>", SNpWithRelativeClauseC);
        SImpliedRelativeVerbTail = nts.RegisterNonterminal("<s-implied-relative-verb-tail>", SImpliedRelativeVerbTailC);
        SRelativeVerbTail = nts.RegisterNonterminal("<s-relative-verb-tail>", SRelativeVerbTailC);
        SPurelyPhysicalDescription = nts.InternalNonterminal("<s-purely-physical-description>", SPurelyPhysicalDescriptionR, 1, Inf);
        IfForcedPhysical = nts.InternalNonterminal("<if-forced-physical>", IfForcedPhysicalR, 0, 0);
        SNounPhrase = nts.RegisterNonterminal("<s-noun-phrase>", SNounPhraseC);
        SNounPhraseNounless = nts.RegisterNonterminal("<s-noun-phrase-nounless>", SNounPhraseNounlessC);
        SDescriptiveNp = nts.RegisterNonterminal("<s-descriptive-np>", SDescriptiveNpC);
        SConditionUncached = nts.RegisterNonterminal("<s-condition-uncached>", SConditionUncachedC);
        SCondPure = nts.RegisterNonterminal("<s-cond-pure>", SCondPureC);
        SCondWithChronology = nts.InternalNonterminal("<s-cond-with-chronology>", SCondWithChronologyR, 1, Inf);
        SCondAtomic = nts.RegisterNonterminal("<s-cond-atomic>", SCondAtomicC);
        SNonexistentialPhraseToDecide = nts.RegisterNonterminal("<s-nonexistential-phrase-to-decide>", SNonexistentialPhraseToDecideC);
        SExistentialPhraseToDecide = nts.RegisterNonterminal("<s-existential-phrase-to-decide>", SExistentialPhraseToDecideC);
        ExistentialVerbPhrase = nts.RegisterNonterminal("<existential-verb-phrase>", ExistentialVerbPhraseC);
        SPhraseToDecide = nts.InternalNonterminal("<s-phrase-to-decide>", SPhraseToDecideR, 1, Inf);
        SPhraseOptionInUse = nts.InternalNonterminal("<s-phrase-option-in-use>", SPhraseOptionInUseR, 1, Inf);
        SCommand = nts.RegisterNonterminal("<s-command>", SCommandC);
        SSayCommand = nts.RegisterNonterminal("<s-say-command>", SSayCommandC);
        SAdaptiveText = nts.RegisterNonterminal("<s-adaptive-text>", SAdaptiveTextC);
        AdaptiveAdjective = nts.InternalNonterminal("<adaptive-adjective>", AdaptiveAdjectiveR, 1, Inf);
        SToPhrase = nts.InternalNonterminal("<s-to-phrase>", SToPhraseR, 1, Inf);
        STextSubstitution = nts.InternalNonterminal("<s-text-substitution>", STextSubstitutionR, 1, Inf);
        SLiteral = nts.RegisterNonterminal("<s-literal>", SLiteralC);
        ResponseLetter = nts.InternalNonterminal("<response-letter>", ResponseLetterR, 1, 1);
        SLiteralTruthState = nts.RegisterNonterminal("<s-literal-truth-state>", SLiteralTruthStateC);
        HexadecimalNumber = nts.InternalNonterminal("<hexadecimal-number>", HexadecimalNumberR, 1, 1);
        OctalNumber = nts.InternalNonterminal("<octal-number>", OctalNumberR, 1, 1);
        BinaryNumber = nts.InternalNonterminal("<binary-number>", BinaryNumberR, 1, 1);
        SLiteralVersionNumber = nts.InternalNonterminal("<s-literal-version-number>", SLiteralVersionNumberR, 1, Inf);
    }
}
