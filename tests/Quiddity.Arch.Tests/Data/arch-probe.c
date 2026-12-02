/* Probe of the arch module, compiled against the oracle's inter split (inter
 * includes the arch module without the if module, so the dialogue feature has no
 * activation function). Its output is a transcript which ArchProbeTests reproduces
 * call by call.
 *
 * Regenerate on Linux by compiling this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN; inter's main renamed with objcopy,
 * as for the words probes) and running it, with standard error sent to standard
 * output, > arch-oracle.txt. */
#include "inter.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

void show_tri(int x) { WRITE_TO(STDOUT, "%s", (x == TRUE)?"yes":((x == FALSE)?"no":"n/a")); }

void dump_vm(target_vm *VM) {
	WRITE_TO(STDOUT, "%S\tarch=%S\tv=%v\ttrans=%S\tunblorbed=%S\tblorbed=%S\timage=%S\tinterp=%S\tifiction=%S\tfamily=%S\tfloat=%d\tlocals=%d\topts=%d",
		VM->full_format, VM->architecture->shorthand, &(VM->version), VM->transpiled_extension,
		VM->VM_unblorbed_extension, VM->VM_blorbed_extension, VM->VM_image,
		VM->default_browser_interpreter, VM->iFiction_format_name, VM->transpiler_family,
		VM->supports_floating_point, VM->max_locals, LinkedLists__len(VM->format_options));
	text_stream *opt;
	LOOP_OVER_LINKED_LIST(opt, text_stream, VM->format_options) WRITE_TO(STDOUT, " [%S]", opt);
	WRITE_TO(STDOUT, "\t16=%d\tdebug=%d\tfp=%d\tlocals15=%d\tlocals16=%d\tlocals256=%d\tlocals257=%d",
		TargetVMs__is_16_bit(VM), TargetVMs__debug_enabled(VM), TargetVMs__supports_floating_point(VM),
		TargetVMs__allow_this_many_locals(VM, 15), TargetVMs__allow_this_many_locals(VM, 16),
		TargetVMs__allow_this_many_locals(VM, 256), TargetVMs__allow_this_many_locals(VM, 257));
	const char *settings[] = { "MAX_LOCAL_VARIABLES", "max_local_variables", "DICT_CHAR_SIZE",
		"DICT_WORD_SIZE", "MAX_STATIC_DATA", 0 };
	for (int i=0; settings[i]; i++)
		WRITE_TO(STDOUT, "\t%s=%d", settings[i], TargetVMs__allow_memory_setting(VM, T(settings[i])));
	WRITE_TO(STDOUT, "\n");
}

void architectures(void) {
	WRITE_TO(STDOUT, "== architectures\n");
	inter_architecture *A;
	LOOP_OVER(A, inter_architecture) {
		pathname *P = Pathnames__from_text(T("Kits/BasicInformKit"));
		WRITE_TO(STDOUT, "%S\t16=%d\tdebug=%d\t%f\t%f\n", Architectures__to_codename(A),
			Architectures__is_16_bit(A), Architectures__debug_enabled(A),
			Architectures__canonical_binary(P, A), Architectures__canonical_textual(NULL, A));
	}
	const char *names[] = { "16", "16D", "32d", "32", "64", "", "16 ", "d", 0 };
	for (int i=0; names[i]; i++) {
		for (int hint = 0; hint <= 2; hint++) {
			int h = (hint == 2)?NOT_APPLICABLE:hint;
			inter_architecture *B = Architectures__from_codename_with_hint(T(names[i]), h);
			WRITE_TO(STDOUT, "'%s' hint ", names[i]); show_tri(h);
			WRITE_TO(STDOUT, ": %S\n", (B)?(B->shorthand):T("(none)"));
		}
		inter_architecture *C = Architectures__from_codename(T(names[i]));
		WRITE_TO(STDOUT, "'%s': %S\n", names[i], (C)?(C->shorthand):T("(none)"));
	}
}

void vms(void) {
	WRITE_TO(STDOUT, "== vms\n");
	target_vm *VM;
	LOOP_OVER(VM, target_vm) dump_vm(VM);
}

void finding(void) {
	WRITE_TO(STDOUT, "== finding\n");
	const char *formats[] = { "", "Inform6", "inform6", "Inform6/16", "Inform6/16d", "Inform6/32d",
		"Inform6/32", "Inform6/v8", "Inform6/16/v5", "Inform6/V5", "Inform6/v3", "Inform6/v3.1",
		"Inform6/v3.1.0", "Inform6/v3.2", "Inform6/v2.9.3", "Inform6/16/v3.1.2", "C", "C/32d", "C/16",
		"C/32d/no-halt/stack=240", "C/32d/stack=240/no-halt", "C/32d/no-halt/stack=240",
		"C//32//", "/C/32", "C/32d/v1/x", "C/32d/v2", "Binary", "Text/16d", "Inventory/32",
		"ulx", ".ULX", "z8", "z5", "zblorb", "i6", "Glulx", "C/vx", "C/v", "C/x/v1",
		"Inform6/32/32d", "Inform6/32d/32", "Inform6/16d/opt", "Inform6/16d/opt", 0 };
	for (int i=0; formats[i]; i++) {
		for (int hint = 0; hint <= 2; hint++) {
			int h = (hint == 2)?NOT_APPLICABLE:hint;
			WRITE_TO(STDOUT, "'%s' hint ", formats[i]); show_tri(h); WRITE_TO(STDOUT, ": ");
			target_vm *VM = TargetVMs__find_with_hint(T(formats[i]), h);
			if (VM) WRITE_TO(STDOUT, "%S (#%d)\n", VM->full_format, VM->allocation_id);
			else WRITE_TO(STDOUT, "(none)\n");
		}
		target_vm *VM = TargetVMs__find(T(formats[i]));
		WRITE_TO(STDOUT, "'%s': ", formats[i]);
		TargetVMs__write(STDOUT, VM);
		WRITE_TO(STDOUT, "\n");
	}
	WRITE_TO(STDOUT, "null: "); TargetVMs__write(STDOUT, NULL); WRITE_TO(STDOUT, "\n");
}

void compatibility(void) {
	WRITE_TO(STDOUT, "== compatibility\n");
	const char *texts[] = { "", "for all", "all", "not for all", "for none", "  ( For Glulx Only )  ",
		"(for glulx only)", "for glulx only", "not for glulx", "not for glulx only", "for z-machine",
		"for z-machine version 5", "for z-machine versions 5 or 8", "for z-machine version",
		"for z-machine version 9", "for z-machine version 5, 8", "for z-machine versions 5, 8 or 3",
		"for glulx version 3.1.2", "for glulx version 3", "for glulx version 3.1", "version 5",
		"for 5", "for inform6 version 3.1.2 with debugging", "for inform6 with debugging",
		"for c with debugging", "for c without debugging", "for c, binary",
		"for c or binary without debugging", "for with debugging", "for 16-bit with debugging or",
		"for 32-bit or or 16-bit", "for marzipan", "for c or marzipan", "for z-machine or",
		"for z-machine glulx", "for glulx z-machine", "for z-machine version 8 glulx",
		"for inventory version 1", "for text versions 1", "for text version 1 with debugging",
		"for glulx with debugging, or z-machine", "for 16-bit,", "for 16-bit, 32-bit",
		"for z-machine with debugging version 5", "for z-machine versions 5 or 8 with debugging",
		"for 32-bit without debugging,z-machine", "not", "for", "only", "not none", "for all only",
		"for c version 1 or 2", "for inform6 version 5 or 3.1.2", 0 };
	for (int i=0; texts[i]; i++) {
		WRITE_TO(STDOUT, "'%s': ", texts[i]);
		compatibility_specification *C = Compatibility__from_text(T(texts[i]));
		Compatibility__write(STDOUT, C);
		if (C) {
			WRITE_TO(STDOUT, "\n\tparsed=<%S> universal=%d", C->parsed_from, Compatibility__test_universal(C));
			inter_architecture *A;
			LOOP_OVER(A, inter_architecture)
				WRITE_TO(STDOUT, " %S=%d", A->shorthand, Compatibility__test_architecture(C, A));
			WRITE_TO(STDOUT, "\n\t");
			target_vm *VM;
			LOOP_OVER(VM, target_vm) WRITE_TO(STDOUT, "%d", Compatibility__test(C, VM));
		} else {
			WRITE_TO(STDOUT, " universal=%d", Compatibility__test_universal(C));
		}
		WRITE_TO(STDOUT, "\n");
	}
	compatibility_specification *C = Compatibility__all();
	target_vm *first = FIRST_OBJECT(target_vm);
	target_vm *last = LAST_OBJECT(target_vm);
	WRITE_TO(STDOUT, "add %d ", Compatibility__add_exception(C, first));
	WRITE_TO(STDOUT, "add %d ", Compatibility__add_exception(C, last));
	WRITE_TO(STDOUT, "add %d: ", Compatibility__add_exception(C, first));
	Compatibility__write(STDOUT, C);
	Compatibility__reverse(C);
	WRITE_TO(STDOUT, "; reversed: ");
	Compatibility__write(STDOUT, C);
	WRITE_TO(STDOUT, "\nnull: ");
	Compatibility__write(STDOUT, NULL);
	WRITE_TO(STDOUT, "\n");
}

int starts = 0;
void starter_a(void) { WRITE_TO(STDOUT, "[start a %d]", ++starts); }
void starter_b(void) { WRITE_TO(STDOUT, "[start b %d]", ++starts); }

void list_features(const char *label) {
	WRITE_TO(STDOUT, "%s: active {", label);
	Features__list(STDOUT, TRUE, NULL);
	WRITE_TO(STDOUT, "} inactive {");
	Features__list(STDOUT, FALSE, NULL);
	WRITE_TO(STDOUT, "} inactive-not-experimental {");
	Features__list(STDOUT, FALSE, experimental_feature);
	WRITE_TO(STDOUT, "}\n");
}

void features(void) {
	WRITE_TO(STDOUT, "== features\n");
	Features__activate_core();
	compiler_feature *ifp = Features__new(&starter_a, T("interactive fiction"), NULL);
	compiler_feature *sp = Features__new(&starter_b, T("spatial"), ifp);
	compiler_feature *map = Features__new(NULL, T("map"), sp);
	compiler_feature *mm = Features__new(&starter_a, T("multimedia"), NULL);
	Features__make_permanently_active(sp);
	list_features("start");
	compiler_feature *F;
	LOOP_OVER(F, compiler_feature) {
		WRITE_TO(STDOUT, "%S #%d:", F->textual_name, F->allocation_id);
		compiler_feature *G;
		LOOP_OVER(G, compiler_feature) WRITE_TO(STDOUT, "%d", Features__part_of(F, G));
		WRITE_TO(STDOUT, " null=%d\n", Features__part_of(F, NULL));
	}
	const char *names[] = { "core", "CORE", "Dialogue", "spatial", "nothing", "", 0 };
	for (int i=0; names[i]; i++) {
		F = Features__from_name(T(names[i]));
		WRITE_TO(STDOUT, "'%s': %S\n", names[i], (F)?(F->textual_name):T("(none)"));
	}
	Features__activate(ifp); WRITE_TO(STDOUT, "\n");
	list_features("activated if");
	WRITE_TO(STDOUT, "deactivate if: %d\n", Features__deactivate(ifp));
	list_features("after");
	WRITE_TO(STDOUT, "deactivate map: %d\n", Features__deactivate(map));
	list_features("after");
	Features__activate_bare_minimum(); WRITE_TO(STDOUT, "\n");
	list_features("bare minimum");
	Features__activate(experimental_feature); WRITE_TO(STDOUT, "\n");
	list_features("experimental");
	Features__allow_activation_functions();
	Features__run_activation_functions(); WRITE_TO(STDOUT, "\n");
	Features__activate(mm); WRITE_TO(STDOUT, "\n");
	Features__run_activation_functions(); WRITE_TO(STDOUT, "\n");
	WRITE_TO(STDOUT, "deactivate core: %d\n", Features__deactivate(core_feature));
	WRITE_TO(STDOUT, "deactivate experimental: %d\n", Features__deactivate(experimental_feature));
	WRITE_TO(STDOUT, "deactivate null: %d\n", Features__deactivate(NULL));
	list_features("end");
	Features__activate(ifp); WRITE_TO(STDOUT, "\n");
	list_features("reactivated");
	LOOP_OVER(F, compiler_feature)
		WRITE_TO(STDOUT, "%S: active=%d permanent=%d run=%d\n", F->textual_name, Features__active(F),
			F->permanently_active, F->activation_function_run);
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	ArchModule__start();
	architectures();
	vms();
	compatibility();
	features();
	finding();
	vms();
	Foundation__end();
	return 0;
}
