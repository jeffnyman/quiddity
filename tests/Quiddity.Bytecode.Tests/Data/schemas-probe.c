/* Probe of building Chapter 2 (Inter Schemas, Parsing Inter Schemas, Tokenisation,
 * Ramification, Inform 6 Operators, Inform 6 Annotations, Inform 6 Syntax Errors), compiled
 * against the oracle's inter split. It replays the schema corpus (Data/schemas-corpus.txt,
 * harvested by schemas-harvest.c from real runs: inter building every kit, and inform7
 * compiling fifteen test stories) and writes a transcript which SchemaProbeTests
 * reproduces: for each record, the schema trees made (as the debugging log shows them),
 * the flags and the errors. Every record's transcript is summarised by an FNV-1a hash of
 * its UTF-8 bytes; some are given in full.
 *
 * Regenerate on Linux by compiling this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN; inter's main renamed with objcopy, as for
 * the words probes) and running it from the Data directory:
 *   schemas-probe schemas-corpus.txt > schemas-oracle.txt 2>&1
 *   schemas-probe emit schemas-corpus.txt > schemas-emit-oracle.txt 2>&1
 *
 * A record of kind T is parsed with ParsingSchemas::from_text; S, abbreviated I6S notation,
 * with ParsingSchemas::back_end (which ParsingSchemas::from_i6s calls, without its cache
 * or its halt on errors); and P with ParsingSchemas::from_inline_phrase_definition. */
#include "inter.h"

static unsigned long long fnv(text_stream *T) {
	unsigned long long h = 14695981039346656037ULL;
	for (int i=0; i<Str__len(T); i++) {
		inchar32_t c = Str__get_at(T, i);
		unsigned char b[4]; int n = 0;
		if (c < 0x80) b[n++] = (unsigned char) c;
		else if (c < 0x800) { b[n++] = (unsigned char) (0xC0 | (c >> 6)); b[n++] = (unsigned char) (0x80 | (c & 0x3F)); }
		else if (c < 0x10000) { b[n++] = (unsigned char) (0xE0 | (c >> 12)); b[n++] = (unsigned char) (0x80 | ((c >> 6) & 0x3F)); b[n++] = (unsigned char) (0x80 | (c & 0x3F)); }
		else { b[n++] = (unsigned char) (0xF0 | (c >> 18)); b[n++] = (unsigned char) (0x80 | ((c >> 12) & 0x3F)); b[n++] = (unsigned char) (0x80 | ((c >> 6) & 0x3F)); b[n++] = (unsigned char) (0x80 | (c & 0x3F)); }
		for (int k=0; k<n; k++) { h ^= b[k]; h *= 1099511628211ULL; }
	}
	return h;
}

/* Decodes n bytes of UTF-8 into a zero-terminated array of code points. */
static inchar32_t *decode(unsigned char *p, int n, int *count) {
	inchar32_t *W = malloc(sizeof(inchar32_t) * (size_t) (n + 1));
	int k = 0;
	for (int i=0; i<n; ) {
		unsigned char c = p[i];
		inchar32_t u; int len;
		if (c < 0x80) { u = c; len = 1; }
		else if (c < 0xE0) { u = c & 0x1F; len = 2; }
		else if (c < 0xF0) { u = c & 0x0F; len = 3; }
		else { u = c & 0x07; len = 4; }
		for (int j=1; j<len; j++) u = (u << 6) | (p[i+j] & 0x3F);
		W[k++] = u; i += len;
	}
	W[k] = 0;
	*count = k;
	return W;
}

static text_stream *to_text(inchar32_t *W, int count) {
	text_stream *T = Str__new();
	for (int i=0; i<count; i++) PUT_TO(T, W[i]);
	return T;
}

static void report_schema(text_stream *cap, char *label, inter_schema *sch) {
	if (sch == NULL) { WRITE_TO(cap, "%s: none\n", label); return; }
	WRITE_TO(cap, "%s: mid_case=%d dereference_mode=%d\n", label, sch->mid_case, sch->dereference_mode);
	InterSchemas__log(DL, sch);
	if (sch->parsing_errors) {
		schema_parsing_error *err;
		LOOP_OVER_LINKED_LIST(err, schema_parsing_error, sch->parsing_errors) {
			WRITE_TO(cap, "error: %S", err->message);
			if (Provenance__is_somewhere(err->provenance))
				WRITE_TO(cap, " (line %d)", Provenance__get_line(err->provenance));
			WRITE_TO(cap, "\n");
		}
	}
}

/* True if a schema's tree has a half-open code block, which is meaningful only inside
 * code compiled around it, and so cannot be emitted as a function body on its own. */
static int half_open(inter_schema_node *isn) {
	for (; isn; isn = isn->next_node) {
		if ((isn->unclosed) || (isn->unopened)) return TRUE;
		if (half_open(isn->child_node)) return TRUE;
	}
	return FALSE;
}

/* Emission mode: compiles a selection of the corpus into functions of one tree, as the
 * pipeline compiles kit functions (in void context, finding identifiers by common names
 * only), and writes the tree as textual Inter, after any errors found in emission. The
 * selection is every 20th record harvested from the kits, and every crafted record of
 * kind T which parses without errors, is not in mid-case and has no half-open block. */
static void emit_mode(unsigned char *data, long size) {
	inter_tree *I = InterTree__new();
	LargeScale__begin_new_tree(I);
	LargeScale__make_architectural_definitions(I,
		Architectures__from_codename(Str__new_from_wide_string(U"32d")));
	LargeScale__ensure_connectors_package(I);
	package_request *P = LargeScale__generic_submodule(I,
		LargeScale__register_submodule_identity(Str__new_from_wide_string(U"functions")));
	long i = 0; int N = 0;
	while (i < size) {
		char kind; int line, fl, tl;
		if (sscanf((char *) data + i, "@@@@ %c %d %d %d", &kind, &line, &fl, &tl) != 4) return;
		while (data[i] != '\n') i++;
		i++;
		int fcount, tcount;
		inter_schema *sch = NULL;
		inchar32_t *FW = decode(data + i, fl, &fcount); i += fl;
		inchar32_t *TW = decode(data + i, tl, &tcount); i += tl + 1;
		text_stream *file = to_text(FW, fcount);
		int crafted = Str__eq(file, Str__new_from_wide_string(U"crafted.i6t"));
		if ((kind == 'T') && (((crafted == FALSE) && (N % 20 == 0)) || (crafted))) {
			text_provenance prov = Provenance__nowhere();
			if (fcount > 0) prov = Provenance__at_file_and_line(file, line);
			text_stream *cap = Str__new();
			Streams__enable_debugging(cap);
			text_stream *save_DL = DL;
			DL = cap;
			sch = ParsingSchemas__from_text(to_text(TW, tcount), prov);
			if ((sch->parsing_errors == NULL) && (sch->mid_case == FALSE) &&
				(half_open(sch->node_tree) == FALSE)) {
				PRINT("emitting %d\n", N);
				fflush(stdout);
				text_stream *name = Str__new();
				WRITE_TO(name, "fn%d", N);
				inter_name *fn = Packaging__function(I, InterNames__explicitly_named(name, P), NULL);
				packaging_state save;
				Produce__function_body(I, &save, fn);
				identifier_finder finder = IdentifierFinders__common_names_only();
				value_holster VH = Holsters__new(INTER_VOID_VHMODE);
				EmitInterSchemas__emit(I, &VH, sch, finder, NULL, NULL, NULL);
				Produce__end_function_body(I);
				Packaging__exit(I, save);
				if (sch->parsing_errors) {
					schema_parsing_error *err;
					LOOP_OVER_LINKED_LIST(err, schema_parsing_error, sch->parsing_errors)
						PRINT("error: %S\n", err->message);
				}
			}
			DL = save_DL;
		}
		N++;
	}
	TextualInter__write(STDOUT, I, NULL);
}

int main(int argc, char **argv) {
	Foundation__start(argc, argv);
	LiterateModule__start();
	ArchModule__start();
	BytecodeModule__start();
	BuildingModule__start();
	PipelineModule__start();
	FinalModule__start();
	IndexModule__start();

	FILE *F = fopen(argv[argc-1], "rb");
	fseek(F, 0, SEEK_END); long size = ftell(F); fseek(F, 0, SEEK_SET);
	unsigned char *data = malloc((size_t) size);
	if (fread(data, 1, (size_t) size, F) != (size_t) size) return 1;
	fclose(F);

	if ((argc > 2) && (strcmp(argv[1], "emit") == 0)) { emit_mode(data, size); return 0; }

	long i = 0; int N = 0, with_errors = 0;
	while (i < size) {
		char kind; int line, fl, tl;
		if (sscanf((char *) data + i, "@@@@ %c %d %d %d", &kind, &line, &fl, &tl) != 4) return 2;
		while (data[i] != '\n') i++;
		i++;
		int fcount, tcount;
		inchar32_t *FW = decode(data + i, fl, &fcount); i += fl;
		inchar32_t *TW = decode(data + i, tl, &tcount); i += tl + 1;
		text_provenance prov = Provenance__nowhere();
		if (fcount > 0) prov = Provenance__at_file_and_line(to_text(FW, fcount), line);

		text_stream *cap = Str__new();
		Streams__enable_debugging(cap);
		text_stream *save_DL = DL;
		DL = cap;
		int workings = ((N % 211) == 5);
		if (workings) Log__set_aspect(SCHEMA_COMPILATION_DETAILS_DA, TRUE);
		int errors = FALSE;
		if (kind == 'T') {
			inter_schema *sch = ParsingSchemas__from_text(to_text(TW, tcount), prov);
			report_schema(cap, "schema", sch);
			if (sch->parsing_errors) errors = TRUE;
		} else if (kind == 'S') {
			inter_schema *sch = ParsingSchemas__back_end(to_text(TW, tcount), TRUE, 0, NULL, Provenance__nowhere());
			report_schema(cap, "schema", sch);
			if (sch->parsing_errors) errors = TRUE;
		} else {
			inter_schema *head = NULL, *tail = NULL;
			ParsingSchemas__from_inline_phrase_definition(TW, &head, &tail, prov);
			report_schema(cap, "head", head);
			report_schema(cap, "tail", tail);
			if ((head) && (head->parsing_errors)) errors = TRUE;
			if ((tail) && (tail->parsing_errors)) errors = TRUE;
		}
		if (workings) Log__set_aspect(SCHEMA_COMPILATION_DETAILS_DA, FALSE);
		DL = save_DL;

		char hash[17];
		snprintf(hash, sizeof(hash), "%016llx", fnv(cap));
		PRINT("%d %c %s\n", N, kind, hash);
		if (errors) with_errors++;
		if ((N < 40) || (N % 97 == 0) || (errors) || (workings)) {
			PRINT("%S", cap);
			PRINT("----\n");
		}
		fflush(stdout);
		N++;
	}
	PRINT("%d records, %d with errors\n", N, with_errors);
	return 0;
}
