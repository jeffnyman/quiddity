/* Probe of the Vanilla code-generation strategy (final module, Chapter 2), compiled
 * against the oracle's inter split. It registers a code generator, "probe", which
 * provides every method Vanilla calls and writes a line (or a fragment of code) for
 * each, so that the transcript records the whole conversation between Vanilla and a
 * generator: then it runs the pipeline "read <- FILE, generate probe -> -" on the file
 * given. VanillaProbeTests reproduces the generator in C# and compares transcripts.
 *
 * The generator also uses what generators use from Vanilla: segments and layers,
 * temporary diversion, constant values, the inner names of properties, kinds and
 * instances, dictionary words, and the command grammar, dictionary and action tables.
 *
 * Regenerate on Linux by compiling this file with clang, the flags in
 * oracle/CMakeLists.txt and -DSUPPRESS_MAIN, against the objects of oracle/inter/*.c
 * with inter's main renamed by objcopy (objcopy --redefine-sym main=inter_main main.o),
 * and running it on each input, from the directory holding them, with standard error
 * sent to standard output:
 *   vanilla-probe NAME.intert > vanilla/NAME.txt 2>&1
 * Inputs are listed in VanillaProbeTests. */
#include "inter.h"

#define OUTC CodeGen__current(gen)

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

int probe_begin(code_generator *gtr, code_generation *gen) {
	int codes[] = { 1, 2, -1 };
	CodeGen__create_segments(gen, NULL, codes);
	CodeGen__select(gen, 1);
	WRITE_TO(OUTC, "BEGIN generation for VM %d\n", (gen->for_VM)?1:0);
	return FALSE;
}

int probe_end(code_generator *gtr, code_generation *gen) {
	WRITE_TO(OUTC, "END random=%d resolution=%d actions=%d/%d dwords=%d verbs=%d\n",
		gen->defines_random, gen->dictionary_resolution, gen->true_action_count,
		gen->fake_action_count, gen->dword_count, gen->verb_count);
	VanillaIF__compile_dictionary_table(gen);
	VanillaIF__compile_verb_table(gen);
	VanillaIF__compile_actions_table(gen);
	return FALSE;
}

void probe_pragma(code_generator *gtr, code_generation *gen, inter_tree_node *P,
	text_stream *tag, text_stream *content) {
	WRITE_TO(OUTC, "pragma %S: %S\n", tag, content);
}

void probe_predeclare_function(code_generator *gtr, code_generation *gen, vanilla_function *vf) {
	WRITE_TO(OUTC, "predeclare %S\n", vf->identifier);
}

void probe_new_action(code_generator *gtr, code_generation *gen, text_stream *name,
	int true_action, int N) {
	WRITE_TO(OUTC, "action %S true=%d N=%d\n", name, true_action, N);
}

void probe_pseudo_object(code_generator *gtr, code_generation *gen, text_stream *obj_name) {
	WRITE_TO(OUTC, "pseudo-object %S\n", obj_name);
}

void probe_declare_function(code_generator *gtr, code_generation *gen, vanilla_function *vf) {
	text_stream *OUT = OUTC;
	WRITE("function %S (", vf->identifier);
	text_stream *L;
	LOOP_OVER_LINKED_LIST(L, text_stream, vf->locals) WRITE(" %S", L);
	WRITE(" ) varargs=%d max=%d formal=%d syntax='%S' synopsis='",
		vf->takes_variable_arguments, vf->max_arity, vf->formal_arity, vf->phrase_syntax);
	VanillaFunctions__syntax_synopsis(OUT, vf);
	WRITE("'\n{\n");
	Vanilla__node(gen, vf->function_body);
	WRITE_TO(OUTC, "\n}\n");
}

int probe_begin_array(code_generator *gtr, code_generation *gen, text_stream *array_name,
	inter_symbol *array_s, inter_tree_node *P, int format, int zero_count,
	segmentation_pos *saved) {
	WRITE_TO(OUTC, "array %S symbol=%S format=%d zero_count=%d saved=%d\n", array_name,
		(array_s)?(InterSymbol__identifier(array_s)):NULL, format, zero_count, (saved)?1:0);
	if ((P) && (ConstantInstruction__list_format(P) == CONST_LIST_FORMAT_GRAMMAR)) {
		if (saved) *saved = CodeGen__select(gen, 2);
		VanillaIF__verb_grammar(gtr, gen, array_s, P);
		return FALSE;
	}
	if (saved) *saved = CodeGen__select_layered(gen, 1, 2);
	return TRUE;
}

void probe_array_entry(code_generator *gtr, code_generation *gen, text_stream *entry, int format) {
	WRITE_TO(OUTC, "  entry %S (%d)\n", entry, format);
}

void probe_end_array(code_generator *gtr, code_generation *gen, int format, int zero_count,
	segmentation_pos *saved) {
	WRITE_TO(OUTC, "end array %d %d\n", format, zero_count);
	if (saved) CodeGen__deselect(gen, *saved);
}

void probe_declare_constant(code_generator *gtr, code_generation *gen, inter_symbol *const_s,
	int form, text_stream *val) {
	WRITE_TO(OUTC, "constant %S form=%d = ", InterSymbol__trans(const_s), form);
	VanillaConstants__definition_value(gen, form, const_s, val);
	WRITE_TO(OUTC, "\n");
}

void probe_word_to_byte(code_generator *gtr, code_generation *gen, text_stream *to_write,
	text_stream *val, int b) {
	WRITE_TO(to_write, "byte%d(%S)", b, val);
}

void probe_place_label(code_generator *gtr, code_generation *gen, text_stream *label_name) {
	WRITE_TO(OUTC, "label %S;\n", label_name);
}

void probe_evaluate_label(code_generator *gtr, code_generation *gen, text_stream *label_name) {
	WRITE_TO(OUTC, "@%S", label_name);
}

void probe_place_provenance(code_generator *gtr, code_generation *gen, text_provenance *source_loc) {
	WRITE_TO(OUTC, "provenance %S, %d\n", source_loc->textual_filename, source_loc->line_number);
}

void probe_invoke_primitive(code_generator *gtr, code_generation *gen, inter_symbol *prim_name,
	inter_tree_node *P, int void_context) {
	WRITE_TO(OUTC, "%S(", InterSymbol__identifier(prim_name));
	int n = 0;
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		if (n++ > 0) WRITE_TO(OUTC, ", ");
		Vanilla__node(gen, C);
	}
	WRITE_TO(OUTC, ")");
	if (void_context) WRITE_TO(OUTC, ";\n");
}

void probe_invoke_function(code_generator *gtr, code_generation *gen, inter_tree_node *P,
	vanilla_function *vf, int void_context) {
	WRITE_TO(OUTC, "call %S[%d](", vf->identifier, vf->max_arity);
	int n = 0;
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		if (n++ > 0) WRITE_TO(OUTC, ", ");
		Vanilla__node(gen, C);
	}
	WRITE_TO(OUTC, ")");
	if (void_context) WRITE_TO(OUTC, ";\n");
}

void probe_invoke_opcode(code_generator *gtr, code_generation *gen, text_stream *opcode,
	int operand_count, inter_tree_node **operands, inter_tree_node *label, int label_sense) {
	WRITE_TO(OUTC, "%S", opcode);
	for (int i=0; i<operand_count; i++) {
		WRITE_TO(OUTC, " [");
		Vanilla__node(gen, operands[i]);
		WRITE_TO(OUTC, "]");
	}
	if (label) {
		WRITE_TO(OUTC, " ?%d ", label_sense);
		Vanilla__node(gen, label);
	}
	WRITE_TO(OUTC, ";\n");
}

void probe_assembly_marker(code_generator *gtr, code_generation *gen, inter_ti marker) {
	WRITE_TO(OUTC, "<marker %d>", marker);
}

void probe_mangle(code_generator *gtr, text_stream *OUT, text_stream *identifier) {
	WRITE("~%S", identifier);
}

void probe_declare_property(code_generator *gtr, code_generation *gen, inter_symbol *prop_name,
	linked_list *all_forms) {
	WRITE_TO(OUTC, "property %S inner=%S either-or=%d of-values=%d forms:",
		InterSymbol__identifier(prop_name), VanillaObjects__inner_property_name(gen, prop_name),
		VanillaObjects__is_either_or_property(prop_name),
		VanillaObjects__is_property_of_values(gen, prop_name));
	inter_symbol *S;
	LOOP_OVER_LINKED_LIST(S, inter_symbol, all_forms)
		WRITE_TO(OUTC, " %S", InterSymbol__identifier(S));
	WRITE_TO(OUTC, "\n");
	Generators__array_entry(gen, T("first"), WORD_ARRAY_FORMAT);
	Generators__array_entry(gen, T("second"), WORD_ARRAY_FORMAT);
}

void probe_declare_variables(code_generator *gtr, code_generation *gen, linked_list *L) {
	WRITE_TO(OUTC, "variables:");
	inter_symbol *S;
	LOOP_OVER_LINKED_LIST(S, inter_symbol, L) WRITE_TO(OUTC, " %S", InterSymbol__trans(S));
	WRITE_TO(OUTC, "\n");
}

void probe_evaluate_variable(code_generator *gtr, code_generation *gen, inter_symbol *var_name,
	int as_reference) {
	WRITE_TO(OUTC, "%s%S", (as_reference)?"&":"", InterSymbol__trans(var_name));
}

void probe_declare_kind(code_generator *gtr, code_generation *gen, inter_symbol *kind_s,
	segmentation_pos *saved) {
	if (saved) *saved = CodeGen__select_layered(gen, 2, 20);
	WRITE_TO(OUTC, "kind %S weak=%d of-object=%d with-properties=%d\n",
		InterSymbol__trans(kind_s), VanillaObjects__weak_id(kind_s),
		VanillaObjects__is_kind_of_object(gen, kind_s),
		VanillaObjects__value_kind_with_properties(gen, kind_s));
}

void probe_end_kind(code_generator *gtr, code_generation *gen, inter_symbol *kind_s,
	segmentation_pos saved) {
	WRITE_TO(OUTC, "end kind %S\n", InterSymbol__trans(kind_s));
	CodeGen__deselect(gen, saved);
}

void probe_declare_instance(code_generator *gtr, code_generation *gen, inter_symbol *inst_s,
	inter_symbol *kind_s, int enumeration, segmentation_pos *saved) {
	if (saved) *saved = CodeGen__select_layered(gen, 2, 5);
	WRITE_TO(OUTC, "instance %S of %S enumeration=%d depth=%d\n",
		InterSymbol__trans(inst_s), InterSymbol__trans(kind_s), enumeration,
		VanillaObjects__spatial_depth(inst_s));
}

void probe_end_instance(code_generator *gtr, code_generation *gen, inter_symbol *inst_s,
	inter_symbol *kind_s, segmentation_pos saved) {
	WRITE_TO(OUTC, "end instance %S\n", InterSymbol__trans(inst_s));
	CodeGen__deselect(gen, saved);
}

void probe_assign_property(code_generator *gtr, code_generation *gen, inter_symbol *prop_name,
	inter_pair val, inter_tree_node *X) {
	WRITE_TO(OUTC, "  with %S = ", InterSymbol__trans(prop_name));
	CodeGen__pair(gen, X, val);
	WRITE_TO(OUTC, "\n");
}

void probe_assign_properties(code_generator *gtr, code_generation *gen, inter_symbol *kind_name,
	inter_symbol *prop_name, text_stream *array) {
	WRITE_TO(OUTC, "  properties %S.%S = %S\n", InterSymbol__trans(kind_name),
		InterSymbol__trans(prop_name), array);
}

void probe_compile_dictionary_word(code_generator *gtr, code_generation *gen,
	text_stream *S, int pluralise) {
	vanilla_dword *dw = VanillaIF__text_to_noun_dword(gen, S, pluralise);
	WRITE_TO(OUTC, "'%S'%s=%S", S, (pluralise)?"//p":"", dw->identifier);
}

void probe_compile_literal_number(code_generator *gtr, code_generation *gen,
	inter_ti val, int hex_mode) {
	if (hex_mode) WRITE_TO(OUTC, "$%x", val);
	else WRITE_TO(OUTC, "%d", val);
}

void probe_compile_literal_real(code_generator *gtr, code_generation *gen, text_stream *textual) {
	uint32_t n = VanillaConstants__textual_real_to_uint32(textual);
	WRITE_TO(OUTC, "real(%S=$%08x)", textual, n);
}

void probe_compile_literal_symbol(code_generator *gtr, code_generation *gen, inter_symbol *aliased) {
	WRITE_TO(OUTC, "%S", InterSymbol__trans(aliased));
}

void probe_compile_literal_text(code_generator *gtr, code_generation *gen, text_stream *S,
	int escape_mode) {
	WRITE_TO(OUTC, "\"%S\"/%d/%d", S, escape_mode, gen->literal_text_mode);
}

int main(int argc, char **argv) {
	Foundation__start(argc, argv);
	LiterateModule__start();
	ArchModule__start();
	BytecodeModule__start();
	BuildingModule__start();
	PipelineModule__start();
	FinalModule__start();
	IndexModule__start();
	PipelineModule__set_architecture(T("32d"));

	Generators__make_all();
	code_generator *probe = Generators__new(T("probe"));
	METHOD_ADD(probe, BEGIN_GENERATION_MTID, probe_begin);
	METHOD_ADD(probe, END_GENERATION_MTID, probe_end);
	METHOD_ADD(probe, OFFER_PRAGMA_MTID, probe_pragma);
	METHOD_ADD(probe, PREDECLARE_FUNCTION_MTID, probe_predeclare_function);
	METHOD_ADD(probe, NEW_ACTION_MTID, probe_new_action);
	METHOD_ADD(probe, PSEUDO_OBJECT_MTID, probe_pseudo_object);
	METHOD_ADD(probe, DECLARE_FUNCTION_MTID, probe_declare_function);
	METHOD_ADD(probe, BEGIN_ARRAY_MTID, probe_begin_array);
	METHOD_ADD(probe, ARRAY_ENTRY_MTID, probe_array_entry);
	METHOD_ADD(probe, END_ARRAY_MTID, probe_end_array);
	METHOD_ADD(probe, DECLARE_CONSTANT_MTID, probe_declare_constant);
	METHOD_ADD(probe, WORD_TO_BYTE_MTID, probe_word_to_byte);
	METHOD_ADD(probe, PLACE_LABEL_MTID, probe_place_label);
	METHOD_ADD(probe, EVALUATE_LABEL_MTID, probe_evaluate_label);
	METHOD_ADD(probe, PLACE_PROVENANCE_MTID, probe_place_provenance);
	METHOD_ADD(probe, INVOKE_PRIMITIVE_MTID, probe_invoke_primitive);
	METHOD_ADD(probe, INVOKE_FUNCTION_MTID, probe_invoke_function);
	METHOD_ADD(probe, INVOKE_OPCODE_MTID, probe_invoke_opcode);
	METHOD_ADD(probe, ASSEMBLY_MARKER_MTID, probe_assembly_marker);
	METHOD_ADD(probe, MANGLE_IDENTIFIER_MTID, probe_mangle);
	METHOD_ADD(probe, DECLARE_PROPERTY_MTID, probe_declare_property);
	METHOD_ADD(probe, DECLARE_VARIABLES_MTID, probe_declare_variables);
	METHOD_ADD(probe, EVALUATE_VARIABLE_MTID, probe_evaluate_variable);
	METHOD_ADD(probe, DECLARE_KIND_MTID, probe_declare_kind);
	METHOD_ADD(probe, END_KIND_MTID, probe_end_kind);
	METHOD_ADD(probe, DECLARE_INSTANCE_MTID, probe_declare_instance);
	METHOD_ADD(probe, END_INSTANCE_MTID, probe_end_instance);
	METHOD_ADD(probe, ASSIGN_PROPERTY_MTID, probe_assign_property);
	METHOD_ADD(probe, ASSIGN_PROPERTIES_MTID, probe_assign_properties);
	METHOD_ADD(probe, COMPILE_DICTIONARY_WORD_MTID, probe_compile_dictionary_word);
	METHOD_ADD(probe, COMPILE_LITERAL_NUMBER_MTID, probe_compile_literal_number);
	METHOD_ADD(probe, COMPILE_LITERAL_REAL_MTID, probe_compile_literal_real);
	METHOD_ADD(probe, COMPILE_LITERAL_SYMBOL_MTID, probe_compile_literal_symbol);
	METHOD_ADD(probe, COMPILE_LITERAL_TEXT_MTID, probe_compile_literal_text);

	dictionary *D = ParsingPipelines__basic_dictionary(NULL);
	Str__copy(Dictionaries__create_text(D, T("*in")), T(argv[1]));
	inter_pipeline *SS = ParsingPipelines__from_text(T("read <- *in, generate probe -> -"), D);
	linked_list *req_list = NEW_LINKED_LIST(attachment_instruction);
	RunningPipelines__run(NULL, SS, InterTree__new(), NULL, req_list, NULL, FALSE);
	STREAM_FLUSH(STDOUT);
	return 0;
}
