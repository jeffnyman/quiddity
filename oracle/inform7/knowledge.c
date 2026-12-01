/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 50 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
nonterminal *s_object_instance_NTM = NULL;

#line 65 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
nonterminal *s_non_object_instance_NTM = NULL;

#line 74 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
nonterminal *s_instance_NTM = NULL;

#line 78 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
nonterminal *instance_of_object_NTM = NULL;

#line 87 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
nonterminal *instance_of_non_object_NTM = NULL;

#line 96 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
nonterminal *instance_NTM = NULL;

#line 211 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
nonterminal *notable_variables_NTM = NULL;

#line 179 "inform7/knowledge-module/Chapter 3/Properties.w"
nonterminal *notable_properties_NTM = NULL;

#line 218 "inform7/knowledge-module/Chapter 3/Properties.w"
nonterminal *property_name_construction_NTM = NULL;

#line 254 "inform7/knowledge-module/Chapter 3/Properties.w"
nonterminal *property_name_NTM = NULL;

#line 268 "inform7/knowledge-module/Chapter 3/Properties.w"
nonterminal *either_or_property_name_NTM = NULL;

#line 280 "inform7/knowledge-module/Chapter 3/Properties.w"
nonterminal *value_property_name_NTM = NULL;

#line 296 "inform7/knowledge-module/Chapter 3/Properties.w"
nonterminal *property_name_v_NTM = NULL;

#line 313 "inform7/knowledge-module/Chapter 3/Properties.w"
nonterminal *name_looking_like_property_test_NTM = NULL;

#line 320 "inform7/knowledge-module/Chapter 3/Properties.w"
nonterminal *ambiguous_property_name_NTM = NULL;

#line 74 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
nonterminal *same_property_as_construction_NTM = NULL;

#line 120 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
nonterminal *relation_property_name_NTM = NULL;

#line 298 "inform7/knowledge-module/Chapter 3/Measurements.w"
nonterminal *comparative_property_construction_NTM = NULL;

#line 33 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
nonterminal *measurement_adjective_definition_NTM = NULL;

#line 38 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
nonterminal *measurement_range_NTM = NULL;

#line 45 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
nonterminal *notable_naming_properties_NTM = NULL;

#line 17 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
int assert_recursion_depth = 0; 

#line 50 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
int prevailing_mood = UNKNOWN_CE;

#line 15 "inform7/knowledge-module/Chapter 2/Ordering Instances.w"
instance *first_instance_in_list = NULL;
instance **next_instance_in_current_list = NULL;
instance *last_instance_in_list = NULL;

#line 179 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
nonlocal_variable *temporary_global_VAR = NULL;
nonlocal_variable *Inter_nothing_VAR = NULL; 
nonlocal_variable *command_prompt_VAR = NULL; 
nonlocal_variable *parameter_object_VAR = NULL;

#line 168 "inform7/knowledge-module/Chapter 3/Properties.w"
property *P_description = NULL; 
property *P_specification = NULL; 
property *P_indefinite_appearance_text = NULL; 
property *P_variable_initial_value = NULL; 
property *P_grammatical_gender = NULL; 

#line 11 "inform7/knowledge-module/Chapter 3/The Provision Relation.w"
binary_predicate *R_provision = NULL;

#line 14 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
bp_family *property_comparison_bp_family = NULL;

#line 83 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject *model_world = NULL;
inference_subject *global_variables = NULL;
inference_subject *global_constants = NULL;
inference_subject *relations = NULL;

#line 9 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
inference_family *property_inf = NULL;

#line 11 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
inference_family *relation_inf = NULL;

#line 14 "inform7/knowledge-module/Chapter 1/Knowledge Module.w"
COMPILE_WRITER(booking *, RuleBookings__log)
COMPILE_WRITER(inference *, Inferences__log)
COMPILE_WRITER(inference_subject *, InferenceSubjects__log)
COMPILE_WRITER(property *, Properties__log)
COMPILE_WRITER(rulebook *, Rulebooks__log)
COMPILE_WRITER(inference_family *, Inferences__log_family)

#line 39 "inform7/knowledge-module/Chapter 1/Knowledge Module.w"
void KnowledgeModule__start(void) {
	PropertyInferences__start();
	RelationInferences__start();
	InstanceAdjectives__start();
	EitherOrPropertyAdjectives__start();
	MeasurementAdjectives__start();
	SameAsRelations__start();
	SettingPropertyRelations__start();
	ComparativeRelations__start();
	ProvisionRelation__start();
	REGISTER_WRITER('b', RuleBookings__log);
	REGISTER_WRITER('I', Inferences__log);
	REGISTER_WRITER('j', InferenceSubjects__log);
	REGISTER_WRITER('K', Rulebooks__log);
	REGISTER_WRITER('n', Inferences__log_family)
	REGISTER_WRITER('Y', Properties__log);
	Log__declare_aspect(ACTIVITY_CREATIONS_DA, U"activity creations", FALSE, FALSE);
	Log__declare_aspect(INFERENCES_DA, U"inferences", FALSE, TRUE);
	Log__declare_aspect(OBJECT_COMPILATION_DA, U"object compilation", FALSE, FALSE);
	Log__declare_aspect(PROPERTY_CREATIONS_DA, U"property creations", FALSE, FALSE);
	Log__declare_aspect(PROPERTY_PROVISION_DA, U"property provision", FALSE, FALSE);
	Log__declare_aspect(PROPERTY_TRANSLATIONS_DA, U"property translations", FALSE, FALSE);
	Log__declare_aspect(RULE_ATTACHMENTS_DA, U"rule attachments", FALSE, FALSE);
	Log__declare_aspect(RULEBOOK_COMPILATION_DA, U"rulebook compilation", FALSE, FALSE);
	Memory__reason_name(INSTANCE_COUNTING_MREASON, "instance-of-kind counting");
	Memory__reason_name(COMPILATION_SIZE_MREASON, "size estimates for compiled objects");
	Memory__reason_name(OBJECT_COMPILATION_MREASON, "compilation workspace for objects");
}
void KnowledgeModule__end(void) {
}

#line 26 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
void Assert__true(pcalc_prop *prop, int certitude) {
	Assert__inner(prop, NULL, certitude);
}

#line 30 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
void Assert__true_about(pcalc_prop *prop, inference_subject *infs,
	int certitude) {
	Assert__inner(prop, infs, certitude);
}

#line 42 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
inference_subject **current_interpretation_as_infs = NULL;
parse_node **current_interpretation_as_spec = NULL;

#line 57 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
void Assert__inner(pcalc_prop *prop, inference_subject *subject, int certainty) {
	inference_subject **saved_interpretation_as_infs = current_interpretation_as_infs;
	parse_node **saved_interpretation_as_spec = current_interpretation_as_spec;
	int saved_prevailing_mood = prevailing_mood;
	if (certainty != UNKNOWN_CE) prevailing_mood = certainty;

	inference_subject *ciawo[26]; parse_node *ciats[26];
	
{
#line 81 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	for (int k=0; k<26; k++) { ciawo[k] = NULL; ciats[k] = NULL; }
	ciawo[0] = subject; ciats[0] = NULL;
	current_interpretation_as_infs = ciawo; current_interpretation_as_spec = ciats;

}
#line 64 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;

	assert_recursion_depth++;

	Assert__inner_slated(prop);

	assert_recursion_depth--;

	prevailing_mood = saved_prevailing_mood;
	current_interpretation_as_infs = saved_interpretation_as_infs;
	current_interpretation_as_spec = saved_interpretation_as_spec;
}

#line 103 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
void Assert__inner_slated(pcalc_prop *prop) {
	if (prop == NULL) return;
	
{
#line 132 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	LOGIF(ASSERTIONS, "::");
	switch(prevailing_mood) {
		case IMPOSSIBLE_CE: LOGIF(ASSERTIONS, " (impossible)"); break;
		case UNLIKELY_CE: LOGIF(ASSERTIONS, " (unlikely)"); break;
		case UNKNOWN_CE: LOGIF(ASSERTIONS, " (no certainty)"); break;
		case LIKELY_CE: LOGIF(ASSERTIONS, " (likely)"); break;
		case INITIALLY_CE: LOGIF(ASSERTIONS, " (initially)"); break;
		case CERTAIN_CE: break;
		default: LOG(" (unknown certainty)"); break;
	}
	for (int i=0; i<26; i++) {
		if (current_interpretation_as_infs[i]) {
			LOGIF(ASSERTIONS, " %c = $j", pcalc_vars[i], current_interpretation_as_infs[i]);
		} else if (current_interpretation_as_spec[i]) {
			LOGIF(ASSERTIONS, " %c = $P", pcalc_vars[i], current_interpretation_as_spec[i]);
		}
	}
	LOGIF(ASSERTIONS, " $D\n", prop);

}
#line 105 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;
	if (Propositions__contains_nonexistence_quantifier(prop))
		
{
#line 157 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_CantAssertQuantifier),
		"the relationship you describe is not exact enough",
		"so that I cannot be sure of the initial situation. A specific "
		"relationship would be something like 'the box is a container in "
		"the Attic', rather than 'the box is a container in a room which "
		"is dark' (fine, but which dark room? You must say).");
	return;

}
#line 107 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;
	
{
#line 171 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	wording W = EMPTY_WORDING;
	if (current_sentence) W = Node__get_text(current_sentence);
	if (TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_problem_reporting(W, "be asserting something"))
		!= ALWAYS_MATCH)
		return;

}
#line 108 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;
	
{
#line 190 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	int var_states[26];
	int valid = Binding__determine_status(prop, var_states, NULL);
	if (valid == FALSE) internal_error("tried to assert malformed proposition");
	for (int i=0; i<26; i++) {
		int set = FALSE;
		if (current_interpretation_as_spec[i]) set = TRUE;
		if (current_interpretation_as_infs[i]) {
			if (current_interpretation_as_spec[i]) current_interpretation_as_infs[i] = NULL;
			set = TRUE;
		}
		if ((var_states[i] == UNUSED_VST) && (set))
			internal_error("tried to set an unused variable");
		if ((var_states[i] == BOUND_VST) && (set))
			internal_error("tried to set a bound variable");
		if ((var_states[i] == FREE_VST) && (set == FALSE))
			internal_error("failed to set a free variable");
	}

}
#line 109 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;

	TRAVERSE_VARIABLE(pl);
	int now_negated = FALSE;
	TRAVERSE_PROPOSITION(pl, prop) {
		switch(pl->element) {
			case NEGATION_OPEN_ATOM: case NEGATION_CLOSE_ATOM:
				now_negated = (now_negated)?FALSE:TRUE; break;
			case QUANTIFIER_ATOM: 
{
#line 214 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	int v = pl->terms[0].variable; if (v == -1) internal_error("bad QUANTIFIER atom");
	if (now_negated) internal_error("tried to negate existence");

	wording NW = EMPTY_WORDING;
	int is_a_var = FALSE, is_a_const = FALSE, is_a_kind = FALSE;
	kind *K = NULL;
	
{
#line 229 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	TRAVERSE_VARIABLE(lookahead);
	TRAVERSE_PROPOSITION(lookahead, pl)
		if ((lookahead->arity == 1) && (lookahead->terms[0].variable == v) &&
			(lookahead->element == PREDICATE_ATOM)) {
			unary_predicate *up = RETRIEVE_POINTER_unary_predicate(lookahead->predicate);
			if (up->family == calling_up_family) {
				NW = up->calling_name;
			}
			if (up->family == kind_up_family) {
				K = up->assert_kind;
			}
			if (up->family == is_a_kind_up_family) {
				is_a_kind = TRUE; K = up->assert_kind;
			}
			if (up->family == is_a_var_up_family) {
				is_a_var = TRUE;
			}
			if (up->family == is_a_const_up_family) {
				is_a_const = TRUE;
			}
		}

}
#line 220 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;
	
{
#line 254 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	if (is_a_kind) {
		K = Kinds__new_base(NW, K);
		current_interpretation_as_infs[v] = KindSubjects__from_kind(K);
		current_interpretation_as_spec[v] = Specifications__from_kind(K);
	} else if ((is_a_var) || (is_a_const)) {
		if (K == NULL) K = K_object;
		nonlocal_variable *q = NonlocalVariables__new_global(NW, K);
		current_interpretation_as_infs[v] = NULL;
		current_interpretation_as_spec[v] = Lvalues__new_actual_NONLOCAL_VARIABLE(q);
		if (is_a_const) NonlocalVariables__make_constant(q, FALSE);
	} else {
		instance *nc = Instances__new(NW, K);
		current_interpretation_as_infs[v] = Instances__as_subject(nc);
		if ((K == NULL) || (Kinds__Behaviour__is_object(K)))
			current_interpretation_as_spec[v] = Rvalues__from_instance(nc);
		else
			current_interpretation_as_spec[v] = Rvalues__from_instance(nc);
	}

}
#line 221 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;
	
{
#line 277 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	if (current_interpretation_as_spec[v]) {
		LOGIF(ASSERTIONS, ":: %c <-- $P\n", pcalc_vars[v], current_interpretation_as_spec[v]);
	} else if (current_interpretation_as_infs[v]) {
		LOGIF(ASSERTIONS, ":: %c <-- $j\n", pcalc_vars[v], current_interpretation_as_infs[v]);
	}

}
#line 222 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;

}
#line 117 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
; break;
			case PREDICATE_ATOM:
				switch (pl->arity) {
					case 1: 
{
#line 286 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	unary_predicate *up = RETRIEVE_POINTER_unary_predicate(pl->predicate);
	UnaryPredicateFamilies__assert(up, now_negated, pl);

}
#line 120 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
; break;
					case 2: 
{
#line 306 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	if (now_negated) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_CantAssertNegatedRelations),
			"that seems to make a negative statement about a relationship",
			"which is too vague. You must make positive assertions.");
		return;
	}

	binary_predicate *bp;
	pcalc_term pt0, pt1;

	
{
#line 370 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	bp = RETRIEVE_POINTER_binary_predicate(pl->predicate);
	pt0 = pl->terms[0]; pt1 = pl->terms[1];
	if (bp == R_equality) {
		pcalc_func *the_fn = pt0.function; int side = 1;
		if (the_fn == NULL) { the_fn = pt1.function; side = 0; }
		if (the_fn) {
			if ((pl->terms[side].function) || (the_fn->fn_of.function)) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(BelievedImpossible),
					"that is too complicated an assertion",
					"and cannot be declared as part of the initial situation. (It "
					"does make sense, and could be tested with 'if' - it's just "
					"too difficult to get right as an instruction about the starting "
					"situation.");
				return;
			}
			bp = the_fn->bp; pt0 = pl->terms[side]; pt1 = the_fn->fn_of;
		}
	}

}
#line 317 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;

	parse_node *spec0 = Assert__spec_of_term(pt0), *spec1 = Assert__spec_of_term(pt1);
	inference_subject *subj0 = Assert__subject_of_term(pt0),
		*subj1 = Assert__subject_of_term(pt1);
	if ((subj0) && (spec0 == NULL)) spec0 = InferenceSubjects__as_constant(subj0);
	if ((subj1) && (spec1 == NULL)) spec1 = InferenceSubjects__as_constant(subj1);

	#ifdef IF_MODULE
	if (bp != R_regional_containment) {
	#endif
		kind *K0 = BinaryPredicates__term_kind(bp, 0);
		kind *K1 = BinaryPredicates__term_kind(bp, 1);
		if (Kinds__Behaviour__is_subkind_of_object(K0))
			Assert__cautiously_set_kind(subj0, K0);
		if (Kinds__Behaviour__is_subkind_of_object(K1))
			Assert__cautiously_set_kind(subj1, K1);
	#ifdef IF_MODULE
	}
	#endif

	if (BinaryPredicateFamilies__assert(bp, subj0, spec0, subj1, spec1) == FALSE)
		
{
#line 342 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	LOG("$2 on ($j, $P; $j, $P)\n", bp, subj0, spec0, subj1, spec1);

	if ((Rvalues__is_nothing_object_constant(spec0)) ||
		(Rvalues__is_nothing_object_constant(spec1)))
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_RelationFailedOnNothing),
			"that is an assertion which involves 'nothing'",
			"which looks as if it might be trying to give me negative rather "
			"than positive information. There's no need to tell me something "
			"like 'Nothing is in the box.': just don't put anything in the box, "
			"and then nothing will be in it.");
	else
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(BelievedImpossible),
			"that is an assertion I can't puzzle out",
			"which seems to involve placing two things in some sort of "
			"relationship, but if so then I can't make it work. Perhaps the "
			"sentence is too complicatedly phrased, and could be broken up "
			"into two or more sentences?");

}
#line 339 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
;

}
#line 121 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
; break;
				}
				break;
		}
	}
}

#line 406 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
void Assert__cautiously_set_kind(inference_subject *inst, kind *k) {
	if ((inst == NULL) || (k == NULL)) return;
	#ifdef IF_MODULE
	if (Kinds__eq(k, K_thing)) return;
	#endif
	instance *instance_wo = InstanceSubjects__to_object_instance(inst);
	if (instance_wo == NULL) return;
	Instances__set_kind(instance_wo, k);
}

#line 430 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
parse_node *Assert__spec_of_term(pcalc_term pt) {
	if (pt.function) return NULL;
	if (pt.variable >= 0) return current_interpretation_as_spec[pt.variable];
	return pt.constant;
}

#line 450 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
inference_subject *Assert__subject_of_term(pcalc_term pt) {
	if (pt.function) return NULL;
	if (pt.variable >= 0) return current_interpretation_as_infs[pt.variable];

	parse_node *spec = pt.constant;

	if (Node__is(spec, CONSTANT_NT))
		return InferenceSubjects__from_specification(spec);

	if (Specifications__is_description(spec)) {
		if (Descriptions__to_instance(spec))
			return Instances__as_subject(Descriptions__to_instance(spec));
		if (Specifications__to_kind(spec))
			return KindSubjects__from_kind(Specifications__to_kind(spec));
	}

	if (Node__is(spec, NONLOCAL_VARIABLE_NT)) {
		inference_subject *diversion =
			NonlocalVariables__get_alias(Node__get_constant_nonlocal_variable(spec));
		if (diversion) return diversion;
	}

	return NULL;
}

#line 481 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
int Assert__testable_at_compile_time(pcalc_prop *prop) {
	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, prop) {
		switch(pl->element) {
			case PREDICATE_ATOM:
				switch (pl->arity) {
					case 1: 
{
#line 498 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	unary_predicate *up = RETRIEVE_POINTER_unary_predicate(pl->predicate);
	if (UnaryPredicateFamilies__testable(up) == FALSE) return FALSE;

}
#line 487 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
; break;
					case 2: return FALSE;
				}
				break;
			default: return FALSE;
		}
	}
	return TRUE;
}

#line 504 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
int Assert__test_at_compile_time(pcalc_prop *prop, inference_subject *about) {
	if (Assert__testable_at_compile_time(prop) == FALSE) return NOT_APPLICABLE;
	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, prop) {
		switch(pl->element) {
			case PREDICATE_ATOM:
				switch (pl->arity) {
					case 1: 
{
#line 520 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
	unary_predicate *up = RETRIEVE_POINTER_unary_predicate(pl->predicate);
	if (UnaryPredicateFamilies__test(up, about) == FALSE) return FALSE;

}
#line 511 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
; break;
				}
				break;
		}
	}
	return TRUE;
}

#line 528 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
parse_node *last_couldnt_assert_at = NULL;

#line 530 "inform7/knowledge-module/Chapter 1/Assert Propositions.w"
void Assert__issue_couldnt_problem(adjective *aph, int parity) {
	if (last_couldnt_assert_at != current_sentence) {
		wording W = Adjectives__get_nominative_singular(aph);
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_CantAssertAdjective));
		if (parity == FALSE) Problems__issue_problem_segment(
			"In the sentence %1, you ask me to arrange for something not to be "
			"'%2' at the start of play. This is only possible when an adjective "
			"talks about an either/or property, like 'open'/'closed' - if there "
			"are three or more possibilities then it's ambiguous. Even if there "
			"are only two possibilities, I can't always fix them just on your "
			"request - 'visible'/'invisible', for instance, is something I can "
			"test during play at any time, but not something I can arrange at "
			"the start.");
		else Problems__issue_problem_segment(
			"In the sentence %1, you ask me to arrange for something to be '%2' "
			"at the start of play. There are some adjectives ('open' or 'dark', "
			"for instance) which I can fix, but others are just too vague. For "
			"example, saying 'Peter is visible.' isn't allowed, because it "
			"doesn't tell me where Peter is. Like 'visible', being '%2' is "
			"something I can test during play at any time, but not something "
			"I can arrange at the start.");
		Problems__issue_problem_end();
		last_couldnt_assert_at = current_sentence;
	}
}

#line 50 "inform7/knowledge-module/Chapter 2/Instances.w"
instance *latest_instance = NULL;

#line 52 "inform7/knowledge-module/Chapter 2/Instances.w"
instance *Instances__latest(void) {
	return latest_instance;
}

#line 59 "inform7/knowledge-module/Chapter 2/Instances.w"
instance *Instances__new(wording W, kind *K) {
	PROTECTED_MODEL_PROCEDURE;
	
{
#line 82 "inform7/knowledge-module/Chapter 2/Instances.w"
	if (K == NULL) K = K_object;
	if ((K_abstract_object) && (Kinds__conforms_to(K, K_abstract_object)))
		K = K_abstract_object;
	else
		K = Kinds__weaken(K, K_object);

}
#line 61 "inform7/knowledge-module/Chapter 2/Instances.w"
;
	instance *I = CREATE(instance);
	
{
#line 89 "inform7/knowledge-module/Chapter 2/Instances.w"
	I->creating_sentence = current_sentence;
	I->where_kind_is_set = current_sentence;
	I->as_adjective = NULL;
	I->enumeration_index = 0;
	I->as_subject = InstanceSubjects__new(I, K);
	InstancesPreform__create_as_noun(I, K, W);
	Instances__set_kind(I, K);
	I->compilation_data = RTInstances__new_compilation_data(I);

}
#line 63 "inform7/knowledge-module/Chapter 2/Instances.w"
;
	
{
#line 112 "inform7/knowledge-module/Chapter 2/Instances.w"
	if (!(Kinds__Behaviour__is_object(K))) {
		if (Kinds__Behaviour__has_named_constant_values(K) == FALSE)
			internal_error("tried to make an instance value for impossible kind");
		I->enumeration_index = Kinds__Behaviour__new_enumerated_value(K);
		property *cp = Properties__property_with_same_name_as(K);
		if (cp) Instances__register_as_adjectival_constant(I, cp);
	}

}
#line 64 "inform7/knowledge-module/Chapter 2/Instances.w"
;

	LOGIF(OBJECT_CREATIONS, "Created instance: $O (kind %u) (inter %n)\n",
		I, K, RTInstances__value_iname(I));

	latest_instance = I;
	PluginCalls__new_named_instance_notify(I);
	if (Kinds__eq(K, K_grammatical_gender)) Instances__new_grammatical(I);

	Assertions__Assemblies__satisfies_generalisations(I->as_subject);
	return I;
}

#line 123 "inform7/knowledge-module/Chapter 2/Instances.w"
wording Instances__get_name(instance *I, int plural) {
	if ((I == NULL) || (I->as_noun == NULL)) return EMPTY_WORDING;
	return Nouns__nominative(I->as_noun, plural);
}

#line 128 "inform7/knowledge-module/Chapter 2/Instances.w"
wording Instances__get_name_in_play(instance *I, int plural) {
	if ((I == NULL) || (I->as_noun == NULL)) return EMPTY_WORDING;
	return Nouns__nominative_in_language(I->as_noun, plural,
		Projects__get_language_of_play(Task__project()));
}

#line 134 "inform7/knowledge-module/Chapter 2/Instances.w"
noun *Instances__get_noun(instance *I) {
	return I->as_noun;
}

#line 138 "inform7/knowledge-module/Chapter 2/Instances.w"
int Instances__get_numerical_value(instance *I) {
	return I->enumeration_index;
}

#line 142 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__write_name(OUTPUT_STREAM, instance *I) {
	wording W = Instances__get_name_in_play(I, FALSE);
	if (Wordings__nonempty(W)) {
		WRITE("%+W", W);
	} else {
		kind *K = Instances__to_kind(I);
		W = Kinds__Behaviour__get_name_in_play(K, FALSE,
			Projects__get_language_of_play(Task__project()));
		if (Wordings__nonempty(W)) WRITE("%+W", W);
		else WRITE("nameless");
	}
}

#line 158 "inform7/knowledge-module/Chapter 2/Instances.w"
inference_subject *Instances__as_subject(instance *I) {
	if (I == NULL) return NULL;
	return I->as_subject;
}

#line 163 "inform7/knowledge-module/Chapter 2/Instances.w"
adjective *Instances__as_adjective(instance *I) {
	if (I == NULL) return NULL;
	return I->as_adjective;
}

#line 168 "inform7/knowledge-module/Chapter 2/Instances.w"
parse_node *Instances__get_creating_sentence(instance *I) {
	if (I == NULL) return NULL;
	return I->creating_sentence;
}

#line 173 "inform7/knowledge-module/Chapter 2/Instances.w"
source_file *Instances__get_creating_file(instance *I) {
	if (I == NULL) return NULL;
	return Lexer__file_of_origin(
		Wordings__first_wn(Node__get_text(I->creating_sentence)));
}

#line 188 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__make_kind_coincident(kind *K, property *P) {
	Properties__mark_kind_as_having_same_name_as(K, P);
	Instances__update_adjectival_forms(P);
	if (Kinds__eq(K, K_grammatical_gender)) P_grammatical_gender = P;
}

#line 203 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__update_adjectival_forms(property *P) {
	if (Properties__is_either_or(P) == TRUE) return;
	kind *K = ValueProperties__kind(P);
	if (P == Properties__property_with_same_name_as(K)) {
		instance *I;
		LOOP_OVER_INSTANCES(I, K)
			Instances__register_as_adjectival_constant(I, P);
	}
}

#line 220 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__register_as_adjectival_constant(instance *I, property *P) {
	property_permission *pp;
	LOOP_OVER_PERMISSIONS_FOR_PROPERTY(pp, P) {
		inference_subject *infs = PropertyPermissions__get_subject(pp);
		InferenceSubjects__make_adj_const_domain(infs, I, P);
	}
}

#line 242 "inform7/knowledge-module/Chapter 2/Instances.w"
kind *Instances__to_kind(instance *I) {
	if (I == NULL) return NULL;
	inference_subject *inherits_from = InferenceSubjects__narrowest_broader_subject(I->as_subject);
	return KindSubjects__to_kind(inherits_from);
}

#line 248 "inform7/knowledge-module/Chapter 2/Instances.w"
int Instances__of_kind(instance *I, kind *match) {
	if ((I == NULL) || (match == NULL)) return FALSE;
	return Kinds__conforms_to(Instances__to_kind(I), match);
}

#line 259 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__set_kind(instance *I, kind *new) {
	PROTECTED_MODEL_PROCEDURE;
	if (I == NULL) {
		LOG("Tried to set kind to %u\n", new);
		internal_error("Tried to set the kind of a null object");
	}
	kind *existing = Instances__to_kind(I);
	int m = Kinds__compatible(existing, new);
	if (m == ALWAYS_MATCH) return;
	if (m == NEVER_MATCH) {
		LOG("Tried to set kind of $O (existing %u) to %u\n", I, existing, new);
		
{
#line 281 "inform7/knowledge-module/Chapter 2/Instances.w"
	if (current_sentence != I->where_kind_is_set) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_source(2, I->where_kind_is_set);
		Problems__quote_kind(3, new);
		Problems__quote_kind(4, existing);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_KindsIncompatible));
		Problems__issue_problem_segment(
			"You wrote %1, but that seems to contradict %2, as %3 and %4 "
			"are incompatible. (If %3 were a kind of %4 or vice versa "
			"there'd be no problem, but they aren't.)");
		Problems__issue_problem_end();
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_object(2, I);
		Problems__quote_kind(3, new);
		Problems__quote_kind(4, existing);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
		Problems__issue_problem_segment(
			"You wrote %1, which made me think the kind of %2 was %4, "
			"but for other reasons I now think it ought to be %3, and those "
			"are incompatible. (If %3 were a kind of %4 or vice versa "
			"there'd be no problem, but they aren't.)");
		Problems__issue_problem_end();
	}

}
#line 270 "inform7/knowledge-module/Chapter 2/Instances.w"
;
		return;
	}
	PluginCalls__set_kind_notify(I, new);
	InferenceSubjects__falls_within(I->as_subject, KindSubjects__from_kind(new));
	Assertions__Assemblies__satisfies_generalisations(I->as_subject);
	I->where_kind_is_set = current_sentence;
	LOGIF(KIND_CHANGES, "Setting kind of $O to %u\n", I, new);
}

#line 307 "inform7/knowledge-module/Chapter 2/Instances.w"
parse_node *Instances__get_kind_set_sentence(instance *I) {
	return I->where_kind_is_set;
}

#line 320 "inform7/knowledge-module/Chapter 2/Instances.w"
int Instances__count(kind *K) {
	int c = 0;
	instance *I;
	LOOP_OVER_INSTANCES(I, K) c++;
	return c;
}

#line 334 "inform7/knowledge-module/Chapter 2/Instances.w"
int no_ggs_recorded = 0;
instance *grammatical_genders[NO_GRAMMATICAL_GENDERS];

#line 337 "inform7/knowledge-module/Chapter 2/Instances.w"
instance *Instances__grammatical(int g) {
	if (no_ggs_recorded != NO_GRAMMATICAL_GENDERS) return NULL;
	return grammatical_genders[g-1];
}

#line 342 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__new_grammatical(instance *I) {
	if (no_ggs_recorded < NO_GRAMMATICAL_GENDERS)
		grammatical_genders[no_ggs_recorded++] = I;
}

#line 350 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__make_instances_from_Neptune(void) {
	kind_constructor *kc;
	LOOP_OVER(kc, kind_constructor) {
		linked_list *L = KindConstructors__instances(kc);
		kind_constructor_instance *kci;
		int current_val = 0;
		int highest_val = 0, highest_set = FALSE;
		
		LOOP_OVER_LINKED_LIST(kci, kind_constructor_instance, L) {
			if (kci->value_specified) {
				current_val = kci->value;
				if ((highest_set == FALSE) || (current_val > highest_val)) {
					highest_val = current_val; highest_set = TRUE;
				}
			}
		}
		
		LOOP_OVER_LINKED_LIST(kci, kind_constructor_instance, L) {
			wording W = Feeds__feed_text(kci->natural_language_name);
			kind *K = Kinds__base_construction(kc);
			pcalc_prop *prop = Propositions__Abstract__to_create_something(K, W);
			Assert__true(prop, CERTAIN_CE);
			instance *I = Instances__latest();
			if (kci->value_specified) {
				current_val = kci->value;
			} else {
				highest_val++;
				current_val = highest_val;
			}
			RTKindConstructors__set_explicit_runtime_instance_value(K, I, current_val);
			RTInstances__set_translation(I, kci->identifier);
			
		}
	}
}

#line 391 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__translates(wording W, parse_node *p2) {
	if (Preform__parse_nt_against_word_range(instance_of_non_object_NTM, W, NULL, NULL)) {
		instance *I = (instance *) most_recent_result_p;
		TEMPORARY_TEXT(N);
		WRITE_TO(N, "%N", Wordings__first_wn(Node__get_text(p2)));
		RTInstances__set_accessibility_name(I, N);
	} else {
		LOG("Tried %W\n", W);
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatesNonInstance),
			"this is not the name of an instance of a kind of value",
			"so cannot be translated.");
	}
}

#line 409 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__log(instance *I) {
	Instances__write(DL, I);
}

#line 413 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__write(OUTPUT_STREAM, instance *I) {
	if (I== NULL) { WRITE("<null instance>"); return; }
	if (Streams__I6_escapes_enabled(DL) == FALSE) WRITE("I%d", I->allocation_id);
	Nouns__write(OUT, I->as_noun);
	if (!(Kinds__Behaviour__is_object(Instances__to_kind(I)))) {
		WRITE("[");
		Kinds__Textual__write(OUT, Instances__to_kind(I));
		WRITE("]");
	}
}

#line 427 "inform7/knowledge-module/Chapter 2/Instances.w"
void Instances__writer(OUTPUT_STREAM, char *format_string, void *vI) {
	instance *I = (instance *) vI;
	if (I == NULL) WRITE("nothing");
	else switch (format_string[0]) {
		case 'I': 
		case '+': 
{
#line 446 "inform7/knowledge-module/Chapter 2/Instances.w"
	wording W = Instances__get_name(I, FALSE);
	if (Wordings__nonempty(W)) WRITE("%+W", W);
	else {
		WRITE("nameless ");
		kind *K = Instances__to_kind(I);
		W = Kinds__Behaviour__get_name(K, FALSE);
		if (Wordings__nonempty(W)) WRITE("%+W", W);
	}

}
#line 432 "inform7/knowledge-module/Chapter 2/Instances.w"
; break;
		case '-': 
{
#line 456 "inform7/knowledge-module/Chapter 2/Instances.w"
	wording W = Instances__get_name(I, FALSE);
	if (Wordings__nonempty(W)) WRITE("%W", W);
	else {
		WRITE("nameless ");
		kind *K = Instances__to_kind(I);
		W = Kinds__Behaviour__get_name(K, FALSE);
		if (Wordings__nonempty(W)) WRITE("%W", W);
	}

}
#line 433 "inform7/knowledge-module/Chapter 2/Instances.w"
; break;
		case '~': {
			inter_name *N = RTInstances__value_iname(I);
			if (Str__len(NounIdentifiers__identifier(I->as_noun)) > 0)
				WRITE("%S", NounIdentifiers__identifier(I->as_noun));
			else WRITE("%n", N);
			break;
		}
		default: internal_error("bad %I modifier");
	}
}

#line 21 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
adjective_meaning_family *enumerative_amf = NULL;

#line 23 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
void InstanceAdjectives__start(void) {
	enumerative_amf = AdjectiveMeanings__new_family(2);
	METHOD_ADD(enumerative_amf, ASSERT_ADJM_MTID, InstanceAdjectives__assert);
}

#line 28 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
int InstanceAdjectives__is_enumerative(adjective_meaning *am) {
	if ((am) && (am->family == enumerative_amf)) return TRUE;
	return FALSE;
}

#line 48 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
void InstanceAdjectives__make_adjectival(instance *I, property *P,
	kind *set, instance *singleton) {
	kind *D = NULL;
	
{
#line 58 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
	if (singleton) D = Instances__to_kind(singleton);
	else if (set) D = set;
	if (D == NULL) internal_error("No adjectival constant domain");

}
#line 51 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
;
	adjective_meaning *am = NULL;
	
{
#line 63 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
	wording NW = Instances__get_name(I, FALSE);
	adjective *adj = Adjectives__declare(NW, NULL);
	am = AdjectiveMeanings__new(enumerative_amf, STORE_POINTER_instance(I), NW);
	I->as_adjective = AdjectiveAmbiguity__add_meaning_to_adjective(am, adj);
	if (singleton) AdjectiveMeaningDomains__set_from_instance(am, singleton);
	else if (set) AdjectiveMeaningDomains__set_from_kind(am, set);

}
#line 53 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
;
	
{
#line 71 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
	i6_schema *sch = AdjectiveMeanings__make_schema(am, TEST_ATOM_TASK);
	Calculus__Schemas__modify(sch,
		"%k >> *1 . %n == %d",
			D, RTProperties__iname(P), I->enumeration_index);
	sch = AdjectiveMeanings__make_schema(am, NOW_ATOM_TRUE_TASK);
	Calculus__Schemas__modify(sch,
		"WriteGProperty(%k, *1, %n, %d)",
			D, RTProperties__iname(P), I->enumeration_index);

}
#line 54 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
;
}

#line 88 "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w"
int InstanceAdjectives__assert(adjective_meaning_family *f, adjective_meaning *am,
	inference_subject *infs_to_assert_on, int parity) {
	if (parity == FALSE) return FALSE;
	instance *I = RETRIEVE_POINTER_instance(am->family_specific_data);
	property *P = Properties__property_with_same_name_as(Instances__to_kind(I));
	if (P == NULL) internal_error("enumerative adjective on non-property");
	PropertyInferences__draw(infs_to_assert_on, P, Rvalues__from_instance(I));
	return TRUE;
}

#line 20 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
void InstancesPreform__create_as_noun(instance *I, kind *K, wording W) {
	int exact_parsing = TRUE, any_parsing = TRUE;
	unsigned int mc = NAMED_CONSTANT_MC;
	property *cp = Properties__property_with_same_name_as(K);
	if ((cp) && (ConditionsOfSubjects__of_what(cp))) any_parsing = FALSE;
	if (Kinds__Behaviour__is_object(K)) exact_parsing = FALSE;
	if ((CompilationSettings__using_exact_parsing_option()) ||
		((K_abstract_object) && (Kinds__conforms_to(K, K_abstract_object)))) {
		exact_parsing = TRUE; mc = EXACT_NOUN_MC;
	}
	if (any_parsing) {
		if (exact_parsing == FALSE) mc = NOUN_MC;
		I->as_noun =
			Nouns__new_proper_noun(W, NEUTER_GENDER, ADD_TO_LEXICON_NTOPT,
				mc, Rvalues__from_instance(I), Task__language_of_syntax());
	} else {
		I->as_noun = Nouns__new_proper_noun(W, NEUTER_GENDER, 0,
			mc, NULL, Task__language_of_syntax());
	}
	NameResolution__initialise(I->as_noun);
}

#line 42 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
int s_object_instance_NTMR(wording W, int *X, void **XP) {

#line 51 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
	parse_node *p = Lexicon__retrieve(NOUN_MC + EXACT_NOUN_MC, W);
	if (p) {
		noun_usage *nu = Nouns__disambiguate(p, FALSE);
		noun *nt = nu->noun_used;
		if (Nouns__is_proper(nt)) {
			instance *I = Rvalues__to_object_instance(
				RETRIEVE_POINTER_parse_node(Nouns__meaning(nt)));
			*XP = Rvalues__from_instance(I);;
			return TRUE;
		}
	}
	return FALSE;;
}

#line 65 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
int s_non_object_instance_NTMR(wording W, int *X, void **XP) {

#line 66 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
	W = Articles__remove_the(W);
	parse_node *p = Lexicon__retrieve(NAMED_CONSTANT_MC, W);
	if (p) {
		*XP = p;; return TRUE;
	}
	return FALSE;;
}

#line 74 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
int s_instance_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 75 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 76 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 78 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
int instance_of_object_NTMR(wording W, int *X, void **XP) {

#line 79 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
	W = Articles__remove_the(W);
	if (Preform__parse_nt_against_word_range(s_object_instance_NTM, W, NULL, NULL)) {
		*XP = Rvalues__to_instance(most_recent_result_p);;
		return TRUE;
	}
	return FALSE;;
}

#line 87 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
int instance_of_non_object_NTMR(wording W, int *X, void **XP) {

#line 88 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
	W = Articles__remove_the(W);
	if (Preform__parse_nt_against_word_range(s_non_object_instance_NTM, W, NULL, NULL)) {
		*XP = Rvalues__to_instance(most_recent_result_p);;
		return TRUE;
	}
	return FALSE;;
}

#line 96 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
int instance_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 97 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 98 "inform7/knowledge-module/Chapter 2/Preform for Instances.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 23 "inform7/knowledge-module/Chapter 2/Ordering Instances.w"
void OrderingInstances__begin(void) {
	int i, nc = NUMBER_CREATED(instance);
	if (next_instance_in_current_list == NULL) {
		next_instance_in_current_list = (instance **)
			(Memory__calloc(nc, sizeof(instance *), OBJECT_COMPILATION_MREASON));
	}
	for (i=0; i<nc; i++) next_instance_in_current_list[i] = NULL;
	first_instance_in_list = NULL;
	last_instance_in_list = NULL;
}

#line 34 "inform7/knowledge-module/Chapter 2/Ordering Instances.w"
void OrderingInstances__place_next(instance *I) {
	if (last_instance_in_list == NULL)
		first_instance_in_list = I;
	else
		next_instance_in_current_list[last_instance_in_list->allocation_id] = I;
	last_instance_in_list = I;
}

#line 45 "inform7/knowledge-module/Chapter 2/Ordering Instances.w"
void OrderingInstances__objects_in_definition_sequence(void) {
	OrderingInstances__begin();
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		OrderingInstances__place_next(I);
}

#line 68 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
nonlocal_variable *NonlocalVariables__new_global(wording W, kind *K) {
	PROTECTED_MODEL_PROCEDURE;
	nonlocal_variable *nlv = NonlocalVariables__new(W, K, NULL);
	if (Wordings__nonempty(nlv->name)) {
		Nouns__new_proper_noun(nlv->name, NEUTER_GENDER, ADD_TO_LEXICON_NTOPT,
			VARIABLE_MC, Lvalues__new_actual_NONLOCAL_VARIABLE(nlv),
			Task__language_of_syntax());
	}
	return nlv;
}

#line 83 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
nonlocal_variable *NonlocalVariables__parse_global(wording W) {
	W = Articles__remove_the(W);
	if (Preform__parse_nt_against_word_range(s_global_variable_NTM, W, NULL, NULL)) {
		parse_node *val = most_recent_result_p;
		return Node__get_constant_nonlocal_variable(val);
	}
	return NULL;
}

#line 95 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
nonlocal_variable *latest_nonlocal_variable = NULL;
nonlocal_variable *NonlocalVariables__get_latest(void) {
	return latest_nonlocal_variable;
}

#line 100 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
nonlocal_variable *NonlocalVariables__new(wording W, kind *K, shared_variable *shv) {
	if (K == NULL) internal_error("created variable without kind");
	if (Kinds__Behaviour__definite(K) == FALSE) {
		if (Kinds__get_construct(K) == CON_phrase)
			
{
#line 151 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
	LOG("W = %W, Domain = %u\n", W, K);
	Problems__quote_wording(1, W);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_IndefiniteVariable2));
	Problems__issue_problem_segment(
		"I am unable to create '%1', because the text was too vague about what "
		"its kind should be - I can see it's a phrase, but not what kind of phrase. "
		"(You may be able to fix this by declaring the kind directly first. For "
		"example, rather than 'The magic word is initially my deluxe phrase.', "
		"something like 'The magic word is a phrase nothing -> nothing variable. "
		"The magic word is initially my deluxe phrase.')");
	Problems__issue_problem_end();

}
#line 104 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"

		else
			
{
#line 131 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
	Problems__quote_wording(1, W);
	Problems__quote_kind(2, K);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_IndefiniteVariable));
	Problems__issue_problem_segment(
		"I am unable to create the variable '%1', because its kind (%2) is too "
		"vague. I need to know exactly what kind of value goes into each "
		"variable: for instance, it's not enough to say 'L is a list of values "
		"that varies', because I don't know what the entries have to be - 'L "
		"is a list of numbers that varies' would be better.");
	Problems__issue_problem_end();

}
#line 106 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
;
	}

	nonlocal_variable *nlv = CREATE(nonlocal_variable);
	latest_nonlocal_variable = nlv;
	nlv->var_documentation_symbol = DocReferences__position_of_symbol(&W);
	nlv->name = W;
	nlv->nlv_created_at = current_sentence;
	nlv->nlv_kind = K;
	nlv->alias_subject = NULL;
	nlv->constant_at_run_time = FALSE;
	nlv->var_is_allowed_to_be_zero = FALSE;
	nlv->scope = shv;
	nlv->substitution_marker = 0;
	nlv->as_subject = VariableSubjects__new(nlv);
	nlv->compilation_data = RTVariables__new_compilation_data();

	
{
#line 199 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
	if (Preform__parse_nt_against_word_range(notable_variables_NTM, W, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: temporary_global_VAR = nlv; break;
			case 1: Inter_nothing_VAR = nlv; break;
			case 2: command_prompt_VAR = nlv; break;
			case 3: parameter_object_VAR = nlv; break;
		}
	}

}
#line 123 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
;
	PluginCalls__new_variable_notify(nlv);
	LOGIF(VARIABLE_CREATIONS, "Created nonlocal variable: $Z\n", nlv);

	return nlv;
}

#line 185 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
nonlocal_variable *NonlocalVariables__nothing_pseudo_variable(void) {
	return Inter_nothing_VAR;
}
nonlocal_variable *NonlocalVariables__command_prompt_variable(void) {
	return command_prompt_VAR;
}
nonlocal_variable *NonlocalVariables__parameter_object_variable(void) {
	return parameter_object_VAR;
}
nonlocal_variable *NonlocalVariables__temporary_global_variable(void) {
	return temporary_global_VAR;
}

#line 198 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
int notable_variables_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 220 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
void NonlocalVariables__log(nonlocal_variable *nlv) {
	NonlocalVariables__write(DL, nlv);
}

#line 224 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
void NonlocalVariables__write(OUTPUT_STREAM, nonlocal_variable *nlv) {
	if (nlv == NULL) { WRITE("<null variable>"); return; }
	WRITE("'%W'(%s)", nlv->name, (nlv->constant_at_run_time)?"const":"var");
	Kinds__Textual__write(OUT, nlv->nlv_kind);
}

#line 234 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
void NonlocalVariables__translates(wording W, parse_node *p2) {
	nonlocal_variable *nlv = NonlocalVariables__parse_global(W);
	if ((nlv == NULL) || (nlv->scope)) {
		LOG("Tried %W\n", W);
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_NonQuantityTranslated),
			"this is not the name of a variable",
			"or at any rate not one global in scope.");
		return;
	}
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%N", Wordings__first_wn(Node__get_text(p2)));
	RTVariables__identifier_translates(nlv, name);
	DISCARD_TEXT(name)
	LOGIF(VARIABLE_CREATIONS,
		"Translated variable: $Z as %N\n", nlv,
			Wordings__first_wn(Node__get_text(p2)));
}

#line 257 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
inference_subject *NonlocalVariables__to_subject(nonlocal_variable *nlv) {
	return nlv->as_subject;
}

#line 264 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
int NonlocalVariables__is_global(nonlocal_variable *nlv) {
	if (nlv->scope) return FALSE;
	return TRUE;
}

#line 269 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
kind *NonlocalVariables__kind(nonlocal_variable *nlv) {
	if (nlv == NULL) return NULL;
	return nlv->nlv_kind;
}

#line 274 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
void NonlocalVariables__allow_to_be_zero(nonlocal_variable *nlv) {
	nlv->var_is_allowed_to_be_zero = TRUE;
}

#line 283 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
void NonlocalVariables__set_kind(nonlocal_variable *nlv, kind *K) {
	if (nlv == NULL) internal_error("set kind for null variable");
	nlv->nlv_kind = K;
}

#line 292 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
wording NonlocalVariables__initial_value_as_plain_text(nonlocal_variable *nlv) {
	inference *inf;
	inference_subject *infs = NonlocalVariables__to_subject(nlv);
	POSITIVE_KNOWLEDGE_LOOP(inf, infs, property_inf)
		if (PropertyInferences__get_property(inf) == P_variable_initial_value)
			return Node__get_text(
				PropertyInferences__set_value_kind(inf, K_text));
	return EMPTY_WORDING;
}

#line 306 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
void NonlocalVariables__make_constant(nonlocal_variable *nlv, int bib) {
	if (nlv == NULL) internal_error("no such var");
	nlv->constant_at_run_time = TRUE;
	nlv->var_is_bibliographic = bib;
	RTVariables__make_initialisable(nlv);
}

#line 313 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
int NonlocalVariables__is_constant(nonlocal_variable *nlv) {
	if (nlv == NULL) internal_error("no such var");
	return nlv->constant_at_run_time;
}

#line 318 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
int NonlocalVariables__must_be_constant(nonlocal_variable *nlv) {
	if (nlv->constant_at_run_time) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_CantChangeConstants),
			"this is a name for a value which never changes during the story",
			"so it can't be altered with 'now'.");
		return TRUE;
	}
	return FALSE;
}

#line 329 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
void NonlocalVariables__warn_about_change(nonlocal_variable *nlv) {
	if ((score_VAR) && (nlv == score_VAR)) {
		if ((global_compilation_settings.scoring_option_set == FALSE) ||
			(global_compilation_settings.scoring_option_set == NOT_APPLICABLE)) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_CantChangeScore),
				"this is a story with no scoring",
				"so it makes no sense to change the 'score' value. You can add "
				"scoring to the story by including the sentence 'Use scoring.', "
				"in which case this problem message will go away; or you can "
				"remove it with 'Use no scoring.' (Until 2011, the default was "
				"to have scoring, but now it's not to have scoring.)");
		}
	}
}

#line 351 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
int substitution_session_id = 0;
parse_node *NonlocalVariables__substitute_constants(parse_node *spec) {
	substitution_session_id++;
	while (TRUE) {
		nonlocal_variable *nlv = Lvalues__get_nonlocal_variable_if_any(spec);
		if ((nlv) && (nlv->constant_at_run_time)) {
			if (nlv->substitution_marker == substitution_session_id) {
				Problems__quote_source(1, nlv->nlv_created_at);
				Problems__quote_wording(2, nlv->name);
				Problems__quote_kind(3, nlv->nlv_kind);
				StandardProblems__handmade_problem(Task__syntax_tree(),
					_p_(PM_MeaningRecursive));
				Problems__issue_problem_segment(
					"The sentence %1 tells me that '%2', which should be %3 "
					"that varies, is to have an initial value which can't "
					"be worked out without going round in circles.");
				Problems__issue_problem_end();
				spec = Specifications__new_UNKNOWN(Node__get_text(spec));
				break;
			}
			nlv->substitution_marker = substitution_session_id;
			parse_node *sspec = VariableSubjects__get_initial_value(nlv);
			if (Node__is(sspec, UNKNOWN_NT) == FALSE) { spec = sspec; continue; }
		}
		break;
	}
	return spec;
}

#line 390 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
inference_subject *NonlocalVariables__get_alias(nonlocal_variable *nlv) {
	if (nlv) {
		parse_node *val = VariableSubjects__get_initial_value(nlv);
		inference_subject *vals = InferenceSubjects__from_specification(val);
		if (vals) return vals;
		return nlv->alias_subject;
	}
	return NULL;
}

#line 400 "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w"
void NonlocalVariables__set_alias(nonlocal_variable *nlv, inference_subject *infs) {
	nlv->alias_subject = infs;
}

#line 45 "inform7/knowledge-module/Chapter 3/Properties.w"
property *Properties__obtain(wording W, int valued) {
	parse_node *p = Lexicon__retrieve(PROPERTY_MC, W);
	property *prn;
	if (p == NULL) {
		prn = Properties__create(W, NULL, NULL, (valued)?FALSE:TRUE, NULL);
		if (valued) ValueProperties__make_setting_bp(prn, W);
	} else {
		prn = Rvalues__to_property(p);
		if ((valued) && (prn->either_or_data))
			internal_error("either/or property made into valued");
		if ((valued == FALSE) && (prn->either_or_data == NULL))
			internal_error("valued property made into either/or");
	}
	return prn;
}

#line 64 "inform7/knowledge-module/Chapter 3/Properties.w"
property *Properties__create(wording W, package_request *using_package,
	inter_name *using_iname, int eo, text_stream *translation) {
	W = Articles__remove_article(W);
	
{
#line 83 "inform7/knowledge-module/Chapter 3/Properties.w"
	int unfortunate = FALSE;
	if ((Preform__parse_nt_against_word_range(k_kind_NTM, W, NULL, NULL)) && (most_recent_result_p == K_value)) {
		unfortunate = TRUE;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
			"the single word 'value' cannot be used as the name of a property",
			"because it has a much broader meaning already. Inform uses the "
			"word 'value' to mean any number, time of day, name of something, "
			"etcetera: and because of that very broadness, Inform cannot decide "
			"what kind of value a simple 'value' might be. So 'A door has "
			"a value' is not allowed; but 'A door has a number called the "
			"room number' would be fine.");
	}
	if (Wordings__length(W) > MAX_WORDS_IN_ASSEMBLAGE-2) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_PropertyNameTooLong),
			"this is too long a name for a single property to have",
			"and would become unwieldy.");
		W = Wordings__truncate(W, MAX_WORDS_IN_ASSEMBLAGE-2);
	}
	if (Preform__parse_nt_against_word_range(unsuitable_name_NTM, W, NULL, NULL)) {
		unfortunate = TRUE;
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_PropertyNameUnsuitable));
		Problems__issue_problem_segment(
			"The sentence %1 seems to create a new property called '%2', but "
			"this is not a good name, and I think I must have misread what "
			"you wanted. Maybe the punctuation is wrong?");
		Problems__issue_problem_end();
	}
	if (unfortunate) W = Feeds__feed_text(TL_IS_6443);

}
#line 67 "inform7/knowledge-module/Chapter 3/Properties.w"
;
	
{
#line 121 "inform7/knowledge-module/Chapter 3/Properties.w"
	if (Preform__parse_nt_against_word_range(s_type_expression_or_value_NTM, W, NULL, NULL)) {
		int okay = FALSE;
		parse_node *spec = most_recent_result_p;
		if (Specifications__is_kind_like(spec)) okay = TRUE;
		if (Rvalues__is_CONSTANT_construction(spec, CON_table_column)) okay = TRUE;
		if (Rvalues__is_CONSTANT_construction(spec, CON_property)) okay = TRUE;
		if (Specifications__is_description(spec)) okay = TRUE;
		if (Node__is(spec, NONLOCAL_VARIABLE_NT)) okay = TRUE;
		if (okay == FALSE) {
			LOG("Existing meaning: $P", spec);
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, W);
			Problems__quote_kind_of(3, spec);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_PropertyNameClash));
			Problems__issue_problem_segment(
				"You wrote %1, but '%2' is not free to be the name of a fresh "
				"property: it already has a meaning (as %3).");
			Problems__issue_problem_end();
		}
	}

}
#line 68 "inform7/knowledge-module/Chapter 3/Properties.w"
;

	property *prn = CREATE(property);
	
{
#line 146 "inform7/knowledge-module/Chapter 3/Properties.w"
	prn->name = W;
	prn->has_of_in_the_name = Preform__parse_nt_against_word_range(name_looking_like_property_test_NTM, W, NULL, NULL);
	prn->where_created = current_sentence;
	prn->permissions = NEW_LINKED_LIST(property_permission);
	prn->Inter_level_only = FALSE;
	RTProperties__initialise_pcd(prn, using_package, using_iname, translation);
	if (eo) {
		prn->either_or_data = EitherOrProperties__new_eo_data(prn);
		prn->value_data = NULL;
	} else {
		prn->either_or_data = NULL;
		prn->value_data = ValueProperties__new_value_data(prn);
	}

}
#line 71 "inform7/knowledge-module/Chapter 3/Properties.w"
;
	
{
#line 161 "inform7/knowledge-module/Chapter 3/Properties.w"
	if (Preform__parse_nt_against_word_range(k_kind_NTM, W, NULL, NULL))
		ValueProperties__make_coincide_with_kind(prn, most_recent_result_p);

}
#line 72 "inform7/knowledge-module/Chapter 3/Properties.w"
;
	
{
#line 186 "inform7/knowledge-module/Chapter 3/Properties.w"
	if (Preform__parse_nt_against_word_range(notable_properties_NTM, W, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: P_description = prn;
				break;
			case 1: P_specification = prn;
				ValueProperties__set_kind(prn, K_text);
				RTProperties__do_not_compile(prn);
				RTProperties__dont_show_in_index(prn);
				PropertyPermissions__grant(model_world, P_specification, TRUE);
				break;
			case 2: P_indefinite_appearance_text = prn;
				ValueProperties__set_kind(prn, K_text);
				RTProperties__do_not_compile(prn);
				RTProperties__dont_show_in_index(prn);
				PropertyPermissions__grant(global_constants,
					P_indefinite_appearance_text, TRUE);
				break;
			case 3: P_variable_initial_value = prn;
				RTProperties__do_not_compile(prn);
				ValueProperties__set_kind(prn, K_value);
				RTProperties__dont_show_in_index(prn);
				PropertyPermissions__grant(global_variables, P_variable_initial_value, TRUE);
				break;
		}
	}
	PluginCalls__new_property_notify(prn);

}
#line 73 "inform7/knowledge-module/Chapter 3/Properties.w"
;

	if (Wordings__nonempty(W)) 
{
#line 222 "inform7/knowledge-module/Chapter 3/Properties.w"
	Nouns__new_proper_noun(W, NEUTER_GENDER, ADD_TO_LEXICON_NTOPT,
		PROPERTY_MC, Rvalues__from_property(prn), Task__language_of_syntax());
	word_assemblage wa =
		PreformUtilities__merge(property_name_construction_NTM, 0,
			WordAssemblages__from_wording(W));
	wording AW = WordAssemblages__to_wording(&wa);
	Nouns__new_proper_noun(AW, NEUTER_GENDER, ADD_TO_LEXICON_NTOPT,
		PROPERTY_MC, Rvalues__from_property(prn), Task__language_of_syntax());

}
#line 75 "inform7/knowledge-module/Chapter 3/Properties.w"

	else RTProperties__dont_show_in_index(prn);

	LOGIF(PROPERTY_CREATIONS, "Created property: $Y\n", prn);
	return prn;
}

#line 82 "inform7/knowledge-module/Chapter 3/Properties.w"
int notable_properties_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 92 "inform7/knowledge-module/Chapter 3/Properties.w"
int property_name_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 236 "inform7/knowledge-module/Chapter 3/Properties.w"
kind *Properties__to_kind(property *prn) {
	if (prn == NULL) internal_error("took kind of null property");
	return Kinds__unary_con(CON_property, Properties__kind_of_contents(prn));
}

#line 241 "inform7/knowledge-module/Chapter 3/Properties.w"
kind *Properties__kind_of_contents(property *prn) {
	if (prn == NULL) internal_error("took kind of null property");
	if (prn->either_or_data) return K_truth_state;
	return prn->value_data->property_value_kind;
}

#line 247 "inform7/knowledge-module/Chapter 3/Properties.w"
int property_name_NTMR(wording W, int *X, void **XP) {

#line 255 "inform7/knowledge-module/Chapter 3/Properties.w"
	W = Articles__remove_the(W);
	property *prn;
	LOOP_OVER(prn, property)
		if (Wordings__match(W, prn->name)) {
			*XP = prn;;
			return Wordings__first_wn(W) + Wordings__length(prn->name) - 1;
		}
	return FALSE;;
}

#line 265 "inform7/knowledge-module/Chapter 3/Properties.w"
int either_or_property_name_NTMR(wording W, int *X, void **XP) {

#line 269 "inform7/knowledge-module/Chapter 3/Properties.w"
	W = Articles__remove_the(W);
	property *prn;
	LOOP_OVER(prn, property)
		if (prn->either_or_data)
			if (Wordings__match(W, prn->name)) {
				*XP = prn;;
				return TRUE;
			}
	return FALSE;;
}

#line 280 "inform7/knowledge-module/Chapter 3/Properties.w"
int value_property_name_NTMR(wording W, int *X, void **XP) {

#line 281 "inform7/knowledge-module/Chapter 3/Properties.w"
	W = Articles__remove_the(W);
	property *prn;
	LOOP_OVER(prn, property)
		if (prn->either_or_data == NULL)
			if (Wordings__match(W, prn->name)) {
				*XP = prn;;
				return TRUE;
			}
	return FALSE;;
}

#line 292 "inform7/knowledge-module/Chapter 3/Properties.w"
int property_name_v_NTMR(wording W, int *X, void **XP) {

#line 297 "inform7/knowledge-module/Chapter 3/Properties.w"
	property *prn;
	LOOP_OVER(prn, property)
		if (Wordings__starts_with(W, prn->name)) {
			*XP = prn;;
			return Wordings__first_wn(W) + Wordings__length(prn->name) - 1;
		}
	return FALSE;;
}

#line 306 "inform7/knowledge-module/Chapter 3/Properties.w"
int name_looking_like_property_test_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 313 "inform7/knowledge-module/Chapter 3/Properties.w"
int ambiguous_property_name_NTMR(wording W, int *X, void **XP) {

#line 321 "inform7/knowledge-module/Chapter 3/Properties.w"
	property *prn;
	LOOP_OVER(prn, property)
		if (prn->has_of_in_the_name) {
			if (Wordings__starts_with(W, prn->name)) {
				*XP = prn;;
				return Wordings__first_wn(W) + Wordings__length(prn->name) - 1;
			}
		}
	return FALSE;;
}

#line 337 "inform7/knowledge-module/Chapter 3/Properties.w"
int Properties__match_longest(wording W) {
	int maxlen = -1;
	property *prn;
	LOOP_OVER(prn, property)
		if (Wordings__starts_with(W, prn->name))
			if (maxlen < Wordings__length(prn->name))
				maxlen = Wordings__length(prn->name);
	return maxlen;
}

#line 350 "inform7/knowledge-module/Chapter 3/Properties.w"
linked_list *Properties__get_permissions(property *prn) {
	return prn->permissions;
}

#line 354 "inform7/knowledge-module/Chapter 3/Properties.w"
wording Properties__get_name(property *prn) {
	if (prn == NULL) return EMPTY_WORDING;
	return prn->name;
}

#line 363 "inform7/knowledge-module/Chapter 3/Properties.w"
possession_marker *Properties__get_possession_marker(property *prn) {
	return &(prn->pom);
}

#line 371 "inform7/knowledge-module/Chapter 3/Properties.w"
int Properties__is_either_or(property *prn) {
	return (prn->either_or_data)?TRUE:FALSE;
}
int Properties__is_value_property(property *prn) {
	return (prn->value_data)?TRUE:FALSE;
}

#line 381 "inform7/knowledge-module/Chapter 3/Properties.w"
void Properties__log(property *prn) {
	Properties__log_basic_pname(prn);
	if ((Streams__I6_escapes_enabled(DL)) || (prn == NULL)) return;
	if (prn->either_or_data) {
		property *neg = EitherOrProperties__get_negation(prn);
		if (neg) { LOG("=~"); Properties__log_basic_pname(neg); }
	} else {
		LOG("=%u", ValueProperties__kind(prn));
	}
}

#line 392 "inform7/knowledge-module/Chapter 3/Properties.w"
void Properties__log_basic_pname(property *prn) {
	if (prn == NULL) { LOG("<null-property>"); return; }
	if (Wordings__nonempty(prn->name)) { LOG("'%W'", prn->name); }
	else if (prn->compilation_data.prop_iname) { LOG("%n", prn->compilation_data.prop_iname); }
	else { LOG("nameless"); }
}

#line 406 "inform7/knowledge-module/Chapter 3/Properties.w"
void Properties__translates(wording W, parse_node *p2) {
	property *prn = NULL;
	if (Preform__parse_nt_against_word_range(property_name_NTM, W, NULL, NULL)) prn = most_recent_result_p;
	inchar32_t *text = Lexer__word_text(Wordings__first_wn(Node__get_text(p2)));

	
{
#line 422 "inform7/knowledge-module/Chapter 3/Properties.w"
	if (prn == NULL)  {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_NonPropertyTranslated),
			"this property does not exist",
			"so cannot be translated.");
		return;
	}

}
#line 411 "inform7/knowledge-module/Chapter 3/Properties.w"
;
	
{
#line 431 "inform7/knowledge-module/Chapter 3/Properties.w"
	if ((RTProperties__has_been_translated(prn)) &&
		(Str__eq_wide_string(RTProperties__current_translation(prn), text) == FALSE)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatedTwice),
			"this property has already been translated",
			"so there must be some duplication somewhere.");
		return;
	}

}
#line 412 "inform7/knowledge-module/Chapter 3/Properties.w"
;

	Properties__set_translation(prn, text);
	LOGIF(PROPERTY_TRANSLATIONS, "Property <$Y> translates as <%w>\n", prn, text);

	if (prn->either_or_data)
		
{
#line 458 "inform7/knowledge-module/Chapter 3/Properties.w"
	property *neg = EitherOrProperties__get_negation(prn);
	if (neg) {
		RTProperties__store_in_negation(neg);
		LOGIF(PROPERTY_TRANSLATIONS, "Storing this way round: $Y\n", prn);
	}

}
#line 418 "inform7/knowledge-module/Chapter 3/Properties.w"
;
}

#line 468 "inform7/knowledge-module/Chapter 3/Properties.w"
void Properties__accessible_as(wording W, parse_node *p2) {
	property *prn = NULL;
	if (Preform__parse_nt_against_word_range(property_name_NTM, W, NULL, NULL)) prn = most_recent_result_p;
	
{
#line 422 "inform7/knowledge-module/Chapter 3/Properties.w"
	if (prn == NULL)  {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_NonPropertyTranslated),
			"this property does not exist",
			"so cannot be translated.");
		return;
	}

}
#line 471 "inform7/knowledge-module/Chapter 3/Properties.w"
;
	RTProperties__set_accessible(prn, Node__get_text(p2));
	LOGIF(PROPERTY_TRANSLATIONS, "Property <$Y> accessible as <%W>\n", prn, Node__get_text(p2));
}

#line 483 "inform7/knowledge-module/Chapter 3/Properties.w"
void Properties__compile_inferred_value(value_holster *VH, inference_subject *infs,
	property *prn) {
	if ((prn == NULL) || (RTProperties__can_be_compiled(prn) == FALSE)) return;
	while (infs) {
		if (Properties__compile_property_value_inner(VH, infs, prn)) return;
		infs = InferenceSubjects__narrowest_broader_subject(infs);
	}
	if (Properties__is_either_or(prn)) {
		if (Holsters__value_pair_allowed(VH))
			Holsters__holster_pair(VH, InterValuePairs__number(0));
	} else {
		current_sentence = NULL;
		if (RTProperties__compile_vp_default_value(VH, prn) == FALSE) {
			Problems__quote_wording(1, prn->name);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_PropertyUninitialisable));
			Problems__issue_problem_segment(
				"I am unable to put any value into the property '%1', because "
				"it seems to have a kind of value which has no actual values.");
			Problems__issue_problem_end();
		}
	}
}

#line 512 "inform7/knowledge-module/Chapter 3/Properties.w"
int Properties__compile_property_value_inner(value_holster *VH, inference_subject *infs,
	property *prn) {
	inference *inf;
	KNOWLEDGE_LOOP(inf, infs, property_inf) {
		if (Inferences__get_inference_type(inf) == property_inf) {
			current_sentence = Inferences__where_inferred(inf);
			int sense = (Inferences__get_certainty(inf) > 0)?TRUE:FALSE;
			property *inferred_property = PropertyInferences__get_property(inf);
			if (Properties__is_either_or(prn)) {
				if (inferred_property == prn) {
					if (Holsters__value_pair_allowed(VH))
						Holsters__holster_pair(VH, InterValuePairs__number((sense)?1:0));
					return TRUE;
				}
				if (inferred_property == EitherOrProperties__get_negation(prn)) {
					if (Holsters__value_pair_allowed(VH))
						Holsters__holster_pair(VH, InterValuePairs__number((sense)?0:1));
					return TRUE;
				}
			} else {
				if (inferred_property == prn) {
					if (sense) {
						parse_node *val = PropertyInferences__get_value(inf);
						if (val == NULL) internal_error("malformed property inference");
						CompileValues__constant_to_holster(VH, val,
							ValueProperties__kind(inferred_property));
						return TRUE;
					} else {
						internal_error("valued property with negative certainty");
					}
				}
			}
		}
	}
	return FALSE;
}

#line 561 "inform7/knowledge-module/Chapter 3/Properties.w"
int Properties__can_name_coincide_with_kind(kind *K) {
	if (K == NULL) return FALSE;
	return K->construct->can_coincide_with_property;
}

#line 566 "inform7/knowledge-module/Chapter 3/Properties.w"
property *Properties__property_with_same_name_as(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->coinciding_property;
}

#line 571 "inform7/knowledge-module/Chapter 3/Properties.w"
void Properties__mark_kind_as_having_same_name_as(kind *K, property *P) {
	if (K == NULL) return;
	K->construct->coinciding_property = P;
}

#line 582 "inform7/knowledge-module/Chapter 3/Properties.w"
void Properties__set_translation(property *prn, inchar32_t *t) {
	if (prn == NULL) internal_error("translation set for null property");
	if ((Properties__is_either_or(prn)) && (prn->compilation_data.store_in_negation)) {
		Properties__set_translation(EitherOrProperties__get_negation(prn), t);
		return;
	}
	TEMPORARY_TEXT(T)
	for (int i=0; ((t[i]) && (i<31)); i++) {
		if ((Characters__isalpha(t[i])) || (Characters__isdigit(t[i])) || (t[i] == '_'))
			PUT_TO(T, t[i]);
		else
			PUT_TO(T, '_');
	}
	RTProperties__set_translation_and_make_available(prn, T);
	DISCARD_TEXT(T)
}

#line 599 "inform7/knowledge-module/Chapter 3/Properties.w"
void Properties__set_translation_from_text(property *prn, text_stream *t) {
	if (prn == NULL) internal_error("translation set for null property");
	if ((Properties__is_either_or(prn)) && (prn->compilation_data.store_in_negation)) {
		Properties__set_translation_from_text(EitherOrProperties__get_negation(prn), t);
		return;
	}
	RTProperties__iname(prn);
	TEMPORARY_TEXT(T)
	LOOP_THROUGH_TEXT(pos, t) {
		inchar32_t c = Str__get(pos);
		if ((Characters__isalpha(c)) || (Characters__isdigit(c)) || (c == '_'))
			PUT_TO(T, c);
		else
			PUT_TO(T, '_');
	}
	Str__truncate(T, 31);
	RTProperties__set_translation(prn, T);
	DISCARD_TEXT(T)
}

#line 39 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
either_or_property_data *EitherOrProperties__new_eo_data(property *prn) {
	either_or_property_data *eod = CREATE(either_or_property_data);
	eod->negation = NULL;
	eod->is_default = FALSE;
	eod->where_negated = NULL;
	eod->as_adjective = NULL;
	#ifdef IF_MODULE
	eod->eo_parsing_grammar = NULL;
	#endif
	return eod;
}

#line 56 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
property *EitherOrProperties__obtain(wording W, inference_subject *subj) {
	if (Preform__parse_nt_against_word_range(k_kind_NTM, W, NULL, NULL)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_KindAdjectiveClash),
			"this tries to create a new either/or adjective with the same name "
			"as an existing kind",
			"which isn't allowed. For example, 'A hopper can be a container.' is "
			"not allowed because something either is, or is not, a 'container', "
			"and that can never change during play. 'Container' is a kind, and "
			"those are fixed. 'A hopper is a container' would be allowed, because "
			"that makes a definite statement.");
		return NULL;
	}
	property *prn = Properties__obtain(W, FALSE);
	kind *K = KindSubjects__to_kind(subj);
	EitherOrPropertyAdjectives__create_for_property(prn, W, K);
	return prn;
}

#line 85 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
property *EitherOrProperties__new_nameless(text_stream *identifier_text) {
	package_request *R = Hierarchy__completion_package(PROPERTIES_HAP);
	property *prn = Properties__create(EMPTY_WORDING, R, NULL, TRUE, identifier_text);
	RTProperties__dont_show_in_index(prn);
	EitherOrPropertyAdjectives__create_for_property(prn, EMPTY_WORDING, K_object);
	prn->Inter_level_only = TRUE;
	return prn;
}

#line 100 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
void EitherOrProperties__make_pair(property *prn, property *neg) {
	if ((prn == NULL) || (prn->either_or_data == NULL)) internal_error("non-EO property");
	if ((neg == NULL) || (neg->either_or_data == NULL)) internal_error("non-EO property");
	if ((EitherOrProperties__get_negation(prn)) ||
		(EitherOrProperties__get_negation(neg))) {
		if ((EitherOrProperties__get_negation(prn) != neg) ||
			(EitherOrProperties__get_negation(neg) != prn)) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_property(2, prn);
			Problems__quote_property(3, neg);
			if (EitherOrProperties__get_negation(prn)) {
				Problems__quote_property(4, prn);
				Problems__quote_property(5, EitherOrProperties__get_negation(prn));
			} else {
				Problems__quote_property(4, neg);
				Problems__quote_property(5, EitherOrProperties__get_negation(neg));
			}
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_BrokenNegationPair));
			Problems__issue_problem_segment(
				"In %1, you proposed to set up the properties '%2' and '%3' as "
				"opposites of each other. But I can't allow that, because '%4' "
				"already has an opposite in another context ('%5').");
			Problems__issue_problem_end();
			return;
		}
		if (prn->either_or_data->is_default) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_property(2, prn);
			Problems__quote_property(3, neg);
			Problems__quote_source(4, prn->either_or_data->where_negated);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_TransposedNegationPair));
			Problems__issue_problem_segment(
				"In %1, you proposed to set up the properties '%2' and '%3' as "
				"opposites of each other. But I can't allow that, because they "
				"are already set up as opposites, but the other way around. "
				"(This matters because it affects whether things not explicitly "
				"said to be either should be %2 or %3. Here you imply %3 is the "
				"default, but in the previous declaration %4, %2 was.) Putting these "
				"two property names the other way around should fix it.");
			Problems__issue_problem_end();
			return;
		}
		return;
	}

	prn->either_or_data->negation = neg;
	neg->either_or_data->negation = prn;
	prn->either_or_data->is_default = FALSE;
	neg->either_or_data->is_default = TRUE;
	prn->either_or_data->where_negated = current_sentence;
	neg->either_or_data->where_negated = current_sentence;
	RTProperties__store_in_negation(neg);
}

#line 156 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
void EitherOrProperties__vet_use_as_non_default_property(property *prn) {
	if ((prn == NULL) || (prn->either_or_data == NULL)) return;
	if (prn->either_or_data->is_default) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_property(2, prn);
		Problems__quote_property(3, EitherOrProperties__get_negation(prn));
		Problems__quote_source(4, prn->either_or_data->where_negated);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_TransposedNegationPair2));
		Problems__issue_problem_segment(
			"In %1, you proposed to set up the property '%2' as something which "
			"is sometimes held and sometimes not, but by default is not. However, "
			"that clashes with the existing declaration %4, which establishes "
			"that %2 is the opposite of %3, and is held by default. (The "
			"simplest way to fix this is just to change '%2' to '%3' in your "
			"sentence here.)");
		Problems__issue_problem_end();
		return;
	}
}

#line 178 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
property *EitherOrProperties__get_negation(property *prn) {
	if ((prn == NULL) || (prn->either_or_data == NULL)) return NULL;
	return prn->either_or_data->negation;
}

#if defined(IF_MODULE)
#line 187 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
command_grammar *EitherOrProperties__get_parsing_grammar(property *prn) {
	if ((prn == NULL) || (prn->either_or_data == NULL)) return NULL;
	return prn->either_or_data->eo_parsing_grammar;
}
#endif

#if defined(IF_MODULE)
#line 192 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
void EitherOrProperties__set_parsing_grammar(property *prn, command_grammar *cg) {
	if ((prn == NULL) || (prn->either_or_data == NULL)) internal_error("non-EO property");
	prn->either_or_data->eo_parsing_grammar = cg;
}
#endif

#line 198 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
adjective *EitherOrProperties__as_adjective(property *prn) {
	if ((prn == NULL) || (prn->either_or_data == NULL)) internal_error("non-EO property");
	return prn->either_or_data->as_adjective;
}

#line 206 "inform7/knowledge-module/Chapter 3/Either-Or Properties.w"
void EitherOrProperties__assert(property *prn,
	inference_subject *owner, int parity, int certainty) {
	pcalc_prop *prop = AdjectivalPredicates__new_atom_on_x(
		EitherOrProperties__as_adjective(prn), (parity)?FALSE:TRUE);
	Assert__true_about(prop, owner, certainty);
}

#line 10 "inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w"
adjective_meaning_family *either_or_property_amf = NULL;

#line 12 "inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w"
void EitherOrPropertyAdjectives__start(void) {
	either_or_property_amf = AdjectiveMeanings__new_family(1);
	METHOD_ADD(either_or_property_amf, ASSERT_ADJM_MTID,
		EitherOrPropertyAdjectives__assert);
	METHOD_ADD(either_or_property_amf, PREPARE_SCHEMAS_ADJM_MTID,
		EitherOrPropertyAdjectives__prepare_schemas);
	METHOD_ADD(either_or_property_amf, INDEX_ADJM_MTID,
		EitherOrPropertyAdjectives__index);
}

#line 22 "inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w"
int EitherOrPropertyAdjectives__is(adjective_meaning *am) {
	if ((am) && (am->family == either_or_property_amf)) return TRUE;
	return FALSE;
}

#line 35 "inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w"
void EitherOrPropertyAdjectives__create_for_property(property *prn, wording W, kind *K) {
	if ((prn == NULL) || (prn->either_or_data == NULL)) internal_error("not either-or");
	adjective *adj = EitherOrProperties__as_adjective(prn);
	if (adj) {
		if (AdjectiveAmbiguity__can_be_applied_to(adj, K)) return;
	} else {
		adj = Adjectives__declare(W, NULL);
		prn->either_or_data->as_adjective = adj;
	}
	adjective_meaning *am =
		AdjectiveMeanings__new(either_or_property_amf, STORE_POINTER_property(prn), W);
	AdjectiveAmbiguity__add_meaning_to_adjective(am, adj);
	AdjectiveMeaningDomains__set_from_kind(am, K);
}

#line 53 "inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w"
int EitherOrPropertyAdjectives__assert(adjective_meaning_family *f,
	adjective_meaning *am, inference_subject *infs_to_assert_on, int parity) {
	property *prn = RETRIEVE_POINTER_property(am->family_specific_data);
	if (parity == FALSE) PropertyInferences__draw_negated(infs_to_assert_on, prn, NULL);
	else PropertyInferences__draw(infs_to_assert_on, prn, NULL);
	return TRUE;
}

#line 61 "inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w"
void EitherOrPropertyAdjectives__prepare_schemas(adjective_meaning_family *family,
	adjective_meaning *am, int T) {
	property *prn = RETRIEVE_POINTER_property(am->family_specific_data);
	if (am->schemas_prepared == FALSE)
		RTProperties__write_either_or_schemas(am, prn, T);
}

#line 68 "inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w"
int EitherOrPropertyAdjectives__index(adjective_meaning_family *f, text_stream *OUT,
	adjective_meaning *am) {
	property *prn = RETRIEVE_POINTER_property(am->family_specific_data);
	RTInferences__index_either_or(OUT, prn);
	return TRUE;
}

#line 18 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
value_property_data *ValueProperties__new_value_data(property *prn) {
	value_property_data *vod = CREATE(value_property_data);
	vod->property_value_kind = NULL;
	vod->setting_bp = NULL;
	vod->name_coincides_with_kind = FALSE;
	vod->as_condition_of_subject = NULL;
	vod->relation_whose_state_this_stores = NULL;
	return vod;
}

#line 34 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
property *ValueProperties__obtain(wording W) {
	return Properties__obtain(W, TRUE);
}

#line 43 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
property *ValueProperties__obtain_within_kind(wording W, kind *K) {
	property *prn = NULL;
	if (K == NULL) K = K_object;
	K = Kinds__weaken(K, K_object);
	if (Preform__parse_nt_against_word_range(property_name_NTM, W, NULL, NULL)) {
		prn = most_recent_result_p;
		if (prn->value_data == NULL) 
{
#line 68 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_BadKOVForRelationProperty),
		"that property already exists and contains a kind of value incompatible "
		"with what we need here",
		"so you will need to give it a different name.");
	return NULL;

}
#line 49 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
;
		kind *existing_kind = prn->value_data->property_value_kind;
		switch(Kinds__compatible(K, existing_kind)) {
			case SOMETIMES_MATCH:
				if (Kinds__compatible(existing_kind, K) != ALWAYS_MATCH)
					
{
#line 68 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_BadKOVForRelationProperty),
		"that property already exists and contains a kind of value incompatible "
		"with what we need here",
		"so you will need to give it a different name.");
	return NULL;

}
#line 54 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
;
				prn->value_data->property_value_kind = K; 
				break;
			case NEVER_MATCH:
				
{
#line 68 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_BadKOVForRelationProperty),
		"that property already exists and contains a kind of value incompatible "
		"with what we need here",
		"so you will need to give it a different name.");
	return NULL;

}
#line 58 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
;
		}
	} else {
		prn = Properties__obtain(W, TRUE);
		prn->value_data->property_value_kind = K;
	}
	return prn;
}

#line 89 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
property *ValueProperties__new_nameless(text_stream *Inter_identifier, kind *K) {
	if (K == NULL) internal_error("new nameless property without kind");
	property *prn = Properties__create(EMPTY_WORDING,
		Hierarchy__completion_package(PROPERTIES_HAP), NULL, FALSE, Inter_identifier);
	RTProperties__dont_show_in_index(prn);
	
{
#line 108 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
	RTProperties__dont_show_in_index(prn);
	prn->value_data->property_value_kind = K;
	prn->value_data->setting_bp =
		SettingPropertyRelations__make_set_nameless_property_BP(prn);
	prn->Inter_level_only = TRUE;

}
#line 94 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
;
	return prn;
}

#line 98 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
property *ValueProperties__new_nameless_using(kind *K, package_request *R,
	inter_name *using) {
	if (K == NULL) internal_error("new nameless property without kind");
	package_request *PR = Hierarchy__package_within(KIND_PROPERTIES_HAP, R);
	property *prn = Properties__create(EMPTY_WORDING, PR, using, FALSE, InterNames__to_text(using));
	
{
#line 108 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
	RTProperties__dont_show_in_index(prn);
	prn->value_data->property_value_kind = K;
	prn->value_data->setting_bp =
		SettingPropertyRelations__make_set_nameless_property_BP(prn);
	prn->Inter_level_only = TRUE;

}
#line 103 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
;
	return prn;
}

#line 120 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
void ValueProperties__make_setting_bp(property *prn, wording W) {
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	binary_predicate *bp = SettingPropertyRelations__find_set_property_BP(W);
	if (bp == NULL) bp = SettingPropertyRelations__make_set_property_BP(W);
	SettingPropertyRelations__fix_property_bp(bp);
	SettingPropertyRelations__fix_property_bp(BinaryPredicates__get_reversal(bp));
	prn->value_data->setting_bp = bp;
}

#line 129 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
binary_predicate *ValueProperties__get_setting_bp(property *prn) {
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	return prn->value_data->setting_bp;
}

#line 138 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
kind *ValueProperties__kind(property *prn) {
	if ((prn == NULL) || (prn->either_or_data)) return NULL; 
	return prn->value_data->property_value_kind;
}

#line 143 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
void ValueProperties__set_kind(property *prn, kind *K) {
	if (K == NULL) internal_error("tried to set null kind");
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	if ((Kinds__Behaviour__definite(K) == FALSE) && (RTProperties__can_be_compiled(prn))) {
		Problems__quote_wording(1, prn->name);
		Problems__quote_kind(2, K);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_PropertyIndefinite));
		if (current_sentence) {
			Problems__quote_source(3, current_sentence);
			Problems__issue_problem_segment(
				"In the sentence %3, I am unable to create the property '%1', because "
				"it has too vague a kind ('%2'). I need to know exactly what kind of "
				"value goes into each property: for instance, it's not enough to say "
				"'A door has a list of values called the access list', because I don't "
				"know what the entries in this list would have to be - 'A door has a "
				"list of people called the access list' would be better.");
		} else {
			Problems__issue_problem_segment(
				"I am unable to create the property '%1', because it has too vague "
				"a kind ('%2'). I need to know exactly what kind of value goes into each "
				"property: for instance, it's not enough to say 'A door has a list of "
				"values called the access list', because I don't know what the entries "
				"in this list would have to be - 'A door has a list of people called the "
				"access list' would be better.");
		}
		Problems__issue_problem_end();
	}
	prn->value_data->property_value_kind = K;
}

#line 181 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
void ValueProperties__make_coincide_with_kind(property *prn, kind *K) {
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	ValueProperties__set_kind(prn, K);
	if (Kinds__eq(K, K_grammatical_gender)) P_grammatical_gender = prn;
	prn->value_data->name_coincides_with_kind = TRUE;
	if (Properties__can_name_coincide_with_kind(K))
		Instances__make_kind_coincident(K, prn);
}

#line 190 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
int ValueProperties__coincides_with_kind(property *prn) {
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	return prn->value_data->name_coincides_with_kind;
}

#line 199 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
void ValueProperties__set_stored_relation(property *prn, binary_predicate *bp) {
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	prn->value_data->relation_whose_state_this_stores = bp;
}

#line 204 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
binary_predicate *ValueProperties__get_stored_relation(property *prn) {
	if ((prn == NULL) || (prn->either_or_data)) internal_error("non-value property");
	return prn->value_data->relation_whose_state_this_stores;
}

#line 212 "inform7/knowledge-module/Chapter 3/Valued Properties.w"
void ValueProperties__assert(property *prn, inference_subject *owner,
	parse_node *val, int certainty) {
	pcalc_prop *prop = Propositions__Abstract__to_set_property(prn, val);
	Assert__true_about(prop, owner, certainty);
}

#line 17 "inform7/knowledge-module/Chapter 3/The Provision Relation.w"
bp_family *provision_bp_family = NULL;

#line 19 "inform7/knowledge-module/Chapter 3/The Provision Relation.w"
void ProvisionRelation__start(void) {
	provision_bp_family = BinaryPredicateFamilies__new();
	METHOD_ADD(provision_bp_family, STOCK_BPF_MTID, ProvisionRelation__stock);
	METHOD_ADD(provision_bp_family, TYPECHECK_BPF_MTID, ProvisionRelation__typecheck);
	METHOD_ADD(provision_bp_family, ASSERT_BPF_MTID, ProvisionRelation__assert);
	METHOD_ADD(provision_bp_family, SCHEMA_BPF_MTID, ProvisionRelation__schema);
	METHOD_ADD(provision_bp_family, DESCRIBE_FOR_INDEX_BPF_MTID,
		ProvisionRelation__describe_for_index);
}

#line 34 "inform7/knowledge-module/Chapter 3/The Provision Relation.w"
void ProvisionRelation__stock(bp_family *self, int n) {
	if (n == 1) {
		R_provision =
			BinaryPredicates__make_pair(provision_bp_family,
				BPTerms__new(NULL), BPTerms__new(NULL),
				TL_IS_6444, NULL, NULL, NULL,
				PreformUtilities__wording(relation_names_NTM, PROVISION_RELATION_NAME));
		BinaryPredicates__set_index_details(R_provision, "value", "property");
	}
}

#line 57 "inform7/knowledge-module/Chapter 3/The Provision Relation.w"
int ProvisionRelation__typecheck(bp_family *self, binary_predicate *bp,
	pcalc_term *terms, kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {
	if (Kinds__get_construct(kinds_of_terms[1]) == CON_property) return ALWAYS_MATCH;
	if ((terms[1].variable >= 0) && (Kinds__eq(kinds_of_terms[1], K_object))) {
		Problems__quote_kind(4, kinds_of_terms[1]);
		StandardProblems__tcp_problem(_p_(PM_BadProvidesEO), tck,
			"that asks whether something provides something, and in Inform 'to provide' "
			"means that an object (or value) has a property attached - for instance, "
			"containers provide the property 'carrying capacity'. But it has to be "
			"a property with a value, not an either-or property like 'open' or 'lighted'. "
			"This doesn't seem to be a property with a value.");
	} else {
		Problems__quote_kind(4, kinds_of_terms[1]);
		StandardProblems__tcp_problem(_p_(PM_BadProvides), tck,
			"that asks whether something provides something, and in Inform 'to provide' "
			"means that an object (or value) has a property attached - for instance, "
			"containers provide the property 'carrying capacity'. But it has to be "
			"a property with a value. Here, what comes after 'provides' is %4 "
			"rather than the name of a property with a value.");
	}
	return NEVER_MATCH;
}

#line 87 "inform7/knowledge-module/Chapter 3/The Provision Relation.w"
int ProvisionRelation__assert(bp_family *self, binary_predicate *bp,
		inference_subject *infs0, parse_node *spec0,
		inference_subject *infs1, parse_node *spec1) {
	property *prn = Rvalues__to_property(spec1);
	if ((infs0) && (prn)) {
		PropertyPermissions__grant(infs0, prn, TRUE);
		Instances__update_adjectival_forms(prn);
		return TRUE;
	}
	return FALSE;
}

#line 104 "inform7/knowledge-module/Chapter 3/The Provision Relation.w"
int ProvisionRelation__schema(bp_family *self, int task, binary_predicate *bp,
	annotated_i6_schema *asch) {
	if (task == TEST_ATOM_TASK) return RTProperties__test_provision_schema(asch);
	return FALSE;
}

#line 114 "inform7/knowledge-module/Chapter 3/The Provision Relation.w"
void ProvisionRelation__describe_for_index(bp_family *self, OUTPUT_STREAM,
	binary_predicate *bp) {
	WRITE("provision");
}

#line 9 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
bp_family *same_property_bp_family = NULL;

#line 11 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
void SameAsRelations__start(void) {
	same_property_bp_family = BinaryPredicateFamilies__new();
	METHOD_ADD(same_property_bp_family, STOCK_BPF_MTID, SameAsRelations__stock);
	METHOD_ADD(same_property_bp_family, TYPECHECK_BPF_MTID, SameAsRelations__typecheck);
}

#line 33 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
void SameAsRelations__stock(bp_family *self, int n) {
	if (n == 2) {
		property *prn;
		LOOP_OVER(prn, property) {
			if ((Properties__is_value_property(prn)) &&
				(Wordings__nonempty(prn->name))) {
				vocabulary_entry *rel_name;
				inter_name *i6_pname = RTProperties__iname(prn);
				
{
#line 106 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
	TEMPORARY_TEXT(i7_name)
	WRITE_TO(i7_name, "same-%<W-as", prn->name);
	LOOP_THROUGH_TEXT(pos, i7_name)
		if (Str__get(pos) == ' ') Str__put(pos, '-');
	wording I7W = Feeds__feed_text_expanding_strings(i7_name);
	rel_name = Lexer__word(Wordings__first_wn(I7W));
	DISCARD_TEXT(i7_name)

}
#line 41 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
;

				TEMPORARY_TEXT(relname)
				WRITE_TO(relname, "%V", rel_name);
				binary_predicate *bp =
					BinaryPredicates__make_pair(same_property_bp_family,
						BPTerms__new(NULL), BPTerms__new(NULL),
						relname, NULL,
						Calculus__Schemas__new("*1.%n = *2.%n", i6_pname, i6_pname),
						Calculus__Schemas__new("*1.%n == *2.%n", i6_pname, i6_pname),
						WordAssemblages__lit_1(rel_name));
				DISCARD_TEXT(relname)
				bp->family_specific = STORE_POINTER_property(prn);
				SameAsRelations__register_same_property_as(bp,
					Properties__get_name(prn));
			}
		}
	}
}

#line 64 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
property *SameAsRelations__bp_get_same_as_property(binary_predicate *bp) {
	if (bp->relation_family != same_property_bp_family) return NULL;
	if (bp->right_way_round == FALSE) return NULL;
	return RETRIEVE_POINTER_property(bp->family_specific);
}

#line 70 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
int same_property_as_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 78 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
void SameAsRelations__register_same_property_as(binary_predicate *root,
	wording W) {
	if (Wordings__empty(W)) return;
	verb_meaning vm = VerbMeanings__regular(root);
	preposition *prep =
		Prepositions__make(
			PreformUtilities__merge(same_property_as_construction_NTM, 0,
				WordAssemblages__from_wording(W)), FALSE, current_sentence);
	Verbs__add_form(copular_verb, prep, NULL, vm, SVO_FS_BIT);
}

#line 118 "inform7/knowledge-module/Chapter 3/Same Property Relation.w"
int SameAsRelations__typecheck(bp_family *self, binary_predicate *bp,
		pcalc_term *terms, kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {
	return DECLINE_TO_MATCH;
}

#line 9 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
bp_family *property_setting_bp_family = NULL;

#line 11 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
void SettingPropertyRelations__start(void) {
	property_setting_bp_family = BinaryPredicateFamilies__new();
	METHOD_ADD(property_setting_bp_family, STOCK_BPF_MTID,
		SettingPropertyRelations__stock);
	METHOD_ADD(property_setting_bp_family, TYPECHECK_BPF_MTID,
		SettingPropertyRelations__typecheck);
	METHOD_ADD(property_setting_bp_family, ASSERT_BPF_MTID,
		SettingPropertyRelations__assert);
	METHOD_ADD(property_setting_bp_family, SCHEMA_BPF_MTID,
		SettingPropertyRelations__schema);
}

#line 23 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
int SettingPropertyRelations__bp_sets_a_property(binary_predicate *bp) {
	if (bp->relation_family == property_setting_bp_family) return TRUE;
	return FALSE;
}

#line 33 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
void SettingPropertyRelations__stock(bp_family *self, int n) {
	if (n == 2) {
		binary_predicate *bp;
		LOOP_OVER(bp, binary_predicate)
			if (bp->relation_family == property_setting_bp_family) {
				property_setting_bp_data *PSD =
					RETRIEVE_POINTER_property_setting_bp_data(bp->family_specific);
				if (Wordings__nonempty(PSD->property_pending_text))
					SettingPropertyRelations__fix_property_bp(bp);
			}
	}
}

#line 59 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
binary_predicate *SettingPropertyRelations__make_set_property_BP(wording W) {
	binary_predicate *bp = BinaryPredicates__make_pair(property_setting_bp_family,
		BPTerms__new(KindSubjects__from_kind(K_object)),
		BPTerms__new(NULL),
		TL_IS_6445, NULL, NULL, NULL, WordAssemblages__lit_0());
	property_setting_bp_data *PSD = CREATE(property_setting_bp_data);
	PSD->property_pending_text = W;
	bp->family_specific = STORE_POINTER_property_setting_bp_data(PSD);
	bp->reversal->family_specific = STORE_POINTER_property_setting_bp_data(PSD);
	return bp;
}

#line 76 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
binary_predicate *SettingPropertyRelations__find_set_property_BP(wording W) {
	binary_predicate *bp;
	LOOP_OVER(bp, binary_predicate)
		if (bp->relation_family == property_setting_bp_family)
			if (bp->right_way_round) {
				property_setting_bp_data *PSD =
					RETRIEVE_POINTER_property_setting_bp_data(bp->family_specific);
				if (Wordings__match(W, PSD->property_pending_text))
					return bp;
			}
	return NULL;
}

#line 93 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
void SettingPropertyRelations__fix_property_bp(binary_predicate *bp) {
	if (bp->relation_family == property_setting_bp_family) {
		property_setting_bp_data *PSD =
			RETRIEVE_POINTER_property_setting_bp_data(bp->family_specific);
		wording W = PSD->property_pending_text;
		if (Wordings__nonempty(W)) {
			PSD->property_pending_text = EMPTY_WORDING;
			current_sentence = bp->bp_created_at;
			Preform__parse_nt_against_word_range(relation_property_name_NTM, W, NULL, NULL);
			if (most_recent_result == FALSE) return; 
			property *prn = most_recent_result_p;
			PSD->set_property = prn;
			if (bp->right_way_round)
				SettingPropertyRelations__set_property_BP_schemas(bp, prn);
			else
				SettingPropertyRelations__set_property_BP_schemas(bp->reversal, prn);
		}
	}
}

#line 113 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
int relation_property_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 121 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
		case 0: 
{
#line 126 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_RelationWithEitherOrProperty),
		"verbs can only set properties with values",
		"not either/or properties like this one.");
	*X = FALSE;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 122 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
		case 1: *X = TRUE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 123 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
		case 2: 
{
#line 133 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_RelationWithBadProperty),
		"that doesn't seem to be a property",
		"perhaps because you haven't defined it yet?");
	*X = FALSE;;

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

#line 143 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
binary_predicate *SettingPropertyRelations__make_set_nameless_property_BP(property *prn) {
	binary_predicate *bp = SettingPropertyRelations__make_set_property_BP(EMPTY_WORDING);
	property_setting_bp_data *PSD =
		RETRIEVE_POINTER_property_setting_bp_data(bp->family_specific);
	PSD->set_property = prn;
	SettingPropertyRelations__set_property_BP_schemas(bp, prn);
	return bp;
}

#line 159 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
void SettingPropertyRelations__set_property_BP_schemas(binary_predicate *bp,
	property *prn) {
	if (Kinds__Behaviour__uses_block_values(ValueProperties__kind(prn))) {
		bp->task_functions[TEST_ATOM_TASK] =
			Calculus__Schemas__new("ComparePV(*1.%n, *2) == 0", RTProperties__iname(prn));
		bp->task_functions[NOW_ATOM_TRUE_TASK] =
			Calculus__Schemas__new("CopyPV(*1.%n, *2)", RTProperties__iname(prn));
	} else {
		bp->task_functions[TEST_ATOM_TASK] =
			Calculus__Schemas__new("*1.%n == *2", RTProperties__iname(prn));
		bp->task_functions[NOW_ATOM_TRUE_TASK] =
			Calculus__Schemas__new("*1.%n = *2", RTProperties__iname(prn));
	}
	BPTerms__set_domain(&(bp->term_details[1]),
		ValueProperties__kind(prn));
}

#line 189 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
int SettingPropertyRelations__typecheck(bp_family *self, binary_predicate *bp,
		pcalc_term *terms, kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {
	property_setting_bp_data *PSD =
		RETRIEVE_POINTER_property_setting_bp_data(bp->family_specific);
	property *prn = PSD->set_property;
	kind *val_kind = ValueProperties__kind(prn);
	
{
#line 212 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
	int safe = FALSE;
	int compatible = Kinds__compatible(kinds_of_terms[1], val_kind);
	if (compatible == ALWAYS_MATCH) safe = TRUE;
	if (compatible == SOMETIMES_MATCH) {
		if (Kinds__Behaviour__is_object(val_kind) == FALSE) safe = TRUE;
		#ifdef IF_MODULE
		if ((Kinds__eq(val_kind, K_direction)) ||
			(Kinds__eq(val_kind, K_room)) ||
			(Kinds__eq(val_kind, K_container)) ||
			(Kinds__eq(val_kind, K_supporter))) safe = TRUE;
		#endif
	}

	if (safe == FALSE) {
		kind *K1 = kinds_of_terms[1];
		kind *K2 = val_kind;
		LOG("Property value given as %u not %u\n", K1, K2);
		Problems__quote_kind(4, K1);
		Problems__quote_kind(5, K2);
		if (Kinds__get_construct(K1) == CON_property)
			StandardProblems__tcp_problem(_p_(PM_PropertiesEquated), tck,
				"that seems to say that two different properties are the same - "
				"like saying 'The indefinite article is the printed name': that "
				"might be true for some things, some of the time, but it makes no "
				"sense in a general statement like this one.");
		else if (prn == NULL)
			StandardProblems__tcp_problem(_p_(PM_UnknownPropertyType), tck,
				"that tries to set the value of an unknown property to %4.");
		else {
			Problems__quote_property(6, prn);
			char *msg;
			if (((Kinds__eq(K1, K_time)) && (Kinds__eq(K2, K_time_period))) ||
				((Kinds__eq(K2, K_time)) && (Kinds__eq(K1, K_time_period))))
				msg = "that tries to set the value of the '%6' property to %4 - which "
					"must be wrong because this property has to be %5. Note that "
					"'time period', introduced in Inform in 2024, holds values like "
					"'10 minutes', and is not the same kind as 'time', which is for "
					"times of day like '6:12 PM'. (Before 2024, the same kind was "
					"used for both.)";
			else
				msg = "that tries to set the value of the '%6' property to %4 - which "
					"must be wrong because this property has to be %5.";
			StandardProblems__tcp_problem(_p_(PM_PropertyType), tck, msg);
		}
		return NEVER_MATCH;
	}

}
#line 195 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
;
	
{
#line 260 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
	if (KindSubjects__has_properties(kinds_of_terms[0]) == FALSE) {
		LOG("Property value for impossible domain %u\n", kinds_of_terms[0]);
		Problems__quote_kind(4, kinds_of_terms[0]);
		Problems__quote_property(5, prn);
		StandardProblems__tcp_problem(_p_(BelievedImpossible), tck,
			"that tries to set the property '%5' for %4. Values of that kind "
			"are not allowed to have properties. (Some kinds of value are, "
			"some aren't - see the Kinds index for details. It's a matter "
			"of what is practical in terms of how much memory is needed.)");
		return NEVER_MATCH;
	}

}
#line 196 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
;
	return ALWAYS_MATCH;
}

#line 275 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
int SettingPropertyRelations__assert(bp_family *self, binary_predicate *bp,
		inference_subject *infs0, parse_node *spec0,
		inference_subject *infs1, parse_node *spec1) {
	property_setting_bp_data *PSD =
		RETRIEVE_POINTER_property_setting_bp_data(bp->family_specific);
	PropertyInferences__draw(infs0, PSD->set_property, spec1);
	return TRUE;
}

#line 287 "inform7/knowledge-module/Chapter 3/Setting Property Relation.w"
int SettingPropertyRelations__schema(bp_family *self, int task,
	binary_predicate *bp, annotated_i6_schema *asch) {
	property_setting_bp_data *PSD =
		RETRIEVE_POINTER_property_setting_bp_data(bp->family_specific);
	property *prn = PSD->set_property;
	switch (task) {
		case TEST_ATOM_TASK: return RTProperties__test_property_value_schema(asch, prn);
		case NOW_ATOM_FALSE_TASK: break;
		case NOW_ATOM_TRUE_TASK: return RTProperties__set_property_value_schema(asch, prn);
	}
	return FALSE;
}

#line 40 "inform7/knowledge-module/Chapter 3/Measurements.w"
binary_predicate *Measurements__weak_comparison_bp(int shape) {
	binary_predicate *operator = NULL; 
	switch (shape) {
		case MEASURE_T_OR_MORE: operator = R_numerically_greater_than_or_equal_to; break;
		case MEASURE_T_EXACTLY: operator = R_equality; break;
		case MEASURE_T_OR_LESS: operator = R_numerically_less_than_or_equal_to; break;
		default: internal_error("unknown region for weak comparison");
	}
	return operator;
}

#line 51 "inform7/knowledge-module/Chapter 3/Measurements.w"
char *Measurements__strict_comparison(int shape) {
	char *operator = NULL; 
	switch (shape) {
		case MEASURE_T_OR_MORE: operator = ">"; break;
		case MEASURE_T_OR_LESS: operator = "<"; break;
		default: internal_error("unknown region for strict comparison");
	}
	return operator;
}

#line 94 "inform7/knowledge-module/Chapter 3/Measurements.w"
measurement_definition *Measurements__new(parse_node *q, wording AW, wording THRESW,
	property *prop, int shape, wording PRW) {
	measurement_definition *mdef = CREATE(measurement_definition);
	mdef->measurement_node = q;
	mdef->headword = Wordings__first_word(AW);
	mdef->region_threshold = 0;
	mdef->region_threshold_text = THRESW;
	mdef->region_threshold_evaluated = FALSE;
	mdef->prop = prop;
	mdef->region_shape = shape;
	mdef->name_of_property_to_compare = PRW;
	mdef->superlative = EMPTY_WORDING;
	mdef->headword_as_adjective = NULL;
	mdef->compilation_data = RTAdjectives__new_measurement_compilation_data(mdef);
	return mdef;
}

#line 114 "inform7/knowledge-module/Chapter 3/Measurements.w"
void Measurements__read_property_details(measurement_definition *mdef,
	property **prn, int *shape) {
	if (prn) *prn = mdef->prop;
	if (shape) *shape = mdef->region_shape;
}

#line 123 "inform7/knowledge-module/Chapter 3/Measurements.w"
measurement_definition *Measurements__retrieve(property *prn, int shape) {
	measurement_definition *mdef;
	LOOP_OVER(mdef, measurement_definition) {
		Measurements__validate(mdef);
		if ((Measurements__is_valid(mdef)) && (mdef->prop == prn) &&
			(mdef->region_shape == shape))
			return mdef;
	}
	return NULL;
}

#line 140 "inform7/knowledge-module/Chapter 3/Measurements.w"
void Measurements__validate_definitions(void) {
	measurement_definition *mdef;
	LOOP_OVER(mdef, measurement_definition)
		Measurements__validate(mdef);
}

#line 149 "inform7/knowledge-module/Chapter 3/Measurements.w"
void Measurements__validate(measurement_definition *mdef) {
	if ((mdef->prop == NULL) && (Wordings__nonempty(mdef->name_of_property_to_compare)))
		
{
#line 159 "inform7/knowledge-module/Chapter 3/Measurements.w"
	if (Preform__parse_nt_against_word_range(property_name_NTM, mdef->name_of_property_to_compare, NULL, NULL)) mdef->prop = most_recent_result_p;
	else {
		mdef->prop = NULL;
		LOG("Validating mdef with headword %W... <%W>\n",
			mdef->headword, mdef->name_of_property_to_compare);
		StandardProblems__definition_problem(Task__syntax_tree(),
			_p_(PM_GradingUnknownProperty),
			mdef->measurement_node,
			"that definition involves an unknown property",
			"assuming it was meant to be a definition in the form 'Definition: "
			"a container is large if its carrying capacity is 10 or more.'");
		return;
	}

}
#line 151 "inform7/knowledge-module/Chapter 3/Measurements.w"
;
	if (mdef->region_threshold_evaluated == FALSE)
		
{
#line 177 "inform7/knowledge-module/Chapter 3/Measurements.w"
	mdef->region_kind = NULL;
	if (Preform__parse_nt_against_word_range(s_literal_NTM, mdef->region_threshold_text, NULL, NULL))
		mdef->region_kind = Rvalues__to_kind(most_recent_result_p);
	if (mdef->region_kind) {
		mdef->region_threshold = Rvalues__to_encoded_notation(most_recent_result_p);
		if ((Kinds__Behaviour__is_quasinumerical(mdef->region_kind) == FALSE) &&
			(mdef->region_shape != MEASURE_T_EXACTLY)) {
			StandardProblems__definition_problem(Task__syntax_tree(),
				_p_(PM_GradingNonarithmeticKOV),
				mdef->measurement_node,
				"the property value given here has a kind which can't be "
				"subject to numerical comparisons",
				"so it doesn't make sense to talk about it being 'more' or "
				"'less'.");
			mdef->region_threshold = 0;
			return;
		}
		if (Kinds__compatible(mdef->region_kind,
			ValueProperties__kind(mdef->prop)) != ALWAYS_MATCH) {
			StandardProblems__definition_problem(Task__syntax_tree(),
				_p_(PM_GradingWrongKOV),
				mdef->measurement_node,
				"the property value given here is the wrong kind",
				"and does not match the property being looked at.");
			mdef->region_threshold = 0;
			return;
		}
	} else {
		LOG("Can't get literal from <%W>\n", mdef->region_threshold_text);
		StandardProblems__definition_problem(Task__syntax_tree(),
			_p_(PM_GradingNonLiteral),
			mdef->measurement_node,
			"that definition is wrongly phrased",
			"assuming it was meant to be a grading adjective like 'Definition: a "
			"container is large if its carrying capacity is 10 or more.'");
		return;
	}
	mdef->region_threshold_evaluated = TRUE;

}
#line 153 "inform7/knowledge-module/Chapter 3/Measurements.w"
;
}

#line 219 "inform7/knowledge-module/Chapter 3/Measurements.w"
int Measurements__is_valid(measurement_definition *mdef) {
	if ((mdef->prop == NULL) || (mdef->region_threshold_evaluated == FALSE))
		return FALSE;
	return TRUE;
}

#line 230 "inform7/knowledge-module/Chapter 3/Measurements.w"
void Measurements__create_comparatives(void) {
	measurement_definition *mdef;
	LOOP_OVER(mdef, measurement_definition) {
		Measurements__validate(mdef);
		if ((Measurements__is_valid(mdef)) &&
			(mdef->region_shape != MEASURE_T_EXACTLY)) {
			wording H = mdef->headword; 
			wording comparative_form = Grading__make_comparative(H,
				Task__language_of_syntax()); 
			vocabulary_entry *quiddity =
				Lexer__word(Wordings__first_wn(
					Grading__make_quiddity(H, Task__language_of_syntax()))); 
			i6_schema *schema_to_compare_property_values;

			
{
#line 253 "inform7/knowledge-module/Chapter 3/Measurements.w"
	inter_name *identifier = RTProperties__iname(mdef->prop);
	char *operation = Measurements__strict_comparison(mdef->region_shape);
	schema_to_compare_property_values =
		Calculus__Schemas__new("(*1.%n %s *2.%n)", identifier, operation, identifier);

}
#line 244 "inform7/knowledge-module/Chapter 3/Measurements.w"
;
			
{
#line 268 "inform7/knowledge-module/Chapter 3/Measurements.w"
	binary_predicate *bp;
	TEMPORARY_TEXT(relname)
	WRITE_TO(relname, "%V", quiddity);
	bp = BinaryPredicates__make_pair(property_comparison_bp_family,
		BPTerms__new(NULL), BPTerms__new(NULL),
		relname, NULL, NULL,
		schema_to_compare_property_values, WordAssemblages__lit_1(quiddity));
	DISCARD_TEXT(relname)
	ComparativeRelations__initialise(bp, mdef->region_shape, mdef->prop);
	Measurements__register_comparative(comparative_form, bp);

}
#line 245 "inform7/knowledge-module/Chapter 3/Measurements.w"
;
		}
	}
}

#line 285 "inform7/knowledge-module/Chapter 3/Measurements.w"
void Measurements__register_comparative(wording W, binary_predicate *root) {
	verb_meaning vm = VerbMeanings__regular(root);
	preposition *prep =
		Prepositions__make(PreformUtilities__merge(comparative_property_construction_NTM, 0,
			WordAssemblages__lit_1(Lexer__word(Wordings__first_wn(W)))),
			FALSE, current_sentence);
	Verbs__add_form(copular_verb, prep, NULL, vm, SVO_FS_BIT);
}

#line 294 "inform7/knowledge-module/Chapter 3/Measurements.w"
int comparative_property_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 8 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
adjective_meaning_family *measurement_amf = NULL;

#line 10 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
void MeasurementAdjectives__start(void) {
	measurement_amf = AdjectiveMeanings__new_family(3);
	METHOD_ADD(measurement_amf, ASSERT_ADJM_MTID,
		MeasurementAdjectives__assert);
	METHOD_ADD(measurement_amf, PREPARE_SCHEMAS_ADJM_MTID,
		MeasurementAdjectives__prepare_schemas);
	METHOD_ADD(measurement_amf, CLAIM_DEFINITION_SENTENCE_ADJM_MTID,
		MeasurementAdjectives__claim_definition);
}

#line 20 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
int measurement_adjective_definition_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 34 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
		case 0: 
{
#line 44 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
	StandardProblems__definition_problem(Task__syntax_tree(), _p_(PM_GradingMisphrased),
		Diagrams__new_UNPARSED_NOUN(W),
		"that definition is wrongly phrased",
		"assuming it was meant to be a grading adjective like 'Definition: a "
		"container is large if its carrying capacity is 10 or more.'");
	return FALSE;


}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 35 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
		case 1: *X = R[3];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 36 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
		case 2: *X = R[2];*XP = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 38 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
int measurement_range_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 39 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
		case 0: *X = MEASURE_T_OR_MORE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 40 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
		case 1: *X = MEASURE_T_OR_LESS;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 41 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
		case 2: *X = MEASURE_T_EXACTLY;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 56 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
int MeasurementAdjectives__claim_definition(adjective_meaning_family *f,
	adjective_meaning **result, parse_node *q,
	int sense, wording AW, wording DNW, wording CONW, wording CALLW) {
	if (sense == 0) return FALSE;

	if (Preform__parse_nt_against_word_range(measurement_adjective_definition_NTM, CONW, NULL, NULL) == FALSE) return FALSE;
	int shape = most_recent_result;
	wording PRW = GET_RW(measurement_adjective_definition_NTM, 1);
	wording THRESW = GET_RW(measurement_range_NTM, 1);
	property *prop = most_recent_result_p;

	
{
#line 78 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
	if (Wordings__length(AW) > 1) {
		if (shape != MEASURE_T_EXACTLY)
			StandardProblems__definition_problem(Task__syntax_tree(),
				_p_(PM_MultiwordGrading),
				q, "a grading adjective must be a single word",
				"as in 'Definition: a container is large if its carrying capacity is "
				"10 or more.': 'fairly large' would not be allowed because it would "
				"make no sense to talk about 'fairly larger' or 'fairly largest'.");
		return FALSE;
	}

	if (Wordings__nonempty(CALLW)) {
		if (shape != MEASURE_T_EXACTLY)
			StandardProblems__definition_problem(Task__syntax_tree(),
				_p_(PM_GradingCalled),
				q, "callings are not allowed when defining grading adjectives",
				"so 'Definition: a container is large if its carrying capacity is 10 "
				"or more.' is fine, but so 'Definition: a container (called the bag) "
				"is large if its carrying capacity is 10 or more.' is not - then again, "
				"there's very little call for it.");
		return FALSE;
	}

	if (sense != 1) {
		if (shape != MEASURE_T_EXACTLY)
			StandardProblems__definition_problem(Task__syntax_tree(),
				_p_(PM_GradingUnless),
				q, "'unless' is not allowed when defining grading adjectives",
				"so 'Definition: a container is large if its carrying capacity is 10 "
				"or more.' is fine, but so 'Definition: a container is modest unless "
				"its carrying capacity is 10 or more.' is not - of course a similar "
				"effect could be achieved by 'Definition: a container is modest if its "
				"carrying capacity is 9 or less.'");
		return FALSE;
	}

}
#line 67 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
;
	
{
#line 132 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
	if (shape == MEASURE_T_EXACTLY) {
		if (Preform__parse_nt_against_word_range(s_literal_NTM, THRESW, NULL, NULL) == FALSE) return FALSE;
	}

}
#line 68 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
;

	measurement_definition *mdef = Measurements__new(q, AW, THRESW, prop, shape, PRW);
	if (shape != MEASURE_T_EXACTLY) 
{
#line 137 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
	mdef->superlative =
		Grading__make_superlative(mdef->headword, Task__language_of_syntax());
	
{
#line 144 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
	TEMPORARY_TEXT(TEMP)
	WRITE_TO(TEMP, " To decide which %W is %N ( S - description of %W ) ",
		DNW, Wordings__first_wn(mdef->superlative), DNW);
	Sentences__make_node(Task__syntax_tree(),
		Feeds__feed_text(TEMP),
		':');
	DISCARD_TEXT(TEMP)

}
#line 139 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
;
	
{
#line 153 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
	TEMPORARY_TEXT(TEMP)
	WRITE_TO(TEMP, " (- {-primitive-definition:extremal%s%W}  -) ",
		Measurements__strict_comparison(mdef->region_shape),
		mdef->name_of_property_to_compare);
	Sentences__make_node(Task__syntax_tree(), Feeds__feed_text(TEMP), '.');
	DISCARD_TEXT(TEMP)

}
#line 140 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
;
	ImperativeSubtrees__accept_all();

}
#line 71 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
;
	
{
#line 161 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
	adjective_meaning *am = AdjectiveMeanings__new(measurement_amf,
		STORE_POINTER_measurement_definition(mdef), Node__get_text(q));
	mdef->headword_as_adjective = am;
	adjective *adj = Adjectives__declare(AW, NULL);
	AdjectiveAmbiguity__add_meaning_to_adjective(am, adj);
	AdjectiveMeanings__perform_task_via_function(am, TEST_ATOM_TASK);
	AdjectiveMeaningDomains__set_from_text(am, DNW);

}
#line 72 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
;
	*result = mdef->headword_as_adjective;
	return TRUE;
}

#line 172 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
int MeasurementAdjectives__assert(adjective_meaning_family *f,
	adjective_meaning *am, inference_subject *infs_to_assert_on, int parity) {
	measurement_definition *mdef =
		RETRIEVE_POINTER_measurement_definition(am->family_specific_data);
	Measurements__validate(mdef);
	if ((Measurements__is_valid(mdef)) && (mdef->prop) && (parity == TRUE)) {
		parse_node *val = NULL;
		if (Preform__parse_nt_against_word_range(s_literal_NTM, mdef->region_threshold_text, NULL, NULL)) val = most_recent_result_p;
		else internal_error("literal unreadable");
		PropertyInferences__draw(infs_to_assert_on, mdef->prop, val);
		return TRUE;
	}
	return FALSE;
}

#line 190 "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w"
void MeasurementAdjectives__prepare_schemas(adjective_meaning_family *family,
	adjective_meaning *am, int T) {
	measurement_definition *mdef =
		RETRIEVE_POINTER_measurement_definition(am->family_specific_data);
	if ((mdef->prop) && (mdef->region_threshold_evaluated))
		RTAdjectives__make_mdef_test_schema(mdef, T);
}

#line 17 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
void ComparativeRelations__start(void) {
	property_comparison_bp_family = BinaryPredicateFamilies__new();
	METHOD_ADD(property_comparison_bp_family, STOCK_BPF_MTID, ComparativeRelations__stock);
	METHOD_ADD(property_comparison_bp_family, TYPECHECK_BPF_MTID, ComparativeRelations__typecheck);
	METHOD_ADD(property_comparison_bp_family, SCHEMA_BPF_MTID, ComparativeRelations__schema);
}

#line 35 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
void ComparativeRelations__stock(bp_family *self, int n) {
	if (n == 2) Measurements__create_comparatives();
}

#line 48 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
void ComparativeRelations__initialise(binary_predicate *bp,
	int sign, property *prn) {
	comparative_bp_data *D = CREATE(comparative_bp_data);
	D->comparison_sign = sign; D->comparative_property = prn;
	bp->family_specific = STORE_POINTER_comparative_bp_data(D);
}

#line 68 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
int ComparativeRelations__typecheck(bp_family *self, binary_predicate *bp,
	pcalc_term *terms, kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {

	comparative_bp_data *D = RETRIEVE_POINTER_comparative_bp_data(bp->family_specific);

	if (Kinds__eq(K_object, Kinds__weaken(kinds_of_terms[0], K_object))) {
		if (PropertyPermissions__find_any_object(D->comparative_property) == NULL) {
			LOG("Term 0 is %u, a kind of object, no kind of which provides $Y)\n",
				kinds_of_terms[0], D->comparative_property);
			TypecheckPropositions__issue_bp_typecheck_error(bp,
				kinds_of_terms[0], kinds_of_terms[1], tck);
			return NEVER_MATCH;
		}
	} else {
		if (PropertyPermissions__find(
			KindSubjects__from_kind(kinds_of_terms[0]), D->comparative_property, TRUE) == NULL) {
			LOG("Term 0 is %u which does not provide $Y)\n",
				kinds_of_terms[0], D->comparative_property);
			TypecheckPropositions__issue_bp_typecheck_error(bp,
				kinds_of_terms[0], kinds_of_terms[1], tck);
			return NEVER_MATCH;
		}
	}

	if (Kinds__eq(Kinds__weaken(kinds_of_terms[0], K_object), Kinds__weaken(kinds_of_terms[1], K_object)))
		return ALWAYS_MATCH;

	kind *KV = ValueProperties__kind(D->comparative_property);
	if (Kinds__compatible(kinds_of_terms[1], KV) != NEVER_MATCH)
		return ALWAYS_MATCH;

	Problems__quote_kind(4, kinds_of_terms[1]);
	Problems__quote_kind(5, KV);
	StandardProblems__tcp_problem(_p_(PM_ComparativeMisapplied), tck,
		"that ought to make a comparison of %5 not %4.");
	return NEVER_MATCH;
}

#line 109 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
int ComparativeRelations__schema(bp_family *self, int task, binary_predicate *bp,
	annotated_i6_schema *asch) {
	comparative_bp_data *D =
		RETRIEVE_POINTER_comparative_bp_data(bp->family_specific);
	kind *st[2];
	st[0] = Cinders__kind_of_term(asch->pt0);
	st[1] = Cinders__kind_of_term(asch->pt1);
	if (task == TEST_ATOM_TASK) {
		if (Kinds__eq(Kinds__weaken(st[0], K_object), Kinds__weaken(st[1], K_object)))
			
{
#line 134 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
	Calculus__Schemas__modify(asch->schema,
		"%k>>*1.%n %s %k>>*2.%n",
		st[0],
		RTProperties__iname(D->comparative_property),
		Measurements__strict_comparison(D->comparison_sign),
		st[1],
		RTProperties__iname(D->comparative_property));
	return TRUE;

}
#line 118 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"

		else
			
{
#line 126 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
	Calculus__Schemas__modify(asch->schema,
		"%k>>*1.%n %s *2",
		st[0],
		RTProperties__iname(D->comparative_property),
		Measurements__strict_comparison(D->comparison_sign));
	return TRUE;

}
#line 120 "inform7/knowledge-module/Chapter 3/Comparative Relations.w"
;
	}
	return FALSE;
}

#line 19 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject_family *InferenceSubjects__new_family(void) {
	inference_subject_family *f = CREATE(inference_subject_family);
	f->methods = Methods__new_set();
	return f;
}

#line 34 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject_family *fundamentals_family = NULL;

#line 36 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject_family *InferenceSubjects__fundamentals(void) {
	if (fundamentals_family == NULL) {
		fundamentals_family = InferenceSubjects__new_family();
		METHOD_ADD(fundamentals_family, GET_DEFAULT_CERTAINTY_INFS_MTID,
			InferenceSubjects__fundamental_certainty);
	}
	return fundamentals_family;
}

#line 45 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
int InferenceSubjects__fundamental_certainty(inference_subject_family *f,
	inference_subject *infs) {
	return LIKELY_CE;
}

#line 50 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject *InferenceSubjects__new_fundamental(inference_subject *from,
	char *log_name) {
	return InferenceSubjects__new(from, InferenceSubjects__fundamentals(),
		NULL_GENERAL_POINTER, log_name);
}

#line 99 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__make_built_in(void) {
	model_world = InferenceSubjects__new_fundamental(NULL, "model-world");
	global_variables = InferenceSubjects__new_fundamental(model_world, "global-variables");
	global_constants = InferenceSubjects__new_fundamental(model_world, "global-constants");
	relations = InferenceSubjects__new_fundamental(model_world, "relations");
	PluginCalls__create_inference_subjects();
}

#line 136 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject *InferenceSubjects__new(inference_subject *from,
	inference_subject_family *family, general_pointer gp, char *log_name) {
	inference_subject *infs = CREATE(inference_subject);
	InferenceSubjects__infs_initialise(infs, gp, family, from, log_name);
	return infs;
}

#line 143 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
int no_roots = 0;
void InferenceSubjects__infs_initialise(inference_subject *infs,
	general_pointer gp, inference_subject_family *family,
	inference_subject *from, char *log_name) {
	if ((from == NULL) && (++no_roots > 1)) {
		InferenceSubjects__log_infs_hierarchy();
		internal_error("subject tree now disconnected");
	}
	if (from == infs) internal_error("made sub-subject of itself");
	infs->infs_created_at = current_sentence;
	infs->represents = gp;
	infs->infs_family = family;
	infs->inf_list = NEW_LINKED_LIST(inference);
	infs->imp_list = NEW_LINKED_LIST(implication);
	infs->broader_than = from;
	infs->permissions_list = NEW_LINKED_LIST(property_permission);
	infs->infs_name_in_log = log_name;
	infs->alias_variable = NULL;
	Assertions__Assemblies__initialise_assemblies_data(&(infs->assemblies));
	for (int i=0; i<MAX_COMPILER_FEATURES; i++) infs->additional_data_for_features[i] = NULL;
	PluginCalls__new_subject_notify(infs);
}

#line 171 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__alias_to_nonlocal_variable(inference_subject *infs, nonlocal_variable *q) {
	infs->alias_variable = q;
}

#line 175 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
int InferenceSubjects__aliased_but_diverted(inference_subject *infs) {
	if ((infs) && (infs->alias_variable)) {
		inference_subject *vs =
			Instances__as_subject(
				Rvalues__to_object_instance(
					VariableSubjects__get_initial_value(
						infs->alias_variable)));
		if ((vs) && (vs != infs)) return TRUE;
	}
	return FALSE;
}

#line 191 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject *InferenceSubjects__divert(inference_subject *infs) {
	if (World__current_building_stage() == 0)
		if ((infs) && (infs->alias_variable)) {
			parse_node *val = VariableSubjects__get_initial_value(infs->alias_variable);
			inference_subject *divert = InferenceSubjects__from_specification(val);
			if (divert) return divert;
		}
	return infs;
}

#line 209 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
int InferenceSubjects__is_within(inference_subject *smaller, inference_subject *larger) {
	while (smaller) {
		if (smaller == larger) return TRUE;
		smaller = smaller->broader_than;
	}
	return FALSE;
}

#line 217 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
int InferenceSubjects__is_strictly_within(inference_subject *subj, inference_subject *larger) {
	if (subj == NULL) return FALSE;
	return InferenceSubjects__is_within(subj->broader_than, larger);
}

#line 226 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject *InferenceSubjects__narrowest_broader_subject(inference_subject *narrow) {
	if (narrow == NULL) return NULL;
	return narrow->broader_than;
}

#line 237 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__falls_within(inference_subject *narrow, inference_subject *broad) {
	if (InferenceSubjects__is_within(broad, narrow->broader_than) == FALSE)
		internal_error("subject breadth change leads to inconsistency");
	narrow->broader_than = broad;
}

#line 246 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
parse_node *InferenceSubjects__where_created(inference_subject *infs) {
	if (infs == NULL) internal_error("null INFS");
	return infs->infs_created_at;
}

#line 251 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
assemblies_data *InferenceSubjects__get_assemblies_data(inference_subject *infs) {
	if (infs == NULL) internal_error("tried to fetch assembly data for null subject");
	return &(infs->assemblies);
}

#line 256 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
linked_list *InferenceSubjects__get_inferences(inference_subject *infs) {
	return (infs)?(infs->inf_list):NULL;
}

#line 260 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
linked_list *InferenceSubjects__get_implications(inference_subject *infs) {
	return infs->imp_list;
}

#line 264 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
linked_list *InferenceSubjects__get_permissions(inference_subject *infs) {
	return infs->permissions_list;
}

#line 274 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
inference_subject *InferenceSubjects__from_specification(parse_node *spec) {
	inference_subject *infs = NULL;
	if (Specifications__is_kind_like(spec)) {
		kind *K = Specifications__to_kind(spec);
		infs = KindSubjects__from_kind(K);
	} else {
		instance *nc = Rvalues__to_instance(spec);
		if (nc) infs = Instances__as_subject(nc);
	}
	return infs;
}

#line 289 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
parse_node *InferenceSubjects__as_constant(inference_subject *infs) {
	kind *K = KindSubjects__to_kind(infs);
	if (K) return Specifications__from_kind(K);

	instance *nc = InstanceSubjects__to_instance(infs);
	if (nc) return Rvalues__from_instance(nc);

	return NULL;
}

#line 302 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
int InferenceSubjects__is_an_object(inference_subject *infs) {
	if (InstanceSubjects__to_object_instance(infs)) return TRUE;
	return FALSE;
}
int InferenceSubjects__is_a_kind_of_object(inference_subject *infs) {
	if (infs) {
		kind *K = KindSubjects__to_kind(infs);
		if ((K) && (Kinds__Behaviour__is_subkind_of_object(K))) return TRUE;
	}
	return FALSE;
}

#line 317 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__log(inference_subject *infs) {
	if (infs == NULL) { LOG("<null infs>"); return; }
	if (infs->infs_name_in_log) { LOG("infs<%s>", infs->infs_name_in_log); return; }

	wording W = InferenceSubjects__get_name_text(infs);
	kind *K = KindSubjects__to_nonobject_kind(infs);
	if (K) { LOG("infs'%u'-k", K); return; }

	if (Wordings__nonempty(W)) { LOG("infs'%W'", W); return; }

	binary_predicate *bp = RelationSubjects__to_bp(infs);
	if (bp) { LOG("infs'%S'", BinaryPredicates__get_log_name(bp)); }

	LOG("infs%d", infs->allocation_id);
}

#line 333 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__log_knowledge_about(inference_subject *infs) {
	LOG("Inferences drawn about $j:\n", infs); LOG_INDENT;
	inference *inf;
	LOOP_OVER_LINKED_LIST(inf, inference, InferenceSubjects__get_inferences(infs))
		LOG("$I\n", inf);
	LOG_OUTDENT;
}

#line 347 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__log_infs_hierarchy(void) {
	LOG("Subjects hierarchy:\n");
	InferenceSubjects__log_subjects_hierarchically(NULL, 0);
}

#line 352 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__log_subjects_hierarchically(inference_subject *infs, int count) {
	if (count > 20) { LOG("*** Pruning: too deep ***\n"); return; }
	if (infs) LOG("$j\n", infs);
	inference_subject *narrower;
	LOOP_OVER(narrower, inference_subject)
		if (narrower->broader_than == infs) {
			LOG_INDENT;
			InferenceSubjects__log_subjects_hierarchically(narrower, count+1);
			LOG_OUTDENT;
		}
}

#line 374 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
wording InferenceSubjects__get_name_text(inference_subject *infs) {
	if (infs == NULL) internal_error("null INFS");
	wording W = EMPTY_WORDING;
	VOID_METHOD_CALL(infs->infs_family, GET_NAME_TEXT_INFS_MTID, infs, &W);
	LOOP_THROUGH_WORDING(i, W)
		if (Lexer__word(i) == STROKE_V) {
			W = Wordings__up_to(W, i-1);
			break;
		}
	return W;
}

#line 398 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
int InferenceSubjects__get_default_certainty(inference_subject *infs) {
	int cert = CERTAIN_CE;
	INT_METHOD_CALL(cert, infs->infs_family, GET_DEFAULT_CERTAINTY_INFS_MTID, infs);
	return cert;
}

#line 414 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__new_permission_granted(inference_subject *infs,
	property_permission *pp) {
	if (infs == NULL) internal_error("null INFS");
	VOID_METHOD_CALL(infs->infs_family, NEW_PERMISSION_GRANTED_INFS_MTID, infs, pp);
}

#line 431 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__make_adj_const_domain(inference_subject *infs,
	instance *nc, property *prn) {
	if (infs == NULL) internal_error("null INFS");
	VOID_METHOD_CALL(infs->infs_family, MAKE_ADJ_CONST_DOMAIN_INFS_MTID, infs, nc, prn);
}

#line 446 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__complete_model(inference_subject *infs) {
	if (infs == NULL) internal_error("null INFS");
	VOID_METHOD_CALL(infs->infs_family, COMPLETE_MODEL_INFS_MTID, infs);
}

#line 459 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__check_model(inference_subject *infs) {
	if (infs == NULL) internal_error("null INFS");
	VOID_METHOD_CALL(infs->infs_family, CHECK_MODEL_INFS_MTID, infs);
}

#line 478 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__emit_element_of_condition(inference_subject *infs,
	inter_symbol *t0_s) {
	if (infs == NULL) internal_error("null INFS");

	int written = FALSE;
	INT_METHOD_CALL(written, infs->infs_family, EMIT_ELEMENT_INFS_MTID, infs, t0_s);
	if (written == FALSE) {
		EmitCode__val_true();
	}
}

#line 507 "inform7/knowledge-module/Chapter 4/Inference Subjects.w"
void InferenceSubjects__emit_all(void) {
	inference_subject *infs;

	LOOP_OVER(infs, inference_subject)
		PropertyInferences__verify_prop_states(infs);

	inference_subject_family *family;
	LOOP_OVER(family, inference_subject_family) {
		int done = FALSE;
		INT_METHOD_CALL(done, family, EMIT_ALL_INFS_MTID, 0);
		if (done == FALSE) {
			inference_subject *infs;
			LOOP_OVER(infs, inference_subject)
				if (infs->infs_family == family) {
					VOID_METHOD_CALL(family, EMIT_ONE_INFS_MTID, infs);
				}
		}
	}
}

#line 10 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
inference_subject_family *nlv_family = NULL;

#line 12 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
inference_subject_family *VariableSubjects__family(void) {
	if (nlv_family == NULL) {
		nlv_family = InferenceSubjects__new_family();
		METHOD_ADD(nlv_family, GET_DEFAULT_CERTAINTY_INFS_MTID, VariableSubjects__certainty);
		METHOD_ADD(nlv_family, CHECK_MODEL_INFS_MTID, VariableSubjects__check_model);
		METHOD_ADD(nlv_family, GET_NAME_TEXT_INFS_MTID, VariableSubjects__get_name);

		METHOD_ADD(nlv_family, EMIT_ALL_INFS_MTID, RTVariables__compile);
	}
	return nlv_family;
}

#line 24 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
int VariableSubjects__certainty(inference_subject_family *f, inference_subject *infs) {
	return CERTAIN_CE;
}

#line 28 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
nonlocal_variable *VariableSubjects__to_variable(inference_subject *infs) {
	if ((infs) && (infs->infs_family == nlv_family))
		return RETRIEVE_POINTER_nonlocal_variable(infs->represents);
	return NULL;
}

#line 34 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
inference_subject *VariableSubjects__new(nonlocal_variable *nlv) {
	return InferenceSubjects__new(global_variables,
		VariableSubjects__family(), STORE_POINTER_nonlocal_variable(nlv), NULL);
}

#line 39 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
void VariableSubjects__get_name(inference_subject_family *family,
	inference_subject *from, wording *W) {
	nonlocal_variable *nlv = VariableSubjects__to_variable(from);
	*W = nlv->name;
}

#line 51 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
inference *VariableSubjects__get_initial_value_inference(nonlocal_variable *nlv) {
	if (nlv) {
		inference_subject *infs = NonlocalVariables__to_subject(nlv);
		inference *inf;
		POSITIVE_KNOWLEDGE_LOOP(inf, infs, property_inf)
			if (PropertyInferences__get_property(inf) == P_variable_initial_value)
				return inf;
	}
	return NULL;
}

#line 62 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
parse_node *VariableSubjects__get_initial_value(nonlocal_variable *nlv) {
	inference *inf = VariableSubjects__get_initial_value_inference(nlv);
	if (inf) return PropertyInferences__get_value(inf);
	return Specifications__new_UNKNOWN(EMPTY_WORDING);
}

#line 68 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
parse_node *VariableSubjects__origin_of_initial_value(nonlocal_variable *nlv) {
	inference *inf = VariableSubjects__get_initial_value_inference(nlv);
	if (inf) return Inferences__where_inferred(inf);
	return NULL;
}

#line 74 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
int VariableSubjects__has_initial_value_set(nonlocal_variable *nlv) {
	if ((nlv) && (VariableSubjects__origin_of_initial_value(nlv))) return TRUE;
	return FALSE;
}

#line 104 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
int VariableSubjects__typecheck_initial_value(nonlocal_variable *nlv, parse_node *val,
	int model_checking_stage) {
	if (nlv == NULL) internal_error("tried to initialise null variable");

	kind *kind_as_declared = NonlocalVariables__kind(nlv);
	kind *constant_kind = Specifications__to_kind(val);

	
{
#line 124 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
	if ((Kinds__get_construct(constant_kind) == CON_list_of) &&
		(Kinds__eq(Kinds__unary_construction_material(constant_kind), K_nil)) &&
		(Lists__length_of_ll(Node__get_text(val)) == 0) &&
		(Kinds__get_construct(kind_as_declared) == CON_list_of)) {
		Lists__set_kind_of_list_at(Node__get_text(val), kind_as_declared);
		Node__set_kind_of_value(val, kind_as_declared);
		constant_kind = kind_as_declared;
	}

}
#line 111 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
;

	int outcome = Kinds__compatible(constant_kind, kind_as_declared);

	int throw_problem = FALSE;
	if (outcome == NEVER_MATCH) throw_problem = TRUE;
	if ((model_checking_stage) && (outcome == SOMETIMES_MATCH)) throw_problem = TRUE;
	if (throw_problem)
		
{
#line 134 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
	LOG("Variable: %u; constant: %u\n", kind_as_declared, constant_kind);
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, nlv->name);
	Problems__quote_wording(3, Node__get_text(val));
	Problems__quote_kind(4, kind_as_declared);
	Problems__quote_kind(5, constant_kind);
	if ((Kinds__Behaviour__is_subkind_of_object(kind_as_declared)) &&
		(Rvalues__is_nothing_object_constant(val))) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_QuantityKindNothing));
		Problems__issue_problem_segment(
			"The sentence %1 tells me that '%2', which should be %4 that varies, is to "
			"have the initial value 'nothing'. This is allowed as an 'object which varies', "
			"but the rules are stricter for %4.");
		Problems__issue_problem_end();
	} else {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_GlobalKindWrong));
		Problems__issue_problem_segment(
			"The sentence %1 tells me that '%2', which is %4 that varies, "
			"should start out with the value '%3', but this is %5 and not %4.");
		if ((Kinds__Behaviour__is_object(constant_kind)) &&
			(!Kinds__Behaviour__is_object(kind_as_declared)))
			Problems__issue_problem_segment(
				" %PIn sentences like this, when I can't understand some text, "
				"I often assume that it's meant to be a new object. So it may "
				"be that you intended '%3' to be something quite different, "
				"but I just didn't get it.");
		UsingProblems__diagnose_further();
		Problems__issue_problem_end();
	}
	return FALSE;

}
#line 119 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
;
	return TRUE;
}

#line 170 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
void VariableSubjects__check_model(inference_subject_family *family,
	inference_subject *infs) {
	nonlocal_variable *nlv = VariableSubjects__to_variable(infs);
	if (nlv) {
		
{
#line 189 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
	if ((RTVariables__is_initialisable(nlv) == FALSE) &&
		(nlv->alias_subject == NULL) &&
		(VariableSubjects__has_initial_value_set(nlv))) {
		current_sentence = VariableSubjects__origin_of_initial_value(nlv);
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, nlv->name);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_InaccessibleVariable));
		Problems__issue_problem_segment(
			"The sentence %1 tells me that '%2' has a specific initial value, "
			"but this is a variable which has been translated into an Inter variable "
			"defined in a kit. Any initial value must be given there, and not here.");
		Problems__issue_problem_end();
	}

}
#line 174 "inform7/knowledge-module/Chapter 4/Variable Subjects.w"
;
		current_sentence = VariableSubjects__origin_of_initial_value(nlv);
		if (VariableSubjects__has_initial_value_set(nlv)) {
			parse_node *init = VariableSubjects__get_initial_value(nlv);
			VariableSubjects__typecheck_initial_value(nlv, init, TRUE);
		}
	}
}

#line 9 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
inference_subject_family *instances_family = NULL;

#line 11 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
inference_subject_family *InstanceSubjects__family(void) {
	if (instances_family == NULL) {
		instances_family = InferenceSubjects__new_family();
		METHOD_ADD(instances_family,
			GET_DEFAULT_CERTAINTY_INFS_MTID, InstanceSubjects__certainty);
		METHOD_ADD(instances_family,
			GET_NAME_TEXT_INFS_MTID, InstanceSubjects__get_name);
		METHOD_ADD(instances_family,
			MAKE_ADJ_CONST_DOMAIN_INFS_MTID, InstanceSubjects__make_adj_const_domain);
		METHOD_ADD(instances_family,
			NEW_PERMISSION_GRANTED_INFS_MTID, InstanceSubjects__new_permission_granted);

		METHOD_ADD(instances_family,
			EMIT_ALL_INFS_MTID, RTInstances__compile_all);
		METHOD_ADD(instances_family,
			EMIT_ELEMENT_INFS_MTID, RTInstances__emit_element_of_condition);
	}
	return instances_family;
}

#line 31 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
int InstanceSubjects__certainty(inference_subject_family *f, inference_subject *infs) {
	return CERTAIN_CE;
}

#line 35 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
inference_subject *InstanceSubjects__new(instance *I, kind *K) {
	return InferenceSubjects__new(KindSubjects__from_kind(K),
		InstanceSubjects__family(), STORE_POINTER_instance(I), NULL);
}

#line 40 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
instance *InstanceSubjects__to_instance(inference_subject *infs) {
	if ((infs) && (infs->infs_family == instances_family))
		return RETRIEVE_POINTER_instance(infs->represents);
	return NULL;
}

#line 46 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
instance *InstanceSubjects__to_object_instance(inference_subject *infs) {
	instance *I = InstanceSubjects__to_instance(infs);
	if ((I) && (Kinds__Behaviour__is_object(Instances__to_kind(I)))) return I;
	return NULL;
}

#line 52 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
void InstanceSubjects__get_name(inference_subject_family *family,
	inference_subject *from, wording *W) {
	instance *I = InstanceSubjects__to_instance(from);
	*W = Instances__get_name(I, FALSE);
}

#line 58 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
void InstanceSubjects__new_permission_granted(inference_subject_family *f,
	inference_subject *from, property_permission *pp) {
	RTPropertyPermissions__new_storage(pp);
}

#line 63 "inform7/knowledge-module/Chapter 4/Instance Subjects.w"
void InstanceSubjects__make_adj_const_domain(inference_subject_family *family,
	inference_subject *S, instance *I, property *P) {
	InstanceAdjectives__make_adjectival(I, P, NULL, InstanceSubjects__to_instance(S));
}

#line 11 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
inference_subject_family *kinds_family = NULL;

#line 13 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
inference_subject_family *KindSubjects__family(void) {
	if (kinds_family == NULL) {
		kinds_family = InferenceSubjects__new_family();
		METHOD_ADD(kinds_family, GET_DEFAULT_CERTAINTY_INFS_MTID,
			KindSubjects__certainty);
		METHOD_ADD(kinds_family, GET_NAME_TEXT_INFS_MTID,
			KindSubjects__get_name_text);
		METHOD_ADD(kinds_family, MAKE_ADJ_CONST_DOMAIN_INFS_MTID,
			KindSubjects__make_adj_const_domain);
		METHOD_ADD(kinds_family, NEW_PERMISSION_GRANTED_INFS_MTID,
			KindSubjects__new_permission_granted);

		METHOD_ADD(kinds_family, EMIT_ELEMENT_INFS_MTID, RTKindIDs__emit_element_of_condition);
	}
	return kinds_family;
}

#line 43 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
inference_subject *KindSubjects__new(kind_constructor *con) {
	if ((con != CON_KIND_VARIABLE) && (con != CON_INTERMEDIATE) &&
		(con->constructor_arity == 0)) {
		inference_subject *infs = InferenceSubjects__new(global_constants,
			KindSubjects__family(), STORE_POINTER_kind_constructor(con), NULL);
		con->base_as_infs = infs;
		return infs;
	}
	return NULL;
}

#line 58 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
inference_subject *KindSubjects__from_kind(kind *K) {
	if (K == NULL) return NULL;
	return K->construct->base_as_infs;
}

#line 63 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
kind *KindSubjects__to_kind(inference_subject *infs) {
	if ((infs) && (infs->infs_family == kinds_family)) {
		kind *K = Kinds__base_construction(
				RETRIEVE_POINTER_kind_constructor(infs->represents));
		return K;
	}
	return NULL;
}

#line 72 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
kind *KindSubjects__to_nonobject_kind(inference_subject *infs) {
	kind *K = KindSubjects__to_kind(infs);
	if ((K) && (Kinds__Behaviour__is_subkind_of_object(K))) return NULL;
	return K;
}

#line 84 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
void KindSubjects__renew(kind *K, kind *super, wording W) {
	inference_subject *revised = NULL;
	if (Wordings__nonempty(W)) PluginCalls__name_to_early_infs(W, &revised);
	if (revised) {
		InferenceSubjects__infs_initialise(revised,
			STORE_POINTER_kind_constructor(K->construct), KindSubjects__family(),
			KindSubjects__from_kind(super), NULL);
		K->construct->base_as_infs = revised;
	}
}

#line 102 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
int KindSubjects__has_properties(kind *K) {
	if (K == NULL) return FALSE;
	if (Kinds__Behaviour__is_an_enumeration(K)) return TRUE;
	if (Kinds__Behaviour__is_object(K)) return TRUE;
	return FALSE;
}

#line 113 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
void KindSubjects__new_permission_granted(inference_subject_family *f,
	inference_subject *from, property_permission *pp) {
	kind *K = KindSubjects__to_kind(from);
	if (RTKindConstructors__is_nonstandard_enumeration(K))
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(Untestable),
			"this kind cannot have properties",
			"since it is an enumeration provided by a kit.");
	RTPropertyPermissions__new_storage(pp);
}

#line 129 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
void KindSubjects__make_adj_const_domain(inference_subject_family *family,
	inference_subject *infs, instance *I, property *prn) {
	kind *K = KindSubjects__to_kind(infs);
	InstanceAdjectives__make_adjectival(I, prn, K, NULL);
}

#line 136 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
void KindSubjects__get_name_text(inference_subject_family *family,
	inference_subject *from, wording *W) {
	kind *K = KindSubjects__to_kind(from);
	*W = Kinds__Behaviour__get_name(K, FALSE);
}

#line 146 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
int KindSubjects__certainty(inference_subject_family *f, inference_subject *infs) {
	return LIKELY_CE;
}

#line 165 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
kind *KindSubjects__super(kind *K) {
	inference_subject *infs = KindSubjects__from_kind(K);
	return KindSubjects__to_kind(InferenceSubjects__narrowest_broader_subject(infs));
}

#line 170 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
void KindSubjects__move_within(kind *sub, kind *super) {
	if (Kinds__Behaviour__is_object(super))
		InferenceSubjects__falls_within(
			KindSubjects__from_kind(sub), KindSubjects__from_kind(super));
}

#line 176 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
int KindSubjects__allow_sometimes(kind *from) {
	while (from) {
		if (Kinds__eq(from, K_object)) return TRUE;
		from = Latticework__super(from);
	}
	return FALSE;
}

#line 191 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
int KindSubjects__new_base_kind_notify(kind *K, kind *super, text_stream *d, wording W) {
	KindSubjects__renew(K, super, W);
	if (Preform__parse_nt_against_word_range(property_name_NTM, W, NULL, NULL)) {
		property *P = most_recent_result_p;
		ValueProperties__set_kind(P, K);
		Instances__make_kind_coincident(K, P);
	}
	PluginCalls__new_base_kind_notify(K, super, d, W);
	return FALSE;
}

#line 207 "inform7/knowledge-module/Chapter 4/Kind Subjects.w"
int KindSubjects__set_subkind_notify(kind *sub, kind *super) {
	if (Kinds__Behaviour__is_subkind_of_object(sub) == FALSE) return TRUE;
	return PluginCalls__set_subkind_notify(sub, super);
}

#line 8 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
inference_subject_family *relations_family = NULL;

#line 10 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
inference_subject_family *RelationSubjects__family(void) {
	if (relations_family == NULL) {
		relations_family = InferenceSubjects__new_family();
		METHOD_ADD(relations_family, GET_DEFAULT_CERTAINTY_INFS_MTID,
			RelationSubjects__certainty);
		METHOD_ADD(relations_family, CHECK_MODEL_INFS_MTID, RelationSubjects__check_model);
		METHOD_ADD(relations_family, COMPLETE_MODEL_INFS_MTID, RelationSubjects__complete_model);
		METHOD_ADD(relations_family, GET_NAME_TEXT_INFS_MTID, RelationSubjects__get_name);
	}
	return relations_family;
}

#line 22 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
inference_subject *RelationSubjects__from_bp(binary_predicate *bp) {
	return bp->knowledge_about_bp;
}

#line 26 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
inference_subject *RelationSubjects__new(binary_predicate *bp) {
	return InferenceSubjects__new(relations, RelationSubjects__family(),
		STORE_POINTER_binary_predicate(bp), NULL);
}

#line 31 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
binary_predicate *RelationSubjects__to_bp(inference_subject *infs) {
	if ((infs) && (infs->infs_family == relations_family))
		return RETRIEVE_POINTER_binary_predicate(infs->represents);
	return NULL;
}

#line 38 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
int RelationSubjects__certainty(inference_subject_family *f, inference_subject *infs) {
	return CERTAIN_CE;
}

#line 42 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
void RelationSubjects__get_name(inference_subject_family *family,
	inference_subject *from, wording *W) {
	*W = EMPTY_WORDING; 
}

#line 50 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
void RelationSubjects__complete_model(inference_subject_family *family,
	inference_subject *infs) {
	int domain_size = NUMBER_CREATED(inference_subject);
	binary_predicate *bp = RelationSubjects__to_bp(infs);

	if (ExplicitRelations__stored_dynamically(bp)) return; 

	if ((ExplicitRelations__get_form_of_relation(bp) == Relation_Equiv) &&
		(bp->right_way_round)) {
		RTRelations__equivalence_relation_make_singleton_partitions(bp, domain_size);
		inference *i;
		POSITIVE_KNOWLEDGE_LOOP(i, RelationSubjects__from_bp(bp), relation_inf) {
			inference_subject *infs0, *infs1;
			RelationInferences__get_term_subjects(i, &infs0, &infs1);
			RTRelations__equivalence_relation_merge_classes(bp, domain_size,
				infs0->allocation_id, infs1->allocation_id);
		}
		RTRelations__equivalence_relation_add_properties(bp);
	}
}

#line 79 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
void RelationSubjects__check_model(inference_subject_family *family,
	inference_subject *infs) {
	binary_predicate *bp = RelationSubjects__to_bp(infs);
	int f = ExplicitRelations__get_form_of_relation(bp);
	if ((bp->right_way_round) && ((f == Relation_OtoO) || (f == Relation_Sym_OtoO)))
		RelationSubjects__check_OtoO_relation(bp);
	if ((bp->right_way_round) && ((f == Relation_OtoV) || (f == Relation_VtoO)))
		RelationSubjects__check_OtoV_relation(bp);
}

#line 89 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
void RelationSubjects__check_OtoO_relation(binary_predicate *bp) {
	int nc = NUMBER_CREATED(inference_subject);
	int *right_counts = (int *)
		(Memory__calloc(nc, sizeof(int), OBJECT_COMPILATION_MREASON));
	inference **right_first = (inference **)
		(Memory__calloc(nc, sizeof(inference *), OBJECT_COMPILATION_MREASON));
	inference **right_second = (inference **)
		(Memory__calloc(nc, sizeof(inference *), OBJECT_COMPILATION_MREASON));

	property *prn = ExplicitRelations__get_i6_storage_property(bp);

	inference_subject *infs;
	LOOP_OVER(infs, inference_subject) right_counts[infs->allocation_id] = 0;
	LOOP_OVER(infs, inference_subject) {
		inference *inf1 = NULL;
		int leftc = 0;
		inference *inf;
		KNOWLEDGE_LOOP(inf, infs, property_inf) {
			if ((PropertyInferences__get_property(inf) == prn) &&
				(Inferences__get_certainty(inf) == CERTAIN_CE)) {
				parse_node *val = PropertyInferences__get_value(inf);
				inference_subject *infs2 = InferenceSubjects__from_specification(val);
				leftc++;
				if (infs2) {
					int m = right_counts[infs2->allocation_id]++;
					if (m == 0) right_first[infs2->allocation_id] = inf;
					if (m == 1) right_second[infs2->allocation_id] = inf;
				}
				if (leftc == 1) inf1 = inf;
				if (leftc == 2) {
					StandardProblems__infs_contradiction_problem(_p_(BelievedImpossible),
						Inferences__where_inferred(inf1),
						Inferences__where_inferred(inf),
						infs, "can only relate to one other thing in this way",
						"since the relation in question is one-to-one.");
				}
			}
		}
	}
	LOOP_OVER(infs, inference_subject) {
		if (right_counts[infs->allocation_id] >= 2) {
			StandardProblems__infs_contradiction_problem(_p_(PM_Relation1to1Right),
				Inferences__where_inferred(right_first[infs->allocation_id]),
				Inferences__where_inferred(right_second[infs->allocation_id]),
				infs, "can only relate to one other thing in this way",
				"since the relation in question is one-to-one.");
		}
	}

	Memory__I7_array_free(right_second, OBJECT_COMPILATION_MREASON, nc, sizeof(int));
	Memory__I7_array_free(right_first, OBJECT_COMPILATION_MREASON, nc, sizeof(inference *));
	Memory__I7_array_free(right_counts, OBJECT_COMPILATION_MREASON, nc, sizeof(inference *));
}

#line 143 "inform7/knowledge-module/Chapter 4/Relation Subjects.w"
void RelationSubjects__check_OtoV_relation(binary_predicate *bp) {
	int nc = NUMBER_CREATED(inference_subject);
	int *right_counts = (int *)
		(Memory__calloc(nc, sizeof(int), OBJECT_COMPILATION_MREASON));
	inference **right_first = (inference **)
		(Memory__calloc(nc, sizeof(inference *), OBJECT_COMPILATION_MREASON));
	inference **right_second = (inference **)
		(Memory__calloc(nc, sizeof(inference *), OBJECT_COMPILATION_MREASON));
	int *left_counts = (int *)
		(Memory__calloc(nc, sizeof(int), OBJECT_COMPILATION_MREASON));
	inference **left_first = (inference **)
		(Memory__calloc(nc, sizeof(inference *), OBJECT_COMPILATION_MREASON));
	inference **left_second = (inference **)
		(Memory__calloc(nc, sizeof(inference *), OBJECT_COMPILATION_MREASON));

	inference_subject *infs;
	LOOP_OVER(infs, inference_subject) right_counts[infs->allocation_id] = 0;

	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, RelationSubjects__from_bp(bp), relation_inf) {
		parse_node *left_val = NULL;
		parse_node *right_val = NULL;
		RelationInferences__get_term_specs(inf, &left_val, &right_val);
		inference_subject *left_infs = InferenceSubjects__from_specification(left_val);
		inference_subject *right_infs = InferenceSubjects__from_specification(right_val);
		int left_id = (left_infs)?(left_infs->allocation_id):(-1);
		int right_id = (right_infs)?(right_infs->allocation_id):(-1);

		if (left_id >= 0) {
			int m = left_counts[left_id]++;
			if (m == 0) left_first[left_id] = inf;
			if (m == 1) left_second[left_id] = inf;
		}

		if (right_id >= 0) {
			int m = right_counts[right_id]++;
			if (m == 0) right_first[right_id] = inf;
			if (m == 1) right_second[right_id] = inf;
		}
	}

	if (ExplicitRelations__get_form_of_relation(bp) == Relation_VtoO) {
		LOOP_OVER(infs, inference_subject) {
			if (left_counts[infs->allocation_id] >= 2) {
				StandardProblems__infs_contradiction_problem(
					_p_(PM_RelationVtoOContradiction),
					Inferences__where_inferred(left_first[infs->allocation_id]),
					Inferences__where_inferred(left_second[infs->allocation_id]),
					infs, "can only relate to one other thing in this way",
					"since the relation in question is various-to-one.");
			}
		}
	} else {
		LOOP_OVER(infs, inference_subject) {
			if (right_counts[infs->allocation_id] >= 2) {
				StandardProblems__infs_contradiction_problem(
					_p_(PM_RelationOtoVContradiction),
					Inferences__where_inferred(right_first[infs->allocation_id]),
					Inferences__where_inferred(right_second[infs->allocation_id]),
					infs, "can only be related to by one other thing in this way",
					"since the relation in question is one-to-various.");
			}
		}
	}

	Memory__I7_array_free(right_second, OBJECT_COMPILATION_MREASON, nc, sizeof(inference *));
	Memory__I7_array_free(right_first, OBJECT_COMPILATION_MREASON, nc, sizeof(inference *));
	Memory__I7_array_free(right_counts, OBJECT_COMPILATION_MREASON, nc, sizeof(int));
	Memory__I7_array_free(left_second, OBJECT_COMPILATION_MREASON, nc, sizeof(inference *));
	Memory__I7_array_free(left_first, OBJECT_COMPILATION_MREASON, nc, sizeof(inference *));
	Memory__I7_array_free(left_counts, OBJECT_COMPILATION_MREASON, nc, sizeof(int));
}

#line 51 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
property_permission *PropertyPermissions__find(inference_subject *infs,
	property *prn, int allow_inheritance) {
	property *prnbar = NULL;
	if (Properties__is_either_or(prn)) prnbar = EitherOrProperties__get_negation(prn);

	if (prn)
		while (infs) {
			property_permission *pp;
			LOOP_OVER_PERMISSIONS_FOR_INFS(pp, infs)
				if ((pp->property_granted == prn) || (pp->property_granted == prnbar))
					return pp;
			infs = (allow_inheritance)?
					(InferenceSubjects__narrowest_broader_subject(infs)):NULL;
		}

	return NULL;
}

#line 72 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
property_permission *PropertyPermissions__find_any_object(property *prn) {
	property *prnbar = NULL;
	if (Properties__is_either_or(prn)) prnbar = EitherOrProperties__get_negation(prn);

	if (prn) {
		property_permission *pp;
		linked_list *L = Properties__get_permissions(prn);
		LOOP_OVER_LINKED_LIST(pp, property_permission, L) {
			inference_subject *owner = pp->property_owner;
			while (owner) {
				if (owner == KindSubjects__from_kind(K_object)) return pp;
				owner = InferenceSubjects__narrowest_broader_subject(owner);
			}
		}
	}
	return NULL;
}

#line 101 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
property_permission *PropertyPermissions__grant(inference_subject *infs, property *prn,
	int allow_inheritance) {
	property_permission *new_pp = PropertyPermissions__find(infs, prn, allow_inheritance);
	if (new_pp == NULL) {
		LOGIF(PROPERTY_PROVISION, "Allowing $j to provide $Y\n", infs, prn);
		
{
#line 115 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
	new_pp = CREATE(property_permission);
	new_pp->property_owner = infs;
	new_pp->property_granted = prn;
	new_pp->where_granted = current_sentence;
	new_pp->compilation_data = RTPropertyPermissions__new_compilation_data(new_pp);
	InferenceSubjects__new_permission_granted(infs, new_pp);

}
#line 106 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
;
		
{
#line 123 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
	linked_list *L = InferenceSubjects__get_permissions(infs);
	ADD_TO_LINKED_LIST(new_pp, property_permission, L);

}
#line 107 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
;
		
{
#line 127 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
	linked_list *L = Properties__get_permissions(prn);
	ADD_TO_LINKED_LIST(new_pp, property_permission, L);

}
#line 108 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
;
		
{
#line 137 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
	for (int i=0; i<MAX_COMPILER_FEATURES; i++) new_pp->feature_pp[i] = NULL;
	PluginCalls__new_permission_notify(new_pp);

}
#line 109 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
;
	}
	return new_pp;
}

#line 151 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
property *PropertyPermissions__get_property(property_permission *pp) {
	return pp->property_granted;
}

#line 155 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
inference_subject *PropertyPermissions__get_subject(property_permission *pp) {
	return pp->property_owner;
}

#line 159 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
general_pointer PropertyPermissions__get_storage_data(property_permission *pp) {
	return pp->pp_storage_data;
}

#line 163 "inform7/knowledge-module/Chapter 4/Property Permissions.w"
parse_node *PropertyPermissions__where_granted(property_permission *pp) {
	return pp->where_granted;
}

#line 22 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
condition_of_subject *ConditionsOfSubjects__new(inference_subject *subj, int anon) {
	condition_of_subject *cos = CREATE(condition_of_subject);
	cos->condition_of = subj;
	cos->condition_anonymously_named = anon;
	return cos;
}

#line 40 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
property *ConditionsOfSubjects__parse(inference_subject *infs, wording cond_W,
	parse_node *set, int *already) {
	int anon = FALSE;
	*already = FALSE;
	if (Wordings__empty(cond_W)) {
		kind *common_kind = NULL;
		wording common_kind_setting_opt_W = EMPTY_WORDING,
			wrong_kind_opt_W = EMPTY_WORDING;
		
{
#line 61 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
	for (parse_node *option = set; option;
		option = (option->down)?(option->down->next):NULL) {
		wording opt_W = EMPTY_WORDING;
		if (Node__get_type(option) == AND_NT)
			opt_W = Node__get_text(option->down);
		else
			opt_W = Node__get_text(option);
		adjective *adj = Adjectives__parse(opt_W);
		if (adj) {
			instance *I = AdjectiveAmbiguity__has_enumerative_meaning(adj);
			kind *K = (I)?Instances__to_kind(I):NULL;
			if (common_kind == NULL) {
				common_kind = K;
				common_kind_setting_opt_W = opt_W;
			} else if (Kinds__eq(K, common_kind) == FALSE) {
				wrong_kind_opt_W = opt_W;
			}
		} else {
			wrong_kind_opt_W = opt_W;
		}
	}

}
#line 48 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
;
		if (common_kind) 
{
#line 84 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
	property *prn = Properties__property_with_same_name_as(common_kind);
	if (Wordings__nonempty(wrong_kind_opt_W)) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_kind(2, common_kind);
		Problems__quote_wording(3, common_kind_setting_opt_W);
		Problems__quote_wording(4, wrong_kind_opt_W);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_MixedExistingConstants));
		Problems__issue_problem_segment(
			"In %1, one of the values you supply as a possibility is '%3', "
			"but this already has a meaning (as %2). This might be okay if "
			"every other possibility was also %2, but '%4' isn't.");
		Problems__issue_problem_end();
	} else if (prn == NULL) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_kind(2, common_kind);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(BelievedImpossible)); 
		Problems__issue_problem_segment(
			"In %1, every value you supply as a possibility is %2. "
			"That would be okay if it were a property which is a condition "
			"of something, but it isn't.");
		Problems__issue_problem_end();
	} else {
		*already = TRUE;
		return prn;
	}

}
#line 49 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
;
		
{
#line 126 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
	int ct = 0;
	condition_of_subject *cos;
	LOOP_OVER(cos, condition_of_subject)
		if ((cos->condition_of == infs) && (cos->condition_anonymously_named))
			ct++;
	feed_t id = Feeds__begin();
	wording W2 = InferenceSubjects__get_name_text(infs);
	if (Wordings__nonempty(W2)) Feeds__feed_wording(W2);
	else Feeds__feed_text(TL_IS_6446);
	Feeds__feed_text(TL_IS_6447);
	if (ct > 0) {
		TEMPORARY_TEXT(numb)
		WRITE_TO(numb, " %d ", ct+1);
		Feeds__feed_text(numb);
		DISCARD_TEXT(numb)
	}
	cond_W = Feeds__end(id);

}
#line 50 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
;
		anon = TRUE;
	}
	
{
#line 145 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
	pcalc_prop *prop = Propositions__Abstract__to_create_something(NULL, cond_W);
	prop = Propositions__concatenate(prop,
		Propositions__Abstract__to_make_a_kind(K_value));
	Assert__true(prop, prevailing_mood);

	property *prn = ValueProperties__obtain(cond_W);
	prn->value_data->as_condition_of_subject = ConditionsOfSubjects__new(infs, anon);
	return prn;

}
#line 53 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
;
}

#line 155 "inform7/knowledge-module/Chapter 4/Conditions of Subjects.w"
inference_subject *ConditionsOfSubjects__of_what(property *prn) {
	if ((prn == NULL) || (prn->either_or_data)) return NULL;
	if (prn->value_data->as_condition_of_subject == NULL) return NULL;
	return prn->value_data->as_condition_of_subject->condition_of;
}

#line 30 "inform7/knowledge-module/Chapter 5/Inferences.w"
inference *Inferences__create_inference(inference_family *f, general_pointer data,
	int certitude) {
	PROTECTED_MODEL_PROCEDURE;
	if (f == NULL) internal_error("inference orphaned");
	if (certitude == UNKNOWN_CE) certitude = CERTAIN_CE;
	inference *new_i = CREATE(inference);
	new_i->family = f;
	new_i->data = data;
	new_i->certainty = certitude;
	new_i->inferred_from = current_sentence;
	new_i->drawn_during_stage = World__current_building_stage();
	new_i->drawn_from_elsewhere = INFERENCE_DRAWN_FROM_SOURCE;
	return new_i;
}

#line 50 "inform7/knowledge-module/Chapter 5/Inferences.w"
inference_family *Inferences__get_inference_type(inference *i) {
	return i->family;
}

#line 54 "inform7/knowledge-module/Chapter 5/Inferences.w"
parse_node *Inferences__where_inferred(inference *i) {
	return i->inferred_from;
}

#line 58 "inform7/knowledge-module/Chapter 5/Inferences.w"
int Inferences__get_certainty(inference *i) {
	return i->certainty;
}

#line 62 "inform7/knowledge-module/Chapter 5/Inferences.w"
int Inferences__during_stage(inference *i) {
	return i->drawn_during_stage;
}

#line 70 "inform7/knowledge-module/Chapter 5/Inferences.w"
void Inferences__render_impossible(inference *i) {
	i->certainty = IMPOSSIBLE_CE;
}

#line 117 "inform7/knowledge-module/Chapter 5/Inferences.w"
int Inferences__cmp(inference *i1, inference *i2) {
	if (i1 == i2) return CI_IDENTICAL;
	if (i1 == NULL) return CI_DIFFER_IN_EXISTENCE;
	if (i2 == NULL) return -CI_DIFFER_IN_EXISTENCE;
	int c = Inferences__measure_family(i1->family) -
			Inferences__measure_family(i2->family);
	if (c > 0) return CI_DIFFER_IN_FAMILY; if (c < 0) return -CI_DIFFER_IN_FAMILY;

	c = Inferences__family_specific_cmp(i1, i2); if (c != 0) return c;

	c = Inferences__measure_inf(i1) - Inferences__measure_inf(i2);
	if (c > 0) return CI_DIFFER_IN_COPY_ONLY;
	if (c < 0) return -CI_DIFFER_IN_COPY_ONLY;

	return CI_IDENTICAL;
}

#line 150 "inform7/knowledge-module/Chapter 5/Inferences.w"
int Inferences__measure_family(inference_family *F) {
	if (F) return 1 + F->allocation_id;
	return 0;
}
int Inferences__measure_property(property *P) {
	if (P) return 1 + P->allocation_id;
	return 0;
}
int Inferences__measure_inf(inference *I) {
	if (I) return 1 + I->allocation_id;
	return 0;
}
int Inferences__measure_infs(inference_subject *IS) {
	if (IS) return 1 + IS->allocation_id;
	return 0;
}
int Inferences__measure_pn(parse_node *N) {
	if (N) return 1 + N->allocation_id;
	return 0;
}

#line 185 "inform7/knowledge-module/Chapter 5/Inferences.w"
void Inferences__join_inference(inference *inf, inference_subject *infs) {
	PROTECTED_MODEL_PROCEDURE;
	if (inf == NULL) internal_error("joining null inference");
	if (infs == NULL) internal_error("joining to null inference subject");
	infs = InferenceSubjects__divert(infs);

	linked_list *SL = InferenceSubjects__get_inferences(infs);
	inference *existing;
	int insertion_point = 0;
	LOOP_OVER_LINKED_LIST(existing, inference, SL) {
		int c = Inferences__cmp(inf, existing);
		if (c == CI_IDENTICAL) internal_error("inference joined twice");
		int level_of_disagreement = abs(c);
		if (level_of_disagreement > CI_DIFFER_IN_TOPIC)
			
{
#line 217 "inform7/knowledge-module/Chapter 5/Inferences.w"
	int inf_sureness = abs(inf->certainty);
	int existing_sureness = abs(existing->certainty);
	if (existing_sureness > inf_sureness) {
		Inferences__report_inference(inf, infs, "discarded (we already know better)");
	} else if (existing_sureness < inf_sureness) {
		LinkedLists__set_entry(insertion_point, SL, inf);
		Inferences__report_inference(inf, infs, "replaced existing less certain one");
		PluginCalls__inference_drawn(inf, infs);
	} else {
		int contradiction_flag = FALSE;
		
{
#line 270 "inform7/knowledge-module/Chapter 5/Inferences.w"
	if ((existing->certainty > 0) && (inf->certainty > 0)) {
		contradiction_flag = FALSE;
		if ((level_of_disagreement == CI_DIFFER_IN_CONTENT) ||
			(level_of_disagreement == CI_DIFFER_IN_BOOLEAN_CONTENT))
			contradiction_flag = TRUE;
	}
	if ((existing->certainty > 0) && (inf->certainty < 0)) {
		contradiction_flag = TRUE;
		if ((level_of_disagreement == CI_DIFFER_IN_CONTENT) ||
			(level_of_disagreement == CI_DIFFER_IN_BOOLEAN_CONTENT))
			contradiction_flag = FALSE;
	}
	if ((existing->certainty < 0) && (inf->certainty > 0)) {
		contradiction_flag = TRUE;
		if ((level_of_disagreement == CI_DIFFER_IN_CONTENT) ||
			(level_of_disagreement == CI_DIFFER_IN_BOOLEAN_CONTENT))
			contradiction_flag = FALSE;
	}
	if ((existing->certainty < 0) && (inf->certainty < 0)) {
		contradiction_flag = FALSE;
		if (level_of_disagreement == CI_DIFFER_IN_BOOLEAN_CONTENT)
			contradiction_flag = TRUE;
	}

}
#line 227 "inform7/knowledge-module/Chapter 5/Inferences.w"
;
		if (contradiction_flag) {
			if (inf_sureness == CERTAIN_CE)
				
{
#line 295 "inform7/knowledge-module/Chapter 5/Inferences.w"
	Inferences__report_inference(inf, infs, "contradiction");
	Inferences__report_inference(existing, infs, "with");
	if (Inferences__explain_contradiction(existing, inf, level_of_disagreement, infs))
		return;
	StandardProblems__two_sentences_problem(_p_(PM_Contradiction),
		existing->inferred_from,
		"this looks like a contradiction",
		"which might be because I have misunderstood what was meant to be the subject "
		"of one or both of those sentences.");
	return;

}
#line 230 "inform7/knowledge-module/Chapter 5/Inferences.w"
;
			if ((inf_sureness == LIKELY_CE) &&
				(InferenceSubjects__get_default_certainty(infs) == LIKELY_CE))
				
{
#line 313 "inform7/knowledge-module/Chapter 5/Inferences.w"
	LinkedLists__set_entry(insertion_point, SL, inf);
	Inferences__report_inference(inf, infs, "replaced existing also only likely one");
	PluginCalls__inference_drawn(inf, infs);
	return;

}
#line 233 "inform7/knowledge-module/Chapter 5/Inferences.w"
;
			Inferences__report_inference(inf, infs, "discarded as a harmless contradiction");
		} else {
			Inferences__report_inference(inf, infs, "discarded as redundant");
		}
	}
	return;

}
#line 199 "inform7/knowledge-module/Chapter 5/Inferences.w"
;
		if (c < 0) 
{
#line 207 "inform7/knowledge-module/Chapter 5/Inferences.w"
	LinkedLists__insert(SL, insertion_point, inf);
	Inferences__report_inference(inf, infs, "drawn");
	PluginCalls__inference_drawn(inf, infs);
	return;

}
#line 200 "inform7/knowledge-module/Chapter 5/Inferences.w"
;
		insertion_point++;
	}
	
{
#line 207 "inform7/knowledge-module/Chapter 5/Inferences.w"
	LinkedLists__insert(SL, insertion_point, inf);
	Inferences__report_inference(inf, infs, "drawn");
	PluginCalls__inference_drawn(inf, infs);
	return;

}
#line 203 "inform7/knowledge-module/Chapter 5/Inferences.w"
;
}

#line 324 "inform7/knowledge-module/Chapter 5/Inferences.w"
void Inferences__report_inference(inference *inf, inference_subject *infs,
	char *what_happened) {
	LOGIF(INFERENCES, ":::: %s: $j - $I\n", what_happened, infs, inf);
}

#line 329 "inform7/knowledge-module/Chapter 5/Inferences.w"
void Inferences__log_family(inference_family *f) {
	if (f == NULL) LOG("<null inference family>");
	else LOG("%S", f->log_name);
}

#line 334 "inform7/knowledge-module/Chapter 5/Inferences.w"
void Inferences__log(inference *in) {
	if (in == NULL) { LOG("<null-inference>"); return; }
	Inferences__log_family(in->family);
	LOG("-");
	switch(in->certainty) {
		case IMPOSSIBLE_CE: LOG("Impossible "); break;
		case UNLIKELY_CE: LOG("Unlikely "); break;
		case UNKNOWN_CE: LOG("<No information> "); break;
		case LIKELY_CE: LOG("Likely "); break;
		case CERTAIN_CE: LOG("Certain "); break;
		default: LOG("<unknown-certainty>"); break;
	}
	Inferences__log_family_details(in);
}

#line 359 "inform7/knowledge-module/Chapter 5/Inferences.w"
inference_family *Inferences__new_family(text_stream *name) {
	inference_family *f = CREATE(inference_family);
	f->methods = Methods__new_set();
	f->log_name = Str__duplicate(name);
	return f;
}

#line 373 "inform7/knowledge-module/Chapter 5/Inferences.w"
void Inferences__log_family_details(inference *inf) {
	VOID_METHOD_CALL(inf->family, LOG_DETAILS_INF_MTID, inf);
}

#line 387 "inform7/knowledge-module/Chapter 5/Inferences.w"
int Inferences__family_specific_cmp(inference *inf1, inference *inf2) {
	int rv = 0;
	INT_METHOD_CALL(rv, inf1->family, COMPARE_INF_MTID, inf1, inf2);
	return rv;
}

#line 404 "inform7/knowledge-module/Chapter 5/Inferences.w"
int Inferences__explain_contradiction(inference *A, inference *B,
	int similarity, inference_subject *subj) {
	int rv = 0;
	INT_METHOD_CALL(rv, A->family, EXPLAIN_CONTRADICTION_INF_MTID, A, B, similarity, subj);
	return rv;
}

#line 12 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
void PropertyInferences__start(void) {
	property_inf = Inferences__new_family(TL_IS_6448);
	METHOD_ADD(property_inf, LOG_DETAILS_INF_MTID, PropertyInferences__log_details);
	METHOD_ADD(property_inf, COMPARE_INF_MTID, PropertyInferences__cmp);
	METHOD_ADD(property_inf, EXPLAIN_CONTRADICTION_INF_MTID,
		PropertyInferences__explain_contradiction);
}

#line 28 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
inference *PropertyInferences__new(inference_subject *subj,
	property *prn, parse_node *val) {
	PROTECTED_MODEL_PROCEDURE;
	if (prn == NULL) internal_error("null property inference");
	property_inference_data *data = CREATE(property_inference_data);
	data->inferred_property = prn;
	data->inferred_property_value = val;
	int c = prevailing_mood;
	if (c == UNKNOWN_CE) c = InferenceSubjects__get_default_certainty(subj);
	return Inferences__create_inference(property_inf,
		STORE_POINTER_property_inference_data(data), c);
}

#line 44 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
void PropertyInferences__draw(inference_subject *subj, property *prn, parse_node *val) {
	inference *i = PropertyInferences__new(subj, prn, val);
	Inferences__join_inference(i, subj);
}

#line 49 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
void PropertyInferences__draw_from_metadata(inference_subject *subj, property *prn,
	parse_node *val, int source) {
	assert_recursion_depth++;
	inference *i = PropertyInferences__new(subj, prn, val);
	i->drawn_from_elsewhere = source;
	Inferences__join_inference(i, subj);
	assert_recursion_depth--;
}

#line 58 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
void PropertyInferences__draw_negated(inference_subject *subj, property *prn, parse_node *val) {
	inference *i = PropertyInferences__new(subj, prn, val);
	i->certainty = -i->certainty;
	Inferences__join_inference(i, subj);
}

#line 67 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
void PropertyInferences__log_details(inference_family *f, inference *inf) {
	property_inference_data *data = RETRIEVE_POINTER_property_inference_data(inf->data);
	LOG("(%W)", data->inferred_property->name);
	if (data->inferred_property_value) LOG(":=$P", data->inferred_property_value);
}

#line 78 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
int PropertyInferences__cmp(inference_family *f, inference *i1, inference *i2) {
	property_inference_data *data1 = RETRIEVE_POINTER_property_inference_data(i1->data);
	property_inference_data *data2 = RETRIEVE_POINTER_property_inference_data(i2->data);
	property *pr1 = data1->inferred_property;
	property *pr2 = data2->inferred_property;
	if ((pr1) && (Properties__is_either_or(pr1)) &&
		(pr2) && (Properties__is_either_or(pr2)) &&
		((pr1 == EitherOrProperties__get_negation(pr2)) ||
		 (pr2 == EitherOrProperties__get_negation(pr1)))) pr2 = pr1;
	int c = Inferences__measure_property(pr1) - Inferences__measure_property(pr2);
	if (c > 0) return CI_DIFFER_IN_TOPIC; if (c < 0) return -CI_DIFFER_IN_TOPIC;

	c = Inferences__measure_inf(i1) - Inferences__measure_inf(i2);

	parse_node *val1 = data1->inferred_property_value;
	parse_node *val2 = data2->inferred_property_value;
	if ((data1->inferred_property != data2->inferred_property) || 
		((val1) && (val2) && (Rvalues__compare_CONSTANT(val1, val2) == FALSE))) {
		int M = CI_DIFFER_IN_CONTENT;
		if (Properties__is_either_or(pr1)) M = CI_DIFFER_IN_BOOLEAN_CONTENT;
		if (c > 0) return M;
		if (c < 0) return -M;
	}

	if (c > 0) return CI_DIFFER_IN_COPY_ONLY; if (c < 0) return -CI_DIFFER_IN_COPY_ONLY;
	return CI_IDENTICAL;
}

#line 110 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
int PropertyInferences__explain_contradiction(inference_family *f, inference *A,
	inference *B, int similarity, inference_subject *subj) {
	property_inference_data *A_data = RETRIEVE_POINTER_property_inference_data(A->data);
	property_inference_data *B_data = RETRIEVE_POINTER_property_inference_data(B->data);
	LOG("A = $I\nB = $I\n", A, B);
	current_sentence = B->inferred_from;
	if (B_data->inferred_property == P_variable_initial_value) {
		if (A->drawn_from_elsewhere == INFERENCE_DRAWN_FROM_METADATA) {
			current_sentence = B->inferred_from;
			
{
#line 199 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
		"this looks like a contradiction",
		"because it contradicts a value set by the metadata file in the "
		"materials folder for the project.");

}
#line 119 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
;
		} else if (B->drawn_from_elsewhere == INFERENCE_DRAWN_FROM_METADATA) {
			current_sentence = A->inferred_from;
			
{
#line 199 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
		"this looks like a contradiction",
		"because it contradicts a value set by the metadata file in the "
		"materials folder for the project.");

}
#line 122 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
;
		} else if (A->drawn_from_elsewhere == INFERENCE_DRAWN_FROM_DATE) {
			current_sentence = B->inferred_from;
			
{
#line 205 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
		"this looks like a contradiction",
		"because it contradicts a value set according to today's date.");

}
#line 125 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
;
		} else if (B->drawn_from_elsewhere == INFERENCE_DRAWN_FROM_DATE) {
			current_sentence = A->inferred_from;
			
{
#line 205 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
		"this looks like a contradiction",
		"because it contradicts a value set according to today's date.");

}
#line 128 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
;
		} else if (A->drawn_from_elsewhere == INFERENCE_DRAWN_FROM_IFID) {
			current_sentence = B->inferred_from;
			
{
#line 210 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
		"this looks like a contradiction",
		"because it contradicts a value set from the project's IFID, which "
		"can be set either with a 'uuid.txt' file in the project bundle, or "
		"else by using the 'Use project IFID of \"...\"' option.");

}
#line 131 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
;
		} else if (B->drawn_from_elsewhere == INFERENCE_DRAWN_FROM_IFID) {
			current_sentence = A->inferred_from;
			
{
#line 210 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
		"this looks like a contradiction",
		"because it contradicts a value set from the project's IFID, which "
		"can be set either with a 'uuid.txt' file in the project bundle, or "
		"else by using the 'Use project IFID of \"...\"' option.");

}
#line 134 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
;
		} else if (A->drawn_from_elsewhere == INFERENCE_DRAWN_FROM_COMPILER) {
			current_sentence = B->inferred_from;
			
{
#line 217 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
		"this looks like a contradiction",
		"because it contradicts a value set by the compiler itself. I am "
		"what I am.");

}
#line 137 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
;
		} else if (B->drawn_from_elsewhere == INFERENCE_DRAWN_FROM_COMPILER) {
			current_sentence = A->inferred_from;
			
{
#line 217 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
		"this looks like a contradiction",
		"because it contradicts a value set by the compiler itself. I am "
		"what I am.");

}
#line 140 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
;
		} else {
			StandardProblems__two_sentences_problem(_p_(PM_VariableContradiction),
				A->inferred_from,
				"this looks like a contradiction",
				"because the initial value of this variable seems to be being set "
				"in each of these sentences, but with a different outcome.");
		}
	} else {
		if (Properties__is_value_property(B_data->inferred_property)) {
			binary_predicate *bp =
				ValueProperties__get_stored_relation(B_data->inferred_property);
			if (bp) {
				if (Wordings__match(Node__get_text(current_sentence),
					Node__get_text(A->inferred_from))) {
					Problems__quote_source(1, current_sentence);
					Problems__quote_relation(3, bp);
					Problems__quote_subject(4, subj);
					Problems__quote_spec(5, B_data->inferred_property_value);
					Problems__quote_spec(6, A_data->inferred_property_value);
					StandardProblems__handmade_problem(Task__syntax_tree(),
						_p_(PM_RelationContradiction2));
					Problems__issue_problem_segment(
						"I'm finding a contradiction at the sentence %1, "
						"because it means I can't set up %3. "
						"On the one hand, %4 should relate to %5, but on the other "
						"hand to %6, and this is a relation which doesn't allow "
						"such clashes.");
					Problems__issue_problem_end();
				} else {
					Problems__quote_source(1, current_sentence);
					Problems__quote_source(2, A->inferred_from);
					Problems__quote_relation(3, bp);
					Problems__quote_subject(4, subj);
					Problems__quote_spec(5, B_data->inferred_property_value);
					Problems__quote_spec(6, A_data->inferred_property_value);
					StandardProblems__handmade_problem(Task__syntax_tree(),
						_p_(PM_RelationContradiction));
					Problems__issue_problem_segment(
						"I'm finding a contradiction at the sentences %1 and %2, "
						"because between them they set up rival versions of %3. "
						"On the one hand, %4 should relate to %5, but on the other "
						"hand to %6, and this is a relation which doesn't allow "
						"such clashes.");
					Problems__issue_problem_end();
				}
				return TRUE;
			}
		}
		StandardProblems__two_sentences_problem(_p_(PM_PropertyContradiction),
			A->inferred_from,
			"this looks like a contradiction",
			"because the same property seems to be being set in each of these sentences, "
			"but with a different outcome.");
	}
	return TRUE;
}

#line 225 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
property *PropertyInferences__get_property(inference *i) {
	if (i->family != property_inf) return NULL;
	property_inference_data *data = RETRIEVE_POINTER_property_inference_data(i->data);
	return data->inferred_property;
}

#line 231 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
parse_node *PropertyInferences__get_value(inference *i) {
	if (i->family != property_inf) return NULL;
	property_inference_data *data = RETRIEVE_POINTER_property_inference_data(i->data);
	return data->inferred_property_value;
}

#line 241 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
parse_node *PropertyInferences__set_value_kind(inference *i, kind *K) {
	property_inference_data *data = RETRIEVE_POINTER_property_inference_data(i->data);
	Node__set_kind_of_value(data->inferred_property_value, K);
	return data->inferred_property_value;
}

#line 255 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
int PropertyInferences__either_or_state(inference_subject *subj, property *prn) {
	if ((prn == NULL) || (subj == NULL)) return UNKNOWN_CE;
	inference_subject *k;
	property *prnbar = NULL;
	if (Properties__is_either_or(prn)) prnbar = EitherOrProperties__get_negation(prn);
	for (k = subj; k; k = InferenceSubjects__narrowest_broader_subject(k)) {
		inference *inf;
		KNOWLEDGE_LOOP(inf, k, property_inf) {
			property *known = PropertyInferences__get_property(inf);
			int c = Inferences__get_certainty(inf);
			if (known) {
				if ((prn == known) && (c != UNKNOWN_CE)) return c;
				if ((prnbar == known) && (c != UNKNOWN_CE)) return -c;
			}
		}
	}
	return UNKNOWN_CE;
}

#line 281 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
int PropertyInferences__either_or_state_without_inheritance(inference_subject *subj,
	property *prn, parse_node **where) {
	if ((prn == NULL) || (subj == NULL)) return UNKNOWN_CE;
	property *prnbar = NULL;
	if (Properties__is_either_or(prn)) prnbar = EitherOrProperties__get_negation(prn);
	inference *inf;
	KNOWLEDGE_LOOP(inf, subj, property_inf) {
		property *known = PropertyInferences__get_property(inf);
		int c = Inferences__get_certainty(inf);
		if (known) {
			if ((prn == known) && (c != UNKNOWN_CE)) {
				if (where) *where = Inferences__where_inferred(inf);
				return c;
			}
			if ((prnbar == known) && (c != UNKNOWN_CE)) {
				if (where) *where = Inferences__where_inferred(inf);
				return -c;
			}
		}
	}
	return UNKNOWN_CE;
}

#line 308 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
int PropertyInferences__has_or_can_have(inference_subject *subj, property *prn) {
	if (Properties__is_either_or(prn)) {
		int has = PropertyInferences__either_or_state(subj, prn);
		if ((has == UNKNOWN_CE) && (PropertyPermissions__find(subj, prn, TRUE))) {
			if (RTProperties__stored_in_negation(prn))
				return LIKELY_CE;
			else
				return UNLIKELY_CE;
		}
		return has;
	}
	if (PropertyPermissions__find(subj, prn, TRUE)) return LIKELY_CE;
	return UNKNOWN_CE;
}

#line 330 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
void PropertyInferences__verify_prop_states(inference_subject *subj) {
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, subj, property_inf) {
		property *prn = PropertyInferences__get_property(inf);
		parse_node *val = PropertyInferences__get_value(inf);
		kind *PK = ValueProperties__kind(prn);
		kind *VK = Specifications__to_kind(val);
		if (Kinds__compatible(VK, PK) != ALWAYS_MATCH) {
			LOG("Property value given as %u not %u\n", VK, PK);
			current_sentence = inf->inferred_from;
			Problems__quote_source(1, current_sentence);
			Problems__quote_property(2, prn);
			Problems__quote_kind(3, VK);
			Problems__quote_kind(4, PK);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_LateInferenceProblem));
			Problems__issue_problem_segment(
				"You wrote %1, but that tries to set the value of the '%2' "
				"property to %3 - which must be wrong because this property "
				"has to be %4.");
			Problems__issue_problem_end();
		}
	}
}

#line 359 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
parse_node *PropertyInferences__value_of(inference_subject *subj, property *prn) {
	return PropertyInferences__pval_reader(subj, prn, NULL, TRUE);
}

#line 363 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
parse_node *PropertyInferences__value_and_where(inference_subject *subj, property *prn,
	parse_node **where) {
	return PropertyInferences__pval_reader(subj, prn, where, TRUE);
}

#line 368 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
parse_node *PropertyInferences__value_and_where_without_inheritance(inference_subject *subj,
	property *prn, parse_node **where) {
	return PropertyInferences__pval_reader(subj, prn, where, FALSE);
}

#line 376 "inform7/knowledge-module/Chapter 5/Property Inferences.w"
parse_node *PropertyInferences__pval_reader(inference_subject *subj,
	property *prn, parse_node **where, int inherit) {
	if ((prn == NULL) || (subj == NULL)) return NULL;
	inference_subject *k;
	for (k = subj; k; k = (inherit)?InferenceSubjects__narrowest_broader_subject(k):NULL) {
		inference *inf;
		POSITIVE_KNOWLEDGE_LOOP(inf, k, property_inf) {
			property *known = PropertyInferences__get_property(inf);
			if (known == prn) {
				if (where) *where = Inferences__where_inferred(inf);
				return PropertyInferences__get_value(inf);
			}
		}
	}
	return NULL;
}

#line 18 "inform7/knowledge-module/Chapter 5/Indefinite Appearance.w"
void Properties__Appearance__infer(inference_subject *infs, parse_node *spec) {
	inference *inf;
	KNOWLEDGE_LOOP(inf, infs, property_inf)
		if (PropertyInferences__get_property(inf) == P_indefinite_appearance_text)
			
{
#line 35 "inform7/knowledge-module/Chapter 5/Indefinite Appearance.w"
	StandardProblems__infs_contradiction_problem(_p_(PM_TwoAppearances),
		Inferences__where_inferred(inf), current_sentence, infs,
		"seems to have two different descriptions",
		"perhaps because you intended the second description to apply to something "
		"mentioned in between, but declared it in such a way that it was never the "
		"subject of an assertion. For instance, 'The Forest Clearing is northeast of "
		"the Woods.' makes the Forest Clearing the current room being discussed, but "
		"'Northeast of the Woods is the Forest Clearing.' leaves the room under "
		"discussion unchanged, because the Forest Clearing is not the subject of "
		"the sentence.");
	return;

}
#line 22 "inform7/knowledge-module/Chapter 5/Indefinite Appearance.w"
;

	prevailing_mood = CERTAIN_CE;
	if ((KindSubjects__to_kind(infs)) &&
		(InferenceSubjects__is_within(infs, KindSubjects__from_kind(K_object))))
		prevailing_mood = LIKELY_CE;
	ValueProperties__assert(P_indefinite_appearance_text, infs, spec, prevailing_mood);
}

#line 56 "inform7/knowledge-module/Chapter 5/Indefinite Appearance.w"
void Properties__Appearance__reallocate(inference_subject *infs) {
	inference *inf;
	KNOWLEDGE_LOOP(inf, infs, property_inf) {
		if (PropertyInferences__get_property(inf) == P_indefinite_appearance_text) {
			parse_node *txt = PropertyInferences__get_value(inf);
			current_sentence = Inferences__where_inferred(inf);
			if (PluginCalls__default_appearance(infs, txt) == FALSE) {
				if ((P_description) &&
					(PropertyPermissions__find(infs, P_description, TRUE))) {
					ValueProperties__assert(P_description, infs, txt, CERTAIN_CE);
				} else StandardProblems__inference_problem(_p_(PM_IndefiniteTextMeaningless),
					infs, inf, "is not allowed",
					"i.e., you can't write a double-quoted piece of text as a "
					"sentence all by itself here. Some kinds or kinds of value "
					"are allowed this - objects and scenes, for instance - but "
					"most are not. (They would need to provide a 'description' "
					"property.)");
			}
		}
	}
}

#line 14 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
void RelationInferences__start(void) {
	relation_inf = Inferences__new_family(TL_IS_6449);
	METHOD_ADD(relation_inf, LOG_DETAILS_INF_MTID, RelationInferences__log_details);
	METHOD_ADD(relation_inf, COMPARE_INF_MTID, RelationInferences__cmp);
}

#line 33 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
inference *RelationInferences__new(inference_subject *subj0,
	inference_subject *subj1, parse_node *val0, parse_node *val1) {
	PROTECTED_MODEL_PROCEDURE;
	relation_inference_data *data = CREATE(relation_inference_data);
	data->terms_as_subjects[0] = InferenceSubjects__divert(subj0);
	data->terms_as_subjects[1] = InferenceSubjects__divert(subj1);
	data->terms_as_values[0] = val0;
	data->terms_as_values[1] = val1;
	return Inferences__create_inference(relation_inf,
		STORE_POINTER_relation_inference_data(data), prevailing_mood);
}

#line 48 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
void RelationInferences__draw(binary_predicate *bp,
	inference_subject *subj0, inference_subject *subj1) {
	inference *i = RelationInferences__new(subj0, subj1, NULL, NULL);
	Inferences__join_inference(i, RelationSubjects__from_bp(bp));
}

#line 54 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
void RelationInferences__draw_spec(binary_predicate *bp,
	parse_node *val0, parse_node *val1) {
	if ((val0 == NULL) || (val1 == NULL)) internal_error("malformed value relation");
	inference *i = RelationInferences__new(NULL, NULL, val0, val1);
	Inferences__join_inference(i, RelationSubjects__from_bp(bp));
}

#line 64 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
void RelationInferences__log_details(inference_family *f, inference *inf) {
	relation_inference_data *data = RETRIEVE_POINTER_relation_inference_data(inf->data);
	if (data->terms_as_subjects[0]) LOG("-1:$j", data->terms_as_subjects[0]);
	if (data->terms_as_subjects[1]) LOG("-2:$j", data->terms_as_subjects[1]);
	if (data->terms_as_values[0]) LOG("-s1:$P", data->terms_as_values[0]);
	if (data->terms_as_values[1]) LOG("-s2:$P", data->terms_as_values[1]);
}

#line 80 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
int RelationInferences__cmp(inference_family *f, inference *i1, inference *i2) {
	relation_inference_data *data1 = RETRIEVE_POINTER_relation_inference_data(i1->data);
	relation_inference_data *data2 = RETRIEVE_POINTER_relation_inference_data(i2->data);

	int c = Inferences__measure_infs(data1->terms_as_subjects[1]) -
			Inferences__measure_infs(data2->terms_as_subjects[1]);
	if (c > 0) return CI_DIFFER_IN_TOPIC; if (c < 0) return -CI_DIFFER_IN_TOPIC;
	c = Inferences__measure_infs(data1->terms_as_subjects[0]) -
		Inferences__measure_infs(data2->terms_as_subjects[0]);
	if (c > 0) return CI_DIFFER_IN_TOPIC; if (c < 0) return -CI_DIFFER_IN_TOPIC;
	c = Inferences__measure_pn(data1->terms_as_values[1]) -
		Inferences__measure_pn(data2->terms_as_values[1]);
	if (c > 0) return CI_DIFFER_IN_TOPIC; if (c < 0) return -CI_DIFFER_IN_TOPIC;
	c = Inferences__measure_pn(data1->terms_as_values[0]) -
		Inferences__measure_pn(data2->terms_as_values[0]);
	if (c > 0) return CI_DIFFER_IN_TOPIC; if (c < 0) return -CI_DIFFER_IN_TOPIC;

	c = Inferences__measure_inf(i1) - Inferences__measure_inf(i2);
	if (c > 0) return CI_DIFFER_IN_COPY_ONLY; if (c < 0) return -CI_DIFFER_IN_COPY_ONLY;
	return CI_IDENTICAL;
}

#line 105 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
void RelationInferences__get_term_subjects(inference *i,
	inference_subject **subj1, inference_subject **infs2) {
	if ((i == NULL) || (i->family != relation_inf)) internal_error("not a relation inf");
	relation_inference_data *data = RETRIEVE_POINTER_relation_inference_data(i->data);
	if (subj1) *subj1 = data->terms_as_subjects[0];
	if (infs2) *infs2 = data->terms_as_subjects[1];
}

#line 113 "inform7/knowledge-module/Chapter 5/Relation Inferences.w"
void RelationInferences__get_term_specs(inference *i,
	parse_node **val1, parse_node **spec2) {
	if ((i == NULL) || (i->family != relation_inf)) internal_error("not a relation inf");
	relation_inference_data *data = RETRIEVE_POINTER_relation_inference_data(i->data);
	if (val1) *val1 = data->terms_as_values[0];
	if (spec2) *spec2 = data->terms_as_values[1];
}

#line 19 "inform7/knowledge-module/Chapter 5/The Model World.w"
int current_model_world_stage = 0; 

#line 21 "inform7/knowledge-module/Chapter 5/The Model World.w"
void World__ask_plugins_at_stage(int S) {
	if (S != current_model_world_stage + 1) internal_error("Stage mistimed");
	current_model_world_stage = S;
	PluginCalls__complete_model(S);
}

#line 27 "inform7/knowledge-module/Chapter 5/The Model World.w"
int World__current_building_stage(void) {
	return current_model_world_stage;
}

#line 45 "inform7/knowledge-module/Chapter 5/The Model World.w"
void World__deduce_object_instance_kinds(void) {
	World__ask_plugins_at_stage(WORLD_STAGE_I);
}

#line 59 "inform7/knowledge-module/Chapter 5/The Model World.w"
void World__stages_II_and_III(void) {
	inference_subject *infs;
	LOOP_OVER(infs, inference_subject) {
		InferenceSubjects__complete_model(infs);
		Properties__Appearance__reallocate(infs);
	}
	LOOP_OVER(infs, inference_subject)
		Assertions__Implications__consider_all(infs);
	World__ask_plugins_at_stage(WORLD_STAGE_II);
	World__ask_plugins_at_stage(WORLD_STAGE_III);
	additional_property_set *set;
	LOOP_OVER(set, additional_property_set) {
		text_stream *O = set->owner_name;
		wording W = Feeds__feed_text(O);
		if (Preform__parse_nt_against_word_range(k_kind_NTM, W, NULL, NULL)) {
			kind *K = most_recent_result_p;
			additional_property *ap;
			LOOP_OVER_LINKED_LIST(ap, additional_property, set->properties) {
				property *P;
				if (ap->attr) P = EitherOrProperties__new_nameless(ap->property_name);
				else P = ValueProperties__new_nameless(ap->property_name, K_value);
				inter_pair val = InterValuePairs__number_from_I6_notation(ap->value_text, NULL);
				if (InterValuePairs__is_undef(val)) {
					Problems__quote_stream(1, O);
					Problems__quote_stream(2, ap->property_name);
					Problems__quote_stream(3, ap->value_text);
					StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
					Problems__issue_problem_segment(
						"A Neptune file inside one of the kits you're using says "
						"that the kind '%1' should have the Inter-level property '%2' "
						"set to '%3', but I can't read that value.");
					Problems__issue_problem_end();
				}
				int V = (int) InterValuePairs__to_number(val);
				if (ap->attr) {
					int parity = TRUE;
					if (V == 0) parity = FALSE;
					EitherOrProperties__assert(P, KindSubjects__from_kind(K), parity, LIKELY_CE);
				} else {
					parse_node *R = Rvalues__from_int(V, EMPTY_WORDING);
					ValueProperties__assert(P, KindSubjects__from_kind(K), R, CERTAIN_CE);
				}
			}
		} else {
			Problems__quote_stream(1, O);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
			Problems__issue_problem_segment(
				"A Neptune file inside one of the kits you're using says "
				"that the kind '%1' should have certain Inter-level properties, "
				"but no such kind seems to exist.");
			Problems__issue_problem_end();
		}
	}
}

#line 120 "inform7/knowledge-module/Chapter 5/The Model World.w"
void World__stage_IV(void) {
	inference_subject *infs;
	LOOP_OVER(infs, inference_subject) {
		InferenceSubjects__check_model(infs);
		
{
#line 153 "inform7/knowledge-module/Chapter 5/The Model World.w"
	inference *inf;
	KNOWLEDGE_LOOP(inf, infs, property_inf) {
		property *prn = PropertyInferences__get_property(inf);
		if (Wordings__nonempty(prn->name))
			if (PropertyPermissions__find(infs, prn, TRUE) == NULL)
				StandardProblems__inference_problem(_p_(PM_PropertyNotPermitted),
					infs, inf, "is not allowed to exist",
					"because you haven't said it is. What properties something can "
					"have depends on what kind of thing it is: see the Index for "
					"details.");
	}

}
#line 124 "inform7/knowledge-module/Chapter 5/The Model World.w"
;
		
{
#line 170 "inform7/knowledge-module/Chapter 5/The Model World.w"
	inference *narrow;
	KNOWLEDGE_LOOP(narrow, infs, property_inf) {
		if (Inferences__during_stage(narrow) == 0) {
			property *prn = PropertyInferences__get_property(narrow);
			int sign = 1;
			if (Inferences__get_certainty(narrow) < 0) sign = -1;
			
{
#line 187 "inform7/knowledge-module/Chapter 5/The Model World.w"
	inference_subject *boss = InferenceSubjects__narrowest_broader_subject(infs);
	while (boss) {
		inference *wide;
		KNOWLEDGE_LOOP(wide, boss, property_inf)
			if (Inferences__during_stage(wide) == 0)
				if (prn == PropertyInferences__get_property(wide))
					
{
#line 207 "inform7/knowledge-module/Chapter 5/The Model World.w"
	int abcw = Inferences__get_certainty(wide); if (abcw < 0) abcw = -abcw;
	if (abcw == CERTAIN_CE) {
		int clash = FALSE;
		int wide_sign = 1; if (Inferences__get_certainty(wide) < 0) wide_sign = -1;
		if (Properties__is_either_or(prn) == FALSE) {
			parse_node *narrow_val = PropertyInferences__get_value(narrow);
			parse_node *wide_val = PropertyInferences__get_value(wide);
			if (Rvalues__compare_CONSTANT(narrow_val, wide_val) == FALSE) {
				LOG("Clash of $P and $P\n  $I\n  $I\n",
					narrow_val, wide_val, narrow, wide);
				clash = TRUE;
			}
		}
		if (sign != wide_sign) clash = (clash)?FALSE:TRUE;
		if (clash) {
			int abcn = Inferences__get_certainty(narrow); if (abcn < 0) abcn = -abcn;
			if (abcn == CERTAIN_CE)
				 
{
#line 231 "inform7/knowledge-module/Chapter 5/The Model World.w"
	LOG("Checking infs $j compatible with infs $j for property $Y:\n  $I\n  $I\n",
		infs, boss, prn, narrow, wide);
	StandardProblems__infs_contradiction_problem(_p_(PM_InstanceContradiction),
		Inferences__where_inferred(narrow), Inferences__where_inferred(wide), infs,
		"therefore has to have two contradictory states of the same property at once",
		"which is impossible. When a kind's definition says that something is 'always' "
		"true, there is no way to override that for particular things of the kind.");

}
#line 224 "inform7/knowledge-module/Chapter 5/The Model World.w"

			else
				Inferences__render_impossible(narrow);
		}
	}

}
#line 193 "inform7/knowledge-module/Chapter 5/The Model World.w"
;
		boss = InferenceSubjects__narrowest_broader_subject(boss);
	}

}
#line 176 "inform7/knowledge-module/Chapter 5/The Model World.w"
;
			if ((Properties__is_either_or(prn)) &&
				(EitherOrProperties__get_negation(prn))) {
				prn = EitherOrProperties__get_negation(prn);
				sign = -sign;
				
{
#line 187 "inform7/knowledge-module/Chapter 5/The Model World.w"
	inference_subject *boss = InferenceSubjects__narrowest_broader_subject(infs);
	while (boss) {
		inference *wide;
		KNOWLEDGE_LOOP(wide, boss, property_inf)
			if (Inferences__during_stage(wide) == 0)
				if (prn == PropertyInferences__get_property(wide))
					
{
#line 207 "inform7/knowledge-module/Chapter 5/The Model World.w"
	int abcw = Inferences__get_certainty(wide); if (abcw < 0) abcw = -abcw;
	if (abcw == CERTAIN_CE) {
		int clash = FALSE;
		int wide_sign = 1; if (Inferences__get_certainty(wide) < 0) wide_sign = -1;
		if (Properties__is_either_or(prn) == FALSE) {
			parse_node *narrow_val = PropertyInferences__get_value(narrow);
			parse_node *wide_val = PropertyInferences__get_value(wide);
			if (Rvalues__compare_CONSTANT(narrow_val, wide_val) == FALSE) {
				LOG("Clash of $P and $P\n  $I\n  $I\n",
					narrow_val, wide_val, narrow, wide);
				clash = TRUE;
			}
		}
		if (sign != wide_sign) clash = (clash)?FALSE:TRUE;
		if (clash) {
			int abcn = Inferences__get_certainty(narrow); if (abcn < 0) abcn = -abcn;
			if (abcn == CERTAIN_CE)
				 
{
#line 231 "inform7/knowledge-module/Chapter 5/The Model World.w"
	LOG("Checking infs $j compatible with infs $j for property $Y:\n  $I\n  $I\n",
		infs, boss, prn, narrow, wide);
	StandardProblems__infs_contradiction_problem(_p_(PM_InstanceContradiction),
		Inferences__where_inferred(narrow), Inferences__where_inferred(wide), infs,
		"therefore has to have two contradictory states of the same property at once",
		"which is impossible. When a kind's definition says that something is 'always' "
		"true, there is no way to override that for particular things of the kind.");

}
#line 224 "inform7/knowledge-module/Chapter 5/The Model World.w"

			else
				Inferences__render_impossible(narrow);
		}
	}

}
#line 193 "inform7/knowledge-module/Chapter 5/The Model World.w"
;
		boss = InferenceSubjects__narrowest_broader_subject(boss);
	}

}
#line 181 "inform7/knowledge-module/Chapter 5/The Model World.w"
;
			}
		}
	}

}
#line 125 "inform7/knowledge-module/Chapter 5/The Model World.w"
;
		
{
#line 250 "inform7/knowledge-module/Chapter 5/The Model World.w"
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, infs, relation_inf) {
		binary_predicate *bp = RelationSubjects__to_bp(infs);
		inference_subject *left_infs = NULL;
		inference_subject *right_infs = NULL;
		RelationInferences__get_term_subjects(inf, &left_infs, &right_infs);
		instance *left_instance = InstanceSubjects__to_instance(left_infs);
		instance *right_instance = InstanceSubjects__to_instance(right_infs);
		kind *left_kind = Instances__to_kind(left_instance);
		kind *right_kind = Instances__to_kind(right_instance);
		kind *left_needed_kind = BinaryPredicates__term_kind(bp, 0);
		kind *right_needed_kind = BinaryPredicates__term_kind(bp, 1);
		if ((left_instance) && (Kinds__conforms_to(left_kind, left_needed_kind) == FALSE)) {
			current_sentence = Inferences__where_inferred(inf);
			Problems__quote_source(1, current_sentence);
			Problems__quote_object(2, left_instance);
			Problems__quote_kind(3, left_kind);
			Problems__quote_kind(4, left_needed_kind);
			Problems__quote_kind(5, right_needed_kind);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_LateLeftTermWrongKind));
			Problems__issue_problem_segment(
				"You wrote %1, but I think the kind of %2 is %3, and not %4, "
				"which is what this relationship would need it to be. (It "
				"relates %4 to %5.)");
			Problems__issue_problem_end();
		}
		if ((right_instance) && (Kinds__conforms_to(right_kind, right_needed_kind) == FALSE)) {
			current_sentence = Inferences__where_inferred(inf);
			Problems__quote_source(1, current_sentence);
			Problems__quote_object(2, right_instance);
			Problems__quote_kind(3, right_kind);
			Problems__quote_kind(4, left_needed_kind);
			Problems__quote_kind(5, right_needed_kind);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_LateRightTermWrongKind));
			Problems__issue_problem_segment(
				"You wrote %1, but I think the kind of %2 is %3, and not %5, "
				"which is what this relationship would need it to be. (It "
				"relates %4 to %5.)");
			Problems__issue_problem_end();
		}
	}

}
#line 126 "inform7/knowledge-module/Chapter 5/The Model World.w"
;
	}
	World__ask_plugins_at_stage(WORLD_STAGE_IV);
}

#line 304 "inform7/knowledge-module/Chapter 5/The Model World.w"
void World__stage_V(void) {
	World__ask_plugins_at_stage(WORLD_STAGE_V);
}

#line 13 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
void Naming__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(PRODUCTION_LINE_PLUG, Naming__production_line);
	PluginCalls__plug(NEW_PROPERTY_NOTIFY_PLUG, Naming__naming_new_property_notify);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, Naming__naming_complete_model);
#pragma clang diagnostic pop
}

#line 22 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int Naming__production_line(int stage, int debugging, stopwatch_timer *sequence_timer) {
	if (stage == INTER5_CSEQ) {
		BENCH(ShortNames__compile_cap_short_name);
	}
	return FALSE;
}

#line 32 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
property *P_article = NULL;
property *P_plural_named = NULL;
property *P_proper_named = NULL;
property *P_printed_name = NULL;
property *P_printed_plural_name = NULL;
property *P_privately_named = NULL;
property *P_adaptive_text_viewpoint = NULL;
property *P_neuter = NULL;
property *P_female = NULL;

#line 42 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int notable_naming_properties_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 61 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int Naming__naming_new_property_notify(property *prn) {
	if (Preform__parse_nt_against_word_range(notable_naming_properties_NTM, prn->name, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: P_article = prn; break;
			case 1: P_plural_named = prn; break;
			case 2: P_proper_named = prn; break;
			case 3: P_printed_name = prn; break;
			case 4: P_printed_plural_name = prn; break;
			case 5: RTProperties__dont_show_in_index(prn); break;
			case 6: P_privately_named = prn;
				RTProperties__dont_show_in_index(prn); break;
			case 7: P_adaptive_text_viewpoint = prn;
				RTProperties__dont_show_in_index(prn); break;
			case 8: P_neuter = prn; break;
			case 9: P_female = prn; break;
		}
	}
	return FALSE;
}

#line 86 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
void Naming__now_has_proper_name(inference_subject *infs) {
	instance *wto = InstanceSubjects__to_object_instance(infs);
	if (wto) Naming__object_now_has_proper_name(wto);
}

#line 91 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
void Naming__object_now_has_proper_name(instance *I) {
	if (P_proper_named)
		EitherOrProperties__assert(P_proper_named,
			Instances__as_subject(I), TRUE, LIKELY_CE);
}

#line 97 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
void Naming__object_now_has_plural_name(instance *I) {
	if (P_plural_named)
		EitherOrProperties__assert(P_plural_named,
			Instances__as_subject(I), TRUE, LIKELY_CE);
}

#line 112 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
parse_node *text_of_word_the = NULL;
void Naming__object_takes_definite_article(inference_subject *subj) {
	if (text_of_word_the == NULL)
		text_of_word_the = Rvalues__from_wording(Feeds__feed_C_string(U"\"the\""));
	ValueProperties__assert(P_article, subj, text_of_word_the, LIKELY_CE);
}

#line 124 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
void Naming__transfer_details(inference_subject *from, inference_subject *to) {
	instance *wto = InstanceSubjects__to_object_instance(to);
	if (wto) {
		if (PropertyInferences__either_or_state(from, P_proper_named) > 0)
			Naming__now_has_proper_name(to);
		parse_node *art = PropertyInferences__value_of(from, P_article);
		if (art) ValueProperties__assert(P_article, to, art, LIKELY_CE);
	}
}

#line 134 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
instance *Naming__object_this_is_named_after(instance *I) {
	return InstanceSubjects__to_object_instance(
		Assertions__Assemblies__what_this_is_named_after(
			Instances__as_subject(I)));
}

#line 145 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int Naming__object_is_privately_named(instance *I) {
	int certainty = PropertyInferences__either_or_state(
		Instances__as_subject(I), P_privately_named);
	if (certainty > 0) return TRUE;
	if (certainty < 0) return FALSE;
	return NOT_APPLICABLE;
}

#line 158 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int Naming__naming_complete_model(int stage) {
	if (stage == WORLD_STAGE_III) 
{
#line 167 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	kind *K;
	LOOP_OVER_BASE_KINDS(K)
		if (Kinds__Behaviour__is_subkind_of_object(K)) {
			wording W = Kinds__Behaviour__get_name_in_play(K, FALSE,
				Projects__get_language_of_play(Task__project()));
			wording PW = Kinds__Behaviour__get_name_in_play(K, TRUE,
				Projects__get_language_of_play(Task__project()));
			inference_subject *subj = KindSubjects__from_kind(K);
			
{
#line 201 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	LOOP_THROUGH_WORDING(j, W) {
		if (Lexer__word(j) == COMMA_V) {
			StandardProblems__subject_creation_problem(_p_(PM_CommaInName),
				subj,
				"has a comma in its name",
				"which is forbidden. Perhaps you used a comma in "
				"punctuating a sentence? Inform generally doesn't "
				"like this because it reserves commas for specific "
				"purposes such as dividing rules or 'if' phrases.");
			break;
		}
		if (Vocabulary__test_flags(j, TEXT_MC+TEXTWITHSUBS_MC)) {
			StandardProblems__subject_creation_problem(_p_(BelievedImpossible),
				subj,
				"has some double-quoted text in its name",
				"which is forbidden. Perhaps something odd happened "
				"to do with punctuation between sentences? Or perhaps "
				"you really do need the item to be described with "
				"literal quotation marks on screen when the player "
				"sees it. If so, try giving it a printed name: perhaps "
				"'The printed name of Moby Dick is \"'Moby Dick'\".'");
			break;
		}
	}

}
#line 175 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;
			
{
#line 321 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	if ((Kinds__Behaviour__is_object_of_kind(K, K_room) == FALSE) &&
		(Kinds__eq(K, K_thing) == FALSE) &&
		(PropertyInferences__value_and_where_without_inheritance(
			subj, P_printed_plural_name, NULL) == NULL)) {
		if (Wordings__nonempty(PW)) {
			text_stream *textual_value = Str__new();
			Naming__compose_words_to_I6_naming_text(textual_value, PW, FALSE, TRUE);
			ValueProperties__assert(P_printed_plural_name, subj,
				Rvalues__from_unescaped_wording(Feeds__feed_text(textual_value)), CERTAIN_CE);
		}
	}

}
#line 176 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;
		}
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		wording W = Instances__get_name_in_play(I, FALSE);
		inference_subject *subj = Instances__as_subject(I);
		int this_is_a_room = Spatial__object_is_a_room(I);
		int this_has_a_printed_name = Naming__look_for_printed_name(subj);
		int this_is_named_for_something_with_a_printed_name = FALSE;
		if (Naming__object_this_is_named_after(I))
			if (Naming__look_for_printed_name(
				Instances__as_subject(Naming__object_this_is_named_after(I))))
				this_is_named_for_something_with_a_printed_name = TRUE;
		
{
#line 201 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	LOOP_THROUGH_WORDING(j, W) {
		if (Lexer__word(j) == COMMA_V) {
			StandardProblems__subject_creation_problem(_p_(PM_CommaInName),
				subj,
				"has a comma in its name",
				"which is forbidden. Perhaps you used a comma in "
				"punctuating a sentence? Inform generally doesn't "
				"like this because it reserves commas for specific "
				"purposes such as dividing rules or 'if' phrases.");
			break;
		}
		if (Vocabulary__test_flags(j, TEXT_MC+TEXTWITHSUBS_MC)) {
			StandardProblems__subject_creation_problem(_p_(BelievedImpossible),
				subj,
				"has some double-quoted text in its name",
				"which is forbidden. Perhaps something odd happened "
				"to do with punctuation between sentences? Or perhaps "
				"you really do need the item to be described with "
				"literal quotation marks on screen when the player "
				"sees it. If so, try giving it a printed name: perhaps "
				"'The printed name of Moby Dick is \"'Moby Dick'\".'");
			break;
		}
	}

}
#line 189 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;
		if (this_has_a_printed_name == FALSE) 
{
#line 227 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	if (this_has_a_printed_name == FALSE) {
		wording W = Instances__get_name_in_play(I, FALSE);
		if (Wordings__empty(W)) {
			kind *k = Instances__to_kind(I);
			W = Kinds__Behaviour__get_name_in_play(k, FALSE,
				Projects__get_language_of_play(Task__project()));
		}
		int begins_with_lower_case = FALSE;
		if (Wordings__nonempty(W)) {
			inchar32_t *p = Lexer__word_raw_text(Wordings__first_wn(W));
			if (Characters__islower(p[0])) begins_with_lower_case = TRUE;
		}
		
{
#line 246 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	inter_name *faux = NULL;
	text_stream *textual_value = Str__new();

	if (this_is_named_for_something_with_a_printed_name)
		
{
#line 309 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	faux = ShortNames__iname_for_short_name_fn(I, subj, FALSE);

}
#line 250 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"

	else 
{
#line 295 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	Naming__compose_words_to_I6_naming_text(textual_value, W, FALSE,
		(this_is_a_room)?FALSE:TRUE);

}
#line 251 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;

	if (faux)
		ValueProperties__assert(P_printed_name, subj,
			Rvalues__from_iname(faux), CERTAIN_CE);
	else
		ValueProperties__assert(P_printed_name, subj,
			Rvalues__from_unescaped_wording(Feeds__feed_text(textual_value)), CERTAIN_CE);

}
#line 239 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;
		
{
#line 266 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	inter_name *faux = NULL;
	int set_csn = TRUE;
	text_stream *textual_value = Str__new();
	if (this_is_named_for_something_with_a_printed_name) {
		
{
#line 312 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	faux = ShortNames__iname_for_short_name_fn(I, subj, TRUE);

}
#line 270 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"

	} else {
		if ((PropertyInferences__either_or_state(subj, P_proper_named) > 0)
			&& (begins_with_lower_case))
			
{
#line 299 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	Naming__compose_words_to_I6_naming_text(textual_value, W, TRUE,
		(this_is_a_room)?FALSE:TRUE);

}
#line 274 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"

		else set_csn = FALSE;
	}
	if (set_csn) {
		property *prn = ShortNames__cap_short_name_property();
		if (faux)
			ValueProperties__assert(prn, subj,
				Rvalues__from_iname(faux), CERTAIN_CE);
		else
			ValueProperties__assert(prn, subj,
				Rvalues__from_unescaped_wording(Feeds__feed_text(textual_value)), CERTAIN_CE);
	}

}
#line 240 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;
	}

}
#line 190 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;
		if (Projects__get_language_of_play(Task__project()) != DefaultLanguage__get(NULL))
			
{
#line 336 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
	parse_node *spec = PropertyInferences__value_of(subj, P_grammatical_gender);
	if (spec) {
		int g = Annotations__read_int(spec, constant_enumeration_ANNOT);
		switch (g) {
			case NEUTER_GENDER:
				if (PropertyPermissions__grant(subj, P_neuter, TRUE))
					EitherOrProperties__assert(P_neuter, subj, TRUE, LIKELY_CE);
				break;
			case MASCULINE_GENDER:
				if (PropertyPermissions__grant(subj, P_female, TRUE))
					EitherOrProperties__assert(P_female, subj, FALSE, LIKELY_CE);
				break;
			case FEMININE_GENDER:
				if (PropertyPermissions__grant(subj, P_female, TRUE))
					EitherOrProperties__assert(P_female, subj, TRUE, LIKELY_CE);
				break;
		}
	}

}
#line 192 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;
	}

}
#line 159 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
;
	return FALSE;
}

#line 362 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int Naming__look_for_printed_name(inference_subject *subj) {
	inference_subject *check;
	for (check = subj; check; check = InferenceSubjects__narrowest_broader_subject(check)) {
		inference *inf;
		POSITIVE_KNOWLEDGE_LOOP(inf, check, property_inf)
			if (Inferences__during_stage(inf) == 0)
				if (PropertyInferences__get_property(inf) == P_printed_name)
					return TRUE;
	}
	return FALSE;
}

#line 378 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
void Naming__compose_words_to_I6_naming_text(OUTPUT_STREAM, wording W, int cap,
	int your_flag) {
	WRITE("\"");
	if (Wordings__nonempty(W)) {
		LOOP_THROUGH_WORDING(j, W) {
			int your_here = Preform__parse_nt_against_word_range(possessive_second_person_NTM, Wordings__one_word(j), NULL, NULL);
			inchar32_t *p = Lexer__word_raw_text(j);
			if (cap) {
				if ((j==Wordings__first_wn(W)) && (your_here) && (your_flag)) {
					PUT(Characters__toupper(p[0]));
					TranscodeText__from_wide_string(OUT, p+1, CT_RAW);
				} else if (j==Wordings__first_wn(W)) {
					TranscodeText__from_wide_string(OUT, p, CT_RAW + CT_CAPITALISE);
				} else {
					TranscodeText__from_wide_string(OUT, p, CT_RAW);
				}
			} else {
				if ((j==Wordings__first_wn(W)) && (your_here) && (your_flag)) {
					PUT(Characters__tolower(p[0]));
					TranscodeText__from_wide_string(OUT, p+1, CT_RAW);
				} else TranscodeText__from_wide_string(OUT, p, CT_RAW);
			}
			if (j<Wordings__last_wn(W)) WRITE(" ");
		}
	} else {
		if (cap) WRITE("Object"); else WRITE("object");
	}
	WRITE("\"");
}

#line 422 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int Naming__adaptive_person(inform_language *L) {
	int C = Naming__adaptive_combination(L);
	if (C < 0) return -1;
	return C % NO_KNOWN_PERSONS;
}

#line 428 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int Naming__adaptive_number(inform_language *L) {
	int C = Naming__adaptive_combination(L);
	if (C < 0) return -1;
	return C / NO_KNOWN_PERSONS;
}

#line 434 "inform7/knowledge-module/Chapter 5/The Naming Thicket.w"
int Naming__adaptive_combination(inform_language *L) {
	if (L->adaptive_person >= 0) return L->adaptive_person;
	if ((L->adaptive_person == -1) && (P_adaptive_text_viewpoint)) {
		instance *I = L->nl_instance;
		parse_node *val = PropertyInferences__value_of(
			Instances__as_subject(I), P_adaptive_text_viewpoint);
		if (Node__is(val, CONSTANT_NT)) {
			instance *V = Node__get_constant_instance(val);
			L->adaptive_person = Instances__get_numerical_value(V)-1;
		}
	}
	return L->adaptive_person;
}
