/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 281 "services/calculus-module/Chapter 3/Binary Predicates.w"
nonterminal *relation_name_NTM = NULL;

#line 9 "services/calculus-module/Chapter 2/Kind Predicates.w"
up_family *kind_up_family = NULL;

#line 10 "services/calculus-module/Chapter 3/The Equality Relation.w"
bp_family *equality_bp_family = NULL;
bp_family *spatial_bp_family = NULL;
bp_family *dialogue_bp_family = NULL;
bp_family *empty_bp_family = NULL;

#line 15 "services/calculus-module/Chapter 3/The Equality Relation.w"
binary_predicate *R_equality = NULL;
binary_predicate *a_has_b_predicate = NULL;
binary_predicate *R_empty = NULL;

#line 17 "services/calculus-module/Chapter 1/Calculus Module.w"
COMPILE_WRITER(i6_schema *, Calculus__Schemas__log)
COMPILE_WRITER(pcalc_prop *, Propositions__log)
COMPILE_WRITER(pcalc_prop *, Atoms__log)
COMPILE_WRITER(pcalc_term *, Terms__log)
COMPILE_WRITER(binary_predicate *, BinaryPredicates__log)
COMPILE_WRITER(unary_predicate *, UnaryPredicates__log)

#line 24 "services/calculus-module/Chapter 1/Calculus Module.w"
void CalculusModule__start(void) {
	REGISTER_WRITER('D', Propositions__log);
	REGISTER_WRITER('i', Calculus__Schemas__log);
	REGISTER_WRITER('o', Atoms__log);
	REGISTER_WRITER('r', UnaryPredicates__log);
	REGISTER_WRITER('0', Terms__log);
	REGISTER_WRITER('2', BinaryPredicates__log);
	Log__declare_aspect(PREDICATE_CALCULUS_DA, U"predicate calculus", FALSE, FALSE);
	Log__declare_aspect(PREDICATE_CALCULUS_WORKINGS_DA, U"predicate calculus workings", FALSE, FALSE);
	Annotations__declare_type(subject_term_ANNOT,
		CalculusModule__write_subject_term_ANNOT);
	KindPredicates__start();
	Calculus__Equality__start();
}
void CalculusModule__end(void) {
}

#line 47 "services/calculus-module/Chapter 1/Calculus Module.w"
MAKE_ANNOTATION_FUNCTIONS(subject_term, pcalc_term)

#line 49 "services/calculus-module/Chapter 1/Calculus Module.w"
void CalculusModule__write_subject_term_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_subject_term(p)) {
		WRITE(" {term: ");
		Terms__write(OUT, Node__get_subject_term(p));
		WRITE("}");
	}
}

#line 64 "services/calculus-module/Chapter 1/Calculus Module.w"
MAKE_ANNOTATION_FUNCTIONS(relationship, binary_predicate)

#line 21 "services/calculus-module/Chapter 2/Unary Predicates.w"
unary_predicate *UnaryPredicates__new(up_family *f) {
	unary_predicate *up = CREATE(unary_predicate);
	up->family = f;
	up->assert_kind = NULL;
	up->lcon = 0;
	up->calling_name = EMPTY_WORDING;
	return up;
}

#line 30 "services/calculus-module/Chapter 2/Unary Predicates.w"
void UnaryPredicates__log(unary_predicate *up) {
	UnaryPredicateFamilies__log(DL, up);
}

#line 37 "services/calculus-module/Chapter 2/Unary Predicates.w"
unary_predicate *UnaryPredicates__copy(unary_predicate *up_from) {
	unary_predicate *up = CREATE(unary_predicate);
	up->family = up_from->family;
	up->assert_kind = up_from->assert_kind;
	up->composited = up_from->composited;
	up->unarticled = up_from->unarticled;
	up->calling_name = up_from->calling_name;
	up->lcon = up_from->lcon;
	return up;
}

#line 15 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
up_family *UnaryPredicateFamilies__new(void) {
	up_family *f = CREATE(up_family);
	f->methods = Methods__new_set();
	return f;
}

#line 29 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
void UnaryPredicateFamilies__stock(int n) {
	up_family *f;
	LOOP_OVER(f, up_family)
		VOID_METHOD_CALL(f, STOCK_UPF_MTID, n);
}

#line 49 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
int UnaryPredicateFamilies__typecheck(unary_predicate *up,
	pcalc_prop *prop, variable_type_assignment *vta, tc_problem_kit *tck) {
	int rv = DECLINE_TO_MATCH;
	INT_METHOD_CALL(rv, up->family, TYPECHECK_UPF_MTID, up, prop, vta, tck);
	return rv;
}

#line 65 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
int UnaryPredicateFamilies__testable(unary_predicate *up) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, up->family, TESTABLE_UPF_MTID, up);
	return rv;
}

#line 80 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
int UnaryPredicateFamilies__test(unary_predicate *up, TERM_DOMAIN_CALCULUS_TYPE *about) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, up->family, TEST_UPF_MTID, up, about);
	return rv;
}

#line 97 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
void UnaryPredicateFamilies__assert(unary_predicate *up,
	int now_negated, pcalc_prop *pl) {
	VOID_METHOD_CALL(up->family, ASSERT_UPF_MTID, up, now_negated, pl);
}

#line 111 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
void UnaryPredicateFamilies__get_schema(int task, unary_predicate *up,
	annotated_i6_schema *asch, kind *K) {
	VOID_METHOD_CALL(up->family, SCHEMA_UPF_MTID, task, up, asch, K);
}

#line 125 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
kind *UnaryPredicateFamilies__infer_kind(unary_predicate *up) {
	kind *K = NULL;
	VOID_METHOD_CALL(up->family, INFER_KIND_UPF_MTID, up, &K);
	return K;
}

#line 139 "services/calculus-module/Chapter 2/Unary Predicate Families.w"
void UnaryPredicateFamilies__log(OUTPUT_STREAM, unary_predicate *up) {
	VOID_METHOD_CALL(up->family, LOG_UPF_MTID, OUT, up);
}

#line 14 "services/calculus-module/Chapter 2/Kind Predicates.w"
void KindPredicates__start(void) {
	kind_up_family = UnaryPredicateFamilies__new();
	METHOD_ADD(kind_up_family, LOG_UPF_MTID, KindPredicates__log_kind);
	METHOD_ADD(kind_up_family, INFER_KIND_UPF_MTID, KindPredicates__infer_kind);
	METHOD_ADD(kind_up_family, TESTABLE_UPF_MTID, KindPredicates__testable);
	METHOD_ADD(kind_up_family, TEST_UPF_MTID, KindPredicates__test);
}

#line 23 "services/calculus-module/Chapter 2/Kind Predicates.w"
pcalc_prop *KindPredicates__new_atom(kind *K, pcalc_term t) {
	unary_predicate *up = UnaryPredicates__new(kind_up_family);
	up->assert_kind = K;
	return Atoms__unary_PREDICATE_new(up, t);
}

#line 29 "services/calculus-module/Chapter 2/Kind Predicates.w"
int KindPredicates__is_kind_atom(pcalc_prop *prop) {
	if ((prop) && (prop->element == PREDICATE_ATOM) && (prop->arity == 1)) {
		unary_predicate *up = RETRIEVE_POINTER_unary_predicate(prop->predicate);
		if (up->family == kind_up_family) return TRUE;
	}
	return FALSE;
}

#line 37 "services/calculus-module/Chapter 2/Kind Predicates.w"
kind *KindPredicates__get_kind(pcalc_prop *prop) {
	if ((prop) && (prop->element == PREDICATE_ATOM) && (prop->arity == 1)) {
		unary_predicate *up = RETRIEVE_POINTER_unary_predicate(prop->predicate);
		if (up->family == kind_up_family) return up->assert_kind;
	}
	return NULL;
}

#line 50 "services/calculus-module/Chapter 2/Kind Predicates.w"
pcalc_prop *KindPredicates__new_composited_atom(kind *K, pcalc_term t) {
	unary_predicate *up = UnaryPredicates__new(kind_up_family);
	up->assert_kind = K;
	up->composited = TRUE;
	return Atoms__unary_PREDICATE_new(up, t);
}

#line 57 "services/calculus-module/Chapter 2/Kind Predicates.w"
int KindPredicates__is_composited_atom(pcalc_prop *prop) {
	if ((prop) && (prop->element == PREDICATE_ATOM) && (prop->arity == 1)) {
		unary_predicate *up = RETRIEVE_POINTER_unary_predicate(prop->predicate);
		if (up->family == kind_up_family) {
			if (up->composited) return TRUE;
		}
	}
	return FALSE;
}

#line 67 "services/calculus-module/Chapter 2/Kind Predicates.w"
void KindPredicates__set_composited(pcalc_prop *prop, int state) {
	if ((prop) && (prop->element == PREDICATE_ATOM) && (prop->arity == 1)) {
		unary_predicate *up = RETRIEVE_POINTER_unary_predicate(prop->predicate);
		if (up->family == kind_up_family) {
			up->composited = state;
		}
	}
}

#line 80 "services/calculus-module/Chapter 2/Kind Predicates.w"
int KindPredicates__is_unarticled_atom(pcalc_prop *prop) {
	if ((prop) && (prop->element == PREDICATE_ATOM) && (prop->arity == 1)) {
		unary_predicate *up = RETRIEVE_POINTER_unary_predicate(prop->predicate);
		if (up->family == kind_up_family) {
			if (up->unarticled) return TRUE;
		}
	}
	return FALSE;
}

#line 90 "services/calculus-module/Chapter 2/Kind Predicates.w"
void KindPredicates__set_unarticled(pcalc_prop *prop, int state) {
	if ((prop) && (prop->element == PREDICATE_ATOM) && (prop->arity == 1)) {
		unary_predicate *up = RETRIEVE_POINTER_unary_predicate(prop->predicate);
		if (up->family == kind_up_family) {
			up->unarticled = state;
		}
	}
}

#line 99 "services/calculus-module/Chapter 2/Kind Predicates.w"
void KindPredicates__infer_kind(up_family *self, unary_predicate *up, kind **K) {
	*K = up->assert_kind;
}

#line 109 "services/calculus-module/Chapter 2/Kind Predicates.w"
int KindPredicates__testable(up_family *self, unary_predicate *up) {
	return TRUE;
}

#line 113 "services/calculus-module/Chapter 2/Kind Predicates.w"
int KindPredicates__test(up_family *self, unary_predicate *up,
	TERM_DOMAIN_CALCULUS_TYPE *about) {
	return TRUE;
}

#line 119 "services/calculus-module/Chapter 2/Kind Predicates.w"
void KindPredicates__log_kind(up_family *self, OUTPUT_STREAM, unary_predicate *up) {
	if (Streams__I6_escapes_enabled(OUT) == FALSE) WRITE("kind=");
	WRITE("%u", up->assert_kind);
	if ((Streams__I6_escapes_enabled(OUT) == FALSE) && (up->composited)) WRITE("_c");
	if ((Streams__I6_escapes_enabled(OUT) == FALSE) && (up->unarticled)) WRITE("_u");
}

#line 22 "services/calculus-module/Chapter 3/Binary Predicate Families.w"
bp_family *BinaryPredicateFamilies__new(void) {
	bp_family *f = CREATE(bp_family);
	f->methods = Methods__new_set();
	return f;
}

#line 38 "services/calculus-module/Chapter 3/Binary Predicate Families.w"
void BinaryPredicateFamilies__first_stock(void) {
	UnaryPredicateFamilies__stock(1);
	bp_family *f;
	LOOP_OVER(f, bp_family)
		VOID_METHOD_CALL(f, STOCK_BPF_MTID, 1);
}

#line 45 "services/calculus-module/Chapter 3/Binary Predicate Families.w"
void BinaryPredicateFamilies__second_stock(void) {
	UnaryPredicateFamilies__stock(2);
	bp_family *f;
	LOOP_OVER(f, bp_family)
		VOID_METHOD_CALL(f, STOCK_BPF_MTID, 2);
}

#line 61 "services/calculus-module/Chapter 3/Binary Predicate Families.w"
int BinaryPredicateFamilies__typecheck(binary_predicate *bp, pcalc_term *terms,
	kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {
	int rv = DECLINE_TO_MATCH;
	INT_METHOD_CALL(rv, bp->relation_family, TYPECHECK_BPF_MTID, bp, terms,
		kinds_of_terms, kinds_required, tck);
	return rv;
}

#line 79 "services/calculus-module/Chapter 3/Binary Predicate Families.w"
int BinaryPredicateFamilies__assert(binary_predicate *bp,
	TERM_DOMAIN_CALCULUS_TYPE *subj0, parse_node *spec0,
	TERM_DOMAIN_CALCULUS_TYPE *subj1, parse_node *spec1) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, bp->relation_family, ASSERT_BPF_MTID, bp, subj0, spec0, subj1, spec1);
	return rv;
}

#line 110 "services/calculus-module/Chapter 3/Binary Predicate Families.w"
i6_schema *BinaryPredicateFamilies__get_schema(int task, binary_predicate *bp,
	annotated_i6_schema *asch) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, bp->relation_family, SCHEMA_BPF_MTID, task, bp, asch);
	if ((rv == FALSE) && (task)) asch->schema = bp->task_functions[task];
	return asch->schema;
}

#line 127 "services/calculus-module/Chapter 3/Binary Predicate Families.w"
void BinaryPredicateFamilies__describe_for_problems(OUTPUT_STREAM, binary_predicate *bp) {
	int success = FALSE;
	INT_METHOD_CALL(success, bp->relation_family, DESCRIBE_FOR_PROBLEMS_BPF_MTID, OUT, bp);
	if (success == NOT_APPLICABLE) return;
	if (success == FALSE) {
		if (WordAssemblages__nonempty(bp->relation_name)) WRITE("the %A", &(bp->relation_name));
		else WRITE("a");
		WRITE(" relation");
	}
	kind *K0 = BinaryPredicates__term_kind(bp, 0); if (K0 == NULL) K0 = K_object;
	kind *K1 = BinaryPredicates__term_kind(bp, 1); if (K1 == NULL) K1 = K_object;
	WRITE(" (between ");
	if (Kinds__eq(K0, K1)) {
		Kinds__Textual__write_plural(OUT, K0);
	} else {
		Kinds__Textual__write_articled(OUT, K0);
		WRITE(" and ");
		Kinds__Textual__write_articled(OUT, K1);
	}
	WRITE(")");
}

#line 158 "services/calculus-module/Chapter 3/Binary Predicate Families.w"
void BinaryPredicateFamilies__describe_for_index(OUTPUT_STREAM, binary_predicate *bp) {
	VOID_METHOD_CALL(bp->relation_family, DESCRIBE_FOR_INDEX_BPF_MTID, OUT, bp);
}

#line 34 "services/calculus-module/Chapter 3/Binary Predicate Term Details.w"
bp_term_details BPTerms__new(TERM_DOMAIN_CALCULUS_TYPE *infs) {
	bp_term_details bptd;
	bptd.called_name = EMPTY_WORDING;
	bptd.function_of_other = NULL;
	bptd.implies_infs = infs;
	bptd.implies_kind = NULL;
	bptd.index_term_as = NULL;
	return bptd;
}

#line 44 "services/calculus-module/Chapter 3/Binary Predicate Term Details.w"
bp_term_details BPTerms__new_kind(kind *K) {
	bp_term_details bptd;
	bptd.called_name = EMPTY_WORDING;
	bptd.function_of_other = NULL;
	bptd.implies_infs = NULL;
	bptd.implies_kind = K;
	bptd.index_term_as = NULL;
	return bptd;
}

#line 57 "services/calculus-module/Chapter 3/Binary Predicate Term Details.w"
bp_term_details BPTerms__new_full(TERM_DOMAIN_CALCULUS_TYPE *infs,
	kind *K, wording CW, i6_schema *f) {
	bp_term_details bptd = BPTerms__new(infs);
	bptd.implies_kind = K;
	bptd.called_name = CW;
	bptd.function_of_other = f;
	return bptd;
}

#line 70 "services/calculus-module/Chapter 3/Binary Predicate Term Details.w"
void BPTerms__set_domain(bp_term_details *bptd, kind *K) {
	if (bptd == NULL) internal_error("no BPTD");
	bptd->implies_kind = K;
	bptd->implies_infs = TERM_DOMAIN_FROM_KIND_FUNCTION(K);
}

#line 114 "services/calculus-module/Chapter 3/Binary Predicate Term Details.w"
void BPTerms__set_function(bp_term_details *bptd, i6_schema *f) {
	if (bptd == NULL) internal_error("no BPTD");
	bptd->function_of_other = f;
}

#line 119 "services/calculus-module/Chapter 3/Binary Predicate Term Details.w"
i6_schema *BPTerms__get_function(bp_term_details *bptd) {
	if (bptd == NULL) internal_error("no BPTD");
	return bptd->function_of_other;
}

#line 127 "services/calculus-module/Chapter 3/Binary Predicate Term Details.w"
kind *BPTerms__kind(bp_term_details *bptd) {
	if (bptd == NULL) return NULL;
	if (bptd->implies_kind) return bptd->implies_kind;
	return TERM_DOMAIN_TO_KIND_FUNCTION(bptd->implies_infs);
}

#line 136 "services/calculus-module/Chapter 3/Binary Predicate Term Details.w"
void BPTerms__index(OUTPUT_STREAM, bp_term_details *bptd) {
	if (bptd->index_term_as) { WRITE("%s", bptd->index_term_as); return; }
	wording W = EMPTY_WORDING;
	if (bptd->implies_infs) W = TERM_DOMAIN_WORDING_FUNCTION(bptd->implies_infs);
	if (Wordings__nonempty(W)) WRITE("%W", W); else WRITE("--");
}

#line 109 "services/calculus-module/Chapter 3/Binary Predicates.w"
kind *BinaryPredicates__kind(binary_predicate *bp) {
	if (bp == R_equality) return Kinds__binary_con(CON_relation, K_value, K_value);
	if (bp == R_empty) return Kinds__binary_con(CON_relation, K_value, K_value);
	kind *K0 = BinaryPredicates__term_kind(bp, 0);
	kind *K1 = BinaryPredicates__term_kind(bp, 1);
	if (K0 == NULL) K0 = K_object;
	if (K1 == NULL) K1 = K_object;
	return Kinds__binary_con(CON_relation, K0, K1);
}

#line 122 "services/calculus-module/Chapter 3/Binary Predicates.w"
kind *BinaryPredicates__term_kind(binary_predicate *bp, int t) {
	if (bp == NULL) internal_error("tried to find kind of null relation");
	return BPTerms__kind(&(bp->term_details[t]));
}
i6_schema *BinaryPredicates__get_term_as_fn_of_other(binary_predicate *bp, int t) {
	if (bp == NULL) internal_error("tried to find function of null relation");
	return bp->term_details[t].function_of_other;
}

#line 134 "services/calculus-module/Chapter 3/Binary Predicates.w"
void BinaryPredicates__set_index_details(binary_predicate *bp, char *left, char *right) {
	if (left) {
		bp->term_details[0].index_term_as = left;
		bp->reversal->term_details[1].index_term_as = left;
	}
	if (right) {
		bp->term_details[1].index_term_as = right;
		bp->reversal->term_details[0].index_term_as = right;
	}
}

#line 151 "services/calculus-module/Chapter 3/Binary Predicates.w"
binary_predicate *BinaryPredicates__make_equality(bp_family *family, word_assemblage WA) {
	binary_predicate *bp = BinaryPredicates__make_single(family,
		BPTerms__new(NULL), BPTerms__new(NULL),
		TL_IS_5162, NULL, NULL, WA);
	bp->reversal = bp; bp->right_way_round = TRUE;
	#ifdef BINARY_PREDICATE_CREATED_CALCULUS_CALLBACK
	BINARY_PREDICATE_CREATED_CALCULUS_CALLBACK(bp, WA);
	#endif
	return bp;
}

#line 169 "services/calculus-module/Chapter 3/Binary Predicates.w"
binary_predicate *BinaryPredicates__make_pair(bp_family *family,
	bp_term_details left_term, bp_term_details right_term,
	text_stream *name, text_stream *namer,
	i6_schema *mtf, i6_schema *tf, word_assemblage source_name) {
	binary_predicate *bp, *bpr;
	TEMPORARY_TEXT(n)
	TEMPORARY_TEXT(nr)
	Str__copy(n, name);
	if (Str__len(n) == 0) WRITE_TO(n, "nameless");
	Str__copy(nr, namer);
	if (Str__len(nr) == 0) WRITE_TO(nr, "%S-r", n);

	bp  = BinaryPredicates__make_single(family, left_term, right_term, n,
		mtf, tf, source_name);
	bpr = BinaryPredicates__make_single(family, right_term, left_term, nr,
		NULL, NULL, WordAssemblages__lit_0());

	bp->reversal = bpr; bpr->reversal = bp;
	bp->right_way_round = TRUE; bpr->right_way_round = FALSE;

	if (WordAssemblages__nonempty(source_name)) {
		#ifdef BINARY_PREDICATE_CREATED_CALCULUS_CALLBACK
		BINARY_PREDICATE_CREATED_CALCULUS_CALLBACK(bp, source_name);
		#endif
	}

	return bp;
}

#line 206 "services/calculus-module/Chapter 3/Binary Predicates.w"
binary_predicate *BinaryPredicates__make_single(bp_family *family,
	bp_term_details left_term, bp_term_details right_term,
	text_stream *name, i6_schema *mtf, i6_schema *tf, word_assemblage rn) {
	binary_predicate *bp = CREATE(binary_predicate);
	bp->relation_family = family;
	bp->relation_name = rn;
	bp->bp_created_at = current_sentence;
	bp->debugging_log_name = Str__duplicate(name);

	bp->term_details[0] = left_term; bp->term_details[1] = right_term;

	

	
	bp->task_functions[0] = NULL; 
	bp->task_functions[TEST_ATOM_TASK] = tf;
	bp->task_functions[NOW_ATOM_TRUE_TASK] = mtf;
	bp->task_functions[NOW_ATOM_FALSE_TASK] = NULL;
	bp->loop_parent_optimisation_proviso = NULL;
	bp->loop_parent_optimisation_ranger = NULL;

	
	#ifdef CORE_MODULE
	bp->knowledge_about_bp = RelationSubjects__new(bp);
	#endif
	#ifndef CORE_MODULE
	bp->knowledge_about_bp = NULL;
	#endif

	
	bp->family_specific = NULL_GENERAL_POINTER;

	#ifdef CORE_MODULE
	bp->compilation_data = RTRelations__new_compilation_data(bp);
	#endif

	return bp;
}

#line 248 "services/calculus-module/Chapter 3/Binary Predicates.w"
void BinaryPredicates__log_term_details(bp_term_details *bptd, int i) {
	LOG("  function(%d): $i\n", i, bptd->function_of_other);
	if (Wordings__nonempty(bptd->called_name)) LOG("  term %d is '%W'\n", i, bptd->called_name);
	if (bptd->implies_infs) {
		wording W = TERM_DOMAIN_WORDING_FUNCTION(bptd->implies_infs);
		if (Wordings__nonempty(W)) LOG("  term %d has domain %W\n", i, W);
	}
}

#line 257 "services/calculus-module/Chapter 3/Binary Predicates.w"
void BinaryPredicates__log(binary_predicate *bp) {
	if (bp == NULL) { LOG("<null-BP>\n"); return; }
	#ifdef CORE_MODULE
	LOG("BP%d <%S> - %s way round - %s\n",
		bp->allocation_id, bp->debugging_log_name, bp->right_way_round?"right":"wrong",
		ExplicitRelations__form_to_text(bp));
	#endif
	#ifndef CORE_MODULE
	LOG("BP%d <%S> - %s way round\n",
		bp->allocation_id, bp->debugging_log_name, bp->right_way_round?"right":"wrong");
	#endif
	for (int i=0; i<2; i++) BinaryPredicates__log_term_details(&bp->term_details[i], i);
	LOG("  test: $i\n", bp->task_functions[TEST_ATOM_TASK]);
	LOG("  make true: $i\n", bp->task_functions[NOW_ATOM_TRUE_TASK]);
	LOG("  make false: $i\n", bp->task_functions[NOW_ATOM_FALSE_TASK]);
}

#line 274 "services/calculus-module/Chapter 3/Binary Predicates.w"
int relation_name_NTMR(wording W, int *X, void **XP) {

#line 282 "services/calculus-module/Chapter 3/Binary Predicates.w"
	binary_predicate *bp;
	LOOP_OVER(bp, binary_predicate)
		if (WordAssemblages__compare_with_wording(&(bp->relation_name), W)) {
			*XP = bp;; return TRUE;
		}
	return FALSE;;
}

#line 291 "services/calculus-module/Chapter 3/Binary Predicates.w"
text_stream *BinaryPredicates__get_log_name(binary_predicate *bp) {
	return bp->debugging_log_name;
}

#line 298 "services/calculus-module/Chapter 3/Binary Predicates.w"
parse_node *BinaryPredicates__get_bp_created_at(binary_predicate *bp) {
	return bp->bp_created_at;
}

#line 305 "services/calculus-module/Chapter 3/Binary Predicates.w"
binary_predicate *BinaryPredicates__get_reversal(binary_predicate *bp) {
	if (bp == NULL) internal_error("tried to find reversal of null relation");
	return bp->reversal;
}
int BinaryPredicates__is_the_wrong_way_round(binary_predicate *bp) {
	if ((bp) && (bp->right_way_round == FALSE)) return TRUE;
	return FALSE;
}

#line 317 "services/calculus-module/Chapter 3/Binary Predicates.w"
i6_schema *BinaryPredicates__get_test_function(binary_predicate *bp) {
	return bp->task_functions[TEST_ATOM_TASK];
}
int BinaryPredicates__can_be_made_true_at_runtime(binary_predicate *bp) {
	if ((bp->task_functions[NOW_ATOM_TRUE_TASK]) ||
		(bp->reversal->task_functions[NOW_ATOM_TRUE_TASK])) return TRUE;
	return FALSE;
}

#line 337 "services/calculus-module/Chapter 3/Binary Predicates.w"
int BinaryPredicates__write_optimised_loop_schema(i6_schema *sch, binary_predicate *bp) {
	if (bp == NULL) return FALSE;
	
{
#line 350 "services/calculus-module/Chapter 3/Binary Predicates.w"
	if (bp->loop_parent_optimisation_ranger) {
		Calculus__Schemas__modify(sch,
			"for (*1=%s(*2): *1: *1=%s(*2,*1))",
			bp->loop_parent_optimisation_ranger,
			bp->loop_parent_optimisation_ranger);
		return TRUE;
	}

}
#line 339 "services/calculus-module/Chapter 3/Binary Predicates.w"
;
	
{
#line 367 "services/calculus-module/Chapter 3/Binary Predicates.w"
	if (bp->loop_parent_optimisation_proviso) {
		Calculus__Schemas__modify(sch,
			"objectloop (*1 in *2) if (%s(*1)==parent(*1))",
			bp->loop_parent_optimisation_proviso);
		return TRUE;
	}

}
#line 340 "services/calculus-module/Chapter 3/Binary Predicates.w"
;
	return FALSE;
}

#line 25 "services/calculus-module/Chapter 3/The Equality Relation.w"
void Calculus__Equality__start(void) {
	equality_bp_family = BinaryPredicateFamilies__new();
	METHOD_ADD(equality_bp_family, STOCK_BPF_MTID,
		Calculus__Equality__stock);
	METHOD_ADD(equality_bp_family, DESCRIBE_FOR_PROBLEMS_BPF_MTID,
		Calculus__Equality__describe_for_problems);
	METHOD_ADD(equality_bp_family, DESCRIBE_FOR_INDEX_BPF_MTID,
		Calculus__Equality__describe_for_index);

	spatial_bp_family = BinaryPredicateFamilies__new();
	#ifndef IF_MODULE
	METHOD_ADD(spatial_bp_family, STOCK_BPF_MTID,
		Calculus__Equality__stock_spatial);
	#endif

	dialogue_bp_family = BinaryPredicateFamilies__new();

	empty_bp_family = BinaryPredicateFamilies__new();
	METHOD_ADD(empty_bp_family, STOCK_BPF_MTID,
		Calculus__Equality__stock_empty);
	METHOD_ADD(empty_bp_family, DESCRIBE_FOR_PROBLEMS_BPF_MTID,
		Calculus__Equality__describe_empty_for_problems);
	METHOD_ADD(empty_bp_family, DESCRIBE_FOR_INDEX_BPF_MTID,
		Calculus__Equality__describe_empty_for_index);
}

#line 55 "services/calculus-module/Chapter 3/The Equality Relation.w"
void Calculus__Equality__stock(bp_family *self, int n) {
	if (n == 1) {
		R_equality = BinaryPredicates__make_equality(equality_bp_family,
			PreformUtilities__wording(relation_names_NTM, EQUALITY_RELATION_NAME));
		BinaryPredicates__set_index_details(R_equality, "value", "value");
	}
}

#line 63 "services/calculus-module/Chapter 3/The Equality Relation.w"
void Calculus__Equality__stock_spatial(bp_family *self, int n) {
	if (n == 1) {
		a_has_b_predicate =
			BinaryPredicates__make_pair(spatial_bp_family,
				BPTerms__new_full(NULL, NULL, EMPTY_WORDING, NULL),
				BPTerms__new(NULL),
				TL_IS_5163, TL_IS_5164,
				NULL, NULL,
				PreformUtilities__wording(relation_names_NTM, POSSESSION_RELATION_NAME));
	}
}

#line 75 "services/calculus-module/Chapter 3/The Equality Relation.w"
void Calculus__Equality__stock_empty(bp_family *self, int n) {
	if (n == 1) {
		R_empty = BinaryPredicates__make_equality(empty_bp_family,
			PreformUtilities__wording(relation_names_NTM, EMPTY_RELATION_NAME));
		BinaryPredicates__set_index_details(R_equality, "value", "value");
	}
}

#line 86 "services/calculus-module/Chapter 3/The Equality Relation.w"
int Calculus__Equality__describe_for_problems(bp_family *self, OUTPUT_STREAM,
	binary_predicate *bp) {
	return FALSE;
}
void Calculus__Equality__describe_for_index(bp_family *self, OUTPUT_STREAM,
	binary_predicate *bp) {
	WRITE("equality");
}
int Calculus__Equality__describe_empty_for_problems(bp_family *self, OUTPUT_STREAM,
	binary_predicate *bp) {
	return FALSE;
}
void Calculus__Equality__describe_empty_for_index(bp_family *self, OUTPUT_STREAM,
	binary_predicate *bp) {
	WRITE("never-holding");
}

#line 65 "services/calculus-module/Chapter 3/Compilation Schemas.w"
annotated_i6_schema Calculus__Schemas__blank_asch(void) {
	annotated_i6_schema asch;
	asch.schema = Calculus__Schemas__new(" ");
	asch.negate_schema = FALSE;
	asch.pt0 = Terms__new_variable(0);
	asch.pt1 = Terms__new_variable(0);
	asch.involves_action_variables = FALSE;
	return asch;
}

#line 95 "services/calculus-module/Chapter 3/Compilation Schemas.w"
int unique_qi_counter = 0; 

#line 97 "services/calculus-module/Chapter 3/Compilation Schemas.w"
i6_schema *Calculus__Schemas__new(char *fmt, ...) {
	va_list ap; 
	i6_schema *sch = CREATE(i6_schema);
	sch->prototype = Streams__new_buffer(TYPICAL_I6_SCHEMA_LENGTH, sch->prototype_storage);
	sch->no_quoted_inames = 0;
	text_stream *OUT = &(sch->prototype);
	
{
#line 145 "services/calculus-module/Chapter 3/Compilation Schemas.w"
	char *p;
	va_start(ap, fmt); 
	for (p = fmt; *p; p++) {
		switch (*p) {
			case '%': 
{
#line 165 "services/calculus-module/Chapter 3/Compilation Schemas.w"
	p++;
	switch (*p) {
		case 'd': WRITE("%d", va_arg(ap, int)); break;
		case 'k':
			#ifdef CORE_MODULE
			RTKindIDs__write_weak_identifier(OUT, va_arg(ap, kind *));
			#endif
			break;
		case 'L':
			#ifdef CORE_MODULE
			WRITE("%~L", va_arg(ap, local_variable *)); break;
			#endif
			break;
		case 'n': {
			int N = sch->no_quoted_inames++;
			if (N >= 2) internal_error("too many inter_name quotes");
			#ifdef CORE_MODULE
			sch->quoted_inames[N] = (inter_name *) va_arg(ap, inter_name *);
			#endif
			WRITE("QUOTED_INAME_%d_%08x", N, unique_qi_counter++);
			break;
		}
		case 'N': WRITE("%N", va_arg(ap, int)); break;
		case 's': WRITE("%s", va_arg(ap, char *)); break;
		case 'S': WRITE("%S", va_arg(ap, text_stream *)); break;
		case '%': PUT('%'); break;
		default:
			fprintf(stderr, "*** Bad schema format: <%s> ***\n", fmt);
			internal_error("Unknown % string escape in schema format");
	}

}
#line 149 "services/calculus-module/Chapter 3/Compilation Schemas.w"
; break;
			default: PUT((inchar32_t) *p); break;
		}
	}

}
#line 103 "services/calculus-module/Chapter 3/Compilation Schemas.w"
;
	va_end(ap); 
	#ifdef CORE_MODULE
	sch->compiled = ParsingSchemas__from_i6s(&(sch->prototype),
		sch->no_quoted_inames, (void **) sch->quoted_inames);
	#endif
	return sch;
}

#line 115 "services/calculus-module/Chapter 3/Compilation Schemas.w"
void Calculus__Schemas__modify(i6_schema *sch, char *fmt, ...) {
	va_list ap; 
	sch->prototype = Streams__new_buffer(TYPICAL_I6_SCHEMA_LENGTH, sch->prototype_storage);
	sch->no_quoted_inames = 0;
	text_stream *OUT = &(sch->prototype);
	
{
#line 145 "services/calculus-module/Chapter 3/Compilation Schemas.w"
	char *p;
	va_start(ap, fmt); 
	for (p = fmt; *p; p++) {
		switch (*p) {
			case '%': 
{
#line 165 "services/calculus-module/Chapter 3/Compilation Schemas.w"
	p++;
	switch (*p) {
		case 'd': WRITE("%d", va_arg(ap, int)); break;
		case 'k':
			#ifdef CORE_MODULE
			RTKindIDs__write_weak_identifier(OUT, va_arg(ap, kind *));
			#endif
			break;
		case 'L':
			#ifdef CORE_MODULE
			WRITE("%~L", va_arg(ap, local_variable *)); break;
			#endif
			break;
		case 'n': {
			int N = sch->no_quoted_inames++;
			if (N >= 2) internal_error("too many inter_name quotes");
			#ifdef CORE_MODULE
			sch->quoted_inames[N] = (inter_name *) va_arg(ap, inter_name *);
			#endif
			WRITE("QUOTED_INAME_%d_%08x", N, unique_qi_counter++);
			break;
		}
		case 'N': WRITE("%N", va_arg(ap, int)); break;
		case 's': WRITE("%s", va_arg(ap, char *)); break;
		case 'S': WRITE("%S", va_arg(ap, text_stream *)); break;
		case '%': PUT('%'); break;
		default:
			fprintf(stderr, "*** Bad schema format: <%s> ***\n", fmt);
			internal_error("Unknown % string escape in schema format");
	}

}
#line 149 "services/calculus-module/Chapter 3/Compilation Schemas.w"
; break;
			default: PUT((inchar32_t) *p); break;
		}
	}

}
#line 120 "services/calculus-module/Chapter 3/Compilation Schemas.w"
;
	va_end(ap); 
	#ifdef CORE_MODULE
	sch->compiled = ParsingSchemas__from_i6s(&(sch->prototype),
		sch->no_quoted_inames, (void **) sch->quoted_inames);
	#endif
}

#line 131 "services/calculus-module/Chapter 3/Compilation Schemas.w"
void Calculus__Schemas__append(i6_schema *sch, char *fmt, ...) {
	va_list ap; 
	text_stream *OUT = &(sch->prototype);
	
{
#line 145 "services/calculus-module/Chapter 3/Compilation Schemas.w"
	char *p;
	va_start(ap, fmt); 
	for (p = fmt; *p; p++) {
		switch (*p) {
			case '%': 
{
#line 165 "services/calculus-module/Chapter 3/Compilation Schemas.w"
	p++;
	switch (*p) {
		case 'd': WRITE("%d", va_arg(ap, int)); break;
		case 'k':
			#ifdef CORE_MODULE
			RTKindIDs__write_weak_identifier(OUT, va_arg(ap, kind *));
			#endif
			break;
		case 'L':
			#ifdef CORE_MODULE
			WRITE("%~L", va_arg(ap, local_variable *)); break;
			#endif
			break;
		case 'n': {
			int N = sch->no_quoted_inames++;
			if (N >= 2) internal_error("too many inter_name quotes");
			#ifdef CORE_MODULE
			sch->quoted_inames[N] = (inter_name *) va_arg(ap, inter_name *);
			#endif
			WRITE("QUOTED_INAME_%d_%08x", N, unique_qi_counter++);
			break;
		}
		case 'N': WRITE("%N", va_arg(ap, int)); break;
		case 's': WRITE("%s", va_arg(ap, char *)); break;
		case 'S': WRITE("%S", va_arg(ap, text_stream *)); break;
		case '%': PUT('%'); break;
		default:
			fprintf(stderr, "*** Bad schema format: <%s> ***\n", fmt);
			internal_error("Unknown % string escape in schema format");
	}

}
#line 149 "services/calculus-module/Chapter 3/Compilation Schemas.w"
; break;
			default: PUT((inchar32_t) *p); break;
		}
	}

}
#line 134 "services/calculus-module/Chapter 3/Compilation Schemas.w"
;
	va_end(ap); 
	#ifdef CORE_MODULE
	sch->compiled = ParsingSchemas__from_i6s(&(sch->prototype),
		sch->no_quoted_inames, (void **) sch->quoted_inames);
	#endif
}

#line 200 "services/calculus-module/Chapter 3/Compilation Schemas.w"
int Calculus__Schemas__empty(i6_schema *sch) {
	if (sch == NULL) return TRUE;
	if (Str__len(&(sch->prototype)) == 0) return TRUE;
	return FALSE;
}

#line 210 "services/calculus-module/Chapter 3/Compilation Schemas.w"
void Calculus__Schemas__log(i6_schema *sch) {
	Calculus__Schemas__write(DL, sch);
}

#line 214 "services/calculus-module/Chapter 3/Compilation Schemas.w"
void Calculus__Schemas__write(OUTPUT_STREAM, i6_schema *sch) {
	if (sch == NULL) WRITE("<null schema>");
	else WRITE("<schema: %S>", &(sch->prototype));
}

#line 219 "services/calculus-module/Chapter 3/Compilation Schemas.w"
void Calculus__Schemas__log_applied(i6_schema *sch, pcalc_term *pt1) {
	Calculus__Schemas__write_applied(DL, sch, pt1);
}

#line 223 "services/calculus-module/Chapter 3/Compilation Schemas.w"
void Calculus__Schemas__write_applied(OUTPUT_STREAM, i6_schema *sch, pcalc_term *pt1) {
	if (sch == NULL) { WRITE("<null schema>"); return; }
	else {
		WRITE("<%S : ", &(sch->prototype));
		Terms__write(OUT, pt1);
		WRITE(">");
	}
}

#line 65 "services/calculus-module/Chapter 4/Terms.w"
pcalc_term Terms__new_variable(int v) {
	pcalc_term pt; 
{
#line 90 "services/calculus-module/Chapter 4/Terms.w"
	pt.variable = -1;
	pt.constant = NULL;
	pt.function = NULL;
	pt.cinder = -1; 
	pt.term_checked_as_kind = NULL;

}
#line 66 "services/calculus-module/Chapter 4/Terms.w"
;
	if ((v < 0) || (v >= 26)) internal_error("bad variable term created");
	pt.variable = v;
	return pt;
}

#line 72 "services/calculus-module/Chapter 4/Terms.w"
pcalc_term Terms__new_constant(parse_node *c) {
	pcalc_term pt; 
{
#line 90 "services/calculus-module/Chapter 4/Terms.w"
	pt.variable = -1;
	pt.constant = NULL;
	pt.function = NULL;
	pt.cinder = -1; 
	pt.term_checked_as_kind = NULL;

}
#line 73 "services/calculus-module/Chapter 4/Terms.w"
;
	pt.constant = c;
	return pt;
}

#line 78 "services/calculus-module/Chapter 4/Terms.w"
pcalc_term Terms__new_function(struct binary_predicate *bp, pcalc_term ptof, int t) {
	if ((t < 0) || (t >= MAX_ATOM_ARITY)) internal_error("term out of range");
	pcalc_term pt; 
{
#line 90 "services/calculus-module/Chapter 4/Terms.w"
	pt.variable = -1;
	pt.constant = NULL;
	pt.function = NULL;
	pt.cinder = -1; 
	pt.term_checked_as_kind = NULL;

}
#line 80 "services/calculus-module/Chapter 4/Terms.w"
;
	pcalc_func *pf = CREATE(pcalc_func);
	pf->bp = bp; pf->fn_of = ptof; pf->from_term = t;
	pt.function = pf;
	return pt;
}

#line 99 "services/calculus-module/Chapter 4/Terms.w"
pcalc_term Terms__copy(pcalc_term pt) {
	if (pt.constant) pt.constant = Node__duplicate(pt.constant);
	if (pt.function) pt = Terms__new_function(pt.function->bp,
		Terms__copy(pt.function->fn_of), pt.function->from_term);
	return pt;
}

#line 127 "services/calculus-module/Chapter 4/Terms.w"
inchar32_t *pcalc_vars = U"xyzabcdefghijklmnopqrstuvw";

#line 134 "services/calculus-module/Chapter 4/Terms.w"
parse_node *Terms__constant_underlying(pcalc_term *t) {
	if (t == NULL) internal_error("null term");
	if (t->constant) return t->constant;
	if (t->function) return Terms__constant_underlying(&(t->function->fn_of));
	return NULL;
}

#line 141 "services/calculus-module/Chapter 4/Terms.w"
int Terms__variable_underlying(pcalc_term *t) {
	if (t == NULL) internal_error("null term");
	if (t->variable >= 0) return t->variable;
	if (t->function) return Terms__variable_underlying(&(t->function->fn_of));
	return -1;
}

#if defined(CORE_MODULE)
#line 161 "services/calculus-module/Chapter 4/Terms.w"
pcalc_term Terms__adj_to_noun_conversion(unary_predicate *tr) {
	adjective *aph = AdjectivalPredicates__to_adjective(tr);
	instance *I = AdjectiveAmbiguity__has_enumerative_meaning(aph);
	if (I) return Terms__new_constant(Rvalues__from_instance(I));
	property *prn = AdjectiveAmbiguity__has_either_or_property_meaning(aph, NULL);
	if (prn) return Terms__new_constant(Rvalues__from_property(prn));
	return Terms__new_variable(0);
}
#endif

#line 174 "services/calculus-module/Chapter 4/Terms.w"
unary_predicate *Terms__noun_to_adj_conversion(pcalc_term pt) {
	#ifdef CORE_MODULE
	parse_node *C = pt.constant;
	if (Node__is(C, CONSTANT_NT) == FALSE) return NULL;
	kind *K = Node__get_kind_of_value(C);
	if (Properties__property_with_same_name_as(K) == NULL) return NULL;
	if (Kinds__Behaviour__is_an_enumeration(K)) {
		instance *I = Node__get_constant_instance(C);
		return AdjectivalPredicates__new_up(Instances__as_adjective(I), TRUE);
	}
	#endif
	return NULL;
}

#line 194 "services/calculus-module/Chapter 4/Terms.w"
void Terms__log(pcalc_term *pt) {
	Terms__write(DL, pt);
}
void Terms__write(text_stream *OUT, pcalc_term *pt) {
	if (pt == NULL) {
		WRITE("<null-term>");
	} else if (pt->constant) {
		parse_node *C = pt->constant;
		if (pt->cinder >= 0) { WRITE("const_%d", pt->cinder); return; }
		if (Wordings__nonempty(Node__get_text(C))) { WRITE("'%W'", Node__get_text(C)); return; }
		#ifdef CORE_MODULE
		if (Node__is(C, CONSTANT_NT)) {
			instance *I = Rvalues__to_object_instance(C);
			if (I) { Instances__write(OUT, I); return; }
		}
		#endif
		Node__log_node(OUT, C);
	} else if (pt->function) {
		binary_predicate *bp = pt->function->bp;
		i6_schema *fn = BinaryPredicates__get_term_as_fn_of_other(bp, 1-pt->function->from_term);
		if (fn == NULL) internal_error("function of non-functional predicate");
		Calculus__Schemas__write_applied(OUT, fn, &(pt->function->fn_of));
	} else if (pt->variable >= 0) {
		int j = pt->variable;
		if (j<26) WRITE("%c", pcalc_vars[j]); else WRITE("<bad-var=%d>", j);
	} else {
		WRITE("<bad-term>");
	}
}

#line 40 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_opener(int element) {
	if ((element == NEGATION_OPEN_ATOM) || (element == DOMAIN_OPEN_ATOM))
		return TRUE;
	return FALSE;
}

#line 46 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_closer(int element) {
	if ((element == NEGATION_CLOSE_ATOM) || (element == DOMAIN_CLOSE_ATOM))
		return TRUE;
	return FALSE;
}

#line 52 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__counterpart(int element) {
	switch (element) {
		case NEGATION_OPEN_ATOM: return NEGATION_CLOSE_ATOM;
		case NEGATION_CLOSE_ATOM: return NEGATION_OPEN_ATOM;
		case DOMAIN_OPEN_ATOM: return DOMAIN_CLOSE_ATOM;
		case DOMAIN_CLOSE_ATOM: return DOMAIN_OPEN_ATOM;
		default: return 0;
	}
}

#line 65 "services/calculus-module/Chapter 4/Atomic Propositions.w"
pcalc_prop *Atoms__new(int element) {
	pcalc_prop *prop = CREATE(pcalc_prop);
	prop->next = NULL;
	prop->element = element;
	prop->arity = 0;
	prop->predicate = NULL_GENERAL_POINTER;
	prop->quant = NULL;
	prop->saved_bp = NULL;
	return prop;
}

#line 93 "services/calculus-module/Chapter 4/Atomic Propositions.w"
pcalc_prop *Atoms__QUANTIFIER_new(quantifier *quant, int v, int parameter) {
	pcalc_prop *prop = Atoms__new(QUANTIFIER_ATOM);
	prop->terms[prop->arity++] = Terms__new_variable(v);
	prop->quant = quant;
	prop->quantification_parameter = parameter;
	return prop;
}

#line 104 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_quantifier(pcalc_prop *prop) {
	if ((prop) && (prop->element == QUANTIFIER_ATOM)) return TRUE;
	return FALSE;
}

#line 109 "services/calculus-module/Chapter 4/Atomic Propositions.w"
quantifier *Atoms__get_quantifier(pcalc_prop *prop) {
	if ((prop) && (prop->element == QUANTIFIER_ATOM)) return prop->quant;
	return NULL;
}

#line 114 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__get_quantification_parameter(pcalc_prop *prop) {
	if ((prop) && (prop->element == QUANTIFIER_ATOM))
		return prop->quantification_parameter;
	return 0;
}

#line 120 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_existence_quantifier(pcalc_prop *prop) {
	if ((prop) && (prop->element == QUANTIFIER_ATOM) &&
		(prop->quant == exists_quantifier))
		return TRUE;
	return FALSE;
}

#line 127 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_nonexistence_quantifier(pcalc_prop *prop) {
	if ((prop) && (prop->element == QUANTIFIER_ATOM) &&
		(prop->quant == not_exists_quantifier))
		return TRUE;
	return FALSE;
}

#line 134 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_forall_quantifier(pcalc_prop *prop) {
	if ((prop) && (prop->element == QUANTIFIER_ATOM) &&
		(prop->quant == for_all_quantifier))
		return TRUE;
	return FALSE;
}

#line 141 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_notall_quantifier(pcalc_prop *prop) {
	if ((prop) && (prop->element == QUANTIFIER_ATOM) &&
		(prop->quant == not_for_all_quantifier))
		return TRUE;
	return FALSE;
}

#line 148 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_for_all_x(pcalc_prop *prop) {
	if ((Atoms__is_forall_quantifier(prop)) &&
		(prop->terms[0].variable == 0)) return TRUE;
	return FALSE;
}

#line 158 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_now_assertable_quantifier(pcalc_prop *prop) {
	if (prop->element != QUANTIFIER_ATOM) return FALSE;
	return Quantifiers__is_now_assertable(prop->quant);
}

#line 166 "services/calculus-module/Chapter 4/Atomic Propositions.w"
pcalc_prop *Atoms__unary_PREDICATE_new(unary_predicate *up, pcalc_term t) {
	pcalc_prop *prop = Atoms__new(PREDICATE_ATOM);
	prop->arity = 1;
	prop->terms[0] = t;
	prop->predicate = STORE_POINTER_unary_predicate(up);
	return prop;
}

#line 174 "services/calculus-module/Chapter 4/Atomic Propositions.w"
unary_predicate *Atoms__to_adjectival_usage(pcalc_prop *prop) {
	return RETRIEVE_POINTER_unary_predicate(prop->predicate);
}

#line 181 "services/calculus-module/Chapter 4/Atomic Propositions.w"
pcalc_prop *Atoms__binary_PREDICATE_new(binary_predicate *bp,
	pcalc_term pt1, pcalc_term pt2) {
	pcalc_prop *prop = Atoms__new(PREDICATE_ATOM);
	prop->arity = 2;
	prop->predicate = STORE_POINTER_binary_predicate(bp);
	prop->terms[0] = pt1; prop->terms[1] = pt2;
	return prop;
}

#line 190 "services/calculus-module/Chapter 4/Atomic Propositions.w"
binary_predicate *Atoms__is_binary_predicate(pcalc_prop *prop) {
	if (prop == NULL) return NULL;
	if (prop->element != PREDICATE_ATOM) return NULL;
	if (prop->arity != 2) return NULL;
	return RETRIEVE_POINTER_binary_predicate(prop->predicate);
}

#line 197 "services/calculus-module/Chapter 4/Atomic Propositions.w"
int Atoms__is_equality_predicate(pcalc_prop *prop) {
	binary_predicate *bp = Atoms__is_binary_predicate(prop);
	if (bp == R_equality) return TRUE;
	return FALSE;
}

#line 206 "services/calculus-module/Chapter 4/Atomic Propositions.w"
pcalc_prop *Atoms__prop_x_is_constant(parse_node *C) {
	return Atoms__binary_PREDICATE_new(R_equality,
		Terms__new_variable(0), Terms__new_constant(C));
}

#line 214 "services/calculus-module/Chapter 4/Atomic Propositions.w"
pcalc_term *Atoms__is_x_equals(pcalc_prop *prop) {
	if (Atoms__is_equality_predicate(prop) == FALSE) return NULL;
	if (prop->terms[0].variable != 0) return NULL;
	return &(prop->terms[1]);
}

#line 223 "services/calculus-module/Chapter 4/Atomic Propositions.w"
char *Atoms__validate(pcalc_prop *prop) {
	if (prop == NULL) return NULL;
	if (prop->arity > MAX_ATOM_ARITY) return "atom with overly large arity";
	if (prop->arity < 0) return "atom with negative arity";
	if (prop->arity == 0) {
		if (prop->element == PREDICATE_ATOM) return "predicate without terms";
		if (prop->element == QUANTIFIER_ATOM) return "quantifier without variable";
	} else {
		if ((prop->element != PREDICATE_ATOM) && (prop->arity != 1))
			return "unary atom with other than one term";
		if ((Atoms__is_closer(prop->element)) || (Atoms__is_opener(prop->element)))
			return "parentheses with terms";
	}
	if ((prop->element == QUANTIFIER_ATOM) && (prop->terms[0].variable == -1))
		return "missing variable in quantification";
	return NULL;
}

#line 245 "services/calculus-module/Chapter 4/Atomic Propositions.w"
void Atoms__log(pcalc_prop *prop) {
	Atoms__write(DL, prop);
}
void Atoms__write(text_stream *OUT, pcalc_prop *prop) {
	if (prop == NULL) { WRITE("<null-atom>"); return; }
	
{
#line 279 "services/calculus-module/Chapter 4/Atomic Propositions.w"
	if ((prop->element == PREDICATE_ATOM) && (prop->arity == 2) &&
		(RETRIEVE_POINTER_binary_predicate(prop->predicate) == R_equality)) {
		WRITE("(");
		Terms__write(OUT, &(prop->terms[0]));
		WRITE(" == ");
		Terms__write(OUT, &(prop->terms[1]));
		WRITE(")");
		return;
	}

}
#line 250 "services/calculus-module/Chapter 4/Atomic Propositions.w"
;
	switch(prop->element) {
		case PREDICATE_ATOM:
			switch(prop->arity) {
				case 1: 
{
#line 290 "services/calculus-module/Chapter 4/Atomic Propositions.w"
	unary_predicate *tr = RETRIEVE_POINTER_unary_predicate(prop->predicate);
	UnaryPredicateFamilies__log(OUT, tr);

}
#line 254 "services/calculus-module/Chapter 4/Atomic Propositions.w"
; break;
				case 2: 
{
#line 294 "services/calculus-module/Chapter 4/Atomic Propositions.w"
	binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(prop->predicate);
	if (bp == NULL) WRITE("?bad-bp?"); else WRITE("%S", BinaryPredicates__get_log_name(bp));

}
#line 255 "services/calculus-module/Chapter 4/Atomic Propositions.w"
; break;
				default: WRITE("?exotic-predicate-arity=%d?", prop->arity); break;
			}
			break;
		case QUANTIFIER_ATOM: {
			quantifier *quant = prop->quant;
			Quantifiers__log(OUT, quant, prop->quantification_parameter);
			WRITE(" ");
			break;
		}
		case NEGATION_OPEN_ATOM: WRITE("NOT<"); break;
		case NEGATION_CLOSE_ATOM: WRITE("NOT>"); break;
		case DOMAIN_OPEN_ATOM: WRITE("IN<"); break;
		case DOMAIN_CLOSE_ATOM: WRITE("IN>"); break;
		default: WRITE("?bad-atom?"); break;
	}
	if (prop->arity > 0) {
		if (prop->element != QUANTIFIER_ATOM) WRITE("(");
		
{
#line 298 "services/calculus-module/Chapter 4/Atomic Propositions.w"
	for (int t=0; t<prop->arity; t++) {
		if (t>0) WRITE(", ");
		Terms__write(OUT, &(prop->terms[t]));
	}

}
#line 273 "services/calculus-module/Chapter 4/Atomic Propositions.w"
;
		if (prop->element != QUANTIFIER_ATOM) WRITE(")");
	}
}

#line 50 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__implied_conjunction_between(pcalc_prop *p1, pcalc_prop *p2) {
	if ((p1 == NULL) || (p2 == NULL)) return FALSE;
	if (Atoms__is_opener(p1->element)) return FALSE;
	if (Atoms__is_closer(p2->element)) return FALSE;
	if (p1->element == QUANTIFIER_ATOM) return FALSE;
	if (p1->element == DOMAIN_CLOSE_ATOM) return FALSE;
	return TRUE;
}

#line 63 "services/calculus-module/Chapter 4/Propositions.w"
char *Propositions__debugging_log_text_between(pcalc_prop *p1, pcalc_prop *p2) {
	if ((p1 == NULL) || (p2 == NULL)) return "";
	if (p1->element == QUANTIFIER_ATOM) {
		if (p2->element == DOMAIN_OPEN_ATOM) return "";
		return ":";
	}
	if (p1->element == DOMAIN_CLOSE_ATOM) return ":";
	if (Propositions__implied_conjunction_between(p1, p2)) {
		if (Streams__I6_escapes_enabled(DL))
			return("&"); 
		return ("^");
	}
	return "";
}

#line 143 "services/calculus-module/Chapter 4/Propositions.w"
void Propositions__log(pcalc_prop *prop) {
	Propositions__write(DL, prop);
}
void Propositions__write(OUTPUT_STREAM, pcalc_prop *prop) {
	TRAVERSE_VARIABLE(p);
	WRITE("<< ");
	TRAVERSE_PROPOSITION(p, prop) {
		char *bridge = Propositions__debugging_log_text_between(p_prev, p);
		if (bridge[0]) WRITE("%s ", bridge);
		Atoms__write(OUT, p);
		WRITE(" ");
	}
	WRITE(">>");
}

#line 219 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__is_syntactically_valid(pcalc_prop *prop, text_stream *err) {
	TRAVERSE_VARIABLE(p);
	int groups_stack[MAX_PROPOSITION_GROUP_NESTING], group_sp = 0;
	TRAVERSE_PROPOSITION(p, prop) {
		
		char *v_err = Atoms__validate(p);
		if (v_err) { WRITE_TO(err, "atom error: %s", err); return FALSE; }
		
		if (Atoms__is_opener(p->element)) {
			if (group_sp >= MAX_PROPOSITION_GROUP_NESTING) {
				WRITE_TO(err, "group nesting too deep"); return FALSE;
			}
			groups_stack[group_sp++] = p->element;
		}
		if (Atoms__is_closer(p->element)) {
			if (group_sp <= 0) { WRITE_TO(err, "too many close groups"); return FALSE; }
			if (Atoms__counterpart(groups_stack[--group_sp]) != p->element) {
				WRITE_TO(err, "group open/close doesn't match"); return FALSE;
			}
		}
		
		if ((Atoms__is_quantifier(p_prev)) && (Atoms__is_existence_quantifier(p_prev) == FALSE)) {
			if (p->element != DOMAIN_OPEN_ATOM) {
				WRITE_TO(err, "quantifier without domain"); return FALSE;
			}
		} else {
			if (p->element == DOMAIN_OPEN_ATOM) {
				WRITE_TO(err, "domain without quantifier"); return FALSE;
			}
		}
		if ((p->next == NULL) &&
			(Atoms__is_quantifier(p)) && (Atoms__is_existence_quantifier(p) == FALSE)) {
			WRITE_TO(err, "nonexistential quantifier without domain"); return FALSE;
		}
	}
	
	if (group_sp != 0) { WRITE_TO(err, "%d group(s) open", group_sp); return FALSE; }
	return TRUE;
}

#line 269 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__is_complex(pcalc_prop *prop) {
	pcalc_prop *p;
	for (p = prop; p; p = p->next) {
		if (p->element == QUANTIFIER_ATOM) return TRUE;
		if (p->element == NEGATION_OPEN_ATOM) return TRUE;
		if (p->element == NEGATION_CLOSE_ATOM) return TRUE;
		if (p->element == DOMAIN_OPEN_ATOM) return TRUE;
		if (p->element == DOMAIN_CLOSE_ATOM) return TRUE;
		if ((p->element == PREDICATE_ATOM) && (p->arity == 2)) {
			if (Atoms__is_equality_predicate(p) == FALSE) return TRUE;
			if (!(((p->terms[0].variable == 0) && (p->terms[1].constant)) ||
				((p->terms[1].variable == 0) && (p->terms[0].constant)))) return TRUE;
		}
	}
	return FALSE;
}

#line 299 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__copy(pcalc_prop *original) {
	pcalc_prop *first = NULL, *last = NULL, *prop = original;
	while (prop) {
		pcalc_prop *copied_atom = Atoms__new(0);
		*copied_atom = *prop;
		for (int j=0; j<prop->arity; j++)
			copied_atom->terms[j] = Terms__copy(prop->terms[j]);
		copied_atom->next = NULL;
		if (first) last->next = copied_atom;
		else first = copied_atom;
		last = copied_atom;
		prop = prop->next;
	}
	return first;
}

#line 320 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__concatenate(pcalc_prop *existing_body, pcalc_prop *tail) {
	pcalc_prop *end = existing_body;
	if (end == NULL) return tail;
	int sc = 0;
	while (end && (end->next)) {
		if (sc++ == 100000) internal_error("malformed proposition");
		end = end->next;
	}
	end->next = tail;
	return existing_body;
}

#line 335 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__conjoin(pcalc_prop *existing_body, pcalc_prop *tail) {
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, existing_body)
		if (p == tail) {
			
{
#line 354 "services/calculus-module/Chapter 4/Propositions.w"
	LOG("Seriously misguided attempt to conjoin propositions:\n");
	LOG("Existing body: $D\n", existing_body);
	LOG("Tail:          $D\n", tail);

}
#line 339 "services/calculus-module/Chapter 4/Propositions.w"
;
			internal_error("conjoin proposition to a subset of itself");
		}
	TRAVERSE_PROPOSITION(p, tail)
		if (p == existing_body) {
			
{
#line 354 "services/calculus-module/Chapter 4/Propositions.w"
	LOG("Seriously misguided attempt to conjoin propositions:\n");
	LOG("Existing body: $D\n", existing_body);
	LOG("Tail:          $D\n", tail);

}
#line 344 "services/calculus-module/Chapter 4/Propositions.w"
;
			internal_error("conjoin proposition to a superset of itself");
		}

	Binding__renumber_bound(tail, existing_body, -1);
	existing_body = Propositions__concatenate(existing_body, tail);
	return existing_body;
}

#line 361 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__negate(pcalc_prop *prop) {
	return Propositions__concatenate(
		Atoms__new(NEGATION_OPEN_ATOM),
			Propositions__concatenate(
				prop,
				Atoms__new(NEGATION_CLOSE_ATOM)));
}

#line 369 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__quantify(quantifier *quant, int v, int parameter,
	pcalc_prop *domain, pcalc_prop *prop) {
	pcalc_prop *Q = Atoms__QUANTIFIER_new(quant, v, parameter);
	return Propositions__quantify_using(Q, domain, prop);
}

#line 375 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__quantify_using(pcalc_prop *Q, pcalc_prop *domain,
	pcalc_prop *prop) {
	if (domain)
		Q = Propositions__concatenate(
			Q,
			Propositions__concatenate(
				Atoms__new(DOMAIN_OPEN_ATOM),
				Propositions__concatenate(
					domain,
					Atoms__new(DOMAIN_CLOSE_ATOM))));
	return Propositions__concatenate(Q, prop);
}

#line 398 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__insert_atom(pcalc_prop *prop, pcalc_prop *position,
	pcalc_prop *new_atom) {
	if (position == NULL) {
		new_atom->next = prop;
		return new_atom;
	} else {
		if (prop == NULL) internal_error("inserting atom nowhere");
		new_atom->next = position->next;
		position->next = new_atom;
		return prop;
	}
}

#line 414 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__delete_atom(pcalc_prop *prop, pcalc_prop *position) {
	if (position == NULL) {
		if (prop == NULL) internal_error("deleting atom nowhere");
		return prop->next;
	} else {
		if (position->next == NULL) internal_error("deleting atom off end");
		position->next = position->next->next;
		return prop;
	}
}

#line 437 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__length(pcalc_prop *prop) {
	int n = 0;
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, prop) n++;
	return n;
}

#line 474 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__match(pcalc_prop *prop, int c, ...) {
	int outcome = TRUE;
	va_list ap; 
	va_start(ap, c); 
	for (int i = 0; i < c; i++) {
		int a = va_arg(ap, int);
		pcalc_prop **atom_p = va_arg(ap, pcalc_prop **);
		if (atom_p != NULL) *atom_p = prop;
		up_family *req_up = NULL;
		if (a == PREDICATE_ATOM) req_up = va_arg(ap, up_family *);
		switch (a) {
			case ANY_ATOM_HERE: if (prop == NULL) outcome = FALSE; break;
			case END_PROP_HERE: if (prop != NULL) outcome = FALSE; break;
			default: if (prop == NULL) outcome = FALSE;
				else if (prop->element != a) outcome = FALSE;
				else if (req_up) {
					if (prop->arity == 1) {
						unary_predicate *up =
							RETRIEVE_POINTER_unary_predicate(prop->predicate);
						if (up->family != req_up) outcome = FALSE;
					} else outcome = FALSE;
				}
				break;
		}
		if (prop) prop = prop->next;
	}
	va_end(ap); 
	return outcome;
}

#line 508 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__prop_seek_atom(pcalc_prop *prop, int atom_req, int arity_req) {
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, prop)
		if (((atom_req < 0) || (p->element == atom_req)) &&
			((arity_req < 0) || (p->arity == arity_req)))
				return p;
	return NULL;
}

#line 517 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__prop_seek_up_family(pcalc_prop *prop, up_family *f) {
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, prop)
		if ((p->element == PREDICATE_ATOM) && (p->arity == 1)) {
			unary_predicate *up = RETRIEVE_POINTER_unary_predicate(p->predicate);
			if (up->family == f) return p;
		}
	return NULL;
}

#line 530 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__contains_binary_predicate(pcalc_prop *prop) {
	if (Propositions__prop_seek_atom(prop, PREDICATE_ATOM, 2)) return TRUE; return FALSE;
}

#line 534 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__contains_quantifier(pcalc_prop *prop) {
	if (Propositions__prop_seek_atom(prop, QUANTIFIER_ATOM, -1)) return TRUE; return FALSE;
}

#line 538 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__composited_kind(pcalc_prop *prop) {
	pcalc_prop *k_atom = Propositions__prop_seek_up_family(prop, kind_up_family);
	if (KindPredicates__is_composited_atom(k_atom) == FALSE) k_atom = NULL;
	return k_atom;
}

#line 544 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__contains_nonexistence_quantifier(pcalc_prop *prop) {
	while ((prop = Propositions__prop_seek_atom(prop, QUANTIFIER_ATOM, 1)) != NULL) {
		quantifier *quant = prop->quant;
		if (quant != exists_quantifier) return TRUE;
		prop = prop->next;
	}
	return FALSE;
}

#line 557 "services/calculus-module/Chapter 4/Propositions.w"
kind *Propositions__describes_kind(pcalc_prop *prop) {
	pcalc_prop *p = prop;
	while ((p = Propositions__prop_seek_up_family(p, kind_up_family)) != NULL) {
		if (Terms__variable_underlying(&(p->terms[0])) == 0)
			return KindPredicates__get_kind(p);
		p = p->next;
	}
	parse_node *val = Propositions__describes_value(prop);
	if (val) return VALUE_TO_KIND_FUNCTION(val);
	return NULL;
}

#line 572 "services/calculus-module/Chapter 4/Propositions.w"
parse_node *Propositions__describes_value(pcalc_prop *prop) {
	pcalc_prop *p; int bl = 0;
	for (p = prop; p; p = p->next)
		switch (p->element) {
			case NEGATION_OPEN_ATOM: bl++; break;
			case NEGATION_CLOSE_ATOM: bl--; break;
			case DOMAIN_OPEN_ATOM: bl++; break;
			case DOMAIN_CLOSE_ATOM: bl--; break;
			default:
				if (bl == 0) {
					if (Atoms__is_equality_predicate(p)) {
						if ((p->terms[0].variable == 0) && (p->terms[1].constant))
							return p->terms[1].constant;
						if ((p->terms[1].variable == 0) && (p->terms[0].constant))
							return p->terms[0].constant;
					}
				}
				break;
		}
	return NULL;
}

#if defined(CORE_MODULE)
#line 598 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__contains_adjective(pcalc_prop *prop) {
	for (pcalc_prop *p = prop; p; p = p->next)
		if ((p->element == PREDICATE_ATOM) && (p->arity == 1)) {
			unary_predicate *up = RETRIEVE_POINTER_unary_predicate(p->predicate);
			if (up->family == adjectival_up_family)
				return TRUE;
		}
	return FALSE;
}
#endif

#if defined(CORE_MODULE)
#line 608 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__count_adjectives(pcalc_prop *prop) {
	int ac = 0;
	for (pcalc_prop *p = prop; p; p = p->next)
		if ((p->element == PREDICATE_ATOM) && (p->arity == 1) &&
			(Terms__variable_underlying(&(p->terms[0])) == 0)) {
			unary_predicate *up = RETRIEVE_POINTER_unary_predicate(p->predicate);
			if (up->family == adjectival_up_family) ac++;
		}
	return ac;
}
#endif

#line 624 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_term Propositions__get_first_cited_term(pcalc_prop *prop) {
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, prop)
		if (p->arity > 0)
			return p->terms[0];
	internal_error("Propositions__get_first_cited_term on termless proposition");
	return Terms__new_variable(0); 
}

#if defined(CORE_MODULE)
#line 641 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_term Propositions__convert_adj_to_noun(pcalc_prop *prop) {
	pcalc_term pct = Terms__new_variable(0);
	if (prop == NULL) return pct;
	if (Atoms__is_existence_quantifier(prop)) prop = prop->next;
	if (prop == NULL) return pct;
	if (prop->next != NULL) return pct;
	if ((prop->element == PREDICATE_ATOM) && (prop->arity == 1)) {
 		unary_predicate *up = RETRIEVE_POINTER_unary_predicate(prop->predicate);
 		if (up->family == adjectival_up_family)
			return Terms__adj_to_noun_conversion(up);
	}
	if (KindPredicates__is_kind_atom(prop)) {
 		kind *K = KindPredicates__get_kind(prop);
 		property *pname = Properties__property_with_same_name_as(K);
		if (pname) return Terms__new_constant(Rvalues__from_property(pname));
	}
	return pct;
}
#endif

#if defined(CORE_MODULE)
#line 666 "services/calculus-module/Chapter 4/Propositions.w"
unary_predicate *Propositions__first_unary_predicate(pcalc_prop *prop, pcalc_prop **ppp) {
	prop = Propositions__prop_seek_up_family(prop, adjectival_up_family);
	if (ppp) *ppp = prop;
	if (prop == NULL) return NULL;
	return Atoms__to_adjectival_usage(prop);
}
#endif

#if defined(CORE_MODULE)
#line 673 "services/calculus-module/Chapter 4/Propositions.w"
unary_predicate *Propositions__next_unary_predicate(pcalc_prop **ppp) {
	if (ppp == NULL) internal_error("bad ppp");
	pcalc_prop *prop = Propositions__prop_seek_up_family((*ppp)->next, adjectival_up_family);
	*ppp = prop;
	if (prop == NULL) return NULL;
	return Atoms__to_adjectival_usage(prop);
}
#endif

#line 694 "services/calculus-module/Chapter 4/Propositions.w"
int Propositions__is_a_group(pcalc_prop *prop, int governing) {
	int match = Atoms__counterpart(governing), level = 0;
	if (match == 0) internal_error("Propositions__is_a_group called on unmatchable");
	TRAVERSE_VARIABLE(p);
	if ((prop == NULL) || (prop->element != governing)) return FALSE;
	TRAVERSE_PROPOSITION(p, prop) {
		if (Atoms__is_opener(p->element)) level++;
		if (Atoms__is_closer(p->element)) level--;
	}
	if ((p_prev->element == match) && (level == 0)) return TRUE;
	return FALSE;
}

#line 710 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__remove_topmost_group(pcalc_prop *prop) {
	TRAVERSE_VARIABLE(p);
	if ((prop == NULL) || (Propositions__is_a_group(prop, prop->element) == FALSE))
		internal_error("tried to remove topmost group which wasn't there");
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "ungrouping proposition: $D\n", prop);
	prop = prop->next;
	TRAVERSE_PROPOSITION(p, prop)
		if ((p->next) && (p->next->next == NULL)) { p->next = NULL; break; }
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "to ungrouped result: $D\n", prop);
	return prop;
}

#line 725 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__unnegate(pcalc_prop *prop) {
	if (Propositions__is_a_group(prop, NEGATION_OPEN_ATOM))
		return Propositions__remove_topmost_group(prop);
	return NULL;
}

#line 735 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__ungroup_after(pcalc_prop *prop, pcalc_prop *position, pcalc_prop **last) {
	TRAVERSE_VARIABLE(p);
	pcalc_prop *from;
	int opener, closer, level;
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "removing frontmost group from proposition: $D\n", prop);
	if (position == NULL) from = prop; else from = position->next;
	opener = from->element;
	closer = Atoms__counterpart(opener);
	if (closer == 0) internal_error("tried to remove frontmost group which doesn't open");
	from = from->next;
	prop = Propositions__delete_atom(prop, position); 
	if (from->element == closer) { 
		prop = Propositions__delete_atom(prop, position); 
		goto Ungrouped;
	}
	level = 0;
	TRAVERSE_PROPOSITION(p, from) {
		if (p->element == opener) level++;
		if (p->element == closer) level--;
		if (level < 0) {
			if (last) *last = p_prev;
			prop = Propositions__delete_atom(prop, p_prev); 
			goto Ungrouped;
		}
	}
	internal_error("tried to remove frontmost group which doesn't close");
	Ungrouped:
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "to ungrouped result: $D\n", prop);
	return prop;
}

#line 770 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__trim_universal_quantifier(pcalc_prop *prop) {
	if ((Atoms__is_for_all_x(prop)) &&
		(Propositions__match(prop, 2,
			QUANTIFIER_ATOM, NULL,
			DOMAIN_OPEN_ATOM, NULL))) {
		prop = Propositions__ungroup_after(prop, prop, NULL);
		prop = Propositions__delete_atom(prop, NULL);
		LOGIF(PREDICATE_CALCULUS_WORKINGS, "Propositions__trim_universal_quantifier: $D\n", prop);
	}
	return prop;
}

#line 785 "services/calculus-module/Chapter 4/Propositions.w"
pcalc_prop *Propositions__remove_final_close_domain(pcalc_prop *prop, int *move_domain) {
	if (move_domain) *move_domain = FALSE;
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, prop)
		if ((p->next == NULL) && (p->element == DOMAIN_CLOSE_ATOM)) {
			if (move_domain) *move_domain = TRUE;
			return Propositions__delete_atom(prop, p_prev);
		}
	return prop;
}

#line 44 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__determine_status(pcalc_prop *prop, int *var_states,
	text_stream *err) {
	TRAVERSE_VARIABLE(p);
	int j, unavailable[26], blevel = 0, valid = TRUE;
	for (j=0; j<26; j++) { var_states[j] = UNUSED_VST; unavailable[j] = 0; }
	TRAVERSE_PROPOSITION(p, prop) {
		if (Atoms__is_opener(p->element)) blevel++;
		if (Atoms__is_closer(p->element)) {
			blevel--;
			for (j=0; j<26; j++) if (unavailable[j] > blevel) unavailable[j] = -1;
		}
		for (j=0; j<p->arity; j++) {
			int v = Terms__variable_underlying(&(p->terms[j]));
			if (v >= 26) {
				WRITE_TO(err, "corrupted variable term");
				valid = FALSE;
			} else if (v >= 0) {
				if (unavailable[v] == -1) {
					valid = FALSE;
					WRITE_TO(err, "%c unavailable", pcalc_vars[v]);
				}
				if (p->element == QUANTIFIER_ATOM) {
					if (var_states[v] != UNUSED_VST) {
						valid = FALSE;
						WRITE_TO(err, "%c used outside its binding", pcalc_vars[v]);
					}
					var_states[v] = BOUND_VST; unavailable[v] = blevel;
				} else {
					if (var_states[v] == UNUSED_VST) var_states[v] = FREE_VST;
				}
			}
		}
	}
	return valid;
}

#line 83 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__is_well_formed(pcalc_prop *prop, text_stream *err) {
	int var_states[26];
	if (Propositions__is_syntactically_valid(prop, err) == FALSE) return FALSE;
	return Binding__determine_status(prop, var_states, err);
}

#line 92 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__status(pcalc_prop *prop, int v) {
	int var_states[26];
	if (v == -1) return UNUSED_VST;
	Binding__determine_status(prop, var_states, NULL);
	return var_states[v];
}

#line 102 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__number_free(pcalc_prop *prop) {
	int var_states[26], j, c;
	Binding__determine_status(prop, var_states, NULL);
	for (j=0, c=0; j<26; j++) if (var_states[j] == FREE_VST) c++;
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "There %s %d free variable%s in $D\n",
		(c==1)?"is":"are", c, (c==1)?"":"s", prop);
	return c;
}

#line 115 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__find_unused(pcalc_prop *prop) {
	int var_states[26], j;
	Binding__determine_status(prop, var_states, NULL);
	for (j=0; j<26; j++) if (var_states[j] == UNUSED_VST) return j;
	return 25; 
}

#line 137 "services/calculus-module/Chapter 4/Binding and Substitution.w"
pcalc_prop *Binding__vars_map(pcalc_prop *prop, int *renumber_map, pcalc_term *preserving) {
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, prop)
		for (int j=0; j<p->arity; j++) {
			pcalc_term *pt = &(p->terms[j]);
			Binding__term_map(pt, renumber_map);
		}
	if (preserving) Binding__term_map(preserving, renumber_map);
	return prop;
}

#line 148 "services/calculus-module/Chapter 4/Binding and Substitution.w"
void Binding__term_map(pcalc_term *pt, int *renumber_map) {
	while (pt->function) pt=&(pt->function->fn_of);
	if (pt->variable >= 0) {
		int nv = renumber_map[pt->variable];
		if (nv >= 0) {
			if (nv >= 26) internal_error("malformed renumbering map");
			pt->variable = nv;
		}
	}
}

#line 165 "services/calculus-module/Chapter 4/Binding and Substitution.w"
pcalc_prop *Binding__renumber(pcalc_prop *prop, pcalc_term *preserving) {
	TRAVERSE_VARIABLE(p);
	int renumber_map[26];
	for (int j=0; j<26; j++) renumber_map[j] = -1;
	int k = 0;
	TRAVERSE_PROPOSITION(p, prop)
		for (int j=0; j<p->arity; j++) {
			int v = Terms__variable_underlying(&(p->terms[j]));
			if ((v >= 0) && (renumber_map[v] == -1)) renumber_map[v] = k++;
		}
	return Binding__vars_map(prop, renumber_map, preserving);
}

#line 200 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__renumber_bound(pcalc_prop *prop, pcalc_prop *not_to_overlap, int query) {
	int prop_vstates[26], nto_vstates[26], renumber_map[26];
	int j, next_unused;
	Binding__determine_status(prop, prop_vstates, NULL);
	Binding__determine_status(not_to_overlap, nto_vstates, NULL);

	for (j=0, next_unused=0; j<26; j++)
		if ((prop_vstates[j] == BOUND_VST) && (nto_vstates[j] != UNUSED_VST)) {
			
{
#line 222 "services/calculus-module/Chapter 4/Binding and Substitution.w"
	int k;
	for (k=next_unused; (k<26) &&
		(!((prop_vstates[k] == UNUSED_VST) && (nto_vstates[k] == UNUSED_VST))); k++) ;
	if (k == 26) next_unused = 25; else next_unused = k;

}
#line 208 "services/calculus-module/Chapter 4/Binding and Substitution.w"
;
			renumber_map[j] = next_unused++;
		} else renumber_map[j] = -1;

	Binding__vars_map(prop, renumber_map, NULL);
	if (query == -1) return -1;
	if (renumber_map[query] == -1) return query;
	return renumber_map[query];
}

#line 245 "services/calculus-module/Chapter 4/Binding and Substitution.w"
pcalc_prop *Binding__bind_existential(pcalc_prop *prop,
	pcalc_term *preserving) {
	int var_states[26], j;

	Binding__renumber(prop, preserving);
	Binding__determine_status(prop, var_states, NULL);

	for (j=25; j>=0; j--)
		if (var_states[j] == FREE_VST)
			prop = Propositions__insert_atom(prop, NULL,
				Atoms__QUANTIFIER_new(exists_quantifier, j, 0));

	return prop;
}

#line 268 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__substitute_v_in_term(pcalc_term *pt, int v, pcalc_term *t) {
	if (pt->variable == v) { *pt = *t; return TRUE; }
	if (pt->function) return Binding__substitute_v_in_term(&(pt->function->fn_of), v, t);
	return FALSE;
}

#line 274 "services/calculus-module/Chapter 4/Binding and Substitution.w"
void Binding__substitute_nothing_in_term(pcalc_term *pt, pcalc_term *t) {
#ifdef DETECT_NOTHING_CALCULUS_CALLBACK
	if ((pt->constant) && (DETECT_NOTHING_CALCULUS_CALLBACK(pt->constant))) { *pt = *t; return; }
	if (pt->function) Binding__substitute_nothing_in_term(&(pt->function->fn_of), t);
#endif
}

#line 281 "services/calculus-module/Chapter 4/Binding and Substitution.w"
void Binding__substitute_term_in_term(pcalc_term *pt, pcalc_term *t) {
	if (pt->constant) { *pt = *t; return; }
	if (pt->function) Binding__substitute_term_in_term(&(pt->function->fn_of), t);
}

#line 306 "services/calculus-module/Chapter 4/Binding and Substitution.w"
pcalc_prop *Binding__substitute_term(pcalc_prop *prop, int v, pcalc_term t,
	int verify_only, int *allowed, int *changed) {
	TRAVERSE_VARIABLE(p);

	if (verify_only) *allowed = TRUE;
	if ((v<0) || (v>=26)) DISALLOW("variable substitution out of range");
	if (Binding__is_well_formed(prop, NULL) == FALSE)
		DISALLOW("substituting into malformed prop");
	
{
#line 346 "services/calculus-module/Chapter 4/Binding and Substitution.w"
	if ((verify_only == FALSE) && (Binding__status(prop, v) == BOUND_VST))
		DISALLOW("substituting bound variable");
	int vut = Terms__variable_underlying(&t);
	if (vut >= 0) {
		int v_has_been_seen = FALSE;
		if (v == vut) DISALLOW("resubstituting same variable");
		TRAVERSE_PROPOSITION(p, prop) {
			if (v_has_been_seen == FALSE) {
				int i;
				for (i=0; i<p->arity; i++)
					if (Terms__variable_underlying(&(p->terms[i])) == v)
						v_has_been_seen = TRUE;
			}
			if ((p->element == QUANTIFIER_ATOM) && (p->terms[0].variable == vut) &&
				(v_has_been_seen))
					DISALLOW("substituted value may be circular");
		}
	}

}
#line 314 "services/calculus-module/Chapter 4/Binding and Substitution.w"
;
	if (verify_only) return prop;

	LOGIF(PREDICATE_CALCULUS_WORKINGS,
		"Substituting %c = $0 in: $D\n", pcalc_vars[v], &t, prop);

	TRAVERSE_PROPOSITION(p, prop) {
		int i;
		for (i=0; i<p->arity; i++)
			if (Binding__substitute_v_in_term(&(p->terms[i]), v, &t))
				*changed = TRUE;
	}

	if (Binding__is_well_formed(prop, NULL) == FALSE)
		internal_error("substitution made malformed prop");
	return prop;
}

#line 375 "services/calculus-module/Chapter 4/Binding and Substitution.w"
kind *Binding__kind_of_variable_0(pcalc_prop *prop) {
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, prop)
		if ((KindPredicates__is_kind_atom(p)) && (p->terms[0].variable == 0))
			return KindPredicates__get_kind(p);
	return NULL;
}

#line 386 "services/calculus-module/Chapter 4/Binding and Substitution.w"
pcalc_prop *Binding__substitute_var_0_in(pcalc_prop *prop, parse_node *spec) {
	int bogus;
	return Binding__substitute_term(prop, 0, Terms__new_constant(spec), FALSE, NULL, &bogus);
}

#line 394 "services/calculus-module/Chapter 4/Binding and Substitution.w"
kind *Binding__infer_kind_of_variable_0(pcalc_prop *prop) {
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, prop) {
		if ((p->element == PREDICATE_ATOM) && (p->arity == 1) && (p->terms[0].variable == 0)) {
			unary_predicate *up = RETRIEVE_POINTER_unary_predicate(p->predicate);
			kind *K = UnaryPredicateFamilies__infer_kind(up);
			if (K) return K;
		}
	}
	return NULL;
}

#line 409 "services/calculus-module/Chapter 4/Binding and Substitution.w"
pcalc_prop *Binding__unbind(pcalc_prop *prop) {
	if ((prop) && (Binding__number_free(prop) == 0) && (Atoms__is_existence_quantifier(prop)))
		prop = prop->next;
	return prop;
}

#if defined(CORE_MODULE)
#line 426 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__detect_locals(pcalc_prop *prop, parse_node **example) {
	TRAVERSE_VARIABLE(pl);
	int i, locals_count = 0;

	TRAVERSE_PROPOSITION(pl, prop)
		for (i=0; i<pl->arity; i++)
			locals_count =
				Binding__detect_local_in_term(&(pl->terms[i]), locals_count, example);

	return locals_count;
}
#endif

#if defined(CORE_MODULE)
#line 438 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__detect_local_in_term(pcalc_term *pt, int locals_count, parse_node **example) {
	if (pt->function)
		locals_count += Binding__detect_local_in_term(&(pt->function->fn_of), locals_count, example);
	if (pt->constant)
		locals_count += Binding__detect_local_in_spec(pt->constant, locals_count, example);
	return locals_count;
}
#endif

#if defined(CORE_MODULE)
#line 446 "services/calculus-module/Chapter 4/Binding and Substitution.w"
int Binding__detect_local_in_spec(parse_node *spec, int locals_count, parse_node **example) {
	if (spec == NULL) return locals_count;
	if (Lvalues__get_storage_form(spec) == LOCAL_VARIABLE_NT) {
		if ((example) && (*example == NULL)) *example = spec;
		return ++locals_count;
	}
	if (Lvalues__get_storage_form(spec) == NONLOCAL_VARIABLE_NT) {
		nonlocal_variable *nlv = Node__get_constant_nonlocal_variable(spec);
		if (NonlocalVariables__is_global(nlv) == FALSE) {
			if ((example) && (*example == NULL)) *example = spec;
			return ++locals_count;
		}
	}
	if (Specifications__is_phrasal(spec)) {
		parse_node *inv;
		LOOP_THROUGH_INVOCATION_LIST(inv, spec->down->down) {
			int tc = Invocations__get_no_tokens(inv);
			for (int i=0; i<tc; i++) {
				parse_node *param = Invocations__get_token_as_parsed(inv, i);
				locals_count +=
					Binding__detect_local_in_spec(param, locals_count, example);
			}
		}
	}
	for (parse_node *p = spec->down; p; p = p->next)
		locals_count +=
			Binding__detect_local_in_spec(p, locals_count, example);
	return locals_count;
}
#endif

#line 32 "services/calculus-module/Chapter 4/Type Check Propositions.w"
tc_problem_kit TypecheckPropositions__tc_no_problem_reporting(void) {
	tc_problem_kit tck;
	tck.issue_error = FALSE; tck.ew_text = EMPTY_WORDING; tck.intention = "be silent checking";
	tck.log_to_I6_text = FALSE; tck.flag_problem = FALSE; return tck;
}

#line 38 "services/calculus-module/Chapter 4/Type Check Propositions.w"
tc_problem_kit TypecheckPropositions__tc_problem_reporting(wording W, char *intent) {
	tc_problem_kit tck = TypecheckPropositions__tc_no_problem_reporting();
	tck.issue_error = TRUE; tck.ew_text = W; tck.intention = intent;
	return tck;
}

#line 48 "services/calculus-module/Chapter 4/Type Check Propositions.w"
tc_problem_kit TypecheckPropositions__tc_problem_logging(void) {
	tc_problem_kit tck = TypecheckPropositions__tc_no_problem_reporting();
	tck.intention = "be internal testing"; tck.log_to_I6_text = TRUE; return tck;
}

#line 63 "services/calculus-module/Chapter 4/Type Check Propositions.w"
int TypecheckPropositions__type_check(pcalc_prop *prop, tc_problem_kit tck_s) {
	TRAVERSE_VARIABLE(pl);
	variable_type_assignment vta;
	tc_problem_kit *tck = &tck_s;

	LOGIF(MATCHING, "Type-checking proposition: $D\n", prop);

	int j;
	if (prop == NULL) return ALWAYS_MATCH;
	if (Binding__is_well_formed(prop, NULL) == FALSE)
		internal_error("type-checking malformed proposition");

	
{
#line 114 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	TRAVERSE_PROPOSITION(pl, prop) {
		for (int j=0; j<pl->arity; j++) {
			parse_node *spec = Terms__constant_underlying(&(pl->terms[j]));
			if (spec) {
				#ifdef CORE_MODULE
				int rv = NEVER_MATCH;
				if (!(Node__is(spec, UNKNOWN_NT))) {
					if (tck->issue_error) rv = Dash__check_value(spec, NULL);
					else rv = Dash__check_value_silently(spec, NULL);
				}
				#endif
				#ifndef CORE_MODULE
				int rv = ALWAYS_MATCH;
				#endif
				if (rv == NEVER_MATCH)
					
{
#line 210 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	if (problem_count == 0) {
		if (tck->log_to_I6_text) LOG("Atom $o contains failed constant\n", pl);
		if (tck->issue_error == FALSE) return NEVER_MATCH;
		TypecheckPropositions__problem(ConstantFailed_CALCERROR, spec,
			EMPTY_WORDING, NULL, NULL, NULL, tck);
	}
	return NEVER_MATCH;

}
#line 129 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
			}
		}
	}

}
#line 75 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;

	for (j=0; j<26; j++) vta.assigned_kinds[j] = NULL;
	
{
#line 149 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	TRAVERSE_PROPOSITION(pl, prop)
		if (KindPredicates__is_kind_atom(pl)) {
			int v = pl->terms[0].variable;
			if (v >= 0) {
				kind *new_kind = KindPredicates__get_kind(pl);
				if (Kinds__Behaviour__is_object(new_kind)) new_kind = K_object;
				kind *old_kind = vta.assigned_kinds[v];
				if (old_kind) {
					if (Kinds__compatible(old_kind, new_kind) == NEVER_MATCH) {
						if (tck->log_to_I6_text)
							LOG("%c is both %u and %u\n", pcalc_vars[v], old_kind, new_kind);
						TypecheckPropositions__issue_kind_typecheck_error(old_kind, new_kind, tck, pl);
						return NEVER_MATCH;
					}
					if (Kinds__Behaviour__definite(new_kind) == FALSE) new_kind = old_kind;
				}
				vta.assigned_kinds[v] = new_kind;
			}
		}

}
#line 78 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
	
{
#line 174 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	TRAVERSE_PROPOSITION(pl, prop)
		if (KindPredicates__is_unarticled_atom(pl)) {
			if (tck->log_to_I6_text) LOG("Rejecting as unarticled\n");
			if (tck->issue_error == FALSE) return NEVER_MATCH;
			TypecheckPropositions__problem(BareKindVariable_CALCERROR,
				NULL, EMPTY_WORDING, NULL, NULL, NULL, tck);
			return NEVER_MATCH;
		}

}
#line 79 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
	
{
#line 201 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	int j;
	for (j=0; j<26; j++)
		if (vta.assigned_kinds[j] == NULL)
			vta.assigned_kinds[j] = K_object;

}
#line 80 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;

	TRAVERSE_PROPOSITION(pl, prop) {
		for (j=0; j<pl->arity; j++) TypecheckPropositions__kind_of_term(&(pl->terms[j]), &vta, tck);
		if (tck->flag_problem) return NEVER_MATCH;
		if ((pl->element == PREDICATE_ATOM) && (pl->arity == 2))
			
{
#line 236 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(pl->predicate);
	if (BinaryPredicates__is_the_wrong_way_round(bp)) internal_error("BP wrong way round");
	if (TypecheckPropositions__type_check_binary_predicate(pl, &vta, tck) == NEVER_MATCH) {
		if (bp == R_equality) {
			unary_predicate *alt = Terms__noun_to_adj_conversion(pl->terms[1]);
			if (alt) {
				pcalc_prop test_unary = *pl;
				test_unary.arity = 1;
				test_unary.predicate = STORE_POINTER_unary_predicate(alt);
				if (TypecheckPropositions__type_check_unary_predicate(&test_unary, &vta, tck) == NEVER_MATCH)
					
{
#line 254 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	if (tck->log_to_I6_text) LOG("BP $o cannot be applied\n", pl);
	return NEVER_MATCH;

}
#line 246 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
				pl->arity = 1;
				pl->predicate = STORE_POINTER_unary_predicate(alt);
			} else 
{
#line 254 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	if (tck->log_to_I6_text) LOG("BP $o cannot be applied\n", pl);
	return NEVER_MATCH;

}
#line 249 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
		} else 
{
#line 254 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	if (tck->log_to_I6_text) LOG("BP $o cannot be applied\n", pl);
	return NEVER_MATCH;

}
#line 250 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
	}

}
#line 86 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
		if ((pl->element == PREDICATE_ATOM) && (pl->arity == 1))
			
{
#line 219 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	unary_predicate *up = RETRIEVE_POINTER_unary_predicate(pl->predicate);
	if (UnaryPredicateFamilies__typecheck(up, pl, &vta, tck) == NEVER_MATCH) {
		if (tck->log_to_I6_text) LOG("UP $o cannot be applied\n", pl);
		return NEVER_MATCH;
	}

}
#line 88 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
	}

	if (tck->log_to_I6_text) 
{
#line 262 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	int var_states[26], c=0;
	Binding__determine_status(prop, var_states, NULL);
	for (int j=0; j<26; j++)
		if (var_states[j] != UNUSED_VST) {
			LOG("%c%s - %u. ", pcalc_vars[j],
				(var_states[j] == FREE_VST)?" (free)":"",
				vta.assigned_kinds[j]); c++;
		}
	if (c>0) LOG("\n");

}
#line 91 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
	return ALWAYS_MATCH;
}

#line 279 "services/calculus-module/Chapter 4/Type Check Propositions.w"
kind *TypecheckPropositions__kind_of_term(pcalc_term *pt, variable_type_assignment *vta,
	tc_problem_kit *tck) {
	kind *K = TypecheckPropositions__kind_of_term_inner(pt, vta, tck);
	pt->term_checked_as_kind = K;
	if (K == NULL) { LOGIF(MATCHING, "No kind for term $0 = $T\n", pt, pt->constant); tck->flag_problem = TRUE; }
	return K;
}

#line 294 "services/calculus-module/Chapter 4/Type Check Propositions.w"
kind *TypecheckPropositions__kind_of_term_inner(pcalc_term *pt, variable_type_assignment *vta,
	tc_problem_kit *tck) {
	if (pt->constant) return VALUE_TO_KIND_FUNCTION(pt->constant);
	if (pt->variable >= 0) return vta->assigned_kinds[pt->variable];
	if (pt->function) {
		binary_predicate *bp = pt->function->bp;
		kind *kind_found = TypecheckPropositions__kind_of_term(&(pt->function->fn_of), vta, tck);
		kind *kind_from = TypecheckPropositions__approximate_argument_kind(bp, pt->function->from_term);
		kind *kind_to = TypecheckPropositions__approximate_argument_kind(bp, 1 - pt->function->from_term);
		if ((kind_from) && (Kinds__compatible(kind_found, kind_from) == NEVER_MATCH)) {
			if (tck->log_to_I6_text)
				LOG("Term $0 applies function to %u not %u\n", pt, kind_found, kind_from);
			TypecheckPropositions__issue_bp_typecheck_error(bp, kind_found, kind_to, tck);
			kind_found = kind_from; 
		}
		if (kind_to) return kind_to;
		return kind_found;
	}
	return NULL;
}

#line 325 "services/calculus-module/Chapter 4/Type Check Propositions.w"
kind *TypecheckPropositions__approximate_argument_kind(binary_predicate *bp, int i) {
	kind *K = BinaryPredicates__term_kind(bp, i);
	if (K == NULL) return K_object;
	return Kinds__weaken(K, K_object);
}

#line 337 "services/calculus-module/Chapter 4/Type Check Propositions.w"
int TypecheckPropositions__type_check_unary_predicate(pcalc_prop *pl, variable_type_assignment *vta,
	tc_problem_kit *tck) {
	unary_predicate *tr = RETRIEVE_POINTER_unary_predicate(pl->predicate);
	if (UnaryPredicateFamilies__typecheck(tr, pl, vta, tck) == NEVER_MATCH)
		return NEVER_MATCH;
	return ALWAYS_MATCH;
}

#line 351 "services/calculus-module/Chapter 4/Type Check Propositions.w"
int TypecheckPropositions__type_check_binary_predicate(pcalc_prop *pl, variable_type_assignment *vta,
	tc_problem_kit *tck) {
	binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(pl->predicate);
	kind *kinds_of_terms[2], *kinds_required[2];

	
{
#line 411 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	for (int i=0; i<2; i++)
		kinds_of_terms[i] =
			TypecheckPropositions__kind_of_term(&(pl->terms[i]), vta, tck);

}
#line 356 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
	#ifdef VERB_MEANING_UNIVERSAL_CALCULUS_RELATION
	if (bp == VERB_MEANING_UNIVERSAL_CALCULUS_RELATION) 
{
#line 416 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	if (Kinds__get_construct(kinds_of_terms[0]) != CON_relation) {
		TypecheckPropositions__problem(BadUniversal1_CALCERROR, NULL, EMPTY_WORDING,
			kinds_of_terms[0], NULL, NULL, tck);
		return NEVER_MATCH;
	}
	if (Kinds__get_construct(kinds_of_terms[1]) != CON_combination) {
		TypecheckPropositions__problem(BadUniversal2_CALCERROR, NULL, EMPTY_WORDING,
			kinds_of_terms[1], NULL, NULL, tck);
		return NEVER_MATCH;
	}

	parse_node *left = pl->terms[0].constant;
	if (Node__is(left, CONSTANT_NT)) {
		bp = VALUE_TO_RELATION_FUNCTION(left);
		kind *cleft = NULL, *cright = NULL;
		Kinds__binary_construction_material(kinds_of_terms[1], &cleft, &cright);
		kinds_of_terms[0] = cleft;
		kinds_of_terms[1] = cright;
	}

}
#line 358 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;
	#endif
	
{
#line 404 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	for (int i=0; i<2; i++) {
		kind *K = Kinds__weaken(BinaryPredicates__term_kind(bp, i), K_object);
		if (K == NULL) K = K_object;
		kinds_required[i] = K;
	}

}
#line 360 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;

	int result = BinaryPredicateFamilies__typecheck(bp, pl->terms, kinds_of_terms, kinds_required, tck);
	if (result == NEVER_MATCH_SAYING_WHY_NOT) {
		kind *kinds_dereferencing_properties[2];
		kinds_dereferencing_properties[0] = Kinds__dereference_properties(kinds_of_terms[0]);
		kinds_dereferencing_properties[1] = kinds_of_terms[1];
		int r2 = BinaryPredicateFamilies__typecheck(bp, pl->terms,
			kinds_dereferencing_properties, kinds_required, tck);
		if ((r2 == ALWAYS_MATCH) || (r2 == SOMETIMES_MATCH)) result = r2;
	}

	if (result != DECLINE_TO_MATCH) {
		if (result == NEVER_MATCH_SAYING_WHY_NOT) {
			if (tck->issue_error == FALSE) return NEVER_MATCH;
			if (pl->terms[0].function)
				TypecheckPropositions__issue_bp_typecheck_error(pl->terms[0].function->bp,
					TypecheckPropositions__kind_of_term(&(pl->terms[0].function->fn_of), vta, tck),
					kinds_of_terms[1], tck);
			else if (pl->terms[1].function)
				TypecheckPropositions__issue_bp_typecheck_error(pl->terms[1].function->bp,
					kinds_of_terms[0],
					TypecheckPropositions__kind_of_term(&(pl->terms[1].function->fn_of), vta, tck),
					tck);
			else {
				LOG("(%u, %u) failed in $2\n", kinds_of_terms[0], kinds_of_terms[1], bp);
				TypecheckPropositions__problem(ComparisonFailed_CALCERROR, NULL, EMPTY_WORDING,
					kinds_of_terms[0], kinds_of_terms[1], NULL, tck);
			}
			return NEVER_MATCH;
		}
		return result;
	}

	
{
#line 440 "services/calculus-module/Chapter 4/Type Check Propositions.w"
	int i;
	for (i=0; i<2; i++)
		if (kinds_required[i])
			if (Kinds__compatible(kinds_of_terms[i], kinds_required[i]) == NEVER_MATCH) {
				if (tck->log_to_I6_text)
					LOG("Term %d is %u not %u\n",
						i, kinds_of_terms[i], kinds_required[i]);
				TypecheckPropositions__issue_bp_typecheck_error(bp,
					kinds_of_terms[0], kinds_of_terms[1], tck);
				return NEVER_MATCH;
			}

}
#line 394 "services/calculus-module/Chapter 4/Type Check Propositions.w"
;

	return ALWAYS_MATCH;
}

#line 455 "services/calculus-module/Chapter 4/Type Check Propositions.w"
void TypecheckPropositions__issue_bp_typecheck_error(binary_predicate *bp,
	kind *t0, kind *t1, tc_problem_kit *tck) {
	TypecheckPropositions__problem(BinaryMisapplied2_CALCERROR, NULL, EMPTY_WORDING,
		t0, t1, bp, tck);
}

#line 461 "services/calculus-module/Chapter 4/Type Check Propositions.w"
void TypecheckPropositions__issue_kind_typecheck_error(kind *actually_find,
	kind *need_to_find, tc_problem_kit *tck, pcalc_prop *ka) {
	binary_predicate *bp = (ka)?(ka->saved_bp):NULL;
	if (bp) {
		TypecheckPropositions__problem(BinaryMisapplied1_CALCERROR, NULL, EMPTY_WORDING,
			actually_find, need_to_find, bp, tck);
	} else {
		TypecheckPropositions__problem(KindMismatch_CALCERROR, NULL, EMPTY_WORDING,
			actually_find, need_to_find, bp, tck);
	}
}

#line 489 "services/calculus-module/Chapter 4/Type Check Propositions.w"
void TypecheckPropositions__problem(int err_no, parse_node *spec, wording W,
	kind *K1, kind *K2, binary_predicate *bp, tc_problem_kit *tck) {
	#ifdef PROBLEM_CALCULUS_CALLBACK
	PROBLEM_CALCULUS_CALLBACK(err_no, spec, W, K1, K2, bp, tck);
	#endif
	#ifndef PROBLEM_CALCULUS_CALLBACK
	TEMPORARY_TEXT(text)
	WRITE_TO(text, "%+W", Node__get_text(current_sentence));
	switch (err_no) {
		case BareKindVariable_CALCERROR:
			Errors__with_text("letter variable used where noun expected: %S", text);
			break;
		case ConstantFailed_CALCERROR:
			Errors__with_text("constant made no sense: %S", text);
			break;
		case UnaryMisapplied_CALCERROR:
			Errors__with_text("unary predicate misapplied: %S", text);
			break;
		case ComparisonFailed_CALCERROR:
			Errors__with_text("compared incomparable values: %S", text);
			break;
		case BadUniversal1_CALCERROR:
			Errors__with_text("not a relation: %S", text);
			break;
		case BadUniversal2_CALCERROR:
			Errors__with_text("not a combination: %S", text);
			break;
		case BinaryMisapplied1_CALCERROR:
			Errors__with_text("binary predicate misapplied: %S", text);
			break;
		case BinaryMisapplied2_CALCERROR:
			Errors__with_text("binary predicate misapplied: %S", text);
			break;
		case KindMismatch_CALCERROR:
			Errors__with_text("kind mismatch: %S", text);
			break;
	}
	DISCARD_TEXT(text)
	#endif
}

#line 49 "services/calculus-module/Chapter 5/Sentence Conversions.w"
int conv_log_depth = 0; 

#line 51 "services/calculus-module/Chapter 5/Sentence Conversions.w"
pcalc_prop *SentencePropositions__S_subtree(int SV_not_SN, wording W,
	parse_node *A, parse_node *B, pcalc_term *subject_of_sentence,
	int verb_phrase_negated) {
	parse_node *subject_phrase_subtree = NULL, *object_phrase_subtree = NULL;
	pcalc_prop *subject_phrase_prop, *object_phrase_prop;
	
	pcalc_term subject_phrase_term = Terms__new_constant(NULL);
	pcalc_term object_phrase_term = Terms__new_constant(NULL);
	binary_predicate *verb_phrase_relation = NULL;
	pcalc_prop *sentence_prop = NULL;

	
{
#line 81 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	if (A) SentencePropositions__set_position(A);
	if (conv_log_depth == 0) LOGIF(PREDICATE_CALCULUS, "-----------\n");
	conv_log_depth++;
	LOGIF(PREDICATE_CALCULUS, "[%d] Starting fs on: <%W>\n", conv_log_depth, W);

}
#line 62 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;

	if (A == NULL) {
		
{
#line 105 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	if (SV_not_SN == FALSE) internal_error("THERE subtree misplaced");
	parse_node *spec = B->down;
	sentence_prop = SentencePropositions__from_spec(spec);
	sentence_prop = Binding__bind_existential(sentence_prop, NULL);

}
#line 65 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	} else {
		
{
#line 121 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	subject_phrase_subtree = A;
	if (subject_phrase_subtree == NULL) SentencePropositions__error("SP subtree null");
	parse_node *verb_phrase_subtree = B;
	if (verb_phrase_subtree == NULL) SentencePropositions__error("VP subtree null");
	if (verb_phrase_subtree->down == NULL) SentencePropositions__error("VP subtree broken");
	object_phrase_subtree = verb_phrase_subtree->down;

	verb_usage *vu = Node__get_verb(verb_phrase_subtree);
	if (vu == NULL) SentencePropositions__error("verb null");
	if ((SV_not_SN == FALSE) && (VerbUsages__get_tense_used(vu) != IS_TENSE))
		
{
#line 141 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	#ifdef CORE_MODULE
	SPVerb__throw_past_problem(FALSE);
	#endif

}
#line 131 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;

	preposition *prep = Node__get_preposition(verb_phrase_subtree);
	preposition *second_prep = Node__get_second_preposition(verb_phrase_subtree);

	verb_phrase_relation = VerbUsages__get_regular_meaning(vu, prep, second_prep);

}
#line 67 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
		
{
#line 206 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	kind *subject_K = BinaryPredicates__term_kind(verb_phrase_relation, 0);
	if (Kinds__Behaviour__is_subkind_of_object(subject_K)) subject_K = NULL;
 	subject_phrase_prop =
 		SentencePropositions__NP_subtree(&subject_phrase_term, subject_phrase_subtree,
			subject_K);

	kind *object_K = BinaryPredicates__term_kind(verb_phrase_relation, 1);
	if (Kinds__Behaviour__is_subkind_of_object(object_K)) object_K = NULL;
	object_phrase_prop =
		SentencePropositions__NP_subtree(&object_phrase_term, object_phrase_subtree,
			object_K);

	LOGIF(PREDICATE_CALCULUS, "[%d] subject NP: $0 such that: $D\n",
		conv_log_depth, &subject_phrase_term, subject_phrase_prop);

	LOGIF(PREDICATE_CALCULUS, "[%d] object NP: $0 such that: $D\n",
		conv_log_depth, &object_phrase_term, object_phrase_prop);

}
#line 68 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
		
{
#line 246 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	if (SV_not_SN)
		subject_phrase_prop =
			Binding__bind_existential(subject_phrase_prop, &subject_phrase_term);
	object_phrase_prop =
		Binding__bind_existential(object_phrase_prop, &object_phrase_term);

}
#line 69 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
		
{
#line 341 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	int use_case_2 = FALSE;
	if (SV_not_SN == FALSE)
		subject_phrase_prop =
			Propositions__remove_final_close_domain(subject_phrase_prop, &use_case_2);

	
{
#line 381 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	#ifdef IF_MODULE
	pcalc_prop *k_atom = Propositions__composited_kind(object_phrase_prop);
	if ((k_atom) && (Kinds__eq(KindPredicates__get_kind(k_atom), K_room)) &&
		(verb_phrase_relation == R_equality) && (R_room_containment)) {
		KindPredicates__set_composited(k_atom, FALSE);
		verb_phrase_relation = BinaryPredicates__get_reversal(R_room_containment);
		LOGIF(PREDICATE_CALCULUS, "[%d] Decompositing object: $D\n",
			conv_log_depth, object_phrase_prop);
	}
	#endif

}
#line 346 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;

	LOGIF(PREDICATE_CALCULUS, "[%d] Before renumbering of OP: t = $0, phi = $D\n",
		conv_log_depth, &object_phrase_term, object_phrase_prop);
	object_phrase_term.variable =
		Binding__renumber_bound(object_phrase_prop, subject_phrase_prop,
			object_phrase_term.variable);
	if (object_phrase_term.variable >= 26) internal_error("bad OP renumbering");
	LOGIF(PREDICATE_CALCULUS, "[%d] After renumbering of OP: t = $0, phi = $D\n",
		conv_log_depth, &object_phrase_term, object_phrase_prop);

	sentence_prop = subject_phrase_prop;
	if (verb_phrase_negated)
		sentence_prop =
			Propositions__concatenate(sentence_prop, Atoms__new(NEGATION_OPEN_ATOM));
	sentence_prop = Propositions__concatenate(sentence_prop, object_phrase_prop);
	sentence_prop = Propositions__concatenate(sentence_prop,
		Atoms__binary_PREDICATE_new(verb_phrase_relation, subject_phrase_term, object_phrase_term));
	if (verb_phrase_negated)
		sentence_prop =
			Propositions__concatenate(sentence_prop, Atoms__new(NEGATION_CLOSE_ATOM));

	if (use_case_2)
		sentence_prop =
			Propositions__concatenate(sentence_prop, Atoms__new(DOMAIN_CLOSE_ATOM));

	LOGIF(PREDICATE_CALCULUS, "[%d] Initial meaning: $D\n", conv_log_depth, sentence_prop);

}
#line 70 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	}

	
{
#line 436 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	if (Binding__is_well_formed(sentence_prop, NULL) == FALSE) {
		LOG("Failed before simplification: $D", sentence_prop);
		internal_error("tried to simplify proposition which is not well-formed");
	}

	APPLY_SIMP(sentence_prop, Simplifications__nothing_constant);
	#ifdef CORE_MODULE
	APPLY_SIMP(sentence_prop, Simplifications__use_listed_in);
	#endif
	APPLY_SIMP(sentence_prop, Simplifications__negated_determiners_nonex);
	APPLY_SIMP(sentence_prop, Simplifications__negated_satisfiable);
	APPLY_SIMP(sentence_prop, Simplifications__make_kinds_of_value_explicit);
	APPLY_SIMP(sentence_prop, Simplifications__redundant_kinds);

	APPLY_SIMP(sentence_prop, Simplifications__turn_right_way_round);
	APPLY_SIMP(sentence_prop, Simplifications__region_containment);
	APPLY_SIMP(sentence_prop, Simplifications__everywhere_and_nowhere);
	APPLY_SIMP(sentence_prop, Simplifications__reduce_predicates);
	APPLY_SIMP(sentence_prop, Simplifications__eliminate_redundant_variables);
	APPLY_SIMP(sentence_prop, Simplifications__not_related_to_something);
	#ifdef CORE_MODULE
	APPLY_SIMP(sentence_prop, Simplifications__convert_gerunds);
	APPLY_SIMP(sentence_prop, Simplifications__eliminate_to_have);
	#endif
	APPLY_SIMP(sentence_prop, Simplifications__is_all_rooms);
	APPLY_SIMP(sentence_prop, Simplifications__redundant_kinds);

	Binding__renumber(sentence_prop, NULL); 

}
#line 73 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	
{
#line 89 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	LOGIF(PREDICATE_CALCULUS, "[%d] fs: %W --> $D\n",
		conv_log_depth, W, sentence_prop);
	conv_log_depth--;

}
#line 74 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;

	if ((A) && (subject_of_sentence)) *subject_of_sentence = subject_phrase_term;
	return sentence_prop;
}

#line 480 "services/calculus-module/Chapter 5/Sentence Conversions.w"
pcalc_prop *SentencePropositions__NP_subtree(pcalc_term *subject_of_NP, parse_node *p,
	kind *K) {
	pcalc_prop *NP_prop = NULL; wording W;
	
{
#line 506 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	W = Node__get_text(p);
	conv_log_depth++;
	LOGIF(PREDICATE_CALCULUS, "[%d] Starting SentencePropositions__NP_subtree on: <%W>\n",
		conv_log_depth, W);

}
#line 483 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;

	pcalc_term *st = Node__get_subject_term(p);
	if (st) {
		*subject_of_NP = *st;
		NP_prop = Propositions__copy(NP_TO_PROPOSITION(p));
	} else {
		if (NP_IS_DESCRIPTIVE(p)) 
{
#line 569 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	parse_node *spec = p;
	NP_prop = Propositions__copy(SentencePropositions__from_spec(spec));

	if (Propositions__match(NP_prop, 2,
		PREDICATE_ATOM, NULL, NULL,
		END_PROP_HERE, NULL)) {
		pcalc_term *pt = Atoms__is_x_equals(NP_prop);
		if (pt) { *subject_of_NP = *pt; NP_prop = NULL; }
	}

	if ((Propositions__match(NP_prop, 2,
		PREDICATE_ATOM, NULL, kind_up_family,
		END_PROP_HERE, NULL)) &&
		(Preform__parse_nt_against_word_range(k_formal_variable_singular_NTM, W, NULL, NULL))) {
		KindPredicates__set_unarticled(NP_prop, TRUE);
	}

	if (NP_prop) *subject_of_NP = Propositions__get_first_cited_term(NP_prop);

}
#line 490 "services/calculus-module/Chapter 5/Sentence Conversions.w"

		else if (Node__get_type(p) == UNKNOWN_NT) 
{
#line 602 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	#ifdef CORE_MODULE
	*subject_of_NP = Terms__new_constant(Rvalues__new_self_object_constant());
	#endif

}
#line 491 "services/calculus-module/Chapter 5/Sentence Conversions.w"

		else 
{
#line 544 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	parse_node *spec = p;
	*subject_of_NP = Terms__new_constant(spec);

	#ifdef CORE_MODULE
	if (Rvalues__is_CONSTANT_construction(spec, CON_property)) {
		property *prn = Rvalues__to_property(spec);
		if (Properties__is_either_or(prn)) {
			*subject_of_NP = Terms__new_variable(0);
			NP_prop = AdjectivalPredicates__new_atom_on_x(EitherOrProperties__as_adjective(prn), FALSE);
		} else if (ValueProperties__coincides_with_kind(prn)) {
			*subject_of_NP = Terms__new_variable(0);
			kind *K = ValueProperties__kind(prn);
			NP_prop = KindPredicates__new_atom(K, Terms__new_variable(0));
		}
	}
	#endif

}
#line 492 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	}

	
{
#line 649 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	#ifdef CORE_MODULE
	if (((Rvalues__is_CONSTANT_construction(p, CON_property)) &&
		(Annotations__read_int(p, property_name_used_as_noun_ANNOT))) || (K)) {
		pcalc_term pct = Propositions__convert_adj_to_noun(NP_prop);
		if (pct.constant) { *subject_of_NP = pct; NP_prop = NULL; }
	}
	#endif

}
#line 495 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	
{
#line 670 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	if ((subject_of_NP->constant) && (NP_prop)) {
		int y = Binding__find_unused(NP_prop);
		LOGIF(PREDICATE_CALCULUS,
			"[%d] Rewriting qualified constant t = $0 (new var %d)\n", conv_log_depth, subject_of_NP, y);
		NP_prop = Propositions__concatenate(
			Atoms__binary_PREDICATE_new(R_equality, *subject_of_NP, Terms__new_variable(y)),
			NP_prop);
		*subject_of_NP = Terms__new_variable(y);
		NP_prop = Binding__bind_existential(NP_prop, subject_of_NP);
		LOGIF(PREDICATE_CALCULUS,
			"[%d] Rewriting qualified constant: <%W> --> t = $0, phi = $D\n",
			conv_log_depth, W, subject_of_NP, NP_prop);
	}

}
#line 496 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	
{
#line 692 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	int i, nq = 0;
	TRAVERSE_VARIABLE(p);
	TRAVERSE_PROPOSITION(p, NP_prop)
		switch (p->element) {
			case DOMAIN_OPEN_ATOM: nq++; break;
			case DOMAIN_CLOSE_ATOM: nq--; break;
		}
	if (nq < 0) internal_error("malformed proposition with too many domain ends");
	for (i=1; i<=nq; i++)
		NP_prop = Propositions__concatenate(NP_prop, Atoms__new(DOMAIN_CLOSE_ATOM));


}
#line 497 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;

	
{
#line 514 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	if (Binding__is_well_formed(NP_prop, NULL) == FALSE)
		internal_error("malformed NP proposition");
	int NF = Binding__number_free(NP_prop);
	if (NF >= 2) internal_error("two or more free variables from NP");
	if (subject_of_NP->constant) {
		if (NP_prop) internal_error("constant plus substantive prop from NP");
	} else if (NF == 1) {
		int v = Terms__variable_underlying(subject_of_NP);
		if (Binding__status(NP_prop, v) != FREE_VST)
			internal_error("free variable from NP but not the preferred term");
	}
	LOGIF(PREDICATE_CALCULUS,
		"[%d] SentencePropositions__NP_subtree: %W --> t = $0, phi = $D\n",
		conv_log_depth, W, subject_of_NP, NP_prop);
	conv_log_depth--;

}
#line 499 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	return NP_prop;
}

#line 708 "services/calculus-module/Chapter 5/Sentence Conversions.w"
pcalc_prop *SentencePropositions__from_spec(parse_node *spec) {
	if (spec == NULL) return NULL; 

	pcalc_prop *prop = NP_TO_PROPOSITION(spec);
	if (prop) return prop; 

	#ifdef CORE_MODULE
	
{
#line 731 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	instance *I = Rvalues__to_instance(spec);
	if (I) {
		property *pname = Properties__property_with_same_name_as(Instances__to_kind(I));
		if (pname) {
			prop = AdjectivalPredicates__new_atom_on_x(Instances__as_adjective(I), FALSE);
			
{
#line 763 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	TypecheckPropositions__type_check(prop, TypecheckPropositions__tc_no_problem_reporting());
	return prop;

}
#line 736 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
		}
	}

}
#line 715 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	
{
#line 743 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	if (Rvalues__is_CONSTANT_construction(spec, CON_property)) {
		property *prn = Rvalues__to_property(spec);
		if (Properties__is_either_or(prn)) {
			prop = AdjectivalPredicates__new_atom_on_x(
					EitherOrProperties__as_adjective(prn), FALSE);
			
{
#line 763 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	TypecheckPropositions__type_check(prop, TypecheckPropositions__tc_no_problem_reporting());
	return prop;

}
#line 748 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
		}
	}

}
#line 716 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
	#endif
	
{
#line 755 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	prop = Atoms__prop_x_is_constant(Node__duplicate(spec));
	
{
#line 763 "services/calculus-module/Chapter 5/Sentence Conversions.w"
	TypecheckPropositions__type_check(prop, TypecheckPropositions__tc_no_problem_reporting());
	return prop;

}
#line 756 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;

}
#line 718 "services/calculus-module/Chapter 5/Sentence Conversions.w"
;
}

#line 770 "services/calculus-module/Chapter 5/Sentence Conversions.w"
void SentencePropositions__set_position(parse_node *A) {
	#ifdef CORE_MODULE
	StandardProblems__s_subtree_error_set_position(Task__syntax_tree(), A);
	#endif
}
void SentencePropositions__error(char *plaint) {
	#ifdef CORE_MODULE
	StandardProblems__s_subtree_error(Task__syntax_tree(), plaint);
	#endif
	#ifndef CORE_MODULE
	internal_error(plaint);
	#endif
}

#line 45 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__nothing_constant(pcalc_prop *prop, int *changed) {
	*changed = FALSE;
	#ifdef DETECT_NOTHING_CALCULUS_CALLBACK
	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, prop)
		if ((Atoms__is_binary_predicate(pl)) &&
			(Atoms__is_equality_predicate(pl) == FALSE)) {
			binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(pl->predicate);
			for (int i=0; i<2; i++) {
				parse_node *C = Terms__constant_underlying(&(pl->terms[i]));
				if (DETECT_NOTHING_CALCULUS_CALLBACK(C)) {
					
{
#line 103 "services/calculus-module/Chapter 5/Simplifications.w"
	int nv = Binding__find_unused(prop);
	pcalc_term new_var = Terms__new_variable(nv);
	Binding__substitute_nothing_in_term(&(pl->terms[i]), &new_var);
	pcalc_prop *position = NULL; 
	if (i == 1) position = pl_prev; 
	
	prop = Propositions__insert_atom(prop, position, Atoms__new(DOMAIN_CLOSE_ATOM));
	if (BinaryPredicates__term_kind(bp, i))
		prop = Propositions__insert_atom(prop, position,
			KindPredicates__new_atom(BinaryPredicates__term_kind(bp, i), new_var));
	prop = Propositions__insert_atom(prop, position, Atoms__new(DOMAIN_OPEN_ATOM));
	prop = Propositions__insert_atom(prop, position,
		Atoms__QUANTIFIER_new(not_exists_quantifier, nv, 0));

}
#line 56 "services/calculus-module/Chapter 5/Simplifications.w"
;
					PROPOSITION_EDITED(pl, prop);
					break;
				}
			}
		}
	#endif
	return prop;
}

#if defined(CORE_MODULE)
#line 156 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__use_listed_in(pcalc_prop *prop, int *changed) {
	TRAVERSE_VARIABLE(pl);

	*changed = FALSE;

	TRAVERSE_PROPOSITION(pl, prop) {
		int j;
		for (j=0; j<pl->arity; j++) {
			parse_node *spec = Terms__constant_underlying(&(pl->terms[j]));
			if ((spec) && (Lvalues__get_storage_form(spec) == TABLE_ENTRY_NT) &&
				(Node__no_children(spec) == 2)) {
				parse_node *col = spec->down;
				parse_node *tab = spec->down->next;
				table_column *tc = Rvalues__to_table_column(col);
				kind *K = Tables__Columns__get_kind(tc);
				if ((K_understanding) && (Kinds__eq(K, K_understanding))) K = K_snippet;
				int nv = Binding__find_unused(prop);
				pcalc_term nv_term = Terms__new_variable(nv);
				prop = Propositions__insert_atom(prop, pl_prev,
					Atoms__binary_PREDICATE_new(Tables__Columns__get_listed_in_predicate(tc),
						nv_term, Terms__new_constant(tab)));
				pcalc_prop *new_KIND = KindPredicates__new_atom(K, nv_term);
				new_KIND->saved_bp = Tables__Columns__get_listed_in_predicate(tc);
				prop = Propositions__insert_atom(prop, pl_prev, new_KIND);
				prop = Propositions__insert_atom(prop, pl_prev,
					Atoms__QUANTIFIER_new(exists_quantifier, nv, 0));
				Binding__substitute_term_in_term(&(pl->terms[j]), &nv_term);
				LocalVariables__add_table_lookup();
				PROPOSITION_EDITED(pl, prop);
			}
		}
	}

	return prop;
}
#endif

#line 208 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__negated_determiners_nonex(pcalc_prop *prop, int *changed) {
	return Simplifications__negated_determiners(prop, changed, FALSE);
}

#line 212 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__negated_determiners(pcalc_prop *prop, int *changed,
	int negate_existence_too) {
	TRAVERSE_VARIABLE(pl);

	*changed = FALSE;

	TRAVERSE_PROPOSITION(pl, prop) {
		pcalc_prop *quant_atom;
		if (Propositions__match(pl, 2,
			NEGATION_OPEN_ATOM, NULL,
			QUANTIFIER_ATOM, &quant_atom)) {
			if ((negate_existence_too) ||
				((Atoms__is_existence_quantifier(quant_atom) == FALSE))) {
				prop = Simplifications__prop_ungroup_and_negate_determiner(prop, pl_prev, TRUE);
				PROPOSITION_EDITED(pl, prop);
			}
		}
	}
	return prop;
}

#line 253 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__prop_ungroup_and_negate_determiner(pcalc_prop *prop,
	pcalc_prop *after, int add_domain_brackets) {
	pcalc_prop *quant_atom, *last;
	int fnd;
	if (after == NULL)
		fnd = Propositions__match(prop, 2,
			NEGATION_OPEN_ATOM, NULL,
			QUANTIFIER_ATOM, &quant_atom);
	else
		fnd = Propositions__match(after, 3, ANY_ATOM_HERE, NULL,
			NEGATION_OPEN_ATOM, NULL,
			QUANTIFIER_ATOM, &quant_atom);
	if (fnd) {
		quantifier *quant = quant_atom->quant;
		quantifier *antiquant = Quantifiers__get_negation(quant);
		quant_atom->quant = antiquant;
		prop = Propositions__ungroup_after(prop, after, &last); 
		if ((quant == exists_quantifier) && (add_domain_brackets)) {
			prop = Propositions__insert_atom(prop, quant_atom, Atoms__new(DOMAIN_OPEN_ATOM));
			prop = Propositions__insert_atom(prop, last, Atoms__new(DOMAIN_CLOSE_ATOM));
		}
		if (antiquant == exists_quantifier) {
			prop = Propositions__ungroup_after(prop, quant_atom, NULL); 
		}
		LOGIF(PREDICATE_CALCULUS_WORKINGS,
			"Simplifications__prop_ungroup_and_negate_determiner: $D\n", prop);
	} else internal_error("not a negate-group-determiner");
	return prop;
}

#line 297 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__negated_satisfiable(pcalc_prop *prop, int *changed) {
	pcalc_prop *quant_atom, *predicate_atom, *kind_atom;
	*changed = FALSE;
	if ((Propositions__match(prop, 6,
		NEGATION_OPEN_ATOM, NULL,
		QUANTIFIER_ATOM, &quant_atom,
		PREDICATE_ATOM, &kind_atom, kind_up_family,
		PREDICATE_ATOM, &predicate_atom, NULL,
		NEGATION_CLOSE_ATOM, NULL,
		END_PROP_HERE, NULL)) &&
		(Atoms__is_existence_quantifier(quant_atom)) &&
		(Atoms__is_equality_predicate(predicate_atom) == FALSE) &&
		(kind_atom->terms[0].variable == quant_atom->terms[0].variable)) {
		prop = Simplifications__prop_ungroup_and_negate_determiner(prop, NULL, FALSE);
		prop = Propositions__insert_atom(prop, quant_atom, Atoms__new(DOMAIN_OPEN_ATOM));
		prop = Propositions__insert_atom(prop, kind_atom, Atoms__new(DOMAIN_CLOSE_ATOM));
		*changed = TRUE;
	}
	return prop;
}

#line 344 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__make_kinds_of_value_explicit(pcalc_prop *prop, int *changed) {
	TRAVERSE_VARIABLE(pl);

	TRAVERSE_PROPOSITION(pl, prop)
		if (Atoms__is_binary_predicate(pl)) {
			int i;
			binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(pl->predicate);
			for (i=1; i>=0; i--) {
				int v = pl->terms[i].variable;
				if (v >= 0) {
					kind *K = BinaryPredicates__term_kind(bp, i);
					if (K) {
						pcalc_prop *new_KIND = KindPredicates__new_atom(K, Terms__new_variable(v));
						new_KIND->saved_bp = bp;
						prop = Propositions__insert_atom(prop, pl_prev, new_KIND);
					}
					*changed = TRUE;
				}
			}
		}
	return prop;
}

#line 374 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__redundant_kinds(pcalc_prop *prop, int *changed) {
	int c1 = FALSE, c2 = FALSE;
	prop = Simplifications__simp_redundant_kinds_dash(prop, prop, 1, &c1);
	prop = Simplifications__simp_redundant_kinds_dash(prop, prop, 1, &c2);
	if ((c1) || (c2)) *changed = TRUE; else *changed = FALSE;
	return prop;
}

#line 395 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__simp_redundant_kinds_dash(pcalc_prop *prop,
	pcalc_prop *start_group, int start_level, int *changed) {
	pcalc_prop *optimal_kind_placings_domain[26], *optimal_kind_placings_statement[26];

	
{
#line 413 "services/calculus-module/Chapter 5/Simplifications.w"
	TRAVERSE_VARIABLE(pl);
	int blevel = start_level;
	TRAVERSE_PROPOSITION(pl, start_group) {
		if (Atoms__is_opener(pl->element)) {
			blevel++;
			if (blevel == 2)
				prop = Simplifications__simp_redundant_kinds_dash(prop, pl, 0, changed);
		}
		if (Atoms__is_closer(pl->element)) blevel--;
		if (blevel == 0) break;
	}

}
#line 399 "services/calculus-module/Chapter 5/Simplifications.w"
;
	
{
#line 456 "services/calculus-module/Chapter 5/Simplifications.w"
	TRAVERSE_VARIABLE(pl);
	int bvsp = 0, bound_vars_stack[26];
	int blevel = start_level, j;

	for (j=0; j<26; j++) {
		optimal_kind_placings_domain[j] = (start_level == 1)?NULL:start_group;
		optimal_kind_placings_statement[j] = optimal_kind_placings_domain[j];
	}

	TRAVERSE_PROPOSITION(pl, start_group) {
		if (Atoms__is_opener(pl->element)) blevel++;
		if (Atoms__is_closer(pl->element)) blevel--;
		if (blevel == 0) break;
		pcalc_prop *dom;
		if (Propositions__match(pl, 2,
				QUANTIFIER_ATOM, NULL,
				DOMAIN_OPEN_ATOM, &dom)) {
			if ((Atoms__is_existence_quantifier(pl)) ||
				(Atoms__is_nonexistence_quantifier(pl)))
				bound_vars_stack[bvsp++] = -1;
			else
				bound_vars_stack[bvsp++] = pl->terms[0].variable;
			optimal_kind_placings_domain[pl->terms[0].variable] = dom;
			optimal_kind_placings_statement[pl->terms[0].variable] = dom;
		} else if (Atoms__is_existence_quantifier(pl)) {
			optimal_kind_placings_domain[pl->terms[0].variable] = pl;
			optimal_kind_placings_statement[pl->terms[0].variable] = pl;
		}
		if (pl->element == DOMAIN_CLOSE_ATOM) {
			int v = bound_vars_stack[--bvsp];
			if (v >= 0) optimal_kind_placings_statement[v] = pl;
		}
	}

}
#line 400 "services/calculus-module/Chapter 5/Simplifications.w"
;
	
{
#line 522 "services/calculus-module/Chapter 5/Simplifications.w"
	TRAVERSE_VARIABLE(pl);
	int domain_passed[26], j;
	int blevel = start_level;

	for (j=0; j<26; j++) domain_passed[j] = FALSE;

	TRAVERSE_PROPOSITION(pl, start_group) {
		for (j=0; j<26; j++)
			if (pl == optimal_kind_placings_statement[j])
				domain_passed[j] = TRUE;
		if (Atoms__is_opener(pl->element)) blevel++;
		if (Atoms__is_closer(pl->element)) blevel--;
		if (blevel == 1) {
			if (KindPredicates__is_kind_atom(pl)) {
				kind *early_kind = KindPredicates__get_kind(pl);
				int v = pl->terms[0].variable;
				if ((v >= 0) && (early_kind)) {
					
{
#line 558 "services/calculus-module/Chapter 5/Simplifications.w"
	TRAVERSE_VARIABLE(gpl);
	int glevel = 1;
	TRAVERSE_PROPOSITION(gpl, pl) {
		if (Atoms__is_opener(gpl->element)) glevel++;
		if (gpl->element == DOMAIN_CLOSE_ATOM) {
			if (glevel > 1) glevel--;
		} else if (Atoms__is_closer(gpl->element)) glevel--;
		if (glevel == 0) break;
		if ((gpl != pl) && (KindPredicates__is_kind_atom(gpl)) && (v == gpl->terms[0].variable)) {
			
			kind *later_kind = KindPredicates__get_kind(gpl);
			if ((later_kind) && (Kinds__conforms_to(early_kind, later_kind))) {
				prop = Propositions__delete_atom(prop, gpl_prev);
				PROPOSITION_EDITED_REPEATING_CURRENT(gpl, prop);
			}
		}
	}

}
#line 539 "services/calculus-module/Chapter 5/Simplifications.w"
;
					
{
#line 577 "services/calculus-module/Chapter 5/Simplifications.w"
	pcalc_prop *best_place = optimal_kind_placings_domain[v];
	if (domain_passed[v]) best_place = optimal_kind_placings_statement[v];
	if (pl_prev != best_place) {
		int state = KindPredicates__is_unarticled_atom(pl_prev);
		prop = Propositions__delete_atom(prop, pl_prev); 
		pcalc_prop *new_K = KindPredicates__new_atom(early_kind,
			Terms__new_variable(v));
		KindPredicates__set_unarticled(new_K, state);
		prop = Propositions__insert_atom(prop, best_place, new_K); 
		PROPOSITION_EDITED_REPEATING_CURRENT(pl, prop);
	}

}
#line 540 "services/calculus-module/Chapter 5/Simplifications.w"
;
				}
			}
		}
		if (blevel == 0) break;
	}

}
#line 401 "services/calculus-module/Chapter 5/Simplifications.w"
;
	
{
#line 624 "services/calculus-module/Chapter 5/Simplifications.w"
	TRAVERSE_VARIABLE(pl);
	int blevel = start_level;
	TRAVERSE_PROPOSITION(pl, start_group) {
		if (Atoms__is_opener(pl->element)) blevel++;
		if (Atoms__is_closer(pl->element)) blevel--;
		if (blevel == 1) {
			if (KindPredicates__is_kind_atom(pl)) {
				kind *early_kind = KindPredicates__get_kind(pl);
				parse_node *spec = pl->terms[0].constant;
				kind *K = RVALUE_TO_KIND_FUNCTION(spec);
				if ((K) && (Kinds__Behaviour__is_subkind_of_object(early_kind) == FALSE) &&
					(Kinds__conforms_to(early_kind, K))) {
					prop = Propositions__delete_atom(prop, pl_prev);
					PROPOSITION_EDITED_REPEATING_CURRENT(pl, prop);
				}
			}
		}
	}

}
#line 402 "services/calculus-module/Chapter 5/Simplifications.w"
;

	return prop;
}

#line 656 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__turn_right_way_round(pcalc_prop *prop, int *changed) {
	TRAVERSE_VARIABLE(pl);

	*changed = FALSE;

	TRAVERSE_PROPOSITION(pl, prop) {
		binary_predicate *bp = Atoms__is_binary_predicate(pl);
		if ((bp) && (BinaryPredicates__is_the_wrong_way_round(bp))) {
			pcalc_term pt = pl->terms[0];
			pl->terms[0] = pl->terms[1];
			pl->terms[1] = pt;
			pl->predicate = STORE_POINTER_binary_predicate(BinaryPredicates__get_reversal(bp));
			PROPOSITION_EDITED(pl, prop);
		}
	}
	return prop;
}

#line 694 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__region_containment(pcalc_prop *prop, int *changed) {
	*changed = FALSE;
	#ifdef IF_MODULE
	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, prop) {
		binary_predicate *bp = Atoms__is_binary_predicate(pl);
		if (bp == R_containment) {
			int j;
			for (j=0; j<2; j++) {
				int regionality = FALSE, backdropping = FALSE;
				int beaten = FALSE, lined = FALSE;
				if (pl->terms[j].constant) {
					kind *KR = Specifications__to_kind(pl->terms[j].constant);
					if (Kinds__Behaviour__is_object_of_kind(KR, K_region)) {
						regionality = TRUE;
					}
					if ((K_dialogue_beat) && (Kinds__eq(KR, K_dialogue_beat)))
						beaten = TRUE;
				}
				if (pl->terms[1-j].constant) {
					kind *KB = Specifications__to_kind(pl->terms[1-j].constant);
					if (Kinds__Behaviour__is_object_of_kind(KB, K_backdrop))
						backdropping = TRUE;
					if ((K_dialogue_beat) && (Kinds__eq(KB, K_dialogue_line)))
						lined = TRUE;
					if ((K_dialogue_choice) && (Kinds__eq(KB, K_dialogue_choice)))
						lined = TRUE;
				}
				if ((regionality) && (!backdropping)) {
					pl->predicate = STORE_POINTER_binary_predicate(R_regional_containment);
					PROPOSITION_EDITED(pl, prop);
				}
				if ((beaten) || (lined)) {
					pl->predicate = STORE_POINTER_binary_predicate(R_dialogue_containment);
					PROPOSITION_EDITED(pl, prop);
				}
			}
		}
	}
	#endif
	return prop;
}

#line 762 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__reduce_predicates(pcalc_prop *prop, int *changed) {
	TRAVERSE_VARIABLE(pl);

	*changed = FALSE;

	TRAVERSE_PROPOSITION(pl, prop) {
		binary_predicate *bp = Atoms__is_binary_predicate(pl);
		if (bp)
			for (int j=0; j<2; j++)
				if (BinaryPredicates__get_term_as_fn_of_other(bp, j)) {
					pl->terms[1-j] = Terms__new_function(bp, pl->terms[1-j], 1-j);
					pl->predicate = STORE_POINTER_binary_predicate(R_equality);
					PROPOSITION_EDITED(pl, prop);
				}
	}
	return prop;
}

#line 791 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__eliminate_redundant_variables(pcalc_prop *prop, int *changed) {
	TRAVERSE_VARIABLE(pl);
	int level, binding_status[26], binding_level[26], binding_sequence[26];
	pcalc_prop *position_of_binding[26];

	*changed = FALSE;

	EliminateVariables:
	
{
#line 842 "services/calculus-module/Chapter 5/Simplifications.w"
	int j, c = 0, level = 0;

	for (j=0; j<26; j++) {
		binding_status[j] = NOT_BOUND_AT_ALL;
		binding_level[j] = 0; binding_sequence[j] = 0; position_of_binding[j] = NULL;
	}

	TRAVERSE_PROPOSITION(pl, prop) {
		if (Atoms__is_opener(pl->element)) level++;
		if (Atoms__is_closer(pl->element)) level--;
		if (Atoms__is_quantifier(pl)) {
			int v = pl->terms[0].variable;
			if (Atoms__is_existence_quantifier(pl)) binding_status[v] = BOUND_BY_EXISTS;
			else binding_status[v] = BOUND_BY_SOMETHING_ELSE;
			binding_level[v] = level;
			binding_sequence[v] = c;
			position_of_binding[v] = pl_prev;
		}
		c++;
	}

}
#line 799 "services/calculus-module/Chapter 5/Simplifications.w"
;
	level = 0;
	TRAVERSE_PROPOSITION(pl, prop) {
		if (Atoms__is_opener(pl->element)) level++;
		if (Atoms__is_closer(pl->element)) level--;
		if (Atoms__is_equality_predicate(pl)) {
			int j;
			for (j=1; j>=0; j--) {
				int var_to_sub = pl->terms[j].variable;
				int var_in_other_term = Terms__variable_underlying(&(pl->terms[1-j]));
				int var_is_redundant = FALSE, value_can_be_subbed = FALSE;
				
{
#line 889 "services/calculus-module/Chapter 5/Simplifications.w"
	if (var_to_sub >= 0) {
		if ((binding_status[var_to_sub] == BOUND_BY_EXISTS)
			&& (binding_level[var_to_sub] == level))
				var_is_redundant = TRUE;

		if ((var_in_other_term < 0)
			|| (binding_status[var_in_other_term] == NOT_BOUND_AT_ALL)
			|| (binding_sequence[var_in_other_term] < binding_sequence[var_to_sub]))
				value_can_be_subbed = TRUE;
	}

}
#line 810 "services/calculus-module/Chapter 5/Simplifications.w"
;
				if ((var_is_redundant) && (value_can_be_subbed)) {
					int permitted;
					Binding__substitute_term(prop, var_to_sub, pl->terms[1-j],
						TRUE, &permitted, changed);
					if (permitted) {
						LOGIF(PREDICATE_CALCULUS_WORKINGS, "Substituting %c <-- $0\n",
							pcalc_vars[var_to_sub], &(pl->terms[1-j]));
						
						prop = Propositions__delete_atom(prop, pl_prev);
						
						prop = Propositions__delete_atom(prop, position_of_binding[var_to_sub]);
						LOGIF(PREDICATE_CALCULUS_WORKINGS, "After deletion: $D\n", prop);
						binding_status[var_to_sub] = NOT_BOUND_AT_ALL;
						
						prop = Binding__substitute_term(prop, var_to_sub, pl->terms[1-j],
							FALSE, NULL, changed);
						*changed = TRUE;
						
						goto EliminateVariables;
					}
				}
			}
		}
	}
	Binding__renumber(prop, NULL); 
	return prop;
}

#line 924 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__not_related_to_something(pcalc_prop *prop, int *changed) {
	*changed = FALSE;
	#ifdef PRODUCE_NOTHING_VALUE_CALCULUS_CALLBACK
	TRAVERSE_VARIABLE(pl);

	TRAVERSE_PROPOSITION(pl, prop) {
		pcalc_prop *kind_atom;
		if (Propositions__match(pl, 3,
			NEGATION_OPEN_ATOM, NULL,
			PREDICATE_ATOM, &kind_atom, kind_up_family,
			NEGATION_CLOSE_ATOM, NULL)) {
			kind *K = KindPredicates__get_kind(kind_atom);
			if (Kinds__Behaviour__is_subkind_of_object(K)) {
				binary_predicate *bp = NULL;
				pcalc_term KIND_term = kind_atom->terms[0];
				if (KIND_term.function) bp = KIND_term.function->bp;
				if ((bp) && (Kinds__eq(K, BinaryPredicates__term_kind(bp, 1)))) {
					
					prop = Propositions__ungroup_after(prop, pl_prev, NULL);
					prop = Propositions__delete_atom(prop, pl_prev); 
					
					prop = Propositions__insert_atom(prop, pl_prev,
						Atoms__binary_PREDICATE_new(R_equality,
							KIND_term, Terms__new_constant(PRODUCE_NOTHING_VALUE_CALCULUS_CALLBACK())));
					PROPOSITION_EDITED(pl, prop);
				}
			}
		}
	}
	#endif
	return prop;
}

#if defined(IF_MODULE)
#line 971 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__convert_gerunds(pcalc_prop *prop, int *changed) {
	*changed = FALSE;

	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, prop)
		if ((pl->element == PREDICATE_ATOM) && (pl->arity == 2))
			for (int i=0; i<2; i++)
				if (AConditions__is_action_TEST_VALUE(pl->terms[i].constant))
					pl->terms[i].constant =
						AConditions__gerund_from_TEST_VALUE(pl->terms[i].constant);
	return prop;
}
#endif

#if defined(CORE_MODULE)
#line 1007 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__eliminate_to_have(pcalc_prop *prop, int *changed) {
	*changed = FALSE;

	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, prop) {
		if (Atoms__is_equality_predicate(pl)) {
			for (int i=0; i<2; i++)
				if ((pl->terms[i].function) &&
					(pl->terms[i].function->bp == a_has_b_predicate) &&
					(pl->terms[i].function->fn_of.constant) && (pl->terms[1-i].constant)) {
					parse_node *spec = pl->terms[i].function->fn_of.constant;
					if (Rvalues__is_CONSTANT_construction(spec, CON_property))
						
{
#line 1033 "services/calculus-module/Chapter 5/Simplifications.w"
	property *prn = Rvalues__to_property(spec);
	parse_node *po_spec =
		Lvalues__new_PROPERTY_VALUE(spec, pl->terms[1-i].constant);
	Node__set_text(po_spec, prn->name);
	int no_substitutions_made;
	prop = Simplifications__prop_substitute_prop_cons(prop, prn, po_spec,
		&no_substitutions_made, pl);
	if (no_substitutions_made > 0) {
		prop = Propositions__delete_atom(prop, pl_prev);
		PROPOSITION_EDITED_REPEATING_CURRENT(pl, prop);
	}

}
#line 1019 "services/calculus-module/Chapter 5/Simplifications.w"
;
				}
		}
	}

	return prop;
}
#endif

#if defined(CORE_MODULE)
#line 1053 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__prop_substitute_prop_cons(pcalc_prop *prop, property *prn,
	parse_node *po_spec, int *count, pcalc_prop *not_this) {
	TRAVERSE_VARIABLE(pl);
	int j, c = 0;
	TRAVERSE_PROPOSITION(pl, prop)
		if (pl != not_this)
			for (j=0; j<pl->arity; j++) {
				pcalc_term *pt = &(pl->terms[j]);
				while (pt->function) pt = &(pt->function->fn_of);
				if (pt->constant == NULL) continue;
				if (Rvalues__is_CONSTANT_construction(pt->constant, CON_property)) {
					property *tprn;
					tprn = Rvalues__to_property(pt->constant);
					if (tprn == prn) {
						pt->constant = po_spec;
						c++;
					}
				}
			}
	*count = c;
	return prop;
}
#endif

#line 1096 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__is_all_rooms(pcalc_prop *prop, int *changed) {
	*changed = FALSE;
	return prop;
	#ifdef IF_MODULE
	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, prop) {
		pcalc_prop *q_atom, *k_atom, *bp_atom;
		if ((Propositions__match(pl, 6,
			QUANTIFIER_ATOM, &q_atom,
			DOMAIN_OPEN_ATOM, NULL,
			PREDICATE_ATOM, &k_atom, kind_up_family,
			DOMAIN_CLOSE_ATOM, NULL,
			PREDICATE_ATOM, &bp_atom, NULL,
			END_PROP_HERE, NULL)) &&
			((Atoms__is_forall_quantifier(q_atom)) || (Atoms__is_notall_quantifier(q_atom))) &&
			(Kinds__eq(KindPredicates__get_kind(k_atom), K_room)) &&
			(bp_atom->arity == 2) &&
			(RETRIEVE_POINTER_binary_predicate(bp_atom->predicate) == R_equality)) {
			int j, v = k_atom->terms[0].variable;
			for (j=0; j<2; j++) {
				if ((bp_atom->terms[1-j].variable == v) && (v >= 0)) {
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__delete_atom(prop, pl_prev); 
					if (Atoms__is_notall_quantifier(q_atom))
						prop = Propositions__insert_atom(prop, pl_prev,
							Atoms__new(NEGATION_CLOSE_ATOM));
					prop = Propositions__insert_atom(prop, pl_prev,
						WherePredicates__everywhere_up(bp_atom->terms[j]));
					if (Atoms__is_notall_quantifier(q_atom))
						prop = Propositions__insert_atom(prop, pl_prev,
							Atoms__new(NEGATION_OPEN_ATOM));
					PROPOSITION_EDITED(pl, prop);
					break;
				}
			}
		}
		if ((Propositions__match(pl, 6,
			QUANTIFIER_ATOM, &q_atom,
			DOMAIN_OPEN_ATOM, NULL,
			PREDICATE_ATOM, &k_atom, kind_up_family,
			DOMAIN_CLOSE_ATOM, NULL,
			PREDICATE_ATOM, &bp_atom, NULL,
			END_PROP_HERE, NULL)) &&
			(Atoms__is_nonexistence_quantifier(q_atom)) &&
			(Kinds__eq(KindPredicates__get_kind(k_atom), K_room)) &&
			(KindPredicates__is_composited_atom(k_atom)) &&
			(bp_atom->arity == 2) &&
			(RETRIEVE_POINTER_binary_predicate(bp_atom->predicate) == R_equality)) {
			int j, v = k_atom->terms[0].variable;
			for (j=0; j<2; j++) {
				if ((bp_atom->terms[1-j].variable == v) && (v >= 0)) {
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__delete_atom(prop, pl_prev); 
					prop = Propositions__insert_atom(prop, pl_prev,
						WherePredicates__nowhere_up(bp_atom->terms[j]));
					PROPOSITION_EDITED(pl, prop);
					break;
				}
			}
		}
	}
	return prop;
	#endif
}

#line 1174 "services/calculus-module/Chapter 5/Simplifications.w"
pcalc_prop *Simplifications__everywhere_and_nowhere(pcalc_prop *prop, int *changed) {
	*changed = FALSE;
	#ifdef IF_MODULE
	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, prop) {
		pcalc_prop *q_atom, *k_atom, *bp_atom;
		if ((Propositions__match(pl, 6,
			QUANTIFIER_ATOM, &q_atom,
			DOMAIN_OPEN_ATOM, NULL,
			PREDICATE_ATOM, &k_atom, kind_up_family,
			DOMAIN_CLOSE_ATOM, NULL,
			PREDICATE_ATOM, &bp_atom, NULL,
			END_PROP_HERE, NULL)) &&
			((Atoms__is_forall_quantifier(q_atom)) ||
				(Atoms__is_notall_quantifier(q_atom)) ||
				(Atoms__is_nonexistence_quantifier(q_atom))) &&
			(Kinds__eq(KindPredicates__get_kind(k_atom), K_room)) &&
			(bp_atom->arity == 2)) {
			binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(bp_atom->predicate);
			if (((Atoms__is_nonexistence_quantifier(q_atom) == FALSE) && (bp == R_containment)) ||
				(bp == R_room_containment)) {
				int j, v = k_atom->terms[0].variable;
				for (j=0; j<2; j++) {
					if ((bp_atom->terms[1-j].variable == v) && (v >= 0)) {
						prop = Propositions__delete_atom(prop, pl_prev); 
						prop = Propositions__delete_atom(prop, pl_prev); 
						prop = Propositions__delete_atom(prop, pl_prev); 
						prop = Propositions__delete_atom(prop, pl_prev); 
						prop = Propositions__delete_atom(prop, pl_prev); 
						if (Atoms__is_notall_quantifier(q_atom))
							prop = Propositions__insert_atom(prop, pl_prev,
								Atoms__new(NEGATION_CLOSE_ATOM));
						pcalc_prop *new_atom;
						if (Atoms__is_nonexistence_quantifier(q_atom))
							new_atom = WherePredicates__nowhere_up(bp_atom->terms[j]);
						else
							new_atom = WherePredicates__everywhere_up(bp_atom->terms[j]);
						prop = Propositions__insert_atom(prop, pl_prev, new_atom);
						if (Atoms__is_notall_quantifier(q_atom))
							prop = Propositions__insert_atom(prop, pl_prev,
								Atoms__new(NEGATION_OPEN_ATOM));
						PROPOSITION_EDITED(pl, prop);
						break;
					}
				}
			}
		}
	}
	#endif
	return prop;
}
