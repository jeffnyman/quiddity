// Ported from Inform 7, runtime module: Chapter 2/Hierarchy.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Compiler.Runtime.RuntimeModule;

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public const int MaxHRequirementsDepth = 10; // MAX_H_REQUIREMENTS_DEPTH
    public const int BogusHap = 0; // BOGUS_HAP
    public const int I7VersionNumberHl = 317; // I7_VERSION_NUMBER_HL
    public const int I7FullVersionNumberHl = 318; // I7_FULL_VERSION_NUMBER_HL
    public const int VmMdHl = 319; // VM_MD_HL
    public const int VmIconMdHl = 320; // VM_ICON_MD_HL
    public const int LanguageElementsUsedMdHl = 321; // LANGUAGE_ELEMENTS_USED_MD_HL
    public const int LanguageElementsNotUsedMdHl = 322; // LANGUAGE_ELEMENTS_NOT_USED_MD_HL
    public const int MemoryEconomyMdHl = 323; // MEMORY_ECONOMY_MD_HL
    public const int MaxIndexedFiguresHl = 324; // MAX_INDEXED_FIGURES_HL
    public const int CopyrightLicencesHl = 325; // COPYRIGHT_LICENCES_HL
    public const int NoTestScenariosHl = 326; // NO_TEST_SCENARIOS_HL
    public const int MemoryHeapSizeHl = 327; // MEMORY_HEAP_SIZE_HL
    public const int LocalparkingHl = 328; // LOCALPARKING_HL
    public const int RngSeedAtStartOfPlayHl = 329; // RNG_SEED_AT_START_OF_PLAY_HL
    public const int MaxFrameSizeNeededHl = 330; // MAX_FRAME_SIZE_NEEDED_HL
    public const int SubmainHl = 331; // SUBMAIN_HL
    public const int AfterActionHookHl = 332; // AFTER_ACTION_HOOK_HL
    public const int HeadingsHap = 1; // HEADINGS_HAP
    public const int HeadingIndexableMdHl = 333; // HEADING_INDEXABLE_MD_HL
    public const int HeadingTextMdHl = 334; // HEADING_TEXT_MD_HL
    public const int HeadingPartsMdHl = 335; // HEADING_PARTS_MD_HL
    public const int HeadingPart1MdHl = 336; // HEADING_PART1_MD_HL
    public const int HeadingPart2MdHl = 337; // HEADING_PART2_MD_HL
    public const int HeadingPart3MdHl = 338; // HEADING_PART3_MD_HL
    public const int HeadingAtMdHl = 339; // HEADING_AT_MD_HL
    public const int HeadingLevelMdHl = 340; // HEADING_LEVEL_MD_HL
    public const int HeadingIndentationMdHl = 341; // HEADING_INDENTATION_MD_HL
    public const int HeadingWordCountMdHl = 342; // HEADING_WORD_COUNT_MD_HL
    public const int HeadingSummaryMdHl = 343; // HEADING_SUMMARY_MD_HL
    public const int HeadingIdHl = 344; // HEADING_ID_HL
    public const int RtpsHap = 2; // RTPS_HAP
    public const int RtpSourceHl = 345; // RTP_SOURCE_HL
    public const int DebuggingAspectsHap = 3; // DEBUGGING_ASPECTS_HAP
    public const int DebuggingAspectNameMdHl = 346; // DEBUGGING_ASPECT_NAME_MD_HL
    public const int DebuggingAspectUsedMdHl = 347; // DEBUGGING_ASPECT_USED_MD_HL
    public const int ExtCategoryMdHl = 348; // EXT_CATEGORY_MD_HL
    public const int ExtAtMdHl = 349; // EXT_AT_MD_HL
    public const int ExtTitleMdHl = 350; // EXT_TITLE_MD_HL
    public const int ExtAuthorMdHl = 351; // EXT_AUTHOR_MD_HL
    public const int ExtVersionMdHl = 352; // EXT_VERSION_MD_HL
    public const int ExtCreditMdHl = 353; // EXT_CREDIT_MD_HL
    public const int ExtExtraCreditMdHl = 354; // EXT_EXTRA_CREDIT_MD_HL
    public const int ExtModestyMdHl = 355; // EXT_MODESTY_MD_HL
    public const int ExtWordCountMdHl = 356; // EXT_WORD_COUNT_MD_HL
    public const int ExtIncludedAtMdHl = 357; // EXT_INCLUDED_AT_MD_HL
    public const int ExtIncludedByMdHl = 358; // EXT_INCLUDED_BY_MD_HL
    public const int ExtAutoIncludedMdHl = 359; // EXT_AUTO_INCLUDED_MD_HL
    public const int ExtStandardMdHl = 360; // EXT_STANDARD_MD_HL
    public const int ExtensionIdHl = 361; // EXTENSION_ID_HL
    public const int ActionsHap = 4; // ACTIONS_HAP
    public const int ActionNameMdHl = 362; // ACTION_NAME_MD_HL
    public const int ActionDisplayNameMdHl = 363; // ACTION_DISPLAY_NAME_MD_HL
    public const int ActionPastNameMdHl = 364; // ACTION_PAST_NAME_MD_HL
    public const int ActionAtMdHl = 365; // ACTION_AT_MD_HL
    public const int ActionVarcMdHl = 366; // ACTION_VARC_MD_HL
    public const int DebugActionMdHl = 367; // DEBUG_ACTION_MD_HL
    public const int ActionDsharpMdHl = 368; // ACTION_DSHARP_MD_HL
    public const int NoCodingMdHl = 369; // NO_CODING_MD_HL
    public const int OutOfWorldMdHl = 370; // OUT_OF_WORLD_MD_HL
    public const int RequiresLightMdHl = 371; // REQUIRES_LIGHT_MD_HL
    public const int CanHaveNounMdHl = 372; // CAN_HAVE_NOUN_MD_HL
    public const int CanHaveSecondMdHl = 373; // CAN_HAVE_SECOND_MD_HL
    public const int NounAccessMdHl = 374; // NOUN_ACCESS_MD_HL
    public const int SecondAccessMdHl = 375; // SECOND_ACCESS_MD_HL
    public const int NounKindMdHl = 376; // NOUN_KIND_MD_HL
    public const int SecondKindMdHl = 377; // SECOND_KIND_MD_HL
    public const int ActionCheckMdHl = 378; // ACTION_CHECK_MD_HL
    public const int ActionCarryOutMdHl = 379; // ACTION_CARRY_OUT_MD_HL
    public const int ActionReportMdHl = 380; // ACTION_REPORT_MD_HL
    public const int ActionIndexHeadingMdHl = 381; // ACTION_INDEX_HEADING_MD_HL
    public const int ActionIndexSubheadingMdHl = 382; // ACTION_INDEX_SUBHEADING_MD_HL
    public const int ActionSpecificationMdHl = 383; // ACTION_SPECIFICATION_MD_HL
    public const int ActionDescriptionMdHl = 384; // ACTION_DESCRIPTION_MD_HL
    public const int ActionIdHl = 385; // ACTION_ID_HL
    public const int ActionBaseNameHl = 386; // ACTION_BASE_NAME_HL
    public const int WaitHl = 387; // WAIT_HL
    public const int TranslatedBaseNameHl = 388; // TRANSLATED_BASE_NAME_HL
    public const int DoubleSharpNameHl = 389; // DOUBLE_SHARP_NAME_HL
    public const int PerformFnHl = 390; // PERFORM_FN_HL
    public const int DebugActionFnHl = 391; // DEBUG_ACTION_FN_HL
    public const int CheckRbHl = 392; // CHECK_RB_HL
    public const int CarryOutRbHl = 393; // CARRY_OUT_RB_HL
    public const int ReportRbHl = 394; // REPORT_RB_HL
    public const int ActionShvIdHl = 395; // ACTION_SHV_ID_HL
    public const int ActionStvCreatorFnHl = 396; // ACTION_STV_CREATOR_FN_HL
    public const int CgLinesProducingHap = 5; // CG_LINES_PRODUCING_HAP
    public const int CgLineProducingMdHl = 397; // CG_LINE_PRODUCING_MD_HL
    public const int ActionVariablesHap = 6; // ACTION_VARIABLES_HAP
    public const int ActionVarNameMdHl = 398; // ACTION_VAR_NAME_MD_HL
    public const int ActionVarAtMdHl = 399; // ACTION_VAR_AT_MD_HL
    public const int ActionVarDocumentationMdHl = 400; // ACTION_VAR_DOCUMENTATION_MD_HL
    public const int ActionVarKindMdHl = 401; // ACTION_VAR_KIND_MD_HL
    public const int NamedActionPatternsHap = 7; // NAMED_ACTION_PATTERNS_HAP
    public const int NapFnHl = 402; // NAP_FN_HL
    public const int NapNameMdHl = 403; // NAP_NAME_MD_HL
    public const int NapAtMdHl = 404; // NAP_AT_MD_HL
    public const int NamedActionEntriesHap = 8; // NAMED_ACTION_ENTRIES_HAP
    public const int NapeTextMdHl = 405; // NAPE_TEXT_MD_HL
    public const int NapeAtMdHl = 406; // NAPE_AT_MD_HL
    public const int ActivitiesHap = 9; // ACTIVITIES_HAP
    public const int ActivityNameMdHl = 407; // ACTIVITY_NAME_MD_HL
    public const int ActivityAtMdHl = 408; // ACTIVITY_AT_MD_HL
    public const int ActivityVarCreatorMdHl = 409; // ACTIVITY_VAR_CREATOR_MD_HL
    public const int ActivityBeforeMdHl = 410; // ACTIVITY_BEFORE_MD_HL
    public const int ActivityForMdHl = 411; // ACTIVITY_FOR_MD_HL
    public const int ActivityAfterMdHl = 412; // ACTIVITY_AFTER_MD_HL
    public const int ActivityUfaMdHl = 413; // ACTIVITY_UFA_MD_HL
    public const int ActivityHidMdHl = 414; // ACTIVITY_HID_MD_HL
    public const int ActivityIndexIdMdHl = 415; // ACTIVITY_INDEX_ID_MD_HL
    public const int ActivityDocumentationMdHl = 416; // ACTIVITY_DOCUMENTATION_MD_HL
    public const int ActivityXrefsHap = 10; // ACTIVITY_XREFS_HAP
    public const int XrefTextMdHl = 417; // XREF_TEXT_MD_HL
    public const int XrefAtMdHl = 418; // XREF_AT_MD_HL
    public const int ActivityIdHl = 419; // ACTIVITY_ID_HL
    public const int ActivityValueHl = 420; // ACTIVITY_VALUE_HL
    public const int ActivityBeforeRbHl = 421; // ACTIVITY_BEFORE_RB_HL
    public const int ActivityForRbHl = 422; // ACTIVITY_FOR_RB_HL
    public const int ActivityAfterRbHl = 423; // ACTIVITY_AFTER_RB_HL
    public const int ActivityEmptyMdHl = 424; // ACTIVITY_EMPTY_MD_HL
    public const int ActivityShvIdHl = 425; // ACTIVITY_SHV_ID_HL
    public const int ActivityVarcFnHl = 426; // ACTIVITY_VARC_FN_HL
    public const int AdjectivesHap = 11; // ADJECTIVES_HAP
    public const int AdjectiveHl = 427; // ADJECTIVE_HL
    public const int AdjectiveTextMdHl = 428; // ADJECTIVE_TEXT_MD_HL
    public const int AdjectiveIndexMdHl = 429; // ADJECTIVE_INDEX_MD_HL
    public const int MeasurementsHap = 12; // MEASUREMENTS_HAP
    public const int MeasurementFnHl = 430; // MEASUREMENT_FN_HL
    public const int AdjectivePhrasesHap = 13; // ADJECTIVE_PHRASES_HAP
    public const int DefinitionFnHl = 431; // DEFINITION_FN_HL
    public const int AdjectiveTasksHap = 14; // ADJECTIVE_TASKS_HAP
    public const int TaskFnHl = 432; // TASK_FN_HL
    public const int UuidArrayHl = 433; // UUID_ARRAY_HL
    public const int StoryHl = 434; // STORY_HL
    public const int HeadlineHl = 435; // HEADLINE_HL
    public const int StoryAuthorHl = 436; // STORY_AUTHOR_HL
    public const int ReleaseHl = 437; // RELEASE_HL
    public const int SerialHl = 438; // SERIAL_HL
    public const int IfidMdHl = 439; // IFID_MD_HL
    public const int StoryMdHl = 440; // STORY_MD_HL
    public const int HeadlineMdHl = 441; // HEADLINE_MD_HL
    public const int GenreMdHl = 442; // GENRE_MD_HL
    public const int AuthorMdHl = 443; // AUTHOR_MD_HL
    public const int ReleaseMdHl = 444; // RELEASE_MD_HL
    public const int StoryVersionMdHl = 445; // STORY_VERSION_MD_HL
    public const int SerialMdHl = 446; // SERIAL_MD_HL
    public const int LanguageMdHl = 447; // LANGUAGE_MD_HL
    public const int DescriptionMdHl = 448; // DESCRIPTION_MD_HL
    public const int LicenceMdHl = 449; // LICENCE_MD_HL
    public const int CopyrightMdHl = 450; // COPYRIGHT_MD_HL
    public const int OriginUrlMdHl = 451; // ORIGIN_URL_MD_HL
    public const int RightsHistoryMdHl = 452; // RIGHTS_HISTORY_MD_HL
    public const int EpisodeNumberMdHl = 453; // EPISODE_NUMBER_MD_HL
    public const int SeriesNameMdHl = 454; // SERIES_NAME_MD_HL
    public const int YearMdHl = 455; // YEAR_MD_HL
    public const int PastTenseCondsHap = 15; // PAST_TENSE_CONDS_HAP
    public const int PtcIdHl = 456; // PTC_ID_HL
    public const int PtcValueMdHl = 457; // PTC_VALUE_MD_HL
    public const int PtcFnHl = 458; // PTC_FN_HL
    public const int ActionHistoryCondsHap = 16; // ACTION_HISTORY_CONDS_HAP
    public const int AhcIdHl = 459; // AHC_ID_HL
    public const int AhcValueMdHl = 460; // AHC_VALUE_MD_HL
    public const int AhcFnHl = 461; // AHC_FN_HL
    public const int CvMeaningHl = 462; // CV_MEANING_HL
    public const int CvModalHl = 463; // CV_MODAL_HL
    public const int CvNegHl = 464; // CV_NEG_HL
    public const int CvPosHl = 465; // CV_POS_HL
    public const int MverbsHap = 17; // MVERBS_HAP
    public const int MverbNameMdHl = 466; // MVERB_NAME_MD_HL
    public const int MverbAtMdHl = 467; // MVERB_AT_MD_HL
    public const int MverbInfinitiveMdHl = 468; // MVERB_INFINITIVE_MD_HL
    public const int ModalConjugationFnHl = 469; // MODAL_CONJUGATION_FN_HL
    public const int VerbsHap = 18; // VERBS_HAP
    public const int VerbNameMdHl = 470; // VERB_NAME_MD_HL
    public const int VerbAtMdHl = 471; // VERB_AT_MD_HL
    public const int VerbInfinitiveMdHl = 472; // VERB_INFINITIVE_MD_HL
    public const int VerbMeaningMdHl = 473; // VERB_MEANING_MD_HL
    public const int VerbMeaninglessMdHl = 474; // VERB_MEANINGLESS_MD_HL
    public const int VerbPresentMdHl = 475; // VERB_PRESENT_MD_HL
    public const int VerbPastMdHl = 476; // VERB_PAST_MD_HL
    public const int VerbPresentPerfectMdHl = 477; // VERB_PRESENT_PERFECT_MD_HL
    public const int VerbPastPerfectMdHl = 478; // VERB_PAST_PERFECT_MD_HL
    public const int NonmodalConjugationFnHl = 479; // NONMODAL_CONJUGATION_FN_HL
    public const int VerbFormsHap = 19; // VERB_FORMS_HAP
    public const int FormValueMdHl = 480; // FORM_VALUE_MD_HL
    public const int FormSortingMdHl = 481; // FORM_SORTING_MD_HL
    public const int FormFnHl = 482; // FORM_FN_HL
    public const int ConjugationFnHl = 483; // CONJUGATION_FN_HL
    public const int PrepositionsHap = 20; // PREPOSITIONS_HAP
    public const int PrepositionNameMdHl = 484; // PREPOSITION_NAME_MD_HL
    public const int PrepositionAtMdHl = 485; // PREPOSITION_AT_MD_HL
    public const int EquationsHap = 21; // EQUATIONS_HAP
    public const int IdentifierFnHl = 486; // IDENTIFIER_FN_HL
    public const int EquationNameMdHl = 487; // EQUATION_NAME_MD_HL
    public const int EquationTextMdHl = 488; // EQUATION_TEXT_MD_HL
    public const int EquationAtMdHl = 489; // EQUATION_AT_MD_HL
    public const int ExternalFilesHap = 22; // EXTERNAL_FILES_HAP
    public const int FileHl = 490; // FILE_HL
    public const int IfidHl = 491; // IFID_HL
    public const int CondTokensHap = 23; // COND_TOKENS_HAP
    public const int ConditionalTokenFnHl = 492; // CONDITIONAL_TOKEN_FN_HL
    public const int TestsHap = 24; // TESTS_HAP
    public const int ScriptHl = 493; // SCRIPT_HL
    public const int TestMdHl = 494; // TEST_MD_HL
    public const int TestNameMdHl = 495; // TEST_NAME_MD_HL
    public const int TestLengthMdHl = 496; // TEST_LENGTH_MD_HL
    public const int RequirementsHl = 497; // REQUIREMENTS_HL
    public const int MistakesHap = 25; // MISTAKES_HAP
    public const int MistakeFnHl = 498; // MISTAKE_FN_HL
    public const int NounFiltersHap = 26; // NOUN_FILTERS_HAP
    public const int NounFilterFnHl = 499; // NOUN_FILTER_FN_HL
    public const int ParseNamesHap = 27; // PARSE_NAMES_HAP
    public const int ParseNameFnHl = 500; // PARSE_NAME_FN_HL
    public const int ScopeFiltersHap = 28; // SCOPE_FILTERS_HAP
    public const int ScopeFilterFnHl = 501; // SCOPE_FILTER_FN_HL
    public const int SlashTokensHap = 29; // SLASH_TOKENS_HAP
    public const int SlashFnHl = 502; // SLASH_FN_HL
    public const int ReparseCodeHl = 503; // REPARSE_CODE_HL
    public const int DictEntryBytesHl = 504; // DICT_ENTRY_BYTES_HL
    public const int DictWordSizeHl = 505; // DICT_WORD_SIZE_HL
    public const int VerbDirectiveMetaHl = 506; // VERB_DIRECTIVE_META_HL
    public const int VerbDirectiveNounFilterHl = 507; // VERB_DIRECTIVE_NOUN_FILTER_HL
    public const int VerbDirectiveScopeFilterHl = 508; // VERB_DIRECTIVE_SCOPE_FILTER_HL
    public const int VerbDirectiveCreatureHl = 509; // VERB_DIRECTIVE_CREATURE_HL
    public const int VerbDirectiveDividerHl = 510; // VERB_DIRECTIVE_DIVIDER_HL
    public const int VerbDirectiveHeldHl = 511; // VERB_DIRECTIVE_HELD_HL
    public const int VerbDirectiveMultiHl = 512; // VERB_DIRECTIVE_MULTI_HL
    public const int VerbDirectiveMultiexceptHl = 513; // VERB_DIRECTIVE_MULTIEXCEPT_HL
    public const int VerbDirectiveMultiheldHl = 514; // VERB_DIRECTIVE_MULTIHELD_HL
    public const int VerbDirectiveMultiinsideHl = 515; // VERB_DIRECTIVE_MULTIINSIDE_HL
    public const int VerbDirectiveNounHl = 516; // VERB_DIRECTIVE_NOUN_HL
    public const int VerbDirectiveNumberHl = 517; // VERB_DIRECTIVE_NUMBER_HL
    public const int VerbDirectiveResultHl = 518; // VERB_DIRECTIVE_RESULT_HL
    public const int VerbDirectiveReverseHl = 519; // VERB_DIRECTIVE_REVERSE_HL
    public const int VerbDirectiveSlashHl = 520; // VERB_DIRECTIVE_SLASH_HL
    public const int VerbDirectiveSpecialHl = 521; // VERB_DIRECTIVE_SPECIAL_HL
    public const int VerbDirectiveTopicHl = 522; // VERB_DIRECTIVE_TOPIC_HL
    public const int ObjectNounsHap = 30; // OBJECT_NOUNS_HAP
    public const int NameArrayHl = 523; // NAME_ARRAY_HL
    public const int CommandsHap = 31; // COMMANDS_HAP
    public const int VerbDeclarationArrayHl = 524; // VERB_DECLARATION_ARRAY_HL
    public const int MistakeactionHl = 525; // MISTAKEACTION_HL
    public const int MistakeactionsubHl = 526; // MISTAKEACTIONSUB_HL
    public const int CommandGrammarsHap = 32; // COMMAND_GRAMMARS_HAP
    public const int CgIsCommandMdHl = 527; // CG_IS_COMMAND_MD_HL
    public const int CgIsTokenMdHl = 528; // CG_IS_TOKEN_MD_HL
    public const int CgIsSubjectMdHl = 529; // CG_IS_SUBJECT_MD_HL
    public const int CgIsValueMdHl = 530; // CG_IS_VALUE_MD_HL
    public const int CgIsConsultMdHl = 531; // CG_IS_CONSULT_MD_HL
    public const int CgIsPropertyNameMdHl = 532; // CG_IS_PROPERTY_NAME_MD_HL
    public const int CgAtMdHl = 533; // CG_AT_MD_HL
    public const int CgNameMdHl = 534; // CG_NAME_MD_HL
    public const int CgCommandMdHl = 535; // CG_COMMAND_MD_HL
    public const int PropertyGprFnHl = 536; // PROPERTY_GPR_FN_HL
    public const int ParseLineFnHl = 537; // PARSE_LINE_FN_HL
    public const int ConsultFnHl = 538; // CONSULT_FN_HL
    public const int NoVerbVerbDefinedHl = 539; // NO_VERB_VERB_DEFINED_HL
    public const int CgCommandAliasesHap = 33; // CG_COMMAND_ALIASES_HAP
    public const int CgAliasMdHl = 540; // CG_ALIAS_MD_HL
    public const int CgLinesHap = 34; // CG_LINES_HAP
    public const int CgXrefSymbolHl = 541; // CG_XREF_SYMBOL_HL
    public const int CgLineTextMdHl = 542; // CG_LINE_TEXT_MD_HL
    public const int CgLineAtMdHl = 543; // CG_LINE_AT_MD_HL
    public const int CgActionMdHl = 544; // CG_ACTION_MD_HL
    public const int CgLineReversedMdHl = 545; // CG_LINE_REVERSED_MD_HL
    public const int CgTrueVerbMdHl = 546; // CG_TRUE_VERB_MD_HL
    public const int InstancesHap = 35; // INSTANCES_HAP
    public const int InstanceNameMdHl = 547; // INSTANCE_NAME_MD_HL
    public const int InstanceDeclarationOrderMdHl = 548; // INSTANCE_DECLARATION_ORDER_MD_HL
    public const int InstancePrintedNameMdHl = 549; // INSTANCE_PRINTED_NAME_MD_HL
    public const int InstanceAbbreviationMdHl = 550; // INSTANCE_ABBREVIATION_MD_HL
    public const int InstanceAtMdHl = 551; // INSTANCE_AT_MD_HL
    public const int InstanceKindSetAtMdHl = 552; // INSTANCE_KIND_SET_AT_MD_HL
    public const int InstanceProgenitorSetAtMdHl = 553; // INSTANCE_PROGENITOR_SET_AT_MD_HL
    public const int InstanceRegionSetAtMdHl = 554; // INSTANCE_REGION_SET_AT_MD_HL
    public const int InstanceValueMdHl = 555; // INSTANCE_VALUE_MD_HL
    public const int InstanceKindMdHl = 556; // INSTANCE_KIND_MD_HL
    public const int InstanceKindXrefMdHl = 557; // INSTANCE_KIND_XREF_MD_HL
    public const int InstanceIndexKindMdHl = 558; // INSTANCE_INDEX_KIND_MD_HL
    public const int InstanceIndexKindChainMdHl = 559; // INSTANCE_INDEX_KIND_CHAIN_MD_HL
    public const int InstanceIsObjectMdHl = 560; // INSTANCE_IS_OBJECT_MD_HL
    public const int InstanceIsSceneMdHl = 561; // INSTANCE_IS_SCENE_MD_HL
    public const int InstanceIsEntireGameMdHl = 562; // INSTANCE_IS_ENTIRE_GAME_MD_HL
    public const int InstanceSceneStartsMdHl = 563; // INSTANCE_SCENE_STARTS_MD_HL
    public const int InstanceSceneStartsOnConditionMdHl = 564; // INSTANCE_SCENE_STARTS_ON_CONDITION_MD_HL
    public const int InstanceSceneStartsOnBeatMdHl = 565; // INSTANCE_SCENE_STARTS_ON_BEAT_MD_HL
    public const int InstanceSceneEndsOnBeatMdHl = 566; // INSTANCE_SCENE_ENDS_ON_BEAT_MD_HL
    public const int InstanceSceneRecursMdHl = 567; // INSTANCE_SCENE_RECURS_MD_HL
    public const int InstanceSceneNeverEndsMdHl = 568; // INSTANCE_SCENE_NEVER_ENDS_MD_HL
    public const int InstanceIsExfMdHl = 569; // INSTANCE_IS_EXF_MD_HL
    public const int InstanceIsInfMdHl = 570; // INSTANCE_IS_INF_MD_HL
    public const int InstanceFileValueMdHl = 571; // INSTANCE_FILE_VALUE_MD_HL
    public const int InstanceInternalFileFormatMdHl = 572; // INSTANCE_INTERNAL_FILE_FORMAT_MD_HL
    public const int InstanceInternalFileIdMdHl = 573; // INSTANCE_INTERNAL_FILE_ID_MD_HL
    public const int InstanceFileIsBinaryMdHl = 574; // INSTANCE_FILE_IS_BINARY_MD_HL
    public const int InstanceFileOwnedMdHl = 575; // INSTANCE_FILE_OWNED_MD_HL
    public const int InstanceFileOwnedByOtherMdHl = 576; // INSTANCE_FILE_OWNED_BY_OTHER_MD_HL
    public const int InstanceFileOwnerMdHl = 577; // INSTANCE_FILE_OWNER_MD_HL
    public const int InstanceLeafnameMdHl = 578; // INSTANCE_LEAFNAME_MD_HL
    public const int InstanceIsFigureMdHl = 579; // INSTANCE_IS_FIGURE_MD_HL
    public const int InstanceFigureIdMdHl = 580; // INSTANCE_FIGURE_ID_MD_HL
    public const int InstanceFigureFilenameMdHl = 581; // INSTANCE_FIGURE_FILENAME_MD_HL
    public const int InstanceIsSoundMdHl = 582; // INSTANCE_IS_SOUND_MD_HL
    public const int InstanceSoundFilenameMdHl = 583; // INSTANCE_SOUND_FILENAME_MD_HL
    public const int InstanceSoundIdMdHl = 584; // INSTANCE_SOUND_ID_MD_HL
    public const int InstanceSsfMdHl = 585; // INSTANCE_SSF_MD_HL
    public const int InstanceScfMdHl = 586; // INSTANCE_SCF_MD_HL
    public const int InstanceIsWornMdHl = 587; // INSTANCE_IS_WORN_MD_HL
    public const int InstanceIsEverywhereMdHl = 588; // INSTANCE_IS_EVERYWHERE_MD_HL
    public const int InstanceIsAPartMdHl = 589; // INSTANCE_IS_A_PART_MD_HL
    public const int InstanceIsYourselfMdHl = 590; // INSTANCE_IS_YOURSELF_MD_HL
    public const int InstanceIsBenchmarkRoomMdHl = 591; // INSTANCE_IS_BENCHMARK_ROOM_MD_HL
    public const int InstanceIsStartRoomMdHl = 592; // INSTANCE_IS_START_ROOM_MD_HL
    public const int InstanceIsThingMdHl = 593; // INSTANCE_IS_THING_MD_HL
    public const int InstanceIsSupporterMdHl = 594; // INSTANCE_IS_SUPPORTER_MD_HL
    public const int InstanceIsPersonMdHl = 595; // INSTANCE_IS_PERSON_MD_HL
    public const int InstanceIsRoomMdHl = 596; // INSTANCE_IS_ROOM_MD_HL
    public const int InstanceIsDoorMdHl = 597; // INSTANCE_IS_DOOR_MD_HL
    public const int InstanceSpatialDepthMdHl = 598; // INSTANCE_SPATIAL_DEPTH_MD_HL
    public const int InstanceDoorOtherSideMdHl = 599; // INSTANCE_DOOR_OTHER_SIDE_MD_HL
    public const int InstanceDoorSideAMdHl = 600; // INSTANCE_DOOR_SIDE_A_MD_HL
    public const int InstanceDoorSideBMdHl = 601; // INSTANCE_DOOR_SIDE_B_MD_HL
    public const int InstanceIsRegionMdHl = 602; // INSTANCE_IS_REGION_MD_HL
    public const int InstanceIsDirectionMdHl = 603; // INSTANCE_IS_DIRECTION_MD_HL
    public const int InstanceOppositeDirectionMdHl = 604; // INSTANCE_OPPOSITE_DIRECTION_MD_HL
    public const int InstanceIsBackdropMdHl = 605; // INSTANCE_IS_BACKDROP_MD_HL
    public const int InstanceBackdropPresencesMdHl = 606; // INSTANCE_BACKDROP_PRESENCES_MD_HL
    public const int InstanceRegionEnclosingMdHl = 607; // INSTANCE_REGION_ENCLOSING_MD_HL
    public const int InstanceSiblingMdHl = 608; // INSTANCE_SIBLING_MD_HL
    public const int InstanceChildMdHl = 609; // INSTANCE_CHILD_MD_HL
    public const int InstanceProgenitorMdHl = 610; // INSTANCE_PROGENITOR_MD_HL
    public const int InstanceIncorpSiblingMdHl = 611; // INSTANCE_INCORP_SIBLING_MD_HL
    public const int InstanceIncorpChildMdHl = 612; // INSTANCE_INCORP_CHILD_MD_HL
    public const int InstanceMapMdHl = 613; // INSTANCE_MAP_MD_HL
    public const int InstanceUsagesMdHl = 614; // INSTANCE_USAGES_MD_HL
    public const int InstanceBriefInferencesMdHl = 615; // INSTANCE_BRIEF_INFERENCES_MD_HL
    public const int InstanceSpecificInferencesMdHl = 616; // INSTANCE_SPECIFIC_INFERENCES_MD_HL
    public const int SceneEndsHap = 36; // SCENE_ENDS_HAP
    public const int SceneEndNameMdHl = 617; // SCENE_END_NAME_MD_HL
    public const int SceneEndAtMdHl = 618; // SCENE_END_AT_MD_HL
    public const int SceneEndConditionMdHl = 619; // SCENE_END_CONDITION_MD_HL
    public const int SceneEndRulebookMdHl = 620; // SCENE_END_RULEBOOK_MD_HL
    public const int SceneConnectorsHap = 37; // SCENE_CONNECTORS_HAP
    public const int SceneConnectorToMdHl = 621; // SCENE_CONNECTOR_TO_MD_HL
    public const int SceneConnectorEndMdHl = 622; // SCENE_CONNECTOR_END_MD_HL
    public const int SceneConnectorAtMdHl = 623; // SCENE_CONNECTOR_AT_MD_HL
    public const int InstShowmeMdHl = 624; // INST_SHOWME_MD_HL
    public const int InstShowmeFnHl = 625; // INST_SHOWME_FN_HL
    public const int InstanceHl = 626; // INSTANCE_HL
    public const int InstanceAliasHl = 627; // INSTANCE_ALIAS_HL
    public const int SceneStatusFnHl = 628; // SCENE_STATUS_FN_HL
    public const int SceneChangeFnHl = 629; // SCENE_CHANGE_FN_HL
    public const int BackdropFoundInFnHl = 630; // BACKDROP_FOUND_IN_FN_HL
    public const int RegionFoundInFnHl = 631; // REGION_FOUND_IN_FN_HL
    public const int ShortNameFnHl = 632; // SHORT_NAME_FN_HL
    public const int ShortNamePropertyFnHl = 633; // SHORT_NAME_PROPERTY_FN_HL
    public const int TsdDoorDirFnHl = 634; // TSD_DOOR_DIR_FN_HL
    public const int TsdDoorToFnHl = 635; // TSD_DOOR_TO_FN_HL
    public const int InlinePropertiesHap = 38; // INLINE_PROPERTIES_HAP
    public const int InlinePropertyHl = 636; // INLINE_PROPERTY_HL
    public const int DirectionHl = 637; // DIRECTION_HL
    public const int InstanceIsDbMdHl = 638; // INSTANCE_IS_DB_MD_HL
    public const int InstanceIsDlMdHl = 639; // INSTANCE_IS_DL_MD_HL
    public const int InstanceIsDcMdHl = 640; // INSTANCE_IS_DC_MD_HL
    public const int BeatArrayMdHl = 641; // BEAT_ARRAY_MD_HL
    public const int BeatArrayHl = 642; // BEAT_ARRAY_HL
    public const int BeatAvailableFnHl = 643; // BEAT_AVAILABLE_FN_HL
    public const int BeatRelevantFnHl = 644; // BEAT_RELEVANT_FN_HL
    public const int BeatStructureHl = 645; // BEAT_STRUCTURE_HL
    public const int BeatSpeakersHl = 646; // BEAT_SPEAKERS_HL
    public const int LineArrayMdHl = 647; // LINE_ARRAY_MD_HL
    public const int LineArrayHl = 648; // LINE_ARRAY_HL
    public const int LineAvailableFnHl = 649; // LINE_AVAILABLE_FN_HL
    public const int LineSpeakerFnHl = 650; // LINE_SPEAKER_FN_HL
    public const int LineInterlocutorFnHl = 651; // LINE_INTERLOCUTOR_FN_HL
    public const int LineMentioningFnHl = 652; // LINE_MENTIONING_FN_HL
    public const int LineActionFnHl = 653; // LINE_ACTION_FN_HL
    public const int ChoiceArrayMdHl = 654; // CHOICE_ARRAY_MD_HL
    public const int ChoiceArrayHl = 655; // CHOICE_ARRAY_HL
    public const int ChoiceAvailableFnHl = 656; // CHOICE_AVAILABLE_FN_HL
    public const int ChoiceActionMatchFnHl = 657; // CHOICE_ACTION_MATCH_FN_HL
    public const int ChoicePerformanceFnHl = 658; // CHOICE_PERFORMANCE_FN_HL
    public const int PlayerObjectInisHl = 659; // PLAYER_OBJECT_INIS_HL
    public const int StartObjectInisHl = 660; // START_OBJECT_INIS_HL
    public const int StartRoomInisHl = 661; // START_ROOM_INIS_HL
    public const int StartTimeInisHl = 662; // START_TIME_INIS_HL
    public const int StartBeatInisHl = 663; // START_BEAT_INIS_HL
    public const int DoneInisHl = 664; // DONE_INIS_HL
    public const int NoDirectionsHl = 665; // NO_DIRECTIONS_HL
    public const int MapStorageHl = 666; // MAP_STORAGE_HL
    public const int InitialsituationHl = 667; // INITIALSITUATION_HL
    public const int InternalFilesHap = 39; // INTERNAL_FILES_HAP
    public const int InternalFileHl = 668; // INTERNAL_FILE_HL
    public const int KUncheckedHl = 669; // K_UNCHECKED_HL
    public const int KUncheckedFunctionHl = 670; // K_UNCHECKED_FUNCTION_HL
    public const int KUncheckedListHl = 671; // K_UNCHECKED_LIST_HL
    public const int KInt32Hl = 672; // K_INT32_HL
    public const int KInt2Hl = 673; // K_INT2_HL
    public const int KStringHl = 674; // K_STRING_HL
    public const int KindHap = 40; // KIND_HAP
    public const int KindNameMdHl = 675; // KIND_NAME_MD_HL
    public const int KindSourceOrderMdHl = 676; // KIND_SOURCE_ORDER_MD_HL
    public const int KindDeclarationOrderMdHl = 677; // KIND_DECLARATION_ORDER_MD_HL
    public const int KindSpecificationMdHl = 678; // KIND_SPECIFICATION_MD_HL
    public const int KindAtMdHl = 679; // KIND_AT_MD_HL
    public const int KindClassMdHl = 680; // KIND_CLASS_MD_HL
    public const int KindPnameMdHl = 681; // KIND_PNAME_MD_HL
    public const int KindIndexVarianceMdHl = 682; // KIND_INDEX_VARIANCE_MD_HL
    public const int KindIndexSingularMdHl = 683; // KIND_INDEX_SINGULAR_MD_HL
    public const int KindIndexPluralMdHl = 684; // KIND_INDEX_PLURAL_MD_HL
    public const int KindShowmeMdHl = 685; // KIND_SHOWME_MD_HL
    public const int KindIsBaseMdHl = 686; // KIND_IS_BASE_MD_HL
    public const int KindIsProperMdHl = 687; // KIND_IS_PROPER_MD_HL
    public const int KindIsQuasinumericalMdHl = 688; // KIND_IS_QUASINUMERICAL_MD_HL
    public const int KindIsDefMdHl = 689; // KIND_IS_DEF_MD_HL
    public const int KindIsObjectMdHl = 690; // KIND_IS_OBJECT_MD_HL
    public const int IndexSuperkindMdHl = 691; // INDEX_SUPERKIND_MD_HL
    public const int KindIsSkooMdHl = 692; // KIND_IS_SKOO_MD_HL
    public const int KindHasBvMdHl = 693; // KIND_HAS_BV_MD_HL
    public const int KindWeakIdMdHl = 694; // KIND_WEAK_ID_MD_HL
    public const int KindStrongIdMdHl = 695; // KIND_STRONG_ID_MD_HL
    public const int KindPrintFnMdHl = 696; // KIND_PRINT_FN_MD_HL
    public const int KindCmpFnMdHl = 697; // KIND_CMP_FN_MD_HL
    public const int KindCreateFnMdHl = 698; // KIND_CREATE_FN_MD_HL
    public const int KindCastFnMdHl = 699; // KIND_CAST_FN_MD_HL
    public const int KindCopyFnMdHl = 700; // KIND_COPY_FN_MD_HL
    public const int KindCopyShortBlockFnMdHl = 701; // KIND_COPY_SHORT_BLOCK_FN_MD_HL
    public const int KindQuickCopyFnMdHl = 702; // KIND_QUICK_COPY_FN_MD_HL
    public const int KindDestroyFnMdHl = 703; // KIND_DESTROY_FN_MD_HL
    public const int KindMakeMutableFnMdHl = 704; // KIND_MAKE_MUTABLE_FN_MD_HL
    public const int KindHashFnMdHl = 705; // KIND_HASH_FN_MD_HL
    public const int KindShortBlockSizeMdHl = 706; // KIND_SHORT_BLOCK_SIZE_MD_HL
    public const int KindLongBlockSizeMdHl = 707; // KIND_LONG_BLOCK_SIZE_MD_HL
    public const int KindLongBlockSizeFnMdHl = 708; // KIND_LONG_BLOCK_SIZE_FN_MD_HL
    public const int KindSerialiseFnMdHl = 709; // KIND_SERIALISE_FN_MD_HL
    public const int KindUnserialiseFnMdHl = 710; // KIND_UNSERIALISE_FN_MD_HL
    public const int KindMkdefFnMdHl = 711; // KIND_MKDEF_FN_MD_HL
    public const int KindDsizeMdHl = 712; // KIND_DSIZE_MD_HL
    public const int KindDocumentationMdHl = 713; // KIND_DOCUMENTATION_MD_HL
    public const int KindIndexPriorityMdHl = 714; // KIND_INDEX_PRIORITY_MD_HL
    public const int SuperkindMdHl = 715; // SUPERKIND_MD_HL
    public const int RucksackClassMdHl = 716; // RUCKSACK_CLASS_MD_HL
    public const int MinValIndexMdHl = 717; // MIN_VAL_INDEX_MD_HL
    public const int MaxValIndexMdHl = 718; // MAX_VAL_INDEX_MD_HL
    public const int KindIndexNotationMdHl = 719; // KIND_INDEX_NOTATION_MD_HL
    public const int DimensionsIndexMdHl = 720; // DIMENSIONS_INDEX_MD_HL
    public const int KindShadedMdHl = 721; // KIND_SHADED_MD_HL
    public const int KindFiniteDomainMdHl = 722; // KIND_FINITE_DOMAIN_MD_HL
    public const int KindHasPropertiesMdHl = 723; // KIND_HAS_PROPERTIES_MD_HL
    public const int KindUnderstandableMdHl = 724; // KIND_UNDERSTANDABLE_MD_HL
    public const int KindIndexDefaultMdHl = 725; // KIND_INDEX_DEFAULT_MD_HL
    public const int KindInstanceCountMdHl = 726; // KIND_INSTANCE_COUNT_MD_HL
    public const int KindInferencesMdHl = 727; // KIND_INFERENCES_MD_HL
    public const int KindBriefInferencesMdHl = 728; // KIND_BRIEF_INFERENCES_MD_HL
    public const int WeakIdHl = 729; // WEAK_ID_HL
    public const int WeakIdAliasHl = 730; // WEAK_ID_ALIAS_HL
    public const int IcountHl = 731; // ICOUNT_HL
    public const int FwmatrixSizeHl = 732; // FWMATRIX_SIZE_HL
    public const int NumDoorsHl = 733; // NUM_DOORS_HL
    public const int NumRoomsHl = 734; // NUM_ROOMS_HL
    public const int EnumerationArrayMdHl = 735; // ENUMERATION_ARRAY_MD_HL
    public const int KindXrefSymbolHl = 736; // KIND_XREF_SYMBOL_HL
    public const int DecrementFnHl = 737; // DECREMENT_FN_HL
    public const int IncrementFnHl = 738; // INCREMENT_FN_HL
    public const int PrintFnHl = 739; // PRINT_FN_HL
    public const int PrintDashFnHl = 740; // PRINT_DASH_FN_HL
    public const int MkdefFnHl = 741; // MKDEF_FN_HL
    public const int RangerFnHl = 742; // RANGER_FN_HL
    public const int IndexingFnHl = 743; // INDEXING_FN_HL
    public const int DefaultClosureFnHl = 744; // DEFAULT_CLOSURE_FN_HL
    public const int GprFnHl = 745; // GPR_FN_HL
    public const int ShowmeFnHl = 746; // SHOWME_FN_HL
    public const int InstanceGprFnHl = 747; // INSTANCE_GPR_FN_HL
    public const int InstanceListHl = 748; // INSTANCE_LIST_HL
    public const int FirstInstanceHl = 749; // FIRST_INSTANCE_HL
    public const int InstancesArrayHl = 750; // INSTANCES_ARRAY_HL
    public const int NextInstanceHl = 751; // NEXT_INSTANCE_HL
    public const int BaseIk1Hl = 752; // BASE_IK_1_HL
    public const int BaseIk2Hl = 753; // BASE_IK_2_HL
    public const int BaseIk3Hl = 754; // BASE_IK_3_HL
    public const int BaseIk4Hl = 755; // BASE_IK_4_HL
    public const int BaseIk5Hl = 756; // BASE_IK_5_HL
    public const int BaseIk6Hl = 757; // BASE_IK_6_HL
    public const int BaseIk7Hl = 758; // BASE_IK_7_HL
    public const int BaseIk8Hl = 759; // BASE_IK_8_HL
    public const int BaseIk9Hl = 760; // BASE_IK_9_HL
    public const int BaseIk10Hl = 761; // BASE_IK_10_HL
    public const int BaseIkHl = 762; // BASE_IK_HL
    public const int KindInlinePropertiesHap = 41; // KIND_INLINE_PROPERTIES_HAP
    public const int KindInlinePropertyHl = 763; // KIND_INLINE_PROPERTY_HL
    public const int KindPropertiesHap = 42; // KIND_PROPERTIES_HAP
    public const int KindConformanceHap = 43; // KIND_CONFORMANCE_HAP
    public const int ConformedToMdHl = 764; // CONFORMED_TO_MD_HL
    public const int DerivedKindHap = 44; // DERIVED_KIND_HAP
    public const int DkNeededMdHl = 765; // DK_NEEDED_MD_HL
    public const int DkStrongIdHl = 766; // DK_STRONG_ID_HL
    public const int DkKindHl = 767; // DK_KIND_HL
    public const int DkDefaultValueHl = 768; // DK_DEFAULT_VALUE_HL
    public const int KindClassHl = 769; // KIND_CLASS_HL
    public const int MultiplicationRuleHap = 45; // MULTIPLICATION_RULE_HAP
    public const int SetAtMdHl = 770; // SET_AT_MD_HL
    public const int LeftOperandMdHl = 771; // LEFT_OPERAND_MD_HL
    public const int RightOperandMdHl = 772; // RIGHT_OPERAND_MD_HL
    public const int ResultMdHl = 773; // RESULT_MD_HL
    public const int LeftOperandBmMdHl = 774; // LEFT_OPERAND_BM_MD_HL
    public const int RightOperandBmMdHl = 775; // RIGHT_OPERAND_BM_MD_HL
    public const int ResultBmMdHl = 776; // RESULT_BM_MD_HL
    public const int LiteralPatternsHap = 46; // LITERAL_PATTERNS_HAP
    public const int LpPrintFnHl = 777; // LP_PRINT_FN_HL
    public const int LpParseFnHl = 778; // LP_PARSE_FN_HL
    public const int MappingHintsHap = 47; // MAPPING_HINTS_HAP
    public const int MhFromHl = 779; // MH_FROM_HL
    public const int MhToHl = 780; // MH_TO_HL
    public const int MhDirHl = 781; // MH_DIR_HL
    public const int MhAsDirHl = 782; // MH_AS_DIR_HL
    public const int MhNameHl = 783; // MH_NAME_HL
    public const int MhScopeLevelHl = 784; // MH_SCOPE_LEVEL_HL
    public const int MhScopeInstanceHl = 785; // MH_SCOPE_INSTANCE_HL
    public const int MhTextHl = 786; // MH_TEXT_HL
    public const int MhNumberHl = 787; // MH_NUMBER_HL
    public const int MhIsNumberHl = 788; // MH_IS_NUMBER_HL
    public const int MhAnnotationHl = 789; // MH_ANNOTATION_HL
    public const int MhPointSizeHl = 790; // MH_POINT_SIZE_HL
    public const int MhFontHl = 791; // MH_FONT_HL
    public const int MhColourHl = 792; // MH_COLOUR_HL
    public const int MhOffsetHl = 793; // MH_OFFSET_HL
    public const int MhOffsetFromHl = 794; // MH_OFFSET_FROM_HL
    public const int ClosuresHap = 48; // CLOSURES_HAP
    public const int ClosureDataHl = 795; // CLOSURE_DATA_HL
    public const int PhrasesHap = 49; // PHRASES_HAP
    public const int RequestsHap = 50; // REQUESTS_HAP
    public const int PhraseSyntaxMdHl = 796; // PHRASE_SYNTAX_MD_HL
    public const int PhraseAliasHl = 797; // PHRASE_ALIAS_HL
    public const int PhraseFnHl = 798; // PHRASE_FN_HL
    public const int LabelStoragesHap = 51; // LABEL_STORAGES_HAP
    public const int LabelAssociatedStorageHl = 799; // LABEL_ASSOCIATED_STORAGE_HL
    public const int PhrasebookSuperHeadingHap = 52; // PHRASEBOOK_SUPER_HEADING_HAP
    public const int PhrasebookSuperHeadingTextMdHl = 800; // PHRASEBOOK_SUPER_HEADING_TEXT_MD_HL
    public const int PhrasebookHeadingHap = 53; // PHRASEBOOK_HEADING_HAP
    public const int PhrasebookHeadingTextMdHl = 801; // PHRASEBOOK_HEADING_TEXT_MD_HL
    public const int PhrasebookEntryHap = 54; // PHRASEBOOK_ENTRY_HAP
    public const int PhrasebookEntryTextMdHl = 802; // PHRASEBOOK_ENTRY_TEXT_MD_HL
    public const int PropertiesHap = 55; // PROPERTIES_HAP
    public const int PropertyNameMdHl = 803; // PROPERTY_NAME_MD_HL
    public const int PropertyOrderMdHl = 804; // PROPERTY_ORDER_MD_HL
    public const int PropertyIdHl = 805; // PROPERTY_ID_HL
    public const int PropertyHl = 806; // PROPERTY_HL
    public const int RelsAssertFalseHl = 807; // RELS_ASSERT_FALSE_HL
    public const int RelsAssertTrueHl = 808; // RELS_ASSERT_TRUE_HL
    public const int RelsEquivalenceHl = 809; // RELS_EQUIVALENCE_HL
    public const int RelsListHl = 810; // RELS_LIST_HL
    public const int RelsLookupAllXHl = 811; // RELS_LOOKUP_ALL_X_HL
    public const int RelsLookupAllYHl = 812; // RELS_LOOKUP_ALL_Y_HL
    public const int RelsLookupAnyHl = 813; // RELS_LOOKUP_ANY_HL
    public const int RelsRouteFindCountHl = 814; // RELS_ROUTE_FIND_COUNT_HL
    public const int RelsRouteFindHl = 815; // RELS_ROUTE_FIND_HL
    public const int RelsShowHl = 816; // RELS_SHOW_HL
    public const int RelsSymmetricHl = 817; // RELS_SYMMETRIC_HL
    public const int RelsTestHl = 818; // RELS_TEST_HL
    public const int RelsXUniqueHl = 819; // RELS_X_UNIQUE_HL
    public const int RelsYUniqueHl = 820; // RELS_Y_UNIQUE_HL
    public const int RelBlockHeaderHl = 821; // REL_BLOCK_HEADER_HL
    public const int TtfSumHl = 822; // TTF_SUM_HL
    public const int MeaninglessRrHl = 823; // MEANINGLESS_RR_HL
    public const int RelationsHap = 56; // RELATIONS_HAP
    public const int RelationNameMdHl = 824; // RELATION_NAME_MD_HL
    public const int RelationDescriptionMdHl = 825; // RELATION_DESCRIPTION_MD_HL
    public const int RelationAtMdHl = 826; // RELATION_AT_MD_HL
    public const int RelationTerm0MdHl = 827; // RELATION_TERM0_MD_HL
    public const int RelationTerm1MdHl = 828; // RELATION_TERM1_MD_HL
    public const int RelationValueMdHl = 829; // RELATION_VALUE_MD_HL
    public const int RelationCreatorMdHl = 830; // RELATION_CREATOR_MD_HL
    public const int RelationIdHl = 831; // RELATION_ID_HL
    public const int RelationRecordHl = 832; // RELATION_RECORD_HL
    public const int BitmapHl = 833; // BITMAP_HL
    public const int AbilitiesHl = 834; // ABILITIES_HL
    public const int RouteCacheHl = 835; // ROUTE_CACHE_HL
    public const int HandlerFnHl = 836; // HANDLER_FN_HL
    public const int RelationInitialiserFnHl = 837; // RELATION_INITIALISER_FN_HL
    public const int GuardF0FnHl = 838; // GUARD_F0_FN_HL
    public const int GuardF1FnHl = 839; // GUARD_F1_FN_HL
    public const int GuardTestFnHl = 840; // GUARD_TEST_FN_HL
    public const int GuardMakeTrueFnHl = 841; // GUARD_MAKE_TRUE_FN_HL
    public const int GuardMakeFalseInameHl = 842; // GUARD_MAKE_FALSE_INAME_HL
    public const int RelationFnHl = 843; // RELATION_FN_HL
    public const int RelationCreatorFnHl = 844; // RELATION_CREATOR_FN_HL
    public const int Rbno4InameHl = 845; // RBNO4_INAME_HL
    public const int Rbno3InameHl = 846; // RBNO3_INAME_HL
    public const int Rbno2InameHl = 847; // RBNO2_INAME_HL
    public const int Rbno1InameHl = 848; // RBNO1_INAME_HL
    public const int Rbno0InameHl = 849; // RBNO0_INAME_HL
    public const int OutcomesHap = 57; // OUTCOMES_HAP
    public const int OutcomeNameMdHl = 850; // OUTCOME_NAME_MD_HL
    public const int OutcomeHl = 851; // OUTCOME_HL
    public const int RulebooksHap = 58; // RULEBOOKS_HAP
    public const int RulebookAtMdHl = 852; // RULEBOOK_AT_MD_HL
    public const int RulebookNameMdHl = 853; // RULEBOOK_NAME_MD_HL
    public const int RulebookPnameMdHl = 854; // RULEBOOK_PNAME_MD_HL
    public const int RulebookVarcMdHl = 855; // RULEBOOK_VARC_MD_HL
    public const int RulebookIndexIdMdHl = 856; // RULEBOOK_INDEX_ID_MD_HL
    public const int RulebookRunFnMdHl = 857; // RULEBOOK_RUN_FN_MD_HL
    public const int RulebookIdHl = 858; // RULEBOOK_ID_HL
    public const int RulebookTransIdHl = 859; // RULEBOOK_TRANS_ID_HL
    public const int RulebookFocusMdHl = 860; // RULEBOOK_FOCUS_MD_HL
    public const int RunFnHl = 861; // RUN_FN_HL
    public const int RulebookStvCreatorFnHl = 862; // RULEBOOK_STV_CREATOR_FN_HL
    public const int RulebookEntriesHap = 59; // RULEBOOK_ENTRIES_HAP
    public const int RuleEntryMdHl = 863; // RULE_ENTRY_MD_HL
    public const int TooltipTextMdHl = 864; // TOOLTIP_TEXT_MD_HL
    public const int NextRuleSpecificityMdHl = 865; // NEXT_RULE_SPECIFICITY_MD_HL
    public const int LawAppliedMdHl = 866; // LAW_APPLIED_MD_HL
    public const int BruleNameMdHl = 867; // BRULE_NAME_MD_HL
    public const int RuleIndexNameMdHl = 868; // RULE_INDEX_NAME_MD_HL
    public const int RuleFirstLineMdHl = 869; // RULE_FIRST_LINE_MD_HL
    public const int RuleIndexNumberMdHl = 870; // RULE_INDEX_NUMBER_MD_HL
    public const int BruleAtMdHl = 871; // BRULE_AT_MD_HL
    public const int RuleDuringMdHl = 872; // RULE_DURING_MD_HL
    public const int RuleDuringTextMdHl = 873; // RULE_DURING_TEXT_MD_HL
    public const int RuleActionRelevancesHap = 60; // RULE_ACTION_RELEVANCES_HAP
    public const int RuleActionRelevanceMdHl = 874; // RULE_ACTION_RELEVANCE_MD_HL
    public const int RulebookPlacementsHap = 61; // RULEBOOK_PLACEMENTS_HAP
    public const int PlacementTextMdHl = 875; // PLACEMENT_TEXT_MD_HL
    public const int PlacementAtMdHl = 876; // PLACEMENT_AT_MD_HL
    public const int RulebookAutomaticMdHl = 877; // RULEBOOK_AUTOMATIC_MD_HL
    public const int RulebookDefaultSucceedsMdHl = 878; // RULEBOOK_DEFAULT_SUCCEEDS_MD_HL
    public const int RulebookDefaultFailsMdHl = 879; // RULEBOOK_DEFAULT_FAILS_MD_HL
    public const int RulebookOutcomesHap = 62; // RULEBOOK_OUTCOMES_HAP
    public const int OutcomeTextMdHl = 880; // OUTCOME_TEXT_MD_HL
    public const int OutcomeSucceedsMdHl = 881; // OUTCOME_SUCCEEDS_MD_HL
    public const int OutcomeFailsMdHl = 882; // OUTCOME_FAILS_MD_HL
    public const int OutcomeIsDefaultMdHl = 883; // OUTCOME_IS_DEFAULT_MD_HL
    public const int RulesHap = 63; // RULES_HAP
    public const int RuleAnchorHl = 884; // RULE_ANCHOR_HL
    public const int RuleNameMdHl = 885; // RULE_NAME_MD_HL
    public const int RulePreambleMdHl = 886; // RULE_PREAMBLE_MD_HL
    public const int RulePnameMdHl = 887; // RULE_PNAME_MD_HL
    public const int RuleAtMdHl = 888; // RULE_AT_MD_HL
    public const int RuleValueMdHl = 889; // RULE_VALUE_MD_HL
    public const int RuleTimedMdHl = 890; // RULE_TIMED_MD_HL
    public const int RuleTimedForMdHl = 891; // RULE_TIMED_FOR_MD_HL
    public const int TimedRuleTriggerHap = 64; // TIMED_RULE_TRIGGER_HAP
    public const int RuleUsedAtMdHl = 892; // RULE_USED_AT_MD_HL
    public const int ShellFnHl = 893; // SHELL_FN_HL
    public const int RuleFnHl = 894; // RULE_FN_HL
    public const int ExteriorRuleHl = 895; // EXTERIOR_RULE_HL
    public const int ResponderFnHl = 896; // RESPONDER_FN_HL
    public const int ResponsesHap = 65; // RESPONSES_HAP
    public const int AsConstantHl = 897; // AS_CONSTANT_HL
    public const int AsBlockConstantHl = 898; // AS_BLOCK_CONSTANT_HL
    public const int ParkingArrayHl = 899; // PARKING_ARRAY_HL
    public const int LauncherHl = 900; // LAUNCHER_HL
    public const int RespValueMdHl = 901; // RESP_VALUE_MD_HL
    public const int RuleMdHl = 902; // RULE_MD_HL
    public const int MarkerMdHl = 903; // MARKER_MD_HL
    public const int IndexTextMdHl = 904; // INDEX_TEXT_MD_HL
    public const int GroupHl = 905; // GROUP_HL
    public const int DeferredResponsesHap = 66; // DEFERRED_RESPONSES_HAP
    public const int DefResponseIdHl = 906; // DEF_RESPONSE_ID_HL
    public const int RuleApplicabilityConditionsHap = 67; // RULE_APPLICABILITY_CONDITIONS_HAP
    public const int AcTextMdHl = 907; // AC_TEXT_MD_HL
    public const int AcAtMdHl = 908; // AC_AT_MD_HL
    public const int TablesHap = 68; // TABLES_HAP
    public const int TableNameMdHl = 909; // TABLE_NAME_MD_HL
    public const int TablePnameMdHl = 910; // TABLE_PNAME_MD_HL
    public const int TableValueMdHl = 911; // TABLE_VALUE_MD_HL
    public const int RankingTableMdHl = 912; // RANKING_TABLE_MD_HL
    public const int TableRowsMdHl = 913; // TABLE_ROWS_MD_HL
    public const int TableBlankRowsMdHl = 914; // TABLE_BLANK_ROWS_MD_HL
    public const int TableBlankRowsForMdHl = 915; // TABLE_BLANK_ROWS_FOR_MD_HL
    public const int TableDefinesMdHl = 916; // TABLE_DEFINES_MD_HL
    public const int TableDefinesTextMdHl = 917; // TABLE_DEFINES_TEXT_MD_HL
    public const int TableDefinesAtMdHl = 918; // TABLE_DEFINES_AT_MD_HL
    public const int TableIdHl = 919; // TABLE_ID_HL
    public const int TableDataHl = 920; // TABLE_DATA_HL
    public const int TableColumnUsagesHap = 69; // TABLE_COLUMN_USAGES_HAP
    public const int ColumnDataHl = 921; // COLUMN_DATA_HL
    public const int ColumnIdentityHl = 922; // COLUMN_IDENTITY_HL
    public const int ColumnBitsHl = 923; // COLUMN_BITS_HL
    public const int ColumnBlanksHl = 924; // COLUMN_BLANKS_HL
    public const int ColumnBlankDataHl = 925; // COLUMN_BLANK_DATA_HL
    public const int TableContributionHap = 70; // TABLE_CONTRIBUTION_HAP
    public const int TableContributionAtMdHl = 926; // TABLE_CONTRIBUTION_AT_MD_HL
    public const int TableColumnsHap = 71; // TABLE_COLUMNS_HAP
    public const int TableColumnIdHl = 927; // TABLE_COLUMN_ID_HL
    public const int TableColumnNameMdHl = 928; // TABLE_COLUMN_NAME_MD_HL
    public const int TableColumnContentsMdHl = 929; // TABLE_COLUMN_CONTENTS_MD_HL
    public const int TableColumnKindMdHl = 930; // TABLE_COLUMN_KIND_MD_HL
    public const int UseOptionsHap = 72; // USE_OPTIONS_HAP
    public const int UseOptionMdHl = 931; // USE_OPTION_MD_HL
    public const int UseOptionPnameMdHl = 932; // USE_OPTION_PNAME_MD_HL
    public const int UseOptionOnMdHl = 933; // USE_OPTION_ON_MD_HL
    public const int UseOptionUsedAtMdHl = 934; // USE_OPTION_USED_AT_MD_HL
    public const int SourceFileScopedMdHl = 935; // SOURCE_FILE_SCOPED_MD_HL
    public const int UsedInSourceTextMdHl = 936; // USED_IN_SOURCE_TEXT_MD_HL
    public const int UsedInOptionsMdHl = 937; // USED_IN_OPTIONS_MD_HL
    public const int UsedInExtensionMdHl = 938; // USED_IN_EXTENSION_MD_HL
    public const int UseOptionCvMdHl = 939; // USE_OPTION_CV_MD_HL
    public const int UseOptionIdHl = 940; // USE_OPTION_ID_HL
    public const int VariablesHap = 73; // VARIABLES_HAP
    public const int VariableNameMdHl = 941; // VARIABLE_NAME_MD_HL
    public const int VariableAtMdHl = 942; // VARIABLE_AT_MD_HL
    public const int VariableHeadingMdHl = 943; // VARIABLE_HEADING_MD_HL
    public const int VariableIndexableMdHl = 944; // VARIABLE_INDEXABLE_MD_HL
    public const int VariableUnderstoodMdHl = 945; // VARIABLE_UNDERSTOOD_MD_HL
    public const int VariableContentsMdHl = 946; // VARIABLE_CONTENTS_MD_HL
    public const int VariableDocumentationMdHl = 947; // VARIABLE_DOCUMENTATION_MD_HL
    public const int VariableCounterpartMdHl = 948; // VARIABLE_COUNTERPART_MD_HL
    public const int VariableHl = 949; // VARIABLE_HL
    public const int CommandprompttextHl = 950; // COMMANDPROMPTTEXT_HL
    public const int InitialMaxScoreHl = 951; // INITIAL_MAX_SCORE_HL
    public const int LiteralsHap = 74; // LITERALS_HAP
    public const int TextLiteralHl = 952; // TEXT_LITERAL_HL
    public const int UtextLiteralHl = 953; // UTEXT_LITERAL_HL
    public const int ListLiteralHl = 954; // LIST_LITERAL_HL
    public const int TextSubstitutionHl = 955; // TEXT_SUBSTITUTION_HL
    public const int TextSubstitutionFnHl = 956; // TEXT_SUBSTITUTION_FN_HL
    public const int PropositionsHap = 75; // PROPOSITIONS_HAP
    public const int PropositionHl = 957; // PROPOSITION_HL
    public const int RtpHl = 958; // RTP_HL
    public const int BlockConstantsHap = 76; // BLOCK_CONSTANTS_HAP
    public const int BlockConstantHl = 959; // BLOCK_CONSTANT_HL
    public const int BoxQuotationsHap = 77; // BOX_QUOTATIONS_HAP
    public const int BoxFlagHl = 960; // BOX_FLAG_HL
    public const int BoxQuotationFnHl = 961; // BOX_QUOTATION_FN_HL
    public const int GroupsTogetherHap = 78; // GROUPS_TOGETHER_HAP
    public const int GroupTogetherFnHl = 962; // GROUP_TOGETHER_FN_HL
    public const int LoopsOverScopeHap = 79; // LOOPS_OVER_SCOPE_HAP
    public const int LoopOverScopeFnHl = 963; // LOOP_OVER_SCOPE_FN_HL
    public const int DigitManagersHap = 80; // DIGIT_MANAGERS_HAP
    public const int DigitManagerHl = 964; // DIGIT_MANAGER_HL
    public const int KObjectXpackage = 0; // K_OBJECT_XPACKAGE
    public const int KNumberXpackage = 1; // K_NUMBER_XPACKAGE
    public const int KTimeXpackage = 2; // K_TIME_XPACKAGE
    public const int KTruthStateXpackage = 3; // K_TRUTH_STATE_XPACKAGE
    public const int CapshortnameHl = 965; // CAPSHORTNAME_HL
    public const int DecimalTokenInnerHl = 966; // DECIMAL_TOKEN_INNER_HL
    public const int TimeTokenInnerHl = 967; // TIME_TOKEN_INNER_HL
    public const int TruthStateTokenInnerHl = 968; // TRUTH_STATE_TOKEN_INNER_HL
    public const int SelfHl = 969; // SELF_HL
    public const int NullHl = 970; // NULL_HL
    public const int MaxPositiveNumberHl = 971; // MAX_POSITIVE_NUMBER_HL
    public const int MinNegativeNumberHl = 972; // MIN_NEGATIVE_NUMBER_HL
    public const int KindDefault1Hl = 973; // KIND_DEFAULT1_HL
    public const int KindDefault2Hl = 974; // KIND_DEFAULT2_HL
    public const int KindDefault3Hl = 975; // KIND_DEFAULT3_HL
    public const int KindDefault4Hl = 976; // KIND_DEFAULT4_HL
    public const int KindDefault5Hl = 977; // KIND_DEFAULT5_HL
    public const int KindDefault6Hl = 978; // KIND_DEFAULT6_HL
    public const int KindDefault7Hl = 979; // KIND_DEFAULT7_HL
    public const int KindDefault8Hl = 980; // KIND_DEFAULT8_HL
    public const int KindDefault9Hl = 981; // KIND_DEFAULT9_HL
    public const int KindDefault10Hl = 982; // KIND_DEFAULT10_HL
    public const int KindDefault11Hl = 983; // KIND_DEFAULT11_HL
    public const int KindDefault12Hl = 984; // KIND_DEFAULT12_HL
    public const int KindDefault13Hl = 985; // KIND_DEFAULT13_HL
    public const int KindDefault14Hl = 986; // KIND_DEFAULT14_HL
    public const int KindDefault15Hl = 987; // KIND_DEFAULT15_HL
    public const int KindDefault16Hl = 988; // KIND_DEFAULT16_HL
    public const int MaxKindDefaults = 16; // MAX_KIND_DEFAULTS
    public const int NoDefinedHlValues = 989; // NO_DEFINED_HL_VALUES
    public const int NoDefinedHapValues = 81; // NO_DEFINED_HAP_VALUES
    public const int NoDefinedXpackageValues = 4; // NO_DEFINED_XPACKAGE_VALUES

    public int NoKindDefaultsUsed; // no_kind_defaults_used
    public KindConstructor?[] KindDefaultsUsed = new KindConstructor?[16]; // kind_defaults_used
}
/// <summary>
/// The layout of the Inter hierarchy which the compiler builds: where each resource
/// lives, and what it is called (upstream's <c>Hierarchy::</c>).
/// </summary>
public static partial class Hierarchy
{
    public static void Log(CompilerModule cm)
    {
        var f = cm.Foundation;
        if (f.DebuggingLog.AspectSwitchedOn(RuntimeModule.HierarchyDa))
        {
            f.Log("+==============================================================+\n");
            f.Log("Inventory of current Inter tree:\n");
            f.Log("+--------------------------------------------------------------+\n");
            Streams.Indent(f.DebugLog);
            InvTarget.InvTo(f.DebugLog!, Emit.Tree(cm));
            Streams.Outdent(f.DebugLog);
            f.Log("+==============================================================+\n\n");
        }
    }

    /// <summary>
    /// Upstream's <c>H_BEGIN_DECLARATIONS</c> and the macros used with it: a stack of
    /// location requirements, the innermost being the one the declarations use.
    /// </summary>
    private sealed class HDeclarations(InterTree I)
    {
        private readonly LocationRequirement[] requirements = new LocationRequirement[RuntimeModule.MaxHRequirementsDepth];
        private int reqSp;

        private LocationRequirement Current => requirements[reqSp - 1];

        public void Begin(LocationRequirement r)
        {
            if (reqSp >= RuntimeModule.MaxHRequirementsDepth) InternalErrorException.Raise("too deep for me");
            requirements[reqSp++] = r;
        }

        public void BeginAP(int a, TextStream? b, TextStream? c)
        {
            HierarchyLocations.Att(I, a, b, c, Current);
            Begin(LocationRequirements.AnyPackageOfType(c));
        }

        public void End()
        {
            if (reqSp == 0) InternalErrorException.Raise("too many H-exits");
            reqSp--;
        }

        public void EndDeclarations()
        {
            if (reqSp != 0) InternalErrorException.Raise("hierarchy misaligned");
        }

        public void Pkg(int id, TextStream? name, TextStream? type) => HierarchyLocations.Pkg(I, id, name, type, Current);

        public void CT(int id, TextStream? n) => HierarchyLocations.Con(I, id, n, Current);

        public void CG(int id, TextStream? n) => HierarchyLocations.Ctr(I, id, null, Translation.Generate(n), Current);

        public void CS(int id, TextStream? n) => HierarchyLocations.Ctr(I, id, null, Translation.Suffix(n), Current);

        public void CP(int id, TextStream? n) => HierarchyLocations.Ctr(I, id, null, Translation.Prefix(n), Current);

        public void CU(int id, TextStream? n) => HierarchyLocations.Ctr(I, id, n, Translation.Uniqued(), Current);

        public void CI(int id) => HierarchyLocations.Ctr(I, id, null, Translation.Imposed(), Current);

        public void FT(int id, TextStream? n, TextStream? t) => HierarchyLocations.Fun(I, id, n, Translation.To(t), Current);

        public void FG(int id, TextStream? n, TextStream? t) => HierarchyLocations.Fun(I, id, n, Translation.Generate(t), Current);

        public void FS(int id, TextStream? n, TextStream? t) => HierarchyLocations.Fun(I, id, n, Translation.Suffix(t), Current);

        public void FP(int id, TextStream? n, TextStream? t) => HierarchyLocations.Fun(I, id, n, Translation.Prefix(t), Current);

        public void FU(int id, TextStream? n) => HierarchyLocations.Fun(I, id, n, Translation.Uniqued(), Current);

        public void DT(int id, TextStream? ident, TextStream? final) => HierarchyLocations.Dat(I, id, ident, Translation.To(final), Current);
    }

    public static void Establish(CompilerModule cm)
    {
        Packaging.Incarnate(LargeScale.ModuleRequest(Emit.Tree(cm), Str.Literal("generic")).WhereFound);
        SynopticHierarchy.Establish(cm.Building, Emit.Tree(cm));
        KitHierarchy.Establish(Emit.Tree(cm));
        var I = Emit.Tree(cm);
        EstablishLocations(cm, I);
    }

    private static void EstablishLocations(CompilerModule cm, InterTree I)
    {
        var h = new HDeclarations(I);
        var basics = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("basics"));
        h.Begin(LocationRequirements.CompletionSubmodule(I, basics));
        h.CT(I7VersionNumberHl, Str.Literal("I7_VERSION_NUMBER"));
        h.CT(I7FullVersionNumberHl, Str.Literal("I7_FULL_VERSION_NUMBER"));
        h.CT(VmMdHl, Str.Literal("^virtual_machine"));
        h.CT(VmIconMdHl, Str.Literal("^virtual_machine_icon"));
        h.CT(LanguageElementsUsedMdHl, Str.Literal("^language_elements_used"));
        h.CT(LanguageElementsNotUsedMdHl, Str.Literal("^language_elements_not_used"));
        h.CT(MemoryEconomyMdHl, Str.Literal("^memory_economy"));
        h.CT(MemoryHeapSizeHl, Str.Literal("MEMORY_HEAP_SIZE"));
        h.CT(LocalparkingHl, Str.Literal("LocalParking"));
        h.CT(RngSeedAtStartOfPlayHl, Str.Literal("RNG_SEED_AT_START_OF_PLAY"));
        h.CT(MaxIndexedFiguresHl, Str.Literal("^max_indexed_figures"));
        h.CT(CopyrightLicencesHl, Str.Literal("COPYRIGHT_LICENCE_TEXT"));
        h.CT(MaxFrameSizeNeededHl, Str.Literal("MAX_FRAME_SIZE_NEEDED"));
        h.FT(SubmainHl, Str.Literal("Submain_fn"), Str.Literal("Submain"));
        h.CT(AfterActionHookHl, Str.Literal("AfterActionHook"));
        h.BeginAP(HeadingsHap, Str.Literal("heading"), Str.Literal("_heading"));
        h.CU(HeadingIndexableMdHl, Str.Literal("^indexable"));
        h.CU(HeadingTextMdHl, Str.Literal("^text"));
        h.CU(HeadingPartsMdHl, Str.Literal("^parts"));
        h.CU(HeadingPart1MdHl, Str.Literal("^part1"));
        h.CU(HeadingPart2MdHl, Str.Literal("^part2"));
        h.CU(HeadingPart3MdHl, Str.Literal("^part3"));
        h.CU(HeadingAtMdHl, Str.Literal("^at"));
        h.CU(HeadingLevelMdHl, Str.Literal("^level"));
        h.CU(HeadingIndentationMdHl, Str.Literal("^indentation"));
        h.CU(HeadingWordCountMdHl, Str.Literal("^word_count"));
        h.CU(HeadingSummaryMdHl, Str.Literal("^summary"));
        h.CU(HeadingIdHl, Str.Literal("id"));
        h.End();
        h.BeginAP(RtpsHap, Str.Literal("rtp_source"), Str.Literal("_rtp_source"));
        h.CU(RtpSourceHl, Str.Literal("location"));
        h.End();
        h.BeginAP(DebuggingAspectsHap, Str.Literal("debugging_aspect"), Str.Literal("_debugging_aspect"));
        h.CU(DebuggingAspectNameMdHl, Str.Literal("^name"));
        h.CU(DebuggingAspectUsedMdHl, Str.Literal("^used"));
        h.End();
        h.End();
        h.Begin(LocationRequirements.AnyPackageOfType(Str.Literal("_module")));
        h.CU(ExtCategoryMdHl, Str.Literal("^category"));
        h.CU(ExtAtMdHl, Str.Literal("^at"));
        h.CU(ExtTitleMdHl, Str.Literal("^title"));
        h.CU(ExtAuthorMdHl, Str.Literal("^author"));
        h.CU(ExtVersionMdHl, Str.Literal("^version"));
        h.CU(ExtCreditMdHl, Str.Literal("^credit"));
        h.CU(ExtExtraCreditMdHl, Str.Literal("^extra_credit"));
        h.CU(ExtModestyMdHl, Str.Literal("^modesty"));
        h.CU(ExtWordCountMdHl, Str.Literal("^word_count"));
        h.CU(ExtIncludedAtMdHl, Str.Literal("^included_at"));
        h.CU(ExtIncludedByMdHl, Str.Literal("^included_by"));
        h.CU(ExtAutoIncludedMdHl, Str.Literal("^auto_included"));
        h.CU(ExtStandardMdHl, Str.Literal("^standard"));
        h.CU(ExtensionIdHl, Str.Literal("extension_id"));
        h.End();
        var actions = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("actions"));
        h.Begin(LocationRequirements.LocalSubmodule(actions));
        h.BeginAP(ActionsHap, Str.Literal("action"), Str.Literal("_action"));
        h.CU(ActionNameMdHl, Str.Literal("^name"));
        h.CU(ActionDisplayNameMdHl, Str.Literal("^display_name"));
        h.CU(ActionPastNameMdHl, Str.Literal("^past_name"));
        h.CU(ActionAtMdHl, Str.Literal("^at"));
        h.CU(ActionVarcMdHl, Str.Literal("^var_creator"));
        h.CU(DebugActionMdHl, Str.Literal("^debug_fn"));
        h.CU(ActionDsharpMdHl, Str.Literal("^double_sharp"));
        h.CU(NoCodingMdHl, Str.Literal("^no_coding"));
        h.CU(OutOfWorldMdHl, Str.Literal("^out_of_world"));
        h.CU(RequiresLightMdHl, Str.Literal("^requires_light"));
        h.CU(CanHaveNounMdHl, Str.Literal("^can_have_noun"));
        h.CU(CanHaveSecondMdHl, Str.Literal("^can_have_second"));
        h.CU(NounAccessMdHl, Str.Literal("^noun_access"));
        h.CU(SecondAccessMdHl, Str.Literal("^second_access"));
        h.CU(NounKindMdHl, Str.Literal("^noun_kind"));
        h.CU(SecondKindMdHl, Str.Literal("^second_kind"));
        h.CU(ActionCheckMdHl, Str.Literal("^check_rulebook"));
        h.CU(ActionCarryOutMdHl, Str.Literal("^carry_out_rulebook"));
        h.CU(ActionReportMdHl, Str.Literal("^report_rulebook"));
        h.CU(ActionIndexHeadingMdHl, Str.Literal("^index_heading"));
        h.CU(ActionIndexSubheadingMdHl, Str.Literal("^index_subheading"));
        h.CU(ActionSpecificationMdHl, Str.Literal("^specification"));
        h.CU(ActionDescriptionMdHl, Str.Literal("^description"));
        h.CU(ActionIdHl, Str.Literal("action_id"));
        h.CG(ActionBaseNameHl, Str.Literal("A"));
        h.CT(WaitHl, Str.Literal("Wait"));
        h.CI(TranslatedBaseNameHl);
        h.CP(DoubleSharpNameHl, Str.Literal("##"));
        h.FS(PerformFnHl, Str.Literal("perform_fn"), Str.Literal("Sub"));
        h.FS(DebugActionFnHl, Str.Literal("debug_fn"), Str.Literal("Dbg"));
        h.Pkg(CheckRbHl, Str.Literal("check_rb"), Str.Literal("_rulebook"));
        h.Pkg(CarryOutRbHl, Str.Literal("carry_out_rb"), Str.Literal("_rulebook"));
        h.Pkg(ReportRbHl, Str.Literal("report_rb"), Str.Literal("_rulebook"));
        h.CU(ActionShvIdHl, Str.Literal("var_id"));
        h.FU(ActionStvCreatorFnHl, Str.Literal("stv_creator_fn"));
        h.BeginAP(CgLinesProducingHap, Str.Literal("cg_line"), Str.Literal("_cg_line"));
        h.CU(CgLineProducingMdHl, Str.Literal("^line"));
        h.End();
        h.BeginAP(ActionVariablesHap, Str.Literal("action_variable"), Str.Literal("_shared_variable"));
        h.CU(ActionVarNameMdHl, Str.Literal("^name"));
        h.CU(ActionVarAtMdHl, Str.Literal("^at"));
        h.CU(ActionVarDocumentationMdHl, Str.Literal("^documentation"));
        h.CU(ActionVarKindMdHl, Str.Literal("^kind"));
        h.End();
        h.End();
        h.End();
        var naps = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("named_action_patterns"));
        h.Begin(LocationRequirements.LocalSubmodule(naps));
        h.BeginAP(NamedActionPatternsHap, Str.Literal("named_action_pattern"), Str.Literal("_named_action_pattern"));
        h.FU(NapFnHl, Str.Literal("nap_fn"));
        h.CU(NapNameMdHl, Str.Literal("^name"));
        h.CU(NapAtMdHl, Str.Literal("^at"));
        h.BeginAP(NamedActionEntriesHap, Str.Literal("named_action_pattern_entry"), Str.Literal("_named_action_pattern_entry"));
        h.CU(NapeTextMdHl, Str.Literal("^text"));
        h.CU(NapeAtMdHl, Str.Literal("^at"));
        h.End();
        h.End();
        h.End();
        var activities = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("activities"));
        h.Begin(LocationRequirements.LocalSubmodule(activities));
        h.BeginAP(ActivitiesHap, Str.Literal("activity"), Str.Literal("_activity"));
        h.CU(ActivityNameMdHl, Str.Literal("^name"));
        h.CU(ActivityAtMdHl, Str.Literal("^at"));
        h.CU(ActivityBeforeMdHl, Str.Literal("^before_rulebook"));
        h.CU(ActivityForMdHl, Str.Literal("^for_rulebook"));
        h.CU(ActivityAfterMdHl, Str.Literal("^after_rulebook"));
        h.CU(ActivityEmptyMdHl, Str.Literal("^empty"));
        h.CU(ActivityUfaMdHl, Str.Literal("^used_by_future"));
        h.CU(ActivityHidMdHl, Str.Literal("^hide_in_debugging"));
        h.CU(ActivityVarCreatorMdHl, Str.Literal("^var_creator"));
        h.CU(ActivityDocumentationMdHl, Str.Literal("^documentation"));
        h.CU(ActivityIndexIdMdHl, Str.Literal("^index_id"));
        h.BeginAP(ActivityXrefsHap, Str.Literal("activity_xref"), Str.Literal("_activity_xref"));
        h.CU(XrefTextMdHl, Str.Literal("^text"));
        h.CU(XrefAtMdHl, Str.Literal("^at"));
        h.End();
        h.CU(ActivityIdHl, Str.Literal("activity_id"));
        h.CG(ActivityValueHl, Str.Literal("V"));
        h.Pkg(ActivityBeforeRbHl, Str.Literal("before_rb"), Str.Literal("_rulebook"));
        h.Pkg(ActivityForRbHl, Str.Literal("for_rb"), Str.Literal("_rulebook"));
        h.Pkg(ActivityAfterRbHl, Str.Literal("after_rb"), Str.Literal("_rulebook"));
        h.CU(ActivityShvIdHl, Str.Literal("var_id"));
        h.FU(ActivityVarcFnHl, Str.Literal("stv_creator_fn"));
        h.End();
        h.End();
        var adjectives = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("adjectives"));
        h.Begin(LocationRequirements.LocalSubmodule(adjectives));
        h.BeginAP(AdjectivesHap, Str.Literal("adjective"), Str.Literal("_adjective"));
        h.CU(AdjectiveHl, Str.Literal("adjective"));
        h.CU(AdjectiveTextMdHl, Str.Literal("^text"));
        h.CU(AdjectiveIndexMdHl, Str.Literal("^index_entry"));
        h.BeginAP(AdjectiveTasksHap, Str.Literal("adjective_task"), Str.Literal("_adjective_task"));
        h.FU(TaskFnHl, Str.Literal("task_fn"));
        h.End();
        h.End();
        h.BeginAP(MeasurementsHap, Str.Literal("measurement"), Str.Literal("_measurement"));
        h.FG(MeasurementFnHl, Str.Literal("measurement_fn"), Str.Literal("MADJ_Test"));
        h.End();
        h.BeginAP(AdjectivePhrasesHap, Str.Literal("adjective_phrase"), Str.Literal("_adjective_phrase"));
        h.FG(DefinitionFnHl, Str.Literal("measurement_fn"), Str.Literal("ADJDEFN"));
        h.End();
        h.End();
        var bibliographic = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("bibliographic"));
        h.Begin(LocationRequirements.CompletionSubmodule(I, bibliographic));
        h.CT(UuidArrayHl, Str.Literal("UUID_ARRAY"));
        h.DT(StoryHl, Str.Literal("Story_datum"), Str.Literal("Story"));
        h.DT(HeadlineHl, Str.Literal("Headline_datum"), Str.Literal("Headline"));
        h.DT(StoryAuthorHl, Str.Literal("Author_datum"), Str.Literal("Story_Author"));
        h.DT(ReleaseHl, Str.Literal("Release_datum"), Str.Literal("Release"));
        h.DT(SerialHl, Str.Literal("Serial_datum"), Str.Literal("Serial"));
        h.CT(IfidMdHl, Str.Literal("^IFID"));
        h.CT(StoryMdHl, Str.Literal("^title"));
        h.CT(HeadlineMdHl, Str.Literal("^headline"));
        h.CT(GenreMdHl, Str.Literal("^genre"));
        h.CT(AuthorMdHl, Str.Literal("^author"));
        h.CT(ReleaseMdHl, Str.Literal("^release"));
        h.CT(StoryVersionMdHl, Str.Literal("^version"));
        h.CT(SerialMdHl, Str.Literal("^serial"));
        h.CT(LanguageMdHl, Str.Literal("^language"));
        h.CT(DescriptionMdHl, Str.Literal("^description"));
        h.CT(LicenceMdHl, Str.Literal("^licence"));
        h.CT(CopyrightMdHl, Str.Literal("^copyright"));
        h.CT(OriginUrlMdHl, Str.Literal("^origin"));
        h.CT(RightsHistoryMdHl, Str.Literal("^rights"));
        h.CT(EpisodeNumberMdHl, Str.Literal("^episode"));
        h.CT(SeriesNameMdHl, Str.Literal("^series"));
        h.CT(YearMdHl, Str.Literal("^year"));
        h.End();
        var chronology = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("chronology"));
        h.Begin(LocationRequirements.LocalSubmodule(chronology));
        h.BeginAP(PastTenseCondsHap, Str.Literal("past_condition"), Str.Literal("_past_condition"));
        h.CU(PtcIdHl, Str.Literal("ptc_id"));
        h.CU(PtcValueMdHl, Str.Literal("^value"));
        h.FG(PtcFnHl, Str.Literal("pcon_fn"), Str.Literal("PCONR"));
        h.End();
        h.BeginAP(ActionHistoryCondsHap, Str.Literal("action_history_condition"), Str.Literal("_action_history_condition"));
        h.CU(AhcIdHl, Str.Literal("ahc_id"));
        h.CU(AhcValueMdHl, Str.Literal("^value"));
        h.FG(AhcFnHl, Str.Literal("pap_fn"), Str.Literal("PAPR"));
        h.End();
        h.End();
        var conjugations = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("conjugations"));
        h.Begin(LocationRequirements.GenericSubmodule(I, conjugations));
        h.CT(CvMeaningHl, Str.Literal("CV_MEANING"));
        h.CT(CvModalHl, Str.Literal("CV_MODAL"));
        h.CT(CvNegHl, Str.Literal("CV_NEG"));
        h.CT(CvPosHl, Str.Literal("CV_POS"));
        h.End();
        h.Begin(LocationRequirements.LocalSubmodule(conjugations));
        h.BeginAP(MverbsHap, Str.Literal("modal_verb"), Str.Literal("_modal_verb"));
        h.CU(MverbNameMdHl, Str.Literal("^name"));
        h.CU(MverbAtMdHl, Str.Literal("^at"));
        h.CU(MverbInfinitiveMdHl, Str.Literal("^infinitive"));
        h.FG(ModalConjugationFnHl, Str.Literal("conjugation_fn"), Str.Literal("ConjugateModalVerb"));
        h.End();
        h.BeginAP(VerbsHap, Str.Literal("verb"), Str.Literal("_verb"));
        h.CU(VerbNameMdHl, Str.Literal("^name"));
        h.CU(VerbAtMdHl, Str.Literal("^at"));
        h.CU(VerbInfinitiveMdHl, Str.Literal("^infinitive"));
        h.CU(VerbMeaningMdHl, Str.Literal("^meaning"));
        h.CU(VerbMeaninglessMdHl, Str.Literal("^meaningless"));
        h.CU(VerbPresentMdHl, Str.Literal("^present"));
        h.CU(VerbPastMdHl, Str.Literal("^past"));
        h.CU(VerbPresentPerfectMdHl, Str.Literal("^present_perfect"));
        h.CU(VerbPastPerfectMdHl, Str.Literal("^past_perfect"));
        h.FG(NonmodalConjugationFnHl, Str.Literal("conjugation_fn"), Str.Literal("ConjugateVerb"));
        h.BeginAP(VerbFormsHap, Str.Literal("form"), Str.Literal("_verb_form"));
        h.CU(FormValueMdHl, Str.Literal("^verb_value"));
        h.CU(FormSortingMdHl, Str.Literal("^verb_sorting"));
        h.FU(FormFnHl, Str.Literal("form_fn"));
        h.End();
        h.End();
        h.BeginAP(PrepositionsHap, Str.Literal("preposition"), Str.Literal("_preposition"));
        h.CU(PrepositionNameMdHl, Str.Literal("^text"));
        h.CU(PrepositionAtMdHl, Str.Literal("^at"));
        h.End();
        h.End();
        var equations = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("equations"));
        h.Begin(LocationRequirements.LocalSubmodule(equations));
        h.BeginAP(EquationsHap, Str.Literal("equation"), Str.Literal("_equation"));
        h.CU(EquationNameMdHl, Str.Literal("^name"));
        h.CU(EquationTextMdHl, Str.Literal("^text"));
        h.CU(EquationAtMdHl, Str.Literal("^at"));
        h.FU(IdentifierFnHl, Str.Literal("identifier_fn"));
        h.End();
        h.End();
        var externalFiles = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("external_files"));
        h.Begin(LocationRequirements.LocalSubmodule(externalFiles));
        h.BeginAP(ExternalFilesHap, Str.Literal("external_file"), Str.Literal("_external_file"));
        h.CU(FileHl, Str.Literal("file"));
        h.CU(IfidHl, Str.Literal("ifid"));
        h.End();
        h.End();
        var grammar = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("grammar"));
        h.Begin(LocationRequirements.GenericSubmodule(I, grammar));
        h.CT(ReparseCodeHl, Str.Literal("REPARSE_CODE"));
        h.CT(DictEntryBytesHl, Str.Literal("DICT_ENTRY_BYTES"));
        h.CT(DictWordSizeHl, Str.Literal("DICT_WORD_SIZE"));
        h.CT(VerbDirectiveMetaHl, Str.Literal("VERB_DIRECTIVE_META"));
        h.CT(VerbDirectiveNounFilterHl, Str.Literal("VERB_DIRECTIVE_NOUN_FILTER"));
        h.CT(VerbDirectiveScopeFilterHl, Str.Literal("VERB_DIRECTIVE_SCOPE_FILTER"));
        h.CT(VerbDirectiveCreatureHl, Str.Literal("VERB_DIRECTIVE_CREATURE"));
        h.CT(VerbDirectiveDividerHl, Str.Literal("VERB_DIRECTIVE_DIVIDER"));
        h.CT(VerbDirectiveHeldHl, Str.Literal("VERB_DIRECTIVE_HELD"));
        h.CT(VerbDirectiveMultiHl, Str.Literal("VERB_DIRECTIVE_MULTI"));
        h.CT(VerbDirectiveMultiexceptHl, Str.Literal("VERB_DIRECTIVE_MULTIEXCEPT"));
        h.CT(VerbDirectiveMultiheldHl, Str.Literal("VERB_DIRECTIVE_MULTIHELD"));
        h.CT(VerbDirectiveMultiinsideHl, Str.Literal("VERB_DIRECTIVE_MULTIINSIDE"));
        h.CT(VerbDirectiveNounHl, Str.Literal("VERB_DIRECTIVE_NOUN"));
        h.CT(VerbDirectiveNumberHl, Str.Literal("VERB_DIRECTIVE_NUMBER"));
        h.CT(VerbDirectiveResultHl, Str.Literal("VERB_DIRECTIVE_RESULT"));
        h.CT(VerbDirectiveReverseHl, Str.Literal("VERB_DIRECTIVE_REVERSE"));
        h.CT(VerbDirectiveSlashHl, Str.Literal("VERB_DIRECTIVE_SLASH"));
        h.CT(VerbDirectiveSpecialHl, Str.Literal("VERB_DIRECTIVE_SPECIAL"));
        h.CT(VerbDirectiveTopicHl, Str.Literal("VERB_DIRECTIVE_TOPIC"));
        h.CT(MistakeactionHl, Str.Literal("##MistakeAction"));
        h.End();
        h.Begin(LocationRequirements.LocalSubmodule(grammar));
        h.BeginAP(TestsHap, Str.Literal("test"), Str.Literal("_test"));
        h.CU(TestNameMdHl, Str.Literal("^name"));
        h.CU(TestLengthMdHl, Str.Literal("^length"));
        h.CU(ScriptHl, Str.Literal("script"));
        h.CU(RequirementsHl, Str.Literal("requirements"));
        h.End();
        h.BeginAP(MistakesHap, Str.Literal("mistake"), Str.Literal("_mistake"));
        h.FG(MistakeFnHl, Str.Literal("mistake_fn"), Str.Literal("Mistake_Token"));
        h.End();
        h.BeginAP(NounFiltersHap, Str.Literal("noun_filter"), Str.Literal("_noun_filter"));
        h.FG(NounFilterFnHl, Str.Literal("filter_fn"), Str.Literal("Noun_Filter"));
        h.End();
        h.BeginAP(ScopeFiltersHap, Str.Literal("scope_filter"), Str.Literal("_scope_filter"));
        h.FG(ScopeFilterFnHl, Str.Literal("filter_fn"), Str.Literal("Scope_Filter"));
        h.End();
        h.BeginAP(ParseNamesHap, Str.Literal("parse_name"), Str.Literal("_parse_name"));
        h.End();
        h.BeginAP(SlashTokensHap, Str.Literal("slash_token"), Str.Literal("_slash_token"));
        h.FG(SlashFnHl, Str.Literal("slash_fn"), Str.Literal("SlashGPR"));
        h.End();
        h.End();
        h.Begin(LocationRequirements.CompletionSubmodule(I, grammar));
        h.BeginAP(ObjectNounsHap, Str.Literal("object_noun"), Str.Literal("_object_noun"));
        h.FG(NameArrayHl, Str.Literal("name_array"), Str.Literal("name_array"));
        h.FG(ParseNameFnHl, Str.Literal("parse_name_fn"), Str.Literal("parse_name"));
        h.End();
        h.BeginAP(CommandsHap, Str.Literal("command"), Str.Literal("_command"));
        h.FG(VerbDeclarationArrayHl, null, Str.Literal("GV_Grammar"));
        h.CT(NoVerbVerbDefinedHl, Str.Literal("NO_VERB_VERB_DEFINED"));
        h.End();
        h.BeginAP(CommandGrammarsHap, Str.Literal("command_grammar"), Str.Literal("_command_grammar"));
        h.CU(CgIsCommandMdHl, Str.Literal("^is_command"));
        h.CU(CgIsTokenMdHl, Str.Literal("^is_token"));
        h.CU(CgIsSubjectMdHl, Str.Literal("^is_subject"));
        h.CU(CgIsValueMdHl, Str.Literal("^is_value"));
        h.CU(CgIsConsultMdHl, Str.Literal("^is_consult"));
        h.CU(CgIsPropertyNameMdHl, Str.Literal("^is_property_name"));
        h.CU(CgAtMdHl, Str.Literal("^at"));
        h.CU(CgNameMdHl, Str.Literal("^name"));
        h.CU(CgCommandMdHl, Str.Literal("^command"));
        h.FG(PropertyGprFnHl, Str.Literal("either_or_GPR_fn"), Str.Literal("PRN_PN"));
        h.FG(ParseLineFnHl, Str.Literal("parse_line_fn"), Str.Literal("GPR_Line"));
        h.FG(ConsultFnHl, Str.Literal("consult_fn"), Str.Literal("Consult_Grammar"));
        h.BeginAP(CgCommandAliasesHap, Str.Literal("cg_alias"), Str.Literal("_cg_alias"));
        h.CU(CgAliasMdHl, Str.Literal("^alias"));
        h.End();
        h.BeginAP(CgLinesHap, Str.Literal("cg_line"), Str.Literal("_cg_line"));
        h.CU(CgXrefSymbolHl, Str.Literal("line_ref"));
        h.CU(CgLineTextMdHl, Str.Literal("^text"));
        h.CU(CgLineAtMdHl, Str.Literal("^at"));
        h.CU(CgActionMdHl, Str.Literal("^action"));
        h.CU(CgTrueVerbMdHl, Str.Literal("^true_verb"));
        h.CU(CgLineReversedMdHl, Str.Literal("^reversed"));
        h.End();
        h.End();
        h.BeginAP(CondTokensHap, Str.Literal("conditional_token"), Str.Literal("_conditional_token"));
        h.FG(ConditionalTokenFnHl, Str.Literal("conditional_token_fn"), Str.Literal("Cond_Token"));
        h.End();
        h.FT(MistakeactionsubHl, Str.Literal("MistakeActionSub_fn"), Str.Literal("MistakeActionSub"));
        h.End();
        var instances = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("instances"));
        h.Begin(LocationRequirements.LocalSubmodule(instances));
        h.BeginAP(InstancesHap, Str.Literal("instance"), Str.Literal("_instance"));
        h.CU(InstanceNameMdHl, Str.Literal("^name"));
        h.CU(InstanceDeclarationOrderMdHl, Str.Literal("^declaration_order"));
        h.CU(InstancePrintedNameMdHl, Str.Literal("^printed_name"));
        h.CU(InstanceAbbreviationMdHl, Str.Literal("^abbreviation"));
        h.CU(InstanceAtMdHl, Str.Literal("^at"));
        h.CU(InstanceKindSetAtMdHl, Str.Literal("^kind_set_at"));
        h.CU(InstanceProgenitorSetAtMdHl, Str.Literal("^progenitor_set_at"));
        h.CU(InstanceRegionSetAtMdHl, Str.Literal("^region_set_at"));
        h.CU(InstanceValueMdHl, Str.Literal("^value"));
        h.CU(InstanceKindMdHl, Str.Literal("^kind"));
        h.CU(InstanceKindXrefMdHl, Str.Literal("^kind_xref"));
        h.CU(InstanceIndexKindMdHl, Str.Literal("^index_kind"));
        h.CU(InstanceIndexKindChainMdHl, Str.Literal("^index_kind_chain"));
        h.CU(InstanceIsObjectMdHl, Str.Literal("^is_object"));
        h.CU(InstanceIsSceneMdHl, Str.Literal("^is_scene"));
        h.CU(InstanceIsWornMdHl, Str.Literal("^is_worn"));
        h.CU(InstanceIsEverywhereMdHl, Str.Literal("^is_everywhere"));
        h.CU(InstanceIsAPartMdHl, Str.Literal("^is_a_part"));
        h.CU(InstanceIsYourselfMdHl, Str.Literal("^is_yourself"));
        h.CU(InstanceIsBenchmarkRoomMdHl, Str.Literal("^is_benchmark_room"));
        h.CU(InstanceIsStartRoomMdHl, Str.Literal("^is_start_room"));
        h.CU(InstanceIsEntireGameMdHl, Str.Literal("^is_entire_game"));
        h.CU(InstanceSceneStartsMdHl, Str.Literal("^starts"));
        h.CU(InstanceSceneStartsOnConditionMdHl, Str.Literal("^starts_on_condition"));
        h.CU(InstanceSceneStartsOnBeatMdHl, Str.Literal("^starts_on_beat"));
        h.CU(InstanceSceneEndsOnBeatMdHl, Str.Literal("^ends_on_beat"));
        h.CU(InstanceSceneRecursMdHl, Str.Literal("^recurs"));
        h.CU(InstanceSceneNeverEndsMdHl, Str.Literal("^never_ends"));
        h.CU(InstanceSsfMdHl, Str.Literal("^scene_status_fn"));
        h.CU(InstanceScfMdHl, Str.Literal("^scene_change_fn"));
        h.BeginAP(SceneEndsHap, Str.Literal("scene_end"), Str.Literal("_scene_end"));
        h.CU(SceneEndNameMdHl, Str.Literal("^name"));
        h.CU(SceneEndAtMdHl, Str.Literal("^at"));
        h.CU(SceneEndConditionMdHl, Str.Literal("^condition"));
        h.CU(SceneEndRulebookMdHl, Str.Literal("^rulebook"));
        h.BeginAP(SceneConnectorsHap, Str.Literal("scene_connector"), Str.Literal("_scene_connector"));
        h.CU(SceneConnectorToMdHl, Str.Literal("^to"));
        h.CU(SceneConnectorEndMdHl, Str.Literal("^end"));
        h.CU(SceneConnectorAtMdHl, Str.Literal("^at"));
        h.End();
        h.End();
        h.CU(InstanceIsExfMdHl, Str.Literal("^is_file"));
        h.CU(InstanceIsInfMdHl, Str.Literal("^is_internal_file"));
        h.CU(InstanceFileValueMdHl, Str.Literal("^file_value"));
        h.CU(InstanceFileOwnedMdHl, Str.Literal("^file_owned"));
        h.CU(InstanceFileOwnedByOtherMdHl, Str.Literal("^file_owned_by_other"));
        h.CU(InstanceFileOwnerMdHl, Str.Literal("^file_owner"));
        h.CU(InstanceInternalFileFormatMdHl, Str.Literal("^internal_file_format"));
        h.CU(InstanceInternalFileIdMdHl, Str.Literal("^resource_id"));
        h.CU(InstanceFileIsBinaryMdHl, Str.Literal("^is_binary"));
        h.CU(InstanceLeafnameMdHl, Str.Literal("^leafname"));
        h.CU(InstanceIsFigureMdHl, Str.Literal("^is_figure"));
        h.CU(InstanceFigureFilenameMdHl, Str.Literal("^filename"));
        h.CU(InstanceFigureIdMdHl, Str.Literal("^resource_id"));
        h.CU(InstanceIsSoundMdHl, Str.Literal("^is_sound"));
        h.CU(InstanceSoundFilenameMdHl, Str.Literal("^filename"));
        h.CU(InstanceSoundIdMdHl, Str.Literal("^resource_id"));
        h.CU(InstShowmeMdHl, Str.Literal("^showme_fn"));
        h.CU(InstanceIsThingMdHl, Str.Literal("^is_thing"));
        h.CU(InstanceIsSupporterMdHl, Str.Literal("^is_supporter"));
        h.CU(InstanceIsPersonMdHl, Str.Literal("^is_person"));
        h.CU(InstanceIsRoomMdHl, Str.Literal("^is_room"));
        h.CU(InstanceIsDoorMdHl, Str.Literal("^is_door"));
        h.CU(InstanceSpatialDepthMdHl, Str.Literal("^spatial_depth"));
        h.CU(InstanceDoorOtherSideMdHl, Str.Literal("^other_side"));
        h.CU(InstanceDoorSideAMdHl, Str.Literal("^side_a"));
        h.CU(InstanceDoorSideBMdHl, Str.Literal("^side_b"));
        h.CU(InstanceIsRegionMdHl, Str.Literal("^is_region"));
        h.CU(InstanceIsDirectionMdHl, Str.Literal("^is_direction"));
        h.CU(InstanceOppositeDirectionMdHl, Str.Literal("^opposite_direction"));
        h.CU(InstanceIsBackdropMdHl, Str.Literal("^is_backdrop"));
        h.CU(InstanceBackdropPresencesMdHl, Str.Literal("^backdrop_presences"));
        h.CU(InstanceRegionEnclosingMdHl, Str.Literal("^region_enclosing"));
        h.CU(InstanceSiblingMdHl, Str.Literal("^sibling"));
        h.CU(InstanceChildMdHl, Str.Literal("^child"));
        h.CU(InstanceProgenitorMdHl, Str.Literal("^progenitor"));
        h.CU(InstanceIncorpSiblingMdHl, Str.Literal("^incorp_sibling"));
        h.CU(InstanceIncorpChildMdHl, Str.Literal("^incorp_child"));
        h.CU(InstanceMapMdHl, Str.Literal("^map"));
        h.CU(InstanceUsagesMdHl, Str.Literal("^usages"));
        h.CU(InstanceBriefInferencesMdHl, Str.Literal("^brief_inferences"));
        h.CU(InstanceSpecificInferencesMdHl, Str.Literal("^specific_inferences"));
        h.CU(InstanceHl, Str.Literal("I"));
        h.CU(InstanceAliasHl, Str.Literal("instance_alias"));
        h.FU(SceneStatusFnHl, Str.Literal("scene_status_fn"));
        h.FU(SceneChangeFnHl, Str.Literal("scene_change_fn"));
        h.FU(BackdropFoundInFnHl, Str.Literal("backdrop_found_in_fn"));
        h.FG(ShortNameFnHl, Str.Literal("short_name_fn"), Str.Literal("SN_R"));
        h.FG(ShortNamePropertyFnHl, Str.Literal("short_name_property_fn"), Str.Literal("SN_R_A"));
        h.FG(RegionFoundInFnHl, Str.Literal("region_found_in_fn"), Str.Literal("RFI_for_I"));
        h.FG(TsdDoorDirFnHl, Str.Literal("tsd_door_dir_fn"), Str.Literal("TSD_door_dir_value"));
        h.FG(TsdDoorToFnHl, Str.Literal("tsd_door_to_fn"), Str.Literal("TSD_door_to_value"));
        h.CU(InstanceIsDbMdHl, Str.Literal("^is_dialogue_beat"));
        h.CU(InstanceIsDlMdHl, Str.Literal("^is_dialogue_line"));
        h.CU(InstanceIsDcMdHl, Str.Literal("^is_dialogue_choice"));
        h.CU(BeatArrayMdHl, Str.Literal("^beat_data"));
        h.CU(BeatArrayHl, Str.Literal("beat_data"));
        h.FU(BeatAvailableFnHl, Str.Literal("available_fn"));
        h.FU(BeatRelevantFnHl, Str.Literal("relevant_fn"));
        h.CU(BeatStructureHl, Str.Literal("structure"));
        h.CU(BeatSpeakersHl, Str.Literal("speakers"));
        h.CU(LineArrayMdHl, Str.Literal("^line_data"));
        h.CU(LineArrayHl, Str.Literal("line_data"));
        h.FU(LineAvailableFnHl, Str.Literal("available_fn"));
        h.FU(LineSpeakerFnHl, Str.Literal("speaker_fn"));
        h.FU(LineInterlocutorFnHl, Str.Literal("interlocutor_fn"));
        h.FU(LineMentioningFnHl, Str.Literal("mentioning_fn"));
        h.FU(LineActionFnHl, Str.Literal("action_fn"));
        h.CU(ChoiceArrayMdHl, Str.Literal("^choice_data"));
        h.CU(ChoiceArrayHl, Str.Literal("choice_data"));
        h.FU(ChoiceAvailableFnHl, Str.Literal("available_fn"));
        h.FU(ChoiceActionMatchFnHl, Str.Literal("action_match_fn"));
        h.FU(ChoicePerformanceFnHl, Str.Literal("performance_fn"));
        h.FU(InstShowmeFnHl, Str.Literal("showme_fn"));
        h.BeginAP(InlinePropertiesHap, Str.Literal("inline_property"), Str.Literal("_inline_property"));
        h.CU(InlinePropertyHl, Str.Literal("inline"));
        h.End();
        h.CG(DirectionHl, Str.Literal("DirectionObject"));
        h.End();
        h.End();
        var interactiveFiction = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("interactive_fiction"));
        h.Begin(LocationRequirements.GenericSubmodule(I, interactiveFiction));
        h.CT(PlayerObjectInisHl, Str.Literal("PLAYER_OBJECT_INIS"));
        h.CT(StartObjectInisHl, Str.Literal("START_OBJECT_INIS"));
        h.CT(StartRoomInisHl, Str.Literal("START_ROOM_INIS"));
        h.CT(StartTimeInisHl, Str.Literal("START_TIME_INIS"));
        h.CT(StartBeatInisHl, Str.Literal("START_BEAT_INIS"));
        h.CT(DoneInisHl, Str.Literal("DONE_INIS"));
        h.End();
        h.Begin(LocationRequirements.CompletionSubmodule(I, interactiveFiction));
        h.CT(NoDirectionsHl, Str.Literal("No_Directions"));
        h.CT(MapStorageHl, Str.Literal("Map_Storage"));
        h.CT(InitialsituationHl, Str.Literal("InitialSituation"));
        h.End();
        var internalFiles = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("internal_files"));
        h.Begin(LocationRequirements.LocalSubmodule(internalFiles));
        h.BeginAP(InternalFilesHap, Str.Literal("internal_file"), Str.Literal("_internal_file"));
        h.CU(InternalFileHl, Str.Literal("file"));
        h.End();
        h.End();
        var kinds = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("kinds"));
        h.Begin(LocationRequirements.GenericSubmodule(I, kinds));
        h.CT(KUncheckedHl, Str.Literal("K_unchecked"));
        h.CT(KUncheckedFunctionHl, Str.Literal("K_unchecked_function"));
        h.CT(KUncheckedListHl, Str.Literal("K_unchecked_list"));
        h.CT(KInt32Hl, Str.Literal("K_int32"));
        h.CT(KInt2Hl, Str.Literal("K_int2"));
        h.CT(KStringHl, Str.Literal("K_string"));
        h.End();
        h.Begin(LocationRequirements.LocalSubmodule(kinds));
        h.BeginAP(KindHap, Str.Literal("kind"), Str.Literal("_kind"));
        h.CU(KindNameMdHl, Str.Literal("^name"));
        h.CU(KindSourceOrderMdHl, Str.Literal("^source_order"));
        h.CU(KindDeclarationOrderMdHl, Str.Literal("^declaration_order"));
        h.CU(KindSpecificationMdHl, Str.Literal("^specification"));
        h.CU(KindAtMdHl, Str.Literal("^at"));
        h.CU(KindClassMdHl, Str.Literal("^object_class"));
        h.CU(KindPnameMdHl, Str.Literal("^printed_name"));
        h.CU(KindIndexSingularMdHl, Str.Literal("^index_singular"));
        h.CU(KindIndexPluralMdHl, Str.Literal("^index_plural"));
        h.CU(KindIndexVarianceMdHl, Str.Literal("^variance"));
        h.CU(KindShowmeMdHl, Str.Literal("^showme_fn"));
        h.CU(KindIsBaseMdHl, Str.Literal("^is_base"));
        h.CU(KindIsProperMdHl, Str.Literal("^is_proper"));
        h.CU(KindIsQuasinumericalMdHl, Str.Literal("^is_quasinumerical"));
        h.CU(KindIsDefMdHl, Str.Literal("^is_definite"));
        h.CU(KindIsObjectMdHl, Str.Literal("^is_object"));
        h.CU(KindIsSkooMdHl, Str.Literal("^is_subkind_of_object"));
        h.CU(IndexSuperkindMdHl, Str.Literal("^index_superkind"));
        h.CU(KindHasBvMdHl, Str.Literal("^has_block_values"));
        h.CU(KindWeakIdMdHl, Str.Literal("^weak_id"));
        h.CU(KindStrongIdMdHl, Str.Literal("^strong_id"));
        h.CU(KindCmpFnMdHl, Str.Literal("^cmp_fn"));
        h.CU(KindPrintFnMdHl, Str.Literal("^print_fn"));
        h.CU(KindCreateFnMdHl, Str.Literal("^create_fn"));
        h.CU(KindCastFnMdHl, Str.Literal("^cast_fn"));
        h.CU(KindCopyFnMdHl, Str.Literal("^copy_fn"));
        h.CU(KindCopyShortBlockFnMdHl, Str.Literal("^copy_short_block_fn"));
        h.CU(KindQuickCopyFnMdHl, Str.Literal("^quick_copy_fn"));
        h.CU(KindDestroyFnMdHl, Str.Literal("^destroy_fn"));
        h.CU(KindMakeMutableFnMdHl, Str.Literal("^make_mutable_fn"));
        h.CU(KindHashFnMdHl, Str.Literal("^hash_fn"));
        h.CU(KindShortBlockSizeMdHl, Str.Literal("^short_block_size"));
        h.CU(KindLongBlockSizeMdHl, Str.Literal("^long_block_size"));
        h.CU(KindLongBlockSizeFnMdHl, Str.Literal("^long_block_size_fn"));
        h.CU(KindSerialiseFnMdHl, Str.Literal("^serialise_fn"));
        h.CU(KindUnserialiseFnMdHl, Str.Literal("^unserialise_fn"));
        h.CU(KindMkdefFnMdHl, Str.Literal("^mkdef_fn"));
        h.CU(KindDsizeMdHl, Str.Literal("^domain_size"));
        h.CU(RucksackClassMdHl, Str.Literal("^rucksack_class"));
        h.CU(MinValIndexMdHl, Str.Literal("^min_value"));
        h.CU(MaxValIndexMdHl, Str.Literal("^max_value"));
        h.CU(KindIndexNotationMdHl, Str.Literal("^notation"));
        h.CU(DimensionsIndexMdHl, Str.Literal("^dimensions"));
        h.CU(KindDocumentationMdHl, Str.Literal("^documentation"));
        h.CU(KindIndexPriorityMdHl, Str.Literal("^index_priority"));
        h.CU(SuperkindMdHl, Str.Literal("^superkind"));
        h.CU(KindShadedMdHl, Str.Literal("^shaded_in_index"));
        h.CU(KindFiniteDomainMdHl, Str.Literal("^finite_domain"));
        h.CU(KindHasPropertiesMdHl, Str.Literal("^has_properties"));
        h.CU(KindUnderstandableMdHl, Str.Literal("^understandable"));
        h.CU(KindIndexDefaultMdHl, Str.Literal("^index_default"));
        h.CU(KindInstanceCountMdHl, Str.Literal("^instance_count"));
        h.CU(KindBriefInferencesMdHl, Str.Literal("^brief_inferences"));
        h.CU(KindInferencesMdHl, Str.Literal("^inferences"));
        h.CI(WeakIdHl);
        h.CI(WeakIdAliasHl);
        h.CI(IcountHl);
        h.CU(EnumerationArrayMdHl, Str.Literal("^enumeration_array"));
        h.CU(FwmatrixSizeHl, Str.Literal("FWMATRIX_SIZE"));
        h.CU(NumDoorsHl, Str.Literal("NUM_DOORS"));
        h.CU(NumRoomsHl, Str.Literal("NUM_ROOMS"));
        h.CU(KindXrefSymbolHl, Str.Literal("kind_ref"));
        h.FU(MkdefFnHl, Str.Literal("mkdef_fn"));
        h.FU(DecrementFnHl, Str.Literal("decrement_fn"));
        h.FU(IncrementFnHl, Str.Literal("increment_fn"));
        h.FU(PrintFnHl, Str.Literal("print_fn"));
        h.FG(PrintDashFnHl, Str.Literal("print_fn"), Str.Literal("E"));
        h.FU(RangerFnHl, Str.Literal("ranger_fn"));
        h.FU(IndexingFnHl, Str.Literal("indexing_fn"));
        h.FU(DefaultClosureFnHl, Str.Literal("default_closure_fn"));
        h.FU(GprFnHl, Str.Literal("gpr_fn"));
        h.FU(InstanceGprFnHl, Str.Literal("instance_gpr_fn"));
        h.CU(InstanceListHl, Str.Literal("instance_list"));
        h.FU(ShowmeFnHl, Str.Literal("showme_fn"));
        h.CS(FirstInstanceHl, Str.Literal("_First"));
        h.CS(NextInstanceHl, Str.Literal("_Next"));
        h.CS(InstancesArrayHl, Str.Literal("_Array"));
        h.CT(BaseIk1Hl, Str.Literal("IK1_Count"));
        h.CT(BaseIk2Hl, Str.Literal("IK2_Count"));
        h.CT(BaseIk3Hl, Str.Literal("IK3_Count"));
        h.CT(BaseIk4Hl, Str.Literal("IK4_Count"));
        h.CT(BaseIk5Hl, Str.Literal("IK5_Count"));
        h.CT(BaseIk6Hl, Str.Literal("IK6_Count"));
        h.CT(BaseIk7Hl, Str.Literal("IK7_Count"));
        h.CT(BaseIk8Hl, Str.Literal("IK8_Count"));
        h.CT(BaseIk9Hl, Str.Literal("IK9_Count"));
        h.CT(BaseIk10Hl, Str.Literal("IK10_Count"));
        h.CS(BaseIkHl, Str.Literal("_Count"));
        h.CG(KindClassHl, Str.Literal("K"));
        h.BeginAP(KindInlinePropertiesHap, Str.Literal("inline_property"), Str.Literal("_inline_property"));
        h.CU(KindInlinePropertyHl, Str.Literal("inline"));
        h.End();
        h.BeginAP(KindConformanceHap, Str.Literal("conformance"), Str.Literal("_conformance"));
        h.CU(ConformedToMdHl, Str.Literal("^conformed_to"));
        h.End();
        h.End();
        h.BeginAP(DerivedKindHap, Str.Literal("derived_kind"), Str.Literal("_derived_kind"));
        h.CU(DkNeededMdHl, Str.Literal("^default_value_needed"));
        h.CU(DkStrongIdHl, Str.Literal("strong_id"));
        h.CG(DkKindHl, Str.Literal("DK"));
        h.CU(DkDefaultValueHl, Str.Literal("default_value"));
        h.End();
        h.BeginAP(KindPropertiesHap, Str.Literal("property"), Str.Literal("_property"));
        h.End();
        h.End();
        h.Begin(LocationRequirements.CompletionSubmodule(I, kinds));
        h.BeginAP(MultiplicationRuleHap, Str.Literal("multiplication_rule"), Str.Literal("_multiplication_rule"));
        h.CU(SetAtMdHl, Str.Literal("^at"));
        h.CU(LeftOperandMdHl, Str.Literal("^left_operand"));
        h.CU(RightOperandMdHl, Str.Literal("^right_operand"));
        h.CU(ResultMdHl, Str.Literal("^result"));
        h.CU(LeftOperandBmMdHl, Str.Literal("^left_operand_benchmark"));
        h.CU(RightOperandBmMdHl, Str.Literal("^right_operand_benchmark"));
        h.CU(ResultBmMdHl, Str.Literal("^result_benchmark"));
        h.End();
        h.End();
        var literals = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("literal_patterns"));
        h.Begin(LocationRequirements.LocalSubmodule(literals));
        h.BeginAP(LiteralPatternsHap, Str.Literal("literal_pattern"), Str.Literal("_literal_pattern"));
        h.FU(LpPrintFnHl, Str.Literal("print_fn"));
        h.FU(LpParseFnHl, Str.Literal("parse_fn"));
        h.End();
        h.End();
        var hints = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("mapping_hints"));
        h.Begin(LocationRequirements.CompletionSubmodule(I, hints));
        h.BeginAP(MappingHintsHap, Str.Literal("mapping_hint"), Str.Literal("_mapping_hint"));
        h.CU(MhFromHl, Str.Literal("^from"));
        h.CU(MhToHl, Str.Literal("^to"));
        h.CU(MhDirHl, Str.Literal("^dir"));
        h.CU(MhAsDirHl, Str.Literal("^as_dir"));
        h.CU(MhNameHl, Str.Literal("^name"));
        h.CU(MhScopeLevelHl, Str.Literal("^scope_level"));
        h.CU(MhScopeInstanceHl, Str.Literal("^scope_instance"));
        h.CU(MhTextHl, Str.Literal("^text"));
        h.CU(MhNumberHl, Str.Literal("^number"));
        h.CU(MhIsNumberHl, Str.Literal("^is_number"));
        h.CU(MhAnnotationHl, Str.Literal("^annotation"));
        h.CU(MhPointSizeHl, Str.Literal("^point_size"));
        h.CU(MhFontHl, Str.Literal("^font"));
        h.CU(MhColourHl, Str.Literal("^colour"));
        h.CU(MhOffsetHl, Str.Literal("^offset"));
        h.CU(MhOffsetFromHl, Str.Literal("^offset_from"));
        h.End();
        h.End();
        var phrases = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("phrases"));
        h.Begin(LocationRequirements.LocalSubmodule(phrases));
        h.BeginAP(PhrasesHap, Str.Literal("phrase"), Str.Literal("_to_phrase"));
        h.BeginAP(ClosuresHap, Str.Literal("closure"), Str.Literal("_closure"));
        h.CU(ClosureDataHl, Str.Literal("closure_data"));
        h.CU(PhraseAliasHl, Str.Literal("phrase_alias"));
        h.End();
        h.BeginAP(RequestsHap, Str.Literal("request"), Str.Literal("_request"));
        h.CU(PhraseSyntaxMdHl, Str.Literal("^phrase_syntax"));
        h.FU(PhraseFnHl, Str.Literal("phrase_fn"));
        h.End();
        h.End();
        h.End();
        h.Begin(LocationRequirements.AnyEnclosure());
        h.BeginAP(LabelStoragesHap, Str.Literal("label_storage"), Str.Literal("_label_storage"));
        h.CU(LabelAssociatedStorageHl, Str.Literal("label_associated_storage"));
        h.End();
        h.End();
        h.Begin(LocationRequirements.CompletionSubmodule(I, phrases));
        h.BeginAP(PhrasebookSuperHeadingHap, Str.Literal("phrasebook_super_heading"), Str.Literal("_phrasebook_super_heading"));
        h.CU(PhrasebookSuperHeadingTextMdHl, Str.Literal("^text"));
        h.BeginAP(PhrasebookHeadingHap, Str.Literal("phrasebook_heading"), Str.Literal("_phrasebook_heading"));
        h.CU(PhrasebookHeadingTextMdHl, Str.Literal("^text"));
        h.BeginAP(PhrasebookEntryHap, Str.Literal("phrasebook_entry"), Str.Literal("_phrasebook_entry"));
        h.CU(PhrasebookEntryTextMdHl, Str.Literal("^text"));
        h.End();
        h.End();
        h.End();
        h.End();
        var properties = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("properties"));
        h.Begin(LocationRequirements.LocalSubmodule(properties));
        h.BeginAP(PropertiesHap, Str.Literal("property"), Str.Literal("_property"));
        h.CU(PropertyNameMdHl, Str.Literal("^name"));
        h.CU(PropertyOrderMdHl, Str.Literal("^source_order"));
        h.CU(PropertyIdHl, Str.Literal("property_id"));
        h.CG(PropertyHl, Str.Literal("P"));
        h.End();
        h.End();
        var relations = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("relations"));
        h.Begin(LocationRequirements.GenericSubmodule(I, relations));
        h.CT(RelsAssertFalseHl, Str.Literal("RELS_ASSERT_FALSE"));
        h.CT(RelsAssertTrueHl, Str.Literal("RELS_ASSERT_TRUE"));
        h.CT(RelsEquivalenceHl, Str.Literal("RELS_EQUIVALENCE"));
        h.CT(RelsListHl, Str.Literal("RELS_LIST"));
        h.CT(RelsLookupAllXHl, Str.Literal("RELS_LOOKUP_ALL_X"));
        h.CT(RelsLookupAllYHl, Str.Literal("RELS_LOOKUP_ALL_Y"));
        h.CT(RelsLookupAnyHl, Str.Literal("RELS_LOOKUP_ANY"));
        h.CT(RelsRouteFindCountHl, Str.Literal("RELS_ROUTE_FIND_COUNT"));
        h.CT(RelsRouteFindHl, Str.Literal("RELS_ROUTE_FIND"));
        h.CT(RelsShowHl, Str.Literal("RELS_SHOW"));
        h.CT(RelsSymmetricHl, Str.Literal("RELS_SYMMETRIC"));
        h.CT(RelsTestHl, Str.Literal("RELS_TEST"));
        h.CT(RelsXUniqueHl, Str.Literal("RELS_X_UNIQUE"));
        h.CT(RelsYUniqueHl, Str.Literal("RELS_Y_UNIQUE"));
        h.CT(RelBlockHeaderHl, Str.Literal("REL_BLOCK_HEADER"));
        h.CT(TtfSumHl, Str.Literal("TTF_sum"));
        h.CT(MeaninglessRrHl, Str.Literal("MEANINGLESS_RR"));
        h.End();
        h.Begin(LocationRequirements.LocalSubmodule(relations));
        h.BeginAP(RelationsHap, Str.Literal("relation"), Str.Literal("_relation"));
        h.CU(RelationNameMdHl, Str.Literal("^name"));
        h.CU(RelationAtMdHl, Str.Literal("^at"));
        h.CU(RelationDescriptionMdHl, Str.Literal("^description"));
        h.CU(RelationTerm0MdHl, Str.Literal("^term0"));
        h.CU(RelationTerm1MdHl, Str.Literal("^term1"));
        h.CU(RelationValueMdHl, Str.Literal("^value"));
        h.CU(RelationCreatorMdHl, Str.Literal("^creator"));
        h.CU(RelationIdHl, Str.Literal("relation_id"));
        h.CG(RelationRecordHl, Str.Literal("Rel_Record"));
        h.CU(BitmapHl, Str.Literal("as_constant"));
        h.CU(AbilitiesHl, Str.Literal("abilities"));
        h.CU(RouteCacheHl, Str.Literal("route_cache"));
        h.FU(HandlerFnHl, Str.Literal("handler_fn"));
        h.FU(RelationInitialiserFnHl, Str.Literal("relation_initialiser_fn"));
        h.FU(GuardF0FnHl, Str.Literal("guard_f0_fn"));
        h.FU(GuardF1FnHl, Str.Literal("guard_f1_fn"));
        h.FU(GuardTestFnHl, Str.Literal("guard_test_fn"));
        h.FU(GuardMakeTrueFnHl, Str.Literal("guard_make_true_fn"));
        h.FU(GuardMakeFalseInameHl, Str.Literal("guard_make_false_iname"));
        h.FU(RelationFnHl, Str.Literal("relation_fn"));
        h.FU(RelationCreatorFnHl, Str.Literal("creator_fn"));
        h.End();
        h.End();
        var rulebooks = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("rulebooks"));
        h.Begin(LocationRequirements.LocalSubmodule(rulebooks));
        h.BeginAP(OutcomesHap, Str.Literal("rulebook_outcome"), Str.Literal("_outcome"));
        h.CU(OutcomeNameMdHl, Str.Literal("^name"));
        h.CU(OutcomeHl, Str.Literal("outcome"));
        h.CU(Rbno4InameHl, Str.Literal("RBNO4_OUTCOME"));
        h.CU(Rbno3InameHl, Str.Literal("RBNO3_OUTCOME"));
        h.CU(Rbno2InameHl, Str.Literal("RBNO2_OUTCOME"));
        h.CU(Rbno1InameHl, Str.Literal("RBNO1_OUTCOME"));
        h.CU(Rbno0InameHl, Str.Literal("RBNO0_OUTCOME"));
        h.End();
        h.BeginAP(RulebooksHap, Str.Literal("rulebook"), Str.Literal("_rulebook"));
        h.CU(RulebookAtMdHl, Str.Literal("^at"));
        h.CU(RulebookNameMdHl, Str.Literal("^name"));
        h.CU(RulebookPnameMdHl, Str.Literal("^printed_name"));
        h.CU(RulebookRunFnMdHl, Str.Literal("^run_fn"));
        h.CU(RulebookVarcMdHl, Str.Literal("^var_creator"));
        h.CU(RulebookIndexIdMdHl, Str.Literal("^index_id"));
        h.CU(RulebookFocusMdHl, Str.Literal("^focus"));
        h.CU(RulebookIdHl, Str.Literal("rulebook_id"));
        h.CU(RulebookTransIdHl, Str.Literal("translated_rulebook_id"));
        h.FU(RunFnHl, Str.Literal("run_fn"));
        h.FU(RulebookStvCreatorFnHl, Str.Literal("stv_creator_fn"));
        h.BeginAP(RulebookEntriesHap, Str.Literal("entry"), Str.Literal("_rulebook_entry"));
        h.CU(RuleEntryMdHl, Str.Literal("^rule"));
        h.CU(TooltipTextMdHl, Str.Literal("^tooltip"));
        h.CU(NextRuleSpecificityMdHl, Str.Literal("^specificity"));
        h.CU(LawAppliedMdHl, Str.Literal("^law"));
        h.CU(BruleNameMdHl, Str.Literal("^name"));
        h.CU(RuleIndexNameMdHl, Str.Literal("^index_name"));
        h.CU(RuleFirstLineMdHl, Str.Literal("^first_line"));
        h.CU(RuleIndexNumberMdHl, Str.Literal("^index_number"));
        h.CU(BruleAtMdHl, Str.Literal("^at"));
        h.CU(RuleDuringMdHl, Str.Literal("^during"));
        h.CU(RuleDuringTextMdHl, Str.Literal("^during_text"));
        h.BeginAP(RuleActionRelevancesHap, Str.Literal("relevant_action"), Str.Literal("_relevant_action"));
        h.CU(RuleActionRelevanceMdHl, Str.Literal("^action"));
        h.End();
        h.End();
        h.BeginAP(RulebookPlacementsHap, Str.Literal("placement"), Str.Literal("_rulebook_placement"));
        h.CU(PlacementTextMdHl, Str.Literal("^text"));
        h.CU(PlacementAtMdHl, Str.Literal("^at"));
        h.End();
        h.CU(RulebookAutomaticMdHl, Str.Literal("^automatically_generated"));
        h.CU(RulebookDefaultSucceedsMdHl, Str.Literal("^default_succeeds"));
        h.CU(RulebookDefaultFailsMdHl, Str.Literal("^default_fails"));
        h.BeginAP(RulebookOutcomesHap, Str.Literal("outcome"), Str.Literal("_rulebook_outcome"));
        h.CU(OutcomeTextMdHl, Str.Literal("^text"));
        h.CU(OutcomeSucceedsMdHl, Str.Literal("^succeeds"));
        h.CU(OutcomeFailsMdHl, Str.Literal("^fails"));
        h.CU(OutcomeIsDefaultMdHl, Str.Literal("^is_default"));
        h.End();
        h.End();
        h.End();
        var rules = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("rules"));
        h.Begin(LocationRequirements.LocalSubmodule(rules));
        h.BeginAP(RulesHap, Str.Literal("rule"), Str.Literal("_rule"));
        h.CU(RuleAnchorHl, Str.Literal("anchor"));
        h.CU(RuleNameMdHl, Str.Literal("^name"));
        h.CU(RulePreambleMdHl, Str.Literal("^preamble"));
        h.CU(RulePnameMdHl, Str.Literal("^printed_name"));
        h.CU(RuleAtMdHl, Str.Literal("^at"));
        h.CU(RuleValueMdHl, Str.Literal("^value"));
        h.CU(RuleTimedMdHl, Str.Literal("^timed"));
        h.CU(RuleTimedForMdHl, Str.Literal("^timed_for"));
        h.BeginAP(TimedRuleTriggerHap, Str.Literal("timed_rule_trigger"), Str.Literal("_timed_rule_trigger"));
        h.CU(RuleUsedAtMdHl, Str.Literal("^used_at"));
        h.End();
        h.FU(ShellFnHl, Str.Literal("shell_fn"));
        h.FU(RuleFnHl, Str.Literal("rule_fn"));
        h.CU(ExteriorRuleHl, Str.Literal("exterior_rule"));
        h.FS(ResponderFnHl, Str.Literal("responder_fn"), Str.Literal("M"));
        h.BeginAP(ResponsesHap, Str.Literal("response"), Str.Literal("_response"));
        h.CU(RespValueMdHl, Str.Literal("^value"));
        h.CU(RuleMdHl, Str.Literal("^rule"));
        h.CU(MarkerMdHl, Str.Literal("^marker"));
        h.CU(IndexTextMdHl, Str.Literal("^index_text"));
        h.CU(GroupHl, Str.Literal("^group"));
        h.CU(AsConstantHl, Str.Literal("response_id"));
        h.CU(AsBlockConstantHl, Str.Literal("as_block_constant"));
        h.CU(ParkingArrayHl, Str.Literal("response_local_parking"));
        h.FU(LauncherHl, Str.Literal("launcher"));
        h.End();
        h.BeginAP(DeferredResponsesHap, Str.Literal("deferred_response"), Str.Literal("_deferred_response"));
        h.CU(DefResponseIdHl, Str.Literal("deferred_response_id"));
        h.End();
        h.BeginAP(RuleApplicabilityConditionsHap, Str.Literal("applicability_condition"), Str.Literal("_applicability_condition"));
        h.CU(AcTextMdHl, Str.Literal("^text"));
        h.CU(AcAtMdHl, Str.Literal("^at"));
        h.End();
        h.End();
        h.End();
        var tables = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("tables"));
        h.Begin(LocationRequirements.LocalSubmodule(tables));
        h.BeginAP(TablesHap, Str.Literal("table"), Str.Literal("_table"));
        h.CU(TableNameMdHl, Str.Literal("^name"));
        h.CU(TablePnameMdHl, Str.Literal("^printed_name"));
        h.CU(TableValueMdHl, Str.Literal("^value"));
        h.CU(RankingTableMdHl, Str.Literal("^ranking_table"));
        h.CU(TableRowsMdHl, Str.Literal("^rows"));
        h.CU(TableBlankRowsMdHl, Str.Literal("^blank_rows"));
        h.CU(TableBlankRowsForMdHl, Str.Literal("^blank_rows_for_each"));
        h.CU(TableDefinesMdHl, Str.Literal("^defines"));
        h.CU(TableDefinesTextMdHl, Str.Literal("^defines_text"));
        h.CU(TableDefinesAtMdHl, Str.Literal("^defines_at"));
        h.CU(TableIdHl, Str.Literal("table_id"));
        h.CU(TableDataHl, Str.Literal("table_data"));
        h.BeginAP(TableColumnUsagesHap, Str.Literal("column"), Str.Literal("_table_column_usage"));
        h.CU(ColumnDataHl, Str.Literal("column_data"));
        h.CU(ColumnIdentityHl, Str.Literal("column_identity"));
        h.CU(ColumnBitsHl, Str.Literal("column_bits"));
        h.CU(ColumnBlanksHl, Str.Literal("column_blanks"));
        h.CU(ColumnBlankDataHl, Str.Literal("^column_blank_data"));
        h.End();
        h.BeginAP(TableContributionHap, Str.Literal("contribution"), Str.Literal("_table_contribution"));
        h.CU(TableContributionAtMdHl, Str.Literal("^at"));
        h.End();
        h.End();
        h.End();
        var tableColumns = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("table_columns"));
        h.Begin(LocationRequirements.LocalSubmodule(tableColumns));
        h.BeginAP(TableColumnsHap, Str.Literal("table_column"), Str.Literal("_table_column"));
        h.CU(TableColumnIdHl, Str.Literal("table_column_id"));
        h.CU(TableColumnNameMdHl, Str.Literal("^name"));
        h.CU(TableColumnContentsMdHl, Str.Literal("^contents"));
        h.CU(TableColumnKindMdHl, Str.Literal("^column_kind"));
        h.End();
        h.End();
        var useOptions = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("use_options"));
        h.Begin(LocationRequirements.LocalSubmodule(useOptions));
        h.BeginAP(UseOptionsHap, Str.Literal("use_option"), Str.Literal("_use_option"));
        h.CU(UseOptionMdHl, Str.Literal("^name"));
        h.CU(UseOptionUsedAtMdHl, Str.Literal("^at"));
        h.CU(UseOptionPnameMdHl, Str.Literal("^printed_name"));
        h.CU(UseOptionOnMdHl, Str.Literal("^active"));
        h.CU(SourceFileScopedMdHl, Str.Literal("^source_file_scoped"));
        h.CU(UsedInSourceTextMdHl, Str.Literal("^used_in_source_text"));
        h.CU(UsedInOptionsMdHl, Str.Literal("^used_in_options"));
        h.CU(UsedInExtensionMdHl, Str.Literal("^used_in_extension"));
        h.CU(UseOptionCvMdHl, Str.Literal("^configured_value"));
        h.CU(UseOptionIdHl, Str.Literal("use_option_id"));
        h.End();
        h.End();
        var variables = LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("variables"));
        h.Begin(LocationRequirements.LocalSubmodule(variables));
        h.BeginAP(VariablesHap, Str.Literal("variable"), Str.Literal("_variable"));
        h.CU(VariableNameMdHl, Str.Literal("^name"));
        h.CU(VariableAtMdHl, Str.Literal("^at"));
        h.CU(VariableHeadingMdHl, Str.Literal("^heading"));
        h.CU(VariableIndexableMdHl, Str.Literal("^indexable"));
        h.CU(VariableUnderstoodMdHl, Str.Literal("^understood"));
        h.CU(VariableContentsMdHl, Str.Literal("^contents"));
        h.CU(VariableDocumentationMdHl, Str.Literal("^documentation"));
        h.CU(VariableCounterpartMdHl, Str.Literal("^counterpart"));
        h.CG(VariableHl, Str.Literal("V"));
        h.FT(CommandprompttextHl, Str.Literal("command_prompt_text_fn"), Str.Literal("CommandPromptText"));
        h.CT(InitialMaxScoreHl, Str.Literal("INITIAL_MAX_SCORE"));
        h.End();
        h.End();
        h.Begin(LocationRequirements.AnyEnclosure());
        h.BeginAP(LiteralsHap, Str.Literal("literal"), Str.Literal("_literal"));
        h.CU(TextLiteralHl, Str.Literal("text"));
        h.CU(UtextLiteralHl, Str.Literal("utext"));
        h.CU(ListLiteralHl, Str.Literal("list"));
        h.CU(TextSubstitutionHl, Str.Literal("ts_array"));
        h.FU(TextSubstitutionFnHl, Str.Literal("ts_fn"));
        h.End();
        h.BeginAP(PropositionsHap, Str.Literal("proposition"), Str.Literal("_proposition"));
        h.FU(PropositionHl, Str.Literal("prop"));
        h.End();
        h.BeginAP(BlockConstantsHap, Str.Literal("block_constant"), Str.Literal("_block_constant"));
        h.CU(BlockConstantHl, Str.Literal("bc"));
        h.End();
        h.BeginAP(BoxQuotationsHap, Str.Literal("block_constant"), Str.Literal("_box_quotation"));
        h.CU(BoxFlagHl, Str.Literal("quotation_flag"));
        h.FU(BoxQuotationFnHl, Str.Literal("quotation_fn"));
        h.End();
        h.BeginAP(GroupsTogetherHap, Str.Literal("group_together"), Str.Literal("_group_together"));
        h.FU(GroupTogetherFnHl, Str.Literal("group_together_fn"));
        h.End();
        h.BeginAP(LoopsOverScopeHap, Str.Literal("loop_over_scope"), Str.Literal("_loop_over_scope"));
        h.FG(LoopOverScopeFnHl, Str.Literal("loop_over_scope_fn"), Str.Literal("LOS"));
        h.End();
        h.CU(RtpHl, Str.Literal("rtp"));
        h.BeginAP(DigitManagersHap, Str.Literal("digit_manager"), Str.Literal("_digit_manager"));
        h.CU(DigitManagerHl, Str.Literal("dm"));
        h.End();
        h.End();
        h.Begin(LocationRequirements.ThisExoticPackage(KObjectXpackage));
        h.CT(CapshortnameHl, Str.Literal("cap_short_name"));
        h.End();
        h.Begin(LocationRequirements.ThisExoticPackage(KNumberXpackage));
        h.FT(DecimalTokenInnerHl, Str.Literal("gpr_fn"), Str.Literal("DECIMAL_TOKEN_INNER"));
        h.End();
        h.Begin(LocationRequirements.ThisExoticPackage(KTimeXpackage));
        h.FT(TimeTokenInnerHl, Str.Literal("gpr_fn"), Str.Literal("TIME_TOKEN_INNER"));
        h.End();
        h.Begin(LocationRequirements.ThisExoticPackage(KTruthStateXpackage));
        h.FT(TruthStateTokenInnerHl, Str.Literal("gpr_fn"), Str.Literal("TRUTH_STATE_TOKEN_INNER"));
        h.End();
        h.Begin(LocationRequirements.ArchitecturalPackage(I));
        h.CT(SelfHl, Str.Literal("self"));
        h.CT(NullHl, Str.Literal("NULL"));
        h.CT(MaxPositiveNumberHl, Str.Literal("MAX_POSITIVE_NUMBER"));
        h.CT(MinNegativeNumberHl, Str.Literal("MIN_NEGATIVE_NUMBER"));
        h.End();
        var selfIname = Find(cm, SelfHl)!;
        selfIname.Symbol = LargeScale.FindArchitecturalSymbol(I, Str.Literal("self"));
        InterNames.ToSymbol(Find(cm, MaxPositiveNumberHl)!);
        InterNames.ToSymbol(Find(cm, MinNegativeNumberHl)!);
        InterNames.ToSymbol(Find(cm, NullHl)!);
        h.EndDeclarations();
    }

    // ------------------------------------------------------------------------
    // Kind defaults

    public static int KindDefault(CompilerModule cm, KindConstructor? con, TextStream? interConstantName)
    {
        var rt = cm.Runtime;
        for (var i = 0; i < rt.NoKindDefaultsUsed; i++)
            if (con == rt.KindDefaultsUsed[i])
                return KindDefault1Hl + i;
        if (rt.NoKindDefaultsUsed >= MaxKindDefaults)
            InternalErrorException.Raise("too many Neptune file-defined kinds have default values", "inform7/runtime-module/Chapter 2/Hierarchy.w", 2132);
        var plug = LocationRequirements.Plug();
        var hl = KindDefault1Hl + rt.NoKindDefaultsUsed;
        rt.KindDefaultsUsed[rt.NoKindDefaultsUsed++] = con;
        HierarchyLocations.Con(Emit.Tree(cm), hl, interConstantName, plug);
        return hl;
    }

    public static PackageRequest? ExoticPackage(CompilerModule cm, int x)
    {
        switch (x)
        {
            case KObjectXpackage: return RTKindConstructors.KindPackage(cm, cm.Kinds.KObject);
            case KNumberXpackage: return RTKindConstructors.KindPackage(cm, cm.Kinds.KNumber);
            case KTimeXpackage: return RTKindConstructors.KindPackage(cm, cm.Values.KTime);
            case KTruthStateXpackage: return RTKindConstructors.KindPackage(cm, cm.Kinds.KTruthState);
        }
        InternalErrorException.Raise("unknown exotic package", "inform7/runtime-module/Chapter 2/Hierarchy.w", 2151);
        return null;
    }

    // ------------------------------------------------------------------------
    // Finding and making inames

    public static InterName? Find(CompilerModule cm, int id) => HierarchyLocations.Iname(Emit.Tree(cm), id);

    public static InterName? MakeInameIn(CompilerModule cm, int id, PackageRequest? P) =>
        HierarchyLocations.MakeInameIn(Emit.Tree(cm), id, P);

    public static InterName? MakeInameWithMemo(CompilerModule cm, int id, PackageRequest? P, Wording W) =>
        HierarchyLocations.MakeInameWithMemo(Emit.Tree(cm), id, P, W);

    public static InterName? MakeInameWithShorterMemo(CompilerModule cm, int id, PackageRequest? P, Wording W) =>
        HierarchyLocations.MakeInameWithShorterMemo(Emit.Tree(cm), id, P, W);

    public static InterName? MakeInameWithMemoAndValue(CompilerModule cm, int id, PackageRequest? P, Wording W, int x) =>
        HierarchyLocations.MakeInameWithMemoAndValue(Emit.Tree(cm), id, P, W, x);

    public static InterName? MakeInameWithShorterMemoAndValue(CompilerModule cm, int id, PackageRequest? P, Wording W, int x) =>
        HierarchyLocations.MakeInameWithShorterMemoAndValue(Emit.Tree(cm), id, P, W, x);

    public static InterName? DeriveInameIn(CompilerModule cm, int id, InterName? from, PackageRequest? P) =>
        HierarchyLocations.DeriveInameIn(Emit.Tree(cm), id, from, P);

    public static InterName? DeriveInameInTranslating(CompilerModule cm, int id, InterName? from, PackageRequest? P) =>
        HierarchyLocations.DeriveInameInTranslating(Emit.Tree(cm), id, from!, P);

    public static InterName? MakeInameWithSpecificTranslation(CompilerModule cm, int id, TextStream? name, PackageRequest? P) =>
        HierarchyLocations.MakeInameWithSpecificTranslation(Emit.Tree(cm), id, name, P);

    public static void MakeAvailable(CompilerModule cm, InterName? iname)
    {
        var maAs = InterNames.GetTranslation(iname!);
        if (Str.Len(maAs) == 0) maAs = InterNames.ToText(iname);
        LargeScale.PackageType(Emit.Tree(cm), Str.Literal("_linkage"));
        var S = InterNames.ToSymbol(iname!);
        Wiring.Socket(Emit.Tree(cm), maAs, S);
    }

    public static void MakeAvailableOnePerNameOnly(CompilerModule cm, InterName? iname)
    {
        var maAs = InterNames.GetTranslation(iname!);
        if (Str.Len(maAs) == 0) maAs = InterNames.ToText(iname);
        LargeScale.PackageType(Emit.Tree(cm), Str.Literal("_linkage"));
        var S = InterNames.ToSymbol(iname!);
        Wiring.SocketOnePerNameOnly(Emit.Tree(cm), maAs, S);
    }

    // ------------------------------------------------------------------------
    // Packages

    public static PackageRequest? Package(CompilerModule cm, CompilationUnit? C, int hapId)
    {
        var M = C is not null ? CompilationUnits.ToModulePackage(cm, C) : null;
        return HierarchyLocations.AttachNewPackage(Emit.Tree(cm), M, null, hapId);
    }

    public static PackageRequest? LocalPackage(CompilerModule cm, int hapId) =>
        LocalPackageTo(cm, hapId, cm.Syntax.CurrentSentence);

    public static PackageRequest? LocalPackageTo(CompilerModule cm, int hapId, ParseNode? at) =>
        Package(cm, CompilationUnits.Find(cm, at), hapId);

    public static PackageRequest? SynopticPackage(CompilerModule cm, int hapId) =>
        HierarchyLocations.AttachNewPackage(Emit.Tree(cm), null, null, hapId);

    public static PackageRequest? CompletionPackage(CompilerModule cm, int hapId) =>
        HierarchyLocations.AttachNewPackage(Emit.Tree(cm), null, null, hapId);

    public static PackageRequest? PackageWithin(CompilerModule cm, int hapId, PackageRequest? super) =>
        HierarchyLocations.AttachNewPackage(Emit.Tree(cm), null, super, hapId);

    public static PackageRequest? MakePackageIn(CompilerModule cm, int id, PackageRequest? P) =>
        HierarchyLocations.Subpackage(Emit.Tree(cm), id, P);

    // ------------------------------------------------------------------------
    // Metadata

    public static void ApplyMetadata(CompilerModule cm, PackageRequest? P, int id, TextStream? value)
    {
        var iname = MakeInameIn(cm, id, P);
        Emit.TextConstant(cm, iname, value);
    }

    public static void ApplyMetadataFromNumber(CompilerModule cm, PackageRequest? P, int id, uint N)
    {
        var iname = MakeInameIn(cm, id, P);
        Emit.NumericConstant(cm, iname, N);
    }

    public static void ApplyMetadataFromIname(CompilerModule cm, PackageRequest? P, int id, InterName? val)
    {
        var iname = MakeInameIn(cm, id, P);
        Emit.InameConstant(cm, iname, cm.Kinds.KValue, val);
    }

    public static void ApplyMetadataFromWording(CompilerModule cm, PackageRequest? P, int id, Wording W)
    {
        var ANT = Str.New();
        cm.Foundation.WriteTo(ANT, "%W", W);
        ApplyMetadata(cm, P, id, ANT);
    }

    public static void ApplyMetadataFromRawWording(CompilerModule cm, PackageRequest? P, int id, Wording W)
    {
        var ANT = Str.New();
        cm.Foundation.WriteTo(ANT, "%+W", W);
        ApplyMetadata(cm, P, id, ANT);
    }

    public static void ApplyMetadataFromFilename(CompilerModule cm, PackageRequest? P, int id, Filename? F)
    {
        var asText = Str.New();
        cm.Foundation.WriteTo(asText, "%f", F);
        ApplyMetadata(cm, P, id, asText);
    }

    public static void ApplyMetadataFromHeading(CompilerModule cm, PackageRequest? P, int id, Heading? h) =>
        ApplyMetadataFromIname(cm, P, id, CompletionModule.HeadingId(cm, h));
}
