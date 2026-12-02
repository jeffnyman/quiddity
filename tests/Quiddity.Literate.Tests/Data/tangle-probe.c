/* Probe of the literate module's tangler and painter (Chapters 3 and 4), compiled against
 * the oracle's inter split, which includes the literate module. Its output is a transcript
 * which TangleProbeTests reproduces call by call.
 *
 * Regenerate on Linux: compile this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN, renaming inter's main with objcopy),
 * then, in a directory holding a copy of upstream/Internal as "Internal", of Data/webs as
 * "webs" and of Data/tangle as "tangle", run it with 2>&1 > tangle-oracle.txt.
 *
 * The extensions and kits of the distribution are tangled as the Inform tools tangle them
 * (supervisor for the extensions, the pipeline's kit-loading stage for the kits); their
 * output is summarised as a line count, an FNV-1a hash of the code points, and its first
 * and last lines. Crafted webs are tangled in full. Tangling C or InC needs code analysis,
 * which the tools never perform, so the C web here turns off the conventions which would
 * need it, and InC is exercised by calling its functions directly. */
#include "inter.h"

text_stream *Tx(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

unsigned int fnv_text(text_stream *T) {
	unsigned int h = 2166136261u;
	for (int i=0; i<Str__len(T); i++) {
		h ^= (unsigned int) Str__get_at(T, i);
		h *= 16777619u;
	}
	return h;
}

int count_lines(text_stream *T) {
	int n = 0;
	for (int i=0; i<Str__len(T); i++) if (Str__get_at(T, i) == '\n') n++;
	return n;
}

void summarise(text_stream *T) {
	int n = count_lines(T);
	PRINT("length=%d lines=%d hash=%08x\n", Str__len(T), n, fnv_text(T));
	int line = 0, start = 0;
	for (int i=0; i<Str__len(T); i++) {
		if (Str__get_at(T, i) == '\n') {
			if ((line < 30) || (line >= n - 10)) {
				PRINT("%04d|", line);
				for (int j=start; j<i; j++) PUT_TO(STDOUT, Str__get_at(T, j));
				PRINT("\n");
			}
			line++; start = i+1;
		}
	}
	if (start < Str__len(T)) {
		PRINT("tail|");
		for (int j=start; j<Str__len(T); j++) PUT_TO(STDOUT, Str__get_at(T, j));
		PRINT("\n");
	}
}

void show(text_stream *T) {
	PRINT("length=%d lines=%d hash=%08x\n", Str__len(T), count_lines(T), fnv_text(T));
	PRINT("%S", T);
	PRINT("<<end>>\n");
}

/* ------------------------------------------------------------------------ */
/* Docket callbacks, standing in for the pipeline's */

void cb_command(text_stream *OUT, text_stream *command, text_stream *argument, tangle_docket *D) {
	WRITE("<<command '%S' '%S'>>", command, argument);
}

void cb_bplus(text_stream *material, tangle_docket *D) {
	PRINT("bplus '%S'\n", material);
}

void cb_marker(text_stream *OUT, tangle_docket *D) {
	WRITE("<<at %d", D->at.line_count);
	if (D->at.text_file_filename) WRITE(" %/f", D->at.text_file_filename);
	WRITE(">>");
}

void cb_error(text_file_position *tfp, char *format, text_stream *message) {
	PRINT("tangle callback at line %d: ", tfp->line_count);
	PRINT(format, message);
	PRINT("\n");
}

tangle_docket probe_docket(void) {
	return Tangler__new_docket(&cb_command, &cb_bplus, &cb_marker, &cb_error, NULL);
}

/* ------------------------------------------------------------------------ */
/* Tangling as the Inform tools do */

void tangle_extension(char *path) {
	PRINT("== extension %s\n", path);
	filename *F = Filenames__from_text(Tx(path));
	wcl_declaration *D = WCL__read_web_or_halt(NULL, F, NULL);
	ls_web *W = WebStructure__from_declaration(D);
	WebStructure__set_language(W, Languages__find(W, Tx("Inform 7")));
	WebStructure__read_web_source(W, FALSE, FALSE);
	text_stream *T = Str__new();
	if (Str__len(Bibliographic__get_datum(W, Tx("Version"))) > 0)
		WRITE_TO(T, "%S of %S by %S begins here.\n\n",
			Bibliographic__get_datum(W, Tx("Version")),
			Bibliographic__get_datum(W, Tx("Title")),
			Bibliographic__get_datum(W, Tx("Author")));
	else
		WRITE_TO(T, "%S by %S begins here.\n\n",
			Bibliographic__get_datum(W, Tx("Title")),
			Bibliographic__get_datum(W, Tx("Author")));
	if (Str__len(Bibliographic__get_datum(W, Tx("Purpose"))) > 0)
		WRITE_TO(T, "\"%S\"\n\n", Bibliographic__get_datum(W, Tx("Purpose")));
	Tangler__tangle_web(T, W, NULL, TangleTargets__primary_target(W));
	WRITE_TO(T, "\n%S ends here.\n\n", Bibliographic__get_datum(W, Tx("Title")));
	summarise(T);
}

void tangle_kit(char *path, int in_full) {
	PRINT("== kit %s\n", path);
	tangle_docket docket = probe_docket();
	text_stream *T = Str__new();
	Tangler__tangle_web_directory_with_docket(T, &docket, Pathnames__from_text(Tx(path)),
		Languages__find_without_context(Tx("Inform 6")));
	if (in_full) show(T); else summarise(T);
}

ls_web *load_web(char *path, char *language) {
	text_stream *T = Tx(path);
	filename *F = Filenames__from_text(T);
	pathname *P = NULL;
	if (TextFiles__exists(F) == FALSE) { P = Pathnames__from_text(T); F = NULL; }
	wcl_declaration *D = WCL__read_web(P, F);
	if (D == NULL) { PRINT("(unreadable)\n"); return NULL; }
	ls_web *W = WebStructure__from_declaration(D);
	if (language) WebStructure__set_language(W, Languages__find(W, Tx(language)));
	WebStructure__read_web_source(W, FALSE, FALSE);
	return W;
}

void tangle_plain(char *path) {
	PRINT("== web %s\n", path);
	ls_web *W = load_web(path, NULL);
	if (W == NULL) return;
	text_stream *T = Str__new();
	Tangler__tangle_web(T, W, NULL, TangleTargets__primary_target(W));
	show(T);
}

void tangle_with_docket(char *path, char *language) {
	PRINT("== web with docket %s\n", path);
	tangle_docket docket = probe_docket();
	text_stream *T = Str__new();
	Tangler__tangle_web_directory_with_docket(T, &docket, Pathnames__from_text(Tx(path)),
		Languages__find_without_context(Tx(language)));
	show(T);
}

void tangle_fragment(char *code, int line, char *language) {
	PRINT("== fragment at %d in %s\n", line, language);
	tangle_docket docket = probe_docket();
	text_stream *T = Str__new();
	Tangler__tangle_code_with_docket(T, &docket, Tx(code), TextFiles__at(NULL, line),
		Languages__find_without_context(Tx(language)));
	show(T);
}

void tangle_fragment_plain(char *code, int line, char *language) {
	PRINT("== plain fragment at %d in %s\n", line, language);
	tangle_docket docket = Tangler__new_docket(NULL, NULL, NULL, &cb_error, NULL);
	text_stream *T = Str__new();
	Tangler__tangle_code_with_docket(T, &docket, Tx(code), TextFiles__at(NULL, line),
		Languages__find_without_context(Tx(language)));
	show(T);
}

/* ------------------------------------------------------------------------ */
/* Enumerations, defined directly against a real line of a web */

void enumerations(ls_web *W) {
	PRINT("== enumerations\n");
	ls_chapter *C = FIRST_IN_LINKED_LIST(ls_chapter, W->chapters);
	ls_section *S = FIRST_IN_LINKED_LIST(ls_section, C->sections);
	ls_line *L = S->literate_source->first_par->first_chunk->first_line;
	const char *defs[][2] = {
		{ "HARRY_ST", "0" }, { "NEVILLE_ST", "" }, { "ANGELINA_ST", "" },
		{ "RED_COL", "-5" }, { "GREEN_COL", "" },
		{ "FIRST_K", "BASE_VALUE" }, { "SECOND_K", "" },
		{ "LONG_NUM", "12345678" }, { "NEXT_NUM", "" },
		{ "UNKNOWN_FAM", "" }, { "HARRY_ST", "3" }, { "NOUNDERSCORE", "1" }, { "BOGUS2", "" },
		{ NULL, NULL } };
	for (int i=0; defs[i][0]; i++) {
		text_stream *T = Str__new();
		Enumerations__define(T, Tx(defs[i][0]), Tx(defs[i][1]), L, S);
		PRINT("%s from <%s> -> <%S>\n", defs[i][0], defs[i][1], T);
	}
	enumeration_set *es;
	LOOP_OVER(es, enumeration_set)
		PRINT("set %S stub=<%S> first=%d next=%d\n", es->postfix, es->stub, es->first_value,
			es->next_free_value);
}

/* ------------------------------------------------------------------------ */
/* InC, called directly */

void inc_direct(void) {
	PRINT("== InC\n");
	const char *lines[] = {
		"Foo::bar(x) + Text::Parsing::get_next(y)",
		"x = <k-kind>(W); <<r>> + <<rp>> + <<unknown>>",
		"==> { R[1], - }",
		"==> { pass 2 }",
		"==> { fail }",
		"==> { fail production }",
		"==> { advance 3 }",
		"==> { lookahead }",
		"==> { - , RP[1], <<rp>> = 3 }",
		"==> { only }",
		"==> { a(b, c), d }",
		"==> { a, b, <<nope>> = 1 }",
		"==> { (unbalanced, x }",
		"printf(\"A::b\"); a::B 1::x",
		NULL };
	for (int i=0; lines[i]; i++) {
		text_stream *T = Str__new();
		InCSupport__tangle_line_inner(T, NULL, NULL, Tx(lines[i]));
		PRINT("<%s> -> <%S>\n", lines[i], T);
	}
	const char *literals[] = {
		"text_stream *T = I\"quartz\";",
		"x(I\"a\", I\"b\"); \"I\\\"no\\\"\" I\"open",
		"c = '\"'; I\"after\"",
		NULL };
	for (int i=0; literals[i]; i++) {
		text_stream *T = Tx(literals[i]);
		InCSupport__detect_I_literals(T);
		PRINT("<%s> -> <%S>\n", literals[i], T);
	}
	text_stream *T = Str__new();
	InCSupport__expand_formula(T, NULL, NULL, Tx("WR[1] + x"), NULL);
	PRINT("formula -> <%S>\n", T);
}

/* ------------------------------------------------------------------------ */
/* The painter */

const char *samples[] = {
	"int x = 0x1F + 0b101 - -3.5e-2; // comment",
	"printf(\"str \\\"q\\\" %d\", 'c'); /* multi",
	"still */ return Foo::bar(x->y, z.w);",
	"[ Main; print \"hi\"; ! I6 comment",
	"Say \"Hello [name].\" (A) -- I7 [comment]",
	"<k-kind> ::= {- foo:bar} (+ x +)",
	"def f(a): return a  # py",
	"$$101 $FF -12 3.14 1e5 0777 007 9x",
	"\tif (a) { b; } else { c; }",
	"",
	"   // whole comment",
	"Constant X = 3; Array A --> 10;",
	"!! double",
	"\"unterminated string",
	"x' 'y",
	NULL };

const char *language_names[] = {
	"ACME", "Blurb", "BoxArt", "C", "C++", "ConsoleText", "Delia", "Extracts", "InC",
	"Inform 6", "Inform 7", "Inter Pipeline", "Inter", "Inweb", "None", "PainterOutput",
	"Perl", "Python", "Pascal", "Preform", "REPL", NULL };

void paint_language(const char *name) {
	programming_language *pl = Languages__find_without_context(Tx(name));
	PRINT("== paint %s\n", name);
	if (pl == NULL) { PRINT("(no such language)\n"); return; }
	custom_colour *cc;
	LOOP_OVER_LINKED_LIST(cc, custom_colour, pl->custom_colours)
		PRINT("custom %S value=%c like=%c class=<%S>\n", cc->name, cc->value, cc->like_this,
			Painter__colour_classname(pl, cc->value));
	Painter__reset_syntax_colouring(pl);
	for (int i=0; samples[i]; i++) {
		text_stream *line = Tx(samples[i]);
		text_stream *colouring = Str__new();
		Painter__syntax_colour(pl, NULL, line, colouring, FALSE, TRUE);
		PRINT("a <%S>\n  <%S>\n", line, colouring);
	}
	for (int i=0; samples[i]; i++) {
		Painter__reset_syntax_colouring(pl);
		text_stream *line = Tx(samples[i]);
		text_stream *colouring = Str__new();
		for (int j=0; j<Str__len(line); j++) PUT_TO(colouring, PLAIN_COLOUR);
		Painter__syntax_colour(pl, &(pl->built_in_keywords), line, colouring, TRUE, FALSE);
		PRINT("b <%S>\n  <%S>\n", line, colouring);
		text_stream *before = Str__new(), *within = Str__new();
		int found = LanguageMethods__parse_comment(pl, line, before, within);
		if (found) PRINT("  comment <%S> <%S>\n", before, within);
	}
}

void classnames(void) {
	PRINT("== classnames\n");
	const char *colours = "dfreicnspxt!\n_ Z";
	for (int i=0; colours[i]; i++) {
		text_stream *cn = Painter__colour_classname(NULL, (inchar32_t) colours[i]);
		PRINT("%d <%S>\n", colours[i], cn);
	}
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	LiterateModule__start();
	Pathnames__set_path_to_LP_resources(Pathnames__from_text(Tx("Internal")));

	tangle_plain("tangle/perl.w");
	tangle_plain("webs/demo.py.md");
	tangle_plain("webs/plain.md");
	tangle_plain("webs/conv");
	tangle_plain("tangle/cweb");
	tangle_with_docket("tangle/i6web", "Inform 6");
	tangle_with_docket("webs/conv", "Inform 6");

	tangle_fragment("Global x = 1;\n{-call:Foo}{-!skip}(+ the player +)\n[ R; print \"[[Title]]\"; ];", 12, "Inform 6");
	tangle_fragment("@d NOT_A_DEF 1\nz = \"open string;", 40, "Inform 6");
	tangle_fragment("{-a:b:c}{-}{-no close", 1, "Inform 6");
	tangle_fragment("(+ unfinished", 2, "Inform 6");
	tangle_fragment("(not plus) {literal} ( + spaced + )", 3, "Inform 6");
	tangle_fragment_plain("Global y;\n{-call:Foo} (+ x +)", 5, "Inform 6");
	tangle_fragment_plain("x = 1;\n/* never closed", 6, "C");

	inc_direct();

	tangle_extension("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Source/Contents.w");
	tangle_extension("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Source/Contents.w");
	tangle_kit("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/Architecture16Kit", FALSE);
	tangle_kit("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/Architecture32Kit", FALSE);
	tangle_kit("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/BasicInformKit", FALSE);
	tangle_kit("Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Inter/EnglishLanguageKit", FALSE);
	tangle_kit("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/CommandParserKit", FALSE);
	tangle_kit("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/DialogueKit", FALSE);
	tangle_kit("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/WorldModelKit", FALSE);

	ls_web *E = load_web("tangle/i6web", "Inform 6");
	enumerations(E);
	tangle_with_docket("tangle/i6web", "Inform 6");

	classnames();
	for (int i=0; language_names[i]; i++) paint_language(language_names[i]);

	LiterateModule__end();
	Foundation__end();
	return 0;
}
