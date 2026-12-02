/* Probe of foundation's path, filename, error and help behavior, compiled against
 * the oracle's inform7 split. Output is tab-separated: a tag, the inputs, then
 * upstream's results. Backslashes, tabs and newlines in fields are escaped.
 * Used by FoundationSystemTests. Regenerate on Linux by compiling this file with
 * oracle/inform7/*.c (clang, with the flags in oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN)
 * and running the result > foundation-system-oracle.tsv. */
#include "inform7.h"

void field(text_stream *S) {
	PUT_TO(STDOUT, '\t');
	LOOP_THROUGH_TEXT(P, S) {
		inchar32_t c = Str__get(P);
		if (c == 92) { PUT_TO(STDOUT, 92); PUT_TO(STDOUT, 92); }
		else if (c == 9) { PUT_TO(STDOUT, 92); PUT_TO(STDOUT, 't'); }
		else if (c == 10) { PUT_TO(STDOUT, 92); PUT_TO(STDOUT, 'n'); }
		else PUT_TO(STDOUT, c);
	}
}
text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

const char *paths[] = {
	"", "a", "/", "a/", "a/b", "/a/b", "a//b", "/a/b/", "./a", "../x/y.txt", "Story.inform/Source/story.ni",
	"/Users/me/Library/Inform/Extensions/Emily Short/Locksmith.i7x", "frog.jpg .", "x.tar.zip", ".hidden",
	"noext", "a/b.c/d", "file.z5", "file.z8", "file.ulx", "file.gblorb", "pic.JPEG", "song.mid", "a.b.c.",
	"dir/", "C:/x/y.txt", "weird\name.txt", 0 };
const char *pairs[][2] = {
	{"/a/b/c.txt", "/a"}, {"/a/b/c.txt", "/a/b"}, {"/a/b/c.txt", "/x/y"}, {"a/b/c.txt", "a"},
	{"c.txt", "/a"}, {"/a/bc/d.txt", "/a/b"}, {0, 0} };
const char *urls[][2] = {
	{"/a/b", "/a/b"}, {"/a/b", "/a/b/c"}, {"/a/b/c", "/a/b"}, {"/a/b/c", "/a/x/y"}, {"a/b", "c/d"}, {"/a", "/b"}, {0, 0} };

int capture(text_stream *msg, int fatal) {
	PUT_TO(STDOUT, 'E'); field(msg); WRITE_TO(STDOUT, "\n");
	return FALSE;
}

int main(int argc, char **argv) {
	Foundation__start(argc, argv);
	for (int i=0; paths[i]; i++) {
		text_stream *in = T(paths[i]);
		pathname *P = Pathnames__from_text(in);
		TEMPORARY_TEXT(pt) WRITE_TO(pt, "%p", P);
		WRITE_TO(STDOUT, "P"); field(in); field(pt); WRITE_TO(STDOUT, "\n");
		filename *F = Filenames__from_text(in);
		TEMPORARY_TEXT(ft) WRITE_TO(ft, "%f", F);
		TEMPORARY_TEXT(ext) Filenames__write_extension(ext, F);
		TEMPORARY_TEXT(unext) Filenames__write_unextended_leafname(unext, F);
		TEMPORARY_TEXT(fin) Filenames__write_final_extension(fin, F);
		TEMPORARY_TEXT(pen) Filenames__write_penultimate_extension(pen, F);
		TEMPORARY_TEXT(fmt) WRITE_TO(fmt, "%d", Filenames__guess_format(F));
		TEMPORARY_TEXT(up) WRITE_TO(up, "%p", Filenames__up(F));
		TEMPORARY_TEXT(sx) WRITE_TO(sx, "%f", Filenames__set_extension(F, T(".html")));
		WRITE_TO(STDOUT, "F"); field(in); field(ft); field(F->leafname); field(ext); field(unext);
		field(fin); field(pen); field(fmt); field(up); field(sx); WRITE_TO(STDOUT, "\n");
	}
	for (int i=0; pairs[i][0]; i++) {
		filename *F = Filenames__from_text(T(pairs[i][0]));
		pathname *P = Pathnames__from_text(T(pairs[i][1]));
		TEMPORARY_TEXT(r) Filenames__to_text_relative(r, F, P);
		WRITE_TO(STDOUT, "R"); field(T(pairs[i][0])); field(T(pairs[i][1])); field(r); WRITE_TO(STDOUT, "\n");
	}
	for (int i=0; urls[i][0]; i++) {
		TEMPORARY_TEXT(u)
		Pathnames__relative_URL(u, Pathnames__from_text(T(urls[i][0])), Pathnames__from_text(T(urls[i][1])));
		WRITE_TO(STDOUT, "U"); field(T(urls[i][0])); field(T(urls[i][1])); field(u); WRITE_TO(STDOUT, "\n");
	}
	Errors__set_handler(capture);
	Errors__with_file("cannot open", Filenames__from_text(T("/a/b.txt")));
	Errors__at_position("bad line", Filenames__from_text(T("x/y.txt")), 17);
	Errors__at_position("no file", NULL, 3);
	Errors__with_text("bad thing: %S", T("frog"));
	Errors__nowhere("nowhere message");

	CommandLine__declare_heading(U"probe: a tool for testing help output\n");
	CommandLine__declare_switch(1001, U"alpha", 1, U"switch alpha");
	CommandLine__declare_boolean_switch(1002, U"beta", 1, U"use beta", FALSE);
	CommandLine__declare_boolean_switch(1003, U"gamma-ray", 1, U"use gamma rays", TRUE);
	CommandLine__declare_numerical_switch(1004, U"count", 1, U"count to N");
	CommandLine__declare_textual_switch(1005, U"name", 1, U"set the name");
	CommandLine__begin_group(INBUILD_INFORM_CLSG, T("Group two"));
	CommandLine__declare_switch(1006, U"zeta", 2, U"zeta takes X");
	CommandLine__declare_switch(1007, U"Epsilon", 1, U"mixed case");
	CommandLine__end_group();
	CommandLine__begin_group(INFORM_TESTING_CLSG, T("Group five"));
	CommandLine__declare_switch(1008, U"omega", 1, U"last group");
	CommandLine__end_group();
	TEMPORARY_TEXT(help) CommandLine__write_help(help, NULL);
	WRITE_TO(STDOUT, "H"); field(help); WRITE_TO(STDOUT, "\n");
	return 0;
}
