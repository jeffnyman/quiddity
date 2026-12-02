/* Probe of the bytecode module's constructs (Chapters 4 to 6), compiled against the
 * oracle's inter split. ConstructsProbeTests reproduces each run.
 *
 * Build on Linux with clang, as the reference build of inter is compiled: clang
 * evaluates function arguments left to right, and the constructs create warehouse
 * resources inside the argument lists of calls, so the order reaches binary Inter.
 * Compile oracle/inter/*.c and this file with
 *   clang -std=c11 -g -DSUPPRESS_MAIN -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX
 * rename inter's main with objcopy (objcopy --redefine-sym main=inter_main main.o), link
 * with -lm -pthread, and run with standard error sent to standard output:
 *   constructs-probe text FILE.intert SCRATCH   textual Inter read, written as text, written
 *                                               as binary (dumped in hex), read back from
 *                                               binary and written as text again
 *   constructs-probe errors FILE.intert         textual Inter read, with its errors
 *   constructs-probe kit FILE.interb OUT.intert OUT.interb
 *                                               binary Inter read, then written as text and
 *                                               as binary
 * The text and errors runs are made from ~/quiddity-ref/inform with the file named
 * relative to it (inter/Tests/...), since the name appears in error messages. */
#include "inter.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

void hex_dump(const char *path) {
	FILE *H = fopen(path, "rb");
	if (H == NULL) { PRINT("(no binary file)\n"); return; }
	int c, n = 0;
	while ((c = fgetc(H)) != EOF) {
		PRINT("%02x", c);
		if (++n % 32 == 0) PRINT("\n");
	}
	if (n % 32 != 0) PRINT("\n");
	PRINT("(%d bytes)\n", n);
	fclose(H);
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	setvbuf(stderr, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	BytecodeModule__start();
	BuildingModule__start();
	if (strcmp(argv[1], "text") == 0) {
		filename *F = Filenames__from_text(T(argv[2]));
		pathname *scratch = Pathnames__from_text(T(argv[3]));
		filename *B = Filenames__in(scratch, T("probe.interb"));
		inter_tree *I = InterTree__new();
		TextualInter__read(I, F);
		PRINT("== text\n");
		TextualInter__write(STDOUT, I, NULL);
		PRINT("== binary\n");
		BinaryInter__write(B, I);
		TEMPORARY_TEXT(path)
		WRITE_TO(path, "%f", B);
		char buffer[4096];
		Str__copy_to_ISO_string(buffer, path, 4096);
		hex_dump(buffer);
		PRINT("== again\n");
		inter_tree *J = InterTree__new();
		BinaryInter__read(J, B);
		TextualInter__write(STDOUT, J, NULL);
	} else if (strcmp(argv[1], "errors") == 0) {
		filename *F = Filenames__from_text(T(argv[2]));
		inter_tree *I = InterTree__new();
		TextualInter__read(I, F);
	} else if (strcmp(argv[1], "kit") == 0) {
		filename *F = Filenames__from_text(T(argv[2]));
		inter_tree *I = InterTree__new();
		BinaryInter__read(I, F);
		text_stream *OUT = Str__new();
		TextualInter__write(OUT, I, NULL);
		FILE *H = fopen(argv[3], "wb");
		LOOP_THROUGH_TEXT(pos, OUT) {
			inchar32_t c = Str__get(pos);
			if (c < 0x80) fputc((int) c, H);
			else if (c < 0x800) { fputc(0xC0 | (c >> 6), H); fputc(0x80 | (c & 0x3f), H); }
			else if (c < 0x10000) { fputc(0xE0 | (c >> 12), H); fputc(0x80 | ((c >> 6) & 0x3f), H); fputc(0x80 | (c & 0x3f), H); }
			else { fputc(0xF0 | (c >> 18), H); fputc(0x80 | ((c >> 12) & 0x3f), H); fputc(0x80 | ((c >> 6) & 0x3f), H); fputc(0x80 | (c & 0x3f), H); }
		}
		fclose(H);
		BinaryInter__write(Filenames__from_text(T(argv[4])), I);
	}
	Foundation__end();
	return 0;
}
