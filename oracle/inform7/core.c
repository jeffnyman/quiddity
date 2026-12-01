/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 36 "inform7/core-module/Chapter 1/Compilation Settings.w"
nonterminal *notable_use_option_name_NTM = NULL;

#line 26 "inform7/core-module/Chapter 3/Plugin Calls.w"
nonterminal *language_element_NTM = NULL;

#line 23 "inform7/core-module/Chapter 1/Core Module.w"
compiler_feature *naming_feature, *counting_feature;

#line 25 "inform7/core-module/Chapter 1/Core Module.w"
void CoreModule__start(void) {
	Features__activate_core();
	naming_feature = Features__new(&Naming__start, TL_IS_6205, core_feature);
	counting_feature = Features__new(&InstanceCounting__start, TL_IS_6206, core_feature);

	Log__declare_aspect(TASK_QUEUE_DA, U"task queue", FALSE, FALSE);
	Log__declare_aspect(INTER_DA, U"inter", FALSE, FALSE);
	Log__declare_aspect(INFORM_INTER_DA, U"inform inter", FALSE, FALSE);

	Writers__register_writer_I('B', &CoreModule__writer);
	CorePreform__set_core_internal_NTIs();
	CoreSyntax__declare_annotations();
	InternalTests__begin();
}
void CoreModule__end(void) {
}

#line 46 "inform7/core-module/Chapter 1/Core Module.w"
void CoreModule__writer(OUTPUT_STREAM, char *format_string, int wn) {
	if (Time__fixed()) {
		if (wn) WRITE("9Z99");
		else WRITE("Inform 7.99.99");
	} else {
		if (wn) WRITE("6Y13");
		else WRITE("Inform 10.2.0");
	}
}

#line 11 "inform7/core-module/Chapter 1/What To Compile.w"
stopwatch_timer *inform7_timer = NULL, *supervisor_timer = NULL;

#line 13 "inform7/core-module/Chapter 1/What To Compile.w"
void Task__start_timers(void) {
	inform7_timer = Time__start_stopwatch(NULL, TL_IS_6207);
	supervisor_timer = Time__start_stopwatch(inform7_timer, TL_IS_6208);
}
void Task__stop_timers(void) {
	Time__stop_stopwatch(inform7_timer);
}
void Task__log_stopwatch(void) {
	Time__log_timing(inform7_timer, inform7_timer->time_taken);
}

#line 57 "inform7/core-module/Chapter 1/What To Compile.w"
compile_task_data *inform7_task = NULL;
parse_node_tree *latest_syntax_tree = NULL;

#line 60 "inform7/core-module/Chapter 1/What To Compile.w"
int Task__carry_out(build_step *S) {
	int project_bundle_exists = TRUE;
	Time__stop_stopwatch(supervisor_timer);
	inform_project *project = ProjectBundleManager__from_copy(S->associated_copy);
	if (project == NULL) {
		project = ProjectFileManager__from_copy(S->associated_copy);
		project_bundle_exists = FALSE;
	}
	if (project == NULL) internal_error("no project");
	latest_syntax_tree = project->syntax_tree;

	DocReferences__read_xrefs();
	Task__issue_problems_arising(project->as_copy->vertex);
	Features__allow_activation_functions();
	Features__run_activation_functions();

	if (problem_count > 0) return FALSE;

	if (inform7_task) internal_error("cannot re-enter with new task");
	inform7_task = CREATE(compile_task_data);
	inform7_task->task = S;
	inform7_task->project = project;
	inform7_task->path = S->associated_copy->location_if_path;
	inform7_task->build = Projects__build_path(project);
	inform7_task->materials = Projects__materials_path(project);
	inform7_task->existing_storyfile = NULL;
	inform7_task->stage_of_compilation = -1;
	inform7_task->next_resource_number = 3;

	DefaultLanguage__set(Projects__get_language_of_syntax(project));
	if (project_bundle_exists) Gitignoring__automatic(project);

	int rv = Sequence__carry_out(TargetVMs__debug_enabled(inform7_task->task->for_vm));
	return rv;
}

#line 100 "inform7/core-module/Chapter 1/What To Compile.w"
pathname *Task__build_folder(void) {
	if (inform7_task->build)
		if (Pathnames__create_in_file_system(inform7_task->build) == FALSE)
			return NULL;
	return inform7_task->build;
}

#line 115 "inform7/core-module/Chapter 1/What To Compile.w"
void Task__issue_problems_arising(build_vertex *V) {
	if (V->type == COPY_VERTEX)
		SourceProblems__issue_problems_arising(V->as_copy);
	build_vertex *W;
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->build_edges)
		Task__issue_problems_arising(W);
	LOOP_OVER_LINKED_LIST(W, build_vertex, V->use_edges)
		Task__issue_problems_arising(W);
}

#line 129 "inform7/core-module/Chapter 1/What To Compile.w"
void Task__advance_stage_to(int stage, text_stream *name, int X, int debugging,
	stopwatch_timer *timer) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (stage <= inform7_task->stage_of_compilation) internal_error("not an advance");
	if (stage >= 20) internal_error("went too far");
	if ((inform7_task->stage_of_compilation >= 0) && (problem_count == 0))
		PluginCalls__production_line(inform7_task->stage_of_compilation, debugging, timer);
	char *roman[] = {
		"I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X",
		"XI", "XII", "XIII", "XIV", "XV", "XVI", "XVII", "XVIII", "XIX", "XX" };
	if (problem_count == 0) {
		Log__new_phase(roman[stage], name);
		if (X >= 0) ProgressBar__update(X, 0);
	}
	inform7_task->stage_of_compilation = stage;
}
int Task__is_before_stage(int stage) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (inform7_task->stage_of_compilation < stage) return TRUE;
	return FALSE;
}
int Task__is_during_stage(int stage) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (inform7_task->stage_of_compilation == stage) return TRUE;
	return FALSE;
}
int Task__is_after_stage(int stage) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (inform7_task->stage_of_compilation > stage) return TRUE;
	return FALSE;
}

#line 164 "inform7/core-module/Chapter 1/What To Compile.w"
inform_project *Task__project(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return inform7_task->project;
}

#line 169 "inform7/core-module/Chapter 1/What To Compile.w"
target_vm *Task__vm(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return inform7_task->task->for_vm;
}

#line 174 "inform7/core-module/Chapter 1/What To Compile.w"
int Task__veto_number(int X) {
	if (((X > 32767) || (X < -32768)) &&
		(TargetVMs__is_16_bit(Task__vm()))) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LiteralOverflow),
			"you use a number which is too large",
			"at least with the Settings for this project as they currently "
			"are. (Change to Glulx to be allowed to use much larger numbers.)");
		return TRUE;
	}
	return FALSE;
}

#line 186 "inform7/core-module/Chapter 1/What To Compile.w"
inbuild_edition *Task__edition(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return inform7_task->project->as_copy->edition;
}

#line 191 "inform7/core-module/Chapter 1/What To Compile.w"
parse_node_tree *Task__syntax_tree(void) {
	return latest_syntax_tree;
}

#line 195 "inform7/core-module/Chapter 1/What To Compile.w"
inform_language *Task__language_of_syntax(void) {
	return Projects__get_language_of_syntax(Task__project());
}

#line 199 "inform7/core-module/Chapter 1/What To Compile.w"
void Task__add_kind_inventions(void) {
	StarTemplates__transcribe_all(Task__syntax_tree());
}

#line 203 "inform7/core-module/Chapter 1/What To Compile.w"
void Task__verify(void) {
	VerifyTree__verify_integrity(Task__syntax_tree());
	VerifyTree__verify_structure(Task__syntax_tree());
}

#line 212 "inform7/core-module/Chapter 1/What To Compile.w"
void Task__warn_about_deprecated_nests(void) {
	inform_project *project = Task__project();
	inform_extension *ext;
	LOOP_OVER_LINKED_LIST(ext, inform_extension, project->extensions_included) {
		inbuild_nest *N = Copies__origin(ext->as_copy);
		if (Nests__is_deprecated(N)) {
			TEMPORARY_TEXT(ename)
			Copies__write_copy(ename, ext->as_copy);
			Problems__quote_stream(1, ename);
			StandardProblems__handmade_warning(Task__syntax_tree(), _p_(Untestable));
			Problems__issue_warning_segment(
				"The extension '%1' was included from an external location, that is, "
				"from outside of this project's materials folder. That's allowed, and "
				"is how most authors managed things until 2023, but we now recommend "
				"moving all extensions needed for a project (other than those built "
				"into Inform itself) into the project's materials folder. "
				"If you do, this warning will go away.");
			Problems__issue_warning_end();
		}
	}
}

#line 246 "inform7/core-module/Chapter 1/What To Compile.w"
int Task__get_next_free_blorb_resource_ID(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return inform7_task->next_resource_number++;
}

#line 255 "inform7/core-module/Chapter 1/What To Compile.w"
int Task__rng_seed(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return inform7_task->project->fix_rng;
}

#line 264 "inform7/core-module/Chapter 1/What To Compile.w"
void Task__make_built_in_kind_constructors(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	Projects__load_built_in_kind_constructors(inform7_task->project);
}

#line 269 "inform7/core-module/Chapter 1/What To Compile.w"
int Task__begin_execution_at_to_begin(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (Projects__Main_defined(inform7_task->project)) return FALSE;
	return TRUE;
}

#line 309 "inform7/core-module/Chapter 1/What To Compile.w"
filename *Task__uuid_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return Filenames__in(inform7_task->path, TL_IS_6209);
}
filename *Task__ifiction_record_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return Filenames__in(inform7_task->path, TL_IS_6210);
}
filename *Task__licenses_file(int as_HTML) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (as_HTML) return Filenames__in(inform7_task->path, TL_IS_6211);
	return Filenames__in(inform7_task->path, TL_IS_6212);
}
filename *Task__manifest_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return Filenames__in(inform7_task->path, TL_IS_6213);
}
filename *Task__blurb_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return Filenames__in(inform7_task->path, TL_IS_6214);
}

#line 337 "inform7/core-module/Chapter 1/What To Compile.w"
filename *Task__cblorb_report_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return Filenames__in(Task__build_folder(), TL_IS_6215);
}
filename *Task__parse_tree_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return Filenames__in(Task__build_folder(), TL_IS_6216);
}

#line 353 "inform7/core-module/Chapter 1/What To Compile.w"
filename *Task__storyfile_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	build_vertex *V = inform7_task->project->unblorbed_vertex;
	if (V == NULL) return NULL;
	return V->as_file;
}

#line 369 "inform7/core-module/Chapter 1/What To Compile.w"
pathname *Task__index_path(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	pathname *P = Pathnames__down(inform7_task->path, TL_IS_6217);
	if (Pathnames__create_in_file_system(P)) return P;
	return NULL;
}

#line 380 "inform7/core-module/Chapter 1/What To Compile.w"
void Task__write_XML_headings_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (inform7_task->project->stand_alone == FALSE)
		Headings__write_as_XML(Task__syntax_tree(), IndexLocations__xml_headings_filename());
}

#line 401 "inform7/core-module/Chapter 1/What To Compile.w"
int Task__wraps_existing_storyfile(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return (inform7_task->existing_storyfile != NULL)?TRUE:FALSE;
}
void Task__set_existing_storyfile(text_stream *name) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (name == NULL) {
		TEMPORARY_TEXT(leaf)
		WRITE_TO(leaf, "story.%S", TargetVMs__get_unblorbed_extension(Task__vm()));
		inform7_task->existing_storyfile = Filenames__in(inform7_task->materials, leaf);
		DISCARD_TEXT(leaf)
	} else {
		inform7_task->existing_storyfile = Filenames__in(inform7_task->materials, name);
	}
}
filename *Task__existing_storyfile_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return inform7_task->existing_storyfile;
}

#line 428 "inform7/core-module/Chapter 1/What To Compile.w"
filename *Task__large_cover_art_file(int JPEG) {
	if (inform7_task == NULL) internal_error("there is no current task");
	if (JPEG) return Filenames__in(inform7_task->materials, TL_IS_6218);
	return Filenames__in(inform7_task->materials, TL_IS_6219);
}
filename *Task__epsmap_file(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return Filenames__in(inform7_task->materials, TL_IS_6220);
}

#line 442 "inform7/core-module/Chapter 1/What To Compile.w"
pathname *Task__resources_path(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return inform7_task->materials;
}

#line 447 "inform7/core-module/Chapter 1/What To Compile.w"
text_stream *Task__figures_department(void) {
	return TL_IS_6221;
}
text_stream *Task__sounds_department(void) {
	return TL_IS_6222;
}
text_stream *Task__data_department(void) {
	return TL_IS_6223;
}

#line 463 "inform7/core-module/Chapter 1/What To Compile.w"
pathname *Task__release_path(void) {
	if (inform7_task == NULL) internal_error("there is no current task");
	return Pathnames__down(inform7_task->materials, TL_IS_6224);
}
pathname *Task__released_figures_path(void) {
	return Pathnames__down(Task__release_path(), TL_IS_6225);
}
pathname *Task__released_sounds_path(void) {
	return Pathnames__down(Task__release_path(), TL_IS_6226);
}
pathname *Task__released_interpreter_path(void) {
	return Pathnames__down(Task__release_path(), TL_IS_6227);
}

#line 483 "inform7/core-module/Chapter 1/What To Compile.w"
int write_EPS_format_map = FALSE;

#line 485 "inform7/core-module/Chapter 1/What To Compile.w"
int do_not_generate_index = FALSE; 
void Task__disable_or_enable_index(int which) {
	do_not_generate_index = which;
}
int do_not_generate_problems = FALSE; 
void Task__disable_or_enable_problems(int which) {
	do_not_generate_problems = which;
}
int do_not_update_extensions_index = FALSE; 
void Task__disable_or_enable_extensions_update(int which) {
	do_not_update_extensions_index = which;
}

#line 498 "inform7/core-module/Chapter 1/What To Compile.w"
int Task__problems_enabled(void) {
	return do_not_generate_problems?FALSE:TRUE;
}

#line 505 "inform7/core-module/Chapter 1/What To Compile.w"
int inform7_index_requirements = 0;
void Task__specify_index_requirements(void) {
	inform7_index_requirements = 0;
	if (do_not_generate_index == FALSE)
		inform7_index_requirements |= INDEX_REQUIRED_BIT;
	if (do_not_update_extensions_index == FALSE)
		inform7_index_requirements |= EXTENSIONS_INDEX_REQUIRED_BIT;
	if (write_EPS_format_map)
		inform7_index_requirements |= EPS_MAP_REQUIRED_BIT;
}

#line 516 "inform7/core-module/Chapter 1/What To Compile.w"
int Task__get_index_requirements(void) {
	return inform7_index_requirements;
}

#line 35 "inform7/core-module/Chapter 1/How To Compile.w"
text_stream *current_sequence_bench = NULL;

#line 37 "inform7/core-module/Chapter 1/How To Compile.w"
int Sequence__carry_out(int debugging) {
	stopwatch_timer *sequence_timer =
		Time__start_stopwatch(inform7_timer, TL_IS_6228);
	current_sequence_bench = Str__new();
	
{
#line 111 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(SUBDIVIDING_CSEQ, TL_IS_6230,
		-1, debugging, sequence_timer);
	BENCH(CompilationSettings__initialise_gcs)
	BENCH(Emit__create_emission_tree)
	BENCH(Hierarchy__establish)
	BENCH(GenericModule__compile);
	BENCH(NameResolution__make_the_tree)
	BENCH(Task__write_XML_headings_file)
	BENCH(CompilationUnits__determine)
	BENCH(Task__warn_about_deprecated_nests)

}
#line 41 "inform7/core-module/Chapter 1/How To Compile.w"
;
	
{
#line 128 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(BUILT_IN_STUFF_CSEQ, TL_IS_6231,
		-1, debugging, sequence_timer);
	BENCH(InferenceSubjects__make_built_in);
	BENCH(Task__make_built_in_kind_constructors);
	BENCH(BinaryPredicateFamilies__first_stock)
	BENCH(BootVerbs__make_built_in)
	BENCH(Instances__make_instances_from_Neptune);

}
#line 42 "inform7/core-module/Chapter 1/How To Compile.w"
;
	
{
#line 137 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(SEMANTIC_ANALYSIS_CSEQ, TL_IS_6232,
		1, debugging, sequence_timer);
	BENCH(MajorNodes__pre_pass)
	BENCH(Task__verify)
	Task__advance_stage_to(ASSERTIONS_PASS_1_CSEQ, TL_IS_6233,
		2, debugging, sequence_timer);
	BENCH(MajorNodes__pass_1)
	BENCH(Tables__traverse_to_stock)
	BENCH(LiteralPatterns__after_pass_1)
	BENCH(Dialogue__after_pass_1)
	Task__advance_stage_to(ASSERTIONS_PASS_2_CSEQ, TL_IS_6234,
		-1, debugging, sequence_timer);
	BENCH(MajorNodes__pass_2)
	BENCH(DialogueBeats__decide_cue_topics)
	BENCH(LicenceDeclaration__check_licences)
	BENCH(BibliographicData__fill_licence_variables)

}
#line 43 "inform7/core-module/Chapter 1/How To Compile.w"
;
	
{
#line 155 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(MODEL_CSEQ, TL_IS_6235,
		-1, debugging, sequence_timer);
	BENCH(RTKindDeclarations__declare_base_kinds)
	BENCH(Translations__traverse_for_late_namings)
	BENCH(OrderingInstances__objects_in_definition_sequence)
	Task__advance_stage_to(MODEL_COMPLETE_CSEQ, TL_IS_6236,
		-1, debugging, sequence_timer);
	BENCH(World__stages_II_and_III)
	BENCH(World__stage_IV)

}
#line 44 "inform7/core-module/Chapter 1/How To Compile.w"
;
	
{
#line 166 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(TABLES_CSEQ, TL_IS_6237,
		-1, debugging, sequence_timer);
	BENCH(Measurements__validate_definitions)
	BENCH(BinaryPredicateFamilies__second_stock)
	BENCH(Tables__check_tables_for_kind_clashes)

}
#line 45 "inform7/core-module/Chapter 1/How To Compile.w"
;
	
{
#line 173 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(AUGMENT_CSEQ, TL_IS_6238,
		-1, debugging, sequence_timer);
	BENCH(World__stage_V)
	BENCH(MappingHints__traverse_for_map_parameters)

}
#line 46 "inform7/core-module/Chapter 1/How To Compile.w"
;
	
{
#line 179 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(PHRASES_CSEQ, TL_IS_6239,
		3, debugging, sequence_timer);
	BENCH(LiteralPatterns__define_named_phrases)
	BENCH(ImperativeDefinitions__assess_all)
	BENCH(Equations__traverse_to_stock)
	BENCH(Tables__traverse_to_stock)
	BENCH(RTRulebooks__RulebookOutcomePrintingRule)

}
#line 47 "inform7/core-module/Chapter 1/How To Compile.w"
;
	
{
#line 191 "inform7/core-module/Chapter 1/How To Compile.w"
	if ((debugging) && (problem_count == 0)) {
		int tests_run = InternalTests__run(1);
		if (tests_run > 0) exit(0);
	}

}
#line 48 "inform7/core-module/Chapter 1/How To Compile.w"
;
	
{
#line 199 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(INTER1_CSEQ, TL_IS_6240,
		4, debugging, sequence_timer);
	BENCH(RTUseOptions__compile)
	BENCH(RTCommandGrammars__compile_non_generic_constants)
	BENCH(Interventions__make_all)
	BENCH(RTKindConstructors__assign_declaration_sequence_numbers)
	BENCH(RTKindConstructors__compile)
	BENCH(RTLiteralPatterns__compile)

}
#line 49 "inform7/core-module/Chapter 1/How To Compile.w"

	
{
#line 209 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(INTER2_CSEQ, TL_IS_6241,
		-1, debugging, sequence_timer);
	BENCH(CompletionModule__compile);
	BENCH(RTProperties__compile)
	BENCH(RTKindConstructors__compile_permissions)
	BENCH(InferenceSubjects__emit_all)
	BENCH(Tables__complete)
	BENCH(RTTables__compile)
	BENCH(RTTableColumns__compile)
	BENCH(RTEquations__compile)
	BENCH(ImperativeDefinitions__compile_first_block)
	BENCH(RTDialogueBeats__compile)
	BENCH(RTDialogueLines__compile)
	BENCH(RTDialogueChoices__compile)
	BENCH(RTRules__compile)
	BENCH(RTRulebooks__compile)
	BENCH(RTRulebooks__compile_nros)
	BENCH(RTActivities__compile)
	BENCH(RTVerbs__compile_conjugations)
	BENCH(RTVerbs__compile_forms)
	BENCH(CompilationUnits__complete_metadata);

}
#line 50 "inform7/core-module/Chapter 1/How To Compile.w"

	
{
#line 232 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(INTER3_CSEQ, TL_IS_6242,
		-1, debugging, sequence_timer);
	BENCH(PhraseRequests__invoke_to_begin)
	BENCH(Closures__compile_closures)
	BENCH(Sequence__undertake_queued_tasks)
	BENCH(RTRelations__compile)
	BENCH(RTAdjectives__compile_mdef_test_functions)
	BENCH(Sequence__undertake_queued_tasks)
	BENCH(RTPhrasebook__compile_entries);
	BENCH(RTMappingHints__compile)

}
#line 51 "inform7/core-module/Chapter 1/How To Compile.w"

	
{
#line 244 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(INTER4_CSEQ, TL_IS_6243,
		-1, debugging, sequence_timer);

}
#line 52 "inform7/core-module/Chapter 1/How To Compile.w"

	
{
#line 248 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(INTER5_CSEQ, TL_IS_6244,
		-1, debugging, sequence_timer);
	BENCH(Sequence__undertake_queued_tasks)
	BENCH(RTKindIDs__compile_structures)
	BENCH(Sequence__undertake_queued_tasks)
	BENCH(Sequence__allow_no_further_queued_tasks)
	BENCH(TheHeap__compile_configuration)
	BENCH(Rules__check_response_usages)
	BENCH(Responses__declare_deferred_inames)
	BENCH(LocalParking__compile_array)
	BENCH(RTBibliographicData__IFID_text)
	BENCH(Sequence__lint_inter)

}
#line 53 "inform7/core-module/Chapter 1/How To Compile.w"

	
{
#line 262 "inform7/core-module/Chapter 1/How To Compile.w"
	Task__advance_stage_to(BIBLIOGRAPHIC_CSEQ, TL_IS_6245,
		-1, debugging, sequence_timer);
	BENCH(Hierarchy__log);
	if ((debugging) && (problem_count == 0)) {
		int tests_run = InternalTests__run(2);
		if (tests_run > 0) exit(0);
	}
	BENCH(Task__specify_index_requirements);
	if (Log__aspect_switched_on(INTER_DA))
		InterSkill__set_debugging();
	if (Log__aspect_switched_on(INFORM_INTER_DA))
		TextualInter__write(DL, Emit__tree(), NULL);
	linked_list *L = Dash__phrases_to_log();
	if (L) {
		LOG("Phrase or rule bodies for which textual Inter was requested by '***':\n");
		int n = 1;
		inter_package *pack;
		LOOP_OVER_LINKED_LIST(pack, inter_package, L) {
			LOG("\n%d. Package at $6:\n", n++, pack);
			TextualInter__write_package(DL, Emit__tree(), pack);
		}
	}

}
#line 54 "inform7/core-module/Chapter 1/How To Compile.w"
;
	if (problem_count == 0) Sequence__throw_error_if_subtasks_remain();
	Task__advance_stage_to(FINISHED_CSEQ, TL_IS_6229, -1, debugging, sequence_timer);
	Str__clear(current_sequence_bench);
	int cpu_time_used = Time__stop_stopwatch(sequence_timer);
	LOG("Compile CPU time: %d centiseconds\n", cpu_time_used);
	if (problem_count > 0) return FALSE;
	return TRUE;
}

#line 357 "inform7/core-module/Chapter 1/How To Compile.w"
compilation_subtask *Sequence__new_subtask(void (*agent)(struct compilation_subtask *),
	general_pointer gp, text_stream *desc) {
	compilation_subtask *t = CREATE(compilation_subtask);
	t->caused_by = NULL;
	t->next_task = NULL;
	t->agent = agent;
	t->data = gp;
	t->current_sentence_when_queued = current_sentence;
	t->description = desc;
	return t;
}

#line 382 "inform7/core-module/Chapter 1/How To Compile.w"
compilation_subtask *first_task = NULL, *last_task = NULL, *last_task_undetaken = NULL;
compilation_subtask *current_task = NULL, *current_horizon = NULL;
int task_queue_is_closed = FALSE;

#line 390 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__queue(void (*agent)(struct compilation_subtask *),
	general_pointer gp, text_stream *desc) {
	compilation_subtask *t = Sequence__new_subtask(agent, gp, desc);
	
{
#line 413 "inform7/core-module/Chapter 1/How To Compile.w"
	t->caused_by = current_task;
	if (first_task == NULL) { first_task = t; last_task = t; return; }
	if (current_horizon) {
		t->next_task = current_horizon->next_task;
		current_horizon->next_task = t;
		current_horizon = t;
	} else {
		t->next_task = NULL;
		last_task->next_task = t;
	}
	if (t->next_task == NULL) last_task = t;
	if (t->caused_by) WRITE_TO(t->description, " from [%d]", t->caused_by->allocation_id);
	else WRITE_TO(t->description, " from %S", current_sequence_bench);
	if (task_queue_is_closed) {
		LOG("offending task was: ");
		Sequence__write_task(DL, t);
		internal_error("too late to schedule further compilation tasks");
	}
	if (Log__aspect_switched_on(TASK_QUEUE_DA)) {
		LOG("queued:    ");
		Sequence__write_task(DL, t);
	}

}
#line 393 "inform7/core-module/Chapter 1/How To Compile.w"
;
}

#line 396 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__queue_at(void (*agent)(struct compilation_subtask *),
	general_pointer gp, text_stream *desc, parse_node *at) {
	compilation_subtask *t = Sequence__new_subtask(agent, gp, desc);
	t->current_sentence_when_queued = at;
	
{
#line 413 "inform7/core-module/Chapter 1/How To Compile.w"
	t->caused_by = current_task;
	if (first_task == NULL) { first_task = t; last_task = t; return; }
	if (current_horizon) {
		t->next_task = current_horizon->next_task;
		current_horizon->next_task = t;
		current_horizon = t;
	} else {
		t->next_task = NULL;
		last_task->next_task = t;
	}
	if (t->next_task == NULL) last_task = t;
	if (t->caused_by) WRITE_TO(t->description, " from [%d]", t->caused_by->allocation_id);
	else WRITE_TO(t->description, " from %S", current_sequence_bench);
	if (task_queue_is_closed) {
		LOG("offending task was: ");
		Sequence__write_task(DL, t);
		internal_error("too late to schedule further compilation tasks");
	}
	if (Log__aspect_switched_on(TASK_QUEUE_DA)) {
		LOG("queued:    ");
		Sequence__write_task(DL, t);
	}

}
#line 400 "inform7/core-module/Chapter 1/How To Compile.w"
;
}

#line 439 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__allow_no_further_queued_tasks(void) {
	task_queue_is_closed = TRUE;
}

#line 446 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__undertake_queued_tasks(void) {
	compilation_subtask *t;
	do {
		t = first_task;
		if (last_task_undetaken) t = last_task_undetaken->next_task;
		if (t) {
			last_task_undetaken = t;
			compilation_subtask *save_task = current_task;
			compilation_subtask *save_horizon = current_horizon;
			parse_node *save = current_sentence;
			current_task = t;
			current_horizon = t;
			current_sentence = t->current_sentence_when_queued;
			(*(t->agent))(t);
			if (Log__aspect_switched_on(TASK_QUEUE_DA)) {
				LOG("completed: ");
				Sequence__write_task(DL, t);
			}
			current_sentence = save;
			current_task = save_task;
			current_horizon = save_horizon;
			current_sentence = save;
		}
	} while (t);
}

#line 475 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__throw_error_if_subtasks_remain(void) {
	if (first_task) {
		compilation_subtask *t = first_task;
		if (last_task_undetaken) t = last_task_undetaken->next_task;
		if (t) {
			Sequence__write_from(DL, t);
			internal_error("there are compilation tasks never reached");
		}
	}
}

#line 486 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__backtrace(void) {
	compilation_subtask *t = current_task;
	int d = 0;
	while (t) {
		if (d++ == 0) LOG("During compilation task: ");
		else LOG("caused by compilation task: ");
		Sequence__write_task(DL, t);
		t = t->caused_by;
	}
	if (Str__len(current_sequence_bench) > 0)
		LOG("During bench %S\n", current_sequence_bench);
}

#line 502 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__write_from(OUTPUT_STREAM, compilation_subtask *t) {
	while (t) {
		Sequence__write_task(OUT, t);
		t = t->next_task;
	}
}

#line 509 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__write_task(OUTPUT_STREAM, compilation_subtask *t) {
	if (t == NULL) WRITE("[NULL]\n");
	else WRITE("[%d] %S\n", t->allocation_id, t->description);
}

#line 517 "inform7/core-module/Chapter 1/How To Compile.w"
void Sequence__lint_inter(void) {
	InterInstruction__tree_lint(Emit__tree());
}

#line 9 "inform7/core-module/Chapter 1/Core Preform.w"
int CorePreform__load(inform_language *L) {
	if (L == NULL) internal_error("can't load preform from null language");
	filename *F = Filenames__in(Languages__path_to_bundle(L), TL_IS_6246);
	int nonterminals_declared = LoadPreform__load(F, L);
	LOG("%d Preform nonterminals read from %f\n", nonterminals_declared, F);
	return nonterminals_declared;
}

#line 25 "inform7/core-module/Chapter 1/Core Preform.w"
void CorePreform__preform_error(word_assemblage base_text, nonterminal *nt,
	production *pr, char *message) {
	if (pr) {
		LOG("The production at fault is:\n");
		Instrumentation__log_production(pr, FALSE); LOG("\n");
	}
	Problems__quote_nonterminal(1, nt);
	Problems__quote_text(2, message);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
	if (WordAssemblages__nonempty(base_text)) {
		Problems__quote_wa(5, &base_text);
		Problems__issue_problem_segment(
			"I'm having difficulties conjugating the verb '%5'. ");
	}

	TEMPORARY_TEXT(TEMP)
	if (pr) {
		Problems__quote_number(3, &(pr->match_number));
		ptoken *pt;
		for (pt = pr->first_pt; pt; pt = pt->next_pt) {
			Instrumentation__write_ptoken(TEMP, pt);
			if (pt->next_pt) WRITE_TO(TEMP, " ");
		}
		Problems__quote_stream(4, TEMP);
		Problems__issue_problem_segment(
			"There's a problem in Inform's linguistic grammar, which is probably "
			"set by a translation extension. The problem occurs in line %3 of "
			"%1 ('%4'): %2.");
	} else {
		Problems__issue_problem_segment(
			"There's a problem in Inform's linguistic grammar, which is probably "
			"set by a translation extension. The problem occurs in the definition of "
			"%1: %2.");
	}
	Problems__issue_problem_end();
	DISCARD_TEXT(TEMP)
}

#line 68 "inform7/core-module/Chapter 1/Core Preform.w"
void CorePreform__inflections_problem(nonterminal *nt, inform_language *nl,
	text_stream *err) {
	if (nl) Problems__quote_wording(1, nl->instance_name);
	Problems__quote_stream(2, err);
	Problems__quote_nonterminal(3, nt);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
	Problems__issue_problem_segment(
		"An error occurred with the Preform syntax used to specify the grammar "
		"of source text. If this occurs with English, that's a bug in the compiler, "
		"and should be reported. But if it occurs with languages other than English, "
		"there's an issue with the language definition, which should be reported "
		"to its maintainer. At any rate, this compilation can't go further. ");
	if (nt) {
		Problems__issue_problem_segment(
			"%PThe nonterminal causing problems is %3. ");
	}
	if (nl) {
		Problems__issue_problem_segment(
			"%PThe natural language affected is '%1'. ");
	}
	Problems__issue_problem_segment(
		"%PThe problem as reported by Preform is: %2.");
	Problems__issue_problem_end();
}

#line 104 "inform7/core-module/Chapter 1/Core Preform.w"
void CorePreform__set_core_internal_NTIs(void) {
	NTI__give_nt_reserved_incidence_bit(s_adjective_NTM, ADJECTIVE_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(s_object_instance_NTM, PROPER_NOUN_RES_NT_BIT);
}

#line 117 "inform7/core-module/Chapter 1/Core Preform.w"
void CorePreform__set_core_internal_requirements(void) {
	NTI__every_word_in_match_must_have_my_NTI_bit(s_adjective_NTM);
	CorePreform__mark_nt_as_requiring_itself_articled(s_object_instance_NTM);
	CorePreform__mark_nt_as_requiring_itself_articled(k_kind_variable_NTM);
	CorePreform__mark_nt_as_requiring_itself_articled(k_formal_variable_NTM);
	CorePreform__mark_nt_as_requiring_itself_articled(k_base_kind_NTM);
	CorePreform__mark_nt_as_requiring_itself_articled(k_kind_construction_NTM);
	CorePreform__mark_nt_as_requiring_itself_articled(k_kind_NTM);
	CorePreform__mark_nt_as_requiring_itself_articled(k_kind_of_kind_NTM);
}

#line 128 "inform7/core-module/Chapter 1/Core Preform.w"
void CorePreform__mark_nt_as_requiring_itself_articled(nonterminal *nt) {
	NTI__every_word_in_match_must_have_my_NTI_bit_or_this_one(nt,
		NTI__nt_incidence_bit(article_NTM));
}

#line 26 "inform7/core-module/Chapter 1/Progress Percentages.w"
int show_progress_indicator = TRUE; 
void ProgressBar__enable_or_disable(int which) {
	show_progress_indicator = which;
}

#line 31 "inform7/core-module/Chapter 1/Progress Percentages.w"
int last_progress_pc = -100;
int progress_stage_from[] = { 0, 5, 15, 20, 40, 100 };
char *progress_stage_name[] = {
	"Reading text",
	"Analysing sentences",
	"Drawing inferences",
	"Binding rulebooks",
	"Generating code"
};

#line 41 "inform7/core-module/Chapter 1/Progress Percentages.w"
void ProgressBar__update(int stage, float proportion) {
	int r1 = progress_stage_from[stage], r2 = progress_stage_from[stage+1];
	int pc = r1 + ((int) (proportion*(r2-r1)));
	if (show_progress_indicator == FALSE) return;
	if (pc-last_progress_pc < 3) return;
	WRITE_TO(STDERR, "++ %d%% (%s)\n", pc, progress_stage_name[stage]);
	STREAM_FLUSH(STDERR);
	last_progress_pc = pc;
}

#line 51 "inform7/core-module/Chapter 1/Progress Percentages.w"
void ProgressBar__final_state_of_progress_bar(void) {
	if (show_progress_indicator) {
		WRITE_TO(STDERR, "++ 100%% (Finishing work)\n");
		STREAM_FLUSH(STDERR);
	}
}

#line 62 "inform7/core-module/Chapter 1/Progress Percentages.w"
text_stream *ProgressBar__begin_outcome(void) {
	if (show_progress_indicator == FALSE) return NULL;
	WRITE_TO(STDERR, "++ Ended: ");
	return STDERR;
}

#line 68 "inform7/core-module/Chapter 1/Progress Percentages.w"
void ProgressBar__end_outcome(void) {
	if (show_progress_indicator == FALSE) return;
	WRITE_TO(STDERR, "\n");
	STREAM_FLUSH(STDERR);
}

#line 74 "inform7/core-module/Chapter 1/Progress Percentages.w"
int notable_use_option_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 37 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 0: *X = AUTHORIAL_MODESTY_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 38 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 1: *X = DYNAMIC_MEMORY_ALLOCATION_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 39 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 2: *X = MEMORY_ECONOMY_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 40 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 3: *X = NO_DEPRECATED_FEATURES_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 41 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 4: *X = NUMBERED_RULES_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 42 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 5: *X = SCORING_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 43 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 6: *X = NO_SCORING_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 44 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 7: *X = ENGINEERING_NOTATION_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 45 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 8: *X = UNABBREVIATED_OBJECT_NAMES_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 46 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 9: *X = NO_AUTO_PLURAL_NAMES_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 47 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 10: *X = INDEX_FIGURE_THUMBNAILS_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 48 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 11: *X = FAST_ROUTE_FINDING_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 49 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 12: *X = SLOW_ROUTE_FINDING_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 50 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 13: *X = DICTIONARY_RESOLUTION_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 51 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 14: *X = NAMELESS_ROOM_DESCRIPTIONS_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 52 "inform7/core-module/Chapter 1/Compilation Settings.w"
		case 15: *X = PROJECT_UUID_UO;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 75 "inform7/core-module/Chapter 1/Compilation Settings.w"
compilation_settings global_compilation_settings;

#line 80 "inform7/core-module/Chapter 1/Compilation Settings.w"
void CompilationSettings__initialise_gcs(void) {
	global_compilation_settings.allow_engineering_notation = FALSE;
	global_compilation_settings.dynamic_memory_allocation = 0;
	global_compilation_settings.index_figure_thumbnails = 50;
	global_compilation_settings.memory_economy_in_force = FALSE;
	global_compilation_settings.no_deprecated_features = FALSE;
	global_compilation_settings.no_verb_verb_exists = FALSE;
	global_compilation_settings.number_rules_in_index = FALSE;
	global_compilation_settings.ranking_table_given = FALSE;
	global_compilation_settings.scoring_option_set = NOT_APPLICABLE;
	global_compilation_settings.use_exact_parsing_option = FALSE;
    global_compilation_settings.no_auto_plural_names = FALSE;
	int N = 14;
	if (TargetVMs__is_16_bit(Task__vm())) N = 6;
	global_compilation_settings.dictionary_resolution = N;
	global_compilation_settings.fast_route_finding = FALSE;
	global_compilation_settings.slow_route_finding = FALSE;
	global_compilation_settings.project_UUID = NULL;
}

#line 105 "inform7/core-module/Chapter 1/Compilation Settings.w"
void CompilationSettings__set(int U, int N, text_stream *text, source_file *from) {
	compilation_settings *g = &global_compilation_settings;
	switch (U) {
		case AUTHORIAL_MODESTY_UO: {
			inform_extension *E = Extensions__corresponding_to(from);
			if (E == NULL) Extensions__set_general_authorial_modesty();
			else Extensions__set_authorial_modesty(E);
			break;
		}
		case ENGINEERING_NOTATION_UO:          g->allow_engineering_notation = TRUE; break;
		case MEMORY_ECONOMY_UO:                g->memory_economy_in_force = TRUE;  break;
		case NO_DEPRECATED_FEATURES_UO:        g->no_deprecated_features = TRUE;   break;
		case NO_SCORING_UO:                    g->scoring_option_set = FALSE;      break;
		case NUMBERED_RULES_UO:                g->number_rules_in_index = TRUE;    break;
		case SCORING_UO:                       g->scoring_option_set = TRUE;       break;
		case UNABBREVIATED_OBJECT_NAMES_UO:    g->use_exact_parsing_option = TRUE; break;
        case NO_AUTO_PLURAL_NAMES_UO:          g->no_auto_plural_names = TRUE;     break;
		case FAST_ROUTE_FINDING_UO:            g->fast_route_finding = TRUE;       break;
		case SLOW_ROUTE_FINDING_UO:            g->slow_route_finding = TRUE;       break;
		case PROJECT_UUID_UO:				   g->project_UUID = Str__duplicate(text); break;
	}
	if (N > 0) {
		switch (U) {
			case DYNAMIC_MEMORY_ALLOCATION_UO: g->dynamic_memory_allocation = N; break;
			case INDEX_FIGURE_THUMBNAILS_UO:   g->index_figure_thumbnails = N;   break;
			case DICTIONARY_RESOLUTION_UO:     g->dictionary_resolution = N;     break;
		}
	}
}

#line 135 "inform7/core-module/Chapter 1/Compilation Settings.w"
int CompilationSettings__using_exact_parsing_option(void) {
	if (global_compilation_settings.use_exact_parsing_option) return TRUE;
	return FALSE;
}

#line 45 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__create_node_types(void) {
	
{
#line 64 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
	NodeType__new(DEFN_CONT_NT, TL_IS_6247,           0, INFTY, L2_NCAT, ASSERT_NFLAG);

	NodeType__new(ALLOWED_NT, TL_IS_6248,               1, 1,     L3_NCAT, ASSERT_NFLAG);
	NodeType__new(EVERY_NT, TL_IS_6249,                   0, INFTY, L3_NCAT, ASSERT_NFLAG);
	NodeType__new(ADJECTIVE_NT, TL_IS_6250,           0, INFTY, L3_NCAT, ASSERT_NFLAG);
	NodeType__new(PROPERTYCALLED_NT, TL_IS_6251, 2, 2,     L3_NCAT, 0);
	NodeType__new(CREATED_NT, TL_IS_6252,               0, 0,     L3_NCAT, 0);

}
#line 46 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
;
	
{
#line 90 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
	NodeType__new(INVOCATION_LIST_NT, TL_IS_6253,                0, INFTY,   CODE_NCAT, 0);
	NodeType__new(CODE_BLOCK_NT, TL_IS_6254,	       					0, INFTY,	CODE_NCAT, 0);
	NodeType__new(INVOCATION_LIST_NT, TL_IS_6255,		   		0, INFTY,	CODE_NCAT, 0);
	NodeType__new(INVOCATION_LIST_SAY_NT, TL_IS_6256,		0, INFTY,	CODE_NCAT, 0);
	NodeType__new(INVOCATION_NT, TL_IS_6257,		   					0, INFTY,	CODE_NCAT, 0);
	NodeType__new(VOID_CONTEXT_NT, TL_IS_6258, 						0, INFTY,	CODE_NCAT, 0);
	NodeType__new(RVALUE_CONTEXT_NT, TL_IS_6259, 					0, INFTY,	CODE_NCAT, 0);
	NodeType__new(LVALUE_CONTEXT_NT, TL_IS_6260, 					0, INFTY,	CODE_NCAT, 0);
	NodeType__new(LVALUE_TR_CONTEXT_NT, TL_IS_6261, 			0, INFTY,	CODE_NCAT, 0);
	NodeType__new(SPECIFIC_RVALUE_CONTEXT_NT, TL_IS_6262,	0, INFTY,	CODE_NCAT, 0);
	NodeType__new(MATCHING_RVALUE_CONTEXT_NT, TL_IS_6263,	0, INFTY,	CODE_NCAT, 0);
	NodeType__new(NEW_LOCAL_CONTEXT_NT, TL_IS_6264,			0, INFTY,	CODE_NCAT, 0);
	NodeType__new(LVALUE_LOCAL_CONTEXT_NT, TL_IS_6265,		0, INFTY,	CODE_NCAT, 0);
	NodeType__new(CONDITION_CONTEXT_NT, TL_IS_6266,			0, INFTY,	CODE_NCAT, 0);

}
#line 47 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
;
	
{
#line 117 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
	NodeType__new(CONSTANT_NT, TL_IS_6267, 								0, 0,		RVALUE_NCAT, 0);
	NodeType__new(PHRASE_TO_DECIDE_VALUE_NT, TL_IS_6268,	1, 1,		RVALUE_NCAT, PHRASAL_NFLAG);

}
#line 48 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
;
	
{
#line 137 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
	NodeType__new(LOCAL_VARIABLE_NT, TL_IS_6269, 					0, 0,		LVALUE_NCAT, 0);
	NodeType__new(NONLOCAL_VARIABLE_NT, TL_IS_6270, 			0, 0,		LVALUE_NCAT, 0);
	NodeType__new(PROPERTY_VALUE_NT, TL_IS_6271, 					2, 2,		LVALUE_NCAT, 0);
	NodeType__new(TABLE_ENTRY_NT, TL_IS_6272, 						1, 4,		LVALUE_NCAT, 0);
	NodeType__new(LIST_ENTRY_NT, TL_IS_6273, 							2, 2,		LVALUE_NCAT, 0);

}
#line 49 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
;
	
{
#line 158 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
	NodeType__new(LOGICAL_NOT_NT, TL_IS_6274, 						1, 1,		COND_NCAT, 0);
	NodeType__new(LOGICAL_TENSE_NT, TL_IS_6275, 					1, 1,		COND_NCAT, 0);
	NodeType__new(LOGICAL_AND_NT, TL_IS_6276, 						2, 2,		COND_NCAT, 0);
	NodeType__new(LOGICAL_OR_NT, TL_IS_6277, 							2, 2,		COND_NCAT, 0);
	NodeType__new(TEST_PROPOSITION_NT, TL_IS_6278, 				0, 0,		COND_NCAT, 0);
	NodeType__new(TEST_PHRASE_OPTION_NT, TL_IS_6279, 			0, 0, 		COND_NCAT, 0);
	NodeType__new(TEST_VALUE_NT, TL_IS_6280, 							1, 1,		COND_NCAT, 0);

}
#line 50 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
;
}

#line 174 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__grant_parentage_permissions(void) {
	NodeType__allow_parentage_for_categories(L2_NCAT, CODE_NCAT);
	NodeType__allow_parentage_for_categories(CODE_NCAT, CODE_NCAT);
	NodeType__allow_parentage_for_categories(CODE_NCAT, LVALUE_NCAT);
	NodeType__allow_parentage_for_categories(CODE_NCAT, RVALUE_NCAT);
	NodeType__allow_parentage_for_categories(CODE_NCAT, COND_NCAT);
	NodeType__allow_parentage_for_categories(CODE_NCAT, UNKNOWN_NCAT);

	NodeType__allow_parentage_for_categories(COND_NCAT, COND_NCAT);
	NodeType__allow_parentage_for_categories(COND_NCAT, LVALUE_NCAT);
	NodeType__allow_parentage_for_categories(COND_NCAT, RVALUE_NCAT);
	NodeType__allow_parentage_for_categories(COND_NCAT, UNKNOWN_NCAT);
	NodeType__allow_parentage_for_categories(LVALUE_NCAT, COND_NCAT);
	NodeType__allow_parentage_for_categories(LVALUE_NCAT, LVALUE_NCAT);
	NodeType__allow_parentage_for_categories(LVALUE_NCAT, RVALUE_NCAT);
	NodeType__allow_parentage_for_categories(LVALUE_NCAT, UNKNOWN_NCAT);
	NodeType__allow_parentage_for_categories(RVALUE_NCAT, COND_NCAT);
	NodeType__allow_parentage_for_categories(RVALUE_NCAT, LVALUE_NCAT);
	NodeType__allow_parentage_for_categories(RVALUE_NCAT, RVALUE_NCAT);
	NodeType__allow_parentage_for_categories(RVALUE_NCAT, UNKNOWN_NCAT);
}

#line 204 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
int CoreSyntax__parentage_exceptions(node_type_t t_parent, int cat_parent,
	node_type_t t_child, int cat_child) {
	if ((t_parent == PHRASE_TO_DECIDE_VALUE_NT) &&
		(t_child == INVOCATION_LIST_NT)) return TRUE;
	return FALSE;
}

#line 219 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
int CoreSyntax__immutable(node_type_t t) {
	if (t == UNKNOWN_NT) return FALSE;
	node_type_metadata *metadata = NodeType__get_metadata(t);
	if ((metadata) &&
		((metadata->category == RVALUE_NCAT) ||
		(metadata->category == LVALUE_NCAT) ||
		(metadata->category == COND_NCAT))) return TRUE;
	return FALSE;
}

#line 234 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
int CoreSyntax__second_level(node_type_t t) {
	node_type_metadata *metadata = NodeType__get_metadata(t);
	if ((metadata) && (metadata->category == L2_NCAT)) return TRUE;
	return FALSE;
}

#line 246 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__declare_annotations(void) {
	CoreSyntax__declare_unit();
	CoreSyntax__declare_L2_annotations();
	CoreSyntax__declare_L3_annotations();
	CoreSyntax__declare_code_annotations();
	CoreSyntax__declare_spec_annotations();
}

#line 254 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__grant_annotation_permissions(void) {
	CoreSyntax__grant_unit_permissions();
	CoreSyntax__grant_L2_permissions();
	CoreSyntax__grant_L3_permissions();
	CoreSyntax__grant_code_permissions();
	CoreSyntax__grant_spec_permissions();
}

#line 271 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
MAKE_ANNOTATION_FUNCTIONS(unit, compilation_unit)

#line 273 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__declare_unit(void) {
	Annotations__declare_type(unit_ANNOT, CoreSyntax__write_unit_ANNOT);
}
void CoreSyntax__write_unit_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_unit(p))
		WRITE(" {unit: %d}", Node__get_unit(p)->allocation_id);
}

#line 281 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__grant_unit_permissions(void) {
	Annotations__allow_for_category(L1_NCAT, unit_ANNOT);
	Annotations__allow_for_category(L2_NCAT, unit_ANNOT);
	Annotations__allow_for_category(L3_NCAT, unit_ANNOT);
}

#line 309 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
MAKE_ANNOTATION_FUNCTIONS(beat_defined_here, dialogue_beat)
MAKE_ANNOTATION_FUNCTIONS(impdef, imperative_defn)
MAKE_ANNOTATION_FUNCTIONS(implicit_in_creation_of, inference_subject)
MAKE_ANNOTATION_FUNCTIONS(interpretation_of_subject, inference_subject)

#line 315 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__declare_L2_annotations(void) {
	Annotations__declare_type(
		beat_defined_here_ANNOT, CoreSyntax__write_beat_defined_here_ANNOT);
	Annotations__declare_type(
		classified_ANNOT, CoreSyntax__write_classified_ANNOT);
	Annotations__declare_type(
		clears_pronouns_ANNOT, CoreSyntax__write_clears_pronouns_ANNOT);
	Annotations__declare_type(
		dialogue_beat_clause_ANNOT, CoreSyntax__write_dialogue_beat_clause_ANNOT);
	Annotations__declare_type(
		dialogue_line_clause_ANNOT, CoreSyntax__write_dialogue_line_clause_ANNOT);
	Annotations__declare_type(
		dialogue_choice_clause_ANNOT, CoreSyntax__write_dialogue_choice_clause_ANNOT);
	Annotations__declare_type(
		impdef_ANNOT, CoreSyntax__write_impdef_ANNOT);
	Annotations__declare_type(
		implicit_in_creation_of_ANNOT, CoreSyntax__write_implicit_in_creation_of_ANNOT);
	Annotations__declare_type(
		implicitness_count_ANNOT, CoreSyntax__write_implicitness_count_ANNOT);
	Annotations__declare_type(
		interpretation_of_subject_ANNOT, CoreSyntax__write_interpretation_of_subject_ANNOT);
	Annotations__declare_type(
		verb_problem_issued_ANNOT, CoreSyntax__write_verb_problem_issued_ANNOT);
	Annotations__declare_type(
		you_can_ignore_ANNOT, CoreSyntax__write_you_can_ignore_ANNOT);
}
void CoreSyntax__write_beat_defined_here_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_beat_defined_here(p))
		WRITE(" {defines beat: %d}", Node__get_beat_defined_here(p)->allocation_id);
}
void CoreSyntax__write_classified_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, classified_ANNOT))
		WRITE(" {classified}");
}
void CoreSyntax__write_clears_pronouns_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, clears_pronouns_ANNOT))
		WRITE(" {clears pronouns}");
}
void CoreSyntax__write_dialogue_beat_clause_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, dialogue_beat_clause_ANNOT) > 0) {
		WRITE(" {beat clause: ");
		DialogueBeats__write_dbc(OUT, Annotations__read_int(p, dialogue_beat_clause_ANNOT));
		WRITE("}");
	}
}
void CoreSyntax__write_dialogue_line_clause_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, dialogue_line_clause_ANNOT) > 0) {
		WRITE(" {line clause: ");
		DialogueLines__write_dlc(OUT, Annotations__read_int(p, dialogue_line_clause_ANNOT));
		WRITE("}");
	}
}
void CoreSyntax__write_dialogue_choice_clause_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, dialogue_choice_clause_ANNOT) > 0) {
		WRITE(" {choice clause: ");
		DialogueChoices__write_dcc(OUT, Annotations__read_int(p, dialogue_choice_clause_ANNOT));
		WRITE("}");
	}
}
void CoreSyntax__write_impdef_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_impdef(p))
		WRITE(" {imperative definition: %d}", Node__get_impdef(p)->allocation_id);
}
void CoreSyntax__write_implicit_in_creation_of_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_implicit_in_creation_of(p))
		WRITE(" {implicit in creation of: $j}", Node__get_implicit_in_creation_of(p));
}
void CoreSyntax__write_implicitness_count_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, implicitness_count_ANNOT) > 0)
		WRITE(" {implicitness: %d}", Annotations__read_int(p, implicitness_count_ANNOT));
}
void CoreSyntax__write_interpretation_of_subject_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_interpretation_of_subject(p))
		WRITE(" {interpretation of subject: $j}", Node__get_interpretation_of_subject(p));
}
void CoreSyntax__write_verb_problem_issued_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, verb_problem_issued_ANNOT))
		WRITE(" {verb problem issued}");
}
void CoreSyntax__write_you_can_ignore_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, you_can_ignore_ANNOT))
		WRITE(" {you can ignore}");
}

#line 399 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__grant_L2_permissions(void) {
	Annotations__allow_for_category(L2_NCAT, clears_pronouns_ANNOT);
	Annotations__allow_for_category(L2_NCAT, interpretation_of_subject_ANNOT);
	Annotations__allow_for_category(L2_NCAT, verb_problem_issued_ANNOT);
	Annotations__allow(DIALOGUE_CUE_NT, beat_defined_here_ANNOT);
	Annotations__allow(IMPERATIVE_NT, impdef_ANNOT);
	Annotations__allow(IMPERATIVE_NT, indentation_level_ANNOT);
	Annotations__allow(SENTENCE_NT, implicit_in_creation_of_ANNOT);
	Annotations__allow(SENTENCE_NT, implicitness_count_ANNOT);
	Annotations__allow(SENTENCE_NT, you_can_ignore_ANNOT);
	Annotations__allow(SENTENCE_NT, classified_ANNOT);
	Annotations__allow(DIALOGUE_CLAUSE_NT, dialogue_beat_clause_ANNOT);
	Annotations__allow(DIALOGUE_CLAUSE_NT, dialogue_line_clause_ANNOT);
	Annotations__allow(DIALOGUE_CLAUSE_NT, dialogue_choice_clause_ANNOT);
}

#line 453 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
MAKE_ANNOTATION_FUNCTIONS(corresponding_kind, kind)
MAKE_ANNOTATION_FUNCTIONS(creation_proposition, pcalc_prop)
MAKE_ANNOTATION_FUNCTIONS(defn_language, inform_language)
MAKE_ANNOTATION_FUNCTIONS(evaluation, parse_node)
MAKE_ANNOTATION_FUNCTIONS(new_relation_here, binary_predicate)
MAKE_ANNOTATION_FUNCTIONS(predicate, unary_predicate)
MAKE_ANNOTATION_FUNCTIONS(quant, quantifier)
MAKE_ANNOTATION_FUNCTIONS(subject, inference_subject)

#line 463 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__declare_L3_annotations(void) {
	Annotations__declare_type(
		category_of_I6_translation_ANNOT, CoreSyntax__write_category_of_I6_translation_ANNOT);
	Annotations__declare_type(
		creation_proposition_ANNOT, CoreSyntax__write_creation_proposition_ANNOT);
	Annotations__declare_type(
		creation_site_ANNOT, CoreSyntax__write_creation_site_ANNOT);
	Annotations__declare_type(
		defn_language_ANNOT, CoreSyntax__write_defn_language_ANNOT);
	Annotations__declare_type(
		evaluation_ANNOT, CoreSyntax__write_evaluation_ANNOT);
	Annotations__declare_type(
		explicit_gender_marker_ANNOT, CoreSyntax__write_explicit_gender_marker_ANNOT);
	Annotations__declare_type(
		lpe_options_ANNOT, CoreSyntax__write_lpe_options_ANNOT);
	Annotations__declare_type(
		lpe_max_ANNOT, CoreSyntax__write_lpe_max_ANNOT);
	Annotations__declare_type(
		lpe_min_ANNOT, CoreSyntax__write_lpe_min_ANNOT);
	Annotations__declare_type(
		lpe_digits_ANNOT, CoreSyntax__write_lpe_digits_ANNOT);
	Annotations__declare_type(
		lpe_values_ANNOT, CoreSyntax__write_lpe_values_ANNOT);
	Annotations__declare_type(
		corresponding_kind_ANNOT, CoreSyntax__write_corresponding_kind_ANNOT);
	Annotations__declare_type(
		multiplicity_ANNOT, CoreSyntax__write_multiplicity_ANNOT);
	Annotations__declare_type(
		new_relation_here_ANNOT, CoreSyntax__write_new_relation_here_ANNOT);
	Annotations__declare_type(
		nowhere_ANNOT, CoreSyntax__write_nowhere_ANNOT);
	Annotations__declare_type(
		predicate_ANNOT, CoreSyntax__write_predicate_ANNOT);
	Annotations__declare_type(
		quant_ANNOT, CoreSyntax__write_quant_ANNOT);
	Annotations__declare_type(
		quantification_parameter_ANNOT, CoreSyntax__write_quantification_parameter_ANNOT);
	Annotations__declare_type(
		refined_ANNOT, CoreSyntax__write_refined_ANNOT);
	Annotations__declare_type(
		row_amendable_ANNOT, CoreSyntax__write_row_amendable_ANNOT);
	Annotations__declare_type(
		rule_placement_sense_ANNOT, CoreSyntax__write_rule_placement_sense_ANNOT);
	Annotations__declare_type(
		subject_ANNOT, CoreSyntax__write_subject_ANNOT);
	Annotations__declare_type(
		table_cell_unspecified_ANNOT, CoreSyntax__write_table_cell_unspecified_ANNOT);
	Annotations__declare_type(
		turned_already_ANNOT, CoreSyntax__write_turned_already_ANNOT);
}
void CoreSyntax__write_category_of_I6_translation_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {category: %d}", Annotations__read_int(p, category_of_I6_translation_ANNOT));
}
void CoreSyntax__write_creation_proposition_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_creation_proposition(p))
		WRITE(" {creation: $D}", Node__get_creation_proposition(p));
}
void CoreSyntax__write_creation_site_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, creation_site_ANNOT))
		WRITE(" {created here}");
}
void CoreSyntax__write_defn_language_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_defn_language(p))
		WRITE(" {language: %J}", Node__get_defn_language(p));
}
void CoreSyntax__write_evaluation_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_evaluation(p))
		WRITE(" {eval: $P}", Node__get_evaluation(p));
}
void CoreSyntax__write_explicit_gender_marker_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {explicit gender marker: ");
	Lcon__write_gender(OUT, Annotations__read_int(p, explicit_gender_marker_ANNOT));
	WRITE("}");
}
void CoreSyntax__write_lpe_options_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {lpe options: %04x}", Annotations__read_int(p, lpe_options_ANNOT));
}
void CoreSyntax__write_lpe_max_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {lpe max: %d}", Annotations__read_int(p, lpe_max_ANNOT));
}
void CoreSyntax__write_lpe_min_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {lpe offset: %d}", Annotations__read_int(p, lpe_min_ANNOT));
}
void CoreSyntax__write_lpe_digits_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {lpe digits: %W}", Wordings__one_word(Annotations__read_int(p, lpe_digits_ANNOT)));
}
void CoreSyntax__write_lpe_values_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {lpe values: %W}", Wordings__one_word(Annotations__read_int(p, lpe_values_ANNOT)));
}
void CoreSyntax__write_corresponding_kind_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_corresponding_kind(p))
		WRITE(" {corresponding to: %u}", Node__get_corresponding_kind(p));
}
void CoreSyntax__write_multiplicity_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, multiplicity_ANNOT))
		WRITE(" {multiplicity %d}", Annotations__read_int(p, multiplicity_ANNOT));
}
void CoreSyntax__write_new_relation_here_ANNOT(text_stream *OUT, parse_node *p) {
	binary_predicate *bp = Node__get_new_relation_here(p);
	if (bp) WRITE(" {new relation: %S}", bp->debugging_log_name);
}
void CoreSyntax__write_nowhere_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, nowhere_ANNOT))
		WRITE(" {nowhere}");
}
void CoreSyntax__write_predicate_ANNOT(text_stream *OUT, parse_node *p) {
	unary_predicate *up = Node__get_predicate(p);
	if (up) {
		WRITE(" {predicate: ");
		UnaryPredicateFamilies__log(OUT, up);
		WRITE("}");
	}
}
void CoreSyntax__write_quant_ANNOT(text_stream *OUT, parse_node *p) {
	quantifier *q = Node__get_quant(p);
	if (q) WRITE(" {quantifier: %s}", q->log_text);
}
void CoreSyntax__write_quantification_parameter_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, quantification_parameter_ANNOT) > 0)
		WRITE(" {quantification parameter: %d}",
			Annotations__read_int(p, quantification_parameter_ANNOT));
}
void CoreSyntax__write_refined_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, refined_ANNOT))
		WRITE(" {refined}");
}
void CoreSyntax__write_row_amendable_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, row_amendable_ANNOT))
		WRITE(" {row amendable}");
}
void CoreSyntax__write_rule_placement_sense_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, rule_placement_sense_ANNOT))
		WRITE(" {rule placement sense: positive}");
	else
		WRITE(" {rule placement sense: negative}");
}
void CoreSyntax__write_subject_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_subject(p))
		WRITE(" {refers: $j}", Node__get_subject(p));
}
void CoreSyntax__write_table_cell_unspecified_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, table_cell_unspecified_ANNOT))
		WRITE(" {table cell unspecified}");
}
void CoreSyntax__write_turned_already_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, turned_already_ANNOT))
		WRITE(" {turned already}");
}

#line 612 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__grant_L3_permissions(void) {
	Annotations__allow_for_category(L3_NCAT, refined_ANNOT);
	Annotations__allow_for_category(L3_NCAT, creation_proposition_ANNOT);
	Annotations__allow_for_category(L3_NCAT, evaluation_ANNOT);
	Annotations__allow_for_category(L3_NCAT, subject_ANNOT);
	Annotations__allow_for_category(L3_NCAT, explicit_gender_marker_ANNOT);
	Annotations__allow(ADJECTIVE_NT, predicate_ANNOT);
	Annotations__allow(ADJECTIVE_NT, multiplicity_ANNOT);
	Annotations__allow(VERB_NT, category_of_I6_translation_ANNOT);
	Annotations__allow(VERB_NT, rule_placement_sense_ANNOT);
	Annotations__allow(COMMON_NOUN_NT, creation_site_ANNOT);
	Annotations__allow(COMMON_NOUN_NT, multiplicity_ANNOT);
	Annotations__allow(COMMON_NOUN_NT, quant_ANNOT);
	Annotations__allow(COMMON_NOUN_NT, quantification_parameter_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, predicate_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, creation_site_ANNOT);
	Annotations__allow(UNPARSED_NOUN_NT, defn_language_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, defn_language_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, lpe_options_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, lpe_max_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, lpe_min_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, lpe_digits_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, lpe_values_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, corresponding_kind_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, multiplicity_ANNOT);
	Annotations__allow(UNPARSED_NOUN_NT, new_relation_here_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, new_relation_here_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, nowhere_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, quant_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, quantification_parameter_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, row_amendable_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, table_cell_unspecified_ANNOT);
	Annotations__allow(PROPER_NOUN_NT, turned_already_ANNOT);
}

#line 691 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
MAKE_ANNOTATION_FUNCTIONS(control_structure_used, control_structure_phrase)
MAKE_ANNOTATION_FUNCTIONS(end_control_structure_used, control_structure_phrase)
MAKE_ANNOTATION_FUNCTIONS(kind_of_new_variable, kind)
MAKE_ANNOTATION_FUNCTIONS(kind_required_by_context, kind)
MAKE_ANNOTATION_FUNCTIONS(kind_resulting, kind)
MAKE_ANNOTATION_FUNCTIONS(kind_variable_declarations, kind_variable_declaration)
MAKE_ANNOTATION_FUNCTIONS(modal_verb, verb_conjugation)
MAKE_ANNOTATION_FUNCTIONS(phrase_invoked, id_body)
MAKE_ANNOTATION_FUNCTIONS(phrase_options_invoked, invocation_options)
MAKE_ANNOTATION_FUNCTIONS(say_adjective, adjective)
MAKE_ANNOTATION_FUNCTIONS(say_verb, verb_conjugation)
MAKE_ANNOTATION_FUNCTIONS(token_as_parsed, parse_node)
MAKE_ANNOTATION_FUNCTIONS(token_check_to_do, parse_node)
MAKE_ANNOTATION_FUNCTIONS(token_to_be_parsed_against, parse_node)

#line 707 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__declare_code_annotations(void) {
	Annotations__declare_type(
		colon_block_command_ANNOT, CoreSyntax__write_colon_block_command_ANNOT);
	Annotations__declare_type(
		control_structure_used_ANNOT, CoreSyntax__write_control_structure_used_ANNOT);
	Annotations__declare_type(
		end_control_structure_used_ANNOT, CoreSyntax__write_end_control_structure_used_ANNOT);
	Annotations__declare_type(
		epistemological_status_ANNOT, CoreSyntax__write_epistemological_status_ANNOT);
	Annotations__declare_type(
		from_text_substitution_ANNOT, CoreSyntax__write_from_text_substitution_ANNOT);
	Annotations__declare_type(
		indentation_level_ANNOT, CoreSyntax__write_indentation_level_ANNOT);
	Annotations__declare_type(
		kind_of_new_variable_ANNOT, CoreSyntax__write_kind_of_new_variable_ANNOT);
	Annotations__declare_type(
		kind_required_by_context_ANNOT, CoreSyntax__write_kind_required_by_context_ANNOT);
	Annotations__declare_type(
		kind_resulting_ANNOT, CoreSyntax__write_kind_resulting_ANNOT);
	Annotations__declare_type(
		kind_variable_declarations_ANNOT, CoreSyntax__write_kind_variable_declarations_ANNOT);
	Annotations__declare_type(
		modal_verb_ANNOT, CoreSyntax__write_modal_verb_ANNOT);
	Annotations__declare_type(
		phrase_invoked_ANNOT, CoreSyntax__write_phrase_invoked_ANNOT);
	Annotations__declare_type(
		phrase_options_invoked_ANNOT, CoreSyntax__write_phrase_options_invoked_ANNOT);
	Annotations__declare_type(
		results_from_splitting_ANNOT, CoreSyntax__write_results_from_splitting_ANNOT);
	Annotations__declare_type(
		say_adjective_ANNOT, CoreSyntax__write_say_adjective_ANNOT);
	Annotations__declare_type(
		say_verb_ANNOT, CoreSyntax__write_say_verb_ANNOT);
	Annotations__declare_type(
		say_verb_negated_ANNOT, CoreSyntax__write_say_verb_ANNOT);
	Annotations__declare_type(
		ssp_closing_segment_wn_ANNOT, CoreSyntax__write_ssp_closing_segment_wn_ANNOT);
	Annotations__declare_type(
		ssp_segment_count_ANNOT, CoreSyntax__write_ssp_segment_count_ANNOT);
	Annotations__declare_type(
		suppress_newlines_ANNOT, CoreSyntax__write_suppress_newlines_ANNOT);
	Annotations__declare_type(
		token_as_parsed_ANNOT, CoreSyntax__write_token_as_parsed_ANNOT);
	Annotations__declare_type(
		token_check_to_do_ANNOT, CoreSyntax__write_token_check_to_do_ANNOT);
	Annotations__declare_type(
		token_to_be_parsed_against_ANNOT, CoreSyntax__write_token_to_be_parsed_against_ANNOT);
	Annotations__declare_type(
		unproven_ANNOT, CoreSyntax__write_unproven_ANNOT);
}
void CoreSyntax__write_colon_block_command_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, colon_block_command_ANNOT) > 0)
		WRITE(" {colon_block_command}");
}
void CoreSyntax__write_control_structure_used_ANNOT(text_stream *OUT, parse_node *p) {
	control_structure_phrase *csp = Node__get_control_structure_used(p);
	if (csp) {
		WRITE(" {control structure: "); ControlStructures__log(OUT, csp); WRITE("}");
	}
}
void CoreSyntax__write_end_control_structure_used_ANNOT(text_stream *OUT, parse_node *p) {
	control_structure_phrase *csp = Node__get_end_control_structure_used(p);
	if (csp) {
		WRITE(" {end control structure: "); ControlStructures__log(OUT, csp); WRITE("}");
	}
}
void CoreSyntax__write_epistemological_status_ANNOT(text_stream *OUT, parse_node *p) {
	int n = Annotations__read_int(p, from_text_substitution_ANNOT);
	if (n != 0) {
		WRITE(" {epistemological_status: ");
		if (n & TESTED_DASHFLAG)         		WRITE("t");
		if (n & INTERESTINGLY_FAILED_DASHFLAG)	WRITE("i");
		if (n & GROSSLY_FAILED_DASHFLAG) 		WRITE("g");
		if (n & PASSED_DASHFLAG)         		WRITE("p");
		if (n & UNPROVEN_DASHFLAG)       		WRITE("u");
		WRITE("}");
	}
}
void CoreSyntax__write_from_text_substitution_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, from_text_substitution_ANNOT) > 0)
		WRITE(" {from text substitution}");
}
void CoreSyntax__write_indentation_level_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, indentation_level_ANNOT) > 0)
		WRITE(" {indent: %d}", Annotations__read_int(p, indentation_level_ANNOT));
}
void CoreSyntax__write_kind_of_new_variable_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_kind_of_new_variable(p))
		WRITE(" {new var: %u}", Node__get_kind_of_new_variable(p));
}
void CoreSyntax__write_kind_required_by_context_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_kind_required_by_context(p))
		WRITE(" {required: %u}", Node__get_kind_required_by_context(p));
}
void CoreSyntax__write_kind_resulting_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_kind_resulting(p))
		WRITE(" {resulting: %u}", Node__get_kind_resulting(p));
}
void CoreSyntax__write_kind_variable_declarations_ANNOT(text_stream *OUT, parse_node *p) {
	kind_variable_declaration *kvd = Node__get_kind_variable_declarations(p);
	if (kvd) {
		WRITE(" {kind variable declarations:");
		while (kvd) {
			WRITE(" %c=%u", 'A'+kvd->kv_number-1, kvd->kv_value);
			kvd = kvd->next;
		}
		WRITE("}");
	}
}
void CoreSyntax__write_modal_verb_ANNOT(text_stream *OUT, parse_node *p) {
	verb_conjugation *vc = Node__get_modal_verb(p);
	if (vc) WRITE(" {modal verb: %A}", vc->infinitive);
}
void CoreSyntax__write_phrase_invoked_ANNOT(text_stream *OUT, parse_node *p) {
	id_body *idb = Node__get_phrase_invoked(p);
	if (idb) WRITE(" {phrase invoked: %n}", CompileImperativeDefn__iname(idb));
}
void CoreSyntax__write_phrase_options_invoked_ANNOT(text_stream *OUT, parse_node *p) {
	invocation_options *io = Node__get_phrase_options_invoked(p);
	if (io) WRITE(" {phrase options invoked: %W}", io->options_invoked_text);
}
void CoreSyntax__write_results_from_splitting_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, results_from_splitting_ANNOT) > 0)
		WRITE(" {results_from_splitting}");
}
void CoreSyntax__write_say_adjective_ANNOT(text_stream *OUT, parse_node *p) {
	adjective *adj = Node__get_say_adjective(p);
	if (adj) {
		WRITE(" {say adjective: ");
		Adjectives__log(adj);
		WRITE("}");
	}
}
void CoreSyntax__write_say_verb_ANNOT(text_stream *OUT, parse_node *p) {
	verb_conjugation *vc = Node__get_say_verb(p);
	if (vc) WRITE(" {say verb: %A}", &(vc->infinitive));
}
void CoreSyntax__write_say_verb_negated_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, say_verb_negated_ANNOT) > 0)
		WRITE(" {say verb negated}");
}
void CoreSyntax__write_ssp_closing_segment_wn_ANNOT(text_stream *OUT, parse_node *p) {
	int wn = Annotations__read_int(p, ssp_closing_segment_wn_ANNOT);
	if (wn > 0) WRITE(" {ssp closing segment: %W}", Wordings__one_word(wn));
}
void CoreSyntax__write_ssp_segment_count_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {ssp_segment_count: %d}", Annotations__read_int(p, ssp_segment_count_ANNOT));
}
void CoreSyntax__write_suppress_newlines_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, suppress_newlines_ANNOT) > 0)
		WRITE(" {suppress_newlines}");
}
void CoreSyntax__write_token_as_parsed_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_token_as_parsed(p))
		WRITE(" {token as parsed: $P}", Node__get_token_as_parsed(p));
}
void CoreSyntax__write_token_check_to_do_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_token_check_to_do(p))
		WRITE(" {token check to do: $P}", Node__get_token_check_to_do(p));
}
void CoreSyntax__write_token_to_be_parsed_against_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_token_to_be_parsed_against(p))
		WRITE(" {token to be parsed against: $P}", Node__get_token_to_be_parsed_against(p));
}
void CoreSyntax__write_unproven_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, unproven_ANNOT) > 0)
		WRITE(" {unproven}");
}

#line 876 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__grant_code_permissions(void) {
	Annotations__allow_for_category(CODE_NCAT, colon_block_command_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, control_structure_used_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, end_control_structure_used_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, evaluation_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, indentation_level_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, kind_of_new_variable_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, kind_required_by_context_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, results_from_splitting_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, token_as_parsed_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, token_check_to_do_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, token_to_be_parsed_against_ANNOT);
	Annotations__allow_for_category(CODE_NCAT, verb_problem_issued_ANNOT);
	Annotations__allow(INVOCATION_LIST_NT, unit_ANNOT);
	Annotations__allow(INVOCATION_LIST_NT, from_text_substitution_ANNOT);
	Annotations__allow(INVOCATION_LIST_SAY_NT, suppress_newlines_ANNOT);
	Annotations__allow(INVOCATION_NT, epistemological_status_ANNOT);
	Annotations__allow(INVOCATION_NT, kind_resulting_ANNOT);
	Annotations__allow(INVOCATION_NT, kind_variable_declarations_ANNOT);
	Annotations__allow(INVOCATION_NT, modal_verb_ANNOT);
	Annotations__allow(INVOCATION_NT, phrase_invoked_ANNOT);
	Annotations__allow(INVOCATION_NT, phrase_options_invoked_ANNOT);
	Annotations__allow(INVOCATION_NT, say_adjective_ANNOT);
	Annotations__allow(INVOCATION_NT, say_verb_ANNOT);
	Annotations__allow(INVOCATION_NT, say_verb_negated_ANNOT);
	Annotations__allow(INVOCATION_NT, ssp_closing_segment_wn_ANNOT);
	Annotations__allow(INVOCATION_NT, ssp_segment_count_ANNOT);
	Annotations__allow(INVOCATION_NT, suppress_newlines_ANNOT);
	Annotations__allow(INVOCATION_NT, save_self_ANNOT);
	Annotations__allow(INVOCATION_NT, unproven_ANNOT);

	
	Annotations__allow_for_category(CODE_NCAT, problem_falls_under_ANNOT);
}

#line 978 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
MAKE_ANNOTATION_FUNCTIONS(constant_activity, activity)
MAKE_ANNOTATION_FUNCTIONS(constant_binary_predicate, binary_predicate)
MAKE_ANNOTATION_FUNCTIONS(constant_constant_phrase, constant_phrase)
MAKE_ANNOTATION_FUNCTIONS(constant_equation, equation)
MAKE_ANNOTATION_FUNCTIONS(constant_instance, instance)
MAKE_ANNOTATION_FUNCTIONS(constant_local_variable, local_variable)
MAKE_ANNOTATION_FUNCTIONS(constant_named_rulebook_outcome, named_rulebook_outcome)
MAKE_ANNOTATION_FUNCTIONS(constant_nonlocal_variable, nonlocal_variable)
MAKE_ANNOTATION_FUNCTIONS(constant_property, property)
MAKE_ANNOTATION_FUNCTIONS(constant_rule, rule)
MAKE_ANNOTATION_FUNCTIONS(constant_rulebook, rulebook)
MAKE_ANNOTATION_FUNCTIONS(constant_table_column, table_column)
MAKE_ANNOTATION_FUNCTIONS(constant_table, table)
MAKE_ANNOTATION_FUNCTIONS(constant_text, text_stream)
MAKE_ANNOTATION_FUNCTIONS(constant_use_option, use_option)
MAKE_ANNOTATION_FUNCTIONS(constant_verb_form, verb_form)
MAKE_ANNOTATION_FUNCTIONS(constant_version_number, semantic_version_number_holder)

#line 996 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
MAKE_ANNOTATION_FUNCTIONS(condition_tense, time_period)
MAKE_ANNOTATION_FUNCTIONS(kind_of_value, kind)
MAKE_ANNOTATION_FUNCTIONS(proposition, pcalc_prop)
MAKE_ANNOTATION_FUNCTIONS(tense_marker, grammatical_usage)

#line 1004 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__declare_spec_annotations(void) {
	Annotations__declare_type(
		constant_activity_ANNOT, CoreSyntax__write_constant_activity_ANNOT);
	Annotations__declare_type(
		constant_binary_predicate_ANNOT, CoreSyntax__write_constant_binary_predicate_ANNOT);
	Annotations__declare_type(
		constant_constant_phrase_ANNOT, CoreSyntax__write_constant_constant_phrase_ANNOT);
	Annotations__declare_type(
		constant_equation_ANNOT, CoreSyntax__write_constant_equation_ANNOT);
	Annotations__declare_type(
		constant_instance_ANNOT, CoreSyntax__write_constant_instance_ANNOT);
	Annotations__declare_type(
		constant_local_variable_ANNOT, CoreSyntax__write_constant_local_variable_ANNOT);
	Annotations__declare_type(
		constant_named_rulebook_outcome_ANNOT, CoreSyntax__write_constant_named_rulebook_outcome_ANNOT);
	Annotations__declare_type(
		constant_nonlocal_variable_ANNOT, CoreSyntax__write_constant_nonlocal_variable_ANNOT);
	Annotations__declare_type(
		constant_property_ANNOT, CoreSyntax__write_constant_property_ANNOT);
	Annotations__declare_type(
		constant_rule_ANNOT, CoreSyntax__write_constant_rule_ANNOT);
	Annotations__declare_type(
		constant_rulebook_ANNOT, CoreSyntax__write_constant_rulebook_ANNOT);
	Annotations__declare_type(
		constant_table_ANNOT, CoreSyntax__write_constant_table_ANNOT);
	Annotations__declare_type(
		constant_table_column_ANNOT, CoreSyntax__write_constant_table_column_ANNOT);
	Annotations__declare_type(
		constant_text_ANNOT, CoreSyntax__write_constant_text_ANNOT);
	Annotations__declare_type(
		constant_use_option_ANNOT, CoreSyntax__write_constant_use_option_ANNOT);
	Annotations__declare_type(
		constant_verb_form_ANNOT, CoreSyntax__write_constant_verb_form_ANNOT);
	Annotations__declare_type(
		constant_version_number_ANNOT, CoreSyntax__write_constant_version_number_ANNOT);
	Annotations__declare_type(
		condition_tense_ANNOT, CoreSyntax__write_condition_tense_ANNOT);
	Annotations__declare_type(
		constant_enumeration_ANNOT, CoreSyntax__write_constant_enumeration_ANNOT);
	Annotations__declare_type(
		constant_number_ANNOT, CoreSyntax__write_constant_number_ANNOT);
	Annotations__declare_type(
		converted_SN_ANNOT, CoreSyntax__write_converted_SN_ANNOT);
	Annotations__declare_type(
		explicit_iname_ANNOT, CoreSyntax__write_explicit_iname_ANNOT);
	Annotations__declare_type(
		explicit_literal_ANNOT, CoreSyntax__write_explicit_literal_ANNOT);
	Annotations__declare_type(
		is_phrase_option_ANNOT, CoreSyntax__write_is_phrase_option_ANNOT);
	Annotations__declare_type(
		kind_of_value_ANNOT, CoreSyntax__write_kind_of_value_ANNOT);
	Annotations__declare_type(
		nothing_object_ANNOT, CoreSyntax__write_nothing_object_ANNOT);
	Annotations__declare_type(
		phrase_option_ANNOT, CoreSyntax__write_phrase_option_ANNOT);
	Annotations__declare_type(
		property_name_used_as_noun_ANNOT, CoreSyntax__write_property_name_used_as_noun_ANNOT);
	Annotations__declare_type(
		proposition_ANNOT, CoreSyntax__write_proposition_ANNOT);
	Annotations__declare_type(
		record_as_self_ANNOT, CoreSyntax__write_record_as_self_ANNOT);
	Annotations__declare_type(
		response_code_ANNOT, CoreSyntax__write_response_code_ANNOT);
	Annotations__declare_type(
		save_self_ANNOT, CoreSyntax__write_save_self_ANNOT);
	Annotations__declare_type(
		self_object_ANNOT, CoreSyntax__write_self_object_ANNOT);
	Annotations__declare_type(
		tense_marker_ANNOT, CoreSyntax__write_tense_marker_ANNOT);
	Annotations__declare_type(
		text_unescaped_ANNOT, CoreSyntax__write_text_unescaped_ANNOT);
}
void CoreSyntax__write_constant_activity_ANNOT(text_stream *OUT, parse_node *p) {
	activity *act = Node__get_constant_activity(p);
	if (act) WRITE(" {activity: %W}", act->name);
}
void CoreSyntax__write_constant_binary_predicate_ANNOT(text_stream *OUT, parse_node *p) {
	binary_predicate *bp = Node__get_constant_binary_predicate(p);
	if (bp) WRITE(" {binary_predicate: %S}", bp->debugging_log_name);
}
void CoreSyntax__write_constant_constant_phrase_ANNOT(text_stream *OUT, parse_node *p) {
	constant_phrase *cphr = Node__get_constant_constant_phrase(p);
	if (cphr) {
		WRITE(" {constant phrase:");
		Nouns__write(OUT, cphr->name);
		WRITE("}");
	}
}
void CoreSyntax__write_constant_equation_ANNOT(text_stream *OUT, parse_node *p) {
	equation *eqn = Node__get_constant_equation(p);
	if (eqn) WRITE(" {equation: %W}", eqn->equation_text);
}
void CoreSyntax__write_constant_instance_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_instance(p)) {
		WRITE(" {instance: ");
		Instances__write(OUT, Node__get_constant_instance(p));
		WRITE("}");
	}
}
void CoreSyntax__write_constant_local_variable_ANNOT(text_stream *OUT, parse_node *p) {
	local_variable *lvar = Node__get_constant_local_variable(p);
	if (lvar) {
		WRITE(" {local: ");
		LocalVariables__write(OUT, lvar);
		WRITE(" ");
		Kinds__Textual__write(OUT, LocalVariables__kind(lvar));
		WRITE("}");
	}
}
void CoreSyntax__write_constant_named_rulebook_outcome_ANNOT(text_stream *OUT, parse_node *p) {
	named_rulebook_outcome *nro = Node__get_constant_named_rulebook_outcome(p);
	if (nro) {
		WRITE(" {named rulebook outcome: ");
		Nouns__write(OUT, nro->name);
		WRITE("}");
	}
}
void CoreSyntax__write_constant_nonlocal_variable_ANNOT(text_stream *OUT, parse_node *p) {
	nonlocal_variable *q = Node__get_constant_nonlocal_variable(p);
	if (q) {
		WRITE(" {nonlocal: ");
		NonlocalVariables__write(OUT, q);
		WRITE("}");
	}
}
void CoreSyntax__write_constant_property_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_property(p))
		WRITE(" {property: $Y}", Node__get_constant_property(p));
}
void CoreSyntax__write_constant_rule_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_rule(p))
		WRITE(" {rule: %W}", Node__get_constant_rule(p)->name);
}
void CoreSyntax__write_constant_rulebook_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_rulebook(p))
		WRITE(" {rulebook: %W}", Node__get_constant_rulebook(p)->primary_name);
}
void CoreSyntax__write_constant_table_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_table(p))
		WRITE(" {table: %n}", RTTables__identifier(Node__get_constant_table(p)));
}
void CoreSyntax__write_constant_table_column_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_table_column(p)) {
		WRITE(" {table column: ");
		Nouns__write(OUT, Node__get_constant_table_column(p)->name);
		WRITE("}");
	}
}
void CoreSyntax__write_constant_text_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_text(p))
		WRITE(" {text: '%S'}", Node__get_constant_text(p));
}
void CoreSyntax__write_constant_use_option_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_use_option(p))
		WRITE(" {use option: %W}", Node__get_constant_use_option(p)->name);
}
void CoreSyntax__write_constant_verb_form_ANNOT(text_stream *OUT, parse_node *p) {
	verb_form *vf = Node__get_constant_verb_form(p);
	if (vf) {
		WRITE(" {verb form: ");
		Verbs__log_form(vf);
		WRITE("}");
	}
}
void CoreSyntax__write_constant_version_number_ANNOT(text_stream *OUT, parse_node *p) {
	semantic_version_number_holder *H = Node__get_constant_version_number(p);
	if (H) {
		WRITE(" {version: %v}", &(H->version));
	}
}
void CoreSyntax__write_condition_tense_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_condition_tense(p)) {
		WRITE(" {condition tense: ");
		Occurrence__log(OUT, Node__get_condition_tense(p));
		WRITE("}");
	}
}
void CoreSyntax__write_constant_enumeration_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {enumeration: %d}", Annotations__read_int(p, constant_enumeration_ANNOT));
}
void CoreSyntax__write_constant_number_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {number: %d}", Annotations__read_int(p, constant_number_ANNOT));
}
void CoreSyntax__write_converted_SN_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, converted_SN_ANNOT))
		WRITE(" {converted SN}");
}
void CoreSyntax__write_explicit_iname_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {explicit iname: %n}", Node__get_explicit_iname(p));
}
void CoreSyntax__write_explicit_literal_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, explicit_literal_ANNOT))
		WRITE(" {explicit literal}");
}
void CoreSyntax__write_is_phrase_option_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, is_phrase_option_ANNOT))
		WRITE(" {is phrase option}");
}
void CoreSyntax__write_kind_of_value_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_kind_of_value(p))
		WRITE(" {kind: %u}", Node__get_kind_of_value(p));
}
void CoreSyntax__write_nothing_object_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, nothing_object_ANNOT))
		WRITE(" {nothing}");
}
void CoreSyntax__write_phrase_option_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, phrase_option_ANNOT))
		WRITE(" {phrase option: %08x}", Annotations__read_int(p, phrase_option_ANNOT));
}
void CoreSyntax__write_property_name_used_as_noun_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, property_name_used_as_noun_ANNOT))
		WRITE(" {property name used as noun}");
}
void CoreSyntax__write_proposition_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_proposition(p)) {
		WRITE(" {proposition: ");
		Propositions__write(OUT, Node__get_proposition(p));
		WRITE("}");
	}
}
void CoreSyntax__write_record_as_self_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, record_as_self_ANNOT))
		WRITE(" {record as self}");
}
void CoreSyntax__write_response_code_ANNOT(text_stream *OUT, parse_node *p) {
	WRITE(" {response code: %c}", 'A' + Annotations__read_int(p, response_code_ANNOT));
}
void CoreSyntax__write_save_self_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, save_self_ANNOT))
		WRITE(" {save self}");
}
void CoreSyntax__write_self_object_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, self_object_ANNOT))
		WRITE(" {self}");
}
void CoreSyntax__write_tense_marker_ANNOT(text_stream *OUT, parse_node *p) {
	grammatical_usage *gu = Node__get_tense_marker(p);
	if (gu) {
		WRITE(" {tense marker: ");
		Stock__write_usage(OUT, gu,
			SENSE_LCW+VOICE_LCW+TENSE_LCW+PERSON_LCW+NUMBER_LCW);
		WRITE("}");
	}
}
void CoreSyntax__write_text_unescaped_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, text_unescaped_ANNOT))
		WRITE(" {text unescaped}");
}

#line 1254 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__grant_spec_permissions(void) {
	CoreSyntax__allow_annotation_to_specification(meaning_ANNOT);
	CoreSyntax__allow_annotation_to_specification(converted_SN_ANNOT);
	CoreSyntax__allow_annotation_to_specification(subject_term_ANNOT);
	CoreSyntax__allow_annotation_to_specification(epistemological_status_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_activity_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_binary_predicate_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_constant_phrase_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_enumeration_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_equation_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_instance_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_named_rulebook_outcome_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_number_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_property_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_rule_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_rulebook_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_table_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_table_column_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_text_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_use_option_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_verb_form_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_version_number_ANNOT);
	Annotations__allow(CONSTANT_NT, explicit_literal_ANNOT);
	Annotations__allow(CONSTANT_NT, kind_of_value_ANNOT);
	Annotations__allow(CONSTANT_NT, nothing_object_ANNOT);
	Annotations__allow(CONSTANT_NT, property_name_used_as_noun_ANNOT);
	Annotations__allow(CONSTANT_NT, proposition_ANNOT);
	Annotations__allow(CONSTANT_NT, response_code_ANNOT);
	Annotations__allow(CONSTANT_NT, self_object_ANNOT);
	Annotations__allow(CONSTANT_NT, text_unescaped_ANNOT);
	Annotations__allow(LOCAL_VARIABLE_NT, constant_local_variable_ANNOT);
	Annotations__allow(LOCAL_VARIABLE_NT, kind_of_value_ANNOT);
	Annotations__allow(LOGICAL_TENSE_NT, condition_tense_ANNOT);
	Annotations__allow(LOGICAL_TENSE_NT, tense_marker_ANNOT);
	Annotations__allow(NONLOCAL_VARIABLE_NT, constant_nonlocal_variable_ANNOT);
	Annotations__allow(NONLOCAL_VARIABLE_NT, kind_of_value_ANNOT);
	Annotations__allow(PROPERTY_VALUE_NT, record_as_self_ANNOT);
	Annotations__allow(TEST_PHRASE_OPTION_NT, phrase_option_ANNOT);
	Annotations__allow(TEST_PROPOSITION_NT, proposition_ANNOT);
	Annotations__allow(UNKNOWN_NT, preposition_ANNOT);
	Annotations__allow(UNKNOWN_NT, verb_ANNOT);
}

#line 1297 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__allow_annotation_to_specification(int annot) {
	Annotations__allow(UNKNOWN_NT, annot);
	Annotations__allow_for_category(LVALUE_NCAT, annot);
	Annotations__allow_for_category(RVALUE_NCAT, annot);
	Annotations__allow_for_category(COND_NCAT, annot);
}

#line 1310 "inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w"
void CoreSyntax__copy_annotations(parse_node_annotation *to, parse_node_annotation *from) {
	if (from->annotation_id == proposition_ANNOT)
		to->annotation_pointer =
			STORE_POINTER_pcalc_prop(
				Propositions__copy(
					RETRIEVE_POINTER_pcalc_prop(
						from->annotation_pointer)));
}

#line 42 "inform7/core-module/Chapter 1/Internal Test Cases.w"
internal_test_case *InternalTests__new(internal_test *it, wording W) {
	internal_test_case *itc = CREATE(internal_test_case);
	itc->which_method = it;
	itc->text_supplying_the_case = W;
	itc->itc_defined_at = current_sentence;
	return itc;
}

#line 64 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__make_test_available(text_stream *name,
	void (*perform)(struct text_stream *, struct internal_test_case *), int log) {
	internal_test *it = CREATE(internal_test);
	it->test_name = Feeds__feed_text(name);
	it->perform = perform;
	it->via_log = log;
	it->at_stage = 1;
}

#line 73 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__make_late_test_available(text_stream *name,
	void (*perform)(struct text_stream *, struct internal_test_case *), int log) {
	internal_test *it = CREATE(internal_test);
	it->test_name = Feeds__feed_text(name);
	it->perform = perform;
	it->via_log = log;
	it->at_stage = 2;
}

#line 85 "inform7/core-module/Chapter 1/Internal Test Cases.w"
internal_test *InternalTests__by_name(wording W) {
	internal_test *it;
	LOOP_OVER(it, internal_test)
		if (Wordings__match(W, it->test_name))
			return it;
	return NULL;
}

#line 104 "inform7/core-module/Chapter 1/Internal Test Cases.w"
filename *internal_test_output_file = NULL;
void InternalTests__set_file(filename *F) {
	 internal_test_output_file = F;
}

#line 115 "inform7/core-module/Chapter 1/Internal Test Cases.w"
int InternalTests__run(int stage) {
	linked_list *L = NEW_LINKED_LIST(internal_test_case);
	internal_test_case *itc;
	LOOP_OVER(itc, internal_test_case)
		if (((itc->which_method == NULL) && (stage == 1)) ||
			((itc->which_method != NULL) && ((itc->which_method->at_stage == stage))))
			ADD_TO_LINKED_LIST(itc, internal_test_case, L);

	if (LinkedLists__len(L) == 0) return 0;
	text_stream OUTFILE_struct;
	text_stream *OUT = &OUTFILE_struct;
	if (internal_test_output_file) {
		if (STREAM_OPEN_TO_FILE(OUT, internal_test_output_file, UTF8_ENC) == FALSE)
			Problems__fatal_on_file("Can't open file to write internal test results to",
				internal_test_output_file);
	} else {
		internal_error("internal test cases can only be used with -test-output set");
	}

	int no_in_group = 0, no_run = 0;
	LOOP_OVER_LINKED_LIST(itc, internal_test_case, L) {
		no_in_group++;
		if (itc->which_method == NULL) {
			no_in_group = 0;
			WRITE("\n%+W\n", itc->text_supplying_the_case);
		} else {
			WRITE("%d. %+W\n", no_in_group, itc->text_supplying_the_case);
			
{
#line 158 "inform7/core-module/Chapter 1/Internal Test Cases.w"
	text_stream *itc_save_DL = DL;
	current_sentence = itc->itc_defined_at;
	if (itc->which_method->via_log) {
		DL = OUT;
		Streams__enable_debugging(DL);
		Streams__enable_I6_escapes(DL);
	}
	if (itc->which_method->perform)
		(*(itc->which_method->perform))(OUT, itc);
	else
		internal_error("no test performance function");
	if (itc->which_method->via_log) {
		Streams__disable_I6_escapes(DL);
		Streams__disable_debugging(DL);
		DL = itc_save_DL;
	}

}
#line 142 "inform7/core-module/Chapter 1/Internal Test Cases.w"
;
			WRITE("\n");
		}
		no_run++;
	}
	STREAM_CLOSE(OUT);
	return no_run;
}

#line 182 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__begin(void) {
	InternalTests__make_test_available(TL_IS_6281,
		&InternalTests__perform_adjective_internal_test, FALSE);
	InternalTests__make_test_available(TL_IS_6282,
		&InternalTests__perform_dimensions_internal_test, TRUE);
	InternalTests__make_test_available(TL_IS_6283,
		&InternalTests__perform_kind_internal_test, TRUE);
	InternalTests__make_test_available(TL_IS_6284,
		&InternalTests__perform_ing_internal_test, FALSE);
	InternalTests__make_test_available(TL_IS_6285,
		&InternalTests__perform_verb_internal_test, FALSE);
	InternalTests__make_late_test_available(TL_IS_6286,
		&InternalTests__perform_index_internal_test, FALSE);
	InternalTests__make_late_test_available(TL_IS_6287,
		&InternalTests__perform_EPS_map_internal_test, FALSE);
}

#line 199 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__perform_dimensions_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	Kinds__Dimensions__log_unit_analysis();
}

#line 204 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__perform_verb_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	Conjugation__test(OUT, itc->text_supplying_the_case,
		Projects__get_language_of_play(Task__project()));
}

#line 210 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__perform_adjective_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	Adjectives__test_adjective(OUT, itc->text_supplying_the_case);
}

#line 215 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__perform_ing_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	Conjugation__test_participle(OUT, itc->text_supplying_the_case);
}

#line 220 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__perform_index_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	index_session *session = IndexStage__index_session_for(Emit__tree(), Task__project());
	Indexing__generate_one_element(session, OUT, itc->text_supplying_the_case);
	Indexing__close_session(session);
}

#line 227 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__perform_EPS_map_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	index_session *session = IndexStage__index_session_for(Emit__tree(), Task__project());
	Indexing__generate_EPS_map(session, NULL, OUT);
	Indexing__close_session(session);
}

#line 243 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__perform_kind_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	InternalTests__log_poset(
		Vocabulary__get_literal_number_value(
			Lexer__word(
				Wordings__first_wn(
					itc->text_supplying_the_case))));
}

#line 252 "inform7/core-module/Chapter 1/Internal Test Cases.w"
void InternalTests__log_poset(int n) {
	switch (n) {
		case 1: 
{
#line 264 "inform7/core-module/Chapter 1/Internal Test Cases.w"
	LOG("The subkind relation on (base) kinds:\n");
	kind *A, *B;
	LOOP_OVER_BASE_KINDS(A) {
		int c = 0;
		LOOP_OVER_BASE_KINDS(B) {
			if ((Kinds__conforms_to(A, B)) && (Kinds__eq(A, B) == FALSE)) {
				if (c++ == 0) LOG("%u <= ", A); else LOG(", ");
				LOG("%u", B);
			}
		}
		if (c > 0) LOG("\n");
	}

}
#line 254 "inform7/core-module/Chapter 1/Internal Test Cases.w"
; break;
		case 2: 
{
#line 278 "inform7/core-module/Chapter 1/Internal Test Cases.w"
	LOG("The (always) compatibility relation on (base) kinds, where it differs from <=:\n");
	kind *A, *B;
	LOOP_OVER_BASE_KINDS(A) {
		int c = 0;
		LOOP_OVER_BASE_KINDS(B) {
			if ((Kinds__compatible(A, B) == ALWAYS_MATCH) &&
				(Kinds__conforms_to(A, B) == FALSE) &&
				(Kinds__eq(A, K_value) == FALSE)) {
				if (c++ == 0) LOG("%u --> ", A); else LOG(", ");
				LOG("%u", B);
			}
		}
		if (c > 0) LOG("\n");
	}

}
#line 255 "inform7/core-module/Chapter 1/Internal Test Cases.w"
; break;
		case 3: 
{
#line 294 "inform7/core-module/Chapter 1/Internal Test Cases.w"
	LOG("The superkind function applied to base kinds:\n");
	kind *A, *B;
	LOOP_OVER_BASE_KINDS(A) {
		for (B = A; B; B = Latticework__super(B))
			LOG("%u -> ", B);
		LOG("\n");
	}

}
#line 256 "inform7/core-module/Chapter 1/Internal Test Cases.w"
; break;
		case 4: 
{
#line 303 "inform7/core-module/Chapter 1/Internal Test Cases.w"
	LOG("Looking for partially ordered set violations.\n");
	kind *A, *B, *C;
	LOOP_OVER_BASE_KINDS(A)
		if (Kinds__conforms_to(A, A) == FALSE)
			LOG("Reflexivity violated: %u\n", A);
	LOOP_OVER_BASE_KINDS(A)
		LOOP_OVER_BASE_KINDS(B)
			if ((Kinds__conforms_to(A, B)) && (Kinds__conforms_to(B, A)) &&
				(Kinds__eq(A, B) == FALSE))
				LOG("Antisymmetry violated: %u, %u\n", A, B);
	LOOP_OVER_BASE_KINDS(A)
		LOOP_OVER_BASE_KINDS(B)
			LOOP_OVER_BASE_KINDS(C)
				if ((Kinds__conforms_to(A, B)) && (Kinds__conforms_to(B, C)) &&
					(Kinds__conforms_to(A, C) == FALSE))
					LOG("Transitivity violated: %u, %u, %u\n", A, B, C);

}
#line 257 "inform7/core-module/Chapter 1/Internal Test Cases.w"
; break;
		case 5: 
{
#line 321 "inform7/core-module/Chapter 1/Internal Test Cases.w"
	LOG("Looking for maximum violations.\n");
	kind *A, *B;
	LOOP_OVER_BASE_KINDS(A)
		LOOP_OVER_BASE_KINDS(B)
			if (Kinds__eq(Latticework__join(A, B), Latticework__join(B, A)) == FALSE)
				LOG("Fail symmetry: max(%u, %u) = %u, but max(%u, %u) = %u\n",
					A, B, Latticework__join(A, B), B, A, Latticework__join(B, A));
	LOOP_OVER_BASE_KINDS(A)
		LOOP_OVER_BASE_KINDS(B)
			if (Kinds__conforms_to(A, Latticework__join(A, B)) == FALSE)
				LOG("Fail maximality(A): max(%u, %u) = %u\n", A, B, Latticework__join(A, B));
	LOOP_OVER_BASE_KINDS(A)
		LOOP_OVER_BASE_KINDS(B)
			if (Kinds__conforms_to(B, Latticework__join(A, B)) == FALSE)
				LOG("Fail maximality(B): max(%u, %u) = %u\n", A, B, Latticework__join(A, B));
	LOOP_OVER_BASE_KINDS(A)
		if (Kinds__eq(Latticework__join(A, A), A) == FALSE)
				LOG("Fail: max(%u, %u) = %u\n",
					A, A, Latticework__join(A, A));

}
#line 258 "inform7/core-module/Chapter 1/Internal Test Cases.w"
; break;
		case 6: 
{
#line 346 "inform7/core-module/Chapter 1/Internal Test Cases.w"
	kind *tests[SIZE_OF_GRAB_BAG];
	tests[0] = K_number;
	tests[1] = K_container;
	tests[2] = K_door;
	tests[3] = K_thing;
	tests[4] = Kinds__unary_con(CON_list_of, K_container);
	tests[5] = Kinds__unary_con(CON_list_of, K_door);
	tests[6] = Kinds__unary_con(CON_list_of, K_person);
	tests[7] = Kinds__unary_con(CON_list_of, K_thing);
	tests[8] = Kinds__binary_con(CON_phrase,
		Kinds__binary_con(CON_TUPLE_ENTRY, K_door, K_void), K_object);
	tests[9] = Kinds__binary_con(CON_phrase,
		Kinds__binary_con(CON_TUPLE_ENTRY, K_object, K_void), K_door);
	tests[10] = Kinds__binary_con(CON_phrase,
		Kinds__binary_con(CON_TUPLE_ENTRY, K_object, K_void), K_object);
	for (int i=0; i<SIZE_OF_GRAB_BAG; i++) for (int j=i+1; j<SIZE_OF_GRAB_BAG; j++) {
		if (Kinds__conforms_to(tests[i], tests[j])) LOG("%u <= %u\n", tests[i], tests[j]);
		if (Kinds__conforms_to(tests[j], tests[i])) LOG("%u <= %u\n", tests[j], tests[i]);
		kind *M = Latticework__join(tests[i], tests[j]);
		if (Kinds__eq(M, K_value) == FALSE) LOG("max(%u, %u) = %u\n", tests[i], tests[j], M);
	}

}
#line 259 "inform7/core-module/Chapter 1/Internal Test Cases.w"
; break;
	}
}

#line 14 "inform7/core-module/Chapter 1/Gitignoring.w"
void Gitignoring__automatic(inform_project *proj) {
	Gitignoring__for_project(Projects__path(proj));
	Gitignoring__for_materials(Projects__materials_path(proj));
}

#line 24 "inform7/core-module/Chapter 1/Gitignoring.w"
void Gitignoring__for_project(pathname *P) {
	filename *F = Filenames__in(P, TL_IS_6288);
	text_stream *stanza_wanted =
		TL_IS_6289;
	Gitignoring__fix(F, stanza_wanted);
}

#line 31 "inform7/core-module/Chapter 1/Gitignoring.w"
void Gitignoring__for_materials(pathname *P) {
	filename *F = Filenames__in(P, TL_IS_6290);
	text_stream *stanza_wanted = TL_IS_6291;
	Gitignoring__fix(F, stanza_wanted);
}

#line 49 "inform7/core-module/Chapter 1/Gitignoring.w"
void Gitignoring__fix(filename *F, text_stream *stanza_wanted) {
	gitignore_harvest H;
	
{
#line 80 "inform7/core-module/Chapter 1/Gitignoring.w"
	H.position = 1;
	H.ignore = FALSE;
	H.B = Str__new();
	H.G = Str__new();
	H.A = Str__new();
	if (TextFiles__exists(F))
		TextFiles__read(F, TRUE,
			NULL, FALSE, Gitignoring__read_helper, NULL, &H);

}
#line 51 "inform7/core-module/Chapter 1/Gitignoring.w"
;

	if (H.ignore) return;
	if (Str__eq(stanza_wanted, H.G)) return;

	text_stream F_struct; text_stream *OUT = &F_struct;
	if (STREAM_OPEN_TO_FILE(OUT, F, ISO_ENC) == FALSE)
		Errors__fatal_with_file("unable to open .gitignore file for output: %f", F);
	WRITE("%S", H.B);
	WRITE("# This stanza written automatically by inform7\n");
	WRITE("%S", stanza_wanted);
	WRITE("# End of stanza written automatically by inform7\n");
	WRITE("%S", H.A);
	STREAM_CLOSE(OUT);
}

#line 90 "inform7/core-module/Chapter 1/Gitignoring.w"
void Gitignoring__read_helper(text_stream *line,
	text_file_position *tfp, void *state) {
	gitignore_harvest *H = (gitignore_harvest *) state;
	Str__trim_white_space(line);
	if (Str__eq(line, TL_IS_6292)) {
		if (H->position == 1) H->position = 2;
	} else if (Str__eq(line, TL_IS_6293)) {
		if (H->position == 2) H->position = 3;
	} else if (Str__eq(line, TL_IS_6294)) {
		H->ignore = TRUE;
	} else {
		switch (H->position) {
			case 1: WRITE_TO(H->B, "%S\n", line); break;
			case 2: WRITE_TO(H->G, "%S\n", line); break;
			case 3: WRITE_TO(H->A, "%S\n", line); break;
		}
	}
}

#line 15 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__console_format(int *sig_mode, int *break_width, filename **fallback) {
	if (Main__silence_is_golden()) {
		*sig_mode = TRUE;
		*break_width = 10000000; 
		if ((inform7_task) && (inform7_task->project))
			*fallback = Projects__get_primary_source(inform7_task->project);
	}
}

#line 32 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__start_problems_report(filename *F, text_stream *P) {
	if (STREAM_OPEN_TO_FILE(P, F, UTF8_ENC) == FALSE)
		Problems__fatal_on_file("Can't open problem log", F);
	InformPages__header(P, TL_IS_6295, JAVASCRIPT_FOR_STANDARD_PAGES_IRES, NULL);
}

#line 38 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__end_problems_report(OUTPUT_STREAM) {
	InformPages__footer(OUT);
}

#line 42 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__final_report(int disaster_struck, int problems_count) {
	int total_words = 0;

	if (problems_count > 0) {
		if (problems_file_active) ProblemBuffer__redirect_problem_stream(problems_file);
		Problems__issue_problem_begin(Task__syntax_tree(), "*");
		if (disaster_struck) 
{
#line 75 "inform7/core-module/Chapter 2/Using Problems.w"
	Sequence__backtrace(); 
	Problems__issue_problem_segment(
		"What has happened here is that one of the checks Inform carries "
		"out internally, to see if it is working properly, has failed. "
		"There must be a bug in this copy of Inform. It may be worth "
		"checking whether you have the current, up-to-date version. "
		"If so, please report this problem via www.inform7.com/bugs. %P"
		"As for fixing your source text to avoid this bug, the last thing "
		"you changed is probably the cause, if there is a simple cause. "
		"Your source text might in fact be wrong, and the problem might be "
		"occurring because Inform has failed to find a good way to say so. "
		"But even if your source text looks correct, there are "
		"probably rephrasings which would achieve the same effect.");

}
#line 48 "inform7/core-module/Chapter 2/Using Problems.w"

		else 
{
#line 92 "inform7/core-module/Chapter 2/Using Problems.w"
	if (problem_count == 1)
		Problems__issue_problem_segment(
			"Because of this problem, the source could not be translated "
			"into a working game. (Correct the source text to "
			"remove the difficulty and click on Go once again.)");
	else
		Problems__issue_problem_segment(
			"Problems occurring in translation prevented the game "
			"from being properly created. (Correct the source text to "
			"remove these problems and click on Go once again.)");
	UsingProblems__outcome_image_tail(problems_file);

	text_stream *STATUS = ProgressBar__begin_outcome();
	if (STATUS) {
		WRITE_TO(STATUS, "Translation failed: %d problem%s found",
			problem_count, (problem_count==1)?"":"s");
		ProgressBar__end_outcome();
	}

}
#line 49 "inform7/core-module/Chapter 2/Using Problems.w"
;
		Problems__issue_problem_end();
		if (problems_file_active) ProblemBuffer__redirect_problem_stream(NULL);
	} else {
		int rooms = 0, things = 0;
		if ((problems_file_active) && (Problems__warnings_occurred() == FALSE))
			UsingProblems__html_outcome_image(problems_file, "ni_succeeded", "Succeeded");
		#ifdef IF_MODULE
		Spatial__get_world_size(&rooms, &things);
		#endif
		Problems__quote_number(1, &rooms);
		if (rooms == 1) Problems__quote_text(2, "room"); else Problems__quote_text(2, "rooms");
		Problems__quote_number(3, &things);
		if (things == 1) Problems__quote_text(4, "thing"); else Problems__quote_text(4, "things");
		total_words = TextFromFiles__total_word_count(FIRST_OBJECT(source_file));
		Problems__quote_number(5, &total_words);
		
{
#line 125 "inform7/core-module/Chapter 2/Using Problems.w"
	text_stream *OUT = ProblemBuffer__redirect_problem_stream(problems_file);
	if (Problems__warnings_occurred()) {
		Problems__issue_problem_begin(Task__syntax_tree(), "**");
		Problems__issue_problem_segment(
			"Although one or more warnings were issued, there were no problems "
			"serious enough to stop translation from going ahead.");
		Problems__issue_problem_end();
	}

	Problems__issue_problem_begin(Task__syntax_tree(), "**");
	Problems__issue_problem_segment(
		"The %5-word source text has successfully been translated "
		"into a world with %1 %2 and %3 %4, and the index has been "
		"brought up to date.");
	Problems__issue_problem_end();
	UsingProblems__outcome_image_tail(problems_file);

	OUT = ProblemBuffer__redirect_problem_stream(STDOUT);
	WRITE("\n");
	Problems__issue_problem_begin(Task__syntax_tree(), "**");
	Problems__issue_problem_segment(
		"The %5-word source text has successfully been translated. "
		"There were %1 %2 and %3 %4.");
	Problems__issue_problem_end();
	STREAM_FLUSH(STDOUT);
	ProblemBuffer__redirect_problem_stream(NULL);

	ProgressBar__final_state_of_progress_bar();
	OUT = ProgressBar__begin_outcome();
	if (OUT) {
		WRITE("Translation succeeded: %d room%s, %d thing%s",
			rooms, (rooms==1)?"":"s",
			things, (things==1)?"":"s");
		ProgressBar__end_outcome();
	}

}
#line 65 "inform7/core-module/Chapter 2/Using Problems.w"
;
	}
}

#line 169 "inform7/core-module/Chapter 2/Using Problems.w"
int outcome_image_style = SIDE_OUTCOME_IMAGE_STYLE;

#line 177 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__html_outcome_failed(OUTPUT_STREAM) {
	if (StandardProblems__internal_errors_have_occurred())
		UsingProblems__html_outcome_image(problems_file, "ni_failed_badly", "Failed");
	else
		UsingProblems__html_outcome_image(problems_file, "ni_failed", "Problems or Warnings");
}

#line 184 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__html_outcome_image(OUTPUT_STREAM, char *image, char *verdict) {
	char *vn = "";
	int be_festive = TRUE;
	if (StandardProblems__internal_errors_have_occurred() == FALSE) be_festive = FALSE;
	if (be_festive) {
		switch (Time__feast()) {
			case CHRISTMAS_FEAST: vn = "_2"; break;
			case EASTER_FEAST: vn = "_3"; break;
		}
		if (vn[0]) outcome_image_style = CENTRED_OUTCOME_IMAGE_STYLE;
	}
	StandardProblems__issue_problems_banner(OUT, verdict);
	switch (outcome_image_style) {
		case CENTRED_OUTCOME_IMAGE_STYLE:
			HTML_OPEN("p");
			HTML_OPEN("center");
			HTML_TAG_WITH("img", "src=inform:/outcome_images/%s%s.png border=0", image, vn);
			HTML_CLOSE("center");
			HTML_CLOSE("p");
			break;
		case SIDE_OUTCOME_IMAGE_STYLE:
			HTML__begin_html_table(OUT, NULL, TRUE, 0, 4, 0, 0, 0);
			HTML__first_html_column(OUT, 110);
			HTML_TAG_WITH("img",
				"src=inform:/outcome_images/%s%s@2x.png border=1 width=100 height=100", image, vn);
			HTML__next_html_column(OUT, 0);
			break;
	}
	HTML__comment(OUT, TL_IS_6296);
	HTML_OPEN_WITH("p", "style=\"margin-top:0;\"");
	WRITE("(Each time <b>Go</b> or <b>Replay</b> is clicked, Inform tries to "
		"translate the source text into a working story, and updates this report.)");
	HTML_CLOSE("p");
	HTML__comment(OUT, TL_IS_6297);
}

#line 220 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__outcome_image_tail(OUTPUT_STREAM) {
	if (problems_file_active)
		if (outcome_image_style == SIDE_OUTCOME_IMAGE_STYLE) {
			HTML__comment(OUT, TL_IS_6298);
			HTML__end_html_row(OUT);
			HTML__end_html_table(OUT);
			HTML__comment(OUT, TL_IS_6299);
		}
}

#line 242 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__assertion_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
	char *message, char *explanation) {
	wording RTW = EMPTY_WORDING; 
	ACT_ON_SIGIL
	if ((current_sentence == NULL) || (current_sentence->down == NULL) ||
		(Node__get_type(current_sentence->down) != VERB_NT)) {
		LOG("(Assertion error reverting to sentence error.)\n");
		StandardProblems__sentence_problem(T, PASS_SIGIL, message, explanation);
		return;
	}

	LOG("(Assertion error: looking for alternative verbs in <%W>.)\n",
		Node__get_text(current_sentence));
	wording AW = Wordings__trim_both_ends(Node__get_text(current_sentence));
	LOOP_THROUGH_WORDING(i, AW)
		if ((i != Wordings__first_wn(Node__get_text(current_sentence->down))) &&
			(Word__unexpectedly_upper_case(i) == FALSE)) {
			wording W = Wordings__from(Node__get_text(current_sentence), i);
			int j = Preform__parse_nt_against_word_range(nonimperative_verb_NTM, W, NULL, NULL);
			if (j > 0) RTW = Wordings__new(i, j);
		}
	Problems__quote_source(1, current_sentence);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__issue_problem_begin(T, explanation);
	Problems__issue_problem_segment("You wrote %1: %Sagain, %2.%Lbut %2, %3");
	if (Wordings__nonempty(RTW)) {
		Problems__quote_wording(4, Node__get_text(current_sentence->down));
		Problems__quote_wording(5, RTW);
		Problems__issue_problem_segment( 
			" %P(It may help to know that I am reading the primary verb here "
			"as '%4', not '%5'.)");
	}
	UsingProblems__diagnose_further();
	Problems__issue_problem_end();
}

#line 279 "inform7/core-module/Chapter 2/Using Problems.w"
void UsingProblems__diagnose_further(void) {
	if (current_sentence == NULL) return;
	if (Wordings__empty(Node__get_text(current_sentence))) return;
	int sqc = 0;
	LOOP_THROUGH_WORDING(i, Node__get_text(current_sentence))
		sqc += Word__singly_quoted(i);
	if (sqc >= 2)
		Problems__issue_problem_segment(
			" %P(I notice what look like single quotation marks in this "
			"sentence. If you meant to write some quoted text, it needs to "
			"be in double quotes, \"like this\" and not 'like this'.)");

	control_structure_phrase *csp =
		ControlStructures__detect(Node__get_text(current_sentence));
	if (csp)
		Problems__issue_problem_segment(
			" %P(The way this sentence starts makes me think it might have been "
			"intended as part of a rule rather than being a statement about the "
			"the way things are at the beginning of play. For example, 'If the "
			"player is in the Penalty Zone, say \"An alarm sounds.\" is not "
			"allowed: it has to be put in the form of a rule showing Inform "
			"what circumstances apply - for example 'Every turn: if the player is "
			"in the Penalty Zone, say \"An alarm sounds.\")");
}

#line 11 "inform7/core-module/Chapter 2/Supplementary Quotes.w"
void Problems__quote_spec(int t, parse_node *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_spec);
}
void Problems__expand_spec(OUTPUT_STREAM, void *p) {
	Specifications__write_out_in_English(OUT, (parse_node *) p);
}
void Problems__quote_relation(int t, binary_predicate *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_relation);
}
void Problems__expand_relation(OUTPUT_STREAM, void *p) {
	BinaryPredicateFamilies__describe_for_problems(OUT, (binary_predicate *) p);
}
void Problems__quote_phrase(int t, id_body *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_phrase);
}
void Problems__expand_phrase(OUTPUT_STREAM, void *p) {
	ImperativeDefinitions__write_HTML_representation(OUT, (id_body *) p, INDEX_PHRASE_FORMAT);
}
void Problems__quote_extension(int t, inform_extension *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_extension);
}
void Problems__expand_extension(OUTPUT_STREAM, void *p) {
	Extensions__write(OUT, (inform_extension *) p);
}
void Problems__quote_copy(int t, inbuild_copy *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_copy);
}
void Problems__expand_copy(OUTPUT_STREAM, void *p) {
	Copies__write_copy(OUT, (inbuild_copy *) p);
}
void Problems__quote_work(int t, inbuild_work *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_work);
}
void Problems__expand_work(OUTPUT_STREAM, void *p) {
	Works__write(OUT, (inbuild_work *) p);
}
void Problems__quote_object(int t, instance *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_object);
}

#line 60 "inform7/core-module/Chapter 2/Supplementary Quotes.w"
void Problems__expand_object(OUTPUT_STREAM, void *p) {
	instance *I = (instance *) p;
	if (I) {
		wording W = Instances__get_name(I, FALSE);
		if (Wordings__nonempty(W))
			Problems__expand_text_within_reason(OUT, W);
		else {
			WRITE("nameless ");
			kind *k = Instances__to_kind(I);
			wording KW = Kinds__Behaviour__get_name(k, FALSE);
			if (Wordings__nonempty(KW)) Problems__expand_text_within_reason(OUT, KW);
			else WRITE("thing");
			parse_node *from = Instances__get_creating_sentence(I);
			if (from) {
				WRITE(" created in the sentence ");
				Problems__append_source(Node__get_text(from));
			}
		}
	}
}
void Problems__quote_subject(int t, inference_subject *infs) {
	if (infs == NULL) { Problems__quote_text(t, "something"); return; }
	wording W = InferenceSubjects__get_name_text(infs);
	if (Wordings__nonempty(W)) { Problems__quote_wording(t, W); return; }
	instance *I = InstanceSubjects__to_object_instance(infs);
	if (I) { Problems__quote_object(t, I); return; }
	Problems__quote_text(t, "something nameless"); 
}
void Problems__quote_invocation(int t, parse_node *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_invocation);
}
void Problems__expand_invocation(OUTPUT_STREAM, void *p) {
	IDTypeData__inv_write_HTML_representation(OUT, (parse_node *) p);
}
void Problems__quote_extension_id(int t, inbuild_work *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_extension_id);
}
void Problems__expand_extension_id(OUTPUT_STREAM, void *p) {
	Works__write_to_HTML_file(OUT, (inbuild_work *) p, FALSE);
}
void Problems__quote_property(int t, property *p) { Problems__quote_wording(t, p->name); }
void Problems__quote_table(int t, table *tab) {
	Problems__quote_source(t, Tables__get_headline(tab));
}

#line 108 "inform7/core-module/Chapter 2/Supplementary Quotes.w"
void Problems__quote_kind(int t, kind *K) {
	if ((K == NULL) || (Kinds__eq(K, K_nil))) Problems__quote_text(t, "nothing");
	else if ((K == NULL) || (Kinds__eq(K, K_void))) Problems__quote_text(t, "nothing");
	else Problems__problem_quote(t, (void *) K, Problems__expand_kind);
}

#line 114 "inform7/core-module/Chapter 2/Supplementary Quotes.w"
void Problems__expand_kind(OUTPUT_STREAM, void *p) {
	Kinds__Textual__write_articled(OUT, (kind *) p);
}

#line 123 "inform7/core-module/Chapter 2/Supplementary Quotes.w"
void Problems__quote_kind_of(int t, parse_node *spec) {
	if (Rvalues__is_object(spec)) {
		if (Annotations__read_int(spec, self_object_ANNOT)) {
			Problems__quote_text(t, "implicit object"); 
			return;
		} else if (Annotations__read_int(spec, nothing_object_ANNOT)) {
			Problems__quote_text(t, "the 'nothing' non-object"); 
			return;
		} else {
			instance *I = Rvalues__to_instance(spec);
			Problems__quote_kind(t, Instances__to_kind(I));
			return;
		}
	}
	kind *K = Specifications__to_kind(spec);
	if (K) Problems__quote_kind(t, K);
	else Problems__quote_spec(t, spec);
}

#line 10 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__two_sentences_problem(SIGIL_ARGUMENTS, parse_node *other_sentence,
	char *message, char *explanation) {
	ACT_ON_SIGIL
	if (current_sentence == other_sentence) {
		StandardProblems__sentence_problem(Task__syntax_tree(), PASS_SIGIL, message, explanation);
		return;
	}
	Problems__quote_source(1, current_sentence);
	Problems__quote_source(2, other_sentence);
	Problems__quote_text(3, message);
	Problems__quote_text(4, explanation);
	Problems__issue_problem_begin(Task__syntax_tree(), explanation);
	Problems__issue_problem_segment(
		"You wrote %1, but in another sentence %2: %Sagain, %3.%Lbut %3, %4");
	Problems__issue_problem_end();
}

#line 31 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__contradiction_problem(SIGIL_ARGUMENTS, parse_node *A, parse_node *B,
		instance *I, char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_source(1, A);
	Problems__quote_source(2, B);
	Problems__quote_object(3, I);
	Problems__quote_text(4, message);
	Problems__quote_text(5, explanation);
	Problems__issue_problem_begin(Task__syntax_tree(), explanation);
	if (Wordings__eq(Node__get_text(A), Node__get_text(B)) == FALSE)
		Problems__issue_problem_segment("You wrote %1, but in another sentence %2: ");
	else
		Problems__issue_problem_segment("You wrote %1: ");
	Problems__issue_problem_segment("%Sagain, %3 %4.%L%3 %4, %5");
	Problems__issue_problem_end();
}

#line 48 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__infs_contradiction_problem(SIGIL_ARGUMENTS, parse_node *A, parse_node *B,
		inference_subject *infs, char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_source(1, A);
	Problems__quote_source(2, B);
	Problems__quote_subject(3, infs);
	Problems__quote_text(4, message);
	Problems__quote_text(5, explanation);
	Problems__issue_problem_begin(Task__syntax_tree(), explanation);
	if (Wordings__eq(Node__get_text(A), Node__get_text(B)) == FALSE)
		Problems__issue_problem_segment("You wrote %1, but in another sentence %2: ");
	else Problems__issue_problem_segment("You wrote %1: ");
	Problems__issue_problem_segment("%Sagain, %3 %4.%L%3 %4, %5");
	Problems__issue_problem_end();
}

#line 70 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__table_problem(SIGIL_ARGUMENTS, table *t, table_column *tc, parse_node *data,
	char *message) {
	ACT_ON_SIGIL
	current_sentence = t->headline_fragment;
	Problems__quote_table(1, t);
	if (tc) Problems__quote_wording(2, Nouns__nominative_singular(tc->name));
	if (data) Problems__quote_source(3, data);
	Problems__issue_problem_begin(Task__syntax_tree(), "");
	Problems__issue_problem_segment(message);
	Problems__issue_problem_end();
}

#line 86 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__equation_problem(SIGIL_ARGUMENTS, equation *eqn, char *p, char *text) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, eqn->equation_text);
	Problems__quote_text(3, p);
	Problems__issue_problem_begin(Task__syntax_tree(), "");
	Problems__issue_problem_segment("In %1, you define an equation '%2': but ");
	Problems__issue_problem_segment(text);
	Problems__issue_problem_end();
}

#line 97 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__equation_problem_S(SIGIL_ARGUMENTS, equation *eqn, text_stream *p, char *text) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, eqn->equation_text);
	Problems__quote_stream(3, p);
	Problems__issue_problem_begin(Task__syntax_tree(), "");
	Problems__issue_problem_segment("In %1, you define an equation '%2': but ");
	Problems__issue_problem_segment(text);
	Problems__issue_problem_end();
}

#line 108 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__equation_symbol_problem(SIGIL_ARGUMENTS, equation *eqn, wording W, char *text) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	Problems__quote_text(3, text);
	Problems__issue_problem_begin(Task__syntax_tree(), "");
	Problems__issue_problem_segment(
		"In %1, you define an equation which mentions the symbol '%2': but %3");
	Problems__issue_problem_end();
}

#line 122 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__inline_problem(SIGIL_ARGUMENTS, id_body *idb, text_stream *definition,
	char *message) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_stream(2, definition);
	wording XW = ToPhraseFamily__get_prototype_text(idb->head_of_defn);
	Problems__quote_wording_as_source(3, XW);
	Problems__issue_problem_begin(Task__syntax_tree(), "");
	Problems__issue_problem_segment(
		"You wrote %1, which I read as making use of the phrase %3. This in turn "
		"has what's called an 'inline' definition, written in a technical notation "
		"usually needed only by the Standard Rules or other low-level extensions. "
		"The definition here is '%2' but it seems to be broken. ");
	Problems__issue_problem_segment(message);
	Problems__issue_problem_end();
}

#line 143 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__tcp_problem(SIGIL_ARGUMENTS, tc_problem_kit *tck, char *prototype) {
	if (tck->issue_error) {
		ACT_ON_SIGIL
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, tck->ew_text);
		Problems__quote_text(3, tck->intention);
		Problems__issue_problem_begin(Task__syntax_tree(), "");
		Problems__issue_problem_segment(
			"In the sentence %1, it looks as if you intend '%2' to %3, but ");
		Problems__issue_problem_segment(prototype);
		Problems__issue_problem_end();
	}
	tck->flag_problem = TRUE;
}

#line 165 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__object_problem(SIGIL_ARGUMENTS, instance *I,
		char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_object(1, I);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__issue_problem_begin(Task__syntax_tree(), explanation);
	Problems__issue_problem_segment("The %1 %2%S.%L, %3");
	Problems__issue_problem_end();
}

#line 176 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__object_problem_at_sentence(SIGIL_ARGUMENTS, instance *I,
		char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__quote_object(4, I);
	Problems__issue_problem_begin(Task__syntax_tree(), explanation);
	Problems__issue_problem_segment("You wrote %1, but the %4 %2%S.%L, %3");
	Problems__issue_problem_end();
}

#line 188 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__subject_problem_at_sentence(SIGIL_ARGUMENTS, inference_subject *infs,
		char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__quote_subject(4, infs);
	Problems__issue_problem_begin(Task__syntax_tree(), explanation);
	Problems__issue_problem_segment("You wrote %1, but the %4 %2%S.%L, %3");
	Problems__issue_problem_end();
}

#line 206 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__subject_creation_problem(SIGIL_ARGUMENTS, inference_subject *subj,
		char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_subject(1, subj);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	wording W = InferenceSubjects__get_name_text(subj);
	if (Wordings__nonempty(W)) {
		Problems__quote_source(4, Diagrams__new_UNPARSED_NOUN(W));
		Problems__issue_problem_begin(Task__syntax_tree(), explanation);
		Problems__issue_problem_segment(
			"I've made something called %4 but it %2%S.%L, %3");
		Problems__issue_problem_end();
	} else {
		Problems__issue_problem_begin(Task__syntax_tree(), explanation);
		Problems__issue_problem_segment(
			"I've made something called '%1' but it %2%S.%L, %3");
		Problems__issue_problem_end();
	}
}

#line 234 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__inference_problem(SIGIL_ARGUMENTS, inference_subject *infs, inference *inf,
		char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_subject(1, infs);
	Problems__quote_source(2, Inferences__where_inferred(inf));
	Problems__quote_text(3, message);
	Problems__quote_text(4, explanation);
	Problems__quote_property(5, PropertyInferences__get_property(inf));
	Problems__issue_problem_begin(Task__syntax_tree(), explanation);
	Problems__issue_problem_segment(
		"You wrote %2: but the property %5 for the %1 %3%S.%L, %4");
	Problems__issue_problem_end();
}

#line 253 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__property_problem(SIGIL_ARGUMENTS, property *prn, char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_property(1, prn);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__issue_problem_begin(Task__syntax_tree(), explanation);
	Problems__issue_problem_segment("The %1 %2%S.%L, %3");
	Problems__issue_problem_end();
}

#line 267 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__extension_problem(SIGIL_ARGUMENTS, inform_extension *E, char *message) {
	ACT_ON_SIGIL
	Problems__quote_extension(1, E);
	Problems__quote_text(2, message);
	Problems__issue_problem_begin(Task__syntax_tree(), message);
	Problems__issue_problem_segment(
		"The extension %1, which your source text makes use of, %2.");
	Problems__issue_problem_end();
}

#line 283 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__release_problem(SIGIL_ARGUMENTS, char *message, filename *name) {
	ACT_ON_SIGIL
	Problems__quote_text(1, message);
	TEMPORARY_TEXT(fn)
	WRITE_TO(fn, "%f", name);
	Problems__quote_stream(2, fn);
	Problems__issue_problem_begin(Task__syntax_tree(), message);
	Problems__issue_problem_segment("A problem occurred with the 'Release along with...': "
		"instructions: %1 (with the file '%2')");
	Problems__issue_problem_end();
	DISCARD_TEXT(fn)
}

#line 296 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__release_problem_path(SIGIL_ARGUMENTS, char *message, pathname *path) {
	ACT_ON_SIGIL
	Problems__quote_text(1, message);
	TEMPORARY_TEXT(pn)
	WRITE_TO(pn, "%p", path);
	Problems__quote_stream(2, pn);
	Problems__issue_problem_begin(Task__syntax_tree(), message);
	Problems__issue_problem_segment("A problem occurred with the 'Release along with...': "
		"instructions: %1 (with the file '%2')");
	Problems__issue_problem_end();
	DISCARD_TEXT(pn)
}

#line 309 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__release_problem_at_sentence(SIGIL_ARGUMENTS, char *message, filename *name) {
	ACT_ON_SIGIL
	Problems__quote_text(1, message);
	TEMPORARY_TEXT(fn)
	WRITE_TO(fn, "%f", name);
	Problems__quote_stream(2, fn);
	Problems__quote_source(3, current_sentence);
	Problems__issue_problem_begin(Task__syntax_tree(), message);
	Problems__issue_problem_segment("A problem occurred with the 'Release along with...': "
		"instructions (%3): %1 (with the file '%2')");
	Problems__issue_problem_end();
	DISCARD_TEXT(fn)
}

#line 328 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__map_problem(SIGIL_ARGUMENTS, parse_node *q, char *message) {
	ACT_ON_SIGIL
	Problems__quote_source(1, q);
	Problems__quote_text(2, message);
	Problems__issue_problem_begin(Task__syntax_tree(), "");
	Problems__issue_problem_segment("You gave as a hint in map-making: %1. %2");
	Problems__issue_problem_end();
}

#line 337 "inform7/core-module/Chapter 2/Supplementary Issues.w"
void StandardProblems__map_problem_wanted_but(SIGIL_ARGUMENTS, parse_node *q, char *i_wanted_a, int vw1) {
	ACT_ON_SIGIL
	Problems__quote_source(1, q);
	Problems__quote_text(2, i_wanted_a);
	Problems__quote_wording(3, Wordings__one_word(vw1));
	Problems__issue_problem_begin(Task__syntax_tree(), "");
	Problems__issue_problem_segment(
		"You gave as a hint in map-making: %1. But the value '%3' did not "
		"fit - it should have been %2.");
	Problems__issue_problem_end();
}

#line 11 "inform7/core-module/Chapter 2/Problems With Source Text.w"
void SourceProblems__issue_problems_arising(inbuild_copy *C) {
	if (C == NULL) return;
	copy_error *CE;
	LOOP_OVER_LINKED_LIST(CE, copy_error, C->errors_reading_source_text) {
		switch (CE->error_category) {
			case OPEN_FAILED_CE:
				Problems__quote_stream(1, Filenames__get_leafname(CE->details_file));
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
				Problems__issue_problem_segment(
					"I can't open the file '%1' of source text. %P"
					"If you are using the 'Source' subfolder of Materials to "
					"hold your source text, maybe your 'Contents.txt' has a "
					"typo in it?");
				Problems__issue_problem_end();
				break;
			case TANGLE_ERROR_CE:
				Problems__quote_work(1, CE->copy->edition->work);
				Problems__quote_stream(2, CE->details);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
				Problems__issue_problem_segment(
					"The extension %1 has its source text written as a literate "
					"program, but that program is malformed. Specifically, %2.");
				Problems__issue_problem_end();
				break;

			case EXT_MISWORDED_CE:
				Problems__quote_work(1, CE->copy->found_by->work);
				Problems__quote_stream(2, CE->details);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ExtMiswordedBeginsHere));
				Problems__issue_problem_segment(
					"The extension %1, which your source text makes use of, seems to be "
					"damaged or incorrect: its identifying opening line is wrong. "
					"Specifically, %2.");
				Problems__issue_problem_end();
				break;
			case EXT_BAD_DIRNAME_CE:
				Problems__quote_work(1, CE->copy->found_by->work);
				Problems__quote_stream(2, CE->details);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
				Problems__issue_problem_segment(
					"The extension %1, which your source text makes use of, is stored "
					"in a directory (which is fine), but does not follow the rules for "
					"what that directory is called (which is not fine). Specifically, %2.");
				Problems__issue_problem_end();
				break;
			case EXT_BAD_FILENAME_CE:
				Problems__quote_work(1, CE->copy->found_by->work);
				Problems__quote_stream(2, CE->details);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
				Problems__issue_problem_segment(
					"The extension %1, which your source text makes use of, has the wrong "
					"filename for its source text. Specifically, %2.");
				Problems__issue_problem_end();
				break;
			case EXT_RANEOUS_CE:
				Problems__quote_work(1, CE->copy->found_by->work);
				Problems__quote_stream(2, CE->details);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
				Problems__issue_problem_segment(
					"The extension %1, which your source text makes use of, is stored "
					"in a directory (which is fine), but contains files or subdirectories "
					"which I don't recognise (which is not fine). Specifically, %2.");
				Problems__issue_problem_end();
				break;
			case METADATA_MALFORMED_CE:
			case MALFORMED_LICENCE_CE:
				if (CE->copy->found_by) {
					Problems__quote_work(1, CE->copy->found_by->work);
					Problems__quote_stream(2, CE->details);
					SourceProblems__quote_genre(3, CE);
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
					Problems__issue_problem_segment(
						"The %3 %1, which your source text makes use of, seems to have "
						"metadata problems. Specifically: %2.");
					Problems__issue_problem_end();
				} else {
					Problems__quote_work(1, CE->copy->edition->work);
					Problems__quote_stream(2, CE->details);
					SourceProblems__quote_genre(3, CE);
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
					Problems__issue_problem_segment(
						"The %3 %1 seems to have metadata problems. Specifically: %2.");
					Problems__issue_problem_end();
				}
				break;
			case LANGUAGE_UNAVAILABLE_CE:
				Problems__quote_work(1, CE->copy->edition->work);
				Problems__quote_stream(2, CE->details);
				SourceProblems__quote_genre(3, CE);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
				Problems__issue_problem_segment(
					"The %3 %1 seems to need me to know about a non-English language, '%2'. "
					"I can't find any definition for this language.");
				Problems__issue_problem_end();
				break;
			case LANGUAGE_DEFICIENT_CE:
				Problems__quote_work(1, CE->copy->edition->work);
				Problems__quote_stream(2, CE->details);
				SourceProblems__quote_genre(3, CE);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
				Problems__issue_problem_segment(
					"The %3 %1 seems to need me to work with a non-English language, but '%2'.");
				Problems__issue_problem_end();
				break;
			case EXT_TITLE_TOO_LONG_CE: {
				int max = MAX_EXTENSION_TITLE_LENGTH;
				int overage = CE->details_N - MAX_EXTENSION_TITLE_LENGTH;
				Problems__quote_work(1, CE->copy->found_by->work);
				Problems__quote_number(2, &max);
				Problems__quote_number(3, &overage);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ExtTitleTooLong));
				Problems__issue_problem_segment(
					"The extension %1, which your source text makes use of, has a "
					"title which is too long, exceeding the maximum allowed "
					"(%2 characters) by %3.");
				Problems__issue_problem_end();
				break;
			}
			case EXT_AUTHOR_TOO_LONG_CE: {
				int max = MAX_EXTENSION_AUTHOR_LENGTH;
				int overage = CE->details_N - MAX_EXTENSION_AUTHOR_LENGTH;
				Problems__quote_work(1, CE->copy->found_by->work);
				Problems__quote_number(2, &max);
				Problems__quote_number(3, &overage);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ExtAuthorTooLong));
				Problems__issue_problem_segment(
					"The extension %1, which your source text makes use of, has an "
					"author name which is too long, exceeding the maximum allowed "
					"(%2 characters) by %3.");
				Problems__issue_problem_end();
				break;
			}
			case LEXER_CE:
				switch (CE->error_subcategory) {
					case STRING_TOO_LONG_LEXERERROR:
						StandardProblems__lexical_problem(Task__syntax_tree(), _p_(PM_TooMuchQuotedText),
							"Too much text in quotation marks", CE->details_word,
							"...\" The maximum length is very high, so this is more "
							"likely to be because a close quotation mark was "
							"forgotten.");
						break;
					case WORD_TOO_LONG_LEXERERROR:
						  StandardProblems__lexical_problem(Task__syntax_tree(), _p_(PM_WordTooLong),
							"Word too long", CE->details_word,
							"(Individual words of unquoted text can run up to "
							"128 letters long, which ought to be plenty. The longest "
							"recognised place name in the English speaking world is "
							"a hill in New Zealand called Taumatawhakatang-"
							"ihangakoauauot-amateaturipukaka-pikimaunga-"
							"horonuku-pokaiwhenuak-itanatahu. (You say tomato, "
							"I say taumatawhakatang-...) The longest word found in a "
							"classic novel is bababadalgharaghtakamminarronnkonnbronntonn"
							"erronntuonnthunntrovarrhounawnskawntoohoohoordenenthurnuk, "
							"creation's thunderclap from Finnegan's Wake. And both of those "
							"words are fine.)");
						break;
					case I6_TOO_LONG_LEXERERROR:
						StandardProblems__lexical_problem(Task__syntax_tree(), _p_(Untestable), 
							"Verbatim Inform 6 extract too long", CE->details_word,
							"... -). The maximum length is quite high, so this "
							"may be because a '-)' was forgotten. Still, if "
							"you do need to paste a huge I6 program in, try "
							"using several verbatim inclusions in a row.");
						break;
					case STRING_NEVER_ENDS_LEXERERROR:
						StandardProblems__lexical_problem_S(Task__syntax_tree(), _p_(PM_UnendingQuote),
							"Some source text ended in the middle of quoted text",
							CE->details,
							"This probably means that a quotation mark is missing "
							"somewhere. If you are using Inform with syntax colouring, "
							"look for where the quoted-text colour starts. (Sometimes "
							"this problem turns up because a piece of quoted text contains "
							"a text substitution in square brackets which in turn contains "
							"another piece of quoted text - this is not allowed, and causes "
							"me to lose track.)");
						break;
					case COMMENT_NEVER_ENDS_LEXERERROR:
						StandardProblems__lexical_problem_S(Task__syntax_tree(), _p_(PM_UnendingComment),
							"Some source text ended in the middle of a comment",
							CE->details,
							"This probably means that a ']' is missing somewhere. "
							"(If you are using Inform with syntax colouring, look for "
							"where the comment colour starts.) Inform's convention on "
							"'nested comments' is that each '[' in a comment must be "
							"matched by a corresponding ']': so for instance '[This "
							"[even nested like so] acts as a comment]' is a single "
							"comment - the first ']' character matches the second '[' "
							"and so doesn't end the comment: only the second ']' ends "
							"the comment.");
						break;
					case I6_NEVER_ENDS_LEXERERROR:
						StandardProblems__lexical_problem_S(Task__syntax_tree(), _p_(PM_UnendingI6),
							"Some source text ended in the middle of a verbatim passage "
							"of Inform 6 code",
							CE->details,
							"This probably means that a '-)' is missing.");
						break;
					default:
						internal_error("unknown lexer error");
				}
				break;
			case SYNTAX_CE:
				switch (CE->error_subcategory) {
					case UnexpectedSemicolon_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnexpectedSemicolon));
						Problems__issue_problem_segment(
							"The text %1 is followed by a semicolon ';', which only makes "
							"sense to me inside a rule or phrase (where there's a heading, "
							"then a colon, then a list of instructions divided by semicolons). "
							"Perhaps you want a full stop '.' instead?");
						Problems__issue_problem_end();
						break;
					case ParaEndsInColon_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ParaEndsInColon));
						Problems__issue_problem_segment(
							"The text %1 seems to end a paragraph with a colon. (Rule declarations "
							"can end a sentence with a colon, so maybe there's accidentally a "
							"skipped line here?)");
						Problems__issue_problem_end();
						break;
					case SentenceEndsInColon_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SentenceEndsInColon));
						Problems__issue_problem_segment(
							"The text %1 seems to have a colon followed by a full stop, which is "
							"punctuation I don't understand.");
						Problems__issue_problem_end();
						break;
					case SentenceEndsInSemicolon_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SentenceEndsInSemicolon));
						Problems__issue_problem_segment(
							"The text %1 seems to have a semicolon followed by a full stop, which is "
							"punctuation I don't understand.");
						Problems__issue_problem_end();
						break;
					case SemicolonAfterColon_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SemicolonAfterColon));
						Problems__issue_problem_segment(
							"The text %1 seems to have a semicolon following a colon, which is "
							"punctuation I don't understand.");
						Problems__issue_problem_end();
						break;
					case SemicolonAfterStop_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SemicolonAfterStop));
						Problems__issue_problem_segment(
							"The text %1 seems to have a semicolon following a full stop, which is "
							"punctuation I don't understand.");
						Problems__issue_problem_end();
						break;
					case HeadingOverLine_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						Problems__quote_source(2, Diagrams__new_UNPARSED_NOUN(Wordings__up_to(CE->details_W, CE->details_N-1)));
						Problems__quote_source(3, Diagrams__new_UNPARSED_NOUN(Wordings__from(CE->details_W, CE->details_N)));
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_HeadingOverLine));
						Problems__issue_problem_segment(
							"The text %1 seems to be a heading, but contains a "
							"line break, which is not allowed: so I am reading it "
							"as just %2 and ignoring the continuation %3. The rule "
							"is that a heading must be a single line which is the "
							"only sentence in its paragraph, so there must be a "
							"skipped line above and below.");
						Problems__issue_problem_end();
						break;
					case HeadingStopsBeforeEndOfLine_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						Problems__quote_source(2,
							Diagrams__new_UNPARSED_NOUN(Wordings__new(Wordings__last_wn(CE->details_W)+1, CE->details_N-1)));
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_HeadingStopsBeforeEndOfLine));
						Problems__issue_problem_segment(
							"The text %1 seems to be a heading, but does not occupy "
							"the whole of its line of source text, which continues %2. "
							"The rule is that a heading must occupy a whole single line "
							"which is the only sentence in its paragraph, so there "
							"must be a skipped line above and below. %P"
							"A heading must not contain a colon ':' or any full stop "
							"characters '.', even if they occur in an ellipsis '...' or a "
							"number '2.3.13'. (I mention that because sometimes this problem "
							"arises when a decimal point is misread as a full stop.)");
						Problems__issue_problem_end();
						break;

					case ExtNoBeginsHere_SYNERROR:
						StandardProblems__extension_problem(_p_(PM_ExtNoBeginsHere),
							Extensions__from_copy(C),
							"has no 'begins here' sentence");
						break;
					case ExtNoEndsHere_SYNERROR:
						StandardProblems__extension_problem(_p_(PM_ExtNoEndsHere),
							Extensions__from_copy(C),
							"has no 'ends here' sentence");
						break;
					case ExtSpuriouslyContinues_SYNERROR:
						StandardProblems__extension_problem(_p_(PM_ExtSpuriouslyContinues),
							Extensions__from_copy(C),
							"continues after the 'ends here' sentence");
						break;
					case ExtMultipleEndsHere_SYNERROR:
						StandardProblems__extension_problem(_p_(PM_ExtMultipleEndsHere),
							Extensions__from_copy(C),
							"has more than one 'ends here' sentence");
						break;
					case ExtMultipleBeginsHere_SYNERROR:
						StandardProblems__extension_problem(_p_(PM_ExtMultipleBeginsHere),
							Extensions__from_copy(C),
							"has more than one 'begins here' sentence");
						break;
					case ExtBeginsAfterEndsHere_SYNERROR:
						StandardProblems__extension_problem(_p_(PM_ExtBeginsAfterEndsHere),
							Extensions__from_copy(C),
							"has a further 'begins here' after an 'ends here'");
						break;
					case ExtEndsWithoutBegins_SYNERROR:
						StandardProblems__extension_problem(_p_(BelievedImpossible),
							Extensions__from_copy(C),
							"has an 'ends here' with nothing having begun");
						break;
					case BadTitleSentence_SYNERROR:
						current_sentence = NULL;
						StandardProblems__unlocated_problem(Task__syntax_tree(),
							_p_(PM_BadTitleSentence),
							"The opening bibliographic sentence can only be a title in "
							"double-quotes, possibly followed with 'by' and the name of "
							"the author, without using any punctuation.");
						break;
					case UnknownLanguageElement_SYNERROR:
						current_sentence = CE->details_node;
						StandardProblems__sentence_problem(
							Task__syntax_tree(), _p_(PM_UnknownLanguageElement),
							"this heading contains a stipulation about the current "
							"Inform language definition which I can't understand",
							"and should be something like '(for Glulx external files "
							"language element only)'.");
						break;
					case UnknownVirtualMachine_SYNERROR:
						current_sentence = CE->details_node;
						StandardProblems__sentence_problem(
							Task__syntax_tree(), _p_(PM_UnknownVirtualMachine),
							"this heading contains a stipulation about the Setting "
							"for story file format which I can't understand",
							"and should be something like '(for Z-machine version 5 "
							"or 8 only)' or '(for Glulx only)'.");
						break;
					case UseElementWithdrawn_SYNERROR:
						current_sentence = CE->details_node;
						StandardProblems__sentence_problem(
							Task__syntax_tree(), _p_(PM_UseElementWithdrawn),
							"the ability to activate or deactivate compiler elements "
							"in source text has been withdrawn",
							"in favour of a new system with Inform kits.");
						break;
					case IncludeExtQuoted_SYNERROR:
						current_sentence = CE->details_node;
						StandardProblems__sentence_problem(
							Task__syntax_tree(), _p_(PM_IncludeExtQuoted),
							"the name of an included extension should be given without double "
							"quotes in an Include sentence",
							"so for instance 'Include Oh My God by Janice Bing.' rather than "
							"'Include \"Oh My God\" by Janice Bing.')");
						break;
					case BogusExtension_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BogusExtension));
						Problems__issue_problem_segment(
							"I can't find the extension requested by: %1.");
						Problems__issue_problem_end();
						break;
					case ExtVersionTooLow_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						Problems__quote_stream(2, CE->details);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ExtVersionTooLow));
						Problems__issue_problem_segment(
							"I can't find the right version of the extension requested by %1 - "
							"I can only find %2.");
						Problems__issue_problem_end();
						break;
					case ExtVersionMalformed_SYNERROR:
						current_sentence = CE->details_node;
						StandardProblems__sentence_problem(
							Task__syntax_tree(), _p_(PM_ExtVersionMalformed),
							"a version number must have the form N/DDDDDD",
							"as in the example '2/040426' for release 2 made on 26 April 2004. "
							"(The DDDDDD part is optional, so '3' is a legal version number too. "
							"N must be between 1 and 999: in particular, there is no version 0.)");
						break;
					case ExtInadequateVM_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						Problems__quote_stream(2, CE->details);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ExtInadequateVM));
						Problems__issue_problem_segment(
							"You wrote %1: but my copy of that extension stipulates that it "
							"is '%2'. That means it can only be used with certain of "
							"the possible compiled story file formats, and at the "
							"moment, we don't fit the requirements. (You can change "
							"the format used for this project on the Settings panel.)");
						Problems__issue_problem_end();
						break;
					case ExtMisidentifiedEnds_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_extension(1, Extensions__from_copy(C));
						Problems__quote_wording(2, CE->details_W);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ExtMisidentifiedEnds));
						Problems__issue_problem_segment(
							"The extension %1, which your source text makes use of, seems to be "
							"malformed: its 'begins here' sentence correctly identifies it, but "
							"then the 'ends here' sentence calls it '%2' instead. (They need "
							"to be a matching pair except that the end does not name the "
							"author: for instance, 'Hocus Pocus by Jan Ackerman begins here.' "
							"would match with 'Hocus Pocus ends here.')");
						Problems__issue_problem_end();
						break;
					case HeadingInPlaceOfUnincluded_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						Problems__quote_extension_id(2, CE->details_work);
						StandardProblems__handmade_problem(
							Task__syntax_tree(), _p_(PM_HeadingInPlaceOfUnincluded));
						Problems__issue_problem_segment(
							"In the sentence %1, it looks as if you intend to replace a section "
							"of source text from the extension '%2', but no extension of that "
							"name has been included - so it is not possible to replace any of its "
							"headings.");
						Problems__issue_problem_end();
						break;
					case UnequalHeadingInPlaceOf_SYNERROR:
						current_sentence = CE->details_node;
						StandardProblems__sentence_problem(
							Task__syntax_tree(), _p_(PM_UnequalHeadingInPlaceOf),
							"these headings are not of the same level",
							"so it is not possible to make the replacement. (Level here means "
							"being a Volume, Book, Part, Chapter or Section: for instance, "
							"only a Chapter heading can be used 'in place of' a Chapter.)");
						break;
					case HeadingInPlaceOfSubordinate_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						Problems__quote_extension_id(2, CE->details_work);
						Problems__quote_source(3, CE->details_node2);
						Problems__quote_extension_id(4, CE->details_work2);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_HeadingInPlaceOfSubordinate));
						Problems__issue_problem_segment(
							"In the sentence %1, it looks as if you intend to replace a section "
							"of source text from the extension '%2', but that doesn't really make "
							"sense because this new piece of source text is part of a superior "
							"heading ('%3') which is already being replaced spliced into '%4'.");
						Problems__issue_problem_end();
						break;
					case HeadingInPlaceOfUnknown_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						Problems__quote_extension_id(2, CE->details_work);
						Problems__quote_wording(3, CE->details_W);
						Problems__quote_stream(4, CE->details);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_HeadingInPlaceOfUnknown));
						Problems__issue_problem_segment(
							"In the sentence %1, it looks as if you intend to replace a section "
							"of source text from the extension '%2', but that extension does "
							"not seem to have any heading called '%3'. (The version I loaded "
							"was %4.)");
						Problems__issue_problem_end();
						break;
					case UnavailableLOS_SYNERROR:
						current_sentence = NULL;
						Problems__quote_stream(1, CE->details);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
						Problems__issue_problem_segment(
							"The project says that its syntax is written in a language "
							"other than English (specifically, %1), but the language bundle "
							"for that language does not provide a file of Preform definitions.");
						Problems__issue_problem_end();
						break;
					case DialogueOnSectionsOnly_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						StandardProblems__handmade_problem(Task__syntax_tree(),
							_p_(PM_DialogueOnSectionsOnly));
						Problems__issue_problem_segment(
							"In the heading %1, you've marked for '(dialogue)', but only "
							"Sections can be so marked - not Chapters, Books, and so on.");
						Problems__issue_problem_end();
						break;
					case UnexpectedDialogue_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(),
							_p_(PM_UnexpectedDialogue));
						Problems__issue_problem_segment(
							"The text %1 appears under a section heading marked as dialogue, "
							"so it needs to be either a cue in brackets '(like this.)', or "
							"else a line of dialogue 'Speaker: \"Something to say!\"'. It "
							"doesn't seem to be either of those.");
						Problems__issue_problem_end();
						break;
					case UnquotedDialogue_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(),
							 _p_(PM_UnquotedDialogue));
						Problems__issue_problem_segment(
							"The text %1 appears to be a line of dialogue, but after the "
							"colon ':' there should only be a single double-quoted text.");
						Problems__issue_problem_end();
						break;
					case EmptyDialogueClause_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(),
							_p_(PM_EmptyDialogueClause));
						Problems__issue_problem_segment(
							"The text %1 appears to be a bracketed clause to do with "
							"dialogue, but the punctuation looks wrong because it includes "
							"an empty part.");
						Problems__issue_problem_end();
						break;
					case MisbracketedDialogueClause_SYNERROR:
						Problems__quote_source(1, Diagrams__new_UNPARSED_NOUN(CE->details_W));
						StandardProblems__handmade_problem(Task__syntax_tree(),
							_p_(PM_MisbracketedDialogueClause));
						Problems__issue_problem_segment(
							"The text %1 appears to be a bracketed clause to do with "
							"dialogue, but the punctuation looks wrong because it uses "
							"brackets '(' and ')' in a way which doesn't match. There "
							"should be just one outer pair of brackets, and inside they "
							"can only be used to clarify clauses, if necessary.");
						Problems__issue_problem_end();
						break;
					case MissingSourceFile_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						Problems__quote_stream(2, CE->details);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
						Problems__issue_problem_segment(
							"I can't find the source file holding the content of the heading %1 - "
							"it should be '%2' in the 'Source' subdirectory of the materials "
							"for this project.");
						Problems__issue_problem_end();
						break;
					case HeadingWithFileNonempty_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						Problems__quote_stream(2, CE->details);
						Problems__quote_source(3, current_sentence->down);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
						Problems__issue_problem_segment(
							"The heading %1 should refer only to the contents of the file "
							"'%2' (in the 'Source' subdirectory of the materials for this "
							"project) but in fact goes on to contain other material too. "
							"That other material (see %3) needs to be put under a new "
							"heading of equal or greater priority (or else moved to the file).");
						Problems__issue_problem_end();
						break;
					case MisheadedSourceFile_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						Problems__quote_stream(2, CE->details);
						heading *h = Node__get_embodying_heading(current_sentence);
						if (h) Problems__quote_wording(3, h->heading_text);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
						Problems__issue_problem_segment(
							"The heading %1 says that its contents are in the file "
							"'%2' (in the 'Source' subdirectory of the materials for this "
							"project). If so, then that file needs to start with a matching "
							"opening line, giving the same heading name '%3'; and it doesn't.");
						Problems__issue_problem_end();
						break;
					case HeadingTooGreat_SYNERROR:
						current_sentence = CE->details_node;
						Problems__quote_source(1, current_sentence);
						StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
						Problems__issue_problem_segment(
							"The heading %1 is too high a level to appear in this source "
							"file. For example, if a source file contains the contents of "
							"a Chapter, then it cannot contain a Book heading - "
							"a Chapter can be part of a Book, but not vice versa.");
						Problems__issue_problem_end();
						break;
					default:
						internal_error("unknown syntax error");
				}
				break;
			default: internal_error("an unknown error occurred");
		}
	}
	LOOP_OVER_LINKED_LIST(CE, copy_error, C->warnings) {
		switch (CE->error_category) {
			case PROJECT_EXTRANEOUS_CE:
				Problems__quote_stream(1, CE->details);
				StandardProblems__handmade_warning(Task__syntax_tree(), _p_(Untestable));
				Problems__issue_problem_segment(
					"This project contains some unexpected files or directories. Specifically, %1.");
				Problems__issue_warning_end();
				break;
		}
	}
	C->warnings = NULL;
}

#line 612 "inform7/core-module/Chapter 2/Problems With Source Text.w"
void SourceProblems__quote_genre(int N, copy_error *CE) {
	text_stream *name = CE->copy->edition->work->genre->genre_name;
	if (Str__eq(name, TL_IS_6300)) name = TL_IS_6301;
	if (Str__eq(name, TL_IS_6302)) name = TL_IS_6303;
	if (Str__eq(name, TL_IS_6304)) name = TL_IS_6305;
	Problems__quote_stream(N, name);
}

#line 624 "inform7/core-module/Chapter 2/Problems With Source Text.w"
void SourceProblems__inter_schema_errors(inter_schema *sch) {
	Problems__quote_source(1, current_sentence);
	Problems__quote_stream(2, sch->converted_from);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_InterSchemaErrors));
	Problems__issue_problem_segment(
		"In the sentence %1, you use a fragment of code written in Inform 6 "
		"syntax which seems to be malformed in some way. I delegate all that "
		"work to a lesser compiler: I gave it '%2' to compile, and it came "
		"back with this: ");
	schema_parsing_error *err;
	int c = 1;
	LOOP_OVER_LINKED_LIST(err, schema_parsing_error, sch->parsing_errors) {
		Problems__quote_stream(1, err->message);
		Problems__quote_number(2, &c);
		Problems__issue_problem_segment("%P%2. %1 ");
		c++;
	}
	Problems__issue_problem_end();
}

#line 648 "inform7/core-module/Chapter 2/Problems With Source Text.w"
text_stream *notified_kit_name = NULL;
text_stream *notified_architecture_name = NULL;
int general_kit_notice_issued = FALSE;
int trigger_kit_notice = FALSE;

#line 653 "inform7/core-module/Chapter 2/Problems With Source Text.w"
void SourceProblems__kit_notification(text_stream *kit_name, text_stream *architecture_name) {
	if (Str__len(kit_name) > 0) trigger_kit_notice = TRUE;
	else trigger_kit_notice = FALSE;
	notified_kit_name = Str__duplicate(kit_name);
	notified_architecture_name = Str__duplicate(architecture_name);
}

#line 660 "inform7/core-module/Chapter 2/Problems With Source Text.w"
void SourceProblems__I6_level_error(char *message, text_stream *quote,
	text_provenance at) {
	filename *F = Provenance__get_filename(at);
	int line = Provenance__get_line(at);
	TEMPORARY_TEXT(file)
	if (F) WRITE_TO(file, "%f", F);
	TEMPORARY_TEXT(kit)
	TEMPORARY_TEXT(M)
	WRITE_TO(M, message, quote);
	if (Provenance__is_somewhere(at)) {
		TEMPORARY_TEXT(EX)
		Filenames__write_extension(EX, F);
		if (Str__eq_insensitive(EX, TL_IS_6306)) {
			pathname *P = Filenames__up(F);
			if (Str__eq_insensitive(Pathnames__directory_name(P), TL_IS_6307))
				P = Pathnames__up(P);
			WRITE_TO(kit, "%S", Pathnames__directory_name(P));
			Str__clear(file);
			WRITE_TO(file, "%S", Filenames__get_leafname(F));
		}
		DISCARD_TEXT(EX)
	}
	if (trigger_kit_notice) {
		if (general_kit_notice_issued == FALSE) {
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(...));
			Problems__issue_problem_segment(
				"Before the project could be translated, one of the 'kits' of low-level "
				"Inter code which it uses needed to be built first. This is seldom "
				"necessary and normally happens silently when it is, but this time errors "
				"occurred and therefore translation had to be abandoned. If you are "
				"currently tinkering with a kit, you'll often see errors like this, "
				"but otherwise it probably means that a new extension you're using "
				"(and which contains a kit) isn't properly working.");
			general_kit_notice_issued = TRUE;
			Problems__issue_problem_end();
		}
		WRITE_TO(problems_file, "<h3>Building %S for architecture %S</h3>\n",
			notified_kit_name, notified_architecture_name);
		trigger_kit_notice = FALSE;
	}
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_I6SyntaxError));
	Problems__quote_stream(1, M);
	if (Str__len(kit) > 0) {
		Problems__quote_stream(2, file);
		Problems__quote_number(3, &line);
		Problems__quote_stream(4, kit);
		if (general_kit_notice_issued) Problems__issue_problem_segment("%2, near line %3: %1.");
		else Problems__issue_problem_segment("Near line %3 of file %2 in %4: %1.");
	} else if (Provenance__is_somewhere(at)) {
		LOG("%S, line %d:\n", file, line);
		Problems__problem_quote_file(2, file, line);
		Problems__issue_problem_segment(
			"Inform 6 syntax error near here %2: %1.");
	} else {
		Problems__issue_problem_segment(
			"My low-level reader of source code reported a mistake - \"%1\". "
			"%PLow-level material written in Inform 6 syntax occurs either in kits or "
			"in matter written inside 'Include (- ... -)' in source text, either in "
			"the main source or in an extension used by it.");
	}
	Problems__issue_problem_end();
	if ((Str__len(kit) > 0) && (general_kit_notice_issued)) {
		WRITE_TO(problems_file, "<p>Path: ");
		pathname *P = NULL, *Q = NULL, *MAT = NULL, *EXT = NULL, *INT = NULL;
		for (Q = Filenames__up(F); Q; Q = Pathnames__up(Q)) {
			text_stream *name = Pathnames__directory_name(Q);
			if (Str__eq_insensitive(name, TL_IS_6308)) EXT = Q;
			if (Str__eq_insensitive(name, TL_IS_6309)) INT = Q;
			if (Str__suffix_eq(name, TL_IS_6310, 10)) MAT = Q;
		}
		if (MAT) P = MAT; else if (EXT) P = EXT; else if (INT) P = INT;
		if (P) Filenames__to_text_relative(problems_file, F, Pathnames__up(P));
		else WRITE_TO(problems_file, "%f", F);
		WRITE_TO(problems_file, "</p>");
	}
	DISCARD_TEXT(M)
	DISCARD_TEXT(kit)
}

#line 12 "inform7/core-module/Chapter 2/Calculus Problems.w"
void CalculusProblems__issue_problem(int err_no, parse_node *spec, wording W,
	kind *K1, kind *K2, binary_predicate *bp, tc_problem_kit *tck) {
	switch(err_no) {
		case BareKindVariable_CALCERROR:
			Problems__quote_source(1, current_sentence);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BareKindVariable));
			Problems__issue_problem_segment(
				"The sentence %1 seems to use a kind variable by its letter "
				"alone in the context of a noun, which Inform doesn't allow. "
				"It's fine to say 'if the noun is a K', for example, but "
				"not 'if K is number'. By putting 'a' or 'an' in front of the "
				"kind variable, you make clear that I'm supposed to perform "
				"matching against a description.");
			Problems__issue_problem_end();
			break;
		case ConstantFailed_CALCERROR:
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(spec));
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
			Problems__issue_problem_segment(
				"The sentence %1 seems to contain a value '%2' which I can't make "
				"any sense of.");
			Problems__issue_problem_end();
			break;
		case UnaryMisapplied_CALCERROR:
			Problems__quote_wording(4, W);
			Problems__quote_kind(5, K1);
			StandardProblems__tcp_problem(_p_(PM_AdjectiveMisapplied), tck,
				"that seems to involve applying the adjective '%4' to %5 - and I "
				"have no definition of it which would apply in that situation. "
				"(Try looking it up in the Lexicon part of the Phrasebook index "
				"to see what definition(s) '%4' has.)");
			break;
		case ComparisonFailed_CALCERROR:
			Problems__quote_kind(4, K1);
			Problems__quote_kind(5, K2);
			char *msg;
			if (((Kinds__eq(K1, K_time)) && (Kinds__eq(K2, K_time_period))) ||
				((Kinds__eq(K2, K_time)) && (Kinds__eq(K1, K_time_period))))
				msg = "that would mean comparing two kinds of value which cannot mix - "
					"%4 and %5 - so this must be incorrect. Note that 'time period', "
					"introduced in Inform in 2024, holds values like '10 minutes', "
					"and is not the same kind as 'time', which is for times of day "
					"like '6:12 PM'. (Before 2024, the same kind was used for both.)";
			else
				msg = "that would mean comparing two kinds of value which cannot mix - "
					"%4 and %5 - so this must be incorrect.";
			StandardProblems__tcp_problem(_p_(PM_ComparisonFailed), tck, msg);
			break;
		case BadUniversal1_CALCERROR:
			Problems__quote_kind(4, K1);
			StandardProblems__tcp_problem(_p_(PM_BadUniversal1), tck,
				"that asks whether something relates something, and in Inform 'to relate' "
				"means that a particular relation applies between two things. Here, though, "
				"we have %4 rather than the name of a relation.");
			break;
		case BadUniversal2_CALCERROR:
			Problems__quote_kind(4, K1);
			StandardProblems__tcp_problem(_p_(BelievedImpossible), tck,
				"that asks whether something relates something, and in Inform 'to relate' "
				"means that a particular relation applies between two things. Here, though, "
				"we have %4 rather than the combination of the two things.");
			break;
		case BinaryMisapplied1_CALCERROR:
			Problems__quote_kind(4, K1);
			Problems__quote_kind(5, K2);
			Problems__quote_relation(6, bp);
			StandardProblems__tcp_problem(_p_(PM_TypeCheckBP2a), tck,
				"that doesn't work because you use %6 with %4 instead of %5.");
			break;
		case BinaryMisapplied2_CALCERROR:
			Problems__quote_kind(4, K1);
			Problems__quote_kind(5, K2);
			Problems__quote_relation(6, bp);
			StandardProblems__tcp_problem(_p_(PM_TypeCheckBP2), tck,
				"that would mean applying %6 to kinds of value which do not "
				"fit - %4 and %5 - so this must be incorrect.");
			break;
		case KindMismatch_CALCERROR:
			Problems__quote_kind(4, K1);
			Problems__quote_kind(5, K2);
			StandardProblems__tcp_problem(_p_(PM_TypeCheckKind), tck,
				"%4 cannot be %5, so this must be incorrect.");
			break;
		default:
			internal_error("unknown calculus error");
	}
}

#line 12 "inform7/core-module/Chapter 2/Kinds Problems.w"
void KindsProblems__kinds_problem_handler(int err_no, parse_node *pn, text_stream *E,
	kind *K1, kind *K2) {
	switch (err_no) {
		case DimensionRedundant_KINDERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_DimensionRedundant),
				"multiplication rules can only be given once",
				"and this combination is already established.");
			break;
		case DimensionNotBaseKOV_KINDERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_DimensionNotBaseKOV),
				"multiplication rules can only involve simple kinds of value",
				"rather than complicated ones such as lists of other values.");
			break;
		case ImproperSubtraction_KINDERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ImproperSubtractionKOV),
				"we can only specify the result of one kind minus itself",
				"and moreover it has to be a dimensionless kind.");
			break;
		case NonDimensional_KINDERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NonDimensional),
				"multiplication rules can only be given between kinds of "
				"value which are known to be numerical",
				"and not all of these are. Saying something like 'Pressure is a "
				"kind of value.' is not enough - you may think 'pressure' ought "
				"to be numerical, but Inform doesn't know that yet. You need "
				"to add something like '100 Pa specifies a pressure.' before "
				"Inform will realise.");
			break;
		case UnitSequenceOverflow_KINDERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnitSequenceOverflow),
				"reading that sentence led me into calculating such a complicated "
				"kind of value that I ran out of memory",
				"which my programmer really didn't expect to happen. I think you "
				"must have made an awful lot of numerical kinds of value, and "
				"then specified how they multiply so that one of them became "
				"weirdly tricky. Can you simplify?");
			break;
		case DimensionsInconsistent_KINDERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_DimensionsInconsistent),
				"this is inconsistent with what is already known about those kinds of value",
				"all three of which already have well-established relationships - see the "
				"Kinds index for more.");
			break;
		case KindUnalterable_KINDERROR:
			Problems__quote_source(1, current_sentence);
			Problems__quote_source(2, pn);
			Problems__quote_kind(3, K1);
			Problems__quote_kind(4, K2);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_KindUnalterable));
			Problems__issue_problem_segment(
				"You wrote %1, but that seems to contradict %2, as %3 and %4 "
				"are incompatible. (If %3 were a kind of %4 or vice versa "
				"there'd be no problem, but they aren't.)");
			Problems__issue_problem_end();
			break;
		case KindsCircular_KINDERROR:
			Problems__quote_source(1, current_sentence);
			Problems__quote_source(2, pn);
			Problems__quote_kind(3, K1);
			Problems__quote_kind(4, K2);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_KindsCircular));
			Problems__issue_problem_segment(
				"You wrote %1, but that seems to contradict %2, as it would "
				"make a circularity with %3 and %4 each being kinds of the "
				"other.");
			Problems__issue_problem_end();
			break;
		case KindsCircular2_KINDERROR:
			Problems__quote_source(1, current_sentence);
			Problems__quote_source(2, pn);
			Problems__quote_kind(3, K1);
			Problems__quote_kind(4, K2);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_KindsCircular2));
			Problems__issue_problem_segment(
				"You wrote %1, but that seems to make %3 a kind of itself, which "
				"cannot make sense.");
			Problems__issue_problem_end();
			break;
		case LPCantScaleYet_KINDERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPCantScaleYet),
				"this tries to scale up or down a value which so far has no point of "
				"reference to scale from",
				"which is impossible.");
			break;
		case LPCantScaleTwice_KINDERROR:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LPCantScaleTwice),
				"this tries to specify the scaling for a kind of value whose "
				"scaling is already established",
				"which is impossible.");
			break;
		case NeptuneError_KINDERROR:
			Problems__quote_stream(1, E);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
			Problems__issue_problem_segment(
				"One of the so-called Neptune files used to configure the kinds of value "
				"built into Inform contained an error. Either there is something wrong with "
				"this installation of Inform, or new Neptune files are being tried out but "
				"do not yet work. Specifically: '%1'.");
			Problems__issue_problem_end();
			break;
		default: internal_error("unimplemented problem message");
	}
}

#line 116 "inform7/core-module/Chapter 2/Kinds Problems.w"
int language_element_NTMR(wording W, int *X, void **XP) {

#line 27 "inform7/core-module/Chapter 3/Plugin Calls.w"
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%W", W);
	compiler_feature *F = Features__from_name(T);
	DISCARD_TEXT(T)
	if (F) {
		if (F->active == FALSE) {
			*X = FALSE;*XP = F;;
		} else {
			*X = TRUE;*XP = F;;
		}
		return TRUE;
	}
	return FALSE;;
}

#line 55 "inform7/core-module/Chapter 3/Plugin Calls.w"
linked_list *plugin_rulebooks[NO_DEFINED_PLUG_VALUES+1]; 

#line 57 "inform7/core-module/Chapter 3/Plugin Calls.w"
void PluginCalls__start(void) {
	for (int i=0; i<=NO_DEFINED_PLUG_VALUES; i++)
		plugin_rulebooks[i] = NEW_LINKED_LIST(void);
}

#line 62 "inform7/core-module/Chapter 3/Plugin Calls.w"
void PluginCalls__plug(int code, int (*R)()) {
	if (code > NO_DEFINED_PLUG_VALUES) internal_error("not a plugin call");
	void *vR = (void *) R;
	ADD_TO_LINKED_LIST(vR, void, plugin_rulebooks[code]);
}

#line 121 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__production_line(int stage, int debugging, stopwatch_timer *timer) {
	PLUGINS_CALL(PRODUCTION_LINE_PLUG, stage, debugging, timer);
}

#line 134 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__act_on_special_NPs(parse_node *p) {
	PLUGINS_CALL(ACT_ON_SPECIAL_NPS_PLUG, p);
}

#line 145 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__detect_bodysnatching(inference_subject *body, int *snatcher,
	inference_subject **counterpart) {
	PLUGINS_CALL(DETECT_BODYSNATCHING_PLUG, body, snatcher, counterpart);
}

#line 160 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__intervene_in_assertion(parse_node *px, parse_node *py) {
	PLUGINS_CALL(INTERVENE_IN_ASSERTION_PLUG, px, py);
}

#line 170 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__creation(parse_node *px, parse_node *py) {
	PLUGINS_CALL(CREATION_PLUG, px, py);
}

#line 183 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__unusual_property_value(parse_node *py) {
	PLUGINS_CALL(UNUSUAL_PROPERTY_VALUE_PLUG, py);
}

#line 196 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__irregular_genitive(inference_subject *owner, text_stream *genitive,
	int *propriety) {
	PLUGINS_CALL(IRREGULAR_GENITIVE_IN_ASSEMBLY_PLUG, owner, genitive, propriety);
}

#line 210 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__make_special_meanings(void) {
	PLUGINS_CALLV(MAKE_SPECIAL_MEANINGS_PLUG);
}

#line 224 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__offered_property(kind *K, parse_node *owner, parse_node *what) {
	PLUGINS_CALL(OFFERED_PROPERTY_PLUG, K, owner, what);
}

#line 234 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__offered_specification(parse_node *owner, wording W) {
	PLUGINS_CALL(OFFERED_SPECIFICATION_PLUG, owner, W);
}

#line 247 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__refine_implicit_noun(parse_node *p) {
	PLUGINS_CALL(REFINE_IMPLICIT_NOUN_PLUG, p);
}

#line 258 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_assertion_notify(parse_node *p) {
	PLUGINS_CALL(NEW_ASSERTION_NOTIFY_PLUG, p);
}

#line 271 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__typecheck_equality(kind *K1, kind *K2) {
	PLUGINS_CALL(TYPECHECK_EQUALITY_PLUG, K1, K2);
}

#line 281 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__variable_set_warning(nonlocal_variable *q, parse_node *val) {
	PLUGINS_CALL(VARIABLE_VALUE_NOTIFY_PLUG, q, val);
}

#line 291 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_rule_defn_notify(imperative_defn *id, rule_family_data *rfd) {
	PLUGINS_CALL(NEW_RULE_DEFN_NOTIFY_PLUG, id, rfd);
}

#line 301 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_rcd_notify(id_runtime_context_data *rcd) {
	PLUGINS_CALL(NEW_RCD_NOTIFY_PLUG, rcd);
}

#line 315 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__compare_constant(parse_node *c1, parse_node *c2, int *rv) {
	PLUGINS_CALL(COMPARE_CONSTANT_PLUG, c1, c2, rv);
}

#line 327 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__compile_constant(value_holster *VH, kind *K, parse_node *spec) {
	PLUGINS_CALL(COMPILE_CONSTANT_PLUG, VH, K, spec);
}

#line 338 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__compile_condition(value_holster *VH, parse_node *spec) {
	PLUGINS_CALL(COMPILE_CONDITION_PLUG, VH, spec);
}

#line 351 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__more_specific(instance *I1, instance *I2) {
	PLUGINS_CALL(MORE_SPECIFIC_PLUG, I1, I2);
}

#line 364 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__parse_composite_NQs(wording *W, wording *DW,
	quantifier **quantifier_used, kind **some_kind) {
	PLUGINS_CALL(PARSE_COMPOSITE_NQS_PLUG, W, DW, quantifier_used, some_kind);
}

#line 377 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__complete_model(int stage) {
	PLUGINS_CALL(COMPLETE_MODEL_PLUG, stage);
}

#line 389 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__create_inference_subjects(void) {
	PLUGINS_CALLV(CREATE_INFERENCE_SUBJECTS_PLUG);
}

#line 401 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__default_appearance(inference_subject *infs, parse_node *txt) {
	PLUGINS_CALL(DEFAULT_APPEARANCE_PLUG, infs, txt);
}

#line 414 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__inference_drawn(inference *I, inference_subject *subj) {
	PLUGINS_CALL(INFERENCE_DRAWN_NOTIFY_PLUG, I, subj);
}

#line 425 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__name_to_early_infs(wording W, inference_subject **infs) {
	PLUGINS_CALL(NAME_TO_EARLY_INFS_PLUG, W, infs);
}

#line 440 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_base_kind_notify(kind *K, kind *super, text_stream *d, wording W) {
	PLUGINS_CALL(NEW_BASE_KIND_NOTIFY_PLUG, K, d, W);
}

#line 455 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_named_instance_notify(instance *nc) {
	PLUGINS_CALL(NEW_INSTANCE_NOTIFY_PLUG, nc);
}

#line 466 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_permission_notify(property_permission *pp) {
	PLUGINS_CALL(NEW_PERMISSION_NOTIFY_PLUG, pp);
}

#line 477 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_activity_notify(activity *act) {
	PLUGINS_CALL(NEW_ACTIVITY_NOTIFY_PLUG, act);
}

#line 488 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_property_notify(property *prn) {
	PLUGINS_CALL(NEW_PROPERTY_NOTIFY_PLUG, prn);
}

#line 499 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_subject_notify(inference_subject *subj) {
	PLUGINS_CALL(NEW_SUBJECT_NOTIFY_PLUG, subj);
}

#line 510 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_variable_notify(nonlocal_variable *q) {
	PLUGINS_CALL(NEW_VARIABLE_NOTIFY_PLUG, q);
}

#line 522 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__set_kind_notify(instance *I, kind *k) {
	PLUGINS_CALL(SET_KIND_NOTIFY_PLUG, I, k);
}

#line 538 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__set_subkind_notify(kind *sub, kind *super) {
	PLUGINS_CALL(SET_SUBKIND_NOTIFY_PLUG, sub, super);
}

#line 554 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__place_rule(rule *R, rulebook *original_owner, rulebook **new_owner) {
	PLUGINS_CALL(PLACE_RULE_PLUG, R, original_owner, new_owner);
}

#line 564 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__rule_placement_notify(rule *R, rulebook *original_owner, int side, rule *ref_rule) {
	PLUGINS_CALL(RULE_PLACEMENT_NOTIFY_PLUG, R, original_owner, side, ref_rule);
}

#line 573 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__compile_test_head(id_body *idb, rule *R, int *tests) {
	PLUGINS_CALL(COMPILE_TEST_HEAD_PLUG, idb, R, tests);
}

#line 582 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__compile_test_tail(id_body *idb, rule *R) {
	PLUGINS_CALL(COMPILE_TEST_TAIL_PLUG, idb, R);
}

#line 593 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__nonstandard_inline_annotation(int annot, parse_node *supplied) {
	PLUGINS_CALL(INLINE_ANNOTATION_PLUG, annot, supplied);
}

#line 607 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_action_notify(action_name *an) {
	PLUGINS_CALL(NEW_ACTION_NOTIFY_PLUG, an);
}

#line 619 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__divert_AP_clause_ID(shared_variable *stv, int *id) {
	*id = -1;
	PLUGINS_CALL(DIVERT_AP_CLAUSE_PLUG, stv, id);
}

#line 630 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__write_AP_clause_ID(OUTPUT_STREAM, int C) {
	PLUGINS_CALL(WRITE_AP_CLAUSE_ID_PLUG, OUT, C);
}

#line 641 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__aspect_of_AP_clause_ID(int C, int *A) {
	PLUGINS_CALL(ASPECT_OF_AP_CLAUSE_ID_PLUG, C, A);
}

#line 661 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__compare_AP_specificity(action_pattern *ap1, action_pattern *ap2,
	int *rv, int *ignore_in) {
	PLUGINS_CALL(COMPARE_AP_SPECIFICITY_PLUG, ap1, ap2, rv, ignore_in);
}

#line 672 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__new_action_variable_clause(action_pattern *ap, ap_clause *apoc) {
	PLUGINS_CALL(NEW_AP_CLAUSE_PLUG, ap, apoc);
}

#line 689 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__parse_AP_clause(action_name *an, anl_clause *c, int *bits) {
	PLUGINS_CALL(PARSE_AP_CLAUSE_PLUG, an, c, bits);
}

#line 705 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__validate_AP_clause(action_name *an, anl_clause *c, int *outcome) {
	PLUGINS_CALL(VALIDATE_AP_CLAUSE_PLUG, an, c, outcome);
}

#line 715 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__act_on_ANL_entry_options(anl_entry *entry, int entry_options, int *fail) {
	PLUGINS_CALL(ACT_ON_ANL_ENTRY_OPTIONS_PLUG, entry, entry_options, fail);
}

#line 726 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__set_pattern_match_requirements(action_pattern *ap, int *cpm,
	int needed[MAX_CPM_CLAUSES], ap_clause *needed_apoc[MAX_CPM_CLAUSES]) {
	PLUGINS_CALL(SET_PATTERN_MATCH_REQUIREMENTS_PLUG, ap, cpm, needed, needed_apoc);
}

#line 737 "inform7/core-module/Chapter 3/Plugin Calls.w"
int PluginCalls__compile_pattern_match_clause(action_pattern *ap, int cpmc) {
	PLUGINS_CALL(COMPILE_PATTERN_MATCH_CLAUSE_PLUG, ap, cpmc);
}
