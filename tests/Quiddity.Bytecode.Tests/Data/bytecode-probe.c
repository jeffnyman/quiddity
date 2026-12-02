/* Probe of the core of the bytecode module (Chapters 1 to 3), compiled against the
 * oracle's inter split. Its output is a transcript which BytecodeProbeTests
 * reproduces call by call.
 *
 * Only the package construct is used, since the other constructs are ported
 * separately; nodes of other kinds are made directly, with construct ID 5 (nop),
 * and never verified or written as text.
 *
 * Regenerate on Linux by compiling this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN; inter's main renamed with objcopy,
 * as for the words probes) and running it with a mode and a scratch directory as
 * arguments, with standard error sent to standard output:
 *   bytecode-probe core /tmp/bpscratch > bytecode-oracle.txt 2>&1
 *   bytecode-probe binary /tmp/bpscratch > bytecode-binary-oracle.txt 2>&1
 *   bytecode-probe truncated /tmp/bpscratch > bytecode-truncated-oracle.txt 2>&1
 * (the truncated run reads the file the binary run writes, and exits with code 1; the
 * scratch directory must be /tmp/bpscratch, since its path appears in the transcript). */
#include "inter.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

void section(const char *name) { PRINT("\n== %s\n", name); }

pathname *scratch = NULL;

filename *scratch_file(const char *leaf) { return Filenames__in(scratch, T(leaf)); }

/* ------------------------------------------------------------------------ */

void version_tests(void) {
	section("version");
	semantic_version_number V = InterVersion__current();
	PRINT("current: %v\n", &V);
	unsigned int w1, w2, w3;
	InterVersion__to_three_words(&w1, &w2, &w3);
	PRINT("words: %d %d %d\n", w1, w2, w3);
	unsigned int cases[][3] = { {8,0,0}, {8,1,0}, {8,0,5}, {7,9,9}, {9,0,0}, {0,0,0} };
	for (int i=0; i<6; i++) {
		semantic_version_number W = InterVersion__from_three_words(cases[i][0], cases[i][1], cases[i][2]);
		PRINT("%v readable: %d\n", &W, InterVersion__check_readable(W));
	}
}

void binary_word_tests(void) {
	section("binary words");
	unsigned int vals[] = { 0, 1, 0x7f, 0x80, 0x1fff, 0x2000, 0x3fff, 0x4000, 0x1fffff, 0x200000,
		0x3fffffff, 0x40000000, 0x4000001e, 0x4000001f, 0x40000020, 0xffffffff, 0x12345678 };
	int N = (int) (sizeof(vals)/sizeof(unsigned int));
	for (int i=0; i<N; i++) {
		filename *F = scratch_file("word.bin");
		FILE *fh = BinaryFiles__open_for_writing(F);
		BinaryInter__write_word(fh, vals[i]);
		BinaryFiles__close(fh);
		fh = BinaryFiles__open_for_reading(F);
		PRINT("%08x ->", vals[i]);
		int c;
		while ((c = getc(fh)) != EOF) PRINT(" %02x", c);
		BinaryFiles__close(fh);
		fh = BinaryFiles__open_for_reading(F);
		unsigned int back = 0;
		int ok = BinaryInter__read_word(fh, &back);
		PRINT(" -> %d %08x\n", ok, back);
		BinaryFiles__close(fh);
	}
	filename *F = scratch_file("text.bin");
	FILE *fh = BinaryFiles__open_for_writing(F);
	text_stream *txt = Str__new_from_wide_string(U"h\x00e9llo \x4e2d");
	BinaryInter__write_text(fh, txt);
	BinaryFiles__close(fh);
	fh = BinaryFiles__open_for_reading(F);
	PRINT("text ->");
	int c;
	while ((c = getc(fh)) != EOF) PRINT(" %02x", c);
	PRINT("\n");
	BinaryFiles__close(fh);

	/* Truncated words */
	unsigned char partials[][2] = { {0x81, 0}, {0xc1, 0}, {0xff, 0} };
	for (int i=0; i<3; i++) {
		F = scratch_file("partial.bin");
		fh = BinaryFiles__open_for_writing(F);
		putc(partials[i][0], fh);
		BinaryFiles__close(fh);
		fh = BinaryFiles__open_for_reading(F);
		unsigned int back = 0;
		int ok = BinaryInter__read_word(fh, &back);
		PRINT("partial %02x -> %d\n", partials[i][0], ok);
		BinaryFiles__close(fh);
	}

	/* Headers */
	unsigned int headers[][5] = {
		{ 0x696E7472, 0, 8, 0, 0 },
		{ 0x696E7472, 0, 7, 2, 1 },
		{ 0x696E7473, 0, 8, 0, 0 },
		{ 0x696E7472, 1, 8, 0, 0 } };
	for (int i=0; i<4; i++) {
		F = scratch_file("header.interb");
		fh = BinaryFiles__open_for_writing(F);
		for (int j=0; j<5; j++) BinaryFiles__write_int32(fh, headers[i][j]);
		BinaryFiles__close(fh);
		semantic_version_number V = BinaryInter__test_file_version(F);
		PRINT("header %d: test %d version %v null %d\n", i, BinaryInter__test_file(F), &V,
			VersionNumbers__is_null(V));
	}
	F = scratch_file("short.interb");
	fh = BinaryFiles__open_for_writing(F);
	BinaryFiles__write_int32(fh, 0x696E7472);
	BinaryFiles__write_int32(fh, 0);
	BinaryFiles__write_int32(fh, 8);
	BinaryFiles__close(fh);
	semantic_version_number V = BinaryInter__test_file_version(F);
	PRINT("short: test %d null %d\n", BinaryInter__test_file(F), VersionNumbers__is_null(V));
	F = scratch_file("absent.interb");
	PRINT("absent: test %d\n", BinaryInter__test_file(F));
}

/* ------------------------------------------------------------------------ */

inter_tree *I = NULL;
inter_symbol *ptype_plain = NULL, *ptype_code = NULL, *ptype_linkage = NULL;
inter_package *main_p = NULL, *a_p = NULL, *b_p = NULL, *c_p = NULL, *conn_p = NULL;

void describe_package(inter_package *P) {
	PRINT("package ");
	InterPackage__write_URL(STDOUT, P);
	PRINT(": ID %d scope %d (table %d) baseline %d flags %d",
		InterPackage__warehouse_ID(P), InterPackage__scope(P)->resource_ID,
		InterPackage__scope(P)->allocation_id, InterPackage__baseline(P), P->package_flags);
	PRINT(" parent "); InterPackage__write_URL(STDOUT, InterPackage__parent(P));
	PRINT(" type %S", InterSymbol__identifier(InterPackage__type(P)));
	PRINT(" head %F", InterPackage__head(P));
	PRINT(" level %d\n", Inode__get_level(InterPackage__head(P)));
}

inter_package *make_package(inter_package *in, const char *name, inter_symbol *ptype, int uniquely) {
	inter_bookmark IBM;
	if (in) IBM = InterBookmark__at_end_of_this_package(in);
	else IBM = InterBookmark__at_end_of_root(I);
	inter_package *P = NULL;
	inter_ti level = (inter_ti) (in?(InterPackage__baseline(in) + 1):0);
	inter_error_message *E = PackageInstruction__new(&IBM, T(name), InterTypes__unchecked(),
		uniquely, ptype, level, NULL, &P);
	if (E) { PRINT("error making %s: ", name); InterErrors__issue_to(STDOUT, E); return NULL; }
	describe_package(P);
	return P;
}

void tree_tests(void) {
	section("tree");
	Log__set_aspect(INTER_MEMORY_DA, TRUE);
	I = InterTree__new();
	Log__set_aspect(INTER_MEMORY_DA, FALSE);
	PRINT("tree %d warehouse %d\n", I->allocation_id, I->housed->allocation_id);
	PRINT("globals ID %d alloc %d, root package ID %d\n",
		InterTree__global_scope(I)->resource_ID, InterTree__global_scope(I)->allocation_id,
		InterTree__root_package(I)->resource_ID);
	PRINT("root node %F level %d\n", I->root_node, Inode__get_level(I->root_node));
	PRINT("root package head %d root %d function %d linkage %d\n",
		(InterPackage__head(I->root_package) == NULL),
		InterPackage__is_a_root_package(I->root_package),
		InterPackage__is_a_function_body(I->root_package),
		InterPackage__is_a_linkage_package(I->root_package));
	PRINT("history %d %d\n", InterTree__test_history(I, CREATED_ITHBIT), InterTree__test_history(I, 3));
	InterTree__set_history(I, 3);
	PRINT("history %d %08x\n", InterTree__test_history(I, 3), I->history_bits);
	LOG("globals $4\n", InterTree__global_scope(I));

	section("warehouse");
	inter_warehouse *W = InterTree__warehouse(I);
	for (int i=0; i<3; i++) {
		inter_ti n = InterWarehouse__create_text(W, NULL);
		Str__copy(InterWarehouse__get_text(W, n), T("hello"));
		PRINT("text %d: %S type %d known %d\n", n, InterWarehouse__get_text(W, n),
			InterWarehouse__resource_type_code(W, n), InterWarehouse__known_type_code(W, n));
	}
	inter_ti nl = InterWarehouse__create_node_list(W, NULL);
	PRINT("node list %d type %d empty %d\n", nl, InterWarehouse__known_type_code(W, nl),
		InterNodeList__empty(InterWarehouse__get_node_list(W, nl)));
	inter_ti r = InterWarehouse__create_resource(W);
	PRINT("bare resource %d type %d text? %d\n", r, InterWarehouse__known_type_code(W, r),
		(InterWarehouse__get_text(W, r) == NULL));
	PRINT("known 0: %d, known 9999: %d\n", InterWarehouse__known_type_code(W, 0),
		InterWarehouse__known_type_code(W, 9999));

	section("packages");
	inter_symbols_table *globals = InterTree__global_scope(I);
	ptype_plain = InterSymbolsTable__symbol_from_name_creating(globals, T("_plain"));
	ptype_code = InterSymbolsTable__symbol_from_name_creating(globals, T("_code"));
	ptype_linkage = InterSymbolsTable__symbol_from_name_creating(globals, T("_linkage"));
	Log__set_aspect(INTER_SYMBOLS_DA, TRUE);
	main_p = make_package(NULL, "main", ptype_plain, FALSE);
	Log__set_aspect(INTER_SYMBOLS_DA, FALSE);
	a_p = make_package(main_p, "a", ptype_plain, FALSE);
	b_p = make_package(main_p, "b", ptype_plain, FALSE);
	c_p = make_package(a_p, "c", ptype_code, FALSE);
	make_package(main_p, "a", ptype_plain, TRUE);
	make_package(main_p, "a", ptype_plain, TRUE);
	make_package(main_p, "b", ptype_plain, FALSE);
	make_package(main_p, "abcdefghijklmnopqrstuvwxyz01234", ptype_plain, TRUE);
	make_package(main_p, "abcdefghijklmnopqrstuvwxyz01234", ptype_plain, TRUE);
	conn_p = make_package(main_p, "connectors", ptype_linkage, FALSE);
	const char *urls[] = { "/main/a/c", "/main/a", "/main", "main", "/main/zz", "/main/a/c/d", "a", "/" , "" };
	for (int i=0; i<9; i++) {
		inter_package *P = InterPackage__from_URL(I, T(urls[i]));
		PRINT("URL '%s' -> ", urls[i]); InterPackage__write_URL(STDOUT, P); PRINT("\n");
	}
	PRINT("main package: "); InterPackage__write_URL(STDOUT, LargeScale__main_package_if_it_exists(I)); PRINT("\n");
	PRINT("container of c's head: "); InterPackage__write_URL(STDOUT, InterPackage__container(c_p->package_head)); PRINT("\n");
	PRINT("container of main's head: "); InterPackage__write_URL(STDOUT, InterPackage__container(main_p->package_head)); PRINT("\n");
	InterPackage__set_flag(a_p, MARK_PACKAGE_FLAG);
	InterPackage__set_flag(b_p, MARK_PACKAGE_FLAG | USED_PACKAGE_FLAG);
	PRINT("flags a %d b %d persistent b %d\n", a_p->package_flags, b_p->package_flags,
		InterPackage__get_persistent_flags(b_p));
	InterPackage__unmark_all();
	PRINT("after unmark a %d b %d\n", a_p->package_flags, b_p->package_flags);
	InterPackage__set_persistent_flags(b_p, 0x1ff);
	PRINT("persistent set b %d\n", b_p->package_flags);
	InterPackage__clear_flag(b_p, 0x1ff);
	InterPackage__set_persistent_flags(b_p, 0);
	PRINT("cleared b %d\n", b_p->package_flags);
	LOG("log $6 and $6\n", c_p, NULL);
}

/* ------------------------------------------------------------------------ */

void show_symbol(inter_symbol *S) {
	if (S == NULL) { PRINT("(none)\n"); return; }
	PRINT("%S: ID %08x status %08x type %d sort %d defined %d private %d meta %d ",
		InterSymbol__identifier(S), S->symbol_ID, S->symbol_status, InterSymbol__get_type(S),
		InterSymbol__sort_number(S), InterSymbol__is_defined(S), InterSymbol__private(S),
		InterSymbol__is_metadata_key(S));
	InterSymbolsTable__write_symbol_URL(STDOUT, S);
	PRINT("\n");
}

void symbol_tests(void) {
	section("symbols");
	inter_symbols_table *AT = InterPackage__scope(a_p);
	for (int i=1; i<=7; i++) {
		TEMPORARY_TEXT(name)
		WRITE_TO(name, "s%d", i);
		inter_symbol *S = InterSymbolsTable__symbol_from_name_creating(AT, name);
		PRINT("dictionary %d ", (AT->symbols_dictionary)?1:0);
		show_symbol(S);
		DISCARD_TEXT(name)
	}
	show_symbol(InterSymbolsTable__symbol_from_name(AT, T("s3")));
	show_symbol(InterSymbolsTable__symbol_from_name(AT, T("nosuch")));
	for (int i=0; i<3; i++) show_symbol(InterSymbolsTable__create_with_unique_name(AT, T("s1")));
	for (int i=0; i<3; i++)
		show_symbol(InterSymbolsTable__create_with_unique_name(AT, T("averyveryverylongsymbolnamethatgoeson")));
	PRINT("render: %S\n", InterSymbolsTable__render_identifier_unique(AT, T("s2")));
	PRINT("render: %S\n", InterSymbolsTable__render_identifier_unique(AT, T("fresh")));
	inter_symbol *s3 = InterSymbolsTable__symbol_from_name(AT, T("s3"));
	PRINT("unname s3: %d\n", InterSymbolsTable__unname(AT, T("s3")));
	PRINT("unname nosuch: %d\n", InterSymbolsTable__unname(AT, T("nosuch")));
	show_symbol(s3);
	show_symbol(InterSymbolsTable__symbol_from_name(AT, T("s3")));
	show_symbol(InterSymbolsTable__symbol_from_name_creating(AT, T("s3")));
	inter_symbol *s4 = InterSymbolsTable__symbol_from_name(AT, T("s4"));
	InterSymbolsTable__remove_symbol(s4);
	show_symbol(InterSymbolsTable__symbol_from_ID(AT, s4->symbol_ID));
	show_symbol(InterSymbolsTable__symbol_from_name(AT, T("s4")));
	show_symbol(InterSymbolsTable__symbol_from_name_creating_at_ID(AT, T("at40"), SYMBOL_BASE_VAL + 40));
	show_symbol(InterSymbolsTable__symbol_from_name_creating(AT, T("after40")));
	show_symbol(InterSymbolsTable__symbol_from_name_creating_at_ID(AT, T("at30"), SYMBOL_BASE_VAL + 30));
	show_symbol(InterSymbolsTable__symbol_from_name_creating(AT, T("after30")));
	show_symbol(InterSymbolsTable__symbol_from_ID(AT, SYMBOL_BASE_VAL + 1000));
	show_symbol(InterSymbolsTable__symbol_from_ID(AT, 5));
	show_symbol(InterSymbolsTable__symbol_from_ID(NULL, SYMBOL_BASE_VAL));
	PRINT("table size %d next %08x\n", AT->symbol_array_size, AT->next_free_symbol_ID);
	PRINT("in table:");
	LOOP_OVER_SYMBOLS_TABLE(S, AT) PRINT(" %S", InterSymbol__identifier(S));
	PRINT("\n");

	inter_symbols_table *CT = InterPackage__scope(c_p);
	inter_symbol *lab = InterSymbolsTable__symbol_from_name_creating(CT, T(".lab"));
	InterSymbol__make_label(lab);
	show_symbol(lab);
	inter_symbol *loc = InterSymbolsTable__symbol_from_name_creating(CT, T("loc"));
	InterSymbol__make_local(loc);
	show_symbol(loc);
	inter_symbol *meta = InterSymbolsTable__symbol_from_name_creating(CT, T("^meta"));
	show_symbol(meta);
	inter_symbol *pl = InterSymbolsTable__symbol_from_name_creating(CT, T("pl"));
	InterSymbol__make_plug(pl);
	show_symbol(pl);
	PRINT("plug: defined elsewhere %d connector %d\n", InterSymbol__defined_elsewhere(pl), InterSymbol__is_connector(pl));
	InterSymbol__make_socket(pl);
	show_symbol(pl);
	InterSymbol__make_miscellaneous(pl);
	InterSymbol__set_flag(pl, SPECULATIVE_ISYMF);
	InterSymbol__set_flag(pl, MAKE_NAME_UNIQUE_ISYMF);
	show_symbol(pl);
	PRINT("persistent %d\n", InterSymbol__get_persistent_flags(pl));
	InterSymbol__clear_transient_flags(pl);
	show_symbol(pl);
	InterSymbol__set_persistent_flags(pl, 0xff);
	show_symbol(pl);
	InterSymbol__clear_flag(pl, PERMIT_NAME_CLASH_ISYMF);
	show_symbol(pl);
	PRINT("misc but undefined %d\n", InterSymbol__misc_but_undefined(InterSymbolsTable__symbol_from_name(AT, T("s1"))));
	inter_symbol *aname = InterSymbolsTable__symbol_from_name(InterPackage__scope(main_p), T("a"));
	show_symbol(aname);
	PRINT("defined inside: %d %d %d\n", InterSymbol__defined_inside(lab, a_p),
		InterSymbol__defined_inside(lab, b_p), InterSymbol__defined_inside(lab, main_p));
	show_symbol(InterPackage__find_symbol_slowly(main_p, T("loc")));
	show_symbol(InterPackage__find_symbol_slowly(main_p, T("zzz")));
	PRINT("name of a: %S\n", InterPackage__name(a_p));
	LOG("tables $4 $4 $4\n", AT, CT, NULL);
}

void wiring_tests(void) {
	section("wiring");
	inter_symbols_table *AT = InterPackage__scope(a_p);
	inter_symbols_table *BT = InterPackage__scope(b_p);
	inter_symbol *s1 = InterSymbolsTable__symbol_from_name(AT, T("s1"));
	inter_symbol *s2 = InterSymbolsTable__symbol_from_name(AT, T("s2"));
	inter_symbol *x = InterSymbolsTable__symbol_from_name_creating(BT, T("x"));
	inter_symbol *y = InterSymbolsTable__symbol_from_name_creating(BT, T("y"));
	Log__set_aspect(INTER_SYMBOLS_DA, TRUE);
	Wiring__wire_to(x, s1);
	Wiring__wire_to(y, x);
	Log__set_aspect(INTER_SYMBOLS_DA, FALSE);
	PRINT("x wired %d to %S; y end %S; incoming s1 %d x %d y %d\n", Wiring__is_wired(x),
		InterSymbol__identifier(Wiring__wired_to(x)), InterSymbol__identifier(Wiring__cable_end(y)),
		s1->wiring.incoming_wire_count, x->wiring.incoming_wire_count, y->wiring.incoming_wire_count);
	PRINT("no incoming: %d %d\n", Wiring__has_no_incoming_connections(s1), Wiring__has_no_incoming_connections(y));
	PRINT("lookup y following: %S, not following: %S\n",
		InterSymbol__identifier(InterSymbolsTable__symbol_from_name(BT, T("y"))),
		InterSymbol__identifier(InterSymbolsTable__symbol_from_name_not_following(BT, T("y"))));
	Wiring__shorten_wiring(y);
	PRINT("shortened y -> %S; incoming s1 %d x %d\n", InterSymbol__identifier(Wiring__wired_to(y)),
		s1->wiring.incoming_wire_count, x->wiring.incoming_wire_count);
	PRINT("ID of s2 from b: %08x\n", InterSymbolsTable__id_from_symbol_in_table(BT, s2));
	PRINT("again: %08x\n", InterSymbolsTable__id_from_symbol_in_table(BT, s2));
	PRINT("ID of x from b: %08x\n", InterSymbolsTable__id_from_symbol_in_table(BT, x));
	PRINT("ID of s1 via package: %08x\n", InterSymbolsTable__id_from_symbol(I, b_p, s1));
	PRINT("ID of s1 via a: %08x\n", InterSymbolsTable__id_from_symbol(I, a_p, s1));
	PRINT("global ID of _plain: %08x\n", InterSymbolsTable__id_from_global_symbol(I, ptype_plain));
	Wiring__wire_to_name(y, T("/main/a/s5"));
	PRINT("y wired %d to name %d '%S'\n", Wiring__is_wired(y), Wiring__is_wired_to_name(y), Wiring__wired_to_name(y));
	Wiring__wire_to(y, s2);
	PRINT("y wired to name %d\n", Wiring__is_wired_to_name(y));
	const char *urls[] = { "/main/a/s2", "/main/a/nosuch", "_plain", "/main/b/x", "/zz/q", "/main/a/" };
	for (int i=0; i<6; i++) {
		inter_symbol *S = InterSymbolsTable__URL_to_symbol(I, T(urls[i]));
		PRINT("URL %s -> ", urls[i]); show_symbol(S);
	}
	for (int i=0; i<3; i++) {
		inter_symbol *S = InterSymbolsTable__wire_to_URL(I, T("/main/a/far"), BT);
		PRINT("wire to URL -> "); show_symbol(S);
		PRINT("   wired to name '%S'\n", Wiring__wired_to_name(S));
	}
	PRINT("wire to existing URL -> "); show_symbol(InterSymbolsTable__wire_to_URL(I, T("/main/a/s6"), BT));
	PRINT("wire to URL ending in slash -> "); show_symbol(InterSymbolsTable__wire_to_URL(I, T("/main/a/"), BT));
	PRINT("write symbols: [");
	TextualInter__write_symbol(STDOUT, x); PRINT("] [");
	TextualInter__write_symbol(STDOUT, s1); PRINT("] [");
	TextualInter__write_symbol(STDOUT, NULL); PRINT("] [");
	TextualInter__write_symbol(STDOUT, ptype_plain); PRINT("]\n");

	section("sockets and plugs");
	Log__set_aspect(INTER_CONNECTORS_DA, TRUE);
	inter_symbol *sock = Wiring__socket(I, T("sock"), s1);
	show_symbol(sock);
	show_symbol(Wiring__socket(I, T("sock"), s1));
	show_symbol(Wiring__socket_one_per_name_only(I, T("sock"), s2));
	show_symbol(Wiring__socket(I, T("sock2"), s2));
	show_symbol(Wiring__find_socket(I, T("sock")));
	show_symbol(Wiring__find_socket(I, T("nosock")));
	inter_symbol *p1 = Wiring__plug(I, T("sock"));
	inter_symbol *p2 = Wiring__plug(I, T("implied`sock2"));
	inter_symbol *p3 = Wiring__plug(I, T("main`sock"));
	inter_symbol *p4 = Wiring__plug(I, T("nothing"));
	inter_symbol *p5 = Wiring__plug(I, T("ns`sock"));
	show_symbol(Wiring__plug(I, T("sock")));
	PRINT("loose: %d %d %d %d %d, seeking '%S'\n", Wiring__is_loose_plug(p1), Wiring__is_loose_plug(p2),
		Wiring__is_loose_plug(p3), Wiring__is_loose_plug(p4), Wiring__is_loose_plug(p5),
		Wiring__name_sought_by_loose_plug(p2));
	Wiring__connect_plugs_to_sockets(I);
	PRINT("loose: %d %d %d %d %d\n", Wiring__is_loose_plug(p1), Wiring__is_loose_plug(p2),
		Wiring__is_loose_plug(p3), Wiring__is_loose_plug(p4), Wiring__is_loose_plug(p5));
	Wiring__log_connectors(I);
	Log__set_aspect(INTER_CONNECTORS_DA, FALSE);
	LOG("symbols $3 $3 $3 $3\n", sock, p1, s1, NULL);
}

/* ------------------------------------------------------------------------ */

inter_tree_node *dummy_in_a = NULL;

void annotation_tests(void) {
	section("annotations");
	inter_symbols_table *AT = InterPackage__scope(a_p);
	inter_symbol *s1 = InterSymbolsTable__symbol_from_name(AT, T("s1"));
	inter_symbol *s5 = InterSymbolsTable__symbol_from_name(AT, T("s5"));
	PRINT("translate before: %S trans %S\n", InterSymbol__get_translate(s1), InterSymbol__trans(s1));
	InterSymbol__set_translate(s1, T("Trans1"));
	PRINT("translate after: %S trans %S\n", InterSymbol__get_translate(s1), InterSymbol__trans(s1));
	InterSymbol__set_translate(s1, T("Trans2"));
	InterSymbol__set_replacement(s1, T("Old"));
	InterSymbol__set_namespace(s1, T("NS"));
	PRINT("translate %S replacement %S namespace %S\n", InterSymbol__get_translate(s1),
		InterSymbol__get_replacement(s1), InterSymbol__get_namespace(s1));
	SymbolAnnotation__set_b(s1, ASSIMILATED_IANN, TRUE);
	SymbolAnnotation__set_b(s1, KEEPING_IANN, TRUE);
	SymbolAnnotation__set_b(s1, KEEPING_IANN, FALSE);
	SymbolAnnotation__set_i(s1, C_ARRAY_ADDRESS_IANN, 12);
	SymbolAnnotation__set_i(s1, C_ARRAY_ADDRESS_IANN, 0xfffffff0);
	PRINT("b %d %d %d i %d %d\n", SymbolAnnotation__get_b(s1, ASSIMILATED_IANN),
		SymbolAnnotation__get_b(s1, KEEPING_IANN), SymbolAnnotation__get_b(s5, ASSIMILATED_IANN),
		SymbolAnnotation__get_i(s1, C_ARRAY_ADDRESS_IANN), SymbolAnnotation__get_i(s5, C_ARRAY_ADDRESS_IANN));
	PRINT("nonempty %d %d\n", SymbolAnnotation__nonempty(&(s1->annotations)),
		SymbolAnnotation__nonempty(&(s5->annotations)));
	PRINT("write [");
	SymbolAnnotation__write_annotations(STDOUT, a_p->package_head, s1);
	PRINT("]\n");
	LOG("log $3\n", s1);
	inter_symbol *meta = InterSymbolsTable__symbol_from_name(InterPackage__scope(c_p), T("^meta"));
	InterSymbol__set_translate(meta, T("Never"));
	PRINT("meta translate %S\n", InterSymbol__get_translate(meta));
	inter_annotation_set set = SymbolAnnotation__new_annotation_set();
	const char *texts[] = { "__translation=\"abc\"", "__assimilated", "__array_address=12",
		"__array_address=-3", "__bogus", "__translation=5", "__assimilated=\"x\"",
		"__my=\"a\\tb\"", "__append=\"bad\\q\"", "__object" };
	for (int i=0; i<10; i++) {
		inter_error_message *E = NULL;
		inter_error_location eloc = InterErrors__file_location(T(texts[i]), NULL);
		inter_annotation IA = SymbolAnnotation__read_annotation(I, T(texts[i]), &eloc, &E);
		PRINT("read %s: ", texts[i]);
		if (E) { InterErrors__issue_to(STDOUT, E); }
		PRINT("invalid %d", SymbolAnnotation__is_invalid(IA));
		if (SymbolAnnotation__is_invalid(IA) == FALSE) {
			inter_ti c1 = 0, c2 = 0;
			SymbolAnnotation__to_pair(IA, &c1, &c2);
			PRINT(" pair %d %d", c1, (c1 == TRANSLATION_IANN || c1 == NAMESPACE_IANN || c1 == APPEND_IANN)?0:c2);
			if (E == NULL) SymbolAnnotation__write_to_set(IA.annot->iatype, &set, IA);
		}
		PRINT("\n");
	}
	PRINT("set [");
	SymbolAnnotation__write_set(STDOUT, &set, a_p->package_head);
	PRINT("]\n");
	SymbolAnnotation__copy_set_to_symbol(&set, s5);
	PRINT("copied [");
	SymbolAnnotation__write_annotations(STDOUT, a_p->package_head, s5);
	PRINT("]\n");
	inter_annotation bad = SymbolAnnotation__from_pair(50, 1);
	PRINT("from pair 50: invalid %d; from pair 99: invalid %d\n", SymbolAnnotation__is_invalid(bad),
		SymbolAnnotation__is_invalid(SymbolAnnotation__from_pair(99, 0)));
	int d1 = SymbolAnnotation__declare(30, T("__thirty"), TEXTUAL_IATYPE);
	int d2 = SymbolAnnotation__declare(30, T("__thirty"), INTEGER_IATYPE);
	int d3 = SymbolAnnotation__declare(30, T("__other"), TEXTUAL_IATYPE);
	PRINT("declare 30: %d, again %d, clash %d\n", d1, d2, d3);
	SymbolAnnotation__show_annotations(STDOUT);
}

/* ------------------------------------------------------------------------ */

void pair_tests(void) {
	section("I6 numbers");
	const char *nums[] = { "0", "123", "-123", "$FF", "$$101", "2147483647", "2147483648",
		"-2147483648", "-2147483649", "$FFFFFFFF", "$100000000", "12a", "$G", "", "-", "$$2",
		"0123456789012345678901234567890123456789" };
	for (int i=0; i<17; i++) {
		int overflow = 99;
		inter_pair p = InterValuePairs__number_from_I6_notation(T(nums[i]), &overflow);
		PRINT("'%s' -> %08x %08x overflow %d number %d base %d one %d zero %d\n", nums[i], p.data_format,
			p.data_content, overflow, InterValuePairs__is_number(p), InterValuePairs__to_base(p),
			InterValuePairs__is_one(p), InterValuePairs__is_zero(p));
	}

	section("pairs");
	inter_bookmark IBM = InterBookmark__at_end_of_this_package(a_p);
	dummy_in_a = Inode__new_with_2_data_fields(&IBM, NOP_IST, 0, 0, NULL, 2);
	const char *vals[] = { "12", "-5", "0x1F", "0b101", "0x1G", "0b2", "1z", "\"hello\\n\"", "\"bad\\q\"",
		"\"x\"y\"", "r\"1.5\"", "r\"$1.5e3\"", "dw\"word\"", "dwp\"words\"", "glob\"stuff\"", "!undef", "s2", "brandnew",
		"brandnew", "/main/a/s6", "/main/b/x", "##thing", "?", "\"", "-", "99999999999", "128", "-129", "2", "65535", "0xFF",
		"0x100", "0x1FFFFFFFF", "1234567890123456789012345678901234567" };
	inter_type types[4] = { InterTypes__unchecked(), InterTypes__from_constructor_code(INT8_ITCONC),
		InterTypes__from_constructor_code(INT2_ITCONC), InterTypes__from_constructor_code(INT16_ITCONC) };
	for (int t=0; t<4; t++) {
		for (int i=0; i<34; i++) {
			if ((t > 0) && (i >= 10) && (i < 22)) continue;
			inter_pair p; p.data_format = 0; p.data_content = 0;
			inter_error_location eloc = InterErrors__file_location(T(vals[i]), NULL);
			inter_error_message *E = TextualInter__parse_pair(T(vals[i]), &eloc, &IBM, types[t], T(vals[i]), &p);
			PRINT("%d '%s': ", t, vals[i]);
			if (E) InterErrors__issue_to(STDOUT, E);
			else {
				TextualInter__write_pair(STDOUT, dummy_in_a, p);
				PRINT(" (%08x)", p.data_format);
				if (InterValuePairs__is_symbolic(p)) {
					inter_symbol *S = InterValuePairs__to_symbol_at(p, dummy_in_a);
					PRINT(" -> %S speculative %d", InterSymbol__identifier(S),
						InterSymbol__get_flag(S, SPECULATIVE_ISYMF));
				}
				PRINT("\n");
			}
		}
	}
	inter_pair reals[3] = { InterValuePairs__real(&IBM, 1.5), InterValuePairs__real(&IBM, -2.25),
		InterValuePairs__real(&IBM, 0) };
	for (int i=0; i<3; i++) { PRINT("real: "); TextualInter__write_pair(STDOUT, dummy_in_a, reals[i]); PRINT("\n"); }
	inter_pair bases[3] = { InterValuePairs__number_in_base(255, 16), InterValuePairs__number_in_base(5, 2),
		InterValuePairs__signed_number(-7) };
	for (int i=0; i<3; i++) { PRINT("base: "); TextualInter__write_pair(STDOUT, dummy_in_a, bases[i]); PRINT("\n"); }
	inter_pair odd; odd.data_format = 77; odd.data_content = 0;
	PRINT("odd: "); TextualInter__write_pair(STDOUT, dummy_in_a, odd); PRINT("\n");
	inter_pair txt = InterValuePairs__from_text(&IBM, T("in a"));
	InterValuePairs__set(dummy_in_a, DATA_IFLD, txt);
	inter_pair back = InterValuePairs__get(dummy_in_a, DATA_IFLD);
	PRINT("set/get: %08x %08x words %08x %08x node %F\n", back.data_format, back.data_content,
		InterValuePairs__to_word1(back), InterValuePairs__to_word2(back), dummy_in_a);
	PRINT("text %S real %S dword %S glob %S\n", InterValuePairs__to_text(I, txt),
		InterValuePairs__to_textual_real(I, txt), InterValuePairs__to_dictionary_word(I, txt),
		InterValuePairs__to_glob_text(I, txt));
	inter_ti grid[200];
	for (int i=0; i<200; i++) grid[i] = 1000 + (inter_ti) i;
	inter_error_message *E = NULL;
	inter_pair tp = InterValuePairs__transpose(txt, grid, 200, &E);
	inter_pair np = InterValuePairs__transpose(InterValuePairs__number(5), grid, 200, &E);
	PRINT("transposed %08x %08x / %08x %08x\n", tp.data_format, tp.data_content, np.data_format, np.data_content);
	section("pair verification");
	inter_pair checks[6] = { InterValuePairs__number(5), InterValuePairs__number(300),
		InterValuePairs__signed_number(-200), txt, InterValuePairs__undef(), odd };
	for (int i=0; i<6; i++) {
		E = InterValuePairs__verify(a_p, dummy_in_a, checks[i], types[1]);
		PRINT("verify %d: ", i);
		if (E) InterErrors__issue_to(STDOUT, E); else PRINT("ok\n");
	}
	inter_pair sym = InterValuePairs__symbolic(&IBM, InterSymbolsTable__symbol_from_name(InterPackage__scope(a_p), T("s2")));
	E = InterValuePairs__verify(a_p, dummy_in_a, sym, types[1]);
	PRINT("verify symbolic: "); if (E) InterErrors__issue_to(STDOUT, E); else PRINT("ok\n");
	inter_pair bad_sym; bad_sym.data_format = SYMBOLIC_IVAL; bad_sym.data_content = SYMBOL_BASE_VAL + 999;
	E = InterValuePairs__verify(a_p, dummy_in_a, bad_sym, types[1]);
	PRINT("verify bad symbolic: "); if (E) InterErrors__issue_to(STDOUT, E); else PRINT("ok\n");
}

/* ------------------------------------------------------------------------ */

void type_tests(void) {
	section("type constructors");
	for (inter_ti ID = 0; ID <= 27; ID++) {
		inter_type_constructor *itc = InterTypes__constructor_from_ID(ID);
		PRINT("%d valid %d: ", ID, InterTypes__is_valid_constructor_code(ID));
		if (itc == NULL) { PRINT("none\n"); continue; }
		PRINT("'%S' %d..%d enum %d base %d arity %d / ", itc->constructor_keyword,
			(int) itc->min_value, (int) itc->max_value, itc->is_enumerated, itc->is_base, itc->arity);
		inter_type type = InterTypes__from_constructor_code(ID);
		InterTypes__write_type(STDOUT, type);
		PRINT(" / arity %d possible0 %d possible1 %d possible2 %d possible3 %d unchecked %d enum %d\n",
			InterTypes__type_arity(type),
			InterTypes__arity_is_possible(type, 0), InterTypes__arity_is_possible(type, 1),
			InterTypes__arity_is_possible(type, 2), InterTypes__arity_is_possible(type, 3),
			InterTypes__is_unchecked(type), InterTypes__is_enumerated(type));
	}
	PRINT("from name int16: %d, nosuch: %d, empty: %d\n",
		InterTypes__constructor_from_name(T("int16"))->constructor_ID,
		(InterTypes__constructor_from_name(T("nosuch")) == NULL),
		InterTypes__constructor_from_name(T(""))->constructor_ID);

	section("parsing types");
	inter_symbols_table *AT = InterPackage__scope(a_p);
	const char *texts[] = { "int32", "int2", "void", "list of unchecked", "list of int32",
		"rulebook of unchecked", "activity on unchecked", "column of unchecked", "table of unchecked",
		"description of unchecked", "relation of unchecked to unchecked", "relation of int8 to int8",
		"relation of nosuch to int8", "function unchecked unchecked -> unchecked", "function void -> void",
		"rule unchecked -> int32", "struct unchecked unchecked unchecked", "struct int8",
		"unary-cov unchecked", "unary-con unchecked", "binary-cov-cov unchecked and unchecked",
		"binary-con-con int8 and unchecked", "nosuch", "/main/a/", "", "list of" };
	for (int i=0; i<26; i++) {
		inter_error_message *E = NULL;
		inter_error_location eloc = InterErrors__file_location(T(texts[i]), NULL);
		inter_type type = InterTypes__parse_simple(AT, &eloc, T(texts[i]), &E);
		PRINT("'%s': ", texts[i]);
		if (E) InterErrors__issue_to(STDOUT, E);
		else { InterTypes__write_type(STDOUT, type); PRINT(" (%d)\n", InterTypes__constructor_code(type)); }
		inter_semisimple_type_description isstd;
		InterTypes__initialise_isstd(&isstd);
		E = InterTypes__parse_semisimple(T(texts[i]), AT, &eloc, &isstd);
		PRINT("   semisimple %d arity %d:", isstd.constructor_code, isstd.arity);
		for (int j=0; j<isstd.arity; j++) PRINT(" %08x", isstd.operand_TIDs[j]);
		PRINT(" error %d\n", (E)?1:0);
		InterTypes__dispose_of_isstd(&isstd);
	}
	inter_semisimple_type_description big;
	InterTypes__initialise_isstd(&big);
	for (int i=0; i<70; i++) InterTypes__add_operand_to_isstd(&big, AT, InterTypes__from_constructor_code((inter_ti) (1 + i % 26)));
	PRINT("big arity %d capacity %d last %d\n", big.arity, big.capacity, big.operand_TIDs[69]);
	InterTypes__dispose_of_isstd(&big);

	section("type conformance");
	inter_ti codes[] = { UNCHECKED_ITCONC, INT32_ITCONC, INT16_ITCONC, INT8_ITCONC, INT2_ITCONC,
		REAL_ITCONC, TEXT_ITCONC, ENUM_ITCONC, LIST_ITCONC, FUNCTION_ITCONC, STRUCT_ITCONC, VOID_ITCONC };
	for (int i=0; i<12; i++) {
		for (int j=0; j<12; j++) {
			inter_error_message *E = InterTypes__can_be_used_as(InterTypes__from_constructor_code(codes[i]),
				InterTypes__from_constructor_code(codes[j]), T("v"), NULL);
			if (E) PRINT("%d as %d: %S\n", codes[i], codes[j], E->error_body);
			else PRINT("%d as %d: ok\n", codes[i], codes[j]);
		}
	}
	long long int Ns[] = { -2147483649LL, -2147483648LL, -129, -128, -1, 0, 1, 2, 127, 128, 32767, 32768,
		65535, 65536, 2147483647LL, 2147483648LL, 4294967295LL, 4294967296LL };
	for (int i=0; i<18; i++) {
		PRINT("%d:", i);
		for (int j=0; j<12; j++) {
			inter_type type = InterTypes__from_constructor_code(codes[j]);
			PRINT(" %d%d", InterTypes__literal_is_in_range(Ns[i], type),
				InterTypes__unsigned_literal_is_in_range(Ns[i], type));
		}
		PRINT("\n");
	}
	inter_type unk = InterTypes__unchecked();
	unk.underlying_constructor = 99;
	PRINT("bad constructor: %d ", InterTypes__constructor_code(unk));
	InterTypes__write_type(STDOUT, unk);
	PRINT("\n");
	inter_type tid1 = InterTypes__from_TID(AT, 0);
	inter_type tid2 = InterTypes__from_TID(AT, LIST_ITCONC);
	inter_type tid3 = InterTypes__from_TID(AT, 5000);
	PRINT("from TID: %d %d %d; to TID: %d\n", InterTypes__constructor_code(tid1), InterTypes__constructor_code(tid2),
		InterTypes__constructor_code(tid3), InterTypes__to_TID(AT, tid2));
	PRINT("of symbol s1: %d; expresses value %d\n", InterTypes__constructor_code(InterTypes__of_symbol(
		InterSymbolsTable__symbol_from_name(AT, T("s1")))),
		InterTypes__expresses_value(InterSymbolsTable__symbol_from_name(AT, T("s1"))));
	inter_symbol *aname = InterSymbolsTable__symbol_from_name(InterPackage__scope(main_p), T("a"));
	PRINT("of symbol a: %d; expresses value %d\n", InterTypes__constructor_code(InterTypes__of_symbol(aname)),
		InterTypes__expresses_value(aname));
}

/* ------------------------------------------------------------------------ */

int child_count = 0;

void dump_tree(inter_tree_node *P, int depth) {
	for (int i=0; i<depth; i++) PRINT("  ");
	PRINT("%F L%d\n", P, Inode__get_level(P));
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		if (InterTree__parent(C) != P) PRINT("BAD PARENT\n");
		dump_tree(C, depth+1);
	}
}

inter_tree_node *nop(inter_bookmark *IBM, inter_ti level, inter_ti tag) {
	return Inode__new_with_1_data_field(IBM, NOP_IST, tag, NULL, level);
}

void count_visitor(inter_tree *I, inter_tree_node *P, void *state) {
	int *c = (int *) state;
	(*c)++;
	PRINT(" %d", P->W.instruction[DATA_IFLD]);
}

void placement_tests(void) {
	section("node placement");
	inter_bookmark IBM = InterBookmark__at_end_of_this_package(b_p);
	LOG("bookmark $5\n", &IBM);
	inter_tree_node *n1 = nop(&IBM, 2, 1);
	NodePlacement__move_to_moving_bookmark(n1, &IBM);
	LOG("bookmark $5\n", &IBM);
	inter_tree_node *n2 = nop(&IBM, 2, 2);
	NodePlacement__move_to_moving_bookmark(n2, &IBM);
	inter_tree_node *n3 = nop(&IBM, 3, 3);
	NodePlacement__move_to_moving_bookmark(n3, &IBM);
	inter_tree_node *n4 = nop(&IBM, 4, 4);
	NodePlacement__move_to_moving_bookmark(n4, &IBM);
	inter_tree_node *n5 = nop(&IBM, 2, 5);
	NodePlacement__move_to_moving_bookmark(n5, &IBM);
	LOG("bookmark $5\n", &IBM);
	inter_bookmark before = InterBookmark__new(n2, BEFORE_NODEPLACEMENT);
	inter_tree_node *n6 = nop(&before, 2, 6);
	NodePlacement__move_to_moving_bookmark(n6, &before);
	LOG("before $5\n", &before);
	inter_bookmark first = InterBookmark__first_child_of(n2);
	inter_tree_node *n7 = nop(&first, 3, 7);
	NodePlacement__move_to_moving_bookmark(n7, &first);
	inter_bookmark imm = InterBookmark__immediately_after(n2);
	inter_tree_node *n8 = nop(&imm, 3, 8);
	NodePlacement__move_to_moving_bookmark(n8, &imm);
	inter_bookmark after4 = InterBookmark__after_this_node(n4);
	inter_tree_node *n9 = nop(&after4, 2, 9);
	NodePlacement__move_to_moving_bookmark(n9, &after4);
	inter_bookmark last = InterBookmark__last_child_of(n5);
	inter_tree_node *n10 = nop(&last, 3, 10);
	NodePlacement__move_to_moving_bookmark(n10, &last);
	inter_bookmark shifted = InterBookmark__shifted(&last, AS_FIRST_CHILD_OF_NODEPLACEMENT);
	LOG("shifted $5 package $6 baseline %d\n", &shifted, InterBookmark__package(&shifted), InterBookmark__baseline(&shifted));
	dump_tree(b_p->package_head, 0);
	PRINT("children of n2: 2nd %F 3rd %F\n", InterTree__second_child(n2), InterTree__third_child(n2));
	NodePlacement__move_to(n7, InterBookmark__after_this_node(n10));
	NodePlacement__remove(n3);
	PRINT("removed n3: parent %d\n", (InterTree__parent(n3) == NULL));
	NodePlacement__move_to(n3, InterBookmark__first_child_of(n9));
	NodePlacement__set_levels(n9, 6);
	dump_tree(b_p->package_head, 0);
	inter_bookmark rootbm = InterBookmark__at_start_of_this_repository(I);
	inter_tree_node *n11 = nop(&rootbm, 0, 11);
	NodePlacement__move_to_moving_bookmark(n11, &rootbm);
	PRINT("root first child %F\n", InterTree__first_child(I->root_node));
	inter_bookmark inpack = InterBookmark__at_start_of_this_repository(I);
	InterBookmark__move_into_package(&inpack, a_p);
	LOG("moved into a: $5 package $6 scope $4\n", &inpack, InterBookmark__package(&inpack), InterBookmark__scope(&inpack));
	InterBookmark__move_into_package(&inpack, I->root_package);
	LOG("moved into root: $5 package $6 scope $4\n", &inpack, InterBookmark__package(&inpack), InterBookmark__scope(&inpack));

	inter_bookmark seven = InterBookmark__at_end_of_this_package(b_p);
	inter_tree_node *p7 = nop(&seven, 2, 70);
	NodePlacement__move_to_moving_bookmark(p7, &seven);
	inter_bookmark inside7 = InterBookmark__first_child_of(p7);
	for (inter_ti i=1; i<=8; i++) {
		inter_tree_node *k = nop(&inside7, 3, 70+i);
		NodePlacement__move_to_moving_bookmark(k, &inside7);
	}
	PRINT("nth: %F %F %F %F %F %F %F\n", InterTree__first_child(p7), InterTree__second_child(p7),
		InterTree__third_child(p7), InterTree__fourth_child(p7), InterTree__fifth_child(p7),
		InterTree__sixth_child(p7), InterTree__seventh_child(p7));
	PRINT("last %F parent of last %F prev %F next %F\n", InterTree__last_child(p7),
		InterTree__parent(InterTree__last_child(p7)), InterTree__previous(InterTree__last_child(p7)),
		InterTree__next(InterTree__last_child(p7)));

	int count = 0;
	PRINT("traverse:");
	InterTree__traverse(I, count_visitor, &count, NULL, NOP_IST);
	PRINT(" (%d)\ntraverse b only:", count);
	count = 0;
	InterTree__traverse(I, count_visitor, &count, b_p, -PACKAGE_IST);
	PRINT(" (%d)\ntraverse root:", count);
	count = 0;
	InterTree__traverse_root_only(I, count_visitor, &count, NOP_IST);
	PRINT(" (%d)\n", count);

	section("extending");
	inter_bookmark ext = InterBookmark__at_end_of_this_package(c_p);
	inter_tree_node *e1 = nop(&ext, 2, 100);
	PRINT("e1 %F\n", e1);
	Inode__extend_instruction_by(e1, 3);
	e1->W.instruction[DATA_IFLD+3] = 0xabc;
	PRINT("e1 %F\n", e1);
	Log__set_aspect(INTER_MEMORY_DA, TRUE);
	inter_tree_node *last_node = NULL;
	for (int i=0; i<1200; i++) last_node = nop(&ext, 2, 200 + (inter_ti) i);
	PRINT("last %F\n", last_node);
	Inode__extend_instruction_by(last_node, 5000);
	PRINT("extended %d at %d\n", last_node->W.extent, last_node->W.index);
	inter_tree_node *after = nop(&ext, 2, 9999);
	PRINT("after %F\n", after);
	Inode__extend_instruction_by(after, 10000);
	PRINT("moved: extent %d at %d in room %d: %08x %08x %08x ... %08x preframe %08x\n", after->W.extent,
		after->W.index, after->W.in_room->allocation_id, after->W.instruction[0], after->W.instruction[1],
		after->W.instruction[2], after->W.instruction[10002], Inode__get_preframe(after, PREFRAME_SKIP_AMOUNT));
	inter_tree_node *later = nop(&ext, 2, 8888);
	PRINT("later %F in room %d\n", later, later->W.in_room->allocation_id);
	Log__set_aspect(INTER_MEMORY_DA, FALSE);
	PRINT("is %d isnt %d id %d; null: is %d isnt %d id %d level %d\n", Inode__is(e1, NOP_IST), Inode__isnt(e1, NOP_IST),
		Inode__get_construct_ID(e1), Inode__is(NULL, NOP_IST), Inode__isnt(NULL, NOP_IST),
		Inode__get_construct_ID(NULL), Inode__get_level(NULL));
	PRINT("vflag %d", Inode__get_vflag(e1));
	Inode__set_vflag(e1);
	PRINT(" %d preframe %08x\n", Inode__get_vflag(e1), Inode__get_preframe(e1, PREFRAME_ORIGIN_AND_VFLAG));
}

/* ------------------------------------------------------------------------ */

void error_tests(void) {
	section("errors");
	text_file_position tfp = TextFiles__at(Filenames__from_text(T("somewhere/file.intert")), 17);
	inter_error_location eloc = InterErrors__file_location(T("the line"), &tfp);
	InterErrors__issue_to(STDOUT, InterErrors__plain(T("plain error"), &eloc));
	InterErrors__issue_to(STDOUT, InterErrors__quoted(T("quoted error"), T("the quote"), &eloc));
	InterErrors__issue_to(STDOUT, InterErrors__plain(T("no location"), NULL));
	inter_error_location beloc = InterErrors__interb_location(Filenames__from_text(T("kit/arch.interb")), 0x1234);
	InterErrors__issue_to(STDOUT, InterErrors__quoted(T("binary error"), T("q"), &beloc));
	InterErrors__issue(InterErrors__plain(T("issued"), &eloc));
	inter_error_location nowhere = InterErrors__file_location(NULL, NULL);
	InterErrors__issue_to(STDOUT, InterErrors__plain(T("nowhere"), &nowhere));

	inter_bookmark IBM = InterBookmark__at_end_of_this_package(c_p);
	inter_tree_node *n = nop(&IBM, 2, 1);
	PRINT("no eloc: %d\n", (Inode__get_error_location(n) == NULL));
	Inode__attach_error_location(n, &eloc);
	PRINT("preframe %08x blame %f\n", Inode__get_preframe(n, PREFRAME_ORIGIN_AND_VFLAG), I->blame_errors_on_this_file);
	InterErrors__issue_to(STDOUT, Inode__error(n, T("node error"), T("nq")));
	Inode__set_vflag(n);
	Inode__attach_error_location(n, &beloc);
	PRINT("preframe %08x vflag %d blame %f\n", Inode__get_preframe(n, PREFRAME_ORIGIN_AND_VFLAG),
		Inode__get_vflag(n), I->blame_errors_on_this_file);
	InterErrors__issue_to(STDOUT, Inode__error(n, T("node error 2"), NULL));
	inter_error_location big = InterErrors__interb_location(Filenames__from_text(T("big.interb")), 0x7ffffff0);
	Inode__attach_error_location(n, &big);
	PRINT("preframe %08x\n", Inode__get_preframe(n, PREFRAME_ORIGIN_AND_VFLAG));
	InterErrors__issue_to(STDOUT, Inode__error(n, T("node error 3"), NULL));
	InterErrors__issue_to(STDOUT, Inode__error(NULL, T("null node"), NULL));

	section("text");
	PRINT("[");
	TextualInter__write_text(STDOUT, Str__new_from_wide_string(U"a\tb\nc\"d\\e\x00e9"));
	PRINT("]\n");
	const char *lits[] = { "\"plain\"", "\"esc\\t\\n\\\\\\\"\"", "\"bad\\x\"", "\"tab\there\"", "\"ctl\x01\"" };
	for (int i=0; i<5; i++) {
		TEMPORARY_TEXT(parsed)
		text_stream *S = T(lits[i]);
		inter_error_message *E = TextualInter__parse_literal_text(parsed, S, 1, Str__len(S)-2, NULL);
		PRINT("parse %d: [%S] ", i, parsed);
		if (E) InterErrors__issue_to(STDOUT, E); else PRINT("ok\n");
		DISCARD_TEXT(parsed)
	}
	PRINT("acceptable: %d %d %d %d\n", TextualInter__char_acceptable(9), TextualInter__char_acceptable(10),
		TextualInter__char_acceptable(13), TextualInter__char_acceptable(0x20));

	section("finding symbols");
	inter_symbols_table *AT = InterPackage__scope(a_p);
	inter_symbols_table *MT = InterPackage__scope(main_p);
	const char *names[] = { "/main/a/s2", "/main/a/", "/main/zz/q", "nosuch", "s1", "/main/a/s6" };
	for (int i=0; i<6; i++) {
		inter_error_message *E = NULL;
		inter_symbol *S = TextualInter__find_symbol_in_table(AT, NULL, T(names[i]), 0, &E);
		PRINT("find %s: ", names[i]);
		if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	}
	inter_error_message *E = NULL;
	inter_symbol *S = TextualInter__find_symbol_in_table(MT, NULL, T("a"), VARIABLE_IST, &E);
	PRINT("find a as variable: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	S = TextualInter__find_symbol_in_table(MT, NULL, T("a"), PACKAGE_IST, &E);
	PRINT("find a as package: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	S = TextualInter__find_symbol_in_table(AT, NULL, T("s1"), VARIABLE_IST, &E);
	PRINT("find s1 as variable: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	inter_bookmark IBM2 = InterBookmark__at_end_of_this_package(a_p);
	S = TextualInter__find_global_symbol(&IBM2, NULL, T("_plain"), PACKAGETYPE_IST, &E);
	PRINT("find global _plain: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	S = TextualInter__find_global_symbol(&IBM2, NULL, T("s1"), 0, &E);
	PRINT("find global s1: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	S = TextualInter__find_symbol(&IBM2, NULL, T("s2"), 0, &E);
	PRINT("find at bookmark s2: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	S = TextualInter__new_symbol(NULL, AT, T("s2"), &E);
	PRINT("new s2: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	S = TextualInter__new_symbol(NULL, MT, T("a"), &E);
	PRINT("new a: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);
	S = TextualInter__new_symbol(NULL, AT, T("newer"), &E);
	PRINT("new newer: ");
	if (E) InterErrors__issue_to(STDOUT, E); else show_symbol(S);

	section("transmigration cache");
	inter_symbol *s1 = InterSymbolsTable__symbol_from_name(AT, T("s1"));
	inter_symbol *s2 = InterSymbolsTable__symbol_from_name(AT, T("s2"));
	PRINT("known %d\n", (Transmigration__known_equivalent(s1) == NULL));
	Transmigration__learn_equivalent(s1, s2);
	PRINT("known %S\n", InterSymbol__identifier(Transmigration__known_equivalent(s1)));
	Transmigration__begin_cache_session();
	PRINT("known %d\n", (Transmigration__known_equivalent(s1) == NULL));

	section("metadata and provenance");
	PRINT("keys: %d %d %d\n", Metadata__valid_key(T("^key")), Metadata__valid_key(T("key")), Metadata__valid_key(T("")));
	PRINT("exists: %d\n", Metadata__exists(c_p, T("^meta")));
	text_provenance p0 = Provenance__nowhere();
	text_provenance p1 = Provenance__at_file_and_line(T("src/File.i6t"), 12);
	Provenance__advance_line(&p1, 3);
	Provenance__advance_line(&p0, 3);
	PRINT("p0 [");
	Provenance__write(STDOUT, p0);
	PRINT("] %d %d p1 [", Provenance__is_somewhere(p0), Provenance__get_line(p0));
	Provenance__write(STDOUT, p1);
	PRINT("] %d %d %f\n", Provenance__is_somewhere(p1), Provenance__get_line(p1), Provenance__get_filename(p1));
	Provenance__set_line(&p1, 99);
	PRINT("set %d\n", Provenance__get_line(p1));
}

/* ------------------------------------------------------------------------ */

void dump_file(filename *F) {
	FILE *fh = BinaryFiles__open_for_reading(F);
	int c, n = 0;
	while ((c = getc(fh)) != EOF) {
		PRINT("%02x", c);
		if (++n % 32 == 0) PRINT("\n"); else PRINT(" ");
	}
	PRINT("\n(%d bytes)\n", n);
	BinaryFiles__close(fh);
}

void dump_table(inter_symbols_table *T) {
	LOG("table $4:\n", T);
	LOOP_OVER_SYMBOLS_TABLE(S, T) {
		LOG("  $3 type %d flags %d wired %d", S, InterSymbol__get_type(S),
			InterSymbol__get_persistent_flags(S), Wiring__is_wired(S));
		if (Wiring__is_wired(S)) LOG(" to $3", Wiring__wired_to(S));
		if (Wiring__is_wired_to_name(S)) LOG(" to name %S", Wiring__wired_to_name(S));
		if (InterSymbol__definition(S)) LOG(" defined %F", InterSymbol__definition(S));
		PRINT(" [");
		SymbolAnnotation__write_annotations(STDOUT, InterTree__first_child(I->root_node), S);
		PRINT("]\n");
	}
}

void binary_tests(void) {
	section("binary write");
	I = InterTree__new();
	inter_symbols_table *globals = InterTree__global_scope(I);
	ptype_plain = InterSymbolsTable__symbol_from_name_creating(globals, T("_plain"));
	ptype_code = InterSymbolsTable__symbol_from_name_creating(globals, T("_code"));
	main_p = make_package(NULL, "main", ptype_plain, FALSE);
	a_p = make_package(main_p, "a", ptype_plain, FALSE);
	b_p = make_package(main_p, "b", ptype_plain, FALSE);
	c_p = make_package(a_p, "c", ptype_code, FALSE);
	inter_symbols_table *AT = InterPackage__scope(a_p);
	inter_symbols_table *BT = InterPackage__scope(b_p);
	inter_symbol *s1 = InterSymbolsTable__symbol_from_name_creating(AT, T("s1"));
	InterSymbol__set_translate(s1, T("Translated"));
	SymbolAnnotation__set_b(s1, ASSIMILATED_IANN, TRUE);
	SymbolAnnotation__set_b(s1, OBJECT_IANN, TRUE);
	SymbolAnnotation__set_i(s1, I6_GLOBAL_OFFSET_IANN, 77);
	inter_symbol *s2 = InterSymbolsTable__symbol_from_name_creating(AT, T("s2"));
	InterSymbol__set_flag(s2, MAKE_NAME_UNIQUE_ISYMF);
	InterSymbol__set_flag(s2, SPECULATIVE_ISYMF);
	inter_symbol *x = InterSymbolsTable__symbol_from_name_creating(BT, T("x"));
	inter_symbol *y = InterSymbolsTable__symbol_from_name_creating(BT, T("y"));
	Wiring__wire_to(x, s1);
	Wiring__wire_to(y, x);
	inter_symbol *lab = InterSymbolsTable__symbol_from_name_creating(InterPackage__scope(c_p), T(".here"));
	InterSymbol__make_label(lab);
	InterPackage__set_flag(a_p, USED_PACKAGE_FLAG);
	InterPackage__set_flag(b_p, MARK_PACKAGE_FLAG);
	InterPackage__set_persistent_flags(c_p, 0x82);
	TextualInter__write(STDOUT, I, NULL);
	filename *F = scratch_file("tree.interb");
	Log__set_aspect(INTER_FILE_READ_DA, TRUE);
	BinaryInter__write(F, I);
	dump_file(F);

	section("binary read");
	/* Not INTER_BINARY_DA: its log of a symbol with a translation crashes upstream (see the tests). */
	inter_tree *K = InterTree__new();
	BinaryInter__read(K, F);
	Log__set_aspect(INTER_FILE_READ_DA, FALSE);
	TextualInter__write(STDOUT, K, NULL);
	inter_tree *J = I;
	I = K;
	const char *urls[] = { "/main", "/main/a", "/main/b", "/main/a/c" };
	for (int i=0; i<4; i++) {
		inter_package *P = InterPackage__from_URL(K, T(urls[i]));
		describe_package(P);
		dump_table(InterPackage__scope(P));
	}
	dump_table(InterTree__global_scope(K));
	PRINT("trees %d %d share warehouse %d; next resource %d\n", J->allocation_id, K->allocation_id,
		(J->housed == K->housed), K->housed->next_free_resource_ID);
	filename *G = scratch_file("tree2.interb");
	BinaryInter__write(G, K);
	dump_file(G);
}

void truncated_tests(void) {
	section("truncated");
	filename *F = scratch_file("tree.interb");
	filename *G = scratch_file("truncated.interb");
	FILE *in = BinaryFiles__open_for_reading(F);
	FILE *out = BinaryFiles__open_for_writing(G);
	for (int i=0; i<60; i++) { int c = getc(in); if (c == EOF) break; putc(c, out); }
	BinaryFiles__close(in);
	BinaryFiles__close(out);
	inter_tree *K = InterTree__new();
	BinaryInter__read(K, G);
	PRINT("not reached\n");
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	BytecodeModule__start();
	BuildingModule__start();
	DL = STDOUT;
	Streams__enable_debugging(DL);
	scratch = Pathnames__from_text(T(argv[2]));
	if (strcmp(argv[1], "core") == 0) {
		version_tests();
		binary_word_tests();
		tree_tests();
		symbol_tests();
		wiring_tests();
		annotation_tests();
		pair_tests();
		type_tests();
		placement_tests();
		error_tests();
	} else if (strcmp(argv[1], "binary") == 0) {
		binary_tests();
	} else {
		truncated_tests();
	}
	DL = NULL;
	Foundation__end();
	return 0;
}
