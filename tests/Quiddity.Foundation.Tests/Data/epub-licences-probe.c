/* Probe of foundation's licence data and ePub construction, compiled against
 * the oracle's inform7 split.
 *
 *   probe licences   writes the SPDX licence table in creation order ("L", id,
 *                    name, deprecated) and some lookups ("F", query, id found
 *                    or "-"), tab-separated: this is licences-oracle.tsv.
 *   probe epub       builds two ebooks, "book1" and "book2", under the current
 *                    directory, with the time fixed as by -fixtime. Shell
 *                    commands are suppressed (debugger mode) and so printed
 *                    instead; this output is epub-oracle/commands.txt, and the
 *                    two book directories are copied into epub-oracle/.
 *
 * Used by EpubAndLicenceTests. Regenerate on Linux by compiling this
 * file with oracle/inform7/*.c (clang, with the flags in oracle/CMakeLists.txt, plus
 * -DSUPPRESS_MAIN) and running it in an empty directory, in a UTF-8 locale. */
#include "inform7.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); Streams__write_UTF8_string(S, s); return S; }
filename *F(const char *s) { return Filenames__from_text(T(s)); }

void licences(void) {
	open_source_licence *L;
	LOOP_OVER(L, open_source_licence)
		WRITE_TO(STDOUT, "L\t%S\t%S\t%d\n", L->SPDX_id, L->name, L->deprecated);
	const char *queries[] = { "MIT", "mit", "Artistic-2.0", "GPL-2.0+", "DL-DE-BY-2.0", "", "Nonexistent",
		"ZPL-2.1", "0BSD", " MIT", 0 };
	for (int i=0; queries[i]; i++) {
		open_source_licence *found = LicenceData__from_SPDX_id(T(queries[i]));
		if (found) WRITE_TO(STDOUT, "F\t%s\t%S\n", queries[i], found->SPDX_id);
		else WRITE_TO(STDOUT, "F\t%s\t-\n", queries[i]);
	}
}

void epub(void) {
	Time__fix();
	debugger_mode = TRUE;

	/* A book with a cover, CSS, volumes, chapters, marks and images. */
	ebook *B = Epub__new(T("A Test Book"), "pre-");
	Epub__attach_metadata(B, U"creator", T("Anon & Co."));
	Epub__attach_metadata(B, U"title", T("The Test Book"));
	Epub__use_CSS_throughout(B, F("styles/main.css"));
	pathname *OEBPS = Epub__begin_construction(B, Pathnames__from_text(T("book1")), F("images/cover.png"));
	Epub__note_image(B, F("images/cover.png"));
	Epub__note_image(B, F("art.JPG"));
	Epub__note_image(B, F("diagram.svg"));
	Epub__note_image(B, F("anim.gif"));
	ebook_page *front = Epub__note_page(B, Filenames__in(OEBPS, T("front-matter.html")), T("Front Matter"), T("text"));
	ebook_page *P1 = Epub__note_page(B, Filenames__in(OEBPS, T("vol 1.html")), T("Volume One"), T(""));
	ebook_volume *V1 = Epub__starts_volume(B, P1, T("Volume One"));
	Epub__use_CSS(V1, F("css/vol1.css"));
	ebook_page *P2 = Epub__note_page(B, Filenames__in(OEBPS, T("ch1.html")), T("Chapter 1"), T(""));
	ebook_chapter *C1 = Epub__starts_chapter(B, P2, T("Chapter 1: Beginnings"), T("ch1.html#start"));
	Epub__set_mark_in_chapter(C1, T("First mark"), T("ch1.html#m1"));
	Epub__set_mark_in_chapter(C1, T("Second mark"), T("ch1.html#m2"));
	Epub__note_page(B, Filenames__in(OEBPS, T("ch1-s1.html")), T("Section 1.1"), T(""));
	ebook_page *P3 = Epub__note_page(B, Filenames__in(OEBPS, T("ch2.html")), T("Chapter 2"), T(""));
	Epub__starts_chapter(B, P3, T("Chapter 2"), T("ch2.html"));
	ebook_page *P4 = Epub__note_page(B, Filenames__in(OEBPS, T("vol2.html")), T("Volume Two"), T(""));
	Epub__starts_volume(B, P4, T("Volume Two"));
	ebook_page *P5 = Epub__note_page(B, Filenames__in(OEBPS, T("ch3.html")), T("Chapter 3"), T(""));
	Epub__starts_chapter(B, P5, T("Chapter 3"), T("ch3.html"));
	Epub__note_page(B, Filenames__in(OEBPS, T("index.html")), T("Index"), T("index"));
	Epub__note_page(B, Filenames__in(OEBPS, T("afterword.html")), T("Afterword"), T(""));
	(void) front;
	Epub__end_construction(B);

	/* A flat book with no prefix: the cover and index pages come first in the
	   navigation map, and the given metadata is kept. */
	ebook *B2 = Epub__new(T("Flat \xc3\xa9" "dition"), "");
	Epub__attach_metadata(B2, U"date", T("1999-12-31"));
	Epub__attach_metadata(B2, U"identifier", T("flat-id"));
	Epub__attach_metadata(B2, U"language", T("fr"));
	pathname *O2 = Epub__begin_construction(B2, Pathnames__from_text(T("book2")), NULL);
	Epub__note_page(B2, Filenames__in(O2, T("one.html")), T("One"), T(""));
	Epub__note_page(B2, Filenames__in(O2, T("index.html")), T("Index"), T(""));
	Epub__note_page(B2, Filenames__in(O2, T("cover.xhtml")), T("Cover"), T("cover"));
	Epub__note_page(B2, Filenames__in(O2, T("two words.html")), T("Two"), T(""));
	Epub__end_construction(B2);
}

int main(int argc, char **argv) {
	Foundation__start(argc, argv);
	if ((argc > 1) && (strcmp(argv[1], "licences") == 0)) licences();
	if ((argc > 1) && (strcmp(argv[1], "epub") == 0)) epub();
	Foundation__end();
	return 0;
}
