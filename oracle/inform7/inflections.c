/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 10 "services/inflections-module/Chapter 2/Grading Adjectives.w"
nonterminal *comparative_construction_NTM = NULL;

#line 855 "services/inflections-module/Chapter 3/Verb Conjugation.w"
nonterminal *auxiliary_verb_only_NTM = NULL;

#line 859 "services/inflections-module/Chapter 3/Verb Conjugation.w"
nonterminal *not_instance_of_verb_at_run_time_NTM = NULL;

#line 15 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *singular_noun_to_its_indefinite_article_NTM = NULL;

#line 23 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_indef_a_NTM = NULL;

#line 34 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_indef_b_NTM = NULL;

#line 102 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_indef_c_NTM = NULL;

#line 189 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *singular_noun_to_its_plural_NTM = NULL;

#line 203 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_plural_uninflected_NTM = NULL;

#line 258 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_plural_pronouns_NTM = NULL;

#line 286 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_plural_irregular_NTM = NULL;

#line 307 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_plural_irregular_inflections_NTM = NULL;

#line 325 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_plural_assimilated_classical_inflections_NTM = NULL;

#line 356 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_plural_irregular_o_suffixes_NTM = NULL;

#line 394 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_plural_regular_inflections_NTM = NULL;

#line 479 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_plural_append_s_NTM = NULL;

#line 603 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *verb_conjugation_instructions_NTM = NULL;

#line 672 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_have_conjugation_NTM = NULL;

#line 775 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_have_tabulation_NTM = NULL;

#line 786 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_have_present_NTM = NULL;

#line 827 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_do_conjugation_NTM = NULL;

#line 832 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_do_tabulation_NTM = NULL;

#line 843 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_do_present_NTM = NULL;

#line 868 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *regular_verb_conjugation_NTM = NULL;

#line 886 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *regular_verb_tabulation_NTM = NULL;

#line 904 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *regular_verb_present_NTM = NULL;

#line 910 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_be_conjugation_NTM = NULL;

#line 915 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_be_tabulation_NTM = NULL;

#line 925 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_be_present_NTM = NULL;

#line 928 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_be_past_NTM = NULL;

#line 950 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_be_able_to_conjugation_NTM = NULL;

#line 955 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_be_able_to_tabulation_NTM = NULL;

#line 993 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_be_able_to_auxiliary_NTM = NULL;

#line 998 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *to_be_able_to_auxiliary_tabulation_NTM = NULL;

#line 1008 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *modal_conjugation_NTM = NULL;

#line 1013 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *modal_tabulation_NTM = NULL;

#line 1052 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *contracted_to_be_conjugation_NTM = NULL;

#line 1058 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *contracted_to_be_tabulation_NTM = NULL;

#line 1070 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *contracted_to_be_present_NTM = NULL;

#line 1073 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *contracted_to_be_past_NTM = NULL;

#line 1076 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *contracted_to_be_past_negated_NTM = NULL;

#line 1096 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *contracted_to_have_conjugation_NTM = NULL;

#line 1102 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *contracted_to_have_tabulation_NTM = NULL;

#line 1114 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *contracted_to_have_present_NTM = NULL;

#line 1130 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *arent_conjugation_NTM = NULL;

#line 1136 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *arent_tabulation_NTM = NULL;

#line 1143 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *arent_present_NTM = NULL;

#line 1146 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *arent_past_NTM = NULL;

#line 1149 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *arent_perfect_NTM = NULL;

#line 1161 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *informal_negated_modal_conjugation_NTM = NULL;

#line 1170 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *informal_negated_modal_tabulation_NTM = NULL;

#line 1177 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *informal_negated_modal_present_NTM = NULL;

#line 1183 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *cant_modal_conjugation_NTM = NULL;

#line 1189 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *cant_modal_tabulation_NTM = NULL;

#line 1205 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_modal_contracted_present_NTM = NULL;

#line 1217 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_modal_contracted_past_NTM = NULL;

#line 1229 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_modal_contracted_future_NTM = NULL;

#line 1289 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_present_participle_NTM = NULL;

#line 1303 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_irregular_present_participle_NTM = NULL;

#line 1493 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_irregular_compound_present_participle_NTM = NULL;

#line 1512 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_regular_a_present_participle_NTM = NULL;

#line 1562 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_regular_b_present_participle_NTM = NULL;

#line 1567 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_regular_c_present_participle_NTM = NULL;

#line 1579 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_past_participle_NTM = NULL;

#line 1583 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_irregular_past_participle_NTM = NULL;

#line 1743 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_present_verb_form_NTM = NULL;

#line 1747 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_irregular_third_person_present_NTM = NULL;

#line 1759 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_past_NTM = NULL;

#line 1766 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_irregular_past_NTM = NULL;

#line 2310 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_irregular_compound_past_NTM = NULL;

#line 2326 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_regular_a_past_NTM = NULL;

#line 2373 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_regular_b_past_NTM = NULL;

#line 2378 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_regular_c_past_NTM = NULL;

#line 2405 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *pasturise_participle_NTM = NULL;

#line 2410 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_pasturise_exceptions_NTM = NULL;

#line 2875 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_pasturise_regular_y_NTM = NULL;

#line 2881 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_trie_pasturise_regular_NTM = NULL;

#line 2889 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *adjective_to_plural_NTM = NULL;

#line 2892 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *adjective_to_masculine_singular_NTM = NULL;

#line 2895 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *adjective_to_feminine_singular_NTM = NULL;

#line 2898 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *adjective_to_masculine_plural_NTM = NULL;

#line 2901 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *adjective_to_feminine_plural_NTM = NULL;

#line 2912 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *adjective_to_comparative_NTM = NULL;

#line 2923 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *adjective_to_superlative_NTM = NULL;

#line 2947 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *adjective_to_quiddity_NTM = NULL;

#line 2958 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *grammatical_case_names_NTM = NULL;

#line 2961 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *noun_declension_NTM = NULL;

#line 2967 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_noun_declension_group_NTM = NULL;

#line 2970 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_noun_declension_tables_NTM = NULL;

#line 2977 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_noun_declension_uninflected_NTM = NULL;

#line 2985 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *article_declension_NTM = NULL;

#line 2988 "services/inflections-module/Chapter 4/English Inflections.w"
nonterminal *en_article_declension_NTM = NULL;

#line 17 "services/inflections-module/Chapter 1/Inflections Module.w"
void InflectionsModule__start(void) {
	Log__declare_aspect(CONSTRUCTED_PAST_PARTICIPLES_DA,
		U"constructed past participles", FALSE, FALSE);
	Log__declare_aspect(CONSTRUCTED_PLURALS_DA,
		U"constructed plurals", FALSE, FALSE);
}
void InflectionsModule__end(void) {
}

#line 11 "services/inflections-module/Chapter 2/Tries and Inflections.w"
int Inflect__suffix(OUTPUT_STREAM, match_avinue *T, text_stream *from) {
	inchar32_t *result = Tries__search_avinue(T, from);
	return Inflect__follow_suffix_instruction(OUT, from, result);
}

#line 21 "services/inflections-module/Chapter 2/Tries and Inflections.w"
int Inflect__follow_suffix_instruction(OUTPUT_STREAM, text_stream *from,
	inchar32_t *instruction) {
	int success = TRUE;
	if (instruction == NULL) { success = FALSE; instruction = U"0"; }
	TEMPORARY_TEXT(outcome)
	
{
#line 42 "services/inflections-module/Chapter 2/Tries and Inflections.w"
	int back = (int) (instruction[0] - '0');
	if ((back < 0) || (back > 9)) {
		WRITE_TO(outcome, "%w", instruction);
	} else {
		for (int i = 0, len = Str__len(from); i<len-back; i++)
			PUT_TO(outcome, Str__get_at(from, i));
		int j = 1;
		if (instruction[j] == '+') {
			inchar32_t last = Str__get_last_char(outcome); PUT_TO(outcome, last); j++;
		}
		for (; instruction[j]; j++) PUT_TO(outcome, instruction[j]);
	}

}
#line 26 "services/inflections-module/Chapter 2/Tries and Inflections.w"
;
	
{
#line 56 "services/inflections-module/Chapter 2/Tries and Inflections.w"
	LOOP_THROUGH_TEXT(pos, outcome)
		if (Str__get(pos) == '+') PUT(' ');
		else PUT(Str__get(pos));

}
#line 27 "services/inflections-module/Chapter 2/Tries and Inflections.w"
;
	DISCARD_TEXT(outcome)
	return success;
}

#line 67 "services/inflections-module/Chapter 2/Tries and Inflections.w"
word_assemblage Inflect__first_word(word_assemblage wa, match_avinue *T) {
	vocabulary_entry **words;
	int no_words;
	WordAssemblages__as_array(&wa, &words, &no_words);
	if (no_words == 0) return wa;

	TEMPORARY_TEXT(unsuffixed)
	TEMPORARY_TEXT(suffixed)
	WRITE_TO(unsuffixed, "%V", words[0]);
	int s = Inflect__suffix(suffixed, T, unsuffixed);
	if (s == FALSE) {
		LOOP_THROUGH_TEXT(pos, unsuffixed)
			if (Str__get(pos) == '+') PUT_TO(suffixed, ' ');
			else PUT_TO(suffixed, Str__get(pos));
	}
	wording W = Feeds__feed_text(suffixed);
	WordAssemblages__truncate(&wa, 1);
	DISCARD_TEXT(suffixed)
	DISCARD_TEXT(unsuffixed)
	return WordAssemblages__join(WordAssemblages__from_wording(W), wa);
}

#line 10 "services/inflections-module/Chapter 2/Article Inflection.w"
match_avinue *indef_trie = NULL;

#line 12 "services/inflections-module/Chapter 2/Article Inflection.w"
void ArticleInflection__preface_by_article(OUTPUT_STREAM,
	text_stream *initial_text, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	if (indef_trie == NULL)
		indef_trie =
			PreformUtilities__define_trie(
				singular_noun_to_its_indefinite_article_NTM, TRIE_START,
				DefaultLanguage__get(NULL));
	inchar32_t *result = Tries__search_avinue(indef_trie, initial_text);
	if (result == NULL) result = U"a";
	WRITE("%w %S", result, initial_text);
}

#line 24 "services/inflections-module/Chapter 2/Article Inflection.w"
int comparative_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 16 "services/inflections-module/Chapter 2/Grading Adjectives.w"
wording Grading__make_comparative(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	TEMPORARY_TEXT(comprised)
	TEMPORARY_TEXT(transformed)
	if (*(Lexer__word_text(Wordings__first_wn(W))) == '\"')
		WRITE_TO(comprised, "some-long-text");
	else
		WRITE_TO(comprised, "%N", Wordings__first_wn(W));
	nl = DefaultLanguage__get(nl);
	match_avinue *comp_trie =
		PreformUtilities__define_trie(adjective_to_comparative_NTM, TRIE_END,
			DefaultLanguage__get(nl));
	Inflect__suffix(transformed, comp_trie, comprised);
	wording PW = Feeds__feed_text(transformed);
	word_assemblage merged =
		PreformUtilities__merge(comparative_construction_NTM, 0,
			WordAssemblages__from_wording(PW));
	PW = WordAssemblages__to_wording(&merged);
	LOGIF(CONSTRUCTED_PLURALS, "[Comparative of %W is %W]\n", W, PW);
	DISCARD_TEXT(transformed)
	DISCARD_TEXT(comprised)
	return PW;
}

#line 42 "services/inflections-module/Chapter 2/Grading Adjectives.w"
wording Grading__make_superlative(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	TEMPORARY_TEXT(comprised)
	TEMPORARY_TEXT(transformed)
	if (*(Lexer__word_text(Wordings__first_wn(W))) == '\"')
		WRITE_TO(comprised, "some-long-text");
	else
		WRITE_TO(comprised, "%N", Wordings__first_wn(W));
	nl = DefaultLanguage__get(nl);
	match_avinue *comp_trie =
		PreformUtilities__define_trie(adjective_to_superlative_NTM, TRIE_END,
			DefaultLanguage__get(nl));
	Inflect__suffix(transformed, comp_trie, comprised);
	wording PW = Feeds__feed_text(transformed);
	LOGIF(CONSTRUCTED_PLURALS, "[Superlative of %W is %W]\n", W, PW);
	DISCARD_TEXT(transformed)
	DISCARD_TEXT(comprised)
	return PW;
}

#line 68 "services/inflections-module/Chapter 2/Grading Adjectives.w"
wording Grading__make_quiddity(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	TEMPORARY_TEXT(comprised)
	TEMPORARY_TEXT(transformed)
	if (*(Lexer__word_text(Wordings__first_wn(W))) == '\"')
		WRITE_TO(comprised, "some-long-text");
	else
		WRITE_TO(comprised, "%N", Wordings__first_wn(W));
	nl = DefaultLanguage__get(nl);
	match_avinue *comp_trie =
		PreformUtilities__define_trie(adjective_to_quiddity_NTM, TRIE_END,
			DefaultLanguage__get(nl));
	Inflect__suffix(transformed, comp_trie, comprised);
	wording PW = Feeds__feed_text(transformed);
	LOGIF(CONSTRUCTED_PLURALS, "[Quiddity of %W is %W]\n", W, PW);
	DISCARD_TEXT(transformed)
	DISCARD_TEXT(comprised)
	return PW;
}

#line 9 "services/inflections-module/Chapter 2/Past Participles.w"
wording PastParticiples__pasturise_wording(wording W) {
	TEMPORARY_TEXT(pasturised)
	TEMPORARY_TEXT(from)
	feed_t id = Feeds__begin();
	LOOP_THROUGH_WORDING(i, W) {
		WRITE_TO(from, "%W", Wordings__one_word(i));
		if (Str__get_first_char(from) == '\"') WRITE_TO(pasturised, "some-long-text");
		else {
			if (PastParticiples__pasturise_text(pasturised, from)) {
				if (i > Wordings__first_wn(W)) Feeds__feed_wording(Wordings__up_to(W, i-1));
				Feeds__feed_text(pasturised);
				if (i < Wordings__last_wn(W)) Feeds__feed_wording(Wordings__from(W, i+1));
				break;
			}
		}
	}
	wording PLW = Feeds__end(id);
	LOGIF(CONSTRUCTED_PAST_PARTICIPLES, "[Past participle of %W is %W]\n", W, PLW);
	DISCARD_TEXT(from)
	DISCARD_TEXT(pasturised)
	return PLW;
}

#line 39 "services/inflections-module/Chapter 2/Past Participles.w"
int PastParticiples__pasturise_text(OUTPUT_STREAM, text_stream *from) {
	match_avinue *past_trie =
		PreformUtilities__define_trie(pasturise_participle_NTM, TRIE_START,
			DefaultLanguage__get(NULL));
	return Inflect__suffix(OUT, past_trie, from);
}

#line 25 "services/inflections-module/Chapter 2/Pluralisation.w"
void Pluralisation__register(wording S, wording P, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	plural_dictionary_entry *pde = CREATE(plural_dictionary_entry);
	pde->singular_form = S;
	pde->plural_form = P;
	pde->defined_in = nl;
	LOGIF(CONSTRUCTED_PLURALS, "[Registering plural of %W as %W]\n", S, P);
}

#line 42 "services/inflections-module/Chapter 2/Pluralisation.w"
plural_dictionary_entry *Pluralisation__make(wording W, wording *PW,
	plural_dictionary_entry *search_from, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	nl = DefaultLanguage__get(nl);

	plural_dictionary_entry *pde;

	if (Wordings__empty(W)) { *PW = EMPTY_WORDING; return NULL; }

	if (search_from == NULL) search_from = FIRST_OBJECT(plural_dictionary_entry);
	else search_from = NEXT_OBJECT(search_from, plural_dictionary_entry);

	for (pde = search_from; pde; pde = NEXT_OBJECT(pde, plural_dictionary_entry))
		if ((pde->defined_in == NULL) || (pde->defined_in == nl))
			if (Wordings__match(W, pde->singular_form)) {
				*PW = pde->plural_form;
				return pde;
			}

	
{
#line 77 "services/inflections-module/Chapter 2/Pluralisation.w"
	feed_t id = Feeds__begin();
	if (Wordings__length(W) > 1) Feeds__feed_wording(Wordings__trim_last_word(W));
	int last_wn = Wordings__last_wn(W);
	TEMPORARY_TEXT(original)
	TEMPORARY_TEXT(pluralised)
	WRITE_TO(original, "%+W", Wordings__one_word(last_wn));
	if (*(Lexer__word_text(last_wn)) == '\"') WRITE_TO(pluralised, "some-long-text");
	else Pluralisation__regular(pluralised, original, nl);
	Feeds__feed_text(pluralised);
	*PW = Feeds__end(id);
	DISCARD_TEXT(original)
	DISCARD_TEXT(pluralised)
	LOGIF(CONSTRUCTED_PLURALS, "[Constructing plural of %W as %W]\n", W, *PW);

}
#line 60 "services/inflections-module/Chapter 2/Pluralisation.w"
;

	return NULL;
}

#line 96 "services/inflections-module/Chapter 2/Pluralisation.w"
int Pluralisation__regular(OUTPUT_STREAM, text_stream *from,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	nl = DefaultLanguage__get(nl);
	match_avinue *plural_trie =
		PreformUtilities__define_trie(singular_noun_to_its_plural_NTM, TRIE_END,
			DefaultLanguage__get(nl));
	return Inflect__suffix(OUT, plural_trie, from);
}

#line 109 "services/inflections-module/Chapter 3/Linguistic Constants.w"
lcon_ti Lcon__base(void) { return (lcon_ti) 0; }
lcon_ti Lcon__of_id(int id) { return (lcon_ti) id*ID_LCBASE; }

#line 112 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__get_id(lcon_ti l)     { return (int) l/ID_LCBASE; }
int Lcon__get_gender(lcon_ti l) { return (int) (l & GENDER_LCMASK) / GENDER_LCBASE; }
int Lcon__get_person(lcon_ti l) { return (int) (l & PERSON_LCMASK) / PERSON_LCBASE; }
int Lcon__get_number(lcon_ti l) { return (int) (l & NUMBER_LCMASK) / NUMBER_LCBASE; }
int Lcon__get_voice(lcon_ti l)   { return (int) (l & VOICE_LCMASK) / VOICE_LCBASE; }
int Lcon__get_case(lcon_ti l)   { return (int) (l & CASE_LCMASK) / CASE_LCBASE; }
int Lcon__get_tense(lcon_ti l)  { return (int) (l & TENSE_LCMASK) / TENSE_LCBASE; }
int Lcon__get_sense(lcon_ti l)  { return (int) (l & SENSE_LCMASK) / SENSE_LCBASE; }

#line 121 "services/inflections-module/Chapter 3/Linguistic Constants.w"
lcon_ti Lcon__set_id(lcon_ti l, int id) { return (l & ID_LCUNMASK) + id*ID_LCBASE; }
lcon_ti Lcon__set_gender(lcon_ti l, int x) { return (l & (~GENDER_LCMASK)) + x*GENDER_LCBASE; }
lcon_ti Lcon__set_person(lcon_ti l, int x) { return (l & (~PERSON_LCMASK)) + x*PERSON_LCBASE; }
lcon_ti Lcon__set_number(lcon_ti l, int x) { return (l & (~NUMBER_LCMASK)) + x*NUMBER_LCBASE; }
lcon_ti Lcon__set_voice(lcon_ti l, int x)   { return (l & (~VOICE_LCMASK)) + x*VOICE_LCBASE; }
lcon_ti Lcon__set_case(lcon_ti l, int x)   { return (l & (~CASE_LCMASK)) + x*CASE_LCBASE; }
lcon_ti Lcon__set_tense(lcon_ti l, int x)  { return (l & (~TENSE_LCMASK)) + x*TENSE_LCBASE; }
lcon_ti Lcon__set_sense(lcon_ti l, int x)  { return (l & (~SENSE_LCMASK)) + x*SENSE_LCBASE; }

#line 130 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_person(OUTPUT_STREAM, int p) {
	switch (p) {
		case FIRST_PERSON: WRITE("1p"); break;
		case SECOND_PERSON: WRITE("2p"); break;
		case THIRD_PERSON: WRITE("3p"); break;
	}
}

#line 138 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_number(OUTPUT_STREAM, int n) {
	switch (n) {
		case SINGULAR_NUMBER: WRITE("s"); break;
		case PLURAL_NUMBER: WRITE("p"); break;
	}
}

#line 145 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_gender(OUTPUT_STREAM, int g) {
	switch (g) {
		case NEUTER_GENDER: WRITE("n"); break;
		case MASCULINE_GENDER: WRITE("m"); break;
		case FEMININE_GENDER: WRITE("f"); break;
	}
}

#line 153 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_sense(OUTPUT_STREAM, int s) {
	if (s == NEGATIVE_SENSE) WRITE("-ve");
	if (s == POSITIVE_SENSE) WRITE("+ve");
}

#line 158 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_voice(OUTPUT_STREAM, int m) {
	if (m == ACTIVE_VOICE)  WRITE("act");
	if (m == PASSIVE_VOICE) WRITE("pass");
}

#line 163 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_tense(OUTPUT_STREAM, int t) {
	switch (t) {
		case IS_TENSE:      WRITE("IS_TENSE"); break;
		case WAS_TENSE:     WRITE("WAS_TENSE"); break;
		case HASBEEN_TENSE: WRITE("HASBEEN_TENSE"); break;
		case HADBEEN_TENSE: WRITE("HADBEEN_TENSE"); break;
		case WILLBE_TENSE:  WRITE("WILLBE_TENSE"); break;
		case CUSTOM1_TENSE: WRITE("CUSTOM1_TENSE"); break;
		case CUSTOM2_TENSE: WRITE("CUSTOM2_TENSE"); break;
		default:            WRITE("<invalid-tense>"); break;
	}
}

#line 176 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_case(OUTPUT_STREAM, int c) {
	switch (c) {
		case NOMINATIVE_CASE: WRITE("nom"); break;
		case ACCUSATIVE_CASE: WRITE("acc"); break;
		default:              WRITE("case%d", c); break;
	}
}

#line 185 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__same_but_for_gender(lcon_ti A, lcon_ti B) {
	if ((A - (A & GENDER_LCMASK)) == (B - (B & GENDER_LCMASK))) return TRUE;
	return FALSE;
}

#line 190 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__same_but_for_person(lcon_ti A, lcon_ti B) {
	if ((A - (A & PERSON_LCMASK)) == (B - (B & PERSON_LCMASK))) return TRUE;
	return FALSE;
}

#line 195 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__same_but_for_number(lcon_ti A, lcon_ti B) {
	if ((A - (A & NUMBER_LCMASK)) == (B - (B & NUMBER_LCMASK))) return TRUE;
	return FALSE;
}

#line 200 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__same_but_for_voice(lcon_ti A, lcon_ti B) {
	if ((A - (A & VOICE_LCMASK)) == (B - (B & VOICE_LCMASK))) return TRUE;
	return FALSE;
}

#line 205 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__same_but_for_case(lcon_ti A, lcon_ti B) {
	if ((A - (A & CASE_LCMASK)) == (B - (B & CASE_LCMASK))) return TRUE;
	return FALSE;
}

#line 210 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__same_but_for_tense(lcon_ti A, lcon_ti B) {
	if ((A - (A & TENSE_LCMASK)) == (B - (B & TENSE_LCMASK))) return TRUE;
	return FALSE;
}

#line 215 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__same_but_for_sense(lcon_ti A, lcon_ti B) {
	if ((A - (A & SENSE_LCMASK)) == (B - (B & SENSE_LCMASK))) return TRUE;
	return FALSE;
}

#line 241 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write(OUTPUT_STREAM, lcon_ti l, int desiderata) {
	for (int axis=1; axis<128; axis=axis*2)
		if (desiderata & axis) {
			WRITE(" ");
			Lcon__write_value_on_axis(OUT, axis, Lcon__get_value_on_axis(axis, l));
		}
}

#line 253 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_value_on_axis(OUTPUT_STREAM, int axis, int v) {
	switch (axis) {
		case GENDER_LCW: Lcon__write_gender(OUT, v); break;
		case PERSON_LCW: Lcon__write_person(OUT, v); break;
		case NUMBER_LCW: Lcon__write_number(OUT, v); break;
		case VOICE_LCW: Lcon__write_voice(OUT, v); break;
		case CASE_LCW: Lcon__write_case(OUT, v); break;
		case TENSE_LCW: Lcon__write_tense(OUT, v); break;
		case SENSE_LCW: Lcon__write_sense(OUT, v); break;
		default: internal_error("bad axis");
	}
}

#line 266 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__get_value_on_axis(int axis, lcon_ti A) {
	switch (axis) {
		case GENDER_LCW: return Lcon__get_gender(A);
		case PERSON_LCW: return Lcon__get_person(A);
		case NUMBER_LCW: return Lcon__get_number(A);
		case VOICE_LCW: return Lcon__get_voice(A);
		case CASE_LCW: return Lcon__get_case(A);
		case TENSE_LCW: return Lcon__get_tense(A);
		case SENSE_LCW: return Lcon__get_sense(A);
		default: internal_error("bad axis");
	}
	return 0;
}

#line 280 "services/inflections-module/Chapter 3/Linguistic Constants.w"
int Lcon__same_but_for_value_on_axis(int axis, lcon_ti A, lcon_ti B) {
	switch (axis) {
		case GENDER_LCW: return Lcon__same_but_for_gender(A, B);
		case PERSON_LCW: return Lcon__same_but_for_person(A, B);
		case NUMBER_LCW: return Lcon__same_but_for_number(A, B);
		case VOICE_LCW: return Lcon__same_but_for_voice(A, B);
		case CASE_LCW: return Lcon__same_but_for_case(A, B);
		case TENSE_LCW: return Lcon__same_but_for_tense(A, B);
		case SENSE_LCW: return Lcon__same_but_for_sense(A, B);
		default: internal_error("bad axis");
	}
	return 0;
}

#line 331 "services/inflections-module/Chapter 3/Linguistic Constants.w"
void Lcon__write_set(OUTPUT_STREAM, lcon_ti *set, int set_size, int desiderata) {
	if (set_size > MAX_LCON_SET_SIZE) internal_error("lcon set too large");
	int cuboid_number[MAX_LCON_SET_SIZE];
	for (int i=0; i<set_size; i++) cuboid_number[i] = -1;
	for (int i=0, cuboid=0; i<set_size; i++) if (cuboid_number[i] == -1) {
		if (cuboid++ > 0) WRITE(" +");
		
{
#line 348 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	cuboid_number[i] = cuboid;
	int elongated_sides = 0;

	
{
#line 359 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	int max_elongation = 0;
	do {
		int best_d = 0;
		max_elongation = 0;
		int enlarged[MAX_LCON_SET_SIZE];
		for (int d = 1; d < 128; d = d*2) if (d & desiderata) {
			int elongation = 0;
			
{
#line 388 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	for (int j=0; j<set_size; j++) enlarged[j] = cuboid_number[j];
	int variations[MAX_LCON_SET_SIZE], no_vars;
	
{
#line 400 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	no_vars = 0;
	for (int j=0; j<set_size; j++) if ((cuboid_number[j] < 0) || (j == i)) {
		lcon_ti A = set[i], B = set[j];
		if (Lcon__same_but_for_value_on_axis(d, A, B))
			variations[no_vars++] = Lcon__get_value_on_axis(d, B);
	}

}
#line 390 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;
	int allow = TRUE;
	
{
#line 414 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	for (int k=0; k<set_size; k++) if (cuboid_number[k] == cuboid) {
		for (int vc=0; vc<no_vars; vc++) {
			int v = variations[vc], found = FALSE;
			for (int j=0; j<set_size; j++) if ((cuboid_number[j] < 0) || (j == k)) {
				lcon_ti A = set[k], B = set[j];
				if ((Lcon__same_but_for_value_on_axis(d, A, B)) &&
					(v == Lcon__get_value_on_axis(d, B))) {
					if (enlarged[j] == -1) {
						enlarged[j] = cuboid; elongation++;
					}
					found = TRUE;
				}
			}
			if (found == FALSE) allow = FALSE;
		}
	}

}
#line 392 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;
	if (allow == FALSE) elongation = 0;

}
#line 366 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;
			if (max_elongation < elongation) { max_elongation = elongation; best_d = d; }
		}
		if (best_d) {
			elongated_sides = elongated_sides | best_d;
			int d = best_d, elongation = 0;
			
{
#line 388 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	for (int j=0; j<set_size; j++) enlarged[j] = cuboid_number[j];
	int variations[MAX_LCON_SET_SIZE], no_vars;
	
{
#line 400 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	no_vars = 0;
	for (int j=0; j<set_size; j++) if ((cuboid_number[j] < 0) || (j == i)) {
		lcon_ti A = set[i], B = set[j];
		if (Lcon__same_but_for_value_on_axis(d, A, B))
			variations[no_vars++] = Lcon__get_value_on_axis(d, B);
	}

}
#line 390 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;
	int allow = TRUE;
	
{
#line 414 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	for (int k=0; k<set_size; k++) if (cuboid_number[k] == cuboid) {
		for (int vc=0; vc<no_vars; vc++) {
			int v = variations[vc], found = FALSE;
			for (int j=0; j<set_size; j++) if ((cuboid_number[j] < 0) || (j == k)) {
				lcon_ti A = set[k], B = set[j];
				if ((Lcon__same_but_for_value_on_axis(d, A, B)) &&
					(v == Lcon__get_value_on_axis(d, B))) {
					if (enlarged[j] == -1) {
						enlarged[j] = cuboid; elongation++;
					}
					found = TRUE;
				}
			}
			if (found == FALSE) allow = FALSE;
		}
	}

}
#line 392 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;
	if (allow == FALSE) elongation = 0;

}
#line 372 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;
			for (int j=0; j<set_size; j++) cuboid_number[j] = enlarged[j];
		}
	} while (max_elongation > 0);

}
#line 351 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;
	
{
#line 437 "services/inflections-module/Chapter 3/Linguistic Constants.w"
	int unelongated_sides = desiderata;
	for (int d=1; d<128; d=d*2) {
		if (elongated_sides & d) {
			unelongated_sides = unelongated_sides - d;
			WRITE(" ");
			int values[MAX_LCON_SET_SIZE];
			for (int j=0, vc=0, terms=0; j<set_size; j++) if (cuboid_number[j] == cuboid) {
				int v = Lcon__get_value_on_axis(d, set[j]);
				int already_listed = FALSE;
				for (int x=0; x<vc; x++) if (v == values[x]) already_listed = TRUE;
				if (already_listed == FALSE) {
					if (terms++ > 0) WRITE("/");
					Lcon__write_value_on_axis(OUT, d, v);
					values[vc++] = v;
				}
			}
		}
	}
	Lcon__write(OUT, set[i], unelongated_sides);

}
#line 352 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;

}
#line 337 "services/inflections-module/Chapter 3/Linguistic Constants.w"
;
	}
}

#line 33 "services/inflections-module/Chapter 3/Lexical Clusters.w"
lexical_cluster *Clusters__new(void) {
	lexical_cluster *forms = CREATE(lexical_cluster);
	forms->listed = NEW_LINKED_LIST(individual_form);
	return forms;
}

#line 42 "services/inflections-module/Chapter 3/Lexical Clusters.w"
individual_form *Clusters__add_one(lexical_cluster *forms, wording W,
	NATURAL_LANGUAGE_WORDS_TYPE *nl, int gender, int number) {
	nl = DefaultLanguage__get(nl);
	individual_form *in = CREATE(individual_form);
	in->declined = Declensions__of_noun(W, nl, gender, number);
	ADD_TO_LINKED_LIST(in, individual_form, forms->listed);
	return in;
}

#line 51 "services/inflections-module/Chapter 3/Lexical Clusters.w"
linked_list *Clusters__add(lexical_cluster *forms, wording W,
	NATURAL_LANGUAGE_WORDS_TYPE *nl, int gender, int number, int pluralise) {
	linked_list *L = NEW_LINKED_LIST(individual_form);
	individual_form *in = Clusters__add_one(forms, W, nl, gender, number);
	ADD_TO_LINKED_LIST(in, individual_form, L);
	if ((pluralise) && (number == SINGULAR_NUMBER)) 
{
#line 67 "services/inflections-module/Chapter 3/Lexical Clusters.w"
	plural_dictionary_entry *pde = NULL;
	int k = 0;
	do {
		k++;
		wording PW = EMPTY_WORDING;
		pde = Pluralisation__make(W, &PW, pde, nl);
		if (Wordings__nonempty(PW)) {
			LOGIF(CONSTRUCTED_PLURALS, "(%d) Plural of <%W>: <%W>\n", k, W, PW);
			individual_form *in = Clusters__add_one(forms, PW, nl, gender, PLURAL_NUMBER);
			ADD_TO_LINKED_LIST(in, individual_form, L);
		}
	} while (pde);

}
#line 56 "services/inflections-module/Chapter 3/Lexical Clusters.w"
;
	return L;
}

#line 85 "services/inflections-module/Chapter 3/Lexical Clusters.w"
void Clusters__add_with_agreements(lexical_cluster *cl, wording W,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	nl = DefaultLanguage__get(nl);
	if (nl == DefaultLanguage__get(NULL))
		Clusters__add(cl, W, nl, NEUTER_GENDER, SINGULAR_NUMBER, FALSE);
	else
		for (int form_number = 0; form_number < NO_KNOWN_NUMBERS; form_number++)
			for (int form_gender = 1; form_gender < NO_KNOWN_GENDERS; form_gender++)
				
{
#line 100 "services/inflections-module/Chapter 3/Lexical Clusters.w"
	nonterminal *step1 = NULL, *step2 = NULL;
	switch (form_number) {
		case SINGULAR_NUMBER:
			switch (form_number) {
				case NEUTER_GENDER:
					break;
				case MASCULINE_GENDER:
					step1 = adjective_to_masculine_singular_NTM; break;
				case FEMININE_GENDER:
					step1 = adjective_to_feminine_singular_NTM; break;
			}
			break;
		case PLURAL_NUMBER:
			switch (form_number) {
				case NEUTER_GENDER:
					step1 = adjective_to_plural_NTM; break;
				case MASCULINE_GENDER:
					step1 = adjective_to_masculine_singular_NTM;
					step2 = adjective_to_masculine_plural_NTM; break;
				case FEMININE_GENDER:
					step1 = adjective_to_feminine_singular_NTM;
					step2 = adjective_to_feminine_plural_NTM; break;
			}
			break;
	}
	wording FW = EMPTY_WORDING;
	
{
#line 133 "services/inflections-module/Chapter 3/Lexical Clusters.w"
	word_assemblage wa = WordAssemblages__from_wording(W);
	if (step1)
		wa = Inflect__first_word(wa,
			PreformUtilities__define_trie(step1, TRIE_END,
				DefaultLanguage__get(nl)));
	if (step2)
		wa = Inflect__first_word(wa,
			PreformUtilities__define_trie(step2, TRIE_END,
				DefaultLanguage__get(nl)));
	FW = WordAssemblages__to_wording(&wa);

}
#line 126 "services/inflections-module/Chapter 3/Lexical Clusters.w"
;
	Clusters__add(cl, FW, nl, form_gender, form_number, FALSE);

}
#line 93 "services/inflections-module/Chapter 3/Lexical Clusters.w"
;
}

#line 152 "services/inflections-module/Chapter 3/Lexical Clusters.w"
void Clusters__set_plural_in_language(lexical_cluster *cl, wording W,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	individual_form *in;
	LOOP_OVER_LINKED_LIST(in, individual_form, cl->listed)
		if (Clusters__get_number_of_form(in) == PLURAL_NUMBER) {
			in->declined = Declensions__of_noun(W, nl, NEUTER_GENDER, PLURAL_NUMBER);
			return;
		}
	Clusters__add(cl, W, NULL, NEUTER_GENDER, PLURAL_NUMBER, FALSE);
}

#line 171 "services/inflections-module/Chapter 3/Lexical Clusters.w"
wording Clusters__get_form(lexical_cluster *cl, int plural_flag) {
	int number_sought = SINGULAR_NUMBER;
	if (plural_flag) number_sought = PLURAL_NUMBER;
	individual_form *in;
	LOOP_OVER_LINKED_LIST(in, individual_form, cl->listed)
		if (Clusters__get_number_of_form(in) == number_sought)
			return Clusters__get_nominative_of_form(in);
	return EMPTY_WORDING;
}

#line 185 "services/inflections-module/Chapter 3/Lexical Clusters.w"
wording Clusters__get_form_in_language(lexical_cluster *cl, int plural_flag,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	int number_sought = SINGULAR_NUMBER;
	if (plural_flag) number_sought = PLURAL_NUMBER;
	individual_form *in;
	LOOP_OVER_LINKED_LIST(in, individual_form, cl->listed)
		if ((Clusters__get_number_of_form(in) == number_sought) &&
			(Clusters__language_of_form(in) == nl))
			return Clusters__get_nominative_of_form(in);
	return Clusters__get_form(cl, plural_flag);
}

#line 200 "services/inflections-module/Chapter 3/Lexical Clusters.w"
wording Clusters__get_form_general(lexical_cluster *cl,
	NATURAL_LANGUAGE_WORDS_TYPE *nl, int number_sought, int gender_sought) {
	individual_form *in;
	LOOP_OVER_LINKED_LIST(in, individual_form, cl->listed)
		if (((number_sought == -1) || (number_sought == Clusters__get_number_of_form(in))) &&
			((gender_sought == -1) || (gender_sought == Clusters__get_gender_of_form(in))) &&
			(Clusters__language_of_form(in) == nl))
			return Clusters__get_nominative_of_form(in);
	return EMPTY_WORDING;
}

#line 211 "services/inflections-module/Chapter 3/Lexical Clusters.w"
NATURAL_LANGUAGE_WORDS_TYPE *Clusters__language_of_form(individual_form *in) {
	return in->declined.within_language;
}

#line 218 "services/inflections-module/Chapter 3/Lexical Clusters.w"
wording Clusters__get_nominative_of_form(individual_form *in) {
	return Declensions__in_case(&(in->declined), NOMINATIVE_CASE);
}

#line 222 "services/inflections-module/Chapter 3/Lexical Clusters.w"
lcon_ti Clusters__get_lcon_of_form(individual_form *in) {
	return in->declined.lcon_cased[NOMINATIVE_CASE];
}

#line 226 "services/inflections-module/Chapter 3/Lexical Clusters.w"
int Clusters__get_number_of_form(individual_form *in) {
	return Lcon__get_number(in->declined.lcon_cased[NOMINATIVE_CASE]);
}

#line 230 "services/inflections-module/Chapter 3/Lexical Clusters.w"
int Clusters__get_gender_of_form(individual_form *in) {
	return Lcon__get_gender(in->declined.lcon_cased[NOMINATIVE_CASE]);
}

#line 27 "services/inflections-module/Chapter 3/Declensions.w"
int Declensions__no_cases(NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	nonterminal *nt = grammatical_case_names_NTM;
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		if ((pl->definition_language == NULL) || (pl->definition_language == nl)) {
			int c = 0;
			for (production *pr = pl->first_pr; pr; pr = pr->next_pr) c++;
			if (c >= MAX_GRAMMATICAL_CASES)
				Declensions__error(nt, nl, TL_IS_5022);
			return c;
		}
	}
	Declensions__error(nt, nl, TL_IS_5023);
	return -1;
}

#line 45 "services/inflections-module/Chapter 3/Declensions.w"
void Declensions__writer(OUTPUT_STREAM, declension *D, declension *AD) {
	nonterminal *nt = grammatical_case_names_NTM;
	int nc = Declensions__no_cases(D->within_language);
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		if ((pl->definition_language == NULL) ||
			(pl->definition_language == D->within_language)) {
			int c = 0;
			for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
				if ((pr->first_pt == NULL) ||
					(pr->first_pt->ptoken_category != FIXED_WORD_PTC) ||
					(pr->first_pt->next_pt != NULL))
					Declensions__error(nt, D->within_language, TL_IS_5024);
				if (c > 0) WRITE(", ");
				WRITE("%w: %W %W", Vocabulary__get_exemplar(pr->first_pt->ve_pt, TRUE),
					AD->wording_cased[c], D->wording_cased[c]);
				c++;
				if (c >= nc) break;
			}
			WRITE("\n");
			return;
		}
	}
	Declensions__error(nt, D->within_language, TL_IS_5025);
}

#line 73 "services/inflections-module/Chapter 3/Declensions.w"
wording Declensions__in_case(declension *D, int c) {
	if ((c < 0) || (c >= Declensions__no_cases(D->within_language)))
		internal_error("case out of range");
	return D->wording_cased[c];
}

#line 83 "services/inflections-module/Chapter 3/Declensions.w"
declension Declensions__of_noun(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl,
	int gen, int num) {
	nl = DefaultLanguage__get(nl);
	declension D = Declensions__decline_inner(W, nl, gen, num, noun_declension_NTM);
	
{
#line 103 "services/inflections-module/Chapter 3/Declensions.w"
	for (int c = 0; c < Declensions__no_cases(nl); c++)
		LOOP_THROUGH_WORDING(i, D.wording_cased[c])
			Lexer__set_word_location(i, Lexer__word_location(Wordings__first_wn(W)));

}
#line 87 "services/inflections-module/Chapter 3/Declensions.w"
;
	return D;
}

#line 91 "services/inflections-module/Chapter 3/Declensions.w"
declension Declensions__of_article(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl,
	int gen, int num) {
	nl = DefaultLanguage__get(nl);
	declension D = Declensions__decline_inner(W, nl, gen, num, article_declension_NTM);
	
{
#line 103 "services/inflections-module/Chapter 3/Declensions.w"
	for (int c = 0; c < Declensions__no_cases(nl); c++)
		LOOP_THROUGH_WORDING(i, D.wording_cased[c])
			Lexer__set_word_location(i, Lexer__word_location(Wordings__first_wn(W)));

}
#line 95 "services/inflections-module/Chapter 3/Declensions.w"
;
	return D;
}

#line 111 "services/inflections-module/Chapter 3/Declensions.w"
declension Declensions__decline_inner(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl,
	int gen, int num, nonterminal *nt) {
	nl = DefaultLanguage__get(nl);
	declension D;
	D.within_language = nl;
	int count = 0;
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		if ((pl->definition_language == NULL) || (pl->definition_language == nl)) {
			count++;
			for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
				if ((pr->first_pt == NULL) ||
					(pr->first_pt->ptoken_category != FIXED_WORD_PTC) ||
					(pr->first_pt->next_pt == NULL) ||
					(pr->first_pt->next_pt->ptoken_category != NONTERMINAL_PTC))
					Declensions__error(nt, nl, TL_IS_5026);
				inchar32_t *gender_letter = Vocabulary__get_exemplar(pr->first_pt->ve_pt, FALSE);
				if ((gender_letter[0] == '*') ||
					((gender_letter[0] == 'm') && (gen == MASCULINE_GENDER)) ||
					((gender_letter[0] == 'f') && (gen == FEMININE_GENDER)) ||
					((gender_letter[0] == 'n') && (gen == NEUTER_GENDER)))
					
{
#line 143 "services/inflections-module/Chapter 3/Declensions.w"
	int found = FALSE;
	nonterminal *gnt = pr->first_pt->next_pt->nt_pt;
	if (pr->first_pt->next_pt->next_pt == NULL) {
		D = Declensions__decline_from_irregulars(W, nl, gnt, gen, num, &found);
	} else {
		if ((pr->first_pt->next_pt->next_pt->ptoken_category != NONTERMINAL_PTC) ||
			(pr->first_pt->next_pt->next_pt->next_pt != NULL))
			Declensions__error(nt, nl, TL_IS_5029);
		nonterminal *tnt = pr->first_pt->next_pt->next_pt->nt_pt;
		D = Declensions__decline_from_groups(W, nl, gnt, tnt, gen, num, &found);
	}
	if (found) return D;

}
#line 131 "services/inflections-module/Chapter 3/Declensions.w"
;
			}
		}
	}
	if (count == 0) Declensions__error(nt, nl,
		TL_IS_5027);
	else Declensions__error(nt, nl,
		TL_IS_5028);
	return D;
}

#line 159 "services/inflections-module/Chapter 3/Declensions.w"
declension Declensions__decline_from_irregulars(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl,
	nonterminal *gnt, int gen, int num, int *found) {
	*found = FALSE;
	declension D;
	D.within_language = nl;
	if (Wordings__length(W) == 1)
		for (production_list *pl = gnt->first_pl; pl; pl = pl->next_pl)
			if ((pl->definition_language == NULL) || (pl->definition_language == nl))
				for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
					vocabulary_entry *stem = pr->first_pt->ve_pt;
					if (stem == Lexer__word(Wordings__first_wn(W))) {
						*found = TRUE;
						int c = 0, nc = Declensions__no_cases(nl);
						for (ptoken *pt = pr->first_pt->next_pt; pt; pt = pt->next_pt) {
							if (pt->ptoken_category != FIXED_WORD_PTC)
								Declensions__error(gnt, nl,
									TL_IS_5030);
							if (((num == SINGULAR_NUMBER) && (c < nc)) || ((num == PLURAL_NUMBER) && (c >= nc))) {
								TEMPORARY_TEXT(stem)
								TEMPORARY_TEXT(result)
								WRITE_TO(stem, "%W", W);
								Inflect__follow_suffix_instruction(result, stem,
									Vocabulary__get_exemplar(pt->ve_pt, TRUE));
								D.wording_cased[c%nc] = Feeds__feed_text(result);
								D.lcon_cased[c%nc] = Declensions__lcon(gen, num, c%nc);
								DISCARD_TEXT(stem)
								DISCARD_TEXT(result)
							}
							c++;
						}
						if (c < 2*nc) Declensions__error(gnt, nl,
							TL_IS_5031);
						if (c > 2*nc) Declensions__error(gnt, nl,
							TL_IS_5032);
						return D;
					}
				}
	return D;
}

#line 202 "services/inflections-module/Chapter 3/Declensions.w"
declension Declensions__decline_from_groups(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl,
	nonterminal *gnt, nonterminal *nt, int gen, int num, int *found) {
	declension D;
	D.within_language = nl;
	TEMPORARY_TEXT(from)
	WRITE_TO(from, "%+W", W);
	match_avinue *group_trie = PreformUtilities__define_trie(gnt, TRIE_END,
		DefaultLanguage__get(nl));
	inchar32_t *result = Tries__search_avinue(group_trie, from);
	DISCARD_TEXT(from)
	if (result == NULL) {
		*found = FALSE;
	} else {
		*found = TRUE;
		int group;
		
{
#line 234 "services/inflections-module/Chapter 3/Declensions.w"
	group = (int) (result[0] - '0');
	if ((group <= 0) || (group > 9))
		Declensions__error(nt, nl, TL_IS_5035);
	if (result[1]) {
		int u = (int) (result[1] - '0');
		if ((u < 0) || (u > 9))
			Declensions__error(nt, nl, TL_IS_5036);
		group = group*10 + u;
		if (result[2])
			Declensions__error(nt, nl, TL_IS_5037);
	}

}
#line 217 "services/inflections-module/Chapter 3/Declensions.w"
;
		for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl)
			if ((pl->definition_language == NULL) || (pl->definition_language == nl))
				for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
					if ((pr->first_pt == NULL) ||
						(pr->first_pt->ptoken_category != NONTERMINAL_PTC) ||
						(pr->first_pt->next_pt != NULL))
						Declensions__error(nt, nl, TL_IS_5033);
					if (--group == 0)
						return Declensions__decline_from(W, nl, pr->first_pt->nt_pt, gen, num);
				}
		Declensions__error(nt, nl, TL_IS_5034);
	}
	return D;
}

#line 251 "services/inflections-module/Chapter 3/Declensions.w"
declension Declensions__decline_from(wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl,
	nonterminal *nt, int gen, int num) {
	int c = 0, nc = Declensions__no_cases(nl);
	declension D;
	D.within_language = nl;
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		if ((pl->definition_language == NULL) || (pl->definition_language == nl)) {
			for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
				if ((pr->first_pt == NULL) ||
					(pr->first_pt->ptoken_category != FIXED_WORD_PTC) ||
					(pr->first_pt->next_pt != NULL))
					Declensions__error(nt, nl, TL_IS_5038);
				if (((c < nc) && (num == SINGULAR_NUMBER)) || ((c >= nc) && (num == PLURAL_NUMBER))) {
					TEMPORARY_TEXT(stem)
					TEMPORARY_TEXT(result)
					WRITE_TO(stem, "%+W", W);
					Inflect__follow_suffix_instruction(result, stem,
						Vocabulary__get_exemplar(pr->first_pt->ve_pt, TRUE));
					D.wording_cased[c%nc] = Feeds__feed_text(result);
					D.lcon_cased[c%nc] = Declensions__lcon(gen, num, c%nc);
					DISCARD_TEXT(stem)
					DISCARD_TEXT(result)
				}
				c++;
			}
			if (c < 2*nc) Declensions__error(nt, nl, TL_IS_5039);
			if (c > 2*nc) Declensions__error(nt, nl, TL_IS_5040);
			return D;
		}
	}
	Declensions__error(nt, nl, TL_IS_5041);
	return D;
}

#line 288 "services/inflections-module/Chapter 3/Declensions.w"
lcon_ti Declensions__lcon(int gen, int num, int c) {
	lcon_ti l = Lcon__base();
	l = Lcon__set_number(l, num);
	l = Lcon__set_gender(l, gen);
	l = Lcon__set_case(l, c);
	return l;
}

#line 299 "services/inflections-module/Chapter 3/Declensions.w"
void Declensions__error(nonterminal *nt, NATURAL_LANGUAGE_WORDS_TYPE *nl, text_stream *err) {
	#ifdef PREFORM_ERROR_INFLECTIONS_CALLBACK
	PREFORM_ERROR_INFLECTIONS_CALLBACK(nt, nl, err);
	#endif
	#ifndef PREFORM_ERROR_INFLECTIONS_CALLBACK
	WRITE_TO(STDERR, "Declension error in Preform syntax ");
	if (nt) WRITE_TO(STDERR, "in the nonterminal '%V'", nt->nonterminal_id);
	WRITE_TO(STDERR, ": %S\n", err);
	internal_error("halted with Preform syntax error");
	#endif
}

#line 39 "services/inflections-module/Chapter 3/Verb Conjugation.w"
verb_conjugation *Conjugation__find_by_infinitive(word_assemblage infinitive) {
	verb_conjugation *vc;
	LOOP_OVER(vc, verb_conjugation)
		if (WordAssemblages__eq(&infinitive, &(vc->infinitive)))
			return vc;
	return NULL;
}

#line 50 "services/inflections-module/Chapter 3/Verb Conjugation.w"
verb_conjugation *Conjugation__find_prior(verb_conjugation *nvc) {
	if (nvc == NULL) return NULL;
	verb_conjugation *vc;
	LOOP_OVER(vc, verb_conjugation)
		if ((vc != nvc) && (Conjugation__eq(nvc, vc)))
			return vc;
	return NULL;
}

#line 62 "services/inflections-module/Chapter 3/Verb Conjugation.w"
int Conjugation__eq(verb_conjugation *nvc, verb_conjugation *vc) {
	if ((WordAssemblages__eq(&(nvc->infinitive), &(vc->infinitive))) &&
		(WordAssemblages__eq(&(nvc->past_participle), &(vc->past_participle))) &&
		(WordAssemblages__eq(&(nvc->present_participle), &(vc->present_participle)))) {
		for (int i=0; i<NO_KNOWN_VOICES; i++) {
			verb_tabulation *nvt = &(nvc->tabulations[i]);
			verb_tabulation *vt = &(vc->tabulations[i]);
			if (WordAssemblages__eq(
				&(nvt->to_be_auxiliary), &(vt->to_be_auxiliary)) == FALSE) return FALSE;
			for (int t=0; t<NO_KNOWN_TENSES; t++)
				for (int s=0; s<NO_KNOWN_SENSES; s++)
					for (int p=0; p<NO_KNOWN_PERSONS; p++)
						for (int n=0; n<NO_KNOWN_NUMBERS; n++) {
							if (WordAssemblages__eq(
								&(nvt->vc_text[t][s][p][n]), &(vt->vc_text[t][s][p][n])) == FALSE)
								return FALSE;
							if (nvt->modal_auxiliary_usage[t][s][p][n] !=
								vt->modal_auxiliary_usage[t][s][p][n]) return FALSE;
						}
		}
		return TRUE;
	}
	return FALSE;
}

#line 90 "services/inflections-module/Chapter 3/Verb Conjugation.w"
void Conjugation__write(OUTPUT_STREAM, verb_conjugation *vc) {
	WRITE("Infinitive: %A / Present participle: %A / Past participle: %A^",
		&(vc->infinitive), &(vc->present_participle), &(vc->past_participle));
	int voice_count = 2;
	if (WordAssemblages__nonempty(vc->tabulations[PASSIVE_VOICE].to_be_auxiliary))
		voice_count = 1;
	for (int voice=0; voice<voice_count; voice++) {
		for (int sense=0; sense<NO_KNOWN_SENSES; sense++) {
			if (voice == 0) WRITE("Active "); else WRITE("Passive ");
			if (sense == 0) WRITE("positive^"); else WRITE("negative^");
			for (int tense=0; tense<NO_KNOWN_TENSES; tense++) {
				WRITE("Tense %d: ", tense);
				int person = 0;
				for (int n=0; n<NO_KNOWN_NUMBERS; n++)
					for (int p=0; p<NO_KNOWN_PERSONS; p++) {
						word_assemblage *wa;
						if (voice == 0)
							wa = &(vc->tabulations[ACTIVE_VOICE].vc_text[tense][sense][p][n]);
						else
							wa = &(vc->tabulations[PASSIVE_VOICE].vc_text[tense][sense][p][n]);
						if (person++ > 0) WRITE(" / ");
						if (WordAssemblages__nonempty(*wa)) WRITE("%A", wa);
						else WRITE("--");
					}
				WRITE("^");
			}
		}
	}
	if (WordAssemblages__nonempty(vc->tabulations[PASSIVE_VOICE].to_be_auxiliary))
		WRITE("Form passive as to be + %A\n",
			&(vc->tabulations[PASSIVE_VOICE].to_be_auxiliary));
}

#line 135 "services/inflections-module/Chapter 3/Verb Conjugation.w"
verb_conjugation *Conjugation__conjugate(word_assemblage base_text,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	return Conjugation__conjugate_with_overrides(base_text, NULL, 0, nl);
}

#line 140 "services/inflections-module/Chapter 3/Verb Conjugation.w"
verb_conjugation *Conjugation__conjugate_with_overrides(word_assemblage base_text,
	word_assemblage *overrides, int no_overrides, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	nl = DefaultLanguage__get(nl);
	if (WordAssemblages__nonempty(base_text) == FALSE)
		internal_error("No base text for verb conjugation");

	word_assemblage verb_forms[MAX_FORM_TYPES+1];
	
{
#line 158 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	int k;
	for (k=0; k<=MAX_FORM_TYPES; k++) verb_forms[k] = base_text;

}
#line 147 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;

	int n = 1, aux_len = 0, avo_flag = FALSE, niv_flag = FALSE;
	nonterminal *tabulation =
		Conjugation__follow_instructions(verb_forms, &n, &aux_len, &avo_flag, &niv_flag, nl);

	
{
#line 175 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	for (int k=1; k<no_overrides; k++)
		if (WordAssemblages__nonempty(overrides[k]))
			verb_forms[k] = overrides[k];

}
#line 153 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
	
{
#line 180 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	verb_conjugation *vc = CREATE(verb_conjugation);
	#ifdef LINGUISTICS_MODULE
	vc->vc_conjugates = NULL;
	#endif
	vc->infinitive = verb_forms[INFINITIVE_FORM_TYPE];
	vc->present_participle = verb_forms[PRESENT_PARTICIPLE_FORM_TYPE];
	vc->past_participle = verb_forms[PAST_PARTICIPLE_FORM_TYPE];
	vc->defined_in = nl;
	vc->auxiliary_only = avo_flag;
	vc->instance_of_verb = (niv_flag)?FALSE:TRUE;
	#ifdef VC_COMPILATION_INFLECTIONS_CALLBACK
	VC_COMPILATION_INFLECTIONS_CALLBACK(vc);
	#endif

	
{
#line 200 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	vc->tabulations[ACTIVE_VOICE].to_be_auxiliary = WordAssemblages__lit_0();
	vc->tabulations[PASSIVE_VOICE].to_be_auxiliary = WordAssemblages__lit_0();
	for (int t=0; t<NO_KNOWN_TENSES; t++)
		for (int s=0; s<NO_KNOWN_SENSES; s++)
			for (int n=0; n<NO_KNOWN_NUMBERS; n++)
				for (int p=0; p<NO_KNOWN_PERSONS; p++) {
					vc->tabulations[ACTIVE_VOICE].vc_text[t][s][p][n] =
						WordAssemblages__lit_0();
					vc->tabulations[PASSIVE_VOICE].vc_text[t][s][p][n] =
						WordAssemblages__lit_0();
				}

}
#line 194 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
	
{
#line 224 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	production_list *pl;
	for (pl = tabulation->first_pl; pl; pl = pl->next_pl) {
		if (nl == pl->definition_language) {
			for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
				ptoken *selector = pr->first_pt;
				ptoken *line = (selector)?(selector->next_pt):NULL;
				if ((selector) && (selector->ptoken_category == FIXED_WORD_PTC) &&
					(line)) {
					
{
#line 240 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	int active_set = NOT_APPLICABLE, tense_set = -1, sense_set = -1, set_tba = FALSE;
	
{
#line 273 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	vocabulary_entry *ve = selector->ve_pt;
	inchar32_t *p = Vocabulary__get_exemplar(ve, FALSE);
	if (p[0] == 'a') active_set = TRUE;
	if (p[0] == 'p') active_set = FALSE;
	if (active_set == NOT_APPLICABLE)
		Conjugation__error(base_text, tabulation, pr,
			"tabulation row doesn't begin with 'a' or 'p'");
	int at = 1;
	if (Characters__isdigit(p[at])) { tense_set = (int) (p[at++]-'1'); }
	if (p[at] == '+') { sense_set = 0; at++; }
	else if (p[at] == '-') { sense_set = 1; at++; }
	else if ((p[at] == '*') && (tense_set == -1) && (active_set == FALSE)) {
		set_tba = TRUE; at++;
	}
	if (p[at] != 0) {
		LOG("The selector here is: <%w>\n", p);
		Conjugation__error(base_text, tabulation, pr,
			"unrecognised selector in tabulation row");
	}

}
#line 241 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;

	if (set_tba)
		vc->tabulations[PASSIVE_VOICE].to_be_auxiliary =
			Conjugation__merge(line, POSITIVE_SENSE, IS_TENSE, FIRST_PERSON,
				SINGULAR_NUMBER, MAX_FORM_TYPES+1, verb_forms, nl, NULL);

	for (int tense=0; tense<NO_KNOWN_TENSES; tense++)
		for (int sense=0; sense<NO_KNOWN_SENSES; sense++)
			for (int n=0; n<NO_KNOWN_NUMBERS; n++)
				for (int p=0; p<NO_KNOWN_PERSONS; p++) {
					if ((sense_set >= 0) && (sense != sense_set)) continue;
					if ((tense_set >= 0) && (tense != tense_set)) continue;
					if (active_set) 
{
#line 259 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	vc->tabulations[ACTIVE_VOICE].vc_text[tense][sense][p][n] =
		Conjugation__merge(line, sense, tense, p, n, MAX_FORM_TYPES+1, verb_forms, nl,
			&(vc->tabulations[ACTIVE_VOICE].modal_auxiliary_usage[tense][sense][p][n]));

}
#line 254 "services/inflections-module/Chapter 3/Verb Conjugation.w"

					else 
{
#line 264 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	vc->tabulations[PASSIVE_VOICE].vc_text[tense][sense][p][n] =
		Conjugation__merge(line, sense, tense, p, n, MAX_FORM_TYPES+1, verb_forms, nl,
			&(vc->tabulations[PASSIVE_VOICE].modal_auxiliary_usage[tense][sense][p][n]));

}
#line 255 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
				}

}
#line 232 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
				} else Conjugation__error(base_text, tabulation, pr,
					"tabulation row doesn't consist of a selector and then text");
			}
		}
	}

}
#line 195 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;

	return vc;

}
#line 154 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
}

#line 307 "services/inflections-module/Chapter 3/Verb Conjugation.w"
nonterminal *Conjugation__follow_instructions(word_assemblage *verb_forms,
	int *highest_form_written, int *aux_len, int *avo_flag, int *niv_flag,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	nonterminal *instructions_nt = verb_conjugation_instructions_NTM;
	nonterminal *tabulation_nt = NULL, *conjugation_nt = NULL;
	*highest_form_written = 1;
	*aux_len = 0; *avo_flag = FALSE; *niv_flag = FALSE;
	
{
#line 326 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	vocabulary_entry **base_text_words;
	int base_text_word_count;
	WordAssemblages__as_array(&(verb_forms[BASE_FORM_TYPE]), &base_text_words, &base_text_word_count);

	production_list *pl;
	for (pl = instructions_nt->first_pl; pl; pl = pl->next_pl) {
		if (nl == pl->definition_language) {
			production *pr;
			for (pr = pl->first_pr; pr; pr = pr->next_pr) {
				
{
#line 361 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	ptoken *pt, *last = NULL;
	int len = 0, malformed = FALSE;
	for (pt = pr->first_pt; pt; pt = pt->next_pt) { last = pt; len++; }
	if ((len >= 1) && (last->ptoken_category == NONTERMINAL_PTC)) {
		if (conjugation_nt == NULL) { 
			int failed_to_match = FALSE, wildcard_from = -1;
			
{
#line 383 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	int word_count = 0;
	for (pt = pr->first_pt; ((pt) && (pt != last)); pt = pt->next_pt) {
		if (pt->ptoken_category == FIXED_WORD_PTC) {
			if ((word_count < base_text_word_count) &&
				(Conjugation__compare_ve_with_tails(base_text_words[word_count], pt->ve_pt)))
				word_count++;
			else failed_to_match = TRUE;
		} else if (pt->ptoken_category == MULTIPLE_WILDCARD_PTC) {
			wildcard_from = word_count;
			if (base_text_word_count <= word_count)
				failed_to_match = TRUE; 
		} else malformed = TRUE;
	}
	if (wildcard_from == -1) {
		if (word_count != base_text_word_count) failed_to_match = TRUE;
		wildcard_from = 0;
	}

}
#line 367 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
			if (failed_to_match == FALSE) {
				conjugation_nt = last->nt_pt;
				verb_forms[ADJOINT_INFINITIVE_FORM_TYPE] = verb_forms[BASE_FORM_TYPE];
				if (wildcard_from > 0)
					WordAssemblages__truncate(
						&(verb_forms[ADJOINT_INFINITIVE_FORM_TYPE]), wildcard_from);
				*aux_len = wildcard_from;
			}
		}
	} else malformed = TRUE;
	if (malformed)
		Conjugation__error(verb_forms[BASE_FORM_TYPE], verb_conjugation_instructions_NTM, pr,
			"malformed line");

}
#line 335 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
			}
		}
	}

}
#line 314 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
	if (conjugation_nt == NULL)
		Conjugation__error(verb_forms[0], instructions_nt, NULL,
			"the instructions here failed to choose a conjugation");
	
{
#line 406 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	production_list *pl;
	for (pl = conjugation_nt->first_pl; pl; pl = pl->next_pl) {
		if (nl == pl->definition_language) {
			production *pr;
			for (pr = pl->first_pr; pr; pr = pr->next_pr) {
				ptoken *pt;
				int len = 0, malformed = FALSE;
				for (pt = pr->first_pt; pt; pt = pt->next_pt) len++;
				switch (len) {
					case 1:
						if (pr->first_pt->ptoken_category == NONTERMINAL_PTC) {
							if (pr->first_pt->nt_pt == auxiliary_verb_only_NTM)
								*avo_flag = TRUE;
							else if (pr->first_pt->nt_pt == not_instance_of_verb_at_run_time_NTM)
								*niv_flag = TRUE;
							else
								tabulation_nt = pr->first_pt->nt_pt;
						} else malformed = TRUE;
						break;
					case 2:
						
{
#line 446 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	ptoken *number_token = pr->first_pt;
	ptoken *content_token = number_token->next_pt;
	int n = Conjugation__ptoken_to_verb_form_number(number_token);
	if (n >= 0) {
		if (n > *highest_form_written) { *highest_form_written = n; }
		if (content_token->ptoken_category == NONTERMINAL_PTC)
			verb_forms[n] =
				Inflect__first_word(
					verb_forms[BASE_FORM_TYPE],
					PreformUtilities__define_trie(content_token->nt_pt,
						TRIE_END, DefaultLanguage__get(nl)));
		else if (content_token->ptoken_category == FIXED_WORD_PTC)
			verb_forms[n] =
				Conjugation__expand_with_endings(content_token->ve_pt, verb_forms);
		else malformed = TRUE;
	} else malformed = TRUE;

}
#line 426 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
						break;
					default: malformed = TRUE; break;
				}
				if (malformed)
					Conjugation__error(verb_forms[BASE_FORM_TYPE], conjugation_nt, pr,
						"malformed line");
			}
		}
	}

}
#line 318 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
	if (tabulation_nt == NULL)
		Conjugation__error(verb_forms[0], conjugation_nt, NULL,
			"the conjugation here failed to choose a tabulation");
	return tabulation_nt;
}

#line 490 "services/inflections-module/Chapter 3/Verb Conjugation.w"
word_assemblage Conjugation__merge(ptoken *row,
	int sense, int tense, int person, int number, int num_ingredients, word_assemblage *ingredients,
	NATURAL_LANGUAGE_WORDS_TYPE *nl, int *modal_following) {
	if (modal_following) { *modal_following = 0; }
	word_assemblage wa = WordAssemblages__lit_0();
	int verb_form_to_lift = -1;
	ptoken *chunk;
	for (chunk = row; chunk; chunk = chunk->next_pt) {
		
{
#line 610 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	if (chunk->ptoken_category == FIXED_WORD_PTC) {
		inchar32_t *p = Vocabulary__get_exemplar(chunk->ve_pt, TRUE);
		if ((p[0] == '+') && (p[1] == '+') && (Characters__isdigit(p[2])) &&
			(p[3] == 0)) {
			if (modal_following) {
				*modal_following = ((int) p[2]) - ((int) '0');
			}
			continue;
		}
	}

}
#line 498 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
		
{
#line 555 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	int X = Conjugation__ptoken_to_verb_form_number(chunk);
	if ((X >= 0) && (Conjugation__ptoken_as_bracket(chunk->next_pt))) {
		verb_form_to_lift = X;
		continue;
	}

}
#line 499 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
		
{
#line 578 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	if (Conjugation__ptoken_as_bracket(chunk) == 1) {
		chunk = chunk->next_pt; 

		
		int S = -1;
		int T = Conjugation__ptoken_to_tense_indicator(chunk, &S) - 1;
		if (T >= 0) chunk = chunk->next_pt; else T = tense;
		if (S == -1) S = sense;

		
		word_assemblage verb_lifted = WordAssemblages__lit_0();
		while ((chunk) && (Conjugation__ptoken_as_bracket(chunk) != -1)) {
			verb_lifted = WordAssemblages__join(verb_lifted,
				Conjugation__expand_with_endings(chunk->ve_pt, ingredients));
			chunk = chunk->next_pt;
		}

		verb_conjugation *aux = Conjugation__find_by_infinitive(verb_lifted);
		if (aux == NULL) aux = Conjugation__conjugate(verb_lifted, nl);
		if (aux == NULL) internal_error("can't conjugate lifted verb");
		switch (verb_form_to_lift) {
			case 1: wa = WordAssemblages__join(wa, aux->infinitive); break;
			case 2: wa = WordAssemblages__join(wa, aux->present_participle); break;
			case 3: wa = WordAssemblages__join(wa, aux->past_participle); break;
			case -1: wa = WordAssemblages__join(wa,
				aux->tabulations[ACTIVE_VOICE].vc_text[T][S][person][number]); break;
			default: internal_error("only parts 1, 2, 3 can be extracted");
		}
		continue;
	}

}
#line 500 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
		
{
#line 513 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	if (chunk->ptoken_category == FIXED_WORD_PTC) {
		wa = WordAssemblages__join(wa,
			Conjugation__expand_with_endings(chunk->ve_pt, ingredients));
		continue;
	}

}
#line 501 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
		
{
#line 527 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	if (chunk->ptoken_category == NONTERMINAL_PTC) {
		production_list *pl;
		for (pl = chunk->nt_pt->first_pl; pl; pl = pl->next_pl) {
			int N = 0;
			production *pr;
			for (pr = pl->first_pr; pr; pr = pr->next_pr) {
				if (N == number*3 + person)
					wa = WordAssemblages__join(wa,
						Conjugation__merge(pr->first_pt, sense, tense, person, number,
							num_ingredients, ingredients, nl, NULL));
				N++;
			}
		}
		continue;
	}

}
#line 502 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
		internal_error("Error in merge material line");
	}
	return Conjugation__shorten_with_contractions(wa);
}

#line 628 "services/inflections-module/Chapter 3/Verb Conjugation.w"
word_assemblage Conjugation__expand_with_endings(vocabulary_entry *ve,
	word_assemblage *verb_forms) {
	if (ve == NULL) return WordAssemblages__lit_0();

	inchar32_t *p = Vocabulary__get_exemplar(ve, TRUE);
	int i;
	for (i=0; p[i]; i++)
		if ((i>0) && (p[i+1]) && ((p[i] == '+') || (p[i] == '~'))) {
			vocabulary_entry *front =
				Vocabulary__entry_for_partial_text(p, 0, i-1);
			vocabulary_entry *back =
				Vocabulary__entry_for_partial_text(p, i+1, Wide__len(p)-1);
			word_assemblage front_wa = Conjugation__expand_with_endings(front, verb_forms);
			word_assemblage back_wa = Conjugation__expand_with_endings(back, verb_forms);
			TEMPORARY_TEXT(TEMP)
			WRITE_TO(TEMP, "%A", &front_wa);
			if (p[i] == '~') PUT_TO(TEMP, ' ');
			WRITE_TO(TEMP, "%A", &back_wa);
			wording W = Feeds__feed_text(TEMP);
			DISCARD_TEXT(TEMP)
			return WordAssemblages__from_wording(W);
		}

	int X = Conjugation__ve_to_verb_form_number(ve);
	if (X >= 0) return verb_forms[X];

	return WordAssemblages__lit_1(ve);
}

#line 688 "services/inflections-module/Chapter 3/Verb Conjugation.w"
word_assemblage Conjugation__shorten_with_contractions(word_assemblage wa) {
	vocabulary_entry **words;
	int word_count;
	WordAssemblages__as_array(&wa, &words, &word_count);
	int i;
	for (i=0; i<word_count-1; i++) {
		inchar32_t *p = Vocabulary__get_exemplar(words[i], TRUE);
		inchar32_t *q = Vocabulary__get_exemplar(words[i+1], TRUE);
		int j = Wide__len(p)-2;
		if ((j >= 0) && (p[j] == '-') && (p[j+1] == '\'')) {
			TEMPORARY_TEXT(TEMP)
			int contract_this = FALSE;
			
{
#line 726 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	inchar32_t incipit = q[0];
	inchar32_t first = Characters__tolower(Characters__remove_accent(incipit));
	if ((first == 'a') || (first == 'e') || (first == 'i') ||
		(first == 'o') || (first == 'u') || (first == 'y'))
		contract_this = TRUE;

}
#line 700 "services/inflections-module/Chapter 3/Verb Conjugation.w"
;
			if (contract_this) {
				int k;
				for (k=0; k<j-1; k++) { WRITE_TO(TEMP, "%c", p[k]); }
				WRITE_TO(TEMP, "'%w", q);
				wording W = Feeds__feed_text(TEMP);
				words[i] = Lexer__word(Wordings__first_wn(W));
				for (k=i+1; k<word_count; k++) words[k] = words[k+1];
				word_count--;
				WordAssemblages__truncate_to(&wa, word_count);
			} else {
				int k;
				for (k=0; k<j; k++) { WRITE_TO(TEMP, "%c", p[k]); }
				wording W = Feeds__feed_text(TEMP);
				words[i] = Lexer__word(Wordings__first_wn(W));
			}
			DISCARD_TEXT(TEMP)
		}
	}
	return wa;
}

#line 736 "services/inflections-module/Chapter 3/Verb Conjugation.w"
int Conjugation__ptoken_to_verb_form_number(ptoken *pt) {
	if ((pt) && (pt->ptoken_category == FIXED_WORD_PTC))
		return Conjugation__ve_to_verb_form_number(pt->ve_pt);
	return -1;
}

#line 742 "services/inflections-module/Chapter 3/Verb Conjugation.w"
int Conjugation__ve_to_verb_form_number(vocabulary_entry *ve) {
	if (Vocabulary__test_vflags(ve, NUMBER_MC)) {
		int X = Vocabulary__get_literal_number_value(ve);
		if ((X >= 0) && (X < MAX_FORM_TYPES)) return X;
	}
	return -1;
}

#line 754 "services/inflections-module/Chapter 3/Verb Conjugation.w"
int Conjugation__ptoken_to_tense_indicator(ptoken *pt, int *set_sense) {
	if ((pt) && (pt->ptoken_category == FIXED_WORD_PTC)) {
		vocabulary_entry *ve = pt->ve_pt;
		inchar32_t *p = Vocabulary__get_exemplar(ve, FALSE);
		if ((p[0] == 't') && (Characters__isdigit(p[1])) && (p[2] == 0)) {
			int N = (int) (p[1] - '1' + 1);
			if ((N >= 1) && (N <= NO_KNOWN_TENSES)) return N;
		}
		if ((p[0] == 't') && (Characters__isdigit(p[1])) &&
			(p[2] == '+') && (p[3] == 0)) {
			int N = (int) (p[1] - '1' + 1);
			if ((N >= 1) && (N <= NO_KNOWN_TENSES)) {
				*set_sense = 0; return N;
			}
		}
		if ((p[0] == 't') && (Characters__isdigit(p[1])) &&
			(p[2] == '-') && (p[3] == 0)) {
			int N = (int) (p[1] - '1' + 1);
			if ((N >= 1) && (N <= NO_KNOWN_TENSES)) {
				*set_sense = 1; return N;
			}
		}
	}
	return -1;
}

#line 783 "services/inflections-module/Chapter 3/Verb Conjugation.w"
int Conjugation__ptoken_as_bracket(ptoken *pt) {
	if ((pt) && (pt->ptoken_category == FIXED_WORD_PTC)) {
		vocabulary_entry *ve = pt->ve_pt;
		if (ve == OPENBRACKET_V) return 1;
		if (ve == CLOSEBRACKET_V) return -1;
	}
	return 0;
}

#line 796 "services/inflections-module/Chapter 3/Verb Conjugation.w"
int Conjugation__compare_ve_with_tails(vocabulary_entry *ve, vocabulary_entry *pattern) {
	if (ve == pattern) return TRUE;
	inchar32_t *p = Vocabulary__get_exemplar(pattern, FALSE);
	if (p[0] == '-') {
		inchar32_t *q = Vocabulary__get_exemplar(ve, FALSE);
		int i, j = Wide__len(q)-(Wide__len(p)-1);
		for (i=1; p[i]; i++, j++)
			if ((j<0) || (p[i] != q[j]))
				return FALSE;
		return TRUE;
	}
	return FALSE;
}

#line 813 "services/inflections-module/Chapter 3/Verb Conjugation.w"
void Conjugation__error(word_assemblage base_text, nonterminal *nt,
	production *pr, char *message) {
	PreformUtilities__error(base_text, nt, pr, message);
	exit(1);
}

#line 826 "services/inflections-module/Chapter 3/Verb Conjugation.w"
void Conjugation__test(OUTPUT_STREAM, wording W, NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	verb_conjugation *vc = Conjugation__conjugate(
		WordAssemblages__from_wording(W), nl);
	if (vc == NULL) { WRITE("Failed test\n"); return; }
	Conjugation__write(OUT, vc);
	DESTROY(vc, verb_conjugation);
}

#line 838 "services/inflections-module/Chapter 3/Verb Conjugation.w"
void Conjugation__test_participle(OUTPUT_STREAM, wording W) {
	verb_conjugation *vc = Conjugation__conjugate(
		WordAssemblages__from_wording(W), DefaultLanguage__get(NULL));
	if (vc == NULL) { WRITE("Failed test\n"); return; }
	Conjugation__write_participle(OUT, vc);
	DESTROY(vc, verb_conjugation);
}

#line 846 "services/inflections-module/Chapter 3/Verb Conjugation.w"
void Conjugation__write_participle(OUTPUT_STREAM, verb_conjugation *vc) {
	WRITE("To %A: he is %A; it was %A.\n",
		&(vc->infinitive), &(vc->present_participle), &(vc->past_participle));
}

#line 851 "services/inflections-module/Chapter 3/Verb Conjugation.w"
int auxiliary_verb_only_NTMR(wording W, int *X, void **XP) {

#line 856 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	return FALSE;;
}

#line 859 "services/inflections-module/Chapter 3/Verb Conjugation.w"
int not_instance_of_verb_at_run_time_NTMR(wording W, int *X, void **XP) {

#line 860 "services/inflections-module/Chapter 3/Verb Conjugation.w"
	return FALSE;;
}

#line 8 "services/inflections-module/Chapter 4/Default Language.w"
NATURAL_LANGUAGE_WORDS_TYPE *default_language_for_linguistics = NULL;

#line 10 "services/inflections-module/Chapter 4/Default Language.w"
void DefaultLanguage__set(NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	default_language_for_linguistics = nl;
}

#line 14 "services/inflections-module/Chapter 4/Default Language.w"
NATURAL_LANGUAGE_WORDS_TYPE *DefaultLanguage__get(NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	if (nl) return nl;
	return default_language_for_linguistics;
}

#line 19 "services/inflections-module/Chapter 4/Default Language.w"
int singular_noun_to_its_indefinite_article_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 28 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_indef_a_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 40 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_indef_b_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 109 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_indef_c_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 168 "services/inflections-module/Chapter 4/Default Language.w"
int singular_noun_to_its_plural_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 182 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_plural_uninflected_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 238 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_plural_pronouns_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 266 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_plural_irregular_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 285 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_plural_irregular_inflections_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 303 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_plural_assimilated_classical_inflections_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 333 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_plural_irregular_o_suffixes_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 371 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_plural_regular_inflections_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 456 "services/inflections-module/Chapter 4/Default Language.w"
int en_trie_plural_append_s_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 463 "services/inflections-module/Chapter 4/Default Language.w"
int verb_conjugation_instructions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 494 "services/inflections-module/Chapter 4/Default Language.w"
int to_have_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 505 "services/inflections-module/Chapter 4/Default Language.w"
int to_have_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 515 "services/inflections-module/Chapter 4/Default Language.w"
int to_have_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 522 "services/inflections-module/Chapter 4/Default Language.w"
int to_do_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 832 "services/inflections-module/Chapter 4/English Inflections.w"
int to_do_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 843 "services/inflections-module/Chapter 4/English Inflections.w"
int to_do_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 850 "services/inflections-module/Chapter 4/English Inflections.w"
int regular_verb_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 861 "services/inflections-module/Chapter 4/English Inflections.w"
int regular_verb_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 876 "services/inflections-module/Chapter 4/English Inflections.w"
int regular_verb_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 883 "services/inflections-module/Chapter 4/English Inflections.w"
int to_be_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 915 "services/inflections-module/Chapter 4/English Inflections.w"
int to_be_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 925 "services/inflections-module/Chapter 4/English Inflections.w"
int to_be_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 928 "services/inflections-module/Chapter 4/English Inflections.w"
int to_be_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 935 "services/inflections-module/Chapter 4/English Inflections.w"
int to_be_able_to_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 955 "services/inflections-module/Chapter 4/English Inflections.w"
int to_be_able_to_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 969 "services/inflections-module/Chapter 4/English Inflections.w"
int to_be_able_to_auxiliary_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 998 "services/inflections-module/Chapter 4/English Inflections.w"
int to_be_able_to_auxiliary_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1006 "services/inflections-module/Chapter 4/English Inflections.w"
int modal_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1013 "services/inflections-module/Chapter 4/English Inflections.w"
int modal_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1029 "services/inflections-module/Chapter 4/English Inflections.w"
int contracted_to_be_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1058 "services/inflections-module/Chapter 4/English Inflections.w"
int contracted_to_be_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1070 "services/inflections-module/Chapter 4/English Inflections.w"
int contracted_to_be_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1073 "services/inflections-module/Chapter 4/English Inflections.w"
int contracted_to_be_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1076 "services/inflections-module/Chapter 4/English Inflections.w"
int contracted_to_be_past_negated_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1083 "services/inflections-module/Chapter 4/English Inflections.w"
int contracted_to_have_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1102 "services/inflections-module/Chapter 4/English Inflections.w"
int contracted_to_have_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1114 "services/inflections-module/Chapter 4/English Inflections.w"
int contracted_to_have_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1121 "services/inflections-module/Chapter 4/English Inflections.w"
int arent_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1136 "services/inflections-module/Chapter 4/English Inflections.w"
int arent_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1143 "services/inflections-module/Chapter 4/English Inflections.w"
int arent_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1146 "services/inflections-module/Chapter 4/English Inflections.w"
int arent_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1149 "services/inflections-module/Chapter 4/English Inflections.w"
int arent_perfect_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1156 "services/inflections-module/Chapter 4/English Inflections.w"
int informal_negated_modal_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1170 "services/inflections-module/Chapter 4/English Inflections.w"
int informal_negated_modal_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1177 "services/inflections-module/Chapter 4/English Inflections.w"
int informal_negated_modal_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1184 "services/inflections-module/Chapter 4/English Inflections.w"
int cant_modal_conjugation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1189 "services/inflections-module/Chapter 4/English Inflections.w"
int cant_modal_tabulation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1200 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_modal_contracted_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1217 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_modal_contracted_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1229 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_modal_contracted_future_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1245 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_present_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1256 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_irregular_present_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1447 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_irregular_compound_present_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1467 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_regular_a_present_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1518 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_regular_b_present_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1567 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_regular_c_present_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1575 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_past_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1583 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_irregular_past_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1740 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_present_verb_form_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1747 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_irregular_third_person_present_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1756 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1766 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_irregular_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2310 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_irregular_compound_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2326 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_regular_a_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2373 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_regular_b_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2378 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_regular_c_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2387 "services/inflections-module/Chapter 4/English Inflections.w"
int pasturise_participle_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2410 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_pasturise_exceptions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2875 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_pasturise_regular_y_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2881 "services/inflections-module/Chapter 4/English Inflections.w"
int en_trie_pasturise_regular_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2888 "services/inflections-module/Chapter 4/English Inflections.w"
int adjective_to_plural_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2892 "services/inflections-module/Chapter 4/English Inflections.w"
int adjective_to_masculine_singular_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2895 "services/inflections-module/Chapter 4/English Inflections.w"
int adjective_to_feminine_singular_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2898 "services/inflections-module/Chapter 4/English Inflections.w"
int adjective_to_masculine_plural_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2901 "services/inflections-module/Chapter 4/English Inflections.w"
int adjective_to_feminine_plural_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2908 "services/inflections-module/Chapter 4/English Inflections.w"
int adjective_to_comparative_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2923 "services/inflections-module/Chapter 4/English Inflections.w"
int adjective_to_superlative_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2938 "services/inflections-module/Chapter 4/English Inflections.w"
int adjective_to_quiddity_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2947 "services/inflections-module/Chapter 4/English Inflections.w"
int grammatical_case_names_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2961 "services/inflections-module/Chapter 4/English Inflections.w"
int noun_declension_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2968 "services/inflections-module/Chapter 4/English Inflections.w"
int en_noun_declension_group_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2970 "services/inflections-module/Chapter 4/English Inflections.w"
int en_noun_declension_tables_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2977 "services/inflections-module/Chapter 4/English Inflections.w"
int en_noun_declension_uninflected_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2985 "services/inflections-module/Chapter 4/English Inflections.w"
int article_declension_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 2988 "services/inflections-module/Chapter 4/English Inflections.w"
int en_article_declension_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}
