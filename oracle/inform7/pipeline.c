/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 14 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
void PipelineModule__start(void) {
	
{
#line 24 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
	;

}
#line 15 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
;
	
{
#line 27 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
	;

}
#line 16 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
;
	
{
#line 37 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
	Log__declare_aspect(TEMPLATE_READING_DA,
		U"template reading", FALSE, FALSE);
	Log__declare_aspect(RESOLVING_CONDITIONAL_COMPILATION_DA,
		U"resolving conditional compilation", FALSE, FALSE);
	Log__declare_aspect(EXTERNAL_SYMBOL_RESOLUTION_DA,
		U"external symbol resolution", FALSE, FALSE);
	Log__declare_aspect(ELIMINATION_DA,
		U"code elimination", FALSE, FALSE);

}
#line 17 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
;
	
{
#line 47 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
	;

}
#line 18 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
;
}
void PipelineModule__end(void) {
}

#line 54 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
inter_architecture *architecture_set_at_command_line = NULL;
int PipelineModule__set_architecture(text_stream *name) {
	architecture_set_at_command_line = Architectures__from_codename(name);
	if (architecture_set_at_command_line) return TRUE;
	return FALSE;
}

#line 61 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
void PipelineModule__set_architecture_to(inter_architecture *A) {
	architecture_set_at_command_line = A;
}

#line 65 "inter/pipeline-module/Chapter 1/Pipeline Module.w"
inter_architecture *PipelineModule__get_architecture(void) {
	return architecture_set_at_command_line;
}

#line 21 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
inter_pipeline *ParsingPipelines__new_pipeline(dictionary *D, linked_list *L, pathname *local) {
	inter_pipeline *S = CREATE(inter_pipeline);
	S->variables = D;
	S->steps = NEW_LINKED_LIST(pipeline_step);
	S->erroneous = FALSE;
	S->search_list = L;
	S->local = local;
	S->run_depth = 0;
	RunningPipelines__clean_pipeline(S);
	return S;
}

#line 49 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
pipeline_step *ParsingPipelines__new_step(inter_pipeline *pipeline) {
	pipeline_step *step = CREATE(pipeline_step);
	step->pipeline = pipeline;
	step->step_stage = NULL;
	step->step_argument = NULL;
	step->package_URL_argument = NULL;
	step->tree_argument = 0;
	step->generator_argument = NULL;
	step->take_generator_argument_from_VM = FALSE;
	RunningPipelines__clean_step(step);
	return step;
}

#line 83 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
pipeline_stage *ParsingPipelines__new_stage(text_stream *name,
	int (*X)(struct pipeline_step *), int arg, int tr) {
	pipeline_stage *stage = CREATE(pipeline_stage);
	stage->stage_name = Str__duplicate(name);
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wcast-function-type-strict"
	stage->execute = (int (*)(void *)) X;
#pragma clang diagnostic pop
	stage->stage_arg = arg;
	stage->takes_tree = tr;
	return stage;
}

#line 99 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
int ParsingPipelines__will_read_a_file(pipeline_step *step) {
	if ((step->step_stage->stage_arg == FILE_STAGE_ARG) ||
		(step->step_stage->stage_arg == EXT_FILE_STAGE_ARG)) return TRUE;
	return FALSE;
}

#line 105 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
int ParsingPipelines__will_write_a_file(pipeline_step *step) {
	if ((step->step_stage->stage_arg == TEXT_OUT_STAGE_ARG) ||
		(step->step_stage->stage_arg == OPTIONAL_TEXT_OUT_STAGE_ARG) ||
		(step->step_stage->stage_arg == EXT_TEXT_OUT_STAGE_ARG)) return TRUE;
	return FALSE;
}

#line 118 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
inter_pipeline *ParsingPipelines__from_file(filename *F, dictionary *D,
	linked_list *search_list) {
	inter_pipeline *S = ParsingPipelines__new_pipeline(D, search_list, Filenames__up(F));
	TextFiles__read(F, FALSE, "can't open inter pipeline file",
		TRUE, ParsingPipelines__scan_line, NULL, (void *) S);
	if (S->erroneous) return NULL;
	return S;
}

#line 127 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
void ParsingPipelines__scan_line(text_stream *line, text_file_position *tfp, void *X) {
	inter_pipeline *S = (inter_pipeline *) X;
	ParsingPipelines__parse_line(S, line, tfp);
}

#line 132 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
inter_pipeline *ParsingPipelines__from_text(text_stream *instructions, dictionary *D) {
	inter_pipeline *S = ParsingPipelines__new_pipeline(D, NULL, NULL);
	ParsingPipelines__parse_line(S, instructions, NULL);
	if (S->erroneous) return NULL;
	return S;
}

#line 144 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
void ParsingPipelines__parse_line(inter_pipeline *pipeline, text_stream *instructions,
	text_file_position *tfp) {
	TEMPORARY_TEXT(T)
	LOOP_THROUGH_TEXT(P, instructions)
		if (Characters__is_babel_whitespace(Str__get(P)))
			PUT_TO(T, ' ');
		else
			PUT_TO(T, Str__get(P));
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, T, U" *(%c+?) *,+ *(%c*?) *")) {
		ParsingPipelines__parse_instruction(pipeline, mr.exp[0], tfp);
		Str__copy(T, mr.exp[1]);
	}
	if (Regexp__match(&mr, T, U" *(%c+?) *"))
		ParsingPipelines__parse_instruction(pipeline, mr.exp[0], tfp);
	Regexp__dispose_of(&mr);
	DISCARD_TEXT(T)
}

#line 169 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
void ParsingPipelines__parse_instruction(inter_pipeline *pipeline, text_stream *T,
	text_file_position *tfp) {
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, T, U"!%c*")) {
		;
	} else if (Regexp__match(&mr, T, U"run pipeline (%c*)")) {
		filename *F = NULL;
		#ifdef SUPERVISOR_MODULE
		F = InterSkill__filename_of_pipeline(mr.exp[0], pipeline->search_list);
		#endif
		if (F == NULL) {
			text_stream *leafname = Str__new();
			WRITE_TO(leafname, "%S.interpipeline", mr.exp[0]);
			F = Filenames__in(pipeline->local, leafname);
		}
		if (F == NULL) {
			PipelineErrors__syntax_with(tfp, T,
				"unable to find the pipeline '%S'", mr.exp[0]);
			pipeline->erroneous = TRUE;
		} else {
			if (pipeline->run_depth++ > 100) {
				PipelineErrors__syntax_with(tfp, T,
					"pipeline seems to have become circular: '%S'", mr.exp[0]);
				pipeline->erroneous = TRUE;
			} else {
				TextFiles__read(F, FALSE, "can't open inter pipeline file",
					TRUE, ParsingPipelines__scan_line, NULL, (void *) pipeline);
			}
			pipeline->run_depth--;
		}
	} else {
		pipeline_step *ST = ParsingPipelines__parse_step(pipeline, T, tfp);
		if (ST) ADD_TO_LINKED_LIST(ST, pipeline_step, pipeline->steps);
		else pipeline->erroneous = TRUE;
	}
	Regexp__dispose_of(&mr);
}

#line 213 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
pipeline_step *ParsingPipelines__parse_step(inter_pipeline *pipeline, text_stream *S,
	text_file_position *tfp) {
	dictionary *D = pipeline->variables;
	pipeline_step *step = ParsingPipelines__new_step(pipeline);
	text_stream *syntax = Str__duplicate(S);
	match_results mr = Regexp__create_mr();

	int allow_unknown = FALSE;
	if (Regexp__match(&mr, S, U"optionally-%c+")) allow_unknown = TRUE;

	int left_arrow_used = FALSE;
	if (Regexp__match(&mr, S,      U"(%c+?) *<- *(%c*)"))       
{
#line 240 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
	if (Str__len(mr.exp[1]) > 0) {
		step->step_argument = ParsingPipelines__text_arg(mr.exp[1], D, tfp, syntax, allow_unknown);
		if (step->step_argument == NULL) return NULL;
	} else {
		PipelineErrors__syntax(tfp, syntax, "no source to right of arrow");
		return NULL;
	}
	Str__copy(S, mr.exp[0]);
	left_arrow_used = TRUE;

}
#line 224 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"

	else if (Regexp__match(&mr, S, U"(%c+?) (%C+) *-> *(%c*)")) 
{
#line 251 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
	code_generator *cgt = Generators__find(mr.exp[1]);
	if (cgt == NULL) {
		PipelineErrors__syntax_with(tfp, syntax,
			"no such code generation format as '%S'", mr.exp[1]);
		return NULL;
	} else {
		step->generator_argument = cgt;
	}
	step->step_argument = ParsingPipelines__text_arg(mr.exp[2], D, tfp, syntax, allow_unknown);
	if (step->step_argument == NULL) return NULL;
	Str__copy(S, mr.exp[0]);

}
#line 225 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"

	else if (Regexp__match(&mr, S, U"(%c+?) *-> *(%c*)"))       
{
#line 264 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
	step->generator_argument = NULL;
	step->take_generator_argument_from_VM = TRUE;
	step->step_argument = ParsingPipelines__text_arg(mr.exp[1], D, tfp, syntax, allow_unknown);
	if (step->step_argument == NULL) return NULL;
	Str__copy(S, mr.exp[0]);

}
#line 226 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
;

	if (Regexp__match(&mr, S,      U"(%C+?) (%d)"))             
{
#line 271 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
	step->tree_argument = Str__atoi(mr.exp[1], 0);
	Str__copy(S, mr.exp[0]);

}
#line 228 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"

	else if (Regexp__match(&mr, S, U"(%C+?) (%d):(%c*)"))       
{
#line 275 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
	step->tree_argument = Str__atoi(mr.exp[1], 0);
	if (Str__len(mr.exp[2]) > 0) {
		step->package_URL_argument =
			ParsingPipelines__text_arg(mr.exp[2], D, tfp, syntax, allow_unknown);
		if (step->package_URL_argument == NULL) return NULL;
	}
	Str__copy(S, mr.exp[0]);

}
#line 229 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"

	else if (Regexp__match(&mr, S, U"(%C+?) (%c+)"))            
{
#line 284 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
	step->package_URL_argument =
		ParsingPipelines__text_arg(mr.exp[1], D, tfp, syntax, allow_unknown);
	if (step->package_URL_argument == NULL) return NULL;
	Str__copy(S, mr.exp[0]);

}
#line 230 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
;

	step->step_stage = ParsingPipelines__parse_stage(S);
	
{
#line 290 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
	if (step->step_stage == NULL) {
		PipelineErrors__syntax_with(tfp, syntax, "no such stage as '%S'", S);
		return NULL;
	}
	if (step->step_stage->takes_tree) {
		if (left_arrow_used == FALSE) {
			PipelineErrors__syntax(tfp, syntax,
				"this stage should take a left arrow and a source");
			return NULL;
		}
	} else {
		if (left_arrow_used) {
			PipelineErrors__syntax(tfp, syntax,
				"this stage should not take a left arrow and a source");
			return NULL;
		}
	}

}
#line 233 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
;

	Regexp__dispose_of(&mr);
	return step;
}

#line 313 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
text_stream *ParsingPipelines__text_arg(text_stream *from, dictionary *D,
	text_file_position *tfp, text_stream *syntax, int allow_unknown) {
	if (Str__get_first_char(from) == '*') {
		text_stream *find = Dictionaries__get_text(D, from);
		if (find) return Str__duplicate(find);
		if (allow_unknown == FALSE) {
			PipelineErrors__syntax_with(tfp, syntax,
				"no such pipeline variable as '%S'", from);
		} else {
			return TL_IS_6520;
		}
	}
	return Str__duplicate(from);
}

#line 333 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
pipeline_stage *ParsingPipelines__parse_stage(text_stream *from) {
	static int stages_made = FALSE;
	if (stages_made == FALSE) {
		stages_made = TRUE;
		SimpleStages__create_pipeline_stages();
		CodeGen__create_pipeline_stage();
		NewStage__create_pipeline_stage();
		LoadBinaryKitsStage__create_pipeline_stage();
		CompileSplatsStage__create_pipeline_stage();
		DetectIndirectCallsStage__create_pipeline_stage();
		EliminateRedundantMatterStage__create_pipeline_stage();
		ShortenWiringStage__create_pipeline_stage();
		EliminateRedundantLabelsStage__create_pipeline_stage();
		EliminateRedundantOperationsStage__create_pipeline_stage();
		MakeSynopticModuleStage__create_pipeline_stage();
		ParsingStages__create_pipeline_stage();
		ResolveConditionalsStage__create_pipeline_stage();
		ReconcileVerbsStage__create_pipeline_stage();
		MakeIdentifiersUniqueStage__create_pipeline_stage();
		IndexStage__create_pipeline_stage();
	}
	pipeline_stage *stage;
	LOOP_OVER(stage, pipeline_stage)
		if (Str__eq(from, stage->stage_name))
			return stage;
	return NULL;
}

#line 368 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
dictionary *ParsingPipelines__basic_dictionary(text_stream *leafname) {
	dictionary *D = Dictionaries__new(16, TRUE);
	if (Str__len(leafname) > 0) Str__copy(Dictionaries__create_text(D, TL_IS_6521), leafname);
	Str__copy(Dictionaries__create_text(D, TL_IS_6522), TL_IS_6523);
	return D;
}

#line 379 "inter/pipeline-module/Chapter 2/Parsing Pipelines.w"
void ParsingPipelines__write_step(OUTPUT_STREAM, pipeline_step *step) {
	WRITE("%S", step->step_stage->stage_name);
	if (step->step_stage->stage_arg != NO_STAGE_ARG) {
		if (step->tree_argument > 0) {
			WRITE(" %d", step->tree_argument);
			if (Str__len(step->package_URL_argument) > 0)
				WRITE(":%S", step->package_URL_argument);
		} else {
			if (Str__len(step->package_URL_argument) > 0)
				WRITE(" %S", step->package_URL_argument);
		}
		if (step->step_stage->takes_tree)
			WRITE(" <- %S", step->step_argument);
		if (step->generator_argument)
			WRITE(" %S -> %S",
				step->generator_argument->generator_name, step->step_argument);
	}
}

#line 17 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
void RunningPipelines__clean_pipeline(inter_pipeline *pl) {
	pl->ephemera.memory_repository = NULL;
	for (int i=0; i<10; i++) {
		pl->ephemera.trees[i] = NULL;
		pl->ephemera.assimilation_modules[i] = NULL;
		pl->ephemera.replacements_list[i] = NEW_LINKED_LIST(text_stream);
	}
}

#line 42 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
void RunningPipelines__clean_step(pipeline_step *step) {
	step->ephemera.parsed_filename = NULL;
	step->ephemera.to_stream = NULL;
	step->ephemera.to_debugging_log = FALSE;
	step->ephemera.from_memory = FALSE;
	step->ephemera.the_kit = NULL;
	step->ephemera.tree = NULL;
	step->ephemera.pipeline = NULL;
	step->ephemera.requirements_list = NEW_LINKED_LIST(attachment_instruction);
	step->ephemera.for_VM = NULL;
	step->ephemera.package_argument = NULL;
	for (int i=0; i<MAX_RPSYM; i++) {
		step->ephemera.cached_symbols_fetched[i] = FALSE;
		step->ephemera.cached_symbols[i] = NULL;
	}
}

#line 63 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
pipeline_step *currently_running_pipeline_step = NULL;

#line 65 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
void RunningPipelines__run(pathname *P, inter_pipeline *S, inter_tree *I,
	pathname *the_kit, linked_list *requirements_list, target_vm *VM, int tracing) {
	if (S == NULL) return;
	if (I) S->ephemera.memory_repository = I;
	stopwatch_timer *within = NULL;
	#ifdef CORE_MODULE
	within = inform7_timer;
	#endif
	stopwatch_timer *pipeline_timer =
		Time__start_stopwatch(within, TL_IS_6524);
	int step_count = 0, step_total = LinkedLists__len(S->steps);
	int active = TRUE;
	stopwatch_timer *prep_timer = NULL;
	pipeline_step *step;
	LOOP_OVER_LINKED_LIST(step, pipeline_step, S->steps)
		if (active)
			
{
#line 86 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	currently_running_pipeline_step = step;
	if (prep_timer == NULL)
		prep_timer = Time__start_stopwatch(pipeline_timer, TL_IS_6525);
	else
		Time__resume_stopwatch(prep_timer);
	
{
#line 106 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	RunningPipelines__clean_step(step);
	step->ephemera.the_kit = the_kit;
	if (S->ephemera.trees[step->tree_argument] == NULL) {
		S->ephemera.trees[step->tree_argument] = InterTree__new();
		S->ephemera.assimilation_modules[step->tree_argument] = NULL;
	}
	inter_tree *I = S->ephemera.trees[step->tree_argument];
	if (I == NULL) {
		PipelineErrors__error(step, "no Inter tree to apply this step to");
		active = FALSE;
	}
	step->ephemera.tree = I;
	step->ephemera.pipeline = S;
	step->ephemera.requirements_list = requirements_list;
	step->ephemera.for_VM = VM;
	if ((VM) && (step->take_generator_argument_from_VM)) {
		step->generator_argument = Generators__find_for(VM);
		if (step->generator_argument == NULL) {
			PipelineErrors__error(step, "unable to guess a suitable code-generator");
			active = FALSE;
		}
	}
	step->ephemera.package_argument = NULL;
	if (Str__len(step->package_URL_argument) > 0) {
		step->ephemera.package_argument =
			InterPackage__from_URL(step->ephemera.tree, step->package_URL_argument);
		if (step->ephemera.package_argument == NULL) {
			PipelineErrors__error_with(step,
				"pipeline step applied to package which does not exist: '%S'",
				step->package_URL_argument);
			active = FALSE;
		}
	}

}
#line 91 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
	Time__stop_stopwatch(prep_timer);
	TEMPORARY_TEXT(STAGE_NAME)
	WRITE_TO(STAGE_NAME, "step %d/%d: ", ++step_count, step_total);
	ParsingPipelines__write_step(STAGE_NAME, step);
	Log__new_stage(STAGE_NAME);
	if (tracing) WRITE_TO(STDOUT, "%S\n", STAGE_NAME);
	stopwatch_timer *step_timer =
		Time__start_stopwatch(pipeline_timer, STAGE_NAME);
	DISCARD_TEXT(STAGE_NAME)
	if (active) 
{
#line 141 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	if (ParsingPipelines__will_write_a_file(step)) {
		if (Str__len(step->step_argument) == 0) {
			if (step->step_stage->stage_arg != OPTIONAL_TEXT_OUT_STAGE_ARG) {
				PipelineErrors__error(step, "no filename given in pipeline step");
				active = FALSE;
			}
		} else {
			if (Str__eq(step->step_argument, TL_IS_6526)) {
				step->ephemera.to_stream = DL;
				
{
#line 204 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	active = (*(step->step_stage->execute))(step);

}
#line 150 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
			} else if (Str__eq(step->step_argument, TL_IS_6527)) {
				step->ephemera.to_stream = STDOUT;
				
{
#line 204 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	active = (*(step->step_stage->execute))(step);

}
#line 153 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
			} else {
				
{
#line 190 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	int contains_slash = FALSE;
	LOOP_THROUGH_TEXT(pos, step->step_argument)
		if (Str__get(pos) == '/')
			contains_slash = TRUE;
	if (contains_slash) step->ephemera.parsed_filename =
		Filenames__from_text(step->step_argument);
	else step->ephemera.parsed_filename =
		Filenames__in(P, step->step_argument);

}
#line 155 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
				text_stream text_output_struct;
				text_stream *T = &text_output_struct;
				if (STREAM_OPEN_TO_FILE(T, step->ephemera.parsed_filename, UTF8_ENC) == FALSE) {
					PipelineErrors__error(step, "unable to open file named in pipeline step");
					active = FALSE;
				} else {
					step->ephemera.to_stream = T;
					
{
#line 204 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	active = (*(step->step_stage->execute))(step);

}
#line 163 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
					STREAM_CLOSE(T);
				}
			}
		}
	} else if (ParsingPipelines__will_read_a_file(step)) {
		if (Str__len(step->step_argument) == 0) {
			PipelineErrors__error(step, "no filename given in pipeline step");
			active = FALSE;
		} else if (Str__eq(step->step_argument, TL_IS_6528)) {
			if (Str__eq(step->step_stage->stage_name, TL_IS_6529) == FALSE) {
				PipelineErrors__error(step, "'*memory' can be used only on reads");
				active = FALSE;
			} else {
				S->ephemera.trees[step->tree_argument] =
					S->ephemera.memory_repository;
				
			}
		} else {
			
{
#line 190 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	int contains_slash = FALSE;
	LOOP_THROUGH_TEXT(pos, step->step_argument)
		if (Str__get(pos) == '/')
			contains_slash = TRUE;
	if (contains_slash) step->ephemera.parsed_filename =
		Filenames__from_text(step->step_argument);
	else step->ephemera.parsed_filename =
		Filenames__in(P, step->step_argument);

}
#line 182 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
			
{
#line 204 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	active = (*(step->step_stage->execute))(step);

}
#line 183 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
		}
	} else {
		
{
#line 204 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
	active = (*(step->step_stage->execute))(step);

}
#line 186 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
	}

}
#line 101 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
	Time__stop_stopwatch(step_timer);
	currently_running_pipeline_step = NULL;

}
#line 81 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
;
	Time__stop_stopwatch(pipeline_timer);
}

#line 211 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
pipeline_step *RunningPipelines__current_step(void) {
	return currently_running_pipeline_step;
}

#line 255 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
inter_symbol *RunningPipelines__get_symbol(pipeline_step *step, int id) {
	if ((id < 0) || (id >= MAX_RPSYM)) internal_error("bad ID");
	if (step == NULL) internal_error("no step");
	inter_tree *I = step->ephemera.tree;
	if (step->ephemera.cached_symbols_fetched[id] == FALSE) {
		step->ephemera.cached_symbols_fetched[id] = TRUE;
		switch (id) {
			case code_ptype_RPSYM:
				step->ephemera.cached_symbols[code_ptype_RPSYM] =
					LargeScale__package_type(I, TL_IS_6530); break;
			case plain_ptype_RPSYM:
				step->ephemera.cached_symbols[plain_ptype_RPSYM] =
					LargeScale__package_type(I, TL_IS_6531); break;
			case submodule_ptype_RPSYM:
				step->ephemera.cached_symbols[submodule_ptype_RPSYM] =
					LargeScale__package_type(I, TL_IS_6532); break;
			case function_ptype_RPSYM:
				step->ephemera.cached_symbols[function_ptype_RPSYM] =
					LargeScale__package_type(I, TL_IS_6533); break;
			case action_ptype_RPSYM:
				step->ephemera.cached_symbols[action_ptype_RPSYM] =
					LargeScale__package_type(I, TL_IS_6534); break;
			case command_ptype_RPSYM:
				step->ephemera.cached_symbols[command_ptype_RPSYM] =
					LargeScale__package_type(I, TL_IS_6535); break;
			case property_ptype_RPSYM:
				step->ephemera.cached_symbols[property_ptype_RPSYM] =
					LargeScale__package_type(I, TL_IS_6536); break;
			case to_phrase_ptype_RPSYM:
				step->ephemera.cached_symbols[to_phrase_ptype_RPSYM] =
					LargeScale__package_type(I, TL_IS_6537); break;

			case object_kind_RPSYM:
				step->ephemera.cached_symbols[object_kind_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6538); break;
			case direction_kind_RPSYM:
				step->ephemera.cached_symbols[direction_kind_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6539); break;

			case verb_directive_meta_RPSYM:
				step->ephemera.cached_symbols[verb_directive_meta_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6540); break;
			case verb_directive_noun_filter_RPSYM:
				step->ephemera.cached_symbols[verb_directive_noun_filter_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6541); break;
			case verb_directive_scope_filter_RPSYM:
				step->ephemera.cached_symbols[verb_directive_scope_filter_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6542); break;
			case verb_directive_reverse_RPSYM:
				step->ephemera.cached_symbols[verb_directive_reverse_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6543); break;
			case verb_directive_slash_RPSYM:
				step->ephemera.cached_symbols[verb_directive_slash_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6544); break;
			case verb_directive_divider_RPSYM:
				step->ephemera.cached_symbols[verb_directive_divider_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6545); break;
			case verb_directive_result_RPSYM:
				step->ephemera.cached_symbols[verb_directive_result_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6546); break;
			case verb_directive_special_RPSYM:
				step->ephemera.cached_symbols[verb_directive_special_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6547); break;
			case verb_directive_number_RPSYM:
				step->ephemera.cached_symbols[verb_directive_number_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6548); break;
			case verb_directive_noun_RPSYM:
				step->ephemera.cached_symbols[verb_directive_noun_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6549); break;
			case verb_directive_multi_RPSYM:
				step->ephemera.cached_symbols[verb_directive_multi_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6550); break;
			case verb_directive_multiinside_RPSYM:
				step->ephemera.cached_symbols[verb_directive_multiinside_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6551); break;
			case verb_directive_multiheld_RPSYM:
				step->ephemera.cached_symbols[verb_directive_multiheld_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6552); break;
			case verb_directive_held_RPSYM:
				step->ephemera.cached_symbols[verb_directive_held_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6553); break;
			case verb_directive_creature_RPSYM:
				step->ephemera.cached_symbols[verb_directive_creature_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6554); break;
			case verb_directive_topic_RPSYM:
				step->ephemera.cached_symbols[verb_directive_topic_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6555); break;
			case verb_directive_multiexcept_RPSYM:
				step->ephemera.cached_symbols[verb_directive_multiexcept_RPSYM] =
				LargeScale__find_symbol_in_tree(I, TL_IS_6556); break;
		}
	}
	return step->ephemera.cached_symbols[id];
}

#line 356 "inter/pipeline-module/Chapter 2/Running Pipelines.w"
inter_symbol *RunningPipelines__ensure_symbol(pipeline_step *step, int id,
	text_stream *identifier) {
	inter_tree *I = step->ephemera.tree;
	inter_symbol *S = RunningPipelines__get_symbol(step, id);
	if (S) return S;
	step->ephemera.cached_symbols[id] = Wiring__plug(I, identifier);
	return step->ephemera.cached_symbols[id];
}

#line 8 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
void PipelineErrors__syntax(text_file_position *tfp, text_stream *syntax,
	char *erm) {
	#ifdef CORE_MODULE
	
{
#line 37 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
	do_not_locate_problems = TRUE;
	Problems__issue_problem_begin(NULL, erm);
	Problems__issue_problem_segment(
		"I was nearly done, and about to run through the 'pipeline' of "
		"code-generation steps, but it turned out to have a syntax error. "
		"(The built-in pipelines do not have syntax errors, so this must be "
		"because you are experimenting with a non-standard pipeline,) "
		"Specifically:");
	Problems__issue_problem_end();

}
#line 11 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
;
	TEMPORARY_TEXT(full)
	WRITE_TO(full, "%s", erm);
	
{
#line 48 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
	Problems__issue_problem_begin(Task__syntax_tree(), "****");
	int N = tfp->line_count;
	Problems__quote_number(1, &N);
	Problems__quote_stream(2, syntax);
	Problems__quote_stream_tinted_red(3, full);
	Problems__issue_problem_begin(Task__syntax_tree(), "****");
	Problems__issue_problem_segment("Line %1 '%2': %3");
	Problems__issue_problem_end();
	do_not_locate_problems = FALSE;

}
#line 14 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
;
	DISCARD_TEXT(full)
	#endif
	#ifndef CORE_MODULE
	Errors__in_text_file(erm, tfp);
	#endif
}

#line 22 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
void PipelineErrors__syntax_with(text_file_position *tfp, text_stream *syntax,
	char *erm, text_stream *quoted) {
	TEMPORARY_TEXT(full)
	WRITE_TO(full, erm, quoted);
	#ifdef CORE_MODULE
	
{
#line 37 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
	do_not_locate_problems = TRUE;
	Problems__issue_problem_begin(NULL, erm);
	Problems__issue_problem_segment(
		"I was nearly done, and about to run through the 'pipeline' of "
		"code-generation steps, but it turned out to have a syntax error. "
		"(The built-in pipelines do not have syntax errors, so this must be "
		"because you are experimenting with a non-standard pipeline,) "
		"Specifically:");
	Problems__issue_problem_end();

}
#line 27 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
;
	
{
#line 48 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
	Problems__issue_problem_begin(Task__syntax_tree(), "****");
	int N = tfp->line_count;
	Problems__quote_number(1, &N);
	Problems__quote_stream(2, syntax);
	Problems__quote_stream_tinted_red(3, full);
	Problems__issue_problem_begin(Task__syntax_tree(), "****");
	Problems__issue_problem_segment("Line %1 '%2': %3");
	Problems__issue_problem_end();
	do_not_locate_problems = FALSE;

}
#line 28 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
;
	#endif
	#ifndef CORE_MODULE
	Errors__in_text_file_S(full, tfp);
	#endif
	DISCARD_TEXT(full)
}

#line 61 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
void PipelineErrors__error(pipeline_step *step, char *erm) {
	#ifdef CORE_MODULE
	
{
#line 92 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
	do_not_locate_problems = TRUE;
	Problems__issue_problem_begin(NULL, erm);
	Problems__issue_problem_segment(
		"Something went wrong late in compilation, when working through the "
		"'pipeline' of code-generation steps. (This should not normally happen "
		"unless your source text is making use of '(-' and '-)' and getting "
		"that wrong, or unless you are experimenting with non-standard pipelines.) "
		"The pipeline looks like so:");
	Problems__issue_problem_end();

}
#line 63 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
;
	TEMPORARY_TEXT(full)
	WRITE_TO(full, "%s", erm);
	Problems__quote_stream(1, full);
	DISCARD_TEXT(full)
	
{
#line 103 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
	if (step) {
		inter_pipeline *pipeline = step->pipeline;
		pipeline_step *some_step;
		int N = 1;
		LOOP_OVER_LINKED_LIST(some_step, pipeline_step, pipeline->steps) {
			TEMPORARY_TEXT(description)
			ParsingPipelines__write_step(description, some_step);
			Problems__issue_problem_begin(Task__syntax_tree(), "****");
			Problems__quote_number(1, &N);
			if (some_step == step) {
				Problems__quote_stream_tinted_red(2, description);
				Problems__issue_problem_segment("%1. %2");
			} else {
				Problems__quote_stream_tinted_green(2, description);
				Problems__issue_problem_segment("%1. %2");
			}
			DISCARD_TEXT(description)
			Problems__issue_problem_end();
			if (some_step == step) {
				Problems__issue_problem_begin(Task__syntax_tree(), "****");
				Problems__quote_stream(1, full);
				Problems__issue_problem_segment("Problem: %1");
				Problems__issue_problem_end();
			}
			N++;
		}
	}
	do_not_locate_problems = FALSE;
	if (Log__aspect_switched_on(INTER_DA))
		TextualInter__write(DL, Emit__tree(), NULL);

}
#line 68 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
;
	#endif
	#ifndef CORE_MODULE
	Errors__fatal(erm);
	exit(1);
	#endif
}

#line 76 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
void PipelineErrors__error_with(pipeline_step *step, char *erm, text_stream *quoted) {
	#ifdef CORE_MODULE
	
{
#line 92 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
	do_not_locate_problems = TRUE;
	Problems__issue_problem_begin(NULL, erm);
	Problems__issue_problem_segment(
		"Something went wrong late in compilation, when working through the "
		"'pipeline' of code-generation steps. (This should not normally happen "
		"unless your source text is making use of '(-' and '-)' and getting "
		"that wrong, or unless you are experimenting with non-standard pipelines.) "
		"The pipeline looks like so:");
	Problems__issue_problem_end();

}
#line 78 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
;
	TEMPORARY_TEXT(full)
	WRITE_TO(full, erm, quoted);
	Problems__quote_stream(1, full);
	
{
#line 103 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
	if (step) {
		inter_pipeline *pipeline = step->pipeline;
		pipeline_step *some_step;
		int N = 1;
		LOOP_OVER_LINKED_LIST(some_step, pipeline_step, pipeline->steps) {
			TEMPORARY_TEXT(description)
			ParsingPipelines__write_step(description, some_step);
			Problems__issue_problem_begin(Task__syntax_tree(), "****");
			Problems__quote_number(1, &N);
			if (some_step == step) {
				Problems__quote_stream_tinted_red(2, description);
				Problems__issue_problem_segment("%1. %2");
			} else {
				Problems__quote_stream_tinted_green(2, description);
				Problems__issue_problem_segment("%1. %2");
			}
			DISCARD_TEXT(description)
			Problems__issue_problem_end();
			if (some_step == step) {
				Problems__issue_problem_begin(Task__syntax_tree(), "****");
				Problems__quote_stream(1, full);
				Problems__issue_problem_segment("Problem: %1");
				Problems__issue_problem_end();
			}
			N++;
		}
	}
	do_not_locate_problems = FALSE;
	if (Log__aspect_switched_on(INTER_DA))
		TextualInter__write(DL, Emit__tree(), NULL);

}
#line 82 "inter/pipeline-module/Chapter 2/Pipeline Errors.w"
;
	DISCARD_TEXT(full)
	#endif
	#ifndef CORE_MODULE
	Errors__fatal_with_text(erm, quoted);
	exit(1);
	#endif
}

#line 7 "inter/pipeline-module/Chapter 2/New Stage.w"
void NewStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6557, NewStage__run, NO_STAGE_ARG, FALSE);
}

#line 11 "inter/pipeline-module/Chapter 2/New Stage.w"
int NewStage__run(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	LargeScale__begin_new_tree(I);
	LargeScale__make_architectural_definitions(I, PipelineModule__get_architecture());
	return TRUE;
}

#line 6 "inter/pipeline-module/Chapter 2/Read, Move, Stop Stages.w"
void SimpleStages__create_pipeline_stages(void) {
	ParsingPipelines__new_stage(TL_IS_6558, SimpleStages__run_stop_stage, NO_STAGE_ARG, FALSE);
	ParsingPipelines__new_stage(TL_IS_6559, SimpleStages__run_read_stage, FILE_STAGE_ARG, TRUE);
	ParsingPipelines__new_stage(TL_IS_6560, SimpleStages__run_move_stage, GENERAL_STAGE_ARG, TRUE);
}

#line 15 "inter/pipeline-module/Chapter 2/Read, Move, Stop Stages.w"
int SimpleStages__run_read_stage(pipeline_step *step) {
	filename *F = step->ephemera.parsed_filename;
	if (BinaryInter__test_file(F)) BinaryInter__read(step->ephemera.tree, F);
	else TextualInter__read(step->ephemera.tree, F);
	return TRUE;
}

#line 25 "inter/pipeline-module/Chapter 2/Read, Move, Stop Stages.w"
int SimpleStages__run_move_stage(pipeline_step *step) {
	match_results mr = Regexp__create_mr();
	inter_package *pack = NULL;
	if (Regexp__match(&mr, step->step_argument, U"(%d):(%c+)")) {
		int from_rep = Str__atoi(mr.exp[0], 0);
		if (step->ephemera.pipeline->ephemera.trees[from_rep] == NULL) {
			PipelineErrors__error_with(step, "there is no Inter tree in slot %S", mr.exp[0]);
			return FALSE;
		}
		pack = InterPackage__from_URL(
			step->ephemera.pipeline->ephemera.trees[from_rep], mr.exp[1]);
		if (pack == NULL) {
			PipelineErrors__error_with(step, "that tree has no such package as '%S'", mr.exp[1]);
			return FALSE;
		}
	} else {
		PipelineErrors__error_with(step,
			"destination should take the form 'N:URL', not '%S'", mr.exp[1]);
		return FALSE;
	}
	Regexp__dispose_of(&mr);
	Transmigration__move(pack, LargeScale__main_package(step->ephemera.tree), FALSE);
	return TRUE;
}

#line 55 "inter/pipeline-module/Chapter 2/Read, Move, Stop Stages.w"
int SimpleStages__run_stop_stage(pipeline_step *step) {
	return FALSE;
}

#line 17 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
void ParsingStages__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6561, ParsingStages__run_load_kit_source,
		KIT_STAGE_ARG, TRUE);
	ParsingPipelines__new_stage(TL_IS_6562, ParsingStages__run_parse_insertions,
		NO_STAGE_ARG, FALSE);
}

#line 31 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
int ParsingStages__run_load_kit_source(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	inter_package *main_package = LargeScale__main_package(I);
	
{
#line 53 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
	inter_bookmark IBM = InterBookmark__at_end_of_this_package(main_package);
	inter_symbol *module_name = LargeScale__package_type(I, TL_IS_6564);
	inter_package *module_pack = NULL;
	Produce__guard(PackageInstruction__new(&IBM, step->step_argument,
		InterTypes__unchecked(), FALSE, module_name, 1, NULL, &module_pack));
	step->pipeline->ephemera.assimilation_modules[step->tree_argument] = module_pack;

}
#line 34 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
;
	TEMPORARY_TEXT(namespacename)
	tangle_docket docket;
	rpi_docket_state state;
	
{
#line 139 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
	inter_package *assimilation_package =
		step->pipeline->ephemera.assimilation_modules[step->tree_argument];
	if (assimilation_package == NULL) assimilation_package = LargeScale__main_package(I);
	state.assimilation_point =
		InterBookmark__at_end_of_this_package(assimilation_package);
	state.namespace = namespacename;
	state.provenance = Provenance__nowhere();
	docket = Tangler__new_docket(
		&(ParsingStages__receive_command),
		&(ParsingStages__receive_bplus),
		&(ParsingStages__line_marker),
		&(ParsingStages__issue_tangling_error),
		&state);

}
#line 38 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
;
	TEMPORARY_TEXT(tangled)
	Tangler__tangle_web_directory_with_docket(tangled, &docket, step->ephemera.the_kit,
		Languages__find_without_context(TL_IS_6563));
	ParsingStages__receive_raw(tangled, &docket);
	DISCARD_TEXT(tangled)
	DISCARD_TEXT(namespacename)
	return TRUE;
}

#line 84 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
int ParsingStages__run_parse_insertions(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	TEMPORARY_TEXT(namespacename)
	tangle_docket docket;
	rpi_docket_state state;
	
{
#line 139 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
	inter_package *assimilation_package =
		step->pipeline->ephemera.assimilation_modules[step->tree_argument];
	if (assimilation_package == NULL) assimilation_package = LargeScale__main_package(I);
	state.assimilation_point =
		InterBookmark__at_end_of_this_package(assimilation_package);
	state.namespace = namespacename;
	state.provenance = Provenance__nowhere();
	docket = Tangler__new_docket(
		&(ParsingStages__receive_command),
		&(ParsingStages__receive_bplus),
		&(ParsingStages__line_marker),
		&(ParsingStages__issue_tangling_error),
		&state);

}
#line 89 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
;
	rpi_state rpis;
	rpis.docket = &docket;
	rpis.step = step;
	InterTree__traverse(I, ParsingStages__visit_insertions, &rpis, NULL, INSERT_IST);
	DISCARD_TEXT(namespacename)
	return TRUE;
}

#line 98 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
void ParsingStages__visit_insertions(inter_tree *I, inter_tree_node *P, void *state) {
	text_stream *insertion = InsertInstruction__insertion(P);
	rpi_state *rpis = (rpi_state *) state;
	tangle_docket *docket = rpis->docket;
	rpi_docket_state *docket_state = (rpi_docket_state *) docket->state;
	docket_state->assimilation_point = InterBookmark__after_this_node(P);
	docket_state->provenance = InsertInstruction__provenance(P);
	TEMPORARY_TEXT(tangled)
	Tangler__tangle_code_with_docket(tangled, docket, insertion,
		TextFiles__at(NULL, docket_state->provenance.line_number),
		Languages__find_without_context(TL_IS_6565));
	ParsingStages__receive_raw(tangled, docket);
	DISCARD_TEXT(tangled)
	text_stream *replacing = InsertInstruction__replacing(P);
	if (Str__len(replacing) > 0) {
		linked_list *L = rpis->step->pipeline->ephemera.replacements_list[rpis->step->tree_argument];
		ADD_TO_LINKED_LIST(replacing, text_stream, L);
	}
}

#line 157 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
void ParsingStages__issue_tangling_error(text_file_position *at, char *message, text_stream *quote) {
	if (at) {
		text_stream *name = Str__new();
		WRITE_TO(name, "%f", at->text_file_filename);
		I6Errors__set_current_location(Provenance__at_file_and_line(name, at->line_count));
	}
	I6Errors__issue(message, quote);
}

#line 176 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
void ParsingStages__receive_command(OUTPUT_STREAM, text_stream *command,
	text_stream *argument, tangle_docket *docket) {
	if ((Str__eq_wide_string(command, U"plugin")) ||
		(Str__eq_wide_string(command, U"type")) ||
		(Str__eq_wide_string(command, U"open-file")) ||
		(Str__eq_wide_string(command, U"close-file")) ||
		(Str__eq_wide_string(command, U"lines")) ||
		(Str__eq_wide_string(command, U"endlines")) ||
		(Str__eq_wide_string(command, U"open-index")) ||
		(Str__eq_wide_string(command, U"close-index")) ||
		(Str__eq_wide_string(command, U"index-page")) ||
		(Str__eq_wide_string(command, U"index-element")) ||
		(Str__eq_wide_string(command, U"index")) ||
		(Str__eq_wide_string(command, U"log")) ||
		(Str__eq_wide_string(command, U"log-phase")) ||
		(Str__eq_wide_string(command, U"progress-stage")) ||
		(Str__eq_wide_string(command, U"counter")) ||
		(Str__eq_wide_string(command, U"value")) ||
		(Str__eq_wide_string(command, U"read-assertions")) ||
		(Str__eq_wide_string(command, U"callv")) ||
		(Str__eq_wide_string(command, U"call")) ||
		(Str__eq_wide_string(command, U"array")) ||
		(Str__eq_wide_string(command, U"marker")) ||
		(Str__eq_wide_string(command, U"testing-routine")) ||
		(Str__eq_wide_string(command, U"testing-command"))) {
		LOG("command: <%S> argument: <%S>\n", command, argument);
		(*(docket->error_callback))(NULL,
			"the template command '{-%S}' has been withdrawn in this version of Inform",
			command);
	} else {
		LOG("command: <%S> argument: <%S>\n", command, argument);
		(*(docket->error_callback))(NULL, "no such {-command} as '%S'", command);
	}
}

#line 215 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
void ParsingStages__receive_bplus(text_stream *material, tangle_docket *docket) {
	(*(docket->error_callback))(NULL,
		"use of (+ ... +) in kit source has been withdrawn: '%S'", material);
}

#line 223 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
void ParsingStages__line_marker(text_stream *material, tangle_docket *docket) {
	text_file_position *tfp = &(docket->at);
	WRITE_TO(material, "! LINEMARKER %d %f\n",
		TextFiles__get_line_count(tfp), TextFiles__get_filename(tfp));
}

#line 269 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
void ParsingStages__receive_raw(text_stream *S, tangle_docket *docket) {
	text_stream *R = Str__new();
	int mode = IGNORE_WS_I6TBIT + NOTE_LINES_I6TBIT;
	rpi_docket_state *state = (rpi_docket_state *) docket->state;
	int lc = Provenance__get_line(state->provenance);
	for (int pos = 0; pos < Str__len(S); pos++) {
		inchar32_t c = Str__get_at(S, pos);
		if ((c == 10) || (c == 13)) { c = '\n'; lc++; }
		if ((c == '!') && (Str__includes_at(S, pos, TL_IS_6566))) {
			text_stream *file_text = Str__new();
			TEMPORARY_TEXT(number_text)
			int in_number = TRUE;
			for (pos = pos + 13; pos < Str__len(S); pos++) {
				inchar32_t c = Str__get_at(S, pos);
				if ((c == 10) || (c == 13)) break;
				if ((c == ' ') && (in_number)) { in_number = FALSE; continue; }
				if (in_number) PUT_TO(number_text, c);
				else PUT_TO(file_text, c);
			}
			lc = Str__atoi(number_text, 0);
			state->provenance = Provenance__at_file_and_line(file_text, lc);
			DISCARD_TEXT(number_text)
			continue;
		}
		if (mode & IGNORE_WS_I6TBIT) {
			if ((c == '\n') || (Characters__is_whitespace(c))) continue;
			mode -= IGNORE_WS_I6TBIT;
			if (mode & NOTE_LINES_I6TBIT) {
				mode -= NOTE_LINES_I6TBIT;
				Provenance__set_line(&(state->provenance), lc);
			}
		}
		if ((c == '!') && (!(mode & (DQUOTED_I6TBIT + SQUOTED_I6TBIT)))) {
			mode = mode | COMMENTED_I6TBIT;
		}
		if (mode & COMMENTED_I6TBIT) {
			if (c == '\n') mode -= COMMENTED_I6TBIT;
			else continue;
		}
		if ((c == '[') && (!(mode & SUBORDINATE_I6TBITS))) {
			mode = mode | ROUTINED_I6TBIT;
		}
		if (mode & ROUTINED_I6TBIT) {
			if ((c == ']') && (!(mode & (DQUOTED_I6TBIT + SQUOTED_I6TBIT + COMMENTED_I6TBIT))))
				mode -= ROUTINED_I6TBIT;
		}
		if ((c == '\'') && (!(mode & (DQUOTED_I6TBIT + COMMENTED_I6TBIT)))) {
			if (mode & SQUOTED_I6TBIT) mode -= SQUOTED_I6TBIT;
			else mode = mode | SQUOTED_I6TBIT;
		}
		if ((c == '\"') && (!(mode & (SQUOTED_I6TBIT + COMMENTED_I6TBIT)))) {
			if (mode & DQUOTED_I6TBIT) mode -= DQUOTED_I6TBIT;
			else mode = mode | DQUOTED_I6TBIT;
		}
		if (c != '\n') {
			if (Characters__is_whitespace(c) == FALSE)
				mode = mode | CONTENT_ON_LINE_I6TBIT;
		} else {
			if (mode & CONTENT_ON_LINE_I6TBIT) mode = mode - CONTENT_ON_LINE_I6TBIT;
			else if (!(mode & SUBORDINATE_I6TBITS)) continue;
		}
		PUT_TO(R, c);
		if ((c == ';') && (!(mode & SUBORDINATE_I6TBITS))) {
			ParsingStages__splat(R, docket);
			Provenance__set_line(&(state->provenance), lc);
			mode = IGNORE_WS_I6TBIT + NOTE_LINES_I6TBIT;
		}
	}
	ParsingStages__splat(R, docket);
	Provenance__set_line(&(state->provenance), lc);
	Str__clear(S);
}

#line 349 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
void ParsingStages__splat(text_stream *R, tangle_docket *docket) {
	if (Str__len(R) > 0) {
		rpi_docket_state *state = (rpi_docket_state *) docket->state;
		I6Errors__set_current_location(state->provenance);

		TEMPORARY_TEXT(A)
		
{
#line 377 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
	int verdict = I6Annotations__check(R);
	if (verdict == -1) {
		I6Errors__issue("this +annotation is malformed: '%S'", R);
	} else {
		for (int i=0; i<verdict; i++) PUT_TO(A, Str__get_at(R, i));
		Str__trim_white_space(A);
		Str__delete_n_characters(R, verdict);
	}

}
#line 355 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
;
		inter_ti I6_dir = 0;

		
{
#line 392 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, R, U" *(%[) *(%c*);%c*")) {
		I6_dir = ROUTINE_PLM;
	} else if (Regexp__match(&mr, R, U" *#*(%C+) *(%c*);%c*")) {
		     if (Str__eq_insensitive(mr.exp[0], TL_IS_6568))      I6_dir = IFDEF_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6569))     I6_dir = IFNDEF_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6570))     I6_dir = IFTRUE_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6571))      I6_dir = IFNOT_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6572))      I6_dir = ENDIF_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6573)) I6_dir = ORIGSOURCE_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6574))       I6_dir = STUB_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6575))    I6_dir = CONSTANT_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6576))      I6_dir = GLOBAL_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6577))       I6_dir = ARRAY_PLM;

		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6578))   I6_dir = ATTRIBUTE_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6579))    I6_dir = PROPERTY_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6580))        I6_dir = VERB_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6581)) I6_dir = FAKEACTION_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6582))      I6_dir = OBJECT_PLM;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6583))     I6_dir = DEFAULT_PLM;
		else I6_dir = MYSTERY_PLM;
	} else {
		I6_dir = WHITESPACE_PLM;
		LOOP_THROUGH_TEXT(pos, R)
			if ((Characters__is_whitespace(Str__get(pos)) == FALSE) &&
				(Str__get(pos) != ';'))
				I6_dir = MYSTERY_PLM;
	}
	if (I6_dir == MYSTERY_PLM) {
		int known = FALSE;
		     if (Str__eq_insensitive(mr.exp[0], TL_IS_6584))        known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6585))        known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6586))     known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6587))  known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6588))  known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6589))      known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6590))        known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6591))   known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6592))     known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6593))     known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6594))    known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6595))       known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6596))       known = TRUE;
		else if (Str__eq_insensitive(mr.exp[0], TL_IS_6597))     known = TRUE;
		if (known)
			I6Errors__issue(
				"this Inform 6 directive is not supported in kits or '(-' inclusions: '%S' "
				"(only #Ifdef, #Ifndef, #Iftrue, #Ifnot, #Endif, #OrigSource, #Stub, Constant, Global, "
				"Array, Attribute, Property, Verb, Fake_action, Object, Default are "
				"supported)", R);
		else
			I6Errors__issue("this is not an Inform 6 directive", R);
	}
	Regexp__dispose_of(&mr);

}
#line 358 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
;
		if (I6_dir != WHITESPACE_PLM) 
{
#line 449 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
	inter_bookmark *IBM = &(state->assimilation_point);
	PUT_TO(R, '\n');
	filename *F = NULL;
	inter_ti lc = 0;
	if (Provenance__is_somewhere(state->provenance)) {
		F = Provenance__get_filename(state->provenance);
		lc = (inter_ti) Provenance__get_line(state->provenance);
	}
	Produce__guard(SplatInstruction__new(IBM, R, I6_dir, A, state->namespace,
		F, lc, (inter_ti) (InterBookmark__baseline(IBM) + 1), NULL));

}
#line 359 "inter/pipeline-module/Chapter 3/Parsing Stages.w"

		else if (A) {
			I6_annotation *IA = I6Annotations__parse(A);
			if ((IA) && (Str__eq_insensitive(IA->identifier, TL_IS_6567))) {
				
{
#line 464 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
	Str__clear(state->namespace);
	int private = NOT_APPLICABLE;
	I6_annotation_term *term;
	LOOP_OVER_LINKED_LIST(term, I6_annotation_term, IA->terms) {
		if (Str__eq_insensitive(term->key, TL_IS_6598)) {
			WRITE_TO(state->namespace, "%S", term->value);
		} else if (Str__eq_insensitive(term->key, TL_IS_6599)) {
			if (Str__eq_insensitive(term->value, TL_IS_6600)) private = TRUE;
			else if (Str__eq_insensitive(term->value, TL_IS_6601)) private = FALSE;
			else I6Errors__issue(
				"in a +namespace annotation, the 'access' must be 'private' or "
				"'public', not '%S'", term->value);
		} else {
			I6Errors__issue(
				"the +namespace annotation does not take the term '%S'", term->key);
		}
	}
	
{
#line 486 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
	int bad_name = FALSE;
	for (int i=0; i<Str__len(state->namespace); i++) {
		inchar32_t c = Str__get_at(state->namespace, i);
		if (i == 0) {
			if (Characters__isalpha(c) == FALSE) bad_name = TRUE;
		} else {
			if ((Characters__isalnum(c) == FALSE) && (c != '_')) bad_name = TRUE;
		}
	}
	if (bad_name)
		 I6Errors__issue(
			"the namespace '%S' is not allowed: namespace names should begin "
			"with a letter and contain only alphanumeric characters or '_'",
			state->namespace);
	if (Str__len(state->namespace) == 0)
		 I6Errors__issue(
			"'+namespace()' is not allowed: use '+namespace(main);' to return "
			"to the global namespace", NULL);
	if (Str__eq(state->namespace, TL_IS_6602)) Str__clear(state->namespace);
	else if (Str__eq_insensitive(state->namespace, TL_IS_6603))
		 I6Errors__issue(
			"'+namespace(...)' names are case-sensitive: use 'main', not '%S', "
			"to return to the global namespace", state->namespace);
	if (Str__eq(state->namespace, TL_IS_6604)) {
		 I6Errors__issue(
			"the namespace 'replaced' is reserved, and cannot be used directly", NULL);
		Str__clear(state->namespace);
	}

}
#line 481 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
;
	if (private == TRUE) PUT_TO(state->namespace, '-');
	if (private == FALSE) PUT_TO(state->namespace, '+');

}
#line 363 "inter/pipeline-module/Chapter 3/Parsing Stages.w"
;
			} else {
				 I6Errors__issue(
					"the annotation '%S' seems not to apply to any directive: "
					"only '+namespace' can do that", A);
			}
			I6Errors__clear_current_location();
		}
		Str__clear(R);
		DISCARD_TEXT(A)
	}
}

#line 48 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
void ResolveConditionalsStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6605,
		ResolveConditionalsStage__run, NO_STAGE_ARG, FALSE);
}

#line 53 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
int ResolveConditionalsStage__run(pipeline_step *step) {
	ResolveConditionalsStage__resolve(step->ephemera.tree);
	return TRUE;
}

#line 75 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
void ResolveConditionalsStage__resolve(inter_tree *I) {
	rcc_state state;
	state.I6_level_symbols = Dictionaries__new(1024, TRUE);
	state.cc_sp = 0;
	InterTree__traverse(I, ResolveConditionalsStage__visitor, &state, NULL, 0);
	if (state.cc_sp != 0)
		I6Errors__issue(
			"conditional compilation wrongly structured: not enough #endif", NULL);
	I6Errors__clear_current_location();
}

#line 91 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
void ResolveConditionalsStage__visitor(inter_tree *I, inter_tree_node *P, void *v_state) {
	rcc_state *state = (rcc_state *) v_state;
	int compile_this = TRUE;
	for (int i=0; i<state->cc_sp; i++) if (state->cc_stack[i] == FALSE) compile_this = FALSE;
	if (Inode__is(P, SPLAT_IST)) {
		I6Errors__set_current_location_near_splat(P);
		text_stream *S = SplatInstruction__splatter(P);
		switch (SplatInstruction__plm(P)) {
			case CONSTANT_PLM:
			case GLOBAL_PLM:
			case ARRAY_PLM:
			case ROUTINE_PLM:
			case DEFAULT_PLM:
			case STUB_PLM:
				
{
#line 138 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	if (compile_this) {
		TEMPORARY_TEXT(ident)
		
{
#line 301 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	int tcount = 0;
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if ((c == ' ') || (c == '\t') || (c == '\n')) {
			if (tcount == 1) tcount = 2;
			else if (tcount == 2) break;
		} else {
			if (tcount == 0) tcount = 1;
			if ((c == ';') || (c == '-')) break;
			if (tcount == 2) PUT_TO(ident, c);
		}
	}

}
#line 140 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
		LOGIF(RESOLVING_CONDITIONAL_COMPILATION, "I6 defines %S here\n", ident);
		Dictionaries__create(state->I6_level_symbols, ident);
		DISCARD_TEXT(ident)
	}

}
#line 105 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
				break;
			case IFDEF_PLM: 
{
#line 147 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	TEMPORARY_TEXT(ident)
	
{
#line 315 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	int tcount = 0;
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if ((c == ' ') || (c == '\t') || (c == '\n')) {
			if (tcount == 1) tcount = 2;
		} else {
			if (tcount == 0) tcount = 1;
			if ((c == ';') || (c == '-')) break;
			if (tcount == 2) PUT_TO(ident, c);
		}
	}

}
#line 148 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	int result = FALSE;
	text_stream *symbol_name = ident;
	text_stream *identifier = ident;
	
{
#line 258 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	LOOP_THROUGH_TEXT(pos, identifier)
		if (Str__get(pos) == '`') {
			if ((Str__suffix_eq(identifier, TL_IS_6606, 5)) ||
				(Str__suffix_eq(identifier, TL_IS_6607, 5)))
				I6Errors__issue(
					"#iftrue, #iffalse, #ifdef and #ifndef should not be used with kit "
					"configuration values such as '%S', since those values are not known "
					"when the kit is being compiled: use regular 'if (S)' or 'if (S == V)'",
					identifier);
			break;
		}

}
#line 152 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	
{
#line 172 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	inter_symbol *symbol = LargeScale__architectural_symbol(I, symbol_name);
	if (symbol) {
		result = (InterSymbol__defined_elsewhere(symbol))?FALSE:TRUE;
	} else {
		if (Dictionaries__find(state->I6_level_symbols, symbol_name)) result = TRUE;
	}
	LOGIF(RESOLVING_CONDITIONAL_COMPILATION,
		"Must decide if %S defined: %s\n", symbol_name, (result)?"yes":"no");
	if (Log__aspect_switched_on(RESOLVING_CONDITIONAL_COMPILATION_DA)) LOG_INDENT;

}
#line 153 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	
{
#line 271 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	if (state->cc_sp >= MAX_CC_STACK_SIZE) {
		state->cc_sp = MAX_CC_STACK_SIZE;
		I6Errors__issue(
			"conditional compilation wrongly structured: too many nested #ifdef or #iftrue", NULL);
	} else {
		state->cc_stack[state->cc_sp++] = result;
	}

}
#line 154 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	compile_this = FALSE;
	DISCARD_TEXT(ident)

}
#line 107 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
; break;
			case IFNDEF_PLM: 
{
#line 159 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	TEMPORARY_TEXT(ident)
	
{
#line 315 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	int tcount = 0;
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if ((c == ' ') || (c == '\t') || (c == '\n')) {
			if (tcount == 1) tcount = 2;
		} else {
			if (tcount == 0) tcount = 1;
			if ((c == ';') || (c == '-')) break;
			if (tcount == 2) PUT_TO(ident, c);
		}
	}

}
#line 160 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	int result = FALSE;
	text_stream *symbol_name = ident;
	text_stream *identifier = ident;
	
{
#line 258 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	LOOP_THROUGH_TEXT(pos, identifier)
		if (Str__get(pos) == '`') {
			if ((Str__suffix_eq(identifier, TL_IS_6606, 5)) ||
				(Str__suffix_eq(identifier, TL_IS_6607, 5)))
				I6Errors__issue(
					"#iftrue, #iffalse, #ifdef and #ifndef should not be used with kit "
					"configuration values such as '%S', since those values are not known "
					"when the kit is being compiled: use regular 'if (S)' or 'if (S == V)'",
					identifier);
			break;
		}

}
#line 164 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	
{
#line 172 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	inter_symbol *symbol = LargeScale__architectural_symbol(I, symbol_name);
	if (symbol) {
		result = (InterSymbol__defined_elsewhere(symbol))?FALSE:TRUE;
	} else {
		if (Dictionaries__find(state->I6_level_symbols, symbol_name)) result = TRUE;
	}
	LOGIF(RESOLVING_CONDITIONAL_COMPILATION,
		"Must decide if %S defined: %s\n", symbol_name, (result)?"yes":"no");
	if (Log__aspect_switched_on(RESOLVING_CONDITIONAL_COMPILATION_DA)) LOG_INDENT;

}
#line 165 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	result = (result)?FALSE:TRUE;
	
{
#line 271 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	if (state->cc_sp >= MAX_CC_STACK_SIZE) {
		state->cc_sp = MAX_CC_STACK_SIZE;
		I6Errors__issue(
			"conditional compilation wrongly structured: too many nested #ifdef or #iftrue", NULL);
	} else {
		state->cc_stack[state->cc_sp++] = result;
	}

}
#line 167 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	compile_this = FALSE;
	DISCARD_TEXT(ident)

}
#line 108 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
; break;
			case IFTRUE_PLM: 
{
#line 187 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	TEMPORARY_TEXT(ident)
	
{
#line 315 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	int tcount = 0;
	LOOP_THROUGH_TEXT(pos, S) {
		inchar32_t c = Str__get(pos);
		if ((c == ' ') || (c == '\t') || (c == '\n')) {
			if (tcount == 1) tcount = 2;
		} else {
			if (tcount == 0) tcount = 1;
			if ((c == ';') || (c == '-')) break;
			if (tcount == 2) PUT_TO(ident, c);
		}
	}

}
#line 188 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	int result = NOT_APPLICABLE;
	text_stream *cond = ident;
	match_results mr2 = Regexp__create_mr();
	if (Regexp__match(&mr2, cond, U" *(%C+?) *== *(%d+) *")) {
		text_stream *identifier = mr2.exp[0];
		
{
#line 258 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	LOOP_THROUGH_TEXT(pos, identifier)
		if (Str__get(pos) == '`') {
			if ((Str__suffix_eq(identifier, TL_IS_6606, 5)) ||
				(Str__suffix_eq(identifier, TL_IS_6607, 5)))
				I6Errors__issue(
					"#iftrue, #iffalse, #ifdef and #ifndef should not be used with kit "
					"configuration values such as '%S', since those values are not known "
					"when the kit is being compiled: use regular 'if (S)' or 'if (S == V)'",
					identifier);
			break;
		}

}
#line 194 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
		inter_symbol *symbol = LargeScale__architectural_symbol(I, identifier);
		if (symbol) {
			int V = InterSymbol__evaluate_to_int(symbol);
			int W = Str__atoi(mr2.exp[1], 0);
			if ((V >= 0) && (V == W)) result = TRUE; else result = FALSE;
		}
	}
	if (Regexp__match(&mr2, cond, U" *(%C+?) *>= *(%d+) *")) {
		text_stream *identifier = mr2.exp[0];
		
{
#line 258 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	LOOP_THROUGH_TEXT(pos, identifier)
		if (Str__get(pos) == '`') {
			if ((Str__suffix_eq(identifier, TL_IS_6606, 5)) ||
				(Str__suffix_eq(identifier, TL_IS_6607, 5)))
				I6Errors__issue(
					"#iftrue, #iffalse, #ifdef and #ifndef should not be used with kit "
					"configuration values such as '%S', since those values are not known "
					"when the kit is being compiled: use regular 'if (S)' or 'if (S == V)'",
					identifier);
			break;
		}

}
#line 204 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
		inter_symbol *symbol = LargeScale__architectural_symbol(I, identifier);
		if (symbol) {
			int V = InterSymbol__evaluate_to_int(symbol);
			int W = Str__atoi(mr2.exp[1], 0);
			if ((V >= 0) && (V >= W)) result = TRUE; else result = FALSE;
		}
	}
	if (Regexp__match(&mr2, cond, U" *(%C+?) *> *(%d+) *")) {
		text_stream *identifier = mr2.exp[0];
		
{
#line 258 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	LOOP_THROUGH_TEXT(pos, identifier)
		if (Str__get(pos) == '`') {
			if ((Str__suffix_eq(identifier, TL_IS_6606, 5)) ||
				(Str__suffix_eq(identifier, TL_IS_6607, 5)))
				I6Errors__issue(
					"#iftrue, #iffalse, #ifdef and #ifndef should not be used with kit "
					"configuration values such as '%S', since those values are not known "
					"when the kit is being compiled: use regular 'if (S)' or 'if (S == V)'",
					identifier);
			break;
		}

}
#line 214 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
		inter_symbol *symbol = LargeScale__architectural_symbol(I, identifier);
		if (symbol) {
			int V = InterSymbol__evaluate_to_int(symbol);
			int W = Str__atoi(mr2.exp[1], 0);
			if ((V >= 0) && (V > W)) result = TRUE; else result = FALSE;
		}
	}
	if (Regexp__match(&mr2, cond, U" *(%C+?) *<= *(%d+) *")) {
		text_stream *identifier = mr2.exp[0];
		
{
#line 258 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	LOOP_THROUGH_TEXT(pos, identifier)
		if (Str__get(pos) == '`') {
			if ((Str__suffix_eq(identifier, TL_IS_6606, 5)) ||
				(Str__suffix_eq(identifier, TL_IS_6607, 5)))
				I6Errors__issue(
					"#iftrue, #iffalse, #ifdef and #ifndef should not be used with kit "
					"configuration values such as '%S', since those values are not known "
					"when the kit is being compiled: use regular 'if (S)' or 'if (S == V)'",
					identifier);
			break;
		}

}
#line 224 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
		inter_symbol *symbol = LargeScale__architectural_symbol(I, identifier);
		if (symbol) {
			int V = InterSymbol__evaluate_to_int(symbol);
			int W = Str__atoi(mr2.exp[1], 0);
			if ((V >= 0) && (V <= W)) result = TRUE; else result = FALSE;
		}
	}
	if (Regexp__match(&mr2, cond, U" *(%C+?) *< *(%d+) *")) {
		text_stream *identifier = mr2.exp[0];
		
{
#line 258 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	LOOP_THROUGH_TEXT(pos, identifier)
		if (Str__get(pos) == '`') {
			if ((Str__suffix_eq(identifier, TL_IS_6606, 5)) ||
				(Str__suffix_eq(identifier, TL_IS_6607, 5)))
				I6Errors__issue(
					"#iftrue, #iffalse, #ifdef and #ifndef should not be used with kit "
					"configuration values such as '%S', since those values are not known "
					"when the kit is being compiled: use regular 'if (S)' or 'if (S == V)'",
					identifier);
			break;
		}

}
#line 234 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
		inter_symbol *symbol = LargeScale__architectural_symbol(I, identifier);
		if (symbol) {
			int V = InterSymbol__evaluate_to_int(symbol);
			int W = Str__atoi(mr2.exp[1], 0);
			if ((V >= 0) && (V < W)) result = TRUE; else result = FALSE;
		}
	}
	if (result == NOT_APPLICABLE) {
		I6Errors__issue(
			"conditional compilation is too difficult: #iftrue on '%S' "
			"(can only test SYMBOL == DECIMALVALUE, or >, <, >=, <=, where "
			"the DECIMALVALUE is non-negative, and even then only for a few "
			"symbols, of which 'WORDSIZE' is the most useful)", cond);
		result = FALSE;
	}
	LOGIF(RESOLVING_CONDITIONAL_COMPILATION, "Must decide if %S: ", cond);
	LOGIF(RESOLVING_CONDITIONAL_COMPILATION, "%s\n", (result)?"true":"false");
	if (Log__aspect_switched_on(RESOLVING_CONDITIONAL_COMPILATION_DA)) LOG_INDENT;
	
{
#line 271 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	if (state->cc_sp >= MAX_CC_STACK_SIZE) {
		state->cc_sp = MAX_CC_STACK_SIZE;
		I6Errors__issue(
			"conditional compilation wrongly structured: too many nested #ifdef or #iftrue", NULL);
	} else {
		state->cc_stack[state->cc_sp++] = result;
	}

}
#line 253 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
;
	compile_this = FALSE;
	DISCARD_TEXT(ident)

}
#line 109 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
; break;
			case IFNOT_PLM: 
{
#line 280 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	LOGIF(RESOLVING_CONDITIONAL_COMPILATION, "ifnot\n");
	if (state->cc_sp == 0)
		I6Errors__issue("conditional compilation wrongly structured: #ifnot at top level", NULL);
	else
		state->cc_stack[state->cc_sp-1] = (state->cc_stack[state->cc_sp-1])?FALSE:TRUE;
	compile_this = FALSE;

}
#line 110 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
; break;
			case ENDIF_PLM: 
{
#line 288 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
	if (Log__aspect_switched_on(RESOLVING_CONDITIONAL_COMPILATION_DA)) LOG_OUTDENT;
	LOGIF(RESOLVING_CONDITIONAL_COMPILATION, "endif\n");
	state->cc_sp--;
	if (state->cc_sp < 0) {
		state->cc_sp = 0;
		I6Errors__issue("conditional compilation wrongly structured: too many #endif", NULL);
	}
	compile_this = FALSE;

}
#line 111 "inter/pipeline-module/Chapter 3/Resolve Conditional Compilation Stage.w"
; break;
		}
	}
	if (compile_this == FALSE) NodePlacement__remove(P);
}

#line 23 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
void CompileSplatsStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6608, CompileSplatsStage__run, NO_STAGE_ARG, FALSE);
}

#line 34 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
int CompileSplatsStage__run(pipeline_step *step) {
	I6Errors__reset_count();
	compile_splats_state css;
	
{
#line 61 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	css.from_step = step;
	css.no_assimilated_actions = 0;
	css.no_assimilated_directives = 0;
	css.function_bodies_to_compile = NEW_LINKED_LIST(function_body_request);

}
#line 37 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	inter_tree *I = step->ephemera.tree;
	InterTree__traverse(I, CompileSplatsStage__visitor1, &css, NULL, SPLAT_IST);
	InterTree__traverse(I, CompileSplatsStage__visitor2, &css, NULL, 0);
	I6Errors__clear_current_location();
	int errors_found = CompileSplatsStage__function_bodies(step, &css, I);
	if (errors_found) return FALSE;
	InterTree__traverse(I, CompileSplatsStage__visitor3, &css, NULL, SPLAT_IST);
	I6Errors__clear_current_location();
	if (I6Errors__errors_occurred()) return FALSE;
	return TRUE;
}

#line 71 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
void CompileSplatsStage__visitor1(inter_tree *I, inter_tree_node *P, void *state) {
	compile_splats_state *css = (compile_splats_state *) state;
	pipeline_step *step = css->from_step;
	if (Inode__is(P, PACKAGE_IST)) {
		inter_package *pack = PackageInstruction__at_this_head(P);
		inter_symbol *ptype = InterPackage__type(pack);
		if (Str__eq(InterSymbol__identifier(ptype), TL_IS_6609))
			step->pipeline->ephemera.assimilation_modules[step->tree_argument] = pack;
	}
	if (Inode__is(P, SPLAT_IST)) {
		inter_ti directive = SplatInstruction__plm(P);
		switch (directive) {
			case PROPERTY_PLM:
			case ATTRIBUTE_PLM:
				
{
#line 169 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	I6Errors__set_current_location_near_splat(P);
	match_results mr = Regexp__create_mr();
	text_stream *raw_identifier = NULL, *value = NULL;
	int proceed = TRUE;
	
{
#line 201 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *S = SplatInstruction__splatter(P);
	if (directive == VERB_PLM) {
		if (Regexp__match(&mr, S, U" *%C+ (%c*?) *; *")) {
			raw_identifier = TL_IS_6612; value = mr.exp[0];
		} else {
			LOG("Unable to parse start of VERB_PLM: '%S'\n", S); proceed = FALSE;
		}
	} else {
		if (Regexp__match(&mr, S, U" *%C+ *(%C+?)(--> *%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ *(%C+?)(-> *%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*?) *; *")) {
			raw_identifier = mr.exp[0];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*) *= *(%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*) (%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else {
			LOG("Unable to parse start of constant: '%S'\n", S); proceed = FALSE;
		}
		if (directive == OBJECT_PLM) value = NULL;
	}
	Str__trim_all_white_space_at_end(raw_identifier);

}
#line 173 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (proceed) {
		
{
#line 253 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == FAKEACTION_PLM) {
		text_stream *old = raw_identifier;
		raw_identifier = Str__new();
		WRITE_TO(raw_identifier, "##%S", old);
	}

}
#line 175 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		TEMPORARY_TEXT(identifier)
		text_stream *NS = SplatInstruction__namespace(P);
		if (Str__len(NS) > 0) WRITE_TO(identifier, "%S`", NS);
		WRITE_TO(identifier, "%S", raw_identifier);
		
{
#line 278 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == DEFAULT_PLM) {
		if (Wiring__find_socket(I, identifier) == NULL) {
			directive = CONSTANT_PLM;
			
{
#line 298 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark content_at;
	
{
#line 318 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *submodule_name = NULL;
	text_stream *suffix = NULL;
	inter_symbol *subpackage_type = NULL;
	
{
#line 330 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	switch (directive) {
		case VERB_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, command_ptype_RPSYM);
			submodule_name = TL_IS_6613; suffix = NULL; break;
		case ARRAY_PLM:
			submodule_name = TL_IS_6614; suffix = TL_IS_6615; break;
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			submodule_name = TL_IS_6616; suffix = TL_IS_6617; break;
		case GLOBAL_PLM:
			submodule_name = TL_IS_6618; suffix = TL_IS_6619; break;
		case ATTRIBUTE_PLM:
		case PROPERTY_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, property_ptype_RPSYM);
			submodule_name = TL_IS_6620; suffix = TL_IS_6621; break;
	}
	if ((Str__len(submodule_name) > 0) && (subpackage_type == NULL))
		subpackage_type = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);

}
#line 321 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (Str__len(submodule_name) > 0) {
		content_at = CompileSplatsStage__make_submodule(I, step, submodule_name, P);
		
{
#line 354 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(subpackage_name)
	if (suffix) {
		WRITE_TO(subpackage_name, "%S_%S", identifier, suffix);
	} else {
		WRITE_TO(subpackage_name, "assimilated_directive_%d",
			++css->no_assimilated_directives);
	}
	inter_package *subpackage =
		Produce__make_subpackage(&content_at, subpackage_name, subpackage_type);
	InterBookmark__move_into_package(&content_at, subpackage);
	DISCARD_TEXT(subpackage_name)

}
#line 324 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	} else {
		content_at = InterBookmark__after_this_node(P);
	}

}
#line 299 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_symbol *made_s;
	
{
#line 369 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	made_s = CompileSplatsStage__make_socketed_symbol(&content_at, identifier);
	if (Wiring__is_wired(made_s)) {
		inter_symbol *external_name = Wiring__wired_to(made_s);
		Wiring__wire_to(external_name, made_s);
		Wiring__wire_to(made_s, NULL);
	}
	SymbolAnnotation__set_b(made_s, ASSIMILATED_IANN, 1);
	if (directive == FAKEACTION_PLM) SymbolAnnotation__set_b(made_s, FAKE_ACTION_IANN, TRUE);
	if (directive == OBJECT_PLM) SymbolAnnotation__set_b(made_s, OBJECT_IANN, TRUE);
	if (directive == VERB_PLM) InterSymbol__set_flag(made_s, MAKE_NAME_UNIQUE_ISYMF);

}
#line 302 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	CompileSplatsStage__apply_annotations(SplatInstruction__I6_annotation(P),
		SplatInstruction__namespace(P), made_s);
	if ((directive == ATTRIBUTE_PLM) || (directive == PROPERTY_PLM))
	    
{
#line 381 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	inter_symbol *id_s = CompileSplatsStage__make_socketed_symbol(IBM, TL_IS_6622);
	InterSymbol__set_flag(id_s, MAKE_NAME_UNIQUE_ISYMF);
	Produce__guard(ConstantInstruction__new(IBM, id_s,
		InterTypes__unchecked(), InterValuePairs__number(0),
		(inter_ti) InterBookmark__baseline(IBM) + 1, NULL));

}
#line 306 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	
{
#line 389 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	switch (directive) {
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			
{
#line 412 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 414 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(ConstantInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 394 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case GLOBAL_PLM:
			
{
#line 419 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 421 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(VariableInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 397 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case PROPERTY_PLM:
			
{
#line 426 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s, InterTypes__unchecked(),
		B, NULL));

}
#line 400 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case ATTRIBUTE_PLM:
			
{
#line 431 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s,
		InterTypes__from_constructor_code(INT2_ITCONC), B, NULL));

}
#line 403 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case VERB_PLM:
		case ARRAY_PLM:
		    
{
#line 444 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	text_stream *conts = NULL;
	int as_bytes = FALSE, bounded = FALSE, grammatical = FALSE;
	inter_ti annot = INVALID_IANN;
	
{
#line 489 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == ARRAY_PLM) {
		if (Regexp__match(&mr, value, U" *--> *(%c*?) *")) {
			conts = mr.exp[0];
		} else if (Regexp__match(&mr, value, U" *-> *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE;
		} else if (Regexp__match(&mr, value, U" *table *(%c*?) *")) {
			conts = mr.exp[0]; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *buffer *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *string *(%c*?) *")) {
			I6Errors__issue(
				"cannot make array '%S': the 'string' initialiser is unsupported",
				identifier);
		} else {
			I6Errors__issue(
				"cannot make array '%S': the initial value syntax is unrecognised",
				identifier);
		}
	} else {
		conts = value; grammatical = TRUE;
	}

}
#line 448 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (annot != INVALID_IANN) SymbolAnnotation__set_b(made_s, annot, TRUE);

	inter_pair val_pile[MAX_ASSIMILATED_ARRAY_ENTRIES];
	int no_assimilated_array_entries = 0;
	if (directive == ARRAY_PLM)
		
{
#line 524 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, conts, U" *%[ *(%c*?) *%] *"))
		
{
#line 532 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *entries = mr.exp[0];
	int sq = FALSE, dq = FALSE, from = 0;
	for (int i=0; i<Str__len(entries); i++) {
		inchar32_t c = Str__get_at(entries, i);
		if ((c == ';') && (sq == FALSE) && (dq == FALSE)) {
			int to = i-1;
			
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 538 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			from = i+1;
		}
		if ((c == '\'') && (dq == FALSE)) {
			if (sq == FALSE) sq = TRUE;
			else if ((sq) && (Str__get_at(entries, i-1) != '\\')) sq = FALSE;
		}
		if ((c == '\"') && (sq == FALSE)) {
			if (dq == FALSE) dq = TRUE;
			else dq = FALSE;
		}
	}
	if (Str__len(entries) > from) {
		int to = Str__len(entries) - 1;
		
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 552 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 526 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 528 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Regexp__dispose_of(&mr);

}
#line 454 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 615 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int NT = 0, next_is_action = FALSE, finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		if (next_is_action) WRITE_TO(value, "##");
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 620 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (next_is_action) 
{
#line 659 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Wiring__find_socket(I, value) == NULL) {
		inter_bookmark IBM_d = CompileSplatsStage__make_submodule(I, step, TL_IS_6632, P);
		inter_bookmark *IBM = &IBM_d;

		inter_package *action_package;
		
{
#line 673 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *ptype = RunningPipelines__get_symbol(step, action_ptype_RPSYM);
	if (ptype == NULL) ptype = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);
	TEMPORARY_TEXT(an)
	WRITE_TO(an, "assim_action_%d", ++css->no_assimilated_actions);
	action_package = Produce__make_subpackage(IBM, an, ptype);
	DISCARD_TEXT(an)

}
#line 664 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		InterBookmark__move_into_package(IBM, action_package);

		
{
#line 686 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_id_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6633);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_id_s,
		InterTypes__unchecked(), InterValuePairs__number(0), B, NULL));
	InterSymbol__set_flag(action_id_s, MAKE_NAME_UNIQUE_ISYMF);
	inter_symbol *assim_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6634);
	B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, assim_s,
		InterTypes__unchecked(), InterValuePairs__number(1), B, NULL));

}
#line 667 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 699 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_s = CompileSplatsStage__make_socketed_symbol(IBM, value);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_s,
		InterTypes__unchecked(), InterValuePairs__number(10000), B, NULL));
	inter_symbol *metadata_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6635);
	Produce__guard(ConstantInstruction__new(IBM, metadata_s,
		InterTypes__unchecked(), InterValuePairs__symbolic(IBM, action_s), B, NULL));

}
#line 668 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 715 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(fn_name)
	WRITE_TO(fn_name, "%SSub", value);
	Str__delete_first_character(fn_name);
	Str__delete_first_character(fn_name);
	inter_symbol *fn_s =
		InterSymbolsTable__create_with_unique_name(InterBookmark__scope(IBM), fn_name);
	inter_symbol *existing_fn_s = Wiring__find_socket(I, fn_name);
	if (existing_fn_s) Wiring__wire_to(fn_s, existing_fn_s);
	DISCARD_TEXT(fn_name)

}
#line 669 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 621 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		next_is_action = FALSE;
		if ((NT++ == 0) && (Str__eq(value, TL_IS_6627))) {
			inter_pair val = InterValuePairs__symbolic(IBM,
				RunningPipelines__ensure_symbol(step, verb_directive_meta_RPSYM,
					TL_IS_6628));
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 627 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		} else if (Str__len(value) > 0) {
			inter_pair val = InterValuePairs__undef(); int marker = NOT_APPLICABLE;
			
{
#line 734 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, &marker);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 630 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (marker == TRUE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_noun_filter_RPSYM,
						TL_IS_6629));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 635 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			} else if (marker == FALSE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_scope_filter_RPSYM,
						TL_IS_6630));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 640 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			}
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 642 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (Str__eq(value, TL_IS_6631)) next_is_action = TRUE;
		} else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 456 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_ti format;
	if (grammatical) {
		format = CONST_LIST_FORMAT_GRAMMAR;
	} else if ((no_assimilated_array_entries == 1) && (directive == ARRAY_PLM)) {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES_BY_EXTENT;
			else format = CONST_LIST_FORMAT_BYTES_BY_EXTENT;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS_BY_EXTENT;
			else format = CONST_LIST_FORMAT_WORDS_BY_EXTENT;
		}
	} else {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES;
			else format = CONST_LIST_FORMAT_BYTES;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS;
			else format = CONST_LIST_FORMAT_WORDS;
		}
	}
	Produce__guard(ConstantInstruction__new_list(IBM, made_s,
		InterTypes__from_constructor_code(LIST_ITCONC), format,
		no_assimilated_array_entries, val_pile, B, NULL));
	Regexp__dispose_of(&mr);

}
#line 407 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
	}

}
#line 308 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

}
#line 281 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		}
	} else {
		
{
#line 298 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark content_at;
	
{
#line 318 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *submodule_name = NULL;
	text_stream *suffix = NULL;
	inter_symbol *subpackage_type = NULL;
	
{
#line 330 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	switch (directive) {
		case VERB_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, command_ptype_RPSYM);
			submodule_name = TL_IS_6613; suffix = NULL; break;
		case ARRAY_PLM:
			submodule_name = TL_IS_6614; suffix = TL_IS_6615; break;
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			submodule_name = TL_IS_6616; suffix = TL_IS_6617; break;
		case GLOBAL_PLM:
			submodule_name = TL_IS_6618; suffix = TL_IS_6619; break;
		case ATTRIBUTE_PLM:
		case PROPERTY_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, property_ptype_RPSYM);
			submodule_name = TL_IS_6620; suffix = TL_IS_6621; break;
	}
	if ((Str__len(submodule_name) > 0) && (subpackage_type == NULL))
		subpackage_type = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);

}
#line 321 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (Str__len(submodule_name) > 0) {
		content_at = CompileSplatsStage__make_submodule(I, step, submodule_name, P);
		
{
#line 354 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(subpackage_name)
	if (suffix) {
		WRITE_TO(subpackage_name, "%S_%S", identifier, suffix);
	} else {
		WRITE_TO(subpackage_name, "assimilated_directive_%d",
			++css->no_assimilated_directives);
	}
	inter_package *subpackage =
		Produce__make_subpackage(&content_at, subpackage_name, subpackage_type);
	InterBookmark__move_into_package(&content_at, subpackage);
	DISCARD_TEXT(subpackage_name)

}
#line 324 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	} else {
		content_at = InterBookmark__after_this_node(P);
	}

}
#line 299 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_symbol *made_s;
	
{
#line 369 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	made_s = CompileSplatsStage__make_socketed_symbol(&content_at, identifier);
	if (Wiring__is_wired(made_s)) {
		inter_symbol *external_name = Wiring__wired_to(made_s);
		Wiring__wire_to(external_name, made_s);
		Wiring__wire_to(made_s, NULL);
	}
	SymbolAnnotation__set_b(made_s, ASSIMILATED_IANN, 1);
	if (directive == FAKEACTION_PLM) SymbolAnnotation__set_b(made_s, FAKE_ACTION_IANN, TRUE);
	if (directive == OBJECT_PLM) SymbolAnnotation__set_b(made_s, OBJECT_IANN, TRUE);
	if (directive == VERB_PLM) InterSymbol__set_flag(made_s, MAKE_NAME_UNIQUE_ISYMF);

}
#line 302 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	CompileSplatsStage__apply_annotations(SplatInstruction__I6_annotation(P),
		SplatInstruction__namespace(P), made_s);
	if ((directive == ATTRIBUTE_PLM) || (directive == PROPERTY_PLM))
	    
{
#line 381 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	inter_symbol *id_s = CompileSplatsStage__make_socketed_symbol(IBM, TL_IS_6622);
	InterSymbol__set_flag(id_s, MAKE_NAME_UNIQUE_ISYMF);
	Produce__guard(ConstantInstruction__new(IBM, id_s,
		InterTypes__unchecked(), InterValuePairs__number(0),
		(inter_ti) InterBookmark__baseline(IBM) + 1, NULL));

}
#line 306 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	
{
#line 389 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	switch (directive) {
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			
{
#line 412 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 414 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(ConstantInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 394 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case GLOBAL_PLM:
			
{
#line 419 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 421 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(VariableInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 397 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case PROPERTY_PLM:
			
{
#line 426 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s, InterTypes__unchecked(),
		B, NULL));

}
#line 400 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case ATTRIBUTE_PLM:
			
{
#line 431 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s,
		InterTypes__from_constructor_code(INT2_ITCONC), B, NULL));

}
#line 403 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case VERB_PLM:
		case ARRAY_PLM:
		    
{
#line 444 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	text_stream *conts = NULL;
	int as_bytes = FALSE, bounded = FALSE, grammatical = FALSE;
	inter_ti annot = INVALID_IANN;
	
{
#line 489 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == ARRAY_PLM) {
		if (Regexp__match(&mr, value, U" *--> *(%c*?) *")) {
			conts = mr.exp[0];
		} else if (Regexp__match(&mr, value, U" *-> *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE;
		} else if (Regexp__match(&mr, value, U" *table *(%c*?) *")) {
			conts = mr.exp[0]; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *buffer *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *string *(%c*?) *")) {
			I6Errors__issue(
				"cannot make array '%S': the 'string' initialiser is unsupported",
				identifier);
		} else {
			I6Errors__issue(
				"cannot make array '%S': the initial value syntax is unrecognised",
				identifier);
		}
	} else {
		conts = value; grammatical = TRUE;
	}

}
#line 448 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (annot != INVALID_IANN) SymbolAnnotation__set_b(made_s, annot, TRUE);

	inter_pair val_pile[MAX_ASSIMILATED_ARRAY_ENTRIES];
	int no_assimilated_array_entries = 0;
	if (directive == ARRAY_PLM)
		
{
#line 524 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, conts, U" *%[ *(%c*?) *%] *"))
		
{
#line 532 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *entries = mr.exp[0];
	int sq = FALSE, dq = FALSE, from = 0;
	for (int i=0; i<Str__len(entries); i++) {
		inchar32_t c = Str__get_at(entries, i);
		if ((c == ';') && (sq == FALSE) && (dq == FALSE)) {
			int to = i-1;
			
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 538 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			from = i+1;
		}
		if ((c == '\'') && (dq == FALSE)) {
			if (sq == FALSE) sq = TRUE;
			else if ((sq) && (Str__get_at(entries, i-1) != '\\')) sq = FALSE;
		}
		if ((c == '\"') && (sq == FALSE)) {
			if (dq == FALSE) dq = TRUE;
			else dq = FALSE;
		}
	}
	if (Str__len(entries) > from) {
		int to = Str__len(entries) - 1;
		
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 552 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 526 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 528 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Regexp__dispose_of(&mr);

}
#line 454 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 615 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int NT = 0, next_is_action = FALSE, finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		if (next_is_action) WRITE_TO(value, "##");
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 620 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (next_is_action) 
{
#line 659 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Wiring__find_socket(I, value) == NULL) {
		inter_bookmark IBM_d = CompileSplatsStage__make_submodule(I, step, TL_IS_6632, P);
		inter_bookmark *IBM = &IBM_d;

		inter_package *action_package;
		
{
#line 673 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *ptype = RunningPipelines__get_symbol(step, action_ptype_RPSYM);
	if (ptype == NULL) ptype = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);
	TEMPORARY_TEXT(an)
	WRITE_TO(an, "assim_action_%d", ++css->no_assimilated_actions);
	action_package = Produce__make_subpackage(IBM, an, ptype);
	DISCARD_TEXT(an)

}
#line 664 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		InterBookmark__move_into_package(IBM, action_package);

		
{
#line 686 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_id_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6633);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_id_s,
		InterTypes__unchecked(), InterValuePairs__number(0), B, NULL));
	InterSymbol__set_flag(action_id_s, MAKE_NAME_UNIQUE_ISYMF);
	inter_symbol *assim_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6634);
	B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, assim_s,
		InterTypes__unchecked(), InterValuePairs__number(1), B, NULL));

}
#line 667 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 699 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_s = CompileSplatsStage__make_socketed_symbol(IBM, value);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_s,
		InterTypes__unchecked(), InterValuePairs__number(10000), B, NULL));
	inter_symbol *metadata_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6635);
	Produce__guard(ConstantInstruction__new(IBM, metadata_s,
		InterTypes__unchecked(), InterValuePairs__symbolic(IBM, action_s), B, NULL));

}
#line 668 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 715 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(fn_name)
	WRITE_TO(fn_name, "%SSub", value);
	Str__delete_first_character(fn_name);
	Str__delete_first_character(fn_name);
	inter_symbol *fn_s =
		InterSymbolsTable__create_with_unique_name(InterBookmark__scope(IBM), fn_name);
	inter_symbol *existing_fn_s = Wiring__find_socket(I, fn_name);
	if (existing_fn_s) Wiring__wire_to(fn_s, existing_fn_s);
	DISCARD_TEXT(fn_name)

}
#line 669 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 621 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		next_is_action = FALSE;
		if ((NT++ == 0) && (Str__eq(value, TL_IS_6627))) {
			inter_pair val = InterValuePairs__symbolic(IBM,
				RunningPipelines__ensure_symbol(step, verb_directive_meta_RPSYM,
					TL_IS_6628));
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 627 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		} else if (Str__len(value) > 0) {
			inter_pair val = InterValuePairs__undef(); int marker = NOT_APPLICABLE;
			
{
#line 734 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, &marker);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 630 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (marker == TRUE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_noun_filter_RPSYM,
						TL_IS_6629));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 635 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			} else if (marker == FALSE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_scope_filter_RPSYM,
						TL_IS_6630));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 640 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			}
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 642 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (Str__eq(value, TL_IS_6631)) next_is_action = TRUE;
		} else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 456 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_ti format;
	if (grammatical) {
		format = CONST_LIST_FORMAT_GRAMMAR;
	} else if ((no_assimilated_array_entries == 1) && (directive == ARRAY_PLM)) {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES_BY_EXTENT;
			else format = CONST_LIST_FORMAT_BYTES_BY_EXTENT;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS_BY_EXTENT;
			else format = CONST_LIST_FORMAT_WORDS_BY_EXTENT;
		}
	} else {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES;
			else format = CONST_LIST_FORMAT_BYTES;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS;
			else format = CONST_LIST_FORMAT_WORDS;
		}
	}
	Produce__guard(ConstantInstruction__new_list(IBM, made_s,
		InterTypes__from_constructor_code(LIST_ITCONC), format,
		no_assimilated_array_entries, val_pile, B, NULL));
	Regexp__dispose_of(&mr);

}
#line 407 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
	}

}
#line 308 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

}
#line 284 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 180 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		NodePlacement__remove(P);
		DISCARD_TEXT(identifier)
	}
	Regexp__dispose_of(&mr);

}
#line 85 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
				break;
			case ROUTINE_PLM:
			case STUB_PLM:
				
{
#line 779 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	I6Errors__set_current_location_near_splat(P);
	text_stream *raw_identifier = NULL, *local_var_names = NULL, *body = NULL;
	match_results mr = Regexp__create_mr();
	int line_offset = 0;
	if (SplatInstruction__plm(P) == ROUTINE_PLM) 
{
#line 796 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *S = SplatInstruction__splatter(P);
	int pos = 0;
	if (Regexp__match(&mr, S, U" *%[ *([A-Za-z0-9_`]+) *; *(%c*)")) {
		raw_identifier = mr.exp[0]; body = mr.exp[1]; pos = mr.exp_at[1];
	} else if (Regexp__match(&mr, S, U" *%[ *([A-Za-z0-9_`]+) *(%c*?); *(%c*)")) {
		raw_identifier = mr.exp[0]; local_var_names = mr.exp[1]; body = mr.exp[2]; pos = mr.exp_at[2];
	} else if (Regexp__match(&mr, S, U" *%[ *(%c+?) *; *(%c*)")) {
		I6Errors__issue("invalid Inform 6 routine declaration: '%S'", mr.exp[0]);
	} else {
		text_stream *start = Str__duplicate(S);
		Str__truncate(start, 50);
		I6Errors__issue("invalid Inform 6 routine declaration: '%S'", start);
	}
	for (int i=0; i<pos; i++)
		if (Str__get_at(S, i) == '\n')
			line_offset++;

}
#line 783 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (SplatInstruction__plm(P) == STUB_PLM) 
{
#line 837 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *S = SplatInstruction__splatter(P);
	if (Regexp__match(&mr, S, U" *%C+ *([A-Za-z0-9_`]+) (%d+);%c*")) {
		raw_identifier = mr.exp[0];
		local_var_names = Str__new();
		int N = Str__atoi(mr.exp[1], 0);
		if ((N<0) || (N>15)) N = 1;
		for (int i=1; i<=N; i++) WRITE_TO(local_var_names, "x%d ", i);
		body = Str__duplicate(TL_IS_6636);
	} else {
		text_stream *start = Str__duplicate(S);
		Str__truncate(start, 50);
		I6Errors__issue("invalid #Stub declaration: '%S'", start);
	}

}
#line 784 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (raw_identifier) {
		TEMPORARY_TEXT(identifier)
		text_stream *NS = SplatInstruction__namespace(P);
		if (Str__len(NS) > 0) WRITE_TO(identifier, "%S`", NS);
		WRITE_TO(identifier, "%S", raw_identifier);
		
{
#line 865 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark content_at = CompileSplatsStage__make_submodule(I, step, TL_IS_6637, P);
	inter_bookmark *IBM = &content_at;
	inter_package *OP, *IP; 
	
{
#line 872 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *fnt = RunningPipelines__get_symbol(step, function_ptype_RPSYM);
	if (fnt == NULL) fnt = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);
	TEMPORARY_TEXT(fname)
	WRITE_TO(fname, "%S_fn", identifier);
	OP = Produce__make_subpackage(IBM, fname, fnt);
	DISCARD_TEXT(fname)

}
#line 868 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	
{
#line 880 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	InterBookmark__move_into_package(IBM, OP);
	IP = Produce__make_subpackage(IBM, identifier,
		RunningPipelines__get_symbol(step, code_ptype_RPSYM));
	if (Wiring__find_socket(InterBookmark__tree(IBM), identifier) == NULL)
		Wiring__socket(InterBookmark__tree(IBM), identifier,
			PackageInstruction__name_symbol(IP));
	CompileSplatsStage__apply_annotations(SplatInstruction__I6_annotation(P),
		SplatInstruction__namespace(P), PackageInstruction__name_symbol(IP));

	inter_bookmark inner_save = InterBookmark__snapshot(IBM);
	InterBookmark__move_into_package(IBM, IP);
	inter_bookmark block_bookmark = InterBookmark__snapshot(IBM);
	if (local_var_names) 
{
#line 898 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(local_var_names);
	while (TRUE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 901 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) == 0) break;
		int invalid = FALSE;
		for (int i=0; i<Str__len(value); i++) {
			inchar32_t c = Str__get_at(value, i);
			if ((i == 0) && (Characters__isdigit(c))) invalid = TRUE;
			if ((c != '_') && (Characters__isalnum(c) == FALSE) &&
				(Characters__isdigit(c) == FALSE)) invalid = TRUE;
		}
		if (invalid) {
			text_stream *err = Str__new();
			WRITE_TO(err, "'%S' in function '%S'", value, identifier);
			I6Errors__issue("invalid Inform 6 local variable name: %S", err);
		}
		inter_symbol *loc_name =
			InterSymbolsTable__create_with_unique_name(InterPackage__scope(IP), value);
		InterSymbol__make_local(loc_name);
		inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
		Produce__guard(LocalInstruction__new(IBM, loc_name, InterTypes__unchecked(), B, NULL));
		DISCARD_TEXT(value)
	}

}
#line 892 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	
{
#line 924 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	Produce__guard(CodeInstruction__new(IBM,
		(int) (inter_ti) InterBookmark__baseline(IBM) + 1, NULL));

}
#line 893 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (Str__len(body) > 0) 
{
#line 928 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int L = Str__len(body) - 1;
	while ((L>0) && (Str__get_at(body, L) != ']')) L--;
	while ((L>0) && (Characters__is_whitespace(Str__get_at(body, L-1)))) L--;
	Str__truncate(body, L);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	text_provenance prov = I6Errors__get_current_location();
	Provenance__advance_line(&prov, line_offset);
	CompileSplatsStage__function_body(css, IBM, IP, B, body, block_bookmark, identifier,
		SplatInstruction__namespace(P), prov);

}
#line 894 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	*IBM = inner_save;

}
#line 869 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

}
#line 790 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		NodePlacement__remove(P);
		DISCARD_TEXT(identifier)
	}

}
#line 89 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
				break;
			case ORIGSOURCE_PLM:
				
{
#line 150 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	I6Errors__set_current_location_near_splat(P);
	match_results mr = Regexp__create_mr();
	text_stream *origfilestr = NULL;
	int origline = 0;
	int proceed = TRUE;
	
{
#line 232 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *S = SplatInstruction__splatter(P);
	if (Regexp__match(&mr, S, U" *%C+ \"(%C*)\" (%d+) *; *")) {
		origfilestr = mr.exp[0];
		origline = Str__atoi(mr.exp[1], 0);
	}
	else if (Regexp__match(&mr, S, U" *%C+ \"(%C*)\" *; *")) {
		origfilestr = mr.exp[0];
	}
	else if (Regexp__match(&mr, S, U" *%C+ *; *")) {
		
	}
	else {
		I6Errors__issue("Unable to parse ORIGSOURCE_PLM: '%S'", S);
		proceed = FALSE;
	}

}
#line 155 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (proceed) {
		inter_bookmark content_at = InterBookmark__after_this_node(P);
		inter_bookmark *IBM = &content_at;
		inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
		text_provenance prov = Provenance__at_file_and_line(origfilestr, origline);
		Produce__guard(ProvenanceInstruction__new_from_provenance(IBM, prov, B, NULL));
		NodePlacement__remove(P);
	}
	Regexp__dispose_of(&mr);

}
#line 92 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
				break;
		}
	}
}

#line 98 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
void CompileSplatsStage__visitor2(inter_tree *I, inter_tree_node *P, void *state) {
	compile_splats_state *css = (compile_splats_state *) state;
	pipeline_step *step = css->from_step;
	if (Inode__is(P, PACKAGE_IST)) {
		inter_package *pack = PackageInstruction__at_this_head(P);
		inter_symbol *ptype = InterPackage__type(pack);
		if (Str__eq(InterSymbol__identifier(ptype), TL_IS_6610))
			step->pipeline->ephemera.assimilation_modules[step->tree_argument] = pack;
	}
	if (Inode__is(P, SPLAT_IST)) {
		inter_ti directive = SplatInstruction__plm(P);
		switch (directive) {
			case ARRAY_PLM:
			case DEFAULT_PLM:
			case CONSTANT_PLM:
			case FAKEACTION_PLM:
			case OBJECT_PLM:
			case VERB_PLM:
				
{
#line 169 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	I6Errors__set_current_location_near_splat(P);
	match_results mr = Regexp__create_mr();
	text_stream *raw_identifier = NULL, *value = NULL;
	int proceed = TRUE;
	
{
#line 201 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *S = SplatInstruction__splatter(P);
	if (directive == VERB_PLM) {
		if (Regexp__match(&mr, S, U" *%C+ (%c*?) *; *")) {
			raw_identifier = TL_IS_6612; value = mr.exp[0];
		} else {
			LOG("Unable to parse start of VERB_PLM: '%S'\n", S); proceed = FALSE;
		}
	} else {
		if (Regexp__match(&mr, S, U" *%C+ *(%C+?)(--> *%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ *(%C+?)(-> *%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*?) *; *")) {
			raw_identifier = mr.exp[0];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*) *= *(%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*) (%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else {
			LOG("Unable to parse start of constant: '%S'\n", S); proceed = FALSE;
		}
		if (directive == OBJECT_PLM) value = NULL;
	}
	Str__trim_all_white_space_at_end(raw_identifier);

}
#line 173 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (proceed) {
		
{
#line 253 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == FAKEACTION_PLM) {
		text_stream *old = raw_identifier;
		raw_identifier = Str__new();
		WRITE_TO(raw_identifier, "##%S", old);
	}

}
#line 175 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		TEMPORARY_TEXT(identifier)
		text_stream *NS = SplatInstruction__namespace(P);
		if (Str__len(NS) > 0) WRITE_TO(identifier, "%S`", NS);
		WRITE_TO(identifier, "%S", raw_identifier);
		
{
#line 278 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == DEFAULT_PLM) {
		if (Wiring__find_socket(I, identifier) == NULL) {
			directive = CONSTANT_PLM;
			
{
#line 298 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark content_at;
	
{
#line 318 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *submodule_name = NULL;
	text_stream *suffix = NULL;
	inter_symbol *subpackage_type = NULL;
	
{
#line 330 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	switch (directive) {
		case VERB_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, command_ptype_RPSYM);
			submodule_name = TL_IS_6613; suffix = NULL; break;
		case ARRAY_PLM:
			submodule_name = TL_IS_6614; suffix = TL_IS_6615; break;
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			submodule_name = TL_IS_6616; suffix = TL_IS_6617; break;
		case GLOBAL_PLM:
			submodule_name = TL_IS_6618; suffix = TL_IS_6619; break;
		case ATTRIBUTE_PLM:
		case PROPERTY_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, property_ptype_RPSYM);
			submodule_name = TL_IS_6620; suffix = TL_IS_6621; break;
	}
	if ((Str__len(submodule_name) > 0) && (subpackage_type == NULL))
		subpackage_type = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);

}
#line 321 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (Str__len(submodule_name) > 0) {
		content_at = CompileSplatsStage__make_submodule(I, step, submodule_name, P);
		
{
#line 354 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(subpackage_name)
	if (suffix) {
		WRITE_TO(subpackage_name, "%S_%S", identifier, suffix);
	} else {
		WRITE_TO(subpackage_name, "assimilated_directive_%d",
			++css->no_assimilated_directives);
	}
	inter_package *subpackage =
		Produce__make_subpackage(&content_at, subpackage_name, subpackage_type);
	InterBookmark__move_into_package(&content_at, subpackage);
	DISCARD_TEXT(subpackage_name)

}
#line 324 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	} else {
		content_at = InterBookmark__after_this_node(P);
	}

}
#line 299 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_symbol *made_s;
	
{
#line 369 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	made_s = CompileSplatsStage__make_socketed_symbol(&content_at, identifier);
	if (Wiring__is_wired(made_s)) {
		inter_symbol *external_name = Wiring__wired_to(made_s);
		Wiring__wire_to(external_name, made_s);
		Wiring__wire_to(made_s, NULL);
	}
	SymbolAnnotation__set_b(made_s, ASSIMILATED_IANN, 1);
	if (directive == FAKEACTION_PLM) SymbolAnnotation__set_b(made_s, FAKE_ACTION_IANN, TRUE);
	if (directive == OBJECT_PLM) SymbolAnnotation__set_b(made_s, OBJECT_IANN, TRUE);
	if (directive == VERB_PLM) InterSymbol__set_flag(made_s, MAKE_NAME_UNIQUE_ISYMF);

}
#line 302 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	CompileSplatsStage__apply_annotations(SplatInstruction__I6_annotation(P),
		SplatInstruction__namespace(P), made_s);
	if ((directive == ATTRIBUTE_PLM) || (directive == PROPERTY_PLM))
	    
{
#line 381 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	inter_symbol *id_s = CompileSplatsStage__make_socketed_symbol(IBM, TL_IS_6622);
	InterSymbol__set_flag(id_s, MAKE_NAME_UNIQUE_ISYMF);
	Produce__guard(ConstantInstruction__new(IBM, id_s,
		InterTypes__unchecked(), InterValuePairs__number(0),
		(inter_ti) InterBookmark__baseline(IBM) + 1, NULL));

}
#line 306 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	
{
#line 389 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	switch (directive) {
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			
{
#line 412 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 414 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(ConstantInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 394 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case GLOBAL_PLM:
			
{
#line 419 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 421 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(VariableInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 397 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case PROPERTY_PLM:
			
{
#line 426 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s, InterTypes__unchecked(),
		B, NULL));

}
#line 400 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case ATTRIBUTE_PLM:
			
{
#line 431 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s,
		InterTypes__from_constructor_code(INT2_ITCONC), B, NULL));

}
#line 403 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case VERB_PLM:
		case ARRAY_PLM:
		    
{
#line 444 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	text_stream *conts = NULL;
	int as_bytes = FALSE, bounded = FALSE, grammatical = FALSE;
	inter_ti annot = INVALID_IANN;
	
{
#line 489 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == ARRAY_PLM) {
		if (Regexp__match(&mr, value, U" *--> *(%c*?) *")) {
			conts = mr.exp[0];
		} else if (Regexp__match(&mr, value, U" *-> *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE;
		} else if (Regexp__match(&mr, value, U" *table *(%c*?) *")) {
			conts = mr.exp[0]; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *buffer *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *string *(%c*?) *")) {
			I6Errors__issue(
				"cannot make array '%S': the 'string' initialiser is unsupported",
				identifier);
		} else {
			I6Errors__issue(
				"cannot make array '%S': the initial value syntax is unrecognised",
				identifier);
		}
	} else {
		conts = value; grammatical = TRUE;
	}

}
#line 448 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (annot != INVALID_IANN) SymbolAnnotation__set_b(made_s, annot, TRUE);

	inter_pair val_pile[MAX_ASSIMILATED_ARRAY_ENTRIES];
	int no_assimilated_array_entries = 0;
	if (directive == ARRAY_PLM)
		
{
#line 524 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, conts, U" *%[ *(%c*?) *%] *"))
		
{
#line 532 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *entries = mr.exp[0];
	int sq = FALSE, dq = FALSE, from = 0;
	for (int i=0; i<Str__len(entries); i++) {
		inchar32_t c = Str__get_at(entries, i);
		if ((c == ';') && (sq == FALSE) && (dq == FALSE)) {
			int to = i-1;
			
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 538 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			from = i+1;
		}
		if ((c == '\'') && (dq == FALSE)) {
			if (sq == FALSE) sq = TRUE;
			else if ((sq) && (Str__get_at(entries, i-1) != '\\')) sq = FALSE;
		}
		if ((c == '\"') && (sq == FALSE)) {
			if (dq == FALSE) dq = TRUE;
			else dq = FALSE;
		}
	}
	if (Str__len(entries) > from) {
		int to = Str__len(entries) - 1;
		
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 552 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 526 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 528 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Regexp__dispose_of(&mr);

}
#line 454 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 615 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int NT = 0, next_is_action = FALSE, finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		if (next_is_action) WRITE_TO(value, "##");
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 620 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (next_is_action) 
{
#line 659 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Wiring__find_socket(I, value) == NULL) {
		inter_bookmark IBM_d = CompileSplatsStage__make_submodule(I, step, TL_IS_6632, P);
		inter_bookmark *IBM = &IBM_d;

		inter_package *action_package;
		
{
#line 673 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *ptype = RunningPipelines__get_symbol(step, action_ptype_RPSYM);
	if (ptype == NULL) ptype = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);
	TEMPORARY_TEXT(an)
	WRITE_TO(an, "assim_action_%d", ++css->no_assimilated_actions);
	action_package = Produce__make_subpackage(IBM, an, ptype);
	DISCARD_TEXT(an)

}
#line 664 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		InterBookmark__move_into_package(IBM, action_package);

		
{
#line 686 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_id_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6633);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_id_s,
		InterTypes__unchecked(), InterValuePairs__number(0), B, NULL));
	InterSymbol__set_flag(action_id_s, MAKE_NAME_UNIQUE_ISYMF);
	inter_symbol *assim_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6634);
	B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, assim_s,
		InterTypes__unchecked(), InterValuePairs__number(1), B, NULL));

}
#line 667 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 699 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_s = CompileSplatsStage__make_socketed_symbol(IBM, value);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_s,
		InterTypes__unchecked(), InterValuePairs__number(10000), B, NULL));
	inter_symbol *metadata_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6635);
	Produce__guard(ConstantInstruction__new(IBM, metadata_s,
		InterTypes__unchecked(), InterValuePairs__symbolic(IBM, action_s), B, NULL));

}
#line 668 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 715 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(fn_name)
	WRITE_TO(fn_name, "%SSub", value);
	Str__delete_first_character(fn_name);
	Str__delete_first_character(fn_name);
	inter_symbol *fn_s =
		InterSymbolsTable__create_with_unique_name(InterBookmark__scope(IBM), fn_name);
	inter_symbol *existing_fn_s = Wiring__find_socket(I, fn_name);
	if (existing_fn_s) Wiring__wire_to(fn_s, existing_fn_s);
	DISCARD_TEXT(fn_name)

}
#line 669 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 621 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		next_is_action = FALSE;
		if ((NT++ == 0) && (Str__eq(value, TL_IS_6627))) {
			inter_pair val = InterValuePairs__symbolic(IBM,
				RunningPipelines__ensure_symbol(step, verb_directive_meta_RPSYM,
					TL_IS_6628));
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 627 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		} else if (Str__len(value) > 0) {
			inter_pair val = InterValuePairs__undef(); int marker = NOT_APPLICABLE;
			
{
#line 734 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, &marker);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 630 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (marker == TRUE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_noun_filter_RPSYM,
						TL_IS_6629));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 635 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			} else if (marker == FALSE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_scope_filter_RPSYM,
						TL_IS_6630));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 640 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			}
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 642 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (Str__eq(value, TL_IS_6631)) next_is_action = TRUE;
		} else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 456 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_ti format;
	if (grammatical) {
		format = CONST_LIST_FORMAT_GRAMMAR;
	} else if ((no_assimilated_array_entries == 1) && (directive == ARRAY_PLM)) {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES_BY_EXTENT;
			else format = CONST_LIST_FORMAT_BYTES_BY_EXTENT;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS_BY_EXTENT;
			else format = CONST_LIST_FORMAT_WORDS_BY_EXTENT;
		}
	} else {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES;
			else format = CONST_LIST_FORMAT_BYTES;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS;
			else format = CONST_LIST_FORMAT_WORDS;
		}
	}
	Produce__guard(ConstantInstruction__new_list(IBM, made_s,
		InterTypes__from_constructor_code(LIST_ITCONC), format,
		no_assimilated_array_entries, val_pile, B, NULL));
	Regexp__dispose_of(&mr);

}
#line 407 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
	}

}
#line 308 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

}
#line 281 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		}
	} else {
		
{
#line 298 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark content_at;
	
{
#line 318 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *submodule_name = NULL;
	text_stream *suffix = NULL;
	inter_symbol *subpackage_type = NULL;
	
{
#line 330 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	switch (directive) {
		case VERB_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, command_ptype_RPSYM);
			submodule_name = TL_IS_6613; suffix = NULL; break;
		case ARRAY_PLM:
			submodule_name = TL_IS_6614; suffix = TL_IS_6615; break;
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			submodule_name = TL_IS_6616; suffix = TL_IS_6617; break;
		case GLOBAL_PLM:
			submodule_name = TL_IS_6618; suffix = TL_IS_6619; break;
		case ATTRIBUTE_PLM:
		case PROPERTY_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, property_ptype_RPSYM);
			submodule_name = TL_IS_6620; suffix = TL_IS_6621; break;
	}
	if ((Str__len(submodule_name) > 0) && (subpackage_type == NULL))
		subpackage_type = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);

}
#line 321 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (Str__len(submodule_name) > 0) {
		content_at = CompileSplatsStage__make_submodule(I, step, submodule_name, P);
		
{
#line 354 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(subpackage_name)
	if (suffix) {
		WRITE_TO(subpackage_name, "%S_%S", identifier, suffix);
	} else {
		WRITE_TO(subpackage_name, "assimilated_directive_%d",
			++css->no_assimilated_directives);
	}
	inter_package *subpackage =
		Produce__make_subpackage(&content_at, subpackage_name, subpackage_type);
	InterBookmark__move_into_package(&content_at, subpackage);
	DISCARD_TEXT(subpackage_name)

}
#line 324 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	} else {
		content_at = InterBookmark__after_this_node(P);
	}

}
#line 299 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_symbol *made_s;
	
{
#line 369 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	made_s = CompileSplatsStage__make_socketed_symbol(&content_at, identifier);
	if (Wiring__is_wired(made_s)) {
		inter_symbol *external_name = Wiring__wired_to(made_s);
		Wiring__wire_to(external_name, made_s);
		Wiring__wire_to(made_s, NULL);
	}
	SymbolAnnotation__set_b(made_s, ASSIMILATED_IANN, 1);
	if (directive == FAKEACTION_PLM) SymbolAnnotation__set_b(made_s, FAKE_ACTION_IANN, TRUE);
	if (directive == OBJECT_PLM) SymbolAnnotation__set_b(made_s, OBJECT_IANN, TRUE);
	if (directive == VERB_PLM) InterSymbol__set_flag(made_s, MAKE_NAME_UNIQUE_ISYMF);

}
#line 302 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	CompileSplatsStage__apply_annotations(SplatInstruction__I6_annotation(P),
		SplatInstruction__namespace(P), made_s);
	if ((directive == ATTRIBUTE_PLM) || (directive == PROPERTY_PLM))
	    
{
#line 381 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	inter_symbol *id_s = CompileSplatsStage__make_socketed_symbol(IBM, TL_IS_6622);
	InterSymbol__set_flag(id_s, MAKE_NAME_UNIQUE_ISYMF);
	Produce__guard(ConstantInstruction__new(IBM, id_s,
		InterTypes__unchecked(), InterValuePairs__number(0),
		(inter_ti) InterBookmark__baseline(IBM) + 1, NULL));

}
#line 306 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	
{
#line 389 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	switch (directive) {
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			
{
#line 412 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 414 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(ConstantInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 394 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case GLOBAL_PLM:
			
{
#line 419 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 421 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(VariableInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 397 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case PROPERTY_PLM:
			
{
#line 426 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s, InterTypes__unchecked(),
		B, NULL));

}
#line 400 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case ATTRIBUTE_PLM:
			
{
#line 431 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s,
		InterTypes__from_constructor_code(INT2_ITCONC), B, NULL));

}
#line 403 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case VERB_PLM:
		case ARRAY_PLM:
		    
{
#line 444 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	text_stream *conts = NULL;
	int as_bytes = FALSE, bounded = FALSE, grammatical = FALSE;
	inter_ti annot = INVALID_IANN;
	
{
#line 489 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == ARRAY_PLM) {
		if (Regexp__match(&mr, value, U" *--> *(%c*?) *")) {
			conts = mr.exp[0];
		} else if (Regexp__match(&mr, value, U" *-> *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE;
		} else if (Regexp__match(&mr, value, U" *table *(%c*?) *")) {
			conts = mr.exp[0]; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *buffer *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *string *(%c*?) *")) {
			I6Errors__issue(
				"cannot make array '%S': the 'string' initialiser is unsupported",
				identifier);
		} else {
			I6Errors__issue(
				"cannot make array '%S': the initial value syntax is unrecognised",
				identifier);
		}
	} else {
		conts = value; grammatical = TRUE;
	}

}
#line 448 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (annot != INVALID_IANN) SymbolAnnotation__set_b(made_s, annot, TRUE);

	inter_pair val_pile[MAX_ASSIMILATED_ARRAY_ENTRIES];
	int no_assimilated_array_entries = 0;
	if (directive == ARRAY_PLM)
		
{
#line 524 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, conts, U" *%[ *(%c*?) *%] *"))
		
{
#line 532 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *entries = mr.exp[0];
	int sq = FALSE, dq = FALSE, from = 0;
	for (int i=0; i<Str__len(entries); i++) {
		inchar32_t c = Str__get_at(entries, i);
		if ((c == ';') && (sq == FALSE) && (dq == FALSE)) {
			int to = i-1;
			
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 538 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			from = i+1;
		}
		if ((c == '\'') && (dq == FALSE)) {
			if (sq == FALSE) sq = TRUE;
			else if ((sq) && (Str__get_at(entries, i-1) != '\\')) sq = FALSE;
		}
		if ((c == '\"') && (sq == FALSE)) {
			if (dq == FALSE) dq = TRUE;
			else dq = FALSE;
		}
	}
	if (Str__len(entries) > from) {
		int to = Str__len(entries) - 1;
		
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 552 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 526 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 528 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Regexp__dispose_of(&mr);

}
#line 454 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 615 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int NT = 0, next_is_action = FALSE, finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		if (next_is_action) WRITE_TO(value, "##");
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 620 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (next_is_action) 
{
#line 659 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Wiring__find_socket(I, value) == NULL) {
		inter_bookmark IBM_d = CompileSplatsStage__make_submodule(I, step, TL_IS_6632, P);
		inter_bookmark *IBM = &IBM_d;

		inter_package *action_package;
		
{
#line 673 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *ptype = RunningPipelines__get_symbol(step, action_ptype_RPSYM);
	if (ptype == NULL) ptype = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);
	TEMPORARY_TEXT(an)
	WRITE_TO(an, "assim_action_%d", ++css->no_assimilated_actions);
	action_package = Produce__make_subpackage(IBM, an, ptype);
	DISCARD_TEXT(an)

}
#line 664 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		InterBookmark__move_into_package(IBM, action_package);

		
{
#line 686 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_id_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6633);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_id_s,
		InterTypes__unchecked(), InterValuePairs__number(0), B, NULL));
	InterSymbol__set_flag(action_id_s, MAKE_NAME_UNIQUE_ISYMF);
	inter_symbol *assim_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6634);
	B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, assim_s,
		InterTypes__unchecked(), InterValuePairs__number(1), B, NULL));

}
#line 667 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 699 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_s = CompileSplatsStage__make_socketed_symbol(IBM, value);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_s,
		InterTypes__unchecked(), InterValuePairs__number(10000), B, NULL));
	inter_symbol *metadata_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6635);
	Produce__guard(ConstantInstruction__new(IBM, metadata_s,
		InterTypes__unchecked(), InterValuePairs__symbolic(IBM, action_s), B, NULL));

}
#line 668 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 715 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(fn_name)
	WRITE_TO(fn_name, "%SSub", value);
	Str__delete_first_character(fn_name);
	Str__delete_first_character(fn_name);
	inter_symbol *fn_s =
		InterSymbolsTable__create_with_unique_name(InterBookmark__scope(IBM), fn_name);
	inter_symbol *existing_fn_s = Wiring__find_socket(I, fn_name);
	if (existing_fn_s) Wiring__wire_to(fn_s, existing_fn_s);
	DISCARD_TEXT(fn_name)

}
#line 669 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 621 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		next_is_action = FALSE;
		if ((NT++ == 0) && (Str__eq(value, TL_IS_6627))) {
			inter_pair val = InterValuePairs__symbolic(IBM,
				RunningPipelines__ensure_symbol(step, verb_directive_meta_RPSYM,
					TL_IS_6628));
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 627 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		} else if (Str__len(value) > 0) {
			inter_pair val = InterValuePairs__undef(); int marker = NOT_APPLICABLE;
			
{
#line 734 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, &marker);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 630 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (marker == TRUE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_noun_filter_RPSYM,
						TL_IS_6629));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 635 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			} else if (marker == FALSE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_scope_filter_RPSYM,
						TL_IS_6630));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 640 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			}
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 642 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (Str__eq(value, TL_IS_6631)) next_is_action = TRUE;
		} else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 456 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_ti format;
	if (grammatical) {
		format = CONST_LIST_FORMAT_GRAMMAR;
	} else if ((no_assimilated_array_entries == 1) && (directive == ARRAY_PLM)) {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES_BY_EXTENT;
			else format = CONST_LIST_FORMAT_BYTES_BY_EXTENT;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS_BY_EXTENT;
			else format = CONST_LIST_FORMAT_WORDS_BY_EXTENT;
		}
	} else {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES;
			else format = CONST_LIST_FORMAT_BYTES;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS;
			else format = CONST_LIST_FORMAT_WORDS;
		}
	}
	Produce__guard(ConstantInstruction__new_list(IBM, made_s,
		InterTypes__from_constructor_code(LIST_ITCONC), format,
		no_assimilated_array_entries, val_pile, B, NULL));
	Regexp__dispose_of(&mr);

}
#line 407 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
	}

}
#line 308 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

}
#line 284 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 180 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		NodePlacement__remove(P);
		DISCARD_TEXT(identifier)
	}
	Regexp__dispose_of(&mr);

}
#line 116 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
				break;
		}
	}
}

#line 122 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
void CompileSplatsStage__visitor3(inter_tree *I, inter_tree_node *P, void *state) {
	compile_splats_state *css = (compile_splats_state *) state;
	pipeline_step *step = css->from_step;
	if (Inode__is(P, PACKAGE_IST)) {
		inter_package *pack = PackageInstruction__at_this_head(P);
		inter_symbol *ptype = InterPackage__type(pack);
		if (Str__eq(InterSymbol__identifier(ptype), TL_IS_6611))
			step->pipeline->ephemera.assimilation_modules[step->tree_argument] = pack;
	}
	if (Inode__is(P, SPLAT_IST)) {
		inter_ti directive = SplatInstruction__plm(P);
		switch (directive) {
			case GLOBAL_PLM:
				
{
#line 169 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	I6Errors__set_current_location_near_splat(P);
	match_results mr = Regexp__create_mr();
	text_stream *raw_identifier = NULL, *value = NULL;
	int proceed = TRUE;
	
{
#line 201 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *S = SplatInstruction__splatter(P);
	if (directive == VERB_PLM) {
		if (Regexp__match(&mr, S, U" *%C+ (%c*?) *; *")) {
			raw_identifier = TL_IS_6612; value = mr.exp[0];
		} else {
			LOG("Unable to parse start of VERB_PLM: '%S'\n", S); proceed = FALSE;
		}
	} else {
		if (Regexp__match(&mr, S, U" *%C+ *(%C+?)(--> *%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ *(%C+?)(-> *%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*?) *; *")) {
			raw_identifier = mr.exp[0];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*) *= *(%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else if (Regexp__match(&mr, S, U" *%C+ (%C*) (%c*?) *; *")) {
			raw_identifier = mr.exp[0]; value = mr.exp[1];
		} else {
			LOG("Unable to parse start of constant: '%S'\n", S); proceed = FALSE;
		}
		if (directive == OBJECT_PLM) value = NULL;
	}
	Str__trim_all_white_space_at_end(raw_identifier);

}
#line 173 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (proceed) {
		
{
#line 253 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == FAKEACTION_PLM) {
		text_stream *old = raw_identifier;
		raw_identifier = Str__new();
		WRITE_TO(raw_identifier, "##%S", old);
	}

}
#line 175 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		TEMPORARY_TEXT(identifier)
		text_stream *NS = SplatInstruction__namespace(P);
		if (Str__len(NS) > 0) WRITE_TO(identifier, "%S`", NS);
		WRITE_TO(identifier, "%S", raw_identifier);
		
{
#line 278 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == DEFAULT_PLM) {
		if (Wiring__find_socket(I, identifier) == NULL) {
			directive = CONSTANT_PLM;
			
{
#line 298 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark content_at;
	
{
#line 318 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *submodule_name = NULL;
	text_stream *suffix = NULL;
	inter_symbol *subpackage_type = NULL;
	
{
#line 330 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	switch (directive) {
		case VERB_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, command_ptype_RPSYM);
			submodule_name = TL_IS_6613; suffix = NULL; break;
		case ARRAY_PLM:
			submodule_name = TL_IS_6614; suffix = TL_IS_6615; break;
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			submodule_name = TL_IS_6616; suffix = TL_IS_6617; break;
		case GLOBAL_PLM:
			submodule_name = TL_IS_6618; suffix = TL_IS_6619; break;
		case ATTRIBUTE_PLM:
		case PROPERTY_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, property_ptype_RPSYM);
			submodule_name = TL_IS_6620; suffix = TL_IS_6621; break;
	}
	if ((Str__len(submodule_name) > 0) && (subpackage_type == NULL))
		subpackage_type = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);

}
#line 321 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (Str__len(submodule_name) > 0) {
		content_at = CompileSplatsStage__make_submodule(I, step, submodule_name, P);
		
{
#line 354 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(subpackage_name)
	if (suffix) {
		WRITE_TO(subpackage_name, "%S_%S", identifier, suffix);
	} else {
		WRITE_TO(subpackage_name, "assimilated_directive_%d",
			++css->no_assimilated_directives);
	}
	inter_package *subpackage =
		Produce__make_subpackage(&content_at, subpackage_name, subpackage_type);
	InterBookmark__move_into_package(&content_at, subpackage);
	DISCARD_TEXT(subpackage_name)

}
#line 324 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	} else {
		content_at = InterBookmark__after_this_node(P);
	}

}
#line 299 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_symbol *made_s;
	
{
#line 369 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	made_s = CompileSplatsStage__make_socketed_symbol(&content_at, identifier);
	if (Wiring__is_wired(made_s)) {
		inter_symbol *external_name = Wiring__wired_to(made_s);
		Wiring__wire_to(external_name, made_s);
		Wiring__wire_to(made_s, NULL);
	}
	SymbolAnnotation__set_b(made_s, ASSIMILATED_IANN, 1);
	if (directive == FAKEACTION_PLM) SymbolAnnotation__set_b(made_s, FAKE_ACTION_IANN, TRUE);
	if (directive == OBJECT_PLM) SymbolAnnotation__set_b(made_s, OBJECT_IANN, TRUE);
	if (directive == VERB_PLM) InterSymbol__set_flag(made_s, MAKE_NAME_UNIQUE_ISYMF);

}
#line 302 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	CompileSplatsStage__apply_annotations(SplatInstruction__I6_annotation(P),
		SplatInstruction__namespace(P), made_s);
	if ((directive == ATTRIBUTE_PLM) || (directive == PROPERTY_PLM))
	    
{
#line 381 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	inter_symbol *id_s = CompileSplatsStage__make_socketed_symbol(IBM, TL_IS_6622);
	InterSymbol__set_flag(id_s, MAKE_NAME_UNIQUE_ISYMF);
	Produce__guard(ConstantInstruction__new(IBM, id_s,
		InterTypes__unchecked(), InterValuePairs__number(0),
		(inter_ti) InterBookmark__baseline(IBM) + 1, NULL));

}
#line 306 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	
{
#line 389 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	switch (directive) {
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			
{
#line 412 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 414 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(ConstantInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 394 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case GLOBAL_PLM:
			
{
#line 419 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 421 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(VariableInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 397 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case PROPERTY_PLM:
			
{
#line 426 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s, InterTypes__unchecked(),
		B, NULL));

}
#line 400 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case ATTRIBUTE_PLM:
			
{
#line 431 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s,
		InterTypes__from_constructor_code(INT2_ITCONC), B, NULL));

}
#line 403 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case VERB_PLM:
		case ARRAY_PLM:
		    
{
#line 444 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	text_stream *conts = NULL;
	int as_bytes = FALSE, bounded = FALSE, grammatical = FALSE;
	inter_ti annot = INVALID_IANN;
	
{
#line 489 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == ARRAY_PLM) {
		if (Regexp__match(&mr, value, U" *--> *(%c*?) *")) {
			conts = mr.exp[0];
		} else if (Regexp__match(&mr, value, U" *-> *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE;
		} else if (Regexp__match(&mr, value, U" *table *(%c*?) *")) {
			conts = mr.exp[0]; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *buffer *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *string *(%c*?) *")) {
			I6Errors__issue(
				"cannot make array '%S': the 'string' initialiser is unsupported",
				identifier);
		} else {
			I6Errors__issue(
				"cannot make array '%S': the initial value syntax is unrecognised",
				identifier);
		}
	} else {
		conts = value; grammatical = TRUE;
	}

}
#line 448 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (annot != INVALID_IANN) SymbolAnnotation__set_b(made_s, annot, TRUE);

	inter_pair val_pile[MAX_ASSIMILATED_ARRAY_ENTRIES];
	int no_assimilated_array_entries = 0;
	if (directive == ARRAY_PLM)
		
{
#line 524 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, conts, U" *%[ *(%c*?) *%] *"))
		
{
#line 532 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *entries = mr.exp[0];
	int sq = FALSE, dq = FALSE, from = 0;
	for (int i=0; i<Str__len(entries); i++) {
		inchar32_t c = Str__get_at(entries, i);
		if ((c == ';') && (sq == FALSE) && (dq == FALSE)) {
			int to = i-1;
			
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 538 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			from = i+1;
		}
		if ((c == '\'') && (dq == FALSE)) {
			if (sq == FALSE) sq = TRUE;
			else if ((sq) && (Str__get_at(entries, i-1) != '\\')) sq = FALSE;
		}
		if ((c == '\"') && (sq == FALSE)) {
			if (dq == FALSE) dq = TRUE;
			else dq = FALSE;
		}
	}
	if (Str__len(entries) > from) {
		int to = Str__len(entries) - 1;
		
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 552 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 526 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 528 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Regexp__dispose_of(&mr);

}
#line 454 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 615 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int NT = 0, next_is_action = FALSE, finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		if (next_is_action) WRITE_TO(value, "##");
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 620 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (next_is_action) 
{
#line 659 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Wiring__find_socket(I, value) == NULL) {
		inter_bookmark IBM_d = CompileSplatsStage__make_submodule(I, step, TL_IS_6632, P);
		inter_bookmark *IBM = &IBM_d;

		inter_package *action_package;
		
{
#line 673 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *ptype = RunningPipelines__get_symbol(step, action_ptype_RPSYM);
	if (ptype == NULL) ptype = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);
	TEMPORARY_TEXT(an)
	WRITE_TO(an, "assim_action_%d", ++css->no_assimilated_actions);
	action_package = Produce__make_subpackage(IBM, an, ptype);
	DISCARD_TEXT(an)

}
#line 664 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		InterBookmark__move_into_package(IBM, action_package);

		
{
#line 686 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_id_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6633);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_id_s,
		InterTypes__unchecked(), InterValuePairs__number(0), B, NULL));
	InterSymbol__set_flag(action_id_s, MAKE_NAME_UNIQUE_ISYMF);
	inter_symbol *assim_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6634);
	B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, assim_s,
		InterTypes__unchecked(), InterValuePairs__number(1), B, NULL));

}
#line 667 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 699 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_s = CompileSplatsStage__make_socketed_symbol(IBM, value);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_s,
		InterTypes__unchecked(), InterValuePairs__number(10000), B, NULL));
	inter_symbol *metadata_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6635);
	Produce__guard(ConstantInstruction__new(IBM, metadata_s,
		InterTypes__unchecked(), InterValuePairs__symbolic(IBM, action_s), B, NULL));

}
#line 668 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 715 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(fn_name)
	WRITE_TO(fn_name, "%SSub", value);
	Str__delete_first_character(fn_name);
	Str__delete_first_character(fn_name);
	inter_symbol *fn_s =
		InterSymbolsTable__create_with_unique_name(InterBookmark__scope(IBM), fn_name);
	inter_symbol *existing_fn_s = Wiring__find_socket(I, fn_name);
	if (existing_fn_s) Wiring__wire_to(fn_s, existing_fn_s);
	DISCARD_TEXT(fn_name)

}
#line 669 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 621 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		next_is_action = FALSE;
		if ((NT++ == 0) && (Str__eq(value, TL_IS_6627))) {
			inter_pair val = InterValuePairs__symbolic(IBM,
				RunningPipelines__ensure_symbol(step, verb_directive_meta_RPSYM,
					TL_IS_6628));
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 627 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		} else if (Str__len(value) > 0) {
			inter_pair val = InterValuePairs__undef(); int marker = NOT_APPLICABLE;
			
{
#line 734 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, &marker);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 630 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (marker == TRUE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_noun_filter_RPSYM,
						TL_IS_6629));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 635 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			} else if (marker == FALSE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_scope_filter_RPSYM,
						TL_IS_6630));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 640 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			}
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 642 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (Str__eq(value, TL_IS_6631)) next_is_action = TRUE;
		} else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 456 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_ti format;
	if (grammatical) {
		format = CONST_LIST_FORMAT_GRAMMAR;
	} else if ((no_assimilated_array_entries == 1) && (directive == ARRAY_PLM)) {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES_BY_EXTENT;
			else format = CONST_LIST_FORMAT_BYTES_BY_EXTENT;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS_BY_EXTENT;
			else format = CONST_LIST_FORMAT_WORDS_BY_EXTENT;
		}
	} else {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES;
			else format = CONST_LIST_FORMAT_BYTES;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS;
			else format = CONST_LIST_FORMAT_WORDS;
		}
	}
	Produce__guard(ConstantInstruction__new_list(IBM, made_s,
		InterTypes__from_constructor_code(LIST_ITCONC), format,
		no_assimilated_array_entries, val_pile, B, NULL));
	Regexp__dispose_of(&mr);

}
#line 407 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
	}

}
#line 308 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

}
#line 281 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		}
	} else {
		
{
#line 298 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark content_at;
	
{
#line 318 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *submodule_name = NULL;
	text_stream *suffix = NULL;
	inter_symbol *subpackage_type = NULL;
	
{
#line 330 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	switch (directive) {
		case VERB_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, command_ptype_RPSYM);
			submodule_name = TL_IS_6613; suffix = NULL; break;
		case ARRAY_PLM:
			submodule_name = TL_IS_6614; suffix = TL_IS_6615; break;
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			submodule_name = TL_IS_6616; suffix = TL_IS_6617; break;
		case GLOBAL_PLM:
			submodule_name = TL_IS_6618; suffix = TL_IS_6619; break;
		case ATTRIBUTE_PLM:
		case PROPERTY_PLM:
			subpackage_type = RunningPipelines__get_symbol(step, property_ptype_RPSYM);
			submodule_name = TL_IS_6620; suffix = TL_IS_6621; break;
	}
	if ((Str__len(submodule_name) > 0) && (subpackage_type == NULL))
		subpackage_type = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);

}
#line 321 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (Str__len(submodule_name) > 0) {
		content_at = CompileSplatsStage__make_submodule(I, step, submodule_name, P);
		
{
#line 354 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(subpackage_name)
	if (suffix) {
		WRITE_TO(subpackage_name, "%S_%S", identifier, suffix);
	} else {
		WRITE_TO(subpackage_name, "assimilated_directive_%d",
			++css->no_assimilated_directives);
	}
	inter_package *subpackage =
		Produce__make_subpackage(&content_at, subpackage_name, subpackage_type);
	InterBookmark__move_into_package(&content_at, subpackage);
	DISCARD_TEXT(subpackage_name)

}
#line 324 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	} else {
		content_at = InterBookmark__after_this_node(P);
	}

}
#line 299 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_symbol *made_s;
	
{
#line 369 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	made_s = CompileSplatsStage__make_socketed_symbol(&content_at, identifier);
	if (Wiring__is_wired(made_s)) {
		inter_symbol *external_name = Wiring__wired_to(made_s);
		Wiring__wire_to(external_name, made_s);
		Wiring__wire_to(made_s, NULL);
	}
	SymbolAnnotation__set_b(made_s, ASSIMILATED_IANN, 1);
	if (directive == FAKEACTION_PLM) SymbolAnnotation__set_b(made_s, FAKE_ACTION_IANN, TRUE);
	if (directive == OBJECT_PLM) SymbolAnnotation__set_b(made_s, OBJECT_IANN, TRUE);
	if (directive == VERB_PLM) InterSymbol__set_flag(made_s, MAKE_NAME_UNIQUE_ISYMF);

}
#line 302 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	CompileSplatsStage__apply_annotations(SplatInstruction__I6_annotation(P),
		SplatInstruction__namespace(P), made_s);
	if ((directive == ATTRIBUTE_PLM) || (directive == PROPERTY_PLM))
	    
{
#line 381 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	inter_symbol *id_s = CompileSplatsStage__make_socketed_symbol(IBM, TL_IS_6622);
	InterSymbol__set_flag(id_s, MAKE_NAME_UNIQUE_ISYMF);
	Produce__guard(ConstantInstruction__new(IBM, id_s,
		InterTypes__unchecked(), InterValuePairs__number(0),
		(inter_ti) InterBookmark__baseline(IBM) + 1, NULL));

}
#line 306 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	
{
#line 389 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_bookmark *IBM = &content_at;
	switch (directive) {
		case CONSTANT_PLM:
		case FAKEACTION_PLM:
		case OBJECT_PLM:
			
{
#line 412 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 414 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(ConstantInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 394 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case GLOBAL_PLM:
			
{
#line 419 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_pair val = InterValuePairs__undef();
	
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 421 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Produce__guard(VariableInstruction__new(IBM, made_s, InterTypes__unchecked(),
		val, B, NULL));

}
#line 397 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case PROPERTY_PLM:
			
{
#line 426 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s, InterTypes__unchecked(),
		B, NULL));

}
#line 400 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case ATTRIBUTE_PLM:
			
{
#line 431 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(PropertyInstruction__new(IBM, made_s,
		InterTypes__from_constructor_code(INT2_ITCONC), B, NULL));

}
#line 403 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
		case VERB_PLM:
		case ARRAY_PLM:
		    
{
#line 444 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	text_stream *conts = NULL;
	int as_bytes = FALSE, bounded = FALSE, grammatical = FALSE;
	inter_ti annot = INVALID_IANN;
	
{
#line 489 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (directive == ARRAY_PLM) {
		if (Regexp__match(&mr, value, U" *--> *(%c*?) *")) {
			conts = mr.exp[0];
		} else if (Regexp__match(&mr, value, U" *-> *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE;
		} else if (Regexp__match(&mr, value, U" *table *(%c*?) *")) {
			conts = mr.exp[0]; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *buffer *(%c*?) *")) {
			conts = mr.exp[0]; as_bytes = TRUE; bounded = TRUE;
		} else if (Regexp__match(&mr, value, U" *string *(%c*?) *")) {
			I6Errors__issue(
				"cannot make array '%S': the 'string' initialiser is unsupported",
				identifier);
		} else {
			I6Errors__issue(
				"cannot make array '%S': the initial value syntax is unrecognised",
				identifier);
		}
	} else {
		conts = value; grammatical = TRUE;
	}

}
#line 448 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (annot != INVALID_IANN) SymbolAnnotation__set_b(made_s, annot, TRUE);

	inter_pair val_pile[MAX_ASSIMILATED_ARRAY_ENTRIES];
	int no_assimilated_array_entries = 0;
	if (directive == ARRAY_PLM)
		
{
#line 524 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, conts, U" *%[ *(%c*?) *%] *"))
		
{
#line 532 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *entries = mr.exp[0];
	int sq = FALSE, dq = FALSE, from = 0;
	for (int i=0; i<Str__len(entries); i++) {
		inchar32_t c = Str__get_at(entries, i);
		if ((c == ';') && (sq == FALSE) && (dq == FALSE)) {
			int to = i-1;
			
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 538 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			from = i+1;
		}
		if ((c == '\'') && (dq == FALSE)) {
			if (sq == FALSE) sq = TRUE;
			else if ((sq) && (Str__get_at(entries, i-1) != '\\')) sq = FALSE;
		}
		if ((c == '\"') && (sq == FALSE)) {
			if (dq == FALSE) dq = TRUE;
			else dq = FALSE;
		}
	}
	if (Str__len(entries) > from) {
		int to = Str__len(entries) - 1;
		
{
#line 556 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	text_stream *full_conts = entries;
	int count_before = no_assimilated_array_entries;
	TEMPORARY_TEXT(conts)
	for (int j=from; j<=to; j++) PUT_TO(conts, Str__get_at(full_conts, j));
	
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 560 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	DISCARD_TEXT(conts)
	if (no_assimilated_array_entries == count_before)
		I6Errors__issue("array '%S' contains empty entry", identifier);
	if (no_assimilated_array_entries > count_before+1)
		I6Errors__issue(
			"multiple entries between ';' markers in array '%S'", identifier);

}
#line 552 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 526 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 569 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 573 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (Str__len(value) > 0) 
{
#line 579 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(value, TL_IS_6623))
		I6Errors__issue("array '%S' gives its size using operator '+' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6624))
		I6Errors__issue("array '%S' gives its size using operator '-' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6625))
		I6Errors__issue("array '%S' gives its size using operator '*' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else if (Str__eq(value, TL_IS_6626))
		I6Errors__issue("array '%S' gives its size using operator '/' "
			"(use brackets '(' ... ')' around the size for a calculated array size)",
			identifier);
	else {
		inter_pair val = InterValuePairs__undef();
		
{
#line 726 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, NULL);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 597 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 598 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 574 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
 else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 528 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	Regexp__dispose_of(&mr);

}
#line 454 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

	else
		
{
#line 615 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	string_position spos = Str__start(conts);
	int NT = 0, next_is_action = FALSE, finished = FALSE;
	while (finished == FALSE) {
		TEMPORARY_TEXT(value)
		if (next_is_action) WRITE_TO(value, "##");
		
{
#line 750 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int squoted = FALSE, dquoted = FALSE, bracketed = 0;
	while ((Str__in_range(spos)) && (Characters__is_whitespace(Str__get(spos))))
		spos = Str__forward(spos);
	while (Str__in_range(spos)) {
		inchar32_t c = Str__get(spos);
		if ((Characters__is_whitespace(c)) && (squoted == FALSE) &&
			(dquoted == FALSE) && (bracketed == 0)) break;
		if ((c == '\'') && (dquoted == FALSE)) squoted = (squoted)?FALSE:TRUE;
		if ((c == '\"') && (squoted == FALSE)) dquoted = (dquoted)?FALSE:TRUE;
		if ((c == '(') && (dquoted == FALSE) && (squoted == FALSE)) bracketed++;
		if ((c == ')') && (dquoted == FALSE) && (squoted == FALSE)) bracketed--;
		PUT_TO(value, c);
		spos = Str__forward(spos);
	}

}
#line 620 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		if (next_is_action) 
{
#line 659 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Wiring__find_socket(I, value) == NULL) {
		inter_bookmark IBM_d = CompileSplatsStage__make_submodule(I, step, TL_IS_6632, P);
		inter_bookmark *IBM = &IBM_d;

		inter_package *action_package;
		
{
#line 673 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *ptype = RunningPipelines__get_symbol(step, action_ptype_RPSYM);
	if (ptype == NULL) ptype = RunningPipelines__get_symbol(step, plain_ptype_RPSYM);
	TEMPORARY_TEXT(an)
	WRITE_TO(an, "assim_action_%d", ++css->no_assimilated_actions);
	action_package = Produce__make_subpackage(IBM, an, ptype);
	DISCARD_TEXT(an)

}
#line 664 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		InterBookmark__move_into_package(IBM, action_package);

		
{
#line 686 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_id_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6633);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_id_s,
		InterTypes__unchecked(), InterValuePairs__number(0), B, NULL));
	InterSymbol__set_flag(action_id_s, MAKE_NAME_UNIQUE_ISYMF);
	inter_symbol *assim_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6634);
	B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, assim_s,
		InterTypes__unchecked(), InterValuePairs__number(1), B, NULL));

}
#line 667 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 699 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *action_s = CompileSplatsStage__make_socketed_symbol(IBM, value);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, action_s,
		InterTypes__unchecked(), InterValuePairs__number(10000), B, NULL));
	inter_symbol *metadata_s = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), TL_IS_6635);
	Produce__guard(ConstantInstruction__new(IBM, metadata_s,
		InterTypes__unchecked(), InterValuePairs__symbolic(IBM, action_s), B, NULL));

}
#line 668 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		
{
#line 715 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(fn_name)
	WRITE_TO(fn_name, "%SSub", value);
	Str__delete_first_character(fn_name);
	Str__delete_first_character(fn_name);
	inter_symbol *fn_s =
		InterSymbolsTable__create_with_unique_name(InterBookmark__scope(IBM), fn_name);
	inter_symbol *existing_fn_s = Wiring__find_socket(I, fn_name);
	if (existing_fn_s) Wiring__wire_to(fn_s, existing_fn_s);
	DISCARD_TEXT(fn_name)

}
#line 669 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 621 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		next_is_action = FALSE;
		if ((NT++ == 0) && (Str__eq(value, TL_IS_6627))) {
			inter_pair val = InterValuePairs__symbolic(IBM,
				RunningPipelines__ensure_symbol(step, verb_directive_meta_RPSYM,
					TL_IS_6628));
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 627 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		} else if (Str__len(value) > 0) {
			inter_pair val = InterValuePairs__undef(); int marker = NOT_APPLICABLE;
			
{
#line 734 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__len(value) > 0) {
		val = CompileSplatsStage__value(step, IBM, value,
			(directive == VERB_PLM)?TRUE:FALSE, &marker);
	} else {
		val = InterValuePairs__number(0);
	}

}
#line 630 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (marker == TRUE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_noun_filter_RPSYM,
						TL_IS_6629));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 635 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			} else if (marker == FALSE) {
				inter_pair val = InterValuePairs__symbolic(IBM,
					RunningPipelines__ensure_symbol(step, verb_directive_scope_filter_RPSYM,
						TL_IS_6630));
				
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 640 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			}
			
{
#line 742 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (no_assimilated_array_entries >= MAX_ASSIMILATED_ARRAY_ENTRIES) {
		I6Errors__issue("excessively long Verb or Extend", NULL);
		break;
	}
	val_pile[no_assimilated_array_entries] = val;
	no_assimilated_array_entries++;

}
#line 642 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			if (Str__eq(value, TL_IS_6631)) next_is_action = TRUE;
		} else finished = TRUE;
		DISCARD_TEXT(value)
	}

}
#line 456 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_ti format;
	if (grammatical) {
		format = CONST_LIST_FORMAT_GRAMMAR;
	} else if ((no_assimilated_array_entries == 1) && (directive == ARRAY_PLM)) {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES_BY_EXTENT;
			else format = CONST_LIST_FORMAT_BYTES_BY_EXTENT;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS_BY_EXTENT;
			else format = CONST_LIST_FORMAT_WORDS_BY_EXTENT;
		}
	} else {
		if (as_bytes) {
			if (bounded) format = CONST_LIST_FORMAT_B_BYTES;
			else format = CONST_LIST_FORMAT_BYTES;
		} else {
			if (bounded) format = CONST_LIST_FORMAT_B_WORDS;
			else format = CONST_LIST_FORMAT_WORDS;
		}
	}
	Produce__guard(ConstantInstruction__new_list(IBM, made_s,
		InterTypes__from_constructor_code(LIST_ITCONC), format,
		no_assimilated_array_entries, val_pile, B, NULL));
	Regexp__dispose_of(&mr);

}
#line 407 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
			break;
	}

}
#line 308 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;

}
#line 284 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}

}
#line 180 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		NodePlacement__remove(P);
		DISCARD_TEXT(identifier)
	}
	Regexp__dispose_of(&mr);

}
#line 135 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
				break;
		}
	}
}

#line 941 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
void CompileSplatsStage__apply_annotations(text_stream *A, text_stream *NS, inter_symbol *S) {
	int apply_private = NOT_APPLICABLE, L = Str__len(NS);
	if (Str__get_last_char(NS) == '+') apply_private = FALSE;
	if (Str__get_last_char(NS) == '-') apply_private = TRUE;
	if (apply_private != NOT_APPLICABLE) L--;
	TEMPORARY_TEXT(N)
	if (L > 0) {
		for (int i=0; i<L; i++) PUT_TO(N, Str__get_at(NS, i));
		LOGIF(INTER_CONNECTORS, "Assign namespace '%S' to $3\n", N, S);
		InterSymbol__set_namespace(S, N);
	}
	if (Str__len(A) > 0) {
		LOGIF(INTER_CONNECTORS, "Trying to apply '%S' to $3\n", A, S);
		for (I6_annotation *IA = I6Annotations__parse(A); IA; IA = IA->next) {
			if (Str__eq_insensitive(IA->identifier, TL_IS_6638)) {
				if ((IA->terms == NULL) || (LinkedLists__len(IA->terms) == 0)) {
					if (apply_private == TRUE)
						I6Errors__issue("the +private annotation is redundant in namespace '%S'", N);
					apply_private = TRUE;
				} else {
					I6Errors__issue(
						"the +private annotation does not take any terms", NULL);
				}
			} else if (Str__eq_insensitive(IA->identifier, TL_IS_6639)) {
				if ((IA->terms == NULL) || (LinkedLists__len(IA->terms) == 0)) {
					if (apply_private == FALSE)
						I6Errors__issue("the +public annotation is redundant in namespace '%S'", N);
					apply_private = FALSE;
				} else {
					I6Errors__issue(
						"the +public annotation does not take any terms", NULL);
				}
			} else if (Str__eq_insensitive(IA->identifier, TL_IS_6640)) {
				text_stream *from = TL_IS_6641; int keeping = FALSE;
				if (IA->terms) {
					I6_annotation_term *term;
					LOOP_OVER_LINKED_LIST(term, I6_annotation_term, IA->terms)
						if (Str__eq_insensitive(term->key, TL_IS_6642)) {
							from = term->value;
						} else if (Str__eq_insensitive(term->key, TL_IS_6643)) {
							if (Str__eq(term->value, TL_IS_6644)) keeping = TRUE;
							else {
								I6Errors__issue(
									"expected 'from K' or 'keeping' in '+replacing(...)', not '%S'",
									term->value);
							}
						} else
							I6Errors__issue(
								"the +replacing annotation does not take the term '%S'",
								term->key);
				}
				InterSymbol__set_replacement(S, from);
				if (keeping) SymbolAnnotation__set_b(S, KEEPING_IANN, TRUE);
			} else if (Str__eq_insensitive(IA->identifier, TL_IS_6645)) {
				I6Errors__issue(
					"the annotation '%S' must be followed by a ';'", A);
			} else {
				I6Errors__issue(
					"the annotation '+%S' is not one of those allowed", IA->identifier);
			}
		}
	}
	if (apply_private == TRUE) SymbolAnnotation__set_b(S, PRIVATE_IANN, TRUE);
	DISCARD_TEXT(N)
}

#line 1023 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
inter_symbol *CompileSplatsStage__make_socketed_symbol(inter_bookmark *IBM,
	text_stream *identifier) {
	inter_symbol *new_symbol = InterSymbolsTable__create_with_unique_name(
		InterBookmark__scope(IBM), identifier);
	if (Wiring__find_socket(InterBookmark__tree(IBM), identifier) == NULL)
		Wiring__socket(InterBookmark__tree(IBM), identifier, new_symbol);
	return new_symbol;
}

#line 1048 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
inter_bookmark CompileSplatsStage__make_submodule(inter_tree *I, pipeline_step *step,
	text_stream *name, inter_tree_node *P) {
	if (RunningPipelines__get_symbol(step, submodule_ptype_RPSYM)) {
		inter_package *module_pack =
			step->pipeline->ephemera.assimilation_modules[step->tree_argument];
		if (module_pack) {
			inter_package *submodule_package = InterPackage__from_name(module_pack, name);
			if (submodule_package == NULL) {
				inter_bookmark IBM = InterBookmark__after_this_node(P);
				submodule_package = Produce__make_subpackage(&IBM, name,
					RunningPipelines__get_symbol(step, submodule_ptype_RPSYM));
				if (submodule_package == NULL) internal_error("could not create submodule");
			}
			return InterBookmark__at_end_of_this_package(submodule_package);
		}
	}
	return InterBookmark__after_this_node(P);
}

#line 1077 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
inter_pair CompileSplatsStage__value(pipeline_step *step, inter_bookmark *IBM,
	text_stream *S, int Verbal, int *marker) {
	inter_tree *I = InterBookmark__tree(IBM);
	int from = 0, to = Str__len(S)-1;
	if ((Str__get_at(S, from) == '\'') && (Str__get_at(S, to) == '\'')) {
		if (to - from == 2)
			
{
#line 1102 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inchar32_t c = Str__get_at(S, from + 1);
	return InterValuePairs__number((inter_ti) c);

}
#line 1083 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

		else if (Str__eq(S, TL_IS_6646))
			
{
#line 1106 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	return InterValuePairs__number((inter_ti) '\'');

}
#line 1085 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

		else
			
{
#line 1109 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_ti plural = FALSE; int before_slashes = TRUE;
	TEMPORARY_TEXT(dw)
	LOOP_THROUGH_TEXT(pos, S)
		if ((pos.index > from) && (pos.index < to)) {
			if ((Str__get(pos) == '/') && (Str__get(Str__forward(pos)) == '/'))
				before_slashes = FALSE;
			if (before_slashes) {
				PUT_TO(dw, Str__get(pos));
			} else {
				if (Str__get(pos) == 'p') plural = TRUE;
			}
		}
	inter_pair val;
	if (plural) val = InterValuePairs__from_plural_dword(IBM, dw);
	else val = InterValuePairs__from_singular_dword(IBM, dw);
	DISCARD_TEXT(dw)
	return val;

}
#line 1087 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}
	if ((Str__get_at(S, from) == '"') && (Str__get_at(S, to) == '"'))
		
{
#line 1128 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(dw)
	LOOP_THROUGH_TEXT(pos, S)
		if ((pos.index > from) && (pos.index < to))
			PUT_TO(dw, Str__get(pos));
	inter_pair val = InterValuePairs__from_text(IBM, dw);
	DISCARD_TEXT(dw)
	return val;

}
#line 1090 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (((Str__get_at(S, from) == '$') && (Str__get_at(S, from+1) == '+')) ||
		((Str__get_at(S, from) == '$') && (Str__get_at(S, from+1) == '-')))
		
{
#line 1137 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	TEMPORARY_TEXT(rw)
	LOOP_THROUGH_TEXT(pos, S)
		if ((pos.index > from + 1) && (pos.index <= to))
			PUT_TO(rw, Str__get(pos));
	inter_pair val = InterValuePairs__real_from_I6_notation(IBM, rw);
	DISCARD_TEXT(rw)
	return val;

}
#line 1093 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	
{
#line 1146 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	int sign = 1, bad = FALSE;
	unsigned int base = 10;
	if ((Str__get_at(S, from) == '(') && (Str__get_at(S, to) == ')')) { from++; to--; }
	while (Characters__is_whitespace(Str__get_at(S, from))) from++;
	while (Characters__is_whitespace(Str__get_at(S, to))) to--;
	if (Str__get_at(S, from) == '-') { sign = -1; from++; }
	else if (Str__get_at(S, from) == '$') {
		from++; base = 16;
		if (Str__get_at(S, from) == '$') {
			from++; base = 2;
		}
	}
	long long int N = 0;
	LOOP_THROUGH_TEXT(pos, S) {
		if (pos.index < from) continue;
		if (pos.index > to) continue;
		inchar32_t c = Str__get(pos), d = 0;
		if ((c >= 'a') && (c <= 'z')) d = c-'a'+10;
		else if ((c >= 'A') && (c <= 'Z')) d = c-'A'+10;
		else if ((c >= '0') && (c <= '9')) d = c-'0';
		else { bad = TRUE; break; }
		if (d > base) { bad = TRUE; break; }
		N = base*N + (long long int) d;
		if (pos.index > 34) { bad = TRUE; break; }
	}
	if (bad == FALSE) {
		N = sign*N;
		return InterValuePairs__number((inter_ti) N);
	}

}
#line 1094 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	
{
#line 1177 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(S, TL_IS_6647))  return InterValuePairs__number(1);
	if (Str__eq(S, TL_IS_6648)) return InterValuePairs__number(0);

}
#line 1095 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	if (Verbal) 
{
#line 1181 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	if (Str__eq(S, TL_IS_6649))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_divider_RPSYM, TL_IS_6650));
	if (Str__eq(S, TL_IS_6651))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_result_RPSYM, TL_IS_6652));
	if (Str__eq(S, TL_IS_6653))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_reverse_RPSYM, TL_IS_6654));
	if (Str__eq(S, TL_IS_6655))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_slash_RPSYM, TL_IS_6656));
	if (Str__eq(S, TL_IS_6657))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_special_RPSYM, TL_IS_6658));
	if (Str__eq(S, TL_IS_6659))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_number_RPSYM, TL_IS_6660));
	if (Str__eq(S, TL_IS_6661))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_noun_RPSYM, TL_IS_6662));
	if (Str__eq(S, TL_IS_6663))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_multi_RPSYM, TL_IS_6664));
	if (Str__eq(S, TL_IS_6665))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_multiinside_RPSYM, TL_IS_6666));
	if (Str__eq(S, TL_IS_6667))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_multiheld_RPSYM, TL_IS_6668));
	if (Str__eq(S, TL_IS_6669))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_held_RPSYM, TL_IS_6670));
	if (Str__eq(S, TL_IS_6671))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_creature_RPSYM, TL_IS_6672));
	if (Str__eq(S, TL_IS_6673))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_topic_RPSYM, TL_IS_6674));
	if (Str__eq(S, TL_IS_6675))
		return InterValuePairs__symbolic(IBM, RunningPipelines__ensure_symbol(step,
			verb_directive_multiexcept_RPSYM, TL_IS_6676));
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, S, U"scope=([A-Za-z0-9_`]+)")) {
		inter_symbol *symb = Wiring__cable_end(Wiring__find_socket(I, mr.exp[0]));
		if (symb) {
			if (marker) *marker = FALSE;
			return InterValuePairs__symbolic(IBM, symb);
		} else {
			I6Errors__issue("can't find any scope routine called '%S'", mr.exp[0]);
			return InterValuePairs__number(1);
		}
	}
	if (Regexp__match(&mr, S, U"noun=([A-Za-z0-9_`]+)")) {
		inter_symbol *symb = Wiring__cable_end(Wiring__find_socket(I, mr.exp[0]));
		if (symb) {
			if (marker) *marker = TRUE;
			return InterValuePairs__symbolic(IBM, symb);
		} else {
			I6Errors__issue("can't find any noun routine called '%S'", mr.exp[0]);
			return InterValuePairs__number(1);
		}
	}

}
#line 1096 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
    
{
#line 1246 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *symb = Wiring__find_socket(I, S);
	if (symb) {
		return InterValuePairs__symbolic(IBM, symb);
	}

}
#line 1097 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	
{
#line 1275 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_schema *sch =
		ParsingSchemas__from_text(S, I6Errors__get_current_location());
	int excess_tokens = FALSE;
	inter_symbol *result_s =
		CompileSplatsStage__compute_r(step, IBM, sch->node_tree, &excess_tokens);
	if (result_s == NULL) { 
		I6Errors__issue("Inform 6 constant too complex", S);
		return InterValuePairs__number(1);
	}
	return InterValuePairs__symbolic(IBM, result_s);

}
#line 1098 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
}

#line 1290 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
inter_symbol *CompileSplatsStage__compute_r(pipeline_step *step,
	inter_bookmark *IBM, inter_schema_node *isn, int *excess_tokens) {
	if (isn == NULL) return NULL;
	if (isn->isn_type == SUBEXPRESSION_ISNT)
		return CompileSplatsStage__compute_r(step, IBM, isn->child_node, excess_tokens);
	if (isn->isn_type == OPERATION_ISNT) {
		inter_ti op = 0;
		if (isn->isn_clarifier == PLUS_BIP) op = CONST_LIST_FORMAT_SUM;
		else if (isn->isn_clarifier == TIMES_BIP) op = CONST_LIST_FORMAT_PRODUCT;
		else if (isn->isn_clarifier == MINUS_BIP) op = CONST_LIST_FORMAT_DIFFERENCE;
		else if (isn->isn_clarifier == DIVIDE_BIP) op = CONST_LIST_FORMAT_QUOTIENT;
		else if (isn->isn_clarifier == UNARYMINUS_BIP) 
{
#line 1320 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *i2 = CompileSplatsStage__compute_r(step, IBM, isn->child_node, excess_tokens);
	if (i2 == NULL) return NULL;
	return CompileSplatsStage__compute_binary_op(CONST_LIST_FORMAT_DIFFERENCE, step, IBM, NULL, i2);

}
#line 1301 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"

		else return NULL;
		
{
#line 1314 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *i1 = CompileSplatsStage__compute_r(step, IBM, isn->child_node, excess_tokens);
	inter_symbol *i2 = CompileSplatsStage__compute_r(step, IBM, isn->child_node->next_node, excess_tokens);
	if ((i1 == NULL) || (i2 == NULL)) return NULL;
	return CompileSplatsStage__compute_binary_op(op, step, IBM, i1, i2);

}
#line 1303 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}
	if (isn->isn_type == EXPRESSION_ISNT) {
		inter_schema_token *t = isn->expression_tokens;
		if ((t == NULL) || (t->next)) { *excess_tokens = TRUE; return NULL; }
		return CompileSplatsStage__compute_eval(step, IBM, t);
	}
	return NULL;
}

#line 1344 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
inter_symbol *CompileSplatsStage__compute_binary_op(inter_ti op, pipeline_step *step,
	inter_bookmark *IBM, inter_symbol *i1, inter_symbol *i2) {
	inter_package *pack = InterBookmark__package(IBM);
	inter_symbol *result_s = CompileSplatsStage__new_ccv_symbol(pack);
	inter_ti MID = InterSymbolsTable__id_at_bookmark(IBM, result_s);
	inter_ti KID = InterTypes__to_TID(InterBookmark__scope(IBM), InterTypes__unchecked());
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	inter_tree_node *pair_list =
		Inode__new_with_3_data_fields(IBM, CONSTANT_IST, MID, KID, op, NULL, B);
	int pos = pair_list->W.extent;
	Inode__extend_instruction_by(pair_list, 4);
	if (i1) {
		InterValuePairs__set(pair_list, pos, InterValuePairs__symbolic(IBM, i1));
	} else {
		InterValuePairs__set(pair_list, pos, InterValuePairs__number(0));
	}
	if (i2) {
		InterValuePairs__set(pair_list, pos+2, InterValuePairs__symbolic(IBM, i2));
	} else {
		InterValuePairs__set(pair_list, pos+2, InterValuePairs__number(0));
	}
	Produce__guard(VerifyingInter__instruction(InterBookmark__package(IBM), pair_list));
	NodePlacement__move_to_moving_bookmark(pair_list, IBM);
	return result_s;
}

#line 1374 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
inter_symbol *CompileSplatsStage__compute_eval(pipeline_step *step,
	inter_bookmark *IBM, inter_schema_token *t) {
	inter_tree *I = InterBookmark__tree(IBM);
	switch (t->ist_type) {
		case NUMBER_ISTT:
		case BIN_NUMBER_ISTT:
		case HEX_NUMBER_ISTT: 
{
#line 1387 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_package *pack = InterBookmark__package(IBM);
	inter_pair val;
	if (t->constant_number >= 0) {
		val = InterValuePairs__number((inter_ti) t->constant_number);
	} else {
		val = InterValuePairs__number_from_I6_notation(t->material, NULL);
		if (InterValuePairs__is_undef(val))
			return NULL;
	}
	inter_symbol *result_s = CompileSplatsStage__new_ccv_symbol(pack);
	inter_ti B = (inter_ti) InterBookmark__baseline(IBM) + 1;
	Produce__guard(ConstantInstruction__new(IBM, result_s,
		InterTypes__unchecked(), val, B, NULL));
	return result_s;

}
#line 1380 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		case IDENTIFIER_ISTT: 
{
#line 1412 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	inter_symbol *result_s = LargeScale__find_architectural_symbol(I, t->material);
	if (result_s) return result_s;
	result_s = Wiring__find_socket(I, t->material);
	if (result_s) return result_s;
	return Wiring__plug(I, t->material);

}
#line 1381 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
	}
	return NULL;
}

#line 1423 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
int ccs_count = 0;
inter_symbol *CompileSplatsStage__new_ccv_symbol(inter_package *pack) {
	TEMPORARY_TEXT(NN)
	WRITE_TO(NN, "Computed_Constant_Value_%d", ccs_count++);
	inter_symbol *result_s =
		InterSymbolsTable__symbol_from_name_creating(InterPackage__scope(pack), NN);
	InterSymbol__set_flag(result_s, MAKE_NAME_UNIQUE_ISYMF);
	DISCARD_TEXT(NN)
	return result_s;
}

#line 1451 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
int CompileSplatsStage__function_body(compile_splats_state *css, inter_bookmark *IBM,
	inter_package *block_package, inter_ti offset, text_stream *body, inter_bookmark bb,
	text_stream *identifier, text_stream *namespace, text_provenance provenance) {
	if (Str__is_whitespace(body)) return FALSE;
	function_body_request *req = CREATE(function_body_request);
	req->block_bookmark = bb;
	req->enclosure = Packaging__enclosure(InterBookmark__tree(IBM));
	req->position = Packaging__bubble_at(IBM);
	req->block_package = block_package;
	req->pass2_offset = (int) offset - 2;
	req->body = Str__duplicate(body);
	req->identifier = Str__duplicate(identifier);
	req->namespace = Str__duplicate(namespace);
	req->provenance = provenance;
	ADD_TO_LINKED_LIST(req, function_body_request, css->function_bodies_to_compile);
	return TRUE;
}

#line 1474 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
int CompileSplatsStage__function_bodies(pipeline_step *step, compile_splats_state *css,
	inter_tree *I) {
	int errors_occurred = FALSE;
	function_body_request *req;
	LOOP_OVER_LINKED_LIST(req, function_body_request, css->function_bodies_to_compile) {
		LOGIF(SCHEMA_COMPILATION, "=======\n\nFunction (%S) len %d: '%S'\n\n",
			InterPackage__name(req->block_package), Str__len(req->body), req->body);
		if (Provenance__is_somewhere(req->provenance))
			LOGIF(SCHEMA_COMPILATION, "Function provenance %f, line %d\n\n",
				Provenance__get_filename(req->provenance),
				Provenance__get_line(req->provenance));
		inter_schema *sch = ParsingSchemas__from_text(req->body, req->provenance);
		if (LinkedLists__len(sch->parsing_errors) > 0) {
			CompileSplatsStage__report_kit_errors(sch, req);
		} else {
			if (Log__aspect_switched_on(SCHEMA_COMPILATION_DA)) InterSchemas__log(DL, sch);
			
{
#line 1500 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
	Produce__set_function(I, req->block_package);
	Packaging__set_state(I, &(req->position), req->enclosure);
	Produce__push_new_code_position(I, &(req->position));
	value_holster VH = Holsters__new(INTER_VOID_VHMODE);
	inter_symbols_table *scope1 = InterPackage__scope(req->block_package);
	inter_package *module_pack =
		step->pipeline->ephemera.assimilation_modules[step->tree_argument];
	inter_symbols_table *scope2 = InterPackage__scope(module_pack);
	identifier_finder finder = IdentifierFinders__common_names_only();
	IdentifierFinders__next_priority(&finder, scope1);
	IdentifierFinders__next_priority(&finder, scope2);
	IdentifierFinders__set_namespace(&finder, req->namespace);
	Produce__provenance(I, req->provenance);
	EmitInterSchemas__emit(I, &VH, sch, finder, NULL, NULL, NULL);
	Produce__provenance(I, Provenance__nowhere());
	CompileSplatsStage__report_kit_errors(sch, req);
	Produce__pop_code_position(I);
	Produce__set_function(I, NULL);

}
#line 1490 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
;
		}
		if (LinkedLists__len(sch->parsing_errors) > 0) errors_occurred = TRUE;
	}
	return errors_occurred;
}

#line 1522 "inter/pipeline-module/Chapter 3/Compile Splats Stage.w"
void CompileSplatsStage__report_kit_errors(inter_schema *sch, function_body_request *req) {
	if (LinkedLists__len(sch->parsing_errors) > 0) {
		schema_parsing_error *err;
		LOOP_OVER_LINKED_LIST(err, schema_parsing_error, sch->parsing_errors) {
			I6Errors__set_current_location(err->provenance);
			TEMPORARY_TEXT(msg)
			WRITE_TO(msg, "in function '%S': %S", req->identifier, err->message);
			I6Errors__issue("Inform 6 syntax error %S", msg);
			DISCARD_TEXT(msg)
		}
		I6Errors__clear_current_location();
	}
}

#line 30 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
attachment_instruction *LoadBinaryKitsStage__new_requirement(pathname *P, text_stream *attach) {
	attachment_instruction *link = CREATE(attachment_instruction);
	link->location = P;
	link->attachment_point = Str__duplicate(attach);
	return link;
}

#line 41 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
void LoadBinaryKitsStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6677,
		LoadBinaryKitsStage__run, NO_STAGE_ARG, FALSE);
}

#line 46 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
int LoadBinaryKitsStage__run(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	attachment_instruction *req;
	LOOP_OVER_LINKED_LIST(req, attachment_instruction, step->ephemera.requirements_list) {
		inter_tree *sidecar = InterTree__new();
		
{
#line 65 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	inter_architecture *A = PipelineModule__get_architecture();
	if (A == NULL) Errors__fatal("no -architecture given");
	filename *arch_file = Architectures__canonical_binary(req->location, A);
	if (TextFiles__exists(arch_file) == FALSE) continue;
	if (BinaryInter__test_file(arch_file)) BinaryInter__read(sidecar, arch_file);
	else TextualInter__read(sidecar, arch_file);

}
#line 51 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
;
		
{
#line 73 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	inter_package *sidecar_connectors =
		LargeScale__connectors_package_if_it_exists(sidecar);
	if (sidecar_connectors) {
		inter_symbols_table *T = InterPackage__scope(sidecar_connectors);
		LOOP_OVER_SYMBOLS_TABLE(S, T) {
			if (InterSymbol__is_socket(S)) {
				text_stream *defn_name = InterSymbol__identifier(S);
				inter_symbol *rival = Wiring__find_socket(I, defn_name);
				if (rival) {
					inter_symbol *sidecar_end = Wiring__cable_end(S);
					inter_symbol *rival_end = Wiring__cable_end(rival);
					if ((InterSymbol__get_flag(rival_end, PERMIT_NAME_CLASH_ISYMF) == FALSE) &&
						(SymbolAnnotation__get_b(rival_end, PRIVATE_IANN) == FALSE) &&
						(SymbolAnnotation__get_b(sidecar_end, PRIVATE_IANN) == FALSE))
						
{
#line 94 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	LOGIF(INTER_CONNECTORS, "Rival definitions of '%S':\ntree: $3\nkit: $3\n",
		defn_name, rival_end, Wiring__cable_end(S));
	int override = NOT_APPLICABLE;
	linked_list *L = step->pipeline->ephemera.replacements_list[step->tree_argument];
	text_stream *N;
	LOOP_OVER_LINKED_LIST(N, text_stream, L)
		if (Str__eq(N, defn_name)) override = TRUE;
	int tree_replaces = LoadBinaryKitsStage__replaces(rival_end, Wiring__cable_end(S));
	int kit_replaces = LoadBinaryKitsStage__replaces(Wiring__cable_end(S), rival_end);
	if (tree_replaces) LOGIF(INTER_CONNECTORS, "$3 replaces $3\n", rival_end, Wiring__cable_end(S));
	if (kit_replaces) LOGIF(INTER_CONNECTORS, "$3 replaces $3\n", Wiring__cable_end(S), rival_end);
	if ((tree_replaces) && (kit_replaces == FALSE)) override = TRUE;
	if ((tree_replaces == FALSE) && (kit_replaces == TRUE)) override = FALSE;
	if (override == NOT_APPLICABLE) {
		int r_val = ConstantInstruction__evaluate_to_int(rival_end);
		int s_val = ConstantInstruction__evaluate_to_int(sidecar_end);
		if ((r_val == s_val) && (r_val != -1)) override = TRUE;
	}
	if (override == TRUE) 
{
#line 136 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	if (InterSymbolsTable__unname(T, defn_name) == FALSE)
		internal_error("cannot strike socket name");
	inter_symbol *plug = Wiring__plug(sidecar, defn_name);
	LoadBinaryKitsStage__deal_with_original(step,
		SymbolAnnotation__get_b(rival_end, KEEPING_IANN), sidecar_end, sidecar, defn_name);
	InterSymbol__undefine(sidecar_end);
	Wiring__wire_to(sidecar_end, plug);
	LOGIF(INTER_CONNECTORS, "After overriding the kit definition, we have:\n");
	LOGIF(INTER_CONNECTORS, "Socket renamed as $3 ~~> $3\n", S, Wiring__cable_end(S));
	LOGIF(INTER_CONNECTORS, "A new plug $3\n", plug);
	LOGIF(INTER_CONNECTORS, "Kit defn symbol $3 ~~> $3\n",
		sidecar_end, Wiring__cable_end(sidecar_end));

}
#line 112 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"

	else if (override == FALSE) 
{
#line 152 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	inter_package *main_connectors =
		LargeScale__connectors_package_if_it_exists(I);
	if (main_connectors) {
		inter_symbols_table *T = InterPackage__scope(main_connectors);
		if (InterSymbolsTable__unname(T, defn_name) == FALSE)
			internal_error("cannot strike socket name");
	}
	inter_symbol *plug = Wiring__plug(I, defn_name);
	LoadBinaryKitsStage__deal_with_original(step,
		SymbolAnnotation__get_b(sidecar_end, KEEPING_IANN), rival_end, I, defn_name);
	Wiring__wire_to(rival_end, plug);
	Wiring__wire_to(plug, S);
	LOGIF(INTER_CONNECTORS, "After overriding the tree definition, we have:\n");
	LOGIF(INTER_CONNECTORS, "A new plug $3\n", plug);
	LOGIF(INTER_CONNECTORS, "Tree defn symbol $3 ~~> $3\n",
		rival_end, Wiring__cable_end(rival_end));

}
#line 113 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"

	else if (InterSymbol__get_flag(rival_end, MAKE_NAME_UNIQUE_ISYMF) == FALSE)
		
{
#line 170 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	LOG("Rival definitions of '%S':\ntree: $3\nkit: $3\n",
		defn_name, rival_end, Wiring__cable_end(S));
	TEMPORARY_TEXT(E)
	WRITE_TO(E,
		"found a second definition of the name '%S' when loading '%S'",
		defn_name, req->attachment_point);
	PipelineErrors__error_with(step, "%S", E);
	DISCARD_TEXT(E)

}
#line 115 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
;

}
#line 87 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
;
				}
			}
		}
	}

}
#line 52 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
;
		
{
#line 185 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	inter_package *pack = InterPackage__from_URL(sidecar, req->attachment_point);
	if (pack == NULL) {
		WRITE_TO(STDERR, "sought attachment material at: %S\n", req->attachment_point);
		internal_error("unable to find attachment point package");
	}
	Transmigration__move(pack, LargeScale__main_package(I), FALSE);

}
#line 53 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
;
	}
	Wiring__connect_plugs_to_sockets(I);
	return TRUE;
}

#line 195 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
void LoadBinaryKitsStage__deal_with_original(pipeline_step *step, int keeping,
	inter_symbol *S, inter_tree *sidecar, text_stream *defn_name) {
	if (keeping)
		
{
#line 204 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	LOGIF(INTER_CONNECTORS, "Keeping original definition of $3\n", S);
	TEMPORARY_TEXT(rname)
	WRITE_TO(rname, "replaced`%S", defn_name);
	inter_symbol *replaced =
		InterSymbolsTable__symbol_from_name_creating(S->owning_table, rname);
	inter_tree_node *D = InterSymbol__definition(S);
	InterSymbol__define(replaced, D);
	if (Inode__is(D, CONSTANT_IST)) {
		D->W.instruction[DEFN_CONST_IFLD] = replaced->symbol_ID;
	} else if (Inode__is(D, PACKAGE_IST)) {
		D->W.instruction[DEFN_PACKAGE_IFLD] = replaced->symbol_ID;
	} else if (Inode__is(D, VARIABLE_IST)) {
		D->W.instruction[DEFN_VAR_IFLD] = replaced->symbol_ID;
	} else {
		LOG("\n***** Unable to keep this:\n");
		InterInstruction__write_construct_text_allowing_nop(DL, D);
		LOG("*****\n");
		PipelineErrors__error_with(step,
			"'keeping' is only for routines, global variables and constants, which '%S' is not",
			defn_name);
	}
	Wiring__socket_one_per_name_only(sidecar, rname, replaced);
	DISCARD_TEXT(rname)

}
#line 198 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"

	else
		
{
#line 229 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
	LOGIF(INTER_CONNECTORS, "Destroying original definition of $3\n", S);
	InterSymbol__strike_definition(S);

}
#line 200 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
;
}

#line 239 "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w"
int LoadBinaryKitsStage__replaces(inter_symbol *X, inter_symbol *Y) {
	text_stream *X_rep = InterSymbol__get_replacement(X);
	if (Str__eq(X_rep, TL_IS_6678)) return TRUE;
	inter_package *P = InterSymbolsTable__package(Y->owning_table);
	while (P) {
		if (Str__eq(X_rep, InterPackage__name(P))) return TRUE;
		P = InterPackage__parent(P);
	}
	return FALSE;
}

#line 7 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
void ShortenWiringStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6679,
		ShortenWiringStage__run, NO_STAGE_ARG, FALSE);
}

#line 24 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
int ShortenWiringStage__run(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	
{
#line 33 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
	plug_inspection_state state;
	state.bad_plugs = Dictionaries__new(16, FALSE);
	state.bad_plug_names = NEW_LINKED_LIST(text_stream);
	InterTree__traverse(I, ShortenWiringStage__visitor, &state, NULL, PACKAGE_IST);
	if (LinkedLists__len(state.bad_plug_names) > 0) {
		int string_used = FALSE;
		TEMPORARY_TEXT(NS)
		text_stream *N;
		LOOP_OVER_LINKED_LIST(N, text_stream, state.bad_plug_names) {
			if (Str__len(NS) > 0) WRITE_TO(NS, ", ");
			WRITE_TO(NS, "%S", N);
			if (Str__eq_insensitive(N, TL_IS_6680)) string_used = TRUE;
		}
		if (string_used)
			WRITE_TO(NS, " (did you try to use the unsupported Inform 6 'String' directive?)");
		if (LinkedLists__len(state.bad_plug_names) == 1)
			PipelineErrors__error_with(step,
				"unable to find definition for the name: %S", NS);
		else
			PipelineErrors__error_with(step,
				"unable to find definitions for the following name(s): %S", NS);
		DISCARD_TEXT(NS)
		return FALSE;
	}

}
#line 26 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
;
 	inter_package *connectors = LargeScale__connectors_package_if_it_exists(I);
 	if (connectors) 
{
#line 99 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
	inter_symbols_table *ST = InterPackage__scope(connectors);
	
{
#line 104 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
	LOOP_OVER_SYMBOLS_TABLE(S, ST) {
		if ((InterSymbol__is_plug(S)) && (Wiring__has_no_incoming_connections(S)))
			InterSymbolsTable__remove_symbol(S);
	}

}
#line 100 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
;
	
{
#line 110 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
	LOOP_OVER_SYMBOLS_TABLE(S, ST) {
		if ((InterSymbol__is_socket(S)) && (Wiring__has_no_incoming_connections(S)))
			InterSymbolsTable__remove_symbol(S);
	}

}
#line 101 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
;

}
#line 28 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
;
	return TRUE;
}

#line 67 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
void ShortenWiringStage__visitor(inter_tree *I, inter_tree_node *P, void *v_state) {
	plug_inspection_state *state = (plug_inspection_state *) v_state;
	inter_package *Q = PackageInstruction__at_this_head(P);
	inter_symbols_table *ST = InterPackage__scope(Q);
	LOOP_OVER_SYMBOLS_TABLE(S, ST) {
		inter_symbol *E = Wiring__cable_end(S);
		if (S != E) {
			Wiring__shorten_wiring(S);
			if (Wiring__is_loose_plug(E))
				
{
#line 82 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
	text_stream *N = Wiring__name_sought_by_loose_plug(E);
	LOG("Loose plug found: $3 ~~> $3: was $3\n", S, Wiring__cable_end(S), E);
	if (Dictionaries__find(state->bad_plugs, N) == NULL) {
		Dictionaries__create(state->bad_plugs, N);
		ADD_TO_LINKED_LIST(N, text_stream, state->bad_plug_names);
	}

}
#line 76 "inter/pipeline-module/Chapter 4/Shorten Wiring Stage.w"
;
		}
	}
}

#line 36 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
void DetectIndirectCallsStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6681,
		DetectIndirectCallsStage__run, NO_STAGE_ARG, FALSE);
}

#line 41 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
int DetectIndirectCallsStage__run(pipeline_step *step) {
	InterTree__traverse(step->ephemera.tree,
		DetectIndirectCallsStage__visitor, step, NULL, PACKAGE_IST);
	return TRUE;
}

#line 47 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
void DetectIndirectCallsStage__visitor(inter_tree *I, inter_tree_node *P, void *state) {
	pipeline_step *step = (pipeline_step *) state;
	inter_package *pack = PackageInstruction__at_this_head(P);
	if (InterPackage__is_a_function_body(pack)) {
		inter_tree_node *D = InterPackage__head(pack);
		DetectIndirectCallsStage__traverse_code_tree(D, step);
	}
}

#line 60 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
void DetectIndirectCallsStage__traverse_code_tree(inter_tree_node *P, pipeline_step *step) {
	PROTECTED_LOOP_THROUGH_INTER_CHILDREN(F, P)
		DetectIndirectCallsStage__traverse_code_tree(F, step);
	PROTECTED_LOOP_THROUGH_INTER_CHILDREN(F, P)
		if ((Inode__is(F, INV_IST)) &&
			(InvInstruction__method(F) == FUNCTION_INVMETH)) {
			inter_symbol *var = InvInstruction__function(F);
			if (var == NULL) internal_error("bad invocation");
			inter_tree_node *D = var->definition;
			if (Inode__is(D, VARIABLE_IST))
				
{
#line 75 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
	inter_tree *I = F->tree;
	
{
#line 80 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
	int arity = 0;
	LOOP_THROUGH_INTER_CHILDREN(X, F) arity++;
	inter_ti prim = Primitives__BIP_for_indirect_call_returning_value(arity);
	inter_symbol *prim_s = Primitives__from_BIP(I, prim);
	InvInstruction__write_primitive(I, F, prim_s);

}
#line 76 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
;
	
{
#line 87 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
	inter_bookmark IBM = InterBookmark__first_child_of(F);
	inter_pair val = InterValuePairs__symbolic(&IBM, var);
	ValInstruction__new(&IBM, InterTypes__unchecked(), Inode__get_level(F) + 1, val, NULL);

}
#line 77 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
;

}
#line 70 "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w"
;
		}
}

#line 48 "inter/pipeline-module/Chapter 4/Make Identifiers Unique Stage.w"
void MakeIdentifiersUniqueStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6682,
		MakeIdentifiersUniqueStage__run_pipeline_stage, NO_STAGE_ARG, FALSE);
}

#line 53 "inter/pipeline-module/Chapter 4/Make Identifiers Unique Stage.w"
int MakeIdentifiersUniqueStage__run_pipeline_stage(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	dictionary *D = Dictionaries__new(16, FALSE);
	InterTree__traverse(I, MakeIdentifiersUniqueStage__visitor, D, NULL, 0);
	return TRUE;
}

#line 76 "inter/pipeline-module/Chapter 4/Make Identifiers Unique Stage.w"
void MakeIdentifiersUniqueStage__visitor(inter_tree *I, inter_tree_node *P, void *state) {
	dictionary *D = (dictionary *) state;
	if (Inode__is(P, PACKAGE_IST)) {
		inter_package *Q = PackageInstruction__at_this_head(P);
		inter_symbols_table *ST = InterPackage__scope(Q);
		LOOP_OVER_SYMBOLS_TABLE(S, ST) {
			if (Wiring__is_wired(S) == FALSE) {
				if (Str__len(InterSymbol__get_translate(S)) == 0) {
					text_stream *N = InterSymbol__identifier(S);
					int last_tick = -1;
					for (int i=0; i<Str__len(N); i++)
						if (Str__get_at(N, i) == '`')
							last_tick = i;
					if (last_tick >= 0) {
						TEMPORARY_TEXT(T)
						WRITE_TO(T, "NS_");
						for (int i=last_tick+1; i<Str__len(N); i++)
							PUT_TO(T, Str__get_at(N, i));
						InterSymbol__set_translate(S, T);
						DISCARD_TEXT(T)
						InterSymbol__set_flag(S, MAKE_NAME_UNIQUE_ISYMF);
					}
				}
				if (InterSymbol__get_flag(S, MAKE_NAME_UNIQUE_ISYMF)) {
					
{
#line 111 "inter/pipeline-module/Chapter 4/Make Identifiers Unique Stage.w"
	text_stream *N = InterSymbol__trans(S);
	uniqueness_count *U = NULL;
	dict_entry *de = Dictionaries__find(D, N);
	if (de) {
		U = (uniqueness_count *) Dictionaries__value_for_entry(de);
	} else {
		U = CREATE(uniqueness_count);
		U->count = 0;
		Dictionaries__create(D, N);
		Dictionaries__write_value(D, N, (void *) U);
	}
	U->count++;
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%S_U%d", N, U->count);
	InterSymbol__set_translate(S, T);
	DISCARD_TEXT(T)

}
#line 100 "inter/pipeline-module/Chapter 4/Make Identifiers Unique Stage.w"
;
					InterSymbol__clear_flag(S, MAKE_NAME_UNIQUE_ISYMF);
				} else if (SymbolAnnotation__get_b(S, PRIVATE_IANN)) {
					
{
#line 111 "inter/pipeline-module/Chapter 4/Make Identifiers Unique Stage.w"
	text_stream *N = InterSymbol__trans(S);
	uniqueness_count *U = NULL;
	dict_entry *de = Dictionaries__find(D, N);
	if (de) {
		U = (uniqueness_count *) Dictionaries__value_for_entry(de);
	} else {
		U = CREATE(uniqueness_count);
		U->count = 0;
		Dictionaries__create(D, N);
		Dictionaries__write_value(D, N, (void *) U);
	}
	U->count++;
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%S_U%d", N, U->count);
	InterSymbol__set_translate(S, T);
	DISCARD_TEXT(T)

}
#line 103 "inter/pipeline-module/Chapter 4/Make Identifiers Unique Stage.w"
;
				}
			}
		}
	}
}

#line 17 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
void ReconcileVerbsStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6683,
		ReconcileVerbsStage__run, NO_STAGE_ARG, FALSE);
}

#line 22 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
int ReconcileVerbsStage__run(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	dictionary *observed_verbs = Dictionaries__new(1024, TRUE);
	linked_list *VL = NEW_LINKED_LIST(inter_tree_node);
	InterTree__traverse(I, ReconcileVerbsStage__visitor, VL, NULL, CONSTANT_IST);
	
{
#line 38 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
	inter_tree_node *P;
	LOOP_OVER_LINKED_LIST(P, inter_tree_node, VL)
		if (VanillaIF__is_verb_meta(P) == FALSE)
			
{
#line 47 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
	if (ConstantInstruction__list_len(P) > 0) {
		inter_pair val = ConstantInstruction__list_entry(P, 0);
		if (VanillaIF__is_verb_meta(P)) val = ConstantInstruction__list_entry(P, 1);
		if (InterValuePairs__is_dword(val)) {
			text_stream *word_text = InterValuePairs__to_dictionary_word(I, val);
			if (Dictionaries__find(observed_verbs, word_text)) {
				TEMPORARY_TEXT(nv)
				WRITE_TO(nv, "!%S", word_text);
				Str__clear(word_text);
				Str__copy(word_text, nv);
				DISCARD_TEXT(nv)
			}
			Dictionaries__create(observed_verbs, word_text);
		}
	}

}
#line 41 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
;
	LOOP_OVER_LINKED_LIST(P, inter_tree_node, VL)
		if (VanillaIF__is_verb_meta(P))
			
{
#line 47 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
	if (ConstantInstruction__list_len(P) > 0) {
		inter_pair val = ConstantInstruction__list_entry(P, 0);
		if (VanillaIF__is_verb_meta(P)) val = ConstantInstruction__list_entry(P, 1);
		if (InterValuePairs__is_dword(val)) {
			text_stream *word_text = InterValuePairs__to_dictionary_word(I, val);
			if (Dictionaries__find(observed_verbs, word_text)) {
				TEMPORARY_TEXT(nv)
				WRITE_TO(nv, "!%S", word_text);
				Str__clear(word_text);
				Str__copy(word_text, nv);
				DISCARD_TEXT(nv)
			}
			Dictionaries__create(observed_verbs, word_text);
		}
	}

}
#line 44 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
;

}
#line 27 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
;
	return TRUE;
}

#line 31 "inter/pipeline-module/Chapter 4/Reconcile Verbs Stage.w"
void ReconcileVerbsStage__visitor(inter_tree *I, inter_tree_node *P, void *v_VL) {
	linked_list *VL = (linked_list *) v_VL;
	if (ConstantInstruction__list_format(P) == CONST_LIST_FORMAT_GRAMMAR)
		ADD_TO_LINKED_LIST(P, inter_tree_node, VL);
}

#line 24 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
void KitHierarchy__establish(inter_tree *I) {
	if (InterTree__test_history(I, KIT_HIERARCHY_MADE_ITHBIT)) return;
	InterTree__set_history(I, KIT_HIERARCHY_MADE_ITHBIT);
	
{
#line 37 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
	location_requirement req = LocationRequirements__plug();
	
{
#line 193 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
	KIT_PROVIDED(ADJUSTPARAGRAPHPOINT_HL,             TL_IS_6684)
	KIT_PROVIDED(ARGUMENTTYPEFAILED_HL,               TL_IS_6685)
	KIT_PROVIDED(AUXF_MAGIC_VALUE_HL,                 TL_IS_6686)
	KIT_PROVIDED(AUXF_STATUS_IS_CLOSED_HL,            TL_IS_6687)
	KIT_PROVIDED(CHECKKINDRETURNED_HL,                TL_IS_6688)
	KIT_PROVIDED(CLEARPARAGRAPHING_HL,                TL_IS_6689)
	KIT_PROVIDED(CONSTANT_PACKED_TEXT_STORAGE_HL,     TL_IS_6690)
	KIT_PROVIDED(CONSTANT_UNPACKED_TEXT_STORAGE_HL,   TL_IS_6691)
	KIT_PROVIDED(CONSTANT_PERISHABLE_TEXT_STORAGE_HL, TL_IS_6692)
	KIT_PROVIDED(COPYPV_HL,                           TL_IS_6693)
	KIT_PROVIDED(COPYPVIFEXISTS_HL,                   TL_IS_6694)
	KIT_PROVIDED(CREATEPV_HL,                         TL_IS_6695)
	KIT_PROVIDED(CREATEPVONSTACK_HL,                  TL_IS_6696)
	KIT_PROVIDED(CUBEROOT_HL,                         TL_IS_6697)
	KIT_PROVIDED(DB_RULE_HL,                          TL_IS_6698)
	KIT_PROVIDED(DEBUG_RULES_HL,                      TL_IS_6699)
	KIT_PROVIDED(DEBUGPROPERTY_HL,                    TL_IS_6700)
	KIT_PROVIDED(DECIMALNUMBER_HL,                    TL_IS_6701)
	KIT_PROVIDED(DESTROYPV_HL,                        TL_IS_6702)
	KIT_PROVIDED(DESTROYPVFROMSTACK_HL,               TL_IS_6703)
	KIT_PROVIDED(DIGITTOVALUE_HL,                     TL_IS_6704)
	KIT_PROVIDED(DIGITTOVALUE_HL,                     TL_IS_6705)
	KIT_PROVIDED(DIVIDEPARAGRAPHPOINT_HL,             TL_IS_6706)
	KIT_PROVIDED(DO_NOTHING_HL,                       TL_IS_6707)
	KIT_PROVIDED(DOUBLEHASHSETRELATIONHANDLER_HL,     TL_IS_6708)
	KIT_PROVIDED(EMPTY_RULEBOOK_INAME_HL,             TL_IS_6709)
	KIT_PROVIDED(EMPTY_TABLE_HL,                      TL_IS_6710)
	KIT_PROVIDED(EMPTY_TEXT_PACKED_HL,                TL_IS_6711)
	KIT_PROVIDED(EMPTY_TEXT_VALUE_HL,                 TL_IS_6712)
	KIT_PROVIDED(EMPTYRELATIONHANDLER_HL,             TL_IS_6713)
	KIT_PROVIDED(EXISTSTABLELOOKUPCORR_HL,            TL_IS_6714)
	KIT_PROVIDED(EXISTSTABLELOOKUPENTRY_HL,           TL_IS_6715)
	KIT_PROVIDED(EXISTSTABLEROWCORR_HL,               TL_IS_6716)
	KIT_PROVIDED(FLOAT_NAN_HL,                        TL_IS_6717)
	KIT_PROVIDED(FLOATPARSE_HL,                       TL_IS_6718)
	KIT_PROVIDED(FOLLOWRULEBOOK_HL,                   TL_IS_6719)
	KIT_PROVIDED(formal_par0_HL,                      TL_IS_6720)
	KIT_PROVIDED(formal_par1_HL,                      TL_IS_6721)
	KIT_PROVIDED(formal_par2_HL,                      TL_IS_6722)
	KIT_PROVIDED(formal_par3_HL,                      TL_IS_6723)
	KIT_PROVIDED(formal_par4_HL,                      TL_IS_6724)
	KIT_PROVIDED(formal_par5_HL,                      TL_IS_6725)
	KIT_PROVIDED(formal_par6_HL,                      TL_IS_6726)
	KIT_PROVIDED(formal_par7_HL,                      TL_IS_6727)
	KIT_PROVIDED(FORMAL_RV_HL,                        TL_IS_6728)
	KIT_PROVIDED(GENERATERANDOMNUMBER_HL,             TL_IS_6729)
	KIT_PROVIDED(GPROPERTY_HL,                        TL_IS_6730)
	KIT_PROVIDED(HASHLISTRELATIONHANDLER_HL,          TL_IS_6731)
	KIT_PROVIDED(I7SFRAME_HL,                         TL_IS_6732)
	KIT_PROVIDED(INDEX_OF_ENUM_VAL_HL,                TL_IS_6733);
	KIT_PROVIDED(INTEGERDIVIDE_HL,                    TL_IS_6734)
	KIT_PROVIDED(INTEGERREMAINDER_HL,                 TL_IS_6735)
	KIT_PROVIDED(ISSUECHANGEDRELATIONOUTSIDEDOMAIN_HL, TL_IS_6736)
	KIT_PROVIDED(ISSUEUSEDABSTRACTRELATION_HL,        TL_IS_6737)
	KIT_PROVIDED(KINDDEFAULTVALUE_HL,                 TL_IS_6738)
	KIT_PROVIDED(LATEST_RULE_RESULT_HL,               TL_IS_6739)
	KIT_PROVIDED(LIST_ITEM_BASE_HL,                   TL_IS_6740)
	KIT_PROVIDED(LIST_ITEM_KOV_F_HL,                  TL_IS_6741)
	KIT_PROVIDED(LIST_OF_TY_DESC_HL,                  TL_IS_6742)
	KIT_PROVIDED(LIST_OF_TY_GETITEM_HL,               TL_IS_6743)
	KIT_PROVIDED(LIST_OF_TY_GETLENGTH_HL,             TL_IS_6744)
	KIT_PROVIDED(LIST_OF_TY_INSERTITEM_HL,            TL_IS_6745)
	KIT_PROVIDED(LIST_OF_TY_SAY_HL,                   TL_IS_6746)
	KIT_PROVIDED(LIST_OF_TY_SETLENGTH_HL,             TL_IS_6747)
	KIT_PROVIDED(MSTACK_HL,                           TL_IS_6748)
	KIT_PROVIDED(MSTVO_HL,                            TL_IS_6749)
	KIT_PROVIDED(MSTVON_HL,                           TL_IS_6750)
	KIT_PROVIDED(NAME_HL,                             TL_IS_6751)
	KIT_PROVIDED(NEXT_ENUM_VAL_HL,                    TL_IS_6752);
	KIT_PROVIDED(NOTHING_HL,                          TL_IS_6753)
	KIT_PROVIDED(NUMBER_TY_ABS_HL,                    TL_IS_6754)
	KIT_PROVIDED(NUMBER_TY_TO_REAL_NUMBER_TY_HL,      TL_IS_6755)
	KIT_PROVIDED(OTOVRELROUTETO_HL,                   TL_IS_6756)
	KIT_PROVIDED(PACKED_TEXT_STORAGE_HL,              TL_IS_6757)
	KIT_PROVIDED(PARACONTENT_HL,                      TL_IS_6758)
	KIT_PROVIDED(PARAMETER_VALUE_HL,                  TL_IS_6759)
	KIT_PROVIDED(PREV_ENUM_VAL_HL,                    TL_IS_6760);
	KIT_PROVIDED(PRINTINBASE_HL,                      TL_IS_6761)
	KIT_PROVIDED(PRINTORRUN_HL,                       TL_IS_6762)
	KIT_PROVIDED(PRIOR_NAMED_LIST_GENDER_HL,          TL_IS_6763)
	KIT_PROVIDED(PRIOR_NAMED_LIST_HL,                 TL_IS_6764)
	KIT_PROVIDED(PRIOR_NAMED_NOUN_HL,                 TL_IS_6765)
	KIT_PROVIDED(PROPERTY_LOOP_SIGN_HL,               TL_IS_6766)
	KIT_PROVIDED(PROPERTY_TO_BE_TOTALLED_HL,          TL_IS_6767)
	KIT_PROVIDED(RANDOM_ENUM_VAL_HL,                  TL_IS_6768);
	KIT_PROVIDED(REAL_NUMBER_TY_ABS_HL,               TL_IS_6769)
	KIT_PROVIDED(REAL_NUMBER_TY_APPROXIMATE_HL,       TL_IS_6770)
	KIT_PROVIDED(REAL_NUMBER_TY_COMPARE_HL,           TL_IS_6771)
	KIT_PROVIDED(REAL_NUMBER_TY_CUBE_ROOT_HL,         TL_IS_6772)
	KIT_PROVIDED(REAL_NUMBER_TY_DIVIDE_HL,            TL_IS_6773)
	KIT_PROVIDED(REAL_NUMBER_TY_MINUS_HL,             TL_IS_6774)
	KIT_PROVIDED(REAL_NUMBER_TY_NAN_HL,               TL_IS_6775)
	KIT_PROVIDED(REAL_NUMBER_TY_NEGATE_HL,            TL_IS_6776)
	KIT_PROVIDED(REAL_NUMBER_TY_PLUS_HL,              TL_IS_6777)
	KIT_PROVIDED(REAL_NUMBER_TY_POW_HL,               TL_IS_6778)
	KIT_PROVIDED(REAL_NUMBER_TY_REMAINDER_HL,         TL_IS_6779)
	KIT_PROVIDED(REAL_NUMBER_TY_ROOT_HL,              TL_IS_6780)
	KIT_PROVIDED(REAL_NUMBER_TY_SAY_HL,               TL_IS_6781)
	KIT_PROVIDED(REAL_NUMBER_TY_TIMES_HL,             TL_IS_6782)
	KIT_PROVIDED(REAL_NUMBER_TY_TO_NUMBER_TY_HL,      TL_IS_6783)
	KIT_PROVIDED(RELATION_EMPTYEQUIV_HL,              TL_IS_6784)
	KIT_PROVIDED(RELATION_EMPTYOTOO_HL,               TL_IS_6785)
	KIT_PROVIDED(RELATION_EMPTYVTOV_HL,               TL_IS_6786)
	KIT_PROVIDED(RELATION_RSHOWOTOO_HL,               TL_IS_6787)
	KIT_PROVIDED(RELATION_SHOWEQUIV_HL,               TL_IS_6788)
	KIT_PROVIDED(RELATION_SHOWOTOO_HL,                TL_IS_6789)
	KIT_PROVIDED(RELATION_SHOWVTOV_HL,                TL_IS_6790)
	KIT_PROVIDED(RELATION_TY_EQUIVALENCEADJECTIVE_HL, TL_IS_6791)
	KIT_PROVIDED(RELATION_TY_NAME_HL,                 TL_IS_6792)
	KIT_PROVIDED(RELATION_TY_OTOOADJECTIVE_HL,        TL_IS_6793)
	KIT_PROVIDED(RELATION_TY_OTOVADJECTIVE_HL,        TL_IS_6794)
	KIT_PROVIDED(RELATION_TY_SYMMETRICADJECTIVE_HL,   TL_IS_6795)
	KIT_PROVIDED(RELATION_TY_VTOOADJECTIVE_HL,        TL_IS_6796)
	KIT_PROVIDED(RELATIONTEST_HL,                     TL_IS_6797)
	KIT_PROVIDED(RELFOLLOWVECTOR_HL,                  TL_IS_6798)
	KIT_PROVIDED(RELS_EMPTY_HL,                       TL_IS_6799)
	KIT_PROVIDED(RLANY_CAN_GET_X_HL,                  TL_IS_6800)
	KIT_PROVIDED(RLANY_CAN_GET_Y_HL,                  TL_IS_6801)
	KIT_PROVIDED(RLANY_GET_X_HL,                      TL_IS_6802)
	KIT_PROVIDED(RLIST_ALL_X_HL,                      TL_IS_6803)
	KIT_PROVIDED(RLIST_ALL_Y_HL,                      TL_IS_6804)
	KIT_PROVIDED(RLNGETF_HL,                          TL_IS_6805)
	KIT_PROVIDED(ROUNDOFFVALUE_HL,                    TL_IS_6806)
	KIT_PROVIDED(RR_STORAGE_HL,                       TL_IS_6807)
	KIT_PROVIDED(RULEBOOKFAILS_HL,                    TL_IS_6808)
	KIT_PROVIDED(RULEBOOKPARBREAK_HL,                 TL_IS_6809)
	KIT_PROVIDED(RULEBOOKSUCCEEDS_HL,                 TL_IS_6810)
	KIT_PROVIDED(SAY__N_HL,                           TL_IS_6811)
	KIT_PROVIDED(SAY__P_HL,                           TL_IS_6812)
	KIT_PROVIDED(SAY__PC_HL,                          TL_IS_6813)
	KIT_PROVIDED(SIGNEDCOMPARE_HL,                    TL_IS_6814)
	KIT_PROVIDED(SQUAREROOT_HL,                       TL_IS_6815)
	KIT_PROVIDED(STACKFRAMECREATE_HL,                 TL_IS_6816)
	KIT_PROVIDED(SUPPRESS_TEXT_SUBSTITUTION_HL,       TL_IS_6817)
	KIT_PROVIDED(TABLE_NOVALUE_HL,                    TL_IS_6818)
	KIT_PROVIDED(TABLELOOKUPCORR_HL,                  TL_IS_6819)
	KIT_PROVIDED(TABLELOOKUPENTRY_HL,                 TL_IS_6820)
	KIT_PROVIDED(TEXT_TY_COMPARE_HL,                  TL_IS_6821)
	KIT_PROVIDED(TEXT_TY_EXPANDIFPERISHABLE_HL,       TL_IS_6822)
	KIT_PROVIDED(TEXT_TY_SAY_HL,                      TL_IS_6823)
	KIT_PROVIDED(THEEMPTYTABLE_HL,                    TL_IS_6824)
	KIT_PROVIDED(UNICODE_TEMP_HL,                     TL_IS_6825)
	KIT_PROVIDED(VTOORELROUTETO_HL,                   TL_IS_6826)
	KIT_PROVIDED(VTOVRELROUTETO_HL,                   TL_IS_6827)
	KIT_PROVIDED(WRITEPVFIELD_HL,                     TL_IS_6828)

}
#line 38 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
;
	
{
#line 456 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
	KIT_PROVIDED(ACT_REQUESTER_HL,                    TL_IS_6839)
	KIT_PROVIDED(ACTION_HL,                           TL_IS_6840)
	KIT_PROVIDED(ACTIONCURRENTLYHAPPENINGFLAG_HL,     TL_IS_6841)
	KIT_PROVIDED(ACTOR_HL,                            TL_IS_6842)
	KIT_PROVIDED(ACTOR_LOCATION_HL,                   TL_IS_6843)
	KIT_PROVIDED(ALLOWINSHOWME_HL,                    TL_IS_6844)
	KIT_PROVIDED(ANIMATE_HL,                          TL_IS_6845)
	KIT_PROVIDED(C_STYLE_HL,                          TL_IS_6846)
	KIT_PROVIDED(COMPONENT_CHILD_HL,                  TL_IS_6847)
	KIT_PROVIDED(COMPONENT_PARENT_HL,                 TL_IS_6848)
	KIT_PROVIDED(COMPONENT_SIBLING_HL,                TL_IS_6849)
	KIT_PROVIDED(CONSULT_FROM_HL,                     TL_IS_6850)
	KIT_PROVIDED(CONSULT_WORDS_HL,                    TL_IS_6851)
	KIT_PROVIDED(CONTAINER_HL,                        TL_IS_6852)
	KIT_PROVIDED(DA_NAME_HL,                          TL_IS_6853)
	KIT_PROVIDED(DEADFLAG_HL,                         TL_IS_6854)
	KIT_PROVIDED(DEBUG_SCENES_HL,                     TL_IS_6855)
	KIT_PROVIDED(DETECTPLURALWORD_HL,                 TL_IS_6856)
	KIT_PROVIDED(DURINGSCENEMATCHING_HL,              TL_IS_6857)
	KIT_PROVIDED(ELEMENTARY_TT_HL,                    TL_IS_6858)
	KIT_PROVIDED(ENGLISH_BIT_HL,                      TL_IS_6859)
	KIT_PROVIDED(FOUND_EVERYWHERE_HL,                 TL_IS_6860)
	KIT_PROVIDED(GENERICVERBSUB_HL,                   TL_IS_6861)
	KIT_PROVIDED(GETGNAOFOBJECT_HL,                   TL_IS_6862)
	KIT_PROVIDED(GPR_FAIL_HL,                         TL_IS_6863)
	KIT_PROVIDED(GPR_NUMBER_HL,                       TL_IS_6864)
	KIT_PROVIDED(GPR_PREPOSITION_HL,                  TL_IS_6865)
	KIT_PROVIDED(GPR_TT_HL,                           TL_IS_6866)
	KIT_PROVIDED(INDENT_BIT_HL,                       TL_IS_6867)
	KIT_PROVIDED(INP1_HL,                             TL_IS_6868)
	KIT_PROVIDED(INP2_HL,                             TL_IS_6869)
	KIT_PROVIDED(INVENTORY_STAGE_HL,                  TL_IS_6870)
	KIT_PROVIDED(KEEP_SILENT_HL,                      TL_IS_6871)
	KIT_PROVIDED(LOCATION_HL,                         TL_IS_6872)
	KIT_PROVIDED(LOCATIONOF_HL,                       TL_IS_6873)
	KIT_PROVIDED(LOOPOVERSCOPE_HL,                    TL_IS_6874)
	KIT_PROVIDED(LOS_RV_HL,                           TL_IS_6875)
	KIT_PROVIDED(NEWLINE_BIT_HL,                      TL_IS_6876)
	KIT_PROVIDED(NOARTICLE_BIT_HL,                    TL_IS_6877)
	KIT_PROVIDED(NOUN_HL,                             TL_IS_6878)
	KIT_PROVIDED(NUMBER_TY_TO_TIME_TY_HL,             TL_IS_6879)
	KIT_PROVIDED(PARSED_NUMBER_HL,                    TL_IS_6880)
	KIT_PROVIDED(PARSER_ACTION_HL,                    TL_IS_6881)
	KIT_PROVIDED(PARSER_ONE_HL,                       TL_IS_6882)
	KIT_PROVIDED(PARSER_TRACE_HL,                     TL_IS_6883)
	KIT_PROVIDED(PARSER_TWO_HL,                       TL_IS_6884)
	KIT_PROVIDED(PARSERERROR_HL,                      TL_IS_6885)
	KIT_PROVIDED(PAST_CHRONOLOGICAL_RECORD_HL,        TL_IS_6886)
	KIT_PROVIDED(PLACEINSCOPE_HL,                     TL_IS_6887)
	KIT_PROVIDED(PLAYER_HL,                           TL_IS_6888)
	KIT_PROVIDED(PLURALFOUND_HL,                      TL_IS_6889)
	KIT_PROVIDED(PRESENT_CHRONOLOGICAL_RECORD_HL,     TL_IS_6890)
	KIT_PROVIDED(REAL_LOCATION_HL,                    TL_IS_6891)
	KIT_PROVIDED(REASON_THE_ACTION_FAILED_HL,         TL_IS_6892)
	KIT_PROVIDED(RESPONSEVIAACTIVITY_HL,              TL_IS_6893)
	KIT_PROVIDED(ROUTINEFILTER_TT_HL,                 TL_IS_6894)
	KIT_PROVIDED(SCENE_ENDED_HL,                      TL_IS_6895)
	KIT_PROVIDED(SCENE_ENDINGS_HL,                    TL_IS_6896)
	KIT_PROVIDED(SCENE_LATEST_ENDING_HL,              TL_IS_6897)
	KIT_PROVIDED(SCENE_STARTED_HL,                    TL_IS_6898)
	KIT_PROVIDED(SCENE_STATUS_HL,                     TL_IS_6899)
	KIT_PROVIDED(SCOPE_STAGE_HL,                      TL_IS_6900)
	KIT_PROVIDED(SCOPE_TT_HL,                         TL_IS_6901)
	KIT_PROVIDED(SECOND_HL,                           TL_IS_6902)
	KIT_PROVIDED(SHORT_NAME_HL,                       TL_IS_6903)
	KIT_PROVIDED(SPECIAL_WORD_HL,                     TL_IS_6904)
	KIT_PROVIDED(STORED_ACTION_TY_CURRENT_HL,         TL_IS_6905)
	KIT_PROVIDED(STORED_ACTION_TY_TRY_HL,             TL_IS_6906)
	KIT_PROVIDED(STORY_COMPLETE_HL,                   TL_IS_6907)
	KIT_PROVIDED(STORY_TENSE_HL,                      TL_IS_6908)
	KIT_PROVIDED(SUPPORTER_HL,                        TL_IS_6909)
	KIT_PROVIDED(SUPPRESS_SCOPE_LOOPS_HL,             TL_IS_6910)
	KIT_PROVIDED(TESTACTIONBITMAP_HL,                 TL_IS_6911)
	KIT_PROVIDED(TESTACTIVITY_HL,                     TL_IS_6912)
	KIT_PROVIDED(TESTREGIONALCONTAINMENT_HL,          TL_IS_6913)
	KIT_PROVIDED(TESTSCOPE_HL,                        TL_IS_6914)
	KIT_PROVIDED(TESTSTART_HL,                        TL_IS_6915)
	KIT_PROVIDED(THE_TIME_HL,                         TL_IS_6916)
	KIT_PROVIDED(THEDARK_HL,                          TL_IS_6917)
	KIT_PROVIDED(THESAME_HL,                          TL_IS_6918)
	KIT_PROVIDED(TIMESACTIONHASBEENHAPPENING_HL,      TL_IS_6919)
	KIT_PROVIDED(TIMESACTIONHASHAPPENED_HL,           TL_IS_6920)
	KIT_PROVIDED(TRYACTION_HL,                        TL_IS_6921)
	KIT_PROVIDED(TURNSACTIONHASBEENHAPPENING_HL,      TL_IS_6922)
	KIT_PROVIDED(UNDERSTAND_AS_MISTAKE_NUMBER_HL,     TL_IS_6923)
	KIT_PROVIDED(WHEN_SCENE_BEGINS_HL,                TL_IS_6924)
	KIT_PROVIDED(WHEN_SCENE_ENDS_HL,                  TL_IS_6925)
	KIT_PROVIDED(WN_HL,                               TL_IS_6926)

}
#line 39 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
;
	
{
#line 353 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
	KIT_PROVIDED(ARTICLEDESCRIPTORS_HL,               TL_IS_6829)
	KIT_PROVIDED(ETYPE_HL,                            TL_IS_6830)
	KIT_PROVIDED(NEXTBEST_ETYPE_HL,                   TL_IS_6831)
	KIT_PROVIDED(NEXTWORDSTOPPED_HL,                  TL_IS_6832)
	KIT_PROVIDED(NOTINCONTEXTPE_HL,                   TL_IS_6833)
	KIT_PROVIDED(PARSETOKENSTOPPED_HL,                TL_IS_6834)
	KIT_PROVIDED(TRYGIVENOBJECT_HL,                   TL_IS_6835)
	KIT_PROVIDED(WORDADDRESS_HL,                      TL_IS_6836)
	KIT_PROVIDED(WORDINPROPERTY_HL,                   TL_IS_6837)
	KIT_PROVIDED(WORDLENGTH_HL,                       TL_IS_6838)

}
#line 40 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
;
	
{
#line 551 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
	KIT_PROVIDED(PNTOVP_HL,                           TL_IS_6927)
	KIT_PROVIDED(PRINTSHORTNAME_HL,                   TL_IS_6928)

}
#line 41 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
;
	
{
#line 559 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
	KIT_PROVIDED(THEN1__WD_HL,                        TL_IS_6929)

}
#line 42 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
;
	
{
#line 569 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
	KIT_PROVIDED(DIRECTOR_ADD_LIVE_SUBJECT_LIST_HL,   TL_IS_6930)
	KIT_PROVIDED(DIRECTOR_AFTER_ACTION_HL,            TL_IS_6931)
	KIT_PROVIDED(DIRECTOR_BEAT_BEING_PERFORMED_HL,    TL_IS_6932)
	KIT_PROVIDED(DIRECTOR_PERFORM_TIED_BEAT_HL,       TL_IS_6933)

}
#line 43 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
;

}
#line 27 "inter/pipeline-module/Chapter 4/The Standard Kits.w"
;
}

#line 13 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
void MakeSynopticModuleStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_6934,
		MakeSynopticModuleStage__run, NO_STAGE_ARG, FALSE);
}

#line 18 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
int MakeSynopticModuleStage__run(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	tree_inventory *inv = MakeSynopticModuleStage__take_inventory_cached(I);

	SynopticHierarchy__establish(I); 
	KitHierarchy__establish(I); 

	SynopticText__compile(I, step, inv);
	SynopticActions__compile(I, step, inv);
	SynopticActivities__compile(I, step, inv);
	SynopticChronology__compile(I, step, inv);
	SynopticExtensions__compile(I, step, inv);
	SynopticInstances__compile(I, step, inv);
	SynopticDialogue__compile(I, step, inv);
	SynopticKinds__compile(I, step, inv);
	SynopticMultimedia__compile(I, step, inv);
	SynopticProperties__compile(I, step, inv);
	SynopticRelations__compile(I, step, inv);
	SynopticResponses__compile(I, step, inv);
	SynopticRules__compile(I, step, inv);
	SynopticScenes__compile(I, step, inv);
	SynopticTables__compile(I, step, inv);
	SynopticUseOptions__compile(I, step, inv);
	SynopticVerbs__compile(I, step, inv);
	SynopticTests__compile(I, step, inv);

	Wiring__connect_plugs_to_sockets(I);
	return TRUE;
}

#line 101 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
tree_inventory *MakeSynopticModuleStage__new_inventory(inter_tree *I) {
	tree_inventory *inv = CREATE(tree_inventory);
	inv->of_tree = I;
	inv->items = NEW_LINKED_LIST(tree_inventory_item);
	inv->text_nodes = InterNodeList__new_array();

	inv->response_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6935);
	inv->rulebook_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6936);
	inv->rule_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6937);
	inv->activity_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6938);
	inv->action_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6939);
	inv->property_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6940);
	inv->relation_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6941);
	inv->table_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6942);
	inv->table_column_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6943);
	inv->table_column_usage_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6944);
	inv->action_history_condition_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6945);
	inv->past_tense_condition_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6946);
	inv->use_option_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6947);
	inv->verb_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6948);
	inv->modal_verb_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6949);
	inv->verb_form_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6950);
	inv->preposition_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6951);
	inv->adjective_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6952);
	inv->derived_kind_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6953);
	inv->kind_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6954);
	inv->module_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6955);
	inv->instance_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6956);
	inv->test_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6957);
	inv->named_action_pattern_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6958);
	inv->variable_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6959);
	inv->equation_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6960);
	inv->heading_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6961);
	inv->multiplication_rule_nodes = MakeSynopticModuleStage__needs(inv, TL_IS_6962);

	inv->extension_nodes = InterNodeList__new_array();
	inv->scene_nodes = InterNodeList__new_array();
	inv->file_nodes = InterNodeList__new_array();
	inv->internal_file_nodes = InterNodeList__new_array();
	inv->figure_nodes = InterNodeList__new_array();
	inv->sound_nodes = InterNodeList__new_array();
	return inv;
}

#line 145 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
inter_node_array *MakeSynopticModuleStage__needs(tree_inventory *inv, text_stream *pt) {
	tree_inventory_item *item = CREATE(tree_inventory_item);
	item->node_list = InterNodeList__new_array();
	item->required_ptype = LargeScale__package_type(inv->of_tree, pt);
	ADD_TO_LINKED_LIST(item, tree_inventory_item, inv->items);
	return item->node_list;
}

#line 157 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
tree_inventory *MakeSynopticModuleStage__take_inventory(inter_tree *I) {
	tree_inventory *inv = MakeSynopticModuleStage__new_inventory(I);
	InterTree__traverse(I, MakeSynopticModuleStage__visitor, inv, NULL, 0);
	for (int i=0; i<InterNodeList__array_len(inv->module_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->module_nodes->list[i].node);
		if (InterSymbolsTable__symbol_from_name(InterPackage__scope(pack), TL_IS_6963))
			InterNodeList__array_add(inv->extension_nodes, inv->module_nodes->list[i].node);
	}
	for (int i=0; i<InterNodeList__array_len(inv->instance_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->instance_nodes->list[i].node);
		if (Metadata__exists(pack, TL_IS_6964))
			InterNodeList__array_add(inv->scene_nodes, inv->instance_nodes->list[i].node);
		if (Metadata__exists(pack, TL_IS_6965))
			InterNodeList__array_add(inv->file_nodes, inv->instance_nodes->list[i].node);
		if (Metadata__exists(pack, TL_IS_6966))
			InterNodeList__array_add(inv->internal_file_nodes, inv->instance_nodes->list[i].node);
		if (Metadata__exists(pack, TL_IS_6967))
			InterNodeList__array_add(inv->figure_nodes, inv->instance_nodes->list[i].node);
		if (Metadata__exists(pack, TL_IS_6968))
			InterNodeList__array_add(inv->sound_nodes, inv->instance_nodes->list[i].node);
	}
	return inv;
}

#line 181 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
void MakeSynopticModuleStage__visitor(inter_tree *I, inter_tree_node *P, void *state) {
	tree_inventory *inv = (tree_inventory *) state;
	if (Inode__is(P, CONSTANT_IST)) {
		inter_symbol *con_s =
			InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_CONST_IFLD);
		inter_type type = InterTypes__of_symbol(con_s);
		if (InterTypes__type_name(type) ==
			InterTypes__type_name(LargeScale__text_literal_type(I)))
			InterNodeList__array_add(inv->text_nodes, P);
	}
	if (Inode__is(P, PACKAGE_IST)) {
		inter_package *pack = PackageInstruction__at_this_head(P);
		inter_symbol *ptype = InterPackage__type(pack);
		tree_inventory_item *item;
		LOOP_OVER_LINKED_LIST(item, tree_inventory_item, inv->items)
			if (ptype == item->required_ptype) {
				InterNodeList__array_add(item->node_list, P);
				break;
			}
	}
}

#line 207 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
tree_inventory *cached_inventory = NULL;
inter_tree *cache_is_for = NULL;
tree_inventory *MakeSynopticModuleStage__take_inventory_cached(inter_tree *I) {
	if (cache_is_for == I) return cached_inventory;
	cache_is_for = I;
	cached_inventory = MakeSynopticModuleStage__take_inventory(I);
	return cached_inventory;
}

#line 226 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
int MakeSynopticModuleStage__module_order(const void *ent1, const void *ent2) {
	ina_entry *E1 = (ina_entry *) ent1;
	ina_entry *E2 = (ina_entry *) ent2;
	if (E1 == E2) return 0;
	inter_tree_node *P1 = E1->node;
	inter_tree_node *P2 = E2->node;
	inter_package *mod1 = MakeSynopticModuleStage__module_containing(P1);
	inter_package *mod2 = MakeSynopticModuleStage__module_containing(P2);
	inter_ti C1 = Metadata__read_optional_numeric(mod1, TL_IS_6969);
	inter_ti C2 = Metadata__read_optional_numeric(mod2, TL_IS_6970);
	int d = ((int) C2) - ((int) C1); 
	if (d != 0) return d;
	return E1->sort_key - E2->sort_key; 
}

#line 241 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
int MakeSynopticModuleStage__category_order(const void *ent1, const void *ent2) {
	ina_entry *E1 = (ina_entry *) ent1;
	ina_entry *E2 = (ina_entry *) ent2;
	if (E1 == E2) return 0;
	inter_tree_node *P1 = E1->node;
	inter_tree_node *P2 = E2->node;
	inter_package *mod1 = InterPackage__container(P1);
	inter_package *mod2 = InterPackage__container(P2);
	inter_ti C1 = Metadata__read_optional_numeric(mod1, TL_IS_6971);
	inter_ti C2 = Metadata__read_optional_numeric(mod2, TL_IS_6972);
	int d = ((int) C2) - ((int) C1); 
	if (d != 0) return d;
	return E1->sort_key - E2->sort_key; 
}

#line 256 "inter/pipeline-module/Chapter 5/Make Synoptic Module Stage.w"
inter_package *MakeSynopticModuleStage__module_containing(inter_tree_node *P) {
	inter_package *pack = InterPackage__container(P);
	inter_tree *I = InterPackage__tree(pack);
	while (pack) {
		inter_symbol *ptype = InterPackage__type(pack);
		if (ptype == LargeScale__package_type(I, TL_IS_6973)) return pack;
		pack = InterPackage__parent(pack);
	}
	return NULL;
}

#line 16 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
void SynopticHierarchy__establish(inter_tree *I) {
	if (InterTree__test_history(I, SYNOPTIC_HIERARCHY_MADE_ITHBIT)) return;
	InterTree__set_history(I, SYNOPTIC_HIERARCHY_MADE_ITHBIT);
	location_requirement req;
	
{
#line 68 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_6974)
		SYN_CONST(ACTIONCODING_HL,                TL_IS_6975)
		SYN_CONST(ACTIONDATA_HL,                  TL_IS_6976)
		SYN_CONST(ACTIONHAPPENED_HL,              TL_IS_6977)
		SYN_CONST(AD_RECORDS_HL,                  TL_IS_6978)
		SYN_CONST(CCOUNT_ACTION_NAME_HL,          TL_IS_6979)
		SYN_FUNCT(DB_ACTION_DETAILS_HL,           TL_IS_6980, TL_IS_6981)

}
#line 20 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 86 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_6982)
		SYN_CONST(ACTIVITY_AFTER_RULEBOOKS_HL,    TL_IS_6983)
		SYN_CONST(ACTIVITY_BEFORE_RULEBOOKS_HL,   TL_IS_6984)
		SYN_CONST(ACTIVITY_FOR_RULEBOOKS_HL,      TL_IS_6985)
		SYN_CONST(ACTIVITY_VAR_CREATORS_HL,       TL_IS_6986)
		SYN_CONST(ACTIVITY_FLAGS_HL,              TL_IS_6987)

}
#line 21 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 104 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_6988)
		SYN_CONST(TIMEDEVENTSTABLE_HL,            TL_IS_6989)
		SYN_CONST(TIMEDEVENTTIMESTABLE_HL,        TL_IS_6990)
		SYN_CONST(PASTACTIONSI6ROUTINES_HL,       TL_IS_6991)
		SYN_CONST(NO_PAST_TENSE_CONDS_HL,         TL_IS_6992)
		SYN_CONST(NO_PAST_TENSE_ACTIONS_HL,       TL_IS_6993)
		SYN_FUNCT(TESTSINGLEPASTSTATE_HL,         TL_IS_6994, TL_IS_6995)

}
#line 22 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 118 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_6996)
		SYN_CONST(TABLEOFVERBS_HL,                TL_IS_6997)

}
#line 23 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 132 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_6998)
		SYN_CONST(DIALOGUEBEATS_HL,               TL_IS_6999)
		SYN_CONST(DIALOGUELINES_HL,               TL_IS_7000)
		SYN_CONST(DIALOGUECHOICES_HL,             TL_IS_7001)
		SYN_CONST(NO_DIALOGUE_BEATS_HL,           TL_IS_7002)
		SYN_CONST(NO_DIALOGUE_LINES_HL,           TL_IS_7003)
		SYN_CONST(NO_DIALOGUE_CHOICES_HL,         TL_IS_7004)

}
#line 24 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 148 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7005)
		SYN_FUNCT(SHOWEXTENSIONVERSIONS_HL,       TL_IS_7006, TL_IS_7007)
		SYN_FUNCT(SHOWFULLEXTENSIONVERSIONS_HL,   TL_IS_7008, TL_IS_7009)
		SYN_FUNCT(SHOWONEEXTENSION_HL,            TL_IS_7010, TL_IS_7011)

}
#line 25 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 159 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7012)
		SYN_FUNCT(SHOWMEINSTANCEDETAILS_HL,       TL_IS_7013, TL_IS_7014)

}
#line 26 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 174 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7015)
		SYN_CONST(BASE_KIND_HWM_HL,               TL_IS_7016)
		SYN_FUNCT(DEFAULTVALUEFINDER_HL,          TL_IS_7017, TL_IS_7018)
		SYN_FUNCT(I7_KIND_NAME_HL,                TL_IS_7019, TL_IS_7020)
		SYN_FUNCT(SHOWMEKINDDETAILS_HL,           TL_IS_7021, TL_IS_7022)
		SYN_CONST(RUCKSACK_CLASS_HL,              TL_IS_7023)
		SYN_CONST(KINDHIERARCHY_HL,               TL_IS_7024)
		SYN_CONST(KINDMETADATA_HL,                TL_IS_7025)

}
#line 27 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 194 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7026)
		SYN_CONST(RESOURCEIDSOFFIGURES_HL,        TL_IS_7027)
		SYN_CONST(RESOURCEIDSOFSOUNDS_HL,         TL_IS_7028)
		SYN_CONST(NO_EXTERNAL_FILES_HL,           TL_IS_7029)
		SYN_CONST(NO_INTERNAL_FILES_HL,           TL_IS_7030)
		SYN_CONST(TABLEOFEXTERNALFILES_HL,        TL_IS_7031)
		SYN_CONST(TABLEOFINTERNALFILES_HL,        TL_IS_7032)

}
#line 28 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 208 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7033)
		SYN_CONST(CCOUNT_PROPERTY_HL,             TL_IS_7034)

}
#line 29 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 220 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7035)
		SYN_FUNCT(CREATEDYNAMICRELATIONS_HL,      TL_IS_7036, TL_IS_7037)
		SYN_CONST(CCOUNT_BINARY_PREDICATE_HL,     TL_IS_7038)
		SYN_FUNCT(ITERATERELATIONS_HL,            TL_IS_7039, TL_IS_7040)
		SYN_FUNCT(RPROPERTY_HL,                   TL_IS_7041, TL_IS_7042)

}
#line 30 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 236 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7043)
		SYN_CONST(NUMBER_RULEBOOKS_CREATED_HL,    TL_IS_7044)
		SYN_CONST(RULEBOOK_VAR_CREATORS_HL,       TL_IS_7045)
		SYN_FUNCT(SLOW_LOOKUP_HL,                 TL_IS_7046, TL_IS_7047)
		SYN_CONST(RULEBOOKS_ARRAY_HL,             TL_IS_7048)
		SYN_CONST(RULEBOOKNAMES_HL,               TL_IS_7049)

}
#line 31 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 254 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7050)
		SYN_FUNCT(RULEPRINTINGRULE_HL,            TL_IS_7051, TL_IS_7052)

	SYN_SUBMD(TL_IS_7053)
		SYN_CONST(RESPONSEDIVISIONS_HL,           TL_IS_7054)
		SYN_CONST(RESPONSETEXTS_HL,               TL_IS_7055)
		SYN_CONST(NO_RESPONSES_HL,                TL_IS_7056)
		SYN_FUNCT(PRINT_RESPONSE_HL,              TL_IS_7057, TL_IS_7058)

}
#line 32 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 270 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7059)
		SYN_FUNCT(SHOWSCENESTATUS_HL,             TL_IS_7060, TL_IS_7061)
		SYN_FUNCT(DETECTSCENECHANGE_HL,           TL_IS_7062, TL_IS_7063)

}
#line 33 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 285 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7064)
		SYN_FUNCT(PRINT_TABLE_HL,                 TL_IS_7065, TL_IS_7066)
		SYN_CONST(TABLEOFTABLES_HL,               TL_IS_7067)
		SYN_CONST(TB_BLANKS_HL,                   TL_IS_7068)
		SYN_CONST(RANKING_TABLE_HL,               TL_IS_7069)

	SYN_SUBMD(TL_IS_7070)
		SYN_FUNCT(TC_KOV_HL,                      TL_IS_7071, TL_IS_7072)

}
#line 34 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 300 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7073)
		SYN_FUNCT(TESTSCRIPTSUB_HL,               TL_IS_7074, TL_IS_7075)

}
#line 35 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
	
{
#line 312 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
	SYN_SUBMD(TL_IS_7076)
		SYN_CONST(NO_USE_OPTIONS_HL,              TL_IS_7077)
		SYN_FUNCT(TESTUSEOPTION_HL,               TL_IS_7078, TL_IS_7079)
		SYN_FUNCT(PRINT_USE_OPTION_HL,            TL_IS_7080, TL_IS_7081)
		SYN_CONST(USE_OPTION_VALUES_HL,           TL_IS_7082)

}
#line 36 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
;
}

#if defined(CORE_MODULE)
#line 322 "inter/pipeline-module/Chapter 5/Synoptic Hierarchy.w"
inter_name *SynopticHierarchy__printing_function_iname(inter_tree *I, kind *K) {
	if (Kinds__eq(K, K_use_option)) return HierarchyLocations__iname(I, PRINT_USE_OPTION_HL);
	if (Kinds__eq(K, K_table)) return HierarchyLocations__iname(I, PRINT_TABLE_HL);
	if (Kinds__eq(K, K_response)) return HierarchyLocations__iname(I, PRINT_RESPONSE_HL);
	return NULL;
}
#endif

#line 9 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
inter_symbol *Synoptic__get_symbol(inter_package *pack, text_stream *name) {
	inter_symbol *loc_s =
		InterSymbolsTable__symbol_from_name(InterPackage__scope(pack), name);
	if (loc_s == NULL) Metadata__err("package symbol not found", pack, name);
	return loc_s;
}

#line 16 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
inter_tree_node *Synoptic__get_definition(inter_package *pack, text_stream *name) {
	inter_symbol *def_s = InterSymbolsTable__symbol_from_name(InterPackage__scope(pack), name);
	if (def_s == NULL) {
		LOG("Unable to find symbol %S in $6\n", name, pack);
		internal_error("no symbol");
	}
	inter_tree_node *D = def_s->definition;
	if (D == NULL) {
		LOG("Undefined symbol %S in $6\n", name, pack);
		internal_error("undefined symbol");
	}
	return D;
}

#line 34 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
inter_symbol *Synoptic__get_optional_symbol(inter_package *pack, text_stream *name) {
	return InterSymbolsTable__symbol_from_name(InterPackage__scope(pack), name);
}

#line 38 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
inter_tree_node *Synoptic__get_optional_definition(inter_package *pack, text_stream *name) {
	inter_symbol *def_s = InterSymbolsTable__symbol_from_name(InterPackage__scope(pack), name);
	if (def_s == NULL) return NULL;
	inter_tree_node *D = def_s->definition;
	if (D == NULL) internal_error("undefined symbol");
	return D;
}

#line 49 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
inter_symbol *Synoptic__new_symbol(inter_package *pack, text_stream *name) {
	return InterSymbolsTable__create_with_unique_name(InterPackage__scope(pack), name);
}

#line 56 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
void Synoptic__textual_constant(inter_tree *I, pipeline_step *step,
	inter_symbol *con_s, text_stream *S, inter_bookmark *IBM) {
	Produce__guard(ConstantInstruction__new(IBM, con_s,
		LargeScale__text_literal_type(I), InterValuePairs__from_text(IBM, S),
		(inter_ti) InterBookmark__baseline(IBM) + 1, NULL));
}

#line 66 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
inter_package *synoptic_fn_package = NULL;
packaging_state synoptic_fn_ps;
void Synoptic__begin_function(inter_tree *I, inter_name *iname) {
	synoptic_fn_package = Produce__function_body(I, &synoptic_fn_ps, iname);
}
void Synoptic__end_function(inter_tree *I, pipeline_step *step, inter_name *iname) {
	Produce__end_function_body(I);
	Packaging__exit(I, synoptic_fn_ps);
}

#line 79 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
inter_symbol *Synoptic__local(inter_tree *I, text_stream *name, text_stream *comment) {
	return Produce__local(I, K_value, name, comment);
}

#line 86 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
inter_tree_node *synoptic_array_node = NULL;
packaging_state synoptic_array_ps;

#line 89 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
void Synoptic__begin_array(inter_tree *I, pipeline_step *step, inter_name *iname) {
	Synoptic__begin_array_inner(I, step, iname, CONST_LIST_FORMAT_WORDS);
}

#line 93 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
void Synoptic__begin_bounded_array(inter_tree *I, pipeline_step *step, inter_name *iname) {
	Synoptic__begin_array_inner(I, step, iname, CONST_LIST_FORMAT_B_WORDS);
}

#line 97 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
void Synoptic__begin_byte_array(inter_tree *I, pipeline_step *step, inter_name *iname) {
	Synoptic__begin_array_inner(I, step, iname, CONST_LIST_FORMAT_BYTES);
}

#line 101 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
void Synoptic__begin_array_inner(inter_tree *I, pipeline_step *step, inter_name *iname,
	inter_ti format) {
	synoptic_array_ps = Packaging__enter_home_of(iname);
	inter_symbol *con_s = InterNames__to_symbol(iname);
	inter_ti TID = InterTypes__to_TID(InterBookmark__scope(Packaging__at(I)),
		InterTypes__from_constructor_code(LIST_ITCONC));
	synoptic_array_node = Inode__new_with_3_data_fields(Packaging__at(I), CONSTANT_IST,
		 InterSymbolsTable__id_at_bookmark(Packaging__at(I), con_s),
		 TID, format, NULL,
		 (inter_ti) InterBookmark__baseline(Packaging__at(I)) + 1);
}

#line 113 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
void Synoptic__end_array(inter_tree *I) {
	inter_error_message *E = VerifyingInter__instruction(
		InterBookmark__package(Packaging__at(I)), synoptic_array_node);
	if (E) {
		InterErrors__issue(E);
		internal_error("synoptic array failed verification");
	}
	NodePlacement__move_to_moving_bookmark(synoptic_array_node, Packaging__at(I));
	Packaging__exit(I, synoptic_array_ps);
}

#line 127 "inter/pipeline-module/Chapter 5/Synoptic Utilities.w"
void Synoptic__numeric_entry(inter_ti N) {
	Inode__extend_instruction_by(synoptic_array_node, 2);
	InterValuePairs__set(synoptic_array_node, synoptic_array_node->W.extent-2,
		InterValuePairs__number(N));
}
void Synoptic__symbol_entry(inter_symbol *S) {
	Inode__extend_instruction_by(synoptic_array_node, 2);
	inter_package *pack = InterPackage__container(synoptic_array_node);
	inter_symbol *local_S = InterSymbolsTable__create_with_unique_name(
		InterPackage__scope(pack), InterSymbol__identifier(S));
	Wiring__wire_to(local_S, S);
	InterValuePairs__set(synoptic_array_node, synoptic_array_node->W.extent-2,
		InterValuePairs__symbolic_in(pack, local_S));
}
void Synoptic__textual_entry(text_stream *text) {
	inter_tree *I = Inode__tree(synoptic_array_node);
	Inode__extend_instruction_by(synoptic_array_node, 2);
	InterValuePairs__set(synoptic_array_node, synoptic_array_node->W.extent-2,
		InterValuePairs__from_text(Packaging__at(I), text));
}

#line 9 "inter/pipeline-module/Chapter 5/Extensions.w"
void SynopticExtensions__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->extension_nodes) > 0) 
{
#line 21 "inter/pipeline-module/Chapter 5/Extensions.w"
	InterNodeList__array_sort(inv->extension_nodes, MakeSynopticModuleStage__category_order);
	for (int i=0; i<InterNodeList__array_len(inv->extension_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->extension_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7083);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i+1));
	}

}
#line 10 "inter/pipeline-module/Chapter 5/Extensions.w"
;
	
{
#line 47 "inter/pipeline-module/Chapter 5/Extensions.w"
	inter_name *iname = HierarchyLocations__iname(I, SHOWEXTENSIONVERSIONS_HL);
	Synoptic__begin_function(I, iname);
	for (int i=0; i<InterNodeList__array_len(inv->extension_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->extension_nodes->list[i].node);
		inter_ti modesty = Metadata__read_numeric(pack, TL_IS_7084);
		if (modesty == 0) {
			text_stream *credit = Str__duplicate(Metadata__required_textual(pack, TL_IS_7085));
			WRITE_TO(credit, "\n");
			Produce__inv_primitive(I, PRINT_BIP);
			Produce__down(I);
				Produce__val_text(I, credit);
			Produce__up(I);
		}
	}
	Synoptic__end_function(I, step, iname);

}
#line 11 "inter/pipeline-module/Chapter 5/Extensions.w"
;
	
{
#line 67 "inter/pipeline-module/Chapter 5/Extensions.w"
	inter_name *iname = HierarchyLocations__iname(I, SHOWFULLEXTENSIONVERSIONS_HL);
	Synoptic__begin_function(I, iname);
	for (int i=0; i<InterNodeList__array_len(inv->extension_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->extension_nodes->list[i].node);
		text_stream *credit = Str__duplicate(Metadata__required_textual(pack, TL_IS_7086));
		WRITE_TO(credit, "\n");
		Produce__inv_primitive(I, PRINT_BIP);
		Produce__down(I);
			Produce__val_text(I, credit);
		Produce__up(I);
	}
	Synoptic__end_function(I, step, iname);

}
#line 12 "inter/pipeline-module/Chapter 5/Extensions.w"
;
	
{
#line 85 "inter/pipeline-module/Chapter 5/Extensions.w"
	inter_name *iname = HierarchyLocations__iname(I, SHOWONEEXTENSION_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *id_s = Synoptic__local(I, TL_IS_7087, NULL);
	for (int i=0; i<InterNodeList__array_len(inv->extension_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->extension_nodes->list[i].node);
		text_stream *credit = Metadata__required_textual(pack, TL_IS_7088);
		Produce__inv_primitive(I, IF_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, EQ_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, id_s);
				Produce__val(I, K_value, InterValuePairs__number((inter_ti) (i + 1)));
			Produce__up(I);
			Produce__code(I);
			Produce__down(I);
				Produce__inv_primitive(I, PRINT_BIP);
				Produce__down(I);
					Produce__val_text(I, credit);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	}
	Synoptic__end_function(I, step, iname);

}
#line 13 "inter/pipeline-module/Chapter 5/Extensions.w"
;
}

#line 32 "inter/pipeline-module/Chapter 5/Literal Text.w"
void SynopticText__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->text_nodes) > 0) {
		InterNodeList__array_sort(inv->text_nodes, SynopticText__cmp);
		inter_package *texts_pack =
			Packaging__incarnate(
				LargeScale__synoptic_submodule(I,
					LargeScale__register_submodule_identity(TL_IS_7089)));
		inter_bookmark IBM = InterBookmark__at_end_of_this_package(texts_pack);
		text_stream *latest_text = NULL;
		inter_symbol *latest_s = NULL;
		for (int i=0, j=0; i<InterNodeList__array_len(inv->text_nodes); i++) {
			inter_tree_node *P = inv->text_nodes->list[i].node;
			inter_package *pack = InterPackage__container(P);
			text_stream *S = SynopticText__text_quoted_here(P);
			if ((latest_text == NULL) || (Str__ne(S, latest_text)))
				
{
#line 64 "inter/pipeline-module/Chapter 5/Literal Text.w"
	TEMPORARY_TEXT(A)
	WRITE_TO(A, "alphabetised_text_%d", j++);
	inter_symbol *alpha_s = Synoptic__new_symbol(texts_pack, A);
	DISCARD_TEXT(A)
	Synoptic__textual_constant(I, step, alpha_s, S, &IBM);
	latest_s = alpha_s;
	latest_text = S;

}
#line 47 "inter/pipeline-module/Chapter 5/Literal Text.w"
;
			
{
#line 88 "inter/pipeline-module/Chapter 5/Literal Text.w"
	inter_symbol *ref_s = Synoptic__new_symbol(pack, TL_IS_7090);

	Wiring__wire_to(ref_s, latest_s);
	inter_pair val = InterValuePairs__symbolic_in(InterPackage__container(P), ref_s);
	ConstantInstruction__set_constant(P, val);
	ConstantInstruction__set_type(P, InterTypes__unchecked());

}
#line 48 "inter/pipeline-module/Chapter 5/Literal Text.w"
;
		}
	}
}

#line 99 "inter/pipeline-module/Chapter 5/Literal Text.w"
text_stream *SynopticText__text_quoted_here(inter_tree_node *P) {
	if (ConstantInstruction__list_format(P) == CONST_LIST_FORMAT_NONE) {
		inter_pair val = ConstantInstruction__constant(P);
		return InterValuePairs__to_text(Inode__tree(P), val);
	}
	return NULL;
}

#line 107 "inter/pipeline-module/Chapter 5/Literal Text.w"
int SynopticText__cmp(const void *ent1, const void *ent2) {
	ina_entry *E1 = (ina_entry *) ent1;
	ina_entry *E2 = (ina_entry *) ent2;
	if (E1 == E2) return 0;
	inter_tree_node *P1 = E1->node;
	inter_tree_node *P2 = E2->node;
	text_stream *S1 = SynopticText__text_quoted_here(P1);
	text_stream *S2 = SynopticText__text_quoted_here(P2);
	return Str__cmp(S1, S2);
}

#line 17 "inter/pipeline-module/Chapter 5/Responses.w"
void SynopticResponses__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->response_nodes) > 0) 
{
#line 31 "inter/pipeline-module/Chapter 5/Responses.w"
	for (int i=0; i<InterNodeList__array_len(inv->response_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->response_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7091);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i+1));
	}

}
#line 18 "inter/pipeline-module/Chapter 5/Responses.w"
;
	
{
#line 38 "inter/pipeline-module/Chapter 5/Responses.w"
	inter_name *iname = HierarchyLocations__iname(I, NO_RESPONSES_HL);
	Produce__numeric_constant(I, iname, K_value, (inter_ti) (InterNodeList__array_len(inv->response_nodes)));

}
#line 19 "inter/pipeline-module/Chapter 5/Responses.w"
;
	
{
#line 45 "inter/pipeline-module/Chapter 5/Responses.w"
	inter_name *iname = HierarchyLocations__iname(I, RESPONSETEXTS_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->response_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->response_nodes->list[i].node);
		inter_symbol *value_s = Metadata__required_symbol(pack, TL_IS_7092);
		Synoptic__symbol_entry(value_s);
	}
	Synoptic__numeric_entry(0);
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 20 "inter/pipeline-module/Chapter 5/Responses.w"
;
	
{
#line 67 "inter/pipeline-module/Chapter 5/Responses.w"
	inter_name *iname = HierarchyLocations__iname(I, RESPONSEDIVISIONS_HL);
	Synoptic__begin_array(I, step, iname);
	text_stream *current_group = NULL; int start_pos = -1;
	for (int i=0; i<InterNodeList__array_len(inv->response_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->response_nodes->list[i].node);
		text_stream *group = Metadata__required_textual(pack, TL_IS_7093);
		if (Str__ne(group, current_group)) {
			if (start_pos >= 0) {
				Synoptic__textual_entry(current_group);
				Synoptic__numeric_entry((inter_ti) start_pos + 1);
				Synoptic__numeric_entry((inter_ti) i);
			}
			current_group = group;
			start_pos = i;
		}
	}
	if (start_pos >= 0) {
		Synoptic__textual_entry(current_group);
		Synoptic__numeric_entry((inter_ti) start_pos + 1);
		Synoptic__numeric_entry((inter_ti) InterNodeList__array_len(inv->response_nodes));
	}
	Synoptic__numeric_entry(0);
	Synoptic__numeric_entry(0);
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 21 "inter/pipeline-module/Chapter 5/Responses.w"
;
	
{
#line 107 "inter/pipeline-module/Chapter 5/Responses.w"
	inter_name *iname = HierarchyLocations__iname(I, PRINT_RESPONSE_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *R_s = Synoptic__local(I, TL_IS_7094, NULL);

	for (int i=0; i<InterNodeList__array_len(inv->response_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->response_nodes->list[i].node);
		inter_ti m = Metadata__read_numeric(pack, TL_IS_7095);
		inter_symbol *rule_s = Metadata__required_symbol(pack, TL_IS_7096);
		Produce__inv_primitive(I, IF_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, EQ_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, R_s);
				Produce__val(I, K_value, InterValuePairs__number((inter_ti) i+1));
			Produce__up(I);
			Produce__code(I);
			Produce__down(I);
				Produce__inv_call_iname(I, HierarchyLocations__iname(I, RULEPRINTINGRULE_HL));
				Produce__down(I);
					Produce__val_symbol(I, K_value, rule_s);
				Produce__up(I);
				Produce__inv_primitive(I, PRINT_BIP);
				Produce__down(I);
					Produce__val_text(I, TL_IS_7097);
				Produce__up(I);
				Produce__inv_primitive(I, PRINTCHAR_BIP);
				Produce__down(I);
					Produce__val(I, K_value, InterValuePairs__number((inter_ti) ('A' + m)));
				Produce__up(I);
				Produce__inv_primitive(I, PRINT_BIP);
				Produce__down(I);
					Produce__val_text(I, TL_IS_7098);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	}
	Synoptic__end_function(I, step, iname);

}
#line 22 "inter/pipeline-module/Chapter 5/Responses.w"
;
}

#line 16 "inter/pipeline-module/Chapter 5/Rules.w"
void SynopticRules__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->rulebook_nodes) > 0) 
{
#line 39 "inter/pipeline-module/Chapter 5/Rules.w"
	InterNodeList__array_sort(inv->rulebook_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->rulebook_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->rulebook_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7100);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i));
	}

}
#line 17 "inter/pipeline-module/Chapter 5/Rules.w"
;
	int economy = FALSE;
	inter_symbol *me_s = InterSymbolsTable__URL_to_symbol(I,
		TL_IS_7099);
	if (me_s) economy = InterSymbol__evaluate_to_int(me_s);
	
{
#line 48 "inter/pipeline-module/Chapter 5/Rules.w"
	inter_name *iname = HierarchyLocations__iname(I, NUMBER_RULEBOOKS_CREATED_HL);
	Produce__numeric_constant(I, iname, K_value,
		(inter_ti) (InterNodeList__array_len(inv->rulebook_nodes)));

}
#line 22 "inter/pipeline-module/Chapter 5/Rules.w"
;
	
{
#line 53 "inter/pipeline-module/Chapter 5/Rules.w"
	inter_name *iname = HierarchyLocations__iname(I, RULEBOOKNAMES_HL);
	Synoptic__begin_array(I, step, iname);
	if (economy) {
		Synoptic__numeric_entry(0);
		Synoptic__numeric_entry(0);
	} else {
		for (int i=0; i<InterNodeList__array_len(inv->rulebook_nodes); i++) {
			inter_package *pack =
				PackageInstruction__at_this_head(inv->rulebook_nodes->list[i].node);
			text_stream *name = Metadata__required_textual(pack, TL_IS_7101);
			Synoptic__textual_entry(name);
		}
	}
	Synoptic__end_array(I);

}
#line 23 "inter/pipeline-module/Chapter 5/Rules.w"
;
	if (economy) {
		
{
#line 105 "inter/pipeline-module/Chapter 5/Rules.w"
	inter_name *iname = HierarchyLocations__iname(I, SLOW_LOOKUP_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *rb_s = Synoptic__local(I, TL_IS_7105, NULL);

	Produce__inv_primitive(I, SWITCH_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, rb_s);
		Produce__code(I);
		Produce__down(I);
		for (int i=0; i<InterNodeList__array_len(inv->rulebook_nodes); i++) {
			inter_package *pack = PackageInstruction__at_this_head(inv->rulebook_nodes->list[i].node);
			inter_symbol *vc_s = Metadata__optional_symbol(pack, TL_IS_7106);
			if (vc_s) {
				Produce__inv_primitive(I, CASE_BIP);
				Produce__down(I);
					Produce__val(I, K_value, InterValuePairs__number((inter_ti) i));
					Produce__code(I);
					Produce__down(I);
						Produce__inv_primitive(I, RETURN_BIP);
						Produce__down(I);
							Produce__val_symbol(I, K_value, vc_s);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			}
		}
		Produce__up(I);
	Produce__up(I);
	Produce__inv_primitive(I, RETURN_BIP);
	Produce__down(I);
		Produce__val(I, K_value, InterValuePairs__number(0));
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 25 "inter/pipeline-module/Chapter 5/Rules.w"
;
	} else {
		
{
#line 91 "inter/pipeline-module/Chapter 5/Rules.w"
	inter_name *iname = HierarchyLocations__iname(I, SLOW_LOOKUP_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *rb_s = Synoptic__local(I, TL_IS_7104, NULL);
	Produce__inv_primitive(I, RETURN_BIP);
	Produce__down(I);
		Produce__inv_primitive(I, LOOKUP_BIP);
		Produce__down(I);
			Produce__val_iname(I, K_value, HierarchyLocations__iname(I, RULEBOOK_VAR_CREATORS_HL));
			Produce__val_symbol(I, K_value, rb_s);
		Produce__up(I);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 27 "inter/pipeline-module/Chapter 5/Rules.w"
;
		
{
#line 69 "inter/pipeline-module/Chapter 5/Rules.w"
	inter_name *iname = HierarchyLocations__iname(I, RULEBOOK_VAR_CREATORS_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->rulebook_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->rulebook_nodes->list[i].node);
		inter_symbol *vc_s = Metadata__optional_symbol(pack, TL_IS_7102);
		if (vc_s) Synoptic__symbol_entry(vc_s);
		else Synoptic__numeric_entry(0);
	}
	Synoptic__end_array(I);

}
#line 28 "inter/pipeline-module/Chapter 5/Rules.w"
;
	}
	
{
#line 80 "inter/pipeline-module/Chapter 5/Rules.w"
	inter_name *iname = HierarchyLocations__iname(I, RULEBOOKS_ARRAY_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->rulebook_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->rulebook_nodes->list[i].node);
		inter_symbol *fn_s = Metadata__required_symbol(pack, TL_IS_7103);
		Synoptic__symbol_entry(fn_s);
	}
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 30 "inter/pipeline-module/Chapter 5/Rules.w"
;
	
{
#line 140 "inter/pipeline-module/Chapter 5/Rules.w"
	inter_name *iname = HierarchyLocations__iname(I, RULEPRINTINGRULE_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *R_s = Synoptic__local(I, TL_IS_7107, NULL);

	Produce__inv_primitive(I, IFELSE_BIP);
	Produce__down(I);
		Produce__inv_primitive(I, AND_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, GE_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, R_s);
				Produce__val(I, K_value, InterValuePairs__number(0));
			Produce__up(I);
			Produce__inv_primitive(I, LT_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, R_s);
				Produce__val(I, K_value, InterValuePairs__number((inter_ti)
					InterNodeList__array_len(inv->rulebook_nodes)));
			Produce__up(I);
		Produce__up(I);
		Produce__code(I);
		Produce__down(I);
			
{
#line 172 "inter/pipeline-module/Chapter 5/Rules.w"
	if (economy) {
		Produce__inv_primitive(I, PRINT_BIP);
		Produce__down(I);
			Produce__val_text(I, TL_IS_7108);
		Produce__up(I);
		Produce__inv_primitive(I, PRINTNUMBER_BIP);
		Produce__down(I);
			Produce__val_symbol(I, K_value, R_s);
		Produce__up(I);
		Produce__inv_primitive(I, PRINT_BIP);
		Produce__down(I);
			Produce__val_text(I, TL_IS_7109);
		Produce__up(I);
	} else {
		Produce__inv_primitive(I, PRINTSTRING_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, LOOKUP_BIP);
			Produce__down(I);
				Produce__val_iname(I, K_value, HierarchyLocations__iname(I, RULEBOOKNAMES_HL));
				Produce__val_symbol(I, K_value, R_s);
			Produce__up(I);
		Produce__up(I);
	}

}
#line 162 "inter/pipeline-module/Chapter 5/Rules.w"
;
		Produce__up(I);
		Produce__code(I);
		Produce__down(I);
			
{
#line 197 "inter/pipeline-module/Chapter 5/Rules.w"
	if (economy) {
		Produce__inv_primitive(I, PRINT_BIP);
		Produce__down(I);
			Produce__val_text(I, TL_IS_7110);
		Produce__up(I);
		Produce__inv_primitive(I, PRINTNUMBER_BIP);
		Produce__down(I);
			Produce__val_symbol(I, K_value, R_s);
		Produce__up(I);
		Produce__inv_primitive(I, PRINT_BIP);
		Produce__down(I);
			Produce__val_text(I, TL_IS_7111);
		Produce__up(I);
	} else {
		for (int i=0; i<InterNodeList__array_len(inv->rule_nodes); i++) {
			inter_package *pack = PackageInstruction__at_this_head(inv->rule_nodes->list[i].node);
			text_stream *name = Metadata__required_textual(pack, TL_IS_7112);
			inter_symbol *rule_s = Metadata__required_symbol(pack, TL_IS_7113);
			if (Str__len(name) == 0) continue;
			Produce__inv_primitive(I, IF_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, EQ_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, R_s);
					Produce__val_symbol(I, K_value, rule_s);
				Produce__up(I);
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, PRINT_BIP);
					Produce__down(I);
						Produce__val_text(I, name);
					Produce__up(I);
					Produce__rtrue(I);
				Produce__up(I);
			Produce__up(I);
		}
		Produce__inv_primitive(I, PRINT_BIP);
		Produce__down(I);
			Produce__val_text(I, TL_IS_7114);
		Produce__up(I);
		Produce__inv_primitive(I, PRINTNUMBER_BIP);
		Produce__down(I);
			Produce__val_symbol(I, K_value, R_s);
		Produce__up(I);
		Produce__inv_primitive(I, PRINT_BIP);
		Produce__down(I);
			Produce__val_text(I, TL_IS_7115);
		Produce__up(I);
	}

}
#line 166 "inter/pipeline-module/Chapter 5/Rules.w"
;
		Produce__up(I);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 31 "inter/pipeline-module/Chapter 5/Rules.w"
;
}

#line 9 "inter/pipeline-module/Chapter 5/Activities.w"
void SynopticActivities__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->activity_nodes) > 0) 
{
#line 27 "inter/pipeline-module/Chapter 5/Activities.w"
	InterNodeList__array_sort(inv->activity_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->activity_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->activity_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7116);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i));
		D = Synoptic__get_optional_definition(pack, TL_IS_7117);
		if (D) ConstantInstruction__set_constant(D,
			InterValuePairs__number((inter_ti) i+10000));
	}

}
#line 10 "inter/pipeline-module/Chapter 5/Activities.w"
;
	
{
#line 38 "inter/pipeline-module/Chapter 5/Activities.w"
	inter_name *iname = HierarchyLocations__iname(I, ACTIVITY_AFTER_RULEBOOKS_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->activity_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->activity_nodes->list[i].node);
		inter_symbol *vc_s = Metadata__required_symbol(pack, TL_IS_7118);
		Synoptic__symbol_entry(vc_s);
	}
	Synoptic__end_array(I);

}
#line 11 "inter/pipeline-module/Chapter 5/Activities.w"
;
	
{
#line 48 "inter/pipeline-module/Chapter 5/Activities.w"
	inter_name *iname = HierarchyLocations__iname(I, ACTIVITY_BEFORE_RULEBOOKS_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->activity_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->activity_nodes->list[i].node);
		inter_symbol *vc_s = Metadata__required_symbol(pack, TL_IS_7119);
		Synoptic__symbol_entry(vc_s);
	}
	Synoptic__end_array(I);

}
#line 12 "inter/pipeline-module/Chapter 5/Activities.w"
;
	
{
#line 58 "inter/pipeline-module/Chapter 5/Activities.w"
	inter_name *iname = HierarchyLocations__iname(I, ACTIVITY_FOR_RULEBOOKS_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->activity_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->activity_nodes->list[i].node);
		inter_symbol *vc_s = Metadata__required_symbol(pack, TL_IS_7120);
		Synoptic__symbol_entry(vc_s);
	}
	Synoptic__end_array(I);

}
#line 13 "inter/pipeline-module/Chapter 5/Activities.w"
;
	
{
#line 68 "inter/pipeline-module/Chapter 5/Activities.w"
	inter_name *iname = HierarchyLocations__iname(I, ACTIVITY_VAR_CREATORS_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->activity_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->activity_nodes->list[i].node);
		inter_symbol *vc_s = Metadata__optional_symbol(pack, TL_IS_7121);
		if (vc_s) Synoptic__symbol_entry(vc_s);
		else Synoptic__numeric_entry(0);
	}
	Synoptic__end_array(I);

}
#line 14 "inter/pipeline-module/Chapter 5/Activities.w"
;
	
{
#line 79 "inter/pipeline-module/Chapter 5/Activities.w"
	inter_name *iname = HierarchyLocations__iname(I, ACTIVITY_FLAGS_HL);
	Synoptic__begin_byte_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->activity_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->activity_nodes->list[i].node);
		inter_ti flags = 0;
		if (Metadata__read_numeric(pack, TL_IS_7122)) flags += 1;
		if (Metadata__read_numeric(pack, TL_IS_7123)) flags += 2;
		Synoptic__numeric_entry(flags);
	}
	Synoptic__end_array(I);

}
#line 15 "inter/pipeline-module/Chapter 5/Activities.w"
;
}

#line 9 "inter/pipeline-module/Chapter 5/Actions.w"
void SynopticActions__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->action_nodes) > 0) 
{
#line 30 "inter/pipeline-module/Chapter 5/Actions.w"
	InterNodeList__array_sort(inv->action_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->action_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->action_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7124);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i));
		D = Synoptic__get_optional_definition(pack, TL_IS_7125);
		if (D) ConstantInstruction__set_constant(D,
			InterValuePairs__number((inter_ti) i+20000));
	}

}
#line 10 "inter/pipeline-module/Chapter 5/Actions.w"
;
	
{
#line 42 "inter/pipeline-module/Chapter 5/Actions.w"
	inter_name *iname = HierarchyLocations__iname(I, CCOUNT_ACTION_NAME_HL);
	Produce__numeric_constant(I, iname, K_value, (inter_ti) InterNodeList__array_len(inv->action_nodes));

}
#line 11 "inter/pipeline-module/Chapter 5/Actions.w"
;
	
{
#line 46 "inter/pipeline-module/Chapter 5/Actions.w"
	inter_name *iname = HierarchyLocations__iname(I, AD_RECORDS_HL);
	Produce__numeric_constant(I, iname, K_value, (inter_ti) InterNodeList__array_len(inv->action_nodes));

}
#line 12 "inter/pipeline-module/Chapter 5/Actions.w"
;
	if (InterNodeList__array_len(inv->action_nodes) > 0) {
		
{
#line 50 "inter/pipeline-module/Chapter 5/Actions.w"
	inter_name *iname = HierarchyLocations__iname(I, ACTIONHAPPENED_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<=(InterNodeList__array_len(inv->action_nodes)/16); i++)
		Synoptic__numeric_entry(0);
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 14 "inter/pipeline-module/Chapter 5/Actions.w"
;
		
{
#line 58 "inter/pipeline-module/Chapter 5/Actions.w"
	inter_name *iname = HierarchyLocations__iname(I, ACTIONCODING_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->action_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->action_nodes->list[i].node);
		inter_symbol *double_sharp_s = Metadata__optional_symbol(pack, TL_IS_7126);
		inter_ti no = Metadata__read_optional_numeric(pack, TL_IS_7127);
		if ((no) || (double_sharp_s == NULL)) Synoptic__numeric_entry(0);
		else Synoptic__symbol_entry(double_sharp_s);
	}
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 15 "inter/pipeline-module/Chapter 5/Actions.w"
;
		
{
#line 78 "inter/pipeline-module/Chapter 5/Actions.w"
	inter_name *iname = HierarchyLocations__iname(I, ACTIONDATA_HL);
	Synoptic__begin_bounded_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->action_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->action_nodes->list[i].node);
		inter_symbol *double_sharp_s = Metadata__optional_symbol(pack, TL_IS_7128);
		if (Metadata__read_optional_numeric(pack, TL_IS_7129)) {
			if (double_sharp_s) Synoptic__symbol_entry(double_sharp_s);
			else Synoptic__numeric_entry(0);
			Synoptic__numeric_entry(0x38); 
			Synoptic__numeric_entry(0);
			Synoptic__numeric_entry(0);
			Synoptic__numeric_entry(0);
		} else {
			Synoptic__symbol_entry(double_sharp_s);
			inter_ti out_of_world = Metadata__read_numeric(pack, TL_IS_7130);
			inter_ti requires_light = Metadata__read_numeric(pack, TL_IS_7131);
			inter_ti can_have_noun = Metadata__read_numeric(pack, TL_IS_7132);
			inter_ti can_have_second = Metadata__read_numeric(pack, TL_IS_7133);
			inter_ti noun_access = Metadata__read_numeric(pack, TL_IS_7134);
			inter_ti second_access = Metadata__read_numeric(pack, TL_IS_7135);
			inter_symbol *noun_kind = Metadata__required_symbol(pack, TL_IS_7136);
			inter_symbol *second_kind = Metadata__required_symbol(pack, TL_IS_7137);
			int mn = 0, ms = 0, ml = 0, mnp = 1, msp = 1, hn = 0, hs = 0;
			if (requires_light) ml = 1;
			if (noun_access == REQUIRES_ACCESS) mn = 1;
			if (second_access == REQUIRES_ACCESS) ms = 1;
			if (noun_access == REQUIRES_POSSESSION) { mn = 1; hn = 1; }
			if (second_access == REQUIRES_POSSESSION) { ms = 1; hs = 1; }
			if (can_have_noun == 0) mnp = 0;
			if (can_have_second == 0) msp = 0;
			inter_ti bitmap = (inter_ti) (mn + ms*0x02 + ml*0x04 + mnp*0x08 +
				msp*0x10 + (out_of_world?1:0)*0x20 + hn*0x40 + hs*0x80);
			Synoptic__numeric_entry(bitmap);
			Synoptic__symbol_entry(noun_kind);
			Synoptic__symbol_entry(second_kind);
			inter_symbol *vc_s = Metadata__optional_symbol(pack, TL_IS_7138);
			if (vc_s) Synoptic__symbol_entry(vc_s);
			else Synoptic__numeric_entry(0);
		}
		Synoptic__numeric_entry((inter_ti) (20000 + i));
	}
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 16 "inter/pipeline-module/Chapter 5/Actions.w"
;
	}
	
{
#line 123 "inter/pipeline-module/Chapter 5/Actions.w"
	inter_name *iname = HierarchyLocations__iname(I, DB_ACTION_DETAILS_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *act_s = Synoptic__local(I, TL_IS_7139, NULL);
	inter_symbol *n_s = Synoptic__local(I, TL_IS_7140, NULL);
	inter_symbol *s_s = Synoptic__local(I, TL_IS_7141, NULL);
	inter_symbol *for_say_s = Synoptic__local(I, TL_IS_7142, NULL);
	Produce__inv_primitive(I, SWITCH_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, act_s);
		Produce__code(I);
		Produce__down(I);

	for (int i=0; i<InterNodeList__array_len(inv->action_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->action_nodes->list[i].node);
		inter_symbol *debug_fn_s = Metadata__optional_symbol(pack, TL_IS_7143);
		inter_symbol *double_sharp_s = Metadata__optional_symbol(pack, TL_IS_7144);
		if (double_sharp_s) {
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, double_sharp_s);
				Produce__code(I);
				Produce__down(I);
					if (debug_fn_s) {
						Produce__inv_call_symbol(I, debug_fn_s);
						Produce__down(I);
							Produce__val_symbol(I, K_value, n_s);
							Produce__val_symbol(I, K_value, s_s);
							Produce__val_symbol(I, K_value, for_say_s);
						Produce__up(I);
					} else {
						Produce__inv_primitive(I, PRINT_BIP);
						Produce__down(I);
							TEMPORARY_TEXT(S)
							WRITE_TO(S, "performing kit action %S",
								InterSymbol__identifier(double_sharp_s));
							Produce__val_text(I, S);
							DISCARD_TEXT(S)
						Produce__up(I);
					}
				Produce__up(I);
			Produce__up(I);
		}
	}

		Produce__up(I);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 18 "inter/pipeline-module/Chapter 5/Actions.w"
;
}

#line 13 "inter/pipeline-module/Chapter 5/Instances.w"
void SynopticInstances__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->instance_nodes) > 0)
		InterNodeList__array_sort(inv->instance_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 20 "inter/pipeline-module/Chapter 5/Instances.w"
	inter_name *iname = HierarchyLocations__iname(I, SHOWMEINSTANCEDETAILS_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *which_s = Synoptic__local(I, TL_IS_7145, NULL);
	inter_symbol *na_s = Synoptic__local(I, TL_IS_7146, NULL);
	inter_symbol *t_0_s = Synoptic__local(I, TL_IS_7147, NULL);
	for (int i=0; i<InterNodeList__array_len(inv->instance_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->instance_nodes->list[i].node);
		inter_symbol *showme_s = Metadata__optional_symbol(pack, TL_IS_7148);
		if (showme_s) {
			Produce__inv_primitive(I, STORE_BIP);
			Produce__down(I);
				Produce__ref_symbol(I, K_value, na_s);
				Produce__inv_call_symbol(I, showme_s);
				Produce__down(I);
					Produce__val_symbol(I, K_value, which_s);
					Produce__val_symbol(I, K_value, na_s);
					Produce__val_symbol(I, K_value, t_0_s);
				Produce__up(I);
			Produce__up(I);
		}
	}
	Produce__inv_primitive(I, RETURN_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, na_s);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 16 "inter/pipeline-module/Chapter 5/Instances.w"
;
}

#line 13 "inter/pipeline-module/Chapter 5/Dialogue.w"
void SynopticDialogue__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->instance_nodes) > 0)
		InterNodeList__array_sort(inv->instance_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 22 "inter/pipeline-module/Chapter 5/Dialogue.w"
	inter_ti count = 0;
	for (int i=0; i<InterNodeList__array_len(inv->instance_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->instance_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7149)) count++;
	}

	inter_name *iname = HierarchyLocations__iname(I, DIALOGUEBEATS_HL);
	Synoptic__begin_array(I, step, iname);
	Synoptic__numeric_entry(count);
	if (count == 0) Synoptic__numeric_entry(0);
	for (int i=0; i<InterNodeList__array_len(inv->instance_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->instance_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7150)) {
			inter_symbol *filter = Metadata__optional_symbol(pack, TL_IS_7151);
			if (filter) Synoptic__symbol_entry(filter);
			else internal_error("no beat data");
		}
	}
	Synoptic__end_array(I);

	Produce__numeric_constant(I, HierarchyLocations__iname(I, NO_DIALOGUE_BEATS_HL),
		K_value, (inter_ti) count);

}
#line 16 "inter/pipeline-module/Chapter 5/Dialogue.w"
;
	
{
#line 48 "inter/pipeline-module/Chapter 5/Dialogue.w"
	inter_ti count = 0;
	for (int i=0; i<InterNodeList__array_len(inv->instance_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->instance_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7152)) count++;
	}

	inter_name *iname = HierarchyLocations__iname(I, DIALOGUELINES_HL);
	Synoptic__begin_array(I, step, iname);
	Synoptic__numeric_entry(count);
	if (count == 0) Synoptic__numeric_entry(0);
	for (int i=0; i<InterNodeList__array_len(inv->instance_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->instance_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7153)) {
			inter_symbol *filter = Metadata__optional_symbol(pack, TL_IS_7154);
			if (filter) Synoptic__symbol_entry(filter);
			else internal_error("no line data");
		}
	}
	Synoptic__end_array(I);

	Produce__numeric_constant(I, HierarchyLocations__iname(I, NO_DIALOGUE_LINES_HL),
		K_value, (inter_ti) count);

}
#line 17 "inter/pipeline-module/Chapter 5/Dialogue.w"
;
	
{
#line 74 "inter/pipeline-module/Chapter 5/Dialogue.w"
	inter_ti count = 0;
	for (int i=0; i<InterNodeList__array_len(inv->instance_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->instance_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7155)) count++;
	}

	inter_name *iname = HierarchyLocations__iname(I, DIALOGUECHOICES_HL);
	Synoptic__begin_array(I, step, iname);
	Synoptic__numeric_entry(count);
	if (count == 0) Synoptic__numeric_entry(0);
	for (int i=0; i<InterNodeList__array_len(inv->instance_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->instance_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7156)) {
			inter_symbol *filter = Metadata__optional_symbol(pack, TL_IS_7157);
			if (filter) Synoptic__symbol_entry(filter);
			else internal_error("no line data");
		}
	}
	Synoptic__end_array(I);

	Produce__numeric_constant(I, HierarchyLocations__iname(I, NO_DIALOGUE_CHOICES_HL),
		K_value, (inter_ti) count);

}
#line 18 "inter/pipeline-module/Chapter 5/Dialogue.w"
;
}

#line 10 "inter/pipeline-module/Chapter 5/Kinds.w"
void SynopticKinds__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->kind_nodes) > 0) 
{
#line 32 "inter/pipeline-module/Chapter 5/Kinds.w"
	InterNodeList__array_sort(inv->kind_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->kind_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->kind_nodes->list[i].node);
		inter_symbol *id_s = Metadata__optional_symbol(pack, TL_IS_7158);
		if (id_s) InterSymbol__set_int(id_s, i+2);
	}

}
#line 11 "inter/pipeline-module/Chapter 5/Kinds.w"
;
	if (InterNodeList__array_len(inv->derived_kind_nodes) > 0)
		InterNodeList__array_sort(inv->derived_kind_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 43 "inter/pipeline-module/Chapter 5/Kinds.w"
	int hwm = InterNodeList__array_len(inv->kind_nodes) + 2;
	inter_name *iname = HierarchyLocations__iname(I, BASE_KIND_HWM_HL);
	Produce__numeric_constant(I, iname, K_value, (inter_ti) hwm);

}
#line 14 "inter/pipeline-module/Chapter 5/Kinds.w"
;
	
{
#line 48 "inter/pipeline-module/Chapter 5/Kinds.w"
	inter_name *iname = HierarchyLocations__iname(I, KINDMETADATA_HL);
	Synoptic__begin_array(I, step, iname);
	inter_ti pos = (inter_ti) InterNodeList__array_len(inv->kind_nodes) + 2;
	for (int dummy_entries = 1; dummy_entries <= 2; dummy_entries++) {
		Synoptic__numeric_entry(0);
	}
	for (int i=0; i<InterNodeList__array_len(inv->kind_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->kind_nodes->list[i].node);
		Synoptic__numeric_entry(pos);
		pos += 7;
		if (Metadata__read_optional_numeric(pack, TL_IS_7159)) pos += 12;
	}
	for (int i=0; i<InterNodeList__array_len(inv->kind_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->kind_nodes->list[i].node);

		
{
#line 91 "inter/pipeline-module/Chapter 5/Kinds.w"
	inter_symbol *id_s = Metadata__required_symbol(pack, TL_IS_7161);
	Synoptic__symbol_entry(id_s);

}
#line 65 "inter/pipeline-module/Chapter 5/Kinds.w"
;
		
{
#line 95 "inter/pipeline-module/Chapter 5/Kinds.w"
	if ((Metadata__optional_symbol(pack, TL_IS_7162)) &&
		(Metadata__read_optional_numeric(pack, TL_IS_7163) == FALSE)) {
		inter_symbol *print_fn_s = Metadata__required_symbol(pack, TL_IS_7164);
		Synoptic__symbol_entry(print_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 66 "inter/pipeline-module/Chapter 5/Kinds.w"
;
		
{
#line 104 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7165)) {
		inter_symbol *cmp_fn_s = Metadata__required_symbol(pack, TL_IS_7166);
		Synoptic__symbol_entry(cmp_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 67 "inter/pipeline-module/Chapter 5/Kinds.w"
;
		
{
#line 112 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7167)) {
		inter_symbol *mkdef_fn_s = Metadata__required_symbol(pack, TL_IS_7168);
		Synoptic__symbol_entry(mkdef_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 68 "inter/pipeline-module/Chapter 5/Kinds.w"
;
		
{
#line 120 "inter/pipeline-module/Chapter 5/Kinds.w"
	inter_symbol *ea_s = Metadata__optional_symbol(pack, TL_IS_7169);
	if (ea_s) {
		Synoptic__symbol_entry(ea_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 69 "inter/pipeline-module/Chapter 5/Kinds.w"
;
		
{
#line 128 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__read_optional_numeric(pack, TL_IS_7170)) {
		inter_ti domain_size = Metadata__read_numeric(pack, TL_IS_7171);
		Synoptic__numeric_entry(domain_size);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 70 "inter/pipeline-module/Chapter 5/Kinds.w"
;
		
{
#line 136 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__read_optional_numeric(pack, TL_IS_7172)) {
		Synoptic__numeric_entry(1);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 71 "inter/pipeline-module/Chapter 5/Kinds.w"
;

		if (Metadata__read_optional_numeric(pack, TL_IS_7160)) {
			
{
#line 143 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7173)) {
		inter_symbol *create_fn_s = Metadata__required_symbol(pack, TL_IS_7174);
		Synoptic__symbol_entry(create_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 74 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 151 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7175)) {
		inter_symbol *cast_fn_s = Metadata__required_symbol(pack, TL_IS_7176);
		Synoptic__symbol_entry(cast_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 75 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 159 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7177)) {
		inter_symbol *copy_fn_s = Metadata__required_symbol(pack, TL_IS_7178);
		Synoptic__symbol_entry(copy_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 76 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 167 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7179)) {
		inter_symbol *copy_fn_s = Metadata__required_symbol(pack, TL_IS_7180);
		Synoptic__symbol_entry(copy_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 77 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 175 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7181)) {
		inter_symbol *quick_copy_fn_s = Metadata__required_symbol(pack, TL_IS_7182);
		Synoptic__symbol_entry(quick_copy_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 78 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 183 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7183)) {
		inter_symbol *destroy_fn_s = Metadata__required_symbol(pack, TL_IS_7184);
		Synoptic__symbol_entry(destroy_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 79 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 191 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7185)) {
		inter_symbol *make_mutable_fn_s = Metadata__required_symbol(pack, TL_IS_7186);
		Synoptic__symbol_entry(make_mutable_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 80 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 199 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7187)) {
		inter_symbol *hash_fn_s = Metadata__required_symbol(pack, TL_IS_7188);
		Synoptic__symbol_entry(hash_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 81 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 207 "inter/pipeline-module/Chapter 5/Kinds.w"
	inter_ti SB = 1;
	if (Metadata__read_optional_numeric(pack, TL_IS_7189) > 0)
		SB = Metadata__read_numeric(pack, TL_IS_7190);
	Synoptic__numeric_entry(SB);

}
#line 82 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 213 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7191)) {
		inter_symbol *long_block_size_fn_s = Metadata__required_symbol(pack, TL_IS_7192);
		Synoptic__symbol_entry(long_block_size_fn_s);
	} else {
		if (Metadata__read_optional_numeric(pack, TL_IS_7193) > 0) {
			inter_ti LB = Metadata__read_numeric(pack, TL_IS_7194);
			Synoptic__numeric_entry(LB);
		} else {
			Synoptic__numeric_entry(0);
		}
	}

}
#line 83 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 226 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7195)) {
		inter_symbol *serialise_fn_s = Metadata__required_symbol(pack, TL_IS_7196);
		Synoptic__symbol_entry(serialise_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 84 "inter/pipeline-module/Chapter 5/Kinds.w"
;
			
{
#line 234 "inter/pipeline-module/Chapter 5/Kinds.w"
	if (Metadata__optional_symbol(pack, TL_IS_7197)) {
		inter_symbol *unserialise_fn_s = Metadata__required_symbol(pack, TL_IS_7198);
		Synoptic__symbol_entry(unserialise_fn_s);
	} else {
		Synoptic__numeric_entry(0);
	}

}
#line 85 "inter/pipeline-module/Chapter 5/Kinds.w"
;
		}
	}
	Synoptic__end_array(I);

}
#line 15 "inter/pipeline-module/Chapter 5/Kinds.w"
;
	
{
#line 242 "inter/pipeline-module/Chapter 5/Kinds.w"
	inter_name *iname = HierarchyLocations__iname(I, DEFAULTVALUEFINDER_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *k_s = Synoptic__local(I, TL_IS_7199, NULL);
	for (int i=0; i<InterNodeList__array_len(inv->derived_kind_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->derived_kind_nodes->list[i].node);
		if (Metadata__read_numeric(pack, TL_IS_7200)) {
			inter_symbol *rks_s = Synoptic__get_symbol(pack, TL_IS_7201);
			inter_symbol *dv_s = Synoptic__get_symbol(pack, TL_IS_7202);
			Produce__inv_primitive(I, IF_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, EQ_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, k_s);
					Produce__val_symbol(I, K_value, rks_s);
				Produce__up(I);
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, RETURN_BIP);
					Produce__down(I);
						Produce__val_symbol(I, K_value, dv_s);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
		}
	}
	Produce__rfalse(I);
	Synoptic__end_function(I, step, iname);

}
#line 16 "inter/pipeline-module/Chapter 5/Kinds.w"
;
	
{
#line 272 "inter/pipeline-module/Chapter 5/Kinds.w"
	inter_name *iname = HierarchyLocations__iname(I, I7_KIND_NAME_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *k_s = Synoptic__local(I, TL_IS_7203, NULL);
	for (int i=0; i<InterNodeList__array_len(inv->kind_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->kind_nodes->list[i].node);
		inter_symbol *class_s = Metadata__optional_symbol(pack, TL_IS_7204);
		if (class_s) {
			text_stream *pn = Metadata__required_textual(pack, TL_IS_7205);
			Produce__inv_primitive(I, IF_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, EQ_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, k_s);
					Produce__val_symbol(I, K_value, class_s);
				Produce__up(I);
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, PRINT_BIP);
					Produce__down(I);
						Produce__val_text(I, pn);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
		}
	}
	Synoptic__end_function(I, step, iname);

}
#line 17 "inter/pipeline-module/Chapter 5/Kinds.w"
;
	
{
#line 300 "inter/pipeline-module/Chapter 5/Kinds.w"
	inter_name *iname = HierarchyLocations__iname(I, SHOWMEKINDDETAILS_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *which_s = Synoptic__local(I, TL_IS_7206, NULL);
	inter_symbol *na_s = Synoptic__local(I, TL_IS_7207, NULL);
	inter_symbol *t_0_s = Synoptic__local(I, TL_IS_7208, NULL);
	for (int i=0; i<InterNodeList__array_len(inv->kind_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->kind_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7209)) {
			inter_symbol *showme_s = Metadata__optional_symbol(pack, TL_IS_7210);
			if (showme_s) {
				Produce__inv_primitive(I, STORE_BIP);
				Produce__down(I);
					Produce__ref_symbol(I, K_value, na_s);
					Produce__inv_call_symbol(I, showme_s);
					Produce__down(I);
						Produce__val_symbol(I, K_value, which_s);
						Produce__val_symbol(I, K_value, na_s);
						Produce__val_symbol(I, K_value, t_0_s);
					Produce__up(I);
				Produce__up(I);
			}
		}
	}
	Produce__inv_primitive(I, RETURN_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, na_s);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 18 "inter/pipeline-module/Chapter 5/Kinds.w"
;
	
{
#line 337 "inter/pipeline-module/Chapter 5/Kinds.w"
	inter_name *iname = HierarchyLocations__iname(I, RUCKSACK_CLASS_HL);
	int found = FALSE;
	for (int i=0; i<InterNodeList__array_len(inv->kind_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->kind_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7211)) {
			inter_symbol *value_s = Metadata__required_symbol(pack, TL_IS_7212);
			Produce__symbol_constant(I, iname, K_value, value_s);
			found = TRUE;
			break;
		}
	}
	if (found == FALSE) Produce__numeric_constant(I, iname, K_value, 0);

}
#line 19 "inter/pipeline-module/Chapter 5/Kinds.w"
;
	
{
#line 359 "inter/pipeline-module/Chapter 5/Kinds.w"
	linked_list *L = NEW_LINKED_LIST(inter_symbol);
	for (int i=0; i<InterNodeList__array_len(inv->kind_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->kind_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7213)) {
			inter_symbol *kind_name = Metadata__required_symbol(pack, TL_IS_7214);
			ADD_TO_LINKED_LIST(kind_name, inter_symbol, L);
		}
	}

	linked_list *ordered_L = NEW_LINKED_LIST(inter_symbol);
	CodeGen__sort_symbol_list(ordered_L, L, CodeGen__in_source_md_order);
	int i = 1;
	inter_symbol *kind_name;
	LOOP_OVER_LINKED_LIST(kind_name, inter_symbol, ordered_L)
		SymbolAnnotation__set_i(kind_name, OBJECT_KIND_COUNTER_IANN, (inter_ti) i++);

	inter_name *iname = HierarchyLocations__iname(I, KINDHIERARCHY_HL);
	Synoptic__begin_array(I, step, iname);
	if (LinkedLists__len(L) > 0) {
		Synoptic__symbol_entry(RunningPipelines__get_symbol(step, object_kind_RPSYM));
		Synoptic__numeric_entry(0);
		inter_symbol *kind_name;
		LOOP_OVER_LINKED_LIST(kind_name, inter_symbol, ordered_L) {
			Synoptic__symbol_entry(kind_name);
			inter_symbol *super_name = TypenameInstruction__super(kind_name);
			if ((super_name) &&
				(super_name != RunningPipelines__get_symbol(step, object_kind_RPSYM))) {
				Synoptic__numeric_entry(SynopticKinds__kind_of_object_count(step, super_name));
			} else {
				Synoptic__numeric_entry(0);
			}
		}
	} else {
		Synoptic__numeric_entry(0);
		Synoptic__numeric_entry(0);
	}
	Synoptic__end_array(I);

}
#line 20 "inter/pipeline-module/Chapter 5/Kinds.w"
;
}

#line 401 "inter/pipeline-module/Chapter 5/Kinds.w"
inter_ti SynopticKinds__kind_of_object_count(pipeline_step *step, inter_symbol *kind_name) {
	if ((kind_name == NULL) ||
		(kind_name == RunningPipelines__get_symbol(step, object_kind_RPSYM))) return 0;
	int N = SymbolAnnotation__get_i(kind_name, OBJECT_KIND_COUNTER_IANN);
	if (N >= 0) return (inter_ti) N;
	return 0;
}

#line 9 "inter/pipeline-module/Chapter 5/Properties.w"
void SynopticProperties__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->property_nodes) > 0) 
{
#line 19 "inter/pipeline-module/Chapter 5/Properties.w"
	InterNodeList__array_sort(inv->property_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->property_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->property_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7215);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i));
	}

}
#line 10 "inter/pipeline-module/Chapter 5/Properties.w"
;
	
{
#line 27 "inter/pipeline-module/Chapter 5/Properties.w"
	inter_name *iname = HierarchyLocations__iname(I, CCOUNT_PROPERTY_HL);
	Produce__numeric_constant(I, iname, K_value, (inter_ti) (InterNodeList__array_len(inv->property_nodes)));

}
#line 11 "inter/pipeline-module/Chapter 5/Properties.w"
;
}

#line 9 "inter/pipeline-module/Chapter 5/Relations.w"
void SynopticRelations__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->relation_nodes) > 0) 
{
#line 22 "inter/pipeline-module/Chapter 5/Relations.w"
	InterNodeList__array_sort(inv->relation_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->relation_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->relation_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7216);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i));
	}

}
#line 10 "inter/pipeline-module/Chapter 5/Relations.w"
;
	
{
#line 30 "inter/pipeline-module/Chapter 5/Relations.w"
	inter_name *iname = HierarchyLocations__iname(I, CCOUNT_BINARY_PREDICATE_HL);
	Produce__numeric_constant(I, iname, K_value, (inter_ti) (InterNodeList__array_len(inv->relation_nodes)));

}
#line 11 "inter/pipeline-module/Chapter 5/Relations.w"
;
	
{
#line 34 "inter/pipeline-module/Chapter 5/Relations.w"
	inter_name *iname = HierarchyLocations__iname(I, CREATEDYNAMICRELATIONS_HL);
	Synoptic__begin_function(I, iname);
	for (int i=0; i<InterNodeList__array_len(inv->relation_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->relation_nodes->list[i].node);
		inter_symbol *creator_s = Metadata__optional_symbol(pack, TL_IS_7217);
		if (creator_s) Produce__inv_call_symbol(I, creator_s);
	}
	Synoptic__end_function(I, step, iname);

}
#line 12 "inter/pipeline-module/Chapter 5/Relations.w"
;
	
{
#line 44 "inter/pipeline-module/Chapter 5/Relations.w"
	inter_name *iname = HierarchyLocations__iname(I, ITERATERELATIONS_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *callback_s = Synoptic__local(I, TL_IS_7218, NULL);
	for (int i=0; i<InterNodeList__array_len(inv->relation_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->relation_nodes->list[i].node);
		inter_symbol *rel_s = Metadata__optional_symbol(pack, TL_IS_7219);
		if (rel_s) {
			Produce__inv_primitive(I, INDIRECT1V_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, callback_s);
				Produce__val_symbol(I, K_value, rel_s);
			Produce__up(I);
		}
	}
	Synoptic__end_function(I, step, iname);

}
#line 13 "inter/pipeline-module/Chapter 5/Relations.w"
;
	
{
#line 61 "inter/pipeline-module/Chapter 5/Relations.w"
	inter_name *iname = HierarchyLocations__iname(I, RPROPERTY_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *obj_s = Synoptic__local(I, TL_IS_7220, NULL);
	inter_symbol *cl_s = Synoptic__local(I, TL_IS_7221, NULL);
	inter_symbol *pr_s = Synoptic__local(I, TL_IS_7222, NULL);
	Produce__inv_primitive(I, IF_BIP);
	Produce__down(I);
		Produce__inv_primitive(I, OFCLASS_BIP);
		Produce__down(I);
			Produce__val_symbol(I, K_value, obj_s);
			Produce__val_symbol(I, K_value, cl_s);
		Produce__up(I);
		Produce__code(I);
		Produce__down(I);
			Produce__inv_primitive(I, RETURN_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, PROPERTYVALUE_BIP);
				Produce__down(I);
					inter_symbol *OBJECT_TY_s =
						IdentifierFinders__find(I, TL_IS_7223,
							IdentifierFinders__common_names_only());
					Produce__val_symbol(I, K_value, OBJECT_TY_s);
					Produce__val_symbol(I, K_value, obj_s);
					Produce__val_symbol(I, K_value, pr_s);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	Produce__up(I);
	Produce__inv_primitive(I, RETURN_BIP);
	Produce__down(I);
		Produce__val(I, K_value, InterValuePairs__number(0));
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 14 "inter/pipeline-module/Chapter 5/Relations.w"
;
}

#line 9 "inter/pipeline-module/Chapter 5/Tables.w"
void SynopticTables__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->table_nodes) > 0) 
{
#line 43 "inter/pipeline-module/Chapter 5/Tables.w"
	InterNodeList__array_sort(inv->table_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->table_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->table_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7226);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i+1));
	}

}
#line 10 "inter/pipeline-module/Chapter 5/Tables.w"
;
	if (InterNodeList__array_len(inv->table_column_nodes) > 0) 
{
#line 57 "inter/pipeline-module/Chapter 5/Tables.w"
	InterNodeList__array_sort(inv->table_column_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->table_column_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->table_column_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7227);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i+100));
	}

}
#line 11 "inter/pipeline-module/Chapter 5/Tables.w"
;
	if (InterNodeList__array_len(inv->table_column_usage_nodes) > 0) {
		InterNodeList__array_sort(inv->table_column_usage_nodes, MakeSynopticModuleStage__module_order);
		for (int i=0; i<InterNodeList__array_len(inv->table_column_usage_nodes); i++) {
			inter_package *pack = PackageInstruction__at_this_head(inv->table_column_usage_nodes->list[i].node);
			inter_tree_node *ID = Synoptic__get_definition(pack, TL_IS_7224);
			inter_symbol *id_s = NULL;
			inter_pair id_val = ConstantInstruction__constant(ID);
			if (InterValuePairs__is_symbolic(id_val))
				id_s = InterValuePairs__to_symbol_at(id_val, ID);
			if (id_s == NULL) internal_error("column_identity not a symbol");
			ID = InterSymbol__definition(id_s);
			inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7225);
			inter_ti D_bits =
				InterValuePairs__to_number(ConstantInstruction__constant(D));
			inter_ti ID_bits =
				InterValuePairs__to_number(ConstantInstruction__constant(ID));
			ConstantInstruction__set_constant(D, InterValuePairs__number(D_bits + ID_bits));
		}
	}
	
{
#line 65 "inter/pipeline-module/Chapter 5/Tables.w"
	inter_name *iname = HierarchyLocations__iname(I, TABLEOFTABLES_HL);
	Synoptic__begin_array(I, step, iname);
	Synoptic__symbol_entry(InterNames__to_symbol(
		HierarchyLocations__iname(I, THEEMPTYTABLE_HL)));
	for (int i=0; i<InterNodeList__array_len(inv->table_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->table_nodes->list[i].node);
		inter_symbol *value_s = Metadata__required_symbol(pack, TL_IS_7228);
		Synoptic__symbol_entry(value_s);
	}
	Synoptic__numeric_entry(0);
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 31 "inter/pipeline-module/Chapter 5/Tables.w"
;
	
{
#line 79 "inter/pipeline-module/Chapter 5/Tables.w"
	inter_name *iname = HierarchyLocations__iname(I, PRINT_TABLE_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *T_s = Synoptic__local(I, TL_IS_7229, NULL);
	Produce__inv_primitive(I, SWITCH_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, T_s);
		Produce__code(I);
		Produce__down(I);
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val_iname(I, K_value,
					HierarchyLocations__iname(I, THEEMPTYTABLE_HL));
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, PRINT_BIP);
					Produce__down(I);
						Produce__val_text(I, TL_IS_7230);
					Produce__up(I);
					Produce__rtrue(I);
				Produce__up(I);
			Produce__up(I);

		for (int i=0; i<InterNodeList__array_len(inv->table_nodes); i++) {
			inter_package *pack = PackageInstruction__at_this_head(inv->table_nodes->list[i].node);
			inter_symbol *value_s = Metadata__required_symbol(pack, TL_IS_7231);
			text_stream *printed_name = Metadata__required_textual(pack, TL_IS_7232);
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, value_s);
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, PRINT_BIP);
					Produce__down(I);
						Produce__val_text(I, printed_name);
					Produce__up(I);
					Produce__rtrue(I);
				Produce__up(I);
			Produce__up(I);
		}

			Produce__inv_primitive(I, DEFAULT_BIP);
			Produce__down(I);
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, PRINT_BIP);
					Produce__down(I);
						Produce__val_text(I, TL_IS_7233);
					Produce__up(I);
					Produce__rtrue(I);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 32 "inter/pipeline-module/Chapter 5/Tables.w"
;
	
{
#line 135 "inter/pipeline-module/Chapter 5/Tables.w"
	inter_name *iname = HierarchyLocations__iname(I, TC_KOV_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *tc_s = Synoptic__local(I, TL_IS_7234, NULL);
	inter_symbol *unk_s = Synoptic__local(I, TL_IS_7235, NULL);
	Produce__inv_primitive(I, SWITCH_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, tc_s);
		Produce__code(I);
		Produce__down(I);

	for (int i=0; i<InterNodeList__array_len(inv->table_column_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->table_column_nodes->list[i].node);
		inter_symbol *tc_kind = Metadata__required_symbol(pack, TL_IS_7236);
		Produce__inv_primitive(I, CASE_BIP);
		Produce__down(I);
			Produce__val(I, K_value, InterValuePairs__number((inter_ti) (i + 100)));
			Produce__code(I);
			Produce__down(I);
				Produce__inv_primitive(I, RETURN_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, tc_kind);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	}

		Produce__up(I);
	Produce__up(I);
	Produce__inv_primitive(I, RETURN_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, unk_s);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 33 "inter/pipeline-module/Chapter 5/Tables.w"
;
	
{
#line 171 "inter/pipeline-module/Chapter 5/Tables.w"
	inter_name *iname = HierarchyLocations__iname(I, TB_BLANKS_HL);
	Synoptic__begin_byte_array(I, step, iname);
	inter_ti hwm = 0;
	for (int i=0; i<InterNodeList__array_len(inv->table_column_usage_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->table_column_usage_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_optional_definition(pack, TL_IS_7237);
		if (D) {
			ConstantInstruction__set_constant(D, InterValuePairs__number(hwm));
			inter_tree_node *B = Synoptic__get_definition(pack, TL_IS_7238);
			for (int i=0; i<ConstantInstruction__list_len(B); i++) {
				Synoptic__numeric_entry(
					InterValuePairs__to_number(ConstantInstruction__list_entry(B, i)));
				hwm++;
			}
		}
	}
	Synoptic__numeric_entry(0);
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 34 "inter/pipeline-module/Chapter 5/Tables.w"
;
	
{
#line 193 "inter/pipeline-module/Chapter 5/Tables.w"
	inter_name *iname = HierarchyLocations__iname(I, RANKING_TABLE_HL);
	int found = FALSE;
	for (int i=0; i<InterNodeList__array_len(inv->table_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->table_nodes->list[i].node);
		if (Metadata__read_optional_numeric(pack, TL_IS_7239)) {
			inter_symbol *value_s = Metadata__required_symbol(pack, TL_IS_7240);
			Produce__symbol_constant(I, iname, K_value, value_s);
			found = TRUE;
			break;
		}
	}
	if (found == FALSE) Produce__numeric_constant(I, iname, K_value, 0);

}
#line 35 "inter/pipeline-module/Chapter 5/Tables.w"
;
}

#line 13 "inter/pipeline-module/Chapter 5/Chronology.w"
void SynopticChronology__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->action_history_condition_nodes) > 0) 
{
#line 30 "inter/pipeline-module/Chapter 5/Chronology.w"
	InterNodeList__array_sort(inv->action_history_condition_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->action_history_condition_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->action_history_condition_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7241);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i));
	}

}
#line 14 "inter/pipeline-module/Chapter 5/Chronology.w"
;
	if (InterNodeList__array_len(inv->past_tense_condition_nodes) > 0) 
{
#line 42 "inter/pipeline-module/Chapter 5/Chronology.w"
	InterNodeList__array_sort(inv->past_tense_condition_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->past_tense_condition_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->past_tense_condition_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7242);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i));
	}

}
#line 15 "inter/pipeline-module/Chapter 5/Chronology.w"
;

	
{
#line 51 "inter/pipeline-module/Chapter 5/Chronology.w"
	inter_name *iname = HierarchyLocations__iname(I, NO_PAST_TENSE_CONDS_HL);
	Produce__numeric_constant(I, iname, K_value,
		(inter_ti) InterNodeList__array_len(inv->past_tense_condition_nodes));

}
#line 17 "inter/pipeline-module/Chapter 5/Chronology.w"
;
	
{
#line 56 "inter/pipeline-module/Chapter 5/Chronology.w"
	inter_name *iname = HierarchyLocations__iname(I, NO_PAST_TENSE_ACTIONS_HL);
	Produce__numeric_constant(I, iname, K_value,
		(inter_ti) InterNodeList__array_len(inv->action_history_condition_nodes));

}
#line 18 "inter/pipeline-module/Chapter 5/Chronology.w"
;

	
{
#line 61 "inter/pipeline-module/Chapter 5/Chronology.w"
	inter_name *iname = HierarchyLocations__iname(I, TIMEDEVENTSTABLE_HL);
	Synoptic__begin_bounded_array(I, step, iname);
	int when_count = 0;
	for (int i=0; i<InterNodeList__array_len(inv->rule_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->rule_nodes->list[i].node);
		if (Metadata__exists(pack, TL_IS_7243)) {
			inter_symbol *rule_s = Metadata__required_symbol(pack, TL_IS_7244);
			if (Metadata__exists(pack, TL_IS_7245)) {
				Synoptic__symbol_entry(rule_s);
			} else when_count++;
		}
	}
	for (int i=0; i<when_count+1; i++) {
		Synoptic__numeric_entry(0);
		Synoptic__numeric_entry(0);
	}
	Synoptic__end_array(I);

}
#line 20 "inter/pipeline-module/Chapter 5/Chronology.w"
;
	
{
#line 80 "inter/pipeline-module/Chapter 5/Chronology.w"
	inter_name *iname = HierarchyLocations__iname(I, TIMEDEVENTTIMESTABLE_HL);
	Synoptic__begin_bounded_array(I, step, iname);
	int when_count = 0;
	for (int i=0; i<InterNodeList__array_len(inv->rule_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->rule_nodes->list[i].node);
		if (Metadata__exists(pack, TL_IS_7246)) {
			if (Metadata__exists(pack, TL_IS_7247)) {
				inter_ti t = Metadata__read_optional_numeric(pack, TL_IS_7248);
				Synoptic__numeric_entry(t);
			} else when_count++;
		}
	}
	for (int i=0; i<when_count+1; i++) {
		Synoptic__numeric_entry(0);
		Synoptic__numeric_entry(0);
	}
	Synoptic__end_array(I);

}
#line 21 "inter/pipeline-module/Chapter 5/Chronology.w"
;

	
{
#line 100 "inter/pipeline-module/Chapter 5/Chronology.w"
	inter_name *iname = HierarchyLocations__iname(I, PASTACTIONSI6ROUTINES_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->action_history_condition_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->action_history_condition_nodes->list[i].node);
		inter_symbol *fn_s = Metadata__required_symbol(pack, TL_IS_7249);
		if (fn_s == NULL) internal_error("no pap_fn");
		Synoptic__symbol_entry(fn_s);
	}
	Synoptic__numeric_entry(0);
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 23 "inter/pipeline-module/Chapter 5/Chronology.w"
;
	
{
#line 114 "inter/pipeline-module/Chapter 5/Chronology.w"
	inter_name *iname = HierarchyLocations__iname(I, TESTSINGLEPASTSTATE_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *past_flag_s = Synoptic__local(I, TL_IS_7250, NULL);
	inter_symbol *pt_s = Synoptic__local(I, TL_IS_7251, NULL);
	inter_symbol *turn_end_s = Synoptic__local(I, TL_IS_7252, NULL);
	inter_symbol *wanted_s = Synoptic__local(I, TL_IS_7253, NULL);
	inter_symbol *old_s = Synoptic__local(I, TL_IS_7254, NULL);
	inter_symbol *new_s = Synoptic__local(I, TL_IS_7255, NULL);
	inter_symbol *trips_s = Synoptic__local(I, TL_IS_7256, NULL);
	inter_symbol *consecutives_s = Synoptic__local(I, TL_IS_7257, NULL);

	if (InterNodeList__array_len(inv->past_tense_condition_nodes) > 0) {
		inter_symbol *prcr_s =
			InterNames__to_symbol(HierarchyLocations__iname(I, PRESENT_CHRONOLOGICAL_RECORD_HL));
		inter_symbol *pacr_s =
			InterNames__to_symbol(HierarchyLocations__iname(I, PAST_CHRONOLOGICAL_RECORD_HL));

		Produce__inv_primitive(I, IFELSE_BIP);
		Produce__down(I);
			Produce__val_symbol(I, K_value, past_flag_s);
			Produce__code(I);
			Produce__down(I);
				
{
#line 153 "inter/pipeline-module/Chapter 5/Chronology.w"
	Produce__inv_primitive(I, STORE_BIP);
	Produce__down(I);
		Produce__ref_symbol(I, K_value, new_s);
		Produce__inv_primitive(I, BITWISEAND_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, LOOKUP_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, pacr_s);
				Produce__val_symbol(I, K_value, pt_s);
			Produce__up(I);
			Produce__val(I, K_value, InterValuePairs__number(1));
		Produce__up(I);
	Produce__up(I);
	Produce__inv_primitive(I, STORE_BIP);
	Produce__down(I);
		Produce__ref_symbol(I, K_value, trips_s);
		Produce__inv_primitive(I, DIVIDE_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, BITWISEAND_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, LOOKUP_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, pacr_s);
					Produce__val_symbol(I, K_value, pt_s);
				Produce__up(I);
				Produce__val(I, K_value, InterValuePairs__number(0xFE));
			Produce__up(I);
			Produce__val(I, K_value, InterValuePairs__number(2));
		Produce__up(I);
	Produce__up(I);
	Produce__inv_primitive(I, STORE_BIP);
	Produce__down(I);
		Produce__ref_symbol(I, K_value, consecutives_s);
		Produce__inv_primitive(I, DIVIDE_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, BITWISEAND_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, LOOKUP_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, pacr_s);
					Produce__val_symbol(I, K_value, pt_s);
				Produce__up(I);
				Produce__val(I, K_value, InterValuePairs__number(0xFF00));
			Produce__up(I);
			Produce__val(I, K_value, InterValuePairs__number(0x100));
		Produce__up(I);
	Produce__up(I);

}
#line 136 "inter/pipeline-module/Chapter 5/Chronology.w"
;
			Produce__up(I);
			Produce__code(I);
			Produce__down(I);
				
{
#line 202 "inter/pipeline-module/Chapter 5/Chronology.w"
	Produce__inv_primitive(I, STORE_BIP);
	Produce__down(I);
		Produce__ref_symbol(I, K_value, old_s);
		Produce__inv_primitive(I, BITWISEAND_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, LOOKUP_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, prcr_s);
				Produce__val_symbol(I, K_value, pt_s);
			Produce__up(I);
			Produce__val(I, K_value, InterValuePairs__number(1));
		Produce__up(I);
	Produce__up(I);
	Produce__inv_primitive(I, STORE_BIP);
	Produce__down(I);
		Produce__ref_symbol(I, K_value, trips_s);
		Produce__inv_primitive(I, DIVIDE_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, BITWISEAND_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, LOOKUP_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, prcr_s);
					Produce__val_symbol(I, K_value, pt_s);
				Produce__up(I);
				Produce__val(I, K_value, InterValuePairs__number(0xFE));
			Produce__up(I);
			Produce__val(I, K_value, InterValuePairs__number(2));
		Produce__up(I);
	Produce__up(I);
	Produce__inv_primitive(I, STORE_BIP);
	Produce__down(I);
		Produce__ref_symbol(I, K_value, consecutives_s);
		Produce__inv_primitive(I, DIVIDE_BIP);
		Produce__down(I);
			Produce__inv_primitive(I, BITWISEAND_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, LOOKUP_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, prcr_s);
					Produce__val_symbol(I, K_value, pt_s);
				Produce__up(I);
				Produce__val(I, K_value, InterValuePairs__number(0xFF00));
			Produce__up(I);
			Produce__val(I, K_value, InterValuePairs__number(0x100));
		Produce__up(I);
	Produce__up(I);

}
#line 140 "inter/pipeline-module/Chapter 5/Chronology.w"
;
				
{
#line 281 "inter/pipeline-module/Chapter 5/Chronology.w"
	Produce__inv_primitive(I, SWITCH_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, pt_s);
		Produce__code(I);
		Produce__down(I);
			for (int i=0; i<InterNodeList__array_len(inv->past_tense_condition_nodes); i++) {
				inter_package *pack =
					PackageInstruction__at_this_head(inv->past_tense_condition_nodes->list[i].node);
				inter_symbol *fn_s = Metadata__required_symbol(pack, TL_IS_7258);
				if (fn_s == NULL) internal_error("no pcon_fn");
				Produce__inv_primitive(I, CASE_BIP);
				Produce__down(I);
					Produce__val(I, K_value, InterValuePairs__number((inter_ti) i));
					Produce__code(I);
					Produce__down(I);
						Produce__inv_primitive(I, STORE_BIP);
						Produce__down(I);
							Produce__ref_symbol(I, K_value, new_s);
							Produce__inv_call_symbol(I, fn_s);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			}
			Produce__inv_primitive(I, DEFAULT_BIP);
			Produce__down(I);
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, PRINT_BIP);
					Produce__down(I);
						Produce__val_text(I, TL_IS_7259);
					Produce__up(I);
					Produce__inv_primitive(I, STORE_BIP);
					Produce__down(I);
						Produce__ref_symbol(I, K_value, new_s);
						Produce__val(I, K_value, InterValuePairs__number(0));
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	Produce__up(I);

	Produce__inv_primitive(I, IFELSE_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, new_s);
		Produce__code(I);
		Produce__down(I);
			Produce__inv_primitive(I, IF_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, EQ_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, old_s);
					Produce__val(I, K_value, InterValuePairs__number(0));
				Produce__up(I);
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, POSTINCREMENT_BIP);
					Produce__down(I);
						Produce__ref_symbol(I, K_value, trips_s);
					Produce__up(I);
					Produce__inv_primitive(I, IF_BIP);
					Produce__down(I);
						Produce__inv_primitive(I, GT_BIP);
						Produce__down(I);
							Produce__val_symbol(I, K_value, trips_s);
							Produce__val(I, K_value, InterValuePairs__number(127));
						Produce__up(I);
						Produce__code(I);
						Produce__down(I);
							Produce__inv_primitive(I, STORE_BIP);
							Produce__down(I);
								Produce__ref_symbol(I, K_value, trips_s);
								Produce__val(I, K_value, InterValuePairs__number(127));
							Produce__up(I);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);

			Produce__inv_primitive(I, IF_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, turn_end_s);
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, POSTINCREMENT_BIP);
					Produce__down(I);
						Produce__ref_symbol(I, K_value, consecutives_s);
					Produce__up(I);
					Produce__inv_primitive(I, IF_BIP);
					Produce__down(I);
						Produce__inv_primitive(I, GT_BIP);
						Produce__down(I);
							Produce__val_symbol(I, K_value, consecutives_s);
							Produce__val(I, K_value, InterValuePairs__number(127));
						Produce__up(I);
						Produce__code(I);
						Produce__down(I);
							Produce__inv_primitive(I, STORE_BIP);
							Produce__down(I);
								Produce__ref_symbol(I, K_value, consecutives_s);
								Produce__val(I, K_value, InterValuePairs__number(127));
							Produce__up(I);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);

		Produce__up(I);
		Produce__code(I);
		Produce__down(I);
			Produce__inv_primitive(I, STORE_BIP);
			Produce__down(I);
				Produce__ref_symbol(I, K_value, consecutives_s);
				Produce__val(I, K_value, InterValuePairs__number(0));
			Produce__up(I);
		Produce__up(I);
	Produce__up(I);

}
#line 141 "inter/pipeline-module/Chapter 5/Chronology.w"
;
				
{
#line 251 "inter/pipeline-module/Chapter 5/Chronology.w"
	Produce__inv_primitive(I, STORE_BIP);
	Produce__down(I);
		Produce__reference(I);
		Produce__down(I);
			Produce__inv_primitive(I, LOOKUP_BIP);
			Produce__down(I);
				Produce__val_symbol(I, K_value, prcr_s);
				Produce__val_symbol(I, K_value, pt_s);
			Produce__up(I);
		Produce__up(I);
		Produce__inv_primitive(I, PLUS_BIP);
		Produce__down(I);
			Produce__val_symbol(I, K_value, new_s);
			Produce__inv_primitive(I, PLUS_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, TIMES_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, trips_s);
					Produce__val(I, K_value, InterValuePairs__number(0x02));
				Produce__up(I);
				Produce__inv_primitive(I, TIMES_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, consecutives_s);
					Produce__val(I, K_value, InterValuePairs__number(0x100));
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	Produce__up(I);

}
#line 142 "inter/pipeline-module/Chapter 5/Chronology.w"
;
			Produce__up(I);
		Produce__up(I);
		
{
#line 399 "inter/pipeline-module/Chapter 5/Chronology.w"
	Produce__inv_primitive(I, SWITCH_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, wanted_s);
		Produce__code(I);
		Produce__down(I);
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val(I, K_value, InterValuePairs__number(0));
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, IF_BIP);
					Produce__down(I);
						Produce__val_symbol(I, K_value, new_s);
						Produce__code(I);
						Produce__down(I);
							Produce__inv_primitive(I, RETURN_BIP);
							Produce__down(I);
								Produce__val_symbol(I, K_value, new_s);
							Produce__up(I);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val(I, K_value, InterValuePairs__number(1));
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, IF_BIP);
					Produce__down(I);
						Produce__val_symbol(I, K_value, new_s);
						Produce__code(I);
						Produce__down(I);
							Produce__inv_primitive(I, RETURN_BIP);
							Produce__down(I);
								Produce__val_symbol(I, K_value, trips_s);
							Produce__up(I);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val(I, K_value, InterValuePairs__number(2));
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, IF_BIP);
					Produce__down(I);
						Produce__val_symbol(I, K_value, new_s);
						Produce__code(I);
						Produce__down(I);
							Produce__inv_primitive(I, RETURN_BIP);
							Produce__down(I);
								Produce__inv_primitive(I, PLUS_BIP); 
								Produce__down(I);
									Produce__val_symbol(I, K_value, consecutives_s);
									Produce__val(I, K_value, InterValuePairs__number(1));
								Produce__up(I);
							Produce__up(I);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val(I, K_value, InterValuePairs__number(4));
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, RETURN_BIP);
					Produce__down(I);
						Produce__val_symbol(I, K_value, new_s);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val(I, K_value, InterValuePairs__number(5));
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, RETURN_BIP);
					Produce__down(I);
						Produce__val_symbol(I, K_value, trips_s);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
			Produce__inv_primitive(I, CASE_BIP);
			Produce__down(I);
				Produce__val(I, K_value, InterValuePairs__number(6));
				Produce__code(I);
				Produce__down(I);
					Produce__inv_primitive(I, RETURN_BIP);
					Produce__down(I);
						Produce__val_symbol(I, K_value, consecutives_s);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	Produce__up(I);

	Produce__inv_primitive(I, RETURN_BIP);
	Produce__down(I);
		Produce__val(I, K_value, InterValuePairs__number(0));
	Produce__up(I);

}
#line 145 "inter/pipeline-module/Chapter 5/Chronology.w"
;
	} else {
		Produce__rfalse(I);
	}

	Synoptic__end_function(I, step, iname);

}
#line 24 "inter/pipeline-module/Chapter 5/Chronology.w"
;
}

#line 11 "inter/pipeline-module/Chapter 5/Scenes.w"
void SynopticScenes__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->scene_nodes) > 0)
		InterNodeList__array_sort(inv->scene_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 19 "inter/pipeline-module/Chapter 5/Scenes.w"
	inter_name *iname = HierarchyLocations__iname(I, SHOWSCENESTATUS_HL);
	Synoptic__begin_function(I, iname);
	for (int i=0; i<InterNodeList__array_len(inv->scene_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->scene_nodes->list[i].node);
		inter_symbol *ssf_s = Metadata__required_symbol(pack, TL_IS_7260);
		Produce__inv_call_symbol(I, ssf_s);
	}
	Synoptic__end_function(I, step, iname);

}
#line 14 "inter/pipeline-module/Chapter 5/Scenes.w"
;
	
{
#line 39 "inter/pipeline-module/Chapter 5/Scenes.w"
	inter_name *iname = HierarchyLocations__iname(I, DETECTSCENECHANGE_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *chs_s = Synoptic__local(I, TL_IS_7261, NULL);
	inter_symbol *Again_l = Produce__reserve_label(I, TL_IS_7262);
	inter_symbol *CScene_l = Produce__reserve_label(I, TL_IS_7263);
	Produce__place_label(I, Again_l);
	for (int i=0; i<InterNodeList__array_len(inv->scene_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->scene_nodes->list[i].node);
		inter_symbol *scf_s = Metadata__required_symbol(pack, TL_IS_7264);
		Produce__inv_primitive(I, IF_BIP);
		Produce__down(I);
			Produce__inv_call_symbol(I, scf_s);
			Produce__code(I);
			Produce__down(I);
				Produce__inv_primitive(I, JUMP_BIP);
				Produce__down(I);
					Produce__lab(I, CScene_l);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	}
	Produce__rfalse(I);

	Produce__place_label(I, CScene_l);

	Produce__inv_primitive(I, IF_BIP);
	Produce__down(I);
		Produce__inv_primitive(I, GT_BIP);
		Produce__down(I);
			Produce__val_symbol(I, K_value, chs_s);
			Produce__val(I, K_value,
				InterValuePairs__number((inter_ti) MAX_SCENE_CHANGE_ITERATION));
		Produce__up(I);
		Produce__code(I);
		Produce__down(I);
			Produce__inv_primitive(I, PRINT_BIP);
			Produce__down(I);
				Produce__val_text(I, TL_IS_7265);
			Produce__up(I);
			Produce__rtrue(I);
		Produce__up(I);
	Produce__up(I);
	Produce__inv_primitive(I, PREINCREMENT_BIP);
	Produce__down(I);
		Produce__ref_symbol(I, K_value, chs_s);
	Produce__up(I);
	Produce__inv_primitive(I, JUMP_BIP);
	Produce__down(I);
		Produce__lab(I, Again_l);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 15 "inter/pipeline-module/Chapter 5/Scenes.w"
;
}

#line 13 "inter/pipeline-module/Chapter 5/Multimedia.w"
void SynopticMultimedia__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->figure_nodes) > 0)
		InterNodeList__array_sort(inv->figure_nodes, MakeSynopticModuleStage__module_order);
	if (InterNodeList__array_len(inv->sound_nodes) > 0)
		InterNodeList__array_sort(inv->sound_nodes, MakeSynopticModuleStage__module_order);
	if (InterNodeList__array_len(inv->file_nodes) > 0)
		InterNodeList__array_sort(inv->file_nodes, MakeSynopticModuleStage__module_order);
	if (InterNodeList__array_len(inv->internal_file_nodes) > 0)
		InterNodeList__array_sort(inv->internal_file_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 31 "inter/pipeline-module/Chapter 5/Multimedia.w"
	inter_name *iname = HierarchyLocations__iname(I, RESOURCEIDSOFFIGURES_HL);
	Synoptic__begin_array(I, step, iname);
	Synoptic__numeric_entry(0);
	for (int i=0; i<InterNodeList__array_len(inv->figure_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->figure_nodes->list[i].node);
		inter_ti id = Metadata__read_numeric(pack, TL_IS_7266);
		Synoptic__numeric_entry(id);
	}
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 22 "inter/pipeline-module/Chapter 5/Multimedia.w"
;
	
{
#line 44 "inter/pipeline-module/Chapter 5/Multimedia.w"
	inter_name *iname = HierarchyLocations__iname(I, RESOURCEIDSOFSOUNDS_HL);
	Synoptic__begin_array(I, step, iname);
	Synoptic__numeric_entry(0);
	for (int i=0; i<InterNodeList__array_len(inv->sound_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->sound_nodes->list[i].node);
		inter_ti id = Metadata__read_numeric(pack, TL_IS_7267);
		Synoptic__numeric_entry(id);
	}
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 23 "inter/pipeline-module/Chapter 5/Multimedia.w"
;
	
{
#line 57 "inter/pipeline-module/Chapter 5/Multimedia.w"
	inter_name *iname = HierarchyLocations__iname(I, NO_EXTERNAL_FILES_HL);
	Produce__numeric_constant(I, iname, K_value, (inter_ti) InterNodeList__array_len(inv->file_nodes));

}
#line 24 "inter/pipeline-module/Chapter 5/Multimedia.w"
;
	
{
#line 61 "inter/pipeline-module/Chapter 5/Multimedia.w"
	inter_name *iname =
		HierarchyLocations__iname(I, TABLEOFEXTERNALFILES_HL);
	Synoptic__begin_array(I, step, iname);
	Synoptic__numeric_entry(0);
	for (int i=0; i<InterNodeList__array_len(inv->file_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->file_nodes->list[i].node);
		inter_symbol *vc_s = Metadata__required_symbol(pack, TL_IS_7268);
		Synoptic__symbol_entry(vc_s);
	}
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 25 "inter/pipeline-module/Chapter 5/Multimedia.w"
;
	
{
#line 74 "inter/pipeline-module/Chapter 5/Multimedia.w"
	inter_name *iname = HierarchyLocations__iname(I, NO_INTERNAL_FILES_HL);
	Produce__numeric_constant(I, iname, K_value, (inter_ti) InterNodeList__array_len(inv->internal_file_nodes));

}
#line 26 "inter/pipeline-module/Chapter 5/Multimedia.w"
;
	
{
#line 78 "inter/pipeline-module/Chapter 5/Multimedia.w"
	inter_name *iname =
		HierarchyLocations__iname(I, TABLEOFINTERNALFILES_HL);
	Synoptic__begin_array(I, step, iname);
	Synoptic__numeric_entry(0);
	for (int i=0; i<InterNodeList__array_len(inv->internal_file_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->internal_file_nodes->list[i].node);
		inter_symbol *vc_s = Metadata__required_symbol(pack, TL_IS_7269);
		Synoptic__symbol_entry(vc_s);
	}
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 27 "inter/pipeline-module/Chapter 5/Multimedia.w"
;
}

#line 9 "inter/pipeline-module/Chapter 5/Use Options.w"
void SynopticUseOptions__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->use_option_nodes) > 0) 
{
#line 22 "inter/pipeline-module/Chapter 5/Use Options.w"
	InterNodeList__array_sort(inv->use_option_nodes, MakeSynopticModuleStage__module_order);
	for (int i=0; i<InterNodeList__array_len(inv->use_option_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->use_option_nodes->list[i].node);
		inter_tree_node *D = Synoptic__get_definition(pack, TL_IS_7270);
		ConstantInstruction__set_constant(D, InterValuePairs__number((inter_ti) i));
	}

}
#line 10 "inter/pipeline-module/Chapter 5/Use Options.w"
;
	
{
#line 31 "inter/pipeline-module/Chapter 5/Use Options.w"
	inter_name *iname = HierarchyLocations__iname(I, NO_USE_OPTIONS_HL);
	Produce__numeric_constant(I, iname, K_value,
		(inter_ti) (InterNodeList__array_len(inv->use_option_nodes)));

}
#line 11 "inter/pipeline-module/Chapter 5/Use Options.w"
;
	
{
#line 41 "inter/pipeline-module/Chapter 5/Use Options.w"
	inter_name *iname = HierarchyLocations__iname(I, TESTUSEOPTION_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *UO_s = Synoptic__local(I, TL_IS_7271, NULL);
	for (int i=0; i<InterNodeList__array_len(inv->use_option_nodes); i++) {
		inter_package *pack =
			PackageInstruction__at_this_head(inv->use_option_nodes->list[i].node);
		inter_ti set = Metadata__read_numeric(pack, TL_IS_7272);
		if (set) {
			Produce__inv_primitive(I, IF_BIP);
			Produce__down(I);
				Produce__inv_primitive(I, EQ_BIP);
				Produce__down(I);
					Produce__val_symbol(I, K_value, UO_s);
					Produce__val(I, K_value, InterValuePairs__number((inter_ti) i));
				Produce__up(I);
				Produce__code(I);
				Produce__down(I);
					Produce__rtrue(I);
				Produce__up(I);
			Produce__up(I);
		}
	}
	Produce__rfalse(I);
	Synoptic__end_function(I, step, iname);

}
#line 12 "inter/pipeline-module/Chapter 5/Use Options.w"
;
	
{
#line 67 "inter/pipeline-module/Chapter 5/Use Options.w"
	inter_name *iname = HierarchyLocations__iname(I, PRINT_USE_OPTION_HL);
	Synoptic__begin_function(I, iname);
	inter_symbol *UO_s = Synoptic__local(I, TL_IS_7273, NULL);
	Produce__inv_primitive(I, SWITCH_BIP);
	Produce__down(I);
		Produce__val_symbol(I, K_value, UO_s);
		Produce__code(I);
		Produce__down(I);
			for (int i=0; i<InterNodeList__array_len(inv->use_option_nodes); i++) {
				inter_package *pack =
					PackageInstruction__at_this_head(inv->use_option_nodes->list[i].node);
				text_stream *printed_name = Metadata__required_textual(pack, TL_IS_7274);
				Produce__inv_primitive(I, CASE_BIP);
				Produce__down(I);
					Produce__val(I, K_value, InterValuePairs__number((inter_ti) i));
					Produce__code(I);
					Produce__down(I);
						Produce__inv_primitive(I, PRINT_BIP);
						Produce__down(I);
							Produce__val_text(I, printed_name);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			}
		Produce__up(I);
	Produce__up(I);
	Synoptic__end_function(I, step, iname);

}
#line 13 "inter/pipeline-module/Chapter 5/Use Options.w"
;
	
{
#line 96 "inter/pipeline-module/Chapter 5/Use Options.w"
	inter_name *iname = HierarchyLocations__iname(I, USE_OPTION_VALUES_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->use_option_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->use_option_nodes->list[i].node);
		inter_ti cv = Metadata__read_numeric(pack, TL_IS_7275);
		Synoptic__numeric_entry(cv);
	}
	Synoptic__numeric_entry(0);
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 14 "inter/pipeline-module/Chapter 5/Use Options.w"
;
}

#line 9 "inter/pipeline-module/Chapter 5/Verbs.w"
void SynopticVerbs__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->verb_form_nodes) > 0)
		InterNodeList__array_sort(inv->verb_form_nodes, SynopticVerbs__form_order);
	
{
#line 42 "inter/pipeline-module/Chapter 5/Verbs.w"
	inter_name *iname = HierarchyLocations__iname(I, TABLEOFVERBS_HL);
	Synoptic__begin_array(I, step, iname);
	for (int i=0; i<InterNodeList__array_len(inv->verb_form_nodes); i++) {
		inter_package *pack = PackageInstruction__at_this_head(inv->verb_form_nodes->list[i].node);
		inter_symbol *vc_s = Metadata__required_symbol(pack, TL_IS_7280);
		Synoptic__symbol_entry(vc_s);
	}
	Synoptic__numeric_entry(0);
	Synoptic__end_array(I);

}
#line 12 "inter/pipeline-module/Chapter 5/Verbs.w"
;
}

#line 20 "inter/pipeline-module/Chapter 5/Verbs.w"
int SynopticVerbs__form_order(const void *ent1, const void *ent2) {
	ina_entry *E1 = (ina_entry *) ent1;
	ina_entry *E2 = (ina_entry *) ent2;
	if (E1 == E2) return 0;
	inter_tree_node *P1 = E1->node;
	inter_tree_node *P2 = E2->node;
	inter_package *mod1 = MakeSynopticModuleStage__module_containing(P1);
	inter_package *mod2 = MakeSynopticModuleStage__module_containing(P2);
	inter_ti C1 = Metadata__read_optional_numeric(mod1, TL_IS_7276);
	inter_ti C2 = Metadata__read_optional_numeric(mod2, TL_IS_7277);
	int d = ((int) C2) - ((int) C1); 
	if (d != 0) return d;

	inter_ti S1 = Metadata__read_optional_numeric(InterPackage__container(P1), TL_IS_7278);
	inter_ti S2 = Metadata__read_optional_numeric(InterPackage__container(P2), TL_IS_7279);
	d = ((int) S1) - ((int) S2); 
	if (d != 0) return d;

	return E1->sort_key - E2->sort_key; 
}

#line 9 "inter/pipeline-module/Chapter 5/Tests.w"
void SynopticTests__compile(inter_tree *I, pipeline_step *step, tree_inventory *inv) {
	if (InterNodeList__array_len(inv->test_nodes) > 0)
		InterNodeList__array_sort(inv->test_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 19 "inter/pipeline-module/Chapter 5/Tests.w"
	inter_name *iname = HierarchyLocations__iname(I, TESTSCRIPTSUB_HL);
	Synoptic__begin_function(I, iname);
	if (InterNodeList__array_len(inv->test_nodes) == 0) {
		Produce__inv_primitive(I, PRINT_BIP);
		Produce__down(I);
			Produce__val_text(I, TL_IS_7281);
		Produce__up(I);
	} else {
		Produce__inv_primitive(I, SWITCH_BIP);
		Produce__down(I);
			Produce__val_iname(I, K_value, HierarchyLocations__iname(I, SPECIAL_WORD_HL));
			Produce__code(I);
			Produce__down(I);
				for (int i=0; i<InterNodeList__array_len(inv->test_nodes); i++) {
					inter_package *pack = PackageInstruction__at_this_head(inv->test_nodes->list[i].node);
					text_stream *name = Metadata__required_textual(pack, TL_IS_7282);
					inter_ti len = Metadata__read_numeric(pack, TL_IS_7283);
					inter_symbol *text_s = Synoptic__get_symbol(pack, TL_IS_7284);
					inter_symbol *req_s = Synoptic__get_symbol(pack, TL_IS_7285);
					Produce__inv_primitive(I, CASE_BIP);
					Produce__down(I);
						Produce__val_dword(I, name);
						Produce__code(I);
						Produce__down(I);
							Produce__inv_call_iname(I, HierarchyLocations__iname(I, TESTSTART_HL));
							Produce__down(I);
								Produce__val_symbol(I, K_value, text_s);
								Produce__val_symbol(I, K_value, req_s);
								Produce__val(I, K_value, InterValuePairs__number(len));
							Produce__up(I);
						Produce__up(I);
					Produce__up(I);
				}
				Produce__inv_primitive(I, DEFAULT_BIP);
				Produce__down(I);
					Produce__code(I);
					Produce__down(I);
						Produce__inv_primitive(I, PRINT_BIP);
						Produce__down(I);
							Produce__val_text(I, TL_IS_7286);
						Produce__up(I);
						for (int i=0; i<InterNodeList__array_len(inv->test_nodes); i++) {
							inter_package *pack =
								PackageInstruction__at_this_head(inv->test_nodes->list[i].node);
							text_stream *name = Metadata__required_textual(pack, TL_IS_7287);
							TEMPORARY_TEXT(T)
							WRITE_TO(T, "'test %S'\n", name);
							Produce__inv_primitive(I, PRINT_BIP);
							Produce__down(I);
								Produce__val_text(I, T);
							Produce__up(I);
							DISCARD_TEXT(T)
						}
						Produce__inv_primitive(I, PRINT_BIP);
						Produce__down(I);
							Produce__val_text(I, TL_IS_7288);
						Produce__up(I);
					Produce__up(I);
				Produce__up(I);
			Produce__up(I);
		Produce__up(I);
	}
	Synoptic__end_function(I, step, iname);

}
#line 12 "inter/pipeline-module/Chapter 5/Tests.w"
;
}

#line 18 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
void EliminateRedundantMatterStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_7289,
		EliminateRedundantMatterStage__run, NO_STAGE_ARG, FALSE);
}

#line 23 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
int EliminateRedundantMatterStage__run(pipeline_step *step) {
	inter_tree *I = step->ephemera.tree;
	InterTree__traverse(I, EliminateRedundantMatterStage__preserver, step, NULL, PACKAGE_IST);
	InterTree__traverse(I, EliminateRedundantMatterStage__destroyer, step, NULL, PACKAGE_IST);
	return TRUE;
}

#line 41 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
void EliminateRedundantMatterStage__preserver(inter_tree *I, inter_tree_node *P, void *state) {
	pipeline_step *step = (pipeline_step *) state;
	inter_package *pack = PackageInstruction__at_this_head(P);
	inter_symbol *ptype = InterPackage__type(pack);
	if (ptype == RunningPipelines__get_symbol(step, command_ptype_RPSYM))
		EliminateRedundantMatterStage__preserve(pack, step, NULL, TL_IS_7290);
	else if (ptype == RunningPipelines__get_symbol(step, property_ptype_RPSYM)) {
		text_stream *N = InterPackage__name(pack);
		if (Str__eq(N, TL_IS_7291))
			EliminateRedundantMatterStage__preserve(pack, step, NULL, TL_IS_7292);
		if (Str__eq(N, TL_IS_7293))
			EliminateRedundantMatterStage__preserve(pack, step, NULL, TL_IS_7294);
		if (Str__eq(N, TL_IS_7295))
			EliminateRedundantMatterStage__preserve(pack, step, NULL, TL_IS_7296);
		if (Str__eq(N, TL_IS_7297))
			EliminateRedundantMatterStage__preserve(pack, step, NULL, TL_IS_7298);
	}
	else if (ptype == RunningPipelines__get_symbol(step, function_ptype_RPSYM)) {
		text_stream *N = InterPackage__name(pack);
		if (Str__eq(N, TL_IS_7299))
			EliminateRedundantMatterStage__preserve(pack, step, NULL, TL_IS_7300);
		if (Str__eq(N, TL_IS_7301))
			EliminateRedundantMatterStage__preserve(pack, step, NULL, TL_IS_7302);
		if (Str__eq(N, TL_IS_7303))
			EliminateRedundantMatterStage__preserve(pack, step, NULL, TL_IS_7304);
	}
}

#line 72 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
void EliminateRedundantMatterStage__preserve(inter_package *pack, pipeline_step *step,
	inter_package *witness, text_stream *reason) {
	if ((pack->package_flags) & USED_PACKAGE_FLAG) return;
	pack->package_flags |= USED_PACKAGE_FLAG;
	if (witness) {
		LOGIF(ELIMINATION, "Need $6 because of $6 (because %S)\n", pack, witness, reason);
	} else {
		LOGIF(ELIMINATION, "Need $6 (because %S)\n", pack, reason);
	}
	
{
#line 87 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
	inter_package *parent = InterPackage__parent(pack);
	if (parent) EliminateRedundantMatterStage__preserve(parent, step, pack,
		TL_IS_7305);

}
#line 81 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
;
	
{
#line 92 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
	inter_symbols_table *tab = InterPackage__scope(pack);
	LOOP_OVER_SYMBOLS_TABLE(symb, tab) {
		if (Wiring__is_wired(symb)) {
			inter_symbol *E = Wiring__cable_end(symb);
			inter_package *needed = InterSymbol__package(E);
			EliminateRedundantMatterStage__preserve(needed, step, pack,
				TL_IS_7306);
		}
	}

}
#line 82 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
;
	
{
#line 103 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
	text_stream *rationale = NULL;
	inter_symbol *ptype = InterPackage__type(pack);
	if (ptype == RunningPipelines__get_symbol(step, function_ptype_RPSYM))
		rationale = TL_IS_7307;
	if (ptype == RunningPipelines__get_symbol(step, action_ptype_RPSYM))
		rationale = TL_IS_7308;
	if (rationale) {
		inter_tree_node *D = InterPackage__head(pack);
		LOOP_THROUGH_INTER_CHILDREN(C, D)
			if (Inode__is(C, PACKAGE_IST)) {
				inter_package *P = PackageInstruction__at_this_head(C);
				EliminateRedundantMatterStage__preserve(P, step, pack, rationale);
			}
	}

}
#line 83 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
;
}

#line 121 "inter/pipeline-module/Chapter 6/Eliminate Redundant Matter Stage.w"
void EliminateRedundantMatterStage__destroyer(inter_tree *I, inter_tree_node *P, void *state) {
	inter_package *pack = PackageInstruction__at_this_head(P);
	if ((pack) && ((pack->package_flags & USED_PACKAGE_FLAG) == 0)) {
		LOGIF(ELIMINATION, "Striking unused package $6 (type %S)\n",
			pack, InterSymbol__identifier(InterPackage__type(pack)));
		NodePlacement__remove(P);
	}
}

#line 14 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
void EliminateRedundantLabelsStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_7309,
		EliminateRedundantLabelsStage__run, NO_STAGE_ARG, FALSE);
}

#line 19 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
int redundant_labels_removed = 0;
int EliminateRedundantLabelsStage__run(pipeline_step *step) {
	redundant_labels_removed = 0;
	InterTree__traverse(step->ephemera.tree,
		EliminateRedundantLabelsStage__visitor, NULL, NULL, PACKAGE_IST);
	if (redundant_labels_removed > 0)
		LOG("%d redundant label(s) removed\n", redundant_labels_removed);
	return TRUE;
}

#line 29 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
void EliminateRedundantLabelsStage__visitor(inter_tree *I, inter_tree_node *P, void *state) {
	inter_package *pack = PackageInstruction__at_this_head(P);
	if (InterPackage__is_a_function_body(pack))
		
{
#line 36 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
	inter_symbols_table *local_symbols = InterPackage__scope(pack);
	
{
#line 45 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
	LOOP_OVER_SYMBOLS_TABLE(S, local_symbols)
		if (InterSymbol__is_label(S))
			InterSymbol__clear_flag(S, USED_MARK_ISYMF);

}
#line 37 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
;
	
{
#line 50 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
	inter_tree_node *D = InterPackage__head(pack);
	EliminateRedundantLabelsStage__traverse_code_tree(D);

}
#line 38 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
;
	
{
#line 62 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
	LOOP_OVER_SYMBOLS_TABLE(S, local_symbols)
		if (InterSymbol__is_label(S))
			if (InterSymbol__get_flag(S, USED_MARK_ISYMF) == FALSE) {
				InterSymbol__strike_definition(S);
				InterSymbolsTable__remove_symbol(S);
				redundant_labels_removed++;
			}

}
#line 39 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
;

}
#line 32 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
;
}

#line 74 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
void EliminateRedundantLabelsStage__traverse_code_tree(inter_tree_node *P) {
	LOOP_THROUGH_INTER_CHILDREN(F, P) {
		
{
#line 85 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
	if (Inode__is(F, LAB_IST)) {
		inter_symbol *lab = LabInstruction__label_symbol(F);
		InterSymbol__set_flag(lab, USED_MARK_ISYMF);
	}

}
#line 76 "inter/pipeline-module/Chapter 6/Eliminate Redundant Labels Stage.w"
;
		EliminateRedundantLabelsStage__traverse_code_tree(F);
	}
}

#line 32 "inter/pipeline-module/Chapter 6/Eliminate Redundant Operations Stage.w"
void EliminateRedundantOperationsStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_7310,
		EliminateRedundantOperationsStage__run, NO_STAGE_ARG, FALSE);
}

#line 37 "inter/pipeline-module/Chapter 6/Eliminate Redundant Operations Stage.w"
int redundant_operations_removed = 0;
int EliminateRedundantOperationsStage__run(pipeline_step *step) {
	redundant_operations_removed = 0;
	InterTree__traverse(step->ephemera.tree,
		EliminateRedundantOperationsStage__visitor, NULL, NULL, 0);
	if (redundant_operations_removed > 0)
		LOG("%d redundant operation(s) removed\n", redundant_operations_removed);
	return TRUE;
}

#line 47 "inter/pipeline-module/Chapter 6/Eliminate Redundant Operations Stage.w"
void EliminateRedundantOperationsStage__visitor(inter_tree *I, inter_tree_node *P, void *state) {
	if (Inode__is(P, PACKAGE_IST)) {
		inter_package *pack = PackageInstruction__at_this_head(P);
		if (InterPackage__is_a_function_body(pack)) {
			inter_tree_node *D = InterPackage__head(pack);
			EliminateRedundantOperationsStage__traverse_code_tree(D);
		}
	}
}

#line 61 "inter/pipeline-module/Chapter 6/Eliminate Redundant Operations Stage.w"
void EliminateRedundantOperationsStage__traverse_code_tree(inter_tree_node *P) {
	PROTECTED_LOOP_THROUGH_INTER_CHILDREN(F, P) {
		EliminateRedundantOperationsStage__traverse_code_tree(F);
	}
	PROTECTED_LOOP_THROUGH_INTER_CHILDREN(F, P) {
		int iden[2] = { -1, -1 };
		if ((Inode__is(F, INV_IST)) &&
			(InvInstruction__method(F) == PRIMITIVE_INVMETH)) {
			inter_symbol *prim = InvInstruction__primitive(F);
			if (Primitives__to_BIP(P->tree, prim) == OR_BIP)     { iden[1] = 0; }
			if (Primitives__to_BIP(P->tree, prim) == AND_BIP)    { iden[1] = 1; }
			if (Primitives__to_BIP(P->tree, prim) == PLUS_BIP)   { iden[0] = 0; iden[1] = 0; }
			if (Primitives__to_BIP(P->tree, prim) == MINUS_BIP)  { iden[1] = 0; }
			if (Primitives__to_BIP(P->tree, prim) == TIMES_BIP)  { iden[0] = 1; iden[1] = 1; }
			if (Primitives__to_BIP(P->tree, prim) == DIVIDE_BIP) { iden[1] = 1; }
		}
		if ((iden[0] >= 0) || (iden[1] >= 0)) 
{
#line 82 "inter/pipeline-module/Chapter 6/Eliminate Redundant Operations Stage.w"
	inter_tree_node *operands[2];
	operands[0] = InterTree__first_child(F);
	operands[1] = InterTree__second_child(F);
	if ((operands[0]) && (operands[1])) {
		for (int i = 0; i < 2; i++) {
			if ((iden[i] >= 0) && (Inode__is(operands[i], VAL_IST))) {
				inter_pair val = ValInstruction__value(operands[i]);
				if ((InterValuePairs__is_number(val)) &&
					(InterValuePairs__to_number(val) == (inter_ti) iden[i])) {
					redundant_operations_removed++;
					NodePlacement__remove(operands[i]);
					NodePlacement__move_to(operands[1-i], InterBookmark__immediately_after(F));
					NodePlacement__set_levels(operands[1-i], Inode__get_level(F));
					NodePlacement__remove(F);
					break;
				}
			}
		}
	}

}
#line 77 "inter/pipeline-module/Chapter 6/Eliminate Redundant Operations Stage.w"
;
	}
}
