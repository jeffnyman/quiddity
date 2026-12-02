/* Probe of the words module, Chapters 2 and 3, compiled against the oracle's inter
 * split: inter includes the words module without the higher modules which install
 * callbacks into it (in inform7, the lexicon changes the flags of new vocabulary, and
 * lexer errors go to the problems module). Its output is a transcript which
 * WordsProbeTests reproduces call by call. Regenerate on Linux by compiling this file
 * with oracle/inter/*.c (clang, with the flags in oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN) and
 * running the result, with the path of Data/files as its argument, 2>&1 >
 * words-oracle.txt. */
#include "inter.h"

const char *files_dir = NULL;

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

/* A copy of a narrow string as a wide one, in memory which is never freed. */
inchar32_t *Wd(const char *s) {
	text_stream *S = T(s);
	int L = Str__len(S);
	inchar32_t *p = (inchar32_t *) calloc((size_t) L + 1, sizeof(inchar32_t));
	for (int i=0; i<L; i++) p[i] = Str__get_at(S, i);
	return p;
}

void dump_words(wording W) {
	WRITE_TO(STDOUT, "words %d\n", Wordings__length(W));
	int n = 0;
	LOOP_THROUGH_WORDING(wn, W) {
		vocabulary_entry *ve = Lexer__word(wn);
		WRITE_TO(STDOUT, "%d\t<%+N>\t<%N>\t%02x\t%d\t%d\t%08x\t%d\n", n++, wn, wn,
			Lexer__break_before(wn), Lexer__indentation_level(wn), Lexer__line_of_origin(wn),
			ve->flags, ve->literal_number_value);
	}
}

/* ------------------------------------------------------------------------ */

void vocabulary(void) {
	WRITE_TO(STDOUT, "== vocabulary\n");
	const char *texts[] = { "0", "00", "-", "-5", "-0", "--", "12", "007", "1st", "22nd", "3rd",
		"4th", "11th", "0th", "21ST", "st", "1a", "x1", "twelve", "running", "ing", "sing", "\"hello\"",
		"\"a [b] c\"", "\"]\"", "\"[\"", " i6", "(-x", "(", "(-", "hello", "Hello", "2147483647",
		"2147483648", "99999999999", "1x", "caf\xc3\xa9", "", "|__", "a b", 0 };
	for (int i=0; texts[i]; i++) {
		inchar32_t *p = Wd(texts[i]);
		int h = Vocabulary__hash_code_from_word(p);
		vocabulary_entry *ve = Vocabulary__entry_for_text(p);
		WRITE_TO(STDOUT, "<%w>\thash=%d\tflags=%08x\tval=%d\tordinal=%d\twell=%d\tperhaps=%d\t",
			p, h, ve->flags, ve->literal_number_value, Vocabulary__an_ordinal_number(p),
			Word__well_formed_text_routine(p), Word__perhaps_ill_formed_text_routine(p));
		Vocabulary__log(STDOUT, ve);
		WRITE_TO(STDOUT, "\t%V\t%+V\n", ve, ve);
	}
	vocabulary_entry *a = Vocabulary__entry_for_text(Wd("hello"));
	vocabulary_entry *b = Vocabulary__entry_for_text(Wd("hello"));
	WRITE_TO(STDOUT, "same entry: %d\n", (a == b));
	WRITE_TO(STDOUT, "case sensitive before: %d\n", Vocabulary__used_case_sensitively(a));
	vocabulary_entry *u = Vocabulary__make_case_sensitive(a);
	WRITE_TO(STDOUT, "case sensitive after: %d %d %d same=%d lower=%d\n",
		Vocabulary__used_case_sensitively(a), Vocabulary__used_case_sensitively(u),
		(u == a), (Vocabulary__make_case_sensitive(a) == u), (Vocabulary__get_lower_case_form(u) == a));
	Vocabulary__log(STDOUT, u); WRITE_TO(STDOUT, "\n");
	Vocabulary__log(STDOUT, NULL); WRITE_TO(STDOUT, "\n");
	inchar32_t *partial = Wd("Mister Smith, esq.");
	for (int from=0; from<8; from+=3) {
		vocabulary_entry *pe = Vocabulary__entry_for_partial_text(partial, from, from+6);
		if (pe) WRITE_TO(STDOUT, "partial %d: %V\n", from, pe);
		else WRITE_TO(STDOUT, "partial %d: none\n", from);
	}
	WRITE_TO(STDOUT, "partial blank: %d\n", (Vocabulary__entry_for_partial_text(Wd("   "), 0, 2) == NULL));
}

/* ------------------------------------------------------------------------ */

void feeds(void) {
	WRITE_TO(STDOUT, "== feeds\n");
	const char *texts[] = {
		"The cat sat on the mat.",
		"Numbers 3.14 and 1-2 and a.b and x,y; a/b c / d e/ 2.x x.2 (bracket) {brace} ok? yes! go: done.",
		"say \"Hello [name of player], welcome [if x is 1]in[otherwise]out[end if].\"",
		"\"click [link to `[player], JUMP`]here[end link] to jump\"",
		"Include (- [ Foo; print \"x\"; -) now. Also ( - not.",
		"[A comment [with nesting] here] after",
		"Line one\n\nLine two\n\n\nLine three",
		"\tIndented\n\t\tTwice\n\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\tMany\n  Spaced\nx\ty",
		"\"A string with\n   a line break   \n\n and   spaces\"",
		"---- documentation ---- after",
		"--> <- -> ---- -- |__ | + : ;",
		"12:30 3:45pm 1,000 -7 x-ray",
		0 };
	for (int i=0; texts[i]; i++) {
		WRITE_TO(STDOUT, "-- plain %d\n", i);
		dump_words(Feeds__feed_text(T(texts[i])));
		WRITE_TO(STDOUT, "-- expanding %d\n", i);
		dump_words(Feeds__feed_text_expanding_strings(T(texts[i])));
	}
	WRITE_TO(STDOUT, "-- punctuated\n");
	dump_words(Feeds__feed_text_punctuated(T("a-b c,d (- e -) f.g"), U"-,"));
	WRITE_TO(STDOUT, "-- C string\n");
	dump_words(Feeds__feed_C_string(U"one, two; (three)"));
	WRITE_TO(STDOUT, "-- C string expanding\n");
	dump_words(Feeds__feed_C_string_expanding_strings(U"\"a [b] c\""));
	WRITE_TO(STDOUT, "-- C string slashes\n");
	dump_words(Feeds__feed_C_string_full(U"a/b c/d/e 1/2", FALSE, NULL, TRUE));
	WRITE_TO(STDOUT, "-- C string nonstandard\n");
	dump_words(Feeds__feed_C_string_full(U"a/b c/d (-e-)", FALSE, U"/", FALSE));
	WRITE_TO(STDOUT, "-- empty\n");
	wording E = Feeds__feed_text(T(""));
	WRITE_TO(STDOUT, "empty: %d %d %d\n", Wordings__first_wn(E), Wordings__last_wn(E), Wordings__empty(E));
	WRITE_TO(STDOUT, "-- spliced\n");
	wording S = Feeds__feed_text(T("alpha beta gamma"));
	feed_t id = Feeds__begin();
	Feeds__feed_text(T("one"));
	Feeds__feed_text(T("two three"));
	wording F = Feeds__end(id);
	dump_words(F);
	wording C = Feeds__feed_wording(S);
	dump_words(C);
	WRITE_TO(STDOUT, "copy distinct: %d eq: %d match: %d\n", (Wordings__first_wn(C) != Wordings__first_wn(S)),
		Wordings__eq(C, S), Wordings__match(C, S));
	WRITE_TO(STDOUT, "-- long word\n");
	TEMPORARY_TEXT(L)
	for (int i=0; i<128; i++) PUT_TO(L, 'a' + (i % 26));
	WRITE_TO(L, " \"");
	for (int i=0; i<200; i++) PUT_TO(L, 'A' + (i % 26));
	WRITE_TO(L, "\"");
	dump_words(Feeds__feed_text(L));
	DISCARD_TEXT(L)
}

/* ------------------------------------------------------------------------ */

void files(const char *dir) {
	WRITE_TO(STDOUT, "== files\n");
	const char *names[] = { "crlf.txt", "cr.txt", "lfcr.txt", "bom.txt", "smart.txt", "invalid.txt",
		"tabs.txt", "torn.txt", "torn2.txt", "strings.txt", "i6.txt", "punct.txt", "numbers.txt",
		"empty.txt", "blanklines.txt", "missing.txt", 0 };
	for (int i=0; names[i]; i++) {
		for (int expanding=0; expanding<2; expanding++) {
			TEMPORARY_TEXT(path)
			WRITE_TO(path, "%s/%s", dir, names[i]);
			filename *F = Filenames__from_text(path);
			source_file *sf;
			if (expanding) sf = TextFromFiles__feed_into_lexer_expanding(F, NULL_GENERAL_POINTER);
			else sf = TextFromFiles__feed_into_lexer(F, NULL_GENERAL_POINTER);
			WRITE_TO(STDOUT, "-- file %s expanding=%d\n", names[i], expanding);
			if (sf == NULL) { WRITE_TO(STDOUT, "failed to open\n"); continue; }
			WRITE_TO(STDOUT, "source words %d total %d last %d\n", sf->words_of_source,
				TextFromFiles__total_word_count(sf), TextFromFiles__last_lexed_word(sf) -
				Wordings__first_wn(sf->text_read));
			WRITE_TO(STDOUT, "body <%S>\n", sf->body_text);
			WRITE_TO(STDOUT, "torn <%S>\n", TextFromFiles__torn_off_documentation(sf));
			dump_words(sf->text_read);
			LOOP_THROUGH_WORDING(wn, sf->text_read)
				WRITE_TO(STDOUT, "%d ", TextFromFiles__word_count(wn));
			WRITE_TO(STDOUT, "\n");
			DISCARD_TEXT(path)
		}
	}
	text_stream *probe = T("tabs.txt");
	source_file *found = TextFromFiles__filename_to_source_file(probe);
	WRITE_TO(STDOUT, "found tabs: %d\n", (found != NULL) && (found == TextFromFiles__filename_to_source_file(T("s.txt"))));
	WRITE_TO(STDOUT, "found none: %d\n", (TextFromFiles__filename_to_source_file(T("nothing.txt")) == NULL));
}

/* ------------------------------------------------------------------------ */

void writers(void) {
	WRITE_TO(STDOUT, "== writers\n");
	const char *texts[] = {
		"The (red) box, which is open: \"Hello there.\" {x} ; done",
		"Include (- [ Foo; -) after",
		"\"This is a really very long quoted text which goes on and on well past the tolerance limit of seventy characters.\" end",
		"\"at @ sign ^ caret \\ backslash\" and 'apostrophe'",
		"",
		0 };
	for (int i=0; texts[i]; i++) {
		wording W = Feeds__feed_text(T(texts[i]));
		WRITE_TO(STDOUT, "W <%W>\n-W <%-W>\n+W <%+W>\n<W <%<W>\n~W <%~W>\n", W, W, W, W, W);
		LOOP_THROUGH_WORDING(wn, W)
			WRITE_TO(STDOUT, "[%N|%+N|%~N|%<N]", wn, wn, wn, wn);
		WRITE_TO(STDOUT, "\n");
		text_stream *U = Str__new();
		Streams__enable_XML_escapes(U);
		WRITE_TO(U, "%<W", W);
		Streams__disable_XML_escapes(U);
		WRITE_TO(STDOUT, "xml <%S>\n", U);
	}
	WRITE_TO(STDOUT, "out of range <%N> <%N>\n", -1, lexer_wordcount + 5);
	const char *dict[] = { "/", "a/b", "it's", "x^y", "a~b", "a@b", "o", "abcdefghijklmnopqrstuvwxyzabcdefghijklm", 0 };
	for (int i=0; dict[i]; i++) {
		Word__compile_to_I6_dictionary(STDOUT, Wd(dict[i]), FALSE);
		WRITE_TO(STDOUT, " ");
		Word__compile_to_I6_dictionary(STDOUT, Wd(dict[i]), TRUE);
		WRITE_TO(STDOUT, "\n");
	}
}

/* ------------------------------------------------------------------------ */

void wordings(void) {
	WRITE_TO(STDOUT, "== wordings\n");
	wording A = Feeds__feed_text(T("The Big cat (in a box), with {brace} and \"Quoted\" text"));
	wording B = Feeds__feed_text(T("the big CAT (in a box), with {brace} and \"quoted\" text"));
	wording Q = Feeds__feed_text(T("the big CAT (in a box), with {brace} and \"Quoted\" text"));
	wording P = Feeds__feed_text(T("(a (b) c)"));
	wording M = Feeds__feed_text(T("(a b) (c)"));
	wording U = Feeds__feed_text(T("a ) b ( c"));
	wording N = Feeds__feed_text(T("one, (two, three), four"));
	wording O = Feeds__feed_text(T("one (two, three) four"));
	wording X = Feeds__feed_text(T("The big"));
	wording Y = Feeds__feed_text(T("The bigger"));
	WRITE_TO(STDOUT, "match %d %d %d\n", Wordings__match(A, B), Wordings__match_cs(A, B), Wordings__match_cs(B, B));
	WRITE_TO(STDOUT, "perhaps quoted %d %d\n", Wordings__match_perhaps_quoted(A, B), Wordings__match_perhaps_quoted(A, Q));
	WRITE_TO(STDOUT, "starts %d %d %d\n", Wordings__starts_with(A, X), Wordings__starts_with(X, A), Wordings__starts_with(A, Y));
	WRITE_TO(STDOUT, "strcmp %d %d %d %d %d %d\n", Wordings__strcmp(A, B), Wordings__strcmp(X, Y), Wordings__strcmp(Y, X),
		Wordings__strcmp(X, A), Wordings__strcmp(EMPTY_WORDING, X), Wordings__strcmp(X, EMPTY_WORDING));
	WRITE_TO(STDOUT, "strcmp empty %d\n", Wordings__strcmp(EMPTY_WORDING, EMPTY_WORDING));
	wording all[] = { A, P, M, U, N, O, X };
	for (int i=0; i<7; i++) {
		wording W = all[i];
		WRITE_TO(STDOUT, "<%W> len %d phrasual %d paired %d mismatched %d comma %d formatted %d %d\n",
			W, Wordings__length(W), Wordings__phrasual_length(W), Wordings__paired_brackets(W),
			Wordings__mismatched_brackets(W), Wordings__top_level_comma(W),
			Wordings__last_word_of_formatted_text(W, FALSE) - Wordings__first_wn(W),
			Wordings__last_word_of_formatted_text(W, TRUE) - Wordings__first_wn(W));
	}
	wording F = Feeds__feed_text(T("Title line\n\tTabbed text\nNext line\ttab"));
	WRITE_TO(STDOUT, "formatted %d %d\n", Wordings__last_word_of_formatted_text(F, FALSE) - Wordings__first_wn(F),
		Wordings__last_word_of_formatted_text(F, TRUE) - Wordings__first_wn(F));
	wording F2 = Feeds__feed_text(T("Title text\ttab"));
	WRITE_TO(STDOUT, "formatted2 %d %d\n", Wordings__last_word_of_formatted_text(F2, FALSE) - Wordings__first_wn(F2),
		Wordings__last_word_of_formatted_text(F2, TRUE) - Wordings__first_wn(F2));
	int a = Wordings__first_wn(A);
	wording parts[] = {
		Wordings__new(a+1, a+3), Wordings__one_word(a+2), Wordings__up_to(A, a+2), Wordings__from(A, a+4),
		Wordings__truncate(A, 3), Wordings__first_word(A), Wordings__last_word(A), Wordings__trim_first_word(A),
		Wordings__trim_last_word(A), Wordings__trim_both_ends(A), Wordings__trim_both_ends(Wordings__new(a, a+1)),
		Wordings__trim_first_word(Wordings__one_word(a)), Wordings__union(Wordings__new(a+5, a+6), Wordings__new(a+1, a+2)),
		Wordings__union(EMPTY_WORDING, Wordings__one_word(a)), Wordings__up_to(EMPTY_WORDING, 5),
		Wordings__first_word(EMPTY_WORDING) };
	for (int i=0; i<16; i++) {
		wording W = parts[i];
		WRITE_TO(STDOUT, "part %d: %d %d len %d empty %d <%W>\n", i,
			(Wordings__first_wn(W) < 0)?-1:(Wordings__first_wn(W) - a),
			(Wordings__last_wn(W) < 0)?-1:(Wordings__last_wn(W) - a),
			Wordings__length(W), Wordings__empty(W), W);
	}
	WRITE_TO(STDOUT, "within %d %d %d delta %d\n", Wordings__within(Wordings__new(a+1, a+2), A),
		Wordings__within(A, Wordings__new(a+1, a+2)), Wordings__within(EMPTY_WORDING, A),
		Wordings__delta(Wordings__new(a+4, a+5), A));
}

/* ------------------------------------------------------------------------ */

void assemblages(void) {
	WRITE_TO(STDOUT, "== assemblages\n");
	wording W = Feeds__feed_text(T("the Old Curiosity shop"));
	word_assemblage wa = WordAssemblages__from_wording(W);
	word_assemblage one = WordAssemblages__lit_1(Lexer__word(Wordings__first_wn(W)));
	word_assemblage none = WordAssemblages__lit_0();
	word_assemblage j = WordAssemblages__join(one, wa);
	WRITE_TO(STDOUT, "A <%A> <%A> <%A> <%A> <%A>\n", &wa, &one, &none, &j, NULL);
	WordAssemblages__log(STDOUT, &j); WRITE_TO(STDOUT, "|");
	WordAssemblages__log(STDOUT, NULL); WRITE_TO(STDOUT, "|");
	WordAssemblages__index(STDOUT, &j); WRITE_TO(STDOUT, "|\n");
	WRITE_TO(STDOUT, "len %d %d %d longer %d %d nonempty %d %d empty %d %d\n",
		WordAssemblages__length(&wa), WordAssemblages__length(&none), WordAssemblages__length(NULL),
		WordAssemblages__longer(&wa, &one), WordAssemblages__longer(&none, &j),
		WordAssemblages__nonempty(wa), WordAssemblages__nonempty(none),
		WordAssemblages__empty(wa), WordAssemblages__empty(none));
	WRITE_TO(STDOUT, "first %V last %V\n", WordAssemblages__first_word(&wa), WordAssemblages__last_word(&wa));
	WRITE_TO(STDOUT, "eq %d %d %d cmp %d %d\n", WordAssemblages__eq(&wa, &wa), WordAssemblages__eq(&wa, &one),
		WordAssemblages__eq(&none, &none), WordAssemblages__compare_with_wording(&wa, W),
		WordAssemblages__compare_with_wording(&one, W));
	vocabulary_entry *h = WordAssemblages__hyphenated(&wa);
	WRITE_TO(STDOUT, "hyphenated %V %+V flags %08x\n", h, h, h->flags);
	wording TW = WordAssemblages__to_wording(&j);
	WRITE_TO(STDOUT, "to wording <%W> len %d\n", TW, Wordings__length(TW));
	wording TE = WordAssemblages__to_wording(&none);
	WRITE_TO(STDOUT, "to wording empty %d\n", Wordings__empty(TE));
	word_assemblage t = j;
	WordAssemblages__truncate(&t, 2);
	WRITE_TO(STDOUT, "truncate <%A> orig <%A>\n", &t, &j);
	t = j;
	WordAssemblages__truncate(&t, 9);
	WRITE_TO(STDOUT, "truncate big <%A>\n", &t);
	t = j;
	WordAssemblages__truncate_to(&t, 2);
	WRITE_TO(STDOUT, "truncate to <%A>\n", &t);
	wording S = Feeds__feed_text(T("the old curiosity shop is closed"));
	wording S2 = Feeds__feed_text(T("The Old curiosity shop"));
	wording S3 = Feeds__feed_text(T("the old"));
	WRITE_TO(STDOUT, "initial %d %d %d %d\n",
		WordAssemblages__parse_as_strictly_initial_text(S, &wa) - Wordings__first_wn(S),
		WordAssemblages__parse_as_strictly_initial_text(S2, &wa) - Wordings__first_wn(S2),
		WordAssemblages__parse_as_weakly_initial_text(S, &wa, EMPTY_WORDING, FALSE, FALSE),
		WordAssemblages__parse_as_weakly_initial_text(S3, &wa, EMPTY_WORDING, TRUE, TRUE));
	wording S4 = Feeds__feed_text(T("the Old Curiosity shop"));
	WRITE_TO(STDOUT, "fill %d %d uuc %d\n",
		WordAssemblages__parse_as_weakly_initial_text(S4, &wa, EMPTY_WORDING, TRUE, FALSE),
		WordAssemblages__parse_as_weakly_initial_text(S4, &wa, EMPTY_WORDING, TRUE, TRUE) - Wordings__first_wn(S4),
		WordAssemblages__parse_as_weakly_initial_text(S4, &wa, EMPTY_WORDING, FALSE, TRUE));
	word_assemblage pb = WordAssemblages__join(WordAssemblages__lit_1(Vocabulary__entry_for_text(U"open")),
		WordAssemblages__join(WordAssemblages__lit_1(PARBREAK_V), WordAssemblages__lit_1(Vocabulary__entry_for_text(U"now"))));
	wording S5 = Feeds__feed_text(T("open the box now please"));
	wording SB = Feeds__feed_text(T("the box"));
	WRITE_TO(STDOUT, "with S %d\n", WordAssemblages__parse_as_weakly_initial_text(S5, &pb, SB, TRUE, FALSE) - Wordings__first_wn(S5));
	int s5 = Wordings__first_wn(S5);
	WRITE_TO(STDOUT, "is at %d %d %d\n", WordAssemblages__is_at(&pb, s5, s5+4),
		WordAssemblages__is_at(&one, Wordings__first_wn(S), Wordings__first_wn(S)),
		WordAssemblages__is_at(&wa, Wordings__first_wn(S), Wordings__first_wn(S)+2));
	vocabulary_entry **array; int len;
	WordAssemblages__as_array(&j, &array, &len);
	WRITE_TO(STDOUT, "array %d %V\n", len, array[len-1]);
	word_assemblage ten = WordAssemblages__from_wording(Feeds__feed_text(T("a b c d e f g h i j")));
	WRITE_TO(STDOUT, "ten hyphenated null %d\n", (WordAssemblages__hyphenated(&ten) == NULL));
}

/* ------------------------------------------------------------------------ */

void numbered(void) {
	WRITE_TO(STDOUT, "== numbered words\n");
	wording W = Feeds__feed_text(T("Alpha Beta. Gamma: Delta \"Quote.\" Echo \"Ask?\" Foxtrot \"Out.)\" Golf \"Done!'\" Hotel \"plain\" India 'single' 'left right' x"));
	LOOP_THROUGH_WORDING(wn, W)
		WRITE_TO(STDOUT, "%+N uuc %d sq %d end %d strcmp %d %d\n", wn, Word__unexpectedly_upper_case(wn),
			Word__singly_quoted(wn), Word__text_ending_sentence(wn),
			Word__compare_by_strcmp(wn, U"alpha"), Word__compare_raw_by_strcmp(wn, U"Alpha"));
	wording D = Feeds__feed_text(T("\"  Some quoted text  \" \"\" \"x\" plain \"[sub]\""));
	LOOP_THROUGH_WORDING(wn, D) {
		Word__dequote(wn);
		WRITE_TO(STDOUT, "dequoted <%N> raw <%+N> flags %08x\n", wn, wn, Lexer__word(wn)->flags);
	}
	wording C = Feeds__feed_text(T("Fish"));
	Vocabulary__change_text_of_word(Wordings__first_wn(C), U"changed");
	WRITE_TO(STDOUT, "changed <%N> <%+N> %V\n", Wordings__first_wn(C), Wordings__first_wn(C), Lexer__word(Wordings__first_wn(C)));
	WRITE_TO(STDOUT, "disjunction %08x\n", Vocabulary__disjunction_of_flags(Feeds__feed_text(T("12 running \"t\" x"))));
}

/* ------------------------------------------------------------------------ */

void identifiers(void) {
	WRITE_TO(STDOUT, "== identifiers\n");
	const char *ids[] = { "", "x", "_x", "9x", "x9", "a-b", "abcdefghijklmnopqrstuvwxyz01234",
		"abcdefghijklmnopqrstuvwxyz012345", "caf\xc3\xa9", 0 };
	for (int i=0; ids[i]; i++) WRITE_TO(STDOUT, "valid <%s> %d\n", ids[i], Identifiers__valid(Wd(ids[i])));
	TEMPORARY_TEXT(id)
	Identifiers__compose(id, 'K', 17, Feeds__feed_text(T("the big red ball")));
	WRITE_TO(STDOUT, "compose <%S>\n", id);
	Identifiers__compose(id, 'I', 3, Feeds__feed_text(T("a very long name indeed which goes on and on and on")));
	WRITE_TO(STDOUT, "compose <%S>\n", id);
	Identifiers__compose(id, 'V', 0, EMPTY_WORDING);
	WRITE_TO(STDOUT, "compose <%S>\n", id);
	Identifiers__compose(id, 'X', 42, Feeds__feed_text(T("supercalifragilisticexpialidociousness word, \"quoted\" (x)")));
	WRITE_TO(STDOUT, "compose <%S>\n", id);
	TEMPORARY_TEXT(prefix)
	WRITE_TO(prefix, "pre-fix");
	Identifiers__compose_numberless(id, prefix, Feeds__feed_text(T("caf\xc3\xa9 au lait")));
	WRITE_TO(STDOUT, "numberless <%S>\n", id);
	Identifiers__compose_numberless(id, prefix, EMPTY_WORDING);
	WRITE_TO(STDOUT, "numberless <%S>\n", id);
	DISCARD_TEXT(prefix)
	DISCARD_TEXT(id)
}

/* ------------------------------------------------------------------------ */

void errors(void) {
	WRITE_TO(STDOUT, "== errors\n");
	TEMPORARY_TEXT(L)
	for (int i=0; i<130; i++) PUT_TO(L, 'a' + (i % 26));
	WRITE_TO(L, " ok");
	dump_words(Feeds__feed_text(L));
	Str__clear(L);
	WRITE_TO(L, "say \"");
	for (int i=0; i<8200; i++) PUT_TO(L, 'A' + (i % 26));
	WRITE_TO(L, "\" ok");
	wording W = Feeds__feed_text(L);
	WRITE_TO(STDOUT, "long string %d words, length %d\n", Wordings__length(W),
		Wide__len(Lexer__word_text(Wordings__first_wn(W)+1)));
	Str__clear(L);
	WRITE_TO(L, "Include (- ");
	for (int i=0; i<200010; i++) PUT_TO(L, 'a' + (i % 26));
	WRITE_TO(L, " -) ok");
	W = Feeds__feed_text(L);
	WRITE_TO(STDOUT, "long I6 %d words, length %d\n", Wordings__length(W),
		Wide__len(Lexer__word_text(Wordings__first_wn(W)+1)));
	DISCARD_TEXT(L)
	dump_words(Feeds__feed_text(T("unterminated \"string")));
	dump_words(Feeds__feed_text(T("unterminated [comment")));
	dump_words(Feeds__feed_text(T("unterminated (- inclusion")));
	for (int i=0; i<30; i++) Feeds__feed_text(T("filler"));
	dump_words(Feeds__feed_text(T("late \"string")));
	Lexer__lexer_problem_handler(STRING_NEVER_ENDS_LEXERERROR, T("the description"), NULL);
	Lexer__lexer_problem_handler(WORD_TOO_LONG_LEXERERROR, NULL, U"xyzzy");
	TEMPORARY_TEXT(path)
	WRITE_TO(path, "%s/unterminated.txt", files_dir);
	source_file *sf = TextFromFiles__feed_into_lexer(Filenames__from_text(path), NULL_GENERAL_POINTER);
	dump_words(sf->text_read);
	DISCARD_TEXT(path)
}

/* Enough text to need a second workspace chunk part-way through a word, and to
   enlarge the word array. */
void volume(void) {
	WRITE_TO(STDOUT, "== volume\n");
	TEMPORARY_TEXT(V)
	for (int i=0; i<90000; i++) WRITE_TO(V, "Word%d ", (i*7919) % 100003);
	wording W = Feeds__feed_text(V);
	DISCARD_TEXT(V)
	WRITE_TO(STDOUT, "volume %d words\n", Wordings__length(W));
	for (int i=0; i<Wordings__length(W); i += 997)
		WRITE_TO(STDOUT, "%d: %N %+N %08x\n", i, Wordings__first_wn(W)+i, Wordings__first_wn(W)+i,
			Lexer__word(Wordings__first_wn(W)+i)->flags);
	int bad = 0;
	for (int i=0; i<Wordings__length(W); i++) {
		TEMPORARY_TEXT(E)
		WRITE_TO(E, "word%d", (i*7919) % 100003);
		TEMPORARY_TEXT(A)
		WRITE_TO(A, "%N", Wordings__first_wn(W)+i);
		if (Str__ne(E, A)) bad++;
		DISCARD_TEXT(A)
		DISCARD_TEXT(E)
	}
	WRITE_TO(STDOUT, "mismatches %d\n", bad);
	dump_words(Feeds__feed_text(T("after the volume")));
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	files_dir = argv[1];
	WordsModule__start();
	vocabulary();
	feeds();
	files(argv[1]);
	writers();
	wordings();
	assemblages();
	numbered();
	identifiers();
	errors();
	volume();
	Foundation__end();
	return 0;
}
