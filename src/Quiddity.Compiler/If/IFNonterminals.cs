// Ported from Inform 7, if module: the registration of its nonterminals.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>
/// The nonterminals the if module defines, registered with the words module as
/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).
/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of
/// the sections defining them.
/// </summary>
public sealed partial class IFNonterminals
{
    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>
    public CompilerModule? Module { get; set; }

    /// <summary><c>&lt;episode-sentence-subject&gt;</c></summary>
    public Nonterminal EpisodeSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;episode-sentence-object&gt;</c></summary>
    public Nonterminal EpisodeSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;notable-bibliographic-variables&gt;</c></summary>
    public Nonterminal NotableBibliographicVariables { get; private set; } = null!;

    /// <summary><c>&lt;release-sentence-object&gt;</c></summary>
    public Nonterminal ReleaseSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;privacy-indicator&gt;</c></summary>
    public Nonterminal PrivacyIndicator { get; private set; } = null!;

    /// <summary><c>&lt;exposed-innards&gt;</c></summary>
    public Nonterminal ExposedInnards { get; private set; } = null!;

    /// <summary><c>&lt;notable-spatial-kinds&gt;</c></summary>
    public Nonterminal NotableSpatialKinds { get; private set; } = null!;

    /// <summary><c>&lt;notable-spatial-properties&gt;</c></summary>
    public Nonterminal NotableSpatialProperties { get; private set; } = null!;

    /// <summary><c>&lt;spatial-specifying-nouns&gt;</c></summary>
    public Nonterminal SpatialSpecifyingNouns { get; private set; } = null!;

    /// <summary><c>&lt;notable-spatial-noun-phrases&gt;</c></summary>
    public Nonterminal NotableSpatialNounPhrases { get; private set; } = null!;

    /// <summary><c>&lt;implied-room-name&gt;</c></summary>
    public Nonterminal ImpliedRoomName { get; private set; } = null!;

    /// <summary><c>&lt;notable-backdrops-kinds&gt;</c></summary>
    public Nonterminal NotableBackdropsKinds { get; private set; } = null!;

    /// <summary><c>&lt;notable-backdrops-properties&gt;</c></summary>
    public Nonterminal NotableBackdropsProperties { get; private set; } = null!;

    /// <summary><c>&lt;notable-backdrops-noun-phrases&gt;</c></summary>
    public Nonterminal NotableBackdropsNounPhrases { get; private set; } = null!;

    /// <summary><c>&lt;notable-regions-kinds&gt;</c></summary>
    public Nonterminal NotableRegionsKinds { get; private set; } = null!;

    /// <summary><c>&lt;notable-regions-properties&gt;</c></summary>
    public Nonterminal NotableRegionsProperties { get; private set; } = null!;

    /// <summary><c>&lt;notable-map-kinds&gt;</c></summary>
    public Nonterminal NotableMapKinds { get; private set; } = null!;

    /// <summary><c>&lt;notable-map-directions&gt;</c></summary>
    public Nonterminal NotableMapDirections { get; private set; } = null!;

    /// <summary><c>&lt;notable-map-properties&gt;</c></summary>
    public Nonterminal NotableMapProperties { get; private set; } = null!;

    /// <summary><c>&lt;notable-map-noun-phrases&gt;</c></summary>
    public Nonterminal NotableMapNounPhrases { get; private set; } = null!;

    /// <summary><c>&lt;mapping-relation-construction&gt;</c></summary>
    public Nonterminal MappingRelationConstruction { get; private set; } = null!;

    /// <summary><c>&lt;mapping-preposition-construction&gt;</c></summary>
    public Nonterminal MappingPrepositionConstruction { get; private set; } = null!;

    /// <summary><c>&lt;notable-directions&gt;</c></summary>
    public Nonterminal NotableDirections { get; private set; } = null!;

    /// <summary><c>&lt;event-rule-preamble&gt;</c></summary>
    public Nonterminal EventRulePreamble { get; private set; } = null!;

    /// <summary><c>&lt;notable-scene-properties&gt;</c></summary>
    public Nonterminal NotableSceneProperties { get; private set; } = null!;

    /// <summary><c>&lt;notable-scenes&gt;</c></summary>
    public Nonterminal NotableScenes { get; private set; } = null!;

    /// <summary><c>&lt;scene-ends-sentence-subject&gt;</c></summary>
    public Nonterminal SceneEndsSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;scene-ends-sentence-adverb&gt;</c></summary>
    public Nonterminal SceneEndsSentenceAdverb { get; private set; } = null!;

    /// <summary><c>&lt;scene-ends-sentence-object&gt;</c></summary>
    public Nonterminal SceneEndsSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;scene-name&gt;</c></summary>
    public Nonterminal SceneName { get; private set; } = null!;

    /// <summary><c>&lt;scene-name-unarticled&gt;</c></summary>
    public Nonterminal SceneNameUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;scene-end-name&gt;</c></summary>
    public Nonterminal SceneEndName { get; private set; } = null!;

    /// <summary><c>&lt;scene-end-name-creating&gt;</c></summary>
    public Nonterminal SceneEndNameCreating { get; private set; } = null!;

    /// <summary><c>&lt;s-scene-description&gt;</c></summary>
    public Nonterminal SSceneDescription { get; private set; } = null!;

    /// <summary><c>&lt;direction-name&gt;</c></summary>
    public Nonterminal DirectionName { get; private set; } = null!;

    /// <summary><c>&lt;index-map-sentence-subject&gt;</c></summary>
    public Nonterminal IndexMapSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;map-positioning&gt;</c></summary>
    public Nonterminal MapPositioning { get; private set; } = null!;

    /// <summary><c>&lt;map-setting&gt;</c></summary>
    public Nonterminal MapSetting { get; private set; } = null!;

    /// <summary><c>&lt;map-setting-scope&gt;</c></summary>
    public Nonterminal MapSettingScope { get; private set; } = null!;

    /// <summary><c>&lt;map-setting-scope-unarticled&gt;</c></summary>
    public Nonterminal MapSettingScopeUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;map-parameter&gt;</c></summary>
    public Nonterminal MapParameter { get; private set; } = null!;

    /// <summary><c>&lt;map-setting-value&gt;</c></summary>
    public Nonterminal MapSettingValue { get; private set; } = null!;

    /// <summary><c>&lt;map-setting-boolean&gt;</c></summary>
    public Nonterminal MapSettingBoolean { get; private set; } = null!;

    /// <summary><c>&lt;map-offset&gt;</c></summary>
    public Nonterminal MapOffset { get; private set; } = null!;

    /// <summary><c>&lt;map-rubric&gt;</c></summary>
    public Nonterminal MapRubric { get; private set; } = null!;

    /// <summary><c>&lt;waiting-action&gt;</c></summary>
    public Nonterminal WaitingAction { get; private set; } = null!;

    /// <summary><c>&lt;new-action-sentence-object&gt;</c></summary>
    public Nonterminal NewActionSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;new-action-sentence-object-unarticled&gt;</c></summary>
    public Nonterminal NewActionSentenceObjectUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;nounphrase-actionable&gt;</c></summary>
    public Nonterminal NounphraseActionable { get; private set; } = null!;

    /// <summary><c>&lt;variable-creation-tail&gt;</c></summary>
    public Nonterminal VariableCreationTail { get; private set; } = null!;

    /// <summary><c>&lt;action-sentence-subject&gt;</c></summary>
    public Nonterminal ActionSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;action-sentence-object&gt;</c></summary>
    public Nonterminal ActionSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;action-clauses&gt;</c></summary>
    public Nonterminal ActionClauses { get; private set; } = null!;

    /// <summary><c>&lt;action-clause-terminated&gt;</c></summary>
    public Nonterminal ActionClauseTerminated { get; private set; } = null!;

    /// <summary><c>&lt;action-clause&gt;</c></summary>
    public Nonterminal ActionClause { get; private set; } = null!;

    /// <summary><c>&lt;action-applications&gt;</c></summary>
    public Nonterminal ActionApplications { get; private set; } = null!;

    /// <summary><c>&lt;act-req&gt;</c></summary>
    public Nonterminal ActReq { get; private set; } = null!;

    /// <summary><c>&lt;act-req-inner&gt;</c></summary>
    public Nonterminal ActReqInner { get; private set; } = null!;

    /// <summary><c>&lt;action-access&gt;</c></summary>
    public Nonterminal ActionAccess { get; private set; } = null!;

    /// <summary><c>&lt;action-clauses-diagnosing&gt;</c></summary>
    public Nonterminal ActionClausesDiagnosing { get; private set; } = null!;

    /// <summary><c>&lt;action-clause-diagnosing-terminated&gt;</c></summary>
    public Nonterminal ActionClauseDiagnosingTerminated { get; private set; } = null!;

    /// <summary><c>&lt;action-clause-diagnosing&gt;</c></summary>
    public Nonterminal ActionClauseDiagnosing { get; private set; } = null!;

    /// <summary><c>&lt;action-applications-diagnosing&gt;</c></summary>
    public Nonterminal ActionApplicationsDiagnosing { get; private set; } = null!;

    /// <summary><c>&lt;action-list&gt;</c></summary>
    public Nonterminal ActionList { get; private set; } = null!;

    /// <summary><c>&lt;excluded-list&gt;</c></summary>
    public Nonterminal ExcludedList { get; private set; } = null!;

    /// <summary><c>&lt;minimal-common-to-text&gt;</c></summary>
    public Nonterminal MinimalCommonToText { get; private set; } = null!;

    /// <summary><c>&lt;anl&gt;</c></summary>
    public Nonterminal Anl { get; private set; } = null!;

    /// <summary><c>&lt;anl-tail&gt;</c></summary>
    public Nonterminal AnlTail { get; private set; } = null!;

    /// <summary><c>&lt;anl-entry&gt;</c></summary>
    public Nonterminal AnlEntry { get; private set; } = null!;

    /// <summary><c>&lt;named-action-pattern-tailed&gt;</c></summary>
    public Nonterminal NamedActionPatternTailed { get; private set; } = null!;

    /// <summary><c>&lt;anl-entry-with-action&gt;</c></summary>
    public Nonterminal AnlEntryWithAction { get; private set; } = null!;

    /// <summary><c>&lt;text-precluding-divergence&gt;</c></summary>
    public Nonterminal TextPrecludingDivergence { get; private set; } = null!;

    /// <summary><c>&lt;detonate-at-divergence-points&gt;</c></summary>
    public Nonterminal DetonateAtDivergencePoints { get; private set; } = null!;

    /// <summary><c>&lt;clause-opening&gt;</c></summary>
    public Nonterminal ClauseOpening { get; private set; } = null!;

    /// <summary><c>&lt;if-can-omit-trying&gt;</c></summary>
    public Nonterminal IfCanOmitTrying { get; private set; } = null!;

    /// <summary><c>&lt;if-nonconstant-action-context&gt;</c></summary>
    public Nonterminal IfNonconstantActionContext { get; private set; } = null!;

    /// <summary><c>&lt;s-ap-parameter&gt;</c></summary>
    public Nonterminal SApParameter { get; private set; } = null!;

    /// <summary><c>&lt;s-action-pattern-as-value&gt;</c></summary>
    public Nonterminal SActionPatternAsValue { get; private set; } = null!;

    /// <summary><c>&lt;s-action-pattern-as-condition&gt;</c></summary>
    public Nonterminal SActionPatternAsCondition { get; private set; } = null!;

    /// <summary><c>&lt;s-action-pattern-as-negated-condition&gt;</c></summary>
    public Nonterminal SActionPatternAsNegatedCondition { get; private set; } = null!;

    /// <summary><c>&lt;s-past-action-pattern-as-condition&gt;</c></summary>
    public Nonterminal SPastActionPatternAsCondition { get; private set; } = null!;

    /// <summary><c>&lt;s-past-action-pattern-as-negated-condition&gt;</c></summary>
    public Nonterminal SPastActionPatternAsNegatedCondition { get; private set; } = null!;

    /// <summary><c>&lt;action-pattern&gt;</c></summary>
    public Nonterminal ActionPattern { get; private set; } = null!;

    /// <summary><c>&lt;we-are-action-pattern&gt;</c></summary>
    public Nonterminal WeAreActionPattern { get; private set; } = null!;

    /// <summary><c>&lt;action-pattern-negated&gt;</c></summary>
    public Nonterminal ActionPatternNegated { get; private set; } = null!;

    /// <summary><c>&lt;action-pattern-past&gt;</c></summary>
    public Nonterminal ActionPatternPast { get; private set; } = null!;

    /// <summary><c>&lt;action-pattern-past-negated&gt;</c></summary>
    public Nonterminal ActionPatternPastNegated { get; private set; } = null!;

    /// <summary><c>&lt;actor-description&gt;</c></summary>
    public Nonterminal ActorDescription { get; private set; } = null!;

    /// <summary><c>&lt;ap-three-present&gt;</c></summary>
    public Nonterminal ApThreePresent { get; private set; } = null!;

    /// <summary><c>&lt;ap-three-past&gt;</c></summary>
    public Nonterminal ApThreePast { get; private set; } = null!;

    /// <summary><c>&lt;ap-four-pronominal&gt;</c></summary>
    public Nonterminal ApFourPronominal { get; private set; } = null!;

    /// <summary><c>&lt;ap-five&gt;</c></summary>
    public Nonterminal ApFive { get; private set; } = null!;

    /// <summary><c>&lt;ap-five-condition&gt;</c></summary>
    public Nonterminal ApFiveCondition { get; private set; } = null!;

    /// <summary><c>&lt;ap-six&gt;</c></summary>
    public Nonterminal ApSix { get; private set; } = null!;

    /// <summary><c>&lt;going-action&gt;</c></summary>
    public Nonterminal GoingAction { get; private set; } = null!;

    /// <summary><c>&lt;going-action-irregular-operand&gt;</c></summary>
    public Nonterminal GoingActionIrregularOperand { get; private set; } = null!;

    /// <summary><c>&lt;notable-parsing-variables&gt;</c></summary>
    public Nonterminal NotableParsingVariables { get; private set; } = null!;

    /// <summary><c>&lt;understand-sentence-sp&gt;</c></summary>
    public Nonterminal UnderstandSentenceSp { get; private set; } = null!;

    /// <summary><c>&lt;understand-reg-list&gt;</c></summary>
    public Nonterminal UnderstandRegList { get; private set; } = null!;

    /// <summary><c>&lt;understand-reg-tail&gt;</c></summary>
    public Nonterminal UnderstandRegTail { get; private set; } = null!;

    /// <summary><c>&lt;understand-reg-entry&gt;</c></summary>
    public Nonterminal UnderstandRegEntry { get; private set; } = null!;

    /// <summary><c>&lt;understand-prop-list&gt;</c></summary>
    public Nonterminal UnderstandPropList { get; private set; } = null!;

    /// <summary><c>&lt;understand-prop-tail&gt;</c></summary>
    public Nonterminal UnderstandPropTail { get; private set; } = null!;

    /// <summary><c>&lt;understand-prop-entry&gt;</c></summary>
    public Nonterminal UnderstandPropEntry { get; private set; } = null!;

    /// <summary><c>&lt;understand-text-op&gt;</c></summary>
    public Nonterminal UnderstandTextOp { get; private set; } = null!;

    /// <summary><c>&lt;understand-text-op-uncond&gt;</c></summary>
    public Nonterminal UnderstandTextOpUncond { get; private set; } = null!;

    /// <summary><c>&lt;understand-text-op-tail&gt;</c></summary>
    public Nonterminal UnderstandTextOpTail { get; private set; } = null!;

    /// <summary><c>&lt;understand-text-entry&gt;</c></summary>
    public Nonterminal UnderstandTextEntry { get; private set; } = null!;

    /// <summary><c>&lt;understand-as-this&gt;</c></summary>
    public Nonterminal UnderstandAsThis { get; private set; } = null!;

    /// <summary><c>&lt;understand-ref&gt;</c></summary>
    public Nonterminal UnderstandRef { get; private set; } = null!;

    /// <summary><c>&lt;understand-command-op&gt;</c></summary>
    public Nonterminal UnderstandCommandOp { get; private set; } = null!;

    /// <summary><c>&lt;understand-prop-op&gt;</c></summary>
    public Nonterminal UnderstandPropOp { get; private set; } = null!;

    /// <summary><c>&lt;understand-prop-op-uncond&gt;</c></summary>
    public Nonterminal UnderstandPropOpUncond { get; private set; } = null!;

    /// <summary><c>&lt;understand-prop-ref&gt;</c></summary>
    public Nonterminal UnderstandPropRef { get; private set; } = null!;

    /// <summary><c>&lt;understand-condition&gt;</c></summary>
    public Nonterminal UnderstandCondition { get; private set; } = null!;

    /// <summary><c>&lt;grammar-token-breaking&gt;</c></summary>
    public Nonterminal GrammarTokenBreaking { get; private set; } = null!;

    /// <summary><c>&lt;grammar-token&gt;</c></summary>
    public Nonterminal GrammarToken { get; private set; } = null!;

    /// <summary><c>&lt;standard-grammar-token&gt;</c></summary>
    public Nonterminal StandardGrammarToken { get; private set; } = null!;

    /// <summary><c>&lt;named-grammar-token&gt;</c></summary>
    public Nonterminal NamedGrammarToken { get; private set; } = null!;

    /// <summary><c>&lt;notable-dialogue-properties&gt;</c></summary>
    public Nonterminal NotableDialogueProperties { get; private set; } = null!;

    /// <summary><c>&lt;notable-dialogue-activities&gt;</c></summary>
    public Nonterminal NotableDialogueActivities { get; private set; } = null!;

    /// <summary><c>&lt;dialogue-beat-clause&gt;</c></summary>
    public Nonterminal DialogueBeatClause { get; private set; } = null!;

    /// <summary><c>&lt;dialogue-beat-starting-name&gt;</c></summary>
    public Nonterminal DialogueBeatStartingName { get; private set; } = null!;

    /// <summary><c>&lt;dialogue-beat-name-construction&gt;</c></summary>
    public Nonterminal DialogueBeatNameConstruction { get; private set; } = null!;

    /// <summary><c>&lt;dialogue-is-narration&gt;</c></summary>
    public Nonterminal DialogueIsNarration { get; private set; } = null!;

    /// <summary><c>&lt;dialogue-line-clause&gt;</c></summary>
    public Nonterminal DialogueLineClause { get; private set; } = null!;

    /// <summary><c>&lt;speaker-description&gt;</c></summary>
    public Nonterminal SpeakerDescription { get; private set; } = null!;

    /// <summary><c>&lt;dialogue-choice-clause&gt;</c></summary>
    public Nonterminal DialogueChoiceClause { get; private set; } = null!;

    /// <summary><c>&lt;dialogue-selection&gt;</c></summary>
    public Nonterminal DialogueSelection { get; private set; } = null!;

    /// <summary><c>&lt;performance-style-name-convention&gt;</c></summary>
    public Nonterminal PerformanceStyleNameConvention { get; private set; } = null!;

    /// <summary><c>&lt;notable-performance-styles&gt;</c></summary>
    public Nonterminal NotablePerformanceStyles { get; private set; } = null!;

    /// <summary><c>&lt;action-name-construction&gt;</c></summary>
    public Nonterminal ActionNameConstruction { get; private set; } = null!;

    /// <summary><c>&lt;action-rulebook-construction&gt;</c></summary>
    public Nonterminal ActionRulebookConstruction { get; private set; } = null!;

    /// <summary><c>&lt;action-name&gt;</c></summary>
    public Nonterminal ActionName { get; private set; } = null!;

    /// <summary><c>&lt;action-optional-trailing-prepositions&gt;</c></summary>
    public Nonterminal ActionOptionalTrailingPrepositions { get; private set; } = null!;

    /// <summary><c>&lt;named-action-pattern&gt;</c></summary>
    public Nonterminal NamedActionPattern { get; private set; } = null!;

    /// <summary><c>&lt;notable-player-variables&gt;</c></summary>
    public Nonterminal NotablePlayerVariables { get; private set; } = null!;

    /// <summary><c>&lt;notable-player-instances&gt;</c></summary>
    public Nonterminal NotablePlayerInstances { get; private set; } = null!;

    /// <summary><c>&lt;implicit-player-relationship&gt;</c></summary>
    public Nonterminal ImplicitPlayerRelationship { get; private set; } = null!;

    /// <summary><c>&lt;notable-device-kinds&gt;</c></summary>
    public Nonterminal NotableDeviceKinds { get; private set; } = null!;

    /// <summary><c>&lt;notable-scoring-variables&gt;</c></summary>
    public Nonterminal NotableScoringVariables { get; private set; } = null!;

    /// <summary><c>&lt;rankings-table-name&gt;</c></summary>
    public Nonterminal RankingsTableName { get; private set; } = null!;

    /// <summary><c>&lt;action-variable&gt;</c></summary>
    public Nonterminal ActionVariable { get; private set; } = null!;

    /// <summary><c>&lt;action-variable-name&gt;</c></summary>
    public Nonterminal ActionVariableName { get; private set; } = null!;

    /// <summary><c>&lt;action-operand&gt;</c></summary>
    public Nonterminal ActionOperand { get; private set; } = null!;

    /// <summary><c>&lt;understanding-action-irregular-operand&gt;</c></summary>
    public Nonterminal UnderstandingActionIrregularOperand { get; private set; } = null!;

    /// <summary><c>&lt;perform-ap-test&gt;</c></summary>
    public Nonterminal PerformApTest { get; private set; } = null!;

    /// <summary><c>&lt;test-ap&gt;</c></summary>
    public Nonterminal TestAp { get; private set; } = null!;

    /// <summary><c>&lt;test-register&gt;</c></summary>
    public Nonterminal TestRegister { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        EpisodeSentenceSubject = nts.RegisterNonterminal("<episode-sentence-subject>", EpisodeSentenceSubjectC);
        EpisodeSentenceObject = nts.RegisterNonterminal("<episode-sentence-object>", EpisodeSentenceObjectC);
        NotableBibliographicVariables = nts.RegisterNonterminal("<notable-bibliographic-variables>", NotableBibliographicVariablesC);
        ReleaseSentenceObject = nts.RegisterNonterminal("<release-sentence-object>", ReleaseSentenceObjectC);
        PrivacyIndicator = nts.RegisterNonterminal("<privacy-indicator>", PrivacyIndicatorC);
        ExposedInnards = nts.RegisterNonterminal("<exposed-innards>", ExposedInnardsC);
        NotableSpatialKinds = nts.RegisterNonterminal("<notable-spatial-kinds>", NotableSpatialKindsC);
        NotableSpatialProperties = nts.RegisterNonterminal("<notable-spatial-properties>", NotableSpatialPropertiesC);
        SpatialSpecifyingNouns = nts.RegisterNonterminal("<spatial-specifying-nouns>", SpatialSpecifyingNounsC);
        NotableSpatialNounPhrases = nts.RegisterNonterminal("<notable-spatial-noun-phrases>", NotableSpatialNounPhrasesC);
        ImpliedRoomName = nts.RegisterNonterminal("<implied-room-name>", ImpliedRoomNameC);
        NotableBackdropsKinds = nts.RegisterNonterminal("<notable-backdrops-kinds>", NotableBackdropsKindsC);
        NotableBackdropsProperties = nts.RegisterNonterminal("<notable-backdrops-properties>", NotableBackdropsPropertiesC);
        NotableBackdropsNounPhrases = nts.RegisterNonterminal("<notable-backdrops-noun-phrases>", NotableBackdropsNounPhrasesC);
        NotableRegionsKinds = nts.RegisterNonterminal("<notable-regions-kinds>", NotableRegionsKindsC);
        NotableRegionsProperties = nts.RegisterNonterminal("<notable-regions-properties>", NotableRegionsPropertiesC);
        NotableMapKinds = nts.RegisterNonterminal("<notable-map-kinds>", NotableMapKindsC);
        NotableMapDirections = nts.RegisterNonterminal("<notable-map-directions>", NotableMapDirectionsC);
        NotableMapProperties = nts.RegisterNonterminal("<notable-map-properties>", NotableMapPropertiesC);
        NotableMapNounPhrases = nts.RegisterNonterminal("<notable-map-noun-phrases>", NotableMapNounPhrasesC);
        MappingRelationConstruction = nts.RegisterNonterminal("<mapping-relation-construction>", MappingRelationConstructionC);
        MappingPrepositionConstruction = nts.RegisterNonterminal("<mapping-preposition-construction>", MappingPrepositionConstructionC);
        NotableDirections = nts.RegisterNonterminal("<notable-directions>", NotableDirectionsC);
        EventRulePreamble = nts.RegisterNonterminal("<event-rule-preamble>", EventRulePreambleC);
        NotableSceneProperties = nts.RegisterNonterminal("<notable-scene-properties>", NotableScenePropertiesC);
        NotableScenes = nts.RegisterNonterminal("<notable-scenes>", NotableScenesC);
        SceneEndsSentenceSubject = nts.RegisterNonterminal("<scene-ends-sentence-subject>", SceneEndsSentenceSubjectC);
        SceneEndsSentenceAdverb = nts.RegisterNonterminal("<scene-ends-sentence-adverb>", SceneEndsSentenceAdverbC);
        SceneEndsSentenceObject = nts.RegisterNonterminal("<scene-ends-sentence-object>", SceneEndsSentenceObjectC);
        SceneName = nts.RegisterNonterminal("<scene-name>", SceneNameC);
        SceneNameUnarticled = nts.RegisterNonterminal("<scene-name-unarticled>", SceneNameUnarticledC);
        SceneEndName = nts.InternalNonterminal("<scene-end-name>", SceneEndNameR, 1, Inf);
        SceneEndNameCreating = nts.InternalNonterminal("<scene-end-name-creating>", SceneEndNameCreatingR, 1, Inf);
        SSceneDescription = nts.RegisterNonterminal("<s-scene-description>", SSceneDescriptionC);
        DirectionName = nts.RegisterNonterminal("<direction-name>", DirectionNameC);
        IndexMapSentenceSubject = nts.RegisterNonterminal("<index-map-sentence-subject>", IndexMapSentenceSubjectC);
        MapPositioning = nts.RegisterNonterminal("<map-positioning>", MapPositioningC);
        MapSetting = nts.RegisterNonterminal("<map-setting>", MapSettingC);
        MapSettingScope = nts.RegisterNonterminal("<map-setting-scope>", MapSettingScopeC);
        MapSettingScopeUnarticled = nts.RegisterNonterminal("<map-setting-scope-unarticled>", MapSettingScopeUnarticledC);
        MapParameter = nts.InternalNonterminal("<map-parameter>", MapParameterR, 1, Inf);
        MapSettingValue = nts.RegisterNonterminal("<map-setting-value>", MapSettingValueC);
        MapSettingBoolean = nts.RegisterNonterminal("<map-setting-boolean>", MapSettingBooleanC);
        MapOffset = nts.InternalNonterminal("<map-offset>", MapOffsetR, 1, 1);
        MapRubric = nts.RegisterNonterminal("<map-rubric>", MapRubricC);
        WaitingAction = nts.RegisterNonterminal("<waiting-action>", WaitingActionC);
        NewActionSentenceObject = nts.RegisterNonterminal("<new-action-sentence-object>", NewActionSentenceObjectC);
        NewActionSentenceObjectUnarticled = nts.RegisterNonterminal("<new-action-sentence-object-unarticled>", NewActionSentenceObjectUnarticledC);
        NounphraseActionable = nts.RegisterNonterminal("<nounphrase-actionable>", NounphraseActionableC);
        VariableCreationTail = nts.RegisterNonterminal("<variable-creation-tail>", VariableCreationTailC);
        ActionSentenceSubject = nts.RegisterNonterminal("<action-sentence-subject>", ActionSentenceSubjectC);
        ActionSentenceObject = nts.RegisterNonterminal("<action-sentence-object>", ActionSentenceObjectC);
        ActionClauses = nts.RegisterNonterminal("<action-clauses>", ActionClausesC);
        ActionClauseTerminated = nts.RegisterNonterminal("<action-clause-terminated>", ActionClauseTerminatedC);
        ActionClause = nts.RegisterNonterminal("<action-clause>", ActionClauseC);
        ActionApplications = nts.RegisterNonterminal("<action-applications>", ActionApplicationsC);
        ActReq = nts.RegisterNonterminal("<act-req>", ActReqC);
        ActReqInner = nts.RegisterNonterminal("<act-req-inner>", ActReqInnerC);
        ActionAccess = nts.RegisterNonterminal("<action-access>", ActionAccessC);
        ActionClausesDiagnosing = nts.RegisterNonterminal("<action-clauses-diagnosing>", ActionClausesDiagnosingC);
        ActionClauseDiagnosingTerminated = nts.RegisterNonterminal("<action-clause-diagnosing-terminated>", ActionClauseDiagnosingTerminatedC);
        ActionClauseDiagnosing = nts.RegisterNonterminal("<action-clause-diagnosing>", ActionClauseDiagnosingC);
        ActionApplicationsDiagnosing = nts.RegisterNonterminal("<action-applications-diagnosing>", ActionApplicationsDiagnosingC);
        ActionList = nts.RegisterNonterminal("<action-list>", ActionListC);
        ExcludedList = nts.RegisterNonterminal("<excluded-list>", ExcludedListC);
        MinimalCommonToText = nts.RegisterNonterminal("<minimal-common-to-text>", MinimalCommonToTextC);
        Anl = nts.RegisterNonterminal("<anl>", AnlC);
        AnlTail = nts.RegisterNonterminal("<anl-tail>", AnlTailC);
        AnlEntry = nts.RegisterNonterminal("<anl-entry>", AnlEntryC);
        NamedActionPatternTailed = nts.InternalNonterminal("<named-action-pattern-tailed>", NamedActionPatternTailedR, 1, Inf);
        AnlEntryWithAction = nts.InternalNonterminal("<anl-entry-with-action>", AnlEntryWithActionR, 1, Inf);
        TextPrecludingDivergence = nts.RegisterNonterminal("<text-precluding-divergence>", TextPrecludingDivergenceC);
        DetonateAtDivergencePoints = nts.RegisterNonterminal("<detonate-at-divergence-points>", DetonateAtDivergencePointsC);
        ClauseOpening = nts.InternalNonterminal("<clause-opening>", ClauseOpeningR, 1, Inf, voracious: true);
        IfCanOmitTrying = nts.InternalNonterminal("<if-can-omit-trying>", IfCanOmitTryingR, 0, 0);
        IfNonconstantActionContext = nts.InternalNonterminal("<if-nonconstant-action-context>", IfNonconstantActionContextR, 0, 0);
        SApParameter = nts.RegisterNonterminal("<s-ap-parameter>", SApParameterC);
        SActionPatternAsValue = nts.InternalNonterminal("<s-action-pattern-as-value>", SActionPatternAsValueR, 1, Inf);
        SActionPatternAsCondition = nts.RegisterNonterminal("<s-action-pattern-as-condition>", SActionPatternAsConditionC);
        SActionPatternAsNegatedCondition = nts.RegisterNonterminal("<s-action-pattern-as-negated-condition>", SActionPatternAsNegatedConditionC);
        SPastActionPatternAsCondition = nts.RegisterNonterminal("<s-past-action-pattern-as-condition>", SPastActionPatternAsConditionC);
        SPastActionPatternAsNegatedCondition = nts.RegisterNonterminal("<s-past-action-pattern-as-negated-condition>", SPastActionPatternAsNegatedConditionC);
        ActionPattern = nts.RegisterNonterminal("<action-pattern>", ActionPatternC);
        WeAreActionPattern = nts.RegisterNonterminal("<we-are-action-pattern>", WeAreActionPatternC);
        ActionPatternNegated = nts.RegisterNonterminal("<action-pattern-negated>", ActionPatternNegatedC);
        ActionPatternPast = nts.RegisterNonterminal("<action-pattern-past>", ActionPatternPastC);
        ActionPatternPastNegated = nts.RegisterNonterminal("<action-pattern-past-negated>", ActionPatternPastNegatedC);
        ActorDescription = nts.InternalNonterminal("<actor-description>", ActorDescriptionR, 1, Inf, voracious: true);
        ApThreePresent = nts.InternalNonterminal("<ap-three-present>", ApThreePresentR, 1, Inf);
        ApThreePast = nts.InternalNonterminal("<ap-three-past>", ApThreePastR, 1, Inf);
        ApFourPronominal = nts.RegisterNonterminal("<ap-four-pronominal>", ApFourPronominalC);
        ApFive = nts.RegisterNonterminal("<ap-five>", ApFiveC);
        ApFiveCondition = nts.InternalNonterminal("<ap-five-condition>", ApFiveConditionR, 1, Inf);
        ApSix = nts.InternalNonterminal("<ap-six>", ApSixR, 1, Inf);
        GoingAction = nts.RegisterNonterminal("<going-action>", GoingActionC);
        GoingActionIrregularOperand = nts.RegisterNonterminal("<going-action-irregular-operand>", GoingActionIrregularOperandC);
        NotableParsingVariables = nts.RegisterNonterminal("<notable-parsing-variables>", NotableParsingVariablesC);
        UnderstandSentenceSp = nts.RegisterNonterminal("<understand-sentence-sp>", UnderstandSentenceSpC);
        UnderstandRegList = nts.RegisterNonterminal("<understand-reg-list>", UnderstandRegListC);
        UnderstandRegTail = nts.RegisterNonterminal("<understand-reg-tail>", UnderstandRegTailC);
        UnderstandRegEntry = nts.RegisterNonterminal("<understand-reg-entry>", UnderstandRegEntryC);
        UnderstandPropList = nts.RegisterNonterminal("<understand-prop-list>", UnderstandPropListC);
        UnderstandPropTail = nts.RegisterNonterminal("<understand-prop-tail>", UnderstandPropTailC);
        UnderstandPropEntry = nts.RegisterNonterminal("<understand-prop-entry>", UnderstandPropEntryC);
        UnderstandTextOp = nts.RegisterNonterminal("<understand-text-op>", UnderstandTextOpC);
        UnderstandTextOpUncond = nts.RegisterNonterminal("<understand-text-op-uncond>", UnderstandTextOpUncondC);
        UnderstandTextOpTail = nts.RegisterNonterminal("<understand-text-op-tail>", UnderstandTextOpTailC);
        UnderstandTextEntry = nts.RegisterNonterminal("<understand-text-entry>", UnderstandTextEntryC);
        UnderstandAsThis = nts.RegisterNonterminal("<understand-as-this>", UnderstandAsThisC);
        UnderstandRef = nts.RegisterNonterminal("<understand-ref>", UnderstandRefC);
        UnderstandCommandOp = nts.RegisterNonterminal("<understand-command-op>", UnderstandCommandOpC);
        UnderstandPropOp = nts.RegisterNonterminal("<understand-prop-op>", UnderstandPropOpC);
        UnderstandPropOpUncond = nts.RegisterNonterminal("<understand-prop-op-uncond>", UnderstandPropOpUncondC);
        UnderstandPropRef = nts.RegisterNonterminal("<understand-prop-ref>", UnderstandPropRefC);
        UnderstandCondition = nts.RegisterNonterminal("<understand-condition>", UnderstandConditionC);
        GrammarTokenBreaking = nts.RegisterNonterminal("<grammar-token-breaking>", GrammarTokenBreakingC);
        GrammarToken = nts.RegisterNonterminal("<grammar-token>", GrammarTokenC);
        StandardGrammarToken = nts.RegisterNonterminal("<standard-grammar-token>", StandardGrammarTokenC);
        NamedGrammarToken = nts.InternalNonterminal("<named-grammar-token>", NamedGrammarTokenR, 1, Inf);
        NotableDialogueProperties = nts.RegisterNonterminal("<notable-dialogue-properties>", NotableDialoguePropertiesC);
        NotableDialogueActivities = nts.RegisterNonterminal("<notable-dialogue-activities>", NotableDialogueActivitiesC);
        DialogueBeatClause = nts.RegisterNonterminal("<dialogue-beat-clause>", DialogueBeatClauseC);
        DialogueBeatStartingName = nts.RegisterNonterminal("<dialogue-beat-starting-name>", DialogueBeatStartingNameC);
        DialogueBeatNameConstruction = nts.RegisterNonterminal("<dialogue-beat-name-construction>", DialogueBeatNameConstructionC);
        DialogueIsNarration = nts.RegisterNonterminal("<dialogue-is-narration>", DialogueIsNarrationC);
        DialogueLineClause = nts.RegisterNonterminal("<dialogue-line-clause>", DialogueLineClauseC);
        SpeakerDescription = nts.RegisterNonterminal("<speaker-description>", SpeakerDescriptionC);
        DialogueChoiceClause = nts.RegisterNonterminal("<dialogue-choice-clause>", DialogueChoiceClauseC);
        DialogueSelection = nts.RegisterNonterminal("<dialogue-selection>", DialogueSelectionC);
        PerformanceStyleNameConvention = nts.RegisterNonterminal("<performance-style-name-convention>", PerformanceStyleNameConventionC);
        NotablePerformanceStyles = nts.RegisterNonterminal("<notable-performance-styles>", NotablePerformanceStylesC);
        ActionNameConstruction = nts.RegisterNonterminal("<action-name-construction>", ActionNameConstructionC);
        ActionRulebookConstruction = nts.RegisterNonterminal("<action-rulebook-construction>", ActionRulebookConstructionC);
        ActionName = nts.InternalNonterminal("<action-name>", ActionNameR, 1, Inf);
        ActionOptionalTrailingPrepositions = nts.RegisterNonterminal("<action-optional-trailing-prepositions>", ActionOptionalTrailingPrepositionsC);
        NamedActionPattern = nts.InternalNonterminal("<named-action-pattern>", NamedActionPatternR, 1, Inf);
        NotablePlayerVariables = nts.RegisterNonterminal("<notable-player-variables>", NotablePlayerVariablesC);
        NotablePlayerInstances = nts.RegisterNonterminal("<notable-player-instances>", NotablePlayerInstancesC);
        ImplicitPlayerRelationship = nts.RegisterNonterminal("<implicit-player-relationship>", ImplicitPlayerRelationshipC);
        NotableDeviceKinds = nts.RegisterNonterminal("<notable-device-kinds>", NotableDeviceKindsC);
        NotableScoringVariables = nts.RegisterNonterminal("<notable-scoring-variables>", NotableScoringVariablesC);
        RankingsTableName = nts.RegisterNonterminal("<rankings-table-name>", RankingsTableNameC);
        ActionVariable = nts.RegisterNonterminal("<action-variable>", ActionVariableC);
        ActionVariableName = nts.RegisterNonterminal("<action-variable-name>", ActionVariableNameC);
        ActionOperand = nts.RegisterNonterminal("<action-operand>", ActionOperandC);
        UnderstandingActionIrregularOperand = nts.RegisterNonterminal("<understanding-action-irregular-operand>", UnderstandingActionIrregularOperandC);
        PerformApTest = nts.RegisterNonterminal("<perform-ap-test>", PerformApTestC);
        TestAp = nts.RegisterNonterminal("<test-ap>", TestApC);
        TestRegister = nts.RegisterNonterminal("<test-register>", TestRegisterC);
    }
}
