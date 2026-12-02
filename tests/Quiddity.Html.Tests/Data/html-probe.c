/* Probe of the html module, compiled against the oracle's inter split (inter includes
 * the words and html modules without supervisor or core). Its output is a transcript
 * which HtmlProbeTests reproduces call by call.
 *
 * Regenerate on Linux by compiling this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN; inter's main renamed with objcopy, as
 * for the words probes) and running it from this Data directory, with standard error
 * sent to standard output:
 *   html-probe crafted html/Internal html > html-oracle.txt
 * (the crafted run also loads ../../../upstream/src/inter/Syntax.preform)
 *   html-probe real ../../../upstream/Internal "../../../upstream/Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Languages/English/Index.txt" > html-real-oracle.txt */
#include "inter.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

void section(const char *name) { PRINT("\n== %s\n", name); }

void wide(inchar32_t *p) { if (p) PRINT("%w", p); else PRINT("(none)"); }

/* ------------------------------------------------------------------------ */

void installed(int all_platforms) {
	section("installed");
	for (int ires = 1; ires <= 18; ires++)
		PRINT("%d: %f\n", ires, InstalledFiles__filename(ires));
	const char *platforms[] = { "macos", "windows", "linux", "", "unknown" };
	for (int p = 0; p < (all_platforms ? 5 : 2); p++)
		for (int ires = 1; ires <= 18; ires++)
			PRINT("%s %d: %f\n", platforms[p], ires,
				InstalledFiles__filename_for_platform(ires, T(platforms[p])));
	PRINT("index: %f\n", InstalledFiles__index_structure_file(T("Standard.indext")));
}

void links(const char *symbol) {
	text_stream *S = T(symbol);
	PRINT("%s: valid=%d\n", symbol, DocReferences__validate_if_possible(S));
	if (DocReferences__validate_if_possible(S) == FALSE) return;
	PRINT("link ["); DocReferences__link(STDOUT, S); PRINT("]\n");
	PRINT("fully ["); DocReferences__fully_link(STDOUT, S); PRINT("]\n");
	for (int full = -1; full <= 1; full++) {
		PRINT("to %d [", full); DocReferences__link_to(STDOUT, S, full); PRINT("]\n");
	}
}

void problem_xref(const char *symbol) {
	PRINT("problem %s [", symbol);
	DocReferences__show_xref_in_problem(STDOUT, T(symbol));
	PRINT("]\n");
}

void fragment(const char *symbol) {
	PRINT("fragment %s [", symbol);
	DocReferences__doc_fragment(STDOUT, T(symbol));
	PRINT("]\n");
}

void dump_refs(void) {
	documentation_ref *dr;
	LOOP_OVER(dr, documentation_ref) {
		PRINT("ref %S -> %N (%d) chap=", dr->doc_symbol, dr->section, dr->section);
		wide(dr->chapter_reference);
		PRINT(" sect=");
		wide(dr->section_reference);
		PRINT("\n");
	}
}

void localise(localisation_dictionary *D, const char *key) {
	PRINT("%s = [%S]\n", key, Localisation__read(D, T(key)));
}

/* Keys found in a localisation file, as both this probe and the test find them. */
void key_finder(text_stream *line, text_file_position *tfp, void *vL) {
	linked_list *L = (linked_list *) vL;
	int i = 0;
	while (Characters__is_whitespace(Str__get_at(line, i))) i++;
	if (Str__get_at(line, i) != '%') return;
	text_stream *key = Str__new();
	for (i++; (i < Str__len(line)) && (Str__get_at(line, i) != '='); i++)
		if (Characters__is_whitespace(Str__get_at(line, i)) == FALSE)
			PUT_TO(key, Str__get_at(line, i));
	ADD_TO_LINKED_LIST(key, text_stream, L);
}

/* ------------------------------------------------------------------------ */

void real(const char *index_file) {
	installed(TRUE);

	section("xrefs");
	const char *symbols[] = { "ph_frontside", "PM_NoStartRoom", "nonexistent", "_", "WI_1_4",
		"pm_nostartroom", "HEADINGS", NULL };
	for (int i = 0; symbols[i]; i++) links(symbols[i]);
	problem_xref("PM_NoStartRoom");
	problem_xref("PM_StartsOutsideRooms");
	problem_xref("PM_EnigmaticThey");
	problem_xref("PM_NoStartRoom");
	problem_xref("nonexistent");
	fragment("ph_frontside");
	DocReferences__log_statistics();

	section("localisation");
	localisation_dictionary *D = Localisation__new();
	filename *F = Filenames__from_text(T(index_file));
	PRINT("stocked: %d\n", Localisation__stock_from_file(F, D));
	linked_list *L = NEW_LINKED_LIST(text_stream);
	TextFiles__read(F, FALSE, NULL, FALSE, key_finder, NULL, L);
	text_stream *key;
	LOOP_OVER_LINKED_LIST(key, text_stream, L) {
		PRINT("%S: ", key);
		Localisation__write_ttt(STDOUT, D, key, T("V1"), T("V2"), T("V3"));
		PRINT("\n");
	}
}

/* ------------------------------------------------------------------------ */

void crafted(const char *data) {
	installed(FALSE);

	section("xrefs");
	PRINT("valid: %d %d %d %d\n", DocReferences__validate_if_possible(T("ph_say")),
		DocReferences__validate_if_possible(T("lonely")),
		DocReferences__validate_if_possible(T("_")),
		DocReferences__validate_if_possible(T("ph_SAY")));
	dump_refs();
	links("PH_First"); links("REF3"); links("MIXED_Case"); links("DUP"); links("_");
	problem_xref("PH_First"); problem_xref("ph_say"); problem_xref("REF3");
	problem_xref("DUP"); problem_xref("DUP"); problem_xref("DUP"); problem_xref("ph_late");
	fragment("ph_say"); fragment("ph_print"); fragment("REF3"); fragment("PH_First");
	fragment("DUP"); fragment("ph_again"); fragment("ph_late");
	DocReferences__log_statistics();

	section("symbols");
	PRINT("loaded: %d\n", LoadPreform__load(Filenames__from_text(T("../../../upstream/src/inter/Syntax.preform")), NULL));
	const char *texts[] = {
		"say hello ( documented at ph_say )",
		"say -- documented at ph_print --",
		"( documented at x )",
		"say hello ( documented at two words )",
		"say hello",
		"say ( hello ) -- documented at y --",
		NULL };
	for (int i = 0; texts[i]; i++) {
		wording W = Feeds__feed_text(T(texts[i]));
		wording S = DocReferences__position_of_symbol(&W);
		PRINT("<%W> -> <%W> (%d, %d) remaining <%W>\n", Feeds__feed_text(T(texts[i])), S,
			Wordings__first_wn(S), Wordings__last_wn(S), W);
	}

	section("localisation");
	localisation_dictionary *D = Localisation__new();
	TEMPORARY_TEXT(path)
	const char *files[] = { "loc0.txt", "loc1.txt", "loc2.txt", "missing.txt", "loc-eof.txt", NULL };
	for (int i = 0; files[i]; i++) {
		Str__clear(path);
		WRITE_TO(path, "%s/%s", data, files[i]);
		PRINT("stock %s: %d\n", files[i], Localisation__stock_from_file(Filenames__from_text(path), D));
	}
	const char *keys[] = { "Simple", "Multi", "Stars", "Bars", "Refs", "Spaced.Key", "Empty",
		"Empty2", "Override", "New", "Hash", "Numbers", "CR", "Uni", "NoEquals", "Last",
		"First", "Key", "Missing", NULL };
	for (int i = 0; keys[i]; i++) localise(D, keys[i]);
	PRINT("["); Localisation__roman(STDOUT, D, T("Simple")); PRINT("]\n");
	PRINT("["); Localisation__bold(STDOUT, D, T("Simple")); PRINT("]\n");
	PRINT("["); Localisation__italic(STDOUT, D, T("Multi")); PRINT("]\n");
	PRINT("["); Localisation__roman(STDOUT, D, T("Stars")); PRINT("]\n");
	PRINT("["); Localisation__roman_t(STDOUT, D, T("Stars"), T("A")); PRINT("]\n");
	PRINT("["); Localisation__bold_t(STDOUT, D, T("Stars"), T("A")); PRINT("]\n");
	PRINT("["); Localisation__italic_t(STDOUT, D, T("Stars"), T("A")); PRINT("]\n");
	PRINT("["); Localisation__roman_i(STDOUT, D, T("Stars"), 42); PRINT("]\n");
	PRINT("["); Localisation__roman_tt(STDOUT, D, T("Stars"), T("A"), T("B")); PRINT("]\n");
	PRINT("["); Localisation__bold_tt(STDOUT, D, T("Stars"), T("A"), T("B")); PRINT("]\n");
	PRINT("["); Localisation__italic_tt(STDOUT, D, T("Stars"), T("A"), T("B")); PRINT("]\n");
	PRINT("["); Localisation__roman_ii(STDOUT, D, T("Numbers"), 1, 2); PRINT("]\n");
	PRINT("["); Localisation__roman_ti(STDOUT, D, T("Numbers"), T("x"), 3); PRINT("]\n");
	PRINT("["); Localisation__roman_it(STDOUT, D, T("Numbers"), 4, T("y")); PRINT("]\n");
	PRINT("["); Localisation__write_ttt(STDOUT, D, T("Stars"), T("a"), T("b"), T("c")); PRINT("]\n");
	PRINT("["); Localisation__write_iti(STDOUT, D, T("Numbers"), 5, T("z"), -6); PRINT("]\n");
	PRINT("["); Localisation__roman(STDOUT, D, T("Bars")); PRINT("]\n");
	PRINT("["); Localisation__roman(STDOUT, D, T("Refs")); PRINT("]\n");
	PRINT("["); Localisation__roman(STDOUT, D, T("Missing")); PRINT("]\n");
	PRINT("["); Localisation__roman(STDOUT, D, T("Uni")); PRINT("]\n");
	PRINT("["); Localisation__roman(STDOUT, D, T("CR")); PRINT("]\n");
	PRINT("["); Localisation__roman(STDOUT, D, T("Multi")); PRINT("]\n");

	section("paste");
	wording W = Feeds__feed_text(T(
		"The Kitchen is a room.\n\n\tIndented (with brackets) and \"quoted\" text.\n"
		"Next line: {braces} it's <tag> & back\\slash, x .\n"
		"\t\tDouble indent; then (- Constant X = 1; -) after.\n\n\n  Last."));
	PRINT("words: %W\n", W);
	PRINT("["); PasteButtons__paste_W(STDOUT, W); PRINT("]\n");
	PRINT("["); PasteButtons__paste_W(STDOUT, Wordings__new(Wordings__first_wn(W)+2, Wordings__first_wn(W)+9)); PRINT("]\n");
	text_stream *special = T("tab\there \"q\" 'a' <b> & c\\d\nline");
	PUT_TO(special, NEWLINE_IN_STRING);
	PUT_TO(special, 0xE9);
	PRINT("["); PasteButtons__paste_text(STDOUT, special); PRINT("]\n");
	PRINT("["); PasteButtons__paste_text_using(STDOUT, T("x"), T("<icon>")); PRINT("]\n");
	PRINT("["); PasteButtons__paste_text_using(STDOUT, T("x"), T("")); PRINT("]\n");
	PRINT("["); PasteButtons__paste_text_new_style(STDOUT, T("new style")); PRINT("]\n");
	PRINT("["); PasteButtons__paste_ideograph(STDOUT); PRINT("]\n");
	PRINT("["); PasteButtons__argument(STDOUT, -1, -1, NULL); PRINT("]\n");
	PRINT("["); PasteButtons__argument(STDOUT, Wordings__first_wn(W), Wordings__first_wn(W)+3, T("alt ")); PRINT("]\n");
	pathname *P = Pathnames__from_text(T("a/b"));
	PRINT("["); PasteButtons__open_file(STDOUT, P, T("c.txt"), "border=0 src=x.png"); PRINT("]\n");
	PRINT("["); PasteButtons__open_file(STDOUT, P, NULL, "src=y.png"); PRINT("]\n");

	section("source links");
	Str__clear(path); WRITE_TO(path, "%s/Source/story.ni", data);
	source_file *sf = TextFromFiles__feed_into_lexer(Filenames__from_text(path), NULL_GENERAL_POINTER);
	Str__clear(path); WRITE_TO(path, "%s/other.ni", data);
	source_file *sf2 = TextFromFiles__feed_into_lexer(Filenames__from_text(path), NULL_GENERAL_POINTER);
	int w1 = Wordings__first_wn(sf->text_read), w2 = Wordings__last_wn(sf->text_read);
	int w3 = Wordings__first_wn(sf2->text_read);
	PRINT("["); SourceLinks__link(STDOUT, Lexer__word_location(w1), TRUE); PRINT("]\n");
	PRINT("["); SourceLinks__link(STDOUT, Lexer__word_location(w2), FALSE); PRINT("]\n");
	HTML__set_link_abbreviation_path(Pathnames__from_text(T(data)));
	PRINT("["); SourceLinks__link(STDOUT, Lexer__word_location(w1), TRUE); PRINT("]\n");
	PRINT("["); SourceLinks__link(STDOUT, Lexer__word_location(w3), FALSE); PRINT("]\n");
	SourceLinks__set_case(T("b"));
	PRINT("["); SourceLinks__link(STDOUT, Lexer__word_location(w2), TRUE); PRINT("]\n");
	source_location nowhere; nowhere.file_of_origin = NULL; nowhere.line_number = 3;
	PRINT("["); SourceLinks__link(STDOUT, nowhere, TRUE); PRINT("]\n");
	SourceLinks__set_case(T(""));
	const char *refs[] = { "story.ni", "Source/story.ni", "other.ni", "nosuch.ni", NULL };
	for (int i = 0; refs[i]; i++) {
		PRINT("[");
		text_stream *R = Str__new();
		PUT_TO(R, 'x'); PUT_TO(R, SOURCE_REF_CHAR); WRITE_TO(R, "ignored");
		PUT_TO(R, SOURCE_REF_CHAR); WRITE_TO(R, "%s", refs[i]);
		PUT_TO(R, SOURCE_REF_CHAR); WRITE_TO(R, "%d", 10+i);
		PUT_TO(R, SOURCE_REF_CHAR); WRITE_TO(R, "y");
		LOOP_THROUGH_TEXT(pos, R) HTML__put(STDOUT, Str__get(pos));
		PRINT("]\n");
	}

	section("pages");
	InformPages__header(STDOUT, T("Probe Title"), JAVASCRIPT_FOR_STANDARD_PAGES_IRES, NULL);
	InformPages__footer(STDOUT);

	section("bad reference");
	Errors__issue(T("probe problem\n"), FALSE);
	PRINT("["); DocReferences__link(STDOUT, T("nosuch")); PRINT("]\n");
	PRINT("["); DocReferences__doc_fragment(STDOUT, T("nosuch")); PRINT("]\n");
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	WordsModule__start();
	HTMLModule__start();
	DL = STDOUT;
	internal_path = Pathnames__from_text(T(argv[2]));
	if (strcmp(argv[1], "real") == 0) real(argv[3]);
	else crafted(argv[3]);
	DL = NULL;
	Foundation__end();
	return 0;
}
