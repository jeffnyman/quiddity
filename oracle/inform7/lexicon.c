/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 17 "services/lexicon-module/Chapter 1/Lexicon Module.w"
void LexiconModule__start(void) {
	Log__declare_aspect(EXCERPT_MEANINGS_DA, U"excerpt meanings", FALSE, FALSE);
	Log__declare_aspect(EXCERPT_PARSING_DA, U"excerpt parsing", FALSE, FALSE);
	Writers__register_logger('M', ExcerptMeanings__log);
	
{
#line 37 "services/lexicon-module/Chapter 1/Lexicon Module.w"
	Annotations__declare_type(meaning_ANNOT, LexiconModule__write_meaning_ANNOT);

}
#line 21 "services/lexicon-module/Chapter 1/Lexicon Module.w"
;
}
void LexiconModule__end(void) {
}

#line 34 "services/lexicon-module/Chapter 1/Lexicon Module.w"
MAKE_ANNOTATION_FUNCTIONS(meaning, excerpt_meaning)

#line 40 "services/lexicon-module/Chapter 1/Lexicon Module.w"
void LexiconModule__write_meaning_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_meaning(p)) {
		WRITE(" {meaning: ");
		ExcerptMeanings__log(OUT, Node__get_meaning(p));
		WRITE("}");
	}
}

#line 8 "services/lexicon-module/Chapter 1/Lexicon.w"
excerpt_meaning *Lexicon__register(
	unsigned int meaning_code, wording W, general_pointer data) {
	if (Wordings__empty(W)) internal_error("tried to register empty excerpt meaning");
	return ExcerptMeanings__register(meaning_code, W, data);
}

#line 18 "services/lexicon-module/Chapter 1/Lexicon.w"
general_pointer Lexicon__get_data(excerpt_meaning *em) {
	return em->data;
}

#line 44 "services/lexicon-module/Chapter 1/Lexicon.w"
parse_node *Lexicon__retrieve(unsigned int mc_bitmap, wording W) {
	if (mc_bitmap == NOUN_MC + EXACT_NOUN_MC) {
		parse_node *p = FromLexicon__parse(EXACT_NOUN_MC, W);
		if (p) return p;
		return FromLexicon__parse(NOUN_MC, W);
	} else {
		return FromLexicon__parse(mc_bitmap, W);
	}
}

#line 54 "services/lexicon-module/Chapter 1/Lexicon.w"
int lexicon_in_maximal_mode = FALSE;
parse_node *Lexicon__retrieve_longest_initial_segment(unsigned int mc_bitmap,
	wording W) {
	int s = lexicon_in_maximal_mode;
	lexicon_in_maximal_mode = TRUE;
	parse_node *p = FromLexicon__parse(mc_bitmap, W);
	lexicon_in_maximal_mode = s;
	return p;
}

#line 68 "services/lexicon-module/Chapter 1/Lexicon.w"
int Lexicon__wording_hash(wording W) {
	return ExcerptMeanings__hash_code(W);
}

#line 80 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
vocabulary_lexicon_data ExcerptMeanings__new_vocabulary_attachment(vocabulary_entry *ve) {
	#ifdef KINDS_MODULE
	if (Kinds__Textual__parse_variable(ve)) ve->flags |= KIND_FAST_MC;
	#endif
	if ((ve->flags) & NUMBER_MC) Cardinals__mark_as_cardinal(ve);
	if ((ve->flags) & ORDINAL_MC) Cardinals__mark_as_ordinal(ve);

	vocabulary_lexicon_data ld;
	ld.start_list = NULL; ld.end_list = NULL; ld.middle_list = NULL;
	ld.subset_list = NULL; ld.subset_list_length = 0;
	ld.scanned_already = FALSE;
	#ifdef KINDS_MODULE
	ld.one_word_kind = NULL;
	#endif
	return ld;
}

#line 102 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
excerpt_meaning *ExcerptMeanings__new(unsigned int mc, general_pointer data) {
	excerpt_meaning *em = CREATE(excerpt_meaning);
	em->meaning_code = mc;
	em->data = data;
	em->no_em_tokens = 0;
	em->excerpt_hash = 0;
	return em;
}

#line 115 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
void ExcerptMeanings__log(OUTPUT_STREAM, void *vem) {
	excerpt_meaning *em = (excerpt_meaning *) vem;
	if (em == NULL) { WRITE("<null-em>"); return; }
	WRITE("{");
	for (int i=0; i<em->no_em_tokens; i++) {
		if (i>0) WRITE(" ");
		if (em->em_tokens[i] == NULL) { WRITE("#"); continue; }
		WRITE("%V", em->em_tokens[i]);
	}
	WRITE(" = ");
	NodeType__log(OUT, (int) em->meaning_code);
	WRITE("}");
}

#line 129 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
void ExcerptMeanings__log_all(void) {
	int i = 0;
	excerpt_meaning *em;
	LOOP_OVER(em, excerpt_meaning)
		LOG("%02d: $M\n", i++, em);
}

#line 158 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
int cached_hash_w1 = -2, cached_hash_w2 = -2, cached_value;

#line 160 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
int ExcerptMeanings__hash_code(wording W) {
	if (Wordings__empty(W)) return 0;
	int w1 = Wordings__first_wn(W), w2 = Wordings__last_wn(W);
	int i, h = 0; vocabulary_entry *v;
	if ((w1 == cached_hash_w1) && (w2 == cached_hash_w2)) return cached_value;
	for (i=w1; i<=w2; i++) {
		v = Lexer__word(i);
		if (v) 
{
#line 214 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	if ((v->flags) & NUMBER_MC)    h = h | 1;
	else if ((v->flags) & TEXT_MC) h = h | 2;
	else if ((v->flags) & I6_MC)   h = h | 4;
	else                           h = h | (8 << ((v->hash) % 27));

}
#line 167 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
	}
	return h;
}

#line 189 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
void ExcerptMeanings__hash_code_from_token_list(excerpt_meaning *em) {
	int i, h = 0;
	if (em->no_em_tokens == 0) internal_error("Empty text when registering");
	if ((em->no_em_tokens >= 1) && (em->em_tokens[0])) {
		vocabulary_entry *lcf = Vocabulary__get_lower_case_form(em->em_tokens[0]);
		if (lcf) {
			h = h | CAPITALISED_VARIANT_FORM;
			em->em_tokens[0] = lcf;
		}
	}
	for (i=0; i<em->no_em_tokens; i++) {
		vocabulary_entry *v = em->em_tokens[i];
		if (v) 
{
#line 214 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	if ((v->flags) & NUMBER_MC)    h = h | 1;
	else if ((v->flags) & TEXT_MC) h = h | 2;
	else if ((v->flags) & I6_MC)   h = h | 4;
	else                           h = h | (8 << ((v->hash) % 27));

}
#line 201 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
	}
	em->excerpt_hash = h;
}

#line 282 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
parse_node *blank_says_p = NULL;
void ExcerptMeanings__register_em(unsigned int meaning_code, excerpt_meaning *em) {
	#ifdef CORE_MODULE
	PreformCache__warn_of_changes(); 
	#endif

	
{
#line 319 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	ExcerptMeanings__hash_code_from_token_list(em);

}
#line 288 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
	
{
#line 335 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	int i;
	for (i=0; i<em->no_em_tokens; i++)
		if (em->em_tokens[i])
			((em->em_tokens[i])->flags) |= meaning_code;

}
#line 289 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;

	LOGIF(EXCERPT_MEANINGS,
		"Logging meaning: $M with hash %08x, mc=%d, %d tokens\n",
		em, em->excerpt_hash, meaning_code, em->no_em_tokens);

	if (meaning_code & SUBSET_PARSING_BITMAP) {
		
{
#line 345 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	int i;
	for (i=0; i<em->no_em_tokens; i++) {
		vocabulary_entry *v = em->em_tokens[i];
		if (v == NULL) {
			LOG("Logging meaning: $M with hash %08x\n", em, em->excerpt_hash);
			internal_error("# in registration of subset meaning");
		}
		if (NTI__test_vocabulary(v, article_NTM)) continue;
		parse_node *p = ExcerptMeanings__new_em_pnode(em);
		p->next_alternative = v->means.subset_list;
		v->means.subset_list = p;
		v->means.subset_list_length++;
	}

}
#line 296 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
	}
	#ifdef EM_ALLOW_BLANK_TEST_LEXICON_CALLBACK
	else if ((em->no_em_tokens == 1) && (em->em_tokens[0] == NULL) &&
		(EM_ALLOW_BLANK_TEST_LEXICON_CALLBACK(meaning_code))) {
		
{
#line 363 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	parse_node *p = ExcerptMeanings__new_em_pnode(em);
	if (blank_says_p) {
		parse_node *p2 = blank_says_p;
		while (p2->next_alternative) p2 = p2->next_alternative;
		p2->next_alternative = p;
	}
	else blank_says_p = p;
	LOGIF(EXCERPT_MEANINGS,
		"The blank list with $M is now:\n$T", em, blank_says_p);

}
#line 301 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
	}
	#endif
	else if (em->em_tokens[0]) {
		
{
#line 374 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	parse_node *p = ExcerptMeanings__new_em_pnode(em);
	p->next_alternative = em->em_tokens[0]->means.start_list;
	em->em_tokens[0]->means.start_list = p;

}
#line 305 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
	} else if (em->em_tokens[em->no_em_tokens-1]) {
		
{
#line 381 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	parse_node *p = ExcerptMeanings__new_em_pnode(em);
	p->next_alternative = em->em_tokens[em->no_em_tokens-1]->means.end_list;
	em->em_tokens[em->no_em_tokens-1]->means.end_list = p;

}
#line 307 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
	} else {
		int i;
		for (i=1; i<em->no_em_tokens-1; i++)
			if (em->em_tokens[i]) { 
{
#line 388 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	parse_node *p = ExcerptMeanings__new_em_pnode(em);
	p->next_alternative = em->em_tokens[i]->means.middle_list;
	em->em_tokens[i]->means.middle_list = p;

}
#line 311 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
; break; }
		if (i >= em->no_em_tokens-1) internal_error("registered meaning of two or more #s");
	}
}

#line 396 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
parse_node *ExcerptMeanings__new_em_pnode(excerpt_meaning *em) {
	parse_node *pn = Node__new(em->meaning_code);
	Node__set_meaning(pn, em);
	return pn;
}

#line 407 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
excerpt_meaning *ExcerptMeanings__register(
	unsigned int meaning_code, wording W, general_pointer data) {
	if (Wordings__empty(W)) internal_error("tried to register empty excerpt meaning");

	#ifdef CORE_MODULE
	if ((meaning_code == NOUN_MC) || (meaning_code == EXACT_NOUN_MC))
		LOOP_THROUGH_WORDING(i, W)
			NTI__mark_word(i, s_object_instance_NTM);
	if (meaning_code == KIND_SLOW_MC)
		LOOP_THROUGH_WORDING(i, W)
			NTI__mark_word(i, k_kind_NTM);
	#endif

	excerpt_meaning *em = ExcerptMeanings__new(meaning_code, data);

	
{
#line 441 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	if ((meaning_code & PARAMETRISED_PARSING_BITMAP) == 0)
		if (NTI__test_word(Wordings__first_wn(W), article_NTM)) {
			W = Wordings__trim_first_word(W);
			if (Wordings__empty(W))
				internal_error("registered a meaning which was only an article");
		}

}
#line 422 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;

	#ifdef EM_CASE_SENSITIVITY_TEST_LEXICON_CALLBACK
	if (EM_CASE_SENSITIVITY_TEST_LEXICON_CALLBACK(meaning_code))
		
{
#line 465 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	inchar32_t *tx = Lexer__word_raw_text(Wordings__first_wn(W));
	if ((tx[0]) && ((Characters__isupper(tx[0])) || (tx[1] == 0))) {
		vocabulary_entry *ucf = Vocabulary__make_case_sensitive(Lexer__word(Wordings__first_wn(W)));
		if (!Characters__isupper(tx[0])) ucf = Vocabulary__get_lower_case_form(ucf);
		Lexer__set_word(Wordings__first_wn(W), ucf);
		LOGIF(EXCERPT_MEANINGS,
			"Allowing initial capitalised word %w: meaning_code = %08x\n",
				tx, meaning_code);
	}

}
#line 426 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
	#endif

	
{
#line 489 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	int tc = 0;
	for (int i=0; i < Wordings__length(W); i++) {
		if (tc >= MAX_TOKENS_PER_EXCERPT_MEANING) {
			
{
#line 532 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	ExcerptMeanings__problem_handler(TooLongName_LEXICONERROR, EMPTY_WORDING, NULL, 0);

}
#line 492 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
			break;
		}
		if (compare_word(Wordings__first_wn(W) + i, OPENBRACKET_V)) {
			em->em_tokens[tc++] = NULL;
			
{
#line 506 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
	int bl = 1; i++;
	while (bl > 0) {
		if (i >= Wordings__length(W))  {
			LOG("Bad meaning: <%W>\n", W);
			internal_error("Bracket mismatch when registering");
		}
		if (compare_word(Wordings__first_wn(W) + i, OPENBRACKET_V)) bl++;
		if (compare_word(Wordings__first_wn(W) + i, CLOSEBRACKET_V)) bl--;
		i++;
	}
	if ((i < Wordings__length(W)) && (compare_word(Wordings__first_wn(W) + i, OPENBRACKET_V))) {
		LOG("Bad meaning: <%W>\n", W);
		internal_error("Two consecutive bracketed tokens when registering");
	}
	i--;

}
#line 497 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;
		} else em->em_tokens[tc++] = Lexer__word(Wordings__first_wn(W) + i);
	}
	em->no_em_tokens = tc;

}
#line 429 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
;

	ExcerptMeanings__register_em(meaning_code, em);

	return em;
}

#line 541 "services/lexicon-module/Chapter 2/Excerpt Meanings.w"
void ExcerptMeanings__problem_handler(int err_no, wording W, void *ref, int k) {
	#ifdef PROBLEM_LEXICON_CALLBACK
	PROBLEM_LEXICON_CALLBACK(err_no, W, ref, k);
	#endif
	#ifndef PROBLEM_LEXICON_CALLBACK
	TEMPORARY_TEXT(text)
	WRITE_TO(text, "%+W", W);
	switch (err_no) {
		case TooLongName_LEXICONERROR:
			Errors__nowhere("noun too long");
			break;
	}
	DISCARD_TEXT(text)
	#endif
}

#line 56 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
int no_calls_to_parse_excerpt = 0,
	no_meanings_tried = 0,
	no_meanings_tried_in_detail = 0,
	no_successful_calls_to_parse_excerpt = 0, no_matched_ems = 0;

#line 65 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
vocabulary_entry *word_to_suppress_in_phrases = NULL;

#line 78 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
parse_node *FromLexicon__parse(unsigned int mc_bitmap, wording W) {
	parse_node *results = NULL;

	no_calls_to_parse_excerpt++;

	if (Wordings__empty(W)) return NULL;
	while (Wordings__paired_brackets(W)) W = Wordings__trim_both_ends(W);
	if (Wordings__empty(W)) return NULL;

	int parsing_mode = 0, hash = 0;

	
{
#line 124 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	parsing_mode = 0;
	if (mc_bitmap & EXACT_PARSING_BITMAP) parsing_mode |= EXACT_PM;
	if (mc_bitmap & SUBSET_PARSING_BITMAP) parsing_mode |= SUBSET_PM;
	if (mc_bitmap & PARAMETRISED_PARSING_BITMAP) parsing_mode |= PARAMETRISED_PM;
	if (lexicon_in_maximal_mode) parsing_mode = MAXIMAL_PM;

}
#line 89 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
	
{
#line 141 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	#ifdef EM_CASE_SENSITIVITY_TEST_LEXICON_CALLBACK
	if (EM_CASE_SENSITIVITY_TEST_LEXICON_CALLBACK(mc_bitmap)) {
		inchar32_t *tx = Lexer__word_raw_text(Wordings__first_wn(W));
		if ((tx[0]) && (Characters__isupper(tx[0])) &&
			((tx[1] == 0) ||
				(Vocabulary__used_case_sensitively(Lexer__word(Wordings__first_wn(W)))))) {
			hash = hash | CAPITALISED_VARIANT_FORM;
		}
	}
	#endif

}
#line 90 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
	
{
#line 157 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if (parsing_mode & PARAMETRISED_PM) {
		#ifdef EM_IGNORE_DEFINITE_ARTICLE_TEST_LEXICON_CALLBACK
		if (EM_IGNORE_DEFINITE_ARTICLE_TEST_LEXICON_CALLBACK(mc_bitmap))
		#endif
			W = Articles__remove_the(W);
	} else {
		W = Articles__remove_article(W);
	}

}
#line 91 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;

	hash = hash | ExcerptMeanings__hash_code(W);

	LOGIF(EXCERPT_PARSING,
		"Parsing excerpt <%W> hash %08x mc $N mode %d\n", W, hash, mc_bitmap, parsing_mode);

	switch(parsing_mode) {
		case EXACT_PM: 
{
#line 185 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	parse_node *p;
	vocabulary_entry *v = Lexer__word(Wordings__first_wn(W));
	if (v == NULL) internal_error("Unidentified word when parsing");
	if ((v->flags) & mc_bitmap)
		for (p = v->means.start_list; p; p = p->next_alternative)
			
{
#line 195 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if (EXCERPT_MEANING_RELEVANT(p) && (hash == Node__get_meaning(p)->excerpt_hash)) {
		EXAMINE_EXCERPT_MEANING_IN_DETAIL;
		if (Node__get_meaning(p)->no_em_tokens == Wordings__length(W)) {
			int j, k, err;
			for (j=0, k=Wordings__first_wn(W), err = FALSE;
				j<Node__get_meaning(p)->no_em_tokens; j++, k++)
				if (Node__get_meaning(p)->em_tokens[j] != Lexer__word(k)) { err=TRUE; break; }
			if (err == FALSE)
				results = FromLexicon__result(Node__get_meaning(p), 1, results);
		}
	}

}
#line 190 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;

}
#line 99 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
; break;
		case MAXIMAL_PM: 
{
#line 210 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	vocabulary_entry *v = Lexer__word(Wordings__first_wn(W));
	if (v == NULL) internal_error("Unidentified word when parsing");
	if ((v->flags) & mc_bitmap) {
		parse_node *p, *best_p = NULL; int best_score = 0;
		for (p = v->means.start_list; p; p = p->next_alternative)
			
{
#line 227 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if (EXCERPT_MEANING_RELEVANT(p) &&
		((hash & Node__get_meaning(p)->excerpt_hash) == Node__get_meaning(p)->excerpt_hash)) {
		EXAMINE_EXCERPT_MEANING_IN_DETAIL;
		if (Node__get_meaning(p)->no_em_tokens <= Wordings__length(W)) {
			int j, k, err;
			for (err=FALSE, j=0, k=Wordings__first_wn(W);
				j<Node__get_meaning(p)->no_em_tokens;
				j++, k++)
				if (Node__get_meaning(p)->em_tokens[j] != Lexer__word(k)) { err = TRUE; break; }
			if ((err == FALSE) && (j>best_score)) {
				best_p = p; best_score = j;
			}
		}
	}

}
#line 215 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		if (best_p)
			results =
				FromLexicon__result(
					Node__get_meaning(best_p), best_score, results);
	}

}
#line 100 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
; break;
		case PARAMETRISED_PM: 
{
#line 247 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	vocabulary_entry *v = Lexer__word(Wordings__first_wn(W));
	if (v == NULL) internal_error("Unidentified word when parsing");
	parse_node *p;
	#ifdef EM_ALLOW_BLANK_TEST_LEXICON_CALLBACK
	if (EM_ALLOW_BLANK_TEST_LEXICON_CALLBACK(mc_bitmap)) {
		for (p = blank_says_p; p; p = p->next_alternative) {
			parse_node *this_result =
				Node__new_with_words(mc_bitmap, W);
			wording SW = Node__get_text(this_result);
			Node__copy(this_result, p);
			Node__set_text(this_result, SW);
			this_result->down = Node__new_with_words(UNKNOWN_NT, W);
			this_result->next_alternative = results;
			results = this_result;
			no_meanings_tried++, no_meanings_tried_in_detail++;
		}
	}
	#endif
	for (p = v->means.start_list; p; p = p->next_alternative)
		
{
#line 285 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int eh = Node__get_meaning(p)->excerpt_hash;
	if (EXCERPT_MEANING_RELEVANT(p) &&
		((hash & eh) == eh) &&
		((Node__get_meaning(p)->em_tokens[0] == 0) ||
			((hash & CAPITALISED_VARIANT_FORM) == (eh & CAPITALISED_VARIANT_FORM)))) {
		int no_tokens_to_match = Node__get_meaning(p)->no_em_tokens;
		wording saved_W = W;
		wording params_W[MAX_TOKENS_PER_EXCERPT_MEANING];
		#ifdef CORE_MODULE
		wording ph_opt_W = EMPTY_WORDING;
		#endif
		int bl; 
		int j, scan_pos, t, err;
		EXAMINE_EXCERPT_MEANING_IN_DETAIL;

		
{
#line 319 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	#ifdef CORE_MODULE
	id_body *idb = ToPhraseFamily__meaning_as_phrase(Node__get_meaning(p));
	if (PhraseOptions__allows_options(idb)) {
		LOGIF(EXCERPT_PARSING, "Looking for phrase options\n");
		for (bl=0, scan_pos=Wordings__first_wn(W)+1;
			scan_pos<Wordings__last_wn(W); scan_pos++) {
			if ((Lexer__word(scan_pos) == COMMA_V) && (bl==0)) {
				ph_opt_W = Wordings__from(W, scan_pos+1);
				W = Wordings__up_to(W, scan_pos-1);
				LOGIF(EXCERPT_PARSING, "Found phrase options <%W>\n", ph_opt_W);
				break;
			}
			
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 331 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		}
	}
	#endif

}
#line 300 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		for (err=FALSE, j=0, scan_pos=Wordings__first_wn(W), t=0, bl=0;
			(j<no_tokens_to_match) && (scan_pos<=Wordings__last_wn(W)); j++) {
			LOGIF(EXCERPT_PARSING, "j=%d, scan_pos=%d, t=%d\n", j, scan_pos, t);
			vocabulary_entry *this_word = Node__get_meaning(p)->em_tokens[j];
			if (this_word) 
{
#line 337 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if (this_word != Lexer__word(scan_pos)) { err=TRUE; break; }
	if (this_word == word_to_suppress_in_phrases) { err=TRUE; break; }
	scan_pos++;

}
#line 305 "services/lexicon-module/Chapter 2/Parse Excerpts.w"

			else if (j == no_tokens_to_match-1)
				
{
#line 342 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	params_W[t++] = Wordings__from(W, scan_pos);
	scan_pos = Wordings__last_wn(W) + 1;

}
#line 307 "services/lexicon-module/Chapter 2/Parse Excerpts.w"

			else
				
{
#line 346 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int fixed_words_at_end = 0;
	for (; j+1+fixed_words_at_end < no_tokens_to_match; fixed_words_at_end++)
		if (Node__get_meaning(p)->em_tokens[j+1+fixed_words_at_end] == NULL) {
			fixed_words_at_end = 0; break;
		}

	if (fixed_words_at_end > 0) {
		params_W[t++] =
			Wordings__new(scan_pos, Wordings__last_wn(W) - fixed_words_at_end);
		scan_pos = Wordings__last_wn(W) - fixed_words_at_end + 1;
	} else {
		vocabulary_entry *sentinel = Node__get_meaning(p)->em_tokens[j+1];
		int bl_initial = bl;
		int start_word = scan_pos;
		err = TRUE;
		while (scan_pos <= Wordings__last_wn(W)) {
			
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 362 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
			if ((bl == bl_initial) && (scan_pos > start_word) &&
				(sentinel == Lexer__word(scan_pos))) { err = FALSE; break; }
			if (bl < bl_initial) break;
			scan_pos++;
		}
		params_W[t++] = Wordings__new(start_word, scan_pos-1);
	}

}
#line 309 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		}
		LOGIF(EXCERPT_PARSING, "outcome has err=%d (hash here %08x)\n",
			err, Node__get_meaning(p)->excerpt_hash);
		
{
#line 372 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int x;
	if (j<no_tokens_to_match) err = TRUE;
	if (scan_pos <= Wordings__last_wn(W)) err = TRUE;
	if (err == FALSE)
		for (x=0; x<t; x++) {
			if (Wordings__empty(params_W[x])) err = TRUE;
			else {
				int bl = 0;
				LOOP_THROUGH_WORDING(scan_pos, params_W[x]) {
					
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 381 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
					if (bl < 0) err = TRUE;
				}
				if (bl != 0) err = TRUE;
			}
		}

}
#line 313 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		if (err == FALSE) 
{
#line 400 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	parse_node *last_param = NULL;
	parse_node *this_result =
		Node__new_with_words(Node__get_meaning(p)->meaning_code, W);
	Node__set_meaning(this_result, Node__get_meaning(p));
	this_result->next_alternative = results;
	Node__set_score(this_result, 1);
	#ifdef CORE_MODULE
	if (Wordings__nonempty(ph_opt_W)) {
		this_result->down = Node__new_with_words(UNKNOWN_NT, ph_opt_W);
		Annotations__write_int(this_result->down, is_phrase_option_ANNOT, TRUE);
		last_param = this_result->down;
	}
	#endif
	for (int x=0; x<t; x++) {
		parse_node *p2;
		p2 = Node__new_with_words(UNKNOWN_NT, params_W[x]);
		if (last_param) last_param->next = p2;
		else this_result->down = p2;
		last_param = p2;
	}
	results = this_result;

}
#line 314 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		W = saved_W;
	}

}
#line 266 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
	if (Wordings__length(W) > 1) {
		v = Lexer__word(Wordings__last_wn(W));
		if (v == NULL) internal_error("Unidentified word when parsing");
		for (p = v->means.end_list; p; p = p->next_alternative)
			
{
#line 285 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int eh = Node__get_meaning(p)->excerpt_hash;
	if (EXCERPT_MEANING_RELEVANT(p) &&
		((hash & eh) == eh) &&
		((Node__get_meaning(p)->em_tokens[0] == 0) ||
			((hash & CAPITALISED_VARIANT_FORM) == (eh & CAPITALISED_VARIANT_FORM)))) {
		int no_tokens_to_match = Node__get_meaning(p)->no_em_tokens;
		wording saved_W = W;
		wording params_W[MAX_TOKENS_PER_EXCERPT_MEANING];
		#ifdef CORE_MODULE
		wording ph_opt_W = EMPTY_WORDING;
		#endif
		int bl; 
		int j, scan_pos, t, err;
		EXAMINE_EXCERPT_MEANING_IN_DETAIL;

		
{
#line 319 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	#ifdef CORE_MODULE
	id_body *idb = ToPhraseFamily__meaning_as_phrase(Node__get_meaning(p));
	if (PhraseOptions__allows_options(idb)) {
		LOGIF(EXCERPT_PARSING, "Looking for phrase options\n");
		for (bl=0, scan_pos=Wordings__first_wn(W)+1;
			scan_pos<Wordings__last_wn(W); scan_pos++) {
			if ((Lexer__word(scan_pos) == COMMA_V) && (bl==0)) {
				ph_opt_W = Wordings__from(W, scan_pos+1);
				W = Wordings__up_to(W, scan_pos-1);
				LOGIF(EXCERPT_PARSING, "Found phrase options <%W>\n", ph_opt_W);
				break;
			}
			
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 331 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		}
	}
	#endif

}
#line 300 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		for (err=FALSE, j=0, scan_pos=Wordings__first_wn(W), t=0, bl=0;
			(j<no_tokens_to_match) && (scan_pos<=Wordings__last_wn(W)); j++) {
			LOGIF(EXCERPT_PARSING, "j=%d, scan_pos=%d, t=%d\n", j, scan_pos, t);
			vocabulary_entry *this_word = Node__get_meaning(p)->em_tokens[j];
			if (this_word) 
{
#line 337 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if (this_word != Lexer__word(scan_pos)) { err=TRUE; break; }
	if (this_word == word_to_suppress_in_phrases) { err=TRUE; break; }
	scan_pos++;

}
#line 305 "services/lexicon-module/Chapter 2/Parse Excerpts.w"

			else if (j == no_tokens_to_match-1)
				
{
#line 342 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	params_W[t++] = Wordings__from(W, scan_pos);
	scan_pos = Wordings__last_wn(W) + 1;

}
#line 307 "services/lexicon-module/Chapter 2/Parse Excerpts.w"

			else
				
{
#line 346 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int fixed_words_at_end = 0;
	for (; j+1+fixed_words_at_end < no_tokens_to_match; fixed_words_at_end++)
		if (Node__get_meaning(p)->em_tokens[j+1+fixed_words_at_end] == NULL) {
			fixed_words_at_end = 0; break;
		}

	if (fixed_words_at_end > 0) {
		params_W[t++] =
			Wordings__new(scan_pos, Wordings__last_wn(W) - fixed_words_at_end);
		scan_pos = Wordings__last_wn(W) - fixed_words_at_end + 1;
	} else {
		vocabulary_entry *sentinel = Node__get_meaning(p)->em_tokens[j+1];
		int bl_initial = bl;
		int start_word = scan_pos;
		err = TRUE;
		while (scan_pos <= Wordings__last_wn(W)) {
			
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 362 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
			if ((bl == bl_initial) && (scan_pos > start_word) &&
				(sentinel == Lexer__word(scan_pos))) { err = FALSE; break; }
			if (bl < bl_initial) break;
			scan_pos++;
		}
		params_W[t++] = Wordings__new(start_word, scan_pos-1);
	}

}
#line 309 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		}
		LOGIF(EXCERPT_PARSING, "outcome has err=%d (hash here %08x)\n",
			err, Node__get_meaning(p)->excerpt_hash);
		
{
#line 372 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int x;
	if (j<no_tokens_to_match) err = TRUE;
	if (scan_pos <= Wordings__last_wn(W)) err = TRUE;
	if (err == FALSE)
		for (x=0; x<t; x++) {
			if (Wordings__empty(params_W[x])) err = TRUE;
			else {
				int bl = 0;
				LOOP_THROUGH_WORDING(scan_pos, params_W[x]) {
					
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 381 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
					if (bl < 0) err = TRUE;
				}
				if (bl != 0) err = TRUE;
			}
		}

}
#line 313 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		if (err == FALSE) 
{
#line 400 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	parse_node *last_param = NULL;
	parse_node *this_result =
		Node__new_with_words(Node__get_meaning(p)->meaning_code, W);
	Node__set_meaning(this_result, Node__get_meaning(p));
	this_result->next_alternative = results;
	Node__set_score(this_result, 1);
	#ifdef CORE_MODULE
	if (Wordings__nonempty(ph_opt_W)) {
		this_result->down = Node__new_with_words(UNKNOWN_NT, ph_opt_W);
		Annotations__write_int(this_result->down, is_phrase_option_ANNOT, TRUE);
		last_param = this_result->down;
	}
	#endif
	for (int x=0; x<t; x++) {
		parse_node *p2;
		p2 = Node__new_with_words(UNKNOWN_NT, params_W[x]);
		if (last_param) last_param->next = p2;
		else this_result->down = p2;
		last_param = p2;
	}
	results = this_result;

}
#line 314 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		W = saved_W;
	}

}
#line 271 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
	}
	LOOP_THROUGH_WORDING(i, W)
		if (i > Wordings__first_wn(W)) {
			v = Lexer__word(i);
			if (v == NULL) internal_error("Unidentified word when parsing");
			for (p = v->means.middle_list; p; p = p->next_alternative)
				
{
#line 285 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int eh = Node__get_meaning(p)->excerpt_hash;
	if (EXCERPT_MEANING_RELEVANT(p) &&
		((hash & eh) == eh) &&
		((Node__get_meaning(p)->em_tokens[0] == 0) ||
			((hash & CAPITALISED_VARIANT_FORM) == (eh & CAPITALISED_VARIANT_FORM)))) {
		int no_tokens_to_match = Node__get_meaning(p)->no_em_tokens;
		wording saved_W = W;
		wording params_W[MAX_TOKENS_PER_EXCERPT_MEANING];
		#ifdef CORE_MODULE
		wording ph_opt_W = EMPTY_WORDING;
		#endif
		int bl; 
		int j, scan_pos, t, err;
		EXAMINE_EXCERPT_MEANING_IN_DETAIL;

		
{
#line 319 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	#ifdef CORE_MODULE
	id_body *idb = ToPhraseFamily__meaning_as_phrase(Node__get_meaning(p));
	if (PhraseOptions__allows_options(idb)) {
		LOGIF(EXCERPT_PARSING, "Looking for phrase options\n");
		for (bl=0, scan_pos=Wordings__first_wn(W)+1;
			scan_pos<Wordings__last_wn(W); scan_pos++) {
			if ((Lexer__word(scan_pos) == COMMA_V) && (bl==0)) {
				ph_opt_W = Wordings__from(W, scan_pos+1);
				W = Wordings__up_to(W, scan_pos-1);
				LOGIF(EXCERPT_PARSING, "Found phrase options <%W>\n", ph_opt_W);
				break;
			}
			
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 331 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		}
	}
	#endif

}
#line 300 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		for (err=FALSE, j=0, scan_pos=Wordings__first_wn(W), t=0, bl=0;
			(j<no_tokens_to_match) && (scan_pos<=Wordings__last_wn(W)); j++) {
			LOGIF(EXCERPT_PARSING, "j=%d, scan_pos=%d, t=%d\n", j, scan_pos, t);
			vocabulary_entry *this_word = Node__get_meaning(p)->em_tokens[j];
			if (this_word) 
{
#line 337 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if (this_word != Lexer__word(scan_pos)) { err=TRUE; break; }
	if (this_word == word_to_suppress_in_phrases) { err=TRUE; break; }
	scan_pos++;

}
#line 305 "services/lexicon-module/Chapter 2/Parse Excerpts.w"

			else if (j == no_tokens_to_match-1)
				
{
#line 342 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	params_W[t++] = Wordings__from(W, scan_pos);
	scan_pos = Wordings__last_wn(W) + 1;

}
#line 307 "services/lexicon-module/Chapter 2/Parse Excerpts.w"

			else
				
{
#line 346 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int fixed_words_at_end = 0;
	for (; j+1+fixed_words_at_end < no_tokens_to_match; fixed_words_at_end++)
		if (Node__get_meaning(p)->em_tokens[j+1+fixed_words_at_end] == NULL) {
			fixed_words_at_end = 0; break;
		}

	if (fixed_words_at_end > 0) {
		params_W[t++] =
			Wordings__new(scan_pos, Wordings__last_wn(W) - fixed_words_at_end);
		scan_pos = Wordings__last_wn(W) - fixed_words_at_end + 1;
	} else {
		vocabulary_entry *sentinel = Node__get_meaning(p)->em_tokens[j+1];
		int bl_initial = bl;
		int start_word = scan_pos;
		err = TRUE;
		while (scan_pos <= Wordings__last_wn(W)) {
			
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 362 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
			if ((bl == bl_initial) && (scan_pos > start_word) &&
				(sentinel == Lexer__word(scan_pos))) { err = FALSE; break; }
			if (bl < bl_initial) break;
			scan_pos++;
		}
		params_W[t++] = Wordings__new(start_word, scan_pos-1);
	}

}
#line 309 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		}
		LOGIF(EXCERPT_PARSING, "outcome has err=%d (hash here %08x)\n",
			err, Node__get_meaning(p)->excerpt_hash);
		
{
#line 372 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	int x;
	if (j<no_tokens_to_match) err = TRUE;
	if (scan_pos <= Wordings__last_wn(W)) err = TRUE;
	if (err == FALSE)
		for (x=0; x<t; x++) {
			if (Wordings__empty(params_W[x])) err = TRUE;
			else {
				int bl = 0;
				LOOP_THROUGH_WORDING(scan_pos, params_W[x]) {
					
{
#line 391 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Lexer__word(scan_pos) == OPENBRACKET_V) ||
		(Lexer__word(scan_pos) == OPENBRACE_V)) bl++;
	if ((Lexer__word(scan_pos) == CLOSEBRACKET_V) ||
		(Lexer__word(scan_pos) == CLOSEBRACE_V)) bl--;

}
#line 381 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
					if (bl < 0) err = TRUE;
				}
				if (bl != 0) err = TRUE;
			}
		}

}
#line 313 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		if (err == FALSE) 
{
#line 400 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	parse_node *last_param = NULL;
	parse_node *this_result =
		Node__new_with_words(Node__get_meaning(p)->meaning_code, W);
	Node__set_meaning(this_result, Node__get_meaning(p));
	this_result->next_alternative = results;
	Node__set_score(this_result, 1);
	#ifdef CORE_MODULE
	if (Wordings__nonempty(ph_opt_W)) {
		this_result->down = Node__new_with_words(UNKNOWN_NT, ph_opt_W);
		Annotations__write_int(this_result->down, is_phrase_option_ANNOT, TRUE);
		last_param = this_result->down;
	}
	#endif
	for (int x=0; x<t; x++) {
		parse_node *p2;
		p2 = Node__new_with_words(UNKNOWN_NT, params_W[x]);
		if (last_param) last_param->next = p2;
		else this_result->down = p2;
		last_param = p2;
	}
	results = this_result;

}
#line 314 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		W = saved_W;
	}

}
#line 278 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
		}

}
#line 101 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
; break;
		case SUBSET_PM: 
{
#line 433 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if ((Wordings__length(W) == 1) &&
		((Vocabulary__test_flags(Wordings__first_wn(W), NUMBER_MC)) != 0))
		goto SubsetFailed;
	int j = -1, k = -1;
	LOOP_THROUGH_WORDING(i, W) {
		vocabulary_entry *v = Lexer__word(i);
		if (v == NULL) internal_error("Unidentified word when parsing");
		if (NTI__test_vocabulary(v, article_NTM)) continue;
		if (v->means.subset_list_length == 0) goto SubsetFailed;
		if (v->means.subset_list_length > j) { j = v->means.subset_list_length; k = i; }
	}
	if (k >= 0) {
		vocabulary_entry *v = Lexer__word(k);
		parse_node *p;
		for (p = v->means.subset_list; p; p = p->next_alternative)
			
{
#line 453 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
	if (EXCERPT_MEANING_RELEVANT(p) &&
		((hash & Node__get_meaning(p)->excerpt_hash) == hash)) {
		EXAMINE_EXCERPT_MEANING_IN_DETAIL;
		if (Wordings__length(W) <= Node__get_meaning(p)->no_em_tokens) {
			int err = FALSE;
			if (FromLexicon__parse_exactly(Node__get_meaning(p))) {
				LOGIF(EXCERPT_PARSING,
					"Require exact matching of $M\n", Node__get_meaning(p));
				err = TRUE;
				if (Node__get_meaning(p)->no_em_tokens == Wordings__length(W)) {
					for (j=0, k=Wordings__first_wn(W), err = FALSE;
						j<Node__get_meaning(p)->no_em_tokens; j++, k++)
						if (Node__get_meaning(p)->em_tokens[j] != Lexer__word(k)) {
							err=TRUE; break;
						}
				}
				goto SubsetMatchDecided;
			}
			LOOP_THROUGH_WORDING(k, W) {
				err = TRUE;
				for (j=0; j<Node__get_meaning(p)->no_em_tokens; j++)
					if (Node__get_meaning(p)->em_tokens[j] == Lexer__word(k)) err=FALSE;
				if (err) break;
			}
			SubsetMatchDecided:
			if (err == FALSE) {
				excerpt_meaning *em = Node__get_meaning(p);
				results = FromLexicon__result(em,
					100-((em->no_em_tokens) - (Wordings__length(W)-1)),
					results);
			}
		}
	}

}
#line 448 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
;
	}
	SubsetFailed: ;

}
#line 102 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
; break;
		case 0: LOG("mc_bitmap: $N\n", mc_bitmap);
			internal_error("Unknown parsing mode");
		default: LOG("pm: %08x mc_bitmap: $N\n", parsing_mode, mc_bitmap);
			internal_error("Mixed parsing modes");
	}

	LOGIF(EXCERPT_PARSING, "Completed:\n$m", results);
	if (results) {
		for (parse_node *loopy = results; loopy; loopy = loopy->next_alternative)
			no_matched_ems++;
		no_successful_calls_to_parse_excerpt++;
	}
	return results;
}

#line 491 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
int FromLexicon__parse_exactly(excerpt_meaning *em) {
	#ifdef PARSE_EXACTLY_LEXICON_CALLBACK
	return PARSE_EXACTLY_LEXICON_CALLBACK(em);
	#endif
	#ifndef PARSE_EXACTLY_LEXICON_CALLBACK
	if (em->meaning_code == NOUN_MC) return FALSE;
	return TRUE;
	#endif
}

#line 505 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
parse_node *FromLexicon__result(excerpt_meaning *em, int score, parse_node *list) {
	parse_node *this_result;
	#ifdef PN_FROM_EM_LEXICON_CALLBACK
	this_result = PN_FROM_EM_LEXICON_CALLBACK(em);
	#endif
	#ifndef PN_FROM_EM_LEXICON_CALLBACK
	if (VALID_POINTER_parse_node(Lexicon__get_data(em))) {
		parse_node *val = RETRIEVE_POINTER_parse_node(Lexicon__get_data(em));
		this_result = Node__new(INVALID_NT);
		Node__copy(this_result, val);
	} else {
		this_result = Node__new(em->meaning_code);
		Node__set_meaning(this_result, em);
	}
	#endif
	this_result->next_alternative = list;
	Node__set_score(this_result, score);
	return this_result;
}

#line 525 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
parse_node *FromLexicon__retrieve_parse_node(excerpt_meaning *em) {
	if (em == NULL) return NULL;
	#ifdef PN_FROM_EM_LEXICON_CALLBACK
	return PN_FROM_EM_LEXICON_CALLBACK(em);
	#endif
	#ifndef PN_FROM_EM_LEXICON_CALLBACK
	return RETRIEVE_POINTER_parse_node(Lexicon__get_data(em));
	#endif
}

#line 540 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
void FromLexicon__statistics(void) {
	LOG("Size of lexicon: %d excerpt meanings\n", NUMBER_CREATED(excerpt_meaning));
	vocabulary_entry *sve = NULL, *eve = NULL, *mve = NULL, *subve = NULL;
	int lsl = 0, lel = 0, lml = 0, lsubl = 0,
		nsl = 0, nel = 0, nml = 0, nsubl = 0,
		m = 0, n = 0;
	for (int i = 0; i<lexer_wordcount; i++) {
		vocabulary_entry *ve = Lexer__word(i);
		vocabulary_lexicon_data *ld = &(ve->means);
		if ((ld) && (ld->scanned_already == FALSE)) {
			m++;
			ld->scanned_already = TRUE;
			int sl = FromLexicon__len(ld->start_list);
			int el = FromLexicon__len(ld->end_list);
			int ml = FromLexicon__len(ld->middle_list);
			int subl = FromLexicon__len(ld->subset_list);
			if (sl > 0) nsl++;
			if (el > 0) nel++;
			if (ml > 0) nml++;
			if (subl > 0) nsubl++;
			if (sl + el + ml + subl > 0) n++;
			if (sl > lsl) { lsl = sl; sve = ve; }
			if (el > lel) { lel = el; eve = ve; }
			if (ml > lml) { lml = ml; mve = ve; }
			if (subl > lsubl) { lsubl = subl; subve = ve; }
		}
	}
	LOG("  Stored among %d words out of total vocabulary of %d\n", n, m);
	if (nsl > 0)
		LOG("  %d words have a start list: longest belongs to %V (with %d meanings)\n",
			nsl, sve, lsl);
	if (nel > 0)
		LOG("  %d words have an end list: longest belongs to %V (with %d meanings)\n",
			nel, eve, lel);
	if (nml > 0)
		LOG("  %d words have a middle list: longest belongs to %V (with %d meanings)\n",
			nml, mve, lml);
	if (nsubl > 0)
		LOG("  %d words have a subset list: longest belongs to %V (with %d meanings)\n",
			nsubl, subve, lsubl);
	LOG("\n");

	LOG("Number of attempts to retrieve: %d\n", no_calls_to_parse_excerpt);
	LOG("  of which unsuccessful: %d\n",
		no_calls_to_parse_excerpt - no_successful_calls_to_parse_excerpt);
	LOG("  of which successful: %d\n\n", no_successful_calls_to_parse_excerpt);

	LOG("Total attempts to match against excerpt meanings: %d\n", no_meanings_tried);
	LOG("  of which, total with incorrect hash codes: %d\n",
		no_meanings_tried - no_meanings_tried_in_detail);
	LOG("  of which, total with correct hash codes: %d\n",
		no_meanings_tried_in_detail);
	LOG("  of which, total which matched: %d\n", no_matched_ems);


	if (Log__aspect_switched_on(EXCERPT_MEANINGS_DA)) ExcerptMeanings__log_all();
}

#line 598 "services/lexicon-module/Chapter 2/Parse Excerpts.w"
int FromLexicon__len(parse_node *pn) {
	int N = 0;
	while (pn) {
		N++; pn = pn->next_alternative;
	}
	return N;
}
