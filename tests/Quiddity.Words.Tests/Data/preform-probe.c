/* Probe of the words module, Chapter 4 (Preform), compiled against the oracle's inter
 * split, as words-probe.c is (inter includes the words module without the higher
 * modules which install callbacks into it). Its output is a transcript which
 * PreformProbeTests reproduces call by call.
 *
 * Regenerate on Linux by compiling this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN; inter's main renamed with objcopy),
 * linking with -Wl,--wrap=time so that the times in Preform traces are always 0, and
 * running, with standard error sent to standard output:
 *   preform-probe probe Data/preform > preform-oracle.txt
 *   preform-probe full upstream/src/inform7/Syntax.preform > preform-inform7-oracle.txt */
#include "inter.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

inchar32_t *Wd(const char *s) {
	text_stream *S = T(s);
	int L = Str__len(S);
	inchar32_t *p = (inchar32_t *) calloc((size_t) L + 1, sizeof(inchar32_t));
	for (int i=0; i<L; i++) p[i] = Str__get_at(S, i);
	return p;
}

nonterminal *NT(const char *name) {
	return Nonterminals__find(Vocabulary__entry_for_text(Wd(name)));
}

/* Replaces time() throughout the program, given -Wl,--wrap=time. */
time_t __wrap_time(time_t *t) { if (t) *t = 0; return 0; }

typedef struct probe_language { const char *name; } probe_language;
probe_language language_B = { "Bish" };

void probe_J(text_stream *OUT, char *format_string, void *vL) {
	probe_language *L = (probe_language *) vL;
	if (L == NULL) WRITE("(any)");
	else WRITE("%s", L->name);
}

/* ------------------------------------------------------------------------ */

nonterminal *p_command_NTM = NULL;
nonterminal *p_stopper_NTM = NULL;
nonterminal *p_greedy_NTM = NULL;
nonterminal *p_pair_NTM = NULL;

int p_command_C(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch (R[0]) {
		case 0: *X = 1000 + R[1]; WRITE_TO(STDOUT, "[seek <%W>]", FW[1]); break;
		case 1:
			if (Wordings__length(FW[1]) % 2 == 1) { WRITE_TO(STDOUT, "[maybe odd]"); return FALSE; }
			*X = 2000; break;
		case 2: *X = 3000; WRITE_TO(STDOUT, "[call <%W> by <%W>]", FW[1], FW[2]); break;
		case 3: *X = R[1]*10 + R[2]; *XP = RP[1]; break;
		default: *X = R[0]; break;
	}
	return TRUE;
}

int p_stopper_C(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch (R[0]) {
		case 0: WRITE_TO(STDOUT, "[halt]"); return FAIL_NONTERMINAL + 2;
		case 1: *X = 7; break;
		default: *X = R[0]; break;
	}
	return TRUE;
}

int p_greedy_R(wording W, int *X, void **XP) {
	int n = 0;
	LOOP_THROUGH_WORDING(i, W) {
		if (Word__compare_by_strcmp(i, U"yum")) n++;
		else break;
	}
	if (preform_backtrack) n = *((int *) preform_backtrack) - 1;
	WRITE_TO(STDOUT, "[greedy %d]", n);
	if (n <= 0) return FALSE;
	int *c = (int *) malloc(sizeof(int)); *c = n;
	*XP = c; *X = n;
	int last = Wordings__first_wn(W) + n - 1;
	if (n >= 2) return -last;
	return last;
}

int p_pair_R(wording W, int *X, void **XP) {
	int w1 = Wordings__first_wn(W);
	if (Lexer__word(w1) == Lexer__word(w1+1)) { *X = w1; return TRUE; }
	return FALSE;
}

void register_probe_nonterminals(void) {
	p_command_NTM = NT("<p-command>");
	p_command_NTM->compositor_fn = p_command_C;
	p_stopper_NTM = NT("<p-stopper>");
	p_stopper_NTM->compositor_fn = p_stopper_C;
	p_greedy_NTM = NT("<p-greedy>");
	p_greedy_NTM->opt.nt_extremes = LengthExtremes__new(1, INFINITE_WORD_COUNT);
	p_greedy_NTM->internal_definition = p_greedy_R;
	p_greedy_NTM->marked_internal = TRUE;
	p_greedy_NTM->voracious = TRUE;
	p_pair_NTM = NT("<p-pair>");
	p_pair_NTM->opt.nt_extremes = LengthExtremes__new(2, 2);
	p_pair_NTM->internal_definition = p_pair_R;
	p_pair_NTM->marked_internal = TRUE;
	p_pair_NTM->voracious = FALSE;
}

/* ------------------------------------------------------------------------ */

void dump_all(int detailed) {
	nonterminal *nt;
	LOOP_OVER(nt, nonterminal) {
		Instrumentation__log_nt(nt, detailed);
		LOG("\n");
	}
}

void dump_word(const char *s) {
	vocabulary_entry *ve = Vocabulary__entry_for_text(Wd(s));
	WRITE_TO(STDOUT, "word %V: flags=%08x val=%d nti=%08x\n", ve, ve->flags,
		ve->literal_number_value, Vocabulary__get_nti(ve));
}

void grammar(const char *dir) {
	WRITE_TO(STDOUT, "== grammar\n");
	Nonterminals__make_numbering(NT("<p-number>"));
	Nonterminals__flag_words_with(NT("<p-colour>"), 0x00010000);
	NTI__give_nt_reserved_incidence_bit(NT("<p-number>"), CARDINAL_RES_NT_BIT);
	TEMPORARY_TEXT(path)
	WRITE_TO(path, "%s/probe.preform", dir);
	int n = LoadPreform__load(Filenames__from_text(path), NULL);
	DISCARD_TEXT(path)
	WRITE_TO(STDOUT, "declarations: %d\n", n);
	dump_all(TRUE);
	const char *words[] = { "red", "green", "vert", "sky", "navy", "box", "one", "two", "three",
		"un", "the", "put", "in", "into", "yum", "<p-colour>", "...", "::=", "k", "l", 0 };
	for (int i=0; words[i]; i++) dump_word(words[i]);
}

/* ------------------------------------------------------------------------ */

void try_parse(nonterminal *nt, wording W) {
	int r = -1; void *rp = NULL;
	int q = Preform__parse_nt_against_word_range(nt, W, &r, &rp);
	WRITE_TO(STDOUT, "%V <%W>: q=%d r=%d rp=%s mrr=%d", nt->nonterminal_id, W, q, r,
		(rp)?"set":"-", most_recent_result);
	for (int i=1; i<MAX_RANGES_PER_PRODUCTION; i++) WRITE_TO(STDOUT, " rw%d=<%W>", i, GET_RW(nt, i));
	WRITE_TO(STDOUT, "\n");
}

const char *inputs[] = {
	"red", "vert", "sky blue", "navy", "Navy", "pale pink", "pale", "box", "the the box",
	"red box", "sky blue box", "box of red balls", "box of pale blue green balls",
	"put the box in the bag", "put box into bag", "put in bag", "take the ball", "take a ball",
	"drop now", "drop it now", "42 fish", "two fish", "say \"hello\"", "whisper \"hi [x]\"",
	"shout \"hi [x]\"", "whisper \"plain\"", "box is red", "the box is pale green",
	"( a ( b ) c )", "( a ) b )", "( a", "go to big house", "go to house",
	"red thing called fred", "pale x y thing called the big one", "a b wait c d", "wait",
	"count two", "count four", "not red here", "not box here", "not here",
	"shout Bob", "shout bob", "gobble yum yum yum", "gobble yum", "gobble nope",
	"feast yum yum yum done", "feast yum done", "munch yum yum yum x", "munch yum x", "pair x x end", "pair x y end",
	"list a , b", "list a b", "bal ( x ) y", "bal ( x", "empty \"\"", "empty \"x\"",
	"name <p-colour>", "name <nothing>", "third-labelled", "deep-labelled",
	"<p-colour> literal", "from a via b via c until d until e", "from a via b", "optional",
	"maybe optional", "x y optional", "ending", "anything at all ending", "zzz qqq",
	"seek a b halt", "seek a stop x", "seek a halt b c stop d", "maybe a", "maybe a b",
	"call x y by z", "box and ball", "red box and the ball",
	"put a b c d e f g h i j in k", "q r s t u v w x y z a b", 0 };

void parsing(void) {
	WRITE_TO(STDOUT, "== parsing\n");
	nonterminal *nts[] = { NT("<p-sentence>"), NT("<p-command>"), NT("<p-noun>"),
		NT("<p-colour>"), NT("<p-opt>"), NULL };
	for (int i=0; inputs[i]; i++) {
		wording W = Feeds__feed_C_string(Wd(inputs[i]));
		for (int j=0; nts[j]; j++) try_parse(nts[j], W);
	}
	wording W = Feeds__feed_C_string(Wd("x\n\nstart the game"));
	WRITE_TO(STDOUT, "fed %d words\n", Wordings__length(W));
	try_parse(NT("<p-sentence>"), Wordings__from(W, Wordings__first_wn(W) + 2));
	try_parse(NT("<p-sentence>"), Wordings__from(W, Wordings__first_wn(W) + 1));
	try_parse(NT("<p-opt>"), EMPTY_WORDING);
	try_parse(NT("<p-sentence>"), EMPTY_WORDING);
	try_parse(NT("<any-integer>"), Feeds__feed_C_string(Wd("17")));
	try_parse(NT("<any-integer>"), Feeds__feed_C_string(Wd("three")));
	/* <preform-nonterminal> leaves its integer result unset, so only its pointer is shown. */
	int r = -1; void *rp = NULL;
	int q = Preform__parse_nt_against_word_range(NT("<preform-nonterminal>"),
		Feeds__feed_C_string(Wd("<p-noun>")), &r, &rp);
	WRITE_TO(STDOUT, "<preform-nonterminal>: q=%d rp=%V\n", q, ((nonterminal *) rp)->nonterminal_id);
	most_recent_result = 0;
}

void tracing_section(void) {
	WRITE_TO(STDOUT, "== tracing\n");
	Instrumentation__watch(NT("<p-sentence>"), TRUE);
	Instrumentation__watch(NT("<p-command>"), TRUE);
	Instrumentation__watch(NT("<p-greedy>"), TRUE);
	const char *traced[] = { "put the box in the bag", "seek a b halt c stop d",
		"feast yum yum yum done", "munch yum yum yum x", "a b wait c d", "zzz", "go to house", "red thing called fred",
		"box and ball", "maybe a", 0 };
	for (int i=0; traced[i]; i++) {
		wording W = Feeds__feed_C_string(Wd(traced[i]));
		try_parse(NT("<p-sentence>"), W);
		try_parse(NT("<p-command>"), W);
	}
	Instrumentation__watch(NT("<p-sentence>"), FALSE);
	Instrumentation__watch(NT("<p-command>"), FALSE);
	Instrumentation__watch(NT("<p-greedy>"), FALSE);
}

/* ------------------------------------------------------------------------ */

void utilities(void) {
	WRITE_TO(STDOUT, "== utilities\n");
	nonterminal *col = NT("<p-colour>");
	for (int p=0; p<6; p++) {
		word_assemblage wa = PreformUtilities__wording(col, p);
		WRITE_TO(STDOUT, "wording %d: <%A>\n", p, &wa);
		wa = PreformUtilities__merge(col, p,
			WordAssemblages__lit_1(Vocabulary__entry_for_text(Wd("rose"))));
		WRITE_TO(STDOUT, "merge %d: <%A>\n", p, &wa);
		vocabulary_entry *ve = PreformUtilities__word(col, p);
		if (ve) WRITE_TO(STDOUT, "word %d: %V\n", p, ve);
		else WRITE_TO(STDOUT, "word %d: none\n", p);
	}
	const char *numbers[] = { "one", "two", "three", "four", 0 };
	for (int i=0; numbers[i]; i++)
		WRITE_TO(STDOUT, "corresponding %s: %V\n", numbers[i],
			PreformUtilities__find_corresponding_word(Vocabulary__entry_for_text(Wd(numbers[i])),
				NT("<p-number>"), NT("<p-number-fr>")));
	match_avinue *ave = PreformUtilities__define_trie(NT("<p-trie>"), TRIE_START, NULL);
	const char *words[] = { "pony", "cats", "ox", "box", "children", "childish", "sky", "fish", 0 };
	for (int i=0; words[i]; i++) {
		inchar32_t *result = Tries__search_avinue(ave, T(words[i]));
		if (result) WRITE_TO(STDOUT, "trie %s: %w\n", words[i], result);
		else WRITE_TO(STDOUT, "trie %s: none\n", words[i]);
	}
	WRITE_TO(STDOUT, "same avinue: %d\n",
		(PreformUtilities__define_trie(NT("<p-trie>"), TRIE_START, NULL) == ave));
	PreformUtilities__define_trie(NT("<p-trie-bad>"), TRIE_END, NULL);
}

/* ------------------------------------------------------------------------ */

void errors(void) {
	WRITE_TO(STDOUT, "== errors\n");
	const char *bad[] = {
		"<e1> ::=\n a\n\n<e1> internal\n",
		"<e2> internal\n\n<e2> ::= b\n",
		"garbage words here\n",
		"<e3> ::= {...} ?7 x\n",
		"<e4> ::= <p-noun> ?12 x\n",
		"<e5> ::= <a> <a> <a> <a> <a> <a> <a> <a> <a> <a> <a>\n",
		"<e6> ::= a b c d e f g h i j k l m n o p q r s t u v w x y z aa bb cc dd ee ff gg hh\n",
		"language French\n<e7> ::= bonjour\n",
		"<e8> ::= ... a ... b ... c ### d ### e\n",
		"<e9> ::= {} x | {a b} ?0 y | x {a} ?4 | /b/ y | \\^ z | ^ _ <p-noun> | /qq/ w\n",
		0 };
	for (int i=0; bad[i]; i++) {
		WRITE_TO(STDOUT, "-- grammar %d\n", i);
		int n = LoadPreform__parse_text(T(bad[i]));
		WRITE_TO(STDOUT, "declarations: %d\n", n);
	}
	Instrumentation__log_nt(NT("<e9>"), TRUE);
	nonterminal *e8 = NT("<e8>");
	PreformUtilities__error(WordAssemblages__lit_1(Vocabulary__entry_for_text(Wd("go"))),
		e8, e8->first_pl->first_pr, "a made-up problem");
	PreformUtilities__error(WordAssemblages__lit_0(), NULL, NULL, "another");
	NTI__every_word_in_match_must_have_my_NTI_bit(NT("<p-colour>"));
	NTI__first_word_in_match_must_have_my_NTI_bit(NT("<p-colour>"));
	NTI__one_word_in_match_must_have_my_NTI_bit(NT("<p-noun>"));
	NTI__every_word_in_match_must_have_my_NTI_bit_or_this_one(NT("<p-noun>"), 2);
	Instrumentation__log_nt(NT("<p-colour>"), FALSE);
	Instrumentation__log_nt(NT("<p-noun>"), FALSE);
	wording W = Feeds__feed_C_string(Wd("red green box"));
	WRITE_TO(STDOUT, "disjunction %08x conjunction %08x\n",
		NTI__get_range_disjunction(W), NTI__get_range_conjunction(W));
	WRITE_TO(STDOUT, "test %d %d\n", NTI__test_word(Wordings__first_wn(W), NT("<p-colour>")),
		NTI__test_word(Wordings__first_wn(W), NT("<p-number>")));
}

/* ------------------------------------------------------------------------ */

void languages(const char *dir) {
	WRITE_TO(STDOUT, "== languages\n");
	TEMPORARY_TEXT(path)
	WRITE_TO(path, "%s/probe-b.preform", dir);
	int n = LoadPreform__load(Filenames__from_text(path), &language_B);
	DISCARD_TEXT(path)
	WRITE_TO(STDOUT, "declarations: %d\n", n);
	const char *texts[] = { "rouge", "red", "bleu ciel", "pale x", "box", "bonjour monde", 0 };
	for (int i=0; texts[i]; i++) {
		wording W = Feeds__feed_C_string(Wd(texts[i]));
		try_parse(NT("<p-colour>"), W);
		try_parse(NT("<p-noun>"), W);
		try_parse(NT("<p-only-b>"), W);
	}
	primary_Preform_language = NULL;
	for (int i=0; texts[i]; i++) {
		wording W = Feeds__feed_C_string(Wd(texts[i]));
		try_parse(NT("<p-colour>"), W);
	}
	WRITE_TO(STDOUT, "== log\n");
	Instrumentation__log();
}

/* ------------------------------------------------------------------------ */

void full(const char *file) {
	WRITE_TO(STDOUT, "== full\n");
	int n = LoadPreform__load(Filenames__from_text(T(file)), NULL);
	WRITE_TO(STDOUT, "declarations: %d\n", n);
	dump_all(TRUE);
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	WordsModule__start();
	DL = STDOUT;
	Writers__register_writer('J', &probe_J);
	if (strcmp(argv[1], "full") == 0) {
		full(argv[2]);
	} else {
		register_probe_nonterminals();
		grammar(argv[2]);
		parsing();
		tracing_section();
		utilities();
		errors();
		languages(argv[2]);
	}
	DL = NULL;
	Foundation__end();
	return 0;
}
