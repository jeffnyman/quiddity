/* Probe of the syntax module, compiled together with the tangled C of upstream's
 * syntax-test tool, which includes the syntax module with no higher module
 * installing callbacks into it, exactly as the port runs without hooks. Its output is
 * a transcript which SyntaxProbeTests reproduces call by call.
 *
 * Regenerate on Linux, from the reference build's services/syntax-test/Tangled:
 *   clang -std=c11 -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX -w \
 *     -I. -o /tmp/syntax-probe <this file> -lm -pthread
 *   for m in api fail1 ... fail9 fail10; do /tmp/syntax-probe $m Syntax.preform > syntax-$m.txt 2>&1; done
 * (the file includes syntax-test.c with its main renamed). */
#define main syntax_test_main
#include "syntax-test.c"
#undef main

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

wording Feed(const char *s) { return Feeds__feed_text(T(s)); }

parse_node *N(node_type_t t, const char *s) { return Node__new_with_words(t, Feed(s)); }

void LogTree(parse_node *pn) { Node__log_tree(DL, pn); }

/* ------------------------------------------------------------------------ */

void node_types(void) {
	WRITE_TO(STDOUT, "== node types\n");
	LOOP_OVER_ENUMERATED_NTS(t) {
		WRITE_TO(STDOUT, "%08x $N %S cat=%d top=%d flags=%d%d%d%d enum=%d sentence=%d visitable=%d\n",
			t, t, NodeType__get_name(t), NodeType__category(t), NodeType__is_top_level(t),
			NodeType__has_flag(t, DONT_VISIT_NFLAG), NodeType__has_flag(t, TABBED_NFLAG),
			NodeType__has_flag(t, PHRASAL_NFLAG), NodeType__has_flag(t, ASSERT_NFLAG),
			NodeType__is_enumerated(t), NodeType__is_sentence(t), SyntaxTree__visitable(t));
	}
	node_type_t others[] = { 0, 0x10, 0x7fffffff, ENUMERATED_NT_BASE + 17, 0xffffffff };
	for (int i=0; i<5; i++)
		WRITE_TO(STDOUT, "%08x $N %S cat=%d enum=%d\n", others[i], others[i],
			NodeType__get_name(others[i]), NodeType__category(others[i]),
			NodeType__is_enumerated(others[i]));
	WRITE_TO(STDOUT, "parentage:\n");
	LOOP_OVER_ENUMERATED_NTS(p) {
		WRITE_TO(STDOUT, "%2d:", p - ENUMERATED_NT_BASE);
		LOOP_OVER_ENUMERATED_NTS(c) WRITE_TO(STDOUT, "%d", NodeType__parentage_allowed(p, c));
		WRITE_TO(STDOUT, " %d", NodeType__parentage_allowed(p, 0x10));
		WRITE_TO(STDOUT, "\n");
	}
	WRITE_TO(STDOUT, "annotations allowed:\n");
	LOOP_OVER_ENUMERATED_NTS(t) {
		WRITE_TO(STDOUT, "%2d:", t - ENUMERATED_NT_BASE);
		for (int a=1; a<=MAX_ANNOT_NUMBER; a++) WRITE_TO(STDOUT, "%d", Annotations__is_allowed(t, a));
		WRITE_TO(STDOUT, "\n");
	}
	WRITE_TO(STDOUT, "meaning code allowed: %d\n", Annotations__is_allowed(0x10, 1));
}

void annotations(void) {
	WRITE_TO(STDOUT, "== annotations\n");
	parse_node *h = N(HEADING_NT, "Chapter 1 - The Start");
	LOG("$P\n", h);
	Annotations__write_int(h, implied_heading_ANNOT, 1);
	Annotations__write_int(h, heading_level_ANNOT, 3);
	Annotations__write_int(h, suppress_heading_dependencies_ANNOT, 0);
	LOG("$P\n", h);
	Annotations__write_int(h, implied_heading_ANNOT, 0);
	Annotations__write_int(h, suppress_heading_dependencies_ANNOT, 7);
	Annotations__write_int(h, heading_level_ANNOT, -1);
	LOG("$P\n", h);
	WRITE_TO(STDOUT, "has: %d %d %d read: %d %d %d\n",
		Annotations__node_has(h, heading_level_ANNOT), Annotations__node_has(h, language_element_ANNOT),
		Annotations__node_has(NULL, heading_level_ANNOT), Annotations__read_int(h, suppress_heading_dependencies_ANNOT),
		Annotations__read_int(h, language_element_ANNOT), Annotations__read_int(NULL, heading_level_ANNOT));
	WRITE_TO(STDOUT, "object: %d\n", (Annotations__read_object(h, heading_level_ANNOT).pointer_to_data == NULL));

	parse_node *c = N(DIALOGUE_CUE_NT, "( This is the cue . )");
	wording D = Feed("the long dark night");
	Annotations__write_int(c, dialogue_level_ANNOT, 2);
	Annotations__write_int(c, dialogue_during_text_w2_ANNOT, Wordings__last_wn(D));
	LOG("$P\n", c);
	Annotations__write_int(c, dialogue_during_text_w1_ANNOT, Wordings__first_wn(D));
	LOG("$P\n", c);
	Annotations__write_int(c, dialogue_during_text_w2_ANNOT, Wordings__first_wn(D) - 1);
	LOG("$P\n", c);
	Annotations__write_int(c, dialogue_level_ANNOT, -3);
	LOG("$P\n", c);

	parse_node *s = N(SENTENCE_NT, "Use American dialect");
	Annotations__write_int(s, language_element_ANNOT, 1);
	LOG("$P %P|\n", s, s);
	Annotations__write_int(s, language_element_ANNOT, 0);
	LOG("$P\n", s);

	/* changing type clears annotations no longer valid */
	parse_node *x = N(HEADING_NT, "Section 4");
	Annotations__write_int(x, heading_level_ANNOT, 5);
	Annotations__write_int(x, implied_heading_ANNOT, 1);
	Node__set_type(x, DIALOGUE_CUE_NT);
	LOG("$P\n", x);
	Annotations__write_int(x, dialogue_level_ANNOT, 1);
	Annotations__write_int(x, dialogue_during_text_w1_ANNOT, Wordings__first_wn(D));
	Annotations__write_int(x, dialogue_during_text_w2_ANNOT, Wordings__last_wn(D));
	Node__set_type(x, DIALOGUE_LINE_NT);
	LOG("$P\n", x);
	Node__set_type(x, DIALOGUE_CHOICE_NT);
	LOG("$P\n", x);
	Annotations__write_int(x, dialogue_during_text_w2_ANNOT, Wordings__last_wn(D));
	Annotations__write_int(x, heading_level_ANNOT, 2);
	Annotations__write_int(x, dialogue_level_ANNOT, 4);
	Node__set_type(x, DIALOGUE_LINE_NT);
	LOG("$P\n", x);
	Node__set_type_and_clear_annotations(x, HEADING_NT);
	LOG("$P\n", x);
	Annotations__write_int(x, heading_level_ANNOT, 1);
	Node__set_type(x, 0x10);
	LOG("$P\n", x);
}

void nodes(void) {
	WRITE_TO(STDOUT, "== nodes\n");
	parse_node *a = N(SENTENCE_NT, "The Garden is a room");
	parse_node *b = N(SENTENCE_NT, "The Shed is east of the Garden");
	parse_node *c = Node__new(UNKNOWN_NT);
	LOG("$P|$P|$P|$P\n", a, b, c, NULL);
	WRITE_TO(STDOUT, "text: %W|%W|%d %d\n", Node__get_text(a), Node__get_text(NULL),
		Wordings__first_wn(Node__get_text(c)), Wordings__last_wn(Node__get_text(c)));
	WRITE_TO(STDOUT, "type: $N $N is=%d %d %d\n", Node__get_type(a), Node__get_type(NULL),
		Node__is(a, SENTENCE_NT), Node__is(a, UNKNOWN_NT), Node__is(NULL, SENTENCE_NT));
	WRITE_TO(STDOUT, "compose: %d %d\n", (Node__compose(NULL, b) == b), (Node__compose(a, b) == a));
	WRITE_TO(STDOUT, "next: %d\n", (a->next == b));

	/* a long text is truncated to 60 characters */
	parse_node *l = N(SENTENCE_NT,
		"Instead of doing something other than looking, examining or taking inventory when the "
		"player is in the Dark Room, say \"It is too dark.\"");
	LOG("$P\n", l);

	parse_node *h = N(HEADING_NT, "Part 2 - Elsewhere");
	Annotations__write_int(h, heading_level_ANNOT, 3);
	h->down = a; a->next = b; b->next = NULL;
	parse_node *d = N(DIALOGUE_LINE_NT, "James : \" Hello ! \"");
	b->down = d;
	WRITE_TO(STDOUT, "children: %d %d %d %d\n", Node__no_children(h), Node__no_children(a),
		Node__no_children(b), Node__no_children(NULL));
	WRITE_TO(STDOUT, "edges: %d %d %d %d %d %d\n", Node__left_edge_of(h), Node__right_edge_of(h),
		Node__left_edge_of(c), Node__right_edge_of(c), Node__left_edge_of(b), Node__right_edge_of(b));
	parse_node *e = Node__new(HEADING_NT);
	e->down = c;
	WRITE_TO(STDOUT, "empty edges: %d %d\n", Node__left_edge_of(e), Node__right_edge_of(e));
	WRITE_TO(STDOUT, "contains: %d %d %d %d\n", Node__contains(h, d), Node__contains(h, l),
		Node__contains(a, b), Node__contains(d, d));

	/* copies */
	parse_node *dup = Node__duplicate(h);
	WRITE_TO(STDOUT, "dup: %d %d %d ids %d %d\n", (dup->down == a), (dup->annotations != h->annotations),
		Annotations__read_int(dup, heading_level_ANNOT), (dup->allocation_id != h->allocation_id),
		(dup->allocation_id > h->allocation_id));
	Annotations__write_int(dup, heading_level_ANNOT, 1);
	LOG("$P / $P\n", h, dup);
	parse_node *in_place = N(SENTENCE_NT, "In place");
	in_place->next = l;
	Node__copy_in_place(in_place, b);
	LOG("in place: $P next=%d down=%d\n", in_place, (in_place->next == l), (in_place->down == NULL));
	parse_node *deep = Node__new(INVALID_NT);
	Node__copy_subtree(h, deep, 0);
	h->next = l;
	LOG("deep:\n$T", deep);
	parse_node *deep1 = Node__new(INVALID_NT);
	Node__copy_subtree(h, deep1, 1);
	LOG("deep1:\n$m", deep1);
	WRITE_TO(STDOUT, "deep separate: %d %d\n", (deep->down != h->down), (deep->down->down != b->down));
	h->next = NULL;

	parse_node *s = N(SENTENCE_NT, "Scored");
	Node__set_score(s, 7);
	WRITE_TO(STDOUT, "score: %d\n", Node__get_score(s));
}

void readings(void) {
	WRITE_TO(STDOUT, "== readings\n");
	wording W = Feed("orange");
	parse_node *fruit = Node__new_with_words(SENTENCE_NT, W);
	parse_node *colour = Node__new_with_words(UNKNOWN_NT, W);
	parse_node *adj = Node__new_with_words(DIALOGUE_CLAUSE_NT, W);
	parse_node *noun = Node__new_with_words(HEADING_NT, W);
	parse_node *r = SyntaxTree__add_reading(NULL, fruit, W);
	WRITE_TO(STDOUT, "first: %d\n", (r == fruit));
	r = SyntaxTree__add_reading(r, colour, W);
	WRITE_TO(STDOUT, "unknown ignored: %d\n", (r == fruit));
	r = SyntaxTree__add_reading(r, adj, W);
	LOG("$m", r);
	r = SyntaxTree__add_reading(r, noun, W);
	LOG("$m", r);
	parse_node *a2 = SyntaxTree__add_reading(NULL, Node__new_with_words(SENTENCE_NT, W), W);
	a2 = SyntaxTree__add_reading(a2, Node__new_with_words(INCLUDE_NT, W), W);
	r = SyntaxTree__add_reading(r, a2, W);
	Node__set_score(fruit, 3);
	Node__set_score(noun, -2);
	LOG("$m", r);
	LOG("$P\n", r->down);
	LOG("$T", r);

	parse_node *root = Node__new(ROOT_NT);
	parse_node *x = N(SENTENCE_NT, "first alternative");
	WRITE_TO(STDOUT, "graft alt: %d\n", (SyntaxTree__graft_alternative(x, root) == NULL));
	WRITE_TO(STDOUT, "graft alt: %d\n", (SyntaxTree__graft_alternative(N(SENTENCE_NT, "second"), root) == x));
	WRITE_TO(STDOUT, "graft alt: %d\n", (SyntaxTree__graft_alternative(N(SENTENCE_NT, "third"), root) == x->next_alternative));
	parse_node *p;
	LOOP_THROUGH_ALTERNATIVES(p, root->down) LOG("alt $P\n", p);
	LOG("$m", root);
}

parse_node_tree *build_tree(void) {
	parse_node_tree *T = SyntaxTree__new();
	parse_node *h0 = N(HEADING_NT, "source text");
	Annotations__write_int(h0, heading_level_ANNOT, 0);
	SyntaxTree__graft_sentence(T, h0);
	SyntaxTree__graft_sentence(T, N(SENTENCE_NT, "Alpha is a room"));
	parse_node *h1 = N(HEADING_NT, "Part One");
	Annotations__write_int(h1, heading_level_ANNOT, 3);
	SyntaxTree__graft_sentence(T, h1);
	SyntaxTree__graft_sentence(T, N(SENTENCE_NT, "Beta is a room"));
	parse_node *h2 = N(HEADING_NT, "Chapter One");
	Annotations__write_int(h2, heading_level_ANNOT, 4);
	SyntaxTree__graft_sentence(T, h2);
	SyntaxTree__graft_sentence(T, N(BEGINHERE_NT, "Gamma begins here"));
	SyntaxTree__graft_sentence(T, N(SENTENCE_NT, "Gamma is a room"));
	SyntaxTree__graft_sentence(T, N(ENDHERE_NT, "Gamma ends here"));
	parse_node *h3 = N(HEADING_NT, "Part Two");
	Annotations__write_int(h3, heading_level_ANNOT, 3);
	SyntaxTree__graft_sentence(T, h3);
	parse_node *amb = N(AMBIGUITY_NT, "Delta");
	SyntaxTree__graft_sentence(T, amb);
	SyntaxTree__graft(T, N(SENTENCE_NT, "Delta one"), amb);
	SyntaxTree__graft_alternative(N(SENTENCE_NT, "Delta two"), amb);
	parse_node *inc = N(INCLUSION_NT, "Included");
	SyntaxTree__graft_sentence(T, inc);
	SyntaxTree__graft(T, N(SENTENCE_NT, "Epsilon is a room"), inc);
	parse_node *h4 = N(HEADING_NT, "Volume Two");
	Annotations__write_int(h4, heading_level_ANNOT, 1);
	SyntaxTree__graft_sentence(T, h4);
	SyntaxTree__graft_sentence(T, N(SENTENCE_NT, "Zeta is a room"));
	parse_node *h5 = N(HEADING_NT, "Unlevelled");
	SyntaxTree__graft_sentence(T, h5);
	SyntaxTree__graft_sentence(T, N(SENTENCE_NT, "Eta is a room"));
	parse_node *h6 = N(HEADING_NT, "Second source");
	Annotations__write_int(h6, heading_level_ANNOT, 0);
	SyntaxTree__graft_sentence(T, h6);
	SyntaxTree__graft_sentence(T, N(SENTENCE_NT, "Theta is a room"));
	return T;
}

void v_plain(parse_node *p) { LOG("visit $P\n", p); }
void v_text(text_stream *OUT, parse_node *p) { WRITE("text %W\n", Node__get_text(p)); }
void v_intp(parse_node *p, int *X) { (*X) += Wordings__length(Node__get_text(p)); }
void v_intp_intp(parse_node *p, int *X, int *Y) { (*X)++; if (Node__is(p, HEADING_NT)) (*Y)++; }
void v_nodep(parse_node *p, parse_node **X) { if (Node__is(p, SENTENCE_NT)) *X = p; }
void v_headingwise(parse_node_tree *T, parse_node *p, parse_node *h0, int *N) {
	(*N)++;
	LOG("%d: $P under $P\n", *N, p, h0);
}
int v_find(parse_node *p, parse_node *from, parse_node **X) {
	LOG("considering $P from $P\n", p, from);
	if ((Node__is(p, SENTENCE_NT)) && (Wordings__length(Node__get_text(p)) == 2)) { *X = p; return TRUE; }
	return FALSE;
}
int v_find_never(parse_node *p, parse_node *from, parse_node **X) { return FALSE; }
void v_ip(parse_node *p, void **X) { int *n = (int *) *X; (*n)++; LOG("ip $P\n", p); }

void trees(void) {
	WRITE_TO(STDOUT, "== trees\n");
	parse_node_tree *T = build_tree();
	LOG("$m", T->root_node);
	Node__summarise_tree(DL, T->root_node);
	LOG("$T", T->root_node->down);
	WRITE_TO(STDOUT, "bud sp %d\n", T->bud_parent_sp);

	SyntaxTree__traverse(T, v_plain);
	SyntaxTree__traverse_from(T->root_node->down->down, v_plain);
	SyntaxTree__traverse_text(T, STDOUT, v_text);
	int X = 0, Y = 0;
	SyntaxTree__traverse_intp(T, v_intp, &X);
	WRITE_TO(STDOUT, "intp %d\n", X);
	X = 0;
	SyntaxTree__traverse_intp_intp(T, v_intp_intp, &X, &Y);
	WRITE_TO(STDOUT, "intp_intp %d %d\n", X, Y);
	parse_node *L = NULL;
	SyntaxTree__traverse_nodep(T, v_nodep, &L);
	LOG("nodep $P\n", L);
	int HN = 0;
	SyntaxTree__traverse_headingwise(T, v_headingwise, &HN);
	parse_node *F = NULL;
	WRITE_TO(STDOUT, "find %d\n", SyntaxTree__traverse_to_find(T, v_find, &F));
	LOG("found $P\n", F);
	F = NULL;
	WRITE_TO(STDOUT, "find never %d %d\n", SyntaxTree__traverse_to_find(T, v_find_never, &F), (F == NULL));
	int count = 0; void *XP = &count;
	parse_node *end = T->root_node->down->down->next->down->next;
	LOG("up to $P\n", end);
	SyntaxTree__traverse_up_to_ip(T, end, v_ip, &XP);
	WRITE_TO(STDOUT, "ip count %d\n", count);
	count = 0;
	SyntaxTree__traverse_up_to_ip(T, NULL, v_ip, &XP);
	WRITE_TO(STDOUT, "ip count %d\n", count);
	parse_node *run = Node__new(SENTENCE_NT);
	run->next = N(SENTENCE_NT, "run two"); run->next->next = N(HEADING_NT, "run stop");
	run->next->next->next = N(SENTENCE_NT, "run after");
	SyntaxTree__traverse_run(run, v_plain, SENTENCE_NT);
	WRITE_TO(STDOUT, "current sentence null: %d\n", (current_sentence == NULL));

	VerifyTree__verify_integrity(T);
	WRITE_TO(STDOUT, "stats %d %d %d\n", tree_stats_size, tree_stats_depth, tree_stats_width);

	WRITE_TO(STDOUT, "trace %d", SyntaxTree__is_trace_set(T));
	SyntaxTree__set_trace(T); WRITE_TO(STDOUT, " %d", SyntaxTree__is_trace_set(T));
	SyntaxTree__toggle_trace(T); WRITE_TO(STDOUT, " %d", SyntaxTree__is_trace_set(T));
	SyntaxTree__toggle_trace(T); WRITE_TO(STDOUT, " %d", SyntaxTree__is_trace_set(T));
	SyntaxTree__clear_trace(T); WRITE_TO(STDOUT, " %d\n", SyntaxTree__is_trace_set(T));

	/* the last-sentence cache */
	parse_node_tree *U = SyntaxTree__new();
	SyntaxTree__enable_last_sentence_cache(U);
	parse_node *s1 = N(SENTENCE_NT, "one");
	parse_node *s2 = N(SENTENCE_NT, "two");
	parse_node *s3 = N(SENTENCE_NT, "three");
	WRITE_TO(STDOUT, "graft %d", (SyntaxTree__graft(U, s1, U->root_node) == NULL));
	WRITE_TO(STDOUT, " %d", (SyntaxTree__graft(U, s2, U->root_node) == s1));
	WRITE_TO(STDOUT, " %d", (SyntaxTree__graft(U, s3, U->root_node) == s2));
	SyntaxTree__disable_last_sentence_cache(U);
	WRITE_TO(STDOUT, " %d\n", (SyntaxTree__graft(U, N(SENTENCE_NT, "four"), U->root_node) == s3));
	LOG("$m", U->root_node);
	int l = SyntaxTree__push_bud(U, s1);
	SyntaxTree__graft_sentence(U, N(SENTENCE_NT, "under one"));
	SyntaxTree__pop_bud(U, l);
	SyntaxTree__graft_sentence(U, N(SENTENCE_NT, "five"));
	LOG("$m", U->root_node);

	/* logging a structure which is not a tree */
	parse_node *loop = N(SENTENCE_NT, "loop");
	loop->next = N(SENTENCE_NT, "loop two");
	loop->next->next = loop;
	LOG("$m", loop);
	LOG("$m$T", NULL, NULL);
	Node__summarise_tree(DL, NULL);
	LOG("\n");
}

void breaking(const char *text) {
	parse_node_tree *T = SyntaxTree__new();
	wording W = Feed(text);
	Sentences__break(T, W);
	LOG("$m", T->root_node);
}

void sentences(void) {
	WRITE_TO(STDOUT, "== sentences\n");
	breaking("He went out at 1:34 PM. He went out at 1 PM: the snow was still falling. "
		"At 3 :\n4 it ended.");
	breaking("\"Look out!\" The explosion shattered the calm. \"Is it?\" he asked. "
		"\"Yes.\" no. \"Really!)\" Then. \"Hmm.'\" Fine.");
	breaking("Before going north:\n\tsay \"Northward ho!\";\n\tnow the compass points north;\n\n"
		"Instead of eating: say \"No\";.\n\nA thing:;\n\nB thing.;\n\nC thing;.\n\nD:\n\nE.");
	breaking("\n\n\nChapter 1 - Hello\nwith a break\n\nSection 2 - x. Then more.\n\n"
		"Part 3 - Last\n\n\tVolume 4\n\nBook 5 - Indented\n\tcontinues\n\nThe end.");
	breaking("Section 1 (dialogue)\n\n(This is the start.)\n\nJames: \"Hello!\"\n\n-- \"Bye\"\n\n"
		"--> (if the player is in the Garden; after examining) \"Go\"\n\n<-- (stop)\n\n"
		"-> \n\nJames (whispering; loudly): \"Hi.\"\n\nPeter (eh (ah)): \"Bracketed.\"\n\n"
		"Peter \"no colon\"\n\nFred: no quotes\n\n(Cue (unbalanced.)\n\n((.).)\n\n"
		"(A. (B; C). D)\n\nMary (a: \"b\"\n\nMary (a)) (b): \"c\"\n\n"
		"Section 2\n\nThe study is a room.");
	breaking("");
	breaking("\n\n");
	breaking("One sentence only");
	parse_node_tree *T = SyntaxTree__new();
	Sentences__break_into_extension_copy(T, Feed("Some text. More text."), NULL, NULL);
	LOG("$m", T->root_node);

	WRITE_TO(STDOUT, "== preform\n");
	wording W = Feed("This is a paragraph.\n\nAnd so is this one");
	Sentences__set_start_of_source(sfsm, Wordings__first_wn(W) + 5);
	int tests[][2] = { { 0, 4 }, { 5, 5 }, { 6, 9 }, { 7, 9 }, { 4, 6 } };
	for (int i=0; i<5; i++) {
		wording V = Wordings__new(Wordings__first_wn(W) + tests[i][0], Wordings__first_wn(W) + tests[i][1]);
		int r = 0; void *rp = NULL;
		WRITE_TO(STDOUT, "<if-start-of-source-text> %W: %d\n", V,
			Preform__parse_nt_against_word_range(if_start_of_source_text_NTM, V, &r, &rp));
	}
	Sentences__set_start_of_source(sfsm, 0);
	const char *ors[] = { "a , b , or c", "a or b", "a , b", "or", "a , or", 0 };
	for (int i=0; ors[i]; i++) {
		wording V = Feed(ors[i]);
		int r = -1; void *rp = NULL;
		int m = Preform__parse_nt_against_word_range(list_or_division_NTM, V, &r, &rp);
		WRITE_TO(STDOUT, "<list-or-division> %W: %d r=%d", V, m, r);
		if (m) WRITE_TO(STDOUT, " [%W] [%W]", list_or_division_NTM->range_result[1],
			list_or_division_NTM->range_result[2]);
		WRITE_TO(STDOUT, "\n");
	}
}

/* Each failure ends the run with an internal error. */
void failure(int n) {
	parse_node_tree *T = SyntaxTree__new();
	SyntaxTree__graft_sentence(T, N(SENTENCE_NT, "A good sentence"));
	switch (n) {
		case 1: SyntaxTree__graft_sentence(T, Node__new(INVALID_NT));
			VerifyTree__verify_structure(T); break;
		case 2: { parse_node *s = N(SENTENCE_NT, "Annotated wrongly");
			Annotations__write_int(s, heading_level_ANNOT, 2);
			Annotations__write_int(s, dialogue_level_ANNOT, 1);
			SyntaxTree__graft_sentence(T, s);
			VerifyTree__verify_structure(T); break; }
		case 3: { parse_node *s = N(SENTENCE_NT, "Parent");
			SyntaxTree__graft_sentence(T, s);
			SyntaxTree__graft(T, N(SENTENCE_NT, "Child"), s);
			SyntaxTree__graft(T, N(DIALOGUE_SPEAKER_NT, "Speaker"), s);
			VerifyTree__verify_structure(T); break; }
		case 4: { parse_node *s = N(INCLUDE_NT, "Include Foo by Bar");
			SyntaxTree__graft_sentence(T, s);
			SyntaxTree__graft(T, N(UNKNOWN_NT, "x"), s);
			VerifyTree__verify_structure(T); break; }
		case 5: { parse_node *s = N(SENTENCE_NT, "Cyclic");
			SyntaxTree__graft_sentence(T, s);
			s->down = T->root_node->down;
			VerifyTree__verify_integrity(T); break; }
		case 6: { parse_node *s = N(SENTENCE_NT, "Coded");
			SyntaxTree__graft_sentence(T, s);
			s->down = Node__new(0x10);
			VerifyTree__verify_structure(T); break; }
		case 7: Annotations__new(0); break;
		case 8: Annotations__is_allowed(SENTENCE_NT, 0); break;
		case 9: { parse_node *h = N(HEADING_NT, "Section 1");
			SyntaxTree__graft_sentence(T, h);
			parse_node *s = N(SENTENCE_NT, "Ambiguous");
			SyntaxTree__graft(T, s, h);
			SyntaxTree__graft_alternative(N(INCLUDE_NT, "alternative"), s);
			SyntaxTree__graft_alternative(N(UNKNOWN_NT, "x"), s);
			s->next_alternative = N(HEADING_NT, "heading alternative");
			VerifyTree__verify_structure(T); break; }
		case 10: VerifyTree__verify_structure(build_tree()); break;
	}
	WRITE_TO(STDOUT, "survived\n");
}

int main(int argc, char **argv) {
	Foundation__start(0, NULL);
	WordsModule__start();
	SyntaxModule__start();
	LoadPreform__load(Filenames__from_text(T(argv[2])), NULL);
	text_stream *save_DL = DL;
	DL = STDOUT;
	Streams__enable_debugging(DL);
	const char *mode = argv[1];
	if (strcmp(mode, "api") == 0) {
		node_types();
		annotations();
		nodes();
		readings();
		trees();
		sentences();
	} else if (strncmp(mode, "fail", 4) == 0) {
		failure(atoi(mode + 4));
	}
	DL = save_DL;
	WordsModule__end();
	SyntaxModule__end();
	Foundation__end();
	return 0;
}
