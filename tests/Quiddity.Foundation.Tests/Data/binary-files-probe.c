/* Probe of foundation's binary files, image dimensions, sound durations, shell
 * commands, stopwatch timings, C strings, wide strings and literate-programming
 * paths, compiled against the oracle's inform7 split. Output is tab-separated: a
 * tag, the inputs, then upstream's results. Backslashes, tabs and newlines in
 * fields are escaped. Used by BinaryFilesTests.
 *
 * Regenerate on Linux, from the repository root, after building Data/media with
 * media-gen.py:
 *   cd tests/Quiddity.Foundation.Tests/Data
 *   clang -DSUPPRESS_MAIN -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX \
 *       -std=c11 -Dclock=probe_clock -I../../../oracle/inform7 binary-files-probe.c \
 *       ../../../oracle/inform7/*.c -lm -lpthread -o /tmp/probe
 *   (cd media && /tmp/probe) > binary-files-oracle.tsv
 * The -Dclock option replaces the C library's clock() with the probe's own, so
 * that stopwatch timings are reproducible. */
#include "inform7.h"
#include <dirent.h>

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
void cfield(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); field(S); }
void ufield(unsigned long long v) { char b[32]; snprintf(b, 32, "%llu", v); cfield(b); }
void ifield(long long v) { char b[32]; snprintf(b, 32, "%lld", v); cfield(b); }
text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

static long fake_time = 0;
clock_t probe_clock(void) { return (clock_t) fake_time; }

int mask_every_third(uint64_t L) { return (L % 3 == 0) ? TRUE : FALSE; }

int compare_names(const void *a, const void *b) {
	return strcmp(*(const char **) a, *(const char **) b);
}

void probe_file(const char *name) {
	filename *F = Filenames__from_text(T(name));
	unsigned int w, h, d, b, c, r, t, n;
	FILE *f;

	f = BinaryFiles__open_for_reading(F);
	w = h = 0; int rv = ImageFiles__get_JPEG_dimensions(f, &w, &h); BinaryFiles__close(f);
	WRITE_TO(STDOUT, "jpeg"); cfield(name); ifield(rv); if (rv) { ufield(w); ufield(h); } WRITE_TO(STDOUT, "\n");

	f = BinaryFiles__open_for_reading(F);
	w = h = 0; rv = ImageFiles__get_PNG_dimensions(f, &w, &h); BinaryFiles__close(f);
	WRITE_TO(STDOUT, "png"); cfield(name); ifield(rv); if (rv) { ufield(w); ufield(h); } WRITE_TO(STDOUT, "\n");

	f = BinaryFiles__open_for_reading(F);
	d = b = c = r = 0; rv = SoundFiles__get_AIFF_duration(f, &d, &b, &c, &r); BinaryFiles__close(f);
	WRITE_TO(STDOUT, "aiff"); cfield(name); ifield(rv);
	if (rv) { ufield(d); ufield(b); ufield(c); ufield(r); } WRITE_TO(STDOUT, "\n");

	f = BinaryFiles__open_for_reading(F);
	d = b = c = r = 0; rv = SoundFiles__get_OggVorbis_duration(f, &d, &b, &c, &r); BinaryFiles__close(f);
	WRITE_TO(STDOUT, "ogg"); cfield(name); ifield(rv);
	if (rv) { ufield(d); ufield(b); ufield(c); ufield(r); } WRITE_TO(STDOUT, "\n");

	f = BinaryFiles__open_for_reading(F);
	t = n = 0; rv = SoundFiles__get_MIDI_information(f, &t, &n); BinaryFiles__close(f);
	WRITE_TO(STDOUT, "midi"); cfield(name); ifield(rv); if (rv) { ufield(t); ufield(n); } WRITE_TO(STDOUT, "\n");

	WRITE_TO(STDOUT, "size"); cfield(name); ifield(BinaryFiles__size(F)); WRITE_TO(STDOUT, "\n");

	text_stream *M = Str__new(); BinaryFiles__md5(M, F, NULL);
	WRITE_TO(STDOUT, "md5"); cfield(name); field(M); WRITE_TO(STDOUT, "\n");
	M = Str__new(); BinaryFiles__md5(M, F, mask_every_third);
	WRITE_TO(STDOUT, "md5-masked"); cfield(name); field(M); WRITE_TO(STDOUT, "\n");

	/* The primitive readers, in rotation, until one fails */
	f = BinaryFiles__open_for_reading(F);
	text_stream *R = Str__new();
	for (int i = 0; i < 24; i++) {
		unsigned int v = 0; unsigned long long V = 0; int ok;
		switch (i % 6) {
			case 0: ok = BinaryFiles__read_int8(f, &v); break;
			case 1: ok = BinaryFiles__read_int16(f, &v); break;
			case 2: ok = BinaryFiles__read_int32(f, &v); break;
			case 3: ok = BinaryFiles__read_int64(f, &V); v = 0; break;
			case 4: ok = BinaryFiles__read_variable_length_integer(f, &v); break;
			default: ok = BinaryFiles__read_float80(f, &v); break;
		}
		if (!ok) { WRITE_TO(R, "fail"); break; }
		char b[32];
		if (i % 6 == 3) snprintf(b, 32, "%llu ", V); else snprintf(b, 32, "%u ", v);
		WRITE_TO(R, "%s", b);
	}
	BinaryFiles__close(f);
	WRITE_TO(STDOUT, "read"); cfield(name); field(R); WRITE_TO(STDOUT, "\n");
}

void timing(int depth_total) {
	text_stream *saved = DL;
	DL = Str__new();
	fake_time = 0;
	stopwatch_timer *all = Time__start_stopwatch(NULL, T("everything"));
	stopwatch_timer *a = Time__start_stopwatch(all, T("parsing"));
	fake_time += 230000;
	stopwatch_timer *a1 = Time__start_stopwatch(a, T("lexing"));
	fake_time += 120000;
	Time__stop_stopwatch(a1);
	stopwatch_timer *a2 = Time__start_stopwatch(a, T("breaking"));
	fake_time += 120000;
	Time__stop_stopwatch(a2);
	stopwatch_timer *a3 = Time__start_stopwatch(a, T("alpha"));
	fake_time += 120000;
	Time__stop_stopwatch(a3);
	stopwatch_timer *a4 = Time__start_stopwatch(a, T("tiny"));
	fake_time += 999;
	Time__stop_stopwatch(a4);
	Time__stop_stopwatch(a);
	stopwatch_timer *b = Time__start_stopwatch(all, T("compiling"));
	fake_time += 1500000;
	Time__stop_stopwatch(b);
	Time__resume_stopwatch(a);
	fake_time += 70001;
	int pt = Time__stop_stopwatch(a);
	stopwatch_timer *c = Time__start_stopwatch(all, T("assembling"));
	fake_time += 15;
	Time__stop_stopwatch(c);
	fake_time += 400000;
	int total = Time__stop_stopwatch(all);
	Time__log_timing(all, total * depth_total);
	text_stream *out = DL;
	DL = saved;
	WRITE_TO(STDOUT, "timing"); ifield(depth_total); ifield(total); ifield(pt); field(out); WRITE_TO(STDOUT, "\n");
}

/* Shell__run writes to STDOUT itself, so its output appears between begin and end lines */
void shell_case(const char *what) {
	WRITE_TO(STDOUT, "shell-begin"); cfield(what); WRITE_TO(STDOUT, "\n");
	filename *F = Filenames__from_text(T("dir/It's here.txt"));
	pathname *P = Pathnames__from_text(T("/tmp/a 'b' c"));
	if (strcmp(what, "copy") == 0) Shell__copy(F, P, "-f");
	if (strcmp(what, "rm") == 0) Shell__rm(F);
	if (strcmp(what, "apply") == 0) Shell__apply_S(T("ls -l"), F);
	if (strcmp(what, "redirect") == 0) {
		text_stream *C = Str__new();
		Shell__plain(C, "inform6 ");
		Shell__quote_path(C, P);
		Shell__quote_text(C, T("it's"));
		Shell__redirect(C, F);
		Shell__run(C);
	}
	WRITE_TO(STDOUT, "shell-end\n");
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);

	DIR *dir = opendir(".");
	const char *names[256]; int N = 0;
	struct dirent *e;
	while ((e = readdir(dir)) != NULL)
		if (e->d_name[0] != '.') names[N++] = strdup(e->d_name);
	closedir(dir);
	qsort(names, (size_t) N, sizeof(const char *), compare_names);
	for (int i = 0; i < N; i++) probe_file(names[i]);

	/* Writing and copying */
	filename *W = Filenames__from_text(T("/tmp/probe-write.bin"));
	FILE *f = BinaryFiles__open_for_writing(W);
	unsigned int vals[] = { 0, 1, 0x12345678, 0xFFFFFFFF, 0x80000000, 4096 };
	for (int i = 0; i < 6; i++) BinaryFiles__write_int32(f, vals[i]);
	BinaryFiles__close(f);
	filename *W2 = Filenames__from_text(T("/tmp/probe-copy.bin"));
	int size = BinaryFiles__copy(W, W2, FALSE);
	text_stream *M = Str__new(); BinaryFiles__md5(M, W2, NULL);
	WRITE_TO(STDOUT, "write"); ifield(size); field(M); WRITE_TO(STDOUT, "\n");
	WRITE_TO(STDOUT, "copy-missing");
	ifield(BinaryFiles__copy(Filenames__from_text(T("/nonexistent/x")), W2, TRUE)); WRITE_TO(STDOUT, "\n");
	WRITE_TO(STDOUT, "size-missing"); ifield(BinaryFiles__size(Filenames__from_text(T("/nonexistent/x")))); WRITE_TO(STDOUT, "\n");
	BinaryFiles__delete(W); BinaryFiles__delete(W2);

	/* Byte swapping and rotation */
	unsigned int s32[] = { 0, 0x12345678, 0xFF000001, 0xDEADBEEF };
	for (int i = 0; i < 4; i++) {
		unsigned int v = s32[i]; BinaryFiles__swap_bytes32(&v);
		WRITE_TO(STDOUT, "swap32"); ufield(s32[i]); ufield(v); WRITE_TO(STDOUT, "\n");
	}
	unsigned long long s64[] = { 0ULL, 0x0123456789ABCDEFULL, 0xFF00000000000001ULL };
	for (int i = 0; i < 3; i++) {
		unsigned long long v = s64[i]; BinaryFiles__swap_bytes64(&v);
		WRITE_TO(STDOUT, "swap64"); ufield(s64[i]); ufield(v); WRITE_TO(STDOUT, "\n");
	}
	unsigned int rots[][2] = { {0x80000001, 1}, {0x12345678, 0}, {0x12345678, 32}, {0x12345678, 36}, {0xF0F0F0F0, 31} };
	for (int i = 0; i < 5; i++) {
		WRITE_TO(STDOUT, "rotate"); ufield(rots[i][0]); ufield(rots[i][1]);
		ufield(BinaryFiles__rotate(rots[i][0], rots[i][1])); WRITE_TO(STDOUT, "\n");
	}

	/* Stopwatches */
	timing(1); timing(3);

	/* Shell commands, not run: debugger mode suppresses them */
	debugger_mode = TRUE;
	Shell__verbose();
	shell_case("copy"); shell_case("rm"); shell_case("apply"); shell_case("redirect");

	/* C strings */
	const char *cs[] = { "", "a", "ab", "b", "Succeeded", "succeeded", "\xC3\xA9", "z", 0 };
	for (int i = 0; cs[i]; i++) for (int j = 0; cs[j]; j++) {
		WRITE_TO(STDOUT, "cstrings"); ifield(i); ifield(j);
		ifield(CStrings__eq((char *) cs[i], (char *) cs[j]));
		int k = CStrings__cmp((char *) cs[i], (char *) cs[j]);
		ifield((k > 0) ? 1 : ((k < 0) ? -1 : 0));
		WRITE_TO(STDOUT, "\n");
	}
	WRITE_TO(STDOUT, "cstrings-null"); ifield(CStrings__cmp(NULL, "")); ifield(CStrings__cmp(NULL, "a")); ifield(CStrings__cmp("a", NULL)); WRITE_TO(STDOUT, "\n");
	char iso[] = { 'c', 'a', 'f', (char) 0xE9, ' ', (char) 0xFF, (char) 0x80, 0 };
	char utf[32]; CStrings__transcode_ISO_string_to_UTF8(iso, utf);
	WRITE_TO(STDOUT, "transcode");
	text_stream *U = Str__new(); for (int i = 0; utf[i]; i++) WRITE_TO(U, "%02x", (unsigned char) utf[i]);
	field(U); WRITE_TO(STDOUT, "\n");

	/* Wide strings */
	inchar32_t *ws[] = { U"", U"a", U"ab", U"b", U"\x10000", U"\xFFFF", 0 };
	for (int i = 0; ws[i]; i++) for (int j = 0; ws[j]; j++) {
		WRITE_TO(STDOUT, "wide"); ifield(i); ifield(j); ifield(Wide__cmp(ws[i], ws[j]));
		ifield(Wide__len(ws[i])); WRITE_TO(STDOUT, "\n");
	}
	inchar32_t *nums[] = { U"42", U"  -17x", U"\t\n9", U"- 3", U"", U"abc", U"2147483647", U"2147483648", U"99999999999", U"-0", U"\r5", 0 };
	for (int i = 0; nums[i]; i++) {
		WRITE_TO(STDOUT, "atoi"); ifield(i); ifield(Wide__atoi(nums[i])); WRITE_TO(STDOUT, "\n");
	}

	/* Literate programming paths */
	Pathnames__set_installation_path(Pathnames__from_text(T("/opt/inform/inform7")));
	WRITE_TO(STDOUT, "paths");
	text_stream *X = Str__new(); WRITE_TO(X, "%p", Pathnames__path_to_inweb()); field(X);
	X = Str__new(); WRITE_TO(X, "%p", Pathnames__path_to_inweb_patterns()); field(X);
	X = Str__new(); WRITE_TO(X, "%p", Pathnames__path_to_inweb_materials()); field(X);
	X = Str__new(); WRITE_TO(X, "%p", Pathnames__path_to_LP_resources()); field(X);
	Pathnames__set_path_to_LP_resources(Pathnames__from_text(T("/lp/res")));
	X = Str__new(); WRITE_TO(X, "%p", Pathnames__path_to_LP_resources()); field(X);
	WRITE_TO(STDOUT, "\n");

	Foundation__end();
	return 0;
}
