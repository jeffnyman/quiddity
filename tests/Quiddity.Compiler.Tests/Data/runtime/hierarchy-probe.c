/* Probe of the runtime module's Chapter 2 (Emit, Hierarchy), compiled against the
 * oracle's inform7 split. It creates the emission tree, establishes the hierarchy, and
 * writes every hierarchy location and attachment point the compiler declares, then a few
 * inames and packages made through them, then the tree as textual Inter.
 *
 * Regenerate on Linux by compiling this file with oracle/inform7/*.c (clang, with the flags
 * in oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN) and running it with standard error sent
 * to standard output:
 *   hierarchy-probe > hierarchy-oracle.txt 2>&1
 *
 * No call with side effects appears among the arguments of a PRINT, since C leaves their
 * order of evaluation unspecified. */
#include "inform7.h"

static void req(location_requirement r) {
	PRINT(" req{sid=%S exact=%d notyet=%d type=%S encl=%d plug=%d}",
		(r.any_submodule_package_of_this_identity)?
			(r.any_submodule_package_of_this_identity->submodule_name):NULL,
		(r.this_exact_package)?1:0, r.this_exact_package_not_yet_created,
		r.any_package_of_this_type, r.any_enclosure, r.must_be_plug);
}

static void trans(name_translation t) {
	PRINT(" trans{to=%S uniq=%d", t.translate_to, t.then_make_unique);
	if (t.name_generator)
		PRINT(" gen=%d/%S/%S/%S", t.name_generator->ingen, t.name_generator->name_stem,
			t.name_generator->derived_prefix, t.name_generator->derived_suffix);
	PRINT(" derive=%d impose=%d}", t.derive, t.by_imposition);
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(argc, argv);
	BytecodeModule__start();
	BuildingModule__start();
	PipelineModule__start();
	inter_tree *I = Emit__create_emission_tree();
	Hierarchy__establish();
	PRINT("== hierarchy locations\n");
	for (int id = 0; id < NO_DEFINED_HL_VALUES; id++) {
		hierarchy_location *hl = I->site.shdata.HLs_indexed_by_id[id];
		if (hl == NULL) { PRINT("HL %d: undeclared\n", id); continue; }
		PRINT("HL %d: %S fn=%S datum=%S ptype=%S", hl->access_number, hl->access_name,
			hl->function_package_name, hl->datum_package_name, hl->package_type);
		trans(hl->trans);
		req(hl->requirements);
		PRINT("\n");
	}
	PRINT("== attachment points\n");
	for (int id = 0; id < NO_DEFINED_HAP_VALUES; id++) {
		hierarchy_attachment_point *hap = I->site.shdata.HAPs_indexed_by_id[id];
		if (hap == NULL) { PRINT("HAP %d: undeclared\n", id); continue; }
		PRINT("HAP %d: %S type=%S", hap->hap_id, hap->name_stem, hap->type);
		req(hap->requirements);
		PRINT("\n");
	}
	PRINT("== inames\n");
	int ids[] = { I7_VERSION_NUMBER_HL, SUBMAIN_HL, MEMORY_HEAP_SIZE_HL, SELF_HL, NULL_HL,
		MAX_POSITIVE_NUMBER_HL, NOTHING_HL, GPROPERTY_HL, -1 };
	for (int i = 0; ids[i] >= 0; i++) {
		inter_name *iname = Hierarchy__find(ids[i]);
		PRINT("find %d: %n\n", ids[i], iname);
	}
	package_request *pack = Hierarchy__completion_package(HEADINGS_HAP);
	inter_name *hid = Hierarchy__make_iname_in(HEADING_ID_HL, pack);
	Emit__numeric_constant(hid, 561);
	Hierarchy__apply_metadata(pack, HEADING_TEXT_MD_HL, Str__new_from_wide_string(U"Source text"));
	Hierarchy__apply_metadata_from_number(pack, HEADING_LEVEL_MD_HL, 0);
	PRINT("heading id: %n\n", hid);
	package_request *pack2 = Hierarchy__completion_package(DEBUGGING_ASPECTS_HAP);
	Hierarchy__apply_metadata(pack2, DEBUGGING_ASPECT_NAME_MD_HL, Str__new_from_wide_string(U"memory usage"));
	Hierarchy__apply_metadata_from_number(pack2, DEBUGGING_ASPECT_USED_MD_HL, 1);
	inter_name *ver = Hierarchy__find(I7_VERSION_NUMBER_HL);
	Emit__text_constant(ver, Str__new_from_wide_string(U"10.2.0"));
	Hierarchy__make_available(ver);
	inter_name *heap = Hierarchy__find(MEMORY_HEAP_SIZE_HL);
	Emit__numeric_constant(heap, 4096);
	Hierarchy__make_available(heap);
	inter_name *nn = Emit__named_numeric_constant_hex(Hierarchy__find(MAX_FRAME_SIZE_NEEDED_HL), 0x1234);
	Hierarchy__make_available(nn);
	PRINT("== arrays and configuration\n");
	inter_name *arr = Hierarchy__find(SUBMAIN_HL);
	inter_name *arr_iname = InterNames__explicitly_named(Str__new_from_wide_string(U"ProbeArray"),
		Hierarchy__completion_package(HEADINGS_HAP));
	packaging_state save = EmitArrays__begin_unchecked(arr_iname);
	EmitArrays__numeric_entry(17);
	EmitArrays__iname_entry(NULL);
	EmitArrays__null_entry();
	EmitArrays__text_entry(Str__new_from_wide_string(U"hello"));
	EmitArrays__dword_entry(Str__new_from_wide_string(U"xyzzy"));
	EmitArrays__plural_dword_entry(Str__new_from_wide_string(U"frobs"));
	for (int i=0; i<40; i++) EmitArrays__numeric_entry((inter_ti) (i*i));
	EmitArrays__end(save);
	PRINT("array: %n (submain %n)\n", arr_iname, arr);
	text_stream *UO = Str__new();
	RTUseOptions__uo_identifier(UO, Str__new_from_wide_string(U"BasicInformKit"),
		Str__new_from_wide_string(U"MAX_ARRAY"), FALSE);
	PRINT("uo identifier: %S\n", UO);
	RTUseOptions__define_config_constant(UO, 1000);
	text_stream *D1 = Str__new_from_wide_string(U" Constant FROB = {N} * 3 ; ");
	int r1 = RTUseOptions__handle_deprecated_definition(D1, TRUE, 7);
	PRINT("deprecated: %d\n", r1);
	text_stream *D2 = Str__new_from_wide_string(U"Constant GLOB=12;");
	int r2 = RTUseOptions__handle_deprecated_definition(D2, TRUE, 7);
	PRINT("deprecated: %d\n", r2);
	text_stream *D3 = Str__new_from_wide_string(U"Global x = 3;");
	int r3 = RTUseOptions__check_deprecated_definition(D3);
	PRINT("deprecated: %d\n", r3);
	text_stream *X = Interventions__expand_bracket_plus(
		Str__new_from_wide_string(U"[ Fn x; x = (y+1) + {z}; return x; ];"));
	PRINT("expanded: %S\n", X);
	PRINT("== tree\n");
	TextualInter__write(STDOUT, I, NULL);
	return 0;
}
