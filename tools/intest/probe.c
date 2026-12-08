/* The reference for Quiddity.Intest: intest's own Skeins and Differ, compiled from the
   reference build's tangled intest.c (whose main is renamed out of the way), run on
   each comparison of a list. Built and run by tools/intest/capture.sh.

   Each line of the list: ID, MODE, ACTUAL, IDEAL, OUT, DUMP, separated by tabs (see
   tools/intest/corpus.py for the modes). OUT receives what intest prints for the
   comparison: as text, without and with colours, and as HTML, each followed by the
   value returned; and, if DUMP is 1, each skein, node by node. */

#define main intest_main
#include "intest.c"
#undef main

static void Probe_dump(text_stream *OUT, skein *sk) {
	for (int n = 1; sk; sk = sk->down, n++) {
		WRITE("[%d] %k (format %d)\n", n, sk, sk->from_format);
		WRITE("%S", sk->text);
		WRITE("[end]\n");
	}
}

static skein *Probe_read(char *mode, filename *F, int actual) {
	if (strcmp(mode, "glulxe") == 0) return Skeins__from_G_transcript(F, FALSE);
	if (strcmp(mode, "glulxe-cle") == 0) return Skeins__from_G_transcript(F, TRUE);
	if (strcmp(mode, "frotz") == 0) return Skeins__from_Z_transcript(F, FALSE);
	if (strcmp(mode, "frotz-cle") == 0) return Skeins__from_Z_transcript(F, TRUE);
	if (strcmp(mode, "problem") == 0) return Skeins__from_i7_problems(F, FALSE);
	if (strcmp(mode, "problem-cle") == 0) return Skeins__from_i7_problems(F, TRUE);
	if (strcmp(mode, "i6") == 0) return Skeins__from_i6_console_output(F);
	if (strcmp(mode, "skein") == 0) return Skeins__from_I7_skein(F, NULL, actual);
	return Skeins__from_plain_text(F);
}

static void Probe_compare(text_stream *OUT, char *mode, filename *A_file, filename *I_file, int dump) {
	int problems = (strncmp(mode, "problem", 7) == 0);
	int variance = (strcmp(mode, "platform") == 0) || (strcmp(mode, "i6") == 0);
	for (int pass = 0; pass < 3; pass++) {
		skein *A = Probe_read(mode, A_file, TRUE);
		skein *I = Probe_read(mode, I_file, FALSE);
		Differ__set_colour_usage(pass == 1);
		WRITE("--- %s\n", (pass == 0) ? "text" : ((pass == 1) ? "colour" : "html"));
		int rv = Skeins__compare(OUT, A, I, problems, variance, pass == 2);
		WRITE("--- rv %d\n", rv);
		if ((dump) && (pass == 0)) {
			WRITE("--- actual\n"); Probe_dump(OUT, A);
			WRITE("--- ideal\n"); Probe_dump(OUT, I);
		}
		Skeins__dispose_of(A);
		Skeins__dispose_of(I);
	}
}

static void Probe_diff(text_stream *OUT, char *mode, filename *A_file, filename *I_file) {
	text_stream *A = Str__new(), *I = Str__new();
	TextFiles__write_file_contents(A, A_file);
	TextFiles__write_file_contents(I, I_file);
	int variance = (strcmp(mode, "diff-platform") == 0);
	diff_results *DR = Differ__diff(I, A, variance);
	WRITE("--- edits %d\n", LinkedLists__len(DR->edits));
	Differ__set_colour_usage(FALSE);
	WRITE("--- text\n");
	Differ__print_results(OUT, DR, A);
	WRITE("\n--- colour\n");
	Differ__set_colour_usage(TRUE);
	Differ__print_results(OUT, DR, A);
	WRITE("\n--- html\n");
	Differ__print_results_as_HTML(OUT, DR, A);
}

int main(int argc, char **argv) {
	Basics__start(argc, argv);
	FILE *list = fopen(argv[1], "r");
	if (list == NULL) { fprintf(stderr, "probe: no list\n"); return 1; }
	static char line[65536];
	int count = 0;
	while (fgets(line, sizeof(line), list)) {
		line[strcspn(line, "\r\n")] = 0;
		char *field[6]; int n = 0;
		for (char *p = strtok(line, "\t"); p && n < 6; p = strtok(NULL, "\t")) field[n++] = p;
		if (n < 6) continue;
		char *mode = field[1];
		filename *A_file = Filenames__from_text(Str__new_from_ISO_string(field[2]));
		filename *I_file = Filenames__from_text(Str__new_from_ISO_string(field[3]));
		filename *O_file = Filenames__from_text(Str__new_from_ISO_string(field[4]));
		text_stream TO_struct;
		text_stream *OUT = &TO_struct;
		if (STREAM_OPEN_TO_FILE(OUT, O_file, UTF8_ENC) == FALSE) {
			fprintf(stderr, "probe: cannot write %s\n", field[4]); return 1;
		}
		if (strncmp(mode, "skein:", 6) == 0) {
			Skeins__test_i7_skein(OUT, A_file, Str__new_from_ISO_string(mode + 6));
		} else if (strncmp(mode, "diff", 4) == 0) {
			Probe_diff(OUT, mode, A_file, I_file);
		} else if (strcmp(mode, "skein") == 0) {
			Probe_compare(OUT, mode, A_file, A_file, TRUE);
		} else {
			Probe_compare(OUT, mode, A_file, I_file, atoi(field[5]));
		}
		STREAM_CLOSE(OUT);
		count++;
	}
	fclose(list);
	fprintf(stderr, "probe: %d comparisons\n", count);
	return 0;
}
