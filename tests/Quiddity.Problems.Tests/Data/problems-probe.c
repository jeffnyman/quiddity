/* Probe of the problems module, compiled together with the tangled C of upstream's
 * problems-test tool, which includes the problems module with no parent callbacks,
 * exactly as the port runs without hooks. Its output is a transcript which
 * ProblemsProbeTests reproduces call by call. Standard output is unbuffered and the
 * debugging log is standard output, so that everything appears in the order written.
 *
 * Regenerate on Linux, from the reference build's services/problems-test/Tangled:
 *   clang -std=c11 -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX -w \
 *     -I. -o /tmp/problems-probe <this file> -lm -pthread
 *   for m in api fatal fatalfile internal internal2 nodal nodalnull onnodetype \
 *       ssubtree limit memory require requirefound; do
 *     /tmp/problems-probe $m Syntax.preform <Data directory> > problems-$m.txt 2>&1
 *     echo "exit=$?" >> problems-$m.txt
 *   done
 * (the file includes problems-test.c with its main renamed). Sigils are given with
 * made-up source positions, so that the transcript does not depend on this file's
 * line numbers. */
#define main problems_test_main
#include "problems-test.c"
#undef main

#define SIG(s, n) #s, "probe.w", n

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

parse_node *sentences[20];
int no_sentences = 0;

void collect(parse_node *p) {
	if ((Node__get_type(p) == SENTENCE_NT) && (no_sentences < 20)) sentences[no_sentences++] = p;
}

void B_writer(text_stream *OUT, char *format_string, int wn) {
	WRITE("BUILD(%d)", wn);
}

void counts(const char *where) {
	WRITE_TO(STDOUT, "[%s: problems=%d warnings=%d occurred=%d internal=%d latest=%S]\n", where,
		problem_count, warning_count, Problems__warnings_occurred(),
		StandardProblems__internal_errors_have_occurred(), Problems__latest_sigil());
}

/* ------------------------------------------------------------------------ */

int visit_count = 0;
void issue_at(parse_node *p) {
	if (Node__get_type(p) != SENTENCE_NT) return;
	visit_count++;
	wording W = Node__get_text(p);
	switch (visit_count) {
		case 1:
			StandardProblems__sentence_problem(syntax_tree, SIG(PM_First, 10),
				"you cannot do that", "because it is wrong.");
			break;
		case 2:
			StandardProblems__sentence_problem(syntax_tree, SIG(PM_Second, 20),
				"you cannot do that", "because it is wrong.");
			break;
		case 3: {
			Problems__quote_wording(1, W);
			Problems__quote_text(2, "<b>bold</b> text");
			Problems__quote_stream(3, T("a <tag> & \"quote\""));
			int n = 42;
			Problems__quote_number(4, &n);
			Problems__quote_nonterminal(5, scan_individual_phrase_NTM);
			Problems__quote_nonterminal(6, NULL);
			Problems__quote_wide_text(7, U"wide \x2603 text");
			word_assemblage wa = WordAssemblages__from_wording(W);
			Problems__quote_wa(8, &wa);
			Problems__quote_wording_tinted_red(9, W);
			StandardProblems__handmade_problem(syntax_tree, SIG(PM_Handmade, 30));
			Problems__issue_problem_segment(
				"In %1, %2 and %3; %4 %5 %6 %7 %8 %9 %0 100%% %Pnew para <i>it</i> "
				"<span class=\"x\">sp</span> <font>f</font> <img src=\"y\"> <a href=\"z\">l</a> "
				"<B>B</B> <I>I</I> <em>em</em> end   ");
			Problems__issue_problem_segment("%Lfirst only %Ssubsequent only %Aany%");
			Problems__issue_problem_end();
			Problems__quote_wording(1, W);
			StandardProblems__handmade_problem(syntax_tree, SIG(PM_Handmade, 31));
			Problems__issue_problem_segment("%Lfirst only %Ssubsequent only %Aany, %1.");
			Problems__issue_problem_end();
			break;
		}
		case 4:
			StandardProblems__sentence_in_detail_problem(syntax_tree, SIG(PM_Detail, 40),
				Wordings__first_word(W), "the detail is wrong", "and must be put right.");
			break;
		case 5:
			StandardProblems__sentence_problem_with_note(syntax_tree, SIG(PM_Note, 50),
				"this sentence is far too long to be read by anybody with a limited amount of patience",
				"and it goes on, and on, and on: wrapping is needed here, at a width of eighty characters, "
				"and with an indentation of one level on the lines which follow the first one.",
				"A note after a paragraph break, which is also long enough that it has to be wrapped onto a further line.");
			break;
		case 6:
			ProblemSigils__echo_sigils(TRUE);
			Problems__quote_stream_tinted_green(1, T("green <text>"));
			Problems__quote_wording_tinted_green(2, W);
			Problems__quote_stream_tinted_red(3, T("red"));
			StandardProblems__handmade_warning(syntax_tree, SIG(WM_Warning, 60));
			Problems__issue_warning_segment("Be warned: %1, %2, %3.");
			Problems__issue_warning_end();
			StandardProblems__handmade_problem(syntax_tree, SIG(PM_Echoed, 61));
			Problems__issue_problem_segment("Echoed.");
			Problems__issue_problem_end();
			ProblemSigils__echo_sigils(FALSE);
			break;
		case 7:
			StandardProblems__handmade_problem(syntax_tree, SIG(PM_Continued, 70));
			Problems__issue_problem_segment("A problem in several paragraphs.");
			Problems__issue_problem_end();
			Problems__issue_problem_begin(syntax_tree, "*");
			Problems__issue_problem_segment("A continuation, %Lwith long form, %Sshort form.");
			Problems__issue_problem_end();
			Problems__issue_problem_begin(syntax_tree, "**");
			Problems__issue_problem_segment("Another, with no arrow.");
			Problems__issue_problem_end();
			Problems__issue_problem_begin(syntax_tree, "***");
			Problems__issue_problem_segment("A third.");
			Problems__issue_problem_end();
			Problems__issue_problem_begin(syntax_tree, "****");
			Problems__issue_problem_segment("A fourth.");
			Problems__issue_problem_end();
			break;
		case 8:
			StandardProblems__lexical_problem(syntax_tree, SIG(PM_Lexical, 80),
				"a lexical problem", NULL, NULL);
			StandardProblems__lexical_problem(syntax_tree, SIG(PM_Lexical, 81),
				"a lexical problem", U"zzz", "with an explanation of its own");
			StandardProblems__lexical_problem_S(syntax_tree, SIG(PM_LexicalS, 82),
				"another", T("yyy"), NULL);
			StandardProblems__definition_problem(syntax_tree, SIG(PM_Definition, 83),
				sentences[0], "the definition fails", "and that is that.");
			StandardProblems__adjective_problem(syntax_tree, SIG(PM_Adjective, 84),
				Wordings__first_word(W), Wordings__last_word(W), "the adjective fails", "for reasons.");
			StandardProblems__negative_sentence_problem(syntax_tree, SIG(PM_Negative, 85));
			StandardProblems__negative_sentence_problem(syntax_tree, SIG(PM_Negative, 86));
			StandardProblems__unlocated_problem(syntax_tree, SIG(PM_Unlocated, 87),
				"An unlocated problem, which quotes %%1 as %1.");
			StandardProblems__unlocated_problem_on_file(syntax_tree, SIG(PM_OnFile, 88),
				"A problem with the file %1.", Filenames__from_text(T("some/folder/file.txt")));
			break;
	}
}

/* ------------------------------------------------------------------------ */

void api(char *data) {
	Streams__open_to_memory(problems_file, 20480);
	StandardProblems__start_problems_report(Filenames__from_text(T("Problems.html")));
	counts("start");

	SyntaxTree__traverse(syntax_tree, collect);
	WRITE_TO(STDOUT, "%d sentences\n", no_sentences);
	SyntaxTree__traverse(syntax_tree, issue_at);
	counts("after traverse");

	WRITE_TO(STDOUT, "== located\n");
	for (int i=0; i<no_sentences; i++) {
		current_sentence = sentences[i];
		Problems__quote_source(1, current_sentence);
		StandardProblems__handmade_problem(syntax_tree, SIG(PM_Located, 90));
		Problems__issue_problem_segment("Located at %1.");
		Problems__issue_problem_end();
		if (i == 4) {
			StandardProblems__handmade_warning(syntax_tree, SIG(WM_Located, 91));
			Problems__issue_warning_segment("A warning here too.");
			Problems__issue_warning_end();
		}
	}
	current_sentence = NULL;

	WRITE_TO(STDOUT, "== unlocated\n");
	StandardProblems__handmade_problem(NULL, SIG(PM_NoTree, 100));
	Problems__issue_problem_segment("No tree, so no location.");
	Problems__issue_problem_end();

	WRITE_TO(STDOUT, "== redirected stream\n");
	text_stream *R = Str__new();
	ProblemBuffer__redirect_problem_stream(R);
	StandardProblems__handmade_problem(syntax_tree, SIG(PM_Redirected, 110));
	Problems__issue_problem_segment("This goes only to the redirected stream.");
	Problems__issue_problem_end();
	ProblemBuffer__redirect_problem_stream(NULL);
	WRITE_TO(STDOUT, "redirected: <%S>\n", R);

	WRITE_TO(STDOUT, "== redirected sentence\n");
	ProblemBuffer__redirect_problem_sentence(sentences[0], sentences[1], sentences[2]);
	Problems__quote_source(1, sentences[0]);
	Problems__quote_source(2, sentences[1]);
	Problems__quote_source_eliding_begin(3, NULL);
	Problems__quote_source(4, NULL);
	StandardProblems__handmade_problem(syntax_tree, SIG(PM_Asserts, 120));
	Problems__issue_problem_segment("Quoting %1, then %2, then %3 and %4.");
	Problems__issue_problem_end();
	ProblemBuffer__redirect_problem_sentence(NULL, NULL, NULL);

	WRITE_TO(STDOUT, "== files\n");
	Problems__problem_quote_file(1, T(data), 7);
	Problems__problem_quote_file(2, T("elsewhere/x.txt"), 12);
	StandardProblems__handmade_problem(syntax_tree, SIG(PM_Files, 130));
	Problems__issue_problem_segment("See %1 and %2.");
	Problems__issue_problem_end();
	HTML__set_link_abbreviation_path(NULL);
	Problems__problem_quote_file(1, T("elsewhere/x.txt"), 12);
	Problems__quote_wording_as_source(2, Feeds__feed_text(T("Fed text here")));
	StandardProblems__handmade_problem(syntax_tree, SIG(PM_Files, 131));
	Problems__issue_problem_segment("Now without abbreviation: %1, and %2.");
	Problems__issue_problem_end();
	HTML__set_link_abbreviation_path(Pathnames__from_text(T(data)));

	WRITE_TO(STDOUT, "== truncation\n");
	text_stream *L = Str__new();
	for (int i=0; i<120; i++) WRITE_TO(L, "w%d ", i);
	WRITE_TO(L, "\"");
	for (int i=0; i<60; i++) WRITE_TO(L, "abcdefgh");
	WRITE_TO(L, "\"");
	wording LW = Feeds__feed_text(L);
	Problems__quote_wording(1, LW);
	Problems__quote_wording(2, Wordings__last_word(LW));
	StandardProblems__handmade_problem(syntax_tree, SIG(PM_Long, 140));
	Problems__issue_problem_segment("Long: %1. Long word: %2.");
	Problems__issue_problem_end();
	text_stream *E = Str__new();
	Problems__expand_text_within_reason(E, LW);
	WRITE_TO(STDOUT, "within reason: %d characters\n", Str__len(E));

	WRITE_TO(STDOUT, "== from stream\n");
	StandardProblems__handmade_problem(syntax_tree, SIG(PM_Stream, 150));
	Problems__issue_problem_segment_from_stream(T("Text with %1 and <b>tags</b>, unexpanded."));
	Problems__issue_problem_end();

	WRITE_TO(STDOUT, "== annotations\n");
	for (int i=0; i<no_sentences; i++) LOG("$P\n", sentences[i]);

	counts("end");
	ProblemBuffer__write_reports(FALSE);
	ProblemBuffer__write_reports(FALSE);

	WRITE_TO(STDOUT, "== banner\n");
	Writers__register_writer_I('B', &B_writer);
	StandardProblems__issue_problems_banner(STDOUT, "Succeeded");
	StandardProblems__issue_problems_banner(STDOUT, "Failed");

	WRITE_TO(STDOUT, "== problems file\n%S== end\n", problems_file);
}

void failure(const char *mode) {
	if (strcmp(mode, "fatal") == 0) Problems__fatal("A fatal problem.");
	if (strcmp(mode, "fatalfile") == 0)
		Problems__fatal_on_file("A fatal problem with a file.", Filenames__from_text(T("bad/file.txt")));
	if (strcmp(mode, "internal") == 0)
		StandardProblems__internal_error_fn(syntax_tree, "something broke", "probe.w", 200);
	if (strcmp(mode, "internal2") == 0) {
		current_sentence = sentences[4];
		StandardProblems__internal_error_fn(syntax_tree, "something broke", "probe.w", 201);
	}
	if (strcmp(mode, "nodal") == 0) {
		current_sentence = sentences[1];
		StandardProblems__nodal_check(syntax_tree, sentences[1], HEADING_NT, "probe.w", 202);
	}
	if (strcmp(mode, "nodalnull") == 0)
		StandardProblems__nodal_check(syntax_tree, NULL, HEADING_NT, "probe.w", 203);
	if (strcmp(mode, "onnodetype") == 0)
		StandardProblems__internal_error_on_node_type_fn(syntax_tree, sentences[2], "probe.w", 204);
	if (strcmp(mode, "ssubtree") == 0) {
		StandardProblems__s_subtree_error_set_position(syntax_tree, sentences[3]);
		StandardProblems__s_subtree_error(syntax_tree, "bad subtree");
	}
	if (strcmp(mode, "limit") == 0)
		StandardProblems__limit_problem(syntax_tree, SIG(PM_Limit, 210), "widgets", 17);
	if (strcmp(mode, "memory") == 0)
		StandardProblems__memory_allocation_problem(syntax_tree, SIG(PM_Memory, 211), "widgets");
	if (strcmp(mode, "require") == 0) {
		ProblemSigils__require(T("PM_Missing"));
		StandardProblems__limit_problem(syntax_tree, SIG(PM_Limit, 212), "gadgets", 3);
	}
	if (strcmp(mode, "requirefound") == 0) {
		ProblemSigils__require(T("PM_Limit"));
		StandardProblems__limit_problem(syntax_tree, SIG(PM_Limit, 213), "gadgets", 3);
	}
	WRITE_TO(STDOUT, "not exited\n");
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	WordsModule__start();
	SyntaxModule__start();
	ProblemsModule__start();
	LoadPreform__load(Filenames__from_text(T(argv[2])), NULL);
	DL = STDOUT;
	Streams__enable_debugging(DL);

	text_stream *data = T(argv[3]);
	HTML__set_link_abbreviation_path(Pathnames__from_text(data));
	filename *F = Filenames__in(Pathnames__from_text(data), T("probe-source.txt"));
	feed_t FD = Feeds__begin();
	TextFromFiles__feed_into_lexer(F, NULL_GENERAL_POINTER);
	wording W = Feeds__end(FD);
	syntax_tree = SyntaxTree__new();
	WRITE_TO(STDOUT, "Read %d words\n", Wordings__length(W));
	Sentences__break(syntax_tree, W);
	if (strcmp(argv[1], "api") == 0) api(argv[3]);
	else {
		SyntaxTree__traverse(syntax_tree, collect);
		failure(argv[1]);
	}
	return 0;
}
