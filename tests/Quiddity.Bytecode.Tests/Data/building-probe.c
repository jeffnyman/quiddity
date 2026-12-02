/* Probe of building Chapters 1 and 3 (Building Module, Hierarchy Locations, Inter
 * Namespace, Inter Primitives, Large-Scale Structure, Location Requirements, Origins,
 * Packaging, Translation, Produce, Value Holsters), compiled against the oracle's inter
 * split. Its output is a transcript which BuildingProbeTests reproduces call by call.
 *
 * Regenerate on Linux by compiling this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN; inter's main renamed with objcopy, as for
 * the words probes) and running it with a mode, with standard error sent to standard
 * output:
 *   building-probe primitives > building-primitives-oracle.txt 2>&1
 *   building-probe tree > building-tree-oracle.txt 2>&1
 *   building-probe tree16 > building-tree16-oracle.txt 2>&1
 *
 * No call with side effects appears among the arguments of a PRINT, since C leaves their
 * order of evaluation unspecified. */
#include "inter.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

void section(const char *name) { PRINT("\n== %s\n", name); }

/* ------------------------------------------------------------------------ */

void primitive_tests(void) {
	section("show primitives");
	Primitives__show_primitives(STDOUT);
	section("primitive table");
	for (inter_ti bip = 1; bip <= EXTERNALCALL_BIP; bip++) {
		PRINT("%d %S terms=%d code=%d cats:", bip, Primitives__BIP_to_name(bip),
			Primitives__term_count(bip), Primitives__takes_code_blocks(bip));
		for (int i=0; i<Primitives__term_count(bip); i++)
			PRINT(" %d", Primitives__term_category(bip, i));
		PRINT(" back=%d\n", Primitives__name_to_BIP(Primitives__BIP_to_name(bip)));
	}
	PRINT("name 0: %S, name 98: %S, name 200: %S\n", Primitives__BIP_to_name(0),
		Primitives__BIP_to_name(98), Primitives__BIP_to_name(200));
	PRINT("BIP of !nosuch: %d, of plus: %d\n", Primitives__name_to_BIP(T("!nosuch")),
		Primitives__name_to_BIP(T("plus")));
	PRINT("xbip: terms=%d cat=%d code=%d\n", Primitives__term_count(10005),
		Primitives__term_category(10005, 1), Primitives__takes_code_blocks(10005));
	for (int a=0; a<=7; a++) {
		PRINT("arity %d: too great=%d", a, Primitives__arity_too_great_for_indirection(a));
		if (a <= 6) {
			inter_ti r = Primitives__BIP_for_indirect_call_returning_value(a);
			inter_ti v = Primitives__BIP_for_void_indirect_call(a);
			PRINT(" indirect=%S (%d %d) void=%S (%d %d)", Primitives__BIP_to_name(r),
				Primitives__is_BIP_for_indirect_call_returning_value(r),
				Primitives__is_BIP_for_void_indirect_call(r),
				Primitives__BIP_to_name(v),
				Primitives__is_BIP_for_indirect_call_returning_value(v),
				Primitives__is_BIP_for_void_indirect_call(v));
		}
		if ((a >= 2) && (a <= 5)) {
			inter_ti m = Primitives__BIP_for_message_send(a);
			PRINT(" message=%S", Primitives__BIP_to_name(m));
		}
		PRINT("\n");
	}
}

/* ------------------------------------------------------------------------ */

inter_tree *I = NULL;

void show_iname(const char *what, inter_name *iname) {
	PRINT("%s: %n", what, iname);
	text_stream *tr = InterNames__get_translation(iname);
	PRINT(" -> %S", InterNames__to_text(iname));
	PRINT(" [translation %S]", tr);
	package_request *R = InterNames__location(iname);
	PRINT(" in ");
	if (R) {
		LOG("$X", R);
	} else PRINT("nowhere");
	PRINT("\n");
}

void show_request(const char *what, package_request *R) {
	PRINT("%s: ", what);
	LOG("$X", R);
	PRINT(" type %S incarnate=%d\n", InterSymbol__identifier(R->eventual_type),
		(R->actual_package)?1:0);
}

void structure_tests(const char *arch_name) {
	section("begin new tree");
	I = InterTree__new();
	LargeScale__begin_new_tree(I);
	PRINT("main if exists: %d\n", (LargeScale__main_package_if_it_exists(I))?1:0);
	inter_package *M = LargeScale__main_package(I);
	PRINT("main: ");
	LOG("$6\n", M);
	PRINT("connectors if exists: %d\n", (LargeScale__connectors_package_if_it_exists(I))?1:0);
	PRINT("architecture if exists: %d\n", (LargeScale__architecture_package_if_it_exists(I))?1:0);
	PRINT("packaging at: ");
	LOG("$5\n", Packaging__at(I));
	PRINT("enclosure: ");
	LOG("$X\n", Packaging__enclosure(I));

	section("architecture");
	inter_architecture *A = Architectures__from_codename(T(arch_name));
	LargeScale__make_architectural_definitions(I, A);
	const char *names[] = { "WORDSIZE", "NULL", "self", "Object", "#classes_table",
		"nosuch", "DEBUG", "TARGET_ZCODE", "TARGET_GLULX", "Routine" };
	for (int i=0; i<10; i++) {
		inter_symbol *S = LargeScale__architectural_symbol(I, T(names[i]));
		PRINT("architectural %s: %S\n", names[i], (S)?InterSymbol__identifier(S):T("-"));
	}
	inter_symbol *W = LargeScale__find_architectural_symbol(I, T("WORDSIZE"));
	PRINT("veneer WORDSIZE before: %d\n", LargeScale__is_veneer_symbol(W));
	for (int i=0; i<10; i++) {
		inter_symbol *S = LargeScale__find_architectural_symbol(I, T(names[i]));
		PRINT("find %s: %S veneer=%d\n", names[i], (S)?InterSymbol__identifier(S):T("-"),
			LargeScale__is_veneer_symbol(S));
	}
	inter_symbol *again = LargeScale__find_architectural_symbol(I, T("self"));
	PRINT("self again: %S\n", InterSymbol__identifier(again));
	PRINT("veneer WORDSIZE after: %d\n", LargeScale__is_veneer_symbol(W));
	inter_symbol *ws = LargeScale__find_symbol_in_tree(I, T("WORDSIZE"));
	PRINT("find in tree WORDSIZE: %S\n", (ws)?InterSymbol__identifier(ws):T("-"));

	section("connectors");
	inter_package *C = LargeScale__ensure_connectors_package(I);
	LOG("$6\n", C);
	PRINT("connectors scope: %d\n", (LargeScale__connectors_scope(I))?1:0);
	PRINT("main scope: %d\n", (LargeScale__main_scope(I))?1:0);

	section("package types");
	const char *ptypes[] = { "_plain", "_code", "_linkage", "_function", "_new", "_plain" };
	for (int i=0; i<6; i++) {
		inter_symbol *pt = LargeScale__package_type(I, T(ptypes[i]));
		PRINT("%s: %S enclosing=%d\n", ptypes[i], InterSymbol__identifier(pt),
			LargeScale__package_type_enclosing(pt));
	}
	PRINT("enclosing NULL: %d\n", LargeScale__package_type_enclosing(NULL));

	section("pragmas and origins");
	LargeScale__emit_pragma(I, T("Inform6"), T("$MAX_STATIC_DATA=180000"));
	LargeScale__emit_pragma(I, T("target"), T("other"));
	const char *fns[] = { "a.i6t", "b.i6t", "a.i6t", "a.i6t", "-", "", "c/d.i6t", "b.i6t" };
	for (int i=0; i<8; i++) {
		inter_symbol *o = Origins__filename_to_origin(I, T(fns[i]));
		PRINT("origin of '%s': %S\n", fns[i], (o)?InterSymbol__identifier(o):T("-"));
	}

	section("modules");
	submodule_identity *s1 = LargeScale__register_submodule_identity(T("properties"));
	submodule_identity *s2 = LargeScale__register_submodule_identity(T("kinds"));
	submodule_identity *s3 = LargeScale__register_submodule_identity(T("properties"));
	PRINT("same identity: %d %d\n", (s1 == s3)?1:0, (s1 == s2)?1:0);
	package_request *g1 = LargeScale__generic_submodule(I, s1);
	package_request *g2 = LargeScale__generic_submodule(I, s1);
	package_request *g3 = LargeScale__synoptic_submodule(I, s2);
	package_request *g4 = LargeScale__completion_submodule(I, s1);
	PRINT("same request: %d\n", (g1 == g2)?1:0);
	show_request("generic properties", g1);
	show_request("synoptic kinds", g3);
	show_request("completion properties", g4);
	module_request *MR = LargeScale__module_request(I, T("generic"));
	module_request *MR2 = LargeScale__module_request(I, T("generic"));
	PRINT("same module: %d\n", (MR == MR2)?1:0);
	module_request *MX = LargeScale__module_request(I, T("extra"));
	package_request *x1 = LargeScale__request_submodule_of(I, MX, s2);
	show_request("extra kinds", x1);
	Packaging__incarnate(g1);
	show_request("generic properties incarnate", g1);
	PRINT("text literal type: ");
	inter_type tlt = LargeScale__text_literal_type(I);
	InterTypes__write_type(STDOUT, tlt);
	PRINT("\n");
	inter_type tlt2 = LargeScale__text_literal_type(I);
	PRINT("again: ");
	InterTypes__write_type(STDOUT, tlt2);
	PRINT("\n");
}

/* ------------------------------------------------------------------------ */

inter_name_generator *gen_m = NULL;

void name_tests(void) {
	section("inames");
	package_request *P = LargeScale__generic_submodule(I,
		LargeScale__register_submodule_identity(T("names")));
	inter_name *a = InterNames__explicitly_named(T("alpha"), P);
	show_iname("explicit", a);
	inter_name *a2 = InterNames__explicitly_named(T("alpha"), P);
	show_iname("explicit again", a2);
	gen_m = InterNames__multiple_use_generator(NULL, T("thing"), NULL);
	inter_name *m1 = InterNames__generated_in(gen_m, -1, EMPTY_WORDING, P);
	inter_name *m2 = InterNames__generated_in(gen_m, -1, EMPTY_WORDING, P);
	inter_name *m3 = InterNames__generated_in(gen_m, 17, EMPTY_WORDING, P);
	show_iname("multiple 1", m1);
	show_iname("multiple 2", m2);
	show_iname("multiple fixed", m3);
	inter_name_generator *gen_p = InterNames__multiple_use_generator(T("PX_"), NULL, NULL);
	inter_name_generator *gen_s = InterNames__multiple_use_generator(NULL, NULL, T("_SX"));
	inter_name *d1 = InterNames__derived(gen_p, m1, EMPTY_WORDING);
	inter_name *d2 = InterNames__derived(gen_s, a, EMPTY_WORDING);
	show_iname("derived prefix", d1);
	show_iname("derived suffix", d2);
	inter_name *longn = InterNames__explicitly_named(
		T("a_very_long_name_indeed_which_goes_on_and_on"), P);
	inter_name *d3 = InterNames__derived(gen_p, longn, EMPTY_WORDING);
	show_iname("derived long", d3);

	section("memos");
	wording W1 = Feeds__feed_C_string(U"the Blue Lagoon of Doom");
	wording W2 = Feeds__feed_C_string(U"supercalifragilisticexpialidociousandthensome word "
		U"another thing here which runs on past thirty two characters");
	wording W3 = Feeds__feed_C_string(U"x-ray, 17 \"quoted\" (bracket)");
	inter_name *n1 = InterNames__explicitly_named_with_memo(T("I"), P, W1, 28);
	show_iname("memo 1", n1);
	inter_name *n2 = InterNames__explicitly_named_with_memo(T("K"), P, W2, 28);
	show_iname("memo 2", n2);
	inter_name *n3 = InterNames__explicitly_named_with_memo(T("long_stem_here"), P, W1, 18);
	show_iname("memo 3", n3);
	inter_name *n4 = InterNames__generated_in(gen_m, -1, W3, P);
	show_iname("memo 4", n4);
	inter_name *n5 = InterNames__explicitly_named_with_memo(T("Q"), P, W3, 10);
	show_iname("memo 5", n5);

	section("iname operations");
	PRINT("defined: %d\n", InterNames__is_defined(a));
	InterNames__set_flag(a, MAKE_NAME_UNIQUE_ISYMF);
	InterNames__clear_flag(a, MAKE_NAME_UNIQUE_ISYMF);
	InterNames__set_translation(m1, T("TRANSLATED"));
	show_iname("translated", m1);
	InterNames__annotate_i(a, C_ARRAY_ADDRESS_IANN, 42);
	InterNames__annotate_b(m2, PRIVATE_IANN, 1);
	PRINT("annotations: %d %d\n", InterNames__read_annotation(a, C_ARRAY_ADDRESS_IANN),
		InterNames__read_annotation_b(m2, PRIVATE_IANN));
	InterNames__annotate_w(m3, APPEND_IANN, W1);
	PRINT("scope of a: ");
	LOG("$4\n", InterNames__scope(a));
	PRINT("housed in function: %d\n", Packaging__housed_in_function(I, a));
	inter_name *fn = Packaging__function(I, InterNames__explicitly_named(T("my_fn"), P), T("MyFn"));
	show_iname("function", fn);
	PRINT("housed in function: %d\n", Packaging__housed_in_function(I, fn));
	inter_name *fn2 = Packaging__function(I, InterNames__explicitly_named(T("other_fn"), P), NULL);
	show_iname("function 2", fn2);
	inter_name *dt = Packaging__datum_text(I, InterNames__explicitly_named(T("my_data"), P), T("DATUM"));
	show_iname("datum", dt);
	inter_name *w1 = Packaging__make_iname_within(P, T("stem"));
	inter_name *w2 = Packaging__make_iname_within(P, T("stem"));
	inter_name *w3 = Packaging__make_iname_within(P, T("other"));
	show_iname("within 1", w1);
	show_iname("within 2", w2);
	show_iname("within 3", w3);
	inter_name *plug = InterNames__explicitly_named_plug(I, T("ExternalThing"));
	show_iname("plug", plug);
}

/* ------------------------------------------------------------------------ */

void hierarchy_tests(void) {
	section("hierarchy");
	submodule_identity *sid = LargeScale__register_submodule_identity(T("hl"));
	package_request *HP = LargeScale__generic_submodule(I, sid);
	location_requirement in_hp = LocationRequirements__this_package(HP);
	HierarchyLocations__con(I, 1, T("HL_CONSTANT"), in_hp);
	HierarchyLocations__ctr(I, 2, T("HL_TRANSLATED"), Translation__to(T("HL_TR")), in_hp);
	HierarchyLocations__fun(I, 3, T("hl_fn"), Translation__to(T("HlFn")), in_hp);
	HierarchyLocations__dat(I, 4, T("hl_datum"), Translation__to(T("HlDatum")), in_hp);
	HierarchyLocations__con(I, 5, T("HL_PLUG"), LocationRequirements__plug());
	HierarchyLocations__con(I, 6, T("HL_ARCH"), LocationRequirements__architectural_package(I));
	HierarchyLocations__con(I, 7, T("HL_GENERIC"), LocationRequirements__generic_submodule(I, sid));
	HierarchyLocations__con(I, 8, T("HL_SYNOPTIC"), LocationRequirements__synoptic_submodule(I, sid));
	HierarchyLocations__con(I, 9, T("HL_COMPLETION"), LocationRequirements__completion_submodule(I, sid));
	HierarchyLocations__ctr(I, 10, T("HL_UNIQUE"), Translation__uniqued(), in_hp);
	HierarchyLocations__ctr(I, 11, T("HL_TO_UNIQUE"), Translation__to_uniqued(T("HLU")), in_hp);
	for (int id=1; id<=11; id++) {
		inter_name *iname = HierarchyLocations__iname(I, id);
		TEMPORARY_TEXT(what)
		WRITE_TO(what, "HL %d", id);
		PRINT("%S: ", what);
		show_iname("", iname);
		inter_name *again = HierarchyLocations__iname(I, id);
		PRINT("  same again: %d\n", (again == iname)?1:0);
		DISCARD_TEXT(what)
	}
	inter_name *by_name = HierarchyLocations__name_to_iname(I, T("HL_CONSTANT"));
	PRINT("by name: %d\n", (by_name == HierarchyLocations__iname(I, 1))?1:0);
	PRINT("unknown name: %d\n", (HierarchyLocations__name_to_iname(I, T("HL_NOSUCH")))?1:0);
	inter_name *f1 = HierarchyLocations__find_by_name(I, T("HL_TRANSLATED"));
	show_iname("find existing", f1);
	inter_name *f2 = HierarchyLocations__find_by_name(I, T("NewExtern"));
	show_iname("find new", f2);
	inter_name *f3 = HierarchyLocations__find_by_name(I, T("NewExtern"));
	PRINT("find again same: %d\n", (f2 == f3)?1:0);
	inter_name *f4 = HierarchyLocations__find_by_implied_name(I, T("Implied"), T("MyKit"));
	show_iname("implied", f4);
	inter_name *f5 = HierarchyLocations__find_by_implied_name(I, T("HL_CONSTANT"), T("MyKit"));
	show_iname("implied existing", f5);

	section("hierarchy in packages");
	inter_symbol *pt = LargeScale__package_type(I, T("_thing"));
	location_requirement any_thing = LocationRequirements__any_package_of_type(T("_thing"));
	HierarchyLocations__con(I, 20, T("thing_id"), any_thing);
	HierarchyLocations__ctr(I, 21, T("thing_tr"), Translation__to(T("ThingTR")), any_thing);
	HierarchyLocations__fun(I, 22, T("thing_fn"), Translation__to(T("ThingFn")), any_thing);
	HierarchyLocations__ctr(I, 23, T("thing_gen"), Translation__generate(T("TG")), any_thing);
	HierarchyLocations__ctr(I, 24, T("thing_pre"), Translation__prefix(T("Pre_")), any_thing);
	HierarchyLocations__ctr(I, 25, T("thing_suf"), Translation__suffix(T("_Suf")), any_thing);
	HierarchyLocations__ctr(I, 26, T("thing_imp"), Translation__imposed(), any_thing);
	HierarchyLocations__ctr(I, 27, T(""), Translation__to(T("EmptyAccess")), any_thing);
	HierarchyLocations__ctr(I, 28, T("thing_gen_u"), Translation__generate(T("TGU")), any_thing);
	HierarchyLocations__pkg(I, 29, T("thing_sub"), T("_subthing"), any_thing);
	HierarchyLocations__pkg(I, 30, T("encl_sub"), T("_esub"), LocationRequirements__any_enclosure());
	HierarchyLocations__ctr(I, 31, T("encl_name"), Translation__same(), LocationRequirements__any_enclosure());
	package_request *TP = Packaging__request(I,
		InterNames__explicitly_named(T("thing1"), HP), pt);
	package_request *TP2 = Packaging__request(I,
		InterNames__explicitly_named(T("thing2"), HP), pt);
	wording W = Feeds__feed_C_string(U"golden key");
	inter_name *i20 = HierarchyLocations__make_iname_in(I, 20, TP);
	show_iname("make in", i20);
	inter_name *i21 = HierarchyLocations__make_iname_with_memo(I, 21, TP, W);
	show_iname("with memo", i21);
	inter_name *i22 = HierarchyLocations__make_iname_in(I, 22, TP);
	show_iname("function", i22);
	inter_name *i23 = HierarchyLocations__make_iname_with_memo_and_value(I, 23, TP, W, 5);
	show_iname("generated value", i23);
	inter_name *i23b = HierarchyLocations__make_iname_with_memo(I, 23, TP2, W);
	show_iname("generated", i23b);
	inter_name *i23c = HierarchyLocations__make_iname_with_shorter_memo(I, 23, TP2, W);
	show_iname("generated shorter", i23c);
	inter_name *i23d = HierarchyLocations__make_iname_with_shorter_memo_and_value(I, 23, TP2, W, 9);
	show_iname("generated shorter value", i23d);
	inter_name *i24 = HierarchyLocations__derive_iname_in(I, 24, i20, TP);
	show_iname("derived prefix", i24);
	inter_name *i25 = HierarchyLocations__derive_iname_in_translating(I, 25, i21, TP);
	show_iname("derived suffix translating", i25);
	inter_name *i25b = HierarchyLocations__derive_iname_in_translating(I, 25, i20, TP2);
	show_iname("derived suffix translating untranslated", i25b);
	inter_name *i26 = HierarchyLocations__make_iname_with_specific_translation(I, 26, T("Imposed_Name"), TP);
	show_iname("imposed", i26);
	inter_name *i27 = HierarchyLocations__make_iname_in(I, 27, TP2);
	show_iname("empty access", i27);
	inter_name *i28 = HierarchyLocations__make_iname_with_memo(I, 28, TP2, W);
	show_iname("generated with memo", i28);
	package_request *sub = HierarchyLocations__subpackage(I, 29, TP);
	show_request("subpackage", sub);
	package_request *esub = HierarchyLocations__subpackage(I, 30, TP);
	show_request("enclosure subpackage", esub);
	inter_name *i31 = HierarchyLocations__make_iname_in(I, 31, HP);
	show_iname("enclosure name", i31);
	PRINT("HL 20 by id: %S\n", HierarchyLocations__id_to_HL(I, 20)->access_name);
	PRINT("HL thing_id by name: %d\n", (HierarchyLocations__name_to_HL(I, T("thing_id")))?1:0);

	section("attachment points");
	HierarchyLocations__att(I, 0, T("att"), T("_attached"), LocationRequirements__local_submodule(sid));
	package_request *a1 = HierarchyLocations__attach_new_package(I, NULL, NULL, 0);
	show_request("attached 1", a1);
	package_request *a2 = HierarchyLocations__attach_new_package(I, NULL, NULL, 0);
	show_request("attached 2", a2);
	module_request *MX = LargeScale__module_request(I, T("extra"));
	package_request *a3 = HierarchyLocations__attach_new_package(I, MX, NULL, 0);
	show_request("attached 3", a3);
	HierarchyLocations__att(I, 0, T("exact"), T("_attached"), LocationRequirements__this_package(TP));
	package_request *a4 = HierarchyLocations__attach_new_package(I, NULL, NULL, 0);
	show_request("attached 4", a4);
	HierarchyLocations__att(I, 0, T("typed"), T("_attached"), LocationRequirements__any_package_of_type(T("_thing")));
	package_request *a5 = HierarchyLocations__attach_new_package(I, NULL, TP2, 0);
	show_request("attached 5", a5);
	package_request *a6 = HierarchyLocations__attach_new_package(I, NULL, TP2, 0);
	show_request("attached 6", a6);
	Packaging__incarnate(a6);
	show_request("attached 6 incarnate", a6);
}

/* ------------------------------------------------------------------------ */

void code_tests(void) {
	section("constants");
	package_request *P = LargeScale__generic_submodule(I,
		LargeScale__register_submodule_identity(T("code")));
	inter_name *c1 = InterNames__explicitly_named(T("ONE"), P);
	Produce__numeric_constant(I, c1, K_value, 1);
	inter_name *c2 = InterNames__explicitly_named(T("BIG"), P);
	Produce__numeric_constant(I, c2, NULL, 0x7fffffff);
	inter_name *c3 = InterNames__explicitly_named(T("ALIAS"), P);
	Produce__symbol_constant(I, c3, K_value, InterNames__to_symbol(c1));
	PRINT("ONE defined: %d\n", InterNames__is_defined(c1));

	section("function");
	Log__set_aspect(PACKAGING_DA, TRUE);
	inter_name *fn = Packaging__function(I, InterNames__explicitly_named(T("demo_fn"), P), T("Demo"));
	packaging_state save;
	inter_package *body = Produce__function_body(I, &save, fn);
	Log__set_aspect(PACKAGING_DA, FALSE);
	PRINT("body: ");
	LOG("$6\n", body);
	PRINT("open: %d level %d\n", Produce__function_body_is_open(I), Produce__level(I));
	inter_symbol *x = Produce__local(I, K_value, T("x"), T("the x"));
	inter_symbol *y = Produce__local(I, NULL, T("y"), NULL);
	inter_symbol *z = Produce__local(I, NULL, T("x"), T(""));
	PRINT("locals: %S %S %S\n", InterSymbol__identifier(x), InterSymbol__identifier(y),
		InterSymbol__identifier(z));
	PRINT("local exists x: %d nosuch: %d\n", (Produce__local_exists(I, T("x")))?1:0,
		(Produce__local_exists(I, T("nosuch")))?1:0);
	inter_symbol *L1 = Produce__reserve_label(I, T("loop"));
	inter_symbol *L2 = Produce__reserve_label(I, T(".loop"));
	inter_symbol *L3 = Produce__reserve_label(I, T(".exit"));
	PRINT("labels: %S %S same=%d\n", InterSymbol__identifier(L1), InterSymbol__identifier(L3),
		(L1 == L2)?1:0);

	Produce__place_label(I, L1);
	Produce__inv_primitive(I, STORE_BIP);
	Produce__down(I);
		Produce__ref_symbol(I, K_value, x);
		Produce__val(I, K_value, InterValuePairs__number(10));
	Produce__up(I);
	Produce__inv_primitive(I, IF_BIP);
	Produce__down(I);
		Produce__inv_primitive(I, GT_BIP);
		Produce__down(I);
			Produce__val_symbol(I, K_value, x);
			Produce__val_iname(I, K_value, c1);
		Produce__up(I);
		Produce__code(I);
		Produce__down(I);
			Produce__inv_primitive(I, PRINT_BIP);
			Produce__down(I);
				Produce__val_text(I, T("Hello \"world\"\n"));
			Produce__up(I);
			Produce__inv_primitive(I, PRINTCHAR_BIP);
			Produce__down(I);
				Produce__val_char(I, 'A');
			Produce__up(I);
			Produce__inv_primitive(I, PRINTNUMBER_BIP);
			Produce__down(I);
				Produce__val_real(I, 3.25);
			Produce__up(I);
			Produce__inv_primitive(I, PRINTNUMBER_BIP);
			Produce__down(I);
				Produce__val_real_from_text(I, T("$+1.5e3"));
			Produce__up(I);
			Produce__inv_primitive(I, PRINTDWORD_BIP);
			Produce__down(I);
				Produce__val_dword(I, T("xyzzy"));
			Produce__up(I);
			Produce__inv_primitive(I, JUMP_BIP);
			Produce__down(I);
				Produce__lab(I, L3);
			Produce__up(I);
		Produce__up(I);
	Produce__up(I);
	PRINT("level now %d\n", Produce__level(I));
	Produce__inv_primitive(I, WHILE_BIP);
	Produce__down(I);
		Produce__val_nothing(I);
		Produce__code(I);
		Produce__down(I);
			Produce__push(I, c1);
			Produce__pull(I, c2);
			Produce__rtrue(I);
			PRINT("level inside %d\n", Produce__level(I));
			Produce__set_level_to_current_code_block_plus(I, 1);
			PRINT("level reset %d\n", Produce__level(I));
		Produce__up(I);
	Produce__up(I);
	Produce__inv_call_iname(I, fn);
	Produce__down(I);
		Produce__val(I, K_value, InterValuePairs__number(1));
	Produce__up(I);
	Produce__inv_indirect_call(I, 2);
	Produce__down(I);
		Produce__val_iname(I, K_value, fn);
		Produce__val(I, K_value, InterValuePairs__number(2));
		Produce__val(I, K_value, InterValuePairs__number(3));
	Produce__up(I);
	Produce__inv_assembly(I, T("@nop"));
	Produce__inv_assembly(I, T("@add"));
	Produce__down(I);
		Produce__val(I, K_value, InterValuePairs__number(1));
		Produce__val(I, K_value, InterValuePairs__number(2));
		Produce__assembly_marker(I, ASM_ARROW_ASMMARKER);
		Produce__ref_symbol(I, K_value, y);
		Produce__assembly_marker(I, ASM_RTRUE_ASMMARKER);
	Produce__up(I);
	Produce__inv_primitive(I, SEQUENTIAL_BIP);
	Produce__down(I);
		Produce__evaluation(I);
		Produce__down(I);
			Produce__val(I, K_value, InterValuePairs__number(5));
		Produce__up(I);
		Produce__reference(I);
		Produce__down(I);
			Produce__ref_symbol(I, K_value, y);
		Produce__up(I);
	Produce__up(I);
	Produce__cast(I, NULL, NULL);
	Produce__provenance(I, Provenance__at_file_and_line(T("demo.i6t"), 12));
	Produce__place_label(I, L3);
	Produce__rfalse(I);
	PRINT("level end %d\n", Produce__level(I));
	PRINT("start bookmark: ");
	LOG("$5\n", Produce__function_body_start_bookmark(I));
	Produce__end_function_body(I);
	Packaging__exit(I, save);
	PRINT("open after: %d\n", Produce__function_body_is_open(I));

	section("function without save");
	inter_name *fn2 = Packaging__function(I, InterNames__explicitly_named(T("bare_fn"), P), NULL);
	packaging_state save2 = Packaging__enter_home_of(fn2);
	Produce__function_body(I, NULL, fn2);
	Produce__inv_primitive(I, RETURN_BIP);
	Produce__down(I);
		Produce__val(I, K_value, InterValuePairs__number(7));
	Produce__up(I);
	Produce__end_function_body(I);
	Packaging__exit(I, save2);

	section("bubbles and subpackages");
	packaging_state s3 = Packaging__enter(P);
	inter_bookmark b = Packaging__bubble(I);
	PRINT("bubble: ");
	LOG("$5\n", &b);
	inter_package *sp = Produce__make_subpackage(Packaging__at(I), T("subby"),
		LargeScale__package_type(I, T("_plain")));
	LOG("$6\n", sp);
	Produce__comment(I, T("A comment here."));
	Packaging__exit(I, s3);
	PRINT("baseline of at: %d\n", Produce__baseline(Packaging__at(I)));
	PRINT("baseline of NULL: %d\n", Produce__baseline(NULL));

	section("holsters");
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	PRINT("allowed: %d\n", Holsters__value_pair_allowed(&VH));
	inter_pair p0 = Holsters__unholster_to_pair(&VH);
	PRINT("unholstered default: %08x %08x provided %d\n", p0.data_format, p0.data_content,
		VH.vhmode_provided);
	value_holster VH2 = Holsters__new(INTER_VOID_VHMODE);
	PRINT("allowed void: %d\n", Holsters__value_pair_allowed(&VH2));
	Holsters__holster_pair(&VH2, InterValuePairs__number(99));
	inter_pair p1 = Holsters__unholster_to_pair(&VH2);
	PRINT("unholstered: %08x %08x provided %d\n", p1.data_format, p1.data_content,
		VH2.vhmode_provided);
	value_holster VH3 = Holsters__new(INTER_VAL_VHMODE);
	PRINT("allowed val: %d\n", Holsters__value_pair_allowed(&VH3));
	inter_name *fn3 = Packaging__function(I, InterNames__explicitly_named(T("holster_fn"), P), NULL);
	packaging_state save3;
	Produce__function_body(I, &save3, fn3);
	Holsters__holster_pair(&VH3, InterValuePairs__number(12));
	Holsters__unholster_to_code_val(I, &VH3);
	PRINT("provided after code val: %d\n", VH3.vhmode_provided);
	Holsters__unholster_to_code_val(I, &VH3);
	value_holster VH4 = Holsters__new(INTER_VAL_VHMODE);
	Holsters__unholster_to_code_val(I, &VH4);
	PRINT("provided after default code val: %d\n", VH4.vhmode_provided);
	Produce__end_function_body(I);
	Packaging__exit(I, save3);
}

void final_dump(void) {
	section("textual inter");
	TextualInter__write(STDOUT, I, NULL);
	section("primitives indexed");
	Primitives__index_primitives_in_tree(I);
	inter_symbol *pr = Primitives__from_BIP(I, PLUS_BIP);
	PRINT("plus: %S bip %d\n", InterSymbol__identifier(pr), Primitives__to_BIP(I, pr));
	inter_symbol *dn = Primitives__declare_one_named(I, Packaging__at(I), T("!nosuch"));
	PRINT("declare nosuch: %d\n", (dn)?1:0);
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	WordsModule__start();
	ArchModule__start();
	BytecodeModule__start();
	BuildingModule__start();
	DL = STDOUT;
	Streams__enable_debugging(DL);
	if (strcmp(argv[1], "primitives") == 0) {
		primitive_tests();
	} else {
		const char *arch = (strcmp(argv[1], "tree16") == 0)?"16d":"32";
		structure_tests(arch);
		name_tests();
		hierarchy_tests();
		code_tests();
		final_dump();
	}
	DL = NULL;
	Foundation__end();
	return 0;
}
