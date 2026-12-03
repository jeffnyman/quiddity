/* Probe of the lexicon and linguistics modules, for behavior which upstream's
 * linguistics-test cases do not cover: registering and retrieving excerpt meanings
 * in every parsing mode (exact, subset, parametrised with blanks, maximal), the
 * lexicon's statistics, nouns with plurals and disambiguation, adjectives, cardinals
 * and ordinals, determiners and quantifiers, pronouns, time periods, verb usages,
 * forms and meanings, prepositions, the verb nonterminals, noun phrases, and whole
 * sentences, with the module's debugging log aspects switched on.
 * LinguisticsProbeTests makes the same calls and compares its output with this
 * probe's transcript (linguistics-oracle.txt).
 *
 * The probe includes the reference build's tangled linguistics-test.c, with its main
 * renamed, so it runs the modules exactly as configured in that tool. Standard output
 * is unbuffered, so that it interleaves with standard error as the test expects.
 * Regenerate on Linux, from this directory:
 *   clang -std=c11 -w -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX \
 *     -DTANGLED='"<reference>/inform/services/linguistics-test/Tangled/linguistics-test.c"' \
 *     linguistics-probe.c -o linguistics-probe -lm -pthread
 *   ./linguistics-probe <reference>/inform/services/linguistics-test/Tangled/Syntax.preform \
 *     <reference>/inform/services/linguistics-test/Tests/vocabulary.txt > linguistics-oracle.txt 2>&1 */
#define main linguistics_test_main
#include TANGLED
#undef main

static text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

static wording Fed(const char *s) { return Feeds__feed_text(T(s)); }

static void Heading(const char *s) { PRINT("\n== %s\n", s); }

static text_stream *Name(text_stream *S) { return (S)?S:T("-"); }

/* The results of a lexicon search, with their scores. */
static void Results(const char *s, unsigned int mc, wording W, parse_node *p) {
	PRINT("%s <%W> mc %08x:", s, W, mc);
	if (p == NULL) { PRINT(" none\n"); return; }
	PRINT("\n");
	for (; p; p = p->next_alternative) {
		PRINT("  score %d: ", Node__get_score(p));
		Node__log_subtree(STDOUT, p);
	}
}

static void Retrieve(unsigned int mc, const char *s) {
	wording W = Fed(s);
	Results("retrieve", mc, W, Lexicon__retrieve(mc, W));
}

static void Longest(unsigned int mc, const char *s) {
	wording W = Fed(s);
	Results("longest", mc, W, Lexicon__retrieve_longest_initial_segment(mc, W));
}

/* Upstream leaves the integer result of an internal nonterminal unset when its
 * definition does not set it (as with the voracious verb and preposition
 * nonterminals), so it is shown only where it is set. */
static int ParseR(nonterminal *nt, const char *name, const char *s, int show_r) {
	wording W = Fed(s);
	int r = Preform__parse_nt_against_word_range(nt, W, NULL, NULL);
	PRINT("%s <%W>: %d", name, W, r);
	if (r) {
		if (show_r) PRINT(" (r %d", most_recent_result); else PRINT(" (");
		for (int i = 1; i <= 2; i++) {
			wording RW = GET_RW(nt, i);
			if (Wordings__nonempty(RW)) PRINT(", rw%d <%W>", i, RW);
		}
		PRINT(")");
	}
	PRINT("\n");
	return r;
}

static int Parse(nonterminal *nt, const char *name, const char *s) {
	return ParseR(nt, name, s, TRUE);
}

static void ParseNode(nonterminal *nt, const char *name, const char *s) {
	int r = Parse(nt, name, s);
	if ((r) && (most_recent_result_p)) {
		for (parse_node *p = most_recent_result_p; p; p = p->next) Node__log_subtree(STDOUT, p);
	}
}

static void ProbeLexicon(void) {
	Heading("lexicon");
	Lexicon__register(MISCELLANEOUS_MC, Fed("big red ball"), NULL_GENERAL_POINTER);
	Lexicon__register(MISCELLANEOUS_MC, Fed("the big"), NULL_GENERAL_POINTER);
	Lexicon__register(EXACT_NOUN_MC, Fed("Mr Smith"), NULL_GENERAL_POINTER);
	Lexicon__register(MISCELLANEOUS_MC, Fed("( x ) frobs"), NULL_GENERAL_POINTER);
	Lexicon__register(ADJECTIVE_MC, Fed("put ( x ) on ( y )"), NULL_GENERAL_POINTER);
	Lexicon__register(ADJECTIVE_MC, Fed("( x ) between ( y ) and ( z )"), NULL_GENERAL_POINTER);
	Lexicon__register(ADJECTIVE_MC, Fed("( x ) fizzes"), NULL_GENERAL_POINTER);
	Lexicon__register(ADJECTIVE_MC, Fed("a lot of ( x )"), NULL_GENERAL_POINTER);
	Lexicon__register(ADJECTIVE_MC, Fed("swap ( ( x ) ) now"), NULL_GENERAL_POINTER);
	Lexicon__register(NOUN_MC, Fed("green door"), NULL_GENERAL_POINTER);
	Lexicon__register(NOUN_MC, Fed("door"), NULL_GENERAL_POINTER);
	Lexicon__register(NOUN_MC, Fed("Chamber 11"), NULL_GENERAL_POINTER);
	Lexicon__register(NOUN_MC, Fed("big green door"), NULL_GENERAL_POINTER);
	ExcerptMeanings__log_all();
	Retrieve(MISCELLANEOUS_MC, "big red ball");
	Retrieve(MISCELLANEOUS_MC, "the big red ball");
	Retrieve(MISCELLANEOUS_MC, "big red");
	Retrieve(MISCELLANEOUS_MC, "(big red ball)");
	Retrieve(MISCELLANEOUS_MC, "the big");
	Retrieve(MISCELLANEOUS_MC, "big");
	Retrieve(MISCELLANEOUS_MC + EXACT_NOUN_MC, "Mr Smith");
	Retrieve(NOUN_MC + EXACT_NOUN_MC, "Mr Smith");
	Retrieve(NOUN_MC + EXACT_NOUN_MC, "green door");
	Retrieve(NOUN_MC, "door");
	Retrieve(NOUN_MC, "the door");
	Retrieve(NOUN_MC, "green");
	Retrieve(NOUN_MC, "door green");
	Retrieve(NOUN_MC, "11");
	Retrieve(NOUN_MC, "chamber");
	Retrieve(NOUN_MC, "a big door");
	Retrieve(NOUN_MC, "window");
	Retrieve(ADJECTIVE_MC, "the vase fizzes");
	Retrieve(ADJECTIVE_MC, "put the cup on the table");
	Retrieve(ADJECTIVE_MC, "put on the table");
	Retrieve(ADJECTIVE_MC, "put ( the cup on ) on the table");
	Retrieve(ADJECTIVE_MC, "the cup between the bowl and the plate");
	Retrieve(ADJECTIVE_MC, "the cup between the bowl");
	Retrieve(ADJECTIVE_MC, "a lot of fish");
	Retrieve(ADJECTIVE_MC, "swap ( red ) now");
	Retrieve(ADJECTIVE_MC, "fizzes");
	Longest(MISCELLANEOUS_MC, "big red ball and more");
	Longest(MISCELLANEOUS_MC, "the big thing");
	Longest(NOUN_MC, "green door ajar");
	PRINT("hash of <big red ball>: %08x\n", Lexicon__wording_hash(Fed("big red ball")));
	PRINT("hash of <11 \"text\">: %08x\n", Lexicon__wording_hash(Fed("11 \"text\"")));
	FromLexicon__statistics();
}

static void ProbeNouns(void) {
	Heading("nouns");
	noun *N1 = Nouns__new_common_noun(Fed("blue box"), NEUTER_GENDER,
		ADD_TO_LEXICON_NTOPT + WITH_PLURAL_FORMS_NTOPT, NOUN_MC, NULL_GENERAL_POINTER, NULL);
	noun *N2 = Nouns__new_proper_noun(Fed("Blue Peter"), MASCULINE_GENDER,
		ADD_TO_LEXICON_NTOPT, NOUN_MC, NULL, NULL);
	noun *N3 = Nouns__new_common_noun(Fed("mouse"), FEMININE_GENDER,
		ADD_TO_LEXICON_NTOPT + WITH_PLURAL_FORMS_NTOPT, NOUN_MC, NULL_GENERAL_POINTER, NULL);
	noun *N4 = Nouns__new_common_noun(EMPTY_WORDING, NEUTER_GENDER, 0, NOUN_MC, NULL_GENERAL_POINTER, NULL);
	Nouns__supply_text(N4, Fed("wren"), NULL, NEUTER_GENDER, PLURAL_NUMBER, ADD_TO_LEXICON_NTOPT);
	noun *N5 = Nouns__new_proper_noun(Fed("Blue"), NEUTER_GENDER,
		ADD_TO_LEXICON_NTOPT + WITH_PLURAL_FORMS_NTOPT, EXACT_NOUN_MC, NULL, NULL);
	noun *list[5] = { N1, N2, N3, N4, N5 };
	for (int i = 0; i < 5; i++) {
		noun *N = list[i];
		PRINT("$z: subclass %d proper %d common %d sing <%W> pl <%W> incl-blue %d\n",
			N, Nouns__subclass(N), Nouns__is_proper(N), Nouns__is_common(N),
			Nouns__nominative(N, FALSE), Nouns__nominative(N, TRUE),
			Nouns__nominative_singular_includes(N, Lexer__word(Wordings__first_wn(Fed("blue")))));
	}
	const char *probes[] = { "blue box", "blue boxes", "blue", "box", "mice", "the mouse", "Blue Peter",
		"peter", "wren", "Blue", NULL };
	for (int i = 0; probes[i]; i++) {
		wording W = Fed(probes[i]);
		parse_node *p = Lexicon__retrieve(NOUN_MC + EXACT_NOUN_MC, W);
		Results("noun", NOUN_MC + EXACT_NOUN_MC, W, p);
		if (p) {
			noun_usage *nu = Nouns__disambiguate(p, FALSE);
			PRINT("  disambiguated: $z", nu->noun_used);
			Nouns__write_usage(STDOUT, nu);
			nu = Nouns__disambiguate(p, TRUE);
			if (nu) PRINT(" / common only: $z", nu->noun_used); else PRINT(" / common only: none");
			PRINT("\n");
		}
		parse_node *q = Node__new(UNPARSED_NOUN_NT);
		Node__set_text(q, W);
		Nouns__recognise(q);
		Node__log_subtree(STDOUT, q);
	}
}

static void ProbeAdjectives(void) {
	Heading("adjectives");
	adjective *A1 = Adjectives__declare(Fed("open"), NULL);
	adjective *A2 = Adjectives__declare(Fed("very heavy"), NULL);
	adjective *A3 = Adjectives__declare(Fed("open"), NULL);
	adjective *A4 = Adjectives__declare(Fed("empty"), NULL);
	PRINT("same: %d %d\n", (A1 == A3), (A1 == A4));
	Adjectives__write(STDOUT, A1); PRINT(" "); Adjectives__write(STDOUT, A2); PRINT(" ");
	Adjectives__write(STDOUT, NULL); PRINT("\n");
	Adjectives__test_adjective(STDOUT, Fed("tall"));
	PRINT("\n");
	const char *probes[] = { "open", "very heavy", "heavy", "empty", "tall", "closed", NULL };
	for (int i = 0; probes[i]; i++) {
		adjective *adj = Adjectives__parse(Fed(probes[i]));
		PRINT("adjective %s: ", probes[i]); Adjectives__write(STDOUT, adj);
		if (adj) PRINT(" (lcon %d)", Adjectives__from_lcon(Stock__to_lcon(adj->in_stock)) == adj);
		PRINT("\n");
	}
}

static void ProbeNumbers(void) {
	Heading("numbers");
	const char *probes[] = { "five", "5", "twelve", "thirteen", "-3", "fifth", "21st", "first", "0", NULL };
	for (int i = 0; probes[i]; i++) {
		Parse(cardinal_number_NTM, "<cardinal-number>", probes[i]);
		Parse(ordinal_number_NTM, "<ordinal-number>", probes[i]);
		Parse(cardinal_number_unlimited_NTM, "<cardinal-number-unlimited>", probes[i]);
	}
}

static void ProbeDeterminers(void) {
	Heading("determiners");
	const char *probes[] = { "all doors", "all of the doors", "not all doors", "not each door", "each door",
		"every man", "no door", "none of the doors", "some doors", "any door", "all but three doors",
		"all except 2 of the doors", "almost all doors", "almost no doors", "most of the people",
		"under half the people", "at least three doors", "at least 3", "at most four men",
		"exactly two men", "fewer than 5 apples", "not fewer than 5 apples", "less than six of the cats",
		"more than one door", "greater than 2 doors", "other than three doors", "three doors",
		"Three doors", "no one", "no one in particular", "the door", "not the door", "exactly", NULL };
	for (int i = 0; probes[i]; i++) {
		wording W = Fed(probes[i]);
		int P = -7; quantifier *Q = NULL;
		int x = Quantifiers__parse_against_text(W, &P, &Q);
		PRINT("%W: %d P %d ", W, x, P);
		Quantifiers__log(STDOUT, Q, P);
		if (Q) {
			PRINT(" negation ");
			Quantifiers__log(STDOUT, Quantifiers__get_negation(Q), P);
			PRINT(" now %d assertions %d one-true %d", Quantifiers__is_now_assertable(Q),
				Quantifiers__can_be_used_in_assertions(Q),
				Quantifiers__quant_requires_at_least_one_true_case(Q, P));
		}
		PRINT("\n");
	}
}

static void ProbePronouns(void) {
	Heading("pronouns");
	const char *probes[] = { "he", "him", "they", "them", "it", "you", "i", "me", "my", "our", "your",
		"his", "her", "their", "its", "here", "she", "there", NULL };
	for (int i = 0; probes[i]; i++) {
		wording W = Fed(probes[i]);
		nonterminal *nts[8] = { agent_pronoun_NTM, subject_pronoun_NTM, object_pronoun_NTM,
			possessive_pronoun_NTM, possessive_first_person_NTM, possessive_second_person_NTM,
			possessive_third_person_NTM, here_pronoun_NTM };
		PRINT("%W:", W);
		for (int j = 0; j < 8; j++) {
			if (Preform__parse_nt_against_word_range(nts[j], W, NULL, NULL)) {
				pronoun_usage *pu = most_recent_result_p;
				PRINT(" [%d", j); Pronouns__write_usage(STDOUT, pu); PRINT("]");
			} else PRINT(" [%d -]", j);
		}
		PRINT("\n");
	}
	pronoun_usage *pu = Pronouns__get_implied();
	Pronouns__write_usage(STDOUT, pu); PRINT("\n");
	PRINT("article may be definite: %d %d\n",
		Articles__may_be_definite(((article_usage *) Stock__find_in_sws(article_sws, Lexer__word(Wordings__first_wn(Fed("the")))))),
		Articles__may_be_definite(((article_usage *) Stock__find_in_sws(article_sws, Lexer__word(Wordings__first_wn(Fed("an")))))));
	Articles__write_lcon(STDOUT, Stock__first_form_in_usage(((article_usage *) Stock__find_in_sws(article_sws, Lexer__word(Wordings__first_wn(Fed("some")))))->usage));
	PRINT("\n");
}

static void ProbeOccurrences(void) {
	Heading("occurrences");
	const char *probes[] = { "for the third time", "the cat for the third time", "twice",
		"for only three times", "at most two turns", "for less than three turns", "at least once",
		"more than twice", "under 4 times", "over the second time", "for the second to fifth time",
		"for two to 4 turns", "thrice", "the third turn", "for 3 times", "the dog sleeps", "for times", NULL };
	time_period *tps[20]; int n = 0;
	for (int i = 0; probes[i]; i++) {
		wording W = Fed(probes[i]);
		time_period *tp = Occurrence__parse(W);
		PRINT("%W: ", W);
		if (tp) {
			PRINT("$t op %d units %d length %d until %d used <%W> unused <%W> count %d\n", tp,
				Occurrence__operator(tp), Occurrence__units(tp), Occurrence__length(tp),
				Occurrence__until(tp), Occurrence__used_wording(tp), Occurrence__unused_wording(tp),
				Occurrence__sorting_count(tp));
			tps[n++] = tp;
		} else PRINT("none\n");
	}
	for (int i = 0; i < n; i++) {
		for (int j = 0; j < n; j++) PRINT("%d ", Occurrence__compare_specificity(tps[i], tps[j]));
		PRINT("%d %d\n", Occurrence__compare_specificity(tps[i], NULL), Occurrence__compare_specificity(NULL, tps[i]));
	}
	PRINT("%d %d %d %d\n", Occurrence__operator(NULL), Occurrence__units(NULL), Occurrence__length(NULL), Occurrence__until(NULL));
	for (int c = -2; c <= 3; c++) { Certainty__write(STDOUT, c); PRINT("|"); }
	PRINT("\n");
}

static void ProbeVerbs(void) {
	Heading("verbs");
	VerbUsages__log_all();
	verb *V;
	LOOP_OVER(V, verb) {
		PRINT("$w: base ", V);
		verb_form *vf = Verbs__base_form(V);
		if (vf) Verbs__log_form(vf); else PRINT("none");
		PRINT(" lcon %d\n", (Verbs__from_lcon(Verbs__to_lcon(V)) == V));
		for (vf = V->first_form; vf; vf = vf->next_form) {
			PRINT("  form "); Verbs__log_form(vf);
			PRINT(" inf <%A> pos <%A> neg <%A> special %d first-unspecial $y\n",
				&(vf->infinitive_reference_text), &(vf->pos_reference_text), &(vf->neg_reference_text),
				Verbs__has_special_meanings(vf), Verbs__first_unspecial_meaning_of_verb_form(vf));
			for (verb_sense *vs = vf->list_of_senses; vs; vs = vs->next_sense) {
				PRINT("    sense $y meaningless %d regular ", &(vs->vm), VerbMeanings__is_meaningless(&(vs->vm)));
				rel *R = VerbMeanings__get_regular_meaning(&(vs->vm));
				if (R) PRINT("%S", R->debugging_log_name); else PRINT("-");
				special_meaning_holder *smh = VerbMeanings__get_special_meaning(&(vs->vm));
				PRINT(" special %S (%d) reversed %d\n", Name(SpecialMeanings__get_name(smh)),
					SpecialMeanings__get_metadata_N(smh), VerbMeanings__get_reversal_status_of_smf(&(vs->vm)));
			}
		}
	}
	verb_usage *vu;
	LOOP_OVER(vu, verb_usage) {
		VerbUsages__write_usage(STDOUT, vu);
		rel *R = VerbUsages__get_regular_meaning(vu, NULL, NULL);
		PRINT(" voice %d tense %d negated %d foreign %d meaning %S\n", VerbUsages__get_voice(vu),
			VerbUsages__get_tense_used(vu), VerbUsages__is_used_negatively(vu), VerbUsages__is_foreign(vu),
			Name((R)?(R->debugging_log_name):NULL));
	}
	verb_usage_tier *tier;
	for (tier = first_search_tier; tier; tier = tier->next_tier) {
		PRINT("tier %d:", tier->priority);
		for (vu = tier->tier_contents; vu; vu = vu->next_within_tier) PRINT(" %A", &(vu->vu_text));
		PRINT("\n");
	}
	PRINT("regular to be: "); VerbUsages__write_usage(STDOUT, regular_to_be);
	PRINT("\nnegated to be: "); VerbUsages__write_usage(STDOUT, negated_to_be);
	PRINT("\n");
	preposition *prep;
	LOOP_OVER(prep, preposition)
		PRINT("$p length %d\n", prep, Prepositions__length(prep));
	verb *OV = Verbs__new_operator_verb(VerbMeanings__regular(Relating__find(Fed("KNOWS"))));
	PRINT("operator verb $w: ", OV); Verbs__log_form(OV->first_form); PRINT("\n");
	special_meaning_holder *smh;
	LOOP_OVER(smh, special_meaning_holder)
		PRINT("special %S generic %d\n", SpecialMeanings__get_name(smh),
			SpecialMeanings__is(smh, SpecialMeanings__generic_smf));
	PRINT("special <combines>: %S\n", SpecialMeanings__get_name(SpecialMeanings__find_from_wording(Fed("combines"))));
	PRINT("special <nope>: %S\n", Name(SpecialMeanings__get_name(SpecialMeanings__find_from_wording(Fed("nope")))));

	const char *probes[] = { "is", "is not", "are", "carries", "carry", "does not carry", "carried",
		"has been", "was carried", "is carried by", "had", "will carry", "knows", "known", "greets",
		"is on", "is under", "be", "know", "Carries", "combines", NULL };
	struct { nonterminal *nt; const char *name; } nts[] = {
		{ nonimperative_verb_NTM, "<nonimperative-verb>" }, { copular_verb_NTM, "<copular-verb>" },
		{ negated_noncopular_verb_present_NTM, "<negated-noncopular-verb-present>" },
		{ universal_verb_NTM, "<universal-verb>" }, { negated_verb_NTM, "<negated-verb>" },
		{ past_tense_verb_NTM, "<past-tense-verb>" }, { adaptive_verb_NTM, "<adaptive-verb>" },
		{ adaptive_verb_infinitive_NTM, "<adaptive-verb-infinitive>" },
		{ instance_of_verb_NTM, "<instance-of-verb>" },
		{ instance_of_infinitive_form_NTM, "<instance-of-infinitive-form>" },
		{ modal_verb_NTM, "<modal-verb>" }, { preposition_NTM, "<preposition>" },
		{ copular_preposition_NTM, "<copular-preposition>" },
		{ permitted_preposition_NTM, "<permitted-preposition>" } };
	verb_conjugation *vc;
	int k = 0;
	LOOP_OVER(vc, verb_conjugation) if ((k++) % 2 == 0) vc->instance_of_verb = TRUE;
	for (int i = 0; probes[i]; i++) {
		char text[200]; sprintf(text, "%s the table", probes[i]);
		for (int j = 0; j < 14; j++) ParseR(nts[j].nt, nts[j].name, text, ((j >= 6) && (j < 11)));
		for (int j = 6; j < 11; j++) Parse(nts[j].nt, nts[j].name, probes[i]);
	}
}

static void ProbeNounPhrases(void) {
	Heading("noun phrases");
	permitted_verb = copular_verb;
	const char *probes[] = { "the box", "a box", "some boxes", "Beth", "An Apple", "the box and the bag",
		"the box, the bag and an apple", "the box, the bag, and an apple", "a box or a bag", "here", "they",
		"a container called the bin", "a box with capacity 2 and colour red", "a box with capacity 2, colour red",
		"a kind of container", "kinds of person", "worn", "carried", "initially carried", "on the table",
		"on the table and under the bed", "it with action", "a box having (b) carry", "under", "thing",
		"something carried", "running fast", "(the box) and the bag", "a box called (Fred) with weight 3",
		NULL };
	struct { nonterminal *nt; const char *name; } nts[] = {
		{ np_unparsed_NTM, "<np-unparsed>" }, { np_articled_NTM, "<np-articled>" },
		{ np_pronoun_or_articled_NTM, "<np-pronoun-or-articled>" },
		{ np_articled_list_NTM, "<np-articled-list>" }, { np_alternative_list_NTM, "<np-alternative-list>" },
		{ np_as_subject_NTM, "<np-as-subject>" }, { np_as_object_NTM, "<np-as-object>" },
		{ np_kind_phrase_NTM, "<np-kind-phrase>" }, { np_existential_NTM, "<np-existential>" } };
	for (int i = 0; probes[i]; i++)
		for (int j = 0; j < 9; j++) ParseNode(nts[j].nt, nts[j].name, probes[i]);
	parse_node *raw = Diagrams__new_UNPARSED_NOUN(Fed("the big box"));
	NounPhrases__annotate_by_articles(raw);
	Node__log_subtree(STDOUT, raw);
	PRINT("possessive: %d\n", Diagrams__is_possessive_RELATIONSHIP(
		Diagrams__new_RELATIONSHIP(Fed("with"), R_possession, Diagrams__new_UNPARSED_NOUN(Fed("x")))));
	PRINT("possessive: %d\n", Diagrams__is_possessive_RELATIONSHIP(
		Diagrams__new_RELATIONSHIP(Fed("with"), R_possession->reversed, Diagrams__new_UNPARSED_NOUN(Fed("x")))));
}

static void ProbeSentences(void) {
	Heading("sentences");
	trace_diagrams_mode = TRUE;
	const char *probes[] = { "Beth is a sailor for the third time", "Anna usually carries the table",
		"Anna carries the table rarely", "Usually Anna rarely carries the table",
		"Charles has been carrying the Ming vase twice", "The table is not carried by Beth",
		"Combine the man with the woman", "There is a woman who carries the table",
		"Beth greets the sailor", "a sailor who knows Beth is on the table",
		"Beth is a woman called Bee", "The description of the table is on the man", NULL };
	for (int i = 0; probes[i]; i++) {
		wording W = Fed(probes[i]);
		PRINT("-- %W\n", W);
		ParseR(sentence_NTM, "<sentence>", probes[i], FALSE);
		ParseR(sentence_without_occurrences_NTM, "<sentence-without-occurrences>", probes[i], FALSE);
	}
	trace_diagrams_mode = FALSE;
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	char *args[1] = { "linguistics-test" };
	Foundation__start(1, args);
	WordsModule__start();
	InflectionsModule__start();
	SyntaxModule__start();
	LexiconModule__start();
	LinguisticsModule__start();
	LoadPreform__load(Filenames__from_text(T(argv[1])), NULL);
	DL = STDOUT;
	Streams__enable_debugging(DL);
	Log__set_aspect(LINGUISTIC_STOCK_DA, TRUE);
	Log__set_aspect(VERB_USAGES_DA, TRUE);
	Log__set_aspect(VERB_FORMS_DA, TRUE);
	Log__set_aspect(EXCERPT_MEANINGS_DA, TRUE);
	Log__set_aspect(TIME_PERIODS_DA, TRUE);
	Banking__load_from_file(T(argv[2]));
	Log__set_aspect(EXCERPT_PARSING_DA, TRUE);
	ProbeLexicon();
	Log__set_aspect(EXCERPT_PARSING_DA, FALSE);
	ProbeNouns();
	ProbeAdjectives();
	ProbeNumbers();
	ProbeDeterminers();
	ProbePronouns();
	ProbeOccurrences();
	ProbeVerbs();
	ProbeNounPhrases();
	ProbeSentences();
	Heading("stock");
	Stock__log_all();
	PRINT("lcon of nothing: %d\n", (Stock__from_lcon(Lcon__of_id(100000)) == NULL));
	return 0;
}
