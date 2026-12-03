/* Probe of the supervisor module's Chapter 5, the services for each genre, compiled
 * against the oracle's inbuild split. It runs in the fixture directory of the genre
 * tests (see genres/record.sh), starts the modules as inbuild does with the debugging
 * log sent to standard output, makes projects/Kitted.inform the project, graphs it,
 * and prints what the services say about its kits, extensions and languages: things
 * which inbuild's command line does not show. ServicesProbeTests repeats every step in
 * C# and compares the transcripts.
 *
 * Regenerate on Linux by compiling this file with clang, the flags in
 * oracle/CMakeLists.txt and -DSUPPRESS_MAIN, against the objects of oracle/inbuild/*.c
 * with inbuild's main renamed by objcopy (objcopy --redefine-sym main=inbuild_main
 * main.o), and running it in the fixture directory, with standard error sent to
 * standard output:
 *   services-probe > services-probe.txt 2>&1
 * (services-probe.sh does all this.) */
#include "inbuild.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

int sign(int n) { return (n > 0) ? 1 : ((n < 0) ? -1 : 0); }

int probe_load_preform(inform_language *L) {
	filename *F = Filenames__in(Languages__path_to_bundle(L), T("Syntax.preform"));
	return LoadPreform__load(F, L);
}

void show_kit(inform_kit *K) {
	WRITE_TO(STDOUT, "kit %S: attach at %S, priority %d, Main %d, nl %d, index %S\n",
		K->as_copy->edition->work->title, K->attachment_point, K->priority,
		K->defines_Main, K->supports_nl, K->index_structure);
	inform_kit_ittt *ITTT;
	LOOP_OVER_LINKED_LIST(ITTT, inform_kit_ittt, K->ittt)
		WRITE_TO(STDOUT, "  ittt: if %S %d then %S\n", ITTT->if_name, ITTT->if_included, ITTT->then_name);
	text_stream *kd;
	LOOP_OVER_LINKED_LIST(kd, text_stream, K->kind_definitions)
		WRITE_TO(STDOUT, "  kinds: %S\n", kd);
	element_activation *EA;
	LOOP_OVER_LINKED_LIST(EA, element_activation, K->activations)
		WRITE_TO(STDOUT, "  activation: %S %d\n", EA->element_name, EA->activate);
	WRITE_TO(STDOUT, "  early source text:\n");
	Kits__early_source_text(STDOUT, K);
	WRITE_TO(STDOUT, "  flag? AMERICAN_DIALECT %d, TINY_FLAG %d, TINY_VALUE %d, nope %d\n",
		Kits__configuration_is_a_flag(K, T("american_dialect")),
		Kits__configuration_is_a_flag(K, T("TINY_FLAG")),
		Kits__configuration_is_a_flag(K, T("TINY_VALUE")),
		Kits__configuration_is_a_flag(K, T("nope")));
	Copies__list_attached_errors(STDOUT, K->as_copy);
}

void show_extension(inform_project *proj, inform_extension *E) {
	WRITE_TO(STDOUT, "extension ");
	Extensions__write(STDOUT, E);
	WRITE_TO(STDOUT, ": rubric '%S', sort count '%S', words %d, standard %d, satisfies %d, literate %d\n",
		Extensions__get_rubric(E), Extensions__get_sort_word_count(E),
		Extensions__get_word_count(E), Extensions__is_standard(E), Extensions__satisfies(E),
		E->has_literate_source);
	WRITE_TO(STDOUT, "  name '");
	Extensions__write_name_to_file(E, STDOUT);
	WRITE_TO(STDOUT, "' author '");
	Extensions__write_author_to_file(E, STDOUT);
	WRITE_TO(STDOUT, "'; materials %p; nests %d; from project %d; corresponds %d; draws %d\n",
		Extensions__materials_path(E), LinkedLists__len(Extensions__nest_list(E)),
		(E->read_into_project == proj), (Extensions__corresponding_to(E->read_into_file) == E),
		Projects__draws_from_source_file(proj, E->read_into_file));
	source_location sl = Extensions__top_line_location(E);
	WRITE_TO(STDOUT, "  top line %d; inclusion %W\n", sl.line_number,
		Node__get_text(Extensions__get_inclusion_sentence(E)));
	inbuild_requirement *req;
	LOOP_OVER_LINKED_LIST(req, inbuild_requirement, E->kits) {
		WRITE_TO(STDOUT, "  kit need: "); Requirements__write(STDOUT, req); WRITE_TO(STDOUT, "\n");
	}
	LOOP_OVER_LINKED_LIST(req, inbuild_requirement, E->extensions) {
		WRITE_TO(STDOUT, "  extension need: "); Requirements__write(STDOUT, req); WRITE_TO(STDOUT, "\n");
	}
	element_activation *EA;
	LOOP_OVER_LINKED_LIST(EA, element_activation, E->activations)
		WRITE_TO(STDOUT, "  activation: %S %d\n", EA->element_name, EA->activate);
	Copies__list_attached_errors(STDOUT, E->as_copy);
}

void show_language(char *label, inform_language *L) {
	if (L == NULL) { WRITE_TO(STDOUT, "%s: none\n", label); return; }
	WRITE_TO(STDOUT, "%s: %S, iso ", label, L->as_copy->edition->work->title);
	Languages__write_ISO_code(STDOUT, L);
	WRITE_TO(STDOUT, ", translated %S, cue %S, belongs to ", L->translated_name, L->native_cue);
	Extensions__write(STDOUT, L->belongs_to);
	WRITE_TO(STDOUT, ", supports %d%d%d%d, person %d, instance %W\n",
		Languages__supports(L, PLAYED_LSUPPORT), Languages__supports(L, WRITTEN_LSUPPORT),
		Languages__supports(L, INDEXED_LSUPPORT), Languages__supports(L, REPORTED_LSUPPORT),
		L->adaptive_person, L->instance_name);
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(argc, argv);
	LiterateModule__start();
	WordsModule__start();
	SyntaxModule__start();
	HTMLModule__start();
	ArchModule__start();
	SupervisorModule__start();
	DL = STDOUT;
	Streams__enable_debugging(DL);
	Supervisor__add_nest(Pathnames__from_text(T("inform7/Internal")), INTERNAL_NEST_TAG);
	Supervisor__add_nest(Pathnames__from_text(T("nest")), GENERIC_NEST_TAG);
	Pathnames__set_path_to_LP_resources(Pathnames__from_text(T("inform7/Internal")));
	Supervisor__set_I7_bundle(Pathnames__from_text(T("projects/Kitted.inform")));
	Supervisor__optioneering_complete(NULL, FALSE, &probe_load_preform);
	Supervisor__go_operational();
	inform_project *proj = Supervisor__project_set_at_command_line();
	WRITE_TO(STDOUT, "== graphing\n");
	build_vertex *V = Copies__building_soon(proj->as_copy);
	Graphs__describe(STDOUT, V, TRUE);

	WRITE_TO(STDOUT, "== project\n");
	semantic_version_number pv = Projects__get_version(proj);
	WRITE_TO(STDOUT, "project %S by %S: stand-alone %d, path %p, build %p, materials %p, output %f, "
		"releasing %d, version %v, Main %d, index %S\n",
		proj->as_copy->edition->work->title, proj->as_copy->edition->work->author_name,
		Projects__stand_alone(proj), Projects__path(proj), Projects__build_path(proj),
		Projects__materials_path(proj), Projects__get_primary_output(proj),
		Projects__currently_releasing(proj), &pv, Projects__Main_defined(proj),
		Projects__index_structure(proj));
	kit_dependency *kd;
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, proj->kits_to_include) {
		WRITE_TO(STDOUT, "uses %S because of kit %S, language %S\n",
			kd->kit->as_copy->edition->work->title,
			(kd->because_of_kit)?(kd->because_of_kit->as_copy->edition->work->title):NULL,
			(kd->because_of_language)?(kd->because_of_language->as_copy->edition->work->title):NULL);
	}
	kit_configuration *kc;
	LOOP_OVER_LINKED_LIST(kc, kit_configuration, Projects__list_of_kit_configurations(proj))
		WRITE_TO(STDOUT, "config %S`%S flag %d\n", kc->owner->as_copy->edition->work->title,
			kc->symbol_name, kc->is_flag);
	WRITE_TO(STDOUT, "linked tinykit %d, nope %d; uses TinyKit %d, tinykit %d\n",
		(Projects__get_linked_kit(proj, T("tinykit")) != NULL),
		(Projects__get_linked_kit(proj, T("nope")) != NULL),
		Projects__uses_kit(proj, T("TinyKit")), Projects__uses_kit(proj, T("tinykit")));
	WRITE_TO(STDOUT, "early source text:\n");
	Projects__early_source_text(STDOUT, proj);
	pathname *P;
	LOOP_OVER_LINKED_LIST(P, pathname, Kits__inter_paths(Projects__nest_list(proj)))
		WRITE_TO(STDOUT, "inter path %p\n", P);
	build_vertex *S;
	LOOP_OVER_LINKED_LIST(S, build_vertex, Projects__source(proj))
		WRITE_TO(STDOUT, "source %f (%S) draws %d\n", S->as_file, S->source_source,
			Projects__draws_from_source_file(proj, S->as_source_file));
	WRITE_TO(STDOUT, "materialise: %p %p %p\n",
		Projects__materialise_pathname(Pathnames__from_text(T("a/b")), T("Story.inform")),
		Projects__materialise_pathname(NULL, T("story.ni.txt")),
		Projects__materialise_pathname(NULL, T("nodot")));
	Copies__list_attached_errors(STDOUT, proj->as_copy);
	Copies__list_attached_warnings(STDOUT, proj->as_copy);

	WRITE_TO(STDOUT, "== kits\n");
	LOOP_OVER_LINKED_LIST(kd, kit_dependency, proj->kits_to_include) show_kit(kd->kit);

	WRITE_TO(STDOUT, "== extensions\n");
	inform_extension *E, *prev = NULL;
	LOOP_OVER_LINKED_LIST(E, inform_extension, proj->extensions_included) {
		show_extension(proj, E);
		if (prev) WRITE_TO(STDOUT, "  cmp previous: edition %d, author %d, title %d, length %d\n",
			sign(Extensions__compare_by_edition(E, prev)), sign(Extensions__compare_by_author(E, prev)),
			sign(Extensions__compare_by_title(E, prev)), sign(Extensions__compare_by_length(E, prev)));
		prev = E;
	}
	WRITE_TO(STDOUT, "all extensions:");
	LOOP_OVER(E, inform_extension) { WRITE_TO(STDOUT, " "); Extensions__write(STDOUT, E); }
	WRITE_TO(STDOUT, "\n");

	WRITE_TO(STDOUT, "== languages\n");
	show_language("play", Projects__get_language_of_play(proj));
	show_language("syntax", Projects__get_language_of_syntax(proj));
	show_language("index", Projects__get_language_of_index(proj));
	linked_list *search = Projects__nest_list(proj);
	show_language("find English language", Languages__find_for(T("English language"), search));
	show_language("find English by Graham Nelson", Languages__find_for(T("English by Graham Nelson"), search));
	show_language("find Klingon", Languages__find_for(T("Klingon"), search));
	show_language("find Ruritanian", Languages__find_for(T("Ruritanian Language"), search));
	show_language("find Martian", Languages__find_for(T("Martian"), search));
	WRITE_TO(STDOUT, "cue 'in English' %S; 'IN TLHINGAN HOL' %S; 'nope' %S\n",
		Languages__find_by_native_cue(T("in English"), search),
		Languages__find_by_native_cue(T("IN TLHINGAN HOL"), search),
		Languages__find_by_native_cue(T("nope"), search));
	inform_language *L;
	WRITE_TO(STDOUT, "all languages:");
	LOOP_OVER(L, inform_language) WRITE_TO(STDOUT, " %J", L);
	WRITE_TO(STDOUT, "\n");

	WRITE_TO(STDOUT, "== census\n");
	inbuild_search_result *R;
	LOOP_OVER_LINKED_LIST(R, inbuild_search_result, Projects__perform_census(proj)) {
		WRITE_TO(STDOUT, "census: ");
		Copies__write_copy(STDOUT, R->copy);
		WRITE_TO(STDOUT, " in %p\n", Nests__get_location(R->nest));
	}

	WRITE_TO(STDOUT, "== features\n");
	Features__list(STDOUT, TRUE, NULL);
	WRITE_TO(STDOUT, "\n");
	Features__list(STDOUT, FALSE, NULL);
	WRITE_TO(STDOUT, "\n");
	return 0;
}
