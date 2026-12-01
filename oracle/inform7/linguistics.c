/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 12 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
nonterminal *cardinal_number_in_words_NTM = NULL;

#line 31 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
nonterminal *ordinal_number_in_words_NTM = NULL;

#line 87 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
nonterminal *cardinal_number_NTM = NULL;

#line 97 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
nonterminal *ordinal_number_NTM = NULL;

#line 129 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
nonterminal *cardinal_number_unlimited_NTM = NULL;

#line 107 "services/linguistics-module/Chapter 2/Adjectives.w"
nonterminal *adjective_name_NTM = NULL;

#line 97 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *optional_definite_article_NTM = NULL;

#line 101 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *optional_indefinite_article_NTM = NULL;

#line 105 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *optional_article_NTM = NULL;

#line 109 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *compulsory_article_NTM = NULL;

#line 199 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *article_NTM = NULL;

#line 207 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *definite_article_NTM = NULL;

#line 215 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *indefinite_article_NTM = NULL;

#line 232 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *definite_article_table_NTM = NULL;

#line 236 "services/linguistics-module/Chapter 2/Articles.w"
nonterminal *indefinite_article_table_NTM = NULL;

#line 351 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
nonterminal *determiner_names_NTM = NULL;

#line 377 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
nonterminal *negated_clause_NTM = NULL;

#line 425 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
nonterminal *determination_of_NTM = NULL;

#line 443 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
nonterminal *excluded_from_determiners_NTM = NULL;

#line 216 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *agent_pronoun_NTM = NULL;

#line 224 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *subject_pronoun_NTM = NULL;

#line 232 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *object_pronoun_NTM = NULL;

#line 240 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *possessive_pronoun_NTM = NULL;

#line 248 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *possessive_first_person_NTM = NULL;

#line 256 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *possessive_second_person_NTM = NULL;

#line 264 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *possessive_third_person_NTM = NULL;

#line 272 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *here_pronoun_NTM = NULL;

#line 290 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *first_person_pronoun_table_NTM = NULL;

#line 294 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *second_person_pronoun_table_NTM = NULL;

#line 298 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *third_person_pronoun_table_NTM = NULL;

#line 302 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *first_person_possessive_pronoun_table_NTM = NULL;

#line 306 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *second_person_possessive_pronoun_table_NTM = NULL;

#line 310 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *third_person_possessive_pronoun_table_NTM = NULL;

#line 314 "services/linguistics-module/Chapter 2/Pronouns.w"
nonterminal *here_pronoun_table_NTM = NULL;

#line 465 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *nonimperative_verb_NTM = NULL;

#line 491 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *copular_verb_NTM = NULL;

#line 512 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *negated_noncopular_verb_present_NTM = NULL;

#line 534 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *universal_verb_NTM = NULL;

#line 553 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *negated_verb_NTM = NULL;

#line 572 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *past_tense_verb_NTM = NULL;

#line 592 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *adaptive_verb_NTM = NULL;

#line 610 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *adaptive_verb_infinitive_NTM = NULL;

#line 627 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *instance_of_verb_NTM = NULL;

#line 643 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *instance_of_infinitive_form_NTM = NULL;

#line 656 "services/linguistics-module/Chapter 3/Verb Usages.w"
nonterminal *modal_verb_NTM = NULL;

#line 113 "services/linguistics-module/Chapter 3/Prepositions.w"
nonterminal *preposition_NTM = NULL;

#line 134 "services/linguistics-module/Chapter 3/Prepositions.w"
nonterminal *copular_preposition_NTM = NULL;

#line 154 "services/linguistics-module/Chapter 3/Prepositions.w"
nonterminal *permitted_preposition_NTM = NULL;

#line 51 "services/linguistics-module/Chapter 3/Adverbs of Certainty.w"
nonterminal *certainty_NTM = NULL;

#line 145 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
nonterminal *historical_reference_possible_NTM = NULL;

#line 151 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
nonterminal *historical_reference_NTM = NULL;

#line 155 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
nonterminal *repetition_specification_NTM = NULL;

#line 165 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
nonterminal *repetitions_NTM = NULL;

#line 169 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
nonterminal *iteration_repetitions_NTM = NULL;

#line 176 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
nonterminal *turn_repetitions_NTM = NULL;

#line 180 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
nonterminal *reps_NTM = NULL;

#line 20 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_unparsed_NTM = NULL;

#line 28 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_unparsed_bal_NTM = NULL;

#line 35 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_existential_NTM = NULL;

#line 52 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_articled_NTM = NULL;

#line 58 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_pronoun_or_articled_NTM = NULL;

#line 65 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_articled_bal_NTM = NULL;

#line 96 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_articled_list_NTM = NULL;

#line 101 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_articled_tail_NTM = NULL;

#line 110 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_alternative_list_NTM = NULL;

#line 115 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_alternative_tail_NTM = NULL;

#line 157 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_as_subject_NTM = NULL;

#line 162 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_as_object_NTM = NULL;

#line 175 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_relative_phrase_limited_NTM = NULL;

#line 180 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_relative_phrase_unlimited_NTM = NULL;

#line 190 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *non_participles_NTM = NULL;

#line 193 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *probable_participle_NTM = NULL;

#line 206 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_relative_phrase_implicit_NTM = NULL;

#line 244 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_relative_phrase_explicit_NTM = NULL;

#line 274 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_nonrelative_NTM = NULL;

#line 284 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_operand_NTM = NULL;

#line 303 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_with_or_having_tail_NTM = NULL;

#line 309 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_new_property_list_NTM = NULL;

#line 314 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_new_property_tail_NTM = NULL;

#line 318 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_new_property_NTM = NULL;

#line 324 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_and_tail_NTM = NULL;

#line 336 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_kind_phrase_NTM = NULL;

#line 340 "services/linguistics-module/Chapter 4/Noun Phrases.w"
nonterminal *np_kind_phrase_unarticled_NTM = NULL;

#line 41 "services/linguistics-module/Chapter 4/Verb Phrases.w"
nonterminal *sentence_NTM = NULL;

#line 48 "services/linguistics-module/Chapter 4/Verb Phrases.w"
nonterminal *sentence_without_occurrences_NTM = NULL;

#line 552 "services/linguistics-module/Chapter 4/Verb Phrases.w"
nonterminal *pre_verb_certainty_NTM = NULL;

#line 555 "services/linguistics-module/Chapter 4/Verb Phrases.w"
nonterminal *post_verb_certainty_NTM = NULL;

#line 564 "services/linguistics-module/Chapter 4/Verb Phrases.w"
nonterminal *rc_marker_NTM = NULL;

#line 567 "services/linguistics-module/Chapter 4/Verb Phrases.w"
nonterminal *pre_verb_rc_marker_NTM = NULL;

#line 575 "services/linguistics-module/Chapter 4/Verb Phrases.w"
nonterminal *phrase_with_calling_NTM = NULL;

#line 607 "services/linguistics-module/Chapter 4/Verb Phrases.w"
nonterminal *np_x_of_y_NTM = NULL;

#line 19 "services/linguistics-module/Chapter 1/Linguistics Module.w"
COMPILE_WRITER(noun *, Nouns__log)

#line 21 "services/linguistics-module/Chapter 1/Linguistics Module.w"
void LinguisticsModule__start(void) {
	
{
#line 35 "services/linguistics-module/Chapter 1/Linguistics Module.w"
	Log__declare_aspect(LINGUISTIC_STOCK_DA, U"linguistic stock", FALSE, FALSE);
	Log__declare_aspect(TIME_PERIODS_DA, U"time periods", FALSE, FALSE);
	Log__declare_aspect(VERB_USAGES_DA, U"verb usages", FALSE, TRUE);
	Log__declare_aspect(VERB_FORMS_DA, U"verb forms", FALSE, TRUE);

}
#line 22 "services/linguistics-module/Chapter 1/Linguistics Module.w"
;
	
{
#line 41 "services/linguistics-module/Chapter 1/Linguistics Module.w"
	Writers__register_logger('t', Occurrence__log);
	Writers__register_logger('p', Prepositions__log);
	Writers__register_logger('w', Verbs__log_verb);
	Writers__register_logger('y', VerbMeanings__log);
	REGISTER_WRITER('z', Nouns__log);

}
#line 23 "services/linguistics-module/Chapter 1/Linguistics Module.w"
;
	
{
#line 54 "services/linguistics-module/Chapter 1/Linguistics Module.w"
	Memory__reason_name(STOCK_MREASON, "linguistic stock array");
	Memory__reason_name(SWS_MREASON, "small word set array");

}
#line 24 "services/linguistics-module/Chapter 1/Linguistics Module.w"
;
	Stock__create_categories();
	Cardinals__enable_in_word_form();
	Articles__mark_for_preform();
	Prepositions__mark_for_preform();
	Diagrams__declare_annotations();
}
void LinguisticsModule__end(void) {
}

#line 63 "services/linguistics-module/Chapter 1/Linguistics Module.w"
int first_round_of_nt_optimisation_made = FALSE;
void LinguisticsModule__preform_optimiser(void) {
	Cardinals__preform_optimiser();
	VerbUsages__preform_optimiser();
	Prepositions__preform_optimiser();
	if (first_round_of_nt_optimisation_made == FALSE) {
		first_round_of_nt_optimisation_made = TRUE;
		Quantifiers__make_built_in();
	}
}

#line 50 "services/linguistics-module/Chapter 1/Diagrams.w"
MAKE_ANNOTATION_FUNCTIONS(verb, verb_usage)
MAKE_ANNOTATION_FUNCTIONS(noun, noun_usage)
MAKE_ANNOTATION_FUNCTIONS(pronoun, pronoun_usage)
MAKE_ANNOTATION_FUNCTIONS(article, article_usage)
MAKE_ANNOTATION_FUNCTIONS(preposition, preposition)
MAKE_ANNOTATION_FUNCTIONS(second_preposition, preposition)
MAKE_ANNOTATION_FUNCTIONS(special_meaning, special_meaning_holder)
MAKE_ANNOTATION_FUNCTIONS(occurrence, time_period)

#line 60 "services/linguistics-module/Chapter 1/Diagrams.w"
void Diagrams__declare_annotations(void) {
	Annotations__declare_type(verbal_certainty_ANNOT,
		Diagrams__write_verbal_certainty_ANNOT);
	Annotations__declare_type(sentence_is_existential_ANNOT,
		Diagrams__write_sentence_is_existential_ANNOT);
	Annotations__declare_type(linguistic_error_here_ANNOT,
		Diagrams__write_linguistic_error_here_ANNOT);
	Annotations__declare_type(verb_ANNOT,
		Diagrams__write_verb_ANNOT);
	Annotations__declare_type(noun_ANNOT,
		Diagrams__write_noun_ANNOT);
	Annotations__declare_type(article_ANNOT,
		Diagrams__write_article_ANNOT);
	Annotations__declare_type(pronoun_ANNOT,
		Diagrams__write_pronoun_ANNOT);
	Annotations__declare_type(preposition_ANNOT,
		Diagrams__write_preposition_ANNOT);
	Annotations__declare_type(second_preposition_ANNOT,
		Diagrams__write_second_preposition_ANNOT);
	Annotations__declare_type(special_meaning_ANNOT,
		Diagrams__write_special_meaning_ANNOT);
	Annotations__declare_type(occurrence_ANNOT,
		Diagrams__write_occurrence_ANNOT);
	Annotations__declare_type(relationship_ANNOT,
		Diagrams__write_relationship_ANNOT);
}
void Diagrams__write_verbal_certainty_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, verbal_certainty_ANNOT) != UNKNOWN_CE) {
		WRITE(" {certainty:");
		Certainty__write(OUT, Annotations__read_int(p, verbal_certainty_ANNOT));
		WRITE("}");
	}
}
void Diagrams__write_sentence_is_existential_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, sentence_is_existential_ANNOT))
		WRITE(" {existential}");
}
void Diagrams__write_linguistic_error_here_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {error: ");
	switch (Annotations__read_int(p, linguistic_error_here_ANNOT)) {
		case TwoLikelihoods_LINERROR: WRITE(" two likelihoods"); break;
		default: WRITE("unknown"); break;
	}
	WRITE("}");
}
void Diagrams__write_verb_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_verb(p))
		VerbUsages__write_usage(OUT, Node__get_verb(p));
}
void Diagrams__write_noun_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_noun(p))
		Nouns__write_usage(OUT, Node__get_noun(p));
}
void Diagrams__write_article_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_article(p))
		Articles__write_usage(OUT, Node__get_article(p));
}
void Diagrams__write_pronoun_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_pronoun(p))
		Pronouns__write_usage(OUT, Node__get_pronoun(p));
}
void Diagrams__write_preposition_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_preposition(p)) {
		WRITE(" {prep1: ");
		Prepositions__log(OUT, Node__get_preposition(p));
		WRITE("}");
	}
}
void Diagrams__write_second_preposition_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_second_preposition(p)) {
		WRITE(" {prep2: ");
		Prepositions__log(OUT, Node__get_second_preposition(p));
		WRITE("}");
	}
}
void Diagrams__write_special_meaning_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_special_meaning(p))
		WRITE(" {special meaning: %S}",
			SpecialMeanings__get_name(Node__get_special_meaning(p)));
}
void Diagrams__write_occurrence_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_occurrence(p)) {
		WRITE(" {occurrence: ");
		Occurrence__log(OUT, Node__get_occurrence(p));
		WRITE("}");
	}
}
void Diagrams__write_relationship_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_relationship(p))
		WRITE(" {meaning: %S}", Node__get_relationship(p)->debugging_log_name);
}

#line 164 "services/linguistics-module/Chapter 1/Diagrams.w"
void Diagrams__setup(void) {
	NodeType__new(VERB_NT, TL_IS_5042,                     0, 0,     L3_NCAT, 0);
	NodeType__new(RELATIONSHIP_NT, TL_IS_5043,     0, 2,	 L3_NCAT, ASSERT_NFLAG);
	NodeType__new(CALLED_NT, TL_IS_5044,                 2, 2,	 L3_NCAT, 0);
	NodeType__new(WITH_NT, TL_IS_5045,                     2, 2,	 L3_NCAT, ASSERT_NFLAG);
	NodeType__new(AND_NT, TL_IS_5046,                       2, 2,	 L3_NCAT, ASSERT_NFLAG);
	NodeType__new(KIND_NT, TL_IS_5047,                     0, 1,     L3_NCAT, ASSERT_NFLAG);
	NodeType__new(UNPARSED_NOUN_NT, TL_IS_5048,   0, 0,	 L3_NCAT, ASSERT_NFLAG);
	NodeType__new(PRONOUN_NT, TL_IS_5049,               0, 0,	 L3_NCAT, ASSERT_NFLAG);
	NodeType__new(DEFECTIVE_NOUN_NT, TL_IS_5050, 0, 0,	 L3_NCAT, ASSERT_NFLAG);
	NodeType__new(PROPER_NOUN_NT, TL_IS_5051,       0, 0,	 L3_NCAT, ASSERT_NFLAG);
	NodeType__new(COMMON_NOUN_NT, TL_IS_5052,	   0, INFTY, L3_NCAT, ASSERT_NFLAG);
	NodeType__new(PROPERTY_LIST_NT, TL_IS_5053,   0, INFTY, L3_NCAT, ASSERT_NFLAG);
	NodeType__new(X_OF_Y_NT, TL_IS_5054,                 2, 2,     L3_NCAT, ASSERT_NFLAG);
}

#line 180 "services/linguistics-module/Chapter 1/Diagrams.w"
void Diagrams__parentage_permission(void) {
	NodeType__allow_parentage_for_categories(L2_NCAT, L3_NCAT);
	NodeType__allow_parentage_for_categories(L3_NCAT, L3_NCAT);
}

#line 185 "services/linguistics-module/Chapter 1/Diagrams.w"
void Diagrams__permissions(void) {
	Annotations__allow(VERB_NT, verbal_certainty_ANNOT);
	Annotations__allow(VERB_NT, sentence_is_existential_ANNOT);
	Annotations__allow(VERB_NT, verb_ANNOT);
	Annotations__allow(VERB_NT, preposition_ANNOT);
	Annotations__allow(VERB_NT, second_preposition_ANNOT);
	Annotations__allow(VERB_NT, special_meaning_ANNOT);
	Annotations__allow(VERB_NT, occurrence_ANNOT);
	Annotations__allow(UNPARSED_NOUN_NT, noun_ANNOT);
	Annotations__allow(PRONOUN_NT, pronoun_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, noun_ANNOT);
	Annotations__allow(COMMON_NOUN_NT, noun_ANNOT);
	Annotations__allow(RELATIONSHIP_NT, preposition_ANNOT);
	Annotations__allow(RELATIONSHIP_NT, relationship_ANNOT);
	Annotations__allow_for_category(L3_NCAT, linguistic_error_here_ANNOT);
	Annotations__allow_for_category(L3_NCAT, article_ANNOT);
}

#line 208 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_arity0(node_type_t t, wording W) {
	parse_node *P = Node__new(t);
	Node__set_text(P, W);
	return P;
}

#line 214 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_arity1(node_type_t t, wording W, parse_node *A) {
	parse_node *P = Node__new(t);
	Node__set_text(P, W);
	if (A == NULL) internal_error("no child of arity-1 node");
	P->down = A;
	return P;
}

#line 222 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_arity2(node_type_t t, wording W, parse_node *A, parse_node *B) {
	parse_node *P = Node__new(t);
	Node__set_text(P, W);
	if (A == NULL) internal_error("no first child of arity-2 node");
	if (B == NULL) internal_error("no second child of arity-2 node");
	P->down = A; P->down->next = B;
	return P;
}

#line 243 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_UNPARSED_NOUN(wording W) {
	if (preform_lookahead_mode) return NULL;
	return Diagrams__new_arity0(UNPARSED_NOUN_NT, W);
}

#line 248 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_DEFECTIVE(wording W) {
	if (preform_lookahead_mode) return NULL;
	return Diagrams__new_arity0(DEFECTIVE_NOUN_NT, W);
}

#line 253 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_PROPER_NOUN(wording W) {
	if (preform_lookahead_mode) return NULL;
	return Diagrams__new_arity0(PROPER_NOUN_NT, W);
}

#line 258 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_PROPERTY_LIST(wording W) {
	if (preform_lookahead_mode) return NULL;
	return Diagrams__new_arity0(PROPERTY_LIST_NT, W);
}

#line 263 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_PRONOUN(wording W, pronoun_usage *pro) {
	if (preform_lookahead_mode) return NULL;
	parse_node *PN = Diagrams__new_arity0(PRONOUN_NT, W);
	Node__set_pronoun(PN, pro);
	return PN;
}

#line 270 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_KIND(wording W, parse_node *O) {
	if (preform_lookahead_mode) return NULL;
	if (O == NULL) return Diagrams__new_arity0(KIND_NT, W);
	return Diagrams__new_arity1(KIND_NT, W, O);
}

#line 276 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_RELATIONSHIP(wording W, VERB_MEANING_LINGUISTICS_TYPE *R,
	parse_node *O) {
	if (preform_lookahead_mode) return NULL;
	parse_node *P = Diagrams__new_arity1(RELATIONSHIP_NT, W, O);
	Node__set_relationship(P, R);
	return P;
}

#line 284 "services/linguistics-module/Chapter 1/Diagrams.w"
int Diagrams__is_possessive_RELATIONSHIP(parse_node *py) {
	if ((py) && (Node__get_type(py) == RELATIONSHIP_NT) &&
		(Node__get_relationship(py)) &&
		(VerbMeanings__reverse_VMT(Node__get_relationship(py)) == VERB_MEANING_POSSESSION))
		return TRUE;
	return FALSE;
}

#line 292 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_implied_RELATIONSHIP(wording W, VERB_MEANING_LINGUISTICS_TYPE *R) {
	if (preform_lookahead_mode) return NULL;
	return Diagrams__new_RELATIONSHIP(W, R, Diagrams__new_PRONOUN(W, Pronouns__get_implied()));
}

#line 297 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_AND(int wn, parse_node *X, parse_node *Y) {
	if (preform_lookahead_mode) return NULL;
	return Diagrams__new_arity2(AND_NT, Wordings__one_word(wn), X, Y);
}

#line 302 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_WITH(int wn, parse_node *X, parse_node *Y) {
	if (preform_lookahead_mode) return NULL;
	return Diagrams__new_arity2(WITH_NT, Wordings__one_word(wn), X, Y);
}

#line 307 "services/linguistics-module/Chapter 1/Diagrams.w"
parse_node *Diagrams__new_CALLED(wording W, parse_node *X, parse_node *Y) {
	if (preform_lookahead_mode) return NULL;
	return Diagrams__new_arity2(CALLED_NT, W, X, Y);
}

#line 19 "services/linguistics-module/Chapter 1/Stock Control.w"
void Stock__create_categories(void) {
	Adjectives__create_category();
	Articles__create_category();
	Nouns__create_category();
	Pronouns__create_category();
	Prepositions__create_category();
	Quantifiers__create_category();
	Verbs__create_category();
	Verbs__create_forms_category();
}

#line 33 "services/linguistics-module/Chapter 1/Stock Control.w"
grammatical_category *Stock__new_category(text_stream *name) {
	grammatical_category *cat = CREATE(grammatical_category);
	cat->name = Str__duplicate(name);
	cat->methods = Methods__new_set();
	cat->number_of_items = 0;
	return cat;
}

#line 62 "services/linguistics-module/Chapter 1/Stock Control.w"
linguistic_stock_item **flat_array_of_stock = NULL;
int flat_array_of_stock_extent = 0;

#line 65 "services/linguistics-module/Chapter 1/Stock Control.w"
linguistic_stock_item *Stock__new(grammatical_category *cat, general_pointer data) {
	linguistic_stock_item *item = CREATE(linguistic_stock_item);
	item->category = cat;
	item->data = data;
	cat->number_of_items++;
	
{
#line 81 "services/linguistics-module/Chapter 1/Stock Control.w"
	if (NUMBER_CREATED(linguistic_stock_item) > flat_array_of_stock_extent) {
		int new_fa_extent = 4*flat_array_of_stock_extent;
		if (new_fa_extent == 0) new_fa_extent = 2048;
		linguistic_stock_item **new_fa =
			Memory__calloc(new_fa_extent, sizeof(linguistic_stock_item *), STOCK_MREASON);
		for (int i=0; i<new_fa_extent; i++)
			if (i < flat_array_of_stock_extent)
				new_fa[i] = flat_array_of_stock[i];
			else
				new_fa[i] = NULL;
		if (flat_array_of_stock)
			Memory__I7_array_free(flat_array_of_stock, STOCK_MREASON,
				flat_array_of_stock_extent, sizeof(linguistic_stock_item *));
		flat_array_of_stock = new_fa;
		flat_array_of_stock_extent = new_fa_extent;
	}

}
#line 70 "services/linguistics-module/Chapter 1/Stock Control.w"
;
	flat_array_of_stock[item->allocation_id] = item;
	LOGIF(LINGUISTIC_STOCK, "Added to stock: ");
	if (Log__aspect_switched_on(LINGUISTIC_STOCK_DA)) Stock__log(item);
	return item;
}

#line 102 "services/linguistics-module/Chapter 1/Stock Control.w"
void Stock__log(linguistic_stock_item *item) {
	LOG("%S: ", item->category->name);
	VOID_METHOD_CALL(item->category, LOG_GRAMMATICAL_CATEGORY_MTID, item->data);
	LOG("\n");
}

#line 108 "services/linguistics-module/Chapter 1/Stock Control.w"
void Stock__log_all(void) {
	grammatical_category *cat;
	LOOP_OVER(cat, grammatical_category)
		LOG("%S: %d item%s\n", cat->name, cat->number_of_items,
			(cat->number_of_items==1)?"":"s");
	LOG("total in all categories: %d\n\n", NUMBER_CREATED(linguistic_stock_item));
	linguistic_stock_item *item;
	LOOP_OVER(cat, grammatical_category) {
		LOOP_OVER(item, linguistic_stock_item)
			if (item->category == cat)
				Stock__log(item);
		LOG("\n");
	}
}

#line 130 "services/linguistics-module/Chapter 1/Stock Control.w"
lcon_ti Stock__to_lcon(linguistic_stock_item *item) {
	return Lcon__of_id(1 + item->allocation_id);
}

#line 134 "services/linguistics-module/Chapter 1/Stock Control.w"
linguistic_stock_item *Stock__from_lcon(lcon_ti l) {
	int id = Lcon__get_id(l) - 1;
	if ((id < 0) || (id >= flat_array_of_stock_extent)) return NULL;
	return flat_array_of_stock[id];
}

#line 167 "services/linguistics-module/Chapter 1/Stock Control.w"
grammatical_usage *Stock__new_usage(linguistic_stock_item *item, NATURAL_LANGUAGE_WORDS_TYPE *L) {
	grammatical_usage *gu = CREATE(grammatical_usage);
	gu->used = item;
	gu->language = L;
	gu->no_possible_forms = 0;
	return gu;
}

#line 175 "services/linguistics-module/Chapter 1/Stock Control.w"
void Stock__add_form_to_usage(grammatical_usage *gu, lcon_ti f) {
	if (gu->used) f = Lcon__set_id(f, 1 + gu->used->allocation_id);
	if (gu->no_possible_forms >= MAX_GU_FORMS) internal_error("too many forms");
	gu->possible_forms[gu->no_possible_forms++] = f;
}

#line 181 "services/linguistics-module/Chapter 1/Stock Control.w"
lcon_ti Stock__first_form_in_usage(grammatical_usage *gu) {
	if (gu->no_possible_forms == 0) internal_error("unformed usage");
	return gu->possible_forms[0];
}

#line 186 "services/linguistics-module/Chapter 1/Stock Control.w"
void Stock__write_usage(OUTPUT_STREAM, grammatical_usage *gu, int desiderata) {
	if (gu->no_possible_forms == 0) WRITE("<unformed usage>");
	Lcon__write_set(OUT, gu->possible_forms, gu->no_possible_forms, desiderata);
}

#line 191 "services/linguistics-module/Chapter 1/Stock Control.w"
int Stock__usage_might_be_singular(grammatical_usage *gu) {
	if (gu)
		for (int i=0; i<gu->no_possible_forms; i++)
			if (Lcon__get_number(gu->possible_forms[i]) == SINGULAR_NUMBER)
				return TRUE;
	return FALSE;
}

#line 199 "services/linguistics-module/Chapter 1/Stock Control.w"
int Stock__usage_might_be_third_person(grammatical_usage *gu) {
	if (gu)
		for (int i=0; i<gu->no_possible_forms; i++)
			if (Lcon__get_person(gu->possible_forms[i]) == THIRD_PERSON)
				return TRUE;
	return FALSE;
}

#line 228 "services/linguistics-module/Chapter 1/Stock Control.w"
small_word_set *Stock__new_sws(int capacity) {
	small_word_set *sws = CREATE(small_word_set);
	sws->used = 0;
	sws->extent = capacity;
	sws->word_ve = (vocabulary_entry **)
		(Memory__calloc(sws->extent, sizeof(vocabulary_entry *), SWS_MREASON));
	sws->results = (void **)
		(Memory__calloc(sws->extent, sizeof(void *), SWS_MREASON));
	return sws;
}

#line 242 "services/linguistics-module/Chapter 1/Stock Control.w"
void *Stock__find_in_sws(small_word_set *sws, vocabulary_entry *ve) {
	for (int i=0; i<sws->used; i++)
		if (ve == sws->word_ve[i])
			return sws->results[i];
	return NULL;
}

#line 249 "services/linguistics-module/Chapter 1/Stock Control.w"
void Stock__add_to_sws(small_word_set *sws, vocabulary_entry *ve, void *res) {
	if (sws->used >= sws->extent) internal_error("small word set exhausted");
	sws->word_ve[sws->used] = ve;
	sws->results[sws->used] = res;
	sws->used++;
}

#line 256 "services/linguistics-module/Chapter 1/Stock Control.w"
int cardinal_number_in_words_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 275 "services/linguistics-module/Chapter 1/Stock Control.w"
int ordinal_number_in_words_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 52 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
void Cardinals__preform_optimiser(void) {
	NTI__every_word_in_match_must_have_my_NTI_bit(cardinal_number_NTM);
	NTI__every_word_in_match_must_have_my_NTI_bit(ordinal_number_NTM);
	for (int wn = 0; wn < lexer_wordcount; wn++) {
		if (Vocabulary__test_flags(wn, NUMBER_MC))
			Cardinals__mark_as_cardinal(Lexer__word(wn));
		if (Vocabulary__test_flags(wn, ORDINAL_MC))
			Cardinals__mark_as_ordinal(Lexer__word(wn));
	}
}

#line 63 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
void Cardinals__mark_as_cardinal(vocabulary_entry *ve) {
	NTI__mark_vocabulary(ve, cardinal_number_NTM);
}

#line 67 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
void Cardinals__mark_as_ordinal(vocabulary_entry *ve) {
	NTI__mark_vocabulary(ve, ordinal_number_NTM);
}

#line 71 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
void Cardinals__enable_in_word_form(void) {
	NTI__give_nt_reserved_incidence_bit(cardinal_number_NTM, CARDINAL_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(ordinal_number_NTM, ORDINAL_RES_NT_BIT);

	Nonterminals__make_numbering(cardinal_number_in_words_NTM);
	Nonterminals__flag_words_with(cardinal_number_in_words_NTM, NUMBER_MC);

	Nonterminals__make_numbering(ordinal_number_in_words_NTM);
	Nonterminals__flag_words_with(ordinal_number_in_words_NTM, ORDINAL_MC);
}

#line 82 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
int cardinal_number_NTMR(wording W, int *X, void **XP) {

#line 88 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
	if (Vocabulary__test_flags(Wordings__first_wn(W), NUMBER_MC)) {
		int N = Vocabulary__get_literal_number_value(Lexer__word(Wordings__first_wn(W)));
		
{
#line 118 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
	#ifdef CORE_MODULE
	if (Task__veto_number(N)) {
		
		Vocabulary__set_literal_number_value(Lexer__word(Wordings__first_wn(W)), 1);
		return FALSE;;
	}
	#endif

}
#line 90 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
;
		*X = N;;
		return TRUE;
	}
	return FALSE;;
}

#line 97 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
int ordinal_number_NTMR(wording W, int *X, void **XP) {

#line 98 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
	if (Vocabulary__test_flags(Wordings__first_wn(W), ORDINAL_MC)) {
		int N = Vocabulary__get_literal_number_value(Lexer__word(Wordings__first_wn(W)));
		
{
#line 118 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
	#ifdef CORE_MODULE
	if (Task__veto_number(N)) {
		
		Vocabulary__set_literal_number_value(Lexer__word(Wordings__first_wn(W)), 1);
		return FALSE;;
	}
	#endif

}
#line 100 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
;
		*X = N;;
		return TRUE;
	}
	return FALSE;;
}

#line 107 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
int cardinal_number_unlimited_NTMR(wording W, int *X, void **XP) {

#line 130 "services/linguistics-module/Chapter 1/Cardinals and Ordinals.w"
	if (Vocabulary__test_flags(Wordings__first_wn(W), NUMBER_MC)) {
		int N = Vocabulary__get_literal_number_value(Lexer__word(Wordings__first_wn(W)));
		*X = N;;
		return TRUE;
	}
	return FALSE;;
}

#line 33 "services/linguistics-module/Chapter 2/Adjectives.w"
grammatical_category *adjectives_category = NULL;
void Adjectives__create_category(void) {
	adjectives_category = Stock__new_category(TL_IS_5055);
	METHOD_ADD(adjectives_category, LOG_GRAMMATICAL_CATEGORY_MTID, Adjectives__log_item);
}

#line 39 "services/linguistics-module/Chapter 2/Adjectives.w"
void Adjectives__log_item(grammatical_category *cat, general_pointer data) {
	adjective *adj = RETRIEVE_POINTER_adjective(data);
	Adjectives__log(adj);
}

#line 44 "services/linguistics-module/Chapter 2/Adjectives.w"
adjective *Adjectives__from_lcon(lcon_ti lcon) {
	linguistic_stock_item *item = Stock__from_lcon(lcon);
	if (item == NULL) return NULL;
	return RETRIEVE_POINTER_adjective(item->data);
}

#line 55 "services/linguistics-module/Chapter 2/Adjectives.w"
adjective *Adjectives__declare(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	adjective *adj;
	LOOP_OVER(adj, adjective) {
		wording C = Clusters__get_form_in_language(adj->adjective_names, FALSE, nl);
		if (Wordings__match(C, W)) return adj;
	}
	adj = NULL;
	if (Wordings__nonempty(W)) adj = Adjectives__parse(W);
	if (adj) return adj;
	adj = CREATE(adjective);
	adj->adjective_names = Clusters__new();
	Clusters__add_with_agreements(adj->adjective_names, W, nl);
	#ifdef ADJECTIVE_MEANING_LINGUISTICS_CALLBACK
	ADJECTIVE_MEANING_LINGUISTICS_CALLBACK(adj);
	#endif
	#ifdef ADJECTIVE_COMPILATION_LINGUISTICS_CALLBACK
	ADJECTIVE_COMPILATION_LINGUISTICS_CALLBACK(adj, W);
	#endif
	
{
#line 85 "services/linguistics-module/Chapter 2/Adjectives.w"
	if ((nl == NULL) && (Wordings__nonempty(W))) {
		#ifdef ADJECTIVE_NAME_VETTING_LINGUISTICS_CALLBACK
		if (ADJECTIVE_NAME_VETTING_LINGUISTICS_CALLBACK(W)) {
		#endif
			Lexicon__register(ADJECTIVE_MC, W, STORE_POINTER_adjective(adj));
			LOOP_THROUGH_WORDING(n, W) NTI__mark_word(n, adjective_name_NTM);
		#ifdef ADJECTIVE_NAME_VETTING_LINGUISTICS_CALLBACK
		}
		#endif
	}

}
#line 73 "services/linguistics-module/Chapter 2/Adjectives.w"
;
	adj->in_stock = Stock__new(adjectives_category, STORE_POINTER_adjective(adj));
	return adj;
}

#line 97 "services/linguistics-module/Chapter 2/Adjectives.w"
wording Adjectives__get_nominative_singular(adjective *adj) {
	return Clusters__get_form(adj->adjective_names, FALSE);
}

#line 101 "services/linguistics-module/Chapter 2/Adjectives.w"
int adjective_name_NTMR(wording W, int *X, void **XP) {

#line 108 "services/linguistics-module/Chapter 2/Adjectives.w"
	parse_node *p = Lexicon__retrieve(ADJECTIVE_MC, W);
	if (p) {
		adjective *adj = RETRIEVE_POINTER_adjective(Lexicon__get_data(Node__get_meaning(p)));
		*XP = adj;;
		return TRUE;
	}
	return FALSE;;
}

#line 120 "services/linguistics-module/Chapter 2/Adjectives.w"
adjective *Adjectives__parse(wording W) {
	if (Preform__parse_nt_against_word_range(adjective_name_NTM, W, NULL, NULL)) return most_recent_result_p;
	return NULL;
}

#line 129 "services/linguistics-module/Chapter 2/Adjectives.w"
void Adjectives__test_adjective(OUTPUT_STREAM, wording W) {
	adjective *adj = Adjectives__declare(W, NULL);
	if (adj == NULL) { WRITE("Failed test\n"); return; }
	for (int g = NEUTER_GENDER; g <= FEMININE_GENDER; g++) {
		switch (g) {
			case NEUTER_GENDER: WRITE("neuter "); break;
			case MASCULINE_GENDER: WRITE("masculine "); break;
			case FEMININE_GENDER: WRITE("feminine "); break;
		}
		for (int n = 1; n <= 2; n++) {
			if (n == 1) WRITE("singular: "); else WRITE(" / plural: ");
			wording C = Clusters__get_form_general(adj->adjective_names,
				NULL, n, g);
			WRITE("%W", C);
		}
		WRITE("^");
	}
}

#line 152 "services/linguistics-module/Chapter 2/Adjectives.w"
void Adjectives__log(adjective *adj) {
	Adjectives__write(DL, adj);
}
void Adjectives__write(OUTPUT_STREAM, adjective *adj) {
	if (adj == NULL) { WRITE("<null adjectival phrase>"); return; }
	wording W = Adjectives__get_nominative_singular(adj);
	WRITE("'%W'", W);
}

#line 26 "services/linguistics-module/Chapter 2/Articles.w"
void Articles__write_usage(OUTPUT_STREAM, article_usage *au) {
	WRITE(" {%S '%V'", au->article_used->name, au->word_used);
	Stock__write_usage(OUT, au->usage, GENDER_LCW + NUMBER_LCW + CASE_LCW);
	WRITE("}");
}

#line 35 "services/linguistics-module/Chapter 2/Articles.w"
grammatical_category *articles_category = NULL;
article *definite_article = NULL;
article *indefinite_article = NULL;

#line 39 "services/linguistics-module/Chapter 2/Articles.w"
void Articles__create_category(void) {
	articles_category = Stock__new_category(TL_IS_5056);
	METHOD_ADD(articles_category, LOG_GRAMMATICAL_CATEGORY_MTID, Articles__log_item);
	definite_article = Articles__new(TL_IS_5057);
	indefinite_article = Articles__new(TL_IS_5058);
}

#line 46 "services/linguistics-module/Chapter 2/Articles.w"
article *Articles__new(text_stream *name) {
	article *P = CREATE(article);
	P->name = Str__duplicate(name);
	P->in_stock = Stock__new(articles_category, STORE_POINTER_article(P));
	return P;
}

#line 53 "services/linguistics-module/Chapter 2/Articles.w"
void Articles__log_item(grammatical_category *cat, general_pointer data) {
	article *P = RETRIEVE_POINTER_article(data);
	LOG("%S", P->name);
}

#line 62 "services/linguistics-module/Chapter 2/Articles.w"
article *Articles__from_lcon(lcon_ti lcon) {
	linguistic_stock_item *item = Stock__from_lcon(lcon);
	if (item == NULL) return NULL;
	return RETRIEVE_POINTER_article(item->data);
}

#line 68 "services/linguistics-module/Chapter 2/Articles.w"
void Articles__write_lcon(OUTPUT_STREAM, lcon_ti lcon) {
	article *P = Articles__from_lcon(lcon);
	WRITE(" %S ", P->name);
	Lcon__write_number(OUT, Lcon__get_number(lcon));
	Lcon__write_gender(OUT, Lcon__get_gender(lcon));
}

#line 75 "services/linguistics-module/Chapter 2/Articles.w"
int Articles__may_be_definite(article_usage *au) {
	if ((au) && (au->article_used == definite_article)) return TRUE;
	return FALSE;
}

#line 85 "services/linguistics-module/Chapter 2/Articles.w"
void Articles__mark_for_preform(void) {
	NTI__give_nt_reserved_incidence_bit(article_NTM, ARTICLE_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(definite_article_NTM, ARTICLE_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(indefinite_article_NTM, ARTICLE_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(definite_article_table_NTM, ARTICLE_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(indefinite_article_table_NTM, ARTICLE_RES_NT_BIT);
}

#line 93 "services/linguistics-module/Chapter 2/Articles.w"
int optional_definite_article_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 98 "services/linguistics-module/Chapter 2/Articles.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 101 "services/linguistics-module/Chapter 2/Articles.w"
int optional_indefinite_article_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 102 "services/linguistics-module/Chapter 2/Articles.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 105 "services/linguistics-module/Chapter 2/Articles.w"
int optional_article_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 106 "services/linguistics-module/Chapter 2/Articles.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 109 "services/linguistics-module/Chapter 2/Articles.w"
int compulsory_article_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 110 "services/linguistics-module/Chapter 2/Articles.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 113 "services/linguistics-module/Chapter 2/Articles.w"
wording Articles__remove_the(wording W) {
	if ((Wordings__length(W) > 1) && (Preform__parse_nt_against_word_range(optional_definite_article_NTM, W, NULL, NULL)))
		return GET_RW(optional_definite_article_NTM, 1);
	return W;
}

#line 119 "services/linguistics-module/Chapter 2/Articles.w"
wording Articles__remove_article(wording W) {
	if (Wordings__nonempty(W)) {
		Preform__parse_nt_against_word_range(optional_article_NTM, W, NULL, NULL);
		return GET_RW(optional_article_NTM, 1);
	}
	return W;
}

#line 133 "services/linguistics-module/Chapter 2/Articles.w"
small_word_set *article_sws = NULL, *definite_article_sws = NULL, *indefinite_article_sws = NULL;

#line 142 "services/linguistics-module/Chapter 2/Articles.w"
void Articles__create_small_word_sets(void) {
	article_sws = Stock__new_sws(ARTICLE_SWS_CAPACITY);
	Articles__add(article_sws, definite_article_table_NTM, definite_article);
	Articles__add(article_sws, indefinite_article_table_NTM, indefinite_article);

	definite_article_sws = Stock__new_sws(ARTICLE_SWS_CAPACITY);
	Articles__add(definite_article_sws, definite_article_table_NTM, definite_article);

	indefinite_article_sws = Stock__new_sws(ARTICLE_SWS_CAPACITY);
	Articles__add(indefinite_article_sws, indefinite_article_table_NTM, indefinite_article);
}

#line 158 "services/linguistics-module/Chapter 2/Articles.w"
small_word_set *Articles__add(small_word_set *sws, nonterminal *nt, article *a) {
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		int c = 0;
		for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
			int t = 0;
			for (ptoken *pt = pr->first_pt; pt; pt = pt->next_pt) {
				for (ptoken *alt = pt; alt; alt = alt->alternative_ptoken)  {
					if (alt->ptoken_category != FIXED_WORD_PTC)
						PreformUtilities__production_error(nt, pr,
							"article sets must contain single fixed words");
					else {
						article_usage *au =
							(article_usage *) Stock__find_in_sws(sws, alt->ve_pt);
						if (au == NULL) {
							au = CREATE(article_usage);
							au->article_used = a;
							au->word_used = alt->ve_pt;
							au->usage = Stock__new_usage(a->in_stock, NULL);
							Stock__add_to_sws(sws, alt->ve_pt, au);
						}
						lcon_ti lcon = Stock__to_lcon(a->in_stock);
						lcon = Lcon__set_number(lcon, t%2);
						lcon = Lcon__set_gender(lcon, 1 + t/2);
						lcon = Lcon__set_case(lcon, c);
						Stock__add_form_to_usage(au->usage, lcon);
					}
				}
				t++;
			}
			c++;
		}
		if (c != Declensions__no_cases(pl->definition_language))
			PreformUtilities__production_error(nt, NULL,
				"wrong number of cases in article set");
	}
	return sws;
}

#line 196 "services/linguistics-module/Chapter 2/Articles.w"
int article_NTMR(wording W, int *X, void **XP) {

#line 200 "services/linguistics-module/Chapter 2/Articles.w"
	if (article_sws == NULL) Articles__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	article_usage *au = Stock__find_in_sws(article_sws, ve);
	if (au) { *X = 0;*XP = au;; return TRUE; }
	return FALSE;;
}

#line 207 "services/linguistics-module/Chapter 2/Articles.w"
int definite_article_NTMR(wording W, int *X, void **XP) {

#line 208 "services/linguistics-module/Chapter 2/Articles.w"
	if (article_sws == NULL) Articles__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	article_usage *au = Stock__find_in_sws(definite_article_sws, ve);
	if (au) { *X = 0;*XP = au;; return TRUE; }
	return FALSE;;
}

#line 215 "services/linguistics-module/Chapter 2/Articles.w"
int indefinite_article_NTMR(wording W, int *X, void **XP) {

#line 216 "services/linguistics-module/Chapter 2/Articles.w"
	if (article_sws == NULL) Articles__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	article_usage *au = Stock__find_in_sws(indefinite_article_sws, ve);
	if (au) { *X = 0;*XP = au;; return TRUE; }
	return FALSE;;
}

#line 223 "services/linguistics-module/Chapter 2/Articles.w"
int definite_article_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 236 "services/linguistics-module/Chapter 2/Articles.w"
int indefinite_article_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 244 "services/linguistics-module/Chapter 2/Articles.w"
void Articles__test(OUTPUT_STREAM) {
	WRITE("article_sws:\n");
	Articles__write_sws(OUT, article_sws);
	WRITE("definite_article_sws:\n");
	Articles__write_sws(OUT, definite_article_sws);
	WRITE("indefinite_article_sws:\n");
	Articles__write_sws(OUT, indefinite_article_sws);
}

#line 253 "services/linguistics-module/Chapter 2/Articles.w"
void Articles__write_sws(OUTPUT_STREAM, small_word_set *sws) {
	for (int i=0; i<sws->used; i++) {
		WRITE("(%d) %V:", i, sws->word_ve[i]);
		article_usage *au = (article_usage *) sws->results[i];
		Articles__write_usage(OUT, au);
		WRITE("\n");
	}
}

#line 60 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
quantifier
	*for_all_quantifier = NULL,    *not_for_all_quantifier = NULL,
	*exists_quantifier = NULL,     *not_exists_quantifier = NULL,
	*all_but_quantifier = NULL,    *not_all_but_quantifier = NULL,
	*almost_all_quantifier = NULL, *almost_no_quantifier = NULL,
	*most_quantifier = NULL,       *under_half_quantifier = NULL,
	*at_least_quantifier = NULL,   *more_than_quantifier = NULL,
	*at_most_quantifier = NULL,    *less_than_quantifier = NULL,
	*exactly_quantifier = NULL,    *other_than_quantifier = NULL;

#line 100 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
grammatical_category *determiners_category = NULL;
void Quantifiers__create_category(void) {
	determiners_category = Stock__new_category(TL_IS_5059);
	METHOD_ADD(determiners_category, LOG_GRAMMATICAL_CATEGORY_MTID, Quantifiers__log_item);
}

#line 106 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
void Quantifiers__log_item(grammatical_category *cat, general_pointer data) {
	determiner *D = RETRIEVE_POINTER_determiner(data);
	LOG("'%A' --> %s", &(D->text_of_det), D->quantifier_meant->log_text);
}

#line 117 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
quantifier *Quantifiers__quant_new(text_stream *op, int T, int is_comp, char *text) {
	quantifier *quant = CREATE(quantifier);
	#ifdef CORE_MODULE
	if (Str__eq(op, TL_IS_5060))      quant->operator_prim = EQ_BIP;
	else if (Str__eq(op, TL_IS_5061)) quant->operator_prim = NE_BIP;
	else if (Str__eq(op, TL_IS_5062)) quant->operator_prim = GE_BIP;
	else if (Str__eq(op, TL_IS_5063))  quant->operator_prim = GT_BIP;
	else if (Str__eq(op, TL_IS_5064)) quant->operator_prim = LE_BIP;
	else if (Str__eq(op, TL_IS_5065))  quant->operator_prim = LT_BIP;
	else internal_error("unfamiliar operator");
	#endif

	quant->T_coefficient = T; quant->is_complementary = is_comp;
	quant->can_be_used_in_now = FALSE;
	quant->can_be_used_in_assertions = FALSE;
	quant->negated_quant = NULL;
	quant->log_text = text;
	return quant;
}

#line 177 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
void Quantifiers__quants_negate_each_other(quantifier *qx, quantifier *qy) {
	qx->negated_quant = qy; qy->negated_quant = qx;
}
quantifier *Quantifiers__get_negation(quantifier *quant) {
	return quant->negated_quant;
}

#line 187 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
void Quantifiers__log(OUTPUT_STREAM, quantifier *quant, int parameter) {
	if (quant == NULL) { WRITE("<NULL-QUANTIFIER>"); return; }
	WRITE(quant->log_text, parameter);
}

#if defined(CORE_MODULE)
#line 220 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
void Quantifiers__emit_test(quantifier *quant,
	int quantification_parameter, inter_symbol *qcy, inter_symbol *qcn) {

	EmitCode__inv(quant->operator_prim);
	EmitCode__down();

	int TC = quant->T_coefficient;
	switch (TC) {
		case -1:
			if (quant->is_complementary) {
				EmitCode__val_symbol(K_value, qcy);
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, qcn);
					EmitCode__val_number((inter_ti) quantification_parameter);
				EmitCode__up();
			} else {
				EmitCode__val_symbol(K_value, qcy);
				EmitCode__val_number((inter_ti) quantification_parameter);
			}
			break;
		case 10:
			EmitCode__val_symbol(K_value, qcy);
			EmitCode__val_symbol(K_value, qcn);
			break;
		case 0:
			EmitCode__val_symbol(K_value, qcy);
			EmitCode__val_number(0);
			break;
		default:
			if (quant->operator_prim != EQ_BIP) {
				EmitCode__inv(TIMES_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, qcy);
					EmitCode__val_number(10);
				EmitCode__up();
				EmitCode__inv(TIMES_BIP);
				EmitCode__down();
					EmitCode__val_number((inter_ti) TC);
					EmitCode__val_symbol(K_value, qcn);
				EmitCode__up();
			} else {
				EmitCode__val_symbol(K_value, qcy);
				EmitCode__inv(DIVIDE_BIP);
				EmitCode__down();
					EmitCode__inv(TIMES_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) TC);
						EmitCode__val_symbol(K_value, qcn);
					EmitCode__up();
					EmitCode__val_number(10);
				EmitCode__up();
			}
			break;
	}
	EmitCode__up();
}
#endif

#line 288 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
int Quantifiers__is_now_assertable(quantifier *quant) {
	return quant->can_be_used_in_now;
}

#line 298 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
int Quantifiers__can_be_used_in_assertions(quantifier *quant) {
	return quant->can_be_used_in_assertions;
}

#line 329 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
determiner *Quantifiers__det_new(int not, int pr, int num, quantifier *quant, char *text) {
	word_assemblage wa;
	if (pr < 0) wa = WordAssemblages__lit_0();
	else wa = PreformUtilities__wording(determiner_names_NTM, pr);
	determiner *det = CREATE(determiner);
	det->text_of_det = wa;
	det->takes_number = num;
	det->allows_prefixed_not = not;
	det->quantifier_meant = quant;
	if (quant == NULL) internal_error("created meaningless quantifier");
	det->index_text = text;
	det->in_stock = Stock__new(determiners_category, STORE_POINTER_determiner(det));
	return det;
}

#line 344 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
int determiner_names_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 371 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
int negated_clause_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 391 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
int Quantifiers__parse_against_text(wording W, int *which_P, quantifier **which_quant) {
	if (Preform__parse_nt_against_word_range(excluded_from_determiners_NTM, W, NULL, NULL)) return -1;
	int not_flag = Preform__parse_nt_against_word_range(negated_clause_NTM, W, NULL, NULL);
	if (not_flag) W = GET_RW(negated_clause_NTM, 1);

	*which_P = -1; *which_quant = NULL;

	determiner *det;
	LOOP_BACKWARDS_OVER(det, determiner) {
		if ((not_flag) && (det->allows_prefixed_not == FALSE)) continue;
		wording XW = Quantifiers__det_parse_against_text(W, det, which_P);
		if (Wordings__nonempty(XW)) {
			if (not_flag) *which_quant = det->quantifier_meant->negated_quant;
			else *which_quant = det->quantifier_meant;
			return Wordings__first_wn(XW);
		}
	}
	return -1;
}

#line 411 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
int determination_of_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 426 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
		case 0: *X = TRUE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 427 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
		case 1: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 428 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
		case 2: *X = TRUE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 442 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
int excluded_from_determiners_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 453 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
wording Quantifiers__det_parse_against_text(wording W, determiner *det, int *which_P) {
	int parameter = -1;
	if (Wordings__empty(W)) return W;
	int x = WordAssemblages__parse_as_weakly_initial_text(W, &(det->text_of_det),
		EMPTY_WORDING, TRUE, FALSE);
	W = Wordings__from(W, x);
	if (Wordings__empty(W)) return W;
	if (det->takes_number) {
		if ((Preform__parse_nt_against_word_range(cardinal_number_NTM, Wordings__one_word(x), NULL, NULL) == FALSE) ||
			(Word__unexpectedly_upper_case(x))) return EMPTY_WORDING;
		W = Wordings__trim_first_word(W);
		if (Wordings__empty(W)) return W;
		parameter = most_recent_result;
	}
	if (Preform__parse_nt_against_word_range(determination_of_NTM, W, NULL, NULL)) {
		W = GET_RW(determination_of_NTM, 1);
		*which_P = parameter;
		W = Articles__remove_the(W);
	} else W = EMPTY_WORDING;
	return W;
}

#line 481 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
void Quantifiers__make_built_in(void) {
	
{
#line 522 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
	for_all_quantifier     = Quantifiers__quant_new(TL_IS_5066, 10, FALSE, "ForAll");
	not_for_all_quantifier = Quantifiers__quant_new(TL_IS_5067, 10, FALSE, "NotAll");
	exists_quantifier      = Quantifiers__quant_new(TL_IS_5068, 0, FALSE, "Exists");
	not_exists_quantifier  = Quantifiers__quant_new(TL_IS_5069, 0, FALSE, "DoesNotExist");

	for_all_quantifier->can_be_used_in_now = TRUE;
	for_all_quantifier->can_be_used_in_assertions = TRUE;
	not_exists_quantifier->can_be_used_in_now = TRUE;

	Quantifiers__quants_negate_each_other(for_all_quantifier, not_for_all_quantifier);
	Quantifiers__quants_negate_each_other(exists_quantifier, not_exists_quantifier);

	Quantifiers__det_new(TRUE, ALL_DET_NAME, FALSE, for_all_quantifier,
		"used in conditions: 'if all of the doors are open'");
	Quantifiers__det_new(FALSE, EACH_DET_NAME, FALSE, for_all_quantifier,
		"- see </i>all<i>");
	Quantifiers__det_new(TRUE, EVERY_DET_NAME, FALSE, for_all_quantifier,
		"- see </i>all<i>, and can also be used in generalisations such as "
		"'A nose is part of every person.'");
	Quantifiers__det_new(FALSE, NO_DET_NAME, FALSE, not_exists_quantifier,
		"opposite of 'all': 'if no door is open...'");
	Quantifiers__det_new(FALSE, NONE_DET_NAME, FALSE, not_exists_quantifier,
		"opposite of 'all of': 'if none of the doors is open...'");
	Quantifiers__det_new(FALSE, SOME_DET_NAME, FALSE, exists_quantifier, NULL);
	Quantifiers__det_new(FALSE, ANY_DET_NAME, FALSE, exists_quantifier, NULL);

}
#line 482 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
;
	
{
#line 558 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
	all_but_quantifier     = Quantifiers__quant_new(TL_IS_5070, -1, TRUE, "AllBut%d");
	not_all_but_quantifier = Quantifiers__quant_new(TL_IS_5071, -1, TRUE, "NotAllBut%d");

	Quantifiers__quants_negate_each_other(all_but_quantifier, not_all_but_quantifier);

	Quantifiers__det_new(FALSE, ALL_BUT_DET_NAME, TRUE, all_but_quantifier,
		"used to count things: 'all but three containers'");
	Quantifiers__det_new(FALSE, ALL_EXCEPT_DET_NAME, TRUE, all_but_quantifier,
		"- see </i>all but<i>");

}
#line 483 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
;
	
{
#line 574 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
	almost_all_quantifier  = Quantifiers__quant_new(TL_IS_5072, 8, FALSE, "Proportion>=80%%");
	almost_no_quantifier   = Quantifiers__quant_new(TL_IS_5073,  2, FALSE, "Proportion<20%%");
	most_quantifier        = Quantifiers__quant_new(TL_IS_5074,  5, FALSE, "Proportion>50%%");
	under_half_quantifier  = Quantifiers__quant_new(TL_IS_5075, 5, FALSE, "Proportion<=50%%");

	Quantifiers__quants_negate_each_other(almost_all_quantifier, almost_no_quantifier);
	Quantifiers__quants_negate_each_other(most_quantifier, under_half_quantifier);

	Quantifiers__det_new(FALSE, ALMOST_ALL_DET_NAME, FALSE, almost_all_quantifier,
		"used in conditions: true if 80 percent or more possibilities work");
	Quantifiers__det_new(FALSE, ALMOST_NO_DET_NAME, FALSE, almost_no_quantifier,
		"used in conditions: true if fewer than 20 percent of possibilities work");
	Quantifiers__det_new(FALSE, MOST_DET_NAME, FALSE, most_quantifier,
		"used in conditions: true if a simple majority of possibilities work");
	Quantifiers__det_new(FALSE, UNDER_HALF_DET_NAME, FALSE, under_half_quantifier,
		"used in conditions: true if fewer than half of possibilities work");

}
#line 484 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
;
	
{
#line 612 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
	at_least_quantifier    = Quantifiers__quant_new(TL_IS_5076, -1, FALSE, "Card>=%d");
	at_most_quantifier     = Quantifiers__quant_new(TL_IS_5077, -1, FALSE, "Card<=%d");
	exactly_quantifier     = Quantifiers__quant_new(TL_IS_5078, -1, FALSE, "Card=%d");
	less_than_quantifier   = Quantifiers__quant_new(TL_IS_5079,  -1, FALSE, "Card<%d");
	more_than_quantifier   = Quantifiers__quant_new(TL_IS_5080,  -1, FALSE, "Card>%d");
	other_than_quantifier  = Quantifiers__quant_new(TL_IS_5081, -1, FALSE, "Card~=%d");

	at_least_quantifier->can_be_used_in_assertions = TRUE;

	Quantifiers__quants_negate_each_other(at_least_quantifier, less_than_quantifier);
	Quantifiers__quants_negate_each_other(at_most_quantifier, more_than_quantifier);
	Quantifiers__quants_negate_each_other(exactly_quantifier, other_than_quantifier);

	Quantifiers__det_new(FALSE, AT_LEAST_DET_NAME, TRUE, at_least_quantifier,
		"used to count things: 'at least five doors'");
	Quantifiers__det_new(FALSE, AT_MOST_DET_NAME, TRUE, at_most_quantifier,
		"- see </i>at least<i>");
	Quantifiers__det_new(FALSE, EXACTLY_DET_NAME, TRUE, exactly_quantifier,
		"whereas 'if two doors are open' implicitly means 'if at least two "
		"doors are open', 'if exactly two...' makes the count precise");
	Quantifiers__det_new(TRUE, FEWER_THAN_DET_NAME, TRUE, less_than_quantifier,
		"pedantic way to say </i>less than<i> when counting");
	Quantifiers__det_new(TRUE, LESS_THAN_DET_NAME, TRUE, less_than_quantifier,
		"- see </i>more than<i>");
	Quantifiers__det_new(TRUE, MORE_THAN_DET_NAME, TRUE, more_than_quantifier,
		"used to count things: 'more than three rooms'");
	Quantifiers__det_new(TRUE, GREATER_THAN_DET_NAME, TRUE, more_than_quantifier,
		"used to count things: 'greater than three rooms'");
	Quantifiers__det_new(FALSE, OTHER_THAN_DET_NAME, TRUE, other_than_quantifier, NULL);

	Quantifiers__det_new(FALSE, -1, TRUE, at_least_quantifier, NULL);

}
#line 485 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
;
}

#line 647 "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w"
int Quantifiers__quant_requires_at_least_one_true_case(quantifier *quant, int parameter) {
	if (quant == exists_quantifier) return TRUE;
	if (((quant == exactly_quantifier) || (quant == at_least_quantifier)) &&
		(parameter > 0)) return TRUE;
	if ((quant == more_than_quantifier) && (parameter >= 0)) return TRUE;
	if ((quant == other_than_quantifier) && (parameter == 0)) return TRUE;
	return FALSE;
}

#line 78 "services/linguistics-module/Chapter 2/Nouns.w"
void Nouns__write_usage(OUTPUT_STREAM, noun_usage *nu) {
	if (nu->noun_used->noun_subclass == COMMON_NOUN) WRITE(" {common");
	if (nu->noun_used->noun_subclass == PROPER_NOUN) WRITE(" {proper");
	Stock__write_usage(OUT, nu->usage, GENDER_LCW+NUMBER_LCW+CASE_LCW);
	WRITE("}");
}

#line 88 "services/linguistics-module/Chapter 2/Nouns.w"
grammatical_category *nouns_category = NULL;
void Nouns__create_category(void) {
	nouns_category = Stock__new_category(TL_IS_5082);
	METHOD_ADD(nouns_category, LOG_GRAMMATICAL_CATEGORY_MTID, Nouns__log_item);
}

#line 94 "services/linguistics-module/Chapter 2/Nouns.w"
void Nouns__log_item(grammatical_category *cat, general_pointer data) {
	noun *N = RETRIEVE_POINTER_noun(data);
	if (N->noun_subclass == COMMON_NOUN) LOG("common: "); else LOG("proper: ");
	Nouns__log(N);
}

#line 116 "services/linguistics-module/Chapter 2/Nouns.w"
noun *Nouns__new_proper_noun(wording W, int gender, int options,
	unsigned int mc, parse_node *val, NATURAL_LANGUAGE_WORDS_TYPE *lang) {
	general_pointer owner = NULL_GENERAL_POINTER;
	if (val) owner = STORE_POINTER_parse_node(val);
	return Nouns__new_inner(W, owner, PROPER_NOUN, options, mc, lang, gender);
}

#line 123 "services/linguistics-module/Chapter 2/Nouns.w"
noun *Nouns__new_common_noun(wording W, int gender, int options,
	unsigned int mc, general_pointer owner, NATURAL_LANGUAGE_WORDS_TYPE *lang) {
	return Nouns__new_inner(W, owner, COMMON_NOUN, options, mc, lang, gender);
}

#line 131 "services/linguistics-module/Chapter 2/Nouns.w"
noun *Nouns__new_inner(wording W, general_pointer owner, int p, int options,
	unsigned int mc, NATURAL_LANGUAGE_WORDS_TYPE *lang, int gender) {
	noun *N = CREATE(noun);
	N->meaning = owner;
	N->registration_category = mc;
	N->noun_subclass = p;
	N->names = Clusters__new();
	N->in_stock = Stock__new(nouns_category, STORE_POINTER_noun(N));

	if (Wordings__nonempty(W)) Nouns__supply_text(N, W, lang, gender, SINGULAR_NUMBER, options);

	#ifdef NOUN_COMPILATION_LINGUISTICS_CALLBACK
	NOUN_COMPILATION_LINGUISTICS_CALLBACK(N);
	#endif
	return N;
}

#line 151 "services/linguistics-module/Chapter 2/Nouns.w"
int Nouns__subclass(noun *N) {
	if (N == NULL) return 0;
	return N->noun_subclass;
}

#line 156 "services/linguistics-module/Chapter 2/Nouns.w"
int Nouns__is_proper(noun *N) {
	if ((N) && (N->noun_subclass == PROPER_NOUN)) return TRUE;
	return FALSE;
}

#line 161 "services/linguistics-module/Chapter 2/Nouns.w"
int Nouns__is_common(noun *N) {
	if ((N) && (N->noun_subclass == COMMON_NOUN)) return TRUE;
	return FALSE;
}

#line 169 "services/linguistics-module/Chapter 2/Nouns.w"
void Nouns__log(noun *N) {
	Nouns__write(DL, N);
}

#line 173 "services/linguistics-module/Chapter 2/Nouns.w"
void Nouns__write(OUTPUT_STREAM, noun *N) {
	if (N == NULL) { WRITE("<untagged>"); return; }
	wording W = Nouns__nominative_singular(N);
	if (Wordings__nonempty(W)) WRITE("'%W'", W);
}

#line 184 "services/linguistics-module/Chapter 2/Nouns.w"
void Nouns__supply_text(noun *N, wording W, NATURAL_LANGUAGE_WORDS_TYPE *lang,
	int gender, int number, int options) {
	linked_list *L = Clusters__add(N->names, W, lang, gender, number,
		(options & WITH_PLURAL_FORMS_NTOPT)?TRUE:FALSE);
	if (options & ADD_TO_LEXICON_NTOPT) {
		individual_form *in;
		LOOP_OVER_LINKED_LIST(in, individual_form, L)
			
{
#line 202 "services/linguistics-module/Chapter 2/Nouns.w"
	int c = Declensions__no_cases(lang);
	int done[MAX_GRAMMATICAL_CASES];
	for (int i=0; i<c; i++) done[i] = FALSE;
	for (int i=0; i<c; i++) if (done[i] == FALSE) {
		noun_usage *nu = CREATE(noun_usage);
		nu->noun_used = N;
		nu->usage = Stock__new_usage(N->in_stock, lang);
		wording W = Declensions__in_case(&(in->declined), i);
		for (int j=0; j<c; j++)
			if (Wordings__match_cs(W, Declensions__in_case(&(in->declined), j))) {
				done[j] = TRUE;
				Stock__add_form_to_usage(nu->usage, in->declined.lcon_cased[j]);
			}
		Lexicon__register(N->registration_category, W, STORE_POINTER_noun_usage(nu));
	}

}
#line 191 "services/linguistics-module/Chapter 2/Nouns.w"
;
	}
}

#line 222 "services/linguistics-module/Chapter 2/Nouns.w"
wording Nouns__nominative_singular(noun *N) {
	if (N == NULL) return EMPTY_WORDING;
	return Clusters__get_form(N->names, FALSE);
}

#line 227 "services/linguistics-module/Chapter 2/Nouns.w"
int Nouns__nominative_singular_includes(noun *N, vocabulary_entry *wd) {
	if (N == NULL) return FALSE;
	wording W = Nouns__nominative_singular(N);
	LOOP_THROUGH_WORDING(i, W)
		if (wd == Lexer__word(i))
			return TRUE;
	return FALSE;
}

#line 236 "services/linguistics-module/Chapter 2/Nouns.w"
wording Nouns__nominative(noun *N, int plural_flag) {
	return Clusters__get_form(N->names, plural_flag);
}

#line 240 "services/linguistics-module/Chapter 2/Nouns.w"
wording Nouns__nominative_in_language(noun *N, int plural_flag,
	NATURAL_LANGUAGE_WORDS_TYPE *lang) {
	return Clusters__get_form_in_language(N->names, plural_flag, lang);
}

#line 245 "services/linguistics-module/Chapter 2/Nouns.w"
void Nouns__set_nominative_plural_in_language(noun *N, wording W,
	NATURAL_LANGUAGE_WORDS_TYPE *lang) {
	Clusters__set_plural_in_language(N->names, W, lang);
}

#line 253 "services/linguistics-module/Chapter 2/Nouns.w"
general_pointer Nouns__meaning(noun *N) {
	if (N == NULL) return NULL_GENERAL_POINTER;
	return N->meaning;
}

#line 268 "services/linguistics-module/Chapter 2/Nouns.w"
noun_usage *Nouns__disambiguate(parse_node *p, int common_only) {
	noun_usage *first_nt = NULL;
	
{
#line 277 "services/linguistics-module/Chapter 2/Nouns.w"
	int candidates = 0;
	for (parse_node *p2 = p; p2; p2 = p2->next_alternative) {
		noun_usage *nu = Nouns__usage_from_excerpt_meaning(Node__get_meaning(p2));
		if (Nouns__is_eligible_match(nu->noun_used, common_only)) {
			first_nt = nu; candidates++;
		}
	}
	if (candidates <= 1) return first_nt;

}
#line 270 "services/linguistics-module/Chapter 2/Nouns.w"
;
	
{
#line 287 "services/linguistics-module/Chapter 2/Nouns.w"
	#ifdef NOUN_DISAMBIGUATION_LINGUISTICS_CALLBACK
	noun_usage *best_nt = NOUN_DISAMBIGUATION_LINGUISTICS_CALLBACK(p, common_only);
	if (best_nt) return best_nt;
	#endif

}
#line 271 "services/linguistics-module/Chapter 2/Nouns.w"
;
	
	return first_nt;
}

#line 293 "services/linguistics-module/Chapter 2/Nouns.w"
int Nouns__is_eligible_match(noun *nt, int common_only) {
	if ((common_only) && (Nouns__is_common(nt) == FALSE)) return FALSE;
	return TRUE;
}

#line 301 "services/linguistics-module/Chapter 2/Nouns.w"
void Nouns__recognise(parse_node *p) {
	parse_node *q = Lexicon__retrieve(NOUN_MC + EXACT_NOUN_MC, Node__get_text(p));
	if (q) Nouns__set_node_to_be_usage_of_noun(p, Nouns__disambiguate(q, FALSE));
}

#line 306 "services/linguistics-module/Chapter 2/Nouns.w"
void Nouns__set_node_to_be_usage_of_noun(parse_node *p, noun_usage *nu) {
	if (nu->noun_used->noun_subclass == COMMON_NOUN)
		Node__set_type(p, COMMON_NOUN_NT);
	else
		Node__set_type(p, PROPER_NOUN_NT);
	Node__set_noun(p, nu);
}

#line 314 "services/linguistics-module/Chapter 2/Nouns.w"
noun *Nouns__from_excerpt_meaning(excerpt_meaning *em) {
	noun_usage *nu = RETRIEVE_POINTER_noun_usage(Lexicon__get_data(em));
	return nu->noun_used;
}

#line 319 "services/linguistics-module/Chapter 2/Nouns.w"
noun_usage *Nouns__usage_from_excerpt_meaning(excerpt_meaning *em) {
	noun_usage *nu = RETRIEVE_POINTER_noun_usage(Lexicon__get_data(em));
	return nu;
}

#line 333 "services/linguistics-module/Chapter 2/Nouns.w"
parse_node *Nouns__extract_noun_as_rvalue(excerpt_meaning *em) {
	general_pointer m = Lexicon__get_data(em);
	if (VALID_POINTER_noun_usage(m)) {
		noun_usage *nu = RETRIEVE_POINTER_noun_usage(m);
		m = nu->noun_used->meaning;
	}
	parse_node *this_result;
	if (VALID_POINTER_parse_node(m)) {
		parse_node *val = RETRIEVE_POINTER_parse_node(m);
		this_result = Node__new(INVALID_NT);
		Node__copy(this_result, val);
	} else {
		this_result = Node__new(em->meaning_code);
	}
	Node__set_meaning(this_result, em);
	return this_result;
}

#line 30 "services/linguistics-module/Chapter 2/Pronouns.w"
void Pronouns__write_usage(OUTPUT_STREAM, pronoun_usage *pu) {
	WRITE(" {%S", pu->pronoun_used->name);
	Stock__write_usage(OUT, pu->usage, PERSON_LCW + GENDER_LCW + NUMBER_LCW + CASE_LCW);
	WRITE("}");
}

#line 44 "services/linguistics-module/Chapter 2/Pronouns.w"
grammatical_category *pronouns_category = NULL;
pronoun *first_person_pronoun = NULL;
pronoun *second_person_pronoun = NULL;
pronoun *third_person_pronoun = NULL;
pronoun *first_person_possessive_pronoun = NULL;
pronoun *second_person_possessive_pronoun = NULL;
pronoun *third_person_possessive_pronoun = NULL;
pronoun *here_pronoun = NULL;
pronoun *implied_pronoun = NULL;

#line 54 "services/linguistics-module/Chapter 2/Pronouns.w"
void Pronouns__create_category(void) {
	pronouns_category = Stock__new_category(TL_IS_5083);
	METHOD_ADD(pronouns_category, LOG_GRAMMATICAL_CATEGORY_MTID, Pronouns__log_item);
	first_person_pronoun = Pronouns__new(TL_IS_5084);
	second_person_pronoun = Pronouns__new(TL_IS_5085);
	third_person_pronoun = Pronouns__new(TL_IS_5086);
	first_person_possessive_pronoun = Pronouns__new(TL_IS_5087);
	second_person_possessive_pronoun = Pronouns__new(TL_IS_5088);
	third_person_possessive_pronoun = Pronouns__new(TL_IS_5089);
	here_pronoun = Pronouns__new(TL_IS_5090);
	implied_pronoun = Pronouns__new(TL_IS_5091);
}

#line 67 "services/linguistics-module/Chapter 2/Pronouns.w"
pronoun *Pronouns__new(text_stream *name) {
	pronoun *P = CREATE(pronoun);
	P->name = Str__duplicate(name);
	P->in_stock = Stock__new(pronouns_category, STORE_POINTER_pronoun(P));
	return P;
}

#line 74 "services/linguistics-module/Chapter 2/Pronouns.w"
void Pronouns__log_item(grammatical_category *cat, general_pointer data) {
	pronoun *P = RETRIEVE_POINTER_pronoun(data);
	LOG("%S", P->name);
}

#line 89 "services/linguistics-module/Chapter 2/Pronouns.w"
small_word_set *pronouns_sws = NULL, 
	*subject_pronouns_sws = NULL, 
	*object_pronouns_sws = NULL; 

#line 93 "services/linguistics-module/Chapter 2/Pronouns.w"
small_word_set *possessive_pronouns_sws = NULL, 
	*first_person_possessive_pronouns_sws = NULL,
	*second_person_possessive_pronouns_sws = NULL,
	*third_person_possessive_pronouns_sws = NULL;

#line 98 "services/linguistics-module/Chapter 2/Pronouns.w"
small_word_set *here_pronouns_sws = NULL;

#line 100 "services/linguistics-module/Chapter 2/Pronouns.w"
pronoun_usage *implied_pronoun_usage = NULL;

#line 102 "services/linguistics-module/Chapter 2/Pronouns.w"
pronoun_usage *Pronouns__get_implied(void) {
	return implied_pronoun_usage;
}

#line 113 "services/linguistics-module/Chapter 2/Pronouns.w"
void Pronouns__create_small_word_sets(void) {
	pronouns_sws = Stock__new_sws(PRONOUN_SWS_CAPACITY);
	Pronouns__add(pronouns_sws, first_person_pronoun_table_NTM,
		-1, FIRST_PERSON, first_person_pronoun);
	Pronouns__add(pronouns_sws, second_person_pronoun_table_NTM,
		-1, SECOND_PERSON, second_person_pronoun);
	Pronouns__add(pronouns_sws, third_person_pronoun_table_NTM,
		-1, THIRD_PERSON, third_person_pronoun);

	subject_pronouns_sws = Stock__new_sws(PRONOUN_SWS_CAPACITY);
	Pronouns__add(subject_pronouns_sws, first_person_pronoun_table_NTM,
		NOMINATIVE_CASE, FIRST_PERSON, first_person_pronoun);
	Pronouns__add(subject_pronouns_sws, second_person_pronoun_table_NTM,
		NOMINATIVE_CASE, SECOND_PERSON, second_person_pronoun);
	Pronouns__add(subject_pronouns_sws, third_person_pronoun_table_NTM,
		NOMINATIVE_CASE, THIRD_PERSON, third_person_pronoun);

	object_pronouns_sws = Stock__new_sws(PRONOUN_SWS_CAPACITY);
	Pronouns__add(object_pronouns_sws, first_person_pronoun_table_NTM,
		ACCUSATIVE_CASE, FIRST_PERSON, first_person_pronoun);
	Pronouns__add(object_pronouns_sws, second_person_pronoun_table_NTM,
		ACCUSATIVE_CASE,  SECOND_PERSON, second_person_pronoun);
	Pronouns__add(object_pronouns_sws, third_person_pronoun_table_NTM,
		ACCUSATIVE_CASE, THIRD_PERSON, third_person_pronoun);

	possessive_pronouns_sws = Stock__new_sws(PRONOUN_SWS_CAPACITY);
	Pronouns__add(possessive_pronouns_sws, first_person_possessive_pronoun_table_NTM,
		-1, FIRST_PERSON, first_person_possessive_pronoun);
	Pronouns__add(possessive_pronouns_sws, second_person_possessive_pronoun_table_NTM,
		-1, SECOND_PERSON, second_person_possessive_pronoun);
	Pronouns__add(possessive_pronouns_sws, third_person_possessive_pronoun_table_NTM,
		-1, THIRD_PERSON, third_person_possessive_pronoun);

	first_person_possessive_pronouns_sws = Stock__new_sws(PRONOUN_SWS_CAPACITY);
	Pronouns__add(first_person_possessive_pronouns_sws, first_person_possessive_pronoun_table_NTM,
		-1, FIRST_PERSON, first_person_possessive_pronoun);

	second_person_possessive_pronouns_sws = Stock__new_sws(PRONOUN_SWS_CAPACITY);
	Pronouns__add(second_person_possessive_pronouns_sws, second_person_possessive_pronoun_table_NTM,
		-1, SECOND_PERSON, second_person_possessive_pronoun);

	third_person_possessive_pronouns_sws = Stock__new_sws(PRONOUN_SWS_CAPACITY);
	Pronouns__add(third_person_possessive_pronouns_sws, third_person_possessive_pronoun_table_NTM,
		-1, THIRD_PERSON, third_person_possessive_pronoun);

	here_pronouns_sws = Stock__new_sws(PRONOUN_SWS_CAPACITY);
	Pronouns__add(here_pronouns_sws, here_pronoun_table_NTM,
		-1, THIRD_PERSON, here_pronoun);

	implied_pronoun_usage = CREATE(pronoun_usage);
	implied_pronoun_usage->pronoun_used = implied_pronoun;
	implied_pronoun_usage->usage = Stock__new_usage(implied_pronoun->in_stock, NULL);
}

#line 171 "services/linguistics-module/Chapter 2/Pronouns.w"
small_word_set *Pronouns__add(small_word_set *sws, nonterminal *nt, int filter_case,
	int person, pronoun *p) {
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		int c = 0;
		for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
			if ((filter_case < 0) || (filter_case == c)) {
				int t = 0;
				for (ptoken *pt = pr->first_pt; pt; pt = pt->next_pt) {
					for (ptoken *alt = pt; alt; alt = alt->alternative_ptoken) {
						if (alt->ptoken_category != FIXED_WORD_PTC)
							PreformUtilities__production_error(nt, pr,
								"pronoun sets must contain single fixed words");
						else {
							pronoun_usage *pu =
								(pronoun_usage *) Stock__find_in_sws(sws, alt->ve_pt);
							if (pu == NULL) {
								pu = CREATE(pronoun_usage);
								pu->pronoun_used = p;
								pu->usage = Stock__new_usage(p->in_stock, NULL);
								Stock__add_to_sws(sws, alt->ve_pt, pu);
							}
							lcon_ti lcon = Stock__to_lcon(p->in_stock);
							lcon = Lcon__set_number(lcon, t%2);
							lcon = Lcon__set_gender(lcon, 1 + t/2);
							lcon = Lcon__set_case(lcon, c);
							lcon = Lcon__set_person(lcon, person);
							Stock__add_form_to_usage(pu->usage, lcon);
						}
					}
					t++;
				}
			}
			c++;
		}
		if (c != Declensions__no_cases(pl->definition_language))
			PreformUtilities__production_error(nt, NULL,
				"wrong number of cases in pronoun set");
	}
	return sws;
}

#line 212 "services/linguistics-module/Chapter 2/Pronouns.w"
int agent_pronoun_NTMR(wording W, int *X, void **XP) {

#line 217 "services/linguistics-module/Chapter 2/Pronouns.w"
	if (pronouns_sws == NULL) Pronouns__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	pronoun_usage *pu = Stock__find_in_sws(pronouns_sws, ve);
	if (pu) { *X = 0;*XP = pu;; return TRUE; }
	return FALSE;;
}

#line 224 "services/linguistics-module/Chapter 2/Pronouns.w"
int subject_pronoun_NTMR(wording W, int *X, void **XP) {

#line 225 "services/linguistics-module/Chapter 2/Pronouns.w"
	if (pronouns_sws == NULL) Pronouns__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	pronoun_usage *pu = Stock__find_in_sws(subject_pronouns_sws, ve);
	if (pu) { *X = 0;*XP = pu;; return TRUE; }
	return FALSE;;
}

#line 232 "services/linguistics-module/Chapter 2/Pronouns.w"
int object_pronoun_NTMR(wording W, int *X, void **XP) {

#line 233 "services/linguistics-module/Chapter 2/Pronouns.w"
	if (pronouns_sws == NULL) Pronouns__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	pronoun_usage *pu = Stock__find_in_sws(object_pronouns_sws, ve);
	if (pu) { *X = 0;*XP = pu;; return TRUE; }
	return FALSE;;
}

#line 240 "services/linguistics-module/Chapter 2/Pronouns.w"
int possessive_pronoun_NTMR(wording W, int *X, void **XP) {

#line 241 "services/linguistics-module/Chapter 2/Pronouns.w"
	if (pronouns_sws == NULL) Pronouns__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	pronoun_usage *pu = Stock__find_in_sws(possessive_pronouns_sws, ve);
	if (pu) { *X = 0;*XP = pu;; return TRUE; }
	return FALSE;;
}

#line 248 "services/linguistics-module/Chapter 2/Pronouns.w"
int possessive_first_person_NTMR(wording W, int *X, void **XP) {

#line 249 "services/linguistics-module/Chapter 2/Pronouns.w"
	if (pronouns_sws == NULL) Pronouns__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	pronoun_usage *pu = Stock__find_in_sws(first_person_possessive_pronouns_sws, ve);
	if (pu) { *X = 0;*XP = pu;; return TRUE; }
	return FALSE;;
}

#line 256 "services/linguistics-module/Chapter 2/Pronouns.w"
int possessive_second_person_NTMR(wording W, int *X, void **XP) {

#line 257 "services/linguistics-module/Chapter 2/Pronouns.w"
	if (pronouns_sws == NULL) Pronouns__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	pronoun_usage *pu = Stock__find_in_sws(second_person_possessive_pronouns_sws, ve);
	if (pu) { *X = 0;*XP = pu;; return TRUE; }
	return FALSE;;
}

#line 264 "services/linguistics-module/Chapter 2/Pronouns.w"
int possessive_third_person_NTMR(wording W, int *X, void **XP) {

#line 265 "services/linguistics-module/Chapter 2/Pronouns.w"
	if (pronouns_sws == NULL) Pronouns__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	pronoun_usage *pu = Stock__find_in_sws(third_person_possessive_pronouns_sws, ve);
	if (pu) { *X = 0;*XP = pu;; return TRUE; }
	return FALSE;;
}

#line 272 "services/linguistics-module/Chapter 2/Pronouns.w"
int here_pronoun_NTMR(wording W, int *X, void **XP) {

#line 273 "services/linguistics-module/Chapter 2/Pronouns.w"
	if (pronouns_sws == NULL) Pronouns__create_small_word_sets();
	vocabulary_entry *ve = Lexer__word(Wordings__first_wn(W));
	pronoun_usage *pu = Stock__find_in_sws(here_pronouns_sws, ve);
	if (pu) { *X = 0;*XP = pu;; return TRUE; }
	return FALSE;;
}

#line 280 "services/linguistics-module/Chapter 2/Pronouns.w"
int first_person_pronoun_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 294 "services/linguistics-module/Chapter 2/Pronouns.w"
int second_person_pronoun_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 298 "services/linguistics-module/Chapter 2/Pronouns.w"
int third_person_pronoun_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 302 "services/linguistics-module/Chapter 2/Pronouns.w"
int first_person_possessive_pronoun_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 306 "services/linguistics-module/Chapter 2/Pronouns.w"
int second_person_possessive_pronoun_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 310 "services/linguistics-module/Chapter 2/Pronouns.w"
int third_person_possessive_pronoun_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 314 "services/linguistics-module/Chapter 2/Pronouns.w"
int here_pronoun_table_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 322 "services/linguistics-module/Chapter 2/Pronouns.w"
void Pronouns__test(OUTPUT_STREAM) {
	WRITE("pronouns_sws:\n");
	Pronouns__write_sws(OUT, pronouns_sws);
	WRITE("subject_pronouns_sws:\n");
	Pronouns__write_sws(OUT, subject_pronouns_sws);
	WRITE("object_pronouns_sws:\n");
	Pronouns__write_sws(OUT, object_pronouns_sws);
	WRITE("possessive_pronouns_sws:\n");
	Pronouns__write_sws(OUT, possessive_pronouns_sws);
	WRITE("first_person_possessive_pronouns_sws:\n");
	Pronouns__write_sws(OUT, first_person_possessive_pronouns_sws);
	WRITE("second_person_possessive_pronouns_sws:\n");
	Pronouns__write_sws(OUT, second_person_possessive_pronouns_sws);
	WRITE("third_person_possessive_pronouns_sws:\n");
	Pronouns__write_sws(OUT, third_person_possessive_pronouns_sws);
}

#line 339 "services/linguistics-module/Chapter 2/Pronouns.w"
void Pronouns__write_sws(OUTPUT_STREAM, small_word_set *sws) {
	for (int i=0; i<sws->used; i++) {
		WRITE("(%d) %V:", i, sws->word_ve[i]);
		pronoun_usage *pu = (pronoun_usage *) sws->results[i];
		Pronouns__write_usage(OUT, pu);
		WRITE("\n");
	}
}

#line 30 "services/linguistics-module/Chapter 3/Verbs.w"
grammatical_category *verbs_category = NULL;
void Verbs__create_category(void) {
	verbs_category = Stock__new_category(TL_IS_5092);
	METHOD_ADD(verbs_category, LOG_GRAMMATICAL_CATEGORY_MTID, Verbs__log_item);
}

#line 36 "services/linguistics-module/Chapter 3/Verbs.w"
void Verbs__log_item(grammatical_category *cat, general_pointer data) {
	verb *V = RETRIEVE_POINTER_verb(data);
	Verbs__log_verb(DL, V);
}

#line 41 "services/linguistics-module/Chapter 3/Verbs.w"
verb *Verbs__from_lcon(lcon_ti lcon) {
	linguistic_stock_item *item = Stock__from_lcon(lcon);
	if (item == NULL) return NULL;
	return RETRIEVE_POINTER_verb(item->data);
}

#line 47 "services/linguistics-module/Chapter 3/Verbs.w"
lcon_ti Verbs__to_lcon(verb *v) {
	return Stock__to_lcon(v->in_stock);
}

#line 59 "services/linguistics-module/Chapter 3/Verbs.w"
verb *copular_verb = NULL;

#line 61 "services/linguistics-module/Chapter 3/Verbs.w"
verb *Verbs__new_verb(verb_conjugation *vc, int cop) {
	verb *V = CREATE(verb);
	V->conjugation = vc;
	V->first_form = NULL;
	V->base_form = NULL;
	#ifdef VERB_COMPILATION_LINGUISTICS_CALLBACK
	VERB_COMPILATION_LINGUISTICS_CALLBACK(V);
	#endif

	
{
#line 79 "services/linguistics-module/Chapter 3/Verbs.w"
	Verbs__add_form(V, NULL, NULL, VerbMeanings__meaninglessness(), SVO_FS_BIT);

}
#line 70 "services/linguistics-module/Chapter 3/Verbs.w"
;
	
{
#line 85 "services/linguistics-module/Chapter 3/Verbs.w"
	if ((cop) && (copular_verb == NULL) && (vc) &&
		(WordAssemblages__nonempty(vc->infinitive))) copular_verb = V;

}
#line 71 "services/linguistics-module/Chapter 3/Verbs.w"
;

	V->in_stock = Stock__new(verbs_category, STORE_POINTER_verb(V));
	LOGIF(VERB_FORMS, "New verb: $w\n", V);
	return V;
}

#line 91 "services/linguistics-module/Chapter 3/Verbs.w"
void Verbs__log_verb(OUTPUT_STREAM, void *vvi) {
	verb *V = (verb *) vvi;
	if (V == NULL) { WRITE("<no-V>"); }
	else {
		if (V->conjugation) WRITE("%A", &(V->conjugation->infinitive));
		else WRITE("(unconjugated)");
		WRITE("(%d)", V->allocation_id);
	}
}

#line 107 "services/linguistics-module/Chapter 3/Verbs.w"
verb *Verbs__new_operator_verb(verb_meaning vm) {
	verb *V = Verbs__new_verb(NULL, FALSE);
	Verbs__add_form(V, NULL, NULL, vm, SVO_FS_BIT);
	return V;
}

#line 170 "services/linguistics-module/Chapter 3/Verbs.w"
grammatical_category *verb_forms_category = NULL;
void Verbs__create_forms_category(void) {
	verb_forms_category = Stock__new_category(TL_IS_5093);
	METHOD_ADD(verb_forms_category, LOG_GRAMMATICAL_CATEGORY_MTID, Verbs__log_form_item);
}

#line 176 "services/linguistics-module/Chapter 3/Verbs.w"
void Verbs__log_form_item(grammatical_category *cat, general_pointer data) {
	verb_form *vf = RETRIEVE_POINTER_verb_form(data);
	Verbs__log_form(vf);
}
void Verbs__log_form(verb_form *vf) {
	LOG("$w + $p + $p",
		vf->underlying_verb, vf->preposition, vf->second_clause_preposition);
	if (vf->form_structures & SVO_FS_BIT) LOG(" SVO");
	if (vf->form_structures & VO_FS_BIT) LOG(" VO");
	if (vf->form_structures & SVOO_FS_BIT) LOG(" SVOO");
	if (vf->form_structures & VOO_FS_BIT) LOG(" VOO");
}

#line 215 "services/linguistics-module/Chapter 3/Verbs.w"
verb_form *Verbs__base_form(verb *V) {
	if (V) return V->base_form;
	return NULL;
}

#line 220 "services/linguistics-module/Chapter 3/Verbs.w"
verb_form *Verbs__find_form(verb *V, preposition *prep, preposition *second_prep) {
	if (V)
		for (verb_form *vf = V->first_form; vf; vf = vf->next_form)
			if ((vf->preposition == prep) && (vf->second_clause_preposition == second_prep))
				return vf;
	return NULL;
}

#line 231 "services/linguistics-module/Chapter 3/Verbs.w"
void Verbs__add_form(verb *V, preposition *prep,
	preposition *second_prep, verb_meaning vm, int form_structs) {
	if (VerbMeanings__is_meaningless(&vm) == FALSE)
		LOGIF(VERB_FORMS, "  Adding form: $w + $p + $p = $y\n",
			V, prep, second_prep, &vm);

	VerbMeanings__set_where_assigned(&vm, current_sentence);

	if (V == NULL) internal_error("added form to null verb");

	verb_form *vf = NULL;
	
{
#line 251 "services/linguistics-module/Chapter 3/Verbs.w"
	vf = Verbs__find_form(V, prep, second_prep);
	if (vf == NULL) {
		vf = CREATE(verb_form);
		vf->underlying_verb = V;
		vf->preposition = prep;
		vf->second_clause_preposition = second_prep;
		vf->form_structures = form_structs;
		vf->list_of_senses = NULL;
		vf->next_form = NULL;
		vf->first_unspecial_meaning = NULL;
		#ifdef VERB_FORM_COMPILATION_LINGUISTICS_CALLBACK
		VERB_FORM_COMPILATION_LINGUISTICS_CALLBACK(vf);
		#endif
		
{
#line 273 "services/linguistics-module/Chapter 3/Verbs.w"
	verb_conjugation *vc = V->conjugation;
	if (vc) {
		int p = VerbUsages__adaptive_person(vc->defined_in);
		int n = VerbUsages__adaptive_number(vc->defined_in);
		word_assemblage we_form = (vc->tabulations[ACTIVE_VOICE].vc_text[IS_TENSE][POSITIVE_SENSE][p][n]);
		word_assemblage we_dont_form = (vc->tabulations[ACTIVE_VOICE].vc_text[IS_TENSE][NEGATIVE_SENSE][p][n]);
		vf->infinitive_reference_text = vc->infinitive;
		vf->pos_reference_text = we_form;
		vf->neg_reference_text = we_dont_form;
		if (prep) {
			vf->infinitive_reference_text =
				WordAssemblages__join(vf->infinitive_reference_text, prep->prep_text);
			vf->pos_reference_text =
				WordAssemblages__join(vf->pos_reference_text, prep->prep_text);
			vf->neg_reference_text =
				WordAssemblages__join(vf->neg_reference_text, prep->prep_text);
		}
		if (second_prep) {
			word_assemblage plus =
				WordAssemblages__lit_1(PLUS_V);
			vf->infinitive_reference_text =
				WordAssemblages__join(vf->infinitive_reference_text, plus);
			vf->pos_reference_text =
				WordAssemblages__join(vf->pos_reference_text, plus);
			vf->neg_reference_text =
				WordAssemblages__join(vf->neg_reference_text, plus);
			vf->infinitive_reference_text =
				WordAssemblages__join(vf->infinitive_reference_text, second_prep->prep_text);
			vf->pos_reference_text =
				WordAssemblages__join(vf->pos_reference_text, second_prep->prep_text);
			vf->neg_reference_text =
				WordAssemblages__join(vf->neg_reference_text, second_prep->prep_text);
		}
	} else {
		vf->infinitive_reference_text = WordAssemblages__new_assemblage();
		vf->pos_reference_text = WordAssemblages__new_assemblage();
		vf->neg_reference_text = WordAssemblages__new_assemblage();
	}

}
#line 264 "services/linguistics-module/Chapter 3/Verbs.w"
;
		
{
#line 315 "services/linguistics-module/Chapter 3/Verbs.w"
	verb_form *prev = NULL, *evf = V->first_form;
	for (; evf; prev = evf, evf = evf->next_form) {
		if (Prepositions__length(prep) > Prepositions__length(evf->preposition)) break;
	}
	if (prev == NULL) {
		vf->next_form = V->first_form;
		V->first_form = vf;
	} else {
		vf->next_form = prev->next_form;
		prev->next_form = vf;
	}
	if ((prep == NULL) && (second_prep == NULL)) V->base_form = vf;

}
#line 265 "services/linguistics-module/Chapter 3/Verbs.w"
;
		vf->in_stock = Stock__new(verb_forms_category, STORE_POINTER_verb_form(vf));
	}

}
#line 242 "services/linguistics-module/Chapter 3/Verbs.w"
;

	vf->form_structures = ((vf->form_structures) | form_structs);

	if ((VerbMeanings__is_meaningless(&vm) == FALSE) || (vf->list_of_senses == NULL))
		
{
#line 333 "services/linguistics-module/Chapter 3/Verbs.w"
	verb_sense *vs = vf->list_of_senses, *prev = NULL;
	while (vs) {
		if (VerbMeanings__is_meaningless(&(vs->vm))) { vs->vm = vm; break; }
		prev = vs; vs = vs->next_sense;
	}
	if (vs == NULL) {
		vs = CREATE(verb_sense);
		vs->vm = vm;
		vs->next_sense = NULL;
		if (prev == NULL) vf->list_of_senses = vs;
		else prev->next_sense = vs;
	}
	if (VerbMeanings__get_special_meaning(&(vs->vm)) == NULL) {
		vf->first_unspecial_meaning = &(vs->vm);
	} else {
		if (vf->first_unspecial_meaning == &(vs->vm))
			vf->first_unspecial_meaning = NULL;
	}

}
#line 247 "services/linguistics-module/Chapter 3/Verbs.w"
;
}

#line 363 "services/linguistics-module/Chapter 3/Verbs.w"
verb_meaning *Verbs__first_unspecial_meaning_of_verb_form(verb_form *vf) {
	if (vf)  {
		#ifdef CACHE_FIRST_UNSPECIAL_MEANING
		return vf->first_unspecial_meaning;
		#endif
		#ifndef CACHE_FIRST_UNSPECIAL_MEANING
		for (verb_sense *vs = vf->list_of_senses; vs; vs = vs->next_sense)
			if (VerbMeanings__get_special_meaning(&(vs->vm)) == NULL)
				return &(vs->vm);
		#endif
	}
	return NULL;
}

#line 380 "services/linguistics-module/Chapter 3/Verbs.w"
int Verbs__has_special_meanings(verb_form *vf) {
	if (vf)
		for (verb_sense *vs = vf->list_of_senses; vs; vs = vs->next_sense)
			if (VerbMeanings__get_special_meaning(&(vs->vm)))
				return TRUE;
	return FALSE;
}

#line 23 "services/linguistics-module/Chapter 3/Verb Meanings.w"
VERB_MEANING_LINGUISTICS_TYPE *VerbMeanings__reverse_VMT(VERB_MEANING_LINGUISTICS_TYPE *recto) {
	#ifdef VERB_MEANING_REVERSAL_LINGUISTICS_CALLBACK
	return VERB_MEANING_REVERSAL_LINGUISTICS_CALLBACK(recto);
	#endif
	#ifndef VERB_MEANING_REVERSAL_LINGUISTICS_CALLBACK
	return recto;
	#endif
}

#line 48 "services/linguistics-module/Chapter 3/Verb Meanings.w"
verb_meaning VerbMeanings__meaninglessness(void) {
	verb_meaning vm;
	vm.regular_meaning = NULL;
	vm.special_meaning = NULL;
	vm.take_meaning_reversed = FALSE;
	vm.take_meaning_from = NULL;
	vm.where_assigned = current_sentence;
	return vm;
}

#line 58 "services/linguistics-module/Chapter 3/Verb Meanings.w"
int VerbMeanings__is_meaningless(verb_meaning *vm) {
	vm = VerbMeanings__follow_indirection(vm);
	if (vm == NULL) return TRUE;
	if ((vm->regular_meaning == NULL) && (vm->special_meaning == NULL)) return TRUE;
	return FALSE;
}

#line 69 "services/linguistics-module/Chapter 3/Verb Meanings.w"
verb_meaning VerbMeanings__regular(VERB_MEANING_LINGUISTICS_TYPE *rel) {
	verb_meaning vm = VerbMeanings__meaninglessness();
	vm.regular_meaning = rel;
	return vm;
}

#line 75 "services/linguistics-module/Chapter 3/Verb Meanings.w"
verb_meaning VerbMeanings__special(special_meaning_holder *sm) {
	verb_meaning vm = VerbMeanings__meaninglessness();
	vm.special_meaning = sm;
	return vm;
}

#line 96 "services/linguistics-module/Chapter 3/Verb Meanings.w"
verb_meaning VerbMeanings__indirected(verb *from, int reversed) {
	verb_meaning vm = VerbMeanings__meaninglessness();
	vm.take_meaning_reversed = reversed;
	vm.take_meaning_from = from;
	return vm;
}

#line 106 "services/linguistics-module/Chapter 3/Verb Meanings.w"
verb_meaning *VerbMeanings__follow_indirection(verb_meaning *vm) {
	if ((vm) && (vm->take_meaning_from))
		return Verbs__first_unspecial_meaning_of_verb_form(
			Verbs__base_form(
				vm->take_meaning_from));
	return vm;
}

#line 118 "services/linguistics-module/Chapter 3/Verb Meanings.w"
parse_node *VerbMeanings__get_where_assigned(verb_meaning *vm) {
	if (vm) return vm->where_assigned;
	return NULL;
}

#line 123 "services/linguistics-module/Chapter 3/Verb Meanings.w"
void VerbMeanings__set_where_assigned(verb_meaning *vm, parse_node *pn) {
	if (vm) vm->where_assigned = pn;
	else internal_error("assigned location to null meaning");
}

#line 133 "services/linguistics-module/Chapter 3/Verb Meanings.w"
VERB_MEANING_LINGUISTICS_TYPE *VerbMeanings__get_regular_meaning(verb_meaning *vm) {
	if (vm == NULL) return NULL;
	int rev = vm->take_meaning_reversed;
	vm = VerbMeanings__follow_indirection(vm);
	if (vm == NULL) return NULL;
	VERB_MEANING_LINGUISTICS_TYPE *rel = vm->regular_meaning;
	if ((rev) && (rel)) return VerbMeanings__reverse_VMT(rel);
	return rel;
}

#line 143 "services/linguistics-module/Chapter 3/Verb Meanings.w"
VERB_MEANING_LINGUISTICS_TYPE *VerbMeanings__get_regular_meaning_of_form(verb_form *vf) {
	return VerbMeanings__get_regular_meaning(
		Verbs__first_unspecial_meaning_of_verb_form(vf));
}

#line 155 "services/linguistics-module/Chapter 3/Verb Meanings.w"
special_meaning_holder *VerbMeanings__get_special_meaning(verb_meaning *vm) {
	vm = VerbMeanings__follow_indirection(vm);
	if (vm == NULL) return NULL;
	return vm->special_meaning;
}

#line 161 "services/linguistics-module/Chapter 3/Verb Meanings.w"
int VerbMeanings__get_reversal_status_of_smf(verb_meaning *vm) {
	if (vm == NULL) return FALSE;
	return vm->take_meaning_reversed;
}

#line 169 "services/linguistics-module/Chapter 3/Verb Meanings.w"
void VerbMeanings__log(OUTPUT_STREAM, void *vvm) {
	verb_meaning *vm = (verb_meaning *) vvm;
	if (vm == NULL) { WRITE("<none>"); return; }
	if (vm->take_meaning_reversed) WRITE("reversed-");
	if (vm->take_meaning_from) WRITE("<$w>=", vm->take_meaning_from);
	VERB_MEANING_LINGUISTICS_TYPE *m = VerbMeanings__get_regular_meaning(vm);
	if (m) {
		#ifdef CORE_MODULE
		WRITE("(%S)", m->debugging_log_name);
		#else
		WRITE("(regular)");
		#endif
	} else if (vm->special_meaning) WRITE("(special)");
	else WRITE("(meaningless)");
}

#line 35 "services/linguistics-module/Chapter 3/Special Meanings.w"
int SpecialMeanings__generic_smf(int task, parse_node *V, wording *NPs) {
	switch (task) {
		case ACCEPT_SMFT: {
			parse_node *A = V;
			for (int i=0; i<3; i++) {
				wording W = (NPs)?(NPs[i]):EMPTY_WORDING;
				if (Wordings__nonempty(W)) {
					Preform__parse_nt_against_word_range(np_unparsed_NTM, W, NULL, NULL);
					parse_node *p = most_recent_result_p;
					A->next = p; A = p;
				}
			}
			return TRUE;
		}
	}
	return FALSE;
}

#line 65 "services/linguistics-module/Chapter 3/Special Meanings.w"
special_meaning_holder *SpecialMeanings__declare(special_meaning_fn func,
	text_stream *name, int p) {
	special_meaning_holder *smh = CREATE(special_meaning_holder);
	if (func == NULL) func = SpecialMeanings__generic_smf;
	smh->sm_func = func;
	smh->sm_name = Str__duplicate(name);
	smh->metadata_N = p;
	return smh;
}

#line 78 "services/linguistics-module/Chapter 3/Special Meanings.w"
special_meaning_holder *SpecialMeanings__find_from_wording(wording W) {
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%W", W);
	special_meaning_holder *smh;
	LOOP_OVER(smh, special_meaning_holder)
		if (Str__eq_insensitive(smh->sm_name, name))
			break;
	DISCARD_TEXT(name)
	return smh;
}

#line 92 "services/linguistics-module/Chapter 3/Special Meanings.w"
int SpecialMeanings__get_metadata_N(special_meaning_holder *smh) {
	if (smh == NULL) return 0;
	return smh->metadata_N;
}

#line 97 "services/linguistics-module/Chapter 3/Special Meanings.w"
text_stream *SpecialMeanings__get_name(special_meaning_holder *smh) {
	if (smh == NULL) return NULL;
	return smh->sm_name;
}

#line 102 "services/linguistics-module/Chapter 3/Special Meanings.w"
int SpecialMeanings__is(special_meaning_holder *smh, special_meaning_fn func) {
	if (smh == NULL) return FALSE;
	if (smh->sm_func == func) return TRUE;
	return FALSE;
}

#line 111 "services/linguistics-module/Chapter 3/Special Meanings.w"
int SpecialMeanings__call(special_meaning_holder *smh, int task, parse_node *V,
	wording *NPs) {
	if ((smh == NULL) || (smh->sm_func == NULL)) return FALSE;
	return (*(smh->sm_func))(task, V, NPs);
}

#line 30 "services/linguistics-module/Chapter 3/Verb Usages.w"
void VerbUsages__write_usage(OUTPUT_STREAM, verb_usage *vu) {
	if (vu == NULL) { WRITE("(null verb usage)"); return; }
	WRITE(" {verb");
	verb *V = VerbUsages__get_verb(vu);
	if (V) WRITE(" '%A'", &(V->conjugation->infinitive));
	Stock__write_usage(OUT, vu->usage, SENSE_LCW+VOICE_LCW+TENSE_LCW+PERSON_LCW+NUMBER_LCW);
	WRITE("}");
}

#line 39 "services/linguistics-module/Chapter 3/Verb Usages.w"
void VerbUsages__log_all(void) {
	verb_usage *vu;
	preposition *prep;
	LOG("The current S-grammar has the following verb and preposition usages:\n");
	LOOP_OVER(vu, verb_usage) {
		VerbUsages__write_usage(DL, vu);
		LOG("\n");
	}
	LOOP_OVER(prep, preposition) {
		LOG("$p\n", prep);
	}
}

#line 57 "services/linguistics-module/Chapter 3/Verb Usages.w"
verb_usage *vu_search_list = NULL; 

#line 89 "services/linguistics-module/Chapter 3/Verb Usages.w"
verb_usage_tier *first_search_tier = NULL; 

#line 95 "services/linguistics-module/Chapter 3/Verb Usages.w"
verb_conjugation *current_main_verb = NULL;

#line 97 "services/linguistics-module/Chapter 3/Verb Usages.w"
verb_usage *VerbUsages__new(word_assemblage wa, int unexpected_upper_casing_used,
	grammatical_usage *usage, parse_node *where) {
	if (WordAssemblages__nonempty(wa) == FALSE) return NULL;
	LOGIF(VERB_USAGES, "new usage: '%A'\n", &wa);
	VerbUsages__mark_as_verb(WordAssemblages__first_word(&wa));
	verb_usage *vu = CREATE(verb_usage);
	vu->vu_text = wa;
	vu->vu_lex_entry = current_main_verb;
	vu->where_vu_created = where;
	vu->usage = usage;
	vu->vu_allow_unexpected_upper_case = unexpected_upper_casing_used;
	vu->next_within_tier = NULL;
	vu->next_in_search_list = NULL;
	
{
#line 118 "services/linguistics-module/Chapter 3/Verb Usages.w"
	if (vu_search_list == NULL) vu_search_list = vu;
	else {
		for (verb_usage *evu = vu_search_list, *prev = NULL; evu;
			prev = evu, evu = evu->next_in_search_list) {
			if (WordAssemblages__longer(&wa, &(evu->vu_text)) > 0) {
				vu->next_in_search_list = evu;
				if (prev == NULL) vu_search_list = vu;
				else prev->next_in_search_list = vu;
				break;
			}
			if (evu->next_in_search_list == NULL) {
				evu->next_in_search_list = vu;
				break;
			}
		}
	}

}
#line 110 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
	return vu;
}

#line 146 "services/linguistics-module/Chapter 3/Verb Usages.w"
verb_usage *regular_to_be = NULL; 
verb_usage *negated_to_be = NULL; 

#line 149 "services/linguistics-module/Chapter 3/Verb Usages.w"
void VerbUsages__register_all_usages_of_verb(verb *vi,
	int unexpected_upper_casing_used, int priority, parse_node *where) {
	verb_conjugation *vc = vi->conjugation;
	if (vc == NULL) return;
	current_main_verb = vc;

	VerbUsages__register_voices_of_verb(vc, ACTIVE_VOICE, vi,
		unexpected_upper_casing_used, priority, where);

	if (vi != copular_verb) {
		VerbUsages__register_voices_of_verb(vc, PASSIVE_VOICE, vi,
			unexpected_upper_casing_used, priority, where);
		
{
#line 177 "services/linguistics-module/Chapter 3/Verb Usages.w"
	if (WordAssemblages__nonempty(vc->present_participle)) {
		preposition *prep =
			Prepositions__make(vc->present_participle, unexpected_upper_casing_used,
			where);
		Verbs__add_form(copular_verb, prep, NULL,
			VerbMeanings__indirected(vi, FALSE), SVO_FS_BIT);
	}

}
#line 161 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
	}
}

#line 192 "services/linguistics-module/Chapter 3/Verb Usages.w"
void VerbUsages__register_voices_of_verb(verb_conjugation *vc, int voice,
	verb *vi, int unexpected_upper_casing_used, int priority, parse_node *where) {
	verb_tabulation *vt = &(vc->tabulations[voice]);
	if (WordAssemblages__nonempty(vt->to_be_auxiliary)) {
		preposition *prep =
			Prepositions__make(vt->to_be_auxiliary, unexpected_upper_casing_used,
			where);
		Verbs__add_form(copular_verb, prep, NULL,
			VerbMeanings__indirected(vi, (voice == PASSIVE_VOICE)?TRUE:FALSE),
			SVO_FS_BIT);
		return;
	}
	
{
#line 230 "services/linguistics-module/Chapter 3/Verb Usages.w"
	int to_do = 0,
		lcons_to_do[MAX_POSSIBLE_VERB_USAGES],
		priorities_to_do[MAX_POSSIBLE_VERB_USAGES],
		copular_marker[MAX_POSSIBLE_VERB_USAGES],
		done[MAX_POSSIBLE_VERB_USAGES];
	word_assemblage wa_to_do[MAX_POSSIBLE_VERB_USAGES];
	for (int tense = WILLBE_TENSE; tense < NO_KNOWN_TENSES; tense++)
		for (int sense = 1; sense >= 0; sense--)
			
{
#line 255 "services/linguistics-module/Chapter 3/Verb Usages.w"
	for (int number = 0; number < NO_KNOWN_NUMBERS; number++)
		for (int person = 0; person < NO_KNOWN_PERSONS; person++) {
			int p = priority;
			#ifdef ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK
			if (ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = 0;
			#else
			if (VerbUsages__allow_in_assertions(vc, tense, sense, person) == FALSE) p = 0;
			#endif
			if (p == 0) {
				#ifdef ALLOW_VERB_LINGUISTICS_CALLBACK
				if (ALLOW_VERB_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = -1;
				#else
				if (VerbUsages__allow_generally(vc, tense, sense, person) == FALSE) p = -1;
				#endif
			}
			if (p >= 0) 
{
#line 274 "services/linguistics-module/Chapter 3/Verb Usages.w"
	lcon_ti l = Verbs__to_lcon(vi);
	l = Lcon__set_voice(l, voice);
	l = Lcon__set_tense(l, tense);
	l = Lcon__set_sense(l, sense);
	l = Lcon__set_person(l, person);
	l = Lcon__set_number(l, number);
	lcons_to_do[to_do] = l;
	priorities_to_do[to_do] = p;
	done[to_do] = FALSE;
	wa_to_do[to_do] = vt->vc_text[tense][sense][person][number];
	copular_marker[to_do] = 0;
	if (vi == copular_verb) {
		if ((tense == IS_TENSE) && (person == THIRD_PERSON) && (number == SINGULAR_NUMBER)) {
			if (sense == 1) copular_marker[to_do] = -1;
			else copular_marker[to_do] = 1;
		}
	}
	to_do++;

}
#line 270 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
		}

}
#line 238 "services/linguistics-module/Chapter 3/Verb Usages.w"
;

	int t1 = HASBEEN_TENSE, t2 = HADBEEN_TENSE;
	
{
#line 247 "services/linguistics-module/Chapter 3/Verb Usages.w"
	for (int sense = 1; sense >= 0; sense--) {
		int tense = t1;
		
{
#line 255 "services/linguistics-module/Chapter 3/Verb Usages.w"
	for (int number = 0; number < NO_KNOWN_NUMBERS; number++)
		for (int person = 0; person < NO_KNOWN_PERSONS; person++) {
			int p = priority;
			#ifdef ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK
			if (ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = 0;
			#else
			if (VerbUsages__allow_in_assertions(vc, tense, sense, person) == FALSE) p = 0;
			#endif
			if (p == 0) {
				#ifdef ALLOW_VERB_LINGUISTICS_CALLBACK
				if (ALLOW_VERB_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = -1;
				#else
				if (VerbUsages__allow_generally(vc, tense, sense, person) == FALSE) p = -1;
				#endif
			}
			if (p >= 0) 
{
#line 274 "services/linguistics-module/Chapter 3/Verb Usages.w"
	lcon_ti l = Verbs__to_lcon(vi);
	l = Lcon__set_voice(l, voice);
	l = Lcon__set_tense(l, tense);
	l = Lcon__set_sense(l, sense);
	l = Lcon__set_person(l, person);
	l = Lcon__set_number(l, number);
	lcons_to_do[to_do] = l;
	priorities_to_do[to_do] = p;
	done[to_do] = FALSE;
	wa_to_do[to_do] = vt->vc_text[tense][sense][person][number];
	copular_marker[to_do] = 0;
	if (vi == copular_verb) {
		if ((tense == IS_TENSE) && (person == THIRD_PERSON) && (number == SINGULAR_NUMBER)) {
			if (sense == 1) copular_marker[to_do] = -1;
			else copular_marker[to_do] = 1;
		}
	}
	to_do++;

}
#line 270 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
		}

}
#line 249 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
		tense = t2;
		
{
#line 255 "services/linguistics-module/Chapter 3/Verb Usages.w"
	for (int number = 0; number < NO_KNOWN_NUMBERS; number++)
		for (int person = 0; person < NO_KNOWN_PERSONS; person++) {
			int p = priority;
			#ifdef ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK
			if (ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = 0;
			#else
			if (VerbUsages__allow_in_assertions(vc, tense, sense, person) == FALSE) p = 0;
			#endif
			if (p == 0) {
				#ifdef ALLOW_VERB_LINGUISTICS_CALLBACK
				if (ALLOW_VERB_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = -1;
				#else
				if (VerbUsages__allow_generally(vc, tense, sense, person) == FALSE) p = -1;
				#endif
			}
			if (p >= 0) 
{
#line 274 "services/linguistics-module/Chapter 3/Verb Usages.w"
	lcon_ti l = Verbs__to_lcon(vi);
	l = Lcon__set_voice(l, voice);
	l = Lcon__set_tense(l, tense);
	l = Lcon__set_sense(l, sense);
	l = Lcon__set_person(l, person);
	l = Lcon__set_number(l, number);
	lcons_to_do[to_do] = l;
	priorities_to_do[to_do] = p;
	done[to_do] = FALSE;
	wa_to_do[to_do] = vt->vc_text[tense][sense][person][number];
	copular_marker[to_do] = 0;
	if (vi == copular_verb) {
		if ((tense == IS_TENSE) && (person == THIRD_PERSON) && (number == SINGULAR_NUMBER)) {
			if (sense == 1) copular_marker[to_do] = -1;
			else copular_marker[to_do] = 1;
		}
	}
	to_do++;

}
#line 270 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
		}

}
#line 251 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
	}

}
#line 241 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
	t1 = IS_TENSE; t2 = WAS_TENSE;
	
{
#line 247 "services/linguistics-module/Chapter 3/Verb Usages.w"
	for (int sense = 1; sense >= 0; sense--) {
		int tense = t1;
		
{
#line 255 "services/linguistics-module/Chapter 3/Verb Usages.w"
	for (int number = 0; number < NO_KNOWN_NUMBERS; number++)
		for (int person = 0; person < NO_KNOWN_PERSONS; person++) {
			int p = priority;
			#ifdef ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK
			if (ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = 0;
			#else
			if (VerbUsages__allow_in_assertions(vc, tense, sense, person) == FALSE) p = 0;
			#endif
			if (p == 0) {
				#ifdef ALLOW_VERB_LINGUISTICS_CALLBACK
				if (ALLOW_VERB_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = -1;
				#else
				if (VerbUsages__allow_generally(vc, tense, sense, person) == FALSE) p = -1;
				#endif
			}
			if (p >= 0) 
{
#line 274 "services/linguistics-module/Chapter 3/Verb Usages.w"
	lcon_ti l = Verbs__to_lcon(vi);
	l = Lcon__set_voice(l, voice);
	l = Lcon__set_tense(l, tense);
	l = Lcon__set_sense(l, sense);
	l = Lcon__set_person(l, person);
	l = Lcon__set_number(l, number);
	lcons_to_do[to_do] = l;
	priorities_to_do[to_do] = p;
	done[to_do] = FALSE;
	wa_to_do[to_do] = vt->vc_text[tense][sense][person][number];
	copular_marker[to_do] = 0;
	if (vi == copular_verb) {
		if ((tense == IS_TENSE) && (person == THIRD_PERSON) && (number == SINGULAR_NUMBER)) {
			if (sense == 1) copular_marker[to_do] = -1;
			else copular_marker[to_do] = 1;
		}
	}
	to_do++;

}
#line 270 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
		}

}
#line 249 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
		tense = t2;
		
{
#line 255 "services/linguistics-module/Chapter 3/Verb Usages.w"
	for (int number = 0; number < NO_KNOWN_NUMBERS; number++)
		for (int person = 0; person < NO_KNOWN_PERSONS; person++) {
			int p = priority;
			#ifdef ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK
			if (ALLOW_VERB_IN_ASSERTIONS_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = 0;
			#else
			if (VerbUsages__allow_in_assertions(vc, tense, sense, person) == FALSE) p = 0;
			#endif
			if (p == 0) {
				#ifdef ALLOW_VERB_LINGUISTICS_CALLBACK
				if (ALLOW_VERB_LINGUISTICS_CALLBACK(vc, tense, sense, person) == FALSE) p = -1;
				#else
				if (VerbUsages__allow_generally(vc, tense, sense, person) == FALSE) p = -1;
				#endif
			}
			if (p >= 0) 
{
#line 274 "services/linguistics-module/Chapter 3/Verb Usages.w"
	lcon_ti l = Verbs__to_lcon(vi);
	l = Lcon__set_voice(l, voice);
	l = Lcon__set_tense(l, tense);
	l = Lcon__set_sense(l, sense);
	l = Lcon__set_person(l, person);
	l = Lcon__set_number(l, number);
	lcons_to_do[to_do] = l;
	priorities_to_do[to_do] = p;
	done[to_do] = FALSE;
	wa_to_do[to_do] = vt->vc_text[tense][sense][person][number];
	copular_marker[to_do] = 0;
	if (vi == copular_verb) {
		if ((tense == IS_TENSE) && (person == THIRD_PERSON) && (number == SINGULAR_NUMBER)) {
			if (sense == 1) copular_marker[to_do] = -1;
			else copular_marker[to_do] = 1;
		}
	}
	to_do++;

}
#line 270 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
		}

}
#line 251 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
	}

}
#line 243 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
	
{
#line 301 "services/linguistics-module/Chapter 3/Verb Usages.w"
	for (int i=0; i<to_do; i++)
		if (done[i] == FALSE) {
			int max_priority = -1;
			grammatical_usage *gu = Stock__new_usage(vi->in_stock, DefaultLanguage__get(NULL));
			for (int j=0; j<to_do; j++)
				if (WordAssemblages__eq(&(wa_to_do[i]), &(wa_to_do[j]))) {
					done[j] = TRUE;
					Stock__add_form_to_usage(gu, lcons_to_do[j]);
					if (priorities_to_do[j] > max_priority) max_priority = priorities_to_do[j];
				}
			verb_usage *vu = VerbUsages__new(wa_to_do[i],
				unexpected_upper_casing_used, gu, where);
			if (vu) VerbUsages__set_search_priority(vu, max_priority);
			if (copular_marker[i] == 1) regular_to_be = vu;
			if (copular_marker[i] == -1) negated_to_be = vu;
		}

}
#line 244 "services/linguistics-module/Chapter 3/Verb Usages.w"
;

}
#line 204 "services/linguistics-module/Chapter 3/Verb Usages.w"
;
}

#line 322 "services/linguistics-module/Chapter 3/Verb Usages.w"
int VerbUsages__allow_in_assertions(verb_conjugation *vc, int tense, int sense, int person) {
	if ((tense == IS_TENSE) && (sense == POSITIVE_SENSE) && (person == THIRD_PERSON))
		return TRUE;
	return FALSE;
}

#line 331 "services/linguistics-module/Chapter 3/Verb Usages.w"
int VerbUsages__allow_generally(verb_conjugation *vc, int tense, int sense, int person) {
	if (((tense == IS_TENSE) || (tense == WAS_TENSE) ||
			(tense == HASBEEN_TENSE) || (tense == HADBEEN_TENSE)) &&
		(person == THIRD_PERSON))
		return TRUE;
	return FALSE;
}

#line 348 "services/linguistics-module/Chapter 3/Verb Usages.w"
void VerbUsages__set_search_priority(verb_usage *vu, int p) {
	verb_usage_tier *tier = first_search_tier, *last_tier = NULL;
	LOGIF(VERB_USAGES, "Usage '%A' has priority %d\n", &(vu->vu_text), p);
	while ((tier) && (tier->priority <= p)) {
		if (tier->priority == p) {
			VerbUsages__add_to_tier(vu, tier);
			return;
		}
		last_tier = tier;
		tier = tier->next_tier;
	}
	tier = CREATE(verb_usage_tier);
	tier->priority = p;
	tier->tier_contents = NULL;
	VerbUsages__add_to_tier(vu, tier);
	if (last_tier) {
		tier->next_tier = last_tier->next_tier;
		last_tier->next_tier = tier;
	} else {
		tier->next_tier = first_search_tier;
		first_search_tier = tier;
	}
}

#line 372 "services/linguistics-module/Chapter 3/Verb Usages.w"
void VerbUsages__add_to_tier(verb_usage *vu, verb_usage_tier *tier) {
	verb_usage *known = tier->tier_contents;
	while ((known) && (known->next_within_tier))
		known = known->next_within_tier;
	if (known) known->next_within_tier = vu;
	else tier->tier_contents = vu;
	vu->next_within_tier = NULL;
}

#line 385 "services/linguistics-module/Chapter 3/Verb Usages.w"
int VerbUsages__is_foreign(verb_usage *vu) {
	verb *v = VerbUsages__get_verb(vu);
	if ((v) && (v->conjugation->defined_in) &&
		(v->conjugation->defined_in != DefaultLanguage__get(NULL))) {
		return TRUE;
	}
	return FALSE;
}

#line 397 "services/linguistics-module/Chapter 3/Verb Usages.w"
VERB_MEANING_LINGUISTICS_TYPE *VerbUsages__get_regular_meaning(verb_usage *vu, preposition *prep, preposition *second_prep) {
	if (vu == NULL) return NULL;
	VERB_MEANING_LINGUISTICS_TYPE *root = VerbMeanings__get_regular_meaning_of_form(Verbs__find_form(VerbUsages__get_verb(vu), prep, second_prep));
	if ((root) && (VerbUsages__get_voice(vu) == PASSIVE_VOICE) && (root != VERB_MEANING_EQUALITY))
		root = VerbMeanings__reverse_VMT(root);
	return root;
}

#line 405 "services/linguistics-module/Chapter 3/Verb Usages.w"
verb *VerbUsages__get_verb(verb_usage *vu) {
	if (vu) return Verbs__from_lcon(Stock__first_form_in_usage(vu->usage));
	return NULL;
}

#line 410 "services/linguistics-module/Chapter 3/Verb Usages.w"
int VerbUsages__get_voice(verb_usage *vu) {
	return Lcon__get_voice(Stock__first_form_in_usage(vu->usage));
}

#line 414 "services/linguistics-module/Chapter 3/Verb Usages.w"
int VerbUsages__get_tense_used(verb_usage *vu) {
	return Lcon__get_tense(Stock__first_form_in_usage(vu->usage));
}

#line 418 "services/linguistics-module/Chapter 3/Verb Usages.w"
int VerbUsages__is_used_negatively(verb_usage *vu) {
	if (Lcon__get_sense(Stock__first_form_in_usage(vu->usage)) == NEGATIVE_SENSE) return TRUE;
	return FALSE;
}

#line 434 "services/linguistics-module/Chapter 3/Verb Usages.w"
int VerbUsages__parse_against_verb(wording W, verb_usage *vu) {
	if ((vu->vu_allow_unexpected_upper_case == FALSE) &&
		(Word__unexpectedly_upper_case(Wordings__first_wn(W)))) return -1;
	return WordAssemblages__parse_as_strictly_initial_text(W, &(vu->vu_text));
}

#line 445 "services/linguistics-module/Chapter 3/Verb Usages.w"
verb *permitted_verb = NULL;

#line 447 "services/linguistics-module/Chapter 3/Verb Usages.w"
int nonimperative_verb_NTMR(wording W, int *X, void **XP) {

#line 466 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_usage *vu;
	LOOP_OVER_USAGES(vu) {
		verb *vi = VerbUsages__get_verb(vu);
		for (verb_form *vf = vi->first_form; vf; vf = vf->next_form)
			if ((VerbMeanings__is_meaningless(&(vf->list_of_senses->vm)) == FALSE) &&
				(vf->form_structures & (SVO_FS_BIT + SVOO_FS_BIT))) {
				int i = VerbUsages__parse_against_verb(W, vu);
				if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W))) {
					if ((vf->preposition == NULL) ||
						(WordAssemblages__is_at(&(vf->preposition->prep_text), i, Wordings__last_wn(W)))) {
						*XP = vu;;
						permitted_verb = VerbUsages__get_verb(vu);
						return i-1;
					}
				}
			}
	}
	return FALSE;;
}

#line 486 "services/linguistics-module/Chapter 3/Verb Usages.w"
int copular_verb_NTMR(wording W, int *X, void **XP) {

#line 492 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_usage *vu;
	if (preform_backtrack) { vu = preform_backtrack; goto BacktrackFrom; }
	LOOP_OVER_USAGES(vu) {
		if (VerbUsages__get_verb(vu) == copular_verb) {
			int i = VerbUsages__parse_against_verb(W, vu);
			if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W))) {
				*XP = vu;;
				return -(i-1);
			}
			BacktrackFrom: ;
		}
	}
	return FALSE;;
}

#line 507 "services/linguistics-module/Chapter 3/Verb Usages.w"
int negated_noncopular_verb_present_NTMR(wording W, int *X, void **XP) {

#line 513 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_usage *vu;
	if (preform_backtrack) { vu = preform_backtrack; goto BacktrackFrom; }
	LOOP_OVER_USAGES(vu) {
		if ((VerbUsages__get_tense_used(vu) == IS_TENSE) &&
			(VerbUsages__get_verb(vu) != copular_verb) &&
			(VerbUsages__is_used_negatively(vu))) {
			int i = VerbUsages__parse_against_verb(W, vu);
			if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W))) {
				*XP = vu;;
				return -(i-1);
			}
			BacktrackFrom: ;
		}
	}
	return FALSE;;
}

#line 530 "services/linguistics-module/Chapter 3/Verb Usages.w"
int universal_verb_NTMR(wording W, int *X, void **XP) {

#line 535 "services/linguistics-module/Chapter 3/Verb Usages.w"
	#ifdef VERB_MEANING_UNIVERSAL_CALCULUS_RELATION
	verb_usage *vu;
	LOOP_OVER_USAGES(vu)
		if (VerbUsages__get_regular_meaning(vu, NULL, NULL) == VERB_MEANING_UNIVERSAL_CALCULUS_RELATION) {
			int i = VerbUsages__parse_against_verb(W, vu);
			if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W))) {
				*XP = vu;;
				return i-1;
			}
		}
	#endif
	return FALSE;;
}

#line 549 "services/linguistics-module/Chapter 3/Verb Usages.w"
int negated_verb_NTMR(wording W, int *X, void **XP) {

#line 554 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_usage *vu;
	if (preform_backtrack) { vu = preform_backtrack; goto BacktrackFrom; }
	LOOP_OVER_USAGES(vu) {
		if (VerbUsages__is_used_negatively(vu)) {
			int i = VerbUsages__parse_against_verb(W, vu);
			if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W))) {
				*XP = vu;;
				return -(i-1);
			}
			BacktrackFrom: ;
		}
	}
	return FALSE;;
}

#line 569 "services/linguistics-module/Chapter 3/Verb Usages.w"
int past_tense_verb_NTMR(wording W, int *X, void **XP) {

#line 573 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_usage *vu;
	if (preform_backtrack) { vu = preform_backtrack; goto BacktrackFrom; }
	LOOP_OVER_USAGES(vu) {
		if (VerbUsages__get_tense_used(vu) != IS_TENSE) {
			int i = VerbUsages__parse_against_verb(W, vu);
			if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W))) {
				*XP = vu;;
				return -(i-1);
			}
			BacktrackFrom: ;
		}
	}
	return FALSE;;
}

#line 588 "services/linguistics-module/Chapter 3/Verb Usages.w"
int adaptive_verb_NTMR(wording W, int *X, void **XP) {

#line 593 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_conjugation *vc;
	LOOP_OVER(vc, verb_conjugation)
		if (vc->auxiliary_only == FALSE) {
			int p = VerbUsages__adaptive_person(vc->defined_in);
			int n = VerbUsages__adaptive_number(vc->defined_in);
			word_assemblage *we_form = &(vc->tabulations[ACTIVE_VOICE].vc_text[IS_TENSE][POSITIVE_SENSE][p][n]);
			word_assemblage *we_dont_form = &(vc->tabulations[ACTIVE_VOICE].vc_text[IS_TENSE][NEGATIVE_SENSE][p][n]);
			if (WordAssemblages__compare_with_wording(we_form, W)) {
				*X = FALSE;*XP = vc;; return TRUE;
			}
			if (WordAssemblages__compare_with_wording(we_dont_form, W)) {
				*X = TRUE;*XP = vc;; return TRUE;
			}
		}
	return FALSE;;
}

#line 610 "services/linguistics-module/Chapter 3/Verb Usages.w"
int adaptive_verb_infinitive_NTMR(wording W, int *X, void **XP) {

#line 611 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_conjugation *vc;
	LOOP_OVER(vc, verb_conjugation)
		if (vc->auxiliary_only == FALSE) {
			word_assemblage *infinitive_form = &(vc->infinitive);
			if (WordAssemblages__compare_with_wording(infinitive_form, W)) {
				*X = FALSE;*XP = vc;; return TRUE;
			}
		}
	return FALSE;;
}

#line 622 "services/linguistics-module/Chapter 3/Verb Usages.w"
int instance_of_verb_NTMR(wording W, int *X, void **XP) {

#line 628 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_form *vf;
	LOOP_OVER(vf, verb_form) {
		verb_conjugation *vc = vf->underlying_verb->conjugation;
		if ((vc) && (vc->auxiliary_only == FALSE) && (vc->instance_of_verb)) {
			if (WordAssemblages__compare_with_wording(&(vf->pos_reference_text), W)) {
				*X = FALSE;*XP = vf;; return TRUE;
			}
			if (WordAssemblages__compare_with_wording(&(vf->neg_reference_text), W)) {
				*X = TRUE;*XP = vf;; return TRUE;
			}
		}
	}
	return FALSE;;
}

#line 643 "services/linguistics-module/Chapter 3/Verb Usages.w"
int instance_of_infinitive_form_NTMR(wording W, int *X, void **XP) {

#line 644 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_form *vf;
	LOOP_OVER(vf, verb_form) {
		verb_conjugation *vc = vf->underlying_verb->conjugation;
		if ((vc) && (vc->auxiliary_only == FALSE) && (vc->instance_of_verb)) {
			if (WordAssemblages__compare_with_wording(&(vf->infinitive_reference_text), W)) {
				*X = FALSE;*XP = vf;; return TRUE;
			}
		}
	}
	return FALSE;;
}

#line 656 "services/linguistics-module/Chapter 3/Verb Usages.w"
int modal_verb_NTMR(wording W, int *X, void **XP) {

#line 657 "services/linguistics-module/Chapter 3/Verb Usages.w"
	verb_conjugation *vc;
	LOOP_OVER(vc, verb_conjugation)
		if (vc->auxiliary_only == FALSE) {
			int p = VerbUsages__adaptive_person(vc->defined_in);
			int n = VerbUsages__adaptive_number(vc->defined_in);
			if (vc->tabulations[ACTIVE_VOICE].modal_auxiliary_usage[IS_TENSE][POSITIVE_SENSE][p][n] != 0) {
				word_assemblage *we_form = &(vc->tabulations[ACTIVE_VOICE].vc_text[IS_TENSE][POSITIVE_SENSE][p][n]);
				word_assemblage *we_dont_form = &(vc->tabulations[ACTIVE_VOICE].vc_text[IS_TENSE][NEGATIVE_SENSE][p][n]);
				if (WordAssemblages__compare_with_wording(we_form, W)) {
					*X = FALSE;*XP = vc;; return TRUE;
				}
				if (WordAssemblages__compare_with_wording(we_dont_form, W)) {
					*X = TRUE;*XP = vc;; return TRUE;
				}
			}
		}
	return FALSE;;
}

#line 679 "services/linguistics-module/Chapter 3/Verb Usages.w"
void VerbUsages__mark_as_verb(vocabulary_entry *ve) {
	NTI__mark_vocabulary(ve, nonimperative_verb_NTM);
	NTI__mark_vocabulary(ve, copular_verb_NTM);
	NTI__mark_vocabulary(ve, negated_noncopular_verb_present_NTM);
	NTI__mark_vocabulary(ve, universal_verb_NTM);
	NTI__mark_vocabulary(ve, negated_verb_NTM);
	NTI__mark_vocabulary(ve, past_tense_verb_NTM);
}

#line 688 "services/linguistics-module/Chapter 3/Verb Usages.w"
void VerbUsages__preform_optimiser(void) {
	NTI__first_word_in_match_must_have_my_NTI_bit(nonimperative_verb_NTM);
	NTI__first_word_in_match_must_have_my_NTI_bit(copular_verb_NTM);
	NTI__first_word_in_match_must_have_my_NTI_bit(negated_noncopular_verb_present_NTM);
	NTI__first_word_in_match_must_have_my_NTI_bit(universal_verb_NTM);
	NTI__first_word_in_match_must_have_my_NTI_bit(negated_verb_NTM);
	NTI__first_word_in_match_must_have_my_NTI_bit(past_tense_verb_NTM);
}

#line 700 "services/linguistics-module/Chapter 3/Verb Usages.w"
int VerbUsages__adaptive_person(NATURAL_LANGUAGE_WORDS_TYPE *X) {
	#ifdef ADAPTIVE_PERSON_LINGUISTICS_CALLBACK
	int N = ADAPTIVE_PERSON_LINGUISTICS_CALLBACK(X);
	if (N >= 0) return N;
	return FIRST_PERSON;
	#endif
	#ifndef ADAPTIVE_PERSON_LINGUISTICS_CALLBACK
	return FIRST_PERSON;
	#endif
}
int VerbUsages__adaptive_number(NATURAL_LANGUAGE_WORDS_TYPE *X) {
	#ifdef ADAPTIVE_NUMBER_LINGUISTICS_CALLBACK
	int N = ADAPTIVE_NUMBER_LINGUISTICS_CALLBACK(X);
	if (N >= 0) return N;
	return PLURAL_NUMBER;
	#endif
	#ifndef ADAPTIVE_NUMBER_LINGUISTICS_CALLBACK
	return PLURAL_NUMBER;
	#endif
}

#line 34 "services/linguistics-module/Chapter 3/Prepositions.w"
grammatical_category *prepositions_category = NULL;
void Prepositions__create_category(void) {
	prepositions_category = Stock__new_category(TL_IS_5094);
	METHOD_ADD(prepositions_category, LOG_GRAMMATICAL_CATEGORY_MTID, Prepositions__log_item);
}

#line 40 "services/linguistics-module/Chapter 3/Prepositions.w"
void Prepositions__log_item(grammatical_category *cat, general_pointer data) {
	preposition *P = RETRIEVE_POINTER_preposition(data);
	LOG("%A", &(P->prep_text));
}

#line 56 "services/linguistics-module/Chapter 3/Prepositions.w"
void Prepositions__log(OUTPUT_STREAM, void *vprep) {
	preposition *prep = (preposition *) vprep;
	if (prep == NULL) { WRITE("___"); }
	else { WRITE("%A", &(prep->prep_text)); }
}

#line 67 "services/linguistics-module/Chapter 3/Prepositions.w"
preposition *Prepositions__make(word_assemblage wa, int unexpected_upper_casing_used,
	parse_node *where) {
	preposition *prep = NULL;
	LOOP_OVER(prep, preposition)
		if (WordAssemblages__eq(&(prep->prep_text), &wa))
			return prep;

	prep = CREATE(preposition);
	prep->prep_text = wa;
	prep->where_prep_created = where;
	prep->allow_unexpected_upper_case = unexpected_upper_casing_used;
	Prepositions__mark_as_preposition(WordAssemblages__first_word(&wa));
	prep->prep_lex_entry = current_main_verb;
	prep->in_stock = Stock__new(prepositions_category, STORE_POINTER_preposition(prep));
	LOGIF(VERB_FORMS, "New preposition: $p\n", prep);

	return prep;
}

#line 89 "services/linguistics-module/Chapter 3/Prepositions.w"
parse_node *Prepositions__get_where_pu_created(preposition *prep) {
	return prep->where_prep_created;
}

#line 93 "services/linguistics-module/Chapter 3/Prepositions.w"
int Prepositions__length(preposition *prep) {
	if (prep == NULL) return 0;
	return WordAssemblages__length(&(prep->prep_text));
}

#line 104 "services/linguistics-module/Chapter 3/Prepositions.w"
int Prepositions__parse_prep_against(wording W, preposition *prep) {
	return WordAssemblages__parse_as_weakly_initial_text(W, &(prep->prep_text), EMPTY_WORDING,
		prep->allow_unexpected_upper_case, TRUE);
}

#line 109 "services/linguistics-module/Chapter 3/Prepositions.w"
int preposition_NTMR(wording W, int *X, void **XP) {

#line 114 "services/linguistics-module/Chapter 3/Prepositions.w"
	if (Vocabulary__test_flags(Wordings__first_wn(W), PREPOSITION_MC) == FALSE) {
		return FALSE;;
	}
	preposition *prep;
	LOOP_OVER(prep, preposition) {
		int i = Prepositions__parse_prep_against(W, prep);
		if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W)+1)) {
			*XP = prep;;
			return i-1;
		}
	}
	return FALSE;;
}

#line 128 "services/linguistics-module/Chapter 3/Prepositions.w"
int copular_preposition_NTMR(wording W, int *X, void **XP) {

#line 135 "services/linguistics-module/Chapter 3/Prepositions.w"
	if (copular_verb == NULL) { return FALSE;; }
	if (Vocabulary__test_flags(Wordings__first_wn(W), PREPOSITION_MC) == FALSE) { return FALSE;; }
	for (verb_form *vf = copular_verb->first_form; vf; vf=vf->next_form) {
		preposition *prep = vf->preposition;
		if ((prep) && (VerbMeanings__is_meaningless(&(vf->list_of_senses->vm)) == FALSE)) {
			int i = Prepositions__parse_prep_against(W, prep);
			if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W)+1)) {
				*XP = prep;;
				return i-1;
			}
		}
	}
	return FALSE;;
}

#line 150 "services/linguistics-module/Chapter 3/Prepositions.w"
int permitted_preposition_NTMR(wording W, int *X, void **XP) {

#line 155 "services/linguistics-module/Chapter 3/Prepositions.w"
	if (Vocabulary__test_flags(Wordings__first_wn(W), PREPOSITION_MC) == FALSE) {
		return FALSE;;
	}
	if (permitted_verb)
		for (verb_form *vf = permitted_verb->first_form; vf; vf=vf->next_form) {
			preposition *prep = vf->preposition;
			if ((prep) && (VerbMeanings__is_meaningless(&(vf->list_of_senses->vm)) == FALSE)) {
				int i = Prepositions__parse_prep_against(W, prep);
				if ((i>Wordings__first_wn(W)) && (i<=Wordings__last_wn(W)+1)) {
					*XP = prep;;
					return i-1;
				}
			}
		}
	return FALSE;;
}

#line 173 "services/linguistics-module/Chapter 3/Prepositions.w"
void Prepositions__mark_for_preform(void) {
	Nonterminals__flag_words_with(rc_marker_NTM, PREPOSITION_MC);
}

#line 177 "services/linguistics-module/Chapter 3/Prepositions.w"
void Prepositions__preform_optimiser(void) {
	NTI__one_word_in_match_must_have_my_NTI_bit(preposition_NTM);
	NTI__one_word_in_match_must_have_my_NTI_bit(copular_preposition_NTM);
	NTI__one_word_in_match_must_have_my_NTI_bit(permitted_preposition_NTM);
}

#line 183 "services/linguistics-module/Chapter 3/Prepositions.w"
void Prepositions__mark_as_preposition(vocabulary_entry *ve) {
	Vocabulary__set_flags(ve, PREPOSITION_MC);
	NTI__mark_vocabulary(ve, preposition_NTM);
	NTI__mark_vocabulary(ve, copular_preposition_NTM);
	NTI__mark_vocabulary(ve, permitted_preposition_NTM);
}

#line 19 "services/linguistics-module/Chapter 3/Adverbs of Certainty.w"
void Certainty__write(OUTPUT_STREAM, int level) {
	switch (level) {
		case IMPOSSIBLE_CE: WRITE("impossible"); break;
		case UNLIKELY_CE: WRITE("unlikely"); break;
		case UNKNOWN_CE: WRITE("(no certainty level)"); break;
		case LIKELY_CE: WRITE("likely"); break;
		case CERTAIN_CE: WRITE("certain"); break;
		case INITIALLY_CE: WRITE("initial"); break;
	}
}

#line 30 "services/linguistics-module/Chapter 3/Adverbs of Certainty.w"
int certainty_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 52 "services/linguistics-module/Chapter 3/Adverbs of Certainty.w"
		case 0: *X = CERTAIN_CE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 53 "services/linguistics-module/Chapter 3/Adverbs of Certainty.w"
		case 1: *X = LIKELY_CE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 54 "services/linguistics-module/Chapter 3/Adverbs of Certainty.w"
		case 2: *X = UNLIKELY_CE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 55 "services/linguistics-module/Chapter 3/Adverbs of Certainty.w"
		case 3: *X = IMPOSSIBLE_CE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 56 "services/linguistics-module/Chapter 3/Adverbs of Certainty.w"
		case 4: *X = INITIALLY_CE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 47 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
void Occurrence__log(OUTPUT_STREAM, void *vtp) {
	time_period *tp = (time_period *) vtp;
	WRITE("<");
	switch (tp->test_operator) {
		case EQ_REPM: WRITE("=="); break;
		case LT_REPM: WRITE("<"); break;
		case LE_REPM: WRITE("<="); break;
		case GT_REPM: WRITE(">"); break;
		case GE_REPM: WRITE(">="); break;
	}
	if (tp->until >= 0) WRITE("%d", tp->until); else WRITE("%d", tp->length);
	switch(tp->units) {
		case TURNS_UNIT: WRITE(" turns"); break;
		case TIMES_UNIT: WRITE(" times"); break;
		default: WRITE(": <invalid-units>"); break;
	}
	WRITE(">");
}

#line 69 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int Occurrence__operator(time_period *tp) {
	if (tp == NULL) return NO_REPM;
	return tp->test_operator;
}

#line 74 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int Occurrence__units(time_period *tp) {
	if (tp == NULL) return TIMES_UNIT;
	return tp->units;
}

#line 79 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int Occurrence__length(time_period *tp) {
	if (tp == NULL) return -1;
	return tp->length;
}

#line 84 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int Occurrence__until(time_period *tp) {
	if (tp == NULL) return -1;
	return tp->until;
}

#line 89 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
wording Occurrence__used_wording(time_period *tp) {
	if (tp == NULL) internal_error("no time period");
	return tp->used_wording;
}

#line 94 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
wording Occurrence__unused_wording(time_period *tp) {
	if (tp == NULL) internal_error("no time period");
	return tp->unused_wording;
}

#line 105 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int Occurrence__compare_specificity(time_period *tp1, time_period *tp2) {
	if ((tp1 == NULL) && (tp2 == NULL)) return 0;

	if ((tp1) && (tp2 == NULL)) return 1;
	if ((tp2) && (tp1 == NULL)) return -1;

	int dc1 = Occurrence__sorting_count(tp1);
	int dc2 = Occurrence__sorting_count(tp2);

	if (dc1 > dc2) return -1;
	if (dc1 < dc2) return 1;

	return 0;
}

#line 120 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int Occurrence__sorting_count(time_period *tp) {
	int L = tp->length;
	if (L < 0) L = 0;
	if (tp->until >= 0) {
		return tp->until - L + 1;
	} else {
		switch (tp->test_operator) {
			case NO_REPM: return 1;
			case EQ_REPM: return 1;
			case LT_REPM: return L - 1;
			case LE_REPM: return L;
			case GT_REPM: return 1000000 - (L - 1);
			case GE_REPM: return 1000000 - L;
		}
	}
	return 0;
}

#line 138 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int historical_reference_possible_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 145 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int historical_reference_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 152 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 0: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 153 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 1: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 155 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int repetition_specification_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 156 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 0: *X = EQ_REPM;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 157 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 1: *X = LE_REPM;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 158 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 2: *X = LT_REPM;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 159 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 3: *X = GE_REPM;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 160 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 4: *X = GT_REPM;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 161 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 5: *X = LT_REPM;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 162 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 6: *X = GT_REPM;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 163 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 7: *X = NO_REPM;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 165 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int repetitions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 166 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 0: *X = 0;from_NTMV = R[1];unit_NTMV = TIMES_UNIT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 167 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 1: *X = 0;from_NTMV = R[1];unit_NTMV = TURNS_UNIT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 169 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int iteration_repetitions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 170 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 0: *X = 1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 171 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 1: *X = 2;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 172 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 2: *X = 3;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 173 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 3: *X = R[1];to_NTMV = R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 174 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 4: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 176 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int turn_repetitions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 177 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 0: *X = R[1];to_NTMV = R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 178 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 1: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 180 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int reps_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 181 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 0: *X = R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 182 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 1: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 183 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
		case 2: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 188 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
time_period *Occurrence__parse(wording W) {
	if (Preform__parse_nt_against_word_range(historical_reference_possible_NTM, W, NULL, NULL)) {
		LOOP_THROUGH_WORDING(k, W) {
			to_NTMV = -1;
			wording HW = Wordings__from(W, k);
			if (Preform__parse_nt_against_word_range(historical_reference_NTM, HW, NULL, NULL)) {
				time_period *tp = CREATE(time_period);
				tp->test_operator = most_recent_result;
				tp->length = from_NTMV;
				tp->until = to_NTMV;
				tp->units = unit_NTMV;
				tp->used_wording = HW;
				tp->unused_wording = Wordings__up_to(W, k-1);
				LOGIF(TIME_PERIODS, "Parsed time period: <%W> = $t\n", HW, tp);
				return tp;
			}
		}
	}
	return NULL;
}

#line 209 "services/linguistics-module/Chapter 3/Adverb Phrases of Occurrence.w"
int np_unparsed_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 21 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = Diagrams__new_UNPARSED_NOUN(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 33 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_unparsed_bal_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 29 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 30 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 43 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_existential_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 36 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = Diagrams__new_DEFECTIVE(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 48 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_articled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 53 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 54 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = 0;*XP = NounPhrases__add_art(RP[3], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 55 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = 0;*XP = NounPhrases__add_art(RP[3], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 56 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 58 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_pronoun_or_articled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 59 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 60 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = 0;*XP = Diagrams__new_PRONOUN(W, RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 61 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = 0;*XP = NounPhrases__add_art(RP[3], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 62 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 3: *X = 0;*XP = NounPhrases__add_art(RP[3], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 63 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 4: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 65 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_articled_bal_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 66 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 67 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 70 "services/linguistics-module/Chapter 4/Noun Phrases.w"
parse_node *NounPhrases__add_art(parse_node *p, article_usage *au) {
	Node__set_article(p, au);
	return p;
}

#line 79 "services/linguistics-module/Chapter 4/Noun Phrases.w"
parse_node *NounPhrases__annotate_by_articles(parse_node *RAW_NP) {
	Preform__parse_nt_against_word_range(np_articled_NTM, Node__get_text(RAW_NP), NULL, NULL);
	parse_node *MODEL = most_recent_result_p;
	Node__set_text(RAW_NP, Node__get_text(MODEL));
	Node__set_article(RAW_NP, Node__get_article(MODEL));
	return RAW_NP;
}

#line 87 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_articled_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 97 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 98 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = 0;*XP = Diagrams__new_AND(R[2], RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 99 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 101 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_articled_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 102 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = Wordings__first_wn(W);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 103 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = Wordings__first_wn(W);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 116 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_alternative_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 111 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 112 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = 0;*XP = Diagrams__new_AND(R[2], RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 113 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 115 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_alternative_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 116 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = Wordings__first_wn(W);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 117 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = Wordings__first_wn(W);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 130 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_as_subject_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 158 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 159 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 160 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 162 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_as_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 163 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 164 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 177 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_relative_phrase_limited_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 176 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 177 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 178 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 180 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_relative_phrase_unlimited_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 181 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 182 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 195 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int non_participles_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 193 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int probable_participle_NTMR(wording W, int *X, void **XP) {

#line 194 "services/linguistics-module/Chapter 4/Noun Phrases.w"
	if (Vocabulary__test_flags(Wordings__first_wn(W), ING_MC)) {
		if (Preform__parse_nt_against_word_range(non_participles_NTM, W, NULL, NULL)) { return FALSE;; }
		return TRUE;
	}
	return FALSE;;
}

#line 201 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_relative_phrase_implicit_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 207 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: 
{
#line 212 "services/linguistics-module/Chapter 4/Noun Phrases.w"
	#ifndef IF_MODULE
	return FALSE;
	#endif
	#ifdef IF_MODULE
	*X = 0;*XP = Diagrams__new_implied_RELATIONSHIP(W, R_wearing);
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 208 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: 
{
#line 220 "services/linguistics-module/Chapter 4/Noun Phrases.w"
	#ifndef IF_MODULE
	return FALSE;
	#endif
	#ifdef IF_MODULE
	*X = 0;*XP = Diagrams__new_implied_RELATIONSHIP(W, R_carrying);
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 209 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: 
{
#line 228 "services/linguistics-module/Chapter 4/Noun Phrases.w"
	#ifndef IF_MODULE
	return FALSE;
	#endif
	#ifdef IF_MODULE
	*X = 0;*XP = Diagrams__new_implied_RELATIONSHIP(W, R_carrying);
	#endif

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

#line 250 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_relative_phrase_explicit_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 245 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 246 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 247 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: 
{
#line 250 "services/linguistics-module/Chapter 4/Noun Phrases.w"
	VERB_MEANING_LINGUISTICS_TYPE *R = VerbMeanings__get_regular_meaning_of_form(
		Verbs__find_form(permitted_verb, RP[1], NULL));
	if (R == NULL) return FALSE;
	*XP = Diagrams__new_RELATIONSHIP(W, VerbMeanings__reverse_VMT(R), RP[2]);;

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

#line 270 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_nonrelative_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 275 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 276 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = 0;*XP = Diagrams__new_CALLED(np_nonrelative_NTM->range_result[1], RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 277 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = 0;*XP = Diagrams__new_WITH(R[2], RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 278 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 3: *X = 0;*XP = Diagrams__new_AND(R[2], RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 279 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 4: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 280 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 5: *X = 0;*XP = Diagrams__new_PRONOUN(W, RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 281 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 6: *X = 0;*XP = Diagrams__new_PRONOUN(W, RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 282 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 7: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 284 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_operand_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 285 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 286 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 287 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 301 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_with_or_having_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 304 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = NULL;return FAIL_NONTERMINAL + Wordings__delta(np_with_or_having_tail_NTM->range_result[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 305 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = 0;*XP = NULL;return FAIL_NONTERMINAL + Wordings__delta(np_with_or_having_tail_NTM->range_result[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 306 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = 0;*XP = NULL;return FAIL_NONTERMINAL + Wordings__delta(np_with_or_having_tail_NTM->range_result[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 307 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 3: *X = Wordings__first_wn(np_with_or_having_tail_NTM->range_result[1]);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 309 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_new_property_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 310 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 311 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = 0;*XP = Diagrams__new_AND(R[2], RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 312 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 2: *X = R[1];*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 314 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_new_property_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 315 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = Wordings__first_wn(W);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 316 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = Wordings__first_wn(W);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 318 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_new_property_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 319 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = Diagrams__new_PROPERTY_LIST(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 331 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_and_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 325 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = Wordings__first_wn(W);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 326 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = Wordings__first_wn(W);*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 339 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_kind_phrase_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 337 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 338 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 340 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int np_kind_phrase_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 341 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 0: *X = 0;*XP = Diagrams__new_KIND(W, NULL);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 342 "services/linguistics-module/Chapter 4/Noun Phrases.w"
		case 1: *X = 0;*XP = Diagrams__new_KIND(W, RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 355 "services/linguistics-module/Chapter 4/Noun Phrases.w"
int sentence_NTMR(wording W, int *X, void **XP) {

#line 42 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	int rv = VerbPhrases__seek(W, X, XP, 0, TRUE);
	VerbPhrases__corrective_surgery(*XP);
	
{
#line 56 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	if (VerbPhrases__tracing(RESULTS_VP_TRACE)) {
		if (rv) {
			LOG("Sentence subtree:\n"); LOG_INDENT;
			for (parse_node *N = *XP; N; N = N->next) LOG("$T", N);
			LOG_OUTDENT;
		} else LOG("No verb found\n");
	}

}
#line 44 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
	return rv;
}

#line 48 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int sentence_without_occurrences_NTMR(wording W, int *X, void **XP) {

#line 49 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	int rv = VerbPhrases__seek(W, X, XP, 0, FALSE);
	VerbPhrases__corrective_surgery(*XP);
	
{
#line 56 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	if (VerbPhrases__tracing(RESULTS_VP_TRACE)) {
		if (rv) {
			LOG("Sentence subtree:\n"); LOG_INDENT;
			for (parse_node *N = *XP; N; N = N->next) LOG("$T", N);
			LOG_OUTDENT;
		} else LOG("No verb found\n");
	}

}
#line 51 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
	return rv;
}

#line 72 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__tracing(int A) {
	#ifdef TRACING_LINGUISTICS_CALLBACK
	return TRACING_LINGUISTICS_CALLBACK(A);
	#endif
	#ifndef TRACING_LINGUISTICS_CALLBACK
	return FALSE;
	#endif
}

#line 102 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__seek(wording W, int *X, void **XP, int existential_OP_edge,
	int detect_occurrences) {
	if (VerbPhrases__tracing(SEEK_VP_TRACE)) {
		if (existential_OP_edge > 0) {
			LOG("Seek verb in: %W | %W\n",
				Wordings__up_to(W, existential_OP_edge),
				Wordings__from(W, existential_OP_edge+1));
			LOG_INDENT;
		} else {
			LOG("Seek verb in: %W\n", W); LOG_INDENT;
		}
	}
	int rv = VerbPhrases__seek_inner(W, X, XP, existential_OP_edge, detect_occurrences);
	if (VerbPhrases__tracing(SEEK_VP_TRACE)) {
		LOG_OUTDENT; if (rv) LOG("Seek succeeded: $T\n", *XP); else LOG("Seek failed\n");
	}
	return rv;
}

#line 121 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__seek_inner(wording W, int *X, void **XP, int existential_OP_edge,
	int detect_occurrences) {
	int viable[VIABILITY_MAP_SIZE];
	
{
#line 160 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	for (int i=0; (i<=Wordings__length(W)) && (i<VIABILITY_MAP_SIZE); i++) viable[i] = 0;
	int bl = 0;
	LOOP_THROUGH_WORDING(pos, W) {
		if (pos == existential_OP_edge) break;
		if ((Lexer__word(pos) == OPENBRACKET_V) || (Lexer__word(pos) == OPENBRACE_V)) bl++;
		if ((Lexer__word(pos) == CLOSEBRACKET_V) || (Lexer__word(pos) == CLOSEBRACE_V)) bl--;
		int i = pos - Wordings__first_wn(W);
		if (i >= VIABILITY_MAP_SIZE) break;
		if (NTI__test_vocabulary(Lexer__word(pos), nonimperative_verb_NTM) == FALSE) {
			viable[i] = 0;
		} else {
			if (bl == 0) viable[i] = 1; else viable[i] = 2;
			int pos_to = -(Preform__parse_nt_against_word_range(negated_noncopular_verb_present_NTM, Wordings__from(W, pos), NULL, NULL));
			if (pos_to > pos) {
				while (pos_to >= pos) {
					if (i < VIABILITY_MAP_SIZE) viable[i] = 3;
					pos++, i++;
				}
				pos--;
			}
			if (((viable[i] == 1) || (viable[i] == 2)) && (existential_OP_edge > 0)) {
				wording S = Wordings__up_to(W, pos - 1);
				if (Preform__parse_nt_against_word_range(pre_verb_rc_marker_NTM, S, NULL, NULL) == FALSE) viable[i] = 0;
			}
		}
	}

}
#line 124 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
	if (VerbPhrases__tracing(VIABILITY_VP_TRACE)) 
{
#line 188 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	LOG("viability map of '%W':\n", W);
	LOOP_THROUGH_WORDING(pos, W) {
		int i = pos - Wordings__first_wn(W);
		if (i >= VIABILITY_MAP_SIZE) break;
		if (viable[i]) LOG("%W[%d] ", Wordings__one_word(pos), viable[i]);
		else LOG("-- ");
	}
	LOG("\n");

}
#line 125 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
	
{
#line 204 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	for (int viability_level = 1; viability_level <= 2; viability_level++)
		
{
#line 231 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	for (int pass = 1; pass <= 2; pass++)
		for (verb_usage_tier *tier = first_search_tier; tier; tier = tier->next_tier)
			if (tier->priority != 0)
				LOOP_THROUGH_WORDING(pos, W) {
					int j = pos - Wordings__first_wn(W);
					if ((j >= VIABILITY_MAP_SIZE) || (viable[j] == viability_level))
						
{
#line 248 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	wording TW = Wordings__from(W, pos);
	for (verb_usage *vu = tier->tier_contents; vu; vu = vu->next_within_tier)
		
{
#line 258 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	verb *vi = VerbUsages__get_verb(vu);
	int i = -1;
	wording ISW = EMPTY_WORDING, IOW = EMPTY_WORDING;
	int certainty = UNKNOWN_CE, pre_certainty = UNKNOWN_CE, post_certainty = UNKNOWN_CE;
	for (verb_form *vf = vi->first_form; vf; vf = vf->next_form) {
		verb_meaning *vm = &(vf->list_of_senses->vm);
		if (VerbMeanings__is_meaningless(vm) == FALSE) {
			if (i < 0) {
				i = VerbUsages__parse_against_verb(TW, vu);
				if (!((i>Wordings__first_wn(TW)) && (i<=Wordings__last_wn(TW)))) break;
				
{
#line 287 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	if ((vf->form_structures & (VO_FS_BIT + VOO_FS_BIT)) == 0) {
		if (pos == Wordings__first_wn(W)) break;
	}
	if ((vf->form_structures & (SVO_FS_BIT + SVOO_FS_BIT)) == 0) {
		if (pos > Wordings__first_wn(W)) break;
	}

}
#line 268 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
				
{
#line 299 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	ISW = Wordings__up_to(W, pos-1);
	IOW = Wordings__from(W, i);
	if (Preform__parse_nt_against_word_range(pre_verb_certainty_NTM, ISW, NULL, NULL)) {
		pre_certainty = most_recent_result;
		ISW = GET_RW(pre_verb_certainty_NTM, 1);
	}
	if (Preform__parse_nt_against_word_range(post_verb_certainty_NTM, IOW, NULL, NULL)) {
		post_certainty = most_recent_result;
		IOW = GET_RW(post_verb_certainty_NTM, 1);
	}
	certainty = pre_certainty;
	if (certainty == UNKNOWN_CE) certainty = post_certainty;
	if (VerbPhrases__tracing(SEEK_VP_TRACE))
		LOG("Found usage, pass %d tier %d: (%W) $w (%W)\n",
			pass, tier->priority, ISW, vi, IOW);

}
#line 269 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
			}
			
{
#line 321 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	wording SW = ISW, OW = IOW, O2W = EMPTY_WORDING;
	wording VW = Wordings__up_to(TW, Wordings__first_wn(OW) - 1);

	
{
#line 368 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	if (existential_OP_edge > 0) 
		if (Preform__parse_nt_against_word_range(pre_verb_rc_marker_NTM, SW, NULL, NULL)) { 
			SW = GET_RW(pre_verb_rc_marker_NTM, 1); 
		}

}
#line 324 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;

	preposition *prep1 = vf->preposition, *req1 = prep1;
	preposition *prep2 = vf->second_clause_preposition, *req2 = prep2;

	int last_preposition_position = Wordings__last_wn(OW);
	int existential = FALSE, structures = vf->form_structures;

	
{
#line 348 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	if ((existential_OP_edge == 0) && (vi == copular_verb) && (req2 == NULL) &&
		(Preform__parse_nt_against_word_range(np_existential_NTM, SW, NULL, NULL))) {
		if (Preform__parse_nt_against_word_range(phrase_with_calling_NTM, OW, NULL, NULL))
			last_preposition_position = Wordings__last_wn(GET_RW(phrase_with_calling_NTM, 1));
		LOG_INDENT;
		int rv = VerbPhrases__seek(OW, X, XP, last_preposition_position, detect_occurrences);
		LOG_OUTDENT;
		if (rv) {
			Annotations__write_int(*XP, sentence_is_existential_ANNOT, TRUE);
			return rv;
		}
		existential = TRUE; structures = SVOO_FS_BIT; req1 = NULL; req2 = prep1;
	}

}
#line 332 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
	
{
#line 376 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	int usage_succeeds = TRUE;
	if (req1) {
		usage_succeeds = FALSE;
		if (!((req1->allow_unexpected_upper_case == FALSE) &&
			(Word__unexpectedly_upper_case(Wordings__first_wn(OW)))))
			if (WordAssemblages__is_at(&(req1->prep_text),
					Wordings__first_wn(OW), Wordings__last_wn(TW))) {
				OW = Wordings__from(OW,
					Wordings__first_wn(OW) + WordAssemblages__length(&(req1->prep_text)));
				VW = Wordings__up_to(TW, Wordings__first_wn(OW) - 1);
				usage_succeeds = TRUE;
			}
		if (usage_succeeds == FALSE) continue;
	}

	if (req2) {
		usage_succeeds = FALSE;
		int found = -1;
		for (int j=Wordings__first_wn(OW) + 1; j < last_preposition_position; j++) {
			wording TOW = Wordings__from(OW, j);
			if (WordAssemblages__is_at(&(req2->prep_text),
				Wordings__first_wn(TOW), Wordings__last_wn(TOW))) {
				found = j; break;
			}
		}
		if (found >= 0) {
			if (existential) SW = Wordings__up_to(OW, found-1);
			else O2W = Wordings__up_to(OW, found-1);
			OW = Wordings__from(OW, found + WordAssemblages__length(&(req2->prep_text)));
			usage_succeeds = TRUE;
		}
		if (usage_succeeds == FALSE) continue;
	}

}
#line 333 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;

	
	if ((pass == 1) && (Preform__parse_nt_against_word_range(pre_verb_rc_marker_NTM, SW, NULL, NULL))) { pos = Wordings__first_wn(OW) - 1; continue; }

	
{
#line 416 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	parse_node *VP_PN = Node__new(VERB_NT);
	if (certainty != UNKNOWN_CE)
		Annotations__write_int(VP_PN, verbal_certainty_ANNOT, certainty);
	if (vu) Node__set_verb(VP_PN, vu);
	Node__set_preposition(VP_PN, prep1);
	Node__set_second_preposition(VP_PN, prep2);

	Node__set_text(VP_PN, VW);
	if (existential) Annotations__write_int(VP_PN, sentence_is_existential_ANNOT, TRUE);
	if ((pre_certainty != UNKNOWN_CE) && (post_certainty != UNKNOWN_CE))
		Annotations__write_int(VP_PN, linguistic_error_here_ANNOT, TwoLikelihoods_LINERROR);
	if (detect_occurrences) {
		time_period *tp = Occurrence__parse(OW);
		if (tp) {
			OW = Occurrence__unused_wording(tp);
			Node__set_occurrence(VP_PN, tp);
		}
	}
	wording NPs[MAX_NPS_IN_VP];
	NPs[0] = SW; NPs[1] = OW; NPs[2] = O2W;
	VP_PN = VerbPhrases__accept(vf, VP_PN, NPs);
	if (VP_PN) {
		*XP = VP_PN;
		if (VerbPhrases__tracing(SEEK_VP_TRACE))
			LOG("Accepted as $w + $p + $p\n", vi, prep1, prep2);
		return TRUE;
	} else {
		if (VerbPhrases__tracing(SEEK_VP_TRACE))
			LOG("Rejected as $w + $p + $p\n", vi, prep1, prep2);
	}

}
#line 338 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;

}
#line 271 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
		}
	}

}
#line 250 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;

}
#line 237 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
				}

}
#line 205 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;

}
#line 126 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;
	return FALSE;
}

#line 473 "services/linguistics-module/Chapter 4/Verb Phrases.w"
parse_node *VerbPhrases__accept(verb_form *vf, parse_node *VP_PN, wording *NPs) {
	verb_meaning *vm = NULL;
	for (verb_sense *vs = (vf)?vf->list_of_senses:NULL; vs; vs = vs->next_sense) {
		vm = &(vs->vm);
		special_meaning_holder *sm = VerbMeanings__get_special_meaning(vm);
		if (sm) {
			wording SNPs[MAX_NPS_IN_VP];
			if (VerbMeanings__get_reversal_status_of_smf(vm)) {
				SNPs[0] = NPs[1]; SNPs[1] = NPs[0]; SNPs[2] = NPs[2];
			} else {
				SNPs[0] = NPs[0]; SNPs[1] = NPs[1]; SNPs[2] = NPs[2];
			}
			if (SpecialMeanings__call(sm, ACCEPT_SMFT, VP_PN, SNPs)) {
				Node__set_special_meaning(VP_PN, sm);
				return VP_PN;
			}
		}
	}
	if ((VerbMeanings__get_regular_meaning(vm)) &&
		(Wordings__nonempty(NPs[0])) &&
		(Wordings__nonempty(NPs[1])) &&
		(Wordings__empty(NPs[2])) &&
		(VerbPhrases__default_verb(ACCEPT_SMFT, VP_PN, vm, NPs))) return VP_PN;
	return NULL;
}

#line 504 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__default_verb(int task, parse_node *V, verb_meaning *vm, wording *NPs) {
	wording SW = (NPs)?(NPs[0]):EMPTY_WORDING;
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) {
		case ACCEPT_SMFT: {
			verb_usage *vu = Node__get_verb(V);
			verb *vsave = permitted_verb;
			permitted_verb = VerbUsages__get_verb(vu);

			if (Preform__parse_nt_against_word_range(np_as_object_NTM, OW, NULL, NULL) == FALSE) internal_error("np_as_object_NTM failed");
			parse_node *O_PN = most_recent_result_p;

			if (Preform__parse_nt_against_word_range(np_as_subject_NTM, SW, NULL, NULL) == FALSE) internal_error("np_as_subject_NTM failed");
			parse_node *S_PN = most_recent_result_p;

			V->next = S_PN;
			V->next->next = O_PN;
			
{
#line 539 "services/linguistics-module/Chapter 4/Verb Phrases.w"
	VERB_MEANING_LINGUISTICS_TYPE *meaning = VerbMeanings__get_regular_meaning(vm);
	if (meaning != VERB_MEANING_EQUALITY)
		V->next->next = Diagrams__new_RELATIONSHIP(
			Node__get_text(V), VerbMeanings__reverse_VMT(meaning), O_PN);

}
#line 521 "services/linguistics-module/Chapter 4/Verb Phrases.w"
;

			permitted_verb = vsave;
			return TRUE;
		}
	}
	return FALSE;
}

#line 530 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int pre_verb_certainty_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 553 "services/linguistics-module/Chapter 4/Verb Phrases.w"
		case 0: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 555 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int post_verb_certainty_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 556 "services/linguistics-module/Chapter 4/Verb Phrases.w"
		case 0: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 568 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int rc_marker_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 567 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int pre_verb_rc_marker_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 574 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int phrase_with_calling_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 583 "services/linguistics-module/Chapter 4/Verb Phrases.w"
void VerbPhrases__corrective_surgery(parse_node *p) {
	int permit_of = (Node__get_special_meaning(p))?FALSE:TRUE;
	int rv = TRUE;
	while (rv) rv = VerbPhrases__corrective_surgery_r(p, permit_of, 0);
}

#line 589 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__corrective_surgery_r(parse_node *p, int permit_of, node_type_t par) {
	int n = 1;
	for (; p; p=p->next) {
		if ((permit_of) && ((par != CALLED_NT) || (n != 2)) &&
			(VerbPhrases__perform_of_surgery(p))) return TRUE;
		if (VerbPhrases__perform_location_surgery(p)) return TRUE;
		if (VerbPhrases__perform_called_surgery(p)) return TRUE;
		if ((p->down) &&
			(VerbPhrases__corrective_surgery_r(p->down, permit_of, Node__get_type(p))))
			return TRUE;
		n++;
	}
	return FALSE;
}

#line 604 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int np_x_of_y_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 611 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__perform_of_surgery(parse_node *p) {
	if (Node__get_type(p) == UNPARSED_NOUN_NT) {
		wording W = Node__get_text(p);
		int a = Wordings__first_wn(W)+1, b = Wordings__last_wn(W)-1;
		for (int i = a; i <= b; i++)
			if (Preform__parse_nt_against_word_range(np_x_of_y_NTM, Wordings__from(W, i), NULL, NULL)) {
				wording PW = Wordings__up_to(W, i-1);
				wording OW = GET_RW(np_x_of_y_NTM, 1);
				if (VerbPhrases__allow_of_surgery(PW, OW)) {
					Node__set_type(p, X_OF_Y_NT);
					Preform__parse_nt_against_word_range(np_pronoun_or_articled_NTM, OW, NULL, NULL);
					p->down = most_recent_result_p;
					Preform__parse_nt_against_word_range(np_as_object_NTM, PW, NULL, NULL);
					p->down->next = most_recent_result_p;
					return TRUE;
				}
			}
	}
	return FALSE;
}

#line 632 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__allow_of_surgery(wording PW, wording OW) {
	#ifdef ALLOW_OF_LINGUISTICS_CALLBACK
	return ALLOW_OF_LINGUISTICS_CALLBACK(PW, OW);
	#endif
	#ifndef ALLOW_OF_LINGUISTICS_CALLBACK
	return TRUE;
	#endif
}

#line 652 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__perform_location_surgery(parse_node *p) {
	parse_node *old_and, *old_np1, *old_loc2;
	if ((Node__get_type(p) == RELATIONSHIP_NT) &&
		(p->down) && (Node__get_type(p->down) == AND_NT) &&
		(p->down->down) && (p->down->down->next) &&
		(Node__get_type(p->down->down->next) == RELATIONSHIP_NT)) {
		if (VerbPhrases__tracing(SURGERY_VP_TRACE)) LOG("Location surgery on:\n$T", p);
		wording AW = Node__get_text(p->down);
		old_and = p->down;
		old_np1 = old_and->down;
		old_loc2 = old_and->down->next;
		Node__copy(old_and, p); 
		Node__set_type_and_clear_annotations(p, AND_NT); 
		Node__set_text(p, AW);
		p->down = old_and;
		old_and->down = old_np1;
		old_and->next = old_loc2;
		old_np1->next = NULL;
		if (VerbPhrases__tracing(SURGERY_VP_TRACE)) LOG("Results in:\n$T", p);
		return TRUE;
	}
	return FALSE;
}

#line 683 "services/linguistics-module/Chapter 4/Verb Phrases.w"
int VerbPhrases__perform_called_surgery(parse_node *p) {
	if ((Node__get_type(p) == CALLED_NT) &&
		(p->down) && (Node__get_type(p->down) == RELATIONSHIP_NT) && (p->down->down)) {
		if (VerbPhrases__tracing(SURGERY_VP_TRACE)) LOG("Called surgery on:\n$T", p);
		parse_node *x_pn = p->down->down->next; 
		parse_node *name_pn = p->down->next; 
		Node__set_type(p, RELATIONSHIP_NT);
		Node__set_type(p->down, CALLED_NT);
		p->down->next = x_pn;
		p->down->down->next = name_pn;
		if (VerbPhrases__tracing(SURGERY_VP_TRACE)) LOG("Results in:\n$T", p);
		return TRUE;
	}
	return FALSE;
}
