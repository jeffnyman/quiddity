/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 227 "services/kinds-module/Chapter 2/Familiar Kinds.w"
nonterminal *notable_linguistic_kinds_NTM = NULL;

#line 234 "services/kinds-module/Chapter 2/Familiar Kinds.w"
nonterminal *notable_object_kinds_NTM = NULL;

#line 42 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *if_parsing_phrase_tokens_NTM = NULL;

#line 52 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_prototype_NTM = NULL;

#line 65 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_as_name_token_NTM = NULL;

#line 72 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_abbreviating_NTM = NULL;

#line 80 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_NTM = NULL;

#line 91 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_articled_NTM = NULL;

#line 99 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_variable_definition_NTM = NULL;

#line 110 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_base_kind_NTM = NULL;

#line 150 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_irregular_kind_construction_NTM = NULL;

#line 216 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_construction_NTM = NULL;

#line 291 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_single_term_NTM = NULL;

#line 296 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_optional_term_NTM = NULL;

#line 303 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_tupled_term_NTM = NULL;

#line 308 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_tuple_list_NTM = NULL;

#line 400 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_of_kind_NTM = NULL;

#line 437 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_variable_NTM = NULL;

#line 452 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_formal_variable_NTM = NULL;

#line 465 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_formal_variable_singular_NTM = NULL;

#line 479 "services/kinds-module/Chapter 2/Describing Kinds.w"
nonterminal *k_kind_variable_texts_NTM = NULL;

#line 30 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind *K_value = NULL;
kind *K_stored_value = NULL;
kind *K_pointer_value = NULL;
kind *K_sayable_value = NULL;
kind *K_understandable_value = NULL;
kind *K_arithmetic_value = NULL;
kind *K_real_arithmetic_value = NULL;
kind *K_enumerated_value = NULL;

#line 44 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind_constructor *CON_TUPLE_ENTRY = NULL;
kind *K_void = NULL;
kind_constructor *CON_VOID = NULL;

#line 77 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind *K_nil = NULL;
kind_constructor *CON_NIL = NULL;
kind *K_unknown = NULL;
kind_constructor *CON_UNKNOWN = NULL;

#line 87 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind_constructor *CON_INTERMEDIATE = NULL;

#line 93 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind_constructor *CON_KIND_VARIABLE = NULL;

#line 100 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind *K_equation = NULL;
kind *K_grammatical_gender = NULL;
kind *K_natural_language = NULL;
kind *K_number = NULL;
kind *K_object = NULL;
kind *K_abstract_object = NULL;
kind *K_real_number = NULL;
kind *K_response = NULL;
kind *K_snippet = NULL;
kind *K_table = NULL;
kind *K_text = NULL;
kind *K_truth_state = NULL;
kind *K_unicode_character = NULL;
kind *K_use_option = NULL;
kind *K_verb = NULL;
kind *K_version_number = NULL;

#line 132 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind *K_rulebook_outcome = NULL;
kind *K_understanding = NULL;

#line 138 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind_constructor *CON_list_of = NULL;
kind_constructor *CON_description = NULL;
kind_constructor *CON_relation = NULL;
kind_constructor *CON_rule = NULL;
kind_constructor *CON_rulebook = NULL;
kind_constructor *CON_activity = NULL;
kind_constructor *CON_phrase = NULL;
kind_constructor *CON_property = NULL;
kind_constructor *CON_table_column = NULL;
kind_constructor *CON_combination = NULL;
kind_constructor *CON_variable = NULL;

#line 234 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
kind *values_of_kind_variables[MAX_KIND_VARIABLES];

#line 175 "services/kinds-module/Chapter 4/Kind Constructors.w"
kind *latest_base_kind_of_value = NULL;

#line 19 "services/kinds-module/Chapter 1/Kinds Module.w"
void KindsModule__start(void) {
	Writers__register_writer('u', &Kinds__Textual__writer);
	Writers__register_logger('Q', Kinds__Dimensions__logger);
	Log__declare_aspect(KIND_CHANGES_DA, U"kind changes", FALSE, TRUE);
	Log__declare_aspect(KIND_CHECKING_DA, U"kind checking", FALSE, FALSE);
	Log__declare_aspect(KIND_CREATIONS_DA, U"kind creations", FALSE, FALSE);
	Log__declare_aspect(MATCHING_DA, U"matching", FALSE, FALSE);
	KindsModule__set_internal_NTIs();
}
void KindsModule__end(void) {
}

#line 34 "services/kinds-module/Chapter 1/Kinds Module.w"
void KindsModule__set_internal_NTIs(void) {
	NTI__give_nt_reserved_incidence_bit(k_kind_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_kind_of_kind_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_base_kind_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_kind_construction_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_kind_variable_texts_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_kind_variable_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_formal_variable_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_irregular_kind_construction_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_variable_definition_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_single_term_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_optional_term_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_tupled_term_NTM, COMMON_NOUN_RES_NT_BIT);
	NTI__give_nt_reserved_incidence_bit(k_tuple_list_NTM, COMMON_NOUN_RES_NT_BIT);
}

#line 69 "services/kinds-module/Chapter 1/Kinds Module.w"
void KindsModule__problem_handler(int err_no, parse_node *pn, text_stream *E,
	kind *K1, kind *K2) {
	#ifdef PROBLEM_KINDS_CALLBACK
	PROBLEM_KINDS_CALLBACK(err_no, pn, E, K1, K2);
	#endif
	#ifndef PROBLEM_KINDS_CALLBACK
	TEMPORARY_TEXT(text)
	if (pn) WRITE_TO(text, "%+W", Node__get_text(pn));
	if (E) WRITE_TO(text, "%S", E);
	switch (err_no) {
		case DimensionRedundant_KINDERROR:
			Errors__with_text("multiplication rule given twice: %S", text);
			break;
		case DimensionNotBaseKOV_KINDERROR:
			Errors__with_text("multiplication rule too complex: %S", text);
			break;
		case NonDimensional_KINDERROR:
			Errors__with_text("multiplication rule quotes non-numerical kinds: %S", text);
			break;
		case ImproperSubtraction_KINDERROR:
			Errors__with_text("subtraction rules can only subtract a dimensionless kind from itself", text);
			break;
		case UnitSequenceOverflow_KINDERROR:
			Errors__with_text("multiplication rule far too complex: %S", text);
			break;
		case DimensionsInconsistent_KINDERROR:
			Errors__with_text("multiplication rule creates inconsistency: %S", text);
			break;
		case KindUnalterable_KINDERROR:
			Errors__with_text("making this subkind would lead to a contradiction: %S", text);
			break;
		case KindsCircular_KINDERROR:
			Errors__with_text("making this subkind would lead to a circularity: %S", text);
			break;
		case KindsCircular2_KINDERROR:
			Errors__with_text("making this subkind would a kind being its own subkind: %S", text);
			break;
		case LPCantScaleYet_KINDERROR:
			Errors__with_text("tries to scale a value with no point of reference: %S", text);
			break;
		case LPCantScaleTwice_KINDERROR:
			Errors__with_text("tries to scale a value which has already been scaled: %S", text);
			break;
		case NeptuneError_KINDERROR:
			Errors__with_text("error in Neptune file: %S", text);
			break;
		default: internal_error("unimplemented problem message");
	}
	DISCARD_TEXT(text)
	#endif
}

#line 70 "services/kinds-module/Chapter 2/Kinds.w"
int no_base_kinds_created = 0;
int no_intermediate_kinds_created = 0;
int no_constructed_kinds_created = 0;

#line 81 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__base_construction(kind_constructor *con) {
	if (con == NULL) internal_error("impossible construction");
	if ((con == CON_KIND_VARIABLE) || (con == CON_INTERMEDIATE))
		internal_error("forbidden construction");
	switch (KindConstructors__arity(con)) {
		case 1:
			if (con == CON_list_of) return Kinds__unary_con(con, NULL);
			return Kinds__unary_con(con, K_value);
		case 2: return Kinds__binary_con(con, K_value, K_value);
	}
	kind **cache = KindConstructors__cache_location(con);
	if (cache) { if (*cache) return *cache; }
	kind *K;
	
{
#line 175 "services/kinds-module/Chapter 2/Kinds.w"
	K = CREATE(kind);
	K->construct = NULL;
	K->intermediate_result = NULL;
	K->kind_variable_number = 0;
	int i;
	for (i=0; i<MAX_KIND_CONSTRUCTION_ARITY; i++) K->kc_args[i] = NULL;

}
#line 94 "services/kinds-module/Chapter 2/Kinds.w"
;
	K->construct = con;
	if (cache) *cache = K;
	no_base_kinds_created++;
	return K;
}

#line 111 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__intermediate_construction(unit_sequence *ik) {
	if (ik == NULL) internal_error("made unknown as Kinds__intermediate_construction");
	kind *K;
	
{
#line 175 "services/kinds-module/Chapter 2/Kinds.w"
	K = CREATE(kind);
	K->construct = NULL;
	K->intermediate_result = NULL;
	K->kind_variable_number = 0;
	int i;
	for (i=0; i<MAX_KIND_CONSTRUCTION_ARITY; i++) K->kc_args[i] = NULL;

}
#line 114 "services/kinds-module/Chapter 2/Kinds.w"
;
	K->construct = CON_INTERMEDIATE;
	K->intermediate_result = CREATE(unit_sequence);
	*(K->intermediate_result) = *ik;
	no_intermediate_kinds_created++;
	return K;
}

#line 126 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__var_construction(int N, kind *declaration) {
	if ((N == 0) || (N > MAX_KIND_VARIABLES)) internal_error("bad kind variable");
	kind *K;
	
{
#line 175 "services/kinds-module/Chapter 2/Kinds.w"
	K = CREATE(kind);
	K->construct = NULL;
	K->intermediate_result = NULL;
	K->kind_variable_number = 0;
	int i;
	for (i=0; i<MAX_KIND_CONSTRUCTION_ARITY; i++) K->kc_args[i] = NULL;

}
#line 129 "services/kinds-module/Chapter 2/Kinds.w"
;
	K->construct = CON_KIND_VARIABLE;
	K->kind_variable_number = N;
	K->kc_args[0] = declaration;
	return K;
}

#line 149 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__unary_con(kind_constructor *con, kind *X) {
	kind *K;
	if (KindConstructors__arity(con) != 1) internal_error("bad unary construction");
	
{
#line 175 "services/kinds-module/Chapter 2/Kinds.w"
	K = CREATE(kind);
	K->construct = NULL;
	K->intermediate_result = NULL;
	K->kind_variable_number = 0;
	int i;
	for (i=0; i<MAX_KIND_CONSTRUCTION_ARITY; i++) K->kc_args[i] = NULL;

}
#line 152 "services/kinds-module/Chapter 2/Kinds.w"
;
	K->construct = con; K->kc_args[0] = X;
	no_constructed_kinds_created++;
	return K;
}

#line 158 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__binary_con(kind_constructor *con, kind *X, kind *Y) {
	kind *K;
	if (KindConstructors__arity(con) != 2) internal_error("bad binary construction");
	
{
#line 175 "services/kinds-module/Chapter 2/Kinds.w"
	K = CREATE(kind);
	K->construct = NULL;
	K->intermediate_result = NULL;
	K->kind_variable_number = 0;
	int i;
	for (i=0; i<MAX_KIND_CONSTRUCTION_ARITY; i++) K->kc_args[i] = NULL;

}
#line 161 "services/kinds-module/Chapter 2/Kinds.w"
;
	K->construct = con; K->kc_args[0] = X; K->kc_args[1] = Y;
	no_constructed_kinds_created++;
	if (con == CON_phrase) {
		if ((X == NULL) || (Y == NULL)) internal_error("bad function kind");
		if (Y->construct == CON_TUPLE_ENTRY) internal_error("bizarre");
	}
	return K;
}

#line 208 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__function_kind(int no_args, kind **args, kind *return_K) {
	kind *arguments_K = K_void;
	for (int i=no_args-1; i>=0; i--)
		arguments_K = Kinds__binary_con(CON_TUPLE_ENTRY, args[i], arguments_K);
	if (return_K == NULL) return_K = K_nil;
	return Kinds__binary_con(CON_phrase, arguments_K, return_K);
}

#line 220 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__pair_kind(kind *X, kind *Y) {
	return Kinds__binary_con(CON_combination, X, Y);
}

#line 241 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__first_base_k(void) {
	kind_constructor *con;
	LOOP_OVER(con, kind_constructor)
		if ((con != CON_KIND_VARIABLE) && (con != CON_INTERMEDIATE))
			return Kinds__base_construction(con);
	return NULL;
}

#line 249 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__next_base_k(kind *K) {
	if (K == NULL) return NULL;
	kind_constructor *con = K->construct;
	do {
		con = NEXT_OBJECT(con, kind_constructor);
	} while ((con == CON_KIND_VARIABLE) || (con == CON_INTERMEDIATE));
	if (con == NULL) return NULL;
	return Kinds__base_construction(con);
}

#line 263 "services/kinds-module/Chapter 2/Kinds.w"
kind_constructor *Kinds__get_construct(kind *K) {
	if (K) return K->construct;
	return NULL;
}

#line 271 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__is_intermediate(kind *K) {
	if ((K) && (K->construct == CON_INTERMEDIATE)) return TRUE;
	return FALSE;
}

#line 276 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__get_variable_number(kind *K) {
	if ((K) && (K->construct == CON_KIND_VARIABLE)) return K->kind_variable_number;
	return -1;
}

#line 281 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__get_variable_stipulation(kind *K) {
	if ((K) && (K->construct == CON_KIND_VARIABLE)) return K->kc_args[0];
	return NULL;
}

#line 289 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__is_proper_constructor(kind *K) {
	if (Kinds__arity_of_constructor(K) > 0) return TRUE;
	return FALSE;
}

#line 294 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__arity_of_constructor(kind *K) {
	if (K) return KindConstructors__arity(K->construct);
	return 0;
}

#line 302 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__unary_construction_material(kind *K) {
	if (Kinds__arity_of_constructor(K) != 1) return NULL;
	return K->kc_args[0];
}

#line 310 "services/kinds-module/Chapter 2/Kinds.w"
void Kinds__binary_construction_material(kind *K, kind **X, kind **Y) {
	if (Kinds__arity_of_constructor(K) != 2) {
		if (X) *X = NULL;
		if (Y) *Y = NULL;
	} else {
		if (X) *X = K->kc_args[0];
		if (Y) *Y = K->kc_args[1];
	}
}

#line 324 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__contains(kind *K, kind_constructor *con) {
	if (K == NULL) return FALSE;
	if (K->construct == con) return TRUE;
	for (int i=0; i<MAX_KIND_CONSTRUCTION_ARITY; i++)
		if (Kinds__contains(K->kc_args[i], con))
			return TRUE;
	return FALSE;
}

#line 346 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__substitute(kind *K, kind **meanings, int *changed, int contra) {
	return Kinds__substitute_inner(K, meanings, changed, contra, COVARIANT);
}
kind *Kinds__substitute_inner(kind *K, kind **meanings, int *changed, int contra,
	int way_in) {
	if (meanings == NULL) meanings = values_of_kind_variables;
	int N = Kinds__get_variable_number(K);
	if (N > 0) {
		*changed = TRUE;
		if ((contra) && (way_in == CONTRAVARIANT) && (Kinds__eq(meanings[N], K_value)))
			return K_nil;
		return meanings[N];
	}
	if (Kinds__is_proper_constructor(K)) {
		kind *X = NULL, *X_after = NULL, *Y = NULL, *Y_after = NULL;
		int tx = FALSE, ty = FALSE;
		int a = Kinds__arity_of_constructor(K);
		if (a == 1) {
			X = Kinds__unary_construction_material(K);
			X_after = Kinds__substitute_inner(X, meanings, &tx, contra,
				KindConstructors__variance(Kinds__get_construct(K), 0));
			if (tx) {
				*changed = TRUE;
				return Kinds__unary_con(K->construct, X_after);
			}
		} else {
			Kinds__binary_construction_material(K, &X, &Y);
			int vx = KindConstructors__variance(Kinds__get_construct(K), 0);
			int vy = KindConstructors__variance(Kinds__get_construct(K), 1);
			if (Kinds__get_construct(K) == CON_TUPLE_ENTRY) {
				vx = way_in; vy = way_in;
			}
			X_after = Kinds__substitute_inner(X, meanings, &tx, contra, vx);
			Y_after = Kinds__substitute_inner(Y, meanings, &ty, contra, vy);
			if ((tx) || (ty)) {
				*changed = TRUE;
				return Kinds__binary_con(K->construct, X_after, Y_after);
			}
		}
	}
	return K;
}

#line 398 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__weaken(kind *K, kind *W) {
	if (Kinds__is_proper_constructor(K)) {
		kind *X = NULL, *Y = NULL;
		int a = Kinds__arity_of_constructor(K);
		if (a == 1) {
			X = Kinds__unary_construction_material(K);
			kind *WX = X;
			if (KindConstructors__variance(K->construct, 0) == COVARIANT) WX = Kinds__weaken(X, W);
			return Kinds__unary_con(K->construct, WX);
		} else {
			Kinds__binary_construction_material(K, &X, &Y);
			kind *WX = X, *WY = Y;
			if (KindConstructors__variance(K->construct, 0) == COVARIANT) WX = Kinds__weaken(X, W);
			if (KindConstructors__variance(K->construct, 1) == COVARIANT) WY = Kinds__weaken(Y, W);
			return Kinds__binary_con(K->construct, WX, WY);
		}
	} else {
		if ((K) && (Kinds__conforms_to(K, W)) && (Kinds__eq(K, K_nil) == FALSE) &&
			(Kinds__eq(K, K_void) == FALSE)) return W;
	}
	return K;
}

#line 426 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__dereference_properties(kind *K) {
	if ((K) && (K->construct == CON_property))
		return Kinds__unary_construction_material(K);
	if (Kinds__is_proper_constructor(K)) {
		kind *X = NULL, *Y = NULL;
		int a = Kinds__arity_of_constructor(K);
		if (a == 1) {
			X = Kinds__unary_construction_material(K);
			return Kinds__unary_con(K->construct,
				Kinds__dereference_properties(X));
		} else {
			Kinds__binary_construction_material(K, &X, &Y);
			return Kinds__binary_con(K->construct,
				Kinds__dereference_properties(X), Kinds__dereference_properties(Y));
		}
	}
	return K;
}

#line 456 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__new_base(wording W, kind *super) {
	#ifdef PROTECTED_MODEL_PROCEDURE
	PROTECTED_MODEL_PROCEDURE;
	#endif

	kind *K = Kinds__base_construction(
		KindConstructors__new(Kinds__get_construct(super), NULL, TL_IS_5095,
			BASE_CONSTRUCTOR_GRP));

	
{
#line 480 "services/kinds-module/Chapter 2/Kinds.w"
	noun *nt = NULL;
	#ifdef REGISTER_NOUN_KINDS_CALLBACK
	nt = REGISTER_NOUN_KINDS_CALLBACK(K, super, W, STORE_POINTER_kind_constructor(K->construct));
	#endif
	#ifndef REGISTER_NOUN_KINDS_CALLBACK
	nt = Nouns__new_common_noun(W, NEUTER_GENDER,
		ADD_TO_LEXICON_NTOPT + WITH_PLURAL_FORMS_NTOPT,
		KIND_SLOW_MC, STORE_POINTER_kind_constructor(K->construct), NULL);
	#endif
	KindConstructors__attach_noun(K->construct, nt);

}
#line 465 "services/kinds-module/Chapter 2/Kinds.w"
;

	FamiliarKinds__notice_new_kind(K, W);
	#ifdef NEW_BASE_KINDS_CALLBACK
	NEW_BASE_KINDS_CALLBACK(K, super, Kinds__Behaviour__get_identifier(K), W);
	#endif

	Kinds__make_subkind_inner(K, super);

	latest_base_kind_of_value = K;
	LOGIF(KIND_CREATIONS, "Created base kind %u\n", K);
	return K;
}

#line 495 "services/kinds-module/Chapter 2/Kinds.w"
void Kinds__make_subkind(kind *sub, kind *super) {
	#ifdef PROTECTED_MODEL_PROCEDURE
	PROTECTED_MODEL_PROCEDURE;
	#endif
	if (sub == NULL) {
		LOG("Tried to set kind to %u\n", super);
		internal_error("Tried to set the kind of a null kind");
	}
	#ifdef HIERARCHY_VETO_MOVE_KINDS_CALLBACK
	if (HIERARCHY_VETO_MOVE_KINDS_CALLBACK(sub, super)) return;
	#endif
	kind *existing = Latticework__super(sub);
	switch (Kinds__compatible(existing, super)) {
		case NEVER_MATCH:
			LOG("Tried to make %u a kind of %u\n", sub, super);
			if (problem_count == 0)
				KindsModule__problem_handler(KindUnalterable_KINDERROR,
					Kinds__Behaviour__get_superkind_set_at(sub), NULL, super, existing);
			break;
		case SOMETIMES_MATCH:
			Kinds__make_subkind_inner(sub, super);
			break;
	}
}

#line 520 "services/kinds-module/Chapter 2/Kinds.w"
void Kinds__make_subkind_inner(kind *sub, kind *super) {
	if (Kinds__eq(super, sub)) {
		if (problem_count == 0)
			KindsModule__problem_handler(KindsCircular2_KINDERROR,
				Kinds__Behaviour__get_superkind_set_at(sub), NULL, super, sub);
		return;
	}
	kind *K = super;
	while (K) {
		if (Kinds__eq(K, sub)) {
			if (problem_count == 0)
				KindsModule__problem_handler(KindsCircular_KINDERROR,
					Kinds__Behaviour__get_superkind_set_at(super), NULL, super,
					Latticework__super(sub));
			return;
		}
		K = Latticework__super(K);
	}
	#ifdef HIERARCHY_MOVE_KINDS_CALLBACK
	HIERARCHY_MOVE_KINDS_CALLBACK(sub, super);
	#endif
	Kinds__Behaviour__set_superkind_set_at(sub, current_sentence);
	LOGIF(KIND_CHANGES, "Making %u a subkind of %u\n", sub, super);
}

#line 548 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__read_kind_marking_from_vocabulary(vocabulary_entry *ve) {
	return ve->means.one_word_kind;
}
void Kinds__mark_vocabulary_as_kind(vocabulary_entry *ve, kind *K) {
	ve->means.one_word_kind = K;
	Vocabulary__set_flags(ve, KIND_FAST_MC);
	NTI__mark_vocabulary(ve, k_kind_NTM);
}

#line 565 "services/kinds-module/Chapter 2/Kinds.w"
kind *Kinds__variable_from_context(int v) {
	#ifdef KIND_VARIABLE_FROM_CONTEXT
	return KIND_VARIABLE_FROM_CONTEXT(v);
	#endif
	#ifndef KIND_VARIABLE_FROM_CONTEXT
	return NULL;
	#endif
}

#line 599 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__eq(kind *K1, kind *K2) {
	if (K1 == NULL) { if (K2 == NULL) return TRUE; return FALSE; }
	if (K2 == NULL) return FALSE;
	if (K1->construct != K2->construct) return FALSE;
	if ((K1->intermediate_result) && (K2->intermediate_result == NULL)) return FALSE;
	if ((K1->intermediate_result == NULL) && (K2->intermediate_result)) return FALSE;
	if ((K1->intermediate_result) &&
		(Kinds__Dimensions__compare_unit_sequences(
			K1->intermediate_result, K2->intermediate_result) == FALSE)) return FALSE;
	if (Kinds__get_variable_number(K1) != Kinds__get_variable_number(K2))
		return FALSE;
	for (int i=0; i<MAX_KIND_CONSTRUCTION_ARITY; i++)
		if (Kinds__eq(K1->kc_args[i], K2->kc_args[i]) == FALSE)
			return FALSE;
	return TRUE;
}

#line 616 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__ne(kind *K1, kind *K2) {
	return (Kinds__eq(K1, K2))?FALSE:TRUE;
}

#line 628 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__conforms_to(kind *from, kind *to) {
	if (Latticework__order_relation(from, to, FALSE) == ALWAYS_MATCH)
		return TRUE;
	return FALSE;
}

#line 634 "services/kinds-module/Chapter 2/Kinds.w"
int Kinds__compatible(kind *from, kind *to) {
	if (Kinds__eq(from, to)) return ALWAYS_MATCH;

	LOGIF(KIND_CHECKING, "(Is the kind %u compatible with %u?", from, to);
	switch(Latticework__order_relation(from, to, TRUE)) {
		case NEVER_MATCH: LOGIF(KIND_CHECKING, " No)\n"); return NEVER_MATCH;
		case ALWAYS_MATCH: LOGIF(KIND_CHECKING, " Yes)\n"); return ALWAYS_MATCH;
		case SOMETIMES_MATCH: LOGIF(KIND_CHECKING, " Sometimes)\n"); return SOMETIMES_MATCH;
	}

	internal_error("bad return value from Kinds__compatible"); return NEVER_MATCH;
}

#line 163 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind_constructor **FamiliarKinds__known_con(text_stream *sn) {
	IDENTIFIERS_CORRESPOND("ACTIVITY_TY", &CON_activity);
	IDENTIFIERS_CORRESPOND("COMBINATION_TY", &CON_combination);
	IDENTIFIERS_CORRESPOND("DESCRIPTION_OF_TY", &CON_description);
	IDENTIFIERS_CORRESPOND("INTERMEDIATE_TY", &CON_INTERMEDIATE);
	IDENTIFIERS_CORRESPOND("KIND_VARIABLE_TY", &CON_KIND_VARIABLE);
	IDENTIFIERS_CORRESPOND("LIST_OF_TY", &CON_list_of);
	IDENTIFIERS_CORRESPOND("PHRASE_TY", &CON_phrase);
	IDENTIFIERS_CORRESPOND("NIL_TY", &CON_NIL);
	IDENTIFIERS_CORRESPOND("VOID_TY", &CON_VOID);
	IDENTIFIERS_CORRESPOND("PROPERTY_TY", &CON_property);
	IDENTIFIERS_CORRESPOND("RELATION_TY", &CON_relation);
	IDENTIFIERS_CORRESPOND("RULE_TY", &CON_rule);
	IDENTIFIERS_CORRESPOND("RULEBOOK_TY", &CON_rulebook);
	IDENTIFIERS_CORRESPOND("TABLE_COLUMN_TY", &CON_table_column);
	IDENTIFIERS_CORRESPOND("TUPLE_ENTRY_TY", &CON_TUPLE_ENTRY);
	IDENTIFIERS_CORRESPOND("UNKNOWN_TY", &CON_UNKNOWN);
	IDENTIFIERS_CORRESPOND("VARIABLE_TY", &CON_variable);
	return NULL;
}

#line 184 "services/kinds-module/Chapter 2/Familiar Kinds.w"
kind **FamiliarKinds__known_kind(text_stream *sn) {
	IDENTIFIERS_CORRESPOND("ARITHMETIC_VALUE_TY", &K_arithmetic_value);
	IDENTIFIERS_CORRESPOND("ENUMERATED_VALUE_TY", &K_enumerated_value);
	IDENTIFIERS_CORRESPOND("EQUATION_TY", &K_equation);
	IDENTIFIERS_CORRESPOND("TEXT_TY", &K_text);
	IDENTIFIERS_CORRESPOND("NUMBER_TY", &K_number);
	IDENTIFIERS_CORRESPOND("OBJECT_TY", &K_object);
	IDENTIFIERS_CORRESPOND("POINTER_VALUE_TY", &K_pointer_value);
	IDENTIFIERS_CORRESPOND("STORED_VALUE_TY", &K_stored_value);
	IDENTIFIERS_CORRESPOND("REAL_ARITHMETIC_VALUE_TY", &K_real_arithmetic_value);
	IDENTIFIERS_CORRESPOND("REAL_NUMBER_TY", &K_real_number);
	IDENTIFIERS_CORRESPOND("RESPONSE_TY", &K_response);
	IDENTIFIERS_CORRESPOND("RULEBOOK_OUTCOME_TY", &K_rulebook_outcome);
	IDENTIFIERS_CORRESPOND("SAYABLE_VALUE_TY", &K_sayable_value);
	IDENTIFIERS_CORRESPOND("UNDERSTANDABLE_VALUE_TY", &K_understandable_value);
	IDENTIFIERS_CORRESPOND("SNIPPET_TY", &K_snippet);
	IDENTIFIERS_CORRESPOND("TABLE_TY", &K_table);
	IDENTIFIERS_CORRESPOND("TRUTH_STATE_TY", &K_truth_state);
	IDENTIFIERS_CORRESPOND("UNDERSTANDING_TY", &K_understanding);
	IDENTIFIERS_CORRESPOND("UNKNOWN_TY", &K_unknown);
	IDENTIFIERS_CORRESPOND("UNICODE_CHARACTER_TY", &K_unicode_character);
	IDENTIFIERS_CORRESPOND("USE_OPTION_TY", &K_use_option);
	IDENTIFIERS_CORRESPOND("VALUE_TY", &K_value);
	IDENTIFIERS_CORRESPOND("VERB_TY", &K_verb);
	IDENTIFIERS_CORRESPOND("VERSION_NUMBER_TY", &K_version_number);
	IDENTIFIERS_CORRESPOND("NIL_TY", &K_nil);
	IDENTIFIERS_CORRESPOND("VOID_TY", &K_void);
	return NULL;
}

#line 214 "services/kinds-module/Chapter 2/Familiar Kinds.w"
int FamiliarKinds__is_known(text_stream *sn) {
	if (FamiliarKinds__known_con(sn)) return TRUE;
	if (FamiliarKinds__known_kind(sn)) return TRUE;
	return FALSE;
}

#line 220 "services/kinds-module/Chapter 2/Familiar Kinds.w"
int notable_linguistic_kinds_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 234 "services/kinds-module/Chapter 2/Familiar Kinds.w"
int notable_object_kinds_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 238 "services/kinds-module/Chapter 2/Familiar Kinds.w"
void FamiliarKinds__notice_new_kind(kind *K, wording W) {
	if (Preform__parse_nt_against_word_range(notable_linguistic_kinds_NTM, W, NULL, NULL)) {
		KindConstructors__mark_as_linguistic(K->construct);
		switch (most_recent_result) {
			case 0: K_natural_language = K;
				#ifdef NOTIFY_NATURAL_LANGUAGE_KINDS_CALLBACK
				NOTIFY_NATURAL_LANGUAGE_KINDS_CALLBACK(K);
				#endif
				break;
			case 1: K_grammatical_gender = K; break;
		}
	}
	if (Preform__parse_nt_against_word_range(notable_object_kinds_NTM, W, NULL, NULL)) {
		K_abstract_object = K;
	}
}

#line 89 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
kind *Latticework__super(kind *K) {
	if (Kinds__eq(K, K_real_arithmetic_value)) return K_arithmetic_value;
	if (Kinds__eq(K, K_enumerated_value)) return K_understandable_value;
	if (Kinds__eq(K, K_arithmetic_value)) return K_understandable_value;
	if (Kinds__eq(K, K_understandable_value)) return K_sayable_value;
	if (Kinds__eq(K, K_pointer_value)) return K_sayable_value;
	if (Kinds__eq(K, K_sayable_value)) return K_stored_value;
	if (Kinds__eq(K, K_stored_value)) return K_value;
	if (Kinds__eq(K, K_value)) return NULL;
	if (Kinds__eq(K, K_nil)) return NULL;
	if (Kinds__eq(K, K_void)) return NULL;
	#ifdef HIERARCHY_GET_SUPER_KINDS_CALLBACK
	kind *S = HIERARCHY_GET_SUPER_KINDS_CALLBACK(K);
	if (S) return S;
	#endif
	if (KindConstructors__compatible(K->construct, K_real_arithmetic_value->construct, FALSE))
		return K_real_arithmetic_value;
	if (KindConstructors__compatible(K->construct, K_enumerated_value->construct, FALSE))
		return K_enumerated_value;
	if (KindConstructors__compatible(K->construct, K_arithmetic_value->construct, FALSE))
		return K_arithmetic_value;
	if (KindConstructors__compatible(K->construct, K_pointer_value->construct, FALSE))
		return K_pointer_value;
	if (KindConstructors__compatible(K->construct, K_understandable_value->construct, FALSE))
		return K_understandable_value;
	if (KindConstructors__compatible(K->construct, K_sayable_value->construct, FALSE))
		return K_sayable_value;
	if (KindConstructors__compatible(K->construct, K_stored_value->construct, FALSE))
		return K_stored_value;
	return K_value;
}

#line 134 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
kind *Latticework__join(kind *K1, kind *K2) {
	return Latticework__j_or_m(K1, K2, 1);
}

#line 138 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
kind *Latticework__meet(kind *K1, kind *K2) {
	return Latticework__j_or_m(K1, K2, -1);
}

#line 142 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
kind *Latticework__j_or_m(kind *K1, kind *K2, int direction) {
	if (K1 == NULL) return K2;
	if (K2 == NULL) return K1;
	kind_constructor *con = K1->construct;
	int a1 = KindConstructors__arity(con);
	int a2 = KindConstructors__arity(K2->construct);
	if ((a1 > 0) || (a2 > 0)) {
		if (K2->construct != con) return K_value;
		kind *ka[MAX_KIND_CONSTRUCTION_ARITY] = { NULL, };
		for (int i=0; i<a1; i++)
			if (con->variance[i] == COVARIANT)
				ka[i] = Latticework__j_or_m(K1->kc_args[i], K2->kc_args[i], direction);
			else
				ka[i] = Latticework__j_or_m(K1->kc_args[i], K2->kc_args[i], -direction);
		if (a1 == 1) return Kinds__unary_con(con, ka[0]);
		else return Kinds__binary_con(con, ka[0], ka[1]);
	} else {
		
{
#line 178 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	if ((Kinds__eq(K1, K_nil))) return (direction > 0)?K2:K1;
	if ((Kinds__eq(K2, K_nil))) return (direction > 0)?K1:K2;

}
#line 159 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
		
{
#line 188 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	if ((Kinds__FloatingPoint__uses_floating_point(K1) == FALSE) &&
		(Kinds__FloatingPoint__uses_floating_point(K2)) &&
		(Kinds__eq(Kinds__FloatingPoint__real_equivalent(K1), K2)))
		return (direction > 0)?K2:K1;
	if ((Kinds__FloatingPoint__uses_floating_point(K2) == FALSE) &&
		(Kinds__FloatingPoint__uses_floating_point(K1)) &&
		(Kinds__eq(Kinds__FloatingPoint__real_equivalent(K2), K1)))
		return (direction > 0)?K1:K2;

}
#line 160 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
		if (Kinds__conforms_to(K1, K2)) return (direction > 0)?K2:K1;
		if (Kinds__conforms_to(K2, K1)) return (direction > 0)?K1:K2;
		if (direction > 0) {
			for (kind *K = K1; K; K = Latticework__super(K))
				if (Kinds__conforms_to(K2, K))
					return K;
			return K_value;
		} else {
			return K_nil;
		}
	}
}

#line 256 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
int kind_checker_mode = MATCH_KIND_VARIABLES_AS_SYMBOLS;

#line 275 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
void Latticework__unpack_kvd(kind **vals, kind_variable_declaration *kvd) {
	for (int i=0; i<27; i++) vals[i] = NULL;
	for (; kvd; kvd=kvd->next) vals[kvd->kv_number] = kvd->kv_value;
}

#line 287 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
int Latticework__order_relation(kind *from, kind *to, int allow_casts) {
	if (Kinds__get_variable_number(to) > 0) {
		kind *var_k = to, *other_k = from;
		
{
#line 392 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	switch(kind_checker_mode) {
		case MATCH_KIND_VARIABLES_AS_SYMBOLS:
			if (Kinds__get_variable_number(other_k) ==
				Kinds__get_variable_number(var_k)) return ALWAYS_MATCH;
			return NEVER_MATCH;
		case MATCH_KIND_VARIABLES_AS_UNIVERSAL: return ALWAYS_MATCH;
		default: {
			int vn = Kinds__get_variable_number(var_k);
			if (Kinds__get_variable_stipulation(var_k))
				
{
#line 427 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	switch(kind_checker_mode) {
		case MATCH_KIND_VARIABLES_INFERRING_VALUES:
			if (Latticework__order_relation(other_k,
				Kinds__get_variable_stipulation(var_k), allow_casts) != ALWAYS_MATCH)
				return NEVER_MATCH;
			LOGIF(KIND_CHECKING, "Inferring kind variable %d from %u (declaration %u)\n",
				vn, other_k, Kinds__get_variable_stipulation(var_k));
			values_of_kind_variables[vn] = other_k;
			kind_variable_declaration *kvd = CREATE(kind_variable_declaration);
			kvd->kv_number = vn;
			kvd->kv_value = other_k;
			kvd->next = NULL;
			return ALWAYS_MATCH;
		case MATCH_KIND_VARIABLES_AS_VALUES: return ALWAYS_MATCH;
	}

}
#line 401 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"

			else
				
{
#line 448 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	switch(kind_checker_mode) {
		case MATCH_KIND_VARIABLES_INFERRING_VALUES: return ALWAYS_MATCH;
		case MATCH_KIND_VARIABLES_AS_VALUES:
			LOGIF(KIND_CHECKING, "Checking %u against kind variable %d (=%u)\n",
				other_k, vn, values_of_kind_variables[vn]);
			if (Latticework__order_relation(other_k,
				values_of_kind_variables[vn], allow_casts) == NEVER_MATCH)
				return NEVER_MATCH;
			else
				return ALWAYS_MATCH;
	}

}
#line 403 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
		}
	}

}
#line 290 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
	}
	if (Kinds__get_variable_number(from) > 0) {
		kind *var_k = from, *other_k = to;
		
{
#line 392 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	switch(kind_checker_mode) {
		case MATCH_KIND_VARIABLES_AS_SYMBOLS:
			if (Kinds__get_variable_number(other_k) ==
				Kinds__get_variable_number(var_k)) return ALWAYS_MATCH;
			return NEVER_MATCH;
		case MATCH_KIND_VARIABLES_AS_UNIVERSAL: return ALWAYS_MATCH;
		default: {
			int vn = Kinds__get_variable_number(var_k);
			if (Kinds__get_variable_stipulation(var_k))
				
{
#line 427 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	switch(kind_checker_mode) {
		case MATCH_KIND_VARIABLES_INFERRING_VALUES:
			if (Latticework__order_relation(other_k,
				Kinds__get_variable_stipulation(var_k), allow_casts) != ALWAYS_MATCH)
				return NEVER_MATCH;
			LOGIF(KIND_CHECKING, "Inferring kind variable %d from %u (declaration %u)\n",
				vn, other_k, Kinds__get_variable_stipulation(var_k));
			values_of_kind_variables[vn] = other_k;
			kind_variable_declaration *kvd = CREATE(kind_variable_declaration);
			kvd->kv_number = vn;
			kvd->kv_value = other_k;
			kvd->next = NULL;
			return ALWAYS_MATCH;
		case MATCH_KIND_VARIABLES_AS_VALUES: return ALWAYS_MATCH;
	}

}
#line 401 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"

			else
				
{
#line 448 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	switch(kind_checker_mode) {
		case MATCH_KIND_VARIABLES_INFERRING_VALUES: return ALWAYS_MATCH;
		case MATCH_KIND_VARIABLES_AS_VALUES:
			LOGIF(KIND_CHECKING, "Checking %u against kind variable %d (=%u)\n",
				other_k, vn, values_of_kind_variables[vn]);
			if (Latticework__order_relation(other_k,
				values_of_kind_variables[vn], allow_casts) == NEVER_MATCH)
				return NEVER_MATCH;
			else
				return ALWAYS_MATCH;
	}

}
#line 403 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
		}
	}

}
#line 294 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
	}
	
{
#line 305 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	if ((Kinds__get_construct(from) == CON_list_of) &&
		(Kinds__eq(to, K_sayable_value))) {
		kind *CK = Kinds__unary_construction_material(from);
		if (Kinds__eq(CK, K_nil)) return ALWAYS_MATCH;
		if (CK == NULL) return ALWAYS_MATCH; 
		return Latticework__order_relation(CK, K_sayable_value, allow_casts);
	}

}
#line 296 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
	
{
#line 314 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	if (Kinds__eq(to, K_value)) return ALWAYS_MATCH;
	if (Kinds__eq(from, K_nil)) return ALWAYS_MATCH;

}
#line 297 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
	
{
#line 321 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	if ((to == NULL) && (from == NULL)) return ALWAYS_MATCH;
	if ((to == NULL) || (from == NULL)) return NEVER_MATCH;

}
#line 298 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
	
{
#line 325 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
	int f_a = KindConstructors__arity(from->construct);
	int t_a = KindConstructors__arity(to->construct);
	int arity = (f_a < t_a)?f_a:t_a;
	int o = ALWAYS_MATCH;
	if (from->construct != to->construct)
		o = Latticework__construct_compatible(from, to, allow_casts);
	int i, this_o = NEVER_MATCH, fallen = FALSE;
	for (i=0; i<arity; i++) {
		if ((Latticework__vacuous(from->kc_args[i])) && (Latticework__vacuous(to->kc_args[i])))
			continue;
		if (KindConstructors__variance(from->construct, i) == COVARIANT)
			this_o = Latticework__order_relation(from->kc_args[i], to->kc_args[i], allow_casts);
		else {
			this_o = Latticework__order_relation(to->kc_args[i], from->kc_args[i], allow_casts);
		}
		switch (this_o) {
			case NEVER_MATCH: o = this_o; break;
			case SOMETIMES_MATCH: if (o != NEVER_MATCH) { o = this_o; fallen = TRUE; } break;
		}
	}
	if ((fallen) && (to->construct != CON_list_of)) return NEVER_MATCH;
	return o;

}
#line 299 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
;
}

#line 349 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
int Latticework__vacuous(kind *K) {
	if ((Kinds__eq(K, K_nil)) || (Kinds__eq(K, K_void))) return TRUE;
	return FALSE;
}

#line 355 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
int Latticework__construct_compatible(kind *from, kind *to, int allow_casts) {
	kind *K = from;
	while (K) {
		if (Kinds__eq(K, to)) return ALWAYS_MATCH;
		K = Latticework__super(K);
	}
	if ((allow_casts) && (KindConstructors__find_cast(from->construct, to->construct)))
		return ALWAYS_MATCH;
	K = to;
	while (K) {
		if (Kinds__eq(K, from)) {
			#ifdef HIERARCHY_ALLOWS_SOMETIMES_MATCH_KINDS_CALLBACK
			if (HIERARCHY_ALLOWS_SOMETIMES_MATCH_KINDS_CALLBACK(from))
				return SOMETIMES_MATCH;
			#endif
			#ifndef HIERARCHY_ALLOWS_SOMETIMES_MATCH_KINDS_CALLBACK
			return SOMETIMES_MATCH;
			#endif
		}
		K = Latticework__super(K);
	}
	return NEVER_MATCH;
}

#line 464 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
void Latticework__show_variables(void) {
	LOG("Variables: ");
	for (int i=1; i<=26; i++) {
		kind *K = values_of_kind_variables[i];
		if (K == NULL) continue;
		LOG("%c=%u ", 'A'+i-1, K);
	}
	LOG("\n");
}

#line 474 "services/kinds-module/Chapter 2/The Lattice of Kinds.w"
void Latticework__show_frame_variables(void) {
	int shown = 0;
	for (int i=1; i<=26; i++) {
		kind *K = Kinds__variable_from_context(i);
		if (K) {
			if (shown++ == 0) LOGIF(MATCHING, "Stack frame uses kind variables: ");
			LOGIF(MATCHING, "%c=%u ", 'A'+i-1, K);
		}
	}
	if (shown == 0) LOGIF(MATCHING, "Stack frame sets no kind variables");
	LOGIF(MATCHING, "\n");
}

#line 37 "services/kinds-module/Chapter 2/Describing Kinds.w"
int kind_parsing_mode = NORMAL_KIND_PARSING;

#line 39 "services/kinds-module/Chapter 2/Describing Kinds.w"
int if_parsing_phrase_tokens_NTMR(wording W, int *X, void **XP) {

#line 43 "services/kinds-module/Chapter 2/Describing Kinds.w"
	if (kind_parsing_mode != NORMAL_KIND_PARSING) return TRUE;
	return FALSE;;
}

#line 47 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_prototype_NTMR(wording W, int *X, void **XP) {

#line 53 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int s = kind_parsing_mode;
	kind_parsing_mode = PHRASE_TOKEN_KIND_PARSING;
	int t = Preform__parse_nt_against_word_range(k_kind_NTM, W, NULL, NULL);
	kind_parsing_mode = s;
	if (t) { *XP = most_recent_result_p;; return TRUE; }
	return FALSE;;
}

#line 61 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_as_name_token_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 66 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 67 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 68 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 69 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 3: *XP = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 70 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 4: *XP = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 72 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_abbreviating_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 73 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 74 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *XP = Kinds__var_construction(R[2], RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 75 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 89 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 81 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 82 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 83 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 2: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 84 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 85 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 4: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 86 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 5: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 103 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_articled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 92 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 93 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 106 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_variable_definition_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 100 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 101 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *XP = Kinds__var_construction(R[2], RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 114 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_base_kind_NTMR(wording W, int *X, void **XP) {

#line 111 "services/kinds-module/Chapter 2/Describing Kinds.w"
	kind *K = NULL;
	if (Wordings__empty(W)) { return FALSE;; }
	if (Wordings__length(W) == 1)
		K = Kinds__read_kind_marking_from_vocabulary(Lexer__word(Wordings__first_wn(W)));
	if (K == NULL) {
		if (Preform__parse_nt_against_word_range(definite_article_NTM, Wordings__first_word(W), NULL, NULL)) { return FALSE;; }
		parse_node *p = Lexicon__retrieve(KIND_SLOW_MC, W);
		if (p) {
			excerpt_meaning *em = Node__get_meaning(p);
			general_pointer m = Lexicon__get_data(em);
			if (m.run_time_type_code == noun_usage_CLASS) {
				noun_usage *nu = RETRIEVE_POINTER_noun_usage(m);
				m = nu->noun_used->meaning;
			}
			K = Kinds__base_construction(RETRIEVE_POINTER_kind_constructor(m));
		} else {
			p = Lexicon__retrieve(NOUN_MC + EXACT_NOUN_MC, W);
			if (p) {
				noun_usage *nu = Nouns__disambiguate(p, TRUE);
				noun *nt = (nu)?(nu->noun_used):NULL;
				if (nt) K = Kinds__base_construction(
					RETRIEVE_POINTER_kind_constructor(Nouns__meaning(nt)));
			}
		}
	}
	if (K) { *XP = K;; return TRUE; }
	return FALSE;;
}

#line 140 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_irregular_kind_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 151 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *XP = K_text;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 152 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *XP = K_text;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 153 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 2: 
{
#line 166 "services/kinds-module/Chapter 2/Describing Kinds.w"
	#ifdef IF_MODULE
	if (K_stored_action == NULL) { return FALSE;; }
	*XP = K_stored_action;;
	#endif
	#ifndef IF_MODULE
	return FALSE;;
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 154 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 3: 
{
#line 166 "services/kinds-module/Chapter 2/Describing Kinds.w"
	#ifdef IF_MODULE
	if (K_stored_action == NULL) { return FALSE;; }
	*XP = K_stored_action;;
	#endif
	#ifndef IF_MODULE
	return FALSE;;
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 155 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 4: 
{
#line 175 "services/kinds-module/Chapter 2/Describing Kinds.w"
	*XP = Kinds__binary_con(CON_rulebook, K_object, RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 156 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 5: 
{
#line 178 "services/kinds-module/Chapter 2/Describing Kinds.w"
	*XP = Kinds__binary_con(CON_rulebook, K_object, RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 157 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 6: 
{
#line 181 "services/kinds-module/Chapter 2/Describing Kinds.w"
	*XP = Kinds__binary_con(CON_rulebook, K_object, K_void);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 158 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 7: 
{
#line 184 "services/kinds-module/Chapter 2/Describing Kinds.w"
	#ifdef IF_MODULE
	if (K_action_name == NULL) { return FALSE;; }
	*XP = Kinds__binary_con(CON_rulebook, K_action_name, K_void);;
	#endif
	#ifndef IF_MODULE
	return FALSE;;
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 159 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 8: 
{
#line 193 "services/kinds-module/Chapter 2/Describing Kinds.w"
	*XP = Kinds__binary_con(CON_rule, K_object, RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 160 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 9: 
{
#line 196 "services/kinds-module/Chapter 2/Describing Kinds.w"
	*XP = Kinds__binary_con(CON_rule, K_object, RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 161 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 10: 
{
#line 199 "services/kinds-module/Chapter 2/Describing Kinds.w"
	*XP = Kinds__binary_con(CON_rule, K_object, K_void);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 162 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 11: 
{
#line 202 "services/kinds-module/Chapter 2/Describing Kinds.w"
	#ifdef IF_MODULE
	if (K_action_name == NULL) { return FALSE;; }
	*XP = Kinds__binary_con(CON_rule, K_action_name, K_void);;
	#endif
	#ifndef IF_MODULE
	return FALSE;;
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 163 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 12: 
{
#line 211 "services/kinds-module/Chapter 2/Describing Kinds.w"
	*XP = Kinds__unary_con(CON_property, K_truth_state);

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

#line 238 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_construction_NTMR(wording W, int *X, void **XP) {

#line 217 "services/kinds-module/Chapter 2/Describing Kinds.w"
	kind_constructor *con;
	LOOP_OVER(con, kind_constructor)
		if (KindConstructors__arity(con) > 0) {
			wording X = W;
			wording Y = EMPTY_WORDING;
			if (Kinds__Textual__parse_constructor_name(con, &X, &Y))
				
{
#line 239 "services/kinds-module/Chapter 2/Describing Kinds.w"
	kind *KX = K_value, *KY = K_value;
	if (con->variance[0] == CONTRAVARIANT)
		KX = K_nil;
	if ((KindConstructors__arity(con) == 2) && (con->variance[1] == CONTRAVARIANT))
		KY = K_nil;

	
{
#line 272 "services/kinds-module/Chapter 2/Describing Kinds.w"
	if ((con == CON_rule) || (con == CON_rulebook)) {
		#ifdef IF_MODULE
		if (K_action_name) KX = K_action_name; else KX = K_void;
		#endif
		#ifndef IF_MODULE
		KX = K_void;
		#endif
		KY = K_void;
	}

}
#line 245 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
	if (Wordings__nonempty(X)) {
		int tupling = KindConstructors__tupling(con, 0);
		if ((tupling == 0) && (Preform__parse_nt_against_word_range(k_single_term_NTM, X, NULL, NULL))) KX = most_recent_result_p;
		else if ((tupling == 1) && (Preform__parse_nt_against_word_range(k_optional_term_NTM, X, NULL, NULL))) KX = most_recent_result_p;
		else if ((tupling >= 2) && (Preform__parse_nt_against_word_range(k_tupled_term_NTM, X, NULL, NULL))) KX = most_recent_result_p;
		else KX = NULL;
	}
	if (Wordings__nonempty(Y)) {
		int tupling = KindConstructors__tupling(con, 1);
		if ((tupling == 0) && (Preform__parse_nt_against_word_range(k_single_term_NTM, Y, NULL, NULL))) KY = most_recent_result_p;
		else if ((tupling == 1) && (Preform__parse_nt_against_word_range(k_optional_term_NTM, Y, NULL, NULL))) KY = most_recent_result_p;
		else if ((tupling >= 2) && (Preform__parse_nt_against_word_range(k_tupled_term_NTM, Y, NULL, NULL))) KY = most_recent_result_p;
		else KY = NULL;
	}
	
{
#line 285 "services/kinds-module/Chapter 2/Describing Kinds.w"
	if ((con == CON_relation) && (Wordings__empty(Y))) KY = KX;

}
#line 260 "services/kinds-module/Chapter 2/Describing Kinds.w"
;

	if ((KindConstructors__arity(con) == 1) && (KX)) {
		*XP = Kinds__unary_con(con, KX);; return TRUE;
	}
	if ((KindConstructors__arity(con) == 2) && (KX) && (KY)) {
		*XP = Kinds__binary_con(con, KX, KY);; return TRUE;
	}

}
#line 223 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
		}
	return FALSE;;
}

#line 228 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_single_term_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 292 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 293 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 294 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 296 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_optional_term_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 297 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 298 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 299 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 2: *XP = K_nil;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 300 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 3: 
{
#line 313 "services/kinds-module/Chapter 2/Describing Kinds.w"
	#ifdef IF_MODULE
	*XP = K_action_name;;
	#endif
	#ifndef IF_MODULE
	return FALSE;;
	#endif

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 301 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 4: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 303 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_tupled_term_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 304 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 305 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *XP = K_void;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 306 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 2: *XP = Kinds__binary_con(CON_TUPLE_ENTRY, RP[1], K_void);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 308 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_tuple_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 309 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *XP = Kinds__binary_con(CON_TUPLE_ENTRY, RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 310 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 1: *XP = Kinds__binary_con(CON_TUPLE_ENTRY, RP[1], K_void);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 327 "services/kinds-module/Chapter 2/Describing Kinds.w"
int Kinds__Textual__parse_constructor_name(kind_constructor *con, wording *KW, wording *LW) {
	wording W = *KW;
	for (int p=1; p<=2; p++) {
		wording NW = KindConstructors__get_name(con, (p==1)?FALSE:TRUE);
		if (Wordings__nonempty(NW)) {
			int full_length = Wordings__length(NW);
			int k1 = Wordings__first_wn(NW);
			*KW = EMPTY_WORDING; *LW = EMPTY_WORDING;
			
{
#line 352 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int base = 0, length = full_length;
	int k;
	for (k=0; k<full_length; k++)
		if (Lexer__word(k1+k) == STROKE_V) {
			length = k - base;
			if (length > 0) 
{
#line 364 "services/kinds-module/Chapter 2/Describing Kinds.w"
	if (Wordings__length(W) >= length) {
		int i, p, failed = FALSE;
		for (i=0, p=Wordings__first_wn(W); i<length; i++) {
			vocabulary_entry *ve = Lexer__word(k1+base+i);
			if ((ve == CAPITAL_K_V) || (ve == CAPITAL_L_V)) {
				int from = p;
				if (i == length-1) { p = Wordings__last_wn(W)+1; }
				else {
					int bl = 0;
					while (p <= Wordings__last_wn(W)) {
						vocabulary_entry *nw = Lexer__word(p);
						if (nw == OPENBRACKET_V) bl++;
						else if (nw == CLOSEBRACKET_V) bl--;
						else if (bl == 0) {
							if (nw == Lexer__word(k1+base+i+1)) break;
						}
						p++;
					}
					if (p > Wordings__last_wn(W)) { failed = TRUE; break; }
				}
				if (ve == CAPITAL_K_V) { *KW = Wordings__new(from, p-1); }
				else { *LW = Wordings__new(from, p-1); }
			} else {
				if (ve != Lexer__word(p++)) { failed = TRUE; break; }
			}
		}
		if (p != Wordings__last_wn(W)+1) failed = TRUE;
		if (failed == FALSE) return TRUE;
	}

}
#line 357 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
			base = k+1;
		}
	length = full_length - base;
	if (length > 0) 
{
#line 364 "services/kinds-module/Chapter 2/Describing Kinds.w"
	if (Wordings__length(W) >= length) {
		int i, p, failed = FALSE;
		for (i=0, p=Wordings__first_wn(W); i<length; i++) {
			vocabulary_entry *ve = Lexer__word(k1+base+i);
			if ((ve == CAPITAL_K_V) || (ve == CAPITAL_L_V)) {
				int from = p;
				if (i == length-1) { p = Wordings__last_wn(W)+1; }
				else {
					int bl = 0;
					while (p <= Wordings__last_wn(W)) {
						vocabulary_entry *nw = Lexer__word(p);
						if (nw == OPENBRACKET_V) bl++;
						else if (nw == CLOSEBRACKET_V) bl--;
						else if (bl == 0) {
							if (nw == Lexer__word(k1+base+i+1)) break;
						}
						p++;
					}
					if (p > Wordings__last_wn(W)) { failed = TRUE; break; }
				}
				if (ve == CAPITAL_K_V) { *KW = Wordings__new(from, p-1); }
				else { *LW = Wordings__new(from, p-1); }
			} else {
				if (ve != Lexer__word(p++)) { failed = TRUE; break; }
			}
		}
		if (p != Wordings__last_wn(W)+1) failed = TRUE;
		if (failed == FALSE) return TRUE;
	}

}
#line 361 "services/kinds-module/Chapter 2/Describing Kinds.w"
;

}
#line 335 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
		}
	}
	*KW = EMPTY_WORDING; *LW = EMPTY_WORDING;
	return FALSE;
}

#line 342 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_of_kind_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 401 "services/kinds-module/Chapter 2/Describing Kinds.w"
		case 0: *X = R[1];*XP = RP[1];; if (Kinds__Behaviour__is_kind_of_kind(RP[1]) == FALSE) return FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 408 "services/kinds-module/Chapter 2/Describing Kinds.w"
int Kinds__Textual__parse_variable(vocabulary_entry *ve) {
	if (ve == NULL) return 0;
	return Kinds__Textual__parse_kind_variable_name(
		Vocabulary__get_exemplar(ve, TRUE), TRUE);
}

#line 414 "services/kinds-module/Chapter 2/Describing Kinds.w"
int Kinds__Textual__parse_kind_variable_name(inchar32_t *p, int allow_lower) {
	if (p == NULL) return 0;
	if ((p[1] == 0) || ((p[1] == 's') && (p[2] == 0))) {
		if ((p[0] >= 'A') && (p[0] <= 'Z')) return (int) (p[0] - 'A' + 1);
		if ((allow_lower) && (p[0] >= 'a') && (p[0] <= 'z')) return (int) (p[0] - 'a' + 1);
	}
	return 0;
}

#line 423 "services/kinds-module/Chapter 2/Describing Kinds.w"
int Kinds__Textual__parse_kind_variable_name_singular(inchar32_t *p) {
	if ((p) && (p[1] == 0) && (p[0] >= 'A') && (p[0] <= 'Z'))
		return (int) (p[0] - 'A' + 1);
	return 0;
}

#line 429 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_variable_NTMR(wording W, int *X, void **XP) {

#line 438 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int k = Kinds__Textual__parse_kind_variable_name(
		Lexer__word_raw_text(Wordings__first_wn(W)), FALSE);
	if (k != 0) {
		kind *K = Kinds__variable_from_context(k);
		if (K) { *X = k;*XP = K;; return TRUE; }
	}
	return FALSE;;
}

#line 447 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_formal_variable_NTMR(wording W, int *X, void **XP) {

#line 453 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int k = Kinds__Textual__parse_kind_variable_name(
		Lexer__word_raw_text(Wordings__first_wn(W)), FALSE);
	if (k != 0) {
		*X = k;*XP = Kinds__var_construction(k, NULL);;
		return TRUE;
	}
	return FALSE;;
}

#line 462 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_formal_variable_singular_NTMR(wording W, int *X, void **XP) {

#line 466 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int k = Kinds__Textual__parse_kind_variable_name_singular(
		Lexer__word_raw_text(Wordings__first_wn(W)));
	if (k != 0) {
		*X = k;*XP = Kinds__var_construction(k, NULL);;
		return TRUE;
	}
	return FALSE;;
}

#line 475 "services/kinds-module/Chapter 2/Describing Kinds.w"
int k_kind_variable_texts_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 515 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__log(kind *K) {
	Kinds__Textual__write(DL, K);
}

#line 519 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__logger(OUTPUT_STREAM, void *vK) {
	kind *K = (kind *) vK;
	Kinds__Textual__write(OUT, K);
}

#line 524 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__writer(OUTPUT_STREAM, char *format_string, void *vK) {
	kind *K = (kind *) vK;
	Kinds__Textual__write(OUT, K);
}

#line 532 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__write(OUTPUT_STREAM, kind *K) {
	Kinds__Textual__write_inner(OUT, K, FALSE, FALSE);
}

#line 536 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__write_plural(OUTPUT_STREAM, kind *K) {
	Kinds__Textual__write_inner(OUT, K, TRUE, FALSE);
}

#line 543 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__write_articled(OUTPUT_STREAM, kind *K) {
	TEMPORARY_TEXT(TEMP)
	Kinds__Textual__write_inner(TEMP, K, FALSE, TRUE);
	ArticleInflection__preface_by_article(OUT, TEMP, DefaultLanguage__get(NULL));
	DISCARD_TEXT(TEMP)
}

#line 553 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__write_inner(OUTPUT_STREAM, kind *K, int plural_form, int substituting) {
	if (K == NULL) { WRITE("nothing"); return; }
	if (K == K_nil) { WRITE("nothing"); return; }
	if (K == K_void) { WRITE("nothing"); return; }
	kind_constructor *con = NULL;
	if (Kinds__is_proper_constructor(K)) con = Kinds__get_construct(K);
	
{
#line 571 "services/kinds-module/Chapter 2/Describing Kinds.w"
	kind_constructor *con = Kinds__get_construct(K);
	if (con == CON_VOID) { WRITE("void"); return; }
	if (con == CON_NIL) { WRITE("nil"); return; }
	if (con == CON_TUPLE_ENTRY) { 
{
#line 586 "services/kinds-module/Chapter 2/Describing Kinds.w"
	kind *head = NULL, *tail = NULL;
	Kinds__binary_construction_material(K, &head, &tail);
	Kinds__Textual__write_inner(OUT, head, FALSE, substituting);
	if (Kinds__get_construct(tail) != CON_VOID) {
		WRITE(", ");
		Kinds__Textual__write_inner(OUT, tail, FALSE, substituting);
	}

}
#line 574 "services/kinds-module/Chapter 2/Describing Kinds.w"
; return; }
	if (con == CON_KIND_VARIABLE) { 
{
#line 595 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int vn = Kinds__get_variable_number(K);
	if ((substituting) && (vn > 0)) {
		kind *subst = Kinds__variable_from_context(vn);
		if (subst) { Kinds__Textual__write_inner(OUT, subst, plural_form, TRUE); return; }
	}
	WRITE("%c", 'A' + vn - 1);
	if (plural_form) WRITE("s");
	kind *S = Kinds__get_variable_stipulation(K);
	if ((S) && (Kinds__eq(S, K_value) == FALSE)) {
		WRITE(" ["); Kinds__Textual__write(OUT, S); WRITE("]"); }

}
#line 575 "services/kinds-module/Chapter 2/Describing Kinds.w"
; return; }
	if (con == CON_INTERMEDIATE) {
		if (OUT == DL)
			LOG("$Q", Kinds__Behaviour__get_dimensional_form(K));
		else
			Kinds__Dimensions__index_unit_sequence(OUT,
				Kinds__Behaviour__get_dimensional_form(K), FALSE);
		return;
	}

}
#line 559 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
	if (con) 
{
#line 612 "services/kinds-module/Chapter 2/Describing Kinds.w"
	kind *first_base = NULL, *second_base = NULL;
	if (KindConstructors__arity(con) == 1)
		first_base = Kinds__unary_construction_material(K);
	else
		Kinds__binary_construction_material(K, &first_base, &second_base);
	
{
#line 630 "services/kinds-module/Chapter 2/Describing Kinds.w"
	if ((con == CON_property) && (Kinds__eq(first_base, K_truth_state))) {
		WRITE("either/or property");
		return;
	}

}
#line 617 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
	wording KW = Kinds__Behaviour__get_name(K, plural_form);
	int k1 = Wordings__first_wn(KW);
	int full_length = Wordings__length(KW);
	int from, to;
	
{
#line 636 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int k_present = 0, l_present = 0; 
	int choice_from[2][2], choice_to[2][2];
	
{
#line 669 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int from, i;
	choice_from[0][0] = -1; choice_from[0][1] = -1;
	choice_from[1][0] = -1; choice_from[1][1] = -1;
	for (i=0, from = -1; i<full_length; i++) {
		if (from == -1) { from = i; k_present = 0; l_present = 0; }
		if (Lexer__word(k1+i) == CAPITAL_K_V) k_present = 1;
		if (Lexer__word(k1+i) == CAPITAL_L_V) l_present = 1;
		if (Lexer__word(k1+i) == STROKE_V) 
{
#line 681 "services/kinds-module/Chapter 2/Describing Kinds.w"
	choice_from[k_present][l_present] = from;
	choice_to[k_present][l_present] = i-1;
	from = -1;

}
#line 676 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
	}
	
{
#line 681 "services/kinds-module/Chapter 2/Describing Kinds.w"
	choice_from[k_present][l_present] = from;
	choice_to[k_present][l_present] = i-1;
	from = -1;

}
#line 678 "services/kinds-module/Chapter 2/Describing Kinds.w"
;

}
#line 638 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
	k_present = 1; l_present = 1;
	if ((con == CON_rule) || (con == CON_rulebook)) {
		#ifdef IF_MODULE
		if (Kinds__eq(first_base, K_action_name)) k_present = 0;
		#endif
	} else {
		if (Kinds__eq(first_base, K_nil)) k_present = 0;
		if (Kinds__eq(first_base, K_void)) k_present = 0;
	}
	if ((con == CON_property) && (Kinds__eq(first_base, K_value))) k_present = 0;
	if ((con == CON_table_column) && (Kinds__eq(first_base, K_value))) k_present = 0;
	if ((con == CON_relation) && (Kinds__eq(first_base, second_base))) l_present = 0;
	if (KindConstructors__arity(con) == 1) l_present = 0;
	else if (Kinds__eq(second_base, K_nil)) l_present = 0;
	else if (Kinds__eq(second_base, K_void)) l_present = 0;
	if (choice_from[k_present][l_present] == -1) {
		if ((k_present == 0) && (choice_from[1][l_present] >= 0)) k_present++;
		else if ((l_present == 0) && (choice_from[k_present][1] >= 0)) l_present++;
		else if ((k_present == 0) && (l_present == 0) && (choice_from[1][1] >= 0)) {
			k_present++; l_present++;
		}
	}
	from = choice_from[k_present][l_present];
	to = choice_to[k_present][l_present];
	if ((from < 0) || (from >= full_length) || (to < 0) || (to >= full_length) || (to<from)) {
		LOG("%W: %d, %d, %d\n", KW, from, to, full_length);
		internal_error("constructor form choice failed");
	}

}
#line 622 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
	
{
#line 686 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int i;
	for (i=from; i<=to; i++) {
		if (i > from) WRITE(" ");
		if (Lexer__word(k1+i) == CAPITAL_K_V)
			Kinds__Textual__desc_base(OUT, con, 0, first_base, substituting);
		else if (Lexer__word(k1+i) == CAPITAL_L_V)
			Kinds__Textual__desc_base(OUT, con, 1, second_base, substituting);
		else WRITE("%V", Lexer__word(k1+i));
	}

}
#line 623 "services/kinds-module/Chapter 2/Describing Kinds.w"
;

}
#line 560 "services/kinds-module/Chapter 2/Describing Kinds.w"

	else 
{
#line 607 "services/kinds-module/Chapter 2/Describing Kinds.w"
	if (Kinds__eq(K, K_pointer_value)) WRITE("pointer value");
	else if (Kinds__eq(K, K_stored_value)) WRITE("stored value");
	else WRITE("%W", Kinds__Behaviour__get_name(K, plural_form));

}
#line 561 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
}

#line 697 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__desc_base(OUTPUT_STREAM, kind_constructor *con,
	int b, kind *K, int substituting) {
	if (K == NULL) { WRITE("nothing"); return; }
	if (K == K_nil) { WRITE("nothing"); return; }
	if (K == K_void) { WRITE("nothing"); return; }
	int pluralised = TRUE;
	int tupled = KindConstructors__tupling(con, b);
	int bracketed = FALSE;
	if ((tupled > 1) && (Kinds__get_construct(K) == CON_TUPLE_ENTRY)) {
		kind *first_base = NULL, *second_base = NULL;
		Kinds__binary_construction_material(K, &first_base, &second_base);
		if ((second_base) && (Kinds__get_construct(second_base) == CON_TUPLE_ENTRY))
			bracketed = TRUE;
	}
	if ((b == 1) && (con == CON_phrase) && (Kinds__get_construct(K) == CON_phrase))
		bracketed = TRUE;
	if (bracketed) WRITE("(");
	if ((tupled > 1) || (con == CON_phrase)) pluralised = FALSE;
	Kinds__Textual__write_inner(OUT, K, pluralised, substituting);
	if (bracketed) WRITE(")");
}

#line 723 "services/kinds-module/Chapter 2/Describing Kinds.w"
void Kinds__Textual__write_as_HTML(OUTPUT_STREAM, kind *K) {
	if (K == NULL) return;
	wording W = Kinds__Behaviour__get_name(K, FALSE);
	if (Wordings__nonempty(W)) {
		if (Kinds__is_proper_constructor(K)) {
			
{
#line 736 "services/kinds-module/Chapter 2/Describing Kinds.w"
	int length = Wordings__length(W), w1 = Wordings__first_wn(W), tinted = TRUE;
	int i, first_stroke = -1, last_stroke = -1;
	for (i=0; i<length; i++) {
		if (Lexer__word(w1+i) == STROKE_V) {
			if (first_stroke == -1) first_stroke = i;
			last_stroke = i;
		}
	}
	int from = 0, to = length-1;
	if (last_stroke >= 0) from = last_stroke+1; else tinted = FALSE;
	if (tinted) HTML__begin_span(OUT, TL_IS_5096);
	for (i=from; i<=to; i++) {
		int j, untinted = FALSE;
		for (j=0; j<first_stroke; j++)
			if (Lexer__word(w1+j) == Lexer__word(w1+i))
				untinted = TRUE;
		if (untinted) HTML__end_span(OUT);
		if (i>from) WRITE(" ");
		if (Lexer__word(w1+i) == CAPITAL_K_V) WRITE("K");
		else if (Lexer__word(w1+i) == CAPITAL_L_V) WRITE("L");
		else WRITE("%V", Lexer__word(w1+i));
		if (untinted) HTML__begin_span(OUT, TL_IS_5097);
	}
	if (tinted) HTML__end_span(OUT);

}
#line 728 "services/kinds-module/Chapter 2/Describing Kinds.w"
;
		} else {
			WRITE("%W", W);
		}
	}
}

#line 9 "services/kinds-module/Chapter 2/Using Kinds.w"
wording Kinds__Behaviour__get_name(kind *K, int plural_form) {
	if (K == NULL) return EMPTY_WORDING;
	return KindConstructors__get_name(K->construct, plural_form);
}

#line 14 "services/kinds-module/Chapter 2/Using Kinds.w"
wording Kinds__Behaviour__get_name_in_play(kind *K, int plural_form,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	if (K == NULL) return EMPTY_WORDING;
	return KindConstructors__get_name_in_play(K->construct, plural_form, nl);
}

#line 20 "services/kinds-module/Chapter 2/Using Kinds.w"
noun *Kinds__Behaviour__get_noun(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->dt_tag;
}

#line 25 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__get_range_number(kind *K) {
	if (K == NULL) return 0;
	return K->construct->class_number;
}

#line 30 "services/kinds-module/Chapter 2/Using Kinds.w"
void Kinds__Behaviour__set_range_number(kind *K, int r) {
	if (K == NULL) return;
	K->construct->class_number = r;
}

#line 38 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_object(kind *K) {
	if ((Kinds__conforms_to(K, K_object)) &&
		(Kinds__eq(K, K_nil) == FALSE) && (Kinds__eq(K, K_void) == FALSE))
		return TRUE;
	return FALSE;
}

#line 45 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_subkind_of_object(kind *K) {
	if ((Kinds__conforms_to(K, K_object)) && (Kinds__eq(K, K_object) == FALSE) &&
		(Kinds__eq(K, K_nil) == FALSE) && (Kinds__eq(K, K_void) == FALSE))
		return TRUE;
	return FALSE;
}

#line 52 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_object_of_kind(kind *K, kind *L) {
	if ((Kinds__conforms_to(K, K_object)) && (Kinds__conforms_to(K, L)) &&
		(Kinds__eq(K, K_nil) == FALSE) && (Kinds__eq(K, K_void) == FALSE))
		return TRUE;
	return FALSE;
}

#line 64 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_kind_of_kind(kind *K) {
	if (K == NULL) return FALSE;
	if (K->construct->group == PROTOCOL_GRP) return TRUE;
	return FALSE;
}

#line 75 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__definite(kind *K) {
	if (K == NULL) return TRUE;
	if (KindConstructors__is_definite(K->construct) == FALSE) return FALSE;
	int arity = KindConstructors__arity(K->construct);
	for (int i=0; i<arity; i++)
		if (Kinds__Behaviour__definite(K->kc_args[i]) == FALSE)
			return FALSE;
	return TRUE;
}

#line 85 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__semidefinite(kind *K) {
	if (K == NULL) return TRUE;
	if (K->construct == CON_KIND_VARIABLE) return TRUE;
	if (K->construct == CON_NIL) return FALSE;
	if (KindConstructors__is_definite(K->construct) == FALSE) return FALSE;
	int arity = KindConstructors__arity(K->construct);
	if ((K->construct == CON_TUPLE_ENTRY) && (Kinds__eq(K->kc_args[1], K_void))) arity = 1;
	if ((K->construct == CON_phrase) || (K->construct == CON_activity) ||
		(K->construct == CON_rulebook) || (K->construct == CON_rule)) {
		for (int i=0; i<arity; i++)
			if ((Kinds__eq(K->kc_args[i], K_nil) == FALSE) &&
				(Kinds__Behaviour__semidefinite(K->kc_args[i]) == FALSE))
				return FALSE;
	} else {
		for (int i=0; i<arity; i++)
			if (Kinds__Behaviour__semidefinite(K->kc_args[i]) == FALSE)
				return FALSE;
	}
	return TRUE;
}

#line 106 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__involves_var(kind *K, int v) {
	if (K == NULL) return FALSE;
	if ((K->construct == CON_KIND_VARIABLE) && (v == K->kind_variable_number))
		return TRUE;
	int i, arity = KindConstructors__arity(K->construct);
	for (i=0; i<arity; i++)
		if (Kinds__Behaviour__involves_var(K->kc_args[i], v))
			return TRUE;
	return FALSE;
}

#line 126 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_built_in(kind *K) {
	if (K == NULL) return FALSE;
	if (K->construct->where_defined_in_source_text) return FALSE;
	return TRUE;
}

#line 132 "services/kinds-module/Chapter 2/Using Kinds.w"
parse_node *Kinds__Behaviour__get_creating_sentence(kind *K) {
	if (K == NULL) return FALSE;
	return K->construct->where_defined_in_source_text;
}

#line 145 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_uncertainly_defined(kind *K) {
	if (K == NULL) return FALSE;
	return K->construct->is_incompletely_defined;
}

#line 153 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_an_enumeration(kind *K) {
	if (K == NULL) return FALSE;
	return KindConstructors__is_an_enumeration(K->construct);
}

#line 163 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__convert_to_unit(kind *K) {
	if (K == NULL) return FALSE;
	return KindConstructors__convert_to_unit(K->construct);
}

#line 171 "services/kinds-module/Chapter 2/Using Kinds.w"
void Kinds__Behaviour__convert_to_enumeration(kind *K) {
	if (K) KindConstructors__convert_to_enumeration(K->construct);
}

#line 178 "services/kinds-module/Chapter 2/Using Kinds.w"
void Kinds__Behaviour__convert_to_real(kind *K) {
	if (K) KindConstructors__convert_to_real(K->construct);
}

#line 187 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__new_enumerated_value(kind *K) {
	if (K == NULL) return 0;
	Kinds__Behaviour__convert_to_enumeration(K);
	return K->construct->next_free_value++;
}

#line 196 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_understandable(kind *K) {
	if (K == NULL) return FALSE;
	return KindConstructors__is_understandable(K->construct);
}

#line 201 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__GPR_identifier(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->understand_function;
}

#line 206 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__recognition_only_GPR_identifier(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->recognise_function;
}

#line 214 "services/kinds-module/Chapter 2/Using Kinds.w"
void Kinds__Behaviour__set_superkind_set_at(kind *K, parse_node *S) {
	if (K == NULL) internal_error("set_superkind_set_at for null kind");
	K->construct->superkind_set_at = S;
}

#line 219 "services/kinds-module/Chapter 2/Using Kinds.w"
parse_node *Kinds__Behaviour__get_superkind_set_at(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->superkind_set_at;
}

#line 230 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__has_named_constant_values(kind *K) {
	if (K == NULL) return FALSE;
	if (Kinds__Behaviour__is_an_enumeration(K)) return TRUE;
	if (Kinds__Behaviour__is_uncertainly_defined(K)) return TRUE;
	return FALSE;
}

#line 241 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__forbid_assertion_creation(kind *K) {
	if (K == NULL) return FALSE;
	return K->construct->forbid_assertion_creation;
}

#line 252 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__get_constant_compilation_method(kind *K) {
	if (K == NULL) return NONE_CCM;
	return K->construct->constant_compilation_method;
}

#line 263 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__uses_signed_comparisons(kind *K) {
	if (K == NULL) return FALSE;
	return KindConstructors__uses_signed_comparisons(K->construct);
}

#line 268 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_comparison_routine(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_comparison_fn_identifier(K->construct);
}

#line 280 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__is_quasinumerical(kind *K) {
	if (K == NULL) return FALSE;
	return KindConstructors__is_arithmetic(K->construct);
}

#line 285 "services/kinds-module/Chapter 2/Using Kinds.w"
unit_sequence *Kinds__Behaviour__get_dimensional_form(kind *K) {
	if (K == NULL) return NULL;
	if (Kinds__Behaviour__is_quasinumerical(K) == FALSE) return NULL;
	if (K->construct == CON_INTERMEDIATE) return K->intermediate_result;
	return &(K->construct->dimensional_form);
}

#line 292 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__test_if_derived(kind *K) {
	if (K == NULL) return FALSE;
	return K->construct->dimensional_form_fixed;
}

#line 297 "services/kinds-module/Chapter 2/Using Kinds.w"
void Kinds__Behaviour__now_derived(kind *K) {
	if (K == NULL) internal_error("can't derive null kind");
	K->construct->dimensional_form_fixed = TRUE;
}

#line 302 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__scale_factor(kind *K) {
	if (K == NULL) return 1;
	if (K->intermediate_result)
		return Kinds__Dimensions__us_get_scaling_factor(K->intermediate_result);
	#ifdef DETERMINE_SCALE_FACTOR_KINDS_CALLBACK
	return DETERMINE_SCALE_FACTOR_KINDS_CALLBACK(K);
	#else
	return 1;
	#endif
}

#line 317 "services/kinds-module/Chapter 2/Using Kinds.w"
dimensional_rules *Kinds__Behaviour__get_dim_rules(kind *K) {
	if (K == NULL) return NULL;
	return &(K->construct->dim_rules);
}

#line 325 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__comes_from_Neptune(kind *K) {
	if (K == NULL) return FALSE;
	if (Str__len(K->construct->explicit_identifier) > 0) return TRUE;
	return FALSE;
}

#line 331 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_identifier(kind *K) {
	if (K == NULL) return TL_IS_5098;
	return K->construct->explicit_identifier;
}

#line 344 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__uses_block_values(kind *K) {
	if (K == NULL) return FALSE;
	return KindConstructors__uses_block_values(K->construct);
}

#line 355 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__get_short_block_size(kind *K) {
	if (K == NULL) return 0;
	int SB = K->construct->short_block_size;
	if ((K->construct->long_block_size == 0) &&
		(K->construct->flexible_long_block_size == 0)) SB += 2;
	return SB;
}

#line 366 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__get_long_block_size(kind *K) {
	if (K == NULL) return 0;
	return K->construct->long_block_size;
}

#line 375 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__get_flexible_long_block_size(kind *K) {
	if (K == NULL) return 0;
	return K->construct->flexible_long_block_size;
}

#line 385 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_distinguisher(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->distinguish_function;
}

#line 394 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__can_exchange(kind *K) {
	if (K == NULL) return FALSE;
	return K->construct->can_exchange;
}

#line 402 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_create_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_create_fn_identifier(K->construct);
}

#line 407 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_cast_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_cast_fn_identifier(K->construct);
}

#line 412 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_copy_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_copy_fn_identifier(K->construct);
}

#line 417 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_copy_short_block_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_copy_short_block_fn_identifier(K->construct);
}

#line 422 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_quick_copy_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_quick_copy_fn_identifier(K->construct);
}

#line 427 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_destroy_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_destroy_fn_identifier(K->construct);
}

#line 432 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_make_mutable_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_make_mutable_fn_identifier(K->construct);
}

#line 437 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_hash_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_hash_fn_identifier(K->construct);
}

#line 442 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_long_block_size_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_long_block_size_fn_identifier(K->construct);
}

#line 447 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_serialise_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_serialise_fn_identifier(K->construct);
}

#line 452 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_unserialise_function(kind *K) {
	if (K == NULL) return NULL;
	return KindConstructors__get_unserialise_fn_identifier(K->construct);
}

#line 457 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_arithmetic_schema(int op, kind *K1, kind *K2) {
	kind_constructor *kc1 = (K1)?(K1->construct):NULL;
	kind_constructor *kc2 = (K2)?(K2->construct):NULL;
	return KindConstructors__get_arithmetic_schema(op, kc1, kc2);
}

#line 463 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__get_arithmetic_modulus(kind *K) {
	if (K == NULL) return 0;
	return KindConstructors__get_arithmetic_modulus(K->construct);
}

#line 471 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_documentation_reference(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->documentation_reference;
}

#line 476 "services/kinds-module/Chapter 2/Using Kinds.w"
void Kinds__Behaviour__set_documentation_reference(kind *K, text_stream *dr) {
	if (K == NULL) return;
	K->construct->documentation_reference = Str__duplicate(dr);
}

#line 485 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_index_default_value(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->index_default_value;
}

#line 490 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_index_minimum_value(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->index_minimum_value;
}

#line 495 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_index_maximum_value(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->index_maximum_value;
}

#line 500 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__get_index_priority(kind *K) {
	if (K == NULL) return 0;
	return K->construct->index_priority;
}

#line 505 "services/kinds-module/Chapter 2/Using Kinds.w"
int Kinds__Behaviour__indexed_grey_if_empty(kind *K) {
	if (K == NULL) return FALSE;
	return K->construct->indexed_grey_if_empty;
}

#line 514 "services/kinds-module/Chapter 2/Using Kinds.w"
void Kinds__Behaviour__set_specification_text(kind *K, text_stream *desc) {
	if (K == NULL) internal_error("can't set specification for null kind");
	K->construct->specification_text = Str__duplicate(desc);
}

#line 519 "services/kinds-module/Chapter 2/Using Kinds.w"
text_stream *Kinds__Behaviour__get_specification_text(kind *K) {
	if (K == NULL) internal_error("can't get specification of null kind");
	return K->construct->specification_text;
}

#line 231 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__kind_prior(kind *A, kind *B) {
	if (A == NULL) {
		if (B == NULL) return FALSE;
		return TRUE;
	}
	if (B == NULL) {
		if (A == NULL) return FALSE;
		return FALSE;
	}
	if (Kinds__get_construct(A)->allocation_id <
		Kinds__get_construct(B)->allocation_id) return TRUE;
	return FALSE;
}

#line 249 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__dim_initialise(dimensional_rules *dimrs) {
	dimrs->multiplications = NULL;
}

#line 256 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__record_multiplication_rule(kind *left, kind *right, kind *outcome) {
	dimensional_rules *dimrs = Kinds__Behaviour__get_dim_rules(left);
	dimensional_rule *dimr;

	for (dimr = dimrs->multiplications; dimr; dimr = dimr->next)
		if (dimr->right == right) {
			KindsModule__problem_handler(DimensionRedundant_KINDERROR, NULL, NULL, NULL, NULL);
			return;
		}

	dimensional_rule *dimr_new = CREATE(dimensional_rule);
	dimr_new->right = right;
	dimr_new->outcome = outcome;
	if (current_sentence)
		dimr_new->name = Node__get_text(current_sentence);
	else
		dimr_new->name = EMPTY_WORDING;
	dimr_new->next = dimrs->multiplications;
	dimrs->multiplications = dimr_new;
}

#line 299 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__dim_set_multiplication(kind *left, kind *right,
	kind *outcome) {
	if ((Kinds__is_proper_constructor(left)) ||
		(Kinds__is_proper_constructor(right)) ||
		(Kinds__is_proper_constructor(outcome))) {
		KindsModule__problem_handler(DimensionNotBaseKOV_KINDERROR, NULL, NULL, NULL, NULL);
		return;
	}
	if ((Kinds__Behaviour__is_quasinumerical(left) == FALSE) ||
		(Kinds__Behaviour__is_quasinumerical(right) == FALSE) ||
		(Kinds__Behaviour__is_quasinumerical(outcome) == FALSE)) {
		KindsModule__problem_handler(NonDimensional_KINDERROR, NULL, NULL, NULL, NULL);
		return;
	}
	Kinds__Dimensions__record_multiplication_rule(left, right, outcome);
	if ((Kinds__eq(left, outcome)) && (Kinds__eq(right, K_number))) return;
	if ((Kinds__eq(right, outcome)) && (Kinds__eq(left, K_number))) return;
	Kinds__Dimensions__make_unit_derivation(left, right, outcome);
}

#line 319 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__dim_set_subtraction(kind *left, kind *right,
	kind *outcome) {
	if ((Kinds__is_proper_constructor(left)) ||
		(Kinds__is_proper_constructor(right)) ||
		(Kinds__is_proper_constructor(outcome))) {
		KindsModule__problem_handler(DimensionNotBaseKOV_KINDERROR, NULL, NULL, NULL, NULL);
		return;
	}
	if ((Kinds__Behaviour__is_quasinumerical(left) == FALSE) ||
		(Kinds__Behaviour__is_quasinumerical(right) == FALSE) ||
		(Kinds__Behaviour__is_quasinumerical(outcome) == FALSE)) {
		KindsModule__problem_handler(NonDimensional_KINDERROR, NULL, NULL, NULL, NULL);
		return;
	}
	if (Kinds__ne(left, right))
		KindsModule__problem_handler(ImproperSubtraction_KINDERROR, NULL, NULL, NULL, NULL);
	if (Kinds__Dimensions__dimensionless(left) == FALSE)
		left->construct->dimensionless = TRUE;
	left->construct->relative_kind = outcome->construct;
}

#line 344 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__arithmetic_op_is_unary(int op) {
	switch (op) {
		case CUBEROOT_OPERATION:
		case ROOT_OPERATION:
		case REALROOT_OPERATION:
		case NEGATE_OPERATION:
			return TRUE;
	}
	return FALSE;
}

#line 364 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__gcd(int m, int n) {
	if ((m<1) || (n<1)) internal_error("applied gcd outside natural numbers");
	while (TRUE) {
		int rem = m%n;
		if (rem == 0) return n;
		m = n; n = rem;
	}
}

#line 377 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__lcm(int m, int n) {
	return (m/Kinds__Dimensions__gcd(m, n))*n;
}

#line 387 "services/kinds-module/Chapter 3/Dimensions.w"
unit_sequence Kinds__Dimensions__fundamental_unit_sequence(kind *B) {
	unit_sequence us;
	if (B == NULL) {
		us.no_unit_pairs = 0;
		us.unit_pairs[0].fund_unit = NULL;
		us.unit_pairs[0].power = 0; 
	} else {
		us.no_unit_pairs = 1;
		us.unit_pairs[0].fund_unit = B;
		us.unit_pairs[0].power = 1;
	}
	return us;
}

#line 405 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__compare_unit_sequences(unit_sequence *ik1, unit_sequence *ik2) {
	int i;
	if (ik1 == ik2) return TRUE;
	if ((ik1 == NULL) || (ik2 == NULL)) return FALSE;
	if (ik1->no_unit_pairs != ik2->no_unit_pairs) return FALSE;
	for (i=0; i<ik1->no_unit_pairs; i++)
		if ((Kinds__eq(ik1->unit_pairs[i].fund_unit,
			ik2->unit_pairs[i].fund_unit) == FALSE) ||
			(ik1->unit_pairs[i].power != ik2->unit_pairs[i].power))
				return FALSE;
	return TRUE;
}

#line 442 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__multiply_unit_sequences(unit_sequence *us1, int s1,
	unit_sequence *us2, int s2, unit_sequence *result) {
	if ((result == us1) || (result == us2)) internal_error("result must be different structure");

	result->no_unit_pairs = 0;

	int i1 = 0, i2 = 0; 
	kind *t1 = NULL; int p1 = 0; 
	kind *t2 = NULL; int p2 = 0; 
	while (TRUE) {
		
{
#line 465 "services/kinds-module/Chapter 3/Dimensions.w"
	if ((t1 == NULL) && (us1) && (i1 < us1->no_unit_pairs)) {
		t1 = us1->unit_pairs[i1].fund_unit; p1 = us1->unit_pairs[i1].power; i1++;
	}

}
#line 452 "services/kinds-module/Chapter 3/Dimensions.w"
;
		
{
#line 470 "services/kinds-module/Chapter 3/Dimensions.w"
	if ((t2 == NULL) && (us2) && (i2 < us2->no_unit_pairs)) {
		t2 = us2->unit_pairs[i2].fund_unit; p2 = us2->unit_pairs[i2].power; i2++;
	}

}
#line 453 "services/kinds-module/Chapter 3/Dimensions.w"
;
		if (Kinds__eq(t1, t2)) {
			if (t1 == NULL) break; 
			
{
#line 480 "services/kinds-module/Chapter 3/Dimensions.w"
	int p = p1*s1 + p2*s2; 
	if (p != 0) {
		if (result->no_unit_pairs == MAX_BASE_UNITS_IN_SEQUENCE)
			
{
#line 517 "services/kinds-module/Chapter 3/Dimensions.w"
	KindsModule__problem_handler(UnitSequenceOverflow_KINDERROR, NULL, NULL, NULL, NULL);
	return;

}
#line 483 "services/kinds-module/Chapter 3/Dimensions.w"
;
		result->unit_pairs[result->no_unit_pairs].fund_unit = t1;
		result->unit_pairs[result->no_unit_pairs++].power = p;
	}
	t1 = NULL; t2 = NULL; 

}
#line 456 "services/kinds-module/Chapter 3/Dimensions.w"
;
		} else {
			
{
#line 499 "services/kinds-module/Chapter 3/Dimensions.w"
	if ((t2 == NULL) || ((t1 != NULL) && (Kinds__Dimensions__kind_prior(t1, t2)))) {
		if (result->no_unit_pairs == MAX_BASE_UNITS_IN_SEQUENCE)
			
{
#line 517 "services/kinds-module/Chapter 3/Dimensions.w"
	KindsModule__problem_handler(UnitSequenceOverflow_KINDERROR, NULL, NULL, NULL, NULL);
	return;

}
#line 501 "services/kinds-module/Chapter 3/Dimensions.w"
;
		result->unit_pairs[result->no_unit_pairs].fund_unit = t1;
		result->unit_pairs[result->no_unit_pairs++].power = p1*s1;
		t1 = NULL; 
	} else if ((t1 == NULL) || ((t2 != NULL) && (Kinds__Dimensions__kind_prior(t2, t1)))) {
		if (result->no_unit_pairs == MAX_BASE_UNITS_IN_SEQUENCE)
			
{
#line 517 "services/kinds-module/Chapter 3/Dimensions.w"
	KindsModule__problem_handler(UnitSequenceOverflow_KINDERROR, NULL, NULL, NULL, NULL);
	return;

}
#line 507 "services/kinds-module/Chapter 3/Dimensions.w"
;
		result->unit_pairs[result->no_unit_pairs].fund_unit = t2;
		result->unit_pairs[result->no_unit_pairs++].power = p2*s2;
		t2 = NULL; 
	} else internal_error("unit pairs disarrayed");

}
#line 458 "services/kinds-module/Chapter 3/Dimensions.w"
;
		}
	}
	LOGIF(KIND_CREATIONS, "Multiplication: $Q * $Q = $Q\n", us1, us2, result);
}

#line 532 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__root_unit_sequence(unit_sequence *us, int pow, unit_sequence *result) {
	if (us == NULL) return FALSE;
	*result = *us;
	for (int i=0; i<result->no_unit_pairs; i++) {
		if ((result->unit_pairs[i].power) % pow != 0) return FALSE;
		result->unit_pairs[i].power = (result->unit_pairs[i].power)/pow;
	}
	return TRUE;
}

#line 546 "services/kinds-module/Chapter 3/Dimensions.w"
kind *Kinds__Dimensions__to_rational_power(kind *F, int n, int m) {
	if ((n < 1) || (m < 1)) internal_error("bad rational power");
	if (Kinds__Dimensions__dimensionless(F)) return F;
	kind *K = K_number;
	int op = TIMES_OPERATION;
	if (n < 0) { n = -n; op = DIVIDE_OPERATION; }
	while (n > 0) {
		K = Kinds__Dimensions__arithmetic_on_kinds(K, F, op);
		n--;
	}
	if (m == 1) return K;

	unit_sequence result;
	unit_sequence *operand = Kinds__Behaviour__get_dimensional_form(K);
	if (Kinds__Dimensions__root_unit_sequence(operand, m, &result) == FALSE) return NULL;
	
{
#line 945 "services/kinds-module/Chapter 3/Dimensions.w"
	kind *R;
	LOOP_OVER_BASE_KINDS(R)
		if (Kinds__Dimensions__compare_unit_sequences(&result,
			Kinds__Behaviour__get_dimensional_form(R)))
			return R;

}
#line 561 "services/kinds-module/Chapter 3/Dimensions.w"
;
	return NULL;
}

#line 574 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__dim_substitute(unit_sequence *existing, kind *fundamental,
	unit_sequence *derived) {
	int i, j, p = 0, found = FALSE;
	if (existing == NULL) return;
	for (i=0; i<existing->no_unit_pairs; i++)
		if (Kinds__eq(existing->unit_pairs[i].fund_unit, fundamental)) {
			p = existing->unit_pairs[i].power;
			found = TRUE;
			
{
#line 591 "services/kinds-module/Chapter 3/Dimensions.w"
	for (j=i; j<existing->no_unit_pairs-1; j++)
		existing->unit_pairs[j] = existing->unit_pairs[j+1];
	existing->no_unit_pairs--;

}
#line 582 "services/kinds-module/Chapter 3/Dimensions.w"
;
		}
	if (found)
		
{
#line 598 "services/kinds-module/Chapter 3/Dimensions.w"
	unit_sequence result;
	Kinds__Dimensions__multiply_unit_sequences(existing, 1, derived, p, &result);
	*existing = result;

}
#line 585 "services/kinds-module/Chapter 3/Dimensions.w"
;
}

#line 606 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__us_get_scaling_factor(unit_sequence *us) {
	if (us == NULL) return 1;
	return us->scaling_factor;
}

#line 614 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__index_unit_sequence(OUTPUT_STREAM, unit_sequence *deriv, int briefly) {
	if (deriv == NULL) return;
	if (deriv->no_unit_pairs == 0) { WRITE("dimensionless"); return; }

	for (int j=0; j<deriv->no_unit_pairs; j++) {
		kind *fundamental = deriv->unit_pairs[j].fund_unit;
		int power = deriv->unit_pairs[j].power;
		if (briefly) {
			if (j>0) WRITE(".");
			WRITE("(");
			#ifdef PIPELINE_MODULE
			Kinds__Textual__write_as_HTML(OUT, fundamental);
			#else
			Kinds__Textual__write(OUT, fundamental);
			#endif
			WRITE(")");
			if (power != 1) WRITE("<sup>%d</sup>", power);
		} else {
			if (j>0) WRITE(" times ");
			if (power < 0) { power = -power; WRITE("reciprocal of "); }
			wording W = Kinds__Behaviour__get_name(fundamental, FALSE);
			WRITE("%W", W);
			switch (power) {
				case 1: break;
				case 2: WRITE(" squared"); break;
				case 3: WRITE(" cubed"); break;
				default: WRITE(" to the power %d", power); break;
			}
		}
	}
}

#line 649 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__logger(OUTPUT_STREAM, void *vUS) {
	unit_sequence *deriv = (unit_sequence *) vUS;
	if (deriv == NULL) { WRITE("<null-us>"); return; }
	if (deriv->no_unit_pairs == 0) { WRITE("dimensionless"); return; }
	for (int j=0; j<deriv->no_unit_pairs; j++) {
		if (j>0) WRITE(".");
		WRITE("(%u)", deriv->unit_pairs[j].fund_unit);
		if (deriv->unit_pairs[j].power != 1) WRITE("%d", deriv->unit_pairs[j].power);
	}
}

#line 678 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__make_unit_derivation(kind *left, kind *right, kind *outcome) {
	kind *terms[3];
	terms[0] = left; terms[1] = right; terms[2] = outcome;
	int newest_term = -1;
	
{
#line 694 "services/kinds-module/Chapter 3/Dimensions.w"
	int i; kind *max = NULL;
	for (i=0; i<3; i++)
		if ((Kinds__Dimensions__kind_prior(max, terms[i])) && (Kinds__Behaviour__test_if_derived(terms[i]) == FALSE)) {
			newest_term = i; max = terms[i];
		}

}
#line 682 "services/kinds-module/Chapter 3/Dimensions.w"
;
	if (newest_term >= 0) {
		unit_sequence *derivation = NULL;
		
{
#line 704 "services/kinds-module/Chapter 3/Dimensions.w"
	unit_sequence *kx = NULL, *ky = NULL; int sx = 0, sy = 0;
	switch (newest_term) {
		case 0: 
			kx = Kinds__Behaviour__get_dimensional_form(terms[1]); sx = -1;
			ky = Kinds__Behaviour__get_dimensional_form(terms[2]); sy = 1;
			break;
		case 1: 
			kx = Kinds__Behaviour__get_dimensional_form(terms[0]); sx = -1;
			ky = Kinds__Behaviour__get_dimensional_form(terms[2]); sy = 1;
			break;
		case 2: 
			kx = Kinds__Behaviour__get_dimensional_form(terms[0]); sx = 1;
			ky = Kinds__Behaviour__get_dimensional_form(terms[1]); sy = 1;
			break;
	}
	derivation = Kinds__Behaviour__get_dimensional_form(terms[newest_term]);
	unit_sequence result;
	Kinds__Dimensions__multiply_unit_sequences(kx, sx, ky, sy, &result);
	*derivation = result;
	Kinds__Behaviour__now_derived(terms[newest_term]);

}
#line 685 "services/kinds-module/Chapter 3/Dimensions.w"
;
		
{
#line 731 "services/kinds-module/Chapter 3/Dimensions.w"
	kind *R;
	LOOP_OVER_BASE_KINDS(R)
		if (Kinds__Behaviour__is_quasinumerical(R)) {
			unit_sequence *existing = Kinds__Behaviour__get_dimensional_form(R);
			Kinds__Dimensions__dim_substitute(existing, terms[newest_term], derivation);
		}

}
#line 686 "services/kinds-module/Chapter 3/Dimensions.w"
;
	} else
		
{
#line 748 "services/kinds-module/Chapter 3/Dimensions.w"
	unit_sequence product;
	Kinds__Dimensions__multiply_unit_sequences(
		Kinds__Behaviour__get_dimensional_form(terms[0]), 1,
		Kinds__Behaviour__get_dimensional_form(terms[1]), 1, &product);
	if (Kinds__Dimensions__compare_unit_sequences(&product,
		Kinds__Behaviour__get_dimensional_form(terms[2])) == FALSE)
		KindsModule__problem_handler(DimensionsInconsistent_KINDERROR, NULL, NULL, NULL, NULL);

}
#line 688 "services/kinds-module/Chapter 3/Dimensions.w"
;
}

#line 762 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__dimensionless(kind *K) {
	if (K == NULL) return FALSE;
	if (KindConstructors__is_dimensionless(K->construct)) return TRUE;
	if (Kinds__Behaviour__is_quasinumerical(K) == FALSE) return FALSE;
	return Kinds__Dimensions__us_dimensionless(Kinds__Behaviour__get_dimensional_form(K));
}

#line 769 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__us_dimensionless(unit_sequence *us) {
	if ((us) && (us->no_unit_pairs == 0)) return TRUE;
	return FALSE;
}

#line 774 "services/kinds-module/Chapter 3/Dimensions.w"
int Kinds__Dimensions__kind_is_derived(kind *K) {
	if (Kinds__is_intermediate(K)) return TRUE;
	if ((Kinds__Behaviour__is_quasinumerical(K)) &&
		(Kinds__Behaviour__test_if_derived(K) == TRUE) &&
		(Kinds__Dimensions__dimensionless(K) == FALSE)) return TRUE;
	return FALSE;
}

#line 786 "services/kinds-module/Chapter 3/Dimensions.w"
void Kinds__Dimensions__log_unit_analysis(void) {
	LOG("Dimensionless: ");
	int c = 0; kind *R;
	LOOP_OVER_BASE_KINDS(R)
		if (Kinds__Dimensions__dimensionless(R)) { if (c++ > 0) LOG(", "); LOG("%u", R); }
	LOG("\nBase units: ");
	c = 0;
	LOOP_OVER_BASE_KINDS(R)
		if ((Kinds__Dimensions__dimensionless(R) == FALSE) &&
			(Kinds__Dimensions__kind_is_derived(R) == FALSE) &&
			(Kinds__Behaviour__is_quasinumerical(R)))
		{ if (c++ > 0) LOG(", "); LOG("%u", R); }
	LOG("\nDerived units:\n");
	LOOP_OVER_BASE_KINDS(R)
		if ((Kinds__Dimensions__kind_is_derived(R)) && (Kinds__is_intermediate(R) == FALSE)) {
			unit_sequence *deriv = Kinds__Behaviour__get_dimensional_form(R);
			LOG("%u = $Q\n", R, deriv);
		}
}

#line 814 "services/kinds-module/Chapter 3/Dimensions.w"
kind *Kinds__Dimensions__arithmetic_on_kinds(kind *K1, kind *K2, int op) {
	if (K1 == NULL) return NULL;
	if ((Kinds__Dimensions__arithmetic_op_is_unary(op) == FALSE) && (K2 == NULL)) return NULL;

	
{
#line 892 "services/kinds-module/Chapter 3/Dimensions.w"
	if ((K1->construct->relative_kind) &&
		(K2) && (K2->construct == K1->construct->relative_kind) &&
		((op == PLUS_OPERATION) || (op == MINUS_OPERATION) || (op == APPROXIMATE_OPERATION)))
		return K1;
	if ((K1->construct->relative_kind) &&
		(Kinds__eq(K1, K2)) &&
		(op == MINUS_OPERATION))
		return Kinds__base_construction(K1->construct->relative_kind);
	if (K1->construct->relative_kind) return NULL;
	if ((K2) && (K2->construct->relative_kind)) return NULL;
	if (Kinds__Dimensions__arithmetic_op_is_unary(op)) {
		if ((op == REALROOT_OPERATION) && (Kinds__eq(K1, K_number)))
			return K_real_number;
		if (Kinds__Dimensions__dimensionless(K1)) return K1;
	} else {
		if ((Kinds__Dimensions__dimensionless(K1)) &&
			(Kinds__Dimensions__dimensionless(K2))) {
			if (op == TIMES_OPERATION) {
				dimensional_rules *dimrs = Kinds__Behaviour__get_dim_rules(K1);
				for (dimensional_rule *dimr = (dimrs)?(dimrs->multiplications):NULL;
					dimr; dimr = dimr->next)
					if (Kinds__eq(K2, dimr->right))
						return dimr->outcome;
			}
			if (Kinds__eq(K2, K_number)) return K1;
			if (Kinds__eq(K1, K_number)) return K2;
			if (Kinds__eq(K1, K2)) return K1;
		}
	}

}
#line 818 "services/kinds-module/Chapter 3/Dimensions.w"
;

	unit_sequence *operand1 = Kinds__Behaviour__get_dimensional_form(K1);
	if (operand1 == NULL) return NULL;
	unit_sequence *operand2 = Kinds__Behaviour__get_dimensional_form(K2);
	if ((Kinds__Dimensions__arithmetic_op_is_unary(op) == FALSE) && (operand2 == NULL)) return NULL;

	unit_sequence result;
	
{
#line 845 "services/kinds-module/Chapter 3/Dimensions.w"
	switch (op) {
		case PLUS_OPERATION:
		case MINUS_OPERATION:
		case EQUALS_OPERATION:
		case APPROXIMATE_OPERATION:
			if (Kinds__Dimensions__compare_unit_sequences(operand1, operand2)) {
				result = *operand1;
				break;
			}
			return NULL;
		case REMAINDER_OPERATION:
		case NEGATE_OPERATION:
			result = *operand1;
			break;
		case ROOT_OPERATION:
			if (Kinds__Dimensions__root_unit_sequence(operand1, 2, &result) == FALSE)
				return NULL;
			break;
		case REALROOT_OPERATION:
			if (Kinds__Dimensions__root_unit_sequence(operand1, 2, &result) == FALSE)
				return NULL;
			break;
		case CUBEROOT_OPERATION:
			if (Kinds__Dimensions__root_unit_sequence(operand1, 3, &result) == FALSE)
				return NULL;
			break;
		case TIMES_OPERATION:
			Kinds__Dimensions__multiply_unit_sequences(operand1, 1, operand2, 1, &result);
			break;
		case DIVIDE_OPERATION:
			Kinds__Dimensions__multiply_unit_sequences(operand1, 1, operand2, -1, &result);
			break;
		default: return NULL;
	}

}
#line 826 "services/kinds-module/Chapter 3/Dimensions.w"
;
	
{
#line 928 "services/kinds-module/Chapter 3/Dimensions.w"
	if (Kinds__Dimensions__us_dimensionless(&result)) {
		if (Kinds__Dimensions__arithmetic_op_is_unary(op)) {
			if (Kinds__FloatingPoint__uses_floating_point(K1)) return K_real_number;
			return K_number;
		} else {
			if ((Kinds__FloatingPoint__uses_floating_point(K1)) ||
				(Kinds__FloatingPoint__uses_floating_point(K2))) return K_real_number;
			return K_number;
		}
	}

}
#line 827 "services/kinds-module/Chapter 3/Dimensions.w"
;
	
{
#line 945 "services/kinds-module/Chapter 3/Dimensions.w"
	kind *R;
	LOOP_OVER_BASE_KINDS(R)
		if (Kinds__Dimensions__compare_unit_sequences(&result,
			Kinds__Behaviour__get_dimensional_form(R)))
			return R;

}
#line 828 "services/kinds-module/Chapter 3/Dimensions.w"
;
	
{
#line 976 "services/kinds-module/Chapter 3/Dimensions.w"
	result.scaling_factor = Kinds__Dimensions__lcm(Kinds__Behaviour__scale_factor(K1), Kinds__Behaviour__scale_factor(K2));
	return Kinds__intermediate_construction(&result);

}
#line 829 "services/kinds-module/Chapter 3/Dimensions.w"
;
}

#line 982 "services/kinds-module/Chapter 3/Dimensions.w"
kind *Kinds__Dimensions__relative_kind(kind *K1) {
	if (K1->construct->relative_kind)
		return Kinds__base_construction(K1->construct->relative_kind);
	return K1;
}

#line 11 "services/kinds-module/Chapter 3/Floating-Point Values.w"
kind *Kinds__FloatingPoint__real_equivalent(kind *K) {
	if (Kinds__eq(K, K_number)) return K_real_number;
	return K;
}

#line 16 "services/kinds-module/Chapter 3/Floating-Point Values.w"
kind *Kinds__FloatingPoint__integer_equivalent(kind *K) {
	if (Kinds__eq(K, K_real_number)) return K_number;
	return K;
}

#line 25 "services/kinds-module/Chapter 3/Floating-Point Values.w"
int Kinds__FloatingPoint__uses_floating_point(kind *K) {
	if (K == NULL) return FALSE;
	return KindConstructors__is_arithmetic_and_real(K->construct);
}

#line 40 "services/kinds-module/Chapter 3/Floating-Point Values.w"
generalised_kind Kinds__FloatingPoint__new_gk(kind *K) {
	if (K == NULL) internal_error("can't generalise the null kind");
	generalised_kind gK;
	gK.valid_kind = K;
	gK.promotion = 0;
	return gK;
}

#line 48 "services/kinds-module/Chapter 3/Floating-Point Values.w"
void Kinds__FloatingPoint__log_gk(generalised_kind gK) {
	LOG("%u", gK.valid_kind);
	if (gK.promotion == 1) { LOG("=>real"); }
	if (gK.promotion == -1) { LOG("=>int"); }
}

#line 57 "services/kinds-module/Chapter 3/Floating-Point Values.w"
kind *Kinds__FloatingPoint__underlying(generalised_kind gK) {
	return gK.valid_kind;
}

#line 61 "services/kinds-module/Chapter 3/Floating-Point Values.w"
int Kinds__FloatingPoint__is_real(generalised_kind gK) {
	if (gK.promotion == 1) return TRUE;
	if (Kinds__FloatingPoint__uses_floating_point(gK.valid_kind)) return TRUE;
	return FALSE;
}

#line 70 "services/kinds-module/Chapter 3/Floating-Point Values.w"
generalised_kind Kinds__FloatingPoint__to_integer(generalised_kind gK) {
	if (Kinds__FloatingPoint__is_real(gK)) {
		if (gK.promotion == 1) gK.promotion = 0;
		else {
			kind *K = Kinds__FloatingPoint__integer_equivalent(gK.valid_kind);
			if (Kinds__FloatingPoint__uses_floating_point(K) == FALSE) gK.valid_kind = K;
			else gK.promotion = -1;
		}
	}
	if (Kinds__FloatingPoint__is_real(gK))
		internal_error("gK inconsistent");
	return gK;
}

#line 84 "services/kinds-module/Chapter 3/Floating-Point Values.w"
generalised_kind Kinds__FloatingPoint__to_real(generalised_kind gK) {
	if (Kinds__FloatingPoint__is_real(gK) == FALSE) {
		if (gK.promotion == -1) gK.promotion = 0;
		else {
			kind *K = Kinds__FloatingPoint__real_equivalent(gK.valid_kind);
			if (Kinds__FloatingPoint__uses_floating_point(K)) gK.valid_kind = K;
			else gK.promotion = 1;
		}
	}
	if (Kinds__FloatingPoint__is_real(gK) == FALSE)
		internal_error("gK inconsistent");
	return gK;
}

#if defined(CORE_MODULE)
#line 105 "services/kinds-module/Chapter 3/Floating-Point Values.w"
void Kinds__FloatingPoint__begin_flotation_emit(kind *K) {
	if (Kinds__Behaviour__scale_factor(K) != 1) {
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_DIVIDE_HL));
		EmitCode__down();
	}
	EmitCode__call(Hierarchy__find(NUMBER_TY_TO_REAL_NUMBER_TY_HL));
	EmitCode__down();
}
#endif

#if defined(CORE_MODULE)
#line 114 "services/kinds-module/Chapter 3/Floating-Point Values.w"
void Kinds__FloatingPoint__end_flotation_emit(kind *K) {
	EmitCode__up();
	if (Kinds__Behaviour__scale_factor(K) != 1) {
		EmitCode__call(Hierarchy__find(NUMBER_TY_TO_REAL_NUMBER_TY_HL));
		EmitCode__down();
			EmitCode__val_number((inter_ti) Kinds__Behaviour__scale_factor(K));
		EmitCode__up();
		EmitCode__up();
	}
}
#endif

#if defined(CORE_MODULE)
#line 125 "services/kinds-module/Chapter 3/Floating-Point Values.w"
void Kinds__FloatingPoint__begin_deflotation_emit(kind *K) {
	EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_TO_NUMBER_TY_HL));
	EmitCode__down();
	if (Kinds__Behaviour__scale_factor(K) != 1) {
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_TIMES_HL));
		EmitCode__down();
	}
}
#endif

#if defined(CORE_MODULE)
#line 134 "services/kinds-module/Chapter 3/Floating-Point Values.w"
void Kinds__FloatingPoint__end_deflotation_emit(kind *K) {
	if (Kinds__Behaviour__scale_factor(K) != 1) {
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_TO_NUMBER_TY_HL));
		EmitCode__down();
			EmitCode__val_number((inter_ti) Kinds__Behaviour__scale_factor(K));
		EmitCode__up();
		EmitCode__up();
	}
	EmitCode__up();
}
#endif

#if defined(CORE_MODULE)
#line 54 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__rescale_multiplication_emit_op(kind *kindx, kind *kindy) {
	if ((kindx == NULL) || (kindy == NULL)) return;
	kind *kindo = Kinds__Dimensions__arithmetic_on_kinds(kindx, kindy, TIMES_OPERATION);
	if (kindo == NULL) return;
	int k_X = Kinds__Behaviour__scale_factor(kindx);
	int k_Y = Kinds__Behaviour__scale_factor(kindy);
	int k_O = Kinds__Behaviour__scale_factor(kindo);
	if (k_X*k_Y > k_O) {
		EmitCode__inv(DIVIDE_BIP); EmitCode__down();
	}
	if (k_X*k_Y < k_O) {
		EmitCode__inv(TIMES_BIP); EmitCode__down();
	}
}
#endif

#if defined(CORE_MODULE)
#line 69 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__rescale_multiplication_emit_factor(kind *kindx, kind *kindy) {
	if ((kindx == NULL) || (kindy == NULL)) return;
	kind *kindo = Kinds__Dimensions__arithmetic_on_kinds(kindx, kindy, TIMES_OPERATION);
	if (kindo == NULL) return;
	int k_X = Kinds__Behaviour__scale_factor(kindx);
	int k_Y = Kinds__Behaviour__scale_factor(kindy);
	int k_O = Kinds__Behaviour__scale_factor(kindo);
	if (k_X*k_Y > k_O) {
		EmitCode__val_number((inter_ti) (k_X*k_Y/k_O));
		EmitCode__up();
	}
	if (k_X*k_Y < k_O) {
		EmitCode__val_number((inter_ti) (k_O/k_X/k_Y));
		EmitCode__up();
	}
}
#endif

#if defined(CORE_MODULE)
#line 93 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__rescale_division_emit_op(kind *kindx, kind *kindy) {
	if ((kindx == NULL) || (kindy == NULL)) return;
	kind *kindo = Kinds__Dimensions__arithmetic_on_kinds(kindx, kindy, DIVIDE_OPERATION);
	if (kindo == NULL) return;
	int k_X = Kinds__Behaviour__scale_factor(kindx);
	int k_Y = Kinds__Behaviour__scale_factor(kindy);
	int k_O = Kinds__Behaviour__scale_factor(kindo);
	if (k_O*k_Y > k_X) {
		EmitCode__inv(TIMES_BIP);
		EmitCode__down();
	}
	if (k_O*k_Y < k_X) {
		EmitCode__inv(DIVIDE_BIP);
		EmitCode__down();
	}
}
#endif

#if defined(CORE_MODULE)
#line 110 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__rescale_division_emit_factor(kind *kindx, kind *kindy) {
	if ((kindx == NULL) || (kindy == NULL)) return;
	kind *kindo = Kinds__Dimensions__arithmetic_on_kinds(kindx, kindy, DIVIDE_OPERATION);
	if (kindo == NULL) return;
	int k_X = Kinds__Behaviour__scale_factor(kindx);
	int k_Y = Kinds__Behaviour__scale_factor(kindy);
	int k_O = Kinds__Behaviour__scale_factor(kindo);
	if (k_O*k_Y > k_X) {
		EmitCode__val_number((inter_ti) (k_O*k_Y/k_X));
		EmitCode__up();
	}
	if (k_O*k_Y < k_X) {
		EmitCode__val_number((inter_ti) (k_X/k_O/k_Y));
		EmitCode__up();
	}
}
#endif

#if defined(CORE_MODULE)
#line 132 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__rescale_root_emit_op(kind *kindx, int power) {
	if (kindx == NULL) return;
	kind *kindo = NULL;
	if (power == 2) kindo = Kinds__Dimensions__arithmetic_on_kinds(kindx, NULL, ROOT_OPERATION);
	if (power == 3) kindo = Kinds__Dimensions__arithmetic_on_kinds(kindx, NULL, CUBEROOT_OPERATION);
	if (kindo == NULL) return;
	int k_X = Kinds__Behaviour__scale_factor(kindx);
	int k_O = Kinds__Behaviour__scale_factor(kindo);

	if (power == 2) 
{
#line 156 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	if (k_O*k_O > k_X) {
		EmitCode__inv(TIMES_BIP); EmitCode__down();
	}
	if (k_O*k_O < k_X) {
		EmitCode__inv(DIVIDE_BIP); EmitCode__down();
	}

}
#line 141 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"

	else if (power == 3) 
{
#line 169 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	if (k_O*k_O*k_O > k_X) {
		EmitCode__inv(TIMES_BIP); EmitCode__down();
	}
	if (k_O*k_O*k_O < k_X) {
		EmitCode__inv(DIVIDE_BIP); EmitCode__down();
	}

}
#line 142 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"

	else internal_error("can only scale square and cube roots");
}
#endif

#if defined(CORE_MODULE)
#line 178 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__rescale_root_emit_factor(kind *kindx, int power) {
	if (kindx == NULL) return;
	kind *kindo = NULL;
	if (power == 2) kindo = Kinds__Dimensions__arithmetic_on_kinds(kindx, NULL, ROOT_OPERATION);
	if (power == 3) kindo = Kinds__Dimensions__arithmetic_on_kinds(kindx, NULL, CUBEROOT_OPERATION);
	if (kindo == NULL) return;
	int k_X = Kinds__Behaviour__scale_factor(kindx);
	int k_O = Kinds__Behaviour__scale_factor(kindo);

	if (power == 2) 
{
#line 202 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	if (k_O*k_O > k_X) {
		EmitCode__val_number((inter_ti) (k_O*k_O/k_X));
		EmitCode__up();
	}
	if (k_O*k_O < k_X) {
		EmitCode__val_number((inter_ti) (k_X/k_O/k_O));
		EmitCode__up();
	}

}
#line 187 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"

	else if (power == 3) 
{
#line 217 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	if (k_O*k_O*k_O > k_X) {
		EmitCode__val_number((inter_ti) (k_O*k_O*k_O/k_X));
		EmitCode__up();
	}
	if (k_O*k_O*k_O < k_X) {
		EmitCode__val_number((inter_ti) (k_X/k_O/k_O/k_O));
		EmitCode__up();
	}

}
#line 188 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"

	else internal_error("can only scale square and cube roots");
}
#endif

#line 293 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__describe(OUTPUT_STREAM, scaling_transformation sc) {
	WRITE("scaling: x units --> ");
	if (sc.use_integer_scaling)
		WRITE("%d x + %x stored at runtime (int)", sc.int_M, sc.int_O);
	else
		WRITE("%g x + %g stored at runtime (real)", sc.real_M, sc.real_O);
	switch (sc.scaling_mode) {
		case LP_SCALED_UP: WRITE(" (defined as benchmark * "); break;
		case LP_SCALED_DOWN: WRITE(" (defined as benchmark / "); break;
		case LP_SCALED_AT: WRITE(" (defined as scaled at "); break;
	}
	if (sc.use_integer_scaling) WRITE("%d)", sc.int_scalar);
	else WRITE("%g)", sc.real_scalar);
}

#line 314 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
scaling_transformation Kinds__Scalings__new(int integer_valued,
	int scaled, int int_s, double real_s, int offset, double real_offset) {
	scaling_transformation sc;
	sc.use_integer_scaling = integer_valued;
	sc.int_O = 0; sc.real_O = 0.0;
	if (integer_valued) sc.int_O = offset; else sc.real_O = (double) real_offset;
	sc.int_M = 1; sc.real_M = 1.0;
	sc.scaling_mode = scaled;
	sc.int_scalar = int_s;
	sc.real_scalar = real_s;
	return sc;
}

#line 331 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__convert_to_real(scaling_transformation *sc) {
	if (sc->use_integer_scaling) {
		sc->real_O = (double) sc->int_O; sc->int_O = 0;
		sc->real_M = (double) sc->int_M; sc->int_M = 1;
		sc->real_scalar = (double) sc->int_scalar; sc->int_scalar = 1;
		sc->use_integer_scaling = FALSE;
	}
}

#line 348 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
int Kinds__Scalings__determine_M(scaling_transformation *sc,
	scaling_transformation *benchmark_sc,
	int first, int equiv, int alt) {
	int rescale_the_others_by_this = 1; 
	if (first) 
{
#line 369 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	if (((sc->int_scalar != 1) || (sc->real_scalar != 1.0)) &&
		((sc->scaling_mode == LP_SCALED_UP) ||
		(sc->scaling_mode == LP_SCALED_DOWN) ||
		(equiv) ||
		((sc->scaling_mode == LP_SCALED_AT) && (sc->use_integer_scaling == FALSE))))
		KindsModule__problem_handler(LPCantScaleYet_KINDERROR, NULL, NULL, NULL, NULL);
	sc->int_M = sc->int_scalar;

}
#line 352 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"

	else 
{
#line 383 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	if (((sc->int_scalar != 1) || (sc->real_scalar != 1.0)) &&
		((alt) && (sc->scaling_mode == LP_SCALED_AT)))
		KindsModule__problem_handler(LPCantScaleTwice_KINDERROR, NULL, NULL, NULL, NULL);

	if (equiv)
		
{
#line 401 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	if (sc->use_integer_scaling)
		sc->int_M = sc->int_scalar;
	else
		sc->real_M = sc->real_scalar;

}
#line 388 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"

	else
		
{
#line 439 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	if (benchmark_sc == NULL) internal_error("no benchmark for comparison");
	if (sc->scaling_mode == LP_SCALED_DOWN) {
		if (sc->use_integer_scaling) {
			int B = benchmark_sc->int_M;
			int k = sc->int_scalar;
			int g = Kinds__Dimensions__gcd(B, k);
			sc->int_M = B/g;
			rescale_the_others_by_this = k/g;
		} else {
			double B = benchmark_sc->real_M;
			double k = sc->real_scalar;
			sc->real_M = B/k;
		}
	} else if (sc->scaling_mode == LP_SCALED_UP) {
		if (sc->use_integer_scaling) {
			int B = benchmark_sc->int_M;
			int k = sc->int_scalar;
			sc->int_M = B*k;
		} else {
			double B = benchmark_sc->real_M;
			double k = sc->real_scalar;
			sc->real_M = B*k;
		}
	} else if (sc->scaling_mode == LP_SCALED_AT) {
		if (sc->use_integer_scaling) {
			sc->int_M = benchmark_sc->int_M;
		} else {
			sc->real_M = benchmark_sc->real_M;
		}
	}

}
#line 390 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
;

}
#line 353 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
;
	return rescale_the_others_by_this;
}

#line 480 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
scaling_transformation Kinds__Scalings__enlarge(scaling_transformation sc, int F) {
	if (sc.use_integer_scaling) {
		sc.int_M *= F;
	} else {
		sc.real_M *= F;
	}
	return sc;
}

#line 489 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
scaling_transformation Kinds__Scalings__contract(scaling_transformation sc, int F,
	int *loses_accuracy) {
	*loses_accuracy = FALSE;
	if (sc.use_integer_scaling) {
		if (sc.int_M % F != 0) *loses_accuracy = TRUE;
		sc.int_M /= F;
	} else {
		sc.real_M /= F;
	}
	return sc;
}

#line 506 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
int Kinds__Scalings__compare(scaling_transformation A, scaling_transformation B) {
	if (A.use_integer_scaling != B.use_integer_scaling)
		internal_error("scalings incomparable");
	if (A.use_integer_scaling) {
		if (A.int_M > B.int_M) return 1;
		if (A.int_M < B.int_M) return -1;
		if (A.int_O > B.int_O) return 1;
		if (A.int_O < B.int_O) return -1;
	} else {
		if (A.real_M > B.real_M) return 1;
		if (A.real_M < B.real_M) return -1;
		if (A.real_O > B.real_O) return 1;
		if (A.real_O < B.real_O) return -1;
	}
	return 0;
}

#line 527 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
int Kinds__Scalings__get_integer_multiplier(scaling_transformation sc) {
	return sc.int_M;
}

#line 534 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
int Kinds__Scalings__involves_scale_change(scaling_transformation sc) {
	if (sc.int_M != 1) return TRUE;
	if (sc.real_M != 1.0) return TRUE;
	return FALSE;
}

#line 546 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
int Kinds__Scalings__quantum(scaling_transformation sc) {
	return (int) Kinds__Scalings__quanta_to_value(sc, 1);
}

#line 550 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
double Kinds__Scalings__real_quantum(scaling_transformation sc) {
	return Kinds__Scalings__real_quanta_to_value(sc, 1.0);
}

#line 558 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
int Kinds__Scalings__quanta_to_value(scaling_transformation sc, int q) {
	return q*sc.int_M + sc.int_O;
}

#line 562 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
double Kinds__Scalings__real_quanta_to_value(scaling_transformation sc, double q) {
	return q*sc.real_M + sc.real_O;
}

#line 578 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__value_to_quanta(int v, scaling_transformation sc, int *q, int *r) {
	if (sc.use_integer_scaling == FALSE) internal_error("inversion unimplemented");
	if (r) *r = (v - sc.int_O) % (sc.int_M);
	if (q) *q = (v - sc.int_O) / (sc.int_M);
}

#line 584 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
double Kinds__Scalings__real_value_to_quanta(double v, scaling_transformation sc) {
	return (v - sc.real_O) / (sc.real_M);
}

#if defined(CORE_MODULE)
#line 595 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__compile_quanta_to_value(scaling_transformation sc,
	inter_name *V_var, inter_symbol *sgn_var, inter_symbol *x_var, inter_symbol *label) {
	if (sc.use_integer_scaling) {
		Kinds__Scalings__compile_scale_and_add(
			InterNames__to_symbol(V_var), sgn_var, sc.int_M, sc.int_O, x_var, label);
	} else {
		if (sc.real_M != 1.0) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, V_var);
				EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_TIMES_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, V_var);
					EmitCode__val_real(sc.real_M);
				EmitCode__up();
			EmitCode__up();
		}
		if (sc.real_O != 0.0) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value, V_var);
				EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_PLUS_HL));
				EmitCode__down();
					EmitCode__val_iname(K_value, V_var);
					EmitCode__val_real(sc.real_O);
				EmitCode__up();
			EmitCode__up();
		}
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_NAN_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, V_var);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(JUMP_BIP);
				EmitCode__down();
					EmitCode__lab(label);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}
}
#endif

#if defined(CORE_MODULE)
#line 660 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__compile_scale_and_add(inter_symbol *var, inter_symbol *sgn_var,
	int scale_factor, int to_add, inter_symbol *var_to_add, inter_symbol *label) {
	if (scale_factor > 1) {
		long long int max = 2147483647LL;
		if (TargetVMs__is_16_bit(Task__vm())) max = 32767LL;
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, sgn_var);
				EmitCode__val_number(1);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				
{
#line 704 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(OR_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, var);
				EmitCode__val_number((inter_ti) (max/scale_factor));
			EmitCode__up();
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, var);
					EmitCode__val_number((inter_ti) (max/scale_factor));
				EmitCode__up();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__inv(PLUS_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) to_add);
						EmitCode__val_symbol(K_value, var_to_add);
					EmitCode__up();
					EmitCode__val_number((inter_ti) (max/scale_factor));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 674 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
;
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				max++;
				
{
#line 704 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(OR_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, var);
				EmitCode__val_number((inter_ti) (max/scale_factor));
			EmitCode__up();
			EmitCode__inv(AND_BIP);
			EmitCode__down();
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, var);
					EmitCode__val_number((inter_ti) (max/scale_factor));
				EmitCode__up();
				EmitCode__inv(GT_BIP);
				EmitCode__down();
					EmitCode__inv(PLUS_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) to_add);
						EmitCode__val_symbol(K_value, var_to_add);
					EmitCode__up();
					EmitCode__val_number((inter_ti) (max/scale_factor));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				EmitCode__lab(label);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 679 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
;
			EmitCode__up();
		EmitCode__up();
	}
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, var);
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__inv(TIMES_BIP);
			EmitCode__down();
				EmitCode__val_number((inter_ti) scale_factor);
				EmitCode__val_symbol(K_value, var);
			EmitCode__up();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__val_number((inter_ti) to_add);
				EmitCode__val_symbol(K_value, var_to_add);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();
}
#endif

#if defined(CORE_MODULE)
#line 745 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__compile_value_to_quanta(scaling_transformation sc,
	inter_symbol *V_var, inter_symbol *R_var) {
	if (sc.use_integer_scaling) {
		if (sc.int_O != 0) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, V_var);
				EmitCode__inv(MINUS_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, V_var);
					EmitCode__val_number((inter_ti) sc.int_O);
				EmitCode__up();
			EmitCode__up();
		}
		if (sc.int_M != 1) {
			if (R_var) {
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, R_var);
					EmitCode__inv(MODULO_BIP);
					EmitCode__down();
						EmitCode__val_symbol(K_value, V_var);
						EmitCode__val_number((inter_ti) sc.int_M);
					EmitCode__up();
				EmitCode__up();
			}
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, V_var);
				EmitCode__inv(DIVIDE_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, V_var);
					EmitCode__val_number((inter_ti) sc.int_M);
				EmitCode__up();
			EmitCode__up();
		}
	} else {
		if (sc.int_M != 0.0) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, V_var);
				EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_MINUS_HL));
				EmitCode__down();
					EmitCode__val_symbol(K_value, V_var);
					EmitCode__val_real(sc.real_O);
				EmitCode__up();
			EmitCode__up();
		}
		if (sc.real_M != 1.0) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, V_var);
				EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_DIVIDE_HL));
				EmitCode__down();
					EmitCode__val_symbol(K_value, V_var);
					EmitCode__val_real(sc.real_M);
				EmitCode__up();
			EmitCode__up();
		}
	}
}
#endif

#if defined(CORE_MODULE)
#line 815 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__compile_threshold_test(scaling_transformation sc,
	inter_symbol *V_var, inter_ti op) {
	EmitCode__inv(op);
	EmitCode__down();
	if (sc.use_integer_scaling) {
		EmitCode__call(Hierarchy__find(NUMBER_TY_ABS_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, V_var);
		EmitCode__up();
		EmitCode__val_number((inter_ti) Kinds__Scalings__quantum(sc));
	} else {
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_COMPARE_HL));
		EmitCode__down();
			EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_ABS_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, V_var);
			EmitCode__up();
			EmitCode__val_real(Kinds__Scalings__real_quantum(sc));
		EmitCode__up();
		EmitCode__val_number(0);
	}
	EmitCode__up();
}
#endif

#if defined(CORE_MODULE)
#line 847 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
void Kinds__Scalings__compile_print_in_quanta(scaling_transformation sc,
	inter_symbol *V_var, inter_symbol *R_var, inter_symbol *S_var) {

	Kinds__Scalings__compile_value_to_quanta(sc, V_var, R_var);

	if (sc.use_integer_scaling) {
		EmitCode__inv(PRINTNUMBER_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, V_var);
		EmitCode__up();

		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, R_var);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				
{
#line 889 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(TL_IS_5099);
	EmitCode__up();

	int M = sc.int_M;
	int cl10M = 1; while (M > cl10M) cl10M = cl10M*10;

	TEMPORARY_TEXT(C)
	WRITE_TO(C, "M = %d, ceiling(log_10(M)) = %d", M, cl10M);
	EmitCode__comment(C);
	DISCARD_TEXT(C)

	if (cl10M % M == 0)
		
{
#line 923 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	int t = cl10M/M;
	if (t != 1) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, R_var);
			EmitCode__inv(TIMES_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, R_var);
				EmitCode__val_number((inter_ti) t);
			EmitCode__up();
		EmitCode__up();
	}

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, S_var);
		EmitCode__val_number((inter_ti) cl10M);
	EmitCode__up();

	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__inv(MODULO_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, R_var);
					EmitCode__val_number(10);
				EmitCode__up();
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, R_var);
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, R_var);
				EmitCode__inv(DIVIDE_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, R_var);
					EmitCode__val_number(10);
				EmitCode__up();
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, S_var);
				EmitCode__inv(DIVIDE_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, S_var);
					EmitCode__val_number(10);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__inv(LT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, R_var);
			EmitCode__inv(DIVIDE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, S_var);
				EmitCode__val_number(10);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(PRINT_BIP);
			EmitCode__down();
				EmitCode__val_text(TL_IS_5100);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, S_var);
				EmitCode__inv(DIVIDE_BIP);
				EmitCode__down();
					EmitCode__val_symbol(K_value, S_var);
					EmitCode__val_number(10);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(PRINTNUMBER_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, R_var);
	EmitCode__up();

}
#line 903 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"

	else
		
{
#line 1023 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
	int R = 1;
	while (R<=M) {
		R = R*10;
		int g = Kinds__Dimensions__gcd(R, M);
		EmitCode__inv(PRINTNUMBER_BIP);
		EmitCode__down();
			EmitCode__inv(MODULO_BIP);
			EmitCode__down();
				EmitCode__inv(PLUS_BIP);
				EmitCode__down();
					EmitCode__inv(MODULO_BIP);
					EmitCode__down();
						EmitCode__inv(DIVIDE_BIP);
						EmitCode__down();
							EmitCode__inv(TIMES_BIP);
							EmitCode__down();
								EmitCode__val_symbol(K_value, R_var);
								EmitCode__val_number((inter_ti) (R/g));
							EmitCode__up();
							EmitCode__val_number((inter_ti) (M/g));
						EmitCode__up();
						EmitCode__val_number(10);
					EmitCode__up();
					EmitCode__val_number(10);
				EmitCode__up();
				EmitCode__val_number(10);
			EmitCode__up();
		EmitCode__up();
	}

}
#line 905 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
;

}
#line 867 "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w"
;
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_SAY_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, V_var);
		EmitCode__up();
	}
}
#endif

#line 12 "services/kinds-module/Chapter 4/Neptune Files.w"
void NeptuneFiles__load(filename *F) {
	parse_node *cs = current_sentence;
	current_sentence = NULL;
	TextFiles__read(F, FALSE, "unable to read kinds file", TRUE,
		&NeptuneFiles__load_kinds_helper, NULL, NULL);
	current_sentence = cs;
}

#line 20 "services/kinds-module/Chapter 4/Neptune Files.w"
void NeptuneFiles__load_kinds_helper(text_stream *text, text_file_position *tfp, void *state) {
	NeptuneFiles__read_command(text, tfp);
}

#line 24 "services/kinds-module/Chapter 4/Neptune Files.w"
void NeptuneFiles__read_command(text_stream *command, text_file_position *tfp) {
	Str__trim_white_space(command);
	if ((Str__get_first_char(command) == '!') ||
		(Str__get_first_char(command) == 0)) return; 

	single_kind_command stc = NeptuneSyntax__parse_command(command, tfp);
	if (stc.completed) return;

	if (NeptuneMacros__recording()) NeptuneMacros__record_into_macro(stc, tfp);
	else if (stc.defined_for) KindCommands__apply(stc, stc.defined_for);
	else NeptuneFiles__error(command, TL_IS_5101, tfp);
}

#line 51 "services/kinds-module/Chapter 4/Neptune Files.w"
void NeptuneFiles__error(text_stream *command, text_stream *error,
	text_file_position *tfp) {
	TEMPORARY_TEXT(E)
	if (tfp)
		WRITE_TO(E,
			"error in Neptune file '%f', line %d ('%S'): %S",
				tfp->text_file_filename, tfp->line_count, command, error);
	else
		WRITE_TO(E,
			"error in Neptune command execution: %S", error);
	KindsModule__problem_handler(NeptuneError_KINDERROR, NULL, E, NULL, NULL);
	DISCARD_TEXT(E)
}

#line 65 "services/kinds-module/Chapter 4/Neptune Files.w"
void NeptuneFiles__warning(text_stream *command, text_stream *error,
	text_file_position *tfp) {
	TEMPORARY_TEXT(E)
	if (tfp)
		WRITE_TO(E,
			"warning on Neptune file '%f', line %d ('%S'): %S",
				tfp->text_file_filename, tfp->line_count, command, error);
	else
		WRITE_TO(E,
			"warning on Neptune command execution: %S", error);
	KindsModule__problem_handler(NeptuneError_KINDERROR, NULL, E, NULL, NULL);
	DISCARD_TEXT(E)
}

#line 91 "services/kinds-module/Chapter 4/Neptune Syntax.w"
kind_command_definition table_of_kind_commands[] = {
	{ "can-coincide-with-property",     can_coincide_with_property_KCC,     BOOLEAN_KCA, NULL },
	{ "can-exchange",                   can_exchange_KCC,                   BOOLEAN_KCA, NULL },
	{ "indexed-grey-if-empty",          indexed_grey_if_empty_KCC,          BOOLEAN_KCA, NULL },
	{ "is-incompletely-defined",        is_incompletely_defined_KCC,        BOOLEAN_KCA, NULL },
	{ "multiple-block",                 -1,                                 BOOLEAN_KCA,
	  "'multiple-block: no' can be omitted; 'multiple-block: yes' should now be 'flexible-long-block-size: N' for some typical field count N" },
	{ "long-block-size",                long_block_size_KCC,                NUMERIC_KCA, NULL },
	{ "flexible-long-block-size",       flexible_long_block_size_KCC,       NUMERIC_KCA, NULL },
	{ "forbid-assertion-creation",      forbid_assertion_creation_KCC,      BOOLEAN_KCA, NULL },

	{ "constant-compilation-method",    constant_compilation_method_KCC,    CCM_KCA, NULL },

	{ "comparison-routine",             compare_function_KCC,               TEXT_KCA,
	  "this command has been renamed 'compare-function'" },
	{ "compare-function",               compare_function_KCC,               TEXT_KCA, NULL },
	{ "default-value",                  default_value_KCC,                  TEXT_KCA, NULL },
	{ "distinguishing-routine",         distinguish_function_KCC,           TEXT_KCA,
	  "this command has been renamed 'distinguish-function'" },
	{ "distinguish-function",           distinguish_function_KCC,           TEXT_KCA, NULL },
	{ "documentation-reference",        documentation_reference_KCC,        TEXT_KCA, NULL },
	{ "parsing-routine",                understand_function_KCC,            TEXT_KCA,
	  "this command has been renamed 'understand-function'" },
	{ "understand-function",            understand_function_KCC,            TEXT_KCA, NULL },
	{ "printing-routine",               say_function_KCC,                   TEXT_KCA,
	  "this command has been renamed 'say-function'" },
	{ "say-function",                   say_function_KCC,                   TEXT_KCA, NULL },
	{ "printing-routine-for-debugging", -1,                                 TEXT_KCA,
	  "this command has been withdrawn" },
	{ "index-default-value",            index_default_value_KCC,            TEXT_KCA, NULL },
	{ "index-maximum-value",            index_maximum_value_KCC,            TEXT_KCA, NULL },
	{ "index-minimum-value",            index_minimum_value_KCC,            TEXT_KCA, NULL },
	{ "loop-domain-schema",             loop_domain_schema_KCC,             TEXT_KCA, NULL },
	{ "recognition-routine",            recognise_function_KCC,             TEXT_KCA,
	  "this command has been renamed 'recognise-function'" },
	{ "recognise-function",             recognise_function_KCC,             TEXT_KCA, NULL },
	{ "specification-text",             specification_text_KCC,             TEXT_KCA, NULL },

	{ "create-function",                create_function_KCC,                TEXT_KCA, NULL },
	{ "cast-function",                  cast_function_KCC,                  TEXT_KCA, NULL },
	{ "copy-function",                  copy_function_KCC,                  TEXT_KCA, NULL },
	{ "copy-short-block-function",      copy_short_block_function_KCC,      TEXT_KCA, NULL },
	{ "quick-copy-function",            quick_copy_function_KCC,            TEXT_KCA, NULL },
	{ "destroy-function",               destroy_function_KCC,               TEXT_KCA, NULL },
	{ "make-mutable-function",          make_mutable_function_KCC,          TEXT_KCA, NULL },
	{ "hash-function",                  hash_function_KCC,                  TEXT_KCA, NULL },
	{ "long-block-size-function",       long_block_size_function_KCC,       TEXT_KCA, NULL },
	{ "serialise-function",             serialise_function_KCC,             TEXT_KCA, NULL },
	{ "unserialise-function",           unserialise_function_KCC,           TEXT_KCA, NULL },

	{ "comparison-schema",              comparison_schema_KCC,              SCHEMA_KCA, NULL },
	{ "compatible-with",                compatible_with_KCC,                CONSTRUCTOR_KCA, NULL },
	{ "conforms-to",                    conforms_to_KCC,                    CONSTRUCTOR_KCA, NULL },

	{ "plus-schema",	 				plus_schema_KCC,					SCHEMA_KCA, NULL },
	{ "minus-schema",					minus_schema_KCC,					SCHEMA_KCA, NULL },
	{ "times-schema",					times_schema_KCC,					SCHEMA_KCA, NULL },
	{ "divide-schema",					divide_schema_KCC,					SCHEMA_KCA, NULL },
	{ "remainder-schema",				remainder_schema_KCC,				SCHEMA_KCA, NULL },
	{ "approximate-schema",				approximate_schema_KCC,				SCHEMA_KCA, NULL },
	{ "negate-schema",					negate_schema_KCC,					SCHEMA_KCA, NULL },
	{ "root-schema",					root_schema_KCC,					SCHEMA_KCA, NULL },
	{ "cuberoot-schema",				cuberoot_schema_KCC,				SCHEMA_KCA, NULL },
	{ "power-schema",					power_schema_KCC,					SCHEMA_KCA, NULL },
	{ "arithmetic-modulus",				arithmetic_modulus_KCC,				NUMERIC_KCA, NULL },
	{ "dimensionless",		 			dimensionless_KCC,					BOOLEAN_KCA, NULL },

	{ "plural",                         plural_KCC,                         VOCABULARY_KCA, NULL },
	{ "singular",                       singular_KCC,                       VOCABULARY_KCA, NULL },

	{ "terms",                          terms_KCC,                          TEXT_KCA, NULL },
	{ "index-priority",                 index_priority_KCC,                 NUMERIC_KCA, NULL },
	{ "small-block-size",               short_block_size_KCC,               NUMERIC_KCA,
	  "this command has been renamed 'short-block-size'" },
	{ "short-block-size",               short_block_size_KCC,               NUMERIC_KCA, NULL },

	{ "invent-source-text",             invent_source_text_KCC,             TEMPLATE_KCA, NULL },

	{ "instance",                       instance_KCC, 			            TEXT_KCA, NULL },

	{ "apply-macro",                    apply_macro_KCC,                    MACRO_KCA, NULL },

	{ NULL, -1, NO_KCA, NULL }
};

#line 198 "services/kinds-module/Chapter 4/Neptune Syntax.w"
kind_constructor *constructor_described = NULL;
additional_property_set *additional_property_set_described = NULL;

#line 212 "services/kinds-module/Chapter 4/Neptune Syntax.w"
additional_property_set *NeptuneSyntax__new_additional_property_set(text_stream *owner_name) {
	additional_property_set *set = CREATE(additional_property_set);
	set->owner_name = Str__duplicate(owner_name);
	set->properties = NEW_LINKED_LIST(additional_property);
	return set;
}

#line 219 "services/kinds-module/Chapter 4/Neptune Syntax.w"
single_kind_command NeptuneSyntax__parse_command(text_stream *whole_command,
	text_file_position *tfp) {
	single_kind_command stc;
	
{
#line 295 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	stc.which_kind_command = NULL;
	stc.boolean_argument = NOT_APPLICABLE;
	stc.numeric_argument = 0;
	stc.textual_argument = Str__new();
	stc.ccm_argument = -1;
	stc.vocabulary_argument = WordAssemblages__lit_0();
	stc.constructor_argument = Str__new();
	stc.macro_argument = NULL;
	stc.template_argument = NULL;
	stc.completed = FALSE;
	stc.origin = tfp;
	stc.defined_for = constructor_described;

}
#line 222 "services/kinds-module/Chapter 4/Neptune Syntax.w"
;

	if (Str__eq(whole_command, TL_IS_5102)) {
		if (StarTemplates__recording()) StarTemplates__end(whole_command, tfp);
		else if (NeptuneMacros__recording()) NeptuneMacros__end(tfp);
		else {
			constructor_described = NULL;
			additional_property_set_described = NULL;
		}
		stc.completed = TRUE;
	} else if (StarTemplates__recording()) {
		StarTemplates__record_line(whole_command, tfp);
		stc.completed = TRUE;
	} else if (Str__get_last_char(whole_command) == '{') {
		if ((constructor_described) || (additional_property_set_described)) {
			NeptuneFiles__error(whole_command,
				TL_IS_5103, tfp);
			constructor_described = NULL;
			additional_property_set_described = NULL;
		}
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, whole_command, U"properties of (%c+) {")) {
			additional_property_set_described =
				NeptuneSyntax__new_additional_property_set(mr.exp[0]);
		} else if (Regexp__match(&mr, whole_command, U"invention (%C+) {")) {
			StarTemplates__begin(mr.exp[0], tfp);
		} else if (Regexp__match(&mr, whole_command, U"macro (#%C+) {")) {
			NeptuneMacros__begin(mr.exp[0], tfp);
		} else if (Regexp__match(&mr, whole_command, U"(%C+) (%C+) (%C+) {")) {
			int should_know = NOT_APPLICABLE;
			if (Str__eq(mr.exp[0], TL_IS_5104)) should_know = FALSE;
			else if (Str__eq(mr.exp[0], TL_IS_5105)) should_know = TRUE;
			if (should_know == NOT_APPLICABLE)
				NeptuneFiles__error(whole_command,
					TL_IS_5106, tfp);
			else {
				int group = -1;
				if (Str__eq(mr.exp[1], TL_IS_5107)) group = PUNCTUATION_GRP;
				else if (Str__eq(mr.exp[1], TL_IS_5108)) group = PROTOCOL_GRP;
				else if (Str__eq(mr.exp[1], TL_IS_5109)) group = BASE_CONSTRUCTOR_GRP;
				else if (Str__eq(mr.exp[1], TL_IS_5110)) group = PROPER_CONSTRUCTOR_GRP;
				if (group < 0)
					NeptuneFiles__error(whole_command,
						TL_IS_5111, tfp);
				else {
					text_stream *name = mr.exp[2];
					
{
#line 309 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	int do_know = FamiliarKinds__is_known(name);
	if ((do_know == FALSE) && (should_know == TRUE))
		NeptuneFiles__error(whole_command, TL_IS_5114, tfp);
	if ((do_know == TRUE) && (should_know == FALSE))
		NeptuneFiles__error(whole_command, TL_IS_5115, tfp);
	constructor_described =
		KindConstructors__new(Kinds__get_construct(K_value), name, NULL, group);
	#ifdef NEW_BASE_KINDS_CALLBACK
	if ((constructor_described != CON_KIND_VARIABLE) &&
		(constructor_described != CON_INTERMEDIATE)) {
		NEW_BASE_KINDS_CALLBACK(
			Kinds__base_construction(constructor_described), NULL, name, EMPTY_WORDING);
	}
	#endif

}
#line 268 "services/kinds-module/Chapter 4/Neptune Syntax.w"
;
				}
			}
		} else {
			NeptuneFiles__error(whole_command,
				TL_IS_5112, tfp);
		}
		Regexp__dispose_of(&mr);
		stc.completed = TRUE;
	} else if (Str__get_last_char(whole_command) == ':') {
		NeptuneFiles__error(whole_command, TL_IS_5113, tfp);
		stc.completed = TRUE;
	} else {
		TEMPORARY_TEXT(command)
		TEMPORARY_TEXT(argument)

		
{
#line 328 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, whole_command, U" *(%c+?) *: *(%c+?) *")) {
		Str__copy(command, mr.exp[0]);
		Str__copy(argument, mr.exp[1]);
		Regexp__dispose_of(&mr);
	} else {
		NeptuneFiles__error(whole_command, TL_IS_5116, tfp);
	}
	Regexp__dispose_of(&mr);

}
#line 284 "services/kinds-module/Chapter 4/Neptune Syntax.w"
;
		if (additional_property_set_described) 
{
#line 339 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	int attr = NOT_APPLICABLE;
	if (Str__eq(command, TL_IS_5117)) attr = TRUE;
	if (Str__eq(command, TL_IS_5118)) attr = FALSE;
	if (attr == NOT_APPLICABLE) {
		NeptuneFiles__error(whole_command,
			TL_IS_5119, tfp);
	} else {
		additional_property *ap = CREATE(additional_property);
		ap->attr = attr;
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, argument, U"(%C+?) *= *(%c+)")) {
			if (attr)
				NeptuneFiles__error(whole_command,
					TL_IS_5120, tfp);
			ap->property_name = Str__duplicate(mr.exp[0]);
			ap->value_text = Str__duplicate(mr.exp[1]);
		} else {
			ap->property_name = Str__duplicate(argument);
			ap->value_text = (attr)?TL_IS_5121:TL_IS_5122;
		}
		if (Str__get_first_char(ap->property_name) == '~') {
			if (attr) {
				Str__delete_first_character(ap->property_name);
				ap->value_text = TL_IS_5123;
			} else {
				NeptuneFiles__error(whole_command,
					TL_IS_5124, tfp);
			}
		}
		Regexp__dispose_of(&mr);
		ADD_TO_LINKED_LIST(ap, additional_property, additional_property_set_described->properties);
	}
	stc.completed = TRUE;

}
#line 285 "services/kinds-module/Chapter 4/Neptune Syntax.w"

		else 
{
#line 374 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	
{
#line 394 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	for (int i=0; table_of_kind_commands[i].text_of_command; i++)
		if (Str__eq_narrow_string(command, table_of_kind_commands[i].text_of_command))
			stc.which_kind_command = &(table_of_kind_commands[i]);

	if (stc.which_kind_command == NULL) {
		NeptuneFiles__error(command, TL_IS_5125, tfp);
		stc.completed = TRUE; return stc;
	}

	if (stc.which_kind_command->opcode_number == -1) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "%s: %s",
			stc.which_kind_command->text_of_command, stc.which_kind_command->warning_if_used);
		NeptuneFiles__error(command, err, tfp);
		stc.completed = TRUE;
		DISCARD_TEXT(err)
		return stc;
	}
	if (stc.which_kind_command->warning_if_used) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "%s: %s",
			stc.which_kind_command->text_of_command, stc.which_kind_command->warning_if_used);
		NeptuneFiles__warning(command, err, tfp);
		DISCARD_TEXT(err)
	}

}
#line 374 "services/kinds-module/Chapter 4/Neptune Syntax.w"
;
	switch(stc.which_kind_command->operand_type) {
		case BOOLEAN_KCA: 
{
#line 421 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	if (Str__eq_wide_string(argument, U"yes")) stc.boolean_argument = TRUE;
	else if (Str__eq_wide_string(argument, U"no")) stc.boolean_argument = FALSE;
	else NeptuneFiles__error(command, TL_IS_5126, tfp);

}
#line 376 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
		case CCM_KCA: 
{
#line 426 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	if (Str__eq_wide_string(argument, U"none")) stc.ccm_argument = NONE_CCM;
	else if (Str__eq_wide_string(argument, U"literal")) stc.ccm_argument = LITERAL_CCM;
	else if (Str__eq_wide_string(argument, U"quantitative")) stc.ccm_argument = NAMED_CONSTANT_CCM;
	else if (Str__eq_wide_string(argument, U"special")) stc.ccm_argument = SPECIAL_CCM;
	else {
		NeptuneFiles__error(command,
			TL_IS_5127, tfp);
		stc.completed = TRUE; return stc;
	}

}
#line 377 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
		case CONSTRUCTOR_KCA: 
{
#line 464 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	stc.constructor_argument = Str__duplicate(argument);

}
#line 378 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
		case MACRO_KCA: 
{
#line 474 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	stc.macro_argument = NeptuneMacros__parse_name(argument);
	if (stc.macro_argument == NULL) {
		NeptuneFiles__error(command, TL_IS_5130, tfp);
		stc.completed = TRUE; return stc;
	}

}
#line 379 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
		case NUMERIC_KCA: 
{
#line 461 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	stc.numeric_argument = Str__atoi(argument, 0);

}
#line 380 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
		case TEMPLATE_KCA: 
{
#line 467 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	stc.template_argument = StarTemplates__parse_name(argument);
	if (stc.template_argument == NULL) {
		NeptuneFiles__error(command, TL_IS_5129, tfp);
		stc.completed = TRUE; return stc;
	}

}
#line 381 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
		case TEXT_KCA: 
{
#line 437 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	Str__copy(stc.textual_argument, argument);

}
#line 382 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
		case SCHEMA_KCA: 
{
#line 440 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, argument, U"(%c*?)>>>(%c+)")) {
		Str__copy(stc.constructor_argument, mr.exp[0]);
		Str__copy(stc.textual_argument, mr.exp[1]);
	} else {
		Str__copy(stc.textual_argument, argument);
	}
	Regexp__dispose_of(&mr);

}
#line 383 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
		case VOCABULARY_KCA: 
{
#line 450 "services/kinds-module/Chapter 4/Neptune Syntax.w"
	stc.vocabulary_argument = WordAssemblages__lit_0();
	feed_t id = Feeds__begin();
	Feeds__feed_text(argument);
	wording W = Feeds__end(id);
	if (Wordings__length(W) >= 30) {
		NeptuneFiles__error(command, TL_IS_5128, tfp);
		stc.completed = TRUE; return stc;
	} else
		stc.vocabulary_argument = WordAssemblages__from_wording(W);

}
#line 384 "services/kinds-module/Chapter 4/Neptune Syntax.w"
; break;
	}

}
#line 286 "services/kinds-module/Chapter 4/Neptune Syntax.w"
;
		DISCARD_TEXT(command)
		DISCARD_TEXT(argument)

	}
	return stc;
}

#line 16 "services/kinds-module/Chapter 4/Macros.w"
kind_macro_definition *current_km = NULL; 

#line 18 "services/kinds-module/Chapter 4/Macros.w"
kind_macro_definition *NeptuneMacros__new(text_stream *name) {
	kind_macro_definition *tmd = CREATE(kind_macro_definition);
	tmd->kind_macro_line_count = 0;
	tmd->kind_macro_name = Str__duplicate(name);
	return tmd;
}

#line 25 "services/kinds-module/Chapter 4/Macros.w"
kind_macro_definition *NeptuneMacros__parse_name(text_stream *name) {
	kind_macro_definition *tmd;
	LOOP_OVER(tmd, kind_macro_definition)
		if (Str__eq(name, tmd->kind_macro_name))
			return tmd;
	return NULL;
}

#line 33 "services/kinds-module/Chapter 4/Macros.w"
int NeptuneMacros__recording(void) {
	if (current_km) return TRUE;
	return FALSE;
}

#line 38 "services/kinds-module/Chapter 4/Macros.w"
void NeptuneMacros__begin(text_stream *name, text_file_position *tfp) {
	if (NeptuneMacros__parse_name(name))
		NeptuneFiles__error(name, TL_IS_5131, tfp);
	else
		current_km = NeptuneMacros__new(name);
}

#line 45 "services/kinds-module/Chapter 4/Macros.w"
void NeptuneMacros__record_into_macro(single_kind_command stc, text_file_position *tfp) {
	if (current_km == NULL)
		NeptuneFiles__error(NULL, TL_IS_5132, tfp);
	else if (current_km->kind_macro_line_count >= MAX_KIND_MACRO_LENGTH)
		NeptuneFiles__error(current_km->kind_macro_name,
			TL_IS_5133, tfp);
	else current_km->kind_macro_line[current_km->kind_macro_line_count++] = stc;
}

#line 54 "services/kinds-module/Chapter 4/Macros.w"
void NeptuneMacros__end(text_file_position *tfp) {
	if (current_km == NULL) NeptuneFiles__error(NULL,
		TL_IS_5134, tfp);
	current_km = NULL;
}

#line 64 "services/kinds-module/Chapter 4/Macros.w"
void NeptuneMacros__play_back(kind_macro_definition *macro,
	kind_constructor *con, text_file_position *tfp) {
	if (macro == NULL) NeptuneFiles__error(NULL, TL_IS_5135, tfp);
	LOGIF(KIND_CREATIONS, "Macro %S on %S (%d lines)\n",
		macro->kind_macro_name, con->explicit_identifier, macro->kind_macro_line_count);
	LOG_INDENT;
	for (int i=0; i<macro->kind_macro_line_count; i++)
		KindCommands__apply(macro->kind_macro_line[i], con);
	LOG_OUTDENT;
	LOGIF(KIND_CREATIONS, "Macro %S ended\n", macro->kind_macro_name);
}

#line 13 "services/kinds-module/Chapter 4/Star Templates.w"
kind_template_definition *StarTemplates__new(text_stream *name) {
	kind_template_definition *ttd = CREATE(kind_template_definition);
	ttd->template_name = Str__duplicate(name);
	return ttd;
}

#line 19 "services/kinds-module/Chapter 4/Star Templates.w"
kind_template_definition *StarTemplates__parse_name(text_stream *name) {
	kind_template_definition *ttd;
	LOOP_OVER(ttd, kind_template_definition)
		if (Str__eq(name, ttd->template_name))
			return ttd;
	return NULL;
}

#line 32 "services/kinds-module/Chapter 4/Star Templates.w"
kind_template_definition *current_kind_template = NULL; 

#line 34 "services/kinds-module/Chapter 4/Star Templates.w"
int StarTemplates__recording(void) {
	if (current_kind_template) return TRUE;
	return FALSE;
}

#line 39 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__begin(text_stream *name, text_file_position *tfp) {
	if (current_kind_template) NeptuneFiles__error(name, TL_IS_5136, tfp);
	if (StarTemplates__parse_name(name))
		NeptuneFiles__error(name, TL_IS_5137, tfp);
	current_kind_template = StarTemplates__new(name);
	current_kind_template->template_text = StarTemplates__open_spool();
}

#line 47 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__record_line(text_stream *line, text_file_position *tfp) {
	StarTemplates__record_to_spool(line, tfp);
}

#line 51 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__end(text_stream *command, text_file_position *tfp) {
	if (current_kind_template == NULL)
		NeptuneFiles__error(command, TL_IS_5138, tfp);
	else
		StarTemplates__close_spool();
	current_kind_template = NULL;
}

#line 70 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__note(kind_template_definition *ttd, kind_constructor *con,
	text_file_position *tfp) {
	star_invention *I = CREATE(star_invention);
	I->template = ttd;
	I->apropos = con;
	I->origin = tfp;
}

#line 84 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__transcribe_all(parse_node_tree *T) {
	star_invention *I;
	LOOP_OVER(I, star_invention) {
		if (I->apropos->group == PROTOCOL_GRP) {
			kind *K;
			LOOP_OVER_BASE_KINDS(K)
				if ((Kinds__Behaviour__definite(K)) &&
					(Kinds__eq(K, K_nil) == FALSE) &&
					(Kinds__eq(K, K_void) == FALSE) &&
					(Kinds__conforms_to(K, Kinds__base_construction(I->apropos))))
					StarTemplates__transcribe(T, I->template, K->construct, I->origin);
		} else {
			StarTemplates__transcribe(T, I->template, I->apropos, I->origin);
		}
	}
}

#line 104 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__transcribe(parse_node_tree *T,
	kind_template_definition *ttd, kind_constructor *con, text_file_position *tfp) {
	if (ttd == NULL) {
		NeptuneFiles__error(NULL, TL_IS_5139, tfp);
		return;
	}
	#ifdef CORE_MODULE
	if ((FEATURE_INACTIVE(parsing)) &&
		(Str__eq(ttd->template_name, TL_IS_5140)))
		return;
	#endif
	text_stream *p = ttd->template_text;
	int i = 0;
	while (Str__get_at(p, i)) {
		if ((Str__get_at(p, i) == '\n') || (Str__get_at(p, i) == ' ')) { i++; continue; }
		TEMPORARY_TEXT(template_line_buffer)
		int terminator = 0;
		
{
#line 139 "services/kinds-module/Chapter 4/Star Templates.w"
	while ((Str__get_at(p, i) != 0) && (Str__get_at(p, i) != '\n')) {
		if (Str__get_at(p, i) == '<') {
			TEMPORARY_TEXT(template_wildcard_buffer)
			i++;
			while ((Str__get_at(p, i) != 0) && (Str__get_at(p, i) != '\n') &&
				(Str__get_at(p, i) != '>'))
				PUT_TO(template_wildcard_buffer, Str__get_at(p, i++));
			i++;
			
{
#line 161 "services/kinds-module/Chapter 4/Star Templates.w"
	if (Str__eq_wide_string(template_wildcard_buffer, U"kind"))
		
{
#line 174 "services/kinds-module/Chapter 4/Star Templates.w"
	StarTemplates__transcribe_constructor_name(template_line_buffer, con, FALSE);

}
#line 162 "services/kinds-module/Chapter 4/Star Templates.w"

	else if (Str__eq_wide_string(template_wildcard_buffer, U"lower-case-kind"))
		
{
#line 177 "services/kinds-module/Chapter 4/Star Templates.w"
	StarTemplates__transcribe_constructor_name(template_line_buffer, con, TRUE);

}
#line 164 "services/kinds-module/Chapter 4/Star Templates.w"

	else if (Str__eq_wide_string(template_wildcard_buffer, U"say-function"))
		
{
#line 180 "services/kinds-module/Chapter 4/Star Templates.w"
	WRITE_TO(template_line_buffer, "%S", con->print_identifier);

}
#line 166 "services/kinds-module/Chapter 4/Star Templates.w"

	else if (Str__eq_wide_string(template_wildcard_buffer, U"compare-function"))
		
{
#line 183 "services/kinds-module/Chapter 4/Star Templates.w"
	WRITE_TO(template_line_buffer, "%S", con->comparison_routine);

}
#line 168 "services/kinds-module/Chapter 4/Star Templates.w"

	else
		NeptuneFiles__error(template_wildcard_buffer,
			TL_IS_5141, tfp);

}
#line 147 "services/kinds-module/Chapter 4/Star Templates.w"
;
			DISCARD_TEXT(template_wildcard_buffer)
		} else PUT_TO(template_line_buffer, Str__get_at(p, i++));
	}
	if (Str__get_last_char(template_line_buffer) == '.') {
		Str__delete_last_character(template_line_buffer); terminator = '.';
	}
	if (Str__get_last_char(template_line_buffer) == ':') {
		Str__delete_last_character(template_line_buffer); terminator = ':';
	}

}
#line 121 "services/kinds-module/Chapter 4/Star Templates.w"
;
		if (Str__len(template_line_buffer) > 0) {
			wording XW = Feeds__feed_text(template_line_buffer);
			if (terminator != 0) Sentences__make_node(T, XW, terminator);
		}
		DISCARD_TEXT(template_line_buffer)
	}
}

#line 188 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__transcribe_constructor_name(OUTPUT_STREAM, kind_constructor *con,
	int lower_case) {
	wording W = EMPTY_WORDING;
	if (con->dt_tag) W = KindConstructors__get_name(con, FALSE);
	if (Wordings__nonempty(W)) {
		if (KindConstructors__arity(con) > 0) {
			int full_length = Wordings__length(W);
			int i, w1 = Wordings__first_wn(W);
			for (i=0; i<full_length; i++) {
				if (i > 0) PUT(' ');
				vocabulary_entry *ve = Lexer__word(w1+i);
				if (ve == STROKE_V) break;
				if ((ve == CAPITAL_K_V) || (ve == CAPITAL_L_V)) WRITE("value");
				else WRITE("%V", ve);
			}
		} else {
			if (lower_case) WRITE("%+W", W);
			else WRITE("%W", W);
		}
	}
}

#line 215 "services/kinds-module/Chapter 4/Star Templates.w"
text_stream *kind_recording = NULL;

#line 220 "services/kinds-module/Chapter 4/Star Templates.w"
text_stream *StarTemplates__open_spool(void) {
	kind_recording = Str__new();
	return kind_recording;
}

#line 225 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__record_to_spool(text_stream *line, text_file_position *tfp) {
	if (kind_recording == NULL)
		NeptuneFiles__error(line, TL_IS_5142, tfp);
	else
		WRITE_TO(kind_recording, "%S\n", line);
}

#line 232 "services/kinds-module/Chapter 4/Star Templates.w"
void StarTemplates__close_spool(void) {
	kind_recording = NULL;
}

#line 6 "services/kinds-module/Chapter 4/Kind Commands.w"
void KindCommands__apply(single_kind_command stc, kind_constructor *con) {
	if (stc.completed) return;
	LOGIF(KIND_CREATIONS, "apply: %s (%d/%d/%S/%S) to %d/%S\n",
		stc.which_kind_command->text_of_command,
		stc.boolean_argument, stc.numeric_argument,
		stc.textual_argument, stc.constructor_argument,
		con->allocation_id, con->explicit_identifier);

	int tcc = stc.which_kind_command->opcode_number;

	
{
#line 29 "services/kinds-module/Chapter 4/Kind Commands.w"
	switch (tcc) {
		case invent_source_text_KCC:
			StarTemplates__note(stc.template_argument, con, stc.origin);
			return;
		case apply_macro_KCC:
			NeptuneMacros__play_back(stc.macro_argument, con, stc.origin);
			return;
	}

}
#line 16 "services/kinds-module/Chapter 4/Kind Commands.w"
;

	
{
#line 46 "services/kinds-module/Chapter 4/Kind Commands.w"
	switch (tcc) {
		SET_BOOLEAN_FIELD(can_coincide_with_property)
		SET_BOOLEAN_FIELD(can_exchange)
		SET_BOOLEAN_FIELD(indexed_grey_if_empty)
		SET_BOOLEAN_FIELD(is_incompletely_defined)
		SET_BOOLEAN_FIELD(forbid_assertion_creation)
		SET_BOOLEAN_FIELD(dimensionless)

		SET_INTEGER_FIELD(index_priority)
		SET_INTEGER_FIELD(short_block_size)
		SET_INTEGER_FIELD(long_block_size)
		SET_INTEGER_FIELD(flexible_long_block_size)
		SET_INTEGER_FIELD(arithmetic_modulus)

		SET_CCM_FIELD(constant_compilation_method)

		SET_TEXTUAL_FIELD(default_value)
		SET_TEXTUAL_FIELD(distinguish_function)
		SET_TEXTUAL_FIELD(documentation_reference)
		SET_TEXTUAL_FIELD(understand_function)
		SET_TEXTUAL_FIELD(index_default_value)
		SET_TEXTUAL_FIELD(index_maximum_value)
		SET_TEXTUAL_FIELD(index_minimum_value)
		SET_TEXTUAL_FIELD(loop_domain_schema)
		SET_TEXTUAL_FIELD(recognise_function)
		SET_TEXTUAL_FIELD(specification_text)

		SET_TEXTUAL_FIELD(create_function)
		SET_TEXTUAL_FIELD(cast_function)
		SET_TEXTUAL_FIELD(copy_function)
		SET_TEXTUAL_FIELD(copy_short_block_function)
		SET_TEXTUAL_FIELD(quick_copy_function)
		SET_TEXTUAL_FIELD(destroy_function)
		SET_TEXTUAL_FIELD(make_mutable_function)
		SET_TEXTUAL_FIELD(hash_function)
		SET_TEXTUAL_FIELD(long_block_size_function)
		SET_TEXTUAL_FIELD(serialise_function)
		SET_TEXTUAL_FIELD(unserialise_function)
	}

}
#line 18 "services/kinds-module/Chapter 4/Kind Commands.w"
;
	
{
#line 87 "services/kinds-module/Chapter 4/Kind Commands.w"
	if (tcc == compatible_with_KCC) {
		#ifdef CORE_MODULE
		if ((Str__eq(stc.constructor_argument, TL_IS_5144)) &&
			(FEATURE_INACTIVE(parsing))) return;
		#endif
		kind_constructor_casting_rule *dtcr = CREATE(kind_constructor_casting_rule);
		dtcr->next_casting_rule = con->first_casting_rule;
		con->first_casting_rule = dtcr;
		dtcr->cast_from_kind_unparsed = Str__duplicate(stc.constructor_argument);
		dtcr->cast_from_kind = NULL;
		return;
	}
	if (tcc == conforms_to_KCC) {
		kind_constructor_instance_rule *dti = CREATE(kind_constructor_instance_rule);
		dti->next_instance_rule = con->first_instance_rule;
		con->first_instance_rule = dti;
		dti->instance_of_this_unparsed = Str__duplicate(stc.constructor_argument);
		dti->instance_of_this = NULL;
		return;
	}
	if (tcc == comparison_schema_KCC) {
		kind_constructor_comparison_schema *dtcs = CREATE(kind_constructor_comparison_schema);
		dtcs->next_comparison_schema = con->first_comparison_schema;
		con->first_comparison_schema = dtcs;
		dtcs->comparator_unparsed = Str__duplicate(stc.constructor_argument);
		dtcs->comparator = NULL;
		dtcs->comparison_schema = Str__duplicate(stc.textual_argument);
		return;
	}
	if (tcc == instance_KCC) {
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, stc.textual_argument, U" *(%c+?) *= *(%C+) *= *(%C+) *")) {
			kind_constructor_instance *kci = CREATE(kind_constructor_instance);
			kci->natural_language_name = Str__duplicate(mr.exp[0]);
			kci->identifier = Str__duplicate(mr.exp[1]);
			int bad = FALSE;
			kci->value = KindCommands__parse_literal_number(mr.exp[2], &bad);
			kci->value_specified = TRUE;
			if (bad) {
				NeptuneFiles__error(stc.textual_argument,
					TL_IS_5145, stc.origin);
				kci->value = 0;
				kci->value_specified = FALSE;
			}
			ADD_TO_LINKED_LIST(kci, kind_constructor_instance, con->instances);
		} else if (Regexp__match(&mr, stc.textual_argument, U" *(%c+?) *= *(%C+) *")) {
			kind_constructor_instance *kci = CREATE(kind_constructor_instance);
			kci->natural_language_name = Str__duplicate(mr.exp[0]);
			kci->identifier = Str__duplicate(mr.exp[1]);
			kci->value = 0;
			kci->value_specified = FALSE;
			ADD_TO_LINKED_LIST(kci, kind_constructor_instance, con->instances);
		} else {
			NeptuneFiles__error(stc.textual_argument,
				TL_IS_5146, stc.origin);
		}
		Regexp__dispose_of(&mr);
		return;
	}

}
#line 19 "services/kinds-module/Chapter 4/Kind Commands.w"
;
	
{
#line 148 "services/kinds-module/Chapter 4/Kind Commands.w"
	switch (tcc) {
		case terms_KCC:
			
{
#line 220 "services/kinds-module/Chapter 4/Kind Commands.w"
	int c = 0;
	string_position pos = Str__start(stc.textual_argument);
	while (TRUE) {
		while (Characters__is_space_or_tab(Str__get(pos))) pos = Str__forward(pos);
		if (Str__get(pos) == 0) break;
		if (Str__get(pos) == ',') { c++; pos = Str__forward(pos); continue; }
		if (c >= 2) { c=1; break; }
		TEMPORARY_TEXT(wd)
		while ((!Characters__is_space_or_tab(Str__get(pos))) && (Str__get(pos) != ',')
			&& (Str__get(pos) != 0)) {
			PUT_TO(wd, Str__get(pos)); pos = Str__forward(pos);
		}
		if (Str__len(wd) > 0) {
			if (Str__eq_wide_string(wd, U"covariant")) con->variance[c] = COVARIANT;
			else if (Str__eq_wide_string(wd, U"contravariant")) con->variance[c] = CONTRAVARIANT;
			else if (Str__eq_wide_string(wd, U"optional")) con->tupling[c] = ALLOW_NOTHING_TUPLING;
			else if (Str__eq_wide_string(wd, U"list")) con->tupling[c] = ARBITRARY_TUPLING;
			else NeptuneFiles__error(wd, TL_IS_5150, stc.origin);
		}
		DISCARD_TEXT(wd)
	}
	con->constructor_arity = c+1;

}
#line 150 "services/kinds-module/Chapter 4/Kind Commands.w"
;
			return;
		case compare_function_KCC:
			if (Str__len(stc.textual_argument) > 31)
				NeptuneFiles__error(stc.textual_argument, TL_IS_5147, stc.origin);
			else con->comparison_routine = Str__duplicate(stc.textual_argument);
			return;
		case say_function_KCC:
			if (Str__len(stc.textual_argument) > 31)
				NeptuneFiles__error(stc.textual_argument, TL_IS_5148, stc.origin);
			else con->print_identifier = Str__duplicate(stc.textual_argument);
			return;
		case printing_routine_for_debugging_KCC:
			if (Str__len(stc.textual_argument) > 31)
				NeptuneFiles__error(stc.textual_argument, TL_IS_5149, stc.origin);
			else con->ACTIONS_identifier = Str__duplicate(stc.textual_argument);
			return;
		case singular_KCC: case plural_KCC: {
			vocabulary_entry **array; int length;
			WordAssemblages__as_array(&(stc.vocabulary_argument), &array, &length);
			if (length == 1) {
				Kinds__mark_vocabulary_as_kind(array[0], Kinds__base_construction(con));
			} else {
				for (int i=0; i<length; i++) {
					Vocabulary__set_flags(array[i], KIND_SLOW_MC);
					NTI__mark_vocabulary(array[i], k_kind_NTM);
				}
				if (con->group != PROPER_CONSTRUCTOR_GRP) {
					vocabulary_entry *ve = WordAssemblages__hyphenated(&(stc.vocabulary_argument));
					if (ve) Kinds__mark_vocabulary_as_kind(ve, Kinds__base_construction(con));
				}
			}
			feed_t id = Feeds__begin();
			for (int i=0; i<length; i++)
				Feeds__feed_C_string(Vocabulary__get_exemplar(array[i], FALSE));
			wording LW = Feeds__end(id);
			if (tcc == singular_KCC) {
				int ro = 0;
				if (con->group != PROPER_CONSTRUCTOR_GRP)
					ro = ADD_TO_LEXICON_NTOPT + WITH_PLURAL_FORMS_NTOPT;
				NATURAL_LANGUAGE_WORDS_TYPE *L = NULL;
				#ifdef CORE_MODULE
				L = Task__language_of_syntax();
				#endif
				noun *nt =
					Nouns__new_common_noun(LW, NEUTER_GENDER, ro,
					KIND_SLOW_MC, STORE_POINTER_kind_constructor(con), L);
				con->dt_tag = nt;
			} else {
				NATURAL_LANGUAGE_WORDS_TYPE *L = NULL;
				#ifdef CORE_MODULE
				L = Task__language_of_syntax();
				#endif
				Nouns__set_nominative_plural_in_language(con->dt_tag, LW, L);
			}
			return;
		}
		case plus_schema_KCC:        { int op = PLUS_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 207 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case minus_schema_KCC:       { int op = MINUS_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 208 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case times_schema_KCC:       { int op = TIMES_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 209 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case divide_schema_KCC:      { int op = DIVIDE_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 210 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case remainder_schema_KCC:   { int op = REMAINDER_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 211 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case approximate_schema_KCC: { int op = APPROXIMATE_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 212 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case negate_schema_KCC:      { int op = NEGATE_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 213 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case root_schema_KCC:        { int op = ROOT_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 214 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case cuberoot_schema_KCC:    { int op = CUBEROOT_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 215 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
		case power_schema_KCC:       { int op = POWER_OPERATION; 
{
#line 244 "services/kinds-module/Chapter 4/Kind Commands.w"
	arithmetic_schema *ars = CREATE(arithmetic_schema);
	ars->operands[0] = NULL;
	ars->operands[1] = NULL;
	ars->operands_unparsed[0] = NULL;
	ars->operands_unparsed[1] = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, stc.textual_argument, U"(%C+), *(%C+): *(%c+)")) {
		ars->operands_unparsed[0] = Str__duplicate(mr.exp[0]);
		ars->operands_unparsed[1] = Str__duplicate(mr.exp[1]);
		ars->schema = Str__duplicate(mr.exp[2]);
	} else {
		ars->schema = Str__duplicate(stc.textual_argument);
	}
	Regexp__dispose_of(&mr);
	ADD_TO_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op]);

}
#line 216 "services/kinds-module/Chapter 4/Kind Commands.w"
; return; }
	}

}
#line 20 "services/kinds-module/Chapter 4/Kind Commands.w"
;

	TEMPORARY_TEXT(cmd)
	WRITE_TO(cmd, "%s", stc.which_kind_command->text_of_command);
	NeptuneFiles__error(cmd, TL_IS_5143, stc.origin);
	DISCARD_TEXT(cmd)
}

#line 264 "services/kinds-module/Chapter 4/Kind Commands.w"
int KindCommands__parse_literal_number(text_stream *S, int *bad) {
	*bad = FALSE;
	int sign = 1, from = 0, to = Str__len(S)-1;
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
		else { *bad = TRUE; break; }
		if (d > base) { *bad = TRUE; break; }
		N = base*N + (long long int) d;
		if (pos.index > 34) { *bad = TRUE; break; }
	}
	if (*bad == FALSE) {
		N = sign*N;
		return (int) N;
	}
	return -1;
}

#line 204 "services/kinds-module/Chapter 4/Kind Constructors.w"
kind_constructor *KindConstructors__new(kind_constructor *super,
	text_stream *source_name, text_stream *initialisation_macro, int group) {
	kind_constructor *con = CREATE(kind_constructor);
	kind_constructor **pC = FamiliarKinds__known_con(source_name);
	if (pC) *pC = con;

	int copied = FALSE;
	if (super == Kinds__get_construct(K_value)) 
{
#line 234 "services/kinds-module/Chapter 4/Kind Constructors.w"
	con->dt_tag = NULL;
	con->group = 0; 

	
	con->is_incompletely_defined = FALSE;
	con->where_defined_in_source_text = NULL; 

	
	con->constructor_arity = 0; 
	for (int i=0; i<MAX_KIND_CONSTRUCTION_ARITY; i++) {
		con->variance[i] = COVARIANT;
		con->tupling[i] = NO_TUPLING;
	}
	con->cached_kind = NULL;

	
	con->superkind_set_at = NULL;
	con->first_casting_rule = NULL;
	con->first_instance_rule = NULL;

	
	con->ways_to_write_literals = NULL;
	con->named_values_created_with_table = NULL;
	con->next_free_value = 1;
	con->constant_compilation_method = NONE_CCM;
	con->forbid_assertion_creation = FALSE;

	
	con->base_as_infs = NULL; 
	con->default_value = Str__new();

	
	con->can_coincide_with_property = FALSE;
	con->coinciding_property = NULL;

	
	con->dimensionless = TRUE;
	con->comparison_routine = Str__new();
	WRITE_TO(con->comparison_routine, "UnsignedCompare");
	if ((con == CON_KIND_VARIABLE) || (con == CON_INTERMEDIATE) ||
		((Str__eq_wide_string(source_name, U"NUMBER_TY")) ||
			(Str__eq_wide_string(source_name, U"REAL_NUMBER_TY"))))
		con->dimensional_form =
			Kinds__Dimensions__fundamental_unit_sequence(NULL);
	else
		con->dimensional_form =
			Kinds__Dimensions__fundamental_unit_sequence(Kinds__base_construction(con));
	con->dimensional_form_fixed = FALSE;
	Kinds__Dimensions__dim_initialise(&(con->dim_rules));
	con->relative_kind = NULL;

	
	con->explicit_identifier = Str__new();
	con->class_number = 0;

	
	con->long_block_size = 0;
	con->flexible_long_block_size = 0;
	con->short_block_size = 1;
	con->can_exchange = FALSE;
	con->first_comparison_schema = NULL;
	con->distinguish_function = NULL;
	con->loop_domain_schema = NULL;
	con->instances = NEW_LINKED_LIST(kind_constructor_instance);

	
	con->print_identifier = Str__new();
	con->ACTIONS_identifier = Str__new();

	con->understand_as_values = NULL;
	con->understand_function = NULL;
	con->recognise_function = NULL;

	
	con->create_function = NULL;
	con->cast_function = NULL;
	con->copy_function = NULL;
	con->copy_short_block_function = NULL;
	con->quick_copy_function = NULL;
	con->destroy_function = NULL;
	con->make_mutable_function = NULL;
	con->hash_function = NULL;
	con->long_block_size_function = NULL;
	con->serialise_function = NULL;
	con->unserialise_function = NULL;
	for (int op=0; op<NO_DEFINED_OPERATION_VALUES; op++)
		con->arithmetic_schemas[op] = NEW_LINKED_LIST(arithmetic_schema);
	con->arithmetic_modulus = 0;

	
	con->specification_text = NULL;
	con->index_default_value = TL_IS_5151;
	con->index_maximum_value = TL_IS_5152;
	con->index_minimum_value = TL_IS_5153;
	con->index_priority = LOWEST_INDEX_PRIORITY;
	if ((group == PUNCTUATION_GRP) || (group == PROTOCOL_GRP))
		con->index_priority = 0;
	con->linguistic = FALSE;
	con->indexed_grey_if_empty = FALSE;
	con->documentation_reference = NULL;

	kind_macro_definition *set_defaults = NULL;
	switch (group) {
		case PUNCTUATION_GRP: set_defaults = NeptuneMacros__parse_name(TL_IS_5154); break;
		case PROTOCOL_GRP: set_defaults = NeptuneMacros__parse_name(TL_IS_5155); break;
		case BASE_CONSTRUCTOR_GRP: set_defaults = NeptuneMacros__parse_name(TL_IS_5156); break;
		case PROPER_CONSTRUCTOR_GRP: set_defaults = NeptuneMacros__parse_name(TL_IS_5157); break;
	}
	if (set_defaults) NeptuneMacros__play_back(set_defaults, con, NULL);

	if (Str__len(initialisation_macro) > 0)
		NeptuneMacros__play_back(NeptuneMacros__parse_name(initialisation_macro), con, NULL);

}
#line 211 "services/kinds-module/Chapter 4/Kind Constructors.w"

	else { 
{
#line 357 "services/kinds-module/Chapter 4/Kind Constructors.w"
	int I = con->allocation_id;
	void *N = con->next_structure;
	void *P = con->prev_structure;
	*con = *super;
	con->allocation_id = I;
	con->next_structure = N;
	con->prev_structure = P;
	con->cached_kind = NULL; 
	con->explicit_identifier = Str__new(); 

}
#line 212 "services/kinds-module/Chapter 4/Kind Constructors.w"
; copied = TRUE; }
	con->group = group;

	con->explicit_identifier = Str__duplicate(source_name);
	#ifdef CORE_MODULE
	con->compilation_data = RTKindConstructors__new_compilation_data(con);
	KindSubjects__new(con);
	#endif
	con->where_defined_in_source_text = current_sentence;

	kind **pK = FamiliarKinds__known_kind(source_name);
	if (pK) *pK = Kinds__base_construction(con);
	return con;
}

#line 372 "services/kinds-module/Chapter 4/Kind Constructors.w"
void KindConstructors__attach_noun(kind_constructor *con, noun *nt) {
	if ((con == NULL) || (nt == NULL)) internal_error("bad noun attachment");
	con->dt_tag = nt;
}

#line 377 "services/kinds-module/Chapter 4/Kind Constructors.w"
wording KindConstructors__get_name(kind_constructor *con, int plural_form) {
	if (con->dt_tag) {
		noun *nt = con->dt_tag;
		if (nt) return Nouns__nominative(nt, plural_form);
	}
	return EMPTY_WORDING;
}

#line 385 "services/kinds-module/Chapter 4/Kind Constructors.w"
wording KindConstructors__get_name_in_play(kind_constructor *con, int plural_form,
	NATURAL_LANGUAGE_WORDS_TYPE *nl) {
	if (con->dt_tag) {
		noun *nt = con->dt_tag;
		if (nt) return Nouns__nominative_in_language(nt, plural_form, nl);
	}
	return EMPTY_WORDING;
}

#line 394 "services/kinds-module/Chapter 4/Kind Constructors.w"
noun *KindConstructors__get_noun(kind_constructor *con) {
	if (con == NULL) return NULL;
	return con->dt_tag;
}

#line 399 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__name_in_template_code(kind_constructor *con) {
	return con->explicit_identifier;
}

#line 407 "services/kinds-module/Chapter 4/Kind Constructors.w"
kind_constructor *KindConstructors__parse(text_stream *sn) {
	if (sn == NULL) return NULL;
	kind_constructor *con;
	LOOP_OVER(con, kind_constructor)
		if (Str__eq(sn, con->explicit_identifier))
			return con;
	return NULL;
}

#line 421 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__convert_to_unit(kind_constructor *con) {
	if (con->is_incompletely_defined == TRUE) {
		NeptuneMacros__play_back(NeptuneMacros__parse_name(TL_IS_5158), con, NULL);
		return TRUE;
	}
	if (KindConstructors__is_arithmetic(con)) return TRUE; 
	return FALSE;
}

#line 430 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__convert_to_enumeration(kind_constructor *con) {
	if (con->is_incompletely_defined == TRUE) {
		NeptuneMacros__play_back(NeptuneMacros__parse_name(TL_IS_5159), con, NULL);
		if (con->linguistic)
			NeptuneMacros__play_back(NeptuneMacros__parse_name(TL_IS_5160), con, NULL);
		return TRUE;
	}
	if (KindConstructors__is_an_enumeration(con)) return TRUE; 
	return FALSE;
}

#line 444 "services/kinds-module/Chapter 4/Kind Constructors.w"
void KindConstructors__convert_to_real(kind_constructor *con) {
	NeptuneMacros__play_back(NeptuneMacros__parse_name(TL_IS_5161), con, NULL);
}

#line 452 "services/kinds-module/Chapter 4/Kind Constructors.w"
void KindConstructors__mark_as_linguistic(kind_constructor *con) {
	con->linguistic = TRUE;
}

#line 459 "services/kinds-module/Chapter 4/Kind Constructors.w"
kind **KindConstructors__cache_location(kind_constructor *con) {
	if (con) return &(con->cached_kind);
	return NULL;
}

#line 464 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__arity(kind_constructor *con) {
	if (con == NULL) return 0;
	if (con->group == PROPER_CONSTRUCTOR_GRP) return con->constructor_arity;
	return 0;
}

#line 470 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__tupling(kind_constructor *con, int b) {
	return con->tupling[b];
}

#line 474 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__variance(kind_constructor *con, int b) {
	return con->variance[b];
}

#line 478 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__is_base(kind_constructor *con) {
	if (con == NULL) return FALSE;
	if (con->group == BASE_CONSTRUCTOR_GRP) return TRUE;
	return FALSE;
}

#line 484 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__is_proper_constructor(kind_constructor *con) {
	if (con == NULL) return FALSE;
	if (con->group == PROPER_CONSTRUCTOR_GRP) return TRUE;
	return FALSE;
}

#line 495 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__is_definite(kind_constructor *con) {
	if ((con->group == BASE_CONSTRUCTOR_GRP) ||
		(con->group == PROPER_CONSTRUCTOR_GRP))
			return TRUE;
	if ((con == CON_VOID) || (con == CON_NIL) || (con == CON_INTERMEDIATE))
		return TRUE;
	return FALSE;
}

#line 504 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__is_understandable(kind_constructor *con) {
	if (con == NULL) return FALSE;
	if ((KindConstructors__is_definite(con)) &&
		(KindConstructors__compatible(con,
			Kinds__get_construct(K_understandable_value), FALSE))) return TRUE;
	return FALSE;
}

#line 512 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__is_arithmetic(kind_constructor *con) {
	if (con == NULL) return FALSE;
	if ((KindConstructors__is_definite(con)) &&
		(KindConstructors__compatible(con,
			Kinds__get_construct(K_arithmetic_value), FALSE))) return TRUE;
	return FALSE;
}

#line 520 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__is_arithmetic_and_real(kind_constructor *con) {
	if (con == NULL) return FALSE;
	if ((KindConstructors__is_definite(con)) &&
		(KindConstructors__compatible(con,
			Kinds__get_construct(K_real_arithmetic_value), FALSE))) return TRUE;
	return FALSE;
}

#line 528 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__is_an_enumeration(kind_constructor *con) {
	if (con == NULL) return FALSE;
	if ((KindConstructors__is_definite(con)) &&
		(KindConstructors__compatible(con,
			Kinds__get_construct(K_enumerated_value), FALSE))) return TRUE;
	return FALSE;
}

#line 540 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__uses_signed_comparisons(kind_constructor *kc) {
	if (kc == NULL) return FALSE;
	if (Str__eq_wide_string(kc->comparison_routine, U"signed")) return TRUE;
	return FALSE;
}

#line 546 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_comparison_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	if ((KindConstructors__is_arithmetic_and_real(kc)) && (K_real_number))
		return K_real_number->construct->comparison_routine;
	if (Str__eq_wide_string(kc->comparison_routine, U"signed")) return NULL;
	return kc->comparison_routine;
}

#line 559 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__find_cast(kind_constructor *from, kind_constructor *to) {
	if (to) {
		kind_constructor_casting_rule *dtcr;
		for (dtcr = to->first_casting_rule; dtcr; dtcr = dtcr->next_casting_rule) {
			if (Str__len(dtcr->cast_from_kind_unparsed) > 0) {
				dtcr->cast_from_kind =
					KindConstructors__parse(dtcr->cast_from_kind_unparsed);
				Str__clear(dtcr->cast_from_kind_unparsed);
			}
			if (from == dtcr->cast_from_kind)
				return TRUE;
		}
	}
	return FALSE;
}

#line 579 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__find_instance(kind_constructor *from, kind_constructor *to) {
	kind_constructor_instance_rule *dti;
	for (dti = from->first_instance_rule; dti; dti = dti->next_instance_rule) {
		if (Str__len(dti->instance_of_this_unparsed) > 0) {
			dti->instance_of_this =
				KindConstructors__parse(dti->instance_of_this_unparsed);
			Str__clear(dti->instance_of_this_unparsed);
		}
		if (dti->instance_of_this == to) return TRUE;
		if (KindConstructors__find_instance(dti->instance_of_this, to)) return TRUE;
	}
	return FALSE;
}

#line 597 "services/kinds-module/Chapter 4/Kind Constructors.w"
linked_list *KindConstructors__instances(kind_constructor *kc) {
	if (kc == NULL) return FALSE;
	return kc->instances;
}

#line 605 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_create_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->create_function;
}

#line 610 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_cast_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->cast_function;
}

#line 615 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_copy_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->copy_function;
}

#line 620 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_copy_short_block_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->copy_short_block_function;
}

#line 625 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_quick_copy_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->quick_copy_function;
}

#line 630 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_destroy_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->destroy_function;
}

#line 635 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_make_mutable_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->make_mutable_function;
}

#line 640 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_hash_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->hash_function;
}

#line 645 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_long_block_size_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->long_block_size_function;
}

#line 650 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_serialise_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->serialise_function;
}

#line 655 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_unserialise_fn_identifier(kind_constructor *kc) {
	if (kc == NULL) return NULL;
	return kc->unserialise_function;
}

#line 660 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_arithmetic_schema(int op,
	kind_constructor *kc1, kind_constructor *kc2) {
	if ((op < 0) || (op >= NO_DEFINED_OPERATION_VALUES)) return NULL;
	text_stream *candidate;
	candidate = KindConstructors__get_arithmetic_schema_from(kc1, op, kc1, kc2);
	if (Str__len(candidate) > 0) return candidate;
	candidate = KindConstructors__get_arithmetic_schema_from(kc2, op, kc1, kc2);
	if (Str__len(candidate) > 0) return candidate;
	return NULL;
}

#line 671 "services/kinds-module/Chapter 4/Kind Constructors.w"
text_stream *KindConstructors__get_arithmetic_schema_from(kind_constructor *from,
	int op, kind_constructor *kc1, kind_constructor *kc2) {
	if (from == NULL) return NULL;
	arithmetic_schema *ars;
	LOOP_OVER_LINKED_LIST(ars, arithmetic_schema, from->arithmetic_schemas[op]) {
		for (int i=0; i<2; i++) {
			if (Str__len(ars->operands_unparsed[i]) > 0) {
				ars->operands[i] = KindConstructors__parse(ars->operands_unparsed[i]);
				Str__clear(ars->operands_unparsed[i]);
			}
		}
		if (((kc1 == ars->operands[0]) || ((kc1 == from) && (ars->operands[0] == NULL))) &&
			((kc2 == ars->operands[1]) || ((kc2 == from) && (ars->operands[1] == NULL))))
			return ars->schema;
	}
	return NULL;
}

#line 689 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__get_arithmetic_modulus(kind_constructor *kc) {
	if (kc == NULL) return 0;
	return kc->arithmetic_modulus;
}

#line 694 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__is_dimensionless(kind_constructor *kc) {
	if (kc == NULL) return TRUE;
	return kc->dimensionless;
}

#line 703 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__compatible(kind_constructor *from, kind_constructor *to,
	int allow_casts) {
	if (to == from) return TRUE;
	if ((to == NULL) || (from == NULL)) return FALSE;
	if ((allow_casts) && (KindConstructors__find_cast(from, to))) return TRUE;
	if (KindConstructors__find_instance(from, to)) return TRUE;
	return FALSE;
}

#line 715 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__uses_block_values(kind_constructor *con) {
	if (con == NULL) return FALSE;
	if ((KindConstructors__is_definite(con)) &&
		(KindConstructors__compatible(con, Kinds__get_construct(K_pointer_value), FALSE)))
			return TRUE;
	return FALSE;
}

#line 723 "services/kinds-module/Chapter 4/Kind Constructors.w"
int KindConstructors__allow_word_as_pointer(kind_constructor *left,
	kind_constructor *right) {
	if (KindConstructors__uses_block_values(left) == FALSE) return FALSE;
	if (KindConstructors__uses_block_values(right) == TRUE) return FALSE;
	if (KindConstructors__compatible(right, left, TRUE)) return TRUE;
	return FALSE;
}
