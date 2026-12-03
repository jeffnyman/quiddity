/* Probe of the supervisor module's Chapter 6 (source text, headings, inclusions,
 * control structures, the options file and the grammar of virtual machines), compiled
 * against the oracle's inbuild split. It runs inbuild itself, with the arguments it is
 * given, and when inbuild ends (normally or by exit) it dumps what reading source
 * text produced: the syntax tree of every project and of every extension read on its
 * own, the heading tree of each, every heading's metadata, and every extension with
 * the errors attached to it. Trees are summarised, as upstream's $m does (so that
 * the bodies of extensions and of rules are left out), unless the environment
 * variable PROBE_FULL_TREES is set. SourceTextProbeTests runs Quiddity's inbuild in-process
 * with the same arguments, dumps the same things, and compares the transcripts.
 *
 * Build on Linux with clang, the flags in oracle/CMakeLists.txt and -DSUPPRESS_MAIN,
 * against the objects of oracle/inbuild/[*].c, with inbuild's main renamed and
 * Foundation__end weakened (so that the probe's own definition, which keeps memory
 * alive for the dump, replaces it):
 *   objcopy --redefine-sym main=inbuild_main main.o
 *   objcopy --weaken-symbol=Foundation__end foundation.o
 * Then run record.sh, which runs the cases in cases.txt. */
#include "inbuild.h"

int inbuild_main(int argc, char **argv);

/* Upstream's Foundation__end frees all memory; the probe dumps instead, at exit. */
void Foundation__end(void) {
	Log__close();
}

void dump_heading_tree(heading *h, int depth) {
	for (; h; h = h->next_heading) {
		for (int i=0; i<depth; i++) WRITE_TO(STDOUT, "    ");
		WRITE_TO(STDOUT, "H%d level %d ind %d '%W'\n",
			h->allocation_id, h->level, h->indentation, h->heading_text);
		dump_heading_tree(h->child_heading, depth+1);
	}
}

int full_trees = FALSE;

void dump_tree(parse_node_tree *T) {
	if (T == NULL) { WRITE_TO(STDOUT, "(no tree)\n"); return; }
	if (full_trees) Node__log_tree(STDOUT, T->root_node);
	else Node__summarise_tree(STDOUT, T->root_node);
	heading_tree *HT = T->headings;
	if (HT) {
		WRITE_TO(STDOUT, "heading tree: assembled %d, damaged %d, %d subordinates\n",
			HT->assembled_at_least_once, HT->damaged, LinkedLists__len(HT->subordinates));
		dump_heading_tree(HT->heading_root.child_heading, 1);
	}
}

void dump(void) {
	DL = STDOUT; /* since summarising a tree writes "..." to the debugging log */
	Streams__enable_debugging(STDOUT);
	WRITE_TO(STDOUT, "=== dump\n");
	inform_project *proj;
	LOOP_OVER(proj, inform_project) {
		WRITE_TO(STDOUT, "--- project %X\n", proj->as_copy->edition->work);
		WRITE_TO(STDOUT, "source text read: %d, %d errors\n",
			proj->as_copy->source_text_read,
			LinkedLists__len(proj->as_copy->errors_reading_source_text));
		inform_extension *E;
		LOOP_OVER_LINKED_LIST(E, inform_extension, proj->extensions_included)
			WRITE_TO(STDOUT, "included: %X\n", E->as_copy->edition->work);
		dump_tree(proj->syntax_tree);
	}
	inform_extension *E;
	LOOP_OVER(E, inform_extension) {
		WRITE_TO(STDOUT, "--- extension %X\n", E->as_copy->edition->work);
		WRITE_TO(STDOUT, "source text read: %d, read into file: %d, built in: %d, project: %d\n",
			E->as_copy->source_text_read, (E->read_into_file)?TRUE:FALSE,
			E->loaded_from_built_in_area, (E->read_into_project)?TRUE:FALSE);
		if (E->inclusion_sentence)
			WRITE_TO(STDOUT, "included at: '%W'\n", Node__get_text(E->inclusion_sentence));
		Copies__list_attached_errors(STDOUT, E->as_copy);
		if ((E->syntax_tree) && (E->read_into_project == NULL) && (E->syntax_tree->root_node->down))
			dump_tree(E->syntax_tree);
	}
	heading *h;
	LOOP_OVER(h, heading) {
		WRITE_TO(STDOUT, "H%d: level %d ind %d text '%W' release %d omit %d index %d with %d dialogue %d",
			h->allocation_id, h->level, h->indentation, h->heading_text, h->for_release,
			h->omit_material, h->index_definitions_made_under_this, h->use_with_or_without,
			h->holds_dialogue);
		if (h->for_use_with) WRITE_TO(STDOUT, " for use with %X", h->for_use_with);
		if (Wordings__nonempty(h->in_place_of_text))
			WRITE_TO(STDOUT, " in place of '%W'", h->in_place_of_text);
		if (Wordings__nonempty(h->external_file))
			WRITE_TO(STDOUT, " see '%W' loaded %d read %d", h->external_file,
				h->external_file_loaded, (h->external_file_read)?TRUE:FALSE);
		if (h->start_location.file_of_origin)
			WRITE_TO(STDOUT, " at line %d of %f", h->start_location.line_number,
				TextFromFiles__get_filename(h->start_location.file_of_origin));
		WRITE_TO(STDOUT, "\n");
	}
	STREAM_FLUSH(STDOUT);
}

int main(int argc, char **argv) {
	if (getenv("PROBE_FULL_TREES")) full_trees = TRUE;
	atexit(dump);
	return inbuild_main(argc, argv);
}
