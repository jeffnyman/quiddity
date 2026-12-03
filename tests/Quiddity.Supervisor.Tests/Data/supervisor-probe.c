/* Probe of the supervisor module's Chapters 1-3, compiled against the oracle's inbuild
 * split. It starts the modules as inbuild does, makes the supervisor operational with
 * an internal nest (the path given as the first argument), and then exercises works,
 * editions, requirements, nests and searches, build graphs, incremental building and
 * the kit-building skill, JSON metadata and licences, copy errors, -inspect, and
 * registries. Copies are made in a genre of the probe's own, "probe", whose methods
 * print what they are asked to do, so that nothing depends on the genre managers.
 * SupervisorProbeTests repeats every step in C# and compares the transcripts.
 *
 * Regenerate on Linux by compiling this file with clang, the flags in
 * oracle/CMakeLists.txt and -DSUPPRESS_MAIN, against the objects of oracle/inbuild/*.c
 * with inbuild's main renamed by objcopy (objcopy --redefine-sym main=inbuild_main
 * main.o), and running it from a copy of the directory probe/ (since it writes the
 * registry's pages there), with standard error sent to standard output:
 *   supervisor-probe PATH/TO/upstream/Internal > supervisor-probe.txt 2>&1 */
#include "inbuild.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

inbuild_genre *probe_genre = NULL;

void probe_write_work(inbuild_genre *gen, text_stream *OUT, inbuild_work *work) {
	WRITE("%S by %S", work->title, work->author_name);
}
void probe_construct_graph(inbuild_genre *gen, inbuild_copy *C) {
	WRITE_TO(STDOUT, "(probe: construct graph of %S)\n", C->edition->work->title);
}
void probe_building_soon(inbuild_genre *gen, inbuild_copy *C, build_vertex **V) {
	WRITE_TO(STDOUT, "(probe: building soon %S)\n", C->edition->work->title);
}
int probe_copy_to_nest(inbuild_genre *gen, inbuild_copy *C, inbuild_nest *N, int syncing,
	build_methodology *meth) {
	WRITE_TO(STDOUT, "(probe: copy %S to nest %p, syncing %d, methodology %d)\n",
		C->edition->work->title, N->location, syncing, meth->methodology);
	return 7;
}
void probe_document(inbuild_genre *gen, inbuild_copy *C, pathname *dest, filename *sitemap) {
	WRITE_TO(STDOUT, "(probe: document %S to %p with %f)\n", C->edition->work->title, dest, sitemap);
}
int probe_modernise(inbuild_genre *gen, inbuild_copy *C, text_stream *OUT) {
	if (Str__eq(C->edition->work->title, T("Modern"))) { WRITE("modernised\n"); return TRUE; }
	return FALSE;
}
void probe_read_source_text_for(inbuild_genre *gen, inbuild_copy *C) {
	Feeds__feed_text(T("Some source text, for the probe."));
}
void probe_search_nest_for(inbuild_genre *gen, inbuild_nest *N, inbuild_requirement *req,
	linked_list *search_results) {
	inbuild_copy *C;
	LOOP_OVER(C, inbuild_copy)
		if ((C->nest_of_origin == N) && (C->edition->work->genre == probe_genre) &&
			(Requirements__meets(C->edition, req)))
			Nests__add_search_result(search_results, N, C, req);
}

inbuild_copy *file_copy(char *title, char *author, char *version, char *file, inbuild_nest *N) {
	inbuild_work *work = Works__new(probe_genre, T(title), T(author));
	inbuild_edition *E = Editions__new(work, VersionNumbers__from_text(T(version)));
	return Copies__new_in_file(E, Filenames__from_text(T(file)), N);
}
inbuild_copy *path_copy(char *title, char *author, char *version, char *path, inbuild_nest *N) {
	inbuild_work *work = Works__new(probe_genre, T(title), T(author));
	inbuild_edition *E = Editions__new(work, VersionNumbers__from_text(T(version)));
	return Copies__new_in_path(E, Pathnames__from_text(T(path)), N);
}

/* Section 1: works */
void work_line(text_stream *ti, text_stream *an) {
	inbuild_work *W = Works__new(probe_genre, ti, an);
	WRITE_TO(STDOUT, "work '%S' by '%S' -> '%S' by '%S', hash %d; %%X: %X; %%<X: %<X; write: ",
		W->raw_title, W->raw_author_name, W->title, W->author_name, W->inbuild_work_hash_code, W, W);
	Works__write(STDOUT, W);
	inbuild_work *R = Works__new_raw(probe_genre, ti, an);
	text_stream *mixed = Str__duplicate(ti);
	Works__normalise_casing_mixed(mixed);
	WRITE_TO(STDOUT, "; raw '%S' hash %d; mixed '%S'; SR %d BI %d\n",
		R->title, R->inbuild_work_hash_code, mixed,
		Works__is_standard_rules(W), Works__is_basic_inform(W));
}

int sign(int n) { return (n > 0) ? 1 : ((n < 0) ? -1 : 0); }

void works(void) {
	WRITE_TO(STDOUT, "== works\n");
	const char *pairs[] = {
		"locksmith", "emily short",
		"Every word COUNTS", "x-y (z) w",
		"PDQ Bach", "Marc DuQuesne",
		"Standard Rules", "Graham Nelson",
		"standard rules", "GRAHAM NELSON",
		"Basic Inform", "graham nelson",
		"", "",
		"a-b(c d", "  lead",
		"Locksmith", "Emily Short",
		NULL };
	inbuild_work *prev = NULL;
	for (int i=0; pairs[i]; i += 2) {
		work_line(T(pairs[i]), T(pairs[i+1]));
		inbuild_work *W = Works__new(probe_genre, T(pairs[i]), T(pairs[i+1]));
		if (prev) WRITE_TO(STDOUT, "  match previous %d, cmp previous %d\n",
			Works__match(W, prev), sign(Works__cmp(W, prev)));
		prev = W;
	}
	work_line(Str__new_from_wide_string(U"\x00E9" U"clair \x00FF" U"es"), Str__new_from_wide_string(U"zo\x00EB"));
	inbuild_work *W = Works__new(probe_genre, T("Jane's \"Book\" & <Co> 100%"), T("O'Brien"));
	text_stream *OUT = STDOUT;
	Works__write_to_HTML_file(OUT, W, TRUE); WRITE("\n");
	Works__write_to_HTML_file(OUT, W, FALSE); WRITE("\n");
	Works__write_link_to_HTML_file(OUT, W); WRITE("\n");
	Works__write_link_to_HTML_file(OUT, Works__new(probe_genre, T("Standard Rules"), T("Graham Nelson"))); WRITE("\n");
	Works__begin_extension_link(OUT, W, NULL); Works__end_extension_link(OUT, W); WRITE("\n");
	Works__begin_extension_link(OUT, W, T("A rubric")); Works__end_extension_link(OUT, W); WRITE("\n");
	WRITE_TO(STDOUT, "%%X of null: %X; %%<X of null: %<X\n", NULL, NULL);
}

/* Section 2: editions */
void editions(void) {
	WRITE_TO(STDOUT, "== editions\n");
	const char *versions[] = { "", "1", "3.1-alpha+6B34", "2.1.0", "10/171231", "1.2.3.4", NULL };
	const char *compats[] = { NULL, "for Glulx only", "not for 32-bit", "for Inform6 version 8", NULL };
	inbuild_edition *prev = NULL;
	for (int i=0; versions[i]; i++) {
		inbuild_work *work = Works__new(probe_genre, T("Marbles"), T("Steve Hogarth"));
		inbuild_edition *E = Editions__new(work, VersionNumbers__from_text(T(versions[i])));
		for (int j=0; j<4; j++) {
			if (compats[j]) E->compatibility = Compatibility__from_text(T(compats[j]));
			else E->compatibility = Compatibility__all();
			WRITE_TO(STDOUT, "'%s' / %s: ", versions[i], compats[j]?compats[j]:"all");
			if (E->compatibility == NULL) { WRITE_TO(STDOUT, "(unreadable)\n"); continue; }
			Editions__inspect(STDOUT, E);
			WRITE_TO(STDOUT, " | ");
			Editions__write_canonical_leaf(STDOUT, E);
			Editions__set_canonical_leaves_have_versions(FALSE);
			WRITE_TO(STDOUT, " | ");
			Editions__write_canonical_leaf(STDOUT, E);
			Editions__set_canonical_leaves_have_versions(TRUE);
			WRITE_TO(STDOUT, "\n");
		}
		if (prev) WRITE_TO(STDOUT, "  cmp previous %d\n", sign(Editions__cmp(E, prev)));
		prev = E;
	}
}

/* Section 3: requirements */
void requirements(void) {
	WRITE_TO(STDOUT, "== requirements\n");
	const char *texts[] = { "", "all", "genre=kit", "genre=KIT", "genre=probe", "genre=nope",
		"title=Locksmith,author=Emily Short", "version=6.1-alpha.2", "min=6.1,max=17.2", "max=2",
		"foo", "foo=", "=bar", " title = Marbles , author = steve hogarth ", "title=a,genre=zz,version=bad",
		"term=value", "min=bad,max=bad2", "all,all", ",title=x", "title=x,", "title=Marbles,min=2.1",
		"author=Steve Hogarth,max=3", "genre=extension", "version=3", NULL };
	inbuild_edition *eds[4];
	const char *vs[] = { "", "2.1.0", "3.1-alpha+6B34", "17" };
	for (int k=0; k<4; k++)
		eds[k] = Editions__new(Works__new(probe_genre, T("Marbles"), T("Steve Hogarth")),
			VersionNumbers__from_text(T(vs[k])));
	inbuild_requirement *reqs[30]; int n = 0;
	for (int i=0; texts[i]; i++) {
		text_stream *errors = Str__new();
		inbuild_requirement *req = Requirements__from_text(T(texts[i]), errors);
		reqs[n++] = req;
		WRITE_TO(STDOUT, "'%s' -> ", texts[i]);
		Requirements__write(STDOUT, req);
		WRITE_TO(STDOUT, " errors '%S' meets", errors);
		for (int k=0; k<4; k++) WRITE_TO(STDOUT, " %d", Requirements__meets(eds[k], req));
		WRITE_TO(STDOUT, "\n");
	}
	WRITE_TO(STDOUT, "null -> "); Requirements__write(STDOUT, NULL);
	WRITE_TO(STDOUT, " meets %d\n", Requirements__meets(eds[0], NULL));
	WRITE_TO(STDOUT, "trumps:");
	for (int i=0; i<n; i++) for (int j=0; j<n; j++)
		if (Requirements__trumps(reqs[i], reqs[j])) WRITE_TO(STDOUT, " %d>%d", i, j);
	WRITE_TO(STDOUT, "\n");
	WRITE_TO(STDOUT, "trumps with null: %d %d\n", Requirements__trumps(reqs[0], NULL), Requirements__trumps(NULL, reqs[0]));
	inbuild_requirement *A = Requirements__any_version_of(Works__new(probe_genre, T("Marbles"), T("")));
	inbuild_requirement *G = Requirements__anything_of_genre(probe_genre);
	Requirements__write(STDOUT, A); WRITE_TO(STDOUT, " / "); Requirements__write(STDOUT, G);
	WRITE_TO(STDOUT, " / %d %d\n", Requirements__trumps(A, G), Requirements__trumps(G, A));
}

/* Section 4: nests and searching */
void nests(void) {
	WRITE_TO(STDOUT, "== nests\n");
	for (int t=0; t<=6; t++) WRITE_TO(STDOUT, "tag %d: %S\n", t, Nests__tag_name(t));
	inbuild_nest *N1 = Nests__new(Pathnames__from_text(T("nests/one")));
	inbuild_nest *N2 = Nests__new(Pathnames__from_text(T("nests/one")));
	inbuild_nest *N3 = Nests__new(Pathnames__from_text(T("nests/three")));
	WRITE_TO(STDOUT, "tag %d protected %d deprecated %d at %p\n", Nests__get_tag(N1),
		Nests__is_protected(N1), Nests__is_deprecated(N1), Nests__get_location(N1));
	Nests__protect(N1); Nests__deprecate(N1); Nests__set_tag(N1, GENERIC_NEST_TAG);
	WRITE_TO(STDOUT, "tag %d protected %d deprecated %d; null: %d %d %d\n", Nests__get_tag(N1),
		Nests__is_protected(N1), Nests__is_deprecated(N1),
		Nests__get_tag(NULL), Nests__is_protected(NULL), Nests__is_deprecated(NULL));
	linked_list *L = NEW_LINKED_LIST(inbuild_nest);
	Nests__add_to_search_sequence(L, N1);
	Nests__add_to_search_sequence(L, N1);
	Nests__add_to_search_sequence(L, N2);
	Nests__add_to_search_sequence(L, N3);
	WRITE_TO(STDOUT, "search sequence length %d\n", LinkedLists__len(L));

	inbuild_nest *M = Nests__new(Pathnames__from_text(T("nests/materials")));
	Nests__set_tag(M, MATERIALS_NEST_TAG);
	inbuild_nest *E = Nests__new(Pathnames__from_text(T("nests/external")));
	Nests__set_tag(E, EXTERNAL_NEST_TAG);
	inbuild_nest *I = Nests__new(Pathnames__from_text(T("nests/internal")));
	Nests__set_tag(I, INTERNAL_NEST_TAG);
	file_copy("Marbles", "Steve Hogarth", "2", "nests/internal/Marbles-v2.i7x", I);
	file_copy("Marbles", "Steve Hogarth", "5", "nests/internal/Marbles-v5.i7x", I);
	file_copy("Marbles", "Steve Hogarth", "1", "nests/external/Marbles.i7x", E);
	file_copy("Marbles", "Steve Hogarth", "3", "nests/external/Marbles-v3.i7x", E);
	file_copy("Marbles", "Steve Hogarth", "3", "nests/external/Marbles-v3b.i7x", E);
	file_copy("Snooker", "Steve Hogarth", "", "nests/materials/Snooker.i7x", M);
	file_copy("Marbles", "Steve Hogarth", "0.5", "nests/materials/Marbles.i7x", M);
	const char *rs[] = { "title=Marbles", "title=Marbles,min=2", "title=Marbles,max=2.5",
		"title=Marbles,min=4", "title=Nothing", "author=Steve Hogarth", NULL };
	linked_list *orders[3];
	orders[0] = NEW_LINKED_LIST(inbuild_nest);
	ADD_TO_LINKED_LIST(M, inbuild_nest, orders[0]); ADD_TO_LINKED_LIST(E, inbuild_nest, orders[0]);
	ADD_TO_LINKED_LIST(I, inbuild_nest, orders[0]);
	orders[1] = NEW_LINKED_LIST(inbuild_nest);
	ADD_TO_LINKED_LIST(I, inbuild_nest, orders[1]); ADD_TO_LINKED_LIST(E, inbuild_nest, orders[1]);
	orders[2] = NEW_LINKED_LIST(inbuild_nest);
	for (int i=0; rs[i]; i++) {
		inbuild_requirement *req = Requirements__from_text(T(rs[i]), NULL);
		for (int o=0; o<3; o++) {
			inbuild_search_result *R = Nests__search_for_best(req, orders[o]);
			WRITE_TO(STDOUT, "best %s in order %d: ", rs[i], o);
			if (R) { Copies__write_copy(STDOUT, R->copy); WRITE_TO(STDOUT, " at %f from %S nest", R->copy->location_if_file, Nests__tag_name(R->nest->tag_value)); }
			else WRITE_TO(STDOUT, "none");
			WRITE_TO(STDOUT, "\n");
		}
	}
	Supervisor__set_verbosity(3);
	inbuild_requirement *req = Requirements__from_text(T("title=Marbles,min=2"), NULL);
	linked_list *results = NEW_LINKED_LIST(inbuild_search_result);
	Nests__search_for(req, orders[0], results);
	inbuild_search_result *R = Nests__search_for_best(req, orders[1]);
	WRITE_TO(STDOUT, "found by: "); Requirements__write(STDOUT, R->copy->found_by); WRITE_TO(STDOUT, "\n");
	Nests__search_for_best(req, orders[2]);
	Supervisor__set_verbosity(0);
}

/* Section 5: build graphs */
void graphs(void) {
	WRITE_TO(STDOUT, "== graphs\n");
	inbuild_copy *P = path_copy("Project", "", "", "work/Project.inform", NULL);
	inbuild_copy *A = file_copy("Alpha", "Ann", "1", "work/Alpha.i7x", NULL);
	inbuild_copy *B = path_copy("Beta", "Bob", "2.0", "work/Project.inform/Beta", NULL);
	inbuild_copy *C = file_copy("Gamma", "Cy", "", "work/Project.inform/Sub/Gamma.i7x", NULL);
	inbuild_copy *D = file_copy("English", "", "", "work/English.i7x", NULL);
	build_vertex *F = Graphs__file_vertex(Filenames__from_text(T("work/Project.inform/Build/output.ulx")));
	build_vertex *F2 = Graphs__file_vertex(Filenames__from_text(T("elsewhere/out.z8")));
	build_vertex *R = Graphs__req_vertex(Requirements__from_text(T("genre=probe,title=Missing,author=Nobody,min=2"), NULL));
	build_vertex *R2 = Graphs__req_vertex(Requirements__from_text(T("genre=probe,title=Absent,author=Nobody"), NULL));
	Graphs__need_this_to_build(P->vertex, F);
	Graphs__need_this_to_build(P->vertex, A->vertex);
	Graphs__need_this_to_build(P->vertex, F);
	Graphs__need_this_to_use(P->vertex, B->vertex);
	Graphs__need_this_to_use(P->vertex, D->vertex);
	Graphs__need_this_to_build(F, C->vertex);
	Graphs__need_this_to_build(F, R);
	Graphs__need_this_to_use(A->vertex, R2);
	Graphs__need_this_to_use(A->vertex, B->vertex);
	Graphs__need_this_to_use(A->vertex, B->vertex);
	Graphs__need_this_to_build(B->vertex, F2);
	Graphs__need_this_to_use(C->vertex, A->vertex);
	WRITE_TO(STDOUT, "can be built: %d\n", Graphs__can_be_built(P->vertex));
	Graphs__describe(STDOUT, P->vertex, TRUE);
	Graphs__describe(STDOUT, F, TRUE);
	Graphs__describe(STDOUT, R, FALSE);
	Graphs__describe_vertex(STDOUT, NULL); WRITE_TO(STDOUT, "\n");
	Supervisor__set_verbosity(1);
	Graphs__describe(STDOUT, P->vertex, TRUE);
	Supervisor__set_verbosity(0);
	for (int u=0; u<2; u++) for (int p=0; p<2; p++) {
		WRITE_TO(STDOUT, "-- needs uses_only %d paths %d\n", u, p);
		Graphs__show_needs(STDOUT, P->vertex, u, p);
	}
	for (int u=0; u<2; u++) {
		WRITE_TO(STDOUT, "-- missing uses_only %d: %d\n", u, Graphs__show_missing(STDOUT, P->vertex, u));
	}
	WRITE_TO(STDOUT, "-- show graph\n");
	Copies__show_graph(STDOUT, P);
	WRITE_TO(STDOUT, "-- show needs\n");
	Copies__show_needs(STDOUT, A, FALSE, TRUE);
	WRITE_TO(STDOUT, "-- show missing\n");
	Copies__show_missing(STDOUT, B, FALSE);
	Copies__show_missing(STDOUT, A, TRUE);
	build_methodology *BM = BuildMethodology__new(Pathnames__from_text(T("tools")), TRUE, DRY_RUN_METHODOLOGY);
	WRITE_TO(STDOUT, "-- archive\n");
	Copies__archive(STDOUT, P, Nests__new(Pathnames__from_text(T("work"))), BM);
	Copies__archive(STDOUT, B, Nests__new(Pathnames__from_text(T("work"))), BM);
	Graphs__archive(STDOUT, P->vertex, Nests__new(Pathnames__from_text(T("archive"))), BM);
	WRITE_TO(STDOUT, "-- copy to, document, modernise\n");
	WRITE_TO(STDOUT, "copy to returns %d\n", Copies__copy_to(A, Nests__new(Pathnames__from_text(T("dest"))), TRUE, BM));
	WRITE_TO(STDOUT, "copy to null nest returns %d\n", Copies__copy_to(A, NULL, TRUE, BM));
	Copies__document(A, Pathnames__from_text(T("docs")), Filenames__from_text(T("sitemap.txt")));
	Copies__modernise(STDOUT, A);
	Copies__modernise(STDOUT, file_copy("Modern", "Mo", "", "work/Modern.i7x", NULL));
	Copies__overwrite_error(A, NULL);
	WRITE_TO(STDOUT, "-- source text\n");
	WRITE_TO(STDOUT, "read %d\n", Copies__source_text_has_been_read(A));
	wording W = Copies__get_source_text(A, T("probe"));
	WRITE_TO(STDOUT, "read %d: %W\n", Copies__source_text_has_been_read(A), W);
	W = Copies__get_source_text(A, T("probe"));
	WRITE_TO(STDOUT, "again: %W\n", W);
	Copies__attach_error(B, CopyErrors__new_T(EXT_RANEOUS_CE, -1, T("stuff")));
	W = Copies__get_source_text(B, T("probe"));
	WRITE_TO(STDOUT, "with errors: %d\n", Wordings__nonempty(W));
	WRITE_TO(STDOUT, "origin %d %d\n", (Copies__origin(A) == NULL), (Copies__origin(NULL) == NULL));
}

/* Section 6: incremental building */
build_skill *probe_skill = NULL;
int probe_command(build_skill *skill, build_step *S, text_stream *command, build_methodology *BM,
	linked_list *search_list) {
	text_stream *name = NULL;
	if (S->vertex->as_copy) name = S->vertex->as_copy->edition->work->title;
	else name = Filenames__get_leafname(S->vertex->as_file);
	if (Str__eq(name, T("fail"))) WRITE_TO(command, "false");
	else if (Str__eq(name, T("silent"))) ;
	else WRITE_TO(command, "true %S", name);
	return TRUE;
}
int probe_internal(build_skill *skill, build_step *S, build_methodology *BM, linked_list *search_list) {
	text_stream *name = NULL;
	if (S->vertex->as_copy) name = S->vertex->as_copy->edition->work->title;
	else name = Filenames__get_leafname(S->vertex->as_file);
	WRITE_TO(STDOUT, "(probe: internally building %S, release %d)\n", name, S->for_release);
	if (Str__eq(name, T("fail"))) return FALSE;
	return TRUE;
}

void building(void) {
	WRITE_TO(STDOUT, "== building\n");
	probe_skill = BuildSteps__new_skill(T("probe skill"));
	METHOD_ADD(probe_skill, BUILD_SKILL_COMMAND_MTID, probe_command);
	METHOD_ADD(probe_skill, BUILD_SKILL_INTERNAL_MTID, probe_internal);
	target_vm *VM = TargetVMs__find(T("Inform6/32d"));
	inbuild_copy *Tc = file_copy("Target", "", "", "nofile/target.x", NULL);
	build_vertex *X1 = Graphs__file_vertex(Filenames__from_text(T("nofile/x1")));
	build_vertex *X2 = Graphs__file_vertex(Filenames__from_text(T("nofile/fail")));
	build_vertex *X3 = Graphs__file_vertex(Filenames__from_text(T("nofile/x3")));
	build_vertex *X4 = Graphs__file_vertex(Filenames__from_text(T("nofile/silent")));
	build_vertex *X5 = Graphs__file_vertex(Filenames__from_text(T("nofile/x5")));
	Graphs__need_this_to_build(Tc->vertex, X1);
	Graphs__need_this_to_build(Tc->vertex, X4);
	Graphs__need_this_to_build(X1, X3);
	Graphs__need_this_to_use(X1, X5);
	Graphs__need_this_to_build(X4, X3);
	BuildSteps__attach(Tc->vertex, probe_skill, TRUE, VM, NULL, Tc);
	BuildSteps__attach(X1, probe_skill, FALSE, NULL, NULL, NULL);
	BuildSteps__attach(X3, probe_skill, FALSE, VM, NULL, NULL);
	BuildSteps__attach(X4, probe_skill, FALSE, NULL, NULL, NULL);
	BuildSteps__attach(X5, probe_skill, FALSE, NULL, NULL, NULL);
	build_methodology *dry = BuildMethodology__new(Pathnames__from_text(T("tools")), FALSE, DRY_RUN_METHODOLOGY);
	build_methodology *shell = BuildMethodology__new(Pathnames__from_text(T("tools")), FALSE, SHELL_METHODOLOGY);
	build_methodology *internal = BuildMethodology__stay_in_current_process();
	WRITE_TO(STDOUT, "dry tools: %f %f %f %f\n", dry->to_inter, dry->to_inform6, dry->to_inform7, dry->to_inblorb);
	build_methodology *tangled = BuildMethodology__new(Pathnames__from_text(T("tools")), TRUE, DRY_RUN_METHODOLOGY);
	WRITE_TO(STDOUT, "tangled tools: %f %f %f %f\n", tangled->to_inter, tangled->to_inform6, tangled->to_inform7, tangled->to_inblorb);
	WRITE_TO(STDOUT, "internal tools: %f %f\n", internal->to_inter, internal->to_inblorb);
	WRITE_TO(STDOUT, "-- build, dry\n");
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__build(STDOUT, Tc->vertex, dry));
	IncrementalBuild__enable_trace();
	WRITE_TO(STDOUT, "-- build, dry, traced\n");
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__build(STDOUT, Tc->vertex, dry));
	WRITE_TO(STDOUT, "-- rebuild, shell\n");
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__rebuild(STDOUT, Tc->vertex, shell));
	WRITE_TO(STDOUT, "-- rebuild, internal\n");
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__rebuild(STDOUT, Tc->vertex, internal));
	X3->never_build_this = TRUE;
	X1->always_build_this = TRUE;
	Tc->vertex->always_build_dependencies = TRUE;
	WRITE_TO(STDOUT, "-- build with flags\n");
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__build(STDOUT, Tc->vertex, dry));
	Tc->vertex->always_build_dependencies = FALSE;
	Graphs__need_this_to_build(X1, X2);
	BuildSteps__attach(X2, probe_skill, FALSE, NULL, NULL, NULL);
	WRITE_TO(STDOUT, "-- build failing, shell\n");
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__build(STDOUT, Tc->vertex, shell));
	WRITE_TO(STDOUT, "-- build failing, internal\n");
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__rebuild(STDOUT, Tc->vertex, internal));
	WRITE_TO(STDOUT, "-- copies build\n");
	Copies__build(STDOUT, Tc, dry);
	Copies__rebuild(STDOUT, Tc, dry);
	WRITE_TO(STDOUT, "-- kit\n");
	inbuild_copy *K = path_copy("ProbeKit", "", "1.2", "nest/Inter/Probe Kit", NULL);
	build_vertex *KB = Graphs__file_vertex(Filenames__from_text(T("nest/Inter/Probe Kit/arch-32d.interb")));
	Graphs__need_this_to_build(K->vertex, KB);
	BuildSteps__attach(KB, build_kit_using_inter_skill, FALSE, VM, NULL, K);
	BuildSteps__attach(KB, build_kit_using_inter_skill, FALSE, NULL, Architectures__from_codename(T("16")), K);
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__rebuild(STDOUT, K->vertex, tangled));
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__rebuild(STDOUT, K->vertex, dry));
	WRITE_TO(STDOUT, "result %d\n", IncrementalBuild__rebuild(STDOUT, K->vertex, internal));
	WRITE_TO(STDOUT, "time comparisons: %d %d %d %d %d\n",
		IncrementalBuild__timecmp(Platform__never_time(), Platform__never_time()),
		IncrementalBuild__timecmp(Platform__never_time(), 100),
		IncrementalBuild__timecmp(100, Platform__never_time()),
		IncrementalBuild__timecmp(100, 200), IncrementalBuild__timecmp(300, 200));
	WRITE_TO(STDOUT, "skills: %S, %S, %S, %S, %S\n", build_kit_using_inter_skill->name,
		code_generate_using_inter_skill->name, compile_using_inform7_skill->name,
		compile_using_inform6_skill->name, package_using_inblorb_skill->name);
}

/* Section 7: metadata, licences, copy errors, inspection */
void metadata_case(inbuild_genre *G, char *title, char *author, char *file, int repairing) {
	inbuild_work *work = Works__new(G, T(title), T(author));
	inbuild_edition *E = Editions__new(work, VersionNumbers__null());
	inbuild_copy *C = Copies__new_in_file(E, Filenames__from_text(T(file)), NULL);
	text_stream *rt = repairing?Str__new():NULL, *ra = repairing?Str__new():NULL;
	JSONMetadata__read_metadata_file(C, Filenames__from_text(T(file)), rt, ra);
	WRITE_TO(STDOUT, "-- %s (%S, '%s' by '%s'%s): version %v, compatibility ", file, G->genre_name,
		title, author, repairing?", repairing":"", &(C->edition->version));
	Compatibility__write(STDOUT, C->edition->compatibility);
	if (repairing) WRITE_TO(STDOUT, ", repairing '%S' by '%S'", rt, ra);
	WRITE_TO(STDOUT, ", record %d\n", (C->metadata_record)?1:0);
	Copies__list_attached_errors(STDOUT, C);
	JSON__encode(STDOUT, Licences__to_JSON(C->licence));
	WRITE_TO(STDOUT, "read from JSON %d modified %d\n", C->licence->read_from_JSON, C->licence->modified);
}

void metadata(void) {
	WRITE_TO(STDOUT, "== metadata\n");
	metadata_case(kit_genre, "CastrovalvaKit", "", "metadata/kit-ok.json", FALSE);
	metadata_case(kit_genre, "OtherKit", "", "metadata/kit-ok.json", FALSE);
	metadata_case(kit_genre, "OtherKit", "", "metadata/kit-ok.json", TRUE);
	metadata_case(extension_genre, "Locksmith", "Emily Short", "metadata/kit-ok.json", FALSE);
	metadata_case(kit_genre, "BadKit", "", "metadata/syntax.json", FALSE);
	metadata_case(kit_genre, "BadKit", "", "metadata/invalid.json", FALSE);
	metadata_case(extension_genre, "Locksmith", "Emily Short", "metadata/extension.json", FALSE);
	metadata_case(extension_genre, "Locksmith", "Someone Else", "metadata/extension.json", FALSE);
	metadata_case(extension_genre, "", "", "metadata/extension.json", FALSE);
	metadata_case(language_genre, "Locksmith", "Emily Short", "metadata/extension.json", FALSE);
	metadata_case(project_bundle_genre, "Locksmith", "Emily Short", "metadata/extension.json", FALSE);
	metadata_case(probe_genre, "Locksmith", "Emily Short", "metadata/extension.json", FALSE);
	metadata_case(kit_genre, "NeedyKit", "", "metadata/needs.json", FALSE);
	metadata_case(kit_genre, "BadVersionKit", "", "metadata/badversion.json", FALSE);
	metadata_case(kit_genre, "RangeKit", "", "metadata/range.json", FALSE);
	metadata_case(kit_genre, "CompatKit", "", "metadata/badcompat.json", FALSE);
	metadata_case(extension_genre, "Rights", "Holder", "metadata/rights-ok.json", FALSE);
	metadata_case(extension_genre, "Rights", "Holder", "metadata/rights-bad.json", FALSE);
	metadata_case(extension_genre, "Rights", "Holder", "metadata/rights-deprecated.json", FALSE);
	metadata_case(extension_genre, "Rights", "Holder", "metadata/rights-partial.json", FALSE);
	metadata_case(language_genre, "Elvish", "", "metadata/language.json", FALSE);

	WRITE_TO(STDOUT, "== licences\n");
	inbuild_copy *C = file_copy("Licensed", "Lee", "1", "work/Licensed.i7x", NULL);
	inbuild_licence *L = C->licence;
	JSON__encode(STDOUT, Licences__to_JSON(L));
	Licences__set_licence(L, NULL); Licences__set_owner(L, T("Unknown")); Licences__set_date(L, 1970);
	Licences__set_revision_date(L, 0); Licences__set_origin_URL(L, NULL); Licences__set_rights_history(L, NULL);
	WRITE_TO(STDOUT, "modified %d\n", L->modified);
	Licences__set_licence(L, LicenceData__from_SPDX_id(T("MIT")));
	Licences__set_owner(L, T("Lee")); Licences__set_date(L, 2001); Licences__set_revision_date(L, 2020);
	Licences__set_origin_URL(L, T("https://example.org/x")); Licences__set_rights_history(L, T("Once upon a time."));
	WRITE_TO(STDOUT, "modified %d\n", L->modified);
	JSON__encode(STDOUT, Licences__to_JSON(L));

	WRITE_TO(STDOUT, "== copy errors\n");
	inbuild_copy *X = file_copy("Erroneous", "Errol", "4.5.6", "work/Erroneous.i7x", NULL);
	X->edition->compatibility = Compatibility__from_text(T("for Glulx only"));
	for (int cat = OPEN_FAILED_CE; cat <= LANGUAGE_DEFICIENT_CE; cat++) {
		copy_error *CE = CopyErrors__new_TF(cat, -1, T("details"), Filenames__from_text(T("work/details.txt")));
		CE->details_N = 77;
		Copies__attach_error(X, CE);
	}
	inchar32_t *word = U"Supercalifragilistic";
	for (int sub = 0; sub <= 7; sub++)
		Copies__attach_error(X, CopyErrors__new_WT(LEXER_CE, sub, word, T("lexer details")));
	for (int sub = 0; sub <= 40; sub++)
		Copies__attach_error(X, CopyErrors__new_T(SYNTAX_CE, sub, T("syntax details")));
	Copies__attach_warning(X, CopyErrors__new_T(EXT_MISWORDED_CE, -1, T("a warning")));
	Copies__attach_warning(X, CopyErrors__new_N(EXT_TITLE_TOO_LONG_CE, -1, 99));
	Copies__inspect(STDOUT, NULL, X);
	Copies__list_attached_warnings(STDOUT, X);
	Copies__list_attached_errors_to_HTML(STDOUT, file_copy("Small", "Sam", "", "work/Small.i7x", NULL));
	inbuild_copy *Y = path_copy("Pathy", "", "", "work/Pathy", NULL);
	Copies__attach_error(Y, CopyErrors__new_F(OPEN_FAILED_CE, -1, Filenames__from_text(T("work/Pathy/x"))));
	Copies__attach_warning(Y, CopyErrors__new_T(EXT_MISWORDED_CE, -1, T("one warning")));
	Copies__list_attached_errors_to_HTML(STDOUT, Y);
	Copies__inspect(STDOUT, NULL, Y);
	Copies__inspect(STDOUT, NULL, file_copy("Clean", "Clem", "", "work/Clean.i7x", NULL));
	JSON_value *obj = JSON__new_object();
	Copies__inspect(STDOUT, obj, Y);
	Copies__inspect(STDOUT, obj, file_copy("Clean", "Clem", "2.1", "work/Clean.i7x", NULL));
	Copies__inspect(STDOUT, obj, path_copy("Anonymous", "", "", "work/Anon", NULL));
	JSON__encode(STDOUT, obj);
	WRITE_TO(STDOUT, "\n");
}

/* Section 8: registries */
void registries(void) {
	WRITE_TO(STDOUT, "== registries\n");
	inbuild_registry *R = Registries__new(Pathnames__from_text(T("registry")));
	WRITE_TO(STDOUT, "payloads at %p\n", R->nest->location);
	WRITE_TO(STDOUT, "read %d\n", Registries__read_roster(R));
	Registries__build(R);
	const char *outs[] = { "registry/index.html", "registry/list.txt", NULL };
	for (int i=0; outs[i]; i++) {
		WRITE_TO(STDOUT, "-- %s\n", outs[i]);
		TextFiles__write_file_contents(STDOUT, Filenames__from_text(T(outs[i])));
	}
	const char *bad[] = { "nosuchregistry", "badroster", "invalidroster", NULL };
	for (int i=0; bad[i]; i++) {
		inbuild_registry *B = Registries__new(Pathnames__from_text(T(bad[i])));
		WRITE_TO(STDOUT, "read %s: %d\n", bad[i], Registries__read_roster(B));
	}
	const char *escapes[] = { "", "neither", "quotes", "spaces", "both", "wrong", NULL };
	for (int i=0; escapes[i]; i++) {
		WRITE_TO(STDOUT, "escape %s: ", escapes[i]);
		Registries__write_escaped(STDOUT, T("Jo's  big 'x' y"), T(escapes[i]));
		WRITE_TO(STDOUT, "\n");
	}
	Registries__preprocess_HTML(Filenames__from_text(T("preprocessed/one.html")),
		Filenames__from_text(T("pages/one.html")), T("linux"));
	Registries__preprocess_HTML(Filenames__from_text(T("preprocessed/two.html")),
		Filenames__from_text(T("pages/two.html")), T("macos"));
	Registries__preprocess_HTML(Filenames__from_text(T("preprocessed/two-linux.html")),
		Filenames__from_text(T("pages/two.html")), T("linux"));
	const char *pp[] = { "preprocessed/one.html", "preprocessed/two.html", "preprocessed/two-linux.html", NULL };
	for (int i=0; pp[i]; i++) {
		WRITE_TO(STDOUT, "-- %s\n", pp[i]);
		TextFiles__write_file_contents(STDOUT, Filenames__from_text(T(pp[i])));
	}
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
	Supervisor__add_nest(Pathnames__from_text(T(argv[1])), INTERNAL_NEST_TAG);
	Supervisor__optioneering_complete(NULL, FALSE, NULL);
	Supervisor__go_operational();

	probe_genre = Genres__new(T("probe"), T("probe-metadata"), TRUE);
	METHOD_ADD(probe_genre, GENRE_WRITE_WORK_MTID, probe_write_work);
	METHOD_ADD(probe_genre, GENRE_CONSTRUCT_GRAPH_MTID, probe_construct_graph);
	METHOD_ADD(probe_genre, GENRE_BUILDING_SOON_MTID, probe_building_soon);
	METHOD_ADD(probe_genre, GENRE_COPY_TO_NEST_MTID, probe_copy_to_nest);
	METHOD_ADD(probe_genre, GENRE_DOCUMENT_MTID, probe_document);
	METHOD_ADD(probe_genre, GENRE_MODERNISE_MTID, probe_modernise);
	METHOD_ADD(probe_genre, GENRE_READ_SOURCE_TEXT_FOR_MTID, probe_read_source_text_for);
	METHOD_ADD(probe_genre, GENRE_SEARCH_NEST_FOR_MTID, probe_search_nest_for);
	WRITE_TO(STDOUT, "genres:");
	inbuild_genre *G;
	LOOP_OVER(G, inbuild_genre)
		WRITE_TO(STDOUT, " %S/%S/%d", Genres__name(G), Genres__metadata_type_name(G), Genres__stored_in_nests(G));
	WRITE_TO(STDOUT, "\nby name: %S %d %d %d; equivalent %d %d %d\n", Genres__name(Genres__by_name(T("PROBE"))),
		(Genres__by_name(T("nope")) == NULL), Genres__stored_in_nests(NULL), (Genres__name(NULL) == NULL),
		Genres__equivalent(extension_genre, extension_bundle_genre),
		Genres__equivalent(kit_genre, kit_genre), Genres__equivalent(kit_genre, language_genre));
	WRITE_TO(STDOUT, "phase %S; vm %S; pipeline %S\n", Supervisor__phase_name(inbuild_phase),
		TargetVMs__get_full_format_text(Supervisor__current_vm()), inter_pipeline_name);
	works();
	editions();
	requirements();
	nests();
	graphs();
	building();
	metadata();
	registries();
	return 0;
}
