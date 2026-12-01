/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 18 "inter/final-module/Chapter 1/Final Module.w"
void FinalModule__start(void) {
	Memory__reason_name(CODE_GENERATION_MREASON, "code generation workspace for objects");
	Log__declare_aspect(PROPERTY_ALLOCATION_DA, U"property allocation", FALSE, FALSE);
}
void FinalModule__end(void) {
}

#line 14 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_7311, CodeGen__run_pipeline_stage,
		TEXT_OUT_STAGE_ARG, FALSE);
	ParsingPipelines__new_stage(TL_IS_7312, CodeGen__run_pipeline_stage,
		OPTIONAL_TEXT_OUT_STAGE_ARG, FALSE);
}

#line 21 "inter/final-module/Chapter 2/Code Generation.w"
int CodeGen__run_pipeline_stage(pipeline_step *step) {
	if (step->generator_argument) {
		code_generation *gen = CodeGen__new_generation(step, step->ephemera.parsed_filename,
			step->ephemera.to_stream, step->ephemera.tree, step->ephemera.package_argument,
			step->generator_argument, step->ephemera.for_VM, FALSE);
		Generators__go(gen);
	}
	return TRUE;
}

#line 75 "inter/final-module/Chapter 2/Code Generation.w"
code_generation *CodeGen__new_generation(pipeline_step *step, filename *F,
	text_stream *T, inter_tree *I, inter_package *just, code_generator *generator,
	target_vm *VM, int temp) {
	code_generation *gen = CREATE(code_generation);
	gen->from_step = step;
	gen->to_file = F;
	gen->to_stream = T;
	if ((VM == NULL) && (generator == NULL)) internal_error("no way to determine format");
	if (VM == NULL) VM = TargetVMs__find(generator->generator_name);
	gen->for_VM = VM;
	gen->from = I;
	gen->generator = generator;
	if (just) gen->just_this_package = just;
	else gen->just_this_package = LargeScale__main_package(I);
	gen->segmentation = CodeGen__new_segmentation_data();
	gen->void_level = -1;
	gen->literal_text_mode = REGULAR_LTM;
	gen->global_variables = NEW_LINKED_LIST(inter_symbol);
	gen->text_literals = NEW_LINKED_LIST(text_literal_holder);
	gen->assimilated_properties = NEW_LINKED_LIST(inter_symbol);
	gen->unassimilated_properties = NEW_LINKED_LIST(inter_symbol);
	gen->instances = NEW_LINKED_LIST(inter_symbol);
	gen->kinds = NEW_LINKED_LIST(inter_symbol);
	gen->kinds_in_declaration_order = NEW_LINKED_LIST(inter_symbol);
	gen->instances_in_declaration_order = NEW_LINKED_LIST(inter_symbol);
	gen->defines_random = FALSE;
	gen->true_action_count = 0;
	gen->fake_action_count = 0;
	gen->actions = NEW_LINKED_LIST(text_stream);
	gen->dictionary_resolution = -1;
	gen->dword_count = 0;
	gen->words = NEW_LINKED_LIST(vanilla_dword);
	gen->dword_dictionary = Dictionaries__new(1024, FALSE);
	gen->verb_count = 0;
	gen->verbs = NEW_LINKED_LIST(vanilla_dword);
	gen->verb_grammar = NEW_LINKED_LIST(text_stream);
	gen->long_words = Dictionaries__new(128, TRUE);
	gen->warned_about_words = Dictionaries__new(128, TRUE);
	if (temp == FALSE) 
{
#line 118 "inter/final-module/Chapter 2/Code Generation.w"
	InterTree__traverse(gen->from, CodeGen__gather_up, gen, NULL, 0);
	CodeGen__sort_symbol_list(gen->kinds_in_declaration_order, gen->kinds,
		CodeGen__in_declaration_md_order);
	CodeGen__sort_symbol_list(gen->instances_in_declaration_order, gen->instances,
		CodeGen__in_declaration_md_order);

}
#line 113 "inter/final-module/Chapter 2/Code Generation.w"
;
	return gen;
}

#line 125 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__gather_up(inter_tree *I, inter_tree_node *P, void *state) {
	code_generation *gen = (code_generation *) state;
	switch (Inode__get_construct_ID(P)) {
		case CONSTANT_IST: {
			inter_symbol *const_name = ConstantInstruction__symbol(P);
			if (Str__eq(InterSymbol__identifier(const_name), TL_IS_7313)) {
				gen->dictionary_resolution = ConstantInstruction__evaluate_to_int(const_name);
			}
			break;
		}
		case VARIABLE_IST: {
			inter_symbol *var_name = VariableInstruction__variable(P);
			ADD_TO_LINKED_LIST(var_name, inter_symbol, gen->global_variables);
			break;
		}
		case PROPERTY_IST: {
			inter_symbol *prop_name = PropertyInstruction__property(P);
			if (SymbolAnnotation__get_b(prop_name, ASSIMILATED_IANN))
				ADD_TO_LINKED_LIST(prop_name, inter_symbol, gen->assimilated_properties);
			else
				ADD_TO_LINKED_LIST(prop_name, inter_symbol, gen->unassimilated_properties);
			break;
		}
		case INSTANCE_IST: {
			inter_symbol *inst_name = InstanceInstruction__instance(P);
			ADD_TO_LINKED_LIST(inst_name, inter_symbol, gen->instances);
			break;
		}
		case TYPENAME_IST: {
			inter_symbol *typename = TypenameInstruction__typename(P);
			ADD_TO_LINKED_LIST(typename, inter_symbol, gen->kinds);
			break;
		}
	}
}

#line 161 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__sort_symbol_list(linked_list *to_L, linked_list *L,
	int (*sorter)(const void *elem1, const void *elem2)) {
	int N = LinkedLists__len(L);
	if (N > 0) {
		inter_symbol **array = (inter_symbol **)
			(Memory__calloc(N, sizeof(inter_symbol *), CODE_GENERATION_MREASON));
		int i=0;
		inter_symbol *sym;
		LOOP_OVER_LINKED_LIST(sym, inter_symbol, L) array[i++] = sym;
		qsort(array, (size_t) N, sizeof(inter_symbol *), sorter);
		for (int j=0; j<N; j++) ADD_TO_LINKED_LIST(array[j], inter_symbol, to_L);
		Memory__I7_array_free(array, CODE_GENERATION_MREASON, N, sizeof(inter_symbol *));
	}
}

#line 183 "inter/final-module/Chapter 2/Code Generation.w"
int CodeGen__in_annotation_order(const void *elem1, const void *elem2, inter_ti annot) {
	const inter_symbol **e1 = (const inter_symbol **) elem1;
	const inter_symbol **e2 = (const inter_symbol **) elem2;
	if ((*e1 == NULL) || (*e2 == NULL))
		internal_error("Disaster while sorting kinds");
	int s1 = CodeGen__sequence_number(*e1, annot);
	int s2 = CodeGen__sequence_number(*e2, annot);
	if (s1 != s2) return s1-s2;
	return InterSymbol__sort_number(*e1) - InterSymbol__sort_number(*e2);
}
int CodeGen__sequence_number(const inter_symbol *kind_name, inter_ti annot) {
	int N = SymbolAnnotation__get_i(kind_name, annot);
	if (N >= 0) return N;
	return 100000000;
}

#line 204 "inter/final-module/Chapter 2/Code Generation.w"
int CodeGen__in_source_md_order(const void *elem1, const void *elem2) {
	return CodeGen__in_md_order(elem1, elem2, TL_IS_7314);
}
int CodeGen__in_declaration_md_order(const void *elem1, const void *elem2) {
	return CodeGen__in_md_order(elem1, elem2, TL_IS_7315);
}
int CodeGen__in_md_order(const void *elem1, const void *elem2, text_stream *key) {
	const inter_symbol **e1 = (const inter_symbol **) elem1;
	const inter_symbol **e2 = (const inter_symbol **) elem2;
	if ((*e1 == NULL) || (*e2 == NULL))
		internal_error("Disaster while sorting kinds");
	int s1 = CodeGen__md_number(*e1, key);
	int s2 = CodeGen__md_number(*e2, key);
	if (s1 != s2) return s1-s2;
	return InterSymbol__sort_number(*e1) - InterSymbol__sort_number(*e2);
}
int CodeGen__md_number(const inter_symbol *owner_name, text_stream *key) {
	inter_package *pack = InterSymbol__package((inter_symbol *) owner_name);
	if (Metadata__exists(pack, key))
		return (int) Metadata__read_optional_numeric(pack, key);
	return 100000000;
}

#line 246 "inter/final-module/Chapter 2/Code Generation.w"
code_generation *ad_hoc_generation = NULL;

#line 248 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__val_to_text(OUTPUT_STREAM, inter_bookmark *IBM, inter_pair val, target_vm *VM) {
	if (ad_hoc_generation == NULL) {
		if (VM == NULL) internal_error("no VM given");
		code_generator *generator = Generators__find_for(VM);
		if (generator == NULL) internal_error("VM family with no generator");
		ad_hoc_generation =
			CodeGen__new_generation(NULL, NULL, NULL, InterBookmark__tree(IBM),
				NULL, generator, VM, TRUE);
	}
	code_generator *generator = Generators__find_for(VM);
	if (generator == NULL) internal_error("VM family with no generator");
	ad_hoc_generation->for_VM = VM;
	ad_hoc_generation->generator = generator;

	CodeGen__select_temporary(ad_hoc_generation, OUT);
	CodeGen__pair_at_bookmark(ad_hoc_generation, IBM, val);
	CodeGen__deselect_temporary(ad_hoc_generation);
}

#line 278 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__lt_mode(code_generation *gen, int m) {
	gen->literal_text_mode = m;
}

#line 309 "inter/final-module/Chapter 2/Code Generation.w"
generated_segment *CodeGen__new_segment(void) {
	generated_segment *seg = CREATE(generated_segment);
	seg->layers = INITIAL_LAYERS_PER_SEGMENT;
	seg->generated_code = (text_stream **)
		(Memory__calloc(INITIAL_LAYERS_PER_SEGMENT, sizeof(text_stream *), CODE_GENERATION_MREASON));
	for (int i=0; i<seg->layers; i++) seg->generated_code[i] = Str__new();
	return seg;
}

#line 318 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__ensure_layer(generated_segment *seg, int layer) {
	if (seg == NULL) internal_error("no segment");
	if (layer >= seg->layers) {
		int new_layers = seg->layers;
		while (layer >= new_layers) new_layers = new_layers*4;
		text_stream **old_array = seg->generated_code;
		seg->generated_code = (text_stream **)
			(Memory__calloc(new_layers, sizeof(text_stream *), CODE_GENERATION_MREASON));
		for (int i=0; i<new_layers; i++)
			if (i<seg->layers)
				seg->generated_code[i] = old_array[i];
			else
				seg->generated_code[i] = Str__new();
		Memory__I7_free(old_array, CODE_GENERATION_MREASON, seg->layers*((int) sizeof(text_stream *)));
		seg->layers = new_layers;
	}
}

#line 354 "inter/final-module/Chapter 2/Code Generation.w"
segmentation_data CodeGen__new_segmentation_data(void) {
	segmentation_data sd;
	sd.segment_sequence = NEW_LINKED_LIST(generated_segment);
	sd.additional_segment_sequence = NEW_LINKED_LIST(generated_segment);
	sd.temporarily_diverted = FALSE;
	sd.temporarily_diverted_to = NULL;
	for (int i=0; i<NO_DEFINED_I7CGS_VALUES; i++) sd.segments[i] = NULL;
	sd.pos.current_segment = NULL;
	sd.pos.current_layer = 1;
	return sd;
}

#line 372 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__create_segments(code_generation *gen, void *data, int codes[]) {
	gen->segmentation.segment_sequence = NEW_LINKED_LIST(generated_segment);
	for (int i=0; codes[i] >= 0; i++) {
		if ((codes[i] >= NO_DEFINED_I7CGS_VALUES) ||
			(codes[i] == no_I7CGS)) internal_error("bad segment sequence");
		gen->segmentation.segments[codes[i]] = CodeGen__new_segment();
		ADD_TO_LINKED_LIST(gen->segmentation.segments[codes[i]], generated_segment,
			gen->segmentation.segment_sequence);
	}
	gen->generator_private_data = data;
}

#line 387 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__additional_segments(code_generation *gen, int codes[]) {
	gen->segmentation.additional_segment_sequence = NEW_LINKED_LIST(generated_segment);
	for (int i=0; codes[i] >= 0; i++) {
		if ((codes[i] >= NO_DEFINED_I7CGS_VALUES) ||
			(codes[i] == no_I7CGS)) internal_error("bad segment sequence");
		gen->segmentation.segments[codes[i]] = CodeGen__new_segment();
		ADD_TO_LINKED_LIST(gen->segmentation.segments[codes[i]], generated_segment,
			gen->segmentation.additional_segment_sequence);
	}
}

#line 404 "inter/final-module/Chapter 2/Code Generation.w"
segmentation_pos CodeGen__select(code_generation *gen, int i) {
	return CodeGen__select_layered(gen, i, 1);
}

#line 408 "inter/final-module/Chapter 2/Code Generation.w"
segmentation_pos CodeGen__select_layered(code_generation *gen, int i, int layer) {
	segmentation_pos previous_pos = gen->segmentation.pos;
	if (gen->segmentation.temporarily_diverted) internal_error("poorly timed selection");
	if ((i < 0) || (i >= NO_DEFINED_I7CGS_VALUES)) internal_error("out of range");
	if (gen->segmentation.segments[i] == NULL)
		internal_error("generator does not use this segment ID");
	CodeGen__ensure_layer(gen->segmentation.segments[i], layer);
	gen->segmentation.pos.current_segment = gen->segmentation.segments[i];
	gen->segmentation.pos.current_layer = layer;
	return previous_pos;
}

#line 420 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__deselect(code_generation *gen, segmentation_pos saved) {
	if (gen->segmentation.temporarily_diverted) internal_error("poorly timed deselection");
	gen->segmentation.pos = saved;
}

#line 429 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__select_temporary(code_generation *gen, text_stream *T) {
	if (gen->segmentation.temporarily_diverted) internal_error("nested temporary segments");
	gen->segmentation.temporarily_diverted_to = T;
	gen->segmentation.temporarily_diverted = TRUE;
}

#line 435 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__deselect_temporary(code_generation *gen) {
	gen->segmentation.temporarily_diverted_to = NULL;
	gen->segmentation.temporarily_diverted = FALSE;
}

#line 444 "inter/final-module/Chapter 2/Code Generation.w"
text_stream *CodeGen__current(code_generation *gen) {
	if (gen->segmentation.temporarily_diverted)
		return gen->segmentation.temporarily_diverted_to;
	if (gen->segmentation.pos.current_segment == NULL) return NULL;
	return gen->segmentation.pos.current_segment->
		generated_code[gen->segmentation.pos.current_layer];
}

#line 455 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__write_segments(OUTPUT_STREAM, code_generation *gen) {
	generated_segment *seg;
	LOOP_OVER_LINKED_LIST(seg, generated_segment,
		gen->segmentation.segment_sequence)
			CodeGen__write_segment(OUT, seg);
}

#line 462 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__write_additional_segments(OUTPUT_STREAM, code_generation *gen) {
	generated_segment *seg;
	LOOP_OVER_LINKED_LIST(seg, generated_segment,
		gen->segmentation.additional_segment_sequence)
			CodeGen__write_segment(OUT, seg);
}

#line 469 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__write_segment(OUTPUT_STREAM, generated_segment *seg) {
	for (int i=0; i<seg->layers; i++)
		WRITE("%S", seg->generated_code[i]);
}

#line 480 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__clear_all_transients(inter_tree *I) {
	InterTree__traverse(I, CodeGen__clear_transients, NULL, NULL, PACKAGE_IST);
}

#line 484 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__clear_transients(inter_tree *I, inter_tree_node *P, void *state) {
	inter_package *pack = PackageInstruction__at_this_head(P);
	inter_symbols_table *T = InterPackage__scope(pack);
	LOOP_OVER_SYMBOLS_TABLE(S, T)
		InterSymbol__clear_transient_flags(S);
}

#line 494 "inter/final-module/Chapter 2/Code Generation.w"
int CodeGen__marked(inter_symbol *symb_name) {
	return InterSymbol__get_flag(symb_name, TRAVERSE_MARK_ISYMF);
}

#line 498 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__mark(inter_symbol *symb_name) {
	InterSymbol__set_flag(symb_name, TRAVERSE_MARK_ISYMF);
}

#line 502 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__unmark(inter_symbol *symb_name) {
	InterSymbol__clear_flag(symb_name, TRAVERSE_MARK_ISYMF);
}

#line 511 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__pair_at_bookmark(code_generation *gen, inter_bookmark *IBM, inter_pair val) {
	inter_symbols_table *T = IBM?(InterBookmark__scope(IBM)):NULL;
	
{
#line 522 "inter/final-module/Chapter 2/Code Generation.w"
	inter_tree *I = gen->from;
	text_stream *OUT = CodeGen__current(gen);
	if (InterValuePairs__is_symbolic(val)) {
		inter_symbol *s = InterValuePairs__to_symbol(val, T);
		if (s == NULL) internal_error("bad symbol in Inter pair");
		Generators__compile_literal_symbol(gen, s);
	} else if (InterValuePairs__is_number(val)) {
		Generators__compile_literal_number(gen, InterValuePairs__to_number(val), FALSE);
	} else if (InterValuePairs__is_real(val)) {
		Generators__compile_literal_real(gen, InterValuePairs__to_textual_real(I, val));
	} else if (InterValuePairs__is_singular_dword(val)) {
		Generators__compile_dictionary_word(gen, InterValuePairs__to_dictionary_word(I, val), FALSE);
	} else if (InterValuePairs__is_plural_dword(val)) {
		Generators__compile_dictionary_word(gen, InterValuePairs__to_dictionary_word(I, val), TRUE);
	} else if (InterValuePairs__is_text(val)) {
		Generators__compile_literal_text(gen, InterValuePairs__to_text(I, val), TRUE);
	} else if (InterValuePairs__is_glob(val)) {
		WRITE("%S", InterValuePairs__to_glob_text(I, val));
	} else {
		internal_error("unimplemented data pair format");
	}

}
#line 513 "inter/final-module/Chapter 2/Code Generation.w"
;
}

#line 516 "inter/final-module/Chapter 2/Code Generation.w"
void CodeGen__pair(code_generation *gen, inter_tree_node *P, inter_pair val) {
	inter_symbols_table *T = P?(InterPackage__scope_of(P)):NULL;
	
{
#line 522 "inter/final-module/Chapter 2/Code Generation.w"
	inter_tree *I = gen->from;
	text_stream *OUT = CodeGen__current(gen);
	if (InterValuePairs__is_symbolic(val)) {
		inter_symbol *s = InterValuePairs__to_symbol(val, T);
		if (s == NULL) internal_error("bad symbol in Inter pair");
		Generators__compile_literal_symbol(gen, s);
	} else if (InterValuePairs__is_number(val)) {
		Generators__compile_literal_number(gen, InterValuePairs__to_number(val), FALSE);
	} else if (InterValuePairs__is_real(val)) {
		Generators__compile_literal_real(gen, InterValuePairs__to_textual_real(I, val));
	} else if (InterValuePairs__is_singular_dword(val)) {
		Generators__compile_dictionary_word(gen, InterValuePairs__to_dictionary_word(I, val), FALSE);
	} else if (InterValuePairs__is_plural_dword(val)) {
		Generators__compile_dictionary_word(gen, InterValuePairs__to_dictionary_word(I, val), TRUE);
	} else if (InterValuePairs__is_text(val)) {
		Generators__compile_literal_text(gen, InterValuePairs__to_text(I, val), TRUE);
	} else if (InterValuePairs__is_glob(val)) {
		WRITE("%S", InterValuePairs__to_glob_text(I, val));
	} else {
		internal_error("unimplemented data pair format");
	}

}
#line 518 "inter/final-module/Chapter 2/Code Generation.w"
;
}

#line 14 "inter/final-module/Chapter 2/Code Generators.w"
code_generator *Generators__new(text_stream *name) {
	code_generator *generator = CREATE(code_generator);
	generator->generator_name = Str__duplicate(name);
	generator->methods = Methods__new_set();
	return generator;
}

#line 27 "inter/final-module/Chapter 2/Code Generators.w"
code_generator *Generators__find(text_stream *name) {
	Generators__make_all();
	code_generator *generator;
	LOOP_OVER(generator, code_generator)
		if (Str__eq_insensitive(generator->generator_name, name))
			return generator;
	return NULL;
}

#line 36 "inter/final-module/Chapter 2/Code Generators.w"
code_generator *Generators__find_for(target_vm *VM) {
	return Generators__find(TargetVMs__family(VM));
}

#line 43 "inter/final-module/Chapter 2/Code Generators.w"
int generators_have_been_made = FALSE;

#line 45 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__make_all(void) {
	if (generators_have_been_made == FALSE) {
		generators_have_been_made = TRUE;
		TextualTarget__create_generator();
		BinaryTarget__create_generator();
		InvTarget__create_generator();
		I6Target__create_generator();
		CTarget__create_generator();
	}
}

#line 75 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__go(code_generation *gen) {
	CodeGen__clear_all_transients(gen->from);
	int rv = FALSE;
	INT_METHOD_CALL(rv, gen->generator, BEGIN_GENERATION_MTID, gen);
	if (rv) return;
	Vanilla__go(gen);
	INT_METHOD_CALL(rv, gen->generator, END_GENERATION_MTID, gen);
	if (rv) return;
	CodeGen__write_segments(gen->to_stream, gen);
}

#line 100 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__offer_pragma(code_generation *gen, inter_tree_node *P, text_stream *tag,
	text_stream *content) {
	VOID_METHOD_CALL(gen->generator, OFFER_PRAGMA_MTID, gen, P, tag, content);
}

#line 114 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__predeclare_function(code_generation *gen, vanilla_function *vf) {
	VOID_METHOD_CALL(gen->generator, PREDECLARE_FUNCTION_MTID, gen, vf);
}

#line 125 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__new_action(code_generation *gen, text_stream *name, int true_action, int N) {
	VOID_METHOD_CALL(gen->generator, NEW_ACTION_MTID, gen, name, true_action, N);
}

#line 136 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__pseudo_object(code_generation *gen, text_stream *obj_name) {
	VOID_METHOD_CALL(gen->generator, PSEUDO_OBJECT_MTID, gen, obj_name);
}

#line 147 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__declare_function(code_generation *gen, vanilla_function *vf) {
	VOID_METHOD_CALL(gen->generator, DECLARE_FUNCTION_MTID, gen, vf);
}

#line 173 "inter/final-module/Chapter 2/Code Generators.w"
int Generators__begin_array(code_generation *gen, text_stream *const_name,
	inter_symbol *array_s, inter_tree_node *P, int format, int zero_count,
	segmentation_pos *saved) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, gen->generator, BEGIN_ARRAY_MTID, gen, const_name, array_s,
		P, format, zero_count, saved);
	return rv;
}
void Generators__array_entry(code_generation *gen, text_stream *entry, int format) {
	VOID_METHOD_CALL(gen->generator, ARRAY_ENTRY_MTID, gen, entry, format);
}
void Generators__mangled_array_entry(code_generation *gen, text_stream *entry, int format) {
	TEMPORARY_TEXT(mangled)
	Generators__mangle(gen, mangled, entry);
	VOID_METHOD_CALL(gen->generator, ARRAY_ENTRY_MTID, gen, mangled, format);
	DISCARD_TEXT(mangled)
}
void Generators__symbol_array_entry(code_generation *gen, inter_symbol *entry, int format) {
	Generators__mangled_array_entry(gen, InterSymbol__trans(entry), format);
}

#line 194 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__end_array(code_generation *gen, int format, int zero_count,
	segmentation_pos *saved) {
	VOID_METHOD_CALL(gen->generator, END_ARRAY_MTID, gen, format, zero_count, saved);
}

#line 212 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__declare_constant(code_generation *gen, inter_symbol *const_s, int form,
	text_stream *val) {
	VOID_METHOD_CALL(gen->generator, DECLARE_CONSTANT_MTID, gen, const_s, form, val);
}

#line 224 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__word_to_byte(code_generation *gen, text_stream *to_write,
	text_stream *val, int b) {
	VOID_METHOD_CALL(gen->generator, WORD_TO_BYTE_MTID, gen, to_write, val, b);
}

#line 240 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__place_label(code_generation *gen, text_stream *label_name) {
	VOID_METHOD_CALL(gen->generator, PLACE_LABEL_MTID, gen, label_name);
}
void Generators__evaluate_label(code_generation *gen, text_stream *label_name) {
	VOID_METHOD_CALL(gen->generator, EVALUATE_LABEL_MTID, gen, label_name);
}

#line 255 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__place_provenance(code_generation *gen, text_provenance *source_loc) {
	VOID_METHOD_CALL(gen->generator, PLACE_PROVENANCE_MTID, gen, source_loc);
}

#line 276 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__invoke_primitive(code_generation *gen, inter_symbol *prim_name,
	inter_tree_node *P, int void_context) {
	VOID_METHOD_CALL(gen->generator, INVOKE_PRIMITIVE_MTID, gen, prim_name, P, void_context);
}
void Generators__invoke_function(code_generation *gen, inter_tree_node *P,
	vanilla_function *vf, int void_context) {
	VOID_METHOD_CALL(gen->generator, INVOKE_FUNCTION_MTID, gen, P, vf, void_context);
}
void Generators__invoke_opcode(code_generation *gen, text_stream *opcode, int operand_count,
	inter_tree_node **operands, inter_tree_node *label, int label_sense) {
	VOID_METHOD_CALL(gen->generator, INVOKE_OPCODE_MTID, gen, opcode, operand_count,
		operands, label, label_sense);
}
void Generators__assembly_marker(code_generation *gen, inter_ti marker) {
	VOID_METHOD_CALL(gen->generator, ASSEMBLY_MARKER_MTID, gen, marker);
}

#line 300 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__mangle(code_generation *gen, text_stream *OUT, text_stream *identifier) {
	VOID_METHOD_CALL(gen->generator, MANGLE_IDENTIFIER_MTID, OUT, identifier);
}

#line 311 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__declare_property(code_generation *gen, inter_symbol *prop_name,
	linked_list *all_forms) {
	VOID_METHOD_CALL(gen->generator, DECLARE_PROPERTY_MTID, gen, prop_name, all_forms);
}

#line 334 "inter/final-module/Chapter 2/Code Generators.w"
int Generators__prepare_variable(code_generation *gen, inter_tree_node *P,
	inter_symbol *var_name, int k) {
	int rv = 0;
	INT_METHOD_CALL(rv, gen->generator, PREPARE_VARIABLE_MTID, gen, P, var_name, k);
	return rv;
}
int Generators__declare_variable(code_generation *gen, inter_tree_node *P,
	inter_symbol *var_name, int k, int of) {
	int rv = 0;
	INT_METHOD_CALL(rv, gen->generator, DECLARE_VARIABLE_MTID, gen, P, var_name, k, of);
	return rv;
}
void Generators__declare_variables(code_generation *gen, linked_list *L) {
	VOID_METHOD_CALL(gen->generator, DECLARE_VARIABLES_MTID, gen, L);
}
void Generators__evaluate_variable(code_generation *gen, inter_symbol *var_name,
	int as_reference) {
	VOID_METHOD_CALL(gen->generator, EVALUATE_VARIABLE_MTID, gen, var_name, as_reference);
}

#line 368 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__declare_kind(code_generation *gen, inter_symbol *kind_s,
	segmentation_pos *saved) {
	VOID_METHOD_CALL(gen->generator, DECLARE_KIND_MTID, gen, kind_s, saved);
}
void Generators__end_kind(code_generation *gen, inter_symbol *kind_s, segmentation_pos saved) {
	VOID_METHOD_CALL(gen->generator, END_KIND_MTID, gen, kind_s, saved);
}

#line 380 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__declare_instance(code_generation *gen, inter_symbol *inst_s,
	inter_symbol *kind_s, int enumeration, segmentation_pos *saved) {
	VOID_METHOD_CALL(gen->generator, DECLARE_INSTANCE_MTID, gen, inst_s, kind_s, enumeration, saved);
}
void Generators__end_instance(code_generation *gen, inter_symbol *inst_s,
	inter_symbol *kind_s, segmentation_pos saved) {
	VOID_METHOD_CALL(gen->generator, END_INSTANCE_MTID, gen, inst_s, kind_s, saved);
}

#line 393 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__assign_property(code_generation *gen, inter_symbol *prop_name,
	inter_pair val, inter_tree_node *X) {
	VOID_METHOD_CALL(gen->generator, ASSIGN_PROPERTY_MTID, gen, prop_name, val, X);
}
void Generators__assign_properties(code_generation *gen, inter_symbol *kind_name,
	inter_symbol *prop_name, text_stream *array) {
	VOID_METHOD_CALL(gen->generator, ASSIGN_PROPERTIES_MTID, gen, kind_name, prop_name, array);
}

#line 422 "inter/final-module/Chapter 2/Code Generators.w"
void Generators__compile_literal_number(code_generation *gen, inter_ti val, int hex_mode) {
	VOID_METHOD_CALL(gen->generator, COMPILE_LITERAL_NUMBER_MTID, gen, val, hex_mode);
}
void Generators__compile_literal_real(code_generation *gen, text_stream *textual) {
	VOID_METHOD_CALL(gen->generator, COMPILE_LITERAL_REAL_MTID, gen, textual);
}
void Generators__compile_literal_symbol(code_generation *gen, inter_symbol *aliased) {
	VOID_METHOD_CALL(gen->generator, COMPILE_LITERAL_SYMBOL_MTID, gen, aliased);
}
void Generators__compile_literal_text(code_generation *gen, text_stream *S, int escape_mode) {
	VOID_METHOD_CALL(gen->generator, COMPILE_LITERAL_TEXT_MTID, gen, S, escape_mode);
}
void Generators__compile_dictionary_word(code_generation *gen, text_stream *S, int pluralise) {
	if ((Str__len(S) > gen->dictionary_resolution) && (gen->dictionary_resolution >= 9)) {
		TEMPORARY_TEXT(truncation)
		WRITE_TO(truncation, "%S", S);
		Str__truncate(truncation, gen->dictionary_resolution);
		if (Dictionaries__find(gen->long_words, truncation) == NULL) {
			Dictionaries__create(gen->long_words, truncation);
			WRITE_TO(Dictionaries__get_text(gen->long_words, truncation), "%S", S);
		} else {
			text_stream *previous = Dictionaries__get_text(gen->long_words, truncation);
			#ifdef CORE_MODULE
			if (Str__ne_insensitive(previous, S)) {
				if (Dictionaries__find(gen->warned_about_words, S) == NULL) {
					Dictionaries__create(gen->warned_about_words, S);
					Problems__quote_stream(1, S);
					Problems__quote_stream(2, previous);
					Problems__quote_number(3, &(gen->dictionary_resolution));
					StandardProblems__handmade_warning(Task__syntax_tree(), _p_(WM_LongWords));
					Problems__issue_problem_segment(
						"This project places two words '%1' and '%2' into the dictionary "
						"used for reading player commands. But because they differ only "
						"after %3 characters, which is the current setting for "
						"'Use dictionary resolution', this might cause confusion.");
					Problems__issue_warning_end();
				}
			}
			#endif
			#ifndef CORE_MODULE
			LOG("%S could be mixed up with %S\n", S, previous);
			#endif
		}
		DISCARD_TEXT(truncation)
	}
	VOID_METHOD_CALL(gen->generator, COMPILE_DICTIONARY_WORD_MTID, gen, S, pluralise);
}

#line 16 "inter/final-module/Chapter 2/Vanilla.w"
void Vanilla__go(code_generation *gen) {
	
{
#line 31 "inter/final-module/Chapter 2/Vanilla.w"
	InterTree__traverse_root_only(gen->from, Vanilla__pragma, gen, PRAGMA_IST);

}
#line 17 "inter/final-module/Chapter 2/Vanilla.w"
;
	Generators__declare_variables(gen, gen->global_variables);
	VanillaObjects__declare_properties(gen);
	VanillaFunctions__predeclare_functions(gen);
	
{
#line 41 "inter/final-module/Chapter 2/Vanilla.w"
	gen->void_level = -1;
	InterTree__traverse(gen->from, Vanilla__iterate, gen, NULL, 0);

}
#line 21 "inter/final-module/Chapter 2/Vanilla.w"
;
	VanillaConstants__declare_text_literals(gen);
	VanillaObjects__declare_kinds_and_instances(gen);
}

#line 34 "inter/final-module/Chapter 2/Vanilla.w"
void Vanilla__pragma(inter_tree *I, inter_tree_node *P, void *state) {
	code_generation *gen = (code_generation *) state;
	Generators__offer_pragma(gen, P,
		PragmaInstruction__target(P), PragmaInstruction__content(P));
}

#line 49 "inter/final-module/Chapter 2/Vanilla.w"
void Vanilla__iterate(inter_tree *I, inter_tree_node *P, void *state) {
	code_generation *gen = (code_generation *) state;
	if (Inode__is(P, PACKAGE_IST)) {
		inter_package *pack = PackageInstruction__at_this_head(P);
		if (InterPackage__is_a_function_body(pack))
			VanillaFunctions__declare_function(gen, PackageInstruction__name_symbol(pack));
	} else {
		inter_package *outer = InterPackage__container(P);
		if ((outer == NULL) || (InterPackage__is_a_function_body(outer) == FALSE)) {
			switch (Inode__get_construct_ID(P)) {
				case CONSTANT_IST:
				case VARIABLE_IST:
				case SPLAT_IST:
				case INSTANCE_IST:
				case PROPERTYVALUE_IST:
					Vanilla__node(gen, P);
					break;
			}
		}
	}
}

#line 92 "inter/final-module/Chapter 2/Vanilla.w"
void Vanilla__node(code_generation *gen, inter_tree_node *P) {
	switch (Inode__get_construct_ID(P)) {
		case CONSTANT_IST:      VanillaConstants__constant(gen, P); break;

		case LABEL_IST:         VanillaCode__label(gen, P); break;
		case CODE_IST:          VanillaCode__code(gen, P); break;
		case EVALUATION_IST:    VanillaCode__evaluation(gen, P); break;
		case REFERENCE_IST:     VanillaCode__reference(gen, P); break;
		case INV_IST:           VanillaCode__inv(gen, P); break;
		case CAST_IST:          VanillaCode__cast(gen, P); break;
		case VAL_IST:           VanillaCode__val_or_ref(gen, P, FALSE); break;
		case REF_IST:           VanillaCode__val_or_ref(gen, P, TRUE); break;
		case ASSEMBLY_IST:      VanillaCode__assembly(gen, P); break;
		case LAB_IST:           VanillaCode__lab(gen, P); break;

		case SPLAT_IST:         Vanilla__splat(gen, P); break;
		case PACKAGE_IST:       VNODE_ALLC; break;

		case INSTANCE_IST:      break;
		case VARIABLE_IST:      break;
		case PROPERTYVALUE_IST: break;
		case LOCAL_IST:         break;
		case NOP_IST:           break;
		case COMMENT_IST:       break;
		case PROVENANCE_IST:    VanillaCode__place_provenance(gen, P); break;

		case INVALID_IST:       InterErrors__backtrace(DL, P);
								internal_error("INVALID node type in Inter tree");

		default:
			InterInstruction__write_construct_text(DL, P);
			internal_error("unexpected node type in Inter tree");
	}
}

#line 139 "inter/final-module/Chapter 2/Vanilla.w"
void Vanilla__splat(code_generation *gen, inter_tree_node *P) {
	text_stream *OUT = CodeGen__current(gen);
	inter_tree *I = gen->from;
	text_stream *S = SplatInstruction__splatter(P);
	Vanilla__splat_matter(OUT, I, S);
}

#line 146 "inter/final-module/Chapter 2/Vanilla.w"
void Vanilla__splat_matter(OUTPUT_STREAM, inter_tree *I, text_stream *S) {
	int L = Str__len(S);
	for (int i=0; i<L; i++) {
		inchar32_t c = Str__get_at(S, i);
		if (c == URL_SYMBOL_CHAR) {
			TEMPORARY_TEXT(T)
			for (i++; i<L; i++) {
				inchar32_t c = Str__get_at(S, i);
				if (c == URL_SYMBOL_CHAR) break;
				PUT_TO(T, c);
			}
			inter_symbol *symb = InterSymbolsTable__URL_to_symbol(I, T);
			WRITE("%S", InterSymbol__trans(symb));
			DISCARD_TEXT(T)
		} else PUT(c);
	}
}

#line 10 "inter/final-module/Chapter 2/Vanilla Constants.w"
void VanillaConstants__constant(code_generation *gen, inter_tree_node *P) {
	inter_symbol *con_name =
		InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_CONST_IFLD);
	if (con_name == NULL) internal_error("no constant");
	if (InterSymbol__is_metadata_key(con_name) == FALSE) {
		text_stream *S = InterSymbol__identifier(con_name);
		if (SymbolAnnotation__get_b(con_name, FAKE_ACTION_IANN)) {
			
{
#line 50 "inter/final-module/Chapter 2/Vanilla Constants.w"
	text_stream *fa = Str__duplicate(InterSymbol__identifier(con_name));
	Str__delete_first_character(fa);
	Str__delete_first_character(fa);
	Generators__new_action(gen, fa, FALSE, 4096 + gen->fake_action_count++);

}
#line 17 "inter/final-module/Chapter 2/Vanilla Constants.w"
;
		} else if (Str__prefix_eq(S, TL_IS_7316, 2))  {
			
{
#line 43 "inter/final-module/Chapter 2/Vanilla Constants.w"
	text_stream *fa = Str__duplicate(InterSymbol__identifier(con_name));
	Str__delete_first_character(fa);
	Str__delete_first_character(fa);
	Generators__new_action(gen, fa, TRUE, gen->true_action_count++);
	ADD_TO_LINKED_LIST(fa, text_stream, gen->actions);

}
#line 19 "inter/final-module/Chapter 2/Vanilla Constants.w"
;
		} else if (LargeScale__is_veneer_symbol(con_name)) {
			
{
#line 56 "inter/final-module/Chapter 2/Vanilla Constants.w"
	;

}
#line 21 "inter/final-module/Chapter 2/Vanilla Constants.w"
;
		} else if (SymbolAnnotation__get_b(con_name, OBJECT_IANN)) {
			
{
#line 59 "inter/final-module/Chapter 2/Vanilla Constants.w"
	Generators__pseudo_object(gen, InterSymbol__trans(con_name));

}
#line 23 "inter/final-module/Chapter 2/Vanilla Constants.w"
;
		} else if (Str__eq(InterSymbol__identifier(con_name), TL_IS_7317)) {
			
{
#line 62 "inter/final-module/Chapter 2/Vanilla Constants.w"
	inter_pair val = ConstantInstruction__constant(P);
	text_stream *S = InterValuePairs__to_text(Inode__tree(P), val);
	segmentation_pos saved;
	TEMPORARY_TEXT(content)
	TEMPORARY_TEXT(length)
	WRITE_TO(content, "UUID://");
	for (int i=0, L=Str__len(S); i<L; i++)
		WRITE_TO(content, "%c", Characters__toupper(Str__get_at(S, i)));
	WRITE_TO(content, "//");
	WRITE_TO(length, "%d", (int) Str__len(content));

	Generators__begin_array(gen, TL_IS_7318, NULL, NULL, BYTE_ARRAY_FORMAT, -1, &saved);
	Generators__array_entry(gen, length, BYTE_ARRAY_FORMAT);
	LOOP_THROUGH_TEXT(pos, content) {
		TEMPORARY_TEXT(ch)
		WRITE_TO(ch, "'%c'", Str__get(pos));
		Generators__array_entry(gen, ch, BYTE_ARRAY_FORMAT);
		DISCARD_TEXT(ch)
	}
	Generators__end_array(gen, BYTE_ARRAY_FORMAT, -1, &saved);
	DISCARD_TEXT(length)
	DISCARD_TEXT(content)

}
#line 25 "inter/final-module/Chapter 2/Vanilla Constants.w"
;
		} else switch (ConstantInstruction__list_format(P)) {
			case CONST_LIST_FORMAT_NONE: 
{
#line 138 "inter/final-module/Chapter 2/Vanilla Constants.w"
	inter_pair val = ConstantInstruction__constant(P);
	if (InterValuePairs__is_text(val)) {
		text_stream *S = InterValuePairs__to_text(Inode__tree(P), val);
		VanillaConstants__defer_declaring_literal_text(gen, S, con_name);
	} else {
		Generators__declare_constant(gen, con_name, DATA_GDCFORM, NULL);
	}

}
#line 27 "inter/final-module/Chapter 2/Vanilla Constants.w"
; break;
			case CONST_LIST_FORMAT_SUM:
			case CONST_LIST_FORMAT_PRODUCT:
			case CONST_LIST_FORMAT_DIFFERENCE:
			case CONST_LIST_FORMAT_QUOTIENT: 
{
#line 135 "inter/final-module/Chapter 2/Vanilla Constants.w"
	Generators__declare_constant(gen, con_name, COMPUTED_GDCFORM, NULL);

}
#line 31 "inter/final-module/Chapter 2/Vanilla Constants.w"
; break;
			default:
				if (ConstantInstruction__is_a_genuine_list_format(
					ConstantInstruction__list_format(P))) {
					
{
#line 98 "inter/final-module/Chapter 2/Vanilla Constants.w"
	int format;
	if (ConstantInstruction__is_a_byte_format(ConstantInstruction__list_format(P))) {
		if (ConstantInstruction__is_a_bounded_format(ConstantInstruction__list_format(P)))
			format = BUFFER_ARRAY_FORMAT;
		else
			format = BYTE_ARRAY_FORMAT;
	} else {
		if (ConstantInstruction__is_a_bounded_format(ConstantInstruction__list_format(P)))
			format = TABLE_ARRAY_FORMAT;
		else
			format = WORD_ARRAY_FORMAT;
	}

	int zero_count = -1;
	int entry_count = ConstantInstruction__list_len(P);
	if (ConstantInstruction__is_a_by_extent_format(ConstantInstruction__list_format(P))) {
		inter_pair val = ConstantInstruction__list_entry(P, 0);
		zero_count = (int) ConstantInstruction__evaluate(InterPackage__scope_of(P), val);
	}

	segmentation_pos saved;
	if (Generators__begin_array(gen, InterSymbol__trans(con_name), con_name, P,
		format, zero_count, &saved)) {
		if (zero_count == -1) {
			for (int i=0; i<entry_count; i++) {
				TEMPORARY_TEXT(entry)
				CodeGen__select_temporary(gen, entry);
				CodeGen__pair(gen, P, ConstantInstruction__list_entry(P, i));
				CodeGen__deselect_temporary(gen);
				Generators__array_entry(gen, entry, format);
				DISCARD_TEXT(entry)
			}
		}
		Generators__end_array(gen, format, zero_count, &saved);
	}

}
#line 35 "inter/final-module/Chapter 2/Vanilla Constants.w"
; break;
				}
				internal_error("ungenerated constant format");
		}
	}
}

#line 156 "inter/final-module/Chapter 2/Vanilla Constants.w"
void VanillaConstants__definition_value(code_generation *gen, int form,
	inter_symbol *con_name, text_stream *val) {
	inter_tree_node *P = con_name->definition;
	text_stream *OUT = CodeGen__current(gen);
	switch (form) {
		case RAW_GDCFORM:
			if (Str__len(val) > 0) {
				WRITE("%S", val);
			} else {
				Generators__compile_literal_number(gen, 1, FALSE);
			}
			break;
		case MANGLED_GDCFORM:
			if (Str__len(val) > 0) {
				Generators__mangle(gen, OUT, val);
			} else {
				Generators__compile_literal_number(gen, 1, FALSE);
			}
			break;
		case DATA_GDCFORM:
			CodeGen__pair(gen, P, ConstantInstruction__constant(P));
			break;
		case COMPUTED_GDCFORM: {
			WRITE("(");
			for (int i=0; i<ConstantInstruction__list_len(P); i++) {
				if (i>0) {
					switch (ConstantInstruction__list_format(P)) {
						case CONST_LIST_FORMAT_SUM:        WRITE(" + "); break;
						case CONST_LIST_FORMAT_PRODUCT:    WRITE(" * "); break;
						case CONST_LIST_FORMAT_DIFFERENCE: WRITE(" - "); break;
						case CONST_LIST_FORMAT_QUOTIENT:   WRITE(" / "); break;
					}
				}
				int bracket = TRUE;
				inter_pair operand = ConstantInstruction__list_entry(P, i);
				if ((InterValuePairs__is_number(operand)) ||
					(InterValuePairs__is_symbolic(operand))) bracket = FALSE;
				if (bracket) WRITE("(");
				CodeGen__pair(gen, P, operand);
				if (bracket) WRITE(")");
			}
			WRITE(")");
			break;
		}
		case LITERAL_TEXT_GDCFORM:
			Generators__compile_literal_text(gen, val, FALSE);
			break;
	}
}

#line 216 "inter/final-module/Chapter 2/Vanilla Constants.w"
void VanillaConstants__defer_declaring_literal_text(code_generation *gen, text_stream *S,
	inter_symbol *con_name) {
	text_literal_holder *tlh = CREATE(text_literal_holder);
	tlh->literal_content = S;
	tlh->con_name = con_name;
	ADD_TO_LINKED_LIST(tlh, text_literal_holder, gen->text_literals);
}

#line 230 "inter/final-module/Chapter 2/Vanilla Constants.w"
void VanillaConstants__declare_text_literals(code_generation *gen) {
	int no_tlh = LinkedLists__len(gen->text_literals);
	if (no_tlh > 0) {
		text_literal_holder **sorted = (text_literal_holder **)
			(Memory__calloc(no_tlh, sizeof(text_literal_holder *), CODE_GENERATION_MREASON));
		int i = 0;
		text_literal_holder *tlh;
		LOOP_OVER_LINKED_LIST(tlh, text_literal_holder, gen->text_literals)
			sorted[i++] = tlh;
		qsort(sorted, (size_t) no_tlh, sizeof(text_literal_holder *),
			VanillaConstants__compare_tlh);
		for (int i=0; i<no_tlh; i++) {
			text_literal_holder *tlh = sorted[i];
			Generators__declare_constant(gen, tlh->con_name, LITERAL_TEXT_GDCFORM,
				tlh->literal_content);
		}
	}
}

#line 253 "inter/final-module/Chapter 2/Vanilla Constants.w"
int VanillaConstants__compare_tlh(const void *elem1, const void *elem2) {
	const text_literal_holder **e1 = (const text_literal_holder **) elem1;
	const text_literal_holder **e2 = (const text_literal_holder **) elem2;
	if ((*e1 == NULL) || (*e2 == NULL))
		internal_error("Disaster while sorting text literals");
	text_stream *s1 = (*e1)->literal_content;
	text_stream *s2 = (*e2)->literal_content;
	return Str__cmp(s1, s2);
}

#line 275 "inter/final-module/Chapter 2/Vanilla Constants.w"
uint32_t VanillaConstants__textual_real_to_uint32(text_stream *T) {
	int at = 0;
	inchar32_t lookahead = Str__get_at(T, at++);
	int expo=0; double intv=0, fracv=0;
	int expocount=0, intcount=0, fraccount=0, signbit=0;
	if (lookahead == '-') {
		signbit = 1;
		lookahead = Str__get_at(T, at++);
	} else if (lookahead == '+') {
		signbit = 0;
		lookahead = Str__get_at(T, at++);
	}
	while (VanillaConstants__character_digit_value(lookahead) < 10) {
		intv = 10.0*intv + VanillaConstants__character_digit_value(lookahead);
		intcount++;
		lookahead = Str__get_at(T, at++);
	}
	if (lookahead == '.') {
		double fracpow = 1.0;
		lookahead = Str__get_at(T, at++);
		while (VanillaConstants__character_digit_value(lookahead) < 10) {
			fracpow *= 0.1;
			fracv = fracv + fracpow*VanillaConstants__character_digit_value(lookahead);
			fraccount++;
			lookahead = Str__get_at(T, at++);
		}
	}
	if (lookahead == 'e' || lookahead == 'E') {
		int exposign = 0;
		lookahead = Str__get_at(T, at++);
		if (lookahead == '+' || lookahead == '-') {
			exposign = (lookahead == '-');
			lookahead = Str__get_at(T, at++);
		}
		while (VanillaConstants__character_digit_value(lookahead) < 10) {
			expo = 10*expo + VanillaConstants__character_digit_value(lookahead);
			expocount++;
			lookahead = Str__get_at(T, at++);
		}
		if (expocount == 0) {
			WRITE_TO(STDERR, "Floating-point literal '%S' must have digits after the 'e'", T);
			internal_error("bad floating-point literal");
		}
		if (exposign) { expo = -expo; }
	}
	if (intcount + fraccount == 0) {
		WRITE_TO(STDERR, "Floating-point literal '%S' must have digits", T);
		internal_error("bad floating-point literal");
	}
	return VanillaConstants__real_components_to_uint32(signbit, intv, fracv, expo);
}

#line 327 "inter/final-module/Chapter 2/Vanilla Constants.w"
int VanillaConstants__character_digit_value(inchar32_t c) {
	if ((c >= '0') && (c <= '9')) return (int) (c - '0');
	return 10;
}

#line 341 "inter/final-module/Chapter 2/Vanilla Constants.w"
double VanillaConstants__pow10_cheap(int expo) {
    static double powers[POW10_RANGE*2+1] = {
        0.00000001, 0.0000001, 0.000001, 0.00001, 0.0001, 0.001, 0.01, 0.1,
        1.0,
        10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0
    };
    double res = 1.0;
    if (expo < 0) {
        for (; expo < -POW10_RANGE; expo += POW10_RANGE) res *= powers[0];
        return res * powers[POW10_RANGE+expo];
    } else {
        for (; expo > POW10_RANGE; expo -= POW10_RANGE) res *= powers[POW10_RANGE*2];
        return res * powers[POW10_RANGE+expo];
    }
}

#line 368 "inter/final-module/Chapter 2/Vanilla Constants.w"
uint32_t VanillaConstants__real_components_to_uint32(int signbit, double intv,
	double fracv, int expo) {

    double absval = (intv + fracv) * VanillaConstants__pow10_cheap(expo);

    uint32_t sign = (signbit ? 0x80000000 : 0x0);

    if (isinf(absval)) return sign | 0x7f800000; 
    if (isnan(absval)) return sign | 0x7fc00000; 

   double mant = frexp(absval, &expo);

    
    if (0.5 <= mant && mant < 1.0) {
        mant *= 2.0;
        expo--;
    } else if (mant == 0.0) {
        expo = 0;
    } else {
        return sign | 0x7f800000; 
    }

    if (expo >= 128) {
        return sign | 0x7f800000; 
    } else if (expo < -126) {
        
        mant = ldexp(mant, 126 + expo);
        expo = 0;
    } else if (!(expo == 0 && mant == 0.0)) {
        expo += 127;
        mant -= 1.0; 
    }

    mant *= 8388608.0; 
    uint32_t fbits = (uint32_t)(mant + 0.5); 
    if (fbits >> 23) {
        
        fbits = 0;
        expo++;
        if (expo >= 255) return sign | 0x7f800000; 
    }

    return (sign) | ((uint32_t)(expo << 23)) | (fbits);
}

#line 14 "inter/final-module/Chapter 2/Vanilla Functions.w"
void VanillaFunctions__predeclare_functions(code_generation *gen) {
	InterTree__traverse(gen->from, VanillaFunctions__predeclare_this, gen, NULL, PACKAGE_IST);
}

#line 19 "inter/final-module/Chapter 2/Vanilla Functions.w"
void VanillaFunctions__predeclare_this(inter_tree *I, inter_tree_node *P, void *state) {
	code_generation *gen = (code_generation *) state;
	inter_symbol *fn_s = PackageInstruction__name_symbol(PackageInstruction__at_this_head(P));
	if (PackageInstruction__is_function(fn_s)) {
		vanilla_function *vf = VanillaFunctions__new(gen, fn_s);
		Generators__predeclare_function(gen, vf);
	}
}

#line 64 "inter/final-module/Chapter 2/Vanilla Functions.w"
void VanillaFunctions__syntax_synopsis(OUTPUT_STREAM, vanilla_function *vf) {
	text_stream *md = vf->phrase_syntax;
	for (int i=3, bracketed = FALSE; i<Str__len(md); i++) {
		inchar32_t c = Str__get_at(md, i);
		if (bracketed) {
			if (c == ')') bracketed = FALSE;
		} else if (c == '(') {
			PUT('X');
			bracketed = TRUE;
		} else if (Characters__isalpha(c)) {
			PUT(c);
		} else {
			PUT('_');
		}
	}
}

#line 84 "inter/final-module/Chapter 2/Vanilla Functions.w"
int VanillaFunctions__formal_arity(vanilla_function *vf) {
	int A = 0;
	LOOP_THROUGH_TEXT(pos, vf->phrase_syntax)
		if (Str__get(pos) == '(')
			A++;
	return A;
}

#line 95 "inter/final-module/Chapter 2/Vanilla Functions.w"
vanilla_function *VanillaFunctions__new(code_generation *gen, inter_symbol *fn_s) {
	inter_package *P = InterPackage__container(fn_s->definition);
	inter_package *PP = InterPackage__parent(P);
	text_stream *i7_syntax = PP?(Metadata__optional_textual(PP, TL_IS_7319)):NULL;
	vanilla_function *vf = CREATE(vanilla_function);
	vf->takes_variable_arguments = FALSE;
	vf->identifier = Str__duplicate(InterSymbol__trans(fn_s));
	vf->locals = NEW_LINKED_LIST(text_stream);
	vf->phrase_syntax = Str__duplicate(i7_syntax);
	inter_package *code_block = PackageInstruction__which(fn_s);
	vf->function_body = InterPackage__head(code_block);
	fn_s->translation_data = STORE_POINTER_vanilla_function(vf);
	VanillaFunctions__seek_locals(gen, vf->function_body, vf);
	vf->max_arity = LinkedLists__len(vf->locals);
	vf->formal_arity = VanillaFunctions__formal_arity(vf);
	if (Str__eq_insensitive(vf->identifier, TL_IS_7320)) {
		gen->defines_random = TRUE;
		vf->max_arity = 1;
	}
	return vf;
}

#line 126 "inter/final-module/Chapter 2/Vanilla Functions.w"
void VanillaFunctions__seek_locals(code_generation *gen, inter_tree_node *P,
	vanilla_function *vf) {
	if (Inode__is(P, LOCAL_IST)) {
		inter_symbol *local_s = LocalInstruction__variable(P);
		ADD_TO_LINKED_LIST(InterSymbol__trans(local_s), text_stream, vf->locals);
		if (Str__eq(InterSymbol__identifier(local_s), TL_IS_7321))
			vf->takes_variable_arguments = TRUE;
	}
	LOOP_THROUGH_INTER_CHILDREN(F, P) VanillaFunctions__seek_locals(gen, F, vf);
}

#line 140 "inter/final-module/Chapter 2/Vanilla Functions.w"
void VanillaFunctions__declare_function(code_generation *gen, inter_symbol *fn_s) {
	vanilla_function *vf = RETRIEVE_POINTER_vanilla_function(fn_s->translation_data);
	Generators__declare_function(gen, vf);
}

#line 146 "inter/final-module/Chapter 2/Vanilla Functions.w"
void VanillaFunctions__invoke_function(code_generation *gen, inter_symbol *fn_s,
	inter_tree_node *P, int void_context) {
	inter_tree_node *D = fn_s->definition;
	if ((Inode__is(D, CONSTANT_IST)) &&
		(ConstantInstruction__list_format(D) == CONST_LIST_FORMAT_NONE)) {
		inter_pair val = ConstantInstruction__constant(D);
		if (InterValuePairs__is_symbolic(val)) {
			inter_symbol *S = InterValuePairs__to_symbol_at(val, D);
			if (S) fn_s = S;
		}
	}
	vanilla_function *vf = RETRIEVE_POINTER_vanilla_function(fn_s->translation_data);
	if (vf == NULL) internal_error("no translation data");
	Generators__invoke_function(gen, P, vf, void_context);
}

#line 66 "inter/final-module/Chapter 2/Vanilla Objects.w"
void VanillaObjects__declare_properties(code_generation *gen) {
	dictionary *first_with_name = Dictionaries__new(1024, FALSE); 
	dictionary *last_with_name = Dictionaries__new(1024, FALSE); 
	dictionary *all_with_name = Dictionaries__new(1024, FALSE); 

	inter_symbol *prop_name;
	LOOP_OVER_LINKED_LIST(prop_name, inter_symbol, gen->assimilated_properties)
		
{
#line 83 "inter/final-module/Chapter 2/Vanilla Objects.w"
	text_stream *name = InterSymbol__trans(prop_name);
	if (Dictionaries__find(last_with_name, name) == NULL) {
		text_stream *inner_name = Str__duplicate(name);
		Dictionaries__create(last_with_name, inner_name);
		Dictionaries__write_value(last_with_name, inner_name, (void *) prop_name);
		linked_list *L = NEW_LINKED_LIST(inter_symbol);
		ADD_TO_LINKED_LIST(prop_name, inter_symbol, L);
		Dictionaries__create(all_with_name, inner_name);
		Dictionaries__write_value(all_with_name, inner_name, (void *) L);
	} else {
		Dictionaries__write_value(last_with_name, name, (void *) prop_name);
		linked_list *L = Dictionaries__read_value(all_with_name, name);
		ADD_TO_LINKED_LIST(prop_name, inter_symbol, L);
	}

}
#line 73 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	LOOP_OVER_LINKED_LIST(prop_name, inter_symbol, gen->unassimilated_properties)
		
{
#line 83 "inter/final-module/Chapter 2/Vanilla Objects.w"
	text_stream *name = InterSymbol__trans(prop_name);
	if (Dictionaries__find(last_with_name, name) == NULL) {
		text_stream *inner_name = Str__duplicate(name);
		Dictionaries__create(last_with_name, inner_name);
		Dictionaries__write_value(last_with_name, inner_name, (void *) prop_name);
		linked_list *L = NEW_LINKED_LIST(inter_symbol);
		ADD_TO_LINKED_LIST(prop_name, inter_symbol, L);
		Dictionaries__create(all_with_name, inner_name);
		Dictionaries__write_value(all_with_name, inner_name, (void *) L);
	} else {
		Dictionaries__write_value(last_with_name, name, (void *) prop_name);
		linked_list *L = Dictionaries__read_value(all_with_name, name);
		ADD_TO_LINKED_LIST(prop_name, inter_symbol, L);
	}

}
#line 75 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	LOOP_OVER_LINKED_LIST(prop_name, inter_symbol, gen->assimilated_properties)
		
{
#line 124 "inter/final-module/Chapter 2/Vanilla Objects.w"
	text_stream *name = InterSymbol__trans(prop_name);
	text_stream *inner_name = NULL;
	if (Dictionaries__find(first_with_name, name) == NULL) {
		LOGIF(PROPERTY_ALLOCATION, "! NEW name=%S   sname=%S   eor=%d   assim=%d\n",
			name, InterSymbol__identifier(prop_name),
			VanillaObjects__is_either_or_property(prop_name),
			SymbolAnnotation__get_b(prop_name, ASSIMILATED_IANN));
		inner_name = Str__duplicate(name);
		Dictionaries__create(first_with_name, inner_name);
		Dictionaries__write_value(first_with_name, inner_name, (void *) prop_name);
		SymbolAnnotation__set_t(gen->from, InterSymbol__package(prop_name),
			prop_name, INNER_PROPERTY_NAME_IANN, inner_name);
		
{
#line 157 "inter/final-module/Chapter 2/Vanilla Objects.w"
	text_stream *array_name = Str__new();
	WRITE_TO(array_name, "A_%S", inner_name);
	InterSymbol__set_translate(prop_name, array_name);

	linked_list *all_forms = (linked_list *) Dictionaries__read_value(all_with_name, name);

	segmentation_pos saved;
	Generators__begin_array(gen, array_name, prop_name, NULL, WORD_ARRAY_FORMAT, -1, &saved);
	Generators__declare_property(gen, prop_name, all_forms);
	
{
#line 173 "inter/final-module/Chapter 2/Vanilla Objects.w"
	if (VanillaObjects__is_either_or_property(prop_name))
		Generators__array_entry(gen, TL_IS_7323, WORD_ARRAY_FORMAT);
	else
		Generators__array_entry(gen, TL_IS_7324, WORD_ARRAY_FORMAT);

}
#line 166 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	
{
#line 182 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *last_prop_name =
		(inter_symbol *) Dictionaries__read_value(last_with_name, name);
	text_stream *pname =
		Metadata__optional_textual(InterSymbol__package(last_prop_name), TL_IS_7325);
	if (pname == NULL) pname = TL_IS_7326;
	TEMPORARY_TEXT(entry)
	CodeGen__select_temporary(gen, entry);
	Generators__compile_literal_text(gen, pname, TRUE);
	CodeGen__deselect_temporary(gen);
	Generators__array_entry(gen, entry, WORD_ARRAY_FORMAT);
	DISCARD_TEXT(entry)

}
#line 167 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	
{
#line 209 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree *I = gen->from;
	inter_symbol *eprop_name;
	LOOP_OVER_LINKED_LIST(eprop_name, inter_symbol, all_forms) {
		inter_node_list *EVL =
			InterWarehouse__get_node_list(InterTree__warehouse(I),
				PropertyInstruction__permissions_list(eprop_name));
		
{
#line 221 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *kind_s;
	LOOP_OVER_LINKED_LIST(kind_s, inter_symbol, gen->kinds_in_declaration_order)
		if (VanillaObjects__is_kind_of_object(gen, kind_s)) {
			inter_tree_node *X;
			LOOP_THROUGH_INTER_NODE_LIST(X, EVL) {
				inter_symbol *owner_s = PermissionInstruction__owner(X);
				if (owner_s == kind_s)
					Generators__symbol_array_entry(gen, kind_s, WORD_ARRAY_FORMAT);
			}
		}

}
#line 215 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
		
{
#line 236 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *inst_s;
	LOOP_OVER_LINKED_LIST(inst_s, inter_symbol, gen->instances_in_declaration_order)
		if (VanillaObjects__is_kind_of_object(gen, InstanceInstruction__typename(inst_s))) {
			inter_tree_node *X;
			LOOP_THROUGH_INTER_NODE_LIST(X, EVL) {
				inter_symbol *owner_s = PermissionInstruction__owner(X);
				if (owner_s == inst_s)
					Generators__symbol_array_entry(gen, inst_s, WORD_ARRAY_FORMAT);
			}
		}

}
#line 216 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
		
{
#line 254 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, EVL) {
		inter_symbol *owner_s = PermissionInstruction__owner(X);
		if (owner_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) {
			Generators__mangled_array_entry(gen, TL_IS_7327, WORD_ARRAY_FORMAT);
			inter_symbol *kind_s;
			LOOP_OVER_LINKED_LIST(kind_s, inter_symbol, gen->kinds_in_declaration_order) {
				if (TypenameInstruction__super(kind_s) == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) {
					Generators__symbol_array_entry(gen, kind_s, WORD_ARRAY_FORMAT);
				}
			}
		}
	}

}
#line 217 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	}

}
#line 168 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	Generators__mangled_array_entry(gen, TL_IS_7322, WORD_ARRAY_FORMAT);
	Generators__end_array(gen, WORD_ARRAY_FORMAT, -1, &saved);

}
#line 136 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	} else {
		LOGIF(PROPERTY_ALLOCATION, "! OLD name=%S   sname=%S   eor=%d   assim=%d\n",
			name, InterSymbol__identifier(prop_name),
			VanillaObjects__is_either_or_property(prop_name),
			SymbolAnnotation__get_b(prop_name, ASSIMILATED_IANN));
		inter_symbol *existing_prop_name =
			(inter_symbol *) Dictionaries__read_value(first_with_name, name);
		inner_name = VanillaObjects__inner_property_name(gen, existing_prop_name);
		InterSymbol__set_translate(prop_name, InterSymbol__trans(existing_prop_name));
		SymbolAnnotation__set_t(gen->from, InterSymbol__package(prop_name),
			prop_name, INNER_PROPERTY_NAME_IANN, inner_name);
	}
	LOGIF(PROPERTY_ALLOCATION, "! Translation %S, inner name %S\n",
		InterSymbol__trans(prop_name), VanillaObjects__inner_property_name(gen, prop_name));

}
#line 77 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	LOOP_OVER_LINKED_LIST(prop_name, inter_symbol, gen->unassimilated_properties)
		
{
#line 124 "inter/final-module/Chapter 2/Vanilla Objects.w"
	text_stream *name = InterSymbol__trans(prop_name);
	text_stream *inner_name = NULL;
	if (Dictionaries__find(first_with_name, name) == NULL) {
		LOGIF(PROPERTY_ALLOCATION, "! NEW name=%S   sname=%S   eor=%d   assim=%d\n",
			name, InterSymbol__identifier(prop_name),
			VanillaObjects__is_either_or_property(prop_name),
			SymbolAnnotation__get_b(prop_name, ASSIMILATED_IANN));
		inner_name = Str__duplicate(name);
		Dictionaries__create(first_with_name, inner_name);
		Dictionaries__write_value(first_with_name, inner_name, (void *) prop_name);
		SymbolAnnotation__set_t(gen->from, InterSymbol__package(prop_name),
			prop_name, INNER_PROPERTY_NAME_IANN, inner_name);
		
{
#line 157 "inter/final-module/Chapter 2/Vanilla Objects.w"
	text_stream *array_name = Str__new();
	WRITE_TO(array_name, "A_%S", inner_name);
	InterSymbol__set_translate(prop_name, array_name);

	linked_list *all_forms = (linked_list *) Dictionaries__read_value(all_with_name, name);

	segmentation_pos saved;
	Generators__begin_array(gen, array_name, prop_name, NULL, WORD_ARRAY_FORMAT, -1, &saved);
	Generators__declare_property(gen, prop_name, all_forms);
	
{
#line 173 "inter/final-module/Chapter 2/Vanilla Objects.w"
	if (VanillaObjects__is_either_or_property(prop_name))
		Generators__array_entry(gen, TL_IS_7323, WORD_ARRAY_FORMAT);
	else
		Generators__array_entry(gen, TL_IS_7324, WORD_ARRAY_FORMAT);

}
#line 166 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	
{
#line 182 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *last_prop_name =
		(inter_symbol *) Dictionaries__read_value(last_with_name, name);
	text_stream *pname =
		Metadata__optional_textual(InterSymbol__package(last_prop_name), TL_IS_7325);
	if (pname == NULL) pname = TL_IS_7326;
	TEMPORARY_TEXT(entry)
	CodeGen__select_temporary(gen, entry);
	Generators__compile_literal_text(gen, pname, TRUE);
	CodeGen__deselect_temporary(gen);
	Generators__array_entry(gen, entry, WORD_ARRAY_FORMAT);
	DISCARD_TEXT(entry)

}
#line 167 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	
{
#line 209 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree *I = gen->from;
	inter_symbol *eprop_name;
	LOOP_OVER_LINKED_LIST(eprop_name, inter_symbol, all_forms) {
		inter_node_list *EVL =
			InterWarehouse__get_node_list(InterTree__warehouse(I),
				PropertyInstruction__permissions_list(eprop_name));
		
{
#line 221 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *kind_s;
	LOOP_OVER_LINKED_LIST(kind_s, inter_symbol, gen->kinds_in_declaration_order)
		if (VanillaObjects__is_kind_of_object(gen, kind_s)) {
			inter_tree_node *X;
			LOOP_THROUGH_INTER_NODE_LIST(X, EVL) {
				inter_symbol *owner_s = PermissionInstruction__owner(X);
				if (owner_s == kind_s)
					Generators__symbol_array_entry(gen, kind_s, WORD_ARRAY_FORMAT);
			}
		}

}
#line 215 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
		
{
#line 236 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *inst_s;
	LOOP_OVER_LINKED_LIST(inst_s, inter_symbol, gen->instances_in_declaration_order)
		if (VanillaObjects__is_kind_of_object(gen, InstanceInstruction__typename(inst_s))) {
			inter_tree_node *X;
			LOOP_THROUGH_INTER_NODE_LIST(X, EVL) {
				inter_symbol *owner_s = PermissionInstruction__owner(X);
				if (owner_s == inst_s)
					Generators__symbol_array_entry(gen, inst_s, WORD_ARRAY_FORMAT);
			}
		}

}
#line 216 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
		
{
#line 254 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, EVL) {
		inter_symbol *owner_s = PermissionInstruction__owner(X);
		if (owner_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) {
			Generators__mangled_array_entry(gen, TL_IS_7327, WORD_ARRAY_FORMAT);
			inter_symbol *kind_s;
			LOOP_OVER_LINKED_LIST(kind_s, inter_symbol, gen->kinds_in_declaration_order) {
				if (TypenameInstruction__super(kind_s) == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) {
					Generators__symbol_array_entry(gen, kind_s, WORD_ARRAY_FORMAT);
				}
			}
		}
	}

}
#line 217 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	}

}
#line 168 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	Generators__mangled_array_entry(gen, TL_IS_7322, WORD_ARRAY_FORMAT);
	Generators__end_array(gen, WORD_ARRAY_FORMAT, -1, &saved);

}
#line 136 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	} else {
		LOGIF(PROPERTY_ALLOCATION, "! OLD name=%S   sname=%S   eor=%d   assim=%d\n",
			name, InterSymbol__identifier(prop_name),
			VanillaObjects__is_either_or_property(prop_name),
			SymbolAnnotation__get_b(prop_name, ASSIMILATED_IANN));
		inter_symbol *existing_prop_name =
			(inter_symbol *) Dictionaries__read_value(first_with_name, name);
		inner_name = VanillaObjects__inner_property_name(gen, existing_prop_name);
		InterSymbol__set_translate(prop_name, InterSymbol__trans(existing_prop_name));
		SymbolAnnotation__set_t(gen->from, InterSymbol__package(prop_name),
			prop_name, INNER_PROPERTY_NAME_IANN, inner_name);
	}
	LOGIF(PROPERTY_ALLOCATION, "! Translation %S, inner name %S\n",
		InterSymbol__trans(prop_name), VanillaObjects__inner_property_name(gen, prop_name));

}
#line 79 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
}

#line 271 "inter/final-module/Chapter 2/Vanilla Objects.w"
text_stream *VanillaObjects__inner_property_name(code_generation *gen, inter_symbol *prop_name) {
	text_stream *inner_name = SymbolAnnotation__get_t(prop_name,
		gen->from, INNER_PROPERTY_NAME_IANN);
	if (inner_name == NULL) inner_name = TL_IS_7328;
	return inner_name;
}

#line 293 "inter/final-module/Chapter 2/Vanilla Objects.w"
void VanillaObjects__declare_kinds_and_instances(code_generation *gen) {
	
{
#line 304 "inter/final-module/Chapter 2/Vanilla Objects.w"
	int unique_kovp_id = 0;
	inter_symbol *kind_s;
	LOOP_OVER_LINKED_LIST(kind_s, inter_symbol, gen->kinds_in_declaration_order) {
		if (VanillaObjects__value_kind_with_properties(gen, kind_s)) {
			segmentation_pos saved;
			Generators__declare_kind(gen, kind_s, &saved);
			inter_symbol *prop_name;
			LOOP_OVER_LINKED_LIST(prop_name, inter_symbol, gen->unassimilated_properties)
				CodeGen__unmark(prop_name);
			
{
#line 320 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_node_list *FL = TypenameInstruction__permissions_list(kind_s);
	
{
#line 333 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, FL) {
		inter_symbol *prop_name = PermissionInstruction__property(X);
		if (prop_name == NULL) internal_error("no property");
		if (CodeGen__marked(prop_name) == FALSE) {
			CodeGen__mark(prop_name);
			
{
#line 362 "inter/final-module/Chapter 2/Vanilla Objects.w"
	text_stream *ident = NULL;
	inter_symbol *store = PermissionInstruction__storage(X);
	if (store) {
		ident = InterSymbol__trans(store);
	} else {
		ident = Str__new();
		WRITE_TO(ident, "KOVP_%d", unique_kovp_id++);
		
{
#line 381 "inter/final-module/Chapter 2/Vanilla Objects.w"
	segmentation_pos saved;
	Generators__begin_array(gen, ident, NULL, NULL, TABLE_ARRAY_FORMAT, -1, &saved);
	Generators__array_entry(gen, TL_IS_7329, TABLE_ARRAY_FORMAT);
	Generators__array_entry(gen, TL_IS_7330, TABLE_ARRAY_FORMAT);
	inter_symbol *inst_s;
	LOOP_OVER_LINKED_LIST(inst_s, inter_symbol, gen->instances_in_declaration_order) {
		if (TypenameInstruction__is_a(InstanceInstruction__typename(inst_s), kind_s)) {
			int found = 0;
			inter_node_list *PVL = InstanceInstruction__properties_list(inst_s);
			
{
#line 399 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *Y;
	LOOP_THROUGH_INTER_NODE_LIST(Y, PVL) {
		inter_symbol *p_name = PropertyValueInstruction__property(Y);
		if ((p_name == prop_name) && (found == 0)) {
			found = 1;
			inter_pair pair = PropertyValueInstruction__value(Y);
			TEMPORARY_TEXT(val)
			CodeGen__select_temporary(gen, val);
			CodeGen__pair(gen, Y, pair);
			CodeGen__deselect_temporary(gen);
			Generators__array_entry(gen, val, TABLE_ARRAY_FORMAT);
			DISCARD_TEXT(val)
		}
	}

}
#line 390 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
			PVL = TypenameInstruction__properties_list(kind_s);
			
{
#line 399 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *Y;
	LOOP_THROUGH_INTER_NODE_LIST(Y, PVL) {
		inter_symbol *p_name = PropertyValueInstruction__property(Y);
		if ((p_name == prop_name) && (found == 0)) {
			found = 1;
			inter_pair pair = PropertyValueInstruction__value(Y);
			TEMPORARY_TEXT(val)
			CodeGen__select_temporary(gen, val);
			CodeGen__pair(gen, Y, pair);
			CodeGen__deselect_temporary(gen);
			Generators__array_entry(gen, val, TABLE_ARRAY_FORMAT);
			DISCARD_TEXT(val)
		}
	}

}
#line 392 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
			if (found == 0) Generators__array_entry(gen, TL_IS_7331, TABLE_ARRAY_FORMAT);
		}
	}
	Generators__end_array(gen, TABLE_ARRAY_FORMAT, -1, &saved);

}
#line 369 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	}
	Generators__assign_properties(gen, kind_s, prop_name, ident);

}
#line 339 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
		}
	}

}
#line 321 "inter/final-module/Chapter 2/Vanilla Objects.w"
;

}
#line 313 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
			
{
#line 324 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *inst_s;
	LOOP_OVER_LINKED_LIST(inst_s, inter_symbol, gen->instances_in_declaration_order) {
		if (TypenameInstruction__is_a(InstanceInstruction__typename(inst_s), kind_s)) {
			inter_node_list *FL = InstanceInstruction__permissions_list(inst_s);
			
{
#line 333 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, FL) {
		inter_symbol *prop_name = PermissionInstruction__property(X);
		if (prop_name == NULL) internal_error("no property");
		if (CodeGen__marked(prop_name) == FALSE) {
			CodeGen__mark(prop_name);
			
{
#line 362 "inter/final-module/Chapter 2/Vanilla Objects.w"
	text_stream *ident = NULL;
	inter_symbol *store = PermissionInstruction__storage(X);
	if (store) {
		ident = InterSymbol__trans(store);
	} else {
		ident = Str__new();
		WRITE_TO(ident, "KOVP_%d", unique_kovp_id++);
		
{
#line 381 "inter/final-module/Chapter 2/Vanilla Objects.w"
	segmentation_pos saved;
	Generators__begin_array(gen, ident, NULL, NULL, TABLE_ARRAY_FORMAT, -1, &saved);
	Generators__array_entry(gen, TL_IS_7329, TABLE_ARRAY_FORMAT);
	Generators__array_entry(gen, TL_IS_7330, TABLE_ARRAY_FORMAT);
	inter_symbol *inst_s;
	LOOP_OVER_LINKED_LIST(inst_s, inter_symbol, gen->instances_in_declaration_order) {
		if (TypenameInstruction__is_a(InstanceInstruction__typename(inst_s), kind_s)) {
			int found = 0;
			inter_node_list *PVL = InstanceInstruction__properties_list(inst_s);
			
{
#line 399 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *Y;
	LOOP_THROUGH_INTER_NODE_LIST(Y, PVL) {
		inter_symbol *p_name = PropertyValueInstruction__property(Y);
		if ((p_name == prop_name) && (found == 0)) {
			found = 1;
			inter_pair pair = PropertyValueInstruction__value(Y);
			TEMPORARY_TEXT(val)
			CodeGen__select_temporary(gen, val);
			CodeGen__pair(gen, Y, pair);
			CodeGen__deselect_temporary(gen);
			Generators__array_entry(gen, val, TABLE_ARRAY_FORMAT);
			DISCARD_TEXT(val)
		}
	}

}
#line 390 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
			PVL = TypenameInstruction__properties_list(kind_s);
			
{
#line 399 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *Y;
	LOOP_THROUGH_INTER_NODE_LIST(Y, PVL) {
		inter_symbol *p_name = PropertyValueInstruction__property(Y);
		if ((p_name == prop_name) && (found == 0)) {
			found = 1;
			inter_pair pair = PropertyValueInstruction__value(Y);
			TEMPORARY_TEXT(val)
			CodeGen__select_temporary(gen, val);
			CodeGen__pair(gen, Y, pair);
			CodeGen__deselect_temporary(gen);
			Generators__array_entry(gen, val, TABLE_ARRAY_FORMAT);
			DISCARD_TEXT(val)
		}
	}

}
#line 392 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
			if (found == 0) Generators__array_entry(gen, TL_IS_7331, TABLE_ARRAY_FORMAT);
		}
	}
	Generators__end_array(gen, TABLE_ARRAY_FORMAT, -1, &saved);

}
#line 369 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	}
	Generators__assign_properties(gen, kind_s, prop_name, ident);

}
#line 339 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
		}
	}

}
#line 328 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
		}
	}

}
#line 314 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
			Generators__end_kind(gen, kind_s, saved);
		}
	}

}
#line 294 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	
{
#line 419 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *kind_s;
	LOOP_OVER_LINKED_LIST(kind_s, inter_symbol, gen->kinds_in_declaration_order) {
		if ((kind_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) ||
			(VanillaObjects__is_kind_of_object(gen, kind_s))) {
			segmentation_pos saved;
			Generators__declare_kind(gen, kind_s, &saved);
			VanillaObjects__append(gen, kind_s);
			inter_node_list *FL = TypenameInstruction__properties_list(kind_s);
			
{
#line 462 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, FL)
		Generators__assign_property(gen,
			PropertyValueInstruction__property(X),
			PropertyValueInstruction__value(X),
			X);

}
#line 427 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
			Generators__end_kind(gen, kind_s, saved);
		}
	}

}
#line 295 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
	
{
#line 439 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_symbol *inst_s;
	LOOP_OVER_LINKED_LIST(inst_s, inter_symbol, gen->instances_in_declaration_order) {
		inter_symbol *inst_kind = InstanceInstruction__typename(inst_s);
		int N = -1;
		inter_symbol *object_kind = RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM);
		if ((object_kind == NULL) || (TypenameInstruction__is_a(inst_kind, object_kind) == FALSE))
			N = (int) InterValuePairs__to_number(
				InstanceInstruction__enumerated_value(inst_s));
		segmentation_pos saved;
		Generators__declare_instance(gen, inst_s, inst_kind, N, &saved);
		if (TypenameInstruction__is_a(inst_kind, RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM))) {
			VanillaObjects__append(gen, inst_s);
			inter_node_list *FL = InstanceInstruction__properties_list(inst_s);
			
{
#line 462 "inter/final-module/Chapter 2/Vanilla Objects.w"
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, FL)
		Generators__assign_property(gen,
			PropertyValueInstruction__property(X),
			PropertyValueInstruction__value(X),
			X);

}
#line 452 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
		}
		Generators__end_instance(gen, inst_s, inst_kind, saved);
	}

}
#line 296 "inter/final-module/Chapter 2/Vanilla Objects.w"
;
}

#line 487 "inter/final-module/Chapter 2/Vanilla Objects.w"
void VanillaObjects__append(code_generation *gen, inter_symbol *symb) {
	text_stream *OUT = CodeGen__current(gen);
	inter_tree *I = gen->from;
	text_stream *S = SymbolAnnotation__get_t(symb, I, APPEND_IANN);
	if (Str__len(S) > 0) Vanilla__splat_matter(OUT, I, S);
}

#line 498 "inter/final-module/Chapter 2/Vanilla Objects.w"
int VanillaObjects__weak_id(inter_symbol *kind_s) {
	inter_package *pack = InterPackage__container(kind_s->definition);
	inter_symbol *weak_s = Metadata__optional_symbol(pack, TL_IS_7332);
	int alt_N = -1;
	if (weak_s) alt_N = InterSymbol__evaluate_to_int(weak_s);
	if (alt_N >= 0) return alt_N;
	return 0;
}

#line 510 "inter/final-module/Chapter 2/Vanilla Objects.w"
int VanillaObjects__is_kind_of_object(code_generation *gen, inter_symbol *kind_s) {
	inter_symbol *object_kind = RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM);
	if (object_kind == NULL) return FALSE;
	if (kind_s == object_kind) return FALSE;
	if (InterTypes__is_unchecked(InterTypes__from_type_name(kind_s))) return FALSE;
	if (TypenameInstruction__is_a(kind_s, object_kind)) return TRUE;
	return FALSE;
}

#line 522 "inter/final-module/Chapter 2/Vanilla Objects.w"
int VanillaObjects__value_kind_with_properties(code_generation *gen, inter_symbol *kind_s) {
	if (VanillaObjects__is_kind_of_object(gen, kind_s)) return FALSE;
	if (kind_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) return FALSE;
	if (InterTypes__is_unchecked(InterTypes__from_type_name(kind_s))) return FALSE;
	inter_node_list *FL = TypenameInstruction__permissions_list(kind_s);
	if (InterNodeList__empty(FL) == FALSE) return TRUE;
	inter_symbol *inst_s;
	LOOP_OVER_LINKED_LIST(inst_s, inter_symbol, gen->instances_in_declaration_order) {
		if (TypenameInstruction__is_a(InstanceInstruction__typename(inst_s), kind_s)) {
			inter_node_list *FL = InstanceInstruction__permissions_list(inst_s);
			if (InterNodeList__empty(FL) == FALSE) return TRUE;
		}
	}
	return FALSE;
}

#line 542 "inter/final-module/Chapter 2/Vanilla Objects.w"
int VanillaObjects__is_property_of_values(code_generation *gen, inter_symbol *prop_s) {
	inter_tree *I = gen->from;
	inter_node_list *PL =
		InterWarehouse__get_node_list(
			InterTree__warehouse(I),
			PropertyInstruction__permissions_list(prop_s));
	if (PL == NULL) internal_error("no permissions list");
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, PL) {
		inter_symbol *owner_s = PermissionInstruction__owner(X);
		if (owner_s == NULL) internal_error("bad owner");
		inter_symbol *owner_kind_s = NULL;
		inter_tree_node *D = InterSymbol__definition(owner_s);
		if (Inode__is(D, INSTANCE_IST)) {
			owner_kind_s = InstanceInstruction__typename(owner_s);
		} else {
			owner_kind_s = owner_s;
		}
		if (VanillaObjects__is_kind_of_object(gen, owner_kind_s) == FALSE)
			return TRUE;
	}
	return FALSE;
}

#line 569 "inter/final-module/Chapter 2/Vanilla Objects.w"
int VanillaObjects__is_either_or_property(inter_symbol *prop_s) {
	inter_type type = InterTypes__of_symbol(prop_s);
	if (InterTypes__constructor_code(type) == INT2_ITCONC) return TRUE;
	return FALSE;
}

#line 581 "inter/final-module/Chapter 2/Vanilla Objects.w"
int VanillaObjects__spatial_depth(inter_symbol *inst_s) {
	inter_package *pack = InterSymbol__package(inst_s);
	return (int) Metadata__read_optional_numeric(pack, TL_IS_7333);
}

#line 26 "inter/final-module/Chapter 2/Vanilla Code.w"
void VanillaCode__code(code_generation *gen, inter_tree_node *P) {
	int old_level = gen->void_level;
	gen->void_level = Inode__get_level(P) + 1;
	VNODE_ALLC;
	gen->void_level = old_level;
}

#line 33 "inter/final-module/Chapter 2/Vanilla Code.w"
void VanillaCode__evaluation(code_generation *gen, inter_tree_node *P) { VNODE_ALLC; }
void VanillaCode__reference(code_generation *gen, inter_tree_node *P)  { VNODE_ALLC; }
void VanillaCode__cast(code_generation *gen, inter_tree_node *P)       { VNODE_ALLC; }

#line 41 "inter/final-module/Chapter 2/Vanilla Code.w"
void VanillaCode__label(code_generation *gen, inter_tree_node *P) {
	inter_symbol *lab_name = LabelInstruction__label_symbol(P);
	Generators__place_label(gen, InterSymbol__identifier(lab_name));
}

#line 52 "inter/final-module/Chapter 2/Vanilla Code.w"
void VanillaCode__inv(code_generation *gen, inter_tree_node *P) {
	int void_context = FALSE;
	if (Inode__get_level(P) == gen->void_level) void_context = TRUE;
	switch (InvInstruction__method(P)) {
		case PRIMITIVE_INVMETH: 
{
#line 64 "inter/final-module/Chapter 2/Vanilla Code.w"
	inter_symbol *primitive_s = InvInstruction__primitive(P);
	if (primitive_s == NULL) internal_error("no primitive");
	Generators__invoke_primitive(gen, primitive_s, P, void_context);

}
#line 56 "inter/final-module/Chapter 2/Vanilla Code.w"
; break;
		case FUNCTION_INVMETH: 
{
#line 69 "inter/final-module/Chapter 2/Vanilla Code.w"
	inter_symbol *function_s = InvInstruction__function(P);
	if (function_s == NULL) internal_error("no function");
	VanillaFunctions__invoke_function(gen, function_s, P, void_context);

}
#line 57 "inter/final-module/Chapter 2/Vanilla Code.w"
; break;
		case OPCODE_INVMETH: 
{
#line 74 "inter/final-module/Chapter 2/Vanilla Code.w"
	text_stream *opcode_name = InvInstruction__opcode(P);
	inter_tree_node *operands[MAX_OPERANDS_IN_INTER_ASSEMBLY], *label = NULL;
	int operand_count = 0;
	int label_sense = NOT_APPLICABLE;
	
{
#line 89 "inter/final-module/Chapter 2/Vanilla Code.w"
	LOOP_THROUGH_INTER_CHILDREN(F, P) {
		if (Inode__is(F, ASSEMBLY_IST)) {
			if (AssemblyInstruction__which_marker(F) == ASM_NEG_ASMMARKER) {
				label_sense = FALSE;
				continue;
			}
		}
		if (Inode__is(F, LAB_IST)) {
			if (label_sense == NOT_APPLICABLE) label_sense = TRUE;
			label = F; continue;
		}
		if (operand_count < MAX_OPERANDS_IN_INTER_ASSEMBLY)
			operands[operand_count++] = F;
	}

}
#line 78 "inter/final-module/Chapter 2/Vanilla Code.w"
;
	Generators__invoke_opcode(gen, opcode_name, operand_count, operands, label,
		label_sense);

}
#line 58 "inter/final-module/Chapter 2/Vanilla Code.w"
; break;
		default: internal_error("unknown invocation method");
	}
}

#line 112 "inter/final-module/Chapter 2/Vanilla Code.w"
void VanillaCode__val_or_ref(code_generation *gen, inter_tree_node *P, int ref) {
	inter_pair val = InterValuePairs__undef();
	if (Inode__is(P, VAL_IST)) val = ValInstruction__value(P);
	if (Inode__is(P, REF_IST)) val = RefInstruction__value(P);
	if (InterValuePairs__is_symbolic(val)) {
		inter_symbol *named_s = InterValuePairs__to_symbol_at(val, P);
		if ((Str__eq(InterSymbol__trans(named_s), TL_IS_7334)) ||
			(Inode__is(named_s->definition, VARIABLE_IST))) {
			Generators__evaluate_variable(gen, named_s, ref);
		} else {
			Generators__compile_literal_symbol(gen, named_s);
		}
	} else if (InterValuePairs__is_undef(val)) {
		internal_error("undef val/ref in Inter tree");
	} else {
		CodeGen__pair(gen, P, val);
	}
}

#line 135 "inter/final-module/Chapter 2/Vanilla Code.w"
void VanillaCode__lab(code_generation *gen, inter_tree_node *P) {
	inter_symbol *label_s = LabInstruction__label_symbol(P);
	if (label_s == NULL) internal_error("unknown label in lab in Inter tree");
	Generators__evaluate_label(gen, InterSymbol__identifier(label_s));
}

#line 145 "inter/final-module/Chapter 2/Vanilla Code.w"
void VanillaCode__assembly(code_generation *gen, inter_tree_node *P) {
	inter_ti which = AssemblyInstruction__which_marker(P);
	Generators__assembly_marker(gen, which);
}

#line 153 "inter/final-module/Chapter 2/Vanilla Code.w"
void VanillaCode__place_provenance(code_generation *gen, inter_tree_node *P) {
	text_provenance prov = ProvenanceInstruction__provenance(P);
	Generators__place_provenance(gen, &prov);
}

#line 32 "inter/final-module/Chapter 2/Vanilla IF.w"
int VanillaIF__compare_dwords(const void *ent1, const void *ent2) {
	text_stream *tx1 = (*((const vanilla_dword **) ent1))->text;
	text_stream *tx2 = (*((const vanilla_dword **) ent2))->text;
	return Str__cmp_insensitive(tx1, tx2);
}

#line 42 "inter/final-module/Chapter 2/Vanilla IF.w"
vanilla_dword *VanillaIF__find_dword(code_generation *gen, text_stream *S,
	int pluralise) {
	TEMPORARY_TEXT(K)
	LOOP_THROUGH_TEXT(pos, S)
		PUT_TO(K, Characters__tolower(Str__get(pos)));
	while (Str__get_last_char(K) == '/') Str__delete_last_character(K);
	vanilla_dword *dw;
	if (Dictionaries__find(gen->dword_dictionary, K)) {
		dw = Dictionaries__read_value(gen->dword_dictionary, K);
		if (pluralise) dw->pluralise = TRUE;
	} else {
		dw = CREATE(vanilla_dword);
		dw->text = Str__duplicate(K);
		dw->identifier = Str__new();
		WRITE_TO(dw->identifier, "i7_dword_%d", gen->dword_count++);
		dw->pluralise = pluralise;
		dw->meta = FALSE;
		dw->preplike = FALSE;
		dw->nounlike = FALSE;
		dw->verblike = FALSE;
		dw->verb_number = 0;
		dw->grammar_table_offset = 0;
		ADD_TO_LINKED_LIST(dw, vanilla_dword, gen->words);
		Dictionaries__create(gen->dword_dictionary, K);
		Dictionaries__write_value(gen->dword_dictionary, K, dw);
	}
	DISCARD_TEXT(K)
	return dw;
}

#line 79 "inter/final-module/Chapter 2/Vanilla IF.w"
vanilla_dword *VanillaIF__text_to_noun_dword(code_generation *gen, text_stream *S,
	int pluralise) {
	vanilla_dword *dw = VanillaIF__find_dword(gen, S, pluralise);
	dw->nounlike = TRUE;
	return dw;
}

#line 86 "inter/final-module/Chapter 2/Vanilla IF.w"
vanilla_dword *VanillaIF__text_to_prep_dword(code_generation *gen, text_stream *S,
	int pluralise) {
	vanilla_dword *dw = VanillaIF__find_dword(gen, S, pluralise);
	dw->preplike = TRUE;
	return dw;
}

#line 93 "inter/final-module/Chapter 2/Vanilla IF.w"
vanilla_dword *VanillaIF__text_to_verb_dword(code_generation *gen, text_stream *S,
	int verbnum) {
	vanilla_dword *dw = VanillaIF__find_dword(gen, S, FALSE);
	dw->verblike = TRUE;
	dw->verb_number = verbnum;
	return dw;
}

#line 109 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__compile_dictionary_table(code_generation *gen) {
	int dictlen = gen->dword_count;
	
{
#line 129 "inter/final-module/Chapter 2/Vanilla IF.w"
	Generators__begin_array(gen, TL_IS_7335, NULL, NULL, BYTE_ARRAY_FORMAT, -1, NULL);
	VanillaIF__byte_entry(gen, 0);
	VanillaIF__byte_entry(gen, ((dictlen & 0x00FF0000) >> 16));
	VanillaIF__byte_entry(gen, ((dictlen & 0x0000FF00) >> 8));
	VanillaIF__byte_entry(gen, (dictlen & 0x000000FF));
	Generators__end_array(gen, BYTE_ARRAY_FORMAT, -1, NULL);

}
#line 111 "inter/final-module/Chapter 2/Vanilla IF.w"
;
	if (dictlen > 0) {
		vanilla_dword **sorted = (vanilla_dword **)
			(Memory__calloc(dictlen, sizeof(vanilla_dword *), CODE_GENERATION_MREASON));
		vanilla_dword *dw; int i=0;
		LOOP_OVER_LINKED_LIST(dw, vanilla_dword, gen->words) sorted[i++] = dw;
		qsort(sorted, (size_t) LinkedLists__len(gen->words), sizeof(vanilla_dword *),
			VanillaIF__compare_dwords);
		for (int i=0; i<dictlen; i++) 
{
#line 137 "inter/final-module/Chapter 2/Vanilla IF.w"
	dw = sorted[i];
	Generators__begin_array(gen, sorted[i]->identifier, NULL, NULL, BYTE_ARRAY_FORMAT, -1, NULL);
	VanillaIF__byte_entry(gen, 0x60);
	VanillaIF__byte_entry(gen, 0);
	VanillaIF__byte_entry(gen, 0);
	VanillaIF__byte_entry(gen, 0);
	for (int i=0; i<gen->dictionary_resolution; i++) {
		int c = 0;
		if (i < Str__len(dw->text)) c = (int) Str__get_at(dw->text, i);
		VanillaIF__byte_entry(gen, (((unsigned int)c & 0xFF000000) >> 24));
		VanillaIF__byte_entry(gen, ((c & 0x00FF0000) >> 16));
		VanillaIF__byte_entry(gen, ((c & 0x0000FF00) >> 8));
		VanillaIF__byte_entry(gen, (c & 0x000000FF));
	}
	int f = 0;
	if (dw->verblike) f += 1;
	if (dw->meta) f += 2;
	if (dw->pluralise) f += 4;
	if (dw->preplike) f += 8;
	if (dw->nounlike) f += 128;
	VanillaIF__byte_entry(gen, f/256);
	VanillaIF__byte_entry(gen, f%256);
	VanillaIF__byte_entry(gen, (0xFFFF - dw->verb_number)/256);
	VanillaIF__byte_entry(gen, (0xFFFF - dw->verb_number)%256);
	VanillaIF__byte_entry(gen, 0);
	VanillaIF__byte_entry(gen, 0);
	VanillaIF__byte_entry(gen, 0);
	VanillaIF__byte_entry(gen, 0);
	Generators__end_array(gen, BYTE_ARRAY_FORMAT, -1, NULL);

}
#line 119 "inter/final-module/Chapter 2/Vanilla IF.w"
;
		Memory__I7_free(sorted, CODE_GENERATION_MREASON, dictlen);
	}
}

#line 168 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__byte_entry(code_generation *gen, int N) {
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%d", N);
	Generators__array_entry(gen, T, BYTE_ARRAY_FORMAT);
	DISCARD_TEXT(T);
}

#line 184 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__compile_actions_table(code_generation *gen) {
	Generators__begin_array(gen, TL_IS_7336, NULL, NULL,
		TABLE_ARRAY_FORMAT, -1, NULL);
	text_stream *an;
	LOOP_OVER_LINKED_LIST(an, text_stream, gen->actions) {
		TEMPORARY_TEXT(O)
		WRITE_TO(O, "%SSub", an);
		TEMPORARY_TEXT(M)
		Generators__mangle(gen, M, O);
		Generators__array_entry(gen, M, TABLE_ARRAY_FORMAT);
		DISCARD_TEXT(O)
		DISCARD_TEXT(M)
	}
	Generators__end_array(gen, TABLE_ARRAY_FORMAT, -1, NULL);
}

#line 209 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__verb_grammar(code_generator *gtr, code_generation *gen,
	inter_symbol *array_s, inter_tree_node *P) {
	inter_tree *I = gen->from;

	int line_count = 0;
	inter_symbol *line_actions[MAX_LINES_IN_VANILLA_GRAMMAR];
	int line_reverse[MAX_LINES_IN_VANILLA_GRAMMAR];
	
{
#line 230 "inter/final-module/Chapter 2/Vanilla IF.w"
	int lines = 0, extent = ConstantInstruction__list_len(P);
	for (int i=0; i<extent; i++) {
		inter_symbol *S = VanillaIF__get_symbol(gen, P, ConstantInstruction__list_entry(P, i));
		if (S) {
			if (Str__eq(InterSymbol__identifier(S), TL_IS_7337)) {
				if (lines >= MAX_LINES_IN_VANILLA_GRAMMAR)
					internal_error("too many lines in grammar");
				line_reverse[lines] = FALSE;
				line_actions[lines] = NULL;
				lines++;
			}
			if (Str__eq(InterSymbol__identifier(S), TL_IS_7338)) {
				line_actions[lines-1] =
					VanillaIF__get_symbol(gen, P, ConstantInstruction__list_entry(P, i+1));
			}
			if (Str__eq(InterSymbol__identifier(S), TL_IS_7339))
				line_reverse[lines-1] = TRUE;
		}
	}
	line_count = lines;

}
#line 216 "inter/final-module/Chapter 2/Vanilla IF.w"
;

	
{
#line 252 "inter/final-module/Chapter 2/Vanilla IF.w"
	int verbnum = gen->verb_count++;
	int address = LinkedLists__len(gen->verb_grammar);
	VanillaIF__grammar_byte(gen, line_count); 

	int reading_command_verbs = TRUE, synonyms = 0, line_started = FALSE,
		filter = NOT_APPLICABLE;
	int lines = 0, extent = ConstantInstruction__list_len(P);
	for (int i=0; i<extent; i++) {
		inter_pair val = ConstantInstruction__list_entry(P, i);
		if (reading_command_verbs) 
{
#line 267 "inter/final-module/Chapter 2/Vanilla IF.w"
	if (InterValuePairs__is_dword(val)) {
		text_stream *glob_text = InterValuePairs__to_dictionary_word(I, val);
		vanilla_dword *dw = VanillaIF__text_to_verb_dword(gen, glob_text, verbnum);
		if (VanillaIF__is_verb_meta(P)) dw->meta = TRUE;
		synonyms++;
		if (synonyms == 1) ADD_TO_LINKED_LIST(dw, vanilla_dword, gen->verbs);
		dw->grammar_table_offset = address;
	} else {
		inter_symbol *S = VanillaIF__get_symbol(gen, P, val);
		if ((S) && (Str__eq(InterSymbol__identifier(S), TL_IS_7340))) {
			reading_command_verbs = FALSE; i--;
		}
	}

}
#line 261 "inter/final-module/Chapter 2/Vanilla IF.w"

		else 
{
#line 282 "inter/final-module/Chapter 2/Vanilla IF.w"
	int token_metadata = 0;
	
{
#line 297 "inter/final-module/Chapter 2/Vanilla IF.w"
	if (i > 0) {
		inter_symbol *S_before = VanillaIF__get_symbol(gen, P, ConstantInstruction__list_entry(P, i-1));
		if ((S_before) && (Str__eq(InterSymbol__identifier(S_before), TL_IS_7341)))
			token_metadata += 0x10;
	}
	if (i+1 < extent) {
		inter_symbol *S_after = VanillaIF__get_symbol(gen, P, ConstantInstruction__list_entry(P, i+1));
		if ((S_after) && (Str__eq(InterSymbol__identifier(S_after), TL_IS_7342)))
			token_metadata += 0x20;
	}

}
#line 283 "inter/final-module/Chapter 2/Vanilla IF.w"
;

	inter_symbol *S = VanillaIF__get_symbol(gen, P, val);
	if (S) {
		
{
#line 309 "inter/final-module/Chapter 2/Vanilla IF.w"
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7343)) continue;
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7344)) continue;
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7345)) {
		
{
#line 432 "inter/final-module/Chapter 2/Vanilla IF.w"
	if (line_started) {
		TEMPORARY_TEXT(T)
		Generators__mangle(gen, T, TL_IS_7359);
		VanillaIF__grammar_byte_textual(gen, T);
		DISCARD_TEXT(T)
	}

}
#line 312 "inter/final-module/Chapter 2/Vanilla IF.w"
;
		
{
#line 330 "inter/final-module/Chapter 2/Vanilla IF.w"
	TEMPORARY_TEXT(NT)
	Generators__mangle(gen, NT, InterSymbol__identifier(line_actions[lines]));
	TEMPORARY_TEXT(A)
	TEMPORARY_TEXT(B)
	Generators__word_to_byte(gen, A, NT, 2);
	Generators__word_to_byte(gen, B, NT, 3);
	VanillaIF__grammar_byte_textual(gen, A); 
	VanillaIF__grammar_byte_textual(gen, B); 
	DISCARD_TEXT(A)
	DISCARD_TEXT(B)
	DISCARD_TEXT(NT)
	if (line_reverse[lines])
		VanillaIF__grammar_byte(gen, 1);
	else
		VanillaIF__grammar_byte(gen, 0);

}
#line 313 "inter/final-module/Chapter 2/Vanilla IF.w"
;
		lines++;
		line_started = TRUE;
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7346)) {
		i++; 
		continue;
	}
	
{
#line 350 "inter/final-module/Chapter 2/Vanilla IF.w"
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7347)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 0);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7348)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 1);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7349)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 2);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7350)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 3);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7351)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 4);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7352)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 5);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7353)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 6);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7354)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 7);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7355)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 8);
		continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7356)) {
		VanillaIF__grammar_byte(gen, 1 + token_metadata);
		VanillaIF__grammar_word(gen, 9);
		continue;
	}

}
#line 322 "inter/final-module/Chapter 2/Vanilla IF.w"
;
	
{
#line 404 "inter/final-module/Chapter 2/Vanilla IF.w"
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7357)) {
		filter = TRUE; continue;
	}
	if (Str__eq(InterSymbol__identifier(S), TL_IS_7358)) {
		filter = FALSE; continue;
	}
	int bc = 0x86;
	if (filter == FALSE) bc = 0x85;
	if (filter == TRUE)  bc = 0x83;
	VanillaIF__grammar_byte(gen, bc + token_metadata);
	TEMPORARY_TEXT(MG)
	Generators__mangle(gen, MG, InterSymbol__trans(S));
	VanillaIF__grammar_word_textual(gen, MG);
	DISCARD_TEXT(MG)
	filter = NOT_APPLICABLE;

}
#line 323 "inter/final-module/Chapter 2/Vanilla IF.w"
;

}
#line 287 "inter/final-module/Chapter 2/Vanilla IF.w"
;
	} else if (InterValuePairs__is_dword(val)) {
		
{
#line 421 "inter/final-module/Chapter 2/Vanilla IF.w"
	text_stream *glob_text = InterValuePairs__to_dictionary_word(I, val);
	vanilla_dword *dw =
		VanillaIF__text_to_prep_dword(gen, glob_text,
			(InterValuePairs__is_plural_dword(val))?TRUE:FALSE);
	VanillaIF__grammar_byte(gen, 0x42 + token_metadata);
	TEMPORARY_TEXT(MG)
	Generators__mangle(gen, MG, dw->identifier);
	VanillaIF__grammar_word_textual(gen, MG);
	DISCARD_TEXT(MG)

}
#line 289 "inter/final-module/Chapter 2/Vanilla IF.w"
;
	}

}
#line 262 "inter/final-module/Chapter 2/Vanilla IF.w"
;
	}
	
{
#line 432 "inter/final-module/Chapter 2/Vanilla IF.w"
	if (line_started) {
		TEMPORARY_TEXT(T)
		Generators__mangle(gen, T, TL_IS_7359);
		VanillaIF__grammar_byte_textual(gen, T);
		DISCARD_TEXT(T)
	}

}
#line 264 "inter/final-module/Chapter 2/Vanilla IF.w"
;

}
#line 218 "inter/final-module/Chapter 2/Vanilla IF.w"
;
}

#line 440 "inter/final-module/Chapter 2/Vanilla IF.w"
inter_symbol *VanillaIF__get_symbol(code_generation *gen, inter_tree_node *P,
	inter_pair val) {
	if (InterValuePairs__is_symbolic(val)) {
		inter_symbol *S = InterValuePairs__to_symbol_at(val, P);
		if (S == NULL) internal_error("bad symbol in grammar token data");
		return S;
	}
	return NULL;
}

#line 453 "inter/final-module/Chapter 2/Vanilla IF.w"
int VanillaIF__is_verb_meta(inter_tree_node *P) {
	inter_pair val = ConstantInstruction__list_entry(P, 0);
	if (InterValuePairs__is_symbolic(val)) {
		inter_symbol *A = InterValuePairs__to_symbol_at(val, P);
		if ((A) && (Str__eq(InterSymbol__identifier(A), TL_IS_7360)))
			return TRUE;
	}
	return FALSE;
}

#line 473 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__grammar_byte(code_generation *gen, int N) {
	TEMPORARY_TEXT(NT)
	WRITE_TO(NT, "%d", N);
	VanillaIF__grammar_byte_textual(gen, NT);
	DISCARD_TEXT(NT)
}

#line 480 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__grammar_word(code_generation *gen, int N) {
	TEMPORARY_TEXT(NT)
	WRITE_TO(NT, "%d", N);
	VanillaIF__grammar_word_textual(gen, NT);
	DISCARD_TEXT(NT)
}

#line 487 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__grammar_word_textual(code_generation *gen, text_stream *NT) {
	for (int b=0; b<4; b++) {
		TEMPORARY_TEXT(BT)
		Generators__word_to_byte(gen, BT, NT, b);
		VanillaIF__grammar_byte_textual(gen, BT);
		DISCARD_TEXT(BT)
	}
}

#line 496 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__grammar_byte_textual(code_generation *gen, text_stream *NT) {
	NT = Str__duplicate(NT);
	ADD_TO_LINKED_LIST(NT, text_stream, gen->verb_grammar);
}

#line 508 "inter/final-module/Chapter 2/Vanilla IF.w"
void VanillaIF__compile_verb_table(code_generation *gen) {
	Generators__begin_array(gen, TL_IS_7361, NULL, NULL, TABLE_ARRAY_FORMAT, -1, NULL);
	vanilla_dword *dw;
	LOOP_OVER_LINKED_LIST(dw, vanilla_dword, gen->verbs) {
		TEMPORARY_TEXT(N)
		WRITE_TO(N, "(");
		Generators__mangle(gen, N, TL_IS_7362);
		WRITE_TO(N, "+%d)", dw->grammar_table_offset);
		Generators__array_entry(gen, N, TABLE_ARRAY_FORMAT);
		DISCARD_TEXT(N)
	}
	Generators__end_array(gen, TABLE_ARRAY_FORMAT, -1, NULL);

	Generators__begin_array(gen, TL_IS_7363, NULL, NULL, BYTE_ARRAY_FORMAT, -1, NULL);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, gen->verb_grammar)
		Generators__array_entry(gen, entry, BYTE_ARRAY_FORMAT);
	Generators__end_array(gen, BYTE_ARRAY_FORMAT, -1, NULL);
}

#line 10 "inter/final-module/Chapter 3/Final Textual Inter.w"
void TextualTarget__create_generator(void) {
	code_generator *textual_inter_cgt = Generators__new(TL_IS_7364);
	METHOD_ADD(textual_inter_cgt, BEGIN_GENERATION_MTID, TextualTarget__text);
}

#line 15 "inter/final-module/Chapter 3/Final Textual Inter.w"
int TextualTarget__text(code_generator *gtr, code_generation *gen) {
	if (gen->to_stream) TextualInter__write(gen->to_stream, gen->from, NULL);
	return TRUE;
}

#line 10 "inter/final-module/Chapter 3/Final Binary Inter.w"
void BinaryTarget__create_generator(void) {
	code_generator *binary_inter_cgt = Generators__new(TL_IS_7365);
	METHOD_ADD(binary_inter_cgt, BEGIN_GENERATION_MTID, BinaryTarget__text);
}

#line 15 "inter/final-module/Chapter 3/Final Binary Inter.w"
int BinaryTarget__text(code_generator *gtr, code_generation *gen) {
	if (gen->to_file) BinaryInter__write(gen->to_file, gen->from);
	return TRUE;
}

#line 10 "inter/final-module/Chapter 3/Final Inventory.w"
void InvTarget__create_generator(void) {
	code_generator *inv_cgt = Generators__new(TL_IS_7366);
	METHOD_ADD(inv_cgt, BEGIN_GENERATION_MTID, InvTarget__inv);
}

#line 15 "inter/final-module/Chapter 3/Final Inventory.w"
int InvTarget__inv(code_generator *gtr, code_generation *gen) {
	if (gen->to_stream)
		InterTree__traverse(gen->from, InvTarget__visitor,
			gen->to_stream, gen->just_this_package, PACKAGE_IST);
	return TRUE;
}

#line 22 "inter/final-module/Chapter 3/Final Inventory.w"
void InvTarget__inv_to(OUTPUT_STREAM, inter_tree *I) {
	InterTree__traverse(I, InvTarget__visitor, OUT, NULL, PACKAGE_IST);
}

#line 26 "inter/final-module/Chapter 3/Final Inventory.w"
void InvTarget__visitor(inter_tree *I, inter_tree_node *P, void *state) {
	text_stream *OUT = (text_stream *) state;
	inter_package *from = PackageInstruction__at_this_head(P);
	inter_symbol *ptype = InterPackage__type(from);
	if (Str__eq(InterSymbol__identifier(ptype), TL_IS_7367)) {
		
{
#line 51 "inter/final-module/Chapter 3/Final Inventory.w"
	WRITE("Module '%S'\n", InterPackage__name(from));
	text_stream *title = Metadata__optional_textual(from, TL_IS_7369);
	if (title) WRITE("From extension '%S by %S' version %S\n", title,
		Metadata__required_textual(from, TL_IS_7370),
		Metadata__required_textual(from, TL_IS_7371));

}
#line 31 "inter/final-module/Chapter 3/Final Inventory.w"
;
	} else if (Str__eq(InterSymbol__identifier(ptype), TL_IS_7368)) {
		int contents = 0;
		LOOP_THROUGH_INTER_CHILDREN(C, P) contents++;
		if (contents > 0) {
			INDENT;
			
{
#line 58 "inter/final-module/Chapter 3/Final Inventory.w"
	WRITE("%S:\n", InterPackage__name(from));

}
#line 37 "inter/final-module/Chapter 3/Final Inventory.w"
;
			INDENT;
			InterPackage__unmark_all();
			LOOP_THROUGH_INTER_CHILDREN(C, P)
				if (Inode__is(C, PACKAGE_IST))
					
{
#line 61 "inter/final-module/Chapter 3/Final Inventory.w"
	inter_package *R = PackageInstruction__at_this_head(C);
	if (InterPackage__get_flag(R, MARK_PACKAGE_FLAG)) continue;
	inter_symbol *ptype = InterPackage__type(R);
	OUTDENT;
	WRITE("  %S ", InterSymbol__identifier(ptype));
	int N = 0;
	LOOP_THROUGH_INTER_CHILDREN(D, P) {
		if (Inode__is(D, PACKAGE_IST)) {
			inter_package *R2 = PackageInstruction__at_this_head(D);
			if (InterPackage__type(R2) == ptype) N++;
		}
	}
	WRITE("x %d: ", N);
	INDENT;
	int pos = Str__len(InterSymbol__identifier(ptype)) + 7;
	int first = TRUE;
	LOOP_THROUGH_INTER_CHILDREN(D, P) {
		if (Inode__is(D, PACKAGE_IST)) {
			inter_package *R2 = PackageInstruction__at_this_head(D);
			if (InterPackage__type(R2) == ptype) {
				text_stream *name = Metadata__optional_textual(R2, TL_IS_7372);
				if (name == NULL) name = InterPackage__name(R2);
				if ((pos > 0) && (first == FALSE)) WRITE(", ");
				pos += Str__len(name) + 2;
				if (pos > 80) { WRITE("\n"); pos = Str__len(name) + 2; }
				WRITE("%S", name);
				InterPackage__set_flag(R2, MARK_PACKAGE_FLAG);
				first = FALSE;
			}
		}
	}
	if (pos > 0) WRITE("\n");

}
#line 42 "inter/final-module/Chapter 3/Final Inventory.w"
;
			InterPackage__unmark_all();
			OUTDENT;
			OUTDENT;
		}
	}
}

#line 9 "inter/final-module/Chapter 4/Final Inform 6.w"
void I6Target__create_generator(void) {
	code_generator *inform6_generator = Generators__new(TL_IS_7373);

	METHOD_ADD(inform6_generator, BEGIN_GENERATION_MTID, I6Target__begin_generation);
	METHOD_ADD(inform6_generator, MANGLE_IDENTIFIER_MTID, I6Target__mangle);
	METHOD_ADD(inform6_generator, OFFER_PRAGMA_MTID, I6Target__offer_pragma)
	METHOD_ADD(inform6_generator, END_GENERATION_MTID, I6Target__end_generation);

	I6TargetCode__create_generator(inform6_generator);
	I6TargetObjects__create_generator(inform6_generator);
	I6TargetConstants__create_generator(inform6_generator);
	I6TargetVariables__create_generator(inform6_generator);
}

#line 41 "inter/final-module/Chapter 4/Final Inform 6.w"
int I6_target_segments[] = {
	ICL_directives_I7CGS,
	compiler_versioning_matter_I7CGS,
	attributes_I7CGS,
	properties_I7CGS,
	global_variables_I7CGS,
	global_variables_array_I7CGS,
	constants_I7CGS,
	fake_actions_I7CGS,
	arrays_I7CGS,
	classes_I7CGS,
	objects_I7CGS,
	property_stubs_I7CGS,
	functions_I7CGS,
	command_grammar_I7CGS,
	-1
};

#line 74 "inter/final-module/Chapter 4/Final Inform 6.w"
I6_generation_data *I6Target__new_data(void) {
	I6_generation_data *data = CREATE(I6_generation_data);
	data->discretionary_attribute_slots_used = 0;
	data->total_attribute_slots_used = 0;
	data->value_ranges_needed = FALSE;
	data->value_property_holders_needed = FALSE;
	data->DebugAttribute_seen = FALSE;
	data->subterfuge_count = 0;
	data->write_orig_source_directives = TRUE;
	return data;
}

#line 90 "inter/final-module/Chapter 4/Final Inform 6.w"
int I6Target__begin_generation(code_generator *gtr, code_generation *gen) {
	int omit_ur = TRUE;
	CodeGen__create_segments(gen, I6Target__new_data(), I6_target_segments);
	
{
#line 100 "inter/final-module/Chapter 4/Final Inform 6.w"
	linked_list *opts = TargetVMs__option_list(gen->for_VM);
	text_stream *opt;
	LOOP_OVER_LINKED_LIST(opt, text_stream, opts) {
		if (Str__eq_insensitive(opt, TL_IS_7374)) omit_ur = TRUE;
		else if (Str__eq_insensitive(opt, TL_IS_7375)) omit_ur = FALSE;
		else if (Str__eq_insensitive(opt, TL_IS_7376))
			I6_GEN_DATA(write_orig_source_directives) = TRUE;
		else if (Str__eq_insensitive(opt, TL_IS_7377))
			I6_GEN_DATA(write_orig_source_directives) = FALSE;
		else {
			#ifdef PROBLEMS_MODULE
			Problems__fatal("Unknown compilation format option");
			#endif
			#ifndef PROBLEMS_MODULE
			Errors__fatal("Unknown compilation format option");
			exit(1);
			#endif
		}
	}

}
#line 93 "inter/final-module/Chapter 4/Final Inform 6.w"
;
	
{
#line 134 "inter/final-module/Chapter 4/Final Inform 6.w"
	segmentation_pos saved = CodeGen__select(gen, compiler_versioning_matter_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#ifndef VN_1642;\n");
	WRITE("#message fatalerror \"Inform 7 generates code requiring Inform 6.42 or later\";\n");
	WRITE("#endif;\n");
	WRITE("Constant Grammar__Version 2;\n");
	WRITE("Global debug_flag;\n");
	WRITE("Global or_tmp_var;\n");
	CodeGen__deselect(gen, saved);
	saved = CodeGen__select(gen, ICL_directives_I7CGS);
	OUT = CodeGen__current(gen);
	WRITE("!%% -Cus\n");
	WRITE("!%% $ZCODE_LESS_DICT_DATA=1\n");
	WRITE("!%% $LONG_DICT_FLAG_BUG=0\n");
	WRITE("!%% $DICT_IMPLICIT_SINGULAR=1\n");
	WRITE("!%% $DICT_TRUNCATE_FLAG=1\n");
	if (omit_ur) WRITE("!%% $OMIT_UNUSED_ROUTINES=1\n");
	if (TargetVMs__is_16_bit(gen->for_VM) == FALSE)
		WRITE("!%% $DICT_CHAR_SIZE=4\n");
	CodeGen__deselect(gen, saved);

}
#line 94 "inter/final-module/Chapter 4/Final Inform 6.w"
;
	
{
#line 167 "inter/final-module/Chapter 4/Final Inform 6.w"
	segmentation_pos saved = CodeGen__select(gen, functions_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#Ifdef TARGET_ZCODE;\n");
	if (I6_GEN_DATA(write_orig_source_directives))
		WRITE("#OrigSource \"%s\" %d;\n", __FILE__, __LINE__);
	WRITE("Global max_z_object;\n");
	WRITE("#Ifdef Z__Region;\n");
	WRITE("[ OC__Cl obj cla j a n objflag;\n"); INDENT;
	WRITE("@jl obj 1 ?NotObj;\n");
	WRITE("@jg obj max_z_object ?NotObj;\n");
	WRITE("@inc objflag;\n");
	WRITE("#Ifdef K1_room;\n");
	WRITE("@je cla K1_room ?~NotRoom;\n");
	WRITE("@test_attr obj mark_as_room ?rtrue;\n");
	WRITE("@rfalse;\n");
	WRITE(".NotRoom;\n");
	WRITE("#Endif;\n");
	WRITE("#Ifdef K2_thing;\n");
	WRITE("@je cla K2_thing ?~NotObj;\n");
	WRITE("@test_attr obj mark_as_thing ?rtrue;\n");
	WRITE("@rfalse;\n");
	WRITE("#Endif;\n");
	WRITE(".NotObj;\n");
	WRITE("\n");
	WRITE("@je cla Object Class ?ObjOrClass;\n");
	WRITE("@je cla Routine String ?RoutOrStr;\n");
	WRITE("\n");
	WRITE("@jin cla 1 ?~Mistake;\n");
	WRITE("\n");
	WRITE("@jz objflag ?rfalse;\n");
	WRITE("@get_prop_addr obj 2 -> a;\n");
	WRITE("@jz a ?rfalse;\n");
	WRITE("@get_prop_len a -> n;\n");
	WRITE("\n");
	WRITE("@div n 2 -> n;\n");
	WRITE(".Loop;\n");
	WRITE("@loadw a j -> sp;\n");
	WRITE("@je sp cla ?rtrue;\n");
	WRITE("@inc j;\n");
	WRITE("@jl j n ?Loop;\n");
	WRITE("@rfalse;\n");
	WRITE("\n");
	WRITE(".ObjOrClass;\n");
	WRITE("@jz objflag ?rfalse;\n");
	WRITE("@je cla Object ?JustObj;\n");
	WRITE("\n");
	WRITE("! So now cla is Class\n");
	WRITE("@jg obj String ?~rtrue;\n");
	WRITE("@jin obj Class ?rtrue;\n");
	WRITE("@rfalse;\n");
	WRITE("\n");
	WRITE(".JustObj;\n");
	WRITE("! So now cla is Object\n");
	WRITE("@jg obj String ?~rfalse;\n");
	WRITE("@jin obj Class ?rfalse;\n");
	WRITE("@rtrue;\n");
	WRITE("\n");
	WRITE(".RoutOrStr;\n");
	WRITE("@jz objflag ?~rfalse;\n");
	WRITE("@call_2s Z__Region obj -> sp;\n");
	WRITE("@inc sp;\n");
	WRITE("@je sp cla ?rtrue;\n");
	WRITE("@rfalse;\n");
	WRITE("\n");
	WRITE(".Mistake;\n");
	WRITE("RT__Err(\"apply 'ofclass' for\", cla, -1);\n");
	WRITE("rfalse;\n");
	OUTDENT; WRITE("];\n");
	WRITE("#Endif;\n");
	if (I6_GEN_DATA(write_orig_source_directives))
		WRITE("#OrigSource;\n");
	WRITE("#Endif;\n");
	CodeGen__deselect(gen, saved);

}
#line 95 "inter/final-module/Chapter 4/Final Inform 6.w"
;
	return FALSE;
}

#line 250 "inter/final-module/Chapter 4/Final Inform 6.w"
void I6Target__offer_pragma(code_generator *gtr, code_generation *gen,
	inter_tree_node *P, text_stream *tag, text_stream *content) {
	if (Str__eq(tag, TL_IS_7378)) {
		segmentation_pos saved = CodeGen__select(gen, ICL_directives_I7CGS);
		text_stream *OUT = CodeGen__current(gen);
		WRITE("!%% %S\n", content);
		CodeGen__deselect(gen, saved);
	}
}

#line 263 "inter/final-module/Chapter 4/Final Inform 6.w"
void I6Target__mangle(code_generator *gtr, OUTPUT_STREAM, text_stream *identifier) {
	WRITE("%S", identifier);
}

#line 270 "inter/final-module/Chapter 4/Final Inform 6.w"
int I6Target__end_generation(code_generator *gtr, code_generation *gen) {
	if (gen->defines_random) {
		segmentation_pos saved = CodeGen__select(gen, compiler_versioning_matter_I7CGS);
		text_stream *OUT = CodeGen__current(gen);
		WRITE("Replace random;\n");
		CodeGen__deselect(gen, saved);
	}
	I6TargetObjects__end_generation(gtr, gen);
	I6TargetCode__end_generation(gtr, gen);
	return FALSE;
}

#line 6 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__create_generator(code_generator *gtr) {
	METHOD_ADD(gtr, DECLARE_CONSTANT_MTID, I6TargetConstants__declare_constant);
	METHOD_ADD(gtr, BEGIN_ARRAY_MTID, I6TargetConstants__begin_array);
	METHOD_ADD(gtr, ARRAY_ENTRY_MTID, I6TargetConstants__array_entry);
	METHOD_ADD(gtr, END_ARRAY_MTID, I6TargetConstants__end_array);
	METHOD_ADD(gtr, NEW_ACTION_MTID, I6TargetConstants__new_action);
	METHOD_ADD(gtr, COMPILE_DICTIONARY_WORD_MTID, I6TargetConstants__compile_dictionary_word);
	METHOD_ADD(gtr, COMPILE_LITERAL_NUMBER_MTID, I6TargetConstants__compile_literal_number);
	METHOD_ADD(gtr, COMPILE_LITERAL_REAL_MTID, I6TargetConstants__compile_literal_real);
	METHOD_ADD(gtr, COMPILE_LITERAL_TEXT_MTID, I6TargetConstants__compile_literal_text);
	METHOD_ADD(gtr, COMPILE_LITERAL_SYMBOL_MTID, I6TargetConstants__compile_literal_symbol);
}

#line 25 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__declare_constant(code_generator *gtr, code_generation *gen,
	inter_symbol *const_s, int form, text_stream *val) {
	text_stream *const_name = InterSymbol__trans(const_s);
    
{
#line 58 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	if (ConstantInstruction__is_inline(const_s))
		return;

}
#line 28 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;
	
{
#line 71 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	if ((Str__eq(const_name, TL_IS_7381)) ||
		(Str__eq(const_name, TL_IS_7382)) ||
		(Str__eq(const_name, TL_IS_7383)) ||
		(Str__eq(const_name, TL_IS_7384)) ||
		(Str__eq(const_name, TL_IS_7385)) ||
		(Str__eq(const_name, TL_IS_7386)))
		return;

}
#line 29 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;

	int depth = 1;
	if (const_s) depth = ConstantInstruction__constant_depth(const_s);
	segmentation_pos saved = CodeGen__select_layered(gen, constants_I7CGS, depth);
	text_stream *OUT = CodeGen__current(gen);

	if (Str__eq(const_name, TL_IS_7379)) 
{
#line 101 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	WRITE("Release ");
	VanillaConstants__definition_value(gen, form, const_s, val);
	WRITE(";\n");
	return;

}
#line 36 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;
	if (Str__eq(const_name, TL_IS_7380)) 
{
#line 110 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	WRITE("Serial ");
	VanillaConstants__definition_value(gen, form, const_s, val);
	WRITE(";\n");
	return;

}
#line 37 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;

	int ifndef_me = FALSE;
	
{
#line 87 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	if ((Str__eq(const_name, TL_IS_7387)) ||
		(Str__eq(const_name, TL_IS_7388)) ||
		(Str__eq(const_name, TL_IS_7389)) ||
		(Str__eq(const_name, TL_IS_7390)) ||
		(Str__eq(const_name, TL_IS_7391)) ||
		(Str__eq(const_name, TL_IS_7392)) ||
		(Str__eq(const_name, TL_IS_7393))) {
		ifndef_me = TRUE;
	}

}
#line 40 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;
	if (ifndef_me) WRITE("#ifndef %S;\n", const_name);
		WRITE("Constant %S = ", const_name);
		VanillaConstants__definition_value(gen, form, const_s, val);
		WRITE(";\n");
	if (ifndef_me) WRITE("#endif;\n");
	CodeGen__deselect(gen, saved);
}

#line 122 "inter/final-module/Chapter 4/Inform 6 Constants.w"
int I6TargetConstants__begin_array(code_generator *gtr, code_generation *gen,
	text_stream *array_name, inter_symbol *array_s, inter_tree_node *P, int format,
	int zero_count, segmentation_pos *saved) {
	if (ConstantInstruction__list_format(P) == CONST_LIST_FORMAT_GRAMMAR) {
		
{
#line 141 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	if (saved) *saved = CodeGen__select(gen, command_grammar_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("Verb");
	int marker = NOT_APPLICABLE;
	for (int i=0; i<ConstantInstruction__list_len(P); i++) {
		WRITE(" ");
		inter_pair val = ConstantInstruction__list_entry(P, i);
		if (InterValuePairs__is_symbolic(val)) {
			inter_symbol *A = InterValuePairs__to_symbol_at(val, P);
			if (A == NULL) internal_error("bad aliased symbol");
			text_stream *S = InterSymbol__trans(A);
			     if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_meta_RPSYM))        WRITE("meta");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_divider_RPSYM))     WRITE("\n\t*");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_reverse_RPSYM))     WRITE("reverse");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_slash_RPSYM))       WRITE("/");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_result_RPSYM))      WRITE("->");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_special_RPSYM))     WRITE("special");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_number_RPSYM))      WRITE("number");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_noun_RPSYM))        WRITE("noun");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_multi_RPSYM))       WRITE("multi");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_multiinside_RPSYM)) WRITE("multiinside");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_multiheld_RPSYM))   WRITE("multiheld");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_held_RPSYM))        WRITE("held");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_creature_RPSYM))    WRITE("creature");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_topic_RPSYM))       WRITE("topic");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_multiexcept_RPSYM)) WRITE("multiexcept");
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_noun_filter_RPSYM)) marker = TRUE;
			else if (A == RunningPipelines__get_symbol(gen->from_step, verb_directive_scope_filter_RPSYM)) marker = FALSE;
			else if (Str__begins_with_wide_string(S, U"##")) 
{
#line 198 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	LOOP_THROUGH_TEXT(pos, S)
		if (pos.index >= 2)
			PUT(Str__get(pos));

}
#line 169 "inter/final-module/Chapter 4/Inform 6 Constants.w"

			else {
				if (marker == FALSE) WRITE("scope=");
				if (marker == TRUE)  WRITE("noun=");
				I6TargetConstants__compile_literal_symbol(gtr, gen, A);
				marker = NOT_APPLICABLE;
			}
		} else {
			CodeGen__pair(gen, P, val);
		}
	}
	WRITE(";\n");

}
#line 126 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;
		return FALSE;
	} else {
		
{
#line 227 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	if (saved) *saved = CodeGen__select(gen, arrays_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("Array %S ", array_name);
	switch (format) {
		case WORD_ARRAY_FORMAT: WRITE("-->"); break;
		case BYTE_ARRAY_FORMAT: WRITE("->"); break;
		case TABLE_ARRAY_FORMAT: WRITE("table"); break;
		case BUFFER_ARRAY_FORMAT: WRITE("buffer"); break;
	}
	if (zero_count >= 0) {
		WRITE(" %d", zero_count);
	} else {
	    WRITE(" [");
	}

}
#line 129 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;
		return TRUE;
	}
}

#line 266 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__array_entry(code_generator *gtr, code_generation *gen,
	text_stream *entry, int format) {
	text_stream *OUT = CodeGen__current(gen);
	WRITE(" %S;", entry);
}

#line 272 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__end_array(code_generator *gtr, code_generation *gen, int format,
	int zero_count, segmentation_pos *saved) {
	text_stream *OUT = CodeGen__current(gen);
	if (zero_count < 0) WRITE(" ];\n");
	else WRITE("; ! blank with extent %d\n", zero_count);
	if (saved) CodeGen__deselect(gen, *saved);
}

#line 289 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__new_action(code_generator *gtr, code_generation *gen,
	text_stream *name, int true_action, int N) {
	if (true_action == FALSE) {
		segmentation_pos saved = CodeGen__select(gen, fake_actions_I7CGS);
		text_stream *OUT = CodeGen__current(gen);
		WRITE("Fake_Action %S;\n", name);
		CodeGen__deselect(gen, saved);
	}
}

#line 306 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__compile_literal_number(code_generator *gtr,
	code_generation *gen, inter_ti val, int hex_mode) {
	text_stream *OUT = CodeGen__current(gen);
	if (hex_mode) WRITE("$%x", val);
	else WRITE("%d", val);
}

#line 313 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__compile_literal_real(code_generator *gtr,
	code_generation *gen, text_stream *textual) {
	text_stream *OUT = CodeGen__current(gen);
	if ((Str__get_first_char(textual) != '-') && (Str__get_first_char(textual) != '+'))
		WRITE("$+%S", textual);
	else
		WRITE("$%S", textual);
}

#line 330 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__compile_dictionary_word(code_generator *gtr, code_generation *gen,
	text_stream *S, int pluralise) {
	text_stream *OUT = CodeGen__current(gen);
	int n = 0;
	WRITE("'");
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if (c >= 0x100) WRITE("@{%04x}", c);
		else {
			switch(c) {
				case '/': if (Str__len(S) == 1) WRITE("@{2F}"); else WRITE("/"); break;
				case '\'': WRITE("^"); break;
				case '^': WRITE("@{5E}"); break;
				case '~': WRITE("@{7E}"); break;
				case '@': WRITE("@{40}"); break;
				default: PUT(c);
			}
		}
		if ((TargetVMs__is_16_bit(gen->for_VM)) && (n++ > 32)) break;
	}
	if (pluralise) WRITE("//p");
	else if (Str__len(S) == 1) WRITE("//");
	WRITE("'");
}

#line 368 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__compile_literal_text(code_generator *gtr, code_generation *gen,
	text_stream *S, int escape_mode) {
	text_stream *OUT = CodeGen__current(gen);
	WRITE("\"");
	if (escape_mode == FALSE) {
		WRITE("%S", S);
	} else if (gen->literal_text_mode == BOX_LTM) {
		
{
#line 389 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if (c >= 0x100) WRITE("@{%04x}", c);
		else {
			switch(c) {
				case '@': WRITE("@{40}"); break;
				case '"': WRITE("~"); break;
				case '^': WRITE("@{5E}"); break;
				case '~': WRITE("@{7E}"); break;
				case '\\': WRITE("@{5C}"); break;
				case '\t': WRITE(" "); break;
				case '\n': WRITE("\"\n\""); break;
				case NEWLINE_IN_STRING: WRITE("\"\n\""); break;
				default: PUT(c);
			}
		}
	}

}
#line 375 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;
	} else if (gen->literal_text_mode == PRINTING_LTM) {
		
{
#line 436 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	int esc_char = FALSE;
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if (c >= 0x100) WRITE("@{%04x}", c);
		else {
			switch(c) {
				case '@': WRITE("@@64"); esc_char = TRUE; continue;
				case '"': WRITE("~"); break;
				case '^': WRITE("@@94"); esc_char = TRUE; continue;
				case '~': WRITE("@@126"); esc_char = TRUE; continue;
				case '\\': WRITE("@{5C}"); break;
				case '\t': WRITE(" "); break;
				case '\n': WRITE("^"); break;
				case NEWLINE_IN_STRING: WRITE("^"); break;
				default: {
					if (esc_char) WRITE("@{%02x}", c);
					else PUT(c);
				}
			}
		}
		esc_char = FALSE;
	}

}
#line 377 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;
	} else {
		
{
#line 408 "inter/final-module/Chapter 4/Inform 6 Constants.w"
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if (c >= 0x100) WRITE("@{%04x}", c);
		else {
			switch(c) {
				case '@': WRITE("@{40}"); break;
				case '"': WRITE("~"); break;
				case '^': WRITE("@{5E}"); break;
				case '~': WRITE("@{7E}"); break;
				case '\\': WRITE("@{5C}"); break;
				case '\t': WRITE(" "); break;
				case '\n': WRITE("^"); break;
				case NEWLINE_IN_STRING: WRITE("^"); break;
				default: PUT(c);
			}
		}
	}

}
#line 379 "inter/final-module/Chapter 4/Inform 6 Constants.w"
;
	}
	WRITE("\"");
}

#line 462 "inter/final-module/Chapter 4/Inform 6 Constants.w"
void I6TargetConstants__compile_literal_symbol(code_generator *gtr, code_generation *gen,
	inter_symbol *A) {
	text_stream *OUT = CodeGen__current(gen);
	WRITE("%S", InterSymbol__trans(A));
}

#line 6 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
void I6TargetVariables__create_generator(code_generator *gtr) {
	METHOD_ADD(gtr, DECLARE_VARIABLES_MTID, I6TargetVariables__declare_variables);
	METHOD_ADD(gtr, EVALUATE_VARIABLE_MTID, I6TargetVariables__evaluate_variable);
}

#line 19 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
void I6TargetVariables__declare_variables(code_generator *gtr, code_generation *gen,
	linked_list *L) {
	int k = 1;
	inter_symbol *var_name;
	LOOP_OVER_LINKED_LIST(var_name, inter_symbol, L) {
		inter_tree_node *P = var_name->definition;
		inter_pair val = VariableInstruction__value(P);
		if (SymbolAnnotation__get_b(var_name, ASSIMILATED_IANN) == FALSE) {
			if (k == 1) 
{
#line 37 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
	segmentation_pos saved = CodeGen__select(gen, global_variables_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("Array Global_Vars --> 0\n");
	CodeGen__deselect(gen, saved);

}
#line 27 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
;
			
{
#line 43 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
	SymbolAnnotation__set_i(var_name, I6_GLOBAL_OFFSET_IANN, (inter_ti) k);
	segmentation_pos saved = CodeGen__select(gen, global_variables_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("  (");
	CodeGen__pair(gen, P, val);
	WRITE(") ! -->%d = %S (%S)\n", k,
		InterSymbol__trans(var_name), InterSymbol__identifier(var_name));
	CodeGen__deselect(gen, saved);
	k++;

}
#line 28 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
;
		} else {
			
{
#line 60 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
	segmentation_pos saved = CodeGen__select(gen, global_variables_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("Global %S = ", InterSymbol__trans(var_name));
	CodeGen__pair(gen, P, val);
	WRITE(";\n");
	CodeGen__deselect(gen, saved);

}
#line 30 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
;
		}
	}
	if (k > 1) 
{
#line 54 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
	segmentation_pos saved = CodeGen__select(gen, global_variables_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE(";\n");
	CodeGen__deselect(gen, saved);

}
#line 33 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
;
}

#line 71 "inter/final-module/Chapter 4/Inform 6 Global Variables.w"
void I6TargetVariables__evaluate_variable(code_generator *gtr, code_generation *gen,
	inter_symbol *var_name, int as_reference) {
	text_stream *OUT = CodeGen__current(gen);
	int k = SymbolAnnotation__get_i(var_name, I6_GLOBAL_OFFSET_IANN);
	if (k > 0) WRITE("(Global_Vars-->%d)", k);
	else WRITE("%S", InterSymbol__trans(var_name));
}

#line 6 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__create_generator(code_generator *gtr) {
	METHOD_ADD(gtr, DECLARE_PROPERTY_MTID, I6TargetObjects__declare_property);
	METHOD_ADD(gtr, DECLARE_KIND_MTID, I6TargetObjects__declare_kind);
	METHOD_ADD(gtr, END_KIND_MTID, I6TargetObjects__end_kind);
	METHOD_ADD(gtr, DECLARE_INSTANCE_MTID, I6TargetObjects__declare_instance);
	METHOD_ADD(gtr, END_INSTANCE_MTID, I6TargetObjects__end_instance);
	METHOD_ADD(gtr, ASSIGN_PROPERTY_MTID, I6TargetObjects__assign_property);
	METHOD_ADD(gtr, ASSIGN_PROPERTIES_MTID, I6TargetObjects__assign_properties);
	METHOD_ADD(gtr, PSEUDO_OBJECT_MTID, I6TargetObjects__pseudo_object);
}

#line 80 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__declare_property(code_generator *gtr, code_generation *gen,
	inter_symbol *prop_s, linked_list *all_forms) {
	text_stream *inner_name = VanillaObjects__inner_property_name(gen, prop_s);

	int originated_in_a_kit = FALSE;
	
{
#line 102 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	inter_symbol *p;
	LOOP_OVER_LINKED_LIST(p, inter_symbol, all_forms)
		if (SymbolAnnotation__get_b(p, ASSIMILATED_IANN))
			originated_in_a_kit = TRUE;

}
#line 85 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;

	int store_in_VM_attribute = FALSE;
	
{
#line 108 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	if (VanillaObjects__is_either_or_property(prop_s)) {
		store_in_VM_attribute = NOT_APPLICABLE;
		
{
#line 147 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	inter_symbol *p;
	LOOP_OVER_LINKED_LIST(p, inter_symbol, all_forms)
		if (VanillaObjects__is_property_of_values(gen, p))
			store_in_VM_attribute = FALSE;

}
#line 110 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
		
{
#line 156 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	if (originated_in_a_kit)
		store_in_VM_attribute = TRUE;

}
#line 111 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
		
{
#line 169 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	if (store_in_VM_attribute == NOT_APPLICABLE) {
		if (TargetVMs__is_16_bit(gen->for_VM)) {
			if (I6_GEN_DATA(discretionary_attribute_slots_used)++ < ATTRIBUTE_SLOTS_TO_GIVE_AWAY)
				store_in_VM_attribute = TRUE;
			else
				store_in_VM_attribute = FALSE;
		} else {
			store_in_VM_attribute = TRUE;
		}
	}

}
#line 112 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
	}
	if (store_in_VM_attribute == TRUE) {
		inter_symbol *p;
		LOOP_OVER_LINKED_LIST(p, inter_symbol, all_forms)
			InterSymbol__set_flag(p, ATTRIBUTE_MARK_ISYMF);
		I6_GEN_DATA(total_attribute_slots_used)++;
	} else if (store_in_VM_attribute == FALSE) {
		inter_symbol *p;
		LOOP_OVER_LINKED_LIST(p, inter_symbol, all_forms)
			InterSymbol__clear_flag(p, ATTRIBUTE_MARK_ISYMF);
		if (VanillaObjects__is_either_or_property(prop_s)) {
			LOOP_OVER_LINKED_LIST(p, inter_symbol, all_forms)
				InterSymbol__set_flag(p, ATTRIBUTE_PROPERTY_MARK_ISYMF);
		}
	} else {
		internal_error("No decision was taken");
	}

}
#line 88 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;

	if (store_in_VM_attribute)    
{
#line 184 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	segmentation_pos saved = CodeGen__select(gen, attributes_I7CGS);
	WRITE_TO(CodeGen__current(gen), "Attribute %S;\n", inner_name);
	CodeGen__deselect(gen, saved);

}
#line 90 "inter/final-module/Chapter 4/Inform 6 Objects.w"

	else if (originated_in_a_kit) 
{
#line 191 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	segmentation_pos saved = CodeGen__select(gen, properties_I7CGS);
	WRITE_TO(CodeGen__current(gen), "Property %S;\n", inner_name);
	CodeGen__deselect(gen, saved);

}
#line 91 "inter/final-module/Chapter 4/Inform 6 Objects.w"

	else                          
{
#line 223 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	segmentation_pos saved = CodeGen__select(gen, property_stubs_I7CGS);
	WRITE_TO(CodeGen__current(gen), "#ifndef %S; Constant %S = 0; #endif;\n",
		inner_name, inner_name);
	CodeGen__deselect(gen, saved);

}
#line 92 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;

	
{
#line 248 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	I6_GEN_DATA(subterfuge_count)++;
	segmentation_pos saved = CodeGen__select(gen, constants_I7CGS);
	WRITE_TO(CodeGen__current(gen), "Constant subterfuge_%d = %S;\n",
		I6_GEN_DATA(subterfuge_count), inner_name);
	CodeGen__deselect(gen, saved);

	TEMPORARY_TEXT(val)
	WRITE_TO(val, "%d", (store_in_VM_attribute)?2:1);
	Generators__array_entry(gen, val, WORD_ARRAY_FORMAT);
	Str__clear(val);
	WRITE_TO(val, "subterfuge_%d", I6_GEN_DATA(subterfuge_count));
	Generators__array_entry(gen, val, WORD_ARRAY_FORMAT);
	DISCARD_TEXT(val)

}
#line 94 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
}

#line 267 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__declare_kind(code_generator *gtr, code_generation *gen,
	inter_symbol *kind_s, segmentation_pos *saved) {
	if ((kind_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) ||
		(VanillaObjects__is_kind_of_object(gen, kind_s)))
		
{
#line 279 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	*saved = CodeGen__select(gen, classes_I7CGS);
	text_stream *class_name = InterSymbol__trans(kind_s);
	text_stream *super_class = NULL;
	inter_symbol *super_name = TypenameInstruction__super(kind_s);
	if (super_name) super_class = InterSymbol__trans(super_name);

	text_stream *OUT = CodeGen__current(gen);
	WRITE("Class %S\n", class_name);
	if (Str__len(super_class) > 0) WRITE("  class %S\n", super_class);

}
#line 271 "inter/final-module/Chapter 4/Inform 6 Objects.w"

	else if (VanillaObjects__value_kind_with_properties(gen, kind_s))
		
{
#line 296 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	TEMPORARY_TEXT(instance_name)
	WRITE_TO(instance_name, "VPH_%d", VanillaObjects__weak_id(kind_s));
	I6TargetObjects__VM_object_header(gen, TL_IS_7394, instance_name, NULL, -1, FALSE, saved);
	DISCARD_TEXT(instance_name)

}
#line 273 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
}

#line 302 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__end_kind(code_generator *gtr, code_generation *gen,
	inter_symbol *kind_s, segmentation_pos saved) {
	if ((kind_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) ||
		(VanillaObjects__is_kind_of_object(gen, kind_s))) {
		text_stream *OUT = CodeGen__current(gen);
		WRITE(";\n");
		CodeGen__deselect(gen, saved);
	} else if (VanillaObjects__value_kind_with_properties(gen, kind_s)) {
		I6TargetObjects__VM_object_footer(gen, saved);
	}
}

#line 317 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__declare_instance(code_generator *gtr,
	code_generation *gen, inter_symbol *inst_s, inter_symbol *kind_s, int enumeration,
	segmentation_pos *saved) {
	if ((kind_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) ||
		(VanillaObjects__is_kind_of_object(gen, kind_s)))
		
{
#line 330 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	int c = VanillaObjects__spatial_depth(inst_s);
	int is_dir = FALSE;
	inter_symbol *K_direction =
		RunningPipelines__get_symbol(gen->from_step, direction_kind_RPSYM);
	if (K_direction) is_dir = TypenameInstruction__is_a(kind_s, K_direction);
	I6TargetObjects__VM_object_header(gen, InterSymbol__trans(kind_s),
		InterSymbol__trans(inst_s), NULL, c, is_dir, saved);

}
#line 322 "inter/final-module/Chapter 4/Inform 6 Objects.w"

	else
		
{
#line 349 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	TEMPORARY_TEXT(val)
	WRITE_TO(val, "%d", enumeration);
	Generators__declare_constant(gen, inst_s, RAW_GDCFORM, val);
	DISCARD_TEXT(val)

}
#line 324 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
}

#line 355 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__end_instance(code_generator *gtr, code_generation *gen,
	inter_symbol *inst_s, inter_symbol *kind_s, segmentation_pos saved) {
	if ((kind_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) ||
		(VanillaObjects__is_kind_of_object(gen, kind_s)))
		I6TargetObjects__VM_object_footer(gen, saved);
}

#line 376 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__VM_object_header(code_generation *gen, text_stream *class_name,
	text_stream *instance_name, text_stream *printed_name, int acount, int is_dir,
	segmentation_pos *saved) {
	*saved = CodeGen__select(gen, objects_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("%S", class_name);
	for (int i=0; i<acount; i++) WRITE(" ->");
	WRITE(" %S", instance_name);
	if (is_dir) WRITE(" Compass");
}

#line 387 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__VM_property(code_generation *gen, inter_symbol *prop_s, text_stream *val) {
	text_stream *OUT = CodeGen__current(gen);
	text_stream *property_name = VanillaObjects__inner_property_name(gen, prop_s);
	if (InterSymbol__get_flag(prop_s, ATTRIBUTE_MARK_ISYMF)) {
		if (Str__eq(val, TL_IS_7395)) WRITE("    has ~%S\n", property_name);
		else WRITE("    has %S\n", property_name);
	} else {
		WRITE("    with %S %S\n", property_name, val);
	}
}

#line 398 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__VM_object_footer(code_generation *gen, segmentation_pos saved) {
	text_stream *OUT = CodeGen__current(gen);
	WRITE(";\n");
	CodeGen__deselect(gen, saved);
}

#line 411 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__pseudo_object(code_generator *gtr, code_generation *gen, text_stream *obj_name) {
	segmentation_pos saved;
	I6TargetObjects__VM_object_header(gen, TL_IS_7396, obj_name, NULL, 0, FALSE, &saved);
	text_stream *OUT = CodeGen__current(gen);
	WRITE(" \"(%S object)\"\n    has concealed\n", obj_name);
	I6TargetObjects__VM_object_footer(gen, saved);
}

#line 434 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__assign_property(code_generator *gtr, code_generation *gen,
	inter_symbol *prop_s, inter_pair pair, inter_tree_node *X) {
	TEMPORARY_TEXT(val)
	CodeGen__select_temporary(gen, val);
	int inline_this = FALSE;
	if (InterValuePairs__is_symbolic(pair)) {
		inter_symbol *S = InterValuePairs__to_symbol_at(pair, X);
		if (ConstantInstruction__is_inline(S)) {
			inter_tree_node *P = InterSymbol__definition(S);
			text_stream *OUT = CodeGen__current(gen);
			for (int i=0; i<ConstantInstruction__list_len(P); i++) {
				if (i>0) WRITE(" ");
				CodeGen__pair(gen, P, ConstantInstruction__list_entry(P, i));
			}
			inline_this = TRUE;
		}
	}

	if (inline_this == FALSE) CodeGen__pair(gen, X, pair);
	CodeGen__deselect_temporary(gen);
	I6TargetObjects__VM_property(gen, prop_s, val);
	DISCARD_TEXT(val)
}

#line 462 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__assign_properties(code_generator *gtr, code_generation *gen,
	inter_symbol *kind_name, inter_symbol *prop_s, text_stream *array) {
	I6TargetObjects__VM_property(gen, prop_s, array);
}

#line 470 "inter/final-module/Chapter 4/Inform 6 Objects.w"
void I6TargetObjects__end_generation(code_generator *gtr, code_generation *gen) {
	if (I6_GEN_DATA(DebugAttribute_seen) == FALSE) 
		
{
#line 488 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	segmentation_pos saved = CodeGen__select(gen, functions_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("[ DebugAttribute a anames str;\n");
	WRITE("    print \"<attribute \", a, \">\";\n");
	WRITE("];\n");
	CodeGen__deselect(gen, saved);

}
#line 472 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
	if (I6_GEN_DATA(value_ranges_needed)) 
		
{
#line 499 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	segmentation_pos saved = CodeGen__select(gen, arrays_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("Array value_ranges --> 0");
	inter_symbol *max_weak_id = InterSymbolsTable__URL_to_symbol(gen->from,
		TL_IS_7397);
	if (max_weak_id) {
		int M = InterSymbol__evaluate_to_int(max_weak_id);
		for (int w=1; w<M; w++) {
			int written = FALSE;
			inter_symbol *kind_name;
			LOOP_OVER_LINKED_LIST(kind_name, inter_symbol, gen->kinds_in_declaration_order) {
				if (VanillaObjects__weak_id(kind_name) == w) {
					if (VanillaObjects__value_kind_with_properties(gen, kind_name)) {
						written = TRUE;
						WRITE(" %d", TypenameInstruction__instance_count(kind_name));
					}
				}
			}
			if (written == FALSE) WRITE(" 0");
		}
		WRITE(";\n");
	}
	CodeGen__deselect(gen, saved);

}
#line 474 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
	if (I6_GEN_DATA(value_property_holders_needed)) 
		
{
#line 527 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	segmentation_pos saved = CodeGen__select(gen, arrays_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("Array value_property_holders --> 0");
	inter_symbol *max_weak_id = InterSymbolsTable__URL_to_symbol(gen->from,
		TL_IS_7398);
	if (max_weak_id) {
		int M = InterSymbol__evaluate_to_int(max_weak_id);
		for (int w=1; w<M; w++) {
			int written = FALSE;
			inter_symbol *kind_name;
			LOOP_OVER_LINKED_LIST(kind_name, inter_symbol, gen->kinds_in_declaration_order) {
				if (VanillaObjects__weak_id(kind_name) == w) {
					if (VanillaObjects__value_kind_with_properties(gen, kind_name)) {
						written = TRUE;
						WRITE(" VPH_%d", w);
					}
				}
			}
			if (written == FALSE) WRITE(" 0");
		}
		WRITE(";\n");
	}
	CodeGen__deselect(gen, saved);

}
#line 476 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
	if (TargetVMs__is_16_bit(gen->for_VM) == FALSE)
		
{
#line 560 "inter/final-module/Chapter 4/Inform 6 Objects.w"
	int N = I6_GEN_DATA(total_attribute_slots_used);
	if (N < 48) N = 48;
	int bytes = N/8;
	if (N%8 != 0) bytes++;
	while ((bytes % 4) != 3) bytes++;
	segmentation_pos saved = CodeGen__select(gen, ICL_directives_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("!%% $NUM_ATTR_BYTES=%d\n", bytes);
	CodeGen__deselect(gen, saved);

}
#line 478 "inter/final-module/Chapter 4/Inform 6 Objects.w"
;
}

#line 6 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__create_generator(code_generator *gtr) {
	METHOD_ADD(gtr, DECLARE_FUNCTION_MTID, I6TargetCode__declare_function);
	METHOD_ADD(gtr, PLACE_LABEL_MTID, I6TargetCode__place_label);
	METHOD_ADD(gtr, EVALUATE_LABEL_MTID, I6TargetCode__evaluate_label);
	METHOD_ADD(gtr, PLACE_PROVENANCE_MTID, I6TargetCode__place_provenance);
	METHOD_ADD(gtr, INVOKE_PRIMITIVE_MTID, I6TargetCode__invoke_primitive);
	METHOD_ADD(gtr, INVOKE_FUNCTION_MTID, I6TargetCode__invoke_function);
	METHOD_ADD(gtr, INVOKE_OPCODE_MTID, I6TargetCode__invoke_opcode);
	METHOD_ADD(gtr, ASSEMBLY_MARKER_MTID, I6TargetCode__assembly_marker);
}

#line 32 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__declare_function(code_generator *gtr, code_generation *gen,
	vanilla_function *vf) {
	segmentation_pos saved = CodeGen__select(gen, functions_I7CGS);
	if (vf == NULL) internal_error("no vg");
	text_stream *fn_name = vf->identifier;
	text_stream *OUT = CodeGen__current(gen);
	
{
#line 52 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("[ %S", fn_name);
	text_stream *var_name;
	LOOP_OVER_LINKED_LIST(var_name, text_stream, vf->locals)
		WRITE(" %S", var_name);
	WRITE(";\n"); INDENT;

}
#line 38 "inter/final-module/Chapter 4/Inform 6 Code.w"
;

	if (Str__eq(fn_name, TL_IS_7399))                 
{
#line 70 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef TARGET_ZCODE; max_z_object = #largest_object - 255; #endif;\n");

}
#line 40 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	if (Str__eq(fn_name, TL_IS_7400))          
{
#line 73 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef TARGET_GLULX;\n");
	WRITE("if (a < 4096) {\n");
	WRITE("    if (a < 0 || a >= #identifiers_table-->7) print \"<invalid action \", a, \">\";\n");
	WRITE("    else {\n");
	WRITE("        str = #identifiers_table-->6;\n");
	WRITE("        str = str-->a;\n");
	WRITE("        if (str) print (string) str; else print \"<unnamed action \", a, \">\";\n");
	WRITE("        return;\n");
	WRITE("    }\n");
	WRITE("}\n");
	WRITE("#endif;\n");
	WRITE("#ifdef TARGET_ZCODE;\n");
	WRITE("if (a < 4096) {\n");
	WRITE("    anames = #identifiers_table;\n");
	WRITE("    anames = anames + 2*(anames-->0) + 2*48;\n");
	WRITE("    print (string) anames-->a;\n");
	WRITE("    return;\n");
	WRITE("}\n");
	WRITE("#endif;\n");

}
#line 41 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	if (Str__eq(fn_name, TL_IS_7401))       
{
#line 94 "inter/final-module/Chapter 4/Inform 6 Code.w"
	I6_GEN_DATA(DebugAttribute_seen) = TRUE;
	WRITE("#ifdef TARGET_GLULX;\n");
	WRITE("if (a < 0 || a >= NUM_ATTR_BYTES*8) print \"<invalid attribute \", a, \">\";\n");
	WRITE("else {\n");
	WRITE("    str = #identifiers_table-->4;\n");
	WRITE("    str = str-->a;\n");
	WRITE("    if (str) print (string) str; else print \"<unnamed attribute \", a, \">\";\n");
	WRITE("}\n");
	WRITE("return;\n");
	WRITE("#endif;\n");
	WRITE("#ifdef TARGET_ZCODE;\n");
	WRITE("if (a < 0 || a >= 48) print \"<invalid attribute \", a, \">\";\n");
	WRITE("else {\n");
	WRITE("    anames = #identifiers_table; anames = anames + 2*(anames-->0);\n");
	WRITE("    print (string) anames-->a;\n");
	WRITE("}\n");
	WRITE("return;\n");
	WRITE("#endif;\n");

}
#line 42 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	if (Str__eq(fn_name, TL_IS_7402))        
{
#line 114 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("print (property) p;\n");
	WRITE("return;\n");

}
#line 43 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	if (Str__eq(fn_name, TL_IS_7403)) 
{
#line 131 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef TARGET_GLULX;\n");
	WRITE("@gestalt GLULX_GESTALT_Acceleration 0 res;\n");
	WRITE("if (res == 0) rfalse;\n");
	WRITE("addr = #classes_table;\n");
	WRITE("@accelparam 0 addr;\n");
	WRITE("@accelparam 1 INDIV_PROP_START;\n");
	WRITE("@accelparam 2 Class;\n");
	WRITE("@accelparam 3 Object;\n");
	WRITE("@accelparam 4 Routine;\n");
	WRITE("@accelparam 5 String;\n");
	WRITE("addr = #globals_array + WORDSIZE * #g$self;\n");
	WRITE("@accelparam 6 addr;\n");
	WRITE("@accelparam 7 NUM_ATTR_BYTES;\n");
	WRITE("addr = #cpv__start;\n");
	WRITE("@accelparam 8 addr;\n");
	WRITE("@accelfunc 1 Z__Region;\n");
	WRITE("@accelfunc 8 CP__Tab;\n");
	WRITE("@accelfunc 9 RA__Pr;\n");
	WRITE("@accelfunc 10 RL__Pr;\n");
	WRITE("@accelfunc 11 OC__Cl;\n");
	WRITE("@accelfunc 12 RV__Pr;\n");
	WRITE("@accelfunc 13 OP__Pr;\n");
	WRITE("#endif;\n");
	WRITE("rfalse;\n");

}
#line 44 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	Vanilla__node(gen, vf->function_body); 

	
{
#line 59 "inter/final-module/Chapter 4/Inform 6 Code.w"
	OUTDENT; WRITE("];\n");

}
#line 47 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	CodeGen__deselect(gen, saved);
}

#line 170 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__place_label(code_generator *gtr, code_generation *gen,
	text_stream *label_name) {
	text_stream *OUT = CodeGen__current(gen);
	WRITE("%S;\n", label_name);
}
void I6TargetCode__evaluate_label(code_generator *gtr, code_generation *gen,
	text_stream *label_name) {
	text_stream *OUT = CodeGen__current(gen);
	LOOP_THROUGH_TEXT(pos, label_name)
		if (Str__get(pos) != '.')
			PUT(Str__get(pos));
}

#line 190 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__place_provenance(code_generator *gtr, code_generation *gen,
	text_provenance *source_loc) {
	if (I6_GEN_DATA(write_orig_source_directives)) {
		text_stream *OUT = CodeGen__current(gen);
		if (Provenance__is_somewhere(*source_loc)) {
			WRITE("#OrigSource ");
			Generators__compile_literal_text(gen, source_loc->textual_filename, TRUE);
			if (source_loc->line_number > 0)
				WRITE(" %d;\n", source_loc->line_number);
			else
				WRITE(";\n");
		}
		else {
			WRITE("#OrigSource;\n");
		}
	}
}

#line 213 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__invoke_function(code_generator *gtr, code_generation *gen,
	inter_tree_node *P, vanilla_function *vf, int void_context) {
	text_stream *OUT = CodeGen__current(gen);
	WRITE("%S(", vf->identifier);
	int c = 0;
	LOOP_THROUGH_INTER_CHILDREN(F, P) {
		if (c++ > 0) WRITE(", ");
		Vanilla__node(gen, F);
	}
	WRITE(")");
	if (void_context) WRITE(";\n");
}

#line 240 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__invoke_opcode(code_generator *gtr, code_generation *gen,
	text_stream *opcode, int operand_count, inter_tree_node **operands,
	inter_tree_node *label, int label_sense) {
	text_stream *OUT = CodeGen__current(gen);
	if (Str__eq(opcode, TL_IS_7404)) WRITE("read");
	else WRITE("%S", opcode);
	for (int opc = 0; opc < operand_count; opc++) {
		WRITE(" ");
		Vanilla__node(gen, operands[opc]);
	}
	if (label) {
		WRITE(" ?");
		if (label_sense == FALSE) WRITE("~");
		Vanilla__node(gen, label);
	}
	WRITE(";\n");
}

#line 258 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__assembly_marker(code_generator *gtr, code_generation *gen, inter_ti marker) {
	text_stream *OUT = CodeGen__current(gen);
	switch (marker) {
		case ASM_ARROW_ASMMARKER: WRITE("->"); break;
		case ASM_SP_ASMMARKER: WRITE("sp"); break;
		case ASM_RTRUE_ASMMARKER: WRITE("?rtrue"); break;
		case ASM_RFALSE_ASMMARKER: WRITE("?rfalse"); break;
		case ASM_NEG_ASMMARKER: WRITE("~"); break;
		case ASM_NEG_RTRUE_ASMMARKER: WRITE("?~rtrue"); break;
		case ASM_NEG_RFALSE_ASMMARKER: WRITE("?~rfalse"); break;
		default:
			WRITE_TO(STDERR, "Unimplemented assembly marker is '%d'\n", marker);
			internal_error("unimplemented assembly marker");
	}
}

#line 277 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__invoke_primitive(code_generator *gtr, code_generation *gen,
	inter_symbol *prim_name, inter_tree_node *P, int void_context) {
	inter_tree *I = gen->from;
	text_stream *OUT = CodeGen__current(gen);
	inter_ti bip = Primitives__to_BIP(I, prim_name);

	int suppress_terminal_semicolon = (void_context)?FALSE:TRUE;
	switch (bip) {
		
{
#line 310 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case PLUS_BIP:			WRITE("("); VNODE_1C; WRITE(" + "); VNODE_2C; WRITE(")"); break;
	case MINUS_BIP:			WRITE("("); VNODE_1C; WRITE(" - "); VNODE_2C; WRITE(")"); break;
	case UNARYMINUS_BIP:	
{
#line 347 "inter/final-module/Chapter 4/Inform 6 Code.w"
	if (Inode__get_construct_ID(InterTree__first_child(P)) == VAL_IST) {
		WRITE("-"); VNODE_1C;
	} else {
		WRITE("(-("); VNODE_1C; WRITE("))");
	}

}
#line 312 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case TIMES_BIP:			WRITE("("); VNODE_1C; WRITE("*"); VNODE_2C; WRITE(")"); break;
	case DIVIDE_BIP:		WRITE("("); VNODE_1C; WRITE("/"); VNODE_2C; WRITE(")"); break;
	case MODULO_BIP:		WRITE("("); VNODE_1C; WRITE("%%"); VNODE_2C; WRITE(")"); break;
	case BITWISEAND_BIP:	WRITE("(("); VNODE_1C; WRITE(")&("); VNODE_2C; WRITE("))"); break;
	case BITWISEOR_BIP:		WRITE("(("); VNODE_1C; WRITE(")|("); VNODE_2C; WRITE("))"); break;
	case BITWISENOT_BIP:	WRITE("(~("); VNODE_1C; WRITE("))"); break;
	case NOT_BIP:			WRITE("(~~("); VNODE_1C; WRITE("))"); break;
	case AND_BIP:			WRITE("(("); VNODE_1C; WRITE(") && ("); VNODE_2C; WRITE("))"); break;
	case OR_BIP: 			WRITE("(("); VNODE_1C; WRITE(") || ("); VNODE_2C; WRITE("))"); break;
	case EQ_BIP: 			WRITE("("); VNODE_1C; WRITE(" == "); VNODE_2C; WRITE(")"); break;
	case NE_BIP: 			WRITE("("); VNODE_1C; WRITE(" ~= "); VNODE_2C; WRITE(")"); break;
	case GT_BIP: 			WRITE("("); VNODE_1C; WRITE(" > "); VNODE_2C; WRITE(")"); break;
	case GE_BIP: 			WRITE("("); VNODE_1C; WRITE(" >= "); VNODE_2C; WRITE(")"); break;
	case LT_BIP: 			WRITE("("); VNODE_1C; WRITE(" < "); VNODE_2C; WRITE(")"); break;
	case LE_BIP: 			WRITE("("); VNODE_1C; WRITE(" <= "); VNODE_2C; WRITE(")"); break;
	case OFCLASS_BIP:		WRITE("("); VNODE_1C; WRITE(" ofclass "); VNODE_2C; WRITE(")"); break;
	case IN_BIP:			WRITE("("); VNODE_1C; WRITE(" in "); VNODE_2C; WRITE(")"); break;
	case NOTIN_BIP:			WRITE("("); VNODE_1C; WRITE(" notin "); VNODE_2C; WRITE(")"); break;
	case LOOKUP_BIP:		WRITE("("); VNODE_1C; WRITE("-->("); VNODE_2C; WRITE("))"); break;
	case LOOKUPBYTE_BIP:	WRITE("("); VNODE_1C; WRITE("->("); VNODE_2C; WRITE("))"); break;
	case ALTERNATIVE_BIP:	VNODE_1C; WRITE(" or "); VNODE_2C; break;
	case SEQUENTIAL_BIP:    WRITE("("); VNODE_1C; WRITE(","); VNODE_2C; WRITE(")"); break;
	case TERNARYSEQUENTIAL_BIP: 
{
#line 379 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("(\n"); INDENT;
	WRITE("! This evaluates last\n"); VNODE_3C;
	OUTDENT; WRITE("+\n"); INDENT;
	WRITE("0*(\n"); INDENT;
	WRITE("! This evaluates second\n");
	WRITE("((\n"); INDENT; VNODE_2C;
	OUTDENT; WRITE("\n))\n");
	OUTDENT; WRITE("+\n"); INDENT;
	WRITE("! This evaluate first\n");
	WRITE("("); VNODE_1C; WRITE(")");
	OUTDENT; WRITE(")\n");
	OUTDENT; WRITE(")\n");

}
#line 335 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case RANDOM_BIP:        WRITE("random("); VNODE_1C; WRITE(")"); break;

}
#line 285 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		
{
#line 397 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case STORE_BIP:			
{
#line 406 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *storage_ref = InterTree__first_child(P);
	if (storage_ref->W.instruction[0] == REFERENCE_IST)
		storage_ref = InterTree__first_child(storage_ref);
	if ((ReferenceInstruction__node_is_ref_to(gen->from, InterTree__first_child(P),
		PROPERTYVALUE_BIP)) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_OBJ_PROPERTY) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY)) {
		
{
#line 452 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *VP = InterTree__second_child(P);
	int set = NOT_APPLICABLE;
	if (Inode__is(VP, VAL_IST)) {
		inter_pair val = ValInstruction__value(VP);
		if (InterValuePairs__is_number(val)) {
			if (InterValuePairs__is_zero(val)) set = FALSE;
			else if (InterValuePairs__is_one(val)) set = TRUE;
		}
	}

	int c = I6TargetCode__pval_case(storage_ref);
	if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == TRUE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" %S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == FALSE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" ~%S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else {
		WRITE("(");
		switch (bip) {
			case STORE_BIP:			WRITE("_final_store_property"); break;
			case PREINCREMENT_BIP:	WRITE("_final_preinc_property"); break;
			case POSTINCREMENT_BIP:	WRITE("_final_postinc_property"); break;
			case PREDECREMENT_BIP:	WRITE("_final_predec_property"); break;
			case POSTDECREMENT_BIP:	WRITE("_final_postdec_property"); break;
			case SETBIT_BIP:		WRITE("_final_setbit_property"); break;
			case CLEARBIT_BIP:		WRITE("_final_clearbit_property"); break;
		}
		WRITE("(");
		Vanilla__node(gen, InterTree__first_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__third_child(storage_ref));
		switch (bip) {
			case STORE_BIP:			WRITE(", "); VNODE_2C; break;
			case SETBIT_BIP:		WRITE(", "); VNODE_2C; break;
			case CLEARBIT_BIP:		WRITE(", "); VNODE_2C; break;
		}
		WRITE("))");
	}

}
#line 413 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	} else {
		
{
#line 429 "inter/final-module/Chapter 4/Inform 6 Code.w"
	switch (bip) {
		case PREINCREMENT_BIP:	WRITE("++("); VNODE_1C; WRITE(")"); break;
		case POSTINCREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")++"); break;
		case PREDECREMENT_BIP:	WRITE("--("); VNODE_1C; WRITE(")"); break;
		case POSTDECREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")--"); break;
		case STORE_BIP:			WRITE("("); VNODE_1C; WRITE(" = "); VNODE_2C; WRITE(")"); break;
		case SETBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" | "); VNODE_2C; break;
		case CLEARBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" &~ ("); VNODE_2C; WRITE(")"); break;
	}

}
#line 415 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	}

}
#line 397 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case PREINCREMENT_BIP:	
{
#line 406 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *storage_ref = InterTree__first_child(P);
	if (storage_ref->W.instruction[0] == REFERENCE_IST)
		storage_ref = InterTree__first_child(storage_ref);
	if ((ReferenceInstruction__node_is_ref_to(gen->from, InterTree__first_child(P),
		PROPERTYVALUE_BIP)) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_OBJ_PROPERTY) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY)) {
		
{
#line 452 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *VP = InterTree__second_child(P);
	int set = NOT_APPLICABLE;
	if (Inode__is(VP, VAL_IST)) {
		inter_pair val = ValInstruction__value(VP);
		if (InterValuePairs__is_number(val)) {
			if (InterValuePairs__is_zero(val)) set = FALSE;
			else if (InterValuePairs__is_one(val)) set = TRUE;
		}
	}

	int c = I6TargetCode__pval_case(storage_ref);
	if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == TRUE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" %S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == FALSE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" ~%S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else {
		WRITE("(");
		switch (bip) {
			case STORE_BIP:			WRITE("_final_store_property"); break;
			case PREINCREMENT_BIP:	WRITE("_final_preinc_property"); break;
			case POSTINCREMENT_BIP:	WRITE("_final_postinc_property"); break;
			case PREDECREMENT_BIP:	WRITE("_final_predec_property"); break;
			case POSTDECREMENT_BIP:	WRITE("_final_postdec_property"); break;
			case SETBIT_BIP:		WRITE("_final_setbit_property"); break;
			case CLEARBIT_BIP:		WRITE("_final_clearbit_property"); break;
		}
		WRITE("(");
		Vanilla__node(gen, InterTree__first_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__third_child(storage_ref));
		switch (bip) {
			case STORE_BIP:			WRITE(", "); VNODE_2C; break;
			case SETBIT_BIP:		WRITE(", "); VNODE_2C; break;
			case CLEARBIT_BIP:		WRITE(", "); VNODE_2C; break;
		}
		WRITE("))");
	}

}
#line 413 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	} else {
		
{
#line 429 "inter/final-module/Chapter 4/Inform 6 Code.w"
	switch (bip) {
		case PREINCREMENT_BIP:	WRITE("++("); VNODE_1C; WRITE(")"); break;
		case POSTINCREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")++"); break;
		case PREDECREMENT_BIP:	WRITE("--("); VNODE_1C; WRITE(")"); break;
		case POSTDECREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")--"); break;
		case STORE_BIP:			WRITE("("); VNODE_1C; WRITE(" = "); VNODE_2C; WRITE(")"); break;
		case SETBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" | "); VNODE_2C; break;
		case CLEARBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" &~ ("); VNODE_2C; WRITE(")"); break;
	}

}
#line 415 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	}

}
#line 398 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case POSTINCREMENT_BIP: 
{
#line 406 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *storage_ref = InterTree__first_child(P);
	if (storage_ref->W.instruction[0] == REFERENCE_IST)
		storage_ref = InterTree__first_child(storage_ref);
	if ((ReferenceInstruction__node_is_ref_to(gen->from, InterTree__first_child(P),
		PROPERTYVALUE_BIP)) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_OBJ_PROPERTY) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY)) {
		
{
#line 452 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *VP = InterTree__second_child(P);
	int set = NOT_APPLICABLE;
	if (Inode__is(VP, VAL_IST)) {
		inter_pair val = ValInstruction__value(VP);
		if (InterValuePairs__is_number(val)) {
			if (InterValuePairs__is_zero(val)) set = FALSE;
			else if (InterValuePairs__is_one(val)) set = TRUE;
		}
	}

	int c = I6TargetCode__pval_case(storage_ref);
	if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == TRUE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" %S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == FALSE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" ~%S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else {
		WRITE("(");
		switch (bip) {
			case STORE_BIP:			WRITE("_final_store_property"); break;
			case PREINCREMENT_BIP:	WRITE("_final_preinc_property"); break;
			case POSTINCREMENT_BIP:	WRITE("_final_postinc_property"); break;
			case PREDECREMENT_BIP:	WRITE("_final_predec_property"); break;
			case POSTDECREMENT_BIP:	WRITE("_final_postdec_property"); break;
			case SETBIT_BIP:		WRITE("_final_setbit_property"); break;
			case CLEARBIT_BIP:		WRITE("_final_clearbit_property"); break;
		}
		WRITE("(");
		Vanilla__node(gen, InterTree__first_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__third_child(storage_ref));
		switch (bip) {
			case STORE_BIP:			WRITE(", "); VNODE_2C; break;
			case SETBIT_BIP:		WRITE(", "); VNODE_2C; break;
			case CLEARBIT_BIP:		WRITE(", "); VNODE_2C; break;
		}
		WRITE("))");
	}

}
#line 413 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	} else {
		
{
#line 429 "inter/final-module/Chapter 4/Inform 6 Code.w"
	switch (bip) {
		case PREINCREMENT_BIP:	WRITE("++("); VNODE_1C; WRITE(")"); break;
		case POSTINCREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")++"); break;
		case PREDECREMENT_BIP:	WRITE("--("); VNODE_1C; WRITE(")"); break;
		case POSTDECREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")--"); break;
		case STORE_BIP:			WRITE("("); VNODE_1C; WRITE(" = "); VNODE_2C; WRITE(")"); break;
		case SETBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" | "); VNODE_2C; break;
		case CLEARBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" &~ ("); VNODE_2C; WRITE(")"); break;
	}

}
#line 415 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	}

}
#line 399 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case PREDECREMENT_BIP:	
{
#line 406 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *storage_ref = InterTree__first_child(P);
	if (storage_ref->W.instruction[0] == REFERENCE_IST)
		storage_ref = InterTree__first_child(storage_ref);
	if ((ReferenceInstruction__node_is_ref_to(gen->from, InterTree__first_child(P),
		PROPERTYVALUE_BIP)) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_OBJ_PROPERTY) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY)) {
		
{
#line 452 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *VP = InterTree__second_child(P);
	int set = NOT_APPLICABLE;
	if (Inode__is(VP, VAL_IST)) {
		inter_pair val = ValInstruction__value(VP);
		if (InterValuePairs__is_number(val)) {
			if (InterValuePairs__is_zero(val)) set = FALSE;
			else if (InterValuePairs__is_one(val)) set = TRUE;
		}
	}

	int c = I6TargetCode__pval_case(storage_ref);
	if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == TRUE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" %S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == FALSE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" ~%S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else {
		WRITE("(");
		switch (bip) {
			case STORE_BIP:			WRITE("_final_store_property"); break;
			case PREINCREMENT_BIP:	WRITE("_final_preinc_property"); break;
			case POSTINCREMENT_BIP:	WRITE("_final_postinc_property"); break;
			case PREDECREMENT_BIP:	WRITE("_final_predec_property"); break;
			case POSTDECREMENT_BIP:	WRITE("_final_postdec_property"); break;
			case SETBIT_BIP:		WRITE("_final_setbit_property"); break;
			case CLEARBIT_BIP:		WRITE("_final_clearbit_property"); break;
		}
		WRITE("(");
		Vanilla__node(gen, InterTree__first_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__third_child(storage_ref));
		switch (bip) {
			case STORE_BIP:			WRITE(", "); VNODE_2C; break;
			case SETBIT_BIP:		WRITE(", "); VNODE_2C; break;
			case CLEARBIT_BIP:		WRITE(", "); VNODE_2C; break;
		}
		WRITE("))");
	}

}
#line 413 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	} else {
		
{
#line 429 "inter/final-module/Chapter 4/Inform 6 Code.w"
	switch (bip) {
		case PREINCREMENT_BIP:	WRITE("++("); VNODE_1C; WRITE(")"); break;
		case POSTINCREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")++"); break;
		case PREDECREMENT_BIP:	WRITE("--("); VNODE_1C; WRITE(")"); break;
		case POSTDECREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")--"); break;
		case STORE_BIP:			WRITE("("); VNODE_1C; WRITE(" = "); VNODE_2C; WRITE(")"); break;
		case SETBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" | "); VNODE_2C; break;
		case CLEARBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" &~ ("); VNODE_2C; WRITE(")"); break;
	}

}
#line 415 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	}

}
#line 400 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case POSTDECREMENT_BIP:	
{
#line 406 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *storage_ref = InterTree__first_child(P);
	if (storage_ref->W.instruction[0] == REFERENCE_IST)
		storage_ref = InterTree__first_child(storage_ref);
	if ((ReferenceInstruction__node_is_ref_to(gen->from, InterTree__first_child(P),
		PROPERTYVALUE_BIP)) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_OBJ_PROPERTY) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY)) {
		
{
#line 452 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *VP = InterTree__second_child(P);
	int set = NOT_APPLICABLE;
	if (Inode__is(VP, VAL_IST)) {
		inter_pair val = ValInstruction__value(VP);
		if (InterValuePairs__is_number(val)) {
			if (InterValuePairs__is_zero(val)) set = FALSE;
			else if (InterValuePairs__is_one(val)) set = TRUE;
		}
	}

	int c = I6TargetCode__pval_case(storage_ref);
	if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == TRUE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" %S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == FALSE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" ~%S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else {
		WRITE("(");
		switch (bip) {
			case STORE_BIP:			WRITE("_final_store_property"); break;
			case PREINCREMENT_BIP:	WRITE("_final_preinc_property"); break;
			case POSTINCREMENT_BIP:	WRITE("_final_postinc_property"); break;
			case PREDECREMENT_BIP:	WRITE("_final_predec_property"); break;
			case POSTDECREMENT_BIP:	WRITE("_final_postdec_property"); break;
			case SETBIT_BIP:		WRITE("_final_setbit_property"); break;
			case CLEARBIT_BIP:		WRITE("_final_clearbit_property"); break;
		}
		WRITE("(");
		Vanilla__node(gen, InterTree__first_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__third_child(storage_ref));
		switch (bip) {
			case STORE_BIP:			WRITE(", "); VNODE_2C; break;
			case SETBIT_BIP:		WRITE(", "); VNODE_2C; break;
			case CLEARBIT_BIP:		WRITE(", "); VNODE_2C; break;
		}
		WRITE("))");
	}

}
#line 413 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	} else {
		
{
#line 429 "inter/final-module/Chapter 4/Inform 6 Code.w"
	switch (bip) {
		case PREINCREMENT_BIP:	WRITE("++("); VNODE_1C; WRITE(")"); break;
		case POSTINCREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")++"); break;
		case PREDECREMENT_BIP:	WRITE("--("); VNODE_1C; WRITE(")"); break;
		case POSTDECREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")--"); break;
		case STORE_BIP:			WRITE("("); VNODE_1C; WRITE(" = "); VNODE_2C; WRITE(")"); break;
		case SETBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" | "); VNODE_2C; break;
		case CLEARBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" &~ ("); VNODE_2C; WRITE(")"); break;
	}

}
#line 415 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	}

}
#line 401 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case SETBIT_BIP:		
{
#line 406 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *storage_ref = InterTree__first_child(P);
	if (storage_ref->W.instruction[0] == REFERENCE_IST)
		storage_ref = InterTree__first_child(storage_ref);
	if ((ReferenceInstruction__node_is_ref_to(gen->from, InterTree__first_child(P),
		PROPERTYVALUE_BIP)) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_OBJ_PROPERTY) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY)) {
		
{
#line 452 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *VP = InterTree__second_child(P);
	int set = NOT_APPLICABLE;
	if (Inode__is(VP, VAL_IST)) {
		inter_pair val = ValInstruction__value(VP);
		if (InterValuePairs__is_number(val)) {
			if (InterValuePairs__is_zero(val)) set = FALSE;
			else if (InterValuePairs__is_one(val)) set = TRUE;
		}
	}

	int c = I6TargetCode__pval_case(storage_ref);
	if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == TRUE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" %S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == FALSE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" ~%S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else {
		WRITE("(");
		switch (bip) {
			case STORE_BIP:			WRITE("_final_store_property"); break;
			case PREINCREMENT_BIP:	WRITE("_final_preinc_property"); break;
			case POSTINCREMENT_BIP:	WRITE("_final_postinc_property"); break;
			case PREDECREMENT_BIP:	WRITE("_final_predec_property"); break;
			case POSTDECREMENT_BIP:	WRITE("_final_postdec_property"); break;
			case SETBIT_BIP:		WRITE("_final_setbit_property"); break;
			case CLEARBIT_BIP:		WRITE("_final_clearbit_property"); break;
		}
		WRITE("(");
		Vanilla__node(gen, InterTree__first_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__third_child(storage_ref));
		switch (bip) {
			case STORE_BIP:			WRITE(", "); VNODE_2C; break;
			case SETBIT_BIP:		WRITE(", "); VNODE_2C; break;
			case CLEARBIT_BIP:		WRITE(", "); VNODE_2C; break;
		}
		WRITE("))");
	}

}
#line 413 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	} else {
		
{
#line 429 "inter/final-module/Chapter 4/Inform 6 Code.w"
	switch (bip) {
		case PREINCREMENT_BIP:	WRITE("++("); VNODE_1C; WRITE(")"); break;
		case POSTINCREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")++"); break;
		case PREDECREMENT_BIP:	WRITE("--("); VNODE_1C; WRITE(")"); break;
		case POSTDECREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")--"); break;
		case STORE_BIP:			WRITE("("); VNODE_1C; WRITE(" = "); VNODE_2C; WRITE(")"); break;
		case SETBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" | "); VNODE_2C; break;
		case CLEARBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" &~ ("); VNODE_2C; WRITE(")"); break;
	}

}
#line 415 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	}

}
#line 402 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case CLEARBIT_BIP:		
{
#line 406 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *storage_ref = InterTree__first_child(P);
	if (storage_ref->W.instruction[0] == REFERENCE_IST)
		storage_ref = InterTree__first_child(storage_ref);
	if ((ReferenceInstruction__node_is_ref_to(gen->from, InterTree__first_child(P),
		PROPERTYVALUE_BIP)) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_OBJ_PROPERTY) &&
		(I6TargetCode__pval_case(storage_ref) != I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY)) {
		
{
#line 452 "inter/final-module/Chapter 4/Inform 6 Code.w"
	inter_tree_node *VP = InterTree__second_child(P);
	int set = NOT_APPLICABLE;
	if (Inode__is(VP, VAL_IST)) {
		inter_pair val = ValInstruction__value(VP);
		if (InterValuePairs__is_number(val)) {
			if (InterValuePairs__is_zero(val)) set = FALSE;
			else if (InterValuePairs__is_one(val)) set = TRUE;
		}
	}

	int c = I6TargetCode__pval_case(storage_ref);
	if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == TRUE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" %S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else if ((c == I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE) && (bip == STORE_BIP) && (set == FALSE)) {
		WRITE("give "); Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(" ~%S", I6TargetCode__inner_name(gen, InterTree__third_child(storage_ref)));
	} else {
		WRITE("(");
		switch (bip) {
			case STORE_BIP:			WRITE("_final_store_property"); break;
			case PREINCREMENT_BIP:	WRITE("_final_preinc_property"); break;
			case POSTINCREMENT_BIP:	WRITE("_final_postinc_property"); break;
			case PREDECREMENT_BIP:	WRITE("_final_predec_property"); break;
			case POSTDECREMENT_BIP:	WRITE("_final_postdec_property"); break;
			case SETBIT_BIP:		WRITE("_final_setbit_property"); break;
			case CLEARBIT_BIP:		WRITE("_final_clearbit_property"); break;
		}
		WRITE("(");
		Vanilla__node(gen, InterTree__first_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__second_child(storage_ref));
		WRITE(",");
		Vanilla__node(gen, InterTree__third_child(storage_ref));
		switch (bip) {
			case STORE_BIP:			WRITE(", "); VNODE_2C; break;
			case SETBIT_BIP:		WRITE(", "); VNODE_2C; break;
			case CLEARBIT_BIP:		WRITE(", "); VNODE_2C; break;
		}
		WRITE("))");
	}

}
#line 413 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	} else {
		
{
#line 429 "inter/final-module/Chapter 4/Inform 6 Code.w"
	switch (bip) {
		case PREINCREMENT_BIP:	WRITE("++("); VNODE_1C; WRITE(")"); break;
		case POSTINCREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")++"); break;
		case PREDECREMENT_BIP:	WRITE("--("); VNODE_1C; WRITE(")"); break;
		case POSTDECREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")--"); break;
		case STORE_BIP:			WRITE("("); VNODE_1C; WRITE(" = "); VNODE_2C; WRITE(")"); break;
		case SETBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" | "); VNODE_2C; break;
		case CLEARBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" &~ ("); VNODE_2C; WRITE(")"); break;
	}

}
#line 415 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	}

}
#line 403 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;

}
#line 286 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		
{
#line 593 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case PUSH_BIP:			WRITE("@push "); VNODE_1C; break;
	case PULL_BIP:			WRITE("@pull "); VNODE_1C; break;

}
#line 287 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		
{
#line 597 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case BREAK_BIP:			WRITE("break"); break;
	case CONTINUE_BIP:		WRITE("continue"); break;
	case RETURN_BIP: 		
{
#line 618 "inter/final-module/Chapter 4/Inform 6 Code.w"
	int rboolean = NOT_APPLICABLE;
	inter_tree_node *V = InterTree__first_child(P);
	if (Inode__is(V, VAL_IST)) {
		inter_pair val = ValInstruction__value(V);
		if (InterValuePairs__is_zero(val)) rboolean = FALSE;
		else if (InterValuePairs__is_one(val)) rboolean = TRUE;
	}
	switch (rboolean) {
		case FALSE: WRITE("rfalse"); break;
		case TRUE: WRITE("rtrue"); break;
		case NOT_APPLICABLE: WRITE("return "); Vanilla__node(gen, V); break;
	}

}
#line 599 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case JUMP_BIP: 			WRITE("jump "); VNODE_1C; break;
	case QUIT_BIP: 			WRITE("quit"); break;
	case RESTORE_BIP: 		WRITE("restore "); VNODE_1C; break;
	case IF_BIP:            
{
#line 632 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("if ("); VNODE_1C; WRITE(") {\n"); INDENT; VNODE_2C;
	OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 603 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case IFDEBUG_BIP:       
{
#line 637 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef DEBUG;\n"); INDENT; VNODE_1C; OUTDENT; WRITE("#endif;\n");
	suppress_terminal_semicolon = TRUE;

}
#line 604 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case IFSTRICT_BIP:      
{
#line 641 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef STRICT_MODE;\n"); INDENT; VNODE_1C; OUTDENT; WRITE("#endif;\n");
	suppress_terminal_semicolon = TRUE;

}
#line 605 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case IFELSE_BIP:        
{
#line 645 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("if ("); VNODE_1C; WRITE(") {\n"); INDENT; VNODE_2C; OUTDENT;
	WRITE("} else {\n"); INDENT; VNODE_3C; OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 606 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case WHILE_BIP:         
{
#line 650 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("while ("); VNODE_1C; WRITE(") {\n"); INDENT; VNODE_2C; OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 607 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case DO_BIP:            
{
#line 654 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("do {"); VNODE_2C; WRITE("} until (\n"); INDENT; VNODE_1C; OUTDENT; WRITE(")\n");

}
#line 608 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case FOR_BIP:           
{
#line 657 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("for (");
	inter_tree_node *INIT = InterTree__first_child(P);
	if (!((Inode__is(INIT, VAL_IST)) &&
		(InterValuePairs__is_number(ValInstruction__value(INIT))) &&
		(InterValuePairs__to_number(ValInstruction__value(INIT)) == 1)))
			VNODE_1C;
	WRITE(":"); VNODE_2C;
	WRITE(":");
	inter_tree_node *U = InterTree__third_child(P);
	if (Inode__isnt(U, VAL_IST))
	Vanilla__node(gen, U);
	WRITE(") {\n"); INDENT; VNODE_4C;
	OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 609 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case OBJECTLOOP_BIP:    
{
#line 673 "inter/final-module/Chapter 4/Inform 6 Code.w"
	int in_flag = FALSE;
	inter_tree_node *U = InterTree__third_child(P);
	if ((Inode__is(U, INV_IST)) &&
		(InvInstruction__method(U) == PRIMITIVE_INVMETH)) {
		inter_symbol *prim = InvInstruction__primitive(U);
		if ((prim) && (Primitives__to_BIP(I, prim) == IN_BIP)) in_flag = TRUE;
	}

	WRITE("objectloop ");
	if (in_flag == FALSE) {
		WRITE("("); VNODE_1C; WRITE(" ofclass "); VNODE_2C;
		WRITE(" && ");
	} VNODE_3C;
	if (in_flag == FALSE) {
		WRITE(")");
	}
	WRITE(" {\n"); INDENT; VNODE_4C;
	OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 610 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case OBJECTLOOPX_BIP:   
{
#line 694 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("objectloop ("); VNODE_1C; WRITE(" ofclass "); VNODE_2C;
	WRITE(") {\n"); INDENT; VNODE_3C; OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 611 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case SWITCH_BIP:        
{
#line 699 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("switch ("); VNODE_1C;
	WRITE(") {\n"); INDENT; VNODE_2C; OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 612 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case CASE_BIP:          
{
#line 704 "inter/final-module/Chapter 4/Inform 6 Code.w"
	VNODE_1C; WRITE(":\n"); INDENT; VNODE_2C; WRITE(";\n"); OUTDENT;
	suppress_terminal_semicolon = TRUE;

}
#line 613 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;
	case ALTERNATIVECASE_BIP: VNODE_1C; WRITE(", "); VNODE_2C; break;
	case DEFAULT_BIP:       
{
#line 708 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("default:\n"); INDENT; VNODE_1C; WRITE(";\n"); OUTDENT;
	suppress_terminal_semicolon = TRUE;

}
#line 615 "inter/final-module/Chapter 4/Inform 6 Code.w"
; break;

}
#line 288 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		
{
#line 717 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case INDIRECT0_BIP: case INDIRECT0V_BIP:
	    WRITE("("); VNODE_1C; WRITE(")()"); break;
	case INDIRECT1_BIP: case INDIRECT1V_BIP:
		WRITE("("); VNODE_1C; WRITE(")("); VNODE_2C; WRITE(")"); break;
	case INDIRECT2_BIP: case INDIRECT2V_BIP:
		WRITE("("); VNODE_1C; WRITE(")("); VNODE_2C; WRITE(","); VNODE_3C; WRITE(")");
		break;
	case INDIRECT3_BIP: case INDIRECT3V_BIP:
		WRITE("("); VNODE_1C; WRITE(")("); VNODE_2C; WRITE(","); VNODE_3C; WRITE(",");
		VNODE_4C; WRITE(")"); break;
	case INDIRECT4_BIP: case INDIRECT4V_BIP:
		WRITE("("); VNODE_1C; WRITE(")("); VNODE_2C; WRITE(","); VNODE_3C; WRITE(",");
		VNODE_4C; WRITE(","); VNODE_5C; WRITE(")"); break;
	case INDIRECT5_BIP: case INDIRECT5V_BIP:
		WRITE("("); VNODE_1C; WRITE(")("); VNODE_2C; WRITE(","); VNODE_3C; WRITE(",");
		VNODE_4C; WRITE(","); VNODE_5C; WRITE(","); VNODE_6C; WRITE(")"); break;
	case INDIRECT6_BIP: case INDIRECT6V_BIP:
		WRITE("("); VNODE_1C; WRITE(")("); VNODE_2C; WRITE(","); VNODE_3C; WRITE(",");
		VNODE_4C; WRITE(","); VNODE_5C; WRITE(","); VNODE_6C; WRITE(","); VNODE_7C; WRITE(")"); break;
	case EXTERNALCALL_BIP:	internal_error("external calls impossible in Inform 6"); break;

}
#line 289 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		
{
#line 742 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case MESSAGE0_BIP: 		WRITE("_final_message0("); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(")"); break;
	case MESSAGE1_BIP: 		WRITE("_final_message1("); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
							VNODE_3C; WRITE(")"); break;
	case MESSAGE2_BIP: 		WRITE("_final_message2("); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
							VNODE_3C; WRITE(","); VNODE_4C; WRITE(")"); break;
	case MESSAGE3_BIP: 		WRITE("_final_message3("); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
							VNODE_3C; WRITE(","); VNODE_4C; WRITE(","); VNODE_5C; WRITE(")"); break;

}
#line 290 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		
{
#line 501 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case PROPERTYEXISTS_BIP:
		I6_GEN_DATA(value_ranges_needed) = TRUE;
		I6_GEN_DATA(value_property_holders_needed) = TRUE;
		WRITE("(_final_propertyexists("); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
			VNODE_3C; WRITE("))"); break;
	case PROPERTYARRAY_BIP: WRITE("(_final_propertyarray("); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(", "); VNODE_3C; WRITE("))"); break;
	case PROPERTYLENGTH_BIP: WRITE("(_final_propertylength("); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(", "); VNODE_3C; WRITE("))"); break;
	case PROPERTYVALUE_BIP: {
		inter_tree_node *KP = InterTree__first_child(P);
		inter_tree_node *OP = InterTree__second_child(P);
		inter_tree_node *PP = InterTree__third_child(P);
		switch (I6TargetCode__pval_case(P)) {
			case I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE:
				WRITE("("); VNODE_2C;
				WRITE(" has %S", I6TargetCode__inner_name(gen, PP)); WRITE(")"); break;
			case I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY:
				I6TargetCode__eval_property_list(gen, KP, OP, PP, 0); break;
			case I6G_CAN_PROVE_IS_OBJ_PROPERTY:
				WRITE("("); VNODE_2C;
				WRITE(".%S", I6TargetCode__inner_name(gen, PP)); WRITE(")"); break;
			case I6G_CANNOT_PROVE:
				I6_GEN_DATA(value_property_holders_needed) = TRUE;
				I6TargetCode__eval_property_list(gen, KP, OP, PP, 0); break;
		}
		break;
	}

}
#line 291 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		
{
#line 755 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case PRINT_BIP:         WRITE("print "); CodeGen__lt_mode(gen, PRINTING_LTM);
							VNODE_1C; CodeGen__lt_mode(gen, REGULAR_LTM); break;
	case PRINTCHAR_BIP:     WRITE("print (char) "); VNODE_1C; break;
	case PRINTNL_BIP:       WRITE("new_line"); break;
	case PRINTOBJ_BIP:      WRITE("print (object) "); VNODE_1C; break;
	case PRINTNUMBER_BIP:   WRITE("print "); VNODE_1C; break;
	case PRINTDWORD_BIP:    WRITE("print (address) "); VNODE_1C; break;
	case PRINTSTRING_BIP:   WRITE("print (string) "); VNODE_1C; break;
	case BOX_BIP:           WRITE("box "); CodeGen__lt_mode(gen, BOX_LTM);
							VNODE_1C; CodeGen__lt_mode(gen, REGULAR_LTM); break;
	case SPACES_BIP:		WRITE("spaces "); VNODE_1C; break;
	case FONT_BIP:
		WRITE("if ("); VNODE_1C; WRITE(") { font on; } else { font off; }");
		suppress_terminal_semicolon = TRUE;
		break;
	case STYLE_BIP: {
		inter_tree_node *N = InterTree__first_child(P);
		inter_pair pair = ValInstruction__value(N);
		inter_ti style = InterValuePairs__to_number(pair);
		switch (style) {
			case 1: WRITE("style bold"); break;
			case 2: WRITE("style underline"); break;
			case 3: WRITE("style reverse"); break;
			default: WRITE("style roman");
		}
		break;
	}
	case ENABLEPRINTING_BIP:
		WRITE("#ifdef TARGET_GLULX;\n");
		WRITE("@setiosys 2 0; ! Set to use Glk\n");
		WRITE("@push 201;     ! = GG_MAINWIN_ROCK;\n");
		WRITE("@push 3;       ! = wintype_TextBuffer\n");
		WRITE("@push 0;\n");
		WRITE("@push 0;\n");
		WRITE("@push 0;\n");
		WRITE("@glk 35 5 sp;  ! glk_window_open, pushing a window ID\n");
		WRITE("@glk 47 1 0;   ! glk_set_window to that window ID\n");
		WRITE("#endif;\n");
		break;

}
#line 292 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		
{
#line 796 "inter/final-module/Chapter 4/Inform 6 Code.w"
	case MOVE_BIP:          WRITE("move "); VNODE_1C; WRITE(" to "); VNODE_2C; break;
	case REMOVE_BIP:        WRITE("remove "); VNODE_1C; break;
	case CHILD_BIP:         WRITE("child("); VNODE_1C; WRITE(")"); break;
	case CHILDREN_BIP:      WRITE("children("); VNODE_1C; WRITE(")"); break;
	case PARENT_BIP:        WRITE("parent("); VNODE_1C; WRITE(")"); break;
	case SIBLING_BIP:       WRITE("sibling("); VNODE_1C; WRITE(")"); break;
	case METACLASS_BIP:     WRITE("metaclass("); VNODE_1C; WRITE(")"); break;

}
#line 293 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
		default:
			WRITE_TO(STDERR, "Unimplemented primitive is '%S'\n",
				InterSymbol__identifier(prim_name));
			internal_error("unimplemented prim");
	}
	if (suppress_terminal_semicolon == FALSE) WRITE(";\n");
}

#line 556 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__eval_property_list(code_generation *gen, inter_tree_node *K,
	inter_tree_node *X, inter_tree_node *Y, int depth) {
	text_stream *OUT = CodeGen__current(gen);
	if (Inode__is(Y, INV_IST)) {
		if (InvInstruction__method(Y) == PRIMITIVE_INVMETH) {
			inter_symbol *prim = InvInstruction__primitive(Y);
			inter_ti ybip = Primitives__to_BIP(gen->from, prim);
			if (ybip == ALTERNATIVE_BIP) {
				if (depth == 0) { WRITE("((or_tmp_var = "); Vanilla__node(gen, X); WRITE(") && (("); }
				I6TargetCode__eval_property_list(gen, K, NULL, InterTree__first_child(Y), depth+1);
				WRITE(") || (");
				I6TargetCode__eval_property_list(gen, K, NULL, InterTree__second_child(Y), depth+1);
				if (depth == 0) { WRITE(")))"); }
				return;
			}
		}
	}
	switch (I6TargetCode__pval_case_inner(K, Y)) {
		case I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE:
			WRITE("("); if (X) Vanilla__node(gen, X); else WRITE("or_tmp_var");
			WRITE(" has %S", I6TargetCode__inner_name(gen, Y)); WRITE(")"); break;
		case I6G_CAN_PROVE_IS_OBJ_PROPERTY:
			WRITE("("); if (X) Vanilla__node(gen, X); else WRITE("or_tmp_var");
			WRITE(".%S", I6TargetCode__inner_name(gen, Y)); WRITE(")"); break;
		case I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY:
		case I6G_CANNOT_PROVE:
			WRITE("_final_propertyvalue(");
			Vanilla__node(gen, K);
			WRITE(", ");
			if (X) Vanilla__node(gen, X); else WRITE("or_tmp_var");
			WRITE(", ");
			Vanilla__node(gen, Y);
			WRITE(")"); break;
	}
}

#line 811 "inter/final-module/Chapter 4/Inform 6 Code.w"
text_stream *I6TargetCode__inner_name(code_generation *gen, inter_tree_node *prop_node) {
	inter_symbol *prop_symbol = NULL;
	if (Inode__is(prop_node, VAL_IST)) {
		inter_pair val = ValInstruction__value(prop_node);
		if (InterValuePairs__is_symbolic(val))
			prop_symbol = InterValuePairs__to_symbol_at(val, prop_node);
	}
	if ((prop_symbol) && (InterSymbol__get_flag(prop_symbol, ATTRIBUTE_MARK_ISYMF))) {
		return VanillaObjects__inner_property_name(gen, prop_symbol);
	} else if ((prop_symbol) && (Inode__is(prop_symbol->definition, PROPERTY_IST))) {
		return VanillaObjects__inner_property_name(gen, prop_symbol);
	} else {
		return NULL;
	}
}

#line 844 "inter/final-module/Chapter 4/Inform 6 Code.w"
int I6TargetCode__pval_case(inter_tree_node *P) {
	while (Inode__is(P, REFERENCE_IST)) P = InterTree__first_child(P);
	inter_tree_node *prop_node = InterTree__third_child(P);
	return I6TargetCode__pval_case_inner(InterTree__first_child(P), prop_node);
}

#line 850 "inter/final-module/Chapter 4/Inform 6 Code.w"
int I6TargetCode__pval_case_inner(inter_tree_node *kind_node, inter_tree_node *prop_node) {
	inter_symbol *kind_symbol = NULL;
	if (Inode__is(kind_node, VAL_IST)) {
		inter_pair val = ValInstruction__value(kind_node);
		if (InterValuePairs__is_symbolic(val))
			kind_symbol = InterValuePairs__to_symbol_at(val, kind_node);
	}
	if (Str__eq(InterSymbol__trans(kind_symbol), TL_IS_7405) == FALSE)
		return I6G_CANNOT_PROVE;

	inter_symbol *prop_symbol = NULL;
	if (Inode__is(prop_node, VAL_IST)) {
		inter_pair val = ValInstruction__value(prop_node);
		if (InterValuePairs__is_symbolic(val))
			prop_symbol = InterValuePairs__to_symbol_at(val, prop_node);
	}
	if ((prop_symbol) && (InterSymbol__get_flag(prop_symbol, ATTRIBUTE_MARK_ISYMF))) {
		return I6G_CAN_PROVE_IS_OBJ_ATTRIBUTE;
	} else if ((prop_symbol) && (InterSymbol__get_flag(prop_symbol, ATTRIBUTE_PROPERTY_MARK_ISYMF))) {
		return I6G_CAN_PROVE_IS_PERHAPS_UNPOSSESSED_PROPERTY;
	} else if ((prop_symbol) && (Inode__is(prop_symbol->definition, PROPERTY_IST))) {
		return I6G_CAN_PROVE_IS_OBJ_PROPERTY;
	} else {
		return I6G_CANNOT_PROVE;
	}
}

#line 891 "inter/final-module/Chapter 4/Inform 6 Code.w"
void I6TargetCode__end_generation(code_generator *gtr, code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, functions_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	
{
#line 909 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef BASICINFORMKIT;\n");
	WRITE("[ _final_propertyvalue K o p t;\n");
	WRITE("    if (K == OBJECT_TY) {\n");
	WRITE("        if (metaclass(o) == Object) {\n");
	WRITE("            t = p-->0; p = p-->1;\n");
	WRITE("            if (t == 2) { if (o has p) rtrue; rfalse; }\n");
	WRITE("            if (o provides p) return o.p;\n");
	WRITE("        }\n");
	WRITE("        rfalse;\n");
	WRITE("    } else {\n");
	WRITE("        t = value_property_holders-->K;\n");
	WRITE("        return (t.(p-->1))-->(o+COL_HSIZE);\n");
	WRITE("    }\n");
	WRITE("];\n");
	WRITE("#endif;\n");

}
#line 894 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	
{
#line 928 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef BASICINFORMKIT;\n");
	WRITE("[ _final_propertyexists K o p holder;\n");
	WRITE("if (K == OBJECT_TY) {\n");
	WRITE("    if ((o) && (metaclass(o) == Object)) {\n");
	WRITE("        if ((p-->0 == 2) || (o provides p-->1)) {\n");
	WRITE("            rtrue;\n");
	WRITE("        } else {\n");
	WRITE("            rfalse;\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("        rfalse;\n");
	WRITE("    }\n");
	WRITE("} else {\n");
	WRITE("    if ((o >= 1) && (o <= value_ranges-->K)) {\n");
	WRITE("        holder = value_property_holders-->K;\n");
	WRITE("        if ((holder) && (holder provides p-->1)) {\n");
	WRITE("            rtrue;\n");
	WRITE("        } else {\n");
	WRITE("            rfalse;\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("        rfalse;\n");
	WRITE("    }\n");
	WRITE("}\n");
	WRITE("rfalse; ];\n");
	WRITE("#endif;\n");

}
#line 895 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	
{
#line 958 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef BASICINFORMKIT;\n");
	WRITE("[ _final_propertyarray K o p v t;\n");
	WRITE("    if (K ~= OBJECT_TY) return 0;\n");
	WRITE("    t = p-->0; p = p-->1;\n");
	WRITE("    if (t == 2) return 0;\n");
	WRITE("    return o.&p;\n");
	WRITE("];\n");
	WRITE("#endif;\n");

}
#line 896 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	
{
#line 970 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef BASICINFORMKIT;\n");
	WRITE("[ _final_propertylength K o p v t;\n");
	WRITE("    if (K ~= OBJECT_TY) return 0;\n");
	WRITE("    t = p-->0; p = p-->1;\n");
	WRITE("    if (t == 2) return 0;\n");
	WRITE("    return o.#p;\n");
	WRITE("];\n");
	WRITE("#endif;\n");

}
#line 897 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	
{
#line 983 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef BASICINFORMKIT;\n");
	WRITE("[ _final_store_property K o p v t;\n");
	WRITE("    if (K == OBJECT_TY) {\n");
	WRITE("        if (metaclass(o) == Object) {\n");
	WRITE("            t = p-->0; p = p-->1;\n");
	WRITE("            if (t == 2) {\n");
	WRITE("                if (v) give o p; else give o ~p;\n");
	WRITE("            } else if (o provides p) {\n");
	WRITE("                o.p = v;\n");
	WRITE("            }\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("        ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) = v;\n");
	WRITE("    }\n");
	WRITE("];\n");
	WRITE("[ _final_preinc_property K o p t;\n");
	WRITE("    if (K == OBJECT_TY) {\n");
	WRITE("        if (metaclass(o) == Object) {\n");
	WRITE("            t = p-->0; p = p-->1;\n");
	WRITE("            if (t == 2) {\n");
	WRITE("                if (o has p) { give o ~p; rfalse; } give o p; rtrue;\n");
	WRITE("            } else if (o provides p) {\n");
	WRITE("                return ++(o.p);\n");
	WRITE("            }\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("       return ++(((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE));\n");
	WRITE("    }\n");
	WRITE("    return 0;\n");
	WRITE("];\n");
	WRITE("[ _final_predec_property K o p t;\n");
	WRITE("    if (K == OBJECT_TY) {\n");
	WRITE("        if (metaclass(o) == Object) {\n");
	WRITE("            t = p-->0; p = p-->1;\n");
	WRITE("            if (t == 2) {\n");
	WRITE("                if (o has p) { give o ~p; rfalse; } give o p; rtrue;\n");
	WRITE("            } else if (o provides p) {\n");
	WRITE("                return --(o.p);\n");
	WRITE("            }\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("       return --(((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE));\n");
	WRITE("    }\n");
	WRITE("    return 0;\n");
	WRITE("];\n");
	WRITE("[ _final_postinc_property K o p t;\n");
	WRITE("    if (K == OBJECT_TY) {\n");
	WRITE("        if (metaclass(o) == Object) {\n");
	WRITE("            t = p-->0; p = p-->1;\n");
	WRITE("            if (t == 2) {\n");
	WRITE("                if (o has p) { give o ~p; rtrue; } give o p; rfalse;\n");
	WRITE("            } else if (o provides p) {\n");
	WRITE("                return (o.p)++;\n");
	WRITE("            }\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("       return (((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE))++;\n");
	WRITE("    }\n");
	WRITE("    return 0;\n");
	WRITE("];\n");
	WRITE("[ _final_postdec_property K o p t;\n");
	WRITE("    if (K == OBJECT_TY) {\n");
	WRITE("        if (metaclass(o) == Object) {\n");
	WRITE("            t = p-->0; p = p-->1;\n");
	WRITE("            if (t == 2) {\n");
	WRITE("                if (o has p) { give o ~p; rtrue; } give o p; rfalse;\n");
	WRITE("            } else if (o provides p) {\n");
	WRITE("                return (o.p)--;\n");
	WRITE("            }\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("       return (((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE))--;\n");
	WRITE("    }\n");
	WRITE("    return 0;\n");
	WRITE("];\n");
	WRITE("[ _final_setbit_property K o p v t;\n");
	WRITE("    if (K == OBJECT_TY) {\n");
	WRITE("        if (metaclass(o) == Object) {\n");
	WRITE("            t = p-->0; p = p-->1;\n");
	WRITE("            if (t == 2) {\n");
	WRITE("                if (v & 1) give o p;\n");
	WRITE("            } else if (o provides p) {\n");
	WRITE("                o.p = o.p | v;\n");
	WRITE("            }\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("        ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) =\n");
	WRITE("            ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) | v;\n");
	WRITE("    }\n");
	WRITE("];\n");
	WRITE("[ _final_clearbit_property K o p v t;\n");
	WRITE("    if (K == OBJECT_TY) {\n");
	WRITE("        if (metaclass(o) == Object) {\n");
	WRITE("            t = p-->0; p = p-->1;\n");
	WRITE("            if (t == 2) {\n");
	WRITE("                if (v & 1) give o ~p;\n");
	WRITE("            } else if (o provides p) {\n");
	WRITE("                o.p = o.p & ~v;\n");
	WRITE("            }\n");
	WRITE("        }\n");
	WRITE("    } else {\n");
	WRITE("        ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) =\n");
	WRITE("            ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) & ~v;\n");
	WRITE("    }\n");
	WRITE("];\n");
	WRITE("#endif;\n");

}
#line 898 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	
{
#line 1095 "inter/final-module/Chapter 4/Inform 6 Code.w"
	WRITE("#ifdef BASICINFORMKIT;\n");
	WRITE("[ _final_message0 o p q x a rv;\n");
	WRITE("    if (p-->0 == 2) return 0;\n");
	WRITE("    q = p-->1; return o.q();\n");
	WRITE("];\n");
	WRITE("[ _final_message1 o p v1 q x a rv;\n");
	WRITE("    if (p-->0 == 2) return 0;\n");
	WRITE("    q = p-->1; return o.q(v1);\n");
	WRITE("];\n");
	WRITE("[ _final_message2 o p v1 v2 q x a rv;\n");
	WRITE("    if (p-->0 == 2) return 0;\n");
	WRITE("    q = p-->1; return o.q(v1, v2);\n");
	WRITE("];\n");
	WRITE("[ _final_message3 o p v1 v2 v3 q x a rv;\n");
	WRITE("    if (p-->0 == 2) return 0;\n");
	WRITE("    q = p-->1; return o.q(v1, v2, v3);\n");
	WRITE("];\n");
	WRITE("#endif;\n");

}
#line 899 "inter/final-module/Chapter 4/Inform 6 Code.w"
;
	CodeGen__deselect(gen, saved);
}

#line 9 "inter/final-module/Chapter 5/Final C.w"
void CTarget__create_generator(void) {
	code_generator *C_generator = Generators__new(TL_IS_7406);

	METHOD_ADD(C_generator, BEGIN_GENERATION_MTID, CTarget__begin_generation);
	METHOD_ADD(C_generator, END_GENERATION_MTID, CTarget__end_generation);

	CProgramControl__initialise(C_generator);
	CNamespace__initialise(C_generator);
	CMemoryModel__initialise(C_generator);
	CFunctionModel__initialise(C_generator);
	CObjectModel__initialise(C_generator);
	CLiteralsModel__initialise(C_generator);
	CGlobals__initialise(C_generator);
	CAssembly__initialise(C_generator);
	CInputOutputModel__initialise(C_generator);
}

#line 49 "inter/final-module/Chapter 5/Final C.w"
int C_target_segments[] = {
	c_header_inclusion_I7CGS,
	c_ids_and_maxima_I7CGS,
	c_function_predeclarations_I7CGS,
	c_library_inclusion_I7CGS,
	c_predeclarations_I7CGS,
	c_actions_I7CGS,
	c_quoted_text_I7CGS,
	c_constants_I7CGS,
	c_text_literals_code_I7CGS,
	c_arrays_I7CGS,
	c_function_declarations_I7CGS,
	c_verb_arrays_I7CGS,
	c_function_callers_I7CGS,
	c_memory_array_I7CGS,
	c_globals_array_I7CGS,
	c_initialiser_I7CGS,
	-1
};

#line 80 "inter/final-module/Chapter 5/Final C.w"
int C_symbols_header_segments[] = {
	c_instances_symbols_I7CGS,
	c_enum_symbols_I7CGS,
	c_kinds_symbols_I7CGS,
	c_actions_symbols_I7CGS,
	c_property_symbols_I7CGS,
	c_variable_symbols_I7CGS,
	c_function_symbols_I7CGS,
	-1
};

#line 108 "inter/final-module/Chapter 5/Final C.w"
void CTarget__initialise_data(code_generation *gen) {
	C_GEN_DATA(compile_main) = TRUE;
	C_GEN_DATA(compile_symbols) = FALSE;
	C_GEN_DATA(symbols_header_identifiers) = Dictionaries__new(1024, TRUE);
	CMemoryModel__initialise_data(gen);
	CFunctionModel__initialise_data(gen);
	CObjectModel__initialise_data(gen);
	CLiteralsModel__initialise_data(gen);
	CGlobals__initialise_data(gen);
	CAssembly__initialise_data(gen);
	CInputOutputModel__initialise_data(gen);
}

#line 126 "inter/final-module/Chapter 5/Final C.w"
int CTarget__begin_generation(code_generator *gtr, code_generation *gen) {
	CodeGen__create_segments(gen, CREATE(C_generation_data), C_target_segments);
	CodeGen__additional_segments(gen, C_symbols_header_segments);
	CTarget__initialise_data(gen);

	
{
#line 149 "inter/final-module/Chapter 5/Final C.w"
	linked_list *opts = TargetVMs__option_list(gen->for_VM);
	text_stream *opt;
	LOOP_OVER_LINKED_LIST(opt, text_stream, opts) {
		if (Str__eq_insensitive(opt, TL_IS_7407)) C_GEN_DATA(compile_main) = TRUE;
		else if (Str__eq_insensitive(opt, TL_IS_7408)) C_GEN_DATA(compile_main) = FALSE;
		else if (Str__eq_insensitive(opt, TL_IS_7409)) C_GEN_DATA(compile_symbols) = TRUE;
		else if (Str__eq_insensitive(opt, TL_IS_7410)) C_GEN_DATA(compile_symbols) = FALSE;
		else {
			#ifdef PROBLEMS_MODULE
			Problems__fatal("Unknown compilation format option");
			#endif
			#ifndef PROBLEMS_MODULE
			Errors__fatal("Unknown compilation format option");
			exit(1);
			#endif
		}
	}

}
#line 131 "inter/final-module/Chapter 5/Final C.w"
;
	
{
#line 168 "inter/final-module/Chapter 5/Final C.w"
	segmentation_pos saved = CodeGen__select(gen, c_header_inclusion_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	if (Architectures__debug_enabled(TargetVMs__get_architecture(gen->for_VM)))
		WRITE("#define DEBUG\n");
	WRITE("#include \"inform7_clib.h\"\n");
	if (C_GEN_DATA(compile_main))
		WRITE("int main(int argc, char **argv) { return i7_default_main(argc, argv); }\n");
	WRITE("#pragma clang diagnostic push\n");
	WRITE("#pragma clang diagnostic ignored \"-Wunused-value\"\n");
	WRITE("#pragma clang diagnostic ignored \"-Wparentheses-equality\"\n");
	CodeGen__deselect(gen, saved);

}
#line 132 "inter/final-module/Chapter 5/Final C.w"
;
	
{
#line 181 "inter/final-module/Chapter 5/Final C.w"
	segmentation_pos saved = CodeGen__select(gen, c_library_inclusion_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#include \"inform7_clib.c\"\n");
	CodeGen__deselect(gen, saved);

}
#line 133 "inter/final-module/Chapter 5/Final C.w"
;
	
{
#line 187 "inter/final-module/Chapter 5/Final C.w"
	if (gen->dictionary_resolution < 0) {
		segmentation_pos saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
		text_stream *OUT = CodeGen__current(gen);
		WRITE("#define ");
		CNamespace__mangle(gtr, OUT, TL_IS_7411);
		WRITE(" 9\n");
		CodeGen__deselect(gen, saved);
	}

}
#line 134 "inter/final-module/Chapter 5/Final C.w"
;

	CNamespace__fix_locals(gen);
	CMemoryModel__begin(gen);
	CFunctionModel__begin(gen);
	CObjectModel__begin(gen);
	CLiteralsModel__begin(gen);
	CGlobals__begin(gen);
	CAssembly__begin(gen);
	CInputOutputModel__begin(gen);

	return FALSE;
}

#line 201 "inter/final-module/Chapter 5/Final C.w"
int CTarget__end_generation(code_generator *gtr, code_generation *gen) {
	
{
#line 221 "inter/final-module/Chapter 5/Final C.w"
	if (gen->defines_random == FALSE) {
		segmentation_pos saved = CodeGen__select(gen, c_header_inclusion_I7CGS);
		text_stream *OUT = CodeGen__current(gen);
		WRITE("i7word_t i7_fn_random(i7process_t *proc, i7word_t x) {\n");
		WRITE("    i7word_t r; i7_opcode_random(proc, x, &r); return r+1;\n");
		WRITE("}\n");
		CodeGen__deselect(gen, saved);
	}

}
#line 202 "inter/final-module/Chapter 5/Final C.w"
;

	VanillaIF__compile_dictionary_table(gen);
	VanillaIF__compile_verb_table(gen);
	VanillaIF__compile_actions_table(gen);
	CFunctionModel__end(gen);
	CObjectModel__end(gen);
	CLiteralsModel__end(gen);
	CGlobals__end(gen);
	CAssembly__end(gen);
	CInputOutputModel__end(gen);
	CMemoryModel__end(gen); 
	
{
#line 231 "inter/final-module/Chapter 5/Final C.w"
	segmentation_pos saved = CodeGen__select(gen, c_initialiser_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#pragma clang diagnostic pop\n");
	CodeGen__deselect(gen, saved);

}
#line 214 "inter/final-module/Chapter 5/Final C.w"
;
	filename *F = gen->to_file;
	if ((F) && (C_GEN_DATA(compile_symbols))) 
{
#line 237 "inter/final-module/Chapter 5/Final C.w"
	filename *G = Filenames__in(Filenames__up(F), TL_IS_7412);
	text_stream HF;
	if (STREAM_OPEN_TO_FILE(&HF, G, ISO_ENC) == FALSE) {
		#ifdef PROBLEMS_MODULE
		Problems__fatal_on_file("Can't open output file", G);
		#endif
		#ifndef PROBLEMS_MODULE
		Errors__fatal_with_file("Can't open output file", G);
		exit(1);
		#endif
	}
	WRITE_TO(&HF, "/* Symbols derived mechanically from Inform 7 source: do not edit */\n\n");
	WRITE_TO(&HF, "/* (1) Instance IDs */\n\n");
	CodeGen__write_segment(&HF, gen->segmentation.segments[c_instances_symbols_I7CGS]);
	WRITE_TO(&HF, "\n/* (2) Values of enumerated kinds */\n\n");
	CodeGen__write_segment(&HF, gen->segmentation.segments[c_enum_symbols_I7CGS]);
	WRITE_TO(&HF, "\n/* (3) Kind IDs */\n\n");
	CodeGen__write_segment(&HF, gen->segmentation.segments[c_kinds_symbols_I7CGS]);
	WRITE_TO(&HF, "\n/* (4) Action IDs */\n\n");
	CodeGen__write_segment(&HF, gen->segmentation.segments[c_actions_symbols_I7CGS]);
	WRITE_TO(&HF, "\n/* (5) Property IDs */\n\n");
	CodeGen__write_segment(&HF, gen->segmentation.segments[c_property_symbols_I7CGS]);
	WRITE_TO(&HF, "\n/* (6) Variable IDs */\n\n");
	CodeGen__write_segment(&HF, gen->segmentation.segments[c_variable_symbols_I7CGS]);
	WRITE_TO(&HF, "\n/* (7) Function IDs */\n\n");
	CodeGen__write_segment(&HF, gen->segmentation.segments[c_function_symbols_I7CGS]);
	STREAM_CLOSE(&HF);

}
#line 216 "inter/final-module/Chapter 5/Final C.w"
;
	return FALSE;
}

#line 269 "inter/final-module/Chapter 5/Final C.w"
text_stream *CTarget__symbols_header_identifier(code_generation *gen,
	text_stream *prefix, text_stream *raw) {
	dictionary *D = C_GEN_DATA(symbols_header_identifiers);
	text_stream *key = Str__new();
	WRITE_TO(key, "i7_%S_", prefix);
	LOOP_THROUGH_TEXT(pos, raw)
		if (Characters__isalnum(Str__get(pos)))
			PUT_TO(key, Str__get(pos));
		else
			PUT_TO(key, '_');
	text_stream *dv = Dictionaries__get_text(D, key);
	if (dv) {
		TEMPORARY_TEXT(keyx)
		int n = 2;
		while (TRUE) {
			Str__clear(keyx);
			WRITE_TO(keyx, "%S_%d", key, n);
			if (Dictionaries__get_text(D, keyx) == NULL) break;
			n++;
		}
		DISCARD_TEXT(keyx)
		WRITE_TO(key, "_%d", n);
	}
	Dictionaries__create_text(D, key);
	return key;
}

#line 6 "inter/final-module/Chapter 5/C Namespace.w"
void CNamespace__initialise(code_generator *gtr) {
	METHOD_ADD(gtr, MANGLE_IDENTIFIER_MTID, CNamespace__mangle);
	METHOD_ADD(gtr, DECLARE_CONSTANT_MTID, CNamespace__declare_constant);
}

#line 37 "inter/final-module/Chapter 5/C Namespace.w"
void CNamespace__mangle(code_generator *gtr, OUTPUT_STREAM, text_stream *identifier) {
	if (Str__get_first_char(identifier) == '#') {
		WRITE("i7_ss_");
		LOOP_THROUGH_TEXT(pos, identifier)
			if ((Str__get(pos) != '#') && (Str__get(pos) != '$'))
				PUT(Str__get(pos));
	} else WRITE("i7_mgl_%S", identifier);
}

#line 46 "inter/final-module/Chapter 5/C Namespace.w"
void CNamespace__mangle_with(code_generator *gtr, OUTPUT_STREAM, text_stream *identifier,
	text_stream *modifier) {
	WRITE("i7_%S_%S", modifier, identifier);
}

#line 61 "inter/final-module/Chapter 5/C Namespace.w"
void CNamespace__mangle_opcode(OUTPUT_STREAM, text_stream *opcode) {
	WRITE("i7_opcode_");
	LOOP_THROUGH_TEXT(pos, opcode)
		if (Str__get(pos) != '@')
			PUT(Str__get(pos));
}

#line 75 "inter/final-module/Chapter 5/C Namespace.w"
void CNamespace__mangle_variable(OUTPUT_STREAM, text_stream *var) {
	WRITE("i7_var_%S", var);
}

#line 121 "inter/final-module/Chapter 5/C Namespace.w"
void CNamespace__fix_locals(code_generation *gen) {
	InterTree__traverse(gen->from, CNamespace__sweep_for_locals, gen, NULL, LOCAL_IST);
}

#line 125 "inter/final-module/Chapter 5/C Namespace.w"
void CNamespace__sweep_for_locals(inter_tree *I, inter_tree_node *P, void *state) {
	inter_symbol *var_name = LocalInstruction__variable(P);
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "local_%S", InterSymbol__identifier(var_name));
	InterSymbol__set_translate(var_name, T);
	DISCARD_TEXT(T)
}

#line 140 "inter/final-module/Chapter 5/C Namespace.w"
void CNamespace__declare_constant(code_generator *gtr, code_generation *gen,
	inter_symbol *const_s, int form, text_stream *val) {
	text_stream *name = InterSymbol__trans(const_s);
	int seg = c_constants_I7CGS;
	if (Str__eq(name, TL_IS_7413)) seg = c_ids_and_maxima_I7CGS;
	if (Str__eq(name, TL_IS_7414)) seg = c_ids_and_maxima_I7CGS;
	if (Str__eq(name, TL_IS_7415)) seg = c_ids_and_maxima_I7CGS;
	if (Str__eq(name, TL_IS_7416)) seg = c_ids_and_maxima_I7CGS;
	segmentation_pos saved = CodeGen__select_layered(gen, seg,
		ConstantInstruction__constant_depth(const_s));
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define ");
	CNamespace__mangle(gtr, OUT, name);
	WRITE(" ");
	VanillaConstants__definition_value(gen, form, const_s, val);
	WRITE("\n");
	CodeGen__deselect(gen, saved);
}

#line 38 "inter/final-module/Chapter 5/C References.w"
int CReferences__invoke_primitive(code_generation *gen, inter_ti bip, inter_tree_node *P) {
	text_stream *OUT = CodeGen__current(gen);
	text_stream *store_form = NULL;
	switch (bip) {
		case STORE_BIP:			store_form = TL_IS_7417; break;
		case PREINCREMENT_BIP:	store_form = TL_IS_7418; break;
		case POSTINCREMENT_BIP:	store_form = TL_IS_7419; break;
		case PREDECREMENT_BIP:	store_form = TL_IS_7420; break;
		case POSTDECREMENT_BIP:	store_form = TL_IS_7421; break;
		case SETBIT_BIP:		store_form = TL_IS_7422; break;
		case CLEARBIT_BIP:		store_form = TL_IS_7423; break;
		default: return NOT_APPLICABLE;
	}
	if (store_form) 
{
#line 67 "inter/final-module/Chapter 5/C References.w"
	inter_tree_node *ref = InterTree__first_child(P);
	inter_tree_node *storage_ref = InterTree__first_child(P);
	if (storage_ref->W.instruction[0] == REFERENCE_IST)
		storage_ref = InterTree__first_child(storage_ref);
	int val_supplied = FALSE;
	if ((bip == STORE_BIP) || (bip == SETBIT_BIP) || (bip == CLEARBIT_BIP)) val_supplied = TRUE;
	if (ReferenceInstruction__node_is_ref_to(gen->from, ref, LOOKUP_BIP))
		
{
#line 83 "inter/final-module/Chapter 5/C References.w"
	WRITE("(");
	WRITE("i7_change_word(proc, ");
		Vanilla__node(gen, InterTree__first_child(storage_ref)); WRITE(", ");
		Vanilla__node(gen, InterTree__second_child(storage_ref)); WRITE(", ");
	if (val_supplied) { VNODE_2C; } else { WRITE("0"); }
	WRITE(", %S", store_form);
	WRITE("))");

}
#line 74 "inter/final-module/Chapter 5/C References.w"

	else if (ReferenceInstruction__node_is_ref_to(gen->from, ref, LOOKUPBYTE_BIP))
		
{
#line 92 "inter/final-module/Chapter 5/C References.w"
	WRITE("(");
	WRITE("i7_change_byte(proc, ");
		Vanilla__node(gen, InterTree__first_child(storage_ref)); WRITE(" + ");
		Vanilla__node(gen, InterTree__second_child(storage_ref)); WRITE(", ");
	if (val_supplied) { VNODE_2C; } else { WRITE("0"); }
	WRITE(", %S", store_form);
	WRITE("))");

}
#line 76 "inter/final-module/Chapter 5/C References.w"

	else if (ReferenceInstruction__node_is_ref_to(gen->from, ref, PROPERTYVALUE_BIP))
		
{
#line 101 "inter/final-module/Chapter 5/C References.w"
	WRITE("(");
	WRITE("i7_change_gprop_value(proc, ");
		Vanilla__node(gen, InterTree__first_child(storage_ref)); WRITE(", ");
		Vanilla__node(gen, InterTree__second_child(storage_ref)); WRITE(", ");
		Vanilla__node(gen, InterTree__third_child(storage_ref)); WRITE(", ");
	if (val_supplied) { VNODE_2C; } else { WRITE("0"); }
	WRITE(", %S", store_form);
	WRITE("))");

}
#line 78 "inter/final-module/Chapter 5/C References.w"

	else
		
{
#line 111 "inter/final-module/Chapter 5/C References.w"
	switch (bip) {
		case PREINCREMENT_BIP:	WRITE("++("); VNODE_1C; WRITE(")"); break;
		case POSTINCREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")++"); break;
		case PREDECREMENT_BIP:	WRITE("--("); VNODE_1C; WRITE(")"); break;
		case POSTDECREMENT_BIP:	WRITE("("); VNODE_1C; WRITE(")--"); break;
		case STORE_BIP:			WRITE("("); VNODE_1C; WRITE(" = "); VNODE_2C; WRITE(")"); break;
		case SETBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" | "); VNODE_2C; break;
		case CLEARBIT_BIP:		VNODE_1C; WRITE(" = "); VNODE_1C; WRITE(" &~ ("); VNODE_2C; WRITE(")"); break;
	}

}
#line 80 "inter/final-module/Chapter 5/C References.w"
;

}
#line 51 "inter/final-module/Chapter 5/C References.w"
;
	return FALSE;
}

#line 6 "inter/final-module/Chapter 5/C Global Variables.w"
void CGlobals__initialise(code_generator *gtr) {
	METHOD_ADD(gtr, DECLARE_VARIABLES_MTID, CGlobals__declare_variables);
	METHOD_ADD(gtr, EVALUATE_VARIABLE_MTID, CGlobals__evaluate_variable);
}

#line 15 "inter/final-module/Chapter 5/C Global Variables.w"
void CGlobals__initialise_data(code_generation *gen) {
	C_GEN_DATA(vardata.no_variables) = 1;
}

#line 28 "inter/final-module/Chapter 5/C Global Variables.w"
void CGlobals__begin(code_generation *gen) {
}

#line 31 "inter/final-module/Chapter 5/C Global Variables.w"
void CGlobals__end(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define i7_no_variables %d\n", C_GEN_DATA(vardata.no_variables));
	WRITE("i7word_t i7_initial_variable_values[i7_no_variables];\n");
	CodeGen__deselect(gen, saved);
}

#line 44 "inter/final-module/Chapter 5/C Global Variables.w"
void CGlobals__declare_variables(code_generator *gtr, code_generation *gen, linked_list *L) {
	segmentation_pos saved = CodeGen__select(gen, c_globals_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("i7word_t i7_initial_variable_values[i7_no_variables] = {\n");

	
{
#line 69 "inter/final-module/Chapter 5/C Global Variables.w"
	segmentation_pos saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define ");
	CNamespace__mangle_variable(OUT, TL_IS_7424);
	WRITE(" 0\n");
	CodeGen__deselect(gen, saved);

}
#line 49 "inter/final-module/Chapter 5/C Global Variables.w"
;
	
{
#line 85 "inter/final-module/Chapter 5/C Global Variables.w"
	segmentation_pos saved = CodeGen__select(gen, c_globals_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("  0 /* self */\n");
	CodeGen__deselect(gen, saved);

}
#line 50 "inter/final-module/Chapter 5/C Global Variables.w"
;
	
{
#line 104 "inter/final-module/Chapter 5/C Global Variables.w"
	CGlobals__define_header_constant_for_variable(gen, TL_IS_7425, 0);

}
#line 51 "inter/final-module/Chapter 5/C Global Variables.w"
;

	int N = 1;
	inter_symbol *var_name;
	LOOP_OVER_LINKED_LIST(var_name, inter_symbol, L) {
		text_stream *identifier = InterSymbol__trans(var_name);
		
{
#line 77 "inter/final-module/Chapter 5/C Global Variables.w"
	segmentation_pos saved = CodeGen__select(gen, c_predeclarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define ");
	CNamespace__mangle_variable(OUT, identifier);
	WRITE(" %d\n", N);
	CodeGen__deselect(gen, saved);

}
#line 57 "inter/final-module/Chapter 5/C Global Variables.w"
;
		
{
#line 91 "inter/final-module/Chapter 5/C Global Variables.w"
	segmentation_pos saved = CodeGen__select(gen, c_globals_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE(", ");
	if (var_name->definition) {
		inter_tree_node *P = var_name->definition;
		CodeGen__pair(gen, P, VariableInstruction__value(P));
	} else {
		WRITE("0");
	}
	WRITE(" /* %S */\n", identifier);
	CodeGen__deselect(gen, saved);

}
#line 58 "inter/final-module/Chapter 5/C Global Variables.w"
;
		
{
#line 107 "inter/final-module/Chapter 5/C Global Variables.w"
	text_stream *name = Metadata__optional_textual(
		InterPackage__container(var_name->definition), TL_IS_7426);
	if (name)
		CGlobals__define_header_constant_for_variable(gen, name, N);
	else
		CGlobals__define_header_constant_for_variable(gen, identifier, N);

}
#line 59 "inter/final-module/Chapter 5/C Global Variables.w"
;
		N++;
	}
	C_GEN_DATA(vardata.no_variables) = N;

	WRITE("};\n");
	CodeGen__deselect(gen, saved);
}

#line 115 "inter/final-module/Chapter 5/C Global Variables.w"
void CGlobals__define_header_constant_for_variable(code_generation *gen, text_stream *var_name,
	int id) {
	segmentation_pos saved = CodeGen__select(gen, c_variable_symbols_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define %S %d\n", CTarget__symbols_header_identifier(gen, TL_IS_7427, var_name), id);
	CodeGen__deselect(gen, saved);
}

#line 126 "inter/final-module/Chapter 5/C Global Variables.w"
void CGlobals__evaluate_variable(code_generator *gtr, code_generation *gen,
	inter_symbol *var_name, int as_reference) {
	text_stream *OUT = CodeGen__current(gen);
	WRITE("proc->state.variables[");
	CNamespace__mangle_variable(OUT, InterSymbol__trans(var_name));
	WRITE("]");
}

#line 24 "inter/final-module/Chapter 5/C Memory Model.w"
void CMemoryModel__initialise(code_generator *gtr) {
	METHOD_ADD(gtr, WORD_TO_BYTE_MTID, CMemoryModel__word_to_byte);
	METHOD_ADD(gtr, BEGIN_ARRAY_MTID, CMemoryModel__begin_array);
	METHOD_ADD(gtr, ARRAY_ENTRY_MTID, CMemoryModel__array_entry);
	METHOD_ADD(gtr, END_ARRAY_MTID, CMemoryModel__end_array);
}

#line 37 "inter/final-module/Chapter 5/C Memory Model.w"
void CMemoryModel__initialise_data(code_generation *gen) {
	C_GEN_DATA(memdata.himem) = 0;
	C_GEN_DATA(memdata.array_name) = Str__new();
	C_GEN_DATA(memdata.entry_count) = 0;
}

#line 52 "inter/final-module/Chapter 5/C Memory Model.w"
void CMemoryModel__begin(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_memory_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("i7byte_t i7_initial_memory[] = {\n");
	for (int i=0; i<64; i++) WRITE("0, "); WRITE("/* header */\n");
	C_GEN_DATA(memdata.himem) += 64;
	CodeGen__deselect(gen, saved);
}

#line 64 "inter/final-module/Chapter 5/C Memory Model.w"
void CMemoryModel__end(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_memory_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("};\n");
	CodeGen__deselect(gen, saved);

	saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
	OUT = CodeGen__current(gen);
	WRITE("#define i7_static_himem %d\n", C_GEN_DATA(memdata.himem));
	CodeGen__deselect(gen, saved);
}

#line 81 "inter/final-module/Chapter 5/C Memory Model.w"
int CMemoryModel__begin_array(code_generator *gtr, code_generation *gen,
	text_stream *array_name, inter_symbol *array_s, inter_tree_node *P, int format,
	int zero_count, segmentation_pos *saved) {
	Str__clear(C_GEN_DATA(memdata.array_name));
	WRITE_TO(C_GEN_DATA(memdata.array_name), "%S", array_name);
	C_GEN_DATA(memdata.entry_count) = 0;
	if (ConstantInstruction__list_format(P) == CONST_LIST_FORMAT_GRAMMAR)
		
{
#line 97 "inter/final-module/Chapter 5/C Memory Model.w"
	if (saved) *saved = CodeGen__select(gen, c_verb_arrays_I7CGS);
	VanillaIF__verb_grammar(gtr, gen, array_s, P);
	return FALSE;

}
#line 88 "inter/final-module/Chapter 5/C Memory Model.w"

	else
		
{
#line 102 "inter/final-module/Chapter 5/C Memory Model.w"
	if (saved) *saved = CodeGen__select(gen, c_arrays_I7CGS);
	text_stream *format_name = TL_IS_7428;
	
{
#line 112 "inter/final-module/Chapter 5/C Memory Model.w"
	switch (format) {
		case BYTE_ARRAY_FORMAT: format_name = TL_IS_7430; break;
		case WORD_ARRAY_FORMAT: format_name = TL_IS_7431; break;
		case BUFFER_ARRAY_FORMAT: format_name = TL_IS_7432; break;
		case TABLE_ARRAY_FORMAT: format_name = TL_IS_7433; break;
	}

}
#line 104 "inter/final-module/Chapter 5/C Memory Model.w"
;
	
{
#line 128 "inter/final-module/Chapter 5/C Memory Model.w"
	segmentation_pos saved = CodeGen__select(gen, c_predeclarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define ");
	CNamespace__mangle(gtr, OUT, array_name);
	WRITE(" %d /* = position in memory of %S array %S */\n",
		C_GEN_DATA(memdata.himem), format_name, array_name);
	if (array_s)
		SymbolAnnotation__set_i(array_s, C_ARRAY_ADDRESS_IANN,
			(inter_ti) C_GEN_DATA(memdata.himem));
	CodeGen__deselect(gen, saved);

}
#line 105 "inter/final-module/Chapter 5/C Memory Model.w"
;
	if ((format == TABLE_ARRAY_FORMAT) || (format == BUFFER_ARRAY_FORMAT))
		
{
#line 144 "inter/final-module/Chapter 5/C Memory Model.w"
	TEMPORARY_TEXT(extname)
	CNamespace__mangle(gtr, extname, array_name);
	WRITE_TO(extname, "__xt");
	CMemoryModel__array_entry(gtr, gen, extname, format);
	DISCARD_TEXT(extname)

}
#line 107 "inter/final-module/Chapter 5/C Memory Model.w"
;
	for (int i=0; i<zero_count; i++) CMemoryModel__array_entry(gtr, gen, TL_IS_7429, format);
	return TRUE;

}
#line 90 "inter/final-module/Chapter 5/C Memory Model.w"
;
}

#line 153 "inter/final-module/Chapter 5/C Memory Model.w"
void CMemoryModel__array_entry(code_generator *gtr, code_generation *gen,
	text_stream *entry, int format) {
	segmentation_pos saved = CodeGen__select(gen, c_memory_array_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	if ((format == TABLE_ARRAY_FORMAT) || (format == WORD_ARRAY_FORMAT))
		
{
#line 175 "inter/final-module/Chapter 5/C Memory Model.w"
	WRITE("    I7BYTE_0(%S), I7BYTE_1(%S), I7BYTE_2(%S), I7BYTE_3(%S), /* %d */\n",
		entry, entry, entry, entry, C_GEN_DATA(memdata.himem));
	C_GEN_DATA(memdata.himem) += 4;

}
#line 158 "inter/final-module/Chapter 5/C Memory Model.w"

	else
		
{
#line 166 "inter/final-module/Chapter 5/C Memory Model.w"
	WRITE("    (i7byte_t) %S, /* %d */\n", entry, C_GEN_DATA(memdata.himem));
	C_GEN_DATA(memdata.himem) += 1;

}
#line 160 "inter/final-module/Chapter 5/C Memory Model.w"
;
	CodeGen__deselect(gen, saved);
	C_GEN_DATA(memdata.entry_count)++;
}

#line 183 "inter/final-module/Chapter 5/C Memory Model.w"
void CMemoryModel__end_array(code_generator *gtr, code_generation *gen, int format,
	int zero_count, segmentation_pos *saved) {
	segmentation_pos x_saved = CodeGen__select(gen, c_predeclarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define ");
	CNamespace__mangle(gtr, OUT, C_GEN_DATA(memdata.array_name));
	WRITE("__xt %d\n", C_GEN_DATA(memdata.entry_count)-1);
	CodeGen__deselect(gen, x_saved);
	if (saved) CodeGen__deselect(gen, *saved);
}

#line 202 "inter/final-module/Chapter 5/C Memory Model.w"
int CMemoryModel__handle_store_by_ref(code_generation *gen, inter_tree_node *ref) {
	if (ReferenceInstruction__node_is_ref_to(gen->from, ref, LOOKUP_BIP)) return TRUE;
	if (ReferenceInstruction__node_is_ref_to(gen->from, ref, LOOKUPBYTE_BIP)) return TRUE;
	return FALSE;
}

#line 208 "inter/final-module/Chapter 5/C Memory Model.w"
int CMemoryModel__invoke_primitive(code_generation *gen, inter_ti bip, inter_tree_node *P) {
	text_stream *OUT = CodeGen__current(gen);
	switch (bip) {
		case LOOKUP_BIP:
			WRITE("i7_read_word(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(")");
			break;
		case LOOKUPBYTE_BIP:
			WRITE("i7_read_byte(proc, "); VNODE_1C; WRITE(" + "); VNODE_2C; WRITE(")");
			break;
		default:
			return NOT_APPLICABLE;
	}
	return FALSE;
}

#line 358 "inter/final-module/Chapter 5/C Memory Model.w"
void CMemoryModel__word_to_byte(code_generator *gtr, code_generation *gen,
	OUTPUT_STREAM, text_stream *val, int b) {
	WRITE("I7BYTE_%d(%S)", b, val);
}

#line 10 "inter/final-module/Chapter 5/C Assembly.w"
void CAssembly__initialise(code_generator *gtr) {
	METHOD_ADD(gtr, INVOKE_OPCODE_MTID, CAssembly__invoke_opcode);
	METHOD_ADD(gtr, ASSEMBLY_MARKER_MTID, CAssembly__assembly_marker);
}

#line 19 "inter/final-module/Chapter 5/C Assembly.w"
void CAssembly__initialise_data(code_generation *gen) {
	C_GEN_DATA(asmdata.opcodes_used) = NULL;
}

#line 23 "inter/final-module/Chapter 5/C Assembly.w"
void CAssembly__begin(code_generation *gen) {
	CAssembly__initialise_data(gen);
}

#line 27 "inter/final-module/Chapter 5/C Assembly.w"
void CAssembly__end(code_generation *gen) {
}

#line 123 "inter/final-module/Chapter 5/C Assembly.w"
C_supported_opcode *CAssembly__new_opcode(code_generation *gen, text_stream *name,
	int s1, int s2, int va) {
	C_supported_opcode *opc = CREATE(C_supported_opcode);
	opc->speculative = FALSE;
	opc->name = Str__duplicate(name);
	for (int i=0; i<MAX_OPERANDS_IN_INTER_ASSEMBLY; i++) opc->store_this_operand[i] = FALSE;
	if (s1 >= 1) opc->store_this_operand[s1] = TRUE;
	if (s2 >= 1) opc->store_this_operand[s2] = TRUE;
	opc->vararg_operand = va;
	Dictionaries__create(C_GEN_DATA(asmdata.opcodes_used), name);
	Dictionaries__write_value(C_GEN_DATA(asmdata.opcodes_used), name, opc);
	return opc;
}

#line 144 "inter/final-module/Chapter 5/C Assembly.w"
C_supported_opcode *CAssembly__find_opcode(code_generation *gen, text_stream *name,
	int operand_count) {
	if (C_GEN_DATA(asmdata.opcodes_used) == NULL) {
		C_GEN_DATA(asmdata.opcodes_used) = Dictionaries__new(256, FALSE);
		
{
#line 160 "inter/final-module/Chapter 5/C Assembly.w"
	CAssembly__new_opcode(gen, TL_IS_7434,             2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7435,              3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7436,            3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7437,           3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7438,           3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7439,             2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7440,             2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7441,     8, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7442,             3, -1,  2);
	CAssembly__new_opcode(gen, TL_IS_7443,             2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7444,             2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7445,              2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7446,              3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7447,              2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7448,             3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7449,             3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7450,            2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7451,             3,  4, -1);
	CAssembly__new_opcode(gen, TL_IS_7452,             3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7453,             3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7454,          2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7455,          2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7456,          3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7457,              3, -1,  2);
	CAssembly__new_opcode(gen, TL_IS_7458,          1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7459,             -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7460,            -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7461,            -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7462,            -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7463,          -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7464,          -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7465,            -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7466,             -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7467,              -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7468,              2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7469,          -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7470,           -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7471,           -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7472,           -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7473,              3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7474,              3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7475,              2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7476,             -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7477,           2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7478,              3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7479,            -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7480,           2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7481,         -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7482,          2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7483,      1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7484,          -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7485,             2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7486,         1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7487,        -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7488,       -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7489,           3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7490,              2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7491,             2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7492,      -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7493,       -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7494,   -1, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7495,              3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7496,              2, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7497,          3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7498,          3, -1, -1);
	CAssembly__new_opcode(gen, TL_IS_7499,           1, -1, -1);

}
#line 148 "inter/final-module/Chapter 5/C Assembly.w"
;
	}
	C_supported_opcode *opc;
	if (Dictionaries__find(C_GEN_DATA(asmdata.opcodes_used), name)) {
		opc = Dictionaries__read_value(C_GEN_DATA(asmdata.opcodes_used), name);
	} else {
		
{
#line 238 "inter/final-module/Chapter 5/C Assembly.w"
	opc = CAssembly__new_opcode(gen, name, -1, -1, -1);
	opc->speculative = TRUE;
	segmentation_pos saved = CodeGen__select(gen, c_predeclarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("void ");
	CNamespace__mangle_opcode(OUT, name);
	WRITE("(i7process_t *proc");
	for (int i=1; i<=operand_count; i++) WRITE(", i7word_t v%d", i);
	WRITE(");\n");
	CodeGen__deselect(gen, saved);

}
#line 154 "inter/final-module/Chapter 5/C Assembly.w"
;
	}
	return opc;
}

#line 253 "inter/final-module/Chapter 5/C Assembly.w"
void CAssembly__invoke_opcode(code_generator *gtr, code_generation *gen,
	text_stream *opcode, int operand_count, inter_tree_node **operands,
	inter_tree_node *label, int label_sense) {
	C_supported_opcode *opc = CAssembly__find_opcode(gen, opcode, operand_count);
	text_stream *OUT = CodeGen__current(gen);
	if (label_sense != NOT_APPLICABLE) 
{
#line 268 "inter/final-module/Chapter 5/C Assembly.w"
	WRITE("if (");

}
#line 258 "inter/final-module/Chapter 5/C Assembly.w"
;
	int push_store[MAX_OPERANDS_IN_INTER_ASSEMBLY];
	for (int i=0; i<MAX_OPERANDS_IN_INTER_ASSEMBLY; i++) push_store[i] = FALSE;
	
{
#line 289 "inter/final-module/Chapter 5/C Assembly.w"
	if (Str__eq(opcode, TL_IS_7500)) {
		WRITE("return (");
	} else {
		CNamespace__mangle_opcode(OUT, opcode); WRITE("(proc");
		if (operand_count > 0) WRITE(", ");
	}
	for (int operand = 1; operand <= operand_count; operand++) {
		if (operand > 1) WRITE(", ");
		TEMPORARY_TEXT(O)
		CodeGen__select_temporary(gen, O);
		Vanilla__node(gen, operands[operand-1]);
		CodeGen__deselect_temporary(gen);
		if (opc->store_this_operand[operand]) 
{
#line 334 "inter/final-module/Chapter 5/C Assembly.w"
	if (Str__eq(O, TL_IS_7502)) {
		WRITE("&(proc->state.tmp[%d])", operand);
		push_store[operand] = TRUE;
	} else if (Str__eq(O, TL_IS_7503)) {
		WRITE("NULL");
	} else {
		WRITE("&%S", O);
	}

}
#line 301 "inter/final-module/Chapter 5/C Assembly.w"

		else 
{
#line 315 "inter/final-module/Chapter 5/C Assembly.w"
	if (Str__eq(O, TL_IS_7501)) {
		WRITE("i7_pull(proc)");
	} else {
		WRITE("%S", O);
	}

}
#line 302 "inter/final-module/Chapter 5/C Assembly.w"
;
		DISCARD_TEXT(O)
	}
	WRITE(")");

}
#line 261 "inter/final-module/Chapter 5/C Assembly.w"
;
	if (label_sense != NOT_APPLICABLE) 
{
#line 271 "inter/final-module/Chapter 5/C Assembly.w"
	if (label_sense == FALSE) WRITE(" == FALSE");
	WRITE(") goto ");
	if (label == NULL) internal_error("no branch label");
	Vanilla__node(gen, label);

}
#line 262 "inter/final-module/Chapter 5/C Assembly.w"
;
	
{
#line 346 "inter/final-module/Chapter 5/C Assembly.w"
	for (int operand = 1; operand <= operand_count; operand++)
		if (push_store[operand])
			WRITE("; i7_push(proc, proc->state.tmp[%d])", operand);

}
#line 263 "inter/final-module/Chapter 5/C Assembly.w"
;
	WRITE(";\n");
}

#line 353 "inter/final-module/Chapter 5/C Assembly.w"
void CAssembly__assembly_marker(code_generator *gtr, code_generation *gen, inter_ti marker) {
	text_stream *OUT = CodeGen__current(gen);
	switch (marker) {
		case ASM_SP_ASMMARKER: WRITE("sp"); break;
		default:
			WRITE_TO(STDERR, "Unsupported assembly marker is '%d'\n", marker);
			internal_error("unsupported assembly marker in C");
	}
}

#line 11 "inter/final-module/Chapter 5/C Arithmetic.w"
int CArithmetic__invoke_primitive(code_generation *gen, inter_ti bip, inter_tree_node *P) {
	text_stream *OUT = CodeGen__current(gen);
	switch (bip) {
		case BITWISEAND_BIP:
			WRITE("(("); VNODE_1C; WRITE(")&("); VNODE_2C; WRITE("))"); break;
		case BITWISEOR_BIP:
			WRITE("(("); VNODE_1C; WRITE(")|("); VNODE_2C; WRITE("))"); break;
		case BITWISENOT_BIP:
			WRITE("(~("); VNODE_1C; WRITE("))"); break;
		case PLUS_BIP:
			WRITE("("); VNODE_1C; WRITE(" + "); VNODE_2C; WRITE(")"); break;
		case MINUS_BIP:
			WRITE("("); VNODE_1C; WRITE(" - "); VNODE_2C; WRITE(")"); break;
		case UNARYMINUS_BIP:
			WRITE("(-("); VNODE_1C; WRITE("))"); break;
		case TIMES_BIP:
			WRITE("("); VNODE_1C; WRITE(" * "); VNODE_2C; WRITE(")"); break;
		case DIVIDE_BIP:
			if (CFunctionModel__inside_function(gen)) {
				WRITE("i7_div(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(")");
			} else {
				WRITE("("); VNODE_1C; WRITE(" / "); VNODE_2C; WRITE(")"); break;
			}
			break;
		case MODULO_BIP:
			if (CFunctionModel__inside_function(gen)) {
				WRITE("i7_mod(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(")");
			} else {
				WRITE("("); VNODE_1C; WRITE(" %% "); VNODE_2C; WRITE(")");
			}
			break;
		case SEQUENTIAL_BIP:
			WRITE("("); VNODE_1C; WRITE(","); VNODE_2C; WRITE(")"); break;
		case TERNARYSEQUENTIAL_BIP:
			WRITE("("); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
			VNODE_3C; WRITE(")"); break;
		case RANDOM_BIP:
			WRITE("i7_fn_random(proc, "); VNODE_1C; WRITE(")"); break;
		default: return NOT_APPLICABLE;
	}
	return FALSE;
}

#line 10 "inter/final-module/Chapter 5/C Program Control.w"
void CProgramControl__initialise(code_generator *gtr) {
	METHOD_ADD(gtr, INVOKE_PRIMITIVE_MTID, CProgramControl__invoke_primitive);
}

#line 14 "inter/final-module/Chapter 5/C Program Control.w"
void CProgramControl__invoke_primitive(code_generator *gtr, code_generation *gen,
	inter_symbol *prim_name, inter_tree_node *P, int void_context) {
	inter_tree *I = gen->from;
	inter_ti bip = Primitives__to_BIP(I, prim_name);

	int r = CReferences__invoke_primitive(gen, bip, P);
	if (r == NOT_APPLICABLE) r = CArithmetic__invoke_primitive(gen, bip, P);
	if (r == NOT_APPLICABLE) r = CMemoryModel__invoke_primitive(gen, bip, P);
	if (r == NOT_APPLICABLE) r = CFunctionModel__invoke_primitive(gen, bip, P);
	if (r == NOT_APPLICABLE) r = CObjectModel__invoke_primitive(gen, bip, P);
	if (r == NOT_APPLICABLE) r = CInputOutputModel__invoke_primitive(gen, bip, P);
	if (r == NOT_APPLICABLE) r = CConditions__invoke_primitive(gen, bip, P);
	if (r == NOT_APPLICABLE) r = CProgramControl__compile_control_primitive(gen, bip, P);
	if ((void_context) && (r == FALSE)) {
		text_stream *OUT = CodeGen__current(gen);
		WRITE(";\n");
	}
}

#line 37 "inter/final-module/Chapter 5/C Program Control.w"
int CProgramControl__compile_control_primitive(code_generation *gen, inter_ti bip,
	inter_tree_node *P) {
	int suppress_terminal_semicolon = FALSE;
	text_stream *OUT = CodeGen__current(gen);
	inter_tree *I = gen->from;
	switch (bip) {
		case PUSH_BIP:            WRITE("i7_push(proc, "); VNODE_1C; WRITE(")"); break;
		case PULL_BIP:            VNODE_1C; WRITE(" = i7_pull(proc)"); break;
		case IF_BIP:              
{
#line 70 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("if ("); VNODE_1C; WRITE(") {\n"); INDENT; VNODE_2C;
	OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 45 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case IFDEBUG_BIP:         
{
#line 75 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("#ifdef DEBUG\n"); INDENT; VNODE_1C; OUTDENT; WRITE("#endif\n");
	suppress_terminal_semicolon = TRUE;

}
#line 46 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case IFSTRICT_BIP:        
{
#line 79 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("#ifdef STRICT_MODE\n"); INDENT; VNODE_1C; OUTDENT; WRITE("#endif\n");
	suppress_terminal_semicolon = TRUE;

}
#line 47 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case IFELSE_BIP:          
{
#line 83 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("if ("); VNODE_1C; WRITE(") {\n"); INDENT; VNODE_2C; OUTDENT;
	WRITE("} else {\n"); INDENT; VNODE_3C; OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 48 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case BREAK_BIP:           WRITE("break"); break;
		case CONTINUE_BIP:        WRITE("continue"); break;
		case JUMP_BIP:            WRITE("goto "); VNODE_1C; break;
		case QUIT_BIP:            WRITE("i7_benign_exit(proc)"); break;
		case RESTORE_BIP:         WRITE("i7_opcode_restore(proc, 0, NULL)"); break;
		case RETURN_BIP:          WRITE("return (i7word_t) "); VNODE_1C; break;
		case WHILE_BIP:           
{
#line 88 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("while ("); VNODE_1C; WRITE(") {\n"); INDENT; VNODE_2C; OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 55 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case DO_BIP:              
{
#line 92 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("do {"); VNODE_2C; WRITE("} while (!(\n"); INDENT; VNODE_1C; OUTDENT; WRITE("))\n");

}
#line 56 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case FOR_BIP:             
{
#line 95 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("for (");
	inter_tree_node *INIT = InterTree__first_child(P);
	if (!((Inode__is(INIT, VAL_IST)) &&
		(InterValuePairs__is_number(ValInstruction__value(INIT))) &&
		(InterValuePairs__to_number(ValInstruction__value(INIT)) == 1)))
			VNODE_1C;
	WRITE(";"); VNODE_2C;
	WRITE(";");
	inter_tree_node *U = InterTree__third_child(P);
	if (Inode__isnt(U, VAL_IST))
	Vanilla__node(gen, U);
	WRITE(") {\n"); INDENT; VNODE_4C;
	OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 57 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case OBJECTLOOP_BIP:      
{
#line 111 "inter/final-module/Chapter 5/C Program Control.w"
	int in_flag = FALSE;
	inter_tree_node *U = InterTree__third_child(P);
	if ((Inode__is(U, INV_IST)) &&
		(InvInstruction__method(U) == PRIMITIVE_INVMETH)) {
		inter_symbol *prim = InvInstruction__primitive(U);
		if ((prim) && (Primitives__to_BIP(I, prim) == IN_BIP)) in_flag = TRUE;
	}

	WRITE("for ("); VNODE_1C;
	WRITE(" = 1; "); VNODE_1C;
	WRITE(" < i7_max_objects; "); VNODE_1C;
	WRITE("++) ");
	if (in_flag == FALSE) {
		WRITE("if (i7_ofclass(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(")) ");
	}
	WRITE("if (");
	VNODE_3C;
	WRITE(") {\n"); INDENT; VNODE_4C;
	OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 58 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case OBJECTLOOPX_BIP:     
{
#line 133 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("for ("); VNODE_1C;
	WRITE(" = 1; "); VNODE_1C;
	WRITE(" < i7_max_objects; "); VNODE_1C;
	WRITE("++) ");
	WRITE("if (i7_ofclass(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(")) ");
	WRITE(" {\n"); INDENT; VNODE_3C;
	OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 59 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case SWITCH_BIP:          
{
#line 143 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("switch ("); VNODE_1C;
	WRITE(") {\n"); INDENT; VNODE_2C; OUTDENT; WRITE("}\n");
	suppress_terminal_semicolon = TRUE;

}
#line 60 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case CASE_BIP:            
{
#line 163 "inter/final-module/Chapter 5/C Program Control.w"
	CProgramControl__caser(gen,  InterTree__first_child(P));
	INDENT; VNODE_2C; WRITE(";\n"); WRITE("break;\n"); OUTDENT;
	suppress_terminal_semicolon = TRUE;

}
#line 61 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case DEFAULT_BIP:         
{
#line 187 "inter/final-module/Chapter 5/C Program Control.w"
	WRITE("default:\n"); INDENT; VNODE_1C; WRITE(";\n"); WRITE("break;\n"); OUTDENT;
	suppress_terminal_semicolon = TRUE;

}
#line 62 "inter/final-module/Chapter 5/C Program Control.w"
; break;
		case ALTERNATIVECASE_BIP: internal_error("misplaced !alternativecase"); break;
		default: internal_error("unimplemented prim");
	}
	return suppress_terminal_semicolon;
}

#line 168 "inter/final-module/Chapter 5/C Program Control.w"
void CProgramControl__caser(code_generation *gen, inter_tree_node *X) {
	if (Inode__is(X, INV_IST)) {
		if (InvInstruction__method(X) == PRIMITIVE_INVMETH) {
			inter_symbol *prim = InvInstruction__primitive(X);
			inter_ti xbip = Primitives__to_BIP(gen->from, prim);
			if (xbip == ALTERNATIVECASE_BIP) {
				CProgramControl__caser(gen, InterTree__first_child(X));
				CProgramControl__caser(gen, InterTree__second_child(X));
				return;
			}
		}
	}
	text_stream *OUT = CodeGen__current(gen);
	WRITE("case ");
	Vanilla__node(gen, X);
	WRITE(": ");
}

#line 26 "inter/final-module/Chapter 5/C Conditions.w"
int CConditions__invoke_primitive(code_generation *gen, inter_ti bip, inter_tree_node *P) {
	text_stream *OUT = CodeGen__current(gen);
	switch (bip) {
		case NOT_BIP:
			WRITE("(!("); VNODE_1C; WRITE("))"); break;
		case AND_BIP:
			WRITE("(("); VNODE_1C; WRITE(") && ("); VNODE_2C; WRITE("))"); break;
		case OR_BIP:
			WRITE("(("); VNODE_1C; WRITE(") || ("); VNODE_2C; WRITE("))"); break;
		case PROPERTYEXISTS_BIP:
			C_GEN_DATA(objdata.value_ranges_needed) = TRUE;
			C_GEN_DATA(objdata.value_property_holders_needed) = TRUE;
			WRITE("(i7_provides_gprop(proc, "); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(", "); VNODE_3C; WRITE("))");
			break;
		case EQ_BIP: case NE_BIP: case GT_BIP: case GE_BIP: case LT_BIP: case LE_BIP:
		case OFCLASS_BIP: case IN_BIP: case NOTIN_BIP:
			CConditions__comparison_r(gen, bip, NULL,
				InterTree__first_child(P), InterTree__second_child(P), 0);
			break;
		case PROPERTYVALUE_BIP:
			CConditions__comparison_r(gen, bip, InterTree__first_child(P),
				InterTree__second_child(P), InterTree__third_child(P), 0);
			break;
		case ALTERNATIVE_BIP:
			internal_error("misplaced !alternative in Inter tree"); break;
		default: return NOT_APPLICABLE;
	}
	return FALSE;
}

#line 82 "inter/final-module/Chapter 5/C Conditions.w"
void CConditions__comparison_r(code_generation *gen,
	inter_ti bip, inter_tree_node *K, inter_tree_node *X, inter_tree_node *Y, int depth) {
	if (Inode__is(Y, INV_IST)) {
		if (InvInstruction__method(Y) == PRIMITIVE_INVMETH) {
			inter_symbol *prim = InvInstruction__primitive(Y);
			inter_ti ybip = Primitives__to_BIP(gen->from, prim);
			if (ybip == ALTERNATIVE_BIP) {
				text_stream *OUT = CodeGen__current(gen);
				if (depth == 0) {
					WRITE("(proc->state.tmp[0] = "); Vanilla__node(gen, X); WRITE(", (");
				}
				CConditions__comparison_r(gen, bip, K, NULL, InterTree__first_child(Y), depth+1);
				if ((bip == NE_BIP) || (bip == NOTIN_BIP)) WRITE(" && ");
				else WRITE(" || ");
				CConditions__comparison_r(gen, bip, K, NULL, InterTree__second_child(Y), depth+1);
				if (depth == 0) { WRITE("))"); }
				return;
			}
		}
	}
	text_stream *OUT = CodeGen__current(gen);
	int positive = TRUE;
	text_stream *test_fn = NULL, *test_operator = NULL;
	switch (bip) {
		case OFCLASS_BIP:	     positive = TRUE;  test_fn = TL_IS_7504; break;
		case IN_BIP:		     positive = TRUE;  test_fn = TL_IS_7505; break;
		case NOTIN_BIP:		     positive = FALSE; test_fn = TL_IS_7506; break;
		case EQ_BIP:             test_operator = TL_IS_7507; break;
		case NE_BIP:             test_operator = TL_IS_7508; break;
		case GT_BIP:             test_operator = TL_IS_7509;  break;
		case GE_BIP:             test_operator = TL_IS_7510; break;
		case LT_BIP:             test_operator = TL_IS_7511;  break;
		case LE_BIP:             test_operator = TL_IS_7512; break;
		case PROPERTYVALUE_BIP:  break;
		default:                 internal_error("unsupported condition"); break;
	}

	if (bip == PROPERTYVALUE_BIP) {
		WRITE("(i7_read_gprop_value(proc, ", test_fn);
		Vanilla__node(gen, K); WRITE(", ");
		
{
#line 142 "inter/final-module/Chapter 5/C Conditions.w"
	if (X) Vanilla__node(gen, X); else WRITE("proc->state.tmp[0]");

}
#line 122 "inter/final-module/Chapter 5/C Conditions.w"
;
		WRITE(", ");
		
{
#line 145 "inter/final-module/Chapter 5/C Conditions.w"
	Vanilla__node(gen, Y);

}
#line 124 "inter/final-module/Chapter 5/C Conditions.w"
;
		WRITE("))");
	} else if (Str__len(test_fn) > 0) {
		WRITE("(%S(proc, ", test_fn);
		
{
#line 142 "inter/final-module/Chapter 5/C Conditions.w"
	if (X) Vanilla__node(gen, X); else WRITE("proc->state.tmp[0]");

}
#line 128 "inter/final-module/Chapter 5/C Conditions.w"
;
		WRITE(", ");
		
{
#line 145 "inter/final-module/Chapter 5/C Conditions.w"
	Vanilla__node(gen, Y);

}
#line 130 "inter/final-module/Chapter 5/C Conditions.w"
;
		WRITE(")");
		if (positive == FALSE) WRITE(" == 0");
		WRITE(")");
	} else {
		WRITE("("); 
{
#line 142 "inter/final-module/Chapter 5/C Conditions.w"
	if (X) Vanilla__node(gen, X); else WRITE("proc->state.tmp[0]");

}
#line 135 "inter/final-module/Chapter 5/C Conditions.w"
;
		WRITE(" %S ", test_operator);
		
{
#line 145 "inter/final-module/Chapter 5/C Conditions.w"
	Vanilla__node(gen, Y);

}
#line 137 "inter/final-module/Chapter 5/C Conditions.w"
; WRITE(")");
	}
}

#line 11 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__initialise(code_generator *gtr) {
	METHOD_ADD(gtr, COMPILE_DICTIONARY_WORD_MTID, CLiteralsModel__compile_dictionary_word);
	METHOD_ADD(gtr, COMPILE_LITERAL_NUMBER_MTID, CLiteralsModel__compile_literal_number);
	METHOD_ADD(gtr, COMPILE_LITERAL_REAL_MTID, CLiteralsModel__compile_literal_real);
	METHOD_ADD(gtr, COMPILE_LITERAL_TEXT_MTID, CLiteralsModel__compile_literal_text);
	METHOD_ADD(gtr, COMPILE_LITERAL_SYMBOL_MTID, CLiteralsModel__compile_literal_symbol);
	METHOD_ADD(gtr, NEW_ACTION_MTID, CLiteralsModel__new_action);
}

#line 25 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__initialise_data(code_generation *gen) {
	C_GEN_DATA(litdata.text_count) = 0;
	C_GEN_DATA(litdata.texts) = NEW_LINKED_LIST(text_stream);
}

#line 30 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__begin(code_generation *gen) {
	CLiteralsModel__initialise_data(gen);
	CLiteralsModel__begin_text(gen);
}

#line 35 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__end(code_generation *gen) {
	CLiteralsModel__end_text(gen);
}

#line 45 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__compile_literal_symbol(code_generator *gtr, code_generation *gen,
	inter_symbol *aliased) {
	text_stream *OUT = CodeGen__current(gen);
	text_stream *S = InterSymbol__trans(aliased);
	Generators__mangle(gen, OUT, S);
}

#line 58 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__compile_literal_number(code_generator *gtr,
	code_generation *gen, inter_ti val, int hex_mode) {
	text_stream *OUT = CodeGen__current(gen);
	if (hex_mode) WRITE("0x%x", val);
	else WRITE("%d", val);
}

#line 70 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__compile_literal_real(code_generator *gtr,
	code_generation *gen, text_stream *textual) {
	uint32_t n = VanillaConstants__textual_real_to_uint32(textual);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("(i7word_t) 0x%08x", n);
}

#line 108 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__begin_text(code_generation *gen) {
}

#line 111 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__compile_literal_text(code_generator *gtr, code_generation *gen,
	text_stream *S, int no_special_characters) {
	text_stream *OUT = CodeGen__current(gen);
	if (gen->literal_text_mode == REGULAR_LTM) {
		WRITE("(I7VAL_STRINGS_BASE + %d)", C_GEN_DATA(litdata.text_count)++);
		text_stream *OUT = Str__new();
		
{
#line 125 "inter/final-module/Chapter 5/C Literals.w"
	WRITE("\"");
	if (no_special_characters) 
{
#line 136 "inter/final-module/Chapter 5/C Literals.w"
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		switch(c) {
			case '"': WRITE("\\\""); break;
			case '\\': WRITE("\\\\"); break;
			case '\t': WRITE(" "); break;
			case '\n': WRITE("\\n"); break;
			case NEWLINE_IN_STRING: WRITE("\\n"); break;
			default: PUT(c); break;
		}
	}

}
#line 126 "inter/final-module/Chapter 5/C Literals.w"

	else 
{
#line 153 "inter/final-module/Chapter 5/C Literals.w"
	for (int i=0; i<Str__len(S); i++) {
		inchar32_t c = Str__get_at(S, i);
		switch(c) {
			case '@': {
				if (Str__get_at(S, i+1) == '@') {
					inchar32_t cc = 0; i++;
					while (Characters__isdigit(Str__get_at(S, ++i)))
						cc = 10*cc + (Str__get_at(S, i) - '0');
					if ((cc == '\n') || (cc == '\"') || (cc == '\\')) PUT('\\');
					PUT(cc);
					i--;
				} else if (Str__get_at(S, i+1) == '{') {
					inchar32_t cc = 0; i++;
					while ((Str__get_at(S, ++i) != '}') && (Str__get_at(S, i) != 0))
						cc = 16*cc + CLiteralsModel__hex_val(Str__get_at(S, i));
					if ((cc == '\n') || (cc == '\"') || (cc == '\\')) PUT('\\');
					PUT(cc);
				} else WRITE("@");
				break;
			}
			case '~': case '"': WRITE("\\\""); break;
			case '\\': WRITE("\\\\"); break;
			case '\t': WRITE(" "); break;
			case '^': case '\n': WRITE("\\n"); break;
			case NEWLINE_IN_STRING: WRITE("\\n"); break;
			default: PUT(c); break;
		}
	}

}
#line 127 "inter/final-module/Chapter 5/C Literals.w"
;
	WRITE("\"");

}
#line 117 "inter/final-module/Chapter 5/C Literals.w"
;
		ADD_TO_LINKED_LIST(OUT, text_stream, C_GEN_DATA(litdata.texts));
	} else {
		
{
#line 125 "inter/final-module/Chapter 5/C Literals.w"
	WRITE("\"");
	if (no_special_characters) 
{
#line 136 "inter/final-module/Chapter 5/C Literals.w"
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		switch(c) {
			case '"': WRITE("\\\""); break;
			case '\\': WRITE("\\\\"); break;
			case '\t': WRITE(" "); break;
			case '\n': WRITE("\\n"); break;
			case NEWLINE_IN_STRING: WRITE("\\n"); break;
			default: PUT(c); break;
		}
	}

}
#line 126 "inter/final-module/Chapter 5/C Literals.w"

	else 
{
#line 153 "inter/final-module/Chapter 5/C Literals.w"
	for (int i=0; i<Str__len(S); i++) {
		inchar32_t c = Str__get_at(S, i);
		switch(c) {
			case '@': {
				if (Str__get_at(S, i+1) == '@') {
					inchar32_t cc = 0; i++;
					while (Characters__isdigit(Str__get_at(S, ++i)))
						cc = 10*cc + (Str__get_at(S, i) - '0');
					if ((cc == '\n') || (cc == '\"') || (cc == '\\')) PUT('\\');
					PUT(cc);
					i--;
				} else if (Str__get_at(S, i+1) == '{') {
					inchar32_t cc = 0; i++;
					while ((Str__get_at(S, ++i) != '}') && (Str__get_at(S, i) != 0))
						cc = 16*cc + CLiteralsModel__hex_val(Str__get_at(S, i));
					if ((cc == '\n') || (cc == '\"') || (cc == '\\')) PUT('\\');
					PUT(cc);
				} else WRITE("@");
				break;
			}
			case '~': case '"': WRITE("\\\""); break;
			case '\\': WRITE("\\\\"); break;
			case '\t': WRITE(" "); break;
			case '^': case '\n': WRITE("\\n"); break;
			case NEWLINE_IN_STRING: WRITE("\\n"); break;
			default: PUT(c); break;
		}
	}

}
#line 127 "inter/final-module/Chapter 5/C Literals.w"
;
	WRITE("\"");

}
#line 120 "inter/final-module/Chapter 5/C Literals.w"
;
	}
}

#line 183 "inter/final-module/Chapter 5/C Literals.w"
unsigned int CLiteralsModel__hex_val(inchar32_t c) {
	if ((c >= '0') && (c <= '9')) return c - '0';
	if ((c >= 'a') && (c <= 'f')) return c - 'a' + 10;
	if ((c >= 'A') && (c <= 'F')) return c - 'A' + 10;
	return 0;
}

#line 194 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__end_text(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_quoted_text_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define i7_mgl_Grammar__Version 2\n");
	WRITE("char *i7_texts[] = {\n");
	text_stream *T;
	LOOP_OVER_LINKED_LIST(T, text_stream, C_GEN_DATA(litdata.texts))
		WRITE("%S, ", T);
	WRITE("\"\" };\n");
	CodeGen__deselect(gen, saved);
}

#line 206 "inter/final-module/Chapter 5/C Literals.w"
int CLiteralsModel__size_of_String_area(code_generation *gen) {
	return C_GEN_DATA(litdata.text_count);
}

#line 218 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__new_action(code_generator *gtr, code_generation *gen,
	text_stream *name, int true_action, int N) {
	if (true_action) {
		segmentation_pos saved = CodeGen__select(gen, c_actions_symbols_I7CGS);
		text_stream *OUT = CodeGen__current(gen);
		WRITE("#define %S %d\n", CTarget__symbols_header_identifier(gen, TL_IS_7513, name), N);
		CodeGen__deselect(gen, saved);
	}
	TEMPORARY_TEXT(O)
	TEMPORARY_TEXT(M)
	WRITE_TO(O, "##%S", name);
	CNamespace__mangle(gtr, M, O);

	segmentation_pos saved = CodeGen__select(gen, c_actions_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define %S %d\n", M, N);
	CodeGen__deselect(gen, saved);

	DISCARD_TEXT(O)
	DISCARD_TEXT(M)
}

#line 274 "inter/final-module/Chapter 5/C Literals.w"
void CLiteralsModel__compile_dictionary_word(code_generator *gtr, code_generation *gen,
	text_stream *S, int pluralise) {
	text_stream *OUT = CodeGen__current(gen);
	vanilla_dword *dw = VanillaIF__text_to_noun_dword(gen, S, pluralise);
	CNamespace__mangle(gtr, OUT, dw->identifier);
}

#line 8 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__initialise(code_generator *gtr) {
	METHOD_ADD(gtr, PSEUDO_OBJECT_MTID, CObjectModel__pseudo_object);
	METHOD_ADD(gtr, DECLARE_INSTANCE_MTID, CObjectModel__declare_instance);
	METHOD_ADD(gtr, DECLARE_KIND_MTID, CObjectModel__declare_kind);

	METHOD_ADD(gtr, DECLARE_PROPERTY_MTID, CObjectModel__declare_property);
	METHOD_ADD(gtr, ASSIGN_PROPERTY_MTID, CObjectModel__assign_property);
	METHOD_ADD(gtr, ASSIGN_PROPERTIES_MTID, CObjectModel__assign_properties);
}

#line 37 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__initialise_data(code_generation *gen) {
	C_GEN_DATA(objdata.owner_id_count) = 1;
	C_GEN_DATA(objdata.property_id_counter) = 0;
	C_GEN_DATA(objdata.declared_properties) = Dictionaries__new(1024, FALSE);
	C_GEN_DATA(objdata.declared_owners) = NEW_LINKED_LIST(C_property_owner);
	for (int i=0; i<128; i++) C_GEN_DATA(objdata.arrow_chain)[i] = NULL;
	C_GEN_DATA(objdata.compass_instance) = NULL;
	C_GEN_DATA(objdata.value_ranges_needed) = FALSE;
	C_GEN_DATA(objdata.value_property_holders_needed) = FALSE;
	C_GEN_DATA(objdata.Class_either_or_properties_not_set) = TRUE;
}

#line 49 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__begin(code_generation *gen) {
	CObjectModel__initialise_data(gen);
	CObjectModel__declare_metaclasses(gen);
}

#line 54 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__end(code_generation *gen) {
	CObjectModel__write_i7_initialiser(gen);
	CObjectModel__write_i7_initialise_object_tree(gen);
	CObjectModel__define_object_value_regions(gen);
	CObjectModel__compile_ofclass_array(gen);
	CObjectModel__compile_gprop_functions(gen);
	segmentation_pos saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define i7_max_objects I7VAL_STRINGS_BASE\n");
	WRITE("#define i7_no_property_ids %d\n", C_GEN_DATA(objdata.property_id_counter));
	CodeGen__deselect(gen, saved);
	CObjectModel__make_enumerated_property_arrays(gen);
}

#line 93 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__define_object_value_regions(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("i7word_t i7_metaclass_of[] = {\n"); INDENT;
	WRITE("0\n");
	C_property_owner *co;
	LOOP_OVER_LINKED_LIST(co, C_property_owner, C_GEN_DATA(objdata.declared_owners)) {
		WRITE(", ");
		if (co->is_class) Generators__mangle(gen, OUT, TL_IS_7514);
		else Generators__mangle(gen, OUT, TL_IS_7515);
		WRITE("\n");
	}
	OUTDENT; WRITE(" };\n");
	int b = C_GEN_DATA(objdata.owner_id_count);
	WRITE("#define I7VAL_STRINGS_BASE %d\n", b);
	WRITE("#define I7VAL_FUNCTIONS_BASE %d\n", b + CLiteralsModel__size_of_String_area(gen));
	CodeGen__deselect(gen, saved);
}

#line 154 "inter/final-module/Chapter 5/C Object Model.w"
C_property_owner *CObjectModel__new_owner(code_generation *gen, int id, text_stream *name,
	text_stream *class_name, int is_class) {
	if (Str__len(name) == 0) internal_error("nameless property owner");
	C_property_owner *co = CREATE(C_property_owner);
	co->id = id;
	co->name = Str__duplicate(name);
	co->class = Str__duplicate(class_name);
	co->is_class = is_class;
	co->property_values = NEW_LINKED_LIST(C_pv_pair);
	co->initial_parent = NULL;
	co->initial_sibling = NULL;
	co->initial_child = NULL;
	C_GEN_DATA(objdata.current_owner) = co;
	ADD_TO_LINKED_LIST(co, C_property_owner, C_GEN_DATA(objdata.declared_owners));
	return co;
}

#line 177 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__compile_ofclass_array(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("i7word_t i7_class_of[] = { 0");
	C_property_owner *co;
	LOOP_OVER_LINKED_LIST(co, C_property_owner, C_GEN_DATA(objdata.declared_owners)) {
		WRITE(", "); Generators__mangle(gen, OUT, co->class);
	}
	WRITE(" };\n");
	CodeGen__deselect(gen, saved);
}

#line 247 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__write_i7_initialise_object_tree(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_initialiser_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("void i7_initialise_object_tree(i7process_t *proc) {\n"); INDENT;
	C_property_owner *co;
	LOOP_OVER_LINKED_LIST(co, C_property_owner, C_GEN_DATA(objdata.declared_owners)) {
		if (co->initial_parent) {
			WRITE("proc->state.object_tree_parent[");
			Generators__mangle(gen, OUT, co->name);
			WRITE("] = ");
			Generators__mangle(gen, OUT, co->initial_parent->name);
			WRITE(";\n");
		}
		if (co->initial_sibling) {
			WRITE("proc->state.object_tree_sibling[");
			Generators__mangle(gen, OUT, co->name);
			WRITE("] = ");
			Generators__mangle(gen, OUT, co->initial_sibling->name);
			WRITE(";\n");
		}
		if (co->initial_child) {
			WRITE("proc->state.object_tree_child[");
			Generators__mangle(gen, OUT, co->name);
			WRITE("] = ");
			Generators__mangle(gen, OUT, co->initial_child->name);
			WRITE(";\n");
		}
	}
	OUTDENT; WRITE("}\n");
	CodeGen__deselect(gen, saved);
}

#line 285 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__declare_metaclasses(code_generation *gen) {
	CObjectModel__new_runtime_class(gen, TL_IS_7516, NULL, TL_IS_7517);
	CObjectModel__new_runtime_class(gen, TL_IS_7518, NULL, TL_IS_7519);
	CObjectModel__new_runtime_class(gen, TL_IS_7520, NULL, TL_IS_7521);
	CObjectModel__new_runtime_class(gen, TL_IS_7522, NULL, TL_IS_7523);
}

#line 295 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__declare_kind(code_generator *gtr, code_generation *gen,
	inter_symbol *kind_s, segmentation_pos *saved) {
	if ((kind_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) ||
		(VanillaObjects__is_kind_of_object(gen, kind_s)))
		
{
#line 305 "inter/final-module/Chapter 5/C Object Model.w"
	text_stream *class_name = InterSymbol__trans(kind_s);
	text_stream *printed_name = Metadata__optional_textual(
		InterPackage__container(kind_s->definition), TL_IS_7524);
	text_stream *super_class = NULL;
	inter_symbol *super_name = TypenameInstruction__super(kind_s);
	if (super_name) super_class = InterSymbol__trans(super_name);
	if (Str__len(super_class) == 0) super_class = TL_IS_7525;
	CObjectModel__new_runtime_class(gen, class_name, printed_name, super_class);

}
#line 299 "inter/final-module/Chapter 5/C Object Model.w"

	else if (VanillaObjects__value_kind_with_properties(gen, kind_s))
		CObjectModel__vph_object(gen, kind_s);
}

#line 317 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__new_runtime_class(code_generation *gen, text_stream *class_name,
	text_stream *printed_name, text_stream *super_class) {
	int id = C_GEN_DATA(objdata.owner_id_count)++;
	segmentation_pos saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define "); Generators__mangle(gen, OUT, class_name); WRITE(" %d\n", id);
	CodeGen__deselect(gen, saved);
	if (printed_name) {
		segmentation_pos saved = CodeGen__select(gen, c_kinds_symbols_I7CGS);
		text_stream *OUT = CodeGen__current(gen);
		WRITE("#define %S %d\n", CTarget__symbols_header_identifier(gen, TL_IS_7526, printed_name), id);
		CodeGen__deselect(gen, saved);
	}
	CObjectModel__new_owner(gen, id, class_name, super_class, TRUE);
}

#line 345 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__pseudo_object(code_generator *gtr, code_generation *gen, text_stream *obj_name) {
	C_property_owner *obj = CObjectModel__new_runtime_object(gtr, gen, TL_IS_7527, obj_name, -1, FALSE);
	if (Str__eq(obj_name, TL_IS_7528)) C_GEN_DATA(objdata.compass_instance) = obj;
}

#line 354 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__vph_object(code_generation *gen, inter_symbol *kind_s) {
	TEMPORARY_TEXT(instance_name)
	CObjectModel__write_vph_identifier(gen, instance_name, kind_s);
	CObjectModel__new_runtime_object(NULL, gen, TL_IS_7529, instance_name, -1, FALSE);
	DISCARD_TEXT(instance_name)
}

#line 364 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__declare_instance(code_generator *gtr, code_generation *gen,
	inter_symbol *inst_s, inter_symbol *kind_s, int enumeration, segmentation_pos *ignored_saved) {
	text_stream *printed_name = Metadata__optional_textual(
		InterPackage__container(inst_s->definition), TL_IS_7530);
	int is_enumerative = FALSE;
	if ((kind_s == RunningPipelines__get_symbol(gen->from_step, object_kind_RPSYM)) ||
		(VanillaObjects__is_kind_of_object(gen, kind_s))) {
		
{
#line 385 "inter/final-module/Chapter 5/C Object Model.w"
	int c = VanillaObjects__spatial_depth(inst_s);
	int is_dir = TypenameInstruction__is_a(kind_s,
		RunningPipelines__get_symbol(gen->from_step, direction_kind_RPSYM));
	C_property_owner *owner = CObjectModel__new_runtime_object(gtr, gen,
		InterSymbol__trans(kind_s), InterSymbol__trans(inst_s), c, is_dir);
	enumeration = owner->id;

}
#line 371 "inter/final-module/Chapter 5/C Object Model.w"

	} else {
		is_enumerative = TRUE;
		CObjectModel__define_constant_for_enumeration(gen, kind_s, inst_s, enumeration);
	}
	int seg = (is_enumerative)?c_enum_symbols_I7CGS:c_instances_symbols_I7CGS;
	segmentation_pos saved = CodeGen__select(gen, seg);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define %S %d\n",
		CTarget__symbols_header_identifier(gen, TL_IS_7531, printed_name), enumeration);
	CodeGen__deselect(gen, saved);
}

#line 400 "inter/final-module/Chapter 5/C Object Model.w"
C_property_owner *CObjectModel__new_runtime_object(code_generator *gtr, code_generation *gen,
	text_stream *class_name, text_stream *instance_name, int acount, int is_dir) {
	int id = C_GEN_DATA(objdata.owner_id_count)++;
	segmentation_pos saved = CodeGen__select(gen, c_ids_and_maxima_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	if (Str__len(instance_name) == 0) internal_error("nameless instance");
	WRITE("#define "); Generators__mangle(gen, OUT, instance_name); WRITE(" %d\n", id);
	CodeGen__deselect(gen, saved);
	C_property_owner *this = CObjectModel__new_owner(gen, id, instance_name, class_name, FALSE);
	if (acount >= 0) 
{
#line 414 "inter/final-module/Chapter 5/C Object Model.w"
	if (acount >= MAX_C_OBJECT_TREE_DEPTH) internal_error("arrows too deep");
	C_property_owner *par = NULL;
	this->initial_parent = NULL;
	if (acount > 0) {
		par = C_GEN_DATA(objdata.arrow_chain)[acount-1];
		if (par == NULL) internal_error("arrows misaligned");
	} else if (is_dir) {
		par = C_GEN_DATA(objdata.compass_instance);
	}
	if (par) {
		if (par->initial_child == NULL) {
			par->initial_child = this;
		} else {
			C_property_owner *older = par->initial_child;
			while ((older) && (older->initial_sibling)) older = older->initial_sibling;
			older->initial_sibling = this;
		}
		this->initial_parent = par;
	}
	C_GEN_DATA(objdata.arrow_chain)[acount] = this;
	for (int i=acount+1; i<MAX_C_OBJECT_TREE_DEPTH; i++)
		C_GEN_DATA(objdata.arrow_chain)[i] = NULL;

}
#line 409 "inter/final-module/Chapter 5/C Object Model.w"
;
	return this;
}

#line 450 "inter/final-module/Chapter 5/C Object Model.w"
C_property *CObjectModel__property_by_name(code_generation *gen, text_stream *name,
	int either_or) {
	dictionary *D = C_GEN_DATA(objdata.declared_properties);
	C_property *cp;
	if (Dictionaries__find(D, name) == NULL) {
		cp = CREATE(C_property);
		cp->name = Str__duplicate(name);
		cp->either_or = either_or;
		cp->id = C_GEN_DATA(objdata.property_id_counter)++;
		Dictionaries__create(D, name);
		Dictionaries__write_value(D, name, (void *) cp);
	} else {
		cp = Dictionaries__read_value(D, name);
	}
	return cp;
}

#line 468 "inter/final-module/Chapter 5/C Object Model.w"
C_property *CObjectModel__existing_property_by_name(code_generation *gen,
	text_stream *name) {
	dictionary *D = C_GEN_DATA(objdata.declared_properties);
	if (Dictionaries__find(D, name) == NULL) internal_error("no such property");
	return Dictionaries__read_value(D, name);
}

#line 478 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__declare_property(code_generator *gtr, code_generation *gen,
	inter_symbol *prop_s, linked_list *all_forms) {
	text_stream *name = InterSymbol__trans(prop_s);
	int either_or = VanillaObjects__is_either_or_property(prop_s);
	C_property *cp = CObjectModel__property_by_name(gen, name, either_or);
	text_stream *inner_name = VanillaObjects__inner_property_name(gen, prop_s);

	
{
#line 491 "inter/final-module/Chapter 5/C Object Model.w"
	segmentation_pos saved = CodeGen__select(gen, c_predeclarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define ");
	Generators__mangle(gen, OUT, inner_name);
	WRITE(" %d\n", cp->id);
	CodeGen__deselect(gen, saved);

}
#line 485 "inter/final-module/Chapter 5/C Object Model.w"
;
	
{
#line 507 "inter/final-module/Chapter 5/C Object Model.w"
	TEMPORARY_TEXT(val)
	WRITE_TO(val, "0");
	Generators__array_entry(gen, val, WORD_ARRAY_FORMAT);
	Str__clear(val);
	Generators__mangle(gen, val, inner_name);
	Generators__array_entry(gen, val, WORD_ARRAY_FORMAT);
	DISCARD_TEXT(val)

}
#line 486 "inter/final-module/Chapter 5/C Object Model.w"
;
	
{
#line 516 "inter/final-module/Chapter 5/C Object Model.w"
	text_stream *pname = Metadata__optional_textual(
		InterPackage__container(prop_s->definition), TL_IS_7532);
	if (Str__len(pname) > 0) {
		int A = SymbolAnnotation__get_i(prop_s, C_ARRAY_ADDRESS_IANN);
		if (A > 0) {
			segmentation_pos saved = CodeGen__select(gen, c_property_symbols_I7CGS);
			text_stream *OUT = CodeGen__current(gen);
			WRITE("#define %S %d\n",
				CTarget__symbols_header_identifier(gen, TL_IS_7533, pname), A);
			CodeGen__deselect(gen, saved);
		}
	}

}
#line 487 "inter/final-module/Chapter 5/C Object Model.w"
;
}

#line 533 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__assign_property(code_generator *gtr, code_generation *gen,
	inter_symbol *prop_s, inter_pair pair, inter_tree_node *X) {

	int inline_this = FALSE;
	if (InterValuePairs__is_symbolic(pair)) {
		inter_symbol *S = InterValuePairs__to_symbol_at(pair, X);
		if (ConstantInstruction__is_inline(S)) inline_this = TRUE;
	}
	TEMPORARY_TEXT(val)
	CodeGen__select_temporary(gen, val);
	CodeGen__pair(gen, X, pair);
	CodeGen__deselect_temporary(gen);
	C_property_owner *owner = C_GEN_DATA(objdata.current_owner);
	C_property *prop = CObjectModel__existing_property_by_name(gen,
		InterSymbol__trans(prop_s));
	CObjectModel__assign_one_prop(gen, owner, prop, val, inline_this);
	DISCARD_TEXT(val)
}

#line 556 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__assign_properties(code_generator *gtr, code_generation *gen,
	inter_symbol *kind_s, inter_symbol *prop_s, text_stream *array) {
	TEMPORARY_TEXT(mgl)
	Generators__mangle(gen, mgl, array);
	C_property_owner *owner = C_GEN_DATA(objdata.current_owner);
	C_property *prop = CObjectModel__existing_property_by_name(gen,
		InterSymbol__trans(prop_s));
	CObjectModel__assign_one_prop(gen, owner, prop, mgl, FALSE);
	DISCARD_TEXT(mgl)
}

#line 577 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__assign_one_prop(code_generation *gen, C_property_owner *owner,
	C_property *prop, text_stream *val, int inline_this) {
	C_pv_pair *pair = CREATE(C_pv_pair);
	pair->prop = prop;
	pair->val = Str__duplicate(val);
	pair->inlined = inline_this;
	ADD_TO_LINKED_LIST(pair, C_pv_pair, owner->property_values);
}

#line 590 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__write_i7_initialiser(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_initialiser_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("void i7_initialiser(i7process_t *proc) {\n"); INDENT;
	WRITE("for (int id=0; id<i7_max_objects; id++) {\n"); INDENT;
	WRITE("for (int p=0; p<i7_no_property_ids; p++) {\n"); INDENT;
	WRITE("i7_properties[id].address[p] = 0;\n");
	WRITE("i7_properties[id].len[p] = 0;\n");
	OUTDENT; WRITE("}\n");
	OUTDENT; WRITE("}\n");
	C_property_owner *owner;
	LOOP_OVER_LINKED_LIST(owner, C_property_owner, C_GEN_DATA(objdata.declared_owners)) {
		C_pv_pair *vals[1024];
		for (int i=0; i<1024; i++) vals[i] = NULL;
		CObjectModel__gather_properties_into_array(gen, owner, vals);
		for (int i=0; i<1024; i++) if (vals[i]) {
			C_pv_pair *pair = vals[i];
			WRITE("i7_properties[");
			Generators__mangle(gen, OUT, owner->name);
			WRITE("].address[i7_read_word(proc, ");
			Generators__mangle(gen, OUT, pair->prop->name);
			WRITE(", 1)] = ");
			if (pair->inlined) {
				WRITE("%S;\n", pair->val);
			} else {
				WRITE("%d; // %S\n", C_GEN_DATA(memdata.himem), pair->val);
				CMemoryModel__array_entry(NULL, gen, pair->val, WORD_ARRAY_FORMAT);
			}
			WRITE("i7_properties[");
			Generators__mangle(gen, OUT, owner->name);
			WRITE("].len[i7_read_word(proc, ");
			Generators__mangle(gen, OUT, pair->prop->name);
			WRITE(", 1)] = ");
			if (pair->inlined) {
				WRITE("%S__xt + 1;\n", pair->val);
			} else {
				WRITE("1;\n");
			}
		}
	}
	OUTDENT; WRITE("}\n");
	CodeGen__deselect(gen, saved);
}

#line 634 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__gather_properties_into_array(code_generation *gen,
	C_property_owner *owner, C_pv_pair **vals) {
	C_property_owner *super = NULL;
	C_property_owner *co;
	LOOP_OVER_LINKED_LIST(co, C_property_owner, C_GEN_DATA(objdata.declared_owners)) {
		if (Str__eq(co->name,  owner->class)) { super = co; break; }
	}
	if (Str__eq(owner->name, TL_IS_7534))
		
{
#line 658 "inter/final-module/Chapter 5/C Object Model.w"
	if (C_GEN_DATA(objdata.Class_either_or_properties_not_set)) {
		C_GEN_DATA(objdata.Class_either_or_properties_not_set) = FALSE;
		C_property *prop;
		LOOP_OVER(prop, C_property)
			if (prop->either_or)
				CObjectModel__assign_one_prop(gen, owner, prop, TL_IS_7535, FALSE);
	}

}
#line 642 "inter/final-module/Chapter 5/C Object Model.w"
;
	if (super != owner) CObjectModel__gather_properties_into_array(gen, super, vals);
	C_pv_pair *pair;
	LOOP_OVER_LINKED_LIST(pair, C_pv_pair, owner->property_values) {
		vals[pair->prop->id] = pair;
	}
}

#line 669 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__define_constant_for_enumeration(code_generation *gen,
	inter_symbol *kind_s, inter_symbol *inst_s, int enumeration) {
	TEMPORARY_TEXT(val)
	WRITE_TO(val, "%d", enumeration);
	Generators__declare_constant(gen, inst_s, RAW_GDCFORM, val);
	DISCARD_TEXT(val)
}

#line 677 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__write_vph_identifier(code_generation *gen, OUTPUT_STREAM,
	inter_symbol *kind_s) {
	WRITE("VPH_%d", VanillaObjects__weak_id(kind_s));
}

#line 682 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__make_enumerated_property_arrays(code_generation *gen) {
	if (C_GEN_DATA(objdata.value_ranges_needed))
		
{
#line 693 "inter/final-module/Chapter 5/C Object Model.w"
	CMemoryModel__begin_array(NULL, gen, TL_IS_7536, NULL, NULL, WORD_ARRAY_FORMAT, -1, NULL);
	CMemoryModel__array_entry(NULL, gen, TL_IS_7537, WORD_ARRAY_FORMAT);
	inter_symbol *max_weak_id = InterSymbolsTable__URL_to_symbol(gen->from,
		TL_IS_7538);
	if (max_weak_id) {
		int M = InterSymbol__evaluate_to_int(max_weak_id);
		for (int w=1; w<M; w++) {
			int written = FALSE;
			inter_symbol *kind_s;
			LOOP_OVER_LINKED_LIST(kind_s, inter_symbol, gen->kinds_in_declaration_order) {
				if (VanillaObjects__weak_id(kind_s) == w) {
					if (VanillaObjects__value_kind_with_properties(gen, kind_s)) {
						written = TRUE;
						TEMPORARY_TEXT(N)
						WRITE_TO(N, "%d", TypenameInstruction__instance_count(kind_s));
						CMemoryModel__array_entry(NULL, gen, N, WORD_ARRAY_FORMAT);
						DISCARD_TEXT(N)
					}
				}
			}
			if (written == FALSE)
				CMemoryModel__array_entry(NULL, gen, TL_IS_7539, WORD_ARRAY_FORMAT);
		}
	}
	CMemoryModel__end_array(NULL, gen, WORD_ARRAY_FORMAT, -1, NULL);

}
#line 684 "inter/final-module/Chapter 5/C Object Model.w"
;
	if (C_GEN_DATA(objdata.value_property_holders_needed))
		
{
#line 724 "inter/final-module/Chapter 5/C Object Model.w"
	CMemoryModel__begin_array(NULL, gen, TL_IS_7540,
		NULL, NULL, WORD_ARRAY_FORMAT, -1, NULL);
	CMemoryModel__array_entry(NULL, gen, TL_IS_7541, WORD_ARRAY_FORMAT);
	inter_symbol *max_weak_id = InterSymbolsTable__URL_to_symbol(gen->from,
		TL_IS_7542);
	if (max_weak_id) {
		int M = InterSymbol__evaluate_to_int(max_weak_id);
		for (int w=1; w<M; w++) {
			int written = FALSE;
			inter_symbol *kind_s;
			LOOP_OVER_LINKED_LIST(kind_s, inter_symbol, gen->kinds_in_declaration_order) {
				if (VanillaObjects__weak_id(kind_s) == w) {
					if (VanillaObjects__value_kind_with_properties(gen, kind_s)) {
						written = TRUE;
						TEMPORARY_TEXT(N)
						CObjectModel__write_vph_identifier(gen, N, kind_s);
						TEMPORARY_TEXT(M)
						Generators__mangle(gen, M, N);
						CMemoryModel__array_entry(NULL, gen, M, WORD_ARRAY_FORMAT);
						DISCARD_TEXT(M)
						DISCARD_TEXT(N)
					}
				}
			}
			if (written == FALSE)
				CMemoryModel__array_entry(NULL, gen, TL_IS_7543, WORD_ARRAY_FORMAT);
		}
	}
	CMemoryModel__end_array(NULL, gen, WORD_ARRAY_FORMAT, -1, NULL);

}
#line 686 "inter/final-module/Chapter 5/C Object Model.w"
;
}

#line 761 "inter/final-module/Chapter 5/C Object Model.w"
int CObjectModel__invoke_primitive(code_generation *gen, inter_ti bip, inter_tree_node *P) {
	text_stream *OUT = CodeGen__current(gen);
	switch (bip) {
		case PROPERTYARRAY_BIP:
			WRITE("i7_prop_addr(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
			VNODE_3C; WRITE(")"); break;
		case PROPERTYLENGTH_BIP:
			WRITE("i7_prop_len(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
			VNODE_3C; WRITE(")"); break;
		case MOVE_BIP:
			WRITE("i7_move(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(")"); break;
		case REMOVE_BIP:
			WRITE("i7_move(proc, "); VNODE_1C; WRITE(", 0)"); break;
		case CHILD_BIP:
			WRITE("i7_child(proc, "); VNODE_1C; WRITE(")"); break;
		case CHILDREN_BIP:
			WRITE("i7_children(proc, "); VNODE_1C; WRITE(")"); break;
		case PARENT_BIP:
			WRITE("i7_parent(proc, "); VNODE_1C; WRITE(")"); break;
		case SIBLING_BIP:
			WRITE("i7_sibling(proc, "); VNODE_1C; WRITE(")"); break;
		case METACLASS_BIP:
			WRITE("i7_metaclass(proc, "); VNODE_1C; WRITE(")"); break;
		default: return NOT_APPLICABLE;
	}
	return FALSE;
}

#line 1004 "inter/final-module/Chapter 5/C Object Model.w"
void CObjectModel__compile_gprop_functions(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_function_declarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#ifdef i7_mgl_OBJECT_TY\n");
	WRITE("int i7_provides_gprop(i7process_t *proc, i7word_t K, i7word_t obj, i7word_t p) {\n");
	WRITE("    return i7_provides_gprop_inner(proc, K, obj, p, i7_mgl_OBJECT_TY,\n");
	WRITE("         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);\n");
	WRITE("}\n");
	WRITE("i7word_t i7_read_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj, i7word_t p) {\n");
	WRITE("    return i7_read_gprop_value_inner(proc, K, obj, p, i7_mgl_OBJECT_TY,\n");
	WRITE("         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);\n");
	WRITE("}\n");
	WRITE("void i7_write_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj,\n");
	WRITE("    i7word_t p, i7word_t val) {\n");
	WRITE("    i7_write_gprop_value_inner(proc, K, obj, p, val, i7_mgl_OBJECT_TY,\n");
	WRITE("         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);\n");
	WRITE("}\n");
	WRITE("void i7_change_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj,\n");
	WRITE("    i7word_t p, i7word_t val, i7word_t form) {\n");
	WRITE("    i7_change_gprop_value_inner(proc, K, obj, p, val, form, i7_mgl_OBJECT_TY,\n");
	WRITE("         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);\n");
	WRITE("}\n");
	WRITE("#endif\n");
	CodeGen__deselect(gen, saved);
}

#line 8 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__initialise(code_generator *gtr) {
	METHOD_ADD(gtr, PREDECLARE_FUNCTION_MTID, CFunctionModel__predeclare_function);
	METHOD_ADD(gtr, DECLARE_FUNCTION_MTID, CFunctionModel__declare_function);
	METHOD_ADD(gtr, PLACE_LABEL_MTID, CFunctionModel__place_label);
	METHOD_ADD(gtr, EVALUATE_LABEL_MTID, CFunctionModel__evaluate_label);
	METHOD_ADD(gtr, INVOKE_FUNCTION_MTID, CFunctionModel__invoke_function);
}

#line 21 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__initialise_data(code_generation *gen) {
	C_GEN_DATA(fndata.compiling_function) = FALSE;
	C_GEN_DATA(fndata.predeclared_external_functions) = Dictionaries__new(1024, TRUE);
}

#line 26 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__begin(code_generation *gen) {
	CFunctionModel__initialise_data(gen);
}

#line 30 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__end(code_generation *gen) {
	CFunctionModel__write_gen_call(gen);
	CFunctionModel__write_inward_calling_wrappers(gen);
}

#line 41 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__predeclare_function(code_generator *gtr, code_generation *gen,
	vanilla_function *vf) {
	segmentation_pos saved = CodeGen__select(gen, c_predeclarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	CFunctionModel__C_function_prototype(gen, OUT, vf);
	WRITE(";\n");
	CodeGen__deselect(gen, saved);
	CFunctionModel__declare_function_constant(gen, vf);
}

#line 91 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__C_function_identifier(code_generation *gen, OUTPUT_STREAM,
	vanilla_function *vf) {
	CNamespace__mangle_with(NULL, OUT, vf->identifier, TL_IS_7544);
}

#line 96 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__C_function_prototype(code_generation *gen, OUTPUT_STREAM,
	vanilla_function *vf) {
	WRITE("i7word_t ");
	CFunctionModel__C_function_identifier(gen, OUT, vf);
	WRITE("(i7process_t *proc");

	text_stream *local_name; int c = 0;
	LOOP_OVER_LINKED_LIST(local_name, text_stream, vf->locals) {
		WRITE(", i7word_t ");
		Generators__mangle(gen, OUT, local_name);
		if (++c == vf->max_arity) break;
	}
	WRITE(")");
}

#line 126 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__declare_function_constant(code_generation *gen, vanilla_function *vf) {
	segmentation_pos saved = CodeGen__select(gen, c_function_predeclarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define ");
	CNamespace__mangle(NULL, OUT, vf->identifier);
	WRITE(" (I7VAL_FUNCTIONS_BASE + %d)\n", vf->allocation_id);
	CodeGen__deselect(gen, saved);
}

#line 140 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__invoke_function(code_generator *gtr, code_generation *gen,
	inter_tree_node *P, vanilla_function *vf, int void_context) {
	text_stream *OUT = CodeGen__current(gen);
	CFunctionModel__C_function_identifier(gen, OUT, vf);
	WRITE("(proc");
	if (vf->takes_variable_arguments) 
{
#line 190 "inter/final-module/Chapter 5/C Function Model.w"
	inter_tree_node *args[MAX_VARARG_COUNT];
	int c = 0;
	LOOP_THROUGH_INTER_CHILDREN(F, P) if (c < MAX_VARARG_COUNT) args[c++] = F;
	WRITE(", (");
	for (int i=c-1; i >= 0; i--) {
		WRITE("i7_push(proc, ");
		Vanilla__node(gen, args[i]);
		WRITE("), ");
	}
	WRITE("%d)", c);
	for (int i=1; i < vf->max_arity; i++) WRITE(", 0");

}
#line 145 "inter/final-module/Chapter 5/C Function Model.w"

	else 
{
#line 154 "inter/final-module/Chapter 5/C Function Model.w"
	int c = 0;
	LOOP_THROUGH_INTER_CHILDREN(F, P) {
		WRITE(", "); Vanilla__node(gen, F);
		c++;
	}
	for (; c < vf->max_arity; c++) WRITE(", 0");

}
#line 146 "inter/final-module/Chapter 5/C Function Model.w"
;
	WRITE(")");
	if (void_context) WRITE(";\n");
}

#line 239 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__write_gen_call(code_generation *gen) {
	segmentation_pos saved = CodeGen__select(gen, c_function_callers_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("i7word_t i7_gen_call(\n");
	WRITE("i7process_t *proc, i7word_t id, i7word_t *args, int argc) {\n"); INDENT;
	WRITE("i7word_t rv = 0;\n");
	WRITE("switch (id) {\n"); INDENT;
	WRITE("case 0: rv = 0; break;\n");
	vanilla_function *vf;
	LOOP_OVER(vf, vanilla_function) {
		WRITE("case ");
		CNamespace__mangle(NULL, OUT, vf->identifier);
		WRITE(": ");
		if (vf->takes_variable_arguments) 
{
#line 271 "inter/final-module/Chapter 5/C Function Model.w"
	WRITE("for (int i=argc-1; i>=0; i--) i7_push(proc, args[i]); ");
	WRITE("rv = ");
	CFunctionModel__C_function_identifier(gen, OUT, vf);
	WRITE("(proc, argc");
	for (int i=1; i<vf->max_arity; i++) WRITE(", 0");
	WRITE(");\n");

}
#line 252 "inter/final-module/Chapter 5/C Function Model.w"

		else 
{
#line 264 "inter/final-module/Chapter 5/C Function Model.w"
	WRITE("rv = ");
	CFunctionModel__C_function_identifier(gen, OUT, vf);
	WRITE("(proc");
	for (int i=0; i<vf->max_arity; i++) WRITE(", args[%d]", i);
	WRITE(");");

}
#line 253 "inter/final-module/Chapter 5/C Function Model.w"
;
		WRITE(" break;\n");
	}
	WRITE("default: printf(\"function %%d not found\\n\", id); i7_fatal_exit(proc); break;\n");
	OUTDENT; WRITE("}\n");
	WRITE("return rv;\n");
	OUTDENT; WRITE("}\n");
	CodeGen__deselect(gen, saved);
}

#line 298 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__unsafe_C_function_identifier(code_generation *gen, OUTPUT_STREAM,
	vanilla_function *vf) {
	CNamespace__mangle_with(NULL, OUT, vf->identifier, TL_IS_7545);
}

#line 303 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__unsafe_C_function_prototype(code_generation *gen, OUTPUT_STREAM,
	vanilla_function *vf) {
	WRITE("i7word_t ");
	CFunctionModel__unsafe_C_function_identifier(gen, OUT, vf);
	WRITE("(i7process_t *proc");
	text_stream *local_name;
	LOOP_OVER_LINKED_LIST(local_name, text_stream, vf->locals) {
		WRITE(", i7word_t ");
		Generators__mangle(gen, OUT, local_name);
	}
	WRITE(")");
}

#line 317 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__declare_function(code_generator *gtr, code_generation *gen,
	vanilla_function *vf) {
	text_stream *fn_name = vf->identifier;
	segmentation_pos saved = CodeGen__select(gen, c_function_declarations_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	
{
#line 328 "inter/final-module/Chapter 5/C Function Model.w"
	if (vf->takes_variable_arguments) CFunctionModel__C_function_prototype(gen, OUT, vf);
	else CFunctionModel__unsafe_C_function_prototype(gen, OUT, vf);
	WRITE(" {\n");
	WRITE("i7_debug_stack(\"%S\");\n", fn_name);
	if (Str__eq(fn_name, TL_IS_7546)) {
		WRITE("switch (i7_mgl_local_a) {\n");
		text_stream *aname;
		LOOP_OVER_LINKED_LIST(aname, text_stream, gen->actions) {
			WRITE("case i7_ss_%S", aname);
			WRITE(": printf(\"%S\"); return 1;\n", aname);
		}
		WRITE("}\n");
	}
	C_GEN_DATA(fndata.compiling_function) = TRUE;
	Vanilla__node(gen, vf->function_body);
	C_GEN_DATA(fndata.compiling_function) = FALSE;
	WRITE("return 1;\n");
	WRITE("\n}\n\n");

}
#line 322 "inter/final-module/Chapter 5/C Function Model.w"
;
	if (vf->takes_variable_arguments == FALSE) 
{
#line 348 "inter/final-module/Chapter 5/C Function Model.w"
	CFunctionModel__C_function_prototype(gen, OUT, vf);
	WRITE(" {\n");
	WRITE("int ssp = proc->state.stack_pointer;\n");
	WRITE("i7word_t rv = ");
	CFunctionModel__unsafe_C_function_identifier(gen, OUT, vf);
	WRITE("(proc");
	int c = 0;
	text_stream *local_name;
	LOOP_OVER_LINKED_LIST(local_name, text_stream, vf->locals) {
		WRITE(", ");
		if (++c <= vf->max_arity)
			Generators__mangle(gen, OUT, local_name);
		else
			WRITE("0");
	}
	WRITE(");\n");
	WRITE("proc->state.stack_pointer = ssp;\n", vf->identifier);
	WRITE("return rv;\n");
	WRITE("\n}\n\n");

}
#line 323 "inter/final-module/Chapter 5/C Function Model.w"
;
	CodeGen__deselect(gen, saved);
}

#line 369 "inter/final-module/Chapter 5/C Function Model.w"
int CFunctionModel__inside_function(code_generation *gen) {
	if (C_GEN_DATA(fndata.compiling_function)) return TRUE;
	return FALSE;
}

#line 382 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__place_label(code_generator *gtr, code_generation *gen,
	text_stream *label_name) {
	text_stream *OUT = CodeGen__current(gen);
	LOOP_THROUGH_TEXT(pos, label_name)
		if (Str__get(pos) != '.')
			PUT(Str__get(pos));
	WRITE(": ;\n", label_name);
}

#line 400 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__evaluate_label(code_generator *gtr, code_generation *gen,
	text_stream *label_name) {
	text_stream *OUT = CodeGen__current(gen);
	LOOP_THROUGH_TEXT(pos, label_name)
		if (Str__get(pos) != '.')
			PUT(Str__get(pos));
}

#line 422 "inter/final-module/Chapter 5/C Function Model.w"
text_stream *CFunctionModel__ensure_external_function_predeclared(code_generation *gen,
	text_stream *external_identifier) {
	dictionary *D = C_GEN_DATA(fndata.predeclared_external_functions);
	text_stream *key = Str__new();
	for (int i=10; i<Str__len(external_identifier); i++)
		PUT_TO(key, Str__get_at(external_identifier, i));
	text_stream *dv = Dictionaries__get_text(D, key);
	if (dv == NULL) {
		Dictionaries__create_text(D, key);
		segmentation_pos saved = CodeGen__select(gen, c_predeclarations_I7CGS);
		text_stream *OUT = CodeGen__current(gen);
		WRITE_TO(OUT, "i7word_t %S(i7process_t *proc, i7word_t arg);\n", key);
		CodeGen__deselect(gen, saved);
	}
	return key;
}

#line 455 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__inward_C_function_identifier(code_generation *gen, OUTPUT_STREAM,
	vanilla_function *vf) {
	CNamespace__mangle_with(NULL, OUT, vf->identifier, TL_IS_7547);
}

#line 460 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__inward_C_function_prototype(code_generation *gen, OUTPUT_STREAM,
	vanilla_function *vf) {
	WRITE("i7word_t ");
	CFunctionModel__inward_C_function_identifier(gen, OUT, vf);
	WRITE("(i7process_t *proc");
	for (int i=0; i<vf->formal_arity; i++) WRITE(", i7word_t p%d", i);
	WRITE(")");
}

#line 470 "inter/final-module/Chapter 5/C Function Model.w"
void CFunctionModel__write_inward_calling_wrappers(code_generation *gen) {
	vanilla_function *vf;
	LOOP_OVER(vf, vanilla_function) {
		
{
#line 482 "inter/final-module/Chapter 5/C Function Model.w"
	segmentation_pos saved = CodeGen__select(gen, c_function_callers_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	CFunctionModel__inward_C_function_prototype(gen, OUT, vf); WRITE(" {\n"); INDENT;
	WRITE("return ");
	CFunctionModel__C_function_identifier(gen, OUT, vf);
	WRITE("(proc");
	for (int i=0; i<vf->max_arity; i++) {
		WRITE(", ");
		if (i < vf->formal_arity) WRITE("p%d", i); else WRITE("0");
	}
	WRITE(");\n");
	OUTDENT; WRITE("}\n");
	CodeGen__deselect(gen, saved);

}
#line 473 "inter/final-module/Chapter 5/C Function Model.w"
;
		
{
#line 509 "inter/final-module/Chapter 5/C Function Model.w"
	TEMPORARY_TEXT(synopsis)
	VanillaFunctions__syntax_synopsis(synopsis, vf);
	TEMPORARY_TEXT(val)
	CFunctionModel__inward_C_function_identifier(gen, val, vf);
	segmentation_pos saved = CodeGen__select(gen, c_function_symbols_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	WRITE("#define %S %S\n", CTarget__symbols_header_identifier(gen, TL_IS_7548, synopsis), val);
	CodeGen__deselect(gen, saved);
	DISCARD_TEXT(val)
	DISCARD_TEXT(synopsis)

}
#line 474 "inter/final-module/Chapter 5/C Function Model.w"
;
		
{
#line 500 "inter/final-module/Chapter 5/C Function Model.w"
	segmentation_pos saved = CodeGen__select(gen, c_function_symbols_I7CGS);
	text_stream *OUT = CodeGen__current(gen);
	CFunctionModel__inward_C_function_prototype(gen, OUT, vf); WRITE(";\n");
	CodeGen__deselect(gen, saved);

}
#line 475 "inter/final-module/Chapter 5/C Function Model.w"
;
	}
}

#line 529 "inter/final-module/Chapter 5/C Function Model.w"
int CFunctionModel__invoke_primitive(code_generation *gen, inter_ti bip, inter_tree_node *P) {
	text_stream *OUT = CodeGen__current(gen);
	switch (bip) {
		case INDIRECT0_BIP: case INDIRECT0V_BIP:
			WRITE("i7_call_0(proc, "); VNODE_1C; WRITE(")"); break;
		case INDIRECT1_BIP: case INDIRECT1V_BIP:
			WRITE("i7_call_1(proc, "); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(")"); break;
		case INDIRECT2_BIP: case INDIRECT2V_BIP:
			WRITE("i7_call_2(proc, "); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(", "); VNODE_3C; WRITE(")"); break;
		case INDIRECT3_BIP: case INDIRECT3V_BIP:
			WRITE("i7_call_3(proc, "); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(", "); VNODE_3C; WRITE(", "); VNODE_4C; WRITE(")"); break;
		case INDIRECT4_BIP: case INDIRECT4V_BIP:
			WRITE("i7_call_4(proc, "); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(", "); VNODE_3C; WRITE(", "); VNODE_4C; WRITE(", ");
			VNODE_5C; WRITE(")"); break;
		case INDIRECT5_BIP: case INDIRECT5V_BIP:
			WRITE("i7_call_5(proc, "); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(", "); VNODE_3C; WRITE(", "); VNODE_4C; WRITE(", ");
			VNODE_5C; WRITE(", "); VNODE_6C; WRITE(")"); break;
		case INDIRECT6_BIP: case INDIRECT6V_BIP:
			WRITE("i7_call_6(proc, "); VNODE_1C; WRITE(", ");
			VNODE_2C; WRITE(", "); VNODE_3C; WRITE(", "); VNODE_4C; WRITE(", ");
			VNODE_5C; WRITE(", "); VNODE_6C; WRITE(", "); VNODE_7C; WRITE(")"); break;
		case MESSAGE0_BIP:
			WRITE("i7_mcall_0(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(")"); break;
		case MESSAGE1_BIP:
			WRITE("i7_mcall_1(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
			VNODE_3C; WRITE(")"); break;
		case MESSAGE2_BIP:
			WRITE("i7_mcall_2(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
			VNODE_3C; WRITE(", "); VNODE_4C; WRITE(")"); break;
		case MESSAGE3_BIP:
			WRITE("i7_mcall_3(proc, "); VNODE_1C; WRITE(", "); VNODE_2C; WRITE(", ");
			VNODE_3C; WRITE(", "); VNODE_4C; WRITE(", "); VNODE_5C; WRITE(")"); break;
		case EXTERNALCALL_BIP:
			
{
#line 575 "inter/final-module/Chapter 5/C Function Model.w"
	inter_tree_node *N = InterTree__first_child(P);
	if (Inode__is(N, VAL_IST)) {
		inter_pair val = ValInstruction__value(N);
		if (InterValuePairs__is_text(val)) {
			text_stream *text = InterValuePairs__to_text(gen->from, val);
			WRITE("%S(proc, ",
				CFunctionModel__ensure_external_function_predeclared(gen, text));
			VNODE_2C; WRITE(")");
		} else {
			internal_error("unimplemented form of !externalcall");
		}
	} else {
		internal_error("unimplemented form of !externalcall");
	}

}
#line 567 "inter/final-module/Chapter 5/C Function Model.w"
; break;
		default:
			return NOT_APPLICABLE;
	}
	return FALSE;
}

#line 8 "inter/final-module/Chapter 5/C Input-Output Model.w"
void CInputOutputModel__initialise(code_generator *gtr) {
}

#line 11 "inter/final-module/Chapter 5/C Input-Output Model.w"
void CInputOutputModel__initialise_data(code_generation *gen) {
}

#line 14 "inter/final-module/Chapter 5/C Input-Output Model.w"
void CInputOutputModel__begin(code_generation *gen) {
}

#line 17 "inter/final-module/Chapter 5/C Input-Output Model.w"
void CInputOutputModel__end(code_generation *gen) {
}

#line 27 "inter/final-module/Chapter 5/C Input-Output Model.w"
int CInputOutputModel__invoke_primitive(code_generation *gen, inter_ti bip, inter_tree_node *P) {
	text_stream *OUT = CodeGen__current(gen);
	switch (bip) {
		case SPACES_BIP:
			WRITE("for (int j = "); VNODE_1C;
			WRITE("; j > 0; j--) i7_print_char(proc, 32);"); break;
		case FONT_BIP:
			WRITE("i7_styling(proc, 1, "); VNODE_1C; WRITE(")"); break;
		case STYLE_BIP:
			WRITE("i7_styling(proc, 2, "); VNODE_1C; WRITE(")"); break;
		case PRINT_BIP:
			WRITE("i7_print_C_string(proc, ");
			CodeGen__lt_mode(gen, PRINTING_LTM); VNODE_1C;
			CodeGen__lt_mode(gen, REGULAR_LTM); WRITE(")"); break;
		case PRINTCHAR_BIP:
			WRITE("i7_print_char(proc, "); VNODE_1C; WRITE(")"); break;
		case PRINTNL_BIP:
			WRITE("i7_print_char(proc, '\\n')"); break;
		case PRINTOBJ_BIP:
			WRITE("i7_print_object(proc, "); VNODE_1C; WRITE(")"); break;
		case PRINTNUMBER_BIP:
			WRITE("i7_print_decimal(proc, "); VNODE_1C; WRITE(")"); break;
		case PRINTSTRING_BIP:
			WRITE("i7_print_C_string(proc, i7_text_to_C_string("); VNODE_1C;
			WRITE("))"); break;
		case PRINTDWORD_BIP:
			WRITE("i7_print_dword(proc, "); VNODE_1C; WRITE(")"); break;
		case BOX_BIP:
			WRITE("i7_print_box(proc, "); CodeGen__lt_mode(gen, BOX_LTM); VNODE_1C;
			CodeGen__lt_mode(gen, REGULAR_LTM); WRITE(")"); break;
		case ENABLEPRINTING_BIP:
			WRITE("{ i7word_t window_id = 0;\n");
			WRITE("i7_opcode_setiosys(proc, 2, 0); // Set to use Glk\n");
			WRITE("i7_push(proc, 201); // = GG_MAINWIN_ROCK;\n");
			WRITE("i7_push(proc, 3); // = wintype_TextBuffer;\n");
			WRITE("i7_push(proc, 0);\n");
			WRITE("i7_push(proc, 0);\n");
			WRITE("i7_push(proc, 0);\n");
			WRITE("i7_opcode_glk(proc, 35, 5, &window_id); // glk_window_open, pushing a window ID\n");
			WRITE("i7_push(proc, window_id);\n");
			WRITE("i7_opcode_glk(proc, 47, 1, NULL); // glk_set_window to that window ID\n");
			WRITE("}\n");
			break;
		default: return NOT_APPLICABLE;
	}
	return FALSE;
}
