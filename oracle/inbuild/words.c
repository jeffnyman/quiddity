/* Split from upstream/src/inbuild/inbuild.c by oracle/split.cs. */
#include "inbuild.h"

#line 15 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *preform_nonterminal_NTM = NULL;

#line 25 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *if_start_of_paragraph_NTM = NULL;

#line 34 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *if_not_cap_NTM = NULL;

#line 45 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *balanced_text_NTM = NULL;

#line 57 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *list_comma_division_NTM = NULL;

#line 65 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *any_integer_NTM = NULL;

#line 79 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *quoted_text_NTM = NULL;

#line 87 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *quoted_text_with_subs_NTM = NULL;

#line 95 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *quoted_text_without_subs_NTM = NULL;

#line 107 "services/words-module/Chapter 4/Basic Nonterminals.w"
nonterminal *empty_text_NTM = NULL;

#line 20 "services/words-module/Chapter 1/Words Module.w"
void WordsModule__start(void) {
	Memory__reason_name(LEXER_TEXT_MREASON, "source text");
	Memory__reason_name(LEXER_WORDS_MREASON, "source text details");

	Writers__register_writer('A', &WordAssemblages__writer); 
	Writers__register_writer_I('N', &Lexer__writer);         
	Writers__register_writer('V', &Vocabulary__writer);      
	Writers__register_writer_W('W', &Wordings__writer);      

	Log__declare_aspect(LEXICAL_OUTPUT_DA, U"lexical output", FALSE, FALSE);
	Log__declare_aspect(VOCABULARY_DA, U"vocabulary", FALSE, FALSE);

	Writers__register_logger('f', WordAssemblages__log); 
	Writers__register_logger('v', Vocabulary__log);      

	Lexer__start();
	Vocabulary__create_punctuation();
	LoadPreform__create_punctuation();
	Nonterminals__register();
}

#line 41 "services/words-module/Chapter 1/Words Module.w"
void WordsModule__end(void) {
}

#line 55 "services/words-module/Chapter 2/Vocabulary.w"
vocabulary_entry *CLOSEBRACE_V = NULL;
vocabulary_entry *CLOSEBRACKET_V = NULL;
vocabulary_entry *COLON_V = NULL;
vocabulary_entry *COMMA_V = NULL;
vocabulary_entry *DOCUMENTATION_V = NULL;
vocabulary_entry *DOUBLEDASH_V = NULL;
vocabulary_entry *FORWARDSLASH_V = NULL;
vocabulary_entry *FULLSTOP_V = NULL;
vocabulary_entry *LEFTARROW_V = NULL;
vocabulary_entry *OPENBRACE_V = NULL;
vocabulary_entry *OPENBRACKET_V = NULL;
vocabulary_entry *OPENI6_V = NULL;
vocabulary_entry *PARBREAK_V = NULL;
vocabulary_entry *PLUS_V = NULL;
vocabulary_entry *QUADRUPLEDASH_V = NULL;
vocabulary_entry *RIGHTARROW_V = NULL;
vocabulary_entry *SEMICOLON_V = NULL;
vocabulary_entry *STROKE_V = NULL;

#line 74 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__create_punctuation(void) {
	CLOSEBRACE_V     = Vocabulary__entry_for_text(U"}");
	CLOSEBRACKET_V   = Vocabulary__entry_for_text(U")");
	COLON_V          = Vocabulary__entry_for_text(U":");
	COMMA_V          = Vocabulary__entry_for_text(U",");
	DOCUMENTATION_V  = Vocabulary__entry_for_text(U"documentation");
	DOUBLEDASH_V     = Vocabulary__entry_for_text(U"--");
	FORWARDSLASH_V   = Vocabulary__entry_for_text(U"/");
	FULLSTOP_V       = Vocabulary__entry_for_text(U".");
	LEFTARROW_V      = Vocabulary__entry_for_text(U"<-");
	OPENBRACE_V      = Vocabulary__entry_for_text(U"{");
	OPENBRACKET_V    = Vocabulary__entry_for_text(U"(");
	OPENI6_V         = Vocabulary__entry_for_text(U"(-");
	PARBREAK_V       = Vocabulary__entry_for_text(PARAGRAPH_BREAK);
	PLUS_V      	 = Vocabulary__entry_for_text(U"+");
	QUADRUPLEDASH_V  = Vocabulary__entry_for_text(U"----");
	RIGHTARROW_V     = Vocabulary__entry_for_text(U"->");
	SEMICOLON_V      = Vocabulary__entry_for_text(U";");
	STROKE_V         = Vocabulary__entry_for_text(U"|");
}

#line 116 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__identify_word(int wn) {
	vocabulary_entry *ve = Vocabulary__entry_for_text(Lexer__word_text(wn));
	ve->raw_exemplar = Lexer__word_raw_text(wn);
	Lexer__set_word(wn, ve);
}

#line 122 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__identify_word_range(wording W) {
	LOOP_THROUGH_WORDING(i, W)
		Vocabulary__identify_word(i);
}

#line 131 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__change_text_of_word(int wn, inchar32_t *new) {
	Lexer__set_word_text(wn, new);
	Lexer__set_word_raw_text(wn, new);
	Vocabulary__identify_word(wn);
}

#line 141 "services/words-module/Chapter 2/Vocabulary.w"
vocabulary_entry *Vocabulary__vocab_entry_new(inchar32_t *text, int hash_code,
	unsigned int flags, int val) {
	vocabulary_entry *ve = CREATE(vocabulary_entry);
	ve->exemplar = text; ve->raw_exemplar = text;
	ve->next_in_vocab_hash = NULL;
	ve->lower_case_form = NULL; ve->upper_case_form = NULL;
	ve->hash = hash_code;
	ve->nt_incidence = 0;
	ve->flags = flags;
	int l = Wide__len(text);
	if ((l>3) && (text[l-3] == 'i') && (text[l-2] == 'n') && (text[l-1] == 'g'))
		ve->flags |= ING_MC;
	ve->literal_number_value = val;
	#ifdef VOCABULARY_MEANING_INITIALISER_WORDS_CALLBACK
	ve->means = VOCABULARY_MEANING_INITIALISER_WORDS_CALLBACK(ve);
	#endif
	return ve;
}

#line 160 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__log(OUTPUT_STREAM, void *vve) {
	vocabulary_entry *ve = (vocabulary_entry *) vve;
	if (ve == NULL) { WRITE("NULL"); return; }
	if (ve->exemplar == NULL) { WRITE("NULL-EXEMPLAR"); return; }
	WRITE("%08x-%w-%08x", ve->hash, ve->raw_exemplar, ve->flags);
}

#line 185 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__set_raw_exemplar_to_text(int wn) {
	Lexer__word(wn)->raw_exemplar = Lexer__word_text(wn);
}

#line 193 "services/words-module/Chapter 2/Vocabulary.w"
inchar32_t *Vocabulary__get_exemplar(vocabulary_entry *ve, int raw) {
	if (raw) return ve->raw_exemplar;
	else return ve->exemplar;
}

#line 198 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__writer(OUTPUT_STREAM, char *format_string, void *vV) {
	vocabulary_entry *ve = (vocabulary_entry *) vV;
	if (ve == NULL) internal_error("tried to write null vocabulary");
	switch (format_string[0]) {
		case '+': WRITE("%w", ve->raw_exemplar); break;
		case 'V': WRITE("%w", ve->exemplar); break;
		default: internal_error("bad %V extension");
	}
}

#line 212 "services/words-module/Chapter 2/Vocabulary.w"
int Vocabulary__get_literal_number_value(vocabulary_entry *ve) {
	return ve->literal_number_value;
}
void Vocabulary__set_literal_number_value(vocabulary_entry *ve, int val) {
	ve->literal_number_value = val;
}

#line 227 "services/words-module/Chapter 2/Vocabulary.w"
int Vocabulary__used_case_sensitively(vocabulary_entry *ve) {
	if ((ve->upper_case_form) || (ve->lower_case_form)) return TRUE;
	return FALSE;
}
vocabulary_entry *Vocabulary__get_lower_case_form(vocabulary_entry *ve) {
	return ve->lower_case_form;
}
vocabulary_entry *Vocabulary__make_case_sensitive(vocabulary_entry *ve) {
	if (ve->upper_case_form) return ve->upper_case_form;
	ve->upper_case_form =
		Vocabulary__vocab_entry_new(ve->exemplar, ve->hash, ve->flags, ve->literal_number_value);
	ve->upper_case_form->lower_case_form = ve;
	return ve->upper_case_form;
}

#line 246 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__set_flags(vocabulary_entry *ve, unsigned int t) {
	ve->flags |= t;
}
unsigned int Vocabulary__test_vflags(vocabulary_entry *ve, unsigned int t) {
	return (ve->flags) & t;
}
unsigned int Vocabulary__test_flags(int wn, unsigned int t) {
	return (Lexer__word(wn)->flags) & t;
}

#line 262 "services/words-module/Chapter 2/Vocabulary.w"
unsigned int Vocabulary__disjunction_of_flags(wording W) {
	unsigned int d = 0;
	LOOP_THROUGH_WORDING(i, W)
		d |= (Lexer__word(i)->flags);
	return d;
}

#line 273 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__set_nti(vocabulary_entry *ve, int R) {
	ve->nt_incidence = R;
}
int Vocabulary__get_nti(vocabulary_entry *ve) {
	return ve->nt_incidence;
}

#line 325 "services/words-module/Chapter 2/Vocabulary.w"
int Vocabulary__hash_code_from_word(inchar32_t *text) {
    unsigned int hash_code = 0;
    inchar32_t *p = text;
    switch(*p) {
    	case '-': if (p[1] == 0) break; 
    		
    	case '0': if ((p[0] == '0') && (p[1] != 0)) break; 
    		
    	case '1': case '2': case '3': case '4':
    	case '5': case '6': case '7': case '8': case '9':
    		
			for (p++; *p; p++) if (Characters__isdigit(*p) == FALSE) goto Try_Text;
			return NUMBER_HASH;
		case ' ': return I6_HASH;
		case '(': if (p[1] == '-') return I6_HASH;
			break;
		case '"': return TEXT_HASH;
    }
    Try_Text:
	#pragma clang diagnostic push
	#pragma clang diagnostic ignored "-Wsign-conversion"
    for (p=text; *p; p++) hash_code = hash_code*30011 + (*p);
	#pragma clang diagnostic pop
    return (int) (3+(hash_code % (HASH_TAB_SIZE-3))); 
}

#line 357 "services/words-module/Chapter 2/Vocabulary.w"
vocabulary_entry *list_of_vocab_with_hash[HASH_TAB_SIZE];
void Vocabulary__start_hash_table(void) {
    for (int i=0; i<HASH_TAB_SIZE; i++) list_of_vocab_with_hash[i] = NULL;
}

#line 362 "services/words-module/Chapter 2/Vocabulary.w"
void Vocabulary__write_hash_table(OUTPUT_STREAM) {
    for (int i=0; i<HASH_TAB_SIZE; i++) {
    	int c=0;
		for (vocabulary_entry *entry = list_of_vocab_with_hash[i];
			entry; entry = entry->next_in_vocab_hash) {
			if (c++ == 0) PRINT("%d:", i);
			PRINT(" %w", entry->exemplar);
		}
    	if (c>0) PRINT("\n");
    }
}

#line 386 "services/words-module/Chapter 2/Vocabulary.w"
int no_vocabulary_entries = 0;

#line 388 "services/words-module/Chapter 2/Vocabulary.w"
vocabulary_entry *Vocabulary__entry_for_text(inchar32_t *text) {
	vocabulary_entry *new_entry;
	int hash_code = Vocabulary__hash_code_from_word(text), val = 0;
	unsigned int f = 0;
	switch(hash_code) {
		case NUMBER_HASH: f = NUMBER_MC; val = Wide__atoi(text); break;
		case TEXT_HASH:
			switch (Word__perhaps_ill_formed_text_routine(text)) {
				case TRUE: f = TEXTWITHSUBS_MC; break;
				case FALSE: f = TEXT_MC; break;
				case NOT_APPLICABLE: f = TEXT_MC; break;
			}
			break;
		case I6_HASH: f = I6_MC; break;
		default:
			val = Vocabulary__an_ordinal_number(text);
			if (val >= 0) f = NUMBER_MC + ORDINAL_MC; 
			break;
	}
	if (list_of_vocab_with_hash[hash_code] == NULL) {
		
{
#line 430 "services/words-module/Chapter 2/Vocabulary.w"
	new_entry = Vocabulary__vocab_entry_new(text, hash_code, f, val);
	if (hash_code != TEXT_HASH) list_of_vocab_with_hash[hash_code] = new_entry;
	LOGIF(VOCABULARY, "Word %d <%w> is first vocabulary with hash %d\n",
		no_vocabulary_entries++, text, hash_code);
	return new_entry;

}
#line 408 "services/words-module/Chapter 2/Vocabulary.w"
;
	} else {
		vocabulary_entry *old_entry = NULL;
		int n;
		
		for (n=0, new_entry = list_of_vocab_with_hash[hash_code];
			new_entry != NULL;
			n++, old_entry = new_entry, new_entry = new_entry->next_in_vocab_hash)
			if (Wide__cmp(new_entry->exemplar, text) == 0)
				return new_entry;
		
		
{
#line 440 "services/words-module/Chapter 2/Vocabulary.w"
	new_entry = Vocabulary__vocab_entry_new(text, hash_code, f, val);
	old_entry->next_in_vocab_hash = new_entry;
	LOGIF(VOCABULARY, "Word %d <%w> is vocabulary entry no. %d with hash %d\n",
		no_vocabulary_entries++, text, n, hash_code);
	return new_entry;

}
#line 419 "services/words-module/Chapter 2/Vocabulary.w"
;
	}
}

#line 451 "services/words-module/Chapter 2/Vocabulary.w"
vocabulary_entry *Vocabulary__entry_for_partial_text(inchar32_t *str, int from, int to) {
	TEMPORARY_TEXT(TEMP)
	for (int i=from; i<=to; i++) PUT_TO(TEMP, str[i]);
	PUT_TO(TEMP, 0);
	wording W = Feeds__feed_text(TEMP);
	DISCARD_TEXT(TEMP)
	if (Wordings__empty(W)) return NULL;
	return Lexer__word(Wordings__first_wn(W));
}

#line 468 "services/words-module/Chapter 2/Vocabulary.w"
int Vocabulary__an_ordinal_number(inchar32_t *fw) {
	for (int i=0; fw[i] != 0; i++)
		if (!(Characters__isdigit(fw[i]))) {
			if ((i>0) &&
				(((fw[i] == 's') && (fw[i+1] == 't') && (fw[i+2] == 0)) ||
				((fw[i] == 'n') && (fw[i+1] == 'd') && (fw[i+2] == 0)) ||
				((fw[i] == 'r') && (fw[i+1] == 'd') && (fw[i+2] == 0)) ||
				((fw[i] == 't') && (fw[i+1] == 'h') && (fw[i+2] == 0))))
				return Wide__atoi(fw);
			break;
		}
	return -1;
}

#line 24 "services/words-module/Chapter 2/Word Assemblages.w"
word_assemblage WordAssemblages__new_assemblage(void) {
	word_assemblage wa;
	wa.no_indiv_words = 0;
	int i;
	for (i=0; i<MAX_WORDS_IN_ASSEMBLAGE; i++) wa.indiv_words[i] = NULL;
	return wa;
}

#line 35 "services/words-module/Chapter 2/Word Assemblages.w"
word_assemblage WordAssemblages__from_wording(wording W) {
	if ((Wordings__empty(W)) || (Wordings__length(W) > MAX_WORDS_IN_ASSEMBLAGE))
		internal_error("assemblage won't fit");
	word_assemblage wa = WordAssemblages__new_assemblage();
	LOOP_THROUGH_WORDING(i, W)
		wa.indiv_words[wa.no_indiv_words++] = Lexer__word(i);
	return wa;
}

#line 47 "services/words-module/Chapter 2/Word Assemblages.w"
word_assemblage WordAssemblages__lit_0(void) {
	return WordAssemblages__new_assemblage();
}

#line 51 "services/words-module/Chapter 2/Word Assemblages.w"
word_assemblage WordAssemblages__lit_1(vocabulary_entry *ve1) {
	word_assemblage wa = WordAssemblages__new_assemblage();
	if (ve1) wa.indiv_words[wa.no_indiv_words++] = ve1;
	return wa;
}

#line 60 "services/words-module/Chapter 2/Word Assemblages.w"
word_assemblage WordAssemblages__join(word_assemblage wa1, word_assemblage wa2) {
	if (wa1.no_indiv_words + wa2.no_indiv_words > MAX_WORDS_IN_ASSEMBLAGE)
		internal_error("assemblage overflow");
	word_assemblage sum = WordAssemblages__new_assemblage();
	int i;
	for (i=0; i<wa1.no_indiv_words; i++)
		sum.indiv_words[sum.no_indiv_words++] = wa1.indiv_words[i];
	for (i=0; i<wa2.no_indiv_words; i++)
		sum.indiv_words[sum.no_indiv_words++] = wa2.indiv_words[i];
	return sum;
}

#line 76 "services/words-module/Chapter 2/Word Assemblages.w"
wording WordAssemblages__to_wording(word_assemblage *wa) {
	if (wa->no_indiv_words == 0) return EMPTY_WORDING;
	feed_t id = Feeds__begin();
	for (int i=0; i<wa->no_indiv_words; i++) {
		TEMPORARY_TEXT(str)
		WRITE_TO(str, " %V ", wa->indiv_words[i]);
		Feeds__feed_text(str);
		DISCARD_TEXT(str)
	}
	return Feeds__end(id);
}

#line 91 "services/words-module/Chapter 2/Word Assemblages.w"
void WordAssemblages__truncate(word_assemblage *wa, int n) {
	if (n <= wa->no_indiv_words) {
		for (int i=0; i+n < wa->no_indiv_words; i++)
			wa->indiv_words[i] = wa->indiv_words[i+n];
		wa->no_indiv_words -= n;
	}
}

#line 99 "services/words-module/Chapter 2/Word Assemblages.w"
void WordAssemblages__truncate_to(word_assemblage *wa, int n) {
	if (n <= wa->no_indiv_words) {
		wa->no_indiv_words = n;
	}
}

#line 108 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__nonempty(word_assemblage wa1) {
	if (wa1.no_indiv_words > 0) return TRUE;
	return FALSE;
}

#line 113 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__empty(word_assemblage wa1) {
	if (wa1.no_indiv_words > 0) return FALSE;
	return TRUE;
}

#line 118 "services/words-module/Chapter 2/Word Assemblages.w"
void WordAssemblages__writer(OUTPUT_STREAM, char *format_string, void *vW) {
	if (vW == NULL) { WRITE("<null-assemblage>"); return; }
	word_assemblage *wa = (word_assemblage *) vW;
	if (wa)
		for (int i=0; i<wa->no_indiv_words; i++) {
			if (i > 0) WRITE(" ");
			WRITE("%V", wa->indiv_words[i]);
		}
}

#line 128 "services/words-module/Chapter 2/Word Assemblages.w"
vocabulary_entry *WordAssemblages__hyphenated(word_assemblage *wa) {
	if (wa->no_indiv_words > 9) return NULL;
	TEMPORARY_TEXT(str)
	WRITE_TO(str, " ");
	int i;
	for (i=0; i<wa->no_indiv_words; i++) {
		if (i > 0) WRITE_TO(str, "-");
		WRITE_TO(str, "%V", wa->indiv_words[i]);
	}
	WRITE_TO(str, " ");
	wording W = Feeds__feed_text(str);
	DISCARD_TEXT(str)
	return Lexer__word(Wordings__first_wn(W));
}

#line 143 "services/words-module/Chapter 2/Word Assemblages.w"
void WordAssemblages__as_array(word_assemblage *wa, vocabulary_entry ***array, int *len) {
	*array = wa->indiv_words;
	*len = wa->no_indiv_words;
}

#line 149 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__eq(word_assemblage *wa1, word_assemblage *wa2) {
	if (wa1 == wa2) return TRUE;
	if ((wa1 == NULL) || (wa2 == NULL)) return FALSE;
	if (wa1->no_indiv_words != wa2->no_indiv_words) return FALSE;
	for (int i=0; i<wa1->no_indiv_words; i++)
		if (wa1->indiv_words[i] != wa2->indiv_words[i])
			return FALSE;
	return TRUE;
}

#line 159 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__compare_with_wording(word_assemblage *wa, wording W) {
	if (wa == NULL) return FALSE;
	if (Wordings__empty(W)) return FALSE;
	if (wa->no_indiv_words != Wordings__length(W)) return FALSE;
	for (int i=0; i<wa->no_indiv_words; i++)
		if (wa->indiv_words[i] != Lexer__word(Wordings__first_wn(W) + i))
			return FALSE;
	return TRUE;
}

#line 170 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__parse_as_strictly_initial_text(wording W, word_assemblage *wa) {
	return WordAssemblages__parse_as_weakly_initial_text(W, wa, EMPTY_WORDING, TRUE, FALSE);
}

#line 174 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__parse_as_weakly_initial_text(wording W, word_assemblage *wa,
	wording S, int allow_uuc, int allow_to_fill) {
	int k, i;
	for (i=0, k=Wordings__first_wn(W); i<wa->no_indiv_words; i++)
		if ((wa->indiv_words[i] == PARBREAK_V) && (Wordings__nonempty(S))) {
			if (Wordings__starts_with(Wordings__from(W, k), S) == FALSE) return -1;
			k += Wordings__length(S);
		} else if (wa->indiv_words[i]) {
			if ((k > Wordings__last_wn(W)) || (wa->indiv_words[i] != Lexer__word(k))) return -1;
			if ((allow_uuc == FALSE) && (Word__unexpectedly_upper_case(k))) return -1;
			k++;
		}
	if ((k > Wordings__last_wn(W)) && (allow_to_fill == FALSE)) return -1;
	return k;
}

#line 190 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__is_at(word_assemblage *wa, int wn, int to) {
	if (wa->no_indiv_words > to-wn+1) return FALSE;
	for (int i=0; i<wa->no_indiv_words; i++)
		if (wa->indiv_words[i] != Lexer__word(wn + i))
			return FALSE;
	return TRUE;
}

#line 201 "services/words-module/Chapter 2/Word Assemblages.w"
vocabulary_entry *WordAssemblages__last_word(word_assemblage *wa) {
	if ((wa == NULL) || (wa->no_indiv_words == 0)) return NULL;
	return wa->indiv_words[wa->no_indiv_words-1];
}

#line 206 "services/words-module/Chapter 2/Word Assemblages.w"
vocabulary_entry *WordAssemblages__first_word(word_assemblage *wa) {
	if ((wa == NULL) || (wa->no_indiv_words == 0)) return NULL;
	return wa->indiv_words[0];
}

#line 211 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__length(word_assemblage *wa) {
	if (wa == NULL) return 0;
	return wa->no_indiv_words;
}

#line 216 "services/words-module/Chapter 2/Word Assemblages.w"
int WordAssemblages__longer(word_assemblage *wa1, word_assemblage *wa2) {
	int l1 = 0;
	if (wa1) l1 = wa1->no_indiv_words;
	int l2 = 0;
	if (wa2) l2 = wa2->no_indiv_words;
	return l1 - l2;
}

#line 225 "services/words-module/Chapter 2/Word Assemblages.w"
void WordAssemblages__log(OUTPUT_STREAM, void *vwa) {
	word_assemblage *wa = (word_assemblage *) vwa;
	if (wa == NULL) { WRITE("<null-words>"); return; }
	int i, sp = FALSE;
	for (i=0; i<wa->no_indiv_words; i++)
		if (wa->indiv_words[i]) {
			if (sp) WRITE(" "); sp = TRUE;
			WRITE("%V", wa->indiv_words[i]);
		}
}

#line 236 "services/words-module/Chapter 2/Word Assemblages.w"
void WordAssemblages__index(OUTPUT_STREAM, word_assemblage *wa) {
	if (wa == NULL) return;
	int i, sp = FALSE;
	for (i=0; i<wa->no_indiv_words; i++)
		if (wa->indiv_words[i]) {
			if (sp) WRITE(" "); sp = TRUE;
			WRITE("%V ", wa->indiv_words[i]);
		}
}

#line 24 "services/words-module/Chapter 2/Numbered Words.w"
int Word__compare_by_strcmp(int w, inchar32_t *t) {
	return (Wide__cmp(Lexer__word_text(w), t) == 0);
}
int Word__compare_raw_by_strcmp(int w, inchar32_t *t) {
	return (Wide__cmp(Lexer__word_raw_text(w), t) == 0);
}

#line 41 "services/words-module/Chapter 2/Numbered Words.w"
int Word__well_formed_text_routine(inchar32_t *fw) {
	int i, escaped = NOT_APPLICABLE;
	for (i=0; fw[i] != 0; i++) {
		if (fw[i] == TEXT_SUBSTITUTION_BEGIN) {
			if (escaped == TRUE) return FALSE;
			escaped = TRUE;
		}
		if (fw[i] == TEXT_SUBSTITUTION_END) {
			if (escaped != TRUE) return FALSE;
			escaped = FALSE;
		}
	}
	if (escaped == NOT_APPLICABLE) return escaped;
	if (escaped) return FALSE;
	return TRUE;
}

#line 58 "services/words-module/Chapter 2/Numbered Words.w"
int Word__perhaps_ill_formed_text_routine(inchar32_t *fw) {
	int i;
	for (i=0; fw[i] != 0; i++) {
		if (fw[i] == TEXT_SUBSTITUTION_BEGIN) return TRUE;
		if (fw[i] == TEXT_SUBSTITUTION_END) return TRUE;
	}
	return FALSE;
}

#line 75 "services/words-module/Chapter 2/Numbered Words.w"
int Word__unexpectedly_upper_case(int wn) {
	if (wn<1) return FALSE;
	if (compare_word(wn-1, FULLSTOP_V)) return FALSE;
	if (compare_word(wn-1, PARBREAK_V)) return FALSE;
	if (compare_word(wn-1, COLON_V)) return FALSE;
	if (Characters__isupper(*(Lexer__word_raw_text(wn)))) {
		if (Word__text_ending_sentence(wn-1)) return FALSE;
		return TRUE;
	}
	return FALSE;
}

#line 90 "services/words-module/Chapter 2/Numbered Words.w"
int Word__singly_quoted(int wn) {
	if (wn<1) return FALSE;
	inchar32_t *p = Lexer__word_raw_text(wn);
	int qc = 0;
	if (p[0] == '\'') qc++;
	if ((Wide__len(p) > 1) && (p[Wide__len(p)-1] == '\'')) qc++;
	return qc;
}

#line 103 "services/words-module/Chapter 2/Numbered Words.w"
int Word__text_ending_sentence(int wn) {
	inchar32_t *p = Lexer__word_raw_text(wn);
	if (p[0] != '"') return FALSE;
	p += Wide__len(p) - 2;
	if ((p[0] == '.') && (p[1] == '"')) return TRUE;
	if ((p[0] == '?') && (p[1] == '"')) return TRUE;
	if ((p[0] == '!') && (p[1] == '"')) return TRUE;
	p--;
	if ((p[0] == '.') && (p[1] == ')') && (p[2] == '"')) return TRUE;
	if ((p[0] == '?') && (p[1] == ')') && (p[2] == '"')) return TRUE;
	if ((p[0] == '!') && (p[1] == ')') && (p[2] == '"')) return TRUE;
	if ((p[0] == '.') && (p[1] == '\'') && (p[2] == '"')) return TRUE;
	if ((p[0] == '?') && (p[1] == '\'') && (p[2] == '"')) return TRUE;
	if ((p[0] == '!') && (p[1] == '\'') && (p[2] == '"')) return TRUE;
	return FALSE;
}

#line 125 "services/words-module/Chapter 2/Numbered Words.w"
void Word__dequote(int wn) {
	inchar32_t *previous_text = Lexer__word_text(wn);
	inchar32_t *dequoted_text;
	if (previous_text[0] != '"') return;
	Lexer__set_word_raw_text(wn, Lexer__copy_to_memory(Lexer__word_raw_text(wn)));
	dequoted_text = previous_text + 1;
	while (*(dequoted_text) == ' ') dequoted_text++;
	if ((Wide__len(dequoted_text) > 0) &&
		(*(dequoted_text+Wide__len(dequoted_text)-1) == '"'))
		*(dequoted_text+Wide__len(dequoted_text)-1) = 0;
	while ((Wide__len(dequoted_text) > 0) &&
		(*(dequoted_text+Wide__len(dequoted_text)-1) == ' '))
		*(dequoted_text+Wide__len(dequoted_text)-1) = 0;
	Lexer__set_word_text(wn, dequoted_text);
	LOGIF(VOCABULARY, "Dequoting word %d <%w> to <%w>\n",
		wn, previous_text, dequoted_text);
	Vocabulary__identify_word(wn);
	Vocabulary__set_raw_exemplar_to_text(wn);
}

#line 177 "services/words-module/Chapter 2/Numbered Words.w"
void Word__compile_to_I6_dictionary(OUTPUT_STREAM, inchar32_t *p, int pluralise) {
	int c, n = 0;
	WRITE("'");
	for (c=0; p[c] != 0; c++) {
		switch(p[c]) {
			case '/': if (p[1] == 0) WRITE("@{2F}"); else WRITE("/"); break;
			case '\'': WRITE("^"); break;
			case '^': WRITE("@{5E}"); break;
			case '~': WRITE("@{7E}"); break;
			case '@': WRITE("@{40}"); break;
			default: PUT(p[c]);
		}
		if (n++ > 32) break;
	}
	if (pluralise) WRITE("//p");
	else if (Wide__len(p) == 1) WRITE("//");
	WRITE("'");
}

#line 41 "services/words-module/Chapter 3/Lexer.w"
source_location Lexer__as_if_from_nowhere(void) {
	source_location as_if_from_nowhere;
    as_if_from_nowhere.file_of_origin = NULL;
    as_if_from_nowhere.line_number = 1;
    return as_if_from_nowhere;
}

#line 51 "services/words-module/Chapter 3/Lexer.w"
source_location lexer_position;

#line 76 "services/words-module/Chapter 3/Lexer.w"
int lexer_wordcount; 

#line 209 "services/words-module/Chapter 3/Lexer.w"
lexer_details *lw_array = NULL; 
int lexer_details_memory_allocated = 0; 
int lexer_workspace_allocated = 0; 

#line 232 "services/words-module/Chapter 3/Lexer.w"
inchar32_t *lexer_workspace; 
inchar32_t *lexer_word; 
inchar32_t *lexer_hwm; 
inchar32_t *lexer_workspace_end; 

#line 237 "services/words-module/Chapter 3/Lexer.w"
void Lexer__start(void) {
	lexer_wordcount = 0;
	Lexer__ensure_space_up_to(50000); 
	Lexer__allocate_lexer_workspace_chunk(1);
	Vocabulary__start_hash_table();
}

#line 251 "services/words-module/Chapter 3/Lexer.w"
int current_lw_array_size = 0, next_lw_array_size = 75000;

#line 253 "services/words-module/Chapter 3/Lexer.w"
void Lexer__ensure_space_up_to(int n) {
	if (n < current_lw_array_size) return;
	int new_size = current_lw_array_size;
	while (n >= new_size) {
		new_size = next_lw_array_size;
		next_lw_array_size = next_lw_array_size*2;
	}
	lexer_details_memory_allocated = new_size*((int) sizeof(lexer_details));
	lexer_details *new_lw_array =
		((lexer_details *) (Memory__calloc(new_size, sizeof(lexer_details), LEXER_WORDS_MREASON)));

	if (new_lw_array == NULL) {
		Lexer__lexer_problem_handler(MEMORY_OUT_LEXERERROR, NULL, NULL);
		exit(1); 
	}
	for (int i=0; i<new_size; i++) {
		if (i < current_lw_array_size) new_lw_array[i] = lw_array[i];
		else {
			new_lw_array[i].lw_text = NULL;
			new_lw_array[i].lw_rawtext = NULL;
			new_lw_array[i].lw_break = ' ';
			new_lw_array[i].lw_source.file_of_origin = NULL;
			new_lw_array[i].lw_source.line_number = -1;
			new_lw_array[i].lw_identity = NULL;
		}
	}
	if (lw_array) Memory__I7_array_free(lw_array, LEXER_WORDS_MREASON,
		current_lw_array_size, ((int) sizeof(lexer_details)));
	lw_array = new_lw_array;
	current_lw_array_size = new_size;
}

#line 292 "services/words-module/Chapter 3/Lexer.w"
void Lexer__ensure_lexer_hwm_can_be_raised_by(int n, int transfer_partial_word) {
	if (lexer_hwm + n + 2 >= lexer_workspace_end) {
		inchar32_t *old_hwm = lexer_hwm;
		int m = 1;
		if (transfer_partial_word) {
			m = (((int) (old_hwm - lexer_word) + n + 3)/TEXT_STORAGE_CHUNK_SIZE) + 1;
			if (m < 1) m = 1;
		}
		Lexer__allocate_lexer_workspace_chunk(m);
		if (transfer_partial_word) {
			*(lexer_hwm++) = ' ';
			inchar32_t *new_lword = lexer_hwm;
			while (lexer_word < old_hwm) {
				*(lexer_hwm++) = *(lexer_word++);
			}
			lexer_word = new_lword;
		}
		if (lexer_hwm + n + 2 >= lexer_workspace_end)
			internal_error("further allocation failed to liberate enough space");
	}
}

#line 314 "services/words-module/Chapter 3/Lexer.w"
void Lexer__allocate_lexer_workspace_chunk(int multiplier) {
	int extent = multiplier * TEXT_STORAGE_CHUNK_SIZE;
	lexer_workspace = ((inchar32_t *) (Memory__calloc(extent, sizeof(inchar32_t), LEXER_TEXT_MREASON)));
	lexer_workspace_allocated += extent;
	lexer_hwm = lexer_workspace;
	lexer_workspace_end = lexer_workspace + extent;
}

#line 329 "services/words-module/Chapter 3/Lexer.w"
inchar32_t *Lexer__copy_to_memory(inchar32_t *p) {
	Lexer__ensure_lexer_hwm_can_be_raised_by(Wide__len(p), FALSE);
	inchar32_t *q = lexer_hwm;
	lexer_hwm = q + Wide__len(p) + 1;
	Wide__copy(q, p);
	return q;
}

#line 368 "services/words-module/Chapter 3/Lexer.w"
inchar32_t *lexer_punctuation_marks = U"";
int lexer_divide_strings_at_text_substitutions; 
int lexer_allow_I6_escapes; 
int lexer_wait_for_dashes; 
int lexer_break_at_slashes;

#line 379 "services/words-module/Chapter 3/Lexer.w"
int Lexer__is_punctuation(inchar32_t c) {
	for (int i=0; lexer_punctuation_marks[i]; i++)
		if (c == lexer_punctuation_marks[i])
			return TRUE;
	return FALSE;
}

#line 395 "services/words-module/Chapter 3/Lexer.w"
int Lexer__indentation_level(int wn) {
	int q = lw_array[wn].lw_break - 'A' + 1;
	if ((q >= 1) && (q <= GROSS_AMOUNT_OF_INDENTATION)) return q;
	return 0;
}

#line 401 "services/words-module/Chapter 3/Lexer.w"
int Lexer__break_char_for_indents(int t) {
	if (t <= 0) internal_error("bad indentation break");
	if (t >= 26) return 'Z';
	return 'A' + t - 1;
}

#line 410 "services/words-module/Chapter 3/Lexer.w"
vocabulary_entry *Lexer__word(int wn) {
	return lw_array[wn].lw_identity;
}

#line 414 "services/words-module/Chapter 3/Lexer.w"
void Lexer__set_word(int wn, vocabulary_entry *ve) {
	lw_array[wn].lw_identity = ve;
}

#line 418 "services/words-module/Chapter 3/Lexer.w"
int Lexer__break_before(int wn) {
	return lw_array[wn].lw_break;
}

#line 422 "services/words-module/Chapter 3/Lexer.w"
source_file *Lexer__file_of_origin(int wn) {
	return lw_array[wn].lw_source.file_of_origin;
}

#line 426 "services/words-module/Chapter 3/Lexer.w"
int Lexer__line_of_origin(int wn) {
	return lw_array[wn].lw_source.line_number;
}

#line 430 "services/words-module/Chapter 3/Lexer.w"
source_location Lexer__word_location(int wn) {
	if (wn < 0) {
		source_location nowhere;
		nowhere.file_of_origin = NULL;
		nowhere.line_number = 0;
		return nowhere;
	}
	return lw_array[wn].lw_source;
}

#line 440 "services/words-module/Chapter 3/Lexer.w"
void Lexer__set_word_location(int wn, source_location sl) {
	if (wn < 0) internal_error("can't set word location");
	lw_array[wn].lw_source = sl;
}

#line 445 "services/words-module/Chapter 3/Lexer.w"
inchar32_t *Lexer__word_raw_text(int wn) {
	return lw_array[wn].lw_rawtext;
}

#line 449 "services/words-module/Chapter 3/Lexer.w"
void Lexer__set_word_raw_text(int wn, inchar32_t *rt) {
	lw_array[wn].lw_rawtext = rt;
}

#line 453 "services/words-module/Chapter 3/Lexer.w"
inchar32_t *Lexer__word_text(int wn) {
	return lw_array[wn].lw_text;
}

#line 457 "services/words-module/Chapter 3/Lexer.w"
void Lexer__set_word_text(int wn, inchar32_t *rt) {
	lw_array[wn].lw_text = rt;
}

#line 461 "services/words-module/Chapter 3/Lexer.w"
void Lexer__word_copy(int to, int from) {
	lw_array[to] = lw_array[from];
}

#line 465 "services/words-module/Chapter 3/Lexer.w"
void Lexer__writer(OUTPUT_STREAM, char *format_string, int wn) {
	if ((wn < 0) || (wn >= lexer_wordcount)) return;
	switch (format_string[0]) {
		case '+': WRITE("%w", lw_array[wn].lw_rawtext); break;
		case '~':
			Word__compile_to_I6_dictionary(OUT, lw_array[wn].lw_text, FALSE);
			break;
		case '<':
			if (STREAM_USES_UTF8(OUT)) Streams__enable_XML_escapes(OUT);
			WRITE("%w", lw_array[wn].lw_rawtext);
			if (STREAM_USES_UTF8(OUT)) Streams__disable_XML_escapes(OUT);
			break;
		case 'N': WRITE("%w", lw_array[wn].lw_text); break;
		default: internal_error("bad %N extension");
	}
}

#line 498 "services/words-module/Chapter 3/Lexer.w"
inchar32_t lxs_previous_char_in_raw_feed; 

#line 511 "services/words-module/Chapter 3/Lexer.w"
int lxs_kind_of_word; 

#line 523 "services/words-module/Chapter 3/Lexer.w"
int lxs_literal_mode; 

#line 526 "services/words-module/Chapter 3/Lexer.w"
int lxs_most_significant_space_char; 
int lxs_number_of_tab_stops; 
int lxs_this_line_is_empty_so_far; 
int lxs_this_word_is_empty_so_far; 
int lxs_scanning_text_depth; 

#line 533 "services/words-module/Chapter 3/Lexer.w"
int lxs_comment_nesting; 
int lxs_string_soak_up_spaces_mode; 

#line 542 "services/words-module/Chapter 3/Lexer.w"
void Lexer__reset_lexer(void) {
	lexer_word = lexer_hwm;
	lxs_previous_char_in_raw_feed = CH32EOF;

    
    lexer_wait_for_dashes = FALSE;
    lexer_punctuation_marks = STANDARD_PUNCTUATION_MARKS;
	lexer_divide_strings_at_text_substitutions = FALSE;
	lexer_allow_I6_escapes = TRUE;
	lexer_break_at_slashes = FALSE;

    
	lxs_most_significant_space_char = '\n'; 
	lxs_number_of_tab_stops = 0; 

	lxs_this_line_is_empty_so_far = TRUE; 
	lxs_this_word_is_empty_so_far = TRUE; 

	lxs_literal_mode = FALSE; 
	lxs_kind_of_word = ORDINARY_KW; 
	lxs_string_soak_up_spaces_mode = FALSE;
	lxs_scanning_text_depth = 0;
	lxs_comment_nesting = 0;
}

#line 580 "services/words-module/Chapter 3/Lexer.w"
int lexer_feed_started_at = -1;

#line 582 "services/words-module/Chapter 3/Lexer.w"
void Lexer__feed_begins(source_location sl) {
    if (lexer_feed_started_at >= 0) internal_error("one lexer feeder interrupted another");
    lexer_feed_started_at = lexer_wordcount;
    lexer_position = sl;
    Lexer__reset_lexer();
    LOGIF(LEXICAL_OUTPUT, "Lexer feed began at %d\n", lexer_feed_started_at);
}

#line 590 "services/words-module/Chapter 3/Lexer.w"
wording Lexer__feed_ends(int extra_padding, text_stream *problem_source_description) {
    if (lexer_feed_started_at == -1) internal_error("lexer feeder ended without starting");

    
{
#line 621 "services/words-module/Chapter 3/Lexer.w"
    if (extra_padding == FALSE) {
        Lexer__feed_char_into_lexer(' ');
    } else {
        Lexer__feed_char_into_lexer(' ');
        Lexer__feed_char_into_lexer('\n');
        Lexer__feed_char_into_lexer('\n');
        Lexer__feed_char_into_lexer('\n');
        Lexer__feed_char_into_lexer('\n');
        Lexer__feed_char_into_lexer(' ');
    }

}
#line 593 "services/words-module/Chapter 3/Lexer.w"
;

    wording RRW = EMPTY_WORDING;
	if (lexer_feed_started_at < lexer_wordcount)
		RRW = Wordings__new(lexer_feed_started_at, lexer_wordcount-1);
    lexer_feed_started_at = -1;
    LOGIF(LEXICAL_OUTPUT, "Lexer feed ended at %d\n", Wordings__first_wn(RRW));
    
{
#line 642 "services/words-module/Chapter 3/Lexer.w"
    if (lxs_kind_of_word != ORDINARY_KW) {
    	if (lexer_wordcount >= 20) {
	    	LOG("Last words: %W\n", Wordings__new(lexer_wordcount-20, lexer_wordcount-1));
	    } else if (lexer_wordcount >= 1) {
	        LOG("Last words: %W\n", Wordings__new(0, lexer_wordcount-1));
	    } else {
	        LOG("No words recorded\n");
        }
    }
    if (lxs_kind_of_word == STRING_KW)
    	Lexer__lexer_problem_handler(STRING_NEVER_ENDS_LEXERERROR, problem_source_description, NULL);
    if (lxs_kind_of_word == COMMENT_KW)
    	Lexer__lexer_problem_handler(COMMENT_NEVER_ENDS_LEXERERROR, problem_source_description, NULL);
    if (lxs_kind_of_word == I6_INCLUSION_KW)
    	Lexer__lexer_problem_handler(I6_NEVER_ENDS_LEXERERROR, problem_source_description, NULL);
    lxs_kind_of_word = ORDINARY_KW;

}
#line 600 "services/words-module/Chapter 3/Lexer.w"
;
    return RRW;
}

#line 663 "services/words-module/Chapter 3/Lexer.w"
int Lexer__detect_tear_off(void) {
    if (lexer_feed_started_at == -1) internal_error("no feed is active");
    if (lexer_wordcount < lexer_feed_started_at + 3) return FALSE;
    if (lw_array[lexer_wordcount-3].lw_identity != QUADRUPLEDASH_V) return FALSE;
    if (lw_array[lexer_wordcount-2].lw_identity != DOCUMENTATION_V) return FALSE;
    if (lw_array[lexer_wordcount-1].lw_identity != QUADRUPLEDASH_V) return FALSE;
    lexer_wordcount -= 3;
	return TRUE;
}

#line 698 "services/words-module/Chapter 3/Lexer.w"
void Lexer__feed_triplet(inchar32_t last_cr, inchar32_t cr, inchar32_t next_cr) {
	lxs_previous_char_in_raw_feed = last_cr;
	int space = FALSE;
	if (Lexer__is_punctuation(cr)) space = TRUE;
	if ((space) && (lxs_literal_mode)) space = FALSE;
	if ((space) && (cr != '[') && (cr != ']')) {
		if (next_cr == '/') space = FALSE;
		else {
			int lc = 0, nc = 0;
			if (Characters__isdigit(last_cr)) lc = 1;
			if ((last_cr >= 'a') && (last_cr <= 'z')) lc = 2;
			if (Characters__isdigit(next_cr)) nc = 1;
			if (next_cr == '-') nc = 1;
			if ((next_cr >= 'a') && (next_cr <= 'z')) nc = 2;
			if ((lc == 1) && (nc == 1)) space = FALSE;
			if ((cr == '.') && (lc > 0) && (nc > 0)) space = FALSE;
			if ((lexer_break_at_slashes) && (cr == '/')) space = TRUE;
		}
	}
	if (space) {
		Lexer__feed_char_into_lexer(' ');
		Lexer__feed_char_into_lexer(cr); 
		if (lxs_literal_mode == FALSE) Lexer__feed_char_into_lexer(' ');
	} else Lexer__feed_char_into_lexer(cr);

	if ((cr == '\n') && (lexer_position.file_of_origin))
		lexer_position.line_number++;
}

#line 781 "services/words-module/Chapter 3/Lexer.w"
void Lexer__go_deeper(char *why) {
	lxs_scanning_text_depth++;
	if (TRACE_FEEDER) PRINT("+1 to %d because %s ", lxs_scanning_text_depth, why);
	
{
#line 796 "services/words-module/Chapter 3/Lexer.w"
	if (lxs_scanning_text_depth <= 1) { lxs_literal_mode = FALSE; }
	else { lxs_literal_mode = TRUE; lxs_kind_of_word = STRING_KW; }

}
#line 784 "services/words-module/Chapter 3/Lexer.w"
;
}

#line 787 "services/words-module/Chapter 3/Lexer.w"
void Lexer__go_shallower(char *why) {
	if (lxs_scanning_text_depth > 0) {
		lxs_scanning_text_depth--;
		if (TRACE_FEEDER) PRINT("-1 to %d because %s ", lxs_scanning_text_depth, why);
	}
	
{
#line 796 "services/words-module/Chapter 3/Lexer.w"
	if (lxs_scanning_text_depth <= 1) { lxs_literal_mode = FALSE; }
	else { lxs_literal_mode = TRUE; lxs_kind_of_word = STRING_KW; }

}
#line 792 "services/words-module/Chapter 3/Lexer.w"
;
}

#line 827 "services/words-module/Chapter 3/Lexer.w"
void Lexer__feed_char_into_lexer(inchar32_t c) {
	if (TRACE_FEEDER) PRINT("%d%c %c ",
		lxs_scanning_text_depth, (lxs_literal_mode)?'L':'_', c);
	Lexer__ensure_lexer_hwm_can_be_raised_by(MAX_WORD_LENGTH, TRUE);
	if (lxs_literal_mode) {
	    
{
#line 1114 "services/words-module/Chapter 3/Lexer.w"
    switch(lxs_kind_of_word) {
        case COMMENT_KW:
    		if (c == COMMENT_BEGIN) lxs_comment_nesting++;
	    	if (c == COMMENT_END) {
	    	    lxs_comment_nesting--;
	    	    if (lxs_comment_nesting == 0) lxs_literal_mode = FALSE;
	    	}
            break;
        case STRING_KW:
            if (c == STRING_END) {
                lxs_string_soak_up_spaces_mode = FALSE;
                Lexer__go_shallower("STRING_END reached");
                *(lexer_hwm++) = c; 
            }
            break;
        case I6_INCLUSION_KW:
            if ((c == INFORM6_ESCAPE_END_2) &&
                (lxs_previous_char_in_raw_feed == INFORM6_ESCAPE_END_1)) {
                lexer_hwm--; 
                lxs_literal_mode = FALSE;
            }
            break;
        default: internal_error("in unknown literal mode");
    }
	if (lxs_literal_mode == FALSE) c = ' '; 

}
#line 832 "services/words-module/Chapter 3/Lexer.w"
;
    	if (lxs_kind_of_word == STRING_KW) {
    	    
{
#line 1164 "services/words-module/Chapter 3/Lexer.w"
    if (lexer_divide_strings_at_text_substitutions) {
    	if ((c == TEXT_SUBSTITUTION_BEGIN) && (lxs_scanning_text_depth % 2 == 0)) {
    		if (lxs_scanning_text_depth == 0) {
    			Lexer__feed_char_into_lexer(STRING_END); 
		        Lexer__feed_char_into_lexer(' ');
		        Lexer__feed_char_into_lexer(TEXT_SUBSTITUTION_SEPARATOR); 
		        c = ' '; 
		        Lexer__go_deeper("begin substitution at 0");
		    } else {
		    	Lexer__go_deeper("begin substitution at even depth > 0");
	        }
	    }
    }

}
#line 834 "services/words-module/Chapter 3/Lexer.w"
;
	        
{
#line 947 "services/words-module/Chapter 3/Lexer.w"
    if (lxs_string_soak_up_spaces_mode) {
        switch(c) {
            case ' ': case '\t': c = *(lexer_hwm-1); lexer_hwm--; break;
            case '\n':
                *(lexer_hwm-1) = NEWLINE_IN_STRING;
                c = NEWLINE_IN_STRING;
                break;
            default: lxs_string_soak_up_spaces_mode = FALSE; break;
        }
    }
    if (c == '\n') {
        while (is_whitespace(*(lexer_hwm-1))) lexer_hwm--;
        lxs_string_soak_up_spaces_mode = TRUE;
    }

}
#line 835 "services/words-module/Chapter 3/Lexer.w"
;
	    }
	}

    
	if ((lxs_literal_mode == FALSE) && (is_whitespace(c))) {
	    
{
#line 872 "services/words-module/Chapter 3/Lexer.w"
	if (c == '\t') {
        lxs_number_of_tab_stops++;
	    if (lxs_most_significant_space_char != '\n') lxs_most_significant_space_char = '\t';
	}
	if (c == '\n') {
	    lxs_number_of_tab_stops = 0;
		lxs_most_significant_space_char = '\n';
    }

}
#line 841 "services/words-module/Chapter 3/Lexer.w"
;
	    if (lexer_word != lexer_hwm) 
{
#line 972 "services/words-module/Chapter 3/Lexer.w"
    *lexer_hwm++ = 0; 

    if ((lexer_wait_for_dashes) && (Wide__cmp(lexer_word, U"----") == 0))
        lexer_wait_for_dashes = FALSE; 

    if ((lexer_wait_for_dashes == FALSE) && (lxs_kind_of_word != COMMENT_KW)) {
        
{
#line 998 "services/words-module/Chapter 3/Lexer.w"
    int len = Wide__len(lexer_word), max_len = MAX_WORD_LENGTH;
    if (lxs_kind_of_word == STRING_KW) max_len = MAX_STRING_LENGTH;
    if (lxs_kind_of_word == I6_INCLUSION_KW) max_len = MAX_VERBATIM_LENGTH;

    if (len > max_len) {
        lexer_word[max_len] = 0; 
		if (lxs_kind_of_word == STRING_KW) {
			Lexer__lexer_problem_handler(STRING_TOO_LONG_LEXERERROR, NULL, lexer_word);
		} else if (lxs_kind_of_word == I6_INCLUSION_KW) {
			lexer_word[100] = 0; 
			Lexer__lexer_problem_handler(I6_TOO_LONG_LEXERERROR, NULL, lexer_word);
		} else {
			Lexer__lexer_problem_handler(WORD_TOO_LONG_LEXERERROR, NULL, lexer_word);
		}
    }

}
#line 978 "services/words-module/Chapter 3/Lexer.w"
;
        
{
#line 1033 "services/words-module/Chapter 3/Lexer.w"
    lw_array[lexer_wordcount].lw_rawtext = lexer_word;
    lw_array[lexer_wordcount].lw_source = lexer_position;

    if (lxs_kind_of_word == ORDINARY_KW) {
        int i;
        lw_array[lexer_wordcount].lw_text = lexer_hwm;
        for (i=0; lexer_word[i]; i++) *(lexer_hwm++) = Characters__tolower(lexer_word[i]);
        *(lexer_hwm++) = 0;
    } else {
        lw_array[lexer_wordcount].lw_text = lw_array[lexer_wordcount].lw_rawtext;
    }

    Vocabulary__identify_word(lexer_wordcount); 

    lexer_wordcount++;
    Lexer__ensure_space_up_to(lexer_wordcount);

}
#line 979 "services/words-module/Chapter 3/Lexer.w"
;
    }

    
	lexer_word = lexer_hwm;
	lxs_this_word_is_empty_so_far = TRUE;
    lxs_kind_of_word = ORDINARY_KW;

}
#line 842 "services/words-module/Chapter 3/Lexer.w"
;
		if (c == '\n') 
{
#line 905 "services/words-module/Chapter 3/Lexer.w"
	if (lxs_this_line_is_empty_so_far) {
		for (int i=0; PARAGRAPH_BREAK[i]; i++)
			Lexer__feed_char_into_lexer(PARAGRAPH_BREAK[i]);
		Lexer__feed_char_into_lexer(' ');
	}
	lxs_this_line_is_empty_so_far = TRUE;

}
#line 843 "services/words-module/Chapter 3/Lexer.w"
;
	} else {
		
{
#line 922 "services/words-module/Chapter 3/Lexer.w"
	if (lxs_scanning_text_depth > 0) {
		if (lxs_scanning_text_depth % 2 == 1) {
			if (c == INNER_STRING_BEGIN) {
				if (lxs_scanning_text_depth == 1) c = STRING_BEGIN;
				Lexer__go_deeper("inner-open found at odd depth");
			}
		} else {
			if (c == INNER_STRING_END) {
				if (lxs_scanning_text_depth == 2) c = STRING_END;
				Lexer__go_shallower("inner-end found at even depth");
			}
		}
	}

}
#line 845 "services/words-module/Chapter 3/Lexer.w"
;
		
		*(lexer_hwm++) = c;

		
{
#line 1200 "services/words-module/Chapter 3/Lexer.w"
    if (lexer_divide_strings_at_text_substitutions) {
    	if ((c == TEXT_SUBSTITUTION_END) && (lxs_scanning_text_depth % 2 == 1)) {
	        if (lxs_scanning_text_depth == 1) {
				Lexer__go_shallower("end substitution at 1");
				*(lexer_hwm-1) = TEXT_SUBSTITUTION_SEPARATOR; 
				Lexer__feed_char_into_lexer(' '); 
				Lexer__feed_char_into_lexer(STRING_BEGIN); 
			} else {
				Lexer__go_shallower("end substitution at odd depth > 1");
			}
		}
	}

}
#line 849 "services/words-module/Chapter 3/Lexer.w"
;

		if (lxs_this_word_is_empty_so_far) {
			
{
#line 889 "services/words-module/Chapter 3/Lexer.w"
    if (((lxs_this_line_is_empty_so_far) || (lxs_most_significant_space_char == '\n'))
    	&& (lxs_number_of_tab_stops >= 1))
    	lw_array[lexer_wordcount].lw_break =
    		Lexer__break_char_for_indents(lxs_number_of_tab_stops); 
    else
        lw_array[lexer_wordcount].lw_break = lxs_most_significant_space_char;

    lxs_most_significant_space_char = ' '; 
    lxs_number_of_tab_stops = 0;

}
#line 852 "services/words-module/Chapter 3/Lexer.w"
;
			
{
#line 1072 "services/words-module/Chapter 3/Lexer.w"
    switch(c) {
        case COMMENT_BEGIN:
            lxs_literal_mode = TRUE; lxs_kind_of_word = COMMENT_KW;
            lxs_comment_nesting = 1;
            break;
        case STRING_BEGIN:
            lxs_literal_mode = TRUE; lxs_kind_of_word = STRING_KW;
            break;
        case INFORM6_ESCAPE_BEGIN_2:
            if ((lxs_previous_char_in_raw_feed != INFORM6_ESCAPE_BEGIN_1) ||
            	(lexer_allow_I6_escapes == FALSE)) break;
            lxs_literal_mode = TRUE; lxs_kind_of_word = I6_INCLUSION_KW;
            
            if (lexer_wordcount > 0) { 
                lw_array[lexer_wordcount-1].lw_text = U"(-"; 
                lw_array[lexer_wordcount-1].lw_rawtext = U"(-";
                Vocabulary__identify_word(lexer_wordcount-1); 
            }
            lexer_hwm--; 
            break;
    }

}
#line 853 "services/words-module/Chapter 3/Lexer.w"
;
		}

		lxs_this_word_is_empty_so_far = FALSE;
		lxs_this_line_is_empty_so_far = FALSE;
	}
	if (TRACE_FEEDER) PRINT("\n");
}

#line 1234 "services/words-module/Chapter 3/Lexer.w"
wording Lexer__splice_words(wording W) {
	int L = Wordings__length(W);
	Lexer__ensure_space_up_to(lexer_wordcount + L);
	for (int i=0; i<L; i++)
		Lexer__word_copy(lexer_wordcount+i, Wordings__first_wn(W)+i);
	wording N = Wordings__new(lexer_wordcount, lexer_wordcount + L - 1);
	lexer_wordcount += L;
	return N;
}

#line 1251 "services/words-module/Chapter 3/Lexer.w"
void Lexer__lexer_problem_handler(int err, text_stream *details, inchar32_t *word) {
	#ifdef PROBLEM_WORDS_CALLBACK
	PROBLEM_WORDS_CALLBACK(err, details, word);
	#endif
	#ifndef PROBLEM_WORDS_CALLBACK
	if (err == MEMORY_OUT_LEXERERROR)
		Errors__fatal("Out of memory: unable to create lexer workspace");
	TEMPORARY_TEXT(word_t)
	if (word) WRITE_TO(word_t, "%w", word);
	switch (err) {
		case STRING_TOO_LONG_LEXERERROR:
			Errors__with_text("Too much text in quotation marks: %S", word_t);
            break;
		case WORD_TOO_LONG_LEXERERROR:
			Errors__with_text("Word too long: %S", word_t);
			break;
		case I6_TOO_LONG_LEXERERROR:
			Errors__with_text("I6 inclusion too long: %S", word_t);
			break;
		case STRING_NEVER_ENDS_LEXERERROR:
			Errors__with_text("Quoted text never ends: %S", details);
			break;
		case COMMENT_NEVER_ENDS_LEXERERROR:
			Errors__with_text("Square-bracketed text never ends: %S", details);
			break;
		case I6_NEVER_ENDS_LEXERERROR:
			Errors__with_text("I6 inclusion text never ends: %S", details);
			break;
		default:
			internal_error("unknown lexer error");
    }
	DISCARD_TEXT(word_t)
	#endif
}

#line 1290 "services/words-module/Chapter 3/Lexer.w"
void Lexer__log_lexer_output(void) {
	LOG("Entire lexer output to date:\n");
	for (int i=0; i<lexer_wordcount; i++)
		LOG("%d: <%+N> <%N> <%02x>\n", i, i, i, Lexer__break_before(i));
	LOG("------\n");
}

#line 46 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__new(int A, int B) {
	return (wording) { A, B };
}

#line 50 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__one_word(int A) {
	return (wording) { A, A };
}

#line 58 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__up_to(wording W, int last_wn) {
	if (Wordings__empty(W)) return W;
	W.word_B = last_wn;
	return W;
}

#line 64 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__from(wording W, int first_wn) {
	if (Wordings__empty(W)) return W;
	W.word_A = first_wn;
	return W;
}

#line 73 "services/words-module/Chapter 3/Wordings.w"
int Wordings__length(wording W) {
	if (Wordings__empty(W)) return 0;
	return W.word_B - W.word_A + 1;
}

#line 78 "services/words-module/Chapter 3/Wordings.w"
int Wordings__phrasual_length(wording W) {
	if (Wordings__empty(W)) return 0;
	int bl = 0, n = 0;
	LOOP_THROUGH_WORDING(i, W) {
		if ((Lexer__word(i) == OPENBRACKET_V) || (Lexer__word(i) == OPENBRACE_V)) bl++;
		if ((Lexer__word(i) == CLOSEBRACKET_V) || (Lexer__word(i) == CLOSEBRACE_V)) bl--;
		if (bl == 0) n++;
	}
	return n;
}

#line 89 "services/words-module/Chapter 3/Wordings.w"
int Wordings__first_wn(wording W) {
	return W.word_A;
}

#line 93 "services/words-module/Chapter 3/Wordings.w"
int Wordings__last_wn(wording W) {
	return W.word_B;
}

#line 97 "services/words-module/Chapter 3/Wordings.w"
int Wordings__delta(wording W1, wording W2) {
	return W1.word_A - W2.word_A;
}

#line 106 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__truncate(wording W, int max) {
	if (Wordings__length(W) > max) W.word_B = W.word_A + max - 1;
	return W;
}

#line 111 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__first_word(wording W) {
	if (Wordings__empty(W)) return EMPTY_WORDING;
	W.word_B = W.word_A;
	return W;
}

#line 117 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__last_word(wording W) {
	if (Wordings__empty(W)) return EMPTY_WORDING;
	W.word_A = W.word_B;
	return W;
}

#line 123 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__trim_first_word(wording W) {
	if (Wordings__empty(W)) return EMPTY_WORDING;
	W.word_A++;
	if (W.word_A > W.word_B) return EMPTY_WORDING;
	return W;
}

#line 130 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__trim_last_word(wording W) {
	if (Wordings__empty(W)) return EMPTY_WORDING;
	W.word_B--;
	if (W.word_A > W.word_B) return EMPTY_WORDING;
	return W;
}

#line 137 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__trim_both_ends(wording W) {
	if (Wordings__empty(W)) return EMPTY_WORDING;
	W.word_A++; W.word_B--;
	if (W.word_A > W.word_B) return EMPTY_WORDING;
	return W;
}

#line 147 "services/words-module/Chapter 3/Wordings.w"
wording Wordings__union(wording W1, wording W2) {
	if (Wordings__empty(W1)) return W2;
	if (Wordings__empty(W2)) return W1;
	int w1 = W1.word_A; if (w1 > W2.word_A) w1 = W2.word_A; 
	int w2 = W1.word_B; if (w2 < W2.word_B) w2 = W2.word_B; 
	return Wordings__new(w1, w2);
}

#line 158 "services/words-module/Chapter 3/Wordings.w"
int Wordings__within(wording SMALL, wording BIG) {
	if ((Wordings__nonempty(SMALL)) && (Wordings__nonempty(BIG)) &&
		(SMALL.word_A >= BIG.word_A) && (SMALL.word_B <= BIG.word_B))
		return TRUE;
	return FALSE;
}

#line 165 "services/words-module/Chapter 3/Wordings.w"
source_location Wordings__location(wording W) {
	return Lexer__word_location(W.word_A);
}

#line 173 "services/words-module/Chapter 3/Wordings.w"
int Wordings__empty(wording W) {
	if ((W.word_A >= 0) && (W.word_B >= W.word_A)) return FALSE;
	return TRUE;
}

#line 178 "services/words-module/Chapter 3/Wordings.w"
int Wordings__nonempty(wording W) {
	if ((W.word_A >= 0) && (W.word_B >= W.word_A)) return TRUE;
	return FALSE;
}

#line 188 "services/words-module/Chapter 3/Wordings.w"
int Wordings__eq(wording W1, wording W2) {
	if ((W1.word_A == W2.word_A) && (W1.word_B == W2.word_B))
		return TRUE;
	return FALSE;
}

#line 201 "services/words-module/Chapter 3/Wordings.w"
int Wordings__match(wording W1, wording W2) {
	if ((W1.word_A >= 0) && (W1.word_B >= 0) &&
		(Wordings__match_inner(W1.word_A, W1.word_B, W2.word_A, W2.word_B)))
		return TRUE;
	return FALSE;
}

#line 208 "services/words-module/Chapter 3/Wordings.w"
int Wordings__starts_with(wording W, wording S) {
	if ((Wordings__nonempty(W)) && (Wordings__nonempty(S)) &&
		(Wordings__length(W) >= Wordings__length(S)) &&
		(Wordings__match_inner(W.word_A, W.word_A + S.word_B - S.word_A, S.word_A, S.word_B)))
		return TRUE;
	return FALSE;
}

#line 216 "services/words-module/Chapter 3/Wordings.w"
int Wordings__match_inner(int w1, int w2, int w3, int w4) {
	if (w4-w3 != w2-w1) return FALSE;
	if ((w1<0) || (w3<0)) return FALSE;
	for (int j=0; j<=w2-w1; j++)
		if (compare_words(w1+j, w3+j) == FALSE) return FALSE;
	return TRUE;
}

#line 227 "services/words-module/Chapter 3/Wordings.w"
int Wordings__match_cs(wording W1, wording W2) {
	if ((W1.word_A >= 0) && (W1.word_B >= 0) &&
		(Wordings__match_cs_inner(W1.word_A, W1.word_B, W2.word_A, W2.word_B)))
		return TRUE;
	return FALSE;
}

#line 234 "services/words-module/Chapter 3/Wordings.w"
int Wordings__match_cs_inner(int w1, int w2, int w3, int w4) {
	if (w4-w3 != w2-w1) return FALSE;
	if ((w1<0) || (w3<0)) return FALSE;
	for (int j=0; j<=w2-w1; j++)
		if (compare_words_cs(w1+j, w3+j) == FALSE) return FALSE;
	return TRUE;
}

#line 247 "services/words-module/Chapter 3/Wordings.w"
int Wordings__match_perhaps_quoted(wording W1, wording W2) {
	int w1 = W1.word_A, w2 = W1.word_B, w3 = W2.word_A, w4 = W2.word_B;
	if (w4-w3 != w2-w1) return FALSE;
	if ((w1<0) || (w3<0)) return FALSE;
	for (int j=0; j<=w2-w1; j++) {
		if (compare_words(w1+j, w3+j) == FALSE) {
			if ((Vocabulary__test_flags(w1+j, (TEXT_MC+TEXTWITHSUBS_MC))) &&
				(Vocabulary__test_flags(w3+j, (TEXT_MC+TEXTWITHSUBS_MC))) &&
				(Wide__cmp(Lexer__word_raw_text(w1+j), Lexer__word_raw_text(w3+j)) == 0))
				continue;
			return FALSE;
		}
	}
	return TRUE;
}

#line 267 "services/words-module/Chapter 3/Wordings.w"
int Wordings__strcmp(wording X, wording Y) {
	int x1 = X.word_A, x2 = X.word_B, y1 = Y.word_A, y2 = Y.word_B;
	if (x1 < 0) { if (y1 < 0) return 0; return -1; }
	if (y1 < 0) return 1;
	int n;
	int l1 = x2 - x1 + 1;
	int l2 = y2 - y1 + 1;
	for (n=0; (n<l1) && (n<l2); n++) {
		int delta = Wide__cmp(Lexer__word_text(x1 + n), Lexer__word_text(y1 + n));
		if (delta != 0) return delta;
	}
	return l1 - l2;
}

#line 286 "services/words-module/Chapter 3/Wordings.w"
int Wordings__paired_brackets(wording W) {
	if ((Lexer__word(Wordings__first_wn(W)) == OPENBRACKET_V) &&
		(Lexer__word(Wordings__last_wn(W)) == CLOSEBRACKET_V) &&
		(Wordings__mismatched_brackets(Wordings__trim_both_ends(W)) == FALSE))
		return TRUE;
	return FALSE;
}

#line 297 "services/words-module/Chapter 3/Wordings.w"
int Wordings__mismatched_brackets(wording W) {
	int bl = 0;
	LOOP_THROUGH_WORDING(i, W) {
		if ((Lexer__word(i) == OPENBRACKET_V) || (Lexer__word(i) == OPENBRACE_V)) bl++;
		if ((Lexer__word(i) == CLOSEBRACKET_V) || (Lexer__word(i) == CLOSEBRACE_V)) bl--;
		if (bl < 0) return TRUE;
	}
	if (bl != 0) return TRUE;
	return FALSE;
}

#line 311 "services/words-module/Chapter 3/Wordings.w"
int Wordings__top_level_comma(wording W) {
	int bl = 0;
	LOOP_THROUGH_WORDING(i, W) {
		if ((Lexer__word(i) == OPENBRACKET_V) || (Lexer__word(i) == OPENBRACE_V)) bl++;
		if ((Lexer__word(i) == CLOSEBRACKET_V) || (Lexer__word(i) == CLOSEBRACE_V)) bl--;
		if ((bl == 0) && (Lexer__word(i) == COMMA_V)) return TRUE;
	}
	return FALSE;
}

#line 332 "services/words-module/Chapter 3/Wordings.w"
int Wordings__last_word_of_formatted_text(wording W, int tab_flag) {
	if (Wordings__empty(W)) return -1;
	if (Wordings__length(W) == 1) return Wordings__first_wn(W);
	LOOP_THROUGH_WORDING(i, W)
		if (i > Wordings__first_wn(W))
			if (((tab_flag) && (Lexer__break_before(i) == '\t')) ||
				(Lexer__indentation_level(i) > 0) ||
				(Lexer__break_before(i) == '\n'))
					return i-1;
	return Wordings__last_wn(W);
}

#line 348 "services/words-module/Chapter 3/Wordings.w"
void Wordings__writer(OUTPUT_STREAM, char *format_string, wording W) {
	switch (format_string[0]) {
		case 'W': 
		case '-': 
{
#line 362 "services/words-module/Chapter 3/Wordings.w"
	LOOP_THROUGH_WORDING(j, W) {
		WRITE("%N", j);
		if (j<Wordings__last_wn(W)) WRITE(" ");
	}

}
#line 351 "services/words-module/Chapter 3/Wordings.w"
; break;
		case '+': 
{
#line 385 "services/words-module/Chapter 3/Wordings.w"
	LOOP_THROUGH_WORDING(j, W) {
		WRITE("%<N", j);
		int space = FALSE;
		if (j<Wordings__last_wn(W)) {
			space = TRUE;
			if (compare_word(j+1, COMMA_V)) space = FALSE;
			if (compare_word(j+1, COLON_V)) space = FALSE;
			if (compare_word(j+1, CLOSEBRACKET_V)) space = FALSE;
		}
		if (compare_word(j, OPENBRACKET_V)) space = FALSE;
		if (space) WRITE(" ");
	}

}
#line 352 "services/words-module/Chapter 3/Wordings.w"
; break;
		case '<': 
{
#line 406 "services/words-module/Chapter 3/Wordings.w"
	if (Wordings__empty(W)) {
		WRITE("<no text>");
	} else {
		LOOP_THROUGH_WORDING(i, W) {
			int space = TRUE;
			if (i == Wordings__first_wn(W)) space = FALSE;
			else {
				if (compare_word(i, COMMA_V)) space = FALSE;
				if (compare_word(i, COLON_V)) space = FALSE;
				if (compare_word(i, SEMICOLON_V)) space = FALSE;
				if (compare_word(i, CLOSEBRACE_V)) space = FALSE;
				if (compare_word(i, CLOSEBRACKET_V)) space = FALSE;
				if (compare_word(i-1, OPENBRACE_V)) space = FALSE;
				if (compare_word(i-1, OPENBRACKET_V)) space = FALSE;
			}
			if (space) WRITE(" ");
			inchar32_t *p = Lexer__word_raw_text(i);
			int L = Wide__len(p);
			if (L > STRING_TOLERANCE_LIMIT+5) {
				for (int j=0; j<STRING_TOLERANCE_LIMIT/2; j++) PUT(p[j]);
				WRITE(" [...] ");
				for (int j=STRING_TOLERANCE_LIMIT/2; j>0; j--) PUT(p[L-j]);
			} else {
				WRITE("%w", p);
			}
			if ((i >= Wordings__first_wn(W)+1) && (compare_word(i-1, OPENI6_V))) {
				WRITE("-)");
			}
		}
	}

}
#line 353 "services/words-module/Chapter 3/Wordings.w"
; break;
		case '~': 
{
#line 443 "services/words-module/Chapter 3/Wordings.w"
	LOOP_THROUGH_WORDING(j, W) {
		inchar32_t *str = Lexer__word_raw_text(j);
		if (j>Wordings__first_wn(W)) WRITE(" ");
		for (int k=0; str[k] != 0; k++) {
			inchar32_t c = str[k];
			switch (c) {
				case '@': WRITE("@@"); break;
				case '"': WRITE("~"); break;
				case '^': WRITE("[cr]"); break;
				case '\\': WRITE("[backslash]"); break;
				default: PUT(c);
			}
		}
	}

}
#line 354 "services/words-module/Chapter 3/Wordings.w"
; break;
		default: internal_error("bad %W modifier");
	}
}

#line 25 "services/words-module/Chapter 3/Text From Files.w"
source_file *TextFromFiles__new_sf(filename *F, FILE *handle, void *W_void, general_pointer ref, int mode) {
	source_file *sf = CREATE(source_file);
	sf->words_of_source = 0;
	sf->words_of_quoted_text = 0;
	sf->ufb = TextFiles__create_filtered_ufb(mode);
	sf->your_ref = ref;
	sf->name = F;
	sf->handle = handle;
	sf->body_text = Str__new();
	sf->torn_off_documentation = Str__new();
	sf->tangled = Str__new();
	sf->tangled_position = -1;
	#ifdef LITERATE_MODULE
	if (W_void) {
		ls_web *W = (ls_web *) W_void;
		if (Str__len(Bibliographic__get_datum(W, TL_IS_4785)) > 0)
			WRITE_TO(sf->tangled, "%S of %S by %S begins here.\n\n",
				Bibliographic__get_datum(W, TL_IS_4786),
				Bibliographic__get_datum(W, TL_IS_4787),
				Bibliographic__get_datum(W, TL_IS_4788));
		else
			WRITE_TO(sf->tangled, "%S by %S begins here.\n\n",
				Bibliographic__get_datum(W, TL_IS_4789),
				Bibliographic__get_datum(W, TL_IS_4790));
		if (Str__len(Bibliographic__get_datum(W, TL_IS_4791)) > 0)
			WRITE_TO(sf->tangled, "\"%S\"\n\n",
				Bibliographic__get_datum(W, TL_IS_4792));
		Tangler__tangle_web(sf->tangled, W, NULL, TangleTargets__primary_target(W));
		WRITE_TO(sf->tangled, "\n%S ends here.\n\n",
			Bibliographic__get_datum(W, TL_IS_4793));
		sf->tangled_position = 0;
	}
	#endif
	return sf;
}

#line 61 "services/words-module/Chapter 3/Text From Files.w"
inchar32_t TextFromFiles__next_char(source_file *sf) {
	if (sf->tangled_position < 0) {
		return TextFiles__utf8_fgetc(sf->handle, NULL, &(sf->ufb));
	} else {
		inchar32_t c = Str__get_at(sf->tangled, sf->tangled_position++);
		if (c == 0) return CH32EOF;
		return c;
	}
}

#line 85 "services/words-module/Chapter 3/Text From Files.w"
source_file *TextFromFiles__feed_open_file_into_lexer(filename *F, FILE *handle,
	void *W, text_stream *leaf, int documentation_only, general_pointer ref, int mode,
	int expanding) {
	source_file *sf = TextFromFiles__new_sf(F, handle, W, ref, mode);
	inchar32_t cr, last_cr, next_cr, read_cr, newline_char = 0;
	int torn_off = FALSE;

	source_location top_of_file;
	top_of_file.file_of_origin = sf;
	top_of_file.line_number = 1;

	Lexer__feed_begins(top_of_file);
	lexer_divide_strings_at_text_substitutions = expanding;
	if (documentation_only) lexer_wait_for_dashes = TRUE;

	last_cr = ' '; cr = ' '; next_cr = TextFromFiles__next_char(sf);
	if (next_cr == 0xFEFF) next_cr = TextFromFiles__next_char(sf); 
	if (next_cr != CH32EOF)
		while (((read_cr = TextFromFiles__next_char(sf)), next_cr) != CH32EOF) {
			last_cr = cr; cr = next_cr; next_cr = read_cr;
			switch(cr) {
				case '\x0a':
					if (newline_char == '\x0d') {
						newline_char = 0; continue; 
					}
					newline_char = cr; cr = '\n'; 
					break;
				case '\x0d':
					if (newline_char == '\x0a') {
						newline_char = 0; continue; 
					}
					newline_char = cr; cr = '\n'; 
					break;
				default:
					newline_char = 0;
					break;
			}
			if (torn_off) {
				PUT_TO(sf->torn_off_documentation, cr);
			} else {
				PUT_TO(sf->body_text, cr);
				Lexer__feed_triplet(last_cr, cr, next_cr);
				torn_off = Lexer__detect_tear_off();
			}
		}

    sf->text_read = Lexer__feed_ends(TRUE, leaf);

    
{
#line 142 "services/words-module/Chapter 3/Text From Files.w"
	LOOP_THROUGH_WORDING(wc, sf->text_read)
    	sf->words_of_source += TextFromFiles__word_count(wc);

}
#line 133 "services/words-module/Chapter 3/Text From Files.w"
;
	if (torn_off) 
{
#line 146 "services/words-module/Chapter 3/Text From Files.w"
	Str__trim_white_space(sf->torn_off_documentation);
	if (Str__get_first_char(sf->torn_off_documentation) == '\n')
		Str__delete_first_character(sf->torn_off_documentation);
	PUT_TO(sf->torn_off_documentation, '\n');
	Str__trim_white_space(sf->body_text);
	int quads = 0, i = Str__len(sf->body_text)-1;
	for (; i >= 0; i--) {
		if ((Str__get_at(sf->body_text, i) == '-') &&
			(Str__get_at(sf->body_text, i+1) == '-') &&
			(Str__get_at(sf->body_text, i+2) == '-') &&
			(Str__get_at(sf->body_text, i+3) == '-')) {
			i--; quads++;
			break;
		}
	}
	for (; i >= 0; i--) {
		if ((Str__get_at(sf->body_text, i) == '-') &&
			(Str__get_at(sf->body_text, i+1) == '-') &&
			(Str__get_at(sf->body_text, i+2) == '-') &&
			(Str__get_at(sf->body_text, i+3) == '-')) {
			i--; quads++;
			break;
		}
	}
	if (quads == 2) Str__truncate(sf->body_text, i);

}
#line 134 "services/words-module/Chapter 3/Text From Files.w"
;
    return sf;
}

#line 175 "services/words-module/Chapter 3/Text From Files.w"
source_file *TextFromFiles__feed_into_lexer(filename *F, general_pointer ref) {
	FILE *handle = Filenames__fopen(F, "r");
	if (handle == NULL) return NULL;
	source_file *sf = TextFromFiles__feed_open_file_into_lexer(F, handle, NULL,
		Filenames__get_leafname(F), FALSE, ref, UNICODE_UFBHM, FALSE);
	fclose(handle);
	return sf;
}

#line 184 "services/words-module/Chapter 3/Text From Files.w"
source_file *TextFromFiles__feed_into_lexer_expanding(filename *F, general_pointer ref) {
	FILE *handle = Filenames__fopen(F, "r");
	if (handle == NULL) return NULL;
	source_file *sf = TextFromFiles__feed_open_file_into_lexer(F, handle, NULL,
		Filenames__get_leafname(F), FALSE, ref, UNICODE_UFBHM, TRUE);
	fclose(handle);
	return sf;
}

#line 194 "services/words-module/Chapter 3/Text From Files.w"
int TextFromFiles__word_count(int wc) {
	int N = 0;
	inchar32_t *p = Lexer__word_text(wc);
	if (*p == '"') {
		
		p++; 
		while (*p != 0) {
			while ((*p == ' ') || (*p == NEWLINE_IN_STRING)) p++; 
			if ((*p == '"') || (*p == 0)) break; 
			N++; 
			while ((*p != ' ') && (*p != NEWLINE_IN_STRING)
				&& (*p != '"') && (*p != 0)) p++; 
		}
	} else {
		
		if (Lexer__word(wc) != PARBREAK_V)
			for (; *p != 0; p++)
				if ((Lexer__is_punctuation(*p) == FALSE) && (*p != '|')) {
					N++;
					break;
				}
	}
	return N;
}

#line 223 "services/words-module/Chapter 3/Text From Files.w"
int TextFromFiles__total_word_count(source_file *sf) {
	if (sf == NULL) return 0;
	return sf->words_of_source + sf->words_of_quoted_text;
}

#line 228 "services/words-module/Chapter 3/Text From Files.w"
int TextFromFiles__last_lexed_word(source_file *sf) {
	return Wordings__last_wn(sf->text_read);
}

#line 232 "services/words-module/Chapter 3/Text From Files.w"
text_stream *TextFromFiles__torn_off_documentation(source_file *sf) {
	return sf->torn_off_documentation;
}

#line 242 "services/words-module/Chapter 3/Text From Files.w"
filename *TextFromFiles__get_filename(source_file *sf) {
	if (sf == NULL) internal_error("tried to read filename of null source file");
	return sf->name;
}

#line 247 "services/words-module/Chapter 3/Text From Files.w"
source_file *TextFromFiles__filename_to_source_file(text_stream *name2) {
	int l2 = Str__len(name2);
	source_file *sf;
	LOOP_OVER(sf, source_file) {
		TEMPORARY_TEXT(name1)
		WRITE_TO(name1, "%f", sf->name);
		int l1 = Str__len(name1);
		int minl = (l1<l2)?l1:l2;
		if (Str__suffix_eq(name1, name2, minl)) return sf;
	}
	return NULL;
}

#line 19 "services/words-module/Chapter 3/Feeds.w"
feed_t Feeds__begin(void) {
	return (feed_t) lexer_wordcount;
}
wording Feeds__end(feed_t id) {
	return Wordings__new((int) id, lexer_wordcount-1);
}

#line 30 "services/words-module/Chapter 3/Feeds.w"
wording Feeds__feed_C_string(inchar32_t *text) {
	return Feeds__feed_C_string_full(text, FALSE, NULL, FALSE);
}

#line 34 "services/words-module/Chapter 3/Feeds.w"
wording Feeds__feed_text(text_stream *text) {
	return Feeds__feed_text_full(text, FALSE, NULL);
}

#line 38 "services/words-module/Chapter 3/Feeds.w"
wording Feeds__feed_C_string_expanding_strings(inchar32_t *text) {
	return Feeds__feed_C_string_full(text, TRUE, NULL, FALSE);
}

#line 42 "services/words-module/Chapter 3/Feeds.w"
wording Feeds__feed_text_expanding_strings(text_stream *text) {
	return Feeds__feed_text_full(text, TRUE, NULL);
}

#line 46 "services/words-module/Chapter 3/Feeds.w"
wording Feeds__feed_text_punctuated(text_stream *text, inchar32_t *pmarks) {
	wording W = Feeds__feed_text_full(text, FALSE, pmarks);
	return W;
}

#line 55 "services/words-module/Chapter 3/Feeds.w"
wording Feeds__feed_C_string_full(inchar32_t *text, int expand, inchar32_t *nonstandard,
	int break_at_slashes) {
	
{
#line 82 "services/words-module/Chapter 3/Feeds.w"
	Lexer__feed_begins(Lexer__as_if_from_nowhere());
	lexer_divide_strings_at_text_substitutions = expand;
	lexer_allow_I6_escapes = TRUE;
	if (nonstandard) {
		lexer_punctuation_marks = nonstandard;
		lexer_allow_I6_escapes = FALSE;
	} else
		lexer_punctuation_marks = STANDARD_PUNCTUATION_MARKS;

}
#line 57 "services/words-module/Chapter 3/Feeds.w"
;
	lexer_break_at_slashes = break_at_slashes;
	for (int i=0; text[i] != 0; i++) {
		inchar32_t last_cr, cr, next_cr;
		if (i > 0) last_cr = text[i-1]; else last_cr = CH32EOF;
		cr = text[i];
		if (cr != 0) next_cr = text[i+1]; else next_cr = CH32EOF;
		Lexer__feed_triplet(last_cr, cr, next_cr);
	}
	
{
#line 92 "services/words-module/Chapter 3/Feeds.w"
    wording LEXW = Lexer__feed_ends(FALSE, NULL);
	Vocabulary__identify_word_range(LEXW);
	return LEXW;

}
#line 66 "services/words-module/Chapter 3/Feeds.w"
;
}

#line 69 "services/words-module/Chapter 3/Feeds.w"
wording Feeds__feed_text_full(text_stream *text, int expand, inchar32_t *nonstandard) {
	
{
#line 82 "services/words-module/Chapter 3/Feeds.w"
	Lexer__feed_begins(Lexer__as_if_from_nowhere());
	lexer_divide_strings_at_text_substitutions = expand;
	lexer_allow_I6_escapes = TRUE;
	if (nonstandard) {
		lexer_punctuation_marks = nonstandard;
		lexer_allow_I6_escapes = FALSE;
	} else
		lexer_punctuation_marks = STANDARD_PUNCTUATION_MARKS;

}
#line 70 "services/words-module/Chapter 3/Feeds.w"
;
	for (int i=0, L=Str__len(text); i<L; i++) {
		inchar32_t last_cr, cr, next_cr;
		if (i > 0) last_cr = Str__get_at(text, i-1); else last_cr = CH32EOF;
		cr = Str__get_at(text, i);
		if (cr != 0) next_cr = Str__get_at(text, i+1); else next_cr = CH32EOF;
		Lexer__feed_triplet(last_cr, cr, next_cr);
	}
	
{
#line 92 "services/words-module/Chapter 3/Feeds.w"
    wording LEXW = Lexer__feed_ends(FALSE, NULL);
	Vocabulary__identify_word_range(LEXW);
	return LEXW;

}
#line 78 "services/words-module/Chapter 3/Feeds.w"
;
}

#line 102 "services/words-module/Chapter 3/Feeds.w"
wording Feeds__feed_wording(wording W) {
	return Lexer__splice_words(W);
}

#line 12 "services/words-module/Chapter 3/Identifiers.w"
int Identifiers__valid(inchar32_t *p) {
	if ((Wide__len(p) == 0) || (Wide__len(p) > 31)) return FALSE;
	for (int i=0; p[i]; i++)
		if ((Characters__isdigit(p[i]) == 0) && (Characters__isalpha(p[i]) == 0)
			&& (p[i] != '_'))
			return FALSE;
	if (Characters__isdigit(p[0])) return FALSE;
	return TRUE;
}

#line 25 "services/words-module/Chapter 3/Identifiers.w"
void Identifiers__purify(text_stream *identifier) {
	LOOP_THROUGH_TEXT(pos, identifier) {
		inchar32_t x = Str__get(pos);
		if (!(((x >= '0') && (x <= '9')) ||
			((x >= 'a') && (x <= 'z')) || ((x >= 'A') && (x <= 'Z')) || (x == '_')))
			Str__put(pos, '_');
	}
}

#line 55 "services/words-module/Chapter 3/Identifiers.w"
void Identifiers__compose(text_stream *identifier, int nature_character,
	int id_number, wording W) {
	Str__clear(identifier);
	WRITE_TO(identifier, "%c%d", nature_character, id_number);
	if (Wordings__nonempty(W)) {
		LOOP_THROUGH_WORDING(j, W) {
			
			if (Wide__len(Lexer__word_text(j)) > 30)
				WRITE_TO(identifier, " etc");
			else WRITE_TO(identifier, " %N", j);
			if (Str__len(identifier) > 32) break;
		}
	}
	Str__truncate(identifier, 28); 
	Identifiers__purify(identifier);
}

#line 72 "services/words-module/Chapter 3/Identifiers.w"
void Identifiers__compose_numberless(text_stream *identifier, text_stream *prefix,
	wording W) {
	Str__copy(identifier, prefix);
	if (Wordings__nonempty(W)) {
		LOOP_THROUGH_WORDING(j, W) {
			
			if (Wide__len(Lexer__word_text(j)) > 30)
				WRITE_TO(identifier, " etc");
			else WRITE_TO(identifier, " %N", j);
			if (Str__len(identifier) > 32) break;
		}
	}
	Str__truncate(identifier, 28); 
	Identifiers__purify(identifier);
}

#line 30 "services/words-module/Chapter 4/Nonterminals.w"
void Nonterminals__register(void) {
	
	Inweb_InC_register_nonterminals();
	
	nonterminal *nt;
	LOOP_OVER(nt, nonterminal)
		if ((nt->marked_internal) && (nt->internal_definition == NULL))
			internal_error("internal nonterminal has no definition function");
}

#line 173 "services/words-module/Chapter 4/Nonterminals.w"
nonterminal *Nonterminals__detect(vocabulary_entry *name_word) {
	nonterminal *nt;
	LOOP_OVER(nt, nonterminal)
		if (name_word == nt->nonterminal_id)
			return nt;
	return NULL;
}

#line 184 "services/words-module/Chapter 4/Nonterminals.w"
nonterminal *Nonterminals__find(vocabulary_entry *name_word) {
	nonterminal *nt = Nonterminals__detect(name_word);
	if (nt == NULL) {
		nt = CREATE(nonterminal);
		nt->nonterminal_id = name_word;

		nt->marked_internal = FALSE; 
		nt->internal_definition = NULL;
		nt->voracious = FALSE;

		nt->first_pl = NULL;
		nt->compositor_fn = NULL;
		nt->multiplicitous = FALSE;
		nt->number_words_by_production = FALSE; 
		nt->flag_words_in_production = 0; 

		for (int i=0; i<MAX_RANGES_PER_PRODUCTION; i++)
			nt->range_result[i] = EMPTY_WORDING;

		Optimiser__initialise_nonterminal_data(&(nt->opt));
		Instrumentation__initialise_nonterminal_data(&(nt->ins));
	}
	return nt;
}

#line 246 "services/words-module/Chapter 4/Nonterminals.w"
int most_recent_result = 0; 
void *most_recent_result_p = NULL; 

#line 265 "services/words-module/Chapter 4/Nonterminals.w"
void Nonterminals__make_numbering(nonterminal *nt) {
	nt->number_words_by_production = TRUE;
}

#line 274 "services/words-module/Chapter 4/Nonterminals.w"
void Nonterminals__flag_words_with(nonterminal *nt, unsigned int flags) {
	nt->flag_words_in_production = flags;
}

#line 282 "services/words-module/Chapter 4/Nonterminals.w"
void Nonterminals__note_word(vocabulary_entry *ve, nonterminal *nt, int pc) {
	ve->flags |= (nt->flag_words_in_production);
	if (nt->number_words_by_production) ve->literal_number_value = pc;
}

#line 13 "services/words-module/Chapter 4/Loading Preform.w"
NATURAL_LANGUAGE_WORDS_TYPE *primary_Preform_language = NULL;

#line 15 "services/words-module/Chapter 4/Loading Preform.w"
int LoadPreform__load(filename *F, NATURAL_LANGUAGE_WORDS_TYPE *L) {
	primary_Preform_language = L;
	wording W = LoadPreform__feed_from_Preform_file(F);
	if (Wordings__empty(W)) return 0;
	return LoadPreform__parse(W, L);
}

#line 29 "services/words-module/Chapter 4/Loading Preform.w"
wording LoadPreform__feed_from_Preform_file(filename *F) {
	feed_t id = Feeds__begin();
	if (TextFiles__read(F, FALSE,
		NULL, FALSE, LoadPreform__load_helper, NULL, NULL) == FALSE)
		return EMPTY_WORDING;
	return Feeds__end(id);
}

#line 37 "services/words-module/Chapter 4/Loading Preform.w"
void LoadPreform__load_helper(text_stream *item_name, text_file_position *tfp,
	void *unused_state) {
	WRITE_TO(item_name, "\n");
	Feeds__feed_text_punctuated(item_name, PREFORM_PUNCTUATION_MARKS);
}

#line 47 "services/words-module/Chapter 4/Loading Preform.w"
int LoadPreform__parse_text(text_stream *wd) {
	wording W = Feeds__feed_text_punctuated(wd, PREFORM_PUNCTUATION_MARKS);
	return LoadPreform__parse(W, primary_Preform_language);
}

#line 68 "services/words-module/Chapter 4/Loading Preform.w"
vocabulary_entry *AMPERSAND_V;
vocabulary_entry *BACKSLASH_V;
vocabulary_entry *CARET_V;
vocabulary_entry *COLONCOLONEQUALS_V;
vocabulary_entry *QUESTIONMARK_V;
vocabulary_entry *QUOTEQUOTE_V;
vocabulary_entry *SIXDOTS_V;
vocabulary_entry *THREEASTERISKS_V;
vocabulary_entry *THREEDOTS_V;
vocabulary_entry *THREEHASHES_V;
vocabulary_entry *UNDERSCORE_V;
vocabulary_entry *language_V;
vocabulary_entry *internal_V;

#line 82 "services/words-module/Chapter 4/Loading Preform.w"
vocabulary_entry *CAPITAL_K_V;
vocabulary_entry *CAPITAL_L_V;

#line 86 "services/words-module/Chapter 4/Loading Preform.w"
void LoadPreform__create_punctuation(void) {
	AMPERSAND_V        = Vocabulary__entry_for_text(U"&");
	BACKSLASH_V        = Vocabulary__entry_for_text(U"\\");
	CARET_V            = Vocabulary__entry_for_text(U"^");
	COLONCOLONEQUALS_V = Vocabulary__entry_for_text(U":" ":=");
	QUESTIONMARK_V     = Vocabulary__entry_for_text(U"?");
	QUOTEQUOTE_V       = Vocabulary__entry_for_text(U"\"\"");
	SIXDOTS_V          = Vocabulary__entry_for_text(U"......");
	THREEASTERISKS_V   = Vocabulary__entry_for_text(U"***");
	THREEDOTS_V        = Vocabulary__entry_for_text(U"...");
	THREEHASHES_V      = Vocabulary__entry_for_text(U"###");
	UNDERSCORE_V       = Vocabulary__entry_for_text(U"_");
	language_V         = Vocabulary__entry_for_text(U"language");
    internal_V         = Vocabulary__entry_for_text(U"internal");

	CAPITAL_K_V        = Vocabulary__entry_for_text(U"k");
	CAPITAL_L_V        = Vocabulary__entry_for_text(U"l");
}

#line 114 "services/words-module/Chapter 4/Loading Preform.w"
int LoadPreform__parse(wording W, NATURAL_LANGUAGE_WORDS_TYPE *L) {
	NATURAL_LANGUAGE_WORDS_TYPE *current_natural_language = L;
	int declarations = 0;
	LOOP_THROUGH_WORDING(wn, W) {
		if (Lexer__word(wn) == PARBREAK_V) continue;
		if ((Wordings__last_wn(W) >= wn+1) && (Lexer__word(wn) == language_V))
			
{
#line 135 "services/words-module/Chapter 4/Loading Preform.w"
	TEMPORARY_TEXT(lname)
	WRITE_TO(lname, "%W", Wordings__one_word(wn+1));
	NATURAL_LANGUAGE_WORDS_TYPE *nl = NULL;
	#ifdef PREFORM_LANGUAGE_FROM_NAME_WORDS_CALLBACK
	nl = PREFORM_LANGUAGE_FROM_NAME_WORDS_CALLBACK(lname);
	#endif
	if (nl == NULL) {
		LOG("Missing: %S\n", lname);
		PreformUtilities__production_error(NULL, NULL,
			"tried to define for missing language");
	}
	DISCARD_TEXT(lname)
	current_natural_language = nl;
	wn++;

}
#line 120 "services/words-module/Chapter 4/Loading Preform.w"

		else if ((Wordings__last_wn(W) >= wn+1) && (Lexer__word(wn+1) == internal_V))
			
{
#line 153 "services/words-module/Chapter 4/Loading Preform.w"
	nonterminal *nt = Nonterminals__find(Lexer__word(wn));
	if (nt->first_pl)
		PreformUtilities__production_error(nt, NULL,
			"nonterminal internal in one definition and regular in another");
	nt->marked_internal = TRUE;
	wn++;
	declarations++;

}
#line 122 "services/words-module/Chapter 4/Loading Preform.w"

		else if ((Wordings__last_wn(W) >= wn+2) && (Lexer__word(wn+1) == COLONCOLONEQUALS_V))
			
{
#line 171 "services/words-module/Chapter 4/Loading Preform.w"
	nonterminal *nt = Nonterminals__find(Lexer__word(wn));
	if (nt->marked_internal)
		PreformUtilities__production_error(nt, NULL,
			"nonterminal internal in one definition and regular in another");
	production_list *pl = LoadPreform__find_list_for_language(nt, current_natural_language);
	wn += 2; 
	int pc = 0;
	while (TRUE) {
		int x = wn;
		while ((x <= Wordings__last_wn(W)) && (Lexer__word(x) != STROKE_V) &&
			(Lexer__word(x) != PARBREAK_V)) x++;
		if (wn < x) {
			wording PW = Wordings__new(wn, x-1); wn = x;
			LoadPreform__add_production(LoadPreform__new_production(PW, nt, pc++), pl);
		}
		if ((wn > Wordings__last_wn(W)) || (Lexer__word(x) == PARBREAK_V)) break; 
		wn++; 
	}
	wn--;
	declarations++;

}
#line 124 "services/words-module/Chapter 4/Loading Preform.w"

		else PreformUtilities__production_error(NULL, NULL,
			"syntax error in Preform declarations");
	}
	Optimiser__optimise_counts();
	return declarations;
}

#line 211 "services/words-module/Chapter 4/Loading Preform.w"
production_list *LoadPreform__find_list_for_language(nonterminal *nt,
	NATURAL_LANGUAGE_WORDS_TYPE *L) {
	production_list *pl;
	for (pl = nt->first_pl; pl; pl = pl->next_pl)
		if (pl->definition_language == L)
			break;
	if (pl == NULL)	{
		pl = CREATE(production_list);
		pl->definition_language = L;
		pl->first_pr = NULL;
		pl->as_avinue = NULL;
		
{
#line 228 "services/words-module/Chapter 4/Loading Preform.w"
	if (nt->first_pl == NULL) nt->first_pl = pl;
	else {
		production_list *p = nt->first_pl;
		while ((p) && (p->next_pl)) p = p->next_pl;
		p->next_pl = pl;
	}

}
#line 222 "services/words-module/Chapter 4/Loading Preform.w"
;
	}
	return pl;
}

#line 241 "services/words-module/Chapter 4/Loading Preform.w"
void LoadPreform__add_production(production *pr, production_list *pl) {
	if (pl->first_pr == NULL) pl->first_pr = pr;
	else {
		production *p = pl->first_pr;
		while ((p) && (p->next_pr)) p = p->next_pr;
		p->next_pr = pr;
	}
}

#line 340 "services/words-module/Chapter 4/Loading Preform.w"
production *LoadPreform__new_production(wording W, nonterminal *nt, int pc) {
	production *pr = CREATE(production);
	pr->match_number = pc; 
	pr->next_pr = NULL;

	pr->no_ranges = 1; 

	Optimiser__initialise_production_data(&(pr->opt));
	Instrumentation__initialise_production_data(&(pr->ins));

	ptoken *head = NULL, *tail = NULL;
	
{
#line 374 "services/words-module/Chapter 4/Loading Preform.w"
	int result_count = 1;
	int negation_modifier = FALSE, lower_case_modifier = FALSE;
	int unescaped = TRUE;
	int bracing_mode = OUTSIDE_PTBRACE;
	ptoken *bracing_begins_at = NULL;
	int token_count = 0;
	LOOP_THROUGH_WORDING(i, W) {
		if (unescaped) 
{
#line 392 "services/words-module/Chapter 4/Loading Preform.w"
	if (Lexer__word(i) == CARET_V) { negation_modifier = TRUE; continue; }
	if (Lexer__word(i) == UNDERSCORE_V) { lower_case_modifier = TRUE; continue; }
	if (Lexer__word(i) == BACKSLASH_V) { unescaped = FALSE; continue; }
	switch (bracing_mode) {
		case OUTSIDE_PTBRACE:
			if (Lexer__word(i) == OPENBRACE_V) {
				bracing_mode = ABOUT_TO_OPEN_PTBRACE; continue;
			}
			break;
		case INSIDE_PTBRACE:
			if (Lexer__word(i) == CLOSEBRACE_V) {
				if (bracing_begins_at) 
{
#line 413 "services/words-module/Chapter 4/Loading Preform.w"
	int rnum = pr->no_ranges++;
	if ((i+2 <= Wordings__last_wn(W)) && (Lexer__word(i+1) == QUESTIONMARK_V) &&
		(Vocabulary__test_flags(i+2, NUMBER_MC))) {
		rnum = Vocabulary__get_literal_number_value(Lexer__word(i+2));
		i += 2;
	}
	if ((rnum < 1) || (rnum >= MAX_RANGES_PER_PRODUCTION)) {
		PreformUtilities__production_error(nt, pr,
			"range number out of range");
		rnum = 1;
	}
	bracing_begins_at->range_starts = rnum;
	tail->range_ends = rnum;

}
#line 403 "services/words-module/Chapter 4/Loading Preform.w"
;
				bracing_mode = OUTSIDE_PTBRACE; bracing_begins_at = NULL; continue;
			}
			break;
	}

}
#line 381 "services/words-module/Chapter 4/Loading Preform.w"
;

		ptoken *pt = LoadPreform__parse_slashed_chain(nt, pr, i, unescaped);
		if (pt) {
			if (pt->ptoken_category == NONTERMINAL_PTC) 
{
#line 460 "services/words-module/Chapter 4/Loading Preform.w"
	if (result_count < MAX_RESULTS_PER_PRODUCTION) {
		if ((i+2 <= Wordings__last_wn(W)) && (Lexer__word(i+1) == QUESTIONMARK_V) &&
			(Vocabulary__test_flags(i+2, NUMBER_MC))) {
			pt->result_index = Vocabulary__get_literal_number_value(Lexer__word(i+2));
			if ((pt->result_index < 0) ||
				(pt->result_index >= MAX_RESULTS_PER_PRODUCTION)) {
				PreformUtilities__production_error(nt, pr,
					"result number out of range");
				pt->result_index = 1;
			}
			i += 2;
		} else {
			pt->result_index = result_count;
		}
		result_count++;
	} else {
		PreformUtilities__production_error(nt, pr,
			"too many nonterminals for one production to hold");
	}

}
#line 385 "services/words-module/Chapter 4/Loading Preform.w"
;
			
{
#line 428 "services/words-module/Chapter 4/Loading Preform.w"
	if (negation_modifier) pt->negated_ptoken = TRUE;
	if (lower_case_modifier) pt->disallow_unexpected_upper = TRUE;

	unescaped = TRUE;
	negation_modifier = FALSE;
	lower_case_modifier = FALSE;

	switch (bracing_mode) {
		case OUTSIDE_PTBRACE:
			if ((pt->ptoken_category == SINGLE_WILDCARD_PTC) ||
				(pt->ptoken_category == MULTIPLE_WILDCARD_PTC) ||
				(pt->ptoken_category == POSSIBLY_EMPTY_WILDCARD_PTC)) {
				int rnum = pr->no_ranges++;
				if ((rnum < 1) || (rnum >= MAX_RANGES_PER_PRODUCTION)) {
					PreformUtilities__production_error(nt, pr,
						"range number out of range");
					rnum = 1;
				}
				pt->range_starts = rnum;
				pt->range_ends = rnum;
			}
			break;
		case ABOUT_TO_OPEN_PTBRACE:
			bracing_begins_at = pt;
			bracing_mode = INSIDE_PTBRACE;
			break;
	}

}
#line 386 "services/words-module/Chapter 4/Loading Preform.w"
;
			
{
#line 481 "services/words-module/Chapter 4/Loading Preform.w"
	if (token_count++ < MAX_PTOKENS_PER_PRODUCTION) {
		if (head == NULL) head = pt; else tail->next_pt = pt;
		tail = pt;
	} else {
		PreformUtilities__production_error(nt, pr,
			"too many tokens on production for nonterminal");
	}

}
#line 387 "services/words-module/Chapter 4/Loading Preform.w"
;
		}
	}

}
#line 351 "services/words-module/Chapter 4/Loading Preform.w"
;
	pr->first_pt = head;
	return pr;
}

#line 494 "services/words-module/Chapter 4/Loading Preform.w"
ptoken *LoadPreform__parse_slashed_chain(nonterminal *nt, production *pr, int wn,
	int unescaped) {
	wording AW = Wordings__one_word(wn);
	
{
#line 508 "services/words-module/Chapter 4/Loading Preform.w"
	inchar32_t *p = Lexer__word_raw_text(wn);
	int k, breakme = FALSE;
	if (unescaped) {
		
{
#line 522 "services/words-module/Chapter 4/Loading Preform.w"
	if ((p[0] == '/') && (Characters__islower(p[1])) &&
		(p[2] == '/') && (p[3] == 0)) {
		pr->match_number = (int) (p[1] - 'a');
		return NULL; 
	}
	if ((p[0] == '/') && (Characters__islower(p[1])) && (p[2] == p[1]) &&
		(p[3] == '/') && (p[4] == 0)) {
		pr->match_number = (int) (p[1] - 'a' + 26);
		return NULL; 
	}

}
#line 511 "services/words-module/Chapter 4/Loading Preform.w"
;
		for (k=0; (p[k]) && (p[k+1]); k++)
			if ((k > 0) && (p[k] == '/'))
				breakme = TRUE;
	}
	if (breakme) AW = Feeds__feed_C_string_full(p, FALSE, U"/", FALSE); 

}
#line 497 "services/words-module/Chapter 4/Loading Preform.w"
;
	ptoken *pt = NULL;
	
{
#line 537 "services/words-module/Chapter 4/Loading Preform.w"
	ptoken *alt = NULL;
	for (; Wordings__nonempty(AW); AW = Wordings__trim_first_word(AW))
		if (Lexer__word(Wordings__first_wn(AW)) != FORWARDSLASH_V) {
			int mode = unescaped;
			if (Wordings__length(AW) > 1) mode = FALSE;
			ptoken *latest =
				LoadPreform__new_ptoken(Lexer__word(Wordings__first_wn(AW)),
					mode, nt, pr->match_number);
			if (alt == NULL) pt = latest; 
			else alt->alternative_ptoken = latest;
			alt = latest;
		}

}
#line 499 "services/words-module/Chapter 4/Loading Preform.w"
;
	return pt;
}

#line 557 "services/words-module/Chapter 4/Loading Preform.w"
ptoken *LoadPreform__new_ptoken(vocabulary_entry *ve, int unescaped, nonterminal *nt, int pc) {
	ptoken *pt = CREATE(ptoken);
	
{
#line 570 "services/words-module/Chapter 4/Loading Preform.w"
	pt->next_pt = NULL;

	pt->ptoken_category = FIXED_WORD_PTC;
	pt->balanced_wildcard = FALSE;
	pt->negated_ptoken = FALSE;
	pt->disallow_unexpected_upper = FALSE;
	pt->ve_pt = NULL;
	pt->nt_pt = NULL;
	pt->alternative_ptoken = NULL;

	pt->result_index = 1;
	pt->range_starts = -1; pt->range_ends = -1;

	Optimiser__initialise_ptoken_data(&(pt->opt));
	Instrumentation__initialise_ptoken_data(&(pt->ins));

}
#line 559 "services/words-module/Chapter 4/Loading Preform.w"
;

	inchar32_t *p = Vocabulary__get_exemplar(ve, FALSE);
	if ((unescaped) && (p) && (p[0] == '<') && (p[Wide__len(p)-1] == '>'))
		
{
#line 591 "services/words-module/Chapter 4/Loading Preform.w"
	pt->nt_pt = Nonterminals__find(ve);
	pt->ptoken_category = NONTERMINAL_PTC;

}
#line 563 "services/words-module/Chapter 4/Loading Preform.w"

	else
		
{
#line 595 "services/words-module/Chapter 4/Loading Preform.w"
	pt->ve_pt = ve;
	if (unescaped) {
		if (ve == SIXDOTS_V) {
			pt->ptoken_category = MULTIPLE_WILDCARD_PTC;
			pt->balanced_wildcard = TRUE;
		}
		if (ve == THREEDOTS_V) pt->ptoken_category = MULTIPLE_WILDCARD_PTC;
		if (ve == THREEHASHES_V) pt->ptoken_category = SINGLE_WILDCARD_PTC;
		if (ve == THREEASTERISKS_V) pt->ptoken_category = POSSIBLY_EMPTY_WILDCARD_PTC;
	}
	if (pt->ptoken_category == FIXED_WORD_PTC) Nonterminals__note_word(ve, nt, pc);

}
#line 565 "services/words-module/Chapter 4/Loading Preform.w"
;
	return pt;
}

#line 22 "services/words-module/Chapter 4/The Optimiser.w"
void Optimiser__initialise_nonterminal_data(nonterminal_optimisation_data *opt) {
	opt->optimised_in_this_pass = FALSE;
	opt->nt_extremes = LengthExtremes__at_least_one_word();
	opt->nt_incidence_bit = -1; 
	opt->nt_ntic = NTI__unconstrained();
}

#line 64 "services/words-module/Chapter 4/The Optimiser.w"
void Optimiser__initialise_production_data(production_optimisation_data *opt) {
	opt->no_struts = 0;
	opt->pr_extremes = LengthExtremes__at_least_one_word();
	opt->pr_ntic = NTI__unconstrained();
}

#line 85 "services/words-module/Chapter 4/The Optimiser.w"
void Optimiser__initialise_ptoken_data(ptoken_optimisation_data *opt) {
	opt->ptoken_position = 0;
	opt->strut_number = -1;
	opt->ptoken_is_fast = FALSE;
}

#line 100 "services/words-module/Chapter 4/The Optimiser.w"
void Optimiser__optimise_counts(void) {
	nonterminal *nt;
	LOOP_OVER(nt, nonterminal) Optimiser__clear_requirement_and_extremes(nt);
	NTI__ask_parent_to_add_constraints();
	LOOP_OVER(nt, nonterminal) Optimiser__optimise_nonterminal(nt);
	LOOP_OVER(nt, nonterminal) NTI__simplify_nt(nt);
}

#line 108 "services/words-module/Chapter 4/The Optimiser.w"
void Optimiser__clear_requirement_and_extremes(nonterminal *nt) {
	nt->opt.nt_ntic = NTI__unconstrained();
	if (nt->marked_internal) {
		nt->opt.optimised_in_this_pass = TRUE;
	} else {
		nt->opt.optimised_in_this_pass = FALSE;
		nt->opt.nt_extremes = LengthExtremes__at_least_one_word();
	}
}

#line 129 "services/words-module/Chapter 4/The Optimiser.w"
void Optimiser__optimise_nonterminal(nonterminal *nt) {
	if (nt->opt.optimised_in_this_pass) return;
	nt->opt.optimised_in_this_pass = TRUE;

	nt->opt.nt_extremes = LengthExtremes__calculate_for_nt(nt);
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl)
		for (production *pr = pl->first_pr; pr; pr = pr->next_pr)
			Optimiser__optimise_production(pr);
	NTI__calculate_constraint(nt);
}

#line 141 "services/words-module/Chapter 4/The Optimiser.w"
void Optimiser__optimise_production(production *pr) {
	ptoken *last = NULL; 
	
{
#line 163 "services/words-module/Chapter 4/The Optimiser.w"
	int posn = 1;
	ptoken *pt;
	for (pt = pr->first_pt; pt; pt = pt->next_pt) {
		last = pt;
		int L = Optimiser__ptoken_width(pt);
		if ((posn != 0) && (L != PTOKEN_ELASTIC)) {
			pt->opt.ptoken_position = posn;
			posn += L;
		} else {
			pt->opt.ptoken_position = 0; 
			posn = 0;
		}
	}

}
#line 143 "services/words-module/Chapter 4/The Optimiser.w"
;
	
{
#line 185 "services/words-module/Chapter 4/The Optimiser.w"
	int posn = -1;
	ptoken *pt;
	for (pt = last; pt; ) {
		if (pt->opt.ptoken_position != 0) break; 
		int L = Optimiser__ptoken_width(pt);
		if ((posn != 0) && (L != PTOKEN_ELASTIC)) {
			pt->opt.ptoken_position = posn;
			posn -= L;
		} else break;

		ptoken *prevt = NULL;
		for (prevt = pr->first_pt; prevt; prevt = prevt->next_pt)
			if (prevt->next_pt == pt)
				break;
		pt = prevt;
	}

}
#line 144 "services/words-module/Chapter 4/The Optimiser.w"
;
	
{
#line 207 "services/words-module/Chapter 4/The Optimiser.w"
	pr->opt.no_struts = 0;
	ptoken *pt;
	for (pt = pr->first_pt; pt; pt = pt->next_pt) {
		if ((pt->opt.ptoken_position == 0) &&
			(Optimiser__ptoken_width(pt) != PTOKEN_ELASTIC)) {
			if (pr->opt.no_struts >= MAX_STRUTS_PER_PRODUCTION) continue;
			pr->opt.struts[pr->opt.no_struts] = pt;
			pr->opt.strut_lengths[pr->opt.no_struts] = 0;
			while ((pt->opt.ptoken_position == 0) &&
				(Optimiser__ptoken_width(pt) != PTOKEN_ELASTIC)) {
				pt->opt.strut_number = pr->opt.no_struts;
				pr->opt.strut_lengths[pr->opt.no_struts] += Optimiser__ptoken_width(pt);
				if (pt->next_pt == NULL) break; 
				pt = pt->next_pt;
			}
			pr->opt.no_struts++;
		}
	}

}
#line 145 "services/words-module/Chapter 4/The Optimiser.w"
;
	
{
#line 227 "services/words-module/Chapter 4/The Optimiser.w"
	ptoken *pt;
	for (pt = pr->first_pt; pt; pt = pt->next_pt)
		if ((pt->ptoken_category == FIXED_WORD_PTC) && (pt->opt.ptoken_position != 0)
			&& (pt->range_starts < 0) && (pt->range_ends < 0))
			pt->opt.ptoken_is_fast = TRUE;

}
#line 146 "services/words-module/Chapter 4/The Optimiser.w"
;
}

#line 240 "services/words-module/Chapter 4/The Optimiser.w"
int Optimiser__ptoken_width(ptoken *pt) {
	length_extremes E = LengthExtremes__calculate_for_pt(pt);
	if (E.min_words != E.max_words) return PTOKEN_ELASTIC;
	return E.min_words;
}

#line 25 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__new(int min, int max) {
	length_extremes E; E.min_words = min; E.max_words = max;
	return E;
}

#line 33 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__no_words_at_all(void) {
	length_extremes E; E.min_words = 0; E.max_words = 0;
	return E;
}

#line 38 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__any_number_of_words(void) {
	length_extremes E; E.min_words = 0; E.max_words = INFINITE_WORD_COUNT;
	return E;
}

#line 43 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__at_least_one_word(void) {
	length_extremes E; E.min_words = 1; E.max_words = INFINITE_WORD_COUNT;
	return E;
}

#line 48 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__exactly_one_word(void) {
	length_extremes E; E.min_words = 1; E.max_words = 1;
	return E;
}

#line 56 "services/words-module/Chapter 4/Length Extremes.w"
int LengthExtremes__in_bounds(int match_length, length_extremes E) {
	if ((match_length >= E.min_words) && (match_length <= E.max_words))
		return TRUE;
	return FALSE;
}

#line 66 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__concatenate(length_extremes E_X, length_extremes E_Y) {
	length_extremes E = E_X;
	E.min_words += E_Y.min_words;
	if (E.min_words > INFINITE_WORD_COUNT) E.min_words = INFINITE_WORD_COUNT;
	E.max_words += E_Y.max_words;
	if (E.max_words > INFINITE_WORD_COUNT) E.max_words = INFINITE_WORD_COUNT;
	return E;
}

#line 78 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__union(length_extremes E_X, length_extremes E_Y) {
	length_extremes E = E_X;
	if (E_Y.min_words < E.min_words) E.min_words = E_Y.min_words;
	if (E_Y.max_words > E.max_words) E.max_words = E_Y.max_words;
	return E;
}

#line 90 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__calculate_for_nt(nonterminal *nt) {
	length_extremes E = LengthExtremes__no_words_at_all();
	int first = TRUE;
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl)
		for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
			pr->opt.pr_extremes = LengthExtremes__calculate_for_pr(pr);
			if (first) { E = pr->opt.pr_extremes; first = FALSE; }
			else { E = LengthExtremes__union(E, pr->opt.pr_extremes); }
		}
	return E;
}

#line 102 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__calculate_for_pr(production *pr) {
	length_extremes E = LengthExtremes__no_words_at_all();
	for (ptoken *pt = pr->first_pt; pt; pt = pt->next_pt)
		E = LengthExtremes__concatenate(E, LengthExtremes__calculate_for_pt(pt));
	return E;
}

#line 116 "services/words-module/Chapter 4/Length Extremes.w"
length_extremes LengthExtremes__calculate_for_pt(ptoken *pt) {
	length_extremes E = LengthExtremes__exactly_one_word();
	if (pt->negated_ptoken) {
		if (pt->ptoken_category != FIXED_WORD_PTC)
			E = LengthExtremes__any_number_of_words();
	} else {
		switch (pt->ptoken_category) {
			case NONTERMINAL_PTC:
				Optimiser__optimise_nonterminal(pt->nt_pt); 
				E = pt->nt_pt->opt.nt_extremes; break;
			case MULTIPLE_WILDCARD_PTC:
				E = LengthExtremes__at_least_one_word(); break;
			case POSSIBLY_EMPTY_WILDCARD_PTC:
				E = LengthExtremes__any_number_of_words(); break;
		}
	}
	return E;
}

#line 31 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int no_req_bits = 0;
int NTI__nt_incidence_bit(nonterminal *nt) {
	if (nt->opt.nt_incidence_bit == -1) {
		int b = RESERVED_NT_BITS + ((no_req_bits++)%(31-RESERVED_NT_BITS));
		nt->opt.nt_incidence_bit = (1 << b);
	}
	return nt->opt.nt_incidence_bit;
}

#line 57 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__mark_vocabulary(vocabulary_entry *ve, nonterminal *nt) {
	int R = Vocabulary__get_nti(ve);
	R |= (NTI__nt_incidence_bit(nt));
	Vocabulary__set_nti(ve, R);
}

#line 63 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__test_vocabulary(vocabulary_entry *ve, nonterminal *nt) {
	int R = Vocabulary__get_nti(ve);
	if (R & (NTI__nt_incidence_bit(nt))) return TRUE;
	return FALSE;
}

#line 72 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__mark_word(int wn, nonterminal *nt) {
	NTI__mark_vocabulary(Lexer__word(wn), nt);
}

#line 76 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__test_word(int wn, nonterminal *nt) {
	return NTI__test_vocabulary(Lexer__word(wn), nt);
}

#line 84 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__get_range_disjunction(wording W) {
	int R = 0;
	LOOP_THROUGH_WORDING(i, W)
		R |= Vocabulary__get_nti(Lexer__word(i));
	return R;
}

#line 91 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__get_range_conjunction(wording W) {
	int R = 0;
	LOOP_THROUGH_WORDING(i, W) {
		if (i == Wordings__first_wn(W)) R = Vocabulary__get_nti(Lexer__word(i));
		else R &= Vocabulary__get_nti(Lexer__word(i));
	}
	return R;
}

#line 164 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__nt_bitmap_violates(wording W, nti_constraint *ntic) {
	if (ntic->there_are_no_requirements) return FALSE;
	if (Wordings__length(W) == 1) 
{
#line 180 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	int bm = Vocabulary__get_nti(Lexer__word(Wordings__first_wn(W)));
	if (((bm) & (ntic->FS_req)) != (ntic->FS_req)) return TRUE;
	if ((((bm) & (ntic->FW_req)) == 0) && (ntic->FW_req)) return TRUE;
	if (((bm) & (ntic->DS_req)) != (ntic->DS_req)) return TRUE;
	if ((((bm) & (ntic->DW_req)) == 0) && (ntic->DW_req)) return TRUE;
	if (((bm) & (ntic->CS_req)) != (ntic->CS_req)) return TRUE;
	if ((((bm) & (ntic->CW_req)) == 0) && (ntic->CW_req)) return TRUE;

}
#line 166 "services/words-module/Chapter 4/Nonterminal Incidences.w"

	else {
		int C_set = ((ntic->CS_req) | (ntic->CW_req));
		int D_set = ((ntic->DS_req) | (ntic->DW_req));
		int F_set = ((ntic->FS_req) | (ntic->FW_req));
		if ((C_set) && (D_set)) 
{
#line 189 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	int disj = 0;
	LOOP_THROUGH_WORDING(i, W) {
		int bm = Vocabulary__get_nti(Lexer__word(i));
		disj |= bm;
		if (((bm) & (ntic->CS_req)) != (ntic->CS_req)) return TRUE;
		if ((((bm) & (ntic->CW_req)) == 0) && (ntic->CW_req)) return TRUE;
		if ((i == Wordings__first_wn(W)) && (F_set)) {
			if (((bm) & (ntic->FS_req)) != (ntic->FS_req)) return TRUE;
			if ((((bm) & (ntic->FW_req)) == 0) && (ntic->FW_req)) return TRUE;
		}
	}
	if (((disj) & (ntic->DS_req)) != (ntic->DS_req)) return TRUE;
	if ((((disj) & (ntic->DW_req)) == 0) && (ntic->DW_req)) return TRUE;

}
#line 171 "services/words-module/Chapter 4/Nonterminal Incidences.w"

		else if (C_set) 
{
#line 204 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	LOOP_THROUGH_WORDING(i, W) {
		int bm = Vocabulary__get_nti(Lexer__word(i));
		if (((bm) & (ntic->CS_req)) != (ntic->CS_req)) return TRUE;
		if ((((bm) & (ntic->CW_req)) == 0) && (ntic->CW_req)) return TRUE;
		if ((i == Wordings__first_wn(W)) && (F_set)) {
			if (((bm) & (ntic->FS_req)) != (ntic->FS_req)) return TRUE;
			if ((((bm) & (ntic->FW_req)) == 0) && (ntic->FW_req)) return TRUE;
		}
	}

}
#line 172 "services/words-module/Chapter 4/Nonterminal Incidences.w"

		else if (D_set) 
{
#line 215 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	int disj = 0;
	LOOP_THROUGH_WORDING(i, W) {
		int bm = Vocabulary__get_nti(Lexer__word(i));
		disj |= bm;
		if ((i == Wordings__first_wn(W)) && (F_set)) {
			if (((bm) & (ntic->FS_req)) != (ntic->FS_req)) return TRUE;
			if ((((bm) & (ntic->FW_req)) == 0) && (ntic->FW_req)) return TRUE;
		}
	}
	if (((disj) & (ntic->DS_req)) != (ntic->DS_req)) return TRUE;
	if ((((disj) & (ntic->DW_req)) == 0) && (ntic->DW_req)) return TRUE;

}
#line 173 "services/words-module/Chapter 4/Nonterminal Incidences.w"

		else if (F_set) 
{
#line 228 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	int bm = Vocabulary__get_nti(Lexer__word(Wordings__first_wn(W)));
	if (((bm) & (ntic->FS_req)) != (ntic->FS_req)) return TRUE;
	if ((((bm) & (ntic->FW_req)) == 0) && (ntic->FW_req)) return TRUE;

}
#line 174 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;
	}
	return FALSE;
}

#line 238 "services/words-module/Chapter 4/Nonterminal Incidences.w"
nti_constraint NTI__unconstrained(void) {
	nti_constraint ntic;
	ntic.there_are_no_requirements = FALSE;
	ntic.ditto_flag = FALSE;
	ntic.DS_req = 0; ntic.DW_req = 0;
	ntic.CS_req = 0; ntic.CW_req = 0;
	ntic.FS_req = 0; ntic.FW_req = 0;
	return ntic;
}

#line 252 "services/words-module/Chapter 4/Nonterminal Incidences.w"
nti_constraint NTI__each_word_must_have(nonterminal *nt) {
	nti_constraint ntic;
	ntic.there_are_no_requirements = FALSE;
	ntic.ditto_flag = FALSE;
	int b = NTI__nt_incidence_bit(nt);
	ntic.DS_req = b; ntic.DW_req = b;
	ntic.CS_req = b; ntic.CW_req = b;
	ntic.FS_req = 0; ntic.FW_req = 0;
	return ntic;
}

#line 270 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__concatenate_rreq(nti_constraint *X_ntic, nti_constraint *Y_ntic) {
	X_ntic->DS_req = NTI__concatenate_ds(X_ntic->DS_req, Y_ntic->DS_req);
	X_ntic->DW_req = NTI__concatenate_dw(X_ntic->DW_req, Y_ntic->DW_req);
	X_ntic->CS_req = NTI__concatenate_cs(X_ntic->CS_req, Y_ntic->CS_req);
	X_ntic->CW_req = NTI__concatenate_cw(X_ntic->CW_req, Y_ntic->CW_req);
	X_ntic->FS_req = NTI__concatenate_fs(X_ntic->FS_req, Y_ntic->FS_req);
	X_ntic->FW_req = NTI__concatenate_fw(X_ntic->FW_req, Y_ntic->FW_req);
}

#line 285 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__concatenate_ds(int m1, int m2) {
	return m1 | m2;
}

#line 294 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__concatenate_cs(int m1, int m2) {
	return m1 & m2;
}

#line 305 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__concatenate_dw(int m1, int m2) {
	if (m1 == 0) return m2; 
	if (m2 == 0) return m1; 
	return m1; 
}

#line 316 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__concatenate_cw(int m1, int m2) {
	if (m1 == 0) return 0; 
	if (m2 == 0) return 0; 
	return m1 | m2; 
}

#line 325 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__concatenate_fs(int m1, int m2) {
	return m1;
}

#line 329 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__concatenate_fw(int m1, int m2) {
	return m1;
}

#line 341 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__disjoin_rreq(nti_constraint *X_ntic, nti_constraint *Y_ntic) {
	X_ntic->DS_req = NTI__disjoin_ds(X_ntic->DS_req, Y_ntic->DS_req);
	X_ntic->DW_req = NTI__disjoin_dw(X_ntic->DW_req, Y_ntic->DW_req);
	X_ntic->CS_req = NTI__disjoin_cs(X_ntic->CS_req, Y_ntic->CS_req);
	X_ntic->CW_req = NTI__disjoin_cw(X_ntic->CW_req, Y_ntic->CW_req);
	X_ntic->FS_req = NTI__disjoin_fs(X_ntic->FS_req, Y_ntic->FS_req);
	X_ntic->FW_req = NTI__disjoin_fw(X_ntic->FW_req, Y_ntic->FW_req);
}

#line 356 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__disjoin_ds(int m1, int m2) {
	return m1 & m2;
}

#line 365 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__disjoin_cs(int m1, int m2) {
	return m1 & m2;
}

#line 374 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__disjoin_dw(int m1, int m2) {
	if (m1 == 0) return 0; 
	if (m2 == 0) return 0; 
	return m1 | m2; 
}

#line 383 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__disjoin_cw(int m1, int m2) {
	if (m1 == 0) return 0; 
	if (m2 == 0) return 0; 
	return m1 | m2; 
}

#line 389 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__disjoin_fw(int m1, int m2) {
	return NTI__disjoin_cw(m1, m2);
}

#line 393 "services/words-module/Chapter 4/Nonterminal Incidences.w"
int NTI__disjoin_fs(int m1, int m2) {
	return NTI__disjoin_cs(m1, m2);
}

#line 403 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__simplify_requirement(nti_constraint *ntic) {
	
{
#line 422 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	if ((ntic->DS_req & ntic->FS_req) == ntic->DS_req) ntic->DS_req = 0;
	if ((ntic->DW_req & ntic->FW_req) == ntic->DW_req) ntic->DW_req = 0;

}
#line 404 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;
	
{
#line 430 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	if ((ntic->CS_req & ntic->FS_req) == ntic->FS_req) ntic->FS_req = 0;
	if ((ntic->CW_req & ntic->FW_req) == ntic->FW_req) ntic->FW_req = 0;

}
#line 405 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;
	
{
#line 437 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	if ((ntic->CS_req & ntic->DS_req) == ntic->DS_req) ntic->DS_req = 0;
	if ((ntic->CW_req & ntic->DW_req) == ntic->DW_req) ntic->DW_req = 0;

}
#line 406 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;
	
{
#line 445 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	if ((ntic->FW_req & ntic->FS_req) == ntic->FW_req) ntic->FW_req = 0;
	if ((ntic->DW_req & ntic->DS_req) == ntic->DW_req) ntic->DW_req = 0;
	if ((ntic->CW_req & ntic->CS_req) == ntic->CW_req) ntic->CW_req = 0;

}
#line 407 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;

	ntic->ditto_flag = FALSE;
	ntic->there_are_no_requirements = TRUE;
	if ((ntic->DS_req) || (ntic->DW_req) || (ntic->CS_req) ||
		(ntic->CW_req) || (ntic->FS_req) || (ntic->FW_req))
		ntic->there_are_no_requirements = FALSE;
}

#line 456 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__simplify_pair(nti_constraint *ntic, nti_constraint *prev) {
	NTI__simplify_requirement(ntic);
	if ((prev) &&
		(ntic->DS_req == prev->DS_req) && (ntic->DW_req == prev->DW_req) &&
		(ntic->CS_req == prev->CS_req) && (ntic->CW_req == prev->CW_req) &&
		(ntic->FS_req == prev->FS_req) && (ntic->FW_req == prev->FW_req))
		ntic->ditto_flag = TRUE;
}

#line 468 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__simplify_nt(nonterminal *nt) {
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		nti_constraint *prev_req = NULL;
		for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
			NTI__simplify_pair(&(pr->opt.pr_ntic), prev_req);
			prev_req = &(pr->opt.pr_ntic);
		}
	}
	NTI__simplify_requirement(&(nt->opt.nt_ntic));
}

#line 483 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__calculate_constraint(nonterminal *nt) {
	
{
#line 489 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl)
		for (production *pr = pl->first_pr; pr; pr = pr->next_pr)
			for (ptoken *pt = pr->first_pt; pt; pt = pt->next_pt)
				if ((pt->ptoken_category == FIXED_WORD_PTC) && (pt->negated_ptoken == FALSE))
					for (ptoken *alt = pt; alt; alt = alt->alternative_ptoken)
						NTI__mark_vocabulary(alt->ve_pt, nt);

}
#line 484 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;
	
{
#line 499 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	nti_constraint nnt = nt->opt.nt_ntic;
	int first_pr = TRUE;
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
			
{
#line 515 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	nti_constraint prt = NTI__unconstrained();
	int first = TRUE;
	for (ptoken *pt = pr->first_pt; pt; pt = pt->next_pt) {
		int empty = FALSE;
		nti_constraint tok_ntic = NTI__unconstrained();
		
{
#line 547 "services/words-module/Chapter 4/Nonterminal Incidences.w"
	if ((pt->ptoken_category == NONTERMINAL_PTC) &&
		(pt->nt_pt->opt.nt_extremes.min_words == 0) && (pt->nt_pt->opt.nt_extremes.max_words == 0))
		empty = TRUE; 
	if ((pt->ptoken_category == FIXED_WORD_PTC) && (pt->negated_ptoken == FALSE))
		tok_ntic = NTI__each_word_must_have(nt);
	if ((pt->ptoken_category == NONTERMINAL_PTC) && (pt->negated_ptoken == FALSE)) {
		Optimiser__optimise_nonterminal(pt->nt_pt);
		tok_ntic = pt->nt_pt->opt.nt_ntic;
	}

}
#line 520 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;
		if (empty == FALSE) {
			if (first) prt = tok_ntic;
			else NTI__concatenate_rreq(&prt, &tok_ntic);
			first = FALSE;
		}
	}
	pr->opt.pr_ntic = prt;

}
#line 503 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;
			if (first_pr) nnt = pr->opt.pr_ntic;
			else NTI__disjoin_rreq(&nnt, &(pr->opt.pr_ntic));
			first_pr = FALSE;
		}
	}
	nt->opt.nt_ntic = nnt;

}
#line 485 "services/words-module/Chapter 4/Nonterminal Incidences.w"
;
}

#line 590 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__give_nt_reserved_incidence_bit(nonterminal *nt, int b) {
	if (nt == NULL) internal_error("null NT");
	if ((b < 0) || (b >= RESERVED_NT_BITS)) internal_error("assigned bad bit");
	nt->opt.nt_incidence_bit = (1 << b);
}

#line 600 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__ask_parent_to_add_constraints(void) {
	#ifdef PREFORM_OPTIMISER_WORDS_CALLBACK
	PREFORM_OPTIMISER_WORDS_CALLBACK();
	#endif
	#ifdef MORE_PREFORM_OPTIMISER_WORDS_CALLBACK
	MORE_PREFORM_OPTIMISER_WORDS_CALLBACK();
	#endif
}

#line 613 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__one_word_in_match_must_have_my_NTI_bit(nonterminal *nt) {
	nt->opt.nt_ntic.DS_req |= (NTI__nt_incidence_bit(nt));
}

#line 617 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__first_word_in_match_must_have_my_NTI_bit(nonterminal *nt) {
	nt->opt.nt_ntic.FS_req |= (NTI__nt_incidence_bit(nt));
}

#line 621 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__every_word_in_match_must_have_my_NTI_bit(nonterminal *nt) {
	nt->opt.nt_ntic.CS_req |= (NTI__nt_incidence_bit(nt));
}

#line 625 "services/words-module/Chapter 4/Nonterminal Incidences.w"
void NTI__every_word_in_match_must_have_my_NTI_bit_or_this_one(nonterminal *nt, int x) {
	nt->opt.nt_ntic.CW_req |= (NTI__nt_incidence_bit(nt) + x);
}

#line 26 "services/words-module/Chapter 4/Preform.w"
int ptraci = FALSE; 
int preform_lookahead_mode = FALSE; 
int fail_nonterminal_quantum = 0; 
void *preform_backtrack = NULL; 

#line 31 "services/words-module/Chapter 4/Preform.w"
int Preform__parse_nt_against_word_range(nonterminal *nt, wording W, int *result,
	void **result_p) {
	time_t start_of_nt = time(0);
	if (nt == NULL) internal_error("can't parse a null nonterminal");
	nt->ins.nonterminal_tries++;
	int success_rval = TRUE; 
	fail_nonterminal_quantum = 0;
	int teppic = ptraci; 

	
{
#line 50 "services/words-module/Chapter 4/Preform.w"
	ptraci = nt->ins.watched;
	if (ptraci) {
		if (preform_lookahead_mode) ptraci = FALSE;
		else LOG("%V: <%W>\n", nt->nonterminal_id, W);
	}

}
#line 40 "services/words-module/Chapter 4/Preform.w"
;
	int input_length = Wordings__length(W);
	if ((nt->opt.nt_extremes.max_words == 0) ||
		(LengthExtremes__in_bounds(input_length, nt->opt.nt_extremes)))
		
{
#line 81 "services/words-module/Chapter 4/Preform.w"
	int unoptimised = FALSE;
	if ((Wordings__empty(W)) || (input_length >= RANGE_OPTIMISATION_LENGTH))
		unoptimised = TRUE;
	if (nt->voracious) unoptimised = TRUE;
	if (nt->internal_definition) 
{
#line 89 "services/words-module/Chapter 4/Preform.w"
	if ((unoptimised) || (NTI__nt_bitmap_violates(W, &(nt->opt.nt_ntic)) == FALSE)) {
		int r, Q; void *QP = NULL;
		if (Wordings__first_wn(W) >= 0) r = (*(nt->internal_definition))(W, &Q, &QP);
		else { r = FALSE; Q = 0; }
		if (r) {
			if (nt->voracious) success_rval = r;
			if (ptraci) LOG("Succeeded %d\n", time(0)-start_of_nt);
			
{
#line 68 "services/words-module/Chapter 4/Preform.w"
	Instrumentation__note_nonterminal_match(nt, W);
	if (result) *result = Q; if (result_p) *result_p = QP;
	most_recent_result = Q; most_recent_result_p = QP;
	ptraci = teppic;
	return success_rval;

}
#line 96 "services/words-module/Chapter 4/Preform.w"
;
		}
	} else 
{
#line 118 "services/words-module/Chapter 4/Preform.w"
	if (ptraci) {
		LOG("%V: <%W> violates ", nt->nonterminal_id, W);
		Instrumentation__log_ntic(&(nt->opt.nt_ntic));
		LOG("\n");
	}

}
#line 98 "services/words-module/Chapter 4/Preform.w"
;

}
#line 85 "services/words-module/Chapter 4/Preform.w"

	else 
{
#line 101 "services/words-module/Chapter 4/Preform.w"
	if ((unoptimised) || (NTI__nt_bitmap_violates(W, &(nt->opt.nt_ntic)) == FALSE)) {
		void *acc_result = NULL;
		for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
			NATURAL_LANGUAGE_WORDS_TYPE *nl = pl->definition_language;
			if ((primary_Preform_language == NULL) || (primary_Preform_language == nl)) {
				int ditto_result = FALSE;
				for (production *pr = pl->first_pr; pr; pr = pr->next_pr)
					
{
#line 131 "services/words-module/Chapter 4/Preform.w"
	int violates = FALSE;
	if (unoptimised == FALSE) {
		if (pr->opt.pr_ntic.ditto_flag) violates = ditto_result;
		else violates = NTI__nt_bitmap_violates(W, &(pr->opt.pr_ntic));
		ditto_result = violates;
	}
	if (violates == FALSE) {
		if (LengthExtremes__in_bounds(input_length, pr->opt.pr_extremes)) {
			
{
#line 145 "services/words-module/Chapter 4/Preform.w"
	if (ptraci) {
		LOG_INDENT;
		
{
#line 256 "services/words-module/Chapter 4/Preform.w"
	if (pr->match_number >= 26) {
		LOG("production /%c%c/: ", 'a'+pr->match_number-26, 'a'+pr->match_number-26);
	} else {
		LOG("production /%c/: ", 'a'+pr->match_number);
	}

}
#line 147 "services/words-module/Chapter 4/Preform.w"
;
		Instrumentation__log_production(pr, FALSE); LOG("\n");
	}

}
#line 139 "services/words-module/Chapter 4/Preform.w"
;
			
{
#line 175 "services/words-module/Chapter 4/Preform.w"
	int checked[MAX_PTOKENS_PER_PRODUCTION];
	int intermediates[MAX_RESULTS_PER_PRODUCTION];
	void *intermediate_ps[MAX_RESULTS_PER_PRODUCTION];
	int parsed_open_pos = -1, parsed_close_pos = -1;
	int slow_scan_needed = FALSE;
	#ifdef CORE_MODULE
	parse_node *added_to_result = NULL;
	#endif

	
{
#line 283 "services/words-module/Chapter 4/Preform.w"
	
{
#line 295 "services/words-module/Chapter 4/Preform.w"
	int wn = -1, tc = 0;
	for (ptoken *pt = pr->first_pt; pt; pt = pt->next_pt, tc++) {
		if (pt->opt.ptoken_is_fast) {
			int p = pt->opt.ptoken_position;
			if (p > 0) wn = Wordings__first_wn(W)+p-1;
			else if (p < 0) wn = Wordings__last_wn(W)+p+1;
			if (Preform__parse_fixed_word_ptoken(wn, pt) == FALSE) {
				slow_scan_needed = FALSE;
				goto Fail; 
			}
			if (pt->ve_pt == OPENBRACKET_V) parsed_open_pos = wn;
			if (pt->ve_pt == CLOSEBRACKET_V) parsed_close_pos = wn;
			checked[tc] = wn;
		} else {
			slow_scan_needed = TRUE;
			checked[tc] = -1;
		}
	}
	if ((slow_scan_needed == FALSE) && (wn != Wordings__last_wn(W)))
		goto Fail; 

}
#line 283 "services/words-module/Chapter 4/Preform.w"
;
	if (slow_scan_needed) 
{
#line 322 "services/words-module/Chapter 4/Preform.w"
	int spos[MAX_STRUTS_PER_PRODUCTION]; 
	int NS = pr->opt.no_struts;
	
{
#line 345 "services/words-module/Chapter 4/Preform.w"
	if (NS == 1) {
		spos[0] = Preform__next_strut_posn_after(W,
			pr->opt.struts[0], pr->opt.strut_lengths[0], Wordings__first_wn(W));
		if (spos[0] == -1) goto Fail;
	} else if (NS > 1) {
		int s, from = Wordings__first_wn(W);
		for (s=0; s<NS; s++) {
			spos[s] = Preform__next_strut_posn_after(W,
				pr->opt.struts[s], pr->opt.strut_lengths[s], from);
			if (spos[s] == -1) goto Fail;
			from = spos[s] + pr->opt.strut_lengths[s] + 1;
		}
	}

}
#line 324 "services/words-module/Chapter 4/Preform.w"
;
	ptoken *backtrack_token = NULL;
	int backtrack_index = -1, backtrack_to = -1, backtrack_tc = -1;
	while (TRUE) {
		
{
#line 391 "services/words-module/Chapter 4/Preform.w"
	int wn = Wordings__first_wn(W), tc;
	ptoken *pt, *nextpt;
	if (backtrack_token) {
		pt = backtrack_token; nextpt = backtrack_token->next_pt;
		tc = backtrack_tc; wn = backtrack_to;
		goto Reenter;
	}
	for (pt = pr->first_pt, nextpt = (pt)?(pt->next_pt):NULL, tc = 0;
		pt;
		pt = nextpt, nextpt = (pt)?(pt->next_pt):NULL, tc++) {
		Reenter: ;
		int known_pos = checked[tc];
		if (known_pos >= 0) {
			if (wn > known_pos)
				goto Fail; 
			wn = known_pos+1;
		} else {
			if (pt->range_starts >= 0)
				nt->range_result[pt->range_starts] = Wordings__one_word(wn);
			
{
#line 419 "services/words-module/Chapter 4/Preform.w"
	switch (pt->ptoken_category) {
		case FIXED_WORD_PTC: 
{
#line 428 "services/words-module/Chapter 4/Preform.w"
	int q = Preform__parse_fixed_word_ptoken(wn, pt);
	if (q == FALSE) goto FailThisStrutPosition;
	if (pt->ve_pt == OPENBRACKET_V) parsed_open_pos = wn;
	if (pt->ve_pt == CLOSEBRACKET_V) parsed_close_pos = wn;
	wn++;

}
#line 420 "services/words-module/Chapter 4/Preform.w"
; break;
		case SINGLE_WILDCARD_PTC: 
{
#line 435 "services/words-module/Chapter 4/Preform.w"
	wn++;

}
#line 421 "services/words-module/Chapter 4/Preform.w"
; break;
		case MULTIPLE_WILDCARD_PTC: 
{
#line 438 "services/words-module/Chapter 4/Preform.w"
	if (wn > Wordings__last_wn(W)) goto FailThisStrutPosition;
	int wt;
	
{
#line 520 "services/words-module/Chapter 4/Preform.w"
	ptoken *lookahead = nextpt;
	if (lookahead == NULL) wt = Wordings__last_wn(W);
	else {
		int p = lookahead->opt.ptoken_position;
		if (p > 0) wt = Wordings__first_wn(W)+p-2;
		else if (p < 0) wt = Wordings__last_wn(W)+p;
		else if (lookahead->opt.strut_number >= 0) wt = spos[lookahead->opt.strut_number]-1;
		else if ((lookahead->nt_pt)
			&& (pt->negated_ptoken == FALSE)
			&& (Optimiser__ptoken_width(pt) == PTOKEN_ELASTIC)) {
			wt = -1;
		 	nonterminal *target = lookahead->nt_pt;
		 	int save_preform_lookahead_mode = preform_lookahead_mode;
		 	preform_lookahead_mode = TRUE;
			for (int j = wn+1; j <= Wordings__last_wn(W); j++) {
				if (Preform__parse_nt_against_word_range(target,
					Wordings__new(j, Wordings__last_wn(W)), NULL, NULL)) {
					if ((pt->nt_pt == NULL) ||
						(Preform__parse_nt_against_word_range(pt->nt_pt,
							Wordings__new(wn, j-1), NULL, NULL))) {
						wt = j-1; break;
					}
				} else {
					if (fail_nonterminal_quantum > 0) j += fail_nonterminal_quantum - 1;
				}
			}
			preform_lookahead_mode = save_preform_lookahead_mode;
			if (wt < 0) goto FailThisStrutPosition;
		} else wt = wn;
	}

}
#line 440 "services/words-module/Chapter 4/Preform.w"
;
	if (wn > wt) goto FailThisStrutPosition; 
	if (pt->balanced_wildcard) {
		int i, bl = 0;
		for (i=wn; i<=wt; i++) {
			if ((Lexer__word(i) == OPENBRACKET_V) || (Lexer__word(i) == OPENBRACE_V)) bl++;
			if ((Lexer__word(i) == CLOSEBRACKET_V) || (Lexer__word(i) == CLOSEBRACE_V)) {
				bl--;
				if (bl < 0) goto FailThisStrutPosition;
			}
		}
		if (bl != 0) goto FailThisStrutPosition;
	}
	wn = wt+1;

}
#line 422 "services/words-module/Chapter 4/Preform.w"
; break;
		case POSSIBLY_EMPTY_WILDCARD_PTC: 
{
#line 456 "services/words-module/Chapter 4/Preform.w"
	int wt;
	
{
#line 520 "services/words-module/Chapter 4/Preform.w"
	ptoken *lookahead = nextpt;
	if (lookahead == NULL) wt = Wordings__last_wn(W);
	else {
		int p = lookahead->opt.ptoken_position;
		if (p > 0) wt = Wordings__first_wn(W)+p-2;
		else if (p < 0) wt = Wordings__last_wn(W)+p;
		else if (lookahead->opt.strut_number >= 0) wt = spos[lookahead->opt.strut_number]-1;
		else if ((lookahead->nt_pt)
			&& (pt->negated_ptoken == FALSE)
			&& (Optimiser__ptoken_width(pt) == PTOKEN_ELASTIC)) {
			wt = -1;
		 	nonterminal *target = lookahead->nt_pt;
		 	int save_preform_lookahead_mode = preform_lookahead_mode;
		 	preform_lookahead_mode = TRUE;
			for (int j = wn+1; j <= Wordings__last_wn(W); j++) {
				if (Preform__parse_nt_against_word_range(target,
					Wordings__new(j, Wordings__last_wn(W)), NULL, NULL)) {
					if ((pt->nt_pt == NULL) ||
						(Preform__parse_nt_against_word_range(pt->nt_pt,
							Wordings__new(wn, j-1), NULL, NULL))) {
						wt = j-1; break;
					}
				} else {
					if (fail_nonterminal_quantum > 0) j += fail_nonterminal_quantum - 1;
				}
			}
			preform_lookahead_mode = save_preform_lookahead_mode;
			if (wt < 0) goto FailThisStrutPosition;
		} else wt = wn;
	}

}
#line 457 "services/words-module/Chapter 4/Preform.w"
;
	wn = wt+1;

}
#line 423 "services/words-module/Chapter 4/Preform.w"
; break;
		case NONTERMINAL_PTC: 
{
#line 467 "services/words-module/Chapter 4/Preform.w"
	if ((wn > Wordings__last_wn(W)) && (pt->nt_pt->opt.nt_extremes.min_words > 0))
		goto FailThisStrutPosition;
	int wt;
	if (pt->nt_pt->voracious) wt = Wordings__last_wn(W);
	else if ((pt->nt_pt->opt.nt_extremes.min_words > 0) &&
		(pt->nt_pt->opt.nt_extremes.min_words == pt->nt_pt->opt.nt_extremes.max_words))
		wt = wn + pt->nt_pt->opt.nt_extremes.min_words - 1;
	else 
{
#line 520 "services/words-module/Chapter 4/Preform.w"
	ptoken *lookahead = nextpt;
	if (lookahead == NULL) wt = Wordings__last_wn(W);
	else {
		int p = lookahead->opt.ptoken_position;
		if (p > 0) wt = Wordings__first_wn(W)+p-2;
		else if (p < 0) wt = Wordings__last_wn(W)+p;
		else if (lookahead->opt.strut_number >= 0) wt = spos[lookahead->opt.strut_number]-1;
		else if ((lookahead->nt_pt)
			&& (pt->negated_ptoken == FALSE)
			&& (Optimiser__ptoken_width(pt) == PTOKEN_ELASTIC)) {
			wt = -1;
		 	nonterminal *target = lookahead->nt_pt;
		 	int save_preform_lookahead_mode = preform_lookahead_mode;
		 	preform_lookahead_mode = TRUE;
			for (int j = wn+1; j <= Wordings__last_wn(W); j++) {
				if (Preform__parse_nt_against_word_range(target,
					Wordings__new(j, Wordings__last_wn(W)), NULL, NULL)) {
					if ((pt->nt_pt == NULL) ||
						(Preform__parse_nt_against_word_range(pt->nt_pt,
							Wordings__new(wn, j-1), NULL, NULL))) {
						wt = j-1; break;
					}
				} else {
					if (fail_nonterminal_quantum > 0) j += fail_nonterminal_quantum - 1;
				}
			}
			preform_lookahead_mode = save_preform_lookahead_mode;
			if (wt < 0) goto FailThisStrutPosition;
		} else wt = wn;
	}

}
#line 474 "services/words-module/Chapter 4/Preform.w"
;

	if (pt == backtrack_token) {
		if (ptraci)
			LOG("Reached backtrack position %V: <%W>\n",
				pt->nt_pt->nonterminal_id, Wordings__new(wn, wt));
		preform_backtrack = intermediate_ps[pt->result_index];
	}
	if (ptraci) LOG_INDENT;
	int q = Preform__parse_nt_against_word_range(pt->nt_pt, Wordings__new(wn, wt),
		&(intermediates[pt->result_index]), &(intermediate_ps[pt->result_index]));
	if (ptraci) LOG_OUTDENT;
	if (pt == backtrack_token) { preform_backtrack = NULL; backtrack_token = NULL; }
	if (pt->nt_pt->voracious) {
		if (q > 0) { wt = q; q = TRUE; }
		else if (q < 0) { wt = -q; q = TRUE;
			backtrack_index = pt->result_index; backtrack_to = wn;
			backtrack_token = pt; backtrack_tc = tc;
			if (ptraci)
				LOG("Set backtrack position %V: <%W>\n",
					pt->nt_pt->nonterminal_id, Wordings__new(wn, wt));
		} else { wt = wn; }
	}
	if (pt->negated_ptoken) q = q?FALSE:TRUE;
	if (q == FALSE) goto FailThisStrutPosition;
	if (pt->nt_pt->opt.nt_extremes.max_words > 0) wn = wt+1;

}
#line 424 "services/words-module/Chapter 4/Preform.w"
; break;
	}

}
#line 410 "services/words-module/Chapter 4/Preform.w"
;
			if (pt->range_ends >= 0)
				nt->range_result[pt->range_ends] =
					Wordings__up_to(nt->range_result[pt->range_ends], wn-1);
		}
	}
	if (wn != Wordings__last_wn(W)+1) goto FailThisStrutPosition;

}
#line 328 "services/words-module/Chapter 4/Preform.w"
;
		break;
		FailThisStrutPosition: ;
		if (backtrack_token) continue;
		
{
#line 365 "services/words-module/Chapter 4/Preform.w"
	if (NS == 0) goto Fail;
	else if (NS == 1) {
		spos[0] = Preform__next_strut_posn_after(W,
			pr->opt.struts[0], pr->opt.strut_lengths[0], spos[0]+1);
		if (spos[0] == -1) goto Fail;
	} else if (NS > 1) {
		int s;
		for (s=NS-1; s>=0; s--) {
			int n = Preform__next_strut_posn_after(W,
				pr->opt.struts[s], pr->opt.strut_lengths[s], spos[s]+1);
			if (n != -1) { spos[s] = n; break; }
		}
		if (s == -1) goto Fail;
		int from = spos[s] + 1; s++;
		for (; s<NS; s++) {
			spos[s] = Preform__next_strut_posn_after(W,
				pr->opt.struts[s], pr->opt.strut_lengths[s], from);
			if (spos[s] == -1) goto Fail;
			from = spos[s] + pr->opt.strut_lengths[s] + 1;
		}
	}

}
#line 332 "services/words-module/Chapter 4/Preform.w"
;
	}

}
#line 284 "services/words-module/Chapter 4/Preform.w"
;

	if ((parsed_open_pos >= 0) && (parsed_close_pos >= 0))
		if (Wordings__paired_brackets(
			Wordings__new(parsed_open_pos, parsed_close_pos)) == FALSE)
				goto Fail;

}
#line 184 "services/words-module/Chapter 4/Preform.w"
;

	
	int Q; void *QP = NULL;
	
{
#line 211 "services/words-module/Chapter 4/Preform.w"
	if (nt->compositor_fn) {
		intermediates[0] = pr->match_number;
		int f = (*(nt->compositor_fn))(&Q, &QP,
			intermediates, intermediate_ps, nt->range_result, W);
		if (f == FALSE) goto Fail;
		if ((f >= FAIL_NONTERMINAL) && (f < FAIL_NONTERMINAL_TO)) {
			fail_nonterminal_quantum = f - FAIL_NONTERMINAL;
			
{
#line 59 "services/words-module/Chapter 4/Preform.w"
	Instrumentation__note_nonterminal_fail(nt);
	if (ptraci) LOG("Failed %V (time %d)\n", nt->nonterminal_id, time(0)-start_of_nt);
	ptraci = teppic;
	return FALSE;

}
#line 218 "services/words-module/Chapter 4/Preform.w"
;
		}
		if (nt->multiplicitous) 
{
#line 230 "services/words-module/Chapter 4/Preform.w"
	#ifdef CORE_MODULE
	added_to_result = QP;
	acc_result = (void *) SyntaxTree__add_reading((parse_node *) acc_result, QP, W);
	#endif
	goto Fail;

}
#line 220 "services/words-module/Chapter 4/Preform.w"
;
	} else {
		Q = pr->match_number; QP = NULL;
	}

}
#line 188 "services/words-module/Chapter 4/Preform.w"
;
	Instrumentation__note_production_match(pr, W);
	
{
#line 237 "services/words-module/Chapter 4/Preform.w"
	if (ptraci) {
		
{
#line 256 "services/words-module/Chapter 4/Preform.w"
	if (pr->match_number >= 26) {
		LOG("production /%c%c/: ", 'a'+pr->match_number-26, 'a'+pr->match_number-26);
	} else {
		LOG("production /%c/: ", 'a'+pr->match_number);
	}

}
#line 238 "services/words-module/Chapter 4/Preform.w"
;
		LOG("succeeded (%s): ", (slow_scan_needed)?"slowly":"quickly");
		LOG("result: %d\n", Q); LOG_OUTDENT;
	}

}
#line 190 "services/words-module/Chapter 4/Preform.w"
;
	
{
#line 68 "services/words-module/Chapter 4/Preform.w"
	Instrumentation__note_nonterminal_match(nt, W);
	if (result) *result = Q; if (result_p) *result_p = QP;
	most_recent_result = Q; most_recent_result_p = QP;
	ptraci = teppic;
	return success_rval;

}
#line 191 "services/words-module/Chapter 4/Preform.w"
;

	Fail:
	Instrumentation__note_production_fail(pr);
	
{
#line 244 "services/words-module/Chapter 4/Preform.w"
	if (ptraci) {
		
{
#line 256 "services/words-module/Chapter 4/Preform.w"
	if (pr->match_number >= 26) {
		LOG("production /%c%c/: ", 'a'+pr->match_number-26, 'a'+pr->match_number-26);
	} else {
		LOG("production /%c/: ", 'a'+pr->match_number);
	}

}
#line 245 "services/words-module/Chapter 4/Preform.w"
;
		#ifdef CORE_MODULE
		if (added_to_result) LOG("added to result (%s): $P\n",
			(slow_scan_needed)?"slowly":"quickly", added_to_result);
		else
		#endif
			LOG("failed (%s)\n", (slow_scan_needed)?"slowly":"quickly");
		LOG_OUTDENT;
	}

}
#line 195 "services/words-module/Chapter 4/Preform.w"
;

}
#line 140 "services/words-module/Chapter 4/Preform.w"
;
		} else 
{
#line 152 "services/words-module/Chapter 4/Preform.w"
	if (ptraci) {
		LOG("production in %V: ", nt->nonterminal_id);
		Instrumentation__log_production(pr, FALSE);
		LOG(": <%W> violates length ", W);
		Instrumentation__log_extremes(&(pr->opt.pr_extremes));
		LOG("\n");
	}

}
#line 141 "services/words-module/Chapter 4/Preform.w"
;
	} else 
{
#line 161 "services/words-module/Chapter 4/Preform.w"
	if (ptraci) {
		LOG("production in %V: ", nt->nonterminal_id);
		Instrumentation__log_production(pr, FALSE);
		LOG(": <%W> violates ", W);
		Instrumentation__log_ntic(&(pr->opt.pr_ntic));
		LOG("\n");
	}

}
#line 142 "services/words-module/Chapter 4/Preform.w"
;

}
#line 108 "services/words-module/Chapter 4/Preform.w"
;
			}
		}
		if ((nt->multiplicitous) && (acc_result)) {
			int Q = TRUE; void *QP = acc_result;
			
{
#line 68 "services/words-module/Chapter 4/Preform.w"
	Instrumentation__note_nonterminal_match(nt, W);
	if (result) *result = Q; if (result_p) *result_p = QP;
	most_recent_result = Q; most_recent_result_p = QP;
	ptraci = teppic;
	return success_rval;

}
#line 113 "services/words-module/Chapter 4/Preform.w"
;
		}
	} else 
{
#line 118 "services/words-module/Chapter 4/Preform.w"
	if (ptraci) {
		LOG("%V: <%W> violates ", nt->nonterminal_id, W);
		Instrumentation__log_ntic(&(nt->opt.nt_ntic));
		LOG("\n");
	}

}
#line 115 "services/words-module/Chapter 4/Preform.w"
;

}
#line 86 "services/words-module/Chapter 4/Preform.w"
;

}
#line 44 "services/words-module/Chapter 4/Preform.w"
;

	
{
#line 59 "services/words-module/Chapter 4/Preform.w"
	Instrumentation__note_nonterminal_fail(nt);
	if (ptraci) LOG("Failed %V (time %d)\n", nt->nonterminal_id, time(0)-start_of_nt);
	ptraci = teppic;
	return FALSE;

}
#line 46 "services/words-module/Chapter 4/Preform.w"
;
}

#line 564 "services/words-module/Chapter 4/Preform.w"
int Preform__next_strut_posn_after(wording W, ptoken *start, int len, int from) {
	int last_legal_position = Wordings__last_wn(W) - len + 1;
	while (from <= last_legal_position) {
		ptoken *pt;
		int pos = from;
		for (pt = start; pt; pt = pt->next_pt) {
			if (pt->ptoken_category == FIXED_WORD_PTC) {
				if (Preform__parse_fixed_word_ptoken(pos, pt)) pos++;
				else break;
			} else {
				int q = Preform__parse_nt_against_word_range(pt->nt_pt,
					Wordings__new(pos, pos+pt->nt_pt->opt.nt_extremes.max_words-1),
					NULL, NULL);
				if (pt->negated_ptoken) q = q?FALSE:TRUE;
				if (q) pos += pt->nt_pt->opt.nt_extremes.max_words;
				else break;
			}
			if (pos-from >= len) return from;
		}
		from++;
	}
	return -1;
}

#line 591 "services/words-module/Chapter 4/Preform.w"
int Preform__parse_fixed_word_ptoken(int wn, ptoken *pt) {
	vocabulary_entry *ve = Lexer__word(wn);
	int m = pt->disallow_unexpected_upper;
	ptoken *alt;
	for (alt = pt; alt; alt = alt->alternative_ptoken)
		if ((ve == alt->ve_pt) &&
			((m == FALSE) || (Word__unexpectedly_upper_case(wn) == FALSE)))
			return (pt->negated_ptoken)?FALSE:TRUE;
	return (pt->negated_ptoken)?TRUE:FALSE;
}

#line 602 "services/words-module/Chapter 4/Preform.w"
int preform_nonterminal_NTMR(wording W, int *X, void **XP) {

#line 16 "services/words-module/Chapter 4/Basic Nonterminals.w"
	nonterminal *nt = Nonterminals__detect(Lexer__word(Wordings__first_wn(W)));
	if (nt) { *XP = nt;; return TRUE; }
	return FALSE;;
}

#line 21 "services/words-module/Chapter 4/Basic Nonterminals.w"
int if_start_of_paragraph_NTMR(wording W, int *X, void **XP) {

#line 26 "services/words-module/Chapter 4/Basic Nonterminals.w"
	int w1 = Wordings__first_wn(W);
	if ((w1 == 0) || (compare_word(w1-1, PARBREAK_V))) return TRUE;
	return FALSE;;
}

#line 31 "services/words-module/Chapter 4/Basic Nonterminals.w"
int if_not_cap_NTMR(wording W, int *X, void **XP) {

#line 35 "services/words-module/Chapter 4/Basic Nonterminals.w"
	int w1 = Wordings__first_wn(W);
	if (Word__unexpectedly_upper_case(w1) == FALSE) return TRUE;
	return FALSE;;
}

#line 40 "services/words-module/Chapter 4/Basic Nonterminals.w"
int balanced_text_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 47 "services/words-module/Chapter 4/Basic Nonterminals.w"
int list_comma_division_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 54 "services/words-module/Chapter 4/Basic Nonterminals.w"
int any_integer_NTMR(wording W, int *X, void **XP) {

#line 66 "services/words-module/Chapter 4/Basic Nonterminals.w"
	if (Vocabulary__test_flags(Wordings__first_wn(W), NUMBER_MC)) {
		int N = Vocabulary__get_literal_number_value(Lexer__word(Wordings__first_wn(W)));
		*X = N;;
		return TRUE;
	}
	return FALSE;;
}

#line 74 "services/words-module/Chapter 4/Basic Nonterminals.w"
int quoted_text_NTMR(wording W, int *X, void **XP) {

#line 80 "services/words-module/Chapter 4/Basic Nonterminals.w"
	if ((Wordings__nonempty(W)) &&
		(Vocabulary__test_flags(Wordings__first_wn(W), TEXT_MC+TEXTWITHSUBS_MC))) {
		*X = Wordings__first_wn(W);; return TRUE;
	}
	return FALSE;;
}

#line 87 "services/words-module/Chapter 4/Basic Nonterminals.w"
int quoted_text_with_subs_NTMR(wording W, int *X, void **XP) {

#line 88 "services/words-module/Chapter 4/Basic Nonterminals.w"
	if ((Wordings__nonempty(W)) &&
		(Vocabulary__test_flags(Wordings__first_wn(W), TEXTWITHSUBS_MC))) {
		*X = Wordings__first_wn(W);; return TRUE;
	}
	return FALSE;;
}

#line 95 "services/words-module/Chapter 4/Basic Nonterminals.w"
int quoted_text_without_subs_NTMR(wording W, int *X, void **XP) {

#line 96 "services/words-module/Chapter 4/Basic Nonterminals.w"
	if ((Wordings__nonempty(W)) &&
		(Vocabulary__test_flags(Wordings__first_wn(W), TEXT_MC))) {
		*X = Wordings__first_wn(W);; return TRUE;
	}
	return FALSE;;
}

#line 103 "services/words-module/Chapter 4/Basic Nonterminals.w"
int empty_text_NTMR(wording W, int *X, void **XP) {

#line 108 "services/words-module/Chapter 4/Basic Nonterminals.w"
	if ((Wordings__nonempty(W)) &&
		(Word__compare_by_strcmp(Wordings__first_wn(W), U"\"\""))) {
		*X = Wordings__first_wn(W);; return TRUE;
	}
	return FALSE;;
}

#line 27 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__initialise_nonterminal_data(nonterminal_instrumentation_data *ins) {
	ins->watched = FALSE;
	ins->nonterminal_tries = 0; ins->nonterminal_matches = 0;
}

#line 32 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__watch(nonterminal *nt, int state) {
	nt->ins.watched = state;
}

#line 39 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__note_nonterminal_match(nonterminal *nt, wording W) {
	nt->ins.nonterminal_tries++;
	nt->ins.nonterminal_matches++;
}

#line 44 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__note_nonterminal_fail(nonterminal *nt) {
	nt->ins.nonterminal_tries++;
}

#line 60 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__initialise_production_data(production_instrumentation_data *ins) {
	ins->production_tries = 0; ins->production_matches = 0;
	ins->sample_text = EMPTY_WORDING;
}

#line 68 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__note_production_match(production *pr, wording W) {
	pr->ins.production_tries++;
	pr->ins.production_matches++;
	if (Wordings__length(pr->ins.sample_text) < Wordings__length(W))
		pr->ins.sample_text = W;
}

#line 75 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__note_production_fail(production *pr) {
	pr->ins.production_tries++;
}

#line 86 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__initialise_ptoken_data(ptoken_instrumentation_data *ins) {
	ins->to_keep_this_from_being_empty_which_is_nonstandard_C = 0;
}

#line 94 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log(void) {
	int detailed = FALSE;
	nonterminal *nt;
	LOOP_OVER(nt, nonterminal) {
		Instrumentation__log_nt(nt, detailed);
		LOG("\n");
	}
}

#line 103 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log_nt(nonterminal *nt, int detailed) {
	LOG("%V ", nt->nonterminal_id);
	if (nt->marked_internal) LOG("internal ");
	if (nt->ins.nonterminal_tries > 0)
		LOG("hits %d/%d ", nt->ins.nonterminal_matches, nt->ins.nonterminal_tries);
	LOG("nti "); Instrumentation__log_bit(NTI__nt_incidence_bit(nt));
	LOG(" constraint "); Instrumentation__log_ntic(&(nt->opt.nt_ntic));
	LOG(" extremes ");
	Instrumentation__log_extremes(&(nt->opt.nt_extremes));
	LOG("\n");
	LOG_INDENT;
	for (production_list *pl = nt->first_pl; pl;
		pl = pl->next_pl)
		Instrumentation__log_production_list(pl, detailed);
	LOG_OUTDENT;
}

#line 121 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log_ntic(nti_constraint *ntic) {
	int c = 0;
	if (ntic->DW_req) { if (c++ > 0) LOG(" & "); LOG("DW = "); Instrumentation__log_bitmap(ntic->DW_req); }
	if (ntic->DS_req) { if (c++ > 0) LOG(" & "); LOG("DS = "); Instrumentation__log_bitmap(ntic->DS_req); }
	if (ntic->CW_req) { if (c++ > 0) LOG(" & "); LOG("CW = "); Instrumentation__log_bitmap(ntic->CW_req); }
	if (ntic->CS_req) { if (c++ > 0) LOG(" & "); LOG("CS = "); Instrumentation__log_bitmap(ntic->CS_req); }
	if (ntic->FW_req) { if (c++ > 0) LOG(" & "); LOG("FW = "); Instrumentation__log_bitmap(ntic->FW_req); }
	if (ntic->FS_req) { if (c++ > 0) LOG(" & "); LOG("FS = "); Instrumentation__log_bitmap(ntic->FS_req); }
	if (c == 0) LOG("(none)");
}

#line 132 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log_bitmap(int bm) {
	LOG("{");
	int c = 0;
	for (int i=0; i<32; i++) {
		int b = 1 << i;
		if (bm & b) {
			if (c++ > 0) LOG(", ");
			Instrumentation__log_bit(b);
		}
	}
	LOG("}");
}

#line 145 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log_bit(int b) {
	for (int i=0; i<32; i++) if (b == (1 << i)) {
		if (i < RESERVED_NT_BITS) LOG("r");
		LOG("%d", i);
	}
}

#line 152 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log_extremes(length_extremes *E) {
	LOG("[%d, ", E->min_words);
	if (E->max_words == INFINITE_WORD_COUNT) LOG("infinity)");
	else LOG("%d]", E->max_words);
}

#line 159 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log_production_list(production_list *pl, int detailed) {
	LOG("%J:\n", pl->definition_language);
	LOG_INDENT;
	for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
		Instrumentation__log_production(pr, detailed);
		LOG("\n  ");
		if (pr->ins.production_tries > 0)
			LOG("(hits %d/%d) ", pr->ins.production_matches, pr->ins.production_tries);
		if (Wordings__nonempty(pr->ins.sample_text)) {
			if (Wordings__length(pr->ins.sample_text) > 8) LOG("(matched long text) ");
			else LOG("(matched: '%W') ", pr->ins.sample_text);
		}
		LOG("constraint ");
		Instrumentation__log_ntic(&(pr->opt.pr_ntic));
		LOG(" extremes ");
		Instrumentation__log_extremes(&(pr->opt.pr_extremes));
		LOG("\n");
	}
	LOG_OUTDENT;
}

#line 181 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log_production(production *pr, int detailed) {
	if (pr->first_pt == NULL) LOG("<empty-production>");
	for (ptoken *pt = pr->first_pt; pt; pt = pt->next_pt) {
		Instrumentation__log_ptoken(pt, detailed);
		LOG(" ");
	}
}

#line 190 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__log_ptoken(ptoken *pt, int detailed) {
	if ((detailed) && (pt->opt.ptoken_position != 0))
		LOG("(@%d)", pt->opt.ptoken_position);
	if ((detailed) && (pt->opt.strut_number >= 0))
		LOG("(S%d)", pt->opt.strut_number);
	if (pt->disallow_unexpected_upper) LOG("_");
	if (pt->negated_ptoken) LOG("^");
	if (pt->range_starts >= 0) {
		LOG("{"); if (detailed) LOG("%d:", pt->range_starts);
	}
	for (ptoken *alt = pt; alt; alt = alt->alternative_ptoken) {
		if (alt->nt_pt) {
			LOG("%V", alt->nt_pt->nonterminal_id);
			if (detailed) LOG("=%d", alt->result_index);
		} else {
			LOG("%V", alt->ve_pt);
		}
		if (alt->alternative_ptoken) LOG("/");
	}
	if (pt->range_ends >= 0) {
		if (detailed) LOG(":%d", pt->range_ends); LOG("}");
	}
}

#line 217 "services/words-module/Chapter 4/Instrumentation.w"
void Instrumentation__write_ptoken(OUTPUT_STREAM, ptoken *pt) {
	if (pt->disallow_unexpected_upper) WRITE("_");
	if (pt->negated_ptoken) WRITE("^");
	if (pt->range_starts >= 0) WRITE("{");
	for (ptoken *alt = pt; alt; alt = alt->alternative_ptoken) {
		if (alt->nt_pt) {
			WRITE("%V", alt->nt_pt->nonterminal_id);
		} else {
			WRITE("%V", alt->ve_pt);
		}
		if (alt->alternative_ptoken) WRITE("/");
	}
	if (pt->range_ends >= 0) WRITE("}");
}

#line 18 "services/words-module/Chapter 4/Preform Utilities.w"
word_assemblage PreformUtilities__merge(nonterminal *nt, int pnum,
	word_assemblage ingredient) {
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl) {
		int N = 0;
		for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
			if (N == pnum) {
				word_assemblage wa = WordAssemblages__lit_0();
				ptoken *pt;
				for (pt = pr->first_pt; pt; pt = pt->next_pt) {
					if (pt->ptoken_category == FIXED_WORD_PTC) {
						wa = WordAssemblages__join(wa, WordAssemblages__lit_1(pt->ve_pt));
					} else if (pt->ptoken_category == MULTIPLE_WILDCARD_PTC) {
						wa = WordAssemblages__join(wa, ingredient);
					}
				}
				return wa;
			}
			N++;
		}
	}
	return WordAssemblages__lit_0(); 
}

#line 45 "services/words-module/Chapter 4/Preform Utilities.w"
word_assemblage PreformUtilities__wording(nonterminal *nt, int pnum) {
	return PreformUtilities__merge(nt, pnum, WordAssemblages__lit_0());
}

#line 52 "services/words-module/Chapter 4/Preform Utilities.w"
vocabulary_entry *PreformUtilities__word(nonterminal *nt, int pnum) {
	word_assemblage wa = PreformUtilities__merge(nt, pnum, WordAssemblages__lit_0());
	vocabulary_entry **words;
	int num_words;
	WordAssemblages__as_array(&wa, &words, &num_words);
	if (num_words == 1) return words[0];
	return NULL;
}

#line 66 "services/words-module/Chapter 4/Preform Utilities.w"
vocabulary_entry *PreformUtilities__find_corresponding_word(vocabulary_entry *ve,
	nonterminal *nt_from, nonterminal *nt_to) {
	for (production_list *pl_from = nt_from->first_pl, *pl_to = nt_to->first_pl;
		((pl_from) && (pl_to));
		pl_from = pl_from->next_pl, pl_to = pl_to->next_pl)
		for (production *pr_from = pl_from->first_pr, *pr_to = pl_to->first_pr;
			((pr_from) && (pr_to));
			pr_from = pr_from->next_pr, pr_to = pr_to->next_pr)
			for (ptoken *pt_from = pr_from->first_pt, *pt_to = pr_to->first_pt;
				((pt_from) && (pt_to));
				pt_from = pt_from->next_pt, pt_to = pt_to->next_pt)
				if ((pt_from->ptoken_category == FIXED_WORD_PTC) &&
					(pt_to->ptoken_category == FIXED_WORD_PTC))
					if (ve == pt_from->ve_pt)
						return pt_to->ve_pt;
	return ve; 
}

#line 92 "services/words-module/Chapter 4/Preform Utilities.w"
match_avinue *PreformUtilities__define_trie(nonterminal *nt, int end,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	match_avinue *ave = NULL;
	for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl)
		if (pl->definition_language == nl) {
			if (pl->as_avinue) return pl->as_avinue;
			
{
#line 110 "services/words-module/Chapter 4/Preform Utilities.w"
	int list_grammar = NOT_APPLICABLE; 
	for (production *pr = pl->first_pr; pr; pr = pr->next_pr) {
		ptoken *first = pr->first_pt;
		if (first == NULL) continue;
		ptoken *second = first->next_pt;
		if ((second) && (second->next_pt)) {
			Instrumentation__log_production(pr, FALSE);
			PreformUtilities__production_error(nt, pr,
				"trie line with more than 2 words");
		}
		
{
#line 139 "services/words-module/Chapter 4/Preform Utilities.w"
	int this_end = end;
	ptoken *entry = NULL;
	if ((first->ptoken_category == MULTIPLE_WILDCARD_PTC) &&
		(second) && (second->ptoken_category == NONTERMINAL_PTC)) {
		entry = second; this_end = TRIE_END;
	}
	if ((first->ptoken_category == NONTERMINAL_PTC) &&
		(second) && (second->ptoken_category == MULTIPLE_WILDCARD_PTC)) {
		entry = first; this_end = TRIE_START;
	}
	if ((first->ptoken_category == NONTERMINAL_PTC) && (second == NULL)) {
		entry = first;
	}

	if (entry) {
		if (list_grammar == FALSE) 
{
#line 167 "services/words-module/Chapter 4/Preform Utilities.w"
	PreformUtilities__production_error(nt, pr,
		"this should either be a list of other nonterminals, or a list of patterns "
		"and instructions, but not a mixture");

}
#line 154 "services/words-module/Chapter 4/Preform Utilities.w"
;
		
{
#line 172 "services/words-module/Chapter 4/Preform Utilities.w"
	match_avinue *next_mt =
		Tries__duplicate_avinue(PreformUtilities__define_trie(entry->nt_pt, this_end, nl));
	if (ave == NULL) ave = next_mt;
	else {
		match_avinue *m = ave;
		while (m->next) m = m->next;
		m->next = next_mt;
	}

}
#line 155 "services/words-module/Chapter 4/Preform Utilities.w"
;
		list_grammar = TRUE;
	} else {
		if (list_grammar == TRUE) 
{
#line 167 "services/words-module/Chapter 4/Preform Utilities.w"
	PreformUtilities__production_error(nt, pr,
		"this should either be a list of other nonterminals, or a list of patterns "
		"and instructions, but not a mixture");

}
#line 158 "services/words-module/Chapter 4/Preform Utilities.w"
;
		if (second == NULL)
			PreformUtilities__production_error(nt, pr,
				"there should be two words here, a pattern and an instruction");
		
{
#line 182 "services/words-module/Chapter 4/Preform Utilities.w"
	if (ave == NULL) ave = Tries__new_avinue(end);
	TEMPORARY_TEXT(from)
	WRITE_TO(from, "%V", first->ve_pt);
	Tries__add_to_avinue(ave, from, Vocabulary__get_exemplar(second->ve_pt, FALSE));
	DISCARD_TEXT(from)

}
#line 162 "services/words-module/Chapter 4/Preform Utilities.w"
;
		list_grammar = FALSE;
	}

}
#line 120 "services/words-module/Chapter 4/Preform Utilities.w"
;
	}

}
#line 98 "services/words-module/Chapter 4/Preform Utilities.w"
;
			pl->as_avinue = ave;
		}
	return ave;
}

#line 191 "services/words-module/Chapter 4/Preform Utilities.w"
void PreformUtilities__log_avinues(void) {
	nonterminal *nt;
	LOOP_OVER(nt, nonterminal)
		for (production_list *pl = nt->first_pl; pl; pl = pl->next_pl)
			if (pl->as_avinue)
				LOG("\n\n%V ($J)\n%a",
					nt->nonterminal_id, pl->definition_language, pl->as_avinue);
}

#line 207 "services/words-module/Chapter 4/Preform Utilities.w"
void PreformUtilities__production_error(nonterminal *nt, production *pr, char *message) {
	PreformUtilities__error(WordAssemblages__lit_0(), nt, pr, message);
}

#line 217 "services/words-module/Chapter 4/Preform Utilities.w"
void PreformUtilities__error(word_assemblage base_text, nonterminal *nt,
	production *pr, char *message) {
	#ifdef PREFORM_ERROR_WORDS_CALLBACK
	PREFORM_ERROR_WORDS_CALLBACK(base_text, nt, pr, message);
	#endif
	#ifndef PREFORM_ERROR_WORDS_CALLBACK
	if (pr) {
		LOG("The production at fault is:\n");
		Instrumentation__log_production(pr, FALSE); LOG("\n");
	}
	TEMPORARY_TEXT(ERM)
	if (nt == NULL)
		WRITE_TO(ERM, "(no nonterminal)");
	else
		WRITE_TO(ERM, "nonterminal %w",
			Vocabulary__get_exemplar(nt->nonterminal_id, FALSE));
	WRITE_TO(ERM, ": ");

	if (WordAssemblages__nonempty(base_text))
		WRITE_TO(ERM, "can't conjugate verb '%A': ", &base_text);

	if (pr) {
		TEMPORARY_TEXT(TEMP)
		for (ptoken *pt = pr->first_pt; pt; pt = pt->next_pt) {
			Instrumentation__write_ptoken(TEMP, pt);
			if (pt->next_pt) WRITE_TO(TEMP, " ");
		}
		WRITE_TO(ERM, "line %d ('%S'): ", pr->match_number, TEMP);
		DISCARD_TEXT(TEMP)
	}
	WRITE_TO(ERM, "%s", message);
	Errors__with_text("Preform error: %S", ERM);
	DISCARD_TEXT(ERM)
	#endif
}
