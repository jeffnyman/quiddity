/* Probe of the index module (inter/index-module), compiled against the oracle's
 * inform7 split. The index only ever runs inside inform7, on the tree inform7 has just
 * compiled, so this probe is inform7 itself, with the three entry points of the
 * Indexing API wrapped: each wrapper first records what the index will read, and then
 * calls the real function. IndexProbeTests reads those records into the C# port, runs
 * the same call, and compares the output with what inform7 wrote.
 *
 * What is recorded, in the directory named by the environment variable INDEX_PROBE_DIR:
 *   tree.intert  - the session's Inter tree, as textual Inter;
 *   words.txt    - the source location of every word the lexer read, as runs
 *                  "FIRST LAST FILE LINE" (FILE is a source-file number, -1 for none);
 *   files.txt    - one line per source file: "N|filename|E|S|begin|end", where E is 1
 *                  if the file belongs to an extension, S is 1 if that extension is
 *                  standard, and begin and end are the extension link's HTML;
 *   settings.txt - the link abbreviation path and the source link case;
 *   calls.txt    - one line per call: "element X", "eps" or "website STRUCTURE".
 *
 * Regenerate on Linux by compiling this file with clang, the flags in
 * oracle/CMakeLists.txt and -DSUPPRESS_MAIN, against the objects of
 * oracle/inform7/*.c, with these symbols of index.o renamed by objcopy:
 *   --redefine-sym Indexing__generate_one_element=Real__generate_one_element
 *   --redefine-sym Indexing__generate_EPS_map=Real__generate_EPS_map
 *   --redefine-sym Indexing__generate_index_website=Real__generate_index_website
 * and with IndexStage__run weakened (--weaken-symbol IndexStage__run), so that the
 * copy of it below replaces it. Then run it, from the root of the reference build's
 * Inform repository, exactly as inform7 would be run:
 *
 * For each case Index-* of inform7/Tests/Test Internals, as upstream's Delia recipe
 * runs it: in a project Example.inform whose uuid.txt holds the zero UUID and whose
 * Source/story.ni is the case's text after its first blank line,
 *   index-probe -format=Inform6/32/no-orig-source-directives -no-progress
 *     -no-resource-checking -fixtime -rng -sigils -internal inform7/Internal
 *     -log nothing -no-index -project Example.inform -test-output OUTPUT
 * For the website, likewise for the story of inform7/Tests/Test Cases/Chapter7, with
 *   index-probe -format=Inform6/32 -no-progress -no-resource-checking -fixtime -rng
 *     -internal inform7/Internal -external EXTERNAL -log nothing -project Example.inform
 * keeping the index it writes (Example.inform/Index, but not Headings.xml, which the
 * supervisor writes).
 *
 * In the records, the absolute path of the directory holding Example.inform is then
 * replaced by /work, and they are packed by tools/pack-index-probe.cs: the internal
 * cases into index-internals.br (as CASE/FILE), and the website's records, pages and
 * detail pages into index-website.br (as Chapter7/FILE, Chapter7-Index/PAGE and
 * Chapter7-Details/PAGE). */
#include "inform7.h"

void Real__generate_one_element(index_session *session, text_stream *OUT, wording elt);
void Real__generate_EPS_map(index_session *session, filename *F, text_stream *F_alt);
void Real__generate_index_website(index_session *session, text_stream *structure);

static text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

static filename *probe_file(const char *leaf) {
	const char *dir = getenv("INDEX_PROBE_DIR");
	if (dir == NULL) { fprintf(stderr, "INDEX_PROBE_DIR is not set\n"); exit(3); }
	return Filenames__in(Pathnames__from_text(T(dir)), T(leaf));
}

static void probe_call(const char *what, text_stream *arg) {
	char path[4096], text[4096];
	snprintf(path, sizeof(path), "%s/calls.txt", getenv("INDEX_PROBE_DIR"));
	FILE *F = fopen(path, "a");
	if (F == NULL) exit(3);
	text_stream *line = Str__new();
	WRITE_TO(line, "%s", what);
	if (arg) WRITE_TO(line, " %S", arg);
	Str__copy_to_UTF8_string(text, line, sizeof(text));
	fprintf(F, "%s\n", text);
	fclose(F);
}

static int recorded = FALSE;
static void probe_record(index_session *session) {
	if (recorded) return;
	recorded = TRUE;

	text_stream tree_struct; text_stream *TREE = &tree_struct;
	if (STREAM_OPEN_TO_FILE(TREE, probe_file("tree.intert"), UTF8_ENC) == FALSE) exit(3);
	TextualInter__write(TREE, Indexing__get_tree(session), NULL);
	STREAM_CLOSE(TREE);

	text_stream words_struct; text_stream *WORDS = &words_struct;
	if (STREAM_OPEN_TO_FILE(WORDS, probe_file("words.txt"), UTF8_ENC) == FALSE) exit(3);
	int run_start = 0, run_file = -2, run_line = -2;
	for (int wn = 0; wn <= lexer_wordcount; wn++) {
		int file = -1, line = 0;
		if (wn < lexer_wordcount) {
			source_location sl = Lexer__word_location(wn);
			if (sl.file_of_origin) file = sl.file_of_origin->allocation_id;
			line = sl.line_number;
		}
		if ((wn == lexer_wordcount) || (file != run_file) || (line != run_line)) {
			if ((wn > 0) && (run_file != -2))
				WRITE_TO(WORDS, "%d %d %d %d\n", run_start, wn - 1, run_file, run_line);
			run_start = wn; run_file = file; run_line = line;
		}
	}
	STREAM_CLOSE(WORDS);

	text_stream files_struct; text_stream *FILES = &files_struct;
	if (STREAM_OPEN_TO_FILE(FILES, probe_file("files.txt"), UTF8_ENC) == FALSE) exit(3);
	source_file *sf;
	LOOP_OVER(sf, source_file) {
		inform_extension *E = Extensions__corresponding_to(sf);
		WRITE_TO(FILES, "%d|%f|%d|%d|", sf->allocation_id, TextFromFiles__get_filename(sf),
			(E)?1:0, (E)?(Extensions__is_standard(E)):0);
		if (E) {
			Works__begin_extension_link(FILES, E->as_copy->edition->work, NULL);
			WRITE_TO(FILES, "|");
			Works__end_extension_link(FILES, E->as_copy->edition->work);
		} else {
			WRITE_TO(FILES, "|");
		}
		WRITE_TO(FILES, "\n");
	}
	STREAM_CLOSE(FILES);

	text_stream settings_struct; text_stream *SETTINGS = &settings_struct;
	if (STREAM_OPEN_TO_FILE(SETTINGS, probe_file("settings.txt"), UTF8_ENC) == FALSE) exit(3);
	pathname *abbrev = HTML__get_link_abbreviation_path();
	if (abbrev) WRITE_TO(SETTINGS, "abbreviation %p\n", abbrev);
	else WRITE_TO(SETTINGS, "abbreviation\n");
	WRITE_TO(SETTINGS, "case %d\n", (int) source_link_case);
	STREAM_CLOSE(SETTINGS);
}

void Indexing__generate_one_element(index_session *session, text_stream *OUT, wording elt) {
	probe_record(session);
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%+W", elt);
	probe_call("element", name);
	DISCARD_TEXT(name)
	Real__generate_one_element(session, OUT, elt);
}

void Indexing__generate_EPS_map(index_session *session, filename *F, text_stream *F_alt) {
	probe_record(session);
	probe_call("eps", NULL);
	Real__generate_EPS_map(session, F, F_alt);
}

void Indexing__generate_index_website(index_session *session, text_stream *structure) {
	probe_record(session);
	probe_call("website", structure);
	Real__generate_index_website(session, structure);
}

/* Within index.o, the index stage calls the Indexing API directly, so renaming the API
 * there renames those calls too: the stage is therefore replaced by this copy of
 * upstream's IndexStage::run, which calls the wrappers. */
int IndexStage__run(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	int req = Task__get_index_requirements();
	inform_project *project = InterSkill__get_associated_project();
	if (project) {
		if ((req & INDEX_REQUIRED_BIT) ||
			(req & EPS_MAP_REQUIRED_BIT) ||
			(req & EXTENSIONS_INDEX_REQUIRED_BIT)) {
			index_session *session = IndexStage__index_session_for(I, project);
			if (req & INDEX_REQUIRED_BIT)
				Indexing__generate_index_website(session, Projects__index_structure(project));
			if (req & EXTENSIONS_INDEX_REQUIRED_BIT)
				ExtensionWebsite__update(project);
			if (req & EPS_MAP_REQUIRED_BIT)
				Indexing__generate_EPS_map(session, Task__epsmap_file(), NULL);
			Indexing__close_session(session);
		}
	}
	return TRUE;
}

int main(int argc, char **argv) {
	return Main__deputy(argc, argv);
}
