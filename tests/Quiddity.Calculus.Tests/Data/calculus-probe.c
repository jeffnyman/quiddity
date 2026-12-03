/* Probe of the calculus module, for behavior which upstream's calculus-test cases do not
 * cover: every proposition set up by probe-input.txt is checked for validity, analysed
 * with the module's inspection functions, renumbered, bound, substituted into, ungrouped,
 * passed through each simplification in turn, and type-checked both with logging and
 * with problems reported; then sentence trees are converted into propositions, schemas
 * are built and written, and every binary predicate is logged and described. The module's
 * debugging log aspects are switched on throughout.
 * CalculusProbeTests makes the same calls and compares its output with this probe's
 * transcript (calculus-oracle.txt).
 *
 * The probe includes the reference build's tangled calculus-test.c, with its main renamed,
 * so it runs the module exactly as configured in that tool. Standard output is
 * unbuffered, so that it interleaves with standard error as the test expects.
 * Regenerate on Linux, from this directory:
 *   clang -std=c11 -w -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX \
 *     -DTANGLED='"<reference>/inform/services/calculus-test/Tangled/calculus-test.c"' \
 *     calculus-probe.c -o calculus-probe -lm -pthread
 *   ./calculus-probe <reference>/inform/services/calculus-test/Tangled/Syntax.preform \
 *     <reference>/inform/inform7/Internal/Extensions/Graham\ Nelson/Basic\ Inform.i7xd/Materials/Inter/BasicInformKit/kinds \
 *     probe-input.txt > calculus-oracle.txt 2>&1 */
#define main calculus_test_main
#include TANGLED
#undef main

static text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

static wording Fed(const char *s) { return Feeds__feed_text(T(s)); }

static pcalc_term *Box(pcalc_term t) { pcalc_term *pt = CREATE(pcalc_term); *pt = t; return pt; }

typedef pcalc_prop *(*simp_fn)(pcalc_prop *, int *);

static pcalc_prop *NegatedDeterminersAll(pcalc_prop *prop, int *changed) {
	return Simplifications__negated_determiners(prop, changed, TRUE);
}

static const char *simp_names[] = {
	"nothing_constant", "negated_determiners_nonex", "negated_determiners", "negated_satisfiable",
	"make_kinds_of_value_explicit", "redundant_kinds", "turn_right_way_round", "region_containment",
	"everywhere_and_nowhere", "reduce_predicates", "eliminate_redundant_variables",
	"not_related_to_something", "is_all_rooms", NULL };
static simp_fn simp_fns[] = {
	Simplifications__nothing_constant, Simplifications__negated_determiners_nonex, NegatedDeterminersAll,
	Simplifications__negated_satisfiable, Simplifications__make_kinds_of_value_explicit,
	Simplifications__redundant_kinds, Simplifications__turn_right_way_round,
	Simplifications__region_containment, Simplifications__everywhere_and_nowhere,
	Simplifications__reduce_predicates, Simplifications__eliminate_redundant_variables,
	Simplifications__not_related_to_something, Simplifications__is_all_rooms };

static int HasTerms(pcalc_prop *P) {
	for (pcalc_prop *p = P; p; p = p->next) if (p->arity > 0) return TRUE;
	return FALSE;
}

static void Analyse(repl_var *rv) {
	pcalc_prop *P = rv->val;
	PRINT("\n== %W: ", rv->name); Propositions__write(STDOUT, P); PRINT("\n");
	TEMPORARY_TEXT(err)
	int valid = Propositions__is_syntactically_valid(P, err);
	PRINT("valid: %d %S\n", valid, err); Str__clear(err);
	int wf = Binding__is_well_formed(P, err);
	PRINT("well-formed: %d %S\n", wf, err); Str__clear(err);
	int vs[26];
	int ok = Binding__determine_status(P, vs, err);
	PRINT("status: %d %S:", ok, err); Str__clear(err);
	for (int v=0; v<26; v++)
		if (vs[v] != UNUSED_VST) PRINT(" %c=%d", pcalc_vars[v], vs[v]);
	PRINT("\n");
	PRINT("length %d complex %d binary %d quantifier %d nonexistence %d groups %d %d\n",
		Propositions__length(P), Propositions__is_complex(P), Propositions__contains_binary_predicate(P),
		Propositions__contains_quantifier(P), Propositions__contains_nonexistence_quantifier(P),
		Propositions__is_a_group(P, NEGATION_OPEN_ATOM), Propositions__is_a_group(P, DOMAIN_OPEN_ATOM));
	parse_node *val = Propositions__describes_value(P);
	if (val) PRINT("describes value '%W'\n", Node__get_text(val)); else PRINT("describes no value\n");
	PRINT("describes kind %u\n", Propositions__describes_kind(P));
	LOG("composited $o; binary $o; kind $o; quantifier $o\n", Propositions__composited_kind(P),
		Propositions__prop_seek_atom(P, PREDICATE_ATOM, 2), Propositions__prop_seek_up_family(P, kind_up_family),
		Propositions__prop_seek_atom(P, QUANTIFIER_ATOM, -1));
	if (HasTerms(P)) {
		pcalc_term t = Propositions__get_first_cited_term(P);
		LOG("first cited $0\n", &t);
	}
	pcalc_prop *C = Propositions__copy(P);
	if (Propositions__is_a_group(C, NEGATION_OPEN_ATOM))
		LOG("unnegate $D\n", Propositions__unnegate(C));
	C = Propositions__copy(P);
	if ((C) && (Atoms__is_opener(C->element)) && (Propositions__is_a_group(C, C->element)))
		LOG("remove topmost $D\n", Propositions__remove_topmost_group(C));
	if (wf == FALSE) return;

	PRINT("free %d unused %c kind0 %u infer0 %u\n", Binding__number_free(P),
		pcalc_vars[Binding__find_unused(P)], Binding__kind_of_variable_0(P), Binding__infer_kind_of_variable_0(P));
	LOG("unbind $D\n", Binding__unbind(Propositions__copy(P)));
	C = Propositions__copy(P);
	pcalc_term pres = Terms__new_variable(2);
	LOG("renumber $D preserving $0\n", Binding__renumber(C, &pres), &pres);
	C = Propositions__copy(P);
	pres = Terms__new_variable(1);
	LOG("bind $D preserving $0\n", Binding__bind_existential(C, &pres), &pres);
	for (int q=-1; q<2; q++) {
		C = Propositions__copy(P);
		pcalc_prop *E = Propositions__copy(rv->val);
		int r = Binding__renumber_bound(C, E, q);
		LOG("renumber bound %d -> %d: $D\n", q, r, C);
	}
	for (int v=0; v<3; v++) {
		pcalc_term K = Terms__new_constant(Diagrams__new_UNPARSED_NOUN(Fed("99")));
		pcalc_term V = Terms__new_variable((v+1)%3);
		int allowed = FALSE, changed = FALSE;
		Binding__substitute_term(P, v, K, TRUE, &allowed, &changed);
		PRINT("substitute %c = 99: allowed %d", pcalc_vars[v], allowed);
		if ((allowed) && (Binding__status(P, v) != BOUND_VST)) {
			C = Propositions__copy(P);
			C = Binding__substitute_term(C, v, K, FALSE, &allowed, &changed);
			LOG(" changed %d $D", changed, C);
		}
		changed = FALSE;
		Binding__substitute_term(P, v, V, TRUE, &allowed, &changed);
		PRINT("; %c = %c: allowed %d", pcalc_vars[v], pcalc_vars[(v+1)%3], allowed);
		if ((allowed) && (Binding__status(P, v) != BOUND_VST)) {
			C = Propositions__copy(P);
			C = Binding__substitute_term(C, v, V, FALSE, &allowed, &changed);
			LOG(" changed %d $D", changed, C);
		}
		PRINT("\n");
	}
	LOG("trim $D\n", Propositions__trim_universal_quantifier(Propositions__copy(P)));
	int moved = FALSE;
	C = Propositions__remove_final_close_domain(Propositions__copy(P), &moved);
	LOG("remove close domain %d $D\n", moved, C);
	C = Propositions__copy(P);
	if ((C) && (Atoms__is_opener(C->element))) {
		pcalc_prop *last = NULL;
		C = Propositions__ungroup_after(C, NULL, &last);
		LOG("ungroup $D last $o\n", C, last);
	}
	for (int i=0; simp_names[i]; i++) {
		int changed = FALSE;
		C = simp_fns[i](Propositions__copy(P), &changed);
		LOG("%s: %d $D\n", simp_names[i], changed, C);
	}
	C = Propositions__copy(P);
	int rv1 = TypecheckPropositions__type_check(C, TypecheckPropositions__tc_problem_logging());
	LOG("type-check (logging) %d: $D\n", rv1, C);
	C = Propositions__copy(P);
	int rv2 = TypecheckPropositions__type_check(C, TypecheckPropositions__tc_problem_reporting(EMPTY_WORDING, "be tested"));
	LOG("type-check (reporting) %d\n", rv2);
	C = Propositions__copy(P);
	pcalc_prop *E = Propositions__copy(rv->val);
	LOG("conjoin $D\n", Propositions__conjoin(C, E));
	DISCARD_TEXT(err)
}

/* A verb meaning the given relation, made as linguistics-test makes verbs. */
static verb *MakeVerb(const char *infinitive, int copular, binary_predicate *bp) {
	verb_conjugation *vc =
		Conjugation__conjugate(WordAssemblages__from_wording(Fed(infinitive)), DefaultLanguage__get(NULL));
	verb *V = Verbs__new_verb(vc, copular);
	vc->vc_conjugates = V;
	VerbUsages__register_all_usages_of_verb(V, FALSE, 3, NULL);
	Verbs__add_form(V, NULL, NULL, VerbMeanings__regular(bp), SVO_FS_BIT);
	return V;
}

static verb_usage *Usage(verb *V, int tense, int negated) {
	verb_usage *vu;
	LOOP_OVER(vu, verb_usage)
		if ((VerbUsages__get_verb(vu) == V) && (VerbUsages__get_tense_used(vu) == tense) &&
			(VerbUsages__is_used_negatively(vu) == negated))
			return vu;
	return NULL;
}

static parse_node *Noun(const char *text) { return Diagrams__new_UNPARSED_NOUN(Fed(text)); }

static parse_node *TermNoun(const char *text, int v) {
	parse_node *p = Diagrams__new_UNPARSED_NOUN(Fed(text));
	Node__set_subject_term(p, Box(Terms__new_variable(v)));
	return p;
}

static parse_node *VP(verb_usage *vu, parse_node *object) {
	parse_node *B = Node__new(UNKNOWN_NT);
	Node__set_verb(B, vu);
	B->down = object;
	return B;
}

static void Convert(const char *text, int SV, parse_node *A, parse_node *B, int negated) {
	PRINT("\n-- %s (%s%s)\n", text, SV?"SV":"SN", negated?", negated":"");
	pcalc_term *subj = Box(Terms__new_variable(25));
	pcalc_prop *prop = SentencePropositions__S_subtree(SV, Fed(text), A, B, subj, negated);
	LOG("result $D subject $0\n", prop, subj);
}

static int tc_answer = DECLINE_TO_MATCH;

static int ProbeBPTypecheck(bp_family *self, binary_predicate *bp, pcalc_term *terms,
	kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {
	LOG("[bp typecheck %S: %u, %u against %u, %u]\n", bp->debugging_log_name,
		kinds_of_terms[0], kinds_of_terms[1], kinds_required[0], kinds_required[1]);
	return tc_answer;
}

static int ProbeUPTypecheck(up_family *self, unary_predicate *up, pcalc_prop *prop,
	variable_type_assignment *vta, tc_problem_kit *tck) {
	LOG("[up typecheck %W on $0]\n", up->calling_name, &(prop->terms[0]));
	return tc_answer;
}

static pcalc_prop *Find(const char *name) {
	repl_var *rv;
	LOOP_OVER(rv, repl_var) {
		TEMPORARY_TEXT(N)
		WRITE_TO(N, "%W", rv->name);
		int found = Str__eq(N, T(name));
		DISCARD_TEXT(N)
		if (found) return rv->val;
	}
	return NULL;
}

static binary_predicate *Bp(const char *name) {
	binary_predicate *bp;
	LOOP_OVER(bp, binary_predicate)
		if (Str__eq(bp->debugging_log_name, T(name))) return bp;
	return NULL;
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(argc, argv);
	WordsModule__start();
	SyntaxModule__start();
	LexiconModule__start();
	InflectionsModule__start();
	LinguisticsModule__start();
	KindsModule__start();
	CalculusModule__start();
	LoadPreform__load(Filenames__from_text(T(argv[1])), NULL);
	DL = STDOUT;
	Streams__enable_debugging(DL);
	const char *kits[] = { "Macros", "Protocols", "Core", "Punctuation", NULL };
	for (int i=0; kits[i]; i++) {
		TEMPORARY_TEXT(P)
		WRITE_TO(P, "%s/%s.neptune", argv[2], kits[i]);
		NeptuneFiles__load(Filenames__from_text(P));
		DISCARD_TEXT(P)
	}
	Declarations__load_from_file(T(argv[3]));

	PRINT("\n== Analysis\n");
	Log__set_aspect(PREDICATE_CALCULUS_WORKINGS_DA, TRUE);
	Log__set_aspect(MATCHING_DA, TRUE);
	repl_var *rv;
	LOOP_OVER(rv, repl_var)
		if (rv->val) Analyse(rv);
	LOOP_OVER(rv, repl_var)
		if (rv->val == NULL) PRINT("(%W is empty)\n", rv->name);

	PRINT("\n== Atoms and terms\n");
	binary_predicate *sees = Bp("sees"), *knows = Bp("knows"), *likes = Bp("likes");
	pcalc_term x = Terms__new_variable(0), y = Terms__new_variable(1);
	pcalc_prop *wrong = Atoms__binary_PREDICATE_new(BinaryPredicates__get_reversal(sees), x, y);
	wrong = Propositions__concatenate(KindPredicates__new_atom(K_number, x), wrong);
	LOG("wrong way round $D\n", wrong);
	int changed = FALSE;
	LOG("turned $D (%d)\n", Simplifications__turn_right_way_round(Propositions__copy(wrong), &changed), changed);
	LOG("type-check %d\n", TypecheckPropositions__type_check(Propositions__copy(wrong), TypecheckPropositions__tc_problem_logging()));
	pcalc_prop *comp = KindPredicates__new_composited_atom(K_number, x);
	LOG("composited $o: %d %d\n", comp, KindPredicates__is_composited_atom(comp), KindPredicates__is_unarticled_atom(comp));
	KindPredicates__set_unarticled(comp, TRUE);
	KindPredicates__set_composited(comp, FALSE);
	LOG("unarticled $o: %d %d\n", comp, KindPredicates__is_composited_atom(comp), KindPredicates__is_unarticled_atom(comp));
	LOG("type-check unarticled %d\n", TypecheckPropositions__type_check(comp, TypecheckPropositions__tc_problem_logging()));
	LOG("type-check unarticled, reporting %d\n", TypecheckPropositions__type_check(comp,
		TypecheckPropositions__tc_problem_reporting(EMPTY_WORDING, "be tested")));
	unary_predicate *up = RETRIEVE_POINTER_unary_predicate(comp->predicate);
	LOG("testable %d test %d infer %u copy-composited %d\n", UnaryPredicateFamilies__testable(up),
		UnaryPredicateFamilies__test(up, NULL), UnaryPredicateFamilies__infer_kind(up),
		UnaryPredicates__copy(up)->composited);
	Streams__enable_I6_escapes(DL);
	LOG("escaped $o and $D\n", comp, Propositions__concatenate(Propositions__copy(comp), Propositions__copy(comp)));
	Streams__disable_I6_escapes(DL);
	pcalc_term cin = Terms__new_constant(Noun("3"));
	cin.cinder = 4;
	LOG("cinder $0\n", &cin);
	pcalc_term blank = Terms__new_constant(Node__new(UNKNOWN_NT));
	LOG("blank constant $0\n", &blank);
	pcalc_term f = Terms__new_function(knows, Terms__new_function(sees, y, 0), 1);
	LOG("function $0 copy $0 constant? %d variable %d\n", &f, Box(Terms__copy(f)),
		(Terms__constant_underlying(&f))?1:0, Terms__variable_underlying(&f));
	pcalc_prop *eq = Atoms__prop_x_is_constant(Noun("8"));
	LOG("x is constant $o equality %d x-equals $0\n", eq, Atoms__is_equality_predicate(eq), Atoms__is_x_equals(eq));
	pcalc_prop *q = Atoms__QUANTIFIER_new(at_least_quantifier, 1, 4);
	LOG("quantifier $o: %d %d %d %d parameter %d assertable %d\n", q, Atoms__is_quantifier(q),
		Atoms__is_existence_quantifier(q), Atoms__is_forall_quantifier(q), Atoms__is_for_all_x(q),
		Atoms__get_quantification_parameter(q), Atoms__is_now_assertable_quantifier(q));
	pcalc_prop *qq = Propositions__quantify(for_all_quantifier, 0, 0,
		KindPredicates__new_atom(K_number, x), Atoms__binary_PREDICATE_new(likes, x, y));
	LOG("quantify $D trimmed $D\n", qq, Propositions__trim_universal_quantifier(Propositions__copy(qq)));
	pcalc_prop *exotic = Atoms__new(PREDICATE_ATOM);
	exotic->arity = 0;
	TEMPORARY_TEXT(err)
	int v = Propositions__is_syntactically_valid(exotic, err);
	LOG("predicate without terms: %d %S\n", v, err);
	Str__clear(err);
	exotic = Atoms__new(NEGATION_OPEN_ATOM);
	exotic->arity = 1;
	exotic->terms[0] = x;
	LOG("negation with a term: %d\n", Propositions__is_syntactically_valid(exotic, err));
	DISCARD_TEXT(err)

	PRINT("\n== Type-checking with families\n");
	METHOD_ADD(equality_bp_family, TYPECHECK_BPF_MTID, ProbeBPTypecheck);
	METHOD_ADD(test_bp_family, TYPECHECK_BPF_MTID, ProbeBPTypecheck);
	METHOD_ADD(test_up_family, TYPECHECK_UPF_MTID, ProbeUPTypecheck);
	const char *tc_props[] = { "eqconst", "eqconsts", "eqvars", "sees", "seesconst", "even", "function",
		"functionnested", "knowsboth", "kindclash", "existstwo", NULL };
	int tc_answers[] = { DECLINE_TO_MATCH, NEVER_MATCH_SAYING_WHY_NOT, ALWAYS_MATCH, SOMETIMES_MATCH, NEVER_MATCH, -1 };
	for (int a=0; tc_answers[a] >= 0; a++) {
		tc_answer = tc_answers[a];
		PRINT("\n-- answer %d\n", tc_answer);
		for (int i=0; tc_props[i]; i++) {
			pcalc_prop *P = Find(tc_props[i]);
			LOG("%s: logging %d\n", tc_props[i],
				TypecheckPropositions__type_check(Propositions__copy(P), TypecheckPropositions__tc_problem_logging()));
			LOG("%s: reporting %d\n", tc_props[i],
				TypecheckPropositions__type_check(Propositions__copy(P),
					TypecheckPropositions__tc_problem_reporting(EMPTY_WORDING, "be tested")));
			LOG("%s: silent %d\n", tc_props[i],
				TypecheckPropositions__type_check(Propositions__copy(P), TypecheckPropositions__tc_no_problem_reporting()));
		}
	}
	pcalc_term ft = Terms__new_function(sees, Terms__new_constant(Noun("2")), 0);
	tc_problem_kit tck = TypecheckPropositions__tc_problem_logging();
	variable_type_assignment vta;
	for (int j=0; j<26; j++) vta.assigned_kinds[j] = K_text;
	kind *ftk = TypecheckPropositions__kind_of_term(&ft, &vta, &tck);
	LOG("kind of term $0: %u flag %d\n", &ft, ftk, tck.flag_problem);
	LOG("approximate %u %u\n", TypecheckPropositions__approximate_argument_kind(sees, 0),
		TypecheckPropositions__approximate_argument_kind(R_equality, 1));

	PRINT("\n== Sentences\n");
	Log__set_aspect(PREDICATE_CALCULUS_DA, TRUE);
	verb *be = MakeVerb("be", TRUE, R_equality);
	verb *see = MakeVerb("see", FALSE, sees);
	verb *know = MakeVerb("know", FALSE, knows);
	verb *like = MakeVerb("like", FALSE, BinaryPredicates__get_reversal(likes));
	Convert("12 sees 7", TRUE, Noun("12"), VP(Usage(see, IS_TENSE, FALSE), Noun("7")), FALSE);
	Convert("12 does not see 7", TRUE, Noun("12"), VP(Usage(see, IS_TENSE, TRUE), Noun("7")), TRUE);
	Convert("x sees y", TRUE, TermNoun("x", 0), VP(Usage(see, IS_TENSE, FALSE), TermNoun("y", 1)), FALSE);
	Convert("x does not see x", TRUE, TermNoun("x", 0), VP(Usage(see, IS_TENSE, TRUE), TermNoun("x", 0)), TRUE);
	Convert("which sees 7", FALSE, TermNoun("x", 0), VP(Usage(see, IS_TENSE, FALSE), Noun("7")), FALSE);
	Convert("which does not see y", FALSE, TermNoun("x", 0), VP(Usage(see, IS_TENSE, TRUE), TermNoun("y", 1)), TRUE);
	Convert("which saw 7", FALSE, TermNoun("x", 0), VP(Usage(see, WAS_TENSE, FALSE), Noun("7")), FALSE);
	Convert("there is 7", TRUE, NULL, VP(Usage(be, IS_TENSE, FALSE), Noun("7")), FALSE);
	Convert("12 is 7", TRUE, Noun("12"), VP(Usage(be, IS_TENSE, FALSE), Noun("7")), FALSE);
	Convert("x is y", TRUE, TermNoun("x", 0), VP(Usage(be, IS_TENSE, FALSE), TermNoun("y", 1)), FALSE);
	Convert("x is not 4", TRUE, TermNoun("x", 0), VP(Usage(be, IS_TENSE, TRUE), Noun("4")), TRUE);
	Convert("which is y", FALSE, TermNoun("x", 0), VP(Usage(be, IS_TENSE, FALSE), TermNoun("y", 1)), FALSE);
	Convert("12 knows 7", TRUE, Noun("12"), VP(Usage(know, IS_TENSE, FALSE), Noun("7")), FALSE);
	Convert("x knows y", TRUE, TermNoun("x", 0), VP(Usage(know, IS_TENSE, FALSE), TermNoun("y", 1)), FALSE);
	Convert("which knows 7", FALSE, TermNoun("x", 0), VP(Usage(know, IS_TENSE, FALSE), Noun("7")), FALSE);
	Convert("3 likes x", TRUE, Noun("3"), VP(Usage(like, IS_TENSE, FALSE), TermNoun("x", 0)), FALSE);
	Convert("which likes z", FALSE, TermNoun("x", 0), VP(Usage(like, IS_TENSE, FALSE), TermNoun("z", 2)), FALSE);
	pcalc_term np = Terms__new_variable(0);
	pcalc_prop *npp = SentencePropositions__NP_subtree(&np, Noun("5"), K_number);
	LOG("NP 5 as number $D subject $0\n", npp, &np);
	npp = SentencePropositions__NP_subtree(&np, Node__new(UNKNOWN_NT), NULL);
	LOG("NP absent $D subject $0\n", npp, &np);
	LOG("from 9 $D\n", SentencePropositions__from_spec(Noun("9")));
	LOG("from nothing $D\n", SentencePropositions__from_spec(NULL));
	Log__set_aspect(PREDICATE_CALCULUS_DA, FALSE);

	PRINT("\n== Schemas\n");
	i6_schema *sch = Calculus__Schemas__new("*1 == %d && %s(%S) %% %N", 17, "Fn", T("stream"), 2);
	LOG("$i empty %d\n", sch, Calculus__Schemas__empty(sch));
	Calculus__Schemas__append(sch, " + %d", -3);
	LOG("$i\n", sch);
	Calculus__Schemas__modify(sch, "");
	LOG("$i empty %d $i %d\n", sch, Calculus__Schemas__empty(sch), NULL, Calculus__Schemas__empty(NULL));
	Calculus__Schemas__log_applied(sch, &x);
	Calculus__Schemas__log_applied(NULL, &x);
	LOG("\n");
	annotated_i6_schema asch = Calculus__Schemas__blank_asch();
	LOG("blank $i %d $0 $0 %d\n", asch.schema, asch.negate_schema, &(asch.pt0), &(asch.pt1), asch.involves_action_variables);
	LOG("get schema %d: $i\n", TEST_ATOM_TASK, BinaryPredicateFamilies__get_schema(TEST_ATOM_TASK, sees, &asch));
	LOG("get schema 0: $i\n", BinaryPredicateFamilies__get_schema(0, sees, &asch));
	i6_schema *loop = Calculus__Schemas__new(" ");
	LOG("optimised %d $i\n", BinaryPredicates__write_optimised_loop_schema(loop, sees), loop);
	knows->loop_parent_optimisation_proviso = "WearerOf";
	LOG("optimised %d $i\n", BinaryPredicates__write_optimised_loop_schema(loop, knows), loop);
	knows->loop_parent_optimisation_ranger = "ContentsOf";
	LOG("optimised %d $i\n", BinaryPredicates__write_optimised_loop_schema(loop, knows), loop);
	LOG("optimised %d\n", BinaryPredicates__write_optimised_loop_schema(loop, NULL));

	PRINT("\n== Binary predicates\n");
	binary_predicate *bp;
	LOOP_OVER(bp, binary_predicate) {
		LOG("$2", bp);
		LOG("kind %u; wrong way round %d; runtime %d; test $i; reversal %S\n", BinaryPredicates__kind(bp),
			BinaryPredicates__is_the_wrong_way_round(bp), BinaryPredicates__can_be_made_true_at_runtime(bp),
			BinaryPredicates__get_test_function(bp), BinaryPredicates__get_log_name(BinaryPredicates__get_reversal(bp)));
		PRINT("problems: ");
		BinaryPredicateFamilies__describe_for_problems(STDOUT, bp);
		PRINT("; index: ");
		BinaryPredicateFamilies__describe_for_index(STDOUT, bp);
		PRINT("; terms: ");
		BPTerms__index(STDOUT, &(bp->term_details[0]));
		PRINT(", ");
		BPTerms__index(STDOUT, &(bp->term_details[1]));
		PRINT("\n");
	}
	bp_term_details td = BPTerms__new_full(K_number, K_text, Fed("the called"), Calculus__Schemas__new("Fn(*1)"));
	BPTerms__set_domain(&td, K_number);
	LOG("term details: kind %u function $i\n", BPTerms__kind(&td), BPTerms__get_function(&td));
	BinaryPredicates__log_term_details(&td, 0);
	td = BPTerms__new_kind(K_text);
	LOG("term details: kind %u\n", BPTerms__kind(&td));
	const char *names[] = { "equality", "possession", "never-holding", "universal", "sees", "knows", "likes", NULL };
	for (int i=0; names[i]; i++) {
		wording W = Fed(names[i]);
		if (Preform__parse_nt_against_word_range(relation_name_NTM, W, NULL, NULL))
			LOG("<relation-name> %W: %S\n", W, BinaryPredicates__get_log_name(most_recent_result_p));
		else
			LOG("<relation-name> %W: no\n", W);
	}
	return 0;
}
