/* Split from upstream/src/inbuild/inbuild.c by oracle/split.cs. */
#include "inbuild.h"

#line 10 "inbuild/Chapter 1/Main.w"
pathname *path_to_inbuild = NULL;

#line 12 "inbuild/Chapter 1/Main.w"
int inbuild_task = INSPECT_TTASK;
pathname *path_to_tools = NULL;
int dry_run_mode = FALSE, build_trace_mode = FALSE, confirmed = FALSE;
int contents_of_used = FALSE, recursive = FALSE;
int JSON_file_format = FALSE;
filename *JSON_file_to_output = NULL;
inbuild_nest *destination_nest = NULL;
inbuild_registry *selected_registry = NULL;
text_stream *filter_text = NULL;
pathname *preprocess_HTML_destination = NULL;
text_stream *preprocess_HTML_app = NULL;
inbuild_copy *to_install = NULL, *to_uninstall = NULL, *to_modernise = NULL;
filename *documentation_source = NULL;
pathname *documentation_set = NULL;
filename *documentation_sitemap = NULL;
pathname *documentation_dest = NULL;

#line 38 "inbuild/Chapter 1/Main.w"
markdown_settings_struct markdown_settings = { NULL, NULL, NULL, NULL, NULL, NULL };

#line 51 "inbuild/Chapter 1/Main.w"
int main(int argc, char **argv) {
    
{
#line 75 "inbuild/Chapter 1/Main.w"
	Foundation__start(argc, argv); 
	LiterateModule__start();
	WordsModule__start();
	SyntaxModule__start();
	HTMLModule__start();
	ArchModule__start();
	SupervisorModule__start();

}
#line 52 "inbuild/Chapter 1/Main.w"
;
	
{
#line 486 "inbuild/Chapter 1/Main.w"
	CommandLine__declare_heading(
		U"A simple build and package manager for the Inform tools.\n\n"
		U"usage: inbuild [-TASK] TARGET1 TARGET2 ...\n");
	CommandLine__declare_switch(COPY_TO_CLSW, U"copy-to", 2,
		U"copy target(s) to nest X");
	CommandLine__declare_switch(SYNC_TO_CLSW, U"sync-to", 2,
		U"forcibly copy target(s) to nest X, even if prior version already there");
	CommandLine__declare_boolean_switch(VERSIONS_IN_FILENAMES_CLSW, U"versions-in-filenames", 1,
		U"append _v number to destination filenames on -copy-to or -sync-to", TRUE);
	CommandLine__declare_switch(BUILD_CLSW, U"build", 1,
		U"incrementally build target(s)");
	CommandLine__declare_switch(REBUILD_CLSW, U"rebuild", 1,
		U"completely rebuild target(s)");
	CommandLine__declare_switch(INSPECT_CLSW, U"inspect", 1,
		U"show target(s) but take no action");
	CommandLine__declare_switch(GRAPH_CLSW, U"graph", 1,
		U"show dependency graph of target(s) but take no action");
	CommandLine__declare_switch(USE_NEEDS_CLSW, U"use-needs", 1,
		U"show all the extensions, kits and so on needed to use");
	CommandLine__declare_switch(BUILD_NEEDS_CLSW, U"build-needs", 1,
		U"show all the extensions, kits and so on needed to build");
	CommandLine__declare_switch(USE_LOCATE_CLSW, U"use-locate", 1,
		U"show file paths of all the extensions, kits and so on needed to use");
	CommandLine__declare_switch(BUILD_LOCATE_CLSW, U"build-locate", 1,
		U"show file paths of all the extensions, kits and so on needed to build");
	CommandLine__declare_switch(USE_MISSING_CLSW, U"use-missing", 1,
		U"show the extensions, kits and so on which are needed to use but missing");
	CommandLine__declare_switch(BUILD_MISSING_CLSW, U"build-missing", 1,
		U"show the extensions, kits and so on which are needed to build but missing");
	CommandLine__declare_switch(ARCHIVE_CLSW, U"archive", 1,
		U"sync copies of all extensions, kits and so on needed for -project into Materials");
	CommandLine__declare_switch(ARCHIVE_TO_CLSW, U"archive-to", 2,
		U"sync copies of all extensions, kits and so on needed into nest X");
	CommandLine__declare_switch(TOOLS_CLSW, U"tools", 2,
		U"make X the directory of intools executables");
	CommandLine__declare_boolean_switch(DRY_CLSW, U"dry", 1,
		U"make this a dry run (print but do not execute shell commands)", FALSE);
	CommandLine__declare_boolean_switch(BUILD_TRACE_CLSW, U"build-trace", 1,
		U"show verbose reasoning during -build", FALSE);
	CommandLine__declare_switch(MATCHING_CLSW, U"matching", 2,
		U"apply to all works in nest(s) matching requirement X");
	CommandLine__declare_switch(CONTENTS_OF_CLSW, U"contents-of", 2,
		U"apply to all targets in the directory X");
	CommandLine__declare_boolean_switch(RECURSIVE_CLSW, U"recursive", 1,
		U"run -contents-of recursively to look through subdirectories too", FALSE);
	CommandLine__declare_switch(VERIFY_REGISTRY_CLSW, U"verify-registry", 2,
		U"verify roster.json metadata of registry in the directory X");
	CommandLine__declare_switch(BUILD_REGISTRY_CLSW, U"build-registry", 2,
		U"construct HTML menu pages for registry in the directory X");
	CommandLine__declare_switch(PREPROCESS_HTML_CLSW, U"preprocess-html", 2,
		U"construct HTML page based on X");
	CommandLine__declare_switch(PREPROCESS_HTML_TO_CLSW, U"preprocess-html-to", 2,
		U"set destination for -preprocess-html to be X");
	CommandLine__declare_switch(PREPROCESS_APP_CLSW, U"preprocess-app", 2,
		U"use CSS suitable for app platform X (macos, windows, linux)");
	CommandLine__declare_boolean_switch(REPAIR_CLSW, U"repair", 1,
		U"quietly fix missing or incorrect extension metadata", TRUE);
	CommandLine__declare_switch(RESULTS_CLSW, U"results", 2,
		U"write HTML report file to X (for use within Inform GUI apps)");
	CommandLine__declare_boolean_switch(CONFIRMED_CLSW, U"confirmed", 1,
		U"confirm installation in the Inform GUI apps", TRUE);
	CommandLine__declare_boolean_switch(VERBOSE_CLSW, U"verbose", 1,
		U"equivalent to -verbosity=1", FALSE);
	CommandLine__declare_numerical_switch(VERBOSITY_CLSW, U"verbosity", 1,
		U"how much explanation to print: lowest is 0 (default), highest is 3");
	CommandLine__declare_switch(JSON_CLSW, U"json", 2,
		U"write output of -inspect to a JSON file in X (or '-' for stdout)");
	CommandLine__declare_switch(MODERNISE_CLSW, U"modernise", 1,
		U"update copies to the newest available format");

	CommandLine__begin_group(APP_MANAGEMENT_SUITE_CLSG,
		TL_IS_5785);
	CommandLine__declare_switch(INSTALL_CLSW, U"install", 1,
		U"install extension within the Inform GUI apps");
	CommandLine__declare_switch(UNINSTALL_CLSW, U"uninstall", 1,
		U"remove extension within the Inform GUI apps");
	CommandLine__declare_switch(MODERNISER_CLSW, U"run-moderniser", 1,
		U"like '-modernise' but for use within the Inform GUI apps only");
	CommandLine__end_group();

	CommandLine__begin_group(DOCUMENTATION_SUITE_CLSG,
		TL_IS_5786);
	CommandLine__declare_switch(DOCUMENT_CLSW, U"document", 1,
		U"(re-)generate documentation on this within current project");
	CommandLine__declare_switch(DOCUMENT_FROM_CLSW, U"document-from", 2,
		U"generate documentation from documentation in a single Markdown file X");
	CommandLine__declare_switch(DOCUMENT_SET_CLSW, U"document-set", 2,
		U"generate documentation from a full documentation set in the path X");
	CommandLine__declare_switch(DOCUMENT_SITEMAP_CLSW, U"document-sitemap", 2,
		U"use file X as the 'sitemap.txt' when generating documentation sets");
	CommandLine__declare_switch(DOCUMENT_TO_CLSW, U"document-to", 2,
		U"divert generated documentation to directory X");
	CommandLine__end_group();

	CommandLine__begin_group(MARKDOWN_SUITE_CLSG, TL_IS_5787);
	CommandLine__declare_switch(MARKDOWN_FROM_CLSW, U"markdown-from", 2,
		U"generate HTML file from Markdown source file X");
	CommandLine__declare_switch(MARKDOWN_TO_CLSW, U"markdown-to", 2,
		U"set filename for single Markdown-generated HTML file to be X");
	CommandLine__declare_switch(MARKDOWN_FROM_DIR_CLSW, U"markdown-from-dir", 2,
		U"generate HTML files from all Markdown sources in X");
	CommandLine__declare_switch(MARKDOWN_TO_DIR_CLSW, U"markdown-to-dir", 2,
		U"generate HTML files from Markdown sources into X");
	CommandLine__declare_switch(MARKDOWN_MODEL_CLSW, U"markdown-model", 2,
		U"use this model file when generating HTML from Markdown ('none' for none)");
	CommandLine__declare_switch(MARKDOWN_VARIATION_CLSW, U"markdown-variation", 2,
		U"use dialect X of Markdown: 'CommonMark', 'GitHub', 'Inform', 'RTP'");
	CommandLine__end_group();

	Supervisor__declare_options();

	CommandLine__read(argc, argv, NULL, &Main__option, &Main__bareword);

	path_to_inbuild = Pathnames__installation_path("INBUILD_PATH", TL_IS_5788);

}
#line 53 "inbuild/Chapter 1/Main.w"
;
	CommandLine__play_back_log();
	
{
#line 109 "inbuild/Chapter 1/Main.w"
	linked_list *L = Main__list_of_targets();
	inbuild_copy *D = NULL, *C; int others_exist = FALSE;
	LOOP_OVER_LINKED_LIST(C, inbuild_copy, L)
		if ((C->edition->work->genre == project_bundle_genre) ||
			(C->edition->work->genre == project_file_genre))
			D = C;
		else
			others_exist = TRUE;
	if ((others_exist == FALSE) && (D)) {
		if (D->location_if_path) Supervisor__set_I7_bundle(D->location_if_path);
		if (D->location_if_file) Supervisor__set_I7_source(D->location_if_file);
	}
	if ((LinkedLists__len(unsorted_nest_list) == 0) ||
		((others_exist == FALSE) && (D))) {
		SVEXPLAIN(1, "(in absence of explicit -internal, inventing -internal %p)\n",
			Supervisor__default_internal_path());
		if (path_to_tools) SVEXPLAIN(2, "(note that -tools is %p)\n", path_to_tools);
		Supervisor__add_nest(
			Supervisor__default_internal_path(), INTERNAL_NEST_TAG);
	}
	Supervisor__optioneering_complete(D, FALSE, &Main__load_preform);
	inform_project *proj;
	LOOP_OVER(proj, inform_project)
		Main__add_target(proj->as_copy);
	int count = 0;
	LOOP_OVER_LINKED_LIST(C, inbuild_copy, L)
		if ((C->edition->work->genre == project_bundle_genre) ||
			(C->edition->work->genre == project_file_genre))
			count++;
	if ((count > 1) && (inbuild_task != INSPECT_TTASK))
		Errors__with_text("can only work on one project bundle at a time", NULL);
	if (Str__len(filter_text) > 0) Main__add_search_results_as_targets(filter_text);

}
#line 55 "inbuild/Chapter 1/Main.w"
;
	pathname *P = Nests__get_location(Supervisor__internal());
	if (P == NULL) {
		P = Pathnames__down(NULL, TL_IS_5780);
		P = Pathnames__down(P, TL_IS_5781);
	}
	Pathnames__set_path_to_LP_resources(P);
	if (to_install) 
{
#line 143 "inbuild/Chapter 1/Main.w"
	Supervisor__go_operational();
	int use = SHELL_METHODOLOGY;
	if (dry_run_mode) use = DRY_RUN_METHODOLOGY;
	ExtensionInstaller__install(to_install, confirmed, path_to_inbuild, use);

}
#line 62 "inbuild/Chapter 1/Main.w"

	else if (to_uninstall) 
{
#line 149 "inbuild/Chapter 1/Main.w"
	Supervisor__go_operational();
	int use = SHELL_METHODOLOGY;
	if (dry_run_mode) use = DRY_RUN_METHODOLOGY;
	ExtensionInstaller__uninstall(to_uninstall, confirmed, path_to_inbuild, use);

}
#line 63 "inbuild/Chapter 1/Main.w"

	else if (to_modernise) 
{
#line 155 "inbuild/Chapter 1/Main.w"
	Supervisor__go_operational();
	int use = SHELL_METHODOLOGY;
	if (dry_run_mode) use = DRY_RUN_METHODOLOGY;
	ExtensionInstaller__modernise(to_modernise, confirmed, path_to_inbuild, use);

}
#line 64 "inbuild/Chapter 1/Main.w"

	else if ((markdown_settings.from) || (markdown_settings.from_dir)) 
{
#line 161 "inbuild/Chapter 1/Main.w"
	if (markdown_settings.from) {
		RTPPages__make_one(markdown_settings.model, markdown_settings.from,
			markdown_settings.to, markdown_settings.variation);
	} else if (markdown_settings.from_dir) {
		RTPPages__work_through_directory(markdown_settings.model,
			markdown_settings.from_dir, markdown_settings.to_dir,
			markdown_settings.variation);
	}

}
#line 65 "inbuild/Chapter 1/Main.w"

	else if (documentation_set) 
{
#line 178 "inbuild/Chapter 1/Main.w"
	if (documentation_dest == NULL)
		Errors__fatal("need to specify '-document-to' directory");
	compiled_documentation *cd = DocumentationCompiler__compile_from_path(
		documentation_set, NULL, documentation_sitemap);
	if (cd) DocumentationRenderer__as_HTML(documentation_dest, cd, NULL, NULL);

}
#line 66 "inbuild/Chapter 1/Main.w"

	else if (documentation_source) 
{
#line 171 "inbuild/Chapter 1/Main.w"
	if (documentation_dest == NULL)
		Errors__fatal("need to specify '-document-to' directory");
	compiled_documentation *cd = DocumentationCompiler__compile_from_file(
		documentation_source, NULL, documentation_sitemap);
	if (cd) DocumentationRenderer__as_HTML(documentation_dest, cd, NULL, NULL);

}
#line 67 "inbuild/Chapter 1/Main.w"

	else 
{
#line 188 "inbuild/Chapter 1/Main.w"
	Supervisor__go_operational();
	int use = SHELL_METHODOLOGY;
	if (dry_run_mode) use = DRY_RUN_METHODOLOGY;
	build_methodology *BM;
	if (path_to_tools) BM = BuildMethodology__new(path_to_tools, FALSE, use);
	else BM = BuildMethodology__new(Pathnames__up(path_to_inbuild), TRUE, use);
	if (build_trace_mode) IncrementalBuild__enable_trace();
	JSON_value *obj = NULL;
	if (JSON_file_format) obj = JSON__new_object();
	linked_list *L = Main__list_of_targets();
	inbuild_copy *C;
	LOOP_OVER_LINKED_LIST(C, inbuild_copy, L)
		
{
#line 236 "inbuild/Chapter 1/Main.w"
	text_stream *OUT = STDOUT;
	switch (inbuild_task) {
		case INSPECT_TTASK: Copies__inspect(OUT, obj, C); break;
		case GRAPH_TTASK: Copies__show_graph(OUT, C); break;
		case USE_NEEDS_TTASK: Copies__show_needs(OUT, C, TRUE, FALSE); break;
		case BUILD_NEEDS_TTASK: Copies__show_needs(OUT, C, FALSE, FALSE); break;
		case USE_LOCATE_TTASK: Copies__show_needs(OUT, C, TRUE, TRUE); break;
		case BUILD_LOCATE_TTASK: Copies__show_needs(OUT, C, FALSE, TRUE); break;
		case ARCHIVE_TTASK: {
			inform_project *proj;
			int c = 0;
			LOOP_OVER(proj, inform_project) {
				c++;
				destination_nest = Projects__materials_nest(proj);
			}
			if (c == 0)
				Errors__with_text("no -project in use, so ignoring -archive", NULL);
			else if (c > 1)
				Errors__with_text("multiple projects in use, so ignoring -archive", NULL);
			else
				Copies__archive(OUT, C, destination_nest, BM);
			break;
		}
		case ARCHIVE_TO_TTASK: Copies__archive(OUT, C, destination_nest, BM); break;
		case USE_MISSING_TTASK: Copies__show_missing(OUT, C, TRUE); break;
		case BUILD_MISSING_TTASK: Copies__show_missing(OUT, C, FALSE); break;
		case BUILD_TTASK: Copies__build(OUT, C, BM); break;
		case REBUILD_TTASK: Copies__rebuild(OUT, C, BM); break;
		case COPY_TO_TTASK: Copies__copy_to(C, destination_nest, FALSE, BM); break;
		case SYNC_TO_TTASK: Copies__copy_to(C, destination_nest, TRUE, BM); break;
		case DOCUMENT_TTASK:
			if (documentation_dest == NULL)
				Errors__fatal("need to specify '-document-to' directory");
			Copies__document(C, documentation_dest, documentation_sitemap); break;
		case MODERNISE_TTASK: Copies__modernise(OUT, C); break;
	}

}
#line 200 "inbuild/Chapter 1/Main.w"
;
	if (obj) {
		Main__validate_JSON(obj);
		if (JSON_file_to_output) {
			text_stream J;
			if (STREAM_OPEN_TO_FILE(&J, JSON_file_to_output, UTF8_ENC) == FALSE)
				Errors__fatal_with_file("unable to open JSON file for output: %f",
					JSON_file_to_output);
			JSON__encode(&J, obj);
			STREAM_CLOSE(&J);
		} else {
			JSON__encode(STDOUT, obj);
		}
	}

}
#line 68 "inbuild/Chapter 1/Main.w"
;
	
{
#line 274 "inbuild/Chapter 1/Main.w"
	ArchModule__end();
	SupervisorModule__end();
	HTMLModule__end();
	SyntaxModule__end();
	WordsModule__end();
	LiterateModule__end();
	Foundation__end(); 

}
#line 69 "inbuild/Chapter 1/Main.w"
;
	if (Errors__have_occurred()) return 1;
	return 0;
}

#line 296 "inbuild/Chapter 1/Main.w"
int Main__load_preform(inform_language *L) {
	if (Supervisor__dash_internal_was_used()) {
		filename *F = Filenames__in(Languages__path_to_bundle(L), TL_IS_5782);
		return LoadPreform__load(F, L);
	} else {
		pathname *P = Pathnames__down(path_to_inbuild, TL_IS_5783);
		filename *S = Filenames__in(P, TL_IS_5784);
		return LoadPreform__load(S, NULL);
	}
}

#line 313 "inbuild/Chapter 1/Main.w"
linked_list *targets = NULL; 

#line 315 "inbuild/Chapter 1/Main.w"
void Main__add_target(inbuild_copy *to_add) {
	if (targets == NULL) targets = NEW_LINKED_LIST(inbuild_copy);
	int found = FALSE;
	inbuild_copy *C;
	LOOP_OVER_LINKED_LIST(C, inbuild_copy, targets)
		if (C == to_add)
			found = TRUE;
	if (found == FALSE) ADD_TO_LINKED_LIST(to_add, inbuild_copy, targets);
}

#line 332 "inbuild/Chapter 1/Main.w"
linked_list *Main__list_of_targets(void) {
	if (targets == NULL) targets = NEW_LINKED_LIST(inbuild_copy);
	int no_entries = LinkedLists__len(targets);
	if (no_entries == 0) return targets;
	inbuild_copy **sorted_targets =
		Memory__calloc(no_entries, sizeof(inbuild_copy *), RESULTS_SORTING_MREASON);
	int i=0;
	inbuild_copy *C;
	LOOP_OVER_LINKED_LIST(C, inbuild_copy, targets) sorted_targets[i++] = C;
	qsort(sorted_targets, (size_t) no_entries, sizeof(inbuild_copy *), Copies__cmp);
	linked_list *result = NEW_LINKED_LIST(inbuild_copy);
	for (int i=0; i<no_entries; i++)
		ADD_TO_LINKED_LIST(sorted_targets[i], inbuild_copy, result);
	Memory__I7_array_free(sorted_targets, RESULTS_SORTING_MREASON,
		no_entries, sizeof(inbuild_copy *));
	return result;
}

#line 350 "inbuild/Chapter 1/Main.w"
void Main__add_search_results_as_targets(text_stream *req_text) {
	TEMPORARY_TEXT(errors)
	inbuild_requirement *req = Requirements__from_text(req_text, errors);
	if (Str__len(errors) > 0) {
		Errors__with_text("requirement malformed: %S", errors);
	} else {
		linked_list *L = NEW_LINKED_LIST(inbuild_search_result);
		Nests__search_for(req, Supervisor__shared_nest_list(), L);
		inbuild_search_result *R;
		LOOP_OVER_LINKED_LIST(R, inbuild_search_result, L)
			Main__add_target(R->copy);
	}
	DISCARD_TEXT(errors)
}

#line 365 "inbuild/Chapter 1/Main.w"
void Main__add_directory_contents_targets(pathname *P) {
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		TEMPORARY_TEXT(FILENAME)
		WRITE_TO(FILENAME, "%p%c%S", P, FOLDER_SEPARATOR, entry);
		Main__add_file_or_path_as_target(FILENAME, FALSE);
		DISCARD_TEXT(FILENAME)
	}
}

#line 376 "inbuild/Chapter 1/Main.w"
inbuild_copy *Main__file_or_path_to_copy(text_stream *arg, int throwing_error) {
	TEMPORARY_TEXT(ext)
	int pos = Str__len(arg) - 1, dotpos = -1;
	while (pos >= 0) {
		inchar32_t c = Str__get_at(arg, pos);
		if (Platform__is_folder_separator(c)) break;
		if (c == '.') dotpos = pos;
		pos--;
	}
	if (dotpos >= 0)
		Str__substr(ext, Str__at(arg, dotpos+1), Str__end(arg));
	int directory_status = NOT_APPLICABLE;
	if (Platform__is_folder_separator(Str__get_last_char(arg))) {
		Str__delete_last_character(arg);
		directory_status = TRUE;
	}
	inbuild_copy *C = NULL;
	inbuild_genre *G;
	LOOP_OVER(G, inbuild_genre)
		if (C == NULL)
			VOID_METHOD_CALL(G, GENRE_CLAIM_AS_COPY_MTID, &C, arg, ext, directory_status);
	DISCARD_TEXT(ext)
	if (C == NULL) {
		if (throwing_error) Errors__with_text("unable to identify '%S'", arg);
		return NULL;
	}
	return C;
}

#line 405 "inbuild/Chapter 1/Main.w"
void Main__add_file_or_path_as_target(text_stream *arg, int throwing_error) {
	int is_folder = Platform__is_folder_separator(Str__get_last_char(arg));
	inbuild_copy *C = Main__file_or_path_to_copy(arg, throwing_error);
	if (C) {
		Main__add_target(C);
	} else if ((recursive) && (is_folder)) {
		pathname *P = Pathnames__from_text(arg);
		linked_list *L = Directories__listing(P);
		text_stream *entry;
		LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
			TEMPORARY_TEXT(FILENAME)
			WRITE_TO(FILENAME, "%p%c%S", P, FOLDER_SEPARATOR, entry);
			Main__add_file_or_path_as_target(FILENAME, throwing_error);
			DISCARD_TEXT(FILENAME)
		}
	}
}

#line 604 "inbuild/Chapter 1/Main.w"
void Main__option(int id, int val, text_stream *arg, void *state) {
	switch (id) {
		case BUILD_CLSW: inbuild_task = BUILD_TTASK; break;
		case REBUILD_CLSW: inbuild_task = REBUILD_TTASK; break;
		case INSPECT_CLSW: inbuild_task = INSPECT_TTASK; break;
		case GRAPH_CLSW: inbuild_task = GRAPH_TTASK; break;
		case USE_NEEDS_CLSW: inbuild_task = USE_NEEDS_TTASK; break;
		case BUILD_NEEDS_CLSW: inbuild_task = BUILD_NEEDS_TTASK; break;
		case USE_LOCATE_CLSW: inbuild_task = USE_LOCATE_TTASK; break;
		case BUILD_LOCATE_CLSW: inbuild_task = BUILD_LOCATE_TTASK; break;
		case DOCUMENT_CLSW: inbuild_task = DOCUMENT_TTASK; break;
		case MODERNISE_CLSW: inbuild_task = MODERNISE_TTASK; break;
		case ARCHIVE_TO_CLSW:
			destination_nest = Nests__new(Pathnames__from_text(arg));
			inbuild_task = ARCHIVE_TO_TTASK;
			break;
		case ARCHIVE_CLSW: inbuild_task = ARCHIVE_TTASK; break;
		case USE_MISSING_CLSW: inbuild_task = USE_MISSING_TTASK; break;
		case BUILD_MISSING_CLSW: inbuild_task = BUILD_MISSING_TTASK; break;
		case TOOLS_CLSW:
			path_to_tools = Pathnames__from_text(arg);
			Supervisor__set_tools_location(path_to_tools); break;
		case MATCHING_CLSW: filter_text = Str__duplicate(arg); break;
		case CONTENTS_OF_CLSW: contents_of_used = TRUE;
			Main__add_directory_contents_targets(Pathnames__from_text(arg)); break;
		case RECURSIVE_CLSW: recursive = val;
			if (contents_of_used) Errors__fatal("-recursive must be used before -contents-of");
			break;
		case DRY_CLSW: dry_run_mode = val; break;
		case BUILD_TRACE_CLSW: build_trace_mode = val; break;
		case COPY_TO_CLSW: inbuild_task = COPY_TO_TTASK;
			destination_nest = Nests__new(Pathnames__from_text(arg));
			break;
		case SYNC_TO_CLSW: inbuild_task = SYNC_TO_TTASK;
			destination_nest = Nests__new(Pathnames__from_text(arg));
			break;
		case VERSIONS_IN_FILENAMES_CLSW:
			Editions__set_canonical_leaves_have_versions(val); break;
		case VERIFY_REGISTRY_CLSW:
		case BUILD_REGISTRY_CLSW:
			selected_registry = Registries__new(Pathnames__from_text(arg));
			if (Registries__read_roster(selected_registry) == FALSE) exit(1);
			if (id == BUILD_REGISTRY_CLSW)
				Registries__build(selected_registry);
			break;
		case PREPROCESS_HTML_TO_CLSW:
			preprocess_HTML_destination = Pathnames__from_text(arg);
			break;
		case PREPROCESS_APP_CLSW:
			preprocess_HTML_app = Str__duplicate(arg);
			break;
		case PREPROCESS_HTML_CLSW:
			if (preprocess_HTML_destination == NULL)
				Errors__fatal("must specify -preprocess-html-to P to give destination path P first");
			filename *F = Filenames__from_text(arg);
			filename *T = Filenames__in(preprocess_HTML_destination, Filenames__get_leafname(F));
			Registries__preprocess_HTML(T, F, preprocess_HTML_app);
			break;
		case REPAIR_CLSW: repair_mode = val; break;
		case INSTALL_CLSW: to_install = Main__file_or_path_to_copy(arg, TRUE); break;
		case UNINSTALL_CLSW: to_uninstall = Main__file_or_path_to_copy(arg, TRUE); break;
		case MODERNISER_CLSW: to_modernise = Main__file_or_path_to_copy(arg, TRUE); break;
		case RESULTS_CLSW: ExtensionInstaller__set_filename(Filenames__from_text(arg)); break;
		case CONFIRMED_CLSW: confirmed = val; break;
		case VERBOSE_CLSW: Supervisor__set_verbosity(1); break;
		case VERBOSITY_CLSW: Supervisor__set_verbosity(val); break;
		case JSON_CLSW:
			JSON_file_format = TRUE;
			if (Str__ne(arg, TL_IS_5789))
				JSON_file_to_output = Filenames__from_text(arg);
			break;
		case DOCUMENT_FROM_CLSW: documentation_source = Filenames__from_text(arg); break;
		case DOCUMENT_SET_CLSW: documentation_set = Pathnames__from_text(arg); break;
		case DOCUMENT_SITEMAP_CLSW: documentation_sitemap = Filenames__from_text(arg); break;
		case DOCUMENT_TO_CLSW: documentation_dest = Pathnames__from_text(arg); break;

		case MARKDOWN_FROM_CLSW: markdown_settings.from = Filenames__from_text(arg); break;
		case MARKDOWN_TO_CLSW: markdown_settings.to = Filenames__from_text(arg); break;
		case MARKDOWN_FROM_DIR_CLSW: markdown_settings.from_dir = Pathnames__from_text(arg); break;
		case MARKDOWN_TO_DIR_CLSW: markdown_settings.to_dir = Pathnames__from_text(arg); break;
		case MARKDOWN_MODEL_CLSW: markdown_settings.model = Filenames__from_text(arg); break;
		case MARKDOWN_VARIATION_CLSW:
			if (Str__eq_insensitive(arg, TL_IS_5790))
				markdown_settings.variation = MarkdownVariations__CommonMark();
			else if (Str__eq_insensitive(arg, TL_IS_5791))
				markdown_settings.variation = MarkdownVariations__GitHub_flavored_Markdown();
			else if (Str__eq_insensitive(arg, TL_IS_5792))
				markdown_settings.variation = InformFlavouredMarkdown__variation();
			else if (Str__eq_insensitive(arg, TL_IS_5793))
				markdown_settings.variation = RTPPages__RTP_flavoured_Markdown();
			else Errors__fatal("unrecognised -markdown-variation");
			break;
	}
	Supervisor__option(id, val, arg, state);
}

#line 704 "inbuild/Chapter 1/Main.w"
void Main__bareword(int id, text_stream *arg, void *state) {
	Main__add_file_or_path_as_target(arg, TRUE);
}

#line 713 "inbuild/Chapter 1/Main.w"
void Main__validate_JSON(JSON_value *obj) {
	filename *F = InstalledFiles__filename(INBUILD_JSON_REQS_IRES);
	dictionary *D = JSON__read_requirements_file(NULL, F);
	JSON_requirement *req = JSON__look_up_requirements(D, TL_IS_5794);
	linked_list *validation_errors = NEW_LINKED_LIST(text_stream);
	if (JSON__validate(obj, req, validation_errors) == FALSE) {
		text_stream *err;
		LOOP_OVER_LINKED_LIST(err, text_stream, validation_errors)
			WRITE_TO(STDERR, "warning: JSON generated did not validate: '%S'", err);
	}
}
