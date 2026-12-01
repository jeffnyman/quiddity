/* Split from upstream/src/inter/inter.c by oracle/split.cs. */
#include "inter.h"

#line 240 "inter/Chapter 1/Main.w"
kind *K_value = NULL;

#line 10 "inter/Chapter 1/Main.w"
pathname *path_to_inter = NULL;

#line 12 "inter/Chapter 1/Main.w"
pathname *kit_to_build = NULL;
pathname *domain_path = NULL;
linked_list *inter_file_list = NULL; 
filename *output_file = NULL;
dictionary *pipeline_vars = NULL;
filename *pipeline_as_file = NULL;
text_stream *pipeline_as_text = NULL;
pathname *internal_path = NULL;
text_stream *output_format = NULL; 
int tracing = FALSE;

#line 23 "inter/Chapter 1/Main.w"
void Main__add_pipeline_variable(text_stream *name, text_stream *value) {
	Str__copy(Dictionaries__create_text(pipeline_vars, name), value);
}
void Main__add_pipeline_variable_from_filename(text_stream *name, filename *F) {
	TEMPORARY_TEXT(fullname)
	WRITE_TO(fullname, "%f", F);
	Main__add_pipeline_variable(name, fullname);
	DISCARD_TEXT(fullname)
}

#line 43 "inter/Chapter 1/Main.w"
int main(int argc, char **argv) {
    
{
#line 56 "inter/Chapter 1/Main.w"
	Foundation__start(argc, argv); 
	LiterateModule__start();
	ArchModule__start();
	BytecodeModule__start();
	BuildingModule__start();
	PipelineModule__start();
	FinalModule__start();
	IndexModule__start();

}
#line 44 "inter/Chapter 1/Main.w"
;
	
{
#line 66 "inter/Chapter 1/Main.w"
	inter_file_list = NEW_LINKED_LIST(filename);
	pipeline_vars = ParsingPipelines__basic_dictionary(TL_IS_7545);
	internal_path = Pathnames__from_text(TL_IS_7546);

}
#line 45 "inter/Chapter 1/Main.w"
;
	
{
#line 156 "inter/Chapter 1/Main.w"
	CommandLine__declare_heading(
		U"For handling intermediate Inform code.\n\n"
		U"usage: inter file1 file2 ... [options]\n");

	CommandLine__declare_switch(O_CLSW, U"o", 2,
		U"code-generate to file X");
	CommandLine__declare_textual_switch(FORMAT_CLSW, U"format", 1,
		U"code-generate -o output to format X (default is Text)");
	CommandLine__declare_switch(PIPELINE_CLSW, U"pipeline-text", 2,
		U"specify pipeline textually, with X being a comma-separated list of stages");
	CommandLine__declare_switch(PIPELINE_FILE_CLSW, U"pipeline-file", 2,
		U"specify pipeline as file X");
	CommandLine__declare_switch(PIPELINE_VARIABLE_CLSW, U"variable", 2,
		U"set pipeline variable X (in form name=value)");
	CommandLine__declare_switch(DOMAIN_CLSW, U"domain", 2,
		U"specify folder to read/write inter files from/to");
	CommandLine__declare_switch(INTERNAL_CLSW, U"internal", 2,
		U"specify folder of internal Inform resources");
	CommandLine__declare_switch(ARCHITECTURE_CLSW, U"architecture", 2,
		U"generate Inter with architecture X");
	CommandLine__declare_switch(BUILD_KIT_CLSW, U"build-kit", 2,
		U"build Inter kit X for the current architecture");
	CommandLine__declare_switch(CONSTRUCTS_CLSW, U"constructs", 1,
		U"print out table of all constructs in the Inter language");
	CommandLine__declare_switch(ANNOTATIONS_CLSW, U"annotations", 1,
		U"print out table of all symbol annotations in the Inter language");
	CommandLine__declare_switch(PRIMITIVES_CLSW, U"primitives", 1,
		U"print out table of all primitive invocations in the Inter language");
	CommandLine__declare_boolean_switch(TRACE_CLSW, U"trace", 1,
		U"print out all pipeline steps as they are followed", FALSE);

	CommandLine__read(argc, argv, NULL, &Main__respond, &Main__add_file);

	path_to_inter = Pathnames__installation_path("INTER_PATH", TL_IS_7556);

}
#line 46 "inter/Chapter 1/Main.w"
;
	Pathnames__set_path_to_LP_resources(Main__internal_path());
	if (kit_to_build) 
{
#line 71 "inter/Chapter 1/Main.w"
	inter_architecture *A = PipelineModule__get_architecture();
	if (A == NULL) Errors__fatal("no -architecture given");

	pathname *path_to_pipelines = Pathnames__down(path_to_inter, TL_IS_7547);
	pipeline_as_file = Filenames__in(path_to_pipelines, TL_IS_7548);
	pipeline_as_text = NULL;

	Main__add_pipeline_variable(TL_IS_7549,
		Pathnames__directory_name(kit_to_build));
	Main__add_pipeline_variable_from_filename(TL_IS_7550,
		Architectures__canonical_binary(kit_to_build, A));

}
#line 48 "inter/Chapter 1/Main.w"
;
	
{
#line 84 "inter/Chapter 1/Main.w"
	if ((pipeline_as_file) && (pipeline_as_text))
		Errors__fatal("-pipeline-text and -pipeline-file are mutually exclusive");
	if (Str__len(output_format) == 0) output_format = TL_IS_7551;
	target_vm *VM = TargetVMs__find(output_format);
	if (VM == NULL) Errors__fatal("unrecognised compilation -format");
	inter_architecture *A = PipelineModule__get_architecture();
	if (A == NULL)
		PipelineModule__set_architecture(
			Architectures__to_codename(TargetVMs__get_architecture(VM)));

	inter_tree *I = InterTree__new();
	if (LinkedLists__len(inter_file_list) > 0) {
		if (LinkedLists__len(inter_file_list) > 1)
			Errors__fatal("only one file of Inter can be supplied");
		filename *F;
		LOOP_OVER_LINKED_LIST(F, filename, inter_file_list)
			Main__add_pipeline_variable_from_filename(TL_IS_7552, F);
	}
	if (output_file) {
		Main__add_pipeline_variable_from_filename(TL_IS_7553, output_file);
	}
	inter_pipeline *SS = NULL;
	
{
#line 113 "inter/Chapter 1/Main.w"
	if (pipeline_as_file) {
		SS = ParsingPipelines__from_file(pipeline_as_file, pipeline_vars, NULL);
		if (SS == NULL) Errors__fatal("pipeline could not be parsed");
	} else if (pipeline_as_text) {
		SS = ParsingPipelines__from_text(pipeline_as_text, pipeline_vars);
		if (SS == NULL) Errors__fatal("pipeline could not be parsed");
	} else if (output_file) {
		SS = ParsingPipelines__from_text(TL_IS_7554, pipeline_vars);
		if (SS == NULL) Errors__fatal("pipeline could not be parsed");
	} else if (LinkedLists__len(inter_file_list) > 0) {
		SS = ParsingPipelines__from_text(TL_IS_7555, pipeline_vars);
		if (SS == NULL) Errors__fatal("pipeline could not be parsed");
	}

}
#line 106 "inter/Chapter 1/Main.w"
;
	if (SS) {
		linked_list *req_list = NEW_LINKED_LIST(attachment_instruction);
		RunningPipelines__run(domain_path, SS, I, kit_to_build, req_list, VM, tracing);
	}

}
#line 49 "inter/Chapter 1/Main.w"
;
	
{
#line 128 "inter/Chapter 1/Main.w"
	BytecodeModule__end();
	BuildingModule__end();
	PipelineModule__end();
	FinalModule__end();
	ArchModule__end();
	IndexModule__end();
	LiterateModule__end();
	Foundation__end(); 

}
#line 50 "inter/Chapter 1/Main.w"
;
	if (Errors__have_occurred()) return 1;
	return 0;
}

#line 192 "inter/Chapter 1/Main.w"
void Main__respond(int id, int val, text_stream *arg, void *state) {
	switch (id) {
		case O_CLSW: output_file = Filenames__from_text(arg); break;
		case FORMAT_CLSW: output_format = Str__duplicate(arg); break;
		case PIPELINE_CLSW: pipeline_as_text = Str__duplicate(arg); break;
		case PIPELINE_FILE_CLSW: pipeline_as_file = Filenames__from_text(arg); break;
		case PIPELINE_VARIABLE_CLSW: 
{
#line 214 "inter/Chapter 1/Main.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, arg, U"(%c+)=(%c+)")) {
		if (Str__get_first_char(arg) != '*') {
			Errors__fatal("-variable names must begin with '*'");
		} else {
			Main__add_pipeline_variable(mr.exp[0], mr.exp[1]);
		}
	} else {
		Errors__fatal("-variable should take the form 'name=value'");
	}
	Regexp__dispose_of(&mr);

}
#line 198 "inter/Chapter 1/Main.w"
; break;
		case DOMAIN_CLSW: domain_path = Pathnames__from_text(arg); break;
		case BUILD_KIT_CLSW: kit_to_build = Pathnames__from_text(arg); break;
		case INTERNAL_CLSW: internal_path = Pathnames__from_text(arg); break;
		case ARCHITECTURE_CLSW:
			if (PipelineModule__set_architecture(arg) == FALSE)
				Errors__fatal("no such -architecture");
			break;
		case CONSTRUCTS_CLSW:  InterInstruction__show_constructs(STDOUT); break;
		case ANNOTATIONS_CLSW: SymbolAnnotation__show_annotations(STDOUT); break;
		case PRIMITIVES_CLSW:  Primitives__show_primitives(STDOUT); break;
		case TRACE_CLSW: tracing = (val)?TRUE:FALSE; break;
	}
}

#line 227 "inter/Chapter 1/Main.w"
void Main__add_file(int id, text_stream *arg, void *state) {
	filename *F = Filenames__from_text(arg);
	ADD_TO_LINKED_LIST(F, filename, inter_file_list);
}

#line 247 "inter/Chapter 1/Main.w"
pathname *Main__internal_path(void) {
	return internal_path;
}
