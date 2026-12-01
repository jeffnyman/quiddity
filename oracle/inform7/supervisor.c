/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 273 "inbuild/supervisor-module/Chapter 5/Language Services.w"
nonterminal *natural_language_NTM = NULL;

#line 264 "inbuild/supervisor-module/Chapter 6/Source Text.w"
nonterminal *dividing_sentence_NTM = NULL;

#line 268 "inbuild/supervisor-module/Chapter 6/Source Text.w"
nonterminal *heading_NTM = NULL;

#line 279 "inbuild/supervisor-module/Chapter 6/Source Text.w"
nonterminal *extension_end_marker_sentence_NTM = NULL;

#line 303 "inbuild/supervisor-module/Chapter 6/Source Text.w"
nonterminal *structural_sentence_NTM = NULL;

#line 324 "inbuild/supervisor-module/Chapter 6/Source Text.w"
nonterminal *comma_divisible_sentence_NTM = NULL;

#line 337 "inbuild/supervisor-module/Chapter 6/Source Text.w"
nonterminal *language_modifying_sentence_NTM = NULL;

#line 341 "inbuild/supervisor-module/Chapter 6/Headings.w"
nonterminal *heading_qualifier_NTM = NULL;

#line 347 "inbuild/supervisor-module/Chapter 6/Headings.w"
nonterminal *bracketed_heading_qualifier_NTM = NULL;

#line 359 "inbuild/supervisor-module/Chapter 6/Headings.w"
nonterminal *platform_qualifier_NTM = NULL;

#line 363 "inbuild/supervisor-module/Chapter 6/Headings.w"
nonterminal *platform_identifier_NTM = NULL;

#line 369 "inbuild/supervisor-module/Chapter 6/Headings.w"
nonterminal *extension_qualifier_NTM = NULL;

#line 376 "inbuild/supervisor-module/Chapter 6/Headings.w"
nonterminal *extension_identifier_NTM = NULL;

#line 408 "inbuild/supervisor-module/Chapter 6/Headings.w"
nonterminal *current_virtual_machine_NTM = NULL;

#line 25 "inbuild/supervisor-module/Chapter 6/The Options File.w"
nonterminal *use_option_sentence_shape_NTM = NULL;

#line 28 "inbuild/supervisor-module/Chapter 6/The Options File.w"
nonterminal *immediate_use_NTM = NULL;

#line 33 "inbuild/supervisor-module/Chapter 6/The Options File.w"
nonterminal *immediate_use_tail_NTM = NULL;

#line 37 "inbuild/supervisor-module/Chapter 6/The Options File.w"
nonterminal *immediate_use_entry_NTM = NULL;

#line 147 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
nonterminal *extension_title_and_version_NTM = NULL;

#line 153 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
nonterminal *extension_unversioned_NTM = NULL;

#line 157 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
nonterminal *extension_unversioned_inner_NTM = NULL;

#line 173 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
nonterminal *extension_version_NTM = NULL;

#line 352 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
nonterminal *begins_here_sentence_subject_NTM = NULL;

#line 374 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
nonterminal *the_prefix_for_extensions_NTM = NULL;

#line 124 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
nonterminal *control_structure_phrase_NTM = NULL;

#line 136 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
nonterminal *end_control_structure_phrase_NTM = NULL;

#line 141 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
nonterminal *other_significant_phrase_NTM = NULL;

#line 147 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
nonterminal *phrase_with_comma_notation_NTM = NULL;

#line 153 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
nonterminal *instead_keyword_NTM = NULL;

#line 160 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
nonterminal *phrase_beginning_block_NTM = NULL;

#line 14 "inbuild/supervisor-module/Chapter 6/Virtual Machine Grammar.w"
nonterminal *version_number_NTM = NULL;

#line 31 "inbuild/supervisor-module/Chapter 6/Virtual Machine Grammar.w"
nonterminal *virtual_machine_NTM = NULL;

#line 11 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
int supervisor_verbosity = 0;

#line 18 "inbuild/supervisor-module/Chapter 1/Supervisor Module.w"
void SupervisorModule__start(void) {
	Memory__reason_name(RESULTS_SORTING_MREASON, "results sorting");
	Writers__register_writer('X', &Works__writer);
	Writers__register_writer('J', &Languages__log);
	Log__declare_aspect(EXTENSIONS_CENSUS_DA, U"extensions census", FALSE, FALSE);
	Log__declare_aspect(HEADINGS_DA, U"headings", FALSE, FALSE);
	Supervisor__start();
	
{
#line 43 "inbuild/supervisor-module/Chapter 1/Supervisor Module.w"
	Annotations__declare_type(embodying_heading_ANNOT,
		SupervisorModule__write_embodying_heading_ANNOT);
	Annotations__declare_type(inclusion_of_extension_ANNOT,
		SupervisorModule__write_inclusion_of_extension_ANNOT);

}
#line 25 "inbuild/supervisor-module/Chapter 1/Supervisor Module.w"
;
}
void SupervisorModule__end(void) {
}

#line 38 "inbuild/supervisor-module/Chapter 1/Supervisor Module.w"
MAKE_ANNOTATION_FUNCTIONS(embodying_heading, heading)

#line 40 "inbuild/supervisor-module/Chapter 1/Supervisor Module.w"
MAKE_ANNOTATION_FUNCTIONS(inclusion_of_extension, inform_extension)

#line 49 "inbuild/supervisor-module/Chapter 1/Supervisor Module.w"
void SupervisorModule__write_embodying_heading_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_embodying_heading(p)) {
		heading *H = Node__get_embodying_heading(p);
		WRITE(" {under: H%d'%W'}", H->level, Node__get_text(H->sentence_declaring));
	}
}
void SupervisorModule__write_inclusion_of_extension_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_inclusion_of_extension(p)) {
		inform_extension *E = Node__get_inclusion_of_extension(p);
		WRITE(" {includes: ");
		Copies__write_copy(OUT, E->as_copy);
		WRITE(" }");
	}
}

#line 69 "inbuild/supervisor-module/Chapter 1/Supervisor Module.w"
void SupervisorModule__grant_annotation_permissions(void) {
	Annotations__allow(HEADING_NT, embodying_heading_ANNOT);
	Annotations__allow(HEADING_NT, inclusion_of_extension_ANNOT);
}

#line 19 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__set_verbosity(int level) {
	if (level < 0) level = 0;
	if (level > 3) level = 3;
	supervisor_verbosity = level;
	if (level > 0) WRITE_TO(STDOUT, "(inbuild verbosity set to %d)\n", level);
}

#line 59 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
int inbuild_phase = STARTUP_INBUILD_PHASE;
void Supervisor__enter_phase(int p) {
	SVEXPLAIN(2, "(Supervisor phase %d: %S -> %d: %S)\n",
		inbuild_phase, Supervisor__phase_name(inbuild_phase), p, Supervisor__phase_name(p));
	inbuild_phase = p;
}

#line 66 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
text_stream *Supervisor__phase_name(int p) {
	switch (p) {
		case STARTUP_INBUILD_PHASE: return TL_IS_5435;
		case CONFIGURATION_INBUILD_PHASE: return TL_IS_5436;
		case PRETINKERING_INBUILD_PHASE: return TL_IS_5437;
		case TINKERING_INBUILD_PHASE: return TL_IS_5438;
		case NESTED_INBUILD_PHASE: return TL_IS_5439;
		case TARGETED_INBUILD_PHASE: return TL_IS_5440;
		case GRAPH_CONSTRUCTION_INBUILD_PHASE: return TL_IS_5441;
		case OPERATIONAL_INBUILD_PHASE: return TL_IS_5442;
	}
	return TL_IS_5443;
}

#line 84 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
inbuild_genre *extension_genre = NULL;
inbuild_genre *extension_bundle_genre = NULL;
inbuild_genre *kit_genre = NULL;
inbuild_genre *language_genre = NULL;
inbuild_genre *pipeline_genre = NULL;
inbuild_genre *project_bundle_genre = NULL;
inbuild_genre *project_file_genre = NULL;
inbuild_genre *template_genre = NULL;

#line 93 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__start(void) {
	ExtensionManager__start();
	ExtensionBundleManager__start();
	KitManager__start();
	LanguageManager__start();
	PipelineManager__start();
	ProjectBundleManager__start();
	ProjectFileManager__start();
	TemplateManager__start();

	InterSkill__create();
	Inform7Skill__create();
	Inform6Skill__create();
	InblorbSkill__create();

	ControlStructures__create_standard();

	Supervisor__enter_phase(CONFIGURATION_INBUILD_PHASE);
	Supervisor__set_defaults();
}

#line 121 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__declare_options(void) {
	RUN_ONLY_IN_PHASE(CONFIGURATION_INBUILD_PHASE)
	
{
#line 147 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
	CommandLine__begin_group(INBUILD_INFORM_CLSG, TL_IS_5444);
	CommandLine__declare_switch(PROJECT_CLSW, U"project", 2,
		U"work within the Inform project X");
	CommandLine__declare_switch(BASIC_CLSW, U"basic", 1,
		U"use Basic Inform language");
	CommandLine__declare_boolean_switch(DEBUG_CLSW, U"debug", 1,
		U"compile with debugging features even on a Release", FALSE);
	CommandLine__declare_boolean_switch(RELEASE_CLSW, U"release", 1,
		U"compile a version suitable for a Release build", FALSE);
	CommandLine__declare_textual_switch(FORMAT_CLSW, U"format", 1,
		U"compile to the format X (default is Inform6/32)");
	CommandLine__declare_switch(SOURCE_CLSW, U"source", 2,
		U"use file X as the Inform source text");
	CommandLine__declare_switch(O_CLSW, U"o", 2,
		U"use file X as the compiled output (not for use with -project)");
	CommandLine__declare_boolean_switch(CENSUS_CLSW, U"census", 1,
		U"withdrawn: previously, 'perform an extensions census'", FALSE);
	CommandLine__declare_boolean_switch(RNG_CLSW, U"rng", 1,
		U"fix the random number generator of the story file (for testing)", FALSE);
	CommandLine__declare_switch(CASE_CLSW, U"case", 2,
		U"make any source links refer to the source in extension example X");
	CommandLine__end_group();

}
#line 123 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
;
	
{
#line 181 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
	CommandLine__begin_group(INBUILD_RESOURCES_CLSG, TL_IS_5445);
	CommandLine__declare_switch(NEST_CLSW, U"nest", 2,
		U"add the nest at pathname X to the search list");
	CommandLine__declare_switch(INTERNAL_CLSW, U"internal", 2,
		U"use X as the location of built-in material such as the Standard Rules");
	CommandLine__declare_switch(EXTERNAL_CLSW, U"external", 2,
		U"use X as the user's home for installed material such as extensions");
	CommandLine__declare_switch(DEPRECATED_EXTERNAL_CLSW, U"deprecated-external", 2,
		U"same as -external X, but issues warnings if the nest is actually used");
	CommandLine__declare_switch(TRANSIENT_CLSW, U"transient", 2,
		U"(an option now withdrawn)");
	CommandLine__end_group();

}
#line 124 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
;
	
{
#line 205 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
	CommandLine__begin_group(INBUILD_INTER_CLSG, TL_IS_5446);
	CommandLine__declare_switch(KIT_CLSW, U"kit", 2,
		U"(an option now withdrawn)");
	CommandLine__declare_switch(PIPELINE_CLSW, U"pipeline", 2,
		U"specify code-generation pipeline by name (default is \"compile\")");
	CommandLine__declare_switch(PIPELINE_FILE_CLSW, U"pipeline-file", 2,
		U"specify code-generation pipeline as file X");
	CommandLine__declare_switch(PIPELINE_VARIABLE_CLSW, U"variable", 2,
		U"set pipeline variable X (in form name=value)");
	CommandLine__end_group();

}
#line 125 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
;
}

#line 220 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
filename *inter_pipeline_file = NULL;
filename *transpiled_output_file = NULL;
dictionary *pipeline_vars = NULL;
int this_is_a_debug_compile = FALSE; 
int this_is_a_release_compile = FALSE; 
text_stream *output_format = NULL; 
int repair_mode = FALSE; 
int rng_seed_at_start_of_play = 0; 

#line 229 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__set_defaults(void) {
	RUN_ONLY_IN_PHASE(CONFIGURATION_INBUILD_PHASE)
	#ifdef PIPELINE_MODULE
	pipeline_vars = ParsingPipelines__basic_dictionary(TL_IS_5447);
	#endif
	Supervisor__set_inter_pipeline(TL_IS_5448);
}

#line 243 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
text_stream *inter_pipeline_name = NULL;

#line 245 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__set_inter_pipeline(text_stream *name) {
	if (inter_pipeline_name == NULL) inter_pipeline_name = Str__new();
	else Str__clear(inter_pipeline_name);
	WRITE_TO(inter_pipeline_name, "%S", name);
	SVEXPLAIN(1, "(inter pipeline name set to %S)\n", name);
}

#line 257 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
int dash_internal_used = FALSE;

#line 259 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__option(int id, int val, text_stream *arg, void *state) {
	RUN_ONLY_IN_PHASE(CONFIGURATION_INBUILD_PHASE)
	switch (id) {
		case DEBUG_CLSW: this_is_a_debug_compile = val; break;
		case FORMAT_CLSW: output_format = Str__duplicate(arg); break;
		case RELEASE_CLSW: this_is_a_release_compile = val; break;
		case NEST_CLSW:
			Supervisor__add_nest(Pathnames__from_text(arg), GENERIC_NEST_TAG); break;
		case INTERNAL_CLSW:
			dash_internal_used = TRUE;
			Supervisor__add_nest(Pathnames__from_text(arg), INTERNAL_NEST_TAG); break;
		case EXTERNAL_CLSW:
			Supervisor__add_nest(Pathnames__from_text(arg), EXTERNAL_NEST_TAG); break;
		case DEPRECATED_EXTERNAL_CLSW:
			Nests__deprecate(Supervisor__add_nest(Pathnames__from_text(arg),
				EXTERNAL_NEST_TAG)); break;
		case TRANSIENT_CLSW:
			Errors__fatal("the -transient option has been withdrawn");
			break;
		case BASIC_CLSW: Projects__enter_forcible_basic_mode(); break;
		case KIT_CLSW:
			Errors__fatal("the -kit option has been withdrawn");
			break;
		case PROJECT_CLSW: {
			pathname *P = Pathnames__from_text(arg);
			if (Supervisor__set_I7_bundle(P) == FALSE)
				Errors__fatal_with_text("can't specify the project twice: '%S'", arg);
			break;
		}
		case SOURCE_CLSW: {
			filename *F = Filenames__from_text(arg);
			if (Supervisor__set_I7_source(F) == FALSE)
				Errors__fatal_with_text("can't specify the source file twice: '%S'", arg);
			break;
		}
		case O_CLSW: transpiled_output_file = Filenames__from_text(arg); break;
		case CENSUS_CLSW:
			WRITE_TO(STDOUT, "(ignoring -census and -no-census, which have been withdrawn)\n");
			break;
		case PIPELINE_CLSW: inter_pipeline_name = Str__duplicate(arg); break;
		case PIPELINE_FILE_CLSW: inter_pipeline_file = Filenames__from_text(arg); break;
		case PIPELINE_VARIABLE_CLSW: 
{
#line 314 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, arg, U"(%c+)=(%c+)")) {
		if (Str__get_first_char(arg) != '*') {
			Errors__fatal("-variable names must begin with '*'");
		} else {
			#ifdef PIPELINE_MODULE
			Str__copy(Dictionaries__create_text(pipeline_vars, mr.exp[0]), mr.exp[1]);
			#endif
		}
	} else {
		Errors__fatal("-variable should take the form 'name=value'");
	}
	Regexp__dispose_of(&mr);

}
#line 300 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
; break;
		case RNG_CLSW: 
{
#line 332 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
	if (val) rng_seed_at_start_of_play = -16339;
	else rng_seed_at_start_of_play = 0;

}
#line 301 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
; break;
		case CASE_CLSW: SourceLinks__set_case(arg); break;
	}
}

#line 306 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
int Supervisor__dash_internal_was_used(void) {
	return dash_internal_used;
}

#line 350 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
int (*shared_preform_callback)(inform_language *);

#line 352 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__optioneering_complete(inbuild_copy *C, int compile_only,
	int (*preform_callback)(inform_language *)) {
	RUN_ONLY_IN_PHASE(CONFIGURATION_INBUILD_PHASE)
	Supervisor__enter_phase(PRETINKERING_INBUILD_PHASE);
	shared_preform_callback = preform_callback;

	
{
#line 378 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
	text_stream *ext = output_format;
	int with_debugging = FALSE;
	if ((this_is_a_release_compile == FALSE) || (this_is_a_debug_compile))
		with_debugging = TRUE;
	if (Str__len(ext) == 0) ext = TL_IS_5449;
	target_vm *VM = TargetVMs__find_with_hint(ext, with_debugging);
	Supervisor__set_current_vm(VM);
	if (VM == NULL) Errors__fatal("unrecognised compilation format");

}
#line 358 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
;
	Supervisor__make_project_from_command_line(C);

	Supervisor__enter_phase(TINKERING_INBUILD_PHASE);
	Supervisor__sort_nest_list();

	Supervisor__enter_phase(NESTED_INBUILD_PHASE);
	inform_project *proj;
	LOOP_OVER(proj, inform_project)
		Projects__set_compilation_options(proj,
			this_is_a_release_compile, compile_only, rng_seed_at_start_of_play);

	Supervisor__enter_phase(TARGETED_INBUILD_PHASE);
}

#line 388 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
target_vm *current_target_VM = NULL;
target_vm *Supervisor__current_vm(void) {
	RUN_ONLY_FROM_PHASE(TINKERING_INBUILD_PHASE)
	return current_target_VM;
}
void Supervisor__set_current_vm(target_vm *VM) {
	RUN_ONLY_IN_PHASE(PRETINKERING_INBUILD_PHASE)
	current_target_VM = VM;
	SVEXPLAIN(1, "(target VM set to %S)\n", TargetVMs__get_full_format_text(VM));
}

#line 411 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__go_operational(void) {
	RUN_ONLY_IN_PHASE(TARGETED_INBUILD_PHASE)
	Supervisor__enter_phase(GRAPH_CONSTRUCTION_INBUILD_PHASE);
	Copies__graph_everything();
	Supervisor__enter_phase(OPERATIONAL_INBUILD_PHASE);
}

#line 447 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
linked_list *unsorted_nest_list = NULL;
inbuild_nest *shared_internal_nest = NULL;
inbuild_nest *shared_external_nest = NULL;

#line 451 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
inbuild_nest *Supervisor__add_nest(pathname *P, int tag) {
	RUN_ONLY_BEFORE_PHASE(TINKERING_INBUILD_PHASE)
	if (unsorted_nest_list == NULL)
		unsorted_nest_list = NEW_LINKED_LIST(inbuild_nest);
	inbuild_nest *N = Nests__new(P);
	Nests__set_tag(N, tag);
	int set_shared = FALSE;
	ADD_TO_LINKED_LIST(N, inbuild_nest, unsorted_nest_list);
	if ((tag == EXTERNAL_NEST_TAG) && (shared_external_nest == NULL)) {
		shared_external_nest = N; set_shared = TRUE;
	}
	if ((tag == INTERNAL_NEST_TAG) && (shared_internal_nest == NULL)) {
		shared_internal_nest = N; set_shared = TRUE;
	}
	if (tag == INTERNAL_NEST_TAG) Nests__protect(N);
	SVEXPLAIN(2, "(%S%S nest set at %p)\n",
		(set_shared)?TL_IS_5450:TL_IS_5451, Nests__tag_name(tag), P);
	return N;
}

#line 474 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
linked_list *shared_nest_list = NULL;
void Supervisor__sort_nest_list(void) {
	RUN_ONLY_IN_PHASE(TINKERING_INBUILD_PHASE)
	shared_nest_list = NEW_LINKED_LIST(inbuild_nest);
	inbuild_nest *N;
	LOOP_OVER_LINKED_LIST(N, inbuild_nest, unsorted_nest_list)
		if (Nests__get_tag(N) == MATERIALS_NEST_TAG)
			ADD_TO_LINKED_LIST(N, inbuild_nest, shared_nest_list);
	LOOP_OVER_LINKED_LIST(N, inbuild_nest, unsorted_nest_list)
		if (Nests__get_tag(N) == EXTERNAL_NEST_TAG)
			ADD_TO_LINKED_LIST(N, inbuild_nest, shared_nest_list);
	LOOP_OVER_LINKED_LIST(N, inbuild_nest, unsorted_nest_list)
		if (Nests__get_tag(N) == GENERIC_NEST_TAG)
			ADD_TO_LINKED_LIST(N, inbuild_nest, shared_nest_list);
	LOOP_OVER_LINKED_LIST(N, inbuild_nest, unsorted_nest_list)
		if (Nests__get_tag(N) == INTERNAL_NEST_TAG)
			ADD_TO_LINKED_LIST(N, inbuild_nest, shared_nest_list);
	Supervisor__report_nest_list(2, TL_IS_5452, unsorted_nest_list);
	Supervisor__report_nest_list(1, TL_IS_5453, shared_nest_list);
	SVEXPLAIN(1, "(shared internal nest: %p)\n", Nests__get_location(shared_internal_nest));
	SVEXPLAIN(1, "(shared external nest: %p)\n", Nests__get_location(shared_external_nest));
}

#line 497 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__report_nest_list(int level, text_stream *desc, linked_list *L) {
	SVEXPLAIN(level, "(%S nest list:", desc);
	if (LinkedLists__len(L) == 0) { SVEXPLAIN(level, " empty)\n"); return; }
	inbuild_nest *N;
	LOOP_OVER_LINKED_LIST(N, inbuild_nest, L)
		SVEXPLAIN(level, "\n    %S %p",
			Nests__tag_name(Nests__get_tag(N)), Nests__get_location(N));
	SVEXPLAIN(level, ")\n");
}

#line 510 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
linked_list *Supervisor__shared_nest_list(void) {
	RUN_ONLY_FROM_PHASE(NESTED_INBUILD_PHASE)
	if (shared_nest_list == NULL) internal_error("nest list never sorted");
	return shared_nest_list;
}

#line 516 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
inbuild_nest *Supervisor__internal(void) {
	RUN_ONLY_FROM_PHASE(NESTED_INBUILD_PHASE)
	return shared_internal_nest;
}

#line 521 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
inbuild_nest *Supervisor__internal_if_set(void) {
	return shared_internal_nest;
}

#line 525 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
inbuild_nest *Supervisor__external(void) {
	RUN_ONLY_FROM_PHASE(NESTED_INBUILD_PHASE)
	return shared_external_nest;
}

#line 534 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
pathname *supervisor_tools_location = NULL;

#line 536 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__set_tools_location(pathname *P) {
	supervisor_tools_location = P;
}

#line 540 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
pathname *Supervisor__default_internal_path(void) {
	pathname *P = supervisor_tools_location;
	P = Pathnames__down(P, TL_IS_5454);
	P = Pathnames__down(P, TL_IS_5455);
	return P;
}

#line 554 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
pathname *Supervisor__installed_files(void) {
	if (shared_internal_nest) return shared_internal_nest->location;
	return Supervisor__default_internal_path();
}

#line 571 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
pathname *project_bundle_request = NULL;
filename *project_file_request = NULL;

#line 574 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
int Supervisor__set_I7_source(filename *F) {
	RUN_ONLY_FROM_PHASE(CONFIGURATION_INBUILD_PHASE)
	if (project_file_request) return FALSE;
	project_file_request = F;
	SVEXPLAIN(1, "(set project source file to: %f)\n", project_file_request);
	return TRUE;
}

#line 589 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
int Supervisor__set_I7_bundle(pathname *P) {
	RUN_ONLY_FROM_PHASE(CONFIGURATION_INBUILD_PHASE)
	if (project_bundle_request) return FALSE;
	project_bundle_request = P;
	SVEXPLAIN(1, "(set project bundle path to: %p)\n", project_bundle_request);
	pathname *materials = Projects__materialise_pathname(
		Pathnames__up(P), Pathnames__directory_name(P));
	TEMPORARY_TEXT(leaf)
	WRITE_TO(leaf, "%s-settings.txt", PROGRAM_NAME);
	filename *expert_settings = Filenames__in(materials, leaf);
	if (TextFiles__exists(expert_settings)) {
		SVEXPLAIN(1, "(reading further command-line settings from: %f)\n", expert_settings);
		CommandLine__also_read_file(expert_settings);
	} else {
		SVEXPLAIN(2, "(no command-line settings file found at %f)\n", expert_settings);
	}
	DISCARD_TEXT(leaf)
	return TRUE;
}

#line 617 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
inform_project *chosen_project = NULL;

#line 619 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
void Supervisor__make_project_from_command_line(inbuild_copy *C) {
	RUN_ONLY_IN_PHASE(PRETINKERING_INBUILD_PHASE)

	filename *F = NULL; 
	pathname *P = NULL; 
	if (project_bundle_request) P = project_bundle_request;
	if (project_file_request) F = project_file_request;
	if (C) {
		if (C->location_if_path) {
			SVEXPLAIN(1, "(project identified by parent tool: %p)\n", C->location_if_path);
		} else {
			SVEXPLAIN(1, "(project identified by parent tool: %f)\n", C->location_if_file);
		}
	} else if (P) {
		SVEXPLAIN(1, "(project identified by -project: %p)\n", P);
		C = ProjectBundleManager__claim_folder_as_copy(P);
		if (C == NULL) Errors__fatal("No such Inform project directory");
	} else if (F) {
		SVEXPLAIN(1, "(project identified by -source: %f)\n", F);
		C = ProjectFileManager__claim_file_as_copy(F);
		if (C == NULL) Errors__fatal("No such Inform source file");
	} else {
		SVEXPLAIN(1, "(no designated project)\n");
	}
	if (C) {
		inform_project *proj = Projects__from_copy(C);
		if (proj == NULL) internal_error("chosen project is not a project");
		if (F) {
			Projects__set_primary_source(proj, F);
			Projects__set_primary_output(proj, transpiled_output_file);
			if (transpiled_output_file)
				SVEXPLAIN(1, "(transpiled output redirected to: %f)\n", transpiled_output_file);
		}
		chosen_project = proj;
	}
}

#line 656 "inbuild/supervisor-module/Chapter 1/Inbuild Control.w"
inform_project *Supervisor__project_set_at_command_line(void) {
	return chosen_project;
}

#line 27 "inbuild/supervisor-module/Chapter 2/Genres.w"
inbuild_genre *Genres__new(text_stream *name, text_stream *md, int nested) {
	inbuild_genre *gen = CREATE(inbuild_genre);
	gen->genre_name = Str__duplicate(name);
	gen->metadata_type_name = Str__duplicate(md);
	gen->stored_in_nests = nested;
	gen->genre_class = 0;
	gen->methods = Methods__new_set();
	return gen;
}

#line 37 "inbuild/supervisor-module/Chapter 2/Genres.w"
text_stream *Genres__name(inbuild_genre *G) {
	if (G == NULL) return TL_IS_5456;
	return G->genre_name;
}

#line 42 "inbuild/supervisor-module/Chapter 2/Genres.w"
text_stream *Genres__metadata_type_name(inbuild_genre *G) {
	if (G == NULL) return TL_IS_5457;
	return G->metadata_type_name;
}

#line 52 "inbuild/supervisor-module/Chapter 2/Genres.w"
int Genres__stored_in_nests(inbuild_genre *G) {
	if (G == NULL) return FALSE;
	return G->stored_in_nests;
}

#line 60 "inbuild/supervisor-module/Chapter 2/Genres.w"
inbuild_genre *Genres__by_name(text_stream *name) {
	inbuild_genre *G;
	LOOP_OVER(G, inbuild_genre)
		if (Str__eq_insensitive(G->genre_name, name))
			return G;
	return NULL;
}

#line 71 "inbuild/supervisor-module/Chapter 2/Genres.w"
int Genres__equivalent(inbuild_genre *G1, inbuild_genre *G2) {
	if (G1 == G2) return TRUE;
	if ((G1->genre_class != 0) && (G1->genre_class == G2->genre_class)) return TRUE;
	return FALSE;
}

#line 77 "inbuild/supervisor-module/Chapter 2/Genres.w"
void Genres__place_in_class(inbuild_genre *G, int c) {
	G->genre_class = c;
}

#line 84 "inbuild/supervisor-module/Chapter 2/Genres.w"
int Genres__cmp(inbuild_genre *G1, inbuild_genre *G2) {
	if ((G1 == NULL) || (G2 == NULL)) internal_error("bad genre match");
	if (G1->allocation_id < G2->allocation_id) return -1;
	if (G1->allocation_id > G2->allocation_id) return 1;
	return 0;
}

#line 32 "inbuild/supervisor-module/Chapter 2/Works.w"
inbuild_work *Works__new(inbuild_genre *genre, text_stream *ti, text_stream *an) {
	return Works__new_inner(genre, ti, an, TRUE);
}
inbuild_work *Works__new_raw(inbuild_genre *genre, text_stream *ti, text_stream *an) {
	return Works__new_inner(genre, ti, an, FALSE);
}

#line 51 "inbuild/supervisor-module/Chapter 2/Works.w"
inbuild_work *Works__new_inner(inbuild_genre *genre, text_stream *ti, text_stream *an, int norm) {
	inbuild_work *work = CREATE(inbuild_work);
	work->genre = genre;
	work->raw_author_name = Str__duplicate(an);
	work->author_name = Str__duplicate(an);
	work->raw_title = Str__duplicate(ti);
	work->title = Str__duplicate(ti);
	if (norm) {
		Works__normalise_casing(work->author_name);
		Works__normalise_casing(work->title);
	}
	
{
#line 73 "inbuild/supervisor-module/Chapter 2/Works.w"
	unsigned int hc = 0;
	LOOP_THROUGH_TEXT(pos, work->author_name)
		hc = hc*30011 + (unsigned int) Characters__tolower(Str__get(pos));
	hc = hc*30011 + (unsigned int) '/';
	LOOP_THROUGH_TEXT(pos, work->title)
		hc = hc*30011 + (unsigned int) Characters__tolower(Str__get(pos));
	hc = hc % WORK_HASH_CODING_BASE;
	work->inbuild_work_hash_code = (int) hc;

}
#line 62 "inbuild/supervisor-module/Chapter 2/Works.w"
;
	return work;
}

#line 87 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__normalise_casing(text_stream *p) {
	int boundary = TRUE;
	LOOP_THROUGH_TEXT(pos, p) {
		inchar32_t c = Str__get(pos);
		if (boundary) Str__put(pos, Characters__toupper(c));
		else Str__put(pos, Characters__tolower(c));
		boundary = FALSE;
		if (c == ' ') boundary = TRUE;
		if (c == '-') boundary = TRUE;
		if (c == '(') boundary = TRUE;
	}
}

#line 106 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__normalise_casing_mixed(text_stream *p) {
	int boundary = TRUE;
	LOOP_THROUGH_TEXT(pos, p) {
		inchar32_t c = Str__get(pos);
		if (boundary) Str__put(pos, Characters__toupper(c));
		boundary = FALSE;
		if (c == ' ') boundary = TRUE;
		if (c == '-') boundary = TRUE;
		if (c == '(') boundary = TRUE;
	}
}

#line 122 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__write(OUTPUT_STREAM, inbuild_work *work) {
	VOID_METHOD_CALL(work->genre, GENRE_WRITE_WORK_MTID, OUT, work);
}

#line 126 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__write_to_HTML_file(OUTPUT_STREAM, inbuild_work *work, int fancy) {
	WRITE("%S", work->raw_title);
	if (fancy) HTML__begin_span(OUT, TL_IS_5458);
	WRITE(" by ");
	if (fancy) HTML__end_span(OUT);
	WRITE("%S", work->raw_author_name);
}

#line 138 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__write_link_to_HTML_file(OUTPUT_STREAM, inbuild_work *work) {
	HTML_OPEN_WITH("a", "href='Extensions/%S/%S.html' style=\"text-decoration: none\"",
		work->author_name, work->title);
	HTML__begin_span(OUT, TL_IS_5459);
	if (Works__is_standard_rules(work)) WRITE("%S", work->title);
	else Works__write_to_HTML_file(OUT, work, FALSE);
	HTML__end_span(OUT);
	HTML_CLOSE("a");
}

#line 152 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__writer(OUTPUT_STREAM, char *format_string, void *vE) {
	inbuild_work *work = (inbuild_work *) vE;
	switch (format_string[0]) {
		case '<':
			if (work == NULL) WRITE("source text");
			else {
				WRITE("%S", work->raw_title);
				if ((Works__is_standard_rules(work) == FALSE) &&
					(Works__is_basic_inform(work) == FALSE))
					WRITE(" by %S", work->raw_author_name);
			}
			break;
		case 'X':
			if (work == NULL) WRITE("<no extension>");
			else WRITE("%S by %S", work->raw_title, work->raw_author_name);
			break;
		default:
			internal_error("bad %X extension");
	}
}

#line 184 "inbuild/supervisor-module/Chapter 2/Works.w"
int Works__match(inbuild_work *w1, inbuild_work *w2) {
	if ((w1 == NULL) || (w2 == NULL)) internal_error("bad work match");
	if (w1->inbuild_work_hash_code != w2->inbuild_work_hash_code) return FALSE;
	if (Str__eq_insensitive(w1->author_name, w2->author_name) == FALSE) return FALSE;
	if (Str__eq_insensitive(w1->title, w2->title) == FALSE) return FALSE;
	return TRUE;
}

#line 195 "inbuild/supervisor-module/Chapter 2/Works.w"
int Works__cmp(inbuild_work *w1, inbuild_work *w2) {
	if ((w1 == NULL) || (w2 == NULL)) internal_error("bad work match");
	int d = Genres__cmp(w1->genre, w2->genre);
	if (d == 0) d = Str__cmp_insensitive(w1->author_name, w2->author_name);
	if (d == 0) d = Str__cmp_insensitive(w1->title, w2->title);
	return d;
}

#line 208 "inbuild/supervisor-module/Chapter 2/Works.w"
inbuild_work *a_work_for_standard_rules = NULL;
int Works__is_standard_rules(inbuild_work *work) {
	if (a_work_for_standard_rules == NULL)
		a_work_for_standard_rules =
			Works__new(extension_genre, TL_IS_5460, TL_IS_5461);
	if (work == NULL) return FALSE;
	return Works__match(work, a_work_for_standard_rules);
}

#line 217 "inbuild/supervisor-module/Chapter 2/Works.w"
inbuild_work *a_work_for_basic_inform = NULL;
int Works__is_basic_inform(inbuild_work *work) {
	if (a_work_for_basic_inform == NULL)
		a_work_for_basic_inform =
			Works__new(extension_genre, TL_IS_5462, TL_IS_5463);
	if (work == NULL) return FALSE;
	return Works__match(work, a_work_for_basic_inform);
}

#line 231 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__begin_extension_link(OUTPUT_STREAM, inbuild_work *work, text_stream *rubric) {
	TEMPORARY_TEXT(link)
	WRITE_TO(link, "href='inform://Extensions/Documentation/");
	Works__escape_apostrophes(link, work->author_name);
	WRITE_TO(link, "/");
	Works__escape_apostrophes(link, work->title);
	WRITE_TO(link, ".html' ");
	if (Str__len(rubric) > 0) WRITE_TO(link, "title=\"%S\" ", rubric);
	else WRITE_TO(link, "title=\"%X\" ", work);
	WRITE_TO(link, "style=\"text-decoration: none\"");
	HTML_OPEN_WITH("a", "%S", link);
	DISCARD_TEXT(link)
}

#line 245 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__escape_apostrophes(OUTPUT_STREAM, text_stream *S) {
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if ((c == '\'') || (c == '\"') || (c == ' ') || (c == '&') ||
			(c == '<') || (c == '>') || (c == '%'))
			WRITE("%%%x", (int) c);
		else
			PUT(c);
	}
}

#line 256 "inbuild/supervisor-module/Chapter 2/Works.w"
void Works__end_extension_link(OUTPUT_STREAM, inbuild_work *work) {
	HTML_CLOSE("a");
}

#line 21 "inbuild/supervisor-module/Chapter 2/Editions.w"
inbuild_edition *Editions__new(inbuild_work *work, semantic_version_number version) {
	inbuild_edition *edition = CREATE(inbuild_edition);
	edition->work = work;
	edition->version = version;
	edition->compatibility = Compatibility__all();
	return edition;
}

#line 29 "inbuild/supervisor-module/Chapter 2/Editions.w"
void Editions__write(OUTPUT_STREAM, inbuild_edition *E) {
	Works__write(OUT, E->work);
	semantic_version_number V = E->version;
	if (VersionNumbers__is_null(V) == FALSE) {
		WRITE(" v%v", &V);
	}
}

#line 43 "inbuild/supervisor-module/Chapter 2/Editions.w"
int canonical_leaves_have_versions = TRUE;

#line 45 "inbuild/supervisor-module/Chapter 2/Editions.w"
void Editions__set_canonical_leaves_have_versions(int which) {
	canonical_leaves_have_versions = which;
}

#line 49 "inbuild/supervisor-module/Chapter 2/Editions.w"
void Editions__write_canonical_leaf(OUTPUT_STREAM, inbuild_edition *E) {
	WRITE("%S", E->work->title);
	if ((canonical_leaves_have_versions) &&
		(VersionNumbers__is_null(E->version) == FALSE)) {
		TEMPORARY_TEXT(vn)
		WRITE_TO(vn, "-v%v", &(E->version));
		LOOP_THROUGH_TEXT(pos, vn)
			if (Str__get(pos) == '.')
				PUT('_');
			else
				PUT(Str__get(pos));
		DISCARD_TEXT(vn)
	}
}

#line 67 "inbuild/supervisor-module/Chapter 2/Editions.w"
void Editions__inspect(OUTPUT_STREAM, inbuild_edition *E) {
	Editions__write(OUT, E);
	if (Compatibility__test_universal(E->compatibility) == FALSE) {
		WRITE(" (");
		Compatibility__write(OUT, E->compatibility);
		WRITE(")");
	}
}

#line 79 "inbuild/supervisor-module/Chapter 2/Editions.w"
int Editions__cmp(inbuild_edition *E1, inbuild_edition *E2) {
	int r = Works__cmp(E1->work, E2->work);
	if (r == 0) r = VersionNumbers__cmp(E1->version, E2->version);
	return r;
}

#line 39 "inbuild/supervisor-module/Chapter 2/Copies.w"
inbuild_copy *Copies__new_p(inbuild_edition *edition) {
	inbuild_copy *copy = CREATE(inbuild_copy);
	copy->edition = edition;
	copy->location_if_path = NULL;
	copy->location_if_file = NULL;
	copy->nest_of_origin = NULL;
	copy->metadata = NULL_GENERAL_POINTER;
	copy->metadata_record = NULL;
	copy->vertex = Graphs__copy_vertex(copy);
	copy->graph_constructed = FALSE;
	copy->source_text_read = FALSE;
	copy->source_text = EMPTY_WORDING;
	copy->found_by = NULL;
	copy->errors_reading_source_text = NEW_LINKED_LIST(copy_error);
	copy->warnings = NEW_LINKED_LIST(copy_error);
	copy->last_scanned = 0;
	copy->licence = Licences__new(copy);
	return copy;
}

#line 62 "inbuild/supervisor-module/Chapter 2/Copies.w"
inbuild_copy *Copies__new_in_file(inbuild_edition *edition, filename *F, inbuild_nest *N) {
	inbuild_copy *copy = Copies__new_p(edition);
	copy->location_if_file = F;
	copy->nest_of_origin = N;
	SVEXPLAIN(3, "(made %S copy C%d at file %f)\n",
		Genres__name(copy->edition->work->genre), copy->allocation_id, F);
	return copy;
}

#line 71 "inbuild/supervisor-module/Chapter 2/Copies.w"
inbuild_copy *Copies__new_in_path(inbuild_edition *edition, pathname *P, inbuild_nest *N) {
	inbuild_copy *copy = Copies__new_p(edition);
	copy->location_if_path = P;
	copy->nest_of_origin = N;
	SVEXPLAIN(3, "(made %S copy C%d at directory %p)\n",
		Genres__name(copy->edition->work->genre), copy->allocation_id, P);
	return copy;
}

#line 84 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__set_metadata(inbuild_copy *C, general_pointer ref) {
	C->metadata = ref;
}

#line 88 "inbuild/supervisor-module/Chapter 2/Copies.w"
inbuild_nest *Copies__origin(inbuild_copy *C) {
	if (C == NULL) return NULL;
	return C->nest_of_origin;
}

#line 98 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__attach_error(inbuild_copy *C, copy_error *CE) {
	if (C == NULL) {
		CopyErrors__write(STDERR, CE);
		internal_error("no copy to attach this error to");
	}
	CopyErrors__supply_attached_copy(CE, C);
	ADD_TO_LINKED_LIST(CE, copy_error, C->errors_reading_source_text);
}

#line 107 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__attach_warning(inbuild_copy *C, copy_error *CE) {
	if (C == NULL) {
		CopyErrors__write(STDERR, CE);
		internal_error("no copy to attach this warning to");
	}
	CopyErrors__supply_attached_copy(CE, C);
	ADD_TO_LINKED_LIST(CE, copy_error, C->warnings);
}

#line 116 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__list_attached_errors(OUTPUT_STREAM, inbuild_copy *C) {
	if (C == NULL) return;
	copy_error *CE;
	int c = 1;
	LOOP_OVER_LINKED_LIST(CE, copy_error, C->errors_reading_source_text) {
		WRITE("%d. ", c++); CopyErrors__write(OUT, CE); WRITE("\n");
	}
}

#line 125 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__list_attached_warnings(OUTPUT_STREAM, inbuild_copy *C) {
	if (C == NULL) return;
	copy_error *CE;
	int c = 1;
	LOOP_OVER_LINKED_LIST(CE, copy_error, C->warnings) {
		WRITE("%d. ", c++); CopyErrors__write(OUT, CE); WRITE("\n");
	}
}

#line 134 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__list_attached_errors_to_HTML(OUTPUT_STREAM, inbuild_copy *C) {
	if (C == NULL) return;
	HTML_OPEN("ul"); WRITE("\n");
	copy_error *CE;
	LOOP_OVER_LINKED_LIST(CE, copy_error, C->errors_reading_source_text) {
		HTML_OPEN("li");
		CopyErrors__write(OUT, CE);
		HTML_CLOSE("li"); WRITE("\n");
	}
	HTML_CLOSE("ul"); WRITE("\n");
}

#line 146 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__list_attached_errors_to_JSON(JSON_value *errors, inbuild_copy *C) {
	if (C == NULL) return;
	copy_error *CE;
	LOOP_OVER_LINKED_LIST(CE, copy_error, C->errors_reading_source_text) {
		TEMPORARY_TEXT(err)
		CopyErrors__write(err, CE);
		JSON_value *err_jv = JSON__new_string(err);
		JSON__add_to_array(errors, err_jv);
		DISCARD_TEXT(err)
	}
}

#line 161 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__write_copy(OUTPUT_STREAM, inbuild_copy *C) {
	Editions__write(OUT, C->edition);
}

#line 168 "inbuild/supervisor-module/Chapter 2/Copies.w"
int Copies__source_text_has_been_read(inbuild_copy *C) {
	if (C == NULL) internal_error("no copy");
	return C->source_text_read;
}

#line 173 "inbuild/supervisor-module/Chapter 2/Copies.w"
wording Copies__get_source_text(inbuild_copy *C, text_stream *reason) {
	if (C->source_text_read == FALSE) {
		C->source_text_read = TRUE;
		if (LinkedLists__len(C->errors_reading_source_text) > 0) {
			C->source_text = EMPTY_WORDING;
		} else {
			feed_t id = Feeds__begin();
			VOID_METHOD_CALL(C->edition->work->genre, GENRE_READ_SOURCE_TEXT_FOR_MTID, C);
			wording W = Feeds__end(id);
			if (Wordings__nonempty(W)) C->source_text = W;
		}
	}
	return C->source_text;
}

#line 191 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__construct_graph(inbuild_copy *C) {
	if (C->graph_constructed == FALSE) {
		C->graph_constructed = TRUE;
		VOID_METHOD_CALL(C->edition->work->genre, GENRE_CONSTRUCT_GRAPH_MTID, C);
	}
}

#line 207 "inbuild/supervisor-module/Chapter 2/Copies.w"
build_vertex *Copies__construct_project_graph(inbuild_copy *C) {
	build_vertex *V = Copies__building_soon(C);
	Copies__graph_everything();
	return V;
}

#line 213 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__graph_everything(void) {
	inbuild_copy *C;
	LOOP_OVER(C, inbuild_copy) Copies__construct_graph(C);
}

#line 218 "inbuild/supervisor-module/Chapter 2/Copies.w"
build_vertex *Copies__building_soon(inbuild_copy *C) {
	build_vertex *V = C->vertex;
	VOID_METHOD_CALL(C->edition->work->genre, GENRE_BUILDING_SOON_MTID, C, &V);
	return V;
}

#line 228 "inbuild/supervisor-module/Chapter 2/Copies.w"
int Copies__cmp(const void *v1, const void *v2) {
	const inbuild_copy **C1 = (const inbuild_copy **) v1;
	const inbuild_copy **C2 = (const inbuild_copy **) v2;
	if ((*C1 == NULL) || (*C2 == NULL)) internal_error("sort on null search results");
	if (*C1 == *C2) return 0;
	int r = Editions__cmp((*C1)->edition, (*C2)->edition);
	if (r == 0) {
		TEMPORARY_TEXT(L1)
		TEMPORARY_TEXT(L2)
		WRITE_TO(L1, "%f ___ %p", (*C1)->location_if_file, (*C1)->location_if_path);
		WRITE_TO(L2, "%f ___ %p", (*C2)->location_if_file, (*C2)->location_if_path);
		r = Str__cmp(L1, L2);
		DISCARD_TEXT(L1)
		DISCARD_TEXT(L2)
	}
	return r;
}

#line 250 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__inspect(OUTPUT_STREAM, JSON_value *obj, inbuild_copy *C) {
	if (obj) {
		JSON_value *results = JSON__look_up_object(obj, TL_IS_5464);
		if (results == NULL) {
			results = JSON__new_array();
			JSON__add_to_object(obj, TL_IS_5465, results);
		}
		JSON_value *result = JSON__new_object();
		JSON_value *resource = JSON__new_object();
		JSON__add_to_object(resource, TL_IS_5466,
			JSON__new_string(Genres__metadata_type_name(C->edition->work->genre)));
		JSON__add_to_object(resource, TL_IS_5467,
			JSON__new_string(C->edition->work->title));
		if (Str__len(C->edition->work->author_name) > 0)
			JSON__add_to_object(resource, TL_IS_5468,
				JSON__new_string(C->edition->work->author_name));
		semantic_version_number V = C->edition->version;
		if (VersionNumbers__is_null(V) == FALSE) {
			TEMPORARY_TEXT(version)
			WRITE_TO(version, "%v", &V);
			JSON__add_to_object(resource, TL_IS_5469, JSON__new_string(version));
			DISCARD_TEXT(version)
		}
		JSON__add_to_object(result, TL_IS_5470, resource);
		int N = LinkedLists__len(C->errors_reading_source_text);
		if (N > 0) {
			JSON_value *errors = JSON__new_array();
			Copies__list_attached_errors_to_JSON(errors, C);
			JSON__add_to_object(result, TL_IS_5471, errors);
		}
		TEMPORARY_TEXT(location)
		if (C->location_if_path) {
			WRITE_TO(location, "%p", C->location_if_path);
			JSON__add_to_object(result, TL_IS_5472, JSON__new_string(location));
		}
		if (C->location_if_file) {
			WRITE_TO(location, "%f", C->location_if_file);
			JSON__add_to_object(result, TL_IS_5473, JSON__new_string(location));
		}
		DISCARD_TEXT(location)
		JSON__add_to_array(results, result);
	} else {
		WRITE("%S: ", Genres__name(C->edition->work->genre));
		Editions__inspect(OUT, C->edition);
		if (C->location_if_path) WRITE(" = directory %p", C->location_if_path);
		if (C->location_if_file) WRITE(" = file %f", C->location_if_file);
		int N = LinkedLists__len(C->errors_reading_source_text);
		if (N > 0) {
			WRITE(" - %d error", N);
			if (N > 1) WRITE("s");
		}
		WRITE("\n");
		if (N > 0) {
			INDENT; Copies__list_attached_errors(OUT, C); OUTDENT;
		}
		N = LinkedLists__len(C->warnings);
		if (N > 0) {
			WRITE(" - %d warning", N);
			if (N > 1) WRITE("s");
		}
		WRITE("\n");
		if (N > 0) {
			INDENT; Copies__list_attached_errors(OUT, C); OUTDENT;
		}
	}
}

#line 322 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__build(OUTPUT_STREAM, inbuild_copy *C, build_methodology *BM) {
	build_vertex *V = Copies__construct_project_graph(C);
	IncrementalBuild__build(OUT, V, BM);
}
void Copies__rebuild(OUTPUT_STREAM, inbuild_copy *C, build_methodology *BM) {
	build_vertex *V = Copies__construct_project_graph(C);
	IncrementalBuild__rebuild(OUT, V, BM);
}

#line 335 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__show_graph(OUTPUT_STREAM, inbuild_copy *C) {
	build_vertex *V = Copies__construct_project_graph(C);
	Graphs__describe(OUT, V, TRUE);
}
void Copies__show_needs(OUTPUT_STREAM, inbuild_copy *C, int uses_only, int paths) {
	Copies__construct_project_graph(C);
	Graphs__show_needs(OUT, C->vertex, uses_only, paths);
}
void Copies__show_missing(OUTPUT_STREAM, inbuild_copy *C, int uses_only) {
	Copies__construct_project_graph(C);
	int N = Graphs__show_missing(OUT, C->vertex, uses_only);
	if (N == 0) WRITE("Nothing is missing\n");
}

#line 352 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__archive(OUTPUT_STREAM, inbuild_copy *C, inbuild_nest *N, build_methodology *BM) {
	Copies__construct_project_graph(C);
	int NM = Graphs__show_missing(OUT, C->vertex, FALSE);
	if (NM > 0) WRITE("Because there are missing resources, -archive is cancelled\n");
	else if (N) Graphs__archive(OUT, C->vertex, N, BM);
}

#line 362 "inbuild/supervisor-module/Chapter 2/Copies.w"
int Copies__copy_to(inbuild_copy *C, inbuild_nest *destination_nest, int syncing,
	build_methodology *meth) {
	int rv = 0;
	if (destination_nest) {
		INT_METHOD_CALL(rv, C->edition->work->genre, GENRE_COPY_TO_NEST_MTID,
			C, destination_nest, syncing, meth);
	}
	return rv;
}

#line 372 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__overwrite_error(inbuild_copy *C, inbuild_nest *N) {
	text_stream *ext = Str__new();
	WRITE_TO(ext, "%X", C->edition->work);
	Errors__with_text("already present (to overwrite, use -sync-to not -copy-to): '%S'", ext);
}

#line 381 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__document(inbuild_copy *C, pathname *dest, filename *sitemap) {
	VOID_METHOD_CALL(C->edition->work->genre, GENRE_DOCUMENT_MTID, C, dest, sitemap);
}

#line 388 "inbuild/supervisor-module/Chapter 2/Copies.w"
void Copies__modernise(OUTPUT_STREAM, inbuild_copy *C) {
	TEMPORARY_TEXT(work_done)
	WRITE_TO(work_done, "%X: ", C->edition->work);
	int rv = FALSE;
	INT_METHOD_CALL(rv, C->edition->work->genre, GENRE_MODERNISE_MTID, C, work_done);
	if (rv == FALSE) {
		WRITE("already up to date\n", C->edition->work);
	}
	WRITE("%S", work_done);
	DISCARD_TEXT(work_done)
}

#line 52 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
copy_error *CopyErrors__new(int cat, int subcat) {
	copy_error *CE = CREATE(copy_error);
	CE->copy = NULL;
	CE->error_category = cat;
	CE->error_subcategory = subcat;
	CE->details = NULL;
	CE->details_file = NULL;
	CE->details_N = -1;
	CE->details_W = EMPTY_WORDING;
	CE->details_node = NULL;
	CE->details_node2 = NULL;
	CE->details_work = NULL;
	CE->details_work2 = NULL;
	CE->details_word = NULL;
	return CE;
}

#line 69 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
copy_error *CopyErrors__new_T(int cat, int subcat, text_stream *NB) {
	copy_error *CE = CopyErrors__new(cat, subcat);
	CE->details = Str__duplicate(NB);
	return CE;
}

#line 75 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
copy_error *CopyErrors__new_N(int cat, int subcat, int N) {
	copy_error *CE = CopyErrors__new(cat, subcat);
	CE->details_N = N;
	return CE;
}

#line 81 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
copy_error *CopyErrors__new_F(int cat, int subcat, filename *F) {
	copy_error *CE = CopyErrors__new(cat, subcat);
	CE->details_file = F;
	return CE;
}

#line 87 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
copy_error *CopyErrors__new_TF(int cat, int subcat, text_stream *NB, filename *F) {
	copy_error *CE = CopyErrors__new(cat, subcat);
	CE->details = Str__duplicate(NB);
	CE->details_file = F;
	return CE;
}

#line 94 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
copy_error *CopyErrors__new_WT(int cat, int subcat, inchar32_t *details_word, text_stream *NB) {
	copy_error *CE = CopyErrors__new(cat, subcat);
	CE->details_word = details_word;
	CE->details = Str__duplicate(NB);
	return CE;
}

#line 105 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
void CopyErrors__supply_wording(copy_error *CE, wording details_W) {
	CE->details_W = details_W;
}

#line 109 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
void CopyErrors__supply_work(copy_error *CE, inbuild_work *w) {
	CE->details_work = w;
}

#line 113 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
void CopyErrors__supply_works(copy_error *CE, inbuild_work *w1, inbuild_work *w2) {
	CE->details_work = w1;
	CE->details_work2 = w2;
}

#line 118 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
void CopyErrors__supply_node(copy_error *CE, parse_node *n) {
	CE->details_node = n;
}

#line 122 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
void CopyErrors__supply_nodes(copy_error *CE, parse_node *n1, parse_node *n2) {
	CE->details_node = n1;
	CE->details_node2 = n2;
}

#line 130 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
void CopyErrors__supply_attached_copy(copy_error *CE, inbuild_copy *C) {
	CE->copy = C;
}

#line 139 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
void CopyErrors__write(OUTPUT_STREAM, copy_error *CE) {
	switch (CE->error_category) {
		case OPEN_FAILED_CE: WRITE("unable to open file %f", CE->details_file); break;
		case TANGLE_ERROR_CE: WRITE("problem with literate source: %S", CE->details); break;
		case EXT_MISWORDED_CE: WRITE("extension misworded: %S", CE->details); break;
		case EXT_BAD_DIRNAME_CE: WRITE("extension directory name wrong: %S", CE->details); break;
		case EXT_BAD_FILENAME_CE: WRITE("extension filename wrong: %S", CE->details); break;
		case EXT_RANEOUS_CE: WRITE("extraneous content: %S", CE->details); break;
		case PROJECT_EXTRANEOUS_CE: WRITE("project has extraneous content: %S", CE->details); break;
		case METADATA_MALFORMED_CE: WRITE("%S has incorrect metadata: %S",
			CE->copy->edition->work->genre->genre_name, CE->details); break;
		case MALFORMED_LICENCE_CE: WRITE("%S has incorrect 'legal-metadata': %S",
			CE->copy->edition->work->genre->genre_name, CE->details); break;
		case EXT_TITLE_TOO_LONG_CE: WRITE("title too long: %d characters (max is %d)",
			CE->details_N, MAX_EXTENSION_TITLE_LENGTH); break;
		case EXT_AUTHOR_TOO_LONG_CE: WRITE("author name too long: %d characters (max is %d)",
			CE->details_N, MAX_EXTENSION_AUTHOR_LENGTH); break;
		case LANGUAGE_UNAVAILABLE_CE: WRITE("%S refers to an unavailable language: %S",
			CE->copy->edition->work->genre->genre_name, CE->details); break;
		case LANGUAGE_DEFICIENT_CE: WRITE("%S: %S",
			CE->copy->edition->work->genre->genre_name, CE->details); break;
		case LEXER_CE: 
{
#line 167 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
	switch (CE->error_subcategory) {
		case STRING_TOO_LONG_LEXERERROR:
			WRITE("Too much text in quotation marks: %w", CE->details_word); break;
		case WORD_TOO_LONG_LEXERERROR:
			WRITE("Word too long: %w", CE->details_word); break;
		case I6_TOO_LONG_LEXERERROR:
			WRITE("I6 inclusion too long: %w", CE->details_word); break;
		case STRING_NEVER_ENDS_LEXERERROR:
			WRITE("Quoted text never ends: %S", CE->details); break;
		case COMMENT_NEVER_ENDS_LEXERERROR:
			WRITE("Square-bracketed text never ends: %S", CE->details); break;
		case I6_NEVER_ENDS_LEXERERROR:
			WRITE("I6 inclusion text never ends: %S", CE->details); break;
		default:
			WRITE("lexer error"); break;
	}

}
#line 160 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
; break;
		case SYNTAX_CE: 
{
#line 185 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
	switch (CE->error_subcategory) {
		case UnexpectedSemicolon_SYNERROR:
			WRITE("unexpected semicolon in sentence"); break;
		case ParaEndsInColon_SYNERROR:
			WRITE("paragraph ends with a colon"); break;
		case SentenceEndsInColon_SYNERROR:
			WRITE("paragraph ends with a colon and full stop"); break;
		case SentenceEndsInSemicolon_SYNERROR:
			WRITE("paragraph ends with a semicolon and full stop"); break;
		case SemicolonAfterColon_SYNERROR:
			WRITE("paragraph ends with a colon and semicolon"); break;
		case SemicolonAfterStop_SYNERROR:
			WRITE("paragraph ends with a full stop and semicolon"); break;
		case HeadingOverLine_SYNERROR:
			WRITE("heading contains a line break"); break;
		case HeadingStopsBeforeEndOfLine_SYNERROR:
			WRITE("heading stops before end of line"); break;
		case ExtNoBeginsHere_SYNERROR:
			WRITE("extension has no beginning"); break;
		case ExtNoEndsHere_SYNERROR:
			WRITE("extension has no end"); break;
		case ExtSpuriouslyContinues_SYNERROR:
			WRITE("extension continues after end"); break;
		case ExtMultipleBeginsHere_SYNERROR:
			WRITE("extension has multiple 'begins here' sentences"); break;
		case ExtBeginsAfterEndsHere_SYNERROR:
			WRITE("extension has a 'begins here' after its 'ends here'"); break;
		case ExtEndsWithoutBegins_SYNERROR:
			WRITE("extension has an 'ends here' but no 'begins here'"); break;
		case ExtMultipleEndsHere_SYNERROR:
			WRITE("extension has multiple 'ends here' sentences"); break;
		case BadTitleSentence_SYNERROR:
			WRITE("bibliographic sentence at the start is malformed"); break;
		case UnknownLanguageElement_SYNERROR:
			WRITE("unrecognised stipulation about Inform language elements"); break;
		case UnknownVirtualMachine_SYNERROR:
			WRITE("unrecognised stipulation about virtual machine"); break;
		case UseElementWithdrawn_SYNERROR:
			WRITE("use language element is no longer supported"); break;
		case IncludeExtQuoted_SYNERROR:
			WRITE("extension name should not be double-quoted"); break;
		case BogusExtension_SYNERROR:
			WRITE("can't find this extension"); break;
		case ExtVersionTooLow_SYNERROR:
			WRITE("extension version too low"); break;
		case ExtVersionMalformed_SYNERROR:
			WRITE("extension version is malformed"); break;
		case ExtInadequateVM_SYNERROR:
			WRITE("extension is not compatible with the target virtual machine"); break;
		case ExtMisidentifiedEnds_SYNERROR:
			WRITE("extension has an 'ends here' which doesn't match the 'begins here'"); break;
		case HeadingInPlaceOfUnincluded_SYNERROR:
			WRITE("heading is in place of an extension not included"); break;
		case UnequalHeadingInPlaceOf_SYNERROR:
			WRITE("heading is in place of another heading but of a different level"); break;
		case HeadingInPlaceOfSubordinate_SYNERROR:
			WRITE("heading is in place of another heading subordinate to itself"); break;
		case HeadingInPlaceOfUnknown_SYNERROR:
			WRITE("heading is in place of another heading which doesn't exist"); break;
		case UnavailableLOS_SYNERROR:
			WRITE("this language bundle does not provide Preform syntax"); break;
		case DialogueOnSectionsOnly_SYNERROR:
			WRITE("only 'Section' headings can be marked as '(dialogue)'"); break;
		case UnexpectedDialogue_SYNERROR:
			WRITE("something other than a cue or a line under a dialogue heading"); break;
		case UnquotedDialogue_SYNERROR:
			WRITE("speech in dialogue which is not just a single double-quoted text"); break;
		case EmptyDialogueClause_SYNERROR:
			WRITE("empty clause in brackets in dialogue"); break;
		case MisbracketedDialogueClause_SYNERROR:
			WRITE("brackets '(' and ')' used in an unmatched way in dialogue"); break;
		case MissingSourceFile_SYNERROR:
			WRITE("cannot find source file: '%S'", CE->details); break;
		case HeadingWithFileNonempty_SYNERROR:
			WRITE("heading should refer only to source file '%S' but also contains material",
				CE->details); break;
		case MisheadedSourceFile_SYNERROR:
			WRITE("source file '%S' does not begin with a heading matching 'see ...' line",
				CE->details); break;
		case HeadingTooGreat_SYNERROR:
			WRITE("source file contains a heading of too high a level"); break;
		default:
			WRITE("syntax error"); break;
	}

}
#line 161 "inbuild/supervisor-module/Chapter 2/Copy Errors.w"
; break;
		default: internal_error("an unknown error occurred");
	}
}

#line 21 "inbuild/supervisor-module/Chapter 2/Requirements.w"
inbuild_requirement *Requirements__new(inbuild_work *work, semver_range *R) {
	inbuild_requirement *req = CREATE(inbuild_requirement);
	req->work = work;
	req->version_range = R;
	return req;
}

#line 28 "inbuild/supervisor-module/Chapter 2/Requirements.w"
inbuild_requirement *Requirements__any_version_of(inbuild_work *work) {
	return Requirements__new(work, VersionNumberRanges__any_range());
}

#line 32 "inbuild/supervisor-module/Chapter 2/Requirements.w"
inbuild_requirement *Requirements__anything_of_genre(inbuild_genre *G) {
	return Requirements__any_version_of(Works__new(G, TL_IS_5474, TL_IS_5475));
}

#line 36 "inbuild/supervisor-module/Chapter 2/Requirements.w"
inbuild_requirement *Requirements__anything(void) {
	return Requirements__anything_of_genre(NULL);
}

#line 54 "inbuild/supervisor-module/Chapter 2/Requirements.w"
inbuild_requirement *Requirements__from_text(text_stream *T,
	text_stream *errors) {
	inbuild_requirement *req = Requirements__anything();
	int from = 0;
	for (int at = 0; at < Str__len(T); at++) {
		inchar32_t c = Str__get_at(T, at);
		if (c == ',') {
			TEMPORARY_TEXT(initial)
			Str__substr(initial, Str__at(T, from), Str__at(T, at));
			Requirements__impose_clause(req, initial, errors);
			DISCARD_TEXT(initial)
			from = at + 1;
		}
	}
	if (from < Str__len(T)) {
		TEMPORARY_TEXT(final)
		Str__substr(final, Str__at(T, from), Str__end(T));
		Requirements__impose_clause(req, final, errors);
		DISCARD_TEXT(final)
	}
	return req;
}

#line 80 "inbuild/supervisor-module/Chapter 2/Requirements.w"
void Requirements__impose_clause(inbuild_requirement *req, text_stream *T,
	text_stream *errors) {
	Str__trim_white_space(T);
	if (Str__eq(T, TL_IS_5476)) return;

	TEMPORARY_TEXT(term)
	TEMPORARY_TEXT(value)
	for (int at = 0; at < Str__len(T); at++) {
		inchar32_t c = Str__get_at(T, at);
		if (c == '=') {
			Str__substr(term, Str__start(T), Str__at(T, at));
			Str__substr(value, Str__at(T, at+1), Str__end(T));
			break;
		}
	}
	Str__trim_white_space(term);
	Str__trim_white_space(value);
	if ((Str__len(term) > 0) && (Str__len(value) > 0)) {
		
{
#line 108 "inbuild/supervisor-module/Chapter 2/Requirements.w"
	if (Str__eq(term, TL_IS_5477)) {
		inbuild_genre *G = Genres__by_name(value);
		if (G) req->work->genre = G;
		else if (Str__len(errors) == 0)
			WRITE_TO(errors, "not a valid genre: '%S'", value);
	} else if (Str__eq(term, TL_IS_5478)) {
		Str__copy(req->work->title, value);
	} else if (Str__eq(term, TL_IS_5479)) {
		Str__copy(req->work->author_name, value);
	} else if (Str__eq(term, TL_IS_5480)) {
		semantic_version_number V = Requirements__semver(value, errors);
		req->version_range = VersionNumberRanges__compatibility_range(V);
	} else if (Str__eq(term, TL_IS_5481)) {
		semantic_version_number V = Requirements__semver(value, errors);
		req->version_range = VersionNumberRanges__at_least_range(V);
	} else if (Str__eq(term, TL_IS_5482)) {
		semantic_version_number V = Requirements__semver(value, errors);
		req->version_range = VersionNumberRanges__at_most_range(V);
	} else {
		if (Str__len(errors) == 0)
			WRITE_TO(errors, "no such term as '%S'", term);
	}

}
#line 98 "inbuild/supervisor-module/Chapter 2/Requirements.w"
;
	} else {
		if (Str__len(errors) == 0)
			WRITE_TO(errors, "clause not in the form 'term=value': '%S'", T);
	}
	DISCARD_TEXT(term)
	DISCARD_TEXT(value)
}

#line 132 "inbuild/supervisor-module/Chapter 2/Requirements.w"
semantic_version_number Requirements__semver(text_stream *value, text_stream *errors) {
	semantic_version_number V = VersionNumbers__from_text(value);
	if (VersionNumbers__is_null(V))
		if (Str__len(errors) == 0)
			WRITE_TO(errors, "not a valid version number: '%S'", value);
	return V;
}

#line 144 "inbuild/supervisor-module/Chapter 2/Requirements.w"
void Requirements__write(OUTPUT_STREAM, inbuild_requirement *req) {
	if (req == NULL) { WRITE("<none>"); return; }
	int claused = FALSE;
	if (req->work->genre) {
		if (claused) WRITE(","); claused = TRUE;
		WRITE("genre=%S", req->work->genre->genre_name);
	}
	if (Str__len(req->work->title) > 0) {
		if (claused) WRITE(","); claused = TRUE;
		WRITE("work=%S", req->work->title);
	}
	if (Str__len(req->work->author_name) > 0) {
		if (claused) WRITE(","); claused = TRUE;
		WRITE("author=%S", req->work->author_name);
	}
	if (VersionNumberRanges__is_any_range(req->version_range) == FALSE) {
		if (claused) WRITE(","); claused = TRUE;
		WRITE("range="); VersionNumberRanges__write_range(OUT, req->version_range);
	}
	if (claused == FALSE) WRITE("all");
}

#line 175 "inbuild/supervisor-module/Chapter 2/Requirements.w"
int Requirements__meets(inbuild_edition *edition, inbuild_requirement *req) {
	if (req == NULL) return TRUE;
	if (req->work) {
		if (req->work->genre)
			if (Genres__equivalent(req->work->genre, edition->work->genre) == FALSE)
				return FALSE;
		if (Str__len(req->work->title) > 0)
			if (Str__ne_insensitive(req->work->title, edition->work->title))
				return FALSE;
		if (Str__len(req->work->author_name) > 0)
			if (Str__ne_insensitive(req->work->author_name, edition->work->author_name))
				return FALSE;
	}
	return VersionNumberRanges__in_range(edition->version, req->version_range);
}

#line 196 "inbuild/supervisor-module/Chapter 2/Requirements.w"
int Requirements__trumps(inbuild_requirement *A, inbuild_requirement *B) {
	if (B == NULL) return TRUE;
	if (A == NULL) return FALSE;
	if (B->work) {
		if (B->work->genre)
			if (B->work->genre != A->work->genre)
				return FALSE;
		if (Str__len(B->work->title) > 0)
			if (Str__ne_insensitive(B->work->title, A->work->title))
				return FALSE;
		if (Str__len(B->work->author_name) > 0)
			if (Str__ne_insensitive(B->work->author_name, A->work->author_name))
				return FALSE;
	}
	if (VersionNumberRanges__is_any_range(B->version_range)) return TRUE;
	return FALSE;
}

#line 18 "inbuild/supervisor-module/Chapter 2/Nests.w"
inbuild_nest *Nests__new(pathname *P) {
	inbuild_nest *N = CREATE(inbuild_nest);
	N->location = P;
	N->read_only = FALSE;
	N->tag_value = -1;
	N->deprecated = FALSE;
	return N;
}

#line 41 "inbuild/supervisor-module/Chapter 2/Nests.w"
int Nests__get_tag(inbuild_nest *N) {
	if (N == NULL) return -1;
	return N->tag_value;
}

#line 46 "inbuild/supervisor-module/Chapter 2/Nests.w"
void Nests__set_tag(inbuild_nest *N, int t) {
	if (N == NULL) internal_error("no nest");
	N->tag_value = t;
}

#line 51 "inbuild/supervisor-module/Chapter 2/Nests.w"
text_stream *Nests__tag_name(int t) {
	switch (t) {
		case MATERIALS_NEST_TAG: return TL_IS_5483;
		case EXTERNAL_NEST_TAG: return TL_IS_5484;
		case GENERIC_NEST_TAG: return TL_IS_5485;
		case INTERNAL_NEST_TAG: return TL_IS_5486;
		case EXTENSION_NEST_TAG: return TL_IS_5487;
	}
	return TL_IS_5488;
}

#line 66 "inbuild/supervisor-module/Chapter 2/Nests.w"
void Nests__protect(inbuild_nest *N) {
	N->read_only = TRUE;
}

#line 70 "inbuild/supervisor-module/Chapter 2/Nests.w"
int Nests__is_protected(inbuild_nest *N) {
	if (N == NULL) return FALSE;
	return N->read_only;
}

#line 78 "inbuild/supervisor-module/Chapter 2/Nests.w"
void Nests__deprecate(inbuild_nest *N) {
	N->deprecated = TRUE;
}

#line 82 "inbuild/supervisor-module/Chapter 2/Nests.w"
int Nests__is_deprecated(inbuild_nest *N) {
	if (N == NULL) return FALSE;
	return N->deprecated;
}

#line 88 "inbuild/supervisor-module/Chapter 2/Nests.w"
pathname *Nests__get_location(inbuild_nest *N) {
	if (N == NULL) return NULL;
	return N->location;
}

#line 103 "inbuild/supervisor-module/Chapter 2/Nests.w"
void Nests__add_to_search_sequence(linked_list *search_list, inbuild_nest *N) {
	TEMPORARY_TEXT(NS)
	WRITE_TO(NS, "%p", N->location);
	int already_here = FALSE;
	inbuild_nest *M;
	LOOP_OVER_LINKED_LIST(M, inbuild_nest, search_list) {
		TEMPORARY_TEXT(MS)
		WRITE_TO(NS, "%p", M->location);
		if (Str__eq(NS, MS)) already_here = TRUE;
		DISCARD_TEXT(MS)
	}
	DISCARD_TEXT(NS)
	if (already_here) return;
	ADD_TO_LINKED_LIST(N, inbuild_nest, search_list);
}

#line 132 "inbuild/supervisor-module/Chapter 2/Nests.w"
void Nests__add_search_result(linked_list *results, inbuild_nest *N, inbuild_copy *C,
	inbuild_requirement *req) {
	inbuild_search_result *R = CREATE(inbuild_search_result);
	R->nest = N;
	R->copy = C;
	C->found_by = req;
	if (req == NULL) internal_error("bad search result");
	ADD_TO_LINKED_LIST(R, inbuild_search_result, results);
}

#line 146 "inbuild/supervisor-module/Chapter 2/Nests.w"
void Nests__search_for(inbuild_requirement *req,
	linked_list *search_list, linked_list *results) {
	text_stream *OUT = STDOUT;
	if (supervisor_verbosity >= 3) {
		WRITE("(search for ");
		Requirements__write(OUT, req);
		WRITE(" in ");
		inbuild_nest *N; int c = 0;
		LOOP_OVER_LINKED_LIST(N, inbuild_nest, search_list) {
			if (c++ > 0) WRITE(", ");
			WRITE("%S nest at %p", Nests__tag_name(N->tag_value), N->location);
		}
		WRITE(")\n");
		INDENT;
	}

	inbuild_nest *N;
	LOOP_OVER_LINKED_LIST(N, inbuild_nest, search_list) {
		inbuild_genre *G;
		LOOP_OVER(G, inbuild_genre)
			VOID_METHOD_CALL(G, GENRE_SEARCH_NEST_FOR_MTID, N, req, results);
	}

	if (supervisor_verbosity >= 3) {
		OUTDENT;
		inbuild_search_result *R;
		int c = 1;
		LOOP_OVER_LINKED_LIST(R, inbuild_search_result, results) {
			WRITE("  (Result %d. ", c++);
			Copies__write_copy(OUT, R->copy);
			WRITE(" from %S nest at %p)\n", Nests__tag_name(R->nest->tag_value), R->nest->location);
		}
		WRITE("(search complete with %d result(s))\n", c);
	}
}

#line 186 "inbuild/supervisor-module/Chapter 2/Nests.w"
inbuild_search_result *Nests__search_for_best(inbuild_requirement *req,
	linked_list *search_list) {
	linked_list *L = NEW_LINKED_LIST(inbuild_search_result);
	Nests__search_for(req, search_list, L);
	inbuild_search_result *best = NULL, *search_result; int c = 1, bc = 0;
	LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, L) {
		if (Nests__better_result(search_result, best)) {
			best = search_result; bc = c;
		}
		c++;
	}
	SVEXPLAIN(3, "(best result is %d)\n", bc);
	return best;
}

#line 209 "inbuild/supervisor-module/Chapter 2/Nests.w"
int Nests__better_result(inbuild_search_result *R1, inbuild_search_result *R2) {
	
	if (R1 == NULL) return FALSE;
	if (R2 == NULL) return TRUE;

	
	int o1 = Nests__get_tag(R1->nest);
	int o2 = Nests__get_tag(R2->nest);
	if (o1 < o2) return TRUE;
	if (o1 > o2) return FALSE;

	
	if (VersionNumbers__gt(R1->copy->edition->version, R2->copy->edition->version))
		return TRUE;

	
	return FALSE;
}

#line 19 "inbuild/supervisor-module/Chapter 2/Registries.w"
inbuild_registry *Registries__new(pathname *P) {
	inbuild_registry *N = CREATE(inbuild_registry);
	N->location = P;
	N->nest = Nests__new(Pathnames__down(P, TL_IS_5489));
	N->roster = NULL;
	return N;
}

#line 35 "inbuild/supervisor-module/Chapter 2/Registries.w"
int Registries__read_roster(inbuild_registry *R) {
	if (R == NULL) internal_error("no registry");
	R->roster = NULL;
	filename *F = Filenames__in(R->location, TL_IS_5490);
	if (TextFiles__exists(F) == FALSE) {
		WRITE_TO(STDERR, "%f: roster file does not exist\n", F);
		return FALSE;
	}
	TEMPORARY_TEXT(contents)
	TextFiles__read(F, FALSE, "unable to read file of JSON metadata", TRUE,
		&JSONMetadata__read_metadata_file_helper, NULL, contents);
	text_file_position tfp = TextFiles__at(F, 1);
	JSON_value *obj = JSON__decode(contents, &tfp);
	DISCARD_TEXT(contents)
	if ((obj) && (obj->JSON_type == ERROR_JSONTYPE)) {
		WRITE_TO(STDERR, "%f: JSON syntax error: %S\n", F, obj->if_error);
		return FALSE;
	} else {
		JSON_requirement *req = Registries__requirements();
		linked_list *validation_errors = NEW_LINKED_LIST(text_stream);
		if (JSON__validate(obj, req, validation_errors) == FALSE) {
			text_stream *err;
			LOOP_OVER_LINKED_LIST(err, text_stream, validation_errors) {
				WRITE_TO(STDERR, "%f: metadata did not validate: '%S'\n", F, err);
			}
			return FALSE;
		}
	}
	R->roster = obj;
	return TRUE;
}

#line 71 "inbuild/supervisor-module/Chapter 2/Registries.w"
dictionary *JSON_registry_metadata_requirements = NULL;

#line 73 "inbuild/supervisor-module/Chapter 2/Registries.w"
JSON_requirement *Registries__requirements(void) {
	if (JSON_registry_metadata_requirements == NULL) {
		filename *F = InstalledFiles__filename(REGISTRY_JSON_REQS_IRES);
		JSON_registry_metadata_requirements = JSON__read_requirements_file(NULL, F);
	}
	JSON_requirement *req =
		JSON__look_up_requirements(JSON_registry_metadata_requirements, TL_IS_5491);
	if (req == NULL) internal_error("JSON metadata file did not define <registry-metadata>");
	return req;
}

#line 91 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__build(inbuild_registry *R) {
	if (R == NULL) internal_error("no registry");
	linked_list *ML = NEW_LINKED_LIST(preprocessor_macro);
	
{
#line 115 "inbuild/supervisor-module/Chapter 2/Registries.w"
	Preprocessor__new_macro(ML, TL_IS_5493, TL_IS_5494,
		Registries__include_expander, NULL);
	Preprocessor__new_macro(ML, TL_IS_5495, TL_IS_5496,
		Registries__css_expander, NULL);
	Preprocessor__new_macro(ML, TL_IS_5497, TL_IS_5498,
		Registries__process_expander, NULL);
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5499, TL_IS_5500,
		Registries__section_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5501, TL_IS_5502,
		Registries__subsection_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5503, TL_IS_5504,
		Registries__author_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5505, TL_IS_5506,
		Registries__title_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5507, TL_IS_5508,
		Registries__version_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5509, TL_IS_5510,
		Registries__summary_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5511, TL_IS_5512,
		Registries__thread_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5513, TL_IS_5514,
		Registries__section_mark_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5515, TL_IS_5516,
		Registries__section_title_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5517, TL_IS_5518,
		Registries__subsection_mark_expander, NULL));
	Preprocessor__do_not_suppress_whitespace(
		Preprocessor__new_macro(ML, TL_IS_5519, TL_IS_5520,
		Registries__subsection_title_expander, NULL));
	Preprocessor__new_loop_macro(ML, TL_IS_5521, NULL,
		Registries__sections_expander, NULL);
	Preprocessor__new_loop_macro(ML, TL_IS_5522, TL_IS_5523,
		Registries__subsections_expander, NULL);
	Preprocessor__new_loop_macro(ML, TL_IS_5524, TL_IS_5525,
		Registries__resources_expander, NULL);
	Preprocessor__new_loop_macro(ML, TL_IS_5526, TL_IS_5527,
		Registries__if_forum_thread_expander, NULL);

}
#line 94 "inbuild/supervisor-module/Chapter 2/Registries.w"
;
	pathname *S = Pathnames__down(R->location, TL_IS_5492);
	linked_list *L = Directories__listing(S);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry)) == FALSE) {
			filename *F = Filenames__in(S, entry);
			TEMPORARY_TEXT(EXT)
			Filenames__write_extension(EXT, F);
			if (Str__len(EXT) > 0) {
				filename *T = Filenames__in(R->location, Filenames__get_leafname(F));
				WRITE_TO(STDOUT, "%f -> %f\n", F, T);
				Preprocessor__preprocess(F, T, NULL, ML,
					STORE_POINTER_inbuild_registry(R), '#', UTF8_ENC);
			}
			DISCARD_TEXT(EXT)
		}
	}
}

#line 168 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__include_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *leafname = parameter_values[0];
	filename *prototype = Filenames__in(Pathnames__down(Pathnames__down(R->location, TL_IS_5528), TL_IS_5529), leafname);
	TextFiles__read(prototype, FALSE, "can't open include file",
		TRUE, Registries__scan_line, NULL, PPS);
}

#line 177 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__scan_line(text_stream *line, text_file_position *tfp, void *X) {
	preprocessor_state *PPS = (preprocessor_state *) X;
	WRITE_TO(PPS->dest, "%S\n", line);
}

#line 188 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__process_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *leafname = parameter_values[0];
	filename *prototype = Filenames__in(Pathnames__down(Pathnames__down(R->location, TL_IS_5530), TL_IS_5531), leafname);
	TextFiles__read(prototype, FALSE, "can't open include file",
		TRUE, Preprocessor__scan_line, NULL, PPS);
}

#line 201 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__css_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	text_stream *platform = parameter_values[0];
	filename *prototype = InstalledFiles__filename_for_platform(CSS_SET_BY_PLATFORM_IRES, platform);
	WRITE_TO(PPS->dest, "<style type=\"text/css\">\n");
	WRITE_TO(PPS->dest, "<!--\n");
	TextFiles__read(prototype, FALSE, "can't open include file",
		TRUE, Registries__scan_line, NULL, PPS);
	prototype = InstalledFiles__filename_for_platform(CSS_FOR_STANDARD_PAGES_IRES, platform);
	TextFiles__read(prototype, FALSE, "can't open include file",
		TRUE, Registries__scan_line, NULL, PPS);
	WRITE_TO(PPS->dest, "--></style>\n");
}

#line 220 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__sections_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	Preprocessor__set_loop_var_name(loop, TL_IS_5532);
	JSON_value *sections = JSON__look_up_object(R->roster, TL_IS_5533);
	if (sections == NULL) internal_error("could not find roster sections");
	JSON_value *E;
	int i = 0;
	LOOP_OVER_LINKED_LIST(E, JSON_value, sections->if_list) {
		text_stream *sid = Str__new();
		WRITE_TO(sid, "%d", i++);
		Preprocessor__add_loop_iteration(loop, sid);
	}
}

#line 242 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__subsections_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	text_stream *in = parameter_values[0];
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	Preprocessor__set_loop_var_name(loop, TL_IS_5534);
	JSON_value *sections = JSON__look_up_object(R->roster, TL_IS_5535);
	if (sections == NULL) internal_error("could not find roster sections");
	JSON_value *E;
	int i = 0, j = 0;
	LOOP_OVER_LINKED_LIST(E, JSON_value, sections->if_list) {
		TEMPORARY_TEXT(sid)
		WRITE_TO(sid, "%d", i++);
		JSON_value *subsections = JSON__look_up_object(E, TL_IS_5536);
		if (subsections == NULL) internal_error("could not find roster subsections");
		JSON_value *F;
		LOOP_OVER_LINKED_LIST(F, JSON_value, subsections->if_list) {
			if (Str__eq(sid, in)) {
				text_stream *ssid = Str__new();
				WRITE_TO(ssid, "%d", j);
				Preprocessor__add_loop_iteration(loop, ssid);
			}
			j++;
		}
		DISCARD_TEXT(sid)
	}
}

#line 274 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__resources_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	text_stream *in = parameter_values[0];
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	Preprocessor__set_loop_var_name(loop, TL_IS_5537);
	JSON_value *sections = JSON__look_up_object(R->roster, TL_IS_5538);
	if (sections == NULL) internal_error("could not find roster sections");
	JSON_value *E;
	int j = 0, k = 0;
	LOOP_OVER_LINKED_LIST(E, JSON_value, sections->if_list) {
		JSON_value *subsections = JSON__look_up_object(E, TL_IS_5539);
		if (subsections == NULL) internal_error("could not find roster subsections");
		JSON_value *F;
		LOOP_OVER_LINKED_LIST(F, JSON_value, subsections->if_list) {
			TEMPORARY_TEXT(ssid)
			WRITE_TO(ssid, "%d", j++);
			JSON_value *holdings = JSON__look_up_object(F, TL_IS_5540);
			if (holdings == NULL) internal_error("could not find roster holdings");
			JSON_value *G;
			LOOP_OVER_LINKED_LIST(G, JSON_value, holdings->if_list) {
				if ((Str__eq(in, TL_IS_5541)) || (Str__eq(ssid, in))) {
					text_stream *id = Str__new();
					WRITE_TO(id, "%d", k);
					Preprocessor__add_loop_iteration(loop, id);
				}
				k++;
			}
			DISCARD_TEXT(ssid)
		}
	}
}

#line 311 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__section_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	TEMPORARY_TEXT(section)
	JSON_value *res = Registries__resource_from_textual_id(R, of, section, NULL);
	if (res) WRITE_TO(PPS->dest, "%S", section);
	DISCARD_TEXT(section)
}

#line 324 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__subsection_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	TEMPORARY_TEXT(subsection)
	JSON_value *res = Registries__resource_from_textual_id(R, of, NULL, subsection);
	if (res) WRITE_TO(PPS->dest, "%S", subsection);
	DISCARD_TEXT(subsection)
}

#line 338 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__author_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	text_stream *escape = parameter_values[1];
	JSON_value *res = Registries__resource_from_textual_id(R, of, NULL, NULL);
	if (res) {
		JSON_value *author = JSON__look_up_object(res, TL_IS_5542);
		if (author == NULL) internal_error("could not find author");
		Registries__write_escaped(PPS->dest, author->if_string, escape);
	}
}

#line 355 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__title_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	text_stream *escape = parameter_values[1];
	JSON_value *res = Registries__resource_from_textual_id(R, of, NULL, NULL);
	if (res) {
		JSON_value *title = JSON__look_up_object(res, TL_IS_5543);
		if (title == NULL) internal_error("could not find title");
		Registries__write_escaped(PPS->dest, title->if_string, escape);
	}
}

#line 372 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__version_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	text_stream *escape = parameter_values[1];
	JSON_value *res = Registries__resource_from_textual_id(R, of, NULL, NULL);
	if (res) {
		JSON_value *version = JSON__look_up_object(res, TL_IS_5544);
		if (version == NULL) internal_error("could not find version");
		Registries__write_escaped(PPS->dest, version->if_string, escape);
	}
}

#line 389 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__summary_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	text_stream *escape = parameter_values[1];
	JSON_value *res = Registries__resource_from_textual_id(R, of, NULL, NULL);
	if (res) {
		JSON_value *summary = JSON__look_up_object(res, TL_IS_5545);
		if (summary == NULL) internal_error("could not find summary");
		Registries__write_escaped(PPS->dest, summary->if_string, escape);
	}
}

#line 406 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__thread_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	JSON_value *res = Registries__resource_from_textual_id(R, of, NULL, NULL);
	if (res) {
		JSON_value *thread = JSON__look_up_object(res, TL_IS_5546);
		if (thread) WRITE_TO(PPS->dest, "%d", thread->if_integer);
	}
}

#line 422 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__if_forum_thread_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	text_stream *of_id = parameter_values[0];
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	Preprocessor__set_loop_var_name(loop, TL_IS_5547);
	JSON_value *sections = JSON__look_up_object(R->roster, TL_IS_5548);
	if (sections == NULL) internal_error("could not find roster sections");
	JSON_value *E;
	int k = 0;
	LOOP_OVER_LINKED_LIST(E, JSON_value, sections->if_list) {
		JSON_value *subsections = JSON__look_up_object(E, TL_IS_5549);
		if (subsections == NULL) internal_error("could not find roster subsections");
		JSON_value *F;
		LOOP_OVER_LINKED_LIST(F, JSON_value, subsections->if_list) {
			JSON_value *holdings = JSON__look_up_object(F, TL_IS_5550);
			if (holdings == NULL) internal_error("could not find roster holdings");
			JSON_value *G;
			LOOP_OVER_LINKED_LIST(G, JSON_value, holdings->if_list) {
				TEMPORARY_TEXT(id)
				WRITE_TO(id, "%d", k++);
				if (Str__eq(id, of_id)) {
					JSON_value *thread = JSON__look_up_object(G, TL_IS_5551);
					if (thread) Preprocessor__add_loop_iteration(loop, id);
				}
				DISCARD_TEXT(id)
			}
		}
	}
}

#line 455 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__section_mark_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	TEMPORARY_TEXT(mark)
	JSON_value *section = Registries__section_from_textual_id(R, of, mark);
	if (section) WRITE_TO(PPS->dest, "%S", mark);
	DISCARD_TEXT(mark)
}

#line 468 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__section_title_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	JSON_value *section = Registries__section_from_textual_id(R, of, NULL);
	if (section) {
		JSON_value *title = JSON__look_up_object(section, TL_IS_5552);
		if (title == NULL) internal_error("could not find title");
		WRITE_TO(PPS->dest, "%S", title->if_string);
	}
}

#line 483 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__subsection_mark_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	TEMPORARY_TEXT(mark)
	JSON_value *subsection = Registries__subsection_from_textual_id(R, of, NULL, mark);
	if (subsection) WRITE_TO(PPS->dest, "%S", mark);
	DISCARD_TEXT(mark)
}

#line 496 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__subsection_title_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inbuild_registry *R = RETRIEVE_POINTER_inbuild_registry(PPS->specifics);
	text_stream *of = parameter_values[0];
	JSON_value *subsection = Registries__subsection_from_textual_id(R, of, NULL, NULL);
	if (subsection) {
		JSON_value *title = JSON__look_up_object(subsection, TL_IS_5553);
		if (title == NULL) internal_error("could not find title");
		WRITE_TO(PPS->dest, "%S", title->if_string);
	}
}

#line 517 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__write_escaped(OUTPUT_STREAM, text_stream *text, text_stream *escape) {
	if (Str__eq(escape, TL_IS_5554)) {
		LOOP_THROUGH_TEXT(pos, text) {
			inchar32_t c = Str__get(pos);
			if (c == '\'') {
				PUT('\\');
				PUT('\'');
			} else {
				PUT(c);
			}
		}
	} else if (Str__eq(escape, TL_IS_5555)) {
		LOOP_THROUGH_TEXT(pos, text) {
			inchar32_t c = Str__get(pos);
			if (c == ' ') {
				WRITE("%%20");
			} else {
				PUT(c);
			}
		}
	} else if (Str__eq(escape, TL_IS_5556)) {
		LOOP_THROUGH_TEXT(pos, text) {
			inchar32_t c = Str__get(pos);
			if (c == '\'') {
				PUT('\\');
				PUT('\'');
			} else if (c == ' ') {
				WRITE("%%20");
			} else {
				PUT(c);
			}
		}
	} else if ((Str__eq(escape, TL_IS_5557)) || (Str__len(escape) == 0)) {
		WRITE("%S", text);
	} else WRITE_TO(STDERR, "error: no such escape as '%S'\n", escape);
}

#line 562 "inbuild/supervisor-module/Chapter 2/Registries.w"
JSON_value *Registries__resource_from_textual_id(inbuild_registry *R, text_stream *id,
	text_stream *sectionid, text_stream *subsectionid) {
	if ((R == NULL) || (R->roster == NULL)) internal_error("bad registry");
	JSON_value *sections = JSON__look_up_object(R->roster, TL_IS_5558);
	if (sections == NULL) internal_error("could not find roster sections");
	JSON_value *E;
	int i = 0, j = 0, k = 0;
	LOOP_OVER_LINKED_LIST(E, JSON_value, sections->if_list) {
		JSON_value *subsections = JSON__look_up_object(E, TL_IS_5559);
		if (subsections == NULL) internal_error("could not find roster subsections");
		JSON_value *F;
		LOOP_OVER_LINKED_LIST(F, JSON_value, subsections->if_list) {
			JSON_value *holdings = JSON__look_up_object(F, TL_IS_5560);
			if (holdings == NULL) internal_error("could not find roster holdings");
			JSON_value *G;
			LOOP_OVER_LINKED_LIST(G, JSON_value, holdings->if_list) {
				int match = FALSE;
				TEMPORARY_TEXT(this_id)
				WRITE_TO(this_id, "%d", k);
				if (Str__eq(id, this_id)) match = TRUE;
				DISCARD_TEXT(this_id)
				if (match) {
					WRITE_TO(sectionid, "%d", i);
					WRITE_TO(subsectionid, "%d", j);
					return G;
				}
				k++;
			}
			j++;
		}
		i++;
	}
	WRITE_TO(STDERR, "error: no such resource ID as '%S'\n", id);
	return NULL;
}

#line 603 "inbuild/supervisor-module/Chapter 2/Registries.w"
JSON_value *Registries__section_from_textual_id(inbuild_registry *R, text_stream *sid,
	text_stream *mark) {
	if ((R == NULL) || (R->roster == NULL)) internal_error("bad registry");
	JSON_value *sections = JSON__look_up_object(R->roster, TL_IS_5561);
	if (sections == NULL) internal_error("could not find roster sections");
	JSON_value *E;
	int i = 0;
	LOOP_OVER_LINKED_LIST(E, JSON_value, sections->if_list) {
		int match = FALSE;
		TEMPORARY_TEXT(this_sid)
		WRITE_TO(this_sid, "%d", i);
		if (Str__eq(sid, this_sid)) match = TRUE;
		DISCARD_TEXT(this_sid)
		if (match) {
			WRITE_TO(mark, "%d", i+1);
			return E;
		}
		i++;
	}
	WRITE_TO(STDERR, "error: no such section ID as '%S'\n", sid);
	return NULL;
}

#line 631 "inbuild/supervisor-module/Chapter 2/Registries.w"
JSON_value *Registries__subsection_from_textual_id(inbuild_registry *R, text_stream *ssid,
	text_stream *mark, text_stream *submark) {
	if ((R == NULL) || (R->roster == NULL)) internal_error("bad registry");
	JSON_value *sections = JSON__look_up_object(R->roster, TL_IS_5562);
	if (sections == NULL) internal_error("could not find roster sections");
	JSON_value *E;
	int i = 0, j = 0;
	LOOP_OVER_LINKED_LIST(E, JSON_value, sections->if_list) {
		JSON_value *subsections = JSON__look_up_object(E, TL_IS_5563);
		if (subsections == NULL) internal_error("could not find roster subsections");
		int x = 1;
		JSON_value *F;
		LOOP_OVER_LINKED_LIST(F, JSON_value, subsections->if_list) {
			int match = FALSE;
			TEMPORARY_TEXT(this_ssid)
			WRITE_TO(this_ssid, "%d", j);
			if (Str__eq(ssid, this_ssid)) match = TRUE;
			DISCARD_TEXT(this_ssid)
			if (match) {
				WRITE_TO(mark, "%d", i+1);
				WRITE_TO(submark, "%d.%d", i+1, x);
				return F;
			}
			j++, x++;
		}
		i++;
	}
	WRITE_TO(STDERR, "error: no such subsection ID as '%S'\n", ssid);
	return NULL;
}

#line 676 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__preprocess_HTML(filename *T, filename *F, text_stream *platform) {
	linked_list *ML = NEW_LINKED_LIST(preprocessor_macro);
	Preprocessor__new_macro(ML, TL_IS_5564, TL_IS_5565,
		Registries__preprocess_css_expander, NULL);
	TEMPORARY_TEXT(variant)
	Filenames__write_unextended_leafname(variant, F);
	WRITE_TO(variant, "-%S", platform);
	Filenames__write_extension(variant, F);
	filename *variant_F = Filenames__in(Filenames__up(F), variant);
	if (TextFiles__exists(variant_F)) F = variant_F;
	DISCARD_TEXT(variant)
	WRITE_TO(STDOUT, "%f -> %f\n", F, T);
	Preprocessor__preprocess(F, T, NULL, ML,
		STORE_POINTER_text_stream(platform), '#', UTF8_ENC);
}

#line 692 "inbuild/supervisor-module/Chapter 2/Registries.w"
void Registries__preprocess_css_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	text_stream *platform = parameter_values[0];
	if (Str__len(platform) == 0) platform = RETRIEVE_POINTER_text_stream(PPS->specifics);
	filename *prototype = InstalledFiles__filename_for_platform(CSS_SET_BY_PLATFORM_IRES, platform);
	WRITE_TO(PPS->dest, "<style type=\"text/css\">\n");
	WRITE_TO(PPS->dest, "<!--\n");
	TextFiles__read(prototype, FALSE, "can't open include file",
		TRUE, Registries__scan_line, NULL, PPS);
	prototype = InstalledFiles__filename_for_platform(CSS_FOR_STANDARD_PAGES_IRES, platform);
	TextFiles__read(prototype, FALSE, "can't open include file",
		TRUE, Registries__scan_line, NULL, PPS);
	WRITE_TO(PPS->dest, "--></style>\n");
}

#line 14 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
void JSONMetadata__read_metadata_file(inbuild_copy *C, filename *F,
	text_stream *repairing_title, text_stream *repairing_author) {
	JSON_requirement *req = JSONMetadata__requirements();
	TEMPORARY_TEXT(contents)
	TextFiles__read(F, FALSE, "unable to read file of JSON metadata", TRUE,
		&JSONMetadata__read_metadata_file_helper, NULL, contents);
	SVEXPLAIN(2, "(read JSON metadata file found at %f)\n", F);
	text_file_position tfp = TextFiles__at(F, 1);
	JSON_value *obj = JSON__decode(contents, &tfp);
	if ((obj) && (obj->JSON_type == ERROR_JSONTYPE)) {
		
{
#line 46 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	TEMPORARY_TEXT(err)
	WRITE_TO(err, "the metadata contains a syntax error: '%S'", obj->if_error);
	Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
	DISCARD_TEXT(err)

}
#line 24 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
		return;
	} else {
		if (req) 
{
#line 52 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	linked_list *validation_errors = NEW_LINKED_LIST(text_stream);
	if (JSON__validate(obj, req, validation_errors) == FALSE) {
		text_stream *err;
		LOOP_OVER_LINKED_LIST(err, text_stream, validation_errors) {
			TEMPORARY_TEXT(msg)
			WRITE_TO(msg, "the metadata did not validate: '%S'", err);
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, msg));
			DISCARD_TEXT(msg)
		}
		return;
	}

}
#line 27 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
	}
	DISCARD_TEXT(contents)
	C->metadata_record = obj;
	
{
#line 65 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	JSON_value *is = JSON__look_up_object(obj, TL_IS_5568);
	JSON_value *type = JSON__look_up_object(is, TL_IS_5569);
	if (type) 
{
#line 81 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	text_stream *type_text = type->if_string;
	text_stream *required_text = TL_IS_5574;
	if (C->edition->work->genre == kit_genre) required_text = TL_IS_5575;
	if (C->edition->work->genre == extension_genre) required_text = TL_IS_5576;
	if (C->edition->work->genre == extension_bundle_genre) required_text = TL_IS_5577;
	if (C->edition->work->genre == language_genre) required_text = TL_IS_5578;
	if (C->edition->work->genre == project_file_genre) required_text = TL_IS_5579;
	if (C->edition->work->genre == project_bundle_genre) required_text = TL_IS_5580;
	if (Str__ne(type_text, required_text)) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "the metadata misidentifies the type as '%S', but it should be '%S'",
			type_text, required_text);
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, msg));
		DISCARD_TEXT(msg)
	}
	JSON_value *kit_details = JSON__look_up_object(obj, TL_IS_5581);
	if ((kit_details) && (Str__ne(type_text, TL_IS_5582))) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "the metadata contains kit-details but is not for a kit");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}
	JSON_value *extension_details = JSON__look_up_object(obj, TL_IS_5583);
	if ((extension_details) && (Str__ne(type_text, TL_IS_5584))) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "the metadata contains extension-details but is not for an extension");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}
	JSON_value *language_details = JSON__look_up_object(obj, TL_IS_5585);
	if ((language_details) && (Str__ne(type_text, TL_IS_5586))) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "the metadata contains language-details but is not for a language");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}
	JSON_value *project_details = JSON__look_up_object(obj, TL_IS_5587);
	if ((project_details) && (Str__ne(type_text, TL_IS_5588))) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "the metadata contains project-details but is not for a project");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}

}
#line 67 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
	JSON_value *title = JSON__look_up_object(is, TL_IS_5570);
	if (title) 
{
#line 126 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	WRITE_TO(repairing_title, "%S", title->if_string);
	if (Str__ne(title->if_string, C->edition->work->title)) {
		if (repairing_title) {
			;
		} else {
			TEMPORARY_TEXT(err)
			if (Str__len(C->edition->work->title) > 0)
				WRITE_TO(err, "the metadata says the title is '%S' when it should be '%S'",
					title->if_string, C->edition->work->title);
			else
				WRITE_TO(err, "the metadata says the title is '%S' but it is untitled",
					title->if_string);
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}

}
#line 69 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
	JSON_value *author = JSON__look_up_object(is, TL_IS_5571);
	if (author) 
{
#line 144 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	WRITE_TO(repairing_author, "%S", author->if_string);
	if (Str__ne(author->if_string, C->edition->work->author_name)) {
		if (repairing_author) {
			;
		} else {
			TEMPORARY_TEXT(err)
			if (Str__len(C->edition->work->author_name) > 0)
				WRITE_TO(err, "the metadata says the author is '%S' when it should be '%S'",
					author->if_string, C->edition->work->author_name);
			else
				WRITE_TO(err, "the metadata says the author is '%S', but it has no author",
					author->if_string);
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}

}
#line 71 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
	JSON_value *version = JSON__look_up_object(is, TL_IS_5572);
	if (version) 
{
#line 165 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	semantic_version_number V = VersionNumbers__from_text(version->if_string);
	if (VersionNumbers__is_null(V)) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot read version number '%S'", version->if_string);
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	} else {
		C->edition->version = VersionNumbers__from_text(version->if_string);
	}

}
#line 73 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
	JSON_value *version_range = JSON__look_up_object(is, TL_IS_5573);
	if (version_range) 
{
#line 176 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	TEMPORARY_TEXT(err)
	WRITE_TO(err, "the metadata should specify an exact version, not a range");
	Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
	DISCARD_TEXT(err)

}
#line 75 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;

}
#line 31 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
	
{
#line 186 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	JSON_value *needs = JSON__look_up_object(obj, TL_IS_5589);
	if (needs) {
		JSON_value *E;
		LOOP_OVER_LINKED_LIST(E, JSON_value, needs->if_list) {
			JSON_value *if_clause = JSON__look_up_object(E, TL_IS_5590);
			JSON_value *unless_clause = JSON__look_up_object(E, TL_IS_5591);
			JSON_value *needs_clause = JSON__look_up_object(E, TL_IS_5592);
			if ((if_clause) && (unless_clause)) {
				TEMPORARY_TEXT(err)
				WRITE_TO(err, "cannot give both 'if' and 'unless' in same requirement");
				Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
				DISCARD_TEXT(err)
			}
			JSONMetadata__not_both(C, if_clause, TL_IS_5593);
			JSONMetadata__not_both(C, unless_clause, TL_IS_5594);
			JSONMetadata__not_both(C, needs_clause, TL_IS_5595);
		}
	}

}
#line 32 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
	JSON_value *compatibility = JSON__look_up_object(obj, TL_IS_5566);
	if (compatibility) 
{
#line 237 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
	compatibility_specification *CS = Compatibility__from_text(compatibility->if_string);
	if (CS) C->edition->compatibility = CS;
	else {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot read compatibility '%S'", compatibility->if_string);
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}

}
#line 34 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
;
	JSON_value *rights = JSON__look_up_object(C->metadata_record, TL_IS_5567);
	if (rights) Licences__from_JSON(C->licence, rights);
}

#line 39 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
void JSONMetadata__read_metadata_file_helper(text_stream *text, text_file_position *tfp,
	void *v_state) {
	text_stream *contents = (text_stream *) v_state;
	WRITE_TO(contents, "%S\n", text);
}

#line 208 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
void JSONMetadata__not_both(inbuild_copy *C, JSON_value *clause, text_stream *where) {
	if (clause) {
		JSON_value *version = JSON__look_up_object(clause, TL_IS_5596);
		JSON_value *version_range = JSON__look_up_object(clause, TL_IS_5597);
		if ((version) && (version_range)) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "%S specifies both a version and a version-range", where);
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
		if (version) {
			semantic_version_number V = VersionNumbers__from_text(version->if_string);
			if (VersionNumbers__is_null(V)) {
				TEMPORARY_TEXT(err)
				WRITE_TO(err, "cannot read version '%S' in %S", version->if_string, where);
				Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
				DISCARD_TEXT(err)
			}
		}
		if (version_range) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "'version-range' is not yet supported in %S", where);
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}
}

#line 251 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
dictionary *JSON_resource_metadata_requirements = NULL;

#line 253 "inbuild/supervisor-module/Chapter 2/JSON Metadata.w"
JSON_requirement *JSONMetadata__requirements(void) {
	if (JSON_resource_metadata_requirements == NULL) {
		filename *F = InstalledFiles__filename(RESOURCE_JSON_REQS_IRES);
		if (TextFiles__exists(F) == FALSE) return NULL;
		JSON_resource_metadata_requirements = JSON__read_requirements_file(NULL, F);
	}
	JSON_requirement *req =
		JSON__look_up_requirements(JSON_resource_metadata_requirements, TL_IS_5598);
	if (req == NULL) internal_error("JSON metadata file did not define <resource-metadata>");
	return req;
}

#line 27 "inbuild/supervisor-module/Chapter 2/Licences.w"
inbuild_licence *Licences__new(inbuild_copy *copy) {
	inbuild_licence *licence = CREATE(inbuild_licence);
	licence->standard_licence = NULL;
	licence->on_copy = copy;
	licence->rights_owner = TL_IS_5599;
	licence->copyright_year = 1970;
	licence->revision_year = 0;
	licence->origin_URL = NULL;
	licence->rights_history = NULL;
	licence->read_from_JSON = FALSE;
	licence->discussed_in_source = FALSE;
	licence->modified = FALSE;
	return licence;
}

#line 47 "inbuild/supervisor-module/Chapter 2/Licences.w"
void Licences__from_JSON(inbuild_licence *licence, JSON_value *legal_metadata) {
	JSON_value *id = JSON__look_up_object(legal_metadata, TL_IS_5600);
	JSON_value *owner = JSON__look_up_object(legal_metadata, TL_IS_5601);
	JSON_value *date = JSON__look_up_object(legal_metadata, TL_IS_5602);
	JSON_value *rev_date = JSON__look_up_object(legal_metadata, TL_IS_5603);
	JSON_value *url = JSON__look_up_object(legal_metadata, TL_IS_5604);
	JSON_value *rights = JSON__look_up_object(legal_metadata, TL_IS_5605);

	if ((id == NULL) || (owner == NULL) || (date == NULL)) return;

	licence->read_from_JSON = TRUE;

	inbuild_copy *C = licence->on_copy;

	licence->standard_licence = NULL;
	if (Str__ne(id->if_string, TL_IS_5606)) {
		licence->standard_licence = LicenceData__from_SPDX_id(id->if_string);
		if (licence->standard_licence == NULL) {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the licence '%S', given in JSON metadata, is not an SPDX standard licence code",
				id->if_string);
			Copies__attach_error(C, CopyErrors__new_T(MALFORMED_LICENCE_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		} else if (licence->standard_licence->deprecated) {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the licence '%S', is a valid SPDX code but for a licence now deprecated",
				id->if_string);
			Copies__attach_error(C, CopyErrors__new_T(MALFORMED_LICENCE_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}

	licence->rights_owner = Str__duplicate(owner->if_string);
	if (Str__len(licence->rights_owner) == 0)
		Copies__attach_error(C, CopyErrors__new_T(
			MALFORMED_LICENCE_CE, -1, TL_IS_5607));

	licence->copyright_year = date->if_integer;
	if ((licence->copyright_year < 1970) || (licence->copyright_year >= 10000)) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text,
			"the date '%d' needs to be a four-digit year after 1970", date->if_integer);
		Copies__attach_error(C, CopyErrors__new_T(MALFORMED_LICENCE_CE, -1, error_text));
		DISCARD_TEXT(error_text)
		licence->copyright_year = 1970;
	}

	licence->revision_year = 0;
	if (rev_date) {
		licence->revision_year = rev_date->if_integer;
		if ((licence->revision_year <= licence->copyright_year) ||
			(licence->revision_year >= 10000)) {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the revision date '%d' needs to be a four-digit year after the date",
				rev_date->if_integer);
			Copies__attach_error(C, CopyErrors__new_T(MALFORMED_LICENCE_CE, -1, error_text));
			DISCARD_TEXT(error_text)
			licence->revision_year = 0;
		}
	}

	if (url) licence->origin_URL = Str__duplicate(url->if_string);
	else licence->origin_URL = NULL;

	if (rights) licence->rights_history = Str__duplicate(rights->if_string);
	else licence->rights_history = NULL;

	licence->modified = FALSE;
}

#line 124 "inbuild/supervisor-module/Chapter 2/Licences.w"
JSON_value *Licences__to_JSON(inbuild_licence *licence) {
	if (licence == NULL) internal_error("not a licence");

	JSON_value *licence_object = JSON__new_object();
	if (licence->standard_licence == NULL)
		JSON__add_to_object(licence_object, TL_IS_5608,
			JSON__new_string(TL_IS_5609));
	else
		JSON__add_to_object(licence_object, TL_IS_5610,
			JSON__new_string(licence->standard_licence->SPDX_id));

	JSON__add_to_object(licence_object, TL_IS_5611,
		JSON__new_string(licence->rights_owner));

	JSON__add_to_object(licence_object, TL_IS_5612,
		JSON__new_number(licence->copyright_year));
	if (licence->revision_year > 0)
		JSON__add_to_object(licence_object, TL_IS_5613,
			JSON__new_number(licence->revision_year));

	if (Str__len(licence->origin_URL) > 0)
		JSON__add_to_object(licence_object, TL_IS_5614,
			JSON__new_string(licence->origin_URL));

	if (Str__len(licence->rights_history) > 0)
		JSON__add_to_object(licence_object, TL_IS_5615,
			JSON__new_string(licence->rights_history));

	return licence_object;
}

#line 158 "inbuild/supervisor-module/Chapter 2/Licences.w"
void Licences__set_licence(inbuild_licence *licence, open_source_licence *osl) {
	if (licence->standard_licence != osl) {
		licence->standard_licence = osl;
		licence->modified = TRUE;
	}
}

#line 165 "inbuild/supervisor-module/Chapter 2/Licences.w"
void Licences__set_owner(inbuild_licence *licence, text_stream *owner) {
	if (Str__ne(licence->rights_owner, owner)) {
		licence->rights_owner = Str__duplicate(owner);
		licence->modified = TRUE;
	}
}

#line 172 "inbuild/supervisor-module/Chapter 2/Licences.w"
void Licences__set_date(inbuild_licence *licence, int date) {
	if (licence->copyright_year != date) {
		licence->copyright_year = date;
		licence->modified = TRUE;
	}
}

#line 179 "inbuild/supervisor-module/Chapter 2/Licences.w"
void Licences__set_revision_date(inbuild_licence *licence, int date) {
	if (licence->revision_year != date) {
		licence->revision_year = date;
		licence->modified = TRUE;
	}
}

#line 186 "inbuild/supervisor-module/Chapter 2/Licences.w"
void Licences__set_origin_URL(inbuild_licence *licence, text_stream *URL) {
	if (Str__ne(licence->origin_URL, URL)) {
		licence->origin_URL = Str__duplicate(URL);
		licence->modified = TRUE;
	}
}

#line 193 "inbuild/supervisor-module/Chapter 2/Licences.w"
void Licences__set_rights_history(inbuild_licence *licence, text_stream *rights_history) {
	if (Str__ne(licence->rights_history, rights_history)) {
		licence->rights_history = Str__duplicate(rights_history);
		licence->modified = TRUE;
	}
}

#line 56 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
build_vertex *Graphs__file_vertex(filename *F) {
	build_vertex *V = CREATE(build_vertex);
	V->type = FILE_VERTEX;
	V->build_edges = NEW_LINKED_LIST(build_vertex);
	V->use_edges = NEW_LINKED_LIST(build_vertex);

	V->as_copy = NULL;
	V->as_file = F;
	V->as_requirement = NULL;

	V->source_source = NULL;
	V->as_source_file = NULL;

	V->last_described_in_generation = -1;

	V->build_result = NOT_APPLICABLE; 
	V->last_built_in_generation = -1; 
	V->always_build_this = FALSE;
	V->always_build_dependencies = FALSE;
	V->never_build_this = FALSE;
	V->script = BuildScripts__new();
	return V;
}

#line 80 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
build_vertex *Graphs__req_vertex(inbuild_requirement *R) {
	if (R == NULL) internal_error("no requirement");
	build_vertex *V = Graphs__file_vertex(NULL);
	V->type = REQUIREMENT_VERTEX;
	V->as_requirement = R;
	return V;
}

#line 92 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
build_vertex *Graphs__copy_vertex(inbuild_copy *C) {
	if (C == NULL) internal_error("no copy");
	if (C->vertex) internal_error("already set");
	C->vertex = Graphs__file_vertex(NULL);
	C->vertex->type = COPY_VERTEX;
	C->vertex->as_copy = C;
	return C->vertex;
}

#line 105 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
void Graphs__need_this_to_build(build_vertex *from, build_vertex *to) {
	if (from == NULL) internal_error("no from");
	if (to == NULL) internal_error("no to");
	if (from == to) internal_error("graph node depends on itself");
	build_vertex *V;
	LOOP_OVER_LINKED_LIST(V, build_vertex, from->build_edges)
		if (V == to) return;
	ADD_TO_LINKED_LIST(to, build_vertex, from->build_edges);
}

#line 115 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
void Graphs__need_this_to_use(build_vertex *from, build_vertex *to) {
	if (from == NULL) internal_error("no from");
	if (to == NULL) internal_error("no to");
	if (from == to) internal_error("graph node depends on itself");
	build_vertex *V;
	LOOP_OVER_LINKED_LIST(V, build_vertex, from->use_edges)
		if (V == to) return;
	ADD_TO_LINKED_LIST(to, build_vertex, from->use_edges);
}

#line 129 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
int Graphs__can_be_built(build_vertex *V) {
	if (BuildScripts__script_length(V->script) > 0) return TRUE;
	return FALSE;
}

#line 139 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
int no_desc_generations = 1;
void Graphs__describe(OUTPUT_STREAM, build_vertex *V, int recurse) {
	Graphs__describe_r(OUT, 0, V, recurse, NULL, NOT_APPLICABLE, no_desc_generations++);
}
void Graphs__describe_r(OUTPUT_STREAM, int depth, build_vertex *V,
	int recurse, pathname *stem, int following_build_edge, int description_round) {
	for (int i=0; i<depth; i++) WRITE("  ");
	if (following_build_edge == TRUE) WRITE("--build-> ");
	if (following_build_edge == FALSE) WRITE("--use---> ");
	Graphs__describe_vertex(OUT, V);
	WRITE(" ");
	TEMPORARY_TEXT(T)
	switch (V->type) {
		case COPY_VERTEX: Copies__write_copy(T, V->as_copy); break;
		case REQUIREMENT_VERTEX: Requirements__write(T, V->as_requirement); break;
		case FILE_VERTEX: WRITE("%f", V->as_file); break;
	}
	TEMPORARY_TEXT(S)
	WRITE_TO(S, "%p", stem);
	if (Str__prefix_eq(T, S, Str__len(S))) {
		WRITE("... "); Str__substr(OUT, Str__at(T, Str__len(S)), Str__end(T));
	} else {
		WRITE("%S", T);
	}
	DISCARD_TEXT(S)
	DISCARD_TEXT(T)
	if (V->last_described_in_generation == description_round) { WRITE(" q.v.\n"); return; }
	V->last_described_in_generation = description_round;
	WRITE("\n");
	
{
#line 182 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
	if ((V->type == COPY_VERTEX) && (supervisor_verbosity > 0)) {
		for (int i=0; i<depth; i++) WRITE("  ");
		WRITE("        > at ");
		inbuild_copy *C = V->as_copy;
		if ((C) && (C->location_if_file)) WRITE("%f", C->location_if_file);
		if ((C) && (C->location_if_path)) WRITE("%p", C->location_if_path);
		WRITE("\n");
	}

}
#line 168 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
;
	if (recurse) {
		if (V->as_copy) stem = V->as_copy->location_if_path;
		if (V->as_file)
			stem = Filenames__up(V->as_file);
		build_vertex *W;
		LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
			Graphs__describe_r(OUT, depth+1, W, TRUE, stem, TRUE, description_round);
		LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
			Graphs__describe_r(OUT, depth+1, W, TRUE, stem, FALSE, description_round);
	}
}

#line 192 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
void Graphs__describe_vertex(OUTPUT_STREAM, build_vertex *V) {
	if (V == NULL) WRITE("<none>");
	else switch (V->type) {
		case COPY_VERTEX: WRITE("[c%d]", V->allocation_id); break;
		case REQUIREMENT_VERTEX: WRITE("[r%d]", V->allocation_id); break;
		case FILE_VERTEX: WRITE("[f%d]", V->allocation_id); break;
	}
}

#line 204 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
int unique_graph_scan_count = 1;
int Graphs__get_unique_graph_scan_count(void) {
	return unique_graph_scan_count++;
}

#line 209 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
void Graphs__show_needs(OUTPUT_STREAM, build_vertex *V, int uses_only, int paths) {
	Graphs__show_needs_r(OUT, V, 0, 0, uses_only, paths, Graphs__get_unique_graph_scan_count());
}

#line 213 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
void Graphs__show_needs_r(OUTPUT_STREAM, build_vertex *V,
	int depth, int true_depth, int uses_only, int paths, int scan_count) {
	if (V->type == COPY_VERTEX) {
		inbuild_copy *C = V->as_copy;
		if (C->last_scanned != scan_count) {
			C->last_scanned = scan_count;
			for (int i=0; i<depth; i++) WRITE("  ");
			WRITE("%S: ", C->edition->work->genre->genre_name);
			Copies__write_copy(OUT, C);
			WRITE("\n");
			if (paths) 
{
#line 251 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
	for (int i=0; i<depth; i++) WRITE("  ");
	int L = Str__len(C->edition->work->genre->genre_name) + 2;
	for (int i=0; i<L; i++) WRITE(" ");
	if ((C) && (C->location_if_file)) WRITE("at %f", C->location_if_file);
	else if ((C) && (C->location_if_path)) WRITE("at %p", C->location_if_path);
	else WRITE("?unlocated");
	WRITE("\n");

}
#line 223 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
;
		}
		depth++;
	}
	if (V->type == REQUIREMENT_VERTEX) {
		if (paths == FALSE) for (int i=0; i<depth; i++) WRITE("  ");
		WRITE("missing %S: ", V->as_requirement->work->genre->genre_name);
		Works__write(OUT, V->as_requirement->work);
		if (VersionNumberRanges__is_any_range(V->as_requirement->version_range) == FALSE) {
			WRITE(", need version in range ");
			VersionNumberRanges__write_range(OUT, V->as_requirement->version_range);
		} else {
			WRITE(", any version will do");
		}
		WRITE("\n");
		depth++;
	}
	build_vertex *W;
	if (uses_only == FALSE)
		LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
			Graphs__show_needs_r(OUT, W, depth, true_depth+1, uses_only, paths, scan_count);
	if ((V->type == COPY_VERTEX) && ((true_depth > 0) || (uses_only))) {
		LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
			Graphs__show_needs_r(OUT, W, depth, true_depth+1, uses_only, paths, scan_count);
	}
}

#line 262 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
int Graphs__show_missing(OUTPUT_STREAM, build_vertex *V, int uses_only) {
	return Graphs__show_missing_r(OUT, V, 0, uses_only);
}

#line 266 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
int Graphs__show_missing_r(OUTPUT_STREAM, build_vertex *V,
	int true_depth, int uses_only) {
	int N = 0;
	if (V->type == REQUIREMENT_VERTEX) {
		WRITE("missing %S: ", V->as_requirement->work->genre->genre_name);
		Works__write(OUT, V->as_requirement->work);
		if (VersionNumberRanges__is_any_range(V->as_requirement->version_range) == FALSE) {
			WRITE(", need version in range ");
			VersionNumberRanges__write_range(OUT, V->as_requirement->version_range);
		} else {
			WRITE(", any version will do");
		}
		WRITE("\n");
		N = 1;
	}
	build_vertex *W;
	if (uses_only == FALSE)
		LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
			N += Graphs__show_missing_r(OUT, W, true_depth+1, uses_only);
	if ((V->type == COPY_VERTEX) && ((true_depth > 0) || (uses_only))) {
		LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
			N += Graphs__show_missing_r(OUT, W, true_depth+1, uses_only);
	}
	return N;
}

#line 300 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
void Graphs__archive(OUTPUT_STREAM, build_vertex *V, inbuild_nest *N,
	build_methodology *BM) {
	Graphs__archive_r(OUT, V, 0, N, BM);
}

#line 305 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
void Graphs__archive_r(OUTPUT_STREAM, build_vertex *V, int true_depth, inbuild_nest *N,
	build_methodology *BM) {
	if (V->type == COPY_VERTEX) {
		inbuild_copy *C = V->as_copy;
		if ((Genres__stored_in_nests(C->edition->work->genre)) &&
			((Str__ne(C->edition->work->title, TL_IS_5616)) ||
				(Str__len(C->edition->work->author_name) > 0)))
			
{
#line 327 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
	WRITE("%S: ", C->edition->work->genre->genre_name);
	Copies__write_copy(OUT, C);

	pathname *P = C->location_if_path;
	if (C->location_if_file) P = Filenames__up(C->location_if_file);
	TEMPORARY_TEXT(nl)
	TEMPORARY_TEXT(cl)
	WRITE_TO(nl, "%p/", N->location);
	WRITE_TO(cl, "%p/", P);
	if (Str__prefix_eq(cl, nl, Str__len(nl))) {
		WRITE(" -- already there\n");
	} else {
		WRITE(" -- archiving\n");
		Copies__copy_to(C, N, TRUE, BM);
	}
	DISCARD_TEXT(nl)
	DISCARD_TEXT(cl)

}
#line 312 "inbuild/supervisor-module/Chapter 3/Build Graphs.w"
;
	}
	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
		Graphs__archive_r(OUT, W, true_depth+1, N, BM);
	if ((V->type == COPY_VERTEX) && (true_depth > 0)) {
		LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
			Graphs__archive_r(OUT, W, true_depth+1, N, BM);
	}
}

#line 33 "inbuild/supervisor-module/Chapter 3/Build Methodology.w"
build_methodology *BuildMethodology__new(pathname *tools_path, int tangled, int meth) {
	build_methodology *BM = CREATE(build_methodology);
	BM->methodology = meth;
	pathname *inter_path = tools_path;
	if (tangled) {
		inter_path = Pathnames__down(inter_path, TL_IS_5617);
		inter_path = Pathnames__down(inter_path, TL_IS_5618);
	}
	BM->to_inter = Filenames__in(inter_path, TL_IS_5619);
	pathname *inform6_path = tools_path;
	if (tangled) {
		inform6_path = Pathnames__down(inform6_path, TL_IS_5620);
		inform6_path = Pathnames__down(inform6_path, TL_IS_5621);
	}
	BM->to_inform6 = Filenames__in(inform6_path, TL_IS_5622);
	pathname *inform7_path = tools_path;
	if (tangled) {
		inform7_path = Pathnames__down(inform7_path, TL_IS_5623);
		inform7_path = Pathnames__down(inform7_path, TL_IS_5624);
	}
	BM->to_inform7 = Filenames__in(inform7_path, TL_IS_5625);
	pathname *inblorb_path = tools_path;
	if (tangled) {
		inblorb_path = Pathnames__down(inblorb_path, TL_IS_5626);
		inblorb_path = Pathnames__down(inblorb_path, TL_IS_5627);
	}
	BM->to_inblorb = Filenames__in(inblorb_path, TL_IS_5628);
	return BM;
}

#line 68 "inbuild/supervisor-module/Chapter 3/Build Methodology.w"
build_methodology *BuildMethodology__stay_in_current_process(void) {
	return BuildMethodology__new(NULL, FALSE, INTERNAL_METHODOLOGY);
}

#line 20 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
time_t IncrementalBuild__timestamp(build_vertex *V) {
	switch (V->type) {
		case FILE_VERTEX:
			return Filenames__timestamp(V->as_file);
		case COPY_VERTEX:
			if (V->as_copy->location_if_file)
				return Filenames__timestamp(V->as_copy->location_if_file);
			return IncrementalBuild__time_of_latest_build_dependency(V);
		default:
			return Platform__never_time();
	}
}

#line 42 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
int IncrementalBuild__timecmp(time_t t1, time_t t2) {
	if (t1 == Platform__never_time()) {
		if (t2 == Platform__never_time()) return 0;
		return -1;
	}
	if (t2 == Platform__never_time()) {
		return 1;
	}
	if (t1 == t2) return 0;
	if (difftime(t1, t2) > 0) return 1;
	return -1;
}

#line 58 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
time_t IncrementalBuild__time_of_latest_build_dependency(build_vertex *V) {
	time_t latest = Platform__never_time();

	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges) {
		time_t t = IncrementalBuild__timestamp(W);
		if (IncrementalBuild__timecmp(t, latest) > 0) latest = t;
	}

	return latest;
}

#line 73 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
time_t IncrementalBuild__time_of_latest_use_dependency(build_vertex *V) {
	time_t latest = Platform__never_time();

	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges) {
		time_t t = IncrementalBuild__timestamp(W);
		if (IncrementalBuild__timecmp(t, latest) > 0) latest = t;
	}

	return latest;
}

#line 95 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
int IncrementalBuild__build(OUTPUT_STREAM, build_vertex *V, build_methodology *meth) {
	return IncrementalBuild__begin_recursion(OUT,
		BUILD_DEPENDENCIES_MATTER_GB, V, meth);
}
int IncrementalBuild__rebuild(OUTPUT_STREAM, build_vertex *V, build_methodology *meth) {
	return IncrementalBuild__begin_recursion(OUT,
		BUILD_DEPENDENCIES_MATTER_GB + IGNORE_TIMESTAMPS_GB, V, meth);
}

#line 107 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
int trace_ibg = FALSE;
void IncrementalBuild__enable_trace(void) {
	trace_ibg = TRUE;
}

#line 120 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
int no_build_generations = 0;
int IncrementalBuild__begin_recursion(OUTPUT_STREAM, int gb, build_vertex *V,
	build_methodology *BM) {
	int changes = 0;
	text_stream *T = NULL;
	if (trace_ibg) T = STDOUT;
	no_build_generations++;
	WRITE_TO(T, "Incremental build %d:\n", no_build_generations);
	int rv = IncrementalBuild__recurse(OUT, T, gb, V, BM, &changes,
		no_build_generations, Supervisor__shared_nest_list());
	WRITE_TO(T, "%d change(s)\n", changes);
	return rv;
}

#line 134 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
int IncrementalBuild__recurse(OUTPUT_STREAM, text_stream *T, int gb, build_vertex *V,
	build_methodology *BM, int *changes, int generation, linked_list *search_list) {
	if (T) {
		WRITE_TO(T, "Visit %c%c%c: ",
			(gb & BUILD_DEPENDENCIES_MATTER_GB)?'b':'.',
			(gb & USE_DEPENDENCIES_MATTER_GB)?'u':'.',
			(gb & IGNORE_TIMESTAMPS_GB)?'i':'.');
		Graphs__describe(T, V, FALSE);
	}

	if (V->last_built_in_generation == generation) return V->build_result;
	int rv = TRUE;
	
{
#line 168 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
	if (V->as_copy) {
		inform_project *proj = Projects__from_copy(V->as_copy);
		if (proj) search_list = Projects__nest_list(proj);
	}

	if (T) STREAM_INDENT(T);
	if (gb & BUILD_DEPENDENCIES_MATTER_GB) 
{
#line 185 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
	int b = gb | USE_DEPENDENCIES_MATTER_GB;
	if (b & FOR_ONE_GENERATION_IGNORE_TIMESTAMPS_GB) b -= FOR_ONE_GENERATION_IGNORE_TIMESTAMPS_GB;
	if (V->always_build_dependencies) b |= FOR_ONE_GENERATION_IGNORE_TIMESTAMPS_GB;
	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
		if (rv)
			rv = IncrementalBuild__recurse(OUT, T,
				b, W, BM, changes, generation, search_list);

}
#line 174 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
;
	if (gb & USE_DEPENDENCIES_MATTER_GB) 
{
#line 195 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
	int b = gb | USE_DEPENDENCIES_MATTER_GB;
	if (b & FOR_ONE_GENERATION_IGNORE_TIMESTAMPS_GB) b -= FOR_ONE_GENERATION_IGNORE_TIMESTAMPS_GB;
	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
		if (rv)
			rv = IncrementalBuild__recurse(OUT, T,
				b | USE_DEPENDENCIES_MATTER_GB, W, BM, changes, generation, search_list);

}
#line 175 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
;
	if (T) STREAM_OUTDENT(T);
	if ((rv) && (Graphs__can_be_built(V))) 
{
#line 206 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
	int needs_building = FALSE;
	if ((gb & IGNORE_TIMESTAMPS_GB) || (gb & FOR_ONE_GENERATION_IGNORE_TIMESTAMPS_GB) ||
		(V->always_build_this)) {
		WRITE_TO(T, "Ignoring timestamps and simply building: ");
		Graphs__describe(T, V, FALSE);
		needs_building = TRUE;
	} else {
		if (V->never_build_this) {
			WRITE_TO(T, "Ignoring timestamps and simply trusting: ");
			Graphs__describe(T, V, FALSE);
		} else {
			
{
#line 238 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
	time_t last_up_to_date_at = IncrementalBuild__timestamp(V);
	if (last_up_to_date_at == Platform__never_time())
		needs_building = TRUE;
	else {
		if (T) { WRITE_TO(T, "Last built at: %s\n", ctime(&last_up_to_date_at)); }
		if (gb & BUILD_DEPENDENCIES_MATTER_GB) {
			time_t t = IncrementalBuild__time_of_latest_build_dependency(V);
			if (T) { WRITE_TO(T, "Most recent build dependency: %s\n", ctime(&t)); }
			if (IncrementalBuild__timecmp(t, last_up_to_date_at) >= 0)
				needs_building = TRUE;
		}
		if (gb & USE_DEPENDENCIES_MATTER_GB) {
			time_t t = IncrementalBuild__time_of_latest_use_dependency(V);
			if (T) { WRITE_TO(T, "Most recent use dependency: %s\n", ctime(&t)); }
			if (IncrementalBuild__timecmp(t, last_up_to_date_at) >= 0)
				needs_building = TRUE;
		}
	}

}
#line 217 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
;
		}
	}

	if (needs_building) {
		if (T) { WRITE_TO(T, "Build: "); Graphs__describe(T, V, FALSE); }
		(*changes)++;
		rv = BuildScripts__execute(V, V->script, BM, search_list);
	} else {
		if (T) { WRITE_TO(T, "No build\n"); }
	}

}
#line 177 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
;

}
#line 146 "inbuild/supervisor-module/Chapter 3/Incremental Building.w"
;
	V->build_result = rv;
	V->last_built_in_generation = generation;
	return rv;
}

#line 15 "inbuild/supervisor-module/Chapter 3/Build Scripts.w"
build_script *BuildScripts__new(void) {
	build_script *BS = CREATE(build_script);
	BS->steps = NEW_LINKED_LIST(build_step);
	return BS;
}

#line 21 "inbuild/supervisor-module/Chapter 3/Build Scripts.w"
void BuildScripts__add_step(build_script *BS, build_step *S) {
	ADD_TO_LINKED_LIST(S, build_step, BS->steps);
}

#line 25 "inbuild/supervisor-module/Chapter 3/Build Scripts.w"
int BuildScripts__script_length(build_script *BS) {
	if (BS == NULL) return 0;
	return LinkedLists__len(BS->steps);
}

#line 35 "inbuild/supervisor-module/Chapter 3/Build Scripts.w"
int BuildScripts__execute(build_vertex *V, build_script *BS, build_methodology *BM,
	linked_list *search_list) {
	int rv = TRUE;
	build_step *S;
	LOOP_OVER_LINKED_LIST(S, build_step, BS->steps)
		if (rv)
			rv = BuildSteps__execute(V, S, BM, search_list);
	return rv;
}

#line 17 "inbuild/supervisor-module/Chapter 3/Build Steps.w"
build_skill *BuildSteps__new_skill(text_stream *name) {
	build_skill *S = CREATE(build_skill);
	S->name = Str__duplicate(name);
	S->methods = Methods__new_set();
	return S;
}

#line 58 "inbuild/supervisor-module/Chapter 3/Build Steps.w"
build_step *BuildSteps__attach(build_vertex *vertex, build_skill *to_do,
	int rel, target_vm *VM, inter_architecture *arch, inbuild_copy *assoc) {
	build_step *S = CREATE(build_step);
	S->what_to_do = to_do;
	S->vertex = vertex;
	S->for_vm = VM;
	S->for_arch = arch;
	if ((VM) && (arch == NULL)) S->for_arch = TargetVMs__get_architecture(VM);
	S->for_release = rel;
	S->associated_copy = assoc;
	BuildScripts__add_step(vertex->script, S);
	return S;
}

#line 78 "inbuild/supervisor-module/Chapter 3/Build Steps.w"
int BuildSteps__execute(build_vertex *V, build_step *S, build_methodology *BM,
	linked_list *search_list) {
	int rv = TRUE;
	TEMPORARY_TEXT(command)
	
{
#line 92 "inbuild/supervisor-module/Chapter 3/Build Steps.w"
	VOID_METHOD_CALL(S->what_to_do, BUILD_SKILL_COMMAND_MTID, S, command, BM, search_list);
	if (Str__len(command) > 0) rv = BuildSteps__shell(command, BM);

}
#line 82 "inbuild/supervisor-module/Chapter 3/Build Steps.w"
;
	
{
#line 96 "inbuild/supervisor-module/Chapter 3/Build Steps.w"
	if (BM->methodology == INTERNAL_METHODOLOGY) {
		int returned = 0;
		INT_METHOD_CALL(returned, S->what_to_do, BUILD_SKILL_INTERNAL_MTID, S, BM, search_list);
		if (returned != TRUE) rv = FALSE;
	}

}
#line 83 "inbuild/supervisor-module/Chapter 3/Build Steps.w"
;
	#ifndef CORE_MODULE
	if (rv == FALSE) WRITE_TO(STDERR, "Build failed at '%S'\n", command);
	#endif
	DISCARD_TEXT(command)
	return rv;
}

#line 107 "inbuild/supervisor-module/Chapter 3/Build Steps.w"
int BuildSteps__shell(text_stream *command, build_methodology *BM) {
	int rv = TRUE;
	#ifndef CORE_MODULE
	WRITE_TO(STDOUT, "%S\n", command);
	#endif
	if (BM->methodology == SHELL_METHODOLOGY)
		rv = (Shell__run(command) == 0)?TRUE:FALSE;
	return rv;
}

#line 11 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
build_skill *build_kit_using_inter_skill = NULL;
build_skill *code_generate_using_inter_skill = NULL;

#line 14 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
void InterSkill__create(void) {
	build_kit_using_inter_skill =
		BuildSteps__new_skill(TL_IS_5629);
	METHOD_ADD(build_kit_using_inter_skill, BUILD_SKILL_COMMAND_MTID,
		InterSkill__build_kit_via_shell);
	METHOD_ADD(build_kit_using_inter_skill, BUILD_SKILL_INTERNAL_MTID,
		InterSkill__build_kit_internally);

	code_generate_using_inter_skill =
		BuildSteps__new_skill(TL_IS_5630);
	METHOD_ADD(code_generate_using_inter_skill, BUILD_SKILL_INTERNAL_MTID,
		InterSkill__code_generate_internally);
}

#line 31 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
int InterSkill__build_kit_via_shell(build_skill *skill, build_step *S,
	text_stream *command, build_methodology *BM, linked_list *search_list) {
	inter_architecture *A = S->for_arch;
	if (A == NULL) internal_error("no architecture given");
	pathname *kit_path = S->associated_copy->location_if_path;
	Shell__quote_file(command, BM->to_inter);
	WRITE_TO(command, "-architecture %S ", Architectures__to_codename(A));
	WRITE_TO(command, "-build-kit ");
	Shell__quote_path(command, kit_path);
	return TRUE;
}

#line 51 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
int echo_kit_building = FALSE;
void InterSkill__echo_kit_building(void) {
	echo_kit_building = TRUE;
}

#line 56 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
int InterSkill__build_kit_internally(build_skill *skill, build_step *S,
	build_methodology *BM, linked_list *search_list) {
	#ifdef PIPELINE_MODULE
	inter_architecture *A = S->for_arch;
	if (A == NULL) internal_error("no architecture given");

	pathname *kit_path = S->associated_copy->location_if_path;
	dictionary *pipeline_vars = ParsingPipelines__basic_dictionary(NULL);
	filename *pipeline_as_file =
		InterSkill__filename_of_pipeline(TL_IS_5631, search_list);
	if (pipeline_as_file == NULL) {
		Errors__nowhere("build-kit pipeline could not be found");
		return FALSE;
	}

	filename *assim = Architectures__canonical_binary(kit_path, A);
	filename *assim_t = Architectures__canonical_textual(kit_path, A);
	TEMPORARY_TEXT(fullname)
	WRITE_TO(fullname, "%f", assim);
	Str__copy(Dictionaries__create_text(pipeline_vars, TL_IS_5632), fullname);
	Str__clear(fullname);
	WRITE_TO(fullname, "%f", assim_t);
	Str__copy(Dictionaries__create_text(pipeline_vars, TL_IS_5633), fullname);
	DISCARD_TEXT(fullname)
	Str__copy(Dictionaries__create_text(pipeline_vars, TL_IS_5634),
		Pathnames__directory_name(kit_path));

	inter_pipeline *SS =
		ParsingPipelines__from_file(pipeline_as_file, pipeline_vars, search_list);
	if (SS) {
		inter_architecture *saved_A = PipelineModule__get_architecture();
		PipelineModule__set_architecture_to(A);
		if (echo_kit_building)
			WRITE_TO(STDOUT, "(Building %S for architecture %S)\n",
				S->associated_copy->edition->work->title,
				Architectures__to_codename(A));
		#ifdef CORE_MODULE
		SourceProblems__kit_notification(S->associated_copy->edition->work->title,
			Architectures__to_codename(A));
		#endif
		linked_list *requirements_list = NEW_LINKED_LIST(attachment_instruction);
		I6Errors__reset_count();
		RunningPipelines__run(NULL, SS, NULL, S->associated_copy->location_if_path,
			requirements_list, S->for_vm, FALSE);
		PipelineModule__set_architecture_to(saved_A);
		#ifdef CORE_MODULE
		SourceProblems__kit_notification(NULL, NULL);
		#endif
		return (I6Errors__errors_occurred())?FALSE:TRUE;
	} else {
		Errors__nowhere("build-kit pipeline could not be parsed");
		return FALSE;
	}
	#endif
	return FALSE;
}

#line 113 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
filename *InterSkill__filename_of_pipeline(text_stream *name, linked_list *search_list) {
	inbuild_requirement *req =
		Requirements__any_version_of(
			Works__new(pipeline_genre, name, NULL));
	inbuild_search_result *R = Nests__search_for_best(req, search_list);
	if (R == NULL) return NULL;
	return R->copy->location_if_file;
}

#line 131 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
inform_project *interskill_associated_project = NULL;
int interskill_debugging_flag = FALSE;

#line 134 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
int InterSkill__code_generate_internally(build_skill *skill, build_step *S,
	build_methodology *BM, linked_list *search_list) {
	inform_project *project = Projects__from_copy(S->associated_copy);
	if (project == NULL) internal_error("no project");
	#ifdef PIPELINE_MODULE
	clock_t back_end = clock();
	interskill_associated_project = project;
	PipelineModule__set_architecture(
		Architectures__to_codename(
			TargetVMs__get_architecture(S->for_vm)));
	Str__copy(Dictionaries__create_text(pipeline_vars, TL_IS_5635), TL_IS_5636);
	Str__copy(Dictionaries__create_text(pipeline_vars, TL_IS_5637),
		Filenames__get_leafname(S->vertex->as_file));
	if (interskill_debugging_flag)
		Str__copy(Dictionaries__create_text(pipeline_vars, TL_IS_5638), TL_IS_5639);

	filename *F = inter_pipeline_file;
	if (F == NULL) {
		inbuild_requirement *req =
			Requirements__any_version_of(
				Works__new(pipeline_genre, inter_pipeline_name, NULL));
		inbuild_search_result *R = Nests__search_for_best(req, search_list);
		if (R == NULL) {
			Errors__with_text("inter pipeline '%S' could not be found",
				inter_pipeline_name);
			return FALSE;
		}
		F = R->copy->location_if_file;
	}
	inter_pipeline *pipeline = ParsingPipelines__from_file(F, pipeline_vars, search_list);
	if (pipeline == NULL) {
		Errors__nowhere("inter pipeline file could not be parsed");
		return FALSE;
	}
	RunningPipelines__run(Filenames__up(S->vertex->as_file), pipeline, Emit__tree(), NULL,
		Projects__list_of_attachment_instructions(project), S->for_vm, FALSE);

	LOG("Back end elapsed time: %dcs\n",
		((int) (clock() - back_end)) / ((int) (CLOCKS_PER_SEC/100)));
	#ifdef CORE_MODULE
	Hierarchy__log();
	return TRUE;
	#endif
	#endif
	#ifndef CORE_MODULE
	return FALSE;
	#endif
	interskill_associated_project = NULL;
}

#line 184 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
inform_project *InterSkill__get_associated_project(void) {
	return interskill_associated_project;
}

#line 188 "inbuild/supervisor-module/Chapter 3/Inter Skill.w"
void InterSkill__set_debugging(void) {
	interskill_debugging_flag = TRUE;
}

#line 9 "inbuild/supervisor-module/Chapter 3/Inform7 Skill.w"
build_skill *compile_using_inform7_skill = NULL;

#line 11 "inbuild/supervisor-module/Chapter 3/Inform7 Skill.w"
void Inform7Skill__create(void) {
	compile_using_inform7_skill =
		BuildSteps__new_skill(TL_IS_5640);
	METHOD_ADD(compile_using_inform7_skill, BUILD_SKILL_COMMAND_MTID,
		Inform7Skill__inform7_via_shell);
	METHOD_ADD(compile_using_inform7_skill, BUILD_SKILL_INTERNAL_MTID,
		Inform7Skill__inform7_internally);
}

#line 20 "inbuild/supervisor-module/Chapter 3/Inform7 Skill.w"
int Inform7Skill__inform7_via_shell(build_skill *skill, build_step *S,
	text_stream *command, build_methodology *BM, linked_list *search_list) {
	inform_project *project = Projects__from_copy(S->associated_copy);
	if (project == NULL) internal_error("no project");

	Shell__quote_file(command, BM->to_inform7);

	WRITE_TO(command, "-format=%S ", TargetVMs__get_full_format_text(S->for_vm));

	inbuild_nest *N;
	linked_list *L = Projects__nest_list(project);
	LOOP_OVER_LINKED_LIST(N, inbuild_nest, L) {
		switch (Nests__get_tag(N)) {
			case MATERIALS_NEST_TAG: continue;
			case EXTENSION_NEST_TAG: continue;
			case EXTERNAL_NEST_TAG:
				if (Nests__is_deprecated(N)) WRITE_TO(command, "-deprecated-external ");
				else WRITE_TO(command, "-external ");
				break;
			case GENERIC_NEST_TAG: WRITE_TO(command, "-nest "); break;
			case INTERNAL_NEST_TAG: WRITE_TO(command, "-internal "); break;
			default: internal_error("mystery nest");
		}
		Shell__quote_path(command, N->location);
	}

	WRITE_TO(command, "-project ");
	Shell__quote_path(command, S->associated_copy->location_if_path);
	return TRUE;
}

#line 59 "inbuild/supervisor-module/Chapter 3/Inform7 Skill.w"
int Inform7Skill__inform7_internally(build_skill *skill, build_step *S,
	build_methodology *BM, linked_list *search_list) {
	inform_project *project = Projects__from_copy(S->associated_copy);
	if (project == NULL) internal_error("no project");

	if (S->associated_copy->edition->work->genre == project_bundle_genre)
		Pathnames__create_in_file_system(Projects__materials_path(project));
	#ifdef CORE_MODULE
	return Task__carry_out(S);
	#endif
	#ifndef CORE_MODULE
	return FALSE;
	#endif
}

#line 10 "inbuild/supervisor-module/Chapter 3/Inform6 Skill.w"
build_skill *compile_using_inform6_skill = NULL;

#line 12 "inbuild/supervisor-module/Chapter 3/Inform6 Skill.w"
void Inform6Skill__create(void) {
	compile_using_inform6_skill =
		BuildSteps__new_skill(TL_IS_5641);
	METHOD_ADD(compile_using_inform6_skill, BUILD_SKILL_COMMAND_MTID,
		Inform6Skill__inform6_via_shell);
}

#line 19 "inbuild/supervisor-module/Chapter 3/Inform6 Skill.w"
int Inform6Skill__inform6_via_shell(build_skill *skill, build_step *S,
	text_stream *command, build_methodology *BM, linked_list *search_list) {
	Shell__quote_file(command, BM->to_inform6);

	inform_project *project = Projects__from_copy(S->associated_copy);
	if (project == NULL) internal_error("no project");

	pathname *build = Pathnames__down(project->as_copy->location_if_path, TL_IS_5642);
	filename *inf_F = Filenames__in(build, TL_IS_5643);

	WRITE_TO(command, "-kE2S");
	if (TargetVMs__debug_enabled((S->for_vm))) WRITE_TO(command, "D");
	text_stream *ext = TargetVMs__get_unblorbed_extension(S->for_vm);
	if (Str__eq(ext, TL_IS_5644)) ext = TL_IS_5645;
	WRITE_TO(command, "w%S ", ext);

	Shell__quote_file(command, inf_F);
	Shell__quote_file(command, S->vertex->as_file);
	return TRUE;
}

#line 6 "inbuild/supervisor-module/Chapter 3/Inblorb Skill.w"
build_skill *package_using_inblorb_skill = NULL;

#line 8 "inbuild/supervisor-module/Chapter 3/Inblorb Skill.w"
void InblorbSkill__create(void) {
	package_using_inblorb_skill =
		BuildSteps__new_skill(TL_IS_5646);
	METHOD_ADD(package_using_inblorb_skill, BUILD_SKILL_COMMAND_MTID,
		InblorbSkill__inblorb_via_shell);
}

#line 15 "inbuild/supervisor-module/Chapter 3/Inblorb Skill.w"
int InblorbSkill__inblorb_via_shell(build_skill *skill, build_step *S,
	text_stream *command, build_methodology *BM, linked_list *search_list) {
	inform_project *project = Projects__from_copy(S->associated_copy);
	if (project == NULL) internal_error("no project");

	Shell__quote_file(command, BM->to_inblorb);
	filename *blurb = Filenames__in(S->associated_copy->location_if_path,
		TL_IS_5647);
	Shell__quote_file(command, blurb);
	Shell__quote_file(command, S->vertex->as_file);
	return TRUE;
}

#line 20 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__start(void) {
	extension_genre = Genres__new(TL_IS_5648, TL_IS_5649, TRUE);
	Genres__place_in_class(extension_genre, 1);
	METHOD_ADD(extension_genre, GENRE_WRITE_WORK_MTID, ExtensionManager__write_work);
	METHOD_ADD(extension_genre, GENRE_CLAIM_AS_COPY_MTID, ExtensionManager__claim_as_copy);
	METHOD_ADD(extension_genre, GENRE_SEARCH_NEST_FOR_MTID, ExtensionManager__search_nest_for);
	METHOD_ADD(extension_genre, GENRE_COPY_TO_NEST_MTID, ExtensionManager__copy_to_nest);
	METHOD_ADD(extension_genre, GENRE_READ_SOURCE_TEXT_FOR_MTID, ExtensionManager__read_source_text_for);
	METHOD_ADD(extension_genre, GENRE_BUILDING_SOON_MTID, ExtensionManager__building_soon);
	METHOD_ADD(extension_genre, GENRE_DOCUMENT_MTID, ExtensionManager__document);
	METHOD_ADD(extension_genre, GENRE_MODERNISE_MTID, ExtensionManager__modernise);
}

#line 33 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__write_work(inbuild_genre *gen, OUTPUT_STREAM, inbuild_work *work) {
	WRITE("%X", work);
}

#line 40 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
pathname *ExtensionManager__path_within_nest(inbuild_nest *N) {
	if (N == NULL) internal_error("no nest");
	return Pathnames__down(N->location, TL_IS_5650);
}

#line 49 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
inform_extension *ExtensionManager__from_copy(inbuild_copy *C) {
	if ((C) && (C->edition->work->genre == extension_genre)) {
		return RETRIEVE_POINTER_inform_extension(C->metadata);
	}
	return NULL;
}

#line 56 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
dictionary *ext_copy_cache = NULL;
inbuild_copy *ExtensionManager__new_copy(filename *F, inbuild_nest *N) {
	if (ext_copy_cache == NULL) ext_copy_cache = Dictionaries__new(16, FALSE);
	TEMPORARY_TEXT(key)
	WRITE_TO(key, "%f", F);
	inbuild_copy *C = NULL;
	if (Dictionaries__find(ext_copy_cache, key))
		C = Dictionaries__read_value(ext_copy_cache, key);
	if (C == NULL) {
		C = Copies__new_in_file(
				Editions__new(
					Works__new(extension_genre, TL_IS_5651, TL_IS_5652),
					VersionNumbers__null()),
				F, N);
		Extensions__scan(C);
		Dictionaries__create(ext_copy_cache, key);
		Dictionaries__write_value(ext_copy_cache, key, C);
	}
	DISCARD_TEXT(key)
	return C;
}

#line 90 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__claim_as_copy(inbuild_genre *gen, inbuild_copy **C,
	text_stream *arg, text_stream *ext, int directory_status) {
	if (directory_status == TRUE) return;
	if (Str__eq_insensitive(ext, TL_IS_5653)) {
		filename *F = Filenames__from_text(arg);
		*C = ExtensionManager__claim_file_as_copy(F, NULL);
	}
}

#line 99 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
inbuild_copy *ExtensionManager__claim_file_as_copy(filename *F, inbuild_nest *N) {
	if (TextFiles__exists(F) == FALSE) return NULL;
	return ExtensionManager__new_copy(F, N);
}

#line 123 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__search_nest_for(inbuild_genre *gen, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
	if ((req->work->genre) && (Genres__equivalent(req->work->genre, extension_genre) == FALSE))
		return;
	pathname *P = ExtensionManager__path_within_nest(N);
	if (Str__len(req->work->author_name) > 0) {
		linked_list *L = Directories__listing(P);
		text_stream *entry;
		LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
			if (Platform__is_folder_separator(Str__get_last_char(entry))) {
				Str__delete_last_character(entry);
				if ((Str__ne(entry, TL_IS_5654)) &&
					(Str__eq_insensitive(entry, req->work->author_name))) {
					pathname *Q = Pathnames__down(P, entry);
					ExtensionManager__search_nest_for_r(Q, N, req, search_results, FALSE);
				}
			}
		}
	} else {
		ExtensionManager__search_nest_for_r(P, N, req, search_results, TRUE);
	}
}

#line 146 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__search_nest_for_r(pathname *P, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results, int recurse) {
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			Str__delete_last_character(entry);
			if ((recurse) && (Str__ne(entry, TL_IS_5655)) && (Str__ne(entry, TL_IS_5656))) {
				pathname *Q = Pathnames__down(P, entry);
				ExtensionManager__search_nest_for_r(Q, N, req, search_results, TRUE);
			}
		} else {
			filename *F = Filenames__in(P, entry);
			ExtensionManager__search_nest_for_single_file(F, N, req, search_results);
		}
	}
}

#line 164 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__search_nest_for_single_file(filename *F, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
	TEMPORARY_TEXT(fext)
	Filenames__write_extension(fext, F);
	if ((Str__eq_insensitive(fext, TL_IS_5657)) &&
		(Str__get_first_char(Filenames__get_leafname(F)) != '.')) {
		inbuild_copy *C = ExtensionManager__claim_file_as_copy(F, N);
		if ((C) && (Requirements__meets(C->edition, req))) {
			Nests__add_search_result(search_results, N, C, req);
		}
	}
	DISCARD_TEXT(fext)
}

#line 183 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
filename *ExtensionManager__filename_in_nest(inbuild_nest *N, inbuild_edition *E) {
	pathname *EX = ExtensionManager__path_within_nest(N);
	TEMPORARY_TEXT(leaf)
	Editions__write_canonical_leaf(leaf, E);
	WRITE_TO(leaf, ".i7x");
	filename *F = Filenames__in(
		Pathnames__down(EX, E->work->author_name), leaf);
	DISCARD_TEXT(leaf)
	return F;
}

#line 194 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
int ExtensionManager__copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N,
	int syncing, build_methodology *meth) {
	filename *F = ExtensionManager__filename_in_nest(N, C->edition);

	if (TextFiles__exists(F)) {
		if (syncing == FALSE) { Copies__overwrite_error(C, N); return 1; }
	} else {
		if (meth->methodology == DRY_RUN_METHODOLOGY) {
			TEMPORARY_TEXT(command)
			WRITE_TO(command, "mkdir -p ");
			Shell__quote_path(command, Filenames__up(F));
			WRITE_TO(STDOUT, "%S\n", command);
			DISCARD_TEXT(command)
		} else {
			Pathnames__create_in_file_system(N->location);
			Pathnames__create_in_file_system(Pathnames__down(N->location, TL_IS_5658));
			Pathnames__create_in_file_system(Filenames__up(F));
		}
	}

	int rv = 0;
	if (meth->methodology == DRY_RUN_METHODOLOGY) {
		TEMPORARY_TEXT(command)
		WRITE_TO(command, "cp -f ");
		Shell__quote_file(command, C->location_if_file);
		Shell__quote_file(command, F);
		WRITE_TO(STDOUT, "%S\n", command);
		DISCARD_TEXT(command)
	} else {
		Filenames__copy_file(C->location_if_file, F);
	}
	return rv;
}

#line 243 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__building_soon(inbuild_genre *gen, inbuild_copy *C, build_vertex **V) {
	ExtensionManager__ensure_graphed(C);
	*V = C->vertex;
}

#line 248 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__ensure_graphed(inbuild_copy *C) {
	Extensions__construct_graph(ExtensionManager__from_copy(C));
	build_vertex *V;
	LOOP_OVER_LINKED_LIST(V, build_vertex, C->vertex->use_edges)
		if (ExtensionManager__from_copy(V->as_copy))
			ExtensionManager__ensure_graphed(V->as_copy);
}

#line 259 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__read_source_text_for(inbuild_genre *G, inbuild_copy *C) {
	Extensions__read_source_text_for(ExtensionManager__from_copy(C));
}

#line 266 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
void ExtensionManager__document(inbuild_genre *gen, inbuild_copy *C, pathname *dest,
	filename *sitemap) {
	Extensions__document(Extensions__from_copy(C), dest, sitemap);
}

#line 274 "inbuild/supervisor-module/Chapter 4/Extension Manager.w"
int ExtensionManager__modernise(inbuild_genre *gen, inbuild_copy *C, text_stream *OUT) {
	return Extensions__modernise(Extensions__from_copy(C), OUT);
}

#line 10 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__start(void) {
	extension_bundle_genre = Genres__new(TL_IS_5659, TL_IS_5660, TRUE);
	Genres__place_in_class(extension_bundle_genre, 1);
	METHOD_ADD(extension_bundle_genre, GENRE_WRITE_WORK_MTID, ExtensionBundleManager__write_work);
	METHOD_ADD(extension_bundle_genre, GENRE_CLAIM_AS_COPY_MTID, ExtensionBundleManager__claim_as_copy);
	METHOD_ADD(extension_bundle_genre, GENRE_SEARCH_NEST_FOR_MTID, ExtensionBundleManager__search_nest_for);
	METHOD_ADD(extension_bundle_genre, GENRE_COPY_TO_NEST_MTID, ExtensionBundleManager__copy_to_nest);
	METHOD_ADD(extension_bundle_genre, GENRE_CONSTRUCT_GRAPH_MTID, ExtensionBundleManager__construct_graph);
	METHOD_ADD(extension_bundle_genre, GENRE_BUILDING_SOON_MTID, ExtensionBundleManager__building_soon);
	METHOD_ADD(extension_bundle_genre, GENRE_DOCUMENT_MTID, ExtensionBundleManager__document);
	METHOD_ADD(extension_bundle_genre, GENRE_READ_SOURCE_TEXT_FOR_MTID, ExtensionBundleManager__read_source_text_for);
	METHOD_ADD(extension_bundle_genre, GENRE_MODERNISE_MTID, ExtensionBundleManager__modernise);
}

#line 24 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__write_work(inbuild_genre *gen, OUTPUT_STREAM, inbuild_work *work) {
	WRITE("%S", work->title);
}

#line 31 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
pathname *ExtensionBundleManager__path_within_nest(inbuild_nest *N) {
	if (N == NULL) internal_error("no nest");
	return Pathnames__down(N->location, TL_IS_5661);
}

#line 40 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
inform_extension *ExtensionBundleManager__from_copy(inbuild_copy *C) {
	if ((C) && (C->edition->work->genre == extension_bundle_genre)) {
		return RETRIEVE_POINTER_inform_extension(C->metadata);
	}
	return NULL;
}

#line 47 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
dictionary *eb_copy_cache = NULL;
inbuild_copy *ExtensionBundleManager__new_copy(text_stream *name, pathname *P,
	inbuild_nest *N, semantic_version_number apparent_V, int force_renaming) {
	if (eb_copy_cache == NULL) eb_copy_cache = Dictionaries__new(16, FALSE);
	TEMPORARY_TEXT(key)
	WRITE_TO(key, "%p", P);
	inbuild_copy *C = NULL;
	if (Dictionaries__find(eb_copy_cache, key))
		C = Dictionaries__read_value(eb_copy_cache, key);
	if (C == NULL) {
		inbuild_work *work = Works__new_raw(extension_bundle_genre,
			Str__duplicate(name),
			Str__duplicate(Pathnames__directory_name(Pathnames__up(P))));
		inbuild_edition *edition = Editions__new(work, VersionNumbers__null());
		C = Copies__new_in_path(edition, P, N);
		Extensions__scan(C);

		if ((force_renaming == FALSE) &&
			(VersionNumbers__ne(apparent_V, C->edition->version)))
			force_renaming = TRUE;

		if ((force_renaming == FALSE) &&
			(Str__ne(name, C->edition->work->title)))
			force_renaming = TRUE;

		if (force_renaming == TRUE) {
			TEMPORARY_TEXT(new_name)
			TEMPORARY_TEXT(new_version)
			WRITE_TO(new_version, "%v", &(C->edition->version));
			LOOP_THROUGH_TEXT(pos, new_version)
				if (Str__get(pos) == '.')
					Str__put(pos, '_');
			WRITE_TO(new_name, "%S-v%S.i7xd", C->edition->work->title, new_version);
			if (Extensions__rename_directory(P, new_name)) {
				Str__clear(key);
				WRITE_TO(key, "%p", P);
				apparent_V = C->edition->version;
				name = C->edition->work->title;
			}
			DISCARD_TEXT(new_name)
			DISCARD_TEXT(new_version)
		}

		Dictionaries__create(eb_copy_cache, key);
		Dictionaries__write_value(eb_copy_cache, key, C);
		if (VersionNumbers__is_null(apparent_V)) {
			if (Nests__get_tag(N) != INTERNAL_NEST_TAG) {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"an extension in directory format must have a directory name ending "
					"'-vN.i7xd', giving the version number: for example, "
					"'Advanced Algebra-v2_3_6.i7xd'");
				Copies__attach_error(C, CopyErrors__new_T(EXT_BAD_DIRNAME_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
		} else if (VersionNumbers__ne(apparent_V, C->edition->version)) {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the version number '%v' is not the one implied by the directory "
				"name '%S', which would be '%v'",
				&(C->edition->version), Pathnames__directory_name(P), &apparent_V);
			Copies__attach_error(C, CopyErrors__new_T(EXT_BAD_DIRNAME_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}
	DISCARD_TEXT(key)
	return C;
}

#line 126 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__claim_as_copy(inbuild_genre *gen, inbuild_copy **C,
	text_stream *arg, text_stream *ext, int directory_status) {
	if (directory_status == FALSE) return;
	pathname *P = Pathnames__from_text(arg);
	*C = ExtensionBundleManager__claim_folder_as_copy(P, NULL);
}

#line 137 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__dismantle_name(text_stream *name,
	text_stream *to_title, text_stream *to_ext, semantic_version_number *to_V) {
	TEMPORARY_TEXT(ext)
	TEMPORARY_TEXT(title)
	int pos = Str__len(name) - 1, dotpos = -1;
	while (pos >= 0) {
		inchar32_t c = Str__get_at(name, pos);
		if (Platform__is_folder_separator(c)) break;
		if (c == '.') dotpos = pos;
		pos--;
	}
	if (dotpos >= 0) {
		Str__substr(ext, Str__at(name, dotpos+1), Str__end(name));
		Str__substr(title, Str__start(name), Str__at(name, dotpos));
	} else {
		WRITE_TO(title, "%S", name);
	}
	semantic_version_number V = VersionNumbers__null();
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, title, U"(%c+)-v([0-9_]+)")) {
		Str__clear(title);
		WRITE_TO(title, "%S", mr.exp[0]);
		LOOP_THROUGH_TEXT(pos, mr.exp[1])
			if (Str__get(pos) == '_')
				Str__put(pos, '.');
		V = VersionNumbers__from_text(mr.exp[1]);
	}
	Regexp__dispose_of(&mr);
	Str__copy(to_title, title);
	Str__copy(to_ext, ext);
	if (to_V) *to_V = V;
	DISCARD_TEXT(ext)
	DISCARD_TEXT(title)
}

#line 172 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
inbuild_copy *ExtensionBundleManager__claim_folder_as_copy(pathname *P, inbuild_nest *N) {
	inbuild_copy *C = NULL;
	if (Directories__exists(P)) {
		filename *canary = Filenames__in(P, TL_IS_5662);
		TEMPORARY_TEXT(ext)
		TEMPORARY_TEXT(title)
		semantic_version_number V = VersionNumbers__null();
		ExtensionBundleManager__dismantle_name(Pathnames__directory_name(P), title, ext, &V);
		if ((Str__eq_insensitive(ext, TL_IS_5663)) || (TextFiles__exists(canary))) {
			if (Extensions__alternative_source_file(P) == NULL) {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the extension directory '%S' does not contain any source text "
					"(which should be in a '.i7x' file inside a 'Source' subdirectory)",
					Pathnames__directory_name(P));
				Copies__attach_error(C, CopyErrors__new_T(EXT_BAD_DIRNAME_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			} else {
				int force_renaming = NOT_APPLICABLE;
				int save_repair_mode = repair_mode;
				if (Nests__get_tag(N) == MATERIALS_NEST_TAG) repair_mode = TRUE;
				if (repair_mode) force_renaming = FALSE;
				if (Str__eq_insensitive(ext, TL_IS_5664) == FALSE) {
					if (Nests__get_tag(N) == MATERIALS_NEST_TAG) {
						force_renaming = TRUE;
					} else {
						TEMPORARY_TEXT(error_text)
						WRITE_TO(error_text,
							"the extension directory '%S' needs to have the extension '.i7xd' added to its name",
							Pathnames__directory_name(P));
						Copies__attach_error(C, CopyErrors__new_T(EXT_BAD_DIRNAME_CE, -1, error_text));
						DISCARD_TEXT(error_text)
					}
				}
				C = ExtensionBundleManager__new_copy(title, P, N, V, force_renaming);
				
{
#line 218 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			TEMPORARY_TEXT(subdir)
			WRITE_TO(subdir, "%S", entry);
			Str__delete_last_character(subdir);
			if (Str__eq(subdir, TL_IS_5665)) {
				
{
#line 256 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
	filename *canonical = Extensions__main_source_file(C);
	pathname *Q = Pathnames__down(P, subdir);
	linked_list *L = Directories__listing(Q);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
		} else {
			if (Str__eq(entry, Filenames__get_leafname(canonical))) continue;
			if (Str__ends_with(entry, TL_IS_5670)) continue;
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the 'Source' subdirectory of the extension directory '%S' contains a "
				"file called '%S', but should only contain the source text file '%S'",
				Pathnames__directory_name(P), entry, Filenames__get_leafname(canonical));
			Copies__attach_error(C, CopyErrors__new_T(EXT_RANEOUS_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}

}
#line 226 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
;
			} else if (Str__eq(subdir, TL_IS_5666)) {
				
{
#line 276 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
	pathname *Q = Pathnames__down(P, subdir);
	linked_list *L = Directories__listing(Q);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			TEMPORARY_TEXT(subdir)
			WRITE_TO(subdir, "%S", entry);
			Str__delete_last_character(subdir);
			if (Str__eq(subdir, TL_IS_5671)) {
				;
			} else if (Str__eq(subdir, TL_IS_5672)) {
				;
			} else if (Str__eq(subdir, TL_IS_5673)) {
				;
			} else if (Str__eq(subdir, TL_IS_5674)) {
				;
			} else if (Str__eq(subdir, TL_IS_5675)) {
				;
			} else if (Str__eq(subdir, TL_IS_5676)) {
				;
			} else {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the 'Materials' subdirectory of the extension directory '%S' contains a "
					"further subdirectory called '%S', but this is not one of the possibilities "
					"allowed",
					Pathnames__directory_name(P), subdir);
				Copies__attach_error(C, CopyErrors__new_T(EXT_RANEOUS_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
			DISCARD_TEXT(subdir)
		} else {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the 'Materials' subdirectory of the extension directory '%S' contains a "
				"file called '%S', but should not contain any files, only further subdirectories",
				Pathnames__directory_name(P), entry);
			Copies__attach_error(C, CopyErrors__new_T(EXT_RANEOUS_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}

}
#line 228 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
;
			} else if (Str__eq(subdir, TL_IS_5667)) {
				
{
#line 319 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
	int doc_found = FALSE;
	pathname *Q = Pathnames__down(P, subdir);
	linked_list *L = Directories__listing(Q);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			TEMPORARY_TEXT(subdir)
			WRITE_TO(subdir, "%S", entry);
			Str__delete_last_character(subdir);
			if (Str__eq(subdir, TL_IS_5677)) {
				;
			} else if (Str__eq(subdir, TL_IS_5678)) {
				;
			} else if (Str__eq(subdir, TL_IS_5679)) {
				;
			} else {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the 'Documentation' subdirectory of the extension directory '%S' contains a "
					"further subdirectory called '%S', but this is not one of the possibilities "
					"allowed",
					Pathnames__directory_name(P), subdir);
				Copies__attach_error(C, CopyErrors__new_T(EXT_RANEOUS_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
			DISCARD_TEXT(subdir)
		} else {
			if (Str__ends_with(entry, TL_IS_5680)) { doc_found = TRUE; continue; }
			if (Str__eq(entry, TL_IS_5681)) { doc_found = TRUE; continue; }
			if (Str__eq(entry, TL_IS_5682)) { doc_found = TRUE; continue; }
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the 'Documentation' subdirectory of the extension directory '%S' contains a "
				"file called '%S', but I don't know what this would mean",
				Pathnames__directory_name(P), entry);
			Copies__attach_error(C, CopyErrors__new_T(EXT_RANEOUS_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}
	if (doc_found == FALSE) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text,
			"the 'Documentation' subdirectory of the extension directory '%S' is optional, "
			"but if it does exist then it needs to contain a file called 'Documentation.md'",
			Pathnames__directory_name(P));
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	}

}
#line 230 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
;
			} else if (Str__eq(subdir, TL_IS_5668)) {
				
{
#line 369 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
	;

}
#line 232 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
;
			} else {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the extension directory '%S' contains a subdirectory called '%S', "
					"which I don't recognise",
					Pathnames__directory_name(P), subdir);
				Copies__attach_error(C, CopyErrors__new_T(EXT_RANEOUS_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
			DISCARD_TEXT(subdir)
		} else {
			if (Str__eq(entry, TL_IS_5669)) continue;
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the extension directory '%S' contains a file called '%S', "
				"which I don't recognise",
				Pathnames__directory_name(P), entry);
			Copies__attach_error(C, CopyErrors__new_T(EXT_RANEOUS_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}

}
#line 207 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
;
				repair_mode = save_repair_mode;
			}
		}
		DISCARD_TEXT(ext)
		DISCARD_TEXT(title)
	}
	return C;
}

#line 375 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__search_nest_for(inbuild_genre *gen, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
	if ((req->work->genre) &&
		((req->work->genre != extension_bundle_genre) && (req->work->genre != extension_genre)))
		return;
	pathname *P = ExtensionManager__path_within_nest(N);
	if (Str__len(req->work->author_name) > 0) {
		linked_list *L = Directories__listing(P);
		text_stream *entry;
		LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
			if (Platform__is_folder_separator(Str__get_last_char(entry))) {
				Str__delete_last_character(entry);
				if ((Str__ne(entry, TL_IS_5683)) &&
					(Str__eq_insensitive(entry, req->work->author_name))) {
					pathname *Q = Pathnames__down(P, entry);
					ExtensionBundleManager__search_nest_for_r(Q, N, req, search_results, FALSE);
				}
			}
		}
	} else {
		ExtensionBundleManager__search_nest_for_r(P, N, req, search_results, TRUE);
	}
}

#line 399 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__search_nest_for_r(pathname *P, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results, int recurse) {
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			Str__delete_last_character(entry);
			pathname *Q = Pathnames__down(P, entry);
			inbuild_copy *C = ExtensionBundleManager__claim_folder_as_copy(Q, N);
			if ((C) && (Requirements__meets(C->edition, req))) {
				Nests__add_search_result(search_results, N, C, req);
			} else if ((recurse) && (Str__ne(entry, TL_IS_5684)) && (Str__ne(entry, TL_IS_5685))) {
				ExtensionBundleManager__search_nest_for_r(Q, N, req, search_results, TRUE);
			}
		}
	}
}

#line 422 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
pathname *ExtensionBundleManager__pathname_in_nest(inbuild_nest *N, inbuild_edition *E) {
	pathname *EX = ExtensionManager__path_within_nest(N);
	TEMPORARY_TEXT(leaf)
	Editions__write_canonical_leaf(leaf, E);
	pathname *P = Pathnames__down(Pathnames__down(EX, E->work->author_name), leaf);
	DISCARD_TEXT(leaf)
	return P;
}

#line 431 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
int ExtensionBundleManager__copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N,
	int syncing, build_methodology *meth) {
	pathname *dest_eb = ExtensionBundleManager__pathname_in_nest(N, C->edition);
	filename *dest_eb_metadata = Filenames__in(dest_eb, TL_IS_5686);
	if (TextFiles__exists(dest_eb_metadata)) {
		if (syncing == FALSE) { Copies__overwrite_error(C, N); return 1; }
	} else {
		if (meth->methodology == DRY_RUN_METHODOLOGY) {
			TEMPORARY_TEXT(command)
			WRITE_TO(command, "mkdir -p ");
			Shell__quote_path(command, dest_eb);
			WRITE_TO(STDOUT, "%S\n", command);
			DISCARD_TEXT(command)
		} else {
			Pathnames__create_in_file_system(N->location);
			Pathnames__create_in_file_system(ExtensionBundleManager__path_within_nest(N));
			Pathnames__create_in_file_system(Pathnames__up(dest_eb));
			Pathnames__create_in_file_system(dest_eb);
		}
	}
	int rv = 0;
	if (meth->methodology == DRY_RUN_METHODOLOGY) {
		TEMPORARY_TEXT(command)
		WRITE_TO(command, "rsync -a --delete ");
		Shell__quote_path(command, C->location_if_path);
		Shell__quote_path(command, dest_eb);
		WRITE_TO(STDOUT, "%S\n", command);
		DISCARD_TEXT(command)
	} else {
		rv = Pathnames__rsync(C->location_if_path, dest_eb);
	}
	return rv;
}

#line 468 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__building_soon(inbuild_genre *gen, inbuild_copy *C,
	build_vertex **V) {
	*V = C->vertex;
}

#line 473 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__construct_graph(inbuild_genre *G, inbuild_copy *C) {
	Extensions__construct_graph(ExtensionBundleManager__from_copy(C));
}

#line 480 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__read_source_text_for(inbuild_genre *G, inbuild_copy *C) {
	Extensions__read_source_text_for(ExtensionBundleManager__from_copy(C));
}

#line 487 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
void ExtensionBundleManager__document(inbuild_genre *gen, inbuild_copy *C, pathname *dest,
	filename *sitemap) {
	Extensions__document(Extensions__from_copy(C), dest, sitemap);
}

#line 495 "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w"
int ExtensionBundleManager__modernise(inbuild_genre *gen, inbuild_copy *C, text_stream *OUT) {
	return Extensions__modernise(Extensions__from_copy(C), OUT);
}

#line 17 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
void KitManager__start(void) {
	kit_genre = Genres__new(TL_IS_5687, TL_IS_5688, TRUE);
	METHOD_ADD(kit_genre, GENRE_WRITE_WORK_MTID, KitManager__write_work);
	METHOD_ADD(kit_genre, GENRE_CLAIM_AS_COPY_MTID, KitManager__claim_as_copy);
	METHOD_ADD(kit_genre, GENRE_SEARCH_NEST_FOR_MTID, KitManager__search_nest_for);
	METHOD_ADD(kit_genre, GENRE_COPY_TO_NEST_MTID, KitManager__copy_to_nest);
	METHOD_ADD(kit_genre, GENRE_CONSTRUCT_GRAPH_MTID, KitManager__construct_graph);
	METHOD_ADD(kit_genre, GENRE_BUILDING_SOON_MTID, KitManager__building_soon);
}

#line 27 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
void KitManager__write_work(inbuild_genre *gen, OUTPUT_STREAM, inbuild_work *work) {
	WRITE("%S", work->title);
}

#line 34 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
pathname *KitManager__path_within_nest(inbuild_nest *N) {
	if (N == NULL) internal_error("no nest");
	return Pathnames__down(N->location, TL_IS_5689);
}

#line 43 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
inform_kit *KitManager__from_copy(inbuild_copy *C) {
	if ((C) && (C->edition->work->genre == kit_genre)) {
		return RETRIEVE_POINTER_inform_kit(C->metadata);
	}
	return NULL;
}

#line 50 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
dictionary *kit_copy_cache = NULL;
inbuild_copy *KitManager__new_copy(text_stream *name, pathname *P, inbuild_nest *N) {
	if (kit_copy_cache == NULL) kit_copy_cache = Dictionaries__new(16, FALSE);
	TEMPORARY_TEXT(key)
	WRITE_TO(key, "%p", P);
	inbuild_copy *C = NULL;
	if (Dictionaries__find(kit_copy_cache, key))
		C = Dictionaries__read_value(kit_copy_cache, key);
	if (C == NULL) {
		inbuild_work *work = Works__new_raw(kit_genre, Str__duplicate(name), NULL);
		inbuild_edition *edition = Editions__new(work, VersionNumbers__null());
		C = Copies__new_in_path(edition, P, N);
		Kits__scan(C);
		Dictionaries__create(kit_copy_cache, key);
		Dictionaries__write_value(kit_copy_cache, key, C);
	}
	DISCARD_TEXT(key)
	return C;
}

#line 81 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
void KitManager__claim_as_copy(inbuild_genre *gen, inbuild_copy **C,
	text_stream *arg, text_stream *ext, int directory_status) {
	if (directory_status == FALSE) return;
	if (KitManager__name_len(arg) > 0) {
		pathname *P = Pathnames__from_text(arg);
		*C = KitManager__claim_folder_as_copy(P, NULL);
	}
}

#line 94 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
int KitManager__name_len(text_stream *arg) {
	for (int i=0; i<Str__len(arg); i++)
		if ((Str__get_at(arg, i) == 'K') &&
			(Str__get_at(arg, i+1) == 'i') &&
			(Str__get_at(arg, i+2) == 't'))
			if ((Str__get_at(arg, i+3) == 0) ||
				((Str__get_at(arg, i+3) == '-') &&
				(Str__get_at(arg, i+4) == 'v') &&
				(Characters__isdigit(Str__get_at(arg, i+5)))))
				return i+3;
	return -1;
}

#line 111 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
inbuild_copy *KitManager__claim_folder_as_copy(pathname *P, inbuild_nest *N) {
	filename *canary = Filenames__in(P, TL_IS_5690);
	if (TextFiles__exists(canary)) {
		text_stream *name = Str__duplicate(Pathnames__directory_name(P));
		int L = KitManager__name_len(name);
		if (L > 0) Str__truncate(name, L);
		return KitManager__new_copy(name, P, N);
	}
	return NULL;
}

#line 127 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
void KitManager__search_nest_for(inbuild_genre *gen, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
	if ((req->work->genre) && (req->work->genre != kit_genre)) return;
	pathname *P = KitManager__path_within_nest(N);
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			Str__delete_last_character(entry);
			pathname *Q = Pathnames__down(P, entry);
			inbuild_copy *C = KitManager__claim_folder_as_copy(Q, N);
			if ((C) && (Requirements__meets(C->edition, req))) {
				Nests__add_search_result(search_results, N, C, req);
			}
		}
	}
}

#line 150 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
pathname *KitManager__pathname_in_nest(inbuild_nest *N, inbuild_edition *E) {
	TEMPORARY_TEXT(leaf)
	Editions__write_canonical_leaf(leaf, E);
	pathname *P = Pathnames__down(KitManager__path_within_nest(N), leaf);
	DISCARD_TEXT(leaf)
	return P;
}

#line 158 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
int KitManager__copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N,
	int syncing, build_methodology *meth) {
	pathname *dest_kit = KitManager__pathname_in_nest(N, C->edition);
	filename *dest_kit_metadata = Filenames__in(dest_kit, TL_IS_5691);
	if (TextFiles__exists(dest_kit_metadata)) {
		if (syncing == FALSE) { Copies__overwrite_error(C, N); return 1; }
	} else {
		if (meth->methodology == DRY_RUN_METHODOLOGY) {
			TEMPORARY_TEXT(command)
			WRITE_TO(command, "mkdir -p ");
			Shell__quote_path(command, dest_kit);
			WRITE_TO(STDOUT, "%S\n", command);
			DISCARD_TEXT(command)
		} else {
			Pathnames__create_in_file_system(N->location);
			Pathnames__create_in_file_system(KitManager__path_within_nest(N));
			Pathnames__create_in_file_system(dest_kit);
		}
	}
	int rv = 0;
	if (meth->methodology == DRY_RUN_METHODOLOGY) {
		TEMPORARY_TEXT(command)
		WRITE_TO(command, "rsync -a --delete ");
		Shell__quote_path(command, C->location_if_path);
		Shell__quote_path(command, dest_kit);
		WRITE_TO(STDOUT, "%S\n", command);
		DISCARD_TEXT(command)
	} else {
		rv = Pathnames__rsync(C->location_if_path, dest_kit);
	}
	return rv;
}

#line 194 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
void KitManager__building_soon(inbuild_genre *gen, inbuild_copy *C, build_vertex **V) {
	*V = C->vertex;
}

#line 198 "inbuild/supervisor-module/Chapter 4/Kit Manager.w"
void KitManager__construct_graph(inbuild_genre *G, inbuild_copy *C) {
	Kits__construct_graph(KitManager__from_copy(C));
}

#line 14 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
void LanguageManager__start(void) {
	language_genre = Genres__new(TL_IS_5692, TL_IS_5693, TRUE);
	METHOD_ADD(language_genre, GENRE_WRITE_WORK_MTID, LanguageManager__write_work);
	METHOD_ADD(language_genre, GENRE_CLAIM_AS_COPY_MTID, LanguageManager__claim_as_copy);
	METHOD_ADD(language_genre, GENRE_SEARCH_NEST_FOR_MTID, LanguageManager__search_nest_for);
	METHOD_ADD(language_genre, GENRE_COPY_TO_NEST_MTID, LanguageManager__copy_to_nest);
	METHOD_ADD(language_genre, GENRE_CONSTRUCT_GRAPH_MTID, LanguageManager__construct_graph);
}

#line 23 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
void LanguageManager__write_work(inbuild_genre *gen, OUTPUT_STREAM, inbuild_work *work) {
	WRITE("%S", work->title);
}

#line 30 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
pathname *LanguageManager__path_within_nest(inbuild_nest *N) {
	if (N == NULL) internal_error("no nest");
	return Pathnames__down(N->location, TL_IS_5694);
}

#line 39 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
inform_language *LanguageManager__from_copy(inbuild_copy *C) {
	if ((C) && (C->edition->work->genre == language_genre)) {
		return RETRIEVE_POINTER_inform_language(C->metadata);
	}
	return NULL;
}

#line 46 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
dictionary *language_copy_cache = NULL;
inbuild_copy *LanguageManager__new_copy(text_stream *name, pathname *P, inbuild_nest *N) {
	if (language_copy_cache == NULL) language_copy_cache = Dictionaries__new(16, FALSE);
	TEMPORARY_TEXT(key)
	WRITE_TO(key, "%p", P);
	inbuild_copy *C = NULL;
	if (Dictionaries__find(language_copy_cache, key))
		C = Dictionaries__read_value(language_copy_cache, key);
	if (C == NULL) {
		inbuild_work *work = Works__new(language_genre, Str__duplicate(name), NULL);
		inbuild_edition *edition = Editions__new(work, VersionNumbers__null());
		C = Copies__new_in_path(edition, P, N);
		Languages__scan(C);
		Dictionaries__create(language_copy_cache, key);
		Dictionaries__write_value(language_copy_cache, key, C);
	}
	DISCARD_TEXT(key)
	return C;
}

#line 77 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
void LanguageManager__claim_as_copy(inbuild_genre *gen, inbuild_copy **C,
	text_stream *arg, text_stream *ext, int directory_status) {
	if (directory_status == FALSE) return;
	pathname *P = Pathnames__from_text(arg);
	text_stream *name = Pathnames__directory_name(P);
	int acceptable = TRUE;
	LOOP_THROUGH_TEXT(pos, name) {
		inchar32_t c = Str__get(pos);
		if ((c < 32) || (c > 126)) acceptable = FALSE; 
		if (Platform__is_folder_separator(c)) { Str__put(pos, 0); break; }
	}
	if (Str__len(name) == 0) acceptable = FALSE; 
	if (acceptable) {
		*C = LanguageManager__claim_folder_as_copy(P, NULL);
	}
}

#line 94 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
inbuild_copy *LanguageManager__claim_folder_as_copy(pathname *P, inbuild_nest *N) {
	filename *canary = Filenames__in(P, TL_IS_5695);
	if (TextFiles__exists(canary))
		return LanguageManager__new_copy(Pathnames__directory_name(P), P, N);
	canary = Filenames__in(P, TL_IS_5696);
	if (TextFiles__exists(canary))
		return LanguageManager__new_copy(Pathnames__directory_name(P), P, N);
	return NULL;
}

#line 109 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
void LanguageManager__search_nest_for(inbuild_genre *gen, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
	pathname *P = LanguageManager__path_within_nest(N);
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			Str__delete_last_character(entry);
			pathname *Q = Pathnames__down(P, entry);
			inbuild_copy *C = LanguageManager__claim_folder_as_copy(Q, N);
			if ((C) && (Requirements__meets(C->edition, req))) {
				Nests__add_search_result(search_results, N, C, req);
			}
		}
	}
}

#line 131 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
pathname *LanguageManager__pathname_in_nest(inbuild_nest *N, inbuild_edition *E) {
	TEMPORARY_TEXT(leaf)
	Editions__write_canonical_leaf(leaf, E);
	pathname *P = Pathnames__down(LanguageManager__path_within_nest(N), leaf);
	DISCARD_TEXT(leaf)
	return P;
}

#line 139 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
int LanguageManager__copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N,
	int syncing, build_methodology *meth) {
	pathname *dest_language = LanguageManager__pathname_in_nest(N, C->edition);
	filename *dest_language_metadata = Filenames__in(dest_language, TL_IS_5697);
	if (TextFiles__exists(dest_language_metadata)) {
		if (syncing == FALSE) { Copies__overwrite_error(C, N); return 1; }
	} else {
		if (meth->methodology == DRY_RUN_METHODOLOGY) {
			TEMPORARY_TEXT(command)
			WRITE_TO(command, "mkdir -p ");
			Shell__quote_path(command, dest_language);
			WRITE_TO(STDOUT, "%S\n", command);
			DISCARD_TEXT(command)
		} else {
			Pathnames__create_in_file_system(N->location);
			Pathnames__create_in_file_system(LanguageManager__path_within_nest(N));
			Pathnames__create_in_file_system(dest_language);
		}
	}
	int rv = FALSE;
	if (meth->methodology == DRY_RUN_METHODOLOGY) {
		TEMPORARY_TEXT(command)
		WRITE_TO(command, "rsync -a --delete ");
		Shell__quote_path(command, C->location_if_path);
		Shell__quote_path(command, dest_language);
		WRITE_TO(STDOUT, "%S\n", command);
		DISCARD_TEXT(command)
	} else {
		rv = Pathnames__rsync(C->location_if_path, dest_language);
	}
	return rv;
}

#line 172 "inbuild/supervisor-module/Chapter 4/Language Manager.w"
void LanguageManager__construct_graph(inbuild_genre *G, inbuild_copy *C) {
	Languages__construct_graph(LanguageManager__from_copy(C));
}

#line 13 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
void PipelineManager__start(void) {
	pipeline_genre = Genres__new(TL_IS_5698, TL_IS_5699, TRUE);
	METHOD_ADD(pipeline_genre, GENRE_WRITE_WORK_MTID, PipelineManager__write_work);
	METHOD_ADD(pipeline_genre, GENRE_CLAIM_AS_COPY_MTID, PipelineManager__claim_as_copy);
	METHOD_ADD(pipeline_genre, GENRE_SEARCH_NEST_FOR_MTID, PipelineManager__search_nest_for);
	METHOD_ADD(pipeline_genre, GENRE_COPY_TO_NEST_MTID, PipelineManager__copy_to_nest);
}

#line 21 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
void PipelineManager__write_work(inbuild_genre *gen, OUTPUT_STREAM, inbuild_work *work) {
	WRITE("%S", work->title);
}

#line 28 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
pathname *PipelineManager__path_within_nest(inbuild_nest *N) {
	if (N == NULL) internal_error("no nest");
	return Pathnames__down(N->location, TL_IS_5700);
}

#line 37 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
inform_pipeline *PipelineManager__from_copy(inbuild_copy *C) {
	if ((C) && (C->edition->work->genre == pipeline_genre)) {
		return RETRIEVE_POINTER_inform_pipeline(C->metadata);
	}
	return NULL;
}

#line 44 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
inbuild_copy *PipelineManager__new_copy(inbuild_edition *edition, filename *F,
	inbuild_nest *N) {
	inbuild_copy *C = Copies__new_in_file(edition, F, NULL);
	Pipelines__scan(C);
	return C;
}

#line 61 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
void PipelineManager__claim_as_copy(inbuild_genre *gen, inbuild_copy **C,
	text_stream *arg, text_stream *ext, int directory_status) {
	if (directory_status == TRUE) return;
	if (Str__eq_insensitive(ext, TL_IS_5701)) {
		filename *F = Filenames__from_text(arg);
		*C = PipelineManager__claim_file_as_copy(F, NULL, NULL);
	}
}

#line 70 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
inbuild_copy *PipelineManager__claim_file_as_copy(filename *F, text_stream *error_text,
	inbuild_nest *N) {
	if (TextFiles__exists(F) == FALSE) return NULL;
	semantic_version_number V = VersionNumbers__null();
	TEMPORARY_TEXT(unext)
	Filenames__write_unextended_leafname(unext, F);
	inbuild_copy *C = PipelineManager__new_copy(
		Editions__new(Works__new_raw(pipeline_genre, unext, NULL), V), F, N);
	DISCARD_TEXT(unext)
	return C;
}

#line 87 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
void PipelineManager__search_nest_for(inbuild_genre *gen, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
	if ((req->work->genre) && (req->work->genre != pipeline_genre)) return;
	pathname *P = PipelineManager__path_within_nest(N);
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry)) == FALSE) {
			filename *F = Filenames__in(P, entry);
			inbuild_copy *C = PipelineManager__claim_file_as_copy(F, NULL, N);
			if ((C) && (Requirements__meets(C->edition, req))) {
				Nests__add_search_result(search_results, N, C, req);
			}
		}
	}
}

#line 109 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
filename *PipelineManager__filename_in_nest(inbuild_nest *N, inbuild_edition *E) {
	TEMPORARY_TEXT(leaf)
	Editions__write_canonical_leaf(leaf, E);
	WRITE_TO(leaf, ".interpipeline");
	filename *F = Filenames__in(PipelineManager__path_within_nest(N), leaf);
	DISCARD_TEXT(leaf)
	return F;
}

#line 118 "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w"
int PipelineManager__copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N,
	int syncing, build_methodology *meth) {
	filename *F = PipelineManager__filename_in_nest(N, C->edition);

	if (TextFiles__exists(F)) {
		if (syncing == FALSE) { Copies__overwrite_error(C, N); return 1; }
	} else {
		if (meth->methodology == DRY_RUN_METHODOLOGY) {
			TEMPORARY_TEXT(command)
			WRITE_TO(command, "mkdir -p ");
			Shell__quote_path(command, Filenames__up(F));
			WRITE_TO(STDOUT, "%S\n", command);
			DISCARD_TEXT(command)
		} else {
			Pathnames__create_in_file_system(N->location);
			Pathnames__create_in_file_system(Filenames__up(F));
		}
	}

	int rv = 0;
	if (meth->methodology == DRY_RUN_METHODOLOGY) {
		TEMPORARY_TEXT(command)
		WRITE_TO(command, "cp -f ");
		Shell__quote_file(command, C->location_if_file);
		Shell__quote_file(command, F);
		WRITE_TO(STDOUT, "%S\n", command);
		DISCARD_TEXT(command)
	} else {
		Filenames__copy_file(C->location_if_file, F);
	}
	return rv;
}

#line 21 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
void ProjectBundleManager__start(void) {
	project_bundle_genre = Genres__new(TL_IS_5702, TL_IS_5703, FALSE);
	METHOD_ADD(project_bundle_genre, GENRE_WRITE_WORK_MTID, ProjectBundleManager__write_work);
	METHOD_ADD(project_bundle_genre, GENRE_CLAIM_AS_COPY_MTID, ProjectBundleManager__claim_as_copy);
	METHOD_ADD(project_bundle_genre, GENRE_SEARCH_NEST_FOR_MTID, ProjectBundleManager__search_nest_for);
	METHOD_ADD(project_bundle_genre, GENRE_COPY_TO_NEST_MTID, ProjectBundleManager__copy_to_nest);
	METHOD_ADD(project_bundle_genre, GENRE_READ_SOURCE_TEXT_FOR_MTID, ProjectBundleManager__read_source_text_for);
	METHOD_ADD(project_bundle_genre, GENRE_BUILDING_SOON_MTID, ProjectBundleManager__building_soon);
}

#line 31 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
void ProjectBundleManager__write_work(inbuild_genre *gen, OUTPUT_STREAM, inbuild_work *work) {
	WRITE("%S", work->title);
}

#line 39 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
inform_project *ProjectBundleManager__from_copy(inbuild_copy *C) {
	if ((C) && (C->edition->work->genre == project_bundle_genre)) {
		return RETRIEVE_POINTER_inform_project(C->metadata);
	}
	return NULL;
}

#line 46 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
inbuild_copy *ProjectBundleManager__new_copy(text_stream *name, pathname *P) {
	inbuild_work *work = Works__new(project_bundle_genre, Str__duplicate(name), NULL);
	inbuild_edition *edition = Editions__new(work, VersionNumbers__null());
	inbuild_copy *C = Copies__new_in_path(edition, P, NULL);
	Projects__scan(C);
	return C;
}

#line 64 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
void ProjectBundleManager__claim_as_copy(inbuild_genre *gen, inbuild_copy **C,
	text_stream *arg, text_stream *ext, int directory_status) {
	if (directory_status == FALSE) return;
	if (Str__eq_insensitive(ext, TL_IS_5704)) {
		pathname *P = Pathnames__from_text(arg);
		*C = ProjectBundleManager__claim_folder_as_copy(P);
	}
}

#line 73 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
inbuild_copy *ProjectBundleManager__claim_folder_as_copy(pathname *P) {
	if (Directories__exists(P) == FALSE) return NULL;
	inbuild_copy *C = ProjectBundleManager__new_copy(Pathnames__directory_name(P), P);
	
{
#line 81 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
	int uuid_found = FALSE, source_found = FALSE;
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			TEMPORARY_TEXT(subdir)
			WRITE_TO(subdir, "%S", entry);
			Str__delete_last_character(subdir);
			if (Str__eq_insensitive(subdir, TL_IS_5705)) {
				
{
#line 145 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
	pathname *Q = Pathnames__down(P, subdir);
	linked_list *L = Directories__listing(Q);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			TEMPORARY_TEXT(subdir)
			WRITE_TO(subdir, "%S", entry);
			Str__delete_last_character(subdir);
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the 'Source' subdirectory of the project directory '%S' contains a "
				"further subdirectory called '%S', but should not have further subdirectories",
				Pathnames__directory_name(P), subdir);
			Copies__attach_warning(C, CopyErrors__new_T(PROJECT_EXTRANEOUS_CE, -1, error_text));
			DISCARD_TEXT(error_text)
			DISCARD_TEXT(subdir)
		} else {
			if (Str__eq_insensitive(entry, TL_IS_5718)) { source_found = TRUE; continue; }
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the 'Source' subdirectory of the project directory '%S' contains a "
				"file called '%S', but should only contain the source text file 'story.ni'",
				Pathnames__directory_name(P), entry);
			Copies__attach_warning(C, CopyErrors__new_T(PROJECT_EXTRANEOUS_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}

}
#line 90 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
;
			} else if (Str__eq_insensitive(subdir, TL_IS_5706)) {
				
{
#line 174 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
	pathname *Q = Pathnames__down(P, subdir);
	linked_list *L = Directories__listing(Q);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			TEMPORARY_TEXT(subdir)
			WRITE_TO(subdir, "%S", entry);
			Str__delete_last_character(subdir);
			if (Str__ne_insensitive(subdir, TL_IS_5719)) {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the 'Build' subdirectory of the project directory '%S' contains a "
					"further subdirectory called '%S', but should not have further subdirectories",
					Pathnames__directory_name(P), subdir);
				Copies__attach_warning(C, CopyErrors__new_T(PROJECT_EXTRANEOUS_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
			DISCARD_TEXT(subdir)
		}
	}

}
#line 92 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
;
			} else if (Str__eq_insensitive(subdir, TL_IS_5707)) {
				
{
#line 196 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
	pathname *Q = Pathnames__down(P, subdir);
	linked_list *L = Directories__listing(Q);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			TEMPORARY_TEXT(subdir)
			WRITE_TO(subdir, "%S", entry);
			Str__delete_last_character(subdir);
			if (Str__eq_insensitive(subdir, TL_IS_5720)) {
				Q = Pathnames__down(Q, subdir);
				
{
#line 222 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
	linked_list *L = Directories__listing(Q);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry)) == FALSE) {
			TEMPORARY_TEXT(ext)
			Filenames__write_extension(ext, Filenames__from_text(entry));
			if ((Str__eq_insensitive(ext, TL_IS_5721) == FALSE) &&
				(Str__eq_insensitive(ext, TL_IS_5722) == FALSE)) {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the 'Index' subdirectory of the project directory '%S' contains a "
					"file called '%S', but can only contain HTML and XML files",
					Pathnames__directory_name(P), entry);
				Copies__attach_warning(C, CopyErrors__new_T(PROJECT_EXTRANEOUS_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
		}
	}

}
#line 206 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
;
			} else {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the 'Index' subdirectory of the project directory '%S' contains a "
					"further subdirectory called '%S', but can only have one, 'Details'",
					Pathnames__directory_name(P), subdir);
				Copies__attach_warning(C, CopyErrors__new_T(PROJECT_EXTRANEOUS_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
			DISCARD_TEXT(subdir)
		}
	}
	
{
#line 222 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
	linked_list *L = Directories__listing(Q);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry)) == FALSE) {
			TEMPORARY_TEXT(ext)
			Filenames__write_extension(ext, Filenames__from_text(entry));
			if ((Str__eq_insensitive(ext, TL_IS_5721) == FALSE) &&
				(Str__eq_insensitive(ext, TL_IS_5722) == FALSE)) {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the 'Index' subdirectory of the project directory '%S' contains a "
					"file called '%S', but can only contain HTML and XML files",
					Pathnames__directory_name(P), entry);
				Copies__attach_warning(C, CopyErrors__new_T(PROJECT_EXTRANEOUS_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
		}
	}

}
#line 219 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
;

}
#line 94 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
;
			} else if (Str__eq_insensitive(subdir, TL_IS_5708)) {
				
{
#line 246 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
	;

}
#line 96 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
;
			} else {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the project directory '%S' contains a subdirectory called '%S', "
					"which I don't recognise",
					Pathnames__directory_name(P), subdir);
				Copies__attach_warning(C, CopyErrors__new_T(PROJECT_EXTRANEOUS_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
			DISCARD_TEXT(subdir)
		} else {
			if (Str__eq_insensitive(entry, TL_IS_5709)) continue;
			if (Str__eq_insensitive(entry, TL_IS_5710)) continue;
			if (Str__eq_insensitive(entry, TL_IS_5711)) continue;
			if (Str__eq_insensitive(entry, TL_IS_5712)) continue;
			if (Str__eq_insensitive(entry, TL_IS_5713)) continue;
			if (Str__eq_insensitive(entry, TL_IS_5714)) continue;
			if (Str__eq_insensitive(entry, TL_IS_5715)) continue;
			if (Str__eq_insensitive(entry, TL_IS_5716)) continue;
			if (Str__eq_insensitive(entry, TL_IS_5717)) { uuid_found = TRUE; continue; }
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text,
				"the project directory '%S' contains a file called '%S', "
				"which I don't recognise",
				Pathnames__directory_name(P), entry);
			Copies__attach_warning(C, CopyErrors__new_T(PROJECT_EXTRANEOUS_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}
	if (uuid_found == FALSE) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text,
			"the project directory '%S' does not contain a 'uuid.txt' file",
			Pathnames__directory_name(P));
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	}
	if (source_found == FALSE) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text,
			"the project directory '%S' does not contain a 'story.ni' source file in a "
			"'Source' subdirectory",
			Pathnames__directory_name(P));
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	}

}
#line 76 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
;
	return C;
}

#line 253 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
void ProjectBundleManager__search_nest_for(inbuild_genre *gen, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
}

#line 262 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
int ProjectBundleManager__copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N,
	int syncing, build_methodology *meth) {
	Errors__with_text("projects (which is what '%S' is) cannot be copied to nests",
		C->edition->work->title);
	return 1;
}

#line 274 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
void ProjectBundleManager__building_soon(inbuild_genre *gen, inbuild_copy *C, build_vertex **V) {
	inform_project *project = ProjectBundleManager__from_copy(C);
	Projects__construct_graph(project);
	*V = project->chosen_build_target;
}

#line 283 "inbuild/supervisor-module/Chapter 4/Project Bundle Manager.w"
void ProjectBundleManager__read_source_text_for(inbuild_genre *G, inbuild_copy *C) {
	Projects__read_source_text_for(ProjectBundleManager__from_copy(C));
}

#line 19 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
void ProjectFileManager__start(void) {
	project_file_genre = Genres__new(TL_IS_5723, TL_IS_5724, FALSE);
	METHOD_ADD(project_file_genre, GENRE_WRITE_WORK_MTID, ProjectFileManager__write_work);
	METHOD_ADD(project_file_genre, GENRE_CLAIM_AS_COPY_MTID, ProjectFileManager__claim_as_copy);
	METHOD_ADD(project_file_genre, GENRE_SEARCH_NEST_FOR_MTID, ProjectFileManager__search_nest_for);
	METHOD_ADD(project_file_genre, GENRE_COPY_TO_NEST_MTID, ProjectFileManager__copy_to_nest);
	METHOD_ADD(project_file_genre, GENRE_READ_SOURCE_TEXT_FOR_MTID, ProjectFileManager__read_source_text_for);
	METHOD_ADD(project_file_genre, GENRE_BUILDING_SOON_MTID, ProjectFileManager__building_soon);
}

#line 29 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
void ProjectFileManager__write_work(inbuild_genre *gen, OUTPUT_STREAM, inbuild_work *work) {
	WRITE("%S", work->title);
}

#line 37 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
inform_project *ProjectFileManager__from_copy(inbuild_copy *C) {
	if ((C) && (C->edition->work->genre == project_file_genre)) {
		return RETRIEVE_POINTER_inform_project(C->metadata);
	}
	return NULL;
}

#line 44 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
inbuild_copy *ProjectFileManager__new_copy(text_stream *name, filename *F) {
	inbuild_work *work = Works__new(project_file_genre, Str__duplicate(name), NULL);
	inbuild_edition *edition = Editions__new(work, VersionNumbers__null());
	inbuild_copy *C = Copies__new_in_file(edition, F, NULL);
	Projects__scan(C);
	return C;
}

#line 63 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
void ProjectFileManager__claim_as_copy(inbuild_genre *gen, inbuild_copy **C,
	text_stream *arg, text_stream *ext, int directory_status) {
	if (directory_status == TRUE) return;
	if ((Str__eq_insensitive(ext, TL_IS_5725)) ||
		(Str__eq_insensitive(ext, TL_IS_5726)) ||
		(Str__eq_insensitive(ext, TL_IS_5727))) {
		filename *F = Filenames__from_text(arg);
		*C = ProjectFileManager__claim_file_as_copy(F);
	}
}

#line 74 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
inbuild_copy *ProjectFileManager__claim_file_as_copy(filename *F) {
	if (TextFiles__exists(F) == FALSE) return NULL;
	inbuild_copy *C = ProjectFileManager__new_copy(Filenames__get_leafname(F), F);
	inform_project *proj = ProjectFileManager__from_copy(C);
	proj->stand_alone = TRUE;
	return C;
}

#line 87 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
void ProjectFileManager__search_nest_for(inbuild_genre *gen, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
}

#line 96 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
int ProjectFileManager__copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N,
	int syncing, build_methodology *meth) {
	Errors__with_text("projects (which is what '%S' is) cannot be copied to nests",
		C->edition->work->title);
	return 1;
}

#line 108 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
void ProjectFileManager__building_soon(inbuild_genre *gen, inbuild_copy *C, build_vertex **V) {
	inform_project *project = ProjectFileManager__from_copy(C);
	Projects__construct_graph(project);
	*V = project->chosen_build_target;
}

#line 117 "inbuild/supervisor-module/Chapter 4/Project File Manager.w"
void ProjectFileManager__read_source_text_for(inbuild_genre *G, inbuild_copy *C) {
	Projects__read_source_text_for(ProjectFileManager__from_copy(C));
}

#line 14 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
void TemplateManager__start(void) {
	template_genre = Genres__new(TL_IS_5728, TL_IS_5729, TRUE);
	METHOD_ADD(template_genre, GENRE_WRITE_WORK_MTID, TemplateManager__write_work);
	METHOD_ADD(template_genre, GENRE_CLAIM_AS_COPY_MTID, TemplateManager__claim_as_copy);
	METHOD_ADD(template_genre, GENRE_SEARCH_NEST_FOR_MTID, TemplateManager__search_nest_for);
	METHOD_ADD(template_genre, GENRE_COPY_TO_NEST_MTID, TemplateManager__copy_to_nest);
}

#line 22 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
void TemplateManager__write_work(inbuild_genre *gen, OUTPUT_STREAM, inbuild_work *work) {
	WRITE("%S", work->title);
}

#line 29 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
pathname *TemplateManager__path_within_nest(inbuild_nest *N) {
	if (N == NULL) internal_error("no nest");
	return Pathnames__down(N->location, TL_IS_5730);
}

#line 38 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
inform_template *TemplateManager__from_copy(inbuild_copy *C) {
	if ((C) && (C->edition->work->genre == template_genre)) {
		return RETRIEVE_POINTER_inform_template(C->metadata);
	}
	return NULL;
}

#line 45 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
inbuild_copy *TemplateManager__new_copy(text_stream *name, pathname *P, inbuild_nest *N) {
	inbuild_work *work = Works__new(template_genre, Str__duplicate(name), NULL);
	inbuild_edition *edition = Editions__new(work, VersionNumbers__null());
	inbuild_copy *C = Copies__new_in_path(edition, P, N);
	Templates__scan(C);
	return C;
}

#line 64 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
void TemplateManager__claim_as_copy(inbuild_genre *gen, inbuild_copy **C,
	text_stream *arg, text_stream *ext, int directory_status) {
	if (directory_status == FALSE) return;
	pathname *P = Pathnames__from_text(arg);
	*C = TemplateManager__claim_folder_as_copy(P, NULL);
}

#line 71 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
inbuild_copy *TemplateManager__claim_folder_as_copy(pathname *P, inbuild_nest *N) {
	filename *canary1 = Filenames__in(P, TL_IS_5731);
	filename *canary2 = Filenames__in(P, TL_IS_5732);
	if ((TextFiles__exists(canary1)) || (TextFiles__exists(canary2)))
		return TemplateManager__new_copy(Pathnames__directory_name(P), P, N);
	return NULL;
}

#line 84 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
void TemplateManager__search_nest_for(inbuild_genre *gen, inbuild_nest *N,
	inbuild_requirement *req, linked_list *search_results) {
	if ((req->work->genre) && (req->work->genre != template_genre)) return;
	pathname *P = TemplateManager__path_within_nest(N);
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			Str__delete_last_character(entry);
			pathname *Q = Pathnames__down(P, entry);
			inbuild_copy *C = TemplateManager__claim_folder_as_copy(Q, N);
			if ((C) && (Requirements__meets(C->edition, req))) {
				Nests__add_search_result(search_results, N, C, req);
			}
		}
	}
}

#line 107 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
pathname *TemplateManager__pathname_in_nest(inbuild_nest *N, inbuild_edition *E) {
	TEMPORARY_TEXT(leaf)
	Editions__write_canonical_leaf(leaf, E);
	pathname *P = Pathnames__down(TemplateManager__path_within_nest(N), leaf);
	DISCARD_TEXT(leaf)
	return P;
}

#line 115 "inbuild/supervisor-module/Chapter 4/Template Manager.w"
int TemplateManager__copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N,
	int syncing, build_methodology *meth) {
	pathname *P = TemplateManager__pathname_in_nest(N, C->edition);
	filename *canary1 = Filenames__in(P, TL_IS_5733);
	filename *canary2 = Filenames__in(P, TL_IS_5734);
	if ((TextFiles__exists(canary1)) || (TextFiles__exists(canary2))) {
		if (syncing == FALSE) { Copies__overwrite_error(C, N); return 1; }
	} else {
		if (meth->methodology == DRY_RUN_METHODOLOGY) {
			TEMPORARY_TEXT(command)
			WRITE_TO(command, "mkdir -p ");
			Shell__quote_path(command, P);
			WRITE_TO(STDOUT, "%S\n", command);
			DISCARD_TEXT(command)
		} else {
			Pathnames__create_in_file_system(N->location);
			Pathnames__create_in_file_system(TemplateManager__path_within_nest(N));
			Pathnames__create_in_file_system(P);
		}
	}
	int rv = 0;
	if (meth->methodology == DRY_RUN_METHODOLOGY) {
		TEMPORARY_TEXT(command)
		WRITE_TO(command, "rsync -a --delete ");
		Shell__quote_path(command, C->location_if_path);
		Shell__quote_path(command, P);
		WRITE_TO(STDOUT, "%S\n", command);
		DISCARD_TEXT(command)
	} else {
		rv = Pathnames__rsync(C->location_if_path, P);
	}
	return rv;
}

#line 45 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__scan(inbuild_copy *C) {
	inform_extension *E = CREATE(inform_extension);
	E->as_copy = C;
	Copies__set_metadata(C, STORE_POINTER_inform_extension(E));
	
{
#line 77 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	E->body_text = EMPTY_WORDING;
	E->body_text_unbroken = FALSE;
	E->documentation = NULL;
	E->documentation_sought = FALSE;
	E->standard = FALSE;
	E->authorial_modesty = FALSE;
	E->read_into_file = NULL;
	E->rubric_as_lexed = Str__new();
	E->extra_credit_as_lexed = NULL;
	E->must_satisfy = NULL;
	E->loaded_from_built_in_area = FALSE;
	E->read_into_project = NULL;
	E->syntax_tree = SyntaxTree__new();
	E->inclusion_sentence = NULL;
	E->auto_included = FALSE;
	E->search_list = NEW_LINKED_LIST(inbuild_nest);
	E->word_count = 0;
	E->activations = NEW_LINKED_LIST(element_activation);
	E->extensions = NEW_LINKED_LIST(inbuild_requirement);
	E->kits = NEW_LINKED_LIST(inbuild_requirement);
	E->materials_nest = NULL;
	E->documented_on_this_run = FALSE;
	E->has_literate_source = FALSE;

}
#line 49 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	TEMPORARY_TEXT(claimed_author_name)
	TEMPORARY_TEXT(claimed_title)
	TEMPORARY_TEXT(reqs)
	semantic_version_number V = VersionNumbers__null();
	filename *extension_source_filename = NULL;
	
{
#line 111 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	int acceptably_named = FALSE;
	TEMPORARY_TEXT(titling_line)
	TEMPORARY_TEXT(version_text)
	filename *F = Extensions__main_source_file(C);
	FILE *EXTF = Filenames__fopen_caseless(F, "r");
	if (EXTF == NULL) {
		if (C->location_if_path) {
			F = Filenames__in(Pathnames__down(C->location_if_path, TL_IS_5735), TL_IS_5736);
			EXTF = Filenames__fopen_caseless(F, "r");
		}
		if (EXTF) {
			extension_source_filename = F;
			acceptably_named = TRUE;
			E->has_literate_source = TRUE;
			
{
#line 165 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	
{
#line 189 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	inchar32_t c;
	int commented_out = FALSE, quoted = FALSE, content_found = FALSE;
	while ((c = TextFiles__utf8_fgetc(EXTF, NULL, NULL)) != CH32EOF) {
		if (c == 0xFEFF) continue; 
		if (commented_out) {
			if (c == ']') commented_out = FALSE;
		} else if (quoted) {
			if (c == '"') quoted = FALSE;
			PUT_TO(titling_line, c);
		} else {
			if (c == '[') commented_out = TRUE;
			else {
				if (c == '"') quoted = TRUE;
				else if ((c == '\x0a') || (c == '\x0d') || (c == '\n')) {
					if (content_found) break;
					c = ' ';
				} else if (Characters__is_whitespace(c) == FALSE) {
					content_found = TRUE;
				}
				PUT_TO(titling_line, c);
			}
		}
	}
	if (content_found == FALSE) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text, "extension doesn't have an identifying title line at the top");
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	}
	Str__trim_white_space(titling_line);
	Works__normalise_casing_mixed(titling_line);

}
#line 165 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 229 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	inchar32_t c;
	int found_start = FALSE;
	while ((c = TextFiles__utf8_fgetc(EXTF, NULL, NULL)) != CH32EOF) {
		if ((c == '\x0a') || (c == '\x0d') || (c == '\n') || (c == '\t')) c = ' ';
		if ((c != ' ') && (found_start == FALSE)) {
			if (c == '"') found_start = TRUE;
			else break;
		} else {
			if (c == '"') break;
			if (found_start) PUT_TO(E->rubric_as_lexed, c);
		}
	}

}
#line 166 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 255 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	match_results mr = Regexp__create_mr();
	if (Str__get_last_char(titling_line) == '.') Str__delete_last_character(titling_line);
	if ((Regexp__match(&mr, titling_line, U"(%c*) Begin Here")) ||
		(Regexp__match(&mr, titling_line, U"(%c*) Begins Here"))) {
		Str__copy(titling_line, mr.exp[0]);
	} else {
		if ((Regexp__match(&mr, titling_line, U"(%c*) Start Here")) ||
			(Regexp__match(&mr, titling_line, U"(%c*) Starts Here"))) {
			Str__copy(titling_line, mr.exp[0]);
		}
		if (E->has_literate_source == FALSE)
			Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
				TL_IS_5738));
	}
	
{
#line 281 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (Regexp__match(&mr, titling_line, U"Version (%c*?) Of (%c*)")) {
		Str__copy(version_text, mr.exp[0]);
		Str__copy(titling_line, mr.exp[1]);
	}

}
#line 269 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (Regexp__match(&mr, titling_line, U"The (%c*)")) Str__copy(titling_line, mr.exp[0]);
	
{
#line 291 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	int quote_found = FALSE, brackets_underflowed = FALSE, brackets_in_author = FALSE;
	int which = 1, bl = 0;
	for (int i=0; i<Str__len(titling_line); i++) {
		inchar32_t c = Str__get_at(titling_line, i);
		if (c == '(') { bl++; if (which == 2) brackets_in_author = TRUE; }
		if (c == ')') { bl--; if (bl < 0) brackets_underflowed = TRUE; }
		if (c == '\"') quote_found = TRUE;
		if ((bl == 0) && (Str__includes_at(titling_line, i, TL_IS_5739))) {
			if (which == 1) {
				i += 3;
				which = 2;
				continue;
			}
		}
		if (which == 1) PUT_TO(claimed_title, c);
		else PUT_TO(claimed_author_name, c);
	}
	if ((bl != 0) || (brackets_underflowed))
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5740));
	else if (brackets_in_author)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5741));
	if (quote_found)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5742));
	if (which == 1)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5743));
	Str__trim_white_space(claimed_title);
	Str__trim_white_space(claimed_author_name);

}
#line 271 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 327 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (Regexp__match(&mr, claimed_title, U"(%c*?) *(%(%c*%))")) {
		Str__copy(claimed_title, mr.exp[0]);
		Str__copy(reqs, mr.exp[1]);
	}

}
#line 272 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	Regexp__dispose_of(&mr);

}
#line 167 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (Str__len(version_text) > 0) {
		V = VersionNumbers__from_text(version_text);
		if (VersionNumbers__is_null(V)) {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text, "the version number '%S' is malformed", version_text);
			Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}
	if ((Str__len(version_text) == 0) && (C->location_if_path)) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text, "an extension stored in a directory must have a version number");
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
		V = VersionNumbers__from_text(TL_IS_5737);
	}

}
#line 125 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
			fclose(EXTF);
		} else {
			filename *A = Extensions__alternative_source_file(C->location_if_path);
			if (A) {
				EXTF = Filenames__fopen_caseless(A, "r");
				if (EXTF) {
					extension_source_filename = A;
					
{
#line 165 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	
{
#line 189 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	inchar32_t c;
	int commented_out = FALSE, quoted = FALSE, content_found = FALSE;
	while ((c = TextFiles__utf8_fgetc(EXTF, NULL, NULL)) != CH32EOF) {
		if (c == 0xFEFF) continue; 
		if (commented_out) {
			if (c == ']') commented_out = FALSE;
		} else if (quoted) {
			if (c == '"') quoted = FALSE;
			PUT_TO(titling_line, c);
		} else {
			if (c == '[') commented_out = TRUE;
			else {
				if (c == '"') quoted = TRUE;
				else if ((c == '\x0a') || (c == '\x0d') || (c == '\n')) {
					if (content_found) break;
					c = ' ';
				} else if (Characters__is_whitespace(c) == FALSE) {
					content_found = TRUE;
				}
				PUT_TO(titling_line, c);
			}
		}
	}
	if (content_found == FALSE) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text, "extension doesn't have an identifying title line at the top");
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	}
	Str__trim_white_space(titling_line);
	Works__normalise_casing_mixed(titling_line);

}
#line 165 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 229 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	inchar32_t c;
	int found_start = FALSE;
	while ((c = TextFiles__utf8_fgetc(EXTF, NULL, NULL)) != CH32EOF) {
		if ((c == '\x0a') || (c == '\x0d') || (c == '\n') || (c == '\t')) c = ' ';
		if ((c != ' ') && (found_start == FALSE)) {
			if (c == '"') found_start = TRUE;
			else break;
		} else {
			if (c == '"') break;
			if (found_start) PUT_TO(E->rubric_as_lexed, c);
		}
	}

}
#line 166 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 255 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	match_results mr = Regexp__create_mr();
	if (Str__get_last_char(titling_line) == '.') Str__delete_last_character(titling_line);
	if ((Regexp__match(&mr, titling_line, U"(%c*) Begin Here")) ||
		(Regexp__match(&mr, titling_line, U"(%c*) Begins Here"))) {
		Str__copy(titling_line, mr.exp[0]);
	} else {
		if ((Regexp__match(&mr, titling_line, U"(%c*) Start Here")) ||
			(Regexp__match(&mr, titling_line, U"(%c*) Starts Here"))) {
			Str__copy(titling_line, mr.exp[0]);
		}
		if (E->has_literate_source == FALSE)
			Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
				TL_IS_5738));
	}
	
{
#line 281 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (Regexp__match(&mr, titling_line, U"Version (%c*?) Of (%c*)")) {
		Str__copy(version_text, mr.exp[0]);
		Str__copy(titling_line, mr.exp[1]);
	}

}
#line 269 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (Regexp__match(&mr, titling_line, U"The (%c*)")) Str__copy(titling_line, mr.exp[0]);
	
{
#line 291 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	int quote_found = FALSE, brackets_underflowed = FALSE, brackets_in_author = FALSE;
	int which = 1, bl = 0;
	for (int i=0; i<Str__len(titling_line); i++) {
		inchar32_t c = Str__get_at(titling_line, i);
		if (c == '(') { bl++; if (which == 2) brackets_in_author = TRUE; }
		if (c == ')') { bl--; if (bl < 0) brackets_underflowed = TRUE; }
		if (c == '\"') quote_found = TRUE;
		if ((bl == 0) && (Str__includes_at(titling_line, i, TL_IS_5739))) {
			if (which == 1) {
				i += 3;
				which = 2;
				continue;
			}
		}
		if (which == 1) PUT_TO(claimed_title, c);
		else PUT_TO(claimed_author_name, c);
	}
	if ((bl != 0) || (brackets_underflowed))
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5740));
	else if (brackets_in_author)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5741));
	if (quote_found)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5742));
	if (which == 1)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5743));
	Str__trim_white_space(claimed_title);
	Str__trim_white_space(claimed_author_name);

}
#line 271 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 327 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (Regexp__match(&mr, claimed_title, U"(%c*?) *(%(%c*%))")) {
		Str__copy(claimed_title, mr.exp[0]);
		Str__copy(reqs, mr.exp[1]);
	}

}
#line 272 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	Regexp__dispose_of(&mr);

}
#line 167 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (Str__len(version_text) > 0) {
		V = VersionNumbers__from_text(version_text);
		if (VersionNumbers__is_null(V)) {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text, "the version number '%S' is malformed", version_text);
			Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}
	if ((Str__len(version_text) == 0) && (C->location_if_path)) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text, "an extension stored in a directory must have a version number");
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
		V = VersionNumbers__from_text(TL_IS_5737);
	}

}
#line 133 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
					fclose(EXTF);
				} else Copies__attach_error(C, CopyErrors__new_F(OPEN_FAILED_CE, -1, F));
			} else Copies__attach_error(C, CopyErrors__new_F(OPEN_FAILED_CE, -1, F));
		}
	} else {
		extension_source_filename = F;
		
{
#line 165 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	
{
#line 189 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	inchar32_t c;
	int commented_out = FALSE, quoted = FALSE, content_found = FALSE;
	while ((c = TextFiles__utf8_fgetc(EXTF, NULL, NULL)) != CH32EOF) {
		if (c == 0xFEFF) continue; 
		if (commented_out) {
			if (c == ']') commented_out = FALSE;
		} else if (quoted) {
			if (c == '"') quoted = FALSE;
			PUT_TO(titling_line, c);
		} else {
			if (c == '[') commented_out = TRUE;
			else {
				if (c == '"') quoted = TRUE;
				else if ((c == '\x0a') || (c == '\x0d') || (c == '\n')) {
					if (content_found) break;
					c = ' ';
				} else if (Characters__is_whitespace(c) == FALSE) {
					content_found = TRUE;
				}
				PUT_TO(titling_line, c);
			}
		}
	}
	if (content_found == FALSE) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text, "extension doesn't have an identifying title line at the top");
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	}
	Str__trim_white_space(titling_line);
	Works__normalise_casing_mixed(titling_line);

}
#line 165 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 229 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	inchar32_t c;
	int found_start = FALSE;
	while ((c = TextFiles__utf8_fgetc(EXTF, NULL, NULL)) != CH32EOF) {
		if ((c == '\x0a') || (c == '\x0d') || (c == '\n') || (c == '\t')) c = ' ';
		if ((c != ' ') && (found_start == FALSE)) {
			if (c == '"') found_start = TRUE;
			else break;
		} else {
			if (c == '"') break;
			if (found_start) PUT_TO(E->rubric_as_lexed, c);
		}
	}

}
#line 166 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 255 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	match_results mr = Regexp__create_mr();
	if (Str__get_last_char(titling_line) == '.') Str__delete_last_character(titling_line);
	if ((Regexp__match(&mr, titling_line, U"(%c*) Begin Here")) ||
		(Regexp__match(&mr, titling_line, U"(%c*) Begins Here"))) {
		Str__copy(titling_line, mr.exp[0]);
	} else {
		if ((Regexp__match(&mr, titling_line, U"(%c*) Start Here")) ||
			(Regexp__match(&mr, titling_line, U"(%c*) Starts Here"))) {
			Str__copy(titling_line, mr.exp[0]);
		}
		if (E->has_literate_source == FALSE)
			Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
				TL_IS_5738));
	}
	
{
#line 281 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (Regexp__match(&mr, titling_line, U"Version (%c*?) Of (%c*)")) {
		Str__copy(version_text, mr.exp[0]);
		Str__copy(titling_line, mr.exp[1]);
	}

}
#line 269 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (Regexp__match(&mr, titling_line, U"The (%c*)")) Str__copy(titling_line, mr.exp[0]);
	
{
#line 291 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	int quote_found = FALSE, brackets_underflowed = FALSE, brackets_in_author = FALSE;
	int which = 1, bl = 0;
	for (int i=0; i<Str__len(titling_line); i++) {
		inchar32_t c = Str__get_at(titling_line, i);
		if (c == '(') { bl++; if (which == 2) brackets_in_author = TRUE; }
		if (c == ')') { bl--; if (bl < 0) brackets_underflowed = TRUE; }
		if (c == '\"') quote_found = TRUE;
		if ((bl == 0) && (Str__includes_at(titling_line, i, TL_IS_5739))) {
			if (which == 1) {
				i += 3;
				which = 2;
				continue;
			}
		}
		if (which == 1) PUT_TO(claimed_title, c);
		else PUT_TO(claimed_author_name, c);
	}
	if ((bl != 0) || (brackets_underflowed))
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5740));
	else if (brackets_in_author)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5741));
	if (quote_found)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5742));
	if (which == 1)
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1,
			TL_IS_5743));
	Str__trim_white_space(claimed_title);
	Str__trim_white_space(claimed_author_name);

}
#line 271 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 327 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (Regexp__match(&mr, claimed_title, U"(%c*?) *(%(%c*%))")) {
		Str__copy(claimed_title, mr.exp[0]);
		Str__copy(reqs, mr.exp[1]);
	}

}
#line 272 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	Regexp__dispose_of(&mr);

}
#line 167 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (Str__len(version_text) > 0) {
		V = VersionNumbers__from_text(version_text);
		if (VersionNumbers__is_null(V)) {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text, "the version number '%S' is malformed", version_text);
			Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}
	if ((Str__len(version_text) == 0) && (C->location_if_path)) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text, "an extension stored in a directory must have a version number");
		Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
		V = VersionNumbers__from_text(TL_IS_5737);
	}

}
#line 140 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
		fclose(EXTF);
	}
	if ((C->location_if_path) && (acceptably_named == FALSE)) {
		TEMPORARY_TEXT(correct_leafname)
		WRITE_TO(correct_leafname, "%S.i7x", claimed_title);
		if (Str__ne_insensitive(correct_leafname, Filenames__get_leafname(extension_source_filename))) {
			int allow = FALSE;
			if ((repair_mode) &&
				(Extensions__rename_file(extension_source_filename, correct_leafname)))
				allow = TRUE;
			if (allow == FALSE) {
				TEMPORARY_TEXT(error_text)
				WRITE_TO(error_text,
					"the source file in the extension is called '%S' but should be '%S' to match the contents",
					Filenames__get_leafname(extension_source_filename), correct_leafname);
				Copies__attach_error(C, CopyErrors__new_T(EXT_BAD_FILENAME_CE, -1, error_text));
				DISCARD_TEXT(error_text)
			}
		}
	}
	DISCARD_TEXT(titling_line)
	DISCARD_TEXT(version_text)

}
#line 55 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 333 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (Str__len(claimed_title) == 0) { WRITE_TO(claimed_title, "Unknown"); }
	if (Str__len(claimed_author_name) == 0) { WRITE_TO(claimed_author_name, "Anonymous"); }
	if (Str__len(claimed_title) > MAX_EXTENSION_TITLE_LENGTH)
		Copies__attach_error(C,
			CopyErrors__new_N(EXT_TITLE_TOO_LONG_CE, -1, Str__len(claimed_title)));
	if (Str__len(claimed_author_name) > MAX_EXTENSION_AUTHOR_LENGTH)
		Copies__attach_error(C,
			CopyErrors__new_N(EXT_AUTHOR_TOO_LONG_CE, -1, Str__len(claimed_author_name)));
	C->edition = Editions__new(
		Works__new_raw(C->edition->work->genre, claimed_title, claimed_author_name), V);
	if (Str__len(reqs) > 0) {
		compatibility_specification *CS = Compatibility__from_text(reqs);
		if (CS) C->edition->compatibility = CS;
		else {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "cannot read compatibility '%S'", reqs);
			Copies__attach_error(C, CopyErrors__new_T(EXT_MISWORDED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}

}
#line 56 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (Works__is_basic_inform(C->edition->work)) E->standard = TRUE;
	if (Works__is_standard_rules(C->edition->work)) E->standard = TRUE;
	if (C->location_if_path) {
		text_stream *force_JSON_write = NULL;
		linked_list *missing_kits = NEW_LINKED_LIST(text_stream);
		TEMPORARY_TEXT(JSON_author_name)
		TEMPORARY_TEXT(JSON_title)
		
{
#line 355 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	filename *F = Filenames__in(C->location_if_path, TL_IS_5744);
	if (TextFiles__exists(F)) {
		JSONMetadata__read_metadata_file(C, F, JSON_title, JSON_author_name);
		if (C->metadata_record) {
			
{
#line 383 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	JSON_value *activates = JSON__look_up_object(C->metadata_record, TL_IS_5748);
	if (activates) {
		JSON_value *V;
		LOOP_OVER_LINKED_LIST(V, JSON_value, activates->if_list)
			Extensions__activation(E, V->if_string, TRUE);
	}
	JSON_value *deactivates = JSON__look_up_object(C->metadata_record, TL_IS_5749);
	if (deactivates) {
		JSON_value *V;
		LOOP_OVER_LINKED_LIST(V, JSON_value, deactivates->if_list)
			Extensions__activation(E, V->if_string, FALSE);
	}

}
#line 359 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
			JSON_value *extension_details =
				JSON__look_up_object(C->metadata_record, TL_IS_5745);
			if (extension_details) 
{
#line 397 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	;

}
#line 362 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
			JSON_value *needs = JSON__look_up_object(C->metadata_record, TL_IS_5746);
			if (needs) {
				JSON_value *V;
				LOOP_OVER_LINKED_LIST(V, JSON_value, needs->if_list)
					
{
#line 400 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	int parity = TRUE;
	JSON_value *if_clause = JSON__look_up_object(V, TL_IS_5750);
	JSON_value *unless_clause = JSON__look_up_object(V, TL_IS_5751);
	if (unless_clause) {
		if_clause = unless_clause; parity = FALSE;
	}
	if (if_clause) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "extension dependencies must be unconditional");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}
	JSON_value *need_clause = JSON__look_up_object(V, TL_IS_5752);
	if (need_clause) {
		JSON_value *need_type = JSON__look_up_object(need_clause, TL_IS_5753);
		JSON_value *need_title = JSON__look_up_object(need_clause, TL_IS_5754);
		JSON_value *need_author = JSON__look_up_object(need_clause, TL_IS_5755);
		JSON_value *need_version = JSON__look_up_object(need_clause, TL_IS_5756);
		if (Str__eq(need_type->if_string, TL_IS_5757))
			
{
#line 431 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	text_stream *extension_title = need_title->if_string;
	text_stream *extension_author = need_author?(need_author->if_string):NULL;
	inbuild_work *work = Works__new(extension_genre, extension_title, extension_author);
	if (need_version) 
{
#line 438 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	semantic_version_number V = VersionNumbers__from_text(need_version->if_string);
	if (VersionNumbers__is_null(V)) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot read version number '%S'", need_version->if_string);
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	} else {
		inbuild_requirement *req = Requirements__new(work,
			VersionNumberRanges__compatibility_range(V));
		ADD_TO_LINKED_LIST(req, inbuild_requirement, E->extensions);
	}

}
#line 434 "inbuild/supervisor-module/Chapter 5/Extension Services.w"

	else 
{
#line 451 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	inbuild_requirement *req = Requirements__any_version_of(work);
	ADD_TO_LINKED_LIST(req, inbuild_requirement, E->extensions);

}
#line 435 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;

}
#line 419 "inbuild/supervisor-module/Chapter 5/Extension Services.w"

		else if (Str__eq(need_type->if_string, TL_IS_5758))
			
{
#line 455 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	text_stream *kit_title = need_title->if_string;
	text_stream *kit_author = need_author?(need_author->if_string):NULL;
	inbuild_work *work = Works__new(kit_genre, kit_title, kit_author);
	if (need_version) 
{
#line 462 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	semantic_version_number V = VersionNumbers__from_text(need_version->if_string);
	if (VersionNumbers__is_null(V)) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot read version number '%S'", need_version->if_string);
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	} else {
		inbuild_requirement *req = Requirements__new(work,
			VersionNumberRanges__compatibility_range(V));
		ADD_TO_LINKED_LIST(req, inbuild_requirement, E->kits);
	}

}
#line 458 "inbuild/supervisor-module/Chapter 5/Extension Services.w"

	else 
{
#line 475 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	inbuild_requirement *req = Requirements__any_version_of(work);
	ADD_TO_LINKED_LIST(req, inbuild_requirement, E->kits);

}
#line 459 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;

}
#line 421 "inbuild/supervisor-module/Chapter 5/Extension Services.w"

		else {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "an extension can only have extensions and kits as dependencies");
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}

}
#line 367 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
			}
		}
	} else {
		SVEXPLAIN(2, "(no JSON metadata file found at %f)\n", F);
		if (repair_mode) {
			force_JSON_write = TL_IS_5747;
		} else {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text, "the extension directory contains no 'extension_metadata.json' file");
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}

}
#line 64 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
		
{
#line 483 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	semantic_version_number V2 = C->edition->version;
	if (VersionNumbers__ne(V, V2)) {
		if (repair_mode) {
			force_JSON_write = TL_IS_5759;
			C->edition->version = V;
		} else {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text, "the extension itself gives version number '%v', "
				"but the metadata file says '%v': these need to match", &V, &V2);
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}
	if (Str__ne(JSON_title, C->edition->work->title)) {
		if (repair_mode) {
			force_JSON_write = TL_IS_5760;
		} else {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text, "the extension itself gives title '%S', "
				"but the metadata file says '%S': these need to match",
				C->edition->work->title, JSON_title);
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}
	if (Str__ne(JSON_author_name, C->edition->work->author_name)) {
		if (repair_mode) {
			force_JSON_write = TL_IS_5761;
		} else {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text, "the extension itself gives author name '%S', "
				"but the metadata file says '%S': these need to match",
				C->edition->work->author_name, JSON_author_name);
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		}
	}

}
#line 65 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
		
{
#line 522 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (repair_mode) {
		pathname *P = C->location_if_path;
		P = Pathnames__down(P, TL_IS_5762);
		if (Directories__exists(P)) {
			P = Pathnames__down(P, TL_IS_5763);
			if (Directories__exists(P)) {
				linked_list *L = Directories__listing(P);
				text_stream *entry;
				LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
					if (Platform__is_folder_separator(Str__get_last_char(entry))) {
						Str__delete_last_character(entry);
						if (Str__ends_with(entry, TL_IS_5764)) {
							text_stream *kit_title = entry;
							inbuild_work *work = Works__new(kit_genre, kit_title, NULL);
							inbuild_requirement *req;
							int found = FALSE;
							LOOP_OVER_LINKED_LIST(req, inbuild_requirement, E->kits)
								if (Str__eq_insensitive(req->work->title, kit_title))
									found = TRUE;
							if (found == FALSE) {
								inbuild_requirement *req = Requirements__any_version_of(work);
								ADD_TO_LINKED_LIST(req, inbuild_requirement, E->kits);
								force_JSON_write = TL_IS_5765;
								ADD_TO_LINKED_LIST(kit_title, text_stream, missing_kits);
							}
						}
					}
				}
			}
		}
	}

}
#line 66 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
		if (force_JSON_write) 
{
#line 559 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (repair_mode == FALSE)
		internal_error("should not try to write JSON except in repair mode");
	if (C->location_if_path == NULL)
		internal_error("should not try to write JSON except for a directory extension");
	int write_legal = FALSE;
	if ((C->metadata_record) && (JSON__look_up_object(C->metadata_record, TL_IS_5766)))
		write_legal = TRUE;
	JSON_value *is_object = NULL;
	
{
#line 576 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (C->metadata_record) is_object = JSON__look_up_object(C->metadata_record, TL_IS_5768);
	if (is_object == NULL) {
		is_object = JSON__new_object();
		C->metadata_record = JSON__new_object();
		JSON__add_to_object(C->metadata_record, TL_IS_5769, is_object);
	}

}
#line 567 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	
{
#line 584 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	JSON__change_object(is_object, TL_IS_5770, JSON__new_string(TL_IS_5771));
	JSON__change_object(is_object, TL_IS_5772, JSON__new_string(C->edition->work->title));
	JSON__change_object(is_object, TL_IS_5773, JSON__new_string(C->edition->work->author_name));
	TEMPORARY_TEXT(v)
	WRITE_TO(v, "%v", &(C->edition->version));
	JSON__change_object(is_object, TL_IS_5774, JSON__new_string(v));
	DISCARD_TEXT(v)

}
#line 568 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (LinkedLists__len(missing_kits) > 0)
		
{
#line 593 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	JSON_value *needs_array = NULL;
	if (C->metadata_record) needs_array = JSON__look_up_object(C->metadata_record, TL_IS_5775);
	if (needs_array == NULL) {
		needs_array = JSON__new_array();
		JSON__add_to_object(C->metadata_record, TL_IS_5776, needs_array);
	}
	text_stream *kit_title;
	LOOP_OVER_LINKED_LIST(kit_title, text_stream, missing_kits) {
		JSON_value *need_object = JSON__new_object();
		JSON_value *type_string = JSON__new_string(TL_IS_5777);
		JSON__add_to_object(need_object, TL_IS_5778, type_string);
		JSON_value *title_string = JSON__new_string(kit_title);
		JSON__add_to_object(need_object, TL_IS_5779, title_string);
		JSON_value *dep_object = JSON__new_object();
		JSON__add_to_object(dep_object, TL_IS_5780, need_object);
		JSON__add_to_array(needs_array, dep_object);
	}

}
#line 570 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	if (write_legal)
		JSON__change_object(C->metadata_record, TL_IS_5767, Licences__to_JSON(C->licence));
	
{
#line 612 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	filename *F = Filenames__in(C->location_if_path, TL_IS_5781);
	text_stream JSONF_struct;
	text_stream *OUT = &JSONF_struct;
	if (STREAM_OPEN_TO_FILE(OUT, F, UTF8_ENC) == FALSE) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text, "extension metadata file 'extension_metadata.json' was missing "
			"or incorrect, and I was unable to write a better one");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	} else {
		JSON__encode(OUT, C->metadata_record);
		STREAM_CLOSE(OUT);
		WRITE_TO(STDERR, "(Writing JSON metadata file to %f, because %S)\n", F, force_JSON_write);
	}

}
#line 573 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;

}
#line 67 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
		DISCARD_TEXT(JSON_author_name)
		DISCARD_TEXT(JSON_title)
	}
	DISCARD_TEXT(claimed_author_name)
	DISCARD_TEXT(claimed_title)
	DISCARD_TEXT(reqs)
}

#line 630 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__update_metadata(inform_extension *E, int write_legal,
	text_stream *force_JSON_write) {
	inbuild_copy *C = E->as_copy;
	if (write_legal)
		JSON__change_object(C->metadata_record, TL_IS_5782, Licences__to_JSON(C->licence));
	
{
#line 612 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	filename *F = Filenames__in(C->location_if_path, TL_IS_5781);
	text_stream JSONF_struct;
	text_stream *OUT = &JSONF_struct;
	if (STREAM_OPEN_TO_FILE(OUT, F, UTF8_ENC) == FALSE) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text, "extension metadata file 'extension_metadata.json' was missing "
			"or incorrect, and I was unable to write a better one");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	} else {
		JSON__encode(OUT, C->metadata_record);
		STREAM_CLOSE(OUT);
		WRITE_TO(STDERR, "(Writing JSON metadata file to %f, because %S)\n", F, force_JSON_write);
	}

}
#line 635 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
}

#line 641 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__activation(inform_extension *E, text_stream *name, int act) {
	element_activation *EA = CREATE(element_activation);
	EA->element_name = Str__duplicate(name);
	EA->activate = act;
	ADD_TO_LINKED_LIST(EA, element_activation, E->activations);
}

#line 651 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
inform_extension *Extensions__from_copy(inbuild_copy *C) {
	inform_extension *ext = ExtensionBundleManager__from_copy(C);
	if (ext == NULL) ext = ExtensionManager__from_copy(C);
	return ext;
}

#line 657 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
filename *Extensions__main_source_file(inbuild_copy *C) {
	filename *F = C->location_if_file;
	if (F == NULL) {
		pathname *P = C->location_if_path;
		if (P) {
			TEMPORARY_TEXT(leaf)
			WRITE_TO(leaf, "%S.i7x", C->edition->work->title);
			F = Filenames__in(Pathnames__down(P, TL_IS_5783), leaf);
			DISCARD_TEXT(leaf)
		}
	}
	return F;
}

#line 671 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
filename *Extensions__alternative_source_file(pathname *P) {
	if (P) {
		P = Pathnames__down(P, TL_IS_5784);
		filename *A = Filenames__in(P, TL_IS_5785);
		if (TextFiles__exists(A)) return A;
		linked_list *L = Directories__listing(P);
		text_stream *entry;
		LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
			if (Platform__is_folder_separator(Str__get_last_char(entry)) == FALSE) {
				filename *F = Filenames__in(P, entry);
				TEMPORARY_TEXT(fext)
				Filenames__write_extension(fext, F);
				if (Str__eq_insensitive(fext, TL_IS_5786)) A = F;
				DISCARD_TEXT(fext)
				if (A) break;
			}
		}
		return A;
	}
	return NULL;
}

#line 693 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
pathname *Extensions__materials_path(inform_extension *E) {
	pathname *P = E->as_copy->location_if_path;
	if (P) P = Pathnames__down(P, TL_IS_5787);
	return P;
}

#line 699 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
inbuild_nest *Extensions__materials_nest(inform_extension *E) {
	pathname *P = Extensions__materials_path(E);
	if ((E->materials_nest == NULL) && (P)) {
		E->materials_nest = Nests__new(P);
		Nests__set_tag(E->materials_nest, EXTENSION_NEST_TAG);
	}
	return E->materials_nest;
}

#line 711 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__set_word_count(inform_extension *E, int wc) {
	E->word_count = wc;
}

#line 715 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__get_word_count(inform_extension *E) {
	return E->word_count;
}

#line 719 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
text_stream *Extensions__get_sort_word_count(inform_extension *E) {
	text_stream *T = Str__new();
	WRITE_TO(T, "%8d", E->word_count);
	return T;
}

#line 725 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__compare_by_edition(inform_extension *E1, inform_extension *E2) {
	if ((E1 == NULL) || (E2 == NULL)) internal_error("bad work match");
	int d = Works__cmp(E1->as_copy->edition->work, E2->as_copy->edition->work);
	if (d != 0) return d;
	return VersionNumbers__cmp(
		E1->as_copy->edition->version, E2->as_copy->edition->version);
}

#line 733 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__compare_by_author(inform_extension *E1, inform_extension *E2) {
	if ((E1 == NULL) || (E2 == NULL)) internal_error("bad work match");
	int d = Str__cmp(E2->as_copy->edition->work->author_name,
		E1->as_copy->edition->work->author_name);
	if (d != 0) return d;
	return Extensions__compare_by_edition(E1, E2);
}

#line 741 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__compare_by_title(inform_extension *E1, inform_extension *E2) {
	if ((E1 == NULL) || (E2 == NULL)) internal_error("bad work match");
	int d = Str__cmp(E2->as_copy->edition->work->title,
		E1->as_copy->edition->work->title);
	if (d != 0) return d;
	return Extensions__compare_by_edition(E1, E2);
}

#line 749 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__compare_by_length(inform_extension *E1, inform_extension *E2) {
	if ((E1 == NULL) || (E2 == NULL)) internal_error("bad work match");
	int d = Str__cmp(
		Extensions__get_sort_word_count(E2), Extensions__get_sort_word_count(E1));
	if (d != 0) return d;
	return Extensions__compare_by_edition(E1, E2);
}

#line 763 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__set_associated_project(inform_extension *E, inform_project *P) {
	E->read_into_project = P;
}

#line 771 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
linked_list *Extensions__nest_list(inform_extension *E) {
	if (E == NULL) return Supervisor__shared_nest_list();
	RUN_ONLY_FROM_PHASE(NESTED_INBUILD_PHASE)
	if (LinkedLists__len(E->search_list) == 0) {
		inform_project *proj = E->read_into_project;
		if (proj) ADD_TO_LINKED_LIST(proj->materials_nest, inbuild_nest, E->search_list);
		inbuild_nest *N;
		linked_list *L = Supervisor__shared_nest_list();
		LOOP_OVER_LINKED_LIST(N, inbuild_nest, L)
			ADD_TO_LINKED_LIST(N, inbuild_nest, E->search_list);
	}
	return E->search_list;
}

#line 791 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__activate_elements(inform_extension *E, inform_project *proj) {
	element_activation *EA;
	LOOP_OVER_LINKED_LIST(EA, element_activation, E->activations) {
		compiler_feature *P = Features__from_name(EA->element_name);
		if (P == NULL) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "extension metadata refers to unknown compiler feature '%S'", EA->element_name);
			Copies__attach_error(E->as_copy, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		} else {
			if (EA->activate) Features__activate(P);
			else if (Features__deactivate(P) == FALSE) {
				TEMPORARY_TEXT(err)
				WRITE_TO(err, "extension metadata asks to deactivate mandatory compiler feature '%S'",
					EA->element_name);
				Copies__attach_error(E->as_copy, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
				DISCARD_TEXT(err)
			}
		}
	}
	linked_list *L = NEW_LINKED_LIST(inbuild_nest);
	inbuild_nest *N = Extensions__materials_nest(E);
	ADD_TO_LINKED_LIST(N, inbuild_nest, L);
	inbuild_requirement *req;
	LOOP_OVER_LINKED_LIST(req, inbuild_requirement, E->kits) {
		if (Projects__add_kit_dependency(proj,
			req->work->raw_title, NULL, NULL, NULL, L) == FALSE) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err,
				"extension metadata says that the extension contains the kit '%S', but it doesn't",
				req->work->raw_title);
			Copies__attach_error(E->as_copy, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}
}

#line 840 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__construct_graph(inform_extension *E) {
	if (Supervisor__project_set_at_command_line() == NULL) {
		Copies__get_source_text(E->as_copy, TL_IS_5788);
		Sentences__set_start_of_source(sfsm, -1);
		Inclusions__traverse(E->as_copy, E->syntax_tree);
		linked_list *L = NEW_LINKED_LIST(inbuild_nest);
		inbuild_nest *N = Extensions__materials_nest(E);
		ADD_TO_LINKED_LIST(N, inbuild_nest, L);
		inbuild_requirement *req;
		LOOP_OVER_LINKED_LIST(req, inbuild_requirement, E->kits) {
			inform_kit *K = Kits__find_by_name(req->work->raw_title, L, NULL);
			if (K) Graphs__need_this_to_use(E->as_copy->vertex, K->as_copy->vertex);
		}
	}
}

#line 865 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__read_source_text_for(inform_extension *E) {
	inform_language *L = Languages__find_for(TL_IS_5789, Extensions__nest_list(E));
	Languages__read_Preform_definition(L, Extensions__nest_list(E));
	filename *F = NULL;
	ls_web *W = NULL;
	if (E->has_literate_source) {
		pathname *P = Pathnames__down(E->as_copy->location_if_path, TL_IS_5790);
		F = Filenames__in(P, TL_IS_5791);
		wcl_declaration *D = WCL__read_web_or_halt(NULL, F, NULL);
		W = WebStructure__from_declaration(D);
		WebStructure__set_language(W, Languages__find(W, TL_IS_5792));
	} else {
		F = Extensions__main_source_file(E->as_copy);
	}
	TEMPORARY_TEXT(synopsis)
	
{
#line 906 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (VersionNumbers__is_null(E->as_copy->edition->version) == FALSE)
		WRITE_TO(synopsis, "version %v of ", &(E->as_copy->edition->version));
	WRITE_TO(synopsis, "%S by %S",
		E->as_copy->edition->work->title,
		E->as_copy->edition->work->author_name);
	LOOP_THROUGH_TEXT(pos, synopsis)
		Str__put(pos,
			Characters__make_filename_safe(
				Str__get(pos)));

}
#line 880 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
	E->read_into_file = SourceText__read_file(E->as_copy, W, F, synopsis, FALSE);
	SVEXPLAIN(1, "(from %f)\n", F);
	DISCARD_TEXT(synopsis)
	if (E->read_into_file) {
		text_stream *doc = TextFromFiles__torn_off_documentation(E->read_into_file);
		if (Str__len(doc) > 0)
			E->documentation = DocumentationCompiler__compile_from_text(doc, E, NULL);
		else E->documentation = NULL;
		E->read_into_file->your_ref = STORE_POINTER_inbuild_copy(E->as_copy);
		
{
#line 923 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	wording EXW = E->read_into_file->text_read;
	E->body_text = EXW;
	E->body_text_unbroken = TRUE; 
	inform_project *project = E->read_into_project;
	if (project) E->syntax_tree = project->syntax_tree;
	Sentences__break_into_extension_copy(E->syntax_tree,
		E->body_text, E->as_copy, project);
	E->body_text_unbroken = FALSE;

}
#line 890 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
		E->body_text_unbroken = FALSE;
	}
}

#line 935 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
source_location Extensions__top_line_location(inform_extension *E) {
	source_location sl;
	sl.file_of_origin = E->read_into_file;
	sl.line_number = 1;
	return sl;
}

#line 945 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
compiled_documentation *Extensions__get_documentation(inform_extension *E,
	filename *sitemap) {
	if (E == NULL) return NULL;
	int was = SourceText__for_documentation_only(TRUE);
	Copies__get_source_text(E->as_copy, TL_IS_5793); 
	SourceText__for_documentation_only(was);
	if (E->documentation_sought == FALSE) {
		if (E->as_copy->location_if_path) {
			pathname *D = Pathnames__down(E->as_copy->location_if_path, TL_IS_5794);
			if (Directories__exists(D)) 
{
#line 962 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
	if (E->documentation) {
		TEMPORARY_TEXT(error_text)
		WRITE_TO(error_text,
			"this extension provides documentation both as a file and in its source");
		Copies__attach_error(E->as_copy, CopyErrors__new_T(EXT_MISWORDED_CE, -1, error_text));
		DISCARD_TEXT(error_text)
	} else {
		E->documentation = DocumentationCompiler__compile_from_path(D, E, sitemap);
	}

}
#line 954 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
;
		}
		E->documentation_sought = TRUE;
	}
	return E->documentation;
}

#line 975 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__document(inform_extension *E, pathname *dest, filename *sitemap) {
	SVEXPLAIN(1, "(documenting %X to %p)\n", E->as_copy->edition->work, dest);
	compiled_documentation *cd = Extensions__get_documentation(E, sitemap);
	DocumentationRenderer__as_HTML(dest, cd, NULL, NULL);
}

#line 986 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
inform_extension *Extensions__corresponding_to(source_file *sf) {
	if (sf == NULL) return NULL;
	inbuild_copy *C = RETRIEVE_POINTER_inbuild_copy(sf->your_ref);
	if (C == NULL) return NULL;
	if ((C->edition->work->genre != extension_genre) &&
		(C->edition->work->genre != extension_bundle_genre)) return NULL;
	return Extensions__from_copy(C);
}

#line 995 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
inform_extension *Extensions__containing(parse_node *sentence) {
	wording W = Node__get_text(sentence);
	source_file *from = NULL;
	if (Wordings__nonempty(W)) from = Lexer__file_of_origin(Wordings__first_wn(W));
	inform_extension *E = Extensions__corresponding_to(from);
	return E;
}

#line 1006 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__write(OUTPUT_STREAM, inform_extension *E) {
	if (E == NULL) WRITE("none");
	else WRITE("%X", E->as_copy->edition->work);
}

#line 1011 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__write_name_to_file(inform_extension *E, OUTPUT_STREAM) {
	WRITE("%S", E->as_copy->edition->work->raw_title);
}

#line 1015 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__write_author_to_file(inform_extension *E, OUTPUT_STREAM) {
	WRITE("%S", E->as_copy->edition->work->raw_author_name);
}

#line 1029 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__set_rubric(inform_extension *E, text_stream *text) {
	if (E == NULL) internal_error("no extension");
	E->rubric_as_lexed = Str__duplicate(text);
	LOGIF(EXTENSIONS_CENSUS, "Extension rubric: %S\n", E->rubric_as_lexed);
}

#line 1035 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
text_stream *Extensions__get_rubric(inform_extension *E) {
	if (E == NULL) return NULL;
	return E->rubric_as_lexed;
}

#line 1044 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__set_extra_credit(inform_extension *E, text_stream *text) {
	if (E == NULL) internal_error("no extension");
	E->extra_credit_as_lexed = Str__duplicate(text);
	LOGIF(EXTENSIONS_CENSUS, "Extension extra credit: %S\n", E->extra_credit_as_lexed);
}

#line 1056 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int general_authorial_modesty = FALSE;
void Extensions__set_authorial_modesty(inform_extension *E) {
	if (E == NULL) internal_error("no extension");
	E->authorial_modesty = TRUE;
}
void Extensions__set_general_authorial_modesty(void) {
	general_authorial_modesty = TRUE;
}

#line 1070 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__set_inclusion_sentence(inform_extension *E, parse_node *N) {
	E->inclusion_sentence = N;
}
parse_node *Extensions__get_inclusion_sentence(inform_extension *E) {
	if (E == NULL) return NULL;
	return E->inclusion_sentence;
}

#line 1081 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__is_standard(inform_extension *E) {
	if (E == NULL) return FALSE;
	return E->standard;
}

#line 1089 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
inform_extension *Extensions__find_by_name(text_stream *name, text_stream *author,
	linked_list *nest_list, inbuild_requirement *req) {
	if (req == NULL) req = Requirements__any_version_of(Works__new(extension_bundle_genre, name, author));
	inbuild_search_result *R = Nests__search_for_best(req, nest_list);
	if (R == NULL) return NULL;
	inbuild_copy *C = R->copy;
	return ExtensionBundleManager__from_copy(C);
}

#line 1105 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
void Extensions__must_satisfy(inform_extension *E, inbuild_requirement *req) {
	if (E->must_satisfy == NULL) E->must_satisfy = req;
	else VersionNumberRanges__intersect_range(E->must_satisfy->version_range, req->version_range);
}

#line 1115 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__satisfies(inform_extension *E) {
	if (E == NULL) return FALSE;
	return Requirements__meets(E->as_copy->edition, E->must_satisfy);
}

#line 1123 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__rename_directory(pathname *P, text_stream *new_name) {
	TEMPORARY_TEXT(task)
	WRITE_TO(task, "(Changing directory name '%p' to '%S')\n", P, new_name);
	int rv = Directories__rename(P, new_name);
	if (rv) WRITE_TO(STDOUT, "%S", task);
	return rv;
}

#line 1131 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__rename_file(filename *F, text_stream *new_name) {
	TEMPORARY_TEXT(task)
	WRITE_TO(task, "(Changing file name '%f' to '%S')\n", F, new_name);
	int rv = Filenames__rename(F, new_name);
	if (rv) WRITE_TO(STDOUT, "%S", task);
	return rv;
}

#line 1142 "inbuild/supervisor-module/Chapter 5/Extension Services.w"
int Extensions__modernise(inform_extension *E, text_stream *OUT) {
	if (E->as_copy->edition->work->genre == extension_bundle_genre) {
		WRITE("already in directory format\n");
		return TRUE;
	}
	ExtensionConverter__go(E, OUT);
	return TRUE;
}

#line 63 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__scan(inbuild_copy *C) {
	inform_kit *K = CREATE(inform_kit);
	K->as_copy = C;
	if (C == NULL) internal_error("no copy to scan");
	Copies__set_metadata(C, STORE_POINTER_inform_kit(K));

	K->attachment_point = Str__new();
	WRITE_TO(K->attachment_point, "/main/%S", C->edition->work->title);
	K->priority = 10;

	K->early_source = NULL;
	K->ittt = NEW_LINKED_LIST(inform_kit_ittt);
	K->kind_definitions = NEW_LINKED_LIST(text_stream);
	K->extensions = NEW_LINKED_LIST(inbuild_requirement);
	K->activations = NEW_LINKED_LIST(element_activation);
	K->configurations = NEW_LINKED_LIST(kit_configuration);
	K->index_structure = NULL;
	K->defines_Main = FALSE;
	K->supports_nl = FALSE;

	filename *F = Filenames__in(C->location_if_path, TL_IS_5795);
	if (TextFiles__exists(F) == FALSE)
		SVEXPLAIN(2, "(no JSON metadata file found at %f)\n", F);
	JSONMetadata__read_metadata_file(C, F, NULL, NULL);

	if (C->metadata_record) {
		
{
#line 103 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	JSON_value *activates = JSON__look_up_object(C->metadata_record, TL_IS_5798);
	if (activates) {
		JSON_value *E;
		LOOP_OVER_LINKED_LIST(E, JSON_value, activates->if_list)
			Kits__activation(K, E->if_string, TRUE);
	}
	JSON_value *deactivates = JSON__look_up_object(C->metadata_record, TL_IS_5799);
	if (deactivates) {
		JSON_value *E;
		LOOP_OVER_LINKED_LIST(E, JSON_value, deactivates->if_list)
			Kits__activation(K, E->if_string, FALSE);
	}

}
#line 89 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
		JSON_value *kit_details =
			JSON__look_up_object(C->metadata_record, TL_IS_5796);
		if (kit_details) 
{
#line 117 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	JSON_value *has_priority = JSON__look_up_object(kit_details, TL_IS_5800);
	if (has_priority) K->priority = has_priority->if_integer;
	JSON_value *defines_Main = JSON__look_up_object(kit_details, TL_IS_5801);
	if (defines_Main) K->defines_Main = defines_Main->if_boolean;
	JSON_value *is_language_kit = JSON__look_up_object(kit_details, TL_IS_5802);
	if (is_language_kit) K->supports_nl = is_language_kit->if_boolean;
	JSON_value *indexes_with_structure =
		JSON__look_up_object(kit_details, TL_IS_5803);
	if (indexes_with_structure) K->index_structure = indexes_with_structure->if_string;
	JSON_value *provides_kinds = JSON__look_up_object(kit_details, TL_IS_5804);
	if (provides_kinds) {
		JSON_value *E;
		LOOP_OVER_LINKED_LIST(E, JSON_value, provides_kinds->if_list)
			ADD_TO_LINKED_LIST(E->if_string, text_stream, K->kind_definitions);
	}
	JSON_value *inserts_source_text = JSON__look_up_object(kit_details, TL_IS_5805);
	if (inserts_source_text) {
		K->early_source = Str__duplicate(inserts_source_text->if_string);
		WRITE_TO(K->early_source, "\n\n");
	}
	JSON_value *configs = JSON__look_up_object(kit_details, TL_IS_5806);
	if (configs) {
		int f = TRUE;
		
{
#line 220 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	JSON_value *E;
	LOOP_OVER_LINKED_LIST(E, JSON_value, configs->if_list) {
		kit_configuration *kc = CREATE(kit_configuration);
		kc->owner = K;
		kc->symbol_name = Str__duplicate(E->if_string);
		kc->is_flag = f;
		ADD_TO_LINKED_LIST(kc, kit_configuration, K->configurations);
	}

}
#line 140 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
	}
	configs = JSON__look_up_object(kit_details, TL_IS_5807);
	if (configs) {
		int f = FALSE;
		
{
#line 220 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	JSON_value *E;
	LOOP_OVER_LINKED_LIST(E, JSON_value, configs->if_list) {
		kit_configuration *kc = CREATE(kit_configuration);
		kc->owner = K;
		kc->symbol_name = Str__duplicate(E->if_string);
		kc->is_flag = f;
		ADD_TO_LINKED_LIST(kc, kit_configuration, K->configurations);
	}

}
#line 145 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
	}

}
#line 92 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
		JSON_value *needs = JSON__look_up_object(C->metadata_record, TL_IS_5797);
		if (needs) {
			JSON_value *E;
			LOOP_OVER_LINKED_LIST(E, JSON_value, needs->if_list)
				
{
#line 149 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	int parity = TRUE;
	JSON_value *if_clause = JSON__look_up_object(E, TL_IS_5808);
	JSON_value *unless_clause = JSON__look_up_object(E, TL_IS_5809);
	if (unless_clause) {
		if_clause = unless_clause; parity = FALSE;
	}
	JSON_value *need_clause = JSON__look_up_object(E, TL_IS_5810);
	if (need_clause) {
		JSON_value *need_type = JSON__look_up_object(need_clause, TL_IS_5811);
		JSON_value *need_title = JSON__look_up_object(need_clause, TL_IS_5812);
		JSON_value *need_author = JSON__look_up_object(need_clause, TL_IS_5813);
		JSON_value *need_version = JSON__look_up_object(need_clause, TL_IS_5814);
		if (Str__eq(need_type->if_string, TL_IS_5815))
			
{
#line 174 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	if (if_clause) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "a kit can only have an extension as a dependency unconditionally");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}
	text_stream *extension_title = need_title->if_string;
	text_stream *extension_author = need_author?(need_author->if_string):NULL;
	inbuild_work *work = Works__new(extension_genre, extension_title, extension_author);
	if (need_version) 
{
#line 187 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	semantic_version_number V = VersionNumbers__from_text(need_version->if_string);
	if (VersionNumbers__is_null(V)) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot read version number '%S'", need_version->if_string);
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	} else {
		inbuild_requirement *req = Requirements__new(work,
			VersionNumberRanges__compatibility_range(V));
		ADD_TO_LINKED_LIST(req, inbuild_requirement, K->extensions);
	}

}
#line 183 "inbuild/supervisor-module/Chapter 5/Kit Services.w"

	else 
{
#line 200 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	inbuild_requirement *req = Requirements__any_version_of(work);
	ADD_TO_LINKED_LIST(req, inbuild_requirement, K->extensions);

}
#line 184 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;

}
#line 162 "inbuild/supervisor-module/Chapter 5/Kit Services.w"

		else if (Str__eq(need_type->if_string, TL_IS_5816))
			
{
#line 204 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	text_stream *if_kit = C->edition->work->title;
	if (if_clause) {
		JSON_value *if_type = JSON__look_up_object(if_clause, TL_IS_5817);
		if (Str__eq(if_type->if_string, TL_IS_5818) == FALSE) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "a kit dependency can only be conditional on other kits");
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		} else {
			JSON_value *if_title = JSON__look_up_object(if_clause, TL_IS_5819);
			if (if_title) if_kit = if_title->if_string; 
		}
	}
	Kits__dependency(K, if_kit, parity, need_title->if_string);

}
#line 164 "inbuild/supervisor-module/Chapter 5/Kit Services.w"

		else {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "a kit can only have extensions and kits as dependencies");
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}

}
#line 97 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
		}
	}
}

#line 233 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__dependency(inform_kit *K, text_stream *if_text, int inc, text_stream *then_text) {
	inform_kit_ittt *ITTT = CREATE(inform_kit_ittt);
	ITTT->if_name = Str__duplicate(if_text);
	ITTT->if_included = inc;
	ITTT->then_name = Str__duplicate(then_text);
	ADD_TO_LINKED_LIST(ITTT, inform_kit_ittt, K->ittt);
}

#line 245 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__activation(inform_kit *K, text_stream *name, int act) {
	element_activation *EA = CREATE(element_activation);
	EA->element_name = Str__duplicate(name);
	EA->activate = act;
	ADD_TO_LINKED_LIST(EA, element_activation, K->activations);
}

#line 257 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
inform_kit *Kits__find_by_name(text_stream *name, linked_list *nest_list,
	inbuild_requirement *req) {
	if (req == NULL) req = Requirements__any_version_of(Works__new(kit_genre, name, TL_IS_5820));
	inbuild_search_result *R = Nests__search_for_best(req, nest_list);
	if (R == NULL) return NULL;
	inbuild_copy *C = R->copy;
	return KitManager__from_copy(C);
}

#line 272 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
int Kits__perform_ittt(inform_kit *K, inform_project *project, int parity) {
	int changes_made = FALSE;
	inform_kit_ittt *ITTT;
	LOOP_OVER_LINKED_LIST(ITTT, inform_kit_ittt, K->ittt)
		if ((ITTT->if_included == parity) &&
			(Projects__uses_kit(project, ITTT->then_name) == FALSE) &&
			(Projects__uses_kit(project, ITTT->if_name) == ITTT->if_included)) {
			Projects__add_kit_dependency(project, ITTT->then_name, NULL, K, NULL, NULL);
			changes_made = TRUE;
		}
	return changes_made;
}

#if defined(CORE_MODULE)
#line 293 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__load_built_in_kind_constructors(inform_kit *K) {
	text_stream *segment;
	LOOP_OVER_LINKED_LIST(segment, text_stream, K->kind_definitions) {
		pathname *P = Pathnames__down(K->as_copy->location_if_path, TL_IS_5821);
		filename *F = Filenames__in(P, segment);
		LOG("Loading kinds definitions from %f\n", F);
		Kits__interpret_neptune(F);
	}
}
#endif

#if defined(CORE_MODULE)
#line 308 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__interpret_neptune(filename *neptune_file) {
	FILE *Input_File = NULL;
	int col = 1, cr, lc = 0;
	TEMPORARY_TEXT(heading_name)
	
{
#line 339 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	if (neptune_file) {
		Input_File = Filenames__fopen(neptune_file, "r");
		if (Input_File == NULL) {
			LOG("Filename was %f\n", neptune_file);
			StandardProblems__unlocated_problem(Task__syntax_tree(),
				_p_(BelievedImpossible), 
				"I couldn't open a Neptune file for defining built-in kinds.");
		}
	}

}
#line 312 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
	TEMPORARY_TEXT(command)
	TEMPORARY_TEXT(argument)
	do {
		Str__clear(command);
		Str__clear(argument);
		
{
#line 357 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	if (Input_File) cr = fgetc(Input_File);
	else cr = EOF;
	col++; if ((cr == 10) || (cr == 13)) col = 0;

}
#line 318 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
		if (cr == EOF) break;
		lc++;
		if ((cr == 10) || (cr == 13)) continue; 
		
{
#line 366 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	Str__clear(argument);
	if (Characters__is_space_or_tab((inchar32_t) cr) == FALSE) PUT_TO(argument, (inchar32_t) cr);
	int at_start = TRUE;
	while (TRUE) {
		
{
#line 357 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	if (Input_File) cr = fgetc(Input_File);
	else cr = EOF;
	col++; if ((cr == 10) || (cr == 13)) col = 0;

}
#line 370 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
		if ((cr == 10) || (cr == 13) || (cr == EOF)) break;
		if ((at_start) && (Characters__is_space_or_tab((inchar32_t) cr))) continue;
		PUT_TO(argument, (inchar32_t) cr); at_start = FALSE;
	}
	while (Characters__is_space_or_tab(Str__get_last_char(argument)))
		Str__delete_last_character(argument);

}
#line 322 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
		if ((Str__get_first_char(argument) == '!') ||
			(Str__get_first_char(argument) == 0)) continue; 
		text_file_position tfp = TextFiles__at(neptune_file, lc);
		parse_node *cs = current_sentence;
		current_sentence = NULL;
		NeptuneFiles__read_command(argument, &tfp);
		current_sentence = cs;
	} while (cr != EOF);
	DISCARD_TEXT(command)
	DISCARD_TEXT(argument)
	if (Input_File) { if (DL) STREAM_FLUSH(DL); fclose(Input_File); }
	DISCARD_TEXT(heading_name)
}
#endif

#line 384 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__activate_elements(inform_kit *K) {
	element_activation *EA;
	LOOP_OVER_LINKED_LIST(EA, element_activation, K->activations) {
		compiler_feature *P = Features__from_name(EA->element_name);
		if (P == NULL) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "kit metadata refers to unknown compiler feature '%S'", EA->element_name);
			Copies__attach_error(K->as_copy, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		} else {
			if (EA->activate) Features__activate(P);
			else if (Features__deactivate(P) == FALSE) {
				TEMPORARY_TEXT(err)
				WRITE_TO(err, "kit metadata asks to deactivate mandatory compiler feature '%S'",
					EA->element_name);
				Copies__attach_error(K->as_copy, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
				DISCARD_TEXT(err)
			}
		}
	}
}

#line 417 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__early_source_text(OUTPUT_STREAM, inform_kit *K) {
	inbuild_requirement *req;
	LOOP_OVER_LINKED_LIST(req, inbuild_requirement, K->extensions) {
		WRITE("Include ");
		if (VersionNumberRanges__is_any_range(req->version_range) == FALSE) {
			semantic_version_number V = req->version_range->lower.end_value;
			WRITE("version %v of ", &V);
		}
		WRITE("%S by %S.\n\n", req->work->title, req->work->author_name);
	}
	if (K->early_source) WRITE("%S\n\n", K->early_source);
}

#line 430 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
linked_list *Kits__inter_paths(linked_list *L) {
	linked_list *inter_paths = NEW_LINKED_LIST(pathname);
	inbuild_nest *N;
	LOOP_OVER_LINKED_LIST(N, inbuild_nest, L)
		ADD_TO_LINKED_LIST(KitManager__path_within_nest(N), pathname, inter_paths);
	return inter_paths;
}

#line 449 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__construct_graph(inform_kit *K) {
	RUN_ONLY_FROM_PHASE(GRAPH_CONSTRUCTION_INBUILD_PHASE)
	if (K == NULL) return;
	inbuild_copy *C = K->as_copy;
	pathname *P = C->location_if_path;
	build_vertex *KV = C->vertex; 
	linked_list *BVL = NEW_LINKED_LIST(build_vertex); 
	
{
#line 480 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	inter_architecture *A;
	LOOP_OVER(A, inter_architecture)
		if (Compatibility__test_architecture(K->as_copy->edition->compatibility, A)) {
			filename *F = Architectures__canonical_binary(P, A);
			build_vertex *BV = Graphs__file_vertex(F);
			if ((C->nest_of_origin) && (Nests__is_protected(C->nest_of_origin)))
				BV->never_build_this = TRUE;
			else 
{
#line 520 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	#ifdef BYTECODE_MODULE
	semantic_version_number V = BinaryInter__test_file_version(F);
	if ((VersionNumbers__is_null(V) == FALSE) &&
		(InterVersion__check_readable(V) == FALSE)) {
		semantic_version_number current_version = InterVersion__current();
		LOG("Forcing rebuild of '%f' because it uses Inter v%v, and we want %v\n",
			F, &V, &current_version);
		BV->always_build_this = TRUE;
	}
	#endif

}
#line 487 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
			Graphs__need_this_to_build(KV, BV);
			BuildSteps__attach(BV, build_kit_using_inter_skill, FALSE, NULL, A, K->as_copy);
			ADD_TO_LINKED_LIST(BV, build_vertex, BVL);
		}

}
#line 456 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;
	wcl_declaration *D = WCL__read_web(P, NULL);
	if (D) {
		ls_web *Wm = WebStructure__from_declaration(D);

		build_vertex *CV = Graphs__file_vertex(Wm->contents_filename); 
		
{
#line 494 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	build_vertex *BV;
	LOOP_OVER_LINKED_LIST(BV, build_vertex, BVL)
		Graphs__need_this_to_build(BV, CV);

}
#line 462 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;

		
{
#line 499 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
	ls_chapter *Cm;
	LOOP_OVER_LINKED_LIST(Cm, ls_chapter, Wm->chapters) {
		ls_section *Sm;
		LOOP_OVER_LINKED_LIST(Sm, ls_section, Cm->sections) {
			filename *SF = Sm->source_file_for_section;
			build_vertex *SV = Graphs__file_vertex(SF);
			build_vertex *BV;
			LOOP_OVER_LINKED_LIST(BV, build_vertex, BVL)
				Graphs__need_this_to_build(BV, SV);
		}
	}

}
#line 464 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
;

		inbuild_requirement *req;
		LOOP_OVER_LINKED_LIST(req, inbuild_requirement, K->extensions)
			Kits__add_extension_dependency(KV, req);
	}
}

#line 537 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
void Kits__add_extension_dependency(build_vertex *KV, inbuild_requirement *req) {
	build_vertex *RV = NULL;
	inform_extension *E;
	LOOP_OVER(E, inform_extension)
		if (Requirements__meets(E->as_copy->edition, req)) {
			RV = E->as_copy->vertex;
			build_vertex *V;
			int N = 0;
			LOOP_OVER_LINKED_LIST(V, build_vertex, KV->use_edges) {
				if ((V->type == REQUIREMENT_VERTEX) &&
					(Requirements__meets(E->as_copy->edition, V->as_requirement))) {
					LinkedLists__delete(N, KV->use_edges);
					break;
				}
				N++;
			}
			break;
		}
	if (RV == NULL) {
		build_vertex *V;
		int N = 0;
		LOOP_OVER_LINKED_LIST(V, build_vertex, KV->use_edges) {
			if ((V->type == REQUIREMENT_VERTEX) &&
				(Requirements__trumps(req, V->as_requirement))) {
				LinkedLists__delete(N, KV->use_edges);
				break;
			}
			N++;
		}
		RV = Graphs__req_vertex(req);
	}
	Graphs__need_this_to_use(KV, RV);
}

#line 576 "inbuild/supervisor-module/Chapter 5/Kit Services.w"
int Kits__configuration_is_a_flag(inform_kit *kit, text_stream *name) {
	kit_configuration *kc;
	LOOP_OVER_LINKED_LIST(kc, kit_configuration, kit->configurations)
		if (Str__eq_insensitive(kc->symbol_name, name))
			return kc->is_flag;
	return NOT_APPLICABLE;
}

#line 35 "inbuild/supervisor-module/Chapter 5/Language Services.w"
void Languages__scan(inbuild_copy *C) {
	inform_language *L = CREATE(inform_language);
	L->as_copy = C;
	if (C == NULL) internal_error("no copy to scan");
	Copies__set_metadata(C, STORE_POINTER_inform_language(L));
	TEMPORARY_TEXT(sentence_format)
	WRITE_TO(sentence_format, "%S language", C->edition->work->title);
	L->instance_name = Feeds__feed_text(sentence_format);
	DISCARD_TEXT(sentence_format)
	L->nl_instance = NULL;
	L->Preform_loaded = FALSE;
	L->adaptive_person = -1; 
	
	L->iso_code = TL_IS_5822;
	L->translated_name = TL_IS_5823;
	
	L->native_cue = NULL;
	L->belongs_to = NULL;
	for (int i=0; i<MAX_LSUPPORTS; i++) L->supports[i] = FALSE;

	filename *about_file = Filenames__in(Languages__path_to_bundle(L), TL_IS_5824);
	if (TextFiles__exists(about_file)) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "a language bundle should no longer use an 'about.txt' file");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}

	filename *F = Filenames__in(C->location_if_path, TL_IS_5825);
	if (TextFiles__exists(F)) {
		JSONMetadata__read_metadata_file(C, F, NULL, NULL);
		if (C->metadata_record) {
			JSON_value *language_details =
				JSON__look_up_object(C->metadata_record, TL_IS_5826);
			if (language_details) 
{
#line 94 "inbuild/supervisor-module/Chapter 5/Language Services.w"
	JSON_value *translated_name = JSON__look_up_object(language_details, TL_IS_5828);
	if (translated_name) L->translated_name = Str__duplicate(translated_name->if_string);

	JSON_value *iso_code = JSON__look_up_object(language_details, TL_IS_5829);
	if (iso_code) L->iso_code = Str__duplicate(iso_code->if_string);

	JSON_value *translated_syntax_cue = JSON__look_up_object(language_details, TL_IS_5830);
	if (translated_syntax_cue) L->native_cue = Str__duplicate(translated_syntax_cue->if_string);

	JSON_value *supports = JSON__look_up_object(language_details, TL_IS_5831);
	if (supports) {
		JSON_value *E;
		LOOP_OVER_LINKED_LIST(E, JSON_value, supports->if_list) {
			text_stream *key = E->if_string;
			if (Str__eq(key, TL_IS_5832)) L->supports[PLAYED_LSUPPORT] = TRUE;
			if (Str__eq(key, TL_IS_5833)) L->supports[WRITTEN_LSUPPORT] = TRUE;
			if (Str__eq(key, TL_IS_5834)) L->supports[INDEXED_LSUPPORT] = TRUE;
			if (Str__eq(key, TL_IS_5835)) L->supports[REPORTED_LSUPPORT] = TRUE;
		}
	}

}
#line 69 "inbuild/supervisor-module/Chapter 5/Language Services.w"

			else {
				TEMPORARY_TEXT(err)
				WRITE_TO(err, "'language_metadata.json' must contain a \"language-details\" field");
				Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
				DISCARD_TEXT(err)
			}
			JSON_value *needs = JSON__look_up_object(C->metadata_record, TL_IS_5827);
			if (needs) {
				TEMPORARY_TEXT(err)
				WRITE_TO(err, "language bundle is not allowed to have 'needs'");
				Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
				DISCARD_TEXT(err)
			}
		}
	} else {
		SVEXPLAIN(2, "(no JSON metadata file found at %f)\n", F);
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "a language bundle must now provide a 'language_metadata.json' file");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}
}

#line 116 "inbuild/supervisor-module/Chapter 5/Language Services.w"
pathname *Languages__path_to_bundle(inform_language *L) {
	return L->as_copy->location_if_path;
}

#line 123 "inbuild/supervisor-module/Chapter 5/Language Services.w"
void Languages__log(OUTPUT_STREAM, char *opts, void *vL) {
	inform_language *L = (inform_language *) vL;
	if (L == NULL) { LOG("<null-language>"); }
	else { LOG("%S", L->as_copy->edition->work->title); }
}

#line 135 "inbuild/supervisor-module/Chapter 5/Language Services.w"
void Languages__write_ISO_code(OUTPUT_STREAM, inform_language *L) {
	#ifdef CORE_MODULE
	if (L == NULL) L = DefaultLanguage__get(NULL);
	#endif
	WRITE("%S", L->iso_code);
}

#line 146 "inbuild/supervisor-module/Chapter 5/Language Services.w"
int Languages__supports(inform_language *L, int S) {
	if ((S<1) || (S>=MAX_LSUPPORTS)) internal_error("support out of range");
	if (L == NULL) return FALSE;
	return L->supports[S];
}

#line 158 "inbuild/supervisor-module/Chapter 5/Language Services.w"
void Languages__add_kit_dependencies_to_project(inform_language *L, inform_project *project) {
	TEMPORARY_TEXT(kitname)
	WRITE_TO(kitname, "%SLanguageKit", L->as_copy->edition->work->title);
	Projects__add_kit_dependency(project, kitname, L, NULL, NULL, NULL);
	DISCARD_TEXT(kitname)
}

#line 168 "inbuild/supervisor-module/Chapter 5/Language Services.w"
void Languages__construct_graph(inform_language *L) {
	if ((L) && (L->belongs_to)) {
		Graphs__need_this_to_use(L->as_copy->vertex, L->belongs_to->as_copy->vertex);
	}
}

#line 182 "inbuild/supervisor-module/Chapter 5/Language Services.w"
linked_list *search_list_for_Preform_callback = NULL;
int Languages__read_Preform_definition(inform_language *L, linked_list *S) {
	if (L == NULL) internal_error("no language");
	if (L->Preform_loaded == FALSE) {
		L->Preform_loaded = TRUE;
		search_list_for_Preform_callback = S;
		int n = (*shared_preform_callback)(L);
		if (n == 0) return FALSE;
	}
	return TRUE;
}

#line 199 "inbuild/supervisor-module/Chapter 5/Language Services.w"
inform_language *Languages__Preform_find(text_stream *name) {
	return Languages__find_for(name, search_list_for_Preform_callback);
}

#line 206 "inbuild/supervisor-module/Chapter 5/Language Services.w"
inform_language *Languages__find_for(text_stream *name, linked_list *search) {
	text_stream *author = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, name, U"(%c+) [Ll]anguage by (%c+)")) {
		name = mr.exp[0]; author = mr.exp[1];
	} else if (Regexp__match(&mr, name, U"(%c+) by (%c+)")) {
		name = mr.exp[0]; author = mr.exp[1];
	} else if (Regexp__match(&mr, name, U"(%c+) [Ll]anguage")) {
		name = mr.exp[0];
	}
	TEMPORARY_TEXT(title)
	WRITE_TO(title, "%S Language", name);
	inbuild_requirement *extension_req =
		Requirements__any_version_of(Works__new(extension_bundle_genre, title, author));
	inbuild_search_result *extension_R = Nests__search_for_best(extension_req, search);
	DISCARD_TEXT(title)
	if (extension_R) {
		inform_extension *E = Extensions__from_copy(extension_R->copy);
		inbuild_nest *N = Extensions__materials_nest(E);
		if (N) {
			linked_list *longer = NEW_LINKED_LIST(inbuild_nest);
			ADD_TO_LINKED_LIST(N, inbuild_nest, longer);
			inbuild_requirement *req =
				Requirements__any_version_of(Works__new(language_genre, name, TL_IS_5836));
			inbuild_search_result *R = Nests__search_for_best(req, longer);
			if (R) {
				inform_language *L = LanguageManager__from_copy(R->copy);
				L->belongs_to = E;
				Regexp__dispose_of(&mr);
				return L;
			}
		}
	}
	inbuild_requirement *req =
		Requirements__any_version_of(Works__new(language_genre, name, TL_IS_5837));
	inbuild_search_result *R = Nests__search_for_best(req, search);
	Regexp__dispose_of(&mr);
	if (R) return LanguageManager__from_copy(R->copy);
	return NULL;
}

#line 252 "inbuild/supervisor-module/Chapter 5/Language Services.w"
text_stream *Languages__find_by_native_cue(text_stream *cue, linked_list *search) {
	SVEXPLAIN(3, "(find language by native cue %S)\n", cue);
	linked_list *results = NEW_LINKED_LIST(inbuild_search_result);
	Nests__search_for(Requirements__anything_of_genre(language_genre), search, results);
	inbuild_search_result *search_result;
	LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, results) {
		inform_language *L = LanguageManager__from_copy(search_result->copy);
		if (Str__eq_insensitive(cue, L->native_cue)) {
			SVEXPLAIN(3, "(found at %p)\n", L->as_copy->location_if_path);
			return L->as_copy->edition->work->title;
		}
	}
	SVEXPLAIN(3, "(not found)\n");
	return NULL;
}

#line 268 "inbuild/supervisor-module/Chapter 5/Language Services.w"
int natural_language_NTMR(wording W, int *X, void **XP) {

#line 274 "inbuild/supervisor-module/Chapter 5/Language Services.w"
	inform_language *L;
	LOOP_OVER(L, inform_language)
		if (Wordings__match(W, Wordings__first_word(L->instance_name))) {
			*XP = L;;
			return TRUE;
		}
	return FAIL_NONTERMINAL;;
}

#line 18 "inbuild/supervisor-module/Chapter 5/Pipeline Services.w"
void Pipelines__scan(inbuild_copy *C) {
	inform_pipeline *P = CREATE(inform_pipeline);
	P->as_copy = C;
	P->version = VersionNumbers__null();
	if (C == NULL) internal_error("no copy to scan");
	Copies__set_metadata(C, STORE_POINTER_inform_pipeline(P));
}

#line 43 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__scan(inbuild_copy *C) {
	inform_project *proj = CREATE(inform_project);
	proj->as_copy = C;
	if (C == NULL) internal_error("no copy to scan");
	Copies__set_metadata(C, STORE_POINTER_inform_project(proj));
	proj->stand_alone = FALSE;
	proj->version = VersionNumbers__null();
	proj->source_vertices = NEW_LINKED_LIST(build_vertex);
	proj->kit_names_to_include = NEW_LINKED_LIST(JSON_value);
	proj->kits_to_include = NEW_LINKED_LIST(kit_dependency);
	proj->name_of_language_of_play = TL_IS_5838;
	proj->language_of_play = NULL;
	proj->name_of_language_of_syntax = TL_IS_5839;
	proj->language_of_syntax = NULL;
	proj->name_of_language_of_index = NULL;
	proj->language_of_index = NULL;
	proj->chosen_build_target = NULL;
	proj->unblorbed_vertex = NULL;
	proj->blorbed_vertex = NULL;
	proj->fix_rng = 0;
	proj->compile_for_release = FALSE;
	proj->compile_only = FALSE;
	proj->syntax_tree = SyntaxTree__new();
	pathname *P = Projects__path(proj), *M;
	if (proj->as_copy->location_if_path)
		M = Projects__materialise_pathname(
			Pathnames__up(P), Pathnames__directory_name(P));
	else
		M = Projects__materialise_pathname(
			P, Filenames__get_leafname(proj->as_copy->location_if_file));
	proj->materials_nest = Supervisor__add_nest(M, MATERIALS_NEST_TAG);
	proj->search_list = NEW_LINKED_LIST(inbuild_nest);
	proj->primary_source = NULL;
	proj->extensions_included = NEW_LINKED_LIST(inform_extension);
	proj->activations = NEW_LINKED_LIST(element_activation);
	Projects__scan_bibliographic_data(proj);
	filename *F = Filenames__in(M, TL_IS_5840);
	if (TextFiles__exists(F)) {
		JSONMetadata__read_metadata_file(C, F, NULL, NULL);
		if (C->metadata_record) {
			JSON_value *is = JSON__look_up_object(C->metadata_record, TL_IS_5841);
			if (is) {
				JSON_value *version = JSON__look_up_object(is, TL_IS_5842);
				if (version) {
					proj->version = VersionNumbers__from_text(version->if_string);
				}
			}
			
{
#line 122 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	JSON_value *activates = JSON__look_up_object(C->metadata_record, TL_IS_5851);
	if (activates) {
		JSON_value *E;
		LOOP_OVER_LINKED_LIST(E, JSON_value, activates->if_list)
			Projects__activation(proj, E->if_string, TRUE);
	}
	JSON_value *deactivates = JSON__look_up_object(C->metadata_record, TL_IS_5852);
	if (deactivates) {
		JSON_value *E;
		LOOP_OVER_LINKED_LIST(E, JSON_value, deactivates->if_list)
			Projects__activation(proj, E->if_string, FALSE);
	}

}
#line 90 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
			JSON_value *project_details =
				JSON__look_up_object(C->metadata_record, TL_IS_5843);
			if (project_details) {
				
{
#line 136 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	;

}
#line 94 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
			}
			JSON_value *needs = JSON__look_up_object(C->metadata_record, TL_IS_5844);
			if (needs) {
				JSON_value *E;
				LOOP_OVER_LINKED_LIST(E, JSON_value, needs->if_list)
					
{
#line 139 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	JSON_value *if_clause = JSON__look_up_object(E, TL_IS_5853);
	JSON_value *unless_clause = JSON__look_up_object(E, TL_IS_5854);
	if ((if_clause) || (unless_clause)) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "a project's needs must be unconditional");
		Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
		DISCARD_TEXT(err)
	}
	JSON_value *need_clause = JSON__look_up_object(E, TL_IS_5855);
	if (need_clause) {
		JSON_value *need_type = JSON__look_up_object(need_clause, TL_IS_5856);
		JSON_value *need_version_range = JSON__look_up_object(need_clause, TL_IS_5857);
		if (need_version_range) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "version ranges on project dependencies are not yet implemented");
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
		if (Str__eq(need_type->if_string, TL_IS_5858)) {
			ADD_TO_LINKED_LIST(need_clause, JSON_value, proj->kit_names_to_include);
		} else if (Str__eq(need_type->if_string, TL_IS_5859)) {
			;
		} else {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "a project can only have kits or extensions as dependencies");
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}

}
#line 100 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
			}
		}
	} else {
		JSON_value *is_object = JSON__new_object();
		JSON__change_object(is_object, TL_IS_5845, JSON__new_string(TL_IS_5846));
		JSON__change_object(is_object, TL_IS_5847, JSON__new_string(C->edition->work->title));
		JSON__change_object(is_object, TL_IS_5848, JSON__new_string(C->edition->work->author_name));
		if (VersionNumbers__is_null(C->edition->version) == FALSE) {
			TEMPORARY_TEXT(v)
			WRITE_TO(v, "%v", &(C->edition->version));
			JSON__change_object(is_object, TL_IS_5849, JSON__new_string(v));
			DISCARD_TEXT(v)
		}

		C->metadata_record = JSON__new_object();
		JSON__add_to_object(C->metadata_record, TL_IS_5850, is_object);
		SVEXPLAIN(2, "(no JSON metadata file found at %f)\n", F);
	}
}

#line 173 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__activation(inform_project *proj, text_stream *name, int act) {
	element_activation *EA = CREATE(element_activation);
	EA->element_name = Str__duplicate(name);
	EA->activate = act;
	ADD_TO_LINKED_LIST(EA, element_activation, proj->activations);
}

#line 184 "inbuild/supervisor-module/Chapter 5/Project Services.w"
pathname *Projects__materialise_pathname(pathname *in, text_stream *leaf) {
	TEMPORARY_TEXT(mf)
	WRITE_TO(mf, "%S", leaf);
	int i = Str__len(mf)-1;
	while ((i>0) && (Str__get_at(mf, i) != '.')) i--;
	if (i>0) {
		Str__truncate(mf, i);
		WRITE_TO(mf, ".materials");
	}
	pathname *materials = Pathnames__down(in, mf);
	DISCARD_TEXT(mf)
	return materials;
}

#line 202 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__update_metadata(inform_project *proj, int write_legal,
	text_stream *force_JSON_write) {
	inbuild_copy *C = proj->as_copy;
	if (write_legal)
		JSON__change_object(C->metadata_record, TL_IS_5860, Licences__to_JSON(C->licence));
	filename *F = Filenames__in(Projects__materials_path(proj), TL_IS_5861);
	if (TextFiles__exists(F)) {
		text_stream JSONF_struct;
		text_stream *OUT = &JSONF_struct;
		if (STREAM_OPEN_TO_FILE(OUT, F, UTF8_ENC) == FALSE) {
			TEMPORARY_TEXT(error_text)
			WRITE_TO(error_text, "extension metadata file 'project_metadata.json' was missing "
				"or incorrect, and I was unable to write a better one");
			Copies__attach_error(C, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, error_text));
			DISCARD_TEXT(error_text)
		} else {
			JSON__encode(OUT, C->metadata_record);
			STREAM_CLOSE(OUT);
			WRITE_TO(STDERR, "(Writing JSON metadata file to %f, because %S)\n",
				F, force_JSON_write);
		}
	}
}

#line 231 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int Projects__stand_alone(inform_project *proj) {
	if (proj == NULL) return FALSE;
	return proj->stand_alone;
}

#line 244 "inbuild/supervisor-module/Chapter 5/Project Services.w"
pathname *Projects__path(inform_project *proj) {
	if (proj == NULL) return NULL;
	if (proj->as_copy->location_if_path)
		return proj->as_copy->location_if_path;
	return Filenames__up(proj->as_copy->location_if_file);
}

#line 251 "inbuild/supervisor-module/Chapter 5/Project Services.w"
pathname *Projects__build_path(inform_project *proj) {
	return Pathnames__down(Projects__path(proj), TL_IS_5862);
}

#line 255 "inbuild/supervisor-module/Chapter 5/Project Services.w"
inbuild_nest *Projects__materials_nest(inform_project *proj) {
	if (proj == NULL) return NULL;
	return proj->materials_nest;
}

#line 260 "inbuild/supervisor-module/Chapter 5/Project Services.w"
pathname *Projects__materials_path(inform_project *proj) {
	if (proj == NULL) return NULL;
	return proj->materials_nest->location;
}

#line 270 "inbuild/supervisor-module/Chapter 5/Project Services.w"
linked_list *Projects__nest_list(inform_project *proj) {
	if (proj == NULL) return Supervisor__shared_nest_list();
	RUN_ONLY_FROM_PHASE(NESTED_INBUILD_PHASE)
	if (LinkedLists__len(proj->search_list) == 0) {
		ADD_TO_LINKED_LIST(proj->materials_nest, inbuild_nest, proj->search_list);
		inbuild_nest *N;
		linked_list *L = Supervisor__shared_nest_list();
		LOOP_OVER_LINKED_LIST(N, inbuild_nest, L)
			ADD_TO_LINKED_LIST(N, inbuild_nest, proj->search_list);
	}
	return proj->search_list;
}

#line 283 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__add_language_extension_nest(inform_project *proj) {
	if ((proj->language_of_play) && (proj->language_of_play->belongs_to)) {
		inform_extension *E = proj->language_of_play->belongs_to;
		inbuild_nest *N = Extensions__materials_nest(E);
		if (N) {
			ADD_TO_LINKED_LIST(N, inbuild_nest, proj->search_list);
		}
	}
}

#line 293 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__add_standard_rules_nest(inform_project *proj) {
	inform_extension *SR = Extensions__find_by_name(TL_IS_5863, TL_IS_5864,
		Projects__nest_list(proj), NULL);
	if (SR) {
		inbuild_nest *N = Extensions__materials_nest(SR);
		if (N) ADD_TO_LINKED_LIST(N, inbuild_nest, proj->search_list);
	} else {
		LOG("Unable to locate Standard Rules\n");
	}
}

#line 304 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__add_basic_inform_nest(inform_project *proj) {
	inform_extension *SR = Extensions__find_by_name(TL_IS_5865, TL_IS_5866,
		Projects__nest_list(proj), NULL);
	if (SR) {
		inbuild_nest *N = Extensions__materials_nest(SR);
		if (N) ADD_TO_LINKED_LIST(N, inbuild_nest, proj->search_list);
	} else {
		LOG("Unable to locate Basic Inform\n");
	}
}

#line 318 "inbuild/supervisor-module/Chapter 5/Project Services.w"
inform_project *Projects__from_copy(inbuild_copy *C) {
	inform_project *project = ProjectBundleManager__from_copy(C);
	if (project == NULL) project = ProjectFileManager__from_copy(C);
	return project;
}

#line 329 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__set_primary_source(inform_project *proj, filename *F) {
	proj->primary_source = F;
}

#line 333 "inbuild/supervisor-module/Chapter 5/Project Services.w"
filename *Projects__get_primary_source(inform_project *proj) {
	return proj->primary_source;
}

#line 344 "inbuild/supervisor-module/Chapter 5/Project Services.w"
linked_list *Projects__source(inform_project *proj) {
	if (proj == NULL) return NULL;
	if (LinkedLists__len(proj->source_vertices) == 0)
		
{
#line 354 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	if (proj->primary_source) {
		build_vertex *S = Graphs__file_vertex(proj->primary_source);
		S->source_source = TL_IS_5867;
		ADD_TO_LINKED_LIST(S, build_vertex, proj->source_vertices);
	}

}
#line 347 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	if (LinkedLists__len(proj->source_vertices) == 0)
		
{
#line 365 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	filename *F = proj->as_copy->location_if_file;
	if (proj->as_copy->location_if_path)
		F = Filenames__in(
				Pathnames__down(proj->as_copy->location_if_path, TL_IS_5868),
				TL_IS_5869);
	build_vertex *S = Graphs__file_vertex(F);
	S->source_source = TL_IS_5870;
	ADD_TO_LINKED_LIST(S, build_vertex, proj->source_vertices);

}
#line 349 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	return proj->source_vertices;
}

#line 381 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__add_heading_source(inform_project *proj, text_stream *path) {
	pathname *P = NULL;
	if (proj->as_copy->location_if_path)
		P = Pathnames__down(Projects__materials_path(proj), TL_IS_5871);
	if (P) {
		build_vertex *S = Graphs__file_vertex(Filenames__in(P, path));
		S->source_source = Str__duplicate(path);
		ADD_TO_LINKED_LIST(S, build_vertex, proj->source_vertices);
	}
}

#line 396 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int Projects__draws_from_source_file(inform_project *proj, source_file *sf) {
	if (proj == NULL) return FALSE;
	linked_list *L = Projects__source(proj);
	if (L == NULL) return FALSE;
	build_vertex *S;
	LOOP_OVER_LINKED_LIST(S, build_vertex, L)
		if (sf == S->as_source_file)
			return TRUE;
	return FALSE;
}

#line 410 "inbuild/supervisor-module/Chapter 5/Project Services.w"
semantic_version_number Projects__get_version(inform_project *proj) {
	if (proj == NULL) return VersionNumbers__null();
	return proj->version;
}

#line 425 "inbuild/supervisor-module/Chapter 5/Project Services.w"
inform_language *Projects__get_language_of_play(inform_project *proj) {
	if (proj == NULL) return NULL;
	return proj->language_of_play;
}

#line 434 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__set_language_of_index(inform_project *proj, inform_language *L) {
	if (proj == NULL) internal_error("no project");
	proj->language_of_index = L;
}
inform_language *Projects__get_language_of_index(inform_project *proj) {
	if (proj == NULL) return NULL;
	return proj->language_of_index;
}

#line 447 "inbuild/supervisor-module/Chapter 5/Project Services.w"
inform_language *Projects__get_language_of_syntax(inform_project *proj) {
	if (proj == NULL) return NULL;
	return proj->language_of_syntax;
}

#line 457 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__set_languages(inform_project *proj) {
	if (proj == NULL) internal_error("no project");
	text_stream *name = proj->name_of_language_of_syntax;
	inform_language *L = Languages__find_for(name, Projects__nest_list(proj));
	if (L) {
		if (Languages__supports(L, WRITTEN_LSUPPORT)) {
			proj->language_of_syntax = L;
			Projects__add_language_extension_nest(proj);
		} else {
			TEMPORARY_TEXT(err)
			WRITE_TO(err,
				"this project asks to be 'written in' a language which does not support that");
			Copies__attach_error(proj->as_copy,
				CopyErrors__new_T(LANGUAGE_DEFICIENT_CE, -1, err));
			DISCARD_TEXT(err)
		}
	} else {
		build_vertex *RV = Graphs__req_vertex(
			Requirements__any_version_of(Works__new(language_genre, name, TL_IS_5872)));
		Graphs__need_this_to_build(proj->as_copy->vertex, RV);
	}

	name = proj->name_of_language_of_play;
	L = Languages__find_for(name, Projects__nest_list(proj));
	if (L) {
		if (Languages__supports(L, PLAYED_LSUPPORT)) {
			proj->language_of_play = L;
			Projects__add_language_extension_nest(proj);
		} else {
			TEMPORARY_TEXT(err)
			WRITE_TO(err,
				"this project asks to be 'played in' a language which does not support that");
			Copies__attach_error(proj->as_copy,
				CopyErrors__new_T(LANGUAGE_DEFICIENT_CE, -1, err));
			DISCARD_TEXT(err)
		}
	} else {
		build_vertex *RV = Graphs__req_vertex(
			Requirements__any_version_of(Works__new(language_genre, name, TL_IS_5873)));
		Graphs__need_this_to_build(proj->as_copy->vertex, RV);
	}

	if (Str__len(proj->name_of_language_of_index) == 0)
		proj->language_of_index = proj->language_of_syntax;
	else {
		name = proj->name_of_language_of_index;
		L = Languages__find_for(name, Projects__nest_list(proj));
		if (L) {
			if (Languages__supports(L, INDEXED_LSUPPORT)) {
				proj->language_of_index = L;
				Projects__add_language_extension_nest(proj);
			} else {
				TEMPORARY_TEXT(err)
				WRITE_TO(err,
					"this project asks to be 'indexed in' a language which does not support that");
				Copies__attach_error(proj->as_copy,
					CopyErrors__new_T(LANGUAGE_DEFICIENT_CE, -1, err));
				DISCARD_TEXT(err)
			}
		} else {
			build_vertex *RV = Graphs__req_vertex(
				Requirements__any_version_of(Works__new(language_genre, name, TL_IS_5874)));
			Graphs__need_this_to_build(proj->as_copy->vertex, RV);
		}
	}
}

#line 534 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__set_compilation_options(inform_project *proj, int r, int co, int rng) {
	proj->compile_for_release = r;
	proj->compile_only = co;
	proj->fix_rng = rng;
	Projects__set_languages(proj);
}

#line 541 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int Projects__currently_releasing(inform_project *proj) {
	if (proj == NULL) return FALSE;
	return proj->compile_for_release;
}

#line 559 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int Projects__add_kit_dependency(inform_project *project, text_stream *kit_name,
	inform_language *because_of_language, inform_kit *because_of_kit,
	inbuild_requirement *req, linked_list *nests) {
	if (Projects__uses_kit(project, kit_name)) return TRUE;
	if (nests == NULL) nests = Projects__nest_list(project);
	inform_kit *K = Kits__find_by_name(kit_name, nests, req);
	if (K) {
		kit_dependency *kd = CREATE(kit_dependency);
		kd->kit = K;
		kd->because_of_language = because_of_language;
		kd->because_of_kit = because_of_kit;
		ADD_TO_LINKED_LIST(kd, kit_dependency, project->kits_to_include);
		return TRUE;
	} else {
		build_vertex *RV = Graphs__req_vertex(
			Requirements__any_version_of(Works__new_raw(kit_genre, kit_name, TL_IS_5875)));
		Graphs__need_this_to_build(project->as_copy->vertex, RV);
		LOG("Required but could not find kit %S\n", kit_name);
		return FALSE;
	}
}

#line 584 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int Projects__uses_kit(inform_project *project, text_stream *name) {
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
		if (Str__eq(kd->kit->as_copy->edition->work->title, name))
			return TRUE;
	return FALSE;
}

#line 595 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int forcible_basic_mode = FALSE;

#line 597 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__enter_forcible_basic_mode(void) {
	forcible_basic_mode = TRUE;
}

#line 601 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__finalise_kit_dependencies(inform_project *project) {
	
{
#line 614 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	Projects__add_basic_inform_nest(project);
	int no_word_from_JSON = TRUE;
	JSON_value *need;
	LOOP_OVER_LINKED_LIST(need, JSON_value, project->kit_names_to_include) {
		JSON_value *need_title = JSON__look_up_object(need, TL_IS_5876);
		inbuild_work *work = Works__new_raw(kit_genre, need_title->if_string, TL_IS_5877);
		JSON_value *need_version = JSON__look_up_object(need, TL_IS_5878);
		inbuild_requirement *req;
		if (need_version)
			req = Requirements__new(work,
				VersionNumberRanges__compatibility_range(
					VersionNumbers__from_text(need_version->if_string)));
		else
			req = Requirements__any_version_of(work);
		Projects__add_kit_dependency(project, need_title->if_string, NULL, NULL, req, NULL);
	}
	if (LinkedLists__len(project->kits_to_include) > 0) no_word_from_JSON = FALSE;
	Projects__add_kit_dependency(project, TL_IS_5879, NULL, NULL, NULL, NULL);

	if (TargetVMs__is_16_bit(Supervisor__current_vm()))
		Projects__add_kit_dependency(project, TL_IS_5880, NULL, NULL, NULL, NULL);
	else
		Projects__add_kit_dependency(project, TL_IS_5881, NULL, NULL, NULL, NULL);

	inform_language *L = project->language_of_play;
	if (L) {
		Languages__add_kit_dependencies_to_project(L, project);
	} else {
		Copies__attach_error(project->as_copy,
			CopyErrors__new_T(LANGUAGE_UNAVAILABLE_CE, -1,
				project->name_of_language_of_play));
	}
	if ((no_word_from_JSON) && (forcible_basic_mode == FALSE)) {
		Projects__add_standard_rules_nest(project);
		Projects__add_kit_dependency(project, TL_IS_5882, NULL, NULL, NULL, NULL);
	}

}
#line 602 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	int parity = TRUE; 
{
#line 654 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	int changes_made = TRUE;
	while (changes_made) {
		changes_made = FALSE;
		kit_dependency *kd;
		LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
			if (Kits__perform_ittt(kd->kit, project, parity))
				changes_made = TRUE;
	}

}
#line 603 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	parity = FALSE; 
{
#line 654 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	int changes_made = TRUE;
	while (changes_made) {
		changes_made = FALSE;
		kit_dependency *kd;
		LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
			if (Kits__perform_ittt(kd->kit, project, parity))
				changes_made = TRUE;
	}

}
#line 604 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	
{
#line 667 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	linked_list *sorted = NEW_LINKED_LIST(kit_dependency);
	for (int p=0; p<100; p++) {
		kit_dependency *kd;
		LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
			if (kd->kit->priority == p)
				ADD_TO_LINKED_LIST(kd, kit_dependency, sorted);
	}
	project->kits_to_include = sorted;

}
#line 605 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	
{
#line 677 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
		LOG("Using Inform kit '%S' (priority %d).\n",
			kd->kit->as_copy->edition->work->title, kd->kit->priority);

}
#line 606 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	
{
#line 683 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	if (forcible_basic_mode) {
		int basic = TRUE;
		kit_dependency *kd;
		LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
			if ((Str__eq(kd->kit->as_copy->edition->work->title, TL_IS_5883)) ||
				(Str__eq(kd->kit->as_copy->edition->work->title, TL_IS_5884)) ||
				(Str__eq(kd->kit->as_copy->edition->work->title, TL_IS_5885)))
				basic = FALSE;
		if (basic == FALSE) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err,
				"the project_metadata.json file shows this cannot be built in basic mode");
			Copies__attach_error(project->as_copy,
				CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		}
	}

}
#line 607 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
}

#if defined(CORE_MODULE)
#line 708 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__load_built_in_kind_constructors(inform_project *project) {
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
		Kits__load_built_in_kind_constructors(kd->kit);
}
#endif

#line 718 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__activate_elements(inform_project *project) {
	Features__activate_bare_minimum();
	element_activation *EA;
	LOOP_OVER_LINKED_LIST(EA, element_activation, project->activations) {
		compiler_feature *P = Features__from_name(EA->element_name);
		if (P == NULL) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "project metadata refers to unknown compiler feature '%S'", EA->element_name);
			Copies__attach_error(project->as_copy, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
			DISCARD_TEXT(err)
		} else {
			if (EA->activate) Features__activate(P);
			else if (Features__deactivate(P) == FALSE) {
				TEMPORARY_TEXT(err)
				WRITE_TO(err, "project metadata asks to deactivate mandatory compiler feature '%S'",
					EA->element_name);
				Copies__attach_error(project->as_copy, CopyErrors__new_T(METADATA_MALFORMED_CE, -1, err));
				DISCARD_TEXT(err)
			}
		}
	}
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
		Kits__activate_elements(kd->kit);
	LOG("Included by the end of the kit stage: "); Features__list(DL, TRUE, NULL);
	LOG("\n");
}

#line 746 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__activate_extension_elements(inform_project *project) {
	inform_extension *ext;
	LOOP_OVER_LINKED_LIST(ext, inform_extension, project->extensions_included)
		Extensions__activate_elements(ext, project);
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
		Kits__activate_elements(kd->kit);

	LOG("Included by the end of the extension stage: "); Features__list(DL, TRUE, NULL);
	LOG("\n");
	LOG("Excluded: "); Features__list(DL, FALSE, NULL);
	LOG("\n");
}

#line 764 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int Projects__Main_defined(inform_project *project) {
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
		if (kd->kit->defines_Main)
			return TRUE;
	return FALSE;
}

#line 776 "inbuild/supervisor-module/Chapter 5/Project Services.w"
text_stream *Projects__index_structure(inform_project *project) {
	text_stream *I = NULL;
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
		if (kd->kit->index_structure)
			I = kd->kit->index_structure;
	return I;
}

#line 788 "inbuild/supervisor-module/Chapter 5/Project Services.w"
inform_kit *Projects__get_linked_kit(inform_project *project, text_stream *name) {
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include) {
		inform_kit *kit = kd->kit;
		if (Str__eq_insensitive(kit->as_copy->edition->work->title, name))
			return kit;
	}
	return NULL;
}

#line 801 "inbuild/supervisor-module/Chapter 5/Project Services.w"
linked_list *Projects__list_of_kit_configurations(inform_project *project) {
	linked_list *L = NEW_LINKED_LIST(kit_configuration);
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include) {
		inform_kit *kit = kd->kit;
		kit_configuration *kc;
		LOOP_OVER_LINKED_LIST(kc, kit_configuration, kit->configurations)
			ADD_TO_LINKED_LIST(kc, kit_configuration, L);
	}
	return L;
}

#line 820 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__early_source_text(OUTPUT_STREAM, inform_project *project) {
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include)
		Kits__early_source_text(OUT, kd->kit);
}

#if defined(PIPELINE_MODULE)
#line 833 "inbuild/supervisor-module/Chapter 5/Project Services.w"
linked_list *Projects__list_of_attachment_instructions(inform_project *project) {
	linked_list *requirements_list = NEW_LINKED_LIST(attachment_instruction);
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, project->kits_to_include) {
		inform_kit *K = kd->kit;
		attachment_instruction *link = LoadBinaryKitsStage__new_requirement(
			K->as_copy->location_if_path, K->attachment_point);
		ADD_TO_LINKED_LIST(link, attachment_instruction, requirements_list);
	}
	return requirements_list;
}
#endif

#line 849 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__set_primary_output(inform_project *proj, filename *F) {
	proj->primary_output = F;
}

#line 853 "inbuild/supervisor-module/Chapter 5/Project Services.w"
filename *Projects__get_primary_output(inform_project *proj) {
	if (proj->primary_output) return proj->primary_output;
	if (proj->stand_alone) {
		return Filenames__set_extension(proj->primary_source,
			TargetVMs__get_transpiled_extension(
				Supervisor__current_vm()));
	} else {
		pathname *build_folder = Projects__build_path(proj);
		return Filenames__in(build_folder, TL_IS_5886);
	}
}

#line 876 "inbuild/supervisor-module/Chapter 5/Project Services.w"
inform_project *project_being_scanned = NULL;
void Projects__dialogue_present(void) {
	if (project_being_scanned) {
		Projects__add_kit_dependency(project_being_scanned, TL_IS_5887, NULL, NULL, NULL, NULL);
		Projects__activate_elements(project_being_scanned);
	}
}

#line 889 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__construct_graph(inform_project *proj) {
	if (proj == NULL) return;
	if (proj->chosen_build_target == NULL) {
		Projects__finalise_kit_dependencies(proj);
		project_being_scanned = proj;
		Copies__get_source_text(proj->as_copy, TL_IS_5888);
		project_being_scanned = NULL;
		build_vertex *V = proj->as_copy->vertex;
		
{
#line 951 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	target_vm *VM = Supervisor__current_vm();
	filename *inf_F = Projects__get_primary_output(proj);

	
	build_vertex *inter_V = Graphs__file_vertex(inf_F);
	Graphs__need_this_to_build(inter_V, V);
	BuildSteps__attach(inter_V, compile_using_inform7_skill,
		proj->compile_for_release, VM, NULL, proj->as_copy);

	
	build_vertex *inf_V = Graphs__file_vertex(inf_F);
	inf_V->always_build_dependencies = TRUE;
	Graphs__need_this_to_build(inf_V, inter_V);
	BuildSteps__attach(inf_V, code_generate_using_inter_skill,
		proj->compile_for_release, VM, NULL, proj->as_copy);

	if (Str__eq(TargetVMs__family(VM), TL_IS_5889)) {
		pathname *build_folder = Projects__build_path(proj);

		TEMPORARY_TEXT(story_file_leafname)
		WRITE_TO(story_file_leafname, "output.%S", TargetVMs__get_unblorbed_extension(VM));
		filename *unblorbed_F = Filenames__in(build_folder, story_file_leafname);
		DISCARD_TEXT(story_file_leafname)
		proj->unblorbed_vertex = Graphs__file_vertex(unblorbed_F);
		Graphs__need_this_to_build(proj->unblorbed_vertex, inf_V);
		BuildSteps__attach(proj->unblorbed_vertex, compile_using_inform6_skill,
			proj->compile_for_release, VM, NULL, proj->as_copy);

		TEMPORARY_TEXT(story_file_leafname2)
		WRITE_TO(story_file_leafname2, "output.%S", TargetVMs__get_blorbed_extension(VM));
		filename *blorbed_F = Filenames__in(build_folder, story_file_leafname2);
		DISCARD_TEXT(story_file_leafname2)
		proj->blorbed_vertex = Graphs__file_vertex(blorbed_F);
		proj->blorbed_vertex->always_build_this = TRUE;
		Graphs__need_this_to_build(proj->blorbed_vertex, proj->unblorbed_vertex);
		BuildSteps__attach(proj->blorbed_vertex, package_using_inblorb_skill,
			proj->compile_for_release, VM, NULL, proj->as_copy);

		if (proj->compile_only) {
			proj->chosen_build_target = inf_V;
			inf_V->always_build_this = TRUE;
		} else if (proj->compile_for_release) proj->chosen_build_target = proj->blorbed_vertex;
		else proj->chosen_build_target = proj->unblorbed_vertex;
	} else {
		proj->chosen_build_target = inf_V;
		inf_V->always_build_this = TRUE;
	}

}
#line 897 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
		
{
#line 1008 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	
{
#line 1013 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	build_vertex *S;
	LOOP_OVER_LINKED_LIST(S, build_vertex, Projects__source(proj))
		 Graphs__need_this_to_build(V, S);

}
#line 1008 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	
{
#line 1018 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, proj->kits_to_include)
		if ((kd->because_of_kit == NULL) && (kd->because_of_language == NULL))
			Projects__graph_dependent_kit(proj, V, kd, FALSE);

}
#line 1009 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	
{
#line 1024 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	inform_language *L = proj->language_of_play;
	if (L) Projects__graph_dependent_language(proj, V, L, FALSE);
	L = proj->language_of_syntax;
	if (L) Projects__graph_dependent_language(proj, V, L, FALSE);
	L = proj->language_of_index;
	if (L) Projects__graph_dependent_language(proj, V, L, FALSE);

}
#line 1010 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;

}
#line 898 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
		Projects__check_extension_versions(proj);
	}
}

#line 1035 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__graph_dependent_kit(inform_project *proj,
	build_vertex *V, kit_dependency *kd, int use) {
	build_vertex *KV = kd->kit->as_copy->vertex;
	if (use) Graphs__need_this_to_use(V, KV);
	else Graphs__need_this_to_build(V, KV);
	inbuild_requirement *req;
	LOOP_OVER_LINKED_LIST(req, inbuild_requirement, kd->kit->extensions)
		Kits__add_extension_dependency(KV, req);
	kit_dependency *kd2;
	LOOP_OVER_LINKED_LIST(kd2, kit_dependency, proj->kits_to_include)
		if ((kd2->because_of_kit == kd->kit) && (kd2->because_of_language == NULL))
			Projects__graph_dependent_kit(proj, KV, kd2, TRUE);
}

#line 1049 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__graph_dependent_language(inform_project *proj,
	build_vertex *V, inform_language *L, int use) {
	build_vertex *LV = L->as_copy->vertex;
	if (use) Graphs__need_this_to_use(V, LV);
	else Graphs__need_this_to_build(V, LV);
	kit_dependency *kd2;
	LOOP_OVER_LINKED_LIST(kd2, kit_dependency, proj->kits_to_include)
		if ((kd2->because_of_kit == NULL) && (kd2->because_of_language == L))
			Projects__graph_dependent_kit(proj, LV, kd2, TRUE);
}

#line 1067 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__check_extension_versions(inform_project *proj) {
	Projects__check_extension_versions_d(proj, proj->as_copy->vertex);
}

#line 1071 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__check_extension_versions_d(inform_project *proj, build_vertex *V) {
	if ((V->as_copy) && (V->as_copy->edition->work->genre == extension_genre)) {
		inform_extension *E = Extensions__from_copy(V->as_copy);
		if (Extensions__satisfies(E) == FALSE) {
			copy_error *CE = CopyErrors__new_T(SYNTAX_CE, ExtVersionTooLow_SYNERROR,
				TL_IS_5890);
			CopyErrors__supply_node(CE, Extensions__get_inclusion_sentence(E));
			Copies__attach_error(proj->as_copy, CE);
		}
	}
	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
		Projects__check_extension_versions_d(proj, W);
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
		Projects__check_extension_versions_d(proj, W);
}

#line 1115 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__read_source_text_for(inform_project *proj) {
	inform_language *E = Languages__find_for(TL_IS_5891, Projects__nest_list(proj));
	if (E == NULL) return;
	Languages__read_Preform_definition(E, proj->search_list);
	if ((proj->language_of_syntax) && (proj->language_of_syntax != E)) {
		if (Languages__read_Preform_definition(
			proj->language_of_syntax, proj->search_list) == FALSE) {
			copy_error *CE = CopyErrors__new_T(SYNTAX_CE, UnavailableLOS_SYNERROR,
				proj->language_of_syntax->as_copy->edition->work->title);
			Copies__attach_error(proj->as_copy, CE);
		}
	}
	Sentences__set_start_of_source(sfsm, -1);

	parse_node *inclusions_heading, *implicit_heading;
	
{
#line 1146 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	inclusions_heading = Node__new(HEADING_NT);
	Node__set_text(inclusions_heading,
		Feeds__feed_C_string_expanding_strings(U"Implied inclusions"));
	SyntaxTree__graft_sentence(proj->syntax_tree, inclusions_heading);
	Headings__place_implied_level_0(proj->syntax_tree, inclusions_heading, proj->as_copy);

	int wc = lexer_wordcount;
	TEMPORARY_TEXT(early)
	Projects__early_source_text(early, proj);
	if (Str__len(early) > 0) Feeds__feed_text(early);
	DISCARD_TEXT(early)
	inbuild_nest *ext = Supervisor__external();
	if (ext) OptionsFile__read(
		Filenames__in(ext->location, TL_IS_5892));
	wording early_W = Wordings__new(wc, lexer_wordcount-1);

	int l = SyntaxTree__push_bud(proj->syntax_tree, inclusions_heading);
	Sentences__break_into_project_copy(proj->syntax_tree, early_W, proj->as_copy, proj);
	SyntaxTree__pop_bud(proj->syntax_tree, l);

}
#line 1130 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	
{
#line 1176 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	int wc = lexer_wordcount;
	int start_set = FALSE;
	linked_list *L = Projects__source(proj);
	build_vertex *N;
	LOOP_OVER_LINKED_LIST(N, build_vertex, L) {
		filename *F = N->as_file;
		if (start_set == FALSE) {
			start_set = TRUE;
			Sentences__set_start_of_source(sfsm, lexer_wordcount);
		}
		N->as_source_file =
			SourceText__read_file(proj->as_copy, NULL, F, N->source_source, TRUE);
		SVEXPLAIN(1, "(from %f)\n", F);
	}
	int l = SyntaxTree__push_bud(proj->syntax_tree, proj->syntax_tree->root_node);
	Sentences__break_into_project_copy(
		proj->syntax_tree, Wordings__new(wc, lexer_wordcount-1), proj->as_copy, proj);
	SyntaxTree__pop_bud(proj->syntax_tree, l);

}
#line 1131 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	
{
#line 1201 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	int l = SyntaxTree__push_bud(proj->syntax_tree, proj->syntax_tree->root_node);
	implicit_heading = Node__new(HEADING_NT);
	Node__set_text(implicit_heading,
		Feeds__feed_C_string_expanding_strings(U"Invented sentences"));
	SyntaxTree__graft_sentence(proj->syntax_tree, implicit_heading);
	Headings__place_implied_level_0(proj->syntax_tree, implicit_heading, proj->as_copy);
	SyntaxTree__pop_bud(proj->syntax_tree, l);
	SyntaxTree__push_bud(proj->syntax_tree, implicit_heading); 

}
#line 1132 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	
{
#line 1217 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	Projects__activate_elements(proj);
	Inclusions__traverse(proj->as_copy, proj->syntax_tree);
	Headings__satisfy_dependencies(proj, proj->syntax_tree, proj->as_copy);
	Projects__activate_extension_elements(proj);

}
#line 1133 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;

	#ifndef CORE_MODULE
	Copies__list_attached_errors(STDERR, proj->as_copy);
	#endif
}

#line 1239 "inbuild/supervisor-module/Chapter 5/Project Services.w"
void Projects__scan_bibliographic_data(inform_project *proj) {
	linked_list *L = Projects__source(proj);
	build_vertex *N;
	LOOP_OVER_LINKED_LIST(N, build_vertex, L) {
		filename *F = N->as_file;
		FILE *SF = Filenames__fopen_caseless(F, "r");
		if (SF == NULL) break; 
		
{
#line 1253 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	TEMPORARY_TEXT(bibliographic_sentence)
	TEMPORARY_TEXT(bracketed)
	
{
#line 1271 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	inchar32_t c;
	int commented = FALSE, quoted = FALSE, rounded = FALSE, content_found = FALSE;
	while ((c = TextFiles__utf8_fgetc(SF, NULL, NULL)) != CH32EOF) {
		if (c == 0xFEFF) continue; 
		if (commented) {
			if (c == ']') commented = FALSE;
		} else {
			if (quoted) {
				if (rounded) PUT_TO(bracketed, c);
				else PUT_TO(bibliographic_sentence, c);
				if (c == '"') quoted = FALSE;
			} else {
				if (c == '[') commented = TRUE;
				else {
					if (Characters__is_whitespace(c) == FALSE) content_found = TRUE;
					if (rounded) {
						if (c == '"') quoted = TRUE;
						if ((c == '\x0a') || (c == '\x0d') || (c == '\n')) c = ' ';
						if (c == ')') rounded = FALSE;
						else PUT_TO(bracketed, c);
					} else {
						if (c == '(') rounded = TRUE;
						else {
							if ((c == '\x0a') || (c == '\x0d') || (c == '\n')) {
								if (content_found) break;
								c = ' ';
								PUT_TO(bibliographic_sentence, c);
							} else {
								PUT_TO(bibliographic_sentence, c);
							}
							if (c == '"') quoted = TRUE;
						}
					}
				}
			}
		}
	}
	Str__trim_white_space(bibliographic_sentence);
	Str__trim_white_space(bracketed);
	if (Str__get_last_char(bibliographic_sentence) == '.')
		Str__delete_last_character(bibliographic_sentence);

}
#line 1255 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	if ((Str__len(bibliographic_sentence) > 0) &&
		(Str__get_first_char(bibliographic_sentence) == '"'))
		
{
#line 1322 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, bibliographic_sentence, U"\"([^\"]+)\" by \"([^\"]+)\"")) {
		text_stream *title = mr.exp[0];
		text_stream *author = mr.exp[1];
		
{
#line 1352 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	if (Str__len(title) > 0) {
		text_stream *T = proj->as_copy->edition->work->title;
		Str__clear(T);
		WRITE_TO(T, "%S", title);
	}
	if (Str__len(author) > 0) {
		if (proj->as_copy->edition->work->author_name == NULL)
			proj->as_copy->edition->work->author_name = Str__new();
		text_stream *A = proj->as_copy->edition->work->author_name;
		Str__clear(A);
		WRITE_TO(A, "%S", author);
	}

}
#line 1326 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	} else if (Regexp__match(&mr, bibliographic_sentence, U"\"([^\"]+)\" by ([^\"]+)")) {
		text_stream *title = mr.exp[0];
		text_stream *author = mr.exp[1];
		
{
#line 1352 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	if (Str__len(title) > 0) {
		text_stream *T = proj->as_copy->edition->work->title;
		Str__clear(T);
		WRITE_TO(T, "%S", title);
	}
	if (Str__len(author) > 0) {
		if (proj->as_copy->edition->work->author_name == NULL)
			proj->as_copy->edition->work->author_name = Str__new();
		text_stream *A = proj->as_copy->edition->work->author_name;
		Str__clear(A);
		WRITE_TO(A, "%S", author);
	}

}
#line 1330 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	} else if (Regexp__match(&mr, bibliographic_sentence, U"\"([^\"]+)\"")) {
		text_stream *title = mr.exp[0];
		text_stream *author = NULL;
		
{
#line 1352 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	if (Str__len(title) > 0) {
		text_stream *T = proj->as_copy->edition->work->title;
		Str__clear(T);
		WRITE_TO(T, "%S", title);
	}
	if (Str__len(author) > 0) {
		if (proj->as_copy->edition->work->author_name == NULL)
			proj->as_copy->edition->work->author_name = Str__new();
		text_stream *A = proj->as_copy->edition->work->author_name;
		Str__clear(A);
		WRITE_TO(A, "%S", author);
	}

}
#line 1334 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	} else {
		
{
#line 1366 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	copy_error *CE = CopyErrors__new(SYNTAX_CE, BadTitleSentence_SYNERROR);
	Copies__attach_error(proj->as_copy, CE);

}
#line 1336 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	}
	Regexp__dispose_of(&mr);
	if (Str__len(bracketed) > 0) {
		int okay = TRUE;
		match_results mr2 = Regexp__create_mr();
		while (Regexp__match(&mr2, bracketed, U"(%c+?),(%c+)")) {
			okay = (okay && (Projects__parse_language_clauses(proj, mr2.exp[0])));
			bracketed = Str__duplicate(mr2.exp[1]);
		}
		okay = (okay && (Projects__parse_language_clauses(proj, bracketed)));
		if (okay == FALSE) 
{
#line 1366 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	copy_error *CE = CopyErrors__new(SYNTAX_CE, BadTitleSentence_SYNERROR);
	Copies__attach_error(proj->as_copy, CE);

}
#line 1347 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
		Regexp__dispose_of(&mr2);
	}

}
#line 1258 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
	DISCARD_TEXT(bibliographic_sentence)
	DISCARD_TEXT(bracketed)

}
#line 1246 "inbuild/supervisor-module/Chapter 5/Project Services.w"
;
		fclose(SF);
		break; 
	}
}

#line 1372 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int Projects__parse_language_clauses(inform_project *proj, text_stream *clause) {
	int verdict = FALSE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, clause, U"(%c+?) in (%c+)")) {
		text_stream *what = mr.exp[0];
		text_stream *language_name = mr.exp[1];
		verdict = Projects__parse_language_clause(proj, what, language_name);
	} else if (Regexp__match(&mr, clause, U" *in (%c+)")) {
		text_stream *what = TL_IS_5893;
		text_stream *language_name = mr.exp[0];
		verdict = Projects__parse_language_clause(proj, what, language_name);
	} else if (Regexp__match(&mr, clause, U" *")) {
		verdict = TRUE;
	}
	Regexp__dispose_of(&mr);
	return verdict;
}

#line 1390 "inbuild/supervisor-module/Chapter 5/Project Services.w"
int Projects__parse_language_clause(inform_project *proj, text_stream *what, text_stream *language_name) {
	match_results mr = Regexp__create_mr();
	int verdict = FALSE;
	if (Regexp__match(&mr, what, U"(%c+?), and (%c+)")) {
		verdict = ((Projects__parse_language_clause(proj, mr.exp[0], language_name)) &&
					(Projects__parse_language_clause(proj, mr.exp[1], language_name)));
	} else if (Regexp__match(&mr, what, U"(%c+?), (%c+)")) {
		verdict = ((Projects__parse_language_clause(proj, mr.exp[0], language_name)) &&
					(Projects__parse_language_clause(proj, mr.exp[1], language_name)));
	} else if (Regexp__match(&mr, what, U"(%c+?) and (%c+)")) {
		verdict = ((Projects__parse_language_clause(proj, mr.exp[0], language_name)) &&
					(Projects__parse_language_clause(proj, mr.exp[1], language_name)));
	} else {
		if (Regexp__match(&mr, what, U" *written *")) 
{
#line 1417 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	proj->name_of_language_of_syntax = Str__duplicate(language_name);
	Str__trim_white_space(proj->name_of_language_of_syntax);
	verdict = TRUE;

}
#line 1403 "inbuild/supervisor-module/Chapter 5/Project Services.w"

		else if (Regexp__match(&mr, what, U" *played *")) 
{
#line 1412 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	proj->name_of_language_of_play = Str__duplicate(language_name);
	Str__trim_white_space(proj->name_of_language_of_play);
	verdict = TRUE;

}
#line 1404 "inbuild/supervisor-module/Chapter 5/Project Services.w"

		else if (Regexp__match(&mr, what, U" *indexed *")) 
{
#line 1422 "inbuild/supervisor-module/Chapter 5/Project Services.w"
	proj->name_of_language_of_index = Str__duplicate(language_name);
	Str__trim_white_space(proj->name_of_language_of_index);
	verdict = TRUE;

}
#line 1405 "inbuild/supervisor-module/Chapter 5/Project Services.w"

	}
	Regexp__dispose_of(&mr);
	return verdict;
}

#line 1436 "inbuild/supervisor-module/Chapter 5/Project Services.w"
linked_list *Projects__perform_census(inform_project *proj) {
	if (proj == NULL) internal_error("no project");

	linked_list *search_list = NEW_LINKED_LIST(inbuild_search_result);
	if (Projects__materials_nest(proj))
		ADD_TO_LINKED_LIST(Projects__materials_nest(proj), inbuild_nest, search_list);
	if (Supervisor__internal())
		ADD_TO_LINKED_LIST(Supervisor__internal(), inbuild_nest, search_list);

	linked_list *census = NEW_LINKED_LIST(inbuild_nest);
	inbuild_requirement *req = Requirements__anything_of_genre(extension_genre);
	Nests__search_for(req, search_list, census);
	return census;
}

#line 18 "inbuild/supervisor-module/Chapter 5/Template Services.w"
void Templates__scan(inbuild_copy *C) {
	inform_template *T = CREATE(inform_template);
	T->as_copy = C;
	T->version = VersionNumbers__null();
	if (C == NULL) internal_error("no copy to scan");
	Copies__set_metadata(C, STORE_POINTER_inform_template(T));
}

#line 21 "inbuild/supervisor-module/Chapter 6/Source Text.w"
inbuild_copy *currently_lexing_into = NULL;
void SourceText__lexer_problem_handler(int err, text_stream *desc, inchar32_t *word) {
	if (err == MEMORY_OUT_LEXERERROR)
		Errors__fatal("Out of memory: unable to create lexer workspace");
    if (currently_lexing_into) {
		copy_error *CE = CopyErrors__new_WT(LEXER_CE, err, word, desc);
		Copies__attach_error(currently_lexing_into, CE);
    }
}

#line 37 "inbuild/supervisor-module/Chapter 6/Source Text.w"
int source_reader_in_documentation_only_mode = FALSE;

#line 39 "inbuild/supervisor-module/Chapter 6/Source Text.w"
int SourceText__for_documentation_only(int state) {
	int old_state = source_reader_in_documentation_only_mode;
	source_reader_in_documentation_only_mode = state;
	return old_state;
}

#line 45 "inbuild/supervisor-module/Chapter 6/Source Text.w"
source_file *SourceText__read_file(inbuild_copy *C, ls_web *W, filename *F,
	text_stream *synopsis, int primary) {
	int documentation_only = source_reader_in_documentation_only_mode;

	currently_lexing_into = C;
	general_pointer ref = STORE_POINTER_inbuild_copy(NULL);
	text_stream *leaf = Filenames__get_leafname(F);
	if (primary) leaf = TL_IS_5894;
	int mode = UNICODE_UFBHM;
	target_vm *vm = Supervisor__current_vm();
	if (TargetVMs__is_16_bit(vm)) mode = ZSCII_UFBHM;

	int succeeded = FALSE;
	source_file *sf = NULL;
	if (W) {
		succeeded = TRUE;
		WebStructure__read_web_source(W, FALSE, FALSE);
		
{
#line 89 "inbuild/supervisor-module/Chapter 6/Source Text.w"
	ls_chapter *Ch;
	ls_section *S;
	ls_error *error;
	LOOP_OVER_LINKED_LIST(Ch, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, Ch->sections)
			LOOP_OVER_LINKED_LIST(error, ls_error, S->literate_source->errors) {
				text_stream *msg = Str__new();
				WebErrors__write(msg, error);
				Copies__attach_error(C, CopyErrors__new_TF(TANGLE_ERROR_CE, -1, msg, F));
				succeeded = FALSE;
			}

}
#line 62 "inbuild/supervisor-module/Chapter 6/Source Text.w"
;
		if (succeeded) {
			sf = TextFromFiles__feed_open_file_into_lexer(F, NULL, W,
				leaf, documentation_only, ref, mode, FALSE);
		}
	} else {
		FILE *handle = Filenames__fopen(F, "r");
		if (handle) {
			sf = TextFromFiles__feed_open_file_into_lexer(F, handle, NULL,
				leaf, documentation_only, ref, mode, FALSE);
			if (sf == NULL) {
				Copies__attach_error(C, CopyErrors__new_F(OPEN_FAILED_CE, -1, F));
			} else {
				fclose(handle);
				succeeded = TRUE;
			}
		}
	}
	#ifdef CORE_MODULE
	if ((succeeded) && (documentation_only == FALSE) && (Main__silence_is_golden() == FALSE))
		
{
#line 113 "inbuild/supervisor-module/Chapter 6/Source Text.w"
	char *message = "I've also read %S, which is %d words long.\n";
	if (primary) message = "I've now read %S, which is %d words long.\n";
	int wc = TextFromFiles__total_word_count(sf);
	WRITE_TO(STDOUT, message, synopsis, wc);
	STREAM_FLUSH(STDOUT);
	LOG(message, synopsis, wc);

}
#line 82 "inbuild/supervisor-module/Chapter 6/Source Text.w"
;
	#endif
	currently_lexing_into = NULL;
	return sf;
}

#line 127 "inbuild/supervisor-module/Chapter 6/Source Text.w"
text_stream *SourceText__describe_source_file(text_stream *paraphrase,
	source_file *referred, text_stream *file) {
	paraphrase = TL_IS_5895;
	inform_extension *E = NULL;
	if (referred) {
		E = Extensions__corresponding_to(referred);
	} else {
		TEMPORARY_TEXT(matched_filename)
		inform_extension *F;
		LOOP_OVER(F, inform_extension) {
			if (F->read_into_file) {
				Str__clear(matched_filename);
				WRITE_TO(matched_filename, "%f",
					TextFromFiles__get_filename(F->read_into_file));
				if (Str__eq(matched_filename, file)) E = F;
			}
		}
	}
	if (E) {
		inbuild_work *work = E->as_copy->edition->work;
		if ((work) && (Works__is_standard_rules(work)))
			paraphrase = TL_IS_5896;
		else if ((work) && (Works__is_basic_inform(work)))
			paraphrase = TL_IS_5897;
		else
			paraphrase = file;
	}
	return paraphrase;
}

#line 162 "inbuild/supervisor-module/Chapter 6/Source Text.w"
void SourceText__gloss_extension(text_stream *OUT, source_file *referred) {
	inform_extension *E = Extensions__corresponding_to(referred);
	if (E) WRITE(" in the extension %X", E->as_copy->edition->work);
}

#line 179 "inbuild/supervisor-module/Chapter 6/Source Text.w"
void SourceText__syntax_problem_handler(int err_no, wording W,
	PROBLEM_REF_SYNTAX_TYPE *C, int k) {
	copy_error *CE = CopyErrors__new_N(SYNTAX_CE, err_no, k);
	CopyErrors__supply_wording(CE, W);
	Copies__attach_error(C, CE);
}

#line 231 "inbuild/supervisor-module/Chapter 6/Source Text.w"
void SourceText__node_metadata(void) {
	NodeType__new(BIBLIOGRAPHIC_NT, TL_IS_5898,     0, 0,     L2_NCAT, 0);
	NodeType__new(IMPERATIVE_NT, TL_IS_5899,           0, INFTY, L2_NCAT, 0);
	NodeType__new(INFORM6CODE_NT, TL_IS_5900,         0, 0,     L2_NCAT, 0);
	NodeType__new(TABLE_NT, TL_IS_5901,                     0, 0,     L2_NCAT, TABBED_NFLAG);
	NodeType__new(EQUATION_NT, TL_IS_5902,               0, 0,     L2_NCAT, 0);
	NodeType__new(TRACE_NT, TL_IS_5903,                     0, 0,     L2_NCAT, 0);
}

#line 240 "inbuild/supervisor-module/Chapter 6/Source Text.w"
int dividing_sentence_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 265 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 266 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 268 "inbuild/supervisor-module/Chapter 6/Source Text.w"
int heading_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 269 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 0: *X = 1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 270 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 1: *X = 2;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 271 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 2: *X = 3;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 272 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 3: *X = 4;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 273 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 4: *X = 6;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 274 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 5: *X = 6;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 275 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 6: *X = 7;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 276 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 7: *X = 7;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 277 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 8: *X = 5;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 279 "inbuild/supervisor-module/Chapter 6/Source Text.w"
int extension_end_marker_sentence_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 280 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 0: *X = -1;; 
{
#line 287 "inbuild/supervisor-module/Chapter 6/Source Text.w"
	switch (sfsm->ext_pos) {
		case 1: sfsm->ext_pos++; break;
		case 2: PROBLEM_SYNTAX_CALLBACK(ExtMultipleBeginsHere_SYNERROR, W, sfsm->ref, 0); break;
		case 3: PROBLEM_SYNTAX_CALLBACK(ExtBeginsAfterEndsHere_SYNERROR, W, sfsm->ref, 0); break;
	}

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 281 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 1: *X = -2;; 
{
#line 294 "inbuild/supervisor-module/Chapter 6/Source Text.w"
	switch (sfsm->ext_pos) {
		case 1: PROBLEM_SYNTAX_CALLBACK(ExtEndsWithoutBegins_SYNERROR, W, sfsm->ref, 0); break;
		case 2: sfsm->ext_pos++; break;
		case 3: PROBLEM_SYNTAX_CALLBACK(ExtMultipleEndsHere_SYNERROR, W, sfsm->ref, 0); break;
	}

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 314 "inbuild/supervisor-module/Chapter 6/Source Text.w"
int structural_sentence_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 304 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 0: *X = 0;; sfsm->nt = BIBLIOGRAPHIC_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 305 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 1: *X = 0;; sfsm->nt = BIBLIOGRAPHIC_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 306 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 307 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 3: *X = 0;; sfsm->nt = TRACE_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 308 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 4: *X = 0;; sfsm->nt = TRACE_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 309 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 5: *X = 0;; sfsm->nt = TABLE_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 310 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 6: *X = 0;; sfsm->nt = EQUATION_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 311 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 7: *X = 0;; sfsm->nt = INCLUDE_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 312 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 8: *X = 0;; sfsm->nt = INCLUDE_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 313 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 9: *X = 0;; sfsm->nt = INFORM6CODE_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 334 "inbuild/supervisor-module/Chapter 6/Source Text.w"
int comma_divisible_sentence_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 345 "inbuild/supervisor-module/Chapter 6/Source Text.w"
int language_modifying_sentence_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 338 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 0: *X = -2;; sfsm->nt = INFORM6CODE_NT;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 339 "inbuild/supervisor-module/Chapter 6/Source Text.w"
		case 1: *X = -1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 348 "inbuild/supervisor-module/Chapter 6/Source Text.w"
void SourceText__new_beginend(parse_node *pn, inbuild_copy *C) {
	inform_extension *E = Extensions__from_copy(C);
	if (Node__get_type(pn) == BEGINHERE_NT) Inclusions__check_begins_here(pn, E);
	if (Node__get_type(pn) == ENDHERE_NT) Inclusions__check_ends_here(pn, E);
}

#line 369 "inbuild/supervisor-module/Chapter 6/Source Text.w"
void SourceText__new_language(wording W) {
	copy_error *CE = CopyErrors__new(SYNTAX_CE, UseElementWithdrawn_SYNERROR);
	CopyErrors__supply_node(CE, current_sentence);
	Copies__attach_error(sfsm->ref, CE);
}

#line 89 "inbuild/supervisor-module/Chapter 6/Headings.w"
heading *Headings__root_of_tree(heading_tree *HT) {
	return &(HT->heading_root);
}

#line 93 "inbuild/supervisor-module/Chapter 6/Headings.w"
heading_tree *Headings__initialise_heading_tree(parse_node_tree *T) {
	heading_tree *HT = CREATE(heading_tree);
	HT->owning_syntax_tree = T;
	HT->assembled_at_least_once = FALSE;
	HT->heading_root.parent_heading = NULL;
	HT->heading_root.child_heading = NULL;
	HT->heading_root.next_heading = NULL;
	HT->heading_root.level = -1;
	HT->heading_root.indentation = -1;
	for (int i=0; i<NO_HEADING_LEVELS; i++) HT->last_indentation_above_level[i] = -1;
	HT->subordinates = NEW_LINKED_LIST(heading);
	HT->damaged = FALSE;
	return HT;
}

#line 135 "inbuild/supervisor-module/Chapter 6/Headings.w"
int Headings__indent_from(heading_tree *HT, int level) {
	int I = HT->last_indentation_above_level[level] + 1;
	for (int i=level+1; i<NO_HEADING_LEVELS; i++) HT->last_indentation_above_level[i] = I;
	return I;
}

#line 177 "inbuild/supervisor-module/Chapter 6/Headings.w"
heading *Headings__new(parse_node_tree *T, parse_node *pn, int level, source_location sl) {
	heading *h = CREATE(heading);
	h->owning_tree = T->headings;
	h->parent_heading = NULL; h->child_heading = NULL; h->next_heading = NULL;
	h->omit_from_tree = FALSE;
	h->list_of_contents = NULL; h->last_in_list_of_contents = NULL;
	h->for_release = NOT_APPLICABLE; h->omit_material = FALSE;
	h->index_definitions_made_under_this = TRUE;
	h->use_with_or_without = NOT_APPLICABLE;
	h->in_place_of_text = EMPTY_WORDING;
	h->external_file = EMPTY_WORDING;
	h->external_file_read = NULL;
	h->external_file_loaded = FALSE;
	h->for_use_with = NULL;
	h->sentence_declaring = pn;
	h->holds_dialogue = FALSE;
	h->start_location = sl;
	h->level = level;
	h->heading_text = EMPTY_WORDING;
	h->indentation = Headings__indent_from(T->headings, level);
	ADD_TO_LINKED_LIST(h, heading, T->headings->subordinates);
	#ifdef CORE_MODULE
	h->compilation_data = CompletionModule__new_compilation_data(h);
	#endif
	return h;
}

#line 215 "inbuild/supervisor-module/Chapter 6/Headings.w"
int Headings__place(parse_node_tree *T, parse_node *pn, inform_project *proj) {
	heading *h = Headings__attach(T, pn, (proj)?(proj->as_copy):NULL);
	int are_we_releasing = Projects__currently_releasing(proj);
	if ((h->for_release == TRUE) && (are_we_releasing == FALSE)) return FALSE;
	if ((h->for_release == FALSE) && (are_we_releasing == TRUE)) return FALSE;
	if (h->omit_material) return FALSE;
	return TRUE;
}

#line 229 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__place_implied_level_0(parse_node_tree *T, parse_node *pn, inbuild_copy *for_copy) {
	Headings__attach(T, pn, for_copy);
	Annotations__write_int(pn, heading_level_ANNOT, 0);
	Annotations__write_int(pn, implied_heading_ANNOT, TRUE);
}

#line 238 "inbuild/supervisor-module/Chapter 6/Headings.w"
heading *Headings__from_node(parse_node *pn) {
	return Node__get_embodying_heading(pn);
}

#line 247 "inbuild/supervisor-module/Chapter 6/Headings.w"
inbuild_work *work_identified = NULL; 

#line 249 "inbuild/supervisor-module/Chapter 6/Headings.w"
heading *Headings__attach(parse_node_tree *T, parse_node *pn, inbuild_copy *for_copy) {
	if ((pn == NULL) || (Wordings__empty(Node__get_text(pn))))
		internal_error("heading at textless node");
	if (Node__get_type(pn) != HEADING_NT)
		internal_error("declared a non-HEADING node as heading");
	int level = Annotations__read_int(pn, heading_level_ANNOT);
	if ((level < 0) || (level >= NO_HEADING_LEVELS)) internal_error("impossible level");

	heading *h = Headings__new(T, pn, level, Wordings__location(Node__get_text(pn)));
	Node__set_embodying_heading(pn, h);
	if (h->level > 0) 
{
#line 284 "inbuild/supervisor-module/Chapter 6/Headings.w"
	current_sentence = pn;

	wording W = Node__get_text(pn);
	while (Preform__parse_nt_against_word_range(heading_qualifier_NTM, W, NULL, NULL)) {
		switch (most_recent_result) {
			case PLATFORM_UNMET_HQ: h->omit_material = TRUE; break;
			case NOT_FOR_RELEASE_HQ: h->for_release = FALSE; break;
			case FOR_RELEASE_ONLY_HQ: h->for_release = TRUE; break;
			case UNINDEXED_HQ: h->index_definitions_made_under_this = FALSE; break;
			case USE_WITH_HQ: h->use_with_or_without = TRUE; break;
			case USE_WITHOUT_HQ: h->use_with_or_without = FALSE; break;
			case DIALOGUE_HQ:
				if (h->level != 5) {
					copy_error *CE = CopyErrors__new(SYNTAX_CE, DialogueOnSectionsOnly_SYNERROR);
					CopyErrors__supply_node(CE, current_sentence);
					Copies__attach_error(sfsm->ref, CE);
				}
				h->holds_dialogue = TRUE;
				break;
			case IN_PLACE_OF_HQ:
				h->use_with_or_without = TRUE;
				h->in_place_of_text = GET_RW(extension_qualifier_NTM, 1);
				break;
			case EXTERNAL_HQ:
				h->external_file = GET_RW(bracketed_heading_qualifier_NTM, 1);
				Word__dequote(Wordings__first_wn(h->external_file));
				inform_project *proj = ProjectBundleManager__from_copy(for_copy);
				if (proj) {
					TEMPORARY_TEXT(leaf)
					WRITE_TO(leaf, "%W", h->external_file);
					Projects__add_heading_source(proj, leaf);
					DISCARD_TEXT(leaf)
				}
				break;
		}
		W = GET_RW(heading_qualifier_NTM, 1);
	}
	h->heading_text = W;
	h->for_use_with = work_identified;

}
#line 259 "inbuild/supervisor-module/Chapter 6/Headings.w"
;

	for (int i=0; i<h->indentation; i++) LOGIF(HEADINGS, "  ");
	LOGIF(HEADINGS, "Attach heading %W level %d ind %d\n",
		Node__get_text(pn), h->level, h->indentation);

	if (T->headings->assembled_at_least_once)
		Headings__assemble_tree(T, for_copy); 
	return h;
}

#line 270 "inbuild/supervisor-module/Chapter 6/Headings.w"
int heading_qualifier_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 342 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 343 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 1: *X = NOT_FOR_RELEASE_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 344 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 2: *X = FOR_RELEASE_ONLY_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 345 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 3: *X = UNINDEXED_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 347 "inbuild/supervisor-module/Chapter 6/Headings.w"
int bracketed_heading_qualifier_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 348 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 0: *X = NOT_FOR_RELEASE_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 349 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 1: *X = FOR_RELEASE_ONLY_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 350 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 2: *X = UNINDEXED_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 351 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 3: *X = DIALOGUE_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 352 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 4: *X = DIALOGUE_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 353 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 5: *X = DIALOGUE_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 354 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 6: *X = DIALOGUE_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 355 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 7: *X = EXTERNAL_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 356 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 8: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 357 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 9: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 359 "inbuild/supervisor-module/Chapter 6/Headings.w"
int platform_qualifier_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 360 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 0: *X = (R[1])?PLATFORM_MET_HQ:PLATFORM_UNMET_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 361 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 1: *X = (R[1])?PLATFORM_UNMET_HQ:PLATFORM_MET_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 363 "inbuild/supervisor-module/Chapter 6/Headings.w"
int platform_identifier_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 364 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 365 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 1: 
{
#line 380 "inbuild/supervisor-module/Chapter 6/Headings.w"
	#ifdef CORE_MODULE
	copy_error *CE = CopyErrors__new(SYNTAX_CE, UnknownLanguageElement_SYNERROR);
	CopyErrors__supply_node(CE, current_sentence);
	Copies__attach_error(sfsm->ref, CE);
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 366 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 367 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 3: 
{
#line 387 "inbuild/supervisor-module/Chapter 6/Headings.w"
	copy_error *CE = CopyErrors__new(SYNTAX_CE, UnknownVirtualMachine_SYNERROR);
	CopyErrors__supply_node(CE, current_sentence);
	Copies__attach_error(sfsm->ref, CE);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 369 "inbuild/supervisor-module/Chapter 6/Headings.w"
int extension_qualifier_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 370 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 0: *X = USE_WITH_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 371 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 1: *X = USE_WITHOUT_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 372 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 2: *X = USE_WITHOUT_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 373 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 3: *X = IN_PLACE_OF_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 374 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 4: *X = IN_PLACE_OF_HQ;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 376 "inbuild/supervisor-module/Chapter 6/Headings.w"
int extension_identifier_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 377 "inbuild/supervisor-module/Chapter 6/Headings.w"
		case 0: 
{
#line 392 "inbuild/supervisor-module/Chapter 6/Headings.w"
	TEMPORARY_TEXT(exft)
	TEMPORARY_TEXT(exfa)
	wording TW = GET_RW(extension_identifier_NTM, 1);
	wording AW = GET_RW(extension_identifier_NTM, 2);
	WRITE_TO(exft, "%+W", TW);
	WRITE_TO(exfa, "%+W", AW);
	work_identified = Works__new(extension_genre, exft, exfa);
	DISCARD_TEXT(exft)
	DISCARD_TEXT(exfa)
	*X = R[0] + 4;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 416 "inbuild/supervisor-module/Chapter 6/Headings.w"
int current_virtual_machine_NTMR(wording W, int *X, void **XP) {

#line 409 "inbuild/supervisor-module/Chapter 6/Headings.w"
	if (Preform__parse_nt_against_word_range(virtual_machine_NTM, W, NULL, NULL)) {
		compatibility_specification *vms = (compatibility_specification *) most_recent_result_p;
		*X = Compatibility__test(vms, Supervisor__current_vm());;
		return TRUE;
	} else {
		return FALSE;;
	}
}

#line 423 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__assemble_tree(parse_node_tree *T, inbuild_copy *for_copy) {
	heading *h;
	
{
#line 451 "inbuild/supervisor-module/Chapter 6/Headings.w"
	T->headings->heading_root.child_heading = NULL;
	T->headings->heading_root.parent_heading = NULL;
	T->headings->heading_root.next_heading = NULL;
	heading *h;
	LOOP_OVER_LINKED_LIST(h, heading, T->headings->subordinates) {
		h->parent_heading = NULL; h->child_heading = NULL; h->next_heading = NULL;
		h->omit_from_tree = FALSE;
	}

}
#line 425 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
	LOOP_OVER_LINKED_LIST(h, heading, T->headings->subordinates) {
		if (h->omit_from_tree == FALSE) {
			
{
#line 467 "inbuild/supervisor-module/Chapter 6/Headings.w"
	if ((h->parent_heading == NULL) && (h->omit_from_tree == FALSE))
		Headings__move_below(h, &(T->headings->heading_root));

}
#line 428 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
			
{
#line 489 "inbuild/supervisor-module/Chapter 6/Headings.w"
	if (h->external_file_read) {
		heading *h2;
		LOOP_OVER_LINKED_LIST(h2, heading, T->headings->subordinates)
			if (h2->start_location.file_of_origin == h->external_file_read) {
				if (h2->level == 0) {
					h2->omit_from_tree = TRUE;
				} else if (h2->level <= h->level) {
					copy_error *CE = CopyErrors__new(SYNTAX_CE, HeadingTooGreat_SYNERROR);
					CopyErrors__supply_node(CE, h2->sentence_declaring);
					Copies__attach_error(for_copy, CE);
					h2->omit_from_tree = TRUE;
				} else {
					Headings__move_below(h2, h);
					h2->indentation++;
				}
			}
	}

}
#line 429 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
			
{
#line 527 "inbuild/supervisor-module/Chapter 6/Headings.w"
	heading *subseq;
	for (subseq = NEXT_OBJECT(h, heading); 
		(subseq) && (subseq->level >= h->level); 
		subseq = NEXT_OBJECT(subseq, heading)) { 
		if (subseq->level == h->level) { 
			Headings__move_below(subseq, h->parent_heading); break; 
		}
		Headings__move_below(subseq, h); 
	}

}
#line 430 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
		}
	}
	T->headings->assembled_at_least_once = TRUE;
	Headings__verify_heading_tree(T);
	#ifndef CORE_MODULE
	Copies__list_attached_errors(STDERR, for_copy);
	#endif
	#ifdef CORE_MODULE
	SourceProblems__issue_problems_arising(for_copy);
	#endif
}

#line 541 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__move_below(heading *ch, heading *pa) {
	heading *former_pa = ch->parent_heading;
	if (former_pa == pa) return;
	
{
#line 555 "inbuild/supervisor-module/Chapter 6/Headings.w"
	if (former_pa) {
		if (former_pa->child_heading == ch)
			former_pa->child_heading = ch->next_heading;
		else
			for (heading *sib = former_pa->child_heading; sib; sib = sib->next_heading)
				if (sib->next_heading == ch) {
					sib->next_heading = ch->next_heading;
					break;
				}
	}
	ch->next_heading = NULL;

}
#line 544 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
	ch->parent_heading = pa;
	
{
#line 570 "inbuild/supervisor-module/Chapter 6/Headings.w"
	if (pa->child_heading == NULL) pa->child_heading = ch;
	else
		for (heading *sib = pa->child_heading; sib; sib = sib->next_heading)
			if (sib->next_heading == NULL) {
				sib->next_heading = ch;
				break;
			}

}
#line 546 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
}

#line 586 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__verify_heading_tree(parse_node_tree *T) {
	Headings__verify_heading_tree_r(T,
		&(T->headings->heading_root), &(T->headings->heading_root), -1);
	if (T->headings->damaged) internal_error("heading tree failed to verify");
}

#line 592 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__verify_heading_tree_r(parse_node_tree *T, heading *root, heading *h,
	int depth) {
	if (h == NULL) return;
	if ((h != root) && (depth != h->indentation)) {
		T->headings->damaged = TRUE;
		LOG("$H\n*** indentation should be %d ***\n", h, depth);
	}
	Headings__verify_heading_tree_r(T, root, h->child_heading, depth+1);
	Headings__verify_heading_tree_r(T, root, h->next_heading, depth);
}

#line 618 "inbuild/supervisor-module/Chapter 6/Headings.w"
heading *Headings__of_location(source_location sl) {
	if (sl.file_of_origin == NULL) return NULL;
	heading *h;
	LOOP_BACKWARDS_OVER(h, heading)
		if ((sl.file_of_origin == h->start_location.file_of_origin) &&
			(sl.line_number >= h->start_location.line_number)) return h;
	internal_error("unable to determine the heading level of source material");
	return NULL;
}

#line 628 "inbuild/supervisor-module/Chapter 6/Headings.w"
heading *Headings__of_wording(wording W) {
	return Headings__of_location(Wordings__location(W));
}

#line 635 "inbuild/supervisor-module/Chapter 6/Headings.w"
int Headings__indexed(heading *h) {
	if (h == NULL) return TRUE; 
	return h->index_definitions_made_under_this;
}

#line 640 "inbuild/supervisor-module/Chapter 6/Headings.w"
inform_extension *Headings__get_extension_containing(heading *h) {
	if ((h == NULL) || (h->start_location.file_of_origin == NULL)) return NULL;
	return Extensions__corresponding_to(h->start_location.file_of_origin);
}

#line 652 "inbuild/supervisor-module/Chapter 6/Headings.w"
wording Headings__get_text(heading *h) {
	if ((h == NULL) || (h->level == 0)) return EMPTY_WORDING;
	return h->heading_text;
}

#line 662 "inbuild/supervisor-module/Chapter 6/Headings.w"
wording Headings__wording_for_heading_node(parse_node *p) {
	return Headings__get_text(Headings__from_node(p));
}

#line 675 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__satisfy_dependencies(inform_project *proj, parse_node_tree *T,
	inbuild_copy *C) {
	heading *h;
	LOOP_OVER_LINKED_LIST(h, heading, T->headings->subordinates)
		if (h->use_with_or_without != NOT_APPLICABLE)
			Headings__satisfy_individual_heading_dependency(proj, T, C, h);
}

#line 688 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__satisfy_individual_heading_dependency(inform_project *proj,
	parse_node_tree *T, inbuild_copy *C, heading *h) {
	if (h->level < 1) return;
	inbuild_work *work = h->for_use_with;
	int loaded = FALSE;
	if (work) {
		inform_extension *E;
		LOOP_OVER_LINKED_LIST(E, inform_extension, proj->extensions_included) {
			if (Works__match(E->as_copy->edition->work, work))
				loaded = TRUE;
		}
	}
	LOGIF(HEADINGS, "SIHD on $H: loaded %d: annotation %d: %W: %d\n", h, loaded,
		Annotations__read_int(h->sentence_declaring,
			suppress_heading_dependencies_ANNOT),
		h->in_place_of_text, h->use_with_or_without);
	if (Wordings__nonempty(h->in_place_of_text)) {
		wording S = h->in_place_of_text;
		if (Annotations__read_int(h->sentence_declaring,
			suppress_heading_dependencies_ANNOT) == FALSE) {
			if (Preform__parse_nt_against_word_range(quoted_text_NTM, h->in_place_of_text, NULL, NULL)) {
				Word__dequote(Wordings__first_wn(S));
				inchar32_t *text = Lexer__word_text(Wordings__first_wn(S));
				S = Feeds__feed_C_string(text);
			}
			if (loaded == FALSE) 
{
#line 739 "inbuild/supervisor-module/Chapter 6/Headings.w"
	copy_error *CE = CopyErrors__new(SYNTAX_CE, HeadingInPlaceOfUnincluded_SYNERROR);
	CopyErrors__supply_node(CE, h->sentence_declaring);
	CopyErrors__supply_work(CE, h->for_use_with);
	Copies__attach_error(C, CE);

}
#line 713 "inbuild/supervisor-module/Chapter 6/Headings.w"

			else {
				heading *h2;
				int found = FALSE;
				LOOP_OVER_LINKED_LIST(h2, heading, T->headings->subordinates) {
					inform_extension *ext = Headings__get_extension_containing(h2);
					if ((Wordings__nonempty(h2->heading_text)) &&
						(Wordings__match_perhaps_quoted(S, h2->heading_text)) &&
						(Works__match(ext->as_copy->edition->work, work))) {
						found = TRUE;
						if (h->level != h2->level)
							
{
#line 816 "inbuild/supervisor-module/Chapter 6/Headings.w"
	copy_error *CE = CopyErrors__new(SYNTAX_CE, UnequalHeadingInPlaceOf_SYNERROR);
	CopyErrors__supply_node(CE, h->sentence_declaring);
	Copies__attach_error(C, CE);

}
#line 724 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
						Headings__excise_material_under(T, C, h2, NULL);
						Headings__excise_material_under(T, C, h, h2->sentence_declaring);
						break;
					}
				}
				if (found == FALSE) 
{
#line 800 "inbuild/supervisor-module/Chapter 6/Headings.w"
	TEMPORARY_TEXT(vt)
	WRITE_TO(vt, "unspecified, that is, the extension didn't have a version number");
	inform_extension *E;
	LOOP_OVER(E, inform_extension)
		if (Works__match(h->for_use_with, E->as_copy->edition->work)) {
			Str__clear(vt);
			VersionNumbers__to_text(vt, E->as_copy->edition->version);
		}
	copy_error *CE = CopyErrors__new_T(SYNTAX_CE, HeadingInPlaceOfUnknown_SYNERROR, vt);
	CopyErrors__supply_node(CE, h->sentence_declaring);
	CopyErrors__supply_work(CE, h->for_use_with);
	CopyErrors__supply_wording(CE, h->in_place_of_text);
	Copies__attach_error(C, CE);
	DISCARD_TEXT(vt)

}
#line 730 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
			}
		}
	} else if (h->use_with_or_without != loaded) {
		Headings__excise_material_under(T, C, h, NULL);
	}
}

#line 755 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__excise_material_under(parse_node_tree *T, inbuild_copy *C,
	heading *h, parse_node *transfer_to) {
	LOGIF(HEADINGS, "Excision under $H\n", h);
	parse_node *hpn = h->sentence_declaring;
	if (h->sentence_declaring == NULL)
		internal_error("stipulations on a non-sentence heading");

	if (Wordings__nonempty(h->in_place_of_text)) {
		heading *h2 = Headings__find_dependent_heading(hpn->down);
		if (h2) 
{
#line 794 "inbuild/supervisor-module/Chapter 6/Headings.w"
	copy_error *CE = CopyErrors__new(SYNTAX_CE, HeadingInPlaceOfSubordinate_SYNERROR);
	CopyErrors__supply_works(CE, h2->for_use_with, h->for_use_with);
	CopyErrors__supply_nodes(CE, h2->sentence_declaring, h->sentence_declaring);
	Copies__attach_error(C, CE);

}
#line 764 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
	}

	Headings__suppress_dependencies(hpn);
	if ((transfer_to) && (hpn->down)) SyntaxTree__graft(T, hpn->down, transfer_to);
	hpn->down = NULL;
}

#line 773 "inbuild/supervisor-module/Chapter 6/Headings.w"
heading *Headings__find_dependent_heading(parse_node *pn) {
	if (pn == NULL) return NULL;
	if (Node__get_type(pn) == HEADING_NT) {
		heading *h = Headings__from_node(pn);
		if ((h) && (Wordings__nonempty(h->in_place_of_text))) return h;
	}
	for (parse_node *p = pn->down; p; p = p->next) {
		heading *h = Headings__from_node(p);
		if (h) return h;
	}
	return NULL;
}

#line 786 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__suppress_dependencies(parse_node *pn) {
	if (Node__get_type(pn) == HEADING_NT)
		Annotations__write_int(pn, suppress_heading_dependencies_ANNOT, TRUE);
	for (parse_node *p = pn->down; p; p = p->next)
		Headings__suppress_dependencies(p);
}

#line 833 "inbuild/supervisor-module/Chapter 6/Headings.w"
void Headings__write_as_XML(parse_node_tree *T, filename *F) {
	text_stream xf_struct; text_stream *OUT = &xf_struct;
	if (STREAM_OPEN_TO_FILE(OUT, F, UTF8_ENC) == FALSE) {
		#ifdef CORE_MODULE
		Problems__fatal_on_file("Can't open headings file", F);
		#endif
		#ifndef CORE_MODULE
		Errors__fatal_with_file("can't open headings file", F);
		#endif
	}
	heading *h;
	
{
#line 863 "inbuild/supervisor-module/Chapter 6/Headings.w"
	WRITE("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n"
		"<!DOCTYPE plist PUBLIC \"-//Apple Computer//DTD PLIST 1.0//EN\" "
		"\"http://www.apple.com/DTDs/PropertyList-1.0.dtd\">\n");

}
#line 844 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
	WRITE("<plist version=\"1.0\"><dict>\n");
	INDENT;
	WRITE("<key>Application Version</key><string>%B (build %B)</string>\n", FALSE, TRUE);
	LOOP_OVER_LINKED_LIST(h, heading, T->headings->subordinates) {
		WRITE("<key>%d</key><dict>\n", h->allocation_id);
		INDENT;
		
{
#line 873 "inbuild/supervisor-module/Chapter 6/Headings.w"
	if (h->start_location.file_of_origin)
		WRITE("<key>Filename</key><string>%f</string>\n",
			TextFromFiles__get_filename(h->start_location.file_of_origin));
	WRITE("<key>Line</key><integer>%d</integer>\n", h->start_location.line_number);
	if (Wordings__nonempty(h->heading_text))
		WRITE("<key>Title</key><string>%+W</string>\n", h->heading_text);
	else
		WRITE("<key>Title</key><string>--</string>\n");
	WRITE("<key>Level</key><integer>%d</integer>\n", h->level);
	WRITE("<key>Indentation</key><integer>%d</integer>\n", h->indentation);

}
#line 851 "inbuild/supervisor-module/Chapter 6/Headings.w"
;
		OUTDENT;
		WRITE("</dict>\n");
	}
	OUTDENT;
	WRITE("</dict></plist>\n");
	STREAM_CLOSE(OUT);
}

#line 860 "inbuild/supervisor-module/Chapter 6/Headings.w"
int use_option_sentence_shape_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 28 "inbuild/supervisor-module/Chapter 6/The Options File.w"
int immediate_use_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 29 "inbuild/supervisor-module/Chapter 6/The Options File.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 33 "inbuild/supervisor-module/Chapter 6/The Options File.w"
int immediate_use_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 37 "inbuild/supervisor-module/Chapter 6/The Options File.w"
int immediate_use_entry_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 38 "inbuild/supervisor-module/Chapter 6/The Options File.w"
		case 0: 
{
#line 42 "inbuild/supervisor-module/Chapter 6/The Options File.w"
	#ifdef CORE_MODULE
	CompilationSettings__set(R[1], -1, NULL, NULL);
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 49 "inbuild/supervisor-module/Chapter 6/The Options File.w"
wording options_file_wording = EMPTY_WORDING_INIT;

#line 51 "inbuild/supervisor-module/Chapter 6/The Options File.w"
void OptionsFile__read(filename *F) {
	if (Wordings__empty(options_file_wording)) {
		feed_t id = Feeds__begin();
		TextFiles__read(F, TRUE,
			NULL, FALSE, OptionsFile__read_helper, NULL, NULL);
		options_file_wording = Feeds__end(id);
	}
}

#line 60 "inbuild/supervisor-module/Chapter 6/The Options File.w"
void OptionsFile__read_helper(text_stream *line,
	text_file_position *tfp, void *unused_state) {
	WRITE_TO(line, "\n");
	wording W = Feeds__feed_text(line);
	Preform__parse_nt_against_word_range(use_option_sentence_shape_NTM, W, NULL, NULL);
}

#line 16 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
inbuild_copy *inclusions_errors_to = NULL;
inform_project *inclusions_for_project = NULL;

#line 19 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
void Inclusions__traverse(inbuild_copy *C, parse_node_tree *T) {
	inclusions_errors_to = C;
	int no_copy_errors = LinkedLists__len(C->errors_reading_source_text);
	inform_project *project = Projects__from_copy(C);
	inclusions_for_project = project;
	int includes_cleared;
	do {
		includes_cleared = TRUE;
		if (LinkedLists__len(C->errors_reading_source_text) > no_copy_errors) break;
		SyntaxTree__traverse_headingwise(T, Inclusions__visit, &includes_cleared);
	} while (includes_cleared == FALSE);
	inclusions_errors_to = NULL;
}

#line 33 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
build_vertex *Inclusions__spawned_from_vertex(parse_node *H0) {
	if (H0) {
		inform_extension *ext = Node__get_inclusion_of_extension(H0);
		if (ext) return ext->as_copy->vertex;
	}
	if (inclusions_errors_to == NULL) internal_error("no H0 ext or inclusion");
	return inclusions_errors_to->vertex;
}

#line 49 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
void Inclusions__visit(parse_node_tree *T, parse_node *pn, parse_node *last_H0,
	int *includes_cleared) {
	if (Node__get_type(pn) == INCLUDE_NT) {
		
{
#line 68 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	if (!(Preform__parse_nt_against_word_range(structural_sentence_NTM, Node__get_text(pn), NULL, NULL)))
		internal_error("malformed INCLUDE");
	wording title = GET_RW(structural_sentence_NTM, 1);
	wording author = GET_RW(structural_sentence_NTM, 2);
	Node__set_type(pn, INCLUSION_NT); pn->down = NULL;
	int l = SyntaxTree__push_bud(T, pn);
	inform_extension *E = Inclusions__fulfill_request_to_include_extension(last_H0,
		title, author, inclusions_for_project);
	SyntaxTree__pop_bud(T, l);
	if (E) {
		for (parse_node *c = pn->down; c; c = c->next)
			if (Node__get_type(c) == HEADING_NT)
				Node__set_inclusion_of_extension(c, E);
		if ((last_H0) &&
			(Annotations__read_int(last_H0, implied_heading_ANNOT) != TRUE)) {
			build_vertex *V = Inclusions__spawned_from_vertex(last_H0);
			build_vertex *EV = E->as_copy->vertex;
			if (V->as_copy->edition->work->genre == extension_genre)
				Graphs__need_this_to_use(V, EV);
			else
				Graphs__need_this_to_build(V, EV);
		}
	}

}
#line 52 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
;
		*includes_cleared = FALSE;
	}
	if (Node__get_type(pn) == HEADING_NT) {
		heading *h = Node__get_embodying_heading(pn);
		if ((h) && (Wordings__nonempty(h->external_file)) && (h->external_file_loaded == FALSE)) {
			inform_project *proj = ProjectBundleManager__from_copy(inclusions_errors_to);
			if ((proj) && (proj->as_copy->location_if_path))
				
{
#line 97 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	pathname *P = Pathnames__down(Projects__materials_path(proj), TL_IS_5904);
	text_stream *leaf = Str__new();
	WRITE_TO(leaf, "%W", h->external_file);
	h->external_file_loaded = TRUE;
	if (pn->down) {
		copy_error *CE = CopyErrors__new_T(SYNTAX_CE, HeadingWithFileNonempty_SYNERROR, leaf);
		CopyErrors__supply_node(CE, pn);
		Copies__attach_error(inclusions_errors_to, CE);
	} else {
		filename *F = Filenames__in(P, leaf);
		if (TextFiles__exists(F) == FALSE) {
			copy_error *CE = CopyErrors__new_T(SYNTAX_CE, MissingSourceFile_SYNERROR, leaf);
			CopyErrors__supply_node(CE, pn);
			Copies__attach_error(inclusions_errors_to, CE);
		} else {
			int l = SyntaxTree__push_bud(T, pn);
			source_file *S = SourceText__read_file(inclusions_errors_to, NULL, F, leaf, FALSE);
			if (S) 
{
#line 129 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	h->external_file_read = S;
	wording SW = S->text_read;
	int N = Wordings__length(h->heading_text);
	wording TOPW = Wordings__up_to(SW, Wordings__first_wn(SW) + N - 1);
	wording RESTW = Wordings__from(SW, Wordings__first_wn(SW) + N);
	if ((Wordings__match(h->heading_text, TOPW) == FALSE) ||
		(compare_word(Wordings__first_wn(RESTW), OPENBRACKET_V))) {
		copy_error *CE = CopyErrors__new_T(SYNTAX_CE, MisheadedSourceFile_SYNERROR, leaf);
		CopyErrors__supply_node(CE, pn);
		Copies__attach_error(inclusions_errors_to, CE);
	} else if (Wordings__nonempty(RESTW)) {
		Sentences__break_into_project_copy(T, RESTW, inclusions_errors_to, proj);
	}

}
#line 114 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
;
			SyntaxTree__pop_bud(T, l);
			*includes_cleared = FALSE;
		}
	}

}
#line 60 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
;
		}
	}
}

#line 65 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
int extension_title_and_version_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 148 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 149 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 150 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 2: *X = -1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 151 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 3: *X = -1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 153 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
int extension_unversioned_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 154 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 0: *X = 0;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 155 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 1: *X = 0;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 157 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
int extension_unversioned_inner_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 158 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 0: 
{
#line 164 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	t1_NTMV = -1; t2_NTMV = -1;
	copy_error *CE = CopyErrors__new(SYNTAX_CE, IncludeExtQuoted_SYNERROR);
	CopyErrors__supply_node(CE, current_sentence);
	Copies__attach_error(inclusions_errors_to, CE);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 159 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 1: *X = 0;t1_NTMV = Wordings__first_wn(W);t2_NTMV = Wordings__last_wn(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 172 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
int extension_version_NTMR(wording W, int *X, void **XP) {

#line 174 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	*X = Wordings__first_wn(W);;
	return TRUE;
}

#line 179 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
inform_extension *Inclusions__fulfill_request_to_include_extension(parse_node *last_H0,
	wording TW, wording AW, inform_project *for_project) {
	inform_extension *E = NULL;
	t1_NTMV = -1; t2_NTMV = -1;
	Preform__parse_nt_against_word_range(extension_title_and_version_NTM, TW, NULL, NULL);
	wording W = Wordings__new(t1_NTMV, t2_NTMV);
	int version_word = most_recent_result;

	if (Wordings__nonempty(W)) 
{
#line 200 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	TEMPORARY_TEXT(exft)
	TEMPORARY_TEXT(exfa)
	WRITE_TO(exft, "%+W", W);
	WRITE_TO(exfa, "%+W", AW);
	inbuild_work *work = Works__new(extension_genre, exft, exfa);
	semantic_version_number V = VersionNumbers__null();
	if (version_word >= 0) V = Inclusions__parse_version(version_word);
	semver_range *R = VersionNumberRanges__compatibility_range(V);
	inbuild_requirement *req = Requirements__new(work, R);
	DISCARD_TEXT(exft)
	DISCARD_TEXT(exfa)

	E = Inclusions__load(last_H0, current_sentence, req, for_project);

}
#line 187 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
;
	return E;
}

#line 226 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
inform_extension *Inclusions__load(parse_node *last_H0, parse_node *at,
	inbuild_requirement *req, inform_project *for_project) {
	inform_extension *E = NULL;
	if (for_project)
	LOOP_OVER_LINKED_LIST(E, inform_extension, for_project->extensions_included)
		if ((Requirements__meets(E->as_copy->edition, req)) &&
			(Copies__source_text_has_been_read(E->as_copy))) {
			Extensions__must_satisfy(E, req);
			return E;
		}
	
{
#line 244 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	inbuild_search_result *search_result =
		Nests__search_for_best(req, Projects__nest_list(for_project));
	if (search_result) {
		E = Extensions__from_copy(search_result->copy);
		Extensions__set_inclusion_sentence(E, at);
		Extensions__set_associated_project(E, for_project);
		if (Nests__get_tag(search_result->nest) == INTERNAL_NEST_TAG)
			E->loaded_from_built_in_area = TRUE;
		compatibility_specification *C = E->as_copy->edition->compatibility;
		if (Compatibility__test(C, Supervisor__current_vm()) == FALSE)
			
{
#line 277 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	copy_error *CE = CopyErrors__new_T(SYNTAX_CE, ExtInadequateVM_SYNERROR, C->parsed_from);
	CopyErrors__supply_node(CE, Extensions__get_inclusion_sentence(E));
	Copies__attach_error(inclusions_errors_to, CE);

}
#line 254 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
;

		if (LinkedLists__len(search_result->copy->errors_reading_source_text) == 0) {
			Copies__get_source_text(search_result->copy, TL_IS_5905);
		}
		#ifndef CORE_MODULE
		Copies__list_attached_errors(STDERR, search_result->copy);
		#endif
	} else {
		#ifdef CORE_MODULE
		
{
#line 282 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	inbuild_requirement *req2 = Requirements__any_version_of(req->work);
	linked_list *L = NEW_LINKED_LIST(inbuild_search_result);
	Nests__search_for(req2, Projects__nest_list(for_project), L);
	if (LinkedLists__len(L) == 0) {
		copy_error *CE = CopyErrors__new(SYNTAX_CE, BogusExtension_SYNERROR);
		CopyErrors__supply_node(CE, current_sentence);
		Copies__attach_error(inclusions_errors_to, CE);
	} else {
		TEMPORARY_TEXT(versions)
		inbuild_search_result *search_result;
		LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, L) {
			if (Str__len(versions) > 0) WRITE_TO(versions, " or ");
			semantic_version_number V = search_result->copy->edition->version;
			if (VersionNumbers__is_null(V)) WRITE_TO(versions, "an unnumbered version");
			else WRITE_TO(versions, "version %v", &V);
		}
		copy_error *CE = CopyErrors__new_T(SYNTAX_CE, ExtVersionTooLow_SYNERROR, versions);
		CopyErrors__supply_node(CE, at);
		Copies__attach_error(inclusions_errors_to, CE);
		DISCARD_TEXT(versions)
	}

}
#line 264 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
;
		#endif
		build_vertex *RV = Graphs__req_vertex(req);
		build_vertex *V = Inclusions__spawned_from_vertex(last_H0);
		Graphs__need_this_to_build(V, RV);
	}

}
#line 236 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
;
	if ((for_project) && (E)) {
		ADD_TO_LINKED_LIST(E, inform_extension, for_project->extensions_included);
	}
	return E;
}

#line 305 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
int last_PM_ExtVersionMalformed_at = -1;
semantic_version_number Inclusions__parse_version(int vwn) {
	semantic_version_number V = VersionNumbers__null();
	wording W = Wordings__one_word(vwn);
	if (Preform__parse_nt_against_word_range(version_number_NTM, W, NULL, NULL)) {
		semantic_version_number_holder *H = (semantic_version_number_holder *) most_recent_result_p;
		V = H->version;
	} else {
		
{
#line 324 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	if (last_PM_ExtVersionMalformed_at != vwn) {
		last_PM_ExtVersionMalformed_at = vwn;
		LOG("Offending word number %d <%N>\n", vwn, vwn);
		copy_error *CE = CopyErrors__new(SYNTAX_CE, ExtVersionMalformed_SYNERROR);
		CopyErrors__supply_node(CE, current_sentence);
		Copies__attach_error(inclusions_errors_to, CE);
	}

}
#line 313 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
;
	}
	return V;
}

#line 318 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
int begins_here_sentence_subject_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 354 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
		case 1: 
{
#line 357 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
	copy_error *CE = CopyErrors__new(SYNTAX_CE, ExtNoBeginsHere_SYNERROR);
	CopyErrors__supply_node(CE, current_sentence);
	Copies__attach_error(inclusions_errors_to, CE);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 362 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
void Inclusions__check_begins_here(parse_node *PN, inform_extension *E) {
	inbuild_copy *S = inclusions_errors_to;
	inclusions_errors_to = E->as_copy;
	Preform__parse_nt_against_word_range(begins_here_sentence_subject_NTM, Node__get_text(PN), NULL, NULL);
	inclusions_errors_to = S;
}

#line 369 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
int the_prefix_for_extensions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 377 "inbuild/supervisor-module/Chapter 6/Inclusions.w"
void Inclusions__check_ends_here(parse_node *PN, inform_extension *E) {
	inbuild_copy *S = inclusions_errors_to;
	inclusions_errors_to = E->as_copy;
	wording W = Node__get_text(PN);
	if (Preform__parse_nt_against_word_range(the_prefix_for_extensions_NTM, W, NULL, NULL)) W = GET_RW(the_prefix_for_extensions_NTM, 1);
	wording T = Feeds__feed_text(E->as_copy->edition->work->title);
	if (Wordings__match(T, W) == FALSE) {
		copy_error *CE = CopyErrors__new(SYNTAX_CE, ExtMisidentifiedEnds_SYNERROR);
		CopyErrors__supply_node(CE, PN);
		CopyErrors__supply_wording(CE, Node__get_text(PN));
		Copies__attach_error(inclusions_errors_to, CE);
	}
	inclusions_errors_to = S;
}

#line 24 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
control_structure_phrase *ControlStructures__new(text_stream *mnemonic) {
	control_structure_phrase *csp = CREATE(control_structure_phrase);
	csp->mnemonic = Str__duplicate(mnemonic);
	csp->subordinate_to = NULL;
	csp->indent_subblocks = FALSE;
	csp->body_empty_except_for_subordinates = FALSE;
	csp->used_at_stage = -1;
	csp->requires_new_syntax = FALSE;
	csp->allow_run_on = FALSE;
	csp->keyword = U"<none>";
	csp->is_a_loop = FALSE;
	return csp;
}

#line 41 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
void ControlStructures__log(text_stream *OUT, control_structure_phrase *csp) {
	if (csp == NULL) WRITE("---");
	else WRITE("%S", csp->mnemonic);
}

#line 50 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
control_structure_phrase *switch_CSP = NULL, *if_CSP = NULL, *repeat_CSP = NULL,
	*while_CSP = NULL, *otherwise_CSP = NULL, *abbreviated_otherwise_CSP = NULL,
	*otherwise_if_CSP = NULL, *default_case_CSP = NULL, *case_CSP = NULL,
	*say_CSP = NULL, *instead_CSP = NULL;

#line 58 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
void ControlStructures__create_standard(void) {
	switch_CSP = ControlStructures__new(TL_IS_5906);
	switch_CSP->body_empty_except_for_subordinates = TRUE;
	switch_CSP->indent_subblocks = TRUE;
	switch_CSP->requires_new_syntax = TRUE;
	switch_CSP->keyword = U"if";

	if_CSP = ControlStructures__new(TL_IS_5907);
	if_CSP->keyword = U"if";

	repeat_CSP = ControlStructures__new(TL_IS_5908);
	repeat_CSP->keyword = U"repeat";
	repeat_CSP->is_a_loop = TRUE;

	while_CSP = ControlStructures__new(TL_IS_5909);
	while_CSP->keyword = U"while";
	while_CSP->is_a_loop = TRUE;

	otherwise_CSP = ControlStructures__new(TL_IS_5910);
	otherwise_CSP->subordinate_to =	if_CSP;
	otherwise_CSP->used_at_stage = 1;

	abbreviated_otherwise_CSP = ControlStructures__new(TL_IS_5911);
	abbreviated_otherwise_CSP->subordinate_to =	if_CSP;
	abbreviated_otherwise_CSP->used_at_stage = 1;

	otherwise_if_CSP = ControlStructures__new(TL_IS_5912);
	otherwise_if_CSP->subordinate_to = if_CSP;
	otherwise_if_CSP->used_at_stage = 0;

	case_CSP = ControlStructures__new(TL_IS_5913);
	case_CSP->subordinate_to = switch_CSP;
	case_CSP->used_at_stage = 1;
	case_CSP->requires_new_syntax = TRUE;
	case_CSP->allow_run_on = TRUE;

	default_case_CSP = ControlStructures__new(TL_IS_5914);
	default_case_CSP->subordinate_to = switch_CSP;
	default_case_CSP->used_at_stage = 2;
	default_case_CSP->requires_new_syntax = TRUE;
	default_case_CSP->allow_run_on = TRUE;

	say_CSP = ControlStructures__new(TL_IS_5915);

	instead_CSP = ControlStructures__new(TL_IS_5916);
}

#line 105 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int control_structure_phrase_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 125 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 0: *XP = switch_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 126 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 1: *XP = switch_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 127 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 2: *XP = if_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 128 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 3: *XP = repeat_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 129 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 4: *XP = while_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 130 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 5: *XP = otherwise_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 131 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 6: *XP = otherwise_if_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 132 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 7: *XP = abbreviated_otherwise_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 133 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 8: *XP = default_case_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 134 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 9: *XP = case_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 136 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int end_control_structure_phrase_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 137 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 0: *XP = if_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 138 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 1: *XP = while_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 139 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 2: *XP = repeat_CSP;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 141 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int other_significant_phrase_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 142 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
		case 0: *X = SAY_SIGF;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 154 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int phrase_with_comma_notation_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 161 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int instead_keyword_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 169 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int phrase_beginning_block_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 166 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int ControlStructures__comma_possible(control_structure_phrase *csp) {
	if ((csp == if_CSP) || (csp == switch_CSP) || (csp == otherwise_if_CSP))
		return TRUE;
	return FALSE;
}

#line 172 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int ControlStructures__is_a_loop(control_structure_phrase *csp) {
	if (csp) return csp->is_a_loop;
	return FALSE;
}

#line 177 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int ControlStructures__opens_block(control_structure_phrase *csp) {
	if ((csp) && (csp->subordinate_to == NULL) &&
		(csp != say_CSP) && (csp != instead_CSP)) return TRUE;
	return FALSE;
}

#line 183 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int ControlStructures__permits_break(control_structure_phrase *csp) {
	if ((csp == repeat_CSP) || (csp == while_CSP)) return TRUE;
	return FALSE;
}

#line 188 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
inchar32_t *ControlStructures__incipit(control_structure_phrase *csp) {
	if (csp) return csp->keyword;
	return U"<none>";
}

#line 193 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
control_structure_phrase *ControlStructures__detect(wording W) {
	if (Preform__parse_nt_against_word_range(control_structure_phrase_NTM, W, NULL, NULL)) {
		if (most_recent_result_p == abbreviated_otherwise_CSP) return NULL;
		return most_recent_result_p;
	}
	return NULL;
}

#line 201 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int ControlStructures__abbreviated_otherwise(wording W) {
	if (Preform__parse_nt_against_word_range(control_structure_phrase_NTM, W, NULL, NULL)) {
		if (most_recent_result_p == abbreviated_otherwise_CSP) return TRUE;
	}
	return FALSE;
}

#line 208 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
control_structure_phrase *ControlStructures__detect_end(wording W) {
	if (Preform__parse_nt_against_word_range(end_control_structure_phrase_NTM, W, NULL, NULL)) return most_recent_result_p;
	return NULL;
}

#line 213 "inbuild/supervisor-module/Chapter 6/Control Structures.w"
int version_number_NTMR(wording W, int *X, void **XP) {

#line 15 "inbuild/supervisor-module/Chapter 6/Virtual Machine Grammar.w"
	TEMPORARY_TEXT(vtext)
	WRITE_TO(vtext, "%W", W);
	semantic_version_number V = VersionNumbers__from_text(vtext);
	DISCARD_TEXT(vtext)
	if (VersionNumbers__is_null(V) == FALSE) {
		semantic_version_number_holder *H = CREATE(semantic_version_number_holder);
		H->version = V;
		*XP = H;;
		return TRUE;
	}
	return FALSE;;
}

#line 28 "inbuild/supervisor-module/Chapter 6/Virtual Machine Grammar.w"
int virtual_machine_NTMR(wording W, int *X, void **XP) {

#line 32 "inbuild/supervisor-module/Chapter 6/Virtual Machine Grammar.w"
	TEMPORARY_TEXT(vtext)
	WRITE_TO(vtext, "%W", W);
	compatibility_specification *C = Compatibility__from_text(vtext);
	DISCARD_TEXT(vtext)
	if (C) {
		*XP = C;;
		return TRUE;
	}
	return FALSE;;
}

#line 31 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
void ExtensionWebsite__update(inform_project *proj) {
	LOGIF(EXTENSIONS_CENSUS, "Updating extensions documentation for project\n");
	HTML__set_link_abbreviation_path(Projects__path(proj));

	inform_extension *E;
	LOOP_OVER_LINKED_LIST(E, inform_extension, proj->extensions_included)
		ExtensionWebsite__document_extension(E, proj);

	linked_list *census = Projects__perform_census(proj);
	inbuild_search_result *res;
	LOOP_OVER_LINKED_LIST(res, inbuild_search_result, census)
		ExtensionWebsite__document_extension(Extensions__from_copy(res->copy), proj);

	ExtensionIndex__write(proj);
}

#line 57 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
filename *ExtensionWebsite__index_page_filename(inform_project *proj) {
	if (proj == NULL) internal_error("no project");
	pathname *P = ExtensionWebsite__path_to_site(proj, FALSE, FALSE);
	if (P == NULL) return NULL;
	return Filenames__in(P, TL_IS_5917);
}

#line 64 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
filename *ExtensionWebsite__cut_way_for_index_page(inform_project *proj) {
	if (proj == NULL) internal_error("no project");
	pathname *P = ExtensionWebsite__path_to_site(proj, FALSE, TRUE);
	if (P == NULL) return NULL;
	return Filenames__in(P, TL_IS_5918);
}

#line 75 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
pathname *ExtensionWebsite__path_to_site(inform_project *proj, int relative, int use_machete) {
	if (relative) use_machete = FALSE; 
	pathname *P = NULL;
	if (relative == FALSE) {
		if (proj == NULL) internal_error("no project");
		P = Projects__materials_path(proj);
		if (P == NULL) return NULL;
	}
	P = Pathnames__down(P, TL_IS_5919);
	if ((use_machete) && (Pathnames__create_in_file_system(P) == 0)) return NULL;
	P = Pathnames__down(P, TL_IS_5920);
	if ((use_machete) && (Pathnames__create_in_file_system(P) == 0)) return NULL;
	P = Pathnames__down(P, TL_IS_5921);
	if ((use_machete) && (Pathnames__create_in_file_system(P) == 0)) return NULL;
	return P;
}

#line 97 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
filename *ExtensionWebsite__page_filename(inform_project *proj, inbuild_edition *edition,
	int eg_number) {
	if (proj == NULL) internal_error("no project");
	return ExtensionWebsite__page_filename_inner(proj, edition, eg_number, FALSE, FALSE);
}

#line 103 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
filename *ExtensionWebsite__page_filename_relative_to_materials(inbuild_edition *edition,
	int eg_number) {
	return ExtensionWebsite__page_filename_inner(NULL, edition, eg_number, TRUE, FALSE);
}

#line 108 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
filename *ExtensionWebsite__cut_way_for_page(inform_project *proj,
	inbuild_edition *edition, int eg_number) {
	if (proj == NULL) internal_error("no project");
	return ExtensionWebsite__page_filename_inner(proj, edition, eg_number, FALSE, TRUE);
}

#line 117 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
filename *ExtensionWebsite__page_filename_inner(inform_project *proj, inbuild_edition *edition,
	int eg_number, int relative, int use_machete) {
	if (relative) use_machete = FALSE; 
	TEMPORARY_TEXT(leaf)
	Editions__write_canonical_leaf(leaf, edition);

	pathname *P = ExtensionWebsite__path_to_site(proj, relative, use_machete);
	if (P == NULL) return NULL;
	P = Pathnames__down(P, edition->work->author_name);
	if ((use_machete) && (Pathnames__create_in_file_system(P) == 0)) return NULL;
	P = Pathnames__down(P, leaf);
	if ((use_machete) && (Pathnames__create_in_file_system(P) == 0)) return NULL;
	Str__clear(leaf);
	if (eg_number > 0) WRITE_TO(leaf, "eg%d.html", eg_number);
	else WRITE_TO(leaf, "index.html");

	filename *F = Filenames__in(P, leaf);
	DISCARD_TEXT(leaf)
	return F;
}

#line 141 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
void ExtensionWebsite__document_extension(inform_extension *E, inform_project *proj) {
	if (E == NULL) internal_error("no extension");
	if (proj == NULL) internal_error("no project");
	if (E->documented_on_this_run) return;
	inbuild_edition *edition = E->as_copy->edition;
	inbuild_work *work = edition->work;
	if (LinkedLists__len(E->as_copy->errors_reading_source_text) > 0) {
		LOG("Not writing documentation on %X because it has copy errors\n", work);
	} else {
		LOG("Writing documentation on %X\n", work);
		inbuild_edition *edition = E->as_copy->edition;
		filename *F = ExtensionWebsite__cut_way_for_page(proj, edition, -1);
		if (F == NULL) return;
		pathname *P = Filenames__up(F);
		if (Pathnames__create_in_file_system(P) == 0) return;
		compiled_documentation *doc = Extensions__get_documentation(E, NULL);
		TEMPORARY_TEXT(OUT)
		#ifdef CORE_MODULE
		TEMPORARY_TEXT(details)
		IndexExtensions__document_in_detail(details, E);

		if (E->as_copy->edition->work->genre == extension_bundle_genre) {
			
{
#line 184 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
	text_stream *MD = DocumentationRenderer__open_subpage(P, TL_IS_5922);
	TEMPORARY_TEXT(title)
	WRITE_TO(title, "%X", E->as_copy->edition->work);
	DocumentationRenderer__render_header(MD, title, TL_IS_5923, NULL);
	DISCARD_TEXT(title)
	ExtensionWebsite__write_metadata_page(MD, E);
	DocumentationRenderer__close_subpage();

	linked_list *L = NEW_LINKED_LIST(inbuild_nest);
	inbuild_nest *N = Extensions__materials_nest(E);
	ADD_TO_LINKED_LIST(N, inbuild_nest, L);
	inbuild_requirement *req;
	LOOP_OVER_LINKED_LIST(req, inbuild_requirement, E->kits) {
		inform_kit *K = Kits__find_by_name(req->work->raw_title, L, NULL);
		if (K) 
{
#line 202 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
	pathname *KP = Pathnames__down(P, req->work->raw_title);
	if (Pathnames__create_in_file_system(KP)) {
		pathname *KD = Pathnames__down(K->as_copy->location_if_path, TL_IS_5924);
		compiled_documentation *doc =
			DocumentationCompiler__compile_from_path(KD, NULL, NULL);
		if (doc == NULL) {
			text_stream *OUT = DocumentationRenderer__open_subpage(KP, TL_IS_5925);
			DocumentationRenderer__render_header(OUT, K->as_copy->edition->work->title, NULL, E);
			HTML_OPEN("p");
			WRITE("The kit %S does not provide any internal documentation.",
				K->as_copy->edition->work->title);
			HTML_CLOSE("p");
			DocumentationRenderer__close_subpage();
		} else {
			doc->within_extension = E;
			DocumentationRenderer__as_HTML(KP, doc, NULL, proj);
		}
	}

}
#line 198 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
;
	}

}
#line 172 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
;
			if (proj) 
{
#line 222 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
	if (doc) {
		text_stream *MD = DocumentationRenderer__open_subpage(P, TL_IS_5926);
		TEMPORARY_TEXT(title)
		WRITE_TO(title, "%X", E->as_copy->edition->work);
		DocumentationRenderer__render_header(MD, title, TL_IS_5927, NULL);
		DISCARD_TEXT(title)
		ExtensionWebsite__write_testing_page(MD, doc, E, proj);
		DocumentationRenderer__close_subpage();
	}

}
#line 173 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
;
		}
		DISCARD_TEXT(details)
		#endif
		DocumentationRenderer__as_HTML(P, doc, OUT, proj);
		DISCARD_TEXT(OUT)
	}
	E->documented_on_this_run = TRUE;
}

#line 233 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
void ExtensionWebsite__write_metadata_page(OUTPUT_STREAM, inform_extension *E) {
	if (E->as_copy->metadata_record) {
		HTML_OPEN("p");
		WRITE("Metadata for extensions, that is, the detail of what they are and "
			"what they need, is stored in an Internet-standard format called JSON. "
			"The following is the metadata on %X:", E->as_copy->edition->work);
		HTML_CLOSE("p");
		HTML_OPEN("pre");
		JSON__encode(OUT, E->as_copy->metadata_record);
		HTML_CLOSE("pre");
	} else {
		HTML_OPEN("p");
		WRITE("For some reason, no JSON metadata is available for this extension.");
		HTML_CLOSE("p");
	}
}

#line 251 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
void ExtensionWebsite__write_testing_page(OUTPUT_STREAM, compiled_documentation *cd,
	inform_extension *E, inform_project *proj) {
	HTML_OPEN("p");
	WRITE("The extension ");
	Works__write_to_HTML_file(OUT, E->as_copy->edition->work, TRUE);
	semantic_version_number V = E->as_copy->edition->version;
	if (VersionNumbers__is_null(V)) WRITE(", which gives no version number");
	else WRITE(", version %v", &V);
	WRITE(", provides ");
	int no_cases = LinkedLists__len(cd->cases);
	if (no_cases == 0) WRITE("no test cases");
	if (no_cases == 1) WRITE("one test case");
	if (no_cases > 1) WRITE("%d test cases", no_cases);
	if (no_cases > 0) {
		WRITE(" which can be tried with the links tabulated here:");
		HTML_CLOSE("p");
		HTML_OPEN_WITH("div", "class=\"markdowncontent\"");
		HTML_OPEN("table");
		HTML_OPEN("tr");
		HTML_OPEN_WITH("th", "align=\"left\"");
		WRITE("Name of test");
		HTML_CLOSE("th");
		HTML_OPEN_WITH("th", "align=\"left\"");
		WRITE("Source");
		HTML_CLOSE("th");
		HTML_OPEN_WITH("th", "align=\"left\"");
		WRITE("Test");
		HTML_CLOSE("th");
		HTML_OPEN_WITH("th", "align=\"left\"");
		WRITE("Bless");
		HTML_CLOSE("th");
		HTML_OPEN_WITH("th", "align=\"left\"");
		WRITE("Rebless");
		HTML_CLOSE("th");
		HTML_OPEN_WITH("th", "align=\"left\"");
		WRITE("Curse");
		HTML_CLOSE("th");
		HTML_CLOSE("tr");
		satellite_test_case *stc;
		LOOP_OVER_LINKED_LIST(stc, satellite_test_case, cd->cases) {
			ExtensionWebsite__test_table_row(OUT, E, proj,
				(stc->as_example)?(stc->as_example->name):(stc->short_name),
				stc->short_name, stc->as_example);
		}
		if (no_cases == 2)
			ExtensionWebsite__test_table_row(OUT, E, proj, TL_IS_5928, TL_IS_5929, NULL);
		if (no_cases > 2)
			ExtensionWebsite__test_table_row(OUT, E, proj, TL_IS_5930, TL_IS_5931, NULL);
		HTML_CLOSE("table");
		HTML_CLOSE("div");
	}
}

#line 304 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
void ExtensionWebsite__test_table_row(OUTPUT_STREAM, inform_extension *E,
	inform_project *proj, text_stream *title, text_stream *case_id, IFM_example *eg) {
	HTML_OPEN("tr");
	HTML_OPEN_WITH("td", "align=\"left\"");
	if (Str__ne(case_id, TL_IS_5932)) HTML_OPEN("em");
	InformFlavouredMarkdown__render_text(OUT, title);
	if (Str__ne(case_id, TL_IS_5933)) HTML_CLOSE("em");
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "align=\"left\"");
	if (eg) {
		TEMPORARY_TEXT(link)
		WRITE_TO(link, "style=\"text-decoration: none\" href=\"%S#eg%S\"",
			eg->URL, eg->insignia);
		HTML__begin_span(OUT, TL_IS_5934);
		HTML_OPEN_WITH("a", "%S", link);
		WRITE("Example %S", eg->insignia);
		HTML_CLOSE("a");
		HTML__end_span(OUT);
		DISCARD_TEXT(link)
	} else {
		WRITE("&mdash;");
	}

	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "align=\"left\"");
	ExtensionInstaller__open_test_link(OUT, proj, E, TL_IS_5935, case_id);
	WRITE("test");
	ExtensionInstaller__close_test_link(OUT, proj, E, TL_IS_5936, case_id);
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "align=\"left\"");
	ExtensionInstaller__open_test_link(OUT, proj, E, TL_IS_5937, case_id);
	WRITE("bless");
	ExtensionInstaller__close_test_link(OUT, proj, E, TL_IS_5938, case_id);
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "align=\"left\"");
	ExtensionInstaller__open_test_link(OUT, proj, E, TL_IS_5939, case_id);
	WRITE("rebless");
	ExtensionInstaller__close_test_link(OUT, proj, E, TL_IS_5940, case_id);
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "align=\"left\"");
	ExtensionInstaller__open_test_link(OUT, proj, E, TL_IS_5941, case_id);
	WRITE("curse");
	ExtensionInstaller__close_test_link(OUT, proj, E, TL_IS_5942, case_id);
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
}

#line 351 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
text_stream *EXW_breadcrumb_titles[5] = { NULL, NULL, NULL, NULL, NULL };
text_stream *EXW_breakcrumb_URLs[5] = { NULL, NULL, NULL, NULL, NULL };
int no_EXW_breadcrumbs = 0;

#line 355 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
void ExtensionWebsite__add_home_breadcrumb(text_stream *title) {
	if (title == NULL) title = TL_IS_5943;
	ExtensionWebsite__add_breadcrumb(title,
		TL_IS_5944);
}

#line 361 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
void ExtensionWebsite__add_breadcrumb(text_stream *title, text_stream *URL) {
	if (no_EXW_breadcrumbs >= 5) internal_error("too many breadcrumbs");
	EXW_breadcrumb_titles[no_EXW_breadcrumbs] = Str__duplicate(title);
	EXW_breakcrumb_URLs[no_EXW_breadcrumbs] = Str__duplicate(URL);
	no_EXW_breadcrumbs++;
}

#line 368 "inbuild/supervisor-module/Chapter 7/The Mini-Website.w"
void ExtensionWebsite__titling_and_navigation(OUTPUT_STREAM, text_stream *subtitle) {
 	HTML_OPEN_WITH("div", "class=\"headingpanellayout headingpanelalt\"");
	HTML_OPEN_WITH("div", "class=\"headingtext\"");
	HTML__begin_span(OUT, TL_IS_5945);
	for (int i=0; i<no_EXW_breadcrumbs; i++) {
		if (i>0) WRITE(" &gt; ");
		if ((i != no_EXW_breadcrumbs-1) && (Str__len(EXW_breakcrumb_URLs[i]) > 0)) {
			HTML_OPEN_WITH("a", "href=\"%S\" class=\"registrycontentslink\"", EXW_breakcrumb_URLs[i]);
		}
		InformFlavouredMarkdown__render_text(OUT, EXW_breadcrumb_titles[i]);
		if ((i != no_EXW_breadcrumbs-1) && (Str__len(EXW_breakcrumb_URLs[i]) > 0)) {
			HTML_CLOSE("a");
		}
	}
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_OPEN_WITH("div", "class=\"headingrubric\"");
	HTML__begin_span(OUT, TL_IS_5946);
	InformFlavouredMarkdown__render_text(OUT, subtitle);
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_CLOSE("div");
	no_EXW_breadcrumbs = 0;
}

#line 10 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
void ExtensionIndex__write(inform_project *proj) {
	if (proj == NULL) internal_error("no project");
	filename *F = ExtensionWebsite__cut_way_for_index_page(proj);
	if (F == NULL) return;

	linked_list *L = NEW_LINKED_LIST(inbuild_search_result);
	linked_list *U = NEW_LINKED_LIST(inbuild_copy);
	linked_list *R = NEW_LINKED_LIST(inbuild_requirement);
	int internals_used = 0, materials_used = 0, externals_used = 0;
	int internals_installed = 0, materials_installed = 0;
	
{
#line 32 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	linked_list *search_list = NEW_LINKED_LIST(inbuild_nest);
	inbuild_nest *materials = Projects__materials_nest(proj);
	if (materials) ADD_TO_LINKED_LIST(materials, inbuild_nest, search_list);
	inbuild_nest *internal = Supervisor__internal();
	if (internal) ADD_TO_LINKED_LIST(internal, inbuild_nest, search_list);
	inbuild_requirement *req = Requirements__anything_of_genre(extension_bundle_genre);
	if (LinkedLists__len(search_list) > 0) Nests__search_for(req, search_list, L);
	ExtensionIndex__find_used_extensions(proj, U, R);
	inbuild_search_result *res;
	LOOP_OVER_LINKED_LIST(res, inbuild_search_result, L) {
		if (Nests__get_tag(res->nest) == INTERNAL_NEST_TAG) internals_installed++;
		else if (Nests__get_tag(res->nest) == MATERIALS_NEST_TAG) materials_installed++;
	}
	inbuild_copy *C;
	LOOP_OVER_LINKED_LIST(C, inbuild_copy, U)
		if (C->nest_of_origin) {
			switch (Nests__get_tag(C->nest_of_origin)) {
				case INTERNAL_NEST_TAG: internals_used++; break;
				case MATERIALS_NEST_TAG: materials_used++; break;
				default: externals_used++; Nests__add_search_result(L, C->nest_of_origin, C, req); break;
			}
		}

}
#line 20 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;

	text_stream HOMEPAGE_struct;
	text_stream *OUT = &HOMEPAGE_struct;
	if (STREAM_OPEN_TO_FILE(OUT, F, UTF8_ENC) == FALSE) return;
	InformPages__header(OUT, TL_IS_5947, JAVASCRIPT_FOR_ONE_EXTENSION_IRES, NULL);
	
{
#line 56 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	ExtensionWebsite__add_home_breadcrumb(TL_IS_5948);
	ExtensionWebsite__titling_and_navigation(OUT, TL_IS_5949);

	HTML__begin_html_table(OUT, NULL, TRUE, 0, 4, 0, 0, 0);
	HTML__first_html_column(OUT, 0);
	HTML_TAG_WITH("img",
		"src='inform:/doc_images/extensions@2x.png' border=0 width=150 height=150");
	HTML__next_html_column(OUT, 0);

	
{
#line 88 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML_OPEN("p");
	pathname *P = Nests__get_location(Projects__materials_nest(proj));
	P = Pathnames__down(P, TL_IS_5950);
	PasteButtons__open_file(OUT, P, NULL, PROJECT_SPECIFIC_SYMBOL);
	WRITE("&nbsp;");
	if (materials_installed > 0) {
		WRITE("%d extension%s installed in the .materials folder for the "
			"project '%S'",
			materials_installed, (materials_installed==1)?" is":"s are",
			proj->as_copy->edition->work->title);
		int i = materials_installed, u = materials_used;
		
{
#line 132 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	if (u == 0) {
		if (i == 1) {
			WRITE(", but it doesn't use it.");
		} else if (i == 2) {
			WRITE(", but it doesn't use either of them.");
		} else {
			WRITE(", but it doesn't use any of them.");
		}
	} else if (u < i) {
		WRITE(", but it uses only %d.", u);
	} else if (u == 1) {
		WRITE(", and it uses it.");
	} else if (u == 2) {
		WRITE(", and it uses both of them.");
	} else {
		WRITE(", and it uses all of them.");
	}

}
#line 99 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		WRITE(" (Click the icon to show the location.)");
	} else {
		WRITE("No extensions are installed in the .materials folder for the "
			"project '%S'. (Click the icon to show the location. "
			"Extensions should be put in the 'Extensions' subfolder of this: you "
			"can put them there yourself, or use the Inform app to install them "
			"for you.)", proj->as_copy->edition->work->title);
	}
	HTML_CLOSE("p");

	HTML_OPEN("p");
	HTML_TAG_WITH("img", BUILT_IN_SYMBOL);
	WRITE("&nbsp;");
	WRITE("The Inform app comes with a small number of built-in extensions, which "
		"you need not install, and which are automatically included if necessary. "
		"'%S' has access to %d", proj->as_copy->edition->work->title, internals_installed);
	int i = internals_installed, u = internals_used;
	
{
#line 132 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	if (u == 0) {
		if (i == 1) {
			WRITE(", but it doesn't use it.");
		} else if (i == 2) {
			WRITE(", but it doesn't use either of them.");
		} else {
			WRITE(", but it doesn't use any of them.");
		}
	} else if (u < i) {
		WRITE(", but it uses only %d.", u);
	} else if (u == 1) {
		WRITE(", and it uses it.");
	} else if (u == 2) {
		WRITE(", and it uses both of them.");
	} else {
		WRITE(", and it uses all of them.");
	}

}
#line 117 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML_CLOSE("p");

	if (externals_used > 0) {
		HTML_OPEN("p");
		HTML_TAG_WITH("img", LEGACY_AREA_SYMBOL);
		WRITE("&nbsp;");
		WRITE("And '%S' still uses %d extension%s from the legacy extensions area. Best "
			"practice is to install %s into .materials instead, which the Inform app "
			"can do for you.",
			proj->as_copy->edition->work->title, externals_used, (externals_used==1)?"":"s", (externals_used==1)?"it":"them");
		HTML_CLOSE("p");
	}

}
#line 65 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__end_html_row(OUT);
	HTML__end_html_table(OUT);
	HTML_TAG("hr");
	HTML_OPEN("p");
	HTML_OPEN("b");
	WRITE("The project '%S' currently uses...", proj->as_copy->edition->work->title);
	HTML_CLOSE("b");
	HTML_CLOSE("p");
	int usage_state = TRUE;
	
{
#line 155 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	linked_list *key_list = NEW_LINKED_LIST(extensions_key_item);
	int no_entries = LinkedLists__len(L);
	inbuild_search_result **sorted_census_results = Memory__calloc(no_entries,
		sizeof(inbuild_search_result *), RESULTS_SORTING_MREASON);
	int d = 3;
	int no_entries_in_set = 0;
	
{
#line 230 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	int i = 0;
	inbuild_search_result *res;
	LOOP_OVER_LINKED_LIST(res, inbuild_search_result, L) {
		int found = FALSE;
		inbuild_copy *C;
		LOOP_OVER_LINKED_LIST(C, inbuild_copy, U)
			if (C == res->copy) {
				found = TRUE;
				break;
			}
		if (found == usage_state) sorted_census_results[i++] = res;
	}
	no_entries_in_set = i;
	int (*criterion)(const void *, const void *) = NULL;
	switch (d) {
		case SORT_CE_BY_TITLE: criterion = ExtensionIndex__compare_res_by_title; break;
		case SORT_CE_BY_AUTHOR: criterion = ExtensionIndex__compare_res_by_author; break;
		case SORT_CE_BY_LOCATION: criterion = ExtensionIndex__compare_res_by_location; break;
		case SORT_CE_BY_USAGE: criterion = ExtensionIndex__compare_res_by_title; break;
		default: internal_error("no such sorting criterion");
	}
	qsort(sorted_census_results, (size_t) no_entries_in_set, sizeof(inbuild_search_result *),
		criterion);

}
#line 161 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	
{
#line 258 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__begin_html_table(OUT, TL_IS_5951, TRUE, 0, 0, 2, 0, 0);
	
{
#line 284 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	switch (d) {
		case SORT_CE_BY_TITLE:
		case SORT_CE_BY_USAGE:
			
{
#line 318 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__first_html_column_coloured(OUT, 0, TL_IS_5957, 4);
	HTML__begin_span(OUT, TL_IS_5958);
	WRITE("&nbsp;");

}
#line 287 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
			WRITE("Extensions in alphabetical order");
			
{
#line 323 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 289 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
			break;
		case SORT_CE_BY_LOCATION:
			
{
#line 318 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__first_html_column_coloured(OUT, 0, TL_IS_5957, 4);
	HTML__begin_span(OUT, TL_IS_5958);
	WRITE("&nbsp;");

}
#line 292 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
			WRITE("Extensions grouped by location");
			
{
#line 323 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 294 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
			break;
	}

}
#line 259 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	int stripe = 0;
	TEMPORARY_TEXT(current_author_name)
	for (int i=0; i<no_entries_in_set; i++) {
		inbuild_search_result *res = sorted_census_results[i];
		
{
#line 299 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	if ((d == SORT_CE_BY_AUTHOR) &&
		(Str__ne(current_author_name, res->copy->edition->work->author_name))) {
		Str__copy(current_author_name, res->copy->edition->work->author_name);
		
{
#line 318 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__first_html_column_coloured(OUT, 0, TL_IS_5957, 4);
	HTML__begin_span(OUT, TL_IS_5958);
	WRITE("&nbsp;");

}
#line 302 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		
{
#line 329 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	WRITE("%S", res->copy->edition->work->raw_author_name);

}
#line 303 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		
{
#line 323 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 304 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		stripe = 0;
	}

}
#line 264 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		stripe = 1 - stripe;
		if (stripe == 0)
			HTML__first_html_column_coloured(OUT, 0, TL_IS_5952, 0);
		else
			HTML__first_html_column_coloured(OUT, 0, TL_IS_5953, 0);
		
{
#line 332 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	
{
#line 341 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	inform_extension *E = Extensions__from_copy(res->copy);

	HTML__begin_span(OUT, TL_IS_5959);
	if (LinkedLists__len(res->copy->errors_reading_source_text) == 0) {
		source_location sl = Extensions__top_line_location(E);
		if (sl.file_of_origin) {
			ExtensionIndex__add_to_key(key_list, REVEAL_SYMBOL, TL_IS_5960);
			SourceLinks__link(OUT, sl, FALSE);
			WRITE(" ");
		}
	}

	TEMPORARY_TEXT(link)
	TEMPORARY_TEXT(URL)
	filename *F = ExtensionWebsite__page_filename(proj, res->copy->edition, -1);
	if (TextFiles__exists(F)) {
		WRITE_TO(URL, "%f", ExtensionWebsite__page_filename_relative_to_materials(res->copy->edition, -1));
		WRITE_TO(link, "href='inform:/");
		Works__escape_apostrophes(link, URL);
		WRITE_TO(link, "' style=\"text-decoration: none\"");
	}

	if (Str__len(link) > 0) {
		HTML_OPEN_WITH("a", "%S class=\"registrycontentslink\"", link);
	}
	if (d != SORT_CE_BY_AUTHOR) {
		WRITE("%S", res->copy->edition->work->raw_title);
		if (Nests__get_tag(res->nest) != INTERNAL_NEST_TAG)
			WRITE(" by %S", res->copy->edition->work->raw_author_name);
	} else {
		WRITE("%S", res->copy->edition->work->raw_title);
	}
	if (Str__len(link) > 0) {
		HTML_CLOSE("a");
	}
	HTML__end_span(OUT);

	if (Str__len(link) > 0) {
		WRITE(" ");
		HTML_OPEN_WITH("a", "%S", link);
		HTML_TAG_WITH("img", "%s", HELP_SYMBOL);
		ExtensionIndex__add_to_key(key_list, HELP_SYMBOL, TL_IS_5961);
		HTML_CLOSE("a");
	}

	parse_node *at = Extensions__get_inclusion_sentence(E);
	if (at) {
		wording W = Node__get_text(at);
		source_location sl = Lexer__word_location(Wordings__first_wn(W));
		if (sl.file_of_origin) {
			WRITE(" ");
			HTML_OPEN("em");
			WRITE("&mdash; included here: ");
			HTML_CLOSE("em");
			WRITE(" ");
			SourceLinks__link(OUT, sl, TRUE);
			ExtensionIndex__add_to_key(key_list, REVEAL_SYMBOL,
				TL_IS_5962);
		}
	}

	if (LinkedLists__len(res->copy->errors_reading_source_text) > 0) {
		WRITE(" ");
		HTML_TAG_WITH("img", "%s", PROBLEM_SYMBOL);
		ExtensionIndex__add_to_key(key_list, PROBLEM_SYMBOL, TL_IS_5963);
	} else {
		if (usage_state == FALSE) {
			WRITE(" ");
			TEMPORARY_TEXT(inclusion_text)
			WRITE_TO(inclusion_text, "Include %X.\n\n\n", res->copy->edition->work);
			PasteButtons__paste_text_new_style(OUT, inclusion_text);
			DISCARD_TEXT(inclusion_text)
			ExtensionIndex__add_to_key(key_list, PASTE_SYMBOL,
				TL_IS_5964);
			if (Nests__get_tag(res->nest) == MATERIALS_NEST_TAG) {
				WRITE(" ");
				ExtensionInstaller__uninstall_button(OUT, proj, res->copy);
				ExtensionIndex__add_to_key(key_list, UNINSTALL_SYMBOL, TL_IS_5965);
				WRITE("&nbsp;");
			}
		} else {
			if (Nests__get_tag(res->nest) == EXTERNAL_NEST_TAG) {
				WRITE(" ");
				ExtensionInstaller__install_button(OUT, proj, res->copy);
				WRITE("&nbsp;");
				ExtensionIndex__add_to_key(key_list, INSTALL_SYMBOL, TL_IS_5966);
			}
		}
		if (res->copy->location_if_file) {
			if (Nests__get_tag(res->nest) == MATERIALS_NEST_TAG) {
				WRITE(" ");
				ExtensionInstaller__modernise_button(OUT, proj, res->copy);
				WRITE("&nbsp;");
				ExtensionIndex__add_to_key(key_list, MODERNISE_SYMBOL,
					TL_IS_5967);
			}
		}
	}
	DISCARD_TEXT(link)
	DISCARD_TEXT(URL)

}
#line 332 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__next_html_column_nw(OUT, 0);
	
{
#line 443 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__begin_span(OUT, TL_IS_5968);
	if (VersionNumbers__is_null(res->copy->edition->version) == FALSE)
		WRITE("v&nbsp;%v", &(res->copy->edition->version));
	else
		WRITE("--");
	HTML__end_span(OUT);

}
#line 334 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__next_html_column_nw(OUT, 0);
	
{
#line 451 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	char *opener = NULL;
	if (Nests__get_tag(res->nest) == INTERNAL_NEST_TAG) {
		opener = BUILT_IN_SYMBOL;
		ExtensionIndex__add_to_key(key_list, BUILT_IN_SYMBOL, TL_IS_5969);
	} else if (Nests__get_tag(res->nest) == MATERIALS_NEST_TAG) {
		opener = PROJECT_SPECIFIC_SYMBOL;
		ExtensionIndex__add_to_key(key_list, PROJECT_SPECIFIC_SYMBOL, TL_IS_5970);
	} else {
		opener = LEGACY_AREA_SYMBOL;
		ExtensionIndex__add_to_key(key_list, LEGACY_AREA_SYMBOL,
			TL_IS_5971);
	}
	if (Nests__get_tag(res->nest) == INTERNAL_NEST_TAG)
		HTML_TAG_WITH("img", "%s", opener)
	else {
		#ifdef INDEX_MODULE
		pathname *area = ExtensionManager__path_within_nest(res->nest);
		PasteButtons__open_file(OUT, area,
			res->copy->edition->work->raw_author_name, opener);
		#endif
	}

}
#line 336 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__next_html_column_w(OUT, 0);
	
{
#line 474 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__begin_span(OUT, TL_IS_5972);
	if (d == SORT_CE_BY_LOCATION) {
		if (Nests__get_tag(res->nest) == INTERNAL_NEST_TAG)
			WRITE("Built in to Inform");
		else if (Nests__get_tag(res->nest) == EXTERNAL_NEST_TAG)
			WRITE("Uninstalled");
		else
			WRITE("Installed in this project");
	} else {
		text_stream *R = Extensions__get_rubric(Extensions__from_copy(res->copy));
		if (Str__len(R) > 0) WRITE("%S", R); else WRITE("--");
	}
	HTML__end_span(OUT);

}
#line 338 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;

}
#line 270 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		HTML__end_html_row(OUT);
		if (stripe == 0)
			ExtensionIndex__first_html_column_wrapping(OUT, 0, TL_IS_5954, 4, 48, 4);
		else
			ExtensionIndex__first_html_column_wrapping(OUT, 0, TL_IS_5955, 4, 48, 4);
		
{
#line 489 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__begin_span(OUT, TL_IS_5973);
	text_stream *R = Extensions__get_rubric(Extensions__from_copy(res->copy));
	if (Str__len(R) > 0) InformFlavouredMarkdown__render_text(OUT, R);
	compatibility_specification *C = res->copy->edition->compatibility;
	if (Str__len(C->parsed_from) > 0) {
		if (Str__len(R) > 0) WRITE(" ");
		HTML_OPEN("b");
		TEMPORARY_TEXT(proviso)
		WRITE_TO(proviso, "%S", C->parsed_from);
		if ((Str__get_first_char(proviso) == '(') &&
			(Str__get_last_char(proviso) == ')')) {
			Str__delete_first_character(proviso);
			Str__delete_last_character(proviso);
		}
		InformFlavouredMarkdown__render_text(OUT, proviso);
		DISCARD_TEXT(proviso)
		HTML_CLOSE("b");
	}

	HTML__end_span(OUT);

}
#line 276 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		HTML__end_html_row(OUT);
	}
	DISCARD_TEXT(current_author_name)
	
{
#line 309 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	
{
#line 318 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__first_html_column_coloured(OUT, 0, TL_IS_5957, 4);
	HTML__begin_span(OUT, TL_IS_5958);
	WRITE("&nbsp;");

}
#line 309 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__begin_span(OUT, TL_IS_5956);
	WRITE("%d extension%s in total", no_entries_in_set, (no_entries_in_set == 1)?"":"s");
	HTML__end_span(OUT);
	
{
#line 323 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 313 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;

}
#line 280 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__end_html_table(OUT);

}
#line 162 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	
{
#line 169 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	if (LinkedLists__len(key_list) > 0)
		ExtensionIndex__render_key(OUT, key_list);

}
#line 163 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	
{
#line 176 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	int no_census_errors = 0;
	for (int i=0; i<no_entries_in_set; i++) {
		inbuild_search_result *res = sorted_census_results[i];
		no_census_errors +=
			LinkedLists__len(res->copy->errors_reading_source_text);
	}
	if (no_census_errors > 0) {
		
{
#line 208 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML_TAG("hr");
	HTML_OPEN("p");
	HTML_TAG_WITH("img", "border=0 align=\"left\" src=inform:/doc_images/census_problem.png");
	WRITE("<b>Warning</b>. Inform checks the folder of user-installed extensions "
		"each time it translates the source text, in order to keep this directory "
		"page up to date. Each file must be a properly labelled extension (with "
		"its titling line correctly identifying itself), and must be in the right "
		"place - e.g. 'Marbles by Daphne Quilt' must have the filename 'Marbles.i7x' "
		"(or just 'Marbles' with no file extension) and be stored in the folder "
		"'Daphne Quilt'. The title should be at most %d characters long; the "
		"author name, %d. At the last check, these rules were not being followed:",
			MAX_EXTENSION_TITLE_LENGTH, MAX_EXTENSION_AUTHOR_LENGTH);
	HTML_CLOSE("p");

}
#line 183 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		for (int i=0; i<no_entries_in_set; i++) {
			inbuild_search_result *res = sorted_census_results[i];
			if (LinkedLists__len(res->copy->errors_reading_source_text) > 0) {
				copy_error *CE;
				LOOP_OVER_LINKED_LIST(CE, copy_error,
					res->copy->errors_reading_source_text) {
					#ifdef INDEX_MODULE
					HTML__open_indented_p(OUT, 2, "hanging");
					#endif
					#ifndef INDEX_MODULE
					HTML_OPEN("p");
					#endif
					WRITE("<b>%X</b> - ", res->copy->edition->work);
					CopyErrors__write(OUT, CE);
					HTML_CLOSE("p");
				}
			}
		}
	}

}
#line 164 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	Memory__I7_array_free(sorted_census_results, RESULTS_SORTING_MREASON,
		no_entries, sizeof(inbuild_search_result *));

}
#line 75 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML_TAG("hr");
	if ((internals_used < internals_installed) || (materials_used < materials_installed)) {
		HTML_OPEN("p");
		HTML_OPEN("b");
		WRITE("These are available, but are not used by '%S'...", proj->as_copy->edition->work->title);
		HTML_CLOSE("b");
		HTML_CLOSE("p");
		usage_state = FALSE;
		
{
#line 155 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	linked_list *key_list = NEW_LINKED_LIST(extensions_key_item);
	int no_entries = LinkedLists__len(L);
	inbuild_search_result **sorted_census_results = Memory__calloc(no_entries,
		sizeof(inbuild_search_result *), RESULTS_SORTING_MREASON);
	int d = 3;
	int no_entries_in_set = 0;
	
{
#line 230 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	int i = 0;
	inbuild_search_result *res;
	LOOP_OVER_LINKED_LIST(res, inbuild_search_result, L) {
		int found = FALSE;
		inbuild_copy *C;
		LOOP_OVER_LINKED_LIST(C, inbuild_copy, U)
			if (C == res->copy) {
				found = TRUE;
				break;
			}
		if (found == usage_state) sorted_census_results[i++] = res;
	}
	no_entries_in_set = i;
	int (*criterion)(const void *, const void *) = NULL;
	switch (d) {
		case SORT_CE_BY_TITLE: criterion = ExtensionIndex__compare_res_by_title; break;
		case SORT_CE_BY_AUTHOR: criterion = ExtensionIndex__compare_res_by_author; break;
		case SORT_CE_BY_LOCATION: criterion = ExtensionIndex__compare_res_by_location; break;
		case SORT_CE_BY_USAGE: criterion = ExtensionIndex__compare_res_by_title; break;
		default: internal_error("no such sorting criterion");
	}
	qsort(sorted_census_results, (size_t) no_entries_in_set, sizeof(inbuild_search_result *),
		criterion);

}
#line 161 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	
{
#line 258 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__begin_html_table(OUT, TL_IS_5951, TRUE, 0, 0, 2, 0, 0);
	
{
#line 284 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	switch (d) {
		case SORT_CE_BY_TITLE:
		case SORT_CE_BY_USAGE:
			
{
#line 318 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__first_html_column_coloured(OUT, 0, TL_IS_5957, 4);
	HTML__begin_span(OUT, TL_IS_5958);
	WRITE("&nbsp;");

}
#line 287 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
			WRITE("Extensions in alphabetical order");
			
{
#line 323 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 289 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
			break;
		case SORT_CE_BY_LOCATION:
			
{
#line 318 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__first_html_column_coloured(OUT, 0, TL_IS_5957, 4);
	HTML__begin_span(OUT, TL_IS_5958);
	WRITE("&nbsp;");

}
#line 292 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
			WRITE("Extensions grouped by location");
			
{
#line 323 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 294 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
			break;
	}

}
#line 259 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	int stripe = 0;
	TEMPORARY_TEXT(current_author_name)
	for (int i=0; i<no_entries_in_set; i++) {
		inbuild_search_result *res = sorted_census_results[i];
		
{
#line 299 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	if ((d == SORT_CE_BY_AUTHOR) &&
		(Str__ne(current_author_name, res->copy->edition->work->author_name))) {
		Str__copy(current_author_name, res->copy->edition->work->author_name);
		
{
#line 318 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__first_html_column_coloured(OUT, 0, TL_IS_5957, 4);
	HTML__begin_span(OUT, TL_IS_5958);
	WRITE("&nbsp;");

}
#line 302 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		
{
#line 329 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	WRITE("%S", res->copy->edition->work->raw_author_name);

}
#line 303 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		
{
#line 323 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 304 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		stripe = 0;
	}

}
#line 264 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		stripe = 1 - stripe;
		if (stripe == 0)
			HTML__first_html_column_coloured(OUT, 0, TL_IS_5952, 0);
		else
			HTML__first_html_column_coloured(OUT, 0, TL_IS_5953, 0);
		
{
#line 332 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	
{
#line 341 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	inform_extension *E = Extensions__from_copy(res->copy);

	HTML__begin_span(OUT, TL_IS_5959);
	if (LinkedLists__len(res->copy->errors_reading_source_text) == 0) {
		source_location sl = Extensions__top_line_location(E);
		if (sl.file_of_origin) {
			ExtensionIndex__add_to_key(key_list, REVEAL_SYMBOL, TL_IS_5960);
			SourceLinks__link(OUT, sl, FALSE);
			WRITE(" ");
		}
	}

	TEMPORARY_TEXT(link)
	TEMPORARY_TEXT(URL)
	filename *F = ExtensionWebsite__page_filename(proj, res->copy->edition, -1);
	if (TextFiles__exists(F)) {
		WRITE_TO(URL, "%f", ExtensionWebsite__page_filename_relative_to_materials(res->copy->edition, -1));
		WRITE_TO(link, "href='inform:/");
		Works__escape_apostrophes(link, URL);
		WRITE_TO(link, "' style=\"text-decoration: none\"");
	}

	if (Str__len(link) > 0) {
		HTML_OPEN_WITH("a", "%S class=\"registrycontentslink\"", link);
	}
	if (d != SORT_CE_BY_AUTHOR) {
		WRITE("%S", res->copy->edition->work->raw_title);
		if (Nests__get_tag(res->nest) != INTERNAL_NEST_TAG)
			WRITE(" by %S", res->copy->edition->work->raw_author_name);
	} else {
		WRITE("%S", res->copy->edition->work->raw_title);
	}
	if (Str__len(link) > 0) {
		HTML_CLOSE("a");
	}
	HTML__end_span(OUT);

	if (Str__len(link) > 0) {
		WRITE(" ");
		HTML_OPEN_WITH("a", "%S", link);
		HTML_TAG_WITH("img", "%s", HELP_SYMBOL);
		ExtensionIndex__add_to_key(key_list, HELP_SYMBOL, TL_IS_5961);
		HTML_CLOSE("a");
	}

	parse_node *at = Extensions__get_inclusion_sentence(E);
	if (at) {
		wording W = Node__get_text(at);
		source_location sl = Lexer__word_location(Wordings__first_wn(W));
		if (sl.file_of_origin) {
			WRITE(" ");
			HTML_OPEN("em");
			WRITE("&mdash; included here: ");
			HTML_CLOSE("em");
			WRITE(" ");
			SourceLinks__link(OUT, sl, TRUE);
			ExtensionIndex__add_to_key(key_list, REVEAL_SYMBOL,
				TL_IS_5962);
		}
	}

	if (LinkedLists__len(res->copy->errors_reading_source_text) > 0) {
		WRITE(" ");
		HTML_TAG_WITH("img", "%s", PROBLEM_SYMBOL);
		ExtensionIndex__add_to_key(key_list, PROBLEM_SYMBOL, TL_IS_5963);
	} else {
		if (usage_state == FALSE) {
			WRITE(" ");
			TEMPORARY_TEXT(inclusion_text)
			WRITE_TO(inclusion_text, "Include %X.\n\n\n", res->copy->edition->work);
			PasteButtons__paste_text_new_style(OUT, inclusion_text);
			DISCARD_TEXT(inclusion_text)
			ExtensionIndex__add_to_key(key_list, PASTE_SYMBOL,
				TL_IS_5964);
			if (Nests__get_tag(res->nest) == MATERIALS_NEST_TAG) {
				WRITE(" ");
				ExtensionInstaller__uninstall_button(OUT, proj, res->copy);
				ExtensionIndex__add_to_key(key_list, UNINSTALL_SYMBOL, TL_IS_5965);
				WRITE("&nbsp;");
			}
		} else {
			if (Nests__get_tag(res->nest) == EXTERNAL_NEST_TAG) {
				WRITE(" ");
				ExtensionInstaller__install_button(OUT, proj, res->copy);
				WRITE("&nbsp;");
				ExtensionIndex__add_to_key(key_list, INSTALL_SYMBOL, TL_IS_5966);
			}
		}
		if (res->copy->location_if_file) {
			if (Nests__get_tag(res->nest) == MATERIALS_NEST_TAG) {
				WRITE(" ");
				ExtensionInstaller__modernise_button(OUT, proj, res->copy);
				WRITE("&nbsp;");
				ExtensionIndex__add_to_key(key_list, MODERNISE_SYMBOL,
					TL_IS_5967);
			}
		}
	}
	DISCARD_TEXT(link)
	DISCARD_TEXT(URL)

}
#line 332 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__next_html_column_nw(OUT, 0);
	
{
#line 443 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__begin_span(OUT, TL_IS_5968);
	if (VersionNumbers__is_null(res->copy->edition->version) == FALSE)
		WRITE("v&nbsp;%v", &(res->copy->edition->version));
	else
		WRITE("--");
	HTML__end_span(OUT);

}
#line 334 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__next_html_column_nw(OUT, 0);
	
{
#line 451 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	char *opener = NULL;
	if (Nests__get_tag(res->nest) == INTERNAL_NEST_TAG) {
		opener = BUILT_IN_SYMBOL;
		ExtensionIndex__add_to_key(key_list, BUILT_IN_SYMBOL, TL_IS_5969);
	} else if (Nests__get_tag(res->nest) == MATERIALS_NEST_TAG) {
		opener = PROJECT_SPECIFIC_SYMBOL;
		ExtensionIndex__add_to_key(key_list, PROJECT_SPECIFIC_SYMBOL, TL_IS_5970);
	} else {
		opener = LEGACY_AREA_SYMBOL;
		ExtensionIndex__add_to_key(key_list, LEGACY_AREA_SYMBOL,
			TL_IS_5971);
	}
	if (Nests__get_tag(res->nest) == INTERNAL_NEST_TAG)
		HTML_TAG_WITH("img", "%s", opener)
	else {
		#ifdef INDEX_MODULE
		pathname *area = ExtensionManager__path_within_nest(res->nest);
		PasteButtons__open_file(OUT, area,
			res->copy->edition->work->raw_author_name, opener);
		#endif
	}

}
#line 336 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__next_html_column_w(OUT, 0);
	
{
#line 474 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__begin_span(OUT, TL_IS_5972);
	if (d == SORT_CE_BY_LOCATION) {
		if (Nests__get_tag(res->nest) == INTERNAL_NEST_TAG)
			WRITE("Built in to Inform");
		else if (Nests__get_tag(res->nest) == EXTERNAL_NEST_TAG)
			WRITE("Uninstalled");
		else
			WRITE("Installed in this project");
	} else {
		text_stream *R = Extensions__get_rubric(Extensions__from_copy(res->copy));
		if (Str__len(R) > 0) WRITE("%S", R); else WRITE("--");
	}
	HTML__end_span(OUT);

}
#line 338 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;

}
#line 270 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		HTML__end_html_row(OUT);
		if (stripe == 0)
			ExtensionIndex__first_html_column_wrapping(OUT, 0, TL_IS_5954, 4, 48, 4);
		else
			ExtensionIndex__first_html_column_wrapping(OUT, 0, TL_IS_5955, 4, 48, 4);
		
{
#line 489 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__begin_span(OUT, TL_IS_5973);
	text_stream *R = Extensions__get_rubric(Extensions__from_copy(res->copy));
	if (Str__len(R) > 0) InformFlavouredMarkdown__render_text(OUT, R);
	compatibility_specification *C = res->copy->edition->compatibility;
	if (Str__len(C->parsed_from) > 0) {
		if (Str__len(R) > 0) WRITE(" ");
		HTML_OPEN("b");
		TEMPORARY_TEXT(proviso)
		WRITE_TO(proviso, "%S", C->parsed_from);
		if ((Str__get_first_char(proviso) == '(') &&
			(Str__get_last_char(proviso) == ')')) {
			Str__delete_first_character(proviso);
			Str__delete_last_character(proviso);
		}
		InformFlavouredMarkdown__render_text(OUT, proviso);
		DISCARD_TEXT(proviso)
		HTML_CLOSE("b");
	}

	HTML__end_span(OUT);

}
#line 276 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		HTML__end_html_row(OUT);
	}
	DISCARD_TEXT(current_author_name)
	
{
#line 309 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	
{
#line 318 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__first_html_column_coloured(OUT, 0, TL_IS_5957, 4);
	HTML__begin_span(OUT, TL_IS_5958);
	WRITE("&nbsp;");

}
#line 309 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__begin_span(OUT, TL_IS_5956);
	WRITE("%d extension%s in total", no_entries_in_set, (no_entries_in_set == 1)?"":"s");
	HTML__end_span(OUT);
	
{
#line 323 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 313 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;

}
#line 280 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	HTML__end_html_table(OUT);

}
#line 162 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	
{
#line 169 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	if (LinkedLists__len(key_list) > 0)
		ExtensionIndex__render_key(OUT, key_list);

}
#line 163 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	
{
#line 176 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	int no_census_errors = 0;
	for (int i=0; i<no_entries_in_set; i++) {
		inbuild_search_result *res = sorted_census_results[i];
		no_census_errors +=
			LinkedLists__len(res->copy->errors_reading_source_text);
	}
	if (no_census_errors > 0) {
		
{
#line 208 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
	HTML_TAG("hr");
	HTML_OPEN("p");
	HTML_TAG_WITH("img", "border=0 align=\"left\" src=inform:/doc_images/census_problem.png");
	WRITE("<b>Warning</b>. Inform checks the folder of user-installed extensions "
		"each time it translates the source text, in order to keep this directory "
		"page up to date. Each file must be a properly labelled extension (with "
		"its titling line correctly identifying itself), and must be in the right "
		"place - e.g. 'Marbles by Daphne Quilt' must have the filename 'Marbles.i7x' "
		"(or just 'Marbles' with no file extension) and be stored in the folder "
		"'Daphne Quilt'. The title should be at most %d characters long; the "
		"author name, %d. At the last check, these rules were not being followed:",
			MAX_EXTENSION_TITLE_LENGTH, MAX_EXTENSION_AUTHOR_LENGTH);
	HTML_CLOSE("p");

}
#line 183 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
		for (int i=0; i<no_entries_in_set; i++) {
			inbuild_search_result *res = sorted_census_results[i];
			if (LinkedLists__len(res->copy->errors_reading_source_text) > 0) {
				copy_error *CE;
				LOOP_OVER_LINKED_LIST(CE, copy_error,
					res->copy->errors_reading_source_text) {
					#ifdef INDEX_MODULE
					HTML__open_indented_p(OUT, 2, "hanging");
					#endif
					#ifndef INDEX_MODULE
					HTML_OPEN("p");
					#endif
					WRITE("<b>%X</b> - ", res->copy->edition->work);
					CopyErrors__write(OUT, CE);
					HTML_CLOSE("p");
				}
			}
		}
	}

}
#line 164 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	Memory__I7_array_free(sorted_census_results, RESULTS_SORTING_MREASON,
		no_entries, sizeof(inbuild_search_result *));

}
#line 84 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	}

}
#line 26 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
;
	InformPages__footer(OUT);
	STREAM_CLOSE(OUT);
}

#line 513 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
void ExtensionIndex__first_html_column_wrapping(OUTPUT_STREAM, int width, text_stream *classname,
	int cs, int left_padding, int bottom_padding) {
	if (Str__len(classname) > 0)
		HTML_OPEN_WITH("tr", "class=\"%S\"", classname)
	else
		HTML_OPEN("tr");
	TEMPORARY_TEXT(col)
	WRITE_TO(col, "align=\"left\" valign=\"top\"");
	if (width > 0) WRITE_TO(col, " width=\"%d\"", width);
	if (cs > 0) WRITE_TO(col, " colspan=\"%d\"", cs);
	if ((left_padding > 0) || (bottom_padding > 0)) {
		WRITE_TO(col, " style=\"");
		if (left_padding > 0) WRITE_TO(col, "padding-left: %dpx;", left_padding);
		if (bottom_padding > 0) WRITE_TO(col, "padding-bottom: %dpx;", bottom_padding);
		WRITE_TO(col, "\"");
	}
	HTML_OPEN_WITH("td", "%S", col);
	DISCARD_TEXT(col)
}

#line 555 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
void ExtensionIndex__add_to_key(linked_list *L, char *URL, text_stream *gloss) {
	TEMPORARY_TEXT(as_text)
	WRITE_TO(as_text, "%s", URL);
	int found = FALSE;
	extensions_key_item *eki;
	LOOP_OVER_LINKED_LIST(eki, extensions_key_item, L)
		if (Str__eq(eki->image_URL, as_text))
			found = TRUE;
	if (found == FALSE) {
		eki = CREATE(extensions_key_item);
		eki->image_URL = Str__duplicate(as_text);
		eki->gloss = Str__duplicate(gloss);
		eki->displayed = FALSE;
		eki->ideograph = Str__new();
		text_stream *OUT = eki->ideograph;
		if (Str__eq(as_text, TL_IS_5974)) {
			HTML_OPEN_WITH("span", "class=\"deadactionbutton\"");
			PasteButtons__paste_ideograph(OUT);
			HTML_CLOSE("span");
		}
		if (Str__eq(as_text, TL_IS_5975))  {
			HTML_OPEN_WITH("span", "class=\"deadactionbutton\"");
			ExtensionInstaller__install_icon(OUT);
			HTML_CLOSE("span");
		}
		if (Str__eq(as_text, TL_IS_5976)) {
			HTML_OPEN_WITH("span", "class=\"deadactionbutton\"");
			ExtensionInstaller__uninstall_icon(OUT);
			HTML_CLOSE("span");
		}
		if (Str__eq(as_text, TL_IS_5977)) {
			HTML_OPEN_WITH("span", "class=\"deadactionbutton\"");
			ExtensionInstaller__modernise_icon(OUT);
			HTML_CLOSE("span");
		}
		ADD_TO_LINKED_LIST(eki, extensions_key_item, L);
	}
	DISCARD_TEXT(as_text)
}

#line 595 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
void ExtensionIndex__render_key(OUTPUT_STREAM, linked_list *L) {
	HTML_OPEN("p");
	WRITE("Key: ");
	char *sequence[] = {
		PROJECT_SPECIFIC_SYMBOL, BUILT_IN_SYMBOL, LEGACY_AREA_SYMBOL,
		HELP_SYMBOL, REVEAL_SYMBOL, PASTE_SYMBOL, PROBLEM_SYMBOL,
		NULL };
	for (int i=0; sequence[i] != NULL; i++) {
		TEMPORARY_TEXT(as_text)
		WRITE_TO(as_text, "%s", sequence[i]);
		extensions_key_item *eki;
		LOOP_OVER_LINKED_LIST(eki, extensions_key_item, L) {
			if (Str__eq(eki->image_URL, as_text)) {
				ExtensionIndex__render_icon(OUT, eki);
				WRITE("&nbsp;%S &nbsp;&nbsp;", eki->gloss);
				eki->displayed = TRUE;
			}
		}
		DISCARD_TEXT(as_text)
	}
	extensions_key_item *eki;
	LOOP_OVER_LINKED_LIST(eki, extensions_key_item, L) {
		if (eki->displayed == FALSE) {
			ExtensionIndex__render_icon(OUT, eki);
			WRITE("&nbsp;%S &nbsp;&nbsp;", eki->gloss);
			eki->displayed = TRUE;
		}
	}
	HTML_CLOSE("p");
}

#line 626 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
void ExtensionIndex__render_icon(OUTPUT_STREAM, extensions_key_item *eki) {
	if (Str__len(eki->ideograph) > 0) {
		WRITE("%S", eki->ideograph);
	} else {
		HTML_TAG_WITH("img", "%S", eki->image_URL);
	}
}

#line 637 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
void ExtensionIndex__find_used_extensions(inform_project *proj,
	linked_list *U, linked_list *R) {
	build_vertex *V = Copies__construct_project_graph(proj->as_copy);
	ExtensionIndex__find_used_extensions_r(V, Graphs__get_unique_graph_scan_count(), U, R);
}

#line 643 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
void ExtensionIndex__find_used_extensions_r(build_vertex *V, int scan_count,
	linked_list *U, linked_list *R) {
	if (V->type == COPY_VERTEX) {
		inbuild_copy *C = V->as_copy;
		if ((C->edition->work->genre == extension_genre) ||
			(C->edition->work->genre == extension_bundle_genre)) {
			if (C->last_scanned != scan_count) {
				ADD_TO_LINKED_LIST(C, inbuild_copy, U);
				C->last_scanned = scan_count;
			}
		}
	}
	if (V->type == REQUIREMENT_VERTEX) {
		if ((V->as_requirement->work->genre == extension_genre) ||
			(V->as_requirement->work->genre == extension_bundle_genre)) {
			ADD_TO_LINKED_LIST(V->as_requirement, inbuild_requirement, R);
		}
	}
	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
		ExtensionIndex__find_used_extensions_r(W, scan_count, U, R);
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
		ExtensionIndex__find_used_extensions_r(W, scan_count, U, R);
}

#line 673 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
int ExtensionIndex__compare_res_by_title(const void *res1, const void *res2) {
	inbuild_search_result *e1 = *((inbuild_search_result **) res1);
	inbuild_search_result *e2 = *((inbuild_search_result **) res2);
	inform_extension *E1 = Extensions__from_copy(e1->copy);
	inform_extension *E2 = Extensions__from_copy(e2->copy);
	return Extensions__compare_by_title(E2, E1);
}

#line 681 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
int ExtensionIndex__compare_res_by_author(const void *res1, const void *res2) {
	inbuild_search_result *e1 = *((inbuild_search_result **) res1);
	inbuild_search_result *e2 = *((inbuild_search_result **) res2);
	inform_extension *E1 = Extensions__from_copy(e1->copy);
	inform_extension *E2 = Extensions__from_copy(e2->copy);
	return Extensions__compare_by_author(E2, E1);
}

#line 689 "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w"
int ExtensionIndex__compare_res_by_location(const void *res1, const void *res2) {
	inbuild_search_result *e1 = *((inbuild_search_result **) res1);
	inbuild_search_result *e2 = *((inbuild_search_result **) res2);
	int d = Nests__get_tag(e1->nest) - Nests__get_tag(e2->nest);
	if (d != 0) return d;
	return ExtensionIndex__compare_res_by_title(res1, res2);
}

#line 10 "inbuild/supervisor-module/Chapter 7/The Installer.w"
filename *inbuild_report_HTML = NULL;

#line 12 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__set_filename(filename *F) {
	inbuild_report_HTML = F;
}

#line 16 "inbuild/supervisor-module/Chapter 7/The Installer.w"
text_stream inbuild_report_file_struct; 
text_stream *inbuild_report_file = NULL; 

#line 19 "inbuild/supervisor-module/Chapter 7/The Installer.w"
text_stream *ExtensionInstaller__begin(text_stream *title, text_stream *subtitle) {
	if (inbuild_report_HTML == NULL) return NULL;
	inbuild_report_file = &inbuild_report_file_struct;
	if (STREAM_OPEN_TO_FILE(inbuild_report_file, inbuild_report_HTML, UTF8_ENC) == FALSE)
		Errors__fatal("can't open report file");

	text_stream *OUT = inbuild_report_file;
	InformPages__header(OUT, title, JAVASCRIPT_FOR_STANDARD_PAGES_IRES, NULL);
	ExtensionWebsite__add_home_breadcrumb(NULL);
	ExtensionWebsite__add_breadcrumb(title, NULL);
	ExtensionWebsite__titling_and_navigation(OUT, subtitle);
	return OUT;
}

#line 33 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__end(void) {
	if (inbuild_report_file) {
		text_stream *OUT = inbuild_report_file;
		HTML_TAG("hr");
		InformPages__footer(OUT);
	}
	inbuild_report_file = NULL;
}

#line 50 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__install(inbuild_copy *C, int confirmed, pathname *to_tool, int meth) {
	inform_project *project = Supervisor__project_set_at_command_line();
	if (project == NULL) Errors__fatal("-project not set at command line");
	TEMPORARY_TEXT(pname)
	WRITE_TO(pname, "'%S'", project->as_copy->edition->work->title);
	text_stream *OUT = NULL;
	if ((C->edition->work->genre == extension_genre) ||
		(C->edition->work->genre == extension_bundle_genre)) {
		int N = LinkedLists__len(C->errors_reading_source_text);
		if (N > 0) 
{
#line 98 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	TEMPORARY_TEXT(desc)
	WRITE_TO(desc, "This may be: ");
	Editions__inspect(desc, C->edition);
	OUT = ExtensionInstaller__begin(TL_IS_5980, desc);

}
#line 59 "inbuild/supervisor-module/Chapter 7/The Installer.w"

		else 
{
#line 84 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	TEMPORARY_TEXT(desc)
	TEMPORARY_TEXT(version)
	Works__write(desc, C->edition->work);
	semantic_version_number V = C->edition->version;
	if (VersionNumbers__is_null(V)) {
		WRITE_TO(version, "An extension");
	} else {
		WRITE_TO(version, "Version %v of an extension", &V);
	}
	OUT = ExtensionInstaller__begin(desc, version);
	DISCARD_TEXT(desc)
	DISCARD_TEXT(version)

}
#line 60 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
		if (OUT) {
			Copies__get_source_text(project->as_copy, TL_IS_5978);
			build_vertex *V = Copies__construct_project_graph(project->as_copy);
			if (confirmed) 
{
#line 337 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	build_methodology *BM = BuildMethodology__new(Pathnames__up(to_tool), TRUE, meth);
	int no_trashed = 0;
	TEMPORARY_TEXT(trash_report)
	
{
#line 395 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	linked_list *L = NEW_LINKED_LIST(inbuild_search_result);
	
{
#line 214 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	inbuild_requirement *req = Requirements__anything_of_genre(extension_bundle_genre);
	linked_list *search_list = NEW_LINKED_LIST(inbuild_nest);
	ADD_TO_LINKED_LIST(Projects__materials_nest(project), inbuild_nest, search_list);
	Nests__search_for(req, search_list, L);

}
#line 396 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	inbuild_search_result *search_result;
	LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, L)
		if ((Works__cmp(C->edition->work, search_result->copy->edition->work) == 0) &&
			(VersionNumbers__cmp(C->edition->version, search_result->copy->edition->version) == 0))
			no_trashed += ExtensionInstaller__trash(trash_report, project, search_result->copy, BM);

}
#line 340 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	
{
#line 404 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	if (Copies__copy_to(C, Projects__materials_nest(project), TRUE, BM) == 0) {
		HTML_OPEN("p");
		WRITE("This extension has now been installed in the materials folder for %S, as:", pname);
		HTML_CLOSE("p");
		HTML_OPEN("ul");
		HTML_OPEN("li");
		HTML_OPEN("p");
		if (C->edition->work->genre == extension_bundle_genre) {
			pathname *P = ExtensionBundleManager__pathname_in_nest(Projects__materials_nest(project), C->edition);
			WRITE("the folder ");
			HTML_OPEN("b");
			Pathnames__to_text_relative(OUT, Pathnames__up(Projects__materials_path(project)), P);
			HTML_CLOSE("b");
		} else {
			filename *F = ExtensionManager__filename_in_nest(Projects__materials_nest(project), C->edition);
			WRITE("the file ");
			HTML_OPEN("b");
			Filenames__to_text_relative(OUT, F, Pathnames__up(Projects__materials_path(project)));
			HTML_CLOSE("b");
		}
		HTML_CLOSE("li");
		HTML_CLOSE("ul");
	} else {
		HTML_OPEN("p");
		WRITE("A file-system error occurred when this was installed in the materials folder for %S, as:", pname);
		HTML_CLOSE("p");
		HTML_OPEN("ul");
		HTML_OPEN("li");
		HTML_OPEN("p");
		if (C->edition->work->genre == extension_bundle_genre) {
			pathname *P = ExtensionBundleManager__pathname_in_nest(Projects__materials_nest(project), C->edition);
			WRITE("the folder ");
			HTML_OPEN("b");
			Pathnames__to_text_relative(OUT, Pathnames__up(Projects__materials_path(project)), P);
			HTML_CLOSE("b");
		} else {
			filename *F = ExtensionManager__filename_in_nest(Projects__materials_nest(project), C->edition);
			WRITE("the file ");
			HTML_OPEN("b");
			Filenames__to_text_relative(OUT, F, Pathnames__up(Projects__materials_path(project)));
			HTML_CLOSE("b");
		}
		HTML_CLOSE("li");
		HTML_CLOSE("ul");
	}

}
#line 341 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	if (Str__len(trash_report) > 0) {
		HTML_OPEN("p");
		WRITE("Since an extension with the same title, author name and version number "
			"was already installed in this project, some tidying-up was needed:");
		HTML_CLOSE("p");
		HTML_OPEN("ul");
		WRITE("%S", trash_report);
		HTML_CLOSE("ul");
	}
	HTML_TAG("hr");
	DISCARD_TEXT(trash_report)

	ExtensionWebsite__update(project);

	linked_list *L = NEW_LINKED_LIST(inbuild_search_result);
	
{
#line 165 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	int rc = 0, bic = 0, ic = 0;
	ExtensionInstaller__show_extensions(OUT, V, Graphs__get_unique_graph_scan_count(),
		FALSE, &bic, FALSE, &ic, FALSE, &rc);
	if (ic > 0) {
		HTML_OPEN("p");
		WRITE("The project %S uses the following extensions (on the ", pname);
		WRITE("basis of what it Includes, and what they in turn Include), which it has installed:");
		HTML_CLOSE("p");
		HTML_OPEN("ul");
		ExtensionInstaller__show_extensions(OUT, V, Graphs__get_unique_graph_scan_count(),
			FALSE, &bic, TRUE, &ic, FALSE, &rc);
		HTML_CLOSE("ul");
		if (bic > 0) {
			HTML_OPEN("p");
			WRITE("not counting extensions built into Inform which do not need to be installed (");
			bic = 0;
			ExtensionInstaller__show_extensions(OUT, V, Graphs__get_unique_graph_scan_count(),
				TRUE, &bic, FALSE, &ic, FALSE, &rc);
			WRITE(").");
			HTML_OPEN("p");
		}
	} else if (bic > 0) {
		HTML_OPEN("p");
		WRITE("Installing extensions is not the same thing as actually using them. "
			"The project %S uses only extensions ", pname);
		WRITE("built into Inform which do not need to be installed (");
		bic = 0;
		ExtensionInstaller__show_extensions(OUT, V, Graphs__get_unique_graph_scan_count(),
			TRUE, &bic, FALSE, &ic, FALSE, &rc);
		WRITE(") and are included automatically.");
		HTML_CLOSE("p");
		HTML_OPEN("p");
		WRITE("Except for those ones, "
		"extensions take effect only if the source contains a sentence like "
		"'Include EXTENSION TITLE by EXTENSION AUTHOR.' At present, the source "
		"doesn't contain any sentences like that.");
		HTML_CLOSE("p");
	}
	if (rc > 0) {
		HTML_OPEN("p");
		WRITE("The project asks to Include the following, not yet installed:");
		HTML_CLOSE("p");
		HTML_OPEN("ul");
		ExtensionInstaller__show_extensions(OUT, V, Graphs__get_unique_graph_scan_count(),
			FALSE, &bic, FALSE, &ic, TRUE, &rc);
		HTML_CLOSE("ul");
	}

}
#line 357 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	
{
#line 214 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	inbuild_requirement *req = Requirements__anything_of_genre(extension_bundle_genre);
	linked_list *search_list = NEW_LINKED_LIST(inbuild_nest);
	ADD_TO_LINKED_LIST(Projects__materials_nest(project), inbuild_nest, search_list);
	Nests__search_for(req, search_list, L);

}
#line 358 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	
{
#line 220 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	inbuild_search_result *search_result;
	int unused = 0, broken = 0;
	LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, L) {
		if (LinkedLists__len(search_result->copy->errors_reading_source_text) > 0)
			broken++;
		else if (ExtensionInstaller__seek_extension_in_graph(search_result->copy, V) == FALSE)
			unused++;
	}
	if (unused + broken > 0) {
		if (unused > 0) {
			HTML_OPEN("p");
			WRITE("The following are currently installed for %S, but not (yet) "
				"Included and so not used. (You can click the 'paste' buttons to "
				"paste a suitable Include sentence into the source text.)", pname);
			HTML_CLOSE("p");
			HTML_OPEN("ul");
			LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, L) {
				if (LinkedLists__len(search_result->copy->errors_reading_source_text) == 0) {
					if (ExtensionInstaller__seek_extension_in_graph(search_result->copy, V) == FALSE) {
						HTML_OPEN("li");
						Copies__write_copy(OUT, search_result->copy);
						WRITE("&nbsp;&nbsp;");
						TEMPORARY_TEXT(inclusion_text)
						WRITE_TO(inclusion_text, "Include %X.\n\n\n", search_result->copy->edition->work);
						PasteButtons__paste_text_new_style(OUT, inclusion_text);
						DISCARD_TEXT(inclusion_text)
						WRITE("&nbsp;<i>'Include'</i>");
						HTML_CLOSE("li");
					}
				}
			}
			HTML_CLOSE("ul");
		}
	}

}
#line 359 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	inbuild_search_result *search_result;
	int broken = 0;
	LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, L)
		if (LinkedLists__len(search_result->copy->errors_reading_source_text) > 0)
			broken++;
	if (broken > 0) {
		HTML_TAG("hr");
		HTML_OPEN("p");
		WRITE("Although installed, the following have errors and will not work. "
			"They may need to be repaired, or may simply not be extensions at all:");
		HTML_CLOSE("p");
		HTML_OPEN("ul");
		LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, L) {
			if (LinkedLists__len(search_result->copy->errors_reading_source_text) > 0) {
				HTML_OPEN("li");
				Copies__write_copy(OUT, search_result->copy);
				if (search_result->copy->location_if_file) {
					HTML_TAG("br");
					WRITE("at ");
					Filenames__to_text_relative(OUT, search_result->copy->location_if_file,
						Pathnames__up(Projects__materials_path(project)));
				} else if (search_result->copy->location_if_path) {
					HTML_TAG("br");
					WRITE("at ");
					Pathnames__to_text_relative(OUT, Pathnames__up(Projects__materials_path(project)),
						search_result->copy->location_if_path);
				}
				Copies__list_attached_errors_to_HTML(OUT, search_result->copy);
				HTML_CLOSE("li");
			}
		}
		HTML_CLOSE("ul");
	}

}
#line 64 "inbuild/supervisor-module/Chapter 7/The Installer.w"

			else 
{
#line 104 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	if (N > 0) 
{
#line 119 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	HTML_OPEN("p");
	WRITE("This extension is broken, and needs repair before it can be used. ");
	WRITE("Specifically:");
	HTML_CLOSE("p");
	Copies__list_attached_errors_to_HTML(OUT, C);
	text_stream *rubric = Extensions__get_rubric(Extensions__from_copy(C));
	if (Str__len(rubric) > 0) {
		WRITE("The extension says this about itself:");
		HTML_CLOSE("p");
		HTML_OPEN("blockquote");
		WRITE("%S", rubric);
		HTML_CLOSE("blockquote");
	}

}
#line 104 "inbuild/supervisor-module/Chapter 7/The Installer.w"

	else 
{
#line 134 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	HTML_OPEN("p");
	WRITE("This looks like a valid extension");
	text_stream *rubric = Extensions__get_rubric(Extensions__from_copy(C));
	if (Str__len(rubric) > 0) {
		WRITE(", and says this about itself:");
		HTML_CLOSE("p");
		HTML_OPEN("blockquote");
		WRITE("%S", rubric);
		HTML_CLOSE("blockquote");
	} else {
		WRITE(", but does not say what it is for.");
		HTML_CLOSE("p");
	}
	
{
#line 266 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	ExtensionWebsite__document_extension(Extensions__from_copy(C), project);
	HTML_OPEN("p");
	WRITE("Documentation about %S ", C->edition->work->title);
	TEMPORARY_TEXT(link)
	TEMPORARY_TEXT(URL)
	WRITE_TO(URL, "%f", ExtensionWebsite__page_filename(project, C->edition, 0));
	WRITE_TO(link, "href='");
	Works__escape_apostrophes(link, URL);
	WRITE_TO(link, "' style=\"text-decoration: none\"");
	HTML_OPEN_WITH("a", "%S", link);
	DISCARD_TEXT(link)
	WRITE("can be read here.");
	HTML_CLOSE("a");
	HTML_CLOSE("p");

}
#line 147 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;

}
#line 105 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	HTML_TAG("hr");
	
{
#line 150 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	HTML_OPEN("p");
	WRITE("Extensions are additional Inform features, often contributed by Inform "
		"authors from around the world. Authors download them as needed. Each "
		"project wanting to use an extension must install it into the 'Extensions' "
		"subfolder of its '.materials' folder. Authors are free to do that by hand, but "
		"this installer is more convenient. For more on extensions, see: ");
	DocReferences__link(OUT, TL_IS_5981);
	HTML_CLOSE("p");
	HTML_OPEN("p");
	WRITE("The '.materials' folder for %S is here: ", pname);
	pathname *area = Projects__materials_path(project);
	PasteButtons__open_file(OUT, area, NULL, "border=\"0\" src=\"inform:/doc_images/folder.png\"");
	HTML_CLOSE("p");

}
#line 107 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;

	linked_list *L = NEW_LINKED_LIST(inbuild_search_result);
	int same = 0, earlier = 0, later = 0;
	
{
#line 214 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	inbuild_requirement *req = Requirements__anything_of_genre(extension_bundle_genre);
	linked_list *search_list = NEW_LINKED_LIST(inbuild_nest);
	ADD_TO_LINKED_LIST(Projects__materials_nest(project), inbuild_nest, search_list);
	Nests__search_for(req, search_list, L);

}
#line 111 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	
{
#line 256 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	inbuild_search_result *search_result;
	LOOP_OVER_LINKED_LIST(search_result, inbuild_search_result, L)
		if (Works__cmp(C->edition->work, search_result->copy->edition->work) == 0) {
			int c = VersionNumbers__cmp(C->edition->version, search_result->copy->edition->version);
			if (c == 0) same++;
			else if (c > 0) earlier++;
			else if (c < 0) later++;
		}

}
#line 112 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;

	HTML_TAG("hr");
	
{
#line 282 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	HTML_OPEN("p");
	WRITE("So, then, click the button below to install %S to the Materials folder of %S. ",
		C->edition->work->title, pname);
	WRITE("If you prefer not to, simply do something else: nothing needs to be cancelled.");
	HTML_CLOSE("p");

}
#line 115 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	
{
#line 289 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	if (same > 0) {
		HTML_OPEN("p");
		WRITE("<b>Note</b>. The same version of this same extension seems to be installed already. ");
		WRITE("You can go ahead and install, but if you do the old copy will be removed.");
		HTML_CLOSE("p");
		HTML_OPEN_WITH("a", "href='javascript:project().confirmAction()'");
		HTML_OPEN_WITH("button", "class=\"dangerousbutton\"");
		WRITE("Replace %S in %S with this new copy", C->edition->work->title, pname);
		HTML_CLOSE("button");
		HTML_CLOSE("a");
	} else if (earlier > 0) {
		HTML_OPEN("p");
		WRITE("<b>Note</b>. An earlier version of this same extension seems to be installed already. ");
		WRITE("You can go ahead and install, and this new one will take precedence over the old ");
		WRITE("one, but it won't be thrown away. (You can remove it by hand if you want it gone.)");
		HTML_CLOSE("p");
		HTML_OPEN_WITH("a", "href='javascript:project().confirmAction()'");
		HTML_OPEN_WITH("button", "class=\"dangerousbutton\"");
		WRITE("Install this later copy of %S to %S", C->edition->work->title, pname);
		HTML_CLOSE("button");
		HTML_CLOSE("a");
	} else if (later > 0) {
		HTML_OPEN("p");
		WRITE("<b>Note</b>. A later version of this same extension seems to be installed already. ");
		WRITE("You can go ahead and install, but this new one is unlikely to change anything ");
		WRITE("because Inform will normally prefer to use the later version, which is already ");
		WRITE("there. (You can remove it by hand if you want it gone.)");
		HTML_CLOSE("p");
		HTML_OPEN_WITH("a", "href='javascript:project().confirmAction()'");
		HTML_OPEN_WITH("button", "class=\"dangerousbutton\"");
		WRITE("Install this earlier copy of %S to %S", C->edition->work->title, pname);
		HTML_CLOSE("button");
		HTML_CLOSE("a");
	} else if (N > 0) {
		HTML_OPEN_WITH("a", "href='javascript:project().confirmAction()'");
		HTML_OPEN_WITH("button", "class=\"dangerousbutton\"");
		WRITE("Install this anyway");
		HTML_CLOSE("button");
		HTML_CLOSE("a");
	} else {
		HTML_OPEN_WITH("a", "href='javascript:project().confirmAction()'");
		HTML_OPEN_WITH("button", "class=\"safebutton\"");
		WRITE("Install %S to %S", C->edition->work->title, pname);
		HTML_CLOSE("button");
		HTML_CLOSE("a");
	}

}
#line 116 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;

}
#line 65 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
		}
	} else {
		
{
#line 77 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	OUT = ExtensionInstaller__begin(TL_IS_5979, Genres__name(C->edition->work->genre));
	HTML_OPEN("p");
	WRITE("Despite its file/directory name, this doesn't seem to be an extension, ");
	WRITE("and it can't be installed or uninstalled.");
	HTML_CLOSE("p");

}
#line 68 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	}
	if (OUT) {
		ExtensionInstaller__end();
	}
	DISCARD_TEXT(pname)
}

#line 454 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__uninstall(inbuild_copy *C, int confirmed, pathname *to_tool, int meth) {
	inform_project *project = Supervisor__project_set_at_command_line();
	if (project == NULL) Errors__fatal("-project not set at command line");
	TEMPORARY_TEXT(pname)
	WRITE_TO(pname, "'%S'", project->as_copy->edition->work->title);
	text_stream *OUT = NULL;
	if ((C->edition->work->genre == extension_genre) ||
		(C->edition->work->genre == extension_bundle_genre)) {
		
{
#line 477 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	TEMPORARY_TEXT(desc)
	TEMPORARY_TEXT(version)
	Works__write(desc, C->edition->work);
	semantic_version_number V = C->edition->version;
	if (VersionNumbers__is_null(V)) {
		WRITE_TO(version, "An extension");
	} else {
		WRITE_TO(version, "Version %v of an extension", &V);
	}
	OUT = ExtensionInstaller__begin(desc, version);
	DISCARD_TEXT(desc)
	DISCARD_TEXT(version)

}
#line 462 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
		if (OUT) {
			if (confirmed) 
{
#line 516 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	build_methodology *BM = BuildMethodology__new(Pathnames__up(to_tool), TRUE, meth);
	TEMPORARY_TEXT(trash_report)
	ExtensionInstaller__trash(trash_report, project, C, BM);
	HTML_OPEN("p");
	WRITE("Uninstalling this extension from the materials folder for %S:", pname);
	HTML_CLOSE("p");
	HTML_OPEN("ul");
	WRITE("%S", trash_report);
	HTML_CLOSE("ul");
	HTML_TAG("hr");
	DISCARD_TEXT(trash_report)
	ExtensionWebsite__update(project);

}
#line 464 "inbuild/supervisor-module/Chapter 7/The Installer.w"

			else 
{
#line 491 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	HTML_OPEN("p");
	WRITE("Click the red button to confirm that you would like to uninstall this "
		"extension from the materials folder for %S: ", pname);
	if (C->edition->work->genre == extension_bundle_genre) {
		pathname *P = ExtensionBundleManager__pathname_in_nest(Projects__materials_nest(project), C->edition);
		WRITE("the folder ");
		HTML_OPEN("b");
		Pathnames__to_text_relative(OUT, Pathnames__up(Projects__materials_path(project)), P);
		HTML_CLOSE("b");
	} else {
		filename *F = ExtensionManager__filename_in_nest(Projects__materials_nest(project), C->edition);
		WRITE("the file ");
		HTML_OPEN("b");
		Filenames__to_text_relative(OUT, F, Pathnames__up(Projects__materials_path(project)));
		HTML_CLOSE("b");
	}
	WRITE(" which is in nest %p", Nests__get_location(C->nest_of_origin));
	HTML_CLOSE("p");
	HTML_OPEN_WITH("a", "href='javascript:project().confirmAction()'");
	HTML_OPEN_WITH("button", "class=\"dangerousbutton\"");
	WRITE("Uninstall %S", C->edition->work->title);
	HTML_CLOSE("button");
	HTML_CLOSE("a");

}
#line 465 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
		}
	} else {
		
{
#line 77 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	OUT = ExtensionInstaller__begin(TL_IS_5979, Genres__name(C->edition->work->genre));
	HTML_OPEN("p");
	WRITE("Despite its file/directory name, this doesn't seem to be an extension, ");
	WRITE("and it can't be installed or uninstalled.");
	HTML_CLOSE("p");

}
#line 468 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
	}
	if (OUT) {
		ExtensionInstaller__end();
	}
	DISCARD_TEXT(pname)
}

#line 532 "inbuild/supervisor-module/Chapter 7/The Installer.w"
int ExtensionInstaller__trash(OUTPUT_STREAM, inform_project *proj, inbuild_copy *C,
	build_methodology *BM) {
	int succeeded = FALSE;
	HTML_OPEN("li");
	pathname *super_trash_folder =
		Pathnames__down(
			Pathnames__down(
				Pathnames__down(
					Projects__materials_path(proj),
					TL_IS_5982),
				TL_IS_5983),
			TL_IS_5984);
	TEMPORARY_TEXT(dateleaf)
	WRITE_TO(dateleaf, "Trashed on %04d-%02d-%02d at %02d%02d", the_present->tm_year+1900,
		the_present->tm_mon, the_present->tm_mday, the_present->tm_hour, the_present->tm_min);
	DISCARD_TEXT(dateleaf)
	pathname *trash_folder = Pathnames__down(super_trash_folder, dateleaf);
	TEMPORARY_TEXT(reported)
	Pathnames__to_text_relative(reported, Pathnames__up(Projects__materials_path(proj)), trash_folder);
	if (C->location_if_file) {
		TEMPORARY_TEXT(leaf)
		int n = 1;
		filename *TF = NULL;
		do {
			Str__clear(leaf);
			Filenames__write_unextended_leafname(leaf, C->location_if_file);
			if (n > 1) WRITE_TO(leaf, " %d", n);
			n++;
			WRITE_TO(leaf, ".i7x");
			TF = Filenames__in(trash_folder, leaf);
		} while (TextFiles__exists(TF));
		DISCARD_TEXT(leaf)
		if (BM->methodology == DRY_RUN_METHODOLOGY) {
			WRITE("This is only a dry run, but I now want to create the directory "
				"%p as a trash folder and move the file %f to become %f. ",
				trash_folder, C->location_if_file, TF);
		} else {
			if ((Pathnames__create_in_file_system(super_trash_folder) == FALSE) ||
				(Pathnames__create_in_file_system(trash_folder) == FALSE)) {
				WRITE("I tried to move the copy installed as '%S' to the trash (%S), "
					"but was unable to create this trash directory, perhaps because "
					"of some file-system problem? ",
					Filenames__get_leafname(C->location_if_file),
					reported);
			} else if (Filenames__move_file(C->location_if_file, TF)) {
				WRITE("I have moved the copy previously installed as '%S' to the "
					"project's trash. (If you need it, you can find it in %S.) ",
					Filenames__get_leafname(C->location_if_file),
					reported);
				C->location_if_file = TF;
				succeeded = TRUE;
			} else {
				WRITE("I tried to move the copy installed as '%S' to the trash (%S), "
					"but was unable to, perhaps because of some file-system problem? ",
					Filenames__get_leafname(C->location_if_file),
					reported);
			}
		}
	} else {
		TEMPORARY_TEXT(leaf)
		int n = 1;
		pathname *TD = NULL;
		do {
			Str__clear(leaf);
			WRITE_TO(leaf, "%S", Pathnames__directory_name(C->location_if_path));
			if (Str__get_at(leaf, Str__len(leaf)-5) == '.')
				Str__truncate(leaf, Str__len(leaf)-5);
			if (n > 1) WRITE_TO(leaf, " %d", n);
			n++;
			WRITE_TO(leaf, ".i7xd");
			TD = Pathnames__down(trash_folder, leaf);
		} while (Directories__exists(TD));
		DISCARD_TEXT(leaf)
		if (BM->methodology == DRY_RUN_METHODOLOGY) {
			WRITE("This is only a dry run, but I now want to create the directory "
				"%p as a trash folder and move the directory %p to become %p. ",
				trash_folder, C->location_if_path, TD);
		} else {
			if ((Pathnames__create_in_file_system(super_trash_folder) == FALSE) ||
				(Pathnames__create_in_file_system(trash_folder) == FALSE)) {
				WRITE("I tried to move the copy installed as '%S' to the trash (%S), "
					"but was unable to create this trash directory, perhaps because "
					"of some file-system problem? ",
					Pathnames__directory_name(C->location_if_path),
					reported);
			} else if (Pathnames__move_directory(C->location_if_path, TD)) {
				WRITE("I have moved the copy previously installed as '%S' to the "
					"project's trash. (If you need it, you can find it in %S.) ",
					Pathnames__directory_name(C->location_if_path),
					reported);
				C->location_if_path = TD;
				succeeded = TRUE;
			} else {
				WRITE("I tried to move the copy installed as '%S' to the trash (%S), "
					"but was unable to, perhaps because of some file-system problem? ",
					Pathnames__directory_name(C->location_if_path),
					reported);
			}
		}
	}
	HTML_CLOSE("li");
	return succeeded;
}

#line 639 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__show_extensions(OUTPUT_STREAM, build_vertex *V, int scan_count,
	int built_in, int *built_in_count, int installed, int *installed_count,
	int required, int *requirements_count) {
	if (V->type == COPY_VERTEX) {
		inbuild_copy *C = V->as_copy;
		if ((C->edition->work->genre == extension_genre) ||
			(C->edition->work->genre == extension_bundle_genre)) {
			if (C->last_scanned != scan_count) {
				if (required == FALSE) {
					C->last_scanned = scan_count;
					if ((C->nest_of_origin) &&
						(Nests__get_tag(C->nest_of_origin) == INTERNAL_NEST_TAG)) {
						(*built_in_count)++;
						if (built_in) {
							if ((*built_in_count) > 1) WRITE(", ");
							WRITE("%S v%v", C->edition->work->title, &(C->edition->version));
						}
					} else {
						(*installed_count)++;
						if (installed) {
							HTML_OPEN("li");
							Copies__write_copy(OUT, C);
							HTML_CLOSE("li");
						}
					}
				}
			}
		}
	}
	if (V->type == REQUIREMENT_VERTEX) {
		if ((V->as_requirement->work->genre == extension_genre) ||
			(V->as_requirement->work->genre == extension_bundle_genre)) {
			(*requirements_count)++;
			if (required) {
				HTML_OPEN("li");
				Works__write(OUT, V->as_requirement->work);
				if (VersionNumberRanges__is_any_range(V->as_requirement->version_range) == FALSE) {
					WRITE(" (need version in range ");
					VersionNumberRanges__write_range(OUT, V->as_requirement->version_range);
					WRITE(")");
				} else {
					WRITE(" (any version will do)");
				}
				HTML_CLOSE("li");
			}
		}
	}
	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
		ExtensionInstaller__show_extensions(OUT, W, scan_count, built_in, built_in_count,
			installed, installed_count, required, requirements_count);
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
		ExtensionInstaller__show_extensions(OUT, W, scan_count, built_in, built_in_count,
			installed, installed_count, required, requirements_count);
}

#line 698 "inbuild/supervisor-module/Chapter 7/The Installer.w"
int ExtensionInstaller__seek_extension_in_graph(inbuild_copy *C, build_vertex *V) {
	if (V->type == COPY_VERTEX) {
		inbuild_copy *VC = V->as_copy;
		if (Editions__cmp(C->edition, VC->edition) == 0)
			return TRUE;
	}
	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
		 if (ExtensionInstaller__seek_extension_in_graph(C, W))
		 	return TRUE;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
		 if (ExtensionInstaller__seek_extension_in_graph(C, W))
		 	return TRUE;
	return FALSE;
}

#line 717 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__install_button(OUTPUT_STREAM, inform_project *proj,
	inbuild_copy *C) {
	TEMPORARY_TEXT(js_path)
	
{
#line 760 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	TEMPORARY_TEXT(path)
	if (C->location_if_file)
		WRITE_TO(path, "%f", C->location_if_file);
	else
		WRITE_TO(path, "%p", C->location_if_path);
	LOOP_THROUGH_TEXT(pos, path) {
		inchar32_t c = Str__get(pos);
		if (c == '\\')
			WRITE_TO(js_path, "\\\\");
		else
			PUT_TO(js_path, c);
	}
	DISCARD_TEXT(path)

}
#line 720 "inbuild/supervisor-module/Chapter 7/The Installer.w"

	HTML_OPEN_WITH("a", "class=\"actionlink\" href='javascript:project().install(\"%S\")'", js_path);
	DISCARD_TEXT(js_path)
	ExtensionInstaller__install_icon(OUT);
	HTML_CLOSE("a");
}

#line 727 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__install_icon(OUTPUT_STREAM) {
	WRITE("<span class=\"actionbutton\">install</span>");
}

#line 731 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__uninstall_button(OUTPUT_STREAM, inform_project *proj,
	inbuild_copy *C) {
	TEMPORARY_TEXT(js_path)
	
{
#line 760 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	TEMPORARY_TEXT(path)
	if (C->location_if_file)
		WRITE_TO(path, "%f", C->location_if_file);
	else
		WRITE_TO(path, "%p", C->location_if_path);
	LOOP_THROUGH_TEXT(pos, path) {
		inchar32_t c = Str__get(pos);
		if (c == '\\')
			WRITE_TO(js_path, "\\\\");
		else
			PUT_TO(js_path, c);
	}
	DISCARD_TEXT(path)

}
#line 734 "inbuild/supervisor-module/Chapter 7/The Installer.w"

	HTML_OPEN_WITH("a", "class=\"actionlink\" href='javascript:project().uninstall(\"%S\")'", js_path);
	DISCARD_TEXT(js_path)
	ExtensionInstaller__uninstall_icon(OUT);
	HTML_CLOSE("a");
}

#line 741 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__uninstall_icon(OUTPUT_STREAM) {
	WRITE("<span class=\"actionbutton\">uninstall</span>");
}

#line 745 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__modernise_button(OUTPUT_STREAM, inform_project *proj,
	inbuild_copy *C) {
	TEMPORARY_TEXT(js_path)
	
{
#line 760 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	TEMPORARY_TEXT(path)
	if (C->location_if_file)
		WRITE_TO(path, "%f", C->location_if_file);
	else
		WRITE_TO(path, "%p", C->location_if_path);
	LOOP_THROUGH_TEXT(pos, path) {
		inchar32_t c = Str__get(pos);
		if (c == '\\')
			WRITE_TO(js_path, "\\\\");
		else
			PUT_TO(js_path, c);
	}
	DISCARD_TEXT(path)

}
#line 748 "inbuild/supervisor-module/Chapter 7/The Installer.w"

	HTML_OPEN_WITH("a", "class=\"actionlink\" href='javascript:project().modernise(\"%S\")'", js_path);
	DISCARD_TEXT(js_path)
	ExtensionInstaller__modernise_icon(OUT);
	HTML_CLOSE("a");
}

#line 755 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__modernise_icon(OUTPUT_STREAM) {
	WRITE("<span class=\"actionbutton\">modernise</span>");
}

#line 777 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__open_test_link(OUTPUT_STREAM, inform_project *proj,
	inform_extension *E, text_stream *intest_command, text_stream *intest_case) {
	inbuild_copy *C = E->as_copy;
	TEMPORARY_TEXT(js_path)
	
{
#line 760 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	TEMPORARY_TEXT(path)
	if (C->location_if_file)
		WRITE_TO(path, "%f", C->location_if_file);
	else
		WRITE_TO(path, "%p", C->location_if_path);
	LOOP_THROUGH_TEXT(pos, path) {
		inchar32_t c = Str__get(pos);
		if (c == '\\')
			WRITE_TO(js_path, "\\\\");
		else
			PUT_TO(js_path, c);
	}
	DISCARD_TEXT(path)

}
#line 781 "inbuild/supervisor-module/Chapter 7/The Installer.w"

	HTML_OPEN_WITH("a",
		"class=\"registrycontentslink\" href='javascript:project().test(\"%S\", \"%S\", \"%S\")'",
		js_path, intest_command, intest_case);
	DISCARD_TEXT(js_path)
}

#line 788 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__close_test_link(OUTPUT_STREAM, inform_project *proj,
	inform_extension *E, text_stream *intest_command, text_stream *intest_case) {
	HTML_CLOSE("a");
}

#line 801 "inbuild/supervisor-module/Chapter 7/The Installer.w"
void ExtensionInstaller__modernise(inbuild_copy *C, int confirmed, pathname *to_tool, int meth) {
	inform_project *project = Supervisor__project_set_at_command_line();
	if (project == NULL) Errors__fatal("-project not set at command line");
	TEMPORARY_TEXT(pname)
	WRITE_TO(pname, "'%S'", project->as_copy->edition->work->title);
	text_stream *OUT = NULL;
	if ((C->edition->work->genre == extension_genre) ||
		(C->edition->work->genre == extension_bundle_genre)) {
		
{
#line 820 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	TEMPORARY_TEXT(desc)
	TEMPORARY_TEXT(version)
	Works__write(desc, C->edition->work);
	semantic_version_number V = C->edition->version;
	if (VersionNumbers__is_null(V)) {
		WRITE_TO(version, "An extension");
	} else {
		WRITE_TO(version, "Version %v of an extension", &V);
	}
	OUT = ExtensionInstaller__begin(desc, version);
	DISCARD_TEXT(desc)
	DISCARD_TEXT(version)

}
#line 809 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
		if (OUT) {
			if (confirmed) 
{
#line 868 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	HTML_OPEN("p");
	WRITE("Modernising:");
	HTML_CLOSE("p");
	TEMPORARY_TEXT(converter_report)
	Extensions__modernise(Extensions__from_copy(C), converter_report);
	HTML_OPEN("p");
	HTML_OPEN("ul");
	HTML_OPEN("li");
	WRITE("%S", converter_report);
	HTML_CLOSE("li");
	HTML_CLOSE("ul");
	HTML_CLOSE("p");
	DISCARD_TEXT(converter_report)

	build_methodology *BM = BuildMethodology__new(Pathnames__up(to_tool), TRUE, meth);
	TEMPORARY_TEXT(trash_report)
	ExtensionInstaller__trash(trash_report, project, C, BM);
	HTML_OPEN("p");
	WRITE("Moving the single file form of extension to the trash folder for %S:", pname);
	HTML_CLOSE("p");
	HTML_OPEN("ul");
	WRITE("%S", trash_report);
	HTML_CLOSE("ul");
	DISCARD_TEXT(trash_report)
	ExtensionWebsite__update(project);

}
#line 811 "inbuild/supervisor-module/Chapter 7/The Installer.w"

			else 
{
#line 834 "inbuild/supervisor-module/Chapter 7/The Installer.w"
	HTML_OPEN("p");
	WRITE("If you click the button below to confirm, I will 'modernise' this "
		"extension. It's currently stored in the single file format which goes "
		"back to the early 2000s, meaning that the extension occupies a single "
		"file in the materials folder for this project:");
	HTML_CLOSE("p");
	HTML_OPEN("ul");
	HTML_OPEN("li");
	HTML_OPEN("b");
	Filenames__to_text_relative(OUT, C->location_if_file,
		Pathnames__up(Projects__materials_path(project)));
	HTML_CLOSE("b");
	HTML_CLOSE("li");
	HTML_CLOSE("ul");
	HTML_OPEN("p");
	WRITE("When modernised, it will become a small directory in the same place, "
		"with its name ending '.i7xd' not '.i7x'. It should then continue to work "
		"as before.");
	HTML_CLOSE("p");
	HTML_OPEN("p");
	WRITE("Only the copy of the extension in this project's materials folder "
		"will be changed, so no other project should be affected.");
	HTML_CLOSE("p");
	HTML_OPEN("p");
	WRITE("Just as a precaution, the old version will be moved to the trash for "
		"this project, rather than actually deleted, but you shouldn't need it again.");
	HTML_CLOSE("p");
	HTML_OPEN_WITH("a", "href='javascript:project().confirmAction()'");
	HTML_OPEN_WITH("button", "class=\"safebutton\"");
	WRITE("Modernise %S", C->edition->work->title);
	HTML_CLOSE("button");
	HTML_CLOSE("a");

}
#line 812 "inbuild/supervisor-module/Chapter 7/The Installer.w"
;
			ExtensionInstaller__end();
		}
	}
	DISCARD_TEXT(pname)
}

#line 11 "inbuild/supervisor-module/Chapter 7/The Converter.w"
void ExtensionConverter__go(inform_extension *E, text_stream *OUT) {
	Extensions__read_source_text_for(E);

	TEMPORARY_TEXT(dirname)
	Editions__write_canonical_leaf(dirname, E->as_copy->edition);
	WRITE_TO(dirname, ".i7xd");
	pathname *P_home = Pathnames__down(Filenames__up(E->as_copy->location_if_file), dirname);
	pathname *P_source =        Pathnames__down(P_home, TL_IS_5985);
	pathname *P_documentation = Pathnames__down(P_home, TL_IS_5986);
	pathname *P_examples =      Pathnames__down(P_documentation, TL_IS_5987);

	
{
#line 32 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (Directories__exists(P_home)) {
		WRITE("can't make this into %S because directory '%p' already exists", dirname, P_home);
		return;
	}
	if (ExtensionConverter__mkdir(E, OUT, P_home) == FALSE) return;

}
#line 22 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	
{
#line 39 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	JSON_value *JM = JSON__new_object();
	JSON_value *is = JSON__new_object();
	JSON__add_to_object(JM, TL_IS_5988, is);
	JSON__add_to_object(is, TL_IS_5989, JSON__new_string(TL_IS_5990));
	JSON__add_to_object(is, TL_IS_5991, JSON__new_string(E->as_copy->edition->work->title));
	JSON__add_to_object(is, TL_IS_5992, JSON__new_string(E->as_copy->edition->work->author_name));
	semantic_version_number V = E->as_copy->edition->version;
	if (VersionNumbers__is_null(V) == FALSE) {
		TEMPORARY_TEXT(vt)
		WRITE_TO(vt, "%v", &V);
		JSON__add_to_object(is, TL_IS_5993, JSON__new_string(vt));
		DISCARD_TEXT(vt)
	}

	filename *JF = Filenames__in(P_home, TL_IS_5994);
	text_stream JSONF_struct;
	text_stream *JS = &JSONF_struct;
	if (ExtensionConverter__fopen(E, OUT, JS, JF) == FALSE) return;
	JSON__encode(JS, JM);
	STREAM_CLOSE(JS);

}
#line 23 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	
{
#line 61 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (ExtensionConverter__mkdir(E, OUT, P_source) == FALSE) return;
	TEMPORARY_TEXT(sleaf)
	Editions__write_canonical_leaf(sleaf, E->as_copy->edition);
	WRITE_TO(sleaf, ".i7x");
	filename *SF = Filenames__in(P_source, sleaf);
	DISCARD_TEXT(sleaf)
	text_stream SRCF_struct;
	text_stream *SS = &SRCF_struct;
	if (ExtensionConverter__fopen(E, OUT, SS, SF) == FALSE) return;
	WRITE_TO(SS, "%S", E->read_into_file->body_text);
	STREAM_CLOSE(SS);

}
#line 24 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	
{
#line 74 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	text_stream *source = E->read_into_file->torn_off_documentation;
	if (Str__is_whitespace(source) == FALSE) {
		if (ExtensionConverter__mkdir(E, OUT, P_documentation) == FALSE) return;
		filename *F_documentation = Filenames__in(P_documentation, TL_IS_5995);
		text_stream DOCF_struct;
		text_stream *S_documentation = &DOCF_struct;
		if (ExtensionConverter__fopen(E, OUT, S_documentation, F_documentation) == FALSE) return;
		
{
#line 91 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	int chapter_count = 0, section_count = 0, example_count = 0;
	text_stream EG_struct;
	for (int pass = 1; pass <= 2; pass++) {
		text_stream *dest = S_documentation, *S_example = NULL;
		TEMPORARY_TEXT(line)
		int indentation = 0, space_count = 0;
		for (int i=0; i<Str__len(source); i++) {
			inchar32_t c = Str__get_at(source, i);
			if (c == '\n') {
				
{
#line 117 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	Str__trim_white_space(line);
	match_results mr = Regexp__create_mr();
	if ((Regexp__match(&mr, line, U"Section *: *(%c+?)")) ||
		(Regexp__match(&mr, line, U"Section *- *(%c+?)"))) {
		if (pass == 1) section_count++;
		if (pass == 2) 
{
#line 189 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (S_example) {
		STREAM_CLOSE(S_example);
		S_example = NULL;
		dest = S_documentation;
	}

}
#line 122 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	} else if ((Regexp__match(&mr, line, U"Chapter *: *(%c+?)")) ||
		(Regexp__match(&mr, line, U"Chapter *- *(%c+?)"))) {
		if (pass == 1) chapter_count++;
		if (pass == 2) {
			
{
#line 189 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (S_example) {
		STREAM_CLOSE(S_example);
		S_example = NULL;
		dest = S_documentation;
	}

}
#line 127 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
			
{
#line 148 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (section_count == 0) {
		Str__clear(line);
		WRITE_TO(line, "Section: %S", mr.exp[0]);
	}

}
#line 128 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
		}
	}
	if (pass == 2) {
		if ((Regexp__match(&mr, line, U"Example *: *(%**) *(%c+?)")) ||
			(Regexp__match(&mr, line, U"Example *- *(%**) *(%c+?)")))
			
{
#line 154 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	text_stream *stars = mr.exp[0];
	text_stream *title = mr.exp[1];
	text_stream *desc = NULL;
	match_results mr2 = Regexp__create_mr();
	if (Regexp__match(&mr2, title, U" *(%c+?) - *(%c+) *")) {
		title = mr2.exp[0];
		desc = mr2.exp[1];
	}
	
{
#line 166 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if ((example_count++ == 0) &&
		(ExtensionConverter__mkdir(E, OUT, P_examples) == FALSE)) return;

	TEMPORARY_TEXT(eleaf)
	for (int i=0, last_was_ws=TRUE; i<Str__len(title); i++) {
		inchar32_t c = Str__get_at(title, i);
		if (Characters__is_whitespace(c)) { last_was_ws = TRUE; continue; }
		if (last_was_ws) c = Characters__toupper(c);
		last_was_ws = FALSE;
		if ((c == '.') || (c == ',') || (c == ';') || (c == '"') || (c == '\''))
			continue;
		PUT_TO(eleaf, c);
	}
	WRITE_TO(eleaf, ".txt");
	filename *F_example = Filenames__in(P_examples, eleaf);
	DISCARD_TEXT(eleaf)
	S_example = &EG_struct;
	if (ExtensionConverter__fopen(E, OUT, S_example, F_example) == FALSE) return;
	dest = S_example;
	WRITE_TO(dest, "Example: %S %S\n", stars, title);
	if (Str__len(desc) > 0) WRITE_TO(dest, "Description: %S\n", desc);

}
#line 162 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	Regexp__dispose_of(&mr2);

}
#line 134 "inbuild/supervisor-module/Chapter 7/The Converter.w"

		else
			
{
#line 199 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	for (int i=0; i<indentation; i++) PUT_TO(dest, '\t');
	match_results mr2 = Regexp__create_mr();
	if ((indentation == 1) && (Regexp__match(&mr2, line, U"%* *: *(%c+?)"))) {
		WRITE_TO(dest, "{*}%S\n", mr2.exp[0]);
	} else {
		WRITE_TO(dest, "%S\n", line);
	}
	Regexp__dispose_of(&mr2);

}
#line 136 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	}

	Regexp__dispose_of(&mr);

}
#line 100 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
				Str__clear(line);
				indentation = 0; space_count = 0;
			} else if ((Str__len(line) == 0) && (Characters__is_whitespace(c))) {
				if (c == '\t') indentation++;
				if (c == ' ') space_count++;
				if (space_count == 4) { indentation++; space_count = 0; }
			} else {
				PUT_TO(line, c);
			}
		}
		if (Str__len(line) > 0) 
{
#line 117 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	Str__trim_white_space(line);
	match_results mr = Regexp__create_mr();
	if ((Regexp__match(&mr, line, U"Section *: *(%c+?)")) ||
		(Regexp__match(&mr, line, U"Section *- *(%c+?)"))) {
		if (pass == 1) section_count++;
		if (pass == 2) 
{
#line 189 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (S_example) {
		STREAM_CLOSE(S_example);
		S_example = NULL;
		dest = S_documentation;
	}

}
#line 122 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	} else if ((Regexp__match(&mr, line, U"Chapter *: *(%c+?)")) ||
		(Regexp__match(&mr, line, U"Chapter *- *(%c+?)"))) {
		if (pass == 1) chapter_count++;
		if (pass == 2) {
			
{
#line 189 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (S_example) {
		STREAM_CLOSE(S_example);
		S_example = NULL;
		dest = S_documentation;
	}

}
#line 127 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
			
{
#line 148 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (section_count == 0) {
		Str__clear(line);
		WRITE_TO(line, "Section: %S", mr.exp[0]);
	}

}
#line 128 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
		}
	}
	if (pass == 2) {
		if ((Regexp__match(&mr, line, U"Example *: *(%**) *(%c+?)")) ||
			(Regexp__match(&mr, line, U"Example *- *(%**) *(%c+?)")))
			
{
#line 154 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	text_stream *stars = mr.exp[0];
	text_stream *title = mr.exp[1];
	text_stream *desc = NULL;
	match_results mr2 = Regexp__create_mr();
	if (Regexp__match(&mr2, title, U" *(%c+?) - *(%c+) *")) {
		title = mr2.exp[0];
		desc = mr2.exp[1];
	}
	
{
#line 166 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if ((example_count++ == 0) &&
		(ExtensionConverter__mkdir(E, OUT, P_examples) == FALSE)) return;

	TEMPORARY_TEXT(eleaf)
	for (int i=0, last_was_ws=TRUE; i<Str__len(title); i++) {
		inchar32_t c = Str__get_at(title, i);
		if (Characters__is_whitespace(c)) { last_was_ws = TRUE; continue; }
		if (last_was_ws) c = Characters__toupper(c);
		last_was_ws = FALSE;
		if ((c == '.') || (c == ',') || (c == ';') || (c == '"') || (c == '\''))
			continue;
		PUT_TO(eleaf, c);
	}
	WRITE_TO(eleaf, ".txt");
	filename *F_example = Filenames__in(P_examples, eleaf);
	DISCARD_TEXT(eleaf)
	S_example = &EG_struct;
	if (ExtensionConverter__fopen(E, OUT, S_example, F_example) == FALSE) return;
	dest = S_example;
	WRITE_TO(dest, "Example: %S %S\n", stars, title);
	if (Str__len(desc) > 0) WRITE_TO(dest, "Description: %S\n", desc);

}
#line 162 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	Regexp__dispose_of(&mr2);

}
#line 134 "inbuild/supervisor-module/Chapter 7/The Converter.w"

		else
			
{
#line 199 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	for (int i=0; i<indentation; i++) PUT_TO(dest, '\t');
	match_results mr2 = Regexp__create_mr();
	if ((indentation == 1) && (Regexp__match(&mr2, line, U"%* *: *(%c+?)"))) {
		WRITE_TO(dest, "{*}%S\n", mr2.exp[0]);
	} else {
		WRITE_TO(dest, "%S\n", line);
	}
	Regexp__dispose_of(&mr2);

}
#line 136 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	}

	Regexp__dispose_of(&mr);

}
#line 111 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
		DISCARD_TEXT(line)
		if (pass == 2) 
{
#line 189 "inbuild/supervisor-module/Chapter 7/The Converter.w"
	if (S_example) {
		STREAM_CLOSE(S_example);
		S_example = NULL;
		dest = S_documentation;
	}

}
#line 113 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
	}

}
#line 81 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;
		STREAM_CLOSE(S_documentation);
	}

}
#line 25 "inbuild/supervisor-module/Chapter 7/The Converter.w"
;

	WRITE("migrated to directory '%S'\n", dirname);
	DISCARD_TEXT(dirname)
}

#line 211 "inbuild/supervisor-module/Chapter 7/The Converter.w"
int ExtensionConverter__mkdir(inform_extension *E, text_stream *OUT, pathname *P) {
	if (Pathnames__create_in_file_system(P) == FALSE) {
		WRITE("unable to create directory '%p'", P);
		return FALSE;
	}
	return TRUE;
}

#line 219 "inbuild/supervisor-module/Chapter 7/The Converter.w"
int ExtensionConverter__fopen(inform_extension *E, text_stream *OUT, text_stream *S, filename *F) {
	if (STREAM_OPEN_TO_FILE(S, F, UTF8_ENC) == FALSE) {
		WRITE("unable to create file '%f'", F);
		return FALSE;
	}
	return TRUE;
}

#line 13 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
compiled_documentation *DocumentationCompiler__compile_from_file(filename *F,
	inform_extension *associated_extension, filename *sitemap) {
	TEMPORARY_TEXT(temp)
	TextFiles__write_file_contents(temp, F);
	compiled_documentation *cd =
		DocumentationCompiler__compile_from_text(temp, associated_extension, sitemap);
	DISCARD_TEXT(temp)
	return cd;
}

#line 27 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
compiled_documentation *DocumentationCompiler__compile_from_text(text_stream *scrap,
	inform_extension *associated_extension, filename *sitemap) {
	SVEXPLAIN(1, "(compiling documentation: %d chars)\n", Str__len(scrap));
	compiled_documentation *cd = DocumentationCompiler__new_cd(NULL, associated_extension, sitemap);
	cd->compiled_from_extension_scrap = TRUE;
	cd_volume *vol = FIRST_IN_LINKED_LIST(cd_volume, cd->volumes);
	cd_pageset *page = FIRST_IN_LINKED_LIST(cd_pageset, vol->pagesets);
	page->nonfile_content = scrap;
	DocumentationCompiler__compile_inner(cd);
	return cd;
}

#line 44 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
compiled_documentation *DocumentationCompiler__compile_from_path(pathname *P,
	inform_extension *associated_extension, filename *sitemap) {
	compiled_documentation *cd = DocumentationCompiler__new_cd(P, associated_extension, sitemap);
	DocumentationCompiler__compile_inner(cd);
	return cd;
}

#line 121 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
cd_volume *DocumentationCompiler__add_volume(compiled_documentation *cd, text_stream *title,
	text_stream *label, text_stream *home_URL) {
	cd_volume *vol = CREATE(cd_volume);
	vol->title = Str__duplicate(title);
	vol->label = Str__duplicate(label);
	vol->home_URL = Str__duplicate(home_URL);
	vol->source_files = NEW_LINKED_LIST(text_stream);
	vol->pagesets = NEW_LINKED_LIST(cd_pageset);
	vol->volume_item = NULL;
	ADD_TO_LINKED_LIST(vol, cd_volume, cd->volumes);
	return vol;
}

#line 134 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
cd_volume *DocumentationCompiler__find_volume(compiled_documentation *cd, text_stream *title) {
	text_stream *to_match = Str__duplicate(title);
	if ((Str__get_first_char(to_match) == '\"') && (Str__get_last_char(to_match) == '\"')) {
		Str__delete_first_character(to_match);
		Str__delete_last_character(to_match);
	}
	cd_volume *V;
	LOOP_OVER_LINKED_LIST(V, cd_volume, cd->volumes)
		if ((Str__eq_insensitive(to_match, V->title)) || (Str__eq_insensitive(to_match, V->label)))
			return V;
	return NULL;
}

#line 147 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
text_stream *DocumentationCompiler__home_URL_at_volume_item(markdown_item *vol) {
	if ((vol == NULL) || (vol->type != VOLUME_MIT) || (GENERAL_POINTER_IS_NULL(vol->user_state))) return TL_IS_5996;
	cd_volume *cdv = RETRIEVE_POINTER_cd_volume(vol->user_state);
	return cdv->home_URL;
}

#line 153 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
text_stream *DocumentationCompiler__title_at_volume_item(compiled_documentation *cd, markdown_item *vol) {
	if ((vol == NULL) || (vol->type != VOLUME_MIT) || (GENERAL_POINTER_IS_NULL(vol->user_state))) return cd->title;
	cd_volume *cdv = RETRIEVE_POINTER_cd_volume(vol->user_state);
	return cdv->title;
}

#line 178 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
cd_pageset *DocumentationCompiler__add_page(cd_volume *vol, text_stream *src, text_stream *dest,
	int breaking) {
	cd_pageset *pages = CREATE(cd_pageset);
	pages->source_specification = Str__duplicate(src);
	pages->page_specification = Str__duplicate(dest);
	pages->nonfile_content = NULL;
	pages->breaking = breaking;
	ADD_TO_LINKED_LIST(pages, cd_pageset, vol->pagesets);
	return pages;
}

#line 199 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__layout_error(compiled_documentation *cd,
	text_stream *msg, text_stream *line, text_file_position *tfp) {
	cd_layout_error *err = CREATE(cd_layout_error);
	err->message = Str__duplicate(msg);
	err->line = Str__duplicate(line);
	err->line_number = tfp->line_count;
	ADD_TO_LINKED_LIST(err, cd_layout_error, cd->layout_errors);
}

#line 212 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
int DocumentationCompiler__scold(OUTPUT_STREAM, compiled_documentation *cd) {
	int bad_ones = 0;
	cd_source_file *cdsf;
	LOOP_OVER_LINKED_LIST(cdsf, cd_source_file, cd->source_files)
		if (cdsf->used != 1)
			bad_ones++;
	if (bad_ones > 0) {
		HTML_OPEN("p");
		WRITE("No documentation has been produced because the Markdown file(s) "
			"provided did not tally:");
		HTML_CLOSE("p");
		HTML_OPEN("ul");
		LOOP_OVER_LINKED_LIST(cdsf, cd_source_file, cd->source_files)
			if (cdsf->used != 1) {
				HTML_OPEN("li");
				WRITE("The file '%S' ", cdsf->leafname);
				if (cdsf->used == 0) WRITE("is not part of the layout");
				else WRITE("is ambiguous, matching multiple page-sets in the layout");
				HTML_CLOSE("li");
			}
		HTML_CLOSE("ul");
		return TRUE;
	}
	if (LinkedLists__len(cd->layout_errors) == 0) return FALSE;
	HTML_OPEN("p");
	WRITE("No documentation has been produced because the 'contents.txt' or 'sitemap.txt' file was invalid:");
	HTML_CLOSE("p");
	HTML_OPEN("ul");
	cd_layout_error *err;
	LOOP_OVER_LINKED_LIST(err, cd_layout_error, cd->layout_errors) {
		HTML_OPEN("li");
		WRITE("Line %d: ", err->line_number);
		HTML_OPEN("code");
		WRITE("%S", err->line);
		HTML_CLOSE("code");
		HTML_TAG("br");
		WRITE("%S", err->message);
		HTML_CLOSE("li");
	}
	HTML_CLOSE("ul");
	return TRUE;
}

#line 266 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__add_images(compiled_documentation *cd, pathname *figures,
	text_stream *prefix) {
	linked_list *L = Directories__listing(figures);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry)) == FALSE) {
			cd_image *cdim = CREATE(cd_image);
			cdim->source = Filenames__in(figures, entry);
			LOOP_THROUGH_TEXT(pos, entry)
				Str__put(pos, Characters__tolower(Str__get(pos)));
			cdim->final_leafname = Str__duplicate(entry);
			cdim->correct_URL = Str__new();
			if (Str__len(prefix) > 0) {
				WRITE_TO(cdim->correct_URL, "%S/%S", prefix, entry);
			} else {
				WRITE_TO(cdim->correct_URL, "%S", entry);
			}
			cdim->prefix = Str__duplicate(prefix);
			cdim->used = FALSE;
			ADD_TO_LINKED_LIST(cdim, cd_image, cd->images);
			Markdown__create(cd->link_references, Str__duplicate(entry), cdim->correct_URL, NULL);
		}
	}
}

#line 291 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
compiled_documentation *cd_being_watched_for_image_use = NULL;
void DocumentationCompiler__watch_image_use(compiled_documentation *cd) {
	cd_being_watched_for_image_use = cd;
}
void DocumentationCompiler__notify_image_use(text_stream *URL) {
	if (cd_being_watched_for_image_use) {
		cd_image *cdim;
		LOOP_OVER_LINKED_LIST(cdim, cd_image, cd_being_watched_for_image_use->images)
			if (Str__eq(URL, cdim->correct_URL))
				cdim->used = TRUE;
	}
}

#line 307 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
compiled_documentation *DocumentationCompiler__new_cd(pathname *P,
	inform_extension *associated_extension, filename *sitemap) {
	compiled_documentation *cd = CREATE(compiled_documentation);
	
{
#line 340 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	cd->title = Str__new();
	cd->associated_extension = associated_extension;
	if (cd->associated_extension)
		WRITE_TO(cd->title, "%X", cd->associated_extension->as_copy->edition->work);
	cd->within_extension = NULL;
	cd->markdown_content = NULL;
	cd->link_references = Markdown__new_links_dictionary();
	cd->empty = FALSE;
	cd->examples = NEW_LINKED_LIST(IFM_example);
	cd->cases = NEW_LINKED_LIST(satellite_test_case);
	cd->id = IndexingData__new_indexing_data();
	cd->examples_lettered = TRUE;
	cd->example_URL_pattern = TL_IS_6000;
	cd->contents_URL_pattern = TL_IS_6001;
	cd->xrefs_file_pattern = NULL;
	cd->manifest_file_pattern = NULL;
	cd->index_URL_pattern[ALPHABETICAL_EG_INDEX] = TL_IS_6002;
	cd->index_URL_pattern[NUMERICAL_EG_INDEX] = TL_IS_6003;
	cd->index_URL_pattern[THEMATIC_EG_INDEX] = TL_IS_6004;
	cd->index_URL_pattern[GENERAL_INDEX] = TL_IS_6005;
	cd->index_title[ALPHABETICAL_EG_INDEX] = TL_IS_6006;
	cd->index_title[NUMERICAL_EG_INDEX] = TL_IS_6007;
	cd->index_title[THEMATIC_EG_INDEX] = TL_IS_6008;
	cd->index_title[GENERAL_INDEX] = TL_IS_6009;
	cd->include_index[ALPHABETICAL_EG_INDEX] = FALSE;
	cd->include_index[NUMERICAL_EG_INDEX] = FALSE;
	cd->include_index[THEMATIC_EG_INDEX] = FALSE;
	cd->include_index[GENERAL_INDEX] = FALSE;
	cd->layout_errors = NEW_LINKED_LIST(cd_layout_error);
	cd->volumes = NEW_LINKED_LIST(cd_volume);
	cd->compiled_from_extension_scrap = FALSE;
	cd->duplex_contents_page = FALSE;
	cd->source_files = NEW_LINKED_LIST(cd_source_file);
	cd->domain = P;
	cd->images = NEW_LINKED_LIST(cd_image);
	cd->images_URL = TL_IS_6010;

}
#line 310 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
	if (P) {
		cd_source_file *Documentation_md_cdsf = NULL;
		
{
#line 378 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry)) == FALSE) {
			if ((Str__ends_with(entry, TL_IS_6011)) || (Str__ends_with(entry, TL_IS_6012))) {
				cd_source_file *cdsf = CREATE(cd_source_file);
				cdsf->leafname = Str__duplicate(entry);
				cdsf->as_filename = Filenames__in(P, entry);
				cdsf->used = 0;
				ADD_TO_LINKED_LIST(cdsf, cd_source_file, cd->source_files);
				if (Str__eq_insensitive(entry, TL_IS_6013))
					Documentation_md_cdsf = cdsf;
			}
		}
	}

}
#line 313 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
		
{
#line 395 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	filename *layout_file = Filenames__in(P, TL_IS_6014);
	if (TextFiles__exists(layout_file))
		TextFiles__read(layout_file, FALSE, "can't open contents file",
			TRUE, DocumentationCompiler__read_contents_helper, NULL, cd);
	else if (Documentation_md_cdsf) Documentation_md_cdsf->used = TRUE;

	if (sitemap == NULL) sitemap = Filenames__in(P, TL_IS_6015);
	if (TextFiles__exists(sitemap))
		TextFiles__read(sitemap, FALSE, "can't open sitemap file",
			TRUE, DocumentationCompiler__read_sitemap_helper, NULL, cd);

}
#line 314 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
		DocumentationCompiler__add_images(cd, Pathnames__down(P, TL_IS_5997), cd->images_URL);
	}
	IndexingData__add_default_categories(cd);
	if (LinkedLists__len(cd->volumes) == 0) {
		cd_volume *implied = DocumentationCompiler__add_volume(cd, cd->title, NULL, TL_IS_5998);
		ADD_TO_LINKED_LIST(TL_IS_5999, text_stream, implied->source_files);
	}
	cd_volume *V;
	LOOP_OVER_LINKED_LIST(V, cd_volume, cd->volumes) {
		if ((LinkedLists__len(V->source_files) > 0) &&
			(LinkedLists__len(V->pagesets) == 0)) {
			text_stream *sf;
			LOOP_OVER_LINKED_LIST(sf, text_stream, V->source_files) {
				TEMPORARY_TEXT(dest)
				if (LinkedLists__len(cd->volumes) > 1) WRITE_TO(dest, "%S_", V->label);
				WRITE_TO(dest, "chapter#.html");
				DocumentationCompiler__add_page(V, sf, dest, CHAPTER_PAGESETBREAKING);
				DISCARD_TEXT(dest)
			}
		}
	}
	return cd;
}

#line 407 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__read_contents_helper(text_stream *cl, text_file_position *tfp,
	void *v_cd) {
	compiled_documentation *cd = (compiled_documentation *) v_cd;
	Str__trim_white_space(cl);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, cl, U" *#%c*")) { Regexp__dispose_of(&mr); return; }
	if (Regexp__match(&mr, cl, U" *")) { Regexp__dispose_of(&mr); return; }

	if (Regexp__match(&mr, cl, U" *text: *(%c*?)")) {
		
{
#line 431 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	text_stream *src = TL_IS_6017;
	match_results mr2 = Regexp__create_mr();
	if (Regexp__match(&mr2, mr.exp[0], U"\"(%c*?.md)\"")) {
		src = Str__duplicate(mr2.exp[0]);
	} else if (Regexp__match(&mr2, mr.exp[0], U"\"(%c*?)\"")) {
		DocumentationCompiler__layout_error(cd, TL_IS_6018, cl, tfp);
	} else {
		DocumentationCompiler__layout_error(cd, TL_IS_6019, cl, tfp);
	}
	Regexp__dispose_of(&mr2);

	int slash_count = 0;
	LOOP_THROUGH_TEXT(pos, src) if ((Str__get(pos) == '/') || (Str__get(pos) == '\\')) slash_count++;
	if (slash_count > 0)
		DocumentationCompiler__layout_error(cd,
			TL_IS_6020, cl, tfp);

	int star_count_1 = 0;
	LOOP_THROUGH_TEXT(pos, src) if (Str__get(pos) == '*') star_count_1++;
	if (star_count_1 > 1)
		DocumentationCompiler__layout_error(cd,
			TL_IS_6021, cl, tfp);

	cd_volume *vol, *last_vol = NULL;
	LOOP_OVER_LINKED_LIST(vol, cd_volume, cd->volumes) last_vol = vol;
	if (last_vol == NULL)
		last_vol = DocumentationCompiler__add_volume(cd, cd->title, NULL, TL_IS_6022);

	if (LinkedLists__len(cd->source_files) > 0) {
		int counter = 0;
		cd_source_file *cdsf;
		LOOP_OVER_LINKED_LIST(cdsf, cd_source_file, cd->source_files) {
			text_stream *entry = cdsf->leafname;
			TEMPORARY_TEXT(prefix_must_be)
			TEMPORARY_TEXT(suffix_must_be)
			if (star_count_1 == 0) WRITE_TO(prefix_must_be, "%S", src);
			else {
				for (int i=0, seg=1; i<Str__len(src); i++)
					if (Str__get_at(src, i) == '*') seg++;
					else if (seg == 1) PUT_TO(prefix_must_be, Str__get_at(src, i));
					else if (seg == 2) PUT_TO(suffix_must_be, Str__get_at(src, i));
			}
			if ((Str__begins_with(entry, prefix_must_be)) &&
				(Str__ends_with(entry, suffix_must_be))) {
				ADD_TO_LINKED_LIST(entry, text_stream, last_vol->source_files);
				counter++;
				cdsf->used++;
			}
			DISCARD_TEXT(prefix_must_be)
			DISCARD_TEXT(suffix_must_be)
		}
		if (counter == 0)
			DocumentationCompiler__layout_error(cd,
				TL_IS_6023, cl, tfp);
	} else {
		ADD_TO_LINKED_LIST(TL_IS_6024, text_stream, last_vol->source_files);
	}
	DISCARD_TEXT(src)

}
#line 416 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
	} else if (Regexp__match(&mr, cl, U" *volume: *\"(%c*?)\" or \"(%C+)\"")) {
		
{
#line 428 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	DocumentationCompiler__add_volume(cd, mr.exp[0], mr.exp[1], NULL);

}
#line 418 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
	} else if (Regexp__match(&mr, cl, U" *index notation: *(%c*?)")) {
		
{
#line 491 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	if (IndexingData__parse_category_command(cd, mr.exp[0]) == FALSE)
		DocumentationCompiler__layout_error(cd, TL_IS_6025, cl, tfp);

}
#line 420 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
	} else {
		DocumentationCompiler__layout_error(cd, TL_IS_6016, cl, tfp);
	}
	Regexp__dispose_of(&mr);
}

#line 497 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__read_sitemap_helper(text_stream *cl, text_file_position *tfp,
	void *v_cd) {
	compiled_documentation *cd = (compiled_documentation *) v_cd;
	Str__trim_white_space(cl);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, cl, U" *#%c*")) { Regexp__dispose_of(&mr); return; }
	if (Regexp__match(&mr, cl, U" *")) { Regexp__dispose_of(&mr); return; }

	if (Regexp__match(&mr, cl, U" *cross-references: to \"(%c*)\"")) {
		cd->xrefs_file_pattern = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, cl, U" *manifest: to \"(%c*)\"")) {
		cd->manifest_file_pattern = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, cl, U" *images: to \"(%c*)\"")) {
		cd->images_URL = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, cl, U" *contents: *(%c+?) to \"(%c*)\"")) {
		if (Str__eq(mr.exp[0], TL_IS_6026)) cd->duplex_contents_page = FALSE;
		else if (Str__eq(mr.exp[0], TL_IS_6027)) cd->duplex_contents_page = TRUE;
		else DocumentationCompiler__layout_error(cd, TL_IS_6028, cl, tfp);
		cd->contents_URL_pattern = Str__duplicate(mr.exp[1]);
	} else if (Regexp__match(&mr, cl, U" *examples: *(%c+?) to \"(%c*)\"")) {
		if (Str__eq(mr.exp[0], TL_IS_6029)) cd->examples_lettered = TRUE;
		else if (Str__eq(mr.exp[0], TL_IS_6030)) cd->examples_lettered = FALSE;
		else DocumentationCompiler__layout_error(cd, TL_IS_6031, cl, tfp);
		cd->example_URL_pattern = Str__duplicate(mr.exp[1]);
	} else if (Regexp__match(&mr, cl, U" *pages: *(%c*?) *")) {
		
{
#line 555 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	TEMPORARY_TEXT(dest)
	int breaking = NO_PAGESETBREAKING;
	cd_volume *V = NULL;

	text_stream *set = mr.exp[0];
	match_results mr2 = Regexp__create_mr();
	if (Regexp__match(&mr2, set, U"(%c*) to \"(%c*?.html)\"")) {
		Str__clear(dest); WRITE_TO(dest, "%S", mr2.exp[1]);
		Str__clear(set); WRITE_TO(set, "%S", mr2.exp[0]);
	} else if (Regexp__match(&mr2, set, U"(%c*) to \"(%c*?)\"")) {
		DocumentationCompiler__layout_error(cd, TL_IS_6036, cl, tfp);
	}
	if (Regexp__match(&mr2, set, U"(%c*) by sections")) {
		breaking = SECTION_PAGESETBREAKING;
		Str__clear(set); WRITE_TO(set, "%S", mr2.exp[0]);
	} else if (Regexp__match(&mr2, set, U"(%c*) by chapters")) {
		breaking = CHAPTER_PAGESETBREAKING;
		Str__clear(set); WRITE_TO(set, "%S", mr2.exp[0]);
	} else if (Regexp__match(&mr2, set, U"(%c*) by %c*")) {
		DocumentationCompiler__layout_error(cd, TL_IS_6037, cl, tfp);
		Str__clear(set); WRITE_TO(set, "%S", mr2.exp[0]);
	}
	if (Str__ne_insensitive(set, TL_IS_6038)) {
		V = DocumentationCompiler__find_volume(cd, mr.exp[0]);
		if (V == NULL) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "No such volume as '%S': list of known volumes =", mr.exp[0]);
			LOOP_OVER_LINKED_LIST(V, cd_volume, cd->volumes)
				WRITE_TO(err, " '%S'", V->title);
			DocumentationCompiler__layout_error(cd, err, cl, tfp);
			DISCARD_TEXT(err)
		}
	}
	Regexp__dispose_of(&mr2);

	int hash_count = 0;
	LOOP_THROUGH_TEXT(pos, dest) if (Str__get(pos) == '#') hash_count++;
	if (hash_count == 0) {
		if (breaking != NO_PAGESETBREAKING)
			DocumentationCompiler__layout_error(cd,
				TL_IS_6039, cl, tfp);
	} else if (hash_count == 1) {
		if (breaking == NO_PAGESETBREAKING)
			DocumentationCompiler__layout_error(cd,
				TL_IS_6040, cl, tfp);
	} else {
		DocumentationCompiler__layout_error(cd,
			TL_IS_6041, cl, tfp);
	}

	int slash_count = 0;
	LOOP_THROUGH_TEXT(pos, dest) if ((Str__get(pos) == '/') || (Str__get(pos) == '\\')) slash_count++;
	if (slash_count > 0)
		DocumentationCompiler__layout_error(cd,
			TL_IS_6042, cl, tfp);

	int star_count_2 = 0;
	LOOP_THROUGH_TEXT(pos, dest) if (Str__get(pos) == '*') star_count_2++;
	if (star_count_2 > 1)
		DocumentationCompiler__layout_error(cd,
			TL_IS_6043, cl, tfp);

	cd_volume *W;
	LOOP_OVER_LINKED_LIST(W, cd_volume, cd->volumes) {
		if ((V == NULL) || (V == W)) {
			text_stream *sf;
			LOOP_OVER_LINKED_LIST(sf, text_stream, W->source_files) {
				TEMPORARY_TEXT(expanded_dest)
				for (int i=0; i<Str__len(dest); i++)
					if (Str__get_at(dest, i) == '*') {
						for (int j=0; j<Str__len(sf)-3; j++)
							PUT_TO(expanded_dest, Str__get_at(sf, j));

					} else {
						PUT_TO(expanded_dest, Str__get_at(dest, i));
					}
				DocumentationCompiler__add_page(W, sf, expanded_dest, breaking);
				DISCARD_TEXT(expanded_dest)
			}
		}
	}
	DISCARD_TEXT(dest)

}
#line 522 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
	} else if (Regexp__match(&mr, cl, U" *volume contents: *\"(%c*?)\" to \"(%c*?)\"")) {
		
{
#line 548 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	if (Str__eq(mr.exp[1], TL_IS_6033))
		DocumentationCompiler__layout_error(cd, TL_IS_6034, cl, tfp);
	cd_volume *V = DocumentationCompiler__find_volume(cd, mr.exp[0]);
	if (V) V->home_URL = Str__duplicate(mr.exp[1]);
	else DocumentationCompiler__layout_error(cd, TL_IS_6035, cl, tfp);

}
#line 524 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
	} else if (Regexp__match(&mr, cl, U" *alphabetical index: *\"(%c*?)\" to \"(%c*?)\" *")) {
		cd->index_title[ALPHABETICAL_EG_INDEX] = Str__duplicate(mr.exp[0]);
		cd->index_URL_pattern[ALPHABETICAL_EG_INDEX] = Str__duplicate(mr.exp[1]);
		cd->include_index[ALPHABETICAL_EG_INDEX] = TRUE;
	} else if (Regexp__match(&mr, cl, U" *numerical index: *\"(%c*?)\" to \"(%c*?)\" *")) {
		cd->index_title[NUMERICAL_EG_INDEX] = Str__duplicate(mr.exp[0]);
		cd->index_URL_pattern[NUMERICAL_EG_INDEX] = Str__duplicate(mr.exp[1]);
		cd->include_index[NUMERICAL_EG_INDEX] = TRUE;
	} else if (Regexp__match(&mr, cl, U" *thematic index: *\"(%c*?)\" to \"(%c*?)\" *")) {
		cd->index_title[THEMATIC_EG_INDEX] = Str__duplicate(mr.exp[0]);
		cd->index_URL_pattern[THEMATIC_EG_INDEX] = Str__duplicate(mr.exp[1]);
		cd->include_index[THEMATIC_EG_INDEX] = TRUE;
	} else if (Regexp__match(&mr, cl, U" *general index: *\"(%c*?)\" to \"(%c*?)\" *")) {
		cd->index_title[GENERAL_INDEX] = Str__duplicate(mr.exp[0]);
		cd->index_URL_pattern[GENERAL_INDEX] = Str__duplicate(mr.exp[1]);
		cd->include_index[GENERAL_INDEX] = TRUE;
	} else {
		DocumentationCompiler__layout_error(cd, TL_IS_6032, cl, tfp);
	}
	Regexp__dispose_of(&mr);
}

#line 657 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
satellite_test_case *DocumentationCompiler__new_satellite(compiled_documentation *cd,
	int is_eg, text_stream *short_name, filename *F) {
	satellite_test_case *stc = CREATE(satellite_test_case);
	stc->is_example = is_eg;
	stc->as_example = NULL;
	stc->owning_heading = NULL;
	stc->owning_node = NULL;
	stc->owner = cd;
	stc->short_name = Str__duplicate(short_name);
	stc->test_file = F;
	stc->ideal_transcript = NULL;
	stc->visible_documentation = Str__new();
	stc->example_errors = NEW_LINKED_LIST(markdown_item);
	stc->primary_placement = NULL;
	stc->secondary_placement = NULL;
	TEMPORARY_TEXT(ideal_leafname)
	WRITE_TO(ideal_leafname, "%S-I.txt", stc->short_name);
	filename *IF = Filenames__in(Filenames__up(F), ideal_leafname);
	if (TextFiles__exists(IF)) stc->ideal_transcript = IF;
	DISCARD_TEXT(ideal_leafname)
	ADD_TO_LINKED_LIST(stc, satellite_test_case, cd->cases);
	return stc;
}

#line 685 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
int DocumentationCompiler__detect_satellites(compiled_documentation *cd) {
	if (cd->domain) {
		pathname *EP = Pathnames__down(cd->domain, TL_IS_6044);
		int egs = TRUE;
		
{
#line 698 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	scan_directory *D = Directories__open(EP);
	if (D) {
		TEMPORARY_TEXT(leafname)
		while (Directories__next(D, leafname)) {
			inchar32_t first = Str__get_first_char(leafname), last = Str__get_last_char(leafname);
			if (Platform__is_folder_separator(last)) continue;
			if (first == '.') continue;
			if (first == '(') continue;
			text_stream *short_name = Str__new();
			filename *F = Filenames__in(EP, leafname);
			Filenames__write_unextended_leafname(short_name, F);
			if ((Str__get_at(short_name, Str__len(short_name)-2) == '-') &&
				((Str__get_at(short_name, Str__len(short_name)-1) == 'I')
					|| (Str__get_at(short_name, Str__len(short_name)-1) == 'i')
					|| (Str__get_at(short_name, Str__len(short_name)-1) == 'S')
					|| (Str__get_at(short_name, Str__len(short_name)-1) == 's')))
				continue;
			satellite_test_case *stc =
				DocumentationCompiler__new_satellite(cd, egs, short_name, F);
			if (stc->is_example)
				
{
#line 743 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	example_scanning_state ess;
	ess.star_count = 1;
	ess.long_title = NULL;
	ess.body_text = Str__new();
	ess.placement = NULL;
	ess.recipe_placement = NULL;
	ess.subtitle = NULL;
	ess.index = NULL;
	ess.desc = NULL;
	ess.errors = NEW_LINKED_LIST(markdown_item);
	ess.past_header = FALSE;
	ess.scanning = Str__new();
	WRITE_TO(ess.scanning, "%S", Filenames__get_leafname(stc->test_file));
	TextFiles__read(stc->test_file, FALSE, "unable to read file of example", TRUE,
		&DocumentationCompiler__read_example_helper, NULL, &ess);

	cd_volume *primary = NULL;
	cd_volume *secondary = NULL;
	cd_volume *vol;
	LOOP_OVER_LINKED_LIST(vol, cd_volume, cd->volumes) {
		if (primary == NULL) primary = vol;
		else if (secondary == NULL) secondary = vol;
	}
	if ((Str__len(ess.placement) > 0) && (primary)) {
		stc->primary_placement =
			InformFlavouredMarkdown__find_section(primary->volume_item, ess.placement);
		if (stc->primary_placement == NULL) {
			text_stream *err = Str__new();
			WRITE_TO(err, "example gives Location '%S', which is not the name of any section", ess.placement);
			DocumentationCompiler__example_error(&ess, err);
		}
	}

	if ((Str__len(ess.recipe_placement) > 0) && (secondary)) {
		stc->secondary_placement =
			InformFlavouredMarkdown__find_section(secondary->volume_item, ess.recipe_placement);
		if (stc->secondary_placement == NULL) {
			text_stream *err = Str__new();
			WRITE_TO(err, "example gives RecipeLocation '%S', which is not the name of any section", ess.recipe_placement);
			DocumentationCompiler__example_error(&ess, err);
		}
	}

	if (Str__len(ess.desc) == 0) {
		DocumentationCompiler__example_error(&ess,
			TL_IS_6046);
	}
	IFM_example *eg = InformFlavouredMarkdown__new_example(
		ess.long_title, ess.desc, ess.star_count, LinkedLists__len(cd->examples));
	eg->cue = stc->primary_placement;
	eg->secondary_cue = stc->secondary_placement;
	eg->ex_subtitle = ess.subtitle;
	eg->ex_index = ess.index;
	eg->primary_label = (primary)?(primary->label):NULL;
	eg->secondary_label = (secondary)?(secondary->label):NULL;
	ADD_TO_LINKED_LIST(eg, IFM_example, cd->examples);

	stc->as_example = eg;
	stc->visible_documentation = Str__duplicate(ess.body_text);
	stc->example_errors = ess.errors;

}
#line 718 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
		}
		DISCARD_TEXT(leafname)
		Directories__close(D);
	}

}
#line 689 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
		egs = FALSE;
		EP = Pathnames__down(cd->domain, TL_IS_6045);
		
{
#line 698 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	scan_directory *D = Directories__open(EP);
	if (D) {
		TEMPORARY_TEXT(leafname)
		while (Directories__next(D, leafname)) {
			inchar32_t first = Str__get_first_char(leafname), last = Str__get_last_char(leafname);
			if (Platform__is_folder_separator(last)) continue;
			if (first == '.') continue;
			if (first == '(') continue;
			text_stream *short_name = Str__new();
			filename *F = Filenames__in(EP, leafname);
			Filenames__write_unextended_leafname(short_name, F);
			if ((Str__get_at(short_name, Str__len(short_name)-2) == '-') &&
				((Str__get_at(short_name, Str__len(short_name)-1) == 'I')
					|| (Str__get_at(short_name, Str__len(short_name)-1) == 'i')
					|| (Str__get_at(short_name, Str__len(short_name)-1) == 'S')
					|| (Str__get_at(short_name, Str__len(short_name)-1) == 's')))
				continue;
			satellite_test_case *stc =
				DocumentationCompiler__new_satellite(cd, egs, short_name, F);
			if (stc->is_example)
				
{
#line 743 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	example_scanning_state ess;
	ess.star_count = 1;
	ess.long_title = NULL;
	ess.body_text = Str__new();
	ess.placement = NULL;
	ess.recipe_placement = NULL;
	ess.subtitle = NULL;
	ess.index = NULL;
	ess.desc = NULL;
	ess.errors = NEW_LINKED_LIST(markdown_item);
	ess.past_header = FALSE;
	ess.scanning = Str__new();
	WRITE_TO(ess.scanning, "%S", Filenames__get_leafname(stc->test_file));
	TextFiles__read(stc->test_file, FALSE, "unable to read file of example", TRUE,
		&DocumentationCompiler__read_example_helper, NULL, &ess);

	cd_volume *primary = NULL;
	cd_volume *secondary = NULL;
	cd_volume *vol;
	LOOP_OVER_LINKED_LIST(vol, cd_volume, cd->volumes) {
		if (primary == NULL) primary = vol;
		else if (secondary == NULL) secondary = vol;
	}
	if ((Str__len(ess.placement) > 0) && (primary)) {
		stc->primary_placement =
			InformFlavouredMarkdown__find_section(primary->volume_item, ess.placement);
		if (stc->primary_placement == NULL) {
			text_stream *err = Str__new();
			WRITE_TO(err, "example gives Location '%S', which is not the name of any section", ess.placement);
			DocumentationCompiler__example_error(&ess, err);
		}
	}

	if ((Str__len(ess.recipe_placement) > 0) && (secondary)) {
		stc->secondary_placement =
			InformFlavouredMarkdown__find_section(secondary->volume_item, ess.recipe_placement);
		if (stc->secondary_placement == NULL) {
			text_stream *err = Str__new();
			WRITE_TO(err, "example gives RecipeLocation '%S', which is not the name of any section", ess.recipe_placement);
			DocumentationCompiler__example_error(&ess, err);
		}
	}

	if (Str__len(ess.desc) == 0) {
		DocumentationCompiler__example_error(&ess,
			TL_IS_6046);
	}
	IFM_example *eg = InformFlavouredMarkdown__new_example(
		ess.long_title, ess.desc, ess.star_count, LinkedLists__len(cd->examples));
	eg->cue = stc->primary_placement;
	eg->secondary_cue = stc->secondary_placement;
	eg->ex_subtitle = ess.subtitle;
	eg->ex_index = ess.index;
	eg->primary_label = (primary)?(primary->label):NULL;
	eg->secondary_label = (secondary)?(secondary->label):NULL;
	ADD_TO_LINKED_LIST(eg, IFM_example, cd->examples);

	stc->as_example = eg;
	stc->visible_documentation = Str__duplicate(ess.body_text);
	stc->example_errors = ess.errors;

}
#line 718 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
		}
		DISCARD_TEXT(leafname)
		Directories__close(D);
	}

}
#line 692 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
	}
	return LinkedLists__len(cd->cases);
}

#line 805 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__example_error(example_scanning_state *ess, text_stream *text) {
	text_stream *err = Str__new();
	WRITE_TO(err, "Example file '%S': %S", ess->scanning, text);
	markdown_item *E = InformFlavouredMarkdown__error_item(err);
	ADD_TO_LINKED_LIST(E, markdown_item, ess->errors);
}

#line 813 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__read_example_helper(text_stream *text, text_file_position *tfp,
	void *v_state) {
	example_scanning_state *ess = (example_scanning_state *) v_state;
	if (tfp->line_count == 1) {
		match_results mr = Regexp__create_mr();
		if ((Regexp__match(&mr, text, U"Example *: *(%**) *(%c+?)")) ||
			(Regexp__match(&mr, text, U"Example *- *(%**) *(%c+?)"))) {
			ess->star_count = Str__len(mr.exp[0]);
			if (ess->star_count == 0) {
				DocumentationCompiler__example_error(ess,
					TL_IS_6047);
				ess->star_count = 1;
			}
			if (ess->star_count > 4) {
				DocumentationCompiler__example_error(ess,
					TL_IS_6048);
				ess->star_count = 4;
			}
			ess->long_title = Str__duplicate(mr.exp[1]);
		} else {
			DocumentationCompiler__example_error(ess,
				TL_IS_6049);
		}
		Regexp__dispose_of(&mr);
	} else if (ess->past_header == FALSE) {
		if (Str__is_whitespace(text)) { ess->past_header = TRUE; return; }
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, text, U"(%C+?) *: *(%c+?)")) {
			if (Str__eq(mr.exp[0], TL_IS_6050)) ess->placement = Str__duplicate(mr.exp[1]);
			else if (Str__eq(mr.exp[0], TL_IS_6051)) ess->recipe_placement = Str__duplicate(mr.exp[1]);
			else if (Str__eq(mr.exp[0], TL_IS_6052)) ess->subtitle = Str__duplicate(mr.exp[1]);
			else if (Str__eq(mr.exp[0], TL_IS_6053)) ess->index = Str__duplicate(mr.exp[1]);
			else if (Str__eq(mr.exp[0], TL_IS_6054)) ess->desc = Str__duplicate(mr.exp[1]);
		} else {
			DocumentationCompiler__example_error(ess,
				TL_IS_6055);
		}
		Regexp__dispose_of(&mr);
	} else {
		WRITE_TO(ess->body_text, "%S\n", text);
	}
}

#line 862 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__place_example_heading_items(compiled_documentation *cd) {
	satellite_test_case *stc;
	LOOP_OVER_LINKED_LIST(stc, satellite_test_case, cd->cases) {
		IFM_example *eg = stc->as_example;
		if (eg) {
			markdown_item *eg_header = Markdown__new_item(INFORM_EXAMPLE_HEADING_MIT);
			eg->header = eg_header;
			eg_header->user_state = STORE_POINTER_IFM_example(eg);
			markdown_item *md = stc->primary_placement;
			if (md == NULL) {
				md = cd->markdown_content;
				if (md) md = md->down;
				if (md) md = md->down;
				if (md) {
					if (md->down == NULL) md->down = eg_header;
					else {
						md = md->down;
						while ((md) && (md->next)) md = md->next;
						eg_header->next = md->next; md->next = eg_header;
					}
				}
			} else {
				if (md->next) md = md->next;
				while ((md) && (DocumentationCompiler__skippable_item(md->next, eg)))
					md = md->next;
				eg_header->next = md->next; md->next = eg_header;
			}

			if (stc->secondary_placement) {
				markdown_item *eg_header = Markdown__new_item(INFORM_EXAMPLE_HEADING_MIT);
				eg->secondary_header = eg_header;
				eg_header->user_state = STORE_POINTER_IFM_example(eg);
				markdown_item *md = stc->secondary_placement;
				if (md->next) md = md->next;
				while ((md) && (DocumentationCompiler__skippable_item(md->next, eg)))
					md = md->next;
				eg_header->next = md->next; md->next = eg_header;
			}

			markdown_item *E;
			LOOP_OVER_LINKED_LIST(E, markdown_item, stc->example_errors)
				Markdown__add_to(E, cd->markdown_content);
		}
	}
}

#line 908 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
int DocumentationCompiler__skippable_item(markdown_item *md, IFM_example *by) {
	if (md == NULL) return FALSE;
	if (md->type == HEADING_MIT) {
		if (Markdown__get_heading_level(md) == 1) return FALSE;
		if (Markdown__get_heading_level(md) == 2) return FALSE;
	}
	if (md->type == INFORM_EXAMPLE_HEADING_MIT) {
		IFM_example *already = RETRIEVE_POINTER_IFM_example(md->user_state);
		if (already->star_count > by->star_count) return FALSE;
		if (already->star_count < by->star_count) return TRUE;
		if (Str__cmp(already->name, by->name) > 0) return FALSE;
	}
	return TRUE;
}

#line 932 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__count_examples(compiled_documentation *cd) {
	int example_number = 0;
	DocumentationCompiler__recursively_renumber_examples_r(cd->markdown_content,
		&example_number, cd->examples_lettered);

	IFM_example *eg;
	LOOP_OVER_LINKED_LIST(eg, IFM_example, cd->examples) {
		Str__clear(eg->URL);
		for (int i=0; i<Str__len(cd->example_URL_pattern); i++) {
			inchar32_t c = Str__get_at(cd->example_URL_pattern, i);
			if (c == '#') WRITE_TO(eg->URL, "%S", eg->insignia);
			else PUT_TO(eg->URL, c);
		}
		Markdown__create(cd->link_references, Str__duplicate(eg->name), eg->URL, NULL);
	}
}

#line 949 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__recursively_renumber_examples_r(markdown_item *md,
	int *example_number, int lettered) {
	if (md->type == INFORM_EXAMPLE_HEADING_MIT) {
		IFM_example *E = RETRIEVE_POINTER_IFM_example(md->user_state);
		if (md == E->header) { 
			Str__clear(E->insignia);
			int N = ++(*example_number);
			if (lettered) {
				int P = 1;
				while (N > 26) { P += 1, N -= 26; }
				if (P > 1) WRITE_TO(E->insignia, "%d", P);
				WRITE_TO(E->insignia, "%c", 'A'+N-1);
			} else {
				WRITE_TO(E->insignia, "%d", N);
			}
		}
	}
	for (markdown_item *ch = md->down; ch; ch = ch->next)
		DocumentationCompiler__recursively_renumber_examples_r(ch, example_number, lettered);
}

#line 979 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__compile_inner(compiled_documentation *cd) {
	DocumentationCompiler__watch_image_use(cd);
	
	DocumentationCompiler__Phase_I_on_volumes(cd);
	DocumentationCompiler__detect_satellites(cd);
	DocumentationCompiler__place_example_heading_items(cd);
	DocumentationCompiler__count_examples(cd);
	satellite_test_case *stc;
	LOOP_OVER_LINKED_LIST(stc, satellite_test_case, cd->cases) {
		IFM_example *eg = stc->as_example;
		if (eg) {
			if (Str__len(stc->visible_documentation) > 0) {
				markdown_item *alt_ecd = Markdown__parse_block_structure_using_extended(
					stc->visible_documentation, cd->link_references,
					InformFlavouredMarkdown__variation());
				eg->header->down = alt_ecd->down;
			}
		}
	}

	
	Markdown__parse_all_blocks_inline_using_extended(cd->markdown_content, NULL,
		cd->link_references, InformFlavouredMarkdown__variation());

	
	IndexLemmas__scan_documentation(cd);
	if (IndexingData__indexing_occurred(cd)) cd->include_index[GENERAL_INDEX] = TRUE;
	if (LinkedLists__len(cd->examples) >= 10) cd->include_index[NUMERICAL_EG_INDEX] = TRUE;
	if (LinkedLists__len(cd->examples) >= 20) cd->include_index[ALPHABETICAL_EG_INDEX] = TRUE;
	DocumentationCompiler__watch_image_use(NULL);
}

#line 1016 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
void DocumentationCompiler__Phase_I_on_volumes(compiled_documentation *cd) {
	pathname *P = cd->domain;
	cd_volume *vol;
	LOOP_OVER_LINKED_LIST(vol, cd_volume, cd->volumes) {
		cd_volume *mark_vol = vol;
		cd_pageset *pages;
		LOOP_OVER_LINKED_LIST(pages, cd_pageset, vol->pagesets) {
			TEMPORARY_TEXT(temp)
			if (P) {
				filename *F = Filenames__in(P, pages->source_specification);
				TextFiles__write_file_contents(temp, F);
			} else if (Str__len(pages->nonfile_content) > 0) {
				WRITE_TO(temp, "%S", pages->nonfile_content);
			}
			if (Str__is_whitespace(temp) == FALSE)
				
{
#line 1046 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	markdown_item *subtree = Markdown__parse_block_structure_using_extended(temp,
		cd->link_references, InformFlavouredMarkdown__variation());

	if (subtree) {
		switch (pages->breaking) {
			case NO_PAGESETBREAKING:
				DocumentationCompiler__do_not_divide_tree(subtree, pages->page_specification);
				break;
			case SECTION_PAGESETBREAKING:
				DocumentationCompiler__divide_tree_by_sections(subtree, pages->page_specification);
				break;
			case CHAPTER_PAGESETBREAKING:
				DocumentationCompiler__divide_tree_by_chapters(subtree, pages->page_specification);
				break;
		}
		markdown_item *vol_marker = NULL;
		if (mark_vol) {
			vol_marker = Markdown__new_volume_marker(mark_vol->title);
			vol_marker->user_state = STORE_POINTER_cd_volume(mark_vol);
			mark_vol->volume_item = vol_marker;
			mark_vol = NULL;
		}
		if (cd->markdown_content == NULL) {
			cd->markdown_content = subtree;
			if (vol_marker) { vol_marker->next = subtree->down; subtree->down = vol_marker; }
		} else {
			markdown_item *ch = cd->markdown_content->down;
			while ((ch) && (ch->next)) ch = ch->next;
			if (vol_marker) { ch->next = vol_marker; ch = vol_marker; }
			ch->next = subtree->down;
		}
	}

}
#line 1031 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
			DISCARD_TEXT(temp)
		}
	}

	if (cd->markdown_content == NULL) {
		cd->markdown_content = Markdown__new_item(DOCUMENT_MIT);
		cd->empty = TRUE;
	} else {
		InformFlavouredMarkdown__number_headings(cd->markdown_content);
		MarkdownVariations__assign_URLs_to_headings(cd->markdown_content, cd->link_references);
	}
}

#line 1083 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
int DocumentationCompiler__do_not_divide_tree(markdown_item *tree, text_stream *naming) {
	markdown_item *file_marker = Markdown__new_file_marker(Filenames__from_text(naming));
	file_marker->next = tree->down; tree->down = file_marker;
	return TRUE;
}

#line 1089 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
int DocumentationCompiler__divide_tree_by_sections(markdown_item *tree, text_stream *naming) {
	int N = 1, C = 0;
	for (markdown_item *prev_md = NULL, *md = tree->down; md; prev_md = md, md = md->next) {
		if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 1)) {
			C++; N = 1;
			if ((md->next) && (md->next->type == HEADING_MIT) &&
				(Markdown__get_heading_level(md->next) == 2)) {
				
{
#line 1106 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	TEMPORARY_TEXT(leaf)
	for (int i=0; i<Str__len(naming); i++) {
		inchar32_t c = Str__get_at(naming, i);
		if (c == '#') {
			if (C > 0) WRITE_TO(leaf, "%d_", C);
			WRITE_TO(leaf, "%d", N++);
		} else PUT_TO(leaf, c);
	}
	markdown_item *file_marker = Markdown__new_file_marker(Filenames__from_text(leaf));
	DISCARD_TEXT(leaf)
	if (prev_md) prev_md->next = file_marker; else tree->down = file_marker;
	file_marker->next = md;

}
#line 1096 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
				prev_md = md; md = md->next;
			}
		} else if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 2))
			
{
#line 1106 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
	TEMPORARY_TEXT(leaf)
	for (int i=0; i<Str__len(naming); i++) {
		inchar32_t c = Str__get_at(naming, i);
		if (c == '#') {
			if (C > 0) WRITE_TO(leaf, "%d_", C);
			WRITE_TO(leaf, "%d", N++);
		} else PUT_TO(leaf, c);
	}
	markdown_item *file_marker = Markdown__new_file_marker(Filenames__from_text(leaf));
	DISCARD_TEXT(leaf)
	if (prev_md) prev_md->next = file_marker; else tree->down = file_marker;
	file_marker->next = md;

}
#line 1100 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
;
	}
	return TRUE;
}

#line 1120 "inbuild/supervisor-module/Chapter 7/Documentation Compiler.w"
int DocumentationCompiler__divide_tree_by_chapters(markdown_item *tree, text_stream *naming) {
	int N = 1;
	for (markdown_item *prev_md = NULL, *md = tree->down; md; prev_md = md, md = md->next) {
		if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 1)) {
			TEMPORARY_TEXT(leaf)
			for (int i=0; i<Str__len(naming); i++) {
				inchar32_t c = Str__get_at(naming, i);
				if (c == '#') WRITE_TO(leaf, "%d", N++);
				else PUT_TO(leaf, c);
			}
			markdown_item *file_marker = Markdown__new_file_marker(Filenames__from_text(leaf));
			DISCARD_TEXT(leaf)
			if (prev_md) prev_md->next = file_marker; else tree->down = file_marker;
			file_marker->next = md;
		}
	}
	return TRUE;
}

#line 9 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
text_stream DOCF_struct;
text_stream *DOCF = NULL;

#line 12 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
text_stream *DocumentationRenderer__open_subpage(pathname *P, text_stream *leaf) {
	if (P == NULL) return STDOUT;
	if (DOCF) internal_error("nested DC writes");
	filename *F = Filenames__in(P, leaf);
	SVEXPLAIN(2, "(writing documentation to file %f)\n", F);
	DOCF = &DOCF_struct;
	if (STREAM_OPEN_TO_FILE(DOCF, F, UTF8_ENC) == FALSE) {
		SVEXPLAIN(1, "(note: unable to write file %f)\n", F);
		DOCF = NULL;
		return NULL; 
	}
	return DOCF;
}

#line 26 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__close_subpage(void) {
	if (DOCF == NULL) internal_error("no DC page open");
	if (DOCF != STDOUT) STREAM_CLOSE(DOCF);
	DOCF = NULL;
}

#line 45 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__as_HTML(pathname *P, compiled_documentation *cd,
	text_stream *extras, inform_project *proj) {
	if (cd) {
		DocumentationCompiler__watch_image_use(cd);
		text_stream *OUT = DocumentationRenderer__open_subpage(P, cd->contents_URL_pattern);
		if (OUT) {
			markdown_item *md = NULL;
			if ((cd->markdown_content) && (cd->markdown_content->down) &&
				(cd->markdown_content->down->down) &&
				(cd->markdown_content->down->down->type == FILE_MIT)) {
				filename *F = Markdown__get_filename(cd->markdown_content->down->down);
				if (Str__eq(Filenames__get_leafname(F), cd->contents_URL_pattern))
					md = cd->markdown_content->down->down;
			}
			if (cd->duplex_contents_page) {
				InformPages__header(OUT, TL_IS_6056, JAVASCRIPT_FOR_STANDARD_PAGES_IRES, NULL);
				if (DocumentationCompiler__scold(OUT, cd) == FALSE)
					Manuals__duplex_contents_page(OUT, cd);
			} else {
				DocumentationRenderer__render_index_page(OUT, cd, md, extras, proj);
			}
			DocumentationRenderer__close_subpage();
		}
		linked_list *manifest = NEW_LINKED_LIST(cd_manifest_item);
		int vcount = 0;
		for (markdown_item *vol = cd->markdown_content->down; vol; vol = vol->next) {
			vcount++;
			text_stream *home_URL = DocumentationCompiler__home_URL_at_volume_item(vol);
			if (Str__ne(home_URL, cd->contents_URL_pattern)) {
				text_stream *OUT = DocumentationRenderer__open_subpage(P, home_URL);
				if (OUT) {
					text_stream *volume_title = DocumentationCompiler__title_at_volume_item(cd, vol);
					DocumentationRenderer__render_header(OUT, cd->title, volume_title, cd->within_extension);
					HTML_OPEN("div");
					HTML_OPEN_WITH("p", "class=\"extensionsubheading\"");
					WRITE("contents");
					HTML_CLOSE("p");
					HTML_OPEN_WITH("ul", "class=\"extensioncontents\"");
					DocumentationRenderer__render_toc_from(OUT, vol, FALSE);
					DocumentationRenderer__close_subpage();
					HTML_CLOSE("ul");
					HTML_CLOSE("div");
					if ((vol->down) && (vol->down->type == FILE_MIT)) {
						filename *F = Markdown__get_filename(vol->down);
						if (Str__eq(Filenames__get_leafname(F), home_URL)) {
							HTML_TAG("hr");
							HTML_OPEN_WITH("p", "class=\"extensionsubheading\"");
							WRITE("introduction");
							HTML_CLOSE("p");
							HTML_OPEN_WITH("div", "class=\"markdowncontent\"");
							DocumentationRenderer__render_extended(OUT, cd, vol->down);
							HTML_CLOSE("div");
						}
					}
				}
			}
			for (markdown_item *prev_md = NULL, *md = vol->down; md; prev_md = md, md = md->next)
				if (md->type == FILE_MIT) {
					filename *F = Markdown__get_filename(md);
					if (Str__ne(Filenames__get_leafname(F), home_URL)) {
						cd_manifest_item *item = CREATE(cd_manifest_item);
						item->source = F;
						item->label = TL_IS_6057;
						item->title = TL_IS_6058;
						if ((md->down) && (md->down->type == HEADING_MIT))
							item->title = Str__duplicate(md->down->stashed);
						match_results mr = Regexp__create_mr();
						if ((Regexp__match(&mr, item->title, U"Chapter (%C+):%c*")) ||
							(Regexp__match(&mr, item->title, U"Section (%C+):%c*"))) {
							item->label = Str__duplicate(mr.exp[0]);
						}
						Regexp__dispose_of(&mr);
						ADD_TO_LINKED_LIST(item, cd_manifest_item, manifest);
						text_stream *OUT = DocumentationRenderer__open_subpage(P, Filenames__get_leafname(F));
						if (OUT) {
							DocumentationRenderer__render_chapter_page(OUT, cd, prev_md, md, md->next, vcount);
							DocumentationRenderer__close_subpage();
						}
					}
				}
		}
		IFM_example *egc;
		LOOP_OVER_LINKED_LIST(egc, IFM_example, cd->examples) {
			OUT = DocumentationRenderer__open_subpage(P, egc->URL);
			if (OUT) {
				DocumentationRenderer__render_example_page(OUT, cd, egc);
				DocumentationRenderer__close_subpage();
			}
		}
		cd_volume *primary = NULL;
		cd_volume *secondary = NULL;
		cd_volume *vol;
		LOOP_OVER_LINKED_LIST(vol, cd_volume, cd->volumes) {
			if (primary == NULL) primary = vol;
			else if (secondary == NULL) secondary = vol;
		}
		for (int ix=0; ix<NO_CD_INDEXES; ix++)
			if (cd->include_index[ix]) {
				text_stream *OUT = DocumentationRenderer__open_subpage(P, cd->index_URL_pattern[ix]);
				if (OUT) {
					if (cd->duplex_contents_page) {
						InformPages__header(OUT, TL_IS_6059, JAVASCRIPT_FOR_STANDARD_PAGES_IRES, NULL);
						Manuals__midnight_banner_for_indexes(OUT, cd, cd->index_title[ix]);
					} else {
						DocumentationRenderer__render_header(OUT, cd->title, cd->index_title[ix], cd->within_extension);
					}
					switch (ix) {
						case GENERAL_INDEX:
							Indexes__write_general_index(OUT, cd);
							break;
						case NUMERICAL_EG_INDEX:
							DocumentationRenderer__render_eg_index(OUT, (primary)?(primary->volume_item):NULL);
							break;
						case THEMATIC_EG_INDEX:
							DocumentationRenderer__render_eg_index(OUT, (secondary)?(secondary->volume_item):NULL);
							break;
						case ALPHABETICAL_EG_INDEX:
							Indexes__write_example_index(OUT, cd);
							break;
					}
					DocumentationRenderer__render_footer(OUT);
					DocumentationRenderer__close_subpage();
				}
			}
		if (Str__len(cd->xrefs_file_pattern) > 0) {
			filename *XF = Filenames__in(P, cd->xrefs_file_pattern);
			text_stream XR_struct;
			text_stream *XR = &XR_struct;
			if (STREAM_OPEN_TO_FILE(XR, XF, UTF8_ENC)) {
				markdown_item *latest_file = NULL;
				DocumentationRenderer__list_tags(XR, cd->markdown_content, &latest_file);
				STREAM_CLOSE(XR);
			}
		}
		if (Str__len(cd->manifest_file_pattern) > 0) {
			filename *MF = Filenames__in(P, cd->manifest_file_pattern);
			text_stream M_struct;
			text_stream *M = &M_struct;
			if (STREAM_OPEN_TO_FILE(M, MF, UTF8_ENC)) {
				cd_manifest_item *item;
				LOOP_OVER_LINKED_LIST(item, cd_manifest_item, manifest)
					WRITE_TO(M, "%f: %S  %S\n", item->source, item->label, item->title);
				STREAM_CLOSE(M);
			}
		}
		cd_image *cdim;
		LOOP_OVER_LINKED_LIST(cdim, cd_image, cd->images)
			if (cdim->used) {
				pathname *Q = P;
				if (Str__len(cdim->prefix) > 0) Q = Pathnames__down(Q, cdim->prefix);
				Pathnames__create_in_file_system(Q);
				filename *T = Filenames__in(Q, cdim->final_leafname);
				BinaryFiles__copy(cdim->source, T, TRUE);
			}
	}
}

#line 205 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_eg_index(OUTPUT_STREAM, markdown_item *md) {
	markdown_item *pending_chapter = NULL, *pending_section = NULL;
	if (md) DocumentationRenderer__render_eg_index_r(OUT, md, &pending_chapter, &pending_section);
}

#line 210 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_eg_index_r(OUTPUT_STREAM, markdown_item *md,
	markdown_item **pending_chapter, markdown_item **pending_section) {
	if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 1)) {
		*pending_chapter = md;
		*pending_section = NULL;
	}
	if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 2)) {
		*pending_section = md;
	}
	if (md->type == INFORM_EXAMPLE_HEADING_MIT) {
		if (*pending_chapter) {
			Markdown__render_extended(OUT, *pending_chapter, InformFlavouredMarkdown__variation());
			*pending_chapter = NULL;
		}
		if (*pending_section) {
			Markdown__render_extended(OUT, *pending_section, InformFlavouredMarkdown__variation());
			*pending_section = NULL;
		}
		Markdown__render_extended(OUT, md, InformFlavouredMarkdown__variation());
	}
	for (markdown_item *ch = md->down; ch; ch = ch->next)
		DocumentationRenderer__render_eg_index_r(OUT, ch, pending_chapter, pending_section);
}

#line 235 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__list_tags(OUTPUT_STREAM, markdown_item *md,
	markdown_item **latest_file) {
	if (md->type == FILE_MIT) *latest_file = md;
	if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 2)) {
		TEMPORARY_TEXT(sname)
		WRITE_TO(sname, "%S", md->stashed);
		if (Str__begins_with(sname, TL_IS_6060)) Str__delete_n_characters(sname, 8);
		int N = DocumentationRenderer__list_actual_tags(OUT, md->down, 1);
		N += DocumentationRenderer__list_actual_tags(OUT, md->down, 2);
		if (N > 0) {
			WRITE("_ ");
			filename *F = Markdown__get_filename(*latest_file);
			Filenames__write_unextended_leafname(OUT, F);
			WRITE(" \"");
			for (int i=0; i<Str__len(sname); i++) {
				inchar32_t c = Str__get_at(sname, i);
				if (c == ':') break;
				PUT(c);
			}
			WRITE("\" \"");
			for (int i=0, colon_count=0; i<Str__len(sname); i++) {
				inchar32_t c = Str__get_at(sname, i);
				if ((c == ':') && (colon_count++ == 0)) { PUT('.'); }
				else { PUT(c); }
			}
			WRITE("\"\n");
		}
	}
	for (markdown_item *ch = md->down; ch; ch = ch->next)
		DocumentationRenderer__list_tags(OUT, ch, latest_file);
}

#line 267 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
int DocumentationRenderer__list_actual_tags(OUTPUT_STREAM, markdown_item *md, int pass) {
	int t = 0;
	for (; md; md = md->next) {
		if (md->type == HEADING_MARKER_MIT) {
			int phrasal = FALSE;
			if ((Str__begins_with(md->stashed, TL_IS_6061)) || (Str__begins_with(md->stashed, TL_IS_6062)))
				phrasal = TRUE;
			if (((pass == 1) && (phrasal == FALSE)) ||
				((pass == 2) && (phrasal == TRUE))) {
				t++;
				WRITE("%S ", md->stashed);
			}
		}
		if (md->down) t += DocumentationRenderer__list_actual_tags(OUT, md->down, pass);
	}
	return t;
}

#line 285 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_index_page(OUTPUT_STREAM, compiled_documentation *cd,
	markdown_item *md, text_stream *extras, inform_project *proj) {
	DocumentationRenderer__render_header(OUT, cd->title, NULL, cd->within_extension);
	if (cd->associated_extension) {
		DocumentationRenderer__render_extension_details(OUT, cd, cd->associated_extension, proj);
		HTML_TAG("hr");
	}

	if (DocumentationCompiler__scold(OUT, cd) == FALSE) {
		if (cd->empty) {
			HTML_OPEN("p");
			InformFlavouredMarkdown__render_text(OUT, TL_IS_6063);
			HTML_CLOSE("p");
		} else {
			if (LinkedLists__len(cd->volumes) == 1) {
				if (DocumentationRenderer__lowest_h(cd->markdown_content) <= 2) {
					DocumentationRenderer__render_toc(OUT, cd);
					HTML_TAG("hr");
				}
			} else {
				HTML_OPEN("p");
				InformFlavouredMarkdown__render_text(OUT, TL_IS_6064);
				HTML_CLOSE("p");
				HTML_OPEN("ul");
				cd_volume *vol;
				LOOP_OVER_LINKED_LIST(vol, cd_volume, cd->volumes) {
					HTML_OPEN_WITH("li", "class=\"exco1\"");
					HTML_OPEN_WITH("a", "style=\"text-decoration: none\" href=\"%S\"",
						vol->home_URL);
					InformFlavouredMarkdown__render_text(OUT, vol->title);
					HTML_CLOSE("a");
					HTML_CLOSE("li");
				}
				DocumentationRenderer__render_toc_indexes(OUT, cd);
				HTML_CLOSE("ul");
				HTML_TAG("hr");
			}

			if (md) {
				HTML_OPEN_WITH("div", "class=\"markdowncontent\"");
				HTML_OPEN("h3");
				WRITE("Documentation");
				HTML_CLOSE("h3");
				DocumentationRenderer__render_extended(OUT, cd, md);
				HTML_CLOSE("div");
			}
		}
		WRITE("%S", extras);
	}

	
{
#line 343 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	HTML_TAG("hr")
	HTML_OPEN("p")
	HTML_OPEN("em");

}
#line 335 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
	WRITE("These documentation pages are first generated when an extension is "
		"installed, and refreshed each time the project successfully translates.");
	
{
#line 348 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	HTML_CLOSE("em");
	HTML_CLOSE("p");

}
#line 338 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
	DocumentationRenderer__render_footer(OUT);
}

#line 354 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_example_page(OUTPUT_STREAM, compiled_documentation *cd,
	IFM_example *egc) {
	TEMPORARY_TEXT(title)
	WRITE_TO(title, "Example %S", egc->insignia);
	if ((cd->associated_extension) || (cd->within_extension))
		DocumentationRenderer__render_header(OUT, cd->title, title, cd->within_extension);
	else
		InformPages__header(OUT, title, JAVASCRIPT_FOR_ONE_EXTENSION_IRES, NULL);
	DISCARD_TEXT(title)
	DocumentationRenderer__render_example(OUT, cd, egc);
	DocumentationRenderer__render_footer(OUT);
}

#line 367 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_chapter_page(OUTPUT_STREAM, compiled_documentation *cd,
	markdown_item *prev_file, markdown_item *file_marker, markdown_item *next_file,
	int vcount) {
	TEMPORARY_TEXT(title)
	DocumentationRenderer__file_title(title, file_marker);
	if (cd->duplex_contents_page) {
		InformPages__header(OUT, title, JAVASCRIPT_FOR_ONE_EXTENSION_IRES, NULL);
		Manuals__midnight_section_title(OUT, cd, Markdown__get_filename(prev_file),
			title, Markdown__get_filename(next_file));
		if (vcount == 1) {
			HTML_OPEN_WITH("div", "class=\"duplexleftpage\"");
		} else {
			HTML_OPEN_WITH("div", "class=\"duplexrightpage\"");
		}
	} else {
		DocumentationRenderer__render_header(OUT, cd->title, title, cd->within_extension);
	}
	DISCARD_TEXT(title)
	HTML_OPEN_WITH("div", "class=\"markdowncontent\"");
	HTML__comment(OUT, TL_IS_6065);
	
{
#line 412 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	markdown_item *head = file_marker->down;
	if ((head) && (head->type == HEADING_MIT) &&
		(Markdown__get_heading_level(head) == 1)) {
		if ((head->next) && (head->next->type == HEADING_MIT) &&
			(Markdown__get_heading_level(head->next) == 2))
			head = head->next;
	}
	text_stream *title = DocumentationRenderer__file_title_as_text(head);
	int cn = 0, sn = 0;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, title, U"Section (%d+).(%d+): (%c+)")) {
		cn = Str__atoi(mr.exp[0], 0);
		sn = Str__atoi(mr.exp[1], 0);
		title = mr.exp[2];
	} else if (Regexp__match(&mr, title, U"Chapter (%d+): (%c+)")) {
		cn = Str__atoi(mr.exp[0], 0);
		sn = 1;
		title = mr.exp[1];
	}
	TEMPORARY_TEXT(comm)
	WRITE_TO(comm, "SEARCH TITLE \"%S\"", title);
	HTML__comment(OUT, comm);
	Str__clear(comm);
	WRITE_TO(comm, "SEARCH SECTION \"%d.%d\"", cn, sn);
	HTML__comment(OUT, comm);
	Str__clear(comm);
	WRITE_TO(comm, "SEARCH SORT \"%03d-%03d-%03d-%03d\"", vcount, cn, sn, 0);
	HTML__comment(OUT, comm);
	DISCARD_TEXT(comm)
	Regexp__dispose_of(&mr);

}
#line 387 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
	DocumentationRenderer__render_extended(OUT, cd, file_marker);
	HTML__comment(OUT, TL_IS_6066);
	HTML_CLOSE("div");
	
{
#line 343 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	HTML_TAG("hr")
	HTML_OPEN("p")
	HTML_OPEN("em");

}
#line 391 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
	if (prev_file) {
		WRITE(" &bull; ");
		HTML_OPEN_WITH("a", "href=\"%f\"", Markdown__get_filename(prev_file));
		DocumentationRenderer__file_title(OUT, prev_file);
		HTML_CLOSE("a");
	}
	if (next_file) {
		WRITE(" &bull; ");
		HTML_OPEN_WITH("a", "href=\"%f\"", Markdown__get_filename(next_file));
		DocumentationRenderer__file_title(OUT, next_file);
		HTML_CLOSE("a");
	}
	
{
#line 348 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	HTML_CLOSE("em");
	HTML_CLOSE("p");

}
#line 404 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
	if (cd->duplex_contents_page) {
		HTML_CLOSE("div");
	}
	DocumentationRenderer__render_footer(OUT);
}

#line 444 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__file_title(OUTPUT_STREAM, markdown_item *file_marker) {
	if ((file_marker->down) && (file_marker->down->type == HEADING_MIT))
		InformFlavouredMarkdown__render_text(OUT, file_marker->down->stashed);
	else
		WRITE("Preface");
}

#line 451 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
text_stream *DocumentationRenderer__file_title_as_text(markdown_item *head) {
	if ((head) && (head->type == HEADING_MIT))
		return head->stashed;
	else
		return TL_IS_6067;
}

#line 461 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_header(OUTPUT_STREAM, text_stream *title, text_stream *ptitle,
	inform_extension *within) {
	InformPages__header(OUT, title, JAVASCRIPT_FOR_ONE_EXTENSION_IRES, NULL);
	ExtensionWebsite__add_home_breadcrumb(NULL);
	if (within) {
		ExtensionWebsite__add_breadcrumb(within->as_copy->edition->work->title,
			TL_IS_6068);
	}
	ExtensionWebsite__add_breadcrumb(title, TL_IS_6069);
	if (Str__len(ptitle) > 0) ExtensionWebsite__add_breadcrumb(ptitle, NULL);
	ExtensionWebsite__titling_and_navigation(OUT,
		TL_IS_6070);
}

#line 475 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_footer(OUTPUT_STREAM) {
	InformPages__footer(OUT);
}

#line 483 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_extension_details(OUTPUT_STREAM,
	compiled_documentation *cd, inform_extension *E, inform_project *proj) {
	inbuild_edition *edition = E->as_copy->edition;
	inbuild_work *work = edition->work;

	HTML_OPEN_WITH("p", "class=\"extensionsubheading\"");
	WRITE("about this extension");
	HTML_CLOSE("p");

	HTML_OPEN("p");
	WRITE("This is ");
	Works__write_to_HTML_file(OUT, work, TRUE);
	semantic_version_number V = E->as_copy->edition->version;
	if (VersionNumbers__is_null(V)) WRITE(", which gives no version number");
	else WRITE(", version %v", &V);
	WRITE(".");

	if (Str__len(E->extra_credit_as_lexed) > 0) {
		WRITE(" &quot;");
		InformFlavouredMarkdown__render_text(OUT, E->extra_credit_as_lexed);
		WRITE(" &quot;");
	}

	if (Str__len(E->rubric_as_lexed) > 0) {
		WRITE(" The author gives this summary description:");
	}
	HTML_CLOSE("p");

	if (Str__len(E->rubric_as_lexed) > 0) {
		HTML_OPEN("blockquote");
		HTML_OPEN("em");
		InformFlavouredMarkdown__render_text(OUT, E->rubric_as_lexed);
		HTML_CLOSE("em");
		HTML_CLOSE("blockquote");
	}

	HTML_OPEN("p");
	WRITE("This page is for Inform authors wanting to use the extension.");
	if (cd->compiled_from_extension_scrap == FALSE) {
		WRITE(" If you want to maintain or modify it, you can also ");
		HTML_OPEN_WITH("a", "href=\"metadata.html\" class=\"registrycontentslink\"");
		WRITE("see technical metadata in JSON format");
		HTML_CLOSE("a");
		if ((proj) && (LinkedLists__len(cd->cases) > 0)) {
			WRITE(", or ");
			HTML_OPEN_WITH("a", "href=\"testing.html\" class=\"registrycontentslink\"");
			WRITE("run its %d test case(s)", LinkedLists__len(cd->cases));
			HTML_CLOSE("a");
		}

		int kc = 0;
		linked_list *L = NEW_LINKED_LIST(inbuild_nest);
		inbuild_nest *N = Extensions__materials_nest(E);
		ADD_TO_LINKED_LIST(N, inbuild_nest, L);
		inbuild_requirement *req;
		LOOP_OVER_LINKED_LIST(req, inbuild_requirement, E->kits) {
			inform_kit *K = Kits__find_by_name(req->work->raw_title, L, NULL);
			if (K) {
				if (kc++ == 0) WRITE(", or look at the Inter code it contains, in ");
				else WRITE(" or ");
				HTML_OPEN_WITH("a", "href=\"%S/index.html\" class=\"registrycontentslink\"",
					K->as_copy->edition->work->title);
				WRITE("%S", K->as_copy->edition->work->title);
				HTML_CLOSE("a");
			}
		}
		WRITE(".");
	}
	HTML_CLOSE("p");

	compatibility_specification *C = E->as_copy->edition->compatibility;
	if (Str__len(C->parsed_from) > 0) {
		HTML_OPEN_WITH("p", "class=\"extensionsubheading\"");
		WRITE("compatibility");
		HTML_CLOSE("p");
		HTML_OPEN("p");
		WRITE("The extension says that it is &quot;");
		TEMPORARY_TEXT(proviso)
		WRITE_TO(proviso, "%S", C->parsed_from);
		if ((Str__get_first_char(proviso) == '(') &&
			(Str__get_last_char(proviso) == ')')) {
			Str__delete_first_character(proviso);
			Str__delete_last_character(proviso);
		}
		InformFlavouredMarkdown__render_text(OUT, proviso);
		DISCARD_TEXT(proviso)
		WRITE("&quot;. It can be used only if the choices you made on the Settings ");
		WRITE("panel for your project match this.");
		HTML_CLOSE("p");
	}
}

#line 579 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_toc(OUTPUT_STREAM, compiled_documentation *cd) {
	HTML_OPEN("div");
	HTML_OPEN_WITH("p", "class=\"extensionsubheading\"");
	WRITE("contents");
	HTML_CLOSE("p");
	HTML_OPEN_WITH("ul", "class=\"extensioncontents\"");
	int include_examples = TRUE;
	if (cd->include_index[NUMERICAL_EG_INDEX]) include_examples = FALSE;
	if (LinkedLists__len(cd->volumes) > 1) {
		for (markdown_item *vol = cd->markdown_content->down; vol; vol = vol->next) {
			HTML_OPEN_WITH("li", "class=\"exco0\"");
			HTML_OPEN("b");
			WRITE("%S", vol->stashed);
			HTML_CLOSE("b");
			HTML_OPEN_WITH("ul", "class=\"extensioncontents\"");
			DocumentationRenderer__render_toc_from(OUT, vol, include_examples);
			HTML_CLOSE("ul");
			HTML_CLOSE("li");
		}
	} else {
		DocumentationRenderer__render_toc_from(OUT, cd->markdown_content, include_examples);
	}

	DocumentationRenderer__render_toc_indexes(OUT, cd);

	HTML_CLOSE("ul");
	HTML_CLOSE("div");
}

#line 608 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_toc_indexes(OUTPUT_STREAM, compiled_documentation *cd) {
	for (int ix=0; ix<NO_CD_INDEXES; ix++)
		if (cd->include_index[ix]) {
			HTML_OPEN_WITH("li", "class=\"exco1\"");
			HTML_OPEN("b");
			HTML_OPEN_WITH("a", "style=\"text-decoration: none\" href=\"%S\"",
				cd->index_URL_pattern[ix]);
			WRITE("%S", cd->index_title[ix]);
			HTML_CLOSE("a");
			HTML_CLOSE("b");
			HTML_CLOSE("li");
		}
}

#line 622 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__link_to(OUTPUT_STREAM, markdown_item *md) {
	if (md->type != HEADING_MIT) internal_error("not a heading");
	text_stream *ch = MarkdownVariations__URL_for_heading(md);
	HTML_OPEN_WITH("a", "style=\"text-decoration: none\" href=%S", ch);
}

#line 628 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
int DocumentationRenderer__lowest_h(markdown_item *md) {
	int L = 10;
	if (md->type == HEADING_MIT) L = Markdown__get_heading_level(md);
	for (markdown_item *ch = md->down; ch; ch = ch->next)
		if (DocumentationRenderer__lowest_h(ch) < L)
			L = DocumentationRenderer__lowest_h(ch);
	return L;
}

#line 637 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_toc_from(OUTPUT_STREAM, markdown_item *md,
	int include_examples) {
	int min_L = DocumentationRenderer__lowest_h(md);
	DocumentationRenderer__render_toc_r(OUT, md, 0, min_L, include_examples);
}

#line 643 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_toc_r(OUTPUT_STREAM, markdown_item *md,
	int L, int min_L, int include_examples) {
	int adjustment = 0;
	if (min_L == 2) adjustment = 1;
	if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) <= 2)) {
		HTML_OPEN_WITH("li", "class=\"exco%d\"", Markdown__get_heading_level(md) - adjustment);
		HTML__begin_span(OUT, TL_IS_6071);
		HTML_OPEN("b");
		DocumentationRenderer__link_to(OUT, md);
		for (markdown_item *ch = md->down; ch; ch = ch->next)
			DocumentationRenderer__render_extended(OUT, NULL, ch);
		HTML_CLOSE("a");
		HTML_CLOSE("b");
		HTML__end_span(OUT);
		HTML_CLOSE("li");
		WRITE("\n");
	}
	if ((md->type == INFORM_EXAMPLE_HEADING_MIT) && (include_examples)) {
		HTML_OPEN_WITH("li", "class=\"exco%d\"", L - adjustment);
		IFM_example *E = RETRIEVE_POINTER_IFM_example(md->user_state);
		TEMPORARY_TEXT(link)
		WRITE_TO(link, "style=\"text-decoration: none\" href=\"%S#eg%S\"",
			E->URL, E->insignia);
		HTML__begin_span(OUT, TL_IS_6072);
		HTML_OPEN_WITH("a", "%S", link);
		WRITE("Example %S &mdash; ", E->insignia);
		InformFlavouredMarkdown__render_text(OUT, E->name);
		HTML_CLOSE("a");
		HTML__end_span(OUT);
		DISCARD_TEXT(link)
		HTML_CLOSE("li");
		WRITE("\n");
	}
	for (markdown_item *ch = md->down; ch; ch = ch->next)
		DocumentationRenderer__render_toc_r(OUT, ch, L+1, min_L, include_examples);
}

#line 680 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_example(OUTPUT_STREAM, compiled_documentation *cd,
	IFM_example *egc) {
	markdown_item *alt_EN = egc->header;
	if (alt_EN == NULL) {
		WRITE("Example %d is missing", egc->number);
	} else {
		IFM_example *E = RETRIEVE_POINTER_IFM_example(alt_EN->user_state);
		HTML_OPEN_WITH("div", "class=\"markdowncontent\"");
		InformFlavouredMarkdown__render_example_heading(OUT, E, NULL);
		HTML__comment(OUT, TL_IS_6073);
		
{
#line 735 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	int en = 0;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, egc->insignia, U"%d+"))
		en = Str__atoi(egc->insignia, 0);
	TEMPORARY_TEXT(comm)
	WRITE_TO(comm, "SEARCH TITLE \"%S\"", egc->name);
	HTML__comment(OUT, comm);
	Str__clear(comm);
	WRITE_TO(comm, "SEARCH SECTION \"Example %S\"", egc->insignia);
	HTML__comment(OUT, comm);
	Str__clear(comm);
	WRITE_TO(comm, "SEARCH SORT \"%03d-%03d-%03d-%03d\"", 3, en, 0, 0);
	HTML__comment(OUT, comm);
	DISCARD_TEXT(comm)
	Regexp__dispose_of(&mr);

}
#line 690 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
		
{
#line 719 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	if (FALSE) {
		TEMPORARY_TEXT(eg_comment)
		WRITE_TO(eg_comment, "START EXAMPLE \"%S: %S\" \"eganchor%S\"",
			egc->insignia, egc->name, egc->insignia);
		HTML__comment(OUT, eg_comment);
		DISCARD_TEXT(eg_comment)
		HTML_OPEN_WITH("a", "id=\"eganchor%S\"", egc->insignia);
		HTML_CLOSE("a");
	}

}
#line 691 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
		markdown_item *passage_node = alt_EN->down;
		while (passage_node) {
			DocumentationRenderer__render_extended(OUT, cd, passage_node);
			passage_node = passage_node->next;
		}
		
{
#line 730 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	if (FALSE) {
		HTML__comment(OUT, TL_IS_6075);
	}

}
#line 697 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
		HTML__comment(OUT, TL_IS_6074);
		HTML_CLOSE("div");
		
{
#line 343 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	HTML_TAG("hr")
	HTML_OPEN("p")
	HTML_OPEN("em");

}
#line 700 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
		markdown_item *origin = (egc->cue)?(egc->cue->down):NULL;
		while ((origin) && (origin->type == HEADING_MARKER_MIT)) origin = origin->next;
		if (origin) {
			WRITE("This example is drawn from ");
			DocumentationRenderer__link_to(OUT, egc->cue);
			DocumentationRenderer__render_extended(OUT, cd, origin);
			HTML_CLOSE("a");
		}
		
{
#line 348 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
	HTML_CLOSE("em");
	HTML_CLOSE("p");

}
#line 709 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
;
	}
}

#line 752 "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w"
void DocumentationRenderer__render_extended(OUTPUT_STREAM, compiled_documentation *cd,
	markdown_item *md) {
	if ((cd) && (cd->compiled_from_extension_scrap))
		Markdown__render_bodied_extended(OUT, md,
			InformFlavouredMarkdown__variation());
	else
		Markdown__render_extended(OUT, md,
			InformFlavouredMarkdown__variation());
}

#line 8 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__duplex_contents_page(OUTPUT_STREAM, compiled_documentation *cd) {
	Manuals__write_javascript_for_contents_buttons(OUT, cd);
	HTML_OPEN_WITH("div", "class=\"midnight\"");
	HTML_OPEN_WITH("table", "cellspacing=\"3\" border=\"0\" width=\"100%%\"");
	HTML_OPEN("tr");
	HTML_OPEN_WITH("td", "style=\"width:80px; height:120px;\"");
	HTML_TAG_WITH("img", "src=\"inform:/doc_images/wwi_cover@2x.png\" class=\"thinbordered\" style=\"width:80px; height:120px;\"");
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "style=\"width:80px; height:120px;\"");
	HTML_TAG_WITH("img", "src=\"inform:/doc_images/irb_cover@2x.png\" class=\"thinbordered\" style=\"width:80px; height:120px;\"");
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "style=\"width:100%%;\"");
	HTML_OPEN_WITH("div", "class=\"headingboxhigh\"");
	HTML_OPEN_WITH("div", "class=\"headingtext\"");
	WRITE("Documentation");
	HTML_CLOSE("div");
	HTML_OPEN_WITH("div", "class=\"headingrubric\"");
	WRITE("Two complete books about Inform:");
	HTML_TAG("br");
	WRITE("<i>Writing with Inform</i>, a comprehensive introduction");
	HTML_TAG("br");
	WRITE("<i>The Inform Recipe Book</i>, practical solutions for authors to use");
	HTML_CLOSE("div");
	HTML_CLOSE("div");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML_CLOSE("table");
	TEMPORARY_TEXT(title)
	WRITE_TO(title, "Contents");
	int column = 0;
	cd_volume *volumes[2] = { NULL, NULL };
	cd_volume *V;
	LOOP_OVER_LINKED_LIST(V, cd_volume, cd->volumes) {
		volumes[column++] = V;
		if (column == 2) break;
	}
	HTML_OPEN_WITH("table", "class=\"fullwidth\"");
	for (column=0; column<2; column++)
		if (volumes[column])
			
{
#line 55 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
	if (column == 0) HTML_OPEN_WITH("td", "class=\"midnightlefthalfpage\"")
	else HTML_OPEN_WITH("td", "class=\"midnightrighthalfpage\"");
	
{
#line 68 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
	cd_volume *V = volumes[column];

	TEMPORARY_TEXT(extra)
	Manuals__all_extras_link(extra, V->label);
	Manuals__midnight_contents_column_banner(OUT, V->title, V, extra);
	DISCARD_TEXT(extra)

	int extra_count = 0;
	Manuals__duplex_r(OUT, V->volume_item, column, &extra_count);
	if (extra_count > 0) HTML__end_div(OUT);

	for (int ix=0; ix<NO_CD_INDEXES; ix++)
		if (((column == 0) && ((ix == 1) || (ix == 3))) ||
			((column == 1) && ((ix == 0) || (ix == 2))))
			if (cd->include_index[ix]) {
				Manuals__mc_link_A(OUT, cd->index_URL_pattern[ix], cd->index_title[ix]);
			}

	WRITE("\n");

}
#line 57 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
;
	HTML_CLOSE("td");

}
#line 47 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
;
	HTML_CLOSE("table");

	DISCARD_TEXT(title)
	HTML_CLOSE("div");
}

#line 91 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__midnight_contents_column_banner(OUTPUT_STREAM, text_stream *title, cd_volume *V, text_stream *extra) {
	HTML_OPEN_WITH("table", "class=\"fullwidth midnightblack\"");
	HTML_OPEN("tr");
	HTML_OPEN_WITH("td", "class=\"midnightbannerleftcell\"");
	WRITE("%S", extra);
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "class=\"midnightbannercentrecell\"");
	HTML_OPEN_WITH("span", "class=\"midnightbannertext\"");
	WRITE("%S", title);
	HTML_CLOSE("span");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML_CLOSE("table");
}

#line 106 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__duplex_r(OUTPUT_STREAM, markdown_item *md, int column, int *extra_count) {
	if (md == NULL) return;
	if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 1)) {
		if (*extra_count > 0) HTML__end_div(OUT);
		int id = column*1000 + (*extra_count)++;
		HTML_OPEN_WITH("p", "class=\"midnightcontentsA\"");
		Manuals__extra_link(OUT, id);
		DocumentationRenderer__link_to(OUT, md);
		for (markdown_item *ch = md->down; ch; ch = ch->next)
			Markdown__render_extended(OUT, ch, InformFlavouredMarkdown__variation());
		HTML_CLOSE("a");
		HTML_CLOSE("p");
		Manuals__extra_div_open(OUT, id);
	}
	if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 2)) {
		HTML_OPEN_WITH("p", "class=\"midnightcontentsB\"");
		DocumentationRenderer__link_to(OUT, md);
		for (markdown_item *ch = md->down; ch; ch = ch->next)
			Markdown__render_extended(OUT, ch, InformFlavouredMarkdown__variation());
		HTML_CLOSE("a");
		HTML_CLOSE("p");
	}
	for (markdown_item *ch = md->down; ch; ch = ch->next)
		Manuals__duplex_r(OUT, ch, column, extra_count);
}

#line 137 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__extra_div_open(OUTPUT_STREAM, int id) {
	HTML_OPEN_WITH("div", "id=\"extra%d\" style=\"display: none;\"", id);
}

#line 144 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__extra_icon(OUTPUT_STREAM, text_stream *name) {
	WRITE("inform:/doc_images/%S.png", name);
}

#line 148 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__extra_link(OUTPUT_STREAM, int id) {
	TEMPORARY_TEXT(onclick)
	WRITE_TO(onclick, "showExtra('extra%d', 'plus%d'); return false;", id, id);
	HTML__begin_link_with_class_onclick(OUT, NULL, TL_IS_6076, onclick);
	DISCARD_TEXT(onclick)
	TEMPORARY_TEXT(details)
	WRITE_TO(details, "alt=\"show\" id=\"plus%d\" src=\"", id);
	Manuals__extra_icon(details, TL_IS_6077);
	WRITE_TO(details, "\"");
	HTML__tag(OUT, "img", details);
	DISCARD_TEXT(details)
	HTML_CLOSE("a");
	WRITE("&#160;");
}

#line 163 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__all_extras_link(OUTPUT_STREAM, text_stream *from) {
	WRITE("&#160;");
	TEMPORARY_TEXT(onclick)
	WRITE_TO(onclick, "showExtra%S(); return false;", from);
	HTML__begin_link_with_class_onclick(OUT, NULL, TL_IS_6078, onclick);
	DISCARD_TEXT(onclick)
	TEMPORARY_TEXT(details)
	WRITE_TO(details, "alt=\"show\" id=\"plus%S\" src=\"", from);
	Manuals__extra_icon(details, TL_IS_6079);
	WRITE_TO(details, "\"");
	HTML__tag(OUT, "img", details);
	DISCARD_TEXT(details)
	HTML_CLOSE("a");
}

#line 182 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__mc_link_A(OUTPUT_STREAM, text_stream *to, text_stream *text) {
	HTML_OPEN_WITH("p", "class=\"midnightcontentsA\"");
	Indexes__general_link(OUT, TL_IS_6080, to, text);
	HTML_CLOSE("p");
}

#line 188 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__mc_link_B(OUTPUT_STREAM, text_stream *to, text_stream *text) {
	HTML_OPEN_WITH("p", "class=\"midnightcontentsB\"");
	Indexes__general_link(OUT, TL_IS_6081, to, text);
	HTML_CLOSE("p");
}

#line 194 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__midnight_section_title(text_stream *OUT, compiled_documentation *cd,
	filename *linkleft, text_stream *title, filename *linkright) {
	HTML__begin_div_with_class_S(OUT, TL_IS_6082, __FILE__, __LINE__);
	TEMPORARY_TEXT(lf)
	TEMPORARY_TEXT(rf)
	WRITE_TO(lf, "%/f", linkleft);
	WRITE_TO(rf, "%/f", linkright);
	Manuals__midnight_banner(OUT, cd,
		title, cd->contents_URL_pattern, lf, rf);
	HTML__end_div(OUT);
	DISCARD_TEXT(lf)
	DISCARD_TEXT(rf)
}

#line 209 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__image_with_id(OUTPUT_STREAM, text_stream *name, text_stream *id) {
	TEMPORARY_TEXT(details)
	WRITE_TO(details, "alt=\"%S\" src=\"inform:/doc_images/%S\" id=\"%S\"", name, name, id);
	HTML__tag(OUT, "img", details);
	DISCARD_TEXT(details)
}

#line 216 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__midnight_banner_for_indexes(text_stream *OUT, compiled_documentation *cd,
	text_stream *title) {
	Manuals__midnight_banner(OUT, cd, title, NULL, NULL, NULL);
}

#line 221 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__midnight_banner(OUTPUT_STREAM, compiled_documentation *cd, text_stream *title,
	text_stream *linkcentre, text_stream *linkleft, text_stream *linkright) {
	HTML_OPEN_WITH("div", "class=\"midnight\"");
	TEMPORARY_TEXT(url)
	WRITE_TO(url, "%S", cd->contents_URL_pattern);
	HTML_OPEN_WITH("table", "class=\"fullwidth midnightblack\"");
	HTML_OPEN("tr");
	HTML_OPEN_WITH("td", "class=\"midnightbannerleftcell\"");
	if (Str__len(linkleft) > 0) {
		TEMPORARY_TEXT(img)
		Manuals__image_with_id(img, TL_IS_6083, TL_IS_6084);
		Indexes__general_link(OUT, TL_IS_6085, linkleft, img);
		DISCARD_TEXT(img)
	}
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "class=\"midnightbannercentrecell\"");
	if (Str__len(linkcentre) > 0) HTML__begin_link_with_class(OUT, TL_IS_6086, url);
	HTML_OPEN_WITH("span", "class=\"midnightbannertext\"");
	WRITE("%S", title);
	HTML_CLOSE("span");
	if (Str__len(linkcentre) > 0) HTML__end_link(OUT);
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "class=\"midnightbannerrightcell\"");
	TEMPORARY_TEXT(img)
	Manuals__image_with_id(img, TL_IS_6087, TL_IS_6088);
	Indexes__general_link(OUT, TL_IS_6089, url, img);
	DISCARD_TEXT(img)
	if (Str__len(linkright) > 0) {
		TEMPORARY_TEXT(img)
		Manuals__image_with_id(img, TL_IS_6090, TL_IS_6091);
		Indexes__general_link(OUT, TL_IS_6092, linkright, img);
		DISCARD_TEXT(img)
	}
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML_CLOSE("table");
	DISCARD_TEXT(url)
	HTML_CLOSE("div");
}

#line 261 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
void Manuals__write_javascript_for_contents_buttons(OUTPUT_STREAM, compiled_documentation *cd) {
	HTML__open_javascript(OUT, FALSE);
	WRITE("    function openExtra(id, imid) {\n");
	WRITE("        document.getElementById(id).style.display = 'block';\n");
	WRITE("        document.getElementById(imid).src = '");
		Manuals__extra_icon(OUT, TL_IS_6093);
		WRITE("';\n");
	WRITE("    }\n");
	WRITE("    function closeExtra(id, imid) {\n");
	WRITE("        document.getElementById(id).style.display = 'none';\n");
	WRITE("        document.getElementById(imid).src = '");
		Manuals__extra_icon(OUT, TL_IS_6094);
		WRITE("';\n");
	WRITE("    }\n");
	int column = 0;
	cd_volume *volumes[2] = { NULL, NULL };
	int counts[2] = { 0, 0 };
	cd_volume *V;
	LOOP_OVER_LINKED_LIST(V, cd_volume, cd->volumes) {
		counts[column] = Manuals__chapter_count(V);
		volumes[column++] = V;
		if (column == 2) break;
	}
	for (column=0; column<2; column++)
		if (volumes[column]) {
			cd_volume *V = volumes[column];
			WRITE("    function showExtra%S() {\n", V->label);
			WRITE("        if (document.getElementById('plus%S').src.indexOf('", V->label);
				Manuals__extra_icon(OUT, TL_IS_6095);
				WRITE("') >= 0) {\n");
			for (int i=0; i<counts[column]; i++) {
				int bn = (column)*1000+i;
				WRITE("            openExtra('extra%d', 'plus%d');\n", bn, bn);
			}
			WRITE("            document.getElementById('plus%S').src = '", V->label);
				Manuals__extra_icon(OUT, TL_IS_6096);
				WRITE("';\n");
			WRITE("        } else {\n");
			for (int i=0; i<counts[column]; i++) {
				int bn = (column)*1000+i;
				WRITE("            closeExtra('extra%d', 'plus%d');\n", bn, bn);
			}
			WRITE("            document.getElementById('plus%S').src = '", V->label);
				Manuals__extra_icon(OUT, TL_IS_6097);
				WRITE("';\n");
			WRITE("        }\n");
			WRITE("	}\n");
		}
	HTML__close_javascript(OUT);
}

#line 312 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
int Manuals__chapter_count(cd_volume *V) {
	return Manuals__chapter_count_r(V->volume_item, 0);
}

#line 316 "inbuild/supervisor-module/Chapter 7/In-App Manuals.w"
int Manuals__chapter_count_r(markdown_item *md, int count) {
	if (md) {
		if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 1)) count++;
		if (md->type == MATERIAL_MIT) return count;
		for (markdown_item *ch = md->down; ch; ch = ch->next)
			count = Manuals__chapter_count_r(ch, count);
	}
	return count;
}

#line 20 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
markdown_variation *RTP_flavoured_Markdown = NULL;
markdown_variation *RTPPages__RTP_flavoured_Markdown(void) {
	if (RTP_flavoured_Markdown == NULL) {
		RTP_flavoured_Markdown = MarkdownVariations__new(TL_IS_6098);
		MarkdownVariations__copy_features_of(RTP_flavoured_Markdown,
			InformFlavouredMarkdown__variation());
		MarkdownVariations__remove_feature(RTP_flavoured_Markdown,
			DESCRIPTIVE_INFORM_HEADINGS_MARKDOWNFEATURE);
		MarkdownVariations__remove_feature(RTP_flavoured_Markdown,
			EMBEDDED_EXAMPLES_MARKDOWNFEATURE);
	}
	return RTP_flavoured_Markdown;
}

#line 45 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
pathname *RTPPages__internal_HTML_path(void) {
	pathname *M = Supervisor__internal()->location;
	return Pathnames__down(M, TL_IS_6099);
}

#line 50 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
filename *RTPPages__default_model(void) {
	return Filenames__in(RTPPages__internal_HTML_path(), TL_IS_6100);
}

#line 72 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
void RTPPages__make_one(filename *model, filename *from, filename *to,
	markdown_variation *variation) {
	if (model == NULL) model = RTPPages__default_model();
	if (variation == NULL) variation = RTPPages__RTP_flavoured_Markdown();
	if (to == NULL) to = Filenames__set_extension(from, TL_IS_6101);
	if (from == NULL) internal_error("required to have a source filename");

	TEMPORARY_TEXT(content)
	if (TextFiles__write_file_contents(content, from) == 0)
		Errors__fatal_with_file("no Markdown source", from);
	Str__trim_white_space(content);

	text_stream *OUT = CREATE(text_stream);
	if (Streams__open_to_file(OUT, to, UTF8_ENC) == FALSE)
		Errors__fatal_with_file("unable to write RTP page file", to);

	RTP_maker_state state;
	state.content = Markdown__parse_extended(content, variation);
	state.variation = variation;
	state.title = Str__new();
	state.pcode = Str__new(); Filenames__write_unextended_leafname(state.pcode, from);
	state.output_stream = OUT;
	if ((state.content->down) && (state.content->down->type == HEADING_MIT) &&
		(Markdown__get_heading_level(state.content->down) == 1)) {
		WRITE_TO(state.title, "%S", state.content->down->stashed);
		state.content->down = state.content->down->next;
	}
	if (Str__eq_insensitive(Filenames__get_leafname(model), TL_IS_6102)) {
		Markdown__render_extended(OUT, state.content, state.variation);
	} else {
		TextFiles__read(model, FALSE, "unable to read file of model HTML", TRUE,
			&RTPPages__make_helper, NULL, &state);
	}

	Streams__close(OUT);
	DISCARD_TEXT(content)
}

#line 110 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
void RTPPages__make_helper(text_stream *text, text_file_position *tfp, void *state) {
	RTP_maker_state *ts = (RTP_maker_state *) state;
	text_stream *OUT = ts->output_stream;
	
{
#line 121 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
	match_results mr = Regexp__create_mr();
	TEMPORARY_TEXT(source)
	WRITE_TO(source, "%S", text);
	Str__clear(text);

	while (Regexp__match(&mr, source, U"(%c*?)%[(%C+)%](%c*)")) {
		WRITE_TO(text, "%S", mr.exp[0]);
		text_stream *insertion = mr.exp[1];
		
{
#line 143 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
	if (Str__eq_insensitive(insertion, TL_IS_6103)) {
		TextFiles__write_file_contents(text, InstalledFiles__filename(CSS_SET_BY_PLATFORM_IRES));
		TextFiles__write_file_contents(text, InstalledFiles__filename(CSS_FOR_STANDARD_PAGES_IRES));
	} else if (Str__eq_insensitive(insertion, TL_IS_6104)) {
		WRITE_TO(text, "%S", ts->pcode);
	} else if (Str__eq_insensitive(insertion, TL_IS_6105)) {
		Markdown__render_extended(text, ts->content, ts->variation);
	} else if (Str__eq_insensitive(insertion, TL_IS_6106)) {
		WRITE_TO(text, "%S", ts->title);
	} else {
		WRITE_TO(text, "[%S]", insertion);
	}

}
#line 129 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
;
		Str__clear(source);
		WRITE_TO(source, "%S", mr.exp[2]);
	}
	WRITE_TO(text, "%S", source);
	DISCARD_TEXT(source)
	Regexp__dispose_of(&mr);

}
#line 113 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
;
	WRITE("%S\n", text);
}

#line 165 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
void RTPPages__work_through_directory(filename *model, pathname *from_folder,
	pathname *to_folder, markdown_variation *variation) {
	if (from_folder == NULL) internal_error("no directory given to read from");
	if (to_folder == NULL) to_folder = from_folder;
	filename *roster = Filenames__in(from_folder, TL_IS_6107);
	if (TextFiles__exists(roster)) {
		RTPPages__work_through_roster(roster, NULL, from_folder, to_folder, variation);
	} else {
		int counter = 0;
		if (to_folder == NULL) to_folder = from_folder;
		linked_list *L = Directories__listing(from_folder);
		text_stream *entry;
		LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
			if (Platform__is_folder_separator(Str__get_last_char(entry)) == FALSE) {
				if ((Str__ends_with(entry, TL_IS_6108)) || (Str__ends_with(entry, TL_IS_6109))) {
					filename *from = Filenames__in(from_folder, entry);
					filename *to = Filenames__in(to_folder, entry);
					to = Filenames__set_extension(to, TL_IS_6110);
					RTPPages__make_one(model, from, to, variation);
					counter++;
				}
			}
		}
		PRINT("%d stand-alone page(s) written (%p -> %p)\n", counter, from_folder, to_folder);
	}
}

#line 205 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
void RTPPages__work_through_roster(filename *roster, pathname *models_folder,
	pathname *from_folder, pathname *to_folder, markdown_variation *variation) {
	if (from_folder == NULL) internal_error("no directory given to read from");
	if (models_folder == NULL) models_folder = RTPPages__internal_HTML_path();
	if (to_folder == NULL) to_folder = from_folder;
	if (roster == NULL) roster = Filenames__in(from_folder, TL_IS_6111);
	RTP_roster_state state;
	state.source_folder = from_folder;
	state.destination_folder = to_folder;
	state.models_folder = models_folder;
	state.variation = variation;
	state.counter = 0;
	TextFiles__read(roster, FALSE, "unable to read roster file", TRUE,
		&RTPPages__roster_helper, NULL, &state);
	PRINT("%d stand-alone page(s) written (following %f)\n", state.counter, roster);
}

#line 240 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
void RTPPages__roster_helper(text_stream *text, text_file_position *tfp, void *state) {
	RTP_roster_state *roster_state = (RTP_roster_state *) state;

	if (Str__is_whitespace(text)) return;
	Str__trim_white_space(text);
	if (Str__get_first_char(text) == '!') return;

	match_results mr = Regexp__create_mr();
	text_stream *token = NULL, *equivalent = NULL, *model = NULL;
	if (Regexp__match(&mr, text, U"> *(%c*?) *: *(%C+) *--> *(%C+)")) {
		model = mr.exp[0]; token = mr.exp[2]; equivalent = mr.exp[1];
		
{
#line 267 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
	TEMPORARY_TEXT(leaf)
	WRITE_TO(leaf, "%S.html", token);
	filename *to = Filenames__in(roster_state->destination_folder, leaf);
	DISCARD_TEXT(leaf)

	TEMPORARY_TEXT(md_leaf)
	WRITE_TO(md_leaf, "%S.md", equivalent);
	filename *MD = Filenames__in(roster_state->source_folder, md_leaf);
	DISCARD_TEXT(md_leaf)

	filename *model_to_follow = Filenames__in(roster_state->models_folder, model);

	RTPPages__make_one(model_to_follow, MD, to, roster_state->variation);
	roster_state->counter++;

}
#line 251 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
;
	} else if (Regexp__match(&mr, text, U"> *(%c+?) *: *(%C+)")) {
		model = mr.exp[0]; token = mr.exp[1]; equivalent = token;
		
{
#line 267 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
	TEMPORARY_TEXT(leaf)
	WRITE_TO(leaf, "%S.html", token);
	filename *to = Filenames__in(roster_state->destination_folder, leaf);
	DISCARD_TEXT(leaf)

	TEMPORARY_TEXT(md_leaf)
	WRITE_TO(md_leaf, "%S.md", equivalent);
	filename *MD = Filenames__in(roster_state->source_folder, md_leaf);
	DISCARD_TEXT(md_leaf)

	filename *model_to_follow = Filenames__in(roster_state->models_folder, model);

	RTPPages__make_one(model_to_follow, MD, to, roster_state->variation);
	roster_state->counter++;

}
#line 254 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
;
	} else if (Regexp__match(&mr, text, U"> *(%C+)")) {
		model = NULL; token = mr.exp[0]; equivalent = token;
		
{
#line 267 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
	TEMPORARY_TEXT(leaf)
	WRITE_TO(leaf, "%S.html", token);
	filename *to = Filenames__in(roster_state->destination_folder, leaf);
	DISCARD_TEXT(leaf)

	TEMPORARY_TEXT(md_leaf)
	WRITE_TO(md_leaf, "%S.md", equivalent);
	filename *MD = Filenames__in(roster_state->source_folder, md_leaf);
	DISCARD_TEXT(md_leaf)

	filename *model_to_follow = Filenames__in(roster_state->models_folder, model);

	RTPPages__make_one(model_to_follow, MD, to, roster_state->variation);
	roster_state->counter++;

}
#line 257 "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w"
;
	} else {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "Line not recognised in page roster file: '%S'", text);
		Errors__in_text_file_S(err, tfp);
	}
	Regexp__dispose_of(&mr);
}

#line 22 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
cd_indexing_data IndexingData__new_indexing_data(void) {
	cd_indexing_data id;
	id.notations = NEW_LINKED_LIST(index_markup_notation);
	id.categories_by_name = Dictionaries__new(25, FALSE);
	id.categories_redirect = Dictionaries__new(25, TRUE);
	id.lemmas = Dictionaries__new(100, FALSE);
	id.lemma_list = NEW_LINKED_LIST(index_lemma);
	id.sorted_lemma_list = NULL;
	id.alphabetisation_exceptions = Dictionaries__new(100, TRUE);
	for (int i=0; i<26; i++) id.letters_taken[i] = FALSE;
	id.use_letter_alphabetisation = TRUE;
	id.use_simplified_letter_rows = FALSE;
	return id;
}

#line 42 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
index_lemma *IndexingData__retrieve_lemma(compiled_documentation *cd, categorised_term P) {
	TEMPORARY_TEXT(serialised)
	IndexTerms__serialise(serialised, cd, P);
	index_lemma *il = NULL;
	if (Dictionaries__find(cd->id.lemmas, serialised))
		il = (index_lemma *) Dictionaries__read_value(cd->id.lemmas, serialised);
	DISCARD_TEXT(serialised)
	return il;
}

#line 52 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
void IndexingData__store_lemma(compiled_documentation *cd, index_lemma *il) {
	if (cd->id.sorted_lemma_list) internal_error("too late for more index entries");
	TEMPORARY_TEXT(serialised)
	IndexTerms__serialise(serialised, cd, il->term);
	Dictionaries__create(cd->id.lemmas, serialised);
	Dictionaries__write_value(cd->id.lemmas, serialised, il);
	ADD_TO_LINKED_LIST(il, index_lemma, cd->id.lemma_list);
	DISCARD_TEXT(serialised)
}

#line 62 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
index_lemma **IndexingData__sort(compiled_documentation *cd, int *NL) {
	*NL = LinkedLists__len(cd->id.lemma_list);
	if (cd->id.sorted_lemma_list == NULL) {
		index_lemma *il;
		LOOP_OVER_LINKED_LIST(il, index_lemma, cd->id.lemma_list)
			IndexLemmas__make_sorting_key(cd, il);
		cd->id.sorted_lemma_list =
			Memory__calloc(*NL, sizeof(index_lemma *), ARRAY_SORTING_MREASON);
		int i=0;
		LOOP_OVER_LINKED_LIST(il, index_lemma, cd->id.lemma_list) cd->id.sorted_lemma_list[i++] = il;
		qsort(cd->id.sorted_lemma_list, (size_t) (*NL), sizeof(index_lemma *), IndexLemmas__cmp);
	}
	return cd->id.sorted_lemma_list;
}

#line 81 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
int IndexingData__indexing_occurred(compiled_documentation *cd) {
	if (LinkedLists__len(cd->id.lemma_list) > LinkedLists__len(cd->examples))
		return TRUE;
	return FALSE;
}

#line 90 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
int IndexingData__parse_category_command(compiled_documentation *cd,
	text_stream *command) {
	int success = TRUE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, command, U"^{(%C*)headword(%C*)} = (%C+) *(%c*)")) {
		indexing_category *ic = IndexingData__find_or_create_category(cd, mr.exp[2], mr.exp[3]);
		IndexMarkupNotations__add(cd, mr.exp[0], mr.exp[1], ic);
	} else if (Regexp__match(&mr, command, U"definition = (%C+) *(%c*)")) {
		indexing_category *ic = IndexingData__find_or_create_category(cd, mr.exp[0], mr.exp[1]);
		IndexingData__redirect_category(cd, TL_IS_6112, ic);
	} else if (Regexp__match(&mr, command, U"(%C+)-definition = (%C+) *(%c*)")) {
		indexing_category *ic = IndexingData__find_or_create_category(cd, mr.exp[1], mr.exp[2]);
		TEMPORARY_TEXT(key)
		WRITE_TO(key, "!%S-definition", mr.exp[0]);
		IndexingData__redirect_category(cd, key, ic);
		DISCARD_TEXT(key)
	} else if (Regexp__match(&mr, command, U"example = (%C+) *(%c*)")) {
		indexing_category *ic = IndexingData__find_or_create_category(cd, mr.exp[0], mr.exp[1]);
		IndexingData__redirect_category(cd, TL_IS_6113, ic);
	} else {
		success = FALSE;
	}
	Regexp__dispose_of(&mr);
	return success;
}

#line 122 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
void IndexingData__add_default_categories(compiled_documentation *cd) {
	IndexMarkupNotations__add(cd, TL_IS_6114, NULL,
		IndexingData__find_or_create_category(cd, TL_IS_6115, TL_IS_6116));
	IndexMarkupNotations__add(cd, NULL, NULL,
		IndexingData__find_or_create_category(cd, TL_IS_6117, NULL));
}

#line 149 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
indexing_category *IndexingData__find_or_create_category(compiled_documentation *cd,
	text_stream *name, text_stream *supplied_options) {
	if (Dictionaries__find(cd->id.categories_by_name, name))
		return (indexing_category *)
			Dictionaries__read_value(cd->id.categories_by_name, name);

	indexing_category *ic = CREATE(indexing_category);
	ic->cat_name = Str__duplicate(name);
	Dictionaries__create(cd->id.categories_by_name, ic->cat_name);
	Dictionaries__write_value(cd->id.categories_by_name, ic->cat_name, ic);
	match_results mr = Regexp__create_mr();
	TEMPORARY_TEXT(options)
	WRITE_TO(options, "%S", supplied_options);
	
{
#line 172 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
	ic->cat_glossed = Str__new();
	if (Regexp__match(&mr, options, U"(%c*?) *%(\"(%c*?)\"%) *(%c*)")) {
		ic->cat_glossed = Str__duplicate(mr.exp[1]);
		Str__clear(options); WRITE_TO(options, "%S%S", mr.exp[0], mr.exp[2]);
	}
	ic->cat_prefix = Str__new();
	if (Regexp__match(&mr, options, U"(%c*?) *%(prefix \"(%c*?)\"%) *(%c*)")) {
		ic->cat_prefix = Str__duplicate(mr.exp[1]);
		Str__clear(options); WRITE_TO(options, "%S%S", mr.exp[0], mr.exp[2]);
	}
	ic->cat_suffix = Str__new();
	if (Regexp__match(&mr, options, U"(%c*?) *%(suffix \"(%c*?)\"%) *(%c*)")) {
		ic->cat_suffix = Str__duplicate(mr.exp[1]);
		Str__clear(options); WRITE_TO(options, "%S%S", mr.exp[0], mr.exp[2]);
	}
	ic->cat_under = Str__new();
	if (Regexp__match(&mr, options, U"(%c*?) *%(under {(%c*?)}%) *(%c*)")) {
		Str__clear(options); WRITE_TO(options, "%S%S", mr.exp[0], mr.exp[2]);
		ic->cat_under = Str__duplicate(mr.exp[1]);
	}
	ic->cat_alsounder = FALSE;
	if (Regexp__match(&mr, options, U"(%c*?) *%(also under {(%c*?)}%) *(%c*)")) {
		Str__clear(options); WRITE_TO(options, "%S%S", mr.exp[0], mr.exp[2]);
		ic->cat_under = Str__duplicate(mr.exp[1]);
		ic->cat_alsounder = TRUE;
	}
	ic->cat_inverted = FALSE;
	if (Regexp__match(&mr, options, U"(%c*?) *%(invert%) *(%c*)")) {
		ic->cat_inverted = TRUE;
		Str__clear(options); WRITE_TO(options, "%S%S", mr.exp[0], mr.exp[1]);
	}
	ic->cat_bracketed = FALSE;
	if (Regexp__match(&mr, options, U"(%c*?) *%(bracketed%) *(%c*)")) {
		ic->cat_bracketed = TRUE;
		Str__clear(options); WRITE_TO(options, "%S%S", mr.exp[0], mr.exp[1]);
	}
	ic->cat_unbracketed = FALSE;
	if (Regexp__match(&mr, options, U"(%c*?) *%(unbracketed%) *(%c*)")) {
		ic->cat_bracketed = TRUE;
		ic->cat_unbracketed = TRUE;
		Str__clear(options); WRITE_TO(options, "%S%S", mr.exp[0], mr.exp[1]);
	}
	if (Regexp__match(NULL, options, U"%c*?%C%c*"))
		Errors__with_text("Unknown notation options: %S", options);

}
#line 162 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
;
	DISCARD_TEXT(options)
	Regexp__dispose_of(&mr);
	return ic;
}

#line 221 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
void IndexingData__redirect_category(compiled_documentation *cd, text_stream *from,
	indexing_category *ic) {
	text_stream *val = Dictionaries__create_text(cd->id.categories_redirect, from);
	Str__copy(val, ic->cat_name);
}

#line 231 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
void IndexingData__make_exception(compiled_documentation *cd, categorised_term P,
	text_stream *alphabetise_as) {
	TEMPORARY_TEXT(key)
	IndexTerms__serialise(key, cd, P);
	text_stream *val = Dictionaries__create_text(cd->id.alphabetisation_exceptions, key);
	Str__copy(val, alphabetise_as);
	DISCARD_TEXT(key)
}

#line 240 "inbuild/supervisor-module/Chapter 7/Indexing Data.w"
text_stream *IndexingData__find_exception(compiled_documentation *cd, categorised_term P) {
	TEMPORARY_TEXT(key)
	IndexTerms__serialise(key, cd, P);
	text_stream *alph = Dictionaries__get_text(cd->id.alphabetisation_exceptions, key);
	DISCARD_TEXT(key)
	return alph;
}

#line 20 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
normalised_term IndexTerms__new_normalised(void) {
	normalised_term N;
	N.no_subterms = 0;
	return N;
}

#line 39 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
normalised_term IndexTerms__parse_normalised(compiled_documentation *cd,
	text_stream *text) {
	normalised_term N = IndexTerms__new_normalised();
	IndexTerms__parse_normalised_prim(&N, cd, text, NULL);
	return N;
}

#line 46 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
normalised_term IndexTerms__parse_normalised_adjusting(compiled_documentation *cd,
	text_stream *text, markdown_item *plain_md) {
	normalised_term N = IndexTerms__new_normalised();
	IndexTerms__parse_normalised_prim(&N, cd, text, plain_md);
	return N;
}

#line 53 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
void IndexTerms__parse_normalised_prim(normalised_term *N, compiled_documentation *cd,
	text_stream *text, markdown_item *plain_md) {
	TEMPORARY_TEXT(trimmed)
	Str__copy(trimmed, text);
	Str__trim_white_space(trimmed);
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, trimmed, U" *(%c+?) *: *(%c+) *")) {
		IndexTerms__parse_normalised_prim(N, cd, mr.exp[0], NULL);
		Str__clear(trimmed);
		Str__copy(trimmed, mr.exp[1]);
		plain_md = NULL;
	}
	Regexp__dispose_of(&mr);
	if (N->no_subterms >= MAX_LEMMA_SUBTERMS) internal_error("too deep");
	N->texts[N->no_subterms] = Str__new();
	index_markup_notation *imn = IndexMarkupNotations__match(cd, trimmed);
	if (imn == NULL) internal_error("not exhaustive");
	int L = IndexMarkupNotations__left_width(imn), R = IndexMarkupNotations__right_width(imn);
	for (int j=L; j < Str__len(trimmed) - R; j++)
		PUT_TO(N->texts[N->no_subterms], Str__get_at(trimmed, j));
	N->categories[N->no_subterms] = IndexMarkupNotations__category(imn);
	if ((plain_md) && (plain_md->type == PLAIN_MIT)) {
		plain_md->from += L;
		plain_md->to -= R;
	}
	DISCARD_TEXT(trimmed)
	N->no_subterms++;
}

#line 95 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
categorised_term IndexTerms__new_categorised(void) {
	categorised_term P;
	P.no_subterms = 0;
	P.erroneous = FALSE;
	return P;
}

#line 106 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
categorised_term IndexTerms__categorise(compiled_documentation *cd,
	normalised_term N) {
	return IndexTerms__categorise_prim(cd, N, TRUE);
}

#line 111 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
categorised_term IndexTerms__categorise_unrelocated(compiled_documentation *cd,
	normalised_term N) {
	return IndexTerms__categorise_prim(cd, N, FALSE);
}

#line 116 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
categorised_term IndexTerms__categorise_prim(compiled_documentation *cd,
	normalised_term N, int allow_relocation) {
	categorised_term P = IndexTerms__new_categorised();
	P.no_subterms = N.no_subterms;
	for (int i=0, ip=0; i<N.no_subterms; i++, ip++) {
		text_stream *lemma = Str__duplicate(N.texts[i]);
		indexing_category *ic = N.categories[i];
		
{
#line 138 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
	if (Str__get_first_char(ic->cat_name) == '!') {
		text_stream *redirected =
			Dictionaries__get_text(cd->id.categories_redirect, ic->cat_name);
		if (Str__len(redirected) > 0) Str__copy(ic->cat_name, redirected);
		else P.erroneous = TRUE;
	}

}
#line 123 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
;
		
{
#line 149 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
	if ((ic->cat_inverted) && (Regexp__match(NULL, lemma, U"%c*,%c*") == FALSE)) {
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, lemma, U"(%c*?) (%C+) *")) {
			Str__clear(lemma);
			WRITE_TO(lemma, "%S, %S", mr.exp[1], mr.exp[0]);
		}
		Regexp__dispose_of(&mr);
	}

}
#line 124 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
;
		
{
#line 162 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
	TEMPORARY_TEXT(rewritten)
	WRITE_TO(rewritten, "%S%S%S", ic->cat_prefix, lemma, ic->cat_suffix);
	Str__copy(lemma, rewritten);
	DISCARD_TEXT(rewritten)

}
#line 125 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
;
		
{
#line 172 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
	if ((allow_relocation) && (i == 0) && (Str__len(ic->cat_under) > 0)) {
		normalised_term UN = IndexTerms__parse_normalised(cd, ic->cat_under);
		P = IndexTerms__categorise_unrelocated(cd, UN);
		ip = P.no_subterms;
		P.no_subterms += N.no_subterms;
	}

}
#line 126 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
;
		if (ip >= MAX_LEMMA_SUBTERMS) internal_error("too deep");
		P.texts[ip] = lemma;
		P.categories[ip] = ic;
	}
	return P;
}

#line 182 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
categorised_term IndexTerms__truncated(categorised_term P, int to) {
	if (to >= P.no_subterms) return P;
	categorised_term PT;
	PT.no_subterms = to;
	for (int j=0; j<to; j++) {
		PT.texts[j] = Str__duplicate(P.texts[j]);
		PT.categories[j] = P.categories[j];
	}
	PT.erroneous = P.erroneous;
	return PT;
}

#line 194 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
void IndexTerms__serialise(OUTPUT_STREAM, compiled_documentation *cd, categorised_term P) {
	for (int i=0; i<P.no_subterms; i++) {
		if (i>0) WRITE(":");
		WRITE("%S=___=%S", P.texts[i], P.categories[i]->cat_name);
	}
}

#line 201 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
void IndexTerms__paraphrase(OUTPUT_STREAM, compiled_documentation *cd, categorised_term P) {
	for (int i=0; i<P.no_subterms; i++) {
		if (i>0) WRITE(": ");
		WRITE("%S", P.texts[i]);
	}
}

#line 208 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
indexing_category *IndexTerms__final_category(compiled_documentation *cd,
	categorised_term P) {
	if (P.no_subterms > 0) return P.categories[P.no_subterms-1];
	return NULL;
}

#line 214 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
text_stream *IndexTerms__final_text(compiled_documentation *cd,
	categorised_term P) {
	if (P.no_subterms > 0) return P.texts[P.no_subterms-1];
	return NULL;
}

#line 220 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
int IndexTerms__subterms(categorised_term P) {
	return P.no_subterms;
}

#line 224 "inbuild/supervisor-module/Chapter 7/Index Terms.w"
int IndexTerms__erroneous(categorised_term P) {
	return P.erroneous;
}

#line 16 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
cd_index_location IndexLemmas__nowhere(void) {
	cd_index_location posn;
	posn.volume_number = -1;
	posn.example = NULL;
	posn.latest = NULL;
	return posn;
}

#line 24 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
int IndexLemmas__somewhere(cd_index_location posn) {
	if ((posn.volume_number >= 0) && ((posn.example) || (posn.latest)))
		return TRUE;
	return FALSE;
}

#line 54 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__add_reference(index_lemma *il, cd_index_location posn) {
	index_reference *ref = CREATE(index_reference);
	ref->posn = posn;
	ADD_TO_LINKED_LIST(ref, index_reference, il->references);
}

#line 60 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__add_cross_reference(index_lemma *il, categorised_term see) {
	index_cross_reference *xref = CREATE(index_cross_reference);
	xref->P = see;
	ADD_TO_LINKED_LIST(xref, index_cross_reference, il->cross_references);
}

#line 72 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
index_lemma *IndexLemmas__ensure(compiled_documentation *cd, categorised_term P,
	int lemma_source) {
	index_lemma *il = NULL;
	int N = IndexTerms__subterms(P);
	for (int i = 1; i <= N; i++) {
		categorised_term PT = IndexTerms__truncated(P, i);
		il = IndexingData__retrieve_lemma(cd, PT);
		if (il == NULL) {
			il = CREATE(index_lemma);
			il->term = PT;
			il->references = NEW_LINKED_LIST(index_reference);
			il->cross_references = NEW_LINKED_LIST(index_cross_reference);
			il->sorting_key = Str__new();
			il->lemma_source = lemma_source;
			il->categories_to_show = 1;
			IndexingData__store_lemma(cd, il);
		}
	}
	return il;
}

#line 101 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__scan_documentation(compiled_documentation *cd) {
	cd_index_location posn = IndexLemmas__nowhere();
	posn.latest = cd->markdown_content;
	IndexLemmas__scan_documentation_r(cd, cd->markdown_content, &posn);
	IFM_example *E;
	LOOP_OVER_LINKED_LIST(E, IFM_example, cd->examples) {
		cd_index_location posn = IndexLemmas__nowhere();
		posn.latest = cd->markdown_content;
		posn.example = E;
		IndexLemmas__scan_documentation_r(cd, E->header, &posn);
	}
}

#line 121 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__scan_documentation_r(compiled_documentation *cd, markdown_item *md,
	cd_index_location *posn) {
	if ((md->type == INFORM_EXAMPLE_HEADING_MIT) && (posn->latest)) {
		IFM_example *save_E = posn->example;
		IFM_example *E = RETRIEVE_POINTER_IFM_example(md->user_state);
		IndexLemmas__index_example_header(cd, *posn, E->name, EG_NAME_LEMMASOURCE);
		if ((Str__len(E->ex_index) > 0) && (Str__ne(E->ex_index, E->name)))
			IndexLemmas__index_example_header(cd, *posn, E->ex_index, EG_ALT_LEMMASOURCE);

		posn->example = E;
		for (markdown_item *ch = md->down; ch; ch=ch->next)
			IndexLemmas__scan_documentation_r(cd, ch, posn);
		posn->example = save_E;
	} else if (md) {
		switch (md->type) {
			case VOLUME_MIT:
				posn->volume_number++;
				break;
			case HEADING_MIT:
				if (Markdown__get_heading_level(md) <= 2) posn->latest = md;
				break;
			case INDEX_MARKER_MIT:
				IndexLemmas__index_marker(cd, md, *posn);
				break;
		}
		for (markdown_item *ch = md->down; ch; ch=ch->next)
			IndexLemmas__scan_documentation_r(cd, ch, posn);
	}
}

#line 160 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__index_example_header(compiled_documentation *cd, cd_index_location posn,
	text_stream *text, int lemma_source) {
	normalised_term N = IndexTerms__parse_normalised(cd, text);
	IndexLemmas__make(cd, N, posn, NULL, lemma_source);
}

#line 171 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__index_marker(compiled_documentation *cd, markdown_item *md,
	cd_index_location posn) {
	int carets = md->details;
	text_stream *term_to_index = md->stashed;
	TEMPORARY_TEXT(see)
	TEMPORARY_TEXT(alphabetise_as)
	
{
#line 194 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, term_to_index, U"(%c+?) *<-- *(%c+) *")) {
		Str__copy(term_to_index, mr.exp[0]); Str__copy(see, mr.exp[1]);
	}
	if (Regexp__match(&mr, term_to_index, U"(%c+?) *--> *(%c+) *")) {
		Str__copy(term_to_index, mr.exp[0]); Str__copy(alphabetise_as, mr.exp[1]);
	}
	Regexp__dispose_of(&mr);

}
#line 177 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
;
	normalised_term N;
	if (carets == 1) N = IndexTerms__parse_normalised_adjusting(cd, term_to_index, md->next);
	else N = IndexTerms__parse_normalised(cd, term_to_index);
	if (carets < 3) IndexLemmas__make(cd, N, posn, NULL, BODY_LEMMASOURCE);
	
{
#line 204 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
	if (Str__len(alphabetise_as) > 0)
		IndexingData__make_exception(cd,
			IndexTerms__categorise(cd, N), alphabetise_as);

}
#line 182 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
;
	
{
#line 209 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, see, U" *(%c+) *<-- *(%c+?) *")) {
		Str__copy(see, mr.exp[0]);
		IndexLemmas__see(cd, mr.exp[1], N);
	}
	if (Str__len(see) > 0) IndexLemmas__see(cd, see, N);
	Regexp__dispose_of(&mr);

}
#line 183 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
;

	DISCARD_TEXT(see)
	DISCARD_TEXT(alphabetise_as)
}

#line 218 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__see(compiled_documentation *cd, text_stream *see, normalised_term N) {
	categorised_term P = IndexTerms__categorise(cd, N);
	normalised_term SN = IndexTerms__parse_normalised(cd, see);
	IndexLemmas__make(cd, SN, IndexLemmas__nowhere(), &P, BODY_LEMMASOURCE);
}

#line 230 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__make(compiled_documentation *cd, normalised_term N,
	cd_index_location posn, categorised_term *see, int lemma_source) {
	categorised_term P = IndexTerms__categorise(cd, N);
	indexing_category *ic = IndexTerms__final_category(cd, P);
	if ((ic) && (ic->cat_alsounder == TRUE)) {
		categorised_term P = IndexTerms__categorise_unrelocated(cd, N);
		
{
#line 242 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
	if (IndexTerms__erroneous(P) == FALSE) {
		index_lemma *il = IndexLemmas__ensure(cd, P, lemma_source);
		if (IndexLemmas__somewhere(posn)) IndexLemmas__add_reference(il, posn);
		if (see) IndexLemmas__add_cross_reference(il, *see);
	}

}
#line 236 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
;
	}
	
{
#line 242 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
	if (IndexTerms__erroneous(P) == FALSE) {
		index_lemma *il = IndexLemmas__ensure(cd, P, lemma_source);
		if (IndexLemmas__somewhere(posn)) IndexLemmas__add_reference(il, posn);
		if (see) IndexLemmas__add_cross_reference(il, *see);
	}

}
#line 238 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
;
}

#line 251 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__make_sorting_key(compiled_documentation *cd, index_lemma *il) {
	TEMPORARY_TEXT(sort_key)
	text_stream *except = IndexingData__find_exception(cd, il->term);
	if (Str__len(except) > 0)
		WRITE_TO(sort_key, "%S", except);
	else
		IndexTerms__serialise(sort_key, cd, il->term);

	
	if (Str__get_first_char(sort_key) != ':')
		Regexp__replace(sort_key, U": *", U"ZZZZZZZZZZZZZZZZZZZZZZ", REP_REPEATING);
	IndexLemmas__improve_alphabetisation(cd, sort_key);

	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, sort_key, U"a/%C+ (%c*)")) Str__copy(sort_key, mr.exp[0]);
	if (Regexp__match(&mr, sort_key, U"the/%C+ (%c*)")) Str__copy(sort_key, mr.exp[0]);

	if (cd->id.use_letter_alphabetisation == FALSE)
		Regexp__replace(sort_key, U" ", U"aaaaaaaaaaaaaaaaaaaaaa", REP_REPEATING);

	TEMPORARY_TEXT(un)
	Str__copy(un, sort_key);
	if ((Str__begins_with(sort_key, TL_IS_6118) == FALSE) &&
		(Str__begins_with(sort_key, TL_IS_6119) == FALSE) &&
		(Str__begins_with(sort_key, TL_IS_6120) == FALSE))
		Regexp__replace(un, U"%(%c*?%)", NULL, REP_REPEATING);
	Regexp__replace(un, U" ", NULL, REP_REPEATING);
	if (Str__get_first_char(sort_key) != ',')
		Regexp__replace(un, U",", NULL, REP_REPEATING);
	inchar32_t f = ' ';
	if (Characters__isalpha(Str__get_first_char(sort_key)))
		f = Str__get_first_char(sort_key);
	WRITE_TO(il->sorting_key, "%c_%S=___=%S=___=%07d",
		f, un, sort_key, il->allocation_id);

	DISCARD_TEXT(un)
	DISCARD_TEXT(sort_key)
	Regexp__dispose_of(&mr);
}

#line 298 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
void IndexLemmas__improve_alphabetisation(compiled_documentation *cd, text_stream *sort_key) {
	LOOP_THROUGH_TEXT(pos, sort_key)
		Str__put(pos, Characters__tolower(Str__get(pos)));
	Regexp__replace(sort_key, U"a ", NULL, REP_ATSTART);
	Regexp__replace(sort_key, U"an ", NULL, REP_ATSTART);
	Regexp__replace(sort_key, U"the ", NULL, REP_ATSTART);
	LOOP_THROUGH_TEXT(pos, sort_key)
		Str__put(pos, Characters__tolower(Characters__remove_accent(Str__get(pos))));
	Regexp__replace(sort_key, U"%[ *%]", U"____SQUARES____", REP_REPEATING);
	Regexp__replace(sort_key, U"%[", NULL, REP_REPEATING);
	Regexp__replace(sort_key, U"%]", NULL, REP_REPEATING);
	Regexp__replace(sort_key, U"____SQUARES____", U"[]", REP_REPEATING);
	Regexp__replace(sort_key, U"%(", NULL, REP_REPEATING);
	Regexp__replace(sort_key, U"%)", NULL, REP_REPEATING);
	Regexp__replace(sort_key, U"1 ", U"one ", REP_ATSTART);
	Regexp__replace(sort_key, U"2 ", U"two ", REP_ATSTART);
	Regexp__replace(sort_key, U"3 ", U"three ", REP_ATSTART);
	Regexp__replace(sort_key, U"4 ", U"four ", REP_ATSTART);
	Regexp__replace(sort_key, U"5 ", U"five ", REP_ATSTART);
	Regexp__replace(sort_key, U"6 ", U"six ", REP_ATSTART);
	Regexp__replace(sort_key, U"7 ", U"seven ", REP_ATSTART);
	Regexp__replace(sort_key, U"8 ", U"eight ", REP_ATSTART);
	Regexp__replace(sort_key, U"9 ", U"nine ", REP_ATSTART);
	Regexp__replace(sort_key, U"10 ", U"ten ", REP_ATSTART);
	Regexp__replace(sort_key, U"11 ", U"eleven ", REP_ATSTART);
	Regexp__replace(sort_key, U"12 ", U"twelve ", REP_ATSTART);
	TEMPORARY_TEXT(x)
	Str__copy(x, sort_key);
	Str__clear(sort_key);
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, x, U"(%c*?)(%d+)(%c*)")) {
		WRITE_TO(sort_key, "%S", mr.exp[0]);
		Str__copy(x, mr.exp[2]);
		WRITE_TO(sort_key, "%08d", Str__atoi(mr.exp[1], 0));
	}
	WRITE_TO(sort_key, "%S", x);
	DISCARD_TEXT(x)
}

#line 337 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
int IndexLemmas__cmp(const void *ent1, const void *ent2) {
	const index_lemma *L1 = *((const index_lemma **) ent1);
	const index_lemma *L2 = *((const index_lemma **) ent2);
	return Str__cmp(L1->sorting_key, L2->sorting_key);
}

#line 346 "inbuild/supervisor-module/Chapter 7/Index Lemmas.w"
int IndexLemmas__has_references(index_lemma *il) {
	if (LinkedLists__len(il->references)) return TRUE;
	if (LinkedLists__len(il->cross_references)) return TRUE;
	return FALSE;
}

#line 20 "inbuild/supervisor-module/Chapter 7/Index Markup Notations.w"
index_markup_notation *IndexMarkupNotations__add(compiled_documentation *cd,
	text_stream *L, text_stream *R, indexing_category *category) {
	index_markup_notation *imn = CREATE(index_markup_notation);
	imn->category = category;
	Str__copy_to_wide_string(imn->left_pattern, L, MAX_PATTERN_LENGTH);
	Str__copy_to_wide_string(imn->right_pattern, R, MAX_PATTERN_LENGTH);
	imn->left_width = Str__len(L);
	imn->right_width = Str__len(R);
	ADD_TO_LINKED_LIST(imn, index_markup_notation, cd->id.notations);
	return imn;
}

#line 32 "inbuild/supervisor-module/Chapter 7/Index Markup Notations.w"
int IndexMarkupNotations__left_width(index_markup_notation *imn) {
	if (imn == NULL) return 0;
	return imn->left_width;
}

#line 37 "inbuild/supervisor-module/Chapter 7/Index Markup Notations.w"
int IndexMarkupNotations__right_width(index_markup_notation *imn) {
	if (imn == NULL) return 0;
	return imn->right_width;
}

#line 42 "inbuild/supervisor-module/Chapter 7/Index Markup Notations.w"
indexing_category *IndexMarkupNotations__category(index_markup_notation *imn) {
	return imn->category;
}

#line 46 "inbuild/supervisor-module/Chapter 7/Index Markup Notations.w"
index_markup_notation *IndexMarkupNotations__match(compiled_documentation *cd,
	text_stream *text) {
	index_markup_notation *imn;
	LOOP_OVER_LINKED_LIST(imn, index_markup_notation, cd->id.notations)
		if (Str__begins_with_wide_string(text, imn->left_pattern))
			if (Str__ends_with_wide_string(text, imn->right_pattern))
				return imn;
	return NULL;
}

#line 9 "inbuild/supervisor-module/Chapter 7/General Index.w"
void Indexes__write_example_index(OUTPUT_STREAM, compiled_documentation *cd) {
	Indexes__write_general_index_inner(OUT, cd, TRUE);
}

#line 13 "inbuild/supervisor-module/Chapter 7/General Index.w"
void Indexes__write_general_index(OUTPUT_STREAM, compiled_documentation *cd) {
	Indexes__write_general_index_inner(OUT, cd, FALSE);
}

#line 17 "inbuild/supervisor-module/Chapter 7/General Index.w"
void Indexes__write_general_index_inner(OUTPUT_STREAM, compiled_documentation *cd,
	int just_examples) {
	int NL = 0;
	index_lemma **lemma_list = IndexingData__sort(cd, &NL);
	
{
#line 36 "inbuild/supervisor-module/Chapter 7/General Index.w"
	for (int i=0; i<NL; i++) {
		index_lemma *il = lemma_list[i];
		if (il->lemma_source != BODY_LEMMASOURCE) continue;
		int depth = IndexTerms__subterms(il->term);
		int nextdepth = 0;
		if (i+1<NL) nextdepth = IndexTerms__subterms(lemma_list[i+1]->term);
		if (nextdepth >= depth) {
			continue; 
		}
		int excount = 1;
		while (i-excount >= 0) {
			index_lemma *previl = lemma_list[i-excount];
			if (previl->lemma_source != BODY_LEMMASOURCE) break;
			
			if (IndexLemmas__has_references(previl)) break;
			int prevdepth = IndexTerms__subterms(previl->term);
			
			if (prevdepth != depth-excount) break;
			
			if (prevdepth < nextdepth) break;
			
			excount++;
			previl->categories_to_show = 0;
			il->categories_to_show = excount;
		}
	}

}
#line 21 "inbuild/supervisor-module/Chapter 7/General Index.w"

	HTML_OPEN_WITH("div", "class=\"generalindex\"");
	
{
#line 64 "inbuild/supervisor-module/Chapter 7/General Index.w"
	Indexes__alphabet_row(OUT, cd, 1);
	HTML_OPEN_WITH("table", "class=\"indextable\"");
	inchar32_t current_incipit = 0;
	for (int i=0; i<NL; i++) {
		index_lemma *il = lemma_list[i];
		if ((just_examples) && (il->lemma_source == BODY_LEMMASOURCE)) continue;
		if ((!just_examples) && (il->lemma_source == EG_ALT_LEMMASOURCE)) continue;
		inchar32_t incipit = Str__get_first_char(il->sorting_key);
		if (Characters__isalpha(incipit)) incipit = Characters__toupper(incipit);
		else incipit = '#';
		if (incipit != current_incipit) {
			if (current_incipit != 0) 
{
#line 100 "inbuild/supervisor-module/Chapter 7/General Index.w"
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 75 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
			current_incipit = incipit;
			Indexes__note_letter(cd, current_incipit);
			
{
#line 88 "inbuild/supervisor-module/Chapter 7/General Index.w"
	HTML_OPEN("tr");
	HTML_OPEN_WITH("td", "class=\"letterblock\"");
	TEMPORARY_TEXT(inc)
	if (current_incipit == '#') WRITE_TO(inc, "NN");
	else PUT_TO(inc, current_incipit);
	HTML__anchor(OUT, inc);
	Indexes__majuscule_heading(OUT, cd, inc, TRUE);
	DISCARD_TEXT(inc)
	HTML_CLOSE("td");
	HTML_OPEN("td");

}
#line 78 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
		}
		
{
#line 104 "inbuild/supervisor-module/Chapter 7/General Index.w"
	TEMPORARY_TEXT(anc)
	WRITE_TO(anc, "l%d", il->allocation_id);
	HTML__anchor(OUT, anc);
	DISCARD_TEXT(anc)

}
#line 80 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
		
{
#line 110 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (il->categories_to_show == 0) continue;
	int depth = IndexTerms__subterms(il->term);
	if (depth == 0) internal_error("no indexing categories");
	IFM_example *EG = NULL;
	
{
#line 130 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (il->lemma_source != BODY_LEMMASOURCE) {
		index_reference *ref;
		LOOP_OVER_LINKED_LIST(ref, index_reference, il->references)
			if (ref->posn.example)
				EG = ref->posn.example;
	}

}
#line 114 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	int indent = 4*(depth - il->categories_to_show); 
	HTML_OPEN_WITH("p", "class=\"indexentry\" style=\"margin-left: %dem;\"", indent);
	int ccount = 0;
	for (int catnum = depth - il->categories_to_show; catnum < depth; catnum++) {
		if (ccount) WRITE(", ");
		
{
#line 138 "inbuild/supervisor-module/Chapter 7/General Index.w"
	indexing_category *ic = il->term.categories[catnum];
	if (ic == NULL) internal_error("no indexing category");
	text_stream *itext = il->term.texts[catnum];
	if (itext == NULL) internal_error("no indexing text");
	TEMPORARY_TEXT(lemma_wording)
	
{
#line 158 "inbuild/supervisor-module/Chapter 7/General Index.w"
	text_stream *plain_text = itext;
	for (int i=0, L = Str__len(plain_text); i<L; i++) {
		inchar32_t c = Str__get_at(plain_text, i);
		if (c == '\\') {
			inchar32_t n = Str__get_at(plain_text, ++i);
			if (n == '(') n = SAVED_OPEN_BRACKET;
			if (n == ')') n = SAVED_CLOSE_BRACKET;
			PUT_TO(lemma_wording, n);
		} else PUT_TO(lemma_wording, c);
	}
	Indexes__escape_HTML_characters_in(lemma_wording);

}
#line 143 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	if (ic->cat_bracketed) 
{
#line 171 "inbuild/supervisor-module/Chapter 7/General Index.w"
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, lemma_wording, U"(%c*?)%(%(%+ %+%)%)(%c*)")) {
		Str__clear(lemma_wording);
		WRITE_TO(lemma_wording,
			"%S<span class=\"index%Sbracketed\">%c+ +%c</span>%S",
			mr.exp[0], ic->cat_name, SAVED_OPEN_BRACKET, SAVED_CLOSE_BRACKET, mr.exp[1]);
	}
	while (Regexp__match(&mr, lemma_wording, U"(%c*?)%(%(%- %-%)%)(%c*)")) {
		Str__clear(lemma_wording);
		WRITE_TO(lemma_wording,
			"%S<span class=\"index%Sbracketed\">%c- -%c</span>%S",
			mr.exp[0], ic->cat_name, SAVED_OPEN_BRACKET, SAVED_CLOSE_BRACKET, mr.exp[1]);
	}
	TEMPORARY_TEXT(L)
	TEMPORARY_TEXT(R)
	if (ic->cat_unbracketed == FALSE) PUT_TO(L, SAVED_OPEN_BRACKET);
	if (ic->cat_unbracketed == FALSE) PUT_TO(R, SAVED_CLOSE_BRACKET);
	while (Regexp__match(&mr, lemma_wording, U"(%c*?)%((%c*?)%)(%c*)")) {
		Str__clear(lemma_wording);
		WRITE_TO(lemma_wording,
			"%S<span class=\"index%Sbracketed\">%S%S%S</span>%S",
			mr.exp[0], ic->cat_name, L, mr.exp[1], R, mr.exp[2]);
	}
	DISCARD_TEXT(L)
	DISCARD_TEXT(R)
	Regexp__dispose_of(&mr);

}
#line 144 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	
{
#line 199 "inbuild/supervisor-module/Chapter 7/General Index.w"
	LOOP_THROUGH_TEXT(pos, lemma_wording) {
		inchar32_t d = Str__get(pos);
		if (d == SAVED_OPEN_BRACKET) Str__put(pos, '(');
		if (d == SAVED_CLOSE_BRACKET) Str__put(pos, ')');
	}

}
#line 145 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	
{
#line 206 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (il->lemma_source == EG_NAME_LEMMASOURCE) {
		HTML_OPEN("b");
		if (EG) HTML_OPEN_WITH("a", "href=\"%S\"", EG->URL);
	}
	HTML_OPEN_WITH("span", "class=\"index%S\"", ic->cat_name);
	WRITE("%S", lemma_wording);
	HTML_CLOSE("span");
	if (il->lemma_source == EG_NAME_LEMMASOURCE) {
		if (EG) HTML_CLOSE("a");
		HTML_CLOSE("b");
	}

}
#line 146 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	
{
#line 219 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (Str__len(ic->cat_glossed) > 0)
		WRITE("&nbsp;<span class=\"indexgloss\">%S</span>", ic->cat_glossed);

}
#line 147 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	DISCARD_TEXT(lemma_wording)

}
#line 120 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
		ccount++;
	}
	WRITE("&nbsp;&nbsp;");
	int lc = 0;
	
{
#line 223 "inbuild/supervisor-module/Chapter 7/General Index.w"
	index_reference *ref;
	LOOP_OVER_LINKED_LIST(ref, index_reference, il->references) {
		if (lc++ > 0) WRITE(", ");

		int volume_number = ref->posn.volume_number;
		markdown_item *S = ref->posn.latest;

		IFM_example *E = ref->posn.example;
		if ((E) && (S == NULL)) S = E->cue;
		if ((S == NULL) && (E == NULL))
			internal_error("unknown destination in index reference");

		text_stream *link_class = TL_IS_6121;
		if (volume_number > 0) link_class = TL_IS_6122;
		TEMPORARY_TEXT(link)
		text_stream *A = NULL;
		if (S) {
			for (int i=0; i<Str__len(S->stashed); i++) {
				inchar32_t c = Str__get_at(S->stashed, i);
				if (c == ':') break;
				if ((Characters__isdigit(c)) || (c == '.')) PUT_TO(link, c);
			}
			A = MarkdownVariations__URL_for_heading(S);
		}
		if (E) {
			if (S) WRITE_TO(link, " ");
			WRITE_TO(link, "ex %S", E->insignia);
			if (EG == NULL) A = E->URL;
		}
		Indexes__general_link(OUT, link_class, A, link);
		DISCARD_TEXT(link)
	}

}
#line 125 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	
{
#line 257 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (LinkedLists__len(il->cross_references) > 0) {
		if (lc > 0) WRITE("; ");
		HTML_OPEN_WITH("span", "class=\"indexsee\"");
		WRITE("see ");
		if (lc > 0) WRITE("also ");
		HTML_CLOSE("span");
		int c = 0;
		index_cross_reference *xref;
		LOOP_OVER_LINKED_LIST(xref, index_cross_reference, il->cross_references) {
			if (c++ > 0) WRITE("; ");
			index_lemma *ils = IndexingData__retrieve_lemma(cd, xref->P);
			if (ils == NULL) internal_error("no such xref");
			TEMPORARY_TEXT(url)
			WRITE_TO(url, "#l%d", ils->allocation_id);
			TEMPORARY_TEXT(see)
			IndexTerms__paraphrase(see, cd, xref->P);
			Indexes__general_link(OUT, TL_IS_6123, url, see);
			DISCARD_TEXT(url)
			DISCARD_TEXT(see)
		}
	}

}
#line 126 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	HTML_CLOSE("p");

}
#line 81 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	}
	if (current_incipit != 0) 
{
#line 100 "inbuild/supervisor-module/Chapter 7/General Index.w"
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 83 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	HTML_CLOSE("table");
	Indexes__alphabet_row(OUT, cd, 2);

}
#line 23 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	HTML_CLOSE("div");
}

#line 282 "inbuild/supervisor-module/Chapter 7/General Index.w"
void Indexes__general_link(OUTPUT_STREAM, text_stream *cl, text_stream *to, text_stream *text) {
	HTML__begin_link_with_class(OUT, cl, to);
	WRITE("%S", text);
	HTML__end_link(OUT);
}

#line 289 "inbuild/supervisor-module/Chapter 7/General Index.w"
void Indexes__escape_HTML_characters_in(text_stream *text) {
	TEMPORARY_TEXT(modified)
	for (int i=0, L=Str__len(text); i<L; i++) {
		inchar32_t c = Str__get_at(text, i);
		switch (c) {
			case '\"': 		WRITE_TO(modified, "&quot;"); break;
			case '<':		WRITE_TO(modified, "&lt;"); break;
			case '>':		WRITE_TO(modified, "&gt;"); break;
			case '&':
				if (Str__get_at(text, i+1) == '#') { PUT_TO(modified, c); break; }
				int j = i+1;
				while (Characters__isalnum(Str__get_at(text, j))) j++;
				if ((j > i+1) && (Str__get_at(text, j) == ';')) { PUT_TO(modified, c); break; }
				WRITE_TO(modified, "&amp;");
				break;
			default: 		PUT_TO(modified, c); break;
		}
	}
	Str__copy(text, modified);
	DISCARD_TEXT(modified)
}

#line 314 "inbuild/supervisor-module/Chapter 7/General Index.w"
void Indexes__note_letter(compiled_documentation *cd, inchar32_t c) {
	inchar32_t i = c - (inchar32_t) 'A';
	if (i<26) cd->id.letters_taken[i] = TRUE;
}
void Indexes__alphabet_row(OUTPUT_STREAM, compiled_documentation *cd, int sequence) {
	switch (sequence) {
		case 1:
			for (int i=0; i<26; i++)
				cd->id.letters_taken[i] = FALSE;
			break;
		case 2: {
			int faked = FALSE;
			for (int i=0; i<26; i++)
				if (cd->id.letters_taken[i] == FALSE) {
					if (faked == FALSE) { faked = TRUE; HTML_OPEN("p"); }
					TEMPORARY_TEXT(singleton)
					PUT_TO(singleton, (inchar32_t) ('A'+i));
					HTML__anchor(OUT, singleton);
					DISCARD_TEXT(singleton)
				}
			if (faked) { HTML_CLOSE("p"); }
			break;
		}
	}
	if (cd->id.use_simplified_letter_rows) {
		HTML_OPEN("p");
	} else {
		HTML_OPEN_WITH("table", "class=\"fullwidth\"");
		HTML_OPEN("tr");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}
	Indexes__general_link(OUT, TL_IS_6124, TL_IS_6125, TL_IS_6126); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 345 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6127, TL_IS_6128, TL_IS_6129); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 346 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6130, TL_IS_6131, TL_IS_6132); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 347 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6133, TL_IS_6134, TL_IS_6135); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 348 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6136, TL_IS_6137, TL_IS_6138); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 349 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6139, TL_IS_6140, TL_IS_6141); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 350 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6142, TL_IS_6143, TL_IS_6144); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 351 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6145, TL_IS_6146, TL_IS_6147); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 352 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6148, TL_IS_6149, TL_IS_6150); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 353 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6151, TL_IS_6152, TL_IS_6153); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 354 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6154, TL_IS_6155, TL_IS_6156); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 355 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6157, TL_IS_6158, TL_IS_6159); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 356 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6160, TL_IS_6161, TL_IS_6162); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 357 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6163, TL_IS_6164, TL_IS_6165); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 358 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6166, TL_IS_6167, TL_IS_6168); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 359 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6169, TL_IS_6170, TL_IS_6171); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 360 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6172, TL_IS_6173, TL_IS_6174); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 361 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6175, TL_IS_6176, TL_IS_6177); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 362 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6178, TL_IS_6179, TL_IS_6180); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 363 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6181, TL_IS_6182, TL_IS_6183); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 364 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6184, TL_IS_6185, TL_IS_6186); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 365 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6187, TL_IS_6188, TL_IS_6189); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 366 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6190, TL_IS_6191, TL_IS_6192); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 367 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6193, TL_IS_6194, TL_IS_6195); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 368 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6196, TL_IS_6197, TL_IS_6198); 
{
#line 381 "inbuild/supervisor-module/Chapter 7/General Index.w"
	if (cd->id.use_simplified_letter_rows) WRITE(" / ");
	else {
		HTML_CLOSE("td");
		HTML_OPEN_WITH("td", "class=\"letterinrow\"");
	}

}
#line 369 "inbuild/supervisor-module/Chapter 7/General Index.w"
;
	Indexes__general_link(OUT, TL_IS_6199, TL_IS_6200, TL_IS_6201);
	if (cd->id.use_simplified_letter_rows) {
		HTML_CLOSE("p");
	} else {
		HTML_CLOSE("td");
		HTML_CLOSE("tr");
		HTML_CLOSE("table");
	}
}

#line 392 "inbuild/supervisor-module/Chapter 7/General Index.w"
void Indexes__majuscule_heading(OUTPUT_STREAM, compiled_documentation *cd,
	text_stream *display_text, int single_letter) {
	if (cd->id.use_simplified_letter_rows) {
		if (single_letter == 1) {
			HTML__begin_div_with_class_S(OUT, TL_IS_6202, __FILE__, __LINE__);
		} else {
			HTML__begin_div_with_class_S(OUT, TL_IS_6203, __FILE__, __LINE__);
		}
		HTML_OPEN_WITH("span", "class=\"majusculelettering\"");
		WRITE("%S", display_text);
		HTML_CLOSE("span");
		HTML__end_div(OUT);
	} else {
		WRITE("<b>%S</b>", display_text);
	}
}

#line 19 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
dictionary *example_index_data_by_rubric = NULL;

#line 30 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
void ExamplesIndex__add_to_alphabetic_examples_index(compiled_documentation *cd,
	text_stream *given_rubric, markdown_item *index_to_S, IFM_example *index_to_E, int bold_flag) {
	TEMPORARY_TEXT(sort_key)
	TEMPORARY_TEXT(subtitle)
	Str__copy(sort_key, given_rubric);
	IndexLemmas__improve_alphabetisation(cd, sort_key);

	example_index_data *eid = CREATE(example_index_data);
	eid->alpha_index_embolden = bold_flag;
	eid->alpha_index_rubric = Str__duplicate(given_rubric);
	eid->alpha_index_subtitle = Str__duplicate(subtitle);
	eid->alpha_index_to_S = index_to_S;
	eid->alpha_index_to_E = index_to_E;
	eid->sort_key = Str__duplicate(sort_key);

	if (example_index_data_by_rubric == NULL)
		example_index_data_by_rubric = Dictionaries__new(100, FALSE);
	Dictionaries__create(example_index_data_by_rubric, sort_key);
	Dictionaries__write_value(example_index_data_by_rubric, sort_key, (void *) eid);
}

#line 54 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
void ExamplesIndex__write_alphabetical_examples_index(OUTPUT_STREAM, compiled_documentation *cd) {
	
{
#line 90 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
	IFM_example *E;
	LOOP_OVER_LINKED_LIST(E, IFM_example, cd->examples) {
		if (Str__len(E->ex_subtitle) > 0) {
			TEMPORARY_TEXT(index_as)
			WRITE_TO(index_as, "%S: %S", E->name, E->ex_subtitle);
			ExamplesIndex__add_to_alphabetic_examples_index(cd, index_as, NULL, E, TRUE);
			DISCARD_TEXT(index_as)
		} else if (Str__eq(E->ex_index, E->name)) {
			ExamplesIndex__add_to_alphabetic_examples_index(cd, E->ex_index, NULL, E, FALSE);
		} else {
			ExamplesIndex__add_to_alphabetic_examples_index(cd, E->name, NULL, E, TRUE);
			if (Str__len(E->ex_index) > 0)
				ExamplesIndex__add_to_alphabetic_examples_index(cd, E->ex_index, NULL, E, FALSE);
		}
	}

}
#line 55 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
;

	Indexes__alphabet_row(OUT, cd, 1);
	HTML_OPEN_WITH("table", "class=\"indextable\"");

	example_index_data **eid_list =
		Memory__calloc(NUMBER_CREATED(example_index_data), sizeof(example_index_data *), ARRAY_SORTING_MREASON);
	example_index_data *eid;
	LOOP_OVER(eid, example_index_data) eid_list[eid->allocation_id] = eid;
	qsort(eid_list, (size_t) NUMBER_CREATED(example_index_data), sizeof(example_index_data *),
		ExamplesIndex__sort_comparison);

	TEMPORARY_TEXT(current_subtitle)
	inchar32_t current_letter = 0;
	int first_letter_block = TRUE;
	for (int i=0; i<NUMBER_CREATED(example_index_data); i++) {
		example_index_data *eid = eid_list[i];
		inchar32_t initial = Str__get_first_char(eid->sort_key);
		if (Characters__isdigit(initial)) initial = '#';
		if (initial != current_letter) 
{
#line 113 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
	current_letter = initial;
	if (first_letter_block == FALSE) { HTML_TAG("br"); 
{
#line 129 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 114 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
; }
	inchar32_t uc_current_letter = Characters__toupper(current_letter);
	HTML_OPEN("tr");
	HTML_OPEN_WITH("td", "class=\"letterblock\"");
	TEMPORARY_TEXT(inc)
	PUT_TO(inc, uc_current_letter);
	HTML__anchor(OUT, inc);
	Indexes__majuscule_heading(OUT, cd, inc, TRUE);
	Indexes__note_letter(cd, uc_current_letter);
	DISCARD_TEXT(inc)
	HTML_CLOSE("td");
	HTML_OPEN("td");
	first_letter_block = FALSE;

}
#line 74 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
;
		TEMPORARY_TEXT(url)
		
{
#line 107 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
	if (eid->alpha_index_to_S)
		WRITE_TO(url, "%S", MarkdownVariations__URL_for_heading(eid->alpha_index_to_S));
	else if (eid->alpha_index_to_E)
		WRITE_TO(url, "%S", MarkdownVariations__URL_for_heading(eid->alpha_index_to_E->cue));

}
#line 76 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
;
		
{
#line 133 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
	HTML_OPEN_WITH("p", "class=\"indexentry\"");
	if (Str__len(eid->alpha_index_subtitle) > 0) {
		if (Str__ne(eid->alpha_index_subtitle, current_subtitle)) {
			WRITE("<b>%S</b><br />", eid->alpha_index_subtitle);
			Str__copy(current_subtitle, eid->alpha_index_subtitle);
		}
		WRITE("&#160;&#160;&#160;&#160;");
	}

	if (eid->alpha_index_embolden == TRUE) { HTML_OPEN("b"); }
	TEMPORARY_TEXT(link_text)
	Str__copy(link_text, eid->alpha_index_rubric);
	Indexes__escape_HTML_characters_in(link_text);
	Indexes__general_link(OUT, TL_IS_6204, url, link_text);
	DISCARD_TEXT(link_text)

	if (eid->alpha_index_embolden == TRUE) { HTML_CLOSE("b"); }
	HTML_CLOSE("p");

}
#line 77 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
;
		DISCARD_TEXT(url)
	}
	
{
#line 129 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 80 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
;

	HTML_CLOSE("table");
	HTML_OPEN("p"); HTML_CLOSE("p");
	Indexes__alphabet_row(OUT, cd, 2);
	Memory__I7_free(eid_list, ARRAY_SORTING_MREASON,
		NUMBER_CREATED(example_index_data)*((int) sizeof(example_index_data *)));
}

#line 153 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
int ExamplesIndex__sort_comparison(const void *ent1, const void *ent2) {
	const example_index_data *L1 = *((const example_index_data **) ent1);
	const example_index_data *L2 = *((const example_index_data **) ent2);
	return Str__cmp(L1->sort_key, L2->sort_key);
}

#line 162 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
void ExamplesIndex__write_thematic_examples_index(OUTPUT_STREAM, compiled_documentation *cd) {
	ExamplesIndex__write_index_for_volume(OUT, cd, FALSE);
}

#line 169 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
void ExamplesIndex__write_numerical_examples_index(OUTPUT_STREAM, compiled_documentation *cd) {
	ExamplesIndex__write_index_for_volume(OUT, cd, TRUE);
}

#line 174 "inbuild/supervisor-module/Chapter 7/Examples Index.w"
void ExamplesIndex__write_index_for_volume(OUTPUT_STREAM, compiled_documentation *cd,
	int which_way) {
	DocumentationRenderer__render_toc(OUT, cd);
}
