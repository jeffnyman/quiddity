/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#if !defined(SUPPRESS_MAIN)
#line 15 "inform7/Chapter 1/Main.w"
int main(int argc, char *argv[]) {
	return Main__deputy(argc, argv);
}
#endif

#line 30 "inform7/Chapter 1/Main.w"
int silence_is_golden = FALSE;
int index_explicitly_set = FALSE, problems_explicitly_set = FALSE;
pathname *diagnostics_path = NULL;
text_stream *log_to_project = NULL;

#line 35 "inform7/Chapter 1/Main.w"
int Main__deputy(int argc, char *argv[]) {
	
{
#line 64 "inform7/Chapter 1/Main.w"
    
{
#line 69 "inform7/Chapter 1/Main.w"
	Foundation__start(argc, argv); 
	LiterateModule__start();
	WordsModule__start();
	InflectionsModule__start();
	SyntaxModule__start();
	LexiconModule__start();
	LinguisticsModule__start();
	KindsModule__start();
	CalculusModule__start();
	ProblemsModule__start();
	CoreModule__start();
	AssertionsModule__start();
	KnowledgeModule__start();
	ImperativeModule__start();
	RuntimeModule__start();
	ValuesModule__start();
	IFModule__start();
	MultimediaModule__start();
	HTMLModule__start();
	IndexModule__start();
	ArchModule__start();
	BytecodeModule__start();
	BuildingModule__start();
	PipelineModule__start();
	FinalModule__start();
	SupervisorModule__start();

}
#line 64 "inform7/Chapter 1/Main.w"
;
	Errors__set_internal_handler(&StandardProblems__internal_error_fn);
	Task__start_timers();

}
#line 36 "inform7/Chapter 1/Main.w"
;
	int proceed = Main__read_command_line(argc, argv);
	Pathnames__set_path_to_LP_resources(Nests__get_location(Supervisor__internal_if_set()));
	PluginCalls__start();
	if (proceed) {
		if (silence_is_golden)
			ProgressBar__enable_or_disable(FALSE); 
		else
			PRINT("Inform 7 v10.2.0 has started.\n", FALSE, TRUE);
		inform_project *proj = NULL;
		
{
#line 101 "inform7/Chapter 1/Main.w"
	inform_project *P;
	LOOP_OVER(P, inform_project) {
		if (proj) Problems__fatal("Multiple projects given on the command line");
		proj = P;
	}
	if ((proj) && (proj->stand_alone)) {
		if (index_explicitly_set == FALSE)
			Task__disable_or_enable_index(TRUE); 
		if (problems_explicitly_set == FALSE)
			Task__disable_or_enable_problems(TRUE); 
		ProgressBar__enable_or_disable(FALSE); 
		if (Log__get_debug_log_filename() == NULL)
			Log__set_aspect_from_command_line(TL_IS_10075, TRUE);
	}
	if (silence_is_golden) Task__disable_or_enable_problems(TRUE); 

}
#line 46 "inform7/Chapter 1/Main.w"
;
		
{
#line 124 "inform7/Chapter 1/Main.w"
	if (((proj) && (proj->stand_alone == FALSE)) || (Log__get_debug_log_filename())) {
		if (proj) {
			pathname *build_folder = Projects__build_path(proj);
			if (Pathnames__create_in_file_system(build_folder) == 0)
				Problems__fatal(
					"Unable to create Build folder for project: is it read-only?");
			filename *DF = Filenames__in(build_folder, TL_IS_10076);
			Log__set_debug_log_filename(DF);
		}
		Log__open();
		LOG("inform7 was called as:");
		for (int i=0; i<argc; i++) LOG(" %s", argv[i]);
		LOG("\n");
		CommandLine__play_back_log();
		if (Str__len(log_to_project) > 0)
			if (Log__set_aspect_from_command_line(log_to_project, FALSE) == FALSE)
				Problems__fatal("Unknown -log-to-project setting");
	}
	if (proj) {
		if (Task__problems_enabled()) {
			pathname *build_folder = Projects__build_path(proj);
			filename *PF = Filenames__in(build_folder, TL_IS_10077);
			StandardProblems__start_problems_report(PF);
		} else {
			StandardProblems__start_problems_report(NULL);
		}

		HTML__set_link_abbreviation_path(Projects__path(proj));
	}

}
#line 47 "inform7/Chapter 1/Main.w"
;
		
{
#line 160 "inform7/Chapter 1/Main.w"
	Supervisor__go_operational();
	if (proj) {
		InterSkill__echo_kit_building();
		Copies__build(STDOUT, proj->as_copy, BuildMethodology__stay_in_current_process());
		Task__stop_timers();
	}

}
#line 48 "inform7/Chapter 1/Main.w"
;
	}

	
{
#line 171 "inform7/Chapter 1/Main.w"
	if ((problem_count == 0) && (diagnostics_path)) {
		Main__write_diagnostics(
			TL_IS_10078, &Task__log_stopwatch);
		Main__write_diagnostics(
			TL_IS_10079, &Memory__log_statistics);
		Main__write_diagnostics(
			TL_IS_10080, &Main__log_task_syntax_tree);
		Main__write_diagnostics(
			TL_IS_10081, &Main__log_task_syntax_summary);
		Main__write_diagnostics(
			TL_IS_10082, &Instrumentation__log);
		Main__write_diagnostics(
			TL_IS_10083, &Main__log_preform_summary);
		Main__write_diagnostics(
			TL_IS_10084, &DocReferences__log_statistics);
		Main__write_diagnostics(
			TL_IS_10085, &VerbUsages__log_all);
		Main__write_diagnostics(
			TL_IS_10086, &FromLexicon__statistics);
		Main__write_diagnostics(
			TL_IS_10087, &Stock__log_all);
	}

}
#line 51 "inform7/Chapter 1/Main.w"
;
	if (proceed) 
{
#line 195 "inform7/Chapter 1/Main.w"
	if (silence_is_golden == FALSE) {
		ProblemBuffer__write_reports(FALSE);
		LOG("Total of %d files written as streams.\n", total_file_writes);
		Writers__log_escape_usage();
		WRITE_TO(STDOUT, "Inform 7 has finished.\n");
	}

}
#line 52 "inform7/Chapter 1/Main.w"
;
	if (problem_count > 0) ProblemSigils__exit(1);
	
{
#line 203 "inform7/Chapter 1/Main.w"
	WordsModule__end();
	InflectionsModule__end();
	SyntaxModule__end();
	LexiconModule__end();
	LinguisticsModule__end();
	KindsModule__end();
	CalculusModule__end();
	ProblemsModule__end();
	MultimediaModule__end();
	CoreModule__end();
	AssertionsModule__end();
	KnowledgeModule__end();
	ImperativeModule__end();
	RuntimeModule__end();
	ValuesModule__end();
	IFModule__end();
	IndexModule__end();
	HTMLModule__end();
	BytecodeModule__end();
	ArchModule__end();
	BuildingModule__end();
	PipelineModule__end();
	FinalModule__end();
	SupervisorModule__end();
	LiterateModule__end();
	Foundation__end(); 

}
#line 54 "inform7/Chapter 1/Main.w"
;
	return 0;
}

#line 231 "inform7/Chapter 1/Main.w"
void Main__write_diagnostics(text_stream *leafname, void (*write_fn)(void)) {
	filename *F = Filenames__in(diagnostics_path, leafname);
	text_stream diagnostics_file;
	if (STREAM_OPEN_TO_FILE(&diagnostics_file, F, ISO_ENC) == FALSE)
		internal_error("can't open diagnostics file");
	text_stream *save_DL = DL;
	DL = &diagnostics_file;
	Streams__enable_debugging(DL);
	(*write_fn)();
	DL = save_DL;
	STREAM_CLOSE(&diagnostics_file);
}

#line 244 "inform7/Chapter 1/Main.w"
void Main__log_task_syntax_tree(void) {
	Node__log_tree(DL, Task__syntax_tree()->root_node);
}

#line 248 "inform7/Chapter 1/Main.w"
void Main__log_preform_summary(void) {
	Instrumentation__log_nt(s_literal_NTM, TRUE);
}

#line 252 "inform7/Chapter 1/Main.w"
void Main__log_task_syntax_summary(void) {
	Node__summarise_tree(DL, Task__syntax_tree()->root_node);
}

#line 262 "inform7/Chapter 1/Main.w"
int Main__read_command_line(int argc, char *argv[]) {
	CommandLine__declare_heading(
		U"inform7: a compiler from source text to Inter code\n\n"
		U"Usage: inform7 [OPTIONS]\n");

	
{
#line 302 "inform7/Chapter 1/Main.w"
	CommandLine__begin_group(INFORM_TESTING_CLSG, TL_IS_10090);
	CommandLine__declare_boolean_switch(CRASHALL_CLSW, U"crash-all", 1,
		U"intentionally crash on Problem messages, for backtracing", FALSE);
	CommandLine__declare_boolean_switch(INDEX_CLSW, U"index", 1,
		U"produce an Index", TRUE);
	CommandLine__declare_boolean_switch(PROBLEMS_CLSW, U"problems", 1,
		U"produce (an HTML) Problems report page", TRUE);
	CommandLine__declare_boolean_switch(CENSUS_UPDATE_CLSW, U"census-update", 1,
		U"withdrawn: previously, 'update the extensions census'", TRUE);
	CommandLine__declare_boolean_switch(PROGRESS_CLSW, U"progress", 1,
		U"display progress percentages", TRUE);
	CommandLine__declare_boolean_switch(SIGILS_CLSW, U"sigils", 1,
		U"print Problem message sigils", FALSE);
	CommandLine__declare_boolean_switch(CHECK_RESOURCES_CLSW, U"resource-checking", 1,
		U"check that figures, sounds and similar resources exist at compile-time", TRUE);
	CommandLine__declare_boolean_switch(DIAGNOSTICS_CLSW, U"diagnostics", 2,
		U"if no problems occur, write diagnostics files to directory X", FALSE);
	CommandLine__declare_switch(REQUIRE_PROBLEM_CLSW, U"require-problem", 2,
		U"return 0 unless exactly this Problem message is generated");
	CommandLine__declare_switch(LOG_TO_PROJECT_CLSW, U"log-to-project", 2,
		U"like -log X, but writing the debugging log into the project");
	CommandLine__declare_switch(TEST_OUTPUT_CLSW, U"test-output", 2,
		U"write output of internal tests to file X");
	CommandLine__declare_boolean_switch(SILENCE_CLSW, U"silence", 1,
		U"practice 'silence is golden': print only Unix-style errors", FALSE);
	CommandLine__declare_boolean_switch(INBUILD_VERBOSE_CLSW, U"inbuild-verbose", 1,
		U"equivalent to -inbuild-verbosity=1", FALSE);
	CommandLine__declare_numerical_switch(INBUILD_VERBOSITY_CLSW, U"inbuild-verbosity", 1,
		U"how much inbuild should explain: lowest is 0 (default), highest is 3");
	CommandLine__end_group();

}
#line 267 "inform7/Chapter 1/Main.w"
;
	Supervisor__declare_options();

	int sub = CommandLine__read(argc, argv, NULL, &Main__switch, &Main__bareword);
	if (sub != NO_CLSUB) {
		if (shared_internal_nest == NULL) {
			pathname *path_to_inform = Pathnames__installation_path("INFORM7_PATH", TL_IS_10088);
			Supervisor__add_nest(Pathnames__down(path_to_inform, TL_IS_10089), INTERNAL_NEST_TAG);
		}
		Supervisor__optioneering_complete(NULL, TRUE, &CorePreform__load);
	}
	return (sub != NO_CLSUB)?TRUE:FALSE;
}

#line 337 "inform7/Chapter 1/Main.w"
void Main__switch(int id, int val, text_stream *arg, void *state) {
	switch (id) {
		case CRASHALL_CLSW: debugger_mode = val;
			ProblemSigils__crash_on_problems(val); break;
		case INDEX_CLSW:
			Task__disable_or_enable_index(val?FALSE:TRUE);
			Task__disable_or_enable_extensions_update(val?FALSE:TRUE);
			index_explicitly_set = TRUE; break;
		case PROBLEMS_CLSW: Task__disable_or_enable_problems(val?FALSE:TRUE);
			problems_explicitly_set = TRUE; break;
		case CENSUS_UPDATE_CLSW:
			WRITE_TO(STDOUT, "(ignoring -census-update and -no-census-update, "
				"which have been withdrawn)\n");
			break;
		case PROGRESS_CLSW: ProgressBar__enable_or_disable(val); break;
		case SIGILS_CLSW: ProblemSigils__echo_sigils(val); break;
		case REQUIRE_PROBLEM_CLSW: ProblemSigils__require(arg); break;
		case DIAGNOSTICS_CLSW: diagnostics_path = Pathnames__from_text(arg); break;
		case CHECK_RESOURCES_CLSW: ResourceFinder__set_mode(val); break;
		case TEST_OUTPUT_CLSW: InternalTests__set_file(Filenames__from_text(arg)); break;
		case LOG_TO_PROJECT_CLSW: log_to_project = Str__duplicate(arg); break;
		case SILENCE_CLSW: silence_is_golden = TRUE; break;
		case INBUILD_VERBOSE_CLSW: Supervisor__set_verbosity(1); break;
		case INBUILD_VERBOSITY_CLSW: Supervisor__set_verbosity(val); break;
	}
	Supervisor__option(id, val, arg, state);
}

#line 365 "inform7/Chapter 1/Main.w"
void Main__bareword(int id, text_stream *opt, void *state) {
	if (Str__is_whitespace(opt) == FALSE) {
		if (Str__get_last_char(opt) == FOLDER_SEPARATOR)
			Errors__fatal_with_text(
				"to compile a project in a directory, use '-project %S'", opt);
		filename *F = Filenames__from_text(opt);
		if (Supervisor__set_I7_source(F) == FALSE)
			Errors__fatal_with_text("unknown command line argument: %S (see -help)", opt);
	}
}

#line 376 "inform7/Chapter 1/Main.w"
int Main__silence_is_golden(void) {
	return silence_is_golden;
}
