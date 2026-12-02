/* Probe of the literate module's weaving helpers (Chapter 5, and the code-block rendering
 * which foundation compiles only when the literate module is present), compiled against
 * the oracle's inter split, which includes the foundation, literate and html modules.
 * Its output is a transcript which Chapter5ProbeTests reproduces call by call.
 *
 * Regenerate on Linux: compile this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN, renaming inter's main with objcopy, as
 * for the other literate probe), then run it from this Data directory, with standard
 * error sent to standard output:
 *   chapter5-probe > chapter5-oracle.txt 2>&1
 * It reads ../../../upstream/Internal for the languages and extension documentation.
 *
 * Small renderings are printed in full. Large ones are printed as a line count and a
 * hash of each block of 500 lines (FNV-1a over the code points). */
#include "inter.h"

text_stream *Tx(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

void section(const char *name) { PRINT("\n== %s\n", name); }

unsigned int fnv_range(text_stream *T, int from, int to) {
	unsigned int h = 2166136261u;
	for (int i=from; i<to; i++) {
		h ^= (unsigned int) Str__get_at(T, i);
		h *= 16777619u;
	}
	return h;
}

void print_hashed(text_stream *T) {
	int lines = 0, block_start = 0, block_lines = 0, block = 0;
	for (int i=0; i<Str__len(T); i++)
		if (Str__get_at(T, i) == '\n') {
			lines++; block_lines++;
			if (block_lines == 500) {
				PRINT("  block %d: %08x\n", block++, fnv_range(T, block_start, i+1));
				block_start = i+1; block_lines = 0;
			}
		}
	if (block_start < Str__len(T))
		PRINT("  block %d: %08x\n", block++, fnv_range(T, block_start, Str__len(T)));
	PRINT("  %d lines, %d characters\n", lines, Str__len(T));
}

void render_file(const char *path, markdown_variation *v, int in_full) {
	section(path);
	filename *F = Filenames__from_text(Tx(path));
	text_stream *text = Str__new();
	TextFiles__write_file_contents(text, F);
	markdown_item *md = Markdown__parse_extended(text, v);
	text_stream *out = Str__new();
	Markdown__render_extended(out, md, v);
	if (in_full) PRINT("%S", out); else print_hashed(out);
}

/* ------------------------------------------------------------------------ */

void tex(const char *s) {
	text_stream *out = Str__new();
	TeXUtilities__remove_math_mode(out, Tx(s));
	PRINT("tex <%s> -> <%S>\n", s, out);
}

/* ------------------------------------------------------------------------ */

void dump_pattern(ls_web *W, ls_pattern *wp) {
	PRINT("  pattern %S at %p", wp->pattern_name, wp->pattern_location);
	if (wp->based_on_name) PRINT(" based on <%S>", wp->based_on_name);
	PRINT(" format=%s", (wp->pattern_format)?"some":"none");
	PRINT(" html=%d", Patterns__html_based(W->declaration, wp));
	PRINT("\n");
	PRINT("   maths <%S> footnotes <%S> range <%S> ext <%S> modes %d %d pending %s\n",
		wp->mathematics_plugin, wp->footnotes_plugin, wp->default_range,
		wp->initial_extension, wp->assets_mode, wp->commands_mode,
		(wp->pending_command)?"open":"none");
	PRINT("   effective maths <%S>\n", Patterns__get_mathematics_plugin(W, wp));
	weave_plugin *plugin;
	LOOP_OVER_LINKED_LIST(plugin, weave_plugin, wp->plugins)
		PRINT("   plugin <%S> #%d\n", plugin->plugin_name, plugin->allocation_id);
	text_stream *T;
	LOOP_OVER_LINKED_LIST(T, text_stream, wp->post_commands)
		PRINT("   command <%S>\n", T);
	LOOP_OVER_LINKED_LIST(T, text_stream, wp->blocked_templates)
		PRINT("   blocked <%S>\n", T);
	asset_rule *R;
	LOOP_OVER_LINKED_LIST(R, asset_rule, wp->asset_rules)
		PRINT("   rule <%S> method %d pre <%S> post <%S> transform %d\n",
			R->applies_to, R->method, R->pre, R->post, R->transform_names);
	const char *files[] = { "x.js", "y.css", "z.png", "w.JPG", "v.html", "u.unknown", "noextension" };
	for (int i=0; i<7; i++) {
		asset_rule *A = Assets__applicable_rule(W->declaration, wp, Filenames__from_text(Tx(files[i])));
		PRINT("   %s: <%S> method %d\n", files[i], A->applies_to, A->method);
	}
	filename *F = Patterns__find_file_in_subdirectory(W, wp, Tx("Colouring"), Tx("Inform7-Colours.css"));
	if (F) PRINT("   colouring: %f\n", F); else PRINT("   colouring: none\n");
	F = Patterns__find_file_in_subdirectory(W, wp, Tx("Colouring"), Tx("Only-TeX.css"));
	if (F) PRINT("   tex colouring: %f\n", F); else PRINT("   tex colouring: none\n");
}

void patterns(void) {
	section("patterns");
	wcl_declaration *M = Patterns__parse_directory(Pathnames__from_text(Tx("chapter5/patterns")));
	PRINT("miscellany at %p\n", M->associated_path);
	ls_web *W = CREATE(ls_web);
	wcl_declaration *D;
	LOOP_OVER_LINKED_LIST(D, wcl_declaration, M->declarations) {
		PRINT("declaration <%S> type ", D->name);
		WCL__write_type(STDOUT, D->declaration_type);
		PRINT(" file %f\n", D->associated_file);
		wcl_error *E;
		LOOP_OVER_LINKED_LIST(E, wcl_error, D->errors)
			PRINT("  error at %d: %S\n", E->tfp.line_count, E->message);
		if (D->object_declared.run_time_type_code == ls_pattern_CLASS) {
			W->declaration = D;
			dump_pattern(W, RETRIEVE_POINTER_ls_pattern(D->object_declared));
		}
	}
	section("missing patterns directory");
	M = Patterns__parse_directory(Pathnames__from_text(Tx("chapter5/no-such-directory")));
	PRINT("declarations %d\n", LinkedLists__len(M->declarations));
	section("plugin names");
	const char *names[] = { "MathJax3", "none", "None", "two words", "", "x-y", "a_b" };
	for (int i=0; i<7; i++) {
		text_stream *N = Patterns__plugin_name(Tx(names[i]), NULL);
		if (N) PRINT("<%s> -> <%S>\n", names[i], N); else PRINT("<%s> -> null\n", names[i]);
	}
	section("formats");
	PRINT("HTML format %s\n", (WeavingFormats__find_by_name(Tx("HTML")))?"found":"none");
	section("plugins");
	weave_plugin *wp;
	LOOP_OVER(wp, weave_plugin) PRINT("plugin #%d <%S>\n", wp->allocation_id, wp->plugin_name);
}

/* ------------------------------------------------------------------------ */

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	LiterateModule__start();
	Pathnames__set_path_to_LP_resources(Pathnames__from_text(Tx("../../../upstream/Internal")));

	section("tex");
	tex("");
	tex("x^2 + y^2");
	tex("$x^2 + \\alpha \\leq \\beta$");
	tex("$$a~b$$ c~d");
	tex("{a \\over b}");
	tex("1 + {a+{b} \\over {c}+d} - 2");
	tex("\\sqrt{2} and {}^3\\sqrt{27} and \\sqrt{\\sqrt{x}}");
	tex("{\\rm max} {\\it var} {\\bf no}");
	tex("\\not\\exists x \\not\\forall y \\not\\in z \\not 3");
	tex("\\Alpha\\Beta\\Gamma\\Delta\\Epsilon\\Zeta\\Eta\\Theta\\Iota\\Kappa\\Lambda\\Mu\\Nu\\Xi\\Omicron\\Pi\\Rho\\Varsigma\\Sigma\\Tau\\Upsilon\\Phi\\Chi\\Psi\\Omega");
	tex("\\alpha\\beta\\gamma\\delta\\epsilon\\zeta\\eta\\theta\\iota\\kappa\\lambda\\mu\\nu\\xi\\omicron\\pi\\rho\\varsigma\\sigma\\tau\\upsilon\\phi\\chi\\psi\\omega");
	tex("\\exists \\in \\forall \\cap \\emptyset \\subseteq \\land \\lor \\lnot \\sum \\prod");
	tex("\\leq \\geq \\sim \\hbox \\left( \\right) \\Rightarrow \\Leftrightarrow \\to \\rightarrow \\longrightarrow \\leftarrow \\longleftarrow");
	tex("\\lbrace \\mid \\rbrace \\cdot \\cdots \\dots \\times \\quad \\qquad \\TeX \\neq \\noteq \\ell \\log \\exp \\sin \\cos \\tan \\top");
	tex("\\frac{1}{2} \\n \\t \\ \\123 \\x1 trailing \\");
	tex("a \\over");
	tex("\\over{x}");

	section("markdown hooks");
	render_file("chapter5/ifm.md", InformFlavouredMarkdown__variation(), TRUE);
	render_file("chapter5/inweb.md", MarkdownVariations__Inweb_flavoured_Markdown(), TRUE);
	render_file("../../../upstream/Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Documentation/Documentation.md",
		InformFlavouredMarkdown__variation(), TRUE);
	render_file("../../../upstream/Internal/Extensions/Graham Nelson/English Language.i7xd/Documentation/Documentation.md",
		InformFlavouredMarkdown__variation(), TRUE);
	render_file("../../../upstream/Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Documentation/Documentation.md",
		InformFlavouredMarkdown__variation(), TRUE);
	render_file("chapter5/docs/The Recipe Book.md", InformFlavouredMarkdown__variation(), FALSE);
	render_file("chapter5/docs/HelloShanwick-G.md", InformFlavouredMarkdown__variation(), TRUE);
	render_file("chapter5/docs/examples.md", InformFlavouredMarkdown__variation(), FALSE);

	patterns();
	return 0;
}
