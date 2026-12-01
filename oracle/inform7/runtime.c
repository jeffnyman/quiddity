/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 404 "inform7/runtime-module/Chapter 5/Instances.w"
nonterminal *map_name_abbreviation_omission_words_NTM = NULL;

#line 386 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
nonterminal *silently_modifier_NTM = NULL;

#line 534 "inform7/runtime-module/Chapter 5/Rulebooks.w"
nonterminal *notable_rulebook_outcomes_NTM = NULL;

#line 305 "inform7/runtime-module/Chapter 5/Variables.w"
nonterminal *value_understood_variable_name_NTM = NULL;

#line 726 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
nonterminal *traditional_class_number_NTM = NULL;

#line 140 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
nonterminal *heading_with_parenthesis_NTM = NULL;

#line 145 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
nonterminal *heading_name_hyphenated_NTM = NULL;

#line 21 "inform7/runtime-module/Chapter 1/Runtime Module.w"
void RuntimeModule__start(void) {
	Memory__reason_name(EMIT_ARRAY_MREASON, "emitter array storage");
	Memory__reason_name(PARTITION_MREASON, "initial state for relations in groups");
	Memory__reason_name(RELATION_CONSTRUCTION_MREASON, "relation bitmap storage");
	Log__declare_aspect(HIERARCHY_DA, U"inter hierarchy", FALSE, FALSE);
	Log__declare_aspect(USE_OPTIONS_DA, U"use options", FALSE, FALSE);
}
void RuntimeModule__end(void) {
}

#line 26 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__log(void) {
	if (Log__aspect_switched_on(HIERARCHY_DA)) {
		LOG("+==============================================================+\n");
		LOG("Inventory of current Inter tree:\n");
		LOG("+--------------------------------------------------------------+\n");
		LOG_INDENT;
		InvTarget__inv_to(DL, Emit__tree());
		LOG_OUTDENT;
		LOG("+==============================================================+\n\n");
	}
}

#line 165 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__establish(void) {
	Packaging__incarnate(LargeScale__module_request(Emit__tree(), TL_IS_7549)->where_found);
	SynopticHierarchy__establish(Emit__tree());
	KitHierarchy__establish(Emit__tree());
	H_BEGIN_DECLARATIONS
	
{
#line 177 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	
{
#line 248 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *basics = LargeScale__register_submodule_identity(TL_IS_7550);

	H_BEGIN(LocationRequirements__completion_submodule(I, basics))
		H_C_T(I7_VERSION_NUMBER_HL,           TL_IS_7551)
		H_C_T(I7_FULL_VERSION_NUMBER_HL,      TL_IS_7552)
		H_C_T(VM_MD_HL,                       TL_IS_7553)
		H_C_T(VM_ICON_MD_HL,                  TL_IS_7554)
		H_C_T(LANGUAGE_ELEMENTS_USED_MD_HL,   TL_IS_7555)
		H_C_T(LANGUAGE_ELEMENTS_NOT_USED_MD_HL, TL_IS_7556)
		H_C_T(MEMORY_ECONOMY_MD_HL,           TL_IS_7557)
		H_C_T(MEMORY_HEAP_SIZE_HL,            TL_IS_7558)
		H_C_T(LOCALPARKING_HL,                TL_IS_7559)
		H_C_T(RNG_SEED_AT_START_OF_PLAY_HL,   TL_IS_7560)
		H_C_T(MAX_INDEXED_FIGURES_HL,         TL_IS_7561)
		H_C_T(COPYRIGHT_LICENCES_HL,          TL_IS_7562)
		H_C_T(MAX_FRAME_SIZE_NEEDED_HL,       TL_IS_7563)
		H_F_T(SUBMAIN_HL,                     TL_IS_7564, TL_IS_7565)
		H_C_T(AFTER_ACTION_HOOK_HL,           TL_IS_7566)
		H_BEGIN_AP(HEADINGS_HAP,              TL_IS_7567, TL_IS_7568)
			H_C_U(HEADING_INDEXABLE_MD_HL,    TL_IS_7569)
			H_C_U(HEADING_TEXT_MD_HL,         TL_IS_7570)
			H_C_U(HEADING_PARTS_MD_HL,        TL_IS_7571)
			H_C_U(HEADING_PART1_MD_HL,        TL_IS_7572)
			H_C_U(HEADING_PART2_MD_HL,        TL_IS_7573)
			H_C_U(HEADING_PART3_MD_HL,        TL_IS_7574)
			H_C_U(HEADING_AT_MD_HL,           TL_IS_7575)
			H_C_U(HEADING_LEVEL_MD_HL,        TL_IS_7576)
			H_C_U(HEADING_INDENTATION_MD_HL,  TL_IS_7577)
			H_C_U(HEADING_WORD_COUNT_MD_HL,   TL_IS_7578)
			H_C_U(HEADING_SUMMARY_MD_HL,      TL_IS_7579)
			H_C_U(HEADING_ID_HL,              TL_IS_7580)
		H_END
		H_BEGIN_AP(RTPS_HAP,                  TL_IS_7581, TL_IS_7582)
			H_C_U(RTP_SOURCE_HL,              TL_IS_7583)
		H_END
		H_BEGIN_AP(DEBUGGING_ASPECTS_HAP,     TL_IS_7584, TL_IS_7585)
			H_C_U(DEBUGGING_ASPECT_NAME_MD_HL, TL_IS_7586)
			H_C_U(DEBUGGING_ASPECT_USED_MD_HL, TL_IS_7587)
		H_END
	H_END

}
#line 177 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 307 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	H_BEGIN(LocationRequirements__any_package_of_type(TL_IS_7588))
		H_C_U(EXT_CATEGORY_MD_HL,       TL_IS_7589)
		H_C_U(EXT_AT_MD_HL,             TL_IS_7590)
		H_C_U(EXT_TITLE_MD_HL,          TL_IS_7591)
		H_C_U(EXT_AUTHOR_MD_HL,         TL_IS_7592)
		H_C_U(EXT_VERSION_MD_HL,        TL_IS_7593)
		H_C_U(EXT_CREDIT_MD_HL,         TL_IS_7594)
		H_C_U(EXT_EXTRA_CREDIT_MD_HL,   TL_IS_7595)
		H_C_U(EXT_MODESTY_MD_HL,        TL_IS_7596)
		H_C_U(EXT_WORD_COUNT_MD_HL,     TL_IS_7597)
		H_C_U(EXT_INCLUDED_AT_MD_HL,    TL_IS_7598)
		H_C_U(EXT_INCLUDED_BY_MD_HL,    TL_IS_7599)
		H_C_U(EXT_AUTO_INCLUDED_MD_HL,  TL_IS_7600)
		H_C_U(EXT_STANDARD_MD_HL,       TL_IS_7601)
		H_C_U(EXTENSION_ID_HL,          TL_IS_7602)
	H_END

}
#line 178 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 378 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *actions = LargeScale__register_submodule_identity(TL_IS_7603);

	H_BEGIN(LocationRequirements__local_submodule(actions))
		H_BEGIN_AP(ACTIONS_HAP, TL_IS_7604, TL_IS_7605)
			H_C_U(ACTION_NAME_MD_HL,             TL_IS_7606)
			H_C_U(ACTION_DISPLAY_NAME_MD_HL,     TL_IS_7607)
			H_C_U(ACTION_PAST_NAME_MD_HL,        TL_IS_7608)
			H_C_U(ACTION_AT_MD_HL,               TL_IS_7609)
			H_C_U(ACTION_VARC_MD_HL,             TL_IS_7610)
			H_C_U(DEBUG_ACTION_MD_HL,            TL_IS_7611)
			H_C_U(ACTION_DSHARP_MD_HL,           TL_IS_7612)
			H_C_U(NO_CODING_MD_HL,               TL_IS_7613)
			H_C_U(OUT_OF_WORLD_MD_HL,            TL_IS_7614)
			H_C_U(REQUIRES_LIGHT_MD_HL,          TL_IS_7615)
			H_C_U(CAN_HAVE_NOUN_MD_HL,           TL_IS_7616)
			H_C_U(CAN_HAVE_SECOND_MD_HL,         TL_IS_7617)
			H_C_U(NOUN_ACCESS_MD_HL,             TL_IS_7618)
			H_C_U(SECOND_ACCESS_MD_HL,           TL_IS_7619)
			H_C_U(NOUN_KIND_MD_HL,               TL_IS_7620)
			H_C_U(SECOND_KIND_MD_HL,             TL_IS_7621)
			H_C_U(ACTION_CHECK_MD_HL,            TL_IS_7622)
			H_C_U(ACTION_CARRY_OUT_MD_HL,        TL_IS_7623)
			H_C_U(ACTION_REPORT_MD_HL,           TL_IS_7624)
			H_C_U(ACTION_INDEX_HEADING_MD_HL,    TL_IS_7625)
			H_C_U(ACTION_INDEX_SUBHEADING_MD_HL, TL_IS_7626)
			H_C_U(ACTION_SPECIFICATION_MD_HL,    TL_IS_7627)
			H_C_U(ACTION_DESCRIPTION_MD_HL,      TL_IS_7628)
			H_C_U(ACTION_ID_HL,                  TL_IS_7629)
			H_C_G(ACTION_BASE_NAME_HL,           TL_IS_7630)
			H_C_T(WAIT_HL,                       TL_IS_7631)
			H_C_I(TRANSLATED_BASE_NAME_HL)
			H_C_P(DOUBLE_SHARP_NAME_HL,          TL_IS_7632)
			H_F_S(PERFORM_FN_HL,                 TL_IS_7633, TL_IS_7634)
			H_F_S(DEBUG_ACTION_FN_HL,            TL_IS_7635, TL_IS_7636)
			H_PKG(CHECK_RB_HL,                   TL_IS_7637, TL_IS_7638)
			H_PKG(CARRY_OUT_RB_HL,               TL_IS_7639, TL_IS_7640)
			H_PKG(REPORT_RB_HL,                  TL_IS_7641, TL_IS_7642)
			H_C_U(ACTION_SHV_ID_HL,              TL_IS_7643)
			H_F_U(ACTION_STV_CREATOR_FN_HL,      TL_IS_7644)
			H_BEGIN_AP(CG_LINES_PRODUCING_HAP,   TL_IS_7645, TL_IS_7646)
				H_C_U(CG_LINE_PRODUCING_MD_HL,   TL_IS_7647)
			H_END
			H_BEGIN_AP(ACTION_VARIABLES_HAP, TL_IS_7648, TL_IS_7649)
				H_C_U(ACTION_VAR_NAME_MD_HL,     TL_IS_7650)
				H_C_U(ACTION_VAR_AT_MD_HL,       TL_IS_7651)
				H_C_U(ACTION_VAR_DOCUMENTATION_MD_HL, TL_IS_7652)
				H_C_U(ACTION_VAR_KIND_MD_HL,     TL_IS_7653)
			H_END
		H_END
	H_END

	submodule_identity *naps = LargeScale__register_submodule_identity(TL_IS_7654);

	H_BEGIN(LocationRequirements__local_submodule(naps))
		H_BEGIN_AP(NAMED_ACTION_PATTERNS_HAP, TL_IS_7655, TL_IS_7656)
			H_F_U(NAP_FN_HL,                  TL_IS_7657)
			H_C_U(NAP_NAME_MD_HL,             TL_IS_7658)
			H_C_U(NAP_AT_MD_HL,               TL_IS_7659)
			H_BEGIN_AP(NAMED_ACTION_ENTRIES_HAP, TL_IS_7660, TL_IS_7661)
				H_C_U(NAPE_TEXT_MD_HL,         TL_IS_7662)
				H_C_U(NAPE_AT_MD_HL,           TL_IS_7663)
			H_END
		H_END
	H_END

}
#line 179 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 471 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *activities = LargeScale__register_submodule_identity(TL_IS_7664);

	H_BEGIN(LocationRequirements__local_submodule(activities))
		H_BEGIN_AP(ACTIVITIES_HAP,            TL_IS_7665, TL_IS_7666)

			H_C_U(ACTIVITY_NAME_MD_HL,        TL_IS_7667)
			H_C_U(ACTIVITY_AT_MD_HL,          TL_IS_7668)
			H_C_U(ACTIVITY_BEFORE_MD_HL,      TL_IS_7669)
			H_C_U(ACTIVITY_FOR_MD_HL,         TL_IS_7670)
			H_C_U(ACTIVITY_AFTER_MD_HL,       TL_IS_7671)
			H_C_U(ACTIVITY_EMPTY_MD_HL,       TL_IS_7672)
			H_C_U(ACTIVITY_UFA_MD_HL,         TL_IS_7673)
			H_C_U(ACTIVITY_HID_MD_HL,         TL_IS_7674)
			H_C_U(ACTIVITY_VAR_CREATOR_MD_HL, TL_IS_7675)
			H_C_U(ACTIVITY_DOCUMENTATION_MD_HL, TL_IS_7676)
			H_C_U(ACTIVITY_INDEX_ID_MD_HL,    TL_IS_7677)
			H_BEGIN_AP(ACTIVITY_XREFS_HAP,    TL_IS_7678, TL_IS_7679)
				H_C_U(XREF_TEXT_MD_HL,        TL_IS_7680)
				H_C_U(XREF_AT_MD_HL,          TL_IS_7681)
			H_END
			H_C_U(ACTIVITY_ID_HL,             TL_IS_7682)
			H_C_G(ACTIVITY_VALUE_HL,          TL_IS_7683)
			H_PKG(ACTIVITY_BEFORE_RB_HL,      TL_IS_7684, TL_IS_7685)
			H_PKG(ACTIVITY_FOR_RB_HL,         TL_IS_7686, TL_IS_7687)
			H_PKG(ACTIVITY_AFTER_RB_HL,       TL_IS_7688, TL_IS_7689)
			H_C_U(ACTIVITY_SHV_ID_HL,         TL_IS_7690)
			H_F_U(ACTIVITY_VARC_FN_HL,        TL_IS_7691)
		H_END
	H_END

}
#line 180 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 515 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *adjectives = LargeScale__register_submodule_identity(TL_IS_7692);

	H_BEGIN(LocationRequirements__local_submodule(adjectives))
		H_BEGIN_AP(ADJECTIVES_HAP,            TL_IS_7693, TL_IS_7694)
			H_C_U(ADJECTIVE_HL,               TL_IS_7695)
			H_C_U(ADJECTIVE_TEXT_MD_HL,       TL_IS_7696)
			H_C_U(ADJECTIVE_INDEX_MD_HL,      TL_IS_7697)
			H_BEGIN_AP(ADJECTIVE_TASKS_HAP,   TL_IS_7698, TL_IS_7699)
				H_F_U(TASK_FN_HL,             TL_IS_7700)
			H_END
		H_END
		H_BEGIN_AP(MEASUREMENTS_HAP,          TL_IS_7701, TL_IS_7702)
			H_F_G(MEASUREMENT_FN_HL,          TL_IS_7703, TL_IS_7704)
		H_END
		H_BEGIN_AP(ADJECTIVE_PHRASES_HAP,     TL_IS_7705, TL_IS_7706)
			H_F_G(DEFINITION_FN_HL,           TL_IS_7707, TL_IS_7708)
		H_END
	H_END

}
#line 181 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 562 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *bibliographic = LargeScale__register_submodule_identity(TL_IS_7709);

	H_BEGIN(LocationRequirements__completion_submodule(I, bibliographic))
		H_C_T(UUID_ARRAY_HL,                  TL_IS_7710)
		H_D_T(STORY_HL,                       TL_IS_7711, TL_IS_7712)
		H_D_T(HEADLINE_HL,                    TL_IS_7713, TL_IS_7714)
		H_D_T(STORY_AUTHOR_HL,                TL_IS_7715, TL_IS_7716)
		H_D_T(RELEASE_HL,                     TL_IS_7717, TL_IS_7718)
		H_D_T(SERIAL_HL,                      TL_IS_7719, TL_IS_7720)
		H_C_T(IFID_MD_HL,                     TL_IS_7721)
		H_C_T(STORY_MD_HL,                    TL_IS_7722)
		H_C_T(HEADLINE_MD_HL,                 TL_IS_7723)
		H_C_T(GENRE_MD_HL,                    TL_IS_7724)
		H_C_T(AUTHOR_MD_HL,                   TL_IS_7725)
		H_C_T(RELEASE_MD_HL,                  TL_IS_7726)
		H_C_T(STORY_VERSION_MD_HL,            TL_IS_7727)
		H_C_T(SERIAL_MD_HL,                   TL_IS_7728)
		H_C_T(LANGUAGE_MD_HL,                 TL_IS_7729)
		H_C_T(DESCRIPTION_MD_HL,              TL_IS_7730)
		H_C_T(LICENCE_MD_HL,                  TL_IS_7731)
		H_C_T(COPYRIGHT_MD_HL,                TL_IS_7732)
		H_C_T(ORIGIN_URL_MD_HL,               TL_IS_7733)
		H_C_T(RIGHTS_HISTORY_MD_HL,           TL_IS_7734)
		H_C_T(EPISODE_NUMBER_MD_HL,           TL_IS_7735)
		H_C_T(SERIES_NAME_MD_HL,              TL_IS_7736)
		H_C_T(YEAR_MD_HL,                     TL_IS_7737)
	H_END

}
#line 182 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 603 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *chronology = LargeScale__register_submodule_identity(TL_IS_7738);

	H_BEGIN(LocationRequirements__local_submodule(chronology))
		H_BEGIN_AP(PAST_TENSE_CONDS_HAP, TL_IS_7739, TL_IS_7740)
			H_C_U(PTC_ID_HL,                  TL_IS_7741)
			H_C_U(PTC_VALUE_MD_HL,            TL_IS_7742)
			H_F_G(PTC_FN_HL,                  TL_IS_7743, TL_IS_7744)
		H_END
		H_BEGIN_AP(ACTION_HISTORY_CONDS_HAP,  TL_IS_7745, TL_IS_7746)
			H_C_U(AHC_ID_HL,                  TL_IS_7747)
			H_C_U(AHC_VALUE_MD_HL,            TL_IS_7748)
			H_F_G(AHC_FN_HL,                  TL_IS_7749, TL_IS_7750)
		H_END
	H_END

}
#line 183 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 651 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *conjugations = LargeScale__register_submodule_identity(TL_IS_7751);

	H_BEGIN(LocationRequirements__generic_submodule(I, conjugations))
		H_C_T(CV_MEANING_HL,                  TL_IS_7752)
		H_C_T(CV_MODAL_HL,                    TL_IS_7753)
		H_C_T(CV_NEG_HL,                      TL_IS_7754)
		H_C_T(CV_POS_HL,                      TL_IS_7755)
	H_END

	H_BEGIN(LocationRequirements__local_submodule(conjugations))
		H_BEGIN_AP(MVERBS_HAP,                 TL_IS_7756, TL_IS_7757)
			H_C_U(MVERB_NAME_MD_HL,            TL_IS_7758)
			H_C_U(MVERB_AT_MD_HL,              TL_IS_7759)
			H_C_U(MVERB_INFINITIVE_MD_HL,      TL_IS_7760)
			H_F_G(MODAL_CONJUGATION_FN_HL,     TL_IS_7761, TL_IS_7762)
		H_END
		H_BEGIN_AP(VERBS_HAP,                  TL_IS_7763, TL_IS_7764)
			H_C_U(VERB_NAME_MD_HL,             TL_IS_7765)
			H_C_U(VERB_AT_MD_HL,               TL_IS_7766)
			H_C_U(VERB_INFINITIVE_MD_HL,       TL_IS_7767)
			H_C_U(VERB_MEANING_MD_HL,          TL_IS_7768)
			H_C_U(VERB_MEANINGLESS_MD_HL,      TL_IS_7769)
			H_C_U(VERB_PRESENT_MD_HL,          TL_IS_7770)
			H_C_U(VERB_PAST_MD_HL,             TL_IS_7771)
			H_C_U(VERB_PRESENT_PERFECT_MD_HL,  TL_IS_7772)
			H_C_U(VERB_PAST_PERFECT_MD_HL,     TL_IS_7773)
			H_F_G(NONMODAL_CONJUGATION_FN_HL,  TL_IS_7774, TL_IS_7775)
			H_BEGIN_AP(VERB_FORMS_HAP,         TL_IS_7776, TL_IS_7777)
				H_C_U(FORM_VALUE_MD_HL,        TL_IS_7778)
				H_C_U(FORM_SORTING_MD_HL,      TL_IS_7779)
				H_F_U(FORM_FN_HL,              TL_IS_7780)
			H_END
		H_END
		H_BEGIN_AP(PREPOSITIONS_HAP,           TL_IS_7781, TL_IS_7782)
			H_C_U(PREPOSITION_NAME_MD_HL,      TL_IS_7783)
			H_C_U(PREPOSITION_AT_MD_HL,        TL_IS_7784)
		H_END
	H_END

}
#line 184 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 699 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *equations = LargeScale__register_submodule_identity(TL_IS_7785);

	H_BEGIN(LocationRequirements__local_submodule(equations))
		H_BEGIN_AP(EQUATIONS_HAP,             TL_IS_7786, TL_IS_7787)
			H_C_U(EQUATION_NAME_MD_HL,        TL_IS_7788)
			H_C_U(EQUATION_TEXT_MD_HL,        TL_IS_7789)
			H_C_U(EQUATION_AT_MD_HL,          TL_IS_7790)
			H_F_U(IDENTIFIER_FN_HL,           TL_IS_7791)
		H_END
	H_END

}
#line 185 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 717 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *external_files = LargeScale__register_submodule_identity(TL_IS_7792);

	H_BEGIN(LocationRequirements__local_submodule(external_files))
		H_BEGIN_AP(EXTERNAL_FILES_HAP,        TL_IS_7793, TL_IS_7794)
			H_C_U(FILE_HL,                    TL_IS_7795)
			H_C_U(IFID_HL,                    TL_IS_7796)
		H_END
	H_END

}
#line 186 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 801 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *grammar = LargeScale__register_submodule_identity(TL_IS_7797);

	H_BEGIN(LocationRequirements__generic_submodule(I, grammar))
		H_C_T(REPARSE_CODE_HL,                TL_IS_7798)
		H_C_T(DICT_ENTRY_BYTES_HL,            TL_IS_7799)
		H_C_T(DICT_WORD_SIZE_HL,              TL_IS_7800)
		H_C_T(VERB_DIRECTIVE_META_HL,         TL_IS_7801)
		H_C_T(VERB_DIRECTIVE_NOUN_FILTER_HL,  TL_IS_7802)
		H_C_T(VERB_DIRECTIVE_SCOPE_FILTER_HL, TL_IS_7803)
		H_C_T(VERB_DIRECTIVE_CREATURE_HL,     TL_IS_7804)
		H_C_T(VERB_DIRECTIVE_DIVIDER_HL,      TL_IS_7805)
		H_C_T(VERB_DIRECTIVE_HELD_HL,         TL_IS_7806)
		H_C_T(VERB_DIRECTIVE_MULTI_HL,        TL_IS_7807)
		H_C_T(VERB_DIRECTIVE_MULTIEXCEPT_HL,  TL_IS_7808)
		H_C_T(VERB_DIRECTIVE_MULTIHELD_HL,    TL_IS_7809)
		H_C_T(VERB_DIRECTIVE_MULTIINSIDE_HL,  TL_IS_7810)
		H_C_T(VERB_DIRECTIVE_NOUN_HL,         TL_IS_7811)
		H_C_T(VERB_DIRECTIVE_NUMBER_HL,       TL_IS_7812)
		H_C_T(VERB_DIRECTIVE_RESULT_HL,       TL_IS_7813)
		H_C_T(VERB_DIRECTIVE_REVERSE_HL,      TL_IS_7814)
		H_C_T(VERB_DIRECTIVE_SLASH_HL,        TL_IS_7815)
		H_C_T(VERB_DIRECTIVE_SPECIAL_HL,      TL_IS_7816)
		H_C_T(VERB_DIRECTIVE_TOPIC_HL,        TL_IS_7817)
		H_C_T(MISTAKEACTION_HL,               TL_IS_7818)
	H_END

	H_BEGIN(LocationRequirements__local_submodule(grammar))
		H_BEGIN_AP(TESTS_HAP,                 TL_IS_7819, TL_IS_7820)
			H_C_U(TEST_NAME_MD_HL,            TL_IS_7821)
			H_C_U(TEST_LENGTH_MD_HL,          TL_IS_7822)
			H_C_U(SCRIPT_HL,                  TL_IS_7823)
			H_C_U(REQUIREMENTS_HL,            TL_IS_7824)
		H_END
		H_BEGIN_AP(MISTAKES_HAP,              TL_IS_7825, TL_IS_7826)
			H_F_G(MISTAKE_FN_HL,              TL_IS_7827, TL_IS_7828)
		H_END
		H_BEGIN_AP(NOUN_FILTERS_HAP,          TL_IS_7829, TL_IS_7830)
			H_F_G(NOUN_FILTER_FN_HL,          TL_IS_7831, TL_IS_7832)
		H_END
		H_BEGIN_AP(SCOPE_FILTERS_HAP,         TL_IS_7833, TL_IS_7834)
			H_F_G(SCOPE_FILTER_FN_HL,         TL_IS_7835, TL_IS_7836)
		H_END
		H_BEGIN_AP(PARSE_NAMES_HAP,           TL_IS_7837, TL_IS_7838)
		H_END
		H_BEGIN_AP(SLASH_TOKENS_HAP,          TL_IS_7839, TL_IS_7840)
			H_F_G(SLASH_FN_HL,                TL_IS_7841, TL_IS_7842)
		H_END
	H_END

	H_BEGIN(LocationRequirements__completion_submodule(I, grammar))
		H_BEGIN_AP(OBJECT_NOUNS_HAP,          TL_IS_7843, TL_IS_7844)
			H_F_G(NAME_ARRAY_HL,              TL_IS_7845, TL_IS_7846)
			H_F_G(PARSE_NAME_FN_HL,           TL_IS_7847, TL_IS_7848)
		H_END
		H_BEGIN_AP(COMMANDS_HAP,              TL_IS_7849, TL_IS_7850)
			H_F_G(VERB_DECLARATION_ARRAY_HL,  NULL, TL_IS_7851)
			H_C_T(NO_VERB_VERB_DEFINED_HL,    TL_IS_7852)
		H_END
		H_BEGIN_AP(COMMAND_GRAMMARS_HAP,      TL_IS_7853, TL_IS_7854)
			H_C_U(CG_IS_COMMAND_MD_HL,        TL_IS_7855)
			H_C_U(CG_IS_TOKEN_MD_HL,          TL_IS_7856)
			H_C_U(CG_IS_SUBJECT_MD_HL,        TL_IS_7857)
			H_C_U(CG_IS_VALUE_MD_HL,          TL_IS_7858)
			H_C_U(CG_IS_CONSULT_MD_HL,        TL_IS_7859)
			H_C_U(CG_IS_PROPERTY_NAME_MD_HL,  TL_IS_7860)
			H_C_U(CG_AT_MD_HL,                TL_IS_7861)
			H_C_U(CG_NAME_MD_HL,              TL_IS_7862)
			H_C_U(CG_COMMAND_MD_HL,           TL_IS_7863)
			H_F_G(PROPERTY_GPR_FN_HL,         TL_IS_7864, TL_IS_7865)
			H_F_G(PARSE_LINE_FN_HL,           TL_IS_7866, TL_IS_7867)
			H_F_G(CONSULT_FN_HL,              TL_IS_7868, TL_IS_7869)
			H_BEGIN_AP(CG_COMMAND_ALIASES_HAP, TL_IS_7870, TL_IS_7871)
				H_C_U(CG_ALIAS_MD_HL,         TL_IS_7872)
			H_END
			H_BEGIN_AP(CG_LINES_HAP,    	  TL_IS_7873, TL_IS_7874)
				H_C_U(CG_XREF_SYMBOL_HL,      TL_IS_7875)
				H_C_U(CG_LINE_TEXT_MD_HL,     TL_IS_7876)
				H_C_U(CG_LINE_AT_MD_HL,       TL_IS_7877)
				H_C_U(CG_ACTION_MD_HL,        TL_IS_7878)
				H_C_U(CG_TRUE_VERB_MD_HL,     TL_IS_7879)
				H_C_U(CG_LINE_REVERSED_MD_HL, TL_IS_7880)
			H_END
		H_END
		H_BEGIN_AP(COND_TOKENS_HAP,           TL_IS_7881, TL_IS_7882)
			H_F_G(CONDITIONAL_TOKEN_FN_HL,    TL_IS_7883, TL_IS_7884)
		H_END
		H_F_T(MISTAKEACTIONSUB_HL,            TL_IS_7885, TL_IS_7886)
	H_END

}
#line 187 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1010 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *instances = LargeScale__register_submodule_identity(TL_IS_7887);

	H_BEGIN(LocationRequirements__local_submodule(instances))
		H_BEGIN_AP(INSTANCES_HAP,                           TL_IS_7888, TL_IS_7889)
			H_C_U(INSTANCE_NAME_MD_HL,                      TL_IS_7890)
			H_C_U(INSTANCE_DECLARATION_ORDER_MD_HL,         TL_IS_7891)
			H_C_U(INSTANCE_PRINTED_NAME_MD_HL,              TL_IS_7892)
			H_C_U(INSTANCE_ABBREVIATION_MD_HL,              TL_IS_7893)
			H_C_U(INSTANCE_AT_MD_HL,                        TL_IS_7894)
			H_C_U(INSTANCE_KIND_SET_AT_MD_HL,               TL_IS_7895)
			H_C_U(INSTANCE_PROGENITOR_SET_AT_MD_HL,         TL_IS_7896)
			H_C_U(INSTANCE_REGION_SET_AT_MD_HL,             TL_IS_7897)
			H_C_U(INSTANCE_VALUE_MD_HL,                     TL_IS_7898)
			H_C_U(INSTANCE_KIND_MD_HL,                      TL_IS_7899)
			H_C_U(INSTANCE_KIND_XREF_MD_HL,                 TL_IS_7900)
			H_C_U(INSTANCE_INDEX_KIND_MD_HL,                TL_IS_7901)
			H_C_U(INSTANCE_INDEX_KIND_CHAIN_MD_HL,          TL_IS_7902)
			H_C_U(INSTANCE_IS_OBJECT_MD_HL,                 TL_IS_7903)
			H_C_U(INSTANCE_IS_SCENE_MD_HL,                  TL_IS_7904)
			H_C_U(INSTANCE_IS_WORN_MD_HL,                   TL_IS_7905)
			H_C_U(INSTANCE_IS_EVERYWHERE_MD_HL,             TL_IS_7906)
			H_C_U(INSTANCE_IS_A_PART_MD_HL,                 TL_IS_7907)
			H_C_U(INSTANCE_IS_YOURSELF_MD_HL,               TL_IS_7908)
			H_C_U(INSTANCE_IS_BENCHMARK_ROOM_MD_HL,         TL_IS_7909)
			H_C_U(INSTANCE_IS_START_ROOM_MD_HL,             TL_IS_7910)
			H_C_U(INSTANCE_IS_ENTIRE_GAME_MD_HL,            TL_IS_7911)
			H_C_U(INSTANCE_SCENE_STARTS_MD_HL,              TL_IS_7912)
			H_C_U(INSTANCE_SCENE_STARTS_ON_CONDITION_MD_HL, TL_IS_7913)
			H_C_U(INSTANCE_SCENE_STARTS_ON_BEAT_MD_HL,      TL_IS_7914)
			H_C_U(INSTANCE_SCENE_ENDS_ON_BEAT_MD_HL,        TL_IS_7915)
			H_C_U(INSTANCE_SCENE_RECURS_MD_HL,              TL_IS_7916)
			H_C_U(INSTANCE_SCENE_NEVER_ENDS_MD_HL,          TL_IS_7917)
			H_C_U(INSTANCE_SSF_MD_HL,                       TL_IS_7918)
			H_C_U(INSTANCE_SCF_MD_HL,                       TL_IS_7919)
			H_BEGIN_AP(SCENE_ENDS_HAP,                      TL_IS_7920, TL_IS_7921)
				H_C_U(SCENE_END_NAME_MD_HL,                 TL_IS_7922)
				H_C_U(SCENE_END_AT_MD_HL,                   TL_IS_7923)
				H_C_U(SCENE_END_CONDITION_MD_HL,            TL_IS_7924)
				H_C_U(SCENE_END_RULEBOOK_MD_HL,             TL_IS_7925)
				H_BEGIN_AP(SCENE_CONNECTORS_HAP,            TL_IS_7926, TL_IS_7927)
					H_C_U(SCENE_CONNECTOR_TO_MD_HL,         TL_IS_7928)
					H_C_U(SCENE_CONNECTOR_END_MD_HL,        TL_IS_7929)
					H_C_U(SCENE_CONNECTOR_AT_MD_HL,         TL_IS_7930)
				H_END
			H_END
			H_C_U(INSTANCE_IS_EXF_MD_HL,                    TL_IS_7931)
			H_C_U(INSTANCE_IS_INF_MD_HL,                    TL_IS_7932)
			H_C_U(INSTANCE_FILE_VALUE_MD_HL,                TL_IS_7933)
			H_C_U(INSTANCE_FILE_OWNED_MD_HL,                TL_IS_7934)
			H_C_U(INSTANCE_FILE_OWNED_BY_OTHER_MD_HL,       TL_IS_7935)
			H_C_U(INSTANCE_FILE_OWNER_MD_HL,                TL_IS_7936)
			H_C_U(INSTANCE_INTERNAL_FILE_FORMAT_MD_HL,      TL_IS_7937)
			H_C_U(INSTANCE_INTERNAL_FILE_ID_MD_HL,          TL_IS_7938)
			H_C_U(INSTANCE_FILE_IS_BINARY_MD_HL,            TL_IS_7939)
			H_C_U(INSTANCE_LEAFNAME_MD_HL,                  TL_IS_7940)
			H_C_U(INSTANCE_IS_FIGURE_MD_HL,                 TL_IS_7941)
			H_C_U(INSTANCE_FIGURE_FILENAME_MD_HL,           TL_IS_7942)
			H_C_U(INSTANCE_FIGURE_ID_MD_HL,                 TL_IS_7943)
			H_C_U(INSTANCE_IS_SOUND_MD_HL,                  TL_IS_7944)
			H_C_U(INSTANCE_SOUND_FILENAME_MD_HL,            TL_IS_7945)
			H_C_U(INSTANCE_SOUND_ID_MD_HL,                  TL_IS_7946)
			H_C_U(INST_SHOWME_MD_HL,                        TL_IS_7947)
			H_C_U(INSTANCE_IS_THING_MD_HL,                  TL_IS_7948)
			H_C_U(INSTANCE_IS_SUPPORTER_MD_HL,              TL_IS_7949)
			H_C_U(INSTANCE_IS_PERSON_MD_HL,                 TL_IS_7950)
			H_C_U(INSTANCE_IS_ROOM_MD_HL,                   TL_IS_7951)
			H_C_U(INSTANCE_IS_DOOR_MD_HL,                   TL_IS_7952)
			H_C_U(INSTANCE_SPATIAL_DEPTH_MD_HL,             TL_IS_7953)
			H_C_U(INSTANCE_DOOR_OTHER_SIDE_MD_HL,           TL_IS_7954)
			H_C_U(INSTANCE_DOOR_SIDE_A_MD_HL,               TL_IS_7955)
			H_C_U(INSTANCE_DOOR_SIDE_B_MD_HL,               TL_IS_7956)
			H_C_U(INSTANCE_IS_REGION_MD_HL,                 TL_IS_7957)
			H_C_U(INSTANCE_IS_DIRECTION_MD_HL,              TL_IS_7958)
			H_C_U(INSTANCE_OPPOSITE_DIRECTION_MD_HL,        TL_IS_7959)
			H_C_U(INSTANCE_IS_BACKDROP_MD_HL,               TL_IS_7960)
			H_C_U(INSTANCE_BACKDROP_PRESENCES_MD_HL,        TL_IS_7961)
			H_C_U(INSTANCE_REGION_ENCLOSING_MD_HL,          TL_IS_7962)
			H_C_U(INSTANCE_SIBLING_MD_HL,                   TL_IS_7963)
			H_C_U(INSTANCE_CHILD_MD_HL,                     TL_IS_7964)
			H_C_U(INSTANCE_PROGENITOR_MD_HL,                TL_IS_7965)
			H_C_U(INSTANCE_INCORP_SIBLING_MD_HL,            TL_IS_7966)
			H_C_U(INSTANCE_INCORP_CHILD_MD_HL,              TL_IS_7967)
			H_C_U(INSTANCE_MAP_MD_HL,                       TL_IS_7968)
			H_C_U(INSTANCE_USAGES_MD_HL,                    TL_IS_7969)
			H_C_U(INSTANCE_BRIEF_INFERENCES_MD_HL,          TL_IS_7970)
			H_C_U(INSTANCE_SPECIFIC_INFERENCES_MD_HL,       TL_IS_7971)
			H_C_U(INSTANCE_HL,                              TL_IS_7972)
			H_C_U(INSTANCE_ALIAS_HL,                        TL_IS_7973)
			H_F_U(SCENE_STATUS_FN_HL,                       TL_IS_7974)
			H_F_U(SCENE_CHANGE_FN_HL,                       TL_IS_7975)
			H_F_U(BACKDROP_FOUND_IN_FN_HL,                  TL_IS_7976)
			H_F_G(SHORT_NAME_FN_HL,                         TL_IS_7977, TL_IS_7978)
			H_F_G(SHORT_NAME_PROPERTY_FN_HL,                TL_IS_7979, TL_IS_7980)
			H_F_G(REGION_FOUND_IN_FN_HL,                    TL_IS_7981, TL_IS_7982)
			H_F_G(TSD_DOOR_DIR_FN_HL,                       TL_IS_7983, TL_IS_7984)
			H_F_G(TSD_DOOR_TO_FN_HL,                        TL_IS_7985, TL_IS_7986)
			H_C_U(INSTANCE_IS_DB_MD_HL,                     TL_IS_7987)
			H_C_U(INSTANCE_IS_DL_MD_HL,                     TL_IS_7988)
			H_C_U(INSTANCE_IS_DC_MD_HL,                     TL_IS_7989)
			H_C_U(BEAT_ARRAY_MD_HL,                         TL_IS_7990)
			H_C_U(BEAT_ARRAY_HL,                            TL_IS_7991)
			H_F_U(BEAT_AVAILABLE_FN_HL,                     TL_IS_7992)
			H_F_U(BEAT_RELEVANT_FN_HL,                      TL_IS_7993)
			H_C_U(BEAT_STRUCTURE_HL,                        TL_IS_7994)
			H_C_U(BEAT_SPEAKERS_HL,                         TL_IS_7995)
			H_C_U(LINE_ARRAY_MD_HL,                         TL_IS_7996)
			H_C_U(LINE_ARRAY_HL,                            TL_IS_7997)
			H_F_U(LINE_AVAILABLE_FN_HL,                     TL_IS_7998)
			H_F_U(LINE_SPEAKER_FN_HL,                       TL_IS_7999)
			H_F_U(LINE_INTERLOCUTOR_FN_HL,                  TL_IS_8000)
			H_F_U(LINE_MENTIONING_FN_HL,                    TL_IS_8001)
			H_F_U(LINE_ACTION_FN_HL,                        TL_IS_8002)
			H_C_U(CHOICE_ARRAY_MD_HL,                       TL_IS_8003)
			H_C_U(CHOICE_ARRAY_HL,                          TL_IS_8004)
			H_F_U(CHOICE_AVAILABLE_FN_HL,                   TL_IS_8005)
			H_F_U(CHOICE_ACTION_MATCH_FN_HL,                TL_IS_8006)
			H_F_U(CHOICE_PERFORMANCE_FN_HL,                 TL_IS_8007)
			H_F_U(INST_SHOWME_FN_HL,                        TL_IS_8008)
			H_BEGIN_AP(INLINE_PROPERTIES_HAP,               TL_IS_8009, TL_IS_8010)
				H_C_U(INLINE_PROPERTY_HL,                   TL_IS_8011)
			H_END
			H_C_G(DIRECTION_HL,                             TL_IS_8012)
		H_END
	H_END

}
#line 188 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1149 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *interactive_fiction = LargeScale__register_submodule_identity(TL_IS_8013);

	H_BEGIN(LocationRequirements__generic_submodule(I, interactive_fiction))
		H_C_T(PLAYER_OBJECT_INIS_HL,          TL_IS_8014)
		H_C_T(START_OBJECT_INIS_HL,           TL_IS_8015)
		H_C_T(START_ROOM_INIS_HL,             TL_IS_8016)
		H_C_T(START_TIME_INIS_HL,             TL_IS_8017)
		H_C_T(START_BEAT_INIS_HL,             TL_IS_8018)
		H_C_T(DONE_INIS_HL,                   TL_IS_8019)
	H_END

	H_BEGIN(LocationRequirements__completion_submodule(I, interactive_fiction))
		H_C_T(NO_DIRECTIONS_HL,               TL_IS_8020)
		H_C_T(MAP_STORAGE_HL,                 TL_IS_8021)
		H_C_T(INITIALSITUATION_HL,            TL_IS_8022)
	H_END

}
#line 189 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1172 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *internal_files = LargeScale__register_submodule_identity(TL_IS_8023);

	H_BEGIN(LocationRequirements__local_submodule(internal_files))
		H_BEGIN_AP(INTERNAL_FILES_HAP,        TL_IS_8024, TL_IS_8025)
			H_C_U(INTERNAL_FILE_HL,           TL_IS_8026)
		H_END
	H_END

}
#line 190 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1303 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *kinds = LargeScale__register_submodule_identity(TL_IS_8027);

	H_BEGIN(LocationRequirements__generic_submodule(I, kinds))
		H_C_T(K_UNCHECKED_HL,                 TL_IS_8028)
		H_C_T(K_UNCHECKED_FUNCTION_HL,        TL_IS_8029)
		H_C_T(K_UNCHECKED_LIST_HL,            TL_IS_8030)
		H_C_T(K_INT32_HL,                     TL_IS_8031)
		H_C_T(K_INT2_HL,                      TL_IS_8032)
		H_C_T(K_STRING_HL,                    TL_IS_8033)
	H_END

	H_BEGIN(LocationRequirements__local_submodule(kinds))
		H_BEGIN_AP(KIND_HAP,                  TL_IS_8034, TL_IS_8035)
			H_C_U(KIND_NAME_MD_HL,            TL_IS_8036)
			H_C_U(KIND_SOURCE_ORDER_MD_HL,    TL_IS_8037)
			H_C_U(KIND_DECLARATION_ORDER_MD_HL, TL_IS_8038)
			H_C_U(KIND_SPECIFICATION_MD_HL,   TL_IS_8039)
			H_C_U(KIND_AT_MD_HL,              TL_IS_8040)
			H_C_U(KIND_CLASS_MD_HL,           TL_IS_8041)
			H_C_U(KIND_PNAME_MD_HL,           TL_IS_8042)
			H_C_U(KIND_INDEX_SINGULAR_MD_HL,  TL_IS_8043)
			H_C_U(KIND_INDEX_PLURAL_MD_HL,    TL_IS_8044)
			H_C_U(KIND_INDEX_VARIANCE_MD_HL,  TL_IS_8045)
			H_C_U(KIND_SHOWME_MD_HL,          TL_IS_8046)
			H_C_U(KIND_IS_BASE_MD_HL,         TL_IS_8047)
			H_C_U(KIND_IS_PROPER_MD_HL,       TL_IS_8048)
			H_C_U(KIND_IS_QUASINUMERICAL_MD_HL, TL_IS_8049)
			H_C_U(KIND_IS_DEF_MD_HL,          TL_IS_8050)
			H_C_U(KIND_IS_OBJECT_MD_HL,       TL_IS_8051)
			H_C_U(KIND_IS_SKOO_MD_HL,         TL_IS_8052)
			H_C_U(INDEX_SUPERKIND_MD_HL,      TL_IS_8053)
			H_C_U(KIND_HAS_BV_MD_HL,          TL_IS_8054)
			H_C_U(KIND_WEAK_ID_MD_HL,         TL_IS_8055)
			H_C_U(KIND_STRONG_ID_MD_HL,       TL_IS_8056)
			H_C_U(KIND_CMP_FN_MD_HL,          TL_IS_8057)
			H_C_U(KIND_PRINT_FN_MD_HL,        TL_IS_8058)
			H_C_U(KIND_CREATE_FN_MD_HL,       TL_IS_8059)
			H_C_U(KIND_CAST_FN_MD_HL,         TL_IS_8060)
			H_C_U(KIND_COPY_FN_MD_HL,         TL_IS_8061)
			H_C_U(KIND_COPY_SHORT_BLOCK_FN_MD_HL, TL_IS_8062)
			H_C_U(KIND_QUICK_COPY_FN_MD_HL,   TL_IS_8063)
			H_C_U(KIND_DESTROY_FN_MD_HL,      TL_IS_8064)
			H_C_U(KIND_MAKE_MUTABLE_FN_MD_HL, TL_IS_8065)
			H_C_U(KIND_HASH_FN_MD_HL,         TL_IS_8066)
			H_C_U(KIND_SHORT_BLOCK_SIZE_MD_HL, TL_IS_8067)
			H_C_U(KIND_LONG_BLOCK_SIZE_MD_HL, TL_IS_8068)
			H_C_U(KIND_LONG_BLOCK_SIZE_FN_MD_HL, TL_IS_8069)
			H_C_U(KIND_SERIALISE_FN_MD_HL,    TL_IS_8070)
			H_C_U(KIND_UNSERIALISE_FN_MD_HL,  TL_IS_8071)
			H_C_U(KIND_MKDEF_FN_MD_HL,        TL_IS_8072)
			H_C_U(KIND_DSIZE_MD_HL,           TL_IS_8073)
			H_C_U(RUCKSACK_CLASS_MD_HL,       TL_IS_8074)
			H_C_U(MIN_VAL_INDEX_MD_HL,        TL_IS_8075)
			H_C_U(MAX_VAL_INDEX_MD_HL,        TL_IS_8076)
			H_C_U(KIND_INDEX_NOTATION_MD_HL,  TL_IS_8077)
			H_C_U(DIMENSIONS_INDEX_MD_HL,     TL_IS_8078)
			H_C_U(KIND_DOCUMENTATION_MD_HL,   TL_IS_8079)
			H_C_U(KIND_INDEX_PRIORITY_MD_HL,  TL_IS_8080)
			H_C_U(SUPERKIND_MD_HL,            TL_IS_8081)
			H_C_U(KIND_SHADED_MD_HL,          TL_IS_8082)
			H_C_U(KIND_FINITE_DOMAIN_MD_HL,   TL_IS_8083)
			H_C_U(KIND_HAS_PROPERTIES_MD_HL,  TL_IS_8084)
			H_C_U(KIND_UNDERSTANDABLE_MD_HL,  TL_IS_8085)
			H_C_U(KIND_INDEX_DEFAULT_MD_HL,   TL_IS_8086)
			H_C_U(KIND_INSTANCE_COUNT_MD_HL,  TL_IS_8087)
			H_C_U(KIND_BRIEF_INFERENCES_MD_HL, TL_IS_8088)
			H_C_U(KIND_INFERENCES_MD_HL,      TL_IS_8089)
			H_C_I(WEAK_ID_HL)
			H_C_I(WEAK_ID_ALIAS_HL)
			H_C_I(ICOUNT_HL)
			H_C_U(ENUMERATION_ARRAY_MD_HL,    TL_IS_8090)
			H_C_U(FWMATRIX_SIZE_HL,           TL_IS_8091)
			H_C_U(NUM_DOORS_HL,               TL_IS_8092)
			H_C_U(NUM_ROOMS_HL,               TL_IS_8093)
			H_C_U(KIND_XREF_SYMBOL_HL,        TL_IS_8094)
			H_F_U(MKDEF_FN_HL,                TL_IS_8095)
			H_F_U(DECREMENT_FN_HL,            TL_IS_8096)
			H_F_U(INCREMENT_FN_HL,            TL_IS_8097)
			H_F_U(PRINT_FN_HL,                TL_IS_8098)
			H_F_G(PRINT_DASH_FN_HL,           TL_IS_8099, TL_IS_8100)
			H_F_U(RANGER_FN_HL,               TL_IS_8101)
			H_F_U(INDEXING_FN_HL,             TL_IS_8102)
			H_F_U(DEFAULT_CLOSURE_FN_HL,      TL_IS_8103)
			H_F_U(GPR_FN_HL,                  TL_IS_8104)
			H_F_U(INSTANCE_GPR_FN_HL,         TL_IS_8105)
			H_C_U(INSTANCE_LIST_HL,           TL_IS_8106)
			H_F_U(SHOWME_FN_HL,               TL_IS_8107)
			H_C_S(FIRST_INSTANCE_HL,          TL_IS_8108)
			H_C_S(NEXT_INSTANCE_HL,           TL_IS_8109)
			H_C_S(INSTANCES_ARRAY_HL,         TL_IS_8110)
			H_C_T(BASE_IK_1_HL,               TL_IS_8111)
			H_C_T(BASE_IK_2_HL,               TL_IS_8112)
			H_C_T(BASE_IK_3_HL,               TL_IS_8113)
			H_C_T(BASE_IK_4_HL,               TL_IS_8114)
			H_C_T(BASE_IK_5_HL,               TL_IS_8115)
			H_C_T(BASE_IK_6_HL,               TL_IS_8116)
			H_C_T(BASE_IK_7_HL,               TL_IS_8117)
			H_C_T(BASE_IK_8_HL,               TL_IS_8118)
			H_C_T(BASE_IK_9_HL,               TL_IS_8119)
			H_C_T(BASE_IK_10_HL,              TL_IS_8120)
			H_C_S(BASE_IK_HL,                 TL_IS_8121)
			H_C_G(KIND_CLASS_HL,              TL_IS_8122)
			H_BEGIN_AP(KIND_INLINE_PROPERTIES_HAP, TL_IS_8123, TL_IS_8124)
				H_C_U(KIND_INLINE_PROPERTY_HL, TL_IS_8125)
			H_END
			H_BEGIN_AP(KIND_CONFORMANCE_HAP,  TL_IS_8126, TL_IS_8127)
				H_C_U(CONFORMED_TO_MD_HL,     TL_IS_8128)
			H_END
		H_END
		H_BEGIN_AP(DERIVED_KIND_HAP,          TL_IS_8129, TL_IS_8130)
			H_C_U(DK_NEEDED_MD_HL,            TL_IS_8131)
			H_C_U(DK_STRONG_ID_HL,            TL_IS_8132)
			H_C_G(DK_KIND_HL,                 TL_IS_8133)
			H_C_U(DK_DEFAULT_VALUE_HL,        TL_IS_8134)
		H_END
		H_BEGIN_AP(KIND_PROPERTIES_HAP,       TL_IS_8135, TL_IS_8136)
		H_END
	H_END

	H_BEGIN(LocationRequirements__completion_submodule(I, kinds))
		H_BEGIN_AP(MULTIPLICATION_RULE_HAP,   TL_IS_8137, TL_IS_8138)
			H_C_U(SET_AT_MD_HL,               TL_IS_8139)
			H_C_U(LEFT_OPERAND_MD_HL,         TL_IS_8140)
			H_C_U(RIGHT_OPERAND_MD_HL,        TL_IS_8141)
			H_C_U(RESULT_MD_HL,               TL_IS_8142)
			H_C_U(LEFT_OPERAND_BM_MD_HL,      TL_IS_8143)
			H_C_U(RIGHT_OPERAND_BM_MD_HL,     TL_IS_8144)
			H_C_U(RESULT_BM_MD_HL,            TL_IS_8145)
		H_END
	H_END

}
#line 191 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1441 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *literals = LargeScale__register_submodule_identity(TL_IS_8146);

	H_BEGIN(LocationRequirements__local_submodule(literals))
		H_BEGIN_AP(LITERAL_PATTERNS_HAP,      TL_IS_8147, TL_IS_8148)
			H_F_U(LP_PRINT_FN_HL,             TL_IS_8149)
			H_F_U(LP_PARSE_FN_HL,             TL_IS_8150)
		H_END
	H_END

}
#line 192 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1471 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *hints = LargeScale__register_submodule_identity(TL_IS_8151);

	H_BEGIN(LocationRequirements__completion_submodule(I, hints))
		H_BEGIN_AP(MAPPING_HINTS_HAP,      TL_IS_8152, TL_IS_8153)
			H_C_U(MH_FROM_HL,              TL_IS_8154)
			H_C_U(MH_TO_HL,                TL_IS_8155)
			H_C_U(MH_DIR_HL,               TL_IS_8156)
			H_C_U(MH_AS_DIR_HL,            TL_IS_8157)
			H_C_U(MH_NAME_HL,              TL_IS_8158)
			H_C_U(MH_SCOPE_LEVEL_HL,       TL_IS_8159)
			H_C_U(MH_SCOPE_INSTANCE_HL,    TL_IS_8160)
			H_C_U(MH_TEXT_HL,              TL_IS_8161)
			H_C_U(MH_NUMBER_HL,            TL_IS_8162)
			H_C_U(MH_IS_NUMBER_HL,         TL_IS_8163)
			H_C_U(MH_ANNOTATION_HL,        TL_IS_8164)
			H_C_U(MH_POINT_SIZE_HL,        TL_IS_8165)
			H_C_U(MH_FONT_HL,              TL_IS_8166)
			H_C_U(MH_COLOUR_HL,            TL_IS_8167)
			H_C_U(MH_OFFSET_HL,            TL_IS_8168)
			H_C_U(MH_OFFSET_FROM_HL,       TL_IS_8169)
		H_END
	H_END

}
#line 193 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1513 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *phrases = LargeScale__register_submodule_identity(TL_IS_8170);

	H_BEGIN(LocationRequirements__local_submodule(phrases))
		H_BEGIN_AP(PHRASES_HAP,               TL_IS_8171, TL_IS_8172)
			H_BEGIN_AP(CLOSURES_HAP,          TL_IS_8173, TL_IS_8174)
				H_C_U(CLOSURE_DATA_HL,        TL_IS_8175)
				H_C_U(PHRASE_ALIAS_HL,     TL_IS_8176)
			H_END
			H_BEGIN_AP(REQUESTS_HAP,          TL_IS_8177, TL_IS_8178)
				H_C_U(PHRASE_SYNTAX_MD_HL,    TL_IS_8179)
				H_F_U(PHRASE_FN_HL,           TL_IS_8180)
			H_END
		H_END
	H_END

	H_BEGIN(LocationRequirements__any_enclosure())
		H_BEGIN_AP(LABEL_STORAGES_HAP,        TL_IS_8181, TL_IS_8182)
			H_C_U(LABEL_ASSOCIATED_STORAGE_HL, TL_IS_8183)
		H_END
	H_END

	H_BEGIN(LocationRequirements__completion_submodule(I, phrases))
		H_BEGIN_AP(PHRASEBOOK_SUPER_HEADING_HAP,       TL_IS_8184, TL_IS_8185)
			H_C_U(PHRASEBOOK_SUPER_HEADING_TEXT_MD_HL, TL_IS_8186)
			H_BEGIN_AP(PHRASEBOOK_HEADING_HAP,         TL_IS_8187, TL_IS_8188)
				H_C_U(PHRASEBOOK_HEADING_TEXT_MD_HL,   TL_IS_8189)
				H_BEGIN_AP(PHRASEBOOK_ENTRY_HAP,       TL_IS_8190, TL_IS_8191)
					H_C_U(PHRASEBOOK_ENTRY_TEXT_MD_HL, TL_IS_8192)
				H_END
			H_END
		H_END
	H_END

}
#line 194 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1555 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *properties = LargeScale__register_submodule_identity(TL_IS_8193);

	H_BEGIN(LocationRequirements__local_submodule(properties))
		H_BEGIN_AP(PROPERTIES_HAP,            TL_IS_8194, TL_IS_8195)
			H_C_U(PROPERTY_NAME_MD_HL,        TL_IS_8196)
			H_C_U(PROPERTY_ORDER_MD_HL,       TL_IS_8197)
			H_C_U(PROPERTY_ID_HL,             TL_IS_8198)
			H_C_G(PROPERTY_HL,                TL_IS_8199)
		H_END
	H_END

}
#line 195 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1610 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *relations = LargeScale__register_submodule_identity(TL_IS_8200);

	H_BEGIN(LocationRequirements__generic_submodule(I, relations))
		H_C_T(RELS_ASSERT_FALSE_HL,           TL_IS_8201)
		H_C_T(RELS_ASSERT_TRUE_HL,            TL_IS_8202)
		H_C_T(RELS_EQUIVALENCE_HL,            TL_IS_8203)
		H_C_T(RELS_LIST_HL,                   TL_IS_8204)
		H_C_T(RELS_LOOKUP_ALL_X_HL,           TL_IS_8205)
		H_C_T(RELS_LOOKUP_ALL_Y_HL,           TL_IS_8206)
		H_C_T(RELS_LOOKUP_ANY_HL,             TL_IS_8207)
		H_C_T(RELS_ROUTE_FIND_COUNT_HL,       TL_IS_8208)
		H_C_T(RELS_ROUTE_FIND_HL,             TL_IS_8209)
		H_C_T(RELS_SHOW_HL,                   TL_IS_8210)
		H_C_T(RELS_SYMMETRIC_HL,              TL_IS_8211)
		H_C_T(RELS_TEST_HL,                   TL_IS_8212)
		H_C_T(RELS_X_UNIQUE_HL,               TL_IS_8213)
		H_C_T(RELS_Y_UNIQUE_HL,               TL_IS_8214)
		H_C_T(REL_BLOCK_HEADER_HL,            TL_IS_8215)
		H_C_T(TTF_SUM_HL,                     TL_IS_8216)
		H_C_T(MEANINGLESS_RR_HL,              TL_IS_8217)
	H_END

	H_BEGIN(LocationRequirements__local_submodule(relations))
		H_BEGIN_AP(RELATIONS_HAP,             TL_IS_8218, TL_IS_8219)
			H_C_U(RELATION_NAME_MD_HL,        TL_IS_8220)
			H_C_U(RELATION_AT_MD_HL,          TL_IS_8221)
			H_C_U(RELATION_DESCRIPTION_MD_HL, TL_IS_8222)
			H_C_U(RELATION_TERM0_MD_HL,       TL_IS_8223)
			H_C_U(RELATION_TERM1_MD_HL,       TL_IS_8224)
			H_C_U(RELATION_VALUE_MD_HL,       TL_IS_8225)
			H_C_U(RELATION_CREATOR_MD_HL,     TL_IS_8226)
			H_C_U(RELATION_ID_HL,             TL_IS_8227)
			H_C_G(RELATION_RECORD_HL,         TL_IS_8228)
			H_C_U(BITMAP_HL,                  TL_IS_8229)
			H_C_U(ABILITIES_HL,               TL_IS_8230)
			H_C_U(ROUTE_CACHE_HL,             TL_IS_8231)
			H_F_U(HANDLER_FN_HL,              TL_IS_8232)
			H_F_U(RELATION_INITIALISER_FN_HL, TL_IS_8233)
			H_F_U(GUARD_F0_FN_HL,             TL_IS_8234)
			H_F_U(GUARD_F1_FN_HL,             TL_IS_8235)
			H_F_U(GUARD_TEST_FN_HL,           TL_IS_8236)
			H_F_U(GUARD_MAKE_TRUE_FN_HL,      TL_IS_8237)
			H_F_U(GUARD_MAKE_FALSE_INAME_HL,  TL_IS_8238)
			H_F_U(RELATION_FN_HL,             TL_IS_8239)
			H_F_U(RELATION_CREATOR_FN_HL,     TL_IS_8240)
		H_END
	H_END

}
#line 196 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1708 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *rulebooks = LargeScale__register_submodule_identity(TL_IS_8241);

	H_BEGIN(LocationRequirements__local_submodule(rulebooks))
		H_BEGIN_AP(OUTCOMES_HAP,                       TL_IS_8242, TL_IS_8243)
			H_C_U(OUTCOME_NAME_MD_HL,                  TL_IS_8244)
			H_C_U(OUTCOME_HL,                          TL_IS_8245)
			H_C_U(RBNO4_INAME_HL,                      TL_IS_8246)
			H_C_U(RBNO3_INAME_HL,                      TL_IS_8247)
			H_C_U(RBNO2_INAME_HL,                      TL_IS_8248)
			H_C_U(RBNO1_INAME_HL,                      TL_IS_8249)
			H_C_U(RBNO0_INAME_HL,                      TL_IS_8250)
		H_END
		H_BEGIN_AP(RULEBOOKS_HAP,                      TL_IS_8251, TL_IS_8252)
			H_C_U(RULEBOOK_AT_MD_HL,                   TL_IS_8253)
			H_C_U(RULEBOOK_NAME_MD_HL,                 TL_IS_8254)
			H_C_U(RULEBOOK_PNAME_MD_HL,                TL_IS_8255)
			H_C_U(RULEBOOK_RUN_FN_MD_HL,               TL_IS_8256)
			H_C_U(RULEBOOK_VARC_MD_HL,                 TL_IS_8257)
			H_C_U(RULEBOOK_INDEX_ID_MD_HL,             TL_IS_8258)
			H_C_U(RULEBOOK_FOCUS_MD_HL,                TL_IS_8259)
			H_C_U(RULEBOOK_ID_HL,                      TL_IS_8260)
			H_C_U(RULEBOOK_TRANS_ID_HL,                TL_IS_8261)
			H_F_U(RUN_FN_HL,                           TL_IS_8262)
			H_F_U(RULEBOOK_STV_CREATOR_FN_HL,          TL_IS_8263)
			H_BEGIN_AP(RULEBOOK_ENTRIES_HAP,           TL_IS_8264, TL_IS_8265)
				H_C_U(RULE_ENTRY_MD_HL,                TL_IS_8266)
				H_C_U(TOOLTIP_TEXT_MD_HL,              TL_IS_8267)
				H_C_U(NEXT_RULE_SPECIFICITY_MD_HL,     TL_IS_8268)
				H_C_U(LAW_APPLIED_MD_HL,               TL_IS_8269)
				H_C_U(BRULE_NAME_MD_HL,                TL_IS_8270)
				H_C_U(RULE_INDEX_NAME_MD_HL,           TL_IS_8271)
				H_C_U(RULE_FIRST_LINE_MD_HL,           TL_IS_8272)
				H_C_U(RULE_INDEX_NUMBER_MD_HL,         TL_IS_8273)
				H_C_U(BRULE_AT_MD_HL,                  TL_IS_8274)
				H_C_U(RULE_DURING_MD_HL,               TL_IS_8275)
				H_C_U(RULE_DURING_TEXT_MD_HL,          TL_IS_8276)
				H_BEGIN_AP(RULE_ACTION_RELEVANCES_HAP, TL_IS_8277, TL_IS_8278)
					H_C_U(RULE_ACTION_RELEVANCE_MD_HL, TL_IS_8279)
				H_END
			H_END
			H_BEGIN_AP(RULEBOOK_PLACEMENTS_HAP,        TL_IS_8280, TL_IS_8281)
				H_C_U(PLACEMENT_TEXT_MD_HL,            TL_IS_8282)
				H_C_U(PLACEMENT_AT_MD_HL,              TL_IS_8283)
			H_END
			H_C_U(RULEBOOK_AUTOMATIC_MD_HL,            TL_IS_8284)
			H_C_U(RULEBOOK_DEFAULT_SUCCEEDS_MD_HL,     TL_IS_8285)
			H_C_U(RULEBOOK_DEFAULT_FAILS_MD_HL,        TL_IS_8286)
			H_BEGIN_AP(RULEBOOK_OUTCOMES_HAP,          TL_IS_8287, TL_IS_8288)
				H_C_U(OUTCOME_TEXT_MD_HL,              TL_IS_8289)
				H_C_U(OUTCOME_SUCCEEDS_MD_HL,          TL_IS_8290)
				H_C_U(OUTCOME_FAILS_MD_HL,             TL_IS_8291)
				H_C_U(OUTCOME_IS_DEFAULT_MD_HL,        TL_IS_8292)
			H_END
		H_END
	H_END

}
#line 197 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1798 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *rules = LargeScale__register_submodule_identity(TL_IS_8293);

	H_BEGIN(LocationRequirements__local_submodule(rules))
		H_BEGIN_AP(RULES_HAP,                 TL_IS_8294, TL_IS_8295)
			H_C_U(RULE_ANCHOR_HL,             TL_IS_8296)
			H_C_U(RULE_NAME_MD_HL,            TL_IS_8297)
			H_C_U(RULE_PREAMBLE_MD_HL,        TL_IS_8298)
			H_C_U(RULE_PNAME_MD_HL,           TL_IS_8299)
			H_C_U(RULE_AT_MD_HL,              TL_IS_8300)
			H_C_U(RULE_VALUE_MD_HL,           TL_IS_8301)
			H_C_U(RULE_TIMED_MD_HL,           TL_IS_8302)
			H_C_U(RULE_TIMED_FOR_MD_HL,       TL_IS_8303)
			H_BEGIN_AP(TIMED_RULE_TRIGGER_HAP, TL_IS_8304, TL_IS_8305)
				H_C_U(RULE_USED_AT_MD_HL,     TL_IS_8306)
			H_END
			H_F_U(SHELL_FN_HL,                TL_IS_8307)
			H_F_U(RULE_FN_HL,                 TL_IS_8308)
			H_C_U(EXTERIOR_RULE_HL,           TL_IS_8309)
			H_F_S(RESPONDER_FN_HL,            TL_IS_8310, TL_IS_8311)
			H_BEGIN_AP(RESPONSES_HAP,         TL_IS_8312, TL_IS_8313)
				H_C_U(RESP_VALUE_MD_HL,       TL_IS_8314)
				H_C_U(RULE_MD_HL,             TL_IS_8315)
				H_C_U(MARKER_MD_HL,           TL_IS_8316)
				H_C_U(INDEX_TEXT_MD_HL,       TL_IS_8317)
				H_C_U(GROUP_HL,               TL_IS_8318)
				H_C_U(AS_CONSTANT_HL,         TL_IS_8319)
				H_C_U(AS_BLOCK_CONSTANT_HL,   TL_IS_8320)
				H_C_U(PARKING_ARRAY_HL,       TL_IS_8321)
				H_F_U(LAUNCHER_HL,            TL_IS_8322)
			H_END
			H_BEGIN_AP(DEFERRED_RESPONSES_HAP, TL_IS_8323, TL_IS_8324)
				H_C_U(DEF_RESPONSE_ID_HL,     TL_IS_8325)
			H_END
			H_BEGIN_AP(RULE_APPLICABILITY_CONDITIONS_HAP, TL_IS_8326, TL_IS_8327)
				H_C_U(AC_TEXT_MD_HL,          TL_IS_8328)
				H_C_U(AC_AT_MD_HL,            TL_IS_8329)
			H_END
		H_END
	H_END

}
#line 198 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1869 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *tables = LargeScale__register_submodule_identity(TL_IS_8330);

	H_BEGIN(LocationRequirements__local_submodule(tables))
		H_BEGIN_AP(TABLES_HAP,                TL_IS_8331, TL_IS_8332)
			H_C_U(TABLE_NAME_MD_HL,           TL_IS_8333)
			H_C_U(TABLE_PNAME_MD_HL,          TL_IS_8334)
			H_C_U(TABLE_VALUE_MD_HL,          TL_IS_8335)
			H_C_U(RANKING_TABLE_MD_HL,        TL_IS_8336)
			H_C_U(TABLE_ROWS_MD_HL,           TL_IS_8337)
			H_C_U(TABLE_BLANK_ROWS_MD_HL,     TL_IS_8338)
			H_C_U(TABLE_BLANK_ROWS_FOR_MD_HL, TL_IS_8339)
			H_C_U(TABLE_DEFINES_MD_HL,        TL_IS_8340)
			H_C_U(TABLE_DEFINES_TEXT_MD_HL,   TL_IS_8341)
			H_C_U(TABLE_DEFINES_AT_MD_HL,     TL_IS_8342)
			H_C_U(TABLE_ID_HL,                TL_IS_8343)
			H_C_U(TABLE_DATA_HL,              TL_IS_8344)
			H_BEGIN_AP(TABLE_COLUMN_USAGES_HAP, TL_IS_8345, TL_IS_8346)
				H_C_U(COLUMN_DATA_HL,         TL_IS_8347)
				H_C_U(COLUMN_IDENTITY_HL,     TL_IS_8348)
				H_C_U(COLUMN_BITS_HL,         TL_IS_8349)
				H_C_U(COLUMN_BLANKS_HL,       TL_IS_8350)
				H_C_U(COLUMN_BLANK_DATA_HL,   TL_IS_8351)
			H_END
			H_BEGIN_AP(TABLE_CONTRIBUTION_HAP, TL_IS_8352, TL_IS_8353)
				H_C_U(TABLE_CONTRIBUTION_AT_MD_HL, TL_IS_8354)
			H_END
		H_END
	H_END

	submodule_identity *table_columns = LargeScale__register_submodule_identity(TL_IS_8355);
	H_BEGIN(LocationRequirements__local_submodule(table_columns))
		H_BEGIN_AP(TABLE_COLUMNS_HAP,         TL_IS_8356, TL_IS_8357)
			H_C_U(TABLE_COLUMN_ID_HL,         TL_IS_8358)
			H_C_U(TABLE_COLUMN_NAME_MD_HL,    TL_IS_8359)
			H_C_U(TABLE_COLUMN_CONTENTS_MD_HL, TL_IS_8360)
			H_C_U(TABLE_COLUMN_KIND_MD_HL,    TL_IS_8361)
		H_END
	H_END

}
#line 199 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1923 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *use_options = LargeScale__register_submodule_identity(TL_IS_8362);

	H_BEGIN(LocationRequirements__local_submodule(use_options))
		H_BEGIN_AP(USE_OPTIONS_HAP,           TL_IS_8363, TL_IS_8364)
			H_C_U(USE_OPTION_MD_HL,           TL_IS_8365)
			H_C_U(USE_OPTION_USED_AT_MD_HL,   TL_IS_8366)
			H_C_U(USE_OPTION_PNAME_MD_HL,     TL_IS_8367)
			H_C_U(USE_OPTION_ON_MD_HL,        TL_IS_8368)
			H_C_U(SOURCE_FILE_SCOPED_MD_HL,   TL_IS_8369)
			H_C_U(USED_IN_SOURCE_TEXT_MD_HL,  TL_IS_8370)
			H_C_U(USED_IN_OPTIONS_MD_HL,      TL_IS_8371)
			H_C_U(USED_IN_EXTENSION_MD_HL,    TL_IS_8372)
			H_C_U(USE_OPTION_CV_MD_HL,        TL_IS_8373)
			H_C_U(USE_OPTION_ID_HL,           TL_IS_8374)
		H_END
	H_END

}
#line 200 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1956 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	submodule_identity *variables = LargeScale__register_submodule_identity(TL_IS_8375);

	H_BEGIN(LocationRequirements__local_submodule(variables))
		H_BEGIN_AP(VARIABLES_HAP,             TL_IS_8376, TL_IS_8377)
			H_C_U(VARIABLE_NAME_MD_HL,        TL_IS_8378)
			H_C_U(VARIABLE_AT_MD_HL,          TL_IS_8379)
			H_C_U(VARIABLE_HEADING_MD_HL,     TL_IS_8380)
			H_C_U(VARIABLE_INDEXABLE_MD_HL,   TL_IS_8381)
			H_C_U(VARIABLE_UNDERSTOOD_MD_HL,  TL_IS_8382)
			H_C_U(VARIABLE_CONTENTS_MD_HL,    TL_IS_8383)
			H_C_U(VARIABLE_DOCUMENTATION_MD_HL, TL_IS_8384)
			H_C_U(VARIABLE_COUNTERPART_MD_HL, TL_IS_8385)
			H_C_G(VARIABLE_HL,                TL_IS_8386)
			H_F_T(COMMANDPROMPTTEXT_HL,       TL_IS_8387, TL_IS_8388)
			H_C_T(INITIAL_MAX_SCORE_HL,       TL_IS_8389)
		H_END
	H_END

}
#line 201 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 1998 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	H_BEGIN(LocationRequirements__any_enclosure())
		H_BEGIN_AP(LITERALS_HAP,              TL_IS_8390, TL_IS_8391)
			H_C_U(TEXT_LITERAL_HL,            TL_IS_8392)
			H_C_U(UTEXT_LITERAL_HL,           TL_IS_8393)
			H_C_U(LIST_LITERAL_HL,            TL_IS_8394)
			H_C_U(TEXT_SUBSTITUTION_HL,       TL_IS_8395)
			H_F_U(TEXT_SUBSTITUTION_FN_HL,    TL_IS_8396)
		H_END
		H_BEGIN_AP(PROPOSITIONS_HAP,          TL_IS_8397, TL_IS_8398)
			H_F_U(PROPOSITION_HL,             TL_IS_8399)
		H_END
		H_BEGIN_AP(BLOCK_CONSTANTS_HAP,       TL_IS_8400, TL_IS_8401)
			H_C_U(BLOCK_CONSTANT_HL,          TL_IS_8402)
		H_END
		H_BEGIN_AP(BOX_QUOTATIONS_HAP,        TL_IS_8403, TL_IS_8404)
			H_C_U(BOX_FLAG_HL,                TL_IS_8405)
			H_F_U(BOX_QUOTATION_FN_HL,        TL_IS_8406)
		H_END
		H_BEGIN_AP(GROUPS_TOGETHER_HAP,       TL_IS_8407, TL_IS_8408)
			H_F_U(GROUP_TOGETHER_FN_HL,       TL_IS_8409)
		H_END
		H_BEGIN_AP(LOOPS_OVER_SCOPE_HAP,      TL_IS_8410, TL_IS_8411)
			H_F_G(LOOP_OVER_SCOPE_FN_HL,      TL_IS_8412, TL_IS_8413)
		H_END
		H_C_U(RTP_HL,                         TL_IS_8414)
		H_BEGIN_AP(DIGIT_MANAGERS_HAP,        TL_IS_8415, TL_IS_8416)
			H_C_U(DIGIT_MANAGER_HL,           TL_IS_8417)
		H_END
	H_END

}
#line 202 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 2041 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	H_BEGIN(LocationRequirements__this_exotic_package(K_OBJECT_XPACKAGE))
		H_C_T(CAPSHORTNAME_HL,                TL_IS_8418)
	H_END

	H_BEGIN(LocationRequirements__this_exotic_package(K_NUMBER_XPACKAGE))
		H_F_T(DECIMAL_TOKEN_INNER_HL,         TL_IS_8419, TL_IS_8420)
	H_END

	H_BEGIN(LocationRequirements__this_exotic_package(K_TIME_XPACKAGE))
		H_F_T(TIME_TOKEN_INNER_HL,            TL_IS_8421, TL_IS_8422)
	H_END

	H_BEGIN(LocationRequirements__this_exotic_package(K_TRUTH_STATE_XPACKAGE))
		H_F_T(TRUTH_STATE_TOKEN_INNER_HL,     TL_IS_8423, TL_IS_8424)
	H_END

}
#line 203 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;

}
#line 170 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 206 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	
{
#line 2070 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	H_BEGIN(LocationRequirements__architectural_package(I))
		H_C_T(SELF_HL,                        TL_IS_8425)
		H_C_T(NULL_HL,                        TL_IS_8426)
		H_C_T(MAX_POSITIVE_NUMBER_HL,         TL_IS_8427)
		H_C_T(MIN_NEGATIVE_NUMBER_HL,         TL_IS_8428)
	H_END

}
#line 206 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;

}
#line 171 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	
{
#line 2083 "inform7/runtime-module/Chapter 2/Hierarchy.w"
	inter_name *self_iname = Hierarchy__find(SELF_HL);
	self_iname->symbol = LargeScale__find_architectural_symbol(I, TL_IS_8429);
	InterNames__to_symbol(Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
	InterNames__to_symbol(Hierarchy__find(MIN_NEGATIVE_NUMBER_HL));
	InterNames__to_symbol(Hierarchy__find(NULL_HL));

}
#line 172 "inform7/runtime-module/Chapter 2/Hierarchy.w"
;
	H_END_DECLARATIONS
}

#line 2125 "inform7/runtime-module/Chapter 2/Hierarchy.w"
int no_kind_defaults_used;
kind_constructor *kind_defaults_used[MAX_KIND_DEFAULTS];
int Hierarchy__kind_default(kind_constructor *con, text_stream *Inter_constant_name) {
	for (int i=0; i<no_kind_defaults_used; i++)
		if (con == kind_defaults_used[i])
			return KIND_DEFAULT1_HL + i;
	if (no_kind_defaults_used >= MAX_KIND_DEFAULTS)
		internal_error("too many Neptune file-defined kinds have default values");
	location_requirement plug = LocationRequirements__plug();
	int hl = KIND_DEFAULT1_HL + no_kind_defaults_used;
	kind_defaults_used[no_kind_defaults_used++] = con;
	HierarchyLocations__con(Emit__tree(), hl, Inter_constant_name, plug);
	return hl;
}

#line 2144 "inform7/runtime-module/Chapter 2/Hierarchy.w"
package_request *Hierarchy__exotic_package(int x) {
	switch (x) {
		case K_OBJECT_XPACKAGE:            return RTKindConstructors__kind_package(K_object);
		case K_NUMBER_XPACKAGE:            return RTKindConstructors__kind_package(K_number);
		case K_TIME_XPACKAGE:              return RTKindConstructors__kind_package(K_time);
		case K_TRUTH_STATE_XPACKAGE:       return RTKindConstructors__kind_package(K_truth_state);
	}
	internal_error("unknown exotic package");
	return NULL;
}

#line 2160 "inform7/runtime-module/Chapter 2/Hierarchy.w"
inter_name *Hierarchy__find(int id) {
	return HierarchyLocations__iname(Emit__tree(), id);
}

#line 2179 "inform7/runtime-module/Chapter 2/Hierarchy.w"
inter_name *Hierarchy__make_iname_in(int id, package_request *P) {
	return HierarchyLocations__make_iname_in(Emit__tree(), id, P);
}

#line 2191 "inform7/runtime-module/Chapter 2/Hierarchy.w"
inter_name *Hierarchy__make_iname_with_memo(int id, package_request *P, wording W) {
	return HierarchyLocations__make_iname_with_memo(Emit__tree(), id, P, W);
}
inter_name *Hierarchy__make_iname_with_shorter_memo(int id, package_request *P, wording W) {
	return HierarchyLocations__make_iname_with_shorter_memo(Emit__tree(), id, P, W);
}

#line 2204 "inform7/runtime-module/Chapter 2/Hierarchy.w"
inter_name *Hierarchy__make_iname_with_memo_and_value(int id, package_request *P,
	wording W, int x) {
	inter_name *iname =
		HierarchyLocations__make_iname_with_memo_and_value(Emit__tree(), id, P, W, x);
	return iname;
}

#line 2211 "inform7/runtime-module/Chapter 2/Hierarchy.w"
inter_name *Hierarchy__make_iname_with_shorter_memo_and_value(int id, package_request *P,
	wording W, int x) {
	inter_name *iname =
		HierarchyLocations__make_iname_with_shorter_memo_and_value(Emit__tree(), id, P, W, x);
	return iname;
}

#line 2222 "inform7/runtime-module/Chapter 2/Hierarchy.w"
inter_name *Hierarchy__derive_iname_in(int id, inter_name *from, package_request *P) {
	return HierarchyLocations__derive_iname_in(Emit__tree(), id, from, P);
}

#line 2226 "inform7/runtime-module/Chapter 2/Hierarchy.w"
inter_name *Hierarchy__derive_iname_in_translating(int id, inter_name *from, package_request *P) {
	return HierarchyLocations__derive_iname_in_translating(Emit__tree(), id, from, P);
}

#line 2234 "inform7/runtime-module/Chapter 2/Hierarchy.w"
inter_name *Hierarchy__make_iname_with_specific_translation(int id, text_stream *name,
	package_request *P) {
	return HierarchyLocations__make_iname_with_specific_translation(Emit__tree(),
		id, name, P);
}

#line 2248 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__make_available(inter_name *iname) {
	text_stream *ma_as = InterNames__get_translation(iname);
	if (Str__len(ma_as) == 0) ma_as = InterNames__to_text(iname);
	LargeScale__package_type(Emit__tree(), TL_IS_8430);
	inter_symbol *S = InterNames__to_symbol(iname);
	Wiring__socket(Emit__tree(), ma_as, S);
}

#line 2256 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__make_available_one_per_name_only(inter_name *iname) {
	text_stream *ma_as = InterNames__get_translation(iname);
	if (Str__len(ma_as) == 0) ma_as = InterNames__to_text(iname);
	LargeScale__package_type(Emit__tree(), TL_IS_8431);
	inter_symbol *S = InterNames__to_symbol(iname);
	Wiring__socket_one_per_name_only(Emit__tree(), ma_as, S);
}

#line 2285 "inform7/runtime-module/Chapter 2/Hierarchy.w"
package_request *Hierarchy__package(compilation_unit *C, int hap_id) {
	module_request *M = (C) ? (CompilationUnits__to_module_package(C)) : NULL;
	return HierarchyLocations__attach_new_package(Emit__tree(), M, NULL, hap_id);
}

#line 2293 "inform7/runtime-module/Chapter 2/Hierarchy.w"
package_request *Hierarchy__local_package(int hap_id) {
	return Hierarchy__local_package_to(hap_id, current_sentence);
}

#line 2297 "inform7/runtime-module/Chapter 2/Hierarchy.w"
package_request *Hierarchy__local_package_to(int hap_id, parse_node *at) {
	return Hierarchy__package(CompilationUnits__find(at), hap_id);
}

#line 2305 "inform7/runtime-module/Chapter 2/Hierarchy.w"
package_request *Hierarchy__synoptic_package(int hap_id) {
	return HierarchyLocations__attach_new_package(Emit__tree(), NULL, NULL, hap_id);
}

#line 2309 "inform7/runtime-module/Chapter 2/Hierarchy.w"
package_request *Hierarchy__completion_package(int hap_id) {
	return HierarchyLocations__attach_new_package(Emit__tree(), NULL, NULL, hap_id);
}

#line 2329 "inform7/runtime-module/Chapter 2/Hierarchy.w"
package_request *Hierarchy__package_within(int hap_id, package_request *super) {
	return HierarchyLocations__attach_new_package(Emit__tree(), NULL, super, hap_id);
}

#line 2338 "inform7/runtime-module/Chapter 2/Hierarchy.w"
package_request *Hierarchy__make_package_in(int id, package_request *P) {
	return HierarchyLocations__subpackage(Emit__tree(), id, P);
}

#line 2346 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__apply_metadata(package_request *P, int id, text_stream *value) {
	inter_name *iname = Hierarchy__make_iname_in(id, P);
	Emit__text_constant(iname, value);
}

#line 2351 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__apply_metadata_from_number(package_request *P, int id, inter_ti N) {
	inter_name *iname = Hierarchy__make_iname_in(id, P);
	Emit__numeric_constant(iname, N);
}

#line 2356 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__apply_metadata_from_iname(package_request *P, int id, inter_name *val) {
	inter_name *iname = Hierarchy__make_iname_in(id, P);
	Emit__iname_constant(iname, K_value, val);
}

#line 2361 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__apply_metadata_from_wording(package_request *P, int id, wording W) {
	TEMPORARY_TEXT(ANT)
	WRITE_TO(ANT, "%W", W);
	Hierarchy__apply_metadata(P, id, ANT);
	DISCARD_TEXT(ANT)
}

#line 2368 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__apply_metadata_from_raw_wording(package_request *P, int id, wording W) {
	TEMPORARY_TEXT(ANT)
	WRITE_TO(ANT, "%+W", W);
	Hierarchy__apply_metadata(P, id, ANT);
	DISCARD_TEXT(ANT)
}

#line 2375 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__apply_metadata_from_filename(package_request *P, int id, filename *F) {
	TEMPORARY_TEXT(as_text)
	WRITE_TO(as_text, "%f", F);
	Hierarchy__apply_metadata(P, id, as_text);
	DISCARD_TEXT(as_text)
}

#line 2382 "inform7/runtime-module/Chapter 2/Hierarchy.w"
void Hierarchy__apply_metadata_from_heading(package_request *P, int id, heading *h) {
	Hierarchy__apply_metadata_from_iname(P, id, CompletionModule__heading_id(h));
}

#line 17 "inform7/runtime-module/Chapter 2/Noun Identifiers.w"
void NounIdentifiers__initialise_noun_compilation(noun *t) {
	if (t == NULL) internal_error("no noun");
	t->compilation_data.nt_identifier = Str__new();
	t->compilation_data.nt_iname = NULL;
}

#line 26 "inform7/runtime-module/Chapter 2/Noun Identifiers.w"
text_stream *NounIdentifiers__identifier(noun *t) {
	if (t == NULL) return TL_IS_8432;
	return t->compilation_data.nt_identifier;
}

#line 34 "inform7/runtime-module/Chapter 2/Noun Identifiers.w"
int NounIdentifiers__iname_set(noun *t) {
	if (t == NULL) return FALSE;
	if (t->compilation_data.nt_iname == NULL) return FALSE;
	return TRUE;
}

#line 40 "inform7/runtime-module/Chapter 2/Noun Identifiers.w"
void NounIdentifiers__set_iname(noun *t, inter_name *iname) {
	if (t->compilation_data.nt_iname == NULL) t->compilation_data.nt_iname = iname;
}

#line 44 "inform7/runtime-module/Chapter 2/Noun Identifiers.w"
inter_name *NounIdentifiers__iname(noun *t) {
	if (t == NULL) return NULL;
	if (t->compilation_data.nt_iname == NULL) internal_error("no iname for noun");
	return t->compilation_data.nt_iname;
}

#line 58 "inform7/runtime-module/Chapter 2/Noun Identifiers.w"
void NounIdentifiers__noun_set_translation(noun *t, text_stream *new) {
	if (t->compilation_data.nt_iname == NULL) internal_error("no instance iname yet");
	text_stream *ident = t->compilation_data.nt_identifier;
	Str__clear(ident);
	Str__copy(ident, new);
	if (Str__get_first_char(ident) == '"') Str__delete_first_character(ident);
	if (Str__get_last_char(ident) == '"') Str__delete_last_character(ident);
	inter_name *iname = t->compilation_data.nt_iname;
	if (iname) {
		InterNames__set_translation(iname, ident);
		InterNames__clear_flag(iname, MAKE_NAME_UNIQUE_ISYMF);
		Hierarchy__make_available(iname);
	}
}

#line 20 "inform7/runtime-module/Chapter 2/Compilation Units.w"
void CompilationUnits__log(compilation_unit *cu) {
	if (cu == NULL) LOG("<null>");
	else LOG("unit'%W'", Node__get_text(cu->head_node));
}

#line 25 "inform7/runtime-module/Chapter 2/Compilation Units.w"
module_request *CompilationUnits__to_module_package(compilation_unit *C) {
	if (C == NULL) internal_error("no unit");
	return C->to_module;
}

#line 36 "inform7/runtime-module/Chapter 2/Compilation Units.w"
void CompilationUnits__determine(void) {
	SyntaxTree__traverse(Task__syntax_tree(), CompilationUnits__look_for_cu);
}

#line 40 "inform7/runtime-module/Chapter 2/Compilation Units.w"
void CompilationUnits__look_for_cu(parse_node *p) {
	if (Node__get_type(p) == HEADING_NT) {
		heading *h = Headings__from_node(p);
		if ((h) && (h->level == 0)) {
			source_location sl = Wordings__location(Node__get_text(p));
			if (sl.file_of_origin) 
{
#line 51 "inform7/runtime-module/Chapter 2/Compilation Units.w"
	inform_extension *ext = Extensions__corresponding_to(
		Lexer__file_of_origin(Wordings__first_wn(Node__get_text(p))));

	TEMPORARY_TEXT(pname)
	
{
#line 135 "inform7/runtime-module/Chapter 2/Compilation Units.w"
	if (ext == NULL) {
		WRITE_TO(pname, "source_text");
	} else {
		WRITE_TO(pname, "%X", ext->as_copy->edition->work);
		LOOP_THROUGH_TEXT(pos, pname)
			if (Str__get(pos) == ' ')
				Str__put(pos, '_');
			else
				Str__put(pos, Characters__tolower(Str__get(pos)));
	}

}
#line 55 "inform7/runtime-module/Chapter 2/Compilation Units.w"
;
	module_request *M = LargeScale__module_request(Emit__tree(), pname);
	inter_name *id_iname = NULL;
	if (ext) id_iname = Hierarchy__make_iname_in(EXTENSION_ID_HL, M->where_found);
	
{
#line 72 "inform7/runtime-module/Chapter 2/Compilation Units.w"
	inter_ti cat = 1;
	if (ext) cat = 2;
	if (Extensions__is_standard(ext)) cat = 3;
	Hierarchy__apply_metadata_from_number(M->where_found, EXT_CATEGORY_MD_HL, cat);

}
#line 59 "inform7/runtime-module/Chapter 2/Compilation Units.w"
;
	DISCARD_TEXT(pname)

	compilation_unit *C = CREATE(compilation_unit);
	C->head_node = p;
	C->to_module = M;
	C->extension = ext;
	C->extension_id = id_iname;
	CompilationUnits__join(p, C);

	if (ext) 
{
#line 84 "inform7/runtime-module/Chapter 2/Compilation Units.w"
	text_stream *desc = Str__new();
	WRITE_TO(desc, "extension metadata for %S", ext->as_copy->edition->work->raw_title);
	Sequence__queue(&CompilationUnits__compilation_agent,
		STORE_POINTER_compilation_unit(C), desc);

}
#line 69 "inform7/runtime-module/Chapter 2/Compilation Units.w"
;

}
#line 45 "inform7/runtime-module/Chapter 2/Compilation Units.w"
;
		}
	}
}

#line 90 "inform7/runtime-module/Chapter 2/Compilation Units.w"
void CompilationUnits__compilation_agent(compilation_subtask *t) {
	compilation_unit *CU = RETRIEVE_POINTER_compilation_unit(t->data);
	inform_extension *ext = CU->extension;
	module_request *M = CU->to_module;
	Hierarchy__apply_metadata(M->where_found, EXT_AUTHOR_MD_HL,
		ext->as_copy->edition->work->raw_author_name);
	Hierarchy__apply_metadata(M->where_found, EXT_TITLE_MD_HL,
		ext->as_copy->edition->work->raw_title);
	TEMPORARY_TEXT(V)
	semantic_version_number N = ext->as_copy->edition->version;
	WRITE_TO(V, "%v", &N);
	Hierarchy__apply_metadata(M->where_found, EXT_VERSION_MD_HL, V);
	DISCARD_TEXT(V)
	Emit__numeric_constant(CU->extension_id, 0);
	TEMPORARY_TEXT(C)
	WRITE_TO(C, "%S", ext->as_copy->edition->work->raw_title);
	if (VersionNumbers__is_null(N) == FALSE) WRITE_TO(C, " version %v", &N);
	WRITE_TO(C, " by %S", ext->as_copy->edition->work->raw_author_name);
	if (Str__len(ext->extra_credit_as_lexed) > 0)
		WRITE_TO(C, " (%S)", ext->extra_credit_as_lexed);
	Hierarchy__apply_metadata(M->where_found, EXT_CREDIT_MD_HL, C);
	DISCARD_TEXT(C)
	if (Str__len(ext->extra_credit_as_lexed) > 0)
		Hierarchy__apply_metadata(M->where_found, EXT_EXTRA_CREDIT_MD_HL,
			ext->extra_credit_as_lexed);
	TEMPORARY_TEXT(the_author_name)
	WRITE_TO(the_author_name, "%S", ext->as_copy->edition->work->author_name);
	int self_penned = FALSE;
	if (BibliographicData__story_author_is(the_author_name)) self_penned = TRUE;
	inter_ti modesty = 1;
	if ((ext->authorial_modesty == FALSE) &&       
		(Extensions__is_standard(ext) == FALSE) && 
		((general_authorial_modesty == FALSE) ||   
			(self_penned == FALSE)))               
		modesty = 0;
	Hierarchy__apply_metadata_from_number(M->where_found, EXT_MODESTY_MD_HL, modesty);
	Hierarchy__apply_metadata_from_number(M->where_found, EXT_WORD_COUNT_MD_HL,
		(inter_ti) TextFromFiles__total_word_count(ext->read_into_file));
	DISCARD_TEXT(the_author_name)
}

#line 152 "inform7/runtime-module/Chapter 2/Compilation Units.w"
void CompilationUnits__complete_metadata(void) {
	compilation_unit *C;
	LOOP_OVER(C, compilation_unit) {
		inform_extension *ext = C->extension;
		if (ext) {
			package_request *pack = C->to_module->where_found;
			Hierarchy__apply_metadata_from_number(pack, EXT_AT_MD_HL,
				(inter_ti) Wordings__first_wn(ext->body_text));
			parse_node *inc = Extensions__get_inclusion_sentence(ext);
			if (Wordings__nonempty(Node__get_text(inc))) {
				Hierarchy__apply_metadata_from_number(pack, EXT_INCLUDED_AT_MD_HL,
					(inter_ti) Wordings__first_wn(Node__get_text(inc)));
				inform_extension *owner = NULL;
				source_location sl = Wordings__location(Node__get_text(inc));
				if (sl.file_of_origin == NULL) owner = NULL;
				else owner = Extensions__corresponding_to(
					Lexer__file_of_origin(Wordings__first_wn(Node__get_text(inc))));
				if (owner) {
					inter_name *owner_id = CompilationUnits__extension_id(owner);
					if (owner_id)
						Hierarchy__apply_metadata_from_iname(pack,
							EXT_INCLUDED_BY_MD_HL, owner_id);
				} else {
					if (Lexer__word_location(Wordings__first_wn(Node__get_text(inc))).file_of_origin == NULL)
						Hierarchy__apply_metadata_from_number(pack, EXT_AUTO_INCLUDED_MD_HL, 1);
				}
			}
			if (Extensions__is_standard(ext))
				Hierarchy__apply_metadata_from_number(pack, EXT_STANDARD_MD_HL, 1);
		}
	}
}

#line 188 "inform7/runtime-module/Chapter 2/Compilation Units.w"
inter_name *CompilationUnits__extension_id(inform_extension *owner) {
	compilation_unit *owner_C;
	LOOP_OVER(owner_C, compilation_unit)
		if (owner_C->extension == owner)
			return owner_C->extension_id;
	return NULL;
}

#line 204 "inform7/runtime-module/Chapter 2/Compilation Units.w"
void CompilationUnits__join(parse_node *p, compilation_unit *C) {
	if (Node__get_unit(p) == NULL) {
		Node__set_unit(p, C);
		for (parse_node *d = p->down; d; d = d->next)
			CompilationUnits__join(d, C);
	}
}

#line 216 "inform7/runtime-module/Chapter 2/Compilation Units.w"
void CompilationUnits__assign_to_same_unit(parse_node *to, parse_node *from) {
	CompilationUnits__join(to, Node__get_unit(from));
}

#line 224 "inform7/runtime-module/Chapter 2/Compilation Units.w"
compilation_unit *CompilationUnits__find(parse_node *from) {
	if (from) return Node__get_unit(from);
	return NULL;
}

#line 16 "inform7/runtime-module/Chapter 2/Emit.w"
inter_tree *main_emission_tree = NULL;

#line 18 "inform7/runtime-module/Chapter 2/Emit.w"
inter_tree *Emit__create_emission_tree(void) {
	main_emission_tree = InterTree__new();
	LargeScale__begin_new_tree(main_emission_tree);
	return main_emission_tree;
}
inter_tree *Emit__tree(void) {
	return main_emission_tree;
}

#line 27 "inform7/runtime-module/Chapter 2/Emit.w"
inter_ti Emit__symbol_id(inter_symbol *S) {
	return InterSymbolsTable__id_at_bookmark(Emit__at(), S);
}

#line 31 "inform7/runtime-module/Chapter 2/Emit.w"
inter_warehouse *Emit__warehouse(void) {
	return InterTree__warehouse(Emit__tree());
}

#line 35 "inform7/runtime-module/Chapter 2/Emit.w"
inter_bookmark *Emit__at(void) {
	return Packaging__at(Emit__tree());
}

#line 39 "inform7/runtime-module/Chapter 2/Emit.w"
inter_ti Emit__baseline(void) {
	return Produce__baseline(Emit__at());
}

#line 43 "inform7/runtime-module/Chapter 2/Emit.w"
inter_package *Emit__package(void) {
	return InterBookmark__package(Emit__at());
}

#line 47 "inform7/runtime-module/Chapter 2/Emit.w"
package_request *Emit__current_enclosure(void) {
	return Packaging__enclosure(Emit__tree());
}

#line 51 "inform7/runtime-module/Chapter 2/Emit.w"
packaging_state Emit__new_packaging_state(void) {
	return Packaging__stateless();
}

#line 61 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__holster_iname(value_holster *VH, inter_name *iname) {
	if (Holsters__value_pair_allowed(VH)) {
		if (iname == NULL) internal_error("no iname to holster");
		Holsters__holster_pair(VH, Emit__to_value_pair(iname));
	}
}

#line 72 "inform7/runtime-module/Chapter 2/Emit.w"
inter_pair Emit__symbol_to_value_pair(inter_symbol *S) {
	return Emit__stvp_inner(S, InterBookmark__package(Emit__at()));
}

#line 76 "inform7/runtime-module/Chapter 2/Emit.w"
inter_pair Emit__to_value_pair(inter_name *iname) {
	return Emit__stvp_inner(InterNames__to_symbol(iname), InterBookmark__package(Emit__at()));
}

#line 80 "inform7/runtime-module/Chapter 2/Emit.w"
inter_pair Emit__to_value_pair_in_context(inter_name *context, inter_name *iname) {
	inter_package *pack = Packaging__incarnate(InterNames__location(context));
	inter_symbol *S = InterNames__to_symbol(iname);
	return Emit__stvp_inner(S, pack);
}

#line 86 "inform7/runtime-module/Chapter 2/Emit.w"
inter_pair Emit__stvp_inner(inter_symbol *S, inter_package *pack) {
	if (S) return InterValuePairs__symbolic_in(pack, S);
	return InterValuePairs__number(0);
}

#line 101 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__kind(inter_name *iname, inter_name *super,
	inter_ti constructor, int arity, kind **operand_kinds) {
	packaging_state save = Packaging__enter_home_of(iname);
	inter_symbol *S = InterNames__to_symbol(iname);
	inter_symbol *SS = (super)?InterNames__to_symbol(super):NULL;
	inter_ti operands[MAX_KIND_ARITY];
	if (arity > MAX_KIND_ARITY) internal_error("kind arity too high");
	for (int i=0; i<arity; i++) {
		if ((operand_kinds[i] == K_nil) || (operand_kinds[i] == K_void)) operands[i] = 0;
		else operands[i] = Produce__kind_to_TID(Emit__at(), operand_kinds[i]);
	}
	Produce__guard(TypenameInstruction__new(Emit__at(), S, constructor, SS, arity,
		operands, Emit__baseline(), NULL));
	InterNames__to_symbol(iname);
	Packaging__exit(Emit__tree(), save);
}

#line 124 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__pragma(text_stream *target, text_stream *text) {
	inter_tree *I = Emit__tree();
	LargeScale__emit_pragma(I, target, text);
	LOGIF(USE_OPTIONS, "Pragma set for target '%S': '%S'\n", target, text);
}

#line 136 "inform7/runtime-module/Chapter 2/Emit.w"
inter_name *Emit__numeric_constant(inter_name *con_iname, inter_ti val) {
	return Emit__numeric_constant_inner(con_iname,
		InterValuePairs__number_in_base(val, 10), INT32_ITCONC);
}

#line 141 "inform7/runtime-module/Chapter 2/Emit.w"
inter_name *Emit__named_numeric_constant_hex(inter_name *con_iname, inter_ti val) {
	return Emit__numeric_constant_inner(con_iname,
		InterValuePairs__number_in_base(val, 16), INT32_ITCONC);
}

#line 146 "inform7/runtime-module/Chapter 2/Emit.w"
inter_name *Emit__named_unchecked_constant_hex(inter_name *con_iname, inter_ti val) {
	return Emit__numeric_constant_inner(con_iname,
		InterValuePairs__number_in_base(val, 16), UNCHECKED_ITCONC);
}

#line 151 "inform7/runtime-module/Chapter 2/Emit.w"
inter_name *Emit__named_numeric_constant_signed(inter_name *con_iname, int val) {
	return Emit__numeric_constant_inner(con_iname,
		InterValuePairs__signed_number(val), INT32_ITCONC);
}

#line 156 "inform7/runtime-module/Chapter 2/Emit.w"
inter_name *Emit__unchecked_numeric_constant(inter_name *con_iname, inter_ti val) {
	return Emit__numeric_constant_inner(con_iname,
		InterValuePairs__number_in_base(val, 10), UNCHECKED_ITCONC);
}

#line 161 "inform7/runtime-module/Chapter 2/Emit.w"
inter_name *Emit__numeric_constant_inner(inter_name *con_iname, inter_pair val,
	inter_ti constructor_code) {
	packaging_state save = Packaging__enter_home_of(con_iname);
	inter_symbol *con_s = InterNames__to_symbol(con_iname);
	Produce__guard(ConstantInstruction__new(Emit__at(), con_s,
		InterTypes__from_constructor_code(constructor_code), val,
		Emit__baseline(), NULL));
	Packaging__exit(Emit__tree(), save);
	return con_iname;
}

#line 175 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__text_constant(inter_name *con_iname, text_stream *contents) {
	packaging_state save = Packaging__enter_home_of(con_iname);
	inter_symbol *con_s = InterNames__to_symbol(con_iname);
	Produce__guard(ConstantInstruction__new(Emit__at(), con_s,
		InterTypes__from_constructor_code(TEXT_ITCONC),
		InterValuePairs__from_text(Emit__at(), contents), Emit__baseline(), NULL));
	Packaging__exit(Emit__tree(), save);
}

#line 184 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__text_constant_literal(inter_name *con_iname, text_stream *contents) {
	packaging_state save = Packaging__enter_home_of(con_iname);
	inter_symbol *con_s = InterNames__to_symbol(con_iname);
	Produce__guard(ConstantInstruction__new(Emit__at(), con_s,
		LargeScale__text_literal_type(Emit__tree()),
		InterValuePairs__from_text(Emit__at(), contents), Emit__baseline(), NULL));
	Packaging__exit(Emit__tree(), save);
}

#line 196 "inform7/runtime-module/Chapter 2/Emit.w"
inter_name *Emit__iname_constant(inter_name *con_iname, kind *K, inter_name *val_iname) {
	packaging_state save = Packaging__enter_home_of(con_iname);
	inter_symbol *con_s = InterNames__to_symbol(con_iname);
	inter_symbol *val_s = (val_iname)?InterNames__to_symbol(val_iname):NULL;
	if (val_s == NULL) {
		if (Kinds__Behaviour__is_object(K))
			val_s = InterNames__to_symbol(Hierarchy__find(NOTHING_HL));
		else
			internal_error("can't handle a null alias");
	}
	Produce__guard(ConstantInstruction__new(Emit__at(), con_s,
		Produce__kind_to_type(K), Emit__symbol_to_value_pair(val_s),
		Emit__baseline(), NULL));
	Packaging__exit(Emit__tree(), save);
	return con_iname;
}

#line 217 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__text_constant_from_wide_string(inter_name *con_iname, inchar32_t *str) {
	inter_name *iname = TextLiterals__to_value(Feeds__feed_C_string(str));
	Emit__named_generic_constant(con_iname,
		Emit__to_value_pair_in_context(con_iname, iname));
}

#line 223 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__serial_number(inter_name *con_iname, text_stream *serial) {
	packaging_state save = Packaging__enter_home_of(con_iname);
	inter_pair val = InterValuePairs__from_text(Emit__at(), serial);
	Emit__named_generic_constant(con_iname, val);
	Packaging__exit(Emit__tree(), save);
}

#line 234 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__initial_value_as_constant(inter_name *con_iname, nonlocal_variable *var) {
	Emit__named_generic_constant(con_iname,
		RTVariables__initial_value_as_pair(con_iname, var));
}

#line 239 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__initial_value_as_raw_text(inter_name *con_iname, nonlocal_variable *var) {
	wording W = NonlocalVariables__initial_value_as_plain_text(var);
	TEMPORARY_TEXT(CONTENT)
	BibliographicData__compile_bibliographic_text(CONTENT,
		Lexer__word_text(Wordings__first_wn(W)), XML_BIBTEXT_MODE);
	Emit__text_constant(con_iname, CONTENT);
	DISCARD_TEXT(CONTENT)
}

#line 251 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__named_generic_constant(inter_name *con_iname, inter_pair val) {
	packaging_state save = Packaging__enter_home_of(con_iname);
	inter_symbol *con_s = InterNames__to_symbol(con_iname);
	Produce__guard(ConstantInstruction__new(Emit__at(), con_s,
		InterTypes__unchecked(), val, Emit__baseline(), NULL));
	Packaging__exit(Emit__tree(), save);
}

#line 262 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__instance(inter_name *inst_iname, kind *K, inter_ti v, int has_value) {
	packaging_state save = Packaging__enter_home_of(inst_iname);
	inter_symbol *inst_s = InterNames__to_symbol(inst_iname);
	inter_pair val = has_value ? InterValuePairs__number(v) : InterValuePairs__undef();
	Produce__guard(InstanceInstruction__new(Emit__at(), inst_s,
		Produce__kind_to_symbol(K), val, Emit__baseline(), NULL));
	Packaging__exit(Emit__tree(), save);
}

#line 274 "inform7/runtime-module/Chapter 2/Emit.w"
inter_symbol *Emit__variable(inter_name *var_iname, kind *K, inter_pair val) {
	packaging_state save = Packaging__enter_home_of(var_iname);
	inter_symbol *var_s = InterNames__to_symbol(var_iname);
	inter_type type = InterTypes__unchecked();
	if ((K) && (K != K_value))
		type = InterTypes__from_type_name(Produce__kind_to_symbol(K));
	Produce__guard(VariableInstruction__new(Emit__at(), var_s, type, val,
		Emit__baseline(), NULL));
	Packaging__exit(Emit__tree(), save);
	return var_s;
}

#line 289 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__property(inter_name *prop_iname, kind *K) {
	packaging_state save = Packaging__enter_home_of(prop_iname);
	inter_symbol *prop_s = InterNames__to_symbol(prop_iname);
	inter_type type = InterTypes__unchecked();
	if ((K) && (K != K_value))
		type = InterTypes__from_type_name(Produce__kind_to_symbol(K));
	Produce__guard(PropertyInstruction__new(Emit__at(), prop_s, type, Emit__baseline(), NULL));
	Packaging__exit(Emit__tree(), save);
}

#line 299 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__permission(property *prn, inter_symbol *owner_s, inter_name *storage_iname) {
	inter_name *prop_iname = RTProperties__iname(prn);
	inter_symbol *store_s = (storage_iname)?InterNames__to_symbol(storage_iname):NULL;
	inter_symbol *prop_s = InterNames__to_symbol(prop_iname);
	Produce__guard(PermissionInstruction__new(Emit__at(), prop_s, owner_s, store_s,
		Emit__baseline(), NULL));
}

#line 310 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__propertyvalue(property *P, inter_name *owner, inter_pair val) {
	inter_symbol *prop_s = InterNames__to_symbol(RTProperties__iname(P));
	inter_symbol *owner_s = InterNames__to_symbol(owner);
	Produce__guard(PropertyValueInstruction__new(Emit__at(), prop_s, owner_s, val,
		Emit__baseline(), NULL));
}

#line 324 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__intervention(text_stream *raw_matter, text_stream *replacing) {
	filename *F = NULL;
	inter_ti lc = 0;
	if (current_sentence) {
		wording W = current_sentence->text_parsed;
		source_file *sf = Lexer__file_of_origin(Wordings__first_wn(W));
		if (sf) F = TextFromFiles__get_filename(sf);
		lc = (inter_ti) Lexer__line_of_origin(Wordings__first_wn(W));
	}
	Produce__guard(
		InsertInstruction__new(Emit__at(), raw_matter, replacing, F, lc,
		Emit__baseline(), NULL));
}

#line 341 "inform7/runtime-module/Chapter 2/Emit.w"
void Emit__append(inter_name *iname, text_stream *text) {
	inter_symbol *symbol = InterNames__to_symbol(iname);
	SymbolAnnotation__set_t(InterPackage__tree(InterSymbol__package(symbol)),
		InterSymbol__package(symbol), symbol, APPEND_IANN, text);
}

#line 25 "inform7/runtime-module/Chapter 2/Emit Code.w"
inter_bookmark *EmitCode__at(void) {
	return Produce__at(Emit__tree());
}

#line 36 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__up(void) {
	Produce__up(Emit__tree());
}
void EmitCode__down(void) {
	Produce__down(Emit__tree());
}

#line 47 "inform7/runtime-module/Chapter 2/Emit Code.w"
int EmitCode__level(void) {
	return Produce__level(Emit__tree());
}

#line 54 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__code(void) {
	Produce__code(Emit__tree());
}

#line 58 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__reference(void) {
	Produce__reference(Emit__tree());
}

#line 67 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__comment(text_stream *text) {
	if (Functions__a_function_is_being_compiled() == FALSE)
		internal_error("code comment emitted outside function");
	Produce__guard(CommentInstruction__new(EmitCode__at(), text, NULL,
		(inter_ti) EmitCode__level()));
}

#line 77 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__provenance(text_provenance from) {
	Produce__provenance(Emit__tree(), from);
}

#line 85 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_number(inter_ti N) {
	Produce__val(Emit__tree(), K_number, InterValuePairs__number(N));
}

#line 89 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_true(void) {
	Produce__val(Emit__tree(), K_truth_state, InterValuePairs__number(1));
}

#line 93 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_false(void) {
	Produce__val(Emit__tree(), K_truth_state, InterValuePairs__number(0));
}

#line 97 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_iname(kind *K, inter_name *iname) {
	Produce__val_iname(Emit__tree(), K, iname);
}

#line 101 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_text(text_stream *text) {
	Produce__val_text(Emit__tree(), text);
}

#line 105 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_dword(text_stream *text) {
	Produce__val_dword(Emit__tree(), text);
}

#line 109 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_real(double g) {
	Produce__val_real(Emit__tree(), g);
}

#line 113 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_nothing(void) {
	Produce__val_nothing(Emit__tree());
}

#line 117 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__val_symbol(kind *K, inter_symbol *S) {
	Produce__val_symbol(Emit__tree(), K, S);
}

#line 127 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__test_if_iname_has_property(kind *K, inter_name *N, property *prn) {
	EmitCode__test_if_symbol_has_property(K, InterNames__to_symbol(N), prn);
}
void EmitCode__test_if_symbol_has_property(kind *K, inter_symbol *S, property *prn) {
	if (RTProperties__stored_in_negation(prn)) {
		EmitCode__inv(NOT_BIP);
		EmitCode__down();
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
				EmitCode__val_symbol(K, S);
				EmitCode__val_iname(K_value,
					RTProperties__iname(EitherOrProperties__get_negation(prn)));
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(PROPERTYVALUE_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
			EmitCode__val_symbol(K, S);
			EmitCode__val_iname(K_value, RTProperties__iname(prn));
		EmitCode__up();
	}
}

#line 157 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__cast(kind *F, kind *T) {
	Produce__cast(Emit__tree(), F, T);
}

#line 164 "inform7/runtime-module/Chapter 2/Emit Code.w"
int EmitCode__cast_possible(kind *F, kind *T) {
	F = Kinds__weaken(F, K_object);
	T = Kinds__weaken(T, K_object);
	if ((T) && (F) && (T->construct != F->construct) &&
		(Kinds__Behaviour__definite(T)) && (Kinds__Behaviour__definite(F)) &&
		(Kinds__eq(F, K_object) == FALSE) &&
		(Kinds__eq(T, K_object) == FALSE) &&
		(T->construct != CON_property))
		return TRUE;
	return FALSE;
}

#line 182 "inform7/runtime-module/Chapter 2/Emit Code.w"
int EmitCode__casting_call(kind *F, kind *T, int *down) {
	if (EmitCode__cast_possible(F, T)) {
		if (Str__len(Kinds__Behaviour__get_identifier(T)) == 0) {
			return TRUE;
		}
		if ((Kinds__FloatingPoint__uses_floating_point(F)) &&
			(Kinds__FloatingPoint__uses_floating_point(T))) {
			return TRUE;
		}
		TEMPORARY_TEXT(N)
		WRITE_TO(N, "%S_to_%S",
			Kinds__Behaviour__get_identifier(F),
			Kinds__Behaviour__get_identifier(T));
		inter_name *iname = HierarchyLocations__find_by_name(Emit__tree(), N);
		DISCARD_TEXT(N)
		EmitCode__call(iname);
		*down = TRUE;
		EmitCode__down();
		if (Kinds__Behaviour__uses_block_values(T)) Frames__emit_new_local_value(T);
		return TRUE;
	}
	return FALSE;
}

#line 210 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__ref_iname(kind *K, inter_name *iname) {
	Produce__ref_iname(Emit__tree(), K, iname);
}

#line 214 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__ref_symbol(kind *K, inter_symbol *S) {
	Produce__ref_symbol(Emit__tree(), K, S);
}

#line 222 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__inv(inter_ti bip) {
	Produce__inv_primitive(Emit__tree(), bip);
}

#line 226 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__call(inter_name *fn_iname) {
	Produce__inv_call_iname(Emit__tree(), fn_iname);
}

#line 230 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__call_symbol(inter_symbol *S) {
	Produce__inv_call_symbol(Emit__tree(), S);
}

#line 239 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__rtrue(void) {
	Produce__rtrue(Emit__tree());
}

#line 243 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__rfalse(void) {
	Produce__rfalse(Emit__tree());
}

#line 250 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__push(inter_name *iname) {
	Produce__push(Emit__tree(), iname);
}

#line 254 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__pull(inter_name *iname) {
	Produce__pull(Emit__tree(), iname);
}

#line 263 "inform7/runtime-module/Chapter 2/Emit Code.w"
inter_symbol *EmitCode__reserve_label(text_stream *identifier) {
	return Produce__reserve_label(Emit__tree(), identifier);
}

#line 267 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__place_label(inter_symbol *lab_s) {
	Produce__place_label(Emit__tree(), lab_s);
}

#line 271 "inform7/runtime-module/Chapter 2/Emit Code.w"
void EmitCode__lab(inter_symbol *L) {
	Produce__lab(Emit__tree(), L);
}

#line 22 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_word(inter_name *name, kind *K) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, K, FALSE, CONST_LIST_FORMAT_WORDS);
	return save;
}

#line 28 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_word_by_extent(inter_name *name, kind *K) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, K, FALSE, CONST_LIST_FORMAT_WORDS_BY_EXTENT);
	return save;
}

#line 34 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_unchecked(inter_name *name) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, NULL, TRUE, CONST_LIST_FORMAT_WORDS);
	return save;
}

#line 40 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_byte(inter_name *name, kind *K) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, K, FALSE, CONST_LIST_FORMAT_BYTES);
	return save;
}

#line 46 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_byte_by_extent(inter_name *name, kind *K) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, K, FALSE, CONST_LIST_FORMAT_BYTES_BY_EXTENT);
	return save;
}

#line 52 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_bounded(inter_name *name, kind *K) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, K, FALSE, CONST_LIST_FORMAT_B_WORDS);
	return save;
}

#line 58 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_verb(inter_name *name, kind *K) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, K, FALSE, CONST_LIST_FORMAT_GRAMMAR);
	return save;
}

#line 64 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_inline(inter_name *name, kind *K) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, K, FALSE, CONST_LIST_FORMAT_INLINE);
	return save;
}

#line 80 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
packaging_state EmitArrays__begin_sum_constant(inter_name *name, kind *K) {
	packaging_state save = Packaging__enter_home_of(name);
	EmitArrays__begin_inner(name, K, FALSE, CONST_LIST_FORMAT_SUM);
	return save;
}

#line 92 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__numeric_entry(inter_ti N) {
	EmitArrays__entry_inner(InterValuePairs__number(N));
}

#line 96 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__iname_entry(inter_name *iname) {
	inter_symbol *alias;
	if (iname == NULL) alias = InterNames__to_symbol(Hierarchy__find(NOTHING_HL));
	else alias = InterNames__to_symbol(iname);
	EmitArrays__entry_inner(Emit__symbol_to_value_pair(alias));
}

#line 103 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__null_entry(void) {
	EmitArrays__iname_entry(Hierarchy__find(NULL_HL));
}

#line 107 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__text_entry(text_stream *content) {
	inter_pair val = InterValuePairs__from_text(Emit__at(), content);
	EmitArrays__entry_inner(val);
}

#line 112 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__dword_entry(text_stream *content) {
	inter_pair val = InterValuePairs__from_singular_dword(Emit__at(), content);
	EmitArrays__entry_inner(val);
}

#line 117 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__plural_dword_entry(text_stream *content) {
	inter_pair val = InterValuePairs__from_plural_dword(Emit__at(), content);
	EmitArrays__entry_inner(val);
}

#line 122 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__generic_entry(inter_pair val) {
	EmitArrays__entry_inner(val);
}

#line 130 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__end(packaging_state save) {
	EmitArrays__end_inner();
	Packaging__exit(Emit__tree(), save);
}

#line 152 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
lifo_stack *emission_array_stack = NULL; 

#line 154 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
nascent_array *EmitArrays__current(void) {
	if (emission_array_stack)
		return TOP_OF_LIFO_STACK(nascent_array, emission_array_stack);
	return NULL;
}

#line 165 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
nascent_array *EmitArrays__push_new(void) {
	if (emission_array_stack == NULL)
		emission_array_stack = NEW_LIFO_STACK(nascent_array);
	nascent_array *A = CREATE(nascent_array);
	A->capacity = 0;
	A->space_used = 0;
	A->entry_kind = NULL;
	A->array_name_symbol = NULL;
	A->array_form = CONST_LIST_FORMAT_WORDS;
	A->entry_storage = NULL;
	PUSH_TO_LIFO_STACK(A, nascent_array, emission_array_stack);
	return A;
}

#line 179 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
nascent_array *EmitArrays__pull(void) {
	if (emission_array_stack)
		return PULL_FROM_LIFO_STACK(nascent_array, emission_array_stack);
	internal_error("no array stack");
	return NULL;
}

#line 189 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__begin_inner(inter_name *N, kind *K, int unchecked, inter_ti format) {
	inter_symbol *symb = InterNames__to_symbol(N);
	nascent_array *current_A = EmitArrays__push_new();
	current_A->entry_kind = (unchecked)?NULL:(K?K:K_value);
	current_A->array_name_symbol = symb;
	current_A->array_form = format;
}

#line 200 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__entry_inner(inter_pair val) {
	nascent_array *current_A = EmitArrays__current();
	if (current_A == NULL) internal_error("no nascent array");
	int N = current_A->space_used;
	if (N >= current_A->capacity) 
{
#line 209 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
	int M = 4*(N+1);
	if (current_A->capacity == 0) M = 16;
	inter_pair *old_storage = current_A->entry_storage;
	current_A->entry_storage = Memory__calloc(M, sizeof(inter_pair), EMIT_ARRAY_MREASON);
	for (int i=0; i<current_A->capacity; i++) current_A->entry_storage[i] = old_storage[i];
	if (old_storage) Memory__I7_array_free(old_storage, EMIT_ARRAY_MREASON,
		current_A->capacity, sizeof(inter_pair));
	current_A->capacity = M;

}
#line 204 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
;
	current_A->entry_storage[current_A->space_used++] = val;
}

#line 223 "inform7/runtime-module/Chapter 2/Emit Arrays.w"
void EmitArrays__end_inner(void) {
	nascent_array *current_A = EmitArrays__pull();
	if (current_A == NULL) internal_error("no nascent array");
	inter_symbol *con_s = current_A->array_name_symbol;
	kind *K = current_A->entry_kind;
	inter_ti CID = InterTypes__to_TID(InterBookmark__scope(Emit__at()), InterTypes__unchecked());
	if (K) {
		inter_symbol *con_kind = NULL;
		if (ConstantInstruction__is_a_genuine_list_format(current_A->array_form))
			con_kind = Produce__kind_to_symbol(Kinds__unary_con(CON_list_of, K));
		else
			con_kind = Produce__kind_to_symbol(K);
		if (con_kind) CID = Emit__symbol_id(con_kind);
	}
	inter_tree_node *array_in_progress =
		Inode__new_with_3_data_fields(Emit__at(), CONSTANT_IST, Emit__symbol_id(con_s), CID,
			current_A->array_form, NULL, Emit__baseline());
	int pos = array_in_progress->W.extent;
	Inode__extend_instruction_by(array_in_progress, (unsigned int) (2*(current_A->space_used)));
	for (int i=0; i<current_A->space_used; i++, pos += 2)
		InterValuePairs__set(array_in_progress, pos, current_A->entry_storage[i]);
	Produce__guard(VerifyingInter__instruction(
		Emit__package(), array_in_progress));
	NodePlacement__move_to_moving_bookmark(array_in_progress, Emit__at());
}

#line 34 "inform7/runtime-module/Chapter 2/Interventions.w"
void Interventions__make_all(void) {
	source_text_intervention *sti;
	LOOP_OVER(sti, source_text_intervention)
		if (sti->infs_to_include_with == NULL) {
			current_sentence = sti->where_made;
			Emit__intervention(Interventions__expand_bracket_plus(sti->matter),
				sti->replacing);
		}
}

#line 47 "inform7/runtime-module/Chapter 2/Interventions.w"
void Interventions__make_for_subject(inter_name *iname, inference_subject *infs) {
	source_text_intervention *sti;
	LOOP_OVER(sti, source_text_intervention)
		if (sti->infs_to_include_with == infs) {
			current_sentence = sti->where_made;
			Emit__append(iname, Interventions__expand_bracket_plus(sti->matter));
		}
}

#line 82 "inform7/runtime-module/Chapter 2/Interventions.w"
text_stream *Interventions__expand_bracket_plus(text_stream *S) {
	text_stream *OUT = Str__new();
	int col = 1, sfp = 0;
	inchar32_t cr;
	TEMPORARY_TEXT(heading_name)
	TEMPORARY_TEXT(command)
	TEMPORARY_TEXT(argument)
	do {
		Str__clear(command);
		Str__clear(argument);
		
{
#line 125 "inform7/runtime-module/Chapter 2/Interventions.w"
	cr = Str__get_at(S, sfp); if (cr == 0) cr = CH32EOF; else sfp++;
	col++; if ((cr == 10) || (cr == 13)) col = 0;

}
#line 92 "inform7/runtime-module/Chapter 2/Interventions.w"
;
		NewCharacter: if (cr == CH32EOF) break;
		if (cr == '{') {
			
{
#line 125 "inform7/runtime-module/Chapter 2/Interventions.w"
	cr = Str__get_at(S, sfp); if (cr == 0) cr = CH32EOF; else sfp++;
	col++; if ((cr == 10) || (cr == 13)) col = 0;

}
#line 95 "inform7/runtime-module/Chapter 2/Interventions.w"
;
			if (cr == '-') {
				
{
#line 159 "inform7/runtime-module/Chapter 2/Interventions.w"
	Str__clear(command);
	Str__clear(argument);
	int com_mode = TRUE;
	while (TRUE) {
		
{
#line 125 "inform7/runtime-module/Chapter 2/Interventions.w"
	cr = Str__get_at(S, sfp); if (cr == 0) cr = CH32EOF; else sfp++;
	col++; if ((cr == 10) || (cr == 13)) col = 0;

}
#line 163 "inform7/runtime-module/Chapter 2/Interventions.w"
;
		if ((cr == '}') || (cr == CH32EOF)) break;
		if ((cr == ':') && (com_mode)) { com_mode = FALSE; continue; }
		if (com_mode) PUT_TO(command, cr);
		else PUT_TO(argument, cr);
	}

}
#line 97 "inform7/runtime-module/Chapter 2/Interventions.w"
;
				if (Str__get_first_char(command) == '!') continue;
				
{
#line 171 "inform7/runtime-module/Chapter 2/Interventions.w"
	LOG("command: <%S> argument: <%S>\n", command, argument);
	Problems__quote_stream(1, command);
	StandardProblems__unlocated_problem(Task__syntax_tree(), _p_(PM_TemplateError),
		"In an explicit Inform 6 code insertion, I recognise a few special "
		"notations in the form '{-command}'. This time, though, the unknown notation "
		"{-%1} has been used, and this is an error. (It seems very unlikely indeed "
		"that this could be legal Inform 6 which I'm misreading, but if so, try "
		"adjusting the spacing to make this problem message go away.)");


}
#line 99 "inform7/runtime-module/Chapter 2/Interventions.w"
;
				continue;
			} else { 
				if (OUT) PUT_TO(OUT, '{');
				goto NewCharacter;
			}
		}
		if (cr == '(') {
			
{
#line 125 "inform7/runtime-module/Chapter 2/Interventions.w"
	cr = Str__get_at(S, sfp); if (cr == 0) cr = CH32EOF; else sfp++;
	col++; if ((cr == 10) || (cr == 13)) col = 0;

}
#line 107 "inform7/runtime-module/Chapter 2/Interventions.w"
;
			if (cr == '+') {
				
{
#line 146 "inform7/runtime-module/Chapter 2/Interventions.w"
	TEMPORARY_TEXT(i7_exp)
	while (TRUE) {
		
{
#line 125 "inform7/runtime-module/Chapter 2/Interventions.w"
	cr = Str__get_at(S, sfp); if (cr == 0) cr = CH32EOF; else sfp++;
	col++; if ((cr == 10) || (cr == 13)) col = 0;

}
#line 148 "inform7/runtime-module/Chapter 2/Interventions.w"
;
		if (cr == CH32EOF) break;
		if ((cr == ')') && (Str__get_last_char(i7_exp) == '+')) {
			Str__delete_last_character(i7_exp); break; }
		PUT_TO(i7_exp, cr);
	}
	wording W = Feeds__feed_text(i7_exp);
	CSIInline__eval_bracket_plus_to_text(OUT, W);
	DISCARD_TEXT(i7_exp)

}
#line 109 "inform7/runtime-module/Chapter 2/Interventions.w"
;
				continue;
			} else { 
				if (OUT) PUT_TO(OUT, '(');
				goto NewCharacter;
			}
		}
		if (OUT) PUT_TO(OUT, cr);
	} while (cr != CH32EOF);
	DISCARD_TEXT(command)
	DISCARD_TEXT(argument)
	DISCARD_TEXT(heading_name)
	return OUT;
}

#line 13 "inform7/runtime-module/Chapter 2/Shared Variables.w"
void RTSharedVariables__compile_creator_fn(shared_variable_set *set, inter_name *iname) {
	if (set == NULL) internal_error("no shared variable set");

	packaging_state save = Functions__begin(iname);
	inter_symbol *pos_s = LocalVariables__new_other_as_symbol(TL_IS_8433);
	inter_symbol *state_s = LocalVariables__new_other_as_symbol(TL_IS_8434);

	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, state_s);
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			
{
#line 46 "inform7/runtime-module/Chapter 2/Shared Variables.w"
	shared_variable *shv;
	LOOP_OVER_LINKED_LIST(shv, shared_variable, set->variables) {
		nonlocal_variable *q = SharedVariables__get_variable(shv);
		kind *K = NonlocalVariables__kind(q);
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__reference();
			EmitCode__down();
				EmitCode__inv(LOOKUP_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(MSTACK_HL));
					EmitCode__val_symbol(K_value, pos_s);
				EmitCode__up();
			EmitCode__up();
			if (Kinds__Behaviour__uses_block_values(K))
				TheHeap__emit_allocation(TheHeap__make_allocation(K, 1, -1));
			else
				RTVariables__initial_value_as_val(q);
		EmitCode__up();

		EmitCode__inv(POSTINCREMENT_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, pos_s);
		EmitCode__up();
	}

}
#line 29 "inform7/runtime-module/Chapter 2/Shared Variables.w"
;
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			
{
#line 73 "inform7/runtime-module/Chapter 2/Shared Variables.w"
	shared_variable *shv;
	LOOP_OVER_LINKED_LIST(shv, shared_variable, set->variables) {
		nonlocal_variable *q = SharedVariables__get_variable(shv);
		kind *K = NonlocalVariables__kind(q);
		if (Kinds__Behaviour__uses_block_values(K)) {
			EmitCode__call(Hierarchy__find(DESTROYPV_HL));
			EmitCode__down();
				EmitCode__inv(LOOKUP_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(MSTACK_HL));
					EmitCode__val_symbol(K_value, pos_s);
				EmitCode__up();
			EmitCode__up();
		}
		EmitCode__inv(POSTINCREMENT_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, pos_s);
		EmitCode__up();
	}

}
#line 33 "inform7/runtime-module/Chapter 2/Shared Variables.w"
;
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_number((inter_ti) LinkedLists__len(set->variables));
	EmitCode__up();

	Functions__end(save);
}

#line 14 "inform7/runtime-module/Chapter 2/The Heap.w"
int total_heap_allocation = 0;

#line 16 "inform7/runtime-module/Chapter 2/The Heap.w"
void TheHeap__ensure_basic_heap_present(void) {
	total_heap_allocation += 256; 
}

#line 30 "inform7/runtime-module/Chapter 2/The Heap.w"
void TheHeap__compile_configuration(void) {
	int max_heap = 1;
	if (total_heap_allocation < global_compilation_settings.dynamic_memory_allocation)
		total_heap_allocation = global_compilation_settings.dynamic_memory_allocation;
	while (max_heap < total_heap_allocation) max_heap = max_heap*2;
	inter_name *iname = Hierarchy__find(MEMORY_HEAP_SIZE_HL);
	if (TargetVMs__is_16_bit(Task__vm()))
		Emit__numeric_constant(iname, (inter_ti) max_heap);
	else
		Emit__numeric_constant(iname, (inter_ti) (4*max_heap));
	Hierarchy__make_available(iname);
	LOG("Providing for a total heap of %d, given requirement of %d\n",
		max_heap, total_heap_allocation);
}

#line 69 "inform7/runtime-module/Chapter 2/The Heap.w"
heap_allocation TheHeap__make_allocation(kind *K, int multiplier,
	int stack_offset) {
	if (Kinds__Behaviour__uses_block_values(K) == FALSE)
		internal_error("unable to allocate heap storage for this kind of value");

	int estimate = 2 + Kinds__Behaviour__get_short_block_size(K);
	if (Kinds__Behaviour__get_flexible_long_block_size(K) > 0)
		estimate += Kinds__Behaviour__get_flexible_long_block_size(K);
	else
		estimate += Kinds__Behaviour__get_long_block_size(K);

	total_heap_allocation += (estimate + 8)*multiplier;

	heap_allocation ha;
	ha.allocated_kind = K;
	ha.stack_offset = stack_offset;
	return ha;
}

#line 92 "inform7/runtime-module/Chapter 2/The Heap.w"
void TheHeap__emit_allocation(heap_allocation ha) {
	if (ha.stack_offset >= 0) {
		inter_name *iname = Hierarchy__find(CREATEPVONSTACK_HL);
		EmitCode__call(iname);
		EmitCode__down();
		EmitCode__val_number((inter_ti) ha.stack_offset);
		RTKindIDs__emit_strong_ID_as_val(ha.allocated_kind);
		EmitCode__up();
	} else {
		inter_name *iname = Hierarchy__find(CREATEPV_HL);
		EmitCode__call(iname);
		EmitCode__down();
		RTKindIDs__emit_strong_ID_as_val(ha.allocated_kind);
		EmitCode__up();
	}
}

#line 124 "inform7/runtime-module/Chapter 2/The Heap.w"
void TheHeap__emit_block_value_header(kind *K, int individual, int size) {
	if (individual == FALSE) EmitArrays__numeric_entry(0);
	int n = 0, c = 1, w = 4;
	if (TargetVMs__is_16_bit(Task__vm())) w = 2;
	while (c < (size + 3)*w) { n++; c = c*2; }
	int flags = BLK_FLAG_RESIDENT + BLK_FLAG_WORD;
	if (Kinds__get_construct(K) == CON_list_of) flags += BLK_FLAG_TRUNCMULT;
	if (Kinds__get_construct(K) == CON_relation) flags += BLK_FLAG_MULTIPLE;
	if (TargetVMs__is_16_bit(Task__vm()))
		EmitArrays__numeric_entry((inter_ti) (0x100*n + flags));
	else
		EmitArrays__numeric_entry((inter_ti) (0x1000000*n + 0x10000*flags));
	EmitArrays__iname_entry(RTKindIDs__weak_iname(K));

	EmitArrays__iname_entry(Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
}

#line 148 "inform7/runtime-module/Chapter 2/The Heap.w"
void TheHeap__emit_short_block_only_value_header(kind *K) {
	inter_ti flags = BLK_BVBITMAP_CONSTANT + BLK_BVBITMAP_SBONLY;
	EmitArrays__numeric_entry(flags);
	EmitArrays__iname_entry(RTKindIDs__weak_iname(K));
}

#line 17 "inform7/runtime-module/Chapter 2/Default Values.w"
int DefaultValues__array_entry(kind *K, wording W, char *storage_name) {
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	int rv = DefaultValues__to_holster(&VH, K, W, storage_name, FALSE);
	inter_pair val = Holsters__unholster_to_pair(&VH);
	EmitArrays__generic_entry(val);
	return rv;
}
int DefaultValues__val(kind *K, wording W, char *storage_name) {
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	int rv = DefaultValues__to_holster(&VH, K, W, storage_name, FALSE);
	Holsters__unholster_to_code_val(Emit__tree(), &VH);
	return rv;
}
int DefaultValues__val_allowing_nothing(kind *K, wording W, char *storage_name) {
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	int rv = DefaultValues__to_holster(&VH, K, W, storage_name, TRUE);
	Holsters__unholster_to_code_val(Emit__tree(), &VH);
	return rv;
}
int DefaultValues__to_holster(value_holster *VH, kind *K,
	wording W, char *storage_name, int allow_nothing_object_as_default) {
	if (Kinds__eq(K, K_value))
		
{
#line 103 "inform7/runtime-module/Chapter 2/Default Values.w"
	Problems__quote_wording_as_source(1, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
	Problems__issue_problem_segment(
		"I am unable to start %1 off with any value, because the instructions do not tell "
		"me what kind of value it should be (a number, a time, some text perhaps?).");
	Problems__issue_problem_end();
	return NOT_APPLICABLE;

}
#line 39 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	if (Kinds__Behaviour__definite(K) == FALSE)
		
{
#line 82 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Wordings__nonempty(W)) {
		Problems__quote_wording_as_source(1, W);
		Problems__quote_kind(2, K);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
		Problems__issue_problem_segment(
			"I am unable to create %1 with the kind of value '%2', because this is a kind "
			"of value which is not allowed as something to be stored in properties, "
			"variables and the like.");
		Problems__issue_problem_end();
	} else {
		Problems__quote_kind(1, K);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
		Problems__issue_problem_segment(
			"I am unable to create a value of the kind '%1' because this is a kind of value "
			"which is not allowed as something to be stored in properties, variables and the "
			"like.");
		Problems__issue_problem_end();
	}
	return NOT_APPLICABLE;

}
#line 41 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	inter_pair def_val = DefaultValues__to_value_pair(K);
	if (InterValuePairs__is_undef(def_val) == FALSE) {
		if (Holsters__value_pair_allowed(VH)) {
			Holsters__holster_pair(VH, def_val);
			return TRUE;
		}
		internal_error("thwarted on gdv inter");
	}
	if (Kinds__Behaviour__is_subkind_of_object(K))
		
{
#line 56 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (allow_nothing_object_as_default) {
		Holsters__holster_pair(VH, DefaultValues__to_value_pair(K_object));
		return TRUE;
	} else if (Wordings__nonempty(W)) {
		Problems__quote_wording_as_source(1, W);
		Problems__quote_kind(2, K);
		Problems__quote_text(3, storage_name);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_EmptyKind2));
		Problems__issue_problem_segment(
			"I am unable to put any value into the %3 %1, which needs to be %2, because the "
			"world does not contain %2.");
		Problems__issue_problem_end();
	} else {
		Problems__quote_kind(2, K);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_EmptyKind));
		Problems__issue_problem_segment(
			"I am unable to find %2 to use here, because the world does not contain %2.");
		Problems__issue_problem_end();
	}
	return NOT_APPLICABLE;

}
#line 51 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	return FALSE;
}

#line 123 "inform7/runtime-module/Chapter 2/Default Values.w"
inter_pair DefaultValues__to_value_pair(kind *K) {
	if (K == NULL) return InterValuePairs__undef();
	
{
#line 158 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Kinds__get_construct(K) == CON_relation)
		return Emit__to_value_pair(RelationLiterals__default(K));
	if (Kinds__get_construct(K) == CON_list_of) {
		runtime_kind_structure *rks = RTKindIDs__get_rks(K);
		inter_name *dv = RTKindIDs__default_value_from_rks(rks);
		if (rks->default_created == FALSE) {
			rks->default_created = TRUE;
			ListLiterals__default_large_block(dv, K);
		}
		return Emit__to_value_pair(ListLiterals__small_block(dv));
	}
	if (Kinds__get_construct(K) == CON_phrase) {
		runtime_kind_structure *rks = RTKindIDs__get_rks(K);
		inter_name *dv = RTKindIDs__default_value_from_rks(rks);
		if (rks->default_created == FALSE) {
			rks->default_created = TRUE;
			Closures__compile_default_closure(dv, K);
		}
		return Emit__to_value_pair(dv);
	}

}
#line 125 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	
{
#line 183 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Kinds__eq(K, K_stored_action))
		return Emit__to_value_pair(StoredActionLiterals__default());
	if (Kinds__eq(K, K_version_number))
		return Emit__to_value_pair(VersionNumberLiterals__default());
	if (Kinds__eq(K, K_text))
		return Emit__to_value_pair(TextLiterals__default_text());

}
#line 126 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	
{
#line 194 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Kinds__eq(K, K_object))
		return InterValuePairs__number(0);

}
#line 127 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	
{
#line 210 "inform7/runtime-module/Chapter 2/Default Values.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K) {
		inter_name *N = RTInstances__value_iname(I);
		return Emit__to_value_pair(N);
	}
	if (Kinds__Behaviour__is_an_enumeration(K))
		return InterValuePairs__undef();

}
#line 128 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	
{
#line 227 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Kinds__Behaviour__is_subkind_of_object(K)) {
		if (Task__wraps_existing_storyfile())
			return InterValuePairs__number(0);
		return InterValuePairs__undef();
	}

}
#line 129 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	
{
#line 237 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Kinds__eq(K, K_rulebook_outcome))
		return Emit__to_value_pair(RTRulebooks__default_outcome_iname());

}
#line 130 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	
{
#line 244 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Kinds__eq(K, K_action_name)) {
		inter_name *wait = RTActions__double_sharp(ActionsPlugin__default_action_name());
		return Emit__to_value_pair(wait);
	}

}
#line 131 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	text_stream *textual_description = K->construct->default_value;
	
{
#line 255 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Kinds__Behaviour__uses_block_values(K)) {
		inter_name *small_block = Enclosures__new_small_block_for_constant();
		packaging_state save = EmitArrays__begin_unchecked(small_block);
		int extent = Kinds__Behaviour__get_short_block_size(K);
		int long_extent = Kinds__Behaviour__get_long_block_size(K);
		if (long_extent == 0)
			TheHeap__emit_short_block_only_value_header(K);
		else
			TheHeap__emit_block_value_header(K, FALSE, extent);
		if (Str__len(textual_description) == 0) {
			for (int i=0; i<extent; i++)
				EmitArrays__numeric_entry(0);
		} else {
			int err = FALSE, count = 0;
			TEMPORARY_TEXT(term)
			for (int i=0, state=1; i<Str__len(textual_description); i++) {
				inchar32_t c = Str__get_at(textual_description, i);
				switch (state) {
					case 1: 
						if (c == ' ') break;
						if (c == ',') { err = TRUE; break; }
						PUT_TO(term, c); state = 2;
						break;
					case 2: 
						if (c == ' ') { 
{
#line 311 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Str__len(term) > 0) {
		inter_pair val = DefaultValues__from_Neptune_term(term, K);
		if (InterValuePairs__is_undef(val)) {
			err = TRUE;
			EmitArrays__numeric_entry(0);
		} else {
			EmitArrays__generic_entry(val);
		}
		Str__clear(term);
		count++;
	}

}
#line 279 "inform7/runtime-module/Chapter 2/Default Values.w"
; state = 3; break; }
						if (c == ',') { 
{
#line 311 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Str__len(term) > 0) {
		inter_pair val = DefaultValues__from_Neptune_term(term, K);
		if (InterValuePairs__is_undef(val)) {
			err = TRUE;
			EmitArrays__numeric_entry(0);
		} else {
			EmitArrays__generic_entry(val);
		}
		Str__clear(term);
		count++;
	}

}
#line 280 "inform7/runtime-module/Chapter 2/Default Values.w"
; state = 1; break; }
						PUT_TO(term, c);
						break;
					case 3: 
						if (c == ' ') break;
						if (c == ',') { state = 1; break; }
						err = TRUE; PUT_TO(term, c); state = 2;
						break;
				}
			}
			
{
#line 311 "inform7/runtime-module/Chapter 2/Default Values.w"
	if (Str__len(term) > 0) {
		inter_pair val = DefaultValues__from_Neptune_term(term, K);
		if (InterValuePairs__is_undef(val)) {
			err = TRUE;
			EmitArrays__numeric_entry(0);
		} else {
			EmitArrays__generic_entry(val);
		}
		Str__clear(term);
		count++;
	}

}
#line 290 "inform7/runtime-module/Chapter 2/Default Values.w"
;
			DISCARD_TEXT(term)
			if (count != extent) err = TRUE;
			if (err) {
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
				Problems__quote_kind(1, K);
				Problems__quote_stream(2, textual_description);
				Problems__quote_number(3, &extent);
				Problems__issue_problem_segment(
					"I am unable to create default values for the kind %1, because the "
					"the default value given in its Neptune definition, '%2', is not a "
					"comma-separated list of the right number of values for its short "
					"block extent (i.e., %3), with all of those being numbers or symbol names.");
				Problems__issue_problem_end();
			}
		}
		EmitArrays__end(save);
		return Emit__to_value_pair(small_block);
	}

}
#line 133 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	if (Str__len(textual_description) > 0) {
		
{
#line 327 "inform7/runtime-module/Chapter 2/Default Values.w"
	return DefaultValues__from_Neptune_term(textual_description, K);

}
#line 135 "inform7/runtime-module/Chapter 2/Default Values.w"
;
	}
	return InterValuePairs__undef();
}

#line 339 "inform7/runtime-module/Chapter 2/Default Values.w"
inter_pair DefaultValues__from_Neptune_term(text_stream *textual_description, kind *K) {
	inter_pair val = InterValuePairs__number_from_I6_notation(textual_description, NULL);
	if (InterValuePairs__is_undef(val) == FALSE) return val;

	if (Str__eq(textual_description, TL_IS_8435)) return InterValuePairs__number(1);
	if (Str__eq(textual_description, TL_IS_8436)) return InterValuePairs__number(0);

	int hl = Hierarchy__kind_default(Kinds__get_construct(K), textual_description);
	return Emit__to_value_pair(Hierarchy__find(hl));
}

#line 29 "inform7/runtime-module/Chapter 2/Equality Schemas.w"
text_stream *EqualitySchemas__interpret_equality(kind *left, kind *right) {
	LOGIF(KIND_CHECKING, "Interpreting equality test of kinds %u, %u\n", left, right);

	if ((Kinds__eq(left, K_truth_state)) || (Kinds__eq(right, K_truth_state)))
		return TL_IS_8437;

	kind_constructor *L = NULL, *R = NULL;
	if ((left) && (right)) { L = left->construct; R = right->construct; }

	kind_constructor_comparison_schema *dtcs;
	for (dtcs = L->first_comparison_schema; dtcs; dtcs = dtcs->next_comparison_schema) {
		if (Str__len(dtcs->comparator_unparsed) > 0) {
			dtcs->comparator = KindConstructors__parse(dtcs->comparator_unparsed);
			Str__clear(dtcs->comparator_unparsed);
		}
		if (R == dtcs->comparator) return dtcs->comparison_schema;
	}

	if (KindConstructors__uses_block_values(L)) {
		if (KindConstructors__allow_word_as_pointer(L, R)) {
			local_block_value *pall =
				Frames__allocate_local_block_value(Kinds__base_construction(L));
			text_stream *promotion = Str__new();
			WRITE_TO(promotion, "*=-ComparePV(*1, CastPV(%S, *#2, *2))==0",
				pall->to_refer->prototype);
			return promotion;
		}
	}

	text_stream *cr = Kinds__Behaviour__get_comparison_routine(left);
	if ((Str__len(cr) == 0) ||
		(Str__eq_wide_string(cr, U"signed")) ||
		(Str__eq_wide_string(cr, U"UnsignedCompare"))) return TL_IS_8438;
	return TL_IS_8439;
}

#line 11 "inform7/runtime-module/Chapter 2/Instance Counting.w"
void InstanceCounting__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_SUBJECT_NOTIFY_PLUG, InstanceCounting__counting_new_subject_notify);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, InstanceCounting__counting_complete_model);
	PluginCalls__plug(PRODUCTION_LINE_PLUG, InstanceCounting__production_line);
#pragma clang diagnostic pop
}

#line 20 "inform7/runtime-module/Chapter 2/Instance Counting.w"
int InstanceCounting__production_line(int stage, int debugging, stopwatch_timer *sequence_timer) {
	if (stage == INTER1_CSEQ) {
		BENCH(InstanceCounting__define_IK_sequence_start_constants);
	}
	return FALSE;
}

#line 40 "inform7/runtime-module/Chapter 2/Instance Counting.w"
int InstanceCounting__counting_new_subject_notify(inference_subject *subj) {
	ATTACH_FEATURE_DATA_TO_SUBJECT(counting, subj, InstanceCounting__new_data(subj));
	return FALSE;
}

#line 45 "inform7/runtime-module/Chapter 2/Instance Counting.w"
counting_data *InstanceCounting__new_data(inference_subject *subj) {
	counting_data *cd = CREATE(counting_data);
	cd->IK_count_prop = NULL;
	cd->next_in_IK_sequence_prop = NULL;
	cd->has_instances = FALSE;
	return cd;
}

#line 54 "inform7/runtime-module/Chapter 2/Instance Counting.w"
inter_name *InstanceCounting__IK_count_property(kind *K) {
	if (Kinds__Behaviour__is_subkind_of_object(K)) {
		inference_subject *subj = KindSubjects__from_kind(K);
		property *P = COUNTING_DATA(subj)->IK_count_prop;
		if (P) return RTProperties__iname(P);
	}
	return NULL;
}

#line 77 "inform7/runtime-module/Chapter 2/Instance Counting.w"
int *kind_instance_counts = NULL;
int max_kind_instance_count = 0;

#line 80 "inform7/runtime-module/Chapter 2/Instance Counting.w"
void InstanceCounting__calculate_IK_counts(void) {
	
{
#line 86 "inform7/runtime-module/Chapter 2/Instance Counting.w"
	max_kind_instance_count = NUMBER_CREATED(inference_subject);
	kind_instance_counts =
		Memory__calloc(max_kind_instance_count*max_kind_instance_count, sizeof(int),
			INSTANCE_COUNTING_MREASON);

}
#line 81 "inform7/runtime-module/Chapter 2/Instance Counting.w"
;
	
{
#line 95 "inform7/runtime-module/Chapter 2/Instance Counting.w"
	instance *I;
	kind *K;
	LOOP_OVER_BASE_KINDS(K)
		if (Kinds__Behaviour__is_subkind_of_object(K))
			LOOP_OVER_INSTANCES(I, K_object)
				INSTANCE_COUNT(I, K) = -1;

	LOOP_OVER_BASE_KINDS(K)
		if (Kinds__Behaviour__is_subkind_of_object(K)) {
			int ix_count = 0;
			LOOP_OVER_INSTANCES(I, K)
				INSTANCE_COUNT(I, K) = ix_count++;
		}

}
#line 82 "inform7/runtime-module/Chapter 2/Instance Counting.w"
;
}

#line 114 "inform7/runtime-module/Chapter 2/Instance Counting.w"
int InstanceCounting__IK_count(instance *I, kind *K) {
	if (kind_instance_counts == NULL) internal_error("instance counts not available");
	if (K == NULL) internal_error("instance counts available only for objects");
	return INSTANCE_COUNT(I, K);
}

#line 141 "inform7/runtime-module/Chapter 2/Instance Counting.w"
instance *InstanceCounting__next_in_IK_sequence(instance *I, kind *k) {
	if (k == NULL) return NULL;
	int resuming = TRUE;
	if (I == NULL) { I = FIRST_IN_INSTANCE_ORDERING; resuming = FALSE; }
	while (I) {
		if (resuming) I = NEXT_IN_INSTANCE_ORDERING(I);
		resuming = TRUE;
		if (I == NULL) break;
		if (InferenceSubjects__aliased_but_diverted(Instances__as_subject(I)))
			continue; 
		if (Instances__of_kind(I, k)) return I;
	}
	return NULL;
}

#line 167 "inform7/runtime-module/Chapter 2/Instance Counting.w"
void InstanceCounting__define_IK_sequence_start_constants(void) {
	kind *K;
	LOOP_OVER_BASE_KINDS(K)
		if (Kinds__Behaviour__is_subkind_of_object(K)) {
			inter_name *iname = RTKindConstructors__first_instance_iname(K);
			instance *next = InstanceCounting__next_in_IK_sequence(NULL, K);
			if (next) {
				Emit__iname_constant(iname, K_object, RTInstances__value_iname(next));
			} else {
				Emit__iname_constant(iname, K_object, NULL);
			}
		}
}

#line 190 "inform7/runtime-module/Chapter 2/Instance Counting.w"
int InstanceCounting__KD_count(kind *K) {
	int c = 0;
	if (K == NULL) return 0;
	kind *IK;
	LOOP_OVER_BASE_KINDS(IK)
		if (Kinds__Behaviour__is_subkind_of_object(IK)) {
			c++;
			if (Kinds__eq(IK, K)) return c;
		}
	return 0;
}

#line 211 "inform7/runtime-module/Chapter 2/Instance Counting.w"
int InstanceCounting__counting_complete_model(int stage) {
	if (stage == WORLD_STAGE_I) {
		
{
#line 233 "inform7/runtime-module/Chapter 2/Instance Counting.w"
	property *P_vector = ValueProperties__new_nameless(TL_IS_8441, K_number);
	parse_node *zero = Rvalues__from_int(0, EMPTY_WORDING);
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		ValueProperties__assert(P_vector,
			Instances__as_subject(I), zero, CERTAIN_CE);

}
#line 213 "inform7/runtime-module/Chapter 2/Instance Counting.w"
;
	}
	if (stage == WORLD_STAGE_V) {
		property *P_KD_Count = ValueProperties__new_nameless(TL_IS_8440, K_number);
		
{
#line 248 "inform7/runtime-module/Chapter 2/Instance Counting.w"
	kind *K;
	LOOP_OVER_BASE_KINDS(K)
		if (Kinds__Behaviour__is_subkind_of_object(K)) {
			inference_subject *subj = KindSubjects__from_kind(K);
			inter_name *count_iname = RTKindConstructors__base_IK_iname(K);

			COUNTING_DATA(subj)->IK_count_prop =
				ValueProperties__new_nameless_using(K_number,
					RTKindConstructors__kind_package(K), count_iname);

			inter_name *next_iname = RTKindConstructors__next_instance_iname(K);
			COUNTING_DATA(subj)->next_in_IK_sequence_prop =
				ValueProperties__new_nameless_using(K_object,
					RTKindConstructors__kind_package(K), next_iname);
		}

}
#line 217 "inform7/runtime-module/Chapter 2/Instance Counting.w"
;
		InstanceCounting__calculate_IK_counts();
		instance *I;
		LOOP_OVER_INSTANCES(I, K_object) {
			
{
#line 269 "inform7/runtime-module/Chapter 2/Instance Counting.w"
	int ic = InstanceCounting__KD_count(Instances__to_kind(I));
	parse_node *the_count = Rvalues__from_int(ic, EMPTY_WORDING);
	ValueProperties__assert(
		P_KD_Count, Instances__as_subject(I), the_count, CERTAIN_CE);

}
#line 221 "inform7/runtime-module/Chapter 2/Instance Counting.w"
;
			
{
#line 275 "inform7/runtime-module/Chapter 2/Instance Counting.w"
	inference_subject *infs;
	for (infs = KindSubjects__from_kind(Instances__to_kind(I));
		infs; infs = InferenceSubjects__narrowest_broader_subject(infs)) {
		kind *K = KindSubjects__to_kind(infs);
		if (Kinds__Behaviour__is_subkind_of_object(K)) {
			inference_subject *subj = KindSubjects__from_kind(K);
			COUNTING_DATA(subj)->has_instances = TRUE;
			
{
#line 295 "inform7/runtime-module/Chapter 2/Instance Counting.w"
	int ic = INSTANCE_COUNT(I, K);
	parse_node *the_count = Rvalues__from_int(ic, EMPTY_WORDING);
	ValueProperties__assert(
		COUNTING_DATA(subj)->IK_count_prop,
		Instances__as_subject(I), the_count, CERTAIN_CE);

}
#line 282 "inform7/runtime-module/Chapter 2/Instance Counting.w"
;
			
{
#line 305 "inform7/runtime-module/Chapter 2/Instance Counting.w"
	instance *next = InstanceCounting__next_in_IK_sequence(I, K);
	parse_node *val = (next)?
		Rvalues__from_instance(next):
		Rvalues__new_nothing_object_constant();
	ValueProperties__assert(
		COUNTING_DATA(subj)->next_in_IK_sequence_prop,
		Instances__as_subject(I), val, CERTAIN_CE);

}
#line 283 "inform7/runtime-module/Chapter 2/Instance Counting.w"
;
		}
	}

}
#line 222 "inform7/runtime-module/Chapter 2/Instance Counting.w"
;
		}
	}
	return FALSE;
}

#line 324 "inform7/runtime-module/Chapter 2/Instance Counting.w"
int InstanceCounting__optimise_loop(i6_schema *sch, kind *K) {
	if (FEATURE_INACTIVE(counting)) return FALSE;
	inference_subject *subj = KindSubjects__from_kind(K);
	if (COUNTING_DATA(subj)->has_instances == FALSE) {
		Calculus__Schemas__modify(sch,
			"for (*1=nothing: false: )");
	} else {
		inter_name *first_iname = RTKindConstructors__first_instance_iname(K);
		inter_name *next_iname = RTKindConstructors__next_instance_iname(K);
		Calculus__Schemas__modify(sch, "for (*1=%n: *1: *1=*1.%n)", first_iname, next_iname);
	}
	return TRUE;
}

#line 10 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
int RTKindDeclarations__base_represented_in_Inter(kind *K) {
	if ((Kinds__Behaviour__is_kind_of_kind(K) == FALSE) &&
		(Kinds__is_proper_constructor(K) == FALSE) &&
		(K != K_void) &&
		(K != K_unknown) &&
		(K != K_nil)) return TRUE;
	return FALSE;
}

#line 45 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
int no_kinds_of_object = 1;
noun *RTKindDeclarations__register(kind *K, kind *super, wording W, general_pointer data) {
	noun *nt = Nouns__new_common_noun(W, NEUTER_GENDER,
		ADD_TO_LEXICON_NTOPT + WITH_PLURAL_FORMS_NTOPT,
		KIND_SLOW_MC, data, Task__language_of_syntax());
	NameResolution__initialise(nt);
 	if (Kinds__Behaviour__is_object(super))
 		Kinds__Behaviour__set_range_number(K, no_kinds_of_object++);
 	return nt;
}

#line 68 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
inter_name *RTKindDeclarations__iname(kind *K) {
	if (RTKindDeclarations__base_represented_in_Inter(K)) {
		noun *nt = Kinds__Behaviour__get_noun(K);
		if ((nt) && (NounIdentifiers__iname_set(nt) == FALSE))
			NounIdentifiers__set_iname(nt, RTKindDeclarations__create_iname(K));
		return NounIdentifiers__iname(nt);
	}
	if (Kinds__is_proper_constructor(K) == FALSE) internal_error("bad kind");

	cached_kind_declaration *dec;
	LOOP_OVER(dec, cached_kind_declaration)
		if (Kinds__eq(K, dec->noted_kind))
			return dec->noted_iname;

	dec = CREATE(cached_kind_declaration);
	dec->noted_kind = K;
	dec->noted_iname = RTKindDeclarations__create_iname(K);
	RTKindDeclarations__declare_constructed_kind(dec);
	return dec->noted_iname;
}

#line 101 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
inter_name *RTKindDeclarations__create_iname(kind *K) {
	package_request *R = RTKindConstructors__package(K->construct);
	TEMPORARY_TEXT(KT)
	Kinds__Textual__write(KT, K);
	wording W = Feeds__feed_text(KT);
	DISCARD_TEXT(KT)
	int v = -2;
	if (Kinds__Behaviour__is_subkind_of_object(K)) {
		int tcn = RTKindConstructors__traditional_class_number(K);
		if (tcn >= 0) v = tcn;
	}
	inter_name *iname = Hierarchy__make_iname_with_memo_and_value(KIND_CLASS_HL, R, W, v);
	if (Kinds__is_proper_constructor(K) == FALSE) Hierarchy__make_available(iname);
	return iname;
}

#line 121 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
void RTKindDeclarations__declare_base_kinds(void) {
	kind *K; inter_ti c = 0;
	LOOP_OVER_BASE_KINDS(K)
		if (RTKindDeclarations__base_represented_in_Inter(K)) {
			RTKindDeclarations__declare_base_kind(K);
			inter_name *iname = RTKindDeclarations__iname(K);
			package_request *req = InterNames__location(iname);
			Hierarchy__apply_metadata_from_number(req, KIND_SOURCE_ORDER_MD_HL, c++);
		}
}

#line 137 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
void RTKindDeclarations__declare_base_kind(kind *K) {
	if (K == NULL) internal_error("tried to emit null kind");
	if (InterNames__is_defined(RTKindDeclarations__iname(K))) return;
	inter_ti dt = INT32_ITCONC;
	if (K == K_object) dt = ENUM_ITCONC;
	if (Kinds__Behaviour__is_an_enumeration(K)) dt = ENUM_ITCONC;
	if (K == K_truth_state) dt = INT2_ITCONC;
	if (K == K_text) dt = TEXT_ITCONC;
	if (K == K_table) dt = TABLE_ITCONC;
	kind *S = Latticework__super(K);
	if ((S) && (Kinds__conforms_to(S, K_object) == FALSE)) S = NULL;
	if (S) {
		RTKindDeclarations__declare_base_kind(S);
		dt = ENUM_ITCONC;
	}
	Emit__kind(RTKindDeclarations__iname(K), S?RTKindDeclarations__iname(S):NULL,
		dt, 0, NULL);

	if (RTKindDeclarations__base_represented_in_Inter(K)) {
		text_stream *trans = NULL;
		if (K == K_object) trans = TL_IS_8442;
		if (Str__len(trans) > 0) {
			inter_name *iname = RTKindDeclarations__iname(K);
			InterNames__set_translation(iname, trans);
			InterNames__clear_flag(iname, MAKE_NAME_UNIQUE_ISYMF);
			Hierarchy__make_available(iname);
		}
	}
}

#line 170 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
void RTKindDeclarations__declare_constructed_kind(cached_kind_declaration *dec) {
	kind *K = dec->noted_kind;
	int arity = 0;
	kind *operands[MAX_KIND_ARITY];
	inter_ti icon = 0;
	kind_constructor *kc = Kinds__get_construct(K);
	if (kc == CON_description)       
{
#line 220 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 1;
	operands[0] = Kinds__unary_construction_material(K);
	icon = DESCRIPTION_ITCONC;

}
#line 176 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if (kc == CON_list_of)      
{
#line 215 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 1;
	operands[0] = Kinds__unary_construction_material(K);
	icon = LIST_ITCONC;

}
#line 177 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if (kc == CON_phrase)       
{
#line 240 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	icon = FUNCTION_ITCONC;
	kind *X = NULL, *result = NULL;
	Kinds__binary_construction_material(K, &X, &result);
	while (Kinds__get_construct(X) == CON_TUPLE_ENTRY) {
		kind *A = NULL;
		Kinds__binary_construction_material(X, &A, &X);
		operands[arity++] = A;
	}
	if (arity == 0) {
		operands[arity++] = NULL; 
	}
	operands[arity++] = result;

}
#line 178 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if (kc == CON_rule)         
{
#line 254 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 2;
	Kinds__binary_construction_material(K, &operands[0], &operands[1]);
	icon = RULE_ITCONC;

}
#line 179 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if (kc == CON_rulebook)     
{
#line 259 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 1;
	kind *X = NULL, *Y = NULL;
	Kinds__binary_construction_material(K, &X, &Y);
	operands[0] = Kinds__binary_con(CON_phrase, X, Y);
	icon = RULEBOOK_ITCONC;

}
#line 180 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if (kc == CON_table_column) 
{
#line 225 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 1;
	operands[0] = Kinds__unary_construction_material(K);
	icon = COLUMN_ITCONC;

}
#line 181 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if (kc == CON_relation)     
{
#line 230 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 2;
	Kinds__binary_construction_material(K, &operands[0], &operands[1]);
	icon = RELATION_ITCONC;

}
#line 182 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if (kc == CON_activity)     
{
#line 235 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 1;
	operands[0] = Kinds__unary_construction_material(K);
	icon = ACTIVITY_ITCONC;

}
#line 183 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if ((KindConstructors__arity(kc) == 1)
			 && (KindConstructors__variance(kc, 0) == COVARIANT))
                                     
{
#line 266 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 1;
	operands[0] = Kinds__unary_construction_material(K);
	icon = UNARY_COV_ITCONC;

}
#line 186 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if ((KindConstructors__arity(kc) == 1)
			 && (KindConstructors__variance(kc, 0) == CONTRAVARIANT))
                                     
{
#line 271 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 1;
	operands[0] = Kinds__unary_construction_material(K);
	icon = UNARY_CON_ITCONC;

}
#line 189 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if ((KindConstructors__arity(kc) == 2)
			 && (KindConstructors__variance(kc, 0) == COVARIANT)
			 && (KindConstructors__variance(kc, 1) == COVARIANT))
                                     
{
#line 276 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 2;
	Kinds__binary_construction_material(K, &operands[0], &operands[1]);
	icon = BINARY_COV_COV_ITCONC;

}
#line 193 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if ((KindConstructors__arity(kc) == 2)
			 && (KindConstructors__variance(kc, 0) == COVARIANT)
			 && (KindConstructors__variance(kc, 1) == CONTRAVARIANT))
                                     
{
#line 281 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 2;
	Kinds__binary_construction_material(K, &operands[0], &operands[1]);
	icon = BINARY_COV_CON_ITCONC;

}
#line 197 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if ((KindConstructors__arity(kc) == 2)
			 && (KindConstructors__variance(kc, 0) == CONTRAVARIANT)
			 && (KindConstructors__variance(kc, 1) == COVARIANT))
                                     
{
#line 286 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 2;
	Kinds__binary_construction_material(K, &operands[0], &operands[1]);
	icon = BINARY_CON_COV_ITCONC;

}
#line 201 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else if ((KindConstructors__arity(kc) == 2)
			 && (KindConstructors__variance(kc, 0) == CONTRAVARIANT)
			 && (KindConstructors__variance(kc, 1) == CONTRAVARIANT))
                                     
{
#line 291 "inform7/runtime-module/Chapter 2/Kind Declarations.w"
	arity = 2;
	Kinds__binary_construction_material(K, &operands[0], &operands[1]);
	icon = BINARY_CON_CON_ITCONC;

}
#line 205 "inform7/runtime-module/Chapter 2/Kind Declarations.w"

	else {
		LOG("Unfortunate kind is: %u\n", K);
		internal_error("unable to represent kind in inter");
	}
	if (icon == 0) internal_error("icon unset");
	Emit__kind(dec->noted_iname, NULL, icon, arity, operands);
}

#line 10 "inform7/runtime-module/Chapter 2/Showme Command.w"
int SHOWME_is_active = FALSE;
void RTShowmeCommand__start(void) {
	SHOWME_is_active = TRUE;
}

#line 15 "inform7/runtime-module/Chapter 2/Showme Command.w"
int RTShowmeCommand__needed_for_kind(kind *K) {
	if (SHOWME_is_active == FALSE) return FALSE;
	inference_subject *subj = KindSubjects__from_kind(K);
	property *prn;
	LOOP_OVER(prn, property)
		if (RTShowmeCommand__is_property_worth_SHOWME(subj, prn, NULL, NULL))
			return TRUE;
	return FALSE;
}

#line 25 "inform7/runtime-module/Chapter 2/Showme Command.w"
int RTShowmeCommand__needed_for_instance(instance *I) {
	if (SHOWME_is_active == FALSE) return FALSE;
	inference_subject *subj = Instances__as_subject(I);
	property *prn;
	LOOP_OVER(prn, property)
		if (RTShowmeCommand__is_property_worth_SHOWME(subj, prn, NULL, NULL))
			return TRUE;
	return FALSE;
}

#line 50 "inform7/runtime-module/Chapter 2/Showme Command.w"
void RTShowmeCommand__compile_kind_showme_fn(inter_name *iname, kind *K) {
	packaging_state save = Functions__begin(iname);
	inter_symbol *which_s = LocalVariables__new_other_as_symbol(TL_IS_8443);
	inter_symbol *na_s = LocalVariables__new_other_as_symbol(TL_IS_8444);
	inter_symbol *t_0_s = LocalVariables__new_other_as_symbol(TL_IS_8445);
	EmitCode__inv(IFDEBUG_BIP);
	EmitCode__down();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IFELSE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, which_s);
				EmitCode__code();
				EmitCode__down();
					RTShowmeCommand__compile_SHOWME_type_subj(TRUE,
						KindSubjects__from_kind(K), t_0_s, na_s);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					RTShowmeCommand__compile_SHOWME_type_subj(FALSE,
						KindSubjects__from_kind(K), t_0_s, na_s);
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, na_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	Functions__end(save);
}

#line 85 "inform7/runtime-module/Chapter 2/Showme Command.w"
void RTShowmeCommand__compile_instance_showme_fn(inter_name *iname, instance *I) {
	inference_subject *subj = Instances__as_subject(I);
	packaging_state save = Functions__begin(iname);
	inter_symbol *which_s = LocalVariables__new_other_as_symbol(TL_IS_8446);
	inter_symbol *na_s = LocalVariables__new_other_as_symbol(TL_IS_8447);
	inter_symbol *t_0_s = LocalVariables__new_other_as_symbol(TL_IS_8448);
	EmitCode__inv(IFDEBUG_BIP);
	EmitCode__down();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IFELSE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, which_s);
				EmitCode__code();
				EmitCode__down();
					RTShowmeCommand__compile_SHOWME_type_subj(TRUE, subj, t_0_s, na_s);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					RTShowmeCommand__compile_SHOWME_type_subj(FALSE, subj, t_0_s, na_s);
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, na_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	Functions__end(save);
}

#line 123 "inform7/runtime-module/Chapter 2/Showme Command.w"
void RTShowmeCommand__compile_SHOWME_type_subj(int val, inference_subject *subj,
	inter_symbol *t_0_s, inter_symbol *na_s) {
	
{
#line 141 "inform7/runtime-module/Chapter 2/Showme Command.w"
	int todo = FALSE;
	property *prn;
	LOOP_OVER(prn, property)
		if (Properties__is_value_property(prn) == val)
			if (RTShowmeCommand__is_property_worth_SHOWME(subj, prn, t_0_s, na_s))
				todo = TRUE;
	if (todo == FALSE) return;

}
#line 125 "inform7/runtime-module/Chapter 2/Showme Command.w"
;

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		InferenceSubjects__emit_element_of_condition(subj, t_0_s);
		EmitCode__code();
		EmitCode__down();
			
{
#line 163 "inform7/runtime-module/Chapter 2/Showme Command.w"
	text_stream *divider = TL_IS_8449;
	if (val) divider = TL_IS_8450;
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, na_s);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, na_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(PRINT_BIP);
			EmitCode__down();
				EmitCode__val_text(divider);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 132 "inform7/runtime-module/Chapter 2/Showme Command.w"
;
			
{
#line 187 "inform7/runtime-module/Chapter 2/Showme Command.w"
	property *prn;
	LOOP_OVER(prn, property)
		if (Properties__is_value_property(prn) == val)
			RTShowmeCommand__compile_property_SHOWME(subj, prn, t_0_s, na_s);

}
#line 133 "inform7/runtime-module/Chapter 2/Showme Command.w"
;
		EmitCode__up();
	EmitCode__up();
}

#line 195 "inform7/runtime-module/Chapter 2/Showme Command.w"
int RTShowmeCommand__is_property_worth_SHOWME(inference_subject *subj, property *prn,
	inter_symbol *t_0_s, inter_symbol *na_s) {
	return RTShowmeCommand__SHOWME_primitive(subj, prn, FALSE, t_0_s, na_s);
}

#line 200 "inform7/runtime-module/Chapter 2/Showme Command.w"
void RTShowmeCommand__compile_property_SHOWME(inference_subject *subj, property *prn,
	inter_symbol *t_0_s, inter_symbol *na_s) {
	RTShowmeCommand__SHOWME_primitive(subj, prn, TRUE, t_0_s, na_s);
}

#line 208 "inform7/runtime-module/Chapter 2/Showme Command.w"
int RTShowmeCommand__SHOWME_primitive(inference_subject *subj, property *prn, int comp,
	inter_symbol *t_0_s, inter_symbol *na_s) {
	if (RTProperties__is_shown_in_index(prn) == FALSE) return FALSE;
	if (RTProperties__can_be_compiled(prn) == FALSE) return FALSE;

	inference_subject *parent = InferenceSubjects__narrowest_broader_subject(subj);

	if ((PropertyPermissions__find(subj, prn, FALSE)) &&
		(PropertyPermissions__find(parent, prn, TRUE) == FALSE)) {
		if (comp) {
			if (Properties__is_value_property(prn))
				
{
#line 248 "inform7/runtime-module/Chapter 2/Showme Command.w"
	kind *K = ValueProperties__kind(prn);
	if (K) {
		int require_nonzero = FALSE;
		if ((RTProperties__uses_non_typesafe_0(prn)) ||
			(Kinds__Behaviour__is_object(K)))
			require_nonzero = TRUE;
		if (require_nonzero) {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				inter_name *iname = Hierarchy__find(GPROPERTY_HL);
				EmitCode__call(iname);
				EmitCode__down();
					RTKindIDs__emit_weak_ID_as_val(K_object);
					EmitCode__val_symbol(K_value, t_0_s);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
		}
		
{
#line 275 "inform7/runtime-module/Chapter 2/Showme Command.w"
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%+W: ", prn->name);
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(T);
	EmitCode__up();
	DISCARD_TEXT(T)

	if (Kinds__eq(K, K_text)) {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(TEXT_TY_COMPARE_HL));
				EmitCode__down();
					EmitCode__call(Hierarchy__find(GPROPERTY_HL));
					EmitCode__down();
						RTKindIDs__emit_weak_ID_as_val(K_object);
						EmitCode__val_symbol(K_value, t_0_s);
						EmitCode__val_iname(K_value, RTProperties__iname(prn));
					EmitCode__up();
					EmitCode__val_iname(K_value, Hierarchy__find(EMPTY_TEXT_VALUE_HL));
				EmitCode__up();
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(PRINT_BIP);
				EmitCode__down();
					EmitCode__val_text(TL_IS_8451);
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(PRINTCHAR_BIP);
				EmitCode__down();
					EmitCode__val_number('\"');
				EmitCode__up();
				
{
#line 330 "inform7/runtime-module/Chapter 2/Showme Command.w"
	EmitCode__inv(INDIRECT1V_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindConstructors__printing_fn_iname(K));
		EmitCode__call(Hierarchy__find(GPROPERTY_HL));
		EmitCode__down();
			RTKindIDs__emit_weak_ID_as_val(K_object);
			EmitCode__val_symbol(K_value, t_0_s);
			EmitCode__val_iname(K_value, RTProperties__iname(prn));
		EmitCode__up();
	EmitCode__up();

}
#line 313 "inform7/runtime-module/Chapter 2/Showme Command.w"
;
				EmitCode__inv(PRINTCHAR_BIP);
				EmitCode__down();
					EmitCode__val_number('\"');
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		
{
#line 330 "inform7/runtime-module/Chapter 2/Showme Command.w"
	EmitCode__inv(INDIRECT1V_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindConstructors__printing_fn_iname(K));
		EmitCode__call(Hierarchy__find(GPROPERTY_HL));
		EmitCode__down();
			RTKindIDs__emit_weak_ID_as_val(K_object);
			EmitCode__val_symbol(K_value, t_0_s);
			EmitCode__val_iname(K_value, RTProperties__iname(prn));
		EmitCode__up();
	EmitCode__up();

}
#line 321 "inform7/runtime-module/Chapter 2/Showme Command.w"
;
	}

	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(TL_IS_8452);
	EmitCode__up();

}
#line 267 "inform7/runtime-module/Chapter 2/Showme Command.w"
;
		if (require_nonzero) {
				EmitCode__up();
			EmitCode__up();
		}
	}

}
#line 219 "inform7/runtime-module/Chapter 2/Showme Command.w"

			else
				
{
#line 347 "inform7/runtime-module/Chapter 2/Showme Command.w"
	property *allow = prn;
	if (RTProperties__stored_in_negation(prn))
		allow = EitherOrProperties__get_negation(prn);

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			if (TargetVMs__debug_enabled(Task__vm())) {
				EmitCode__call(Hierarchy__find(ALLOWINSHOWME_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				EmitCode__up();
			} else {
				EmitCode__val_number(0);
			}
			EmitCode__test_if_symbol_has_property(K_value, t_0_s, prn);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			
{
#line 379 "inform7/runtime-module/Chapter 2/Showme Command.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, na_s);
			EmitCode__up();
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(PRINT_BIP);
			EmitCode__down();
				EmitCode__val_text(TL_IS_8453);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 367 "inform7/runtime-module/Chapter 2/Showme Command.w"
;
			TEMPORARY_TEXT(T)
			WRITE_TO(T, "%+W", prn->name);
			EmitCode__inv(PRINT_BIP);
			EmitCode__down();
				EmitCode__val_text(T);
			EmitCode__up();
			DISCARD_TEXT(T)
		EmitCode__up();
	EmitCode__up();

}
#line 221 "inform7/runtime-module/Chapter 2/Showme Command.w"
;
		}
		return TRUE;
	}
	return FALSE;
}

#line 11 "inform7/runtime-module/Chapter 2/Here, Nowhere and Everywhere.w"
void RTSpatial__schema_here(up_family *self, int task, unary_predicate *up,
	annotated_i6_schema *asch, kind *K) {
	switch(task) {
		case TEST_ATOM_TASK:
			Calculus__Schemas__modify(asch->schema, "LocationOf(*1) == location");
			break;
		case NOW_ATOM_TRUE_TASK:
		case NOW_ATOM_FALSE_TASK:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
				"being 'here' is not something which can be changed during play",
				"so it cannot be brought about or cancelled out with 'now'.");
			asch->schema = NULL; break;
	}
}

#line 29 "inform7/runtime-module/Chapter 2/Here, Nowhere and Everywhere.w"
void RTSpatial__schema_everywhere(up_family *self, int task, unary_predicate *up,
	annotated_i6_schema *asch, kind *K) {
	switch(task) {
		case TEST_ATOM_TASK:
			Calculus__Schemas__modify(asch->schema, "BackdropEverywhere(*1)");
			break;
		case NOW_ATOM_TRUE_TASK:
			Calculus__Schemas__modify(asch->schema,
				"MoveObject(*1, FoundEverywhere); MoveFloatingObjects();");
			break;
		case NOW_ATOM_FALSE_TASK:
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_CantChangeEverywhere),
				"not being 'everywhere' is not something which can be changed "
				"during play using 'now'",
				"because it's not exact enough about what needs to be done.");
			asch->schema = NULL; break;
	}
}

#line 52 "inform7/runtime-module/Chapter 2/Here, Nowhere and Everywhere.w"
void RTSpatial__schema_nowhere(up_family *self, int task, unary_predicate *up,
	annotated_i6_schema *asch, kind *K) {
	switch(task) {
		case TEST_ATOM_TASK:
			Calculus__Schemas__modify(asch->schema, "LocationOf(*1) == nothing");
			break;
		case NOW_ATOM_TRUE_TASK:
			Calculus__Schemas__modify(asch->schema, "RemoveFromPlay(*1);");
			break;
		case NOW_ATOM_FALSE_TASK:
			Calculus__Schemas__modify(asch->schema,
				"MoveObject(*1, real_location, 1, false);");
			break;
	}
}

#line 10 "inform7/runtime-module/Chapter 2/Short Names.w"
property *P_cap_short_name = NULL;
property *ShortNames__cap_short_name_property(void) {
	if (P_cap_short_name == NULL) {
		inter_name *property_iname = Hierarchy__find(CAPSHORTNAME_HL);
		P_cap_short_name = ValueProperties__new_nameless_using(
			K_text, RTKindConstructors__kind_package(K_object), property_iname);
		Hierarchy__make_available(property_iname);
	}
	return P_cap_short_name;
}

#line 27 "inform7/runtime-module/Chapter 2/Short Names.w"
void ShortNames__compile_cap_short_name(void) {
	if (P_cap_short_name == NULL) {
		inter_name *iname = Hierarchy__find(CAPSHORTNAME_HL);
		Emit__iname_constant(iname, K_value, Hierarchy__find(SHORT_NAME_HL));
		Hierarchy__make_available(iname);
	}
}

#line 61 "inform7/runtime-module/Chapter 2/Short Names.w"
inter_name *ShortNames__iname_for_short_name_fn(instance *I, inference_subject *subj,
	int capped) {
	short_name_notice *notice = CREATE(short_name_notice);
	notice->routine_iname = Hierarchy__make_iname_in(SHORT_NAME_FN_HL, RTInstances__package(I));
	notice->namee = I;
	notice->after_subject = subj;
	notice->capped = capped;
	notice->snn_iname = Hierarchy__make_iname_in(SHORT_NAME_PROPERTY_FN_HL, RTInstances__package(I));
	text_stream *desc = Str__new();
	WRITE_TO(desc, "short name for "); Instances__write(desc, I);
	Sequence__queue(&ShortNames__compilation_agent, STORE_POINTER_short_name_notice(notice), desc);
	return notice->snn_iname;
}

#line 78 "inform7/runtime-module/Chapter 2/Short Names.w"
void ShortNames__compilation_agent(compilation_subtask *t) {
	short_name_notice *notice = RETRIEVE_POINTER_short_name_notice(t->data);
	instance *owner = Naming__object_this_is_named_after(notice->namee);
	packaging_state save = Functions__begin(notice->routine_iname);
	wording NA = Assertions__Assemblies__get_named_after_text(notice->after_subject);
	
{
#line 97 "inform7/runtime-module/Chapter 2/Short Names.w"
	if (notice->capped) {
		inter_name *porname = Hierarchy__find(PRINTORRUN_HL);

		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(PROPERTYARRAY_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
				EmitCode__val_iname(K_value, RTInstances__value_iname(owner));
				EmitCode__val_iname(K_value, Hierarchy__find(CAPSHORTNAME_HL));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(porname);
				EmitCode__down();
					EmitCode__val_iname(K_value, RTInstances__value_iname(owner));
					EmitCode__val_iname(K_value, Hierarchy__find(CAPSHORTNAME_HL));
					EmitCode__val_number(1);
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(porname);
				EmitCode__down();
					EmitCode__val_iname(K_value, RTInstances__value_iname(owner));
					EmitCode__val_iname(K_value, Hierarchy__find(SHORT_NAME_HL));
					EmitCode__val_number(1);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		inter_name *psnname = Hierarchy__find(PRINTSHORTNAME_HL);
		EmitCode__call(psnname);
		EmitCode__down();
			EmitCode__val_iname(K_value, RTInstances__value_iname(owner));
		EmitCode__up();
	}

}
#line 83 "inform7/runtime-module/Chapter 2/Short Names.w"
;
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(TL_IS_8454);
	EmitCode__up();
	
{
#line 136 "inform7/runtime-module/Chapter 2/Short Names.w"
	TEMPORARY_TEXT(SNAMES)
	LOOP_THROUGH_WORDING(j, NA) {
		TranscodeText__from_wide_string(SNAMES, Lexer__word_raw_text(j), 0);
		if (j<Wordings__last_wn(NA)) WRITE_TO(SNAMES, " ");
	}
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(SNAMES);
	EmitCode__up();
	DISCARD_TEXT(SNAMES)

}
#line 88 "inform7/runtime-module/Chapter 2/Short Names.w"
;

	EmitCode__rtrue();
	Functions__end(save);

	TextLiterals__compile_SB_array(notice->snn_iname, notice->routine_iname, FALSE);
}

#line 83 "inform7/runtime-module/Chapter 2/General Parsing Routines.w"
gpr_kit GPRs__new_kit(void) {
	gpr_kit kit;
	kit.cur_addr_s = NULL;
	kit.cur_len_s = NULL;
	kit.cur_word_s = NULL;
	kit.f_s = NULL;
	kit.g_s = NULL;
	kit.group_wn_s = NULL;
	kit.instance_s = NULL;
	kit.matched_number_s = NULL;
	kit.mid_word_s = NULL;
	kit.n_s = NULL;
	kit.original_wn_s = NULL;
	kit.pass_s = NULL;
	kit.pass1_n_s = NULL;
	kit.pass2_n_s = NULL;
	kit.range_from_s = NULL;
	kit.range_words_s = NULL;
	kit.rv_s = NULL;
	kit.rv_lv = NULL;
	kit.sgn_s = NULL;
	kit.spn_s = NULL;
	kit.ss_s = NULL;
	kit.tot_s = NULL;
	kit.try_from_wn_s = NULL;
	kit.v_s = NULL;
	kit.w_s = NULL;
	kit.wpos_s = NULL;
	kit.x_s = NULL;

	kit.fail_label = NULL;
	kit.label_count = 0;
	kit.current_grammar_block = 0;
	kit.GV_IS_VALUE_instance_mode = FALSE;
	return kit;
}

#line 125 "inform7/runtime-module/Chapter 2/General Parsing Routines.w"
void GPRs__add_standard_vars(gpr_kit *kit) {
	kit->group_wn_s = LocalVariables__new_internal_as_symbol(TL_IS_8455);
	kit->v_s = LocalVariables__new_internal_as_symbol(TL_IS_8456);
	kit->w_s = LocalVariables__new_internal_as_symbol(TL_IS_8457);
	kit->rv_lv = LocalVariables__new_internal(TL_IS_8458);
	kit->rv_s = LocalVariables__declare(kit->rv_lv);
}

#line 133 "inform7/runtime-module/Chapter 2/General Parsing Routines.w"
void GPRs__add_instance_var(gpr_kit *kit) {
	kit->instance_s = LocalVariables__new_other_as_symbol(TL_IS_8459);
}

#line 137 "inform7/runtime-module/Chapter 2/General Parsing Routines.w"
void GPRs__add_range_vars(gpr_kit *kit) {
	kit->range_from_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8460,
		TL_IS_8461);
	kit->range_words_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8462,
		TL_IS_8463);
}

#line 144 "inform7/runtime-module/Chapter 2/General Parsing Routines.w"
void GPRs__add_original_var(gpr_kit *kit) {
	kit->original_wn_s = LocalVariables__new_internal_as_symbol(TL_IS_8464);
}

#line 148 "inform7/runtime-module/Chapter 2/General Parsing Routines.w"
void GPRs__add_LP_vars(gpr_kit *kit) {
	kit->wpos_s = LocalVariables__new_internal_as_symbol(TL_IS_8465);
	kit->mid_word_s = LocalVariables__new_internal_as_symbol(TL_IS_8466);
	kit->matched_number_s = LocalVariables__new_internal_as_symbol(TL_IS_8467);
	kit->cur_word_s = LocalVariables__new_internal_as_symbol(TL_IS_8468);
	kit->cur_len_s = LocalVariables__new_internal_as_symbol(TL_IS_8469);
	kit->cur_addr_s = LocalVariables__new_internal_as_symbol(TL_IS_8470);
	kit->sgn_s = LocalVariables__new_internal_as_symbol(TL_IS_8471);
	kit->tot_s = LocalVariables__new_internal_as_symbol(TL_IS_8472);
	kit->f_s = LocalVariables__new_internal_as_symbol(TL_IS_8473);
	kit->x_s = LocalVariables__new_internal_as_symbol(TL_IS_8474);
}

#line 161 "inform7/runtime-module/Chapter 2/General Parsing Routines.w"
void GPRs__add_parse_name_vars(gpr_kit *kit) {
	kit->original_wn_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8475,
		TL_IS_8476);
	kit->group_wn_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8477,
		TL_IS_8478);
	kit->try_from_wn_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8479,
		TL_IS_8480);
	kit->n_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8481,
		TL_IS_8482);
	kit->f_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8483,
		TL_IS_8484);
	kit->w_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8485,
		TL_IS_8486);
	kit->rv_lv = LocalVariables__new_internal(TL_IS_8487);
	kit->rv_s = LocalVariables__declare(kit->rv_lv);
	kit->g_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8488,
		TL_IS_8489);
	kit->ss_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8490,
		TL_IS_8491);
	kit->spn_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8492,
		TL_IS_8493);
	kit->pass_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8494,
		TL_IS_8495);
	kit->pass1_n_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8496,
		TL_IS_8497);
	kit->pass2_n_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8498,
		TL_IS_8499);
}

#line 190 "inform7/runtime-module/Chapter 2/General Parsing Routines.w"
void GPRs__begin_line(gpr_kit *kit) {
	if (kit) kit->label_count++;
	if (kit) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".Fail_%d", kit->label_count);
		kit->fail_label = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
		kit->current_grammar_block++;
	}
}

#line 14 "inform7/runtime-module/Chapter 2/Index Extensions.w"
void IndexExtensions__document_in_detail(OUTPUT_STREAM, inform_extension *E) {
	
{
#line 34 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	kind *K;
	int kc = 0;
	LOOP_OVER_BASE_KINDS(K) {
		parse_node *S = Kinds__Behaviour__get_creating_sentence(K);
		if (S) {
			if (Lexer__file_of_origin(Wordings__first_wn(Node__get_text(S))) == E->read_into_file) {
				wording W = Kinds__Behaviour__get_name(K, FALSE);
				kc = IndexExtensions__document_headword(OUT, kc, E, "Kinds", TL_IS_8500, W);
				kind *S = Latticework__super(K);
				if (S) {
					W = Kinds__Behaviour__get_name(S, FALSE);
					if (Wordings__nonempty(W)) WRITE(" (a kind of %+W)", W);
				}
			}
		}
	}
	if (kc != 0) HTML_CLOSE("p");

}
#line 15 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;
	
{
#line 55 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	instance *I;
	int kc = 0;
	LOOP_OVER_INSTANCES(I, K_object) {
		wording OW = Instances__get_name(I, FALSE);
		if ((Instances__get_creating_sentence(I)) && (Wordings__nonempty(OW))) {
			if (Lexer__file_of_origin(
				Wordings__first_wn(Node__get_text(Instances__get_creating_sentence(I))))
					== E->read_into_file) {
				TEMPORARY_TEXT(name_of_its_kind)
				kind *k = Instances__to_kind(I);
				wording W = Kinds__Behaviour__get_name(k, FALSE);
				WRITE_TO(name_of_its_kind, "%+W", W);
				kc = IndexExtensions__document_headword(OUT, kc, E,
					"Physical creations", name_of_its_kind, OW);
				WRITE(" (a %S)", name_of_its_kind);
				DISCARD_TEXT(name_of_its_kind)
			}
		}
	}
	if (kc != 0) HTML_CLOSE("p");

}
#line 16 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;

	
{
#line 79 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	nonlocal_variable *q;
	int kc = 0;
	LOOP_OVER(q, nonlocal_variable)
		if ((Wordings__first_wn(q->name) >= 0) &&
			(NonlocalVariables__is_global(q)) &&
			(Lexer__file_of_origin(Wordings__first_wn(q->name)) == E->read_into_file) &&
			(Headings__indexed(Headings__of_wording(q->name)))) {
			if (Preform__parse_nt_against_word_range(value_understood_variable_name_NTM, q->name, NULL, NULL) == FALSE)
				kc = IndexExtensions__document_headword(OUT,
					kc, E, "Values that vary", TL_IS_8501, q->name);
		}
	if (kc != 0) HTML_CLOSE("p");

}
#line 18 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;
	
{
#line 95 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	instance *q;
	int kc = 0;
	LOOP_OVER(q, instance) {
		if (Kinds__Behaviour__is_an_enumeration(Instances__to_kind(q))) {
			wording NW = Instances__get_name(q, FALSE);
			if ((Wordings__nonempty(NW)) && (Lexer__file_of_origin(Wordings__first_wn(NW)) == E->read_into_file))
				kc = IndexExtensions__document_headword(OUT, kc, E, "Values", TL_IS_8502, NW);
		}
	}
	if (kc != 0) HTML_CLOSE("p");

}
#line 19 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;

	
{
#line 109 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	#ifdef IF_MODULE
	named_action_pattern *nap;
	int kc = 0;
	LOOP_OVER(nap, named_action_pattern)
		if (Lexer__file_of_origin(Wordings__first_wn(nap->text_of_declaration)) == E->read_into_file)
			kc = IndexExtensions__document_headword(OUT, kc, E, "Kinds of action", TL_IS_8503,
				nap->text_of_declaration);
	if (kc != 0) HTML_CLOSE("p");
	#endif

}
#line 21 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;
	
{
#line 122 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	#ifdef IF_MODULE
	action_name *an;
	int kc = 0;
	LOOP_OVER(an, action_name)
		if (Lexer__file_of_origin(Wordings__first_wn(ActionNameNames__tensed(an, IS_TENSE))) == E->read_into_file)
			kc = IndexExtensions__document_headword(OUT, kc, E, "Actions", TL_IS_8504,
				ActionNameNames__tensed(an, IS_TENSE));
	if (kc != 0) HTML_CLOSE("p");
	#endif

}
#line 22 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;

	
{
#line 135 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	int verb_count = 0;
	verb_conjugation *vc;
	LOOP_OVER(vc, verb_conjugation) {
		int wn = Wordings__first_wn(Node__get_text(vc->compilation_data.where_vc_created));
		if ((wn >= 0) && (Lexer__file_of_origin(wn) == E->read_into_file)) {
			TEMPORARY_TEXT(entry_text)
			WRITE_TO(entry_text, "%A", &(vc->infinitive));
			if (verb_count++ == 0) { HTML_OPEN("p"); WRITE("Verbs: "); } else WRITE(", ");
			WRITE("to <b>%S</b>", entry_text);
			DISCARD_TEXT(entry_text)
		}
	}
	if (verb_count > 0) HTML_CLOSE("p");

}
#line 24 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;
	
{
#line 152 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	adjective *adj;
	int kc = 0;
	LOOP_OVER(adj, adjective) {
		wording W = Adjectives__get_nominative_singular(adj);
		if ((Wordings__nonempty(W)) &&
			(Lexer__file_of_origin(Wordings__first_wn(W)) == E->read_into_file))
			kc = IndexExtensions__document_headword(OUT, kc, E, "Adjectives", TL_IS_8505, W);
	}
	if (kc != 0) HTML_CLOSE("p");

}
#line 25 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;
	
{
#line 165 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	property *prn;
	int kc = 0;
	LOOP_OVER(prn, property)
		if ((Wordings__nonempty(prn->name)) &&
			(RTProperties__is_shown_in_index(prn)) &&
			(Lexer__file_of_origin(Wordings__first_wn(prn->name)) == E->read_into_file))
			kc = IndexExtensions__document_headword(OUT, kc, E, "Properties", TL_IS_8506,
				prn->name);
	if (kc != 0) HTML_CLOSE("p");

}
#line 26 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;

	
{
#line 178 "inform7/runtime-module/Chapter 2/Index Extensions.w"
	use_option *uo;
	int kc = 0;
	LOOP_OVER(uo, use_option)
		if ((Wordings__first_wn(uo->name) >= 0) &&
			(Lexer__file_of_origin(Wordings__first_wn(uo->name)) == E->read_into_file))
			kc = IndexExtensions__document_headword(OUT, kc, E, "Use options", TL_IS_8507,
				uo->name);
	if (kc != 0) HTML_CLOSE("p");

}
#line 28 "inform7/runtime-module/Chapter 2/Index Extensions.w"
;
}

#line 192 "inform7/runtime-module/Chapter 2/Index Extensions.w"
int IndexExtensions__document_headword(OUTPUT_STREAM, int kc, inform_extension *E, char *par_heading,
	text_stream *category, wording W) {
	if (kc++ == 0) { HTML_OPEN("p"); WRITE("%s: ", par_heading); }
	else WRITE(", ");
	WRITE("<b>%+W</b>", W);
	return kc;
}

#line 6 "inform7/runtime-module/Chapter 3/Generic Module.w"
void GenericModule__compile(void) {
	target_vm *VM = Task__vm();
	if (VM == NULL) internal_error("target VM not set yet");
	LargeScale__make_architectural_definitions(Emit__tree(), TargetVMs__get_architecture(VM));
	RTVerbs__compile_generic_constants();
	RTCommandGrammars__compile_generic_constants();
	RTPlayer__compile_generic_constants();
	RTRelations__compile_generic_constants();
}

#line 7 "inform7/runtime-module/Chapter 3/Completion Module.w"
void CompletionModule__compile(void) {
	
{
#line 25 "inform7/runtime-module/Chapter 3/Completion Module.w"
	TEMPORARY_TEXT(vn)
	WRITE_TO(vn, "10.2.0");
	inter_name *iname = Hierarchy__find(I7_VERSION_NUMBER_HL);
	Emit__text_constant(iname, vn);
	Hierarchy__make_available(iname);
	DISCARD_TEXT(vn)

}
#line 8 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 33 "inform7/runtime-module/Chapter 3/Completion Module.w"
	TEMPORARY_TEXT(svn)
	WRITE_TO(svn, "10.2.0-beta+6Y13");
	inter_name *iname = Hierarchy__find(I7_FULL_VERSION_NUMBER_HL);
	Emit__text_constant(iname, svn);
	Hierarchy__make_available(iname);
	DISCARD_TEXT(svn)

}
#line 9 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 41 "inform7/runtime-module/Chapter 3/Completion Module.w"
	target_vm *VM = Supervisor__current_vm();
	if (VM == NULL) internal_error("target VM not set yet");
	TEMPORARY_TEXT(vm)
	TargetVMs__write(vm, VM);
	inter_name *iname = Hierarchy__find(VM_MD_HL);
	Emit__text_constant(iname, vm);
	if (Str__len(VM->VM_image) > 0) {
		inter_name *iname = Hierarchy__find(VM_ICON_MD_HL);
		Emit__text_constant(iname, VM->VM_image);
	}
	DISCARD_TEXT(vm)

}
#line 10 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 54 "inform7/runtime-module/Chapter 3/Completion Module.w"
	TEMPORARY_TEXT(inc)
	TEMPORARY_TEXT(exc)
	Features__list(inc, TRUE, experimental_feature);
	Features__list(exc, FALSE, experimental_feature);
	inter_name *iname = Hierarchy__find(LANGUAGE_ELEMENTS_USED_MD_HL);
	Emit__text_constant(iname, inc);
	if (Str__len(exc) > 0) {
		inter_name *iname = Hierarchy__find(LANGUAGE_ELEMENTS_NOT_USED_MD_HL);
		Emit__text_constant(iname, exc);
	}
	DISCARD_TEXT(inc)
	DISCARD_TEXT(exc)

}
#line 11 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 68 "inform7/runtime-module/Chapter 3/Completion Module.w"
	inter_name *iname = Hierarchy__find(MEMORY_ECONOMY_MD_HL);
	if (global_compilation_settings.memory_economy_in_force)
		Emit__numeric_constant(iname, 1);
	else
		Emit__numeric_constant(iname, 0);

}
#line 12 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 75 "inform7/runtime-module/Chapter 3/Completion Module.w"
	inter_name *iname = Hierarchy__find(MAX_FRAME_SIZE_NEEDED_HL);
	Emit__numeric_constant(iname, (inter_ti) SharedVariables__size_of_largest_set());
	Hierarchy__make_available(iname);

}
#line 13 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 80 "inform7/runtime-module/Chapter 3/Completion Module.w"
	inter_name *iname = Hierarchy__find(RNG_SEED_AT_START_OF_PLAY_HL);
	Emit__numeric_constant(iname, (inter_ti) Task__rng_seed());
	Hierarchy__make_available(iname);

}
#line 14 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 85 "inform7/runtime-module/Chapter 3/Completion Module.w"
	inter_name *iname = Hierarchy__find(MAX_INDEXED_FIGURES_HL);
	Emit__numeric_constant(iname,
		(inter_ti) global_compilation_settings.index_figure_thumbnails);

}
#line 15 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 187 "inform7/runtime-module/Chapter 3/Completion Module.w"
	CompletionModule__index_heading_recursively(
		NameResolution__pseudo_heading()->child_heading);
	contents_entry *ce;
	int min_positive_level = 10;
	LOOP_OVER(ce, contents_entry)
		if ((ce->heading_entered->level > 0) &&
			(ce->heading_entered->level < min_positive_level))
			min_positive_level = ce->heading_entered->level;

	LOOP_OVER(ce, contents_entry) {
		heading *h = ce->heading_entered;
		package_request *pack = Hierarchy__completion_package(HEADINGS_HAP);
		
{
#line 230 "inform7/runtime-module/Chapter 3/Completion Module.w"
	h->compilation_data.heading_package = pack;
	h->compilation_data.heading_ID = Hierarchy__make_iname_in(HEADING_ID_HL, pack);
	Emit__numeric_constant(h->compilation_data.heading_ID, 561);
	if (h->level == 0) {
		if (NUMBER_CREATED(contents_entry) == 1)
			Hierarchy__apply_metadata(pack, HEADING_TEXT_MD_HL, TL_IS_8509);
		else
			Hierarchy__apply_metadata(pack, HEADING_TEXT_MD_HL, TL_IS_8510);
	} else {
		wording NW = Node__get_text(h->sentence_declaring);
		Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_TEXT_MD_HL, NW);
		Hierarchy__apply_metadata_from_number(pack, HEADING_AT_MD_HL,
			(inter_ti) Wordings__first_wn(NW));
		Preform__parse_nt_against_word_range(heading_name_hyphenated_NTM, NW, NULL, NULL);
		Hierarchy__apply_metadata_from_number(pack, HEADING_PARTS_MD_HL,
			(inter_ti) most_recent_result);
		switch (most_recent_result) {
			case 1: {
				wording B = GET_RW(heading_name_hyphenated_NTM, 1);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART1_MD_HL, B);
				break;
			}
			case 2: {
				wording B = GET_RW(heading_name_hyphenated_NTM, 1);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART1_MD_HL, B);
				wording C = GET_RW(heading_name_hyphenated_NTM, 2);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART2_MD_HL, C);
				break;
			}
			case 3: {
				wording B = GET_RW(heading_name_hyphenated_NTM, 1);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART1_MD_HL, B);
				wording C = GET_RW(heading_name_hyphenated_NTM, 2);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART2_MD_HL, C);
				wording D = GET_RW(heading_name_hyphenated_NTM, 3);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART3_MD_HL, D);
				break;
			}
		}
	}
	Hierarchy__apply_metadata_from_number(pack, HEADING_LEVEL_MD_HL,
		(inter_ti) h->level);
	Hierarchy__apply_metadata_from_number(pack, HEADING_INDENTATION_MD_HL,
		(inter_ti) h->indentation);

}
#line 199 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
		Hierarchy__apply_metadata_from_number(pack, HEADING_INDEXABLE_MD_HL, 1);
		contents_entry *next_ce = NEXT_OBJECT(ce, contents_entry);
		if (h->level != 0)
			while ((next_ce) && (next_ce->heading_entered->level > ce->heading_entered->level))
				next_ce = NEXT_OBJECT(next_ce, contents_entry);
		int start_word = Wordings__first_wn(Node__get_text(ce->heading_entered->sentence_declaring));
		int end_word = (next_ce)?(Wordings__first_wn(Node__get_text(next_ce->heading_entered->sentence_declaring)))
			: (TextFromFiles__last_lexed_word(FIRST_OBJECT(source_file)));

		int N = 0;
		for (int i = start_word; i < end_word; i++)
			N += TextFromFiles__word_count(i);
		Hierarchy__apply_metadata_from_number(pack, HEADING_WORD_COUNT_MD_HL,
			(inter_ti) N);
		TEMPORARY_TEXT(OUT)
		
{
#line 276 "inform7/runtime-module/Chapter 3/Completion Module.w"
	int c = 0;
	noun *nt;
	LOOP_OVER_NOUNS_UNDER(nt, h) {
		wording W = Nouns__nominative(nt, FALSE);
		if (Wordings__nonempty(W)) {
			if (c++ > 0) WRITE(", ");
			WRITE("%+W", W);
		}
	}

}
#line 215 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
		if (Str__len(OUT) > 0)
			Hierarchy__apply_metadata(pack, HEADING_SUMMARY_MD_HL, OUT);
		DISCARD_TEXT(OUT)
	}
	heading *h;
	LOOP_OVER(h, heading) {
		if (h->compilation_data.heading_package == NULL) {
			package_request *pack = Hierarchy__completion_package(HEADINGS_HAP);
			
{
#line 230 "inform7/runtime-module/Chapter 3/Completion Module.w"
	h->compilation_data.heading_package = pack;
	h->compilation_data.heading_ID = Hierarchy__make_iname_in(HEADING_ID_HL, pack);
	Emit__numeric_constant(h->compilation_data.heading_ID, 561);
	if (h->level == 0) {
		if (NUMBER_CREATED(contents_entry) == 1)
			Hierarchy__apply_metadata(pack, HEADING_TEXT_MD_HL, TL_IS_8509);
		else
			Hierarchy__apply_metadata(pack, HEADING_TEXT_MD_HL, TL_IS_8510);
	} else {
		wording NW = Node__get_text(h->sentence_declaring);
		Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_TEXT_MD_HL, NW);
		Hierarchy__apply_metadata_from_number(pack, HEADING_AT_MD_HL,
			(inter_ti) Wordings__first_wn(NW));
		Preform__parse_nt_against_word_range(heading_name_hyphenated_NTM, NW, NULL, NULL);
		Hierarchy__apply_metadata_from_number(pack, HEADING_PARTS_MD_HL,
			(inter_ti) most_recent_result);
		switch (most_recent_result) {
			case 1: {
				wording B = GET_RW(heading_name_hyphenated_NTM, 1);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART1_MD_HL, B);
				break;
			}
			case 2: {
				wording B = GET_RW(heading_name_hyphenated_NTM, 1);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART1_MD_HL, B);
				wording C = GET_RW(heading_name_hyphenated_NTM, 2);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART2_MD_HL, C);
				break;
			}
			case 3: {
				wording B = GET_RW(heading_name_hyphenated_NTM, 1);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART1_MD_HL, B);
				wording C = GET_RW(heading_name_hyphenated_NTM, 2);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART2_MD_HL, C);
				wording D = GET_RW(heading_name_hyphenated_NTM, 3);
				Hierarchy__apply_metadata_from_raw_wording(pack, HEADING_PART3_MD_HL, D);
				break;
			}
		}
	}
	Hierarchy__apply_metadata_from_number(pack, HEADING_LEVEL_MD_HL,
		(inter_ti) h->level);
	Hierarchy__apply_metadata_from_number(pack, HEADING_INDENTATION_MD_HL,
		(inter_ti) h->indentation);

}
#line 224 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
			Hierarchy__apply_metadata_from_number(pack, HEADING_INDEXABLE_MD_HL, 0);
		}
	}

}
#line 16 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 90 "inform7/runtime-module/Chapter 3/Completion Module.w"
	inform_project *proj = Task__project();
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, proj->kits_to_include) {
		pathname *P = Pathnames__down(kd->kit->as_copy->location_if_path, TL_IS_8508);
		text_stream *name = kd->kit->as_copy->edition->work->title;
		TEMPORARY_TEXT(identifier)
		WRITE_TO(identifier, "%SRTPs", name);
		
{
#line 102 "inform7/runtime-module/Chapter 3/Completion Module.w"
	TEMPORARY_TEXT(at)
	CompletionModule__write_RTP_path(at, P);
	package_request *pack = Hierarchy__completion_package(RTPS_HAP);
	inter_name *iname = Hierarchy__make_iname_in(RTP_SOURCE_HL, pack);
	InterNames__set_translation(iname, identifier);
	InterNames__clear_flag(iname, MAKE_NAME_UNIQUE_ISYMF);
	Emit__text_constant(iname, at);
	Hierarchy__make_available(iname);
	DISCARD_TEXT(at)

}
#line 97 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
		DISCARD_TEXT(identifier)
	}

}
#line 17 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 113 "inform7/runtime-module/Chapter 3/Completion Module.w"
	for (int i=0; i<NO_DEFINED_DA_VALUES; i++) {
		debugging_aspect *da = &(the_debugging_aspects[i]);
		if (Str__len(da->unhyphenated_name) > 0) {
			package_request *pack = Hierarchy__completion_package(DEBUGGING_ASPECTS_HAP);
			Hierarchy__apply_metadata(pack, DEBUGGING_ASPECT_NAME_MD_HL,
				da->unhyphenated_name);
			Hierarchy__apply_metadata_from_number(pack, DEBUGGING_ASPECT_USED_MD_HL,
				(inter_ti) Log__aspect_switched_on(i));
		}
	}

}
#line 18 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
	
{
#line 125 "inform7/runtime-module/Chapter 3/Completion Module.w"
	inter_name *iname = Hierarchy__find(COPYRIGHT_LICENCES_HL);
	TEMPORARY_TEXT(licences)
	LicenceDeclaration__describe(licences, I6_TEXT_LICENSESFORMAT, TRUE);
	if (Str__len(licences) > 0) Emit__text_constant(iname, licences);
	else Emit__numeric_constant(iname, 0);
	Hierarchy__make_available(iname);

}
#line 19 "inform7/runtime-module/Chapter 3/Completion Module.w"
;
}

#line 133 "inform7/runtime-module/Chapter 3/Completion Module.w"
void CompletionModule__write_RTP_path(OUTPUT_STREAM, pathname *P) {
	inform_project *proj = Task__project();
	TEMPORARY_TEXT(P_text)
	WRITE_TO(P_text, "%/p", P);
	TEMPORARY_TEXT(M_text)
	WRITE_TO(M_text, "%/p", Projects__materials_path(proj));
	TEMPORARY_TEXT(I_text)
	if (Supervisor__installed_files())
		WRITE_TO(I_text, "%/p", Supervisor__installed_files());

	if (Str__begins_with(P_text, M_text)) {
		WRITE("MATERIALS/");
		Pathnames__to_text_relative_forward_slashed(OUT, Projects__materials_path(proj), P);
	} else if ((Str__len(I_text) > 0) && (Str__begins_with(P_text, I_text))) {
		WRITE("INTERNAL/");
		Pathnames__to_text_relative_forward_slashed(OUT, Supervisor__installed_files(), P);
	} else {
		WRITE("%S", P_text);
	}
	DISCARD_TEXT(P_text)
	DISCARD_TEXT(M_text)
	DISCARD_TEXT(I_text)
}

#line 163 "inform7/runtime-module/Chapter 3/Completion Module.w"
heading_compilation_data CompletionModule__new_compilation_data(heading *h) {
	heading_compilation_data hcd;
	hcd.heading_package = NULL;
	hcd.heading_ID = NULL;
	return hcd;
}

#line 170 "inform7/runtime-module/Chapter 3/Completion Module.w"
int CompletionModule__has_heading_id(heading *h) {
	if (h == NULL) return FALSE;
	if (h->compilation_data.heading_ID == NULL) return FALSE;
	return TRUE;
}

#line 176 "inform7/runtime-module/Chapter 3/Completion Module.w"
inter_name *CompletionModule__heading_id(heading *h) {
	if (h->compilation_data.heading_ID == NULL) internal_error("heading ID not ready");
	return h->compilation_data.heading_ID;
}

#line 291 "inform7/runtime-module/Chapter 3/Completion Module.w"
int headings_indexed = 0;

#line 293 "inform7/runtime-module/Chapter 3/Completion Module.w"
void CompletionModule__index_heading_recursively(heading *h) {
	if (h == NULL) return;
	int show_heading = TRUE;
	heading *next = h->child_heading;
	if (next == NULL) next = h->next_heading;
	if ((next) &&
		(Extensions__corresponding_to(next->start_location.file_of_origin)))
		next = NULL;
	if (h->level == 0) {
		show_heading = FALSE;
		if ((headings_indexed == 0) &&
			((next == NULL) ||
				(Wordings__first_wn(Node__get_text(next->sentence_declaring)) !=
					Wordings__first_wn(Node__get_text(h->sentence_declaring)))))
			show_heading = TRUE;
	}
	if (Extensions__corresponding_to(h->start_location.file_of_origin))
		show_heading = FALSE;
	if (show_heading) {
		contents_entry *ce = CREATE(contents_entry);
		ce->heading_entered = h;
		headings_indexed++;
	}

	CompletionModule__index_heading_recursively(h->child_heading);
	CompletionModule__index_heading_recursively(h->next_heading);
}

#line 16 "inform7/runtime-module/Chapter 3/Use Options.w"
use_option_compilation_data RTUseOptions__new_compilation_data(use_option *uo) {
	use_option_compilation_data uocd;
	uocd.uo_package = Hierarchy__local_package_to(USE_OPTIONS_HAP, uo->where_created);
	uocd.uo_value = Hierarchy__make_iname_in(USE_OPTION_ID_HL, uocd.uo_package);
	uocd.value_to_use = 0;
	uocd.value_determined_at = NULL;
	return uocd;
}

#line 25 "inform7/runtime-module/Chapter 3/Use Options.w"
inter_name *RTUseOptions__uo_iname(use_option *uo) {
	return uo->compilation_data.uo_value;
}

#line 29 "inform7/runtime-module/Chapter 3/Use Options.w"
void RTUseOptions__compile(void) {
	
{
#line 43 "inform7/runtime-module/Chapter 3/Use Options.w"
	if (global_compilation_settings.no_deprecated_features) {
		use_option *uo;
		LOOP_OVER(uo, use_option)
			if (uo->definition_form == INLINE_UTAS) {
				current_sentence = uo->where_created;
				StandardProblems__handmade_problem(Task__syntax_tree(),
					_p_(PM_UONotationDeprecated));
				Problems__quote_source(1, current_sentence);
				Problems__issue_problem_segment(
					"In %1, you set up a use option, but you use the deprecated notation "
					"'(- ... -)' to say what to do if this option is set. Since you "
					"also have 'Use no deprecated features' set, I'm issuing a problem "
					"message. (For now, though, this would have worked if it hadn't been "
					"for 'Use no deprecated features'.)");
				Problems__issue_problem_end();
			}
	}

}
#line 30 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	
{
#line 62 "inform7/runtime-module/Chapter 3/Use Options.w"
	use_option *uo;
	LOOP_OVER(uo, use_option)
		
{
#line 67 "inform7/runtime-module/Chapter 3/Use Options.w"
	if ((uo->definition_form == CONFIG_FLAG_UTAS) ||
		(uo->definition_form == CONFIG_FLAG_IN_UTAS) ||
		(uo->definition_form == COMPILER_UTAS)) {
		if (RTUseOptions__used(uo)) {
			uo->compilation_data.value_to_use = 1;
			parsed_use_option_setting *puos =
				FIRST_IN_LINKED_LIST(parsed_use_option_setting, uo->settings_made);
			if (puos) uo->compilation_data.value_determined_at = puos->made_at;
			else uo->compilation_data.value_determined_at = uo->default_value->made_at;
		} else {
			uo->compilation_data.value_to_use = 0;
			uo->compilation_data.value_determined_at = uo->default_value->made_at;
		}
	} else {
		int explicits = 0;
		uo->compilation_data.value_determined_at = uo->default_value->made_at;
		parsed_use_option_setting *puos, *explicit = NULL, *minimum_puos = NULL;
		int minimum = -1;
		if (uo->default_value->at_least == TRUE) {
			minimum = uo->default_value->value;
			minimum_puos = uo->default_value;
		}
		LOGIF(USE_OPTIONS, "Default for %W: ", uo->name);
		RTUseOptions__log_puos(uo->default_value);
		LOGIF(USE_OPTIONS, "\n");

		LOOP_OVER_LINKED_LIST(puos, parsed_use_option_setting, uo->settings_made) {
			LOGIF(USE_OPTIONS, "Setting: ");
			RTUseOptions__log_puos(puos);
			LOGIF(USE_OPTIONS, "\n");
			if (puos->at_least == FALSE) {
				explicits++;
				if (explicits == 1) explicit = puos;
				else if (puos->value != explicit->value) 
{
#line 134 "inform7/runtime-module/Chapter 3/Use Options.w"
	current_sentence = puos->made_at;
	Problems__quote_source(1, current_sentence);
	Problems__quote_source(2, explicit->made_at);
	Problems__quote_wording(3, puos->textual_option);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UOValueConflicts));
	Problems__issue_problem_segment(
		"In %1, you set a use option '%3', but that conflicts with the "
		"earlier setting %2.");
	Problems__issue_problem_end();

}
#line 100 "inform7/runtime-module/Chapter 3/Use Options.w"
;
			} else if (puos->at_least == TRUE) {
				if (minimum < puos->value) { minimum = puos->value; minimum_puos = puos; }
			}
		}
		if ((explicit) && (minimum_puos)) {
			if (minimum < explicit->value) minimum = explicit->value;
			if (minimum > explicit->value) {
				current_sentence = minimum_puos->made_at;
				Problems__quote_source(1, minimum_puos->made_at);
				Problems__quote_source(2, explicit->made_at);
				Problems__quote_wording(3, minimum_puos->textual_option);
				StandardProblems__handmade_problem(Task__syntax_tree(),
					_p_(PM_UOExplicitValueTooSmall));
				Problems__issue_problem_segment(
					"In %1, you set a use option '%3', but that conflicts with the "
					"earlier setting %2.");
				Problems__issue_problem_end();
			}
		}
		if (minimum >= 0) {
			uo->compilation_data.value_to_use = minimum;
			uo->compilation_data.value_determined_at = minimum_puos->made_at;
		} else if (explicit) {
			uo->compilation_data.value_to_use = explicit->value;
			uo->compilation_data.value_determined_at = explicit->made_at;
		} else {
			uo->compilation_data.value_to_use = uo->default_value->value;
			uo->compilation_data.value_determined_at = uo->default_value->made_at;
		}
	}
	LOGIF(USE_OPTIONS, "Determined value of %W = %d\n", uo->name, uo->compilation_data.value_to_use);

}
#line 64 "inform7/runtime-module/Chapter 3/Use Options.w"
;

}
#line 31 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	
{
#line 145 "inform7/runtime-module/Chapter 3/Use Options.w"
	use_option *uo;
	LOOP_OVER(uo, use_option) {
		package_request *R = uo->compilation_data.uo_package;
		inter_name *set_iname = Hierarchy__make_iname_in(USE_OPTION_ON_MD_HL, R);
		inter_ti set = 0;
		if (RTUseOptions__used(uo)) set = 1;
		Emit__numeric_constant(set_iname, set);
		Emit__numeric_constant(uo->compilation_data.uo_value, (inter_ti) 0);
		Hierarchy__apply_metadata_from_raw_wording(R, USE_OPTION_MD_HL, uo->name);
		TEMPORARY_TEXT(N)
		WRITE_TO(N, "%W option", uo->name);
		Hierarchy__apply_metadata(R, USE_OPTION_PNAME_MD_HL, N);
		DISCARD_TEXT(N)
		Hierarchy__apply_metadata_from_number(R, SOURCE_FILE_SCOPED_MD_HL,
			(inter_ti) uo->source_file_scoped);
		if (uo->compilation_data.value_determined_at)
			Hierarchy__apply_metadata_from_number(R, USE_OPTION_USED_AT_MD_HL,
				(inter_ti) Wordings__first_wn(Node__get_text(uo->compilation_data.value_determined_at)));
		source_file *sf = (uo->compilation_data.value_determined_at)?
			(Lexer__file_of_origin(Wordings__first_wn(Node__get_text(uo->compilation_data.value_determined_at)))):NULL;
		inform_extension *efo = (sf)?(Extensions__corresponding_to(sf)):NULL;
		if ((sf) && (efo == NULL))
			Hierarchy__apply_metadata_from_number(R, USED_IN_SOURCE_TEXT_MD_HL, 1);
		else if (sf == NULL)
			Hierarchy__apply_metadata_from_number(R, USED_IN_OPTIONS_MD_HL, 1);
		else if (efo)
			Hierarchy__apply_metadata_from_iname(R, USED_IN_EXTENSION_MD_HL,
				CompilationUnits__extension_id(efo));
		Hierarchy__apply_metadata_from_number(R, USE_OPTION_CV_MD_HL,
			(inter_ti) uo->compilation_data.value_to_use);
	}

}
#line 32 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	
{
#line 183 "inform7/runtime-module/Chapter 3/Use Options.w"
	target_pragma_setting *tps;
	LOOP_OVER(tps, target_pragma_setting)
		Emit__pragma(tps->target, tps->content);
	i6_memory_setting *ms;
	LOOP_OVER(ms, i6_memory_setting)
		if (TargetVMs__allow_memory_setting(Task__vm(), ms->ICL_identifier)) {
			TEMPORARY_TEXT(prag)
			WRITE_TO(prag, "$%S=%d", ms->ICL_identifier, ms->number);
			Emit__pragma(TL_IS_8511, prag);
			DISCARD_TEXT(prag)
		}
	if (TargetVMs__is_16_bit(Task__vm()) == FALSE) {
		TEMPORARY_TEXT(prag)
		WRITE_TO(prag, "$DICT_WORD_SIZE=%d",
			global_compilation_settings.dictionary_resolution);
		Emit__pragma(TL_IS_8512, prag);
		DISCARD_TEXT(prag)
	}

}
#line 33 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	
{
#line 206 "inform7/runtime-module/Chapter 3/Use Options.w"
	if (global_compilation_settings.no_verb_verb_exists) {
	    RTUseOptions__define_config_constant(TL_IS_8513, 1);
	} else {
	    RTUseOptions__define_config_constant(TL_IS_8514, 0);
	}
	if (RTBibliographicData__story_author_given()) {
	    RTUseOptions__define_config_constant(TL_IS_8515, 1);
	} else {
	    RTUseOptions__define_config_constant(TL_IS_8516, 0);
	}
	if (global_compilation_settings.ranking_table_given) {
	    RTUseOptions__define_config_constant(TL_IS_8517, 1);
	} else {
	    RTUseOptions__define_config_constant(TL_IS_8518, 0);
	}

}
#line 34 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	
{
#line 229 "inform7/runtime-module/Chapter 3/Use Options.w"
	dictionary *D = Dictionaries__new(32, FALSE);
	LOGIF(USE_OPTIONS, "Active use options (those set by explicit sentences)\n");
	use_option *uo;
	LOOP_OVER(uo, use_option) {
		if ((RTUseOptions__used(uo)) && (uo->no_Inter_presence == FALSE)) {
			LOGIF(USE_OPTIONS, "use option '%W': ", uo->name);
			current_sentence = uo->compilation_data.value_determined_at;
			int active = TRUE;
			if (uo->definition_form == INLINE_UTAS) 
{
#line 276 "inform7/runtime-module/Chapter 3/Use Options.w"
	text_stream *UO = Str__new();
	WRITE_TO(UO, "%W", Wordings__from(uo->expansion, Wordings__first_wn(uo->expansion) + 1));
	current_sentence = uo->where_created;
	RTUseOptions__handle_deprecated_definition(UO, active, uo->compilation_data.value_to_use);

}
#line 237 "inform7/runtime-module/Chapter 3/Use Options.w"

			else 
{
#line 286 "inform7/runtime-module/Chapter 3/Use Options.w"
	inter_ti val = (inter_ti) uo->compilation_data.value_to_use;
	if (Str__len(uo->kit_name) > 0) 
{
#line 332 "inform7/runtime-module/Chapter 3/Use Options.w"
	inform_project *proj = Task__project();
	inform_kit *kit = Projects__get_linked_kit(proj, uo->kit_name);
	if (kit == NULL) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UOForMissingKit));
		Problems__quote_source(1, uo->where_created);
		Problems__quote_stream(2, uo->kit_name);
		Problems__issue_problem_segment(
			"In %1, you set up a use option used to configure the kit '%2', "
			"but that kit is not part of the current project.");
		Problems__issue_problem_end();
	} else {
		int f = Kits__configuration_is_a_flag(kit, uo->symbol_name);
		if (f == NOT_APPLICABLE) {
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UONotInKit));
			Problems__quote_source(1, uo->where_created);
			Problems__quote_stream(2, uo->kit_name);
			Problems__quote_stream(3, uo->symbol_name);
			Problems__issue_problem_segment(
				"In %1, you set up a use option used to configure the kit '%2' "
				"by setting the value of '%3', but that kit (though part of the "
				"current project) has no such configuration value. These are set "
				"for a kit in its JSON metadata file.");
			Problems__issue_problem_end();
		} else if ((f == TRUE) && (val != 0) && (val != 1)) {
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UOFlagSaysKit));
			Problems__quote_source(1, uo->where_created);
			Problems__quote_stream(2, uo->kit_name);
			Problems__quote_stream(3, uo->symbol_name);
			int val_signed = (int) val;
			Problems__quote_number(4, &val_signed);
			Problems__issue_problem_segment(
				"In %1, you set up a use option used to configure the kit '%2' "
				"by setting the value of '%3', but the JSON metadata for that kit "
				"says that %3 is a flag, and here we seem to want to set it to "
				"the value %4, which is clearly not 0 or 1.");
			Problems__issue_problem_end();
		}
	}

}
#line 287 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	text_stream *UO = Str__new();
	
{
#line 309 "inform7/runtime-module/Chapter 3/Use Options.w"
	if ((uo->definition_form == CONFIG_FLAG_UTAS) ||
		(uo->definition_form == CONFIG_FLAG_IN_UTAS)) {
		RTUseOptions__uo_identifier(UO, uo->kit_name, uo->symbol_name, TRUE);
	} else {
		RTUseOptions__uo_identifier(UO, uo->kit_name, uo->symbol_name, FALSE);
	}

}
#line 289 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	dict_entry *de = Dictionaries__find(D, UO);
	use_option *at = NULL;
	if (de) {
		at = (use_option *) Dictionaries__value_for_entry(de);
		if ((RTUseOptions__used(uo)) && (RTUseOptions__used(at)) &&
			(at->compilation_data.value_to_use != uo->compilation_data.value_to_use)) {
			
{
#line 317 "inform7/runtime-module/Chapter 3/Use Options.w"
	LOGIF(USE_OPTIONS, "would set %S = %d but it's already %d\n",
		UO, val, at->compilation_data.value_to_use);
	current_sentence = uo->compilation_data.value_determined_at;
	Problems__quote_source(1, current_sentence);
	Problems__quote_source(2, at->compilation_data.value_determined_at);
	Problems__quote_wording(3, uo->name);
	Problems__quote_wording(4, at->name);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UOsMutuallyExclusive));
	Problems__issue_problem_segment(
		"In %1, you set a use option '%3', but that conflicts with the "
		"earlier setting %2 of '%4', because these are names for two "
		"different possible values of the same parameter.");
	Problems__issue_problem_end();

}
#line 296 "inform7/runtime-module/Chapter 3/Use Options.w"
;
		} else {
			LOGIF(USE_OPTIONS, "doing nothing as %S already set to %d\n",
				UO, at->compilation_data.value_to_use);
		}
	} else {
		LOGIF(USE_OPTIONS, "defining %S = %d\n", UO, val);
		Dictionaries__create(D, UO);
		Dictionaries__write_value(D, UO, uo);
		RTUseOptions__define_config_constant(UO, val);
	}

}
#line 238 "inform7/runtime-module/Chapter 3/Use Options.w"
;
		}
	}
	LOGIF(USE_OPTIONS, "\nInactive use options (those not set by explicit sentences)\n");
	LOOP_OVER(uo, use_option) {
		if ((RTUseOptions__used(uo) == FALSE) && (uo->no_Inter_presence == FALSE)) {
			LOGIF(USE_OPTIONS, "use option '%W': ", uo->name);
			current_sentence = uo->compilation_data.value_determined_at;
			int active = FALSE;
			if (uo->definition_form == INLINE_UTAS) 
{
#line 276 "inform7/runtime-module/Chapter 3/Use Options.w"
	text_stream *UO = Str__new();
	WRITE_TO(UO, "%W", Wordings__from(uo->expansion, Wordings__first_wn(uo->expansion) + 1));
	current_sentence = uo->where_created;
	RTUseOptions__handle_deprecated_definition(UO, active, uo->compilation_data.value_to_use);

}
#line 247 "inform7/runtime-module/Chapter 3/Use Options.w"

			else 
{
#line 286 "inform7/runtime-module/Chapter 3/Use Options.w"
	inter_ti val = (inter_ti) uo->compilation_data.value_to_use;
	if (Str__len(uo->kit_name) > 0) 
{
#line 332 "inform7/runtime-module/Chapter 3/Use Options.w"
	inform_project *proj = Task__project();
	inform_kit *kit = Projects__get_linked_kit(proj, uo->kit_name);
	if (kit == NULL) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UOForMissingKit));
		Problems__quote_source(1, uo->where_created);
		Problems__quote_stream(2, uo->kit_name);
		Problems__issue_problem_segment(
			"In %1, you set up a use option used to configure the kit '%2', "
			"but that kit is not part of the current project.");
		Problems__issue_problem_end();
	} else {
		int f = Kits__configuration_is_a_flag(kit, uo->symbol_name);
		if (f == NOT_APPLICABLE) {
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UONotInKit));
			Problems__quote_source(1, uo->where_created);
			Problems__quote_stream(2, uo->kit_name);
			Problems__quote_stream(3, uo->symbol_name);
			Problems__issue_problem_segment(
				"In %1, you set up a use option used to configure the kit '%2' "
				"by setting the value of '%3', but that kit (though part of the "
				"current project) has no such configuration value. These are set "
				"for a kit in its JSON metadata file.");
			Problems__issue_problem_end();
		} else if ((f == TRUE) && (val != 0) && (val != 1)) {
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UOFlagSaysKit));
			Problems__quote_source(1, uo->where_created);
			Problems__quote_stream(2, uo->kit_name);
			Problems__quote_stream(3, uo->symbol_name);
			int val_signed = (int) val;
			Problems__quote_number(4, &val_signed);
			Problems__issue_problem_segment(
				"In %1, you set up a use option used to configure the kit '%2' "
				"by setting the value of '%3', but the JSON metadata for that kit "
				"says that %3 is a flag, and here we seem to want to set it to "
				"the value %4, which is clearly not 0 or 1.");
			Problems__issue_problem_end();
		}
	}

}
#line 287 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	text_stream *UO = Str__new();
	
{
#line 309 "inform7/runtime-module/Chapter 3/Use Options.w"
	if ((uo->definition_form == CONFIG_FLAG_UTAS) ||
		(uo->definition_form == CONFIG_FLAG_IN_UTAS)) {
		RTUseOptions__uo_identifier(UO, uo->kit_name, uo->symbol_name, TRUE);
	} else {
		RTUseOptions__uo_identifier(UO, uo->kit_name, uo->symbol_name, FALSE);
	}

}
#line 289 "inform7/runtime-module/Chapter 3/Use Options.w"
;
	dict_entry *de = Dictionaries__find(D, UO);
	use_option *at = NULL;
	if (de) {
		at = (use_option *) Dictionaries__value_for_entry(de);
		if ((RTUseOptions__used(uo)) && (RTUseOptions__used(at)) &&
			(at->compilation_data.value_to_use != uo->compilation_data.value_to_use)) {
			
{
#line 317 "inform7/runtime-module/Chapter 3/Use Options.w"
	LOGIF(USE_OPTIONS, "would set %S = %d but it's already %d\n",
		UO, val, at->compilation_data.value_to_use);
	current_sentence = uo->compilation_data.value_determined_at;
	Problems__quote_source(1, current_sentence);
	Problems__quote_source(2, at->compilation_data.value_determined_at);
	Problems__quote_wording(3, uo->name);
	Problems__quote_wording(4, at->name);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UOsMutuallyExclusive));
	Problems__issue_problem_segment(
		"In %1, you set a use option '%3', but that conflicts with the "
		"earlier setting %2 of '%4', because these are names for two "
		"different possible values of the same parameter.");
	Problems__issue_problem_end();

}
#line 296 "inform7/runtime-module/Chapter 3/Use Options.w"
;
		} else {
			LOGIF(USE_OPTIONS, "doing nothing as %S already set to %d\n",
				UO, at->compilation_data.value_to_use);
		}
	} else {
		LOGIF(USE_OPTIONS, "defining %S = %d\n", UO, val);
		Dictionaries__create(D, UO);
		Dictionaries__write_value(D, UO, uo);
		RTUseOptions__define_config_constant(UO, val);
	}

}
#line 248 "inform7/runtime-module/Chapter 3/Use Options.w"
;
		}
	}
	LOGIF(USE_OPTIONS, "\n");
	current_sentence = NULL;
	
{
#line 379 "inform7/runtime-module/Chapter 3/Use Options.w"
	linked_list *L = Projects__list_of_kit_configurations(Task__project());
	kit_configuration *kc;
	LOOP_OVER_LINKED_LIST(kc, kit_configuration, L) {
		TEMPORARY_TEXT(UO)
		RTUseOptions__uo_identifier(UO, kc->owner->as_copy->edition->work->title,
			kc->symbol_name, kc->is_flag);
		if (Dictionaries__find(D, UO) == NULL) {
			LOGIF(USE_OPTIONS, "Kit default needed: defining %S = 0\n", UO);
			use_option *hideous_fraud = (use_option *) kc;
			Dictionaries__create(D, UO);
			Dictionaries__write_value(D, UO, hideous_fraud);
			RTUseOptions__define_config_constant(UO, 0);
		}
		DISCARD_TEXT(UO)
	}

}
#line 253 "inform7/runtime-module/Chapter 3/Use Options.w"
;

}
#line 35 "inform7/runtime-module/Chapter 3/Use Options.w"
;
}

#line 398 "inform7/runtime-module/Chapter 3/Use Options.w"
void RTUseOptions__uo_identifier(OUTPUT_STREAM,
	text_stream *kit_name, text_stream *symbol_name, int flag) {
	if (Str__len(kit_name) > 0) WRITE("%S`", kit_name);
	WRITE("%S", symbol_name);
	WRITE("_CFG");
	if (flag) {
		WRITE("F");
	} else {
		WRITE("V");
	}
}

#line 414 "inform7/runtime-module/Chapter 3/Use Options.w"
void RTUseOptions__define_config_constant(text_stream *UO, inter_ti val) {
	package_request *R = LargeScale__completion_submodule(Emit__tree(),
		LargeScale__register_submodule_identity(TL_IS_8519));
	inter_name *iname = InterNames__explicitly_named(UO, R);
	Emit__numeric_constant(iname, val);
	Hierarchy__make_available(iname);
}

#line 426 "inform7/runtime-module/Chapter 3/Use Options.w"
int RTUseOptions__used(use_option *uo) {
	if (uo == NULL) return FALSE;
	if (LinkedLists__len(uo->settings_made) > 0) return TRUE;
	return FALSE;
}

#line 435 "inform7/runtime-module/Chapter 3/Use Options.w"
void RTUseOptions__log_puos(parsed_use_option_setting *puos) {
	if (puos == NULL) { LOGIF(USE_OPTIONS, "<none>"); return; }
	LOGIF(USE_OPTIONS, "{%W", puos->textual_option);
	if (puos->at_least == TRUE) LOGIF(USE_OPTIONS, " >= %d", puos->value);
	if (puos->at_least == FALSE) LOGIF(USE_OPTIONS, " == %d", puos->value);
	LOGIF(USE_OPTIONS, "}");
}

#line 465 "inform7/runtime-module/Chapter 3/Use Options.w"
int RTUseOptions__check_deprecated_definition(text_stream *UO) {
	return RTUseOptions__handle_deprecated_definition(UO, FALSE, 0);
}

#line 469 "inform7/runtime-module/Chapter 3/Use Options.w"
int  RTUseOptions__handle_deprecated_definition(text_stream *UO, int active, int N) {
	int rv = FALSE;
	inter_ti val = 0; text_stream *identifier = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, UO, U" *Constant (%C+) *; *")) {
		identifier = mr.exp[0];
	} else if (Regexp__match(&mr, UO, U" *Constant (%C+) *= *(%d+) *; *")) {
		identifier = mr.exp[0]; val = (inter_ti) Str__atoi(mr.exp[1], 0);
	} else if (Regexp__match(&mr, UO, U" *Constant (%C+) *= *{N} *; *")) {
		identifier = mr.exp[0]; val = (inter_ti) N;
	} else if (Regexp__match(&mr, UO, U" *Constant (%C+) *= *{N} *%+ *(%d+) *; *")) {
		identifier = mr.exp[0];
		val = (inter_ti) (N + Str__atoi(mr.exp[1], 0));
	} else if ((Regexp__match(&mr, UO, U" *Constant (%C+) *= *{N} *%* *(%d+) *; *")) ||
			(Regexp__match(&mr, UO, U" *Constant (%C+) *= *(%d+) *%* *{N} *; *"))) {
		identifier = mr.exp[0];
		val = (inter_ti) (N * Str__atoi(mr.exp[1], 0));
	}
	if (Str__len(identifier) > 0) 
{
#line 493 "inform7/runtime-module/Chapter 3/Use Options.w"
	if (active == FALSE) LOGIF(USE_OPTIONS, "not ");
	LOGIF(USE_OPTIONS, "deducing %S = %d from (- %S -).\n", identifier, val, UO);
	if (active) RTUseOptions__define_config_constant(identifier, val);
	rv = TRUE;

}
#line 487 "inform7/runtime-module/Chapter 3/Use Options.w"

	Regexp__dispose_of(&mr);
	return rv;
}

#line 17 "inform7/runtime-module/Chapter 4/Enclosures.w"
inter_name *Enclosures__new_iname(int hap, int hl) {
	package_request *PR = HierarchyLocations__attach_new_package(
		Emit__tree(), NULL, Emit__current_enclosure(), hap);
	return Hierarchy__make_iname_in(hl, PR);
}

#line 56 "inform7/runtime-module/Chapter 4/Enclosures.w"
inter_name *Enclosures__new_small_block_for_constant(void) {
	return Enclosures__new_iname(BLOCK_CONSTANTS_HAP, BLOCK_CONSTANT_HL);
}

#line 43 "inform7/runtime-module/Chapter 4/List Literals.w"
packaging_state ListLiterals__begin_large_block(inter_name *iname, kind *list_kind,
	int no_entries) {
	packaging_state save = EmitArrays__begin_word(iname, K_value);
	TheHeap__emit_block_value_header(list_kind, TRUE, no_entries + 2);
	RTKindIDs__strong_ID_array_entry(Kinds__unary_construction_material(list_kind));
	EmitArrays__numeric_entry((inter_ti) no_entries);
	return save;
}

#line 52 "inform7/runtime-module/Chapter 4/List Literals.w"
void ListLiterals__end_large_block(packaging_state save) {
	EmitArrays__end(save);
}

#line 59 "inform7/runtime-module/Chapter 4/List Literals.w"
inter_name *ListLiterals__small_block(inter_name *large_block) {
	inter_name *N = Enclosures__new_small_block_for_constant();
	packaging_state save = EmitArrays__begin_unchecked(N);
	EmitArrays__iname_entry(large_block);
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
	return N;
}

#line 88 "inform7/runtime-module/Chapter 4/List Literals.w"
void ListLiterals__default_large_block(inter_name *iname, kind *list_kind) {
	packaging_state save = ListLiterals__begin_large_block(iname, list_kind, 0);
	ListLiterals__end_large_block(save);
}

#line 104 "inform7/runtime-module/Chapter 4/List Literals.w"
inter_name *ListLiterals__compile_literal_list(literal_list *ll) {
	Lists__kind_of_ll(ll, FALSE);
	return ListLiterals__small_block(ListLiterals__large_block_iname(ll));
}

#line 109 "inform7/runtime-module/Chapter 4/List Literals.w"
inter_name *ListLiterals__large_block_iname(literal_list *ll) {
	if (ll->ll_iname == NULL) {
		ll->ll_iname = Enclosures__new_iname(LITERALS_HAP, LIST_LITERAL_HL);
		text_stream *desc = Str__new();
		WRITE_TO(desc, "list literal '%W'", ll->unbraced_text);
		Sequence__queue_at(&ListLiterals__compilation_agent,
			STORE_POINTER_literal_list(ll), desc, ll->list_text);
	}
	return ll->ll_iname;
}

#line 124 "inform7/runtime-module/Chapter 4/List Literals.w"
void ListLiterals__compilation_agent(compilation_subtask *t) {
	literal_list *ll = RETRIEVE_POINTER_literal_list(t->data);
	if (ll->ll_iname) {
		Lists__kind_of_ll(ll, TRUE);
		if (problem_count == 0) 
{
#line 133 "inform7/runtime-module/Chapter 4/List Literals.w"
	llist_entry *lle;
	int n = 0;
	for (lle = ll->first_llist_entry; lle; lle = lle->next_llist_entry) n++;
	packaging_state save =
		ListLiterals__begin_large_block(ll->ll_iname, Lists__kind_of_ll(ll, FALSE), n);
	for (lle = ll->first_llist_entry; lle; lle = lle->next_llist_entry)
		CompileValues__to_array_entry_of_kind(
			lle->llist_entry_value, ll->entry_kind);
	ListLiterals__end_large_block(save);

}
#line 128 "inform7/runtime-module/Chapter 4/List Literals.w"
;
	}
}

#line 151 "inform7/runtime-module/Chapter 4/List Literals.w"
int ListLiterals__extent_of_instance_list(kind *K) {
	if (Kinds__Behaviour__is_an_enumeration(K)) return RTKindConstructors__enumeration_size(K);
	if (Kinds__Behaviour__is_subkind_of_object(K)) return Instances__count(K);
	return -1;
}

#line 160 "inform7/runtime-module/Chapter 4/List Literals.w"
inter_name *ListLiterals__get_instance_list(kind *K) {
	int N = ListLiterals__extent_of_instance_list(K);
	if (N < 0) return NULL;
	inter_name *large_block_iname = RTKindConstructors__list_iname(Kinds__get_construct(K));
	if (large_block_iname == NULL) {
		large_block_iname =
			Hierarchy__make_iname_in(INSTANCE_LIST_HL, RTKindConstructors__kind_package(K));
		packaging_state save = ListLiterals__begin_large_block(
			large_block_iname, Kinds__unary_con(CON_list_of, K), N);
		if (Kinds__Behaviour__is_an_enumeration(K)) RTKindConstructors__make_enumeration_entries(K);
		if (Kinds__Behaviour__is_subkind_of_object(K)) 
{
#line 181 "inform7/runtime-module/Chapter 4/List Literals.w"
	instance *I = InstanceCounting__next_in_IK_sequence(NULL, K);
	while (I) {
		EmitArrays__iname_entry(RTInstances__value_iname(I));
		I = InstanceCounting__next_in_IK_sequence(I, K);
	}

}
#line 170 "inform7/runtime-module/Chapter 4/List Literals.w"
;
		ListLiterals__end_large_block(save);
		RTKindConstructors__set_list_iname(Kinds__get_construct(K), large_block_iname);
	}
	return ListLiterals__small_block(large_block_iname);
}

#line 43 "inform7/runtime-module/Chapter 4/Text Literals.w"
inter_name *TextLiterals__small_block(inter_name *content) {
	inter_name *small_block = Enclosures__new_small_block_for_constant();
	TextLiterals__compile_SB_array(small_block, content, FALSE);
	return small_block;
}

#line 49 "inform7/runtime-module/Chapter 4/Text Literals.w"
void TextLiterals__compile_SB_array(inter_name *at, inter_name *content, int perishable) {
	packaging_state save = EmitArrays__begin_unchecked(at);
	if (perishable)
		EmitArrays__iname_entry(Hierarchy__find(CONSTANT_PERISHABLE_TEXT_STORAGE_HL));
	else
		EmitArrays__iname_entry(Hierarchy__find(CONSTANT_PACKED_TEXT_STORAGE_HL));
	EmitArrays__iname_entry(content);
	EmitArrays__end(save);
}

#line 59 "inform7/runtime-module/Chapter 4/Text Literals.w"
inter_name *TextLiterals__long_block(inter_name *at, text_stream *whatever) {
	packaging_state save = EmitArrays__begin_unchecked(at);
	TheHeap__emit_block_value_header(K_text, TRUE, Str__len(whatever) + 1);
	for (int i=0; i<Str__len(whatever); i++)
		EmitArrays__numeric_entry(Str__get_at(whatever, i));
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);

	inter_name *small_block = Enclosures__new_small_block_for_constant();
	save = EmitArrays__begin_unchecked(small_block);
	EmitArrays__iname_entry(Hierarchy__find(CONSTANT_UNPACKED_TEXT_STORAGE_HL));
	EmitArrays__iname_entry(at);
	EmitArrays__end(save);

	return small_block;
}

#line 80 "inform7/runtime-module/Chapter 4/Text Literals.w"
inter_name *TextLiterals__default_text(void) {
	return TextLiterals__small_block(Hierarchy__find(EMPTY_TEXT_PACKED_HL));
}

#line 90 "inform7/runtime-module/Chapter 4/Text Literals.w"
int wn_quote_suppressed = -1;
void TextLiterals__suppress_quote_expansion(wording W) {
	wn_quote_suppressed = Wordings__first_wn(W);
}
int TextLiterals__suppressing_on(wording W) {
	if ((wn_quote_suppressed >= 0) &&
		(Wordings__first_wn(W) == wn_quote_suppressed)) return TRUE;
	return FALSE;
}

#line 107 "inform7/runtime-module/Chapter 4/Text Literals.w"
inter_name *TextLiterals__to_value(wording W) {
	return TextLiterals__to_value_inner(W, FALSE);
}

#line 111 "inform7/runtime-module/Chapter 4/Text Literals.w"
inter_name *TextLiterals__to_value_unescaped(wording W) {
	return TextLiterals__to_value_inner(W, TRUE);
}

#line 115 "inform7/runtime-module/Chapter 4/Text Literals.w"
inter_name *TextLiterals__to_value_inner(wording W, int unesc) {
	int w1 = Wordings__first_wn(W);
	if (Wide__cmp(Lexer__word_text(w1), U"\"\"") == 0)
		return TextLiterals__default_text();

	int unpacked = TRUE;
	if (TargetVMs__is_16_bit(Task__vm())) unpacked = FALSE;
	int lit = TEXT_LITERAL_HL;
	if (unpacked) lit = UTEXT_LITERAL_HL;

	inter_name *content_iname = Enclosures__new_iname(LITERALS_HAP, lit);
	if (Task__wraps_existing_storyfile()) {
		Emit__text_constant_literal(content_iname, TL_IS_8520);
		return TextLiterals__small_block(content_iname);
	} else {
		TEMPORARY_TEXT(TLT)
		int options = CT_DEQUOTE;
		if (TextLiterals__suppressing_on(W) == FALSE) {
			if (unesc == FALSE) options += CT_EXPAND_APOSTROPHES;
			if (RTBibliographicData__in_bibliographic_mode()) {
				options += CT_RECOGNISE_APOSTROPHE_SUBSTITUTION;
				options += CT_RECOGNISE_UNICODE_SUBSTITUTION;
			}
		}
		if (unpacked) TranscodeText__from_wide_string_for_emission(TLT, Lexer__word_text(w1));
		else TranscodeText__from_wide_string(TLT, Lexer__word_text(w1), options);
		inter_name *result = NULL;
		if (unpacked) {
			result = TextLiterals__long_block(content_iname, TLT);
		} else {
			Emit__text_constant_literal(content_iname, TLT);
			result = TextLiterals__small_block(content_iname);
		}
		DISCARD_TEXT(TLT)
		return result;
	}
}

#line 67 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
void TextSubstitutions__compile_value(inter_name *at, inter_name *fn,
	int makes_local_references) {
	if (makes_local_references)
		TextLiterals__compile_SB_array(at, fn, TRUE);
	else
		TextLiterals__compile_SB_array(at, fn, FALSE);
}

#line 87 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
void TextSubstitutions__text_substitution_cue(value_holster *VH, wording W) {
	text_substitution *ts = NULL;
	switch (VH->vhmode_wanted) {
		case INTER_VAL_VHMODE: 
{
#line 100 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	stack_frame *frame = NULL;
	if (rule_to_which_this_is_a_response) {
		
{
#line 126 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	ts = TextSubstitutions__new_text_substitution(W, frame,
		rule_to_which_this_is_a_response, response_marker_within_that_rule);

}
#line 102 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
;
		inter_name *tin = TextSubstitutions__value_iname(ts);
		EmitCode__val_iname(K_value, tin);
	} else {
		if (frame == NULL) frame = Frames__current_stack_frame();
		int downs = LocalParking__park(frame, NULL);
		frame = Frames__boxed_frame(frame);
		
{
#line 126 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	ts = TextSubstitutions__new_text_substitution(W, frame,
		rule_to_which_this_is_a_response, response_marker_within_that_rule);

}
#line 109 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
;
		inter_name *tin = TextSubstitutions__value_iname(ts);
		EmitCode__call(Hierarchy__find(TEXT_TY_EXPANDIFPERISHABLE_HL));
		EmitCode__down();
			Frames__emit_new_local_value(K_text);
			EmitCode__val_iname(K_value, tin);
		EmitCode__up();
		while (downs > 0) { EmitCode__up(); downs--; }
	}

}
#line 90 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
; break;
		case INTER_DATA_VHMODE: 
{
#line 120 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	stack_frame *frame = NULL;
	
{
#line 126 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	ts = TextSubstitutions__new_text_substitution(W, frame,
		rule_to_which_this_is_a_response, response_marker_within_that_rule);

}
#line 121 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
;
	inter_name *tin = TextSubstitutions__value_iname(ts);
	Emit__holster_iname(VH, tin);

}
#line 91 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
; break;
		default: internal_error("cue in void context");
	}
}

#line 157 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
inter_name *TextSubstitutions__value_iname(text_substitution *ts) {
	return ts->ts_value_iname;
}

#line 161 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
inter_name *TextSubstitutions__function_iname(text_substitution *ts) {
	return ts->ts_function_iname;
}

#line 169 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
text_substitution *TextSubstitutions__new_text_substitution(wording W,
	stack_frame *frame, rule *R, int marker) {

	text_substitution *ts = CREATE(text_substitution);
	ts->unsubstituted_text = Wordings__first_word(W);
	ts->sentence_using_this = current_sentence;
	ts->using_frame = NULL;
	if (R == NULL) {
		stack_frame new_frame = Frames__new();
		ts->using_frame = Frames__boxed_frame(&new_frame);
		if (frame) LocalVariableSlates__append(ts->using_frame, frame);
	}
	ts->responding_to_rule = R;
	ts->responding_to_marker = marker;
	ts->tr_done_already = FALSE;

	ts->local_names_existed_at_usage_time = FALSE;
	if ((Functions__defn_being_compiled()) &&
		(LocalVariableSlates__size(Frames__current_stack_frame()) > 0))
		ts->local_names_existed_at_usage_time = TRUE;

	package_request *P = Emit__current_enclosure();
	if (R) P = RTRules__package(R);
	package_request *PR = Hierarchy__package_within(LITERALS_HAP, P);
	ts->ts_value_iname = Hierarchy__make_iname_in(TEXT_SUBSTITUTION_HL, PR);
	ts->ts_function_iname = Hierarchy__make_iname_in(TEXT_SUBSTITUTION_FN_HL, PR);

	ts->owning_point = current_sentence;
	id_body *idb = Functions__defn_being_compiled();
	if (idb) ts->owning_point = idb->head_of_defn->at;

	text_stream *desc = Str__new();
	WRITE_TO(desc, "text substitution '%W'", W);
	Sequence__queue(&TextSubstitutions__compilation_agent,
		STORE_POINTER_text_substitution(ts), desc);

	LOGIF(TEXT_SUBSTITUTIONS, "Requesting text routine %d for %W, R = %d\n",
		ts->allocation_id, W, (R)?(R->allocation_id):(-1));
	return ts;
}

#line 215 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
int compiling_text_routines_mode = FALSE; 
void TextSubstitutions__compilation_agent(compilation_subtask *t) {
	text_substitution *ts = RETRIEVE_POINTER_text_substitution(t->data);
	int save = compiling_text_routines_mode;
	compiling_text_routines_mode = TRUE;
	int makes_local_refs = TextSubstitutions__compile_function(ts);
	TextSubstitutions__compile_value(ts->ts_value_iname,
		ts->ts_function_iname, makes_local_refs);
	compiling_text_routines_mode = save;
}

#line 226 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
int TextSubstitutions__currently_compiling(void) {
	return compiling_text_routines_mode;
}

#line 234 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
text_substitution *current_ts_being_compiled = NULL;
int TextSubstitutions__compile_function(text_substitution *ts) {
	LOGIF(TEXT_SUBSTITUTIONS, "Compiling text routine %d %W\n", ts->allocation_id,
		ts->unsubstituted_text);

	current_ts_being_compiled = ts;
	packaging_state save = Functions__begin(ts->ts_function_iname);
	stack_frame *frame = NULL;
	
{
#line 257 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	frame = Responses__frame_for_response(ts->responding_to_rule, ts->responding_to_marker);
	if (frame == NULL) frame = ts->using_frame;
	if (frame) LocalVariableSlates__append(Frames__current_stack_frame(), frame);

}
#line 242 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
;

	LocalVariables__monitor_local_parsing(Frames__current_stack_frame());
	
{
#line 265 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	if (TargetVMs__debug_enabled(Task__vm())) {
		EmitCode__inv(IFDEBUG_BIP);
		EmitCode__down();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_number,
						Hierarchy__find(SUPPRESS_TEXT_SUBSTITUTION_HL));
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(PRINT_BIP);
						EmitCode__down();
							TEMPORARY_TEXT(S)
							WRITE_TO(S, "%W", ts->unsubstituted_text);
							EmitCode__val_text(S);
							DISCARD_TEXT(S)
						EmitCode__up();
						EmitCode__rtrue();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 245 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
;
	
{
#line 295 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	parse_node *ts_code_block = Node__new(IMPERATIVE_NT);
	CompilationUnits__assign_to_same_unit(ts_code_block, ts->owning_point);
	ts_code_block->next = Node__new(UNKNOWN_NT);
	Node__set_text(ts_code_block->next, ts->unsubstituted_text);
	Annotations__write_int(ts_code_block->next, from_text_substitution_ANNOT, TRUE);
	ImperativeSubtrees__accept(ts_code_block);

	CompileBlocksAndLines__full_definition_body(0, ts_code_block->down, FALSE);

	EmitCode__rtrue();

}
#line 246 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
;
	int makes_local_references =
		LocalVariables__local_parsed_recently(Frames__current_stack_frame());
	if (makes_local_references) 
{
#line 313 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
	Produce__push_new_code_position(Emit__tree(),
		Produce__function_body_start_bookmark(Emit__tree()));
	local_parking_lot *lot =
		Responses__parking_lot(ts->responding_to_rule, ts->responding_to_marker);
	LocalParking__retrieve(frame, lot);
	Produce__pop_code_position(Emit__tree());

}
#line 249 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
;

	Functions__end(save);
	current_ts_being_compiled = NULL;
	return makes_local_references;
}

#line 327 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
int it_is_not_worth_adding = FALSE; 

#line 329 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
int TextSubstitutions__is_it_worth_adding(void) {
	return it_is_not_worth_adding;
}
void TextSubstitutions__it_is_worth_adding(void) {
	it_is_not_worth_adding = FALSE;
}
void TextSubstitutions__it_is_not_worth_adding(void) {
	it_is_not_worth_adding = TRUE;
}

#line 340 "inform7/runtime-module/Chapter 4/Text Substitutions.w"
void TextSubstitutions__append_text_substitution_proviso(void) {
	if (it_is_not_worth_adding) return;
	if (compiling_text_routines_mode == FALSE) return;
	if ((current_ts_being_compiled) &&
		(current_ts_being_compiled->local_names_existed_at_usage_time)) {
		Frames__log(Frames__current_stack_frame());
		Problems__quote_wording(9, current_ts_being_compiled->unsubstituted_text);
		Problems__issue_problem_segment(
			" %PIt may be worth adding that this problem arose in text "
			"which both contains substitutions and is also being used as "
			"a value - being put into a variable, or used as one of the "
			"ingredients in a phrase other than 'say'. Because that means "
			"it needs to be used in places outside its immediate context, "
			"it is not allowed to refer to any 'let' values or phrase "
			"options - those are temporary things, long gone by the time it "
			"would need to be printed.");
	}
}

#line 75 "inform7/runtime-module/Chapter 4/Responses.w"
response_message *Responses__response_cue(rule *R, int marker, wording W, stack_frame *frame) {
	response_message *resp = CREATE(response_message);
	resp->original_stack_frame = frame;
	resp->the_rule = R;
	resp->the_marker = marker;
	resp->launcher_compiled = FALSE;
	resp->via_Inter_routine_compiled = FALSE;

	package_request *PR = Hierarchy__package_within(RESPONSES_HAP, RTRules__package(R));
	resp->constant_iname = Hierarchy__make_iname_in(AS_CONSTANT_HL, PR);
	resp->value_iname = Hierarchy__make_iname_in(AS_BLOCK_CONSTANT_HL, PR);
	resp->parking_iname = Hierarchy__make_iname_in(PARKING_ARRAY_HL, PR);
	resp->parking_lot = NULL;
	resp->launcher_iname = Hierarchy__make_iname_in(LAUNCHER_HL, PR);
	resp->value_md_iname = Hierarchy__make_iname_in(RESP_VALUE_MD_HL, PR);
	resp->rule_md_iname = Hierarchy__make_iname_in(RULE_MD_HL, PR);
	resp->marker_md_iname = Hierarchy__make_iname_in(MARKER_MD_HL, PR);
	resp->index_text_md_iname = Hierarchy__make_iname_in(INDEX_TEXT_MD_HL, PR);
	resp->group_md_iname = Hierarchy__make_iname_in(GROUP_HL, PR);

	Rules__set_response(R, marker, resp);

	wording RW = Rules__get_response_replacement_wording(R, marker);
	if (Wordings__nonempty(RW)) W = RW;
	resp->the_ts = TextSubstitutions__new_text_substitution(W, frame, R, marker);
	TextSubstitutions__value_iname(resp->the_ts);

	text_stream *desc = Str__new();
	WRITE_TO(desc, "response (%c) to '%W'", 'A'+marker, R->name);
	Sequence__queue(&Responses__compilation_agent, STORE_POINTER_response_message(resp), desc);
	return resp;
}

#line 111 "inform7/runtime-module/Chapter 4/Responses.w"
inter_name *Responses__response_launcher_iname(response_message *resp) {
	return resp->value_iname;
}

#line 115 "inform7/runtime-module/Chapter 4/Responses.w"
inter_name *Responses__response_constant_iname(rule *R, int marker) {
	response_message *resp = Rules__get_response(R, marker);
	if (resp == NULL) return NULL;
	if (resp->constant_iname == NULL) internal_error("no response value");
	return resp->constant_iname;
}

#line 128 "inform7/runtime-module/Chapter 4/Responses.w"
inter_name *Responses__future_constant_iname(rule *R, int marker) {
	inter_name *iname = Responses__response_constant_iname(R, marker);
	if (iname) return iname;
	package_request *PR =
		Hierarchy__package_within(DEFERRED_RESPONSES_HAP, RTRules__package(R));
	iname = Hierarchy__make_iname_in(DEF_RESPONSE_ID_HL, PR);
	deferred_response_iname *def;
	LOOP_OVER(def, deferred_response_iname)
		if ((R == def->R) && (marker == def->marker))
			return def->deferred_iname;
	def = CREATE(deferred_response_iname);
	def->R = R; def->marker = marker;
	def->deferred_iname = iname;
	return iname;
}

#line 144 "inform7/runtime-module/Chapter 4/Responses.w"
void Responses__declare_deferred_inames(void) {
	deferred_response_iname *def;
	LOOP_OVER(def, deferred_response_iname) {
		inter_name *true_iname = Responses__response_constant_iname(def->R, def->marker);
		if (true_iname) {
			Emit__iname_constant(def->deferred_iname, K_value, true_iname);
		}
	}
}

#line 154 "inform7/runtime-module/Chapter 4/Responses.w"
local_parking_lot *Responses__enable_private_parking(rule *R, int marker) {
	response_message *resp = Rules__get_response(R, marker);
	if (resp) {
		if (resp->parking_lot == NULL)
			resp->parking_lot = LocalParking__new_lot(resp->parking_iname);
		return resp->parking_lot;
	}
	return NULL;
}

#line 164 "inform7/runtime-module/Chapter 4/Responses.w"
local_parking_lot *Responses__parking_lot(rule *R, int marker) {
	response_message *resp = Rules__get_response(R, marker);
	if (resp == NULL) return NULL;
	return resp->parking_lot;
}

#line 170 "inform7/runtime-module/Chapter 4/Responses.w"
stack_frame *Responses__frame_for_response(rule *R, int marker) {
	response_message *resp = Rules__get_response(R, marker);
	if (resp == NULL) return NULL;
	return resp->original_stack_frame;
}

#line 193 "inform7/runtime-module/Chapter 4/Responses.w"
void Responses__set_via_source_text(value_holster *VH, rule *R, int marker, wording SW) {
	stack_frame *frame = Frames__current_stack_frame();
	response_message *resp =
		Responses__response_cue(R, marker, SW, Frames__boxed_frame(frame));
	int downs = LocalParking__park_with_private_lot(frame, R, marker);
	EmitCode__val_iname(K_value, Responses__response_launcher_iname(resp));
	while (downs > 0) { EmitCode__up(); downs--; }
}

#line 214 "inform7/runtime-module/Chapter 4/Responses.w"
void Responses__set_via_translation(rule *R, int marker, wording SW) {
	response_message *resp = Responses__response_cue(R, marker, SW, NULL);
	text_stream *desc = Str__new();
	WRITE_TO(desc, "Inter response agent function for '%W'", R->name);
	Sequence__queue(&Responses__via_Inter_compilation_agent,
		STORE_POINTER_response_message(resp), desc);
}

#line 237 "inform7/runtime-module/Chapter 4/Responses.w"
void Responses__compilation_agent(compilation_subtask *t) {
	response_message *resp = RETRIEVE_POINTER_response_message(t->data);
	text_substitution *ts = resp->the_ts;
	inter_name *ts_value_iname = TextSubstitutions__value_iname(ts);
	inter_name *rc_iname =
		Responses__response_constant_iname(resp->the_rule, resp->the_marker);
	Emit__numeric_constant(rc_iname, 0);

	Emit__iname_constant(resp->value_md_iname, K_value, ts_value_iname);
	Emit__iname_constant(resp->rule_md_iname, K_value, RTRules__iname(resp->the_rule));
	Emit__numeric_constant(resp->marker_md_iname, (inter_ti) resp->the_marker);
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%+W", resp->the_ts->unsubstituted_text);
	Emit__text_constant(resp->index_text_md_iname, T);
	DISCARD_TEXT(T)
	inform_extension *E = Extensions__corresponding_to(
		Lexer__file_of_origin(Wordings__first_wn(resp->the_rule->name)));
	TEMPORARY_TEXT(QT)
	if (E) WRITE_TO(QT, "%<X", E->as_copy->edition->work);
	else WRITE_TO(QT, "source text");
	EmitArrays__text_entry(QT);
	Emit__text_constant(resp->group_md_iname, QT);
	DISCARD_TEXT(QT)

	TextLiterals__compile_SB_array(resp->value_iname, resp->launcher_iname, FALSE);

	packaging_state save = Functions__begin(resp->launcher_iname);

	inter_name *iname = Responses__response_constant_iname(
		resp->the_rule, resp->the_marker);

	inter_name *rname = Hierarchy__find(RESPONSEVIAACTIVITY_HL);
	EmitCode__call(rname);
	EmitCode__down();
	EmitCode__val_iname(K_value, iname);
	EmitCode__up();

	Functions__end(save);
}

#line 302 "inform7/runtime-module/Chapter 4/Responses.w"
void Responses__via_Inter_compilation_agent(compilation_subtask *t) {
	response_message *resp = RETRIEVE_POINTER_response_message(t->data);
	if (resp->via_Inter_routine_compiled == FALSE) {
		response_message *r2;
		LOOP_OVER(r2, response_message)
			if (r2->the_rule == resp->the_rule)
				r2->via_Inter_routine_compiled = TRUE;
		
{
#line 314 "inform7/runtime-module/Chapter 4/Responses.w"
	inter_name *responder_iname = RTRules__response_handler_iname(resp->the_rule);
	packaging_state save = Functions__begin(responder_iname);
	inter_symbol *code_s = LocalVariables__new_other_as_symbol(TL_IS_8521);
	inter_symbol *val_s = LocalVariables__new_other_as_symbol(TL_IS_8522);
	inter_symbol *val2_s = LocalVariables__new_other_as_symbol(TL_IS_8523);
	inter_symbol *s_s = LocalVariables__new_internal_as_symbol(TL_IS_8524);
	inter_symbol *s2_s = LocalVariables__new_internal_as_symbol(TL_IS_8525);
	inter_symbol *s3_s = LocalVariables__new_internal_as_symbol(TL_IS_8526);
	inter_symbol *str_s = LocalVariables__new_internal_as_symbol(TL_IS_8527);
	inter_symbol *f_s = LocalVariables__new_internal_as_symbol(TL_IS_8528);

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__inv(GE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, code_s);
				EmitCode__val_number((inter_ti) 'a');
			EmitCode__up();
			EmitCode__inv(LE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, code_s);
				EmitCode__val_number((inter_ti) 'z');
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, f_s);
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, code_s);
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, code_s);
					EmitCode__val_number((inter_ti) ('a'-'A'));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, s_s);
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, s2_s);
		EmitCode__val_iname(K_value, Hierarchy__find(SECOND_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, s3_s);
		EmitCode__val_iname(K_object, Hierarchy__find(PARSED_NUMBER_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_symbol(K_value, val_s);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_symbol(K_value, val2_s);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(PARSED_NUMBER_HL));
		EmitCode__val_symbol(K_value, val_s);
	EmitCode__up();

	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, code_s);
		EmitCode__code();
		EmitCode__down();
			response_message *r2;
			LOOP_OVER(r2, response_message) {
				if (r2->the_rule == resp->the_rule) {
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) ('A' + r2->the_marker));
						EmitCode__code();
						EmitCode__down();
							EmitCode__inv(STORE_BIP);
							EmitCode__down();
								EmitCode__ref_symbol(K_value, str_s);
								EmitCode__val_iname(K_value, r2->value_iname);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				}
			}
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, str_s);
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, f_s);
				EmitCode__val_false();
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__call(Hierarchy__find(TEXT_TY_SAY_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, str_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_symbol(K_value, s_s);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_symbol(K_value, s2_s);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(PARSED_NUMBER_HL));
		EmitCode__val_symbol(K_value, s3_s);
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, str_s);
	EmitCode__up();

	Functions__end(save);

}
#line 309 "inform7/runtime-module/Chapter 4/Responses.w"
;
	}
}

#line 20 "inform7/runtime-module/Chapter 4/Box Quotations.w"
void BoxQuotations__new(value_holster *VH, wording W) {
	box_quotation *bq = CREATE(box_quotation);
	bq->function_iname = Enclosures__new_iname(BOX_QUOTATIONS_HAP, BOX_QUOTATION_FN_HL);
	bq->seen_flag_iname = Enclosures__new_iname(BOX_QUOTATIONS_HAP, BOX_FLAG_HL);
	bq->function_compiled = FALSE;
	bq->content = Str__new();
	TranscodeText__bq_from_wide_string(bq->content, Lexer__word_text(Wordings__first_wn(W)));
	if (Str__len(bq->content) == 0)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_EmptyQuotationBox),
			"a boxed quotation can't be empty",
			"though I suppose you could make it consist of just a few spaces "
			"to get a similar effect if you really needed to.");
	text_stream *desc = Str__new();
	WRITE_TO(desc, "box quotation '%W'", W);
	Sequence__queue(&BoxQuotations__compilation_agent, STORE_POINTER_box_quotation(bq), desc);
	if (VH) Emit__holster_iname(VH, bq->function_iname);
}

#line 56 "inform7/runtime-module/Chapter 4/Box Quotations.w"
void BoxQuotations__compilation_agent(compilation_subtask *t) {
	box_quotation *bq = RETRIEVE_POINTER_box_quotation(t->data);
	packaging_state save = EmitArrays__begin_word(bq->seen_flag_iname, K_number);
	EmitArrays__numeric_entry(0);
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);

	save = Functions__begin(bq->function_iname);
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, bq->seen_flag_iname);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__reference();
				EmitCode__down();
					EmitCode__inv(LOOKUP_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, bq->seen_flag_iname);
						EmitCode__val_number(0);
					EmitCode__up();
				EmitCode__up();
				EmitCode__val_number(1);
			EmitCode__up();
			EmitCode__inv(BOX_BIP);
			EmitCode__down();
				EmitCode__val_text(bq->content);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	Functions__end(save);
}

#line 23 "inform7/runtime-module/Chapter 4/Relation Literals.w"
inter_name *RelationLiterals__default(kind *K) {
	inter_name *small_block = Enclosures__new_small_block_for_constant();
	packaging_state save = EmitArrays__begin_unchecked(small_block);
	TheHeap__emit_block_value_header(K, FALSE, 34);
	EmitArrays__null_entry();
	EmitArrays__null_entry();
	TEMPORARY_TEXT(DVT)
	WRITE_TO(DVT, "anonymous "); Kinds__Textual__write(DVT, K);
	EmitArrays__text_entry(DVT);
	DISCARD_TEXT(DVT)

	EmitArrays__iname_entry(Hierarchy__find(TTF_SUM_HL));
	EmitArrays__numeric_entry(7);
	RTKindIDs__strong_ID_array_entry(K);
	kind *EK = Kinds__unary_construction_material(K);
	if (Kinds__Behaviour__uses_block_values(EK))
		EmitArrays__iname_entry(Hierarchy__find(HASHLISTRELATIONHANDLER_HL));
	else
		EmitArrays__iname_entry(Hierarchy__find(DOUBLEHASHSETRELATIONHANDLER_HL));

	EmitArrays__text_entry(TL_IS_8529);

	EmitArrays__numeric_entry(0);
	EmitArrays__numeric_entry(0);
	for (int i=0; i<24; i++) EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
	return small_block;
}

#line 34 "inform7/runtime-module/Chapter 4/Stored Action Literals.w"
inter_name *StoredActionLiterals__default(void) {
	inter_name *small_block = Enclosures__new_small_block_for_constant();
	packaging_state save = EmitArrays__begin_unchecked(small_block);
	TheHeap__emit_block_value_header(K_stored_action, FALSE, 6);
	EmitArrays__iname_entry(RTActions__double_sharp(ActionsPlugin__default_action_name()));
	EmitArrays__numeric_entry(0);
	EmitArrays__numeric_entry(0);
	EmitArrays__iname_entry(RTInstances__value_iname(I_yourself));
	EmitArrays__numeric_entry(0);
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
	return small_block;
}

#line 48 "inform7/runtime-module/Chapter 4/Stored Action Literals.w"
inter_name *StoredActionLiterals__small_block(explicit_action *ea) {
	if (K_stored_action == NULL) internal_error("no stored action kind exists");
	inter_name *small_block = Enclosures__new_small_block_for_constant();
	packaging_state save = EmitArrays__begin_unchecked(small_block);

	TheHeap__emit_block_value_header(K_stored_action, FALSE, 6);
	action_name *an = ea->action;
	EmitArrays__iname_entry(RTActions__double_sharp(an));

	int request_bits = (ea->request)?1:0;
	if (ea->first_noun) {
		if ((K_understanding) &&
			(Rvalues__is_CONSTANT_of_kind(ea->first_noun, K_understanding))) {
			request_bits = request_bits | 16;
			TEMPORARY_TEXT(BC)
			inter_name *iname = TextLiterals__to_value(Node__get_text(ea->first_noun));
			EmitArrays__iname_entry(iname);
			DISCARD_TEXT(BC)
		} else CompileValues__to_array_entry(ea->first_noun);
	} else {
		EmitArrays__numeric_entry(0);
	}
	if (ea->second_noun) {
		if ((K_understanding) &&
			(Rvalues__is_CONSTANT_of_kind(ea->second_noun, K_understanding))) {
			request_bits = request_bits | 32;
			inter_name *iname = TextLiterals__to_value(Node__get_text(ea->second_noun));
			EmitArrays__iname_entry(iname);
		} else CompileValues__to_array_entry(ea->second_noun);
	} else {
		EmitArrays__numeric_entry(0);
	}
	if (ea->actor) {
		CompileValues__to_array_entry(ea->actor);
	} else
		EmitArrays__iname_entry(RTInstances__value_iname(I_yourself));
	EmitArrays__numeric_entry((inter_ti) request_bits);
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
	return small_block;
}

#line 29 "inform7/runtime-module/Chapter 4/Version Number Literals.w"
inter_name *VersionNumberLiterals__default(void) {
	inter_name *small_block = Enclosures__new_small_block_for_constant();
	packaging_state save = EmitArrays__begin_unchecked(small_block);
	TheHeap__emit_block_value_header(K_version_number, FALSE, 3);
	EmitArrays__numeric_entry(0);
	EmitArrays__numeric_entry(0);
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
	return small_block;
}

#line 40 "inform7/runtime-module/Chapter 4/Version Number Literals.w"
inter_name *VersionNumberLiterals__small_block(semantic_version_number V) {
	if (K_version_number == NULL) internal_error("no version number kind exists");
	inter_name *small_block = Enclosures__new_small_block_for_constant();
	packaging_state save = EmitArrays__begin_unchecked(small_block);

	TheHeap__emit_block_value_header(K_version_number, FALSE, 3);
	for (int s=0; s<3; s++) {
		int v = V.version_numbers[s];
		if (v != -1) EmitArrays__numeric_entry((inter_ti) v);
		else EmitArrays__numeric_entry(0);
	}
	EmitArrays__end(save);
	return small_block;
}

#line 62 "inform7/runtime-module/Chapter 4/Group Together.w"
inter_name *GroupTogether__new(int include_articles) {
	group_together_function *gtf = CREATE(group_together_function);
	gtf->printing_fn_iname =
		Enclosures__new_iname(GROUPS_TOGETHER_HAP, GROUP_TOGETHER_FN_HL);
	gtf->text_value_iname = TextLiterals__small_block(gtf->printing_fn_iname);
	gtf->articles_bit = include_articles;
	text_stream *desc = Str__new();
	WRITE_TO(desc, "group together '%n'", gtf->printing_fn_iname);
	Sequence__queue(&GroupTogether__compilation_agent,
		STORE_POINTER_group_together_function(gtf), desc);
	return gtf->text_value_iname;
}

#line 78 "inform7/runtime-module/Chapter 4/Group Together.w"
void GroupTogether__compilation_agent(compilation_subtask *t) {
	group_together_function *gtf = RETRIEVE_POINTER_group_together_function(t->data);
	packaging_state save = Functions__begin(gtf->printing_fn_iname);
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(INVENTORY_STAGE_HL));
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(SETBIT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(C_STYLE_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(ENGLISH_BIT_HL));
			EmitCode__up();
			if (!(gtf->articles_bit)) {
			EmitCode__inv(SETBIT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(C_STYLE_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(NOARTICLE_BIT_HL));
			EmitCode__up();
			}
			EmitCode__inv(CLEARBIT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(C_STYLE_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(NEWLINE_BIT_HL));
			EmitCode__up();
			EmitCode__inv(CLEARBIT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(C_STYLE_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(INDENT_BIT_HL));
			EmitCode__up();

		EmitCode__up();
	EmitCode__up();

	EmitCode__rfalse();
	Functions__end(save);
}

#line 27 "inform7/runtime-module/Chapter 4/Looping Over Scope.w"
loop_over_scope *LoopingOverScope__new(parse_node *what) {
	loop_over_scope *los = CREATE(loop_over_scope);
	los->what_to_find = Node__duplicate(what);
	if (Specifications__is_description(what)) {
		los->what_to_find->down = Node__duplicate(los->what_to_find->down);
		Descriptions__clear_calling(los->what_to_find);
	}
	los->los_iname = Enclosures__new_iname(LOOPS_OVER_SCOPE_HAP, LOOP_OVER_SCOPE_FN_HL);
	text_stream *desc = Str__new();
	WRITE_TO(desc, "loop over scope '%W'", Node__get_text(los->what_to_find));
	Sequence__queue(&LoopingOverScope__compilation_agent,
		STORE_POINTER_loop_over_scope(los), desc);
	return los;
}

#line 45 "inform7/runtime-module/Chapter 4/Looping Over Scope.w"
void LoopingOverScope__compilation_agent(compilation_subtask *t) {
	loop_over_scope *los = RETRIEVE_POINTER_loop_over_scope(t->data);
	packaging_state save = Functions__begin(los->los_iname);

	stack_frame *phsf = Frames__current_stack_frame();
	local_variable *it_lv = Frames__enable_it(phsf, EMPTY_WORDING, K_object);
	inter_symbol *it_s = LocalVariables__declare(it_lv);

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		CompileConditions__begin();
		if (los->what_to_find) {
			parse_node *lv_sp = Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, it_lv);
			RTActionPatterns__value_matches_specification(
				lv_sp, FALSE, los->what_to_find, K_object, FALSE);
		} else
			EmitCode__val_false();
		CompileConditions__end();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
				EmitCode__val_symbol(K_value, it_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	Functions__end(save);
}

#line 29 "inform7/runtime-module/Chapter 5/Activities.w"
activity_compilation_data RTActivities__new_compilation_data(activity *av, wording doc) {
	activity_compilation_data acd;
	acd.translated = FALSE;
	acd.translated_name = NULL;
	acd.av_package = Hierarchy__local_package(ACTIVITIES_HAP);
	acd.value_iname = Hierarchy__make_iname_with_memo(ACTIVITY_VALUE_HL, acd.av_package, av->name);
	acd.translated_iname = NULL;
	acd.variables_id = Hierarchy__make_iname_in(ACTIVITY_SHV_ID_HL, acd.av_package);
	acd.av_documentation_symbol = doc;
	acd.cross_references = NULL;
	return acd;
}

#line 45 "inform7/runtime-module/Chapter 5/Activities.w"
inter_name *RTActivities__iname(activity *av) {
	return av->compilation_data.value_iname;
}

#line 49 "inform7/runtime-module/Chapter 5/Activities.w"
inter_name *RTActivities__id_translated(activity *av) {
	if (Str__len(av->compilation_data.translated_name) == 0) return NULL;
	if (av->compilation_data.translated_iname == NULL) {
		av->compilation_data.translated_iname = InterNames__explicitly_named(
			av->compilation_data.translated_name, av->compilation_data.av_package);
		Hierarchy__make_available(av->compilation_data.translated_iname);
	}
	return av->compilation_data.translated_iname;
}

#line 62 "inform7/runtime-module/Chapter 5/Activities.w"
package_request *RTActivities__rulebook_package(activity *av, int N) {
	package_request *pack = av->compilation_data.av_package;
	switch (N) {
		case 0: return Hierarchy__make_package_in(ACTIVITY_BEFORE_RB_HL, pack);
		case 1: return Hierarchy__make_package_in(ACTIVITY_FOR_RB_HL,    pack);
		case 2: return Hierarchy__make_package_in(ACTIVITY_AFTER_RB_HL,  pack);
	}
	internal_error("bad activity rulebook");
	return NULL;
}

#line 74 "inform7/runtime-module/Chapter 5/Activities.w"
void RTActivities__annotate_list_for_cross_references(activity_list *avl, id_body *idb) {
	for (; avl; avl = avl->next)
		if (avl->activity) {
			activity *av = avl->activity;
			activity_crossref *acr = CREATE(activity_crossref);
			acr->next = av->compilation_data.cross_references;
			av->compilation_data.cross_references = acr;
			acr->rule_dependent = idb;
		}
}

#line 86 "inform7/runtime-module/Chapter 5/Activities.w"
void RTActivities__translate(activity *av, wording W) {
	if (av->compilation_data.translated) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatesActivityAlready),
			"this activity has already been translated",
			"so there must be some duplication somewhere.");
		return;
	}
	av->compilation_data.translated = TRUE;
	av->compilation_data.translated_name = Str__new();
	WRITE_TO(av->compilation_data.translated_name, "%N", Wordings__first_wn(W));
}

#line 102 "inform7/runtime-module/Chapter 5/Activities.w"
void RTActivities__compile(void) {
	activity *av;
	LOOP_OVER(av, activity) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "activity '%W'", av->name);
		Sequence__queue(&RTActivities__compilation_agent, STORE_POINTER_activity(av), desc);
	}
}

#line 119 "inform7/runtime-module/Chapter 5/Activities.w"
void RTActivities__compilation_agent(compilation_subtask *t) {
	activity *av = RETRIEVE_POINTER_activity(t->data);
	package_request *pack = av->compilation_data.av_package;
	inter_name *iname = Hierarchy__make_iname_in(ACTIVITY_ID_HL, pack);
	Emit__numeric_constant(iname, 0); 
	inter_name *translated = RTActivities__id_translated(av);
	if (translated) Emit__iname_constant(translated, K_value, iname);

	Emit__iname_constant(av->compilation_data.value_iname, K_value, iname);

	Hierarchy__apply_metadata_from_wording(pack, ACTIVITY_NAME_MD_HL, av->name);
	Hierarchy__apply_metadata_from_number(pack, ACTIVITY_AT_MD_HL,
		(inter_ti) Wordings__first_wn(av->name));

	Hierarchy__apply_metadata_from_iname(pack, ACTIVITY_BEFORE_MD_HL,
		RTRulebooks__id_iname(av->before_rules));
	Hierarchy__apply_metadata_from_iname(pack, ACTIVITY_FOR_MD_HL,
		RTRulebooks__id_iname(av->for_rules));
	Hierarchy__apply_metadata_from_iname(pack, ACTIVITY_AFTER_MD_HL,
		RTRulebooks__id_iname(av->after_rules));
	Hierarchy__apply_metadata_from_number(pack, ACTIVITY_UFA_MD_HL,
		(inter_ti) Activities__used_by_future_actions(av));
	Hierarchy__apply_metadata_from_number(pack, ACTIVITY_HID_MD_HL,
		(inter_ti) Activities__hide_in_debugging(av));

	int empty = TRUE;
	if (Rulebooks__is_empty(av->before_rules) == FALSE) empty = FALSE;
	if (Rulebooks__is_empty(av->for_rules) == FALSE) empty = FALSE;
	if (Rulebooks__is_empty(av->after_rules) == FALSE) empty = FALSE;
	Hierarchy__apply_metadata_from_number(pack, ACTIVITY_EMPTY_MD_HL,
		(inter_ti) empty);
	if (Wordings__nonempty(av->compilation_data.av_documentation_symbol))
		Hierarchy__apply_metadata_from_raw_wording(pack, ACTIVITY_DOCUMENTATION_MD_HL,
			Wordings__one_word(Wordings__first_wn(av->compilation_data.av_documentation_symbol)));

	if (SharedVariables__set_empty(av->activity_variables) == FALSE) {
		inter_name *iname = Hierarchy__make_iname_in(ACTIVITY_VARC_FN_HL, pack);
		RTSharedVariables__compile_creator_fn(av->activity_variables, iname);
		Hierarchy__apply_metadata_from_iname(pack, ACTIVITY_VAR_CREATOR_MD_HL, iname);
	}
	Emit__numeric_constant(av->compilation_data.variables_id, 0);

	activity_crossref *acr;
	for (acr = av->compilation_data.cross_references; acr; acr = acr->next) {
		id_body *idb = acr->rule_dependent;
		if ((ImperativeDefinitions__body_at(idb)) &&
			(Wordings__nonempty(Node__get_text(ImperativeDefinitions__body_at(idb))))) {
			package_request *EP =
				Hierarchy__package_within(ACTIVITY_XREFS_HAP, pack);
			Hierarchy__apply_metadata_from_raw_wording(EP, XREF_TEXT_MD_HL,
				Node__get_text(ImperativeDefinitions__body_at(idb)));
			Hierarchy__apply_metadata_from_number(EP, XREF_AT_MD_HL,
				(inter_ti) Wordings__first_wn(Node__get_text(ImperativeDefinitions__body_at(idb))));
		}
	}

	text_stream *marker = av->compilation_data.translated_name;
	if (Str__len(marker) > 0) Hierarchy__apply_metadata(pack, ACTIVITY_INDEX_ID_MD_HL, marker);
}

#line 27 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__initialise_compilation_data(adjective *adj, wording W) {
	adj->adjective_compilation.aph_package = Hierarchy__local_package(ADJECTIVES_HAP);
	adj->adjective_compilation.adaptive_printing_fn_iname =
		Hierarchy__make_iname_in(ADJECTIVE_HL, adj->adjective_compilation.aph_package);
	for (int i=1; i<=NO_ATOM_TASKS; i++)
		adj->adjective_compilation.held_inames[i] = NEW_LINKED_LIST(adjective_iname_holder);
	adj->adjective_compilation.index_wording = W;
}

#line 48 "inform7/runtime-module/Chapter 5/Adjectives.w"
inter_name *RTAdjectives__task_fn_iname(adjective *adj, int task, kind *K) {
	kind *weak_K = Kinds__weaken(K, K_object);
	adjective_iname_holder *aih;
	LOOP_OVER_LINKED_LIST(aih, adjective_iname_holder,
		adj->adjective_compilation.held_inames[task])
		if (Kinds__eq(weak_K, aih->weakened_domain))
			return aih->task_fn_iname;
	aih = CREATE(adjective_iname_holder);
	aih->weakened_domain = weak_K;
	package_request *PR =
		Hierarchy__package_within(ADJECTIVE_TASKS_HAP, adj->adjective_compilation.aph_package);
	aih->task_fn_iname = Hierarchy__make_iname_in(TASK_FN_HL, PR);
	ADD_TO_LINKED_LIST(aih, adjective_iname_holder, adj->adjective_compilation.held_inames[task]);
	return aih->task_fn_iname;
}

#line 74 "inform7/runtime-module/Chapter 5/Adjectives.w"
inter_name *RTAdjectives__guess_a_test_function(adjective *adj) {
	if (AdjectiveAmbiguity__schema_for_task(adj, NULL, TEST_ATOM_TASK) == NULL) {
		adjective_meaning *am = AdjectiveAmbiguity__first_meaning(adj);
		if (am == NULL) return NULL;
		kind *am_kind = AdjectiveMeaningDomains__get_kind(am);
		if (am_kind == NULL) return NULL;
		return RTAdjectives__task_fn_iname(adj, TEST_ATOM_TASK, am_kind);
	}
	return RTAdjectives__task_fn_iname(adj, TEST_ATOM_TASK, K_object);
}

#line 88 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__compile(void) {
	AdjectiveMeaningDomains__determine_all(); 
	adjective *adj;
	LOOP_OVER(adj, adjective) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "adjective "); Adjectives__write(desc, adj);
		Sequence__queue(&RTAdjectives__compilation_agent, STORE_POINTER_adjective(adj), desc);
	}
}

#line 102 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__compilation_agent(compilation_subtask *t) {
	adjective *adj = RETRIEVE_POINTER_adjective(t->data);
	for (int T=1; T<=NO_ATOM_TASKS; T++) {
		adjective_meaning *am;
		LOOP_OVER_LINKED_LIST(am, adjective_meaning, adj->adjective_meanings.in_defn_order)
			am->has_been_compiled_in_support_function = FALSE;
		LOOP_OVER_LINKED_LIST(am, adjective_meaning, adj->adjective_meanings.in_defn_order) {
			if ((am->has_been_compiled_in_support_function) ||
				(AdjectiveMeanings__can_generate_in_support_function(am, T) == FALSE))
				continue;
			kind *K = AdjectiveMeaningDomains__get_kind(am);
			if (K) 
{
#line 165 "inform7/runtime-module/Chapter 5/Adjectives.w"
	wording W = Adjectives__get_nominative_singular(adj);
	LOGIF(VARIABLE_CREATIONS, "Compiling support code for %W applying to %u, task %d\n",
		W, K, T);

	inter_name *iname = RTAdjectives__task_fn_iname(adj, T, K);
	packaging_state save = Functions__begin(iname);
	
{
#line 218 "inform7/runtime-module/Chapter 5/Adjectives.w"
	kind *add_K = K_number;
	adjective_meaning *am;
	LOOP_OVER_LINKED_LIST(am, adjective_meaning, adj->adjective_meanings.in_precedence_order)
		if ((AdjectivesByInterFunction__is_by_Inter_function(am) == FALSE) &&
			(AdjectiveMeaningDomains__weak_match(K, am)))
			add_K = K;

	stack_frame *frame = Frames__current_stack_frame();
	Frames__enable_it(frame, EMPTY_WORDING, add_K);
	Frames__enable_its(frame);

}
#line 171 "inform7/runtime-module/Chapter 5/Adjectives.w"
;

	TEMPORARY_TEXT(C)
	WRITE_TO(C, "meaning of \"");
	if (Wordings__nonempty(W)) WRITE_TO(C, "%~W", W);
	else WRITE_TO(C, "<nameless>");
	WRITE_TO(C, "\"");
	EmitCode__comment(C);
	DISCARD_TEXT(C)

	if (problem_count == 0) {
		local_variable *it_lv = LocalVariables__it_variable();
		inter_symbol *it_s = LocalVariables__declare(it_lv);
		stack_frame *frame = Frames__current_stack_frame();
		
{
#line 234 "inform7/runtime-module/Chapter 5/Adjectives.w"
	adjective_meaning *am;
	LOOP_OVER_LINKED_LIST(am, adjective_meaning, adj->adjective_meanings.in_precedence_order)
		if ((AdjectiveMeanings__can_generate_in_support_function(am, T)) &&
			(AdjectiveMeaningDomains__weak_match(K, am))) {
			current_sentence = am->defined_at;
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				InferenceSubjects__emit_element_of_condition(
					AdjectiveMeaningDomains__get_subject(am), it_s);
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(RETURN_BIP);
					EmitCode__down();
						if ((am->negated_from) && (T == TEST_ATOM_TASK)) {
							EmitCode__inv(NOT_BIP);
							EmitCode__down();
						}
						AdjectiveMeanings__generate_in_support_function(am, T, frame);
						if ((am->negated_from) && (T == TEST_ATOM_TASK)) {
							EmitCode__up();
						}
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}

}
#line 185 "inform7/runtime-module/Chapter 5/Adjectives.w"
;
	}
	EmitCode__rfalse();

	Functions__end(save);

}
#line 113 "inform7/runtime-module/Chapter 5/Adjectives.w"
;
		}
	}
	RTAdjectives__compile_adaptive_printing_fn(adj);
	Hierarchy__apply_metadata_from_raw_wording(adj->adjective_compilation.aph_package,
		ADJECTIVE_TEXT_MD_HL, adj->adjective_compilation.index_wording);
	TEMPORARY_TEXT(ENTRY)
	int ac = 0;
	adjective_meaning *am;
	LOOP_OVER_LINKED_LIST(am, adjective_meaning, adj->adjective_meanings.in_precedence_order)
		ac++;
	int nc = ac;
	LOOP_OVER_LINKED_LIST(am, adjective_meaning, adj->adjective_meanings.in_precedence_order) {
		ac--;
		if (nc > 1) {
			WRITE_TO(ENTRY, "%d. ", nc-ac);
		}
		RTAdjectives__print(ENTRY, am);
		if (ac >= 1) WRITE_TO(ENTRY, "; ");
	}
	Hierarchy__apply_metadata(adj->adjective_compilation.aph_package,
		ADJECTIVE_INDEX_MD_HL, ENTRY);
	DISCARD_TEXT(ENTRY)
}

#line 141 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__print(OUTPUT_STREAM, adjective_meaning *am) {
	
{
#line 160 "inform7/runtime-module/Chapter 5/Adjectives.w"
	if (am->domain.domain_infs)
		WRITE("(of </i>%+W<i>) ",
			InferenceSubjects__get_name_text(am->domain.domain_infs));

}
#line 142 "inform7/runtime-module/Chapter 5/Adjectives.w"
;
	if (am->negated_from) {
		wording W = Adjectives__get_nominative_singular(am->negated_from->owning_adjective);
		WRITE(" opposite of </i>%+W<i>", W);
	} else {
		if ((AdjectiveMeanings__nonstandard_index_entry(OUT, am) == FALSE) &&
			(Wordings__nonempty(am->indexing_text)))
			WRITE("%+W", am->indexing_text);
	}
	if (Wordings__nonempty(am->indexing_text))
		IndexUtilities__link(OUT, Wordings__first_wn(am->indexing_text));
}

#line 265 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__compile_adaptive_printing_fn(adjective *adj) {
	if (Projects__get_language_of_play(Task__project()) == DefaultLanguage__get(NULL))
		return; 
	wording PW = Clusters__get_form_general(adj->adjective_names,
		Projects__get_language_of_play(Task__project()), 1, -1);
	if (Wordings__empty(PW)) return; 

	packaging_state save = Functions__begin(adj->adjective_compilation.adaptive_printing_fn_iname);
	inter_symbol *o_s = LocalVariables__new_other_as_symbol(TL_IS_8530);
	inter_symbol *force_plural_s = LocalVariables__new_other_as_symbol(TL_IS_8531);
	inter_symbol *gna_s = LocalVariables__new_internal_as_symbol(TL_IS_8532);

	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, o_s);
			EmitCode__val_nothing();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gna_s);
				EmitCode__val_number(6);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gna_s);
				inter_name *iname = Hierarchy__find(GETGNAOFOBJECT_HL);
				EmitCode__call(iname);
				EmitCode__down();
					EmitCode__val_symbol(K_value, o_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, force_plural_s);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IFELSE_BIP);
			EmitCode__down();
				EmitCode__inv(NE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						Hierarchy__find(PRIOR_NAMED_LIST_GENDER_HL));
					EmitCode__val_number((inter_ti) -1);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gna_s);
						EmitCode__inv(PLUS_BIP);
						EmitCode__down();
							EmitCode__val_number(3);
							EmitCode__val_iname(K_value,
								Hierarchy__find(PRIOR_NAMED_LIST_GENDER_HL));
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gna_s);
						EmitCode__val_number(3);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gna_s);
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gna_s);
			EmitCode__val_number(6);
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, gna_s);
		EmitCode__code();
		EmitCode__down();
			for (int gna=0; gna<6; gna++) {
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_number((inter_ti) gna);
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(PRINT_BIP);
						EmitCode__down();
							TEMPORARY_TEXT(T)
							int number_sought = 1, gender_sought = NEUTER_GENDER;
							if (gna%3 == 0) gender_sought = MASCULINE_GENDER;
							if (gna%3 == 1) gender_sought = FEMININE_GENDER;
							if (gna >= 3) number_sought = 2;
							wording AW = Clusters__get_form_general(adj->adjective_names,
								Projects__get_language_of_play(Task__project()),
								number_sought, gender_sought);
							if (Wordings__nonempty(AW)) WRITE_TO(T, "%W", AW);
							else WRITE_TO(T, "%W", PW);
							EmitCode__val_text(T);
							DISCARD_TEXT(T)
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			}
		EmitCode__up();
	EmitCode__up();

	Functions__end(save);
}

#line 394 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__invoke(adjective *adj) {
	EmitCode__call(adj->adjective_compilation.adaptive_printing_fn_iname);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(PRIOR_NAMED_NOUN_HL));
		EmitCode__inv(GE_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(PRIOR_NAMED_LIST_HL));
			EmitCode__val_number(2);
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_number, Hierarchy__find(SAY__P_HL));
		EmitCode__val_number(1);
	EmitCode__up();
}

#line 416 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__make_adjective_phrase_package(id_body *idb) {
	if (CompileImperativeDefn__iname(idb) == NULL) {
		package_request *R =
			Hierarchy__local_package_to(ADJECTIVE_PHRASES_HAP, idb->head_of_defn->at);
		CompileImperativeDefn__set_iname(idb, Hierarchy__make_iname_in(DEFINITION_FN_HL, R));
	}
}

#line 430 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__set_schemas_for_raw_Inter_condition(adjective_meaning *am, int wn) {
	i6_schema *sch = AdjectiveMeanings__make_schema(am, TEST_ATOM_TASK);
	Word__dequote(wn);
	Calculus__Schemas__modify(sch, "(%N)", wn);
}

#line 440 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__set_schemas_for_raw_Inter_function(adjective_meaning *am, wording RW,
	int setting) {
	int wn = Wordings__first_wn(RW);
	Word__dequote(wn);
	if (setting) {
		i6_schema *sch = AdjectiveMeanings__make_schema(am, TEST_ATOM_TASK);
		Calculus__Schemas__modify(sch, "*=-(%N(*1, -1))", wn);
		AdjectiveMeanings__perform_task_via_function(am, TEST_ATOM_TASK);
		sch = AdjectiveMeanings__make_schema(am, NOW_ATOM_TRUE_TASK);
		Calculus__Schemas__modify(sch, "*=-(%N(*1, true))", wn);
		AdjectiveMeanings__perform_task_via_function(am, NOW_ATOM_TRUE_TASK);
		sch = AdjectiveMeanings__make_schema(am, NOW_ATOM_FALSE_TASK);
		Calculus__Schemas__modify(sch, "*=-(%N(*1, false))", wn);
		AdjectiveMeanings__perform_task_via_function(am, NOW_ATOM_FALSE_TASK);
	} else {
		i6_schema *sch = AdjectiveMeanings__make_schema(am, TEST_ATOM_TASK);
		Calculus__Schemas__modify(sch, "*=-(%N(*1))", wn);
		AdjectiveMeanings__perform_task_via_function(am, TEST_ATOM_TASK);
	}
}

#line 466 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__set_schemas_for_I7_phrase(adjective_meaning *am, id_body *idb) {
	RTAdjectives__make_adjective_phrase_package(idb);
	i6_schema *sch = AdjectiveMeanings__make_schema(am, TEST_ATOM_TASK);
	Calculus__Schemas__modify(sch, "(%n(*1))", CompileImperativeDefn__iname(idb));
}

#line 480 "inform7/runtime-module/Chapter 5/Adjectives.w"
int RTAdjectives__support_for_I7_condition(adjective_meaning_family *family,
	adjective_meaning *am, int T, int emit_flag, stack_frame *frame) {
	definition *def = RETRIEVE_POINTER_definition(am->family_specific_data);
	switch (T) {
		case TEST_ATOM_TASK:
			if (emit_flag) {
				Frames__alias_it(frame, def->domain_calling);

				if (Wordings__nonempty(def->condition_to_match)) {
					current_sentence = def->node;
					parse_node *spec = NULL;
					if (Preform__parse_nt_against_word_range(s_condition_NTM, def->condition_to_match, NULL, NULL)) spec = most_recent_result_p;
					if ((spec == NULL) ||
						(Dash__validate_conditional_clause(spec) == FALSE)) {
						LOG("Error on: %W = $T", def->condition_to_match, spec);
						StandardProblems__definition_problem(Task__syntax_tree(),
							_p_(PM_DefinitionBadCondition),
							def->node,
							"that condition makes no sense to me",
							"although the preamble to the definition was properly "
							"written. There must be something wrong after 'if'.");
					} else {
						if (def->format == -1) {
							EmitCode__inv(NOT_BIP);
							EmitCode__down();
						}
						CompileValues__to_code_val_of_kind(spec, K_number);
						if (def->format == -1) {
							EmitCode__up();
						}
					}
				}

				Frames__alias_it(frame, EMPTY_WORDING);
			}
			return TRUE;
	}
	return FALSE;
}

#line 530 "inform7/runtime-module/Chapter 5/Adjectives.w"
measurement_compilation_data RTAdjectives__new_measurement_compilation_data(
	measurement_definition *mdef) {
	measurement_compilation_data mcd;
	package_request *P = Hierarchy__local_package(MEASUREMENTS_HAP);
	mcd.mdef_iname = Hierarchy__make_iname_in(MEASUREMENT_FN_HL, P);
	mcd.property_schema_written = FALSE;
	return mcd;
}

#line 539 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__make_mdef_test_schema(measurement_definition *mdef, int T) {
	if ((mdef->compilation_data.property_schema_written == FALSE) &&
		(T == TEST_ATOM_TASK)) {
		i6_schema *sch = AdjectiveMeanings__make_schema(
			mdef->headword_as_adjective, TEST_ATOM_TASK);
		Calculus__Schemas__modify(sch, "%n(*1)", mdef->compilation_data.mdef_iname);
		mdef->compilation_data.property_schema_written = TRUE;
	}
}

#line 549 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__compile_mdef_test_functions(void) {
	measurement_definition *mdef;
	LOOP_OVER(mdef, measurement_definition)
		if (mdef->compilation_data.property_schema_written) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "measurement definition for '%W'", mdef->headword);
			Sequence__queue(&RTAdjectives__mdef_compilation_agent,
				STORE_POINTER_measurement_definition(mdef), desc);
		}
}

#line 560 "inform7/runtime-module/Chapter 5/Adjectives.w"
void RTAdjectives__mdef_compilation_agent(compilation_subtask *t) {
	measurement_definition *mdef = RETRIEVE_POINTER_measurement_definition(t->data);
	packaging_state save = Functions__begin(mdef->compilation_data.mdef_iname);
	local_variable *lv = LocalVariables__new_call_parameter(
		Frames__current_stack_frame(),
		EMPTY_WORDING,
		AdjectiveMeaningDomains__get_kind(mdef->headword_as_adjective));
	parse_node *var = Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, lv);
	parse_node *evaluated_prop = Lvalues__new_PROPERTY_VALUE(
		Rvalues__from_property(mdef->prop), var);
	parse_node *val = NULL;
	if (Preform__parse_nt_against_word_range(s_literal_NTM, mdef->region_threshold_text, NULL, NULL)) val = most_recent_result_p;
	else internal_error("literal unreadable");
	pcalc_prop *prop = Atoms__binary_PREDICATE_new(
		Measurements__weak_comparison_bp(mdef->region_shape),
		Terms__new_constant(evaluated_prop),
		Terms__new_constant(val));
	if (TypecheckPropositions__type_check(prop,
		TypecheckPropositions__tc_problem_reporting(
			mdef->region_threshold_text,
			"be giving the boundary of the definition")) == ALWAYS_MATCH) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			CompilePropositions__to_test_as_condition(NULL, prop);
			EmitCode__code();
			EmitCode__down();
				EmitCode__rtrue();
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__rfalse();
	Functions__end(save);
}

#line 16 "inform7/runtime-module/Chapter 5/Chronology.w"
void Chronology__start_feature(void) {
}

#line 45 "inform7/runtime-module/Chapter 5/Chronology.w"
void Chronology__compile_past_tense_condition(parse_node *tense_indicator) {
	time_period *duration = Node__get_condition_tense(tense_indicator);
	grammatical_usage *gu = Node__get_tense_marker(tense_indicator);
	int tense = (gu)?(Lcon__get_tense(Stock__first_form_in_usage(gu))):IS_TENSE;
	parse_node *cond = tense_indicator->down;

	action_pattern *ap = NULL;
	if ((tense != IS_TENSE) && (AConditions__is_action_TEST_VALUE(cond))) {
		ap = AConditions__pattern_from_action_TEST_VALUE(cond);
		
{
#line 77 "inform7/runtime-module/Chapter 5/Chronology.w"
	if ((duration) && (Occurrence__units(duration) == TIMES_UNIT) &&
		(Occurrence__length(duration) >= 2)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_NoMoreRonNewcombMoment),
			"a condition like 'we have X', where X is an action, has either happened for "
			"one spell or never happened at all",
			"so it can't make sense to ask if it has happened two or more times. For "
			"instance, at the start of play 'we have jumped' is false, but once the "
			"player types JUMP, 'we have jumped' will then be true for the rest of time. "
			"'We have jumped for the second time' doesn't mean the jumping happened "
			"twice, it means the having-jumped has happened twice, which is impossible.");
		return;
	}

}
#line 54 "inform7/runtime-module/Chapter 5/Chronology.w"
;
		
{
#line 92 "inform7/runtime-module/Chapter 5/Chronology.w"
	if ((duration == NULL) ||
		((Occurrence__length(duration) == -1) && (Occurrence__until(duration) == -1))) {
		Chronology__compile_action_bitmap_test(ap);
		return;
	}

}
#line 55 "inform7/runtime-module/Chapter 5/Chronology.w"
;
		tense = IS_TENSE;
	}

	int turns_flag = 0,
		perfect_flag = ((tense)/2)%2,
		past_flag = (tense)%2;
	if (Occurrence__units(duration) == TURNS_UNIT) turns_flag = 1;
	int op = Occurrence__operator(duration);
	if (op == NO_REPM) {
		if ((past_flag == 0) && (perfect_flag == 0)) op = EQ_REPM;
		else op = GE_REPM;
	}

	inter_name *id_iname = NULL;
	
{
#line 99 "inform7/runtime-module/Chapter 5/Chronology.w"
	past_tense_condition_record *ptc = CREATE(past_tense_condition_record);
	ptc->where_ptc_tested = current_sentence;
	if (ap) {
		ptc->condition = NULL;
		ptc->ap_to_test = ap;
	} else {
		ptc->condition = cond;
		ptc->ap_to_test = NULL;
	}
	package_request *PR = Hierarchy__local_package(PAST_TENSE_CONDS_HAP);
	ptc->ptc_package = PR;
	ptc->ptc_iname = NULL;
	id_iname = Hierarchy__make_iname_in(PTC_ID_HL, ptc->ptc_package);
	Emit__numeric_constant(id_iname, 0); 
	text_stream *desc = Str__new();
	WRITE_TO(desc, "past tense condition %d", ptc->allocation_id);
	Sequence__queue(&Chronology__ptc_agent,
		STORE_POINTER_past_tense_condition_record(ptc), desc);

}
#line 70 "inform7/runtime-module/Chapter 5/Chronology.w"
;
	
{
#line 123 "inform7/runtime-module/Chapter 5/Chronology.w"
	int output_wanted = 1 + turns_flag;
	if (duration) {
		Chronology__emit_comparison_operator(op);
		EmitCode__down();
	}
	EmitCode__call(Hierarchy__find(TESTSINGLEPASTSTATE_HL));
	EmitCode__down();
		EmitCode__val_number((inter_ti) past_flag);
		EmitCode__val_iname(K_value, id_iname);
		EmitCode__val_number(0);
		EmitCode__val_number((inter_ti) (output_wanted + 4*perfect_flag));
	EmitCode__up();
	if (duration) {
		EmitCode__val_number((inter_ti) Occurrence__length(duration));
		EmitCode__up();
	}

}
#line 71 "inform7/runtime-module/Chapter 5/Chronology.w"
;
}

#line 141 "inform7/runtime-module/Chapter 5/Chronology.w"
int PM_PastTableEntries_once_only = TRUE;
void Chronology__ptc_agent(compilation_subtask *t) {
	past_tense_condition_record *ptc = RETRIEVE_POINTER_past_tense_condition_record(t->data);
	current_sentence = ptc->where_ptc_tested; 
	ptc->ptc_iname = Hierarchy__make_iname_in(PTC_FN_HL, ptc->ptc_package);
	packaging_state save = Functions__begin(ptc->ptc_iname);
	Frames__determines_the_past();
	
{
#line 164 "inform7/runtime-module/Chapter 5/Chronology.w"
	if (ptc->condition) {
		parse_node *cond = ptc->condition;
		LOGIF(TIME_PERIODS, "Number %d: proposition $D\n",
			ptc->allocation_id, Specifications__to_proposition(cond));
		if (CreationPredicates__contains_callings(Specifications__to_proposition(cond))) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PastCallings),
				"it's not safe to use '(called ...)' in a way referring to past history",
				"because this would make a temporary value to hold the quantity in question, "
				"but at a different time from when it would be needed.");
		} else {
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				CompileValues__to_code_val(cond);
			EmitCode__up();
		}
	} else {
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			Chronology__compile_action_bitmap_test(ptc->ap_to_test);
		EmitCode__up();
	}

}
#line 148 "inform7/runtime-module/Chapter 5/Chronology.w"
;
	if ((LocalVariables__are_we_using_table_lookup()) && (PM_PastTableEntries_once_only)) {
		PM_PastTableEntries_once_only = FALSE;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PastTableEntries),
			"it's not safe to look up table entries in a way referring to past history",
			"because it leads to dangerous ambiguities. For instance, does 'taking an item "
			"listed in the Table of Treasure for the first time' mean that this is the "
			"first time taking any of the things in the table, or only the first time "
			"this one? And so on.");
	}
	Functions__end(save);
	inter_name *md_iname = Hierarchy__make_iname_in(PTC_VALUE_MD_HL, ptc->ptc_package);
	Emit__iname_constant(md_iname, K_value, ptc->ptc_iname);
}

#line 189 "inform7/runtime-module/Chapter 5/Chronology.w"
void Chronology__compile_action_bitmap_test(action_pattern *ap) {
	int bad_form = FALSE;
	EmitCode__call(Hierarchy__find(TESTACTIONBITMAP_HL));
	EmitCode__down();
	if (APClauses__spec(ap, NOUN_AP_CLAUSE) == NULL)
		EmitCode__val_number(0);
	else
		CompileValues__to_code_val(APClauses__spec(ap, NOUN_AP_CLAUSE));
	int L = ActionNameLists__length(ap->action_list);
	if (L == 0)
		EmitCode__val_number((inter_ti) -1);
	else {
		anl_item *item = ActionNameLists__first_item(ap->action_list);
		if (L >= 2) bad_form = TRUE;
		if (item->action_listed == NULL) bad_form = TRUE;
		else {
			if (ActionSemantics__can_be_compiled_in_past_tense(item->action_listed) == FALSE)
				bad_form = TRUE;
			EmitCode__val_iname(K_value, RTActions__double_sharp(item->action_listed));
		}
	}
	EmitCode__up();
	if (APClauses__viable_in_past_tense(ap) == FALSE) bad_form = TRUE;
	if (bad_form)
		
{
#line 217 "inform7/runtime-module/Chapter 5/Chronology.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PTAPTooComplex),
		"that is too complex a past tense action",
		"at least for this version of Inform to handle: we may improve matters in later "
		"releases. The restriction is that the actions used in the past tense may take at "
		"most one object, and that this must be a physical thing (not a value, in other "
		"words). And no details of where or what else was then happening can be specified.");

}
#line 213 "inform7/runtime-module/Chapter 5/Chronology.w"
;
}

#line 242 "inform7/runtime-module/Chapter 5/Chronology.w"
void Chronology__compile_action_history_condition(time_period *duration, action_pattern ap) {
	int op = Occurrence__operator(duration);
	if (op == NO_REPM) op = EQ_REPM;
	package_request *PR = Hierarchy__local_package(ACTION_HISTORY_CONDS_HAP);
	inter_name *ahc_function = Hierarchy__make_iname_in(AHC_FN_HL, PR);
	LOGIF(TIME_PERIODS,
		"Chronology__compile_action_history_condition on: $A\nat: $t\n", &ap, duration);
	if (ActionPatterns__makes_callings(&ap)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PTAPMakesCallings),
			"a description of an action cannot both refer to past history and also use "
			"'(called ...)'",
			"because that would require Inform in general to remember too much information "
			"about past events.");
	}

	inter_name *id_iname = NULL;
	
{
#line 263 "inform7/runtime-module/Chapter 5/Chronology.w"
	action_history_condition_record *ahcr = CREATE(action_history_condition_record);
	ahcr->where_ahcr_tested = current_sentence;
	ahcr->historic_action = ap;
	ahcr->ahcr_iname = ahc_function;
	ahcr->ahcr_package = PR;
	text_stream *desc = Str__new();
	WRITE_TO(desc, "past tense action %d", ahcr->allocation_id);
	Sequence__queue(&Chronology__ahcr_agent,
		STORE_POINTER_action_history_condition_record(ahcr), desc);
	id_iname = Hierarchy__make_iname_in(AHC_ID_HL, ahcr->ahcr_package);
	Emit__numeric_constant(id_iname, 0); 

}
#line 258 "inform7/runtime-module/Chapter 5/Chronology.w"
;
	
{
#line 281 "inform7/runtime-module/Chapter 5/Chronology.w"
	EmitCode__inv(AND_BIP);
	EmitCode__down();
		EmitCode__inv(INDIRECT0_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, ahc_function);
		EmitCode__up();

	int L = Occurrence__length(duration), U = Occurrence__until(duration),
		units = Occurrence__units(duration);
	if (L < 0) L = 0;
	if (U >= 0) {
		if (units == TIMES_UNIT) {
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__inv(LE_BIP);
				EmitCode__down();
					EmitCode__val_number((inter_ti) L);
					EmitCode__inv(LOOKUP_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value,
							Hierarchy__find(TIMESACTIONHASHAPPENED_HL));
						EmitCode__val_iname(K_value, id_iname);
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(AND_BIP);
				EmitCode__down();
					EmitCode__inv(GE_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) U);
						EmitCode__inv(LOOKUP_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value,
								Hierarchy__find(TIMESACTIONHASHAPPENED_HL));
							EmitCode__val_iname(K_value, id_iname);
						EmitCode__up();
					EmitCode__up();
					EmitCode__inv(LOOKUPBYTE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value,
							Hierarchy__find(ACTIONCURRENTLYHAPPENINGFLAG_HL));
						EmitCode__val_iname(K_value, id_iname);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		} else {
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__inv(LE_BIP);
				EmitCode__down();
					EmitCode__val_number((inter_ti) L);
					EmitCode__inv(LOOKUP_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value,
							Hierarchy__find(TURNSACTIONHASBEENHAPPENING_HL));
						EmitCode__val_iname(K_value, id_iname);
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(GE_BIP);
				EmitCode__down();
					EmitCode__val_number((inter_ti) U);
					EmitCode__inv(LOOKUP_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value,
							Hierarchy__find(TURNSACTIONHASBEENHAPPENING_HL));
						EmitCode__val_iname(K_value, id_iname);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
	} else {
		if (units == TIMES_UNIT) {
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				Chronology__emit_comparison_operator(op);
				EmitCode__down();
					EmitCode__inv(LOOKUP_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value,
							Hierarchy__find(TIMESACTIONHASHAPPENED_HL));
						EmitCode__val_iname(K_value, id_iname);
					EmitCode__up();
					EmitCode__val_number((inter_ti) L);
				EmitCode__up();
				EmitCode__inv(LOOKUPBYTE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						Hierarchy__find(ACTIONCURRENTLYHAPPENINGFLAG_HL));
					EmitCode__val_iname(K_value, id_iname);
				EmitCode__up();
			EmitCode__up();
		} else {
			Chronology__emit_comparison_operator(op);
			EmitCode__down();
				EmitCode__inv(LOOKUP_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						Hierarchy__find(TURNSACTIONHASBEENHAPPENING_HL));
					EmitCode__val_iname(K_value, id_iname);
				EmitCode__up();
				EmitCode__val_number((inter_ti) L);
			EmitCode__up();
		}
	}
	EmitCode__up();

}
#line 259 "inform7/runtime-module/Chapter 5/Chronology.w"
;
}

#line 390 "inform7/runtime-module/Chapter 5/Chronology.w"
int PM_PastTableLookup_once_only = TRUE;
void Chronology__ahcr_agent(compilation_subtask *t) {
	action_history_condition_record *ahcr =
		RETRIEVE_POINTER_action_history_condition_record(t->data);
	current_sentence = ahcr->where_ahcr_tested; 
	packaging_state save = Functions__begin(ahcr->ahcr_iname);

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		ActionPatterns__convert_to_present_tense(&(ahcr->historic_action)); 
		RTActionPatterns__compile_pattern_match(&(ahcr->historic_action));
		EmitCode__code();
		EmitCode__down();
			EmitCode__rtrue();
		EmitCode__up();
	EmitCode__up();
	EmitCode__rfalse();

	if ((LocalVariables__are_we_using_table_lookup()) && (PM_PastTableLookup_once_only)) {
		PM_PastTableLookup_once_only = FALSE;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PastTableLookup),
			"it's not safe to look up table entries in a way referring to past history",
			"because it leads to dangerous ambiguities. For instance, does 'taking an item "
			"listed in the Table of Treasure for the first time' mean that this is the "
			"first time taking any of the things in the table, or only the first time "
			"this one? And so on.");
	}

	Functions__end(save);
	inter_name *md_iname = Hierarchy__make_iname_in(AHC_VALUE_MD_HL, ahcr->ahcr_package);
	Emit__iname_constant(md_iname, K_value, ahcr->ahcr_iname);
}

#line 427 "inform7/runtime-module/Chapter 5/Chronology.w"
void Chronology__emit_comparison_operator(int op) {
	switch (op) {
		case EQ_REPM: EmitCode__inv(EQ_BIP); break;
		case LT_REPM: EmitCode__inv(LT_BIP); break;
		case LE_REPM: EmitCode__inv(LE_BIP); break;
		case GT_REPM: EmitCode__inv(GT_BIP); break;
		case GE_REPM: EmitCode__inv(GE_BIP); break;
		default: internal_error("unimplemented operator");
	}
}

#line 10 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__compile_generic_constants(void) {
	inter_name *CV_POS_iname = Hierarchy__find(CV_POS_HL);
	inter_name *CV_NEG_iname = Hierarchy__find(CV_NEG_HL);
	inter_name *CV_MODAL_INAME_iname = Hierarchy__find(CV_MODAL_HL);
	inter_name *CV_MEANING_iname = Hierarchy__find(CV_MEANING_HL);

	Emit__named_numeric_constant_signed(CV_POS_iname, -1);
	Emit__named_numeric_constant_signed(CV_NEG_iname, -2);
	Emit__named_numeric_constant_signed(CV_MODAL_INAME_iname, -3);
	Emit__named_numeric_constant_signed(CV_MEANING_iname, -4);

	Hierarchy__make_available(CV_POS_iname);
	Hierarchy__make_available(CV_NEG_iname);
	Hierarchy__make_available(CV_MODAL_INAME_iname);
	Hierarchy__make_available(CV_MEANING_iname);
}

#line 37 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__initialise_verb(verb *V) {
	V->compilation_data.verb_package = NULL;
}

#line 45 "inform7/runtime-module/Chapter 5/Conjugations.w"
package_request *RTVerbs__package(verb *V, parse_node *where) {
	if (V == NULL) internal_error("no verb identity");
	if (V->compilation_data.verb_package == NULL)
		V->compilation_data.verb_package = Hierarchy__local_package_to(VERBS_HAP, where);
	return V->compilation_data.verb_package;
}

#line 57 "inform7/runtime-module/Chapter 5/Conjugations.w"
package_request *RTVerbs__modal_package(parse_node *where) {
	return Hierarchy__local_package_to(MVERBS_HAP, where);
}

#line 72 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__initialise_vc(verb_conjugation *vc) {
	vc->compilation_data.vc_iname = NULL;
	vc->compilation_data.where_vc_created = current_sentence;
}

#line 81 "inform7/runtime-module/Chapter 5/Conjugations.w"
inter_name *RTVerbs__conjugation_fn_iname(verb_conjugation *vc) {
	if (vc->compilation_data.vc_iname == NULL) {
		if (vc->vc_conjugates == NULL) {
			package_request *R = RTVerbs__modal_package(vc->compilation_data.where_vc_created);
			TEMPORARY_TEXT(ANT)
			WRITE_TO(ANT, "%A (modal)",
				&(vc->tabulations[ACTIVE_VOICE].vc_text[IS_TENSE][POSITIVE_SENSE][THIRD_PERSON]));
			Hierarchy__apply_metadata(R, MVERB_NAME_MD_HL, ANT);
			DISCARD_TEXT(ANT)
			TEMPORARY_TEXT(INFT)
			WRITE_TO(INFT, "%A", &(vc->infinitive));
			Hierarchy__apply_metadata(R, MVERB_INFINITIVE_MD_HL, INFT);
			DISCARD_TEXT(INFT)
			Hierarchy__apply_metadata_from_number(R, MVERB_AT_MD_HL,
				(inter_ti) Wordings__first_wn(Node__get_text(vc->compilation_data.where_vc_created)));
			vc->compilation_data.vc_iname = Hierarchy__make_iname_in(MODAL_CONJUGATION_FN_HL, R);
		} else {
			package_request *R =
				RTVerbs__package(vc->vc_conjugates, vc->compilation_data.where_vc_created);
			TEMPORARY_TEXT(ANT)
			WRITE_TO(ANT, "to %A", &(vc->infinitive));
			Hierarchy__apply_metadata(R, VERB_NAME_MD_HL, ANT);
			DISCARD_TEXT(ANT)
			TEMPORARY_TEXT(INFT)
			WRITE_TO(INFT, "%A", &(vc->infinitive));
			Hierarchy__apply_metadata(R, VERB_INFINITIVE_MD_HL, INFT);
			if ((vc->vc_conjugates == NULL) && (vc->auxiliary_only == FALSE) && (vc->instance_of_verb))
				Hierarchy__apply_metadata_from_number(R, VERB_MEANINGLESS_MD_HL, 1);
			else
				Hierarchy__apply_metadata_from_number(R, VERB_MEANINGLESS_MD_HL, 0);
			DISCARD_TEXT(INFT)
			TEMPORARY_TEXT(MEANING)
			RTVerbs__show_meaning(MEANING, vc);
			if (Str__len(MEANING) > 0) Hierarchy__apply_metadata(R, VERB_MEANING_MD_HL, MEANING);
			DISCARD_TEXT(MEANING)
			RTVerbs__tabulate_usages(R, vc, IS_TENSE, VERB_PRESENT_MD_HL);
			RTVerbs__tabulate_usages(R, vc, WAS_TENSE, VERB_PAST_MD_HL);
			RTVerbs__tabulate_usages(R, vc, HASBEEN_TENSE, VERB_PRESENT_PERFECT_MD_HL);
			RTVerbs__tabulate_usages(R, vc, HADBEEN_TENSE, VERB_PAST_PERFECT_MD_HL);
			Hierarchy__apply_metadata_from_number(R, VERB_AT_MD_HL,
				(inter_ti) Wordings__first_wn(Node__get_text(vc->compilation_data.where_vc_created)));
			vc->compilation_data.vc_iname = Hierarchy__make_iname_in(NONMODAL_CONJUGATION_FN_HL, R);
		}
	}
	return vc->compilation_data.vc_iname;
}

#line 128 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__show_meaning(OUTPUT_STREAM, verb_conjugation *vc) {
	verb_usage *vu;
	LOOP_OVER(vu, verb_usage)
		if (vu->vu_lex_entry == vc) {
			if (vu->where_vu_created)
				IndexUtilities__link(OUT, Wordings__first_wn(Node__get_text(vu->where_vu_created)));
			verb_form *vf = Verbs__base_form(VerbUsages__get_verb(vu));
			RTVerbs__show_relation(OUT, vf);
			return;
		}
	preposition *prep;
	LOOP_OVER(prep, preposition)
		if (prep->prep_lex_entry == vc) {
			if (prep->where_prep_created)
				IndexUtilities__link(OUT, Wordings__first_wn(Node__get_text(prep->where_prep_created)));
			verb_form *vf = Verbs__find_form(copular_verb, prep, NULL);
			RTVerbs__show_relation(OUT, vf);
			return;
		}
	WRITE("(for saying only)");
}

#line 150 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__show_relation(OUTPUT_STREAM, verb_form *vf) {
	binary_predicate *bp = VerbMeanings__get_regular_meaning_of_form(vf);
	if (bp) {
		if (bp->right_way_round == FALSE) {
			bp = bp->reversal;
			WRITE("reversed ");
		}
		WordAssemblages__index(OUT, &(bp->relation_name));
	} else if (Verbs__has_special_meanings(vf)) {
		WRITE(" (a meaning internal to Inform)");
	} else {
		WRITE(" (for saying only)");
	}
}

#line 165 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__tabulate_usages(package_request *R, verb_conjugation *vc, int tense, int hl) {
	TEMPORARY_TEXT(USAGES)
	verb_usage *vu; int c = 0;
	LOOP_OVER(vu, verb_usage)
		if ((vu->vu_lex_entry == vc) && (VerbUsages__is_used_negatively(vu) == FALSE)
			 && (VerbUsages__get_tense_used(vu) == tense)) {
			vocabulary_entry *lastword = WordAssemblages__last_word(&(vu->vu_text));
			if (c++ > 0) WRITE_TO(USAGES, "; ");
			if (Wide__cmp(Vocabulary__get_exemplar(lastword, FALSE), U"by") == 0) WRITE_TO(USAGES, "B ");
			else WRITE_TO(USAGES, "A ");
			WordAssemblages__index(USAGES, &(vu->vu_text));
			if (Wide__cmp(Vocabulary__get_exemplar(lastword, FALSE), U"by") == 0) WRITE_TO(USAGES, "A");
			else WRITE_TO(USAGES, "B");
		}
	if (Str__len(USAGES) > 0) Hierarchy__apply_metadata(R, hl, USAGES);
	DISCARD_TEXT(USAGES)
}

#line 186 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__compile_conjugations(void) {
	verb_conjugation *vc;
	LOOP_OVER(vc, verb_conjugation) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "conjugation of '%A'", &(vc->infinitive));
		Sequence__queue(&RTVerbs__vc_compilation_agent,
			STORE_POINTER_verb_conjugation(vc), desc);
	}
	preposition *prep;
	LOOP_OVER(prep, preposition) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "preposition '%A'", &(prep->prep_text));
		Sequence__queue(&RTVerbs__prep_compilation_agent,
			STORE_POINTER_preposition(prep), desc);
	}
}

#line 203 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__prep_compilation_agent(compilation_subtask *t) {
	preposition *prep = RETRIEVE_POINTER_preposition(t->data);
	package_request *pack = Hierarchy__local_package_to(PREPOSITIONS_HAP,
		prep->where_prep_created);
	TEMPORARY_TEXT(ANT)
	WRITE_TO(ANT, "%A", &(prep->prep_text));
	Hierarchy__apply_metadata(pack, PREPOSITION_NAME_MD_HL, ANT);
	DISCARD_TEXT(ANT)
	Hierarchy__apply_metadata_from_number(pack, PREPOSITION_AT_MD_HL,
		(inter_ti) Wordings__first_wn(Node__get_text(prep->where_prep_created)));
}

#line 215 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__vc_compilation_agent(compilation_subtask *t) {
	verb_conjugation *vc = RETRIEVE_POINTER_verb_conjugation(t->data);
	packaging_state save = Functions__begin(RTVerbs__conjugation_fn_iname(vc));
	inter_symbol *fn_s = LocalVariables__new_other_as_symbol(TL_IS_8533);
	inter_symbol *vp_s = LocalVariables__new_other_as_symbol(TL_IS_8534);
	inter_symbol *t_s = LocalVariables__new_other_as_symbol(TL_IS_8535);
	inter_symbol *modal_to_s = LocalVariables__new_other_as_symbol(TL_IS_8536);

	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, fn_s);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number(1);
				EmitCode__code();
				EmitCode__down();
					RTVerbs__conj_from_wa(&(vc->infinitive), vc, modal_to_s, 0);
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number(2);
				EmitCode__code();
				EmitCode__down();
					RTVerbs__conj_from_wa(&(vc->past_participle), vc, modal_to_s, 0);
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number(3);
				EmitCode__code();
				EmitCode__down();
					RTVerbs__conj_from_wa(&(vc->present_participle), vc, modal_to_s, 0);
				EmitCode__up();
			EmitCode__up();

	int modal_verb = FALSE;
	
{
#line 520 "inform7/runtime-module/Chapter 5/Conjugations.w"
	for (int sense=0; sense<NO_KNOWN_SENSES; sense++)
		for (int tense=0; tense<NO_KNOWN_TENSES; tense++)
			for (int person=0; person<NO_KNOWN_PERSONS; person++)
				for (int number=0; number<NO_KNOWN_NUMBERS; number++)
					if (vc->tabulations[ACTIVE_VOICE].
						modal_auxiliary_usage[tense][sense][person][number] != 0)
						modal_verb = TRUE;

}
#line 254 "inform7/runtime-module/Chapter 5/Conjugations.w"
;

	verb *vi = vc->vc_conjugates;
	verb_meaning *vm =
		(vi)?Verbs__first_unspecial_meaning_of_verb_form(Verbs__base_form(vi)):NULL;
	binary_predicate *meaning = VerbMeanings__get_regular_meaning(vm);
	inter_name *rel_iname = Hierarchy__find(MEANINGLESS_RR_HL);
	if ((copular_verb) && (vc == copular_verb->conjugation))
		rel_iname = RTRelations__iname(R_equality);
	else if (meaning) rel_iname = RTRelations__iname(meaning);

			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(CV_MODAL_HL));
				EmitCode__code();
				EmitCode__down();
					if (modal_verb) EmitCode__rtrue();
					else EmitCode__rfalse();
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(CV_MEANING_HL));
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(RETURN_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, rel_iname);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();

	for (int sense = 0; sense < 2; sense++) {
		inter_name *sense_iname = Hierarchy__find(CV_POS_HL);
		if (sense == 1) sense_iname = Hierarchy__find(CV_NEG_HL);
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, sense_iname);
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(SWITCH_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, t_s);
						EmitCode__code();
						EmitCode__down();
							
{
#line 529 "inform7/runtime-module/Chapter 5/Conjugations.w"
	for (int tense=0; tense<NO_KNOWN_TENSES; tense++) {
		int some_exist = FALSE, some_dont_exist = FALSE,
			some_differ = FALSE, some_except_3PS_differ = FALSE, some_are_modal = FALSE;
		word_assemblage *common = NULL, *common_except_3PS = NULL;
		for (int person=0; person<NO_KNOWN_PERSONS; person++)
			for (int number=0; number<NO_KNOWN_NUMBERS; number++) {
				word_assemblage *wa = &(vc->tabulations[ACTIVE_VOICE].
					vc_text[tense][sense][person][number]);
				if (WordAssemblages__nonempty(*wa)) {
					if (some_exist) {
						if (WordAssemblages__eq(wa, common) == FALSE)
							some_differ = TRUE;
						if ((person != THIRD_PERSON) || (number != SINGULAR_NUMBER)) {
							if (common_except_3PS == NULL) common_except_3PS = wa;
							else if (WordAssemblages__eq(wa, common_except_3PS) == FALSE)
								some_except_3PS_differ = TRUE;
						}
					} else {
						some_exist = TRUE;
						common = wa;
						if ((person != THIRD_PERSON) || (number != SINGULAR_NUMBER))
							common_except_3PS = wa;
					}
					if (vc->tabulations[ACTIVE_VOICE].
						modal_auxiliary_usage[tense][sense][person][number] != 0)
						some_are_modal = TRUE;
				}
				else some_dont_exist = TRUE;
			}
		if (some_exist) {
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number((inter_ti) (tense+1));
				EmitCode__code();
				EmitCode__down();
					if ((some_differ) || (some_are_modal)) {
						if ((some_except_3PS_differ) || (some_dont_exist) || (some_are_modal))
							
{
#line 578 "inform7/runtime-module/Chapter 5/Conjugations.w"
	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, vp_s);
		EmitCode__code();
		EmitCode__down();
			for (int person=0; person<NO_KNOWN_PERSONS; person++)
				for (int number=0; number<NO_KNOWN_NUMBERS; number++) {
					word_assemblage *wa = &(vc->tabulations[ACTIVE_VOICE].
						vc_text[tense][sense][person][number]);
					if (WordAssemblages__nonempty(*wa)) {
						EmitCode__inv(CASE_BIP);
						EmitCode__down();
							inter_ti part = ((inter_ti) person) + 3*((inter_ti) number) + 1;
							EmitCode__val_number((inter_ti) part);
							EmitCode__code();
							EmitCode__down();
								int mau = vc->tabulations[ACTIVE_VOICE].
									modal_auxiliary_usage[tense][sense][person][number];
								RTVerbs__conj_from_wa(wa, vc, modal_to_s, mau);
							EmitCode__up();
						EmitCode__up();
					}
				}
		EmitCode__up();
	EmitCode__up();

}
#line 566 "inform7/runtime-module/Chapter 5/Conjugations.w"

						else
							
{
#line 605 "inform7/runtime-module/Chapter 5/Conjugations.w"
	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, vp_s);
			EmitCode__val_number(3);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			word_assemblage *wa = &(vc->tabulations[ACTIVE_VOICE].
				vc_text[tense][sense][THIRD_PERSON][SINGULAR_NUMBER]);
			RTVerbs__conj_from_wa(wa, vc, modal_to_s, 0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			wa = &(vc->tabulations[ACTIVE_VOICE].
				vc_text[tense][sense][FIRST_PERSON][SINGULAR_NUMBER]);
			RTVerbs__conj_from_wa(wa, vc, modal_to_s, 0);
		EmitCode__up();
	EmitCode__up();

}
#line 568 "inform7/runtime-module/Chapter 5/Conjugations.w"
;
					} else {
						
{
#line 627 "inform7/runtime-module/Chapter 5/Conjugations.w"
	word_assemblage *wa = &(vc->tabulations[ACTIVE_VOICE].
		vc_text[tense][sense][FIRST_PERSON][SINGULAR_NUMBER]);
	RTVerbs__conj_from_wa(wa, vc, modal_to_s, 0);

}
#line 570 "inform7/runtime-module/Chapter 5/Conjugations.w"
;
					}
				EmitCode__up();
			EmitCode__up();
		}
	}

}
#line 299 "inform7/runtime-module/Chapter 5/Conjugations.w"
;
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
	}
		EmitCode__up();
	EmitCode__up();

	Functions__end(save);
}

#line 318 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__ConjugateVerb_invoke_emit(verb_conjugation *vc,
	verb_conjugation *modal, int negated) {
	inter_name *cv_pos = Hierarchy__find(CV_POS_HL);
	inter_name *cv_neg = Hierarchy__find(CV_NEG_HL);
	if (modal) {
		if (negated) {
			EmitCode__call(RTVerbs__conjugation_fn_iname(modal));
			EmitCode__down();
				EmitCode__val_iname(K_value, cv_neg);
				EmitCode__call(Hierarchy__find(PNTOVP_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(STORY_TENSE_HL));
				EmitCode__val_iname(K_value, RTVerbs__conjugation_fn_iname(vc));
			EmitCode__up();
		} else {
			EmitCode__call(RTVerbs__conjugation_fn_iname(modal));
			EmitCode__down();
				EmitCode__val_iname(K_value, cv_pos);
				EmitCode__call(Hierarchy__find(PNTOVP_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(STORY_TENSE_HL));
				EmitCode__val_iname(K_value, RTVerbs__conjugation_fn_iname(vc));
			EmitCode__up();
		}
	} else {
		if (negated) {
			EmitCode__call(RTVerbs__conjugation_fn_iname(vc));
			EmitCode__down();
				EmitCode__val_iname(K_value, cv_neg);
				EmitCode__call(Hierarchy__find(PNTOVP_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(STORY_TENSE_HL));
			EmitCode__up();
		} else {
			EmitCode__call(RTVerbs__conjugation_fn_iname(vc));
			EmitCode__down();
				EmitCode__val_iname(K_value, cv_pos);
				EmitCode__call(Hierarchy__find(PNTOVP_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(STORY_TENSE_HL));
			EmitCode__up();
		}
	}
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_number, Hierarchy__find(SAY__P_HL));
		EmitCode__val_number(1);
	EmitCode__up();
}

#line 379 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__initialise_verb_form(verb_form *VF) {
	VF->verb_form_compilation.vf_package = NULL;
	VF->verb_form_compilation.vf_iname = NULL;
	VF->verb_form_compilation.where_vf_created = current_sentence;
}

#line 389 "inform7/runtime-module/Chapter 5/Conjugations.w"
package_request *RTVerbs__form_package(verb_form *vf) {
	if (vf->verb_form_compilation.vf_package == NULL) {
		package_request *R = RTVerbs__package(vf->underlying_verb,
			vf->verb_form_compilation.where_vf_created);
		vf->verb_form_compilation.vf_package =
			Hierarchy__package_within(VERB_FORMS_HAP, R);
	}
	return vf->verb_form_compilation.vf_package;
}

#line 399 "inform7/runtime-module/Chapter 5/Conjugations.w"
inter_name *RTVerbs__form_fn_iname(verb_form *vf) {
	if (vf->verb_form_compilation.vf_iname == NULL)
		vf->verb_form_compilation.vf_iname =
			Hierarchy__make_iname_in(FORM_FN_HL, RTVerbs__form_package(vf));
	return vf->verb_form_compilation.vf_iname;
}

#line 409 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__compile_forms(void) {
	verb_form *vf;
	LOOP_OVER(vf, verb_form)
		if (RTVerbs__verb_form_is_instance(vf)) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "form of '%A'",  &(vf->underlying_verb->conjugation->infinitive));
			Sequence__queue(&RTVerbs__vf_compilation_agent,
				STORE_POINTER_verb_form(vf), desc);
		}
}

#line 423 "inform7/runtime-module/Chapter 5/Conjugations.w"
int RTVerbs__verb_form_is_instance(verb_form *vf) {
	verb_conjugation *vc = vf->underlying_verb->conjugation;
	if ((vc) && (vc->auxiliary_only == FALSE) && (vc->instance_of_verb) &&
		((vf->preposition == NULL) || (vf->underlying_verb != copular_verb)))
		return TRUE;
	return FALSE;
}

#line 431 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__vf_compilation_agent(compilation_subtask *t) {
	verb_form *vf = RETRIEVE_POINTER_verb_form(t->data);

	package_request *P = RTVerbs__form_package(vf);
	Emit__iname_constant(Hierarchy__make_iname_in(FORM_VALUE_MD_HL, P), K_value,
		RTVerbs__form_fn_iname(vf));
	Emit__numeric_constant(Hierarchy__make_iname_in(FORM_SORTING_MD_HL, P),
		(inter_ti) vf->allocation_id);

	
{
#line 444 "inform7/runtime-module/Chapter 5/Conjugations.w"
	verb_conjugation *vc = vf->underlying_verb->conjugation;
	packaging_state save = Functions__begin(RTVerbs__form_fn_iname(vf));
	inter_symbol *fn_s = LocalVariables__new_other_as_symbol(TL_IS_8537);
	inter_symbol *vp_s = LocalVariables__new_other_as_symbol(TL_IS_8538);
	inter_symbol *t_s = LocalVariables__new_other_as_symbol(TL_IS_8539);
	inter_symbol *modal_to_s = LocalVariables__new_other_as_symbol(TL_IS_8540);

	TEMPORARY_TEXT(C)
	WRITE_TO(C, "%A", &(vf->infinitive_reference_text));
	EmitCode__comment(C);
	DISCARD_TEXT(C)

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, t_s);
		EmitCode__call(RTVerbs__conjugation_fn_iname(vc));
		EmitCode__down();
			EmitCode__val_symbol(K_value, fn_s);
			EmitCode__val_symbol(K_value, vp_s);
			EmitCode__val_symbol(K_value, t_s);
			EmitCode__val_symbol(K_value, modal_to_s);
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, fn_s);
			EmitCode__val_iname(K_value, Hierarchy__find(CV_MODAL_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, t_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	verb_meaning *vm = &(vf->list_of_senses->vm);
	inter_name *rel_iname = Hierarchy__find(MEANINGLESS_RR_HL);
	binary_predicate *meaning = VerbMeanings__get_regular_meaning(vm);
	if ((copular_verb) && (vc == copular_verb->conjugation))
		rel_iname = RTRelations__iname(R_equality);
	else if (meaning) rel_iname = RTRelations__iname(meaning);

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, fn_s);
			EmitCode__val_iname(K_value, Hierarchy__find(CV_MEANING_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, rel_iname);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	if (vf->preposition) {
		TEMPORARY_TEXT(T)
		WRITE_TO(T, " %A", &(vf->preposition->prep_text));
		EmitCode__inv(PRINT_BIP);
		EmitCode__down();
			EmitCode__val_text(T);
		EmitCode__up();
		DISCARD_TEXT(T)
	}

	Functions__end(save);

}
#line 440 "inform7/runtime-module/Chapter 5/Conjugations.w"
;
}

#line 635 "inform7/runtime-module/Chapter 5/Conjugations.w"
void RTVerbs__conj_from_wa(word_assemblage *wa, verb_conjugation *vc,
	inter_symbol *modal_to_s, int mau) {
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		TEMPORARY_TEXT(OUT)
		if ((RTVerbs__takes_contraction_form(wa) == FALSE) &&
			(RTVerbs__takes_contraction_form(&(vc->infinitive))))
			WRITE(" ");
		int n;
		vocabulary_entry **words;
		WordAssemblages__as_array(wa, &words, &n);
		for (int i=0; i<n; i++) {
			if (i>0) WRITE(" ");
			WRITE("%V", words[i]);
		}
		EmitCode__val_text(OUT);
		DISCARD_TEXT(OUT)
	EmitCode__up();
	if (mau != 0) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, modal_to_s);
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(PRINT_BIP);
				EmitCode__down();
					EmitCode__val_text(TL_IS_8541);
				EmitCode__up();
				EmitCode__inv(INDIRECT1V_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, modal_to_s);
					EmitCode__val_number((inter_ti) mau);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
}

#line 676 "inform7/runtime-module/Chapter 5/Conjugations.w"
int RTVerbs__takes_contraction_form(word_assemblage *wa) {
	vocabulary_entry *ve = WordAssemblages__first_word(wa);
	if (ve == NULL) return FALSE;
	inchar32_t *p = Vocabulary__get_exemplar(ve, FALSE);
	if (p[0] == '\'') return TRUE;
	return FALSE;
}

#line 20 "inform7/runtime-module/Chapter 5/Equations.w"
equation_compilation_data RTEquations__new_compilation_data(equation *eqn) {
	equation_compilation_data ecd;
	ecd.eqn_created_at = current_sentence;
	ecd.eqn_package = NULL;
	ecd.eqn_iname = NULL;
	return ecd;
}

#line 28 "inform7/runtime-module/Chapter 5/Equations.w"
package_request *RTEquations__package(equation *eqn) {
	if (eqn->compilation_data.eqn_package == NULL)
		eqn->compilation_data.eqn_package =
			Hierarchy__local_package_to(EQUATIONS_HAP,
				eqn->compilation_data.eqn_created_at);
	return eqn->compilation_data.eqn_package;
}

#line 36 "inform7/runtime-module/Chapter 5/Equations.w"
inter_name *RTEquations__identifier(equation *eqn) {
	if (eqn->compilation_data.eqn_iname == NULL)
		eqn->compilation_data.eqn_iname =
			Hierarchy__make_iname_in(IDENTIFIER_FN_HL, RTEquations__package(eqn));
	return eqn->compilation_data.eqn_iname;
}

#line 43 "inform7/runtime-module/Chapter 5/Equations.w"
void RTEquations__compile(void) {
	equation *eqn;
	LOOP_OVER(eqn, equation) {
		packaging_state save = Functions__begin(RTEquations__identifier(eqn));
		EmitCode__rfalse();
		Functions__end(save);
		package_request *pack = RTEquations__package(eqn);
		int mw = Wordings__last_wn(eqn->equation_no_text);
		if (Wordings__last_wn(eqn->equation_name_text) > mw)
			mw = Wordings__last_wn(eqn->equation_name_text);
		if (mw >= 0) {
			wording NW = Wordings__up_to(Node__get_text(eqn->equation_created_at), mw);
			Hierarchy__apply_metadata_from_raw_wording(pack, EQUATION_NAME_MD_HL, NW);
			Hierarchy__apply_metadata_from_number(pack, EQUATION_AT_MD_HL,
				(inter_ti) Wordings__first_wn(NW));
		}
		Hierarchy__apply_metadata_from_raw_wording(pack, EQUATION_TEXT_MD_HL,
			eqn->equation_text);
	}
}

#line 20 "inform7/runtime-module/Chapter 5/Instances.w"
instance_compilation_data RTInstances__new_compilation_data(instance *I) {
	instance_compilation_data icd;
	icd.instance_package = Hierarchy__local_package(INSTANCES_HAP);
	wording W = Nouns__nominative(I->as_noun, FALSE);
	icd.instance_iname = Hierarchy__make_iname_with_memo(INSTANCE_HL,
		icd.instance_package, W);
	icd.declaration_sequence_number = -1;
	icd.has_explicit_runtime_value = FALSE;
	icd.explicit_runtime_value = 0;
	icd.usages = NEW_LINKED_LIST(parse_node);
	icd.accessibility_name = NULL;
	NounIdentifiers__set_iname(I->as_noun, icd.instance_iname);
	Hierarchy__make_available_one_per_name_only(icd.instance_iname);
	return icd;
}

#line 36 "inform7/runtime-module/Chapter 5/Instances.w"
inter_name *RTInstances__value_iname(instance *I) {
	if (I == NULL) return NULL;
	return I->compilation_data.instance_iname;
}

#line 41 "inform7/runtime-module/Chapter 5/Instances.w"
package_request *RTInstances__package(instance *I) {
	return I->compilation_data.instance_package;
}

#line 50 "inform7/runtime-module/Chapter 5/Instances.w"
void RTInstances__note_usage(instance *I, parse_node *NB) {
	if (NB) {
		parse_node *where;
		LOOP_OVER_LINKED_LIST(where, parse_node, I->compilation_data.usages)
			if (NB == where)
				return;
		ADD_TO_LINKED_LIST(NB, parse_node, I->compilation_data.usages);
	}
}

#line 61 "inform7/runtime-module/Chapter 5/Instances.w"
void RTInstances__set_accessibility_name(instance *I, text_stream *name) {
	I->compilation_data.accessibility_name = Str__duplicate(name);
}

#line 68 "inform7/runtime-module/Chapter 5/Instances.w"
int RTInstances__compile_all(inference_subject_family *family, int ignored) {
	
{
#line 118 "inform7/runtime-module/Chapter 5/Instances.w"
	instance *I;
	int n = 0;
	LOOP_THROUGH_INSTANCE_ORDERING(I)
		I->compilation_data.declaration_sequence_number = n++;
	LOOP_OVER(I, instance)
		if (Kinds__Behaviour__is_object(Instances__to_kind(I)) == FALSE)
			I->compilation_data.declaration_sequence_number = n++;

}
#line 69 "inform7/runtime-module/Chapter 5/Instances.w"
;
	instance *I;
	LOOP_OVER(I, instance) {
		
{
#line 88 "inform7/runtime-module/Chapter 5/Instances.w"
	kind *K = Instances__to_kind(I);
	if (RTKindConstructors__is_nonstandard_enumeration(K)) {
		kind_constructor *kc = Kinds__get_construct(K);
		if (kc->compilation_data.enumeration_checked == FALSE) {
			kc->compilation_data.enumeration_checked = TRUE;
			int max_val = 0;
			instance *I2;
			LOOP_OVER(I2, instance)
				if (Kinds__eq(Instances__to_kind(I2), K))
					if (max_val < I2->compilation_data.explicit_runtime_value)
						max_val = I2->compilation_data.explicit_runtime_value;
			LOOP_OVER(I2, instance)
				if ((Kinds__eq(Instances__to_kind(I2), K)) &&
					(I2->compilation_data.has_explicit_runtime_value == FALSE)) {
					I2->compilation_data.explicit_runtime_value = ++max_val;
					I2->compilation_data.has_explicit_runtime_value = TRUE;
				}
		}
	}

}
#line 72 "inform7/runtime-module/Chapter 5/Instances.w"
;
		text_stream *desc = Str__new();
		WRITE_TO(desc, "instance "); Instances__write(desc, I);
		Sequence__queue(&RTInstances__compilation_agent, STORE_POINTER_instance(I), desc);
	}
	return TRUE;
}

#line 130 "inform7/runtime-module/Chapter 5/Instances.w"
void RTInstances__compilation_agent(compilation_subtask *t) {
	instance *I = RETRIEVE_POINTER_instance(t->data);
	package_request *pack = I->compilation_data.instance_package;
	TEMPORARY_TEXT(name)
	Instances__write_name(name, I);
	Hierarchy__apply_metadata(pack, INSTANCE_NAME_MD_HL, name);
	DISCARD_TEXT(name)
	TEMPORARY_TEXT(pname)
	parse_node *V = PropertyInferences__value_and_where(
		Instances__as_subject(I), P_printed_name, NULL);
	if ((Rvalues__is_CONSTANT_of_kind(V, K_text)) &&
		(Wordings__nonempty(Node__get_text(V)))) {
		int wn = Wordings__first_wn(Node__get_text(V));
		WRITE_TO(pname, "%+W", Wordings__one_word(wn));
		if (Str__get_first_char(pname) == '\"') Str__delete_first_character(pname);
		if (Str__get_last_char(pname) == '\"') Str__delete_last_character(pname);
	}
	Hierarchy__apply_metadata(pack, INSTANCE_PRINTED_NAME_MD_HL, name);
	DISCARD_TEXT(pname)
	TEMPORARY_TEXT(abbrev)
	
{
#line 410 "inform7/runtime-module/Chapter 5/Instances.w"
	wording W = Instances__get_name(I, FALSE);
	if (Wordings__nonempty(W)) {
		int c = 0;
		LOOP_THROUGH_WORDING(i, W) {
			if ((i > Wordings__first_wn(W)) && (i < Wordings__last_wn(W)) &&
				(Preform__parse_nt_against_word_range(map_name_abbreviation_omission_words_NTM, Wordings__one_word(i), NULL, NULL))) continue;
			inchar32_t *p = Lexer__word_raw_text(i);
			if (c++ < ABBREV_ROOMS_TO) PUT_TO(abbrev, Characters__toupper(p[0]));
		}
		LOOP_THROUGH_WORDING(i, W) {
			if ((i > Wordings__first_wn(W)) && (i < Wordings__last_wn(W)) &&
				(Preform__parse_nt_against_word_range(map_name_abbreviation_omission_words_NTM, Wordings__one_word(i), NULL, NULL))) continue;
			inchar32_t *p = Lexer__word_raw_text(i);
			for (int j=1; p[j]; j++)
				if (Characters__vowel(p[j]) == FALSE)
					if (c++ < ABBREV_ROOMS_TO) PUT_TO(abbrev, p[j]);
			if ((c++ < ABBREV_ROOMS_TO) && (p[1])) PUT_TO(abbrev, p[1]);
		}
	}

}
#line 150 "inform7/runtime-module/Chapter 5/Instances.w"
;
	Hierarchy__apply_metadata(pack, INSTANCE_ABBREVIATION_MD_HL, abbrev);
	DISCARD_TEXT(abbrev)
	Hierarchy__apply_metadata_from_number(pack, INSTANCE_AT_MD_HL,
		(inter_ti) Wordings__first_wn(Node__get_text(I->creating_sentence)));

	parse_node *C = Instances__get_kind_set_sentence(I);
	if (C) Hierarchy__apply_metadata_from_number(pack, INSTANCE_KIND_SET_AT_MD_HL,
		(inter_ti) Wordings__first_wn(Node__get_text(C)));

	C = Spatial__progenitor_set_at(I);
	if (C) Hierarchy__apply_metadata_from_number(pack, INSTANCE_PROGENITOR_SET_AT_MD_HL,
		(inter_ti) Wordings__first_wn(Node__get_text(C)));
	C = Regions__in_region_set_at(I);
	if (C) Hierarchy__apply_metadata_from_number(pack, INSTANCE_REGION_SET_AT_MD_HL,
		(inter_ti) Wordings__first_wn(Node__get_text(C)));

	Hierarchy__apply_metadata_from_iname(pack, INSTANCE_VALUE_MD_HL, I->compilation_data.instance_iname);
	inter_name *kn_iname = Hierarchy__make_iname_in(INSTANCE_KIND_MD_HL, pack);
	kind *K = Instances__to_kind(I);
	TEMPORARY_TEXT(KT)
	WRITE_TO(KT, "%u", K);
	Hierarchy__apply_metadata(pack, INSTANCE_INDEX_KIND_MD_HL, KT);
	DISCARD_TEXT(KT)
	TEMPORARY_TEXT(KC)
		kind *IK = Instances__to_kind(I);
		int i = 0;
		while ((IK != K_object) && (IK)) {
			i++;
			IK = Latticework__super(IK);
		}
		for (int j=i-1; j>=0; j--) {
			int k; IK = Instances__to_kind(I);
			for (k=0; k<j; k++) IK = Latticework__super(IK);
			if (j != i-1) WRITE_TO(KC, " &gt; ");
			wording W = Kinds__Behaviour__get_name(IK, FALSE);
			WRITE_TO(KC, "%+W", W);
		}
	Hierarchy__apply_metadata(pack, INSTANCE_INDEX_KIND_CHAIN_MD_HL, KC);
	DISCARD_TEXT(KC)

	RTKindIDs__define_constant_as_strong_id(kn_iname, K);
	Hierarchy__apply_metadata_from_iname(pack, INSTANCE_KIND_XREF_MD_HL,
		RTKindConstructors__xref_iname(K->construct));
	if (Kinds__Behaviour__is_subkind_of_object(K))
		Hierarchy__apply_metadata_from_number(pack,
			INSTANCE_IS_OBJECT_MD_HL, 1);
	if ((K_sound_name) && (Kinds__eq(K, K_sound_name)))
		Hierarchy__apply_metadata_from_number(pack,
			INSTANCE_IS_SOUND_MD_HL, 1);
	if ((K_dialogue_beat) && (Kinds__eq(K, K_dialogue_beat)))
		Hierarchy__apply_metadata_from_number(pack,
			INSTANCE_IS_DB_MD_HL, 1);
	if ((K_dialogue_line) && (Kinds__eq(K, K_dialogue_line)))
		Hierarchy__apply_metadata_from_number(pack,
			INSTANCE_IS_DL_MD_HL, 1);
	if ((K_dialogue_choice) && (Kinds__eq(K, K_dialogue_choice)))
		Hierarchy__apply_metadata_from_number(pack,
			INSTANCE_IS_DC_MD_HL, 1);
	if ((K_figure_name) && (Kinds__eq(K, K_figure_name)))
		Hierarchy__apply_metadata_from_number(pack,
			INSTANCE_IS_FIGURE_MD_HL, 1);
	if ((K_external_file) && (Kinds__eq(K, K_external_file)))
		Hierarchy__apply_metadata_from_number(pack,
			INSTANCE_IS_EXF_MD_HL, 1);
	if ((K_internal_file) && (Kinds__eq(K, K_internal_file)))
		Hierarchy__apply_metadata_from_number(pack,
			INSTANCE_IS_INF_MD_HL, 1);
	if (Instances__of_kind(I, K_thing))
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_THING_MD_HL, 1);
	if (Instances__of_kind(I, K_supporter))
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_SUPPORTER_MD_HL, 1);
	if (Instances__of_kind(I, K_person))
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_PERSON_MD_HL, 1);
	if (Spatial__object_is_a_room(I))
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_ROOM_MD_HL, 1);
	if (Map__instance_is_a_door(I)) {
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_DOOR_MD_HL, 1);
		parse_node *S = PropertyInferences__value_of(
			Instances__as_subject(I), P_other_side);
		if (S)
			Hierarchy__apply_metadata_from_iname(pack, INSTANCE_DOOR_OTHER_SIDE_MD_HL,
				RTInstances__value_iname(Rvalues__to_object_instance(S)));
		instance *IA = MAP_DATA(I)->map_connection_a;
		instance *IB = MAP_DATA(I)->map_connection_b;
		if (IA)
			Hierarchy__apply_metadata_from_iname(pack, INSTANCE_DOOR_SIDE_A_MD_HL,
				RTInstances__value_iname(IA));
		if (IB)
			Hierarchy__apply_metadata_from_iname(pack, INSTANCE_DOOR_SIDE_B_MD_HL,
				RTInstances__value_iname(IB));
	}
	if (Regions__object_is_a_region(I))
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_REGION_MD_HL, 1);
	if (Map__object_is_a_direction(I)) {
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_DIRECTION_MD_HL, 1);
		if (Map__get_value_of_opposite_property(I)) {
			Hierarchy__apply_metadata_from_iname(pack, INSTANCE_OPPOSITE_DIRECTION_MD_HL,
				RTInstances__value_iname(Map__get_value_of_opposite_property(I)));
		}
	}
	if (Backdrops__object_is_a_backdrop(I))
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_BACKDROP_MD_HL, 1);

	RTInstances__xref_metadata(I, INSTANCE_REGION_ENCLOSING_MD_HL, Regions__enclosing(I));
	if (FEATURE_ACTIVE(spatial)) {
		RTInstances__xref_metadata(I, INSTANCE_SIBLING_MD_HL, SPATIAL_DATA(I)->object_tree_sibling);
		RTInstances__xref_metadata(I, INSTANCE_CHILD_MD_HL, SPATIAL_DATA(I)->object_tree_child);
		RTInstances__xref_metadata(I, INSTANCE_PROGENITOR_MD_HL, Spatial__progenitor(I));
		RTInstances__xref_metadata(I, INSTANCE_INCORP_SIBLING_MD_HL, SPATIAL_DATA(I)->incorp_tree_sibling);
		RTInstances__xref_metadata(I, INSTANCE_INCORP_CHILD_MD_HL, SPATIAL_DATA(I)->incorp_tree_child);
	}

	if (Spatial__object_is_a_room(I)) {
		packaging_state save = EmitArrays__begin_word(Hierarchy__make_iname_in(INSTANCE_MAP_MD_HL, pack), K_value);
		for (int i=0; i<Map__no_directions(); i++) {
			instance *T = MAP_EXIT(I, i);
			if (I) EmitArrays__iname_entry(RTInstances__value_iname(T));
			else EmitArrays__numeric_entry(0);
			parse_node *at = MAP_DATA(I)->exits_set_at[i];
			if (at) EmitArrays__numeric_entry((inter_ti) Wordings__first_wn(Node__get_text(at)));
			else EmitArrays__numeric_entry(0);
		}
		EmitArrays__end(save);
	}
	if (Backdrops__object_is_a_backdrop(I)) {
		packaging_state save = EmitArrays__begin_word(Hierarchy__make_iname_in(INSTANCE_BACKDROP_PRESENCES_MD_HL, pack), K_value);
		inference *inf;
		POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), found_in_inf) {
			instance *L = Backdrops__get_inferred_location(inf);
			EmitArrays__iname_entry(RTInstances__value_iname(L));
		}
		EmitArrays__end(save);
	}

	packaging_state save = EmitArrays__begin_word(Hierarchy__make_iname_in(INSTANCE_USAGES_MD_HL, pack), K_value);
	int k = 0;
	parse_node *at;
	LOOP_OVER_LINKED_LIST(at, parse_node, I->compilation_data.usages) {
		source_file *sf = Lexer__file_of_origin(Wordings__first_wn(Node__get_text(at)));
		if (Projects__draws_from_source_file(Task__project(), sf)) {
			EmitArrays__numeric_entry((inter_ti) Wordings__first_wn(Node__get_text(at)));
			k++;
		}
	}
	EmitArrays__end(save);

	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), property_inf)
		if (PropertyInferences__get_property(inf) == P_worn) {
			Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_WORN_MD_HL, 1);
			break;
		}
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), found_everywhere_inf) {
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_EVERYWHERE_MD_HL, 1);
		break;
	}
	RTInferences__index(pack, INSTANCE_BRIEF_INFERENCES_MD_HL, Instances__as_subject(I), TRUE);
	RTInferences__index_specific(pack, INSTANCE_SPECIFIC_INFERENCES_MD_HL, Instances__as_subject(I));
	if (FEATURE_ACTIVE(spatial)) {
		if (SPATIAL_DATA(I)->part_flag)
			Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_A_PART_MD_HL, 1);
	}
	if (I == I_yourself)
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_YOURSELF_MD_HL, 1);
	if (I == Spatial__get_benchmark_room())
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_BENCHMARK_ROOM_MD_HL, 1);
	if (I == Player__get_start_room())
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_START_ROOM_MD_HL, 1);

	if (RTShowmeCommand__needed_for_instance(I)) {
		inter_name *iname = Hierarchy__make_iname_in(INST_SHOWME_FN_HL,
			RTInstances__package(I));
		RTShowmeCommand__compile_instance_showme_fn(iname, I);
		Hierarchy__apply_metadata_from_iname(RTInstances__package(I),
			INST_SHOWME_MD_HL, iname);
	}

	if (Str__len(I->compilation_data.accessibility_name) > 0) {
		inter_name *con_iname = Hierarchy__make_iname_in(INSTANCE_ALIAS_HL,
			RTInstances__package(I));
		InterNames__set_translation(con_iname, I->compilation_data.accessibility_name);
		Emit__iname_constant(con_iname, NULL, RTInstances__value_iname(I));
		InterNames__clear_flag(con_iname, MAKE_NAME_UNIQUE_ISYMF);
		Hierarchy__make_available(con_iname);
	}

	inter_ti val = (inter_ti) I->enumeration_index;
	int has_value = TRUE;
	if (val == 0) has_value = FALSE;
	if (I->compilation_data.has_explicit_runtime_value)
		val = (inter_ti) I->compilation_data.explicit_runtime_value;
	Emit__instance(RTInstances__value_iname(I), Instances__to_kind(I), val, has_value);
	if (I->compilation_data.declaration_sequence_number >= 0) {
		inter_name *iname = RTInstances__value_iname(I);
		package_request *req = InterNames__location(iname);
		Hierarchy__apply_metadata_from_number(req, INSTANCE_DECLARATION_ORDER_MD_HL,
			(inter_ti) I->compilation_data.declaration_sequence_number);
	}
	RTPropertyPermissions__compile_permissions_for_instance(I);
	RTPropertyValues__compile_values_for_instance(I);

	if (Kinds__Behaviour__is_object(Instances__to_kind(I))) {
		int AC = Spatial__get_definition_depth(I);
		inter_name *iname = RTInstances__value_iname(I);
		package_request *req = InterNames__location(iname);
		if (AC > 0) Hierarchy__apply_metadata_from_number(req,
			INSTANCE_SPATIAL_DEPTH_MD_HL, (inter_ti) AC);
	}

	RTRegionInstances__compile_extra(I);
	RTBackdropInstances__compile_extra(I);
	RTScenes__compile_extra(I);
}

#line 365 "inform7/runtime-module/Chapter 5/Instances.w"
void RTInstances__xref_metadata(instance *I, int hl, instance *X) {
	if (X)
		Hierarchy__apply_metadata_from_iname(RTInstances__package(I), hl,
			RTInstances__value_iname(X));
}

#line 377 "inform7/runtime-module/Chapter 5/Instances.w"
void RTInstances__set_explicit_runtime_value(instance *I, int val) {
	I->compilation_data.has_explicit_runtime_value = TRUE;
	I->compilation_data.explicit_runtime_value = val;
}

#line 382 "inform7/runtime-module/Chapter 5/Instances.w"
int RTInstances__out_of_place(instance *I) {
	if (I->compilation_data.has_explicit_runtime_value == FALSE) return FALSE;
	if (I->compilation_data.explicit_runtime_value == I->enumeration_index)
		return FALSE;
	return TRUE;
}

#line 389 "inform7/runtime-module/Chapter 5/Instances.w"
void RTInstances__set_translation(instance *I, text_stream *identifier) {
	inter_name *iname = RTInstances__value_iname(I);
	InterNames__set_translation(iname, identifier);
	InterNames__clear_flag(iname, MAKE_NAME_UNIQUE_ISYMF);
	Hierarchy__make_available_one_per_name_only(iname);
}

#line 396 "inform7/runtime-module/Chapter 5/Instances.w"
int map_name_abbreviation_omission_words_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 434 "inform7/runtime-module/Chapter 5/Instances.w"
int RTInstances__emit_element_of_condition(inference_subject_family *family,
	inference_subject *infs, inter_symbol *t0_s) {
	instance *I = InstanceSubjects__to_instance(infs);
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, t0_s);
		EmitCode__val_iname(K_value, RTInstances__value_iname(I));
	EmitCode__up();
	return TRUE;
}

#line 9 "inform7/runtime-module/Chapter 5/Backdrop Instances.w"
inter_name *RTBackdropInstances__found_in_val(instance *I, int many) {
	if (BACKDROPS_DATA(I)->found_in_fn_iname == NULL)
		BACKDROPS_DATA(I)->found_in_fn_iname =
			Hierarchy__make_iname_in(BACKDROP_FOUND_IN_FN_HL, RTInstances__package(I));
	BACKDROPS_DATA(I)->many_places = many;
	return BACKDROPS_DATA(I)->found_in_fn_iname;
}

#line 22 "inform7/runtime-module/Chapter 5/Backdrop Instances.w"
void RTBackdropInstances__compile_extra(instance *I) {
	if ((K_backdrop) && (Instances__of_kind(I, K_backdrop)) &&
		(BACKDROPS_DATA(I)->found_in_fn_iname)) {
		if (BACKDROPS_DATA(I)->many_places)
			
{
#line 33 "inform7/runtime-module/Chapter 5/Backdrop Instances.w"
	packaging_state save = Functions__begin(BACKDROPS_DATA(I)->found_in_fn_iname);
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), found_in_inf) {
		instance *loc = Backdrops__get_inferred_location(inf);
		EmitCode__inv(IF_BIP);
		EmitCode__down();
		if ((K_region) && (Instances__of_kind(loc, K_region))) {
			EmitCode__call(Hierarchy__find(TESTREGIONALCONTAINMENT_HL));
			EmitCode__down();
				EmitCode__val_iname(K_object, Hierarchy__find(LOCATION_HL));
				EmitCode__val_iname(K_object, RTInstances__value_iname(loc));
			EmitCode__up();
		} else {
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_object, Hierarchy__find(LOCATION_HL));
				EmitCode__val_iname(K_object, RTInstances__value_iname(loc));
			EmitCode__up();
		}
			EmitCode__code();
			EmitCode__down();
				EmitCode__rtrue();
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__rfalse();
	Functions__end(save);

}
#line 26 "inform7/runtime-module/Chapter 5/Backdrop Instances.w"

		else
			
{
#line 62 "inform7/runtime-module/Chapter 5/Backdrop Instances.w"
	packaging_state save = Functions__begin(BACKDROPS_DATA(I)->found_in_fn_iname);
	EmitCode__rfalse();
	Functions__end(save);

}
#line 28 "inform7/runtime-module/Chapter 5/Backdrop Instances.w"
;
	}
}

#line 29 "inform7/runtime-module/Chapter 5/Door Instances.w"
parse_node *RTDoors__door_dir_for_2_sided(instance *I, instance *R1, instance *D1,
	instance *D2) {
	door_dir_notice *notice = CREATE(door_dir_notice);
	notice->ddn_iname =
		Hierarchy__make_iname_in(TSD_DOOR_DIR_FN_HL, RTInstances__package(I));
	notice->door = I;
	notice->R1 = R1;
	notice->D1 = D1;
	notice->D2 = D2;
	text_stream *desc = Str__new();
	WRITE_TO(desc, "door_dir for "); Instances__write(desc, I);
	Sequence__queue(&RTDoors__door_dir_agent, STORE_POINTER_door_dir_notice(notice), desc);
	return Rvalues__from_iname(notice->ddn_iname);
}

#line 47 "inform7/runtime-module/Chapter 5/Door Instances.w"
void RTDoors__door_dir_agent(compilation_subtask *t) {
	door_dir_notice *notice = RETRIEVE_POINTER_door_dir_notice(t->data);
	packaging_state save = Functions__begin(notice->ddn_iname);
	local_variable *loc = LocalVariables__new_internal_commented(TL_IS_8542, TL_IS_8543);
	inter_symbol *loc_s = LocalVariables__declare(loc);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, loc_s);
		EmitCode__val_iname(K_value, Hierarchy__find(LOCATION_HL));
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, loc_s);
			EmitCode__val_iname(K_value, Hierarchy__find(THEDARK_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, loc_s);
				EmitCode__val_iname(K_value, Hierarchy__find(REAL_LOCATION_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, loc_s);
			EmitCode__val_iname(K_value, RTInstances__value_iname(notice->R1));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					RTInstances__value_iname(Map__get_value_of_opposite_property(notice->D1)));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value,
			RTInstances__value_iname(Map__get_value_of_opposite_property(notice->D2)));
	EmitCode__up();

	Functions__end(save);
}

#line 111 "inform7/runtime-module/Chapter 5/Door Instances.w"
parse_node *RTDoors__door_to_for_2_sided(instance *I, instance *R1, instance *R2) {
	door_to_notice *notice = CREATE(door_to_notice);
	notice->dtn_iname =
		Hierarchy__make_iname_in(TSD_DOOR_TO_FN_HL, RTInstances__package(I));
	notice->door = I;
	notice->R1 = R1;
	notice->R2 = R2;
	text_stream *desc = Str__new();
	WRITE_TO(desc, "door_to for "); Instances__write(desc, I);
	Sequence__queue(&RTDoors__door_to_agent, STORE_POINTER_door_to_notice(notice), desc);
	return Rvalues__from_iname(notice->dtn_iname);
}

#line 127 "inform7/runtime-module/Chapter 5/Door Instances.w"
void RTDoors__door_to_agent(compilation_subtask *t) {
	door_to_notice *notice = RETRIEVE_POINTER_door_to_notice(t->data);
	packaging_state save = Functions__begin(notice->dtn_iname);
	local_variable *loc = LocalVariables__new_internal_commented(TL_IS_8544, TL_IS_8545);
	inter_symbol *loc_s = LocalVariables__declare(loc);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, loc_s);
		EmitCode__val_iname(K_value, Hierarchy__find(LOCATION_HL));
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, loc_s);
			EmitCode__val_iname(K_value, Hierarchy__find(THEDARK_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, loc_s);
				EmitCode__val_iname(K_value, Hierarchy__find(REAL_LOCATION_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, loc_s);
			EmitCode__val_iname(K_value, RTInstances__value_iname(notice->R1));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTInstances__value_iname(notice->R2));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(notice->R1));
	EmitCode__up();

	Functions__end(save);
}

#line 184 "inform7/runtime-module/Chapter 5/Door Instances.w"
parse_node *RTDoors__found_in_for_2_sided(instance *I, instance *R1, instance *R2) {
	package_request *PR =
		Hierarchy__package_within(INLINE_PROPERTIES_HAP, RTInstances__package(I));
	inter_name *S = Hierarchy__make_iname_in(INLINE_PROPERTY_HL, PR);
	packaging_state save = EmitArrays__begin_inline(S, K_value);
	EmitArrays__iname_entry(RTInstances__value_iname(R1));
	EmitArrays__iname_entry(RTInstances__value_iname(R2));
	EmitArrays__end(save);
	return Rvalues__from_iname(S);
}

#line 9 "inform7/runtime-module/Chapter 5/Region Instances.w"
inter_name *RTRegionInstances__found_in_iname(instance *I) {
	if (REGIONS_DATA(I)->in_region_iname == NULL)
		REGIONS_DATA(I)->in_region_iname =
			Hierarchy__make_iname_in(REGION_FOUND_IN_FN_HL, RTInstances__package(I));
	return REGIONS_DATA(I)->in_region_iname;
}

#line 21 "inform7/runtime-module/Chapter 5/Region Instances.w"
void RTRegionInstances__compile_extra(instance *I) {
	if ((K_region) && (Instances__of_kind(I, K_region))) {
		inter_name *iname = RTRegionInstances__found_in_iname(I);
		packaging_state save = Functions__begin(iname);
		EmitCode__inv(IF_BIP);
		EmitCode__down();
				EmitCode__call(Hierarchy__find(TESTREGIONALCONTAINMENT_HL));
				EmitCode__down();
					EmitCode__val_iname(K_object, Hierarchy__find(LOCATION_HL));
					EmitCode__val_iname(K_object, RTInstances__value_iname(I));
				EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__rtrue();
			EmitCode__up();
		EmitCode__up();
		EmitCode__rfalse();
		Functions__end(save);
	}
}

#line 10 "inform7/runtime-module/Chapter 5/Scene Instances.w"
void RTScenes__compile_extra(instance *I) {
	if ((K_scene) && (Instances__of_kind(I, K_scene))) {
		scene *sc = Scenes__from_named_constant(I);
		package_request *pack = RTInstances__package(I);
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_IS_SCENE_MD_HL, 1);
		if (Scenes__is_entire_game(I))
			Hierarchy__apply_metadata_from_number(pack,
				INSTANCE_IS_ENTIRE_GAME_MD_HL, 1);
		if (sc->start_of_play)
			Hierarchy__apply_metadata_from_number(pack,
				INSTANCE_SCENE_STARTS_MD_HL, 1);
		else if (sc->ends[0].anchor_condition)
			Hierarchy__apply_metadata_from_number(pack,
				INSTANCE_SCENE_STARTS_ON_CONDITION_MD_HL, 1);
		if (sc->ends[0].as_beat)
			Hierarchy__apply_metadata_from_iname(pack,
				INSTANCE_SCENE_STARTS_ON_BEAT_MD_HL, RTDialogueBeats__iname(sc->ends[0].as_beat));
		if (sc->ends[1].as_beat)
			Hierarchy__apply_metadata_from_iname(pack,
				INSTANCE_SCENE_ENDS_ON_BEAT_MD_HL, RTDialogueBeats__iname(sc->ends[1].as_beat));
		inference_subject *subj = Instances__as_subject(sc->as_instance);
		if (PropertyInferences__either_or_state(subj, P_recurring) > UNKNOWN_CE)
			Hierarchy__apply_metadata_from_number(pack,
				INSTANCE_SCENE_RECURS_MD_HL, 1);
		int ways_to_end = 0;
		for (int e=1; e<sc->no_ends; e++) {
			if (sc->ends[e].as_beat) ways_to_end++;
			if (sc->ends[e].anchor_connectors) ways_to_end++;
			if (sc->ends[e].anchor_condition) ways_to_end++;
		}
		if (ways_to_end == 0)
			Hierarchy__apply_metadata_from_number(pack,
				INSTANCE_SCENE_NEVER_ENDS_MD_HL, 1);

		text_stream *desc = Str__new();
		WRITE_TO(desc, "scene change fn for "); Instances__write(desc, I);
		Sequence__queue(&RTScenes__change_compilation_agent, STORE_POINTER_scene(sc), desc);
		text_stream *desc2 = Str__new();
		WRITE_TO(desc2, "scene status fn for "); Instances__write(desc, I);
		Sequence__queue(&RTScenes__status_compilation_agent, STORE_POINTER_scene(sc), desc2);

		for (int e=0; e<sc->no_ends; e++) {
			package_request *EP = Hierarchy__package_within(SCENE_ENDS_HAP, pack);
			Hierarchy__apply_metadata_from_raw_wording(EP, SCENE_END_NAME_MD_HL, sc->ends[e].end_names);
			Hierarchy__apply_metadata_from_number(EP, SCENE_END_AT_MD_HL, (inter_ti) Wordings__first_wn(Node__get_text(sc->ends[e].anchor_condition_set)));
			Hierarchy__apply_metadata_from_raw_wording(EP, SCENE_END_CONDITION_MD_HL, Node__get_text(sc->ends[e].anchor_condition));
			Hierarchy__apply_metadata_from_iname(EP, SCENE_END_RULEBOOK_MD_HL, RTRulebooks__id_iname(sc->ends[e].end_rulebook));
			for (scene_connector *scon = sc->ends[e].anchor_connectors; scon; scon=scon->next) {
				package_request *CP = Hierarchy__package_within(SCENE_CONNECTORS_HAP, EP);
				Hierarchy__apply_metadata_from_iname(CP, SCENE_CONNECTOR_TO_MD_HL, RTInstances__value_iname(scon->connect_to->as_instance));
				Hierarchy__apply_metadata_from_number(CP, SCENE_CONNECTOR_END_MD_HL, (inter_ti) scon->end);
				Hierarchy__apply_metadata_from_number(CP, SCENE_CONNECTOR_AT_MD_HL, (inter_ti) Wordings__first_wn(Node__get_text(scon->where_said)));
			}
		}
	}
}

#line 103 "inform7/runtime-module/Chapter 5/Scene Instances.w"
void RTScenes__change_compilation_agent(compilation_subtask *t) {
	scene *sc = (scene *) RETRIEVE_POINTER_scene(t->data);
	package_request *pack = RTInstances__package(sc->as_instance);
	inter_name *iname = Hierarchy__make_iname_in(SCENE_CHANGE_FN_HL, pack);
	packaging_state save = Functions__begin(iname);
	inter_symbol *ch_s =
		LocalVariables__new_internal_commented_as_symbol(TL_IS_8546, TL_IS_8547);
	
{
#line 123 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_object, Hierarchy__find(SCENE_STATUS_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			for (int end=sc->no_ends-1; end>=1; end--)
				RTScenes__test_scene_end(sc, end, ch_s);
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_object, Hierarchy__find(SCENE_STATUS_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			RTScenes__test_scene_end(sc, 0, ch_s);
		EmitCode__up();
	EmitCode__up();

}
#line 110 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
	EmitCode__rfalse();
	Functions__end(save);
	inter_name *md_iname = Hierarchy__make_iname_in(INSTANCE_SCF_MD_HL, pack);
	Emit__iname_constant(md_iname, K_value, iname);
}

#line 165 "inform7/runtime-module/Chapter 5/Scene Instances.w"
void RTScenes__test_scene_end(scene *sc, int end, inter_symbol *ch_s) {
	if ((end == 0) && (sc->start_of_play)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__inv(BITWISEAND_BIP);
				EmitCode__down();
					EmitCode__inv(LOOKUP_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_object, Hierarchy__find(SCENE_ENDINGS_HL));
						EmitCode__val_number((inter_ti) sc->allocation_id);
					EmitCode__up();
					EmitCode__val_number(1);
				EmitCode__up();
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				RTScenes__compile_scene_end(sc, 0);
			EmitCode__up();
		EmitCode__up();
	}
	parse_node *S = sc->ends[end].anchor_condition;
	if (S) {
		
{
#line 200 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	current_sentence = sc->ends[end].anchor_condition_set;
	if (Node__is(S, UNKNOWN_NT)) {
		if (Preform__parse_nt_against_word_range(s_condition_NTM, Node__get_text(S), NULL, NULL)) S = most_recent_result_p;
		sc->ends[end].anchor_condition = S;
	}
	if (Node__is(S, UNKNOWN_NT)) {
		LOG("Condition: $P\n", S);
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ScenesBadCondition),
			"'begins when' and 'ends when' must be followed by a condition",
			"which this does not seem to be, or else 'when play begins', 'when play ends', "
			"'when S begins', or 'when S ends', where S is the name of any scene.");
		return;
	}

	if (Dash__check_condition(S) == FALSE) return;

}
#line 190 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
		
{
#line 221 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		current_sentence = sc->ends[end].anchor_condition_set;
		CompileValues__to_code_val_of_kind(S, K_truth_state);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, ch_s);
				EmitCode__val_number(1);
			EmitCode__up();
			RTScenes__compile_scene_end(sc, end);
			EmitCode__rtrue();
		EmitCode__up();
	EmitCode__up();

}
#line 191 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
	}
	dialogue_beat *db = sc->ends[end].as_beat;
	if (db) {
		
{
#line 242 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		if (end == 0) {
			EmitCode__call(Hierarchy__find(DIRECTOR_BEAT_BEING_PERFORMED_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTDialogueBeats__iname(sc->ends[end].as_beat));
			EmitCode__up();
		} else if (end == 1) {
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(DIRECTOR_BEAT_BEING_PERFORMED_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, RTDialogueBeats__iname(sc->ends[end].as_beat));
				EmitCode__up();
				EmitCode__val_number(0);
			EmitCode__up();
		} else internal_error("only ends 0 and 1 can be tied to a beat");
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, ch_s);
				EmitCode__val_number(1);
			EmitCode__up();
			RTScenes__compile_scene_end(sc, end);
			EmitCode__rtrue();
		EmitCode__up();
	EmitCode__up();

}
#line 195 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
	}
}

#line 281 "inform7/runtime-module/Chapter 5/Scene Instances.w"
void RTScenes__compile_scene_end(scene *sc, int end) {
	scene *sc2;
	LOOP_OVER(sc2, scene) sc2->marker = 0;
	RTScenes__compile_scene_end_r(sc, end);
}

#line 296 "inform7/runtime-module/Chapter 5/Scene Instances.w"
void RTScenes__compile_scene_end_r(scene *sc, int end) {
	int ix = sc->allocation_id;
	sc->marker++;
	if (end >= 2) {
		int e = end; end = 1;
		
{
#line 458 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(DEBUG_SCENES_HL));
		EmitCode__code();
		EmitCode__down();
			TEMPORARY_TEXT(OUT)
			WRITE("[Scene '");
			if (sc->as_instance) WRITE("%+W", Instances__get_name(sc->as_instance, FALSE));
			WRITE("' ");
			if (end == 0) WRITE("begins"); else WRITE("ends");
			if (end >= 2) WRITE(" %+W", sc->ends[end].end_names);
			WRITE("]\n");
			EmitCode__inv(PRINT_BIP);
			EmitCode__down();
				EmitCode__val_text(OUT);
			EmitCode__up();
			DISCARD_TEXT(OUT)
		EmitCode__up();
	EmitCode__up();

}
#line 301 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
		
{
#line 325 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	if (end == 0) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__reference();
			EmitCode__down();
				EmitCode__inv(LOOKUP_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(SCENE_STATUS_HL));
					EmitCode__val_number((inter_ti) sc->allocation_id);
				EmitCode__up();
			EmitCode__up();
			EmitCode__val_number(1);
		EmitCode__up();
	} else {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			inter_name *iname = Hierarchy__find(GPROPERTY_HL);
			EmitCode__call(iname);
			EmitCode__down();
				RTKindIDs__emit_weak_ID_as_val(K_scene);
				EmitCode__val_number((inter_ti) ix+1);
				EmitCode__val_iname(K_value, RTProperties__iname(P_recurring));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__reference();
					EmitCode__down();
						EmitCode__inv(LOOKUP_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, Hierarchy__find(SCENE_STATUS_HL));
							EmitCode__val_number((inter_ti) sc->allocation_id);
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__reference();
					EmitCode__down();
						EmitCode__inv(LOOKUP_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, Hierarchy__find(SCENE_STATUS_HL));
							EmitCode__val_number((inter_ti) sc->allocation_id);
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_number(2);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 302 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
		
{
#line 408 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	inter_name *sarr = Hierarchy__find(SCENE_ENDED_HL);
	if (end == 0) sarr = Hierarchy__find(SCENE_STARTED_HL);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, sarr);
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
		EmitCode__up();
		EmitCode__val_iname(K_number, Hierarchy__find(THE_TIME_HL));
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(SCENE_ENDINGS_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(BITWISEOR_BIP);
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(SCENE_ENDINGS_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
			EmitCode__val_number((inter_ti) (1 << end));
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(SCENE_LATEST_ENDING_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
		EmitCode__up();
		EmitCode__val_number((inter_ti) end);
	EmitCode__up();

}
#line 303 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
		end = e;
	}
	
{
#line 458 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(DEBUG_SCENES_HL));
		EmitCode__code();
		EmitCode__down();
			TEMPORARY_TEXT(OUT)
			WRITE("[Scene '");
			if (sc->as_instance) WRITE("%+W", Instances__get_name(sc->as_instance, FALSE));
			WRITE("' ");
			if (end == 0) WRITE("begins"); else WRITE("ends");
			if (end >= 2) WRITE(" %+W", sc->ends[end].end_names);
			WRITE("]\n");
			EmitCode__inv(PRINT_BIP);
			EmitCode__down();
				EmitCode__val_text(OUT);
			EmitCode__up();
			DISCARD_TEXT(OUT)
		EmitCode__up();
	EmitCode__up();

}
#line 306 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
	
{
#line 325 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	if (end == 0) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__reference();
			EmitCode__down();
				EmitCode__inv(LOOKUP_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(SCENE_STATUS_HL));
					EmitCode__val_number((inter_ti) sc->allocation_id);
				EmitCode__up();
			EmitCode__up();
			EmitCode__val_number(1);
		EmitCode__up();
	} else {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			inter_name *iname = Hierarchy__find(GPROPERTY_HL);
			EmitCode__call(iname);
			EmitCode__down();
				RTKindIDs__emit_weak_ID_as_val(K_scene);
				EmitCode__val_number((inter_ti) ix+1);
				EmitCode__val_iname(K_value, RTProperties__iname(P_recurring));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__reference();
					EmitCode__down();
						EmitCode__inv(LOOKUP_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, Hierarchy__find(SCENE_STATUS_HL));
							EmitCode__val_number((inter_ti) sc->allocation_id);
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__reference();
					EmitCode__down();
						EmitCode__inv(LOOKUP_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, Hierarchy__find(SCENE_STATUS_HL));
							EmitCode__val_number((inter_ti) sc->allocation_id);
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_number(2);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 307 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
	
{
#line 382 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	if (end == 0) {
		EmitCode__call(Hierarchy__find(FOLLOWRULEBOOK_HL));
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(WHEN_SCENE_BEGINS_HL));
			EmitCode__val_number((inter_ti) (sc->allocation_id + 1));
		EmitCode__up();
	}
	EmitCode__call(Hierarchy__find(FOLLOWRULEBOOK_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTRulebooks__id_iname(sc->ends[end].end_rulebook));
	EmitCode__up();
	if (end == 1) {
		EmitCode__call(Hierarchy__find(FOLLOWRULEBOOK_HL));
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(WHEN_SCENE_ENDS_HL));
			EmitCode__val_number((inter_ti) (sc->allocation_id + 1));
		EmitCode__up();
	}
	if ((end == 0) && (sc->ends[0].as_beat)) {
		EmitCode__call(Hierarchy__find(DIRECTOR_PERFORM_TIED_BEAT_HL));
		EmitCode__down();
			EmitCode__val_iname(K_value, RTDialogueBeats__iname(sc->ends[0].as_beat));
		EmitCode__up();
	}

}
#line 308 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
	
{
#line 408 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	inter_name *sarr = Hierarchy__find(SCENE_ENDED_HL);
	if (end == 0) sarr = Hierarchy__find(SCENE_STARTED_HL);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, sarr);
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
		EmitCode__up();
		EmitCode__val_iname(K_number, Hierarchy__find(THE_TIME_HL));
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(SCENE_ENDINGS_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(BITWISEOR_BIP);
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(SCENE_ENDINGS_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
			EmitCode__val_number((inter_ti) (1 << end));
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(SCENE_LATEST_ENDING_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
		EmitCode__up();
		EmitCode__val_number((inter_ti) end);
	EmitCode__up();

}
#line 309 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
	
{
#line 490 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	scene *other_scene;
	LOOP_OVER(other_scene, scene) {
		int tolerance = 1;
		if (sc == other_scene) tolerance = sc->no_ends;
		if (other_scene->marker < tolerance) {
			int other_end;
			for (other_end = 0; other_end < other_scene->no_ends; other_end++) {
				scene_connector *scon;
				for (scon = other_scene->ends[other_end].anchor_connectors; scon;
					scon = scon->next) {
					if ((scon->connect_to == sc) && (scon->end == end)) {
						EmitCode__inv(IF_BIP);
						EmitCode__down();
							EmitCode__inv(EQ_BIP);
							EmitCode__down();
								EmitCode__inv(LOOKUP_BIP);
								EmitCode__down();
									EmitCode__val_iname(K_value,
										Hierarchy__find(SCENE_STATUS_HL));
									EmitCode__val_number((inter_ti) other_scene->allocation_id);
								EmitCode__up();
								if (other_end >= 1)
									EmitCode__val_number(1);
								else
									EmitCode__val_number(0);
							EmitCode__up();
							EmitCode__code();
							EmitCode__down();
								RTScenes__compile_scene_end_r(other_scene, other_end);
							EmitCode__up();
						EmitCode__up();
					}
				}
			}
		}
	}

}
#line 310 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;

	if (end >= 2) {
		int e = end; end = 1;
		
{
#line 382 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	if (end == 0) {
		EmitCode__call(Hierarchy__find(FOLLOWRULEBOOK_HL));
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(WHEN_SCENE_BEGINS_HL));
			EmitCode__val_number((inter_ti) (sc->allocation_id + 1));
		EmitCode__up();
	}
	EmitCode__call(Hierarchy__find(FOLLOWRULEBOOK_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTRulebooks__id_iname(sc->ends[end].end_rulebook));
	EmitCode__up();
	if (end == 1) {
		EmitCode__call(Hierarchy__find(FOLLOWRULEBOOK_HL));
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(WHEN_SCENE_ENDS_HL));
			EmitCode__val_number((inter_ti) (sc->allocation_id + 1));
		EmitCode__up();
	}
	if ((end == 0) && (sc->ends[0].as_beat)) {
		EmitCode__call(Hierarchy__find(DIRECTOR_PERFORM_TIED_BEAT_HL));
		EmitCode__down();
			EmitCode__val_iname(K_value, RTDialogueBeats__iname(sc->ends[0].as_beat));
		EmitCode__up();
	}

}
#line 314 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
		
{
#line 490 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	scene *other_scene;
	LOOP_OVER(other_scene, scene) {
		int tolerance = 1;
		if (sc == other_scene) tolerance = sc->no_ends;
		if (other_scene->marker < tolerance) {
			int other_end;
			for (other_end = 0; other_end < other_scene->no_ends; other_end++) {
				scene_connector *scon;
				for (scon = other_scene->ends[other_end].anchor_connectors; scon;
					scon = scon->next) {
					if ((scon->connect_to == sc) && (scon->end == end)) {
						EmitCode__inv(IF_BIP);
						EmitCode__down();
							EmitCode__inv(EQ_BIP);
							EmitCode__down();
								EmitCode__inv(LOOKUP_BIP);
								EmitCode__down();
									EmitCode__val_iname(K_value,
										Hierarchy__find(SCENE_STATUS_HL));
									EmitCode__val_number((inter_ti) other_scene->allocation_id);
								EmitCode__up();
								if (other_end >= 1)
									EmitCode__val_number(1);
								else
									EmitCode__val_number(0);
							EmitCode__up();
							EmitCode__code();
							EmitCode__down();
								RTScenes__compile_scene_end_r(other_scene, other_end);
							EmitCode__up();
						EmitCode__up();
					}
				}
			}
		}
	}

}
#line 315 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
		end = e;
	}
}

#line 534 "inform7/runtime-module/Chapter 5/Scene Instances.w"
void RTScenes__status_compilation_agent(compilation_subtask *t) {
	scene *sc = (scene *) RETRIEVE_POINTER_scene(t->data);
	inter_name *iname = Hierarchy__make_iname_in(SCENE_STATUS_FN_HL,
		RTInstances__package(sc->as_instance));
	packaging_state save = Functions__begin(iname);
	EmitCode__inv(IFDEBUG_BIP);
	EmitCode__down();
		EmitCode__code();
		EmitCode__down();
			wording NW = Instances__get_name(sc->as_instance, FALSE);

			EmitCode__inv(IFELSE_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__inv(LOOKUP_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_object, Hierarchy__find(SCENE_STATUS_HL));
						EmitCode__val_number((inter_ti) sc->allocation_id);
					EmitCode__up();
					EmitCode__val_number(1);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					
{
#line 574 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "Scene '%+W' playing (for ", NW);
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(T);
	EmitCode__up();
	DISCARD_TEXT(T)

	EmitCode__inv(PRINTNUMBER_BIP);
	EmitCode__down();
		EmitCode__inv(MINUS_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_number, Hierarchy__find(THE_TIME_HL));
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_object, Hierarchy__find(SCENE_STARTED_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(TL_IS_8548);
	EmitCode__up();

}
#line 558 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					
{
#line 601 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_object, Hierarchy__find(SCENE_LATEST_ENDING_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			
{
#line 619 "inform7/runtime-module/Chapter 5/Scene Instances.w"
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "Scene '%+W' ended", NW);
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(T);
	EmitCode__up();
	DISCARD_TEXT(T)

	if (sc->no_ends > 2) {
		EmitCode__inv(SWITCH_BIP);
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_object, Hierarchy__find(SCENE_LATEST_ENDING_HL));
				EmitCode__val_number((inter_ti) sc->allocation_id);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				for (int end=2; end<sc->no_ends; end++) {
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) end);
						EmitCode__code();
						EmitCode__down();
							TEMPORARY_TEXT(T)
							WRITE_TO(T, " %+W", sc->ends[end].end_names);
							EmitCode__inv(PRINT_BIP);
							EmitCode__down();
								EmitCode__val_text(T);
							EmitCode__up();
							DISCARD_TEXT(T)
						EmitCode__up();
					EmitCode__up();
				}
			EmitCode__up();
		EmitCode__up();
	}

	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(TL_IS_8549);
	EmitCode__up();

}
#line 614 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
		EmitCode__up();
	EmitCode__up();

}
#line 562 "inform7/runtime-module/Chapter 5/Scene Instances.w"
;
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	Functions__end(save);
	inter_name *md_iname = Hierarchy__make_iname_in(INSTANCE_SSF_MD_HL,
		RTInstances__package(sc->as_instance));
	Emit__iname_constant(md_iname, K_value, iname);
}

#line 671 "inform7/runtime-module/Chapter 5/Scene Instances.w"
void RTScenes__compile_during_clause(parse_node *spec) {
	int stuck = TRUE;
	if (K_scene == NULL) { EmitCode__val_true(); return; }
	if (Rvalues__is_rvalue(spec)) {
		Dash__check_value(spec, K_scene);
		instance *I = Rvalues__to_instance(spec);
		if (Instances__of_kind(I, K_scene)) {
			scene *sc = Scenes__from_named_constant(I);
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__inv(LOOKUP_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(SCENE_STATUS_HL));
					EmitCode__val_number((inter_ti) sc->allocation_id);
				EmitCode__up();
				EmitCode__val_number(1);
			EmitCode__up();
			stuck = FALSE;
		}
	} else {
		if (Dash__check_value(spec, Kinds__unary_con(CON_description, K_scene)) ==
			ALWAYS_MATCH) {
			parse_node *desc = Descriptions__to_rvalue(spec);
			if (desc) {
				EmitCode__call(Hierarchy__find(DURINGSCENEMATCHING_HL));
				EmitCode__down();
					CompileValues__to_code_val(desc);
				EmitCode__up();
				stuck = FALSE;
			}
		}
	}
	if (stuck) {
		EmitCode__val_true();
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_ScenesBadDuring),
			"'during' must be followed by the name of a scene or of a description which "
			"applies to a single scene",
			"such as 'during Station Arrival' or 'during a recurring scene'.");
		return;
	}
}

#line 9 "inform7/runtime-module/Chapter 5/Multimedia.w"
void RTMultimedia__compile_files(void) {
	files_data *exf;
	LOOP_OVER(exf, files_data) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "external file '%W'", exf->name);
		Sequence__queue(&RTMultimedia__compilation_agent,
			STORE_POINTER_files_data(exf), desc);
	}
}

#line 19 "inform7/runtime-module/Chapter 5/Multimedia.w"
void RTMultimedia__compile_internal_files(void) {
	internal_files_data *inf;
	LOOP_OVER(inf, internal_files_data) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "internal file '%W'", inf->name);
		Sequence__queue(&RTMultimedia__internal_compilation_agent,
			STORE_POINTER_internal_files_data(inf), desc);
	}
}

#line 29 "inform7/runtime-module/Chapter 5/Multimedia.w"
void RTMultimedia__compile_figures(void) {
	figures_data *bf;
	LOOP_OVER(bf, figures_data) {
		package_request *pack = RTInstances__package(bf->as_instance);
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_FIGURE_ID_MD_HL,
			(inter_ti) bf->figure_number);
		Hierarchy__apply_metadata_from_filename(pack, INSTANCE_FIGURE_FILENAME_MD_HL,
			bf->filename_of_image_file);
	}
}

#line 40 "inform7/runtime-module/Chapter 5/Multimedia.w"
void RTMultimedia__compile_sounds(void) {
	sounds_data *bs;
	LOOP_OVER(bs, sounds_data) {
		package_request *pack = RTInstances__package(bs->as_instance);
		Hierarchy__apply_metadata_from_number(pack, INSTANCE_SOUND_ID_MD_HL,
			(inter_ti) bs->sound_number);
		Hierarchy__apply_metadata_from_filename(pack, INSTANCE_SOUND_FILENAME_MD_HL,
			bs->filename_of_sound_file);
	}
}

#line 54 "inform7/runtime-module/Chapter 5/Multimedia.w"
void RTMultimedia__compilation_agent(compilation_subtask *t) {
	files_data *exf = RETRIEVE_POINTER_files_data(t->data);
	wording W = exf->name;
	package_request *P = Hierarchy__local_package_to(EXTERNAL_FILES_HAP, exf->where_created);
	inter_name *exf_iname = Hierarchy__make_iname_with_memo(FILE_HL, P, W);
	inter_name *IFID_array_iname = NULL;
	if (exf->file_ownership == OWNED_BY_SPECIFIC_PROJECT) 
{
#line 66 "inform7/runtime-module/Chapter 5/Multimedia.w"
	IFID_array_iname = Hierarchy__make_iname_with_memo(IFID_HL, P, W);
	packaging_state save =
		EmitArrays__begin_byte(IFID_array_iname, K_value);
	TEMPORARY_TEXT(II)
	EmitArrays__numeric_entry((inter_ti) Str__len(exf->IFID_of_owner) + 4);
	WRITE_TO(II, "//%S//", exf->IFID_of_owner);
	LOOP_THROUGH_TEXT(pos, II)
		EmitArrays__numeric_entry((inter_ti) Str__get(pos));
	DISCARD_TEXT(II)
	EmitArrays__end(save);

}
#line 60 "inform7/runtime-module/Chapter 5/Multimedia.w"
;
	
{
#line 78 "inform7/runtime-module/Chapter 5/Multimedia.w"
	packaging_state save = EmitArrays__begin_word(exf_iname, K_value);
	EmitArrays__iname_entry(Hierarchy__find(AUXF_MAGIC_VALUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(AUXF_STATUS_IS_CLOSED_HL));
	if (exf->file_is_binary) EmitArrays__numeric_entry(EXTERNAL_BINARY_FILE_NFSMF);
	else EmitArrays__numeric_entry(EXTERNAL_TEXT_FILE_NFSMF);
	EmitArrays__numeric_entry(0);
	TEMPORARY_TEXT(WW)
	WRITE_TO(WW, "%w", Lexer__word_raw_text(exf->unextended_filename));
	Str__delete_first_character(WW);
	Str__delete_last_character(WW);
	EmitArrays__text_entry(WW);
	DISCARD_TEXT(WW)
	switch (exf->file_ownership) {
		case OWNED_BY_THIS_PROJECT:
			EmitArrays__iname_entry(RTBibliographicData__IFID_iname()); break;
		case OWNED_BY_ANOTHER_PROJECT:
			EmitArrays__null_entry(); break;
		case OWNED_BY_SPECIFIC_PROJECT:
			EmitArrays__iname_entry(IFID_array_iname); break;
	}
	EmitArrays__end(save);

}
#line 61 "inform7/runtime-module/Chapter 5/Multimedia.w"
;
	
{
#line 101 "inform7/runtime-module/Chapter 5/Multimedia.w"
	package_request *pack = RTInstances__package(exf->as_instance);
	Hierarchy__apply_metadata_from_iname(pack, INSTANCE_FILE_VALUE_MD_HL, exf_iname);
	Hierarchy__apply_metadata_from_raw_wording(pack, INSTANCE_LEAFNAME_MD_HL,
		Wordings__one_word(exf->unextended_filename));
	Hierarchy__apply_metadata_from_number(pack, INSTANCE_FILE_IS_BINARY_MD_HL,
		(inter_ti) exf->file_is_binary);
	switch (exf->file_ownership) {
		case OWNED_BY_THIS_PROJECT:
			Hierarchy__apply_metadata_from_number(pack, INSTANCE_FILE_OWNED_MD_HL, 1);
			break;
		case OWNED_BY_ANOTHER_PROJECT:
			Hierarchy__apply_metadata_from_number(pack, INSTANCE_FILE_OWNED_BY_OTHER_MD_HL, 1);
			break;
		case OWNED_BY_SPECIFIC_PROJECT:
			Hierarchy__apply_metadata(pack, INSTANCE_FILE_OWNER_MD_HL, exf->IFID_of_owner);
			break;
	}

}
#line 62 "inform7/runtime-module/Chapter 5/Multimedia.w"
;
}

#line 122 "inform7/runtime-module/Chapter 5/Multimedia.w"
void RTMultimedia__internal_compilation_agent(compilation_subtask *t) {
	internal_files_data *inf = RETRIEVE_POINTER_internal_files_data(t->data);
	wording W = inf->name;
	package_request *P = Hierarchy__local_package_to(INTERNAL_FILES_HAP, inf->where_created);
	inter_name *inf_iname = Hierarchy__make_iname_with_memo(INTERNAL_FILE_HL, P, W);
	
{
#line 132 "inform7/runtime-module/Chapter 5/Multimedia.w"
	package_request *pack = RTInstances__package(inf->as_instance);
	Hierarchy__apply_metadata_from_iname(pack, INSTANCE_FILE_VALUE_MD_HL, inf_iname);
	Hierarchy__apply_metadata_from_filename(pack, INSTANCE_LEAFNAME_MD_HL,
		inf->local_filename);
	Hierarchy__apply_metadata_from_number(pack, INSTANCE_INTERNAL_FILE_FORMAT_MD_HL,
		(inter_ti) inf->file_format);
	Hierarchy__apply_metadata_from_number(pack, INSTANCE_INTERNAL_FILE_ID_MD_HL,
		(inter_ti) inf->resource_id);

}
#line 127 "inform7/runtime-module/Chapter 5/Multimedia.w"
;
	
{
#line 142 "inform7/runtime-module/Chapter 5/Multimedia.w"
	packaging_state save = EmitArrays__begin_word(inf_iname, K_value);
	EmitArrays__iname_entry(Hierarchy__find(AUXF_MAGIC_VALUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(AUXF_STATUS_IS_CLOSED_HL));
	EmitArrays__numeric_entry((inter_ti) inf->file_format);
	EmitArrays__numeric_entry(0);
	EmitArrays__text_entry(Filenames__get_leafname(inf->local_filename));
	EmitArrays__iname_entry(RTBibliographicData__IFID_iname());
	EmitArrays__numeric_entry((inter_ti) inf->resource_id);
	EmitArrays__end(save);

}
#line 128 "inform7/runtime-module/Chapter 5/Multimedia.w"
;
}

#line 20 "inform7/runtime-module/Chapter 5/Tables.w"
table_compilation_data RTTables__new_table(parse_node *PN, table *t, wording W) {
	table_compilation_data tcd;
	tcd.table_package = NULL;
	tcd.table_identifier = NULL;
	tcd.name_for_metadata = W;
	tcd.where_created = PN;
	tcd.translated = FALSE;
	tcd.translated_name = NULL;
	tcd.translated_iname = NULL;
	return tcd;
}

#line 32 "inform7/runtime-module/Chapter 5/Tables.w"
package_request *RTTables__package(table *t) {
	if (t->compilation_data.table_package == NULL)
		t->compilation_data.table_package =
			Hierarchy__local_package_to(TABLES_HAP, t->compilation_data.where_created);
	return t->compilation_data.table_package;
}

#line 39 "inform7/runtime-module/Chapter 5/Tables.w"
inter_name *RTTables__identifier(table *t) {
	if (t->compilation_data.table_identifier == NULL)
		t->compilation_data.table_identifier =
			Hierarchy__make_iname_in(TABLE_DATA_HL, RTTables__package(t));
	return t->compilation_data.table_identifier;
}

#line 46 "inform7/runtime-module/Chapter 5/Tables.w"
inter_name *RTTables__id_translated(table *t) {
	if (Str__len(t->compilation_data.translated_name) == 0) return NULL;
	if (t->compilation_data.translated_iname == NULL) {
		t->compilation_data.translated_iname = InterNames__explicitly_named(
			t->compilation_data.translated_name, RTTables__package(t));
		Hierarchy__make_available(t->compilation_data.translated_iname);
	}
	return t->compilation_data.translated_iname;
}

#line 56 "inform7/runtime-module/Chapter 5/Tables.w"
void RTTables__translate(table *t, wording W) {
	if (t->compilation_data.translated) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatesTableAlready),
			"this table has already been translated",
			"so there must be some duplication somewhere.");
		return;
	}
	t->compilation_data.translated = TRUE;
	t->compilation_data.translated_name = Str__new();
	WRITE_TO(t->compilation_data.translated_name, "%N", Wordings__first_wn(W));
}

#line 72 "inform7/runtime-module/Chapter 5/Tables.w"
void RTTables__compile(void) {
	table *t;
	LOOP_OVER(t, table)
		if (t->amendment_of == FALSE) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "table '%W'", t->compilation_data.name_for_metadata);
			Sequence__queue(&RTTables__compilation_agent, STORE_POINTER_table(t), desc);
		}
}

#line 82 "inform7/runtime-module/Chapter 5/Tables.w"
void RTTables__compilation_agent(compilation_subtask *ct) {
	table *t = RETRIEVE_POINTER_table(ct->data);
	current_sentence = t->table_created_at->source_table;
	int blanks_array_hwm = 0; 
	
{
#line 98 "inform7/runtime-module/Chapter 5/Tables.w"
	int words_used = 0;
	current_sentence = t->table_created_at->source_table;
	
{
#line 112 "inform7/runtime-module/Chapter 5/Tables.w"
	for (int j=0; j<t->no_columns; j++) {
		
{
#line 134 "inform7/runtime-module/Chapter 5/Tables.w"
	packaging_state save = EmitArrays__begin_bounded(RTTables__tcu_iname(&(t->columns[j])), K_value);

	table_column *tc = t->columns[j].column_identity;
	LOGIF(TABLES, "Compiling column: $C\n", tc);

	kind *K = Tables__Columns__get_kind(tc);
	int bits = 0; 
	
{
#line 197 "inform7/runtime-module/Chapter 5/Tables.w"
	if (Kinds__Behaviour__can_exchange(K)) 					  bits += TB_COLUMN_CANEXCHANGE;
	if ((Kinds__Behaviour__uses_signed_comparisons(K)) ||
		 (Kinds__FloatingPoint__uses_floating_point(K)))	  bits += TB_COLUMN_SIGNED;
	if (Kinds__FloatingPoint__uses_floating_point(K)) 		  bits += TB_COLUMN_REAL;
	if (Kinds__Behaviour__uses_block_values(K)) 		      bits += TB_COLUMN_ALLOCATED;

	if ((K_understanding) && (Kinds__eq(K, K_understanding))) bits = TB_COLUMN_TOPIC;

	if (RTTables__requires_blanks_bitmap(K) == FALSE) 		  bits += TB_COLUMN_NOBLANKBITS;
	if (t->preserve_row_order_at_run_time) 					  bits += TB_COLUMN_DONTSORTME;

	inter_name *bits_iname = Hierarchy__make_iname_in(COLUMN_BITS_HL,
		RTTables__tcu_package(&(t->columns[j])));
	Emit__numeric_constant(bits_iname, (inter_ti) bits);
	EmitArrays__iname_entry(bits_iname);
	inter_name *identity_iname = Hierarchy__make_iname_in(COLUMN_IDENTITY_HL,
		RTTables__tcu_package(&(t->columns[j])));
	Emit__iname_constant(identity_iname, K_value, RTTableColumns__id_iname(tc));
	if (bits & TB_COLUMN_NOBLANKBITS) {
		EmitArrays__null_entry();
	} else {
		inter_name *blanks_iname = Hierarchy__make_iname_in(COLUMN_BLANKS_HL,
			RTTables__tcu_package(&(t->columns[j])));
		Emit__numeric_constant(blanks_iname, (inter_ti) blanks_array_hwm);
		EmitArrays__iname_entry(blanks_iname);
	}
	words_used += 2;

}
#line 141 "inform7/runtime-module/Chapter 5/Tables.w"
;

	int e = 0; 

	for (parse_node *cell = t->columns[j].entries->down; cell; cell = cell->next) {
		
{
#line 230 "inform7/runtime-module/Chapter 5/Tables.w"
	current_sentence = cell;
	if (Annotations__read_int(cell, table_cell_unspecified_ANNOT)) {
		
{
#line 271 "inform7/runtime-module/Chapter 5/Tables.w"
	if (t->fill_in_blanks == FALSE) EmitArrays__iname_entry(Hierarchy__find(TABLE_NOVALUE_HL));
	else DefaultValues__array_entry(K, EMPTY_WORDING, "table entry");

}
#line 232 "inform7/runtime-module/Chapter 5/Tables.w"
;
	} else {
		#ifdef IF_MODULE
		if (bits & TB_COLUMN_TOPIC) {
			wording W = Node__get_text(cell);
			EmitArrays__generic_entry(CompileRvalues__compile_understanding(W));
		} else {
		#endif
			parse_node *val = Node__get_evaluation(cell);
			if (Specifications__is_kind_like(val)) EmitArrays__numeric_entry(0);
			else if (val == NULL) internal_error("Valueless cell");
			else CompileValues__to_array_entry_of_kind(val, K);
		#ifdef IF_MODULE
		}
		#endif
	}
	words_used++;

}
#line 146 "inform7/runtime-module/Chapter 5/Tables.w"
;
		
{
#line 168 "inform7/runtime-module/Chapter 5/Tables.w"
	if ((bits & TB_COLUMN_NOBLANKBITS) == 0) {
		e++; if ((e % 8) == 0) blanks_array_hwm++;
	}

}
#line 147 "inform7/runtime-module/Chapter 5/Tables.w"
;
		words_used++;
	}
	int blank_count = t->blank_rows;
	if ((blank_count == 0) && (t->columns[j].entries->down == NULL)) blank_count = 1;
	for (int br = 0; br < blank_count; br++) {
		
{
#line 271 "inform7/runtime-module/Chapter 5/Tables.w"
	if (t->fill_in_blanks == FALSE) EmitArrays__iname_entry(Hierarchy__find(TABLE_NOVALUE_HL));
	else DefaultValues__array_entry(K, EMPTY_WORDING, "table entry");

}
#line 153 "inform7/runtime-module/Chapter 5/Tables.w"
;
		
{
#line 168 "inform7/runtime-module/Chapter 5/Tables.w"
	if ((bits & TB_COLUMN_NOBLANKBITS) == 0) {
		e++; if ((e % 8) == 0) blanks_array_hwm++;
	}

}
#line 154 "inform7/runtime-module/Chapter 5/Tables.w"
;
		words_used++;
	}
	
{
#line 173 "inform7/runtime-module/Chapter 5/Tables.w"
	if ((bits & TB_COLUMN_NOBLANKBITS) == 0) {
		if ((e % 8) != 0) blanks_array_hwm++; 
	}

}
#line 157 "inform7/runtime-module/Chapter 5/Tables.w"
;

	EmitArrays__end(save);
	LOGIF(TABLES, "Done column: $C\n", tc);

}
#line 113 "inform7/runtime-module/Chapter 5/Tables.w"
;
	}
	packaging_state save = EmitArrays__begin_bounded(RTTables__identifier(t), K_value);
	for (int j=0; j<t->no_columns; j++) {
		EmitArrays__iname_entry(RTTables__tcu_iname(&(t->columns[j])));
	}
	EmitArrays__end(save);
	words_used += t->no_columns + 1;

}
#line 100 "inform7/runtime-module/Chapter 5/Tables.w"
;
	t->approximate_array_space_needed = words_used;

}
#line 86 "inform7/runtime-module/Chapter 5/Tables.w"
;
	
{
#line 312 "inform7/runtime-module/Chapter 5/Tables.w"
	Hierarchy__apply_metadata_from_wording(RTTables__package(t),
		TABLE_NAME_MD_HL, t->compilation_data.name_for_metadata);
	inter_name *iname = Hierarchy__make_iname_in(TABLE_ID_HL, RTTables__package(t));
	Emit__numeric_constant(iname, 0);
	TEMPORARY_TEXT(S)
	WRITE_TO(S, "%+W", Node__get_text(t->headline_fragment));
	Hierarchy__apply_metadata(RTTables__package(t), TABLE_PNAME_MD_HL, S);
	DISCARD_TEXT(S)
	for (table_contribution *tc = t->table_created_at; tc; tc = tc->next) {
		package_request *R =
			Hierarchy__package_within(TABLE_CONTRIBUTION_HAP,
				RTTables__package(t));
		Hierarchy__apply_metadata_from_number(R, TABLE_CONTRIBUTION_AT_MD_HL,
			(inter_ti) Wordings__first_wn(Node__get_text(tc->source_table)));
	}
	Hierarchy__apply_metadata_from_number(RTTables__package(t),
		TABLE_ROWS_MD_HL, (inter_ti) Tables__get_no_rows(t));
	Hierarchy__apply_metadata_from_number(RTTables__package(t),
		TABLE_BLANK_ROWS_MD_HL, (inter_ti) t->blank_rows);
	if (Wordings__nonempty(t->blank_rows_for_each_text))
		Hierarchy__apply_metadata_from_raw_wording(RTTables__package(t),
			TABLE_BLANK_ROWS_FOR_MD_HL, t->blank_rows_for_each_text);
	if (t->first_column_by_definition) {
		Hierarchy__apply_metadata_from_number(RTTables__package(t),
			TABLE_DEFINES_MD_HL, 1);
		Hierarchy__apply_metadata_from_raw_wording(RTTables__package(t),
			TABLE_DEFINES_TEXT_MD_HL, Node__get_text(t->where_used_to_define));
		Hierarchy__apply_metadata_from_number(RTTables__package(t),
			TABLE_DEFINES_AT_MD_HL,
			(inter_ti) Wordings__first_wn(Node__get_text(t->where_used_to_define)));
	}

}
#line 87 "inform7/runtime-module/Chapter 5/Tables.w"
;
	
{
#line 275 "inform7/runtime-module/Chapter 5/Tables.w"
	for (int j=0; j<t->no_columns; j++) {
		table_column *tc = t->columns[j].column_identity;
		if (RTTables__requires_blanks_bitmap(Tables__Columns__get_kind(tc)) == FALSE)
			continue;
		inter_name *iname = Hierarchy__make_iname_in(COLUMN_BLANK_DATA_HL,
			RTTables__tcu_package(&(t->columns[j])));
		packaging_state save = EmitArrays__begin_byte(iname, K_number);
		int current_bit = 1, byte_so_far = 0;
		
{
#line 290 "inform7/runtime-module/Chapter 5/Tables.w"
	parse_node *cell;
	for (cell = t->columns[j].entries->down; cell; cell = cell->next) {
		if ((Annotations__read_int(cell, table_cell_unspecified_ANNOT))
			&& (t->fill_in_blanks == FALSE))
			byte_so_far += current_bit;
		current_bit = current_bit*2;
		if (current_bit == 256) 
{
#line 308 "inform7/runtime-module/Chapter 5/Tables.w"
	EmitArrays__numeric_entry((inter_ti) byte_so_far);
	byte_so_far = 0; current_bit = 1;

}
#line 296 "inform7/runtime-module/Chapter 5/Tables.w"
;
	}

}
#line 283 "inform7/runtime-module/Chapter 5/Tables.w"
;
		
{
#line 300 "inform7/runtime-module/Chapter 5/Tables.w"
	int k;
	for (k = 0; k < t->blank_rows; k++) {
		byte_so_far += current_bit;
		current_bit = current_bit*2;
		if (current_bit == 256) 
{
#line 308 "inform7/runtime-module/Chapter 5/Tables.w"
	EmitArrays__numeric_entry((inter_ti) byte_so_far);
	byte_so_far = 0; current_bit = 1;

}
#line 304 "inform7/runtime-module/Chapter 5/Tables.w"
;
	}

}
#line 284 "inform7/runtime-module/Chapter 5/Tables.w"
;
		if (current_bit != 1) 
{
#line 308 "inform7/runtime-module/Chapter 5/Tables.w"
	EmitArrays__numeric_entry((inter_ti) byte_so_far);
	byte_so_far = 0; current_bit = 1;

}
#line 285 "inform7/runtime-module/Chapter 5/Tables.w"
;
		EmitArrays__end(save);
	}

}
#line 88 "inform7/runtime-module/Chapter 5/Tables.w"
;
	Hierarchy__apply_metadata_from_iname(RTTables__package(t), TABLE_VALUE_MD_HL,
		RTTables__identifier(t));
	if (t == TheScore__ranking_table())
		Hierarchy__apply_metadata_from_number(RTTables__package(t), RANKING_TABLE_MD_HL, 1);
	inter_name *translated = RTTables__id_translated(t);
	if (translated) Emit__iname_constant(translated, K_value, RTTables__identifier(t));
}

#line 349 "inform7/runtime-module/Chapter 5/Tables.w"
int RTTables__requires_blanks_bitmap(kind *K) {
	if (K == NULL) return FALSE;
	if (Kinds__Behaviour__is_object(K)) return FALSE;
	if (Kinds__Behaviour__is_an_enumeration(K)) return FALSE;
	return TRUE;
}

#line 366 "inform7/runtime-module/Chapter 5/Tables.w"
table_column_usage_compilation_data RTTables__new_tcu_compilation_data(table *t) {
	table_column_usage_compilation_data tcucd;
	tcucd.owning_table = t;
	tcucd.tcu_package = NULL;
	tcucd.tcu_iname = NULL;
	return tcucd;
}

#line 377 "inform7/runtime-module/Chapter 5/Tables.w"
package_request *RTTables__tcu_package(table_column_usage *tcu) {
	if (tcu->compilation_data.tcu_package == NULL)
		tcu->compilation_data.tcu_package =
			Hierarchy__package_within(TABLE_COLUMN_USAGES_HAP,
				RTTables__package(tcu->compilation_data.owning_table));
	return tcu->compilation_data.tcu_package;
}

#line 385 "inform7/runtime-module/Chapter 5/Tables.w"
inter_name *RTTables__tcu_iname(table_column_usage *tcu) {
	if (tcu->compilation_data.tcu_iname == NULL)
		tcu->compilation_data.tcu_iname =
			Hierarchy__make_iname_in(COLUMN_DATA_HL, RTTables__tcu_package(tcu));
	return tcu->compilation_data.tcu_iname;
}

#line 395 "inform7/runtime-module/Chapter 5/Tables.w"
table *RTTables__table_defining_this(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->named_values_created_with_table;
}

#line 400 "inform7/runtime-module/Chapter 5/Tables.w"
void RTTables__defines(table *t, kind *K) {
	if (K == NULL) internal_error("no such kind");
	K->construct->named_values_created_with_table = t;
}

#line 19 "inform7/runtime-module/Chapter 5/Table Columns.w"
table_column_compilation_data RTTableColumns__new_compilation_data(table_column *tc) {
	table_column_compilation_data tccd;
	tccd.where_from = current_sentence;
	tccd.tc_package = NULL;
	tccd.id_iname = NULL;
	tccd.translated = FALSE;
	tccd.translated_name = NULL;
	tccd.translated_iname = NULL;
	return tccd;
}

#line 30 "inform7/runtime-module/Chapter 5/Table Columns.w"
package_request *RTTableColumns__package(table_column *tc) {
	if (tc->compilation_data.tc_package == NULL)
		tc->compilation_data.tc_package =
			Hierarchy__local_package_to(TABLE_COLUMNS_HAP, tc->compilation_data.where_from);
	return tc->compilation_data.tc_package;
}

#line 37 "inform7/runtime-module/Chapter 5/Table Columns.w"
inter_name *RTTableColumns__id_iname(table_column *tc) {
	if (tc->compilation_data.id_iname == NULL)
		tc->compilation_data.id_iname =
			Hierarchy__make_iname_in(TABLE_COLUMN_ID_HL, RTTableColumns__package(tc));
	return tc->compilation_data.id_iname;
}

#line 44 "inform7/runtime-module/Chapter 5/Table Columns.w"
inter_name *RTTableColumns__id_translated(table_column *tc) {
	if (Str__len(tc->compilation_data.translated_name) == 0) return NULL;
	if (tc->compilation_data.translated_iname == NULL) {
		tc->compilation_data.translated_iname = InterNames__explicitly_named(
			tc->compilation_data.translated_name, RTTableColumns__package(tc));
		Hierarchy__make_available(tc->compilation_data.translated_iname);
	}
	return tc->compilation_data.translated_iname;
}

#line 54 "inform7/runtime-module/Chapter 5/Table Columns.w"
void RTTableColumns__translate(table_column *tc, wording W) {
	if (tc->compilation_data.translated) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatesTableColumnAlready),
			"this table column has already been translated",
			"so there must be some duplication somewhere.");
		return;
	}
	tc->compilation_data.translated = TRUE;
	tc->compilation_data.translated_name = Str__new();
	WRITE_TO(tc->compilation_data.translated_name, "%N", Wordings__first_wn(W));
}

#line 73 "inform7/runtime-module/Chapter 5/Table Columns.w"
void RTTableColumns__compile(void) {
	table_column *tc;
	LOOP_OVER(tc, table_column) {
		package_request *pack = RTTableColumns__package(tc);
		Emit__numeric_constant(RTTableColumns__id_iname(tc), 0); 
		inter_name *kind_iname = Hierarchy__make_iname_in(TABLE_COLUMN_KIND_MD_HL, pack);
		RTKindIDs__define_constant_as_strong_id(kind_iname, Tables__Columns__get_kind(tc));
		Hierarchy__apply_metadata_from_raw_wording(pack,
			TABLE_COLUMN_NAME_MD_HL, Nouns__nominative_singular(tc->name));
		TEMPORARY_TEXT(conts)
		Kinds__Textual__write_plural(conts, Tables__Columns__get_kind(tc));
		Hierarchy__apply_metadata(pack, TABLE_COLUMN_CONTENTS_MD_HL, conts);
		DISCARD_TEXT(conts)
		inter_name *translated = RTTableColumns__id_translated(tc);
		if (translated) Emit__iname_constant(translated, K_value, RTTableColumns__id_iname(tc));
	}
}

#line 17 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
dialogue_beat_compilation_data RTDialogueBeats__new_beat(parse_node *PN, dialogue_beat *db) {
	dialogue_beat_compilation_data dbcd;
	dbcd.where_created = PN;
	dbcd.available_function = NULL;
	dbcd.relevant_function = NULL;
	dbcd.structure_array = NULL;
	dbcd.beat_array_iname = NULL;
	return dbcd;
}

#line 27 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
package_request *RTDialogueBeats__package(dialogue_beat *db) {
	if (db->as_instance == NULL) internal_error("not available yet");
	return RTInstances__package(db->as_instance);
}

#line 32 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
inter_name *RTDialogueBeats__iname(dialogue_beat *db) {
	return RTInstances__value_iname(db->as_instance);
}

#line 36 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
inter_name *RTDialogueBeats__available_fn_iname(dialogue_beat *db) {
	if (db->compilation_data.available_function == NULL)
		db->compilation_data.available_function =
			Hierarchy__make_iname_in(BEAT_AVAILABLE_FN_HL, RTDialogueBeats__package(db));
	return db->compilation_data.available_function;
}

#line 43 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
inter_name *RTDialogueBeats__relevant_fn_iname(dialogue_beat *db) {
	if (db->compilation_data.relevant_function == NULL)
		db->compilation_data.relevant_function =
			Hierarchy__make_iname_in(BEAT_RELEVANT_FN_HL, RTDialogueBeats__package(db));
	return db->compilation_data.relevant_function;
}

#line 50 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
inter_name *RTDialogueBeats__structure_array_iname(dialogue_beat *db) {
	if (db->compilation_data.structure_array == NULL)
		db->compilation_data.structure_array =
			Hierarchy__make_iname_in(BEAT_STRUCTURE_HL, RTDialogueBeats__package(db));
	return db->compilation_data.structure_array;
}

#line 57 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
inter_name *RTDialogueBeats__beat_array_iname(dialogue_beat *db) {
	if (db->compilation_data.beat_array_iname == NULL)
		db->compilation_data.beat_array_iname =
			Hierarchy__make_iname_in(BEAT_ARRAY_HL, RTDialogueBeats__package(db));
	return db->compilation_data.beat_array_iname;
}

#line 67 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
void RTDialogueBeats__compile(void) {
	int c = 0;
	dialogue_beat *db;
	LOOP_OVER(db, dialogue_beat) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "dialogue beat %d", db->allocation_id);
		Sequence__queue(&RTDialogueBeats__beat_compilation_agent, STORE_POINTER_dialogue_beat(db), desc);
		c++;
	}
	inter_name *iname = Hierarchy__find(AFTER_ACTION_HOOK_HL);
	if (c > 0) {
		Emit__iname_constant(iname, K_value, Hierarchy__find(DIRECTOR_AFTER_ACTION_HL));
	} else {
		Emit__iname_constant(iname, K_value, Hierarchy__find(DO_NOTHING_HL));
	}
	Hierarchy__make_available(iname);
}

#line 85 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
void RTDialogueBeats__compile_starting_beat_entry(void) {
	dialogue_beat *db, *starting_db = NULL;
	LOOP_OVER(db, dialogue_beat) {
		if (db->starting_beat) starting_db = db;
	}
	if (starting_db)
		EmitArrays__iname_entry(RTInstances__value_iname(starting_db->as_instance));
	else
		EmitArrays__numeric_entry(0);
}

#line 96 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
void RTDialogueBeats__beat_compilation_agent(compilation_subtask *ct) {
	dialogue_beat *db = RETRIEVE_POINTER_dialogue_beat(ct->data);
	current_sentence = db->compilation_data.where_created;
	package_request *PR = RTDialogueBeats__package(db);
	inter_name *array_iname = RTDialogueBeats__beat_array_iname(db);
	Hierarchy__apply_metadata_from_iname(PR, BEAT_ARRAY_MD_HL, array_iname);
	int make_availability_function = FALSE, make_relevance_function = FALSE;

	packaging_state save = EmitArrays__begin_word(array_iname, K_value);
	
{
#line 119 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	int conditions = 0;
	for (parse_node *clause = db->cue_at->down; clause; clause = clause->next) {
		int c = Annotations__read_int(clause, dialogue_beat_clause_ANNOT);
		if ((c == IF_DBC) || (c == UNLESS_DBC)) conditions++;
	}
	if ((db->immediately_after) ||
		(LinkedLists__len(db->some_time_after) > 0) ||
		(LinkedLists__len(db->some_time_before) > 0) ||
		(conditions > 0) ||
		(db->during_scene)) {
		make_availability_function = TRUE;
		EmitArrays__iname_entry(RTDialogueBeats__available_fn_iname(db));
	} else {
		EmitArrays__numeric_entry(0);
	}

}
#line 105 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	
{
#line 136 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	if (LinkedLists__len(db->about_list) > 0) {
		make_relevance_function = TRUE;
		EmitArrays__iname_entry(RTDialogueBeats__relevant_fn_iname(db));
	} else {
		EmitArrays__numeric_entry(0);
	}

}
#line 106 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	
{
#line 144 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	EmitArrays__iname_entry(RTDialogueBeats__structure_array_iname(db));

}
#line 107 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	
{
#line 147 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	if (db->as_scene)
		EmitArrays__iname_entry(RTInstances__value_iname(Scenes__get_instance(db->as_scene)));
	else
		EmitArrays__numeric_entry(0);

}
#line 108 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	
{
#line 153 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	int player_speaks = -1;
	linked_list *L = NEW_LINKED_LIST(instance);
	RTDialogueBeats__find_speakers_r(L, db->root, &player_speaks);
	if (player_speaks == 0) EmitArrays__numeric_entry(1);
	else if (LinkedLists__len(L) > 0) {
		instance *I;
		LOOP_OVER_LINKED_LIST(I, instance, L) {
			EmitArrays__iname_entry(RTInstances__value_iname(I));
			break;
		}
	} else EmitArrays__numeric_entry(0);

}
#line 109 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	
{
#line 166 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	int player_speaks = -1;
	linked_list *L = db->required;
	if ((LinkedLists__len(L) == 0) && (db->requiring_nothing == FALSE)) {
		L = NEW_LINKED_LIST(instance);
		RTDialogueBeats__find_speakers_r(L, db->root, &player_speaks);
	}
	if (player_speaks == 0) EmitArrays__numeric_entry(1);
	instance *I;
	LOOP_OVER_LINKED_LIST(I, instance, L)
		EmitArrays__iname_entry(RTInstances__value_iname(I));
	EmitArrays__numeric_entry(0);

}
#line 110 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	EmitArrays__end(save);

	if (make_availability_function) 
{
#line 179 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	packaging_state save = Functions__begin(RTDialogueBeats__available_fn_iname(db));
	local_variable *latest = LocalVariables__new_internal_commented(TL_IS_8550, TL_IS_8551);
	LocalVariables__set_kind(latest, K_dialogue_beat);
	inter_symbol *latest_s = LocalVariables__declare(latest);
	if (db->during_scene) 
{
#line 191 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NE_BIP);
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_object, Hierarchy__find(SCENE_STATUS_HL));
				EmitCode__val_number((inter_ti) db->during_scene->allocation_id);
			EmitCode__up();
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__rfalse();
		EmitCode__up();
	EmitCode__up();

}
#line 183 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	if (db->immediately_after) 
{
#line 209 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NE_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, latest_s);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			
{
#line 223 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		instance *I = Rvalues__to_instance(db->immediately_after);
		if (I) {
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, latest_s);
				EmitCode__val_iname(K_dialogue_beat, RTInstances__value_iname(I));
			EmitCode__up();
		} else {
			pcalc_prop *prop = Propositions__negate(Descriptions__to_proposition(db->immediately_after));
			if (prop) {
				TypecheckPropositions__type_check(prop,
					TypecheckPropositions__tc_no_problem_reporting());
				CompilePropositions__to_test_as_condition(Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, latest), prop);
			} else {
				internal_error("cannot test");
			}
		}
		EmitCode__code();
		EmitCode__down();
			EmitCode__rfalse();
		EmitCode__up();
	EmitCode__up();

}
#line 218 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
		EmitCode__up();
	EmitCode__up();

}
#line 184 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	
{
#line 249 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	parse_node *desc;
	LOOP_OVER_LINKED_LIST(desc, parse_node, db->some_time_after) {
		int negate_me = FALSE;
		
{
#line 260 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	instance *I = Rvalues__to_instance(desc);
	pcalc_prop *prop = NULL;
	adjective *adj = EitherOrProperties__as_adjective(P_performed);
	if (I) {
		prop = AdjectivalPredicates__new_atom(adj, negate_me, Terms__new_constant(desc));
	} else {
		pcalc_prop *exists = Atoms__QUANTIFIER_new(exists_quantifier, 0, 0);
		pcalc_prop *domain = KindPredicates__new_atom(K_dialogue_beat, Terms__new_variable(0));
		pcalc_prop *performed = AdjectivalPredicates__new_atom(adj, negate_me, Terms__new_variable(0));
		pcalc_prop *desc_prop = Descriptions__to_proposition(desc);
		prop = Propositions__concatenate(exists,
					Propositions__concatenate(domain,
						Propositions__concatenate(performed,
							desc_prop)));
	}
	prop = Propositions__negate(prop);
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_no_problem_reporting());
		CompilePropositions__to_test_as_condition(NULL, prop);
		EmitCode__code();
		EmitCode__down();
			EmitCode__rfalse();
		EmitCode__up();
	EmitCode__up();

}
#line 252 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	}
	LOOP_OVER_LINKED_LIST(desc, parse_node, db->some_time_before) {
		int negate_me = TRUE;
		
{
#line 260 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	instance *I = Rvalues__to_instance(desc);
	pcalc_prop *prop = NULL;
	adjective *adj = EitherOrProperties__as_adjective(P_performed);
	if (I) {
		prop = AdjectivalPredicates__new_atom(adj, negate_me, Terms__new_constant(desc));
	} else {
		pcalc_prop *exists = Atoms__QUANTIFIER_new(exists_quantifier, 0, 0);
		pcalc_prop *domain = KindPredicates__new_atom(K_dialogue_beat, Terms__new_variable(0));
		pcalc_prop *performed = AdjectivalPredicates__new_atom(adj, negate_me, Terms__new_variable(0));
		pcalc_prop *desc_prop = Descriptions__to_proposition(desc);
		prop = Propositions__concatenate(exists,
					Propositions__concatenate(domain,
						Propositions__concatenate(performed,
							desc_prop)));
	}
	prop = Propositions__negate(prop);
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_no_problem_reporting());
		CompilePropositions__to_test_as_condition(NULL, prop);
		EmitCode__code();
		EmitCode__down();
			EmitCode__rfalse();
		EmitCode__up();
	EmitCode__up();

}
#line 256 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	}

}
#line 185 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	
{
#line 288 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	current_sentence = db->cue_at;
	for (parse_node *clause = db->cue_at->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		int c = Annotations__read_int(clause, dialogue_beat_clause_ANNOT);
		switch (c) {
			case IF_DBC:
			case UNLESS_DBC: {
				Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
				wording A = GET_RW(dialogue_beat_clause_NTM, 1);
				if (Preform__parse_nt_against_word_range(s_condition_NTM, A, NULL, NULL)) {
					parse_node *cond = most_recent_result_p;
					if (Dash__validate_conditional_clause(cond)) {
						EmitCode__inv(IF_BIP);
						EmitCode__down();
							if (c == IF_DBC) {
								EmitCode__inv(NOT_BIP);
								EmitCode__down();
							}
							CompileValues__to_code_val_of_kind(cond, K_truth_state);
							if (c == IF_DBC) {
								EmitCode__up();
							}
							EmitCode__code();
							EmitCode__down();
								EmitCode__rfalse();
							EmitCode__up();
						EmitCode__up();
					}
				} else {
					Problems__quote_source(1, current_sentence);
					Problems__quote_wording(2, A);
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
					Problems__issue_problem_segment(
						"This dialogue beat (%1) seems to be performed depending "
						"on whether or not '%2', "
						"but I can't make sense of that condition.");
					Problems__issue_problem_end();
				}
				break;
			}
		}
	}

}
#line 186 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	EmitCode__rtrue();
	Functions__end(save);

}
#line 113 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	if (make_relevance_function) 
{
#line 332 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	packaging_state save = Functions__begin(RTDialogueBeats__relevant_fn_iname(db));
	local_variable *pool = LocalVariables__new_internal_commented(TL_IS_8552, TL_IS_8553);
	local_variable *set = LocalVariables__new_internal_commented(TL_IS_8554, TL_IS_8555);
	local_variable *iv = LocalVariables__new_internal_commented(TL_IS_8556, TL_IS_8557);
	local_variable *topic = LocalVariables__new_internal_commented(TL_IS_8558, TL_IS_8559);
	inter_symbol *pool_s = LocalVariables__declare(pool);
	inter_symbol *set_s = LocalVariables__declare(set);
	inter_symbol *iv_s = LocalVariables__declare(iv);
	inter_symbol *topic_s = LocalVariables__declare(topic);
	
{
#line 346 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, set_s);
		EmitCode__code();
		EmitCode__down();
			parse_node *desc;
			LOOP_OVER_LINKED_LIST(desc, parse_node, db->about_list) {
				instance *I = Rvalues__to_instance(desc);
				if (I) {
					EmitCode__call(Hierarchy__find(DIRECTOR_ADD_LIVE_SUBJECT_LIST_HL));
					EmitCode__down();
						EmitCode__val_iname(K_value, RTInstances__value_iname(I));
					EmitCode__up();
				}
			}
			EmitCode__rtrue();
		EmitCode__up();
	EmitCode__up();

	inter_symbol *loop_label = EmitCode__reserve_label(TL_IS_8560);
	EmitCode__place_label(loop_label);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, topic_s);
		EmitCode__inv(LOOKUP_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, pool_s);
			EmitCode__val_symbol(K_value, iv_s);
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NE_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, topic_s);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			LOOP_OVER_LINKED_LIST(desc, parse_node, db->about_list) {
				instance *I = Rvalues__to_instance(desc);
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					if (I) {
						EmitCode__inv(EQ_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, topic_s);
							EmitCode__val_iname(K_value, RTInstances__value_iname(I));
						EmitCode__up();
					} else {
						pcalc_prop *prop = Descriptions__to_unbound_proposition(desc);
						if (prop) {
							TypecheckPropositions__type_check(prop,
								TypecheckPropositions__tc_no_problem_reporting());
							CompilePropositions__to_test_as_condition(
								Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, topic), prop);
						} else {
							internal_error("cannot test");
						}
					}
					EmitCode__code();
					EmitCode__down();
						EmitCode__rtrue();
					EmitCode__up();
				EmitCode__up();
			}
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, iv_s);
			EmitCode__up();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(loop_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__rfalse();

}
#line 341 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	EmitCode__rfalse();
	Functions__end(save);

}
#line 114 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
	
{
#line 427 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
	packaging_state save =
		EmitArrays__begin_word(RTDialogueBeats__structure_array_iname(db), K_value);
	RTDialogueBeats__compile_structure_r(db->root, 1);
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);

}
#line 115 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
;
}

#line 434 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
void RTDialogueBeats__compile_structure_r(dialogue_node *dn, inter_ti depth) {
	while (dn) {
		if (dn->if_line) {
			EmitArrays__numeric_entry(depth + 100);
			EmitArrays__iname_entry(RTInstances__value_iname(dn->if_line->as_instance));
		} else if (dn->if_choice) {
			EmitArrays__numeric_entry(depth + 200);
			EmitArrays__iname_entry(RTInstances__value_iname(dn->if_choice->as_instance));
		} else if (dn->if_decision) {
			EmitArrays__numeric_entry(depth + 300);
			EmitArrays__numeric_entry((inter_ti) (dn->if_decision->decision_type));
		} else internal_error("unimplemented dialogue node compilation");
		if (dn->child_node)
			RTDialogueBeats__compile_structure_r(dn->child_node, depth+1);
		dn = dn->next_node;
	}
}

#line 453 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
void RTDialogueBeats__log_r(dialogue_node *dn) {
	while (dn) {
		if (dn->if_line)
			LOG("Line %d = %W\n",
				dn->if_line->allocation_id, Node__get_text(dn->if_line->compilation_data.where_created));
		if (dn->if_choice)
			LOG("Choice %d = %W\n",
				dn->if_choice->allocation_id, Node__get_text(dn->if_choice->compilation_data.where_created));
		if (dn->child_node) {
			if (dn->child_node->parent_node != dn) LOG("*** Broken parentage ***\n");
			LOG_INDENT;
			RTDialogueBeats__log_r(dn->child_node);
			LOG_OUTDENT;
		}
		dn = dn->next_node;
	}
}

#line 472 "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w"
void RTDialogueBeats__find_speakers_r(linked_list *L, dialogue_node *dn, int *player_speaks) {
	while (dn) {
		if (dn->if_line) {
			if (dn->if_line->speaker_is_player) {
				if (*player_speaks == -1) *player_speaks = LinkedLists__len(L);
			} else {
				instance *I = RTDialogueLines__speaker_instance(dn->if_line);
				if (I) {
					int already_have_this = FALSE;
					instance *J;
					LOOP_OVER_LINKED_LIST(J, instance, L)
						if (I == J) {
							already_have_this = TRUE;
							break;
						}
					if (already_have_this == FALSE)
						ADD_TO_LINKED_LIST(I, instance, L);
				}
			}
		}
		if (dn->child_node)
			RTDialogueBeats__find_speakers_r(L, dn->child_node, player_speaks);
		dn = dn->next_node;
	}
}

#line 19 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
dialogue_line_compilation_data RTDialogueLines__new(parse_node *PN, dialogue_line *dl) {
	dialogue_line_compilation_data dlcd;
	dlcd.where_created = PN;
	dlcd.available_fn_iname = NULL;
	dlcd.speaker_fn_iname = NULL;
	dlcd.interlocutor_fn_iname = NULL;
	dlcd.mentioning_fn_iname = NULL;
	dlcd.action_fn_iname = NULL;
	dlcd.line_array_iname = NULL;
	return dlcd;
}

#line 31 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
package_request *RTDialogueLines__package(dialogue_line *dl) {
	if (dl->as_instance == NULL) internal_error("not available yet");
	return RTInstances__package(dl->as_instance);
}

#line 36 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
inter_name *RTDialogueLines__line_array_iname(dialogue_line *dl) {
	if (dl->compilation_data.line_array_iname == NULL)
		dl->compilation_data.line_array_iname =
			Hierarchy__make_iname_in(LINE_ARRAY_HL, RTDialogueLines__package(dl));
	return dl->compilation_data.line_array_iname;
}

#line 43 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
inter_name *RTDialogueLines__available_fn_iname(dialogue_line *dl) {
	if (dl->compilation_data.available_fn_iname == NULL)
		dl->compilation_data.available_fn_iname =
			Hierarchy__make_iname_in(LINE_AVAILABLE_FN_HL, RTDialogueLines__package(dl));
	return dl->compilation_data.available_fn_iname;
}

#line 50 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
inter_name *RTDialogueLines__speaker_fn_iname(dialogue_line *dl) {
	if (dl->compilation_data.speaker_fn_iname == NULL)
		dl->compilation_data.speaker_fn_iname =
			Hierarchy__make_iname_in(LINE_SPEAKER_FN_HL, RTDialogueLines__package(dl));
	return dl->compilation_data.speaker_fn_iname;
}

#line 57 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
inter_name *RTDialogueLines__interlocutor_fn_iname(dialogue_line *dl) {
	if (dl->compilation_data.interlocutor_fn_iname == NULL)
		dl->compilation_data.interlocutor_fn_iname =
			Hierarchy__make_iname_in(LINE_INTERLOCUTOR_FN_HL, RTDialogueLines__package(dl));
	return dl->compilation_data.interlocutor_fn_iname;
}

#line 64 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
inter_name *RTDialogueLines__mentioning_fn_iname(dialogue_line *dl) {
	if (dl->compilation_data.mentioning_fn_iname == NULL)
		dl->compilation_data.mentioning_fn_iname =
			Hierarchy__make_iname_in(LINE_MENTIONING_FN_HL, RTDialogueLines__package(dl));
	return dl->compilation_data.mentioning_fn_iname;
}

#line 71 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
inter_name *RTDialogueLines__action_fn_iname(dialogue_line *dl) {
	if (dl->compilation_data.action_fn_iname == NULL)
		dl->compilation_data.action_fn_iname =
			Hierarchy__make_iname_in(LINE_ACTION_FN_HL, RTDialogueLines__package(dl));
	return dl->compilation_data.action_fn_iname;
}

#line 81 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
void RTDialogueLines__compile(void) {
	dialogue_line *dl;
	LOOP_OVER(dl, dialogue_line) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "dialogue line %d", dl->allocation_id);
		Sequence__queue(&RTDialogueLines__line_compilation_agent, STORE_POINTER_dialogue_line(dl), desc);
	}
}

#line 91 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
void RTDialogueLines__line_compilation_agent(compilation_subtask *ct) {
	dialogue_line *dl = RETRIEVE_POINTER_dialogue_line(ct->data);
	current_sentence = dl->compilation_data.where_created;
	package_request *PR = RTDialogueLines__package(dl);
	inter_name *array_iname = RTDialogueLines__line_array_iname(dl);
	int make_availability_function = FALSE, make_speaker_function = FALSE,
		make_interlocutor_function = FALSE,
		make_mentioning_function = FALSE, make_action_function = FALSE;
	linked_list *now_list = NEW_LINKED_LIST(parse_node);
	linked_list *before_list = NEW_LINKED_LIST(parse_node);
	linked_list *after_list = NEW_LINKED_LIST(parse_node);
	
{
#line 122 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	for (parse_node *clause = dl->line_at->down; clause; clause = clause->next) {
		if (Node__is(clause, DIALOGUE_CLAUSE_NT)) {
			int c = Annotations__read_int(clause, dialogue_line_clause_ANNOT);
			switch (c) {
				case NOW_DLC:
					ADD_TO_LINKED_LIST(clause, parse_node, now_list);
					break;
				case BEFORE_DLC:
					ADD_TO_LINKED_LIST(clause, parse_node, before_list);
					break;
				case AFTER_DLC:
					ADD_TO_LINKED_LIST(clause, parse_node, after_list);
					break;
			}
		}
	}

}
#line 102 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	Hierarchy__apply_metadata_from_iname(PR, LINE_ARRAY_MD_HL, array_iname);
	packaging_state save = EmitArrays__begin_word(array_iname, K_value);
	
{
#line 140 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	int conditions = 0;
	for (parse_node *clause = dl->line_at->down; clause; clause = clause->next) {
		int c = Annotations__read_int(clause, dialogue_line_clause_ANNOT);
		if ((c == IF_DLC) || (c == UNLESS_DLC)) conditions++;
	}
	if (conditions > 0) {
		make_availability_function = TRUE;
		EmitArrays__iname_entry(RTDialogueLines__available_fn_iname(dl));
	} else {
		EmitArrays__numeric_entry(0);
	}

}
#line 105 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	
{
#line 153 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	if (dl->speaker_description) {
		instance *I = Rvalues__to_instance(dl->speaker_description);
		if (I) {
			EmitArrays__iname_entry(RTInstances__value_iname(I));
		} else {
			make_speaker_function = TRUE;
			EmitArrays__iname_entry(RTDialogueLines__speaker_fn_iname(dl));
		}
	} else if (dl->speaker_is_player) {
		EmitArrays__numeric_entry(1);
	} else {
		EmitArrays__numeric_entry(0);
	}

}
#line 106 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	
{
#line 168 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	if (dl->interlocutor_description) {
		instance *I = Rvalues__to_instance(dl->interlocutor_description);
		if (I) {
			EmitArrays__iname_entry(RTInstances__value_iname(I));
		} else {
			make_interlocutor_function = TRUE;
			EmitArrays__iname_entry(RTDialogueLines__interlocutor_fn_iname(dl));
		}
	} else if (dl->interlocutor_is_player) {
		EmitArrays__numeric_entry(1);
	} else {
		EmitArrays__numeric_entry(0);
	}

}
#line 107 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	
{
#line 183 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	if (Preform__parse_nt_against_word_range(quoted_text_with_subs_NTM, dl->speech_text, NULL, NULL)) {
		stack_frame *frame = Frames__new_nonphrasal();
		frame->shared_variables = SharedVariables__new_access_list();
		if (AV_performing_dialogue)
			SharedVariables__add_set_to_access_list(
				Frames__get_shared_variable_access_list(),
					AV_performing_dialogue->activity_variables);
		text_substitution *ts =
			TextSubstitutions__new_text_substitution(dl->speech_text, frame, NULL, -1);
		EmitArrays__iname_entry(TextSubstitutions__value_iname(ts));
		Frames__remove_nonphrase_stack_frame();
	} else {
		parse_node *text = NULL;
		if (Preform__parse_nt_against_word_range(s_literal_NTM, dl->speech_text, NULL, NULL)) {
			text = most_recent_result_p;
		} else {
			internal_error("somehow not a literal text");
		}
		CompileValues__to_array_entry_of_kind(text, K_text);
	}

}
#line 108 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	
{
#line 205 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	if ((dl->how_performed) && (dl->how_performed->as_instance))
		EmitArrays__iname_entry(RTInstances__value_iname(dl->how_performed->as_instance));
	else
		EmitArrays__numeric_entry(0);

}
#line 109 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	
{
#line 211 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	int L = LinkedLists__len(dl->mentioning);
	if (L == 0) {
		EmitArrays__numeric_entry(0);
	} else if ((L == 1) && (Rvalues__to_instance(FIRST_IN_LINKED_LIST(parse_node, dl->mentioning)))) {
		instance *I = Rvalues__to_instance(FIRST_IN_LINKED_LIST(parse_node, dl->mentioning));
		EmitArrays__iname_entry(RTInstances__value_iname(I));
	} else {
		make_mentioning_function = TRUE;
		EmitArrays__iname_entry(RTDialogueLines__mentioning_fn_iname(dl));
	}

}
#line 110 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	
{
#line 223 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	if ((LinkedLists__len(now_list) > 0) ||
		(LinkedLists__len(before_list) > 0) ||
		(LinkedLists__len(after_list) > 0))
		make_action_function = TRUE;
	if (make_action_function) {
		EmitArrays__iname_entry(RTDialogueLines__action_fn_iname(dl));
	} else {
		EmitArrays__numeric_entry(0);
	}

}
#line 111 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	
{
#line 234 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	inter_ti flags = 0;
	if (dl->narration) flags |= 1;
	if (dl->without_speaking) flags |= 2;
	EmitArrays__numeric_entry(flags);

}
#line 112 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	EmitArrays__end(save);
	if (make_availability_function) 
{
#line 240 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	packaging_state save = Functions__begin(RTDialogueLines__available_fn_iname(dl));
	
{
#line 246 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	current_sentence = dl->line_at;
	for (parse_node *clause = dl->line_at->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		int c = Annotations__read_int(clause, dialogue_line_clause_ANNOT);
		switch (c) {
			case IF_DLC:
			case UNLESS_DLC: {
				Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
				wording A = GET_RW(dialogue_beat_clause_NTM, 1);
				if (Preform__parse_nt_against_word_range(s_condition_NTM, A, NULL, NULL)) {
					parse_node *cond = most_recent_result_p;
					if (Dash__validate_conditional_clause(cond)) {
						EmitCode__inv(IF_BIP);
						EmitCode__down();
							if (c == IF_DLC) {
								EmitCode__inv(NOT_BIP);
								EmitCode__down();
							}
							CompileValues__to_code_val_of_kind(cond, K_truth_state);
							if (c == IF_DLC) {
								EmitCode__up();
							}
							EmitCode__code();
							EmitCode__down();
								EmitCode__rfalse();
							EmitCode__up();
						EmitCode__up();
					}
				} else {
					Problems__quote_source(1, current_sentence);
					Problems__quote_wording(2, A);
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
					Problems__issue_problem_segment(
						"This dialogue line (%1) seems to be performed depending "
						"on whether or not '%2', "
						"but I can't make sense of that condition.");
					Problems__issue_problem_end();
				}
				break;
			}
		}
	}

}
#line 241 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	EmitCode__rtrue();
	Functions__end(save);

}
#line 114 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	if (make_speaker_function) 
{
#line 290 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	packaging_state save = Functions__begin(RTDialogueLines__speaker_fn_iname(dl));
	local_variable *speaker = LocalVariables__new_internal_commented(TL_IS_8561, TL_IS_8562);
	RTDialogueLines__fn_body_matching(speaker, dl->speaker_description);
	Functions__end(save);

}
#line 115 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	if (make_interlocutor_function) 
{
#line 296 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	packaging_state save = Functions__begin(RTDialogueLines__interlocutor_fn_iname(dl));
	local_variable *interlocutor = LocalVariables__new_internal_commented(TL_IS_8563, TL_IS_8564);
	RTDialogueLines__fn_body_matching(interlocutor, dl->interlocutor_description);
	Functions__end(save);

}
#line 116 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	if (make_mentioning_function) 
{
#line 302 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	packaging_state save = Functions__begin(RTDialogueLines__mentioning_fn_iname(dl));
	local_variable *obj = LocalVariables__new_internal_commented(TL_IS_8565, TL_IS_8566);
	inter_symbol *obj_s = LocalVariables__declare(obj);
	parse_node *desc;
	LOOP_OVER_LINKED_LIST(desc, parse_node, dl->mentioning) {
		instance *I = Rvalues__to_instance(desc);
		if (I) {
			EmitCode__call(Hierarchy__find(DIRECTOR_ADD_LIVE_SUBJECT_LIST_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTInstances__value_iname(I));
			EmitCode__up();
		} else {
			if (Node__is(desc, TEST_VALUE_NT)) desc = desc->down;
			CompileLoops__through_matches(desc, obj);
				EmitCode__call(Hierarchy__find(DIRECTOR_ADD_LIVE_SUBJECT_LIST_HL));
				EmitCode__down();
					EmitCode__val_symbol(K_value, obj_s);
				EmitCode__up();
			EmitCode__up();
		}
	}
	Functions__end(save);

}
#line 117 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
	if (make_action_function) 
{
#line 326 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	packaging_state save = Functions__begin(RTDialogueLines__action_fn_iname(dl));
	local_variable *task = LocalVariables__new_internal_commented(TL_IS_8567, TL_IS_8568);
	inter_symbol *task_s = LocalVariables__declare(task);
	local_variable *speaker = LocalVariables__new_internal_commented(TL_IS_8569, TL_IS_8570);
	LocalVariables__set_kind(speaker, K_object);
	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, task_s);
		EmitCode__code();
		EmitCode__down();
			if (LinkedLists__len(now_list) > 0) {
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_number(1);
					EmitCode__code();
					EmitCode__down();
						parse_node *clause;
						LOOP_OVER_LINKED_LIST(clause, parse_node, now_list)
							
{
#line 378 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	wording CW = Node__get_text(clause);
	Preform__parse_nt_against_word_range(dialogue_line_clause_NTM, CW, NULL, NULL);
	wording NW = GET_RW(dialogue_line_clause_NTM, 1);
	CompileBlocksAndLines__compile_a_now(NW);

}
#line 344 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
					EmitCode__up();
				EmitCode__up();
			}
			if (LinkedLists__len(before_list) > 0) {
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_number(2);
					EmitCode__code();
					EmitCode__down();
						parse_node *clause;
						LOOP_OVER_LINKED_LIST(clause, parse_node, before_list)
							
{
#line 391 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	wording CW = Node__get_text(clause);
	Preform__parse_nt_against_word_range(dialogue_line_clause_NTM, CW, NULL, NULL);
	wording AW = GET_RW(dialogue_line_clause_NTM, 1);
	int silently = FALSE;
	if (Preform__parse_nt_against_word_range(silently_modifier_NTM, AW, NULL, NULL)) {
		silently = TRUE;
		AW = GET_RW(silently_modifier_NTM, 1);
	}
	if (Preform__parse_nt_against_word_range(s_action_pattern_as_value_NTM, AW, NULL, NULL)) {
		parse_node *supplied = most_recent_result_p;
		if (Dash__check_value(supplied, K_stored_action)) {
			if (Rvalues__is_CONSTANT_of_kind(supplied, K_stored_action)) {
				explicit_action *ea = Node__get_constant_explicit_action(supplied);
				if (ea->actor == NULL) {
					parse_node *actor = Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, speaker);
					Dash__check_value(actor, K_object);
					ea->actor = Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, speaker);
				}
				CSIInline__compile_try_action(ea, silently);
			} else {
				EmitCode__call(Hierarchy__find(STORED_ACTION_TY_TRY_HL));
				EmitCode__down();
					CompileValues__to_code_val_of_kind(supplied, K_stored_action);
					if (silently) EmitCode__val_true();
				EmitCode__up();
			}
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(NE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						Hierarchy__find(REASON_THE_ACTION_FAILED_HL));
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__rfalse();
				EmitCode__up();
			EmitCode__up();
		} else {
			internal_error("oops");
		}
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, AW);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
		Problems__issue_problem_segment(
			"This dialogue line (%1) wants to try the action '%2', "
			"but I can't make sense of that.");
		Problems__issue_problem_end();
	}

}
#line 356 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
					EmitCode__up();
				EmitCode__up();
			}
			if (LinkedLists__len(after_list) > 0) {
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_number(3);
					EmitCode__code();
					EmitCode__down();
						parse_node *clause;
						LOOP_OVER_LINKED_LIST(clause, parse_node, after_list)
							
{
#line 391 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
	wording CW = Node__get_text(clause);
	Preform__parse_nt_against_word_range(dialogue_line_clause_NTM, CW, NULL, NULL);
	wording AW = GET_RW(dialogue_line_clause_NTM, 1);
	int silently = FALSE;
	if (Preform__parse_nt_against_word_range(silently_modifier_NTM, AW, NULL, NULL)) {
		silently = TRUE;
		AW = GET_RW(silently_modifier_NTM, 1);
	}
	if (Preform__parse_nt_against_word_range(s_action_pattern_as_value_NTM, AW, NULL, NULL)) {
		parse_node *supplied = most_recent_result_p;
		if (Dash__check_value(supplied, K_stored_action)) {
			if (Rvalues__is_CONSTANT_of_kind(supplied, K_stored_action)) {
				explicit_action *ea = Node__get_constant_explicit_action(supplied);
				if (ea->actor == NULL) {
					parse_node *actor = Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, speaker);
					Dash__check_value(actor, K_object);
					ea->actor = Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, speaker);
				}
				CSIInline__compile_try_action(ea, silently);
			} else {
				EmitCode__call(Hierarchy__find(STORED_ACTION_TY_TRY_HL));
				EmitCode__down();
					CompileValues__to_code_val_of_kind(supplied, K_stored_action);
					if (silently) EmitCode__val_true();
				EmitCode__up();
			}
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(NE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						Hierarchy__find(REASON_THE_ACTION_FAILED_HL));
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__rfalse();
				EmitCode__up();
			EmitCode__up();
		} else {
			internal_error("oops");
		}
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, AW);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
		Problems__issue_problem_segment(
			"This dialogue line (%1) wants to try the action '%2', "
			"but I can't make sense of that.");
		Problems__issue_problem_end();
	}

}
#line 368 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
					EmitCode__up();
				EmitCode__up();
			}
		EmitCode__up();
	EmitCode__up();
	EmitCode__rtrue();
	Functions__end(save);

}
#line 118 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
;
}

#line 121 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
int silently_modifier_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 446 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
instance *RTDialogueLines__speaker_instance(dialogue_line *dl) {
	if ((dl) && (dl->speaker_description))
		return Rvalues__to_instance(dl->speaker_description);
	return NULL;
}

#line 459 "inform7/runtime-module/Chapter 5/Dialogue Line Instances.w"
void RTDialogueLines__fn_body_matching(local_variable *par, parse_node *desc) {
	inter_symbol *par_s = LocalVariables__declare(par);
	instance *I = Rvalues__to_instance(desc);
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, par_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			if (I) {
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, RTInstances__value_iname(I));
				EmitCode__up();
			} else if (!((Specifications__is_description(desc)) || (Node__is(desc, TEST_VALUE_NT)))) {
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					CompileValues__to_code_val(desc);
				EmitCode__up();
			} else {
				EmitCode__rtrue();
			}
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		if (I) {
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, par_s);
				EmitCode__val_iname(K_value, RTInstances__value_iname(I));
			EmitCode__up();
		} else if ((Specifications__is_description(desc)) || (Node__is(desc, TEST_VALUE_NT))) {
			pcalc_prop *prop = Descriptions__to_unbound_proposition(desc);
			if (prop) {
				TypecheckPropositions__type_check(prop,
					TypecheckPropositions__tc_no_problem_reporting());
				CompilePropositions__to_test_as_condition(
					Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, par), prop);
			} else {
				internal_error("cannot test");
			}
		} else {
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, par_s);
				CompileValues__to_code_val(desc);
			EmitCode__up();
		}
		EmitCode__code();
		EmitCode__down();
			EmitCode__rtrue();
		EmitCode__up();
	EmitCode__up();
	EmitCode__rfalse();
}

#line 17 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
dialogue_choice_compilation_data RTDialogueChoices__new(parse_node *PN, dialogue_choice *dc) {
	dialogue_choice_compilation_data dccd;
	dccd.where_created = PN;
	dccd.choice_array_iname = NULL;
	dccd.available_fn_iname = NULL;
	dccd.action_match_fn_iname = NULL;
	dccd.performance_fn_iname = NULL;
	return dccd;
}

#line 27 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
package_request *RTDialogueChoices__package(dialogue_choice *dc) {
	if (dc->as_instance == NULL) internal_error("not available yet");
	return RTInstances__package(dc->as_instance);
}

#line 32 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
inter_name *RTDialogueChoices__choice_array_iname(dialogue_choice *dc) {
	if (dc->compilation_data.choice_array_iname == NULL)
		dc->compilation_data.choice_array_iname =
			Hierarchy__make_iname_in(CHOICE_ARRAY_HL, RTDialogueChoices__package(dc));
	return dc->compilation_data.choice_array_iname;
}

#line 39 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
inter_name *RTDialogueChoices__available_fn_iname(dialogue_choice *dc) {
	if (dc->compilation_data.available_fn_iname == NULL)
		dc->compilation_data.available_fn_iname =
			Hierarchy__make_iname_in(CHOICE_AVAILABLE_FN_HL, RTDialogueChoices__package(dc));
	return dc->compilation_data.available_fn_iname;
}

#line 46 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
inter_name *RTDialogueChoices__action_match_fn_iname(dialogue_choice *dc) {
	if (dc->compilation_data.action_match_fn_iname == NULL)
		dc->compilation_data.action_match_fn_iname =
			Hierarchy__make_iname_in(CHOICE_ACTION_MATCH_FN_HL, RTDialogueChoices__package(dc));
	return dc->compilation_data.action_match_fn_iname;
}

#line 53 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
inter_name *RTDialogueChoices__performance_fn_iname(dialogue_choice *dc) {
	if (dc->compilation_data.performance_fn_iname == NULL)
		dc->compilation_data.performance_fn_iname =
			Hierarchy__make_iname_in(CHOICE_PERFORMANCE_FN_HL, RTDialogueChoices__package(dc));
	return dc->compilation_data.performance_fn_iname;
}

#line 63 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
void RTDialogueChoices__compile(void) {
	dialogue_choice *dc;
	LOOP_OVER(dc, dialogue_choice) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "dialogue choice %d", dc->allocation_id);
		Sequence__queue(&RTDialogueChoices__choice_compilation_agent,
			STORE_POINTER_dialogue_choice(dc), desc);
	}
}

#line 74 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
void RTDialogueChoices__choice_compilation_agent(compilation_subtask *ct) {
	dialogue_choice *dc = RETRIEVE_POINTER_dialogue_choice(ct->data);
	current_sentence = dc->compilation_data.where_created;
	package_request *PR = RTDialogueChoices__package(dc);
	int make_availability_function = FALSE;
	wording APW = EMPTY_WORDING;
	
{
#line 97 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	for (parse_node *clause = dc->choice_at->down; clause; clause = clause->next) {
		if (Node__is(clause, DIALOGUE_CLAUSE_NT)) {
			int c = Annotations__read_int(clause, dialogue_choice_clause_ANNOT);
			switch (c) {
				 case IF_DCC:
				 case UNLESS_DCC:
					make_availability_function = TRUE;
					break;
			}
		}
	}

}
#line 80 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;

	inter_name *array_iname = RTDialogueChoices__choice_array_iname(dc);
	Hierarchy__apply_metadata_from_iname(PR, CHOICE_ARRAY_MD_HL, array_iname);
	packaging_state save = EmitArrays__begin_word(array_iname, K_value);
	
{
#line 110 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	EmitArrays__numeric_entry((inter_ti) dc->selection_type);

}
#line 85 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;
	
{
#line 113 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	if (make_availability_function) {
		EmitArrays__iname_entry(RTDialogueChoices__available_fn_iname(dc));
	} else {
		EmitArrays__numeric_entry(0);
	}

}
#line 86 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;
	
{
#line 120 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	wording CW = Node__get_text(dc->selection);
	switch (dc->selection_type) {
		case TEXTUAL_DSEL:
			if (Preform__parse_nt_against_word_range(s_literal_NTM, CW, NULL, NULL)) {
				parse_node *text = most_recent_result_p;
				CompileValues__to_array_entry_of_kind(text, K_text);
			} else {
				internal_error("somehow not a literal text");
			}
			break;
		case PERFORM_DSEL:
			if (dc->to_perform)
				EmitArrays__iname_entry(RTInstances__value_iname(dc->to_perform->as_instance));
			else
				EmitArrays__iname_entry(RTDialogueChoices__performance_fn_iname(dc));
			break;
		case INSTEAD_OF_DSEL:
		case AFTER_DSEL:
		case BEFORE_DSEL:
			if (Preform__parse_nt_against_word_range(dialogue_selection_NTM, CW, NULL, NULL)) {
				APW = GET_RW(dialogue_selection_NTM, 1);
				EmitArrays__iname_entry(RTDialogueChoices__action_match_fn_iname(dc));
			} else {
				internal_error("somehow didn't reparse");
			}
			break;
		case ENDING_DSEL:
		case ENDING_FINALLY_DSEL:
			EmitArrays__numeric_entry(3);
			break;
		case ENDING_SAYING_DSEL:
		case ENDING_FINALLY_SAYING_DSEL: {
			wording EW = dc->selection_parameter;
			if (Preform__parse_nt_against_word_range(s_literal_NTM, EW, NULL, NULL)) {
				parse_node *text = most_recent_result_p;
				CompileValues__to_array_entry(text);
			} else {
				internal_error("somehow not a literal text");
			}
			break;
		}
		default:
			EmitArrays__numeric_entry(0);
			break;
	}

}
#line 87 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;
	
{
#line 167 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	EmitArrays__numeric_entry(0);

}
#line 88 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;
	EmitArrays__end(save);

	if (make_availability_function) 
{
#line 170 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	packaging_state save = Functions__begin(RTDialogueChoices__available_fn_iname(dc));
	
{
#line 176 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	current_sentence = dc->choice_at;
	for (parse_node *clause = dc->choice_at->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		int c = Annotations__read_int(clause, dialogue_choice_clause_ANNOT);
		switch (c) {
			case IF_DCC:
			case UNLESS_DCC: {
				Preform__parse_nt_against_word_range(dialogue_choice_clause_NTM, CW, NULL, NULL);
				wording A = GET_RW(dialogue_choice_clause_NTM, 1);
				if (Preform__parse_nt_against_word_range(s_condition_NTM, A, NULL, NULL)) {
					parse_node *cond = most_recent_result_p;
					if (Dash__validate_conditional_clause(cond)) {
						EmitCode__inv(IF_BIP);
						EmitCode__down();
							if (c == IF_DCC) {
								EmitCode__inv(NOT_BIP);
								EmitCode__down();
							}
							CompileValues__to_code_val_of_kind(cond, K_truth_state);
							if (c == IF_DCC) {
								EmitCode__up();
							}
							EmitCode__code();
							EmitCode__down();
								EmitCode__rfalse();
							EmitCode__up();
						EmitCode__up();
					}
				} else {
					Problems__quote_source(1, current_sentence);
					Problems__quote_wording(2, A);
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
					Problems__issue_problem_segment(
						"This dialogue choice (%1) seems to be performed depending "
						"on whether or not '%2', "
						"but I can't make sense of that condition.");
					Problems__issue_problem_end();
				}
				break;
			}
		}
	}

}
#line 171 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;
	EmitCode__rtrue();
	Functions__end(save);

}
#line 91 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;
	if (dc->to_perform_expression) 
{
#line 220 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	packaging_state save = Functions__begin(RTDialogueChoices__performance_fn_iname(dc));
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		CompileValues__to_code_val_of_kind(dc->to_perform_expression, K_dialogue_beat);
	EmitCode__up();
	Functions__end(save);

}
#line 92 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;
	if (Wordings__nonempty(APW)) 
{
#line 228 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
	packaging_state save = Functions__begin(RTDialogueChoices__action_match_fn_iname(dc));
	if (Preform__parse_nt_against_word_range(s_action_pattern_as_value_NTM, APW, NULL, NULL)) {
		parse_node *cond = most_recent_result_p;
		if (Dash__check_condition(cond)) {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				CompileValues__to_code_val_of_kind(cond, K_truth_state);
				EmitCode__code();
				EmitCode__down();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();
		}
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, APW);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
		Problems__issue_problem_segment(
			"This dialogue choice (%1) seems to depend on the action '%2', "
			"but I can't make sense of what action that is.");
		Problems__issue_problem_end();
	}
	EmitCode__rfalse();
	Functions__end(save);

}
#line 93 "inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w"
;
}

#line 35 "inform7/runtime-module/Chapter 5/Rules.w"
rule_compilation_data RTRules__new_compilation_data(rule *R) {
	rule_compilation_data rcd;
	rcd.anchor_iname = NULL;
	rcd.local_iname = NULL;
	rcd.foreign_iname = NULL;
	rcd.foreign_response_handler_iname = NULL;
	rcd.shell_fn_around_foreign_iname = NULL;
	rcd.rule_package = NULL;
	rcd.italicised_text = EMPTY_WORDING;
	rcd.where_declared = current_sentence;
	return rcd;
}

#line 51 "inform7/runtime-module/Chapter 5/Rules.w"
package_request *RTRules__package(rule *R) {
	if (R->compilation_data.rule_package == NULL)
		R->compilation_data.rule_package = Hierarchy__local_package_to(RULES_HAP,
			R->compilation_data.where_declared);
	return R->compilation_data.rule_package;
}

#line 58 "inform7/runtime-module/Chapter 5/Rules.w"
inter_name *RTRules__anchor_iname(rule *R) {
	if (R->compilation_data.anchor_iname == NULL)
		R->compilation_data.anchor_iname =
			Hierarchy__make_iname_in(RULE_ANCHOR_HL, RTRules__package(R));
	return R->compilation_data.anchor_iname;
}

#line 69 "inform7/runtime-module/Chapter 5/Rules.w"
int RTRules__is_local(rule *R) {
	if (R->defn_as_I7_source) return TRUE;
	return FALSE;
}
int RTRules__is_foreign(rule *R) {
	if (Str__len(R->defn_as_Inter_function) > 0) return TRUE;
	return FALSE;
}

#line 82 "inform7/runtime-module/Chapter 5/Rules.w"
inter_name *RTRules__local_iname(rule *R) {
	if ((R->compilation_data.local_iname == NULL) && (RTRules__is_local(R)))
		R->compilation_data.local_iname =
			Hierarchy__make_iname_in(RULE_FN_HL, RTRules__package(R));
	return R->compilation_data.local_iname;
}

#line 92 "inform7/runtime-module/Chapter 5/Rules.w"
inter_name *RTRules__foreign_iname(rule *R) {
	if ((R->compilation_data.foreign_iname == NULL) && (RTRules__is_foreign(R)))
		R->compilation_data.foreign_iname =
			HierarchyLocations__find_by_name(Emit__tree(), R->defn_as_Inter_function);
	return R->compilation_data.foreign_iname;
}

#line 119 "inform7/runtime-module/Chapter 5/Rules.w"
inter_name *RTRules__shell_iname(rule *R) {
	if ((R->compilation_data.shell_fn_around_foreign_iname == NULL) &&
		(RTRules__is_foreign(R)))
		R->compilation_data.shell_fn_around_foreign_iname =
			Hierarchy__make_iname_in(SHELL_FN_HL, RTRules__package(R));
	return R->compilation_data.shell_fn_around_foreign_iname;
}

#line 147 "inform7/runtime-module/Chapter 5/Rules.w"
inter_name *RTRules__response_handler_iname(rule *R) {
	if ((R->compilation_data.foreign_response_handler_iname == NULL) &&
		(RTRules__is_foreign(R))) {
		R->compilation_data.foreign_response_handler_iname =
			Hierarchy__derive_iname_in(RESPONDER_FN_HL,
				RTRules__foreign_iname(R), RTRules__package(R));
		Hierarchy__make_available(R->compilation_data.foreign_response_handler_iname);
	}
	return R->compilation_data.foreign_response_handler_iname;
}

#line 162 "inform7/runtime-module/Chapter 5/Rules.w"
inter_name *RTRules__iname(rule *R) {
	if (RTRules__is_local(R)) {
		return RTRules__local_iname(R);
	}
	if (RTRules__is_foreign(R)) {
		if (LinkedLists__len(R->applicability_constraints) > 0) {
			return RTRules__shell_iname(R); 
		} else {
			return RTRules__foreign_iname(R);
		}
	}
	internal_error("rule is undefined and has no iname");
	return NULL;
}

#line 180 "inform7/runtime-module/Chapter 5/Rules.w"
void RTRules__set_italicised_index_text(rule *R, wording W) {
	R->compilation_data.italicised_text = W;
}

#line 187 "inform7/runtime-module/Chapter 5/Rules.w"
void RTRules__compile(void) {
	rule *R;
	LOOP_OVER(R, rule) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "compile rule '%W'", R->name);
		Sequence__queue(&RTRules__compilation_agent, STORE_POINTER_rule(R), desc);
	}
}

#line 196 "inform7/runtime-module/Chapter 5/Rules.w"
rule *rule_being_compiled = NULL; 
rule *RTRules__rule_currently_being_compiled(void) {
	return rule_being_compiled;
}

#line 205 "inform7/runtime-module/Chapter 5/Rules.w"
void RTRules__compilation_agent(compilation_subtask *t) {
	rule *R = RETRIEVE_POINTER_rule(t->data);
	rule_being_compiled = R;
	package_request *P = RTRules__package(R);

	
{
#line 220 "inform7/runtime-module/Chapter 5/Rules.w"
	wording W = EMPTY_WORDING;
	TEMPORARY_TEXT(PN)
	if (Wordings__nonempty(R->name)) {
		W = R->name;
		TranscodeText__from_text(PN, W);
	} else if (RTRules__is_local(R)) {
		W = Articles__remove_the(Node__get_text(R->defn_as_I7_source->at));
		TranscodeText__from_text(PN, W);
	} else {
		WRITE_TO(PN, "%n", RTRules__iname(R));
	}
	if (Wordings__nonempty(W))
		Hierarchy__apply_metadata_from_wording(P, RULE_NAME_MD_HL, W);
	Hierarchy__apply_metadata(P, RULE_PNAME_MD_HL, PN);
	if ((R->defn_as_I7_source) &&
		(Wordings__nonempty(Node__get_text(R->defn_as_I7_source->at))))
		Hierarchy__apply_metadata_from_number(P, RULE_AT_MD_HL,
			(inter_ti) Wordings__first_wn(Node__get_text(R->defn_as_I7_source->at)));
	DISCARD_TEXT(PN)
	if ((R->defn_as_I7_source) &&
		(Wordings__nonempty(R->defn_as_I7_source->log_text)))
		Hierarchy__apply_metadata_from_raw_wording(P, RULE_PREAMBLE_MD_HL,
			R->defn_as_I7_source->log_text);

}
#line 210 "inform7/runtime-module/Chapter 5/Rules.w"
;
	
{
#line 245 "inform7/runtime-module/Chapter 5/Rules.w"
	Emit__numeric_constant(RTRules__anchor_iname(R), 1105);
	Hierarchy__apply_metadata_from_iname(P, RULE_VALUE_MD_HL, RTRules__iname(R));
	applicability_constraint *acl;
	LOOP_OVER_LINKED_LIST(acl, applicability_constraint, R->applicability_constraints) {
		package_request *EP =
			Hierarchy__package_within(RULE_APPLICABILITY_CONDITIONS_HAP, P);
		Hierarchy__apply_metadata_from_raw_wording(EP, AC_TEXT_MD_HL,
			Node__get_text(acl->where_imposed));
		Hierarchy__apply_metadata_from_number(EP, AC_AT_MD_HL,
			(inter_ti) Wordings__first_wn(Node__get_text(acl->where_imposed)));
	}

}
#line 211 "inform7/runtime-module/Chapter 5/Rules.w"
;

	if (RTRules__is_local(R)) 
{
#line 258 "inform7/runtime-module/Chapter 5/Rules.w"
	imperative_defn *id = R->defn_as_I7_source;
	rule_family_data *rfd = RETRIEVE_POINTER_rule_family_data(id->family_specific_data);
	if (Wordings__empty(rfd->constant_name))
		Hierarchy__apply_metadata_from_wording(P, RULE_NAME_MD_HL, Node__get_text(id->at));
	R->defn_as_I7_source->body_of_defn->compilation_data.at_least_one_compiled_form_needed = TRUE;
	current_sentence = R->defn_as_I7_source->at;
	CompileImperativeDefn__not_from_phrase(
		R->defn_as_I7_source->body_of_defn,
		&total_phrases_compiled, total_phrases_to_compile,
		R->variables_visible_in_definition, R);
	R->defn_as_I7_source->body_of_defn->compilation_data.at_least_one_compiled_form_needed = FALSE;

	int t = TimedRules__get_timing_of_event(id);
	if (t != NOT_A_TIMED_EVENT) {
		Hierarchy__apply_metadata_from_number(RTRules__package(R),
			RULE_TIMED_MD_HL, 1);
		if (t != NO_FIXED_TIME)
			Hierarchy__apply_metadata_from_number(RTRules__package(R),
				RULE_TIMED_FOR_MD_HL, (inter_ti) t);
	}

}
#line 213 "inform7/runtime-module/Chapter 5/Rules.w"
;
	if (RTRules__is_foreign(R)) 
{
#line 284 "inform7/runtime-module/Chapter 5/Rules.w"
	if (LinkedLists__len(R->applicability_constraints) > 0) {
		inter_name *shell_iname = RTRules__shell_iname(R);
		packaging_state save = Functions__begin(shell_iname);
		if (RTRules__compile_constraint(R) == FALSE) {
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
			EmitCode__call(RTRules__foreign_iname(R));
			EmitCode__up();
		}
		Functions__end(save);
	}

}
#line 214 "inform7/runtime-module/Chapter 5/Rules.w"
;

	rule_being_compiled = NULL;
}

#line 300 "inform7/runtime-module/Chapter 5/Rules.w"
void RTRules__annotate_timed_rules_with_usage(void) {
	rule *R;
	LOOP_OVER(R, rule) {
		imperative_defn *id = R->defn_as_I7_source;
		if (id) {
			int t = TimedRules__get_timing_of_event(id);
			if (t != NOT_A_TIMED_EVENT) {
				linked_list *L = TimedRules__get_uses_as_event(id);
				parse_node *p;
				LOOP_OVER_LINKED_LIST(p, parse_node, L) {
					package_request *TP =
						Hierarchy__package_within(TIMED_RULE_TRIGGER_HAP, RTRules__package(R));
					Hierarchy__apply_metadata_from_number(TP, RULE_USED_AT_MD_HL,
						(inter_ti) Wordings__first_wn(Node__get_text(p)));
				}
			}
		}
	}
}

#line 330 "inform7/runtime-module/Chapter 5/Rules.w"
int RTRules__compile_constraint(rule *R) {
	if (R) {
		applicability_constraint *acl;
		LOOP_OVER_LINKED_LIST(acl, applicability_constraint, R->applicability_constraints) {
			current_sentence = acl->where_imposed;
			if (Wordings__nonempty(acl->text_of_condition)) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();
				if (acl->sense_of_applicability) {
					EmitCode__inv(NOT_BIP);
					EmitCode__down();
				}
				
{
#line 362 "inform7/runtime-module/Chapter 5/Rules.w"
	if (Wordings__nonempty(acl->text_of_condition) == FALSE) {
		EmitCode__val_true();
	} else {
		if (Preform__parse_nt_against_word_range(s_condition_NTM, acl->text_of_condition, NULL, NULL)) {
			parse_node *spec = most_recent_result_p;
			Dash__check_condition(spec);
			CompileValues__to_code_val_of_kind(spec, K_truth_state);
		} else {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, acl->text_of_condition);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadRuleConstraint));
			Problems__issue_problem_segment(
				"In %1, you placed a constraint '%2' on a rule, but this isn't "
				"a condition I can understand.");
			Problems__issue_problem_end();
			EmitCode__val_number(1);
		}
	}

}
#line 342 "inform7/runtime-module/Chapter 5/Rules.w"
;
				if (acl->sense_of_applicability) {
					EmitCode__up();
				}
				EmitCode__code();
				EmitCode__down();
			}
			
{
#line 385 "inform7/runtime-module/Chapter 5/Rules.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
	if (acl->substituted_rule) {
		inter_name *subbed = RTRules__iname(acl->substituted_rule);
		EmitCode__call(subbed);
	} else {
		EmitCode__val_number(0);
	}
	EmitCode__up();

}
#line 349 "inform7/runtime-module/Chapter 5/Rules.w"
;
			if (Wordings__nonempty(acl->text_of_condition)) {
				EmitCode__up();
				EmitCode__up();
			} else {
				return TRUE;
			}
		}
	}
	return FALSE;
}

#line 420 "inform7/runtime-module/Chapter 5/Rules.w"
int RTRules__compile_test_head(id_body *idb, rule *R) {
	inter_name *identifier = CompileImperativeDefn__iname(idb);
	id_runtime_context_data *phrcd = &(idb->runtime_context_data);

	if (RTRules__compile_constraint(R) == TRUE) return TRUE;

	int tests = 0;

	if (PluginCalls__compile_test_head(idb, R, &tests) == FALSE) {
		if (ActionRules__get_ap(phrcd)) 
{
#line 506 "inform7/runtime-module/Chapter 5/Rules.w"
	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		RTActionPatterns__compile_pattern_match_actorless(ActionRules__get_ap(phrcd));
		EmitCode__code();
		EmitCode__down();

	tests++;
	if (ActionPatterns__involves_actions(ActionRules__get_ap(phrcd))) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_object, Hierarchy__find(SELF_HL));
				EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
			EmitCode__up();
	}

}
#line 429 "inform7/runtime-module/Chapter 5/Rules.w"
;
	}
	if (Wordings__nonempty(phrcd->activity_context))
		
{
#line 566 "inform7/runtime-module/Chapter 5/Rules.w"
	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		activity_list *avl = phrcd->avl;
		if (avl) {
			
{
#line 588 "inform7/runtime-module/Chapter 5/Rules.w"
	int negate_me = FALSE, downs = 0;
	if (avl->ACL_parity == FALSE) negate_me = TRUE;
	if (negate_me) { EmitCode__inv(NOT_BIP); EmitCode__down(); downs++; }

	int cl = 0;
	for (activity_list *k = avl; k; k = k->next) cl++;

	int ncl = 0;
	while (avl != NULL) {
		if (++ncl < cl) {
			EmitCode__inv(OR_BIP);
			EmitCode__down();
			downs++;
		}
		if (avl->activity != NULL) {
			EmitCode__call(Hierarchy__find(TESTACTIVITY_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, avl->activity->compilation_data.value_iname);
				if (avl->acting_on) {
					if (Specifications__is_description(avl->acting_on)) {
						EmitCode__val_iname(K_value,
							Deferrals__function_to_test_description(avl->acting_on));
					} else {
						EmitCode__val_number(0);
						CompileValues__to_code_val(avl->acting_on);
					}
				}
			EmitCode__up();
		}
		else {
			CompileValues__to_code_val(avl->only_when);
		}
		avl = avl->next;
	}

	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 570 "inform7/runtime-module/Chapter 5/Rules.w"
;
		} else {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadWhenWhile),
				"I don't understand the 'when/while' clause",
				"which should name activities or conditions.");
			EmitCode__val_false();
		}
		EmitCode__code();
		EmitCode__down();

		RTActivities__annotate_list_for_cross_references(avl, idb);
		tests++;

}
#line 432 "inform7/runtime-module/Chapter 5/Rules.w"
;

	if ((tests > 0) || (idb->compilation_data.compile_with_run_time_debugging)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_number, Hierarchy__find(DEBUG_RULES_HL));
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(Hierarchy__find(DB_RULE_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, identifier);
					EmitCode__val_number((inter_ti) idb->allocation_id);
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
	return FALSE;
}

#line 456 "inform7/runtime-module/Chapter 5/Rules.w"
void RTRules__compile_test_tail(id_body *idb, rule *R) {
	inter_name *identifier = CompileImperativeDefn__iname(idb);
	id_runtime_context_data *phrcd = &(idb->runtime_context_data);
	rulebook *rb = RuleFamily__get_rulebook(idb->head_of_defn);
	if (rb) RTRulebooks__compile_default_outcome(Rulebooks__get_outcomes(rb));
	if (Wordings__nonempty(phrcd->activity_context))
		
{
#line 584 "inform7/runtime-module/Chapter 5/Rules.w"
	inter_ti failure_code = 4;
	
{
#line 628 "inform7/runtime-module/Chapter 5/Rules.w"
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_number, Hierarchy__find(DEBUG_RULES_HL));
					EmitCode__val_number(1);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__call(Hierarchy__find(DB_RULE_HL));
					EmitCode__down();
						EmitCode__val_iname(K_value, identifier);
						EmitCode__val_number((inter_ti) idb->allocation_id);
						EmitCode__val_number(failure_code);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 585 "inform7/runtime-module/Chapter 5/Rules.w"
;

}
#line 462 "inform7/runtime-module/Chapter 5/Rules.w"
;
	if (PluginCalls__compile_test_tail(idb, R) == FALSE) {
		if (ActionRules__get_ap(phrcd)) 
{
#line 541 "inform7/runtime-module/Chapter 5/Rules.w"
	inter_ti failure_code = 2;
	
{
#line 628 "inform7/runtime-module/Chapter 5/Rules.w"
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_number, Hierarchy__find(DEBUG_RULES_HL));
					EmitCode__val_number(1);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__call(Hierarchy__find(DB_RULE_HL));
					EmitCode__down();
						EmitCode__val_iname(K_value, identifier);
						EmitCode__val_number((inter_ti) idb->allocation_id);
						EmitCode__val_number(failure_code);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 542 "inform7/runtime-module/Chapter 5/Rules.w"
;

}
#line 464 "inform7/runtime-module/Chapter 5/Rules.w"
;
	}
}

#line 471 "inform7/runtime-module/Chapter 5/Rules.w"
int RTRules__actions_compile_test_head(id_body *idb, rule *R, int *tests) {
	id_runtime_context_data *phrcd = &(idb->runtime_context_data);
	if (Scenes__get_rcd_spec(phrcd)) 
{
#line 491 "inform7/runtime-module/Chapter 5/Rules.w"
	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		RTScenes__compile_during_clause(Scenes__get_rcd_spec(phrcd));
		EmitCode__code();
		EmitCode__down();

	(*tests)++;

}
#line 473 "inform7/runtime-module/Chapter 5/Rules.w"
;
	if (ActionRules__get_ap(phrcd)) 
{
#line 522 "inform7/runtime-module/Chapter 5/Rules.w"
	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		if (ActionRules__get_never_test_actor(phrcd))
			RTActionPatterns__compile_pattern_match_actorless(ActionRules__get_ap(phrcd));
		else
			RTActionPatterns__compile_pattern_match(ActionRules__get_ap(phrcd));
		EmitCode__code();
		EmitCode__down();

	(*tests)++;
	if (ActionPatterns__involves_actions(ActionRules__get_ap(phrcd))) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_object, Hierarchy__find(SELF_HL));
				EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
			EmitCode__up();
	}

}
#line 474 "inform7/runtime-module/Chapter 5/Rules.w"

	else if (ActionRules__get_always_test_actor(phrcd)) 
{
#line 547 "inform7/runtime-module/Chapter 5/Rules.w"
	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();

	(*tests)++;

}
#line 475 "inform7/runtime-module/Chapter 5/Rules.w"
;
	return TRUE;
}

#line 479 "inform7/runtime-module/Chapter 5/Rules.w"
int RTRules__actions_compile_test_tail(id_body *idb, rule *R) {
	inter_name *identifier = CompileImperativeDefn__iname(idb);
	id_runtime_context_data *phrcd = &(idb->runtime_context_data);
	if (ActionRules__get_ap(phrcd)) 
{
#line 541 "inform7/runtime-module/Chapter 5/Rules.w"
	inter_ti failure_code = 2;
	
{
#line 628 "inform7/runtime-module/Chapter 5/Rules.w"
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_number, Hierarchy__find(DEBUG_RULES_HL));
					EmitCode__val_number(1);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__call(Hierarchy__find(DB_RULE_HL));
					EmitCode__down();
						EmitCode__val_iname(K_value, identifier);
						EmitCode__val_number((inter_ti) idb->allocation_id);
						EmitCode__val_number(failure_code);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 542 "inform7/runtime-module/Chapter 5/Rules.w"
;

}
#line 482 "inform7/runtime-module/Chapter 5/Rules.w"

	else if (ActionRules__get_always_test_actor(phrcd)) 
{
#line 560 "inform7/runtime-module/Chapter 5/Rules.w"
	inter_ti failure_code = 3;
	
{
#line 628 "inform7/runtime-module/Chapter 5/Rules.w"
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_number, Hierarchy__find(DEBUG_RULES_HL));
					EmitCode__val_number(1);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__call(Hierarchy__find(DB_RULE_HL));
					EmitCode__down();
						EmitCode__val_iname(K_value, identifier);
						EmitCode__val_number((inter_ti) idb->allocation_id);
						EmitCode__val_number(failure_code);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 561 "inform7/runtime-module/Chapter 5/Rules.w"
;

}
#line 483 "inform7/runtime-module/Chapter 5/Rules.w"
;
	if (Scenes__get_rcd_spec(phrcd)) 
{
#line 500 "inform7/runtime-module/Chapter 5/Rules.w"
	inter_ti failure_code = 1;
	
{
#line 628 "inform7/runtime-module/Chapter 5/Rules.w"
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_number, Hierarchy__find(DEBUG_RULES_HL));
					EmitCode__val_number(1);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__call(Hierarchy__find(DB_RULE_HL));
					EmitCode__down();
						EmitCode__val_iname(K_value, identifier);
						EmitCode__val_number((inter_ti) idb->allocation_id);
						EmitCode__val_number(failure_code);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 501 "inform7/runtime-module/Chapter 5/Rules.w"
;

}
#line 484 "inform7/runtime-module/Chapter 5/Rules.w"
;
	return TRUE;
}

#line 25 "inform7/runtime-module/Chapter 5/Rulebooks.w"
rulebook_compilation_data RTRulebooks__new_compilation_data(rulebook *B,
	package_request *P) {
	rulebook_compilation_data rcd;
	rcd.translated = FALSE;
	rcd.translated_name = NULL;
	rcd.rb_package = P;
	rcd.vars_creator_fn_iname = NULL;
	rcd.rb_id_iname = NULL;
	rcd.rb_translated_iname = NULL;
	rcd.placement_list = NEW_LINKED_LIST(parse_node);
	rcd.where_declared = current_sentence;
	return rcd;
}

#line 39 "inform7/runtime-module/Chapter 5/Rulebooks.w"
package_request *RTRulebooks__package(rulebook *B) {
	if (B->compilation_data.rb_package == NULL)
		B->compilation_data.rb_package =
			Hierarchy__local_package_to(RULEBOOKS_HAP, B->compilation_data.where_declared);
	return B->compilation_data.rb_package;
}

#line 50 "inform7/runtime-module/Chapter 5/Rulebooks.w"
inter_name *RTRulebooks__id_iname(rulebook *B) {
	if (B->compilation_data.rb_id_iname == NULL)
		B->compilation_data.rb_id_iname =
			Hierarchy__make_iname_in(RULEBOOK_ID_HL, RTRulebooks__package(B));
	return B->compilation_data.rb_id_iname;
}

#line 57 "inform7/runtime-module/Chapter 5/Rulebooks.w"
inter_name *RTRulebooks__id_translated(rulebook *B) {
	if (Str__len(B->compilation_data.translated_name) == 0) return NULL;
	if (B->compilation_data.rb_translated_iname == NULL) {
		B->compilation_data.rb_translated_iname = InterNames__explicitly_named(
			B->compilation_data.translated_name, RTRulebooks__package(B));
		Hierarchy__make_available(B->compilation_data.rb_translated_iname);
	}
	return B->compilation_data.rb_translated_iname;
}

#line 71 "inform7/runtime-module/Chapter 5/Rulebooks.w"
inter_name *RTRulebooks__get_vars_creator_iname(rulebook *B) {
	if (B->compilation_data.vars_creator_fn_iname == NULL)
		B->compilation_data.vars_creator_fn_iname =
			Hierarchy__make_iname_in(RULEBOOK_STV_CREATOR_FN_HL, RTRulebooks__package(B));
	return B->compilation_data.vars_creator_fn_iname;
}

#line 79 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__affected_by_placement(rulebook *rb, parse_node *where) {
	ADD_TO_LINKED_LIST(where, parse_node, rb->compilation_data.placement_list);
}

#line 84 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__translate(rulebook *rb, wording W) {
	if (rb->compilation_data.translated) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatesRulebookAlready),
			"this rulebook has already been translated",
			"so there must be some duplication somewhere.");
		return;
	}
	rb->compilation_data.translated = TRUE;
	rb->compilation_data.translated_name = Str__new();
	WRITE_TO(rb->compilation_data.translated_name, "%N", Wordings__first_wn(W));
}

#line 100 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__compile(void) {
	rulebook *B;
	LOOP_OVER(B, rulebook) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "compile rulebook '%W'", B->primary_name);
		Sequence__queue(&RTRulebooks__compilation_agent, STORE_POINTER_rulebook(B), desc);
	}
}

#line 112 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__compilation_agent(compilation_subtask *t) {
	rulebook *B = RETRIEVE_POINTER_rulebook(t->data);
	package_request *P = RTRulebooks__package(B);

	inter_name *run_fn_iname = Hierarchy__make_iname_in(RUN_FN_HL, P);
	inter_name *vars_creator_iname = NULL;
	if (SharedVariables__set_empty(Rulebooks__variables(B)) == FALSE)
		vars_creator_iname = RTRulebooks__get_vars_creator_iname(B);
	
{
#line 127 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	Hierarchy__apply_metadata_from_wording(P, RULEBOOK_NAME_MD_HL, B->primary_name);
	TEMPORARY_TEXT(PN)
	WRITE_TO(PN, "%+W rulebook", B->primary_name);
	Hierarchy__apply_metadata(P, RULEBOOK_PNAME_MD_HL, PN);
	DISCARD_TEXT(PN)
	Hierarchy__apply_metadata_from_iname(P, RULEBOOK_RUN_FN_MD_HL, run_fn_iname);
	if (vars_creator_iname)
		Hierarchy__apply_metadata_from_iname(P, RULEBOOK_VARC_MD_HL, vars_creator_iname);
	text_stream *marker = B->compilation_data.translated_name;
	if (Str__len(marker) > 0) Hierarchy__apply_metadata(P, RULEBOOK_INDEX_ID_MD_HL, marker);
	TEMPORARY_TEXT(FOCUS)
	if ((Rulebooks__get_focus_kind(B)) &&
		(Kinds__eq(Rulebooks__get_focus_kind(B), K_action_name) == FALSE)) {
		Kinds__Textual__write_articled(FOCUS, Rulebooks__get_focus_kind(B));
		WRITE_TO(FOCUS, " based ");
	}
	WRITE_TO(FOCUS, "rulebook");
	Hierarchy__apply_metadata(P, RULEBOOK_FOCUS_MD_HL, PN);
	DISCARD_TEXT(FOCUS)
	Hierarchy__apply_metadata_from_number(P, RULEBOOK_AT_MD_HL,
		(inter_ti) Wordings__first_wn(B->primary_name));
	Hierarchy__apply_metadata_from_number(P, RULEBOOK_AUTOMATIC_MD_HL,
		(inter_ti) B->automatically_generated);
	booking_list *L = B->contents;
	LOOP_OVER_BOOKINGS(br, L) {
		package_request *EP =
			Hierarchy__package_within(RULEBOOK_ENTRIES_HAP, P);
		Hierarchy__apply_metadata_from_iname(EP, RULE_ENTRY_MD_HL,
			RTRules__anchor_iname(RuleBookings__get_rule(br)));
		Hierarchy__apply_metadata(EP, TOOLTIP_TEXT_MD_HL,
			br->commentary.tooltip_text);
		Hierarchy__apply_metadata_from_number(EP, NEXT_RULE_SPECIFICITY_MD_HL,
			(inter_ti) (br->commentary.next_rule_specificity+1));
		Hierarchy__apply_metadata(EP, LAW_APPLIED_MD_HL,
			br->commentary.law_applied);
		rule *R = RuleBookings__get_rule(br);
		Hierarchy__apply_metadata_from_raw_wording(EP, BRULE_NAME_MD_HL,
			R->name);
		Hierarchy__apply_metadata_from_raw_wording(EP, RULE_INDEX_NAME_MD_HL,
			R->compilation_data.italicised_text);
		if (R->defn_as_I7_source) {
			parse_node *pn = R->defn_as_I7_source->at->down->down;
			if ((pn) && (Wordings__nonempty(Node__get_text(pn)))) {
				TEMPORARY_TEXT(OUT)
				WRITE("%+W", Node__get_text(pn));
				if (pn->next) WRITE("; ...");
				Hierarchy__apply_metadata(EP, RULE_FIRST_LINE_MD_HL, OUT);
				DISCARD_TEXT(OUT)
			}
			if (global_compilation_settings.number_rules_in_index)
				Hierarchy__apply_metadata_from_number(EP, RULE_INDEX_NUMBER_MD_HL,
					(inter_ti) (2 + R->defn_as_I7_source->allocation_id));
			parse_node *apn = R->defn_as_I7_source->at;
			if ((apn) && (Wordings__nonempty(Node__get_text(apn))))
				Hierarchy__apply_metadata_from_number(EP, BRULE_AT_MD_HL,
					(inter_ti) Wordings__first_wn(Node__get_text(apn)));
		} else {
			if (global_compilation_settings.number_rules_in_index)
				Hierarchy__apply_metadata_from_number(EP, RULE_INDEX_NUMBER_MD_HL, 1);
		}
		imperative_defn *id = Rules__get_imperative_definition(R);
		if (id) {
			id_body *idb = id->body_of_defn;
			id_runtime_context_data *phrcd = &(idb->runtime_context_data);
			scene *during_scene = Scenes__rcd_scene(phrcd);
			if (during_scene) Hierarchy__apply_metadata_from_iname(EP, RULE_DURING_MD_HL,
				RTInstances__value_iname(during_scene->as_instance));
			wording W = Scenes__during_wording(phrcd);
			if (Wordings__nonempty(W))
				Hierarchy__apply_metadata_from_raw_wording(EP, RULE_DURING_TEXT_MD_HL, W);
			action_name *an;
			LOOP_OVER(an, action_name) {
				if (ActionRules__within_action_context(phrcd, an)) {
					package_request *RP = Hierarchy__package_within(RULE_ACTION_RELEVANCES_HAP, EP);
					Hierarchy__apply_metadata_from_iname(RP, RULE_ACTION_RELEVANCE_MD_HL,
						RTActions__double_sharp(an));
				}
			}
		}
	}
	parse_node *sentence;
	LOOP_OVER_LINKED_LIST(sentence, parse_node, B->compilation_data.placement_list) {
		package_request *EP =
			Hierarchy__package_within(RULEBOOK_PLACEMENTS_HAP, P);
		Hierarchy__apply_metadata_from_raw_wording(EP, PLACEMENT_TEXT_MD_HL,
			Node__get_text(sentence));
		Hierarchy__apply_metadata_from_number(EP, PLACEMENT_AT_MD_HL,
			(inter_ti) Wordings__first_wn(Node__get_text(sentence)));
	}
	outcomes *outs = &(B->my_outcomes);
	rulebook_outcome *ro;
	LOOP_OVER_LINKED_LIST(ro, rulebook_outcome, outs->named_outcomes) {
		named_rulebook_outcome *rbno = ro->outcome_name;
		package_request *EP =
			Hierarchy__package_within(RULEBOOK_OUTCOMES_HAP, P);
		Hierarchy__apply_metadata_from_raw_wording(EP, OUTCOME_TEXT_MD_HL,
			Nouns__nominative_singular(rbno->name));
		if (outs->default_named_outcome == ro)
			Hierarchy__apply_metadata_from_number(EP, OUTCOME_IS_DEFAULT_MD_HL, 1);
		if (ro->kind_of_outcome == SUCCESS_OUTCOME)
			Hierarchy__apply_metadata_from_number(EP, OUTCOME_SUCCEEDS_MD_HL, 1);
		if (ro->kind_of_outcome == FAILURE_OUTCOME)
			Hierarchy__apply_metadata_from_number(EP, OUTCOME_FAILS_MD_HL, 1);
	}
	if ((outs->default_named_outcome == NULL) &&
		(outs->default_rule_outcome != NO_OUTCOME)) {
		if (outs->default_rule_outcome == SUCCESS_OUTCOME)
			Hierarchy__apply_metadata_from_number(P, RULEBOOK_DEFAULT_SUCCEEDS_MD_HL, 1);
		else
			Hierarchy__apply_metadata_from_number(P, RULEBOOK_DEFAULT_FAILS_MD_HL, 1);
	}

}
#line 120 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	
{
#line 240 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	Emit__numeric_constant(RTRulebooks__id_iname(B), 0); 
	inter_name *translated = RTRulebooks__id_translated(B);
	if (translated) Emit__iname_constant(translated, K_value, RTRulebooks__id_iname(B));

}
#line 121 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	
{
#line 248 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	int action_based = FALSE;
	if (Rulebooks__action_focus(B)) action_based = TRUE;
	if (B->automatically_generated) action_based = FALSE;
	int parameter_based = FALSE;
	if (Rulebooks__action_focus(B) == FALSE) parameter_based = TRUE;
	booking_list *L = B->contents;
	LOGIF(RULEBOOK_COMPILATION, "Compiling rulebook: %W = %n\n",
		B->primary_name, run_fn_iname);

	int countup = BookingLists__length(L);
	if (countup == 0) {
		Emit__iname_constant(run_fn_iname, K_value,
			Hierarchy__find(EMPTY_RULEBOOK_INAME_HL));
	} else {
		
{
#line 270 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	int grouping = TRUE;
	if (action_based == FALSE) grouping = FALSE;

	inter_symbol *forbid_breaks_s = NULL, *rv_s = NULL, *original_deadflag_s = NULL, *p_s = NULL;
	packaging_state save_array = Emit__new_packaging_state();

	
{
#line 301 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	save_array = Functions__begin(run_fn_iname);
	forbid_breaks_s = LocalVariables__new_other_as_symbol(TL_IS_8571);
	rv_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8572, TL_IS_8573);
	if (countup > 1)
		original_deadflag_s =
			LocalVariables__new_internal_commented_as_symbol(TL_IS_8574, TL_IS_8575);
	if (parameter_based)
		p_s = LocalVariables__new_internal_commented_as_symbol(TL_IS_8576, TL_IS_8577);

	RuleBookings__list_judge_ordering(L);
	if (BookingLists__is_empty_of_i7_rules(L) == FALSE)
		RTRulebooks__commentary(L);

	if (countup > 1) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, original_deadflag_s);
			EmitCode__val_iname(K_value, Hierarchy__find(DEADFLAG_HL));
		EmitCode__up();
	}
	if (parameter_based) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, p_s);
			EmitCode__val_iname(K_value, Hierarchy__find(PARAMETER_VALUE_HL));
		EmitCode__up();
	}

}
#line 276 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	int group_size = 0, group_started = FALSE, entry_count = 0, action_group_open = FALSE;
	LOOP_OVER_BOOKINGS(br, L) {
		parse_node *spec = Rvalues__from_rule(RuleBookings__get_rule(br));
		if (grouping) {
			if (group_size == 0) {
				if (group_started) 
{
#line 439 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	if (action_group_open) {
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				
{
#line 457 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	if (entry_count > 0) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_number, Hierarchy__find(SAY__P_HL));
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(Hierarchy__find(RULEBOOKPARBREAK_HL));
				EmitCode__down();
					EmitCode__val_symbol(K_value, forbid_breaks_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 443 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
			EmitCode__up();
		EmitCode__up();
		action_group_open = FALSE;
	}

}
#line 282 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
				action_name *an = ActionRules__required_action_for_booking(br);
				booking *brg = br;
				while ((brg) && (an == ActionRules__required_action_for_booking(brg))) {
					group_size++;
					brg = brg->next_booking;
				}
				group_started = TRUE;
				
{
#line 330 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	if (an) {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
				EmitCode__val_iname(K_value, RTActions__double_sharp(an));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();

		action_group_open = TRUE;
	}

}
#line 290 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
			}
			group_size--;
		}
		
{
#line 345 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	if (entry_count > 0) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, original_deadflag_s);
				EmitCode__val_iname(K_value, Hierarchy__find(DEADFLAG_HL));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
	
{
#line 457 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	if (entry_count > 0) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_number, Hierarchy__find(SAY__P_HL));
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(Hierarchy__find(RULEBOOKPARBREAK_HL));
				EmitCode__down();
					EmitCode__val_symbol(K_value, forbid_breaks_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 362 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	if (parameter_based) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(PARAMETER_VALUE_HL));
			EmitCode__val_symbol(K_value, p_s);
		EmitCode__up();
	}

	if (RTRules__is_foreign(RuleBookings__get_rule(br))) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_number, Hierarchy__find(DEBUG_RULES_HL));
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(Hierarchy__find(DB_RULE_HL));
				EmitCode__down();
					CompileValues__to_code_val(spec);
					EmitCode__val_number(0);
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, rv_s);
		EmitCode__inv(INDIRECT0_BIP);
		EmitCode__down();
			CompileValues__to_code_val(spec);
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, rv_s);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, rv_s);
					EmitCode__val_number(2);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(RETURN_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value,
							Hierarchy__find(REASON_THE_ACTION_FAILED_HL));
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();

			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				CompileValues__to_code_val(spec);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(LATEST_RULE_RESULT_HL));
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 294 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
		entry_count++;
	}
	if (group_started) 
{
#line 439 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	if (action_group_open) {
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				
{
#line 457 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	if (entry_count > 0) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_number, Hierarchy__find(SAY__P_HL));
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(Hierarchy__find(RULEBOOKPARBREAK_HL));
				EmitCode__down();
					EmitCode__val_symbol(K_value, forbid_breaks_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 443 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
			EmitCode__up();
		EmitCode__up();
		action_group_open = FALSE;
	}

}
#line 297 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	
{
#line 450 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_number(0);
	EmitCode__up();
	Functions__end(save_array);

}
#line 298 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;

}
#line 262 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	}

}
#line 122 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	if (vars_creator_iname) 
{
#line 245 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	RTSharedVariables__compile_creator_fn(Rulebooks__variables(B), vars_creator_iname);

}
#line 123 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
}

#line 474 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__commentary(booking_list *L) {
	int t = BookingLists__length(L);
	int s = 0;
	LOOP_OVER_BOOKINGS(br, L) {
		s++;
		RTRulebooks__rule_comment(RuleBookings__get_rule(br), s, t);
		if (br->next_booking) {
			TEMPORARY_TEXT(C)
			if (br->placement != br->next_booking->placement) {
				WRITE_TO(C, "--- now the ");
				switch(br->next_booking->placement) {
					case VERY_FIRST_PLACEMENT: WRITE_TO(C, "very first rule"); break;
					case FIRST_PLACEMENT:  WRITE_TO(C, "first-placed rules"); break;
					case MIDDLE_PLACEMENT: WRITE_TO(C, "mid-placed rules"); break;
					case LAST_PLACEMENT:   WRITE_TO(C, "last-placed rules"); break;
					case VERY_LAST_PLACEMENT: WRITE_TO(C, "very last rule"); break;
				}
				WRITE_TO(C, " ---");
				EmitCode__comment(C);
			} else {
				RuleBookings__comment(C, br);
				if (Str__len(C) > 0) EmitCode__comment(C);
			}
			DISCARD_TEXT(C)
		}
	}
}

#line 503 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__rule_comment(rule *R, int index, int from) {
	TEMPORARY_TEXT(C)
	WRITE_TO(C, "Rule %d/%d", index, from);
	if (R->defn_as_I7_source == NULL) {
		WRITE_TO(C, ": %n", RTRules__iname(R));
	}
	EmitCode__comment(C);
	DISCARD_TEXT(C)
	if (R->defn_as_I7_source) {
		TEMPORARY_TEXT(C)
		WRITE_TO(C, "%~W:", R->defn_as_I7_source->log_text);
		EmitCode__comment(C);
		DISCARD_TEXT(C)
	}
}

#line 526 "inform7/runtime-module/Chapter 5/Rulebooks.w"
int notable_rulebook_outcomes_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 535 "inform7/runtime-module/Chapter 5/Rulebooks.w"
		case 0: *X = RBNO4_INAME_HL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 536 "inform7/runtime-module/Chapter 5/Rulebooks.w"
		case 1: *X = RBNO3_INAME_HL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 537 "inform7/runtime-module/Chapter 5/Rulebooks.w"
		case 2: *X = RBNO2_INAME_HL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 538 "inform7/runtime-module/Chapter 5/Rulebooks.w"
		case 3: *X = RBNO1_INAME_HL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 539 "inform7/runtime-module/Chapter 5/Rulebooks.w"
		case 4: *X = RBNO0_INAME_HL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 542 "inform7/runtime-module/Chapter 5/Rulebooks.w"
nro_compilation_data RTRulebooks__new_nro_compilation_data(named_rulebook_outcome *nro) {
	nro_compilation_data nrocd;
	nrocd.nro_package = NULL;
	nrocd.nro_iname = NULL;
	if (Preform__parse_nt_against_word_range(notable_rulebook_outcomes_NTM, Nouns__nominative_singular(nro->name), NULL, NULL)) nrocd.equated_hl = most_recent_result;
	else nrocd.equated_hl = -1;
	nrocd.where_declared = current_sentence;
	return nrocd;
}

#line 552 "inform7/runtime-module/Chapter 5/Rulebooks.w"
package_request *RTRulebooks__nro_package(named_rulebook_outcome *nro) {
	if (nro->compilation_data.nro_package == NULL)
		nro->compilation_data.nro_package =
			Hierarchy__local_package_to(OUTCOMES_HAP, nro->compilation_data.where_declared);
	return nro->compilation_data.nro_package;
}

#line 559 "inform7/runtime-module/Chapter 5/Rulebooks.w"
inter_name *RTRulebooks__nro_iname(named_rulebook_outcome *nro) {
	if (nro->compilation_data.nro_iname == NULL)
		nro->compilation_data.nro_iname =
			Hierarchy__make_iname_with_memo(OUTCOME_HL,
				RTRulebooks__nro_package(nro), Nouns__nominative_singular(nro->name));
	return nro->compilation_data.nro_iname;
}

#line 568 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__compile_nros(void) {
	named_rulebook_outcome *nro;
	LOOP_OVER(nro, named_rulebook_outcome) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "named rulebook outcome '%W'", Nouns__nominative_singular(nro->name));
		Sequence__queue(&RTRulebooks__nro_compilation_agent,
			STORE_POINTER_named_rulebook_outcome(nro), desc);
	}
}

#line 581 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__nro_compilation_agent(compilation_subtask *t) {
	named_rulebook_outcome *nro = RETRIEVE_POINTER_named_rulebook_outcome(t->data);
	package_request *P = RTRulebooks__nro_package(nro);
	
{
#line 590 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	Hierarchy__apply_metadata_from_wording(P, OUTCOME_NAME_MD_HL,
		Nouns__nominative_singular(nro->name));

}
#line 584 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	
{
#line 597 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	TEMPORARY_TEXT(RV)
	WRITE_TO(RV, "%+W", Nouns__nominative_singular(nro->name));
	Emit__text_constant(RTRulebooks__nro_iname(nro), RV);
	DISCARD_TEXT(RV)

}
#line 585 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
	if (nro->compilation_data.equated_hl >= 0) 
{
#line 603 "inform7/runtime-module/Chapter 5/Rulebooks.w"
	inter_name *equated_iname =
		Hierarchy__make_iname_in(nro->compilation_data.equated_hl, P);
	Hierarchy__make_available(equated_iname);
	Emit__iname_constant(equated_iname, K_value, RTRulebooks__nro_iname(nro));

}
#line 586 "inform7/runtime-module/Chapter 5/Rulebooks.w"
;
}

#line 611 "inform7/runtime-module/Chapter 5/Rulebooks.w"
inter_name *RTRulebooks__default_outcome_iname(void) {
	named_rulebook_outcome *nro;
	LOOP_OVER(nro, named_rulebook_outcome)
		return RTRulebooks__nro_iname(nro);
	return NULL;
}

#line 618 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__compile_default_outcome(outcomes *outs) {
	int rtrue = FALSE;
	rulebook_outcome *rbo = outs->default_named_outcome;
	if (rbo) {
		switch(rbo->kind_of_outcome) {
			case SUCCESS_OUTCOME: {
				inter_name *iname = Hierarchy__find(RULEBOOKSUCCEEDS_HL);
				EmitCode__call(iname);
				EmitCode__down();
				RTKindIDs__emit_weak_ID_as_val(K_rulebook_outcome);
				EmitCode__val_iname(K_value, RTRulebooks__nro_iname(rbo->outcome_name));
				EmitCode__up();
				rtrue = TRUE;
				break;
			}
			case FAILURE_OUTCOME: {
				inter_name *iname = Hierarchy__find(RULEBOOKFAILS_HL);
				EmitCode__call(iname);
				EmitCode__down();
				RTKindIDs__emit_weak_ID_as_val(K_rulebook_outcome);
				EmitCode__val_iname(K_value, RTRulebooks__nro_iname(rbo->outcome_name));
				EmitCode__up();
				rtrue = TRUE;
				break;
			}
		}
	} else {
		switch(outs->default_rule_outcome) {
			case SUCCESS_OUTCOME: {
				inter_name *iname = Hierarchy__find(RULEBOOKSUCCEEDS_HL);
				EmitCode__call(iname);
				EmitCode__down();
				EmitCode__val_number(0);
				EmitCode__val_number(0);
				EmitCode__up();
				rtrue = TRUE;
				break;
			}
			case FAILURE_OUTCOME: {
				inter_name *iname = Hierarchy__find(RULEBOOKFAILS_HL);
				EmitCode__call(iname);
				EmitCode__down();
				EmitCode__val_number(0);
				EmitCode__val_number(0);
				EmitCode__up();
				rtrue = TRUE;
				break;
			}
		}
	}

	if (rtrue) EmitCode__rtrue();
}

#line 672 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__compile_outcome(named_rulebook_outcome *nro) {
	id_body *idb = Functions__defn_being_compiled();
	rulebook_outcome *rbo = FocusAndOutcome__rbo_from_context(nro, idb);
	if (rbo == NULL) {
		rulebook *B;
		LOOP_OVER(B, rulebook) {
			outcomes *outs = Rulebooks__get_outcomes(B);
			rulebook_outcome *ro;
			LOOP_OVER_LINKED_LIST(ro, rulebook_outcome, outs->named_outcomes)
				if (ro->outcome_name == nro) {
					rbo = ro;
					break;
				}
		}
		if (rbo == NULL) internal_error("nro with no rb context");
	}
	switch(rbo->kind_of_outcome) {
		case SUCCESS_OUTCOME: {
			inter_name *iname = Hierarchy__find(RULEBOOKSUCCEEDS_HL);
			EmitCode__call(iname);
			EmitCode__down();
			RTKindIDs__emit_weak_ID_as_val(K_rulebook_outcome);
			EmitCode__val_iname(K_value, RTRulebooks__nro_iname(nro));
			EmitCode__up();
			EmitCode__rtrue();
			break;
		}
		case FAILURE_OUTCOME: {
			inter_name *iname = Hierarchy__find(RULEBOOKFAILS_HL);
			EmitCode__call(iname);
			EmitCode__down();
			RTKindIDs__emit_weak_ID_as_val(K_rulebook_outcome);
			EmitCode__val_iname(K_value, RTRulebooks__nro_iname(nro));
			EmitCode__up();
			EmitCode__rtrue();
			break;
		}
		case NO_OUTCOME:
			EmitCode__rfalse();
			break;
		default:
			internal_error("bad RBO outcome kind");
	}
}

#line 717 "inform7/runtime-module/Chapter 5/Rulebooks.w"
void RTRulebooks__RulebookOutcomePrintingRule(void) {
}

#line 43 "inform7/runtime-module/Chapter 5/Variables.w"
nonlocal_variable_emission RTVariables__default_nve(void) {
	nonlocal_variable_emission nve;
	nve.iname_form = NULL;

	nve.nothing_form = FALSE;

	nve.shv_set_ID = NULL;
	nve.shv_index = -1;
	nve.allow_access_even_if_does_not_exist = FALSE;

	nve.use_own_iname = FALSE;
	return nve;
}

#line 60 "inform7/runtime-module/Chapter 5/Variables.w"
nonlocal_variable_emission RTVariables__nve_from_nothing(void) {
	nonlocal_variable_emission nve = RTVariables__default_nve();
	nve.nothing_form = TRUE;
	return nve;
}

#line 66 "inform7/runtime-module/Chapter 5/Variables.w"
nonlocal_variable_emission RTVariables__nve_from_iname(inter_name *iname) {
	nonlocal_variable_emission nve = RTVariables__default_nve();
	nve.iname_form = iname;
	return nve;
}

#line 72 "inform7/runtime-module/Chapter 5/Variables.w"
nonlocal_variable_emission RTVariables__nve_from_mstack(inter_name *iname,
	int index, int allow_access_even_if_does_not_exist) {
	nonlocal_variable_emission nve = RTVariables__default_nve();
	nve.shv_set_ID = iname;
	nve.shv_index = index;
	nve.allow_access_even_if_does_not_exist = allow_access_even_if_does_not_exist;
	return nve;
}

#line 81 "inform7/runtime-module/Chapter 5/Variables.w"
nonlocal_variable_emission RTVariables__nve_from_own_iname(void) {
	nonlocal_variable_emission nve = RTVariables__default_nve();
	nve.use_own_iname = TRUE;
	return nve;
}

#line 90 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__set_NVE(nonlocal_variable *nlv, nonlocal_variable_emission nve) {
	if (nlv == NULL) internal_error("null nlv");
	nlv->compilation_data.lvalue_nve = nve;
	nlv->compilation_data.rvalue_nve = nve;
}

#line 100 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__store_in_this_iname(nonlocal_variable *nlv, inter_name *iname) {
	RTVariables__set_NVE(nlv, RTVariables__nve_from_iname(iname));
}

#line 104 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__understood_variable(nonlocal_variable *nlv) {
	RTVariables__store_in_this_iname(nlv, Hierarchy__find(PARSED_NUMBER_HL));
}

#line 112 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__identifier_translates(nonlocal_variable *nlv, text_stream *name) {
	if (nlv->compilation_data.nlv_name_translated) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_QuantityTranslatedAlready),
			"this variable has already been translated",
			"so there must be some duplication somewhere.");
	}
	nlv->compilation_data.nlv_name_translated = TRUE;
	if (Str__eq(name, TL_IS_8578)) {
		RTVariables__set_NVE(nlv, RTVariables__nve_from_nothing());
	} else {
		inter_name *as_iname = HierarchyLocations__find_by_name(Emit__tree(), name);
		RTVariables__store_in_this_iname(nlv, as_iname);
	}
}

#line 128 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__set_NVE_from_existing(nonlocal_variable *nlv, nonlocal_variable *other) {
	if (nlv == NULL) internal_error("null nlv");
	if (other == NULL) internal_error("null other");
	RTVariables__set_NVE(nlv, other->compilation_data.rvalue_nve);
}

#line 141 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__tie_NLV_to_shared_variable(nonlocal_variable *nlv, shared_variable *shv) {
	if (nlv == NULL) internal_error("null nlv");
	if (SharedVariables__is_actor(shv)) {
		RTVariables__store_in_this_iname(nlv, Hierarchy__find(ACTOR_HL));
	} else {
		nlv->compilation_data.lvalue_nve =
			RTVariables__nve_from_mstack(SharedVariables__get_owner_iname(shv),
				SharedVariables__get_index(shv), FALSE);
		nlv->compilation_data.rvalue_nve =
			RTVariables__nve_from_mstack(SharedVariables__get_owner_iname(shv),
				SharedVariables__get_index(shv), TRUE);
	}
}

#line 158 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__compile_NVE_as_val(nonlocal_variable *nlv, nonlocal_variable_emission *nve) {
	if (nve->iname_form) {
		EmitCode__val_iname(K_value, nve->iname_form);
	} else if (nve->shv_set_ID) {
		EmitCode__inv(LOOKUP_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(MSTACK_HL));
			int ex = MSTVO_HL;
			if (nve->allow_access_even_if_does_not_exist) ex = MSTVON_HL;
			EmitCode__call(Hierarchy__find(ex));
			EmitCode__down();
				EmitCode__val_iname(K_value, nve->shv_set_ID);
				EmitCode__val_number((inter_ti) nve->shv_index);
			EmitCode__up();
		EmitCode__up();
	} else if (nve->use_own_iname) {
		EmitCode__val_iname(K_value, RTVariables__iname(nlv));
	} else if (nve->nothing_form) {
		EmitCode__val_iname(K_value, Hierarchy__find(NOTHING_HL));
	} else {
		internal_error("improperly formed nve");
	}
}

#line 213 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__set_write_schema(nonlocal_variable *nlv, text_stream *sch) {
	nlv->compilation_data.nlv_write_schema = Str__duplicate(sch);
}

#line 217 "inform7/runtime-module/Chapter 5/Variables.w"
text_stream *RTVariables__get_write_schema(nonlocal_variable *nlv) {
	if (nlv == NULL) return NULL;
	return nlv->compilation_data.nlv_write_schema;
}

#line 237 "inform7/runtime-module/Chapter 5/Variables.w"
variable_compilation_data RTVariables__new_compilation_data(void) {
	variable_compilation_data data;
	data.nlv_package = NULL;
	data.hierarchy_location_id = -1;
	data.nlv_iname = NULL;
	data.nlv_name_translated = FALSE;
	data.rvalue_nve = RTVariables__nve_from_own_iname();
	data.lvalue_nve = RTVariables__nve_from_own_iname();
	data.nlv_write_schema = NULL;
	data.var_is_initialisable_anyway = FALSE;
	return data;
}

#line 254 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__set_hierarchy_location(nonlocal_variable *nlv, int hl) {
	nlv->compilation_data.hierarchy_location_id = hl;
}

#line 258 "inform7/runtime-module/Chapter 5/Variables.w"
package_request *RTVariables__package(nonlocal_variable *nlv) {
	if (nlv->compilation_data.nlv_package == NULL)
		nlv->compilation_data.nlv_package =
			Hierarchy__local_package_to(VARIABLES_HAP,
				nlv->nlv_created_at);
	return nlv->compilation_data.nlv_package;
}

#line 266 "inform7/runtime-module/Chapter 5/Variables.w"
inter_name *RTVariables__iname(nonlocal_variable *nlv) {
	if (nlv->compilation_data.nlv_iname == NULL) {
		if (nlv->compilation_data.hierarchy_location_id >= 0)
			nlv->compilation_data.nlv_iname =
				Hierarchy__find(nlv->compilation_data.hierarchy_location_id);
		else
			nlv->compilation_data.nlv_iname =
				Hierarchy__make_iname_with_memo(VARIABLE_HL,
					RTVariables__package(nlv), nlv->name);
	}
	return nlv->compilation_data.nlv_iname;
}

#line 284 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__make_initialisable(nonlocal_variable *nlv) {
	nlv->compilation_data.var_is_initialisable_anyway = TRUE;
}

#line 288 "inform7/runtime-module/Chapter 5/Variables.w"
int RTVariables__stored_in_own_iname(nonlocal_variable *nlv) {
	if (nlv->compilation_data.lvalue_nve.use_own_iname) return TRUE;
	return FALSE;
}

#line 293 "inform7/runtime-module/Chapter 5/Variables.w"
int RTVariables__is_initialisable(nonlocal_variable *nlv) {
	if (RTVariables__stored_in_own_iname(nlv)) return TRUE;
	if (nlv->compilation_data.var_is_initialisable_anyway) return TRUE;
	return FALSE;
}

#line 299 "inform7/runtime-module/Chapter 5/Variables.w"
int value_understood_variable_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 311 "inform7/runtime-module/Chapter 5/Variables.w"
int RTVariables__compile(inference_subject_family *f, int ignored) {
	nonlocal_variable *nlv;
	LOOP_OVER(nlv, nonlocal_variable) {
		package_request *pack = RTVariables__package(nlv);
		Hierarchy__apply_metadata_from_wording(pack, VARIABLE_NAME_MD_HL, nlv->name);
		if ((Wordings__first_wn(nlv->name) >= 0) && (NonlocalVariables__is_global(nlv))) {
			Hierarchy__apply_metadata_from_number(pack, VARIABLE_AT_MD_HL,
				(inter_ti) Wordings__first_wn(nlv->name));
			heading *h = Headings__of_wording(nlv->name);
			if (CompletionModule__has_heading_id(h))
				Hierarchy__apply_metadata_from_heading(pack, VARIABLE_HEADING_MD_HL, h);
			Hierarchy__apply_metadata_from_number(pack, VARIABLE_INDEXABLE_MD_HL,
				((h) && (h->index_definitions_made_under_this))?1:0);
			if (Preform__parse_nt_against_word_range(value_understood_variable_name_NTM, nlv->name, NULL, NULL))
				Hierarchy__apply_metadata_from_number(pack, VARIABLE_UNDERSTOOD_MD_HL, 1);
			if (Wordings__nonempty(nlv->var_documentation_symbol))
				Hierarchy__apply_metadata_from_raw_wording(pack, VARIABLE_DOCUMENTATION_MD_HL,
					Wordings__one_word(Wordings__first_wn(nlv->var_documentation_symbol)));
			TEMPORARY_TEXT(contents)
			Kinds__Textual__write(contents, nlv->nlv_kind);
			Hierarchy__apply_metadata(pack, VARIABLE_CONTENTS_MD_HL, contents);
			DISCARD_TEXT(contents)
		}
		if ((RTVariables__stored_in_own_iname(nlv)) ||
			(nlv->constant_at_run_time == FALSE)) {
			inter_name *iname = RTVariables__iname(nlv);
			if (nlv->compilation_data.nlv_name_translated == FALSE) {
				inter_pair val = RTVariables__initial_value_as_pair(iname, nlv);
				Emit__variable(iname, nlv->nlv_kind, val);
			} else {
				if (nlv->compilation_data.lvalue_nve.iname_form) {
					inter_symbol *S = InterNames__to_symbol(iname);
					inter_symbol *H = InterNames__to_symbol(nlv->compilation_data.lvalue_nve.iname_form);
					Wiring__wire_to(S, H);
					Hierarchy__apply_metadata_from_iname(pack, VARIABLE_COUNTERPART_MD_HL,
						nlv->compilation_data.lvalue_nve.iname_form);
				}
			}
			
{
#line 368 "inform7/runtime-module/Chapter 5/Variables.w"
	if (nlv == NonlocalVariables__command_prompt_variable()) {
		inter_name *iname = RTVariables__iname(nlv);
		inter_name *cpt_iname =
			Hierarchy__make_iname_in(COMMANDPROMPTTEXT_HL, InterNames__location(iname));
		packaging_state save = Functions__begin(cpt_iname);
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_text, iname);
		EmitCode__up();
		Functions__end(save);
		Hierarchy__make_available(cpt_iname);
	}

}
#line 349 "inform7/runtime-module/Chapter 5/Variables.w"
;
		}
		if (nlv == max_score_VAR) {
			inter_name *iname = Hierarchy__make_iname_in(INITIAL_MAX_SCORE_HL, pack);
			Hierarchy__make_available(iname);
			if (VariableSubjects__has_initial_value_set(max_score_VAR)) {
				Emit__initial_value_as_constant(iname, max_score_VAR);
			} else {
				Emit__numeric_constant(iname, 0);
			}
		}
	}
	return TRUE;
}

#line 386 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__initial_value_as_array_entry(nonlocal_variable *nlv) {
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	RTVariables__holster_initial_value(&VH, nlv);
	inter_pair val = Holsters__unholster_to_pair(&VH);
	EmitArrays__generic_entry(val);
}

#line 393 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__initial_value_as_val(nonlocal_variable *nlv) {
	value_holster VH = Holsters__new(INTER_VAL_VHMODE);
	RTVariables__holster_initial_value(&VH, nlv);
	Holsters__unholster_to_code_val(Emit__tree(), &VH);
}

#line 399 "inform7/runtime-module/Chapter 5/Variables.w"
inter_pair RTVariables__initial_value_as_pair(inter_name *iname, nonlocal_variable *nlv) {
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	packaging_state save = Packaging__enter_home_of(iname);
	RTVariables__holster_initial_value(&VH, nlv);
	inter_pair val = Holsters__unholster_to_pair(&VH);
	Packaging__exit(Emit__tree(), save);
	return val;
}

#line 421 "inform7/runtime-module/Chapter 5/Variables.w"
void RTVariables__holster_initial_value(value_holster *VH, nonlocal_variable *nlv) {
	parse_node *val =
		NonlocalVariables__substitute_constants(
			VariableSubjects__get_initial_value(
				nlv));
	if (Node__is(val, UNKNOWN_NT)) {
		current_sentence = nlv->nlv_created_at;
		
{
#line 438 "inform7/runtime-module/Chapter 5/Variables.w"
	if (DefaultValues__to_holster(VH, nlv->nlv_kind, nlv->name, "variable", FALSE)
		== FALSE) {
		if (nlv->var_is_allowed_to_be_zero) {
			Holsters__holster_pair(VH, InterValuePairs__number(0));
		} else {
			wording W = Kinds__Behaviour__get_name(nlv->nlv_kind, FALSE);
			Problems__quote_wording(1, nlv->name);
			Problems__quote_wording(2, W);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_EmptyDataType));
			Problems__issue_problem_segment(
				"I am unable to put any value into the variable '%1', because "
				"%2 is a kind of value with no actual values.");
			Problems__issue_problem_end();
		}
	}

}
#line 428 "inform7/runtime-module/Chapter 5/Variables.w"

	} else {
		current_sentence = VariableSubjects__origin_of_initial_value(nlv);
		if (Lvalues__get_storage_form(val) == NONLOCAL_VARIABLE_NT)
			
{
#line 455 "inform7/runtime-module/Chapter 5/Variables.w"
	nonlocal_variable *the_other = Node__get_constant_nonlocal_variable(val);
	if (the_other == NULL) internal_error(
		"Tried to compile initial value of variable as null variable");
	if (the_other == nlv) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, nlv->name);
		Problems__quote_kind(3, nlv->nlv_kind);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_InitialiseQ2));
		Problems__issue_problem_segment(
			"The sentence %1 tells me that '%2', which should be %3 "
			"that varies, is to have an initial value equal to itself - "
			"this is such an odd thing to say that I think I must have "
			"misunderstood.");
		Problems__issue_problem_end();
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, nlv->name);
		Problems__quote_kind(3, nlv->nlv_kind);
		Problems__quote_wording(4, the_other->name);
		Problems__quote_kind(5, the_other->nlv_kind);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_InitialiseQ1));
		Problems__issue_problem_segment(
			"The sentence %1 tells me that '%2', which should be %3 "
			"that varies, is to have an initial value equal to '%4', "
			"which in turn is %5 that varies. At the start of play, "
			"variable values have to be set equal to definite constants, "
			"so this is not allowed.");
		Problems__issue_problem_end();
	}

}
#line 432 "inform7/runtime-module/Chapter 5/Variables.w"

		else CompileValues__constant_to_holster(VH, val, nlv->nlv_kind);
	}
}

#line 28 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__initialise_pcd(property *prn, package_request *pkg, inter_name *iname,
	text_stream *translation) {
	prn->compilation_data.prop_package = pkg;
	prn->compilation_data.prop_iname = iname;
	prn->compilation_data.translation = Str__duplicate(translation);
	prn->compilation_data.accessed = NULL;
	prn->compilation_data.accessibility_iname = NULL;
	prn->compilation_data.do_not_compile = FALSE;
	prn->compilation_data.translated = FALSE;
	prn->compilation_data.store_in_negation = FALSE;
	prn->compilation_data.implemented_as_attribute = NOT_APPLICABLE;
	prn->compilation_data.visited_on_traverse = -1;
	prn->compilation_data.use_non_typesafe_0 = FALSE;
	prn->compilation_data.include_in_index = TRUE;
	prn->compilation_data.indexed_already = FALSE;
}

#line 49 "inform7/runtime-module/Chapter 5/Properties.w"
package_request *RTProperties__package(property *prn) {
	if (prn == NULL) internal_error("tried to find package for null property");
	if ((Properties__is_either_or(prn)) && (prn->compilation_data.store_in_negation))
		return RTProperties__package(EitherOrProperties__get_negation(prn));
	if (prn->compilation_data.prop_package == NULL)
		prn->compilation_data.prop_package =
			Hierarchy__local_package_to(PROPERTIES_HAP, prn->where_created);
	return prn->compilation_data.prop_package;
}

#line 59 "inform7/runtime-module/Chapter 5/Properties.w"
inter_name *RTProperties__iname(property *prn) {
	if (prn == NULL) internal_error("tried to find iname for null property");
	if ((Properties__is_either_or(prn)) && (prn->compilation_data.store_in_negation))
		return RTProperties__iname(EitherOrProperties__get_negation(prn));
	if (prn->compilation_data.prop_iname == NULL) {
		wording memo = prn->name;
		if ((Wordings__empty(memo)) &&
			(Str__len(prn->compilation_data.translation) > 0))
			memo = Feeds__feed_text(prn->compilation_data.translation);
		prn->compilation_data.prop_iname =
			Hierarchy__make_iname_with_memo(PROPERTY_HL,
				RTProperties__package(prn), memo);
		if (Str__len(prn->compilation_data.translation) > 0) {
			TEMPORARY_TEXT(T)
			LOOP_THROUGH_TEXT(pos, prn->compilation_data.translation) {
				inchar32_t c = Str__get(pos);
				if ((Characters__isalpha(c)) || (Characters__isdigit(c)) || (c == '_'))
					PUT_TO(T, c);
				else
					PUT_TO(T, '_');
			}
			Str__truncate(T, 31);
			InterNames__set_translation(prn->compilation_data.prop_iname, T);
			prn->compilation_data.translated = TRUE;
			DISCARD_TEXT(T)
		}
	}
	return prn->compilation_data.prop_iname;
}

#line 92 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__do_not_compile(property *prn) {
	prn->compilation_data.do_not_compile = TRUE;
}

#line 96 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__can_be_compiled(property *prn) {
	if ((prn == NULL) || (prn->compilation_data.do_not_compile)) return FALSE;
	return TRUE;
}

#line 117 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__stored_in_negation(property *prn) {
	if ((prn == NULL) || (prn->either_or_data == NULL))
		internal_error("non-EO property");
	return prn->compilation_data.store_in_negation;
}

#line 123 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__store_in_negation(property *prn) {
	if ((prn == NULL) || (prn->either_or_data == NULL)) internal_error("non-EO property");
	property *neg = EitherOrProperties__get_negation(prn);
	if (neg == NULL) internal_error("singleton EO cannot store in negation");

	prn->compilation_data.store_in_negation = TRUE;
	neg->compilation_data.store_in_negation = FALSE;
}

#line 135 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__set_translation(property *prn, text_stream *T) {
	inter_name *iname = RTProperties__iname(prn);
	InterNames__set_translation(iname, T);
	prn->compilation_data.translated = TRUE;
}

#line 141 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__set_translation_and_make_available(property *prn, text_stream *T) {
	inter_name *iname = RTProperties__iname(prn);
	InterNames__set_translation(iname, T);
	inter_tree *I = InterPackage__tree(InterSymbol__package(InterNames__to_symbol(iname)));
	if (Wiring__find_socket(I, T) == NULL) Hierarchy__make_available(iname);
	prn->compilation_data.translated = TRUE;
}

#line 149 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__has_been_translated(property *prn) {
	return prn->compilation_data.translated;
}

#line 153 "inform7/runtime-module/Chapter 5/Properties.w"
text_stream *RTProperties__current_translation(property *prn) {
	if (prn->compilation_data.translated == FALSE) return NULL;
	return InterNames__get_translation(RTProperties__iname(prn));
}

#line 161 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__set_accessible(property *prn, wording W) {
	if (Str__len(prn->compilation_data.accessed) > 0) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatesPropertyAlready),
			"this property has already been translated",
			"so there must be some duplication somewhere.");
		return;
	}
	prn->compilation_data.accessed = Str__new();
	WRITE_TO(prn->compilation_data.accessed, "%N", Wordings__first_wn(W));
}

#line 173 "inform7/runtime-module/Chapter 5/Properties.w"
inter_name *RTProperties__accessibility_iname(property *prn) {
	if (Str__len(prn->compilation_data.accessed) == 0) return NULL;
	if (prn->compilation_data.accessibility_iname == NULL) {
		prn->compilation_data.accessibility_iname = InterNames__explicitly_named(
			prn->compilation_data.accessed, RTProperties__package(prn));
		Hierarchy__make_available(prn->compilation_data.accessibility_iname);
	}
	return prn->compilation_data.accessibility_iname;
}

#line 186 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__is_shown_in_index(property *prn) {
	return prn->compilation_data.include_in_index;
}
void RTProperties__dont_show_in_index(property *prn) {
	prn->compilation_data.include_in_index = FALSE;
}

#line 193 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__set_indexed_already_flag(property *prn, int state) {
	prn->compilation_data.indexed_already = state;
}

#line 197 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__get_indexed_already_flag(property *prn) {
	return prn->compilation_data.indexed_already;
}

#line 204 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__compile(void) {
	property *prn;
	LOOP_OVER(prn, property) {
		if ((Properties__is_either_or(prn)) &&
			(prn->compilation_data.store_in_negation)) continue;
		kind *K = Properties__kind_of_contents(prn);
		if (K == NULL) internal_error("kindless property");
		package_request *pack = RTProperties__package(prn);
		inter_name *iname = RTProperties__iname(prn);
		
{
#line 220 "inform7/runtime-module/Chapter 5/Properties.w"
	Emit__property(iname, K);

}
#line 213 "inform7/runtime-module/Chapter 5/Properties.w"
;
		
{
#line 223 "inform7/runtime-module/Chapter 5/Properties.w"
	if (Wordings__nonempty(prn->name)) {
		Hierarchy__apply_metadata_from_wording(pack, PROPERTY_NAME_MD_HL, prn->name);
	} else {
		Hierarchy__apply_metadata(pack, PROPERTY_NAME_MD_HL, InterNames__get_translation(iname));
	}
	InterSymbol__set_flag(InterNames__to_symbol(iname), PERMIT_NAME_CLASH_ISYMF);
	Hierarchy__apply_metadata_from_number(pack, PROPERTY_ORDER_MD_HL,
		(inter_ti) prn->allocation_id);
	inter_name *accessible = RTProperties__accessibility_iname(prn);
	if (accessible) Emit__iname_constant(accessible, K_value, iname);

}
#line 214 "inform7/runtime-module/Chapter 5/Properties.w"
;
		
{
#line 237 "inform7/runtime-module/Chapter 5/Properties.w"
	inter_name *id_iname = Hierarchy__make_iname_in(PROPERTY_ID_HL, pack);
	Emit__numeric_constant(id_iname, 0); 

}
#line 215 "inform7/runtime-module/Chapter 5/Properties.w"
;
	}
}

#line 252 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__use_non_typesafe_0(property *prn) {
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	prn->compilation_data.use_non_typesafe_0 = TRUE;
}

#line 257 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__uses_non_typesafe_0(property *prn) {
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	return prn->compilation_data.use_non_typesafe_0;
}

#line 262 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__compile_vp_default_value(value_holster *VH, property *prn) {
	if (RTProperties__uses_non_typesafe_0(prn)) {
		if (Holsters__value_pair_allowed(VH))
			Holsters__holster_pair(VH, InterValuePairs__number(0));
		return TRUE;
	}
	kind *K = ValueProperties__kind(prn);
	return DefaultValues__to_holster(VH, K, prn->name, "property", FALSE);
}

#line 277 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__test_property_value_schema(annotated_i6_schema *asch, property *prn) {
	kind *K = Cinders__kind_of_term(asch->pt0);
	if (Kinds__Behaviour__is_object(K)) return FALSE;
	Calculus__Schemas__modify(asch->schema, "%k >> *1 . %n == *2",
		K, RTProperties__iname(prn));
	return TRUE;
}

#line 285 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__set_property_value_schema(annotated_i6_schema *asch, property *prn) {
	kind *K = Cinders__kind_of_term(asch->pt0);
	if (Kinds__Behaviour__is_object(K)) return FALSE;
	Calculus__Schemas__modify(asch->schema, "WriteGProperty(%k, *1, %n, *2)",
		K, RTProperties__iname(prn));
	return TRUE;
}

#line 298 "inform7/runtime-module/Chapter 5/Properties.w"
void RTProperties__write_either_or_schemas(adjective_meaning *am, property *prn, int T) {
	kind *K = AdjectiveMeaningDomains__get_kind(am);
	if (RTProperties__stored_in_negation(prn)) {
		property *neg = EitherOrProperties__get_negation(prn);

		i6_schema *sch = AdjectiveMeanings__make_schema(am, TEST_ATOM_TASK);
		Calculus__Schemas__modify(sch, "%k >> *1 . %n == false", K,
			RTProperties__iname(neg));

		sch = AdjectiveMeanings__make_schema(am, NOW_ATOM_TRUE_TASK);
		Calculus__Schemas__modify(sch, "WriteGProperty(%k, *1, %n, 0)", K,
			RTProperties__iname(neg));

		sch = AdjectiveMeanings__make_schema(am, NOW_ATOM_FALSE_TASK);
		Calculus__Schemas__modify(sch, "WriteGProperty(%k, *1, %n, 1)", K,
			RTProperties__iname(neg));
	} else {
		i6_schema *sch = AdjectiveMeanings__make_schema(am, TEST_ATOM_TASK);
		Calculus__Schemas__modify(sch, "%k >> *1 . %n", K,
			RTProperties__iname(prn));

		sch = AdjectiveMeanings__make_schema(am, NOW_ATOM_TRUE_TASK);
		Calculus__Schemas__modify(sch, "WriteGProperty(%k, *1, %n, 1)", K,
			RTProperties__iname(prn));

		sch = AdjectiveMeanings__make_schema(am, NOW_ATOM_FALSE_TASK);
		Calculus__Schemas__modify(sch, "WriteGProperty(%k, *1, %n, 0)", K,
			RTProperties__iname(prn));
	}
}

#line 333 "inform7/runtime-module/Chapter 5/Properties.w"
int RTProperties__test_provision_schema(annotated_i6_schema *asch) {
	kind *K = Cinders__kind_of_term(asch->pt0);
	property *prn = Rvalues__to_property(asch->pt1.constant);
	if (K) {
		if (prn) {
			if (Kinds__Behaviour__is_object(K))
				
{
#line 358 "inform7/runtime-module/Chapter 5/Properties.w"
	Calculus__Schemas__modify(asch->schema, "ProvidesProperty(%k, *1, *2)", K);

}
#line 339 "inform7/runtime-module/Chapter 5/Properties.w"

			else
				
{
#line 364 "inform7/runtime-module/Chapter 5/Properties.w"
	if (PropertyPermissions__find(KindSubjects__from_kind(K), prn, TRUE))
		Calculus__Schemas__modify(asch->schema, "true");
	else
		Calculus__Schemas__modify(asch->schema, "false");

}
#line 341 "inform7/runtime-module/Chapter 5/Properties.w"
;
			return TRUE;
		} else if (Kinds__Behaviour__is_object(K)) {
			kind *PK = Cinders__kind_of_term(asch->pt1);
			if (Kinds__get_construct(PK) == CON_property) {
				
{
#line 358 "inform7/runtime-module/Chapter 5/Properties.w"
	Calculus__Schemas__modify(asch->schema, "ProvidesProperty(%k, *1, *2)", K);

}
#line 346 "inform7/runtime-module/Chapter 5/Properties.w"
;
				return TRUE;
			}
		}
	}
	return FALSE;
}

#line 11 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__def_bit(int id, inter_ti val) {
	inter_name *iname = Hierarchy__find(id);
	Hierarchy__make_available(iname);
	Emit__named_numeric_constant_hex(iname, val);
}

#line 17 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__compile_generic_constants(void) {
	RTRelations__def_bit(RELS_SYMMETRIC_HL,        0x8000);
	RTRelations__def_bit(RELS_EQUIVALENCE_HL,      0x4000);
	RTRelations__def_bit(RELS_X_UNIQUE_HL,         0x2000);
	RTRelations__def_bit(RELS_Y_UNIQUE_HL,         0x1000);
	RTRelations__def_bit(RELS_TEST_HL,             0x0800);
	RTRelations__def_bit(RELS_ASSERT_TRUE_HL,      0x0400);
	RTRelations__def_bit(RELS_ASSERT_FALSE_HL,     0x0200);
	RTRelations__def_bit(RELS_SHOW_HL,             0x0100);
	RTRelations__def_bit(RELS_ROUTE_FIND_HL,       0x0080);
	RTRelations__def_bit(RELS_ROUTE_FIND_COUNT_HL, 0x0040);
	RTRelations__def_bit(RELS_LOOKUP_ANY_HL,       0x0008);
	RTRelations__def_bit(RELS_LOOKUP_ALL_X_HL,     0x0004);
	RTRelations__def_bit(RELS_LOOKUP_ALL_Y_HL,     0x0002);
	RTRelations__def_bit(RELS_LIST_HL,             0x0001);
	RTRelations__def_bit(TTF_SUM_HL,               (0x0800 + 0x0400 + 0x0200));
	
	
{
#line 45 "inform7/runtime-module/Chapter 5/Relations.w"
	if (TargetVMs__is_16_bit(Task__vm())) {
		RTRelations__def_bit(REL_BLOCK_HEADER_HL, 0x100*5 + 13);
	} else {
		RTRelations__def_bit(REL_BLOCK_HEADER_HL, (0x100*6 + 13)*0x10000);
	}

}
#line 34 "inform7/runtime-module/Chapter 5/Relations.w"
;
}

#line 65 "inform7/runtime-module/Chapter 5/Relations.w"
bp_compilation_data RTRelations__new_compilation_data(binary_predicate *bp) {
	bp_compilation_data bpcd;
	bpcd.bp_package = NULL;
	bpcd.data_iname = NULL;
	bpcd.handler_iname = NULL;
	bpcd.initialiser_iname = NULL;
	bpcd.record_needed = FALSE;
	bpcd.fast_route_finding = FALSE;
	bpcd.guarding = NULL;
	return bpcd;
}

#line 77 "inform7/runtime-module/Chapter 5/Relations.w"
package_request *RTRelations__package(binary_predicate *bp) {
	if (bp == NULL) internal_error("null bp");
	if (bp->compilation_data.bp_package == NULL)
		bp->compilation_data.bp_package =
			Hierarchy__local_package_to(RELATIONS_HAP, bp->bp_created_at);
	return bp->compilation_data.bp_package;
}

#line 93 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__mark_as_needed(binary_predicate *bp) {
	RTRelations__iname(bp);
}

#line 97 "inform7/runtime-module/Chapter 5/Relations.w"
inter_name *RTRelations__iname(binary_predicate *bp) {
	bp->compilation_data.record_needed = TRUE;
	if (bp->compilation_data.data_iname == NULL)
		bp->compilation_data.data_iname =
			Hierarchy__make_iname_in(RELATION_RECORD_HL,
				RTRelations__package(bp));
	return bp->compilation_data.data_iname;
}

#line 106 "inform7/runtime-module/Chapter 5/Relations.w"
inter_name *RTRelations__initialiser_iname(binary_predicate *bp) {
	if (bp->compilation_data.initialiser_iname == NULL)
		bp->compilation_data.initialiser_iname =
			Hierarchy__make_iname_in(RELATION_INITIALISER_FN_HL,
				RTRelations__package(bp));
	return bp->compilation_data.initialiser_iname;
}

#line 114 "inform7/runtime-module/Chapter 5/Relations.w"
inter_name *RTRelations__handler_iname(binary_predicate *bp) {
	if (bp->compilation_data.handler_iname == NULL)
		bp->compilation_data.handler_iname =
			Hierarchy__make_iname_in(HANDLER_FN_HL,
				RTRelations__package(bp));
	return bp->compilation_data.handler_iname;
}

#line 122 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__use_frf(binary_predicate *bp) {
	bp->compilation_data.fast_route_finding = TRUE;
	bp->reversal->compilation_data.fast_route_finding = TRUE;
}

#line 127 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__guard(binary_predicate *bp, relation_guard *rg) {
	bp->compilation_data.guarding = rg;
}

#line 135 "inform7/runtime-module/Chapter 5/Relations.w"
int RTRelations__minimal(binary_predicate *bp) {
	if (bp == NULL) return FALSE;
	if ((bp == R_equality) || (bp->reversal == R_equality)) return TRUE;
	if ((bp == R_meaning) || (bp->reversal == R_meaning)) return TRUE;
	if ((bp == R_provision) || (bp->reversal == R_provision)) return TRUE;
	if ((bp == R_universal) || (bp->reversal == R_universal)) return TRUE;
	return FALSE;
}

#line 144 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__compile(void) {
	if (R_empty) {
		inter_name *iname = Hierarchy__find(MEANINGLESS_RR_HL);
		Emit__iname_constant(iname, K_value, RTRelations__iname(R_empty));
		Hierarchy__make_available(iname);
	}

	binary_predicate *bp;
	LOOP_OVER(bp, binary_predicate) {
		if (bp->compilation_data.record_needed) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "relation %A",  &(bp->relation_name));
			Sequence__queue_at(&RTRelations__compilation_agent,
				STORE_POINTER_binary_predicate(bp), desc, bp->bp_created_at);
			if (bp->compilation_data.guarding) {
				text_stream *desc = Str__new();
				WRITE_TO(desc, "relation guard for %A",  &(bp->relation_name));
				Sequence__queue_at(&RTRelations__guard_compilation_agent,
					STORE_POINTER_relation_guard(bp->compilation_data.guarding),
					desc, bp->bp_created_at);
			}
		}
		if ((bp->compilation_data.record_needed) || (bp->right_way_round)) {
			text_stream *mdesc = Str__new();
			WRITE_TO(mdesc, "relation metadata for %A",  &(bp->relation_name));
			Sequence__queue_at(&RTRelations__metadata_agent,
				STORE_POINTER_binary_predicate(bp), mdesc, bp->bp_created_at);
		}
	}
}

#line 179 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__metadata_agent(compilation_subtask *t) {
	binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(t->data);
	package_request *pack = RTRelations__package(bp);
	inter_name *id_iname = Hierarchy__make_iname_in(RELATION_ID_HL, pack);
	Emit__numeric_constant(id_iname, 0);
	if (bp->compilation_data.record_needed) {
		inter_name *md_iname = Hierarchy__make_iname_in(RELATION_VALUE_MD_HL, pack);
		Emit__iname_constant(md_iname, K_value, RTRelations__iname(bp));
	}
	TEMPORARY_TEXT(desc)
	BinaryPredicateFamilies__describe_for_index(desc, bp);
	if (Str__len(desc) > 0)
		Hierarchy__apply_metadata(pack, RELATION_DESCRIPTION_MD_HL, desc);
	DISCARD_TEXT(desc)
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%A", &(bp->relation_name));
	if (Str__len(name) > 0)
		Hierarchy__apply_metadata(pack, RELATION_NAME_MD_HL, name);
	DISCARD_TEXT(name)
	for (int i=0; i<2; i++) {
		TEMPORARY_TEXT(details)
		BPTerms__index(details, &(bp->term_details[i]));
		if (Str__len(details) > 0)
			Hierarchy__apply_metadata(pack,
				(i==0)?RELATION_TERM0_MD_HL:RELATION_TERM1_MD_HL, details);
		DISCARD_TEXT(details)
	}
	Hierarchy__apply_metadata_from_number(pack, RELATION_AT_MD_HL,
		(inter_ti) Wordings__first_wn(Node__get_text(bp->bp_created_at)));
}

#line 220 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__compilation_agent(compilation_subtask *t) {
	binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(t->data);
	package_request *pack = RTRelations__package(bp);
	inter_name *handler = NULL;

	if (ExplicitRelations__stored_dynamically(bp) == FALSE)
		
{
#line 467 "inform7/runtime-module/Chapter 5/Relations.w"
	text_stream *X = TL_IS_8583, *Y = TL_IS_8584;
	binary_predicate *dbp = bp;
	if (bp->right_way_round == FALSE) { X = TL_IS_8585; Y = TL_IS_8586; dbp = bp->reversal; }

	handler = RTRelations__handler_iname(bp);
	packaging_state save = Functions__begin(handler);
	inter_symbol *rr_s = LocalVariables__new_other_as_symbol(TL_IS_8587);
	inter_symbol *task_s = LocalVariables__new_other_as_symbol(TL_IS_8588);
	local_variable *X_lv = LocalVariables__new_other_parameter(TL_IS_8589);
	local_variable *Y_lv = LocalVariables__new_other_parameter(TL_IS_8590);
	inter_symbol *X_s = LocalVariables__declare(X_lv);
	inter_symbol *Y_s = LocalVariables__declare(Y_lv);
	local_variable *Z1_lv = LocalVariables__new_internal_commented(TL_IS_8591, TL_IS_8592);
	local_variable *Z2_lv = LocalVariables__new_internal_commented(TL_IS_8593, TL_IS_8594);
	local_variable *Z3_lv = LocalVariables__new_internal_commented(TL_IS_8595, TL_IS_8596);
	local_variable *Z4_lv = LocalVariables__new_internal_commented(TL_IS_8597, TL_IS_8598);
	inter_symbol *Z1_s = LocalVariables__declare(Z1_lv);
	LocalVariables__declare(Z2_lv);
	inter_symbol *Z3_s = LocalVariables__declare(Z3_lv);
	LocalVariables__declare(Z4_lv);

	annotated_i6_schema asch; i6_schema *i6s = NULL;
	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, task_s);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(RELS_TEST_HL));
				EmitCode__code();
				EmitCode__down();
					
{
#line 667 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		asch = Calculus__Schemas__blank_asch();
		i6s = BinaryPredicateFamilies__get_schema(TEST_ATOM_TASK, dbp, &asch);
		int adapted = FALSE;
		for (int j=0; j<2; j++) {
			i6_schema *fnsc = BinaryPredicates__get_term_as_fn_of_other(bp, j);
			if (fnsc) {
				if (j == 0) {
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, X_s);
						CompileSchemas__from_local_variables_in_val_context(fnsc, Y_lv, Y_lv);
					EmitCode__up();
					adapted = TRUE;
				} else {
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, Y_s);
						CompileSchemas__from_local_variables_in_val_context(fnsc, X_lv, X_lv);
					EmitCode__up();
					adapted = TRUE;
				}
			}
		}
		if (adapted == FALSE) {
			if (i6s == NULL) EmitCode__val_false();
			else CompileSchemas__from_local_variables_in_val_context(i6s, X_lv, Y_lv);
		}
		EmitCode__code();
		EmitCode__down();
			EmitCode__rtrue();
		EmitCode__up();
	EmitCode__up();
	EmitCode__rfalse();

}
#line 499 "inform7/runtime-module/Chapter 5/Relations.w"
;
				EmitCode__up();
			EmitCode__up();
			if (RTRelations__minimal(bp)) {
				EmitCode__inv(DEFAULT_BIP);
				EmitCode__down();
					EmitCode__code();
					EmitCode__down();
						
{
#line 642 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__call(Hierarchy__find(ISSUEUSEDABSTRACTRELATION_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, task_s);
		EmitCode__val_iname(K_value, RTRelations__iname(bp));
	EmitCode__up();

}
#line 507 "inform7/runtime-module/Chapter 5/Relations.w"
;
					EmitCode__up();
				EmitCode__up();
			} else {
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(RELS_LOOKUP_ANY_HL));
					EmitCode__code();
					EmitCode__down();
						
{
#line 780 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		EmitCode__inv(OR_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, Y_s);
				EmitCode__val_iname(K_value, Hierarchy__find(RLANY_GET_X_HL));
			EmitCode__up();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, Y_s);
				EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_X_HL));
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			int t = 0;
			
{
#line 880 "inform7/runtime-module/Chapter 5/Relations.w"
	kind *K = BinaryPredicates__term_kind(dbp, t);
	#ifdef IF_MODULE
	if ((dbp == R_containment) && (K == NULL)) K = K_object;
	if ((dbp == a_has_b_predicate) && (K == NULL)) K = K_object;
	#endif
	if (Deferrals__has_finite_domain(K)) {
		i6_schema loop_schema;
		if (CompileLoops__schema(&loop_schema, K)) {
			CompileSchemas__from_local_variables_in_void_context(&loop_schema, Z1_lv, Z2_lv);
					EmitCode__inv(IF_BIP);
					EmitCode__down();
						EmitCode__inv(INDIRECT4_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, RTRelations__handler_iname(dbp));
							EmitCode__val_symbol(K_value, rr_s);
							EmitCode__val_iname(K_value, Hierarchy__find(RELS_TEST_HL));
							if (t == 0) {
								EmitCode__val_symbol(K_value, Z1_s);
								EmitCode__val_symbol(K_value, X_s);
							} else {
								EmitCode__val_symbol(K_value, X_s);
								EmitCode__val_symbol(K_value, Z1_s);
							}
						EmitCode__up();
						EmitCode__code();
						EmitCode__down();
							EmitCode__inv(IF_BIP);
							EmitCode__down();
								EmitCode__inv(EQ_BIP);
								EmitCode__down();
									EmitCode__val_symbol(K_value, Y_s);
									EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_X_HL));
								EmitCode__up();
								EmitCode__code();
								EmitCode__down();
									EmitCode__rtrue();
								EmitCode__up();
							EmitCode__up();

							EmitCode__inv(IF_BIP);
							EmitCode__down();
								EmitCode__inv(EQ_BIP);
								EmitCode__down();
									EmitCode__val_symbol(K_value, Y_s);
									EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_Y_HL));
								EmitCode__up();
								EmitCode__code();
								EmitCode__down();
									EmitCode__rtrue();
								EmitCode__up();
							EmitCode__up();

							EmitCode__inv(RETURN_BIP);
							EmitCode__down();
								EmitCode__val_symbol(K_value, Z1_s);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
	}

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, Y_s);
			EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_X_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__rfalse();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, Y_s);
			EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_Y_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__rfalse();
		EmitCode__up();
	EmitCode__up();

	if (K == NULL) EmitCode__rfalse();
	else {
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(KINDDEFAULTVALUE_HL));
			EmitCode__down();
				RTKindIDs__emit_strong_ID_as_val(K);
			EmitCode__up();
		EmitCode__up();
	}

}
#line 798 "inform7/runtime-module/Chapter 5/Relations.w"
;
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			t = 1;
			
{
#line 880 "inform7/runtime-module/Chapter 5/Relations.w"
	kind *K = BinaryPredicates__term_kind(dbp, t);
	#ifdef IF_MODULE
	if ((dbp == R_containment) && (K == NULL)) K = K_object;
	if ((dbp == a_has_b_predicate) && (K == NULL)) K = K_object;
	#endif
	if (Deferrals__has_finite_domain(K)) {
		i6_schema loop_schema;
		if (CompileLoops__schema(&loop_schema, K)) {
			CompileSchemas__from_local_variables_in_void_context(&loop_schema, Z1_lv, Z2_lv);
					EmitCode__inv(IF_BIP);
					EmitCode__down();
						EmitCode__inv(INDIRECT4_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, RTRelations__handler_iname(dbp));
							EmitCode__val_symbol(K_value, rr_s);
							EmitCode__val_iname(K_value, Hierarchy__find(RELS_TEST_HL));
							if (t == 0) {
								EmitCode__val_symbol(K_value, Z1_s);
								EmitCode__val_symbol(K_value, X_s);
							} else {
								EmitCode__val_symbol(K_value, X_s);
								EmitCode__val_symbol(K_value, Z1_s);
							}
						EmitCode__up();
						EmitCode__code();
						EmitCode__down();
							EmitCode__inv(IF_BIP);
							EmitCode__down();
								EmitCode__inv(EQ_BIP);
								EmitCode__down();
									EmitCode__val_symbol(K_value, Y_s);
									EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_X_HL));
								EmitCode__up();
								EmitCode__code();
								EmitCode__down();
									EmitCode__rtrue();
								EmitCode__up();
							EmitCode__up();

							EmitCode__inv(IF_BIP);
							EmitCode__down();
								EmitCode__inv(EQ_BIP);
								EmitCode__down();
									EmitCode__val_symbol(K_value, Y_s);
									EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_Y_HL));
								EmitCode__up();
								EmitCode__code();
								EmitCode__down();
									EmitCode__rtrue();
								EmitCode__up();
							EmitCode__up();

							EmitCode__inv(RETURN_BIP);
							EmitCode__down();
								EmitCode__val_symbol(K_value, Z1_s);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
	}

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, Y_s);
			EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_X_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__rfalse();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, Y_s);
			EmitCode__val_iname(K_value, Hierarchy__find(RLANY_CAN_GET_Y_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__rfalse();
		EmitCode__up();
	EmitCode__up();

	if (K == NULL) EmitCode__rfalse();
	else {
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(KINDDEFAULTVALUE_HL));
			EmitCode__down();
				RTKindIDs__emit_strong_ID_as_val(K);
			EmitCode__up();
		EmitCode__up();
	}

}
#line 803 "inform7/runtime-module/Chapter 5/Relations.w"
;
		EmitCode__up();
	EmitCode__up();

}
#line 516 "inform7/runtime-module/Chapter 5/Relations.w"
;
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(RELS_LOOKUP_ALL_X_HL));
					EmitCode__code();
					EmitCode__down();
						
{
#line 808 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, Y_s);
		EmitCode__val_number(0);
	EmitCode__up();

	int t = 0;
	
{
#line 981 "inform7/runtime-module/Chapter 5/Relations.w"
	kind *K = BinaryPredicates__term_kind(dbp, t);
	#ifdef IF_MODULE
	if ((dbp == R_containment) && (K == NULL)) K = K_object;
	if ((dbp == a_has_b_predicate) && (K == NULL)) K = K_object;
	#endif
	if (Deferrals__has_finite_domain(K)) {
		i6_schema loop_schema;
		if (CompileLoops__schema(&loop_schema, K)) {
			CompileSchemas__from_local_variables_in_void_context(&loop_schema, Z1_lv, Z2_lv);
					EmitCode__inv(IF_BIP);
					EmitCode__down();
						EmitCode__inv(INDIRECT4_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, RTRelations__handler_iname(dbp));
							EmitCode__val_symbol(K_value, rr_s);
							EmitCode__val_iname(K_value, Hierarchy__find(RELS_TEST_HL));
							if (t == 0) {
								EmitCode__val_symbol(K_value, Z1_s);
								EmitCode__val_symbol(K_value, X_s);
							} else {
								EmitCode__val_symbol(K_value, X_s);
								EmitCode__val_symbol(K_value, Z1_s);
							}
						EmitCode__up();
						EmitCode__code();
						EmitCode__down();
							EmitCode__call(Hierarchy__find(LIST_OF_TY_INSERTITEM_HL));
							EmitCode__down();
								EmitCode__val_symbol(K_value, Y_s);
								EmitCode__val_symbol(K_value, Z1_s);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
	}

}
#line 815 "inform7/runtime-module/Chapter 5/Relations.w"
;

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, Y_s);
	EmitCode__up();

}
#line 524 "inform7/runtime-module/Chapter 5/Relations.w"
;
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(RELS_LOOKUP_ALL_Y_HL));
					EmitCode__code();
					EmitCode__down();
						
{
#line 823 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, Y_s);
		EmitCode__val_number(0);
	EmitCode__up();

	int t = 1;
	
{
#line 981 "inform7/runtime-module/Chapter 5/Relations.w"
	kind *K = BinaryPredicates__term_kind(dbp, t);
	#ifdef IF_MODULE
	if ((dbp == R_containment) && (K == NULL)) K = K_object;
	if ((dbp == a_has_b_predicate) && (K == NULL)) K = K_object;
	#endif
	if (Deferrals__has_finite_domain(K)) {
		i6_schema loop_schema;
		if (CompileLoops__schema(&loop_schema, K)) {
			CompileSchemas__from_local_variables_in_void_context(&loop_schema, Z1_lv, Z2_lv);
					EmitCode__inv(IF_BIP);
					EmitCode__down();
						EmitCode__inv(INDIRECT4_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, RTRelations__handler_iname(dbp));
							EmitCode__val_symbol(K_value, rr_s);
							EmitCode__val_iname(K_value, Hierarchy__find(RELS_TEST_HL));
							if (t == 0) {
								EmitCode__val_symbol(K_value, Z1_s);
								EmitCode__val_symbol(K_value, X_s);
							} else {
								EmitCode__val_symbol(K_value, X_s);
								EmitCode__val_symbol(K_value, Z1_s);
							}
						EmitCode__up();
						EmitCode__code();
						EmitCode__down();
							EmitCode__call(Hierarchy__find(LIST_OF_TY_INSERTITEM_HL));
							EmitCode__down();
								EmitCode__val_symbol(K_value, Y_s);
								EmitCode__val_symbol(K_value, Z1_s);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
	}

}
#line 830 "inform7/runtime-module/Chapter 5/Relations.w"
;

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, Y_s);
	EmitCode__up();

}
#line 532 "inform7/runtime-module/Chapter 5/Relations.w"
;
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(RELS_LIST_HL));
					EmitCode__code();
					EmitCode__down();
						
{
#line 838 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, X_s);
		EmitCode__val_number(0);
	EmitCode__up();

	EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, Y_s);
			EmitCode__val_iname(K_value, Hierarchy__find(RLIST_ALL_X_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			int t = 0;
			
{
#line 1020 "inform7/runtime-module/Chapter 5/Relations.w"
	kind *KL = BinaryPredicates__term_kind(dbp, 0);
	kind *KR = BinaryPredicates__term_kind(dbp, 1);
	#ifdef IF_MODULE
	if ((dbp == R_containment) && (KL == NULL)) KL = K_object;
	if ((dbp == R_containment) && (KR == NULL)) KR = K_object;
	if ((dbp == a_has_b_predicate) && (KL == NULL)) KL = K_object;
	if ((dbp == a_has_b_predicate) && (KR == NULL)) KR = K_object;
	#endif
	if ((Deferrals__has_finite_domain(KL)) && (Deferrals__has_finite_domain(KL))) {
		i6_schema loop_schema_L, loop_schema_R;
		if ((CompileLoops__schema(&loop_schema_L, KL)) &&
			(CompileLoops__schema(&loop_schema_R, KR))) {
			CompileSchemas__from_local_variables_in_void_context(&loop_schema_L, Z1_lv, Z2_lv);
					CompileSchemas__from_local_variables_in_void_context(&loop_schema_R, Z3_lv, Z4_lv);

							EmitCode__inv(IF_BIP);
							EmitCode__down();
								EmitCode__inv(INDIRECT4_BIP);
								EmitCode__down();
									EmitCode__val_iname(K_value, RTRelations__handler_iname(dbp));
									EmitCode__val_symbol(K_value, rr_s);
									EmitCode__val_iname(K_value, Hierarchy__find(RELS_TEST_HL));
									EmitCode__val_symbol(K_value, Z1_s);
									EmitCode__val_symbol(K_value, Z3_s);
								EmitCode__up();
								EmitCode__code();
								EmitCode__down();
									EmitCode__call(Hierarchy__find(LIST_OF_TY_INSERTITEM_HL));
									EmitCode__down();
										if (t == 0) {
											EmitCode__val_symbol(K_value, X_s);
											EmitCode__val_symbol(K_value, Z1_s);
											EmitCode__val_false();
											EmitCode__val_number(0);
											EmitCode__val_true();
										} else {
											EmitCode__val_symbol(K_value, X_s);
											EmitCode__val_symbol(K_value, Z3_s);
											EmitCode__val_false();
											EmitCode__val_number(0);
											EmitCode__val_true();
										}
									EmitCode__up();
								EmitCode__up();
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
	}

}
#line 854 "inform7/runtime-module/Chapter 5/Relations.w"
;
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, Y_s);
					EmitCode__val_iname(K_value, Hierarchy__find(RLIST_ALL_Y_HL));
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					t = 1;
					
{
#line 1020 "inform7/runtime-module/Chapter 5/Relations.w"
	kind *KL = BinaryPredicates__term_kind(dbp, 0);
	kind *KR = BinaryPredicates__term_kind(dbp, 1);
	#ifdef IF_MODULE
	if ((dbp == R_containment) && (KL == NULL)) KL = K_object;
	if ((dbp == R_containment) && (KR == NULL)) KR = K_object;
	if ((dbp == a_has_b_predicate) && (KL == NULL)) KL = K_object;
	if ((dbp == a_has_b_predicate) && (KR == NULL)) KR = K_object;
	#endif
	if ((Deferrals__has_finite_domain(KL)) && (Deferrals__has_finite_domain(KL))) {
		i6_schema loop_schema_L, loop_schema_R;
		if ((CompileLoops__schema(&loop_schema_L, KL)) &&
			(CompileLoops__schema(&loop_schema_R, KR))) {
			CompileSchemas__from_local_variables_in_void_context(&loop_schema_L, Z1_lv, Z2_lv);
					CompileSchemas__from_local_variables_in_void_context(&loop_schema_R, Z3_lv, Z4_lv);

							EmitCode__inv(IF_BIP);
							EmitCode__down();
								EmitCode__inv(INDIRECT4_BIP);
								EmitCode__down();
									EmitCode__val_iname(K_value, RTRelations__handler_iname(dbp));
									EmitCode__val_symbol(K_value, rr_s);
									EmitCode__val_iname(K_value, Hierarchy__find(RELS_TEST_HL));
									EmitCode__val_symbol(K_value, Z1_s);
									EmitCode__val_symbol(K_value, Z3_s);
								EmitCode__up();
								EmitCode__code();
								EmitCode__down();
									EmitCode__call(Hierarchy__find(LIST_OF_TY_INSERTITEM_HL));
									EmitCode__down();
										if (t == 0) {
											EmitCode__val_symbol(K_value, X_s);
											EmitCode__val_symbol(K_value, Z1_s);
											EmitCode__val_false();
											EmitCode__val_number(0);
											EmitCode__val_true();
										} else {
											EmitCode__val_symbol(K_value, X_s);
											EmitCode__val_symbol(K_value, Z3_s);
											EmitCode__val_false();
											EmitCode__val_number(0);
											EmitCode__val_true();
										}
									EmitCode__up();
								EmitCode__up();
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
	}

}
#line 868 "inform7/runtime-module/Chapter 5/Relations.w"
;
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, X_s);
	EmitCode__up();

}
#line 540 "inform7/runtime-module/Chapter 5/Relations.w"
;
					EmitCode__up();
				EmitCode__up();
				if (BinaryPredicates__can_be_made_true_at_runtime(bp)) {
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(RELS_ASSERT_TRUE_HL));
						EmitCode__code();
						EmitCode__down();
							
{
#line 649 "inform7/runtime-module/Chapter 5/Relations.w"
	asch = Calculus__Schemas__blank_asch();
	i6s = BinaryPredicateFamilies__get_schema(NOW_ATOM_TRUE_TASK, dbp, &asch);
	if (i6s == NULL) EmitCode__rfalse();
	else {
		CompileSchemas__from_local_variables_in_void_context(i6s, X_lv, Y_lv);
		EmitCode__rtrue();
	}

}
#line 549 "inform7/runtime-module/Chapter 5/Relations.w"
;
						EmitCode__up();
					EmitCode__up();
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(RELS_ASSERT_FALSE_HL));
						EmitCode__code();
						EmitCode__down();
							
{
#line 658 "inform7/runtime-module/Chapter 5/Relations.w"
	asch = Calculus__Schemas__blank_asch();
	i6s = BinaryPredicateFamilies__get_schema(NOW_ATOM_FALSE_TASK, dbp, &asch);
	if (i6s == NULL) EmitCode__rfalse();
	else {
		CompileSchemas__from_local_variables_in_void_context(i6s, X_lv, Y_lv);
		EmitCode__rtrue();
	}

}
#line 557 "inform7/runtime-module/Chapter 5/Relations.w"
;
						EmitCode__up();
					EmitCode__up();
				}
				inter_name *shower = NULL;
				int par = 0;
				switch(ExplicitRelations__get_form_of_relation(dbp)) {
					case Relation_OtoO: shower = Hierarchy__find(RELATION_RSHOWOTOO_HL); break;
					case Relation_OtoV: shower = Hierarchy__find(RELATION_RSHOWOTOO_HL); break;
					case Relation_VtoO: shower = Hierarchy__find(RELATION_SHOWOTOO_HL); break;
					case Relation_Sym_OtoO: shower = Hierarchy__find(RELATION_SHOWOTOO_HL); par = 1; break;
					case Relation_Equiv: shower = Hierarchy__find(RELATION_SHOWEQUIV_HL); break;
					case Relation_VtoV: shower = Hierarchy__find(RELATION_SHOWVTOV_HL); break;
					case Relation_Sym_VtoV: shower = Hierarchy__find(RELATION_SHOWVTOV_HL); par = 1; break;
				}
				if (shower) {
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(RELS_SHOW_HL));
						EmitCode__code();
						EmitCode__down();
							
{
#line 755 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__inv(INDIRECT2V_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, shower);
		EmitCode__val_symbol(K_value, rr_s);
		if (par) EmitCode__val_true(); else EmitCode__val_false();
	EmitCode__up();
	EmitCode__rtrue();

}
#line 578 "inform7/runtime-module/Chapter 5/Relations.w"
;
						EmitCode__up();
					EmitCode__up();
				}
				inter_name *emptier = NULL;
				par = 0;
				switch(ExplicitRelations__get_form_of_relation(dbp)) {
					case Relation_OtoO: emptier = Hierarchy__find(RELATION_EMPTYOTOO_HL); break;
					case Relation_OtoV: emptier = Hierarchy__find(RELATION_EMPTYOTOO_HL); break;
					case Relation_VtoO: emptier = Hierarchy__find(RELATION_EMPTYOTOO_HL); break;
					case Relation_Sym_OtoO: emptier = Hierarchy__find(RELATION_EMPTYOTOO_HL); par = 1; break;
					case Relation_Equiv: emptier = Hierarchy__find(RELATION_EMPTYEQUIV_HL); break;
					case Relation_VtoV: emptier = Hierarchy__find(RELATION_EMPTYVTOV_HL); break;
					case Relation_Sym_VtoV: emptier = Hierarchy__find(RELATION_EMPTYVTOV_HL); par = 1; break;
				}
				if (emptier) {
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(RELS_EMPTY_HL));
						EmitCode__code();
						EmitCode__down();
							
{
#line 764 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__inv(INDIRECT3_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, emptier);
			EmitCode__val_symbol(K_value, rr_s);
			if (par) EmitCode__val_true(); else EmitCode__val_false();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, X_s);
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 599 "inform7/runtime-module/Chapter 5/Relations.w"
;
						EmitCode__up();
					EmitCode__up();
				}
				inter_name *router = NULL;
				int id_flag = TRUE;
				int follow = FALSE;
				switch(ExplicitRelations__get_form_of_relation(dbp)) {
					case Relation_OtoO: router = Hierarchy__find(OTOVRELROUTETO_HL); follow = TRUE; break;
					case Relation_OtoV: router = Hierarchy__find(OTOVRELROUTETO_HL); follow = TRUE; break;
					case Relation_VtoO: router = Hierarchy__find(VTOORELROUTETO_HL); follow = TRUE; break;
					case Relation_VtoV:
					case Relation_Sym_VtoV:
						id_flag = FALSE;
						router = Hierarchy__find(VTOVRELROUTETO_HL);
						break;
				}
				if (router) {
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(RELS_ROUTE_FIND_HL));
						EmitCode__code();
						EmitCode__down();
							
{
#line 704 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__inv(INDIRECT3_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, router);
			
{
#line 716 "inform7/runtime-module/Chapter 5/Relations.w"
	if (id_flag) {
		EmitCode__call(Hierarchy__find(RLNGETF_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, rr_s);
			EmitCode__val_iname(K_value, Hierarchy__find(RR_STORAGE_HL));
		EmitCode__up();
	} else {
		EmitCode__val_symbol(K_value, rr_s);
	}

}
#line 709 "inform7/runtime-module/Chapter 5/Relations.w"
;
			EmitCode__val_symbol(K_value, X_s);
			EmitCode__val_symbol(K_value, Y_s);
		EmitCode__up();
	EmitCode__up();

}
#line 622 "inform7/runtime-module/Chapter 5/Relations.w"
;
						EmitCode__up();
					EmitCode__up();
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(RELS_ROUTE_FIND_COUNT_HL));
						EmitCode__code();
						EmitCode__down();
							
{
#line 727 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
	if (follow) {
		EmitCode__call(Hierarchy__find(RELFOLLOWVECTOR_HL));
		EmitCode__down();
			EmitCode__inv(INDIRECT3_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, router);
				
{
#line 716 "inform7/runtime-module/Chapter 5/Relations.w"
	if (id_flag) {
		EmitCode__call(Hierarchy__find(RLNGETF_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, rr_s);
			EmitCode__val_iname(K_value, Hierarchy__find(RR_STORAGE_HL));
		EmitCode__up();
	} else {
		EmitCode__val_symbol(K_value, rr_s);
	}

}
#line 735 "inform7/runtime-module/Chapter 5/Relations.w"
;
				EmitCode__val_symbol(K_value, X_s);
				EmitCode__val_symbol(K_value, Y_s);
			EmitCode__up();
			EmitCode__val_symbol(K_value, X_s);
			EmitCode__val_symbol(K_value, Y_s);
		EmitCode__up();
	} else {
		EmitCode__inv(INDIRECT4_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, router);
			
{
#line 716 "inform7/runtime-module/Chapter 5/Relations.w"
	if (id_flag) {
		EmitCode__call(Hierarchy__find(RLNGETF_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, rr_s);
			EmitCode__val_iname(K_value, Hierarchy__find(RR_STORAGE_HL));
		EmitCode__up();
	} else {
		EmitCode__val_symbol(K_value, rr_s);
	}

}
#line 746 "inform7/runtime-module/Chapter 5/Relations.w"
;
			EmitCode__val_symbol(K_value, X_s);
			EmitCode__val_symbol(K_value, Y_s);
			EmitCode__val_true();
		EmitCode__up();
	}
	EmitCode__up();

}
#line 630 "inform7/runtime-module/Chapter 5/Relations.w"
;
						EmitCode__up();
					EmitCode__up();
				}
			}
		EmitCode__up();
	EmitCode__up();

	EmitCode__rfalse();
	Functions__end(save);

}
#line 226 "inform7/runtime-module/Chapter 5/Relations.w"
;
	if (bp->right_way_round) {
		if (ExplicitRelations__stored_dynamically(bp)) {
			
{
#line 246 "inform7/runtime-module/Chapter 5/Relations.w"
	packaging_state save = Functions__begin(RTRelations__initialiser_iname(bp));
	inference *i;
	inter_name *rtiname = Hierarchy__find(RELATIONTEST_HL);
	POSITIVE_KNOWLEDGE_LOOP(i, RelationSubjects__from_bp(bp), relation_inf) {
		parse_node *spec0, *spec1;
		RelationInferences__get_term_specs(i, &spec0, &spec1);
		EmitCode__call(rtiname);
		EmitCode__down();
			EmitCode__val_iname(K_value, RTRelations__iname(bp));
			EmitCode__val_iname(K_value, Hierarchy__find(RELS_ASSERT_TRUE_HL));
			CompileValues__to_code_val(spec0);
			CompileValues__to_code_val(spec1);
		EmitCode__up();
	}
	Functions__end(save);

}
#line 229 "inform7/runtime-module/Chapter 5/Relations.w"
;
			
{
#line 263 "inform7/runtime-module/Chapter 5/Relations.w"
	inter_name *iname = Hierarchy__make_iname_in(RELATION_CREATOR_FN_HL, pack);
	packaging_state save = Functions__begin(iname);
	LocalVariables__new_internal_commented_as_symbol(TL_IS_8579, TL_IS_8580);
	LocalVariables__new_internal_commented_as_symbol(TL_IS_8581, TL_IS_8582);

	EmitCode__call(Hierarchy__find(CREATEPV_HL));
	EmitCode__down();
		RTKindIDs__emit_strong_ID_as_val(BinaryPredicates__kind(bp));
		EmitCode__val_iname(K_value, RTRelations__iname(bp));
	EmitCode__up();

	EmitCode__call(Hierarchy__find(RELATION_TY_NAME_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTRelations__iname(bp));
		TEMPORARY_TEXT(A)
		WRITE_TO(A, "%A", &(bp->relation_name));
		EmitCode__val_text(A);
		DISCARD_TEXT(A)
	EmitCode__up();

	switch(ExplicitRelations__get_form_of_relation(bp)) {
		case Relation_OtoO:
			EmitCode__call(Hierarchy__find(RELATION_TY_OTOOADJECTIVE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTRelations__iname(bp));
				EmitCode__val_true();
			EmitCode__up();
			break;
		case Relation_OtoV:
			EmitCode__call(Hierarchy__find(RELATION_TY_OTOVADJECTIVE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTRelations__iname(bp));
				EmitCode__val_true();
			EmitCode__up();
			break;
		case Relation_VtoO:
			EmitCode__call(Hierarchy__find(RELATION_TY_VTOOADJECTIVE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTRelations__iname(bp));
				EmitCode__val_true();
			EmitCode__up();
			break;
		case Relation_Sym_OtoO:
			EmitCode__call(Hierarchy__find(RELATION_TY_OTOOADJECTIVE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTRelations__iname(bp));
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__call(Hierarchy__find(RELATION_TY_SYMMETRICADJECTIVE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTRelations__iname(bp));
				EmitCode__val_true();
			EmitCode__up();
			break;
		case Relation_Equiv:
			EmitCode__call(Hierarchy__find(RELATION_TY_EQUIVALENCEADJECTIVE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTRelations__iname(bp));
				EmitCode__val_true();
			EmitCode__up();
			break;
		case Relation_VtoV: break;
		case Relation_Sym_VtoV:
			EmitCode__call(Hierarchy__find(RELATION_TY_SYMMETRICADJECTIVE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTRelations__iname(bp));
				EmitCode__val_true();
			EmitCode__up();
			break;
	}
	EmitCode__inv(INDIRECT0V_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTRelations__initialiser_iname(bp));
	EmitCode__up();
	Functions__end(save);
	inter_name *md_iname = Hierarchy__make_iname_in(RELATION_CREATOR_MD_HL, pack);
	Emit__iname_constant(md_iname, K_value, iname);

}
#line 230 "inform7/runtime-module/Chapter 5/Relations.w"
;
		} else {
			int f = ExplicitRelations__get_form_of_relation(bp);
			if ((f == Relation_VtoV) || (f == Relation_Sym_VtoV))
				RTRelations__compile_vtov_storage(bp);
		}
		if (bp->relation_family == by_function_bp_family) {
			by_function_bp_data *D = RETRIEVE_POINTER_by_function_bp_data(bp->family_specific);
			RTRelations__compile_function_to_decide(D->bp_by_routine_iname,
				D->condition_defn_text, bp->term_details[0], bp->term_details[1]);
		}
	}
	
{
#line 342 "inform7/runtime-module/Chapter 5/Relations.w"
	packaging_state save = EmitArrays__begin_unchecked(RTRelations__iname(bp));
	if (ExplicitRelations__stored_dynamically(bp)) {
		EmitArrays__numeric_entry((inter_ti) 1);
	} else {
		TheHeap__emit_block_value_header(BinaryPredicates__kind(bp), FALSE, 8);
		EmitArrays__null_entry();
		EmitArrays__null_entry();
		
{
#line 359 "inform7/runtime-module/Chapter 5/Relations.w"
	TEMPORARY_TEXT(NF)
	WRITE_TO(NF, "%A relation", &(bp->relation_name));
	EmitArrays__text_entry(NF);
	DISCARD_TEXT(NF)

}
#line 349 "inform7/runtime-module/Chapter 5/Relations.w"
;
		
{
#line 365 "inform7/runtime-module/Chapter 5/Relations.w"
	binary_predicate *dbp = bp;
	if (bp->right_way_round == FALSE) dbp = bp->reversal;
	inter_name *bm_symb = Hierarchy__make_iname_in(ABILITIES_HL, pack);
	packaging_state save_sum = EmitArrays__begin_sum_constant(bm_symb, K_value);
	if (Hierarchy__find(RELS_TEST_HL) == NULL) internal_error("no RELS symbols yet");
	EmitArrays__iname_entry(Hierarchy__find(RELS_TEST_HL));
	if (RTRelations__minimal(bp) == FALSE) {
		EmitArrays__iname_entry(Hierarchy__find(RELS_LOOKUP_ANY_HL));
		EmitArrays__iname_entry(Hierarchy__find(RELS_LOOKUP_ALL_X_HL));
		EmitArrays__iname_entry(Hierarchy__find(RELS_LOOKUP_ALL_X_HL));
		EmitArrays__iname_entry(Hierarchy__find(RELS_LIST_HL));
	}
	switch(ExplicitRelations__get_form_of_relation(dbp)) {
		case Relation_Implicit:
			if ((RTRelations__minimal(bp) == FALSE) &&
				(BinaryPredicates__can_be_made_true_at_runtime(dbp))) {
				EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_TRUE_HL));
				EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_FALSE_HL));
				EmitArrays__iname_entry(Hierarchy__find(RELS_LOOKUP_ANY_HL));
			}
			break;
		case Relation_OtoO:
			EmitArrays__iname_entry(Hierarchy__find(RELS_X_UNIQUE_HL));
			EmitArrays__iname_entry(Hierarchy__find(RELS_Y_UNIQUE_HL));
			
{
#line 414 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_TRUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_FALSE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_SHOW_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ROUTE_FIND_HL));

}
#line 389 "inform7/runtime-module/Chapter 5/Relations.w"
; break;
		case Relation_OtoV: EmitArrays__iname_entry(Hierarchy__find(RELS_X_UNIQUE_HL));
			
{
#line 414 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_TRUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_FALSE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_SHOW_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ROUTE_FIND_HL));

}
#line 391 "inform7/runtime-module/Chapter 5/Relations.w"
; break;
		case Relation_VtoO: EmitArrays__iname_entry(Hierarchy__find(RELS_Y_UNIQUE_HL));
			
{
#line 414 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_TRUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_FALSE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_SHOW_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ROUTE_FIND_HL));

}
#line 393 "inform7/runtime-module/Chapter 5/Relations.w"
; break;
		case Relation_Sym_OtoO:
			EmitArrays__iname_entry(Hierarchy__find(RELS_SYMMETRIC_HL));
			EmitArrays__iname_entry(Hierarchy__find(RELS_X_UNIQUE_HL));
			EmitArrays__iname_entry(Hierarchy__find(RELS_Y_UNIQUE_HL));
			
{
#line 414 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_TRUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_FALSE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_SHOW_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ROUTE_FIND_HL));

}
#line 398 "inform7/runtime-module/Chapter 5/Relations.w"
; break;
		case Relation_Equiv:
			EmitArrays__iname_entry(Hierarchy__find(RELS_EQUIVALENCE_HL));
			
{
#line 414 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_TRUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_FALSE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_SHOW_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ROUTE_FIND_HL));

}
#line 401 "inform7/runtime-module/Chapter 5/Relations.w"
; break;
		case Relation_VtoV:
			
{
#line 414 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_TRUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_FALSE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_SHOW_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ROUTE_FIND_HL));

}
#line 403 "inform7/runtime-module/Chapter 5/Relations.w"
; break;
		case Relation_Sym_VtoV:
			EmitArrays__iname_entry(Hierarchy__find(RELS_SYMMETRIC_HL));
			
{
#line 414 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_TRUE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ASSERT_FALSE_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_SHOW_HL));
	EmitArrays__iname_entry(Hierarchy__find(RELS_ROUTE_FIND_HL));

}
#line 406 "inform7/runtime-module/Chapter 5/Relations.w"
; break;
		default:
			internal_error("Binary predicate with unknown structural type");
	}
	EmitArrays__end(save_sum); 
	EmitArrays__iname_entry(bm_symb);

}
#line 350 "inform7/runtime-module/Chapter 5/Relations.w"
;
		
{
#line 422 "inform7/runtime-module/Chapter 5/Relations.w"
	binary_predicate *dbp = bp;
	if (bp->right_way_round == FALSE) dbp = bp->reversal;
	if (bp->relation_family == by_function_bp_family) {
		
		by_function_bp_data *D = RETRIEVE_POINTER_by_function_bp_data(dbp->family_specific);
		EmitArrays__iname_entry(D->bp_by_routine_iname);
	} else {
		switch(ExplicitRelations__get_form_of_relation(dbp)) {
			case Relation_Implicit: 
				EmitArrays__numeric_entry(0); 
				break;
			case Relation_OtoO:
			case Relation_OtoV:
			case Relation_VtoO:
			case Relation_Sym_OtoO:
			case Relation_Equiv: 
				EmitArrays__iname_entry(
					RTProperties__iname(ExplicitRelations__get_i6_storage_property(dbp)));
				break;
			case Relation_VtoV:
			case Relation_Sym_VtoV: {
				
				explicit_bp_data *ED = RETRIEVE_POINTER_explicit_bp_data(bp->family_specific);
				if (ED->v2v_bitmap_iname == NULL) internal_error("gaah");
				EmitArrays__iname_entry(ED->v2v_bitmap_iname);
				break;
			}
		}
	}

}
#line 351 "inform7/runtime-module/Chapter 5/Relations.w"
;
		
{
#line 453 "inform7/runtime-module/Chapter 5/Relations.w"
	RTKindIDs__strong_ID_array_entry(BinaryPredicates__kind(bp));

}
#line 352 "inform7/runtime-module/Chapter 5/Relations.w"
;
		
{
#line 464 "inform7/runtime-module/Chapter 5/Relations.w"
	EmitArrays__iname_entry(handler);

}
#line 353 "inform7/runtime-module/Chapter 5/Relations.w"
;
		
{
#line 456 "inform7/runtime-module/Chapter 5/Relations.w"
	TEMPORARY_TEXT(DF)
	if (ExplicitRelations__get_form_of_relation(bp) == Relation_Implicit)
		WRITE_TO(DF, "%S", BinaryPredicates__get_log_name(bp));
	else TranscodeText__from_text(DF, Node__get_text(bp->bp_created_at));
	EmitArrays__text_entry(DF);
	DISCARD_TEXT(DF)

}
#line 354 "inform7/runtime-module/Chapter 5/Relations.w"
;
	}
	EmitArrays__end(save);

}
#line 242 "inform7/runtime-module/Chapter 5/Relations.w"
;
}

#line 1079 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__default_value_of_relation_kind(inter_name *identifier, kind *K) {
	packaging_state save = EmitArrays__begin_unchecked(identifier);
	TheHeap__emit_block_value_header(K, FALSE, 8);
	EmitArrays__null_entry();
	EmitArrays__null_entry();
	TEMPORARY_TEXT(DVT)
	WRITE_TO(DVT, "default value of "); Kinds__Textual__write(DVT, K);
	EmitArrays__text_entry(DVT);
	EmitArrays__iname_entry(Hierarchy__find(TTF_SUM_HL));
	EmitArrays__numeric_entry(0);
	RTKindIDs__strong_ID_array_entry(K);
	EmitArrays__iname_entry(Hierarchy__find(EMPTYRELATIONHANDLER_HL));
	EmitArrays__text_entry(DVT);
	DISCARD_TEXT(DVT)
	EmitArrays__end(save);
}

#line 1112 "inform7/runtime-module/Chapter 5/Relations.w"
int word_compiled = 0, bit_counter = 0, words_compiled;

#line 1114 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__begin_bit_stream(void) {
	word_compiled = 0; bit_counter = 0; words_compiled = 0;
}

#line 1118 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__compile_bit(int b) {
	word_compiled += (b << bit_counter);
	bit_counter++;
	if (bit_counter == 16) {
		EmitArrays__numeric_entry((inter_ti) word_compiled);
		words_compiled++;
		word_compiled = 0; bit_counter = 0;
	}
}

#line 1128 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__end_bit_stream(void) {
	while (bit_counter != 0) RTRelations__compile_bit(0);
}

#line 1137 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__compile_vtov_storage(binary_predicate *bp) {
	int left_count = 0, right_count = 0, words_used = 0, bytes_used = 0;
	RTRelations__allocate_index_storage();
	
{
#line 1178 "inform7/runtime-module/Chapter 5/Relations.w"
	left_count = RTRelations__relation_range(bp, 0);
	right_count = RTRelations__relation_range(bp, 1);

}
#line 1140 "inform7/runtime-module/Chapter 5/Relations.w"
;

	inter_name *v2v_iname = NULL;
	if ((left_count > 0) && (right_count > 0))
		
{
#line 1214 "inform7/runtime-module/Chapter 5/Relations.w"
	package_request *P = RTRelations__package(bp);
	inter_name *iname = Hierarchy__make_iname_in(ROUTE_CACHE_HL, P);
	kind *left_kind = BinaryPredicates__term_kind(bp, 0);
	kind *right_kind = BinaryPredicates__term_kind(bp, 1);
	if ((bp->compilation_data.fast_route_finding) &&
		(Kinds__eq(left_kind, right_kind)) &&
		(Kinds__Behaviour__is_subkind_of_object(left_kind)) &&
		(left_count == right_count)) {
		if (left_count < 256) {
			v2v_iname = iname;
			packaging_state save = EmitArrays__begin_byte_by_extent(iname, K_number);
			EmitArrays__numeric_entry((inter_ti) (2*left_count*left_count));
			EmitArrays__end(save);
			bytes_used += 2*left_count*left_count;
		} else {
			v2v_iname = iname;
			packaging_state save = EmitArrays__begin_word_by_extent(iname, K_number);
			EmitArrays__numeric_entry((inter_ti) (2*left_count*left_count));
			EmitArrays__end(save);
			words_used += 2*left_count*left_count;
		}
	} else {
		v2v_iname = Emit__numeric_constant(iname, 0);
	}

}
#line 1144 "inform7/runtime-module/Chapter 5/Relations.w"
;

	package_request *P = RTRelations__package(bp);
	explicit_bp_data *ED = RETRIEVE_POINTER_explicit_bp_data(bp->family_specific);
	ED->v2v_bitmap_iname = Hierarchy__make_iname_in(BITMAP_HL, P);
	packaging_state save = EmitArrays__begin_word(ED->v2v_bitmap_iname, K_value);
	
{
#line 1184 "inform7/runtime-module/Chapter 5/Relations.w"
	kind *left_kind = BinaryPredicates__term_kind(bp, 0);
	kind *right_kind = BinaryPredicates__term_kind(bp, 1);

	if ((Kinds__Behaviour__is_subkind_of_object(left_kind)) && (left_count > 0)) {
		EmitArrays__iname_entry(InstanceCounting__IK_count_property(left_kind));
	} else EmitArrays__numeric_entry(0);
	if ((Kinds__Behaviour__is_subkind_of_object(right_kind)) && (right_count > 0)) {
		EmitArrays__iname_entry(InstanceCounting__IK_count_property(right_kind));
	} else EmitArrays__numeric_entry(0);

	EmitArrays__numeric_entry((inter_ti) left_count);
	EmitArrays__numeric_entry((inter_ti) right_count);
	EmitArrays__iname_entry(RTKindConstructors__printing_fn_iname(left_kind));
	EmitArrays__iname_entry(RTKindConstructors__printing_fn_iname(right_kind));

	EmitArrays__numeric_entry(1); 
	if ((left_count > 0) && (right_count > 0))
		EmitArrays__iname_entry(v2v_iname);
	else
		EmitArrays__numeric_entry(0);
	words_used += 8;

}
#line 1150 "inform7/runtime-module/Chapter 5/Relations.w"
;

	if ((left_count > 0) && (right_count > 0))
		
{
#line 1268 "inform7/runtime-module/Chapter 5/Relations.w"
	char *row_flags = Memory__malloc(right_count, RELATION_CONSTRUCTION_MREASON);
	if (row_flags) {
		RTRelations__begin_bit_stream();

		inference_subject *infs;
		LOOP_OVER(infs, inference_subject)
			if (RTRelations__infs_in_domain(infs, bp, 0)) {
				int j;
				for (j=0; j<right_count; j++) row_flags[j] = 0;
				
{
#line 1287 "inform7/runtime-module/Chapter 5/Relations.w"
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, RelationSubjects__from_bp(bp), relation_inf) {
		inference_subject *left_infs, *right_infs;
		RelationInferences__get_term_subjects(inf, &left_infs, &right_infs);
		if (infs == left_infs) row_flags[RTRelations__get_relation_index(right_infs, 1)] = 1;
	}

}
#line 1277 "inform7/runtime-module/Chapter 5/Relations.w"
;
				for (j=0; j<right_count; j++) RTRelations__compile_bit(row_flags[j]);
			}

		RTRelations__end_bit_stream();
		words_used += words_compiled;
		Memory__I7_free(row_flags, RELATION_CONSTRUCTION_MREASON, right_count);
	}

}
#line 1153 "inform7/runtime-module/Chapter 5/Relations.w"
;

	EmitArrays__end(save);

	RTRelations__free_index_storage();
}

#line 1246 "inform7/runtime-module/Chapter 5/Relations.w"
int RTRelations__infs_in_domain(inference_subject *infs, binary_predicate *bp, int index) {
	if (KindSubjects__to_kind(infs) != NULL) return FALSE;
	kind *K = BinaryPredicates__term_kind(bp, index);
	if (K == NULL) return FALSE;
	inference_subject *dom_infs = KindSubjects__from_kind(K);
	if (InferenceSubjects__is_strictly_within(infs, dom_infs)) return TRUE;
	return FALSE;
}

#line 1298 "inform7/runtime-module/Chapter 5/Relations.w"
int RTRelations__relation_range(binary_predicate *bp, int index) {
	int t = 0;
	inference_subject *infs;
	LOOP_OVER(infs, inference_subject) {
		if (RTRelations__infs_in_domain(infs, bp, index)) RTRelations__set_relation_index(infs, index, t++);
		else RTRelations__set_relation_index(infs, index, -1);
	}
	return t;
}

#line 1311 "inform7/runtime-module/Chapter 5/Relations.w"
int *relation_indices = NULL;
void RTRelations__allocate_index_storage(void) {
	int nc = NUMBER_CREATED(inference_subject);
	relation_indices = (int *) (Memory__calloc(nc, 2*sizeof(int), OBJECT_COMPILATION_MREASON));
}

#line 1317 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__set_relation_index(inference_subject *infs, int i, int v) {
	if (relation_indices == NULL) internal_error("relation index unallocated");
	relation_indices[2*(infs->allocation_id) + i] = v;
}

#line 1322 "inform7/runtime-module/Chapter 5/Relations.w"
int RTRelations__get_relation_index(inference_subject *infs, int i) {
	if (relation_indices == NULL) internal_error("relation index unallocated");
	return relation_indices[2*(infs->allocation_id) + i];
}

#line 1327 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__free_index_storage(void) {
	if (relation_indices == NULL) internal_error("relation index unallocated");
	int nc = NUMBER_CREATED(inference_subject);
	Memory__I7_array_free(relation_indices, OBJECT_COMPILATION_MREASON, nc, 2*sizeof(int));
	relation_indices = NULL;
}

#line 1397 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__equivalence_relation_make_singleton_partitions(binary_predicate *bp,
	int domain_size) {
	if (ExplicitRelations__get_form_of_relation(bp) != Relation_Equiv)
		internal_error("attempt to make partition for a non-equivalence relation");
	explicit_bp_data *D = RETRIEVE_POINTER_explicit_bp_data(bp->family_specific);
	int *partition_array = Memory__calloc(domain_size, sizeof(int), PARTITION_MREASON);
	for (int i=0; i<domain_size; i++) partition_array[i] = i+1;
	D->equiv_data->equivalence_partition = partition_array;
}

#line 1438 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__equivalence_relation_merge_classes(binary_predicate *bp,
	int domain_size, int ix1, int ix2) {
	if (ExplicitRelations__get_form_of_relation(bp) != Relation_Equiv)
		internal_error("attempt to merge classes for a non-equivalence relation");
	explicit_bp_data *D = RETRIEVE_POINTER_explicit_bp_data(bp->family_specific);
	if (bp->right_way_round == FALSE) bp = bp->reversal;
	int *partition_array = D->equiv_data->equivalence_partition;
	if (partition_array == NULL)
		internal_error("attempt to use null equivalence partition array");
	int little, big; 
	big = partition_array[ix1]; little = partition_array[ix2];
	if (big == little) return;
	if (big < little) { int swap = little; little = big; big = swap; }
	for (int i=0; i<domain_size; i++)
		if (partition_array[i] == big)
			partition_array[i] = little;
}

#line 1462 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__equivalence_relation_add_properties(binary_predicate *bp) {
	kind *k = BinaryPredicates__term_kind(bp, 1);
	if (Kinds__Behaviour__is_object(k)) {
		instance *I;
		LOOP_OVER_INSTANCES(I, k) {
			inference_subject *infs = Instances__as_subject(I);
			
{
#line 1480 "inform7/runtime-module/Chapter 5/Relations.w"
	parse_node *val = Rvalues__from_int(
		RTRelations__equivalence_relation_get_class(bp, infs->allocation_id), EMPTY_WORDING);
	ValueProperties__assert(ExplicitRelations__get_i6_storage_property(bp),
		infs, val, CERTAIN_CE);

}
#line 1468 "inform7/runtime-module/Chapter 5/Relations.w"
;
		}
	} else {
		instance *nc;
		LOOP_OVER_INSTANCES(nc, k) {
			inference_subject *infs = Instances__as_subject(nc);
			
{
#line 1480 "inform7/runtime-module/Chapter 5/Relations.w"
	parse_node *val = Rvalues__from_int(
		RTRelations__equivalence_relation_get_class(bp, infs->allocation_id), EMPTY_WORDING);
	ValueProperties__assert(ExplicitRelations__get_i6_storage_property(bp),
		infs, val, CERTAIN_CE);

}
#line 1474 "inform7/runtime-module/Chapter 5/Relations.w"
;
		}
	}
}

#line 1488 "inform7/runtime-module/Chapter 5/Relations.w"
int RTRelations__equivalence_relation_get_class(binary_predicate *bp, int ix) {
	if (ExplicitRelations__get_form_of_relation(bp) != Relation_Equiv)
		internal_error("attempt to merge classes for a non-equivalence relation");
	if (bp->right_way_round == FALSE) bp = bp->reversal;
	explicit_bp_data *D = RETRIEVE_POINTER_explicit_bp_data(bp->family_specific);
	int *partition_array = D->equiv_data->equivalence_partition;;
	if (partition_array == NULL)
		internal_error("attempt to use null equivalence partition array");
	return partition_array[ix];
}

#line 1524 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__guard_compilation_agent(compilation_subtask *t) {
	relation_guard *rg = RETRIEVE_POINTER_relation_guard(t->data);
	
{
#line 1534 "inform7/runtime-module/Chapter 5/Relations.w"
	if (rg->guard_f0_iname) {
		packaging_state save = Functions__begin(rg->guard_f0_iname);
		local_variable *X_lv =
			LocalVariables__new_internal_commented(TL_IS_8599, TL_IS_8600);
		inter_symbol *X_s = LocalVariables__declare(X_lv);
		if (rg->f0) {
			if (rg->check_R) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(OFCLASS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, X_s);
						EmitCode__val_iname(K_value, RTKindDeclarations__iname(rg->check_R));
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
			}
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
			CompileSchemas__from_local_variables_in_val_context(rg->f0, X_lv, X_lv);
			EmitCode__up();
			if (rg->check_R) {
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_nothing();
				EmitCode__up();
			}
		} else {
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_nothing();
			EmitCode__up();
		}
		Functions__end(save);
	}

}
#line 1526 "inform7/runtime-module/Chapter 5/Relations.w"
;
	
{
#line 1573 "inform7/runtime-module/Chapter 5/Relations.w"
	if (rg->guard_f1_iname) {
		packaging_state save = Functions__begin(rg->guard_f1_iname);
		local_variable *X_lv =
			LocalVariables__new_internal_commented(TL_IS_8601, TL_IS_8602);
		inter_symbol *X_s = LocalVariables__declare(X_lv);
		if (rg->f1) {
			if (rg->check_L) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(OFCLASS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, X_s);
						EmitCode__val_iname(K_value, RTKindDeclarations__iname(rg->check_L));
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
			}
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
			CompileSchemas__from_local_variables_in_val_context(rg->f1, X_lv, X_lv);
			EmitCode__up();
			if (rg->check_L) {
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_nothing();
				EmitCode__up();
			}
		} else {
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_nothing();
			EmitCode__up();
		}
		Functions__end(save);
	}

}
#line 1527 "inform7/runtime-module/Chapter 5/Relations.w"
;
	
{
#line 1612 "inform7/runtime-module/Chapter 5/Relations.w"
	if (rg->guard_test_iname) {
		packaging_state save = Functions__begin(rg->guard_test_iname);
		local_variable *L_lv = LocalVariables__new_internal_commented(TL_IS_8603, TL_IS_8604);
		local_variable *R_lv = LocalVariables__new_internal_commented(TL_IS_8605, TL_IS_8606);
		inter_symbol *L_s = LocalVariables__declare(L_lv);
		inter_symbol *R_s = LocalVariables__declare(R_lv);
		if (rg->inner_test) {
			EmitCode__inv(IF_BIP);
			EmitCode__down();

				int downs = 0;
				if (rg->check_L) {
					EmitCode__inv(AND_BIP);
					EmitCode__down();
						EmitCode__inv(OFCLASS_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, L_s);
							EmitCode__val_iname(K_value, RTKindDeclarations__iname(rg->check_L));
						EmitCode__up();
					downs++;
				}
				if (rg->check_R) {
					EmitCode__inv(AND_BIP);
					EmitCode__down();
						EmitCode__inv(OFCLASS_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, R_s);
							EmitCode__val_iname(K_value, RTKindDeclarations__iname(rg->check_R));
						EmitCode__up();
					downs++;
				}
				CompileSchemas__from_local_variables_in_val_context(rg->inner_test, L_lv, R_lv);
				for (int i=0; i<downs; i++) EmitCode__up();

				EmitCode__code();
				EmitCode__down();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();

		}
		EmitCode__rfalse();
		Functions__end(save);
	}

}
#line 1528 "inform7/runtime-module/Chapter 5/Relations.w"
;
	
{
#line 1658 "inform7/runtime-module/Chapter 5/Relations.w"
	if (rg->guard_make_true_iname) {
		packaging_state save = Functions__begin(rg->guard_make_true_iname);
		local_variable *L_lv = LocalVariables__new_internal_commented(TL_IS_8607, TL_IS_8608);
		local_variable *R_lv = LocalVariables__new_internal_commented(TL_IS_8609, TL_IS_8610);
		inter_symbol *L_s = LocalVariables__declare(L_lv);
		inter_symbol *R_s = LocalVariables__declare(R_lv);
		if (rg->inner_make_true) {
			int downs = 1;
			if ((rg->check_L == NULL) && (rg->check_R == NULL)) downs = 0;

			if (downs > 0) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();

				if ((rg->check_L) && (rg->check_R)) {
					EmitCode__inv(AND_BIP);
					EmitCode__down();
					downs = 2;
				}

				if (rg->check_L) {
					EmitCode__inv(OFCLASS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, L_s);
						EmitCode__val_iname(K_value, RTKindDeclarations__iname(rg->check_L));
					EmitCode__up();
				}
				if (rg->check_R) {
					EmitCode__inv(OFCLASS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, R_s);
						EmitCode__val_iname(K_value, RTKindDeclarations__iname(rg->check_R));
					EmitCode__up();
				}
				for (int i=0; i<downs-1; i++) EmitCode__up();
				EmitCode__code();
				EmitCode__down();
			}

			CompileSchemas__from_local_variables_in_void_context(rg->inner_make_true, L_lv, R_lv);
			EmitCode__rtrue();

			if (downs > 0) { EmitCode__up(); EmitCode__up(); }

			EmitCode__call(Hierarchy__find(ISSUECHANGEDRELATIONOUTSIDEDOMAIN_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, L_s);
				EmitCode__val_symbol(K_value, R_s);
				EmitCode__val_iname(K_value, RTRelations__iname(rg->guarding));
			EmitCode__up();
		}
		Functions__end(save);
	}

}
#line 1529 "inform7/runtime-module/Chapter 5/Relations.w"
;
	
{
#line 1713 "inform7/runtime-module/Chapter 5/Relations.w"
	if (rg->guard_make_false_iname) {
		packaging_state save = Functions__begin(rg->guard_make_false_iname);
		local_variable *L_lv = LocalVariables__new_internal_commented(TL_IS_8611, TL_IS_8612);
		local_variable *R_lv = LocalVariables__new_internal_commented(TL_IS_8613, TL_IS_8614);
		inter_symbol *L_s = LocalVariables__declare(L_lv);
		inter_symbol *R_s = LocalVariables__declare(R_lv);
		if (rg->inner_make_false) {
			int downs = 1;
			if ((rg->check_L == NULL) && (rg->check_R == NULL)) downs = 0;

			if (downs > 0) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();

				if ((rg->check_L) && (rg->check_R)) {
					EmitCode__inv(AND_BIP);
					EmitCode__down();
					downs = 2;
				}

				if (rg->check_L) {
					EmitCode__inv(OFCLASS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, L_s);
						EmitCode__val_iname(K_value, RTKindDeclarations__iname(rg->check_L));
					EmitCode__up();
				}
				if (rg->check_R) {
					EmitCode__inv(OFCLASS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, R_s);
						EmitCode__val_iname(K_value, RTKindDeclarations__iname(rg->check_R));
					EmitCode__up();
				}
				for (int i=0; i<downs-1; i++) EmitCode__up();
				EmitCode__code();
				EmitCode__down();
			}

			CompileSchemas__from_local_variables_in_void_context(rg->inner_make_false, L_lv, R_lv);
			EmitCode__rtrue();

			if (downs > 0) { EmitCode__up(); EmitCode__up(); }

			EmitCode__call(Hierarchy__find(ISSUECHANGEDRELATIONOUTSIDEDOMAIN_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, L_s);
				EmitCode__val_symbol(K_value, R_s);
				EmitCode__val_iname(K_value, RTRelations__iname(rg->guarding));
			EmitCode__up();
		}
		Functions__end(save);
	}

}
#line 1530 "inform7/runtime-module/Chapter 5/Relations.w"
;
}

#line 1778 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__compile_function_to_decide(inter_name *rname,
	wording W, bp_term_details par1, bp_term_details par2) {

	packaging_state save = Functions__begin(rname);

	stack_frame *phsf = Frames__current_stack_frame();
	RTRelations__add_term_as_call_parameter(phsf, par1);
	RTRelations__add_term_as_call_parameter(phsf, par2);

	Frames__enable_its(phsf);

	parse_node *spec = NULL;
	if (Preform__parse_nt_against_word_range(s_condition_NTM, W, NULL, NULL)) spec = most_recent_result_p;
	if ((spec == NULL) || (Dash__validate_conditional_clause(spec) == FALSE)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadRelationCondition),
			"the condition defining this relation makes no sense to me",
			"although the definition was properly formed - it is only the part after "
			"'when' which I can't follow.");
	} else {
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			CompileValues__to_code_val(spec);
		EmitCode__up();
	}

	Functions__end(save);
}

#line 1812 "inform7/runtime-module/Chapter 5/Relations.w"
void RTRelations__add_term_as_call_parameter(stack_frame *phsf,
	bp_term_details bptd) {
	kind *K = BPTerms__kind(&bptd);
	kind *PK = K;
	if ((PK == NULL) || (Kinds__Behaviour__is_subkind_of_object(PK))) PK = K_object;
	local_variable *lv = LocalVariables__new_call_parameter(phsf, bptd.called_name, PK);
	inter_symbol *lv_s = LocalVariables__declare(lv);
	if (Kinds__Behaviour__is_subkind_of_object(K)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NOT_BIP);
			EmitCode__down();
				EmitCode__inv(OFCLASS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, lv_s);
					EmitCode__val_iname(K_value, RTKindDeclarations__iname(K));
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__rfalse();
			EmitCode__up();
		EmitCode__up();
	}
}

#line 17 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
literal_pattern_compilation_data RTLiteralPatterns__new_compilation_data(literal_pattern *lp) {
	literal_pattern_compilation_data lpcd;
	lpcd.lp_package = NULL;
	lpcd.print_fn_iname = NULL;
	lpcd.parse_fn_iname = NULL;
	lpcd.parse_fn_required = FALSE;
	lpcd.where_created = current_sentence;
	return lpcd;
}

#line 32 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
package_request *RTLiteralPatterns__package(literal_pattern *lp) {
	if (lp == NULL) internal_error("null lp");
	if (lp->compilation_data.lp_package == NULL)
		lp->compilation_data.lp_package =
			Hierarchy__local_package_to(LITERAL_PATTERNS_HAP, lp->compilation_data.where_created);
	return lp->compilation_data.lp_package;
}

#line 40 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
inter_name *RTLiteralPatterns__print_fn_iname(literal_pattern *lp) {
	if (lp->compilation_data.print_fn_iname == NULL)
		lp->compilation_data.print_fn_iname =
			Hierarchy__make_iname_in(LP_PRINT_FN_HL,
				RTLiteralPatterns__package(lp));
	return lp->compilation_data.print_fn_iname;
}

#line 48 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
inter_name *RTLiteralPatterns__parse_fn_iname(literal_pattern *lp, int require) {
	if (lp->compilation_data.parse_fn_iname == NULL)
		lp->compilation_data.parse_fn_iname =
			Hierarchy__make_iname_in(LP_PARSE_FN_HL,
				RTLiteralPatterns__package(lp));
	if ((require) && (lp->compilation_data.parse_fn_required == FALSE)) {
		lp->compilation_data.parse_fn_required = TRUE;
		text_stream *desc = Str__new();
		WRITE_TO(desc, "literal pattern '%W' parser", lp->prototype_text);
		Sequence__queue(&RTLiteralPatterns__parser_compilation_agent,
			STORE_POINTER_literal_pattern(lp), desc);
	}
	return lp->compilation_data.parse_fn_iname;
}

#line 66 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
int literal_pattern_parsing_enabled = FALSE;
void RTLiteralPatterns__enable_parsing(void) {
	literal_pattern_parsing_enabled = TRUE;
}

#line 74 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
void RTLiteralPatterns__compile(void) {
	literal_pattern *lp;
	LOOP_OVER(lp, literal_pattern) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "literal pattern '%W'", lp->prototype_text);
		Sequence__queue(&RTLiteralPatterns__compilation_agent,
			STORE_POINTER_literal_pattern(lp), desc);
	}
}

#line 84 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
void RTLiteralPatterns__compilation_agent(compilation_subtask *t) {
	literal_pattern *lp = RETRIEVE_POINTER_literal_pattern(t->data);
	
{
#line 90 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	inter_name *iname = RTLiteralPatterns__print_fn_iname(lp);
	packaging_state save = Functions__begin(iname);
	inter_symbol *value_s = LocalVariables__new_other_as_symbol(TL_IS_8615);
	inter_symbol *rem_s = LocalVariables__new_internal_as_symbol(TL_IS_8616);
	inter_symbol *S_s = LocalVariables__new_internal_as_symbol(TL_IS_8617);

	
{
#line 101 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	RTLiteralPatterns__comment_use_of_lp(lp);
	int ec=0, oc=0;
	for (int tc=0; tc<lp->no_lp_tokens; tc++) {
		if (lp->lp_elements[ec].preamble_optional)
			
{
#line 301 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (oc == ec) {
		literal_pattern_element *lpe = &(lp->lp_elements[ec]);
		if (ec == 0) {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					
{
#line 263 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_offset != 0) {
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
	}
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}
	if (lpe->element_offset != 0) {
		EmitCode__val_number((inter_ti) (lpe->element_offset));
		EmitCode__up();
	}

}
#line 308 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();
		} else {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					
{
#line 263 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_offset != 0) {
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
	}
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}
	if (lpe->element_offset != 0) {
		EmitCode__val_number((inter_ti) (lpe->element_offset));
		EmitCode__up();
	}

}
#line 321 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();
		}
		oc = ec + 1;
	}

}
#line 105 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
		if ((tc>0) && (lp->lp_tokens[tc].new_word_at)) {
			EmitCode__inv(PRINT_BIP);
			EmitCode__down();
				EmitCode__val_text(TL_IS_8618);
			EmitCode__up();
		}
		switch (lp->lp_tokens[tc].lpt_type) {
			case WORD_LPT: 
{
#line 121 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	TEMPORARY_TEXT(T)
	TranscodeText__from_wide_string(T, Lexer__word_raw_text(lp->lp_tokens[tc].token_wn), CT_RAW);
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(T);
	EmitCode__up();
	DISCARD_TEXT(T)

}
#line 113 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
			case CHARACTER_LPT: 
{
#line 130 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	TEMPORARY_TEXT(T)
	TEMPORARY_TEXT(tiny_string)
	PUT_TO(tiny_string, lp->lp_tokens[tc].token_char);
	TranscodeText__from_stream(T, tiny_string, CT_RAW);
	DISCARD_TEXT(tiny_string)
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(T);
	EmitCode__up();
	DISCARD_TEXT(T)

}
#line 114 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
			case ELEMENT_LPT: 
{
#line 142 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	literal_pattern_element *lpe = &(lp->lp_elements[ec]);
	if (lpe->element_optional)
		
{
#line 301 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (oc == ec) {
		literal_pattern_element *lpe = &(lp->lp_elements[ec]);
		if (ec == 0) {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					
{
#line 263 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_offset != 0) {
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
	}
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}
	if (lpe->element_offset != 0) {
		EmitCode__val_number((inter_ti) (lpe->element_offset));
		EmitCode__up();
	}

}
#line 308 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();
		} else {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					
{
#line 263 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_offset != 0) {
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
	}
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}
	if (lpe->element_offset != 0) {
		EmitCode__val_number((inter_ti) (lpe->element_offset));
		EmitCode__up();
	}

}
#line 321 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();
		}
		oc = ec + 1;
	}

}
#line 144 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
	oc = ec + 1;
	if ((lp->no_lp_elements == 1) && (lpe->element_range == -1) &&
		(Str__len(lpe->digits_text) == 0) && (lpe->values == NULL)) {
		Kinds__Scalings__compile_print_in_quanta(lp->scaling, value_s, rem_s, S_s);
	} else {
		if ((ec == 0) && (lp->number_signed)) {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(AND_BIP);
				EmitCode__down();
					EmitCode__inv(LT_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, value_s);
						EmitCode__val_number(0);
					EmitCode__up();
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						
{
#line 263 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_offset != 0) {
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
	}
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}
	if (lpe->element_offset != 0) {
		EmitCode__val_number((inter_ti) (lpe->element_offset));
		EmitCode__up();
	}

}
#line 162 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
						EmitCode__val_number(0);
					EmitCode__up();
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8619);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
		
{
#line 228 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->print_with_leading_zeros) {
		int max_printable = lpe->element_range + lpe->element_offset;
		if (lpe->max_digits < 1000000) {
			int b = 1;
			for (int d = 1; d <= lpe->max_digits; d++)
				b = b * lpe->number_base;
			max_printable = b - 1;
		}
		int pow = 1;
		while (max_printable > pow)
			pow = pow * lpe->number_base;
		for (; pow>1; pow = pow/lpe->number_base)
			if (max_printable > pow) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(LT_BIP);
					EmitCode__down();
						
{
#line 263 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_offset != 0) {
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
	}
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}
	if (lpe->element_offset != 0) {
		EmitCode__val_number((inter_ti) (lpe->element_offset));
		EmitCode__up();
	}

}
#line 245 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
						EmitCode__val_number((inter_ti) (pow));
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(PRINTCHAR_BIP);
						EmitCode__down();
							if (Str__len(lpe->digits_text) > 0)
								EmitCode__val_number((inter_ti) Str__get_at(lpe->digits_text, 0));
							else
								EmitCode__val_number((inter_ti) '0');
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			}
	}

}
#line 175 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
		
{
#line 203 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->values) {
		EmitCode__call(RTLiteralPatterns__values_iname(lpe->values->source));
		EmitCode__down();
			
{
#line 286 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}

}
#line 206 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
		EmitCode__up();
	} else {
		if ((lpe->number_base == 10) && (Str__len(lpe->digits_text) == 0)) {
			EmitCode__inv(PRINTNUMBER_BIP);
			EmitCode__down();
				
{
#line 263 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_offset != 0) {
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
	}
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}
	if (lpe->element_offset != 0) {
		EmitCode__val_number((inter_ti) (lpe->element_offset));
		EmitCode__up();
	}

}
#line 212 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
			EmitCode__up();
		} else {
			EmitCode__call(Hierarchy__find(PRINTINBASE_HL));
			EmitCode__down();
				
{
#line 263 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	if (lpe->element_offset != 0) {
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
	}
	if (lpe->element_range >= 0) {
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
	}
	EmitCode__inv(DIVIDE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__val_number((inter_ti) (lpe->element_multiplier));
	EmitCode__up();
	if (lpe->element_range >= 0) {
		EmitCode__val_number((inter_ti) (lpe->element_range));
		EmitCode__up();
	}
	if (lpe->element_offset != 0) {
		EmitCode__val_number((inter_ti) (lpe->element_offset));
		EmitCode__up();
	}

}
#line 217 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
				EmitCode__val_number((inter_ti) (lpe->number_base));
				EmitCode__val_number(0);
				if (Str__len(lpe->digits_text) > 0)
					EmitCode__val_iname(K_value,
						RTLiteralPatterns__digits_iname(lpe->digits_text));
			EmitCode__up();
		}
	}

}
#line 176 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
		if ((ec == 0) && (lp->number_signed)) {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(LT_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, value_s);
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, value_s);
						EmitCode__inv(MINUS_BIP);
						EmitCode__down();
							EmitCode__val_number(0);
							EmitCode__val_symbol(K_value, value_s);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		}
	}
	ec++;

}
#line 115 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
			default: internal_error("unknown literal pattern token type");
		}
	}

}
#line 96 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
	EmitCode__rtrue();
	Functions__end(save);

}
#line 86 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
}

#line 341 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
void RTLiteralPatterns__parser_compilation_agent(compilation_subtask *t) {
	literal_pattern *lp = RETRIEVE_POINTER_literal_pattern(t->data);
	if (literal_pattern_parsing_enabled) 
{
#line 347 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	inter_name *iname = RTLiteralPatterns__parse_fn_iname(lp, FALSE);
	packaging_state save = Functions__begin(iname);
	gpr_kit gprk = GPRs__new_kit();
	GPRs__add_original_var(&gprk);
	GPRs__add_standard_vars(&gprk);
	GPRs__add_LP_vars(&gprk);
	inter_symbol *succeeded_label = EmitCode__reserve_label(TL_IS_8620);
	inter_symbol *failed_label = EmitCode__reserve_label(TL_IS_8621);
	
{
#line 364 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	int tc, ec;
	RTLiteralPatterns__comment_use_of_lp(lp);

	unsigned int bufferbip;
	if (TargetVMs__is_16_bit(Task__vm()))
		bufferbip = LOOKUPBYTE_BIP;
	else
		bufferbip = LOOKUP_BIP;

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.wpos_s);
		EmitCode__val_number(0);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.mid_word_s);
		EmitCode__val_false();
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.matched_number_s);
		EmitCode__val_number(0);
	EmitCode__up();

	for (tc=0, ec=0; tc<lp->no_lp_tokens; tc++) {
		int lookahead = -1;
		if ((tc+1<lp->no_lp_tokens) && (lp->lp_tokens[tc+1].lpt_type == CHARACTER_LPT))
			lookahead = (int) (lp->lp_tokens[tc+1].token_char);
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_false();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, gprk.cur_word_s);
					EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
				EmitCode__up();
				EmitCode__inv(POSTDECREMENT_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
				inter_symbol *to_label = NULL;
				if ((lp->lp_elements[ec].preamble_optional) &&
					(lp->lp_tokens[tc].lpt_type == ELEMENT_LPT))
					to_label = failed_label;
				else if (LiteralPatterns__at_optional_break_point(lp, ec, tc))
					to_label = succeeded_label;
				else
					to_label = failed_label;
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.cur_word_s);
						EmitCode__val_number((inter_ti) -1);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(JUMP_BIP);
						EmitCode__down();
							EmitCode__lab(to_label);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		switch (lp->lp_tokens[tc].lpt_type) {
			case WORD_LPT: 
{
#line 536 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, gprk.mid_word_s);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NE_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.cur_word_s);
			TEMPORARY_TEXT(N)
			WRITE_TO(N, "%N", lp->lp_tokens[tc].token_wn);
			EmitCode__val_dword(N);
			DISCARD_TEXT(N)
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();

}
#line 438 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
			case CHARACTER_LPT: 
{
#line 573 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	
{
#line 1490 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.mid_word_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_addr_s);
				EmitCode__call(Hierarchy__find(WORDADDRESS_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_len_s);
				EmitCode__call(Hierarchy__find(WORDLENGTH_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 573 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
	inchar32_t lower_form = Characters__tolower(lp->lp_tokens[tc].token_char);
	inchar32_t upper_form = Characters__toupper(lp->lp_tokens[tc].token_char);

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		if (upper_form != lower_form) { EmitCode__inv(AND_BIP); EmitCode__down(); }
		EmitCode__inv(NE_BIP);
		EmitCode__down();
			EmitCode__inv(bufferbip);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.cur_addr_s);
				EmitCode__inv(POSTINCREMENT_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, gprk.wpos_s);
				EmitCode__up();
			EmitCode__up();
			EmitCode__val_number((inter_ti) lower_form);
		EmitCode__up();
		if (upper_form != lower_form) {
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__inv(bufferbip);
				EmitCode__down();
					EmitCode__val_symbol(K_value, gprk.cur_addr_s);
					EmitCode__inv(MINUS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.wpos_s);
						EmitCode__val_number(1);
					EmitCode__up();
				EmitCode__up();
				EmitCode__val_number((inter_ti) upper_form);
			EmitCode__up();
		}
		if (upper_form != lower_form) { EmitCode__up(); }
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1529 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.wpos_s);
			EmitCode__val_symbol(K_value, gprk.cur_len_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_false();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 617 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;

}
#line 439 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
			case ELEMENT_LPT: 
{
#line 620 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	
{
#line 1490 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.mid_word_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_addr_s);
				EmitCode__call(Hierarchy__find(WORDADDRESS_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_len_s);
				EmitCode__call(Hierarchy__find(WORDLENGTH_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 620 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
	literal_pattern_element *lpe = &(lp->lp_elements[ec++]);
	if (ec == 1) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, gprk.sgn_s);
			EmitCode__val_number(1);
		EmitCode__up();
	}
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__inv(bufferbip);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.cur_addr_s);
				EmitCode__val_symbol(K_value, gprk.wpos_s);
			EmitCode__up();
			EmitCode__val_number((inter_ti) '-');
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
		if ((lp->number_signed) && (ec == 1)) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.sgn_s);
				EmitCode__val_number((inter_ti) -1);
			EmitCode__up();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
			EmitCode__up();
		} else {
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		}
		EmitCode__up();
	EmitCode__up();

	if (Kinds__FloatingPoint__uses_floating_point(lp->kind_specified))
		
{
#line 668 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.f_s);
		EmitCode__val_false();
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.x_s);
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.cur_addr_s);
			EmitCode__val_symbol(K_value, gprk.wpos_s);
		EmitCode__up();
	EmitCode__up();
	
{
#line 1045 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__inv(LT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.wpos_s);
				EmitCode__val_symbol(K_value, gprk.cur_len_s);
			EmitCode__up();
			EmitCode__inv(GE_BIP);
			EmitCode__down();
				EmitCode__call(RTLiteralPatterns__digit_value_function_iname(lpe));
				EmitCode__down();
					EmitCode__inv(bufferbip);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.cur_addr_s);
						EmitCode__val_symbol(K_value, gprk.wpos_s);
					EmitCode__up();
				EmitCode__up();
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.f_s);
			EmitCode__up();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 682 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.f_s);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.wpos_s);
			EmitCode__val_symbol(K_value, gprk.cur_len_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_word_s);
				EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__val_number(2);
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, gprk.cur_word_s);
					EmitCode__val_iname(K_value, Hierarchy__find(THEN1__WD_HL));
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
						EmitCode__inv(PLUS_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
							EmitCode__val_number(2);
						EmitCode__up();
					EmitCode__up();
					EmitCode__inv(POSTINCREMENT_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.f_s);
					EmitCode__up();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.mid_word_s);
						EmitCode__val_false();
					EmitCode__up();
					EmitCode__inv(POSTINCREMENT_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.wpos_s);
					EmitCode__up();
					
{
#line 1490 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.mid_word_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_addr_s);
				EmitCode__call(Hierarchy__find(WORDADDRESS_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_len_s);
				EmitCode__call(Hierarchy__find(WORDLENGTH_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 757 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
					
{
#line 1045 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__inv(LT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.wpos_s);
				EmitCode__val_symbol(K_value, gprk.cur_len_s);
			EmitCode__up();
			EmitCode__inv(GE_BIP);
			EmitCode__down();
				EmitCode__call(RTLiteralPatterns__digit_value_function_iname(lpe));
				EmitCode__down();
					EmitCode__inv(bufferbip);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.cur_addr_s);
						EmitCode__val_symbol(K_value, gprk.wpos_s);
					EmitCode__up();
				EmitCode__up();
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.f_s);
			EmitCode__up();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 758 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.tot_s);
		EmitCode__val_number(0);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.wpos_s);
			EmitCode__val_symbol(K_value, gprk.cur_len_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.tot_s);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_word_s);
				EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_false();
			EmitCode__up();
			
{
#line 1490 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.mid_word_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_addr_s);
				EmitCode__call(Hierarchy__find(WORDADDRESS_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_len_s);
				EmitCode__call(Hierarchy__find(WORDLENGTH_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 793 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__inv(LT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.wpos_s);
				EmitCode__val_symbol(K_value, gprk.cur_len_s);
			EmitCode__up();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__inv(bufferbip);
				EmitCode__down();
					EmitCode__val_symbol(K_value, gprk.cur_addr_s);
					EmitCode__val_symbol(K_value, gprk.wpos_s);
				EmitCode__up();
				EmitCode__val_number((inter_ti) 'x');
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.f_s);
				EmitCode__inv(PLUS_BIP);
				EmitCode__down();
					EmitCode__inv(PLUS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.f_s);
						EmitCode__val_symbol(K_value, gprk.tot_s);
					EmitCode__up();
					EmitCode__val_number(1);
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
			EmitCode__up();

			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, gprk.wpos_s);
					EmitCode__val_symbol(K_value, gprk.cur_len_s);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(POSTINCREMENT_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.f_s);
					EmitCode__up();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.cur_word_s);
						EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
					EmitCode__up();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.mid_word_s);
						EmitCode__val_false();
					EmitCode__up();
					
{
#line 1490 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.mid_word_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_addr_s);
				EmitCode__call(Hierarchy__find(WORDADDRESS_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_len_s);
				EmitCode__call(Hierarchy__find(WORDLENGTH_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 859 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
				EmitCode__up();
			EmitCode__up();

			EmitCode__inv(IFELSE_BIP);
			EmitCode__down();
				EmitCode__inv(AND_BIP);
				EmitCode__down();
					EmitCode__inv(LT_BIP);
					EmitCode__down();
						EmitCode__inv(PLUS_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, gprk.wpos_s);
							EmitCode__val_number(3);
						EmitCode__up();
						EmitCode__val_symbol(K_value, gprk.cur_len_s);
					EmitCode__up();
					EmitCode__inv(AND_BIP);
					EmitCode__down();
						EmitCode__inv(EQ_BIP);
						EmitCode__down();
							EmitCode__inv(bufferbip);
							EmitCode__down();
								EmitCode__val_symbol(K_value, gprk.cur_addr_s);
								EmitCode__val_symbol(K_value, gprk.wpos_s);
							EmitCode__up();
							EmitCode__val_number((inter_ti) '1');
						EmitCode__up();
						EmitCode__inv(AND_BIP);
						EmitCode__down();
							EmitCode__inv(EQ_BIP);
							EmitCode__down();
								EmitCode__inv(bufferbip);
								EmitCode__down();
									EmitCode__val_symbol(K_value, gprk.cur_addr_s);
									EmitCode__inv(PLUS_BIP);
									EmitCode__down();
										EmitCode__val_symbol(K_value, gprk.wpos_s);
										EmitCode__val_number(1);
									EmitCode__up();
								EmitCode__up();
								EmitCode__val_number((inter_ti) '0');
							EmitCode__up();
							EmitCode__inv(EQ_BIP);
							EmitCode__down();
								EmitCode__inv(bufferbip);
								EmitCode__down();
									EmitCode__val_symbol(K_value, gprk.cur_addr_s);
									EmitCode__inv(PLUS_BIP);
									EmitCode__down();
										EmitCode__val_symbol(K_value, gprk.wpos_s);
										EmitCode__val_number(2);
									EmitCode__up();
								EmitCode__up();
								EmitCode__val_number((inter_ti) '^');
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.f_s);
						EmitCode__inv(PLUS_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, gprk.f_s);
							EmitCode__val_number(3);
						EmitCode__up();
					EmitCode__up();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.wpos_s);
						EmitCode__inv(PLUS_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, gprk.wpos_s);
							EmitCode__val_number(3);
						EmitCode__up();
					EmitCode__up();
					EmitCode__inv(IF_BIP);
					EmitCode__down();
						EmitCode__inv(AND_BIP);
						EmitCode__down();
							EmitCode__inv(LT_BIP);
							EmitCode__down();
								EmitCode__val_symbol(K_value, gprk.wpos_s);
								EmitCode__val_symbol(K_value, gprk.cur_len_s);
							EmitCode__up();
							EmitCode__inv(OR_BIP);
							EmitCode__down();
								EmitCode__inv(EQ_BIP);
								EmitCode__down();
									EmitCode__inv(bufferbip);
									EmitCode__down();
										EmitCode__val_symbol(K_value, gprk.cur_addr_s);
										EmitCode__val_symbol(K_value, gprk.wpos_s);
									EmitCode__up();
									EmitCode__val_number((inter_ti) '+');
								EmitCode__up();
								EmitCode__inv(EQ_BIP);
								EmitCode__down();
									EmitCode__inv(bufferbip);
									EmitCode__down();
										EmitCode__val_symbol(K_value, gprk.cur_addr_s);
										EmitCode__val_symbol(K_value, gprk.wpos_s);
									EmitCode__up();
									EmitCode__val_number((inter_ti) '-');
								EmitCode__up();
							EmitCode__up();
						EmitCode__up();
						EmitCode__code();
						EmitCode__down();
							EmitCode__inv(POSTINCREMENT_BIP);
							EmitCode__down();
								EmitCode__ref_symbol(K_value, gprk.f_s);
							EmitCode__up();
							EmitCode__inv(POSTINCREMENT_BIP);
							EmitCode__down();
								EmitCode__ref_symbol(K_value, gprk.wpos_s);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
					
{
#line 1045 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__inv(LT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.wpos_s);
				EmitCode__val_symbol(K_value, gprk.cur_len_s);
			EmitCode__up();
			EmitCode__inv(GE_BIP);
			EmitCode__down();
				EmitCode__call(RTLiteralPatterns__digit_value_function_iname(lpe));
				EmitCode__down();
					EmitCode__inv(bufferbip);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.cur_addr_s);
						EmitCode__val_symbol(K_value, gprk.wpos_s);
					EmitCode__up();
				EmitCode__up();
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.f_s);
			EmitCode__up();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 981 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(POSTDECREMENT_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.f_s);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.x_s);
		EmitCode__call(Hierarchy__find(FLOATPARSE_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.x_s);
			EmitCode__val_symbol(K_value, gprk.f_s);
			EmitCode__val_true();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.x_s);
			EmitCode__val_iname(K_value, Hierarchy__find(FLOAT_NAN_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.wpos_s);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_false();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.matched_number_s);
		EmitCode__val_symbol(K_value, gprk.x_s);
	EmitCode__up();

}
#line 662 "inform7/runtime-module/Chapter 5/Literal Patterns.w"

	else
		
{
#line 1081 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.tot_s);
		EmitCode__val_number(0);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.f_s);
		EmitCode__val_false();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.rv_s);
		EmitCode__val_number(0);
	EmitCode__up();

	if (lpe->values) 
{
#line 1256 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	TEMPORARY_TEXT(lname)
	WRITE_TO(lname, ".Exit%d", lpe->element_index);
	inter_symbol *exit_label = EmitCode__reserve_label(lname);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.rv_s);
		EmitCode__val_false();
	EmitCode__up();
	literal_pattern_element_value_set *set = lpe->values;
	for (int c = 0; c < LiteralPatterns__element_value_count(set); c++) {
		text_stream *match = LiteralPatterns__element_value_text(set, c);
		for (int i = 0; i < Str__len(match); i++) {
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__inv(bufferbip);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.cur_addr_s);
						if (i > 0) {
							EmitCode__inv(PLUS_BIP);
							EmitCode__down();
						}
						EmitCode__val_symbol(K_value, gprk.wpos_s);
						if (i > 0) {
							EmitCode__val_number((inter_ti) i);
							EmitCode__up();
						}
					EmitCode__up();
					EmitCode__val_number((inter_ti) Characters__tolower(Str__get_at(match, i)));
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
		}
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.tot_s);
						EmitCode__val_number((inter_ti) LiteralPatterns__element_value_equivalent(set, c));
					EmitCode__up();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.rv_s);
						EmitCode__val_true();
					EmitCode__up();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, gprk.wpos_s);
						EmitCode__inv(PLUS_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, gprk.wpos_s);
							EmitCode__val_number((inter_ti) Str__len(match));
						EmitCode__up();
					EmitCode__up();
					EmitCode__inv(JUMP_BIP);
					EmitCode__down();
						EmitCode__lab(exit_label);
					EmitCode__up();

		for (int i = 0; i < Str__len(match); i++) {
				EmitCode__up();
			EmitCode__up();
		}
	}
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.rv_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__place_label(exit_label);
	DISCARD_TEXT(lname)

}
#line 1098 "inform7/runtime-module/Chapter 5/Literal Patterns.w"

	else 
{
#line 1338 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			if (lpe->max_digits < 1000000) {
				EmitCode__inv(LT_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, gprk.rv_s);
					EmitCode__val_number((inter_ti) lpe->max_digits);
				EmitCode__up();
				EmitCode__inv(AND_BIP);
				EmitCode__down();
			}
					EmitCode__inv(LT_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.wpos_s);
						EmitCode__val_symbol(K_value, gprk.cur_len_s);
					EmitCode__up();
					EmitCode__inv(GE_BIP);
					EmitCode__down();
						EmitCode__call(RTLiteralPatterns__digit_value_function_iname(lpe));
						EmitCode__down();
							EmitCode__inv(bufferbip);
							EmitCode__down();
								EmitCode__val_symbol(K_value, gprk.cur_addr_s);
								EmitCode__val_symbol(K_value, gprk.wpos_s);
							EmitCode__up();
							if (lpe->number_base != 10)
								EmitCode__val_number((inter_ti) lpe->number_base);
						EmitCode__up();
						EmitCode__val_number(0);
					EmitCode__up();
			if (lpe->max_digits < 1000000) {
				EmitCode__up();
			}
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.f_s);
				EmitCode__call(RTLiteralPatterns__digit_value_function_iname(lpe));
				EmitCode__down();
					EmitCode__inv(bufferbip);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.cur_addr_s);
						EmitCode__val_symbol(K_value, gprk.wpos_s);
					EmitCode__up();
					if (lpe->number_base != 10)
						EmitCode__val_number((inter_ti) lpe->number_base);
				EmitCode__up();
			EmitCode__up();
			Kinds__Scalings__compile_scale_and_add(gprk.tot_s, gprk.sgn_s,
				lpe->number_base, 0, gprk.f_s, failed_label);
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.f_s);
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
			EmitCode__up();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.rv_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.f_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	if (lpe->min_digits > 1) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(LT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.rv_s);
				EmitCode__val_number((inter_ti) lpe->min_digits);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(failed_label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

	if (lpe->element_offset != 0) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, gprk.tot_s);
			EmitCode__inv(MINUS_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.tot_s);
				EmitCode__val_number((inter_ti) lpe->element_offset);
			EmitCode__up();
		EmitCode__up();
	}

	if (lpe->element_range > 0) {
		inter_ti min_val = 0;
		inter_ti max_val = (inter_ti) (lpe->element_range);
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(LT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.tot_s);
				EmitCode__val_number(min_val);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(failed_label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(GE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.tot_s);
				EmitCode__val_number(max_val);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(failed_label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 1099 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;

	Kinds__Scalings__compile_scale_and_add(gprk.tot_s, gprk.sgn_s,
		lpe->element_multiplier, 0, gprk.matched_number_s, failed_label);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, gprk.matched_number_s);
		EmitCode__val_symbol(K_value, gprk.tot_s);
	EmitCode__up();

	int M = Kinds__Scalings__get_integer_multiplier(lp->scaling);
	if (M > 1) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, gprk.wpos_s);
				EmitCode__val_symbol(K_value, gprk.cur_len_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(POSTINCREMENT_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, gprk.cur_word_s);
					EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
				EmitCode__up();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__inv(MINUS_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
						EmitCode__val_number(2);
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.cur_word_s);
						EmitCode__val_iname(K_value, Hierarchy__find(THEN1__WD_HL));
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
							EmitCode__inv(PLUS_BIP);
							EmitCode__down();
								EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
								EmitCode__val_number(2);
							EmitCode__up();
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, gprk.mid_word_s);
							EmitCode__val_false();
						EmitCode__up();
						
{
#line 1490 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.mid_word_s);
			EmitCode__val_false();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_true();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.wpos_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_addr_s);
				EmitCode__call(Hierarchy__find(WORDADDRESS_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.cur_len_s);
				EmitCode__call(Hierarchy__find(WORDLENGTH_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 1161 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, gprk.x_s);
							EmitCode__val_number(0);
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, gprk.f_s);
							EmitCode__val_number((inter_ti) M);
						EmitCode__up();
						EmitCode__inv(WHILE_BIP);
						EmitCode__down();
							EmitCode__inv(AND_BIP);
							EmitCode__down();
								EmitCode__inv(GT_BIP);
								EmitCode__down();
									EmitCode__val_symbol(K_value, gprk.f_s);
									EmitCode__val_number(1);
								EmitCode__up();
								EmitCode__inv(AND_BIP);
								EmitCode__down();
									EmitCode__inv(EQ_BIP);
									EmitCode__down();
										EmitCode__inv(MODULO_BIP);
										EmitCode__down();
											EmitCode__val_symbol(K_value, gprk.f_s);
											EmitCode__val_number((inter_ti) lpe->number_base);
										EmitCode__up();
										EmitCode__val_number(0);
									EmitCode__up();
									EmitCode__inv(GE_BIP);
									EmitCode__down();
										EmitCode__call(RTLiteralPatterns__digit_value_function_iname(lpe));
										EmitCode__down();
											EmitCode__inv(bufferbip);
											EmitCode__down();
												EmitCode__val_symbol(K_value, gprk.cur_addr_s);
												EmitCode__val_symbol(K_value, gprk.wpos_s);
											EmitCode__up();
										if (lpe->number_base != 10)
											EmitCode__val_number((inter_ti) lpe->number_base);
										EmitCode__up();
										EmitCode__val_number(0);
									EmitCode__up();
								EmitCode__up();
							EmitCode__up();
							EmitCode__code();
							EmitCode__down();
								EmitCode__inv(STORE_BIP);
								EmitCode__down();
									EmitCode__ref_symbol(K_value, gprk.w_s);
									EmitCode__inv(DIVIDE_BIP);
									EmitCode__down();
										EmitCode__inv(TIMES_BIP);
										EmitCode__down();
											EmitCode__call(RTLiteralPatterns__digit_value_function_iname(lpe));
											EmitCode__down();
												EmitCode__inv(bufferbip);
												EmitCode__down();
													EmitCode__val_symbol(K_value, gprk.cur_addr_s);
													EmitCode__val_symbol(K_value, gprk.wpos_s);
												EmitCode__up();
												if (lpe->number_base != 10)
													EmitCode__val_number((inter_ti) lpe->number_base);
											EmitCode__up();
											EmitCode__val_symbol(K_value, gprk.f_s);
										EmitCode__up();
										EmitCode__val_number((inter_ti) lpe->number_base);
									EmitCode__up();
								EmitCode__up();
								Kinds__Scalings__compile_scale_and_add(gprk.x_s, gprk.sgn_s,
									1, 0, gprk.w_s, failed_label);
								EmitCode__inv(POSTINCREMENT_BIP);
								EmitCode__down();
									EmitCode__ref_symbol(K_value, gprk.wpos_s);
								EmitCode__up();
								EmitCode__inv(STORE_BIP);
								EmitCode__down();
									EmitCode__ref_symbol(K_value, gprk.f_s);
									EmitCode__inv(DIVIDE_BIP);
									EmitCode__down();
										EmitCode__val_symbol(K_value, gprk.f_s);
										EmitCode__val_number((inter_ti) lpe->number_base);
									EmitCode__up();
								EmitCode__up();
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 664 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
	
{
#line 1529 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.wpos_s);
			EmitCode__val_symbol(K_value, gprk.cur_len_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.mid_word_s);
				EmitCode__val_false();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 665 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;

}
#line 440 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
			default: internal_error("unknown literal pattern token type");
		}
	}

	EmitCode__place_label(succeeded_label);

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, gprk.mid_word_s);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(failed_label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(LT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, gprk.sgn_s);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, gprk.matched_number_s);
				if (Kinds__FloatingPoint__uses_floating_point(lp->kind_specified)) {
					EmitCode__inv(BITWISEOR_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, gprk.matched_number_s);
						EmitCode__val_number(0x80000000);
					EmitCode__up();
				} else {
					EmitCode__inv(TIMES_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) -1);
						EmitCode__val_symbol(K_value, gprk.matched_number_s);
					EmitCode__up();
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(PARSED_NUMBER_HL));
		EmitCode__val_symbol(K_value, gprk.matched_number_s);
	EmitCode__up();

	Kinds__Scalings__compile_quanta_to_value(lp->scaling,
		Hierarchy__find(PARSED_NUMBER_HL), gprk.sgn_s, gprk.x_s, failed_label);

	EmitCode__inv(IFDEBUG_BIP);
	EmitCode__down();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(PARSER_TRACE_HL));
					EmitCode__val_number(3);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8622);
					EmitCode__up();
					EmitCode__inv(PRINTNUMBER_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_object, Hierarchy__find(PARSED_NUMBER_HL));
					EmitCode__up();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						TEMPORARY_TEXT(EXP)
						WRITE_TO(EXP, " by: %W]\n", lp->prototype_text);
						EmitCode__val_text(EXP);
						DISCARD_TEXT(EXP)
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
	EmitCode__up();

}
#line 355 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
	EmitCode__place_label(failed_label);
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();
	Functions__end(save);

}
#line 343 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
}

#line 1553 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
void RTLiteralPatterns__printing_routine(inter_name *iname, literal_pattern *lp_list) {
	packaging_state save = Functions__begin(iname);

	literal_pattern_name *lpn;
	literal_pattern *lp;
	int k;
	inter_symbol *value_s = LocalVariables__new_other_as_symbol(TL_IS_8623);
	inter_symbol *which_s = LocalVariables__new_other_as_symbol(TL_IS_8624);
	LOOP_OVER(lpn, literal_pattern_name) {
		if (Wordings__nonempty(lpn->notation_name)) {
			k = 0;
			for (lp = lp_list; lp; lp = lp->next_for_this_kind)
				lp->marked_for_printing = FALSE;
			literal_pattern_name *lpn2;
			for (lpn2 = lpn; lpn2; lpn2 = lpn2->next)
				for (lp = lp_list; lp; lp = lp->next_for_this_kind)
					if (lp == lpn2->can_use_this_lp) {
						k++; lp->marked_for_printing = TRUE;
					}
			if (k > 0) {
				TEMPORARY_TEXT(C)
				WRITE_TO(C, "The named notation: %W", lpn->notation_name);
				EmitCode__comment(C);
				DISCARD_TEXT(C)
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, which_s);
						EmitCode__val_number((inter_ti) (lpn->allocation_id + 1));
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						
{
#line 1612 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	literal_pattern *lpb = NULL;
	for (lp = lp_list; lp; lp = lp->next_for_this_kind)
		if (lp->marked_for_printing)
			if (lp->benchmark)
				lpb = lp;

	if ((lpb) && (lpb->singular_form_only == FALSE)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, value_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(RTLiteralPatterns__print_fn_iname(lpb));
				EmitCode__down();
					EmitCode__val_symbol(K_value, value_s);
				EmitCode__up();
				EmitCode__rtrue();
			EmitCode__up();
		EmitCode__up();
	}

	literal_pattern *last_lp = NULL, *last_primary = NULL,
		*last_singular = NULL, *last_plural = NULL;

	for (lp = lp_list; lp; lp = lp->next_for_this_kind) {
		if (lp->marked_for_printing) {
			inter_ti op = GE_BIP; last_lp = lp;
			if (lp->primary_alternative) { last_primary = lp; }
			if (lp->singular_form_only) { last_singular = lp; op = EQ_BIP; }
			if (lp->plural_form_only) { last_plural = lp; op = GT_BIP; }
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				Kinds__Scalings__compile_threshold_test(lp->scaling, value_s, op);
				EmitCode__code();
				EmitCode__down();
					EmitCode__call(RTLiteralPatterns__print_fn_iname(lp));
					EmitCode__down();
						EmitCode__val_symbol(K_value, value_s);
					EmitCode__up();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();
		}
	}

	if (last_primary) last_lp = last_primary;
	if (last_lp) {
		if ((last_lp->singular_form_only) &&
			(last_plural) &&
			(Kinds__Scalings__compare(last_plural->scaling, last_lp->scaling) == 0)) {
			EmitCode__call(RTLiteralPatterns__print_fn_iname(last_plural));
			EmitCode__down();
				EmitCode__val_symbol(K_value, value_s);
			EmitCode__up();
			EmitCode__rtrue();
		}
		EmitCode__call(RTLiteralPatterns__print_fn_iname(last_lp));
		EmitCode__down();
			EmitCode__val_symbol(K_value, value_s);
		EmitCode__up();
		EmitCode__rtrue();
	}

}
#line 1586 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
					EmitCode__up();
				EmitCode__up();
			}
		}
	}

	
{
#line 1604 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	for (k=0, lp = lp_list; lp; lp = lp->next_for_this_kind) {
		int eligible = FALSE;
		if (lp->equivalent_unit == FALSE) eligible = TRUE;
		if (eligible) k++;
		lp->marked_for_printing = eligible;
	}

}
#line 1593 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;
	
{
#line 1612 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
	literal_pattern *lpb = NULL;
	for (lp = lp_list; lp; lp = lp->next_for_this_kind)
		if (lp->marked_for_printing)
			if (lp->benchmark)
				lpb = lp;

	if ((lpb) && (lpb->singular_form_only == FALSE)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, value_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__call(RTLiteralPatterns__print_fn_iname(lpb));
				EmitCode__down();
					EmitCode__val_symbol(K_value, value_s);
				EmitCode__up();
				EmitCode__rtrue();
			EmitCode__up();
		EmitCode__up();
	}

	literal_pattern *last_lp = NULL, *last_primary = NULL,
		*last_singular = NULL, *last_plural = NULL;

	for (lp = lp_list; lp; lp = lp->next_for_this_kind) {
		if (lp->marked_for_printing) {
			inter_ti op = GE_BIP; last_lp = lp;
			if (lp->primary_alternative) { last_primary = lp; }
			if (lp->singular_form_only) { last_singular = lp; op = EQ_BIP; }
			if (lp->plural_form_only) { last_plural = lp; op = GT_BIP; }
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				Kinds__Scalings__compile_threshold_test(lp->scaling, value_s, op);
				EmitCode__code();
				EmitCode__down();
					EmitCode__call(RTLiteralPatterns__print_fn_iname(lp));
					EmitCode__down();
						EmitCode__val_symbol(K_value, value_s);
					EmitCode__up();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();
		}
	}

	if (last_primary) last_lp = last_primary;
	if (last_lp) {
		if ((last_lp->singular_form_only) &&
			(last_plural) &&
			(Kinds__Scalings__compare(last_plural->scaling, last_lp->scaling) == 0)) {
			EmitCode__call(RTLiteralPatterns__print_fn_iname(last_plural));
			EmitCode__down();
				EmitCode__val_symbol(K_value, value_s);
			EmitCode__up();
			EmitCode__rtrue();
		}
		EmitCode__call(RTLiteralPatterns__print_fn_iname(last_lp));
		EmitCode__down();
			EmitCode__val_symbol(K_value, value_s);
		EmitCode__up();
		EmitCode__rtrue();
	}

}
#line 1594 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
;

	EmitCode__rtrue();
	Functions__end(save);
}

#line 1682 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
void RTLiteralPatterns__comment_use_of_lp(literal_pattern *lp) {
	TEMPORARY_TEXT(W)
	WRITE_TO(W, "%W, ", lp->prototype_text);
	Kinds__Scalings__describe(W, lp->scaling);
	EmitCode__comment(W);
	DISCARD_TEXT(W)
}

#line 1697 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
dictionary *digits_iname_D[4] = { NULL, NULL, NULL, NULL };
inter_name *RTLiteralPatterns__digits_iname(text_stream *text) {
	return RTLiteralPatterns__digits_iname_inner(text, DIGIT_PRINTER_NSDF);
}
inter_name *RTLiteralPatterns__values_iname(text_stream *text) {
	return RTLiteralPatterns__digits_iname_inner(text, VALUES_PRINTER_NSDF);
}
inter_name *RTLiteralPatterns__digit_value_function_iname(literal_pattern_element *lpe) {
	if ((lpe) && (lpe->digits_text))
		return RTLiteralPatterns__digits_iname_inner(lpe->digits_text, DIGIT_READER_NSDF);
	return Hierarchy__find(DIGITTOVALUE_HL);
}

#line 1716 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
inter_name *RTLiteralPatterns__digits_iname_inner(text_stream *text, int cat) {
	if (digits_iname_D[cat] == NULL)
		digits_iname_D[cat] = Dictionaries__new(16, FALSE);
	dictionary *D = digits_iname_D[cat];
	if (Dictionaries__find(D, text))
		return Dictionaries__read_value(D, text);

	package_request *PR = HierarchyLocations__attach_new_package(
		Emit__tree(), NULL, Emit__current_enclosure(), DIGIT_MANAGERS_HAP);
	inter_name *iname = Hierarchy__make_iname_in(DIGIT_MANAGER_HL, PR);
	text_stream *desc = Str__new();
	WRITE_TO(desc, "digit manager for <%S> cat %d", text, cat);
	digit_manager *dm = CREATE(digit_manager);
	dm->function_iname = iname;
	dm->text = Str__duplicate(text);
	dm->category = cat;
	Sequence__queue(&RTLiteralPatterns__dm_agent, STORE_POINTER_digit_manager(dm), desc);

	Dictionaries__create(D, text);
	Dictionaries__write_value(D, text, iname);
	return iname;
}

#line 1739 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
void RTLiteralPatterns__dm_agent(compilation_subtask *t) {
	digit_manager *dm = RETRIEVE_POINTER_digit_manager(t->data);
	packaging_state save = Functions__begin(dm->function_iname);
	inter_symbol *value_s = LocalVariables__new_other_as_symbol(TL_IS_8625);
	switch (dm->category) {
		case DIGIT_PRINTER_NSDF: 
{
#line 1752 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
 	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__code();
		EmitCode__down();
	for (int c = 0; c < Str__len(dm->text); c++) {
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number((inter_ti) c);
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINTCHAR_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) Str__get_at(dm->text, c));
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
	}
		EmitCode__up();
	EmitCode__up();
	EmitCode__rtrue();

}
#line 1744 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
		case VALUES_PRINTER_NSDF: 
{
#line 1775 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
 	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__code();
		EmitCode__down();
	literal_pattern_element_value_set *set = LiteralPatterns__parse_value_set(dm->text);
	for (int c = 0; c < LiteralPatterns__element_value_count(set); c++) {
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number((inter_ti) LiteralPatterns__element_value_equivalent(set, c));
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(LiteralPatterns__element_value_text(set, c));
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
	}
		EmitCode__up();
	EmitCode__up();
	EmitCode__rtrue();

}
#line 1745 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
		case DIGIT_READER_NSDF: 
{
#line 1799 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
 	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__code();
		EmitCode__down();
	for (int c = 0; c < Str__len(dm->text); c++) {
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number((inter_ti) Str__get_at(dm->text, c));
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(RETURN_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) c);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
	}
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_number((inter_ti) -1);
	EmitCode__up();

}
#line 1746 "inform7/runtime-module/Chapter 5/Literal Patterns.w"
; break;
	}
	Functions__end(save);
}

#line 45 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
kind_constructor_compilation_data RTKindConstructors__new_compilation_data(kind_constructor *kc) {
	kind_constructor_compilation_data kccd;
	kccd.kc_package = NULL;
	kccd.xref_iname = NULL;

	kccd.weak_ID_iname = NULL;

	kccd.first_instance_iname = NULL;
	kccd.next_instance_iname = NULL;
	kccd.base_IK_iname = NULL;
	kccd.icount_iname = NULL;
	kccd.instances_array_iname = NULL;
	kccd.instance_list_iname = NULL;
	kccd.indexing_fn_iname = NULL;

	kccd.increment_fn_iname = NULL;
	kccd.decrement_fn_iname = NULL;
	kccd.default_value_fn_iname = NULL;
	kccd.random_value_fn_iname = NULL;
	kccd.comparison_fn_iname = NULL;

	kccd.print_fn_iname = NULL;
	kccd.debug_print_fn_iname = NULL;
	kccd.showme_fn_iname = NULL;

	kccd.GPR_iname = NULL;
	kccd.GPR_required = FALSE;
	kccd.instance_GPR_iname = NULL;
	kccd.recognition_only_GPR_iname = NULL;
	kccd.distinguisher_function_iname = NULL;

	kccd.declaration_sequence_number = -1;
	kccd.nonstandard_enumeration = FALSE;
	kccd.enumeration_checked = FALSE;
	kccd.permissions_emitted = FALSE;

	kccd.accessibility_name = NULL;
	return kccd;
}

#line 86 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__set_accessibility_name(kind *K, text_stream *name) {
	K->construct->compilation_data.accessibility_name = Str__duplicate(name);
}

#line 97 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
package_request *RTKindConstructors__kind_package(kind *K) {
	return RTKindConstructors__package(K->construct);
}

#line 101 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
package_request *RTKindConstructors__package(kind_constructor *kc) {
	if (kc->compilation_data.kc_package == NULL) {
		package_request *pack = NULL;
		if (kc->where_defined_in_source_text) {
			pack = Hierarchy__local_package_to(KIND_HAP, kc->where_defined_in_source_text);
		} else if (kc->superkind_set_at) {
			pack = Hierarchy__local_package_to(KIND_HAP, kc->superkind_set_at);
		} else {
			pack = Hierarchy__synoptic_package(KIND_HAP);
		}
		kc->compilation_data.kc_package = pack;
	}
	return kc->compilation_data.kc_package;
}

#line 120 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__iname_of_kit_function(kind *K, text_stream *identifier) {
	inter_name *iname = HierarchyLocations__find_by_name(Emit__tree(), identifier);
	if (iname == NULL) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
		Problems__quote_kind(1, K);
		Problems__quote_stream(2, identifier);
		Problems__issue_problem_segment(
			"The kind %1 is declared in a Neptune file to make use of a "
			"function called '%2', but this does not seem to exist.");
		Problems__issue_problem_end();
	}
	return iname;
}

#line 155 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__xref_iname(kind_constructor *kc) {
	RETURN_INAME_IN(kc, xref_iname,
		Hierarchy__make_iname_in(KIND_XREF_SYMBOL_HL, RTKindConstructors__package(kc)))
}

#line 172 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__weak_ID_iname(kind_constructor *kc) {
	RETURN_AVAILABLE_INAME_IN(kc, weak_ID_iname,
		Hierarchy__make_iname_with_specific_translation(WEAK_ID_HL,
			RTKindIDs__identifier_for_weak_ID(kc), RTKindConstructors__package(kc)))
}

#line 181 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__increment_fn_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, increment_fn_iname,
		Hierarchy__make_iname_in(INCREMENT_FN_HL, RTKindConstructors__package(kc)))
}

#line 187 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__decrement_fn_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, decrement_fn_iname,
		Hierarchy__make_iname_in(DECREMENT_FN_HL, RTKindConstructors__package(kc)))
}

#line 193 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__default_value_fn_iname(kind_constructor *kc) {
	RETURN_INAME_IN(kc, default_value_fn_iname,
		Hierarchy__make_iname_in(MKDEF_FN_HL, RTKindConstructors__package(kc)))
}

#line 198 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__random_value_fn_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, random_value_fn_iname,
		Hierarchy__make_iname_in(RANGER_FN_HL, RTKindConstructors__package(kc)))
}

#line 209 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__comparison_function_provided_by_kit(kind *K) {
	if (K == NULL) return FALSE;
	text_stream *identifier = Kinds__Behaviour__get_comparison_routine(K);
	if (Str__len(identifier) > 0) return TRUE;
	return FALSE;
}

#line 216 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__comparison_fn_iname(kind *K) {
	if (RTKindConstructors__comparison_function_provided_by_kit(K) == FALSE)
		return NULL;
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, comparison_fn_iname,
		RTKindConstructors__iname_of_kit_function(K,
			Kinds__Behaviour__get_comparison_routine(K)))
}

#line 235 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__create_fn_iname(kind *K) {
	PASS_KC_FUNCTION(create)
}

#line 239 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__cast_fn_iname(kind *K) {
	PASS_KC_FUNCTION(cast)
}

#line 243 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__copy_fn_iname(kind *K) {
	PASS_KC_FUNCTION(copy)
}

#line 247 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__quick_copy_fn_iname(kind *K) {
	PASS_KC_FUNCTION(quick_copy)
}

#line 251 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__copy_short_block_fn_iname(kind *K) {
	PASS_KC_FUNCTION(copy_short_block)
}

#line 255 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__destroy_fn_iname(kind *K) {
	PASS_KC_FUNCTION(destroy)
}

#line 259 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__make_mutable_fn_iname(kind *K) {
	PASS_KC_FUNCTION(make_mutable)
}

#line 263 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__hash_fn_iname(kind *K) {
	PASS_KC_FUNCTION(hash)
}

#line 267 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__long_block_size_fn_iname(kind *K) {
	PASS_KC_FUNCTION(long_block_size)
}

#line 271 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__serialise_fn_iname(kind *K) {
	PASS_KC_FUNCTION(serialise)
}

#line 275 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__unserialise_fn_iname(kind *K) {
	PASS_KC_FUNCTION(unserialise)
}

#line 284 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__first_instance_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_AVAILABLE_INAME_IN(kc, first_instance_iname,
		Hierarchy__derive_iname_in_translating(FIRST_INSTANCE_HL,
			RTKindDeclarations__iname(K), RTKindConstructors__package(kc)))
}

#line 291 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__next_instance_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_AVAILABLE_INAME_IN(kc, next_instance_iname,
		Hierarchy__derive_iname_in_translating(NEXT_INSTANCE_HL,
			RTKindDeclarations__iname(K), RTKindConstructors__package(kc)))
}

#line 302 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__base_IK_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, base_IK_iname,
		RTKindConstructors__create_base_IK_iname(K))
}

#line 308 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__create_base_IK_iname(kind *K) {
	package_request *pack = RTKindConstructors__kind_package(K);
	int N = RTKindConstructors__traditional_class_number(K), hl = -1;
	switch (N) {
		case 1: hl = BASE_IK_1_HL; break;
		case 2: hl = BASE_IK_2_HL; break;
		case 3: hl = BASE_IK_3_HL; break;
		case 4: hl = BASE_IK_4_HL; break;
		case 5: hl = BASE_IK_5_HL; break;
		case 6: hl = BASE_IK_6_HL; break;
		case 7: hl = BASE_IK_7_HL; break;
		case 8: hl = BASE_IK_8_HL; break;
		case 9: hl = BASE_IK_9_HL; break;
		case 10: hl = BASE_IK_10_HL; break;
	}
	if (hl >= 1) return Hierarchy__make_iname_in(hl, pack);

	return Hierarchy__derive_iname_in_translating(BASE_IK_HL,
		RTKindDeclarations__iname(K), pack);
}

#line 341 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__icount_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, icount_iname,
		RTKindConstructors__create_icount_iname(K))
}

#line 347 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__create_icount_iname(kind *K) {
	package_request *pack = RTKindConstructors__kind_package(K);
	TEMPORARY_TEXT(ICN)
	WRITE_TO(ICN, "ICOUNT_");
	Kinds__Textual__write(ICN, K);
	Str__truncate(ICN, 31);
	LOOP_THROUGH_TEXT(pos, ICN) {
		Str__put(pos, Characters__toupper(Str__get(pos)));
		if (Characters__isalnum(Str__get(pos)) == FALSE) Str__put(pos, '_');
	}
	inter_name *iname = Hierarchy__make_iname_with_specific_translation(ICOUNT_HL,
		InterSymbolsTable__render_identifier_unique(LargeScale__main_scope(Emit__tree()), ICN),
		pack);
	Hierarchy__make_available(iname);
	DISCARD_TEXT(ICN)
	return iname;
}

#line 368 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__instances_array_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, instances_array_iname,
		Hierarchy__derive_iname_in_translating(INSTANCES_ARRAY_HL,
			RTKindDeclarations__iname(K), RTKindConstructors__package(kc)))
}

#line 380 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__list_iname(kind_constructor *kc) {
	return kc->compilation_data.instance_list_iname;
}
void RTKindConstructors__set_list_iname(kind_constructor *kc, inter_name *iname) {
	kc->compilation_data.instance_list_iname = iname;
}

#line 391 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__indexing_fn_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, indexing_fn_iname,
		Hierarchy__make_iname_in(INDEXING_FN_HL, RTKindConstructors__package(kc)))
}

#line 401 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__printing_fn_iname(kind *K) {
	if (K == NULL) K = K_number;
	if (K == NULL) internal_error("null kind has no printing routine");
	K = Kinds__weaken(K, K_object);

	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, print_fn_iname,
		RTKindConstructors__obtain_printing_fn_iname(K))
}

#line 418 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__obtain_printing_fn_iname(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	package_request *pack = RTKindConstructors__package(kc);
	text_stream *X = kc->print_identifier;

	
{
#line 435 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *synoptic_iname =
		SynopticHierarchy__printing_function_iname(Emit__tree(), K);
	if (synoptic_iname) return synoptic_iname;

}
#line 423 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;

	if ((Kinds__Behaviour__comes_from_Neptune(K) == FALSE) ||
		(Kinds__Behaviour__is_an_enumeration(K)))
		
{
#line 442 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (Str__len(X) > 0) {
		inter_name *iname = Hierarchy__make_iname_in(PRINT_FN_HL, pack);
		InterNames__set_translation(iname, X);
		Hierarchy__make_available(iname);
		return iname;
	} else {
		return Hierarchy__make_iname_in(PRINT_DASH_FN_HL, pack);
	}

}
#line 427 "inform7/runtime-module/Chapter 5/Kind Constructors.w"

	else
		
{
#line 454 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = NULL;
	if (Str__len(X) > 0) {
		return iname = RTKindConstructors__iname_of_kit_function(K, X);
	} else {
		return iname = RTKindConstructors__iname_of_kit_function(K, TL_IS_8626);
	}

}
#line 429 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
}

#line 466 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__debug_print_fn_iname(kind *K) {
	if (K == NULL) K = K_number;
	if (K == NULL) internal_error("null kind has no printing routine");
	K = Kinds__weaken(K, K_object);

	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, debug_print_fn_iname,
		RTKindConstructors__obtain_debug_print_fn_iname(K))
}

#line 476 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__obtain_debug_print_fn_iname(kind *K) {
	text_stream *identifier = K->construct->ACTIONS_identifier;
	if (Str__len(identifier) > 0)
		return RTKindConstructors__iname_of_kit_function(K, identifier);
	return RTKindConstructors__printing_fn_iname(K);
}

#line 487 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__showme_fn_iname(kind *K) {
	if (K == NULL) return NULL;
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, showme_fn_iname,
		Hierarchy__make_iname_in(SHOWME_FN_HL, RTKindConstructors__kind_package(K)))
}

#line 499 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int GPR_compilation_enabled = FALSE;

#line 501 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__enable_parsing(void) {
	GPR_compilation_enabled = TRUE;
}
int RTKindConstructors__GPR_compilation_enabled(void) {
	return GPR_compilation_enabled;
}

#line 521 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__GPR_provided_by_kit(kind *K) {
	if (K == NULL) return FALSE;
	text_stream *identifier = Kinds__Behaviour__GPR_identifier(K);
	if (Str__len(identifier) > 0) return TRUE;
	return FALSE;
}

#line 528 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__GPR_iname(kind *K, int require_existence) {
	if (K == NULL) return NULL;
	kind_constructor *kc = Kinds__get_construct(K);
	if (require_existence) RTKindConstructors__require_GPRs(K);
	RETURN_INAME_IN(kc, GPR_iname, RTKindConstructors__create_GPR_iname(K))
}

#line 535 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__require_GPRs(kind *K) {
	if (K == NULL) return;
	kind_constructor *kc = Kinds__get_construct(K);
	if (kc->compilation_data.GPR_required == FALSE) {
		if (Kinds__Behaviour__is_an_enumeration(K)) {
				text_stream *desc = Str__new();
				WRITE_TO(desc, "GPR for enumeration kind %u", K);
				Sequence__queue(&KindGPRs__enumeration_agent, STORE_POINTER_kind(K), desc);
		} else if (Kinds__Behaviour__is_quasinumerical(K)) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "GPR for quasinumerical kind %u", K);
			Sequence__queue(&KindGPRs__quasinumerical_agent, STORE_POINTER_kind(K), desc);
		}
		kc->compilation_data.GPR_required = TRUE;
	}
}

#line 552 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__create_GPR_iname(kind *K) {
	if (RTKindConstructors__GPR_provided_by_kit(K))
		return RTKindConstructors__iname_of_kit_function(K,
			Kinds__Behaviour__GPR_identifier(K));
	kind_constructor *kc = Kinds__get_construct(K);
	return Hierarchy__make_iname_in(GPR_FN_HL, RTKindConstructors__package(kc));
}

#line 564 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__instance_GPR_iname(kind *K, int require_existence) {
	if (K == NULL) return NULL;
	kind_constructor *kc = Kinds__get_construct(K);
	if (require_existence) RTKindConstructors__require_GPRs(K);
	RETURN_INAME_IN(kc, instance_GPR_iname,
		Hierarchy__make_iname_in(INSTANCE_GPR_FN_HL, RTKindConstructors__package(kc)))
}

#line 577 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__recognition_only_GPR_provided_by_kit(kind *K) {
	if (K == NULL) return FALSE;
	text_stream *identifier = Kinds__Behaviour__recognition_only_GPR_identifier(K);
	if (Str__len(identifier) > 0) return TRUE;
	return FALSE;
}

#line 584 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__recognition_only_GPR_iname(kind *K) {
	if (RTKindConstructors__recognition_only_GPR_provided_by_kit(K) == FALSE)
		return NULL;
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, recognition_only_GPR_iname,
		RTKindConstructors__iname_of_kit_function(K,
			Kinds__Behaviour__recognition_only_GPR_identifier(K)))
}

#line 597 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__distinguisher_function_provided_by_kit(kind *K) {
	if (K == NULL) return FALSE;
	text_stream *identifier = Kinds__Behaviour__get_distinguisher(K);
	if (Str__len(identifier) > 0) return TRUE;
	return FALSE;
}

#line 604 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_name *RTKindConstructors__distinguisher_function_iname(kind *K) {
	if (RTKindConstructors__distinguisher_function_provided_by_kit(K) == FALSE)
		return NULL;
	kind_constructor *kc = Kinds__get_construct(K);
	RETURN_INAME_IN(kc, distinguisher_function_iname,
		RTKindConstructors__iname_of_kit_function(K,
			Kinds__Behaviour__get_distinguisher(K)))
}

#line 616 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__is_subkind_of_object(kind_constructor *kc) {
	if (Kinds__Behaviour__is_subkind_of_object(Kinds__base_construction(kc)))
		return TRUE;
	return FALSE;
}

#line 622 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__is_object(kind_constructor *kc) {
	if (Kinds__Behaviour__is_object(Kinds__base_construction(kc))) return TRUE;
	return FALSE;
}

#line 630 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__enumeration_size(kind *K) {
	if (K == NULL) return 0;
	kind_constructor *kc = Kinds__get_construct(K);
	if (KindConstructors__is_an_enumeration(kc)) return kc->next_free_value - 1;
	return 0;
}

#line 643 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__set_explicit_runtime_instance_value(kind *K, instance *I,
	int val) {
	kind_constructor *kc = Kinds__get_construct(K);
	RTInstances__set_explicit_runtime_value(I, val);
	if (RTInstances__out_of_place(I))
		kc->compilation_data.nonstandard_enumeration = TRUE;
}

#line 651 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__is_nonstandard_enumeration(kind *K) {
	kind_constructor *kc = Kinds__get_construct(K);
	return kc->compilation_data.nonstandard_enumeration;
}

#line 669 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__make_enumeration_entries(kind *K) {
	if (RTKindConstructors__is_nonstandard_enumeration(K)) {
		instance *I;
		LOOP_OVER_INSTANCES(I, K)
			EmitArrays__iname_entry(RTInstances__value_iname(I));
	} else {
		int N = RTKindConstructors__enumeration_size(K);
		for (int i = 1; i <= N; i++)
			EmitArrays__numeric_entry((inter_ti) i);
	}
}

#line 686 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
inter_ti kind_sequence_counter = 0;

#line 688 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__assign_declaration_sequence_numbers(void) {
	int N = 0;
	RTKindConstructors__assign_dsn_r(&N, KindSubjects__from_kind(K_object));
	kind_constructor *kc;
	LOOP_OVER(kc, kind_constructor) {
		if ((kc == CON_KIND_VARIABLE) || (kc == CON_INTERMEDIATE)) continue;
		kind *K = Kinds__base_construction(kc);
		if ((RTKindDeclarations__base_represented_in_Inter(K)) &&
			(KindSubjects__has_properties(K)) &&
			(Kinds__Behaviour__is_object(K) == FALSE))
			K->construct->compilation_data.declaration_sequence_number = N++;
	}
}

#line 702 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__assign_dsn_r(int *N, inference_subject *within) {
	kind *K = KindSubjects__to_kind(within);
	K->construct->compilation_data.declaration_sequence_number = (*N)++;
	inference_subject *subj;
	LOOP_OVER(subj, inference_subject)
		if ((InferenceSubjects__narrowest_broader_subject(subj) == within) &&
			(InferenceSubjects__is_a_kind_of_object(subj)))
			RTKindConstructors__assign_dsn_r(N, subj);
}

#line 716 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int RTKindConstructors__traditional_class_number(kind *K) {
	if (K == NULL) return -1;
	wording W = KindConstructors__get_name(K->construct, FALSE);
	if (Preform__parse_nt_against_word_range(traditional_class_number_NTM, W, NULL, NULL)) return most_recent_result;
	return 100 + Kinds__Behaviour__get_range_number(K);
}

#line 723 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
int traditional_class_number_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 727 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 0: *X = 1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 728 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 1: *X = 2;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 729 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 2: *X = 3;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 730 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 3: *X = 4;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 731 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 4: *X = 5;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 732 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 5: *X = 6;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 733 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 6: *X = 7;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 734 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 7: *X = 8;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 735 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
		case 8: *X = 9;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 741 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__compile(void) {
	kind_constructor *kc;
	LOOP_OVER(kc, kind_constructor) {
		if ((kc == CON_KIND_VARIABLE) || (kc == CON_INTERMEDIATE)) continue;
		kind *K = Kinds__base_construction(kc);
		package_request *pack = RTKindConstructors__package(kc);
		
{
#line 758 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	
{
#line 779 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	Emit__numeric_constant(RTKindConstructors__xref_iname(kc), 561);

}
#line 758 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 762 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	Emit__numeric_constant(RTKindConstructors__weak_ID_iname(kc), 0);
	Hierarchy__make_available(RTKindConstructors__weak_ID_iname(kc));
	text_stream *trans = kc->compilation_data.accessibility_name;
	if ((Str__len(trans) > 0) &&
		(RTKindConstructors__is_subkind_of_object(kc) == FALSE)) {
		inter_name *con_iname = Hierarchy__make_iname_with_specific_translation(WEAK_ID_ALIAS_HL, trans, pack);
		inter_name *iname = RTKindConstructors__weak_ID_iname(kc);
		Emit__iname_constant(con_iname, NULL, iname);
		InterNames__clear_flag(con_iname, MAKE_NAME_UNIQUE_ISYMF);
		Hierarchy__make_available(con_iname);
	}

}
#line 759 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;

}
#line 747 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 784 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	
{
#line 803 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *weak_iname = RTKindIDs__weak_iname_of_constructor(kc);
	if (weak_iname == NULL) internal_error("no iname for weak ID");
	Hierarchy__apply_metadata_from_iname(pack, KIND_WEAK_ID_MD_HL, weak_iname);
	Hierarchy__apply_metadata_from_iname(pack, KIND_STRONG_ID_MD_HL,
		RTKindConstructors__weak_ID_iname(kc));

}
#line 784 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 1515 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	kind *K2;
	LOOP_OVER_BASE_KINDS(K2) {
		if ((Kinds__Behaviour__is_kind_of_kind(K2)) && (Kinds__conforms_to(K, K2))
			 && (Kinds__eq(K2, K_pointer_value) == FALSE)
			 && (Kinds__eq(K2, K_stored_value) == FALSE)) {
			package_request *R =
				Hierarchy__package_within(KIND_CONFORMANCE_HAP, pack);
			Hierarchy__apply_metadata_from_iname(R, CONFORMED_TO_MD_HL,
				RTKindConstructors__xref_iname(K2->construct));
		}
	}

}
#line 785 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 814 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	wording W = KindConstructors__get_name(kc, FALSE);
	if (Wordings__nonempty(W)) {
		Hierarchy__apply_metadata_from_wording(pack, KIND_NAME_MD_HL, W);
		Hierarchy__apply_metadata_from_raw_wording(pack, KIND_PNAME_MD_HL, W);
	} else if (Str__len(kc->explicit_identifier) > 0) {
		Hierarchy__apply_metadata(pack, KIND_NAME_MD_HL, kc->explicit_identifier);
	} else {
		Hierarchy__apply_metadata(pack, KIND_NAME_MD_HL, TL_IS_8627);
	}
	TEMPORARY_TEXT(SN)
	RTKindConstructors__index_name(SN, K, FALSE);
	if (Str__len(SN) > 0) Hierarchy__apply_metadata(pack, KIND_INDEX_SINGULAR_MD_HL, SN);
	DISCARD_TEXT(SN)
	TEMPORARY_TEXT(PN)
	RTKindConstructors__index_name(PN, K, TRUE);
	if (Str__len(PN) > 0) Hierarchy__apply_metadata(pack, KIND_INDEX_PLURAL_MD_HL, PN);
	DISCARD_TEXT(PN)

}
#line 786 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 833 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (kc->where_defined_in_source_text)
		Hierarchy__apply_metadata_from_number(pack, KIND_AT_MD_HL,
			(inter_ti) Wordings__first_wn(Node__get_text(kc->where_defined_in_source_text)));

}
#line 787 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 838 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (kc->compilation_data.declaration_sequence_number >= 0)
		Hierarchy__apply_metadata_from_number(pack, KIND_DECLARATION_ORDER_MD_HL,
			(inter_ti) kc->compilation_data.declaration_sequence_number);

}
#line 788 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 846 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inference *inf;
	int made_exp = FALSE;
	KNOWLEDGE_LOOP(inf, KindSubjects__from_kind(K), property_inf)
		if (PropertyInferences__get_property(inf) == P_specification) {
			parse_node *spec = PropertyInferences__get_value(inf);
			TEMPORARY_TEXT(exp)
			IndexUtilities__dequote(exp,
				Lexer__word_raw_text(Wordings__first_wn(Node__get_text(spec))));
			Hierarchy__apply_metadata(pack, KIND_SPECIFICATION_MD_HL, exp);
			DISCARD_TEXT(exp)
			made_exp = TRUE;
			break;
		}
	if ((made_exp == FALSE) && (RTKindConstructors__is_subkind_of_object(kc) == FALSE)) {
		text_stream *exp = Kinds__Behaviour__get_specification_text(K);
		if (Str__len(exp) > 0)
			Hierarchy__apply_metadata(pack, KIND_SPECIFICATION_MD_HL, exp);
	}

}
#line 789 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 866 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (KindConstructors__is_base(kc))
		Hierarchy__apply_metadata_from_number(pack, KIND_IS_BASE_MD_HL, 1);
	if (KindConstructors__is_proper_constructor(kc))
		Hierarchy__apply_metadata_from_number(pack, KIND_IS_PROPER_MD_HL, 1);
	if (KindConstructors__is_arithmetic(kc))
		Hierarchy__apply_metadata_from_number(pack, KIND_IS_QUASINUMERICAL_MD_HL, 1);
	if (RTKindConstructors__is_object(kc))
		Hierarchy__apply_metadata_from_number(pack, KIND_IS_OBJECT_MD_HL, 1);
	if (RTKindConstructors__is_subkind_of_object(kc))
		Hierarchy__apply_metadata_from_number(pack, KIND_IS_SKOO_MD_HL, 1);
	if (KindConstructors__is_definite(kc))
		Hierarchy__apply_metadata_from_number(pack, KIND_IS_DEF_MD_HL, 1);
	if (KindConstructors__uses_block_values(kc))
		Hierarchy__apply_metadata_from_number(pack, KIND_HAS_BV_MD_HL, 1);
	if (Deferrals__has_finite_domain(K))
		Hierarchy__apply_metadata_from_number(pack, KIND_FINITE_DOMAIN_MD_HL, 1);
	if ((KindSubjects__has_properties(K)) &&
		(RTKindConstructors__is_nonstandard_enumeration(K) == FALSE))
		Hierarchy__apply_metadata_from_number(pack, KIND_HAS_PROPERTIES_MD_HL, 1);
	if (Kinds__Behaviour__is_understandable(K))
		Hierarchy__apply_metadata_from_number(pack, KIND_UNDERSTANDABLE_MD_HL, 1);
	if (Kinds__eq(K, K_players_holdall))
		Hierarchy__apply_metadata_from_number(pack, RUCKSACK_CLASS_MD_HL, 1);

}
#line 790 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	if (RTKindConstructors__is_subkind_of_object(kc)) {
		
{
#line 891 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	Hierarchy__apply_metadata_from_iname(pack,
		KIND_CLASS_MD_HL, RTKindDeclarations__iname(Kinds__base_construction(kc)));

}
#line 792 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 895 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	kind *super_K = Latticework__super(K);
	TEMPORARY_TEXT(SK)
	WRITE_TO(SK, "%u", super_K);
	Hierarchy__apply_metadata(pack, INDEX_SUPERKIND_MD_HL, SK);
	DISCARD_TEXT(SK)
	Hierarchy__apply_metadata_from_iname(pack, SUPERKIND_MD_HL,
		RTKindConstructors__weak_ID_iname(super_K->construct));

}
#line 793 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	if (KindConstructors__is_an_enumeration(kc)) {
		
{
#line 904 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	Hierarchy__apply_metadata_from_number(pack, KIND_DSIZE_MD_HL,
		(inter_ti) RTKindConstructors__enumeration_size(K));

}
#line 796 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	if ((Kinds__Behaviour__is_an_enumeration(K)) || (Kinds__Behaviour__is_object(K))) {
		
{
#line 908 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (Instances__count(K) > 0)
		Hierarchy__apply_metadata_from_number(pack, KIND_INSTANCE_COUNT_MD_HL,
			(inter_ti) Instances__count(K));

}
#line 799 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}

}
#line 748 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 915 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if ((Kinds__Behaviour__is_an_enumeration(K)) || (Kinds__Behaviour__is_object(K))) {
		
{
#line 981 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__icount_iname(K);
	Emit__numeric_constant(iname, (inter_ti) Instances__count(K));

}
#line 916 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		if (RTKindConstructors__is_nonstandard_enumeration(K)) {
			
{
#line 985 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *array_iname = RTKindConstructors__instances_array_iname(K);
	Hierarchy__make_available(array_iname);
	packaging_state save = EmitArrays__begin_word(array_iname, K_value);
	EmitArrays__numeric_entry((inter_ti) Instances__count(K));
	RTKindConstructors__make_enumeration_entries(K);
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
	Hierarchy__apply_metadata_from_iname(RTKindConstructors__kind_package(K),
		ENUMERATION_ARRAY_MD_HL, array_iname);

}
#line 918 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		}
		if (Kinds__eq(K, K_room)) {
			
{
#line 1003 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname =
		Hierarchy__make_iname_in(FWMATRIX_SIZE_HL, RTKindConstructors__kind_package(K));
	Hierarchy__make_available(iname);
	inter_ti val = 0;
	if (TargetVMs__is_16_bit(Task__vm()) == FALSE)
		val = (inter_ti) (Instances__count(K)*Instances__count(K));
	if (global_compilation_settings.fast_route_finding)
		val = (inter_ti) (Instances__count(K)*Instances__count(K));
	if (global_compilation_settings.slow_route_finding)
		val = 0;
	if (val <= 1) val = 2;
	Emit__numeric_constant(iname, (inter_ti) val);

}
#line 921 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
			
{
#line 1023 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname =
		Hierarchy__make_iname_in(NUM_ROOMS_HL, RTKindConstructors__kind_package(K));
	Hierarchy__make_available(iname);
	Emit__numeric_constant(iname, (inter_ti) Instances__count(K));

}
#line 922 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		}
		if (Kinds__eq(K, K_door)) {
			
{
#line 1017 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname =
		Hierarchy__make_iname_in(NUM_DOORS_HL, RTKindConstructors__kind_package(K));
	Hierarchy__make_available(iname);
	Emit__numeric_constant(iname, (inter_ti) Instances__count(K));

}
#line 925 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		}
	}
	if (Kinds__Behaviour__is_an_enumeration(K)) {
		
{
#line 1040 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	int instance_count = Instances__count(K);

	inter_name *iname_i = RTKindConstructors__increment_fn_iname(K);
	packaging_state save = Functions__begin(iname_i);
	
{
#line 1056 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	local_variable *lv_x = LocalVariables__new_other_parameter(TL_IS_8628);
	LocalVariables__set_kind(lv_x, K);
	inter_symbol *x = LocalVariables__declare(lv_x);

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();

	if (instance_count <= 1) {
		EmitCode__val_symbol(K, x);
	} else if (RTKindConstructors__is_nonstandard_enumeration(K)) {
		EmitCode__call(Hierarchy__find(NEXT_ENUM_VAL_HL));
		EmitCode__down();
			EmitCode__val_symbol(K, x);
			EmitCode__val_iname(K_value, RTKindConstructors__instances_array_iname(K));
		EmitCode__up();
	} else {
		EmitCode__cast(K_number, K);
		EmitCode__down();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__inv(MODULO_BIP);
				EmitCode__down();
					EmitCode__cast(K, K_number);
					EmitCode__down();
						EmitCode__val_symbol(K, x);
					EmitCode__up();
					EmitCode__val_number((inter_ti) instance_count);
				EmitCode__up();
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
	}

	EmitCode__up();

}
#line 1044 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	Functions__end(save);

	inter_name *iname_d = RTKindConstructors__decrement_fn_iname(K);
	save = Functions__begin(iname_d);
	
{
#line 1094 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	local_variable *lv_x = LocalVariables__new_other_parameter(TL_IS_8629);
	LocalVariables__set_kind(lv_x, K);
	inter_symbol *x = LocalVariables__declare(lv_x);

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();

	if (instance_count <= 1) {
		EmitCode__val_symbol(K, x);
	} else if (RTKindConstructors__is_nonstandard_enumeration(K)) {
		EmitCode__call(Hierarchy__find(PREV_ENUM_VAL_HL));
		EmitCode__down();
			EmitCode__val_symbol(K, x);
			EmitCode__val_iname(K_value, RTKindConstructors__instances_array_iname(K));
		EmitCode__up();
	} else {
		EmitCode__cast(K_number, K);
		EmitCode__down();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__inv(MODULO_BIP);
				EmitCode__down();

				if (instance_count > 2) {
					EmitCode__inv(PLUS_BIP);
					EmitCode__down();
						EmitCode__cast(K, K_number);
						EmitCode__down();
							EmitCode__val_symbol(K, x);
						EmitCode__up();
						EmitCode__val_number((inter_ti) instance_count-2);
					EmitCode__up();
				} else {
					EmitCode__cast(K, K_number);
					EmitCode__down();
						EmitCode__val_symbol(K, x);
					EmitCode__up();
				}

					EmitCode__val_number((inter_ti) instance_count);
				EmitCode__up();
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
	}

	EmitCode__up();

}
#line 1049 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	Functions__end(save);

}
#line 929 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1151 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname_r = RTKindConstructors__random_value_fn_iname(K);
	packaging_state save = Functions__begin(iname_r);
	inter_symbol *a_s = LocalVariables__new_other_as_symbol(TL_IS_8630);
	inter_symbol *b_s = LocalVariables__new_other_as_symbol(TL_IS_8631);

	if (RTKindConstructors__is_nonstandard_enumeration(K)) {
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(RANDOM_ENUM_VAL_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindConstructors__instances_array_iname(K));
				EmitCode__val_symbol(K_value, a_s);
				EmitCode__val_symbol(K_value, b_s);
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, a_s);
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, b_s);
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					int N = LiteralPatterns__finite_extent(K);
					if (N > 0) {
						EmitCode__inv(MINUS_BIP);
						EmitCode__down();
					}
					EmitCode__inv(RANDOM_BIP);
					EmitCode__down();
						if (N > 0) {
							EmitCode__val_number((inter_ti) N);
						} else if (Kinds__Behaviour__is_quasinumerical(K)) {
							EmitCode__val_iname(K_value, Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
						} else {
							EmitCode__val_number((inter_ti) RTKindConstructors__enumeration_size(K));
						}
					EmitCode__up();
					if (N > 0) {
							EmitCode__val_number(1);
						EmitCode__up();
					}
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, a_s);
				EmitCode__val_symbol(K_value, b_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, b_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		inter_symbol *smaller = NULL, *larger = NULL;

		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, a_s);
				EmitCode__val_symbol(K_value, b_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					smaller = b_s; larger = a_s;
					
{
#line 1253 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	EmitCode__inv(PLUS_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, smaller);
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
			EmitCode__inv(RANDOM_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
			EmitCode__up();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, larger);
					EmitCode__val_symbol(K_value, smaller);
				EmitCode__up();
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 1239 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			smaller = a_s; larger = b_s;
			
{
#line 1253 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	EmitCode__inv(PLUS_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, smaller);
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
			EmitCode__inv(RANDOM_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
			EmitCode__up();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, larger);
					EmitCode__val_symbol(K_value, smaller);
				EmitCode__up();
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 1247 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		EmitCode__up();
	}
	Functions__end(save);

}
#line 930 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1275 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname_r = RTKindConstructors__indexing_fn_iname(K);
	packaging_state save = Functions__begin(iname_r);
	inter_symbol *a_s = LocalVariables__new_other_as_symbol(TL_IS_8632);

	if (RTKindConstructors__is_nonstandard_enumeration(K)) {
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(INDEX_OF_ENUM_VAL_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindConstructors__instances_array_iname(K));
				EmitCode__val_symbol(K_value, a_s);
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(OR_BIP);
			EmitCode__down();
				EmitCode__inv(LT_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, a_s);
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, a_s);
					EmitCode__val_number((inter_ti) RTKindConstructors__enumeration_size(K));
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, a_s);
		EmitCode__up();
	}
	Functions__end(save);

}
#line 931 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	if ((Kinds__Behaviour__is_built_in(K) == FALSE) &&
		(Kinds__Behaviour__is_quasinumerical(K))) {
		
{
#line 1151 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname_r = RTKindConstructors__random_value_fn_iname(K);
	packaging_state save = Functions__begin(iname_r);
	inter_symbol *a_s = LocalVariables__new_other_as_symbol(TL_IS_8630);
	inter_symbol *b_s = LocalVariables__new_other_as_symbol(TL_IS_8631);

	if (RTKindConstructors__is_nonstandard_enumeration(K)) {
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(RANDOM_ENUM_VAL_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindConstructors__instances_array_iname(K));
				EmitCode__val_symbol(K_value, a_s);
				EmitCode__val_symbol(K_value, b_s);
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, a_s);
					EmitCode__val_number(0);
				EmitCode__up();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, b_s);
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					int N = LiteralPatterns__finite_extent(K);
					if (N > 0) {
						EmitCode__inv(MINUS_BIP);
						EmitCode__down();
					}
					EmitCode__inv(RANDOM_BIP);
					EmitCode__down();
						if (N > 0) {
							EmitCode__val_number((inter_ti) N);
						} else if (Kinds__Behaviour__is_quasinumerical(K)) {
							EmitCode__val_iname(K_value, Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
						} else {
							EmitCode__val_number((inter_ti) RTKindConstructors__enumeration_size(K));
						}
					EmitCode__up();
					if (N > 0) {
							EmitCode__val_number(1);
						EmitCode__up();
					}
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, a_s);
				EmitCode__val_symbol(K_value, b_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, b_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		inter_symbol *smaller = NULL, *larger = NULL;

		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, a_s);
				EmitCode__val_symbol(K_value, b_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					smaller = b_s; larger = a_s;
					
{
#line 1253 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	EmitCode__inv(PLUS_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, smaller);
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
			EmitCode__inv(RANDOM_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
			EmitCode__up();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, larger);
					EmitCode__val_symbol(K_value, smaller);
				EmitCode__up();
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 1239 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(RETURN_BIP);
		EmitCode__down();
			smaller = a_s; larger = b_s;
			
{
#line 1253 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	EmitCode__inv(PLUS_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, smaller);
		EmitCode__inv(MODULO_BIP);
		EmitCode__down();
			EmitCode__inv(RANDOM_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
			EmitCode__up();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, larger);
					EmitCode__val_symbol(K_value, smaller);
				EmitCode__up();
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 1247 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		EmitCode__up();
	}
	Functions__end(save);

}
#line 935 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	if (KindConstructors__uses_block_values(kc)) {
		
{
#line 1321 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__create_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_CREATE_FN_MD_HL, iname);
	else internal_error("kind with block values but no create function");

}
#line 938 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1326 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__cast_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_CAST_FN_MD_HL, iname);

}
#line 939 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1330 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__copy_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_COPY_FN_MD_HL, iname);

}
#line 940 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1334 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__copy_short_block_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack,
		KIND_COPY_SHORT_BLOCK_FN_MD_HL, iname);

}
#line 941 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1339 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__quick_copy_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_QUICK_COPY_FN_MD_HL, iname);

}
#line 942 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1343 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__destroy_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_DESTROY_FN_MD_HL, iname);

}
#line 943 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1347 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__make_mutable_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_MAKE_MUTABLE_FN_MD_HL, iname);

}
#line 944 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1351 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__hash_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_HASH_FN_MD_HL, iname);

}
#line 945 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1355 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	int SB = Kinds__Behaviour__get_short_block_size(K);
	if (SB > 0) Hierarchy__apply_metadata_from_number(pack, KIND_SHORT_BLOCK_SIZE_MD_HL,
		(inter_ti) SB);

}
#line 946 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1360 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	int LB = Kinds__Behaviour__get_long_block_size(K);
	if (LB > 0) Hierarchy__apply_metadata_from_number(pack, KIND_LONG_BLOCK_SIZE_MD_HL,
		(inter_ti) LB);

}
#line 947 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1365 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__long_block_size_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_LONG_BLOCK_SIZE_FN_MD_HL, iname);

}
#line 948 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1369 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__serialise_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_SERIALISE_FN_MD_HL, iname);

}
#line 949 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1373 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__unserialise_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_UNSERIALISE_FN_MD_HL, iname);

}
#line 950 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	if ((RTKindConstructors__is_subkind_of_object(kc) == FALSE) &&
		(KindConstructors__is_definite(kc)) &&
		(KindConstructors__uses_signed_comparisons(kc) == FALSE)) {
		
{
#line 1377 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__comparison_fn_iname(K);
	if (iname) Hierarchy__apply_metadata_from_iname(pack, KIND_CMP_FN_MD_HL, iname);
	else internal_error("kind with no comparison function");

}
#line 955 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	if (Kinds__Behaviour__definite(K)) {
		
{
#line 1382 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__default_value_fn_iname(kc);
	Hierarchy__apply_metadata_from_iname(pack, KIND_MKDEF_FN_MD_HL, iname);

}
#line 958 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1386 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *default_value_fn_iname = RTKindConstructors__default_value_fn_iname(kc);
	packaging_state save = Functions__begin(default_value_fn_iname);
	inter_symbol *sk_s = LocalVariables__new_other_as_symbol(TL_IS_8633);
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		if (KindConstructors__uses_block_values(kc)) {
			inter_name *iname = Hierarchy__find(CREATEPV_HL);
			EmitCode__call(iname);
			EmitCode__down();
				EmitCode__val_symbol(K_value, sk_s);
			EmitCode__up();
		} else {
			if (RTKindConstructors__is_subkind_of_object(kc))
				EmitCode__val_false();
			else
				DefaultValues__val(Kinds__base_construction(kc),
					EMPTY_WORDING, "default value");
		}
	EmitCode__up();
	Functions__end(save);

}
#line 959 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	if (RTKindConstructors__is_subkind_of_object(kc) == FALSE) {
		
{
#line 1408 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *printing_rule_name =
		RTKindConstructors__printing_fn_iname(Kinds__base_construction(kc));
	if (printing_rule_name)
		Hierarchy__apply_metadata_from_iname(pack, KIND_PRINT_FN_MD_HL,
			printing_rule_name);

}
#line 962 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		if (Kinds__Behaviour__is_an_enumeration(K)) {
			
{
#line 1453 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *printing_rule_name = RTKindConstructors__printing_fn_iname(K);
	packaging_state save = Functions__begin(printing_rule_name);
	inter_symbol *value_s = LocalVariables__new_other_as_symbol(TL_IS_8636);

	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
		EmitCode__code();
		EmitCode__down();
			instance *I;
			LOOP_OVER_INSTANCES(I, K) {
				EmitCode__inv(CASE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, RTInstances__value_iname(I));
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(PRINT_BIP);
						EmitCode__down();
							TEMPORARY_TEXT(CT)
							wording NW = Instances__get_name_in_play(I, FALSE);
							LOOP_THROUGH_WORDING(k, NW) {
								TranscodeText__from_wide_string(CT, Lexer__word_raw_text(k), CT_RAW);
								if (k < Wordings__last_wn(NW)) WRITE_TO(CT, " ");
							}
							EmitCode__val_text(CT);
							DISCARD_TEXT(CT)
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			}
			EmitCode__inv(DEFAULT_BIP); 
			EmitCode__down();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						TEMPORARY_TEXT(DT)
						wording W = Kinds__Behaviour__get_name(K, FALSE);
						WRITE_TO(DT, "<illegal ");
						if (Wordings__nonempty(W)) WRITE_TO(DT, "%W", W);
						else WRITE_TO(DT, "value");
						WRITE_TO(DT, ">");
						EmitCode__val_text(DT);
						DISCARD_TEXT(DT)
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	Functions__end(save);

}
#line 964 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		}
		if ((Kinds__Behaviour__is_built_in(K) == FALSE) &&
			(Kinds__Behaviour__is_an_enumeration(K) == FALSE)) {
			if (Kinds__Behaviour__is_quasinumerical(K)) {
				
{
#line 1438 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *printing_rule_name = RTKindConstructors__printing_fn_iname(K);
	if (LiteralPatterns__list_of_literal_forms(K))
		RTLiteralPatterns__printing_routine(printing_rule_name,
			LiteralPatterns__list_of_literal_forms(K));
	else {
		packaging_state save = Functions__begin(printing_rule_name);
		inter_symbol *value_s = LocalVariables__new_other_as_symbol(TL_IS_8635);
		EmitCode__inv(PRINT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, value_s);
		EmitCode__up();
		Functions__end(save);
	}

}
#line 969 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
			} else {
				
{
#line 1420 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *printing_rule_name = RTKindConstructors__printing_fn_iname(K);
	packaging_state save = Functions__begin(printing_rule_name);
	inter_symbol *value_s = LocalVariables__new_other_as_symbol(TL_IS_8634);
	TEMPORARY_TEXT(C)
	WRITE_TO(C, "weak kind ID: %n\n", RTKindIDs__weak_iname(K));
	EmitCode__comment(C);
	DISCARD_TEXT(C)
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, value_s);
	EmitCode__up();
	Functions__end(save);

}
#line 971 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
			}
		}
	}
	if ((Kinds__Behaviour__is_object(K)) && (RTShowmeCommand__needed_for_kind(K))) {
		
{
#line 1506 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__showme_fn_iname(K);
	Hierarchy__apply_metadata_from_iname(RTKindConstructors__kind_package(K),
		KIND_SHOWME_MD_HL, iname);

}
#line 976 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1511 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	inter_name *iname = RTKindConstructors__showme_fn_iname(K);
	RTShowmeCommand__compile_kind_showme_fn(iname, K);

}
#line 977 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}

}
#line 749 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1530 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	
{
#line 1548 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (Kinds__Behaviour__is_subkind_of_object(K)) {
		wording W = Kinds__Behaviour__get_name(K, FALSE);
		if (Wordings__nonempty(W)) {
			TEMPORARY_TEXT(temp)
			WRITE_TO(temp, "kind_%N", Wordings__first_wn(W));
			if (DocReferences__validate_if_possible(temp))
				Kinds__Behaviour__set_documentation_reference(K, temp);
			DISCARD_TEXT(temp)
		}
	}
	text_stream *DR = Kinds__Behaviour__get_documentation_reference(K);
	if (Str__len(DR) > 0)
		Hierarchy__apply_metadata(pack, KIND_DOCUMENTATION_MD_HL, DR);

}
#line 1530 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	if (Kinds__is_proper_constructor(K)) {
		
{
#line 1566 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	TEMPORARY_TEXT(CONS)
	int i, a = KindConstructors__arity(Kinds__get_construct(K));
	if ((a == 2) &&
		(KindConstructors__variance(Kinds__get_construct(K), 0) ==
			KindConstructors__variance(Kinds__get_construct(K), 1)))
		a = 1;
	for (i=0; i<a; i++) {
		if (i > 0) WRITE_TO(CONS, ", ");
		if (KindConstructors__variance(Kinds__get_construct(K), i) > 0)
			WRITE_TO(CONS, "covariant");
		else
			WRITE_TO(CONS, "contravariant");
		if (a > 1) WRITE_TO(CONS, " in %c", 'K'+i);
	}
	Hierarchy__apply_metadata(pack, KIND_INDEX_VARIANCE_MD_HL, CONS);
	DISCARD_TEXT(CONS)

}
#line 1532 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	
{
#line 1584 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	Hierarchy__apply_metadata_from_number(pack, KIND_INDEX_PRIORITY_MD_HL,
		(inter_ti) Kinds__Behaviour__get_index_priority(K));

}
#line 1534 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 1588 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if ((RTKindConstructors__enumeration_size(K) == 0) &&
		(Kinds__Behaviour__indexed_grey_if_empty(K)))
		Hierarchy__apply_metadata_from_number(pack, KIND_SHADED_MD_HL, 1);

}
#line 1535 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 1593 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	TEMPORARY_TEXT(IDV)
	instance *I;
	LOOP_OVER_INSTANCES(I, K) {
		Instances__write_name(IDV, I);
		break;
	}
	if (Str__len(IDV) == 0) {
		text_stream *text = Kinds__Behaviour__get_index_default_value(K);
		if (Str__eq(text, TL_IS_8637))
			
{
#line 1616 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (LiteralPatterns__list_of_literal_forms(K))
		LiteralPatterns__index_value(IDV,
			LiteralPatterns__list_of_literal_forms(K), 0);
	else
		WRITE_TO(IDV, "--");

}
#line 1602 "inform7/runtime-module/Chapter 5/Kind Constructors.w"

		else if (Str__eq(text, TL_IS_8638))
			WRITE_TO(IDV, "--");
		else
			WRITE_TO(IDV, "%S", text);
	}
	Hierarchy__apply_metadata(pack, KIND_INDEX_DEFAULT_MD_HL, IDV);
	DISCARD_TEXT(IDV)

}
#line 1536 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	if ((Kinds__Behaviour__is_quasinumerical(K)) && (Kinds__is_intermediate(K) == FALSE)) {
		
{
#line 1623 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	TEMPORARY_TEXT(OUT)
	
{
#line 1633 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (Kinds__eq(K, K_number)) WRITE("1");
	else {
		text_stream *p = Kinds__Behaviour__get_index_minimum_value(K);
		if (Str__len(p) > 0) WRITE("%S", p);
		else LiteralPatterns__index_value(OUT,
			LiteralPatterns__list_of_literal_forms(K), 1);
	}

}
#line 1624 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	Hierarchy__apply_metadata(pack, MIN_VAL_INDEX_MD_HL, OUT);
	Str__clear(OUT);
	
{
#line 1642 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (Kinds__eq(K, K_number)) {
		if (TargetVMs__is_16_bit(Task__vm())) WRITE("32767");
		else WRITE("2147483647");
	} else {
		text_stream *p = Kinds__Behaviour__get_index_maximum_value(K);
		if (Str__len(p) > 0) WRITE("%S", p);
		else {
			if (TargetVMs__is_16_bit(Task__vm()))
				LiteralPatterns__index_value(OUT,
					LiteralPatterns__list_of_literal_forms(K), 32767);
			else
				LiteralPatterns__index_value(OUT,
					LiteralPatterns__list_of_literal_forms(K), 2147483647);
		}
	}

}
#line 1627 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	Hierarchy__apply_metadata(pack, MAX_VAL_INDEX_MD_HL, OUT);
	Str__clear(OUT);
	DISCARD_TEXT(OUT)

}
#line 1538 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		
{
#line 1659 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	TEMPORARY_TEXT(OUT)
	if (Kinds__Dimensions__dimensionless(K) == FALSE) {
		unit_sequence *deriv = Kinds__Behaviour__get_dimensional_form(K);
		Kinds__Dimensions__index_unit_sequence(OUT, deriv, TRUE);
	}
	Hierarchy__apply_metadata(pack, DIMENSIONS_INDEX_MD_HL, OUT);
	DISCARD_TEXT(OUT)

}
#line 1539 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	
{
#line 1668 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	if (LiteralPatterns__list_of_literal_forms(K)) {
		TEMPORARY_TEXT(LF)
		LiteralPatterns__index_all(LF, K);
		Hierarchy__apply_metadata(pack, KIND_INDEX_NOTATION_MD_HL, LF);
		DISCARD_TEXT(LF)
	}

}
#line 1541 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	
{
#line 1676 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	RTInferences__index(pack, KIND_BRIEF_INFERENCES_MD_HL, KindSubjects__from_kind(K), TRUE);
	RTInferences__index(pack, KIND_INFERENCES_MD_HL, KindSubjects__from_kind(K), FALSE);

}
#line 1542 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;

}
#line 750 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
	}
	RTKindConstructors__apply_multiplication_rule_metadata();
}

#line 1682 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__index_name(OUTPUT_STREAM, kind *K, int plural) {
	wording W = Kinds__Behaviour__get_name(K, plural);
	if (Wordings__nonempty(W)) {
		if (Kinds__is_proper_constructor(K)) {
			
{
#line 1694 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
	int length = Wordings__length(W), w1 = Wordings__first_wn(W), tinted = TRUE;
	int i, first_stroke = -1, last_stroke = -1;
	for (i=0; i<length; i++) {
		if (Lexer__word(w1+i) == STROKE_V) {
			if (first_stroke == -1) first_stroke = i;
			last_stroke = i;
		}
	}
	int from = 0, to = length-1;
	if (last_stroke >= 0) from = last_stroke+1; else tinted = FALSE;
	if (tinted) HTML__begin_span(OUT, TL_IS_8639);
	for (i=from; i<=to; i++) {
		int j, untinted = FALSE;
		for (j=0; j<first_stroke; j++)
			if (Lexer__word(w1+j) == Lexer__word(w1+i))
				untinted = TRUE;
		if (untinted) HTML__end_span(OUT);
		if (i>from) WRITE(" ");
		if (Lexer__word(w1+i) == CAPITAL_K_V) WRITE("K");
		else if (Lexer__word(w1+i) == CAPITAL_L_V) WRITE("L");
		else WRITE("%V", Lexer__word(w1+i));
		if (untinted) HTML__begin_span(OUT, TL_IS_8640);
	}
	if (tinted) HTML__end_span(OUT);

}
#line 1686 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
;
		} else {
			WRITE("%W", W);
		}
	}
}

#line 1723 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__apply_multiplication_rule_metadata(void) {
	kind *L, *R, *O;
	int wn;
	LOOP_OVER_MULTIPLICATIONS(L, R, O, wn) {
		package_request *pack = Hierarchy__completion_package(MULTIPLICATION_RULE_HAP);
		if (wn >= 0) Hierarchy__apply_metadata_from_number(pack, SET_AT_MD_HL, (inter_ti) wn);
		TEMPORARY_TEXT(OUT)
		WRITE_TO(OUT, "%u", L);
		Hierarchy__apply_metadata(pack, LEFT_OPERAND_MD_HL, OUT);
		Str__clear(OUT);
		WRITE_TO(OUT, "%u", R);
		Hierarchy__apply_metadata(pack, RIGHT_OPERAND_MD_HL, OUT);
		Str__clear(OUT);
		WRITE_TO(OUT, "%u", O);
		Hierarchy__apply_metadata(pack, RESULT_MD_HL, OUT);
		Str__clear(OUT);
		LiteralPatterns__index_benchmark_value(OUT, L);
		Hierarchy__apply_metadata(pack, LEFT_OPERAND_BM_MD_HL, OUT);
		Str__clear(OUT);
		LiteralPatterns__index_benchmark_value(OUT, R);
		Hierarchy__apply_metadata(pack, RIGHT_OPERAND_BM_MD_HL, OUT);
		Str__clear(OUT);
		LiteralPatterns__index_benchmark_value(OUT, O);
		Hierarchy__apply_metadata(pack, RESULT_BM_MD_HL, OUT);
		DISCARD_TEXT(OUT)
	}
}

#line 1759 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__compile_permissions(void) {
	kind_constructor *kc;
	LOOP_OVER(kc, kind_constructor) {
		if ((kc == CON_KIND_VARIABLE) || (kc == CON_INTERMEDIATE)) continue;
		RTKindConstructors__compile_permissions_r(kc);
	}
}

#line 1767 "inform7/runtime-module/Chapter 5/Kind Constructors.w"
void RTKindConstructors__compile_permissions_r(kind_constructor *kc) {
	if (kc->compilation_data.permissions_emitted) return;
	kc->compilation_data.permissions_emitted = TRUE;
	kind *K = Kinds__base_construction(kc);
	if (RTKindDeclarations__base_represented_in_Inter(K)) {
		kind *S = Latticework__super(K);
		if (S) RTKindConstructors__compile_permissions_r(Kinds__get_construct(S));
		RTPropertyPermissions__emit_kind_permissions(K);
		RTPropertyValues__compile_values_for_kind(K);
	}
}

#line 37 "inform7/runtime-module/Chapter 5/Kind IDs.w"
text_stream *RTKindIDs__identifier_for_weak_ID(kind_constructor *kc) {
	if (Str__len(kc->explicit_identifier) > 0) return kc->explicit_identifier;
	text_stream *invented = Str__new();
	WRITE_TO(invented, "WEAK_ID_%d", kc->allocation_id);
	return invented;
}

#line 44 "inform7/runtime-module/Chapter 5/Kind IDs.w"
inter_name *RTKindIDs__weak_iname(kind *K) {
	if (K == NULL) return RTKindConstructors__weak_ID_iname(CON_UNKNOWN);
	if (Kinds__Behaviour__is_subkind_of_object(K)) K = K_object;
	kind_constructor *con = Kinds__get_construct(K);
	inter_name *iname = RTKindConstructors__weak_ID_iname(con);
	if (iname) return iname;
	LOG("%u has no weak ID iname\n", K);
	internal_error("kind has no weak ID iname");
	return NULL;
}

#line 55 "inform7/runtime-module/Chapter 5/Kind IDs.w"
inter_name *RTKindIDs__weak_iname_of_constructor(kind_constructor *kc) {
	if (kc == NULL) return RTKindConstructors__weak_ID_iname(CON_UNKNOWN);
	if (Kinds__Behaviour__is_subkind_of_object(Kinds__base_construction(kc)))
		return RTKindIDs__weak_iname(K_object);
	return RTKindConstructors__weak_ID_iname(kc);
}

#line 66 "inform7/runtime-module/Chapter 5/Kind IDs.w"
void RTKindIDs__write_weak_identifier(OUTPUT_STREAM, kind *K) {
	WRITE("%n", RTKindIDs__weak_iname(K));
}

#line 70 "inform7/runtime-module/Chapter 5/Kind IDs.w"
void RTKindIDs__emit_weak_ID_as_val(kind *K) {
	EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K));
}

#line 132 "inform7/runtime-module/Chapter 5/Kind IDs.w"
void RTKindIDs__strong_ID_array_entry(kind *K) {
	runtime_kind_structure *rks = RTKindIDs__get_rks(K);
	if (rks) {
		EmitArrays__iname_entry(rks->rks_iname);
	} else {
		EmitArrays__iname_entry(RTKindIDs__weak_iname(K));
	}
}

#line 141 "inform7/runtime-module/Chapter 5/Kind IDs.w"
void RTKindIDs__emit_strong_ID_as_val(kind *K) {
	runtime_kind_structure *rks = RTKindIDs__get_rks(K);
	if (rks) {
		EmitCode__val_iname(K_value, rks->rks_iname);
	} else {
		RTKindIDs__emit_weak_ID_as_val(K);
	}
}

#line 150 "inform7/runtime-module/Chapter 5/Kind IDs.w"
void RTKindIDs__define_constant_as_strong_id(inter_name *iname, kind *K) {
	runtime_kind_structure *rks = RTKindIDs__get_rks(K);
	if (rks) {
		Emit__iname_constant(iname, K_value, rks->rks_iname);
		return;
	}
	Emit__iname_constant(iname, K_value, RTKindIDs__weak_iname(K));
}

#line 171 "inform7/runtime-module/Chapter 5/Kind IDs.w"
runtime_kind_structure *RTKindIDs__get_rks(kind *K) {
	runtime_kind_structure *rks = NULL;
	if (K) {
		int arity = Kinds__arity_of_constructor(K);
		if (arity > 0) {
			if (Kinds__get_construct(K) != CON_TUPLE_ENTRY)
				
{
#line 204 "inform7/runtime-module/Chapter 5/Kind IDs.w"
	LOOP_OVER(rks, runtime_kind_structure)
		if (Kinds__eq(K, rks->kind_described))
			break;
	if (rks == NULL) 
{
#line 214 "inform7/runtime-module/Chapter 5/Kind IDs.w"
	rks = CREATE(runtime_kind_structure);
	rks->kind_described = K;
	rks->make_default = FALSE;
	rks->default_requested_here = NULL;
	rks->rks_package = Hierarchy__local_package(DERIVED_KIND_HAP);
	TEMPORARY_TEXT(TEMP)
	Kinds__Textual__write(TEMP, K);
	wording W = Feeds__feed_text(TEMP);
	rks->rks_iname = Hierarchy__make_iname_with_memo(DK_KIND_HL, rks->rks_package, W);
	DISCARD_TEXT(TEMP)
	rks->default_created = FALSE;
	rks->rks_dv_iname = NULL;

}
#line 207 "inform7/runtime-module/Chapter 5/Kind IDs.w"
;

}
#line 177 "inform7/runtime-module/Chapter 5/Kind IDs.w"
;
			switch (arity) {
				case 1: {
					kind *k = Kinds__unary_construction_material(K);
					RTKindIDs__get_rks(k);
					break;
				}
				case 2: {
					kind *k = NULL, *l = NULL;
					Kinds__binary_construction_material(K, &k, &l);
					RTKindIDs__get_rks(k);
					RTKindIDs__get_rks(l);
					break;
				}
			}
		}
	}
	return rks;
}

#line 231 "inform7/runtime-module/Chapter 5/Kind IDs.w"
inter_name *RTKindIDs__default_value_from_rks(runtime_kind_structure *rks) {
	if (rks) {
		rks->make_default = TRUE;
		if (rks->default_requested_here == NULL)
			rks->default_requested_here = current_sentence;
		if (rks->rks_dv_iname == NULL)
			rks->rks_dv_iname =
				Hierarchy__make_iname_in(DK_DEFAULT_VALUE_HL, rks->rks_package);
		return rks->rks_dv_iname;
	}
	return NULL;
}

#line 256 "inform7/runtime-module/Chapter 5/Kind IDs.w"
void RTKindIDs__compile_structures(void) {
	runtime_kind_structure *rks;
	LOOP_OVER(rks, runtime_kind_structure) {
		kind *K = rks->kind_described;
		
{
#line 266 "inform7/runtime-module/Chapter 5/Kind IDs.w"
	packaging_state save = EmitArrays__begin_word(rks->rks_iname, K_value);
	EmitArrays__iname_entry(RTKindIDs__weak_iname(K));
	
{
#line 272 "inform7/runtime-module/Chapter 5/Kind IDs.w"
	int arity = Kinds__arity_of_constructor(K);
	if (Kinds__get_construct(K) == CON_phrase) {
		arity--;
		kind *X = NULL, *result = NULL;
		Kinds__binary_construction_material(K, &X, &result);
		
{
#line 305 "inform7/runtime-module/Chapter 5/Kind IDs.w"
	while (Kinds__get_construct(X) == CON_TUPLE_ENTRY) {
		arity++;
		Kinds__binary_construction_material(X, NULL, &X);
	}
	EmitArrays__numeric_entry((inter_ti) arity);
	X = Kinds__unary_construction_material(K);
	while (Kinds__get_construct(X) == CON_TUPLE_ENTRY) {
		arity++;
		kind *term = NULL;
		Kinds__binary_construction_material(X, &term, &X);
		RTKindIDs__strong_ID_array_entry(term);
	}

}
#line 277 "inform7/runtime-module/Chapter 5/Kind IDs.w"
;
		RTKindIDs__strong_ID_array_entry(result);
	} else if (Kinds__get_construct(K) == CON_combination) {
		arity--;
		kind *X = Kinds__unary_construction_material(K);
		
{
#line 305 "inform7/runtime-module/Chapter 5/Kind IDs.w"
	while (Kinds__get_construct(X) == CON_TUPLE_ENTRY) {
		arity++;
		Kinds__binary_construction_material(X, NULL, &X);
	}
	EmitArrays__numeric_entry((inter_ti) arity);
	X = Kinds__unary_construction_material(K);
	while (Kinds__get_construct(X) == CON_TUPLE_ENTRY) {
		arity++;
		kind *term = NULL;
		Kinds__binary_construction_material(X, &term, &X);
		RTKindIDs__strong_ID_array_entry(term);
	}

}
#line 282 "inform7/runtime-module/Chapter 5/Kind IDs.w"
;
	} else {
		
{
#line 288 "inform7/runtime-module/Chapter 5/Kind IDs.w"
	EmitArrays__numeric_entry((inter_ti) arity);
	switch (arity) {
		case 1: {
			kind *X = Kinds__unary_construction_material(K);
			RTKindIDs__strong_ID_array_entry(X);
			break;
		}
		case 2: {
			kind *X = NULL, *Y = NULL;
			Kinds__binary_construction_material(K, &X, &Y);
			RTKindIDs__strong_ID_array_entry(X);
			RTKindIDs__strong_ID_array_entry(Y);
			break;
		}
	}

}
#line 284 "inform7/runtime-module/Chapter 5/Kind IDs.w"
;
	}

}
#line 268 "inform7/runtime-module/Chapter 5/Kind IDs.w"
;
	EmitArrays__end(save);

}
#line 260 "inform7/runtime-module/Chapter 5/Kind IDs.w"
;
	}
	
{
#line 319 "inform7/runtime-module/Chapter 5/Kind IDs.w"
	runtime_kind_structure *rks;
	LOOP_OVER(rks, runtime_kind_structure) {
		inter_name *md_iname = Hierarchy__make_iname_in(DK_NEEDED_MD_HL,
			rks->rks_package);
		if (rks->make_default) {
			Emit__numeric_constant(md_iname, (inter_ti) 1);
		} else {
			Emit__numeric_constant(md_iname, (inter_ti) 0);
		}
		Emit__iname_constant(Hierarchy__make_iname_in(DK_STRONG_ID_HL,
			rks->rks_package), K_value, rks->rks_iname);
	}

}
#line 262 "inform7/runtime-module/Chapter 5/Kind IDs.w"
;
}

#line 353 "inform7/runtime-module/Chapter 5/Kind IDs.w"
int RTKindIDs__emit_element_of_condition(inference_subject_family *family,
	inference_subject *subj, inter_symbol *t0_s) {
	kind *K = KindSubjects__to_kind(subj);
	if (Kinds__Behaviour__is_subkind_of_object(K)) {
		EmitCode__inv(OFCLASS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, t0_s);
			EmitCode__val_iname(K_value, RTKindDeclarations__iname(K));
		EmitCode__up();
		return TRUE;
	}
	if (Kinds__eq(K, K_object)) {
		EmitCode__val_symbol(K_value, t0_s);
		return TRUE;
	}
	return FALSE;
}

#line 24 "inform7/runtime-module/Chapter 5/Actions.w"
action_compilation_data RTActions__new_data(wording W) {
	action_compilation_data acd;
	acd.metadata_name = W;
	acd.translated = FALSE;
	acd.translated_name = NULL;
	acd.an_double_sharp_iname = NULL;
	acd.an_base_iname = NULL;
	acd.an_processing_fn_iname = NULL;
	acd.an_package = NULL;
	acd.variables_id = NULL;
	acd.where_created = current_sentence;
	acd.designers_specification = NULL;
	acd.an_specification_text_word = -1;
	return acd;
}

#line 43 "inform7/runtime-module/Chapter 5/Actions.w"
package_request *RTActions__package(action_name *an) {
	if (an->compilation_data.an_package == NULL)
		an->compilation_data.an_package =
			Hierarchy__local_package_to(ACTIONS_HAP, an->compilation_data.where_created);
	return an->compilation_data.an_package;
}

#line 53 "inform7/runtime-module/Chapter 5/Actions.w"
inter_name *RTActions__variables_id(action_name *an) {
	if (an->compilation_data.variables_id == NULL)
		an->compilation_data.variables_id =
			Hierarchy__make_iname_in(ACTION_SHV_ID_HL, RTActions__package(an));
	return an->compilation_data.variables_id;
}

#line 63 "inform7/runtime-module/Chapter 5/Actions.w"
inter_name *RTActions__base_iname(action_name *an) {
	if (an->compilation_data.an_base_iname == NULL) {
		if (waiting_action == an)
			an->compilation_data.an_base_iname =
				Hierarchy__make_iname_in(WAIT_HL, RTActions__package(an));
		else if (Str__len(an->compilation_data.translated_name) > 0)
			an->compilation_data.an_base_iname =
				Hierarchy__make_iname_with_specific_translation(TRANSLATED_BASE_NAME_HL,
					an->compilation_data.translated_name, RTActions__package(an));
		else
			an->compilation_data.an_base_iname =
				Hierarchy__make_iname_with_shorter_memo_and_value(ACTION_BASE_NAME_HL,
					RTActions__package(an), ActionNameNames__tensed(an, IS_TENSE),
					an->allocation_id);
	}
	return an->compilation_data.an_base_iname;
}

#line 87 "inform7/runtime-module/Chapter 5/Actions.w"
void RTActions__translate(action_name *an, wording W) {
	if (an->compilation_data.translated) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatesActionAlready),
			"this action has already been translated",
			"so there must be some duplication somewhere.");
		return;
	}
	if (an->compilation_data.an_base_iname)
		internal_error("too late for action base name translation");
	an->compilation_data.translated = TRUE;
	an->compilation_data.translated_name = Str__new();
	WRITE_TO(an->compilation_data.translated_name, "%N", Wordings__first_wn(W));
	LOGIF(ACTION_CREATIONS, "Translated action: $l as %W\n", an, W);
}

#line 103 "inform7/runtime-module/Chapter 5/Actions.w"
text_stream *RTActions__identifier(action_name *an) {
	return InterNames__to_text(RTActions__base_iname(an));
}

#line 111 "inform7/runtime-module/Chapter 5/Actions.w"
inter_name *RTActions__double_sharp(action_name *an) {
	if (an->compilation_data.an_double_sharp_iname == NULL)
		an->compilation_data.an_double_sharp_iname =
			Hierarchy__derive_iname_in(DOUBLE_SHARP_NAME_HL,
				RTActions__base_iname(an), RTActions__package(an));
	return an->compilation_data.an_double_sharp_iname;
}

#line 126 "inform7/runtime-module/Chapter 5/Actions.w"
inter_name *RTActions__Sub(action_name *an) {
	if (an->compilation_data.an_processing_fn_iname == NULL) {
		an->compilation_data.an_processing_fn_iname =
			Hierarchy__derive_iname_in(PERFORM_FN_HL,
				RTActions__base_iname(an), RTActions__package(an));
		Hierarchy__make_available(an->compilation_data.an_processing_fn_iname);
	}
	return an->compilation_data.an_processing_fn_iname;
}

#line 136 "inform7/runtime-module/Chapter 5/Actions.w"
void RTActions__actions_set_specification_text(action_name *an, int wn) {
	an->compilation_data.an_specification_text_word = wn;
}

#line 143 "inform7/runtime-module/Chapter 5/Actions.w"
void RTActions__compile(void) {
	action_name *an;
	LOOP_OVER(an, action_name) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "action %W", an->compilation_data.metadata_name);
		Sequence__queue(&RTActions__compilation_agent, STORE_POINTER_action_name(an), desc);
	}
}

#line 152 "inform7/runtime-module/Chapter 5/Actions.w"
void RTActions__compilation_agent(compilation_subtask *t) {
	action_name *an = RETRIEVE_POINTER_action_name(t->data);
	package_request *pack = RTActions__package(an);
	
{
#line 165 "inform7/runtime-module/Chapter 5/Actions.w"
	inter_name *iname = Hierarchy__make_iname_in(ACTION_ID_HL, pack);
	Emit__numeric_constant(iname, 0); 

}
#line 155 "inform7/runtime-module/Chapter 5/Actions.w"
;
	
{
#line 169 "inform7/runtime-module/Chapter 5/Actions.w"
	inter_name *ds_iname = RTActions__double_sharp(an);
	Emit__unchecked_numeric_constant(ds_iname, (inter_ti) an->allocation_id);
	Hierarchy__make_available(ds_iname);

}
#line 156 "inform7/runtime-module/Chapter 5/Actions.w"
;
	
{
#line 174 "inform7/runtime-module/Chapter 5/Actions.w"
	Hierarchy__apply_metadata_from_wording(pack, ACTION_NAME_MD_HL,
		an->compilation_data.metadata_name);
	Hierarchy__apply_metadata_from_raw_wording(pack, ACTION_PAST_NAME_MD_HL,
		an->naming_data.past_name);
	Hierarchy__apply_metadata_from_number(pack, ACTION_AT_MD_HL,
		(inter_ti) Wordings__first_wn(an->compilation_data.metadata_name));
	Emit__numeric_constant(RTActions__variables_id(an), 0);
	if (Str__get_first_char(RTActions__identifier(an)) == '_')
		Hierarchy__apply_metadata_from_number(pack, NO_CODING_MD_HL, 1);
	inter_name *dsc = Hierarchy__make_iname_in(ACTION_DSHARP_MD_HL, pack);
	Emit__iname_constant(dsc, K_value, RTActions__double_sharp(an));
	Hierarchy__apply_metadata_from_number(pack,
		OUT_OF_WORLD_MD_HL, (inter_ti) ActionSemantics__is_out_of_world(an));
	Hierarchy__apply_metadata_from_number(pack,
		REQUIRES_LIGHT_MD_HL, (inter_ti) ActionSemantics__requires_light(an));
	Hierarchy__apply_metadata_from_number(pack,
		CAN_HAVE_NOUN_MD_HL, (inter_ti) ActionSemantics__can_have_noun(an));
	Hierarchy__apply_metadata_from_number(pack,
		CAN_HAVE_SECOND_MD_HL, (inter_ti) ActionSemantics__can_have_second(an));
	Hierarchy__apply_metadata_from_number(pack,
		NOUN_ACCESS_MD_HL, (inter_ti) ActionSemantics__noun_access(an));
	Hierarchy__apply_metadata_from_number(pack,
		SECOND_ACCESS_MD_HL, (inter_ti) ActionSemantics__second_access(an));
	inter_name *kn_iname = Hierarchy__make_iname_in(NOUN_KIND_MD_HL, pack);
	RTKindIDs__define_constant_as_strong_id(kn_iname, ActionSemantics__kind_of_noun(an));
	inter_name *ks_iname = Hierarchy__make_iname_in(SECOND_KIND_MD_HL, pack);
	RTKindIDs__define_constant_as_strong_id(ks_iname, ActionSemantics__kind_of_second(an));
	wording SW = Node__get_text(an->compilation_data.designers_specification);
	if (Wordings__nonempty(SW))
		Hierarchy__apply_metadata_from_wording(pack, ACTION_SPECIFICATION_MD_HL, SW);
	if (an->compilation_data.an_specification_text_word >= 0)
		Hierarchy__apply_metadata_from_wording(pack, ACTION_DESCRIPTION_MD_HL,
			Wordings__one_word(an->compilation_data.an_specification_text_word));

	heading *definition_area = Headings__of_wording(ActionNameNames__tensed(an, IS_TENSE));
	inform_extension *this_extension =
		Headings__get_extension_containing(definition_area);
	if (this_extension == NULL) {
		Hierarchy__apply_metadata(pack,
			ACTION_INDEX_HEADING_MD_HL, TL_IS_8641);
	} else if (Extensions__is_standard(this_extension)) {
		TEMPORARY_TEXT(credit)
		WRITE_TO(credit, "From the extension ");
		Extensions__write_name_to_file(this_extension, credit);
		Hierarchy__apply_metadata(pack, ACTION_INDEX_HEADING_MD_HL, credit);
		DISCARD_TEXT(credit)
	} else {
		TEMPORARY_TEXT(credit)
		WRITE_TO(credit, "From the extension ");
		Extensions__write_name_to_file(this_extension, credit);
		WRITE_TO(credit, " by ");
		Extensions__write_author_to_file(this_extension, credit);
		Hierarchy__apply_metadata(pack, ACTION_INDEX_HEADING_MD_HL, credit);
		DISCARD_TEXT(credit)
	}
	TEMPORARY_TEXT(subh)
	wording W = Headings__get_text(definition_area);
	if ((this_extension) && (Extensions__is_standard(this_extension) == FALSE)) {
		WRITE_TO(subh, "Miscellaneous");
	} else if (Wordings__nonempty(W)) {
		RTPhrasebook__index_definition_area(subh, W, TRUE);
	} else {
		WRITE_TO(subh, "New actions");
	}
	Hierarchy__apply_metadata(pack, ACTION_INDEX_SUBHEADING_MD_HL, subh);
	DISCARD_TEXT(subh)

	TEMPORARY_TEXT(disp)
	int j = Wordings__first_wn(ActionNameNames__tensed(an, IS_TENSE));
	int somethings = 0;
	while (j <= Wordings__last_wn(ActionNameNames__tensed(an, IS_TENSE))) {
		if (Preform__parse_nt_against_word_range(object_pronoun_NTM, Wordings__one_word(j), NULL, NULL)) {
			RTActions__print_something(disp, an, somethings++);
		} else {
			WRITE_TO(disp, "%+W ", Wordings__one_word(j));
		}
		j++;
	}
	if (somethings < ActionSemantics__max_parameters(an))
		RTActions__print_something(disp, an, somethings++);
	Hierarchy__apply_metadata(pack, ACTION_DISPLAY_NAME_MD_HL, disp);
	DISCARD_TEXT(disp)

	RTActions__write_shared_variable_metadata(pack, an->action_variables);

	Hierarchy__apply_metadata_from_iname(pack, ACTION_CHECK_MD_HL,
		RTRulebooks__id_iname(an->check_rules));
	Hierarchy__apply_metadata_from_iname(pack, ACTION_CARRY_OUT_MD_HL,
		RTRulebooks__id_iname(an->carry_out_rules));
	Hierarchy__apply_metadata_from_iname(pack, ACTION_REPORT_MD_HL,
		RTRulebooks__id_iname(an->report_rules));

}
#line 157 "inform7/runtime-module/Chapter 5/Actions.w"
;
	if (SharedVariables__set_empty(an->action_variables) == FALSE)
		
{
#line 267 "inform7/runtime-module/Chapter 5/Actions.w"
	inter_name *iname = Hierarchy__make_iname_in(ACTION_STV_CREATOR_FN_HL, pack);
	RTSharedVariables__compile_creator_fn(an->action_variables, iname);
	inter_name *vc = Hierarchy__make_iname_in(ACTION_VARC_MD_HL, pack);
	Emit__iname_constant(vc, K_value, iname);

}
#line 159 "inform7/runtime-module/Chapter 5/Actions.w"
;
	
{
#line 277 "inform7/runtime-module/Chapter 5/Actions.w"
	packaging_state save = Functions__begin(RTActions__Sub(an));
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		inter_name *generic_iname = Hierarchy__find(GENERICVERBSUB_HL);
		EmitCode__call(generic_iname);
		EmitCode__down();
			EmitCode__val_iname(K_value, RTRulebooks__id_iname(an->check_rules));
			EmitCode__val_iname(K_value, RTRulebooks__id_iname(an->carry_out_rules));
			EmitCode__val_iname(K_value, RTRulebooks__id_iname(an->report_rules));
		EmitCode__up();
	EmitCode__up();
	Functions__end(save);

}
#line 160 "inform7/runtime-module/Chapter 5/Actions.w"
;
	
{
#line 295 "inform7/runtime-module/Chapter 5/Actions.w"
	inter_name *iname = Hierarchy__derive_iname_in(DEBUG_ACTION_FN_HL,
		RTActions__base_iname(an), pack);
	Hierarchy__apply_metadata_from_iname(pack, DEBUG_ACTION_MD_HL, iname);
	packaging_state save = Functions__begin(iname);
	inter_symbol *n_s = LocalVariables__new_other_as_symbol(TL_IS_8642);
	inter_symbol *s_s = LocalVariables__new_other_as_symbol(TL_IS_8643);
	inter_symbol *for_say_s = LocalVariables__new_other_as_symbol(TL_IS_8644);

	int j = Wordings__first_wn(ActionNameNames__tensed(an, IS_TENSE)),
		j0 = -1, somethings = 0, clc = 0;
	while (j <= Wordings__last_wn(ActionNameNames__tensed(an, IS_TENSE))) {
		if (Preform__parse_nt_against_word_range(object_pronoun_NTM, Wordings__one_word(j), NULL, NULL)) {
			if (j0 >= 0) {
				
{
#line 375 "inform7/runtime-module/Chapter 5/Actions.w"
	if (clc++ > 0) {
		EmitCode__inv(PRINT_BIP);
		EmitCode__down();
			EmitCode__val_text(TL_IS_8646);
		EmitCode__up();
	}

}
#line 308 "inform7/runtime-module/Chapter 5/Actions.w"
;

				TEMPORARY_TEXT(AT)
				RTActions__print_action_text_to(Wordings__new(j0, j-1),
					Wordings__first_wn(ActionNameNames__tensed(an, IS_TENSE)), AT);
				EmitCode__inv(PRINT_BIP);
				EmitCode__down();
					EmitCode__val_text(AT);
				EmitCode__up();
				DISCARD_TEXT(AT)

				j0 = -1;
			}
			
{
#line 375 "inform7/runtime-module/Chapter 5/Actions.w"
	if (clc++ > 0) {
		EmitCode__inv(PRINT_BIP);
		EmitCode__down();
			EmitCode__val_text(TL_IS_8646);
		EmitCode__up();
	}

}
#line 321 "inform7/runtime-module/Chapter 5/Actions.w"
;
			EmitCode__inv(IFELSE_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, for_say_s);
					EmitCode__val_number(2);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8645);
					EmitCode__up();
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					RTActions__print_noun_or_second(an, somethings++, n_s, s_s);
				EmitCode__up();
			EmitCode__up();
		} else {
			if (j0<0) j0 = j;
		}
		j++;
	}
	if (j0 >= 0) {
		
{
#line 375 "inform7/runtime-module/Chapter 5/Actions.w"
	if (clc++ > 0) {
		EmitCode__inv(PRINT_BIP);
		EmitCode__down();
			EmitCode__val_text(TL_IS_8646);
		EmitCode__up();
	}

}
#line 347 "inform7/runtime-module/Chapter 5/Actions.w"
;
		TEMPORARY_TEXT(AT)
		RTActions__print_action_text_to(Wordings__new(j0, j-1),
			Wordings__first_wn(ActionNameNames__tensed(an, IS_TENSE)), AT);
		EmitCode__inv(PRINT_BIP);
		EmitCode__down();
			EmitCode__val_text(AT);
		EmitCode__up();
		DISCARD_TEXT(AT)
	}
	if (somethings < ActionSemantics__max_parameters(an)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, for_say_s);
				EmitCode__val_number(2);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				
{
#line 375 "inform7/runtime-module/Chapter 5/Actions.w"
	if (clc++ > 0) {
		EmitCode__inv(PRINT_BIP);
		EmitCode__down();
			EmitCode__val_text(TL_IS_8646);
		EmitCode__up();
	}

}
#line 367 "inform7/runtime-module/Chapter 5/Actions.w"
;
				RTActions__print_noun_or_second(an, somethings++, n_s, s_s);
			EmitCode__up();
		EmitCode__up();
	}
	Functions__end(save);

}
#line 161 "inform7/runtime-module/Chapter 5/Actions.w"
;
}

#line 385 "inform7/runtime-module/Chapter 5/Actions.w"
void RTActions__print_action_text_to(wording W, int start, OUTPUT_STREAM) {
	if (Wordings__first_wn(W) == start) {
		WRITE("%W", Wordings__first_word(W));
		W = Wordings__trim_first_word(W);
		if (Wordings__empty(W)) return;
		WRITE(" ");
	}
	WRITE("%+W", W);
}

#line 395 "inform7/runtime-module/Chapter 5/Actions.w"
void RTActions__print_noun_or_second(action_name *an, int n, inter_symbol *n_s, inter_symbol *s_s) {
	kind *K = (n == 0)?ActionSemantics__kind_of_noun(an):ActionSemantics__kind_of_second(an);
	inter_symbol *var = (n == 0)?n_s:s_s;
	inter_name *pfn = RTKindConstructors__printing_fn_iname(K);
	if (Kinds__Behaviour__is_object(K))
		pfn = Hierarchy__find(DA_NAME_HL);
	else
		var = InterNames__to_symbol(Hierarchy__find(PARSED_NUMBER_HL));
	EmitCode__inv(INDIRECT1V_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, pfn);
		if ((K_understanding) && (Kinds__eq(K, K_understanding))) {
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__inv(TIMES_BIP);
				EmitCode__down();
					EmitCode__val_number(100);
					EmitCode__val_iname(K_number, Hierarchy__find(CONSULT_FROM_HL));
				EmitCode__up();
				EmitCode__val_iname(K_number, Hierarchy__find(CONSULT_WORDS_HL));
			EmitCode__up();
		} else {
			EmitCode__val_symbol(K_value, var);
		}
	EmitCode__up();
}

#line 422 "inform7/runtime-module/Chapter 5/Actions.w"
void RTActions__print_something(OUTPUT_STREAM, action_name *an, int argc) {
	kind *K = NULL; 
	HTML__begin_span(OUT, TL_IS_8647);
	if (argc == 0) K = ActionSemantics__kind_of_noun(an);
	if (argc == 1) K = ActionSemantics__kind_of_second(an);
	if (Kinds__Behaviour__is_object(K)) WRITE("something");
	else if ((K_understanding) && (Kinds__eq(K, K_understanding))) WRITE("some text");
	else Kinds__Textual__write(OUT, K);
	HTML__end_span(OUT);
	WRITE(" ");
}

#line 434 "inform7/runtime-module/Chapter 5/Actions.w"
void RTActions__write_shared_variable_metadata(package_request *R, shared_variable_set *set) {
	shared_variable *shv;
	LOOP_OVER_LINKED_LIST(shv, shared_variable, set->variables) {
		nonlocal_variable *nlv = SharedVariables__get_variable(shv);
		package_request *sv = Hierarchy__package_within(ACTION_VARIABLES_HAP, R);

		Hierarchy__apply_metadata_from_raw_wording(sv, ACTION_VAR_NAME_MD_HL, nlv->name);
		Hierarchy__apply_metadata_from_number(sv, ACTION_VAR_AT_MD_HL,
			(inter_ti) Wordings__first_wn(nlv->name));
		if (Wordings__nonempty(nlv->var_documentation_symbol)) {
			TEMPORARY_TEXT(ixt)
			WRITE_TO(ixt, "%+W", Wordings__one_word(Wordings__first_wn(nlv->var_documentation_symbol)));
			Hierarchy__apply_metadata(sv, ACTION_VAR_DOCUMENTATION_MD_HL, ixt);
			DISCARD_TEXT(ixt)
		}
		TEMPORARY_TEXT(vk)
		Kinds__Textual__write(vk, nlv->nlv_kind);
		Hierarchy__apply_metadata(sv, ACTION_VAR_KIND_MD_HL, vk);
		DISCARD_TEXT(vk)
	}
}

#line 16 "inform7/runtime-module/Chapter 5/Named Action Patterns.w"
nap_compilation_data RTNamedActionPatterns__new(named_action_pattern *nap) {
	nap_compilation_data ncd;
	ncd.nap_package = NULL;
	ncd.test_fn_iname = NULL;
	ncd.where_created = current_sentence;
	return ncd;
}

#line 28 "inform7/runtime-module/Chapter 5/Named Action Patterns.w"
package_request *RTNamedActionPatterns__package(named_action_pattern *nap) {
	if (nap->compilation_data.nap_package == NULL)
		nap->compilation_data.nap_package =
			Hierarchy__local_package_to(NAMED_ACTION_PATTERNS_HAP,
				nap->compilation_data.where_created);
	return nap->compilation_data.nap_package;
}

#line 36 "inform7/runtime-module/Chapter 5/Named Action Patterns.w"
inter_name *RTNamedActionPatterns__test_fn_iname(named_action_pattern *nap) {
	if (nap->compilation_data.test_fn_iname == NULL)
		nap->compilation_data.test_fn_iname =
			Hierarchy__make_iname_in(NAP_FN_HL, RTNamedActionPatterns__package(nap));
	return nap->compilation_data.test_fn_iname;
}

#line 46 "inform7/runtime-module/Chapter 5/Named Action Patterns.w"
void RTNamedActionPatterns__compile(void) {
	named_action_pattern *nap;
	LOOP_OVER(nap, named_action_pattern) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "named action pattern %W", nap->text_of_declaration);
		Sequence__queue(&RTNamedActionPatterns__compilation_agent,
			STORE_POINTER_named_action_pattern(nap), desc);
	}
}

#line 56 "inform7/runtime-module/Chapter 5/Named Action Patterns.w"
void RTNamedActionPatterns__compilation_agent(compilation_subtask *t) {
	named_action_pattern *nap = RETRIEVE_POINTER_named_action_pattern(t->data);
	packaging_state save = Functions__begin(RTNamedActionPatterns__test_fn_iname(nap));
	named_action_pattern_entry *nape;
	LOOP_OVER_LINKED_LIST(nape, named_action_pattern_entry, nap->patterns) {
		action_pattern *ap = nape->behaviour;
		current_sentence = nape->where_decided;
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			RTActionPatterns__compile_pattern_match_actorless(ap);
			EmitCode__code();
			EmitCode__down();
				EmitCode__rtrue();
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__rfalse();
	Functions__end(save);
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%+W", Nouns__nominative_singular(nap->as_noun));
	Hierarchy__apply_metadata(RTNamedActionPatterns__package(nap), NAP_NAME_MD_HL, T);
	DISCARD_TEXT(T)
	Hierarchy__apply_metadata_from_number(RTNamedActionPatterns__package(nap),
		NAP_AT_MD_HL, (inter_ti) Wordings__first_wn(nap->text_of_declaration));
	LOOP_OVER_LINKED_LIST(nape, named_action_pattern_entry, nap->patterns) {
		action_pattern *ap = nape->behaviour;
		package_request *R =
			Hierarchy__package_within(NAMED_ACTION_ENTRIES_HAP,
				RTNamedActionPatterns__package(nap));
		TEMPORARY_TEXT(T)
		WRITE_TO(T, "%+W", ap->text_of_pattern);
		Hierarchy__apply_metadata(R, NAPE_TEXT_MD_HL, T);
		DISCARD_TEXT(T)
		Hierarchy__apply_metadata_from_number(R, NAPE_AT_MD_HL,
			(inter_ti) Wordings__first_wn(ap->text_of_pattern));
	}
}

#line 16 "inform7/runtime-module/Chapter 5/Test Scripts.w"
test_scenario_compilation_data RTTestCommand__new_compilation_data(test_scenario *test) {
	test_scenario_compilation_data tscd;
	tscd.ts_package = NULL;
	tscd.text_iname = NULL;
	tscd.req_iname = NULL;
	return tscd;
}

#line 27 "inform7/runtime-module/Chapter 5/Test Scripts.w"
package_request *RTTestCommand__package(test_scenario *test) {
	if (test->compilation_data.ts_package == NULL)
		test->compilation_data.ts_package =
			Hierarchy__local_package_to(TESTS_HAP, test->sentence_test_declared_at);
	return test->compilation_data.ts_package;
}

#line 34 "inform7/runtime-module/Chapter 5/Test Scripts.w"
inter_name *RTTestCommand__text_iname(test_scenario *test) {
	if (test->compilation_data.text_iname == NULL)
		test->compilation_data.text_iname =
			Hierarchy__make_iname_in(SCRIPT_HL, RTTestCommand__package(test));
	return test->compilation_data.text_iname;
}

#line 41 "inform7/runtime-module/Chapter 5/Test Scripts.w"
inter_name *RTTestCommand__req_iname(test_scenario *test) {
	if (test->compilation_data.req_iname == NULL)
		test->compilation_data.req_iname =
			Hierarchy__make_iname_in(REQUIREMENTS_HL, RTTestCommand__package(test));
	return test->compilation_data.req_iname;
}

#line 51 "inform7/runtime-module/Chapter 5/Test Scripts.w"
void RTTestCommand__compile(void) {
	test_scenario *test;
	LOOP_OVER(test, test_scenario) {
		text_stream *desc = Str__new();
		WRITE_TO(desc, "test scenario '%W'", test->name);
		Sequence__queue(&RTTestCommand__compilation_agent,
			STORE_POINTER_test_scenario(test), desc);
	}
}

#line 64 "inform7/runtime-module/Chapter 5/Test Scripts.w"
void RTTestCommand__compilation_agent(compilation_subtask *t) {
	test_scenario *test = RETRIEVE_POINTER_test_scenario(t->data);
	Hierarchy__apply_metadata_from_wording(RTTestCommand__package(test),
		TEST_NAME_MD_HL, test->name);
	int l = 0;
	text_stream *p = test->text_of_script;
	for (int i=0, L = Str__len(p); i<L; i++, l++)
		if (Str__includes_wide_string_at(p, U"[']", i))
			l -= 2;
	Hierarchy__apply_metadata_from_number(RTTestCommand__package(test),
		TEST_LENGTH_MD_HL, (inter_ti) l);

	packaging_state save;
	if (TargetVMs__is_16_bit(Task__vm()))
		save = EmitArrays__begin_byte(RTTestCommand__text_iname(test), K_text);
	else
		save = EmitArrays__begin_word(RTTestCommand__text_iname(test), K_text);
	TEMPORARY_TEXT(tttext)
	TranscodeText__from_stream(tttext, test->text_of_script,
		CT_EXPAND_APOSTROPHES + CT_RECOGNISE_APOSTROPHE_SUBSTITUTION);
	WRITE_TO(tttext, "||||");
	LOOP_THROUGH_TEXT(pos, tttext)
		EmitArrays__numeric_entry((inter_ti) Str__get(pos));
	DISCARD_TEXT(tttext)
	EmitArrays__end(save);

	save = EmitArrays__begin_word(RTTestCommand__req_iname(test), K_value);
	if (test->place == NULL) EmitArrays__numeric_entry(0);
	else EmitArrays__iname_entry(RTInstances__value_iname(test->place));
	for (int j=0; j<test->no_possessions; j++) {
		if (test->possessions[j] == NULL) EmitArrays__numeric_entry(0);
		else EmitArrays__iname_entry(RTInstances__value_iname(test->possessions[j]));
	}
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
}

#line 13 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
int encode_constant_text_bibliographically = FALSE; 

#line 15 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
int RTBibliographicData__in_bibliographic_mode(void) {
	return encode_constant_text_bibliographically;
}

#line 19 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
void RTBibliographicData__compile_constants(void) {
	encode_constant_text_bibliographically = TRUE;
	if (story_title_VAR) 
{
#line 35 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
	inter_name *iname = Hierarchy__find(STORY_HL);
	if (VariableSubjects__has_initial_value_set(story_title_VAR)) {
		NonlocalVariables__initial_value_as_plain_text(story_title_VAR);
		Emit__initial_value_as_constant(iname, story_title_VAR);
		Emit__initial_value_as_raw_text(Hierarchy__find(STORY_MD_HL),
			story_title_VAR);
	} else {
		Emit__text_constant_from_wide_string(iname, U"\"Welcome\"");
		Emit__text_constant(Hierarchy__find(STORY_MD_HL), TL_IS_8648);
	}
	Hierarchy__make_available(iname);

}
#line 21 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
;
	if (story_headline_VAR) 
{
#line 50 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
	inter_name *iname = Hierarchy__find(HEADLINE_HL);
	if (VariableSubjects__has_initial_value_set(story_headline_VAR)) {
		NonlocalVariables__initial_value_as_plain_text(story_headline_VAR);
		Emit__initial_value_as_constant(iname, story_headline_VAR);
		Emit__initial_value_as_raw_text(Hierarchy__find(HEADLINE_MD_HL),
			story_headline_VAR);
	} else {
		Emit__text_constant_from_wide_string(iname, U"\"An Interactive Fiction\"");
		Emit__text_constant(Hierarchy__find(HEADLINE_MD_HL), TL_IS_8649);
	}
	Hierarchy__make_available(iname);

}
#line 22 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
;
	if (story_author_VAR) 
{
#line 65 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
	if (VariableSubjects__has_initial_value_set(story_author_VAR)) {
		inter_name *iname = Hierarchy__find(STORY_AUTHOR_HL);
		NonlocalVariables__initial_value_as_plain_text(story_author_VAR);
		Emit__initial_value_as_constant(iname, story_author_VAR);
		Hierarchy__make_available(iname);
		Emit__initial_value_as_raw_text(Hierarchy__find(AUTHOR_MD_HL),
			story_author_VAR);
	} else {
		inter_name *iname = Hierarchy__find(STORY_AUTHOR_HL);
		Emit__unchecked_numeric_constant(iname, 0);
		Hierarchy__make_available(iname);
		Emit__text_constant(Hierarchy__find(AUTHOR_MD_HL), TL_IS_8650);
	}

}
#line 23 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
;
	if (story_release_number_VAR) 
{
#line 82 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
	if (VariableSubjects__has_initial_value_set(story_release_number_VAR)) {
		inter_name *iname = Hierarchy__find(RELEASE_HL);
		Emit__initial_value_as_constant(iname, story_release_number_VAR);
		Hierarchy__make_available(iname);
	}
	Emit__initial_value_as_constant(Hierarchy__find(RELEASE_MD_HL),
		story_release_number_VAR);
	semantic_version_number V = Projects__get_version(Task__project());
	if (VersionNumbers__is_null(V) == FALSE) {
		inter_name *iname = Hierarchy__find(STORY_VERSION_MD_HL);
		TEMPORARY_TEXT(v)
		WRITE_TO(v, "%v", &V);
		Emit__text_constant(iname, v);
		DISCARD_TEXT(v)
	}

}
#line 24 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
;
	if (story_serial_number_VAR) 
{
#line 103 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
	inter_name *iname = Hierarchy__find(SERIAL_HL);
	Emit__initial_value_as_raw_text(iname, story_serial_number_VAR);
	Hierarchy__make_available(iname);
	Emit__initial_value_as_raw_text(Hierarchy__find(SERIAL_MD_HL),
		story_serial_number_VAR);

}
#line 25 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"

	else 
{
#line 110 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
	inter_name *iname = Hierarchy__find(SERIAL_HL);
	TEMPORARY_TEXT(SN)
	RTBibliographicData__write_serial_code(SN);
	Emit__text_constant(Hierarchy__find(SERIAL_MD_HL), SN);
	Emit__serial_number(iname, SN);
	DISCARD_TEXT(SN)
	Hierarchy__make_available(iname);

}
#line 26 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
;
	
{
#line 122 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
	Emit__text_constant(Hierarchy__find(IFID_MD_HL), BibliographicData__read_uuid());
	TEMPORARY_TEXT(lang)
	inform_language *L = Projects__get_language_of_play(Task__project());
	if (L == NULL) WRITE_TO(lang, "English");
	else WRITE_TO(lang, "%S", L->as_copy->edition->work->title);
	Emit__text_constant(Hierarchy__find(LANGUAGE_MD_HL), lang);
	DISCARD_TEXT(lang)
	int E = BibliographicData__episode_number();
	if (E >= 0) {
		Emit__numeric_constant(Hierarchy__find(EPISODE_NUMBER_MD_HL), (inter_ti) E);
		TEMPORARY_TEXT(series)
		WRITE_TO(series, "%w", BibliographicData__series_name());
		Emit__text_constant(Hierarchy__find(SERIES_NAME_MD_HL), series);
		DISCARD_TEXT(series)
	}
	if (VariableSubjects__has_initial_value_set(story_description_VAR)) {
		Emit__initial_value_as_raw_text(Hierarchy__find(DESCRIPTION_MD_HL),
			story_description_VAR);
	} else {
		Emit__text_constant(Hierarchy__find(DESCRIPTION_MD_HL), TL_IS_8651);
	}
	if (VariableSubjects__has_initial_value_set(story_genre_VAR)) {
		Emit__initial_value_as_raw_text(Hierarchy__find(GENRE_MD_HL),
			story_genre_VAR);
	} else {
		Emit__text_constant(Hierarchy__find(GENRE_MD_HL), TL_IS_8652);
	}
	if (VariableSubjects__has_initial_value_set(story_creation_year_VAR)) {
		Emit__initial_value_as_raw_text(Hierarchy__find(YEAR_MD_HL),
			story_creation_year_VAR);
	} else {
		Emit__text_constant(Hierarchy__find(YEAR_MD_HL), TL_IS_8653);
	}
	Emit__initial_value_as_raw_text(Hierarchy__find(LICENCE_MD_HL), story_licence_VAR);
	Emit__initial_value_as_raw_text(Hierarchy__find(COPYRIGHT_MD_HL), story_copyright_VAR);
	Emit__initial_value_as_raw_text(Hierarchy__find(ORIGIN_URL_MD_HL), story_origin_URL_VAR);
	Emit__initial_value_as_raw_text(Hierarchy__find(RIGHTS_HISTORY_MD_HL), story_rights_history_VAR);

}
#line 27 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
;
	encode_constant_text_bibliographically = FALSE;
}

#line 161 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
void RTBibliographicData__write_serial_code(OUTPUT_STREAM) {
	int year_digits = (the_present->tm_year) % 100;
	WRITE("%02d%02d%02d",
		year_digits, (the_present->tm_mon)+1, the_present->tm_mday);
}

#line 174 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
void RTBibliographicData__IFID_text(void) {
	text_stream *uuid = BibliographicData__read_uuid();
	inter_name *UUID_array_iname = Hierarchy__find(UUID_ARRAY_HL);
	Emit__text_constant(UUID_array_iname, uuid);
	Hierarchy__make_available(UUID_array_iname);
}

#line 181 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
inter_name *RTBibliographicData__IFID_iname(void) {
	return Hierarchy__find(UUID_ARRAY_HL);
}

#line 188 "inform7/runtime-module/Chapter 6/Bibliographic Data.w"
int RTBibliographicData__story_author_given(void) {
	if ((story_author_VAR) &&
		(VariableSubjects__has_initial_value_set(story_author_VAR)))
		return TRUE;
	return FALSE;
}

#line 6 "inform7/runtime-module/Chapter 6/The Player.w"
void RTPlayer__compile_generic_constants(void) {
	RTPlayer__InitialSituation_define(PLAYER_OBJECT_INIS_HL, 0);
	RTPlayer__InitialSituation_define(START_OBJECT_INIS_HL, 1);
	RTPlayer__InitialSituation_define(START_ROOM_INIS_HL, 2);
	RTPlayer__InitialSituation_define(START_TIME_INIS_HL, 3);
	RTPlayer__InitialSituation_define(START_BEAT_INIS_HL, 4);
	RTPlayer__InitialSituation_define(DONE_INIS_HL, 5);
}

#line 15 "inform7/runtime-module/Chapter 6/The Player.w"
void RTPlayer__InitialSituation(void) {
	inter_name *iname = Hierarchy__find(INITIALSITUATION_HL);
	packaging_state save = EmitArrays__begin_word(iname, K_value);
	RTVariables__initial_value_as_array_entry(player_VAR);
	if (start_object == NULL) EmitArrays__numeric_entry(0);
	else EmitArrays__iname_entry(RTInstances__value_iname(start_object));
	if (start_room == NULL) EmitArrays__numeric_entry(0);
	else EmitArrays__iname_entry(RTInstances__value_iname(start_room));
	RTVariables__initial_value_as_array_entry(time_of_day_VAR);
	RTDialogueBeats__compile_starting_beat_entry();
	EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
	Hierarchy__make_available(iname);
}

#line 30 "inform7/runtime-module/Chapter 6/The Player.w"
void RTPlayer__InitialSituation_define(int id, int val) {
	inter_name *iname = Hierarchy__find(id);
	EmitArrays__begin_word(iname, K_value);
	Emit__numeric_constant(iname, (inter_ti) val);
	Hierarchy__make_available(iname);
}

#line 48 "inform7/runtime-module/Chapter 6/The Player.w"
void RTPlayer__player_schema(nonlocal_variable *nlv) {
	RTVariables__set_write_schema(nlv, TL_IS_8654);
}

#line 16 "inform7/runtime-module/Chapter 6/The Map.w"
int RTMap__compile_model_tables(void) {
	inter_name *ndi = Hierarchy__find(NO_DIRECTIONS_HL);
	Emit__numeric_constant(ndi, (inter_ti) Map__number_of_directions());
	Hierarchy__make_available(ndi);

	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		RTInstances__value_iname(I);
	inter_name *iname = Hierarchy__find(MAP_STORAGE_HL);
	packaging_state save = EmitArrays__begin_word(iname, K_object);
	int words_used = 0;
	if (Task__wraps_existing_storyfile()) {
		EmitArrays__iname_entry(NULL);
		EmitArrays__iname_entry(NULL);
		EmitArrays__iname_entry(NULL);
		EmitArrays__iname_entry(NULL);
		words_used = 4;
	} else {
		instance *I;
		LOOP_OVER_INSTANCES(I, K_object)
			if (Spatial__object_is_a_room(I)) {
				int N = Map__number_of_directions();
				for (int i=0; i<N; i++) {
					instance *to = MAP_EXIT(I, i);
					if (to)
						EmitArrays__iname_entry(RTInstances__value_iname(to));
					else
						EmitArrays__numeric_entry(0);
				}
				words_used++;
			}
	}
	EmitArrays__end(save);
	Hierarchy__make_available(iname);
	return FALSE;
}

#line 58 "inform7/runtime-module/Chapter 6/The Map.w"
void RTMap__set_map_schemas(binary_predicate *bp, instance *I) {
	inter_name *ident = RTInstances__value_iname(I);
	bp->task_functions[TEST_ATOM_TASK] =
		Calculus__Schemas__new("(MapConnection(*2,%n) == *1)", ident);
	bp->task_functions[NOW_ATOM_TRUE_TASK] =
		Calculus__Schemas__new("AssertMapConnection(*2,%n,*1)", ident);
	bp->task_functions[NOW_ATOM_FALSE_TASK] =
		Calculus__Schemas__new("AssertMapUnconnection(*2,%n,*1)", ident);
}

#line 9 "inform7/runtime-module/Chapter 6/Property Permissions.w"
package_request *RTPropertyPermissions__home(inference_subject *subj) {
	package_request *pack = NULL;
	instance *I = InstanceSubjects__to_instance(subj);
	if (I) pack = RTInstances__package(I);
	kind *K = KindSubjects__to_kind(subj);
	if (K) pack = RTKindConstructors__kind_package(K);
	return pack;
}

#line 18 "inform7/runtime-module/Chapter 6/Property Permissions.w"
inter_name *RTPropertyPermissions__owner(inference_subject *subj) {
	inter_name *iname = NULL;
	instance *I = InstanceSubjects__to_instance(subj);
	if (I) iname = RTInstances__value_iname(I);
	kind *K = KindSubjects__to_kind(subj);
	if (K) iname = RTKindDeclarations__iname(K);
	return iname;
}

#line 30 "inform7/runtime-module/Chapter 6/Property Permissions.w"
void RTPropertyPermissions__emit_kind_permissions(kind *K) {
	inference_subject *subj = KindSubjects__from_kind(K);
	int c = 0;
	property_permission *pp;
	LOOP_OVER_PERMISSIONS_FOR_INFS(pp, subj) c++;
	if (c == 0) return;
	if (RTKindConstructors__is_nonstandard_enumeration(K))
		internal_error("nonstandard enumeration with properties");
	packaging_state save = Packaging__enter(RTPropertyPermissions__home(subj));
	inter_symbol *owner_s = Produce__kind_to_symbol(K);
	LOOP_OVER_PERMISSIONS_FOR_INFS(pp, subj)
		RTPropertyPermissions__emit_permission(pp->property_granted, owner_s, pp);
	if (Kinds__eq(K, K_object)) {
		property *prn;
		LOOP_OVER(prn, property)
			if (prn->Inter_level_only)
				RTPropertyPermissions__emit_permission(prn, owner_s, NULL);
	}
	Packaging__exit(Emit__tree(), save);
}

#line 54 "inform7/runtime-module/Chapter 6/Property Permissions.w"
void RTPropertyPermissions__compile_permissions_for_instance(instance *I) {
	inference_subject *subj = Instances__as_subject(I);
	int c = 0;
	property_permission *pp;
	LOOP_OVER_PERMISSIONS_FOR_INFS(pp, subj) c++;
	if (c == 0) return;
	inter_name *inst_iname = RTInstances__value_iname(I);
	inter_symbol *inst_s = InterNames__to_symbol(inst_iname);
	packaging_state save = Packaging__enter(RTPropertyPermissions__home(subj));
	LOOP_OVER_PERMISSIONS_FOR_INFS(pp, subj)
		RTPropertyPermissions__emit_permission(pp->property_granted, inst_s, NULL);
	Packaging__exit(Emit__tree(), save);
}

#line 71 "inform7/runtime-module/Chapter 6/Property Permissions.w"
void RTPropertyPermissions__emit_permission(property *prn, inter_symbol *owner_s,
	property_permission *pp) {
	if ((Properties__is_either_or(prn)) &&
		(prn->compilation_data.store_in_negation)) return;
	inter_name *storage_iname = NULL;
	if (pp) storage_iname = RTPropertyPermissions__get_table_storage_iname(pp);
	Emit__permission(prn, owner_s, storage_iname);
}

#line 91 "inform7/runtime-module/Chapter 6/Property Permissions.w"
property_permission_compilation_data RTPropertyPermissions__new_compilation_data(
	property_permission *pp) {
	property_permission_compilation_data ppcd;
	ppcd.storage_table_iname = NULL;
	return ppcd;
}

#line 103 "inform7/runtime-module/Chapter 6/Property Permissions.w"
property_permission *latest_storage_worthy_pp_created = NULL; 

#line 105 "inform7/runtime-module/Chapter 6/Property Permissions.w"
void RTPropertyPermissions__new_storage(property_permission *pp) {
	latest_storage_worthy_pp_created = pp;
}

#line 109 "inform7/runtime-module/Chapter 6/Property Permissions.w"
void RTPropertyPermissions__set_table_storage_iname(inter_name *store) {
	if (latest_storage_worthy_pp_created)
		latest_storage_worthy_pp_created->compilation_data.storage_table_iname = store;
}

#line 118 "inform7/runtime-module/Chapter 6/Property Permissions.w"
inter_name *RTPropertyPermissions__get_table_storage_iname(property_permission *pp) {
	if (pp == NULL) return NULL;
	return pp->compilation_data.storage_table_iname;
}

#line 10 "inform7/runtime-module/Chapter 6/Property Values.w"
void RTPropertyValues__compile_values_for_instance(instance *I) {
	RTPropertyValues__emit_subject(Instances__as_subject(I));
}

#line 14 "inform7/runtime-module/Chapter 6/Property Values.w"
void RTPropertyValues__compile_values_for_kind(kind *K) {
	RTPropertyValues__emit_subject(KindSubjects__from_kind(K));
	RTPropertyValues__check_kind_can_have_property(K);
}

#line 23 "inform7/runtime-module/Chapter 6/Property Values.w"
void RTPropertyValues__emit_subject(inference_subject *subj) {
	LOGIF(OBJECT_COMPILATION, "Compiling properties for $j\n", subj);
	current_sentence = subj->infs_created_at;
	packaging_state save = Packaging__enter(RTPropertyPermissions__home(subj));

	
{
#line 42 "inform7/runtime-module/Chapter 6/Property Values.w"
	inter_name *iname = RTPropertyPermissions__owner(subj);
	if (iname == NULL) internal_error("unsupported subject for emission");
	Interventions__make_for_subject(iname, subj);

}
#line 28 "inform7/runtime-module/Chapter 6/Property Values.w"
;
	RTPropertyValues__begin_traverse();
	
{
#line 49 "inform7/runtime-module/Chapter 6/Property Values.w"
	inference *inf;
	KNOWLEDGE_LOOP(inf, subj, property_inf) {
		property *prn = PropertyInferences__get_property(inf);
		current_sentence = Inferences__where_inferred(inf);
		LOGIF(OBJECT_COMPILATION, "Compiling property $Y\n", prn);
		
{
#line 77 "inform7/runtime-module/Chapter 6/Property Values.w"
	if ((RTPropertyValues__visited_in_traverse(prn) == FALSE) &&
		(RTProperties__can_be_compiled(prn))) {
		if ((Properties__is_either_or(prn)) &&
			(RTProperties__stored_in_negation(prn)))
			prn = EitherOrProperties__get_negation(prn);
		packaging_state save = Packaging__enter(RTPropertyPermissions__home(subj));
		value_holster VH = Holsters__new(INTER_DATA_VHMODE);
		Properties__compile_inferred_value(&VH, subj, prn);
		inter_pair val = Holsters__unholster_to_pair(&VH);
		Emit__propertyvalue(prn, RTPropertyPermissions__owner(subj), val);
		Packaging__exit(Emit__tree(), save);
	}

}
#line 54 "inform7/runtime-module/Chapter 6/Property Values.w"
;
	}

}
#line 30 "inform7/runtime-module/Chapter 6/Property Values.w"
;
	
{
#line 61 "inform7/runtime-module/Chapter 6/Property Values.w"
	for (inference_subject *infs = subj; infs; infs =
		InferenceSubjects__narrowest_broader_subject(infs)) {
		property_permission *pp;
		LOOP_OVER_PERMISSIONS_FOR_INFS(pp, infs) {
			property *prn = PropertyPermissions__get_property(pp);
			if ((infs == subj) ||
				(Kinds__Behaviour__uses_block_values(ValueProperties__kind(prn))))
				
{
#line 77 "inform7/runtime-module/Chapter 6/Property Values.w"
	if ((RTPropertyValues__visited_in_traverse(prn) == FALSE) &&
		(RTProperties__can_be_compiled(prn))) {
		if ((Properties__is_either_or(prn)) &&
			(RTProperties__stored_in_negation(prn)))
			prn = EitherOrProperties__get_negation(prn);
		packaging_state save = Packaging__enter(RTPropertyPermissions__home(subj));
		value_holster VH = Holsters__new(INTER_DATA_VHMODE);
		Properties__compile_inferred_value(&VH, subj, prn);
		inter_pair val = Holsters__unholster_to_pair(&VH);
		Emit__propertyvalue(prn, RTPropertyPermissions__owner(subj), val);
		Packaging__exit(Emit__tree(), save);
	}

}
#line 68 "inform7/runtime-module/Chapter 6/Property Values.w"
;
		}
	}

}
#line 31 "inform7/runtime-module/Chapter 6/Property Values.w"
;

	Packaging__exit(Emit__tree(), save);
	LOGIF(OBJECT_COMPILATION, "Compilation of $j complete\n", subj);
}

#line 95 "inform7/runtime-module/Chapter 6/Property Values.w"
int property_traverse_count = 0;
void RTPropertyValues__begin_traverse(void) {
	property_traverse_count++;
}

#line 100 "inform7/runtime-module/Chapter 6/Property Values.w"
int RTPropertyValues__visited_in_traverse(property *prn) {
	if (prn->compilation_data.visited_on_traverse == property_traverse_count) return TRUE;
	prn->compilation_data.visited_on_traverse = property_traverse_count;
	if (Properties__is_either_or(prn)) {
		property *prnbar = EitherOrProperties__get_negation(prn);
		if (prnbar) prnbar->compilation_data.visited_on_traverse = property_traverse_count;
	}
	return FALSE;
}

#line 124 "inform7/runtime-module/Chapter 6/Property Values.w"
void RTPropertyValues__check_kind_can_have_property(kind *K) {
	if (Kinds__Behaviour__is_object(K)) return;
	if (Kinds__Behaviour__definite(K) == FALSE) return;
	property *prn;
	property_permission *pp;
	instance *I_of;
	inference_subject *infs;
	LOOP_OVER_INSTANCES(I_of, K)
		for (infs = Instances__as_subject(I_of); infs;
			infs = InferenceSubjects__narrowest_broader_subject(infs))
			LOOP_OVER_PERMISSIONS_FOR_INFS(pp, infs)
				if (((prn = PropertyPermissions__get_property(pp))) &&
					(RTProperties__can_be_compiled(prn)) &&
					(problem_count == 0) &&
					(RTProperties__has_been_translated(prn)) &&
					(Properties__is_either_or(prn)))
					
{
#line 144 "inform7/runtime-module/Chapter 6/Property Values.w"
	current_sentence = PropertyPermissions__where_granted(pp);
	Problems__quote_source(1, current_sentence);
	Problems__quote_property(2, prn);
	Problems__quote_kind(3, K);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_AnomalousProperty));
	Problems__issue_problem_segment(
		"Sorry, but I'm going to have to disallow the sentence %1, even "
		"though it asks for something reasonable. A very small number "
		"of either-or properties with meanings special to Inform, like '%2', "
		"are restricted so that only kinds of object can have them. Since "
		"%3 isn't a kind of object, it can't be said to be %2. %P"
		"Probably you only need to call the property something else. The "
		"built-in meaning would only make sense if it were a kind of object "
		"in any case, so nothing is lost. Sorry for the inconvenience, all "
		"the same; there are good implementation reasons.");
	Problems__issue_problem_end();

}
#line 140 "inform7/runtime-module/Chapter 6/Property Values.w"
;
}

#line 11 "inform7/runtime-module/Chapter 6/Action Bitmap Property.w"
parse_node *RTActionBitmaps__compile_action_bitmap_property(inference_subject *subj) {
	package_request *R = RTPropertyPermissions__home(subj);
	inter_name *N = NULL;
	instance *I = InstanceSubjects__to_instance(subj);
	if (I) {
		package_request *PR = Hierarchy__package_within(INLINE_PROPERTIES_HAP, R);
		N = Hierarchy__make_iname_in(INLINE_PROPERTY_HL, PR);
	} else {
		package_request *PR = Hierarchy__package_within(KIND_INLINE_PROPERTIES_HAP, R);
		N = Hierarchy__make_iname_in(KIND_INLINE_PROPERTY_HL, PR);
	}
	packaging_state save = EmitArrays__begin_inline(N, K_number);
	for (int i=0; i<=((NUMBER_CREATED(action_name))/16); i++) EmitArrays__numeric_entry(0);
	EmitArrays__end(save);
	return Rvalues__from_iname(N);
}

#line 27 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
void RTPhrasebook__compile_entries(void) {
	package_request *last_super_heading_package = NULL;
	inform_extension *last_extension_named = NULL;
	for (int division = 0, N = NUMBER_CREATED(inform_extension); division <= N; division++) {
		heading *last_heading_named = NULL;
		package_request *last_heading_package = NULL;
		int no_subdivision_yet = TRUE;
		wording CLW = EMPTY_WORDING;
		imperative_defn *id;
		id_body *run_begin = NULL;
		LOOP_OVER(id, imperative_defn) {
			if (ImperativeDefinitionFamilies__include_in_Phrasebook_index(id)) {
				id_body *idb = id->body_of_defn;
				
				heading *this_heading =
					Headings__of_wording(Node__get_text(ImperativeDefinitions__body_at(idb)));
				if (Headings__indexed(this_heading) == FALSE) continue;
				
				inform_extension *this_extension =
					Headings__get_extension_containing(this_heading);
				if (division == N) { 
					if (this_extension != NULL) continue;
				} else { 
					if ((this_extension == NULL) || (this_extension->allocation_id != division)) continue;
				}

				if (last_extension_named != this_extension) 
{
#line 69 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	if (this_extension == NULL) {
		last_super_heading_package =
			Hierarchy__completion_package(PHRASEBOOK_SUPER_HEADING_HAP);
		Hierarchy__apply_metadata(last_super_heading_package,
			PHRASEBOOK_SUPER_HEADING_TEXT_MD_HL, TL_IS_8655);
	} else if (Extensions__is_standard(this_extension)) {
		TEMPORARY_TEXT(credit)
		WRITE_TO(credit, "From the extension ");
		Extensions__write_name_to_file(this_extension, credit);
		last_super_heading_package =
			Hierarchy__completion_package(PHRASEBOOK_SUPER_HEADING_HAP);
		Hierarchy__apply_metadata(last_super_heading_package,
			PHRASEBOOK_SUPER_HEADING_TEXT_MD_HL, credit);
		DISCARD_TEXT(credit)
	} else {
		TEMPORARY_TEXT(credit)
		WRITE_TO(credit, "From the extension ");
		Extensions__write_name_to_file(this_extension, credit);
		WRITE_TO(credit, " by ");
		Extensions__write_author_to_file(this_extension, credit);
		last_super_heading_package =
			Hierarchy__completion_package(PHRASEBOOK_SUPER_HEADING_HAP);
		Hierarchy__apply_metadata(last_super_heading_package,
			PHRASEBOOK_SUPER_HEADING_TEXT_MD_HL, credit);
		DISCARD_TEXT(credit)
	}
	no_subdivision_yet = TRUE;
	last_heading_package = NULL;
	last_heading_named = NULL;

}
#line 53 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
				if ((last_heading_package == NULL) || (this_heading != last_heading_named))
					
{
#line 103 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	wording HW = Headings__get_text(this_heading);
	if (Wordings__nonempty(HW)) {
		
{
#line 120 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	if (Preform__parse_nt_against_word_range(heading_with_parenthesis_NTM, HW, NULL, NULL)) HW = GET_RW(heading_with_parenthesis_NTM, 1);

}
#line 105 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
		if (Extensions__is_standard(this_extension))
			
{
#line 153 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	Preform__parse_nt_against_word_range(heading_name_hyphenated_NTM, HW, NULL, NULL);
	if (most_recent_result == 3) {
		wording C = GET_RW(heading_name_hyphenated_NTM, 2);
		if ((Wordings__empty(CLW)) || (Wordings__match(C, CLW) == FALSE)) {
			CLW = C;
			last_heading_package =
				Hierarchy__package_within(PHRASEBOOK_HEADING_HAP, last_super_heading_package);
			Hierarchy__apply_metadata_from_raw_wording(last_heading_package,
				PHRASEBOOK_HEADING_TEXT_MD_HL, C);
			no_subdivision_yet = TRUE;
		}
		HW = GET_RW(heading_name_hyphenated_NTM, 3);
	} else if (most_recent_result == 2) {
		HW = GET_RW(heading_name_hyphenated_NTM, 2);
	} else if (most_recent_result == 1) {
		HW = GET_RW(heading_name_hyphenated_NTM, 1);
	}

}
#line 107 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
	}
	TEMPORARY_TEXT(SUBH)
	if (Wordings__nonempty(HW)) WRITE_TO(SUBH, "%+W", HW);
	else WRITE_TO(SUBH, "Miscellaneous");
	last_heading_package =
		Hierarchy__package_within(PHRASEBOOK_HEADING_HAP, last_super_heading_package);
	Hierarchy__apply_metadata(last_heading_package,
		PHRASEBOOK_HEADING_TEXT_MD_HL, SUBH);
	DISCARD_TEXT(SUBH)
	no_subdivision_yet = FALSE;

}
#line 55 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
				last_heading_named = this_heading;
				last_extension_named = this_extension;

				
{
#line 177 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	TEMPORARY_TEXT(OUT)
	id_body *idb2 = idb, *run_end = idb;
	if (RTPhrasebook__ph_same_doc(idb, run_begin) == FALSE) run_begin = idb;
	while ((idb2) && (RTPhrasebook__ph_same_doc(idb, idb2))) {
		run_end = idb2; idb2 = NEXT_OBJECT(idb2, id_body);
	}

	HTML_OPEN_WITH("p", "class=\"tightin2\"");
	if (run_begin == idb) IndexUtilities__extra_link(OUT, run_end->allocation_id);
	else IndexUtilities__noextra_link(OUT);
	RTPhrasebook__index_type_data(OUT, &(idb->type_data), idb);
	if (IDTypeData__deprecated(&(idb->type_data)))
		IndexUtilities__deprecation_icon(OUT, run_begin->allocation_id);
	IndexUtilities__link(OUT, Wordings__first_wn(Node__get_text(ImperativeDefinitions__body_at(idb))));
	HTML_CLOSE("p");

	if (run_end == idb) {
		IndexUtilities__extra_div_open(OUT, idb->allocation_id, 3, TL_IS_8656);
		RTPhrasebook__write_reveal_box(OUT, &(run_begin->type_data), run_begin);
		IndexUtilities__extra_div_close(OUT, TL_IS_8657);
	}
	package_request *entry =
				Hierarchy__package_within(PHRASEBOOK_ENTRY_HAP, last_heading_package);
	Hierarchy__apply_metadata(entry, PHRASEBOOK_ENTRY_TEXT_MD_HL, OUT);
	DISCARD_TEXT(OUT)

}
#line 59 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
			}
		}
	}
}

#line 65 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
int heading_with_parenthesis_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 145 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
int heading_name_hyphenated_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 146 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
		case 0: *X = 3;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 147 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
		case 1: *X = 2;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 148 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
		case 2: *X = 1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 208 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
int RTPhrasebook__ph_same_doc(id_body *p1, id_body *p2) {
	if ((p1 == NULL) || (p2 == NULL) ||
		(Wordings__empty(ToPhraseFamily__doc_ref(p1->head_of_defn))) ||
			(Wordings__empty(ToPhraseFamily__doc_ref(p2->head_of_defn))))
		return FALSE;
	if (Wordings__match(ToPhraseFamily__doc_ref(p1->head_of_defn), ToPhraseFamily__doc_ref(p2->head_of_defn)))
		return TRUE;
	return FALSE;
}

#line 222 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
void RTPhrasebook__index_definition_area(OUTPUT_STREAM, wording W, int show_if_unhyphenated) {
	Preform__parse_nt_against_word_range(heading_name_hyphenated_NTM, W, NULL, NULL);
	if ((most_recent_result == 1) && (show_if_unhyphenated == FALSE)) return;
	switch (most_recent_result) {
		case 1: {
			wording C = GET_RW(heading_name_hyphenated_NTM, 1);
			WRITE("%+W", C); break;
		}
		case 2: {
			wording C = GET_RW(heading_name_hyphenated_NTM, 2);
			WRITE("%+W", C); break;
		}
		case 3: {
			wording C = GET_RW(heading_name_hyphenated_NTM, 2);
			wording D = GET_RW(heading_name_hyphenated_NTM, 3);
			WRITE("%+W - %+W", C, D);
			break;
		}
	}
}

#line 246 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
void RTPhrasebook__index_type_data(OUTPUT_STREAM, id_type_data *idtd, id_body *idb) {
	if (idtd->manner_of_return == DECIDES_CONDITION_MOR)
		WRITE("<i>if</i> ");
	ImperativeDefinitions__write_HTML_representation(OUT, idb, INDEX_PHRASE_FORMAT);
	if (idtd->return_kind == NULL) {
		if (idtd->manner_of_return == DECIDES_CONDITION_MOR) WRITE("<i>:</i>");
	} else {
		WRITE(" ... <i>");
		if (Kinds__Behaviour__definite(idtd->return_kind) == FALSE) WRITE("value");
		else Kinds__Textual__write(OUT, idtd->return_kind);
		WRITE("</i>");
		wording W = ToPhraseFamily__get_equation_form(idb->head_of_defn);
		if (Wordings__nonempty(W)) {
			WRITE("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<i>y</i>&nbsp;=&nbsp;<b>%+W</b>(<i>x</i>)", W);
		}
	}
}

#line 269 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
void RTPhrasebook__write_reveal_box(OUTPUT_STREAM, id_type_data *idtd, id_body *idb) {
	HTML_OPEN("p");
	
{
#line 283 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	TEMPORARY_TEXT(TEMP)
	ImperativeDefinitions__write_HTML_representation(TEMP, idb, PASTE_PHRASE_FORMAT);
	PasteButtons__paste_text(OUT, TEMP);
	DISCARD_TEXT(TEMP)
	WRITE("&nbsp;");

}
#line 271 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
	RTPhrasebook__index_type_data(OUT, idtd, idb);
	RTPhrasebook__index_phrase_options(OUT, &(idb->type_data.options_data));
	
{
#line 293 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	if (Wordings__nonempty(ToPhraseFamily__doc_ref(idb->head_of_defn))) {
		HTML_CLOSE("p");
		TEMPORARY_TEXT(pds)
		WRITE_TO(pds, "%+W", Wordings__one_word(Wordings__first_wn(ToPhraseFamily__doc_ref(idb->head_of_defn))));
		DocReferences__doc_fragment(OUT, pds);
		HTML_OPEN("p"); WRITE("<b>See</b> ");
		DocReferences__fully_link(OUT, pds);
		DISCARD_TEXT(pds)
	}

}
#line 274 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
	
{
#line 304 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	wording W = ToPhraseFamily__get_equation_form(idb->head_of_defn);
	if (Wordings__nonempty(W)) {
		HTML_CLOSE("p");
		HTML_OPEN("p");
		WRITE("<b>In equations:</b> write as ");
		PasteButtons__paste_W(OUT, W);
		WRITE("&nbsp;%+W()", W);
	}

}
#line 275 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
	
{
#line 314 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	wording CW = ToPhraseFamily__constant_name(idb->head_of_defn);
	if (Wordings__nonempty(CW)) {
		HTML_CLOSE("p");
		HTML_OPEN("p");
		WRITE("<b>Name:</b> ");
		PasteButtons__paste_W(OUT, CW);
		WRITE("&nbsp;%+W", CW);
	}

}
#line 276 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
	
{
#line 327 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	if (IDTypeData__is_a_say_phrase(idb) == FALSE) {
		HTML_CLOSE("p");
		HTML_OPEN("p");
		WRITE("<b>Kind:</b> ");
		Kinds__Textual__write(OUT, IDTypeData__kind(idtd));
	}

}
#line 277 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
	HTML_CLOSE("p");
	
{
#line 335 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
	if (IDTypeData__deprecated(&(idb->type_data))) {
		HTML_OPEN("p");
		WRITE("<b>Warning:</b> ");
		WRITE("This phrase is now deprecated! It will probably be withdrawn in "
			"future builds of Inform, and even the present build will reject it "
			"if the 'Use no deprecated features' option is set. If you're using "
			"it now, try following the documentation link above for advice on "
			"what to write instead.");
		HTML_CLOSE("p");
	}

}
#line 279 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
;
}

#line 347 "inform7/runtime-module/Chapter 6/Phrasebook Index.w"
void RTPhrasebook__index_phrase_options(OUTPUT_STREAM, id_options_data *phod) {
	for (int i=0; i<phod->no_options_permitted; i++) {
		phrase_option *po = phod->options_permitted[i];
		WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
		if (i==0) {
			HTML_TAG("br");
			WRITE("<i>optionally</i> ");
		} else if (i == phod->no_options_permitted-1) {
			if (phod->multiple_options_permitted) WRITE("<i>and/or</i> ");
			else WRITE("<i>or</i> ");
		}
		PasteButtons__paste_W(OUT, po->name);
		WRITE("&nbsp;%+W", po->name);
		if (i < phod->no_options_permitted-1) {
			WRITE(",");
			HTML_TAG("br");
		}
		WRITE("\n");
	}
}

#line 8 "inform7/runtime-module/Chapter 6/Mapping Hints.w"
void RTMappingHints__compile(void) {
	mapping_hint *hint;
	LOOP_OVER(hint, mapping_hint) {
		package_request *P = Hierarchy__completion_package(MAPPING_HINTS_HAP);
		if ((hint->dir) && (hint->as_dir)) {
			Hierarchy__apply_metadata_from_iname(P, MH_DIR_HL,
				RTInstances__value_iname(hint->dir));
			Hierarchy__apply_metadata_from_iname(P, MH_AS_DIR_HL,
				RTInstances__value_iname(hint->as_dir));
		} else if ((hint->from) && (hint->dir)) {
			Hierarchy__apply_metadata_from_iname(P, MH_FROM_HL,
				RTInstances__value_iname(hint->from));
			Hierarchy__apply_metadata_from_iname(P, MH_TO_HL,
				RTInstances__value_iname(hint->to));
			Hierarchy__apply_metadata_from_iname(P, MH_DIR_HL,
				RTInstances__value_iname(hint->dir));
		} else if (hint->name) {
			RTMappingHints__apply_metadata_from_wide_string(P, MH_NAME_HL, hint->name);
			Hierarchy__apply_metadata_from_number(P, MH_SCOPE_LEVEL_HL,
				(inter_ti) (hint->scope_level));
			if (hint->scope_I)
				Hierarchy__apply_metadata_from_iname(P, MH_SCOPE_INSTANCE_HL,
					RTInstances__value_iname(hint->scope_I));
			RTMappingHints__apply_metadata_from_wide_string(P, MH_TEXT_HL, hint->put_string);
			Hierarchy__apply_metadata_from_number(P, MH_NUMBER_HL,
				(inter_ti) (hint->put_integer));
			Hierarchy__apply_metadata_from_number(P, MH_IS_NUMBER_HL,
				(inter_ti) (hint->is_integer));
		} else if (hint->annotation) {
			RTMappingHints__apply_metadata_from_wide_string(P, MH_ANNOTATION_HL, hint->annotation);
			Hierarchy__apply_metadata_from_number(P, MH_POINT_SIZE_HL,
				(inter_ti) (hint->point_size));
			RTMappingHints__apply_metadata_from_wide_string(P, MH_FONT_HL, hint->font);
			RTMappingHints__apply_metadata_from_wide_string(P, MH_COLOUR_HL, hint->colour);
			Hierarchy__apply_metadata_from_number(P, MH_OFFSET_HL,
				(inter_ti) (hint->at_offset));
			Hierarchy__apply_metadata_from_iname(P, MH_OFFSET_FROM_HL,
				RTInstances__value_iname(hint->offset_from));
		}
	}
}

#line 50 "inform7/runtime-module/Chapter 6/Mapping Hints.w"
void RTMappingHints__apply_metadata_from_wide_string(package_request *P, int hl, inchar32_t *wide) {
	text_stream *S = Str__new();
	if (wide) WRITE_TO(S, "%w", wide);
	Hierarchy__apply_metadata(P, hl, S);
}

#line 10 "inform7/runtime-module/Chapter 6/Inferences.w"
void RTInferences__index(package_request *pack, int hl, inference_subject *infs, int brief) {
	TEMPORARY_TEXT(OUT)
	property *prn;
	LOOP_OVER(prn, property) RTProperties__set_indexed_already_flag(prn, FALSE);
	for (int c = CERTAIN_CE; c >= IMPOSSIBLE_CE; c--) {
		char *cert = "Text only put here to stop gcc -O2 wrongly reporting an error";
		if (c == UNKNOWN_CE) continue;
		switch(c) {
			case CERTAIN_CE:    cert = "Always"; break;
			case LIKELY_CE:     cert = "Usually"; break;
			case UNLIKELY_CE:   cert = "Usually not"; break;
			case IMPOSSIBLE_CE: cert = "Never"; break;
			case INITIALLY_CE:	cert = "Initially"; break;
		}
		RTInferences__index_provided(OUT, infs, TRUE, c, cert, brief);
	}
	RTInferences__index_provided(OUT, infs, FALSE, LIKELY_CE, "Can have", brief);
	Hierarchy__apply_metadata(pack, hl, OUT);
	DISCARD_TEXT(OUT)
}

#line 35 "inform7/runtime-module/Chapter 6/Inferences.w"
void RTInferences__index_provided(OUTPUT_STREAM, inference_subject *infs, int boolean, int c, char *cert, int brief) {
	int f = TRUE;
	property *prn;
	LOOP_OVER(prn, property) {
		if (RTProperties__is_shown_in_index(prn) == FALSE) continue;
		if (RTProperties__get_indexed_already_flag(prn)) continue;
		if (Properties__is_either_or(prn) != boolean) continue;

		int state = PropertyInferences__has_or_can_have(infs, prn);
		if (state != c) continue;
		int inherited_state = PropertyInferences__has_or_can_have(
			InferenceSubjects__narrowest_broader_subject(infs), prn);
		if ((state == inherited_state) && (brief)) continue;

		if (f) { WRITE("<i>%s</i> ", cert); f = FALSE; }
		else WRITE(", ");
		WRITE("%+W", prn->name);
		RTProperties__set_indexed_already_flag(prn, TRUE);

		if (Properties__is_either_or(prn)) {
			property *prnbar = EitherOrProperties__get_negation(prn);
			if (prnbar) {
				WRITE(" <i>not</i> %+W", prnbar->name);
				RTProperties__set_indexed_already_flag(prnbar, TRUE);
			}
		} else {
			kind *K = ValueProperties__kind(prn);
			if (K) {
				WRITE(" (<i>"); Kinds__Textual__write(OUT, K); WRITE("</i>)");
			}
		}
	}
	if (f == FALSE) {
		WRITE(".");
		HTML_TAG("br");
	}
}

#line 77 "inform7/runtime-module/Chapter 6/Inferences.w"
void RTInferences__index_specific(package_request *pack, int hl, inference_subject *infs) {
	TEMPORARY_TEXT(OUT)
	property *prn; int k = 0;
	LOOP_OVER(prn, property)
		if (RTProperties__is_shown_in_index(prn))
			if (Properties__is_either_or(prn)) {
				if (PropertyPermissions__find(infs, prn, TRUE)) {
					parse_node *P = NULL;
					int S = PropertyInferences__either_or_state_without_inheritance(infs, prn, &P);
					property *prnbar = EitherOrProperties__get_negation(prn);
					if ((prnbar) && (S < 0)) continue;
					if (S != UNKNOWN_CE) {
						k++;
						if (k == 1) HTML__open_indented_p(OUT, 1, "hanging");
						else WRITE("; ");
						if (S < 0) WRITE("not ");
						WRITE("%+W", prn->name);
						if (P) IndexUtilities__link(OUT, Wordings__first_wn(Node__get_text(P)));
					}
				}
			}
	if (k > 0) HTML_CLOSE("p");
	LOOP_OVER(prn, property)
		if (RTProperties__is_shown_in_index(prn))
			if (Properties__is_either_or(prn) == FALSE)
				if (PropertyPermissions__find(infs, prn, TRUE)) {
					parse_node *P = NULL;
					parse_node *S = PropertyInferences__value_and_where_without_inheritance(infs, prn, &P);
					if ((S) && (Wordings__nonempty(Node__get_text(S)))) {
						HTML__open_indented_p(OUT, 1, "hanging");
						WRITE("%+W: ", prn->name);
						HTML__begin_span(OUT, TL_IS_8658);
						WRITE("%+W", Node__get_text(S));
						HTML__end_span(OUT);
						if (P) IndexUtilities__link(OUT, Wordings__first_wn(Node__get_text(P)));
						HTML_CLOSE("p");
					}
				}
	Hierarchy__apply_metadata(pack, hl, OUT);
	DISCARD_TEXT(OUT)
}

#line 119 "inform7/runtime-module/Chapter 6/Inferences.w"
void RTInferences__index_either_or(OUTPUT_STREAM, property *prn) {
	property *neg = EitherOrProperties__get_negation(prn);
	WRITE("either/or property");
	if (Properties__get_permissions(prn)) {
		WRITE(" of "); RTInferences__index_permissions(OUT, prn);
	} else if ((neg) && (Properties__get_permissions(neg))) {
		WRITE(" of "); RTInferences__index_permissions(OUT, neg);
	}
	if (neg) WRITE(", opposite of </i>%+W<i>", neg->name);
}

#line 130 "inform7/runtime-module/Chapter 6/Inferences.w"
void RTInferences__index_permissions(OUTPUT_STREAM, property *prn) {
	for (int ac = 0, s = 1; s <= 2; s++) {
		property_permission *pp;
		LOOP_OVER_PERMISSIONS_FOR_PROPERTY(pp, prn) {
			wording W = InferenceSubjects__get_name_text(
				PropertyPermissions__get_subject(pp));
			if (Wordings__nonempty(W)) {
				if (s == 1) ac++;
				else {
					WRITE("</i>%+W<i>", W);
					ac--;
					if (ac == 1) WRITE(" or ");
					if (ac > 1) WRITE(", ");
				}
			}
		}
	}
}

#line 11 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__compile_generic_constants(void) {
	target_vm *VM = Task__vm();
	if (TargetVMs__is_16_bit(VM)) {
		RTCommandGrammars__grammar_constant(REPARSE_CODE_HL, 10000);
	} else {
		RTCommandGrammars__grammar_constant(REPARSE_CODE_HL, 0x40000000);
	}
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_META_HL, 1);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_NOUN_FILTER_HL, 1);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_SCOPE_FILTER_HL, 1);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_REVERSE_HL, 1);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_SLASH_HL, 1);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_DIVIDER_HL, 1);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_RESULT_HL, 2);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_SPECIAL_HL, 3);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_NUMBER_HL, 4);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_NOUN_HL, 5);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_MULTI_HL, 6);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_MULTIINSIDE_HL, 7);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_MULTIHELD_HL, 8);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_HELD_HL, 9);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_CREATURE_HL, 10);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_TOPIC_HL, 11);
	RTCommandGrammars__grammar_constant(VERB_DIRECTIVE_MULTIEXCEPT_HL, 12);
}

#line 40 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__compile_non_generic_constants(void) {
	RTCommandGrammars__grammar_constant(DICT_WORD_SIZE_HL,
		global_compilation_settings.dictionary_resolution);
	if (TargetVMs__is_16_bit(Task__vm()))
		RTCommandGrammars__grammar_constant(DICT_ENTRY_BYTES_HL, 8);
}

#line 50 "inform7/runtime-module/Chapter 7/Command Grammars.w"
inter_name *RTCommandGrammars__iname_for_I6_parser_token(cg_token *cgt) {
	switch (cgt->grammar_token_code) {
		case NOUN_TOKEN_GTC:        return Hierarchy__find(VERB_DIRECTIVE_NOUN_HL);
		case MULTI_TOKEN_GTC:       return Hierarchy__find(VERB_DIRECTIVE_MULTI_HL);
		case MULTIINSIDE_TOKEN_GTC: return Hierarchy__find(VERB_DIRECTIVE_MULTIINSIDE_HL);
		case MULTIHELD_TOKEN_GTC:   return Hierarchy__find(VERB_DIRECTIVE_MULTIHELD_HL);
		case HELD_TOKEN_GTC:        return Hierarchy__find(VERB_DIRECTIVE_HELD_HL);
		case CREATURE_TOKEN_GTC:    return Hierarchy__find(VERB_DIRECTIVE_CREATURE_HL);
		case TOPIC_TOKEN_GTC:       return Hierarchy__find(VERB_DIRECTIVE_TOPIC_HL);
		case MULTIEXCEPT_TOKEN_GTC: return Hierarchy__find(VERB_DIRECTIVE_MULTIEXCEPT_HL);
		default: internal_error("tried to find inter name for invalid GTC");
	}
	return NULL; 
}

#line 65 "inform7/runtime-module/Chapter 7/Command Grammars.w"
inter_name *RTCommandGrammars__grammar_constant(int N, int V) {
	inter_name *iname = Hierarchy__find(N);
	Emit__numeric_constant(iname, (inter_ti) V);
	Hierarchy__make_available(iname);
	return iname;
}

#line 87 "inform7/runtime-module/Chapter 7/Command Grammars.w"
cg_compilation_data RTCommandGrammars__new_compilation_data(command_grammar *cg) {
	cg_compilation_data cgcd;
	cgcd.cg_package = NULL;
	cgcd.consult_fn_iname = NULL;
	cgcd.property_GPR_fn_iname = NULL;
	cgcd.cg_token_iname = NULL;
	cgcd.CG_IS_TOKEN_identifier = Str__new();
	return cgcd;
}

#line 101 "inform7/runtime-module/Chapter 7/Command Grammars.w"
package_request *RTCommandGrammars__package(command_grammar *cg) {
	if (cg->compilation_data.cg_package == NULL)
		cg->compilation_data.cg_package =
			Hierarchy__completion_package(COMMAND_GRAMMARS_HAP);
	return cg->compilation_data.cg_package;
}

#line 112 "inform7/runtime-module/Chapter 7/Command Grammars.w"
inter_name *RTCommandGrammars__get_property_GPR_fn_iname(command_grammar *cg) {
	if ((cg == NULL) || (cg->cg_is != CG_IS_PROPERTY_NAME))
		internal_error("prn_iname unavailable");
	if (cg->compilation_data.property_GPR_fn_iname == NULL)
		cg->compilation_data.property_GPR_fn_iname =
			Hierarchy__make_iname_in(PROPERTY_GPR_FN_HL,
				RTCommandGrammars__package(cg));
	return cg->compilation_data.property_GPR_fn_iname;
}

#line 126 "inform7/runtime-module/Chapter 7/Command Grammars.w"
inter_name *RTCommandGrammars__get_cg_token_iname(command_grammar *cg) {
	if ((cg == NULL) || (cg->cg_is != CG_IS_TOKEN))
		internal_error("cg_token_iname unavailable");
	if (cg->compilation_data.cg_token_iname == NULL) {
		if (Str__len(cg->compilation_data.CG_IS_TOKEN_identifier) > 0)
			cg->compilation_data.cg_token_iname =
				HierarchyLocations__find_by_name(Emit__tree(),
					cg->compilation_data.CG_IS_TOKEN_identifier);
		else
			cg->compilation_data.cg_token_iname =
				Hierarchy__make_iname_in(PARSE_LINE_FN_HL,
					RTCommandGrammars__package(cg));
	}
	return cg->compilation_data.cg_token_iname;
}

#line 142 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__set_CG_IS_TOKEN_identifier(command_grammar *cg, wording W) {
	if (cg->compilation_data.cg_token_iname) internal_error("too late to translate");
	WRITE_TO(cg->compilation_data.CG_IS_TOKEN_identifier, "%N", Wordings__first_wn(W));
}

#line 150 "inform7/runtime-module/Chapter 7/Command Grammars.w"
inter_name *RTCommandGrammars__get_consult_fn_iname(command_grammar *cg) {
	if ((cg == NULL) || (cg->cg_is != CG_IS_CONSULT))
		internal_error("cg_token_iname unavailable");
	if (cg->compilation_data.consult_fn_iname == NULL)
		cg->compilation_data.consult_fn_iname =
			Hierarchy__make_iname_in(CONSULT_FN_HL, RTCommandGrammars__package(cg));
	return cg->compilation_data.consult_fn_iname;
}

#line 164 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__compile_all(void) {
	command_grammar *cg;

	LOOP_OVER(cg, command_grammar)
		if (cg->cg_is == CG_IS_TOKEN) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "command grammar for token");
			Sequence__queue_at(&RTCommandGrammars__token_agent,
				STORE_POINTER_command_grammar(cg), desc, cg->where_cg_created);
		}

	LOOP_OVER(cg, command_grammar)
		if (cg->cg_is == CG_IS_COMMAND) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "command grammar for command '%W'", cg->command);
			Sequence__queue_at(&RTCommandGrammars__command_agent,
				STORE_POINTER_command_grammar(cg), desc, cg->where_cg_created);
		}

	LOOP_OVER(cg, command_grammar)
		if (cg->cg_is == CG_IS_CONSULT) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "command grammar for consult at '%W'",
				Node__get_text(cg->where_cg_created));
			Sequence__queue_at(&RTCommandGrammars__consult_agent,
				STORE_POINTER_command_grammar(cg), desc, cg->where_cg_created);
		}

	LOOP_OVER(cg, command_grammar)
		if (cg->cg_is == CG_IS_PROPERTY_NAME) {
			text_stream *desc = Str__new();
			WRITE_TO(desc, "command grammar for property '%W'",
				cg->prn_understood->name);
			Sequence__queue_at(&RTCommandGrammars__property_agent,
				STORE_POINTER_command_grammar(cg), desc, cg->where_cg_created);
		}
}

#line 205 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__token_agent(compilation_subtask *t) {
	command_grammar *cg = RETRIEVE_POINTER_command_grammar(t->data);
	if (CGLines__list_length(cg) == 0) return;
	LOGIF(GRAMMAR, "Compiling command grammar $G\n", cg);

	gpr_kit kit = GPRs__new_kit();
	inter_name *iname = RTCommandGrammars__get_cg_token_iname(cg);
	packaging_state save = Functions__begin(iname);
	GPRs__add_original_var(&kit);
	GPRs__add_standard_vars(&kit);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.rv_s);
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
	EmitCode__up();
	RTCommandGrammars__compile_general(&kit, cg);
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();
	Functions__end(save);
}

#line 236 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__command_agent(compilation_subtask *t) {
	command_grammar *cg = RETRIEVE_POINTER_command_grammar(t->data);
	if (CGLines__list_length(cg) == 0) return;
	LOGIF(GRAMMAR, "Compiling command grammar $G\n", cg);

	package_request *PR = Hierarchy__completion_package(COMMANDS_HAP);
	inter_name *array_iname = Hierarchy__make_iname_in(VERB_DECLARATION_ARRAY_HL, PR);
	packaging_state save = EmitArrays__begin_verb(array_iname, K_value);
	if (Wordings__empty(cg->command)) {
		EmitArrays__dword_entry(TL_IS_8659);
	} else {
		TEMPORARY_TEXT(WD)
		WRITE_TO(WD, "%N", Wordings__first_wn(cg->command));
		EmitArrays__dword_entry(WD);
		DISCARD_TEXT(WD)
		for (int i=0; i<cg->no_aliased_commands; i++) {
			TEMPORARY_TEXT(WD)
			WRITE_TO(WD, "%N", Wordings__first_wn(cg->aliased_command[i]));
			EmitArrays__dword_entry(WD);
			DISCARD_TEXT(WD)
		}
	}
	RTCommandGrammars__compile_general(NULL, cg);
	EmitArrays__end(save);

	if (Wordings__empty(cg->command)) {
		Emit__numeric_constant(Hierarchy__make_iname_in(NO_VERB_VERB_DEFINED_HL, PR),
			(inter_ti) 1);
	}
}

#line 270 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__consult_agent(compilation_subtask *t) {
	command_grammar *cg = RETRIEVE_POINTER_command_grammar(t->data);
	if (CGLines__list_length(cg) == 0) return;
	LOGIF(GRAMMAR, "Compiling command grammar $G\n", cg);

	gpr_kit kit = GPRs__new_kit();
	inter_name *iname = RTCommandGrammars__get_consult_fn_iname(cg);
	packaging_state save = Functions__begin(iname);
	GPRs__add_range_vars(&kit);
	GPRs__add_original_var(&kit);
	GPRs__add_standard_vars(&kit);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit.range_from_s);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.rv_s);
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
	EmitCode__up();
	RTCommandGrammars__compile_general(&kit, cg);
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();
	Functions__end(save);
}

#line 307 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__property_agent(compilation_subtask *t) {
	command_grammar *cg = RETRIEVE_POINTER_command_grammar(t->data);
	if (CGLines__list_length(cg) == 0) return;
	LOGIF(GRAMMAR, "Compiling command grammar $G\n", cg);

	gpr_kit kit = GPRs__new_kit();
	inter_name *iname = RTCommandGrammars__get_property_GPR_fn_iname(cg);
	packaging_state save = Functions__begin(iname);
	GPRs__add_original_var(&kit);
	GPRs__add_standard_vars(&kit);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.rv_s);
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
	EmitCode__up();
	RTCommandGrammars__compile_general(&kit, cg);
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();
	Functions__end(save);
}

#line 341 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__compile_for_value_GPR(gpr_kit *kit, command_grammar *cg) {
	if (cg->cg_is != CG_IS_VALUE) internal_error("not CG_IS_VALUE");

	if (CGLines__list_length(cg) > 0) {
		LOGIF(GRAMMAR, "Compiling command grammar $G\n", cg);
		current_sentence = cg->where_cg_created;
		RTCommandGrammars__compile_general(kit, cg);
	}
}

#line 366 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__compile_for_subject_GPR(gpr_kit *kit, command_grammar *cg) {
	if (cg->cg_is != CG_IS_SUBJECT) internal_error("not CG_IS_SUBJECT");
	inference_subject *subj = cg->subj_understood;
	if (PARSING_DATA_FOR_SUBJ(subj)->understand_as_this_subject != cg)
		internal_error("link between subject and CG broken");

	LOGIF(GRAMMAR, "Parse_name content for $j:\n", subj);
	RTCommandGrammars__compile_general(kit,
		PARSING_DATA_FOR_SUBJ(subj)->understand_as_this_subject);

	inference_subject *infs;
	for (infs = InferenceSubjects__narrowest_broader_subject(subj);
		infs; infs = InferenceSubjects__narrowest_broader_subject(infs)) {
		if (PARSING_DATA_FOR_SUBJ(infs))
			if (PARSING_DATA_FOR_SUBJ(infs)->understand_as_this_subject) {
				LOGIF(GRAMMAR, "And parse_name content inherited from $j:\n", infs);
				RTCommandGrammars__compile_general(kit,
					PARSING_DATA_FOR_SUBJ(infs)->understand_as_this_subject);
			}
	}
}

#line 404 "inform7/runtime-module/Chapter 7/Command Grammars.w"
void RTCommandGrammars__compile_general(gpr_kit *kit, command_grammar *cg) {
	RTCommandGrammarLines__list_assert_ownership(cg);
	CommandGrammars__sort_command_grammar(cg);

	LOG_INDENT;
	LOOP_THROUGH_SORTED_CG_LINES(cgl, cg)
		if (cgl->compilation_data.suppress_compilation == FALSE)
			RTCommandGrammarLines__compile_cg_line(kit, cgl, cg->cg_is,
				CommandGrammars__cg_is_genuinely_verbal(cg));
	LOG_OUTDENT;

	package_request *pack = RTCommandGrammars__package(cg);
	int hl = -1;
	if (cg->cg_is == CG_IS_COMMAND) hl = CG_IS_COMMAND_MD_HL;
	if (cg->cg_is == CG_IS_TOKEN) hl = CG_IS_TOKEN_MD_HL;
	if (cg->cg_is == CG_IS_SUBJECT) hl = CG_IS_SUBJECT_MD_HL;
	if (cg->cg_is == CG_IS_VALUE) hl = CG_IS_VALUE_MD_HL;
	if (cg->cg_is == CG_IS_CONSULT) hl = CG_IS_CONSULT_MD_HL;
	if (cg->cg_is == CG_IS_PROPERTY_NAME) hl = CG_IS_PROPERTY_NAME_MD_HL;
	if (hl >= 0) Hierarchy__apply_metadata_from_number(pack, hl, 1);
	Hierarchy__apply_metadata_from_number(pack, CG_AT_MD_HL,
		(inter_ti) Wordings__first_wn(Node__get_text(cg->where_cg_created)));
	if (cg->cg_is == CG_IS_TOKEN)
		Hierarchy__apply_metadata_from_raw_wording(pack, CG_NAME_MD_HL, cg->token_name);
	if (cg->cg_is == CG_IS_COMMAND) {
		if (Wordings__nonempty(cg->command))
			Hierarchy__apply_metadata_from_wording(pack, CG_COMMAND_MD_HL, cg->command);
		for (int i=0; i<cg->no_aliased_commands; i++) {
			package_request *alias = Hierarchy__package_within(CG_COMMAND_ALIASES_HAP, pack);
			Hierarchy__apply_metadata_from_wording(alias, CG_ALIAS_MD_HL, cg->aliased_command[i]);
		}
	}
	LOOP_THROUGH_SORTED_CG_LINES(cgl, cg)
		if (cgl->compilation_data.belongs_to_cg) {
			package_request *line = Hierarchy__package_within(CG_LINES_HAP, pack);
			cgl->compilation_data.metadata_package = line;
			cgl->compilation_data.xref_iname =
				Hierarchy__make_iname_in(CG_XREF_SYMBOL_HL, line);
			Emit__numeric_constant(cgl->compilation_data.xref_iname, 561);

			if (cgl->resulting_action) {
				package_request *R = Hierarchy__package_within(CG_LINES_PRODUCING_HAP,
					RTActions__package(cgl->resulting_action));
				Hierarchy__apply_metadata_from_iname(R, CG_LINE_PRODUCING_MD_HL,
					cgl->compilation_data.xref_iname);
			}

			wording VW = CommandGrammars__get_verb_text(cgl->compilation_data.belongs_to_cg);
			if (cgl->resulting_action)
				Hierarchy__apply_metadata_from_iname(line, CG_ACTION_MD_HL,
					RTActions__double_sharp(cgl->resulting_action));
			if (Wordings__nonempty(VW))
				Hierarchy__apply_metadata_from_wording(line, CG_TRUE_VERB_MD_HL, VW);
			TEMPORARY_TEXT(text)
			WRITE_TO(text, "%w", Lexer__word_text(cgl->original_text));
			Hierarchy__apply_metadata(line, CG_LINE_TEXT_MD_HL, text);
			DISCARD_TEXT(text)
			Hierarchy__apply_metadata_from_number(line, CG_LINE_AT_MD_HL,
				(inter_ti) cgl->original_text);
			if (cgl->reversed)
				Hierarchy__apply_metadata_from_number(line, CG_LINE_REVERSED_MD_HL, 1);
		}
}

#line 21 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
cg_line_compilation_data RTCommandGrammarLines__new_compilation_data(cg_line *cg) {
	cg_line_compilation_data cglcd;
	cglcd.metadata_package = NULL;
	cglcd.xref_iname = NULL;
	cglcd.suppress_compilation = FALSE;
	cglcd.cond_token_iname = NULL;
	cglcd.cond_token_compiled = FALSE;
	cglcd.mistake_iname = NULL;
	cglcd.belongs_to_cg = NULL;
	cglcd.next_with_action = NULL;
	return cglcd;
}

#line 45 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
int RTCommandGrammarLines__list_take_out_one_word_grammar(command_grammar *cg) {
	int entries_made = 0;
	if (cg->cg_is != CG_IS_SUBJECT)
		internal_error("One-word optimisation applies only to CG_IS_SUBJECT");
	LOOP_THROUGH_UNSORTED_CG_LINES(cgl, cg) {
		int wn = CGLines__cgl_contains_single_unconditional_word(cgl);
		if (wn >= 0) {
			TEMPORARY_TEXT(content)
			WRITE_TO(content, "%w", Lexer__word_text(wn));
			EmitArrays__dword_entry(content); entries_made++;
			DISCARD_TEXT(content)
			cgl->compilation_data.suppress_compilation = TRUE;
		}
	}
	return entries_made;
}

#line 66 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
inter_name *RTCommandGrammarLines__get_cond_token_iname(cg_line *cgl) {
	if (cgl->compilation_data.cond_token_iname == NULL)
		cgl->compilation_data.cond_token_iname =
			Hierarchy__make_iname_in(CONDITIONAL_TOKEN_FN_HL,
				Hierarchy__completion_package(COND_TOKENS_HAP));
	return cgl->compilation_data.cond_token_iname;
}

#line 74 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
inter_name *RTCommandGrammarLines__get_mistake_iname(cg_line *cgl) {
	if (cgl->compilation_data.mistake_iname == NULL)
		cgl->compilation_data.mistake_iname =
			Hierarchy__make_iname_in(MISTAKE_FN_HL,
				Hierarchy__completion_package(MISTAKES_HAP));
	return cgl->compilation_data.mistake_iname;
}

#line 95 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__list_assert_ownership(command_grammar *cg) {
	LOOP_THROUGH_UNSORTED_CG_LINES(cgl, cg)
		cgl->compilation_data.belongs_to_cg = cg;
}

#line 103 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__list_with_action_add(cg_line *list_head, cg_line *cgl) {
	if (list_head == NULL) internal_error("tried to add to null action list");
	while (list_head->compilation_data.next_with_action)
		list_head = list_head->compilation_data.next_with_action;
	list_head->compilation_data.next_with_action = cgl;
}

#line 118 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__compile_cg_line(gpr_kit *kit, cg_line *cgl, int cg_is,
	int genuinely_verbal) {
	LOGIF(GRAMMAR, "Compiling grammar line: $g\n", cgl);

	current_sentence = cgl->where_grammar_specified;
	GPRs__begin_line(kit);

	if (cg_is == CG_IS_COMMAND) 
{
#line 148 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	EmitArrays__iname_entry(Hierarchy__find(VERB_DIRECTIVE_DIVIDER_HL));

}
#line 125 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
	if (cg_is == CG_IS_VALUE) 
{
#line 151 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	if (kit->GV_IS_VALUE_instance_mode) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->instance_s);
				CompileValues__to_code_val(cgl->cgl_type.term[0].what);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
	}

}
#line 126 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
	if (CGLines__conditional(cgl))
		RTCommandGrammarLines__cgl_compile_extra_token_for_condition(kit, cgl, cg_is);
	if (cgl->mistaken)
		RTCommandGrammarLines__cgl_compile_extra_token_for_mistake(cgl, cg_is);

	cg_token *token_from = NULL, *token_to = NULL;
	
{
#line 164 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	cg_token *token = cgl->tokens;
	if ((genuinely_verbal) && (token)) token = token->next_token; 
	token_from = token; token_to = token;
	for (; token; token = token->next_token) token_to = token;

}
#line 133 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;

	if (problem_count == 0)
		RTCommandGrammarLines__compile_token_range(kit, token_from, token_to,
			cg_is, NULL);

	if (cg_is == CG_IS_COMMAND) 
{
#line 170 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	if (RTCommandGrammarLines__cgl_compile_result_of_mistake(kit, cgl) == FALSE) {
		EmitArrays__iname_entry(Hierarchy__find(VERB_DIRECTIVE_RESULT_HL));
		EmitArrays__iname_entry(RTActions__double_sharp(cgl->resulting_action));
		if (cgl->reversed) {
			EmitArrays__iname_entry(Hierarchy__find(VERB_DIRECTIVE_REVERSE_HL));
		}
	}

}
#line 139 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
	if ((cg_is == CG_IS_PROPERTY_NAME) || (cg_is == CG_IS_TOKEN))
		
{
#line 179 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, kit->rv_s);
	EmitCode__up();
	EmitCode__place_label(kit->fail_label);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->original_wn_s);
	EmitCode__up();

}
#line 141 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
	if (cg_is == CG_IS_CONSULT) 
{
#line 196 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(OR_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->range_words_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__val_symbol(K_value, kit->range_from_s);
				EmitCode__up();
				EmitCode__val_symbol(K_value, kit->range_words_s);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->rv_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__place_label(kit->fail_label);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->original_wn_s);
	EmitCode__up();

}
#line 142 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
	if (cg_is == CG_IS_SUBJECT) 
{
#line 237 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	ParseName__compile_reset_code_after_failed_line(kit, cgl->pluralised);

}
#line 143 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
	if (cg_is == CG_IS_VALUE) 
{
#line 240 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
		CompileValues__to_code_val(cgl->cgl_type.term[0].what);
	EmitCode__up();
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(GPR_NUMBER_HL));
	EmitCode__up();
	EmitCode__place_label(kit->fail_label);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->original_wn_s);
	EmitCode__up();

	if (kit->GV_IS_VALUE_instance_mode) {
		EmitCode__up(); EmitCode__up();
	}

}
#line 144 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
}

#line 284 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__cgl_compile_extra_token_for_mistake(cg_line *cgl, int cg_is) {
	EmitArrays__iname_entry(RTCommandGrammarLines__get_mistake_iname(cgl));
	text_stream *desc = Str__new();
	WRITE_TO(desc, "mistake token %d", 100 + cgl->allocation_id);
	Sequence__queue(&RTCommandGrammarLines__mistake_agent, STORE_POINTER_cg_line(cgl), desc);
}
void RTCommandGrammarLines__mistake_agent(compilation_subtask *t) {
	cg_line *cgl = RETRIEVE_POINTER_cg_line(t->data);
	packaging_state save = Functions__begin(RTCommandGrammarLines__get_mistake_iname(cgl));

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NE_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_number, Hierarchy__find(UNDERSTAND_AS_MISTAKE_NUMBER_HL));
		EmitCode__val_number((inter_ti) (100 + cgl->allocation_id));
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
	EmitCode__up();

	Functions__end(save);
}

#line 328 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
int RTCommandGrammarLines__cgl_compile_result_of_mistake(gpr_kit *kit, cg_line *cgl) {
	if (cgl->mistaken) {
		EmitArrays__iname_entry(Hierarchy__find(VERB_DIRECTIVE_RESULT_HL));
		EmitArrays__iname_entry(Hierarchy__find(MISTAKEACTION_HL));
		return TRUE;
	}
	return FALSE;
}

#line 343 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__MistakeActionSub(void) {
	inter_name *iname = Hierarchy__find(MISTAKEACTIONSUB_HL);
	packaging_state save = Functions__begin(iname);

	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(UNDERSTAND_AS_MISTAKE_NUMBER_HL));
		EmitCode__code();
		EmitCode__down();
			cg_line *cgl;
			LOOP_OVER(cgl, cg_line)
				if (cgl->mistaken) {
					current_sentence = cgl->where_grammar_specified;
					parse_node *spec = NULL;
					if (Wordings__empty(cgl->mistake_response_text))
						spec = Specifications__new_UNKNOWN(cgl->mistake_response_text);
					else if (Preform__parse_nt_against_word_range(s_value_NTM, cgl->mistake_response_text, NULL, NULL)) spec = most_recent_result_p;
					else spec = Specifications__new_UNKNOWN(cgl->mistake_response_text);
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) (100+cgl->allocation_id));
						EmitCode__code();
						EmitCode__down();
							EmitCode__call(Hierarchy__find(PARSERERROR_HL));
							EmitCode__down();
								CompileValues__to_code_val_of_kind(spec, K_text);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				}

			EmitCode__inv(DEFAULT_BIP);
			EmitCode__down();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8660);
					EmitCode__up();
					EmitCode__rtrue();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_number, Hierarchy__find(SAY__P_HL));
		EmitCode__val_number(1);
	EmitCode__up();

	Functions__end(save);

	inter_name *ma_iname = Hierarchy__find(MISTAKEACTION_HL);
	Emit__unchecked_numeric_constant(ma_iname, 10000);
	Hierarchy__make_available(ma_iname);
}

#line 418 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__cgl_compile_extra_token_for_condition(gpr_kit *kit, cg_line *cgl,
	int cg_is) {
	if (cg_is == CG_IS_COMMAND) {
		EmitArrays__iname_entry(RTCommandGrammarLines__get_cond_token_iname(cgl));
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__call(RTCommandGrammarLines__get_cond_token_iname(cgl));
				EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(kit->fail_label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
	if (cgl->compilation_data.cond_token_compiled == FALSE) {
		cgl->compilation_data.cond_token_compiled = TRUE;
		text_stream *desc = Str__new();
		WRITE_TO(desc, "conditional token %W", Node__get_text(CGLines__get_understand_cond(cgl)));
		Sequence__queue(&RTCommandGrammarLines__cond_agent, STORE_POINTER_cg_line(cgl), desc);
	}
}

#line 451 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__cond_agent(compilation_subtask *t) {
	cg_line *cgl = RETRIEVE_POINTER_cg_line(t->data);
	current_sentence = cgl->where_grammar_specified;

	packaging_state save = Functions__begin(RTCommandGrammarLines__get_cond_token_iname(cgl));

	parse_node *spec = CGLines__get_understand_cond(cgl);
	pcalc_prop *prop = cgl->understand_when_prop;

	if ((spec) || (prop)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			if ((spec) && (prop)) {
				EmitCode__inv(AND_BIP);
				EmitCode__down();
			}
			if (spec) CompileValues__to_code_val_of_kind(spec, K_truth_state);
			if (prop) CompilePropositions__to_test_as_condition(Rvalues__new_self_object_constant(), prop);
			if ((spec) && (prop)) {
				EmitCode__up();
			}
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

	Functions__end(save);
}

#line 501 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
inter_name *RTCommandGrammarLines__slash(cg_token *from_token, cg_token *to_token) {
	slash_gpr *sgpr = CREATE(slash_gpr);
	sgpr->first_choice = from_token;
	sgpr->last_choice = to_token;
	package_request *PR = Hierarchy__local_package(SLASH_TOKENS_HAP);
	sgpr->sgpr_iname = Hierarchy__make_iname_in(SLASH_FN_HL, PR);
	text_stream *desc = Str__new();
	WRITE_TO(desc, "slash GPR %d", sgpr->allocation_id);
	Sequence__queue(&RTCommandGrammarLines__slash_GPR_agent, STORE_POINTER_slash_gpr(sgpr), desc);
	return sgpr->sgpr_iname;
}

#line 513 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__slash_GPR_agent(compilation_subtask *t) {
	slash_gpr *sgpr = RETRIEVE_POINTER_slash_gpr(t->data);
	packaging_state save = Functions__begin(sgpr->sgpr_iname);
	gpr_kit kit = GPRs__new_kit();
	GPRs__add_original_var(&kit);
	GPRs__add_standard_vars(&kit);
	RTCommandGrammarLines__compile_token_range(&kit,
		sgpr->first_choice, sgpr->last_choice, CG_IS_TOKEN, kit.group_wn_s);
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
	EmitCode__up();
	Functions__end(save);
}

#line 535 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
void RTCommandGrammarLines__compile_token_range(gpr_kit *kit,
	cg_token *token_from, cg_token *token_to, int cg_is, inter_symbol *group_wn_s) {
	int code_mode = TRUE; if (cg_is == CG_IS_COMMAND) code_mode = FALSE;
	int slash_equivalence_class = 0;
	int alternative_number = 0;
	int empty_text_allowed_in_class = FALSE;
	inter_symbol *next_reserved_label = NULL;
	inter_symbol *eog_reserved_label = NULL;
	LOGIF(GRAMMAR_CONSTRUCTION, "Compiling token range $c -> $c\n", token_from, token_to);
	LOG_INDENT;
	for (cg_token *token = token_from;
		((token) && (token != token_to->next_token));
		token = token->next_token) {
		LOGIF(GRAMMAR_CONSTRUCTION, "Compiling token $c\n", token);
		int first_token_in_class = TRUE, last_token_in_class = TRUE;

		if (token->slash_class != 0) 
{
#line 576 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	first_token_in_class = FALSE;
	last_token_in_class = FALSE;
	if ((token->next_token == NULL) ||
		(token->next_token->slash_class != token->slash_class))
		last_token_in_class = TRUE;
	if (token->slash_class != slash_equivalence_class) {
		first_token_in_class = TRUE;
		empty_text_allowed_in_class = token->slash_dash_dash;
	}
	slash_equivalence_class = token->slash_class;

}
#line 551 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"

		else 
{
#line 588 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	slash_equivalence_class = 0;
	empty_text_allowed_in_class = FALSE;

}
#line 552 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
		if (first_token_in_class) alternative_number = 1;
		else alternative_number++;

		inter_symbol *jump_on_fail = NULL;
		if (kit) jump_on_fail = kit->fail_label;

		if (slash_equivalence_class > 0) 
{
#line 592 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	if (code_mode) {
		if (first_token_in_class) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->group_wn_s);
				EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__up();
		}
		if (next_reserved_label) EmitCode__place_label(next_reserved_label);
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".class_%d_%d_%d", kit->current_grammar_block,
			slash_equivalence_class, alternative_number+1);
		next_reserved_label = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)

		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__val_symbol(K_value, kit->group_wn_s);
		EmitCode__up();

		if ((last_token_in_class == FALSE) || (empty_text_allowed_in_class)) {
			jump_on_fail = next_reserved_label;
		}
	}

}
#line 559 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;

		if ((empty_text_allowed_in_class) && (code_mode == FALSE)) {
			
{
#line 619 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	struct cg_token *first_choice = token;
	struct cg_token *last_choice = token;
	while ((token->next_token) &&
			(token->next_token->slash_class == token->slash_class))
		token = token->next_token;
	last_choice = token;
	inter_name *iname = RTCommandGrammarLines__slash(first_choice, last_choice);
	EmitArrays__iname_entry(iname);
	last_token_in_class = TRUE;

}
#line 562 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
		} else {
			int consult_mode = (cg_is == CG_IS_CONSULT)?TRUE:FALSE;
			if (problem_count == 0)
				RTCommandGrammarTokens__compile(kit, token, code_mode,
					jump_on_fail, consult_mode);
		}

		if (slash_equivalence_class > 0) 
{
#line 630 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	if (code_mode) {
		if (last_token_in_class) {
			if (empty_text_allowed_in_class) {
				
{
#line 654 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	if (eog_reserved_label == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".class_%d_%d_end",
			kit->current_grammar_block, slash_equivalence_class);
		eog_reserved_label = EmitCode__reserve_label(L);
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(eog_reserved_label);
	EmitCode__up();

}
#line 633 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
				if (next_reserved_label)
					EmitCode__place_label(next_reserved_label);
				next_reserved_label = NULL;
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__val_symbol(K_value, kit->group_wn_s);
				EmitCode__up();
			}
			if (eog_reserved_label) EmitCode__place_label(eog_reserved_label);
			eog_reserved_label = NULL;
		} else {
			
{
#line 654 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
	if (eog_reserved_label == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".class_%d_%d_end",
			kit->current_grammar_block, slash_equivalence_class);
		eog_reserved_label = EmitCode__reserve_label(L);
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(eog_reserved_label);
	EmitCode__up();

}
#line 646 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
		}
	} else {
		if (last_token_in_class == FALSE)
			EmitArrays__iname_entry(Hierarchy__find(VERB_DIRECTIVE_SLASH_HL));
	}

}
#line 570 "inform7/runtime-module/Chapter 7/Command Grammar Lines.w"
;
	}
	LOG_OUTDENT;
}

#line 12 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
int ol_loop_counter = 0;
void RTCommandGrammarTokens__compile(gpr_kit *kit, cg_token *cgt, int code_mode,
	inter_symbol *failure_label, int consult_mode) {

	if (CGTokens__is_literal(cgt)) 
{
#line 42 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	int wn = Wordings__first_wn(CGTokens__text(cgt));
	if (code_mode) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
				TEMPORARY_TEXT(N)
				WRITE_TO(N, "%N", wn);
				EmitCode__val_dword(N);
				DISCARD_TEXT(N)
			EmitCode__up();
			
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 54 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__up();
	} else {
		TEMPORARY_TEXT(WT)
		WRITE_TO(WT, "%N", wn);
		EmitArrays__dword_entry(WT);
		DISCARD_TEXT(WT)
	}
	return;

}
#line 16 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

	binary_predicate *bp = cgt->token_relation;
	if (bp) 
{
#line 95 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__call(Hierarchy__find(ARTICLEDESCRIPTORS_HL));
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->w_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	if (bp == R_containment) {
		
{
#line 141 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NOT_BIP);
		EmitCode__down();
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
				EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(CONTAINER_HL));
			EmitCode__up();
		EmitCode__up();
		
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 152 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 102 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	}
	if (bp == R_support) {
		
{
#line 159 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NOT_BIP);
		EmitCode__down();
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
				EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(SUPPORTER_HL));
			EmitCode__up();
		EmitCode__up();
		
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 170 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 105 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	}
	if ((bp == a_has_b_predicate) || (bp == R_wearing) || (bp == R_carrying)) {
		
{
#line 178 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NOT_BIP);
		EmitCode__down();
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
				EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(ANIMATE_HL));
			EmitCode__up();
		EmitCode__up();
		
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 189 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 108 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	}
	if ((bp == R_containment) ||
		(bp == R_support) ||
		(bp == a_has_b_predicate) ||
		(bp == R_wearing) ||
		(bp == R_carrying)) {
		
{
#line 207 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	TEMPORARY_TEXT(L)
	WRITE_TO(L, ".ol_mm_%d", ol_loop_counter++);
	inter_symbol *success_label = EmitCode__reserve_label(L);
	DISCARD_TEXT(L)

	EmitCode__inv(OBJECTLOOP_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__val_iname(K_value, RTKindDeclarations__iname(K_object));
		EmitCode__inv(IN_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->rv_s);
			EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			if (bp == R_carrying) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(PROPERTYVALUE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
						EmitCode__val_symbol(K_value, kit->rv_s);
						EmitCode__val_iname(K_value, RTProperties__iname(P_worn));
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(CONTINUE_BIP);
					EmitCode__up();
				EmitCode__up();
			}
			if (bp == R_wearing) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(NOT_BIP);
					EmitCode__down();
						EmitCode__inv(PROPERTYVALUE_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
							EmitCode__val_symbol(K_value, kit->rv_s);
							EmitCode__val_iname(K_value, RTProperties__iname(P_worn));
						EmitCode__up();
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(CONTINUE_BIP);
					EmitCode__up();
				EmitCode__up();
			}
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__val_symbol(K_value, kit->w_s);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__inv(PLUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, kit->w_s);
					EmitCode__call(Hierarchy__find(TRYGIVENOBJECT_HL));
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->rv_s);
						EmitCode__val_true();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(JUMP_BIP);
					EmitCode__down();
						EmitCode__lab(success_label);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__val_number(0);
	EmitCode__up();
	
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 296 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__place_label(success_label);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 115 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	} else if (bp == R_incorporation) {
		
{
#line 312 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	TEMPORARY_TEXT(L)
	WRITE_TO(L, ".ol_mm_%d", ol_loop_counter++);
	inter_symbol *success_label = EmitCode__reserve_label(L);
	DISCARD_TEXT(L)
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__inv(PROPERTYVALUE_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
			EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_value, Hierarchy__find(COMPONENT_CHILD_HL));
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, kit->rv_s);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__val_symbol(K_value, kit->w_s);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__inv(PLUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, kit->w_s);
					EmitCode__call(Hierarchy__find(TRYGIVENOBJECT_HL));
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->rv_s);
						EmitCode__val_true();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(JUMP_BIP);
					EmitCode__down();
						EmitCode__lab(success_label);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->rv_s);
				EmitCode__inv(PROPERTYVALUE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
					EmitCode__val_symbol(K_value, kit->rv_s);
					EmitCode__val_iname(K_value, Hierarchy__find(COMPONENT_SIBLING_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__val_number(0);
	EmitCode__up();
	
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 381 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__place_label(success_label);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 117 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	} else if ((BinaryPredicates__get_reversal(bp) == R_containment) ||
		(BinaryPredicates__get_reversal(bp) == R_support) ||
		(BinaryPredicates__get_reversal(bp) == a_has_b_predicate) ||
		(BinaryPredicates__get_reversal(bp) == R_wearing) ||
		(BinaryPredicates__get_reversal(bp) == R_carrying)) {
		if (BinaryPredicates__get_reversal(bp) == R_carrying) {
			
{
#line 400 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(PROPERTYVALUE_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
			EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_value, RTProperties__iname(P_worn));
		EmitCode__up();
		
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 408 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 124 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		}
		if (BinaryPredicates__get_reversal(bp) == R_wearing) {
			
{
#line 414 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NOT_BIP);
		EmitCode__down();
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
				EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
				EmitCode__val_iname(K_value, RTProperties__iname(P_worn));
			EmitCode__up();
		EmitCode__up();
		
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 425 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 127 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		}
		
{
#line 431 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__inv(PARENT_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->w_s);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->w_s);
			EmitCode__call(Hierarchy__find(TRYGIVENOBJECT_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->rv_s);
				EmitCode__val_true();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__val_symbol(K_value, kit->w_s);
		EmitCode__up();
		
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 465 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 129 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	} else if (BinaryPredicates__get_reversal(bp) == R_incorporation) {
		
{
#line 472 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->rv_s);
		EmitCode__inv(PROPERTYVALUE_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
			EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_value, Hierarchy__find(COMPONENT_PARENT_HL));
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->w_s);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->w_s);
			EmitCode__call(Hierarchy__find(TRYGIVENOBJECT_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->rv_s);
				EmitCode__val_true();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__val_symbol(K_value, kit->w_s);
		EmitCode__up();
		
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 507 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 131 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	} else {
	    
{
#line 518 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	TEMPORARY_TEXT(L)
	WRITE_TO(L, ".ol_mm_%d", ol_loop_counter++);
	inter_symbol *success_label = EmitCode__reserve_label(L);
	DISCARD_TEXT(L)

	if ((BinaryPredicates__get_test_function(bp)) ||
		(BinaryPredicates__get_test_function(BinaryPredicates__get_reversal(bp))))
		
{
#line 531 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	i6_schema *i6s;
	int reverse = FALSE;
	i6s = BinaryPredicates__get_test_function(bp);
	LOGIF(GRAMMAR_CONSTRUCTION, "Read I6s $i from $2\n", i6s, bp);
	if ((i6s == NULL) &&
		(BinaryPredicates__get_test_function(BinaryPredicates__get_reversal(bp)))) {
		reverse = TRUE;
		i6s = BinaryPredicates__get_test_function(BinaryPredicates__get_reversal(bp));
		LOGIF(GRAMMAR_CONSTRUCTION, "But read I6s $i from reversal\n", i6s);
	}
	if (i6s) 
{
#line 544 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	kind *K = BinaryPredicates__term_kind(bp, 1);
	if (Kinds__Behaviour__is_subkind_of_object(K)) {
		LOGIF(GRAMMAR_CONSTRUCTION, "Term 1 of BP is %u\n", K);
		EmitCode__inv(OBJECTLOOPX_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_iname(K_value, RTKindDeclarations__iname(K));
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						pcalc_term rv_term = Terms__new_constant(
							Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, kit->rv_lv));
						pcalc_term self_term = Terms__new_constant(
							Rvalues__new_self_object_constant());
						if (reverse)
							CompileSchemas__from_terms_in_val_context(i6s, &rv_term, &self_term);
						else
							CompileSchemas__from_terms_in_val_context(i6s, &self_term, &rv_term);
						EmitCode__val_false();
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(CONTINUE_BIP);
					EmitCode__up();
				EmitCode__up();
		
{
#line 671 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__up();

				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__inv(PLUS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->w_s);
						EmitCode__call(Hierarchy__find(TRYGIVENOBJECT_HL));
						EmitCode__down();
							EmitCode__val_symbol(K_value, kit->rv_s);
							EmitCode__val_true();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();

				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(GT_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
						EmitCode__val_symbol(K_value, kit->w_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(JUMP_BIP);
						EmitCode__down();
							EmitCode__lab(success_label);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();

			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_number(0);
		EmitCode__up();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 714 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__place_label(success_label);
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_number(0);
		EmitCode__up();

}
#line 572 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	} else internal_error("unimplemented for non-objects");
	return;

}
#line 541 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

}
#line 525 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	if (ExplicitRelations__get_i6_storage_property(bp))
		
{
#line 577 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	property *prn = ExplicitRelations__get_i6_storage_property(bp);
	int reverse = FALSE;
	if (BinaryPredicates__is_the_wrong_way_round(bp)) reverse = TRUE;
	if (ExplicitRelations__get_form_of_relation(bp) == Relation_VtoO) {
		if (reverse) reverse = FALSE; else reverse = TRUE;
	}
	if (prn) {
		if (reverse) 
{
#line 589 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(PROPERTYEXISTS_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
				EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
				EmitCode__val_iname(K_value, RTProperties__iname(prn));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();

				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, kit->rv_s);
					EmitCode__inv(PROPERTYVALUE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
						EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
						EmitCode__val_iname(K_value, RTProperties__iname(prn));
					EmitCode__up();
				EmitCode__up();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->rv_s);
						EmitCode__val_false();
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 619 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
					EmitCode__up();
				EmitCode__up();

		
{
#line 671 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__up();

				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__inv(PLUS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->w_s);
						EmitCode__call(Hierarchy__find(TRYGIVENOBJECT_HL));
						EmitCode__down();
							EmitCode__val_symbol(K_value, kit->rv_s);
							EmitCode__val_true();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();

				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(GT_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
						EmitCode__val_symbol(K_value, kit->w_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(JUMP_BIP);
						EmitCode__down();
							EmitCode__lab(success_label);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();

			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_number(0);
		EmitCode__up();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 714 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__place_label(success_label);
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_number(0);
		EmitCode__up();

}
#line 623 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		return;

}
#line 584 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"

		else 
{
#line 627 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
		kind *K = BinaryPredicates__term_kind(bp, 1);
		EmitCode__inv(OBJECTLOOPX_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_iname(K_value, RTKindDeclarations__iname(K));
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						EmitCode__inv(AND_BIP);
						EmitCode__down();
							EmitCode__inv(PROPERTYEXISTS_BIP);
							EmitCode__down();
								EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
								EmitCode__val_symbol(K_value, kit->rv_s);
								EmitCode__val_iname(K_value, RTProperties__iname(prn));
							EmitCode__up();
							EmitCode__inv(EQ_BIP);
							EmitCode__down();
								EmitCode__inv(PROPERTYVALUE_BIP);
								EmitCode__down();
									EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
									EmitCode__val_symbol(K_value, kit->rv_s);
									EmitCode__val_iname(K_value, RTProperties__iname(prn));
								EmitCode__up();
								EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
							EmitCode__up();
						EmitCode__up();
						EmitCode__val_false();
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(CONTINUE_BIP);
					EmitCode__up();
				EmitCode__up();

		
{
#line 671 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__up();

				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
					EmitCode__inv(PLUS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->w_s);
						EmitCode__call(Hierarchy__find(TRYGIVENOBJECT_HL));
						EmitCode__down();
							EmitCode__val_symbol(K_value, kit->rv_s);
							EmitCode__val_true();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();

				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(GT_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
						EmitCode__val_symbol(K_value, kit->w_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(JUMP_BIP);
						EmitCode__down();
							EmitCode__lab(success_label);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();

			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_number(0);
		EmitCode__up();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 714 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__place_label(success_label);
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_number(0);
		EmitCode__up();

}
#line 665 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		return;

}
#line 585 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	}

}
#line 527 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	internal_error("unimplemented relation token");

}
#line 133 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	}
	return;

}
#line 19 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

	parse_node *spec = cgt->what_token_describes;
	if (cgt->defined_by) spec = ParsingPlugin__rvalue_from_command_grammar(cgt->defined_by);

	if (CGTokens__is_I6_parser_token(cgt))
		
{
#line 725 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	inter_name *i6_token_iname = RTCommandGrammars__iname_for_I6_parser_token(cgt);
	if (code_mode) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->w_s);
			EmitCode__call(Hierarchy__find(PARSETOKENSTOPPED_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(ELEMENTARY_TT_HL));
				EmitCode__val_iname(K_value, i6_token_iname);
			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__val_iname(K_number, Hierarchy__find(GPR_FAIL_HL));
			EmitCode__up();
			
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 743 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_symbol(K_value, kit->w_s);
		EmitCode__up();
	} else {
		EmitArrays__iname_entry(i6_token_iname);
	}
	return;

}
#line 25 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

	if (Specifications__is_description(spec))
		
{
#line 759 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	if (Descriptions__is_qualified(spec)) 
{
#line 772 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	if (code_mode) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->w_s);
			NounFilterTokens__function_and_filter(cgt->noun_filter);
		EmitCode__up();
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__val_iname(K_number, Hierarchy__find(GPR_FAIL_HL));
			EmitCode__up();
			
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 785 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_symbol(K_value, kit->w_s);
		EmitCode__up();
	} else {
		NounFilterTokens__array_entry(cgt->noun_filter);
	}
	return;

}
#line 759 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

	kind *K = Specifications__to_kind(spec);
	if (Kinds__Behaviour__is_object(K)) 
{
#line 801 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	if (code_mode) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->w_s);
			NounFilterTokens__function_and_filter(cgt->noun_filter);
		EmitCode__up();
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__val_iname(K_number, Hierarchy__find(GPR_FAIL_HL));
			EmitCode__up();
			
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 814 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_symbol(K_value, kit->w_s);
		EmitCode__up();
	} else {
		NounFilterTokens__array_entry(cgt->noun_filter);
	}
	return;

}
#line 762 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	if (K) 
{
#line 829 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	inter_name *GPR = RTKindConstructors__GPR_iname(K, TRUE);
	if (code_mode) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->w_s);
			EmitCode__call(Hierarchy__find(PARSETOKENSTOPPED_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(GPR_TT_HL));
				EmitCode__val_iname(K_value, GPR);
			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__val_iname(K_number, Hierarchy__find(GPR_NUMBER_HL));
			EmitCode__up();
			
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 847 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_iname(K_number, Hierarchy__find(GPR_NUMBER_HL));
		EmitCode__up();
	} else {
		EmitArrays__iname_entry(GPR);
	}
	return;

}
#line 763 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

	internal_error("unimplemented description token");
	return;

}
#line 28 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

	if (cgt->defined_by)
		
{
#line 864 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	command_grammar *cg = cgt->defined_by;
	if (code_mode) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->w_s);
			EmitCode__call(Hierarchy__find(PARSETOKENSTOPPED_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(GPR_TT_HL));
				EmitCode__val_iname(K_value, RTCommandGrammars__get_cg_token_iname(cg));
			EmitCode__up();
		EmitCode__up();
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__val_iname(K_number, Hierarchy__find(GPR_FAIL_HL));
			EmitCode__up();
			
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 882 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__up();

		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__val_iname(K_number, Hierarchy__find(GPR_PREPOSITION_HL));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, kit->rv_s);
					EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitArrays__iname_entry(RTCommandGrammars__get_cg_token_iname(cg));
	}
	return;

}
#line 31 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

	if ((Node__is(spec, CONSTANT_NT)) && (Rvalues__is_object(spec)))
		
{
#line 907 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	if (code_mode) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->w_s);
			NounFilterTokens__function_and_filter(cgt->noun_filter);
		EmitCode__up();
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->w_s);
				EmitCode__val_iname(K_number, Hierarchy__find(GPR_FAIL_HL));
			EmitCode__up();
			
{
#line 65 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__code();
	EmitCode__down();
		
{
#line 71 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(failure_label);
	EmitCode__up();

}
#line 67 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
	EmitCode__up();

}
#line 920 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->rv_s);
			EmitCode__val_symbol(K_value, kit->w_s);
		EmitCode__up();
	} else {
		NounFilterTokens__array_entry(cgt->noun_filter);
	}
	return;

}
#line 34 "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w"
;

	internal_error("unimplemented token");
}

#line 11 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
void KindGPRs__number(void) {
	inter_name *iname = Hierarchy__find(DECIMAL_TOKEN_INNER_HL);
	packaging_state save = Functions__begin(iname);
	gpr_kit kit = GPRs__new_kit();
	GPRs__add_original_var(&kit);
	command_grammar *cg = CommandGrammars__get_parsing_grammar(K_number);
	if (cg) 
{
#line 24 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	GPRs__add_standard_vars(&kit);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	RTCommandGrammars__compile_for_value_GPR(&kit, cg);

}
#line 17 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 33 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

}
#line 18 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	Functions__end(save);
	Hierarchy__make_available(iname);
}

#line 41 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
void KindGPRs__time(void) {
	inter_name *iname = Hierarchy__find(TIME_TOKEN_INNER_HL);
	packaging_state save = Functions__begin(iname);
	gpr_kit kit = GPRs__new_kit();
	GPRs__add_original_var(&kit);
	kind *K = TimesOfDay__kind();
	if (K) {
		command_grammar *cg = CommandGrammars__get_parsing_grammar(K);
		if (cg) 
{
#line 24 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	GPRs__add_standard_vars(&kit);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	RTCommandGrammars__compile_for_value_GPR(&kit, cg);

}
#line 49 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	}
	
{
#line 33 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

}
#line 51 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	Functions__end(save);
	Hierarchy__make_available(iname);
}

#line 59 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
void KindGPRs__truth_state(void) {
	inter_name *iname = Hierarchy__find(TRUTH_STATE_TOKEN_INNER_HL);
	packaging_state save = Functions__begin(iname);
	gpr_kit kit = GPRs__new_kit();
	GPRs__add_original_var(&kit);
	command_grammar *cg = CommandGrammars__get_parsing_grammar(K_truth_state);
	if (cg) 
{
#line 24 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	GPRs__add_standard_vars(&kit);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	RTCommandGrammars__compile_for_value_GPR(&kit, cg);

}
#line 65 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 33 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

}
#line 66 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	Functions__end(save);
	Hierarchy__make_available(iname);
}

#line 82 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
void KindGPRs__quasinumerical_agent(compilation_subtask *t) {
	kind *K = RETRIEVE_POINTER_kind(t->data);
	if (RTKindConstructors__GPR_provided_by_kit(K)) return;
	if (Kinds__Behaviour__is_quasinumerical(K) == FALSE) internal_error("miscall");
	inter_name *iname = RTKindConstructors__GPR_iname(K, FALSE);
	packaging_state save = Functions__begin(iname);
	gpr_kit kit = GPRs__new_kit();
	GPRs__add_original_var(&kit);
	GPRs__add_standard_vars(&kit);
	GPRs__add_LP_vars(&kit);
	
{
#line 124 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();

}
#line 92 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 124 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();

}
#line 93 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 131 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	command_grammar *cg = CommandGrammars__get_parsing_grammar(K);
	if (cg) {
		RTCommandGrammars__compile_for_value_GPR(&kit, cg);
		
{
#line 138 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit.original_wn_s);
	EmitCode__up();

}
#line 134 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	}

}
#line 94 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	literal_pattern *lp;
	LITERAL_FORMS_LOOP(lp, K) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit.rv_s);
			EmitCode__call(RTLiteralPatterns__parse_fn_iname(lp, TRUE));
		EmitCode__up();
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit.rv_s);
				EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, kit.rv_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
		
{
#line 138 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit.original_wn_s);
	EmitCode__up();

}
#line 117 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	}
	
{
#line 145 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

}
#line 119 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	Functions__end(save);
}

#line 153 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
void KindGPRs__enumeration_agent(compilation_subtask *t) {
	kind *K = RETRIEVE_POINTER_kind(t->data);
	if (RTKindConstructors__GPR_provided_by_kit(K)) return;
	if (Kinds__Behaviour__is_an_enumeration(K) == FALSE) internal_error("miscall");
	
{
#line 166 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	inter_name *iname = RTKindConstructors__GPR_iname(K, FALSE);
	packaging_state save = Functions__begin(iname);
	gpr_kit kit = GPRs__new_kit();
	GPRs__add_original_var(&kit);
	GPRs__add_standard_vars(&kit);
	
{
#line 124 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();

}
#line 171 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 131 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	command_grammar *cg = CommandGrammars__get_parsing_grammar(K);
	if (cg) {
		RTCommandGrammars__compile_for_value_GPR(&kit, cg);
		
{
#line 138 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit.original_wn_s);
	EmitCode__up();

}
#line 134 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	}

}
#line 172 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 205 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	int next_label = 1;

	int longest = 0;
	instance *I;
	LOOP_OVER_INSTANCES(I, K) {
		wording NW = Instances__get_name_in_play(I, FALSE);
		int L = Wordings__length(NW);
		if (L > longest) longest = L;
	}
	for (int len = longest; len >= 1; len--) {
		LOOP_OVER_INSTANCES(I, K) {
			wording NW = Instances__get_name_in_play(I, FALSE);
			if (Wordings__length(NW) == len) {
				if (kit.GV_IS_VALUE_instance_mode) {
					
{
#line 269 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit.instance_s);
			EmitCode__val_iname(K_value, RTInstances__value_iname(I));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();

}
#line 219 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
					
{
#line 231 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	TEMPORARY_TEXT(L)
	WRITE_TO(L, ".Failed_%d", next_label++);
	inter_symbol *failure_label = EmitCode__reserve_label(L);
	DISCARD_TEXT(L)

	LOOP_THROUGH_WORDING(k, NW) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
				TEMPORARY_TEXT(W)
				WRITE_TO(W, "%N", k);
				EmitCode__val_dword(W);
				DISCARD_TEXT(W)
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(failure_label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
		EmitCode__val_iname(K_value, RTInstances__value_iname(I));
	EmitCode__up();
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
	EmitCode__up();

	EmitCode__place_label(failure_label);

}
#line 220 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
					
{
#line 280 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
			
{
#line 145 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

}
#line 280 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
		EmitCode__up();
	EmitCode__up();

}
#line 221 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
				} else {
					
{
#line 231 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	TEMPORARY_TEXT(L)
	WRITE_TO(L, ".Failed_%d", next_label++);
	inter_symbol *failure_label = EmitCode__reserve_label(L);
	DISCARD_TEXT(L)

	LOOP_THROUGH_WORDING(k, NW) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
				TEMPORARY_TEXT(W)
				WRITE_TO(W, "%N", k);
				EmitCode__val_dword(W);
				DISCARD_TEXT(W)
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(failure_label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
		EmitCode__val_iname(K_value, RTInstances__value_iname(I));
	EmitCode__up();
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
	EmitCode__up();

	EmitCode__place_label(failure_label);

}
#line 223 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
					
{
#line 138 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit.original_wn_s);
	EmitCode__up();

}
#line 224 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
				}
			}
		}
	}

}
#line 173 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 145 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

}
#line 174 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	Functions__end(save);

}
#line 157 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 188 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	inter_name *iname = RTKindConstructors__instance_GPR_iname(K, FALSE);
	packaging_state save = Functions__begin(iname);
	gpr_kit kit = GPRs__new_kit();
	GPRs__add_instance_var(&kit);
	GPRs__add_original_var(&kit);
	GPRs__add_standard_vars(&kit);
	kit.GV_IS_VALUE_instance_mode = TRUE;
	
{
#line 124 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit.original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();

}
#line 195 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 131 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	command_grammar *cg = CommandGrammars__get_parsing_grammar(K);
	if (cg) {
		RTCommandGrammars__compile_for_value_GPR(&kit, cg);
		
{
#line 138 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit.original_wn_s);
	EmitCode__up();

}
#line 134 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	}

}
#line 196 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 205 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	int next_label = 1;

	int longest = 0;
	instance *I;
	LOOP_OVER_INSTANCES(I, K) {
		wording NW = Instances__get_name_in_play(I, FALSE);
		int L = Wordings__length(NW);
		if (L > longest) longest = L;
	}
	for (int len = longest; len >= 1; len--) {
		LOOP_OVER_INSTANCES(I, K) {
			wording NW = Instances__get_name_in_play(I, FALSE);
			if (Wordings__length(NW) == len) {
				if (kit.GV_IS_VALUE_instance_mode) {
					
{
#line 269 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit.instance_s);
			EmitCode__val_iname(K_value, RTInstances__value_iname(I));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();

}
#line 219 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
					
{
#line 231 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	TEMPORARY_TEXT(L)
	WRITE_TO(L, ".Failed_%d", next_label++);
	inter_symbol *failure_label = EmitCode__reserve_label(L);
	DISCARD_TEXT(L)

	LOOP_THROUGH_WORDING(k, NW) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
				TEMPORARY_TEXT(W)
				WRITE_TO(W, "%N", k);
				EmitCode__val_dword(W);
				DISCARD_TEXT(W)
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(failure_label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
		EmitCode__val_iname(K_value, RTInstances__value_iname(I));
	EmitCode__up();
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
	EmitCode__up();

	EmitCode__place_label(failure_label);

}
#line 220 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
					
{
#line 280 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
			
{
#line 145 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

}
#line 280 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
		EmitCode__up();
	EmitCode__up();

}
#line 221 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
				} else {
					
{
#line 231 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	TEMPORARY_TEXT(L)
	WRITE_TO(L, ".Failed_%d", next_label++);
	inter_symbol *failure_label = EmitCode__reserve_label(L);
	DISCARD_TEXT(L)

	LOOP_THROUGH_WORDING(k, NW) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
				TEMPORARY_TEXT(W)
				WRITE_TO(W, "%N", k);
				EmitCode__val_dword(W);
				DISCARD_TEXT(W)
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(failure_label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
		EmitCode__val_iname(K_value, RTInstances__value_iname(I));
	EmitCode__up();
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
	EmitCode__up();

	EmitCode__place_label(failure_label);

}
#line 223 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
					
{
#line 138 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit.original_wn_s);
	EmitCode__up();

}
#line 224 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
				}
			}
		}
	}

}
#line 197 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	
{
#line 145 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, Hierarchy__find(GPR_FAIL_HL));
	EmitCode__up();

}
#line 198 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
	Functions__end(save);

}
#line 158 "inform7/runtime-module/Chapter 7/Kind GPRs.w"
;
}

#line 25 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
noun_filter_token *NounFilterTokens__new(parse_node *spec, int change_scope, int any_things) {
	noun_filter_token *nft = CREATE(noun_filter_token);
	nft->the_filter = spec;
	nft->change_scope = change_scope;
	nft->change_scope_to_any_things = any_things;
	nft->nft_created_at = current_sentence;
	nft->nft_package = NULL;
	nft->nft_iname = NULL;
	return nft;
}

#line 36 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
package_request *NounFilterTokens__package(noun_filter_token *nft) {
	if (nft->nft_package == NULL) {
		if (nft->change_scope) {
			nft->nft_package = Hierarchy__local_package(SCOPE_FILTERS_HAP);
		} else {
			nft->nft_package = Hierarchy__local_package(NOUN_FILTERS_HAP);
		}
	}
	return nft->nft_package;
}

#line 47 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
inter_name *NounFilterTokens__filter_fn_iname(noun_filter_token *nft) {
	if (nft->nft_iname == NULL) {
		if (nft->change_scope) {
			nft->nft_iname =
				Hierarchy__make_iname_in(SCOPE_FILTER_FN_HL, NounFilterTokens__package(nft));
		} else {
			nft->nft_iname =
				Hierarchy__make_iname_in(NOUN_FILTER_FN_HL, NounFilterTokens__package(nft));
		}
		text_stream *desc = Str__new();
		WRITE_TO(desc, "noun filter token %d", nft->allocation_id);
		Sequence__queue(&NounFilterTokens__compilation_agent,
			STORE_POINTER_noun_filter_token(nft), desc);
	}
	return nft->nft_iname;
}

#line 71 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
int NounFilterTokens__implementation(noun_filter_token *nft) {
	kind *K = Specifications__to_kind(nft->the_filter);
	if (Kinds__Behaviour__is_object(K) == FALSE) return VIA_GPR_NFTIMP;
	if (nft->change_scope) return VIA_SCOPE_FILTER_NFTIMP;
	return VIA_NOUN_FILTER_NFTIMP;
}

#line 78 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
void NounFilterTokens__compilation_agent(compilation_subtask *t) {
	kind *save_K = NonlocalVariables__kind(Inter_noun_VAR);

	noun_filter_token *nft = RETRIEVE_POINTER_noun_filter_token(t->data);
	kind *K = Specifications__to_kind(nft->the_filter);
	NonlocalVariables__set_kind(Inter_noun_VAR, K);

	parse_node *noun_var = Lvalues__new_actual_NONLOCAL_VARIABLE(Inter_noun_VAR);

	packaging_state save = Functions__begin(NounFilterTokens__filter_fn_iname(nft));
	switch (NounFilterTokens__implementation(nft)) {
		case VIA_GPR_NFTIMP: 
{
#line 98 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
	inter_symbol *v_s =
		LocalVariables__new_internal_commented_as_symbol(TL_IS_8661, TL_IS_8662);
	inter_symbol *n_s =
		LocalVariables__new_internal_commented_as_symbol(TL_IS_8663, TL_IS_8664);

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, v_s);
		EmitCode__call(RTKindConstructors__GPR_iname(K, TRUE));
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, v_s);
			EmitCode__val_iname(K_object, Hierarchy__find(GPR_NUMBER_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, n_s);
				EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_object, Hierarchy__find(NOUN_HL));
				EmitCode__val_iname(K_object, Hierarchy__find(PARSED_NUMBER_HL));
			EmitCode__up();

			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(NOT_BIP);
				EmitCode__down();
					CompilePropositions__to_test_if_variable_matches(noun_var, nft->the_filter);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, v_s);
						EmitCode__val_iname(K_object, Hierarchy__find(GPR_FAIL_HL));
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();

			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_object, Hierarchy__find(NOUN_HL));
				EmitCode__val_symbol(K_value, n_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, v_s);
	EmitCode__up();

}
#line 89 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
; break;
		case VIA_SCOPE_FILTER_NFTIMP: 
{
#line 161 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
	inter_symbol *obj_s =
		LocalVariables__new_internal_commented_as_symbol(TL_IS_8665, TL_IS_8666);
	inter_symbol *o2_s =
		LocalVariables__new_internal_commented_as_symbol(TL_IS_8667, TL_IS_8668);

	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SCOPE_STAGE_HL));
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number(1);
				EmitCode__code();
				EmitCode__down();
					if (nft->change_scope_to_any_things) EmitCode__rtrue();
					else EmitCode__rfalse();
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number(2);
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, obj_s);
						EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
					EmitCode__up();

					EmitCode__inv(OBJECTLOOP_BIP);
					EmitCode__down();
						EmitCode__ref_iname(K_object, Hierarchy__find(NOUN_HL));
						EmitCode__val_iname(K_value, RTKindDeclarations__iname(K_object));
						CompilePropositions__to_test_if_variable_matches(noun_var, nft->the_filter);

						EmitCode__code();
						EmitCode__down();
							EmitCode__inv(STORE_BIP);
							EmitCode__down();
								EmitCode__ref_symbol(K_value, o2_s);
								EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
							EmitCode__up();
							EmitCode__inv(STORE_BIP);
							EmitCode__down();
								EmitCode__ref_iname(K_object, Hierarchy__find(NOUN_HL));
								EmitCode__val_symbol(K_value, obj_s);
							EmitCode__up();

							EmitCode__inv(STORE_BIP);
							EmitCode__down();
								EmitCode__ref_iname(K_object,
									Hierarchy__find(SUPPRESS_SCOPE_LOOPS_HL));
								EmitCode__val_true();
							EmitCode__up();

							EmitCode__call(Hierarchy__find(PLACEINSCOPE_HL));
							EmitCode__down();
								EmitCode__val_symbol(K_value, o2_s);
								EmitCode__val_true();
							EmitCode__up();

							EmitCode__inv(STORE_BIP);
							EmitCode__down();
								EmitCode__ref_iname(K_object,
									Hierarchy__find(SUPPRESS_SCOPE_LOOPS_HL));
								EmitCode__val_false();
							EmitCode__up();

							EmitCode__inv(STORE_BIP);
							EmitCode__down();
								EmitCode__ref_iname(K_object, Hierarchy__find(NOUN_HL));
								EmitCode__val_symbol(K_value, o2_s);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();

					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_iname(K_object, Hierarchy__find(NOUN_HL));
						EmitCode__val_symbol(K_value, obj_s);
					EmitCode__up();

				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(CASE_BIP);
			EmitCode__down();
				EmitCode__val_number(3);
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_iname(K_object, Hierarchy__find(NEXTBEST_ETYPE_HL));
						EmitCode__val_iname(K_object, Hierarchy__find(NOTINCONTEXTPE_HL));
					EmitCode__up();
					EmitCode__inv(RETURN_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) (-1));
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 90 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
; break;
		case VIA_NOUN_FILTER_NFTIMP: 
{
#line 270 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
	inter_symbol *x_s =
		LocalVariables__new_internal_commented_as_symbol(TL_IS_8669, TL_IS_8670);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, x_s);
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		if (Specifications__to_proposition(nft->the_filter)) {
			TypecheckPropositions__type_check(Specifications__to_proposition(nft->the_filter),
				TypecheckPropositions__tc_no_problem_reporting());
			CompilePropositions__to_test_as_condition(
				noun_var, Specifications__to_proposition(nft->the_filter));
		} else {
			CompilePropositions__to_test_if_variable_matches(noun_var, nft->the_filter);
		}
	EmitCode__up();

}
#line 91 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
; break;
	}
	Functions__end(save);
	NonlocalVariables__set_kind(Inter_noun_VAR, save_K);
}

#line 295 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
void NounFilterTokens__function_and_filter(noun_filter_token *nft) {
	inter_name *iname = NounFilterTokens__filter_fn_iname(nft);
	EmitCode__call(Hierarchy__find(PARSETOKENSTOPPED_HL));
	EmitCode__down();
		inter_name *f = NULL;
		switch (NounFilterTokens__implementation(nft)) {
			case VIA_GPR_NFTIMP: f = Hierarchy__find(GPR_TT_HL); break;
			case VIA_SCOPE_FILTER_NFTIMP: f = Hierarchy__find(SCOPE_TT_HL); break;
			case VIA_NOUN_FILTER_NFTIMP: f = Hierarchy__find(ROUTINEFILTER_TT_HL); break;
		}
		EmitCode__val_iname(K_value, f);
		EmitCode__val_iname(K_value, iname);
	EmitCode__up();
}

#line 315 "inform7/runtime-module/Chapter 7/Noun Filter Tokens.w"
void NounFilterTokens__array_entry(noun_filter_token *nft) {
	inter_name *iname = NounFilterTokens__filter_fn_iname(nft);
	if (nft) {
		switch (NounFilterTokens__implementation(nft)) {
			case VIA_GPR_NFTIMP: break;
			case VIA_SCOPE_FILTER_NFTIMP:
				EmitArrays__iname_entry(Hierarchy__find(VERB_DIRECTIVE_SCOPE_FILTER_HL));
				break;
			case VIA_NOUN_FILTER_NFTIMP:
				EmitArrays__iname_entry(Hierarchy__find(VERB_DIRECTIVE_NOUN_FILTER_HL));
				break;
		}
		EmitArrays__iname_entry(iname);
	}
}

#line 24 "inform7/runtime-module/Chapter 7/Name Properties.w"
parsing_compilation_data Name__new_compilation_data(inference_subject *subj) {
	parsing_compilation_data pcd;
	pcd.parsing_package = NULL;
	pcd.name_array_iname = NULL;
	pcd.parse_name_fn_iname = NULL;
	return pcd;
}

#line 35 "inform7/runtime-module/Chapter 7/Name Properties.w"
package_request *Name__package(inference_subject *subj) {
	if (PARSING_DATA_FOR_SUBJ(subj)->compilation_data.parsing_package == NULL)
		PARSING_DATA_FOR_SUBJ(subj)->compilation_data.parsing_package =
			Hierarchy__completion_package(OBJECT_NOUNS_HAP);
	return PARSING_DATA_FOR_SUBJ(subj)->compilation_data.parsing_package;
}

#line 42 "inform7/runtime-module/Chapter 7/Name Properties.w"
inter_name *Name__get_name_array_iname(inference_subject *subj) {
	if (PARSING_DATA_FOR_SUBJ(subj)->compilation_data.name_array_iname == NULL)
		PARSING_DATA_FOR_SUBJ(subj)->compilation_data.name_array_iname =
			Hierarchy__make_iname_in(NAME_ARRAY_HL, Name__package(subj));
	return PARSING_DATA_FOR_SUBJ(subj)->compilation_data.name_array_iname;
}

#line 49 "inform7/runtime-module/Chapter 7/Name Properties.w"
inter_name *Name__get_parse_name_fn_iname(inference_subject *subj) {
	if (PARSING_DATA_FOR_SUBJ(subj)->compilation_data.parse_name_fn_iname == NULL)
		PARSING_DATA_FOR_SUBJ(subj)->compilation_data.parse_name_fn_iname =
			Hierarchy__make_iname_in(PARSE_NAME_FN_HL, Name__package(subj));
	return PARSING_DATA_FOR_SUBJ(subj)->compilation_data.parse_name_fn_iname;
}

#line 68 "inform7/runtime-module/Chapter 7/Name Properties.w"
parse_node *Name__name_property_array(instance *I, wording W, wording PW,
	int from_kind) {
	inter_name *name_array = Name__get_name_array_iname(I->as_subject);
	packaging_state save = EmitArrays__begin_inline(name_array, K_value);
	int entry_count = 0;

	LOOP_THROUGH_WORDING(j, W) {
		vocabulary_entry *ve = Lexer__word(j);
		ve = PreformUtilities__find_corresponding_word(ve,
			second_person_possessive_pronoun_table_NTM,
			first_person_possessive_pronoun_table_NTM);
		inchar32_t *p = Vocabulary__get_exemplar(ve, FALSE);
		TEMPORARY_TEXT(content)
		WRITE_TO(content, "%w", p);
		EmitArrays__dword_entry(content); entry_count++;
		DISCARD_TEXT(content)
	}
	if (from_kind && !global_compilation_settings.no_auto_plural_names)
		LOOP_THROUGH_WORDING(j, PW) {
			int additional = TRUE;
			LOOP_THROUGH_WORDING(k, W)
				if (compare_word(j, Lexer__word(k)))
					additional = FALSE;
			if (additional) {
				TEMPORARY_TEXT(content)
				WRITE_TO(content, "%w", Lexer__word_text(j));
				EmitArrays__plural_dword_entry(content); entry_count++;
				DISCARD_TEXT(content)
			}
		}

	if (PARSING_DATA(I)->understand_as_this_subject)
		entry_count +=
			RTCommandGrammarLines__list_take_out_one_word_grammar(
				PARSING_DATA(I)->understand_as_this_subject);

	inference_subject *infs;
	for (infs = KindSubjects__from_kind(Instances__to_kind(I));
		infs; infs = InferenceSubjects__narrowest_broader_subject(infs)) {
		if (PARSING_DATA_FOR_SUBJ(infs)) {
			if (PARSING_DATA_FOR_SUBJ(infs)->understand_as_this_subject)
				entry_count +=
					RTCommandGrammarLines__list_take_out_one_word_grammar(
						PARSING_DATA_FOR_SUBJ(infs)->understand_as_this_subject);
		}
	}

	if ((entry_count >= 32) && (TargetVMs__is_16_bit(Task__vm()))) {
		current_sentence = Instances__get_creating_sentence(I);
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TooManySynonymWords),
			"either this has a very long name, or too many uses of "
			"'understand ... as ...' have been made for the same thing",
			"exceeding the limit of 32. (This limit can be removed by "
			"switching the project to Glulx in the Settings.)");
	}

	EmitArrays__end(save);
	return Rvalues__from_iname(name_array);
}

#line 29 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
inter_name *ParseName__compile_if_needed(inference_subject *subj) {
	inter_name *iname = Name__get_parse_name_fn_iname(subj);
	command_grammar *cg = PARSING_DATA_FOR_SUBJ(subj)->understand_as_this_subject;
	if (CommandGrammars__is_empty(cg) == FALSE) {
		text_stream *desc = Str__new();
		wording W = InferenceSubjects__get_name_text(subj);
		WRITE_TO(desc, "grammar-parsing GPR for '%W'", W);
		Sequence__queue(&ParseName__parser_agent,
			STORE_POINTER_inference_subject(subj), desc);
		return iname;
	}
	if (Visibility__any_property_visible_to_subject(subj, FALSE)) {
		text_stream *desc = Str__new();
		wording W = InferenceSubjects__get_name_text(subj);
		WRITE_TO(desc, "distinguish-only GPR for '%W'", W);
		Sequence__queue(&ParseName__distinguisher_agent,
			STORE_POINTER_inference_subject(subj), desc);
		return iname;
	}
	return NULL;
}

#line 54 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__distinguisher_agent(compilation_subtask *t) {
	inference_subject *subj = RETRIEVE_POINTER_inference_subject(t->data);
	gpr_kit kit = GPRs__new_kit();
	packaging_state save = Functions__begin(Name__get_parse_name_fn_iname(subj));
	ParseName__compile_head(&kit, subj, FALSE);
	ParseName__compile_tail(&kit);
	Functions__end(save);
}

#line 67 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__parser_agent(compilation_subtask *t) {
	inference_subject *subj = RETRIEVE_POINTER_inference_subject(t->data);
	command_grammar *cg = PARSING_DATA_FOR_SUBJ(subj)->understand_as_this_subject;
	gpr_kit kit = GPRs__new_kit();
	packaging_state save = Functions__begin(Name__get_parse_name_fn_iname(subj));
	ParseName__compile_head(&kit, subj, TRUE);
	RTCommandGrammars__compile_for_subject_GPR(&kit, cg);
	ParseName__compile_tail(&kit);
	Functions__end(save);
}

#line 98 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__compile_head(gpr_kit *kit, inference_subject *subj, int there_is_grammar) {
	int test_distinguishability = FALSE;
	if (KindSubjects__to_kind(subj)) test_distinguishability = TRUE;

	GPRs__add_parse_name_vars(kit);
	
{
#line 127 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(IFDEBUG_BIP);
	EmitCode__down();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(PARSER_TRACE_HL));
					EmitCode__val_number(3);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8671);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 103 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;

	
{
#line 156 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	if ((there_is_grammar) &&
		(Visibility__any_property_visible_to_subject(subj, TRUE) == FALSE)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(PARSER_ACTION_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(THESAME_HL));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(RETURN_BIP);
				EmitCode__down();
					EmitCode__val_number(0);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 105 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;

	
{
#line 317 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->original_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();

}
#line 107 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->pass_s);
		EmitCode__val_number(1);
	EmitCode__up();
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__inv(LE_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->pass_s);
			EmitCode__val_number(3);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			
{
#line 324 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->original_wn_s);
	EmitCode__up();

}
#line 122 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
			
{
#line 176 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->try_from_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->f_s);
		EmitCode__val_false();
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->n_s);
		EmitCode__val_number(0);
	EmitCode__up();
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__val_number(1);
		EmitCode__code();
		EmitCode__down();
			
{
#line 199 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	
	
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(PARSER_ACTION_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(THESAME_HL));
			EmitCode__up();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->pass_s);
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(WHILE_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(WORDINPROPERTY_HL));
				EmitCode__down();
					EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
					EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
					EmitCode__val_iname(K_value, RTProperties__iname(ParsingPlugin__name_property()));
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, kit->f_s);
						EmitCode__val_true();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();

			EmitCode__inv(POSTDECREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->try_from_wn_s);
				EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(OR_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->pass_s);
				EmitCode__val_number(1);
			EmitCode__up();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->pass_s);
				EmitCode__val_number(2);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
		ParseName__consider_visible_properties(kit, subj, test_distinguishability);
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__inv(NE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, Hierarchy__find(PARSER_ACTION_HL));
				EmitCode__val_iname(K_value, Hierarchy__find(THESAME_HL));
			EmitCode__up();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->pass_s);
				EmitCode__val_number(1);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(WHILE_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(WORDINPROPERTY_HL));
				EmitCode__down();
					EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
					EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
					EmitCode__val_iname(K_value, RTProperties__iname(ParsingPlugin__name_property()));
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, kit->f_s);
						EmitCode__val_true();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();

			EmitCode__inv(POSTDECREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->try_from_wn_s);
				EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 196 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;

}
#line 123 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
}

#line 338 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__compile_reset_code_after_failed_line(gpr_kit *kit, int pluralised) {
	if (pluralised) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(PARSER_ACTION_HL));
			EmitCode__val_iname(K_value, Hierarchy__find(PLURALFOUND_HL));
		EmitCode__up();
	}
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->try_from_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->f_s);
		EmitCode__val_true();
	EmitCode__up();
	EmitCode__inv(CONTINUE_BIP);

	EmitCode__place_label(kit->fail_label);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->try_from_wn_s);
	EmitCode__up();
}

#line 369 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__compile_tail(gpr_kit *kit) {
					
{
#line 390 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(BREAK_BIP);

}
#line 370 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
				EmitCode__up();
			EmitCode__up();
			
{
#line 395 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__call(Hierarchy__find(WORDINPROPERTY_HL));
		EmitCode__down();
			EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
			EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_value, RTProperties__iname(ParsingPlugin__name_property()));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->n_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(OR_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->f_s);
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, kit->n_s);
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->n_s);
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__inv(PLUS_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->n_s);
						EmitCode__val_symbol(K_value, kit->try_from_wn_s);
					EmitCode__up();
					EmitCode__val_symbol(K_value, kit->original_wn_s);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->pass_s);
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->pass1_n_s);
				EmitCode__val_symbol(K_value, kit->n_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->pass_s);
			EmitCode__val_number(2);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->pass2_n_s);
				EmitCode__val_symbol(K_value, kit->n_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 373 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->pass_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	
{
#line 475 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(IFDEBUG_BIP);
	EmitCode__down();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IF_BIP);
			EmitCode__down();
				EmitCode__inv(GE_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(PARSER_TRACE_HL));
					EmitCode__val_number(3);
				EmitCode__up();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8672);
					EmitCode__up();
					EmitCode__inv(PRINTNUMBER_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->pass1_n_s);
					EmitCode__up();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8673);
					EmitCode__up();
					EmitCode__inv(PRINTNUMBER_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->pass2_n_s);
					EmitCode__up();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8674);
					EmitCode__up();
					EmitCode__inv(PRINTNUMBER_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, kit->n_s);
					EmitCode__up();
					EmitCode__inv(PRINT_BIP);
					EmitCode__down();
						EmitCode__val_text(TL_IS_8675);
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 380 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
	
{
#line 522 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->pass1_n_s);
			EmitCode__val_symbol(K_value, kit->n_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->n_s);
				EmitCode__val_symbol(K_value, kit->pass1_n_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->pass2_n_s);
			EmitCode__val_symbol(K_value, kit->n_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->n_s);
				EmitCode__val_symbol(K_value, kit->pass2_n_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 381 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
	
{
#line 556 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->original_wn_s);
			EmitCode__val_symbol(K_value, kit->n_s);
		EmitCode__up();
	EmitCode__up();

}
#line 382 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
	
{
#line 567 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->n_s);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_number((inter_ti) -1);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
	EmitCode__call(Hierarchy__find(DETECTPLURALWORD_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, kit->original_wn_s);
		EmitCode__val_symbol(K_value, kit->n_s);
	EmitCode__up();
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, kit->n_s);
	EmitCode__up();

}
#line 383 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
}

#line 600 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__consider_visible_properties(gpr_kit *kit, inference_subject *subj,
	int test_distinguishability) {
	int phase = 2;
	if (test_distinguishability) phase = 1;
	for (; phase<=2; phase++) {
		property *pr;
		int visible_properties_code_written = FALSE;
		LOOP_OVER(pr, property) {
			if ((Properties__is_either_or(pr)) && (RTProperties__stored_in_negation(pr))) continue;
			property_permission *pp =
				PropertyPermissions__find(subj, pr, TRUE);
			if ((pp) && (Visibility__get_level(pp) > 0)) 
{
#line 623 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	if (visible_properties_code_written == FALSE) {
		visible_properties_code_written = TRUE;
		if (phase == 1)
			ParseName__begin_distinguishing_visible_properties(kit);
		else
			ParseName__begin_parsing_visible_properties(kit);
	}

	parse_node *visibility_condition = Visibility__get_condition(pp);
	if (visibility_condition) {
		if (phase == 1)
			ParseName__test_distinguish_visible_property(kit, visibility_condition);
		else
			ParseName__test_parse_visible_property(kit, visibility_condition);
	}

	if (phase == 1)
		ParseName__distinguish_visible_property(kit, pr);
	else
		ParseName__parse_visible_property(kit, subj, pr, Visibility__get_level(pp));

	if (visibility_condition) {
		EmitCode__up(); EmitCode__up();
	}

}
#line 611 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
		}
		if (visible_properties_code_written) {
			if (phase == 1)
				ParseName__finish_distinguishing_visible_properties(kit);
			else
				ParseName__finish_parsing_visible_properties(kit);
		}
	}
}

#line 660 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__begin_distinguishing_visible_properties(gpr_kit *kit) {
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(PARSER_ACTION_HL));
			EmitCode__val_iname(K_value, Hierarchy__find(THESAME_HL));
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(IFDEBUG_BIP);
			EmitCode__down();
				EmitCode__code();
				EmitCode__down();
					EmitCode__inv(IF_BIP);
					EmitCode__down();
						EmitCode__inv(GE_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, Hierarchy__find(PARSER_TRACE_HL));
							EmitCode__val_number(4);
						EmitCode__up();
						EmitCode__code();
						EmitCode__down();
							EmitCode__inv(PRINT_BIP);
							EmitCode__down();
								EmitCode__val_text(TL_IS_8676);
							EmitCode__up();
							EmitCode__inv(PRINTNUMBER_BIP);
							EmitCode__down();
								EmitCode__val_iname(K_value, Hierarchy__find(PARSER_ONE_HL));
							EmitCode__up();
							EmitCode__inv(PRINT_BIP);
							EmitCode__down();
								EmitCode__val_text(TL_IS_8677);
							EmitCode__up();
							EmitCode__inv(PRINTNUMBER_BIP);
							EmitCode__down();
								EmitCode__val_iname(K_value, Hierarchy__find(PARSER_TWO_HL));
							EmitCode__up();
							EmitCode__inv(PRINT_BIP);
							EmitCode__down();
								EmitCode__val_text(TL_IS_8678);
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->ss_s);
				EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__up();
}

#line 714 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__test_distinguish_visible_property(gpr_kit *kit, parse_node *spec) {
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
		EmitCode__val_iname(K_value, Hierarchy__find(PARSER_ONE_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->f_s);
		CompileValues__to_code_val_of_kind(spec, K_truth_state);
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
		EmitCode__val_iname(K_value, Hierarchy__find(PARSER_TWO_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->g_s);
		CompileValues__to_code_val_of_kind(spec, K_truth_state);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(NE_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, kit->f_s);
			EmitCode__val_symbol(K_value, kit->g_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			
{
#line 842 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_number((inter_ti) -2);
	EmitCode__up();

}
#line 746 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, kit->f_s);
		EmitCode__code();
		EmitCode__down();
}

#line 757 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__distinguish_visible_property(gpr_kit *kit, property *prn) {
	TEMPORARY_TEXT(C)
	WRITE_TO(C, "Distinguishing property %n", RTProperties__iname(prn));
	EmitCode__comment(C);
	DISCARD_TEXT(C)

	if (Properties__is_either_or(prn)) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__test_if_iname_has_property(K_value, Hierarchy__find(PARSER_ONE_HL), prn);
				EmitCode__inv(NOT_BIP);
				EmitCode__down();
					EmitCode__test_if_iname_has_property(K_value, Hierarchy__find(PARSER_TWO_HL), prn);
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				
{
#line 842 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_number((inter_ti) -2);
	EmitCode__up();

}
#line 776 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__test_if_iname_has_property(K_value, Hierarchy__find(PARSER_TWO_HL), prn);
				EmitCode__inv(NOT_BIP);
				EmitCode__down();
					EmitCode__test_if_iname_has_property(K_value, Hierarchy__find(PARSER_ONE_HL), prn);
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				
{
#line 842 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_number((inter_ti) -2);
	EmitCode__up();

}
#line 792 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
			EmitCode__up();
		EmitCode__up();
	} else {
		kind *K = ValueProperties__kind(prn);
		inter_name *distinguisher = RTKindConstructors__distinguisher_function_iname(K);
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			if (distinguisher) {
				EmitCode__call(distinguisher);
				EmitCode__down();
					EmitCode__inv(PROPERTYVALUE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
						EmitCode__val_iname(K_value, Hierarchy__find(PARSER_ONE_HL));
						EmitCode__val_iname(K_value, RTProperties__iname(prn));
					EmitCode__up();
					EmitCode__inv(PROPERTYVALUE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
						EmitCode__val_iname(K_value, Hierarchy__find(PARSER_TWO_HL));
						EmitCode__val_iname(K_value, RTProperties__iname(prn));
					EmitCode__up();
				EmitCode__up();
			} else {
				EmitCode__inv(NE_BIP);
				EmitCode__down();
					EmitCode__inv(PROPERTYVALUE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
						EmitCode__val_iname(K_value, Hierarchy__find(PARSER_ONE_HL));
						EmitCode__val_iname(K_value, RTProperties__iname(prn));
					EmitCode__up();
					EmitCode__inv(PROPERTYVALUE_BIP);
					EmitCode__down();
						EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
						EmitCode__val_iname(K_value, Hierarchy__find(PARSER_TWO_HL));
						EmitCode__val_iname(K_value, RTProperties__iname(prn));
					EmitCode__up();
				EmitCode__up();
			}
			EmitCode__code();
			EmitCode__down();
				
{
#line 842 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_number((inter_ti) -2);
	EmitCode__up();

}
#line 835 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
			EmitCode__up();
		EmitCode__up();
	}
}

#line 848 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__finish_distinguishing_visible_properties(gpr_kit *kit) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
				EmitCode__val_symbol(K_value, kit->ss_s);
			EmitCode__up();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
}

#line 868 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__begin_parsing_visible_properties(gpr_kit *kit) {
	EmitCode__comment(TL_IS_8679);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->try_from_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->g_s);
		EmitCode__val_true();
	EmitCode__up();
	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, kit->g_s);
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, kit->g_s);
				EmitCode__val_false();
			EmitCode__up();
}

#line 892 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__test_parse_visible_property(gpr_kit *kit, parse_node *spec) {
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		CompileValues__to_code_val_of_kind(spec, K_truth_state);
		EmitCode__code();
		EmitCode__down();
}

#line 900 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
int unique_pvp_counter = 0;
void ParseName__parse_visible_property(gpr_kit *kit,
	inference_subject *subj, property *prn, int visibility_level) {
	TEMPORARY_TEXT(C)
	WRITE_TO(C, "Parsing property %n", RTProperties__iname(prn));
	EmitCode__comment(C);
	DISCARD_TEXT(C)

	if (Properties__is_either_or(prn)) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".pvp_pass_L_%d", unique_pvp_counter++);
		inter_symbol *pass_label = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)

		ParseName__parse_visible_either_or(
			kit, prn, visibility_level, pass_label);
		property *prnbar = EitherOrProperties__get_negation(prn);
		if (prnbar)
			ParseName__parse_visible_either_or(
				kit, prnbar, visibility_level, pass_label);

		EmitCode__place_label(pass_label);
	} else {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
			EmitCode__val_symbol(K_value, kit->try_from_wn_s);
		EmitCode__up();

		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->spn_s);
			EmitCode__val_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->ss_s);
			EmitCode__val_iname(K_value, Hierarchy__find(ETYPE_HL));
		EmitCode__up();

		EmitCode__inv(IF_BIP);
		EmitCode__down();
			kind *K = ValueProperties__kind(prn);
			inter_name *recog_gpr = RTKindConstructors__recognition_only_GPR_iname(K);
			if (recog_gpr) {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__call(recog_gpr);
					EmitCode__down();
						EmitCode__inv(PROPERTYVALUE_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
							EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
							EmitCode__val_iname(K_value, RTProperties__iname(prn));
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
				EmitCode__up();
			} else if (Kinds__Behaviour__is_understandable(K)) {
				if (RTKindConstructors__GPR_provided_by_kit(K)) {
					EmitCode__inv(AND_BIP);
					EmitCode__down();
						EmitCode__inv(EQ_BIP);
						EmitCode__down();
							EmitCode__call(RTKindConstructors__GPR_iname(K, TRUE));
							EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
						EmitCode__up();
						EmitCode__inv(EQ_BIP);
						EmitCode__down();
							EmitCode__inv(PROPERTYVALUE_BIP);
							EmitCode__down();
								EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
								EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
								EmitCode__val_iname(K_value, RTProperties__iname(prn));
							EmitCode__up();
							EmitCode__val_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
						EmitCode__up();
					EmitCode__up();
				} else if (Kinds__Behaviour__is_an_enumeration(K)) {
					EmitCode__inv(EQ_BIP);
					EmitCode__down();
						EmitCode__call(RTKindConstructors__instance_GPR_iname(K, TRUE));
						EmitCode__down();
							EmitCode__inv(PROPERTYVALUE_BIP);
							EmitCode__down();
								EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
								EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
								EmitCode__val_iname(K_value, RTProperties__iname(prn));
							EmitCode__up();
						EmitCode__up();
						EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
					EmitCode__up();
				} else {
					EmitCode__inv(AND_BIP);
					EmitCode__down();
						EmitCode__inv(EQ_BIP);
						EmitCode__down();
							EmitCode__call(RTKindConstructors__GPR_iname(K, TRUE));
							EmitCode__val_iname(K_value, Hierarchy__find(GPR_NUMBER_HL));
						EmitCode__up();
						EmitCode__inv(EQ_BIP);
						EmitCode__down();
							EmitCode__inv(PROPERTYVALUE_BIP);
							EmitCode__down();
								EmitCode__val_iname(K_value, RTKindIDs__weak_iname(K_object));
								EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
								EmitCode__val_iname(K_value, RTProperties__iname(prn));
							EmitCode__up();
							EmitCode__val_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
						EmitCode__up();
					EmitCode__up();
				}
			} else internal_error("Unable to recognise kind of value in parsing");
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, kit->try_from_wn_s);
					EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
				EmitCode__up();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, kit->g_s);
					EmitCode__val_true();
				EmitCode__up();
				if (visibility_level == 2) {
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, kit->f_s);
						EmitCode__val_true();
					EmitCode__up();
				}
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(PARSED_NUMBER_HL));
			EmitCode__val_symbol(K_value, kit->spn_s);
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(ETYPE_HL));
			EmitCode__val_symbol(K_value, kit->ss_s);
		EmitCode__up();
	}
}

#line 1048 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__parse_visible_either_or(gpr_kit *kit, property *prn, int visibility_level,
	inter_symbol *pass_l) {
	command_grammar *cg = EitherOrProperties__get_parsing_grammar(prn);
	
{
#line 1101 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->try_from_wn_s);
	EmitCode__up();

}
#line 1051 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		wording W = prn->name;
		int j = 0; LOOP_THROUGH_WORDING(i, W) j++;
		int ands = 0;
		if (j > 0) { EmitCode__inv(AND_BIP); EmitCode__down(); ands++; }
		EmitCode__test_if_iname_has_property(K_value, Hierarchy__find(SELF_HL), prn);
		int k = 0;
		LOOP_THROUGH_WORDING(i, W) {
			if (k < j-1) { EmitCode__inv(AND_BIP); EmitCode__down(); ands++; }
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__call(Hierarchy__find(NEXTWORDSTOPPED_HL));
				TEMPORARY_TEXT(N)
				WRITE_TO(N, "%N", i);
				EmitCode__val_dword(N);
				DISCARD_TEXT(N)
			EmitCode__up();
			k++;
		}

		for (int a=0; a<ands; a++) EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			
{
#line 1108 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->try_from_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->g_s);
		EmitCode__val_true();
	EmitCode__up();
	if (visibility_level == 2) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->f_s);
			EmitCode__val_true();
		EmitCode__up();
	}
	if (pass_l) {
		EmitCode__inv(JUMP_BIP);
		EmitCode__down();
			EmitCode__lab(pass_l);
		EmitCode__up();
	}

}
#line 1076 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
		EmitCode__up();
	EmitCode__up();
	if (cg) {
		
{
#line 1101 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->try_from_wn_s);
	EmitCode__up();

}
#line 1080 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__test_if_iname_has_property(K_value, Hierarchy__find(SELF_HL), prn);
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__call(RTCommandGrammars__get_property_GPR_fn_iname(cg));
					EmitCode__val_iname(K_value, Hierarchy__find(GPR_PREPOSITION_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				
{
#line 1108 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->try_from_wn_s);
		EmitCode__val_iname(K_value, Hierarchy__find(WN_HL));
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, kit->g_s);
		EmitCode__val_true();
	EmitCode__up();
	if (visibility_level == 2) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, kit->f_s);
			EmitCode__val_true();
		EmitCode__up();
	}
	if (pass_l) {
		EmitCode__inv(JUMP_BIP);
		EmitCode__down();
			EmitCode__lab(pass_l);
		EmitCode__up();
	}

}
#line 1094 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
;
			EmitCode__up();
		EmitCode__up();
	}
}

#line 1133 "inform7/runtime-module/Chapter 7/Parse Name Properties.w"
void ParseName__finish_parsing_visible_properties(gpr_kit *kit) {
		EmitCode__up();
	EmitCode__up();
	EmitCode__comment(TL_IS_8680);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, Hierarchy__find(WN_HL));
		EmitCode__val_symbol(K_value, kit->try_from_wn_s);
	EmitCode__up();
}
