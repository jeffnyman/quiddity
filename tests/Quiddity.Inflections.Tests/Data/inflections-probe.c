/* Probe of the inflections module, for behavior which upstream's inflections-test
 * cases do not cover: linguistic constants and their sets, the plural dictionary,
 * lexical clusters, English declensions, articles, plurals, past participles and
 * adjective grading of longer word lists, full conjugations of the English verbs
 * (with their modal usages and flags), conjugation with irregular overrides, and a
 * small French-like grammar (probe.preform) for lifts, contractions, tables of
 * persons and passive auxiliaries. InflectionsProbeTests makes the same calls and
 * compares its output with this probe's transcript (inflections-oracle.txt).
 *
 * The probe includes the reference build's tangled inflections-test.c, with its main
 * renamed, so it runs the module exactly as configured in that tool. Regenerate on
 * Linux, from this directory:
 *   clang -std=c11 -w -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX \
 *     -DTANGLED='"<reference>/inform/services/inflections-test/Tangled/inflections-test.c"' \
 *     inflections-probe.c -o inflections-probe -lm -pthread
 *   ./inflections-probe <reference>/inform/services/inflections-test/Tangled/Syntax.preform . \
 *     > inflections-oracle.txt 2>&1 */
#define main inflections_test_main
#include TANGLED
#undef main

static int language_L_storage;
static void *language_L = &language_L_storage;

static text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

static wording Fed(const char *s) { return Feeds__feed_text(T(s)); }

static const char *Lang(void *nl) { return (nl == NULL) ? "-" : ((nl == language_L) ? "L" : "?"); }

static unsigned int seed = 12345;
static int Rand(int n) {
	seed = seed * 1103515245u + 12345u;
	return (int) ((seed >> 16) & 0x7fff) % n;
}

static text_stream *data_dir = NULL;

static filename *DataFile(const char *leaf) {
	text_stream *P = Str__new(); WRITE_TO(P, "%S/%s", data_dir, leaf);
	return Filenames__from_text(P);
}

/* The words of a data file fed into the lexer, other than paragraph breaks. */
static int file_words[10000]; static int no_file_words = 0;
static void FeedFile(const char *leaf) {
	no_file_words = 0;
	source_file *sf = TextFromFiles__feed_into_lexer(DataFile(leaf), NULL_GENERAL_POINTER);
	if (sf == NULL) { PRINT("File %s has failed to open\n", leaf); return; }
	LOOP_THROUGH_WORDING(i, sf->text_read)
		if (Lexer__word(i) != PARBREAK_V) file_words[no_file_words++] = i;
}

/* The lines of a data file, each fed into the lexer as a wording. */
static wording file_lines[1000]; static int no_file_lines = 0;
static void FeedLines(const char *leaf) {
	no_file_lines = 0;
	text_stream *P = Str__new(); WRITE_TO(P, "%S/%s", data_dir, leaf);
	char path[4096]; Str__copy_to_ISO_string(path, P, 4096);
	FILE *f = fopen(path, "r");
	char line[1000];
	while (fgets(line, 1000, f)) {
		int L = (int) strlen(line);
		while ((L > 0) && ((line[L-1] == '\n') || (line[L-1] == '\r'))) line[--L] = 0;
		if (L > 0) file_lines[no_file_lines++] = Fed(line);
	}
	fclose(f);
}

static void Lines(wording W) {
	PRINT(" [");
	LOOP_THROUGH_WORDING(i, W) {
		if (i > Wordings__first_wn(W)) PRINT(" ");
		PRINT("%d", Lexer__word_location(i).line_number);
	}
	PRINT("]");
}

/* ------------------------------------------------------------------------ */

static void ProbeLcon(void) {
	PRINT("== Lcon\n");
	int ids[] = { 0, 1, 2, 100, 65535, 131071, -1, -5 };
	for (int k = 0; k < 8; k++) {
		lcon_ti l = Lcon__of_id(ids[k]);
		PRINT("id %d: %d -> %d\n", ids[k], l, Lcon__get_id(l));
		l = Lcon__set_gender(l, FEMININE_GENDER);
		l = Lcon__set_person(l, THIRD_PERSON);
		l = Lcon__set_number(l, PLURAL_NUMBER);
		l = Lcon__set_voice(l, PASSIVE_VOICE);
		l = Lcon__set_case(l, 13);
		l = Lcon__set_tense(l, CUSTOM2_TENSE);
		l = Lcon__set_sense(l, NEGATIVE_SENSE);
		PRINT("  %d: %d %d %d %d %d %d %d %d:", l, Lcon__get_id(l), Lcon__get_gender(l),
			Lcon__get_person(l), Lcon__get_number(l), Lcon__get_voice(l), Lcon__get_case(l),
			Lcon__get_tense(l), Lcon__get_sense(l));
		Lcon__write(STDOUT, l, 127);
		l = Lcon__set_id(l, 77);
		l = Lcon__set_case(l, ACCUSATIVE_CASE);
		PRINT(" / %d:", l);
		Lcon__write(STDOUT, l, GENDER_LCW + CASE_LCW + TENSE_LCW);
		PRINT(" / %d %d %d\n", Lcon__same_but_for_case(l, Lcon__set_case(l, 3)),
			Lcon__same_but_for_case(l, Lcon__set_tense(l, 3)),
			Lcon__same_but_for_value_on_axis(SENSE_LCW, l, Lcon__set_sense(l, 0)));
	}
	lcon_ti set[200];
	int n = 0;
	for (int num = 0; num < 2; num++)
		for (int p = 0; p < 3; p++)
			set[n++] = Lcon__set_number(Lcon__set_person(Lcon__base(), p), num);
	PRINT("set:"); Lcon__write_set(STDOUT, set, n, PERSON_LCW + NUMBER_LCW); PRINT("\n");
	n = 5;
	PRINT("set:"); Lcon__write_set(STDOUT, set, n, PERSON_LCW + NUMBER_LCW); PRINT("\n");
	for (int k = 0; k < 40; k++) {
		int size = 1 + Rand(24);
		for (int j = 0; j < size; j++) {
			lcon_ti l = Lcon__base();
			l = Lcon__set_gender(l, 1 + Rand(3));
			l = Lcon__set_person(l, Rand(3));
			l = Lcon__set_number(l, Rand(2));
			l = Lcon__set_voice(l, Rand(2));
			l = Lcon__set_case(l, Rand(3));
			l = Lcon__set_tense(l, Rand(7));
			l = Lcon__set_sense(l, Rand(2));
			set[j] = l;
		}
		int desiderata = (k < 20) ? (1 + Rand(127)) : 127;
		PRINT("set %d/%d:", size, desiderata);
		Lcon__write_set(STDOUT, set, size, desiderata);
		PRINT("\n");
	}
}

static void ProbeWordLists(void) {
	PRINT("== Plurals\n");
	FeedFile("nouns.txt");
	for (int k = 0; k < no_file_words; k++) {
		wording W = Wordings__one_word(file_words[k]);
		TEMPORARY_TEXT(G) TEMPORARY_TEXT(P)
		WRITE_TO(G, "%W", W);
		int r = Pluralisation__regular(P, G, NULL);
		wording PW = EMPTY_WORDING;
		plural_dictionary_entry *pde = Pluralisation__make(W, &PW, NULL, NULL);
		PRINT("%S --> %S (%d) %W%s", G, P, r, PW, (pde)?" (dict)":"");
		Lines(PW);
		PRINT("\n");
	}
	PRINT("== Articles\n");
	FeedFile("articles.txt");
	for (int k = 0; k < no_file_words; k++) {
		TEMPORARY_TEXT(G) TEMPORARY_TEXT(A)
		WRITE_TO(G, "%W", Wordings__one_word(file_words[k]));
		ArticleInflection__preface_by_article(A, G, NULL);
		PRINT("%S --> %S\n", G, A);
	}
	PRINT("== Adjectives\n");
	FeedFile("adjectives.txt");
	for (int k = 0; k < no_file_words; k++) {
		wording W = Wordings__one_word(file_words[k]);
		PRINT("%W --> %W, %W, %W\n", W, Grading__make_comparative(W, NULL),
			Grading__make_superlative(W, NULL), Grading__make_quiddity(W, NULL));
	}
	wording Q = Fed("\"quoted text\" big");
	PRINT("%W --> %W, %W, %W\n", Q, Grading__make_comparative(Q, NULL),
		Grading__make_superlative(Q, NULL), Grading__make_quiddity(Q, NULL));
	PRINT("== Participles\n");
	FeedFile("participles.txt");
	for (int k = 0; k < no_file_words; k++) {
		wording W = Wordings__one_word(file_words[k]);
		PRINT("%W --> %W\n", W, PastParticiples__pasturise_wording(W));
	}
	const char *phrases[] = { "turning away from", "the turning point", "\"going\" home",
		"carefully opening the door", "nothing at all", "keep running" };
	for (int k = 0; k < 6; k++) {
		wording W = Fed(phrases[k]);
		wording PW = PastParticiples__pasturise_wording(W);
		PRINT("%W --> %W (%d)\n", W, PW, Wordings__length(PW));
	}
}

static void PrintPlurals(const char *s, void *nl) {
	wording W = Fed(s);
	PRINT("plurals of %W (%s):", W, Lang(nl));
	plural_dictionary_entry *pde = NULL;
	do {
		wording PW = EMPTY_WORDING;
		pde = Pluralisation__make(W, &PW, pde, nl);
		PRINT(" <%W>", PW);
		if (pde) PRINT("#%d", pde->allocation_id);
	} while (pde);
	PRINT("\n");
}

static void PrintForms(lexical_cluster *cl) {
	individual_form *in;
	LOOP_OVER_LINKED_LIST(in, individual_form, cl->listed) {
		wording W = Clusters__get_nominative_of_form(in);
		PRINT("  %W: %d n%d g%d %s", W, Clusters__get_lcon_of_form(in),
			Clusters__get_number_of_form(in), Clusters__get_gender_of_form(in),
			Lang(Clusters__language_of_form(in)));
		Lines(W);
		PRINT("\n");
	}
}

static void ProbeDictionaryAndClusters(void) {
	PRINT("== Dictionary\n");
	Pluralisation__register(Fed("person"), Fed("people"), NULL);
	Pluralisation__register(Fed("person"), Fed("persons"), language_L);
	Pluralisation__register(Fed("dwarf"), Fed("dwarves"), NULL);
	Pluralisation__register(Fed("wicker basket"), Fed("wicker baskets of doom"), NULL);
	Pluralisation__register(Fed("person"), Fed("peoples"), NULL);
	PrintPlurals("person", NULL);
	PrintPlurals("person", language_L);
	PrintPlurals("dwarf", NULL);
	PrintPlurals("wicker basket", NULL);
	PrintPlurals("large wicker basket", NULL);
	PrintPlurals("tall man", NULL);
	PrintPlurals("\"quoted\"", NULL);
	PrintPlurals("box of \"quoted\"", NULL);

	PRINT("== Clusters\n");
	FeedFile("nouns.txt");
	lexical_cluster *cl = Clusters__new();
	linked_list *L = Clusters__add(cl, Wordings__one_word(file_words[0]), NULL, NEUTER_GENDER, SINGULAR_NUMBER, TRUE);
	PRINT("added %d\n", LinkedLists__len(L));
	L = Clusters__add(cl, Wordings__one_word(file_words[12]), language_L, MASCULINE_GENDER, SINGULAR_NUMBER, TRUE);
	PRINT("added %d\n", LinkedLists__len(L));
	L = Clusters__add(cl, Fed("tall man"), NULL, FEMININE_GENDER, PLURAL_NUMBER, TRUE);
	PRINT("added %d\n", LinkedLists__len(L));
	PrintForms(cl);
	PRINT("get_form: %W / %W\n", Clusters__get_form(cl, FALSE), Clusters__get_form(cl, TRUE));
	PRINT("in L: %W / %W\n", Clusters__get_form_in_language(cl, FALSE, language_L),
		Clusters__get_form_in_language(cl, TRUE, language_L));
	PRINT("general: %W / %W / %W / %W\n", Clusters__get_form_general(cl, language_L, -1, -1),
		Clusters__get_form_general(cl, NULL, PLURAL_NUMBER, -1),
		Clusters__get_form_general(cl, NULL, -1, FEMININE_GENDER),
		Clusters__get_form_general(cl, NULL, SINGULAR_NUMBER, MASCULINE_GENDER));
	Clusters__set_plural_in_language(cl, Fed("peoplez"), language_L);
	PrintForms(cl);
	lexical_cluster *cl2 = Clusters__new();
	Clusters__add(cl2, Fed("goose"), NULL, NEUTER_GENDER, SINGULAR_NUMBER, FALSE);
	Clusters__set_plural_in_language(cl2, Fed("geese"), NULL);
	PrintForms(cl2);
	lexical_cluster *cl3 = Clusters__new();
	Clusters__add_with_agreements(cl3, Fed("big"), NULL);
	PrintForms(cl3);
	lexical_cluster *cl4 = Clusters__new();
	Clusters__add_with_agreements(cl4, Fed("grand old"), language_L);
	PrintForms(cl4);
}

static void ProbeDeclensions(void) {
	PRINT("== Declensions\n");
	FeedFile("nouns.txt");
	wording THE = Fed("the");
	for (int k = 0; k < no_file_words; k += 7) {
		wording W = Wordings__one_word(file_words[k]);
		for (int gen = 1; gen <= 3; gen++)
			for (int num = 0; num < 2; num++) {
				declension D = Declensions__of_noun(W, NULL, gen, num);
				declension AD = Declensions__of_article(THE, NULL, gen, num);
				PRINT("%W g%d n%d:", W, gen, num);
				for (int c = 0; c < Declensions__no_cases(NULL); c++) {
					PRINT(" %d", D.lcon_cased[c]);
					Lines(D.wording_cased[c]);
				}
				PRINT(" -- ");
				Declensions__writer(STDOUT, &D, &AD);
			}
	}
	declension D = Declensions__of_noun(Fed("wicker basket"), language_L, NEUTER_GENDER, PLURAL_NUMBER);
	PRINT("%W %s\n", Declensions__in_case(&D, NOMINATIVE_CASE), Lang(D.within_language));
}

static void PrintConjugation(verb_conjugation *vc) {
	TEMPORARY_TEXT(T)
	Conjugation__write(T, vc);
	Regexp__replace(T, U"%^", U"\n", REP_REPEATING);
	PRINT("%S", T);
	DISCARD_TEXT(T)
	PRINT("#%d aux %d inst %d lang %s\n", vc->allocation_id, vc->auxiliary_only,
		vc->instance_of_verb, Lang(vc->defined_in));
	for (int v = 0; v < NO_KNOWN_VOICES; v++)
		for (int t = 0; t < NO_KNOWN_TENSES; t++)
			for (int s = 0; s < NO_KNOWN_SENSES; s++)
				for (int p = 0; p < NO_KNOWN_PERSONS; p++)
					for (int n = 0; n < NO_KNOWN_NUMBERS; n++)
						if (vc->tabulations[v].modal_auxiliary_usage[t][s][p][n])
							PRINT("modal %d%d%d%d%d = %d\n", v, t, s, p, n,
								vc->tabulations[v].modal_auxiliary_usage[t][s][p][n]);
	if (WordAssemblages__nonempty(vc->tabulations[ACTIVE_VOICE].to_be_auxiliary))
		PRINT("active tba %A\n", &(vc->tabulations[ACTIVE_VOICE].to_be_auxiliary));
}

static void ProbeConjugations(void) {
	PRINT("== Conjugations\n");
	FeedLines("verbs.txt");
	int first = no_file_lines;
	wording lines[1000];
	for (int k = 0; k < no_file_lines; k++) lines[k] = file_lines[k];
	for (int k = 0; k < first; k++) {
		PRINT("Verb %W -->\n", lines[k]);
		verb_conjugation *vc = Conjugation__conjugate(WordAssemblages__from_wording(lines[k]), NULL);
		PrintConjugation(vc);
	}
	verb_conjugation *vc1 = Conjugation__conjugate(WordAssemblages__from_wording(Fed("carry")), NULL);
	verb_conjugation *prior = Conjugation__find_prior(vc1);
	word_assemblage inf = WordAssemblages__from_wording(Fed("carry"));
	verb_conjugation *found = Conjugation__find_by_infinitive(inf);
	PRINT("carry: #%d prior #%d found #%d eq %d\n", vc1->allocation_id,
		(prior)?(prior->allocation_id):-1, (found)?(found->allocation_id):-1,
		(prior)?Conjugation__eq(vc1, prior):-1);
	word_assemblage overrides[4];
	overrides[0] = WordAssemblages__lit_0();
	overrides[1] = WordAssemblages__lit_0();
	overrides[2] = WordAssemblages__from_wording(Fed("blending-ish"));
	overrides[3] = WordAssemblages__from_wording(Fed("blent"));
	verb_conjugation *bvc = Conjugation__conjugate_with_overrides(
		WordAssemblages__from_wording(Fed("blend")), overrides, 4, NULL);
	PrintConjugation(bvc);
	verb_conjugation *bvc2 = Conjugation__conjugate(WordAssemblages__from_wording(Fed("blend")), NULL);
	prior = Conjugation__find_prior(bvc2);
	PRINT("blend: prior %d eq %d\n", (prior)?(prior->allocation_id):-1, Conjugation__eq(bvc, bvc2));
	int count = 0;
	verb_conjugation *vc;
	LOOP_OVER(vc, verb_conjugation) {
		if (count++ > 0) PRINT(" ");
		PRINT("%A", &(vc->infinitive));
	}
	PRINT("\n");
	TEMPORARY_TEXT(T)
	Conjugation__test(T, Fed("dance"), NULL);
	Conjugation__test_participle(T, Fed("waltz"));
	PRINT("%S", T);
	DISCARD_TEXT(T)
	PRINT("count %d\n", NUMBER_CREATED(verb_conjugation));
}

static void ProbeFrench(void) {
	PRINT("== French\n");
	FeedLines("french-verbs.txt");
	wording lines[1000];
	int n = no_file_lines;
	for (int k = 0; k < n; k++) lines[k] = file_lines[k];
	for (int k = 0; k < n; k++) {
		PRINT("Verb %W -->\n", lines[k]);
		verb_conjugation *vc = Conjugation__conjugate(WordAssemblages__from_wording(lines[k]), language_L);
		PrintConjugation(vc);
	}
}

int main(int argc, char **argv) {
	Foundation__start(argc, argv);
	WordsModule__start();
	InflectionsModule__start();
	data_dir = T(argv[2]);
	LoadPreform__load(Filenames__from_text(T(argv[1])), NULL);
	LoadPreform__load(DataFile("probe.preform"), language_L);
	if (argc > 3) {
		static int language_M_storage;
		void *language_M = &language_M_storage;
		if (strcmp(argv[3], "conjugation") == 0)
			Conjugation__conjugate(WordAssemblages__from_wording(Fed("bar")), language_M);
		if (strcmp(argv[3], "declension") == 0)
			Declensions__of_noun(Fed("bar"), language_M, NEUTER_GENDER, SINGULAR_NUMBER);
		PRINT("not reached\n");
		return 0;
	}
	ProbeLcon();
	ProbeWordLists();
	ProbeDictionaryAndClusters();
	ProbeDeclensions();
	ProbeConjugations();
	ProbeFrench();
	WordsModule__end();
	InflectionsModule__end();
	Foundation__end();
	return 0;
}
