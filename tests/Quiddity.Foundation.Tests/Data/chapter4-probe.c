/* Probe of foundation's tries and avinues, finite state machines, textual tables
 * and preprocessor, compiled against the oracle's inform7 split. Its output is a
 * transcript which Chapter4Tests reproduces call by call. Regenerate on Linux by
 * compiling this file with oracle/inform7/*.c (clang, with the flags in oracle/CMakeLists.txt,
 * plus -DSUPPRESS_MAIN) and running the result, with the path of Data/preprocessor
 * as its argument, > chapter4-oracle.txt. */
#include "inform7.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

/* ------------------------------------------------------------------------ */
/* Tries */

void search(match_avinue *A, const char *word) {
	inchar32_t *result = Tries__search_avinue(A, T(word));
	if (result) WRITE_TO(STDOUT, "search '%s' -> '%w'\n", word, result);
	else WRITE_TO(STDOUT, "search '%s' -> none\n", word);
}

void tries(void) {
	WRITE_TO(STDOUT, "== tries\n");
	match_avinue *plural = Tries__new_avinue(TRIE_END);
	Tries__add_to_avinue(plural, T("*ch"), U"0es");
	Tries__add_to_avinue(plural, T("*sh"), U"0es");
	Tries__add_to_avinue(plural, T("*ss"), U"0es");
	Tries__add_to_avinue(plural, T("*<aeiou>y"), U"0s");
	Tries__add_to_avinue(plural, T("*y"), U"1ies");
	Tries__add_to_avinue(plural, T("*<!aeiou>o"), U"0es");
	Tries__add_to_avinue(plural, T("ox"), U"0en");
	Tries__add_to_avinue(plural, T("*Fe"), U"2ves");
	Tries__add_to_avinue(plural, T("*ch"), U"duplicate");
	Tries__add_to_avinue(plural, T("*"), U"0s");
	Tries__add_to_avinue(plural, T("caf\xc3\xa9"), U"éx");
	const char *words[] = { "church", "box", "boy", "lady", "ox", "OX", "fox", "dish", "pass", "cat",
		"potato", "zoo", "knife", "", "big dog", "dog house", "y", "caf\xc3\xa9", "CAF\xc3\x89", 0 };
	for (int i=0; words[i]; i++) search(plural, words[i]);

	match_avinue *article = Tries__new_avinue(TRIE_START);
	Tries__add_to_avinue(article, T("hour*"), U"an");
	Tries__add_to_avinue(article, T("eu*"), U"a");
	Tries__add_to_avinue(article, T("un<!i>*"), U"an");
	Tries__add_to_avinue(article, T("uni*"), U"a");
	Tries__add_to_avinue(article, T("<aeiou>*"), U"an");
	Tries__add_to_avinue(article, T("x"), U"an");
	const char *words2[] = { "apple", "hour", "hours", "Unicorn", "unhappy", "euro", "banana", "x", "xylophone",
		"egg nog", "u", "", 0 };
	for (int i=0; words2[i]; i++) search(article, words2[i]);

	match_avinue *chain = Tries__duplicate_avinue(article);
	chain->next = Tries__new_avinue(TRIE_END);
	Tries__add_to_avinue(chain->next, T("*ing"), U"gerund");
	Tries__add_to_avinue(chain->next, T("*<0123456789>"), U"digit");
	Tries__add_to_avinue(chain->next, T("*<abc!>"), U"notabc");
	const char *words3[] = { "running", "apple", "track9", "sing", "pqr", "ab", "b", 0 };
	for (int i=0; words3[i]; i++) search(chain, words3[i]);

	Tries__log_avinue(STDOUT, plural);
	Tries__log_avinue(STDOUT, chain);
}

/* ------------------------------------------------------------------------ */
/* Finite state machines */

void fsm(void) {
	WRITE_TO(STDOUT, "== fsm\n");
	fsm_state *code = FSM__new_state(T("code"));
	finite_state_machine *m = FSM__new_machine(code);
	fsm_state *str = FSM__new_state(T("string"));
	FSM__add_transition_spelling_out(code, T("\""), str);
	FSM__add_transition_spelling_out(str, T("\""), code);
	fsm_state *esc = FSM__new_state_from(str);
	FSM__add_transition_spelling_out(str, T("\\"), esc);
	FSM__add_transition(esc, 0, str);
	fsm_state *com = FSM__new_state(T("comment"));
	FSM__add_transition_spelling_out_with_events(code, T("/*"), com, 20, 10);
	FSM__add_transition_spelling_out_with_events(com, T("*/"), code, NO_FSMEVENT, 11);
	fsm_state *lc = FSM__new_state(T("linecomment"));
	FSM__add_transition_spelling_out_with_events_and_parameter(code, T("//"), lc, NO_FSMEVENT, 12,
		STORE_POINTER_text_stream(T("param")));
	FSM__add_transition_with_event(lc, '\n', code, 13);
	FSM__add_entry_transition_with_event(lc, 0, lc, 15);
	fsm_state *ws = FSM__new_state(NULL);
	FSM__add_entry_transition(code, '\n', ws);
	FSM__add_transition(ws, ' ', ws);
	FSM__add_transition(ws, '\t', ws);
	FSM__add_transition_with_event(ws, 0, code, AGAIN_FSMEVENT);
	FSM__add_general_transition(code, '#', code, 14, TRUE, NULL_GENERAL_POINTER, 1);
	FSM__add_transition(code, '#', code);
	FSM__add_transition_with_event(code, '#', code, 16);
	fsm_state *loose = FSM__new_state(T("<<>>"));
	FSM__add_transition_spelling_out_with_events(code, T("<<<"), loose, 21, 17);
	FSM__add_transition(loose, 0, code);

	FSM__write_fsm(STDOUT, m);

	const char *text = "#x = \"a\\\"b\" /* c */ y // d\n  z#\n#q/x<<y<<<z\n";
	for (int pass = 0; pass < 2; pass++) {
		FSM__reset_machine(m);
		for (int i=0; text[i]; i++) {
			int len = -1;
			int event = (pass == 0)?FSM__cycle_machine(m, (inchar32_t) text[i], &len):
				FSM__cycle_machine(m, (inchar32_t) text[i], NULL);
			WRITE_TO(STDOUT, "%d: %d %d %d ", (int) text[i], event, len, m->cycles_at_current_state);
			FSM__write_state(STDOUT, m->current_state);
			WRITE_TO(STDOUT, " ");
			FSM__write_state(STDOUT, FSM__last_nonintermediate_state(m));
			if (event == 12) {
				general_pointer gp = FSM__get_last_parameter(m);
				WRITE_TO(STDOUT, " %S", RETRIEVE_POINTER_text_stream(gp));
			}
			WRITE_TO(STDOUT, "\n");
		}
	}
}

/* ------------------------------------------------------------------------ */
/* Textual tables */

void row(textual_table *TT, const char *a, const char *b, const char *c, const char *d) {
	if (a) WRITE_TO(TextualTables__next_cell(TT), "%s", a);
	if (b) WRITE_TO(TextualTables__next_cell(TT), "%s", b);
	if (c) WRITE_TO(TextualTables__next_cell(TT), "%s", c);
	if (d) WRITE_TO(TextualTables__next_cell(TT), "%s", d);
}

void tables(void) {
	WRITE_TO(STDOUT, "== tables\n");
	textual_table *TT = TextualTables__new_table();
	row(TT, "name", "kind", "size", 0);
	TextualTables__begin_row(TT); row(TT, "beta", "Dir", "10", 0);
	TextualTables__begin_row(TT); row(TT, "Alpha", "file", "2", 0);
	TextualTables__begin_row(TT); row(TT, "gamma", "file", 0, 0);
	TextualTables__begin_row(TT); row(TT, "delta", "", "3", "extra");
	TextualTables__begin_row(TT); row(TT, "alpha", "dir", "1", 0);
	TextualTables__begin_footer_row(TT); row(TT, "total", "--", "16", 0);
	for (int on = -1; on < 6; on++) {
		WRITE_TO(STDOUT, "-- sorted on %d\n", on);
		TextualTables__tabulate_sorted(STDOUT, TT, on);
	}
	textual_table *T2 = TextualTables__new_table();
	row(T2, "a", "bb", 0, 0);
	TextualTables__begin_row(T2); row(T2, "ccc", "d", 0, 0);
	TextualTables__begin_row(T2); row(T2, "BB", "e", 0, 0);
	TextualTables__begin_row(T2); row(T2, "bb", "f", 0, 0);
	TextualTables__tabulate(STDOUT, T2);
	TextualTables__tabulate_sorted(STDOUT, T2, 0);
	textual_table *T3 = TextualTables__new_table();
	TextualTables__tabulate(STDOUT, T3);
	row(T3, "only", 0, 0, 0);
	TextualTables__begin_footer_row(T3); row(T3, "foot", 0, 0, 0);
	TextualTables__begin_row(T3); row(T3, "after footer", 0, 0, 0);
	TextualTables__tabulate(STDOUT, T3);
	TextualTables__tabulate_sorted(STDOUT, T3, 0);
}

/* ------------------------------------------------------------------------ */
/* Preprocessor */

void greet_expander(preprocessor_macro *mm, preprocessor_state *PPS, text_stream **pv,
	preprocessor_loop *loop, text_file_position *tfp) {
	WRITE_TO(PPS->dest, "Hello, %S!", pv[0]);
}

void preprocess(const char *dir, const char *leaf, inchar32_t comment) {
	WRITE_TO(STDOUT, "== preprocess %s\n", leaf);
	linked_list *L = NEW_LINKED_LIST(preprocessor_macro);
	Preprocessor__new_macro(L, T("greet"), T("who: WHO"), greet_expander, NULL);
	preprocessor_macro *mm = Preprocessor__new_macro(L, T("spaced"), T("?who: WHO"), greet_expander, NULL);
	Preprocessor__do_not_suppress_whitespace(mm);
	filename *F = Filenames__in(Pathnames__from_text(T(dir)), T(leaf));
	linked_list *errors = Preprocessor__preprocess(F, NULL, T("[header]\n"), L,
		NULL_GENERAL_POINTER, comment, UTF8_ENC);
	preprocessor_error *err;
	LOOP_OVER_LINKED_LIST(err, preprocessor_error, errors)
		WRITE_TO(STDOUT, "error: line %d: %S\n", err->at.line_count, err->message);
}

int main(int argc, char **argv) {
	Foundation__start(0, NULL);
	tries();
	fsm();
	tables();
	preprocess(argv[1], "basics.txt", '#');
	preprocess(argv[1], "define.txt", '#');
	preprocess(argv[1], "loops.txt", '#');
	preprocess(argv[1], "errors.txt", '#');
	preprocess(argv[1], "hash.txt", '/');
	Foundation__end();
	return 0;
}
