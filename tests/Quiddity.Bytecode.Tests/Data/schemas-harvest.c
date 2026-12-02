/* Harvests the schema texts which a run of inter or inform7 parses, for the schema
 * corpus (Data/schemas-corpus.txt) replayed by schemas-probe.c and SchemaProbeTests.
 *
 * Linked with the objects of oracle/inter or oracle/inform7 (compiled with
 * -DSUPPRESS_MAIN, and with the tool's main renamed tool_main by objcopy), wrapping the
 * entry points which other modules call:
 *   gcc schemas-harvest.c *.o -o harvest -lm -pthread \
 *     -Wl,--wrap=ParsingSchemas__from_text -Wl,--wrap=ParsingSchemas__from_i6s \
 *     -Wl,--wrap=ParsingSchemas__from_inline_phrase_definition
 * (adding -DINFORM7_HEADER for inform7). It runs the tool with its own arguments, appending a record for each call to the file
 * named by the environment variable SCHEMA_HARVEST:
 *   @@@@ KIND LINE FILEBYTES TEXTBYTES
 *   FILE TEXT
 * where KIND is T (from_text), S (from_i6s, abbreviated notation) or P (an inline phrase
 * definition), LINE and FILE give the provenance (FILE in UTF-8, FILEBYTES long), and TEXT
 * is the schema text in UTF-8, TEXTBYTES long; a newline follows TEXT. */
#ifdef INFORM7_HEADER
#include "inform7.h"
#else
#include "inter.h"
#endif

static FILE *harvest = NULL;

static void put_utf8(char *buf, int *len, inchar32_t c) {
	if (c < 0x80) { buf[(*len)++] = (char) c; }
	else if (c < 0x800) {
		buf[(*len)++] = (char) (0xC0 | (c >> 6));
		buf[(*len)++] = (char) (0x80 | (c & 0x3F));
	} else if (c < 0x10000) {
		buf[(*len)++] = (char) (0xE0 | (c >> 12));
		buf[(*len)++] = (char) (0x80 | ((c >> 6) & 0x3F));
		buf[(*len)++] = (char) (0x80 | (c & 0x3F));
	} else {
		buf[(*len)++] = (char) (0xF0 | (c >> 18));
		buf[(*len)++] = (char) (0x80 | ((c >> 12) & 0x3F));
		buf[(*len)++] = (char) (0x80 | ((c >> 6) & 0x3F));
		buf[(*len)++] = (char) (0x80 | (c & 0x3F));
	}
}

static char *encode_stream(text_stream *T, int *len) {
	char *buf = malloc((size_t) (4*Str__len(T) + 1));
	*len = 0;
	for (int i=0; i<Str__len(T); i++) put_utf8(buf, len, Str__get_at(T, i));
	return buf;
}

static char *encode_wide(inchar32_t *W, int *len) {
	int n = 0; while (W[n]) n++;
	char *buf = malloc((size_t) (4*n + 1));
	*len = 0;
	for (int i=0; i<n; i++) put_utf8(buf, len, W[i]);
	return buf;
}

static void record(char kind, text_provenance prov, char *text, int text_len) {
	if (harvest == NULL) {
		char *fn = getenv("SCHEMA_HARVEST");
		if (fn == NULL) return;
		harvest = fopen(fn, "ab");
		if (harvest == NULL) return;
	}
	int file_len = 0; char *file = "";
	if (Provenance__is_somewhere(prov)) file = encode_stream(prov.textual_filename, &file_len);
	fprintf(harvest, "@@@@ %c %d %d %d\n", kind, Provenance__get_line(prov), file_len, text_len);
	fwrite(file, 1, (size_t) file_len, harvest);
	fwrite(text, 1, (size_t) text_len, harvest);
	fputc('\n', harvest);
	fflush(harvest);
}

inter_schema *__real_ParsingSchemas__from_text(text_stream *from, text_provenance provenance);
inter_schema *__wrap_ParsingSchemas__from_text(text_stream *from, text_provenance provenance) {
	int len; char *text = encode_stream(from, &len);
	record('T', provenance, text, len);
	return __real_ParsingSchemas__from_text(from, provenance);
}

inter_schema *__real_ParsingSchemas__from_i6s(text_stream *from, int no_quoted_inames, void **quoted_inames);
inter_schema *__wrap_ParsingSchemas__from_i6s(text_stream *from, int no_quoted_inames, void **quoted_inames) {
	int len; char *text = encode_stream(from, &len);
	record('S', Provenance__nowhere(), text, len);
	return __real_ParsingSchemas__from_i6s(from, no_quoted_inames, quoted_inames);
}

void __real_ParsingSchemas__from_inline_phrase_definition(inchar32_t *from, inter_schema **head,
	inter_schema **tail, text_provenance provenance);
void __wrap_ParsingSchemas__from_inline_phrase_definition(inchar32_t *from, inter_schema **head,
	inter_schema **tail, text_provenance provenance) {
	int len; char *text = encode_wide(from, &len);
	record('P', provenance, text, len);
	__real_ParsingSchemas__from_inline_phrase_definition(from, head, tail, provenance);
}

int tool_main(int argc, char **argv);
int main(int argc, char **argv) {
	return tool_main(argc, argv);
}
