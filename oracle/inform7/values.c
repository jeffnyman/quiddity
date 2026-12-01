/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 14 "inform7/values-module/Chapter 3/Parsing Literals.w"
nonterminal *s_literal_NTM = NULL;

#line 36 "inform7/values-module/Chapter 3/Parsing Literals.w"
nonterminal *response_letter_NTM = NULL;

#line 51 "inform7/values-module/Chapter 3/Parsing Literals.w"
nonterminal *s_literal_truth_state_NTM = NULL;

#line 58 "inform7/values-module/Chapter 3/Parsing Literals.w"
nonterminal *hexadecimal_number_NTM = NULL;

#line 64 "inform7/values-module/Chapter 3/Parsing Literals.w"
nonterminal *octal_number_NTM = NULL;

#line 70 "inform7/values-module/Chapter 3/Parsing Literals.w"
nonterminal *binary_number_NTM = NULL;

#line 1650 "inform7/values-module/Chapter 3/Literal Patterns.w"
nonterminal *lp_group_name_NTM = NULL;

#line 2094 "inform7/values-module/Chapter 3/Literal Patterns.w"
nonterminal *s_literal_unit_notation_NTM = NULL;

#line 15 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
nonterminal *s_literal_real_number_NTM = NULL;

#line 22 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
nonterminal *literal_real_in_digits_NTM = NULL;

#line 11 "inform7/values-module/Chapter 3/Literal Version Numbers.w"
nonterminal *s_literal_version_number_NTM = NULL;

#line 78 "inform7/values-module/Chapter 3/Times of Day.w"
nonterminal *s_literal_time_NTM = NULL;

#line 83 "inform7/values-module/Chapter 3/Times of Day.w"
nonterminal *elapsed_time_NTM = NULL;

#line 88 "inform7/values-module/Chapter 3/Times of Day.w"
nonterminal *clock_time_NTM = NULL;

#line 92 "inform7/values-module/Chapter 3/Times of Day.w"
nonterminal *am_pm_NTM = NULL;

#line 118 "inform7/values-module/Chapter 3/Times of Day.w"
nonterminal *digital_clock_time_NTM = NULL;

#line 146 "inform7/values-module/Chapter 3/Times of Day.w"
nonterminal *continental_clock_time_NTM = NULL;

#line 17 "inform7/values-module/Chapter 3/Unicode Literals.w"
nonterminal *s_unicode_character_NTM = NULL;

#line 21 "inform7/values-module/Chapter 3/Unicode Literals.w"
nonterminal *unicode_character_name_NTM = NULL;

#line 19 "inform7/values-module/Chapter 3/Literal Lists.w"
nonterminal *s_literal_list_NTM = NULL;

#line 23 "inform7/values-module/Chapter 3/Literal Lists.w"
nonterminal *list_conts_NTM = NULL;

#line 27 "inform7/values-module/Chapter 3/Literal Lists.w"
nonterminal *list_entry_NTM = NULL;

#line 11 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_plain_text_NTM = NULL;

#line 22 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_plain_text_with_equals_NTM = NULL;

#line 46 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_value_NTM = NULL;

#line 58 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_condition_NTM = NULL;

#line 70 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_non_action_condition_NTM = NULL;

#line 89 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_type_expression_NTM = NULL;

#line 105 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_descriptive_type_expression_NTM = NULL;

#line 118 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_phrase_token_type_NTM = NULL;

#line 132 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_type_expression_or_value_NTM = NULL;

#line 166 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_explicit_action_NTM = NULL;

#line 187 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
nonterminal *s_constant_action_NTM = NULL;

#line 16 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_constant_value_NTM = NULL;

#line 60 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_miscellaneous_proper_noun_NTM = NULL;

#line 92 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_named_constant_NTM = NULL;

#line 109 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_rulebook_outcome_name_NTM = NULL;

#line 118 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_use_option_name_NTM = NULL;

#line 127 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_rule_name_NTM = NULL;

#line 142 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_table_column_name_NTM = NULL;

#line 158 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *property_name_as_noun_phrase_NTM = NULL;

#line 162 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_property_name_NTM = NULL;

#line 196 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_adjective_list_as_desc_NTM = NULL;

#line 257 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_adjective_list_NTM = NULL;

#line 262 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_adjective_list_unarticled_NTM = NULL;

#line 272 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_adjective_NTM = NULL;

#line 378 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_qualifiable_noun_NTM = NULL;

#line 382 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_qualifiable_common_noun_NTM = NULL;

#line 385 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_qualifiable_proper_noun_NTM = NULL;

#line 396 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_applicable_adjective_list_NTM = NULL;

#line 444 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_description_NTM = NULL;

#line 448 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_desc_uncomposite_NTM = NULL;

#line 451 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_desc_uncomposite_inner_NTM = NULL;

#line 455 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_desc_uncalled_NTM = NULL;

#line 465 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_desc_unspecified_NTM = NULL;

#line 469 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_common_desc_unspecified_NTM = NULL;

#line 473 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_proper_desc_unspecified_NTM = NULL;

#line 477 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *if_multiplicitous_NTM = NULL;

#line 486 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_desc_nounless_NTM = NULL;

#line 490 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_desc_nounless_uncomposite_NTM = NULL;

#line 494 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_desc_nounless_uncalled_NTM = NULL;

#line 504 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_desc_nounless_unspecified_NTM = NULL;

#line 595 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_calling_name_NTM = NULL;

#line 608 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_specifier_NTM = NULL;

#line 628 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
nonterminal *s_specifying_noun_NTM = NULL;

#line 62 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_type_expression_uncached_NTM = NULL;

#line 66 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_type_expression_unarticled_NTM = NULL;

#line 90 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_descriptive_type_expression_uncached_NTM = NULL;

#line 94 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_descriptive_type_expression_unarticled_NTM = NULL;

#line 111 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_variable_scope_NTM = NULL;

#line 116 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_variable_contents_NTM = NULL;

#line 157 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *if_let_equation_mode_NTM = NULL;

#line 167 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *if_pronoun_present_NTM = NULL;

#line 178 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *if_table_column_expected_NTM = NULL;

#line 184 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *if_property_name_expected_NTM = NULL;

#line 235 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_value_uncached_NTM = NULL;

#line 264 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_equation_usage_NTM = NULL;

#line 339 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_variable_NTM = NULL;

#line 345 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_nonglobal_variable_NTM = NULL;

#line 350 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_variable_as_value_NTM = NULL;

#line 356 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_local_variable_NTM = NULL;

#line 368 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_stacked_variable_NTM = NULL;

#line 384 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_global_variable_NTM = NULL;

#line 395 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *property_of_shape_NTM = NULL;

#line 407 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_value_phrase_non_of_NTM = NULL;

#line 425 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_value_phrase_NTM = NULL;

#line 452 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
nonterminal *s_table_reference_NTM = NULL;

#line 26 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_sentence_NTM = NULL;

#line 30 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_existential_verb_tail_NTM = NULL;

#line 69 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_general_verb_tail_NTM = NULL;

#line 98 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_universal_term_NTM = NULL;

#line 120 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_np_with_relative_clause_NTM = NULL;

#line 124 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_implied_relative_verb_tail_NTM = NULL;

#line 128 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_relative_verb_tail_NTM = NULL;

#line 193 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_purely_physical_description_NTM = NULL;

#line 203 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *if_forced_physical_NTM = NULL;

#line 214 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_noun_phrase_NTM = NULL;

#line 219 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_noun_phrase_nounless_NTM = NULL;

#line 234 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
nonterminal *s_descriptive_np_NTM = NULL;

#line 15 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_condition_uncached_NTM = NULL;

#line 24 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_cond_pure_NTM = NULL;

#line 46 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_cond_with_chronology_NTM = NULL;

#line 98 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_cond_atomic_NTM = NULL;

#line 118 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_nonexistential_phrase_to_decide_NTM = NULL;

#line 123 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_existential_phrase_to_decide_NTM = NULL;

#line 128 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *existential_verb_phrase_NTM = NULL;

#line 131 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_phrase_to_decide_NTM = NULL;

#line 148 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_phrase_option_in_use_NTM = NULL;

#line 173 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_command_NTM = NULL;

#line 177 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_say_command_NTM = NULL;

#line 182 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_adaptive_text_NTM = NULL;

#line 191 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *adaptive_adjective_NTM = NULL;

#line 209 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_to_phrase_NTM = NULL;

#line 221 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
nonterminal *s_text_substitution_NTM = NULL;

#line 2098 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *structural_phrase_problem_diagnosis_NTM = NULL;

#line 2434 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *failed_text_substitution_diagnosis_NTM = NULL;

#line 2480 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *condition_problem_diagnosis_NTM = NULL;

#line 2484 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *condition_problem_part_tail_NTM = NULL;

#line 2488 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *condition_problem_part_NTM = NULL;

#line 2642 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *unknown_text_shape_NTM = NULL;

#line 2647 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *unknown_text_substitution_problem_diagnosis_NTM = NULL;

#line 2770 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *unknown_value_problem_diagnosis_NTM = NULL;

#line 2777 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *unknown_use_option_diagnosis_NTM = NULL;

#line 2781 "inform7/values-module/Chapter 5/Dash.w"
nonterminal *unknown_activity_diagnosis_NTM = NULL;

#line 35 "inform7/values-module/Chapter 3/Times of Day.w"
kind *K_time = NULL;
kind *K_time_period = NULL;

#line 24 "inform7/values-module/Chapter 1/Values Module.w"
COMPILE_WRITER(instance *, Instances__log)
COMPILE_WRITER(equation *, Equations__log)
COMPILE_WRITER(nonlocal_variable *, NonlocalVariables__log)

#line 32 "inform7/values-module/Chapter 1/Values Module.w"
void ValuesModule__start(void) {
	Tables__Relations__start();
	Writers__register_writer('I', &Instances__writer);
	Log__declare_aspect(LITERAL_NOTATIONS_DA, U"literal notations", FALSE, FALSE);
	Log__declare_aspect(OBJECT_CREATIONS_DA, U"object creations", FALSE, FALSE);
	Log__declare_aspect(PHRASE_USAGE_DA, U"phrase usage", FALSE, FALSE);
	Log__declare_aspect(SPECIFICITIES_DA, U"specificities", FALSE, FALSE);
	Log__declare_aspect(TEXT_SUBSTITUTIONS_DA, U"text substitutions", FALSE, FALSE);
	Log__declare_aspect(VARIABLE_CREATIONS_DA, U"variable creations", FALSE, FALSE);
	Log__declare_aspect(TABLES_DA, U"table construction", FALSE, FALSE);
	Memory__reason_name(UNICODE_DATA_MREASON, "Unicode data");
	Memory__reason_name(LITERAL_PATTERN_MREASON, "Literal pattern storage");
	REGISTER_WRITER('O', Instances__log);
	REGISTER_WRITER('q', Equations__log);
	REGISTER_WRITER('Z', NonlocalVariables__log);

	InternalTests__make_test_available(TL_IS_6405,
		&Specifications__perform_evaluation_internal_test, FALSE);
	InternalTests__make_test_available(TL_IS_6406,
		&Dash__perform_dash_internal_test, TRUE);
	InternalTests__make_test_available(TL_IS_6407,
		&Dash__perform_dashlog_internal_test, FALSE);
	InternalTests__make_test_available(TL_IS_6408,
		&SPVerb__perform_sentence_internal_test, TRUE);
	InternalTests__make_test_available(TL_IS_6409,
		&SPVerb__perform_description_internal_test, TRUE);
}
void ValuesModule__end(void) {
}

#line 39 "inform7/values-module/Chapter 1/Meaning Codes.w"
int MeaningCodes__case_sensitivity(unsigned int mc) {
	if (mc == SAY_PHRASE_MC) return TRUE;
	return FALSE;
}

#line 44 "inform7/values-module/Chapter 1/Meaning Codes.w"
int MeaningCodes__allow_blank(unsigned int mc) {
	if (mc == SAY_PHRASE_MC) return TRUE;
	return FALSE;
}

#line 49 "inform7/values-module/Chapter 1/Meaning Codes.w"
int MeaningCodes__ignore_definite_article(unsigned int mc) {
	if ((mc & SAY_PHRASE_MC) == 0) return TRUE;
	return FALSE;
}

#line 71 "inform7/values-module/Chapter 1/Meaning Codes.w"
void MeaningCodes__linguistics_problem_handler(int err_no, wording W, void *ref, int k) {
	switch (err_no) {
		case TooLongName_LEXICONERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TooLongName),
				"that seems to involve far too long a name",
				"since in general names are limited to a maximum of 32 words.");
			break;
		default: internal_error("unimplemented problem message");
	}
}

#line 87 "inform7/values-module/Chapter 1/Meaning Codes.w"
void MeaningCodes__log_meaning_code(OUTPUT_STREAM, unsigned int mc) {
	int i, f = FALSE;
	unsigned int j;
	for (i=0, j=1; i<31; i++, j*=2)
		if (mc & j) {
			if (f) LOG(" + "); f = TRUE;
			switch (j) {
				case ACTION_PARTICIPLE_MC: WRITE("ACTION_PARTICIPLE_MC"); break;
				case ACTIVITY_MC: WRITE("ACTIVITY_MC"); break;
				case ADJECTIVE_MC: WRITE("ADJECTIVE_MC"); break;
				case COND_PHRASE_MC: WRITE("COND_PHRASE_MC"); break;
				case EQUATION_MC: WRITE("EQUATION_MC"); break;
				case I6_MC: WRITE("I6_MC"); break;
				case ING_MC: WRITE("ING_MC"); break;
				case KIND_FAST_MC: WRITE("KIND_FAST_MC"); break;
				case KIND_SLOW_MC: WRITE("KIND_SLOW_MC"); break;
				case MISCELLANEOUS_MC: WRITE("MISCELLANEOUS_MC"); break;
				case NAMED_AP_MC: WRITE("NAMED_AP_MC"); break;
				case NAMED_CONSTANT_MC: WRITE("NAMED_CONSTANT_MC"); break;
				case NOUN_MC: WRITE("NOUN_MC"); break;
				case EXACT_NOUN_MC: WRITE("EXACT_NOUN_MC"); break;
				case NUMBER_MC: WRITE("NUMBER_MC"); break;
				case ORDINAL_MC: WRITE("ORDINAL_MC"); break;
				case PHRASE_CONSTANT_MC: WRITE("PHRASE_CONSTANT_MC"); break;
				case PREPOSITION_MC: WRITE("PREPOSITION_MC"); break;
				case PROPERTY_MC: WRITE("PROPERTY_MC"); break;
				case RULE_MC: WRITE("RULE_MC"); break;
				case RULEBOOK_MC: WRITE("RULEBOOK_MC"); break;
				case SAY_PHRASE_MC: WRITE("SAY_PHRASE_MC"); break;
				case TABLE_COLUMN_MC: WRITE("TABLE_COLUMN_MC"); break;
				case TABLE_MC: WRITE("TABLE_MC"); break;
				case TEXT_MC: WRITE("TEXT_MC"); break;
				case TEXTWITHSUBS_MC: WRITE("TEXTWITHSUBS_MC"); break;
				case VALUE_PHRASE_MC: WRITE("VALUE_PHRASE_MC"); break;
				case VARIABLE_MC: WRITE("VARIABLE_MC"); break;
				case VOID_PHRASE_MC: WRITE("VOID_PHRASE_MC"); break;
				default: WRITE("<unknown-mc>"); break;
			}
		}
}

#line 16 "inform7/values-module/Chapter 2/Specifications.w"
parse_node *Specifications__from_kind(kind *K) {
	return Descriptions__from_kind(K, FALSE);
}

#line 20 "inform7/values-module/Chapter 2/Specifications.w"
kind *Specifications__to_kind(parse_node *spec) {
	if (Node__is(spec, AMBIGUITY_NT)) spec = spec->down;
	if (Specifications__is_description(spec))
		return Descriptions__to_kind(spec);
	if (Lvalues__is_lvalue(spec)) return Lvalues__to_kind(spec);
	else if (Rvalues__is_rvalue(spec)) return Rvalues__to_kind(spec);
	return NULL;
}

#line 29 "inform7/values-module/Chapter 2/Specifications.w"
kind *Specifications__rvalue_to_kind(parse_node *spec) {
	if (Rvalues__is_rvalue(spec))
		return Rvalues__to_kind(spec);
	return NULL;
}

#line 35 "inform7/values-module/Chapter 2/Specifications.w"
kind *Specifications__to_true_kind(parse_node *spec) {
	if (Lvalues__is_lvalue(spec)) return Lvalues__to_kind(spec);
	else if (Rvalues__is_rvalue(spec)) return Rvalues__to_kind(spec);
	return NULL;
}

#line 41 "inform7/values-module/Chapter 2/Specifications.w"
kind *Specifications__to_true_kind_disambiguated(parse_node *spec) {
	if (Node__is(spec, AMBIGUITY_NT)) spec = spec->down;
	if (Node__is(spec, TEST_VALUE_NT)) spec = spec->down;
	if (Lvalues__is_lvalue(spec)) return Lvalues__to_kind(spec);
	else if (Rvalues__is_rvalue(spec)) return Rvalues__to_kind(spec);
	return NULL;
}

#line 49 "inform7/values-module/Chapter 2/Specifications.w"
int Specifications__is_value(parse_node *spec) {
	node_type_metadata *metadata = NodeType__get_metadata(Node__get_type(spec));
	if ((metadata) &&
		((metadata->category == LVALUE_NCAT) || (metadata->category == RVALUE_NCAT)))
		return TRUE;
	return FALSE;
}

#line 57 "inform7/values-module/Chapter 2/Specifications.w"
int Specifications__is_condition(parse_node *spec) {
	node_type_metadata *metadata = NodeType__get_metadata(Node__get_type(spec));
	if ((metadata) && (metadata->category == COND_NCAT)) return TRUE;
	return FALSE;
}

#line 63 "inform7/values-module/Chapter 2/Specifications.w"
int Specifications__is_phrasal(parse_node *spec) {
	if (NodeType__has_flag(Node__get_type(spec), PHRASAL_NFLAG)) return TRUE;
	return FALSE;
}

#line 73 "inform7/values-module/Chapter 2/Specifications.w"
int Specifications__is_kind_like(parse_node *spec) {
	if (Descriptions__is_kind_like(spec)) return TRUE;
	return FALSE;
}

#line 85 "inform7/values-module/Chapter 2/Specifications.w"
int Specifications__is_description_like(parse_node *p) {
	int g = FALSE;
	if (Specifications__is_description(p)) g = TRUE;
	if (Rvalues__is_object(p)) g = TRUE;
	if (Rvalues__is_nothing_object_constant(p)) g = FALSE;
	return g;
}

#line 93 "inform7/values-module/Chapter 2/Specifications.w"
int Specifications__is_description(parse_node *p) {
	if ((Node__is(p, TEST_VALUE_NT)) &&
		(Rvalues__is_CONSTANT_construction(p->down, CON_description))) return TRUE;
	return FALSE;
}

#line 104 "inform7/values-module/Chapter 2/Specifications.w"
pcalc_prop *Specifications__to_proposition(parse_node *p) {
	if (p == NULL) return NULL;
	if (Specifications__is_description(p))
		return Descriptions__to_proposition(p);
	return Node__get_proposition(p);
}

#line 111 "inform7/values-module/Chapter 2/Specifications.w"
inference_subject *Specifications__to_subject(parse_node *spec) {
	inference_subject *infs = NULL;
	pcalc_prop *prop = Specifications__to_proposition(spec);
	if (prop) {
		parse_node *val = Propositions__describes_value(prop);
		if (val) {
			infs = InferenceSubjects__from_specification(val);
		} else {
			kind *K = Binding__kind_of_variable_0(prop);
			if (Kinds__Behaviour__is_subkind_of_object(K) == FALSE) K = K_object;
			infs = KindSubjects__from_kind(K);
		}
	} else infs = InferenceSubjects__from_specification(spec);
	return infs;
}

#line 132 "inform7/values-module/Chapter 2/Specifications.w"
instance *Specifications__object_exactly_described_if_any(parse_node *spec) {
	if (spec == NULL) return NULL;
	if (Specifications__is_description(spec))
		return Descriptions__to_instance(spec);
	if (Rvalues__is_object(spec)) {
		if (Rvalues__is_nothing_object_constant(spec)) return NULL;
		return Rvalues__to_instance(spec);
	}
	return NULL;
}

#line 149 "inform7/values-module/Chapter 2/Specifications.w"
parse_node *Specifications__new_new_variable_like(kind *K) {
	K = Kinds__unary_con(CON_variable, K);
	parse_node *spec = Specifications__from_kind(K);
	return spec;
}

#line 155 "inform7/values-module/Chapter 2/Specifications.w"
kind *Specifications__kind_of_new_variable_like(parse_node *S) {
	kind *K = Specifications__to_kind(S);
	return Kinds__unary_construction_material(K);
}

#line 160 "inform7/values-module/Chapter 2/Specifications.w"
int Specifications__is_new_variable_like(parse_node *spec) {
	if ((Specifications__is_kind_like(spec)) &&
		(Kinds__get_construct(Specifications__to_kind(spec)) == CON_variable))
		return TRUE;
	return FALSE;
}

#line 173 "inform7/values-module/Chapter 2/Specifications.w"
void Specifications__write_out_in_English(OUTPUT_STREAM, parse_node *spec) {
	if (spec == NULL) WRITE("something unknown");
	else if (Lvalues__is_lvalue(spec)) Lvalues__write_out_in_English(OUT, spec);
	else if (Rvalues__is_rvalue(spec)) Rvalues__write_out_in_English(OUT, spec);
	else if (Specifications__is_condition(spec)) Conditions__write_out_in_English(OUT, spec);
	else if (Node__is(spec, AMBIGUITY_NT)) Specifications__write_out_in_English(OUT, spec->down);
	else WRITE("something unrecognised");
}

#line 195 "inform7/values-module/Chapter 2/Specifications.w"
int cco = 0; 
text_stream *c_s_stage_law = NULL; 
void Specifications__law(text_stream *L) {
	c_s_stage_law = L;
}
text_stream *Specifications__law_applied(void) {
	return c_s_stage_law;
}

#line 211 "inform7/values-module/Chapter 2/Specifications.w"
int Specifications__compare_specificity(parse_node *spec1, parse_node *spec2, int *wont_mix) {
	LOGIF(SPECIFICITIES, "Law %S (test %d): comparing $P with $P\n",
		Specifications__law_applied(), cco++, spec1, spec2);

	
{
#line 249 "inform7/values-module/Chapter 2/Specifications.w"
	if ((spec1 == NULL) && (spec2 != NULL)) return -1;
	if ((spec1 != NULL) && (spec2 == NULL)) return 1;
	if ((spec1 == NULL) && (spec2 == NULL)) return 0;

}
#line 215 "inform7/values-module/Chapter 2/Specifications.w"
;

	int a = Specifications__is_description(spec1),
		b = Specifications__is_description(spec2);
	instance *I1 = Specifications__object_exactly_described_if_any(spec1);
	instance *I2 = Specifications__object_exactly_described_if_any(spec2);

	
{
#line 259 "inform7/values-module/Chapter 2/Specifications.w"
	int aa = TRUE;
	if ((a) && (I1 == NULL)) aa = FALSE;
	int ba = TRUE;
	if ((b) && (I2 == NULL)) ba = FALSE;
	if ((aa) && (!ba)) return 1;
	if ((!aa) && (ba)) return -1;

}
#line 222 "inform7/values-module/Chapter 2/Specifications.w"
;

	
{
#line 270 "inform7/values-module/Chapter 2/Specifications.w"
	if ((I1) && (I2 == NULL)) return 1;
	if ((I1 == NULL) && (I2)) return -1;

}
#line 224 "inform7/values-module/Chapter 2/Specifications.w"
;
	if (I1) 
{
#line 281 "inform7/values-module/Chapter 2/Specifications.w"
	LOGIF(SPECIFICITIES, "Test %d: Comparing specificity of instances $O and $O\n",
		cco, I1, I2);
	int pref = PluginCalls__more_specific(I1, I2);
	if (pref != 0) return pref;

}
#line 225 "inform7/values-module/Chapter 2/Specifications.w"
;

	if (wont_mix) 
{
#line 287 "inform7/values-module/Chapter 2/Specifications.w"
	int ev1 = ((a) || (Specifications__is_value(spec1)));
	int ev2 = ((b) || (Specifications__is_value(spec2)));
	if (Lvalues__get_storage_form(spec1) == PROPERTY_VALUE_NT) ev1 = FALSE;
	if (Lvalues__get_storage_form(spec2) == PROPERTY_VALUE_NT) ev2 = FALSE;
	if ((ev1) && (ev2)) {
		int x = Dash__compatible_with_description(spec1, spec2);
		int y = Dash__compatible_with_description(spec2, spec1);
		if (x == ALWAYS_MATCH) {
			if (y == ALWAYS_MATCH) return 0;
			else return 1;
		}
		if (y == ALWAYS_MATCH) {
			if (x == ALWAYS_MATCH) return 0;
			else return -1;
		}
		if (wont_mix) *wont_mix = TRUE;
	}

}
#line 227 "inform7/values-module/Chapter 2/Specifications.w"
;

	if ((a == TRUE) && (b == TRUE)) { 
		return Descriptions__compare_specificity(spec1, spec2);
	} else if ((a == FALSE) && (b == FALSE)) { 
		
{
#line 315 "inform7/values-module/Chapter 2/Specifications.w"
	int t1 = Node__is(spec1, TABLE_ENTRY_NT);
	int t2 = Node__is(spec2, TABLE_ENTRY_NT);
	if ((t1 == TRUE) && (t2 == FALSE)) return 1;
	if ((t1 == FALSE) && (t2 == TRUE)) return -1;

}
#line 232 "inform7/values-module/Chapter 2/Specifications.w"
;
	} else { 
		
{
#line 328 "inform7/values-module/Chapter 2/Specifications.w"
	if (I1) { if (a == TRUE) return 1; else return -1; }
	else { if (a == TRUE) return -1; else return 1; }

}
#line 234 "inform7/values-module/Chapter 2/Specifications.w"
;
	}
	return 0;
}

#line 337 "inform7/values-module/Chapter 2/Specifications.w"
parse_node *Specifications__nothing(void) {
	return Lvalues__new_actual_NONLOCAL_VARIABLE(
		NonlocalVariables__nothing_pseudo_variable());
}

#line 349 "inform7/values-module/Chapter 2/Specifications.w"
parse_node *Specifications__new_UNKNOWN(wording W) {
	return Node__new_with_words(UNKNOWN_NT, W);
}

#line 356 "inform7/values-module/Chapter 2/Specifications.w"
void Specifications__perform_evaluation_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	parse_node *spec = NULL;
	if (Preform__parse_nt_against_word_range(s_value_NTM, itc->text_supplying_the_case, NULL, NULL)) spec = most_recent_result_p;
	else spec = Specifications__new_UNKNOWN(itc->text_supplying_the_case);
	Dash__check_value(spec, NULL);
	kind *K = Specifications__to_kind(spec);
	WRITE("Kind of value: %u", K);
	if (Kinds__Behaviour__is_quasinumerical(K))
		WRITE(" scaled at k=%d", Kinds__Behaviour__scale_factor(K));
	WRITE("\n");
}

#line 10 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__is_rvalue(parse_node *pn) {
	node_type_metadata *metadata = NodeType__get_metadata(Node__get_type(pn));
	if ((metadata) && (metadata->category == RVALUE_NCAT)) return TRUE;
	return FALSE;
}

#line 32 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_activity(activity *val) {
		CONV_FROM(activity, Activities__to_kind(val)) }
parse_node *Rvalues__from_binary_predicate(binary_predicate *val) {
		CONV_FROM(binary_predicate, Kinds__base_construction(CON_relation)) }
parse_node *Rvalues__from_constant_phrase(constant_phrase *val) {
		CONV_FROM(constant_phrase, Kinds__base_construction(CON_phrase)) }
parse_node *Rvalues__from_equation(equation *val) {
		CONV_FROM(equation, K_equation) }
parse_node *Rvalues__from_named_rulebook_outcome(named_rulebook_outcome *val) {
		CONV_FROM(named_rulebook_outcome, K_rulebook_outcome) }
parse_node *Rvalues__from_property(property *val) {
		CONV_FROM(property, Properties__to_kind(val)) }
parse_node *Rvalues__from_rule(rule *val) {
		CONV_FROM(rule, Rules__to_kind(val)) }
parse_node *Rvalues__from_rulebook(rulebook *val) {
		CONV_FROM(rulebook, Rulebooks__to_kind(val)) }
parse_node *Rvalues__from_table(table *val) {
		CONV_FROM(table, K_table) }
parse_node *Rvalues__from_table_column(table_column *val) {
		CONV_FROM(table_column, Tables__Columns__to_kind(val)) }
parse_node *Rvalues__from_use_option(use_option *val) {
		CONV_FROM(use_option, K_use_option) }
parse_node *Rvalues__from_verb_form(verb_form *val) {
		if (RTVerbs__verb_form_is_instance(val) == FALSE)
			internal_error("created rvalue for non-instance verb form");
		CONV_FROM(verb_form, K_verb) }

#line 67 "inform7/values-module/Chapter 2/Rvalues.w"
activity *Rvalues__to_activity(parse_node *spec) {
		CONV_TO(activity) }
binary_predicate *Rvalues__to_binary_predicate(parse_node *spec) {
		CONV_TO(binary_predicate) }
constant_phrase *Rvalues__to_constant_phrase(parse_node *spec) {
		CONV_TO(constant_phrase) }
equation *Rvalues__to_equation(parse_node *spec) {
		CONV_TO(equation) }
named_rulebook_outcome *Rvalues__to_named_rulebook_outcome(parse_node *spec) {
		CONV_TO(named_rulebook_outcome) }
property *Rvalues__to_property(parse_node *spec) {
		CONV_TO(property) }
rule *Rvalues__to_rule(parse_node *spec) {
		CONV_TO(rule) }
int Rvalues__to_response_marker(parse_node *spec) {
	if (Rvalues__is_CONSTANT_of_kind(spec, K_response)) {
		wording SW = Node__get_text(spec);
		if ((Wordings__length(SW) >= 2) &&
			(Preform__parse_nt_against_word_range(response_letter_NTM, Wordings__one_word(Wordings__last_wn(SW)-1), NULL, NULL)))
			return most_recent_result;
	}
	return -1;
}
rulebook *Rvalues__to_rulebook(parse_node *spec) {
		CONV_TO(rulebook) }
table *Rvalues__to_table(parse_node *spec) {
		CONV_TO(table) }
table_column *Rvalues__to_table_column(parse_node *spec) {
		CONV_TO(table_column) }
use_option *Rvalues__to_use_option(parse_node *spec) {
		CONV_TO(use_option) }
verb_form *Rvalues__to_verb_form(parse_node *spec) {
		CONV_TO(verb_form) }

#line 109 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_instance(instance *I) {
	parse_node *val = Node__new(CONSTANT_NT);
	Node__set_kind_of_value(val, Instances__to_kind(I));
	Node__set_constant_instance(val, I);
	Annotations__write_int(val, constant_enumeration_ANNOT, Instances__get_numerical_value(I));
	Node__set_text(val, Instances__get_name(I, FALSE));
	return val;
}

#line 118 "inform7/values-module/Chapter 2/Rvalues.w"
instance *Rvalues__to_instance(parse_node *spec) {
		CONV_TO(instance) }

#line 124 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__is_object(parse_node *spec) {
	if ((Node__is(spec, CONSTANT_NT)) &&
		(Kinds__Behaviour__is_object(Node__get_kind_of_value(spec))))
		return TRUE;
	return FALSE;
}

#line 131 "inform7/values-module/Chapter 2/Rvalues.w"
instance *Rvalues__to_object_instance(parse_node *spec) {
	if (Rvalues__is_object(spec)) return Rvalues__to_instance(spec);
	return NULL;
}

#line 141 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__new_self_object_constant(void) {
	parse_node *spec = Node__new(CONSTANT_NT);
	Node__set_kind_of_value(spec, K_object);
	Annotations__write_int(spec, self_object_ANNOT, TRUE);
	return spec;
}

#line 148 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__new_nothing_object_constant(void) {
	parse_node *spec = Node__new(CONSTANT_NT);
	Node__set_kind_of_value(spec, K_object);
	Annotations__write_int(spec, nothing_object_ANNOT, TRUE);
	return spec;
}

#line 159 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__is_nothing_object_constant(parse_node *spec) {
	if (Annotations__read_int(spec, nothing_object_ANNOT)) return TRUE;
	return FALSE;
}

#line 164 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__is_self_object_constant(parse_node *spec) {
	if (Annotations__read_int(spec, self_object_ANNOT)) return TRUE;
	return FALSE;
}

#line 174 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_encoded_notation(kind *K, int encoded_value, wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, K);
	Annotations__write_int(spec, explicit_literal_ANNOT, TRUE);
	Annotations__write_int(spec, constant_number_ANNOT, encoded_value);
	return spec;
}

#line 182 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__to_encoded_notation(parse_node *spec) {
	if (Annotations__read_int(spec, explicit_literal_ANNOT))
		return Annotations__read_int(spec, constant_number_ANNOT);
	return 0;
}

#line 192 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_int(int n, wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, K_number);
	Annotations__write_int(spec, explicit_literal_ANNOT, TRUE);
	Annotations__write_int(spec, constant_number_ANNOT, n);
	return spec;
}

#line 200 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__to_int(parse_node *spec) {
	if (spec == NULL) return 0;
	if (Annotations__read_int(spec, explicit_literal_ANNOT))
		return Annotations__read_int(spec, constant_number_ANNOT);
	return 0;
}

#line 212 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_IEEE_754(unsigned int n, wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, K_real_number);
	Annotations__write_int(spec, explicit_literal_ANNOT, TRUE);
	Annotations__write_int(spec, constant_number_ANNOT, (int) n);
	return spec;
}

#line 220 "inform7/values-module/Chapter 2/Rvalues.w"
unsigned int Rvalues__to_IEEE_754(parse_node *spec) {
	if (Rvalues__is_CONSTANT_of_kind(spec, K_real_number))
		return (unsigned int) Annotations__read_int(spec, constant_number_ANNOT);
	return 0x7F800001; 
}

#line 229 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_boolean(int flag, wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, K_truth_state);
	Annotations__write_int(spec, explicit_literal_ANNOT, TRUE);
	Annotations__write_int(spec, constant_number_ANNOT, flag);
	return spec;
}

#line 237 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__to_boolean(parse_node *spec) {
	if (Rvalues__is_CONSTANT_of_kind(spec, K_truth_state))
		return Annotations__read_int(spec, constant_number_ANNOT);
	return FALSE;
}

#line 246 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_Unicode(int code_point, wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, K_unicode_character);
	Annotations__write_int(spec, explicit_literal_ANNOT, TRUE);
	Annotations__write_int(spec, constant_number_ANNOT, code_point);
	return spec;
}

#line 254 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__to_Unicode_point(parse_node *spec) {
	if (Rvalues__is_CONSTANT_of_kind(spec, K_unicode_character))
		return Annotations__read_int(spec, constant_number_ANNOT);
	return 0;
}

#line 263 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_version(semantic_version_number V, wording W) {
	semantic_version_number_holder *H = CREATE(semantic_version_number_holder);
	H->version = V;
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_constant_version_number(spec, H);
	Node__set_kind_of_value(spec, K_version_number);
	return spec;
}

#line 272 "inform7/values-module/Chapter 2/Rvalues.w"
semantic_version_number Rvalues__to_version(parse_node *spec) {
	if (Rvalues__is_CONSTANT_of_kind(spec, K_version_number)) {
		semantic_version_number_holder *H = Node__get_constant_version_number(spec);
		return H->version;
	}
	return VersionNumbers__null();
}

#line 284 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_time(int minutes_since_midnight, wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, TimesOfDay__kind());
	Annotations__write_int(spec, explicit_literal_ANNOT, TRUE);
	Annotations__write_int(spec, constant_number_ANNOT, minutes_since_midnight);
	return spec;
}

#line 292 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_time_period(int minutes, wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, TimesOfDay__time_period());
	Annotations__write_int(spec, explicit_literal_ANNOT, TRUE);
	Annotations__write_int(spec, constant_number_ANNOT, minutes);
	return spec;
}

#line 300 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__to_time(parse_node *spec) {
	if (Rvalues__is_CONSTANT_of_kind(spec, TimesOfDay__kind()))
		return Annotations__read_int(spec, constant_number_ANNOT);
	return 0;
}

#line 306 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__to_time_period(parse_node *spec) {
	if (Rvalues__is_CONSTANT_of_kind(spec, TimesOfDay__time_period()))
		return Annotations__read_int(spec, constant_number_ANNOT);
	return 0;
}

#line 316 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_wording_of_list(kind *K, wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, K);
	return spec;
}

#line 325 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_wording(wording W) {
	parse_node *spec = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(spec, K_text);
	return spec;
}

#line 335 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_unescaped_wording(wording W) {
	parse_node *spec = Rvalues__from_wording(W);
	Annotations__write_int(spec, text_unescaped_ANNOT, TRUE);
	return spec;
}

#line 342 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_iname(inter_name *I) {
	parse_node *spec = Node__new(CONSTANT_NT);
	Node__set_kind_of_value(spec, K_text);
	Annotations__write_int(spec, explicit_literal_ANNOT, TRUE);
	Node__set_explicit_iname(spec, I);
	return spec;
}

#line 356 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__from_pair(parse_node *X, parse_node *Y) {
	if (X == NULL) X = Specifications__new_UNKNOWN(EMPTY_WORDING);
	if (Y == NULL) Y = Specifications__new_UNKNOWN(EMPTY_WORDING);
	kind *kX = Specifications__to_true_kind_disambiguated(X);
	kind *kY = Specifications__to_true_kind_disambiguated(Y);
	kind *K = Kinds__pair_kind(kX, kY);
	parse_node *spec = Node__new(CONSTANT_NT);
	Node__set_kind_of_value(spec, K);
	spec->down = X; spec->down->next = Y;
	return spec;
}

#line 368 "inform7/values-module/Chapter 2/Rvalues.w"
void Rvalues__to_pair(parse_node *pair, parse_node **X, parse_node **Y) {
	*X = pair->down;
	*Y = pair->down->next;
}

#line 379 "inform7/values-module/Chapter 2/Rvalues.w"
parse_node *Rvalues__constant_description(pcalc_prop *prop, wording W) {
	parse_node *con = Node__new_with_words(CONSTANT_NT, W);
	Node__set_kind_of_value(con,
		Kinds__unary_con(CON_description, K_object));
	Rvalues__set_constant_description_proposition(con, prop);
	return con;
}

#line 387 "inform7/values-module/Chapter 2/Rvalues.w"
void Rvalues__set_constant_description_proposition(parse_node *spec, pcalc_prop *prop) {
	if (Rvalues__is_CONSTANT_construction(spec, CON_description)) {
		Node__set_proposition(spec, prop);
		Node__set_kind_of_value(spec,
			Kinds__unary_con(CON_description,
				Binding__infer_kind_of_variable_0(prop)));
	} else internal_error("set constant description proposition wrongly");
}

#line 399 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__is_CONSTANT_construction(parse_node *spec, kind_constructor *con) {
	if ((Node__is(spec, CONSTANT_NT)) &&
		(Kinds__get_construct(Node__get_kind_of_value(spec)) == con))
		return TRUE;
	return FALSE;
}

#line 406 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__is_CONSTANT_of_kind(parse_node *spec, kind *K) {
	if ((Node__is(spec, CONSTANT_NT)) &&
		(Kinds__eq(Node__get_kind_of_value(spec), K)))
		return TRUE;
	return FALSE;
}

#line 446 "inform7/values-module/Chapter 2/Rvalues.w"
int Rvalues__compare_CONSTANT(parse_node *spec1, parse_node *spec2) {
	if (Node__is(spec1, CONSTANT_NT) == FALSE) return FALSE;
	if (Node__is(spec2, CONSTANT_NT) == FALSE) return FALSE;
	kind *K1 = Node__get_kind_of_value(spec1);
	kind *K2 = Node__get_kind_of_value(spec2);
	if ((Kinds__conforms_to(K1, K2) == FALSE) &&
		(Kinds__conforms_to(K2, K1) == FALSE)) return FALSE;
	if (Kinds__eq(K1, K_text)) {
		if (Wordings__match_perhaps_quoted(
			Node__get_text(spec1), Node__get_text(spec2))) return TRUE;
		return FALSE;
	}
	switch (Kinds__Behaviour__get_constant_compilation_method(K1)) {
		case LITERAL_CCM:
			if (Rvalues__to_encoded_notation(spec1) ==
				Rvalues__to_encoded_notation(spec2)) return TRUE;
			return FALSE;
		case NAMED_CONSTANT_CCM: {
			instance *I1 = Rvalues__to_instance(spec1);
			instance *I2 = Rvalues__to_instance(spec2);
			if (I1 == I2) return TRUE;
			return FALSE;
		}
		case SPECIAL_CCM: {
			COMPARE_CONSTANTS_USING(CON_activity, activity, Rvalues__to_activity)
			KKCOMPARE_CONSTANTS_USING(object, instance, Rvalues__to_object_instance)
			COMPARE_CONSTANTS_USING(CON_phrase, constant_phrase, Rvalues__to_constant_phrase)
			COMPARE_CONSTANTS_USING(CON_property, property, Rvalues__to_property)
			COMPARE_CONSTANTS_USING(CON_rule, rule, Rvalues__to_rule)
			COMPARE_CONSTANTS_USING(CON_rulebook, rulebook, Rvalues__to_rulebook)
			COMPARE_CONSTANTS_USING(CON_table_column, table_column, Rvalues__to_table_column)
			KCOMPARE_CONSTANTS(equation, equation)
			COMPARE_CONSTANTS_USING(CON_relation, binary_predicate, Rvalues__to_binary_predicate)
			KCOMPARE_CONSTANTS(rulebook_outcome, named_rulebook_outcome)
			KCOMPARE_CONSTANTS(table, table)
			KCOMPARE_CONSTANTS(use_option, use_option)
			int rv = NOT_APPLICABLE;
			PluginCalls__compare_constant(spec1, spec2, &rv);
			if (rv != NOT_APPLICABLE) return rv;
		}
	}
	return FALSE;
}

#line 493 "inform7/values-module/Chapter 2/Rvalues.w"
void Rvalues__write_out_in_English(OUTPUT_STREAM, parse_node *spec) {
	switch (Node__get_type(spec)) {
		case PHRASE_TO_DECIDE_VALUE_NT: {
			kind *dtr = Specifications__to_kind(spec);
			if (dtr == NULL) WRITE("a phrase");
			else {
				WRITE("an instruction to work out ");
				Kinds__Textual__write_articled(OUT, dtr);
			}
			break;
		}
		case CONSTANT_NT: {
			wording W = Node__get_text(spec);
			if (Rvalues__is_CONSTANT_construction(spec, CON_property)) {
				if (Wordings__nonempty(W)) WRITE("%+W", W);
				else WRITE("the name of a property");
				return;
			}
			if (Wordings__nonempty(W)) WRITE("%+W", W);
			else {
				WRITE("a nameless ");
				kind *dtr = Specifications__to_kind(spec);
				Kinds__Textual__write(OUT, dtr);
			}
			break;
		}
	}
}

#line 526 "inform7/values-module/Chapter 2/Rvalues.w"
kind *Rvalues__to_kind(parse_node *spec) {
	if (spec == NULL) internal_error("Rvalues__to_kind on NULL");
	switch (Node__get_type(spec)) {
		case CONSTANT_NT:
			if (Rvalues__is_object(spec))
				
{
#line 550 "inform7/values-module/Chapter 2/Rvalues.w"
	if (Annotations__read_int(spec, self_object_ANNOT)) return K_object;
	else if (Annotations__read_int(spec, nothing_object_ANNOT)) return K_object;
	else {
		instance *I = Rvalues__to_instance(spec);
		if (I) return Instances__to_kind(I);
	}

}
#line 531 "inform7/values-module/Chapter 2/Rvalues.w"
;
			if (Rvalues__is_CONSTANT_construction(spec, CON_relation))
				
{
#line 558 "inform7/values-module/Chapter 2/Rvalues.w"
	binary_predicate *bp = Rvalues__to_binary_predicate(spec);
	return BinaryPredicates__kind(bp);

}
#line 533 "inform7/values-module/Chapter 2/Rvalues.w"
;
			if (Rvalues__is_CONSTANT_construction(spec, CON_property))
				
{
#line 562 "inform7/values-module/Chapter 2/Rvalues.w"
	property *prn = Rvalues__to_property(spec);
	if (prn->either_or_data) return Kinds__unary_con(CON_property, K_truth_state);
	return Kinds__unary_con(CON_property, ValueProperties__kind(prn));

}
#line 535 "inform7/values-module/Chapter 2/Rvalues.w"
;
			if (Rvalues__is_CONSTANT_construction(spec, CON_phrase))
				
{
#line 577 "inform7/values-module/Chapter 2/Rvalues.w"
	return ToPhraseFamily__kind(Rvalues__to_constant_phrase(spec));

}
#line 537 "inform7/values-module/Chapter 2/Rvalues.w"
;
			if (Rvalues__is_CONSTANT_construction(spec, CON_list_of))
				
{
#line 567 "inform7/values-module/Chapter 2/Rvalues.w"
	return Lists__kind_of_list_at(Node__get_text(spec));

}
#line 539 "inform7/values-module/Chapter 2/Rvalues.w"
;
			if (Rvalues__is_CONSTANT_construction(spec, CON_table_column))
				
{
#line 570 "inform7/values-module/Chapter 2/Rvalues.w"
	return Kinds__unary_con(CON_table_column,
		Tables__Columns__get_kind(Rvalues__to_table_column(spec)));

}
#line 541 "inform7/values-module/Chapter 2/Rvalues.w"
;
			return Node__get_kind_of_value(spec);
		case PHRASE_TO_DECIDE_VALUE_NT:
			
{
#line 604 "inform7/values-module/Chapter 2/Rvalues.w"
	parse_node *deciding_inv = spec->down->down;
	if (deciding_inv) {
		id_body *idb = Node__get_phrase_invoked(deciding_inv);
		if ((idb) && (IDTypeData__get_mor(&(idb->type_data)) == DECIDES_VALUE_MOR)) {
			if (IDTypeData__return_decided_dimensionally(&(idb->type_data))) {
				if (Node__get_kind_resulting(deciding_inv))
					return Node__get_kind_resulting(deciding_inv);
				return K_value;
			} else {
				if (Node__get_kind_resulting(deciding_inv))
					return Node__get_kind_resulting(deciding_inv);
				kind *K = IDTypeData__get_return_kind(&(idb->type_data));
				if (Kinds__Behaviour__definite(K) == FALSE) return K_value;
				return K;
			}
		}
	}
	return NULL;

}
#line 544 "inform7/values-module/Chapter 2/Rvalues.w"
;
	}
	internal_error("unknown evaluating VALUE type"); return NULL;
}

#line 63 "inform7/values-module/Chapter 2/Lvalues.w"
parse_node *Lvalues__new_LOCAL_VARIABLE(wording W, local_variable *lvar) {
	parse_node *spec = Node__new(LOCAL_VARIABLE_NT);
	Node__set_text(spec, W);
	Node__set_constant_local_variable(spec, lvar);
	if (lvar == NULL) internal_error("bad local variable");
	return spec;
}

#line 71 "inform7/values-module/Chapter 2/Lvalues.w"
parse_node *Lvalues__new_actual_NONLOCAL_VARIABLE(nonlocal_variable *nlv) {
	parse_node *spec = Node__new(NONLOCAL_VARIABLE_NT);
	Node__set_constant_nonlocal_variable(spec, nlv);
	Node__set_text(spec, nlv->name);
	return spec;
}

#line 81 "inform7/values-module/Chapter 2/Lvalues.w"
local_variable *Lvalues__get_local_variable_if_any(parse_node *spec) {
	if (Node__is(spec, LOCAL_VARIABLE_NT))
		return Node__get_constant_local_variable(spec);
	return NULL;
}

#line 91 "inform7/values-module/Chapter 2/Lvalues.w"
parse_node *Lvalues__new_TABLE_ENTRY(wording W) {
	parse_node *spec = Node__new_with_words(TABLE_ENTRY_NT, W);
	return spec;
}

#line 99 "inform7/values-module/Chapter 2/Lvalues.w"
parse_node *Lvalues__new_LIST_ENTRY(parse_node *owner, parse_node *index) {
	parse_node *spec = Node__new(LIST_ENTRY_NT);
	spec->down = owner;
	spec->down->next = index;
	return spec;
}

#line 115 "inform7/values-module/Chapter 2/Lvalues.w"
parse_node *Lvalues__new_PROPERTY_VALUE(parse_node *prop, parse_node *owner) {
	parse_node *spec = Node__new(PROPERTY_VALUE_NT);
	spec->down = prop;
	spec->down->next = owner;
	Node__set_text(spec,
		Wordings__union(Node__get_text(prop), Node__get_text(owner)));
	return spec;
}

#line 127 "inform7/values-module/Chapter 2/Lvalues.w"
parse_node *Lvalues__underlying_property(parse_node *spec) {
	if (Node__is(spec, PROPERTY_VALUE_NT)) {
		if (Rvalues__is_self_object_constant(spec->down->next))
			return spec->down;
		return spec;
	}
	internal_error("no underlying property"); return NULL;
}

#line 139 "inform7/values-module/Chapter 2/Lvalues.w"
int Lvalues__is_lvalue(parse_node *spec) {
	node_type_metadata *metadata = NodeType__get_metadata(Node__get_type(spec));
	if ((metadata) && (metadata->category == LVALUE_NCAT)) return TRUE;
	return FALSE;
}

#line 145 "inform7/values-module/Chapter 2/Lvalues.w"
node_type_t Lvalues__get_storage_form(parse_node *spec) {
	if (Lvalues__is_lvalue(spec)) return Node__get_type(spec);
	return UNKNOWN_NT;
}

#line 153 "inform7/values-module/Chapter 2/Lvalues.w"
int Lvalues__is_actual_NONLOCAL_VARIABLE(parse_node *spec) {
	if (Node__is(spec, NONLOCAL_VARIABLE_NT)) return TRUE;
	return FALSE;
}

#line 158 "inform7/values-module/Chapter 2/Lvalues.w"
nonlocal_variable *Lvalues__get_nonlocal_variable_if_any(parse_node *spec) {
	if (Node__is(spec, NONLOCAL_VARIABLE_NT))
		return Node__get_constant_nonlocal_variable(spec);
	return NULL;
}

#line 164 "inform7/values-module/Chapter 2/Lvalues.w"
int Lvalues__is_constant_NONLOCAL_VARIABLE(parse_node *spec) {
	nonlocal_variable *nlv = Lvalues__get_nonlocal_variable_if_any(spec);
	if (nlv) return NonlocalVariables__is_constant(nlv);
	return FALSE;
}

#line 174 "inform7/values-module/Chapter 2/Lvalues.w"
int Lvalues__is_global_variable(parse_node *spec) {
	if (Lvalues__get_nonlocal_variable_if_any(spec)) return TRUE;
	return FALSE;
}

#line 182 "inform7/values-module/Chapter 2/Lvalues.w"
void Lvalues__write_out_in_English(OUTPUT_STREAM, parse_node *spec) {
	switch(Node__get_type(spec)) {
		case LOCAL_VARIABLE_NT: WRITE("a temporary named value"); break;
		case NONLOCAL_VARIABLE_NT:
			if (Node__get_kind_of_value(spec)) {
				Kinds__Textual__write_articled(OUT, Node__get_kind_of_value(spec));
				WRITE(" that varies");
			} else WRITE("a non-temporary variable");
			break;
		case TABLE_ENTRY_NT: WRITE("a table entry"); break;
		case LIST_ENTRY_NT: WRITE("a list entry"); break;
		case PROPERTY_VALUE_NT:
			if ((Node__no_children(spec) == 2) &&
				(Rvalues__is_CONSTANT_construction(spec->down, CON_property))) {
				property *prn = Rvalues__to_property(
					spec->down);
				WRITE("a property whose value is ");
				Kinds__Textual__write_articled(OUT, ValueProperties__kind(prn));
			} else WRITE("a property belonging to something");
			break;
		default: WRITE("a stored value"); break;
	}
}

#line 209 "inform7/values-module/Chapter 2/Lvalues.w"
kind *Lvalues__to_kind(parse_node *spec) {
	if (spec == NULL) internal_error("Rvalues__to_kind on NULL");
	switch (Node__get_type(spec)) {
		case LOCAL_VARIABLE_NT: 
{
#line 222 "inform7/values-module/Chapter 2/Lvalues.w"
	local_variable *lvar = Node__get_constant_local_variable(spec);
	if (lvar == NULL) return K_value; 
	return LocalVariables__kind(lvar);

}
#line 212 "inform7/values-module/Chapter 2/Lvalues.w"
;
		case NONLOCAL_VARIABLE_NT: 
{
#line 227 "inform7/values-module/Chapter 2/Lvalues.w"
	nonlocal_variable *nlv = Node__get_constant_nonlocal_variable(spec);
	return NonlocalVariables__kind(nlv);

}
#line 213 "inform7/values-module/Chapter 2/Lvalues.w"
;
		case TABLE_ENTRY_NT: 
{
#line 234 "inform7/values-module/Chapter 2/Lvalues.w"
	if (Node__no_children(spec) > 0) { 
		parse_node *fts = spec->down;
		table_column *tc = Rvalues__to_table_column(fts);
		return Tables__Columns__get_kind(tc);
	}
	return NULL; 

}
#line 214 "inform7/values-module/Chapter 2/Lvalues.w"
;
		case LIST_ENTRY_NT: 
{
#line 242 "inform7/values-module/Chapter 2/Lvalues.w"
	if (Node__no_children(spec) == 2) { 
		kind *K1 = Specifications__to_kind(spec->down);
		if (Kinds__unary_construction_material(K1)) return Kinds__unary_construction_material(K1);
		return K_value; 
	}
	return NULL; 

}
#line 215 "inform7/values-module/Chapter 2/Lvalues.w"
;
		case PROPERTY_VALUE_NT: 
{
#line 250 "inform7/values-module/Chapter 2/Lvalues.w"
	if (Node__no_children(spec) == 2) {
		property *prn = Rvalues__to_property(spec->down);
		if ((prn) && (Properties__is_either_or(prn) == FALSE)) return ValueProperties__kind(prn);
		return K_value; 
	}
	return NULL; 

}
#line 216 "inform7/values-module/Chapter 2/Lvalues.w"
;
	}
	return K_value; 
}

#line 53 "inform7/values-module/Chapter 2/Conditions.w"
parse_node *Conditions__new(time_period *tp) {
	parse_node *spec = Node__new(TEST_PROPOSITION_NT);
	Conditions__attach_historic_requirement(spec, tp);
	return spec;
}

#line 62 "inform7/values-module/Chapter 2/Conditions.w"
parse_node *Conditions__new_LOGICAL_AND(parse_node *spec1, parse_node *spec2) {
	parse_node *spec = Node__new(LOGICAL_AND_NT);
	spec->down = spec1;
	spec->down->next = spec2;
	return spec;
}

#line 69 "inform7/values-module/Chapter 2/Conditions.w"
parse_node *Conditions__new_LOGICAL_OR(parse_node *spec1, parse_node *spec2) {
	parse_node *spec = Node__new(LOGICAL_OR_NT);
	spec->down = spec1;
	spec->down->next = spec2;
	return spec;
}

#line 77 "inform7/values-module/Chapter 2/Conditions.w"
parse_node *Conditions__negate(parse_node *cond) {
	if (Node__is(cond, LOGICAL_NOT_NT)) return cond->down;
	parse_node *spec = Node__new_with_words(LOGICAL_NOT_NT, Node__get_text(cond));
	spec->down = cond;
	return spec;
}

#line 88 "inform7/values-module/Chapter 2/Conditions.w"
parse_node *Conditions__new_TEST_PROPOSITION(pcalc_prop *prop) {
	parse_node *spec = Node__new(TEST_PROPOSITION_NT);
	Node__set_proposition(spec, prop);
	return spec;
}

#line 98 "inform7/values-module/Chapter 2/Conditions.w"
parse_node *Conditions__new_TEST_PHRASE_OPTION(int opt_num) {
	parse_node *spec = Node__new(TEST_PHRASE_OPTION_NT);
	Annotations__write_int(spec, phrase_option_ANNOT, opt_num);
	return spec;
}

#line 109 "inform7/values-module/Chapter 2/Conditions.w"
parse_node *Conditions__attach_tense(parse_node *cond, int t) {
	parse_node *spec = NULL;
	grammatical_usage *gu = Stock__new_usage(NULL, Task__language_of_syntax());
	Stock__add_form_to_usage(gu, Lcon__set_tense(Lcon__base(), t));
	if (Node__is(cond, LOGICAL_TENSE_NT)) {
		spec = cond;
	} else {
		spec = Node__new_with_words(LOGICAL_TENSE_NT, Node__get_text(cond));
		spec->down = cond;
	}
	Node__set_tense_marker(spec, gu);
	return spec;
}

#line 123 "inform7/values-module/Chapter 2/Conditions.w"
parse_node *Conditions__attach_historic_requirement(parse_node *cond, time_period *tp) {
	if (Node__is(cond, AMBIGUITY_NT)) {
		parse_node *amb = NULL;
		for (cond = cond->down; cond; cond = cond->next_alternative) {
			parse_node *reading = Node__duplicate(cond);
			reading->next_alternative = NULL;
			reading = Conditions__attach_historic_requirement(reading, tp);
			if (Node__is(reading, UNKNOWN_NT) == FALSE)
				amb = SyntaxTree__add_reading(amb,
					reading, Node__get_text(cond));
		}
		return amb;
	}
	parse_node *spec = NULL;
	if (Node__is(cond, LOGICAL_TENSE_NT)) {
		spec = cond;
	} else {
		spec = Node__new_with_words(LOGICAL_TENSE_NT, Node__get_text(cond));
		spec->down = cond;
	}
	Node__set_condition_tense(spec, tp);
	return spec;
}

#line 150 "inform7/values-module/Chapter 2/Conditions.w"
void Conditions__write_out_in_English(OUTPUT_STREAM, parse_node *spec) {
	if (Specifications__is_description(spec)) {
		Descriptions__write_out_in_English(OUT, spec);
	} else if ((Node__is(spec, TEST_VALUE_NT)) && (Node__is(spec->down, CONSTANT_NT))) {
		kind *K = Specifications__to_kind(spec->down);
		if (K) {
			Kinds__Textual__write_articled(OUT, K);
			return;
		}
	} else {
		WRITE("a condition");
	}
}

#line 173 "inform7/values-module/Chapter 2/Conditions.w"
int Conditions__compare_specificity_of_CONDITIONs(parse_node *spec1, parse_node *spec2) {
	if ((spec1 == NULL) && (spec2 == NULL)) return 0;
	int count1 = Conditions__count(spec1);
	int count2 = Conditions__count(spec2);
	if (count1 > count2) return 1;
	if (count1 < count2) return -1;
	return 0;
}

#line 188 "inform7/values-module/Chapter 2/Conditions.w"
int Conditions__count(parse_node *spec) {
	if (spec == NULL) return 0;
	if (Specifications__is_condition(spec) == FALSE) return 1;
	switch (Node__get_type(spec)) {
		case LOGICAL_AND_NT:
			return Conditions__count(spec->down)
				+ Conditions__count(spec->down->next);
		case LOGICAL_OR_NT:
			return -1;
		case LOGICAL_NOT_NT:
			return Conditions__count(spec->down);
		case LOGICAL_TENSE_NT:
			return Conditions__count(spec->down);
		case TEST_PROPOSITION_NT:
			return Propositions__length(Specifications__to_proposition(spec));
		case TEST_PHRASE_OPTION_NT:
		case TEST_VALUE_NT:
			return 1;
	}
	return 0;
}

#line 12 "inform7/values-module/Chapter 2/Descriptions.w"
parse_node *Descriptions__from_proposition(pcalc_prop *prop, wording W) {
	parse_node *spec = Node__new_with_words(TEST_VALUE_NT, W);
	spec->down = Rvalues__constant_description(prop, W);
	return spec;
}

#line 18 "inform7/values-module/Chapter 2/Descriptions.w"
pcalc_prop *Descriptions__to_proposition(parse_node *spec) {
	if ((Specifications__is_description(spec)) || (Node__is(spec, TEST_VALUE_NT))) {
		spec = spec->down;
	} else {
		LOG("Spec: $T\n", spec);
		internal_error("tried to extract proposition from non-description");
	}
	if (Rvalues__is_CONSTANT_construction(spec, CON_description))
		return Specifications__to_proposition(spec);
	return NULL;
}

#line 30 "inform7/values-module/Chapter 2/Descriptions.w"
pcalc_prop *Descriptions__to_unbound_proposition(parse_node *spec) {
	pcalc_prop *prop = Descriptions__to_proposition(spec);
	if (prop) prop = Binding__unbind(prop);
	return prop;
}

#line 39 "inform7/values-module/Chapter 2/Descriptions.w"
void Descriptions__set_proposition(parse_node *spec, pcalc_prop *prop) {
	if (Specifications__is_description(spec)) spec = spec->down;
	else internal_error("tried to set proposition for non-description");
	if (Rvalues__is_CONSTANT_construction(spec, CON_description))
		Rvalues__set_constant_description_proposition(spec, prop);
	else internal_error("set domain proposition wrongly");
}

#line 52 "inform7/values-module/Chapter 2/Descriptions.w"
parse_node *Descriptions__from_kind(kind *K, int composited) {
	parse_node *spec = Descriptions__from_proposition(NULL, EMPTY_WORDING);
	if (K) { 
		pcalc_prop *prop;
		if (composited)
			prop = KindPredicates__new_composited_atom(K, Terms__new_variable(0));
		else
			prop = KindPredicates__new_atom(K, Terms__new_variable(0));
		TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_no_problem_reporting());
		Descriptions__set_proposition(spec, prop);
	}
	return spec;
}

#line 67 "inform7/values-module/Chapter 2/Descriptions.w"
kind *Descriptions__to_kind(parse_node *spec) {
	return Binding__infer_kind_of_variable_0(
		Descriptions__to_proposition(spec));
}

#line 76 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__makes_kind_explicit(parse_node *spec) {
	if ((Specifications__is_description(spec)) &&
		(Descriptions__explicit_kind(spec))) return TRUE;
	return FALSE;
}

#line 82 "inform7/values-module/Chapter 2/Descriptions.w"
kind *Descriptions__explicit_kind(parse_node *spec) {
	return Propositions__describes_kind(Descriptions__to_proposition(spec));
}

#line 92 "inform7/values-module/Chapter 2/Descriptions.w"
parse_node *Descriptions__from_instance(instance *I, wording W) {
	if (I == NULL) internal_error("description of null instance");
	parse_node *val = Rvalues__from_instance(I);
	pcalc_prop *prop = Atoms__prop_x_is_constant(val);
	TypecheckPropositions__type_check(prop,
		TypecheckPropositions__tc_no_problem_reporting());
	return Descriptions__from_proposition(prop, W);
}

#line 101 "inform7/values-module/Chapter 2/Descriptions.w"
instance *Descriptions__to_instance(parse_node *spec) {
	if (Specifications__is_description(spec)) {
		pcalc_prop *prop = Descriptions__to_proposition(spec);
		parse_node *val = Propositions__describes_value(prop);
		if (val == NULL) return NULL;
		return Rvalues__to_instance(val);
	}
	return NULL;
}

#line 119 "inform7/values-module/Chapter 2/Descriptions.w"
parse_node *Descriptions__to_rvalue(parse_node *spec) {
	if (Rvalues__is_CONSTANT_construction(spec, CON_description)) return spec;
	if (Specifications__is_description(spec) == FALSE) {
		LOG("$T\n", spec); internal_error("not a description");
	}
	pcalc_prop *prop = Propositions__copy(
		Descriptions__to_proposition(spec));
	if (prop) {
		prop = Propositions__trim_universal_quantifier(prop);
		if (Binding__number_free(prop) != 1)
			return NULL; 
	}

	parse_node *con = Node__new(CONSTANT_NT);
	Node__set_kind_of_value(con,
		Kinds__unary_con(CON_description,
			Binding__infer_kind_of_variable_0(prop)));
	Node__set_proposition(con, prop);
	Node__set_text(con, Node__get_text(spec));
	return con;
}

#line 149 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__is_qualified(parse_node *spec) {
	if ((Specifications__is_description(spec)) &&
		((Descriptions__is_complex(spec)) ||
			(Descriptions__number_of_adjectives_applied_to(spec) > 0)))
		return TRUE;
	return FALSE;
}

#line 157 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__is_kind_like(parse_node *spec) {
	if ((Specifications__is_description(spec)) &&
		(Propositions__length(Descriptions__to_proposition(spec)) == 1) &&
		(Descriptions__explicit_kind(spec)))
		return TRUE;
	return FALSE;
}

#line 165 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__is_complex(parse_node *spec) {
	if (Specifications__is_description(spec))
		return Propositions__is_complex(
			Descriptions__to_proposition(spec));
	return FALSE;
}

#line 172 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__is_adjectives_plus_kind(parse_node *spec) {
	if (Specifications__is_description(spec)) {
		if (Descriptions__number_of_adjectives_applied_to(spec) == 0)
			return FALSE;
		kind *K = Descriptions__explicit_kind(spec);
		if (K) return TRUE;
	}
	return FALSE;
}

#line 193 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__number_of_adjectives_applied_to(parse_node *spec) {
	return Propositions__count_adjectives(
		Descriptions__to_proposition(spec));
}

#line 198 "inform7/values-module/Chapter 2/Descriptions.w"
unary_predicate *Descriptions__first_unary_predicate(parse_node *spec) {
	return Propositions__first_unary_predicate(
		Descriptions__to_proposition(spec), NULL);
}

#line 203 "inform7/values-module/Chapter 2/Descriptions.w"
void Descriptions__add_to_adjective_list(unary_predicate *au, parse_node *spec) {
	pcalc_prop *prop = Descriptions__to_proposition(spec);
	adjective *aph = AdjectivalPredicates__to_adjective(au);
	int negated = FALSE;
	if (AdjectivalPredicates__parity(au) == FALSE) negated = TRUE;
	prop = Propositions__concatenate(prop,
		AdjectivalPredicates__new_atom_on_x(aph, negated));
	TypecheckPropositions__type_check(prop,
		TypecheckPropositions__tc_no_problem_reporting());
	Descriptions__set_proposition(spec, prop);
}

#line 215 "inform7/values-module/Chapter 2/Descriptions.w"
void Descriptions__add_to_adjective_list_w(unary_predicate *au, parse_node *spec) {
	quantifier *Q = Descriptions__get_quantifier(spec);
	int N = Descriptions__get_quantification_parameter(spec);
	pcalc_prop *prop = Descriptions__get_inner_prop(spec);
	adjective *aph = AdjectivalPredicates__to_adjective(au);
	int negated = FALSE;
	if (AdjectivalPredicates__parity(au) == FALSE) negated = TRUE;
	prop = Propositions__concatenate(prop,
		AdjectivalPredicates__new_atom_on_x(aph, negated));
	TypecheckPropositions__type_check(prop,
		TypecheckPropositions__tc_no_problem_reporting());
	Descriptions__set_proposition(spec, prop);
	if (Q) Descriptions__quantify(spec, Q, N);
}

#line 234 "inform7/values-module/Chapter 2/Descriptions.w"
void Descriptions__quantify(parse_node *spec, quantifier *q, int par) {
	pcalc_prop *prop = Descriptions__to_proposition(spec);
	if (q != exists_quantifier)
		prop = Propositions__concatenate(Atoms__new(DOMAIN_OPEN_ATOM), prop);
	prop = Propositions__concatenate(Atoms__QUANTIFIER_new(q, 0, par), prop);
	if (q != exists_quantifier)
		prop = Propositions__concatenate(prop, Atoms__new(DOMAIN_CLOSE_ATOM));
	Descriptions__set_proposition(spec, prop);
	TypecheckPropositions__type_check(prop, TypecheckPropositions__tc_no_problem_reporting());
}

#line 245 "inform7/values-module/Chapter 2/Descriptions.w"
pcalc_prop *Descriptions__get_inner_prop(parse_node *spec) {
	pcalc_prop *prop = Descriptions__to_proposition(spec);
	if ((prop) && (Atoms__get_quantifier(prop))) {
		prop = Propositions__copy(prop);
		prop = Propositions__ungroup_after(prop, prop, NULL);
		return prop->next;
	}
	return SentencePropositions__from_spec(spec);
}

#line 255 "inform7/values-module/Chapter 2/Descriptions.w"
pcalc_prop *Descriptions__get_quantified_prop(parse_node *spec) {
	pcalc_prop *prop = Descriptions__to_proposition(spec);
	if ((prop) && (Atoms__get_quantifier(prop)) &&
		(Atoms__get_quantification_parameter(prop) > 0)) {
		prop = Propositions__copy(prop);
		prop = Propositions__ungroup_after(prop, prop, NULL);
		return prop->next;
	}
	return SentencePropositions__from_spec(spec);
}

#line 266 "inform7/values-module/Chapter 2/Descriptions.w"
quantifier *Descriptions__get_quantifier(parse_node *spec) {
	if (Specifications__is_description(spec))
		return Atoms__get_quantifier(Descriptions__to_proposition(spec));
	return NULL;
}

#line 272 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__get_quantification_parameter(parse_node *spec) {
	if (Specifications__is_description(spec))
		return Atoms__get_quantification_parameter(Descriptions__to_proposition(spec));
	return 0;
}

#line 283 "inform7/values-module/Chapter 2/Descriptions.w"
void Descriptions__attach_calling(parse_node *spec, wording C) {
	kind *K = Descriptions__explicit_kind(spec);
	pcalc_prop *prop = Descriptions__to_proposition(spec);
	prop = Propositions__concatenate(
		prop,
		CreationPredicates__calling_up(C, Terms__new_variable(0), K));
	TypecheckPropositions__type_check(prop, TypecheckPropositions__tc_no_problem_reporting());
	Descriptions__set_proposition(spec, prop);
}

#line 293 "inform7/values-module/Chapter 2/Descriptions.w"
wording Descriptions__get_calling(parse_node *spec) {
	if (Specifications__is_description(spec))
		for (pcalc_prop *pp = Descriptions__to_proposition(spec); pp; pp = pp->next)
			if (CreationPredicates__is_calling_up_atom(pp))
				return CreationPredicates__get_calling_name(pp);
	return EMPTY_WORDING;
}

#line 301 "inform7/values-module/Chapter 2/Descriptions.w"
void Descriptions__clear_calling(parse_node *spec) {
	if (spec == NULL) return;
	pcalc_prop *pp, *prev_pp = NULL;
	for (pp = Descriptions__to_proposition(spec); pp; prev_pp = pp, pp = pp->next)
		if (CreationPredicates__is_calling_up_atom(pp)) {
			Descriptions__set_proposition(spec,
				Propositions__delete_atom(
					Descriptions__to_proposition(spec), prev_pp));
			return;
		}
}

#line 313 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__makes_callings(parse_node *spec) {
	if (spec == NULL) return FALSE;
	if (Specifications__is_description(spec)) {
		if (CreationPredicates__contains_callings(Descriptions__to_proposition(spec)))
			return TRUE;
		wording C = Descriptions__get_calling(spec);
		if (Wordings__nonempty(C)) return TRUE;
	}
	return FALSE;
}

#line 327 "inform7/values-module/Chapter 2/Descriptions.w"
void Descriptions__write_out_in_English(OUTPUT_STREAM, parse_node *spec) {
	kind *K = Specifications__to_kind(spec);
	WRITE("a description");
	if (K) {
		wording KW = Kinds__Behaviour__get_name(K, TRUE);
		if (Wordings__nonempty(KW)) WRITE(" of %+W", KW);
	}
}

#line 342 "inform7/values-module/Chapter 2/Descriptions.w"
int Descriptions__compare_specificity(parse_node *spec1, parse_node *spec2) {
	
{
#line 364 "inform7/values-module/Chapter 2/Descriptions.w"
	int comp1 = Descriptions__is_complex(spec1);
	int comp2 = Descriptions__is_complex(spec2);
	if ((comp1) || (comp2)) {
		if (comp2 == FALSE) return 1;
		if (comp1 == FALSE) return -1;
		int len1 = Propositions__length(Descriptions__to_proposition(spec1));
		int len2 = Propositions__length(Descriptions__to_proposition(spec2));
		if ((len1 > 0) || (len2 > 0)) {
			LOGIF(SPECIFICITIES,
				"Test %d: Comparing specificity of props:\n(%d) $D\n(%d) $D\n",
				cco, len1, Descriptions__to_proposition(spec1), len2, Descriptions__to_proposition(spec2));
		}
		if (len1 > len2) return 1;
		if (len1 < len2) return -1;
	}

}
#line 343 "inform7/values-module/Chapter 2/Descriptions.w"
;
	
{
#line 381 "inform7/values-module/Chapter 2/Descriptions.w"
	if (Dash__compatible_with_description(spec1, spec2) == ALWAYS_MATCH) {
		if (Dash__compatible_with_description(spec2, spec1) != ALWAYS_MATCH) return 1;
	} else {
		if (Dash__compatible_with_description(spec2, spec1) == ALWAYS_MATCH) return -1;
	}

}
#line 344 "inform7/values-module/Chapter 2/Descriptions.w"
;
	
{
#line 388 "inform7/values-module/Chapter 2/Descriptions.w"
	int count1 = Descriptions__number_of_adjectives_applied_to(spec1);
	int count2 = Descriptions__number_of_adjectives_applied_to(spec2);
	if (count1 > count2) return 1;
	if (count1 < count2) return -1;

}
#line 345 "inform7/values-module/Chapter 2/Descriptions.w"
;
	
{
#line 394 "inform7/values-module/Chapter 2/Descriptions.w"
	kind *k1 = Descriptions__explicit_kind(spec1);
	kind *k2 = Descriptions__explicit_kind(spec2);
	if ((k1) && (k2)) {
		if (Kinds__ne(k1, k2)) {
			if (Kinds__conforms_to(k1, k2)) return 1;
			if (Kinds__conforms_to(k2, k1)) return -1;
		}
	}


}
#line 346 "inform7/values-module/Chapter 2/Descriptions.w"
;
	return 0;
}

#line 350 "inform7/values-module/Chapter 2/Descriptions.w"
int s_literal_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 15 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 0: *XP = Rvalues__from_int(R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 16 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 1: *XP = Rvalues__from_int(-R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 17 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 2: *XP = Rvalues__from_int(R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 18 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 3: *XP = Rvalues__from_int(R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 19 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 4: *XP = Rvalues__from_int(R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 20 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 5: *XP = Rvalues__from_wording(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 21 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 6: *XP = Rvalues__from_wording(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 22 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 7: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 23 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 8: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 24 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 9: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 25 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 10: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 26 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 11: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 27 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 12: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 28 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 13: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 29 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 14: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 55 "inform7/values-module/Chapter 3/Parsing Literals.w"
int response_letter_NTMR(wording W, int *X, void **XP) {

#line 37 "inform7/values-module/Chapter 3/Parsing Literals.w"
	inchar32_t *p = Lexer__word_raw_text(Wordings__first_wn(W));
	if ((p) && (p[0] >= 'A') && (p[0] <= 'Z') && (p[1] == 0)) {
		*X = (int) (p[0]-'A');;
		return TRUE;
	}
	return FALSE;;
}

#line 45 "inform7/values-module/Chapter 3/Parsing Literals.w"
int s_literal_truth_state_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 52 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 0: *XP = Rvalues__from_boolean(FALSE, W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 53 "inform7/values-module/Chapter 3/Parsing Literals.w"
		case 1: *XP = Rvalues__from_boolean(TRUE, W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 66 "inform7/values-module/Chapter 3/Parsing Literals.w"
int hexadecimal_number_NTMR(wording W, int *X, void **XP) {

#line 59 "inform7/values-module/Chapter 3/Parsing Literals.w"
	inchar32_t *p = Lexer__word_raw_text(Wordings__first_wn(W));
	inter_ti base = 16;
	
{
#line 77 "inform7/values-module/Chapter 3/Parsing Literals.w"
	int i = 0;
	inter_ti t = 0;
	while (p[i]) {
		inchar32_t c = p[i], d = 0;
		if ((c >= '0') && (c <= '9')) d = c - '0';
		else if ((c >= 'a') && (c <= 'f')) d = c - 'a' + 10;
		else if ((c >= 'A') && (c <= 'F')) d = c - 'A' + 10;
		else {
			return FALSE;;
		}
		if (d >= base) {
			return FALSE;;
		}
		t = t*base + (inter_ti) d;
		i++;
	}
	*X = (int) t;;
	return TRUE;

}
#line 61 "inform7/values-module/Chapter 3/Parsing Literals.w"
;
}

#line 64 "inform7/values-module/Chapter 3/Parsing Literals.w"
int octal_number_NTMR(wording W, int *X, void **XP) {

#line 65 "inform7/values-module/Chapter 3/Parsing Literals.w"
	inchar32_t *p = Lexer__word_raw_text(Wordings__first_wn(W));
	inter_ti base = 8;
	
{
#line 77 "inform7/values-module/Chapter 3/Parsing Literals.w"
	int i = 0;
	inter_ti t = 0;
	while (p[i]) {
		inchar32_t c = p[i], d = 0;
		if ((c >= '0') && (c <= '9')) d = c - '0';
		else if ((c >= 'a') && (c <= 'f')) d = c - 'a' + 10;
		else if ((c >= 'A') && (c <= 'F')) d = c - 'A' + 10;
		else {
			return FALSE;;
		}
		if (d >= base) {
			return FALSE;;
		}
		t = t*base + (inter_ti) d;
		i++;
	}
	*X = (int) t;;
	return TRUE;

}
#line 67 "inform7/values-module/Chapter 3/Parsing Literals.w"
;
}

#line 70 "inform7/values-module/Chapter 3/Parsing Literals.w"
int binary_number_NTMR(wording W, int *X, void **XP) {

#line 71 "inform7/values-module/Chapter 3/Parsing Literals.w"
	inchar32_t *p = Lexer__word_raw_text(Wordings__first_wn(W));
	inter_ti base = 2;
	
{
#line 77 "inform7/values-module/Chapter 3/Parsing Literals.w"
	int i = 0;
	inter_ti t = 0;
	while (p[i]) {
		inchar32_t c = p[i], d = 0;
		if ((c >= '0') && (c <= '9')) d = c - '0';
		else if ((c >= 'a') && (c <= 'f')) d = c - 'a' + 10;
		else if ((c >= 'A') && (c <= 'F')) d = c - 'A' + 10;
		else {
			return FALSE;;
		}
		if (d >= base) {
			return FALSE;;
		}
		t = t*base + (inter_ti) d;
		i++;
	}
	*X = (int) t;;
	return TRUE;

}
#line 73 "inform7/values-module/Chapter 3/Parsing Literals.w"
;
}

#line 173 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern *LiteralPatterns__lp_new(kind *K, wording W) {
	literal_pattern *lp = CREATE(literal_pattern);
	lp->plural_form_only = FALSE;
	lp->singular_form_only = FALSE;
	lp->kind_specified = K;
	lp->prototype_text = W;
	lp->next_for_this_kind = NULL;
	lp->primary_alternative = FALSE;
	lp->next_alternative_lp = NULL;
	lp->no_lp_elements = 0;
	lp->no_lp_tokens = 0;
	lp->number_signed = FALSE;
	lp->number_base = 10;
	lp->scaling = Kinds__Scalings__new(TRUE, LP_SCALED_AT, 1, 1.0, 0, 0.0);
	lp->equivalent_unit = FALSE;
	lp->benchmark = FALSE;
	lp->where_specified = current_sentence;
	lp->compilation_data = RTLiteralPatterns__new_compilation_data(lp);
	return lp;
}

#line 195 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern_token LiteralPatterns__lpt_new(int t, int nw) {
	literal_pattern_token lpt;
	lpt.new_word_at = nw;
	lpt.lpt_type = t;
	lpt.token_char = 0;
	lpt.token_wn = -1;
	return lpt;
}

#line 205 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern_element *parsing_new_element = NULL;

#line 207 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern_element LiteralPatterns__lpe_new(int i, int r, int sgn) {
	literal_pattern_element lpe;
	if (i == 0) lpe.element_range = -1; else lpe.element_range = r;
	lpe.element_offset = 0;
	lpe.element_multiplier = 1;
	lpe.element_index = i;
	lpe.element_name = EMPTY_WORDING;
	lpe.corresponding_to = K_number;
	lpe.preamble_optional = FALSE;
	lpe.element_optional = FALSE;
	lpe.number_base = 10;
	lpe.print_with_leading_zeros = FALSE;
	lpe.min_digits = 1;
	lpe.max_digits = 1000000;
	lpe.digits_text = NULL;
	lpe.values = NULL;
	return lpe;
}

#line 233 "inform7/values-module/Chapter 3/Literal Patterns.w"
int PM_ZMachineOverflow2_issued = FALSE;

#line 235 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern *LiteralPatterns__list_add(literal_pattern *list_head,
	literal_pattern *new_lp, int using_integer_scaling) {
	if (list_head == NULL) 
{
#line 250 "inform7/values-module/Chapter 3/Literal Patterns.w"
	Kinds__Scalings__determine_M(&(new_lp->scaling), NULL,
		TRUE, new_lp->equivalent_unit, new_lp->primary_alternative);
	list_head = new_lp;

}
#line 237 "inform7/values-module/Chapter 3/Literal Patterns.w"

	else 
{
#line 259 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern *lp;
	scaling_transformation *benchmark_sc = NULL;
	for (lp = list_head; lp; lp = lp->next_for_this_kind)
		if (lp->benchmark)
			benchmark_sc = &(lp->scaling);
	int rescale_factor = Kinds__Scalings__determine_M(&(new_lp->scaling), benchmark_sc,
		FALSE, new_lp->equivalent_unit, new_lp->primary_alternative);
	if (rescale_factor != 1)
		for (lp = list_head; lp; lp = lp->next_for_this_kind)
			if ((lp != new_lp) && (lp->equivalent_unit == FALSE))
				lp->scaling =
					Kinds__Scalings__enlarge(lp->scaling, rescale_factor);
	list_head = LiteralPatterns__lp_list_add_inner(list_head, new_lp);

	if ((TargetVMs__is_16_bit(Task__vm())) && (PM_ZMachineOverflow2_issued == FALSE))
		for (lp = list_head; lp; lp = lp->next_for_this_kind)
			if (Kinds__Scalings__quantum(lp->scaling) > 32767) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ZMachineOverflow2),
					"you've set up literal specifications needing a range of "
					"values too broad to be stored at run-time",
					"at least with the Settings for this project as they currently are. "
					"(Change to Glulx to be allowed to use much larger numbers; "
					"or for really enormous values, use real arithmetic.)");
				PM_ZMachineOverflow2_issued = TRUE;
				break;
			}

}
#line 238 "inform7/values-module/Chapter 3/Literal Patterns.w"
;

	
{
#line 292 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern *lp, *last_resorter = NULL;
	for (lp = list_head; lp; lp = lp->next_for_this_kind) {
		lp->last_resort = FALSE;
		if (lp->equivalent_unit == FALSE) last_resorter = lp;
	}
	if (last_resorter) last_resorter->last_resort = TRUE;

}
#line 240 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 306 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int scalings_exist = FALSE;
	literal_pattern *lp;
	for (lp = list_head; lp; lp = lp->next_for_this_kind)
		if (Kinds__Scalings__involves_scale_change(lp->scaling))
			scalings_exist = TRUE;

	if (scalings_exist)
		for (lp = list_head; lp; lp = lp->next_for_this_kind)
			lp->number_signed = TRUE;

}
#line 241 "inform7/values-module/Chapter 3/Literal Patterns.w"
;

	return list_head;
}

#line 320 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern *LiteralPatterns__lp_list_add_inner(literal_pattern *list_head, literal_pattern *new_lp) {
	literal_pattern *lp, *lp_prev;
	new_lp->next_for_this_kind = NULL;
	if (list_head == NULL) return new_lp;
	lp = list_head; lp_prev = NULL;
	while (lp) {
		if (LiteralPatterns__lp_precedes(new_lp, lp)) {
			new_lp->next_for_this_kind = lp;
			if (lp_prev) lp_prev->next_for_this_kind = new_lp;
			else list_head = new_lp;
			return list_head;
		}
		lp_prev = lp;
		lp = lp->next_for_this_kind;
	}
	lp_prev->next_for_this_kind = new_lp;
	return list_head;
}

#line 344 "inform7/values-module/Chapter 3/Literal Patterns.w"
int LiteralPatterns__lp_precedes(literal_pattern *A, literal_pattern *B) {
	int s = Kinds__Scalings__compare(A->scaling, B->scaling);
	if (s > 0) return TRUE;
	if (s < 0) return FALSE;
	if ((A->primary_alternative) && (B->primary_alternative == FALSE)) return TRUE;
	if ((A->primary_alternative == FALSE) && (B->primary_alternative)) return FALSE;
	if ((A->plural_form_only) && (B->plural_form_only == FALSE)) return TRUE;
	if ((A->plural_form_only == FALSE) && (B->plural_form_only)) return FALSE;
	if ((A->singular_form_only) && (B->singular_form_only == FALSE)) return TRUE;
	if ((A->singular_form_only == FALSE) && (B->singular_form_only)) return FALSE;
	if (A->allocation_id < B->allocation_id) return TRUE;
	return FALSE;
}

#line 361 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern *LiteralPatterns__get_benchmark(kind *K) {
	literal_pattern *lp;
	LITERAL_FORMS_LOOP(lp, K)
		if (lp->benchmark)
			return lp;
	return NULL;
}

#line 375 "inform7/values-module/Chapter 3/Literal Patterns.w"
int LiteralPatterns__scale_factor(kind *K) {
	literal_pattern *benchmark_lp = LiteralPatterns__get_benchmark(K);
	if (benchmark_lp) return Kinds__Scalings__get_integer_multiplier(benchmark_lp->scaling);
	return 1;
}

#line 390 "inform7/values-module/Chapter 3/Literal Patterns.w"
int LiteralPatterns__finite_extent(kind *K) {
	literal_pattern *lp;
	LITERAL_FORMS_LOOP(lp, K) {
		if (lp->no_lp_elements > 0) {
			long long int N = 1;
			for (int i=0; i<lp->no_lp_elements; i++) {
				literal_pattern_element *lpe = &(lp->lp_elements[i]);
				if (lpe->element_range <= 0) N = 0;
				N = N * ((long long int) lpe->element_range);
			}
			if ((N > 0) && (N <= 0x7FFFFFFF)) return (int) N;
		}
	}
	return 0;
}

#line 411 "inform7/values-module/Chapter 3/Literal Patterns.w"
int LiteralPatterns__at_optional_break_point(literal_pattern *lp, int ec, int tc) {
	if ((ec<lp->no_lp_elements) && 
		(lp->lp_elements[ec].element_optional) && 
		((lp->lp_elements[ec].preamble_optional) || 
			(lp->lp_tokens[tc].lpt_type == ELEMENT_LPT))) 
		return TRUE;
	return FALSE;
}

#line 426 "inform7/values-module/Chapter 3/Literal Patterns.w"
int waive_lp_overflows = FALSE;
int last_LP_problem_at = -1;
double latest_constructed_real = 0.0;

#line 430 "inform7/values-module/Chapter 3/Literal Patterns.w"
double LiteralPatterns__get_latest_real(void) {
	return latest_constructed_real;
}

#line 434 "inform7/values-module/Chapter 3/Literal Patterns.w"
kind *LiteralPatterns__match(literal_pattern *lp, wording W, int *found) {
	int matched_number = 0, overflow_16_bit_flag = FALSE, overflow_32_bit_flag = FALSE;
	literal_pattern_element *sign_used_at = NULL, *element_overflow_at = NULL;

	
	if (Wordings__length(W) > Wordings__length(lp->prototype_text)) return NULL;

	
{
#line 459 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int tc, wn = Wordings__first_wn(W), wpos = -1, ec = 0, matched_scaledown = 1, parsed_as_real = FALSE;
	inchar32_t *wd = Lexer__word_text(Wordings__first_wn(W));
	for (tc=0; tc<lp->no_lp_tokens; tc++) {
		if (wn > Wordings__last_wn(W)) {
			if ((wpos == -1) 
				&& (LiteralPatterns__at_optional_break_point(lp, ec, tc))) break;
			return NULL;
		}
		switch (lp->lp_tokens[tc].lpt_type) {
			case WORD_LPT: 
{
#line 500 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (wpos >= 0) return NULL; 
	if (compare_words(wn, lp->lp_tokens[tc].token_wn) == FALSE) return NULL;
	wn++;

}
#line 468 "inform7/values-module/Chapter 3/Literal Patterns.w"
; break;
			case CHARACTER_LPT: 
{
#line 508 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (wpos == -1) { wpos = 0; wd = Lexer__word_text(wn); } 
	if (Characters__tolower(wd[wpos++]) != Characters__tolower(lp->lp_tokens[tc].token_char)) return NULL;
	if (wd[wpos] == 0) { wn++; wpos = -1; } 

}
#line 469 "inform7/values-module/Chapter 3/Literal Patterns.w"
; break;
			case ELEMENT_LPT: 
{
#line 513 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern_element *lpe = &(lp->lp_elements[ec++]); 
	if (wpos == -1) { wpos = 0; wd = Lexer__word_text(wn); } 
	if ((wd[wpos] == '-') && (lpe->number_base == 10)) { sign_used_at = lpe; wpos++; }
	if (Kinds__FloatingPoint__uses_floating_point(lp->kind_specified)) 
{
#line 579 "inform7/values-module/Chapter 3/Literal Patterns.w"
	TEMPORARY_TEXT(real_buffer)
	int point_at = -1, mult_at = -1;
	while ((Characters__isdigit(wd[wpos])) || ((wd[wpos] == '.') && (point_at == -1))) {
		if (wd[wpos] == '.') point_at = Str__len(real_buffer);
		PUT_TO(real_buffer, wd[wpos++]);
	}
	if ((Str__len(real_buffer) == 0) || (point_at == Str__len(real_buffer)-1)) return NULL;
	if (LiteralReals__ismultiplicationsign(wd[wpos])) {
		mult_at = wpos;
		PUT_TO(real_buffer, wd[wpos++]);
		if (wd[wpos] == '1') PUT_TO(real_buffer, wd[wpos++]); else return NULL;
		if (wd[wpos] == '0') PUT_TO(real_buffer, wd[wpos++]); else return NULL;
		if (wd[wpos] == '^') PUT_TO(real_buffer, wd[wpos++]); else return NULL;
		if (wd[wpos] == '+') PUT_TO(real_buffer, wd[wpos++]);
		else if (wd[wpos] == '-') PUT_TO(real_buffer, wd[wpos++]);
		while (Characters__isdigit(wd[wpos])) {
			PUT_TO(real_buffer, wd[wpos++]);
		}
	}
	wording W = Feeds__feed_text(real_buffer);
	DISCARD_TEXT(real_buffer)
	if ((point_at == -1) && (mult_at == -1)) {
		if (Preform__parse_nt_against_word_range(cardinal_number_NTM, Wordings__first_word(W), NULL, NULL) == FALSE) return NULL;
		matched_number = most_recent_result;
		int signbit = 0;
		if (matched_number < 0) { signbit = 1; matched_number = -matched_number; }
		matched_number = LiteralReals__construct_float(signbit, matched_number, 0, 0);
	} else {
		if (Preform__parse_nt_against_word_range(literal_real_in_digits_NTM, Wordings__first_word(W), NULL, NULL) == FALSE) return NULL;
		matched_number = most_recent_result;
	}

	latest_constructed_real =
		Kinds__Scalings__real_quanta_to_value(lp->scaling, latest_constructed_real);

	int signbit = FALSE;
	if (latest_constructed_real < 0) {
		latest_constructed_real = -latest_constructed_real;
		signbit = TRUE;
	}
	matched_number = LiteralReals__construct_float(signbit, latest_constructed_real, 0, 0);
	parsed_as_real = TRUE;

}
#line 516 "inform7/values-module/Chapter 3/Literal Patterns.w"

	else 
{
#line 537 "inform7/values-module/Chapter 3/Literal Patterns.w"
	long long int tot = 0, max_32_bit, max_16_bit;
	int digits_found = 0, point_at = -1, len = 0;
	max_16_bit = 32767LL; if (sign_used_at) max_16_bit = 32768LL;
	max_32_bit = 2147483647LL; if (sign_used_at) max_32_bit = 2147483648LL;
	while ((digits_found < lpe->max_digits) &&
			((LiteralPatterns__digit_value(wd + wpos, lpe->number_base,
				lpe->digits_text, lpe->values, NULL) >= 0) ||
				((wd[wpos] == '.') &&
				(Kinds__Scalings__get_integer_multiplier(lp->scaling) > 1) &&
				(point_at == -1)))) {
		if (wd[wpos] == '.') { point_at = digits_found; wpos++; continue; }
		tot = lpe->number_base*tot + LiteralPatterns__digit_value(wd + wpos,
			lpe->number_base, lpe->digits_text, lpe->values, &len);
		wpos += len;
		if (tot > max_16_bit) overflow_16_bit_flag = TRUE;
		if (tot > max_32_bit) overflow_32_bit_flag = TRUE;
		digits_found++;
	}
	if ((point_at == 0) || (point_at == digits_found)) return NULL;
	if (digits_found == 0) return NULL;
	if (digits_found < lpe->min_digits) return NULL;
	while ((point_at > 0) && (point_at < digits_found)) {
		matched_scaledown *= lpe->number_base; point_at++;
	}
	if (lpe->element_range != -1) { 
		if ((tot < lpe->element_offset) || (tot >= lpe->element_offset + lpe->element_range)) {
			LOG("Overflow value is %d\n", tot);
			element_overflow_at = lpe;
		}
	}
	tot = (lpe->element_multiplier)*(tot - lpe->element_offset);
	if (tot > max_16_bit) overflow_16_bit_flag = TRUE;
	if (tot > max_32_bit) overflow_32_bit_flag = TRUE;
	tot = matched_number + tot;
	if (tot > max_16_bit) overflow_16_bit_flag = TRUE;
	if (tot > max_32_bit) overflow_32_bit_flag = TRUE;
	matched_number = (int) tot;

}
#line 517 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	if (wd[wpos] == 0) { wn++; wpos = -1; } 

}
#line 470 "inform7/values-module/Chapter 3/Literal Patterns.w"
; break;
			default: internal_error("unknown literal pattern token type");
		}
	}
	if (wpos >= 0) return NULL; 
	if (wn <= Wordings__last_wn(W)) return NULL; 

	if (parsed_as_real == FALSE) {
		int loses_accuracy = FALSE;
		scaling_transformation sc =
			Kinds__Scalings__contract(lp->scaling, matched_scaledown, &loses_accuracy);
		matched_number = Kinds__Scalings__quanta_to_value(sc, matched_number);
		if (loses_accuracy) 
{
#line 704 "inform7/values-module/Chapter 3/Literal Patterns.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	Problems__quote_wording(3, lp->prototype_text);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LPTooLittleAccuracy));
	Problems__issue_problem_segment(
		"In the sentence %1, you use the notation '%2' to write a constant value. "
		"But to store that, I would need greater accuracy than this kind of "
		"value has - see the Kinds page of the Index for the range it has.");
	Problems__issue_problem_end();
	return NULL;

}
#line 482 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		long long int max_16_bit = 32767LL, max_32_bit = 2147483647LL, min_32_bit = -2147483648LL;
		if (matched_number > max_16_bit) overflow_16_bit_flag = TRUE;
		if (matched_number > max_32_bit) overflow_32_bit_flag = TRUE;
		if ((sign_used_at) && (overflow_32_bit_flag == FALSE)) {
			if (matched_number == min_32_bit) overflow_32_bit_flag = TRUE;
			else matched_number = -matched_number;
		}
	} else {
		#pragma clang diagnostic push
		#pragma clang diagnostic ignored "-Wsign-conversion"
		if (sign_used_at) matched_number = matched_number | 0x80000000;
		#pragma clang diagnostic pop
	}

}
#line 441 "inform7/values-module/Chapter 3/Literal Patterns.w"
;

	if (sign_used_at) 
{
#line 630 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (Kinds__FloatingPoint__uses_floating_point(lp->kind_specified) == FALSE) {
		if (sign_used_at->element_index != 0) {
			ISSUING_LP_PROBLEM;
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NegationInternal),
				"a negative number can't be used in the middle of a constant",
				"and the minus sign makes it look as if that's what you are "
				"trying here.");
			return NULL;
		}
		if (lp->number_signed == FALSE) {
			ISSUING_LP_PROBLEM;
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NegationForbidden),
				"the minus sign is not allowed here",
				"since this is a kind of value which only allows positive "
				"values to be written.");
			return NULL;
		}
	}

}
#line 443 "inform7/values-module/Chapter 3/Literal Patterns.w"
;

	if (waive_lp_overflows == FALSE) {
		if (element_overflow_at) 
{
#line 675 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int min_val = element_overflow_at->element_offset;
	int max_val = element_overflow_at->element_offset + element_overflow_at->element_range - 1;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	Problems__quote_wording(3, lp->prototype_text);
	Problems__quote_number(4, &min_val);
	Problems__quote_number(5, &max_val);
	switch (element_overflow_at->element_index) {
		case 0: Problems__quote_text(6, "first"); break;
		case 1: Problems__quote_text(6, "second"); break;
		case 2: Problems__quote_text(6, "third"); break;
		case 3: Problems__quote_text(6, "fourth"); break;
		case 4: Problems__quote_text(6, "fifth"); break;
		case 5: Problems__quote_text(6, "sixth"); break;
		case 6: Problems__quote_text(6, "seventh"); break;
		case 7: Problems__quote_text(6, "eighth"); break;
		case 8: Problems__quote_text(6, "ninth"); break;
		case 9: Problems__quote_text(6, "tenth"); break;
		default: Problems__quote_text(6, "eventual"); break;
	}
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ElementOverflow));
	Problems__issue_problem_segment(
		"In the sentence %1, you use the notation '%2' to write a constant value. "
		"But the notation was specified as '%3', which means that the %6 numerical "
		"part should range between %4 and %5.");
	Problems__issue_problem_end();
	return NULL;

}
#line 446 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		
{
#line 652 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (overflow_32_bit_flag) {
		ISSUING_LP_PROBLEM;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_EvenOverflow-G),
			"you use a literal specification to make a value which is too large",
			"even for a story file compiled with the Glulx setting. (You can "
			"see the size limits for each way of writing a value on the Kinds "
			"page of the Index.)");
		return NULL;
	}
	if ((overflow_16_bit_flag) && (TargetVMs__is_16_bit(Task__vm()))) {
		ISSUING_LP_PROBLEM;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ZMachineOverflow),
			"you use a literal specification to make a value which is too large",
			"at least with the Settings for this project as they currently are. "
			"(Change to Glulx to be allowed to use much larger numbers; "
			"meanwhile, you can see the size limits for each way of writing a "
			"value on the Kinds page of the Index.)");
		return NULL;
	}

}
#line 447 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	}

	*found = matched_number;
	return lp->kind_specified;
}

#line 718 "inform7/values-module/Chapter 3/Literal Patterns.w"
int LiteralPatterns__simple_digit_value(inchar32_t *p, int base) {
	return LiteralPatterns__digit_value(p, base, NULL, NULL, NULL);
}
int LiteralPatterns__digit_value(inchar32_t *p, int base, text_stream *digits,
	literal_pattern_element_value_set *set, int *len) {
	if (set) {
		for (int i=0; i<LiteralPatterns__element_value_count(set); i++) {
			text_stream *match = LiteralPatterns__element_value_text(set, i);
			int fail = FALSE;
			for (int j=0; j<Str__len(match); j++)
				if (Characters__tolower(Str__get_at(match, j)) != Characters__tolower(p[j])) {
					fail = TRUE;
					break;
				}
			if (fail == FALSE) {
				if (len) *len = Str__len(match);
				return LiteralPatterns__element_value_equivalent(set, i) + 1;
			}
		}
		return -1;
	} else if (Str__len(digits) == 0) {
		inchar32_t c = p[0];
		int r = -1;
		int d = ((int) c - (int) '0');
		if ((d >= 0) && (d < 10)) r = d;
		else {
			d = ((int) c - (int) 'a');
			if ((d >= 0) && (d < 26)) r = d + 10;
			else {
				d = ((int) c - (int) 'A');
				if ((d >= 0) && (d < 26)) r = d + 10; else return -1;
			}
		}
		if ((r >= 0) && (r < base))  {
			if (len) *len = 1;
			return r;
		}
		return -1;
	} else {
		inchar32_t c = p[0];
		if (c)
			for (int i=0; i<base; i++)
				if (Str__get_at(digits, i) == c) {
					if (len) *len = 1;
					return i;
				}
		return -1;
	}
}

#line 771 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__index_all(OUTPUT_STREAM, kind *K) {
	literal_pattern *lp, *benchmark_lp = LiteralPatterns__get_benchmark(K);
	int B = 1, scalings_exist = FALSE;
	if (benchmark_lp) B = Kinds__Scalings__get_integer_multiplier(benchmark_lp->scaling);

	LITERAL_FORMS_LOOP(lp, K)
		if (Kinds__Scalings__involves_scale_change(lp->scaling))
			scalings_exist = TRUE;

	
{
#line 791 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int f = FALSE;
	LITERAL_FORMS_LOOP(lp, K)
		if ((lp->primary_alternative) && (lp->equivalent_unit == FALSE)) {
			if (f) HTML_TAG("br")
			else WRITE("<i>Written as:</i>");
			HTML_TAG("br");
			if ((scalings_exist) && (benchmark_lp)) {
				LiteralPatterns__index_lp_possibilities(OUT, lp, benchmark_lp);
			} else {
				WRITE("%+W", lp->prototype_text);
			}
			f = TRUE;
		}

}
#line 780 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 806 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int f = FALSE;
	LITERAL_FORMS_LOOP(lp, K)
		if ((lp->primary_alternative) && (lp->equivalent_unit)) {
			HTML_TAG("br");
			if (f == FALSE) {
				WRITE("<i>With these equivalent units:</i>");
				HTML_TAG("br");
			}
			LiteralPatterns__index_lp_possibilities(OUT, lp, benchmark_lp);
			f = TRUE;
		}

}
#line 781 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 819 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int f = FALSE;
	literal_pattern_name *lpn;
	LOOP_OVER(lpn, literal_pattern_name)
		if (Wordings__nonempty(lpn->notation_name)) {
			LITERAL_FORMS_LOOP(lp, K) {
				literal_pattern_name *lpn2;
				for (lpn2 = lpn; lpn2; lpn2 = lpn2->next)
					if (lp == lpn2->can_use_this_lp) {
						if (f) WRITE("; ");
						else {
							HTML_TAG("br");
							WRITE("\n<i>Can be printed back:</i>\n");
							HTML_TAG("br");
							WRITE("\n&nbsp;&nbsp;&nbsp;&nbsp;");
						}
						f = TRUE;
						WRITE("%+W", lpn->notation_name);
						goto NextLPN;
					}
			}
			NextLPN: ;
		}

}
#line 782 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
}

#line 846 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__index_lp_possibilities(OUTPUT_STREAM, literal_pattern *lp, literal_pattern *benchmark_lp) {
	WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	LiteralPatterns__index_lp_possibility(OUT, lp, benchmark_lp);
	if (lp->equivalent_unit) {
		WRITE(" <i>where</i> ");
		LiteralPatterns__lp_index_quantum_value(OUT, lp, lp->scaling);
		WRITE(" = ");
		LiteralPatterns__lp_index_quantum_value(OUT, benchmark_lp, lp->scaling);
	} else {
		if (Kinds__Scalings__compare(lp->scaling, benchmark_lp->scaling) < 0) {
			WRITE(" <i>where</i> ");
			LiteralPatterns__lp_index_quantum_value(OUT, lp, benchmark_lp->scaling);
			WRITE(" = ");
			LiteralPatterns__lp_index_quantum_value(OUT, benchmark_lp, benchmark_lp->scaling);
		}
		if (Kinds__Scalings__compare(lp->scaling, benchmark_lp->scaling) > 0) {
			WRITE(" <i>where</i> ");
			LiteralPatterns__lp_index_quantum_value(OUT, lp, lp->scaling);
			WRITE(" = ");
			LiteralPatterns__lp_index_quantum_value(OUT, benchmark_lp, lp->scaling);
		}
	}
}

#line 874 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__index_lp_possibility(OUTPUT_STREAM, literal_pattern *lp, literal_pattern *benchmark_lp) {
	if (lp == benchmark_lp) WRITE("<b>");
	if (lp->plural_form_only)
		LiteralPatterns__lp_index_quantum_value(OUT, lp, Kinds__Scalings__enlarge(lp->scaling, 2));
	else
		LiteralPatterns__lp_index_quantum_value(OUT, lp, lp->scaling);
	if (lp == benchmark_lp) WRITE("</b>");
	if (lp->next_alternative_lp) {
		WRITE(" <i>or</i> ");
		LiteralPatterns__index_lp_possibility(OUT, lp->next_alternative_lp, benchmark_lp);
	}
}

#line 893 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__index_value(OUTPUT_STREAM, literal_pattern *lp_list, int v) {
	literal_pattern *lp;
	literal_pattern *lp_possibility = NULL;
	int k = 0;
	for (lp = lp_list; lp; lp = lp->next_for_this_kind) {
		if (v == 0) {
			if (lp->benchmark) {
				LiteralPatterns__lp_index_value_specific(OUT, lp, v); return;
			}
		} else {
			if ((lp->primary_alternative) && (lp->equivalent_unit == FALSE)) {
				if ((lp_possibility == NULL) || (Kinds__Scalings__quantum(lp->scaling) != k)) {
					lp_possibility = lp;
					k = Kinds__Scalings__quantum(lp->scaling);
				}
				if (v >= Kinds__Scalings__quantum(lp->scaling)) {
					LiteralPatterns__lp_index_value_specific(OUT, lp, v); return;
				}
			}
		}
	}
	if (lp_possibility) LiteralPatterns__lp_index_value_specific(OUT, lp_possibility, v);
	else LiteralPatterns__lp_index_value_specific(OUT, lp_list, v);
}

#line 924 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__index_benchmark_value(OUTPUT_STREAM, kind *K) {
	literal_pattern *lp;
	LITERAL_FORMS_LOOP(lp, K)
		if (lp->benchmark) {
			LiteralPatterns__lp_index_quantum_value(OUT, lp, lp->scaling);
			return;
		}
	WRITE("1");
}

#line 938 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__lp_index_quantum_value(OUTPUT_STREAM, literal_pattern *lp, scaling_transformation sc) {
	int v = 0;
	double real_v = 0.0;
	if (Kinds__FloatingPoint__uses_floating_point(lp->kind_specified))
		real_v = Kinds__Scalings__real_quantum(sc);
	else
		v = Kinds__Scalings__quantum(sc);
	LiteralPatterns__lp_index_value_specific_inner(OUT, lp, v, real_v);
}

#line 948 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__lp_index_value_specific(OUTPUT_STREAM, literal_pattern *lp, double alt_value) {
	int v = (int) alt_value;
	double real_v = alt_value;
	LiteralPatterns__lp_index_value_specific_inner(OUT, lp, v, real_v);
}

#line 954 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__lp_index_value_specific_inner(OUTPUT_STREAM, literal_pattern *lp, int v, double real_v) {
	if (lp == NULL) { WRITE("--"); return; }
	int tc, ec;
	for (tc=0, ec=0; tc<lp->no_lp_tokens; tc++) {
		if ((tc>0) && (lp->lp_tokens[tc].new_word_at)) WRITE(" ");
		switch (lp->lp_tokens[tc].lpt_type) {
			case WORD_LPT: 
{
#line 972 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc > 0) WRITE(" ");
	WRITE("%<N", lp->lp_tokens[tc].token_wn);

}
#line 960 "inform7/values-module/Chapter 3/Literal Patterns.w"
; break;
			case CHARACTER_LPT: 
{
#line 976 "inform7/values-module/Chapter 3/Literal Patterns.w"
	HTML__put(OUT, lp->lp_tokens[tc].token_char);

}
#line 961 "inform7/values-module/Chapter 3/Literal Patterns.w"
; break;
			case ELEMENT_LPT: 
{
#line 979 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (Kinds__FloatingPoint__uses_floating_point(lp->kind_specified)) {
		WRITE("%g", Kinds__Scalings__real_value_to_quanta(real_v, lp->scaling));
	} else {
		int remainder;
		Kinds__Scalings__value_to_quanta(v, lp->scaling, &v, &remainder);
		literal_pattern_element *lpe = &(lp->lp_elements[ec]);
		int m = lpe->element_range;
		if (m == 0)
			LiteralPatterns__write_val(OUT, 0,
				lpe->element_offset, lpe->number_base, lpe->print_with_leading_zeros);
		else
			LiteralPatterns__write_val(OUT, m,
				(v/(lpe->element_multiplier)) % m + lpe->element_offset,
				lpe->number_base, lpe->print_with_leading_zeros);
		if (ec == 0) 
{
#line 998 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int ranger = 1, M = Kinds__Scalings__get_integer_multiplier(lp->scaling);
	while (M > ranger) ranger = ranger*10;
	remainder = remainder*(ranger/M);
	while ((remainder > 0) && ((remainder % 10) == 0)) {
		ranger = ranger/10; remainder = remainder/10;
	}
	if (remainder > 0) {
		WRITE(".");
		LiteralPatterns__write_val(OUT, ranger, remainder, lp->number_base, TRUE);
	}

}
#line 993 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	}
	ec++;

}
#line 962 "inform7/values-module/Chapter 3/Literal Patterns.w"
; break;
			default: internal_error("unknown literal pattern token type");
		}
	}
}

#line 1012 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__write_val(OUTPUT_STREAM, int range, int val, int base, int lz) {
	if (val < 0) internal_error("negative val");
	if (base < 2) internal_error("impossible number base");
	int d = 1; int vc = 0;
	if (val == 0) vc = 1;
	while (d < val) vc++, d *= base;
	if ((lz) && (range >= 0)) {
		int d = 1, c = 0;
		while (d < range) c++, d *= base;
		for (int i=vc; i<c; i++) WRITE("0");
	}
	for (int i=vc; i>=1; i--) {
		int d = 1; for (int j=1; j<i; j++) d = d*base;
		int dval = (val/d)%base;
		if (dval < 10) WRITE("%d", dval);
		else WRITE("%c", 'A' + dval - 10);
	}
}

#line 1037 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern *LiteralPatterns__new_literal_specification_inner(lp_specification *lps,
	parse_node *p, parse_node *q, literal_pattern *owner) {
	int offset = 0, integer_scaling = TRUE;
	kind *K = lps->kind_specified;

	literal_pattern *lp = NULL; 

	if (Kinds__FloatingPoint__uses_floating_point(K)) integer_scaling = FALSE;
	if ((lps->uses_real_arithmetic) && (integer_scaling))
		
{
#line 1136 "inform7/values-module/Chapter 3/Literal Patterns.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind(2, K);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LPNeedsReal));
	Problems__issue_problem_segment(
		"In the sentence %1, it looks as if you intend to give a real "
		"number as a scale factor for values of %2. However, as you've "
		"defined it here, %2 uses only whole numbers, so this wouldn't "
		"work. %PYou can probably fix this by making the example "
		"amount a real number too - say, writing '1.0 rel specifies...' "
		"instead of '1 rel specifies...'.");
	Problems__issue_problem_end();
	return owner;

}
#line 1046 "inform7/values-module/Chapter 3/Literal Patterns.w"
;

	
{
#line 1118 "inform7/values-module/Chapter 3/Literal Patterns.w"
	waive_lp_overflows = TRUE;
	kind *K = NULL; if (Preform__parse_nt_against_word_range(s_literal_NTM, lps->notation_wording, NULL, NULL)) K = Rvalues__to_kind(most_recent_result_p);
	waive_lp_overflows = FALSE;
	if (K) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_kind(2, K);
		Problems__quote_wording(3, lps->notation_wording);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_DuplicateUnitSpec));
		Problems__issue_problem_segment(
			"In the sentence %1, it looks as if you intend to give a new meaning "
			"to expressions like '%3', but this is already something I "
			"recognise - specifying %2 - so a more distinctive specification "
			"must be chosen.");
		Problems__issue_problem_end();
		return owner;
	}

}
#line 1048 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 1150 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (Kinds__Behaviour__is_built_in(K)) {
		if (Kinds__Behaviour__get_index_priority(K) == 0)
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPBuiltInKOVHidden),
				"you can only specify ways to write new kinds of value",
				"as created with sentences like 'A weight is a kind of value.', "
				"and not the built-in ones like 'number' or 'time'. (This one is "
				"a kind used behind the scenes by Inform, so it's reserved "
				"for Inform's own use, and you can't do much else with it.)");
		else
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPBuiltInKOV),
				"you can only specify ways to write new kinds of value",
				"as created with sentences like 'A weight is a kind of value.', "
				"and not the built-in ones like 'number' or 'time'.");
		return owner;
	}
	if (Kinds__Behaviour__convert_to_unit(K) == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPEnumeration),
			"this is a kind of value which already has named values",
			"so it can't have a basically numerical form as well.");
		return owner;
	}

}
#line 1049 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 1080 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (lps->equivalent_value) {
		if (Rvalues__is_CONSTANT_of_kind(lps->equivalent_value, K)) {
			lps->scaled_dir = LP_SCALED_UP; lps->scale_factor = Rvalues__to_encoded_notation(lps->equivalent_value);
		} else {
			StandardProblems__sentence_problem_with_note(Task__syntax_tree(), _p_(PM_BadLPEquivalent),
				"the equivalent value needs to be a constant of the same kind "
				"of value as you are specifying",
				"and this seems not to be.",
				"Note that you can only use notations specified in sentences "
				"before the current one.");
		}
	}
	if (lps->offset_value) {
		if (Rvalues__is_CONSTANT_of_kind(lps->offset_value, K)) {
			offset = Rvalues__to_encoded_notation(lps->offset_value);
		} else {
			StandardProblems__sentence_problem_with_note(Task__syntax_tree(), _p_(PM_BadLPOffset),
				"the offset value needs to be a constant of the same kind "
				"of value as you are specifying",
				"and this seems not to be.",
				"Note that you can only use notations specified in sentences "
				"before the current one.");
		}
	}

}
#line 1050 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 1175 "inform7/values-module/Chapter 3/Literal Patterns.w"
	lp = LiteralPatterns__lp_new(K, lps->notation_wording);
	if (lps->equivalent_value) lps->scale_factor_as_double = lps->equivalent_value_as_double;
	if (lps->scale_factor <= 0) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPNonpositiveScaling),
			"you can only scale by a positive multiple",
			"so something like 'scaled up by -1' is not allowed.");
		lps->scale_factor = 1;
	}
	lp->scaling = Kinds__Scalings__new(integer_scaling, lps->scaled_dir,
		lps->scale_factor, lps->scale_factor_as_double, offset, lps->offset_value_as_double);
	lp->number_base = lps->number_base;
	if (owner == NULL) lp->primary_alternative = TRUE;
	if (lps->equivalent_value) lp->equivalent_unit = TRUE;
	if (lps->notation_options & SINGULAR_LPN) lp->singular_form_only = TRUE;
	if (lps->notation_options & PLURAL_LPN) lp->plural_form_only = TRUE;
	for (literal_pattern_name *lpn = lps->notation_groups; lpn; lpn = lpn->next_with_rp)
		lpn->can_use_this_lp = lp;

}
#line 1051 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 1197 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int tc = 0, ec = 0, angle_escaped_parts_exist = FALSE;
	wording NW = lps->notation_wording;
	
{
#line 1232 "inform7/values-module/Chapter 3/Literal Patterns.w"
	lpe_notation_pos from = { Wordings__first_wn(NW), 0 };
	for (int i=0; i<Wordings__length(NW); i++) {
		int quoted = FALSE;
		inchar32_t *text = Lexer__word_raw_text(Wordings__first_wn(NW)+i);
		for (int j=0; text[j]; j++)
			if (text[j] == '\"') {
				quoted = quoted?FALSE:TRUE;
			} else if ((quoted == FALSE) && (text[j] == '<')) {
				if (j == 0) {
					if (i > 0) {
						lpe_notation_pos to = { Wordings__first_wn(NW)+i-1,
							Wide__len(Lexer__word_raw_text(Wordings__first_wn(NW)+i-1)) - 1 };
						
{
#line 1320 "inform7/values-module/Chapter 3/Literal Patterns.w"
	
	
	if ((from.wn < to.wn) || ((from.wn == to.wn) && (from.char_pos <= to.char_pos))) {
		wording NW = Wordings__new(from.wn, to.wn);
		for (int i=0; i<Wordings__length(NW); i++) {
			inchar32_t *text_of_word = Lexer__word_raw_text(Wordings__first_wn(NW)+i);
			int start_from = 0, finish_at = Wide__len(text_of_word)-1;
			if (i == 0) start_from = from.char_pos;
			if (i == Wordings__length(NW)-1) finish_at = to.char_pos;
			int digit_found = FALSE;
			for (int j=start_from; j<=finish_at; j++)
				if (LiteralPatterns__simple_digit_value(text_of_word + j, lp->number_base) >= 0)
					digit_found = TRUE;
			if ((digit_found) || (start_from != 0) || (finish_at != Wide__len(text_of_word)-1))
				
{
#line 1348 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int sgn = 1, next_token_begins_word = TRUE, base = lp->number_base;
	if (start_from > 0) next_token_begins_word = FALSE;
	for (int j=start_from; j<=finish_at; j++) {
		int tot = 0, digit_found = FALSE, point_found = FALSE;
		if ((text_of_word[j] == '-') &&
			(LiteralPatterns__simple_digit_value(text_of_word+j+1, base) >= 0) &&
			(ec == 0)) {
			sgn = -1; continue;
		}
		while (LiteralPatterns__simple_digit_value(text_of_word+(j++), base) >= 0) {
			digit_found = TRUE;
			if (tot > 999999999) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPElementTooLarge),
					"that specification contains numbers that are too large",
					"and would construct values which could not sensibly "
					"be stored at run-time.");
				return owner;
			}
			tot = base*tot + LiteralPatterns__simple_digit_value(text_of_word+j-1, base);
		}
		j--;
		if ((text_of_word[j] == '.') && (text_of_word[j+1] == '0') && (ec == 0)) {
			j += 2; point_found = TRUE;
		}
		if (digit_found) {
			
{
#line 1391 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern_element new_element = LiteralPatterns__lpe_new(ec, tot+1, sgn);
	if ((next_token_begins_word == FALSE) && (ec > 0))
		new_element.print_with_leading_zeros = TRUE;
	if (ec >= MAX_ELEMENTS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooManyElements),
			"that specification contains too many numerical elements",
			"and is too complicated for Inform to handle.");
		return owner;
	}
	lp->lp_elements[ec++] = new_element;

}
#line 1373 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			lp->lp_elements[ec-1].is_real = point_found;
			if (point_found) integer_scaling = FALSE;
			if (sgn == -1) lp->number_signed = TRUE;
			literal_pattern_token new_token =
				LiteralPatterns__lpt_new(ELEMENT_LPT, next_token_begins_word);
			
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1379 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			j--;
		} else {
			literal_pattern_token new_token =
				LiteralPatterns__lpt_new(CHARACTER_LPT, next_token_begins_word);
			new_token.token_char = text_of_word[j];
			
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1385 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		}
		sgn = 1; next_token_begins_word = FALSE;
	}

}
#line 1334 "inform7/values-module/Chapter 3/Literal Patterns.w"

			else {
				literal_pattern_token new_token = LiteralPatterns__lpt_new(WORD_LPT, TRUE);
				new_token.token_wn = Wordings__first_wn(NW)+i;
				
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1338 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			}
		}
	}

}
#line 1244 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
					}
				} else {
					lpe_notation_pos to = { Wordings__first_wn(NW)+i, j-1 };
					
{
#line 1320 "inform7/values-module/Chapter 3/Literal Patterns.w"
	
	
	if ((from.wn < to.wn) || ((from.wn == to.wn) && (from.char_pos <= to.char_pos))) {
		wording NW = Wordings__new(from.wn, to.wn);
		for (int i=0; i<Wordings__length(NW); i++) {
			inchar32_t *text_of_word = Lexer__word_raw_text(Wordings__first_wn(NW)+i);
			int start_from = 0, finish_at = Wide__len(text_of_word)-1;
			if (i == 0) start_from = from.char_pos;
			if (i == Wordings__length(NW)-1) finish_at = to.char_pos;
			int digit_found = FALSE;
			for (int j=start_from; j<=finish_at; j++)
				if (LiteralPatterns__simple_digit_value(text_of_word + j, lp->number_base) >= 0)
					digit_found = TRUE;
			if ((digit_found) || (start_from != 0) || (finish_at != Wide__len(text_of_word)-1))
				
{
#line 1348 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int sgn = 1, next_token_begins_word = TRUE, base = lp->number_base;
	if (start_from > 0) next_token_begins_word = FALSE;
	for (int j=start_from; j<=finish_at; j++) {
		int tot = 0, digit_found = FALSE, point_found = FALSE;
		if ((text_of_word[j] == '-') &&
			(LiteralPatterns__simple_digit_value(text_of_word+j+1, base) >= 0) &&
			(ec == 0)) {
			sgn = -1; continue;
		}
		while (LiteralPatterns__simple_digit_value(text_of_word+(j++), base) >= 0) {
			digit_found = TRUE;
			if (tot > 999999999) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPElementTooLarge),
					"that specification contains numbers that are too large",
					"and would construct values which could not sensibly "
					"be stored at run-time.");
				return owner;
			}
			tot = base*tot + LiteralPatterns__simple_digit_value(text_of_word+j-1, base);
		}
		j--;
		if ((text_of_word[j] == '.') && (text_of_word[j+1] == '0') && (ec == 0)) {
			j += 2; point_found = TRUE;
		}
		if (digit_found) {
			
{
#line 1391 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern_element new_element = LiteralPatterns__lpe_new(ec, tot+1, sgn);
	if ((next_token_begins_word == FALSE) && (ec > 0))
		new_element.print_with_leading_zeros = TRUE;
	if (ec >= MAX_ELEMENTS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooManyElements),
			"that specification contains too many numerical elements",
			"and is too complicated for Inform to handle.");
		return owner;
	}
	lp->lp_elements[ec++] = new_element;

}
#line 1373 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			lp->lp_elements[ec-1].is_real = point_found;
			if (point_found) integer_scaling = FALSE;
			if (sgn == -1) lp->number_signed = TRUE;
			literal_pattern_token new_token =
				LiteralPatterns__lpt_new(ELEMENT_LPT, next_token_begins_word);
			
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1379 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			j--;
		} else {
			literal_pattern_token new_token =
				LiteralPatterns__lpt_new(CHARACTER_LPT, next_token_begins_word);
			new_token.token_char = text_of_word[j];
			
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1385 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		}
		sgn = 1; next_token_begins_word = FALSE;
	}

}
#line 1334 "inform7/values-module/Chapter 3/Literal Patterns.w"

			else {
				literal_pattern_token new_token = LiteralPatterns__lpt_new(WORD_LPT, TRUE);
				new_token.token_wn = Wordings__first_wn(NW)+i;
				
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1338 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			}
		}
	}

}
#line 1248 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
				}
				TEMPORARY_TEXT(angles)
				int next_token_begins_word = TRUE;
				if (j > 0) next_token_begins_word = FALSE;
				int k = j+1, found = FALSE, found_open = FALSE;
				for (; ((found == FALSE) && (i<Wordings__length(NW))); i++, k=0) {
					text = Lexer__word_raw_text(Wordings__first_wn(NW)+i);
					for (; text[k]; k++) {
						if (text[k] == '\"') quoted = quoted?FALSE:TRUE;
						if ((quoted == FALSE) && (text[k] == '>')) {
							found = TRUE; k++;
							break;
						} else {
							if ((quoted == FALSE) && (text[k] == '<')) found_open = TRUE;
							PUT_TO(angles, text[k]);
						}
					}
					if (found) break;
					quoted = FALSE;
					if (i < Wordings__length(NW)) PUT_TO(angles, ' ');
				}
				if ((found == FALSE) || (found_open))
					StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
						"'<' without '>' in a literal specification",
						"which must mean that the angle brackets do not match.");
				from.wn = Wordings__first_wn(NW)+i;
				from.char_pos = k;
				
{
#line 1289 "inform7/values-module/Chapter 3/Literal Patterns.w"
	
	Str__trim_white_space(angles);
	wording AW = Feeds__feed_text(angles);
	if (Preform__parse_nt_against_word_range(quoted_text_NTM, AW, NULL, NULL)) {
		inchar32_t *literal_text = Lexer__word_raw_text(Wordings__first_wn(AW));
		for (int x=1; x < Wide__len(literal_text) - 1; x++) {
			literal_pattern_token new_token =
				LiteralPatterns__lpt_new(CHARACTER_LPT, next_token_begins_word);
			new_token.token_char = literal_text[x];
			
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1298 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			next_token_begins_word = FALSE;
		}
	} else {
		int tot = 1, sgn = 1;
		
{
#line 1391 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern_element new_element = LiteralPatterns__lpe_new(ec, tot+1, sgn);
	if ((next_token_begins_word == FALSE) && (ec > 0))
		new_element.print_with_leading_zeros = TRUE;
	if (ec >= MAX_ELEMENTS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooManyElements),
			"that specification contains too many numerical elements",
			"and is too complicated for Inform to handle.");
		return owner;
	}
	lp->lp_elements[ec++] = new_element;

}
#line 1303 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		parsing_new_element = &(lp->lp_elements[ec-1]);
		parsing_new_element->element_name = AW;
		literal_pattern_token new_token =
			LiteralPatterns__lpt_new(ELEMENT_LPT, next_token_begins_word);
		
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1308 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		next_token_begins_word = FALSE;
		angle_escaped_parts_exist = TRUE;
	}

}
#line 1276 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
				DISCARD_TEXT(angles)
				j = k - 1;
			}
	}
	lpe_notation_pos to = { Wordings__last_wn(NW),
		Wide__len(Lexer__word_raw_text(Wordings__last_wn(NW))) - 1 };
	
{
#line 1320 "inform7/values-module/Chapter 3/Literal Patterns.w"
	
	
	if ((from.wn < to.wn) || ((from.wn == to.wn) && (from.char_pos <= to.char_pos))) {
		wording NW = Wordings__new(from.wn, to.wn);
		for (int i=0; i<Wordings__length(NW); i++) {
			inchar32_t *text_of_word = Lexer__word_raw_text(Wordings__first_wn(NW)+i);
			int start_from = 0, finish_at = Wide__len(text_of_word)-1;
			if (i == 0) start_from = from.char_pos;
			if (i == Wordings__length(NW)-1) finish_at = to.char_pos;
			int digit_found = FALSE;
			for (int j=start_from; j<=finish_at; j++)
				if (LiteralPatterns__simple_digit_value(text_of_word + j, lp->number_base) >= 0)
					digit_found = TRUE;
			if ((digit_found) || (start_from != 0) || (finish_at != Wide__len(text_of_word)-1))
				
{
#line 1348 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int sgn = 1, next_token_begins_word = TRUE, base = lp->number_base;
	if (start_from > 0) next_token_begins_word = FALSE;
	for (int j=start_from; j<=finish_at; j++) {
		int tot = 0, digit_found = FALSE, point_found = FALSE;
		if ((text_of_word[j] == '-') &&
			(LiteralPatterns__simple_digit_value(text_of_word+j+1, base) >= 0) &&
			(ec == 0)) {
			sgn = -1; continue;
		}
		while (LiteralPatterns__simple_digit_value(text_of_word+(j++), base) >= 0) {
			digit_found = TRUE;
			if (tot > 999999999) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPElementTooLarge),
					"that specification contains numbers that are too large",
					"and would construct values which could not sensibly "
					"be stored at run-time.");
				return owner;
			}
			tot = base*tot + LiteralPatterns__simple_digit_value(text_of_word+j-1, base);
		}
		j--;
		if ((text_of_word[j] == '.') && (text_of_word[j+1] == '0') && (ec == 0)) {
			j += 2; point_found = TRUE;
		}
		if (digit_found) {
			
{
#line 1391 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern_element new_element = LiteralPatterns__lpe_new(ec, tot+1, sgn);
	if ((next_token_begins_word == FALSE) && (ec > 0))
		new_element.print_with_leading_zeros = TRUE;
	if (ec >= MAX_ELEMENTS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooManyElements),
			"that specification contains too many numerical elements",
			"and is too complicated for Inform to handle.");
		return owner;
	}
	lp->lp_elements[ec++] = new_element;

}
#line 1373 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			lp->lp_elements[ec-1].is_real = point_found;
			if (point_found) integer_scaling = FALSE;
			if (sgn == -1) lp->number_signed = TRUE;
			literal_pattern_token new_token =
				LiteralPatterns__lpt_new(ELEMENT_LPT, next_token_begins_word);
			
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1379 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			j--;
		} else {
			literal_pattern_token new_token =
				LiteralPatterns__lpt_new(CHARACTER_LPT, next_token_begins_word);
			new_token.token_char = text_of_word[j];
			
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1385 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		}
		sgn = 1; next_token_begins_word = FALSE;
	}

}
#line 1334 "inform7/values-module/Chapter 3/Literal Patterns.w"

			else {
				literal_pattern_token new_token = LiteralPatterns__lpt_new(WORD_LPT, TRUE);
				new_token.token_wn = Wordings__first_wn(NW)+i;
				
{
#line 1409 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (tc >= MAX_TOKENS_PER_LITERAL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooComplicated),
			"that specification is too complicated",
			"and will have to be shortened.");
		return owner;
	}
	lp->lp_tokens[tc++] = new_token;

}
#line 1338 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			}
		}
	}

}
#line 1283 "inform7/values-module/Chapter 3/Literal Patterns.w"
;

}
#line 1199 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	lp->no_lp_tokens = tc;
	lp->no_lp_elements = ec;
	if (lp->no_lp_elements == 0) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPWithoutElement),
			"a way to specify a kind of value must involve numbers",
			"so '10kg specifies a weight' is allowed, but not 'tonne "
			"specifies a weight'.");
		return owner;
	}
	if ((lps->part_np_list == NULL) && (angle_escaped_parts_exist)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
			"since the specification involves parts named in angle brackets "
			"it must go on to give details such as 'with parts...'",
			"and it appears that it doesn't.");
		return owner;
	}

}
#line 1052 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 1418 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (integer_scaling == FALSE) {
		Kinds__Behaviour__convert_to_real(K);
		Kinds__Scalings__convert_to_real(&(lp->scaling));
	}

}
#line 1053 "inform7/values-module/Chapter 3/Literal Patterns.w"
;

	if (LiteralPatterns__list_of_literal_forms(K) == NULL) lp->benchmark = TRUE;
	LiteralPatterns__add_literal_pattern(K, lp);

	if (lps->part_np_list) {
		
{
#line 1437 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int i;
	parse_node *p;
	for (i=0, p=lps->part_np_list; (i<lp->no_lp_elements) && (p); i++, p = p->next) {
		literal_pattern_element *lpe = &(lp->lp_elements[i]);
		int size_needed = FALSE;
		if (Wordings__empty(lpe->element_name)) {
			lpe->element_name = Node__get_text(p);
		} else if (Wordings__match(lpe->element_name, Node__get_text(p)) == FALSE) {
			
{
#line 1604 "inform7/values-module/Chapter 3/Literal Patterns.w"
	LOG("Notation for kind %u\nSpecification: %W\n", K, Node__get_text(p));
	for (parse_node *p = lps->part_np_list; p; p = p->next) {
		LOG("part: %W (%08x)\n", Node__get_text(p), Annotations__read_int(p, lpe_options_ANNOT));
	}
	for (int i=0, ec=0; i<lp->no_lp_tokens; i++) {
		literal_pattern_token *lpt = &(lp->lp_tokens[i]);
		LOG("Token %d ", i);
		if (lpt->new_word_at) LOG("(starts word) ");
		switch (lpt->lpt_type) {
			case WORD_LPT: LOG("word %+W\n", Wordings__one_word(lpt->token_wn)); break;
			case CHARACTER_LPT: LOG("char %c\n", lpt->token_char); break;
			case ELEMENT_LPT: {
				LOG("element ");
				literal_pattern_element *lpe = &(lp->lp_elements[ec]);
				LOG("(%d) ", lpe->element_index);
				if (Wordings__empty(lpe->element_name)) LOG("(nameless) ");
				else LOG("%W ", lpe->element_name);
				if (lpe->min_digits == lpe->max_digits) LOG("%d digit(s) ", lpe->min_digits);
				else if ((lpe->min_digits > 1) || (lpe->max_digits < 1000000))
					LOG("%d to %d digits ", lpe->min_digits, lpe->max_digits);
				if (lpe->print_with_leading_zeros) LOG("printed with leading zeros ");
				if (lpe->element_range >= 0) {
					LOG("range %d to %d ",
						lpe->element_offset, lpe->element_offset + lpe->element_range - 1);
					if (lpe->element_offset != 0)
						LOG("stored as %d to %d ", 0, lpe->element_range - 1);
				}
				else LOG("range unlimited ");
				LOG("(base %d) ", lpe->number_base);
				if (Str__len(lpe->digits_text) > 0) LOG("(digits %S) ", lpe->digits_text);
				if (lpe->values) {
					LOG("(values "); LiteralPatterns__log_element_value_set(lpe->values); LOG(") ");
				}
				LOG("= %u ", lpe->corresponding_to);
				LOG("- multiplier %d\n", lpe->element_multiplier);
				ec++;
				break;
			}
		}
	}
	LOG("\n");

}
#line 1445 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
			LOG("Here, want %W have %W\n", lpe->element_name, Node__get_text(p));
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
				"the part names after 'with' do not exactly match those named "
				"in the specification itself",
				"as they must.");
		} else {
			size_needed = TRUE;
		}
		int O = Annotations__read_int(p, lpe_options_ANNOT);
		if (O & OPTIONAL_LSO) lpe->element_optional = TRUE;
		if (O & PREAMBLE_OPTIONAL_LSO) {
			lpe->element_optional = TRUE; lpe->preamble_optional = TRUE;
		}
		if (O & WITH_LEADING_ZEROS_LSO) lpe->print_with_leading_zeros = TRUE;
		else if (O & WITHOUT_LEADING_ZEROS_LSO) lpe->print_with_leading_zeros = FALSE;
		if (O & BASE_MASK_LSO) lpe->number_base = ((O & BASE_MASK_LSO) / BASE_LSO);
		else lpe->number_base = lp->number_base;
		if (O & MIN_DIGITS_MASK_LSO)
			lpe->min_digits = ((O & MIN_DIGITS_MASK_LSO) / MIN_DIGITS_LSO);
		if (O & MAX_DIGITS_MASK_LSO)
			lpe->max_digits = ((O & MAX_DIGITS_MASK_LSO) / MAX_DIGITS_LSO);
		if (O & MAXIMUM_LSO) {
			lpe->element_offset = Annotations__read_int(p, lpe_min_ANNOT);
			lpe->element_range = Annotations__read_int(p, lpe_max_ANNOT) - lpe->element_offset + 1;
			if (O & MAX_DIGITS_MASK_LSO) {
				int n = lpe->element_offset + lpe->element_range - 1;
				for (int i=1; i<=lpe->max_digits; i++) n = n/lpe->number_base;
				if (n != 0)
					StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
						"the maximum value here is greater than would fit in the number of digits",
						"so that it could not be written down.");
			}
		} else {
			if (O & MAX_DIGITS_MASK_LSO) {
				int n = 1;
				for (int i=1; i<=lpe->max_digits; i++) n = n*lpe->number_base;
				lpe->element_range = n;
			}
		}
		if (O & DIGITS_TEXT_LSO) {
			lpe->digits_text = Str__new();
			WRITE_TO(lpe->digits_text, "%W", Wordings__one_word(Annotations__read_int(p, lpe_digits_ANNOT)));
			Str__delete_first_character(lpe->digits_text);
			Str__delete_last_character(lpe->digits_text);
			if (Str__len(lpe->digits_text) != lpe->number_base) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
					"there are the wrong number of digits here",
					"since we need one different digit character for each possible "
					"value, which will be 0 up to the number base minus 1.");
			} else {
				for (int i=0; i<lpe->number_base; i++)
					for (int j=0; j<lpe->number_base; j++)
						if ((i != j) &&
							(Str__get_at(lpe->digits_text, i) == Str__get_at(lpe->digits_text, j))) {
					StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
						"the digits here contain duplicates",
						"and we need one different digit character for each possible "
						"value, which will be 0 up to the number base minus 1.");
					break;
				}
				LOOP_THROUGH_TEXT(pos, lpe->digits_text)
					if ((Characters__is_whitespace(Str__get(pos))) ||
						(Str__get(pos) == ',') ||
						(Str__get(pos) == '[') ||
						(Str__get(pos) == ']')) {
						StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
							"the digits cannot include square brackets, commas or white space",
							"such as spaces or tabs.");
						break;
					}
			}
		}
		if (O & VALUES_TEXT_LSO) {
			if ((O & WITH_LEADING_ZEROS_LSO) ||
				(O & WITHOUT_LEADING_ZEROS_LSO) ||
				(O & MAXIMUM_LSO) ||
				(O & MAX_DIGITS_MASK_LSO) ||
				(O & MAX_DIGITS_MASK_LSO) ||
				(O & BASE_MASK_LSO)) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
					"the list of values cannot be used with those other options",
					"since number base, leading zeros and digits make no sense, "
					"and the range is determined by the number of items in the list.");
			}
			if ((O & DIGITS_TEXT_LSO) && (O & VALUES_TEXT_LSO)) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
					"you can't give both a digits text and a values text",
					"since if the digits are determined then the values follow.");
			}
			TEMPORARY_TEXT(source)
			WRITE_TO(source, "%W", Wordings__one_word(Annotations__read_int(p, lpe_values_ANNOT)));
			Str__delete_first_character(source);
			Str__delete_last_character(source);
			lpe->values = LiteralPatterns__parse_value_set(source);
			if (lpe->values) {
				lpe->element_offset = 1;
				lpe->element_range = LiteralPatterns__element_value_count(lpe->values);
				lpe->print_with_leading_zeros = FALSE;
				lpe->min_digits = 1;
				lpe->max_digits = 1;
			}
			DISCARD_TEXT(source)
		}
		if (O & KIND_LSO) {
			lpe->corresponding_to = Node__get_corresponding_kind(p);
		}

		if ((size_needed) && ((O & (MAX_DIGITS_MASK_LSO + MAXIMUM_LSO + VALUES_TEXT_LSO)) == 0)) {
			if (i == 0) lpe->element_range = -1;
			else
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(...),
					"this has a part with no indication of its possible range",
					"that is, by saying '0 to N' or 'N digits' or giving a list "
					"of possible values.");
		}

		if ((i == lp->no_lp_elements - 1) && (p->next)) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPTooManyPartNames),
				"this gives names for too many parts",
				"that is, for more parts than there are in the pattern.");
			return owner;
		}
		for (int j = 0; j<i; j++)
			if (Wordings__match(lp->lp_elements[i].element_name, lp->lp_elements[j].element_name))
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPRepeatedPartNames),
					"this repeats a part name",
					"that is, it uses the same name for two different parts "
					"of the pattern.");
	}
	if ((i > 0) && (i != lp->no_lp_elements)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPNotAllNamed),
			"you must supply names for all the parts",
			"if for any");
		return owner;
	}

}
#line 1059 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		
{
#line 1586 "inform7/values-module/Chapter 3/Literal Patterns.w"
	int i, opt_count = 0;
	for (i=0; i<lp->no_lp_elements; i++) if (lp->lp_elements[i].element_optional) {
		opt_count++;
		if (i == 0) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPFirstOptional),
				"the first part is not allowed to be optional",
				"since it is needed to identify the value.");
			return owner;
		}
	}
	if (opt_count >= 2) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPMultipleOptional),
			"only one part can be called optional",
			"since if any part is omitted then so are all subsequent parts.");
		return owner;
	}

}
#line 1060 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		
{
#line 1428 "inform7/values-module/Chapter 3/Literal Patterns.w"
	for (int i = lp->no_lp_elements-1, m = 1; i>=0; i--) {
		literal_pattern_element *lpe = &(lp->lp_elements[i]);
		lpe->element_multiplier = m;
		m = m*(lpe->element_range);
	}

}
#line 1061 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		LiteralPatterns__define_packing_phrases(lp, K);
	} else {
		
{
#line 1428 "inform7/values-module/Chapter 3/Literal Patterns.w"
	for (int i = lp->no_lp_elements-1, m = 1; i>=0; i--) {
		literal_pattern_element *lpe = &(lp->lp_elements[i]);
		lpe->element_multiplier = m;
		m = m*(lpe->element_range);
	}

}
#line 1064 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	}

	if (Log__aspect_switched_on(LITERAL_NOTATIONS_DA)) 
{
#line 1604 "inform7/values-module/Chapter 3/Literal Patterns.w"
	LOG("Notation for kind %u\nSpecification: %W\n", K, Node__get_text(p));
	for (parse_node *p = lps->part_np_list; p; p = p->next) {
		LOG("part: %W (%08x)\n", Node__get_text(p), Annotations__read_int(p, lpe_options_ANNOT));
	}
	for (int i=0, ec=0; i<lp->no_lp_tokens; i++) {
		literal_pattern_token *lpt = &(lp->lp_tokens[i]);
		LOG("Token %d ", i);
		if (lpt->new_word_at) LOG("(starts word) ");
		switch (lpt->lpt_type) {
			case WORD_LPT: LOG("word %+W\n", Wordings__one_word(lpt->token_wn)); break;
			case CHARACTER_LPT: LOG("char %c\n", lpt->token_char); break;
			case ELEMENT_LPT: {
				LOG("element ");
				literal_pattern_element *lpe = &(lp->lp_elements[ec]);
				LOG("(%d) ", lpe->element_index);
				if (Wordings__empty(lpe->element_name)) LOG("(nameless) ");
				else LOG("%W ", lpe->element_name);
				if (lpe->min_digits == lpe->max_digits) LOG("%d digit(s) ", lpe->min_digits);
				else if ((lpe->min_digits > 1) || (lpe->max_digits < 1000000))
					LOG("%d to %d digits ", lpe->min_digits, lpe->max_digits);
				if (lpe->print_with_leading_zeros) LOG("printed with leading zeros ");
				if (lpe->element_range >= 0) {
					LOG("range %d to %d ",
						lpe->element_offset, lpe->element_offset + lpe->element_range - 1);
					if (lpe->element_offset != 0)
						LOG("stored as %d to %d ", 0, lpe->element_range - 1);
				}
				else LOG("range unlimited ");
				LOG("(base %d) ", lpe->number_base);
				if (Str__len(lpe->digits_text) > 0) LOG("(digits %S) ", lpe->digits_text);
				if (lpe->values) {
					LOG("(values "); LiteralPatterns__log_element_value_set(lpe->values); LOG(") ");
				}
				LOG("= %u ", lpe->corresponding_to);
				LOG("- multiplier %d\n", lpe->element_multiplier);
				ec++;
				break;
			}
		}
	}
	LOG("\n");

}
#line 1067 "inform7/values-module/Chapter 3/Literal Patterns.w"
;

	if (owner == NULL) owner = lp;
	else 
{
#line 1075 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern *alt = owner;
	while ((alt) && (alt->next_alternative_lp)) alt = alt->next_alternative_lp;
	alt->next_alternative_lp = lp;

}
#line 1070 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	return owner;
}

#line 1079 "inform7/values-module/Chapter 3/Literal Patterns.w"
int lp_group_name_NTMR(wording W, int *X, void **XP) {

#line 1651 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern_name *lpn;
	LOOP_OVER(lpn, literal_pattern_name) {
		if (Wordings__match(lpn->notation_name, W)) {
			*XP = lpn;; return TRUE;
		}
	}
	return FALSE;;
}

#line 1667 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern_name *LiteralPatterns__new_lpn(wording W, literal_pattern_name *existing) {
	if (preform_lookahead_mode) return NULL;
	literal_pattern_name *new = CREATE(literal_pattern_name);
	LOGIF(LITERAL_NOTATIONS, "New LP 'in ...' name: %W\n", W);
	new->notation_name = W;
	new->can_use_this_lp = NULL;
	new->next = NULL;
	new->next_with_rp = NULL;
	if (existing) {
		while ((existing) && (existing->next)) existing = existing->next;
		existing->next = new;
	}
	return new;
}

#line 1688 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__define_named_phrases(void) {
	literal_pattern_name *lpn;
	LOOP_OVER(lpn, literal_pattern_name)
		lpn->lpn_compiled_already = FALSE;
	LOOP_OVER(lpn, literal_pattern_name) {
		if (Wordings__nonempty(lpn->notation_name)) {
			literal_pattern_name *lpn2;
			for (lpn2 = lpn; lpn2; lpn2 = lpn2->next)
				if (lpn2->lpn_compiled_already == FALSE)
					
{
#line 1717 "inform7/values-module/Chapter 3/Literal Patterns.w"
	kind *K = lpn2->can_use_this_lp->kind_specified;
	LOGIF(LITERAL_NOTATIONS, "Inventing printing phrase:\n");
	TEMPORARY_TEXT(preamble)
	WRITE_TO(preamble, "To say ( val - %u ) %W", K, lpn->notation_name);

	feed_t id = Feeds__begin();
	Feeds__feed_text(preamble);
	LOGIF(LITERAL_NOTATIONS, "%S:\n", preamble);
	wording XW = Feeds__end(id);
	Sentences__make_node(Task__syntax_tree(), XW, ':');

	id = Feeds__begin();
	TEMPORARY_TEXT(print_rule_buff)
	WRITE_TO(print_rule_buff, " (- {-printing-routine:%u}({val}, %d); -)", K, lpn->allocation_id + 1);
	Feeds__feed_text(print_rule_buff);
	LOGIF(LITERAL_NOTATIONS, "\t%S\n", print_rule_buff);
	DISCARD_TEXT(print_rule_buff)
	XW = Feeds__end(id);
	Sentences__make_node(Task__syntax_tree(), XW, '.');

	literal_pattern_name *lpn3;
	for (lpn3 = lpn2; lpn3; lpn3 = lpn3->next)
		if (Kinds__eq(K, lpn3->can_use_this_lp->kind_specified))
			lpn3->lpn_compiled_already = TRUE;
	LOGIF(LITERAL_NOTATIONS, "\n");

}
#line 1697 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
		}
	}
	ImperativeSubtrees__accept_all();
}

#line 1747 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__define_packing_phrases(literal_pattern *lp, kind *K) {
	LOGIF(LITERAL_NOTATIONS, "Inventing packing phrases:\n");
	
{
#line 1770 "inform7/values-module/Chapter 3/Literal Patterns.w"
	for (int i=0; i<lp->no_lp_elements; i++) {
		literal_pattern_element *lpe = &(lp->lp_elements[i]);

		feed_t id = Feeds__begin();
		TEMPORARY_TEXT(preamble)
		WRITE_TO(preamble, "To decide which %u is %W part of ( full - %u ) ",
			lpe->corresponding_to, lpe->element_name, K);
		Feeds__feed_text(preamble);
		LOGIF(LITERAL_NOTATIONS, "%S:\n", preamble);
		DISCARD_TEXT(preamble)
		wording XW = Feeds__end(id);
		Sentences__make_node(Task__syntax_tree(), XW, ':');

		id = Feeds__begin();
		TEMPORARY_TEXT(print_rule_buff)
		WRITE_TO(print_rule_buff, " (- ");
		TEMPORARY_TEXT(offset_addition)
		if (Kinds__FloatingPoint__uses_floating_point(lpe->corresponding_to)) {
			WRITE_TO(print_rule_buff, "NUMBER_TY_to_REAL_NUMBER_TY(");
		}
		if (lpe->element_offset != 0)
			WRITE_TO(offset_addition, " + %d", lpe->element_offset);
		if (i==0)
			WRITE_TO(print_rule_buff, "({full}/%d%S)",
				lpe->element_multiplier, offset_addition);
		else if (lpe->element_multiplier > 1)
			WRITE_TO(print_rule_buff, "(({full}/%d)%%%d%S)",
				lpe->element_multiplier, lpe->element_range, offset_addition);
		else
			WRITE_TO(print_rule_buff, "({full}%%%d%S)",
				lpe->element_range, offset_addition);
		if (Kinds__FloatingPoint__uses_floating_point(lpe->corresponding_to)) {
			WRITE_TO(print_rule_buff, ")");
		}
		WRITE_TO(print_rule_buff, " -) ");
		Feeds__feed_text(print_rule_buff);
		LOGIF(LITERAL_NOTATIONS, "\t%S\n", print_rule_buff);
		XW = Feeds__end(id);
		if (Wordings__phrasual_length(XW) >= MAX_WORDS_PER_PHRASE + 5)
			
{
#line 1878 "inform7/values-module/Chapter 3/Literal Patterns.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPPartNamesTooLong),
		"the names for these parts are too long",
		"and will have to be cut down.");

}
#line 1809 "inform7/values-module/Chapter 3/Literal Patterns.w"

		else
			Sentences__make_node(Task__syntax_tree(), XW, '.');
		DISCARD_TEXT(print_rule_buff)
		DISCARD_TEXT(offset_addition)
	}

}
#line 1749 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	
{
#line 1825 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (lp->no_lp_elements > 0) {
		feed_t id = Feeds__begin();
		TEMPORARY_TEXT(preamble)
		WRITE_TO(preamble, "To decide which %u is %u with ", K, K);
		for (int i=0; i<lp->no_lp_elements; i++) {
			literal_pattern_element *lpe = &(lp->lp_elements[i]);
			WRITE_TO(preamble, "%W part ( part%d - %u ) ",
				lpe->element_name, i, lpe->corresponding_to);
		}
		Feeds__feed_text(preamble);
		LOGIF(LITERAL_NOTATIONS, "%S:\n", preamble);
		DISCARD_TEXT(preamble)
		wording XW = Feeds__end(id);
		if (Wordings__phrasual_length(XW) >= MAX_WORDS_PER_PHRASE + 5) {
			
{
#line 1878 "inform7/values-module/Chapter 3/Literal Patterns.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPPartNamesTooLong),
		"the names for these parts are too long",
		"and will have to be cut down.");

}
#line 1839 "inform7/values-module/Chapter 3/Literal Patterns.w"

		} else {
			Sentences__make_node(Task__syntax_tree(), XW, ':');
			id = Feeds__begin();
			TEMPORARY_TEXT(print_rule_buff)
			WRITE_TO(print_rule_buff, " (- (");
			for (int i=0; i<lp->no_lp_elements; i++) {
				if (i>0) WRITE_TO(print_rule_buff, " + ");
				literal_pattern_element *lpe = &(lp->lp_elements[i]);
				if (lpe->element_multiplier != 1)
					WRITE_TO(print_rule_buff, "%d*", lpe->element_multiplier);
				if (lpe->element_range >= 1) {
					WRITE_TO(print_rule_buff, "(");
				}
				if (lpe->element_offset != 0)
					WRITE_TO(print_rule_buff, "(");
				if (Kinds__FloatingPoint__uses_floating_point(lpe->corresponding_to)) {
					WRITE_TO(print_rule_buff, "REAL_NUMBER_TY_to_NUMBER_TY(");
				}
				WRITE_TO(print_rule_buff, "{part%d}", i);
				if (Kinds__FloatingPoint__uses_floating_point(lpe->corresponding_to)) {
					WRITE_TO(print_rule_buff, ")");
				}
				if (lpe->element_offset != 0)
					WRITE_TO(print_rule_buff, " - %d)", lpe->element_offset);
				if (lpe->element_range >= 1) {
					WRITE_TO(print_rule_buff, " %% %d)", lpe->element_range);
				}
			}
			WRITE_TO(print_rule_buff, ") -) ");
			Feeds__feed_text(print_rule_buff);
			XW = Feeds__end(id);
			LOGIF(LITERAL_NOTATIONS, "\t%S\n", print_rule_buff);
			DISCARD_TEXT(print_rule_buff)
			Sentences__make_node(Task__syntax_tree(), XW, '.');
		}
	}

}
#line 1750 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	ImperativeSubtrees__accept_all();
	LOGIF(LITERAL_NOTATIONS, "\n");
}

#line 1889 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__add_literal_pattern(kind *K, literal_pattern *lp) {
	if (K == NULL) internal_error("can't add LP to null kind");
	K->construct->ways_to_write_literals =
		LiteralPatterns__list_add(
			K->construct->ways_to_write_literals, lp,
			Kinds__FloatingPoint__uses_floating_point(lp->kind_specified));
}

#line 1900 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern *LiteralPatterns__list_of_literal_forms(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->ways_to_write_literals;
}

#line 1908 "inform7/values-module/Chapter 3/Literal Patterns.w"
literal_pattern_element_value_set *LiteralPatterns__parse_value_set(text_stream *src) {
	literal_pattern_element_value_set *set = CREATE(literal_pattern_element_value_set);
	set->source = Str__duplicate(src);
	set->extent = 0;
	int capacity = 4;
	set->values = (literal_pattern_element_value_pair *)
		(Memory__calloc(capacity, sizeof(literal_pattern_element_value_pair),
			LITERAL_PATTERN_MREASON));
	for (int i = 0; i<capacity; i++) {
		set->values[i].value_equivalent = -1;
		set->values[i].text_equivalent = NULL;
	}
	int err = FALSE, count = 0;
	TEMPORARY_TEXT(term)
	for (int i=0, state=1; i<Str__len(src); i++) {
		inchar32_t c = Str__get_at(src, i);
		switch (state) {
			case 1: 
				if (Characters__is_whitespace(c)) break;
				if (c == ',') { err = TRUE; break; }
				PUT_TO(term, c); state = 2;
				break;
			case 2: 
				if (Characters__is_whitespace(c)) { 
{
#line 1959 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (Str__len(term) > 0) {
		if (set->extent >= capacity) {
			int old_capacity = capacity;
			literal_pattern_element_value_pair *old_values = set->values;
			capacity = 4*capacity;
			set->values = (literal_pattern_element_value_pair *)
				(Memory__calloc(capacity, sizeof(literal_pattern_element_value_pair),
					LITERAL_PATTERN_MREASON));
			int i = 0;
			for (; i<set->extent; i++) set->values[i] = old_values[i];
			for (; i<capacity; i++) {
				set->values[i].value_equivalent = -1;
				set->values[i].text_equivalent = NULL;
			}
			Memory__I7_array_free(old_values, LITERAL_PATTERN_MREASON,
				old_capacity, sizeof(literal_pattern_element_value_pair));
		}
		set->values[set->extent].value_equivalent = set->extent;
		set->values[set->extent].text_equivalent = Str__duplicate(term);
		set->extent++;
		Str__clear(term);
		count++;
	}

}
#line 1931 "inform7/values-module/Chapter 3/Literal Patterns.w"
; state = 3; break; }
				if (c == ',') { 
{
#line 1959 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (Str__len(term) > 0) {
		if (set->extent >= capacity) {
			int old_capacity = capacity;
			literal_pattern_element_value_pair *old_values = set->values;
			capacity = 4*capacity;
			set->values = (literal_pattern_element_value_pair *)
				(Memory__calloc(capacity, sizeof(literal_pattern_element_value_pair),
					LITERAL_PATTERN_MREASON));
			int i = 0;
			for (; i<set->extent; i++) set->values[i] = old_values[i];
			for (; i<capacity; i++) {
				set->values[i].value_equivalent = -1;
				set->values[i].text_equivalent = NULL;
			}
			Memory__I7_array_free(old_values, LITERAL_PATTERN_MREASON,
				old_capacity, sizeof(literal_pattern_element_value_pair));
		}
		set->values[set->extent].value_equivalent = set->extent;
		set->values[set->extent].text_equivalent = Str__duplicate(term);
		set->extent++;
		Str__clear(term);
		count++;
	}

}
#line 1932 "inform7/values-module/Chapter 3/Literal Patterns.w"
; state = 1; break; }
				PUT_TO(term, c);
				break;
			case 3: 
				if (Characters__is_whitespace(c)) break;
				if (c == ',') { state = 1; break; }
				err = TRUE; PUT_TO(term, c); state = 2;
				break;
		}
	}
	
{
#line 1959 "inform7/values-module/Chapter 3/Literal Patterns.w"
	if (Str__len(term) > 0) {
		if (set->extent >= capacity) {
			int old_capacity = capacity;
			literal_pattern_element_value_pair *old_values = set->values;
			capacity = 4*capacity;
			set->values = (literal_pattern_element_value_pair *)
				(Memory__calloc(capacity, sizeof(literal_pattern_element_value_pair),
					LITERAL_PATTERN_MREASON));
			int i = 0;
			for (; i<set->extent; i++) set->values[i] = old_values[i];
			for (; i<capacity; i++) {
				set->values[i].value_equivalent = -1;
				set->values[i].text_equivalent = NULL;
			}
			Memory__I7_array_free(old_values, LITERAL_PATTERN_MREASON,
				old_capacity, sizeof(literal_pattern_element_value_pair));
		}
		set->values[set->extent].value_equivalent = set->extent;
		set->values[set->extent].text_equivalent = Str__duplicate(term);
		set->extent++;
		Str__clear(term);
		count++;
	}

}
#line 1942 "inform7/values-module/Chapter 3/Literal Patterns.w"
;
	DISCARD_TEXT(term)
	if (err) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
		Problems__quote_source(1, current_sentence);
		Problems__quote_stream(2, src);
		Problems__issue_problem_segment(
			"In the sentence %1, I am unable to work out the set of values '%2', "
			"which should be a comma-separated list.");
		Problems__issue_problem_end();
	}
	qsort(set->values, (size_t) set->extent, sizeof(literal_pattern_element_value_pair),
		LiteralPatterns__compare_value_texts);
	return set;
}

#line 1986 "inform7/values-module/Chapter 3/Literal Patterns.w"
int LiteralPatterns__compare_value_texts(const void *res1, const void *res2) {
	const literal_pattern_element_value_pair *e1 = res1;
	const literal_pattern_element_value_pair *e2 = res2;
	int d = Str__len(e2->text_equivalent) - Str__len(e1->text_equivalent);
	if (d != 0) return d;
	return Str__cmp(e1->text_equivalent, e2->text_equivalent);
}

#line 1994 "inform7/values-module/Chapter 3/Literal Patterns.w"
int LiteralPatterns__element_value_count(literal_pattern_element_value_set *set) {
	if (set) return set->extent;
	return 0;
}
text_stream *LiteralPatterns__element_value_text(literal_pattern_element_value_set *set,
	int val) {
	if ((set) && (val >= 0) && (val < set->extent)) return set->values[val].text_equivalent;
	return NULL;
}

#line 2004 "inform7/values-module/Chapter 3/Literal Patterns.w"
int LiteralPatterns__element_value_equivalent(literal_pattern_element_value_set *set,
	int val) {
	if ((set) && (val >= 0) && (val < set->extent)) return set->values[val].value_equivalent;
	return -1;
}

#line 2010 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__log_element_value_set(literal_pattern_element_value_set *set) {
	for (int i=0; i<set->extent; i++) {
		if (i > 0) LOG(", ");
		LOG("%d = <%S>", set->values[i].value_equivalent, set->values[i].text_equivalent);
	}
}

#line 2022 "inform7/values-module/Chapter 3/Literal Patterns.w"
void LiteralPatterns__after_pass_1(void) {
	literal_pattern *lp;
	LOOP_OVER(lp, literal_pattern)
		for (int i=0; i<lp->no_lp_elements; i++) {
			current_sentence = lp->where_specified;
			literal_pattern_element *lpe = &(lp->lp_elements[i]);
			kind *K = lpe->corresponding_to;
			if (K) {
				if (Kinds__Behaviour__is_quasinumerical(K)) continue;
				if (RTKindConstructors__is_nonstandard_enumeration(K)) {
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
					Problems__quote_source(1, current_sentence);
					Problems__quote_wording(2, lpe->element_name);
					Problems__quote_kind(3, K);
					Problems__issue_problem_segment(
						"In the sentence %1, you say that values of '%2' "
						"should correspond to the kind '%3', but the values of "
						"that kind are not enumerated in the standard 1, 2, 3, ... way.");
					Problems__issue_problem_end();
					continue;
				}
				if (Kinds__Behaviour__is_an_enumeration(K)) {
					int size = RTKindConstructors__enumeration_size(K);
					if (lpe->element_range == -1) {
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
						Problems__quote_source(1, current_sentence);
						Problems__quote_wording(2, lpe->element_name);
						Problems__quote_kind(3, K);
						Problems__quote_number(4, &size);
						Problems__issue_problem_segment(
							"In the sentence %1, you say that values of '%2' "
							"should correspond to the kind '%3', but that has "
							"only %4 value(s), whereas '%2' is unlimited in size.");
						Problems__issue_problem_end();
						continue;
					}
					if (size != lpe->element_range) {
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
						Problems__quote_source(1, current_sentence);
						Problems__quote_wording(2, lpe->element_name);
						Problems__quote_kind(3, K);
						Problems__quote_number(4, &size);
						Problems__quote_number(5, &(lpe->element_range));
						Problems__issue_problem_segment(
							"In the sentence %1, you say that values of '%2' "
							"should correspond to the kind '%3', but that has "
							"%4 not %5 value(s). They must correspond exactly in extent.");
						Problems__issue_problem_end();
						continue;
					}
					continue;
				}
			}
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, lpe->element_name);
			Problems__quote_kind(3, K);
			Problems__issue_problem_segment(
				"In the sentence %1, you say that values of '%2' "
				"should correspond to the kind '%3', but this doesn't make "
				"sense since it is not numerical and nor is it an enumeration.");
			Problems__issue_problem_end();
			continue;
		}
}

#line 2088 "inform7/values-module/Chapter 3/Literal Patterns.w"
int s_literal_unit_notation_NTMR(wording W, int *X, void **XP) {

#line 2095 "inform7/values-module/Chapter 3/Literal Patterns.w"
	literal_pattern *lp;
	LOOP_OVER(lp, literal_pattern) {
		int val;
		kind *K = LiteralPatterns__match(lp, W, &val);
		if (K) { *X = val;*XP = Rvalues__from_encoded_notation(K, val, W);; return TRUE; }
	}
	return FALSE;;
}

#line 2104 "inform7/values-module/Chapter 3/Literal Patterns.w"
int s_literal_real_number_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 16 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
		case 0: *XP = Rvalues__from_IEEE_754(0x40490FDB, W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 17 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
		case 1: *XP = Rvalues__from_IEEE_754(0x402DF854, W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 18 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
		case 2: *XP = Rvalues__from_IEEE_754(0x7F800000, W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 19 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
		case 3: *XP = Rvalues__from_IEEE_754(0xFF800000, W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 20 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
		case 4: *XP = Rvalues__from_IEEE_754((unsigned int) R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 22 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
int literal_real_in_digits_NTMR(wording W, int *X, void **XP) {

#line 23 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	if ((Wordings__length(W) != 1) && (Wordings__length(W) != 3)) return FALSE;
	inchar32_t *p = Lexer__word_raw_text(Wordings__first_wn(W));
	if (p) {
        int expo=0; double intv=0, fracv=0;
		int expocount=0, intcount=0, fraccount=0;
		int signbit = 0;
		int distinctive = FALSE; 

		int i = 0;
		
{
#line 47 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	if (p[i] == '-') { signbit = 1; i++; }
	else if (p[i] == '+') { signbit = 0; i++; }

}
#line 32 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;
		
{
#line 51 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	while (Characters__isdigit(p[i])) {
		intv = 10.0*intv + (p[i] - '0');
		intcount++;
		i++;
	}

}
#line 33 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;
		
{
#line 58 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	if (p[i] == '.') {
		distinctive = TRUE;
		i++;
		double fracpow = 1.0;
		while (Characters__isdigit(p[i])) {
			fracpow *= 0.1;
			fracv = fracv + fracpow*(p[i] - '0');
			fraccount++;
			i++;
		}
	}

}
#line 34 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;
		if (intcount + fraccount > 0) {
			if ((Wordings__length(W) > 1) || (p[i])) 
{
#line 71 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	inchar32_t *q = p + i;
	int e_notation_used = FALSE;
	if (Wordings__length(W) > 1) {
		if (q[0] != 0) return FALSE;
		q = Lexer__word_raw_text(Wordings__first_wn(W) + 1);
		if (!((LiteralReals__ismultiplicationsign(q[0])) && (q[1] == 0))) return FALSE;
		q = Lexer__word_raw_text(Wordings__first_wn(W) + 2);
	} else {
		if ((fraccount > 0) && ((q[0] == 'e') || (q[0] == 'E'))) e_notation_used = TRUE;
		else if (!(LiteralReals__ismultiplicationsign(q[0]))) return FALSE;
		q++;
	}
	if (e_notation_used) {
		i = 0;
	} else {
		if (!((q[0] == '1') && (q[1] == '0') && (q[2] == '^'))) return FALSE;
		i = 3;
	}
	int exposign = 0;
	if (q[i] == '+') i++; else if (q[i] == '-') { exposign = 1; i++; }
	while (Characters__isdigit(q[i])) {
		expo = 10*expo + (int) (q[i] - '0');
		expocount++;
		i++;
	}
	if (q[i]) return FALSE;
	if (expocount == 0) return FALSE;
	if (exposign) { expo = -expo; }
	distinctive = TRUE;
	if ((e_notation_used) &&
		(global_compilation_settings.allow_engineering_notation == FALSE))
		LiteralReals__wrong_notation(W);

}
#line 36 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;
			if ((distinctive) || (LiteralReals__promote())) {
				*X = LiteralReals__construct_float(signbit, intv, fracv, expo);;
				return TRUE;
			}
		}
	}
	return FALSE;;
}

#line 105 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
int LiteralReals__ismultiplicationsign(inchar32_t c) {
	if ((c == 'x') || (c == '*')) return TRUE;
	return FALSE;
}

#line 120 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
int LiteralReals__construct_float(int signbit, double intv, double fracv, int expo) {
	double absval = (intv + fracv) * LiteralReals__ten_to_the(expo);
	int sign = (signbit ? ((int) 0x80000000) : 0x0);

	latest_constructed_real = absval; if (signbit) latest_constructed_real = -absval;

	if (isinf(absval)) 
{
#line 177 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	return sign | 0x7f800000;

}
#line 126 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;
	if (isnan(absval)) 
{
#line 180 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	return sign | 0x7fc00000;

}
#line 127 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;

	double mant = frexp(absval, &expo);
	
{
#line 143 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	if ((0.5 <= mant) && (mant < 1.0)) {
		mant *= 2.0;
		expo--;
	} else if (mant == 0.0) {
		expo = 0;
	} else 
{
#line 177 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	return sign | 0x7f800000;

}
#line 148 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;

}
#line 130 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;

	if (expo >= 128) 
{
#line 177 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	return sign | 0x7f800000;

}
#line 132 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;
	if (expo < -126) 
{
#line 154 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	mant = ldexp(mant, 126 + expo);
	expo = 0; 

}
#line 133 "inform7/values-module/Chapter 3/Literal Real Numbers.w"

	else if (!(expo == 0 && mant == 0.0)) 
{
#line 158 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	expo += 127; 
	mant -= 1.0; 

}
#line 134 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;

	int fbits = 0;
	
{
#line 170 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	fbits = (int) ((mant*8388608.0) + 0.5); 
	if (fbits >> 23) {
		fbits = 0;
		expo++; if (expo >= 255) 
{
#line 177 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
	return sign | 0x7f800000;

}
#line 173 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;
	}

}
#line 137 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
;

	return (sign) | ((int)(expo << 23)) | (fbits);
}

#line 187 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
double LiteralReals__ten_to_the(int expo) {
	static double powers[POW10_RANGE*2+1] = {
		0.00000001, 0.0000001, 0.000001, 0.00001, 0.0001, 0.001, 0.01, 0.1,
		1.0,
		10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0
	};

	double res = 1.0;

	if (expo < 0)
		for (; expo < -POW10_RANGE; expo += POW10_RANGE)
			res *= powers[0];
	else
		for (; expo > POW10_RANGE; expo -= POW10_RANGE)
			res *= powers[POW10_RANGE*2];

	return res * powers[POW10_RANGE+expo];
}

#line 209 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
int e_notation_problem_issued = FALSE;

#line 211 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
void LiteralReals__wrong_notation(wording W) {
	if (e_notation_problem_issued == FALSE) {
		e_notation_problem_issued = TRUE;
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_WantonEngineering));
		Problems__issue_problem_segment(
			"In %1, you write '%2', which looks to me like the engineering "
			"notation for a real number - I'm guessing that the 'e' means "
			"exponent, so for example, 1E+6 means 1000000. Inform writes "
			"numbers like this as 1 x 10^6, or if you prefer 1.0 x 10^6; "
			"or you can use a multiplication sign instead of the 'x'.");
		Problems__issue_problem_end();
	}
}

#line 234 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
int promoting_reals = FALSE;
int LiteralReals__promote(void) {
	return promoting_reals;
}
parse_node *LiteralReals__promote_number_if_necessary(parse_node *value, kind *to) {
	int s = promoting_reals;
	promoting_reals = TRUE;
	kind *from = Specifications__to_kind(value);
	if ((Kinds__eq(from, K_number)) && (Kinds__eq(to, K_real_number))) {
		wording W = Node__get_text(value);
		if (Preform__parse_nt_against_word_range(s_literal_real_number_NTM, W, NULL, NULL)) value = most_recent_result_p;
	}
	promoting_reals = s;
	return value;
}

#line 250 "inform7/values-module/Chapter 3/Literal Real Numbers.w"
int s_literal_version_number_NTMR(wording W, int *X, void **XP) {

#line 12 "inform7/values-module/Chapter 3/Literal Version Numbers.w"
	if (Wordings__length(W) != 1) return FALSE;
	inchar32_t *p = Lexer__word_raw_text(Wordings__first_wn(W));
	if ((p) && (p[0] == 'v')) {
		int segments[3] = { 0, 0, 0 };
		int segment_count = 0, digits = 0;

		int i = 1;
		while (p[i]) {
			if (Characters__isdigit(p[i])) {
				segments[segment_count] = 10*segments[segment_count] + ((int) p[i] - (int) '0');
				digits++;
				if (digits > 9) {
					return FALSE;;
				}
			} else if ((p[i] == '.') && (segment_count < 2) && (digits > 0)) {
				digits = 0; segment_count++;
			} else {
				return FALSE;;
			}
			i++;
		}
		if ((digits > 0) && (segment_count > 0)) {
			TEMPORARY_TEXT(vtext)
			WRITE_TO(vtext, "%d", segments[0]);
			if (segment_count >= 1) WRITE_TO(vtext, ".%d", segments[1]);
			if (segment_count >= 2) WRITE_TO(vtext, ".%d", segments[2]);
			semantic_version_number V = VersionNumbers__from_text(vtext);
			DISCARD_TEXT(vtext)
			*XP = Rvalues__from_version(V, W);
			return TRUE;
		}
	}
	return FALSE;;
}

#line 42 "inform7/values-module/Chapter 3/Times of Day.w"
void TimesOfDay__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, TimesOfDay__times_new_base_kind_notify);
#pragma clang diagnostic pop
}

#line 49 "inform7/values-module/Chapter 3/Times of Day.w"
int TimesOfDay__times_new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"TIME_TY")) {
		K_time = new_base; return TRUE;
	}
	if (Str__eq_wide_string(name, U"TIME_PERIOD_TY")) {
		K_time_period = new_base; return TRUE;
	}
	return FALSE;
}

#line 59 "inform7/values-module/Chapter 3/Times of Day.w"
kind *TimesOfDay__kind(void) {
	return K_time;
}

#line 63 "inform7/values-module/Chapter 3/Times of Day.w"
kind *TimesOfDay__time_period(void) {
	return K_time_period;
}

#line 67 "inform7/values-module/Chapter 3/Times of Day.w"
parse_node *TimesOfDay__elapsed_time_rvalue(int N, wording W) {
	if (K_time_period) return Rvalues__from_time_period(N, W);
	else return Rvalues__from_time(N, W);
}

#line 72 "inform7/values-module/Chapter 3/Times of Day.w"
int s_literal_time_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 79 "inform7/values-module/Chapter 3/Times of Day.w"
		case 0: *XP = TimesOfDay__elapsed_time_rvalue(-R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 80 "inform7/values-module/Chapter 3/Times of Day.w"
		case 1: *XP = TimesOfDay__elapsed_time_rvalue(R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 81 "inform7/values-module/Chapter 3/Times of Day.w"
		case 2: *XP = Rvalues__from_time(R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 83 "inform7/values-module/Chapter 3/Times of Day.w"
int elapsed_time_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 84 "inform7/values-module/Chapter 3/Times of Day.w"
		case 0: *X = 60*R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 85 "inform7/values-module/Chapter 3/Times of Day.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 86 "inform7/values-module/Chapter 3/Times of Day.w"
		case 2: *X = 60*R[1]+R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 88 "inform7/values-module/Chapter 3/Times of Day.w"
int clock_time_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 89 "inform7/values-module/Chapter 3/Times of Day.w"
		case 0: 
{
#line 103 "inform7/values-module/Chapter 3/Times of Day.w"
	int time_cycles = 12*60*R[2];
	int t = R[1], time_hours, time_minutes;
	if (R[0] == 0) { time_hours = t; time_minutes = 0; }
	else { time_hours = t/60; time_minutes = t%60; }
	if ((time_hours == 0) && (time_cycles > 0)) return FALSE; 
	if (time_hours == 12) time_hours = 0; 
	*X = time_minutes + 60*time_hours + time_cycles;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 90 "inform7/values-module/Chapter 3/Times of Day.w"
		case 1: 
{
#line 103 "inform7/values-module/Chapter 3/Times of Day.w"
	int time_cycles = 12*60*R[2];
	int t = R[1], time_hours, time_minutes;
	if (R[0] == 0) { time_hours = t; time_minutes = 0; }
	else { time_hours = t/60; time_minutes = t%60; }
	if ((time_hours == 0) && (time_cycles > 0)) return FALSE; 
	if (time_hours == 12) time_hours = 0; 
	*X = time_minutes + 60*time_hours + time_cycles;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 92 "inform7/values-module/Chapter 3/Times of Day.w"
int am_pm_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 100 "inform7/values-module/Chapter 3/Times of Day.w"
int digital_clock_time_NTMR(wording W, int *X, void **XP) {

#line 119 "inform7/values-module/Chapter 3/Times of Day.w"
	int time_minutes = 0, time_hours = 0;
	int ratchet = 0, t, colons = 0, digits = 0;
	inchar32_t *wd = Lexer__word_text(Wordings__first_wn(W));
	for (t=0; wd[t]; t++) {
		if (((t==1) || (t==2)) && (wd[t] == ':') && (wd[t+1])) {
			if (ratchet >= 24) { return FALSE;; }
			time_hours = ratchet;
			ratchet = 0; digits = 0;
			colons++;
		} else if (Characters__isdigit(wd[t])) {
			ratchet = 10*ratchet + (int) (wd[t]-'0'); digits++;
			if ((ratchet >= 60) || (digits > 2)) { return FALSE;; }
		} else { return FALSE;; }
	}
	if (colons != 1) { return FALSE;; }
	time_minutes = ratchet;
	if ((time_hours < 0) || (time_hours > 12)) { return FALSE;; }
	if ((time_minutes < 0) || (time_minutes >= 60)) { return FALSE;; }
	*X = time_minutes + time_hours*60;;
	return TRUE;
}

#line 141 "inform7/values-module/Chapter 3/Times of Day.w"
int continental_clock_time_NTMR(wording W, int *X, void **XP) {

#line 147 "inform7/values-module/Chapter 3/Times of Day.w"
	int time_minutes = 0, time_hours = 0;
	int ratchet = 0, t, colons = 0, digits = 0;
	inchar32_t *wd = Lexer__word_text(Wordings__first_wn(W));
	for (t=0; wd[t]; t++) {
		if (((t==1) || (t==2)) && (wd[t] == 'h') && (wd[t+1])) {
			if (ratchet >= 24) { return FALSE;; }
			time_hours = ratchet;
			ratchet = 0; digits = 0;
			colons++;
		} else if (Characters__isdigit(wd[t])) {
			ratchet = 10*ratchet + (int) (wd[t]-'0'); digits++;
			if ((ratchet >= 60) || (digits > 2)) { return FALSE;; }
		} else { return FALSE;; }
	}
	if (colons != 1) { return FALSE;; }
	time_minutes = ratchet;
	if ((time_hours < 0) || (time_hours > 12)) { return FALSE;; }
	if ((time_minutes < 0) || (time_minutes >= 60)) { return FALSE;; }
	*X = time_minutes + time_hours*60;;
	return TRUE;
}

#line 169 "inform7/values-module/Chapter 3/Times of Day.w"
int s_unicode_character_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 18 "inform7/values-module/Chapter 3/Unicode Literals.w"
		case 0: *XP = Rvalues__from_Unicode(UnicodeLiterals__max(R[1]), W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 19 "inform7/values-module/Chapter 3/Unicode Literals.w"
		case 1: *XP = Rvalues__from_Unicode(R[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 21 "inform7/values-module/Chapter 3/Unicode Literals.w"
int unicode_character_name_NTMR(wording W, int *X, void **XP) {

#line 22 "inform7/values-module/Chapter 3/Unicode Literals.w"
	TEMPORARY_TEXT(N)
	WRITE_TO(N, "%W", W);
	for (int i=0; i<Str__len(N); i++)
		Str__put_at(N, i, Characters__toupper(Str__get_at(N, i)));
	int U = UnicodeLiterals__parse(N);
	DISCARD_TEXT(N)
	if (U >= 0) {
		if ((TargetVMs__is_16_bit(Task__vm())) && (U >= 0x10000)) {
			
{
#line 52 "inform7/values-module/Chapter 3/Unicode Literals.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnicodeOutOfRange),
		"this character value is beyond the range which the current story "
		"could handle",
		"which is from 0 to (hexadecimal) FFFF for stories compiled to the "
		"Z-machine, and otherwise 0 to 1FFFF.");

}
#line 30 "inform7/values-module/Chapter 3/Unicode Literals.w"
;
			U = 65;
		}
		*X = UnicodeLiterals__max(U);;
		return TRUE;
	}
	return FALSE;;
}

#line 43 "inform7/values-module/Chapter 3/Unicode Literals.w"
int UnicodeLiterals__max(int cc) {
	if (cc < 0) {
		
{
#line 52 "inform7/values-module/Chapter 3/Unicode Literals.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnicodeOutOfRange),
		"this character value is beyond the range which the current story "
		"could handle",
		"which is from 0 to (hexadecimal) FFFF for stories compiled to the "
		"Z-machine, and otherwise 0 to 1FFFF.");

}
#line 45 "inform7/values-module/Chapter 3/Unicode Literals.w"
;
		return 65;
	}
	return cc;
}

#line 105 "inform7/values-module/Chapter 3/Unicode Literals.w"
unicode_point UnicodeLiterals__new_code_point(int C) {
	unicode_point up;
	up.code_point = C;
	up.name = NULL;
	up.category = Cn_UNICODE_CAT;
	up.tolower = -1;
	up.toupper = -1;
	up.totitle = -1;
	return up;
}

#line 119 "inform7/values-module/Chapter 3/Unicode Literals.w"
unicode_point *unicode_points = NULL; 
int unicode_points_extent = 0; 
int max_known_unicode_point = 0;

#line 123 "inform7/values-module/Chapter 3/Unicode Literals.w"
unicode_point *UnicodeLiterals__code_point(int U) {
	if ((U < 0) || (U >= MAX_UNICODE_CODE_POINT)) internal_error("Unicode point out of range");
	UnicodeLiterals__ensure_data();
	if (U >= unicode_points_extent) {
		int new_extent = unicode_points_extent;
		if (new_extent == 0) new_extent = 1;
		while (new_extent <= U) new_extent = 2*new_extent;
		unicode_point *new_unicode_points = (unicode_point *)
			(Memory__calloc(new_extent, sizeof(unicode_point), UNICODE_DATA_MREASON));
		for (int i=0; i<unicode_points_extent; i++)
			new_unicode_points[i] = unicode_points[i];
		for (int i=unicode_points_extent; i<new_extent; i++)
			new_unicode_points[i] = UnicodeLiterals__new_code_point(i);
		if (unicode_points_extent > 0)
			Memory__I7_array_free(unicode_points,
				UNICODE_DATA_MREASON, unicode_points_extent, sizeof(unicode_point));
		unicode_points = new_unicode_points;
		unicode_points_extent = new_extent;
	}
	if (U > max_known_unicode_point) max_known_unicode_point = U;
	return &(unicode_points[U]);
}

#line 165 "inform7/values-module/Chapter 3/Unicode Literals.w"
dictionary *UnicodeData_lookup = NULL;

#line 171 "inform7/values-module/Chapter 3/Unicode Literals.w"
void UnicodeLiterals__ensure_data(void) {
	if (UnicodeData_lookup == NULL) {
		UnicodeData_lookup = Dictionaries__new(65536, FALSE);
		filename *F = InstalledFiles__filename(UNICODE_DATA_IRES);
		TextFiles__read(F, FALSE, "can't open UnicodeData file", TRUE,
			&UnicodeLiterals__read_line, NULL, NULL);
	}
}

#line 209 "inform7/values-module/Chapter 3/Unicode Literals.w"
void UnicodeLiterals__read_line(text_stream *text, text_file_position *tfp, void *vm) {
	Str__trim_white_space(text);
	inchar32_t c = Str__get_first_char(text);
	if (c == 0) return;
	text_stream *name = Str__new();
	TEMPORARY_TEXT(category)
	int U[16], field_number = 0;
	for (int f=0; f<16; f++) U[f] = 0;
	
{
#line 229 "inform7/values-module/Chapter 3/Unicode Literals.w"
	for (int i=0; i<Str__len(text); i++) {
		inchar32_t c = Str__get_at(text, i);
		if (c == ';') field_number++;
		else switch (field_number) {
			case CODE_VALUE_UNICODE_DATA_FIELD:
			case UC_MAPPING_UNICODE_DATA_FIELD:
			case LC_MAPPING_UNICODE_DATA_FIELD:
			case TC_MAPPING_UNICODE_DATA_FIELD: {
				int H = -1;
				if ((c >= '0') && (c <= '9')) H = (int) (c - '0');
				if ((c >= 'A') && (c <= 'F')) H = (int) (c - 'A' + 10);
				if (H >= 0) U[field_number] = U[field_number]*16 + H;
				break;
			}
			case NAME_UNICODE_DATA_FIELD:
				PUT_TO(name, c);
				break;
			case GENERAL_CATEGORY_UNICODE_DATA_FIELD:
				PUT_TO(category, c);
				break;
		}
	}

}
#line 217 "inform7/values-module/Chapter 3/Unicode Literals.w"
;
	if ((field_number > 1) && (U[CODE_VALUE_UNICODE_DATA_FIELD] < MAX_UNICODE_CODE_POINT)) {
		int c = Cn_UNICODE_CAT;
		
{
#line 253 "inform7/values-module/Chapter 3/Unicode Literals.w"
		 if (Str__eq(category, TL_IS_6410)) c = Cc_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6411)) c = Cf_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6412)) c = Cn_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6413)) c = Co_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6414)) c = Cs_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6415)) c = Ll_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6416)) c = Lm_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6417)) c = Lo_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6418)) c = Lt_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6419)) c = Lu_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6420)) c = Mc_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6421)) c = Me_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6422)) c = Mn_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6423)) c = Nd_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6424)) c = Nl_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6425)) c = No_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6426)) c = Pc_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6427)) c = Pd_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6428)) c = Pe_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6429)) c = Pf_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6430)) c = Pi_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6431)) c = Po_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6432)) c = Ps_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6433)) c = Sc_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6434)) c = Sk_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6435)) c = Sm_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6436)) c = So_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6437)) c = Zl_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6438)) c = Zp_UNICODE_CAT;
	else if (Str__eq(category, TL_IS_6439)) c = Zs_UNICODE_CAT;
	else LOG("Unknown category '%S'\n", category);

}
#line 220 "inform7/values-module/Chapter 3/Unicode Literals.w"
;
		unicode_point *up = UnicodeLiterals__code_point(U[CODE_VALUE_UNICODE_DATA_FIELD]);
		
{
#line 286 "inform7/values-module/Chapter 3/Unicode Literals.w"
	up->name = name;
	up->category = c;
	up->tolower = U[LC_MAPPING_UNICODE_DATA_FIELD];
	up->toupper = U[UC_MAPPING_UNICODE_DATA_FIELD];
	up->totitle = U[TC_MAPPING_UNICODE_DATA_FIELD];

}
#line 222 "inform7/values-module/Chapter 3/Unicode Literals.w"
;
		
{
#line 307 "inform7/values-module/Chapter 3/Unicode Literals.w"
	text_stream *index = NULL;
	if (c == Cc_UNICODE_CAT) {
		if (U[CODE_VALUE_UNICODE_DATA_FIELD] == 9) index = TL_IS_6440;
		if (U[CODE_VALUE_UNICODE_DATA_FIELD] == 10) index = TL_IS_6441;
	} else {
		index = name;
	}
	if (index) {
		Dictionaries__create(UnicodeData_lookup, name);
		unicode_lookup_value *ulv = CREATE(unicode_lookup_value);
		ulv->code_point = U[CODE_VALUE_UNICODE_DATA_FIELD];
		Dictionaries__write_value(UnicodeData_lookup, name, (void *) ulv);
	}

}
#line 223 "inform7/values-module/Chapter 3/Unicode Literals.w"
;
	}
	DISCARD_TEXT(category)
}

#line 326 "inform7/values-module/Chapter 3/Unicode Literals.w"
int UnicodeLiterals__parse(text_stream *N) {
	if ((Str__get_at(N, 0) == 'U') && (Str__get_at(N, 1) == '+')) {
		int pos = 2;
		int t = 0;
		while (Str__get_at(N, pos)) {
			if (pos > 7) return -1;
			inchar32_t c = Str__get_at(N, pos), d = 0;
			if ((c >= '0') && (c <= '9')) d = c - '0';
			else if ((c >= 'a') && (c <= 'f')) d = c - 'a' + 10;
			else if ((c >= 'A') && (c <= 'F')) d = c - 'A' + 10;
			else return -1;
			if (d >= 16) return -1;
			t = t*16 + (int) d;
			pos++;
		}
		return t;
	} else if ((Str__len(N) == 3) && (Str__get_at(N, 0) == '"') && (Str__get_at(N, 2) == '"')) {
		return (int) Str__get_at(N, 1);
	} else {
		UnicodeLiterals__ensure_data();
		if (Dictionaries__find(UnicodeData_lookup, N)) {
			unicode_lookup_value *ulv = Dictionaries__read_value(UnicodeData_lookup, N);
			return ulv->code_point;
		}
	}
	return -1;
}

#line 358 "inform7/values-module/Chapter 3/Unicode Literals.w"
int UnicodeLiterals__tolower(int C) {
	unicode_point *up = UnicodeLiterals__code_point(C);
	int D = up->tolower;
	if (D >= 0) return D;
	return C;
}
int UnicodeLiterals__toupper(int C) {
	unicode_point *up = UnicodeLiterals__code_point(C);
	int D = up->toupper;
	if (D >= 0) return D;
	return C;
}
int UnicodeLiterals__totitle(int C) {
	unicode_point *up = UnicodeLiterals__code_point(C);
	int D = up->totitle;
	if (D >= 0) return D;
	return C;
}
int UnicodeLiterals__category(int C) {
	unicode_point *up = UnicodeLiterals__code_point(C);
	return up->category;
}

#line 32 "inform7/values-module/Chapter 3/Transcoding Text.w"
void TranscodeText__from_wide_string(OUTPUT_STREAM, inchar32_t *p, int options) {
	int i, from = 0, to = Wide__len(p), esc_digit = FALSE;
	if ((options & CT_DEQUOTE) && (p[0] == '"') && (p[to-1] == '"')) {
		from++; to--;
	}
	if (options & CT_RAW) {
		for (i=from; i<to; i++) {
			if ((i == from) && (options & CT_CAPITALISE))
				PUT(Characters__toupper(p[i]));
			else
				PUT(p[i]);
		}
	} else {
		for (i=from; i<to; i++) {
			switch(p[i]) {
				case '\n':
					if (options & CT_BOX_QUOTATION) WRITE("\n");
					else WRITE(" ");
					break;
				case '\t':
					if (options & CT_BOX_QUOTATION) WRITE("\n");
					else WRITE(" ");
					break;
				case NEWLINE_IN_STRING:
					if (options & CT_BOX_QUOTATION) WRITE("\n");
					else WRITE("^"); break;
				case '"': WRITE("~"); break;
				case '@':
					if (options & CT_FOR_ARRAY) WRITE("@{40}");
					else { WRITE("@@64"); esc_digit = TRUE; continue; }
					break;
				case '^':
					if (options & CT_BOX_QUOTATION) WRITE("^");
					else if (options & CT_FOR_ARRAY) WRITE("@{5E}");
					else { WRITE("@@94"); esc_digit = TRUE; continue; }
					break;
				case '~':
					if (options & CT_FOR_ARRAY) WRITE("@{7E}");
					else { WRITE("@@126"); esc_digit = TRUE; continue; }
					break;
				case '\\': WRITE("@{5C}"); break;
				case '\'':
					if (options & CT_EXPAND_APOSTROPHES)
						
{
#line 162 "inform7/values-module/Chapter 3/Transcoding Text.w"
	if ((i==from) && (p[i+1] == 's') && ((to == 3) || (p[i+2] == ' ')))
		WRITE("'"); 
	else if ((i>0) && (p[i+1]) &&
		(Characters__isalphabetic(p[i-1])) &&
		(Characters__isalphabetic(p[i+1])))
		WRITE("'"); 
	else {
		WRITE("~"); 
	}

}
#line 75 "inform7/values-module/Chapter 3/Transcoding Text.w"

					else WRITE("'");
					break;
				case '[':
					if ((options & CT_RECOGNISE_APOSTROPHE_SUBSTITUTION) &&
						(p[i+1] == '\'') && (p[i+2] == ']')) { i += 2; WRITE("'"); }
					else if (options & CT_RECOGNISE_UNICODE_SUBSTITUTION) {
						int n = TranscodeText__expand_unisub(OUT, p, i);
						if (n == -1) WRITE("["); else i = n;
					} else WRITE("[");
					break;
				default:
					if ((i==from) && (options & CT_CAPITALISE))
						WRITE("%c", Characters__toupper(p[i]));
					else if ((esc_digit) && (Characters__isdigit(p[i])))
						WRITE("@{%02x}", p[i]);
					else
						WRITE("%c", p[i]);
					break;
			}
			esc_digit = FALSE;
		}
	}
}

#line 104 "inform7/values-module/Chapter 3/Transcoding Text.w"
void TranscodeText__from_wide_string_for_emission(OUTPUT_STREAM, inchar32_t *p) {
	int i, from = 0, to = Wide__len(p);
	if ((p[0] == '"') && (p[to-1] == '"')) {
		from++; to--;
	}
	for (i=from; i<to; i++) {
		switch(p[i]) {
			case '\n':
				WRITE(" ");
				break;
			case '\t':
				WRITE(" ");
				break;
			case NEWLINE_IN_STRING:
				WRITE("\n");
				break;
			case '\'':
				
{
#line 173 "inform7/values-module/Chapter 3/Transcoding Text.w"
	if ((i==from) && (p[i+1] == 's') && ((to == 3) || (p[i+2] == ' ')))
		WRITE("'"); 
	else if ((i>0) && (p[i+1]) &&
		(Characters__isalphabetic(p[i-1])) &&
		(Characters__isalphabetic(p[i+1])))
		WRITE("'"); 
	else {
		WRITE("\""); 
	}

}
#line 121 "inform7/values-module/Chapter 3/Transcoding Text.w"

				break;
			default:
				WRITE("%c", p[i]);
				break;
		}
	}
}

#line 133 "inform7/values-module/Chapter 3/Transcoding Text.w"
void TranscodeText__bq_from_wide_string(OUTPUT_STREAM, inchar32_t *p) {
	int i, from = 0, to = Wide__len(p), esc_digit = FALSE;
	if ((p[0] == '"') && (p[to-1] == '"')) {
		from++; to--;
	}
	for (i=from; i<to; i++) {
		switch(p[i]) {
			case '[': {
				int n = TranscodeText__expand_unisub(OUT, p, i);
				if (n == -1) WRITE("["); else i = n;
				break;
			}
			default:
				if ((esc_digit) && (Characters__isdigit(p[i])))
					WRITE("@{%02x}", p[i]);
				else
					WRITE("%c", p[i]);
				break;
		}
		esc_digit = FALSE;
	}
}

#line 187 "inform7/values-module/Chapter 3/Transcoding Text.w"
void TranscodeText__from_stream(OUTPUT_STREAM, text_stream *p, int options) {
	int i, from = 0, to = Str__len(p), esc_digit = FALSE;
	if ((options & CT_DEQUOTE) && (Str__get_at(p, from) == '"') && (Str__get_at(p, to-1) == '"')) {
		from++; to--;
	}
	if (options & CT_RAW) {
		for (i=from; i<to; i++) {
			inchar32_t c = Str__get_at(p, i);
			if ((i == from) && (options & CT_CAPITALISE))
				WRITE("%c", (int) Characters__toupper(c));
			else
				WRITE("%c", (int) c);
		}
	} else {
		for (i=from; i<to; i++) {
			inchar32_t c = Str__get_at(p, i);
			switch(c) {
				case '\n':
					if (options & CT_BOX_QUOTATION) WRITE("\"\n\"");
					else WRITE(" ");
					break;
				case '\t':
					if (options & CT_BOX_QUOTATION) WRITE("\"\n\"");
					else WRITE(" ");
					break;
				case NEWLINE_IN_STRING:
					if (options & CT_BOX_QUOTATION) WRITE("\"\n\"");
					else WRITE("^"); break;
				case '"':
					if (options & CT_I6) WRITE("~");
					else WRITE("%c", (int) c);
					break;
				case '@':
					if (options & CT_I6) {
						if (options & CT_FOR_ARRAY) WRITE("@{40}");
						else { WRITE("@@64"); esc_digit = TRUE; continue; }
					} else WRITE("%c", (int) c);
					break;
				case '^':
					if (options & CT_I6) {
						if (options & CT_BOX_QUOTATION) WRITE("\"\n\"");
						else if (options & CT_FOR_ARRAY) WRITE("@{5E}");
						else { WRITE("@@94"); esc_digit = TRUE; continue; }
					} else WRITE("%c", (int) c);
					break;
				case '~':
					if (options & CT_I6) {
						if (options & CT_FOR_ARRAY) WRITE("@{7E}");
						else { WRITE("@@126"); esc_digit = TRUE; continue; }
					} else WRITE("%c", (int) c);
					break;
				case '\\':
					if (options & CT_I6) {
						WRITE("@{5C}");
					} else WRITE("%c", (int) c);
					break;
				case '\'':
					if (options & CT_EXPAND_APOSTROPHES)
						
{
#line 277 "inform7/values-module/Chapter 3/Transcoding Text.w"
	if ((i==from) && (Str__get_at(p, i+1) == 's') &&
		((to == 3) || (Str__get_at(p, i+2) == ' ')))
		WRITE("'"); 
	else if ((i>0) && (Str__get_at(p, i+1)) &&
		(Characters__isalphabetic(Str__get_at(p, i-1))) &&
		(Characters__isalphabetic(Str__get_at(p, i+1))))
		WRITE("'"); 
	else {
		if (options & CT_I6) WRITE("~"); 
		else WRITE("\"");
	}

}
#line 245 "inform7/values-module/Chapter 3/Transcoding Text.w"

					else WRITE("'");
					break;
				case '[':
					if ((options & CT_RECOGNISE_APOSTROPHE_SUBSTITUTION) &&
						(Str__get_at(p, i+1) == '\'') && (Str__get_at(p, i+2) == ']')) {
							i += 2; WRITE("'");
					} else if (options & CT_RECOGNISE_UNICODE_SUBSTITUTION) {
						int n = TranscodeText__expand_unisub_S(OUT, p, i);
						if (n == -1) WRITE("["); else i = n;
					} else WRITE("[");
					break;
				default:
					if ((i==from) && (options & CT_CAPITALISE))
						WRITE("%c", (int) Characters__toupper(c));
					else if ((esc_digit) && (Characters__isdigit(c)))
						WRITE("@{%02x}", (int) c);
					else
						WRITE("%c", (int) c);
					break;
			}
			esc_digit = FALSE;
		}
	}
}

#line 294 "inform7/values-module/Chapter 3/Transcoding Text.w"
int TranscodeText__expand_unisub(OUTPUT_STREAM, inchar32_t *p, int i) {
	if ((p[i+1] == 'u') && (p[i+2] == 'n') && (p[i+3] == 'i') && (p[i+4] == 'c')
		&& (p[i+5] == 'o') && (p[i+6] == 'd') && (p[i+7] == 'e') && (p[i+8] == ' ')) {
		TEMPORARY_TEXT(substitution_buffer)
		int j = i+9;
		while (p[j] == ' ') j++;
		while ((p[j]) && (p[j] != ']'))
			PUT_TO(substitution_buffer, p[j++]);
		if (p[j] == ']') {
			wording XW = Feeds__feed_text(substitution_buffer);
			if (Preform__parse_nt_against_word_range(s_unicode_character_NTM, XW, NULL, NULL) == FALSE) return -1;
			PUT((inchar32_t) Rvalues__to_Unicode_point(most_recent_result_p));
			return j;
		} else return -1;
	} else return -1;
}

#line 311 "inform7/values-module/Chapter 3/Transcoding Text.w"
int TranscodeText__expand_unisub_S(OUTPUT_STREAM, text_stream *p, int i) {
	if (Str__includes_wide_string_at(p, U"unicode ", i+1)) {
		TEMPORARY_TEXT(substitution_buffer)
		int j = i+9;
		while (Str__get_at(p, j) == ' ') j++;
		while ((Str__get_at(p, j)) && (Str__get_at(p, j) != ']'))
			PUT_TO(substitution_buffer, Str__get_at(p, j++));
		if (Str__get_at(p, j) == ']') {
			wording XW = Feeds__feed_text(substitution_buffer);
			if (Preform__parse_nt_against_word_range(s_unicode_character_NTM, XW, NULL, NULL) == FALSE) return -1;
			PUT((inchar32_t) Rvalues__to_Unicode_point(most_recent_result_p));
			return j;
		} else return -1;
	} else return -1;
}

#line 330 "inform7/values-module/Chapter 3/Transcoding Text.w"
void TranscodeText__from_text_with_options(OUTPUT_STREAM, wording W, int opts, int raw) {
	LOOP_THROUGH_WORDING(j, W) {
		inchar32_t *p;
		if (raw) p = Lexer__word_raw_text(j); else p = Lexer__word_text(j);
		TranscodeText__from_wide_string(OUT, p, opts);
		if (j<Wordings__last_wn(W)) WRITE(" ");
	}
}

#line 342 "inform7/values-module/Chapter 3/Transcoding Text.w"
void TranscodeText__comment(OUTPUT_STREAM, wording W) {
	TranscodeText__from_text_with_options(OUT, W, 0, FALSE);
}

#line 346 "inform7/values-module/Chapter 3/Transcoding Text.w"
void TranscodeText__from_text(OUTPUT_STREAM, wording W) {
	TranscodeText__from_text_with_options(OUT, W, 0, TRUE);
}

#line 350 "inform7/values-module/Chapter 3/Transcoding Text.w"
int s_literal_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 20 "inform7/values-module/Chapter 3/Literal Lists.w"
		case 0: *XP = Lists__at(Lists__empty_literal(Wordings__last_word(W)), W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 21 "inform7/values-module/Chapter 3/Literal Lists.w"
		case 1: *XP = Lists__at(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 23 "inform7/values-module/Chapter 3/Literal Lists.w"
int list_conts_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 24 "inform7/values-module/Chapter 3/Literal Lists.w"
		case 0: *X = 0;*XP = Lists__add(RP[1], RP[2], W, R[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 25 "inform7/values-module/Chapter 3/Literal Lists.w"
		case 1: *X = 0;*XP = Lists__add(RP[1], Lists__empty_literal(W), W, R[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 27 "inform7/values-module/Chapter 3/Literal Lists.w"
int list_entry_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 28 "inform7/values-module/Chapter 3/Literal Lists.w"
		case 0: *X = FALSE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 29 "inform7/values-module/Chapter 3/Literal Lists.w"
		case 1: *X = TRUE;*XP = Specifications__new_UNKNOWN(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 34 "inform7/values-module/Chapter 3/Literal Lists.w"
parse_node *Lists__at(literal_list *L, wording W) {
	return Rvalues__from_wording_of_list(Lists__kind_of_ll(L, FALSE), W);
}

#line 72 "inform7/values-module/Chapter 3/Literal Lists.w"
literal_list *Lists__empty_literal(wording W) {
	literal_list *ll = Lists__find_literal(Wordings__first_wn(W));
	if (ll == NULL) ll = CREATE(literal_list);
	ll->unbraced_text = W; ll->entry_kind = K_nil;
	ll->listed_within_code = FALSE;
	ll->kinds_known_to_be_inconsistent = FALSE;
	ll->ll_iname = NULL;
	ll->first_llist_entry = NULL;
	ll->explicitly_cast = FALSE;
	ll->list_text = NULL;
	ll->ll_package = Emit__current_enclosure();
	TheHeap__ensure_basic_heap_present();
	return ll;
}

#line 95 "inform7/values-module/Chapter 3/Literal Lists.w"
literal_list *Lists__find_literal(int incipit) {
	literal_list *ll;
	LOOP_OVER(ll, literal_list)
		if (Wordings__first_wn(ll->unbraced_text) == incipit)
			return ll;
	return NULL;
}

#line 108 "inform7/values-module/Chapter 3/Literal Lists.w"
literal_list *Lists__add(parse_node *spec, literal_list *ll, wording W, int bad) {
	llist_entry *lle = CREATE(llist_entry);
	lle->next_llist_entry = ll->first_llist_entry;
	ll->first_llist_entry = lle;
	lle->llist_entry_value = spec;
	literal_list *ll2 = Lists__find_literal(Wordings__first_wn(W));
	if (ll2) ll = ll2;
	ll->unbraced_text = W;
	if (bad) ll->kinds_known_to_be_inconsistent = TRUE;
	return ll;
}

#line 127 "inform7/values-module/Chapter 3/Literal Lists.w"
kind *Lists__kind_of_ll(literal_list *ll, int issue_problems) {
	if (ll->explicitly_cast) return Kinds__unary_con(CON_list_of, ll->entry_kind);
	parse_node *cs = current_sentence;
	if (issue_problems) {
		if (ll->list_text == NULL)
			ll->list_text = Diagrams__new_UNPARSED_NOUN(ll->unbraced_text);
		current_sentence = ll->list_text;
	}
	kind *K = K_nil;
	llist_entry *lle;
	for (lle = ll->first_llist_entry; lle; lle = lle->next_llist_entry) {
		parse_node *spec = lle->llist_entry_value;
		if (!Node__is(spec, UNKNOWN_NT)) {
			if (AConditions__is_action_TEST_VALUE(spec))
				Dash__check_value_silently(spec, K_stored_action);
			else
				Dash__check_value_silently(spec, NULL);
		}
		spec = NonlocalVariables__substitute_constants(spec);
		kind *E = NULL;
		
{
#line 158 "inform7/values-module/Chapter 3/Literal Lists.w"
	if (Node__is(spec, UNKNOWN_NT)) {
		if (issue_problems) 
{
#line 191 "inform7/values-module/Chapter 3/Literal Lists.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(spec));
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_BadConstantListEntry));
	Problems__issue_problem_segment(
		"The constant list %1 contains an entry '%2' which isn't any "
		"form of constant I'm able to read.");
	Problems__issue_problem_segment(
		"%PNote that lists have to be written with spaces after commas, "
		"so I like '{2, 4}' but not '{2,4}', for instance.");
	Problems__issue_problem_end();

}
#line 159 "inform7/values-module/Chapter 3/Literal Lists.w"
;
		ll->kinds_known_to_be_inconsistent = TRUE;
		E = K;
	} else if ((Node__is(spec, CONSTANT_NT) == FALSE) &&
		(Lvalues__is_constant_NONLOCAL_VARIABLE(spec) == FALSE)) {
		if (issue_problems) 
{
#line 204 "inform7/values-module/Chapter 3/Literal Lists.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(spec));
	Problems__quote_spec(3, spec);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_NonconstantConstantListEntry));
	Problems__issue_problem_segment(
		"The constant list %1 contains an entry '%2' which does make sense, "
		"but isn't a constant (it's %3). Only constants can appear as entries in "
		"constant lists, i.e., in lists written in braces '{' and '}'.");
	Problems__issue_problem_end();

}
#line 164 "inform7/values-module/Chapter 3/Literal Lists.w"
;
		ll->kinds_known_to_be_inconsistent = TRUE;
		E = K;
	} else {
		E = Specifications__to_kind(spec);
		if (E == NULL) {
			if (issue_problems) 
{
#line 191 "inform7/values-module/Chapter 3/Literal Lists.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(spec));
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_BadConstantListEntry));
	Problems__issue_problem_segment(
		"The constant list %1 contains an entry '%2' which isn't any "
		"form of constant I'm able to read.");
	Problems__issue_problem_segment(
		"%PNote that lists have to be written with spaces after commas, "
		"so I like '{2, 4}' but not '{2,4}', for instance.");
	Problems__issue_problem_end();

}
#line 170 "inform7/values-module/Chapter 3/Literal Lists.w"
;
			ll->kinds_known_to_be_inconsistent = TRUE;
		}
	}

}
#line 147 "inform7/values-module/Chapter 3/Literal Lists.w"
;
		if (Kinds__eq(K, K_nil)) K = E;
		else 
{
#line 181 "inform7/values-module/Chapter 3/Literal Lists.w"
	kind *previous_K = K;
	K = Latticework__join(E, K);
	if (Kinds__get_construct(K) != CON_phrase)
		if (Kinds__Behaviour__definite(K) == FALSE) {
			if (issue_problems) 
{
#line 216 "inform7/values-module/Chapter 3/Literal Lists.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(spec));
	Problems__quote_kind(3, E);
	Problems__quote_kind(4, previous_K);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_IncompatibleConstantListEntry));
	Problems__issue_problem_segment(
		"The constant list %1 contains an entry '%2' whose kind is '%3', but "
		"that's not compatible with the kind I had established from looking at "
		"earlier entries ('%4').");
	Problems__issue_problem_end();

}
#line 185 "inform7/values-module/Chapter 3/Literal Lists.w"
;
			ll->kinds_known_to_be_inconsistent = TRUE;
			break;
		}

}
#line 149 "inform7/values-module/Chapter 3/Literal Lists.w"
;
	}
	if (ll->kinds_known_to_be_inconsistent) K = K_nil;
	ll->entry_kind = K;
	current_sentence = cs;
	return Kinds__unary_con(CON_list_of, K);
}

#line 233 "inform7/values-module/Chapter 3/Literal Lists.w"
kind *Lists__kind_of_list_at(wording W) {
	int incipit = Wordings__first_wn(W);
	literal_list *ll = Lists__find_literal(incipit+1);
	if (ll) return Lists__kind_of_ll(ll, FALSE);
	return NULL;
}

#line 240 "inform7/values-module/Chapter 3/Literal Lists.w"
void Lists__check_one(wording W) {
	int incipit = Wordings__first_wn(W);
	literal_list *ll = Lists__find_literal(incipit+1);
	if (ll) Lists__kind_of_ll(ll, TRUE);
}

#line 250 "inform7/values-module/Chapter 3/Literal Lists.w"
void Lists__set_kind_of_list_at(wording W, kind *K) {
	if (Kinds__get_construct(K) != CON_list_of) internal_error("not a list kind");
	int incipit = Wordings__first_wn(W);
	literal_list *ll = Lists__find_literal(incipit+1);
	if (ll) ll->entry_kind = Kinds__unary_construction_material(K);
	else internal_error("no list appears at this point");
	ll->explicitly_cast = TRUE;
}

#line 259 "inform7/values-module/Chapter 3/Literal Lists.w"
int Lists__length_of_ll(wording W) {
	int incipit = Wordings__first_wn(W);
	literal_list *ll = Lists__find_literal(incipit+1);
	if (ll == NULL) internal_error("no list appears at this point");
	int count = 0;
	llist_entry *lle;
	for (lle = ll->first_llist_entry; lle; lle = lle->next_llist_entry)
		count++;
	return count;
}

#line 270 "inform7/values-module/Chapter 3/Literal Lists.w"
int s_plain_text_NTMR(wording W, int *X, void **XP) {

#line 12 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	*XP = Specifications__new_UNKNOWN(W);;
	return TRUE;
}

#line 16 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_plain_text_with_equals_NTMR(wording W, int *X, void **XP) {

#line 23 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	LOOP_THROUGH_WORDING(i, W) {
		inchar32_t *p = Lexer__word_raw_text(i);
		for (int j=0; p[j]; j++)
			if (p[j] == '=') {
				*XP = Specifications__new_UNKNOWN(W);;
				return TRUE;
			}
	}
	return FALSE;;
}

#line 34 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_value_NTMR(wording W, int *X, void **XP) {

#line 47 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	parse_node *spec = PreformCache__parse(W, 0, s_value_uncached_NTM);
	if (Node__is(spec, UNKNOWN_NT)) { return FALSE;; }
	*XP = spec;;
	return TRUE;
}

#line 53 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_condition_NTMR(wording W, int *X, void **XP) {

#line 59 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	LocalVariables__make_necessary_callings(W);
	parse_node *spec = PreformCache__parse(W, 1, s_condition_uncached_NTM);
	if (Node__is(spec, UNKNOWN_NT)) { return FALSE;; }
	*XP = spec;;
	return TRUE;
}

#line 66 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_non_action_condition_NTMR(wording W, int *X, void **XP) {

#line 71 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	LocalVariables__make_necessary_callings(W);
	#ifdef IF_MODULE
	int old_state = ParseActionPatterns__enter_mode(SUPPRESS_AP_PARSING);
	#endif
	parse_node *spec = PreformCache__parse(W, 2, s_condition_uncached_NTM);
	#ifdef IF_MODULE
	ParseActionPatterns__restore_mode(old_state);
	#endif
	if (Node__is(spec, UNKNOWN_NT)) { return FALSE;; }
	*XP = spec;;
	return TRUE;
}

#line 84 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_type_expression_NTMR(wording W, int *X, void **XP) {

#line 90 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	parse_node *spec = PreformCache__parse(W, 3, s_type_expression_uncached_NTM);
	if (Node__is(spec, UNKNOWN_NT)) { return FALSE;; }
	*XP = spec;;
	return TRUE;
}

#line 96 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_descriptive_type_expression_NTMR(wording W, int *X, void **XP) {

#line 106 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	parse_node *spec =
		PreformCache__parse(W, 4, s_descriptive_type_expression_uncached_NTM);
	if (Node__is(spec, UNKNOWN_NT)) { return FALSE;; }
	*XP = spec;;
	return TRUE;
}

#line 113 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_phrase_token_type_NTMR(wording W, int *X, void **XP) {

#line 119 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	int s = kind_parsing_mode;
	kind_parsing_mode = PHRASE_TOKEN_KIND_PARSING;
	int t = Preform__parse_nt_against_word_range(s_descriptive_type_expression_NTM, W, NULL, NULL);
	kind_parsing_mode = s;
	if (t) { *X = most_recent_result;*XP = most_recent_result_p;; return TRUE; }
	return FALSE;;
}

#line 127 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_type_expression_or_value_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 133 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 134 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 145 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
void SParser__parse_void_phrase(parse_node *p) {
	SParser__parse_phrase_inner(p, FALSE);
}
void SParser__parse_say_term(parse_node *p) {
	SParser__parse_phrase_inner(p, TRUE);
}
void SParser__parse_phrase_inner(parse_node *p, int as_say_term) {
	if (p == NULL) internal_error("no node to parse");
	p->down = NULL;
	if (Wordings__nonempty(Node__get_text(p))) {
		parse_node *results = NULL;
		if ((as_say_term == FALSE) && (Preform__parse_nt_against_word_range(s_command_NTM, Node__get_text(p), NULL, NULL))) results = most_recent_result_p;
		if ((as_say_term) && (Preform__parse_nt_against_word_range(s_say_command_NTM, Node__get_text(p), NULL, NULL))) results = most_recent_result_p;
		if ((results) && (results->down)) p->down = results->down->down;
	}
}

#line 162 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_explicit_action_NTMR(wording W, int *X, void **XP) {

#line 167 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	#ifdef IF_MODULE
	parse_node *S = NULL;
	int saved = ParseActionPatterns__enter_mode(PERMIT_TRYING_OMISSION);
	if (Preform__parse_nt_against_word_range(s_condition_uncached_NTM, W, NULL, NULL)) S = most_recent_result_p;
	ParseActionPatterns__restore_mode(saved);
	if (S) {
		if (Rvalues__is_CONSTANT_of_kind(S, K_stored_action)) {
			*XP = S;;
			return TRUE;
		} else if (AConditions__is_action_TEST_VALUE(S)) {
			*XP = S->down;;
			return TRUE;
		} else {
			return FALSE;;
		}
	}
	#endif
	return FALSE;;
}

#line 187 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_constant_action_NTMR(wording W, int *X, void **XP) {

#line 188 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
	#ifdef IF_MODULE
	parse_node *S = NULL;
	int was = ParseActionPatterns__enter_mode(
		FORBID_NONCONSTANT_ACTION_PARAMETERS + PERMIT_TRYING_OMISSION);
	if (Preform__parse_nt_against_word_range(s_condition_uncached_NTM, W, NULL, NULL)) S = most_recent_result_p;
	ParseActionPatterns__restore_mode(was);
	if (S) {
		if (Rvalues__is_CONSTANT_of_kind(S, K_stored_action)) {
			*XP = S;;
			return TRUE;
		} else if (AConditions__is_action_TEST_VALUE(S)) {
			*XP = S->down;;
			return TRUE;
		} else {
			return FALSE;;
		}
	}
	#endif
	return FALSE;;
}

#line 209 "inform7/values-module/Chapter 4/Enter the S-Parser.w"
int s_constant_value_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 17 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 18 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *XP = Rvalues__new_nothing_object_constant();;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 19 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 20 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 21 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 4: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 22 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 5: 
{
#line 27 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	verb_form *vf = (verb_form *) (RP[1]);
	if (RTVerbs__verb_form_is_instance(vf) == FALSE) {
		Problems__quote_wording(1, W);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NonInstanceVerbForm));
		Problems__issue_problem_segment(
			"'%1' can't be used as a value of the kind 'verb'. In general, forms "
			"such as 'to be' plus a preposition, or auxiliary verbs, are not allowed "
			"in this context, because they aren't really different verbs in the way "
			"that, say, 'the verb carry' or 'the verb enclose' are.");
		Problems__issue_problem_end();
		return FAIL_NONTERMINAL;;
	}
	parse_node *spec = Rvalues__from_verb_form(vf);
	Node__set_text(spec, W);
	*XP = spec;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 23 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 6: 
{
#line 27 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	verb_form *vf = (verb_form *) (RP[1]);
	if (RTVerbs__verb_form_is_instance(vf) == FALSE) {
		Problems__quote_wording(1, W);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NonInstanceVerbForm));
		Problems__issue_problem_segment(
			"'%1' can't be used as a value of the kind 'verb'. In general, forms "
			"such as 'to be' plus a preposition, or auxiliary verbs, are not allowed "
			"in this context, because they aren't really different verbs in the way "
			"that, say, 'the verb carry' or 'the verb enclose' are.");
		Problems__issue_problem_end();
		return FAIL_NONTERMINAL;;
	}
	parse_node *spec = Rvalues__from_verb_form(vf);
	Node__set_text(spec, W);
	*XP = spec;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 24 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 7: 
{
#line 44 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *spec = RP[1];
	Node__set_kind_of_value(spec, K_response);
	Annotations__write_int(spec, response_code_ANNOT, R[2]);
	*XP = spec;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 69 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_miscellaneous_proper_noun_NTMR(wording W, int *X, void **XP) {

#line 61 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = Lexicon__retrieve(MISCELLANEOUS_MC, W);
	if (p) {
		if ((Rvalues__is_CONSTANT_of_kind(p, K_action_name)) ||
			(Rvalues__is_CONSTANT_construction(p, CON_relation)) ||
			(Rvalues__is_CONSTANT_construction(p, CON_rule))) {
			*XP = p;;
			return TRUE;
		}
	}
	p = Lexicon__retrieve(VARIABLE_MC, W);
	if (p) {
		nonlocal_variable *nlv = Lvalues__get_nonlocal_variable_if_any(p);
		if (NonlocalVariables__is_constant(nlv)) {
			*XP = p;;
			return TRUE;
		}
	}

	if ((Vocabulary__disjunction_of_flags(W)) & CONSTANT_VAL_BITMAP) {
		p = Lexicon__retrieve(CONSTANT_VAL_BITMAP, W);
		if (p) {
			*XP = p;;
			return TRUE;
		}
	}
	return FALSE;;
}

#line 89 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_named_constant_NTMR(wording W, int *X, void **XP) {

#line 93 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = Lexicon__retrieve(VARIABLE_MC, W);
	if (p) {
		nonlocal_variable *nlv = Lvalues__get_nonlocal_variable_if_any(p);
		if (NonlocalVariables__is_constant(nlv)) {
			*XP = p;;
			return TRUE;
		}
	}
	return FALSE;;
}

#line 104 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_rulebook_outcome_name_NTMR(wording W, int *X, void **XP) {

#line 110 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = Lexicon__retrieve(MISCELLANEOUS_MC, W);
	if (Rvalues__is_CONSTANT_of_kind(p, K_rulebook_outcome)) {
		*XP = p;;
		return TRUE;
	}
	return FALSE;;
}

#line 118 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_use_option_name_NTMR(wording W, int *X, void **XP) {

#line 119 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = Lexicon__retrieve(MISCELLANEOUS_MC, W);
	if (Rvalues__is_CONSTANT_of_kind(p, K_use_option)) {
		*XP = p;;
		return TRUE;
	}
	return FALSE;;
}

#line 127 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_rule_name_NTMR(wording W, int *X, void **XP) {

#line 128 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = Lexicon__retrieve(MISCELLANEOUS_MC, W);
	if (Rvalues__is_CONSTANT_construction(p, CON_rule)) {
		*XP = p;;
		return TRUE;
	}
	return FALSE;;
}

#line 136 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_table_column_name_NTMR(wording W, int *X, void **XP) {

#line 143 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = Lexicon__retrieve(TABLE_COLUMN_MC, W);
	if (p) {
		*XP = p;;
		return TRUE;
	}
	return FALSE;;
}

#line 151 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int property_name_as_noun_phrase_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 162 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_property_name_NTMR(wording W, int *X, void **XP) {

#line 163 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = Lexicon__retrieve(PROPERTY_MC, W);
	if (p) {
		if (Preform__parse_nt_against_word_range(property_name_as_noun_phrase_NTM, W, NULL, NULL))
			Annotations__write_int(p, property_name_used_as_noun_ANNOT, TRUE);
		else
			Annotations__write_int(p, property_name_used_as_noun_ANNOT, FALSE);
		*XP = p;;
		return TRUE;
	}
	return FALSE;;
}

#line 175 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_adjective_list_as_desc_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 197 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *XP = SPDesc__add_adjlist(Descriptions__from_proposition(NULL, W), RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 209 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_adjective_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 258 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = 0;*XP = SPDesc__make_adjlist(SPDesc__negate_adjlist(RP[2]), W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 259 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *X = 0;*XP = SPDesc__make_adjlist(RP[2], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 260 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 2: *X = 0;*XP = SPDesc__make_adjlist(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 262 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_adjective_list_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 263 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = 0;*XP = SPDesc__negate_adjlist(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 264 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *X = 0;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 265 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 2: *X = 0;*XP = SPDesc__join_adjlist(SPDesc__negate_adjlist(RP[1]), RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 266 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 3: *X = 0;*XP = SPDesc__join_adjlist(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 281 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_adjective_NTMR(wording W, int *X, void **XP) {

#line 273 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = Lexicon__retrieve_longest_initial_segment(ADJECTIVE_MC, W);
	if (p) {
		parse_node *a = Descriptions__from_proposition(NULL, W);
		unary_predicate *ale = AdjectivalPredicates__new_up(
			RETRIEVE_POINTER_adjective(Lexicon__get_data(Node__get_meaning(p))),
				TRUE);
		Descriptions__add_to_adjective_list(ale, a);
		int sc = Node__get_score(p);
		if (sc == 0) internal_error("Length-scored maximal parse with length 0");
		*XP = a;;
		return Wordings__first_wn(W) + sc - 1;
	}
	return FALSE;;
}

#line 289 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
parse_node *SPDesc__join_adjlist(parse_node *A, parse_node *B) {
	unary_predicate *au;
	pcalc_prop *au_prop = NULL;
	LOOP_THROUGH_ADJECTIVE_LIST(au, au_prop, B)
		Descriptions__add_to_adjective_list(UnaryPredicates__copy(au), A);
	return A;
}

#line 297 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
parse_node *SPDesc__join_adjlist_w(parse_node *A, parse_node *B) {
	unary_predicate *au;
	pcalc_prop *au_prop = NULL;
	LOOP_THROUGH_ADJECTIVE_LIST(au, au_prop, B)
		Descriptions__add_to_adjective_list_w(UnaryPredicates__copy(au), A);
	return A;
}

#line 305 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
parse_node *SPDesc__make_adjlist(parse_node *A, wording W) {
	Node__set_text(A, W);
	return A;
}

#line 310 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
parse_node *SPDesc__negate_adjlist(parse_node *A) {
	unary_predicate *au;
	pcalc_prop *au_prop = NULL;
	LOOP_THROUGH_ADJECTIVE_LIST(au, au_prop, A)
		AdjectivalPredicates__flip_parity(au);
	return A;
}

#line 319 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
parse_node *SPDesc__add_adjlist(parse_node *spec, parse_node *adjlist) {
	if (adjlist) {
		instance *I = Rvalues__to_object_instance(spec);
		if (I) spec = Descriptions__from_instance(I, Node__get_text(spec));
		SPDesc__join_adjlist(spec, adjlist);
	}
	return spec;
}

#line 328 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
parse_node *SPDesc__add_adjlist_w(parse_node *spec, parse_node *adjlist) {
	if (adjlist) {
		instance *I = Rvalues__to_object_instance(spec);
		if (I) spec = Descriptions__from_instance(I, Node__get_text(spec));
		SPDesc__join_adjlist_w(spec, adjlist);
	}
	return spec;
}

#line 340 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int SPDesc__adjlist_applies_to_kind(parse_node *A, kind *K) {
	unary_predicate *au;
	pcalc_prop *au_prop = NULL;
	LOOP_THROUGH_ADJECTIVE_LIST(au, au_prop, A) {
		adjective *aph = AdjectivalPredicates__to_adjective(au);
		if (AdjectiveAmbiguity__can_be_applied_to(aph, K) == FALSE) return FALSE;
	}
	return TRUE;
}

#line 355 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
kind *s_adj_domain = NULL;

#line 360 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
parse_node *PM_DefiniteCommonNoun_issued_at = NULL;
parse_node *PM_SpecificCalling_issued_at = NULL;
parse_node *PM_PastSubordinate_issued_at = NULL;

#line 364 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_qualifiable_noun_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 379 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *XP = Specifications__from_kind(RP[1]);; s_adj_domain = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 380 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *XP = RP[1];; s_adj_domain = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 382 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_qualifiable_common_noun_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 383 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *XP = Specifications__from_kind(RP[1]);; s_adj_domain = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 385 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_qualifiable_proper_noun_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 386 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *XP = RP[1];; s_adj_domain = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 398 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_applicable_adjective_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 397 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *XP = RP[1];; 
{
#line 400 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	if ((s_adj_domain) &&
		(SPDesc__adjlist_applies_to_kind(RP[1], s_adj_domain) == FALSE))
			return FALSE;

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 417 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_description_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 445 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 446 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 448 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_desc_uncomposite_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 449 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 451 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_desc_uncomposite_inner_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 452 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: 
{
#line 519 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = RP[1];
	parse_node *c = RP[2];

	if (Node__is(p, CONSTANT_NT)) {
		if (PM_SpecificCalling_issued_at != current_sentence) {
			PM_SpecificCalling_issued_at = current_sentence;
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_SpecificCalling),
				"a 'called' name can only be given to something "
				"which is described vaguely",
				"and can't be given to a definite object or value. "
				"So 'if a thing (called the gadget) is carried' is "
				"allowed, but 'if the X-Ray Zapper (called the gadget) "
				"is carried' isn't allowed - if it's the X-Ray Zapper, "
				"then call it that.");
		}
	} else if (Specifications__is_description(p)) {
		if (Frames__current_stack_frame()) {
			wording C = Node__get_text(c);
			Descriptions__attach_calling(p, C);
			kind *K = Specifications__to_kind(p);
			LocalVariables__ensure_calling(C, K);
		}
	} else {
		return FAIL_NONTERMINAL;;
	}
	*XP = p;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 453 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 455 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_desc_uncalled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 456 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: 
{
#line 552 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = RP[2];
	parse_node *annotation = RP[1];
	quantifier *quant = Node__get_quant(annotation);
	if (quant) {
		if (Specifications__is_description(p)) {
			Descriptions__quantify(p,
				quant, Annotations__read_int(annotation, quantification_parameter_ANNOT));
		} else if (!((quant == exists_quantifier) && (Node__is(p, CONSTANT_NT)))) {
			return FAIL_NONTERMINAL;;
		}
	}
	*XP = p;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 457 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 458 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 2: 
{
#line 510 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	*XP = SPDesc__add_adjlist_w(RP[1], RP[2]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 459 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 3: *X = R[3];*XP = RP[3];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 460 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 4: 
{
#line 566 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	if ((PM_DefiniteCommonNoun_issued_at != current_sentence) ||
		(PM_DefiniteCommonNoun_issued_at == NULL)) {
		PM_DefiniteCommonNoun_issued_at = current_sentence;
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_DefiniteCommonNoun));
		Problems__issue_problem_segment(
			"In %1, I'm not able to understand what specific thing is meant "
			"by the phrase '%2'. You use the definite article 'the', which "
			"suggests you have a particular thing in mind, but then you go "
			"on to refer to a kind rather than something definite. Quite "
			"likely a human reading this sentence would find it obvious what "
			"you mean, but I don't. %P"
			"This often arises when writing something like: 'Instead of "
			"opening a door when the door is closed' - where clearly a human "
			"would understand that 'the door' refers to the same one in 'a "
			"door' earlier. I can make sense of this only if you help: for "
			"example, 'Instead of opening a door (called the portal) when "
			"the portal is closed' would work. So would 'Instead of opening "
			"a closed door'; or 'Instead of opening a door which is closed'. "
			"All of these alternatives help me by making clear that only one "
			"door is being talked about.");
		Problems__issue_problem_end();
	}
	*XP = RP[4];;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 461 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 5: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 462 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 6: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 463 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 7: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 465 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_desc_unspecified_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 466 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 467 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: 
{
#line 513 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	*XP = SPDesc__add_adjlist(RP[2], RP[1]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 469 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_common_desc_unspecified_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 470 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 471 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: 
{
#line 513 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	*XP = SPDesc__add_adjlist(RP[2], RP[1]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 473 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_proper_desc_unspecified_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 474 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 475 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: 
{
#line 513 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	*XP = SPDesc__add_adjlist(RP[2], RP[1]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 477 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int if_multiplicitous_NTMR(wording W, int *X, void **XP) {

#line 478 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	if (s_value_uncached_NTM->multiplicitous) return TRUE;
	return FALSE;;
}

#line 482 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_desc_nounless_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 487 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 488 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 490 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_desc_nounless_uncomposite_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 491 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: 
{
#line 519 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = RP[1];
	parse_node *c = RP[2];

	if (Node__is(p, CONSTANT_NT)) {
		if (PM_SpecificCalling_issued_at != current_sentence) {
			PM_SpecificCalling_issued_at = current_sentence;
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_SpecificCalling),
				"a 'called' name can only be given to something "
				"which is described vaguely",
				"and can't be given to a definite object or value. "
				"So 'if a thing (called the gadget) is carried' is "
				"allowed, but 'if the X-Ray Zapper (called the gadget) "
				"is carried' isn't allowed - if it's the X-Ray Zapper, "
				"then call it that.");
		}
	} else if (Specifications__is_description(p)) {
		if (Frames__current_stack_frame()) {
			wording C = Node__get_text(c);
			Descriptions__attach_calling(p, C);
			kind *K = Specifications__to_kind(p);
			LocalVariables__ensure_calling(C, K);
		}
	} else {
		return FAIL_NONTERMINAL;;
	}
	*XP = p;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 492 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 494 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_desc_nounless_uncalled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 495 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: 
{
#line 552 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	parse_node *p = RP[2];
	parse_node *annotation = RP[1];
	quantifier *quant = Node__get_quant(annotation);
	if (quant) {
		if (Specifications__is_description(p)) {
			Descriptions__quantify(p,
				quant, Annotations__read_int(annotation, quantification_parameter_ANNOT));
		} else if (!((quant == exists_quantifier) && (Node__is(p, CONSTANT_NT)))) {
			return FAIL_NONTERMINAL;;
		}
	}
	*XP = p;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 496 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 497 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 2: 
{
#line 510 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	*XP = SPDesc__add_adjlist_w(RP[1], RP[2]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 498 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 3: *X = R[3];*XP = RP[3];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 499 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 4: 
{
#line 566 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	if ((PM_DefiniteCommonNoun_issued_at != current_sentence) ||
		(PM_DefiniteCommonNoun_issued_at == NULL)) {
		PM_DefiniteCommonNoun_issued_at = current_sentence;
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_DefiniteCommonNoun));
		Problems__issue_problem_segment(
			"In %1, I'm not able to understand what specific thing is meant "
			"by the phrase '%2'. You use the definite article 'the', which "
			"suggests you have a particular thing in mind, but then you go "
			"on to refer to a kind rather than something definite. Quite "
			"likely a human reading this sentence would find it obvious what "
			"you mean, but I don't. %P"
			"This often arises when writing something like: 'Instead of "
			"opening a door when the door is closed' - where clearly a human "
			"would understand that 'the door' refers to the same one in 'a "
			"door' earlier. I can make sense of this only if you help: for "
			"example, 'Instead of opening a door (called the portal) when "
			"the portal is closed' would work. So would 'Instead of opening "
			"a closed door'; or 'Instead of opening a door which is closed'. "
			"All of these alternatives help me by making clear that only one "
			"door is being talked about.");
		Problems__issue_problem_end();
	}
	*XP = RP[4];;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 500 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 5: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 501 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 6: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 502 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 7: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 504 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_desc_nounless_unspecified_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 505 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 506 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: 
{
#line 513 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	*XP = SPDesc__add_adjlist(RP[2], RP[1]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 507 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 2: 
{
#line 516 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	*XP = SPDesc__add_adjlist(Descriptions__from_proposition(NULL, W), RP[1]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 533 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_calling_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 596 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 0: *XP = Node__new_with_words(UNKNOWN_NT, s_calling_name_NTM->range_result[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 597 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
		case 1: *XP = Node__new_with_words(UNKNOWN_NT, s_calling_name_NTM->range_result[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 610 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_specifier_NTMR(wording W, int *X, void **XP) {

#line 609 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	int which_N = -1; quantifier *quantifier_used = NULL;
	int x1 = Quantifiers__parse_against_text(W, &which_N, &quantifier_used);
	if (x1 >= 0) {
		if ((x1<Wordings__last_wn(W)) && (NTI__test_word(x1, article_NTM))) x1++;
		parse_node *qp = Specifications__new_UNKNOWN(Wordings__up_to(W, x1-1));
		Node__set_quant(qp, quantifier_used);
		Annotations__write_int(qp, quantification_parameter_ANNOT, which_N);
		*XP = qp;;
		return x1-1;
	}
	return 0;
}

#line 622 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_specifying_noun_NTMR(wording W, int *X, void **XP) {

#line 629 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
	wording DW = Wordings__first_word(W);
	quantifier *quantifier_used = NULL; kind *some_kind = NULL;
	PluginCalls__parse_composite_NQs(&W, &DW, &quantifier_used, &some_kind);
	if (some_kind) {
		parse_node *p = Descriptions__from_kind(some_kind, TRUE);
		if (quantifier_used) Descriptions__quantify(p, quantifier_used, -1);
		*XP = p;;
		return Wordings__first_wn(W) - 1;
	}
	return 0;
}

#line 641 "inform7/values-module/Chapter 4/Constants and Descriptions.w"
int s_type_expression_uncached_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 63 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 64 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 66 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_type_expression_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 67 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 68 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 69 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 2: *XP = Specifications__from_kind(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 70 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 71 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 4: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 72 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 5: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 73 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 6: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 74 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 7: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 75 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 8: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 95 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_descriptive_type_expression_uncached_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 91 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 92 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 94 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_descriptive_type_expression_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 95 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 96 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 109 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_variable_scope_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 112 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *XP = Specifications__new_new_variable_like(NULL);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 113 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 114 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 116 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_variable_contents_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 117 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *XP = Specifications__new_new_variable_like(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 118 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: 
{
#line 124 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_TypeCantVary));
	Problems__issue_problem_segment(
		"In %1, '%2' is not a kind of value which a variable can safely have, "
		"as it cannot ever vary.");
	Problems__issue_problem_end();
	*XP = Specifications__new_new_variable_like(K_object);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 119 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 2: 
{
#line 124 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_TypeCantVary));
	Problems__issue_problem_segment(
		"In %1, '%2' is not a kind of value which a variable can safely have, "
		"as it cannot ever vary.");
	Problems__issue_problem_end();
	*XP = Specifications__new_new_variable_like(K_object);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 120 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 3: 
{
#line 134 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_TypeUnmaintainable));
	Problems__issue_problem_segment(
		"In %1, '%2' is not a kind of value which a variable can safely have, "
		"as it cannot be guaranteed that the contents will always meet "
		"this criterion.");
	Problems__issue_problem_end();
	*XP = Specifications__new_new_variable_like(K_object);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 121 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 4: 
{
#line 134 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_TypeUnmaintainable));
	Problems__issue_problem_segment(
		"In %1, '%2' is not a kind of value which a variable can safely have, "
		"as it cannot be guaranteed that the contents will always meet "
		"this criterion.");
	Problems__issue_problem_end();
	*XP = Specifications__new_new_variable_like(K_object);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 151 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int let_equation_mode = FALSE;
kind *probable_noun_phrase_context = NULL;

#line 154 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int if_let_equation_mode_NTMR(wording W, int *X, void **XP) {

#line 158 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	if (let_equation_mode) return TRUE;
	return FALSE;;
}

#line 162 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int if_pronoun_present_NTMR(wording W, int *X, void **XP) {

#line 168 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	if (Frames__is_its_enabled(
		Frames__current_stack_frame())) return TRUE;
	return FALSE;;
}

#line 173 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int if_table_column_expected_NTMR(wording W, int *X, void **XP) {

#line 179 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	if (Kinds__get_construct(probable_noun_phrase_context) == CON_table_column)
		return TRUE;
	return FALSE;;
}

#line 184 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int if_property_name_expected_NTMR(wording W, int *X, void **XP) {

#line 185 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	if (Kinds__get_construct(probable_noun_phrase_context) == CON_property)
		return TRUE;
	return FALSE;;
}

#line 190 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_value_uncached_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 236 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 237 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 238 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 2: *XP = SPType__val(RP[2], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 239 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 3: *XP = SPType__val(RP[2], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 240 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 4: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 241 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 5: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 242 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 6: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 243 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 7: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 244 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 8: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 245 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 9: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 246 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 10: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 247 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 11: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 248 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 12: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 249 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 13: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 250 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 14: 
{
#line 303 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	*XP = SPType__val(SPType__p_o_val(RP[1], RP[2]), W);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 251 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 15: 
{
#line 296 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *lvspec =
		Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING,
			LocalVariables__it_variable());
	parse_node *val = SPType__val(lvspec, EMPTY_WORDING);
	*XP = SPType__val(SPType__p_o_val(RP[3], val), W);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 252 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 16: 
{
#line 306 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *val = Lvalues__new_LIST_ENTRY(RP[2], RP[1]);
	*XP = SPType__val(val, W);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 253 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 17: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 254 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 18: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 255 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 19: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 258 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
parse_node *SPType__val(parse_node *v, wording W) {
	Node__set_text(v, W);
	return v;
}

#line 263 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_equation_usage_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 265 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: 
{
#line 270 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	equation *eqn = Equations__new(Node__get_text((parse_node *) RP[2]), TRUE);
	parse_node *eq = Rvalues__from_equation(eqn);
	Equations__set_wherewithal(eqn, Node__get_text((parse_node *) RP[3]));
	Equations__declare_local_variables(eqn);
	Equations__examine(eqn);
	*XP = SPType__val(eq, W);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 266 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: 
{
#line 278 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *p = RP[1];
	if (!(Rvalues__is_CONSTANT_of_kind(p, K_equation))) return FALSE;
	parse_node *eq = p;
	equation *eqn = Rvalues__to_equation(eq);
	EquationSolver__set_usage_notes(eqn, Node__get_text((parse_node *) RP[2]));
	Equations__declare_local_variables(eqn);
	Equations__examine(eqn);
	*XP = SPType__val(eq, W);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 267 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 2: 
{
#line 288 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	equation *eqn = Equations__new(Node__get_text((parse_node *) RP[2]), TRUE);
	parse_node *eq = Rvalues__from_equation(eqn);
	Equations__declare_local_variables(eqn);
	Equations__examine(eqn);
	*XP = SPType__val(eq, W);;


}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 310 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
parse_node *SPType__p_o_val(parse_node *A, parse_node *B) {
	parse_node *pts =
		(Node__get_type(A) == UNKNOWN_NT) ?
			Specifications__new_UNKNOWN(Node__get_text(A)) :
			A;
	parse_node *vts = B;
	parse_node *spec = Lvalues__new_PROPERTY_VALUE(pts, vts);
	wording PW = Node__get_text(A);
	wording VW = Node__get_text(B);
	if ((Wordings__nonempty(PW)) && (Wordings__nonempty(VW))) {
		wording MW = PW;
		if (Wordings__first_wn(MW) > Wordings__first_wn(VW))
			MW = Wordings__from(MW, Wordings__first_wn(VW));
		if (Wordings__last_wn(MW) < Wordings__last_wn(VW))
			MW = Wordings__up_to(MW, Wordings__last_wn(VW));
		Node__set_text(spec, MW);
	}
	return spec;
}

#line 330 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_variable_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 340 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 341 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 342 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 343 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 345 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_nonglobal_variable_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 346 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 347 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 348 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 2: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 350 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_variable_as_value_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 351 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: *XP = SPType__val(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 363 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_local_variable_NTMR(wording W, int *X, void **XP) {

#line 357 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	local_variable *lvar = LocalVariables__parse(Frames__current_stack_frame(), W);
	if (lvar) {
		parse_node *spec = Lvalues__new_LOCAL_VARIABLE(W, lvar);
		*XP = spec;; return TRUE;
	}
	return FALSE;;
}

#line 365 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_stacked_variable_NTMR(wording W, int *X, void **XP) {

#line 369 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	stack_frame *phsf = Frames__current_stack_frame();
	if (phsf == NULL) { return FALSE;; }
	shared_variable *stv = SharedVariables__parse_from_access_list(
		Frames__get_shared_variable_access_list(), W);
	if (stv) {
		parse_node *spec = Lvalues__new_actual_NONLOCAL_VARIABLE(
			SharedVariables__get_variable(stv));
		*XP = spec;; return TRUE;
	}
	return FALSE;;
}

#line 381 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_global_variable_NTMR(wording W, int *X, void **XP) {

#line 385 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *p = Lexicon__retrieve(VARIABLE_MC, W);
	if (p) { *XP = p;; return TRUE; }
	return FALSE;;
}

#line 390 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int property_of_shape_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 402 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
vocabulary_entry *property_word_to_suppress = NULL;

#line 404 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_value_phrase_non_of_NTMR(wording W, int *X, void **XP) {

#line 408 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	W = Articles__remove_the(W);
	vocabulary_entry *suppression = word_to_suppress_in_phrases;
	if (Preform__parse_nt_against_word_range(property_of_shape_NTM, W, NULL, NULL)) {
		if (property_word_to_suppress == NULL)
			property_word_to_suppress = PreformUtilities__word(property_of_shape_NTM, 0);
		word_to_suppress_in_phrases = property_word_to_suppress;
	}
	parse_node *p = Lexicon__retrieve(VALUE_PHRASE_MC, W);
	word_to_suppress_in_phrases = suppression;
	if (p) {
		parse_node *spec = Node__new_with_words(PHRASE_TO_DECIDE_VALUE_NT, W);
		SPCond__add_ilist(spec, p);
		*XP = spec;; return TRUE;
	}
	return FALSE;;
}

#line 425 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_value_phrase_NTMR(wording W, int *X, void **XP) {

#line 426 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	W = Articles__remove_the(W);
	parse_node *p = Lexicon__retrieve(VALUE_PHRASE_MC, W);
	if (p) {
		parse_node *spec = Node__new_with_words(PHRASE_TO_DECIDE_VALUE_NT, W);
		SPCond__add_ilist(spec, p);
		*XP = spec;; return TRUE;
	}
	return FALSE;;
}

#line 436 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_table_reference_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 453 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 0: 
{
#line 460 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *spec = Lvalues__new_TABLE_ENTRY(W);
	spec->down = RP[1];
	if ((LocalVariables__are_we_using_table_lookup() == FALSE) &&
		(problem_count == 0)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NoRowSelected),
			"no row seems to have been chosen at this point",
			"so it doesn't make sense to talk about the entries "
			"within it. (By 'at this point', I mean the point "
			"when the table will have to be looked at. This "
			"might be at another time altogether if we are "
			"storing away instructions for later in a text "
			"substitution, e.g., writing 'now the description "
			"of the player is \"Thoroughly [vanity entry].\";' "
			"- remember that the substitution is acted on "
			"when the text is printed, which could be at any "
			"time, and no row will be chosen then.)");
	}
	*XP = spec;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 454 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 1: 
{
#line 480 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *spec = Lvalues__new_TABLE_ENTRY(W);
	spec->down = SPType__arg(RP[1]);
	spec->down->next = SPType__arg(RP[2]);
	spec->down->next->next = SPType__arg(RP[3]);
	*XP = spec;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 455 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 2: 
{
#line 487 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *spec = Lvalues__new_TABLE_ENTRY(W);
	spec->down = SPType__arg(RP[1]);
	spec->down->next = SPType__arg(RP[2]);
	*XP = spec;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 456 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 3: 
{
#line 493 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *spec = Lvalues__new_TABLE_ENTRY(W);
	spec->down = SPType__arg(RP[1]);
	spec->down->next = SPType__arg(RP[2]);
	spec->down->next->next = SPType__arg(RP[3]);
	spec->down->next->next->next = SPType__arg(RP[4]);
	*XP = spec;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 457 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
		case 4: 
{
#line 501 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
	parse_node *spec = Lvalues__new_TABLE_ENTRY(W);
	spec->down = SPType__arg(RP[1]);
	spec->down->next = SPType__arg(RP[1]);
	spec->down->next->next = SPType__arg(RP[2]);
	spec->down->next->next->next = SPType__arg(RP[3]);
	*XP = spec;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 509 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
parse_node *SPType__arg(parse_node *val) {
	if (val == NULL) return Specifications__new_UNKNOWN(EMPTY_WORDING);
	return Node__duplicate(val);
}

#line 514 "inform7/values-module/Chapter 4/Type Expressions and Values.w"
int s_sentence_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 27 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: 
{
#line 45 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	parse_node *op = RP[2];
	parse_node *test = op->down;
	if (Node__is(test, AMBIGUITY_NT)) test = test->down;
	if (Specifications__is_description_like(test) == FALSE) { return FAIL_NONTERMINAL; }
	*XP = SPVerb__to_specification(TRUE, W, NULL, op);

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 28 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 1: 
{
#line 34 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	SPVerb__correct_for_adjectives(RP[1], RP[2]);
	*XP = SPVerb__to_specification(TRUE, W, RP[1], RP[2]);

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 30 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_existential_verb_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 31 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: *XP = SPVerb__marker(RP[1], NULL, RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 43 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_general_verb_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 70 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: *XP = SPVerb__marker(RP[1], NULL, RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 71 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 1: *XP = SPVerb__marker(RP[1], RP[2], RP[3]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 72 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 2: *XP = SPVerb__marker(RP[1], NULL, RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 79 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
parse_node *SPVerb__marker(verb_usage *vu, preposition *prep, parse_node *np) {
	parse_node *VP_part = Node__new(UNKNOWN_NT);
	Node__set_verb(VP_part, vu);
	Node__set_preposition(VP_part, prep);
	VP_part->down = np;
	return VP_part;
}

#line 87 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_universal_term_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 99 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: *XP = SPType__val(Rvalues__from_pair(RP[1], RP[2]), W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 111 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_np_with_relative_clause_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 121 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: 
{
#line 134 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	LOGIF(MATCHING, "So uncorrectedly RP[1] = $T\n", RP[1]);
	LOGIF(MATCHING, "and uncorrectedly RP[2] = $T\n", RP[2]);
	SPVerb__correct_for_adjectives(RP[1], RP[2]);
	*XP = SPVerb__to_specification(FALSE, W, RP[1], RP[2]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 122 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 1: 
{
#line 134 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	LOGIF(MATCHING, "So uncorrectedly RP[1] = $T\n", RP[1]);
	LOGIF(MATCHING, "and uncorrectedly RP[2] = $T\n", RP[2]);
	SPVerb__correct_for_adjectives(RP[1], RP[2]);
	*XP = SPVerb__to_specification(FALSE, W, RP[1], RP[2]);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 124 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_implied_relative_verb_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 125 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: *XP = SPVerb__marker(regular_to_be, RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 126 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 1: *XP = SPVerb__marker(negated_to_be, RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 128 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_relative_verb_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 129 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: *XP = SPVerb__marker(RP[2], NULL, RP[3]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 130 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 1: *XP = SPVerb__marker(RP[2], RP[3], RP[4]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 131 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 2: *XP = SPVerb__marker(RP[2], NULL, RP[3]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 145 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
void SPVerb__correct_for_adjectives(parse_node *A, parse_node *B) {
	parse_node *subject_phrase_subtree, *object_phrase_subtree, *verb_phrase_subtree;

	if (A == NULL) internal_error("SV childless");

	subject_phrase_subtree = A;
	verb_phrase_subtree = B;

	if (verb_phrase_subtree->down == NULL)
		internal_error("SV childless");

	object_phrase_subtree = verb_phrase_subtree->down;
	
{
#line 164 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	if ((Rvalues__to_instance(object_phrase_subtree)) &&
		(subject_phrase_subtree) &&
		(Specifications__is_description_like(subject_phrase_subtree))) {
		parse_node *adjq = object_phrase_subtree;
		instance *I = Rvalues__to_instance(adjq);
		if (Instances__as_adjective(I)) {
			unary_predicate *ale = AdjectivalPredicates__new_up(Instances__as_adjective(I), TRUE);
			parse_node *spec = Descriptions__from_proposition(NULL, Node__get_text(adjq));
			Descriptions__add_to_adjective_list(ale, spec);
			verb_phrase_subtree->down = spec;
		}
	}

}
#line 157 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
;
}

#line 185 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int force_all_SP_noun_phrases_to_be_physical = FALSE;

#line 187 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_purely_physical_description_NTMR(wording W, int *X, void **XP) {

#line 194 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	int s = force_all_SP_noun_phrases_to_be_physical;
	force_all_SP_noun_phrases_to_be_physical = TRUE;
	parse_node *p = NULL;
	if (Preform__parse_nt_against_word_range(s_description_NTM, W, NULL, NULL)) p = most_recent_result_p;
	force_all_SP_noun_phrases_to_be_physical = s;
	if (p) { *XP = p;; return TRUE; }
	return FALSE;;
}

#line 203 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int if_forced_physical_NTMR(wording W, int *X, void **XP) {

#line 204 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	if (force_all_SP_noun_phrases_to_be_physical) return TRUE;
	return FALSE;;
}

#line 208 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_noun_phrase_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 215 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 216 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 1: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 217 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 2: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 219 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_noun_phrase_nounless_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 220 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 221 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 1: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 222 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 2: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 236 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_descriptive_np_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 235 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 236 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 1: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 237 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 2: 
{
#line 241 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	parse_node *sn = RP[1];
	if (Annotations__read_int(sn, converted_SN_ANNOT)) {
		*XP = sn;;
	} else {
		*XP = SPVerb__to_specification(FALSE, W, RP[1], NULL);;
	}
	parse_node *pn = *XP;
	Node__set_text(pn, W);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 238 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
		case 3: 
{
#line 241 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	parse_node *sn = RP[1];
	if (Annotations__read_int(sn, converted_SN_ANNOT)) {
		*XP = sn;;
	} else {
		*XP = SPVerb__to_specification(FALSE, W, RP[1], NULL);;
	}
	parse_node *pn = *XP;
	Node__set_text(pn, W);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 256 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
parse_node *PM_DescLocalPast_location = NULL;

#line 258 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
parse_node *SPVerb__to_specification(int SV_not_SN, wording W,
	parse_node *A, parse_node *B) {
	parse_node *R = SPVerb__to_specification_inner(SV_not_SN, W, A, B);
	return R;
}
parse_node *SPVerb__to_specification_inner(int SV_not_SN, wording W,
	parse_node *A, parse_node *B) {
	parse_node *spec;
	parse_node *subject_noun_phrase = NULL, *verb_phrase = NULL;
	verb_usage *vu = NULL;
	int verb_phrase_negated = FALSE;

	if (Node__is(A, AMBIGUITY_NT)) {
		parse_node *amb = NULL;
		for (parse_node *poss = A->down; poss; poss = poss->next_alternative) {
			parse_node *one = Node__duplicate(poss);
			one->next_alternative = NULL;
			parse_node *new_poss = SPVerb__to_specification(SV_not_SN, W, one, B);
			if (!(Node__is(new_poss, UNKNOWN_NT)))
				amb = SyntaxTree__add_reading(amb, new_poss, W);
		}
		if (amb == NULL) amb = Specifications__new_UNKNOWN(W);
		return amb;
	}
	if ((B) && (B->down) && (Node__is(B->down, AMBIGUITY_NT))) {
		parse_node *amb = NULL;
		for (parse_node *poss = B->down->down; poss; poss = poss->next_alternative) {
			parse_node *hmm = Node__duplicate(B);
			hmm->down = Node__duplicate(poss);
			hmm->down->next_alternative = NULL;
			parse_node *new_poss = SPVerb__to_specification(SV_not_SN, W, A, hmm);
			if (!(Node__is(new_poss, UNKNOWN_NT)))
				amb = SyntaxTree__add_reading(amb, new_poss, W);
		}
		if (amb == NULL) amb = Specifications__new_UNKNOWN(W);
		return amb;
	}
	
{
#line 312 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	if ((A) && (B == NULL)) {
		B = SPVerb__marker(regular_to_be, NULL, A);
		A = Node__new(UNKNOWN_NT);
		SV_not_SN = TRUE;
		SPVerb__correct_for_adjectives(A, B);
	}

}
#line 295 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
;
	
{
#line 323 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	subject_noun_phrase = A;
	verb_phrase = B;

	if (verb_phrase->down == NULL)
		StandardProblems__s_subtree_error(Task__syntax_tree(), "VP childless");

	if (Node__get_type(verb_phrase) != UNKNOWN_NT)
		StandardProblems__s_subtree_error(Task__syntax_tree(), "VP not a VP");

	vu = Node__get_verb(verb_phrase);
	if (vu == NULL) StandardProblems__s_subtree_error(Task__syntax_tree(), "verb null");
	verb_phrase_negated = (VerbUsages__is_used_negatively(vu))?TRUE:FALSE;

}
#line 296 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
;

	pcalc_term *subj = CREATE(pcalc_term);
	*subj = Terms__new_constant(NULL);

	if (SV_not_SN) 
{
#line 356 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	int pass = verb_phrase_negated, explicit_negation = FALSE;

	if ((VerbUsages__is_used_negatively(vu)) && (VerbUsages__get_tense_used(vu) != IS_TENSE)) {
		explicit_negation = TRUE; pass = FALSE;
	}
	spec = Conditions__new_TEST_PROPOSITION(
		SentencePropositions__S_subtree(TRUE, W, A, B, subj, pass));
	Node__set_subject_term(spec, subj);
	if (Wordings__nonempty(W)) Node__set_text(spec, W);
	if (VerbUsages__get_tense_used(vu) != IS_TENSE) {
		if (Binding__detect_locals(Specifications__to_proposition(spec), NULL) > 0)
			
{
#line 374 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	if (PM_DescLocalPast_location != current_sentence)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_DescLocalPast),
			"conditions written in the past tense cannot refer to "
			"temporary values",
			"because they have no past. For instance, the name given in a "
			"'repeat...' can't be talked about as having existed before, and "
			"similarly the pronoun 'it' changes its meaning often, so we can't "
			"safely talk about 'it' in the past.");
	PM_DescLocalPast_location = current_sentence;

}
#line 367 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
;
		spec = Conditions__attach_tense(spec, VerbUsages__get_tense_used(vu));
	}
	if (explicit_negation)
		spec = Conditions__negate(spec);

}
#line 301 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"

	else 
{
#line 387 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	spec = Descriptions__from_proposition(
		SentencePropositions__S_subtree(FALSE, W, A, B, subj, verb_phrase_negated), W);
	Node__set_subject_term(spec, subj);
	Annotations__write_int(spec, converted_SN_ANNOT, TRUE);
	if (A) 
{
#line 399 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	if (!((Node__is(A, CONSTANT_NT)) ||
		(Specifications__is_description(A)) ||
		(Lvalues__get_storage_form(A) == LOCAL_VARIABLE_NT) ||
		(Lvalues__get_storage_form(A) == NONLOCAL_VARIABLE_NT)))
		return Specifications__new_UNKNOWN(W);

}
#line 391 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
;
	if (VerbUsages__get_tense_used(vu) != IS_TENSE) SPVerb__throw_past_problem(TRUE);

}
#line 302 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
;

	return spec;
}

#line 406 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
void SPVerb__throw_past_problem(int desc) {
	if (PM_PastSubordinate_issued_at != current_sentence) {
		PM_PastSubordinate_issued_at = current_sentence;
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_PastSubordinate),
				"subordinate clauses have to be in the present tense",
				"so 'the Black Door was open' is fine, but not 'something which "
				"was open'. Only the main verb can be in the past tense.");
	}
}

#line 420 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
void SPVerb__perform_sentence_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	int SV_not_SN = TRUE;
	
{
#line 433 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	parse_node *p = NULL;
	pcalc_prop *prop = NULL;
	int tc = FALSE;

	if (SV_not_SN) {
		if (Preform__parse_nt_against_word_range(s_sentence_NTM, itc->text_supplying_the_case, NULL, NULL)) p = most_recent_result_p;
	} else {
		if (Preform__parse_nt_against_word_range(s_descriptive_np_NTM, itc->text_supplying_the_case, NULL, NULL)) p = most_recent_result_p;
	}
	if (p) {
		prop = Specifications__to_proposition(p);
		tc = TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_no_problem_reporting());
	}
	if (p == NULL) LOG("Failed: not a condition");
	else {
		LOG("$D\n", prop);
		if (tc == FALSE) LOG("Failed: proposition would not type-check\n");
		TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_problem_logging());
	}

}
#line 423 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
;
}

#line 426 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
void SPVerb__perform_description_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	int SV_not_SN = FALSE;
	
{
#line 433 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
	parse_node *p = NULL;
	pcalc_prop *prop = NULL;
	int tc = FALSE;

	if (SV_not_SN) {
		if (Preform__parse_nt_against_word_range(s_sentence_NTM, itc->text_supplying_the_case, NULL, NULL)) p = most_recent_result_p;
	} else {
		if (Preform__parse_nt_against_word_range(s_descriptive_np_NTM, itc->text_supplying_the_case, NULL, NULL)) p = most_recent_result_p;
	}
	if (p) {
		prop = Specifications__to_proposition(p);
		tc = TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_no_problem_reporting());
	}
	if (p == NULL) LOG("Failed: not a condition");
	else {
		LOG("$D\n", prop);
		if (tc == FALSE) LOG("Failed: proposition would not type-check\n");
		TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_problem_logging());
	}

}
#line 429 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
;
}

#line 432 "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w"
int s_condition_uncached_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 16 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 17 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 30 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_cond_pure_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 25 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 26 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 1: *XP = Conditions__new_LOGICAL_AND(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 27 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 2: *XP = Conditions__new_LOGICAL_AND(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 28 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 3: *XP = Conditions__new_LOGICAL_OR(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 29 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 4: *XP = Conditions__new_LOGICAL_OR(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 30 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 5: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 31 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 6: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 49 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_cond_with_chronology_NTMR(wording W, int *X, void **XP) {

#line 47 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	#ifdef IF_MODULE
	time_period *tp = Occurrence__parse(W);
	if (tp) {
		wording RW = Occurrence__unused_wording(tp);
		if ((Wordings__nonempty(RW)) && (Preform__parse_nt_against_word_range(s_cond_atomic_NTM, RW, NULL, NULL))) {
			parse_node *atomic_cnd = most_recent_result_p;
			parse_node *spec = atomic_cnd;
			if (Node__is(spec, CONSTANT_NT)) {
				action_pattern *ap = ARvalues__to_action_pattern(spec);
				spec = AConditions__new_action_TEST_VALUE(ap, W);
			}
			*XP = Conditions__attach_historic_requirement(spec, tp);;
			return TRUE;
		}
	}
	#endif
	return FALSE;;
}

#line 66 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_cond_atomic_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 99 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 100 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 1: *XP = Conditions__negate(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 101 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 102 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 103 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 4: *XP = Conditions__negate(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 104 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 5: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 105 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 6: *XP = Conditions__negate(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 106 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 7: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 107 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 8: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 127 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_nonexistential_phrase_to_decide_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 119 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 0: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 120 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 121 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 2: *XP = Conditions__negate(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 123 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_existential_phrase_to_decide_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 124 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 0: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 125 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 126 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 2: *XP = Conditions__negate(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 128 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int existential_verb_phrase_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 131 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_phrase_to_decide_NTMR(wording W, int *X, void **XP) {

#line 132 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	parse_node *p = Lexicon__retrieve(COND_PHRASE_MC, W);
	if (p) {
		parse_node *spec = Node__new_with_words(PHRASE_TO_DECIDE_VALUE_NT, W);
		SPCond__add_ilist(spec, p);
		parse_node *tval = Node__new_with_words(TEST_VALUE_NT, W);
		tval->down = spec;
		*XP = tval;;
		return TRUE;
	}
	return FALSE;;
}

#line 144 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_phrase_option_in_use_NTMR(wording W, int *X, void **XP) {

#line 149 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	id_body *idb = Functions__defn_being_compiled();
	if (idb) {
		int i = PhraseOptions__parse(idb, W);
		if (i >= 0) {
			*XP = Conditions__new_TEST_PHRASE_OPTION(i);;
			return TRUE;
		}
	}
	return FALSE;;
}

#line 160 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_command_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 174 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 175 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 177 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_say_command_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 178 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 179 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 180 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 182 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_adaptive_text_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 183 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 0: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 184 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 1: *XP = SPCond__say_verb(RP[1], R[1], NULL, W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 185 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 2: *XP = SPCond__say_adjective(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 186 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 3: *XP = SPCond__say_verb(RP[1], R[1], NULL, W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 187 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 4: 
{
#line 233 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	int neg = FALSE;
	if ((R[1]) || (R[2])) neg = TRUE;
	*XP = SPCond__say_verb(RP[2], neg, RP[1], W);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 188 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 5: 
{
#line 233 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	int neg = FALSE;
	if ((R[1]) || (R[2])) neg = TRUE;
	*XP = SPCond__say_verb(RP[2], neg, RP[1], W);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 189 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
		case 6: *XP = SPCond__say_adjective(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 191 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int adaptive_adjective_NTMR(wording W, int *X, void **XP) {

#line 192 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	if (Projects__get_language_of_play(Task__project()) == DefaultLanguage__get(NULL))
		return FALSE;
	adjective *adj;
	LOOP_OVER(adj, adjective) {
		wording AW = Clusters__get_form_general(adj->adjective_names,
			Projects__get_language_of_play(Task__project()), 1, -1);
		if (Wordings__match(AW, W)) {
			*X = FALSE;*XP = adj;;
			return TRUE;
		}
	}
	return FALSE;;
}

#line 206 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_to_phrase_NTMR(wording W, int *X, void **XP) {

#line 210 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	parse_node *p = Lexicon__retrieve(VOID_PHRASE_MC, W);
	if (p) {
		parse_node *spec = Node__new_with_words(PHRASE_TO_DECIDE_VALUE_NT, W);
		SPCond__add_ilist(spec, p);
		*XP = spec;;
		return TRUE;
	}
	return FALSE;;
}

#line 220 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
int s_text_substitution_NTMR(wording W, int *X, void **XP) {

#line 222 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	parse_node *p = Lexicon__retrieve(SAY_PHRASE_MC, W);
	if (p) {
		parse_node *spec = Node__new_with_words(PHRASE_TO_DECIDE_VALUE_NT, W);
		SPCond__add_ilist(spec, p);
		*XP = spec;;
		return TRUE;
	}
	return FALSE;;
}

#line 241 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
parse_node *SPCond__say_adjective(adjective *aph, wording W) {
	parse_node *spec = Node__new_with_words(PHRASE_TO_DECIDE_VALUE_NT, W);
	parse_node *inv = Invocations__new(W);
	Invocations__invoke_adaptive_adjective(inv, aph);
	spec->down = InvocationLists__new_singleton(W, inv);
	return spec;
}

#line 253 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
parse_node *SPCond__say_verb(verb_conjugation *vc, int neg, verb_conjugation *mvc, wording W) {
	parse_node *spec = Node__new_with_words(PHRASE_TO_DECIDE_VALUE_NT, W);
	parse_node *inv = Invocations__new(W);
	Invocations__invoke_adaptive_verb(inv, vc, mvc, neg);
	spec->down = InvocationLists__new_singleton(W, inv);
	return spec;
}

#line 274 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
void SPCond__add_ilist(parse_node *spec, parse_node *p) {
	
{
#line 288 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	for (; p; p = p->next_alternative) {
		id_body *idb = RETRIEVE_POINTER_id_body(
			Lexicon__get_data(Node__get_meaning(p)));
		parse_node *inv = ParseInvocations__results_as_invocation(idb, p);
		if ((IDTypeData__is_the_primordial_say(&(idb->type_data)) == FALSE) &&
			(Rvalues__is_CONSTANT_of_kind(
				Invocations__get_token_as_parsed(inv, 0), K_text)))
			continue;
		if (spec->down == NULL)
			spec->down = InvocationLists__new(Node__get_text(spec));
		spec->down->down = InvocationLists__add_alternative(spec->down->down, inv);
	}

}
#line 275 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
;

	int len = InvocationLists__length(spec->down->down);
	if (len >= MAX_INVOCATIONS_PER_PHRASE)
		
{
#line 309 "inform7/values-module/Chapter 4/Conditions and Phrases.w"
	spec->down->down->next = NULL; 
	Node__set_text(spec, Node__get_text(current_sentence));
	Problems__quote_source(1, current_sentence);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
	Problems__issue_problem_segment(
		"In %1, the phrase being constructed is just too "
		"long and complicated, and will need to be simplified. (This "
		"sometimes happens with a 'say', or a piece of text, containing "
		"many text substitutions in succession: if so, it may be worth "
		"defining some more powerful text substitutions - for instance "
		"writing 'To say super-duper: ...', giving the gory details, "
		"and then using the single substitution '[super-duper]' in the "
		"original phrase.");
	Problems__issue_problem_end();

}
#line 279 "inform7/values-module/Chapter 4/Conditions and Phrases.w"

	else if (len > 0)
		spec->down->down = InvocationLists__sort(spec->down->down);
}

#line 97 "inform7/values-module/Chapter 4/Invocation Lists.w"
parse_node *InvocationLists__new(wording W) {
	parse_node *L = Node__new(INVOCATION_LIST_NT);
	if (Wordings__nonempty(W)) Node__set_text(L, W);
	CompilationUnits__assign_to_same_unit(L, current_sentence);
	return L;
}
parse_node *InvocationLists__new_singleton(wording W, parse_node *inv) {
	parse_node *L = InvocationLists__new(W);
	L->down = inv;
	return L;
}
parse_node *InvocationLists__make_into_list_node(parse_node *p) {
	Node__set_type(p, INVOCATION_LIST_NT);
	return p;
}

#line 122 "inform7/values-module/Chapter 4/Invocation Lists.w"
parse_node *InvocationLists__add_alternative(parse_node *first_inv, parse_node *inv) {
	if (first_inv == NULL) return inv;
	parse_node *p = first_inv;
	while (p->next_alternative) p = p->next_alternative;
	p->next_alternative = inv;
	return first_inv;
}

#line 144 "inform7/values-module/Chapter 4/Invocation Lists.w"
parse_node *InvocationLists__first_reading(parse_node *first_inv) {
	return first_inv;
}

#line 148 "inform7/values-module/Chapter 4/Invocation Lists.w"
int InvocationLists__length(parse_node *first_inv) {
	int L = 0;
	parse_node *inv;
	LOOP_THROUGH_INVOCATION_LIST(inv, first_inv) L++;
	return L;
}

#line 155 "inform7/values-module/Chapter 4/Invocation Lists.w"
void InvocationLists__log(parse_node *first_inv) {
	parse_node *inv;
	LOG("Invocation list (%d):\n", InvocationLists__length(first_inv));
	int n = 0;
	LOOP_THROUGH_INVOCATION_LIST(inv, first_inv)
		LOG("P%d: $e\n", n++, inv);
}

#line 163 "inform7/values-module/Chapter 4/Invocation Lists.w"
void InvocationLists__log_in_detail(parse_node *first_inv) {
	parse_node *inv;
	int n = 1, L = InvocationLists__length(first_inv);
	LOOP_THROUGH_INVOCATION_LIST(inv, first_inv) {
		LOG("P%d/%d: $e\n", n++, L, inv);
		for (int j=0; j<Invocations__get_no_tokens(inv); j++) {
			parse_node *tok = Invocations__get_token_as_parsed(inv, j);
			LOG("  %d: $P\n", j, tok);
			if (Node__is(tok->down, INVOCATION_LIST_NT)) {
				LOG_INDENT;
				InvocationLists__log_in_detail(tok->down->down);
				LOG_OUTDENT;
			}
		}
	}
}

#line 193 "inform7/values-module/Chapter 4/Invocation Lists.w"
invocation_sort_block *pigeon_holes = NULL;
int number_of_pigeon_holes = 0;

#line 196 "inform7/values-module/Chapter 4/Invocation Lists.w"
parse_node *InvocationLists__sort(parse_node *first_inv) {
	int L = InvocationLists__length(first_inv);
	if (L > 0) {
		
{
#line 215 "inform7/values-module/Chapter 4/Invocation Lists.w"
	if (L > number_of_pigeon_holes) {
		number_of_pigeon_holes = 2*L;
		if (number_of_pigeon_holes < 1000)
			number_of_pigeon_holes = 1000;
		pigeon_holes =
			Memory__calloc(number_of_pigeon_holes, sizeof(invocation_sort_block),
				INV_LIST_MREASON);
	}

}
#line 199 "inform7/values-module/Chapter 4/Invocation Lists.w"
;
		
{
#line 225 "inform7/values-module/Chapter 4/Invocation Lists.w"
	int i = 0;
	for (parse_node *ent=first_inv; (i<L) && (ent); i++, ent=ent->next_alternative) {
		pigeon_holes[i].inv_data = ent;
		pigeon_holes[i].unsorted_position = i;
	}

}
#line 200 "inform7/values-module/Chapter 4/Invocation Lists.w"
;

		qsort(pigeon_holes, (size_t) L, sizeof(invocation_sort_block),
			InvocationLists__sort_cmp);

		
{
#line 232 "inform7/values-module/Chapter 4/Invocation Lists.w"
	parse_node *tail = NULL; first_inv = NULL;
	for (int i=0; i<L; i++) {
		parse_node *i_n = pigeon_holes[i].inv_data; i_n->next_alternative = NULL;
		if (tail) tail->next_alternative = i_n; else first_inv = i_n;
		tail = i_n;
	}

}
#line 205 "inform7/values-module/Chapter 4/Invocation Lists.w"
;
	}
	return first_inv;
}

#line 251 "inform7/values-module/Chapter 4/Invocation Lists.w"
int InvocationLists__sort_cmp(const void *i1, const void *i2) {
	invocation_sort_block *isb1 = (invocation_sort_block *) i1;
	invocation_sort_block *isb2 = (invocation_sort_block *) i2;

	
	int delta =
		ToPhraseFamily__sequence_count(Node__get_phrase_invoked(isb1->inv_data)) -
		ToPhraseFamily__sequence_count(Node__get_phrase_invoked(isb2->inv_data));
	if (delta != 0) return delta;

	
	return isb1->unsorted_position - isb2->unsorted_position;
}

#line 14 "inform7/values-module/Chapter 4/Invocations.w"
parse_node *Invocations__new(wording W) {
	parse_node *inv = Node__new(INVOCATION_NT);
	Node__set_text(inv, W);
	return inv;
}

#line 26 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__invoke_To_phrase(parse_node *inv, id_body *idb) {
	if (inv == NULL) internal_error("tried to set phrase of null inv");
	Node__set_phrase_invoked(inv, idb);
}

#line 31 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__invoke_adaptive_verb(parse_node *inv,
	verb_conjugation *vc, verb_conjugation *modal, int neg) {
	if (inv == NULL) internal_error("tried to set VC of null inv");
	Node__set_say_verb(inv, vc);
	Node__set_modal_verb(inv, modal);
	Annotations__write_int(inv, say_verb_negated_ANNOT, neg);
}

#line 39 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__invoke_adaptive_adjective(parse_node *inv, adjective *aph) {
	if (inv == NULL) internal_error("tried to set ADJ of null inv");
	Node__set_say_adjective(inv, aph);
}

#line 78 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__mark_unproven(parse_node *inv) {
	Annotations__write_int(inv, unproven_ANNOT, TRUE);
}

#line 82 "inform7/values-module/Chapter 4/Invocations.w"
int Invocations__is_marked_unproven(parse_node *inv) {
	return Annotations__read_int(inv, unproven_ANNOT);
}

#line 92 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__mark_to_save_self(parse_node *inv) {
	Annotations__write_int(inv, save_self_ANNOT, TRUE);
}

#line 96 "inform7/values-module/Chapter 4/Invocations.w"
int Invocations__is_marked_to_save_self(parse_node *inv) {
	return Annotations__read_int(inv, save_self_ANNOT);
}

#line 135 "inform7/values-module/Chapter 4/Invocations.w"
int Invocations__get_no_tokens_needed(parse_node *inv) {
	if (inv == NULL) internal_error("tried to read NTI of null inv");
	if (Node__get_phrase_invoked(inv))
		return IDTypeData__get_no_tokens(
			&(Node__get_phrase_invoked(inv)->type_data));
	return 0;
}

#line 143 "inform7/values-module/Chapter 4/Invocations.w"
int Invocations__get_no_tokens(parse_node *inv) {
	int C = 0;
	for (parse_node *tok = inv->down; tok; tok = tok->next) C++;
	return C;
}

#line 154 "inform7/values-module/Chapter 4/Invocations.w"
parse_node *Invocations__get_token(parse_node *inv, int i) {
	int k = 0;
	for (parse_node *tok = inv->down; tok; tok = tok->next)
		if (k++ == i) return tok;
	return NULL;
}

#line 167 "inform7/values-module/Chapter 4/Invocations.w"
parse_node *Invocations__get_token_creating(parse_node *inv, int i) {
	if (i<0) internal_error("tried to set token out of range");
	if (inv == NULL) internal_error("no invocation");
	if (inv->down == NULL) inv->down = Node__new(INVALID_NT);
	int k = 0;
	for (parse_node *tok = inv->down; tok; tok = tok->next) {
		if (k++ == i) return tok;
		if (tok->next == NULL) tok->next = Node__new(INVALID_NT);
	}
	return NULL; 
}

#line 183 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__attach_token(parse_node *inv, int i, node_type_t t, wording W) {
	parse_node *tok = Invocations__get_token_creating(inv, i);
	Node__set_type(tok, t);
	Node__set_text(tok, W);
}

#line 193 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__set_token_as_parsed(parse_node *inv, int i, parse_node *val) {
	parse_node *tok = Invocations__get_token_creating(inv, i);
	tok->down = val;
}
parse_node *Invocations__get_token_as_parsed(parse_node *inv, int i) {
	parse_node *tok = Invocations__get_token(inv, i);
	if (tok) return tok->down;
	return NULL;
}

#line 208 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__set_kind_required_by_context(parse_node *inv, int i, kind *K) {
	parse_node *tok = Invocations__get_token_creating(inv, i);
	Node__set_kind_required_by_context(tok, K);
}
kind *Invocations__get_kind_required_by_context(parse_node *inv, int i) {
	parse_node *tok = Invocations__get_token(inv, i);
	if (tok) return Node__get_kind_required_by_context(tok);
	return NULL;
}

#line 222 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__set_token_to_be_parsed_against(parse_node *inv, int i, parse_node *spec) {
	parse_node *tok = Invocations__get_token_creating(inv, i);
	Node__set_token_to_be_parsed_against(tok, spec);
}
parse_node *Invocations__get_token_to_be_parsed_against(parse_node *inv, int i) {
	parse_node *tok = Invocations__get_token(inv, i);
	if (tok) return Node__get_token_to_be_parsed_against(tok);
	return NULL;
}

#line 240 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__set_token_check_to_do(parse_node *inv, int i, parse_node *spec) {
	parse_node *tok = Invocations__get_token_creating(inv, i);
	Node__set_token_check_to_do(tok, spec);
}
parse_node *Invocations__get_token_check_to_do(parse_node *inv, int i) {
	parse_node *tok = Invocations__get_token(inv, i);
	if (tok) return Node__get_token_check_to_do(tok);
	return NULL;
}

#line 254 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__set_token_variable_kind(parse_node *inv, int i, kind *K) {
	parse_node *tok = Invocations__get_token_creating(inv, i);
	Node__set_kind_of_new_variable(tok, K);
}
kind *Invocations__get_token_variable_kind(parse_node *inv, int i) {
	parse_node *tok = Invocations__get_token(inv, i);
	if (tok) return Node__get_kind_of_new_variable(tok);
	return NULL;
}

#line 279 "inform7/values-module/Chapter 4/Invocations.w"
invocation_options *Invocations__create_invo(parse_node *inv) {
	invocation_options *invo = CREATE(invocation_options);
	invo->options_invoked_text = EMPTY_WORDING;
	invo->options = 0;
	Node__set_phrase_options_invoked(inv, invo);
	return invo;
}

#line 287 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__set_phrase_options(parse_node *inv, wording W) {
	invocation_options *invo = Node__get_phrase_options_invoked(inv);
	if (invo == NULL) invo = Invocations__create_invo(inv);
	invo->options_invoked_text = W;
}

#line 293 "inform7/values-module/Chapter 4/Invocations.w"
wording Invocations__get_phrase_options(parse_node *inv) {
	invocation_options *invo = Node__get_phrase_options_invoked(inv);
	if (invo == NULL) return EMPTY_WORDING;
	return invo->options_invoked_text;
}

#line 303 "inform7/values-module/Chapter 4/Invocations.w"
int Invocations__get_phrase_options_bitmap(parse_node *inv) {
	invocation_options *invo = Node__get_phrase_options_invoked(inv);
	if (invo == NULL) return 0;
	return invo->options;
}

#line 309 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__set_phrase_options_bitmap(parse_node *inv, int further_bits) {
	if (further_bits != 0) {
		invocation_options *invo = Node__get_phrase_options_invoked(inv);
		if (invo == NULL) invo = Invocations__create_invo(inv);
		invo->options |= further_bits;
	}
}

#line 324 "inform7/values-module/Chapter 4/Invocations.w"
int Invocations__same_phrase_and_tokens(parse_node *inv1, parse_node *inv2) {
	if (inv1 == inv2) return TRUE;
	if ((inv1) && (inv2 == NULL)) return FALSE;
	if ((inv1 == NULL) && (inv2)) return FALSE;

	if (Node__get_phrase_invoked(inv1) != Node__get_phrase_invoked(inv2)) return FALSE;
	if (Invocations__get_no_tokens(inv1) != Invocations__get_no_tokens(inv2)) return FALSE;

	for (int i=0; i<Invocations__get_no_tokens(inv1); i++) {
		parse_node *m1 = Invocations__get_token_to_be_parsed_against(inv1, i);
		parse_node *m2 = Invocations__get_token_to_be_parsed_against(inv2, i);
		if (Node__get_type(m1) != Node__get_type(m2)) return FALSE;
		parse_node *v1 = Invocations__get_token_as_parsed(inv1, i);
		parse_node *v2 = Invocations__get_token_as_parsed(inv2, i);
		if (Node__get_type(v1) != Node__get_type(v2)) return FALSE;
		if (Wordings__eq(Node__get_text(v1), Node__get_text(v2)) == FALSE) return FALSE;
	}
	return TRUE;
}

#line 347 "inform7/values-module/Chapter 4/Invocations.w"
void Invocations__log(parse_node *inv) {
	if (inv == NULL) { LOG("<null invocation>"); return; }
	if (inv->node_type != INVOCATION_NT) { LOG("<not an invocation>"); return; }
	char *verdict = Dash__verdict_to_text(inv);
	LOG("[%04d%s] %8s ",
		ToPhraseFamily__sequence_count(Node__get_phrase_invoked(inv)),
		(Invocations__is_marked_to_save_self(inv))?"-save-self":"", verdict);
	if (Node__get_say_verb(inv)) {
		LOG("verb:%d", Node__get_say_verb(inv)->allocation_id);
		if (Node__get_modal_verb(inv))
			LOG("modal:%d", Node__get_modal_verb(inv)->allocation_id);
	} else if (Node__get_say_adjective(inv)) {
		LOG("adj:%d", Node__get_say_adjective(inv)->allocation_id);
	} else {
		ImperativeDefinitions__log_body_fuller(Node__get_phrase_invoked(inv));
		for (int i=0; i<Invocations__get_no_tokens(inv); i++) {
			LOG(" ($P", Invocations__get_token_as_parsed(inv, i));
			if (Invocations__get_token_check_to_do(inv, i))
				LOG(" =? $P", Invocations__get_token_check_to_do(inv, i));
			LOG(")");
		}
		wording OW = Invocations__get_phrase_options(inv);
		if (Wordings__nonempty(OW))
			LOG(" [0x%x %W]", Invocations__get_phrase_options_bitmap(inv), OW);
		kind_variable_declaration *kvd = Node__get_kind_variable_declarations(inv);
		for (; kvd; kvd=kvd->next) LOG(" %c=%u", 'A'+kvd->kv_number-1, kvd->kv_value);
	}
}

#line 20 "inform7/values-module/Chapter 4/Parse Invocations.w"
void ParseInvocations__register_excerpt(id_body *idb) {
	id_type_data *type_data = &(idb->type_data);
	wording W = type_data->registration_text;
	if (Wordings__empty(W)) return;
	LOGIF(PHRASE_REGISTRATION, "Register phrase <%W> with type:\n$h", W, type_data);
	if (IDTypeData__is_a_say_phrase(idb)) 
{
#line 33 "inform7/values-module/Chapter 4/Parse Invocations.w"
	ParseInvocations__register_phrasal(SAY_PHRASE_MC, idb,
		Wordings__trim_first_word(W));

}
#line 25 "inform7/values-module/Chapter 4/Parse Invocations.w"

	else 
{
#line 41 "inform7/values-module/Chapter 4/Parse Invocations.w"
	switch(IDTypeData__get_mor(type_data)) {
		case DECIDES_NOTHING_MOR:
			if (type_data->as_inline.block_follows != NO_BLOCK_FOLLOWS)
				W = Wordings__trim_last_word(W);
			ParseInvocations__register_phrasal(VOID_PHRASE_MC, idb, W);
			break;
		case DECIDES_CONDITION_MOR:
			ParseInvocations__register_phrasal(COND_PHRASE_MC, idb, W);
			break;
		case DECIDES_VALUE_MOR:
			ParseInvocations__register_phrasal(VALUE_PHRASE_MC, idb, W);
			break;
	}

}
#line 26 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
}

#line 61 "inform7/values-module/Chapter 4/Parse Invocations.w"
id_body *last_phrase_with_problem_on_prototype = NULL;
void ParseInvocations__register_phrasal(unsigned int phrase_mc, id_body *idb, wording W) {
	
{
#line 71 "inform7/values-module/Chapter 4/Parse Invocations.w"
	int bl = 0, fixed_words = 0, backticked = FALSE;
	if (phrase_mc == SAY_PHRASE_MC) fixed_words++;
	LOOP_THROUGH_WORDING(i, W) {
		if (Lexer__word(i) == OPENBRACKET_V) bl++;
		else if (Lexer__word(i) == CLOSEBRACKET_V) bl--;
		else if (bl == 0) {
			fixed_words++;
			if (Vocabulary__test_flags(i, TEXT_MC+TEXTWITHSUBS_MC))
				
{
#line 94 "inform7/values-module/Chapter 4/Parse Invocations.w"
	if (idb != last_phrase_with_problem_on_prototype) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_QuotedInPhrase),
			"phrases can't be defined with quoted text as part of the fixed wording",
			"so something like 'To go \"voluntarily\" to jail: ...' is not allowed.");
		last_phrase_with_problem_on_prototype = idb;
	}
	return;

}
#line 79 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
			inchar32_t *p = Lexer__word_text(i);
			for (int j=0; p[j]; j++)
				if (p[j] == '`')
					backticked = TRUE;
		}
		if ((i<Wordings__last_wn(W)) &&
			(Lexer__word(i) == CLOSEBRACKET_V) && (Lexer__word(i+1) == OPENBRACKET_V))
			
{
#line 103 "inform7/values-module/Chapter 4/Parse Invocations.w"
	if (idb != last_phrase_with_problem_on_prototype) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_AdjacentTokens),
			"phrases can't be defined so that they have two bracketed varying elements "
			"immediately next to each other",
			"but instead need at least one fixed word in between. Thus 'To combine "
			"(X - a number) (Y - a number)' is not allowed, but 'To combine (X - a "
			"number) with (Y - a number)' works because of the 'with' dividing the "
			"bracketed terms X and Y.");
		last_phrase_with_problem_on_prototype = idb;
	}
	return;

}
#line 87 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
		if (backticked)
			
{
#line 126 "inform7/values-module/Chapter 4/Parse Invocations.w"
	if (idb != last_phrase_with_problem_on_prototype) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_MustNotBeBackticked),
			"a 'To...' phrase's wording cannot include a backtick character",
			"that is, `. (This is to avoid ambiguities in text substitutions.)");
		last_phrase_with_problem_on_prototype = idb;
	}
	return;

}
#line 89 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	}
	if (fixed_words == 0) 
{
#line 116 "inform7/values-module/Chapter 4/Parse Invocations.w"
	if (idb != last_phrase_with_problem_on_prototype) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_MustBeOneWord),
			"a 'To...' phrase must contain at least one fixed word",
			"that is, one word other than the bracketed variables. So a declaration "
			"like 'To (N - number): ...' is not allowed.");
		last_phrase_with_problem_on_prototype = idb;
	}
	return;

}
#line 91 "inform7/values-module/Chapter 4/Parse Invocations.w"
;

}
#line 63 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	
{
#line 143 "inform7/values-module/Chapter 4/Parse Invocations.w"
	int bl = 0;
	LOOP_THROUGH_WORDING(i, W) {
		if (Lexer__word(i) == OPENBRACKET_V) bl++;
		else if (Lexer__word(i) == CLOSEBRACKET_V) bl--;
		else if (bl == 0) {
			inchar32_t *p;
			if (phrase_mc == SAY_PHRASE_MC) p = Lexer__word_raw_text(i);
			else p = Lexer__word_text(i);
			for (int j=0; p[j]; j++)
				if ((j>0) && (p[j-1] != '/') && (p[j] == '/') &&
					(p[j+1]) && (p[j+1] != '/'))
					
{
#line 177 "inform7/values-module/Chapter 4/Parse Invocations.w"
	TEMPORARY_TEXT(a_form)
	TEMPORARY_TEXT(b_form)
	
{
#line 193 "inform7/values-module/Chapter 4/Parse Invocations.w"
	for (int k=0; k<j; k++) PUT_TO(a_form, p[k]);
	for (int k=j+1; p[k]; k++) PUT_TO(b_form, p[k]);
	if (Str__eq_wide_string(a_form, U"--")) Str__clear(a_form);
	if (Str__eq_wide_string(b_form, U"--")) Str__clear(b_form);

}
#line 179 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	
{
#line 203 "inform7/values-module/Chapter 4/Parse Invocations.w"
	if ((Str__eq_wide_string(a_form, U"say")) &&
		(i == Wordings__first_wn(W)) && (phrase_mc != SAY_PHRASE_MC))
		if (idb != last_phrase_with_problem_on_prototype) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_SaySlashed),
				"'say' is not allowed as the first word of a phrase",
				"even when presented as one of a number of slashed alternatives. "
				"(This is because 'say' is reserved for creating text substitutions.)");
			last_phrase_with_problem_on_prototype = idb;
		}

}
#line 180 "inform7/values-module/Chapter 4/Parse Invocations.w"
;

	wording AW = EMPTY_WORDING, BW = EMPTY_WORDING;
	
{
#line 214 "inform7/values-module/Chapter 4/Parse Invocations.w"
	feed_t id = Feeds__begin();
	if (i > Wordings__first_wn(W)) Feeds__feed_wording(Wordings__up_to(W, i-1));
	if (Str__len(a_form) > 0) Feeds__feed_text_expanding_strings(a_form);
	if (i < Wordings__last_wn(W)) Feeds__feed_wording(Wordings__from(W, i+1));
	AW = Feeds__end(id);

	id = Feeds__begin();
	if (i > Wordings__first_wn(W)) Feeds__feed_wording(Wordings__up_to(W, i-1));
	if (Str__len(b_form) > 0) Feeds__feed_text_expanding_strings(b_form);
	if (i < Wordings__last_wn(W)) Feeds__feed_wording(Wordings__from(W, i+1));
	BW = Feeds__end(id);

}
#line 183 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	if (Wordings__nonempty(AW)) ParseInvocations__register_phrasal(phrase_mc, idb, AW);
	if (Wordings__nonempty(BW)) ParseInvocations__register_phrasal(phrase_mc, idb, BW);
	DISCARD_TEXT(a_form)
	DISCARD_TEXT(b_form)
	return;

}
#line 154 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
		}
	}

}
#line 64 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	
{
#line 227 "inform7/values-module/Chapter 4/Parse Invocations.w"
	LOGIF(PHRASE_REGISTRATION, "Register phrasal on <%W> with mc %08x\n", W, phrase_mc);
	Lexicon__register(phrase_mc, W, STORE_POINTER_id_body(idb));

}
#line 65 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
}

#line 246 "inform7/values-module/Chapter 4/Parse Invocations.w"
parse_node *ParseInvocations__results_as_invocation(id_body *idb, parse_node *p) {
	if (p == NULL) internal_error("parse against null subtree");
	wording WW = EMPTY_WORDING;
	wording OW = EMPTY_WORDING;
	wording token_text[MAX_TOKENS_PER_PHRASE]; int no_tokens = 0;
	
{
#line 263 "inform7/values-module/Chapter 4/Parse Invocations.w"
	WW = Node__get_text(p);
	p = p->down;
	if (p && (Annotations__read_int(p, is_phrase_option_ANNOT))) {
		OW = Node__get_text(p);
		p = p->next;
	}
	for (; ((p) && (no_tokens<MAX_TOKENS_PER_PHRASE)); p = p->next) {
		if (Node__get_type(p) == UNKNOWN_NT)
			token_text[no_tokens++] = Node__get_text(p);
		else internal_error("Unexpected production in phrase args");
	}
	if (no_tokens > MAX_TOKENS_PER_PHRASE)
		Problems__fatal("MAX_TOKENS_PER_PHRASE exceeded");

}
#line 251 "inform7/values-module/Chapter 4/Parse Invocations.w"
;

	parse_node *inv = Invocations__new(WW);
	Invocations__invoke_To_phrase(inv, idb);
	for (int i=0; i<no_tokens; i++) 
{
#line 283 "inform7/values-module/Chapter 4/Parse Invocations.w"
	id_type_data *type_data = &(idb->type_data);
	parse_node *to_match = type_data->token_sequence[i].to_match;
	wording X = Articles__remove_the(token_text[i]);
	kind *K = NULL;

	switch (type_data->token_sequence[i].construct) {
		case NEW_LOCAL_IDTC:
			to_match = Specifications__from_kind(K_value);
			Invocations__attach_token(inv, i, NEW_LOCAL_CONTEXT_NT, X);
			K = IDTypeData__token_kind(type_data, i);
			break;
		case OLD_LOCAL_IDTC:
			to_match = Specifications__from_kind(K_value);
			Invocations__attach_token(inv, i, LVALUE_LOCAL_CONTEXT_NT, X);
			K = IDTypeData__token_kind(type_data, i);
			break;
		case STORAGE_IDTC:
			Invocations__attach_token(inv, i, LVALUE_CONTEXT_NT, X);
			K = Node__get_kind_of_value(to_match);
			break;
		case TABLE_REF_IDTC:
			Invocations__attach_token(inv, i, LVALUE_TR_CONTEXT_NT, X);
			K = Node__get_kind_of_value(to_match);
			break;
		case CONDITION_IDTC:
			Invocations__attach_token(inv, i, CONDITION_CONTEXT_NT, X);
			break;
		case VOID_IDTC:
			Invocations__attach_token(inv, i, VOID_CONTEXT_NT, X);
			break;
		default:
			if (Specifications__is_kind_like(to_match)) {
				Invocations__attach_token(inv, i, RVALUE_CONTEXT_NT, X);
				K = Specifications__to_kind(to_match);
			} else if (Specifications__is_description(to_match)) {
				Invocations__attach_token(inv, i, MATCHING_RVALUE_CONTEXT_NT, X);
				K = Specifications__to_kind(to_match);
			} else if (Node__is(to_match, CONSTANT_NT)) {
				Invocations__attach_token(inv, i, SPECIFIC_RVALUE_CONTEXT_NT, X);
				K = Specifications__to_kind(to_match);
			} else {
				Invocations__attach_token(inv, i, RVALUE_CONTEXT_NT, X); 
			}
			break;
	}

	Invocations__set_token_to_be_parsed_against(inv, i, to_match);
	if (K) Invocations__set_kind_required_by_context(inv, i, K);
	parse_node *as_parsed = Specifications__new_UNKNOWN(X);
	Invocations__set_token_as_parsed(inv, i, as_parsed);

}
#line 255 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	if (Wordings__nonempty(OW)) Invocations__set_phrase_options(inv, OW);

	LOGIF(MATCHING, "Results as invocation: $e\n", inv);
	return inv;
}

#line 349 "inform7/values-module/Chapter 4/Parse Invocations.w"
void ParseInvocations__parse_within_inv(parse_node *inv) {
	PreformCache__warn_of_changes();
	int N = Invocations__get_no_tokens(inv);
	for (int i = 0; i < N; i++) {
		parse_node *to_match = Invocations__get_token_to_be_parsed_against(inv, i);
		int cons = -1;
		id_body *idb = Node__get_phrase_invoked(inv);
		if (idb) cons = idb->type_data.token_sequence[i].construct;
		if ((to_match) || (cons == CONDITION_IDTC) || (cons == VOID_IDTC)) {
			parse_node *as_parsed = Invocations__get_token_as_parsed(inv, i);
			wording XW = Node__get_text(as_parsed);
			
{
#line 372 "inform7/values-module/Chapter 4/Parse Invocations.w"
	kind *save_probable_noun_phrase_context = probable_noun_phrase_context;
	probable_noun_phrase_context = NULL;
	if (Specifications__is_kind_like(to_match))
		probable_noun_phrase_context = Specifications__to_kind(to_match);
	
{
#line 380 "inform7/values-module/Chapter 4/Parse Invocations.w"
	int save_let_equation_mode = let_equation_mode;
	let_equation_mode = IDTypeData__is_a_let_equation(idb);
	
{
#line 386 "inform7/values-module/Chapter 4/Parse Invocations.w"
	if ((K_stored_action) && (Kinds__eq(probable_noun_phrase_context, K_stored_action)))
		
{
#line 400 "inform7/values-module/Chapter 4/Parse Invocations.w"
	int saved = ParseActionPatterns__enter_mode(PERMIT_TRYING_OMISSION);
	if (Preform__parse_nt_against_word_range(action_pattern_NTM, XW, NULL, NULL)) {
		as_parsed = AConditions__new_action_TEST_VALUE(most_recent_result_p, XW);
	} else {
		ParseActionPatterns__exit_mode(PERMIT_TRYING_OMISSION);
		
{
#line 410 "inform7/values-module/Chapter 4/Parse Invocations.w"
	int t = FALSE; 
	if (Specifications__is_description(to_match)) t = Preform__parse_nt_against_word_range(s_value_NTM, XW, NULL, NULL);
	else if (cons == CONDITION_IDTC)              t = Preform__parse_nt_against_word_range(s_condition_NTM, XW, NULL, NULL);
	else if (cons == VOID_IDTC)                   t = Preform__parse_nt_against_word_range(s_command_NTM, XW, NULL, NULL);
	else                                          t = Preform__parse_nt_against_word_range(s_value_NTM, XW, NULL, NULL);

	if (t) as_parsed = most_recent_result_p;
	else as_parsed = Specifications__new_UNKNOWN(XW);

	LOGIF(MATCHING, "(%d/%d) Expected kind %u: parsed token %W (cons %d) to $P\n",
		i+1, N, probable_noun_phrase_context, XW, cons, as_parsed);

}
#line 405 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	}
	ParseActionPatterns__restore_mode(saved);

}
#line 387 "inform7/values-module/Chapter 4/Parse Invocations.w"

	else
		
{
#line 410 "inform7/values-module/Chapter 4/Parse Invocations.w"
	int t = FALSE; 
	if (Specifications__is_description(to_match)) t = Preform__parse_nt_against_word_range(s_value_NTM, XW, NULL, NULL);
	else if (cons == CONDITION_IDTC)              t = Preform__parse_nt_against_word_range(s_condition_NTM, XW, NULL, NULL);
	else if (cons == VOID_IDTC)                   t = Preform__parse_nt_against_word_range(s_command_NTM, XW, NULL, NULL);
	else                                          t = Preform__parse_nt_against_word_range(s_value_NTM, XW, NULL, NULL);

	if (t) as_parsed = most_recent_result_p;
	else as_parsed = Specifications__new_UNKNOWN(XW);

	LOGIF(MATCHING, "(%d/%d) Expected kind %u: parsed token %W (cons %d) to $P\n",
		i+1, N, probable_noun_phrase_context, XW, cons, as_parsed);

}
#line 389 "inform7/values-module/Chapter 4/Parse Invocations.w"
;

}
#line 382 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	let_equation_mode = save_let_equation_mode;

}
#line 376 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
	probable_noun_phrase_context = save_probable_noun_phrase_context;

}
#line 360 "inform7/values-module/Chapter 4/Parse Invocations.w"
;
			Node__set_text(as_parsed, XW);
			Invocations__set_token_as_parsed(inv, i, as_parsed);
		}
	}
}

#line 79 "inform7/values-module/Chapter 5/Dash.w"
int dash_mode = ISSUE_PROBLEMS_DMODE; 
kind **kind_of_var_to_create = NULL;
int dash_recursion_count = 0;

#line 102 "inform7/values-module/Chapter 5/Dash.w"
int no_gross_problems_thrown = 0;
int no_interesting_problems_thrown = 0;
int initial_problem_count = 0;
int backtraced_problem_count = 0;

#line 107 "inform7/values-module/Chapter 5/Dash.w"
int Dash__problems_have_been_issued(void) {
	if (initial_problem_count < problem_count) return TRUE;
	return FALSE;
}

#line 117 "inform7/values-module/Chapter 5/Dash.w"
kind_variable_declaration *most_recent_interpretation = NULL;
parse_node *Dash_ambiguity_list = NULL;

#line 139 "inform7/values-module/Chapter 5/Dash.w"
int unique_DR_call_identifier = 0, DR_call_counter = 0; 

#line 148 "inform7/values-module/Chapter 5/Dash.w"
int Dash__worst_case(int rv1, int rv2) {
	if ((rv1 == NEVER_MATCH) || (rv2 == NEVER_MATCH)) return NEVER_MATCH;
	if ((rv1 == SOMETIMES_MATCH) || (rv2 == SOMETIMES_MATCH)) return SOMETIMES_MATCH;
	return ALWAYS_MATCH;
}

#line 168 "inform7/values-module/Chapter 5/Dash.w"
int Dash__check_condition(parse_node *p) {
	parse_node *cn = Node__new(CONDITION_CONTEXT_NT);
	cn->down = p;
	LOGIF(MATCHING, "Dash (1): condition\n");
	return Dash__funnel_to_level_2(cn, FALSE);
}

#line 175 "inform7/values-module/Chapter 5/Dash.w"
int Dash__check_value(parse_node *p, kind *K) {
	parse_node *vn = Node__new(RVALUE_CONTEXT_NT);
	if (K) Node__set_kind_required_by_context(vn, K);
	vn->down = p;
	if (K) LOGIF(MATCHING, "Dash (1): value of kind %u\n", K);
	if (K == NULL) LOGIF(MATCHING, "Dash (1): value\n");
	return Dash__funnel_to_level_2(vn, FALSE);
}

#line 184 "inform7/values-module/Chapter 5/Dash.w"
int Dash__check_value_silently(parse_node *p, kind *K) {
	parse_node *vn = Node__new(RVALUE_CONTEXT_NT);
	if (K) Node__set_kind_required_by_context(vn, K);
	vn->down = p;
	if (K) LOGIF(MATCHING, "Dash (1): value of kind %u\n", K);
	if (K == NULL) LOGIF(MATCHING, "Dash (1): value\n");
	return Dash__funnel_to_level_2(vn, TRUE);
}

#line 193 "inform7/values-module/Chapter 5/Dash.w"
int Dash__check_invl(parse_node *p) {
	LOGIF(MATCHING, "Dash (1): invocation list '%W'\n", Node__get_text(p));
	LOGIF(MATCHING, "p = $T\n", p);
	return Dash__funnel_to_level_2(p, FALSE);
}

#line 199 "inform7/values-module/Chapter 5/Dash.w"
int Dash__funnel_to_level_2(parse_node *p, int silently) {
	no_gross_problems_thrown = 0;
	dash_recursion_count = 0;
	BEGIN_DASH_MODE;
	if (!silently) DASH_MODE_ENTER(ISSUE_PROBLEMS_DMODE);
	initial_problem_count = problem_count;
	DASH_MODE_CREATE(NULL);
	Latticework__show_frame_variables();
	int rv = Dash__typecheck_recursive(p, NULL, TRUE);
	END_DASH_MODE;
	return rv;
}

#line 233 "inform7/values-module/Chapter 5/Dash.w"
int Dash__typecheck_recursive(parse_node *p, parse_node *context, int consider_alternatives) {
	if (p == NULL) internal_error("Dash on null node");

	if (dash_recursion_count >= MAX_DASH_RECURSION) return NEVER_MATCH;
	dash_recursion_count++;

	int outer_id = unique_DR_call_identifier;
	int problem_count_before = problem_count;
	unique_DR_call_identifier = DR_call_counter++;
	LOG_INDENT;
	LOG_DASH("(2)");
	int return_value = Dash__typecheck_recursive_inner(p, context, consider_alternatives);

	switch(return_value) {
		case ALWAYS_MATCH:    LOG_DASH_LEFT; LOGIF(MATCHING, "== always\n"); break;
		case SOMETIMES_MATCH: LOG_DASH_LEFT; LOGIF(MATCHING, "== sometimes\n"); break;
		case NEVER_MATCH:     LOG_DASH_LEFT; LOGIF(MATCHING, "== never\n"); break;
		default: internal_error("impossible verdict from Dash");
	}
	LOG_OUTDENT;

	if ((problem_count > problem_count_before) && (consider_alternatives))
		
{
#line 271 "inform7/values-module/Chapter 5/Dash.w"
	if (problem_count > backtraced_problem_count) {
		if ((p) && (p->down) &&
			(Node__get_type(p) == INVOCATION_LIST_NT)) {
			TextSubstitutions__it_is_not_worth_adding();
			
{
#line 287 "inform7/values-module/Chapter 5/Dash.w"
	parse_node *inv;
	LOOP_THROUGH_ALTERNATIVES(inv, p->down) LOG("$e\n", inv);

	int to_show = 0;
	LOOP_THROUGH_ALTERNATIVES(inv, p->down) {
		id_body *idb = Node__get_phrase_invoked(inv);
		if (IDTypeData__is_a_spare_say_X_phrase(&(idb->type_data))) continue;
		to_show++;
	}

	int announce = TRUE;
	text_stream *latest = Problems__latest_sigil();
	if (Str__eq_wide_string(latest, U"PM_AllInvsFailed")) announce = FALSE;

	if (announce) 
{
#line 310 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_begin(Task__syntax_tree(), "*");
	if (to_show > 1)
		Problems__issue_problem_segment("I was trying to match one of these phrases:");
	else
		Problems__issue_problem_segment("I was trying to match this phrase:");
	Problems__issue_problem_end();

}
#line 301 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 318 "inform7/values-module/Chapter 5/Dash.w"
	int shown = 0;
	LOOP_THROUGH_ALTERNATIVES(inv, p->down) {
		id_body *idb = Node__get_phrase_invoked(inv);
		if (IDTypeData__is_a_spare_say_X_phrase(&(idb->type_data))) continue;
		shown++;
		Problems__quote_number(1, &shown);
		Problems__quote_invocation(2, inv);
		if (announce == FALSE) {
			Problems__issue_problem_begin(Task__syntax_tree(), "***");
			announce = TRUE;
		} else {
			Problems__issue_problem_begin(Task__syntax_tree(), "****");
		}
		if (to_show > 1) Problems__issue_problem_segment("%1. %2");
		else Problems__issue_problem_segment("%2");
		Problems__issue_problem_end();
	}

}
#line 302 "inform7/values-module/Chapter 5/Dash.w"
;
	int real_found = FALSE;
	
{
#line 337 "inform7/values-module/Chapter 5/Dash.w"
	int any = FALSE;
	inv_token_problem_token *itpt;
	LOOP_OVER(itpt, inv_token_problem_token)
		if (Node__is(itpt->as_parsed, UNKNOWN_NT) == FALSE)
			if (itpt->already_described == FALSE) {
				itpt->already_described = TRUE;
				if (any == FALSE) {
					any = TRUE;
					Problems__issue_problem_begin(Task__syntax_tree(), "*");
					Problems__issue_problem_segment("I recognised:");
					Problems__issue_problem_end();
				}
				
{
#line 353 "inform7/values-module/Chapter 5/Dash.w"
	Problems__quote_wording_tinted_green(1, itpt->problematic_text);
	Problems__quote_spec(2, itpt->as_parsed);
	Problems__issue_problem_begin(Task__syntax_tree(), "****");
	if (Specifications__is_value(itpt->as_parsed)) {
		kind *K = Specifications__to_kind(itpt->as_parsed);
		int changed = FALSE;
		K = Kinds__substitute(K, NULL, &changed, FALSE);
		Problems__quote_kind(3, K);
		if (Kinds__eq(K, K_real_number)) real_found = TRUE;
		if (Lvalues__is_lvalue(itpt->as_parsed))
			
{
#line 372 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment("%1 = %2, holding %3");

}
#line 363 "inform7/values-module/Chapter 5/Dash.w"

		else if (Node__is(itpt->as_parsed, PHRASE_TO_DECIDE_VALUE_NT))
			
{
#line 375 "inform7/values-module/Chapter 5/Dash.w"
	char *seg = "%1 = an instruction to work out %3";
	if (K == NULL) seg = "%1 = a phrase";
	parse_node *found_invl = itpt->as_parsed->down;
	parse_node *inv;
	LOOP_THROUGH_ALTERNATIVES(inv, found_invl) {
		LOG("$e\n", inv);
		if (Dash__reading_passed(inv) == FALSE) {
			seg = "%1 = an instruction I think should work out %3, "
				"but which I can't make sense of";
			for (int i=0; i<Invocations__get_no_tokens(inv); i++) {
				parse_node *tok = Invocations__get_token_as_parsed(inv, i);
				if (Node__is(tok, UNKNOWN_NT)) {
					Problems__quote_wording(4, Node__get_text(tok));
					seg = "%1 = an instruction I think should work out %3, "
						"but which I can't perform because '%4' doesn't make sense here";
					break;
				}
			}
		}
	}
	Problems__issue_problem_segment(seg);

}
#line 365 "inform7/values-module/Chapter 5/Dash.w"

		else
			
{
#line 398 "inform7/values-module/Chapter 5/Dash.w"
	char *seg = "%1 = %3";
	if (Rvalues__is_CONSTANT_construction(itpt->as_parsed, CON_property)) {
		property *prn = Node__get_constant_property(itpt->as_parsed);
		if (Properties__is_value_property(prn)) {
			binary_predicate *bp = ValueProperties__get_stored_relation(prn);
			if (bp) {
				seg = "%1 = %3, which is used to store %4, "
					"but is not the same thing as the relation itself";
				Problems__quote_relation(4, bp);
			}
		}
	}
	Problems__issue_problem_segment(seg);

}
#line 367 "inform7/values-module/Chapter 5/Dash.w"
;
	} else Problems__issue_problem_segment("%1 = %2");
	Problems__issue_problem_end();

}
#line 349 "inform7/values-module/Chapter 5/Dash.w"
;
			}

}
#line 304 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 439 "inform7/values-module/Chapter 5/Dash.w"
	int unknowns = 0;
	inv_token_problem_token *itpt;
	LOOP_OVER(itpt, inv_token_problem_token)
		if ((Node__is(itpt->as_parsed, UNKNOWN_NT)) &&
			(itpt->new_name == FALSE))
			if (itpt->already_described == FALSE) {
				itpt->already_described = TRUE;
				if (unknowns < 5) {
					Problems__quote_wording_tinted_red(++unknowns,
						itpt->problematic_text);
				}
			}
	if (unknowns > 0) {
		Problems__issue_problem_begin(Task__syntax_tree(), "*");
		char *chunk = "";
		switch (unknowns) {
			case 1: chunk = "But I didn't recognise '%1'."; break;
			case 2: chunk = "But I didn't recognise '%1' or '%2'."; break;
			case 3: chunk = "But I didn't recognise '%1', '%2' or '%3'."; break;
			case 4: chunk = "But I didn't recognise '%1', '%2', '%3' or '%4'."; break;
			default: chunk = "But I didn't recognise '%1', '%2', '%3', '%4' and so on."; break;
		}
		Problems__issue_problem_segment(chunk);
		Problems__issue_problem_end();
	}

}
#line 305 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 413 "inform7/values-module/Chapter 5/Dash.w"
	int unknowns = 0;
	inv_token_problem_token *itpt;
	LOOP_OVER(itpt, inv_token_problem_token)
		if ((Node__is(itpt->as_parsed, UNKNOWN_NT)) && (itpt->new_name))
			if (itpt->already_described == FALSE) {
				itpt->already_described = TRUE;
				if (unknowns < 5) {
					Problems__quote_wording_tinted_red(++unknowns,
						itpt->problematic_text);
				}
			}
	if (unknowns > 0) {
		Problems__issue_problem_begin(Task__syntax_tree(), "*");
		char *chunk = "";
		switch (unknowns) {
			case 1: chunk = "The name '%1' doesn't yet exist."; break;
			case 2: chunk = "The names '%1' and '%2' don't yet exist."; break;
			case 3: chunk = "The names '%1', '%2' and '%3' don't yet exist."; break;
			case 4: chunk = "The names '%1', '%2', '%3' and '%4' don't yet exist."; break;
			default: chunk = "The names '%1', '%2', '%3', '%4', and so on, don't yet exist."; break;
		}
		Problems__issue_problem_segment(chunk);
		Problems__issue_problem_end();
	}

}
#line 306 "inform7/values-module/Chapter 5/Dash.w"
;
	if (real_found) 
{
#line 466 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_begin(Task__syntax_tree(), "*");
	Problems__issue_problem_segment(
		" %PNote that Inform's kinds 'number' and 'real number' are not "
		"interchangeable. A 'number' like 7 can be used where a 'real "
		"number' is expected - it becomes 7.000 - but not vice versa. "
		"Use 'R to the nearest whole number' if you want to make a "
		"conversion.");
	Problems__issue_problem_end();

}
#line 307 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 275 "inform7/values-module/Chapter 5/Dash.w"
;
			TextSubstitutions__it_is_worth_adding();
			backtraced_problem_count = problem_count;
		}
	}

}
#line 255 "inform7/values-module/Chapter 5/Dash.w"
;

	unique_DR_call_identifier = outer_id;
	return return_value;
}

#line 494 "inform7/values-module/Chapter 5/Dash.w"
int Dash__typecheck_recursive_inner(parse_node *p, parse_node *context, int consider_alternatives) {
	LOG_DASH("(3)");
	switch (p->node_type) {
		case CONDITION_CONTEXT_NT: 			
{
#line 521 "inform7/values-module/Chapter 5/Dash.w"
	return SWITCH_CONTEXT_AND_RECURSE(p);

}
#line 497 "inform7/values-module/Chapter 5/Dash.w"
;

		case RVALUE_CONTEXT_NT: 			
{
#line 521 "inform7/values-module/Chapter 5/Dash.w"
	return SWITCH_CONTEXT_AND_RECURSE(p);

}
#line 499 "inform7/values-module/Chapter 5/Dash.w"
;
		case MATCHING_RVALUE_CONTEXT_NT: 	
{
#line 564 "inform7/values-module/Chapter 5/Dash.w"
	int rv = SWITCH_CONTEXT_AND_RECURSE(p);
	if (rv != NEVER_MATCH)
		rv = Dash__worst_case(rv,
			Dash__compatible_with_description(p->down,
				Node__get_token_to_be_parsed_against(p)));
	return rv;

}
#line 500 "inform7/values-module/Chapter 5/Dash.w"
;
		case SPECIFIC_RVALUE_CONTEXT_NT: 	
{
#line 588 "inform7/values-module/Chapter 5/Dash.w"
	int rv = SWITCH_CONTEXT_AND_RECURSE(p);
	if (rv != NEVER_MATCH) {
		kind *K = Specifications__to_kind(p->down);
		if ((Kinds__Behaviour__uses_block_values(K) == FALSE) &&
			(Node__is(p->down, CONSTANT_NT))) {
			parse_node *val = Node__get_token_to_be_parsed_against(p);
			if (!(Rvalues__compare_CONSTANT(p->down, val)))
				
{
#line 663 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p->down));
	Problems__quote_spec(3, p->down);
	Problems__quote_spec(4, val);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NotExactValueWanted));
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting that '%2' would be the specific "
		"value '%4'.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 595 "inform7/values-module/Chapter 5/Dash.w"
;
		} else {
			rv = Dash__worst_case(rv, SOMETIMES_MATCH);
			LOGIF(MATCHING, "dropping to sometimes level for value comparison\n");
		}
	}
	return rv;

}
#line 501 "inform7/values-module/Chapter 5/Dash.w"
;
		case VOID_CONTEXT_NT: 				
{
#line 608 "inform7/values-module/Chapter 5/Dash.w"
	int rv = SWITCH_CONTEXT_AND_RECURSE(p);
	if (rv != NEVER_MATCH) {
		if (!(Node__is(p->down, PHRASE_TO_DECIDE_VALUE_NT))) {
			
{
#line 676 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p->down));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting that '%2' would be a phrase.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 611 "inform7/values-module/Chapter 5/Dash.w"
;
		}
	}
	return rv;

}
#line 502 "inform7/values-module/Chapter 5/Dash.w"
;

		case LVALUE_CONTEXT_NT: 			
{
#line 527 "inform7/values-module/Chapter 5/Dash.w"
	int rv = SWITCH_CONTEXT_AND_RECURSE(p);
	if (Lvalues__is_lvalue(p->down) == FALSE)
		
{
#line 619 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p->down));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ValueAsStorageItem));
	Problems__issue_problem_segment(
		"You wrote %1, but '%2' is a value, not a place where a value is "
		"stored. "
		"%PFor example, if 'The tally is a number that varies.', then "
		"I can 'increment the tally', but I can't 'increment 37' - the "
		"number 37 is always what it is. Similarly, I can't 'increment "
		"the number of people'. Phrases like 'increment' work only on "
		"stored values, like values that vary, or table entries.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 529 "inform7/values-module/Chapter 5/Dash.w"
;
	return rv;

}
#line 504 "inform7/values-module/Chapter 5/Dash.w"
;
		case LVALUE_TR_CONTEXT_NT: 			
{
#line 535 "inform7/values-module/Chapter 5/Dash.w"
	int rv = SWITCH_CONTEXT_AND_RECURSE(p);
	if (Node__is(p->down, TABLE_ENTRY_NT) == FALSE)
		
{
#line 635 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p->down));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ValueAsTableReference));
	Problems__issue_problem_segment(
		"You wrote %1, but '%2' is a value, not a reference to an entry "
		"in a table.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 537 "inform7/values-module/Chapter 5/Dash.w"
;
	return rv;

}
#line 505 "inform7/values-module/Chapter 5/Dash.w"
;
		case LVALUE_LOCAL_CONTEXT_NT: 		
{
#line 541 "inform7/values-module/Chapter 5/Dash.w"
	int rv = SWITCH_CONTEXT_AND_RECURSE(p);
	if (Node__is(p->down, LOCAL_VARIABLE_NT) == FALSE)
		
{
#line 646 "inform7/values-module/Chapter 5/Dash.w"
	if (TEST_DASH_MODE(ISSUE_LOCAL_PROBLEMS_DMODE)) {
		THIS_IS_AN_ORDINARY_PROBLEM;
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(p));
		if (Specifications__is_kind_like(p->down))
			Problems__quote_text(3, "a kind of value");
		else
			Problems__quote_kind_of(3, p->down);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ExistingVarNotFound));
		Problems__issue_problem_segment(
			"In the sentence %1, I was expecting that '%2' would be the "
			"name of a temporary value, but it turned out to be %3.");
		Problems__issue_problem_end();
	}
	return NEVER_MATCH;

}
#line 543 "inform7/values-module/Chapter 5/Dash.w"
;
	return rv;

}
#line 506 "inform7/values-module/Chapter 5/Dash.w"
;

		case NEW_LOCAL_CONTEXT_NT: 			
{
#line 705 "inform7/values-module/Chapter 5/Dash.w"
	kind *K = Node__get_kind_required_by_context(p);
	parse_node *check = p->down;
	if (Node__is(check, AMBIGUITY_NT)) check = check->down;
	if (LocalVariables__permit_as_new_local(check, FALSE)) {
		if (kind_of_var_to_create) *kind_of_var_to_create = K;
		return ALWAYS_MATCH;
	}
	
{
#line 722 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	if (Specifications__is_kind_like(p->down))
		Problems__quote_text(3, "a kind of value");
	else
		Problems__quote_kind_of(3, p->down);
	Problems__quote_kind(4, K);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_KindOfVariable));
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting that '%2' would be a new "
		"variable name (to hold %4), but it turned out to be %3.");
	Problems__issue_problem_end();

}
#line 712 "inform7/values-module/Chapter 5/Dash.w"
;
	return NEVER_MATCH;

}
#line 508 "inform7/values-module/Chapter 5/Dash.w"
;

		default:							
{
#line 746 "inform7/values-module/Chapter 5/Dash.w"
	kind *kind_needed = NULL;
	int condition_context = FALSE;
	if (context) {
		kind_needed = Node__get_kind_required_by_context(context);
		if ((Node__is(context, CONDITION_CONTEXT_NT)) ||
			(Node__is(context, LOGICAL_AND_NT)) ||
			(Node__is(context, LOGICAL_OR_NT)) ||
			(Node__is(context, LOGICAL_NOT_NT)) ||
			(Node__is(context, LOGICAL_TENSE_NT)))
			condition_context = TRUE;
	}
	LOG_DASH("(4)");

	int outcome = ALWAYS_MATCH;
	if ((consider_alternatives) && (p->next_alternative))
		
{
#line 795 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4A)");
	parse_node *list_of_possible_readings[MAX_INVOCATIONS_PER_PHRASE];
	int no_of_possible_readings = 0;
	int no_of_passed_readings = 0;

	
{
#line 819 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4A.a)");
	parse_node *alt;
	LOOP_THROUGH_ALTERNATIVES(alt, p)
		if ((Node__is(alt, INVOCATION_NT)) &&
			(Node__get_phrase_invoked(alt) != Functions__defn_being_compiled()))
			
{
#line 842 "inform7/values-module/Chapter 5/Dash.w"
	if (no_of_possible_readings >= MAX_INVOCATIONS_PER_PHRASE) {
		THIS_IS_AN_ORDINARY_PROBLEM;
		Problems__quote_wording(1, Node__get_text(p));
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_AmbiguitiesTooDeep));
		Problems__issue_problem_segment(
			"The phrase %1 is too complicated for me to disentangle without "
			"running very, very slowly as I check many ambiguities in it. There "
			"ought to be some way to simplify things for me?");
		Problems__issue_problem_end();
		return NEVER_MATCH;
	}
	list_of_possible_readings[no_of_possible_readings++] = alt;
	Dash__clear_flags(alt);

}
#line 824 "inform7/values-module/Chapter 5/Dash.w"
;
	LOOP_THROUGH_ALTERNATIVES(alt, p)
		if (!((Node__is(alt, INVOCATION_NT)) &&
			(Node__get_phrase_invoked(alt) != Functions__defn_being_compiled())))
			
{
#line 842 "inform7/values-module/Chapter 5/Dash.w"
	if (no_of_possible_readings >= MAX_INVOCATIONS_PER_PHRASE) {
		THIS_IS_AN_ORDINARY_PROBLEM;
		Problems__quote_wording(1, Node__get_text(p));
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_AmbiguitiesTooDeep));
		Problems__issue_problem_segment(
			"The phrase %1 is too complicated for me to disentangle without "
			"running very, very slowly as I check many ambiguities in it. There "
			"ought to be some way to simplify things for me?");
		Problems__issue_problem_end();
		return NEVER_MATCH;
	}
	list_of_possible_readings[no_of_possible_readings++] = alt;
	Dash__clear_flags(alt);

}
#line 828 "inform7/values-module/Chapter 5/Dash.w"
;
	LOGIF(MATCHING, "Resolving %d possible readings:\n", no_of_possible_readings);
	for (int i=0; i<no_of_possible_readings; i++)
		LOGIF(MATCHING, "Possibility (P%d) $e\n", i, list_of_possible_readings[i]);

}
#line 800 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 862 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4A.b)");
	for (int ref = 0; ref<no_of_possible_readings; ref++) {
		parse_node *inv = list_of_possible_readings[ref];

		
{
#line 888 "inform7/values-module/Chapter 5/Dash.w"
	LOGIF(MATCHING, "(P%d) Trying <%W>: $e\n", ref, Node__get_text(inv), inv);

	BEGIN_DASH_MODE;
	DASH_MODE_EXIT(ISSUE_PROBLEMS_DMODE);
	int rv = Dash__typecheck_recursive(inv, context, FALSE);
	END_DASH_MODE;

	Dash__set_flag(inv, TESTED_DASHFLAG);
	if (rv != NEVER_MATCH) {
		Dash__set_flag(inv, PASSED_DASHFLAG);
		outcome = Dash__worst_case(outcome, rv);
	}

}
#line 866 "inform7/values-module/Chapter 5/Dash.w"
;
		LOGIF(MATCHING, "(P%d) %s: $e\n", ref, Dash__verdict_to_text(inv), inv);

		if (Dash__test_flag(inv, PASSED_DASHFLAG)) {
			no_of_passed_readings++;
			if (Dash__test_flag(inv, UNPROVEN_DASHFLAG) == FALSE) break;
		}
		if (Dash__problems_have_been_issued()) break; 
	}
	LOGIF(MATCHING, "List %s: ", (no_of_passed_readings > 0)?"passed":"failed");
	for (int i=0; i<no_of_possible_readings; i++) {
		parse_node *inv = list_of_possible_readings[i];
		LOGIF(MATCHING, "%s ", Dash__quick_verdict_to_text(inv));
	}
	LOGIF(MATCHING, "|\n");

}
#line 801 "inform7/values-module/Chapter 5/Dash.w"
;
	if (Dash__problems_have_been_issued()) return NEVER_MATCH;
	if (no_of_passed_readings > 0) 
{
#line 905 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4A.c)");
	
{
#line 929 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4A.c.1)");
	int invocational = TRUE;
	if (Node__is(Dash_ambiguity_list, AMBIGUITY_NT)) invocational = FALSE;

	LOGIF(MATCHING, "Winnow %s from $T\n",
		(invocational)?"invocationally":"regularly", Dash_ambiguity_list);

	if (invocational) {
		int dubious = FALSE;
		for (int ref = 0; ref<no_of_possible_readings; ref++) {
			parse_node *inv = list_of_possible_readings[ref];
			if (Node__is(inv, INVOCATION_NT) == FALSE)
				dubious = TRUE;
		}
		if (dubious) 
{
#line 987 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_number(2, &no_of_possible_readings);
	Problems__quote_wording(3, Node__get_text(list_of_possible_readings[0]));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_DubiousAmbiguity));
	Problems__issue_problem_segment(
		"The phrase %1 is ambiguous in a way that I can't sort out. "
		"I can see %2 different meanings of '%3', and no good way to choose.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 943 "inform7/values-module/Chapter 5/Dash.w"
;
	}

	if (invocational) Dash_ambiguity_list->down = NULL;

	parse_node *last_survivor = NULL;
	for (int ref = 0; ref<no_of_possible_readings; ref++) {
		parse_node *inv = list_of_possible_readings[ref];
		inv->next_alternative = NULL;
		if (Dash__test_flag(inv, PASSED_DASHFLAG)) {
			if (invocational) {
				if (last_survivor) last_survivor->next_alternative = inv;
				else Dash_ambiguity_list->down = inv;
				last_survivor = inv;
			} else {
				parse_node *link = Dash_ambiguity_list->next;
				Node__copy(Dash_ambiguity_list, inv);
				Dash_ambiguity_list->next = link;
				Dash_ambiguity_list->next_alternative = NULL;
				break;
			}
		}
	}

	if (invocational) {
		p = Dash_ambiguity_list->down;
		int nfi = -1, number_ambiguity = FALSE;
		parse_node *inv;
		LOOP_THROUGH_ALTERNATIVES(inv, p)
			if (Node__is(inv, INVOCATION_NT)) {
				int nti = Invocations__get_no_tokens(inv);
				if (nfi == -1) nfi = nti;
				else if (nfi != nti) number_ambiguity = TRUE;
			}

		if (number_ambiguity) 
{
#line 1007 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnequalValueAmbiguity));
	Problems__issue_problem_segment(
		"The phrase %1 is ambiguous in a way that I can't disentangle. "
		"It has more than one plausible interpretation, such that it "
		"would only be possible to tell which is valid at run-time: "
		"ordinarily that would be fine, but because the different "
		"interpretations are so different (and involve different "
		"numbers of values being used) there's no good way to cope. "
		"Try rewording one of the phrases which caused this clash: "
		"there's a good chance the problem will then go away.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 978 "inform7/values-module/Chapter 5/Dash.w"
;
	}
	LOGIF(MATCHING, "After winnowing, CS is $T\n", current_sentence);

}
#line 906 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 1028 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4A.c.2)");
	parse_node *inv;
	LOOP_THROUGH_ALTERNATIVES(inv, p)
		if (Node__is(inv, INVOCATION_NT))
			if (Dash__set_up_any_local_required(inv) == NEVER_MATCH)
				return NEVER_MATCH;

}
#line 907 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 803 "inform7/values-module/Chapter 5/Dash.w"

	else 
{
#line 1038 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4A.d)");
	THIS_IS_AN_ORDINARY_PROBLEM;
	if (InvocationLists__length(p) == 0) return NEVER_MATCH;

	LOGIF(MATCHING, "All possibilities failed: issuing problem\n");
	return Dash__failed(list_of_possible_readings, no_of_possible_readings,
		context, kind_needed);

}
#line 804 "inform7/values-module/Chapter 5/Dash.w"
;
	LOGIF(MATCHING, "Ambiguity resolved to: $E", p);

}
#line 761 "inform7/values-module/Chapter 5/Dash.w"

	else
		
{
#line 772 "inform7/values-module/Chapter 5/Dash.w"
	switch (p->node_type) {
		case PHRASE_TO_DECIDE_VALUE_NT:
			outcome = Dash__typecheck_recursive(p->down, context, TRUE);
			break;

		case INVOCATION_LIST_NT: case INVOCATION_LIST_SAY_NT: case AMBIGUITY_NT:
			if (p->down == NULL) 
{
#line 2073 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_A_GROSS_PROBLEM;
	if (Preform__parse_nt_against_word_range(structural_phrase_problem_diagnosis_NTM, Node__get_text(p), NULL, NULL) == FALSE) {
		if (Wordings__mismatched_brackets(Node__get_text(p))) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnpairedBrackets),
				"this is a phrase which I don't recognise",
				"perhaps because it uses brackets '(' and ')' or braces '{' and '}' "
				"in a way that doesn't make sense to me. Each open '(' or '{' has "
				"to have a matching ')' or '}'.");
		} else {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnknownPhrase),
				"this is a phrase which I don't recognise",
				"possibly because it is one you meant to define but never got round "
				"to, or because the wording is wrong (see the Phrasebook section of "
				"the Index to check). Alternatively, it may be that the text "
				"immediately previous to this was a definition whose ending, normally "
				"a full stop, is missing?");
		}
	}
	return NEVER_MATCH;

}
#line 778 "inform7/values-module/Chapter 5/Dash.w"
;
			BEGIN_DASH_MODE;
			Dash_ambiguity_list = p;
			outcome = Dash__typecheck_recursive(p->down, context, TRUE);
			END_DASH_MODE;
			break;

		case INVOCATION_NT: 
{
#line 1057 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I)");
	int no_gross_problems_thrown_before = no_gross_problems_thrown;
	int no_interesting_problems_thrown_before = no_interesting_problems_thrown;
	int qualified = FALSE;
	parse_node *inv = p;
	ParseInvocations__parse_within_inv(inv);
	Dash__set_flag(inv, TESTED_DASHFLAG);
	id_body *idb = Node__get_phrase_invoked(inv);
	if (idb) {
		Node__set_kind_resulting(inv, IDTypeData__get_return_kind(&(idb->type_data)));

		
		if (outcome != NEVER_MATCH) 
{
#line 1107 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.a)");
	if (IDTypeData__arithmetic_operation(idb) == TOTAL_OPERATION)
		
{
#line 1117 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.a.1)");
	parse_node *P = Invocations__get_token_as_parsed(inv, 0);
	int rv = Dash__typecheck_recursive(P, NULL, TRUE);
	if ((rv != NEVER_MATCH) && (Rvalues__is_CONSTANT_construction(P, CON_property))) {
		property *prn = Rvalues__to_property(P);
		if (Properties__is_value_property(prn))
			Node__set_kind_resulting(inv, ValueProperties__kind(prn));
		else {
			THIS_IS_AN_INTERESTING_PROBLEM {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TotalEitherOr),
					"this seems to be an attempt to total up an either/or property",
					"and by definition such a property has nothing to total.");
			}
		}
	} else 
{
#line 1138 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.a.1) failed as nonproperty");
	if (Kinds__get_construct(Node__get_kind_of_value(P)) == CON_table_column) {
		THIS_IS_AN_INTERESTING_PROBLEM {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TotalTableColumn),
				"this seems to be an attempt to total up the column of a table",
				"whereas it's only legal to use 'total' for properties.");
		}
	}
	outcome = NEVER_MATCH;

}
#line 1131 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 1109 "inform7/values-module/Chapter 5/Dash.w"

	else if (IDTypeData__is_arithmetic_phrase(idb)) 
{
#line 1151 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.a.2)");
	int op_number = IDTypeData__arithmetic_operation(idb);
	LOGIF(MATCHING, "Arithmetic operation <op-%d>\n", op_number);

	parse_node *L, *R;
	kind *kind_wanted, *left_kind, *right_kind, *kind_produced;
	
{
#line 1166 "inform7/values-module/Chapter 5/Dash.w"
	L = Invocations__get_token(inv, 0);
	left_kind = Dash__fix_arithmetic_operand(L);
	if (Kinds__Dimensions__arithmetic_op_is_unary(op_number)) {
		R = NULL; right_kind = NULL;
	} else {
		R = Invocations__get_token(inv, 1);
		right_kind = Dash__fix_arithmetic_operand(R);
	}
	if (((left_kind) && (Kinds__Behaviour__is_quasinumerical(left_kind) == FALSE)) ||
		((right_kind) && (Kinds__Behaviour__is_quasinumerical(right_kind) == FALSE)))
		kind_produced = NULL;
	else
		kind_produced = Kinds__Dimensions__arithmetic_on_kinds(left_kind, right_kind, op_number);
	kind_wanted = kind_needed;

}
#line 1157 "inform7/values-module/Chapter 5/Dash.w"
;
	LOGIF(MATCHING, "%u (~) %u = %u\n", left_kind, right_kind, kind_produced);

	if (kind_produced) Node__set_kind_resulting(inv, kind_produced);
	else 
{
#line 1187 "inform7/values-module/Chapter 5/Dash.w"
	if ((left_kind) && (Kinds__eq(left_kind, K_value) == FALSE) &&
		(right_kind) && (Kinds__eq(right_kind, K_value) == FALSE)) {
		THIS_IS_AN_INTERESTING_PROBLEM {
			LOG("So the inv subtree is:\n$T\n", inv);
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(L));
			Problems__quote_wording(3, Node__get_text(R));
			Problems__quote_kind(4, left_kind);
			Problems__quote_kind(5, right_kind);
			switch(op_number) {
				case PLUS_OPERATION: Problems__quote_text(6, "adding"); Problems__quote_text(7, "to"); break;
				case MINUS_OPERATION: Problems__quote_text(6, "subtracting"); Problems__quote_text(7, "from"); break;
				case TIMES_OPERATION: Problems__quote_text(6, "multiplying"); Problems__quote_text(7, "by"); break;
				case DIVIDE_OPERATION:
				case REMAINDER_OPERATION: Problems__quote_text(6, "dividing"); Problems__quote_text(7, "by"); break;
				case APPROXIMATE_OPERATION: Problems__quote_text(6, "rounding"); Problems__quote_text(7, "to"); break;
			}
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadArithmetic));
			Problems__issue_problem_segment(
				"You wrote %1, but that seems to involve %6 %4 ('%2') %7 %5 ('%3'), "
				"which is not good arithmetic.");
			Problems__issue_problem_end();
		}
	}
	outcome = NEVER_MATCH;

}
#line 1161 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 1110 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 1069 "inform7/values-module/Chapter 5/Dash.w"
;
		if (outcome != NEVER_MATCH) 
{
#line 1224 "inform7/values-module/Chapter 5/Dash.w"
	if (IDTypeData__is_arithmetic_phrase(idb) == FALSE) {
		LOG_DASH("(4I.b)");
		int i, exit_at_once = FALSE;
		for (i=0; i<Invocations__get_no_tokens(inv); i++) {
			LOGIF(MATCHING, "(4I.b) trying argument %d (prior to this, best possible: %d)\n",
				i, outcome);
			Invocations__set_token_check_to_do(inv, i, NULL);
			
{
#line 1239 "inform7/values-module/Chapter 5/Dash.w"
	parse_node *ith_spec = idb->type_data.token_sequence[i].to_match;
	if ((idb->type_data.token_sequence[i].construct == KIND_NAME_IDTC) && (outcome != NEVER_MATCH))
		
{
#line 1318 "inform7/values-module/Chapter 5/Dash.w"
	outcome = NEVER_MATCH;
	parse_node *ith_token = Invocations__get_token_as_parsed(inv, i);
	LOGIF(MATCHING, "(4I.b) thinking about reparsing: $P\n", ith_token);
	int warned_already = FALSE;
	if (Node__is(ith_token, AMBIGUITY_NT)) ith_token = ith_token->down;
	if ((Node__is(ith_token, UNKNOWN_NT)) ||
		(Specifications__is_description(ith_token)) ||
		(Rvalues__is_CONSTANT_construction(ith_token, CON_property)) ||
		(Specifications__is_kind_like(ith_token)) ||
		((IDTypeData__is_a_let_assignment(idb) == FALSE) &&
			(Node__is(ith_token, PHRASE_TO_DECIDE_VALUE_NT)))) {
		wording W = Node__get_text(ith_token);

		kind *K = NULL;
		parse_node *reparsed = NULL;
		if (Preform__parse_nt_against_word_range(s_type_expression_NTM, W, NULL, NULL)) reparsed = most_recent_result_p;
		if (Specifications__is_kind_like(reparsed))
			K = Specifications__to_kind(reparsed);
		if ((K == NULL) && (Preform__parse_nt_against_word_range(k_kind_NTM, W, NULL, NULL))) K = most_recent_result_p;
		if (K == NULL) {
			if ((Preform__parse_nt_against_word_range(value_property_name_NTM, W, NULL, NULL)) &&
				(ValueProperties__coincides_with_kind(most_recent_result_p)))
				K = ValueProperties__kind(most_recent_result_p);
		}

		LOGIF(MATCHING, "(4I.b) reparsed as: %u (vs spec $P)\n", K, ith_spec);
		if ((K) && (Specifications__is_kind_like(ith_spec))) {
			kind *ikind = Specifications__to_kind(ith_spec);
			if (Kinds__Behaviour__definite(K)) {
				if (Kinds__compatible(K, ikind) == ALWAYS_MATCH) {
					LOGIF(MATCHING, "(4I.b) allows name-of token: $P\n", reparsed);
					Invocations__set_token_as_parsed(inv, i, Node__duplicate(reparsed));
					outcome = ALWAYS_MATCH;
				} else {
					THIS_IS_AN_ORDINARY_PROBLEM {
						warned_already = TRUE;
						Problems__quote_source(1, current_sentence);
						Problems__quote_wording(2, W);
						Problems__quote_kind(3, ikind);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NameOfKindMismatch));
						Problems__issue_problem_segment(
							"You wrote %1, but although '%2' is the name of a kind, "
							"it isn't the name of a kind of %3, which this phrase needs.");
						Problems__issue_problem_end();
					}
				}
			} else {
				THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM {
					warned_already = TRUE;
					Problems__quote_source(1, current_sentence);
					Problems__quote_wording(2, W);
					Problems__quote_kind(3, ikind);
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadLocalKOV));
					Problems__issue_problem_segment(
						"You wrote %1, but although '%2' is the name of a kind, "
						"it isn't a definite kind and is instead a general "
						"description which might apply to many different kinds. "
						"(For example, 'let R be a relation' is vague because it doesn't "
						"make clear what R will relate - 'let R be a relation of numbers' "
						"would be fine.)");
					Problems__issue_problem_end();
				}
			}
		}
	}
	ith_token = Invocations__get_token_as_parsed(inv, i);
	if ((!Specifications__is_kind_like(ith_token)) && (warned_already == FALSE)) {
		THIS_IS_AN_ORDINARY_PROBLEM {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(ith_token));
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NameOfKindIsnt));
			Problems__issue_problem_segment(
				"You wrote %1, but although '%2' does have a meaning, "
				"it isn't the name of a kind, which this phrase needs.");
			Problems__issue_problem_end();
		}
	}

}
#line 1241 "inform7/values-module/Chapter 5/Dash.w"

	else {
		int save_kcm = kind_checker_mode;
		kind_checker_mode = MATCH_KIND_VARIABLES_AS_UNIVERSAL;
		kind *create = NULL;
		BEGIN_DASH_MODE;
		DASH_MODE_EXIT(ISSUE_PROBLEMS_DMODE);
		DASH_MODE_CREATE(&create);
		int rv = Dash__typecheck_recursive(Invocations__get_token(inv, i), context, TRUE);
		END_DASH_MODE;
		switch(rv) {
			case NEVER_MATCH:
				LOGIF(MATCHING, "(4I.b) on %W failed at token %d\n", Node__get_text(p), i);
				outcome = NEVER_MATCH;
				if (Dash__problems_have_been_issued()) exit_at_once = TRUE;
				break;
			case SOMETIMES_MATCH:
				LOGIF(MATCHING, "(4I.b) on %W qualified at token %d\n", Node__get_text(p), i);
				Invocations__set_token_check_to_do(inv, i, ith_spec);
				qualified = TRUE;
				break;
		}
		kind_checker_mode = save_kcm;
		if (create) {
			if ((CompileBlocksAndLines__compiling_single_line_block()) &&
				(IDTypeData__is_a_let_assignment(idb))) {
				THIS_IS_AN_INTERESTING_PROBLEM {
					Problems__quote_source(1, current_sentence);
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LetCreatedInIf));
					Problems__issue_problem_segment(
						"You wrote %1, but when a temporary value is created "
						"inside an 'if ..., ...' or an 'otherwise ...', it only "
						"lasts until that line is complete - which means it "
						"can never be used for anything, because it goes away "
						"as soon as created. To make something more durable, "
						"create it before the 'if' or 'otherwise'.");
					Problems__issue_problem_end();
				}
			}
			Invocations__set_token_variable_kind(inv, i, create);
		}
	}

}
#line 1231 "inform7/values-module/Chapter 5/Dash.w"
;
			if (exit_at_once) break;
		}
		LOGIF(MATCHING, "(4I.b) argument type matching %s\n",
			(outcome==NEVER_MATCH)?"failed":"passed");
	}

}
#line 1070 "inform7/values-module/Chapter 5/Dash.w"
;
		if (outcome != NEVER_MATCH) 
{
#line 1403 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.c)");
	int exit_at_once = FALSE;

	kind_variable_declaration *kvd_marker = LAST_OBJECT(kind_variable_declaration);

	if (IDTypeData__contains_variables(&(idb->type_data))) {
		kind_variable_declaration *save_most_recent_interpretation = most_recent_interpretation;
		int pass, save_kcm = kind_checker_mode;
		for (pass = 1; pass <= 2; pass++) {
			LOGIF(MATCHING, "(4I.c) prototype check pass %d\n", pass);
			if (Log__aspect_switched_on(MATCHING_DA)) Latticework__show_variables();
			if (pass == 1) kind_checker_mode = MATCH_KIND_VARIABLES_INFERRING_VALUES;
			else kind_checker_mode = MATCH_KIND_VARIABLES_AS_VALUES;
			int i;
			for (i=0; i<Invocations__get_no_tokens(inv); i++) {
				kind *Kt = IDTypeData__token_kind(&(idb->type_data), i);
				if ((Kt) &&
					(idb->type_data.token_sequence[i].construct != NEW_LOCAL_IDTC)) {
					parse_node *token_spec = Invocations__get_token_as_parsed(inv, i);
					kind *kind_read = Specifications__to_kind(token_spec);
					LOGIF(MATCHING, "Token %d: $P: kind %u: template %u\n", i,
						token_spec, kind_read, Kt);
					switch(Kinds__compatible(kind_read, Kt)) {
						case NEVER_MATCH:
							LOGIF(MATCHING, "(4I.c) failed at token %d\n", i);
							outcome = NEVER_MATCH;
							if (Dash__problems_have_been_issued()) exit_at_once = TRUE;
							break;
						case SOMETIMES_MATCH:
							outcome = Dash__worst_case(outcome, SOMETIMES_MATCH);
							
							LOGIF(MATCHING, "(4I.c) dropping to sometimes at token %d\n", i);
							break;
						case ALWAYS_MATCH:
							break;
					}
				}
				if (exit_at_once) break;
			}
			if (exit_at_once) break;
			if ((pass == 1) && (outcome != NEVER_MATCH)) {
				LOGIF(MATCHING, "(4I.c) prototype check passed\n");
				most_recent_interpretation = NULL;
				kind_variable_declaration *kvdm = kvd_marker;
				if (kvdm) kvdm = NEXT_OBJECT(kvdm, kind_variable_declaration);
				else kvdm = FIRST_OBJECT(kind_variable_declaration);
				while (kvdm) {
					kvdm->next = most_recent_interpretation;
					most_recent_interpretation = kvdm;
					kvdm = NEXT_OBJECT(kvdm, kind_variable_declaration);
				}
			}
		}
		kind_checker_mode = save_kcm;
		if (outcome != NEVER_MATCH) Node__set_kind_variable_declarations(inv, most_recent_interpretation);
		most_recent_interpretation = save_most_recent_interpretation;
	}

	if (Kinds__contains(Node__get_kind_resulting(inv), CON_KIND_VARIABLE)) {
		int changed = FALSE;
		kind *K = Kinds__substitute(Node__get_kind_resulting(inv), NULL, &changed, FALSE);
		if (changed) {
			LOGIF(MATCHING, "(4I.c) amended kind returned to %u\n", K);
			Node__set_kind_resulting(inv, K);
		} else 
{
#line 1471 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
	Problems__issue_problem_segment(
		"In the line %1, you seem to be using '%2' to produce a value, but "
		"it's not clear what kind of value this will be. It seems to use "
		"a phrase which has been declared wrongly, because the kind it decides "
		"is given only by a symbol which isn't otherwise defined.");
	Problems__issue_problem_end();
	outcome = NEVER_MATCH;

}
#line 1467 "inform7/values-module/Chapter 5/Dash.w"
;
	}

}
#line 1071 "inform7/values-module/Chapter 5/Dash.w"
;
		if (outcome != NEVER_MATCH) 
{
#line 1509 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.d)");
	if (IDTypeData__is_assignment_phrase(idb)) {
		parse_node *target = Invocations__get_token_as_parsed(inv, 0);
		parse_node *new_value = Invocations__get_token_as_parsed(inv, 1);

		parse_node *target_spec = idb->type_data.token_sequence[0].to_match;
		parse_node *new_value_spec = idb->type_data.token_sequence[1].to_match;

		local_variable *lvar = Lvalues__get_local_variable_if_any(target);
		if ((lvar) && (LocalVariables__protected(lvar)))
			outcome = NEVER_MATCH;
		else {
			if (Kinds__Behaviour__is_object(Specifications__to_kind(target_spec)))
				
{
#line 1536 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.d.1)");
	instance *target_wo = Rvalues__to_object_instance(target);
	property *prn = NULL;
	int make_check = FALSE;
	if (Kinds__eq(Node__get_kind_of_value(new_value_spec), K_value))
		
{
#line 1562 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.d.1.a)");
	instance *I = Rvalues__to_instance(new_value);
	if (I == NULL) outcome = NEVER_MATCH;
	else {
		prn = Properties__property_with_same_name_as(Instances__to_kind(I));
		if (prn == NULL) outcome = NEVER_MATCH;
		else make_check = TRUE;
	}

}
#line 1541 "inform7/values-module/Chapter 5/Dash.w"
;
	if (Rvalues__is_CONSTANT_construction(new_value_spec, CON_property))
		
{
#line 1586 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.d.1.b)");
	if (Rvalues__is_CONSTANT_construction(new_value, CON_property))
		prn = Rvalues__to_property(new_value);
	else if (Descriptions__number_of_adjectives_applied_to(new_value) == 1) {
		adjective *aph = AdjectivalPredicates__to_adjective(Descriptions__first_unary_predicate(new_value));
		if (AdjectiveAmbiguity__has_enumerative_meaning(aph))
			prn = Properties__property_with_same_name_as(Instances__to_kind(AdjectiveAmbiguity__has_enumerative_meaning(aph)));
		else if (AdjectiveAmbiguity__has_either_or_property_meaning(aph, NULL))
			prn = AdjectiveAmbiguity__has_either_or_property_meaning(aph, NULL);
	}
	make_check = TRUE;

}
#line 1543 "inform7/values-module/Chapter 5/Dash.w"
;
	if (make_check)
		
{
#line 1614 "inform7/values-module/Chapter 5/Dash.w"
	LOGIF(MATCHING, "Property appears to be $Y\n", prn);
	if (prn == NULL) {
		THIS_IS_AN_INTERESTING_PROBLEM {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(target));
			Problems__quote_wording(3, Node__get_text(new_value));
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible)); 
			Problems__issue_problem_segment(
				"You wrote %1, asking to change the object '%2'. This would "
				"make sense if '%3' were an either/or property like 'open' "
				"(or perhaps a named property value like 'blue') - but it "
				"isn't, so the change makes no sense.");
			Problems__issue_problem_end();
		}
	}
	if ((target_wo) && (prn) &&
		(PropertyPermissions__find(Instances__as_subject(target_wo), prn, TRUE) == NULL)) {
		THIS_IS_AN_INTERESTING_PROBLEM {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(target));
			Problems__quote_property(3, prn);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
			Problems__issue_problem_segment(
				"You wrote %1, but '%2' is not allowed to have the property '%3'.");
			Problems__issue_problem_end();
		}
	}

}
#line 1545 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 1522 "inform7/values-module/Chapter 5/Dash.w"
;

			if (idb->type_data.token_sequence[0].construct != NEW_LOCAL_IDTC)
				
{
#line 1648 "inform7/values-module/Chapter 5/Dash.w"
	kind *kind_wanted, *kind_found;
	LOGIF(MATCHING, "Check assignment of $P to $P\n", new_value, target);
	switch(Lvalues__get_storage_form(target_spec)) {
		case LOCAL_VARIABLE_NT: Problems__quote_text(6, "the name of"); break;
		case PROPERTY_VALUE_NT: Problems__quote_text(6, "a property whose kind of value is"); break;
		case NONLOCAL_VARIABLE_NT: Problems__quote_text(6, "a variable whose kind of value is"); break;
		case TABLE_ENTRY_NT: Problems__quote_text(6, "a table entry whose kind of value is"); break;
		case LIST_ENTRY_NT: Problems__quote_text(6, "an entry in a list whose kind of value is"); break;
		default: Problems__quote_text(6, "a stored value holding"); break;
	}
	kind_wanted = Specifications__to_kind(target);
	if (IDTypeData__is_assignment_phrase(idb))
		kind_wanted = Kinds__Dimensions__relative_kind(kind_wanted);
	kind_found = Specifications__to_kind(new_value);

	parse_node *new_invl = new_value->down;
	if (Node__is(new_invl, INVOCATION_LIST_NT)) {
		parse_node *new_inv;
		LOOP_THROUGH_ALTERNATIVES(new_inv, new_invl)
			if (Dash__test_flag(new_inv, PASSED_DASHFLAG)) break;
		if (new_inv) kind_found = Node__get_kind_resulting(new_inv);
	}
	LOGIF(MATCHING, "Kinds found: %u, wanted: %u\n", kind_found, kind_wanted);

	if (((K_understanding) && (Kinds__eq(kind_wanted, K_understanding)) &&
		(Kinds__eq(kind_found, K_understanding) == FALSE))
		|| (Kinds__compatible(kind_found, kind_wanted) == NEVER_MATCH)) {
		THIS_IS_AN_INTERESTING_PROBLEM {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(target));
			Problems__quote_kind(3, Specifications__to_kind(target));
			Problems__quote_wording(4, Node__get_text(new_value));
			Problems__quote_kind(5, Specifications__to_kind(new_value));
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ChangeToWrongValue));
			Problems__issue_problem_segment(
				"You wrote %1, but '%2' is supposed to be "
				"%6 %3, so it cannot be set equal to %4, whose kind is %5.");
			Problems__issue_problem_end();
		}
	}

}
#line 1525 "inform7/values-module/Chapter 5/Dash.w"
;
		}
	}

}
#line 1072 "inform7/values-module/Chapter 5/Dash.w"
;

		
		if (outcome != NEVER_MATCH) 
{
#line 1704 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.e)");
	int outcome_test = ALWAYS_MATCH;
	if (kind_needed) {
		LOGIF(MATCHING, "Checking returned %u against desired %u\n",
			Node__get_kind_resulting(inv), kind_needed);
		outcome_test = Kinds__compatible(
			Node__get_kind_resulting(inv), kind_needed);
	}
	switch (outcome_test) {
		case NEVER_MATCH: outcome = NEVER_MATCH; break;
		case SOMETIMES_MATCH: outcome = Dash__worst_case(outcome, SOMETIMES_MATCH); break;
	}

}
#line 1075 "inform7/values-module/Chapter 5/Dash.w"
;

		
		if (outcome != NEVER_MATCH) 
{
#line 1721 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.f)");
	if ((outcome != NEVER_MATCH) && (Node__get_phrase_options_invoked(inv))) {
		int cso = PhraseOptions__parse_invoked_options(
			inv, (TEST_DASH_MODE(ISSUE_PROBLEMS_DMODE))?FALSE:TRUE);
		if (cso == FALSE) outcome = NEVER_MATCH;
	}

}
#line 1078 "inform7/values-module/Chapter 5/Dash.w"
;
		if (outcome != NEVER_MATCH) 
{
#line 1744 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.g)");
	if ((IDTypeData__is_a_say_phrase(idb)) &&
		(Invocations__get_no_tokens(inv) == 1) &&
		(Lvalues__get_storage_form(Invocations__get_token_as_parsed(inv, 0)) == PROPERTY_VALUE_NT)) {
		Annotations__write_int(Invocations__get_token_as_parsed(inv, 0), record_as_self_ANNOT, TRUE);
		Invocations__mark_to_save_self(inv);
	}

}
#line 1079 "inform7/values-module/Chapter 5/Dash.w"
;
		if (outcome != NEVER_MATCH) 
{
#line 1760 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.h)");
	if (idb) {
		inchar32_t *required = IDTypeData__only_in(idb);
		if (required) {
			if (Wide__cmp(required, U"loop") == 0) {
				LOGIF(MATCHING, "Required to be inside loop body\n");
				if (CodeBlocks__inside_a_loop_body() == FALSE) {
					THIS_IS_AN_INTERESTING_PROBLEM {
						Problems__quote_source(1, current_sentence);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CantUseOutsideLoop));
						Problems__issue_problem_segment(
							"%1 makes sense only inside a 'while' or 'repeat' loop.");
						Problems__issue_problem_end();
					}
				}
			} else {
				LOGIF(MATCHING, "Required to be inside block '%w'\n", required);
				inchar32_t *actual = CodeBlocks__name_of_current_block();
				if ((actual) && (Wide__cmp(actual, U"unless") == 0)) actual = U"if";
				if ((actual == NULL) || (Wide__cmp(required, actual) != 0)) {
					THIS_IS_AN_INTERESTING_PROBLEM {
						Problems__quote_source(1, current_sentence);
						Problems__quote_wide_text(2, required);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CantUseOutsideStructure));
						Problems__issue_problem_segment(
							"%1 makes sense only inside a '%2' block.");
						Problems__issue_problem_end();
					}
				}
			}
		}
	}

}
#line 1080 "inform7/values-module/Chapter 5/Dash.w"
;
		if (outcome != NEVER_MATCH) 
{
#line 1794 "inform7/values-module/Chapter 5/Dash.w"
	if (global_compilation_settings.no_deprecated_features) {
		LOG_DASH("(4I.i)");
		if ((idb) && (idb->type_data.now_deprecated)) {
			THIS_IS_AN_INTERESTING_PROBLEM {
				Problems__quote_source(1, current_sentence);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible)); 
				Problems__issue_problem_segment(
					"'%1' uses a phrase which is now deprecated: you should rephrase "
					"to avoid the need for it. I'd normally allow this, but you have "
					"the 'Use no deprecated features' option set.");
				Problems__issue_problem_end();
			}
		}
	}

}
#line 1081 "inform7/values-module/Chapter 5/Dash.w"
;

		
		if ((outcome != NEVER_MATCH) && (consider_alternatives))
			outcome = Dash__worst_case(outcome, Dash__set_up_any_local_required(inv));
	}

	
	if (outcome == NEVER_MATCH) 
{
#line 1810 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.j) failure");
	if (no_gross_problems_thrown > no_gross_problems_thrown_before)
		Dash__set_flag(inv, GROSSLY_FAILED_DASHFLAG);
	else if (no_interesting_problems_thrown > no_interesting_problems_thrown_before)
		Dash__set_flag(inv, INTERESTINGLY_FAILED_DASHFLAG);
	if ((consider_alternatives) && (TEST_DASH_MODE(ISSUE_PROBLEMS_DMODE)))
		Dash__failed_one(inv, context, kind_needed);

}
#line 1089 "inform7/values-module/Chapter 5/Dash.w"

	else 
{
#line 1824 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4I.k) success");
	Dash__set_flag(inv, PASSED_DASHFLAG);
	if (qualified) {
		Dash__set_flag(inv, UNPROVEN_DASHFLAG);
		Invocations__mark_unproven(inv);
	}
	if (idb) {
		wording NW = ToPhraseFamily__doc_ref(idb->head_of_defn);
		if (Wordings__nonempty(NW)) {
			TEMPORARY_TEXT(pds)
			WRITE_TO(pds, "%+W", Wordings__one_word(Wordings__first_wn(NW)));
			if (Log__aspect_switched_on(PHRASE_USAGE_DA)) {
				DocReferences__doc_mark_used(pds,
					Wordings__first_wn(Node__get_text(inv)));
			}
			DISCARD_TEXT(pds)
		}
	}

}
#line 1090 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 785 "inform7/values-module/Chapter 5/Dash.w"
; break;

		default: 
{
#line 1848 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4S.a)");
	LOG_INDENT;

	outcome = Dash__typecheck_single_node(p, kind_needed, condition_context);
	LOG_OUTDENT;
	
{
#line 1873 "inform7/values-module/Chapter 5/Dash.w"
	if ((Node__is(p, TABLE_ENTRY_NT)) &&
		(Node__no_children(p) == 2) &&
		(kind_needed) &&
		(!(Node__is(context, LVALUE_TR_CONTEXT_NT)))) {
		THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_InexplicitTableEntryAsValue),
			"this form of table entry can only be used in certain special phrases",
			"because it doesn't explicitly refer to a single value. (You can see "
			"which phrases in the Phrasebook index: it's allowed wherever a 'table "
			"entry' is wanted.)");
		return NEVER_MATCH;
	}

}
#line 1853 "inform7/values-module/Chapter 5/Dash.w"
;

	LOG_DASH("(4S.b)");
	for (parse_node *arg = p->down; arg; arg = arg->next)
		outcome =
			Dash__worst_case(outcome,
				Dash__typecheck_recursive(arg, p, TRUE));
	if ((outcome != NEVER_MATCH) && (p->down)) {
		if (Node__is(p, LIST_ENTRY_NT))
			
{
#line 1889 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4S.c)");
	kind *K1 = Specifications__to_kind(p->down);
	kind *K2 = Specifications__to_kind(p->down->next);
	if (Kinds__unary_construction_material(K1) == NULL) {
		THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_EntryOfNonList),
			"that doesn't make sense to me as a list entry",
			"since the entry is taken from something which isn't a list.");
		return NEVER_MATCH;
	}
	if (Kinds__eq(K2, K_number) == FALSE) {
		THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NonNumericListEntry),
			"that doesn't make sense to me as a list entry",
			"because the indication of which entry is not a number. "
			"For instance, 'entry 3 of L' is allowed, but not 'entry "
			"\"six\" of L'. (List entries are numbered 1, 2, 3, ...)");
		return NEVER_MATCH;
	}

}
#line 1862 "inform7/values-module/Chapter 5/Dash.w"
;
		if (Node__is(p, PROPERTY_VALUE_NT))
			
{
#line 1915 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4S.d)");
	parse_node *the_property = p->down;
	kind *K1 = Specifications__to_kind(the_property);
	if (Kinds__get_construct(K1) != CON_property) 
{
#line 1943 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	Problems__quote_wording(3, Node__get_text(the_property));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
	Problems__issue_problem_segment(
		"In the sentence %1, it looks as if you intend '%2' to be a property "
		"of something, but there is no such property as '%3'.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 1918 "inform7/values-module/Chapter 5/Dash.w"
;
	property *prn = Rvalues__to_property(the_property);
	if (prn == NULL)
		internal_error("null property name in type checking");
	if (Properties__is_either_or(prn)) 
{
#line 1955 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_EitherOrAsValue));
	Problems__issue_problem_segment(
		"In the sentence %1, it looks as if you intend '%2' to be the value "
		"of a property of something, but that property has no value: it's "
		"something which an object either is or is not.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 1922 "inform7/values-module/Chapter 5/Dash.w"
;

	parse_node *the_owner = p->down->next;
	kind *K2 = Specifications__to_kind(the_owner);
	if ((K2 == NULL) || (Specifications__is_description(the_owner)))
		
{
#line 1967 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	int owner_quoted = TRUE;
	if ((Specifications__to_kind(the_owner)) &&
		(Descriptions__get_quantifier(the_owner) == NULL))
		Problems__quote_kind(3, Specifications__to_kind(the_owner));
	else if (Wordings__nonempty(Node__get_text(the_owner)))
		Problems__quote_wording(3, Node__get_text(the_owner));
	else owner_quoted = FALSE;
	LOG("Owner tree is $T\n", the_owner);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_PropertyOfKind2));
	if (owner_quoted) {
		if (Wordings__nonempty(Node__get_text(p)))
			Problems__issue_problem_segment(
				"In the sentence %1, it looks as if you intend '%2' to be a property, "
				"but '%3' is not specific enough about who or what the owner is. ");
		else
			Problems__issue_problem_segment(
				"In the sentence %1, it looks as if you intend to look up a property "
				"of something, but '%3' is not specific enough about who or what "
				"the owner is. ");
	} else {
		if (Wordings__nonempty(Node__get_text(p)))
			Problems__issue_problem_segment(
				"In the sentence %1, it looks as if you intend '%2' to be a property, "
				"but you're not specific enough about who or what the owner is. ");
		else
			Problems__issue_problem_segment(
				"In the sentence %1, it looks as if you intend to look up a property "
				"of something, but you're not specific enough about who or what "
				"the owner is. ");
	}
	Problems__issue_problem_segment(
		"%PSometimes this mistake is made because Inform mostly doesn't understand "
		"the English language habit of referring to something indefinite by a "
		"common noun - for instance, writing 'change the carrying capacity of "
		"the container to 10' throws Inform because it doesn't understand "
		"that 'the container' means one which has been discussed recently.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 1927 "inform7/values-module/Chapter 5/Dash.w"
;

	inference_subject *owning_subject = InferenceSubjects__from_specification(the_owner);
	if (owning_subject == NULL) owning_subject = KindSubjects__from_kind(K2);
	if (PropertyPermissions__find(owning_subject, prn, TRUE) == NULL) {
		if ((Kinds__Behaviour__is_object(K2) == FALSE) ||
			((Rvalues__is_object(the_owner)) &&
				(Rvalues__is_self_object_constant(the_owner) == FALSE)))
			
{
#line 2010 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, prn->name);
	Problems__quote_subject(3, owning_subject);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LookedUpForbiddenProperty));
	Problems__issue_problem_segment(
		"In the sentence %1, you seem to be looking up the '%2' property, "
		"but '%3' is not allowed to have that property. ");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 1935 "inform7/values-module/Chapter 5/Dash.w"
;
	}

}
#line 1864 "inform7/values-module/Chapter 5/Dash.w"
;
		if (Node__is(p, TABLE_ENTRY_NT))
			
{
#line 2024 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(4S.e)");
	if (Node__no_children(p) == 4) {
		kind *col_kind = Specifications__to_kind(p->down->next);
		kind *col_contents_kind = Kinds__unary_construction_material(col_kind);
		kind *key_kind = Specifications__to_kind(p->down->next->next);
		LOGIF(MATCHING, "Kinds: col %u, contents %u, key %u\n",
			col_kind, col_contents_kind, key_kind);
		if ((Kinds__get_construct(col_kind) != CON_table_column) ||
			(col_contents_kind == NULL)) {
			THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
				"that doesn't make sense to me as a table entry",
				"since the entry is taken from something which isn't a table.");
			return NEVER_MATCH;
		}
		if ((K_snippet) &&
			(Kinds__eq(key_kind, K_snippet)) && (Kinds__eq(col_contents_kind, K_text))) {
			THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
			Problems__quote_source(1, current_sentence);
			Problems__quote_kind(2, col_contents_kind);
			Problems__quote_kind(3, key_kind);
			Problems__quote_wording(4, Node__get_text(p->down->next->next));
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_TableCorrFruitless2));
			Problems__issue_problem_segment(
				"In the sentence %1, you seem to be looking up a corresponding "
				"entry in a table: but you're looking up a snippet of a command "
				"(%3) in a column of text. Although those look the same, they "
				"really aren't, and no match can be made. (You might be able to "
				"fix matters by converting the snippet to text, say writing '\"[%4]\"' "
				"in place of '%4'.)");
			Problems__issue_problem_end();
			return NEVER_MATCH;
		}
		if (Kinds__compatible(key_kind, col_contents_kind) == NEVER_MATCH) {
			THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
			Problems__quote_source(1, current_sentence);
			Problems__quote_kind(2, col_contents_kind);
			Problems__quote_kind(3, key_kind);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_TableCorrFruitless));
			Problems__issue_problem_segment(
				"In the sentence %1, you seem to be looking up a corresponding "
				"entry in a table: but it's fruitless to go looking for %3 "
				"in a column where each entry contains %2.");
			Problems__issue_problem_end();
			return NEVER_MATCH;
		}
	}

}
#line 1866 "inform7/values-module/Chapter 5/Dash.w"
;
	}

}
#line 787 "inform7/values-module/Chapter 5/Dash.w"
; break;
	}

}
#line 763 "inform7/values-module/Chapter 5/Dash.w"
;
	return outcome;

}
#line 510 "inform7/values-module/Chapter 5/Dash.w"
;
	}
	return NEVER_MATCH; 
}

#line 515 "inform7/values-module/Chapter 5/Dash.w"
int structural_phrase_problem_diagnosis_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2099 "inform7/values-module/Chapter 5/Dash.w"
		case 0: 
{
#line 2102 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_WrongContinue),
		"this is a phrase which I don't recognise",
		"and which isn't defined. Perhaps you wanted the phrase which "
		"would skip to the next repetition of a loop, since that's "
		"written 'continue' in some programming languages (such as C "
		"and Inform 6)? If so, what you want is 'next'.");

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2114 "inform7/values-module/Chapter 5/Dash.w"
kind *Dash__fix_arithmetic_operand(parse_node *operand) {
	if (Node__is(operand->down, UNKNOWN_NT)) return NULL;
	if (Node__get_type(operand) != RVALUE_CONTEXT_NT)
		internal_error("arithmetic operand not an rvalue");
	kind *expected = NULL;
	parse_node *check = operand->down;
	if (Node__is(check, AMBIGUITY_NT)) check = check->down;
	if (Rvalues__is_CONSTANT_construction(check, CON_property)) {
		property *prn = Rvalues__to_property(check);
		if (Properties__is_either_or(prn) == FALSE)
			expected = ValueProperties__kind(prn);
	}
	kind *K = Node__get_kind_required_by_context(operand);
	Node__set_kind_required_by_context(operand, expected);
	BEGIN_DASH_MODE;
	DASH_MODE_EXIT(ISSUE_PROBLEMS_DMODE);
	DASH_MODE_CREATE(NULL);
	int rv = Dash__typecheck_recursive(operand, NULL, TRUE);
	END_DASH_MODE;
	Node__set_kind_required_by_context(operand, K);
	if (rv == NEVER_MATCH) return NULL;
	return Specifications__to_kind(operand->down);
}

#line 2156 "inform7/values-module/Chapter 5/Dash.w"
int Dash__set_up_any_local_required(parse_node *inv) {
	for (int i=0, N = Invocations__get_no_tokens(inv); i<N; i++) {
		kind *K = Invocations__get_token_variable_kind(inv, i);
		if (K) {
			if ((i == 0) && (N >= 2) && (Kinds__eq(K, K_value)) &&
				(IDTypeData__is_a_let_assignment(Node__get_phrase_invoked(inv))))
				
{
#line 2182 "inform7/values-module/Chapter 5/Dash.w"
	parse_node *val = Invocations__get_token_as_parsed(inv, i);
	wording W = Node__get_text(val);
	parse_node *initial_value = Invocations__get_token_as_parsed(inv, 1);
	parse_node *iv_spec = Node__get_phrase_invoked(inv)->type_data.token_sequence[1].to_match;
	if (initial_value)
		
{
#line 2210 "inform7/values-module/Chapter 5/Dash.w"
	kind *seems_to_be = NULL;
	if ((Specifications__is_kind_like(iv_spec)) &&
		(Node__is(initial_value, CONSTANT_NT))) {
		kind *K = Node__get_kind_of_value(initial_value);
		if (Kinds__get_construct(K) == CON_description) {
			kind *DK = Kinds__unary_construction_material(K);
			if (Kinds__get_construct(DK) == CON_relation) seems_to_be = DK;
		}
	}
	if (seems_to_be == NULL) seems_to_be = Specifications__to_kind(initial_value);

	LOGIF(LOCAL_VARIABLES, "New variable %W from $P ($P) seems to be: %u\n",
		W, initial_value, iv_spec, seems_to_be);
	if (seems_to_be == NULL) 
{
#line 2241 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(initial_value));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
	Problems__issue_problem_segment(
		"The phrase %1 tries to use 'let' to give a temporary name to a value, "
		"but the value ('%2') is one that I can't understand.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 2223 "inform7/values-module/Chapter 5/Dash.w"
;

	if ((Kinds__get_construct(seems_to_be) == CON_list_of) &&
		(Kinds__eq(Kinds__unary_construction_material(seems_to_be), K_nil)))
		
{
#line 2256 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	int pc = problem_count;
	Lists__check_one(Node__get_text(initial_value));
	if (pc == problem_count) {
		Problems__quote_source(1, current_sentence);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CantLetEmptyList));
		Problems__issue_problem_segment(
			"The phrase %1 tries to use 'let' to give a temporary name to the "
			"empty list '{ }', but because it's empty, I can't tell what kind of "
			"value the list should have. Try 'let X be a list of numbers' (or "
			"whatever) instead.");
		Problems__issue_problem_end();
	}
	return NEVER_MATCH;

}
#line 2227 "inform7/values-module/Chapter 5/Dash.w"
;
	if (Kinds__Behaviour__definite(seems_to_be) == FALSE)
		
{
#line 2274 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
		"this isn't a definite kind",
		"and is instead a general description which might apply to many "
		"different kinds, so I can't see how to create this named value. "
		"(For example, 'let R be a relation' is vague because it doesn't "
		"make clear what R will relate - 'let R be a relation of numbers' "
		"would be fine.)");
	return NEVER_MATCH;

}
#line 2229 "inform7/values-module/Chapter 5/Dash.w"
;
	LOGIF(MATCHING, "(4A.c.1) Local variable seems to have kind: %u (kind-like: %d)\n",
		seems_to_be, Specifications__is_kind_like(initial_value));

	K = seems_to_be;
	if (Specifications__is_kind_like(initial_value) == FALSE)
		if (Kinds__Behaviour__is_subkind_of_object(K))
			while (Kinds__eq(Latticework__super(K), K_object) == FALSE)
				K = Latticework__super(K);
	LOGIF(MATCHING, "(4A.c.1) Local variable inferred to have kind: %u\n", K);

}
#line 2187 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 2162 "inform7/values-module/Chapter 5/Dash.w"
;

			int changed = FALSE;
			K = Kinds__substitute(K, NULL, &changed, FALSE);
			if (changed) LOGIF(MATCHING, "(4A.c.1) Local var amended to %u\n", K);
			Invocations__set_token_variable_kind(inv, i, K);
		}
	}
	return ALWAYS_MATCH;
}

#line 2297 "inform7/values-module/Chapter 5/Dash.w"
int Dash__failed_one(parse_node *inv, parse_node *context, kind *kind_needed) {
	parse_node *list[1];
	list[0] = inv;
	return Dash__failed(list, 1, context, kind_needed);
}

#line 2303 "inform7/values-module/Chapter 5/Dash.w"
wording PM_BadIntermediateKind_wording = EMPTY_WORDING_INIT;

#line 2305 "inform7/values-module/Chapter 5/Dash.w"
int Dash__failed(parse_node **list_of_possible_readings, int no_of_possible_readings,
	parse_node *context, kind *kind_needed) {
	if (Dash__problems_have_been_issued()) return NEVER_MATCH;

	parse_node *first_inv_in_group = NULL;
	parse_node *first_failing_interestingly = NULL;
	parse_node *first_not_failing_grossly = NULL;
	wording SW = EMPTY_WORDING;
	int list_includes_lets = FALSE;
	int nongross_count = 0;
	
{
#line 2333 "inform7/values-module/Chapter 5/Dash.w"
	for (int ref=0; ref<no_of_possible_readings; ref++) {
		parse_node *inv = list_of_possible_readings[ref];
		if ((Dash__test_flag(inv, INTERESTINGLY_FAILED_DASHFLAG)) &&
			(first_failing_interestingly == NULL)) first_failing_interestingly = inv;
		if (first_inv_in_group == NULL) first_inv_in_group = inv;
		id_body *idb = Node__get_phrase_invoked(inv);
		if (idb) {
			if (IDTypeData__is_a_let_assignment(idb)) list_includes_lets = TRUE;
			if (Dash__test_flag(inv, GROSSLY_FAILED_DASHFLAG) == FALSE) {
				first_not_failing_grossly = inv;
				if (IDTypeData__is_a_say_X_phrase(&(idb->type_data))) SW = Node__get_text(inv);
				nongross_count++;
			}
		}
	}

}
#line 2315 "inform7/values-module/Chapter 5/Dash.w"
;

	parse_node *most_likely_to_have_been_intended = NULL;
	
{
#line 2350 "inform7/values-module/Chapter 5/Dash.w"
	if (first_failing_interestingly)
		most_likely_to_have_been_intended = first_failing_interestingly;
	else if ((nongross_count > 1) && (list_includes_lets))
		most_likely_to_have_been_intended = first_not_failing_grossly;
	else if (nongross_count == 1)
		most_likely_to_have_been_intended = first_not_failing_grossly;
	else if ((nongross_count == 0) && (first_inv_in_group))
		most_likely_to_have_been_intended = first_inv_in_group;

}
#line 2318 "inform7/values-module/Chapter 5/Dash.w"
;

	int pc_before = problem_count;
	if (first_failing_interestingly)
		
{
#line 2360 "inform7/values-module/Chapter 5/Dash.w"
	BEGIN_DASH_MODE;
	DASH_MODE_ENTER(ISSUE_INTERESTING_PROBLEMS_DMODE);
	DASH_MODE_CREATE(NULL);
	Dash__typecheck_recursive(first_failing_interestingly, context, FALSE);
	END_DASH_MODE;

}
#line 2322 "inform7/values-module/Chapter 5/Dash.w"

	else if (most_likely_to_have_been_intended)
		
{
#line 2367 "inform7/values-module/Chapter 5/Dash.w"
	int ec = problem_count;
	BEGIN_DASH_MODE;
	DASH_MODE_ENTER(ISSUE_PROBLEMS_DMODE);
	DASH_MODE_CREATE(NULL);
	for (int i=0; i<Invocations__get_no_tokens(most_likely_to_have_been_intended); i++) {
		Dash__typecheck_recursive(Invocations__get_token(most_likely_to_have_been_intended, i), context, TRUE);
		if (problem_count > ec) break;
	}
	if (problem_count == ec) {
		LOGIF(MATCHING, "Try again in local problems mode\n");
		BEGIN_DASH_MODE;
		DASH_MODE_ENTER(ISSUE_LOCAL_PROBLEMS_DMODE);
		DASH_MODE_CREATE(NULL);
		for (int i=0; i<Invocations__get_no_tokens(most_likely_to_have_been_intended); i++) {
			Dash__typecheck_recursive(Invocations__get_token(most_likely_to_have_been_intended, i), context, TRUE);
			if (problem_count > ec) break;
		}
		END_DASH_MODE;
	}
	END_DASH_MODE;
	if (problem_count == ec) {
		kind *K = Node__get_kind_resulting(most_likely_to_have_been_intended);
		kind *W = kind_needed;
		if ((K) && (W) && (Kinds__compatible(K, W) == NEVER_MATCH)) {
			THIS_IS_AN_ORDINARY_PROBLEM;
			wording PW = Node__get_text(list_of_possible_readings[0]);
			if (!(Wordings__eq(PM_BadIntermediateKind_wording, PW))) {
				PM_BadIntermediateKind_wording = PW;
				Problems__quote_source(1, current_sentence);
				Problems__quote_wording(2, PW);
				Problems__quote_kind(3, K);
				Problems__quote_kind(4, W);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadIntermediateKind));
				Problems__issue_problem_segment(
					"In %1, the phrase '%2' doesn't seem to fit: I was hoping it would "
					"be %4, but in fact it's %3.");
				Problems__issue_problem_end();
			}
			return NEVER_MATCH;
		}
		if (problem_count == ec) {
			LOGIF(MATCHING, "Try again in gross problems mode\n$T\n", most_likely_to_have_been_intended);
			BEGIN_DASH_MODE;
			DASH_MODE_ENTER(ISSUE_GROSS_PROBLEMS_DMODE);
			DASH_MODE_CREATE(NULL);
			Dash__typecheck_recursive(most_likely_to_have_been_intended, context, FALSE);
			END_DASH_MODE;
		}
		if (problem_count == 0)
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
				"the ingredients in this phrase do not fit it",
				"and I am confused enough by this that I can't give a very helpful "
				"problem message. Sorry about that.");
	}

}
#line 2324 "inform7/values-module/Chapter 5/Dash.w"

	if (problem_count == pc_before) {
		if (Wordings__nonempty(SW)) Preform__parse_nt_against_word_range(failed_text_substitution_diagnosis_NTM, SW, NULL, NULL);
		else 
{
#line 2423 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_AllInvsFailed));
	Problems__quote_source(1, current_sentence);
	Problems__issue_problem_segment(
		"You wrote %1, which I tried to match against several possible phrase "
		"definitions. None of them worked.");
	Problems__issue_problem_end();

}
#line 2327 "inform7/values-module/Chapter 5/Dash.w"
;
	}
	return NEVER_MATCH;
}

#line 2332 "inform7/values-module/Chapter 5/Dash.w"
int failed_text_substitution_diagnosis_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2435 "inform7/values-module/Chapter 5/Dash.w"
		case 0: 
{
#line 2439 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__sentence_in_detail_problem(Task__syntax_tree(), _p_(PM_SayAList), W,
		"this asked to say 'a list of...'",
		"which I read as being a general description applying to some "
		"lists and not others, so it's not something which can be said. "
		"(Maybe you meant 'the list of...' instead? That normally makes "
		"a definite list of whatever matches the '...' part.)");

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2436 "inform7/values-module/Chapter 5/Dash.w"
		case 1: 
{
#line 2447 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__sentence_in_detail_problem(Task__syntax_tree(), _p_(BelievedImpossible), W,
		"this asked to say something which I do not recognise",
		"either as a value or as one of the possible text substitutions.");

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2459 "inform7/values-module/Chapter 5/Dash.w"
void Dash__note_inv_token_text(parse_node *p, int new_name) {
	inv_token_problem_token *itpt;
	LOOP_OVER(itpt, inv_token_problem_token)
		if (Wordings__eq(itpt->problematic_text, Node__get_text(p))) {
			if (new_name) itpt->new_name = TRUE;
			return;
		}
	itpt = CREATE(inv_token_problem_token);
	itpt->problematic_text = Node__get_text(p);
	itpt->new_name = new_name;
	if (Node__is(p, AMBIGUITY_NT)) p = p->down;
	itpt->as_parsed = p; itpt->already_described = FALSE;
	if ((Rvalues__is_CONSTANT_of_kind(p, K_number)) ||
		(Rvalues__is_CONSTANT_of_kind(p, K_text))) itpt->already_described = TRUE;
}

#line 2475 "inform7/values-module/Chapter 5/Dash.w"
int condition_problem_diagnosis_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2481 "inform7/values-module/Chapter 5/Dash.w"
		case 0: *X = R[1] | R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2482 "inform7/values-module/Chapter 5/Dash.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2484 "inform7/values-module/Chapter 5/Dash.w"
int condition_problem_part_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2485 "inform7/values-module/Chapter 5/Dash.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2486 "inform7/values-module/Chapter 5/Dash.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2488 "inform7/values-module/Chapter 5/Dash.w"
int condition_problem_part_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2489 "inform7/values-module/Chapter 5/Dash.w"
		case 0: *X = 0;; 
{
#line 2496 "inform7/values-module/Chapter 5/Dash.w"
	if (preform_lookahead_mode == FALSE) {
		Problems__quote_wording(4, W);
		Problems__issue_problem_segment("'%4' was okay; ");
	}

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2490 "inform7/values-module/Chapter 5/Dash.w"
		case 1: *X = INVALID_CP_BIT;; 
{
#line 2502 "inform7/values-module/Chapter 5/Dash.w"
	if (preform_lookahead_mode == FALSE) {
		Problems__quote_wording(4, W);
		Problems__issue_problem_segment(
			"'%4' only made sense as a value, which can't be used as a condition; ");
	}

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2491 "inform7/values-module/Chapter 5/Dash.w"
		case 2: *X = WHENWHILE_CP_BIT+INVALID_CP_BIT;; 
{
#line 2509 "inform7/values-module/Chapter 5/Dash.w"
	if (preform_lookahead_mode == FALSE) {
		Problems__quote_wording(4, W);
		Problems__issue_problem_segment(
			"'%4' did not make sense as a condition, but looked as if it might "
			"be a way to specify a beginning or end for a scene - but such things "
			"can't be divided by 'or'; ");
	}

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2492 "inform7/values-module/Chapter 5/Dash.w"
		case 3: *X = WHENWHILE_CP_BIT+INVALID_CP_BIT;; 
{
#line 2518 "inform7/values-module/Chapter 5/Dash.w"
	if (preform_lookahead_mode == FALSE) {
		Problems__quote_wording(4, W);
		Problems__issue_problem_segment("'%4' did not make sense; ");
	}

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2493 "inform7/values-module/Chapter 5/Dash.w"
		case 4: *X = INVALID_CP_BIT;; 
{
#line 2518 "inform7/values-module/Chapter 5/Dash.w"
	if (preform_lookahead_mode == FALSE) {
		Problems__quote_wording(4, W);
		Problems__issue_problem_segment("'%4' did not make sense; ");
	}

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2528 "inform7/values-module/Chapter 5/Dash.w"
int Dash__typecheck_single_node(parse_node *p, kind *kind_expected, int condition_context) {
	LOG_DASH("(5)");
	LOGIF(MATCHING, "Kind expected: %u, condition expected: %d\n", kind_expected, condition_context);
	int outcome = ALWAYS_MATCH; 

	if ((Rvalues__is_nothing_object_constant(p)) &&
		(kind_expected) && (Kinds__Behaviour__is_subkind_of_object(kind_expected)))
		
{
#line 2550 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	Problems__quote_kind(3, kind_expected);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NothingForSomething));
	Problems__issue_problem_segment(
		"You wrote %1, but '%2' is literally no thing, and it consequently does "
		"not count as %3.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 2535 "inform7/values-module/Chapter 5/Dash.w"
;

	
{
#line 2571 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.a)");
	if (Node__is(p, UNKNOWN_NT)) {
		THIS_IS_A_GROSS_PROBLEM;
		LOG("(5.a) problem message:\nfound: $Texpected: %u", p, kind_expected);
		#ifdef IF_MODULE
		if (Kinds__eq(kind_expected, K_stored_action))
			
{
#line 2613 "inform7/values-module/Chapter 5/Dash.w"
	parse_node *spec = NULL;
	kind *K = NULL, *K2 = NULL;
	Dash__clear_validation_case();
	Preform__parse_nt_against_word_range(action_pattern_NTM, Node__get_text(p), NULL, NULL);
	if (Dash__get_validation_case(&spec, &K, &K2)) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnknownTryAction1));
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(p));
		Problems__quote_wording(3, Node__get_text(spec));
		Problems__quote_kind(4, K);
		Problems__quote_kind(5, K2);
		Problems__issue_problem_segment(
			"You wrote %1, but '%2' is not an action I can try. This looks as "
			"if it might be because it contains something of the wrong kind. "
			"My best try involved seeing if '%3' could be %4, which might have "
			"made sense, but it turned out to be %5.");
		Problems__issue_problem_end();
	} else {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnknownTryAction2),
			"this is not an action I recognise",
			"or else is malformed in a way I can't see how to sort out.");
	}
	return NEVER_MATCH;

}
#line 2577 "inform7/values-module/Chapter 5/Dash.w"
;
		#endif
		Problems__quote_source_eliding_begin(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(p));
		if (condition_context)
			Problems__quote_text(3, "a condition");
		else if (kind_expected == NULL)
			Problems__quote_kind(3, K_value);
		else
			Problems__quote_kind(3, kind_expected);

		int shape = NO_UTSHAPE;
		if (current_sentence) {
			Preform__parse_nt_against_word_range(unknown_text_shape_NTM, Node__get_text(current_sentence), NULL, NULL);
			shape = most_recent_result;
		}
		if (shape == NO_UTSHAPE) {
			Preform__parse_nt_against_word_range(unknown_text_shape_NTM, Node__get_text(p), NULL, NULL);
			shape = most_recent_result;
		}

		int preceding = Wordings__first_wn(Node__get_text(p)) - 1;
		if ((preceding >= 0) && (current_sentence) &&
			(((TextSubstitutions__currently_compiling()) || (shape == SAY_UTSHAPE))) &&
			((preceding == Wordings__first_wn(Node__get_text(current_sentence)))
				|| (Lexer__word(preceding) == COMMA_V)))
			
{
#line 2724 "inform7/values-module/Chapter 5/Dash.w"
	Preform__parse_nt_against_word_range(unknown_text_substitution_problem_diagnosis_NTM, Node__get_text(p), NULL, NULL);

}
#line 2603 "inform7/values-module/Chapter 5/Dash.w"

		else if ((condition_context) && (shape == LIST_UTSHAPE))
			
{
#line 2735 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CompoundConditionFailed));
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting that '%2' would be a condition. "
		"It didn't make sense as one long phrase, but because it was divided up by "
		"'and'/'or', I tried breaking it down into smaller conditions, but "
		"that didn't work either. ");
	Preform__parse_nt_against_word_range(condition_problem_diagnosis_NTM, Node__get_text(p), NULL, NULL);
	int dubious = most_recent_result;
	if (dubious & INVALID_CP_BIT)
		Problems__issue_problem_segment(
			"so I ran out of ideas.");
	else
		Problems__issue_problem_segment(
			"but that combination of conditions isn't allowed to be joined "
			"together with 'and' or 'or', because that would just be too confusing. "
			"%PFor example, 'if the player is carrying a container or a "
			"supporter' has an obvious meaning in English, but Inform reads "
			"it as two different conditions glued together: 'if the player is "
			"carrying a container', and also 'a supporter'. The meaning of "
			"the first is obvious. The second part is true if the current "
			"item under discussion is a supporter - for instance, the noun of "
			"the current action, or the item to which a definition applies. "
			"Both of these conditions are useful in different circumstances, "
			"but combining them in one condition like this makes a very "
			"misleading line of text. So Inform disallows it.");
	if (dubious & WHENWHILE_CP_BIT)
		Problems__issue_problem_segment(
			"%PI notice there's a 'when' or 'while' being used as the opening "
			"word of one of those conditions, though; maybe that's the problem?");
	Problems__issue_problem_end();

}
#line 2605 "inform7/values-module/Chapter 5/Dash.w"

		else
			
{
#line 2870 "inform7/values-module/Chapter 5/Dash.w"
	if (Kinds__eq(kind_expected, K_use_option)) {
		Preform__parse_nt_against_word_range(unknown_use_option_diagnosis_NTM, Node__get_text(p), NULL, NULL);
	} else if (Kinds__get_construct(kind_expected) == CON_activity) {
		Preform__parse_nt_against_word_range(unknown_activity_diagnosis_NTM, Node__get_text(p), NULL, NULL);
	} else {
		Preform__parse_nt_against_word_range(unknown_value_problem_diagnosis_NTM, Node__get_text(p), NULL, NULL);
	}

}
#line 2607 "inform7/values-module/Chapter 5/Dash.w"
;

		return NEVER_MATCH;
	}

}
#line 2537 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 2884 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.b)");
	if (Kinds__get_construct(kind_expected) != CON_property) {
		parse_node *check = p;
		if (Node__is(check, AMBIGUITY_NT)) check = check->down;
		if (Rvalues__is_CONSTANT_construction(check, CON_property)) {
			property *prn = Rvalues__to_property(check);
			
{
#line 2905 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.b.2)");
	if (kind_expected) {
	LOG_DASH("(5.b.2a)");
		if (Properties__is_value_property(prn)) {
	LOG_DASH("(5.b.2b)");
			kind *kind_if_coerced = ValueProperties__kind(prn);
			int verdict = Kinds__compatible(kind_if_coerced, kind_expected);
			if (verdict != NEVER_MATCH) {
	LOG_DASH("(5.b.2c)");
				
{
#line 2939 "inform7/values-module/Chapter 5/Dash.w"
	parse_node *was = p->next_alternative;
	parse_node *pr = Node__duplicate(p);
	pr->next_alternative = NULL;
	parse_node *become = Lvalues__new_PROPERTY_VALUE(pr, Rvalues__new_self_object_constant());
	Node__copy(p, become);
	p->next_alternative = was;

	LOGIF(MATCHING, "(5.b) coercing PROPERTY to PROPERTY VALUE: $P\n", p);

}
#line 2914 "inform7/values-module/Chapter 5/Dash.w"
;
				return verdict;
			}
			if ((Kinds__get_construct(kind_expected) == CON_description) &&
				(Kinds__get_construct(kind_if_coerced) != CON_relation)) {
				LOGIF(MATCHING, "(5.b.2) coercing to description\n");
				parse_node *become = Specifications__from_kind(kind_if_coerced);
				Node__set_text(become, Node__get_text(p));
				Node__copy_in_place(p, Descriptions__to_rvalue(become));
				p->down = NULL;
			} else {
				LOGIF(MATCHING, "(5.b.2) declining to cast into property value form\n");
				return verdict;
			}
		}
	}

}
#line 2890 "inform7/values-module/Chapter 5/Dash.w"
;
		}
	}

}
#line 2538 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 2957 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.c)");
	char *desired_to = NULL;
	if (Node__is(p, TEST_PROPOSITION_NT)) desired_to = "be a condition";
	if (Descriptions__is_complex(p)) desired_to = "be a description";

	if (desired_to) {
		if (TypecheckPropositions__type_check(Specifications__to_proposition(p),
			TypecheckPropositions__tc_no_problem_reporting())
			== NEVER_MATCH) {
			LOGIF(MATCHING, "(5.c) on $P failed proposition type-checking: $D\n",
				p, Specifications__to_proposition(p));
			THIS_IS_A_GROSS_PROBLEM;
			TypecheckPropositions__type_check(Specifications__to_proposition(p),
				TypecheckPropositions__tc_problem_reporting(Node__get_text(p), desired_to));
			return NEVER_MATCH;
		} else { LOG_DASH("(5.c) Okay!"); }
	}

}
#line 2539 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 2980 "inform7/values-module/Chapter 5/Dash.w"
	#ifdef IF_MODULE
	
{
#line 2993 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.d.1)");
	if ((AConditions__is_action_TEST_VALUE(p)) && (kind_expected) &&
		(Kinds__compatible(K_stored_action, kind_expected))) {
		explicit_action *ea = Node__get_constant_explicit_action(p->down);
		if (ea == NULL) {
			action_pattern *ap = Node__get_constant_action_pattern(p->down);
			int failure_code = 0;
			ea = ExplicitActions__from_action_pattern(ap, &failure_code);

			if (failure_code == UNDERSPECIFIC_EA_FAILURE) {
				THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
				Problems__quote_source(1, current_sentence);
				Problems__quote_wording(2, Node__get_text(p));
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ActionNotSpecific));
				Problems__issue_problem_segment(
					"You wrote %1, but '%2' is too vague to describe a specific action. "
					"%PIt has to be an exact instruction about what is being done, and "
					"to what. For instance, 'taking the box' is fine, but 'dropping or "
					"taking something openable' is not.");
				Problems__issue_problem_end();
				return NEVER_MATCH;
			}
			if (failure_code == OVERSPECIFIC_EA_FAILURE) {
				THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM;
				Problems__quote_source(1, current_sentence);
				Problems__quote_wording(2, Node__get_text(p));
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ActionTooSpecific));
				Problems__issue_problem_segment(
					"You wrote %1, but '%2' imposes too many restrictions on the "
					"action to be carried out, by saying something about the "
					"circumstances which you can't guarantee will be true. "
					"%PSometimes this problem appears because I've misread text like "
					"'in ...' as a clause saying that the action takes place in a "
					"particular room, when in fact it was part of the name of one of "
					"the items involved. If that's the problem, try using 'let' to "
					"create a simpler name for it, and then rewrite the 'try' to use "
					"that simpler name - the ambiguity should then vanish.");
				Problems__issue_problem_end();
				return NEVER_MATCH;
			}
		}
		Node__copy_in_place(p, p->down);
		p->down = NULL;
		Node__set_kind_of_value(p, K_stored_action);
		Node__set_constant_explicit_action(p, ea);
		Node__set_constant_action_pattern(p, NULL);
		LOGIF(MATCHING, "Coerced to sa: $P\n", p);
		return ALWAYS_MATCH;
	}
	if ((condition_context) &&
		(Node__is(p, CONSTANT_NT))) {
		kind *E = Specifications__to_kind(p);
		if (Kinds__compatible(E, K_stored_action)) {
			parse_node *val = Node__duplicate(p);
			Node__copy_in_place(p, Node__new(TEST_VALUE_NT));
			Node__set_text(p, Node__get_text(val));
			p->down = val;
			LOGIF(MATCHING, "Coerced back again to sa: $P\n", p);
			return ALWAYS_MATCH;
		}
	}

}
#line 2981 "inform7/values-module/Chapter 5/Dash.w"
;
	#endif
	
{
#line 3062 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.d.2)");
	if ((Rvalues__is_CONSTANT_of_kind(p, K_text)) &&
		(K_understanding) && (Kinds__eq(kind_expected, K_understanding))) {
		Node__set_kind_of_value(p, K_understanding);
	}

}
#line 2983 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 3078 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.d.3)");
	kind *domain = NULL;
	if (Kinds__get_construct(kind_expected) == CON_description) {
		domain = Kinds__unary_construction_material(kind_expected);
	}
	if ((domain) && (Specifications__is_description(p))) {
		LOGIF(MATCHING, "(5.d.3) requiring description of %u\n", domain);
		kind *K = Specifications__to_kind(p);
		if (K == NULL) K = K_object;
		LOGIF(MATCHING, "(5.d.3) finding description of %u\n", K);
		int made_match = TRUE;
		if (Kinds__compatible(K, domain) == NEVER_MATCH) made_match = FALSE;
		
{
#line 3124 "inform7/values-module/Chapter 5/Dash.w"
	if (made_match == FALSE) {
		THIS_IS_AN_ORDINARY_PROBLEM;
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(p));
		Problems__quote_kind(3, K);
		Problems__quote_kind(4, domain);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
		Problems__issue_problem_segment(
			"In the line %1, the text '%2' seems to be a description of %3, but "
			"a description of %4 was required.");
		Problems__issue_problem_end();
		return NEVER_MATCH;
	}

}
#line 3090 "inform7/values-module/Chapter 5/Dash.w"
;
		quantifier *q = Descriptions__get_quantifier(p);
		if ((q) && (q != not_exists_quantifier) && (q != for_all_quantifier))
			
{
#line 3105 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_INTERESTING_PROBLEM {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(p));
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadQuantifierInDescription));
		Problems__issue_problem_segment(
			"In %1 you wrote the description '%2' in the context of a value, "
			"but descriptions used that way are not allowed to talk about "
			"quantities. For example, it's okay to write 'an even number' "
			"as a description value, but not 'three numbers' or 'most numbers'.");
		Problems__issue_problem_end();
	}
	return NEVER_MATCH;

}
#line 3093 "inform7/values-module/Chapter 5/Dash.w"
;
		parse_node *as_con = Descriptions__to_rvalue(p);
		if (as_con == NULL)
			
{
#line 3144 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
	Problems__issue_problem_segment(
		"In the line %1, the text '%2' is given where a description of a collection "
		"of things or values was required. For instance, 'rooms which contain "
		"something', or 'closed containers' - note that there is no need to say "
		"'all' or 'every' in this context, as that is understood already.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 3096 "inform7/values-module/Chapter 5/Dash.w"
;
		Node__copy_in_place(p, as_con);
		p->down = NULL;
		return ALWAYS_MATCH;
	}

}
#line 2984 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 3163 "inform7/values-module/Chapter 5/Dash.w"
	if (Lvalues__is_lvalue(p)) {
		kind *K = Specifications__to_kind(p);
		if (K == NULL) {
			THIS_IS_AN_ORDINARY_PROBLEM;
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(p));
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible)); 
			Problems__issue_problem_segment(
				"In the line %1, '%2' ought to be a value, but isn't - there must be "
				"something fishy about the way it was created. %P"
				"Usually this happens because it is one of the named items in "
				"a phrase definition, but stood for a chunk of text which can't "
				"be a value - for instance, 'To marvel at (feat - an action)' "
				"doesn't make 'feat' a value. (Calling it a 'stored action' "
				"would have been fine; and similarly, if you want something "
				"which is either true or false, use 'truth state' not 'condition'.)");
			Problems__issue_problem_end();
			return NEVER_MATCH;
		}
	}

}
#line 2985 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 2540 "inform7/values-module/Chapter 5/Dash.w"
;
	
{
#line 3193 "inform7/values-module/Chapter 5/Dash.w"
	int exceptional_case = FALSE;
	
{
#line 3211 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.e.2)");
	if ((kind_expected) && (Specifications__is_value(p))) {
		if (Node__is(p, PHRASE_TO_DECIDE_VALUE_NT)) {
			LOGIF(MATCHING, "(5.e.2) exempting phrase from return value checking for now\n");
		} else {
			switch (Kinds__compatible(
				Specifications__to_kind(p),
				kind_expected)) {
				case NEVER_MATCH:
					
{
#line 3236 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;
	LOG("Offending subtree: $T\n", p);
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	Problems__quote_kind(3, kind_expected);

	if (Node__is(p, LOCAL_VARIABLE_NT)) {
		local_variable *lvar = Node__get_constant_local_variable(p);
		Problems__quote_kind(4, LocalVariables__kind(lvar));
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LocalMismatch));
		Problems__issue_problem_segment(
			"You wrote %1, but '%2' is a temporary name for %4 (created by 'let' "
			"or 'repeat'), whereas I was expecting to find %3 there.");
		Problems__issue_problem_end();
	} else if (Kinds__eq(kind_expected, K_sayable_value)) {
		Problems__quote_kind(4, Specifications__to_kind(p));
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_AllSayInvsFailed));
		if (Wordings__empty(Node__get_text(p)))
			Problems__issue_problem_segment(
				"You wrote %1, but that only works for sayable values, that is, "
				"values which I can display in text form. '%2' isn't one of those "
				"values: it's %4, a kind which isn't sayable.");
		else
			Problems__issue_problem_segment(
				"You wrote %1, but that only works for sayable values, that is, "
				"values which I can display in text form. This isn't one of those "
				"values: it's %4, a kind which isn't sayable.");
		Problems__issue_problem_end();
	} else {
		LOG("Found: %u; Expected: %u\n", Specifications__to_kind(p),
			kind_expected);
		Problems__quote_kind(4, Specifications__to_kind(p));
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_TypeMismatch));
		if (Wordings__empty(Node__get_text(p)))
			Problems__issue_problem_segment(
				"You wrote %1, but that has the wrong kind of value: %4 rather than %3.");
		else
			Problems__issue_problem_segment(
				"You wrote %1, but '%2' has the wrong kind of value: %4 rather than %3.");
		Problems__issue_problem_end();
	}
	return NEVER_MATCH;

}
#line 3220 "inform7/values-module/Chapter 5/Dash.w"
;
				case SOMETIMES_MATCH:
					outcome = SOMETIMES_MATCH;
					LOGIF(MATCHING, "dropping to sometimes level\n");
					return outcome;
					break;
				case ALWAYS_MATCH: break;
			}
		}
		exceptional_case = TRUE;
	}

}
#line 3194 "inform7/values-module/Chapter 5/Dash.w"
;
	if (exceptional_case == FALSE) 
{
#line 3285 "inform7/values-module/Chapter 5/Dash.w"
	LOG_DASH("(5.e.3)");
	if ((kind_expected) || (condition_context)) {
		int condition_found = FALSE;
		if (Specifications__is_condition(p)) condition_found = TRUE;
		if (condition_found != condition_context) {
			if ((Specifications__is_description(p)) && (kind_expected))
				
{
#line 3298 "inform7/values-module/Chapter 5/Dash.w"
	if (Descriptions__is_complex(p)) {
		THIS_IS_AN_INTERESTING_PROBLEM {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(p));
			Problems__quote_kind(3, kind_expected);
			Problems__quote_kind_of(4, p);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_GenericDescription));
			Problems__issue_problem_segment(
				"You wrote %1, but '%2' is used in a context where I'd expect to see "
				"a (single) specific example of %3. Although what you wrote did "
				"make sense as a description, it could refer to many different "
				"values or to none, so it wasn't specific enough.");
			Problems__issue_problem_end();
		}
	} else {
		THIS_IS_AN_INTERESTING_PROBLEM {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(p));
			Problems__quote_kind(3, kind_expected);
			Problems__quote_kind_of(4, p);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LiteralDescriptionAsValue));
			Problems__issue_problem_segment(
				"You wrote %1, but '%2' is used in a context where I'd expect to see "
				"a (single) specific example of %3, not a description.");
			if ((Specifications__is_kind_like(p)) &&
				(Kinds__eq(Specifications__to_kind(p), K_time)))
				Problems__issue_problem_segment(
					" %P(If you meant the current time, this is called 'time "
					"of day' in Inform to avoid confusing it with the various "
					"other meanings that the word 'time' can have.)");
			Problems__issue_problem_end();
		}
	}
	return NEVER_MATCH;

}
#line 3291 "inform7/values-module/Chapter 5/Dash.w"

			else
				
{
#line 3337 "inform7/values-module/Chapter 5/Dash.w"
	THIS_IS_AN_ORDINARY_PROBLEM;

	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(p));
	Problems__quote_kind(3, kind_expected);
	Problems__quote_kind_of(4, p);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible)); 
	Problems__issue_problem_segment(
		"You wrote %1, but '%2' seems to be %4, whereas I was expecting to "
		"find %3 there.");
	Problems__issue_problem_end();
	return NEVER_MATCH;

}
#line 3293 "inform7/values-module/Chapter 5/Dash.w"
;
		}
	}

}
#line 3195 "inform7/values-module/Chapter 5/Dash.w"
;

}
#line 2541 "inform7/values-module/Chapter 5/Dash.w"
;
	return outcome;
}

#line 2545 "inform7/values-module/Chapter 5/Dash.w"
int unknown_text_shape_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2643 "inform7/values-module/Chapter 5/Dash.w"
		case 0: *X = SAY_UTSHAPE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2644 "inform7/values-module/Chapter 5/Dash.w"
		case 1: *X = LIST_UTSHAPE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2645 "inform7/values-module/Chapter 5/Dash.w"
		case 2: *X = NO_UTSHAPE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2647 "inform7/values-module/Chapter 5/Dash.w"
int unknown_text_substitution_problem_diagnosis_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2648 "inform7/values-module/Chapter 5/Dash.w"
		case 0: 
{
#line 2655 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SayComma));
	Problems__issue_problem_segment(
		"In the line %1, I was expecting that '%2' would be something to "
		"'say', but unexpectedly it began with a comma. The usual form is "
		"just 'say \"text\"', perhaps with some substitutions in square "
		"brackets within the quoted text, but no commas.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2649 "inform7/values-module/Chapter 5/Dash.w"
		case 1: 
{
#line 2664 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SayUnicode));
	Problems__issue_problem_segment(
		"In the line %1, I was expecting that '%2' would be something to "
		"'say', but it didn't look like any form of 'say' that I know. "
		"So I tried to read '%2' as a Unicode character, which seemed "
		"likely because of the word 'unicode', but that didn't work either. "
		"%PUnicode characters can be written either using their decimal "
		"numbers - for instance, 'Unicode 2041' - or with their standard "
		"names - 'Unicode Latin small ligature oe'. For efficiency reasons "
		"these names are only available if you ask for them; to make them "
		"available, you need to 'Include Unicode Character Names by Graham "
		"Nelson' or, if you really need more, 'Include Unicode Full "
		"Character Names by Graham Nelson'.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2650 "inform7/values-module/Chapter 5/Dash.w"
		case 2: 
{
#line 2689 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SayUnknownCondition));
	Problems__issue_problem_segment(
		"In the line %1, I was expecting that '%2' would be something to "
		"'say', but it didn't look like any form of 'say' that I know. So "
		"I tried to read '%2' as a value of some kind (because it's legal "
		"to say values), but couldn't make sense of it that way either. "
		"%PSometimes this happens because punctuation has gone wrong - "
		"for instance, if you've omitted a semicolon or full stop at the "
		"end of the 'say' phrase.");
	Problems__issue_problem_segment(
		"%PNames which end in 'condition' often represent the current "
		"state of something which can be in any one of three or more "
		"states. This will only be the case if you have explicitly said "
		"so, with a line like 'The rocket is either dry, fuelled or launched.' - "
		"in which case the value 'rocket condition' will always be one "
		"of 'dry', 'fuelled' or 'launched'. Note that all of this only "
		"applies to a list of three or more possibilities - a thing can "
		"have any number of either/or properties. For instance, a "
		"container is open or closed, but it also transparent or opaque. "
		"Neither of these counts as its 'condition'.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2651 "inform7/values-module/Chapter 5/Dash.w"
		case 3: 
{
#line 2680 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SayElseMisplaced));
	Problems__issue_problem_segment(
		"In the line %1, I was expecting that '%2' would be something to "
		"'say', but unexpectedly I found an 'otherwise' (or 'else'). That "
		"would be fine inside an '[if ...]' part of the text, but doesn't "
		"make sense on its own.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2652 "inform7/values-module/Chapter 5/Dash.w"
		case 4: 
{
#line 2712 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SayUnknown));
	Problems__issue_problem_segment(
		"In the line %1, I was expecting that '%2' would be something to "
		"'say', but it didn't look like any form of 'say' that I know. So "
		"I tried to read '%2' as a value of some kind (because it's legal "
		"to say values), but couldn't make sense of it that way either. "
		"%PSometimes this happens because punctuation has gone wrong - "
		"for instance, if you've omitted a semicolon or full stop at the "
		"end of the 'say' phrase.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2740 "inform7/values-module/Chapter 5/Dash.w"
int unknown_value_problem_diagnosis_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2771 "inform7/values-module/Chapter 5/Dash.w"
		case 0: 
{
#line 2787 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NumberOfTurns));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2788 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_segment(
		"%PPerhaps by 'turns' you meant the number of turns of play to date? "
		"If so, try 'turn count' instead.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2772 "inform7/values-module/Chapter 5/Dash.w"
		case 1: 
{
#line 2795 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_OutOfPlay));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2796 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_segment(
		"%PPeople sometimes say that things or people removed from all "
		"rooms are 'out of play', but Inform uses the adjective "
		"'off-stage' - for instance, 'if the ball is off-stage'. "
		"If you would like 'out of play' to work, you could always "
		"write 'Definition: A thing is out of play if it is off-stage.' "
		"Then the two would be equivalent.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2773 "inform7/values-module/Chapter 5/Dash.w"
		case 2: 
{
#line 2827 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_MidTextUnicode));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2828 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_segment(
		"%PMaybe you intended this to produce a Unicode character? "
		"Unicode characters can be written either using their decimal "
		"numbers - for instance, 'Unicode 2041' - or with their standard "
		"names - 'Unicode Latin small ligature oe'. For the full list of "
		"those names, see the Unicode standard version 15.0.0.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2774 "inform7/values-module/Chapter 5/Dash.w"
		case 3: 
{
#line 2838 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnknownCondition));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2839 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_segment(
		"%PNames which end in 'condition' often represent the current "
		"state of something which can be in any one of three or more "
		"states. Names like this only work if you've declared them, with "
		"a line like 'The rocket is either dry, fuelled or launched.' - "
		"in which case the value 'rocket condition' will always be one "
		"of 'dry', 'fuelled' or 'launched'. Maybe you forgot to declare "
		"something like this, or mis-spelled the name of the owner?");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2775 "inform7/values-module/Chapter 5/Dash.w"
		case 4: 
{
#line 2860 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_Unknown));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2861 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2777 "inform7/values-module/Chapter 5/Dash.w"
int unknown_use_option_diagnosis_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2778 "inform7/values-module/Chapter 5/Dash.w"
		case 0: 
{
#line 2807 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_OptionlessOption));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2808 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_segment(
		"%PThe names of use options, on the rare occasions when they "
		"appear as values, always end with the word 'option' - for "
		"instance, we have to write 'American dialect option' not "
		"'American dialect'. As your text here doesn't end with the "
		"word 'option', perhaps you've forgotten this arcane rule?");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2779 "inform7/values-module/Chapter 5/Dash.w"
		case 1: 
{
#line 2860 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_Unknown));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2861 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 2781 "inform7/values-module/Chapter 5/Dash.w"
int unknown_activity_diagnosis_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 2782 "inform7/values-module/Chapter 5/Dash.w"
		case 0: 
{
#line 2818 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ActivityOf));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2819 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_segment(
		"%PActivity names rarely end with 'of': for instance, when we talk "
		"about 'printing the name of something', properly speaking "
		"the activity is called 'printing the name'. Maybe that's it?");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2783 "inform7/values-module/Chapter 5/Dash.w"
		case 1: 
{
#line 2851 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ActivityWithFor));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2852 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_segment(
		"%PWere you by any chance meaning to refer to an activity by name, "
		"and used the word 'for' at the end of that name? If so, try removing "
		"just the word 'for'.");
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 2784 "inform7/values-module/Chapter 5/Dash.w"
		case 2: 
{
#line 2860 "inform7/values-module/Chapter 5/Dash.w"
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_Unknown));
	
{
#line 2865 "inform7/values-module/Chapter 5/Dash.w"
	Problems__issue_problem_segment(
		"In the sentence %1, I was expecting to read %3, but instead found some "
		"text that I couldn't understand - '%2'. ");

}
#line 2861 "inform7/values-module/Chapter 5/Dash.w"
;
	Problems__issue_problem_end();

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 3361 "inform7/values-module/Chapter 5/Dash.w"
int Dash__reading_passed(parse_node *p) {
	if (Dash__test_flag(p, PASSED_DASHFLAG)) return TRUE;
	else if (Dash__test_flag(p, TESTED_DASHFLAG)) return FALSE;
	return NOT_APPLICABLE;
}

#line 3367 "inform7/values-module/Chapter 5/Dash.w"
char *Dash__verdict_to_text(parse_node *p) {
	if (p == NULL) return "(no node)";
	char *verdict = "untested";
	if (Dash__test_flag(p, TESTED_DASHFLAG))        		verdict = "failed";
	if (Dash__test_flag(p, INTERESTINGLY_FAILED_DASHFLAG))	verdict = "interesting";
	if (Dash__test_flag(p, GROSSLY_FAILED_DASHFLAG)) 		verdict = "gross";
	if (Dash__test_flag(p, PASSED_DASHFLAG))         		verdict = "proven";
	if (Dash__test_flag(p, UNPROVEN_DASHFLAG))       		verdict = "unproven";
	return verdict;
}

#line 3378 "inform7/values-module/Chapter 5/Dash.w"
char *Dash__quick_verdict_to_text(parse_node *p) {
	if (p == NULL) return "?";
	char *verdict = "-";
	if (Dash__test_flag(p, TESTED_DASHFLAG))         		verdict = "f";
	if (Dash__test_flag(p, INTERESTINGLY_FAILED_DASHFLAG))	verdict = "i";
	if (Dash__test_flag(p, GROSSLY_FAILED_DASHFLAG)) 		verdict = "g";
	if (Dash__test_flag(p, PASSED_DASHFLAG))         		verdict = "p";
	if (Dash__test_flag(p, UNPROVEN_DASHFLAG))       		verdict = "u";
	return verdict;
}

#line 3392 "inform7/values-module/Chapter 5/Dash.w"
void Dash__set_flag(parse_node *p, int flag) {
	if (p == NULL) internal_error("tried to set flag for null p");
	int bm = Annotations__read_int(p, epistemological_status_ANNOT);
	Annotations__write_int(p, epistemological_status_ANNOT, bm | flag);
}

#line 3398 "inform7/values-module/Chapter 5/Dash.w"
void Dash__clear_flags(parse_node *p) {
	if (p == NULL) internal_error("tried to clear flags for null p");
	Annotations__write_int(p, epistemological_status_ANNOT, 0);
}

#line 3403 "inform7/values-module/Chapter 5/Dash.w"
void Dash__clear_flag(parse_node *p, int flag) {
	if (p == NULL) internal_error("tried to clear flag for null p");
	int bm = Annotations__read_int(p, epistemological_status_ANNOT);
	Annotations__write_int(p, epistemological_status_ANNOT, bm & (~flag));
}

#line 3409 "inform7/values-module/Chapter 5/Dash.w"
int Dash__test_flag(parse_node *p, int flag) {
	int bm = (p)?(Annotations__read_int(p, epistemological_status_ANNOT)):0;
	if (bm & flag) return TRUE;
	return FALSE;
}

#line 3419 "inform7/values-module/Chapter 5/Dash.w"
int Dash__validate_conditional_clause(parse_node *spec) {
	if (spec == NULL) return TRUE;
	if (Node__is(spec, UNKNOWN_NT)) return FALSE;
	if (Dash__check_condition(spec) == NEVER_MATCH) return FALSE;
	return TRUE;
}

#line 3432 "inform7/values-module/Chapter 5/Dash.w"
parse_node *last_spec_failing_to_validate = NULL;
kind *last_kind_failing_to_validate = NULL;
kind *last_kind_found_failing_to_validate = NULL;

#line 3436 "inform7/values-module/Chapter 5/Dash.w"
void Dash__clear_validation_case(void) {
	last_spec_failing_to_validate = NULL;
	last_kind_failing_to_validate = NULL;
	last_kind_found_failing_to_validate = NULL;
}

#line 3442 "inform7/values-module/Chapter 5/Dash.w"
int Dash__get_validation_case(parse_node **spec, kind **set_K,
	kind **set_K2) {
	*spec = last_spec_failing_to_validate;
	*set_K = last_kind_failing_to_validate;
	*set_K2 = last_kind_found_failing_to_validate;
	if ((*spec == NULL) || (*set_K == NULL)) return FALSE;
	return TRUE;
}

#line 3451 "inform7/values-module/Chapter 5/Dash.w"
int Dash__validate_parameter(parse_node *spec, kind *K) {
	parse_node *vts;
	kind *kind_found = NULL;
	if (spec == NULL) return TRUE;
	if (Node__is(spec, UNKNOWN_NT)) goto DontValidate;

	if (Specifications__is_description(spec)) {
		pcalc_prop *prop = Descriptions__to_proposition(spec);
		if ((prop) && (Binding__number_free(prop) != 1)) return FALSE;
	}

	if (Specifications__is_description(spec)) Dash__check_condition(spec);
	else Dash__check_value(spec, NULL); 
	kind_found = Specifications__to_kind(spec);
	if ((Kinds__get_construct(kind_found) == CON_property) && (Kinds__Behaviour__is_object(K)))
		return TRUE;
	if ((K_understanding) && (Kinds__eq(kind_found, K_snippet)) &&
		(Kinds__eq(K, K_understanding)))
		return TRUE;
	if ((K_understanding) && (Kinds__eq(K, K_understanding)) &&
		(Node__is(spec, CONSTANT_NT) == FALSE) &&
		(Kinds__eq(kind_found, K_text)))
		goto DontValidate;
	vts = Specifications__from_kind(K);
	if (Dash__compatible_with_description(spec, vts) == NEVER_MATCH) {
		if ((K_understanding) && (Kinds__eq(K, K_understanding)) && (Node__is(spec, CONSTANT_NT))) {
			vts = Specifications__from_kind(K_snippet);
			if (Dash__compatible_with_description(spec, vts) != NEVER_MATCH) return TRUE;
		}
		if (Kinds__eq(kind_found, K_value)) return TRUE; 
		goto DontValidate;
	}
	return TRUE;

	DontValidate:
		last_spec_failing_to_validate = Node__duplicate(spec);
		last_kind_failing_to_validate = K;
		last_kind_found_failing_to_validate = kind_found;
		return FALSE;
}

#line 3495 "inform7/values-module/Chapter 5/Dash.w"
int verbose_checking_state = FALSE;
linked_list *packages_to_log_inter_from = NULL;

#line 3498 "inform7/values-module/Chapter 5/Dash.w"
void Dash__tracing_phrases(inchar32_t *text) {
	if ((text) && (text[0])) {
		TEMPORARY_TEXT(LT)
		WRITE_TO(LT, "%w", text);
		if (Str__eq_insensitive(LT, TL_IS_6442)) {
			inter_package *pack = Functions__package_being_compiled();
			if (pack) {
				if (packages_to_log_inter_from == NULL)
					packages_to_log_inter_from = NEW_LINKED_LIST(inter_package);
				ADD_TO_LINKED_LIST(pack, inter_package, packages_to_log_inter_from);
			}
		} else {
			Log__set_aspect_from_command_line(LT, FALSE);
		}
		DISCARD_TEXT(LT)
		verbose_checking_state = TRUE;
	} else {
		verbose_checking_state = (verbose_checking_state)?FALSE:TRUE;
		if (verbose_checking_state == FALSE) {
			Log__set_all_aspects(FALSE);
		} else {
			Log__set_aspect(MATCHING_DA, TRUE);
			Log__set_aspect(KIND_CHECKING_DA, TRUE);
			Log__set_aspect(LOCAL_VARIABLES_DA, TRUE);
		}
	}
}

#line 3526 "inform7/values-module/Chapter 5/Dash.w"
linked_list *Dash__phrases_to_log(void) {
	return packages_to_log_inter_from;
}

#line 3539 "inform7/values-module/Chapter 5/Dash.w"
int Dash__compatible_with_description(parse_node *from_spec, parse_node *to_spec) {
	LOGIF(KIND_CHECKING, "[Can we match from: $P to: $P?]\n", from_spec, to_spec);

	kind *from = Specifications__to_kind(from_spec);
	kind *to = Specifications__to_kind(to_spec);

	int result = NEVER_MATCH;
	if ((from) && (to)) result = Kinds__compatible(from, to);
	else if (to) result = SOMETIMES_MATCH;

	if ((Descriptions__is_qualified(to_spec)) || (Descriptions__to_instance(to_spec)))
		result = Dash__worst_case(result, SOMETIMES_MATCH);

	switch(result) {
		case ALWAYS_MATCH:    LOGIF(KIND_CHECKING, "[Always]\n"); break;
		case SOMETIMES_MATCH: LOGIF(KIND_CHECKING, "[Sometimes]\n"); break;
		case NEVER_MATCH:     LOGIF(KIND_CHECKING, "[Never]\n"); break;
	}
	return result;
}

#line 3565 "inform7/values-module/Chapter 5/Dash.w"
int Dash__ambiguity_join(parse_node *existing, parse_node *reading) {
	if ((Specifications__is_phrasal(reading)) &&
		(Node__get_type(reading) == Node__get_type(existing))) {
		Dash__add_pr_inv(existing, reading);
		return TRUE;
	}
	return FALSE;
}

#line 3574 "inform7/values-module/Chapter 5/Dash.w"
void Dash__add_pr_inv(parse_node *E, parse_node *reading) {
	for (parse_node *N = reading->down->down, *next_N = (N)?(N->next_alternative):NULL; N;
		N = next_N, next_N = (N)?(N->next_alternative):NULL)
		Dash__add_single_pr_inv(E, N);
}

#line 3580 "inform7/values-module/Chapter 5/Dash.w"
void Dash__add_single_pr_inv(parse_node *E, parse_node *N) {
	E = E->down->down;
	if (Invocations__same_phrase_and_tokens(E, N)) return;
	while ((E) && (E->next_alternative)) {
		E = E->next_alternative;
		if (Invocations__same_phrase_and_tokens(E, N)) return;
	}
	E->next_alternative = N; N->next_alternative = NULL;
}

#line 3593 "inform7/values-module/Chapter 5/Dash.w"
void Dash__perform_dash_internal_test(OUTPUT_STREAM, struct internal_test_case *itc) {
	int full = FALSE;
	wording W = itc->text_supplying_the_case;
	
{
#line 3606 "inform7/values-module/Chapter 5/Dash.w"
	kind *K = NULL;
	parse_node *test_tree = NULL, *last_alt = NULL;
	s_value_uncached_NTM->multiplicitous = TRUE;
	s_value_uncached_NTM->ins.watched = TRUE;
	int n = 0;
	while (Wordings__nonempty(W)) {
		wording T = W;
		if (Preform__parse_nt_against_word_range(phrase_with_comma_notation_NTM, W, NULL, NULL)) {
			T = GET_RW(phrase_with_comma_notation_NTM, 1);
			W = GET_RW(phrase_with_comma_notation_NTM, 2);
		} else W = EMPTY_WORDING;
		if (Preform__parse_nt_against_word_range(k_kind_NTM, T, NULL, NULL)) K = most_recent_result_p;
		else if (Preform__parse_nt_against_word_range(s_value_uncached_NTM, T, NULL, NULL)) {
			parse_node *p = most_recent_result_p;
			if (last_alt) last_alt->next_alternative = p;
			else test_tree = p;
			last_alt = p;
			n++;
		} else LOG("Failed to parse: %W\n", T);
	}
	s_value_uncached_NTM->multiplicitous = FALSE;
	s_value_uncached_NTM->ins.watched = FALSE;
	if (n > 1) {
		parse_node *holder = Node__new(AMBIGUITY_NT);
		holder->down = test_tree;
		test_tree = holder;
	}
	LOG("$m\n", test_tree);
	if (K) {
		LOG("Dash: value of kind %u\n", K);
		if (full) Dash__tracing_phrases(NULL);
		int rv = Dash__check_value(test_tree, K);
		char *trv = "ALWAYS";
		if (rv == SOMETIMES_MATCH) trv = "SOMETIMES";
		if (rv == NEVER_MATCH) trv = "NEVER";
		LOG("Result: %s\n", trv);
		if (full) Dash__tracing_phrases(NULL);
		LOG("$m\n", test_tree);
	}

}
#line 3596 "inform7/values-module/Chapter 5/Dash.w"
;
}

#line 3599 "inform7/values-module/Chapter 5/Dash.w"
void Dash__perform_dashlog_internal_test(OUTPUT_STREAM, struct internal_test_case *itc) {
	int full = TRUE;
	wording W = itc->text_supplying_the_case;
	
{
#line 3606 "inform7/values-module/Chapter 5/Dash.w"
	kind *K = NULL;
	parse_node *test_tree = NULL, *last_alt = NULL;
	s_value_uncached_NTM->multiplicitous = TRUE;
	s_value_uncached_NTM->ins.watched = TRUE;
	int n = 0;
	while (Wordings__nonempty(W)) {
		wording T = W;
		if (Preform__parse_nt_against_word_range(phrase_with_comma_notation_NTM, W, NULL, NULL)) {
			T = GET_RW(phrase_with_comma_notation_NTM, 1);
			W = GET_RW(phrase_with_comma_notation_NTM, 2);
		} else W = EMPTY_WORDING;
		if (Preform__parse_nt_against_word_range(k_kind_NTM, T, NULL, NULL)) K = most_recent_result_p;
		else if (Preform__parse_nt_against_word_range(s_value_uncached_NTM, T, NULL, NULL)) {
			parse_node *p = most_recent_result_p;
			if (last_alt) last_alt->next_alternative = p;
			else test_tree = p;
			last_alt = p;
			n++;
		} else LOG("Failed to parse: %W\n", T);
	}
	s_value_uncached_NTM->multiplicitous = FALSE;
	s_value_uncached_NTM->ins.watched = FALSE;
	if (n > 1) {
		parse_node *holder = Node__new(AMBIGUITY_NT);
		holder->down = test_tree;
		test_tree = holder;
	}
	LOG("$m\n", test_tree);
	if (K) {
		LOG("Dash: value of kind %u\n", K);
		if (full) Dash__tracing_phrases(NULL);
		int rv = Dash__check_value(test_tree, K);
		char *trv = "ALWAYS";
		if (rv == SOMETIMES_MATCH) trv = "SOMETIMES";
		if (rv == NEVER_MATCH) trv = "NEVER";
		LOG("Result: %s\n", trv);
		if (full) Dash__tracing_phrases(NULL);
		LOG("$m\n", test_tree);
	}

}
#line 3602 "inform7/values-module/Chapter 5/Dash.w"
;
}
