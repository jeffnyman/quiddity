/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 333 "inform7/imperative-module/Chapter 3/Local Variables.w"
nonterminal *existing_local_name_NTM = NULL;

#line 394 "inform7/imperative-module/Chapter 3/Local Variables.w"
nonterminal *new_calling_NTM = NULL;

#line 398 "inform7/imperative-module/Chapter 3/Local Variables.w"
nonterminal *new_calling_unarticled_NTM = NULL;

#line 256 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
nonterminal *inline_bracing_source_text_NTM = NULL;

#line 265 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
nonterminal *name_local_to_inline_stack_frame_NTM = NULL;

#line 23 "inform7/imperative-module/Chapter 1/Imperative Module.w"
COMPILE_WRITER(parse_node *, InvocationLists__log)
COMPILE_WRITER(parse_node *, Invocations__log)
COMPILE_WRITER(id_type_data *, IDTypeData__log)
COMPILE_WRITER(local_variable *, LocalVariables__log)
COMPILE_WRITER(id_body *, ImperativeDefinitions__log_body)

#line 29 "inform7/imperative-module/Chapter 1/Imperative Module.w"
void ImperativeModule__start(void) {
	Writers__register_writer('L', &LocalVariables__writer);
	REGISTER_WRITER('E', InvocationLists__log);
	REGISTER_WRITER('e', Invocations__log);
	REGISTER_WRITER('h', IDTypeData__log);
	REGISTER_WRITER('k', LocalVariables__log);
	REGISTER_WRITER('R', ImperativeDefinitions__log_body);
	Memory__reason_name(INV_LIST_MREASON, "lists for type-checking invocations");
	Log__declare_aspect(DESCRIPTION_COMPILATION_DA, U"description compilation", FALSE, FALSE);
	Log__declare_aspect(EXPRESSIONS_DA, U"expressions", FALSE, FALSE);
	Log__declare_aspect(LOCAL_VARIABLES_DA, U"local variables", FALSE, FALSE);
	Log__declare_aspect(PHRASE_COMPARISONS_DA, U"phrase comparisons", FALSE, FALSE);
	Log__declare_aspect(PHRASE_COMPILATION_DA, U"phrase compilation", FALSE, FALSE);
	Log__declare_aspect(PHRASE_CREATIONS_DA, U"phrase creations", FALSE, FALSE);
	Log__declare_aspect(PHRASE_REGISTRATION_DA, U"phrase registration", FALSE, FALSE);
}
void ImperativeModule__end(void) {
}

#line 33 "inform7/imperative-module/Chapter 2/Compile Values.w"
int compile_spec_in_constant_mode = FALSE;
int CompileValues__compiling_in_constant_mode(void) {
	return compile_spec_in_constant_mode;
}

#line 45 "inform7/imperative-module/Chapter 2/Compile Values.w"
void CompileValues__to_array_entry_of_kind(parse_node *value, kind *K_wanted) {
	CompileValues__to_array_entry(
		CompileValues__cast_constant(value, K_wanted));
}

#line 50 "inform7/imperative-module/Chapter 2/Compile Values.w"
void CompileValues__to_array_entry(parse_node *value) {
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	CompileValues__to_holster(&VH, value, COMPILE_SPEC_AS_CONSTANT);
	inter_pair val = Holsters__unholster_to_pair(&VH);
	EmitArrays__generic_entry(val);
}

#line 61 "inform7/imperative-module/Chapter 2/Compile Values.w"
void CompileValues__constant_to_holster(value_holster *VH, parse_node *value,
	kind *K_wanted) {
	CompileValues__to_holster(VH,
		CompileValues__cast_constant(value, K_wanted), COMPILE_SPEC_AS_CONSTANT);
}

#line 67 "inform7/imperative-module/Chapter 2/Compile Values.w"
inter_pair CompileValues__constant_to_pair(parse_node *value, kind *K_wanted) {
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	CompileValues__constant_to_holster(&VH, value, K_wanted);
	return Holsters__unholster_to_pair(&VH);
}

#line 77 "inform7/imperative-module/Chapter 2/Compile Values.w"
inter_pair CompileValues__to_pair(parse_node *spec) {
	value_holster VH = Holsters__new(INTER_DATA_VHMODE);
	CompileValues__to_holster(&VH, spec, COMPILE_SPEC_AS_VALUE);
	return Holsters__unholster_to_pair(&VH);
}

#line 99 "inform7/imperative-module/Chapter 2/Compile Values.w"
void CompileValues__to_code_val(parse_node *value) {
	CompileValues__to_code_val_inner(value, NULL, COMPILE_SPEC_AS_VALUE);
}
void CompileValues__to_code_val_of_kind(parse_node *value, kind *K) {
	CompileValues__to_code_val_inner(value, K, COMPILE_SPEC_AS_VALUE);
}
void CompileValues__to_fresh_code_val_of_kind(parse_node *value, kind *K) {
	CompileValues__to_code_val_inner(value, K, COMPILE_SPEC_AS_FRESH_VALUE);
}
void CompileValues__to_code_val_inner(parse_node *value, kind *K, int how) {
	int down = FALSE;
	if (K) value = CompileValues__cast_nonconstant(value, K, &down);
	value_holster VH = Holsters__new(INTER_VAL_VHMODE);
	CompileValues__to_holster(&VH, value, how);
	if (down) EmitCode__up();
}

#line 124 "inform7/imperative-module/Chapter 2/Compile Values.w"
void CompileValues__to_holster(value_holster *VH, parse_node *value, int how) {
	switch (how) {
		case COMPILE_SPEC_AS_CONSTANT:
			LOGIF(EXPRESSIONS, "Compiling (const): $P\n", value); break;
		case COMPILE_SPEC_AS_VALUE:
			LOGIF(EXPRESSIONS, "Compiling (value): $P\n", value); break;
		case COMPILE_SPEC_AS_FRESH_VALUE:
			LOGIF(EXPRESSIONS, "Compiling (fresh): $P\n", value); break;
	}
	int s = compile_spec_in_constant_mode;
	if (how == COMPILE_SPEC_AS_CONSTANT) compile_spec_in_constant_mode = TRUE;
	else compile_spec_in_constant_mode = FALSE;
	LOG_INDENT;
	
{
#line 149 "inform7/imperative-module/Chapter 2/Compile Values.w"
	value = NonlocalVariables__substitute_constants(value);
	kind *K_found = Specifications__to_kind(value);
	CompileValues__note_that_kind_is_used(K_found);
	int made_fresh = FALSE;
	if (how == COMPILE_SPEC_AS_FRESH_VALUE) {
		if (VH->vhmode_wanted == INTER_DATA_VHMODE)
			internal_error("must compile by reference in INTER_DATA_VHMODE");
		kind *K = Specifications__to_kind(value);
		if ((K) && (Kinds__Behaviour__uses_block_values(K))) {
			EmitCode__call(Hierarchy__find(COPYPV_HL));
			EmitCode__down();
				Frames__emit_new_local_value(K);
			made_fresh = TRUE;
		}
	}
	
{
#line 170 "inform7/imperative-module/Chapter 2/Compile Values.w"
	if (Lvalues__is_lvalue(value)) {
		CompileLvalues__in_rvalue_context(VH, value);
	} else if (Rvalues__is_rvalue(value)) {
		CompileRvalues__compile(VH, value);
		if ((VH->vhmode_provided == INTER_DATA_VHMODE) &&
			(VH->vhmode_wanted == INTER_VAL_VHMODE)) {
			Holsters__unholster_to_code_val(Emit__tree(), VH);
		}
	} else if (Specifications__is_condition(value)) {
		CompileConditions__compile(VH, value);
	}

}
#line 164 "inform7/imperative-module/Chapter 2/Compile Values.w"
;
	if (made_fresh) {
		EmitCode__up();
	}

}
#line 137 "inform7/imperative-module/Chapter 2/Compile Values.w"
;
	LOG_OUTDENT;
	compile_spec_in_constant_mode = s;
}

#line 188 "inform7/imperative-module/Chapter 2/Compile Values.w"
parse_node *CompileValues__cast_constant(parse_node *value, kind *K_wanted) {
	value = NonlocalVariables__substitute_constants(value);
	CompileValues__note_that_kind_is_used(K_wanted);
	value = LiteralReals__promote_number_if_necessary(value, K_wanted);
	kind *K_found = Specifications__to_kind(value);
	if ((K_understanding) &&
		(Kinds__eq(K_wanted, K_understanding)) && (Kinds__eq(K_found, K_text)))
		Node__set_kind_of_value(value, K_understanding);
	return value;
}

#line 203 "inform7/imperative-module/Chapter 2/Compile Values.w"
parse_node *CompileValues__cast_nonconstant(parse_node *value, kind *K_wanted,
	int *down) {
	if (Node__is(value, TABLE_ENTRY_NT) == FALSE) {
		value = CompileValues__cast_constant(value, K_wanted);
		kind *K_found = Specifications__to_kind(value);
		CompileValues__note_that_kind_is_used(K_found);
		EmitCode__casting_call(K_found, K_wanted, down);
	}
	return value;
}

#line 218 "inform7/imperative-module/Chapter 2/Compile Values.w"
int VM_non_support_problem_issued = FALSE;
void CompileValues__note_that_kind_is_used(kind *K) {
	if (CompileValues__target_VM_supports_kind(K) == FALSE) {
		if (VM_non_support_problem_issued == FALSE) {
			VM_non_support_problem_issued = TRUE;
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_KindRequiresGlulx));
			Problems__quote_source(1, current_sentence);
			Problems__quote_kind(2, K);
			Problems__issue_problem_segment(
				"You wrote %1, but with the settings for this project as they are, "
				"I'm unable to make use of %2. (Try changing to Glulx on the Settings "
				"panel; that should fix it.)");
			Problems__issue_problem_end();

		}
	}
}

#line 237 "inform7/imperative-module/Chapter 2/Compile Values.w"
int CompileValues__target_VM_supports_kind(kind *K) {
	target_vm *VM = Task__vm();
	if (VM == NULL) internal_error("target VM not set yet");
	if ((Kinds__FloatingPoint__uses_floating_point(K)) &&
		(TargetVMs__supports_floating_point(VM) == FALSE)) return FALSE;
	return TRUE;
}

#line 8 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
void CompileRvalues__compile(value_holster *VH, parse_node *value) {
	switch(Node__get_type(value)) {
		case PHRASE_TO_DECIDE_VALUE_NT:
			CompileInvocations__list(VH,
				value->down->down, Node__get_text(value), FALSE);
			break;
		case CONSTANT_NT: {
			kind *kind_of_constant = Node__get_kind_of_value(value);
			int ccm = Kinds__Behaviour__get_constant_compilation_method(kind_of_constant);
			if ((ccm == NONE_CCM) && (Kinds__Behaviour__is_an_enumeration(kind_of_constant)))
				ccm = NAMED_CONSTANT_CCM;
			switch(ccm) {
				case NONE_CCM: 
					LOG("SP: $P; kind: %u\n", value, kind_of_constant);
					internal_error("Tried to compile CONSTANT SP for a disallowed kind");
					return;
				case LITERAL_CCM:        
{
#line 40 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	int N = Rvalues__to_int(value);
	if (Holsters__value_pair_allowed(VH))
		Holsters__holster_pair(VH, InterValuePairs__number((inter_ti) N));

}
#line 24 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
; return;
				case NAMED_CONSTANT_CCM: 
{
#line 47 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	instance *I = Node__get_constant_instance(value);
	if (I) {
		if (Holsters__value_pair_allowed(VH)) {
			inter_name *N = RTInstances__value_iname(I);
			if (N) Emit__holster_iname(VH, N);
			else internal_error("no iname for instance");
		}
	} else internal_error("no instance");

}
#line 25 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
; return;
				case SPECIAL_CCM:        
{
#line 60 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	if (PluginCalls__compile_constant(VH, kind_of_constant, value))
		return;
	if (Kinds__get_construct(kind_of_constant) == CON_activity) {
		activity *act = Rvalues__to_activity(value);
		inter_name *N = RTActivities__iname(act);
		if (N) Emit__holster_iname(VH, N);
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_combination) {
		int NC = 0;
		for (parse_node *term = value->down; term; term = term->next) NC++;
		int NT = 0, downs = 0;
		for (parse_node *term = value->down; term; term = term->next) {
			NT++;
			if (NT < NC) {
				EmitCode__inv(SEQUENTIAL_BIP);
				EmitCode__down(); downs++;
			}
			CompileValues__to_code_val(term);
		}
		while (downs > 0) { EmitCode__up(); downs--; }
		return;
	}
	if (Kinds__eq(kind_of_constant, K_equation)) {
		equation *eqn = Rvalues__to_equation(value);
		inter_name *N = RTEquations__identifier(eqn);
		if (N) Emit__holster_iname(VH, N);
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_description) {
		Deferrals__compile_multiple_use_proposition(VH,
			value, Kinds__unary_construction_material(kind_of_constant));
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_list_of) {
		wording W = Node__get_text(value);
		literal_list *ll = Lists__find_literal(Wordings__first_wn(W) + 1);
		if (ll) {
			inter_name *N = ListLiterals__compile_literal_list(ll);
			if (N) Emit__holster_iname(VH, N);
		}
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_phrase) {
		constant_phrase *cphr = Rvalues__to_constant_phrase(value);
		inter_name *N = Closures__iname(cphr);
		if (N) Emit__holster_iname(VH, N);
		return;
	}
	if (Kinds__Behaviour__is_object(kind_of_constant)) {
		if (Annotations__read_int(value, self_object_ANNOT)) {
			if (Holsters__value_pair_allowed(VH)) {
				Emit__holster_iname(VH, Hierarchy__find(SELF_HL));
			}
		} else if (Annotations__read_int(value, nothing_object_ANNOT)) {
			if (Holsters__value_pair_allowed(VH))
				Holsters__holster_pair(VH, InterValuePairs__number(0));
		} else {
			instance *I = Rvalues__to_instance(value);
			if (I) {
				inter_name *N = RTInstances__value_iname(I);
				if (N) Emit__holster_iname(VH, N);
			}
			parse_node *NB = Functions__line_being_compiled();
			if (NB) RTInstances__note_usage(I, NB);
		}
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_property) {
		
{
#line 210 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	property *prn = Rvalues__to_property(value);
	if (prn == NULL) internal_error("PROPERTY SP with null property");

	if (Properties__is_either_or(prn)) {
		int parity = 1;
		property *prn_to_eval = prn;
		if (Preform__parse_nt_against_word_range(negated_clause_NTM, Node__get_text(value), NULL, NULL)) parity = -1;
		if (RTProperties__stored_in_negation(prn)) {
			parity = -parity;
			prn_to_eval = EitherOrProperties__get_negation(prn_to_eval);
		}

		if (Holsters__value_pair_allowed(VH)) {
			if (parity == 1) {
				Emit__holster_iname(VH, RTProperties__iname(prn_to_eval));
			} else {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
					"this refers to an either-or property with a negative "
					"that I can't unravel'",
					"which normally never happens. (Are you using 'change' "
					"instead of 'now'?");
			}
		}
	} else {
		if (Holsters__value_pair_allowed(VH)) {
			Emit__holster_iname(VH, RTProperties__iname(prn));
		}
	}

}
#line 129 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
;
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_relation) {
		binary_predicate *bp = Rvalues__to_binary_predicate(value);
		inter_name *N = RTRelations__iname(bp);
		if (N) Emit__holster_iname(VH, N);
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_rule) {
		rule *R = Rvalues__to_rule(value);
		Emit__holster_iname(VH, RTRules__iname(R));
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_rulebook) {
		rulebook *B = Rvalues__to_rulebook(value);
		Emit__holster_iname(VH, RTRulebooks__id_iname(B));
		return;
	}
	if (Kinds__eq(kind_of_constant, K_rulebook_outcome)) {
		named_rulebook_outcome *rbno = Rvalues__to_named_rulebook_outcome(value);
		Emit__holster_iname(VH, RTRulebooks__nro_iname(rbno));
		return;
	}
	if (Kinds__eq(kind_of_constant, K_table)) {
		table *t = Rvalues__to_table(value);
		Emit__holster_iname(VH, RTTables__identifier(t));
		return;
	}
	if (Kinds__get_construct(kind_of_constant) == CON_table_column) {
		table_column *tc = Rvalues__to_table_column(value);
		if (Holsters__value_pair_allowed(VH))
			Emit__holster_iname(VH, RTTableColumns__id_iname(tc));
		return;
	}
	if (Kinds__eq(kind_of_constant, K_text)) {
		CompileRvalues__text(VH, value);
		return;
	}
	if ((K_understanding) && (Kinds__eq(kind_of_constant, K_understanding))) {
		if (Wordings__empty(Node__get_text(value)))
			internal_error("Text no longer available for CONSTANT/UNDERSTANDING");
		inter_pair val = CompileRvalues__compile_understanding(Node__get_text(value));
		if (Holsters__value_pair_allowed(VH)) Holsters__holster_pair(VH, val);
		return;
	}
	if (Kinds__eq(kind_of_constant, K_use_option)) {
		use_option *uo = Rvalues__to_use_option(value);
		Emit__holster_iname(VH, RTUseOptions__uo_iname(uo));
		return;
	}
	if (Kinds__eq(kind_of_constant, K_verb)) {
		verb_form *vf = Rvalues__to_verb_form(value);
		Emit__holster_iname(VH, RTVerbs__form_fn_iname(vf));
		return;
	}
	if (Kinds__eq(kind_of_constant, K_response)) {
		rule *R = Rvalues__to_rule(value);
		int c = Annotations__read_int(value, response_code_ANNOT);
		inter_name *iname = Responses__future_constant_iname(R, c);
		Emit__holster_iname(VH, iname);
		Rules__now_rule_needs_response(R, c, EMPTY_WORDING);
		return;
	}

	LOG("Kov is %u\n", kind_of_constant);
	internal_error("no special ccm provided");

}
#line 26 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
; return;
			}
			break;
		}
	}
}

#line 243 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
int CompileRvalues__action_kinds(value_holster *VH, kind *K, parse_node *value) {
	if (Holsters__value_pair_allowed(VH) == FALSE) internal_error("action in void context");
	if (Kinds__eq(K, K_action_name)) {
		inter_name *N = RTActions__double_sharp(ARvalues__to_action_name(value));
		Emit__holster_iname(VH, N);
		return TRUE;
	}
	if (Kinds__eq(K, K_description_of_action)) {
		if (CompileValues__compiling_in_constant_mode()) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_APAsConstant),
				"this is a description of an action which is too vague to be used "
				"as a constant value",
				"and should either be something like 'taking action' (for the action "
				"in the abstract) or 'taking the beach ball' (for a definitely "
				"specific action), but not something like 'taking' or 'taking a "
				"container' which refer to a whole collection of possible actions.");
			return TRUE;
		}
		action_pattern *ap = Node__get_constant_action_pattern(value);
		RTActionPatterns__compile_pattern_match(ap);
		return TRUE;
	}
	if (Kinds__eq(K, K_stored_action)) {
		explicit_action *ea = Node__get_constant_explicit_action(value);
		if (CompileValues__compiling_in_constant_mode()) {
			Emit__holster_iname(VH, StoredActionLiterals__small_block(ea));
		} else {
			CompileRvalues__compile_explicit_action(ea, TRUE);
		}
		return TRUE;
	}
	if (Kinds__eq(K, K_version_number)) {
		semantic_version_number V = Rvalues__to_version(value);
		Emit__holster_iname(VH, VersionNumberLiterals__small_block(V));
		return TRUE;
	}
	return FALSE;
}

#line 292 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
void CompileRvalues__text(value_holster *VH, parse_node *str) {
	if (Holsters__value_pair_allowed(VH) == FALSE) internal_error("text in void context");
	if (Annotations__read_int(str, explicit_literal_ANNOT)) {
		
{
#line 320 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	if (Node__get_explicit_iname(str)) {
		if (Holsters__value_pair_allowed(VH)) {
			Emit__holster_iname(VH, Node__get_explicit_iname(str));
		} else internal_error("unvalued SCG");
	} else {
		int A = Annotations__read_int(str, constant_number_ANNOT);
		if (Holsters__value_pair_allowed(VH))
			Holsters__holster_pair(VH, InterValuePairs__number((inter_ti) A));
	}

}
#line 295 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
;
	} else {
		wording SW = Node__get_text(str);
		int unescaped = Annotations__read_int(str, text_unescaped_ANNOT);
		if (Wordings__empty(SW)) internal_error("text without wording");
		if ((Wordings__length(SW) >= 2) &&
			(Preform__parse_nt_against_word_range(response_letter_NTM, Wordings__one_word(Wordings__last_wn(SW)-1), NULL, NULL))) {
			
{
#line 331 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	rule *R = RTRules__rule_currently_being_compiled();
	int marker = most_recent_result;
	if ((R == NULL) || (Rules__rule_allows_responses(R) == FALSE)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ResponseContextWrong),
			"lettered responses can only be used in named rules",
			"not in any of the other contexts in which quoted text can appear.");
		return;
	}
	if (Rules__get_response(R, marker)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ResponseDuplicated),
			"this duplicates a response letter",
			"which is not allowed: if a bracketed letter like (A) is used to mark "
			"some text as a response, then it can only occur once in its rule.");
		return;
	}
	Responses__set_via_source_text(VH, R, marker, SW);

}
#line 302 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
;
		} else if ((unescaped == 0) &&
				(Vocabulary__test_flags(Wordings__first_wn(SW), TEXTWITHSUBS_MC))) {
			
{
#line 349 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	TextSubstitutions__text_substitution_cue(VH, SW);

}
#line 305 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
;
		} else if (unescaped) {
			
{
#line 352 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	inter_name *val_iname = TextLiterals__to_value_unescaped(SW);
	Emit__holster_iname(VH, val_iname);

}
#line 307 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
;
		} else {
			
{
#line 356 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
	inter_name *val_iname = TextLiterals__to_value(SW);
	Emit__holster_iname(VH, val_iname);

}
#line 309 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
;
		}
	}
}

#line 369 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
inter_pair CompileRvalues__compile_understanding(wording W) {
	if (Preform__parse_nt_against_word_range(subject_pronoun_NTM, W, NULL, NULL)) {
		return InterValuePairs__number(0);
	} else {
		cached_understanding *cu;
		LOOP_OVER(cu, cached_understanding)
			if (Wordings__match(cu->understanding_text, W))
				return Emit__to_value_pair(cu->cu_iname);
		command_grammar *cg = Understand__consultation(W);
		inter_name *iname = RTCommandGrammars__get_consult_fn_iname(cg);
		if (iname == NULL) internal_error("no consultation iname");
		cu = CREATE(cached_understanding);
		cu->understanding_text = W;
		cu->cu_iname = iname;
		return Emit__to_value_pair(iname);
	}
}

#line 394 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
void CompileRvalues__compile_explicit_action(explicit_action *ea, int as_value) {
	parse_node *n = ea->first_noun; 
	parse_node *s = ea->second_noun; 
	parse_node *a = ea->actor; 

	if ((K_understanding) && (Rvalues__is_CONSTANT_of_kind(n, K_understanding)) &&
		(Preform__parse_nt_against_word_range(subject_pronoun_NTM, Node__get_text(n), NULL, NULL) == FALSE))
		n = Rvalues__from_wording(Node__get_text(n));
	if ((K_understanding) && (Rvalues__is_CONSTANT_of_kind(s, K_understanding)) &&
		(Preform__parse_nt_against_word_range(subject_pronoun_NTM, Node__get_text(s), NULL, NULL) == FALSE))
		s = Rvalues__from_wording(Node__get_text(s));

	action_name *an = ea->action;

	int flag_bits = 0;
	if (Kinds__eq(Specifications__to_kind(n), K_text)) flag_bits += 16;
	if (Kinds__eq(Specifications__to_kind(s), K_text)) flag_bits += 32;
	if (flag_bits > 0) TheHeap__ensure_basic_heap_present();

	if (ea->request) flag_bits += 1;

	EmitCode__call(Hierarchy__find(TRYACTION_HL));
	EmitCode__down();
		EmitCode__val_number((inter_ti) flag_bits);
		if (a) CompileRvalues__compile_ea_parameter(a, K_object);
		else EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
		EmitCode__val_iname(K_action_name, RTActions__double_sharp(an));
		if (n) CompileRvalues__compile_ea_parameter(n, ActionSemantics__kind_of_noun(an));
		else EmitCode__val_number(0);
		if (s) CompileRvalues__compile_ea_parameter(s, ActionSemantics__kind_of_second(an));
		else EmitCode__val_number(0);
		if (as_value) {
			EmitCode__call(Hierarchy__find(STORED_ACTION_TY_CURRENT_HL));
			EmitCode__down();
				Frames__emit_new_local_value(K_stored_action);
			EmitCode__up();
		}
	EmitCode__up();
}

#line 439 "inform7/imperative-module/Chapter 2/Compile Rvalues.w"
void CompileRvalues__compile_ea_parameter(parse_node *term, kind *required_kind) {
	if ((K_understanding) && (Kinds__eq(required_kind, K_understanding))) {
		kind *K = Specifications__to_kind(term);
		if ((Kinds__compatible(K, K_understanding)) ||
			(Kinds__compatible(K, K_text)))
			required_kind = NULL;
	}
	if (Dash__check_value(term, required_kind))
		CompileValues__to_code_val_of_kind(term, K_object);
}

#line 31 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
void CompileLvalues__in_rvalue_context(value_holster *VH, parse_node *spec_found) {
	CompileLvalues__compile_in_mode(VH, spec_found, COMPILE_LVALUE_AS_RVALUE);
}

#line 35 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
void CompileLvalues__compile_in_mode(value_holster *VH, parse_node *spec_found, int storage_mode) {
	switch (Node__get_type(spec_found)) {
		case LOCAL_VARIABLE_NT: 
{
#line 48 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
	local_variable *lvar = Node__get_constant_local_variable(spec_found);
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	if (lvar == NULL) {
		internal_error("Compiled never-specified LOCAL VARIABLE SP");
	}
	EmitCode__val_symbol(K_value, lvar_s);
	return;

}
#line 37 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
;
		case NONLOCAL_VARIABLE_NT: 
{
#line 57 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
	nonlocal_variable *nlv = Node__get_constant_nonlocal_variable(spec_found);
	RTVariables__compile_NVE_as_val(nlv, &(nlv->compilation_data.lvalue_nve));
	return;

}
#line 38 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
;
		case PROPERTY_VALUE_NT: 
{
#line 62 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
	if (Node__no_children(spec_found) != 2) internal_error("malformed PROPERTY_OF SP");
	if (spec_found->down == NULL) internal_error("PROPERTY_OF with null arg 0");
	if (spec_found->down->next == NULL) internal_error("PROPERTY_OF with null arg 1");
	property *prn = Rvalues__to_property(spec_found->down);
	if (prn == NULL) internal_error("PROPERTY_OF with null property");
	parse_node *prop_spec = spec_found->down;
	parse_node *owner = spec_found->down->next;
	kind *owner_kind = Specifications__to_kind(owner);

	
{
#line 106 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
	if (Rvalues__is_self_object_constant(owner)) {
		inference_subject *infs = ConditionsOfSubjects__of_what(prn);
		instance *I = InstanceSubjects__to_object_instance(infs);
		if (I) owner = Rvalues__from_instance(I);
	}

}
#line 71 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
;

	if (storage_mode == COMPILE_LVALUE_AS_FUNCTION) {
		EmitCode__val_iname(K_value, Hierarchy__find(GPROPERTY_HL));
	} else {
		if (storage_mode != 1) {
			EmitCode__call(Hierarchy__find(GPROPERTY_HL));
			EmitCode__down();
		}
		RTKindIDs__emit_weak_ID_as_val(owner_kind);
		
{
#line 123 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
	if (Annotations__read_int(spec_found, record_as_self_ANNOT)) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			CompileValues__to_code_val(owner);
		EmitCode__up();
	} else {
		CompileValues__to_code_val(owner);
	}

}
#line 81 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
;
		CompileValues__to_code_val(prop_spec);
		if (storage_mode != 1) {
			EmitCode__up();
		}
	}
	return;

}
#line 39 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
;
		case LIST_ENTRY_NT: 
{
#line 136 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
	if (Node__no_children(spec_found) != 2) internal_error("malformed LIST_OF SP");
	if (spec_found->down == NULL) internal_error("LIST_OF with null arg 0");
	if (spec_found->down->next == NULL) internal_error("LIST_OF with null arg 1");

	if (storage_mode == COMPILE_LVALUE_AS_FUNCTION) {
		EmitCode__val_iname(K_value, Hierarchy__find(LIST_OF_TY_GETITEM_HL));
	} else {
		if (storage_mode != COMPILE_LVALUE_AS_LVALUE) {
			EmitCode__call(Hierarchy__find(LIST_OF_TY_GETITEM_HL));
			EmitCode__down();
		}
		CompileValues__to_code_val(spec_found->down);
		CompileValues__to_code_val(spec_found->down->next);
		if (storage_mode != COMPILE_LVALUE_AS_LVALUE) {
			EmitCode__up();
		}
	}
	return;

}
#line 40 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
;
		case TABLE_ENTRY_NT: 
{
#line 156 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
	CompileLvalues__compile_table_reference(VH, spec_found, FALSE, FALSE, storage_mode);
	return;

}
#line 41 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
;
		default: LOG("Offender: $P\n", spec_found);
			internal_error("unable to compile this lvalue");
	}
}

#line 162 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
void CompileLvalues__compile_table_reference(value_holster *VH, parse_node *spec_found,
	int exists, int blank_out, int storage_mode) {
	inter_name *lookup = Hierarchy__find(TABLELOOKUPENTRY_HL);
	inter_name *lookup_corr = Hierarchy__find(TABLELOOKUPCORR_HL);
	if (exists) {
		lookup = Hierarchy__find(EXISTSTABLELOOKUPENTRY_HL);
		lookup_corr = Hierarchy__find(EXISTSTABLELOOKUPCORR_HL);
	}

	switch(Node__no_children(spec_found)) {
		case 1:
			if (storage_mode == COMPILE_LVALUE_AS_FUNCTION) {
				EmitCode__val_iname(K_value, lookup);
			} else {
				LocalVariables__used_ct_locals();
				LocalVariables__add_table_lookup();
				if (storage_mode != COMPILE_LVALUE_AS_LVALUE) {
					EmitCode__call(lookup);
					EmitCode__down();
				}
				local_variable *ct_0_lv = LocalVariables__find_internal(TL_IS_6450);
				inter_symbol *ct_0_s = LocalVariables__declare(ct_0_lv);
				local_variable *ct_1_lv = LocalVariables__find_internal(TL_IS_6451);
				inter_symbol *ct_1_s = LocalVariables__declare(ct_1_lv);
				EmitCode__val_symbol(K_value, ct_0_s);
				CompileValues__to_code_val(spec_found->down);
				EmitCode__val_symbol(K_value, ct_1_s);
				if (blank_out) {
					EmitCode__val_number(4);
				}
				if (storage_mode != COMPILE_LVALUE_AS_LVALUE) {
					EmitCode__up();
				}
			}
			break;
		case 2: 
			EmitCode__val_false();
			break;
		case 3:
			if (storage_mode == COMPILE_LVALUE_AS_FUNCTION) {
				EmitCode__val_iname(K_value, lookup);
			} else {
				if (storage_mode != COMPILE_LVALUE_AS_LVALUE) {
					EmitCode__call(lookup);
					EmitCode__down();
				}
				CompileValues__to_code_val(spec_found->down->next->next);
				CompileValues__to_code_val(spec_found->down);
				CompileValues__to_code_val(spec_found->down->next);
				if (blank_out) {
					EmitCode__val_number(4);
				}
				if (storage_mode != COMPILE_LVALUE_AS_LVALUE) {
					EmitCode__up();
				}
			}
			break;
		case 4:
			if (storage_mode == COMPILE_LVALUE_AS_FUNCTION) {
				EmitCode__val_iname(K_value, lookup_corr);
			} else {
				if (storage_mode != COMPILE_LVALUE_AS_LVALUE) {
					EmitCode__call(lookup_corr);
					EmitCode__down();
				}
				CompileValues__to_code_val(spec_found->down->next->next->next);
				CompileValues__to_code_val(spec_found->down);
				CompileValues__to_code_val(spec_found->down->next);
				CompileValues__to_code_val(spec_found->down->next->next);
				if (blank_out) {
					EmitCode__val_number(4);
				}
				if (storage_mode != COMPILE_LVALUE_AS_LVALUE) {
					EmitCode__up();
				}
			}
			break;
		default: internal_error("TABLE REFERENCE with bad number of args");
	}
}

#line 256 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
void CompileLvalues__interpret_store(OUTPUT_STREAM, node_type_t storage_class,
	kind *left, kind *right, int inc) {
	LOGIF(KIND_CHECKING, "Interpreting assignment of kinds %u, %u\n", left, right);
	kind_constructor *L = NULL, *R = NULL;
	if ((left) && (right)) { L = left->construct; R = right->construct; }
	int form = STORE_WORD_TO_WORD;
	if (inc > 0) form = INCREASE_BY_WORD;
	if (inc < 0) form = DECREASE_BY_WORD;
	if (KindConstructors__uses_block_values(L)) {
		if (KindConstructors__allow_word_as_pointer(L, R)) {
			form = STORE_WORD_TO_POINTER;
			if (inc > 0) form = INCREASE_BY_POINTER;
			if (inc < 0) form = DECREASE_BY_POINTER;
		} else {
			form = STORE_POINTER_TO_POINTER;
			if (inc > 0) form = INCREASE_BY_POINTER;
			if (inc < 0) form = DECREASE_BY_POINTER;
		}
	}
	CompileLvalues__storage_schema(OUT, storage_class, form, left);
}

#line 289 "inform7/imperative-module/Chapter 2/Compile Lvalues.w"
void CompileLvalues__storage_schema(OUTPUT_STREAM, node_type_t storage_class,
	int kind_of_store, kind *K) {
	switch(kind_of_store) {
		case STORE_WORD_TO_WORD:
			switch(storage_class) {
				case LOCAL_VARIABLE_NT: WRITE("%s", "*=-*1 = *<2"); break;
				case NONLOCAL_VARIABLE_NT: WRITE("%s", "*=-*1 = *<2"); break;
				case TABLE_ENTRY_NT: WRITE("%s", "*=-*$1(*%1,1,*<2)"); break;
				case PROPERTY_VALUE_NT: WRITE("%s", "*=-WriteGProperty(*|1,*<2)"); break;
				case LIST_ENTRY_NT: WRITE("%s", "*=-WriteLIST_OF_TY_GetItem(*%1,*<2)"); break;
			}
			break;
		case STORE_WORD_TO_POINTER:
			switch(storage_class) {
				case LOCAL_VARIABLE_NT: WRITE("%s", "*=-CastPV(*1, *#2, *2)"); break;
				case NONLOCAL_VARIABLE_NT: WRITE("%s", "*=-CastPV(*1, *#2, *2)"); break;
				case TABLE_ENTRY_NT: WRITE("%s", "*=-CastPV(*$1(*%1, 5), *#2, *2)"); break;
				case PROPERTY_VALUE_NT: WRITE("%s", "*=-CastPV(*+1, *#2, *2)"); break;
				case LIST_ENTRY_NT: WRITE("%s", "*=-CastPV(*1, *#2, *2)"); break;
			}
			break;
		case STORE_POINTER_TO_POINTER:
			switch(storage_class) {
				case LOCAL_VARIABLE_NT: WRITE("%s", "*=-CopyPV(*1, *<2)"); break;
				case NONLOCAL_VARIABLE_NT: WRITE("%s", "*=-CopyPV(*1, *<2)"); break;
				case TABLE_ENTRY_NT: WRITE("%s", "*=-CopyPV(*$1(*%1, 5), *<2)"); break;
				case PROPERTY_VALUE_NT: WRITE("%s", "*=-CopyPV(*+1, *<2)"); break;
				case LIST_ENTRY_NT: WRITE("%s", "*=-CopyPV(*1, *<2)"); break;
			}
			break;
		case INCREASE_BY_WORD:
		case DECREASE_BY_WORD: {
			int close = FALSE;
			switch(storage_class) {
				case LOCAL_VARIABLE_NT: WRITE("%s", "*=-*1 = "); break;
				case NONLOCAL_VARIABLE_NT: WRITE("%s", "*=-*1 = "); break;
				case TABLE_ENTRY_NT: WRITE("%s", "*=-*$1(*%1,1,"); close = TRUE; break;
				case PROPERTY_VALUE_NT: WRITE("%s", "*=-WriteGProperty(*|1,"); close = TRUE; break;
				case LIST_ENTRY_NT: WRITE("%s", "*=-WriteLIST_OF_TY_GetItem(*%1,"); close = TRUE; break;
			}
			int operation = PLUS_OPERATION;
			if (kind_of_store == DECREASE_BY_WORD) operation = MINUS_OPERATION;
			CompileArithmetic__schema(OUT, K, K, operation, TL_IS_6452, TL_IS_6453);
			if (close) WRITE(")");
			break;
		}
		case INCREASE_BY_POINTER:
			internal_error("pointer value increments not implemented");
			break;
		case DECREASE_BY_POINTER:
			internal_error("pointer value decrements not implemented");
			break;
	}
}

#line 9 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
void CompileConditions__compile(value_holster *VH, parse_node *cond) {
	if (PluginCalls__compile_condition(VH, cond)) return;
	switch (Node__get_type(cond)) {
		case TEST_PROPOSITION_NT:
			CompilePropositions__to_test_as_condition(NULL,
				Specifications__to_proposition(cond));
			break;
		case LOGICAL_TENSE_NT:
			Chronology__compile_past_tense_condition(cond);
			break;
		case LOGICAL_NOT_NT: 
{
#line 36 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
	if (Node__no_children(cond) != 1)
		internal_error("Compiled malformed LOGICAL_NOT_NT");
	EmitCode__inv(NOT_BIP);
	EmitCode__down();
		CompileValues__to_code_val(cond->down);
	EmitCode__up();

}
#line 19 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
; break;
		case LOGICAL_AND_NT: case LOGICAL_OR_NT: 
{
#line 46 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
	if (Node__no_children(cond) != 2)
		internal_error("Compiled malformed logical operator");
	parse_node *left_operand = cond->down;
	parse_node *right_operand = cond->down->next;
	if ((left_operand == NULL) || (right_operand == NULL))
		internal_error("Compiled CONDITION/AND with LHS operands");

	if (Node__is(cond, LOGICAL_AND_NT)) EmitCode__inv(AND_BIP);
	if (Node__is(cond, LOGICAL_OR_NT)) EmitCode__inv(OR_BIP);
	EmitCode__down();
		CompileValues__to_code_val(left_operand);
		CompileValues__to_code_val(right_operand);
	EmitCode__up();

}
#line 20 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
; break;
		case TEST_VALUE_NT:
			if (Specifications__is_description(cond)) {
				
				EmitCode__val_number(1);
			} else {
				CompileValues__to_code_val(cond->down);
			}
			break;
		case TEST_PHRASE_OPTION_NT: 
{
#line 67 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
	EmitCode__inv(BITWISEAND_BIP);
	EmitCode__down();
		local_variable *po = LocalVariables__options_parameter();
		if (po == NULL) internal_error("no phrase options exist in this frame");
		inter_symbol *po_s = LocalVariables__declare(po);
		EmitCode__val_symbol(K_value, po_s);
		EmitCode__val_number((inter_ti) Annotations__read_int(cond, phrase_option_ANNOT));
	EmitCode__up();

}
#line 29 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
; break;
	}
}

#line 98 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
int current_session_number = -1;
int callings_in_condition_sp = 0;
int callings_session_number[MAX_CALLINGS_IN_MATCH];
local_variable *callings_in_condition[MAX_CALLINGS_IN_MATCH];

#line 117 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
void CompileConditions__begin(void) {
	current_session_number++;
	EmitCode__inv(OR_BIP);
	EmitCode__down();
}

#line 127 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
void CompileConditions__add_calling(local_variable *lvar) {
	if (current_session_number < 0) internal_error("no PM session");
	if (callings_in_condition_sp + 1 == MAX_CALLINGS_IN_MATCH)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
		"that makes too complicated a condition to test",
		"with all of those clauses involving 'called' values.");
	else {
		callings_session_number[callings_in_condition_sp] = current_session_number;
		callings_in_condition[callings_in_condition_sp++] = lvar;
	}
}

#line 146 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
void CompileConditions__end(void) {
	if (current_session_number < 0) internal_error("unstarted PM session");
	int NC = 0, x = callings_in_condition_sp, downs = 1;
	while ((x > 0) && (callings_session_number[x-1] == current_session_number)) {
		NC++;
		x--;
	}
	if (NC == 0) {
		EmitCode__val_false();
	} else {
		
{
#line 163 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down(); downs++;
	int NM = 0, inner_downs = 0;;
	while ((callings_in_condition_sp > 0) &&
		(callings_session_number[callings_in_condition_sp-1] == current_session_number)) {
		NM++;
		local_variable *lvar = callings_in_condition[callings_in_condition_sp-1];
		if (NM < NC) {
			EmitCode__inv(SEQUENTIAL_BIP);
			EmitCode__down(); inner_downs++;
		}
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			inter_symbol *lvar_s = LocalVariables__declare(lvar);
			EmitCode__ref_symbol(K_value, lvar_s);
			kind *K = LocalVariables__kind(lvar);
			if ((K == NULL) ||
				(Kinds__Behaviour__is_object(K)) ||
				(Kinds__Behaviour__definite(K) == FALSE) ||
				(DefaultValues__val(K, EMPTY_WORDING,
					"'called' value") != TRUE))
				EmitCode__val_false();
		EmitCode__up();
		callings_in_condition_sp--;
	}
	while (inner_downs > 0) { inner_downs--; EmitCode__up(); }
	EmitCode__val_false();

}
#line 156 "inform7/imperative-module/Chapter 2/Compile Conditions.w"
;
	}
	current_session_number--;
	while (downs > 0) { downs--; EmitCode__up(); }
}

#line 14 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
void RTActionPatterns__compile_pattern_match(action_pattern *ap) {
	RTActionPatterns__compile_pattern_match_inner(ap, FALSE);
}

#line 18 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
void RTActionPatterns__compile_pattern_match_actorless(action_pattern *ap) {
	RTActionPatterns__compile_pattern_match_inner(ap, TRUE);
}

#line 82 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
void RTActionPatterns__compile_pattern_match_inner(action_pattern *ap,
	int actorless) {
	if (ap == NULL) return;
	LOGIF(ACTION_PATTERN_COMPILATION, "Compiling action pattern:\n  $A\n", ap);

	if (ap->duration) {
		LOGIF(ACTION_PATTERN_COMPILATION, "As past action\n");
		Chronology__compile_action_history_condition(ap->duration, *ap);
	} else {
		int cpm_count = 0, needed[MAX_CPM_CLAUSES];
		ap_clause *needed_apoc[MAX_CPM_CLAUSES];

		kind *kind_of_noun = K_object;
		kind *kind_of_second = K_object;
		
{
#line 111 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	anl_item *item = ActionNameLists__first_item(ap->action_list);
	if ((item) && (item->action_listed)) {
		kind_of_noun = ActionSemantics__kind_of_noun(item->action_listed);
		if (kind_of_noun == NULL) kind_of_noun = K_object;
		kind_of_second = ActionSemantics__kind_of_second(item->action_listed);
		if (kind_of_second == NULL) kind_of_second = K_object;
	}

}
#line 96 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;

		
{
#line 142 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	
{
#line 214 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (APClauses__spec(ap, PARAMETRIC_AP_CLAUSE))
		CPMC_NEEDED(PARAMETER_MATCHES_CPMC, NULL);

}
#line 142 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;

	int actor_is_player = FALSE;
	if (actorless == FALSE) 
{
#line 161 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	int test_requester = TRUE;
	if (APClauses__actor_is_anyone_except_player(ap) == FALSE) {
		actor_is_player = TRUE;
		
{
#line 177 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *spec = APClauses__spec(ap, ACTOR_AP_CLAUSE);
	if (spec) {
		actor_is_player = FALSE;
		nonlocal_variable *var = Lvalues__get_nonlocal_variable_if_any(spec);
		if ((var) && (var == player_VAR)) actor_is_player = TRUE;
		instance *I = Rvalues__to_object_instance(spec);
		if ((I) && (I == I_yourself)) actor_is_player = TRUE;
	}

}
#line 164 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		if (actor_is_player) 
{
#line 197 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CPMC_NEEDED(ACTOR_IS_PLAYER_CPMC, NULL);
	test_requester = FALSE;

}
#line 165 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"

		else 
{
#line 189 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CPMC_NEEDED(ACTOR_IS_NOT_PLAYER_CPMC, NULL);
	if (APClauses__spec(ap, ACTOR_AP_CLAUSE))
		CPMC_NEEDED(ACTOR_MATCHES_CPMC, NULL);

}
#line 166 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	}
	if (test_requester) 
{
#line 205 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (APClauses__is_request(ap)) {
		CPMC_NEEDED(REQUESTER_EXISTS_CPMC, NULL);
	} else {
		CPMC_NEEDED(REQUESTER_DOES_NOT_EXIST_CPMC, NULL);
	}

}
#line 168 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;

}
#line 145 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	
{
#line 224 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if ((ap->action_list) && (ActionNameLists__testing(ap->action_list)))
		CPMC_NEEDED(ACTION_MATCHES_CPMC, NULL);

}
#line 146 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	
{
#line 233 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (APClauses__spec(ap, NOUN_AP_CLAUSE)) {
		if (ap->action_list == NULL) {
			CPMC_NEEDED(NOUN_EXISTS_CPMC, NULL);
			CPMC_NEEDED(NOUN_IS_INP1_CPMC, NULL);
		}
		if (Kinds__Behaviour__is_object(kind_of_noun)) {
			CPMC_NEEDED(NOUN_MATCHES_AS_OBJECT_CPMC, NULL);
		} else {
			CPMC_NEEDED(NOUN_MATCHES_AS_VALUE_CPMC, NULL);
		}
	}

}
#line 147 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	
{
#line 246 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (APClauses__spec(ap, SECOND_AP_CLAUSE)) {
		if (ap->action_list == NULL) {
			CPMC_NEEDED(SECOND_EXISTS_CPMC, NULL);
			CPMC_NEEDED(SECOND_IS_INP2_CPMC, NULL);
		}
		if (Kinds__Behaviour__is_object(kind_of_second)) {
			CPMC_NEEDED(SECOND_MATCHES_AS_OBJECT_CPMC, NULL);
		} else {
			CPMC_NEEDED(SECOND_MATCHES_AS_VALUE_CPMC, NULL);
		}
	}

}
#line 148 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	
{
#line 262 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (APClauses__spec(ap, IN_AP_CLAUSE)) {
		if (actor_is_player == TRUE) {
			CPMC_NEEDED(PLAYER_LOCATION_MATCHES_CPMC, NULL);
		} else {
			CPMC_NEEDED(ACTOR_IS_SOMEWHERE_CPMC, NULL);
			CPMC_NEEDED(ACTOR_LOCATION_MATCHES_CPMC, NULL);
		}
	}

}
#line 149 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	
{
#line 279 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	if (whom) {
		instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
		if (to_be_present) {
			CPMC_NEEDED(PRESENCE_OF_MATCHES_CPMC, NULL);
			CPMC_NEEDED(PRESENCE_OF_IN_SCOPE_CPMC, NULL);
		} else if (Wordings__nonempty(Descriptions__get_calling(whom))) {
			CPMC_NEEDED(LOOP_OVER_SCOPE_CALLING_CPMC, NULL);
		} else {
			CPMC_NEEDED(LOOP_OVER_SCOPE_NOT_CALLING_CPMC, NULL);
		}
	}

}
#line 150 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	
{
#line 296 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	LOOP_OVER_AP_CLAUSES(apoc, ap)
		if ((apoc->stv_to_match) && (apoc->clause_spec))
			CPMC_NEEDED(OPTIONAL_CLAUSE_CPMC, apoc);

}
#line 151 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	
{
#line 305 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	PluginCalls__set_pattern_match_requirements(ap, &cpm_count, needed, needed_apoc);

}
#line 152 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	
{
#line 310 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (APClauses__spec(ap, WHEN_AP_CLAUSE)) {
		CPMC_NEEDED(SET_SELF_TO_ACTOR_CPMC, NULL);
		CPMC_NEEDED(WHEN_CONDITION_HOLDS_CPMC, NULL);
	}

}
#line 153 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;

}
#line 98 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		
{
#line 330 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	int ranges_from[4], ranges_to[4], count[4];
	CPMC_RANGE(ACTOR_CPMCRANGE,   ACTOR_IS_PLAYER_CPMC,   ACTOR_MATCHES_CPMC);
	CPMC_RANGE(ACTION_CPMCRANGE,  ACTION_MATCHES_CPMC,    ACTION_MATCHES_CPMC);
	CPMC_RANGE(DETAILS_CPMCRANGE, NOUN_EXISTS_CPMC,       NO_DEFINED_CPMC_VALUES);
	CPMC_RANGE(WHEN_CPMCRANGE,    SET_SELF_TO_ACTOR_CPMC, WHEN_CONDITION_HOLDS_CPMC);

	CompileConditions__begin();

	if (ActionNameLists__listwise_negated(ap->action_list))
		
{
#line 409 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[ACTOR_CPMCRANGE] > 0) {
		EmitCode__inv(AND_BIP);
		EmitCode__down();
			int range = ACTOR_CPMCRANGE;
			
{
#line 456 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[range] == 0) internal_error("logic error in AP matcher");
	int downs = 0;
	for (int i=0, done=0; i<cpm_count; i++) {
		int cpmc = needed[i];
		if ((cpmc >= ranges_from[range]) && (cpmc <= ranges_to[range])) {
			done++;
			if (done < count[range]) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); downs++;
			}
			ap_clause *apoc = needed_apoc[i];
			
{
#line 477 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (PluginCalls__compile_pattern_match_clause(ap, cpmc) == FALSE)
	switch (cpmc) {

		

		case ACTOR_IS_PLAYER_CPMC:          
{
#line 526 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 482 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_NOT_PLAYER_CPMC:      
{
#line 533 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 483 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_EXISTS_CPMC:         
{
#line 540 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));

}
#line 484 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_DOES_NOT_EXIST_CPMC: 
{
#line 543 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 485 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_MATCHES_CPMC:            
{
#line 550 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_actor_VAR,
		APClauses__spec(ap, ACTOR_AP_CLAUSE), K_object, FALSE);

}
#line 486 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case ACTION_MATCHES_CPMC:           
{
#line 559 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	action_name_list *head = ap->action_list;
	int C = ActionNameLists__length(head);
	if (C > 0) {
		LOGIF(ACTION_PATTERN_COMPILATION, "Emitting action name list: $L", head);

		int neg = ActionNameLists__itemwise_negated(head);
		if (neg) { EmitCode__inv(NOT_BIP); EmitCode__down(); }

		int N = 0, downs = 0;
		LOOP_THROUGH_ANL(L, head) {
			N++;
			if (N < C) { EmitCode__inv(OR_BIP); EmitCode__down(); downs++; }
			if (L->item.nap_listed) {
				EmitCode__inv(INDIRECT0_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						RTNamedActionPatterns__test_fn_iname(L->item.nap_listed));
				EmitCode__up();
			} else {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
					EmitCode__val_iname(K_value,
						RTActions__double_sharp(L->item.action_listed));
				EmitCode__up();
			}
		}
		while (downs > 0) { EmitCode__up(); downs--; }

		if (neg) EmitCode__up();
	} else {
		EmitCode__val_true(); 
	}

}
#line 490 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case NOUN_EXISTS_CPMC:              
{
#line 604 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));

}
#line 494 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_IS_INP1_CPMC:             
{
#line 607 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP1_HL));
	EmitCode__up();

}
#line 495 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_OBJECT_CPMC:   
{
#line 614 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_noun_VAR,
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 496 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_VALUE_CPMC:    
{
#line 618 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_noun),
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 497 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case SECOND_EXISTS_CPMC:            
{
#line 626 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));

}
#line 499 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_IS_INP2_CPMC:           
{
#line 629 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP2_HL));
	EmitCode__up();

}
#line 500 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_OBJECT_CPMC: 
{
#line 636 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_second_noun_VAR,
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 501 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_VALUE_CPMC:  
{
#line 640 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_second),
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 502 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PLAYER_LOCATION_MATCHES_CPMC:  
{
#line 649 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(real_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 504 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_SOMEWHERE_CPMC:       
{
#line 659 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(ACTOR_LOCATION_HL));
		EmitCode__call(Hierarchy__find(LOCATIONOF_HL));
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 505 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_LOCATION_MATCHES_CPMC:   
{
#line 671 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(actor_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 506 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PARAMETER_MATCHES_CPMC:        
{
#line 775 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	nonlocal_variable *par_var = NonlocalVariables__parameter_object_variable();
	kind *saved_kind = NonlocalVariables__kind(par_var);
	NonlocalVariables__set_kind(par_var, ap->parameter_kind);
	RTActionPatterns__variable_matches_specification(par_var,
		APClauses__spec(ap, PARAMETRIC_AP_CLAUSE), ap->parameter_kind, FALSE);
	NonlocalVariables__set_kind(par_var, saved_kind);

}
#line 508 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case OPTIONAL_CLAUSE_CPMC:          
{
#line 783 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	kind *K = SharedVariables__get_kind(apoc->stv_to_match);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_existing_variable(apoc->stv_to_match->underlying_var, K),
		apoc->clause_spec, K, APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT));

}
#line 510 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PRESENCE_OF_MATCHES_CPMC:      
{
#line 686 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(RTInstances__value_iname(to_be_present), K_object),
		whom, K_object, FALSE);

}
#line 512 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case PRESENCE_OF_IN_SCOPE_CPMC:     
{
#line 695 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	EmitCode__call(Hierarchy__find(TESTSCOPE_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(to_be_present));
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
	EmitCode__up();

}
#line 513 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_CALLING_CPMC:  
{
#line 712 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	wording PC = Descriptions__get_calling(whom);
	local_variable *lvar = LocalVariables__ensure_calling(PC,
		Specifications__to_kind(whom));
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, lvar_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 514 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_NOT_CALLING_CPMC: 
{
#line 744 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 515 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case SET_SELF_TO_ACTOR_CPMC:        
{
#line 794 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
		EmitCode__val_true();
	EmitCode__up();

}
#line 519 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case WHEN_CONDITION_HOLDS_CPMC:     
{
#line 808 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CompileValues__to_code_val(APClauses__spec(ap, WHEN_AP_CLAUSE));

}
#line 520 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
	}

}
#line 467 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 413 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	}
	if (count[WHEN_CPMCRANGE] > 0) {
		EmitCode__inv(AND_BIP);
		EmitCode__down();
	}
	EmitCode__inv(NOT_BIP);
	EmitCode__down();
	if ((count[ACTION_CPMCRANGE] == 0) && (count[DETAILS_CPMCRANGE] == 0)) {
		EmitCode__val_false();
	} else {
		if ((count[ACTION_CPMCRANGE] > 0) && (count[DETAILS_CPMCRANGE] > 0)) {
			EmitCode__inv(AND_BIP);
			EmitCode__down();
		}
		if (count[ACTION_CPMCRANGE] > 0) {
			int range = ACTION_CPMCRANGE;
			
{
#line 456 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[range] == 0) internal_error("logic error in AP matcher");
	int downs = 0;
	for (int i=0, done=0; i<cpm_count; i++) {
		int cpmc = needed[i];
		if ((cpmc >= ranges_from[range]) && (cpmc <= ranges_to[range])) {
			done++;
			if (done < count[range]) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); downs++;
			}
			ap_clause *apoc = needed_apoc[i];
			
{
#line 477 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (PluginCalls__compile_pattern_match_clause(ap, cpmc) == FALSE)
	switch (cpmc) {

		

		case ACTOR_IS_PLAYER_CPMC:          
{
#line 526 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 482 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_NOT_PLAYER_CPMC:      
{
#line 533 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 483 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_EXISTS_CPMC:         
{
#line 540 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));

}
#line 484 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_DOES_NOT_EXIST_CPMC: 
{
#line 543 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 485 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_MATCHES_CPMC:            
{
#line 550 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_actor_VAR,
		APClauses__spec(ap, ACTOR_AP_CLAUSE), K_object, FALSE);

}
#line 486 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case ACTION_MATCHES_CPMC:           
{
#line 559 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	action_name_list *head = ap->action_list;
	int C = ActionNameLists__length(head);
	if (C > 0) {
		LOGIF(ACTION_PATTERN_COMPILATION, "Emitting action name list: $L", head);

		int neg = ActionNameLists__itemwise_negated(head);
		if (neg) { EmitCode__inv(NOT_BIP); EmitCode__down(); }

		int N = 0, downs = 0;
		LOOP_THROUGH_ANL(L, head) {
			N++;
			if (N < C) { EmitCode__inv(OR_BIP); EmitCode__down(); downs++; }
			if (L->item.nap_listed) {
				EmitCode__inv(INDIRECT0_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						RTNamedActionPatterns__test_fn_iname(L->item.nap_listed));
				EmitCode__up();
			} else {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
					EmitCode__val_iname(K_value,
						RTActions__double_sharp(L->item.action_listed));
				EmitCode__up();
			}
		}
		while (downs > 0) { EmitCode__up(); downs--; }

		if (neg) EmitCode__up();
	} else {
		EmitCode__val_true(); 
	}

}
#line 490 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case NOUN_EXISTS_CPMC:              
{
#line 604 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));

}
#line 494 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_IS_INP1_CPMC:             
{
#line 607 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP1_HL));
	EmitCode__up();

}
#line 495 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_OBJECT_CPMC:   
{
#line 614 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_noun_VAR,
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 496 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_VALUE_CPMC:    
{
#line 618 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_noun),
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 497 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case SECOND_EXISTS_CPMC:            
{
#line 626 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));

}
#line 499 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_IS_INP2_CPMC:           
{
#line 629 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP2_HL));
	EmitCode__up();

}
#line 500 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_OBJECT_CPMC: 
{
#line 636 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_second_noun_VAR,
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 501 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_VALUE_CPMC:  
{
#line 640 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_second),
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 502 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PLAYER_LOCATION_MATCHES_CPMC:  
{
#line 649 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(real_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 504 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_SOMEWHERE_CPMC:       
{
#line 659 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(ACTOR_LOCATION_HL));
		EmitCode__call(Hierarchy__find(LOCATIONOF_HL));
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 505 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_LOCATION_MATCHES_CPMC:   
{
#line 671 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(actor_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 506 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PARAMETER_MATCHES_CPMC:        
{
#line 775 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	nonlocal_variable *par_var = NonlocalVariables__parameter_object_variable();
	kind *saved_kind = NonlocalVariables__kind(par_var);
	NonlocalVariables__set_kind(par_var, ap->parameter_kind);
	RTActionPatterns__variable_matches_specification(par_var,
		APClauses__spec(ap, PARAMETRIC_AP_CLAUSE), ap->parameter_kind, FALSE);
	NonlocalVariables__set_kind(par_var, saved_kind);

}
#line 508 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case OPTIONAL_CLAUSE_CPMC:          
{
#line 783 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	kind *K = SharedVariables__get_kind(apoc->stv_to_match);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_existing_variable(apoc->stv_to_match->underlying_var, K),
		apoc->clause_spec, K, APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT));

}
#line 510 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PRESENCE_OF_MATCHES_CPMC:      
{
#line 686 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(RTInstances__value_iname(to_be_present), K_object),
		whom, K_object, FALSE);

}
#line 512 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case PRESENCE_OF_IN_SCOPE_CPMC:     
{
#line 695 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	EmitCode__call(Hierarchy__find(TESTSCOPE_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(to_be_present));
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
	EmitCode__up();

}
#line 513 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_CALLING_CPMC:  
{
#line 712 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	wording PC = Descriptions__get_calling(whom);
	local_variable *lvar = LocalVariables__ensure_calling(PC,
		Specifications__to_kind(whom));
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, lvar_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 514 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_NOT_CALLING_CPMC: 
{
#line 744 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 515 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case SET_SELF_TO_ACTOR_CPMC:        
{
#line 794 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
		EmitCode__val_true();
	EmitCode__up();

}
#line 519 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case WHEN_CONDITION_HOLDS_CPMC:     
{
#line 808 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CompileValues__to_code_val(APClauses__spec(ap, WHEN_AP_CLAUSE));

}
#line 520 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
	}

}
#line 467 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 430 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
		if (count[DETAILS_CPMCRANGE] > 0) {
			int range = DETAILS_CPMCRANGE;
			
{
#line 456 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[range] == 0) internal_error("logic error in AP matcher");
	int downs = 0;
	for (int i=0, done=0; i<cpm_count; i++) {
		int cpmc = needed[i];
		if ((cpmc >= ranges_from[range]) && (cpmc <= ranges_to[range])) {
			done++;
			if (done < count[range]) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); downs++;
			}
			ap_clause *apoc = needed_apoc[i];
			
{
#line 477 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (PluginCalls__compile_pattern_match_clause(ap, cpmc) == FALSE)
	switch (cpmc) {

		

		case ACTOR_IS_PLAYER_CPMC:          
{
#line 526 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 482 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_NOT_PLAYER_CPMC:      
{
#line 533 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 483 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_EXISTS_CPMC:         
{
#line 540 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));

}
#line 484 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_DOES_NOT_EXIST_CPMC: 
{
#line 543 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 485 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_MATCHES_CPMC:            
{
#line 550 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_actor_VAR,
		APClauses__spec(ap, ACTOR_AP_CLAUSE), K_object, FALSE);

}
#line 486 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case ACTION_MATCHES_CPMC:           
{
#line 559 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	action_name_list *head = ap->action_list;
	int C = ActionNameLists__length(head);
	if (C > 0) {
		LOGIF(ACTION_PATTERN_COMPILATION, "Emitting action name list: $L", head);

		int neg = ActionNameLists__itemwise_negated(head);
		if (neg) { EmitCode__inv(NOT_BIP); EmitCode__down(); }

		int N = 0, downs = 0;
		LOOP_THROUGH_ANL(L, head) {
			N++;
			if (N < C) { EmitCode__inv(OR_BIP); EmitCode__down(); downs++; }
			if (L->item.nap_listed) {
				EmitCode__inv(INDIRECT0_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						RTNamedActionPatterns__test_fn_iname(L->item.nap_listed));
				EmitCode__up();
			} else {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
					EmitCode__val_iname(K_value,
						RTActions__double_sharp(L->item.action_listed));
				EmitCode__up();
			}
		}
		while (downs > 0) { EmitCode__up(); downs--; }

		if (neg) EmitCode__up();
	} else {
		EmitCode__val_true(); 
	}

}
#line 490 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case NOUN_EXISTS_CPMC:              
{
#line 604 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));

}
#line 494 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_IS_INP1_CPMC:             
{
#line 607 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP1_HL));
	EmitCode__up();

}
#line 495 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_OBJECT_CPMC:   
{
#line 614 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_noun_VAR,
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 496 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_VALUE_CPMC:    
{
#line 618 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_noun),
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 497 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case SECOND_EXISTS_CPMC:            
{
#line 626 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));

}
#line 499 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_IS_INP2_CPMC:           
{
#line 629 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP2_HL));
	EmitCode__up();

}
#line 500 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_OBJECT_CPMC: 
{
#line 636 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_second_noun_VAR,
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 501 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_VALUE_CPMC:  
{
#line 640 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_second),
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 502 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PLAYER_LOCATION_MATCHES_CPMC:  
{
#line 649 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(real_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 504 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_SOMEWHERE_CPMC:       
{
#line 659 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(ACTOR_LOCATION_HL));
		EmitCode__call(Hierarchy__find(LOCATIONOF_HL));
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 505 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_LOCATION_MATCHES_CPMC:   
{
#line 671 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(actor_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 506 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PARAMETER_MATCHES_CPMC:        
{
#line 775 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	nonlocal_variable *par_var = NonlocalVariables__parameter_object_variable();
	kind *saved_kind = NonlocalVariables__kind(par_var);
	NonlocalVariables__set_kind(par_var, ap->parameter_kind);
	RTActionPatterns__variable_matches_specification(par_var,
		APClauses__spec(ap, PARAMETRIC_AP_CLAUSE), ap->parameter_kind, FALSE);
	NonlocalVariables__set_kind(par_var, saved_kind);

}
#line 508 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case OPTIONAL_CLAUSE_CPMC:          
{
#line 783 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	kind *K = SharedVariables__get_kind(apoc->stv_to_match);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_existing_variable(apoc->stv_to_match->underlying_var, K),
		apoc->clause_spec, K, APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT));

}
#line 510 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PRESENCE_OF_MATCHES_CPMC:      
{
#line 686 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(RTInstances__value_iname(to_be_present), K_object),
		whom, K_object, FALSE);

}
#line 512 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case PRESENCE_OF_IN_SCOPE_CPMC:     
{
#line 695 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	EmitCode__call(Hierarchy__find(TESTSCOPE_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(to_be_present));
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
	EmitCode__up();

}
#line 513 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_CALLING_CPMC:  
{
#line 712 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	wording PC = Descriptions__get_calling(whom);
	local_variable *lvar = LocalVariables__ensure_calling(PC,
		Specifications__to_kind(whom));
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, lvar_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 514 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_NOT_CALLING_CPMC: 
{
#line 744 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 515 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case SET_SELF_TO_ACTOR_CPMC:        
{
#line 794 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
		EmitCode__val_true();
	EmitCode__up();

}
#line 519 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case WHEN_CONDITION_HOLDS_CPMC:     
{
#line 808 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CompileValues__to_code_val(APClauses__spec(ap, WHEN_AP_CLAUSE));

}
#line 520 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
	}

}
#line 467 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 434 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
		if ((count[ACTION_CPMCRANGE] > 0) && (count[DETAILS_CPMCRANGE] > 0))
			EmitCode__up();
	}
	EmitCode__up();
	if (count[WHEN_CPMCRANGE] > 0) {
		int range = WHEN_CPMCRANGE;
		
{
#line 456 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[range] == 0) internal_error("logic error in AP matcher");
	int downs = 0;
	for (int i=0, done=0; i<cpm_count; i++) {
		int cpmc = needed[i];
		if ((cpmc >= ranges_from[range]) && (cpmc <= ranges_to[range])) {
			done++;
			if (done < count[range]) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); downs++;
			}
			ap_clause *apoc = needed_apoc[i];
			
{
#line 477 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (PluginCalls__compile_pattern_match_clause(ap, cpmc) == FALSE)
	switch (cpmc) {

		

		case ACTOR_IS_PLAYER_CPMC:          
{
#line 526 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 482 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_NOT_PLAYER_CPMC:      
{
#line 533 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 483 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_EXISTS_CPMC:         
{
#line 540 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));

}
#line 484 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_DOES_NOT_EXIST_CPMC: 
{
#line 543 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 485 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_MATCHES_CPMC:            
{
#line 550 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_actor_VAR,
		APClauses__spec(ap, ACTOR_AP_CLAUSE), K_object, FALSE);

}
#line 486 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case ACTION_MATCHES_CPMC:           
{
#line 559 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	action_name_list *head = ap->action_list;
	int C = ActionNameLists__length(head);
	if (C > 0) {
		LOGIF(ACTION_PATTERN_COMPILATION, "Emitting action name list: $L", head);

		int neg = ActionNameLists__itemwise_negated(head);
		if (neg) { EmitCode__inv(NOT_BIP); EmitCode__down(); }

		int N = 0, downs = 0;
		LOOP_THROUGH_ANL(L, head) {
			N++;
			if (N < C) { EmitCode__inv(OR_BIP); EmitCode__down(); downs++; }
			if (L->item.nap_listed) {
				EmitCode__inv(INDIRECT0_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						RTNamedActionPatterns__test_fn_iname(L->item.nap_listed));
				EmitCode__up();
			} else {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
					EmitCode__val_iname(K_value,
						RTActions__double_sharp(L->item.action_listed));
				EmitCode__up();
			}
		}
		while (downs > 0) { EmitCode__up(); downs--; }

		if (neg) EmitCode__up();
	} else {
		EmitCode__val_true(); 
	}

}
#line 490 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case NOUN_EXISTS_CPMC:              
{
#line 604 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));

}
#line 494 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_IS_INP1_CPMC:             
{
#line 607 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP1_HL));
	EmitCode__up();

}
#line 495 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_OBJECT_CPMC:   
{
#line 614 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_noun_VAR,
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 496 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_VALUE_CPMC:    
{
#line 618 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_noun),
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 497 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case SECOND_EXISTS_CPMC:            
{
#line 626 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));

}
#line 499 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_IS_INP2_CPMC:           
{
#line 629 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP2_HL));
	EmitCode__up();

}
#line 500 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_OBJECT_CPMC: 
{
#line 636 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_second_noun_VAR,
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 501 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_VALUE_CPMC:  
{
#line 640 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_second),
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 502 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PLAYER_LOCATION_MATCHES_CPMC:  
{
#line 649 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(real_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 504 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_SOMEWHERE_CPMC:       
{
#line 659 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(ACTOR_LOCATION_HL));
		EmitCode__call(Hierarchy__find(LOCATIONOF_HL));
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 505 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_LOCATION_MATCHES_CPMC:   
{
#line 671 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(actor_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 506 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PARAMETER_MATCHES_CPMC:        
{
#line 775 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	nonlocal_variable *par_var = NonlocalVariables__parameter_object_variable();
	kind *saved_kind = NonlocalVariables__kind(par_var);
	NonlocalVariables__set_kind(par_var, ap->parameter_kind);
	RTActionPatterns__variable_matches_specification(par_var,
		APClauses__spec(ap, PARAMETRIC_AP_CLAUSE), ap->parameter_kind, FALSE);
	NonlocalVariables__set_kind(par_var, saved_kind);

}
#line 508 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case OPTIONAL_CLAUSE_CPMC:          
{
#line 783 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	kind *K = SharedVariables__get_kind(apoc->stv_to_match);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_existing_variable(apoc->stv_to_match->underlying_var, K),
		apoc->clause_spec, K, APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT));

}
#line 510 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PRESENCE_OF_MATCHES_CPMC:      
{
#line 686 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(RTInstances__value_iname(to_be_present), K_object),
		whom, K_object, FALSE);

}
#line 512 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case PRESENCE_OF_IN_SCOPE_CPMC:     
{
#line 695 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	EmitCode__call(Hierarchy__find(TESTSCOPE_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(to_be_present));
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
	EmitCode__up();

}
#line 513 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_CALLING_CPMC:  
{
#line 712 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	wording PC = Descriptions__get_calling(whom);
	local_variable *lvar = LocalVariables__ensure_calling(PC,
		Specifications__to_kind(whom));
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, lvar_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 514 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_NOT_CALLING_CPMC: 
{
#line 744 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 515 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case SET_SELF_TO_ACTOR_CPMC:        
{
#line 794 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
		EmitCode__val_true();
	EmitCode__up();

}
#line 519 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case WHEN_CONDITION_HOLDS_CPMC:     
{
#line 808 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CompileValues__to_code_val(APClauses__spec(ap, WHEN_AP_CLAUSE));

}
#line 520 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
	}

}
#line 467 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 442 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		EmitCode__up();
	}
	if (count[ACTOR_CPMCRANGE] > 0) EmitCode__up();

}
#line 339 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"

	else
		
{
#line 360 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	int downs = 0;
	if (count[ACTION_CPMCRANGE] > 0) {
		if (count[ACTOR_CPMCRANGE] + count[DETAILS_CPMCRANGE] +
			count[WHEN_CPMCRANGE] > 0) {
			EmitCode__inv(AND_BIP);
			EmitCode__down(); downs++;
		}
		int range = ACTION_CPMCRANGE;
		
{
#line 456 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[range] == 0) internal_error("logic error in AP matcher");
	int downs = 0;
	for (int i=0, done=0; i<cpm_count; i++) {
		int cpmc = needed[i];
		if ((cpmc >= ranges_from[range]) && (cpmc <= ranges_to[range])) {
			done++;
			if (done < count[range]) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); downs++;
			}
			ap_clause *apoc = needed_apoc[i];
			
{
#line 477 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (PluginCalls__compile_pattern_match_clause(ap, cpmc) == FALSE)
	switch (cpmc) {

		

		case ACTOR_IS_PLAYER_CPMC:          
{
#line 526 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 482 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_NOT_PLAYER_CPMC:      
{
#line 533 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 483 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_EXISTS_CPMC:         
{
#line 540 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));

}
#line 484 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_DOES_NOT_EXIST_CPMC: 
{
#line 543 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 485 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_MATCHES_CPMC:            
{
#line 550 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_actor_VAR,
		APClauses__spec(ap, ACTOR_AP_CLAUSE), K_object, FALSE);

}
#line 486 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case ACTION_MATCHES_CPMC:           
{
#line 559 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	action_name_list *head = ap->action_list;
	int C = ActionNameLists__length(head);
	if (C > 0) {
		LOGIF(ACTION_PATTERN_COMPILATION, "Emitting action name list: $L", head);

		int neg = ActionNameLists__itemwise_negated(head);
		if (neg) { EmitCode__inv(NOT_BIP); EmitCode__down(); }

		int N = 0, downs = 0;
		LOOP_THROUGH_ANL(L, head) {
			N++;
			if (N < C) { EmitCode__inv(OR_BIP); EmitCode__down(); downs++; }
			if (L->item.nap_listed) {
				EmitCode__inv(INDIRECT0_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						RTNamedActionPatterns__test_fn_iname(L->item.nap_listed));
				EmitCode__up();
			} else {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
					EmitCode__val_iname(K_value,
						RTActions__double_sharp(L->item.action_listed));
				EmitCode__up();
			}
		}
		while (downs > 0) { EmitCode__up(); downs--; }

		if (neg) EmitCode__up();
	} else {
		EmitCode__val_true(); 
	}

}
#line 490 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case NOUN_EXISTS_CPMC:              
{
#line 604 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));

}
#line 494 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_IS_INP1_CPMC:             
{
#line 607 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP1_HL));
	EmitCode__up();

}
#line 495 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_OBJECT_CPMC:   
{
#line 614 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_noun_VAR,
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 496 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_VALUE_CPMC:    
{
#line 618 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_noun),
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 497 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case SECOND_EXISTS_CPMC:            
{
#line 626 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));

}
#line 499 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_IS_INP2_CPMC:           
{
#line 629 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP2_HL));
	EmitCode__up();

}
#line 500 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_OBJECT_CPMC: 
{
#line 636 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_second_noun_VAR,
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 501 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_VALUE_CPMC:  
{
#line 640 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_second),
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 502 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PLAYER_LOCATION_MATCHES_CPMC:  
{
#line 649 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(real_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 504 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_SOMEWHERE_CPMC:       
{
#line 659 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(ACTOR_LOCATION_HL));
		EmitCode__call(Hierarchy__find(LOCATIONOF_HL));
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 505 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_LOCATION_MATCHES_CPMC:   
{
#line 671 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(actor_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 506 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PARAMETER_MATCHES_CPMC:        
{
#line 775 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	nonlocal_variable *par_var = NonlocalVariables__parameter_object_variable();
	kind *saved_kind = NonlocalVariables__kind(par_var);
	NonlocalVariables__set_kind(par_var, ap->parameter_kind);
	RTActionPatterns__variable_matches_specification(par_var,
		APClauses__spec(ap, PARAMETRIC_AP_CLAUSE), ap->parameter_kind, FALSE);
	NonlocalVariables__set_kind(par_var, saved_kind);

}
#line 508 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case OPTIONAL_CLAUSE_CPMC:          
{
#line 783 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	kind *K = SharedVariables__get_kind(apoc->stv_to_match);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_existing_variable(apoc->stv_to_match->underlying_var, K),
		apoc->clause_spec, K, APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT));

}
#line 510 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PRESENCE_OF_MATCHES_CPMC:      
{
#line 686 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(RTInstances__value_iname(to_be_present), K_object),
		whom, K_object, FALSE);

}
#line 512 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case PRESENCE_OF_IN_SCOPE_CPMC:     
{
#line 695 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	EmitCode__call(Hierarchy__find(TESTSCOPE_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(to_be_present));
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
	EmitCode__up();

}
#line 513 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_CALLING_CPMC:  
{
#line 712 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	wording PC = Descriptions__get_calling(whom);
	local_variable *lvar = LocalVariables__ensure_calling(PC,
		Specifications__to_kind(whom));
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, lvar_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 514 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_NOT_CALLING_CPMC: 
{
#line 744 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 515 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case SET_SELF_TO_ACTOR_CPMC:        
{
#line 794 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
		EmitCode__val_true();
	EmitCode__up();

}
#line 519 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case WHEN_CONDITION_HOLDS_CPMC:     
{
#line 808 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CompileValues__to_code_val(APClauses__spec(ap, WHEN_AP_CLAUSE));

}
#line 520 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
	}

}
#line 467 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 368 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	}
	if (count[ACTOR_CPMCRANGE] > 0) {
		if (count[DETAILS_CPMCRANGE] + count[WHEN_CPMCRANGE] > 0) {
			EmitCode__inv(AND_BIP);
			EmitCode__down(); downs++;
		}
		int range = ACTOR_CPMCRANGE;
		
{
#line 456 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[range] == 0) internal_error("logic error in AP matcher");
	int downs = 0;
	for (int i=0, done=0; i<cpm_count; i++) {
		int cpmc = needed[i];
		if ((cpmc >= ranges_from[range]) && (cpmc <= ranges_to[range])) {
			done++;
			if (done < count[range]) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); downs++;
			}
			ap_clause *apoc = needed_apoc[i];
			
{
#line 477 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (PluginCalls__compile_pattern_match_clause(ap, cpmc) == FALSE)
	switch (cpmc) {

		

		case ACTOR_IS_PLAYER_CPMC:          
{
#line 526 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 482 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_NOT_PLAYER_CPMC:      
{
#line 533 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 483 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_EXISTS_CPMC:         
{
#line 540 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));

}
#line 484 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_DOES_NOT_EXIST_CPMC: 
{
#line 543 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 485 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_MATCHES_CPMC:            
{
#line 550 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_actor_VAR,
		APClauses__spec(ap, ACTOR_AP_CLAUSE), K_object, FALSE);

}
#line 486 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case ACTION_MATCHES_CPMC:           
{
#line 559 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	action_name_list *head = ap->action_list;
	int C = ActionNameLists__length(head);
	if (C > 0) {
		LOGIF(ACTION_PATTERN_COMPILATION, "Emitting action name list: $L", head);

		int neg = ActionNameLists__itemwise_negated(head);
		if (neg) { EmitCode__inv(NOT_BIP); EmitCode__down(); }

		int N = 0, downs = 0;
		LOOP_THROUGH_ANL(L, head) {
			N++;
			if (N < C) { EmitCode__inv(OR_BIP); EmitCode__down(); downs++; }
			if (L->item.nap_listed) {
				EmitCode__inv(INDIRECT0_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						RTNamedActionPatterns__test_fn_iname(L->item.nap_listed));
				EmitCode__up();
			} else {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
					EmitCode__val_iname(K_value,
						RTActions__double_sharp(L->item.action_listed));
				EmitCode__up();
			}
		}
		while (downs > 0) { EmitCode__up(); downs--; }

		if (neg) EmitCode__up();
	} else {
		EmitCode__val_true(); 
	}

}
#line 490 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case NOUN_EXISTS_CPMC:              
{
#line 604 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));

}
#line 494 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_IS_INP1_CPMC:             
{
#line 607 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP1_HL));
	EmitCode__up();

}
#line 495 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_OBJECT_CPMC:   
{
#line 614 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_noun_VAR,
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 496 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_VALUE_CPMC:    
{
#line 618 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_noun),
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 497 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case SECOND_EXISTS_CPMC:            
{
#line 626 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));

}
#line 499 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_IS_INP2_CPMC:           
{
#line 629 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP2_HL));
	EmitCode__up();

}
#line 500 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_OBJECT_CPMC: 
{
#line 636 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_second_noun_VAR,
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 501 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_VALUE_CPMC:  
{
#line 640 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_second),
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 502 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PLAYER_LOCATION_MATCHES_CPMC:  
{
#line 649 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(real_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 504 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_SOMEWHERE_CPMC:       
{
#line 659 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(ACTOR_LOCATION_HL));
		EmitCode__call(Hierarchy__find(LOCATIONOF_HL));
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 505 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_LOCATION_MATCHES_CPMC:   
{
#line 671 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(actor_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 506 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PARAMETER_MATCHES_CPMC:        
{
#line 775 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	nonlocal_variable *par_var = NonlocalVariables__parameter_object_variable();
	kind *saved_kind = NonlocalVariables__kind(par_var);
	NonlocalVariables__set_kind(par_var, ap->parameter_kind);
	RTActionPatterns__variable_matches_specification(par_var,
		APClauses__spec(ap, PARAMETRIC_AP_CLAUSE), ap->parameter_kind, FALSE);
	NonlocalVariables__set_kind(par_var, saved_kind);

}
#line 508 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case OPTIONAL_CLAUSE_CPMC:          
{
#line 783 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	kind *K = SharedVariables__get_kind(apoc->stv_to_match);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_existing_variable(apoc->stv_to_match->underlying_var, K),
		apoc->clause_spec, K, APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT));

}
#line 510 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PRESENCE_OF_MATCHES_CPMC:      
{
#line 686 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(RTInstances__value_iname(to_be_present), K_object),
		whom, K_object, FALSE);

}
#line 512 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case PRESENCE_OF_IN_SCOPE_CPMC:     
{
#line 695 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	EmitCode__call(Hierarchy__find(TESTSCOPE_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(to_be_present));
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
	EmitCode__up();

}
#line 513 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_CALLING_CPMC:  
{
#line 712 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	wording PC = Descriptions__get_calling(whom);
	local_variable *lvar = LocalVariables__ensure_calling(PC,
		Specifications__to_kind(whom));
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, lvar_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 514 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_NOT_CALLING_CPMC: 
{
#line 744 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 515 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case SET_SELF_TO_ACTOR_CPMC:        
{
#line 794 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
		EmitCode__val_true();
	EmitCode__up();

}
#line 519 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case WHEN_CONDITION_HOLDS_CPMC:     
{
#line 808 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CompileValues__to_code_val(APClauses__spec(ap, WHEN_AP_CLAUSE));

}
#line 520 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
	}

}
#line 467 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 376 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	}
	if (count[DETAILS_CPMCRANGE] > 0) {
		if (count[WHEN_CPMCRANGE] > 0) {
			EmitCode__inv(AND_BIP);
			EmitCode__down(); downs++;
		}
		int range = DETAILS_CPMCRANGE;
		
{
#line 456 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[range] == 0) internal_error("logic error in AP matcher");
	int downs = 0;
	for (int i=0, done=0; i<cpm_count; i++) {
		int cpmc = needed[i];
		if ((cpmc >= ranges_from[range]) && (cpmc <= ranges_to[range])) {
			done++;
			if (done < count[range]) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); downs++;
			}
			ap_clause *apoc = needed_apoc[i];
			
{
#line 477 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (PluginCalls__compile_pattern_match_clause(ap, cpmc) == FALSE)
	switch (cpmc) {

		

		case ACTOR_IS_PLAYER_CPMC:          
{
#line 526 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 482 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_NOT_PLAYER_CPMC:      
{
#line 533 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 483 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_EXISTS_CPMC:         
{
#line 540 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));

}
#line 484 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_DOES_NOT_EXIST_CPMC: 
{
#line 543 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 485 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_MATCHES_CPMC:            
{
#line 550 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_actor_VAR,
		APClauses__spec(ap, ACTOR_AP_CLAUSE), K_object, FALSE);

}
#line 486 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case ACTION_MATCHES_CPMC:           
{
#line 559 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	action_name_list *head = ap->action_list;
	int C = ActionNameLists__length(head);
	if (C > 0) {
		LOGIF(ACTION_PATTERN_COMPILATION, "Emitting action name list: $L", head);

		int neg = ActionNameLists__itemwise_negated(head);
		if (neg) { EmitCode__inv(NOT_BIP); EmitCode__down(); }

		int N = 0, downs = 0;
		LOOP_THROUGH_ANL(L, head) {
			N++;
			if (N < C) { EmitCode__inv(OR_BIP); EmitCode__down(); downs++; }
			if (L->item.nap_listed) {
				EmitCode__inv(INDIRECT0_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						RTNamedActionPatterns__test_fn_iname(L->item.nap_listed));
				EmitCode__up();
			} else {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
					EmitCode__val_iname(K_value,
						RTActions__double_sharp(L->item.action_listed));
				EmitCode__up();
			}
		}
		while (downs > 0) { EmitCode__up(); downs--; }

		if (neg) EmitCode__up();
	} else {
		EmitCode__val_true(); 
	}

}
#line 490 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case NOUN_EXISTS_CPMC:              
{
#line 604 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));

}
#line 494 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_IS_INP1_CPMC:             
{
#line 607 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP1_HL));
	EmitCode__up();

}
#line 495 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_OBJECT_CPMC:   
{
#line 614 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_noun_VAR,
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 496 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_VALUE_CPMC:    
{
#line 618 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_noun),
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 497 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case SECOND_EXISTS_CPMC:            
{
#line 626 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));

}
#line 499 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_IS_INP2_CPMC:           
{
#line 629 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP2_HL));
	EmitCode__up();

}
#line 500 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_OBJECT_CPMC: 
{
#line 636 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_second_noun_VAR,
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 501 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_VALUE_CPMC:  
{
#line 640 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_second),
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 502 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PLAYER_LOCATION_MATCHES_CPMC:  
{
#line 649 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(real_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 504 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_SOMEWHERE_CPMC:       
{
#line 659 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(ACTOR_LOCATION_HL));
		EmitCode__call(Hierarchy__find(LOCATIONOF_HL));
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 505 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_LOCATION_MATCHES_CPMC:   
{
#line 671 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(actor_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 506 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PARAMETER_MATCHES_CPMC:        
{
#line 775 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	nonlocal_variable *par_var = NonlocalVariables__parameter_object_variable();
	kind *saved_kind = NonlocalVariables__kind(par_var);
	NonlocalVariables__set_kind(par_var, ap->parameter_kind);
	RTActionPatterns__variable_matches_specification(par_var,
		APClauses__spec(ap, PARAMETRIC_AP_CLAUSE), ap->parameter_kind, FALSE);
	NonlocalVariables__set_kind(par_var, saved_kind);

}
#line 508 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case OPTIONAL_CLAUSE_CPMC:          
{
#line 783 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	kind *K = SharedVariables__get_kind(apoc->stv_to_match);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_existing_variable(apoc->stv_to_match->underlying_var, K),
		apoc->clause_spec, K, APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT));

}
#line 510 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PRESENCE_OF_MATCHES_CPMC:      
{
#line 686 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(RTInstances__value_iname(to_be_present), K_object),
		whom, K_object, FALSE);

}
#line 512 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case PRESENCE_OF_IN_SCOPE_CPMC:     
{
#line 695 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	EmitCode__call(Hierarchy__find(TESTSCOPE_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(to_be_present));
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
	EmitCode__up();

}
#line 513 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_CALLING_CPMC:  
{
#line 712 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	wording PC = Descriptions__get_calling(whom);
	local_variable *lvar = LocalVariables__ensure_calling(PC,
		Specifications__to_kind(whom));
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, lvar_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 514 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_NOT_CALLING_CPMC: 
{
#line 744 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 515 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case SET_SELF_TO_ACTOR_CPMC:        
{
#line 794 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
		EmitCode__val_true();
	EmitCode__up();

}
#line 519 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case WHEN_CONDITION_HOLDS_CPMC:     
{
#line 808 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CompileValues__to_code_val(APClauses__spec(ap, WHEN_AP_CLAUSE));

}
#line 520 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
	}

}
#line 467 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 384 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	}
	if (count[WHEN_CPMCRANGE] > 0) {
		int range = WHEN_CPMCRANGE;
		
{
#line 456 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (count[range] == 0) internal_error("logic error in AP matcher");
	int downs = 0;
	for (int i=0, done=0; i<cpm_count; i++) {
		int cpmc = needed[i];
		if ((cpmc >= ranges_from[range]) && (cpmc <= ranges_to[range])) {
			done++;
			if (done < count[range]) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); downs++;
			}
			ap_clause *apoc = needed_apoc[i];
			
{
#line 477 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (PluginCalls__compile_pattern_match_clause(ap, cpmc) == FALSE)
	switch (cpmc) {

		

		case ACTOR_IS_PLAYER_CPMC:          
{
#line 526 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 482 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_NOT_PLAYER_CPMC:      
{
#line 533 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(PLAYER_HL));
	EmitCode__up();

}
#line 483 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_EXISTS_CPMC:         
{
#line 540 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));

}
#line 484 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case REQUESTER_DOES_NOT_EXIST_CPMC: 
{
#line 543 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(ACT_REQUESTER_HL));
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 485 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_MATCHES_CPMC:            
{
#line 550 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_actor_VAR,
		APClauses__spec(ap, ACTOR_AP_CLAUSE), K_object, FALSE);

}
#line 486 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case ACTION_MATCHES_CPMC:           
{
#line 559 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	action_name_list *head = ap->action_list;
	int C = ActionNameLists__length(head);
	if (C > 0) {
		LOGIF(ACTION_PATTERN_COMPILATION, "Emitting action name list: $L", head);

		int neg = ActionNameLists__itemwise_negated(head);
		if (neg) { EmitCode__inv(NOT_BIP); EmitCode__down(); }

		int N = 0, downs = 0;
		LOOP_THROUGH_ANL(L, head) {
			N++;
			if (N < C) { EmitCode__inv(OR_BIP); EmitCode__down(); downs++; }
			if (L->item.nap_listed) {
				EmitCode__inv(INDIRECT0_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value,
						RTNamedActionPatterns__test_fn_iname(L->item.nap_listed));
				EmitCode__up();
			} else {
				EmitCode__inv(EQ_BIP);
				EmitCode__down();
					EmitCode__val_iname(K_value, Hierarchy__find(ACTION_HL));
					EmitCode__val_iname(K_value,
						RTActions__double_sharp(L->item.action_listed));
				EmitCode__up();
			}
		}
		while (downs > 0) { EmitCode__up(); downs--; }

		if (neg) EmitCode__up();
	} else {
		EmitCode__val_true(); 
	}

}
#line 490 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case NOUN_EXISTS_CPMC:              
{
#line 604 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));

}
#line 494 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_IS_INP1_CPMC:             
{
#line 607 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(NOUN_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP1_HL));
	EmitCode__up();

}
#line 495 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_OBJECT_CPMC:   
{
#line 614 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_noun_VAR,
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 496 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case NOUN_MATCHES_AS_VALUE_CPMC:    
{
#line 618 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_noun),
		APClauses__spec(ap, NOUN_AP_CLAUSE), kind_of_noun, FALSE);

}
#line 497 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case SECOND_EXISTS_CPMC:            
{
#line 626 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));

}
#line 499 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_IS_INP2_CPMC:           
{
#line 629 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_object, Hierarchy__find(SECOND_HL));
		EmitCode__val_iname(K_object, Hierarchy__find(INP2_HL));
	EmitCode__up();

}
#line 500 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_OBJECT_CPMC: 
{
#line 636 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(Inter_second_noun_VAR,
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 501 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case SECOND_MATCHES_AS_VALUE_CPMC:  
{
#line 640 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(Hierarchy__find(PARSED_NUMBER_HL), kind_of_second),
		APClauses__spec(ap, SECOND_AP_CLAUSE), kind_of_second, FALSE);

}
#line 502 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PLAYER_LOCATION_MATCHES_CPMC:  
{
#line 649 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(real_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 504 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_IS_SOMEWHERE_CPMC:       
{
#line 659 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_object, Hierarchy__find(ACTOR_LOCATION_HL));
		EmitCode__call(Hierarchy__find(LOCATIONOF_HL));
		EmitCode__down();
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 505 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case ACTOR_LOCATION_MATCHES_CPMC:   
{
#line 671 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	RTActionPatterns__variable_matches_specification(actor_location_VAR,
		APClauses__spec(ap, IN_AP_CLAUSE), K_object, TRUE);

}
#line 506 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PARAMETER_MATCHES_CPMC:        
{
#line 775 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	nonlocal_variable *par_var = NonlocalVariables__parameter_object_variable();
	kind *saved_kind = NonlocalVariables__kind(par_var);
	NonlocalVariables__set_kind(par_var, ap->parameter_kind);
	RTActionPatterns__variable_matches_specification(par_var,
		APClauses__spec(ap, PARAMETRIC_AP_CLAUSE), ap->parameter_kind, FALSE);
	NonlocalVariables__set_kind(par_var, saved_kind);

}
#line 508 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case OPTIONAL_CLAUSE_CPMC:          
{
#line 783 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	kind *K = SharedVariables__get_kind(apoc->stv_to_match);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_existing_variable(apoc->stv_to_match->underlying_var, K),
		apoc->clause_spec, K, APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT));

}
#line 510 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		case PRESENCE_OF_MATCHES_CPMC:      
{
#line 686 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_iname(RTInstances__value_iname(to_be_present), K_object),
		whom, K_object, FALSE);

}
#line 512 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case PRESENCE_OF_IN_SCOPE_CPMC:     
{
#line 695 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	instance *to_be_present = Specifications__object_exactly_described_if_any(whom);
	EmitCode__call(Hierarchy__find(TESTSCOPE_HL));
	EmitCode__down();
		EmitCode__val_iname(K_value, RTInstances__value_iname(to_be_present));
		EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
	EmitCode__up();

}
#line 513 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_CALLING_CPMC:  
{
#line 712 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	wording PC = Descriptions__get_calling(whom);
	local_variable *lvar = LocalVariables__ensure_calling(PC,
		Specifications__to_kind(whom));
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, lvar_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

}
#line 514 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case LOOP_OVER_SCOPE_NOT_CALLING_CPMC: 
{
#line 744 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	parse_node *whom = APClauses__spec(ap, IN_THE_PRESENCE_OF_AP_CLAUSE);
	loop_over_scope *los = LoopingOverScope__new(whom);
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(LOS_RV_HL));
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__call(Hierarchy__find(LOOPOVERSCOPE_HL));
			EmitCode__down();
				EmitCode__val_iname(K_value, los->los_iname);
				EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
			EmitCode__up();
			EmitCode__val_iname(K_value, Hierarchy__find(LOS_RV_HL));
		EmitCode__up();
	EmitCode__up();

}
#line 515 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;

		

		case SET_SELF_TO_ACTOR_CPMC:        
{
#line 794 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__inv(SEQUENTIAL_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
			EmitCode__val_iname(K_object, Hierarchy__find(ACTOR_HL));
		EmitCode__up();
		EmitCode__val_true();
	EmitCode__up();

}
#line 519 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
		case WHEN_CONDITION_HOLDS_CPMC:     
{
#line 808 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	CompileValues__to_code_val(APClauses__spec(ap, WHEN_AP_CLAUSE));

}
#line 520 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
; break;
	}

}
#line 467 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
		}
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 388 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	}
	if (count[ACTOR_CPMCRANGE] + count[ACTION_CPMCRANGE] +
		count[DETAILS_CPMCRANGE] + count[WHEN_CPMCRANGE] == 0) {
		EmitCode__val_true();
	}
	while (downs > 0) { EmitCode__up(); downs--; }

}
#line 341 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;

	CompileConditions__end();

}
#line 99 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	}
}

#line 816 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
void RTActionPatterns__variable_matches_specification(nonlocal_variable *I6_global_variable,
	parse_node *spec, kind *verify_as_kind, int adapt_region) {
	if (I6_global_variable == NULL) internal_error("no variable");
	if (spec == NULL) internal_error("no specification");

	parse_node *val = Lvalues__new_actual_NONLOCAL_VARIABLE(I6_global_variable);
	int is_parameter = FALSE;
	if (I6_global_variable == NonlocalVariables__parameter_object_variable())
		is_parameter = TRUE;
	RTActionPatterns__value_matches_specification(
		val, is_parameter, spec, verify_as_kind, adapt_region);
}

#line 844 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
void RTActionPatterns__value_matches_specification(parse_node *val, int is_parameter,
	parse_node *spec, kind *verify_as_kind, int adapt_region) {
	if (val == NULL) internal_error("no variable");
	LOGIF(ACTION_PATTERN_COMPILATION, "[Value $P matches $P]\n", val, spec);

	
{
#line 872 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (spec == NULL) internal_error("no specification");
	if (Node__is(spec, UNKNOWN_NT)) {
		if (problem_count == 0) internal_error("AP clause specification unknown");
		return; 
	}
	if (Kinds__Behaviour__definite(Specifications__to_kind(spec)) == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_APClauseIndefinite),
			"that action seems to involve a value which is unclear about its kind",
			"and that's not allowed. For example, you're not allowed to just say 'Instead "
			"of taking a value: ...' because the taking action applies to objects; the "
			"vaguest you're allowed to be is 'Instead of taking an object: ...'.");
		return;
	}

}
#line 849 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;

	wording C = Descriptions__get_calling(spec);
	if (Wordings__nonempty(C)) {
		local_variable *lvar =
			LocalVariables__ensure_calling(C, Specifications__to_kind(spec));
		CompileConditions__add_calling(lvar);
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				inter_symbol *lvar_s = LocalVariables__declare(lvar);
				EmitCode__ref_symbol(K_value, lvar_s);
				CompileValues__to_code_val(val);
			EmitCode__up();
	}
	
{
#line 887 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	int compiled_ad_hoc = FALSE;
	if (Lvalues__is_lvalue(spec)) {
		if (Node__is(spec, TABLE_ENTRY_NT)) {
			
{
#line 928 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (Node__no_children(spec) != 2) internal_error("MPE with bad no of args");
	LocalVariables__add_table_lookup();
	local_variable *ct_0_lv = LocalVariables__find_internal(TL_IS_6454);
	inter_symbol *ct_0_s = LocalVariables__declare(ct_0_lv);
	local_variable *ct_1_lv = LocalVariables__find_internal(TL_IS_6455);
	inter_symbol *ct_1_s = LocalVariables__declare(ct_1_lv);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, ct_1_s);
		EmitCode__call(Hierarchy__find(EXISTSTABLEROWCORR_HL));
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, ct_0_s);
				CompileValues__to_code_val(spec->down->next);
			EmitCode__up();
			CompileValues__to_code_val(spec->down);
			CompileValues__to_code_val(val);
		EmitCode__up();
	EmitCode__up();

}
#line 890 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
			compiled_ad_hoc = TRUE;
		}
	} else if (Rvalues__is_rvalue(spec)) {
		if ((K_understanding) && (Rvalues__is_CONSTANT_of_kind(spec, K_understanding))) {
			
{
#line 953 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	if (Preform__parse_nt_against_word_range(understanding_action_irregular_operand_NTM, Node__get_text(spec), NULL, NULL)) {
		if (most_recent_result == TRUE) EmitCode__val_true();
		if (most_recent_result == FALSE) EmitCode__val_false();
	} else {
		EmitCode__inv(NE_BIP);
		EmitCode__down();
			EmitCode__inv(INDIRECT2_BIP);
			EmitCode__down();
				CompileValues__to_code_val(spec);
				EmitCode__val_iname(K_number, Hierarchy__find(CONSULT_FROM_HL));
				EmitCode__val_iname(K_number, Hierarchy__find(CONSULT_WORDS_HL));
			EmitCode__up();
			EmitCode__val_iname(K_number, Hierarchy__find(GPR_FAIL_HL));
		EmitCode__up();
	}

}
#line 895 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
			compiled_ad_hoc = TRUE;
		}
		if ((is_parameter == FALSE) && (Rvalues__is_object(spec))) {
			instance *I = Specifications__object_exactly_described_if_any(spec);
			if ((I) && (Instances__of_kind(I, K_region))) {
				if (adapt_region) {
					
{
#line 974 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__call(Hierarchy__find(TESTREGIONALCONTAINMENT_HL));
	EmitCode__down();
		CompileValues__to_code_val(val);
		CompileValues__to_code_val(spec);
	EmitCode__up();

}
#line 902 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
					compiled_ad_hoc = TRUE;
				}
			}
		}
	} else if (Specifications__is_description(spec)) {
		if ((is_parameter == FALSE) &&
			(Descriptions__to_instance(spec)) &&
			(adapt_region) &&
			(Instances__of_kind(Descriptions__to_instance(spec), K_region))) {
			
{
#line 974 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	EmitCode__call(Hierarchy__find(TESTREGIONALCONTAINMENT_HL));
	EmitCode__down();
		CompileValues__to_code_val(val);
		CompileValues__to_code_val(spec);
	EmitCode__up();

}
#line 912 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
			compiled_ad_hoc = TRUE;
		}
	}
	if (compiled_ad_hoc) {
		LOGIF(ACTION_PATTERN_COMPILATION, "[Value-matcher compiles ad-hoc code]\n");
	} else {
		
{
#line 981 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
	pcalc_prop *prop = NULL;
	if (Specifications__is_description(spec)) prop = Descriptions__to_proposition(spec);
	if (prop == NULL) prop = SentencePropositions__from_spec(spec);
	if (prop == NULL) internal_error("unable to force proposition");
	if (verify_as_kind) {
		prop = Propositions__concatenate(prop,
			KindPredicates__new_atom(verify_as_kind, Terms__new_variable(0)));
		CompilePropositions__verify_descriptive(prop,
			"an action or activity to apply to things matching a given description", spec);
	}
	LOGIF(ACTION_PATTERN_COMPILATION, "[Value-matcher faces proposition: $D]\n", prop);
	TypecheckPropositions__type_check(prop, TypecheckPropositions__tc_no_problem_reporting());
	CompilePropositions__to_test_as_condition(val, prop);

}
#line 919 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	}

}
#line 865 "inform7/imperative-module/Chapter 2/Matching Action Patterns.w"
;
	if (Wordings__nonempty(C)) {
		EmitCode__up();
	}
}

#line 12 "inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w"
int RTGoing__set_pattern_match_requirements(action_pattern *ap, int *cpm,
	int needed[MAX_CPM_CLAUSES], ap_clause *needed_apoc[MAX_CPM_CLAUSES]) {
	int cpm_count = *cpm;

	if (GoingPlugin__going_nowhere(ap)) {
		CPMC_NEEDED(NOWHERE_CPMC, NULL);
	} else if (GoingPlugin__going_somewhere(ap)) {
		CPMC_NEEDED(SOMEWHERE_CPMC, NULL);
	} else if (GoingPlugin__need_to_check_destination_exists(ap)) {
		CPMC_NEEDED(NOT_NOWHERE_CPMC, NULL);
	}

	*cpm = cpm_count;
	return FALSE;
}

#line 33 "inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w"
int RTGoing__compile_pattern_match_clause(action_pattern *ap, int cpmc) {
	nonlocal_variable_emission nve =
		RTVariables__nve_from_mstack(GoingPlugin__id(), 1, TRUE);
	switch (cpmc) {
		case NOWHERE_CPMC:     
{
#line 48 "inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w"
	EmitCode__inv(EQ_BIP);
	EmitCode__down();
		RTVariables__compile_NVE_as_val(NULL, &nve);
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 37 "inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w"
;     return TRUE;
		case NOT_NOWHERE_CPMC: 
{
#line 59 "inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w"
	EmitCode__inv(NE_BIP);
	EmitCode__down();
		RTVariables__compile_NVE_as_val(NULL, &nve);
		EmitCode__val_number(0);
	EmitCode__up();

}
#line 38 "inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w"
; return TRUE;
		case SOMEWHERE_CPMC:   
{
#line 68 "inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w"
	parse_node *somewhere = Specifications__from_kind(K_room);
	RTActionPatterns__variable_matches_specification(
		TemporaryVariables__from_nve(nve, K_object),
		somewhere, K_object, FALSE);

}
#line 39 "inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w"
;   return TRUE;
	}
	return FALSE;
}

#line 26 "inform7/imperative-module/Chapter 3/Stack Frames.w"
stack_frame *current_frame = NULL;

#line 28 "inform7/imperative-module/Chapter 3/Stack Frames.w"
stack_frame *Frames__current_stack_frame(void) {
	return current_frame;
}

#line 35 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__make_current(stack_frame *frame) {
	if (frame == NULL) internal_error("can't select null stack frame");
	current_frame = frame;
}

#line 40 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__remove_current(void) {
	current_frame = NULL;
}

#line 50 "inform7/imperative-module/Chapter 3/Stack Frames.w"
int nonphrasal_stack_frame_is_current = FALSE;
stack_frame nonphrasal_stack_frame;

#line 53 "inform7/imperative-module/Chapter 3/Stack Frames.w"
stack_frame *Frames__new_nonphrasal(void) {
	if (nonphrasal_stack_frame_is_current)
		internal_error("can't nest nonphrasal stack frames");
	nonphrasal_stack_frame = Frames__new();
	nonphrasal_stack_frame_is_current = TRUE;
	Frames__make_current(&nonphrasal_stack_frame);
	return &nonphrasal_stack_frame;
}

#line 62 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__remove_nonphrase_stack_frame(void) {
	nonphrasal_stack_frame = Frames__new(); 
	nonphrasal_stack_frame_is_current = FALSE;
	Frames__remove_current();
}

#line 81 "inform7/imperative-module/Chapter 3/Stack Frames.w"
stack_frame *Frames__boxed_frame(stack_frame *old_frame) {
	if (old_frame == NULL) return NULL;
	stack_frame_box *box = CREATE(stack_frame_box);
	stack_frame *new_frame = &(box->boxed_phsf);
	*new_frame = *old_frame;
	LocalVariableSlates__deep_copy(&(new_frame->local_variables),
		&(old_frame->local_variables));
	return new_frame;
}

#line 106 "inform7/imperative-module/Chapter 3/Stack Frames.w"
stack_frame Frames__new(void) {
	stack_frame frame;
	frame.local_variables = LocalVariableSlates__new();
	frame.local_kind_variables = NULL;
	frame.shared_variables = NULL;
	frame.determines_past_conditions = FALSE;
	frame.local_block_values = NEW_LINKED_LIST(local_block_value);
	frame.kind_returned = NULL;
	frame.no_formal_parameters_needed = 0;
	return frame;
}

#line 122 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__set_kind_returned(stack_frame *frame, kind *K) {
	frame->kind_returned = K;
}

#line 126 "inform7/imperative-module/Chapter 3/Stack Frames.w"
kind *Frames__get_kind_returned(void) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL) return NULL;
	return frame->kind_returned;
}

#line 137 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__set_kind_variables(stack_frame *frame, kind **vars) {
	frame->local_kind_variables = vars;
}

#line 141 "inform7/imperative-module/Chapter 3/Stack Frames.w"
kind *Frames__get_kind_variable(int N) {
	stack_frame *frame = Frames__current_stack_frame();
	if ((frame) && (frame->local_kind_variables))
		return frame->local_kind_variables[N];
	return NULL;
}

#line 148 "inform7/imperative-module/Chapter 3/Stack Frames.w"
kind **Frames__temporarily_set_kvs(kind **vars) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL) return NULL;
	kind **prev = frame->local_kind_variables;
	frame->local_kind_variables = vars;
	return prev;
}

#line 160 "inform7/imperative-module/Chapter 3/Stack Frames.w"
kind *Frames__deduced_function_kind(stack_frame *frame) {
	int pc = 0;
	local_variable *lvar;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
		if (LocalVariables__is_parameter(lvar))
			pc++;
	kind *K_array[128];
	pc = 0;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
		if (LocalVariables__is_parameter(lvar))
			if (pc < 128) {
				kind *OK = lvar->current_usage.kind_as_declared;
				if ((OK == NULL) || (OK == K_nil)) OK = K_number;
				K_array[pc++] = OK;
			}
	return Kinds__function_kind(pc, K_array, frame->kind_returned);
}

#line 182 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__set_shared_variable_access_list(stack_frame *frame,
	shared_variable_access_list *access) {
	frame->shared_variables = access;
}

#line 187 "inform7/imperative-module/Chapter 3/Stack Frames.w"
shared_variable_access_list *Frames__get_shared_variable_access_list(void) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame) return frame->shared_variables;
	return NULL;
}

#line 198 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__determines_the_past(void) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL) internal_error(
		"tried to determine past where no stack frame exists");
	frame->determines_past_conditions = TRUE;
	LOGIF(LOCAL_VARIABLES, "Stack frame determines past\n");
}

#line 206 "inform7/imperative-module/Chapter 3/Stack Frames.w"
int Frames__used_for_past_tense(void) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL) return FALSE;
	if (frame->determines_past_conditions) return TRUE;
	return FALSE;
}

#line 218 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__need_at_least_this_many_formals(int N) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL)
		internal_error("requested formal parameters outside all stack frames");
	if (N > frame->no_formal_parameters_needed)
		frame->no_formal_parameters_needed = N;
}

#line 231 "inform7/imperative-module/Chapter 3/Stack Frames.w"
local_variable *Frames__enable_it(stack_frame *frame, wording W, kind *K) {
	if (frame == NULL) internal_error("no stack frame exists");
	frame->local_variables.it_variable_exists = TRUE;
	return LocalVariables__new_call_parameter(frame, W, K);
}

#line 241 "inform7/imperative-module/Chapter 3/Stack Frames.w"
int Frames__is_its_enabled(stack_frame *frame) {
	if (frame) return frame->local_variables.its_form_allowed;
	return FALSE;
}

#line 246 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__enable_its(stack_frame *frame) {
	if (frame == NULL) internal_error("no stack frame exists");
	frame->local_variables.its_form_allowed = TRUE;
}

#line 256 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__alias_it(stack_frame *frame, wording W) {
	if (frame == NULL) internal_error("no stack frame exists");
	frame->local_variables.it_pseudonym = W;
}

#line 277 "inform7/imperative-module/Chapter 3/Stack Frames.w"
local_block_value *Frames__allocate_local_block_value(kind *K) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL)
		internal_error("tried to allocate block kind outside all stack frames");
	local_block_value *last =
		LAST_IN_LINKED_LIST(local_block_value, frame->local_block_values);
	local_block_value *bv = Frames__new_lbv(K, last);
	ADD_TO_LINKED_LIST(bv, local_block_value, frame->local_block_values);
	return bv;
}

#line 288 "inform7/imperative-module/Chapter 3/Stack Frames.w"
int Frames__uses_local_block_values(stack_frame *frame) {
	if ((frame) && (LinkedLists__len(frame->local_block_values) > 0)) return TRUE;
	return FALSE;
}

#line 339 "inform7/imperative-module/Chapter 3/Stack Frames.w"
local_block_value *Frames__new_lbv(kind *K, local_block_value *last) {
	local_block_value *bv = CREATE(local_block_value);
	if (last == NULL) bv->offset_index = 0;
	else bv->offset_index = last->offset_past;
	bv->allocation = TheHeap__make_allocation(K, 0, bv->offset_index);
	bv->offset_past = bv->offset_index + Kinds__Behaviour__get_short_block_size(K);
	TEMPORARY_TEXT(ref)
	if (bv->offset_index == 0) {
		WRITE_TO(ref, "I7SFRAME");
	} else if (bv->offset_index == 1) {
		WRITE_TO(ref, "(I7SFRAME+WORDSIZE)");
	} else {
		WRITE_TO(ref, "(I7SFRAME+WORDSIZE**%d)", bv->offset_index);
	}
	bv->to_refer = Calculus__Schemas__new("%S", ref);
	DISCARD_TEXT(ref)
	return bv;
}

#line 365 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__compile_lbv_setup(stack_frame *frame) {
	EmitCode__push(Hierarchy__find(I7SFRAME_HL));

	int size = 0;
	local_block_value *lbv;
	LOOP_OVER_LINKED_LIST(lbv, local_block_value, frame->local_block_values) {
		if (lbv->offset_past > size) size = lbv->offset_past;
	}
	EmitCode__call(Hierarchy__find(STACKFRAMECREATE_HL));
	EmitCode__down();
		EmitCode__val_number((inter_ti) size);
	EmitCode__up();

	LOOP_OVER_LINKED_LIST(lbv, local_block_value, frame->local_block_values)
		TheHeap__emit_allocation(lbv->allocation);
}

#line 387 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__compile_lbv_teardown(stack_frame *frame) {
	local_block_value *lbv;
	LOOP_OVER_LINKED_LIST(lbv, local_block_value, frame->local_block_values) {
		inter_name *iname = Hierarchy__find(DESTROYPVFROMSTACK_HL);
		EmitCode__call(iname);
		EmitCode__down();
			EmitCode__val_number((inter_ti) lbv->offset_index);
		EmitCode__up();
	}

	EmitCode__pull(Hierarchy__find(I7SFRAME_HL));
}

#line 405 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__emit_new_local_value(kind *K) {
	local_block_value *bv = Frames__allocate_local_block_value(K);
	CompileSchemas__from_terms_in_val_context(bv->to_refer, NULL, NULL);
}

#line 413 "inform7/imperative-module/Chapter 3/Stack Frames.w"
void Frames__log(stack_frame *frame) {
	if (frame == NULL) { LOG("<null stack frame>\n"); return; }
	LOG("Stack frame at %08x: it:%s, dpc:%s\n",
		(unsigned int)(pointer_sized_int)frame,
		(frame->local_variables.it_variable_exists)?"yes":"no",
		(frame->determines_past_conditions)?"yes":"no");
	local_variable *lvar;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame) {
		switch (lvar->lv_purpose) {
			case LET_VALUE_LV: LOG("Let/loop value: "); break;
			case TOKEN_CALL_PARAMETER_LV: LOG("Call value: "); break;
			case INTERNAL_USE_LV: LOG("Internal use: "); break;
			default: LOG("Other: "); break;
		}
		LOG("%~L: ", lvar);
		LocalVariables__log(lvar); LOG("\n");
	}
}

#line 105 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__clear_I7_local(I7_local_variable *I7_local, wording W, kind *K) {
	if (Wordings__empty(W)) {
		I7_local->varname = EMPTY_WORDING;
		I7_local->name_hash = 0;
	} else {
		I7_local->varname = W;
		I7_local->name_hash = Lexicon__wording_hash(W);
	}
	I7_local->block_scope = 0; 
	I7_local->free_at_end_of_scope = FALSE;
	I7_local->kind_as_declared = K;
	I7_local->protected = TRUE;
	I7_local->parsed_recently = FALSE;
}

#line 131 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__name_lv(OUTPUT_STREAM, int purpose, int ix) {
	switch (purpose) {
		case TOKEN_CALL_PARAMETER_LV: WRITE("t"); break;
		case OTHER_CALL_PARAMETER_LV: WRITE("ti"); break;
		case LET_VALUE_LV: WRITE("tmp"); break;
		case INTERNAL_USE_LV: WRITE("misc"); break;
		default: internal_error("unknown local variable purpose");
	}
	WRITE("_%d", ix);
}

#line 163 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
int LocalVariableSlates__size(stack_frame *frame) {
	int ct = 0;
	if (frame) {
		local_variable *lvar;
		LOOP_OVER_LOCALS_IN_FRAME(lvar, frame) ct++;
	}
	return ct;
}

#line 175 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
locals_slate LocalVariableSlates__new(void) {
	locals_slate slate;
	slate.local_variable_allocation = NEW_LINKED_LIST(local_variable);
	slate.it_pseudonym = EMPTY_WORDING;
	slate.it_variable_exists = FALSE; slate.its_form_allowed = FALSE;
	return slate;
}

#line 187 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__deep_copy(locals_slate *slate_to, locals_slate *slate_from) {
	*slate_to = *slate_from;
	slate_to->local_variable_allocation = NEW_LINKED_LIST(local_variable);
	local_variable *lvar;
	LOOP_OVER_LOCALS(lvar, slate_from) {
		local_variable *dup = CREATE(local_variable); *dup = *lvar;
		ADD_TO_LINKED_LIST(dup, local_variable, slate_to->local_variable_allocation);
	}
}

#line 202 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__append(stack_frame *frame_to, stack_frame *frame_from) {
	locals_slate *slate_from = &(frame_from->local_variables);
	locals_slate *slate_to = &(frame_to->local_variables);

	local_variable *lvar;
	LOOP_OVER_LOCALS(lvar, slate_from) {
		local_variable *copied = LocalVariableSlates__allocate_I7_local(slate_to,
			lvar->lv_purpose, lvar->current_usage.varname, lvar->current_usage.kind_as_declared,
			lvar->identifier, lvar->index_with_this_purpose);
		Str__copy(copied->identifier, lvar->identifier);
	}

	if (slate_from->it_variable_exists) {
		slate_to->it_variable_exists = slate_from->it_variable_exists;
		slate_to->its_form_allowed = slate_from->its_form_allowed;
		slate_to->it_pseudonym = slate_from->it_pseudonym;
	}

	if (frame_from->shared_variables) {
		if (frame_to->shared_variables == NULL)
			frame_to->shared_variables = SharedVariables__new_access_list();
		SharedVariables__append_access_list(frame_to->shared_variables,
			frame_from->shared_variables);
	}
}

#line 234 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
local_variable *LocalVariableSlates__allocate_I7_local(locals_slate *slate, int purpose,
	wording W, kind *K, text_stream *override_identifier, int override_index) {
	if (slate == NULL) internal_error("no slate");
	local_variable *lvar = NULL;
	
{
#line 245 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
	int ix = 0; 
	if (override_index >= 0) {
		ix = override_index;
	} else {
		local_variable *find;
		LOOP_OVER_LOCALS(find, slate)
			if (find->lv_purpose == purpose) {
				if (find->allocated == FALSE) { lvar = find; break; }
				ix++;
			}
	}
	if (lvar == NULL) {
		lvar = CREATE(local_variable);
		lvar->comment_on_use = NULL;
		ADD_TO_LINKED_LIST(lvar, local_variable, slate->local_variable_allocation);
	}
	lvar->lv_purpose = purpose;
	lvar->allocated = TRUE;
	if (Str__len(override_identifier) > 0) {
		lvar->identifier = Str__duplicate(override_identifier);
	} else {
		lvar->identifier = Str__new();
		LocalVariableSlates__name_lv(lvar->identifier, purpose, ix);
	}
	lvar->index_with_this_purpose = ix;
	if ((purpose == LET_VALUE_LV) || (purpose == TOKEN_CALL_PARAMETER_LV)) {
		if (lvar->comment_on_use == NULL) lvar->comment_on_use = Str__new();
		else WRITE_TO(lvar->comment_on_use, ", ");
		WRITE_TO(lvar->comment_on_use, "%+W:%u", W, K);
	}

}
#line 238 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
;
	
{
#line 277 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
	if (Wordings__nonempty(W)) {
		if (Preform__parse_nt_against_word_range(unsuitable_name_for_locals_NTM, W, NULL, NULL)) 
{
#line 284 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CalledThe));
	Problems__issue_problem_segment(
		"In %1, you seem to be giving a temporary value a pretty odd name - '%2', which "
		"I won't allow because it would lead to too many ambiguities.");
	Problems__issue_problem_end();

}
#line 278 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
;
		W = Articles__remove_the(W);
	}
	LocalVariableSlates__clear_I7_local(&(lvar->current_usage), W, K);

}
#line 239 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
;
	PreformCache__warn_of_changes(); 
	return lvar;
}

#line 297 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
local_variable *LocalVariableSlates__find_Inter_identifier(locals_slate *slate,
	text_stream *identifier, int purpose) {
	if (slate) {
		local_variable *lvar;
		LOOP_OVER_LOCALS(lvar, slate)
			if ((lvar->lv_purpose == purpose) &&
				(Str__eq(lvar->identifier, identifier)))
					return lvar;
	}
	return NULL;
}

#line 309 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
local_variable *LocalVariableSlates__find_any_Inter_identifier(locals_slate *slate,
	text_stream *name) {
	if (slate) {
		local_variable *lvar;
		LOOP_OVER_LOCALS(lvar, slate)
			if (Str__eq(lvar->identifier, name))
				return lvar;
	}
	return NULL;
}

#line 320 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
local_variable *LocalVariableSlates__ensure_Inter_identifier(locals_slate *slate,
	text_stream *identifier, int purpose) {
	local_variable *lvar =
		LocalVariableSlates__find_Inter_identifier(slate, identifier, purpose);
	if (lvar == NULL)
		lvar = LocalVariableSlates__allocate_I7_local(slate, purpose, EMPTY_WORDING, NULL,
			identifier, -1);
	return lvar;
}

#line 335 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__deallocate_I7_local(local_variable *lvar) {
	if (lvar->lv_purpose != LET_VALUE_LV)
		internal_error("only let variables can be deallocated");
	if (lvar->allocated)
		WRITE_TO(lvar->comment_on_use, " (later deallocated)");
	lvar->allocated = FALSE;
	LocalVariableSlates__clear_I7_local(&(lvar->current_usage), EMPTY_WORDING, NULL);
	PreformCache__warn_of_changes();
}

#line 348 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__deallocate_all(stack_frame *frame) {
	local_variable *lvar;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
		if ((lvar->lv_purpose == LET_VALUE_LV) && (lvar->allocated))
			LocalVariableSlates__deallocate_I7_local(lvar);
}

#line 359 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__set_scope_to(local_variable *lvar, int s) {
	if ((s > 0) && (lvar) && (lvar->lv_purpose == LET_VALUE_LV)) {
		lvar->current_usage.block_scope = s;
		LOGIF(LOCAL_VARIABLES, "Setting scope of $k to block level %d\n", lvar, s);
	}
}

#line 370 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__free_at_end_of_scope(local_variable *lvar) {
	lvar->current_usage.free_at_end_of_scope = TRUE;
}

#line 378 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__end_scope(int s) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL) internal_error("relinquishing locals where no stack frame exists");
	if (s <= 0) internal_error("the outermost scope cannot end");

	local_variable *lvar;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
		if ((lvar->lv_purpose == LET_VALUE_LV) &&
			(lvar->allocated) && (lvar->current_usage.block_scope >= s)) {
			LOGIF(LOCAL_VARIABLES, "De-allocating $k at end of block\n", lvar);
			if (lvar->current_usage.free_at_end_of_scope) {
				inter_name *iname = Hierarchy__find(DESTROYPV_HL);
				inter_symbol *LN = LocalVariables__declare(lvar);
				EmitCode__call(iname);
				EmitCode__down();
					EmitCode__val_symbol(K_value, LN);
				EmitCode__up();
			}
			LocalVariableSlates__deallocate_I7_local(lvar);
		}

}

#line 404 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__declare_all_parameters(stack_frame *frame) {
	LocalVariableSlates__declare_all_with_purpose(frame, TOKEN_CALL_PARAMETER_LV);
	LocalVariableSlates__declare_all_with_purpose(frame, OTHER_CALL_PARAMETER_LV);
}

#line 409 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__declare_all(stack_frame *frame) {
	LocalVariableSlates__declare_all_with_purpose(frame, TOKEN_CALL_PARAMETER_LV);
	LocalVariableSlates__declare_all_with_purpose(frame, OTHER_CALL_PARAMETER_LV);
	LocalVariableSlates__declare_all_with_purpose(frame, LET_VALUE_LV);
	LocalVariableSlates__declare_all_with_purpose(frame, INTERNAL_USE_LV);
}

#line 416 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__declare_all_with_purpose(stack_frame *frame, int p) {
	if (frame) {
		local_variable *lvar;
		LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
			if (lvar->lv_purpose == p)
				LocalVariableSlates__declare_one(lvar);
	}
}

#line 425 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
inter_symbol *LocalVariableSlates__declare_one(local_variable *lvar) {
	inter_symbol *S = Produce__local_exists(Emit__tree(), lvar->identifier);
	if (S == NULL) S = Produce__local(Emit__tree(), lvar->current_usage.kind_as_declared,
		lvar->identifier, lvar->comment_on_use);
	return S;
}

#line 435 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__emit_all_parameters(stack_frame *frame) {
	LocalVariableSlates__emit_all_with_purpose(frame, TOKEN_CALL_PARAMETER_LV);
	LocalVariableSlates__emit_all_with_purpose(frame, OTHER_CALL_PARAMETER_LV);
}

#line 440 "inform7/imperative-module/Chapter 3/Local Variable Slates.w"
void LocalVariableSlates__emit_all_with_purpose(stack_frame *frame, int p) {
	if (frame) {
		local_variable *lvar;
		LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
			if (lvar->lv_purpose == p) {
				inter_symbol *vs = LocalVariables__declare(lvar);
				EmitCode__val_symbol(K_value, vs);
			}
	}
}

#line 13 "inform7/imperative-module/Chapter 3/Local Variables.w"
inter_symbol *LocalVariables__declare(local_variable *lvar) {
	return LocalVariableSlates__declare_one(lvar);
}

#line 22 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__new_call_parameter(stack_frame *frame,
	wording W, kind *K) {
	local_variable *lvar = LocalVariableSlates__allocate_I7_local(&(frame->local_variables),
		TOKEN_CALL_PARAMETER_LV, W, K, NULL, -1);
	LOGIF(LOCAL_VARIABLES, "Call parameter $k added\n", lvar);
	return lvar;
}

#line 34 "inform7/imperative-module/Chapter 3/Local Variables.w"
int LocalVariables__get_parameter_number(local_variable *lvar) {
	if ((lvar == NULL) || (lvar->lv_purpose != TOKEN_CALL_PARAMETER_LV))
		internal_error("not a call parameter");
	return lvar->index_with_this_purpose;
}

#line 46 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__new_other_parameter(text_stream *identifier) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame)
		return LocalVariableSlates__ensure_Inter_identifier(&(frame->local_variables),
			identifier, OTHER_CALL_PARAMETER_LV);
	return NULL;
}

#line 54 "inform7/imperative-module/Chapter 3/Local Variables.w"
inter_symbol *LocalVariables__new_other_as_symbol(text_stream *identifier) {
	local_variable *v = LocalVariables__new_other_parameter(identifier);
	return LocalVariables__declare(v);
}

#line 63 "inform7/imperative-module/Chapter 3/Local Variables.w"
void LocalVariables__options_parameter_is_needed(stack_frame *frame) {
	LocalVariableSlates__ensure_Inter_identifier(&(frame->local_variables),
		TL_IS_6456, OTHER_CALL_PARAMETER_LV);
}

#line 68 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__options_parameter(void) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame)
		return LocalVariableSlates__find_Inter_identifier(&(frame->local_variables),
			TL_IS_6457, OTHER_CALL_PARAMETER_LV);
	return NULL;
}

#line 79 "inform7/imperative-module/Chapter 3/Local Variables.w"
int LocalVariables__is_parameter(local_variable *lvar) {
	if ((lvar) &&
		((lvar->lv_purpose == TOKEN_CALL_PARAMETER_LV) ||
			(lvar->lv_purpose == OTHER_CALL_PARAMETER_LV)))
		return TRUE;
	return FALSE;
}

#line 92 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__new_let_value(wording W, kind *K) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL) internal_error("tried to add let value without stack frame");
	local_variable *lvar = LocalVariableSlates__allocate_I7_local(&(frame->local_variables),
		LET_VALUE_LV, W, K, NULL, -1);
	if (Produce__function_body_is_open(Emit__tree()))
		LocalVariables__declare(lvar);
	LOGIF(LOCAL_VARIABLES, "Let value $k allocated\n", lvar);
	return lvar;
}

#line 119 "inform7/imperative-module/Chapter 3/Local Variables.w"
void LocalVariables__unprotect(local_variable *lvar) {
	lvar->current_usage.protected = FALSE;
}

#line 123 "inform7/imperative-module/Chapter 3/Local Variables.w"
int LocalVariables__protected(local_variable *lvar) {
	if ((lvar->lv_purpose == LET_VALUE_LV) && (lvar->current_usage.protected)) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, lvar->current_usage.varname);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ProtectedFromLet));
		Problems__issue_problem_segment(
			"In %1, it looks as if you want to use 'let' to change the value of "
			"the temporary variable '%2'. Ordinarily that would be fine, but it's "
			"not allowed when the variable is used as the counter in a 'repeat' "
			"loop, or has some other do-not-disturb purpose - this could cause "
			"chaotic effects. The rule is: you can only change an existing value "
			"with 'let' if it was created by 'let' in the first place.");
		Problems__issue_problem_end();
		return TRUE;
	}
	return FALSE;
}

#line 147 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__new_internal(text_stream *identifier) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame)
		return LocalVariableSlates__ensure_Inter_identifier(&(frame->local_variables),
			identifier, INTERNAL_USE_LV);
	return NULL;
}

#line 155 "inform7/imperative-module/Chapter 3/Local Variables.w"
inter_symbol *LocalVariables__new_internal_as_symbol(text_stream *identifier) {
	local_variable *v = LocalVariables__new_internal(identifier);
	return LocalVariables__declare(v);
}

#line 160 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__new_internal_commented(text_stream *identifier,
	text_stream *comment) {
	local_variable *lvar = LocalVariables__new_internal(identifier);
	if (lvar) lvar->comment_on_use = comment;
	return lvar;
}

#line 167 "inform7/imperative-module/Chapter 3/Local Variables.w"
inter_symbol *LocalVariables__new_internal_commented_as_symbol(text_stream *identifier,
	text_stream *comment) {
	local_variable *v = LocalVariables__new_internal_commented(identifier, comment);
	return LocalVariables__declare(v);
}

#line 177 "inform7/imperative-module/Chapter 3/Local Variables.w"
void LocalVariables__add_table_lookup(void) {
	LocalVariables__new_internal_commented(TL_IS_6458, TL_IS_6459);
	LocalVariables__new_internal_commented(TL_IS_6460, TL_IS_6461);
	LOGIF(LOCAL_VARIABLES, "Stack frame acquires CT locals\n");
}

#line 183 "inform7/imperative-module/Chapter 3/Local Variables.w"
int LocalVariables__are_we_using_table_lookup(void) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame == NULL) return FALSE;
	if (LocalVariableSlates__find_Inter_identifier(&(frame->local_variables),
		TL_IS_6462, INTERNAL_USE_LV)) return TRUE;
	return FALSE;
}

#line 194 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__add_switch_value(kind *K) {
	LOGIF(LOCAL_VARIABLES, "Stack frame acquires switch value\n");
	return LocalVariables__new_internal_commented(TL_IS_6463, TL_IS_6464);
}

#line 203 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__find_internal(text_stream *identifier) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame)
		return LocalVariableSlates__find_Inter_identifier(&(frame->local_variables),
			identifier, INTERNAL_USE_LV);
	return NULL;
}

#line 215 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__by_identifier(text_stream *name) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame)
		return LocalVariableSlates__find_any_Inter_identifier(&(frame->local_variables), name);
	return NULL;
}

#line 227 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__find_pcalc_var(int v) {
	stack_frame *frame = Frames__current_stack_frame();
	if (frame) {
		local_variable *lvar;
		LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
			if (Str__len(lvar->identifier) == 1)
				if (Str__get_at(lvar->identifier, 0) == pcalc_vars[v])
					return lvar;
	}
	return NULL;
}

#line 245 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__get_ith_parameter(stack_frame *frame, int i) {
	local_variable *lvar;
	int c = 0;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
		if (lvar->lv_purpose == TOKEN_CALL_PARAMETER_LV)
			if (c++ == i)
				return lvar;
	return NULL;
}

#line 260 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__it_variable(void) {
	stack_frame *frame = Frames__current_stack_frame();
	if ((frame) && (frame->local_variables.it_variable_exists))
		return LocalVariables__get_ith_parameter(frame, 0);
	return NULL;
}

#line 278 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__parse(stack_frame *frame, wording W) {
	if (frame == NULL) return NULL;
	local_variable *lvar = LocalVariables__parse_inner(frame, W);
	if (lvar) lvar->current_usage.parsed_recently = TRUE;
	return lvar;
}

#line 285 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__parse_inner(stack_frame *frame, wording W) {
	
{
#line 294 "inform7/imperative-module/Chapter 3/Local Variables.w"
	if (frame->local_variables.it_variable_exists)
		if (Preform__parse_nt_against_word_range(agent_pronoun_NTM, W, NULL, NULL)) {
			pronoun_usage *pu = most_recent_result_p;
			if (Stock__usage_might_be_third_person(pu->usage))
				return LocalVariables__it_variable();
		}

}
#line 286 "inform7/imperative-module/Chapter 3/Local Variables.w"
;
	
{
#line 302 "inform7/imperative-module/Chapter 3/Local Variables.w"
	if (Preform__parse_nt_against_word_range(definite_article_NTM, W, NULL, NULL)) return NULL;
	W = Articles__remove_the(W);

}
#line 287 "inform7/imperative-module/Chapter 3/Local Variables.w"
;
	
{
#line 309 "inform7/imperative-module/Chapter 3/Local Variables.w"
	if ((Wordings__nonempty(frame->local_variables.it_pseudonym)) &&
		(Wordings__match(W, frame->local_variables.it_pseudonym)))
		return LocalVariables__it_variable();

}
#line 288 "inform7/imperative-module/Chapter 3/Local Variables.w"
;
	
{
#line 321 "inform7/imperative-module/Chapter 3/Local Variables.w"
	int h = Lexicon__wording_hash(W);
	local_variable *lvar;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
		if ((Wordings__nonempty(lvar->current_usage.varname)) &&
			(h == lvar->current_usage.name_hash) &&
			(lvar->allocated == TRUE) &&
			(Wordings__match(W, lvar->current_usage.varname)))
				return lvar;

}
#line 289 "inform7/imperative-module/Chapter 3/Local Variables.w"
;
	return NULL;
}

#line 293 "inform7/imperative-module/Chapter 3/Local Variables.w"
int existing_local_name_NTMR(wording W, int *X, void **XP) {

#line 334 "inform7/imperative-module/Chapter 3/Local Variables.w"
	local_variable *lvar = LocalVariables__parse(Frames__current_stack_frame(), W);
	if (lvar) {
		*XP = lvar;;
		return TRUE;
	}
	return FALSE;;
}

#line 350 "inform7/imperative-module/Chapter 3/Local Variables.w"
int stack_selection_used_recently = FALSE;
void LocalVariables__monitor_local_parsing(stack_frame *frame) {
	if (frame) {
		local_variable *lvar;
		LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
			lvar->current_usage.parsed_recently = FALSE;
	}
	stack_selection_used_recently = FALSE;
}

#line 360 "inform7/imperative-module/Chapter 3/Local Variables.w"
void LocalVariables__used_ct_locals(void) {
	stack_selection_used_recently = TRUE;
}

#line 364 "inform7/imperative-module/Chapter 3/Local Variables.w"
int LocalVariables__local_parsed_recently(stack_frame *frame) {
	if (frame) {
		local_variable *lvar;
		LOOP_OVER_LOCALS_IN_FRAME(lvar, frame)
			if (lvar->current_usage.parsed_recently) return TRUE;
	}
	if (stack_selection_used_recently) return TRUE;
	return FALSE;
}

#line 380 "inform7/imperative-module/Chapter 3/Local Variables.w"
wording PM_CalledWithDash_wording = EMPTY_WORDING_INIT;

#line 382 "inform7/imperative-module/Chapter 3/Local Variables.w"
local_variable *LocalVariables__ensure_calling(wording W, kind *K) {
	if ((Frames__current_stack_frame()) && (Preform__parse_nt_against_word_range(new_calling_NTM, W, NULL, NULL))) {
		local_variable *lvar = most_recent_result_p;
		if ((K) && (lvar)) LocalVariables__set_kind(lvar, K);
		return lvar;
	}
	return NULL;
}

#line 391 "inform7/imperative-module/Chapter 3/Local Variables.w"
int new_calling_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 395 "inform7/imperative-module/Chapter 3/Local Variables.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 396 "inform7/imperative-module/Chapter 3/Local Variables.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 398 "inform7/imperative-module/Chapter 3/Local Variables.w"
int new_calling_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 399 "inform7/imperative-module/Chapter 3/Local Variables.w"
		case 0: 
{
#line 405 "inform7/imperative-module/Chapter 3/Local Variables.w"
	if (!(Wordings__eq(PM_CalledWithDash_wording, W))) {
		PM_CalledWithDash_wording = W;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_CalledWithDash),
			"a '(called ...)' name is not allowed to include a hyphen",
			"since this would look misleadingly like a declaration of kind of value it has.");
	}
	*X = 0;*XP = NULL;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 400 "inform7/imperative-module/Chapter 3/Local Variables.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 401 "inform7/imperative-module/Chapter 3/Local Variables.w"
		case 2: 
{
#line 414 "inform7/imperative-module/Chapter 3/Local Variables.w"
	parse_node *already = most_recent_result_p;
	if (LocalVariables__permit_as_new_local(already, TRUE) == FALSE) {
		LOG("Meaning already existing: $T\n", already);
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		if (Specifications__is_kind_like(already))
			Problems__quote_text(3, "a kind");
		else
			Problems__quote_kind_of(3, already);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CalledOverloaded));
		Problems__issue_problem_segment(
			"In %1, it looks as if '%2' is going to be a temporary name which something "
			"will be called. But I can't allow that, because it already has a meaning "
			"as %3.");
		Problems__issue_problem_end();
		*X = 0;*XP = NULL;
	} else return FALSE;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 402 "inform7/imperative-module/Chapter 3/Local Variables.w"
		case 3: *X = 0;*XP = LocalVariables__new_let_value(W, K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 436 "inform7/imperative-module/Chapter 3/Local Variables.w"
wording last_mnc_wording = EMPTY_WORDING_INIT;
void LocalVariables__make_necessary_callings(wording W) {
	if (Wordings__within(W, last_mnc_wording)) return;
	last_mnc_wording = W;
	while (Wordings__nonempty(W)) {
		if (Preform__parse_nt_against_word_range(text_including_a_calling_NTM, W, NULL, NULL)) {
			wording V = GET_RW(text_including_a_calling_NTM, 2);
			W = GET_RW(text_including_a_calling_NTM, 3);
			LocalVariables__ensure_calling(V, K_object);
		} else break;
	}
}

#line 479 "inform7/imperative-module/Chapter 3/Local Variables.w"
int LocalVariables__permit_as_new_local(parse_node *found, int as_calling) {
	if (Node__is(found, AMBIGUITY_NT)) found = found->down;
	if ((Specifications__is_kind_like(found)) &&
		(Kinds__Behaviour__is_object(Specifications__to_kind(found)) == FALSE)) return FALSE;
	if ((Node__is(found, UNKNOWN_NT)) ||
		(Node__is(found, NONLOCAL_VARIABLE_NT)) ||
		(Specifications__is_description(found)) ||
		(Rvalues__is_object(found)) ||
		(Rvalues__to_instance(found)) ||
		(Rvalues__is_CONSTANT_construction(found, CON_rulebook)) ||
		(Rvalues__is_CONSTANT_construction(found, CON_table_column)) ||
		(Rvalues__is_CONSTANT_construction(found, CON_property))) return TRUE;
	if (as_calling)
		if (Specifications__is_phrasal(found)) return TRUE;
	return FALSE;
}

#line 500 "inform7/imperative-module/Chapter 3/Local Variables.w"
kind *LocalVariables__kind(local_variable *lvar) {
	if (lvar) return lvar->current_usage.kind_as_declared;
	return NULL;
}

#line 509 "inform7/imperative-module/Chapter 3/Local Variables.w"
void LocalVariables__set_kind(local_variable *lvar, kind *K) {
	if (lvar == NULL) internal_error("Tried to set kind of nonexistent local variable");
	LOGIF(LOCAL_VARIABLES, "Kind of local $k set to %u\n", lvar, K);
	lvar->current_usage.kind_as_declared = K;
}

#line 518 "inform7/imperative-module/Chapter 3/Local Variables.w"
void LocalVariables__log(local_variable *lvar) {
	LocalVariables__write(DL, lvar);
}

#line 522 "inform7/imperative-module/Chapter 3/Local Variables.w"
void LocalVariables__writer(OUTPUT_STREAM, char *format_string, void *vL) {
	local_variable *lvar = (local_variable *) vL;
	if (lvar == NULL) internal_error("no such variable");
	switch (format_string[0]) {
		case 'L': 
		case '+': WRITE("%+W", lvar->current_usage.varname); break;
		case '-': WRITE("%-W", lvar->current_usage.varname); break;
		case '~': WRITE("%S", lvar->identifier); break;
		default: internal_error("bad %L modifier");
	}
}

#line 534 "inform7/imperative-module/Chapter 3/Local Variables.w"
void LocalVariables__write(OUTPUT_STREAM, local_variable *lvar) {
	if (lvar->allocated == FALSE) { WRITE("LV<unallocated>"); return; }
	if (Wordings__nonempty(lvar->current_usage.varname)) WRITE("LV\"%W\"", lvar->current_usage.varname);
	else WRITE("LV<nameless>");
	WRITE("-");
	Kinds__Textual__write(OUT, lvar->current_usage.kind_as_declared);
}

#line 11 "inform7/imperative-module/Chapter 3/Temporary Variables.w"
nonlocal_variable *TemporaryVariables__from_iname(inter_name *temp_iname, kind *K) {
	nonlocal_variable *temp = NonlocalVariables__temporary_global_variable();
	RTVariables__store_in_this_iname(temp, temp_iname);
	NonlocalVariables__set_kind(temp, K);
	return temp;
}

#line 18 "inform7/imperative-module/Chapter 3/Temporary Variables.w"
nonlocal_variable *TemporaryVariables__from_existing_variable(nonlocal_variable *existing, kind *K) {
	nonlocal_variable *temp = NonlocalVariables__temporary_global_variable();
	RTVariables__set_NVE_from_existing(temp, existing);
	NonlocalVariables__set_kind(temp, K);
	return temp;
}

#line 25 "inform7/imperative-module/Chapter 3/Temporary Variables.w"
nonlocal_variable *TemporaryVariables__from_nve(nonlocal_variable_emission nve, kind *K) {
	nonlocal_variable *temp = NonlocalVariables__temporary_global_variable();
	RTVariables__set_NVE(temp, nve);
	NonlocalVariables__set_kind(temp, K);
	return temp;
}

#line 36 "inform7/imperative-module/Chapter 3/Temporary Variables.w"
int formal_par_vars_made = FALSE;
nonlocal_variable *formal_par_VAR[8];
int formal_par_base = 0;
int TemporaryVariables__claim_formal_parameters(int how_many) {
	formal_par_base += how_many;
	if (formal_par_base + how_many > 8) internal_error("overflow on formal parameters");
	return formal_par_base + how_many;
}
void TemporaryVariables__release_formal_parameters(int how_many) {
	formal_par_base -= how_many;
	if (formal_par_base < 0) internal_error("underflow on formal parameters");
}
nonlocal_variable *TemporaryVariables__formal_parameter(int i) {
	i += formal_par_base;
	if (i >= 8) internal_error("too many formal parameter variables");
	if (formal_par_vars_made == FALSE) {
		for (int j=0; j<8; j++) {
			formal_par_VAR[j] = NonlocalVariables__new(EMPTY_WORDING, K_object, NULL);
			RTVariables__set_hierarchy_location(formal_par_VAR[j],
				TemporaryVariables__hl_of_formal_parameter(j));
		}
		formal_par_vars_made = TRUE;
	}
	nonlocal_variable *nlv = formal_par_VAR[i];
	return nlv;
}

#line 63 "inform7/imperative-module/Chapter 3/Temporary Variables.w"
inter_name *TemporaryVariables__iname_of_formal_parameter(int n) {
	n += formal_par_base;
	return Hierarchy__find(TemporaryVariables__hl_of_formal_parameter(n));
}

#line 68 "inform7/imperative-module/Chapter 3/Temporary Variables.w"
int TemporaryVariables__hl_of_formal_parameter(int n) {
	switch (n) {
		case 0: return formal_par0_HL;
		case 1: return formal_par1_HL;
		case 2: return formal_par2_HL;
		case 3: return formal_par3_HL;
		case 4: return formal_par4_HL;
		case 5: return formal_par5_HL;
		case 6: return formal_par6_HL;
		case 7: return formal_par7_HL;
	}
	internal_error("bad formal par number");
	return -1;
}

#line 40 "inform7/imperative-module/Chapter 3/Local Parking.w"
int LocalParking__park(stack_frame *frame, local_parking_lot *lot) {
	int NC = 0;
	local_variable *lvar;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame) NC++;
	if (NC > 0) {
		inter_name *park = LocalParking__array(NC, lot);
		inter_ti j = 0;
		LOOP_OVER_LOCALS_IN_FRAME(lvar, frame) {
			EmitCode__inv(SEQUENTIAL_BIP);
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__reference();
					EmitCode__down();
						EmitCode__inv(LOOKUP_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, park);
							EmitCode__val_number(j++);
						EmitCode__up();
					EmitCode__up();
					inter_symbol *lvar_s = LocalVariables__declare(lvar);
					EmitCode__val_symbol(K_value, lvar_s);
				EmitCode__up();
		}
	}
	return NC;
}

#line 68 "inform7/imperative-module/Chapter 3/Local Parking.w"
int LocalParking__park_with_private_lot(stack_frame *frame, rule *R, int marker) {
	int NC = 0;
	local_variable *lvar;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame) NC++;
	if (NC > 0) {
		local_parking_lot *lot = Responses__enable_private_parking(R, marker);
		LocalParking__array(NC, lot);
		return LocalParking__park(frame, lot);
	}
	return 0;
}

#line 83 "inform7/imperative-module/Chapter 3/Local Parking.w"
void LocalParking__retrieve(stack_frame *frame, local_parking_lot *lot) {
	inter_name *park = LocalParking__array(0, lot);
	inter_ti j=0;
	local_variable *lvar;
	LOOP_OVER_LOCALS_IN_FRAME(lvar, frame) {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, LocalVariables__declare(lvar));
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, park);
				EmitCode__val_number(j++);
			EmitCode__up();
		EmitCode__up();
	}
}

#line 110 "inform7/imperative-module/Chapter 3/Local Parking.w"
local_parking_lot *shared_parking = NULL;

#line 112 "inform7/imperative-module/Chapter 3/Local Parking.w"
local_parking_lot *LocalParking__new_lot(inter_name *iname) {
	local_parking_lot *lot = CREATE(local_parking_lot);
	lot->capacity = 2;
	lot->storage_iname = iname;
	return lot;
}

#line 123 "inform7/imperative-module/Chapter 3/Local Parking.w"
inter_name *LocalParking__array(int N, local_parking_lot *lot) {
	if (lot == NULL) {
		if (shared_parking == NULL)
			shared_parking = LocalParking__new_lot(Hierarchy__find(LOCALPARKING_HL));
		lot = shared_parking;
	}
	if (N > lot->capacity) lot->capacity = N;
	return lot->storage_iname;
}

#line 138 "inform7/imperative-module/Chapter 3/Local Parking.w"
inter_name *LocalParking__callings(void) {
	return LocalParking__array(27, NULL);
}

#line 146 "inform7/imperative-module/Chapter 3/Local Parking.w"
void LocalParking__compile_array(void) {
	local_parking_lot *lot;
	LOOP_OVER(lot, local_parking_lot) {
		packaging_state save = EmitArrays__begin_word(lot->storage_iname, K_value);
		for (int i=0; i<lot->capacity; i++) EmitArrays__numeric_entry(0);
		EmitArrays__end(save);

	}
}

#line 50 "inform7/imperative-module/Chapter 3/Code Blocks.w"
block_stack current_block_stack;
phrase_block *block_being_compiled = NULL; 
phrase_block *block_being_opened = NULL; 

#line 58 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__empty_stack(void) {
	current_block_stack.pb_sp = 0;
	block_being_compiled = NULL;
	block_being_opened = NULL;
}

#line 68 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__prepush_stack(void) {
	block_being_opened = &(current_block_stack.pb_stack[current_block_stack.pb_sp]);
}

#line 75 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__push_stack(void) {
	current_block_stack.pb_sp++;
	block_being_compiled = block_being_opened;
	block_being_opened = NULL;
}

#line 84 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__pop_stack(void) {
	current_block_stack.pb_sp--;
	if (current_block_stack.pb_sp > 0)
		block_being_compiled = &(current_block_stack.pb_stack[current_block_stack.pb_sp - 1]);
	else
		block_being_compiled = NULL;
	block_being_opened = NULL; 
}

#line 98 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__begin_code_blocks(void) {
	if (Frames__current_stack_frame() == NULL)
		internal_error("tried to use blocks outside stack frame");
	if (block_being_compiled)
		internal_error("tried to begin block stack already in use");
	CodeBlocks__empty_stack(); 
	LOGIF(LOCAL_VARIABLES, "Block stack now active\n");
}

#line 112 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__end_code_blocks(void) {
	while (block_being_compiled) {
		current_sentence = block_being_compiled->block_location;
		CodeBlocks__pop_stack();
	}
	block_being_compiled = NULL;
	LOGIF(LOCAL_VARIABLES, "Block stack now inactive\n");
}

#line 133 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__beginning_block_phrase(control_structure_phrase *csp) {
	if (current_block_stack.pb_sp == MAX_BLOCK_NESTING) {
		if (problem_count == 0) internal_error("block stack overflow");
		CodeBlocks__pop_stack();
	}
	CodeBlocks__prepush_stack();
	if (block_being_opened) 
{
#line 149 "inform7/imperative-module/Chapter 3/Code Blocks.w"
	block_being_opened->switch_val = NULL;
	block_being_opened->tail_schema = NULL;
	block_being_opened->block_location = current_sentence;
	block_being_opened->from_structure = csp;
	block_being_opened->label_following = -1;

}
#line 139 "inform7/imperative-module/Chapter 3/Code Blocks.w"
;
}

#line 158 "inform7/imperative-module/Chapter 3/Code Blocks.w"
int CodeBlocks__attach_back_schema(inter_schema *I, csi_state CSIS) {
	if (block_being_opened) {
		block_being_opened->switch_val = NULL;
		if (Invocations__get_no_tokens(CSIS.inv) > 0)
			block_being_opened->switch_val = CSIS.tokens->token_vals[0];
		block_being_opened->tail_schema = I;
		block_being_opened->compilation_state = CSIS;
		return TRUE;
	}
	return FALSE;
}

#line 174 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__open_code_block(void) {
	if (current_block_stack.pb_sp != MAX_BLOCK_NESTING) CodeBlocks__push_stack();
	LOGIF(LOCAL_VARIABLES, "Start of block level %d\n", current_block_stack.pb_sp);
}

#line 184 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__divide_code_block(void) {
	if (block_being_compiled == NULL) return; 
	LOGIF(LOCAL_VARIABLES, "Division in block level %d\n", current_block_stack.pb_sp);
	LocalVariableSlates__end_scope(current_block_stack.pb_sp);
}

#line 193 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__close_code_block(void) {
	if (block_being_compiled == NULL) return; 
	if (block_being_compiled->label_following >= 0) {
		TEMPORARY_TEXT(TL)
		WRITE_TO(TL, ".loop_break_%d", block_being_compiled->label_following);
		EmitCode__place_label(EmitCode__reserve_label(TL));
		DISCARD_TEXT(TL)
	}

	LOGIF(LOCAL_VARIABLES, "End of block level %d\n", current_block_stack.pb_sp);
	LocalVariableSlates__end_scope(current_block_stack.pb_sp);
	CSIInline__csi_inline_back(block_being_compiled->tail_schema,
		&(block_being_compiled->compilation_state));
	CodeBlocks__pop_stack();
}

#line 213 "inform7/imperative-module/Chapter 3/Code Blocks.w"
int CodeBlocks__inside_a_loop_body(void) {
	int i;
	for (i = current_block_stack.pb_sp-1; i >= 0; i--)
		if (ControlStructures__is_a_loop(current_block_stack.pb_stack[i].from_structure))
			return TRUE;
	return FALSE;
}

#line 229 "inform7/imperative-module/Chapter 3/Code Blocks.w"
int CodeBlocks__current_block_level(void) {
	return current_block_stack.pb_sp;
}

#line 233 "inform7/imperative-module/Chapter 3/Code Blocks.w"
inchar32_t *CodeBlocks__name_of_current_block(void) {
	if (block_being_compiled == NULL) return NULL;
	return ControlStructures__incipit(block_being_compiled->from_structure);
}

#line 238 "inform7/imperative-module/Chapter 3/Code Blocks.w"
parse_node *CodeBlocks__start_of_current_block(void) {
	if (block_being_compiled == NULL) return NULL;
	return block_being_compiled->block_location;
}

#line 243 "inform7/imperative-module/Chapter 3/Code Blocks.w"
parse_node *CodeBlocks__switch_value(void) {
	if (block_being_compiled == NULL) return NULL;
	return block_being_compiled->switch_val;
}

#line 252 "inform7/imperative-module/Chapter 3/Code Blocks.w"
int unique_breakage_count = 0;
void CodeBlocks__emit_break(void) {
	for (int i = current_block_stack.pb_sp-1; i >= 0; i--)
		if (ControlStructures__permits_break(current_block_stack.pb_stack[i].from_structure)) {
			if (current_block_stack.pb_stack[i].label_following == -1)
				current_block_stack.pb_stack[i].label_following =
					unique_breakage_count++;
			EmitCode__inv(JUMP_BIP);
			EmitCode__down();
				TEMPORARY_TEXT(TL)
				WRITE_TO(TL, ".loop_break_%d", current_block_stack.pb_stack[i].label_following);
				EmitCode__lab(EmitCode__reserve_label(TL));
				DISCARD_TEXT(TL)
			EmitCode__up();
			return;
		}
	internal_error("not inside a loop block");
}

#line 275 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__set_scope_to_current_block(local_variable *lvar) {
	if (Frames__current_stack_frame())
		LocalVariableSlates__set_scope_to(lvar,
			current_block_stack.pb_sp);
}

#line 286 "inform7/imperative-module/Chapter 3/Code Blocks.w"
void CodeBlocks__set_scope_to_block_about_to_open(local_variable *lvar) {
	if (Frames__current_stack_frame())
		LocalVariableSlates__set_scope_to(lvar,
			current_block_stack.pb_sp + 1);
}

#line 33 "inform7/imperative-module/Chapter 3/Functions.w"
packaging_state Functions__begin(inter_name *iname) {
	return Functions__begin_from_idb(iname, NULL, NULL);
}
packaging_state Functions__begin_framed(inter_name *iname, stack_frame *frame) {
	return Functions__begin_from_idb(iname, frame, NULL);
}

#line 52 "inform7/imperative-module/Chapter 3/Functions.w"
int function_compilation_is_happening_now = FALSE;
function_under_compilation current_function;

#line 56 "inform7/imperative-module/Chapter 3/Functions.w"
int Functions__a_function_is_being_compiled(void) {
	return function_compilation_is_happening_now;
}

#line 60 "inform7/imperative-module/Chapter 3/Functions.w"
id_body *Functions__defn_being_compiled(void) {
	if (function_compilation_is_happening_now)
		return current_function.from_idb;
	return NULL;
}

#line 66 "inform7/imperative-module/Chapter 3/Functions.w"
parse_node *Functions__line_being_compiled(void) {
	if (function_compilation_is_happening_now)
		return current_sentence;
	return NULL;
}

#line 72 "inform7/imperative-module/Chapter 3/Functions.w"
inter_package *Functions__package_being_compiled(void) {
	if (function_compilation_is_happening_now)
		return current_function.into_package;
	return NULL;
}

#line 78 "inform7/imperative-module/Chapter 3/Functions.w"
linked_list *Functions__current_label_namespaces(void) {
	if (function_compilation_is_happening_now) {
		if (current_function.from_idb)
			return current_function.from_idb->compilation_data.label_namespaces;
		return current_function.label_namespaces;
	}
	return NULL;
}

#line 91 "inform7/imperative-module/Chapter 3/Functions.w"
packaging_state Functions__begin_from_idb(inter_name *iname, stack_frame *frame,
	id_body *idb) {
	if (iname == NULL) internal_error("no iname for function");
	if (function_compilation_is_happening_now)
		internal_error("functions cannot be compiled simultaneously");
	function_compilation_is_happening_now = TRUE;

	if (frame == NULL) {
		frame = Frames__new_nonphrasal();
		current_function.currently_compiling_nnp = TRUE;
	} else {
		current_function.currently_compiling_nnp = FALSE;
	}
	current_function.function_stack_frame = frame;
	packaging_state save = Emit__new_packaging_state();
	current_function.into_package = Produce__function_body(Emit__tree(), &save, iname);
	current_function.currently_compiling_iname = iname;
	current_function.from_idb = idb;
	if (idb) {
		JumpLabels__restart_counters(idb);
		current_function.label_namespaces = NULL;
	} else {
		current_function.label_namespaces = NEW_LINKED_LIST(label_namespace);
	}
	Frames__make_current(frame);
	CodeBlocks__begin_code_blocks();
	LocalVariableSlates__declare_all(frame);
	return save;
}

#line 176 "inform7/imperative-module/Chapter 3/Functions.w"
void Functions__end(packaging_state save) {
	if (function_compilation_is_happening_now == FALSE)
		internal_error("function compilation has not started, so cannot end");

	stack_frame *frame = current_function.function_stack_frame;
	inter_name *kernel_name = NULL;
	inter_name *public_name = current_function.currently_compiling_iname;
	if ((Frames__uses_local_block_values(frame)) ||
		(Kinds__Behaviour__uses_block_values(frame->kind_returned)) ||
		(frame->no_formal_parameters_needed > 0))
		kernel_name = Functions__function_kernel(Emit__tree(), public_name);

	kind *F_kind = Frames__deduced_function_kind(frame);

	int needed = LocalVariableSlates__size(frame);
	if (kernel_name) needed++;
	if (TargetVMs__allow_this_many_locals(Task__vm(), needed) == FALSE)
		
{
#line 297 "inform7/imperative-module/Chapter 3/Functions.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TooManyLocals),
		"there are too many temporarily-named values in this phrase",
		"which may be a sign that it is complicated enough to need breaking up "
		"into smaller phrases making use of each other. "
		"The limit is 15 at a time for a Z-machine project (see the Settings) "
		"and 256 at a time for Glulx. That has to include both values created in the "
		"declaration of a phrase (e.g. the 'N' in 'To deduct (N - a number) points: "
		"...', or the 'watcher' in 'Instead of taking something in the presence of "
		"a man (called the watcher): ...'), and also values created with 'let' or "
		"'repeat' (each 'repeat' loop claiming two such values) - not to mention "
		"one or two values occasionally needed to work with Tables. Because of all "
		"this, it's best to keep the complexity to a minimum within any single phrase.");

}
#line 193 "inform7/imperative-module/Chapter 3/Functions.w"
;

	LocalVariableSlates__declare_all(frame);
	Produce__end_function_body(Emit__tree());

	if (kernel_name) 
{
#line 215 "inform7/imperative-module/Chapter 3/Functions.w"
	int returns_block_value =
		Kinds__Behaviour__uses_block_values(frame->kind_returned);
	inter_symbol *kernel_s = InterNames__to_symbol(kernel_name);
	inter_symbol *public_s = InterNames__to_symbol(public_name);
	inter_package *kernel_package = PackageInstruction__which(public_s);
	PackageInstruction__set_name_symbol(kernel_package, kernel_s);
	PackageInstruction__set_data_type(kernel_package, InterTypes__unchecked());

	inter_package *shell_package = Produce__function_body(Emit__tree(), NULL, public_name);
	inter_symbol *rv_symbol = NULL;
	
{
#line 243 "inform7/imperative-module/Chapter 3/Functions.w"
	if (returns_block_value)
		rv_symbol = Produce__local(Emit__tree(), K_number, TL_IS_6465, TL_IS_6466);
	LocalVariableSlates__declare_all_parameters(frame);
	if (!returns_block_value)
		rv_symbol = Produce__local(Emit__tree(), K_number, TL_IS_6467, TL_IS_6468);

}
#line 225 "inform7/imperative-module/Chapter 3/Functions.w"
;
	
{
#line 252 "inform7/imperative-module/Chapter 3/Functions.w"
	Frames__compile_lbv_setup(frame);

	for (int i=0; i<frame->no_formal_parameters_needed; i++) {
		nonlocal_variable *nlv = TemporaryVariables__formal_parameter(i);
		EmitCode__push(RTVariables__iname(nlv));
	}

}
#line 226 "inform7/imperative-module/Chapter 3/Functions.w"
;
	
{
#line 260 "inform7/imperative-module/Chapter 3/Functions.w"
	if (returns_block_value) {
		inter_name *iname = Hierarchy__find(COPYPV_HL);
		EmitCode__call(iname);
		EmitCode__down();
			EmitCode__val_symbol(K_number, rv_symbol);
			EmitCode__call(kernel_name);
			EmitCode__down();
				LocalVariableSlates__emit_all_parameters(frame);
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_symbol(K_value, rv_symbol);
			EmitCode__call(kernel_name);
			EmitCode__down();
				LocalVariableSlates__emit_all_parameters(frame);
			EmitCode__up();
		EmitCode__up();
	}

}
#line 227 "inform7/imperative-module/Chapter 3/Functions.w"
;
	
{
#line 284 "inform7/imperative-module/Chapter 3/Functions.w"
	for (int i=frame->no_formal_parameters_needed-1; i>=0; i--) {
		nonlocal_variable *nlv = TemporaryVariables__formal_parameter(i);
		EmitCode__pull(RTVariables__iname(nlv));
	}
	Frames__compile_lbv_teardown(frame);

}
#line 228 "inform7/imperative-module/Chapter 3/Functions.w"
;
	
{
#line 291 "inform7/imperative-module/Chapter 3/Functions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, rv_symbol);
	EmitCode__up();

}
#line 229 "inform7/imperative-module/Chapter 3/Functions.w"
;
	Produce__end_function_body(Emit__tree());

	PackageInstruction__set_name_symbol(shell_package, public_s);
	PackageInstruction__set_data_type(shell_package, Produce__kind_to_type(F_kind));

}
#line 198 "inform7/imperative-module/Chapter 3/Functions.w"
;

	CodeBlocks__end_code_blocks();
	if (current_function.currently_compiling_nnp) Frames__remove_nonphrase_stack_frame();
	Frames__remove_current();
	Packaging__exit(Emit__tree(), save);
	JumpLabels__compile_necessary_storage();

	function_compilation_is_happening_now = FALSE;
	current_function.currently_compiling_nnp = FALSE;
	current_function.function_stack_frame = NULL;
	current_function.into_package = NULL;
	current_function.currently_compiling_iname = NULL;
	current_function.from_idb = NULL;
}

#line 313 "inform7/imperative-module/Chapter 3/Functions.w"
inter_name *Functions__function_kernel(inter_tree *I, inter_name *public_name) {
	if (Packaging__housed_in_function(I, public_name) == FALSE)
		internal_error("routine not housed in function");
	package_request *P = InterNames__location(public_name);
	inter_name *kernel_name = Packaging__make_iname_within(P, TL_IS_6469);
	InterNames__set_flag(kernel_name, MAKE_NAME_UNIQUE_ISYMF);
	return kernel_name;
}

#line 39 "inform7/imperative-module/Chapter 3/Jump Labels.w"
void JumpLabels__write(OUTPUT_STREAM, text_stream *namespace) {
	label_namespace *lns = JumpLabels__obtain_namespace(namespace);
	WRITE("L_%S%d", lns->label_prefix, lns->label_counter);
}

#line 95 "inform7/imperative-module/Chapter 3/Jump Labels.w"
label_namespace *JumpLabels__obtain_namespace(text_stream *name) {
	linked_list *namespaces = Functions__current_label_namespaces();
	if (namespaces == NULL) internal_error("labels are available only within functions");
	label_namespace *lns;
	LOOP_OVER_LINKED_LIST(lns, label_namespace, namespaces)
		if (Str__eq(name, lns->label_prefix))
			return lns;

	if (Str__len(name) > MAX_NAMESPACE_PREFIX_LENGTH) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_LabelNamespaceTooLong),
			"a label namespace prefix is too long",
			"and should be shortened to a few alphabetic characters.");
		Str__truncate(name, MAX_NAMESPACE_PREFIX_LENGTH);
	}
	lns = CREATE(label_namespace);
	lns->label_prefix = Str__duplicate(name);
	lns->label_storage_iname =
		Enclosures__new_iname(LABEL_STORAGES_HAP, LABEL_ASSOCIATED_STORAGE_HL);
	lns->label_counter = 0;
	lns->max_label_counter = 0;
	lns->allocate_storage = 0;
	lns->storage_compiled = FALSE;
	lns->storage_requested = FALSE;
	ADD_TO_LINKED_LIST(lns, label_namespace, namespaces);
	return lns;
}

#line 127 "inform7/imperative-module/Chapter 3/Jump Labels.w"
void JumpLabels__restart_counters(id_body *idb) {
	label_namespace *lns;
	LOOP_OVER_LINKED_LIST(lns, label_namespace, idb->compilation_data.label_namespaces)
		lns->label_counter = 0;
}

#line 136 "inform7/imperative-module/Chapter 3/Jump Labels.w"
int JumpLabels__read_counter(text_stream *namespace, int advance_by) {
	label_namespace *lns = JumpLabels__obtain_namespace(namespace);
	int c = lns->label_counter;
	lns->label_counter += advance_by;
	if (lns->max_label_counter < lns->label_counter)
		lns->max_label_counter = lns->label_counter;
	if (lns->label_counter < 0) internal_error("label counter negative");
	return c;
}

#line 150 "inform7/imperative-module/Chapter 3/Jump Labels.w"
void JumpLabels__allocate_storage(text_stream *namespace, int multiplier) {
	label_namespace *lns = JumpLabels__obtain_namespace(namespace);
	if (multiplier > lns->allocate_storage) lns->allocate_storage = multiplier;
	lns->storage_requested = TRUE;
}

#line 156 "inform7/imperative-module/Chapter 3/Jump Labels.w"
inter_name *JumpLabels__storage_iname(text_stream *namespace) {
	label_namespace *lns = JumpLabels__obtain_namespace(namespace);
	return lns->label_storage_iname;
}

#line 165 "inform7/imperative-module/Chapter 3/Jump Labels.w"
void JumpLabels__compile_necessary_storage(void) {
	linked_list *namespaces = Functions__current_label_namespaces();
	label_namespace *lns;
	LOOP_OVER_LINKED_LIST(lns, label_namespace, namespaces)
		if ((lns->storage_compiled == FALSE) && (lns->storage_requested)) {
			int N = (lns->allocate_storage)*(lns->max_label_counter + 1);
			if (N > 0) {
				packaging_state save =
					EmitArrays__begin_word(lns->label_storage_iname, K_value);
				for (int i=0; i<N; i++) EmitArrays__numeric_entry(0);
				if (N == 1) EmitArrays__numeric_entry(0);
				EmitArrays__end(save);
				lns->storage_compiled = TRUE;
			}
		}
}

#line 30 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
inter_name *PhraseRequests__simple_request(id_body *idb, kind *req_kind) {
	return PhraseRequests__complex_request(idb, req_kind, NULL, EMPTY_WORDING);
}

#line 34 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
inter_name *PhraseRequests__complex_request(id_body *idb, kind *req_kind,
	kind_variable_declaration *kvd, wording W) {
	if (IDTypeData__invoked_inline(idb))
		
{
#line 55 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
	TEMPORARY_TEXT(identifier)
	
{
#line 63 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
	inchar32_t *p = CompileImperativeDefn__get_inline_definition(idb);
	for (int i=0; p[i]; i++)
		if (Characters__isalpha(p[i])) {
			int j = 0;
			while (((Characters__isalpha(p[i])) ||
				(Characters__isdigit(p[i])) || (p[i] == '_')) && (j++ < 31))
				PUT_TO(identifier, p[i++]);
			break;
		}

}
#line 56 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
;
	if (Str__len(identifier) == 0) 
{
#line 74 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
	current_sentence = ImperativeDefinitions__body_at(idb);
	Problems__quote_source(1, current_sentence);
	Problems__quote_phrase(2, idb);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_PhraseNamedI6Failed));
	Problems__issue_problem_segment(
		"You wrote %1, defining the phrase '%2' with a piece of Inform 6 "
		"code, but also giving it a name as a function to be used in an "
		"equation, or in some functional programming context. That's only "
		"allowed if the I6 definition consists simply of a call to an "
		"I6 function - and this doesn't, so far as I can see.");
	Problems__issue_problem_end();
	WRITE_TO(identifier, "ErrorRecoverySymbol");

}
#line 57 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
;
	inter_name *symb = HierarchyLocations__find_by_name(Emit__tree(), identifier);
	DISCARD_TEXT(identifier)
	return symb;

}
#line 37 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
;
	to_phrase_request *req = PhraseRequests__request_inner(idb, req_kind, kvd, W);
	return req->req_iname;
}

#line 100 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
to_phrase_request *PhraseRequests__request_inner(id_body *idb, kind *K,
	kind_variable_declaration *kvd, wording W) {
	
{
#line 113 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
	if ((idb == NULL) || (K == NULL)) internal_error("bad request");
	if (Kinds__Behaviour__semidefinite(K) == FALSE) {
		LOG("Kind K = %u\n", K);
		Problems__quote_source(1, ImperativeDefinitions__body_at(idb));
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UndeterminedKind));
		if (Wordings__empty(W)) {
			Problems__issue_problem_segment(
				"The phrase %1 needs to be used in such a way that I know what kinds "
				"of values go into it.");
		} else {
			Problems__quote_wording_as_source(2, W);
			Problems__issue_problem_segment(
				"The phrase %1 needs to be used in such a way that I know what kinds "
				"of values go into it; so I'm not sure how to make sense of it from %2.");
		}
		Problems__issue_problem_end();
	}

}
#line 102 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
;
	
{
#line 132 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
	to_phrase_request *req;
	LOOP_OVER(req, to_phrase_request)
		if (idb == req->compile_from)
			if (Kinds__eq(K, req->req_kind))
				return req;

}
#line 103 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
;
	
{
#line 139 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
	to_phrase_request *req = CREATE(to_phrase_request);
	req->req_kind = K;
	req->compile_from = idb;
	Latticework__unpack_kvd(req->kv_interpretation, kvd);
	package_request *P = Hierarchy__package_within(REQUESTS_HAP,
		CompileImperativeDefn__requests_package(idb));
	req->req_iname = Hierarchy__make_iname_in(PHRASE_FN_HL, P);
	req->md_iname = Hierarchy__make_iname_in(PHRASE_SYNTAX_MD_HL, P);
	text_stream *desc = Str__new();
	WRITE_TO(desc, "phrase request (%u) for '%W'",
		K, Node__get_text(req->compile_from->head_of_defn->at));
	Sequence__queue(&PhraseRequests__compilation_agent,
		STORE_POINTER_to_phrase_request(req), desc);
	return req;

}
#line 104 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
;
}

#line 157 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
kind *PhraseRequests__kind_of_request(to_phrase_request *req) {
	if (req == NULL) internal_error("null request");
	return req->req_kind;
}

#line 162 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
kind **PhraseRequests__kind_variables_for_request(to_phrase_request *req) {
	if (req == NULL) internal_error("null request");
	return req->kv_interpretation;
}

#line 171 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
void PhraseRequests__compilation_agent(compilation_subtask *task) {
	to_phrase_request *req = RETRIEVE_POINTER_to_phrase_request(task->data);
	CompileImperativeDefn__go(req->compile_from, NULL, req, NULL);
	CompileImperativeDefn__advance_progress_bar(req->compile_from,
		&total_phrases_compiled, total_phrases_to_compile);
	req->compile_from->compilation_data.at_least_one_compiled_form_needed = FALSE;
}

#line 184 "inform7/imperative-module/Chapter 3/Phrase Requests.w"
void PhraseRequests__invoke_to_begin(void) {
	if (Task__begin_execution_at_to_begin()) {
		inter_name *iname = Hierarchy__find(SUBMAIN_HL);
		packaging_state save = Functions__begin(iname);
		imperative_defn *beginner = ToPhraseFamily__to_begin();
		if (beginner) {
			inter_name *begin_fn =
				PhraseRequests__simple_request(
					beginner->body_of_defn,
					Kinds__function_kind(0, NULL, K_nil));
			EmitCode__call(begin_fn);
		}
		Functions__end(save);
		Hierarchy__make_available(iname);
	}
}

#line 46 "inform7/imperative-module/Chapter 3/Closures.w"
inter_name *Closures__iname(constant_phrase *cphr) {
	if (cphr->cphr_iname == NULL) {
		id_body *idb = ToPhraseFamily__body_of_constant(cphr);
		if (idb == NULL) internal_error("cannot reconstruct phrase from cphr");
		package_request *P = Hierarchy__package_within(CLOSURES_HAP,
			CompileImperativeDefn__requests_package(idb));
		cphr->cphr_iname = Hierarchy__make_iname_in(CLOSURE_DATA_HL, P);
	}
	return cphr->cphr_iname;
}

#line 60 "inform7/imperative-module/Chapter 3/Closures.w"
void Closures__compile_closures(void) {
	constant_phrase *cphr;
	LOOP_OVER(cphr, constant_phrase) {
		id_body *idb = ToPhraseFamily__body_of_constant(cphr);
		if (idb == NULL) internal_error("cannot reconstruct phrase from cphr");
		ToPhraseFamily__kind(cphr);
		
{
#line 90 "inform7/imperative-module/Chapter 3/Closures.w"
	inter_name *iname = Closures__iname(cphr);
	packaging_state save = EmitArrays__begin_word(iname, K_value);

	RTKindIDs__strong_ID_array_entry(cphr->cphr_kind);

	inter_name *RS = PhraseRequests__simple_request(idb, ToPhraseFamily__kind(cphr));
	EmitArrays__iname_entry(RS);

	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%W", Nouns__nominative_singular(cphr->name));
	EmitArrays__text_entry(name);
	DISCARD_TEXT(name)

	EmitArrays__end(save);

	if (Str__len(cphr->Inter_alias) > 0)
		
{
#line 109 "inform7/imperative-module/Chapter 3/Closures.w"
	package_request *P = InterNames__location(iname);
	inter_name *con_iname = Hierarchy__make_iname_in(PHRASE_ALIAS_HL, P);
	InterNames__set_translation(con_iname, cphr->Inter_alias);
	Emit__iname_constant(con_iname, NULL, RS);
	InterNames__clear_flag(con_iname, MAKE_NAME_UNIQUE_ISYMF);
	Hierarchy__make_available(con_iname);

}
#line 106 "inform7/imperative-module/Chapter 3/Closures.w"
;

}
#line 66 "inform7/imperative-module/Chapter 3/Closures.w"
;
	}
}

#line 141 "inform7/imperative-module/Chapter 3/Closures.w"
void Closures__compile_default_closure(inter_name *closure_identifier, kind *K) {
	text_stream *desc = Str__new();
	WRITE_TO(desc, "default closure for %u", K);
	default_closure_request	*dcr = CREATE(default_closure_request);
	dcr->closure_identifier = closure_identifier;
	dcr->K = K;
	Sequence__queue(&Closures__compilation_agent, STORE_POINTER_default_closure_request(dcr), desc);
}

#line 154 "inform7/imperative-module/Chapter 3/Closures.w"
void Closures__compilation_agent(compilation_subtask *t) {
	default_closure_request	*dcr = RETRIEVE_POINTER_default_closure_request(t->data);
	package_request *P = RTKindConstructors__kind_package(dcr->K);
	inter_name *rname = Hierarchy__make_iname_in(DEFAULT_CLOSURE_FN_HL, P);
	
{
#line 163 "inform7/imperative-module/Chapter 3/Closures.w"
	packaging_state save = Functions__begin(rname);
	LocalVariables__new_other_parameter(TL_IS_6470);
	LocalVariables__new_other_parameter(TL_IS_6471);
	LocalVariables__new_other_parameter(TL_IS_6472);
	LocalVariables__new_other_parameter(TL_IS_6473);
	LocalVariables__new_other_parameter(TL_IS_6474);
	LocalVariables__new_other_parameter(TL_IS_6475);
	LocalVariables__new_other_parameter(TL_IS_6476);
	LocalVariables__new_other_parameter(TL_IS_6477);
	kind *result = NULL;
	Kinds__binary_construction_material(dcr->K, NULL, &result);
	if (Kinds__get_construct(result) != CON_NIL) {
		EmitCode__inv(RETURN_BIP);
		EmitCode__down();

		if (Kinds__Behaviour__uses_block_values(result)) {
			inter_name *iname = Hierarchy__find(CREATEPV_HL);
			EmitCode__call(iname);
			EmitCode__down();
			RTKindIDs__emit_strong_ID_as_val(result);
			EmitCode__up();
		} else {
			if (DefaultValues__val(result, EMPTY_WORDING, NULL) != TRUE)
				EmitCode__val_number(0);
		}

		EmitCode__up();
	}
	Functions__end(save);

}
#line 158 "inform7/imperative-module/Chapter 3/Closures.w"
;
	
{
#line 194 "inform7/imperative-module/Chapter 3/Closures.w"
	packaging_state save = EmitArrays__begin_word(dcr->closure_identifier, K_value);
	RTKindIDs__strong_ID_array_entry(dcr->K);
	EmitArrays__iname_entry(rname);
	TEMPORARY_TEXT(DVT)
	WRITE_TO(DVT, "default value of "); Kinds__Textual__write(DVT, dcr->K);
	EmitArrays__text_entry(DVT);
	DISCARD_TEXT(DVT)
	EmitArrays__end(save);

}
#line 159 "inform7/imperative-module/Chapter 3/Closures.w"
;
}

#line 11 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__not_from_phrase(id_body *idb, int *i, int max_i,
	shared_variable_access_list *legible, rule *R) {
	if (idb->compilation_data.at_least_one_compiled_form_needed) {
		CompileImperativeDefn__go(idb, legible, NULL, R);
		CompileImperativeDefn__advance_progress_bar(idb, i, max_i);
		idb->compilation_data.at_least_one_compiled_form_needed = FALSE;
	}
}

#line 20 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__advance_progress_bar(id_body *idb, int *i, int max_i) {
	if (idb->compilation_data.at_least_one_compiled_form_needed) {
		(*i)++;
		ProgressBar__update(4, ((float) (*i))/((float) max_i));
	}
}

#line 30 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__go(id_body *idb, shared_variable_access_list *legible,
	to_phrase_request *req, rule *R) {
	parse_node *code_at = ImperativeDefinitions__body_at(idb);
	if (Node__is(code_at->next, DEFN_CONT_NT)) code_at = code_at->next;

	LOGIF(PHRASE_COMPILATION, "Compiling phrase:\n$T", code_at);

	current_sentence = code_at;
	stack_frame *frame = &(idb->compilation_data.id_stack_frame);
	inter_name *iname = req?(req->req_iname):(CompileImperativeDefn__iname(idb));
	inter_name *md_iname = req?(req->md_iname):NULL;

	
{
#line 71 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
	id_type_data *idtd = &(idb->type_data);

	kind *version_kind = NULL;
	if (req) version_kind = PhraseRequests__kind_of_request(req);
	else version_kind = IDTypeData__kind(idtd);
	CompileImperativeDefn__set_up_stack_frame_for_compilation(frame, idtd, version_kind, FALSE);

	if (req) Frames__set_kind_variables(frame,
		PhraseRequests__kind_variables_for_request(req));
	else Frames__set_kind_variables(frame, NULL);

	Frames__set_shared_variable_access_list(frame, legible);

	LocalVariableSlates__deallocate_all(frame); 
	PreformCache__warn_of_changes(); 

}
#line 42 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
;

	packaging_state save = Functions__begin_from_idb(iname, frame, idb);
	
{
#line 59 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
	if (req == NULL) {
		EmitCode__comment(TL_IS_6478);
	} else {
		TEMPORARY_TEXT(C)
		WRITE_TO(C, "Request %d: ", req->allocation_id);
		Kinds__Textual__write(C, PhraseRequests__kind_of_request(req));
		EmitCode__comment(C);
		DISCARD_TEXT(C)
	}
	ImperativeDefinitions__write_comment_describing(idb->head_of_defn);

}
#line 45 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
;
	
{
#line 88 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
	current_sentence = code_at;
	if (RTRules__compile_test_head(idb, R) == FALSE) {
		if (code_at) {
			VerifyTree__verify_structure_from(code_at);
			CompileBlocksAndLines__full_definition_body(1, code_at->down, TRUE);
			VerifyTree__verify_structure_from(code_at);
		}
		current_sentence = code_at;
		RTRules__compile_test_tail(idb, R);

		
{
#line 110 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
	kind *K = Frames__get_kind_returned();
	if (K) {
		if (DefaultValues__val(K, EMPTY_WORDING,
			"value decided by this phrase") != TRUE) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_DefaultDecideFails),
				"it's not possible to decide such a value",
				"so this can't be allowed.");
			EmitCode__val_number(0);
		}
	} else {
		EmitCode__val_number(0); 
	}
	EmitCode__up();

}
#line 98 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
;
	}

}
#line 46 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
;
	Functions__end(save);

	if (md_iname) {
		TEMPORARY_TEXT(syn)
		WRITE_TO(syn, "%W", idb->head_of_defn->log_text);
		Emit__text_constant(md_iname, syn);
		DISCARD_TEXT(syn)
	}
	current_sentence = NULL;
}

#line 150 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
id_compilation_data CompileImperativeDefn__new_data(parse_node *p) {
	id_compilation_data phcd;
	phcd.id_stack_frame = Frames__new();
	phcd.at_least_one_compiled_form_needed = TRUE;

	phcd.inline_wn = -1;
	phcd.inline_front_schema = NULL;
	phcd.inline_back_schema = NULL;
	phcd.inter_defn_converted = FALSE;
	phcd.inline_mor = DONT_KNOW_MOR;

	phcd.ph_iname = NULL;
	phcd.label_namespaces = NEW_LINKED_LIST(label_namespace);
	phcd.requests_package = NULL;
	phcd.compile_with_run_time_debugging = FALSE;
	return phcd;
}

#line 173 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__set_iname(id_body *idb, inter_name *iname) {
	idb->compilation_data.ph_iname = iname;
}

#line 177 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
inter_name *CompileImperativeDefn__iname(id_body *idb) {
	return idb->compilation_data.ph_iname;
}

#line 185 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
int CompileImperativeDefn__is_inline(id_body *idb) {
	if (idb->compilation_data.inline_wn < 0) return FALSE;
	return TRUE;
}

#line 190 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__make_inline(id_body *idb, int inline_wn, int mor) {
	idb->compilation_data.inline_wn = inline_wn;
	idb->compilation_data.inline_mor = mor;
	idb->compilation_data.at_least_one_compiled_form_needed = FALSE;
}

#line 196 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
inchar32_t *CompileImperativeDefn__get_inline_definition(id_body *idb) {
	if (idb->compilation_data.inline_wn < 0)
		internal_error("tried to access inline definition of non-inline phrase");
	return Lexer__word_text(idb->compilation_data.inline_wn);
}

#line 202 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
inter_schema *CompileImperativeDefn__get_front_schema(id_body *idb) {
	
{
#line 213 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
	if (idb->compilation_data.inter_defn_converted == FALSE) {
		if (idb->compilation_data.inline_wn >= 0) {
			ParsingSchemas__from_inline_phrase_definition(
				CompileImperativeDefn__get_inline_definition(idb),
				&(idb->compilation_data.inline_front_schema),
				&(idb->compilation_data.inline_back_schema),
				Provenance__nowhere());
			CompileImperativeDefn__issue_schema_errors(current_sentence,
				idb->compilation_data.inline_front_schema,
				idb->compilation_data.inline_back_schema);
		}
		idb->compilation_data.inter_defn_converted = TRUE;
	}

}
#line 203 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
;
	return idb->compilation_data.inline_front_schema;
}

#line 207 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
inter_schema *CompileImperativeDefn__get_back_schema(id_body *idb) {
 	
{
#line 213 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
	if (idb->compilation_data.inter_defn_converted == FALSE) {
		if (idb->compilation_data.inline_wn >= 0) {
			ParsingSchemas__from_inline_phrase_definition(
				CompileImperativeDefn__get_inline_definition(idb),
				&(idb->compilation_data.inline_front_schema),
				&(idb->compilation_data.inline_back_schema),
				Provenance__nowhere());
			CompileImperativeDefn__issue_schema_errors(current_sentence,
				idb->compilation_data.inline_front_schema,
				idb->compilation_data.inline_back_schema);
		}
		idb->compilation_data.inter_defn_converted = TRUE;
	}

}
#line 208 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
;
 	return idb->compilation_data.inline_back_schema;
}

#line 228 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__issue_schema_errors(parse_node *from,
	inter_schema *sch1, inter_schema *sch2) {
	int E = LinkedLists__len(sch1->parsing_errors);
	if (sch2) E += LinkedLists__len(sch2->parsing_errors);
	if (E > 0) {
		Problems__quote_source(1, from);
		Problems__quote_stream(4, sch1->converted_from);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_InlineSchemaErrors));
		Problems__issue_problem_segment(
			"In %1, syntax error(s) were found in the '(-' ... '-)' schema '%4':");
		schema_parsing_error *err;
		int ec = 1;
		if ((sch1) && (sch1->parsing_errors))
			LOOP_OVER_LINKED_LIST(err, schema_parsing_error, sch1->parsing_errors) {
				Problems__quote_number(2, &ec);
				Problems__quote_stream(3, err->message);
				Problems__issue_problem_segment("%P (%2). %3");
				ec++;
			}
		if ((sch2) && (sch2->parsing_errors))
			LOOP_OVER_LINKED_LIST(err, schema_parsing_error, sch2->parsing_errors) {
				Problems__quote_number(2, &ec);
				Problems__quote_stream(3, err->message);
				Problems__issue_problem_segment("%P (%2). %3");
				ec++;
			}
		Problems__issue_problem_end();
	}
}

#line 264 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__prepare_for_requests(id_body *idb) {
	idb->compilation_data.requests_package =
		Hierarchy__local_package_to(PHRASES_HAP, idb->head_of_defn->at);
}
package_request *CompileImperativeDefn__requests_package(id_body *idb) {
	return idb->compilation_data.requests_package;
}

#line 277 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__initialise_stack_frame(id_body *body) {
	stack_frame *frame = &(body->compilation_data.id_stack_frame);
	CompileImperativeDefn__set_up_stack_frame_for_compilation(frame, &(body->type_data),
		IDTypeData__kind(&(body->type_data)), TRUE);
	if (PhraseOptions__allows_options(body))
		LocalVariables__options_parameter_is_needed(frame);
}

#line 292 "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w"
void CompileImperativeDefn__set_up_stack_frame_for_compilation(stack_frame *frame,
	id_type_data *idtd, kind *kind_in_this_compilation, int first) {
	if (Kinds__get_construct(kind_in_this_compilation) != CON_phrase)
		internal_error("not a function kind");

	kind *args = NULL, *ret = NULL;
	Kinds__binary_construction_material(kind_in_this_compilation, &args, &ret);

	int N = IDTypeData__get_no_tokens(idtd);
	for (int i=0; i<N; i++) {
		if (Kinds__get_construct(args) != CON_TUPLE_ENTRY) internal_error("bad tupling");
		kind *K;
		Kinds__binary_construction_material(args, &K, &args);
		if (first) {
			LocalVariables__new_call_parameter(frame, idtd->token_sequence[i].token_name, K);
		} else {
			local_variable *lvar = LocalVariables__get_ith_parameter(frame, i);
			if (lvar) LocalVariables__set_kind(lvar, K);
		}
	}

	if (Kinds__eq(ret, K_nil)) Frames__set_kind_returned(frame, NULL);
	else Frames__set_kind_returned(frame, ret);
}

#line 16 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__from_terms_in_void_context(i6_schema *sch,
	pcalc_term *pt1, pcalc_term *pt2) {
	CompileSchemas__sch_emit_inner(sch, pt1, pt2, NULL, NULL, NULL, TRUE);
}

#line 21 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__from_terms_in_val_context(i6_schema *sch,
	pcalc_term *pt1, pcalc_term *pt2) {
	CompileSchemas__sch_emit_inner(sch, pt1, pt2, NULL, NULL, NULL, FALSE);
}

#line 26 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__with_callbacks_in_val_context(i6_schema *sch,
	void *opaque1, void *opaque2, void (*f)(void *opaque)) {
	CompileSchemas__sch_emit_inner(sch, NULL, NULL, opaque1, opaque2, f, FALSE);
}

#line 31 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__from_local_variables_in_void_context(i6_schema *sch,
	local_variable *v1, local_variable *v2) {
	pcalc_term pt1 = Terms__new_constant(
		Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, v1));
	pcalc_term pt2 = Terms__new_constant(
		Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, v2));
	CompileSchemas__from_terms_in_void_context(sch, &pt1, &pt2);
}

#line 40 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__from_local_variables_in_val_context(i6_schema *sch,
	local_variable *v1, local_variable *v2) {
	pcalc_term pt1 = Terms__new_constant(
		Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, v1));
	pcalc_term pt2 = Terms__new_constant(
		Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, v2));
	CompileSchemas__from_terms_in_val_context(sch, &pt1, &pt2);
}

#line 49 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__from_annotated_schema(annotated_i6_schema *asch) {
	if (asch->negate_schema) {
		EmitCode__inv(NOT_BIP);
		EmitCode__down();
	}
	CompileSchemas__from_terms_in_void_context(asch->schema, &(asch->pt0), &(asch->pt1));
	if (asch->negate_schema) {
		EmitCode__up();
	}
}

#line 77 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__sch_emit_inner(i6_schema *sch, pcalc_term *pt1, pcalc_term *pt2,
	void *opaque1, void *opaque2, void (*f)(void *opaque), int void_context) {
	i6s_emission_state ems;
	if ((pt1) && (pt1->constant) && (pt1->term_checked_as_kind == NULL))
		pt1->term_checked_as_kind = Specifications__to_kind(pt1->constant);
	if ((pt2) && (pt2->constant) && (pt2->term_checked_as_kind == NULL))
		pt2->term_checked_as_kind = Specifications__to_kind(pt2->constant);
	ems.ops_termwise[0] = pt1;
	ems.ops_termwise[1] = pt2;
	ems.ops_termwise_opaque[0] = opaque1;
	ems.ops_termwise_opaque[1] = opaque2;
	ems.opaque_term_compiler = f;
	ems.by_ref = sch->compiled->dereference_mode;

	value_holster VH = Holsters__new(void_context?INTER_VOID_VHMODE:INTER_VAL_VHMODE);
	EmitInterSchemas__emit(Emit__tree(), &VH, sch->compiled,
		IdentifierFinders__common_names_only(),
		&CompileSchemas__from_schema_token, NULL, &ems);
	I6Errors__internal_error_on_schema_errors(sch->compiled);
}

#line 105 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
rule *rule_to_which_this_is_a_response = NULL; 
int response_marker_within_that_rule = -1; 

#line 108 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__from_schema_token(value_holster *VH,
	inter_schema_token *t, void *ems_s, int prim_cat, text_stream *arg_L) {
	i6s_emission_state *ems = (i6s_emission_state *) ems_s;

	int m = t->inline_modifiers;
	int by_reference = (m & BY_REFERENCE_ISSBM)?TRUE:(ems->by_ref);

	if (t->inline_command == substitute_ISINC)   
{
#line 125 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
	int N = t->constant_number;
	if ((N < 0) || (N >= 2)) internal_error("schemas are currently limited to *1 and *2");
	pcalc_term *this = ems->ops_termwise[N], *other = ems->ops_termwise[1-N];
	rule *R = rule_to_which_this_is_a_response;
	int M = response_marker_within_that_rule;
	if ((other) &&
		(m & ADOPT_LOCAL_STACK_FRAME_ISSBM) &&
		(Rvalues__is_CONSTANT_of_kind(other->constant, K_response))) {
		rule_to_which_this_is_a_response = Rvalues__to_rule(other->constant);
		response_marker_within_that_rule = Rvalues__to_response_marker(other->constant);
	}
	kind *K = NULL;
	if ((other) && (m & CAST_TO_KIND_OF_OTHER_TERM_ISSBM)) K = other->term_checked_as_kind;
	if (ems->opaque_term_compiler)
		(*(ems->opaque_term_compiler))(ems->ops_termwise_opaque[N]);
	else
		CompileSchemas__compile_term_of_token(this, m, K, by_reference);
	rule_to_which_this_is_a_response = R;
	response_marker_within_that_rule = M;

}
#line 115 "inform7/imperative-module/Chapter 4/Compile Schemas.w"

	else if (t->inline_command == combine_ISINC) 
{
#line 150 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
	if (ems->opaque_term_compiler) internal_error("'*&' can't be compiled opaquely");
	int emit_without_combination = TRUE;
	pcalc_term *pt0 = ems->ops_termwise[0], *pt1 = ems->ops_termwise[1];
	if ((pt0) && (pt1)) {
		kind *reln_K = pt0->term_checked_as_kind;
		kind *comb_K = pt1->term_checked_as_kind;
		if ((Kinds__get_construct(reln_K) == CON_relation) &&
			(Kinds__get_construct(comb_K) == CON_combination)) {
			kind *req_A = NULL, *req_B = NULL;
			if (Kinds__Behaviour__definite(req_A) == FALSE) req_A = NULL;
			if (Kinds__Behaviour__definite(req_B) == FALSE) req_B = NULL;
			Kinds__binary_construction_material(reln_K, &req_A, &req_B);
			parse_node *spec_A = NULL, *spec_B = NULL;
			Rvalues__to_pair(pt1->constant, &spec_A, &spec_B);
			if (ems->by_ref) CompileValues__to_code_val_of_kind(spec_A, req_A);
			else             CompileValues__to_fresh_code_val_of_kind(spec_A, req_A);
			if (ems->by_ref) CompileValues__to_code_val_of_kind(spec_B, req_B);
			else             CompileValues__to_fresh_code_val_of_kind(spec_B, req_B);
			emit_without_combination = FALSE;
		}
	}
	if (emit_without_combination) {
		CompileSchemas__compile_term_of_token(pt1, m, NULL, by_reference);
		EmitCode__val_number(0);
	}

}
#line 116 "inform7/imperative-module/Chapter 4/Compile Schemas.w"

	else internal_error("unimplemented command in schema");
}

#line 180 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__compile_term_of_token(pcalc_term *pt, int m, kind *cast_to,
	int by_reference) {
	if (pt == NULL) internal_error("no term");
	if (m & GIVE_KIND_ID_ISSBM) 
{
#line 189 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
	RTKindIDs__emit_weak_ID_as_val(pt->term_checked_as_kind);
	return;

}
#line 183 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
;
	if (m & GIVE_COMPARISON_ROUTINE_ISSBM) 
{
#line 193 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
	inter_name *cr;
	if (pt->term_checked_as_kind)
		cr = RTKindConstructors__comparison_fn_iname(pt->term_checked_as_kind);
	else
		cr = Hierarchy__find(SIGNEDCOMPARE_HL);
	EmitCode__val_iname(K_value, cr);
	return;

}
#line 184 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
;
	
{
#line 202 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
	int storage_mode = COMPILE_LVALUE_AS_RVALUE;
	if (m & LVALUE_CONTEXT_ISSBM)      storage_mode = COMPILE_LVALUE_AS_LVALUE;
	if (m & STORAGE_AS_FUNCTION_ISSBM) storage_mode = COMPILE_LVALUE_AS_FUNCTION;
	pcalc_term cpt = *pt;
	if ((m & DEREFERENCE_PROPERTY_ISSBM) &&
		(Node__is(cpt.constant, CONSTANT_NT)) &&
		(Kinds__get_construct(Specifications__to_kind(cpt.constant)) == CON_property))
			cpt = Terms__new_constant(
				Lvalues__new_PROPERTY_VALUE(
					Node__duplicate(cpt.constant), Rvalues__new_self_object_constant()));
	if ((storage_mode != COMPILE_LVALUE_AS_RVALUE) &&
		((cpt.constant) && (Lvalues__is_lvalue(cpt.constant)))) {
		value_holster VH = Holsters__new(INTER_VAL_VHMODE);
		CompileLvalues__compile_in_mode(&VH, cpt.constant, storage_mode);
	} else {
		CompileSchemas__compile_term(cpt, cast_to, by_reference);
	}

}
#line 185 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
;
}

#line 226 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
void CompileSchemas__compile_term(pcalc_term pt, kind *K, int by_reference) {
	if (pt.variable >= 0) 
{
#line 237 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
	local_variable *lvar = LocalVariables__find_pcalc_var(pt.variable);
	if (lvar == NULL) {
		LOG("var is %d\n", pt.variable);
		internal_error("no local exists which corresponds to calculus variable");
	}
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	EmitCode__val_symbol(K_value, lvar_s);
	return;

}
#line 227 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
;
	if (pt.constant)      
{
#line 255 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
	if (pt.cinder >= 0) {
		local_variable *lvar = Cinders__find_cinder_var(pt.cinder);
		if (lvar == NULL) internal_error("absent calculus variable");
		inter_symbol *lvar_s = LocalVariables__declare(lvar);
		EmitCode__val_symbol(K_value, lvar_s);
	} else {
		if (Specifications__is_phrasal(pt.constant)) Dash__check_value(pt.constant, NULL);
		if (by_reference) CompileValues__to_code_val_of_kind(pt.constant, K);
		else              CompileValues__to_fresh_code_val_of_kind(pt.constant, K);
	}
	return;

}
#line 228 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
;
	if (pt.function)      
{
#line 271 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
	binary_predicate *bp = (pt.function)->bp;
	i6_schema *fn = BinaryPredicates__get_term_as_fn_of_other(bp, 1-pt.function->from_term);
	if (fn == NULL) internal_error("function of non-functional predicate");
	CompileSchemas__from_terms_in_val_context(fn, &(pt.function->fn_of), NULL);
	return;

}
#line 229 "inform7/imperative-module/Chapter 4/Compile Schemas.w"
;
	internal_error("Broken pcalc term");
}

#line 10 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
void CompileAtoms__code_to_perform(int task, pcalc_prop *atom) {
	switch (task) {
		case TEST_ATOM_TASK:
			LOGIF(PREDICATE_CALCULUS_WORKINGS, "Compiling condition: $o\n", atom); break;
		case NOW_ATOM_TRUE_TASK:
			LOGIF(PREDICATE_CALCULUS_WORKINGS, "Compiling 'now': $o\n", atom); break;
		case NOW_ATOM_FALSE_TASK:
			LOGIF(PREDICATE_CALCULUS_WORKINGS, "Compiling 'now' false: $o\n", atom); break;
		default: internal_error("unknown compile task");
	}
	
{
#line 30 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
	int uses_av = FALSE;
	for (int i=0; i<atom->arity; i++) {
		parse_node *operand = Terms__constant_underlying(&(atom->terms[i]));
		if (CompileAtoms__is_an_action_variable(operand)) uses_av = TRUE;
	}
	if ((uses_av) && (Frames__used_for_past_tense()) && (problem_count == 0)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_ActionVarsPastTense),
			"it is misleading to talk about the noun, the second noun or the person "
			"asked to do something in past tenses",
			"because in the past, those were different things and people, or may have "
			"been nothing at all. Writing 'if the noun has been unlocked' tends not to "
			"do what we might hope because the value of 'noun' changes every turn. "
			"So such conditions are not allowed, although to get around this we can "
			"instead write 'if we have unlocked the noun', which uses a special "
			"mechanism to remember everything which has happened to every object.");
		return;
	}

}
#line 20 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
;
	annotated_i6_schema asch = Calculus__Schemas__blank_asch();
	if (CompileAtoms__annotate_schema(&asch, atom, task)) {
		CompileSchemas__from_annotated_schema(&asch);
	} else {
		if (problem_count == 0) 
{
#line 50 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
	LOG("Failed on task: $o\n", atom);
	if (task == TEST_ATOM_TASK)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
			"this is not a condition I am able to test",
			"or at any rate not during play.");
	else
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_CantForceRelation),
			"this is not something I can make true with 'now'",
			"because it is too vague about the underlying cause which would "
			"need to be arranged.");

}
#line 25 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
;
	}
}

#line 64 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
int CompileAtoms__annotate_schema(annotated_i6_schema *asch, pcalc_prop *atom, int task) {
	asch->pt0 = atom->terms[0]; asch->pt1 = atom->terms[1];
	if (atom->element == PREDICATE_ATOM) {
		switch(atom->arity) {
			case 1: 
{
#line 78 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
	if ((atom->terms[0].constant) && (atom->terms[0].term_checked_as_kind == NULL))
		atom->terms[0].term_checked_as_kind = Specifications__to_kind(atom->terms[0].constant);
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "Unary predicate: $o, on: %u\n",
		atom, atom->terms[0].term_checked_as_kind);
	unary_predicate *tr = RETRIEVE_POINTER_unary_predicate(atom->predicate);
	UnaryPredicateFamilies__get_schema(task, tr, asch, atom->terms[0].term_checked_as_kind);
	if (asch->schema) return TRUE;
	return FALSE;

}
#line 68 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
;
			case 2: 
{
#line 90 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
	if ((atom->terms[0].constant) && (atom->terms[0].term_checked_as_kind == NULL))
		atom->terms[0].term_checked_as_kind = Specifications__to_kind(atom->terms[0].constant);
	if ((atom->terms[1].constant) && (atom->terms[1].term_checked_as_kind == NULL))
		atom->terms[1].term_checked_as_kind = Specifications__to_kind(atom->terms[1].constant);
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "Binary predicate: $o, on: %u, %u\n",
		atom, atom->terms[0].term_checked_as_kind, atom->terms[1].term_checked_as_kind);

	binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(atom->predicate);
	binary_predicate *bp_to_assert = NULL;
	
{
#line 109 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
	if ((task != TEST_ATOM_TASK) && (bp == R_equality)) {
		if (atom->terms[0].function) {
			bp_to_assert = atom->terms[0].function->bp;
			asch->pt0 = atom->terms[0].function->fn_of;
		} else if (atom->terms[1].function) {
			bp_to_assert = atom->terms[1].function->bp;
			asch->pt1 = atom->terms[1].function->fn_of;
		}
		if (bp_to_assert == R_equality)
			internal_error("contraction of predicate applied to equality");
	}
	if (bp_to_assert == NULL) bp_to_assert = bp;

}
#line 99 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
;
	asch->schema = BinaryPredicateFamilies__get_schema(task, bp_to_assert, asch);
	if (asch->schema) return TRUE;
	return FALSE;

}
#line 69 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
;
		}
	}
	return FALSE; 
}

#line 126 "inform7/imperative-module/Chapter 4/Compile Atoms.w"
int CompileAtoms__is_an_action_variable(parse_node *spec) {
	nonlocal_variable *nlv;
	if (spec == NULL) return FALSE;
	if (Lvalues__get_storage_form(spec) != NONLOCAL_VARIABLE_NT) return FALSE;
	nlv = Node__get_constant_nonlocal_variable(spec);
	if (nlv == Inter_noun_VAR) return TRUE;
	if (nlv == Inter_second_noun_VAR) return TRUE;
	if (nlv == Inter_actor_VAR) return TRUE;
	return FALSE;
}

#line 14 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_test_as_condition(parse_node *v, pcalc_prop *prop) {
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "Compiling as test: $D\n", prop);
	prop = Propositions__copy(prop);
	if (prop == NULL) {
		
		EmitCode__val_true();
	} else if (Deferrals__defer_test_of_proposition(v, prop) == FALSE) {
		if (v) Binding__substitute_var_0_in(prop, v);
		TRAVERSE_VARIABLE(atom);
		pcalc_prop *first_atom = prop, *last_atom = NULL;
		TRAVERSE_PROPOSITION(atom, prop) last_atom = atom;
		CompilePropositions__to_test_segment(prop, first_atom, last_atom);
	}
}

#line 33 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_test_segment(pcalc_prop *prop, pcalc_prop *from_atom,
	pcalc_prop *to_atom) {
	int active = FALSE, bl = 0;
	pcalc_prop *penult_atom = NULL;
	TRAVERSE_VARIABLE(atom);
	TRAVERSE_PROPOSITION(atom, prop) {
		if (atom == from_atom) active = TRUE;
		if (active) {
			if ((bl == 0) && (atom != from_atom) &&
				(Propositions__implied_conjunction_between(atom_prev, atom))) {
				EmitCode__inv(AND_BIP); EmitCode__down();
				CompilePropositions__to_test_segment(prop, from_atom, atom_prev);
				CompilePropositions__to_test_segment(prop, atom, to_atom);
				EmitCode__up();
				return;
			}
			if (atom->element == NEGATION_CLOSE_ATOM) bl--;
			if (atom->element == NEGATION_OPEN_ATOM) bl++;
		}
		if (atom == to_atom) { active = FALSE; penult_atom = atom_prev; }
	}

	if ((from_atom->element == NEGATION_OPEN_ATOM) &&
		(to_atom->element == NEGATION_CLOSE_ATOM)) {
		if (from_atom == penult_atom) {
			
			EmitCode__val_false();
		} else {
			EmitCode__inv(NOT_BIP);
			EmitCode__down();
				CompilePropositions__to_test_segment(prop, from_atom->next, penult_atom);
			EmitCode__up();
		}
		return;
	}

	active = FALSE;
	TRAVERSE_PROPOSITION(atom, prop) {
		if (atom == from_atom) active = TRUE;
		if (active) CompileAtoms__code_to_perform(TEST_ATOM_TASK, atom);
		if (atom == to_atom) active = FALSE;
	}
}

#line 87 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_test_if_variable_matches(parse_node *v, parse_node *desc) {
	if (desc == NULL) internal_error("VMD against null description");
	if (v == NULL) internal_error("VMD on null variable");
	if ((Lvalues__get_storage_form(v) != NONLOCAL_VARIABLE_NT) &&
		(Lvalues__get_storage_form(v) != LOCAL_VARIABLE_NT))
		internal_error("VMD on non-variable");
	LOG_INDENT;
	pcalc_prop *prop = SentencePropositions__from_spec(desc);
	kind *K = Specifications__to_kind(v);
	prop = Propositions__concatenate(
		KindPredicates__new_atom(K, Terms__new_variable(0)), prop);
	LOGIF(DESCRIPTION_COMPILATION, "[VMD: $P (%u) matches $D]\n", v, K, prop);
	if (TypecheckPropositions__type_check(prop,
		TypecheckPropositions__tc_no_problem_reporting()) == NEVER_MATCH) {
		EmitCode__val_false();
	} else {
		CompilePropositions__to_test_as_condition(v, prop);
	}
	LOG_OUTDENT;
}

#line 119 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_make_true(pcalc_prop *prop) {
	LOGIF(PREDICATE_CALCULUS_WORKINGS, "Compiling as 'now': $D\n", prop);
	
{
#line 144 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
	TRAVERSE_VARIABLE(atom);
	TRAVERSE_PROPOSITION(atom, prop) {
		if (atom->element == QUANTIFIER_ATOM) {
			if (Atoms__is_existence_quantifier(atom)) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(PM_CantForceExistence),
					"this is not explicit enough",
					"and should set out definite relationships between specific things, "
					"like 'now the cat is in the bag', not something more elusive like "
					"'now the cat is carried by a woman.' (Which woman? That's the trouble.)");
				return;
			}
			if (Atoms__is_now_assertable_quantifier(atom) == FALSE) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(PM_CantForceGeneralised),
					"this can't be made true with 'now'",
					"because it is too vague about what it applies to. It's fine to say "
					"'now all the doors are open' or 'now none of the doors is open', "
					"because that clearly tells me which doors are affected; but if you "
					"write 'now six of the doors are open' or 'now almost all the doors "
					"are open', what am I to do?");
				return;
			}
		}
		if (CreationPredicates__is_calling_up_atom(atom)) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_CantForceCalling),
				"a 'now' is not allowed to call names",
				"and it wouldn't really make sense to do so anyway. 'if a person (called "
				"the victim) is in the Trap Room' makes sense, because it gives a name - "
				"'victim' - to someone whose identity we don't know. But 'now a person "
				"(called the victim) is in the Trap Room' won't be allowed, because 'now' "
				"can only talk about people or things whose identities we do know.");
			return;
		}
	}

}
#line 121 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
;
	if (Deferrals__defer_now_proposition(prop) == FALSE) {
		int parity = TRUE;
		TRAVERSE_VARIABLE(atom);
		TRAVERSE_PROPOSITION(atom, prop) {
			switch (atom->element) {
				case NEGATION_OPEN_ATOM: case NEGATION_CLOSE_ATOM:
					parity = (parity)?FALSE:TRUE;
					break;
				default:
					CompileAtoms__code_to_perform(
						(parity)?NOW_ATOM_TRUE_TASK:NOW_ATOM_FALSE_TASK, atom);
					break;
			}
		}
	}
}

#line 190 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_make_true_about(pcalc_prop *prop, parse_node *t) {
	Binding__substitute_var_0_in(prop, t);
	TypecheckPropositions__type_check(prop,
		TypecheckPropositions__tc_no_problem_reporting());
	int save_cck = suppress_C14CantChangeKind;
	suppress_C14CantChangeKind = TRUE;
	CompilePropositions__to_make_true(prop);
	suppress_C14CantChangeKind = save_cck;
}

#line 210 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_number_of_matches(parse_node *desc) {
	pcalc_prop *prop = Node__get_proposition(desc);
	if (Propositions__length(prop) == 1) {
		kind *K = Propositions__describes_kind(prop);
		int N = ListLiterals__extent_of_instance_list(K);
		if (N >= 0) {
			EmitCode__val_number((inter_ti) N);
			return;
		}
	}
	if (Deferrals__defer_number_of_matches(desc)) return;
	internal_error("no way to compile this without deferral");
}

#line 224 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_list_of_matches(parse_node *desc, kind *K) {
	pcalc_prop *prop = Node__get_proposition(desc);
	if (Propositions__length(prop) == 1) {
		kind *K = Propositions__describes_kind(prop);
		inter_name *iname = ListLiterals__get_instance_list(K);
		if (iname) {
			EmitCode__val_iname(K_value, iname);
			return;
		}
	}
	if (Deferrals__defer_list_of_matches(desc, K)) return;
	internal_error("no way to compile this without deferral");
}

#line 238 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_random_match(parse_node *desc) {
	pcalc_prop *prop = Node__get_proposition(desc);
	if (Propositions__length(prop) == 1) {
		kind *K = Propositions__describes_kind(prop);
		if (Kinds__Behaviour__is_an_enumeration(K)) {
			EmitCode__inv(INDIRECT0_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					RTKindConstructors__random_value_fn_iname(K));
			EmitCode__up();
			return;
		}
		if (LiteralPatterns__finite_extent(K) > 0) {
			EmitCode__inv(INDIRECT0_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					RTKindConstructors__random_value_fn_iname(K));
			EmitCode__up();
			return;
		}
	}
	if (Deferrals__defer_random_match(desc)) return;
	internal_error("no way to compile this without deferral");
}

#line 263 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_total_of_matches(property *prn, parse_node *desc) {
	if (Deferrals__defer_total_of_matches(prn, desc)) return;
	internal_error("no way to compile this without deferral");
}

#line 268 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_extremal_match(parse_node *desc, property *prn, int sign) {
	if (Deferrals__defer_extremal_match(desc, prn, sign)) return;
	internal_error("no way to compile this without deferral");
}

#line 273 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__to_test_if_matches(parse_node *in, parse_node *desc) {
	if (Deferrals__defer_if_matches(in, desc)) return;
	internal_error("no way to compile this without deferral");
}

#line 286 "inform7/imperative-module/Chapter 4/Compile Propositions.w"
void CompilePropositions__verify_descriptive(pcalc_prop *prop, char *billing,
	parse_node *constructor) {
	if (constructor == NULL) internal_error("description with null constructor");

	
	wording EW = Node__get_text(constructor);
	if ((Wordings__empty(EW)) && (constructor->down))
		EW = Node__get_text(constructor->down);

	if (Binding__is_well_formed(prop, NULL) == FALSE)
		internal_error("malformed proposition in description verification");

	int N = Binding__number_free(prop);

	if (N == 1)
		TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_problem_reporting(EW,
			"involve a range of objects matching a description"));

	if (N > 1) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_text(2, billing);
		Problems__quote_wording(3, EW);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
		Problems__issue_problem_segment(
			"In %1, you are asking for %2, but this should range over a simpler "
			"description than '%3', please - it should not include any determiners such "
			"as 'at least three', 'all' or 'most'. (The range is always taken to be all "
			"of the things matching the description.)");
		Problems__issue_problem_end();
		return;
	}

	if (N < 1) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_text(2, billing);
		Problems__quote_wording(3, EW);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
		Problems__issue_problem_segment(
			"In %1, you are asking for %2, but '%3' looks as if it ranges over only a "
			"single specific object, not a whole collection of objects.");
		Problems__issue_problem_end();
	}
}

#line 12 "inform7/imperative-module/Chapter 4/Compile Loops.w"
void CompileLoops__through_matches(parse_node *spec, local_variable *v1) {
	kind *DK = Specifications__to_kind(spec);
	if (Kinds__get_construct(DK) != CON_description)
		internal_error("repeat through non-description");
	kind *K = Kinds__unary_construction_material(DK);
	CodeBlocks__set_scope_to_block_about_to_open(v1);
	local_variable *v2 = LocalVariables__new_let_value(EMPTY_WORDING, K);
	CodeBlocks__set_scope_to_block_about_to_open(v2);

	if (Kinds__Behaviour__is_object(K)) {
		
{
#line 69 "inform7/imperative-module/Chapter 4/Compile Loops.w"
	inter_symbol *val_var_s = LocalVariables__declare(v1);
	inter_symbol *aux_var_s = LocalVariables__declare(v2);

	if (Deferrals__spec_is_variable_of_kind_description(spec) == FALSE) {
		pcalc_prop *domain_prop = SentencePropositions__from_spec(spec);
		if (CreationPredicates__contains_callings(domain_prop))
			
{
#line 154 "inform7/imperative-module/Chapter 4/Compile Loops.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_CalledInRepeat),
		"this tries to use '(called ...)' to give names to values "
		"arising in the course of working out what to repeat through",
		"but this is not allowed. (Sorry: it's too hard to get right.)");

}
#line 75 "inform7/imperative-module/Chapter 4/Compile Loops.w"
;
	}

	EmitCode__inv(FOR_BIP);
	EmitCode__down();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, val_var_s);
				CompileLoops__iterate(spec, NULL);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, aux_var_s);
				CompileLoops__iterate(spec, v1);
			EmitCode__up();
		EmitCode__up();

		EmitCode__val_symbol(K_value, val_var_s);

		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, val_var_s);
				EmitCode__val_symbol(K_value, aux_var_s);
			EmitCode__up();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, aux_var_s);
				CompileLoops__iterate(spec, v2);
			EmitCode__up();
		EmitCode__up();

		EmitCode__code();
		EmitCode__down();

}
#line 22 "inform7/imperative-module/Chapter 4/Compile Loops.w"

	} else {
		i6_schema loop_schema;
		if (CompileLoops__schema(&loop_schema, K)) 
{
#line 126 "inform7/imperative-module/Chapter 4/Compile Loops.w"
	CompileSchemas__from_local_variables_in_void_context(&loop_schema, v1, v2);
	if (Lvalues__is_lvalue(spec) == FALSE) {
		if (Specifications__is_kind_like(spec) == FALSE) {
			pcalc_prop *prop = Specifications__to_proposition(spec);
			if (prop) {
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					CompilePropositions__to_test_as_condition(
						Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, v1), prop);
					EmitCode__code();
					EmitCode__down();
			}
		}
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(INDIRECT2_BIP);
			EmitCode__down();
				CompileValues__to_code_val(spec);
				EmitCode__val_number((inter_ti) CONDITION_DUSAGE);
				CompileValues__to_code_val(
					Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, v1));
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
	}

}
#line 25 "inform7/imperative-module/Chapter 4/Compile Loops.w"

		else 
{
#line 160 "inform7/imperative-module/Chapter 4/Compile Loops.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind(2, K);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadRepeatDomain));
	Problems__issue_problem_segment(
		"In %1, you seem to want to repeat through all possible values which have "
		"the kind '%2', and there are just too many of those. "
		"For instance, you can 'repeat with D running through doors' because "
		"there are only a small number of doors, but you can't 'repeat with N "
		"running through numbers' because numbers are without end.");
	Problems__issue_problem_end();

}
#line 26 "inform7/imperative-module/Chapter 4/Compile Loops.w"
;
	}
}

#line 177 "inform7/imperative-module/Chapter 4/Compile Loops.w"
void CompileLoops__iterate(parse_node *spec, local_variable *fromv) {
	if (Deferrals__spec_is_variable_of_kind_description(spec)) {
		EmitCode__inv(INDIRECT2_BIP);
		EmitCode__down();
			CompileValues__to_code_val(spec);
			EmitCode__val_number((inter_ti) LOOP_DOMAIN_DUSAGE);
			if (fromv) {
				inter_symbol *fromv_s = LocalVariables__declare(fromv);
				EmitCode__val_symbol(K_value, fromv_s);
			} else {
				EmitCode__val_number(0);
			}
		EmitCode__up();
	} else {
		pcalc_prop *prop = SentencePropositions__from_spec(spec);
		pcalc_prop_deferral *pdef = Deferrals__defer_loop_domain(prop);
		int arity = Cinders__count(prop, pdef) + 1;
		switch (arity) {
			case 0: EmitCode__inv(INDIRECT0_BIP); break;
			case 1: EmitCode__inv(INDIRECT1_BIP); break;
			case 2: EmitCode__inv(INDIRECT2_BIP); break;
			case 3: EmitCode__inv(INDIRECT3_BIP); break;
			case 4: EmitCode__inv(INDIRECT4_BIP); break;
			default: internal_error("indirect function call with too many arguments");
		}
		EmitCode__down();
			EmitCode__val_iname(K_value, pdef->ppd_iname);
			Cinders__compile_cindered_values(prop, pdef);
			if (fromv) {
				inter_symbol *fromv_s = LocalVariables__declare(fromv);
				EmitCode__val_symbol(K_value, fromv_s);
			} else {
				EmitCode__val_number(0);
			}
		EmitCode__up();
	}
}

#line 228 "inform7/imperative-module/Chapter 4/Compile Loops.w"
int CompileLoops__schema(i6_schema *sch, kind *K) {
	if (K == NULL) return FALSE;
	if (Kinds__Behaviour__is_subkind_of_object(K)) {
		if (InstanceCounting__optimise_loop(sch, K) == FALSE)
			Calculus__Schemas__modify(sch, "objectloop (*1 ofclass %n)",
				RTKindDeclarations__iname(K));
		return TRUE;
	}
	if (Kinds__eq(K, K_object)) {
		Calculus__Schemas__modify(sch, "objectloop (*1 ofclass Object)");
		return TRUE;
	}
	if (Kinds__Behaviour__is_an_enumeration(K)) {
		if (RTKindConstructors__is_nonstandard_enumeration(K)) {
			inter_name *lname = RTKindConstructors__instances_array_iname(K);
			Calculus__Schemas__modify(sch,
				"for (*2=1, *1=%n-->*2: *2<=%d: *2++, *1=%n-->*2)",
					lname, RTKindConstructors__enumeration_size(K), lname);
		} else {
			Calculus__Schemas__modify(sch,
				"for (*1=1: *1<=%d: *1++)", RTKindConstructors__enumeration_size(K));
		}
		return TRUE;
	}
	text_stream *p = K->construct->loop_domain_schema;
	if (p) {
		Calculus__Schemas__modify(sch, "%S", p);
		return TRUE;
	}
	int N = LiteralPatterns__finite_extent(K);
	if (N > 0) {
		Calculus__Schemas__modify(sch, "for (*1=0: *1<%d: *1++)", N);
		return TRUE;
	}
	return FALSE;
}

#line 277 "inform7/imperative-module/Chapter 4/Compile Loops.w"
void CompileLoops__through_list(parse_node *spec, local_variable *val_var) {
	local_variable *index_var = LocalVariables__new_let_value(EMPTY_WORDING, K_number);
	local_variable *copy_var = LocalVariables__new_let_value(EMPTY_WORDING, K_number);
	kind *K = Specifications__to_kind(spec);
	kind *CK = Kinds__unary_construction_material(K);

	int pointery = FALSE;
	if (Kinds__Behaviour__uses_block_values(CK)) {
		pointery = TRUE;
		LocalVariableSlates__free_at_end_of_scope(val_var);
	}

	CodeBlocks__set_scope_to_block_about_to_open(val_var);
	LocalVariables__set_kind(val_var, CK);
	CodeBlocks__set_scope_to_block_about_to_open(index_var);

	inter_symbol *val_var_s = LocalVariables__declare(val_var);
	inter_symbol *index_var_s = LocalVariables__declare(index_var);
	inter_symbol *copy_var_s = LocalVariables__declare(copy_var);

	EmitCode__inv(FOR_BIP);
	EmitCode__down();
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, copy_var_s);
				CompileValues__to_code_val(spec);
			EmitCode__up();
			EmitCode__inv(SEQUENTIAL_BIP);
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, index_var_s);
					EmitCode__val_number(1);
				EmitCode__up();
				if (pointery) {
					EmitCode__inv(SEQUENTIAL_BIP);
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, val_var_s);
							EmitCode__call(Hierarchy__find(CREATEPV_HL));
							EmitCode__down();
								RTKindIDs__emit_strong_ID_as_val(CK);
							EmitCode__up();
						EmitCode__up();
						EmitCode__call(Hierarchy__find(COPYPVIFEXISTS_HL));
						EmitCode__down();
							EmitCode__val_symbol(K_value, val_var_s);
							EmitCode__call(Hierarchy__find(LIST_OF_TY_GETITEM_HL));
							EmitCode__down();
								EmitCode__val_symbol(K_value, copy_var_s);
								EmitCode__val_symbol(K_value, index_var_s);
								EmitCode__val_true();
							EmitCode__up();
						EmitCode__up();
					EmitCode__up();
				} else {
					EmitCode__inv(STORE_BIP);
					EmitCode__down();
						EmitCode__ref_symbol(K_value, val_var_s);
						EmitCode__call(Hierarchy__find(LIST_OF_TY_GETITEM_HL));
						EmitCode__down();
							EmitCode__val_symbol(K_value, copy_var_s);
							EmitCode__val_symbol(K_value, index_var_s);
							EmitCode__val_true();
						EmitCode__up();
					EmitCode__up();
				}
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(LE_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, index_var_s);
			EmitCode__call(Hierarchy__find(LIST_OF_TY_GETLENGTH_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, copy_var_s);
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, index_var_s);
			EmitCode__up();
			if (pointery) {
				EmitCode__call(Hierarchy__find(COPYPVIFEXISTS_HL));
				EmitCode__down();
					EmitCode__val_symbol(K_value, val_var_s);
					EmitCode__call(Hierarchy__find(LIST_OF_TY_GETITEM_HL));
					EmitCode__down();
						EmitCode__val_symbol(K_value, copy_var_s);
						EmitCode__val_symbol(K_value, index_var_s);
						EmitCode__val_true();
					EmitCode__up();
				EmitCode__up();
			} else {
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, val_var_s);
					EmitCode__call(Hierarchy__find(LIST_OF_TY_GETITEM_HL));
					EmitCode__down();
						EmitCode__val_symbol(K_value, copy_var_s);
						EmitCode__val_symbol(K_value, index_var_s);
						EmitCode__val_true();
					EmitCode__up();
				EmitCode__up();
			}
		EmitCode__up();

		EmitCode__code();
			EmitCode__down();
}

#line 42 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
pcalc_prop_deferral *Deferrals__new(pcalc_prop *prop, int reason) {
	pcalc_prop_deferral *pdef = CREATE(pcalc_prop_deferral);
	pdef->proposition_to_defer = prop;
	pdef->reason = reason;
	pdef->deferred_from = current_sentence;
	pdef->rtp_iname = NULL;
	pdef->ppd_iname = Enclosures__new_iname(PROPOSITIONS_HAP, PROPOSITION_HL);
	text_stream *desc = Str__new();
	WRITE_TO(desc, "deferred proposition (reason %d) for ", reason);
	Propositions__write(desc, prop);
	Sequence__queue(&DeferredPropositions__compilation_agent,
		STORE_POINTER_pcalc_prop_deferral(pdef), desc);
	return pdef;
}

#line 62 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
pcalc_prop *cache_loop_proposition = NULL;
pcalc_prop_deferral *cache_loop_pdef = NULL;

#line 65 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
pcalc_prop_deferral *Deferrals__defer_loop_domain(pcalc_prop *prop) {
	pcalc_prop_deferral *pdef;
	if (prop == cache_loop_proposition) return cache_loop_pdef;
	pdef = Deferrals__new(prop, LOOP_DOMAIN_DEFER);
	cache_loop_proposition = prop;
	cache_loop_pdef = pdef;
	return pdef;
}

#line 85 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__defer_test_of_proposition(parse_node *substitution, pcalc_prop *prop) {
	if (Propositions__contains_quantifier(prop)) {
		pcalc_prop_deferral *pdef;
		CompileConditions__begin();
		int go_up = FALSE;
		
{
#line 114 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
	if (Propositions__is_a_group(prop, NEGATION_OPEN_ATOM)) {
		prop = Propositions__remove_topmost_group(prop);
		EmitCode__inv(NOT_BIP);
		EmitCode__down();
		go_up = TRUE;
	}

}
#line 90 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
;
		int NC = Deferrals__count_callings_in_condition(prop);
		if (NC > 0) {
			EmitCode__inv(AND_BIP);
			EmitCode__down();
		}
		pdef = Deferrals__new(prop, CONDITION_DEFER);
		
{
#line 143 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
	EmitCode__call(pdef->ppd_iname);
	EmitCode__down();
		Cinders__compile_cindered_values(prop, pdef);
		if (substitution) CompileValues__to_code_val(substitution);
	EmitCode__up();

}
#line 97 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
;
		if (NC > 0) {
			Deferrals__prepare_to_retrieve_callings_in_test_context(prop);
			Deferrals__retrieve_callings_in_test_context(prop, NC);
		}
		if (NC > 0) EmitCode__up();
		if (go_up) EmitCode__up();
		CompileConditions__end();
		return TRUE;
	}
	return FALSE;
}

#line 184 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__count_callings_in_condition(pcalc_prop *prop) {
	int calling_count = 0;
	TRAVERSE_VARIABLE(atom);
	TRAVERSE_PROPOSITION(atom, prop)
		if (CreationPredicates__is_calling_up_atom(atom))
			calling_count++;
	return calling_count;
}

#line 210 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
void Deferrals__prepare_to_retrieve_callings_in_test_context(pcalc_prop *prop) {
	Deferrals__prepare_to_retrieve_callings(prop, TRUE);
}
void Deferrals__prepare_to_retrieve_callings_in_other_context(pcalc_prop *prop) {
	Deferrals__prepare_to_retrieve_callings(prop, FALSE);
}
void Deferrals__prepare_to_retrieve_callings(pcalc_prop *prop, int as_test) {
	inter_name *stash = LocalParking__callings();
	if (CreationPredicates__contains_callings(prop)) {
		if (as_test) {
			EmitCode__inv(SEQUENTIAL_BIP); 
			EmitCode__down();
		} else {
			EmitCode__inv(SEQUENTIAL_BIP); 
			EmitCode__down();
				EmitCode__inv(STORE_BIP); 
				EmitCode__down();
					EmitCode__reference();
					EmitCode__down();
						EmitCode__inv(LOOKUP_BIP);
						EmitCode__down();
							EmitCode__val_iname(K_value, stash);
							EmitCode__val_number(26);
						EmitCode__up();
					EmitCode__up();
		}
	}
}

#line 242 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
void Deferrals__retrieve_callings_in_test_context(pcalc_prop *prop, int NC) {
	if (NC > 0) Deferrals__retrieve_callings_inner(prop, NC, TRUE);
}
void Deferrals__retrieve_callings_in_other_context(pcalc_prop *prop) {
	int NC = Deferrals__count_callings_in_condition(prop);
	if (NC > 0) Deferrals__retrieve_callings_inner(prop, NC, FALSE);
}

#line 250 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
void Deferrals__retrieve_callings_inner(pcalc_prop *prop, int NC, int as_test) {
	if (as_test == FALSE) {
		EmitCode__up(); 
		EmitCode__inv(SEQUENTIAL_BIP); 
		EmitCode__down();
	}
	inter_name *stash = LocalParking__callings();
	int calling_count = 0, downs = 0;
	TRAVERSE_VARIABLE(atom);
	TRAVERSE_PROPOSITION(atom, prop)
		if (CreationPredicates__is_calling_up_atom(atom))
			
{
#line 278 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
	wording W = CreationPredicates__get_calling_name(atom);
	local_variable *local =
		LocalVariables__ensure_calling(W, CreationPredicates__what_kind_of_calling(atom));
	calling_count++;
	if (calling_count < NC) {
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
		downs++;
	}
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		inter_symbol *local_s = LocalVariables__declare(local);
		EmitCode__ref_symbol(K_value, local_s);
		EmitCode__inv(LOOKUP_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, stash);
			EmitCode__val_number((inter_ti) (calling_count - 1));
		EmitCode__up();
	EmitCode__up();
	if (as_test) CompileConditions__add_calling(local);

}
#line 261 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
;
	while (downs > 0) { EmitCode__up(); downs--; }
	if (as_test) {
		EmitCode__val_true();
		EmitCode__up(); 
	} else {
		EmitCode__inv(LOOKUP_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, stash);
			EmitCode__val_number(26);
		EmitCode__up();
		EmitCode__up(); 
		EmitCode__up(); 
	}
}

#line 305 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
inter_name *Deferrals__function_to_test_description(parse_node *spec) {
	pcalc_prop *prop = Specifications__to_proposition(spec);
	if (CreationPredicates__contains_callings(prop)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_CantCallDeferredDescs),
			"'called' can't be used when testing a description",
			"since it would make a name for something which existed only so temporarily "
			"that it couldn't be used anywhere else.");
		return NULL;
	} else {
		pcalc_prop_deferral *pdef = Deferrals__new(prop, CONDITION_DEFER);
		return pdef->ppd_iname;
	}
}

#line 325 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__defer_now_proposition(pcalc_prop *prop) {
	if (Propositions__contains_quantifier(prop)) {
		pcalc_prop_deferral *pdef = Deferrals__new(prop, NOW_ASSERTION_DEFER);
		EmitCode__call(pdef->ppd_iname);
		EmitCode__down();
		Cinders__compile_cindered_values(prop, pdef);
		EmitCode__up();
		return TRUE;
	}
	return FALSE;
}

#line 347 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
void Deferrals__call_deferred_fn(pcalc_prop *prop,
	int reason, general_pointer data, kind *K) {
	pcalc_prop_deferral *pdef = Deferrals__new(prop, reason);
	pdef->defn_ref = data;
	Deferrals__prepare_to_retrieve_callings_in_other_context(prop);
	int arity = Cinders__count(prop, pdef);
	if (K) arity = arity + 2;
	switch (arity) {
		case 0: EmitCode__inv(INDIRECT0_BIP); break;
		case 1: EmitCode__inv(INDIRECT1_BIP); break;
		case 2: EmitCode__inv(INDIRECT2_BIP); break;
		case 3: EmitCode__inv(INDIRECT3_BIP); break;
		case 4: EmitCode__inv(INDIRECT4_BIP); break;
		default: internal_error("indirect function call with too many arguments");
	}
	EmitCode__down();
	EmitCode__val_iname(K_value, pdef->ppd_iname);
	Cinders__compile_cindered_values(prop, pdef);
	if (K) {
		Frames__emit_new_local_value(K);
		RTKindIDs__emit_strong_ID_as_val(Kinds__unary_construction_material(K));
	}
	EmitCode__up();
	Deferrals__retrieve_callings_in_other_context(prop);
}

#line 400 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
void Deferrals__compile_multiple_use_proposition(value_holster *VH,
	parse_node *spec, kind *K) {

	int negate = FALSE;
	quantifier *q = Descriptions__get_quantifier(spec);
	if (q == not_exists_quantifier) negate = TRUE;
	else if ((q) && (q != for_all_quantifier)) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_spec(2, spec);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(BelievedImpossible));
		Problems__issue_problem_segment(
			"In %1 you wrote the description '%2' in the context of a value, "
			"but descriptions used that way are not allowed to talk about "
			"quantities. For example, it's okay to write 'an even number' "
			"as a description value, but not 'three numbers' or 'most numbers'.");
		Problems__issue_problem_end();
	}
	pcalc_prop *prop = SentencePropositions__from_spec(spec);
	if (negate) {
		prop = Propositions__concatenate(Atoms__new(NEGATION_OPEN_ATOM), prop);
		prop = Propositions__concatenate(prop, Atoms__new(NEGATION_CLOSE_ATOM));
	}
	prop = Propositions__concatenate(
		KindPredicates__new_atom(K, Terms__new_variable(0)), prop);
	if (TypecheckPropositions__type_check(prop,
		TypecheckPropositions__tc_no_problem_reporting()) == NEVER_MATCH) return;
	parse_node *example = NULL;
	if (Binding__detect_locals(prop, &example) > 0) {
		LOG("Offending proposition: $D\n", prop);
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(example));
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_LocalInDescription));
		Problems__issue_problem_segment(
			"You wrote %1, but descriptions used as values are not allowed to "
			"contain references to temporary values (defined by 'let', or by loops, "
			"or existing only in certain rulebooks or actions, say) - unfortunately "
			"'%2' is just such a temporary value. The problem is that it may well "
			"not exist any more when the description needs to be used, in another "
			"time and another place.");
		Problems__issue_problem_end();
	} else {
		pcalc_prop_deferral *pdef = Deferrals__new(prop, MULTIPURPOSE_DEFER);
		EmitCode__val_iname(K_value, pdef->ppd_iname);
	}
}

#line 474 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__defer_number_of_matches(parse_node *spec) {
	if (Deferrals__spec_is_variable_of_kind_description(spec)) {
		EmitCode__inv(INDIRECT1_BIP);
		EmitCode__down();
			CompileValues__to_code_val(spec);
			EmitCode__val_number((inter_ti) NUMBER_OF_DUSAGE);
		EmitCode__up();
	} else {
		pcalc_prop *prop = SentencePropositions__from_spec(spec);
		CompilePropositions__verify_descriptive(prop,
			"a number of things matching a description", spec);
		Deferrals__call_deferred_fn(prop, NUMBER_OF_DEFER, NULL_GENERAL_POINTER, NULL);
	}
	return TRUE;
}

#line 493 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__spec_is_variable_of_kind_description(parse_node *spec) {
	if ((Lvalues__is_lvalue(spec)) &&
		(Kinds__get_construct(Specifications__to_kind(spec)) == CON_description))
		return TRUE;
	return FALSE;
}

#line 503 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__defer_list_of_matches(parse_node *spec, kind *K) {
	if (Deferrals__spec_is_variable_of_kind_description(spec)) {
		EmitCode__call(Hierarchy__find(LIST_OF_TY_DESC_HL));
		EmitCode__down();
			Frames__emit_new_local_value(K);
			CompileValues__to_code_val(spec);
			RTKindIDs__emit_strong_ID_as_val(Kinds__unary_construction_material(K));
		EmitCode__up();
	} else {
		pcalc_prop *prop = SentencePropositions__from_spec(spec);
		CompilePropositions__verify_descriptive(prop,
			"a list of things matching a description", spec);
		Deferrals__call_deferred_fn(prop, LIST_OF_DEFER, NULL_GENERAL_POINTER, K);
	}
	return TRUE;
}

#line 523 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__defer_random_match(parse_node *spec) {
	if (Deferrals__spec_is_variable_of_kind_description(spec)) {
		EmitCode__inv(INDIRECT1_BIP);
		EmitCode__down();
			CompileValues__to_code_val(spec);
			EmitCode__val_number((inter_ti) RANDOM_OF_DUSAGE);
		EmitCode__up();
	} else {
		pcalc_prop *prop = SentencePropositions__from_spec(spec);
		CompilePropositions__verify_descriptive(prop,
			"a random thing matching a description", spec);
		kind *K = Propositions__describes_kind(prop);
		if ((K) && (Deferrals__has_finite_domain(K) == FALSE))
			
{
#line 543 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_RandomImpossible),
		"this asks to find a random choice from a range which is too large or "
		"impractical",
		"so can't be done. For instance, 'a random person' is fine - it's clear "
		"exactly who all the people are, and the supply is limited - but not 'a "
		"random text'.");
	return TRUE;

}
#line 536 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
;
		Deferrals__call_deferred_fn(prop, RANDOM_OF_DEFER, NULL_GENERAL_POINTER, NULL);
	}
	return TRUE;
}

#line 557 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__has_finite_domain(kind *K) {
	if (K == NULL) return FALSE;
	if (Kinds__Behaviour__is_object(K)) return TRUE;
	if (Kinds__Behaviour__is_an_enumeration(K)) return TRUE;
	if (LiteralPatterns__finite_extent(K) > 0) return TRUE;
	if (Str__len(K->construct->loop_domain_schema) > 0) return TRUE;
	return FALSE;
}

#line 569 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__defer_total_of_matches(property *prn, parse_node *spec) {
	if (prn == NULL) internal_error("total of on non-property");
	kind *K = ValueProperties__kind(prn);
	int reason, usage;
	if (Kinds__FloatingPoint__uses_floating_point(K)) {
		reason = TOTAL_REAL_DEFER;
		usage = TOTAL_REAL_DUSAGE;
	} else {
		reason = TOTAL_DEFER;
		usage = TOTAL_DUSAGE;
	}
	if (Deferrals__spec_is_variable_of_kind_description(spec)) {
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value,
					Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				EmitCode__val_iname(K_value, RTProperties__iname(prn));
			EmitCode__up();
			EmitCode__inv(INDIRECT1_BIP);
			EmitCode__down();
				CompileValues__to_code_val(spec);
				EmitCode__val_number((inter_ti) usage);
			EmitCode__up();
		EmitCode__up();
	} else {
		pcalc_prop *prop = SentencePropositions__from_spec(spec);
		CompilePropositions__verify_descriptive(prop,
			"a total property value for things matching a description", spec);
		Deferrals__call_deferred_fn(prop, reason, STORE_POINTER_property(prn), NULL);
	}
	return TRUE;
}

#line 610 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__defer_extremal_match(parse_node *spec,
	property *prn, int sign) {
	if (prn == NULL) internal_error("extremal of on non-property");
	if (Deferrals__spec_is_variable_of_kind_description(spec)) {
		EmitCode__inv(SEQUENTIAL_BIP);
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_iname(K_value,
					Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				EmitCode__val_iname(K_value, RTProperties__iname(prn));
			EmitCode__up();
			EmitCode__inv(SEQUENTIAL_BIP);
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_iname(K_value,
						Hierarchy__find(PROPERTY_LOOP_SIGN_HL));
					EmitCode__val_number((inter_ti) sign);
				EmitCode__up();
				EmitCode__inv(INDIRECT1_BIP);
				EmitCode__down();
					CompileValues__to_code_val(spec);
					EmitCode__val_number((inter_ti) EXTREMAL_DUSAGE);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		measurement_definition *mdef_found = Measurements__retrieve(prn, sign);
		if (mdef_found) {
			pcalc_prop *prop = SentencePropositions__from_spec(spec);
			CompilePropositions__verify_descriptive(prop,
				"an extreme case of something matching a description", spec);
			Deferrals__call_deferred_fn(prop, EXTREMAL_DEFER,
				STORE_POINTER_measurement_definition(mdef_found), NULL);
		}
	}
	return TRUE;
}

#line 654 "inform7/imperative-module/Chapter 4/Deciding to Defer.w"
int Deferrals__defer_if_matches(parse_node *in, parse_node *spec) {
	if (Deferrals__spec_is_variable_of_kind_description(spec)) {
		EmitCode__inv(INDIRECT2_BIP);
		EmitCode__down();
			CompileValues__to_code_val(spec);
			EmitCode__val_number((inter_ti) CONDITION_DUSAGE);
			CompileValues__to_code_val(in);
		EmitCode__up();
	} else {
		CompilePropositions__to_test_as_condition(
			in, SentencePropositions__from_spec(spec));
	}
	return TRUE;
}

#line 28 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
int Cinders__needs_to_be_cindered(parse_node *spec) {
	if (Node__is(spec, CONSTANT_NT)) return FALSE;
	if (Lvalues__is_global_variable(spec)) return FALSE;
	return TRUE;
}

#line 39 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
pcalc_prop_deferral *current_pdef = NULL; 

#line 48 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
int Cinders__count(pcalc_prop *prop, pcalc_prop_deferral *pdef) {
	int N = 0;
	TRAVERSE_VARIABLE(atom);
	TRAVERSE_PROPOSITION(atom, prop)
		for (int i=0; i<atom->arity; i++)
			N = Cinders__count_in_term(&(atom->terms[i]), N);
	return N;
}

#line 57 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
int Cinders__count_in_term(pcalc_term *pt, int N) {
	if (pt->function) return Cinders__count_in_term(&(pt->function->fn_of), N);
	if (pt->constant)
		if (Cinders__needs_to_be_cindered(pt->constant))
			N++;
	return N;
}

#line 69 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
int Cinders__compile_cindered_values(pcalc_prop *prop, pcalc_prop_deferral *pdef) {
	pcalc_prop_deferral *save_current_pdef = current_pdef;
	current_pdef = pdef;
	int N = 0, overflowed = FALSE;
	TRAVERSE_VARIABLE(atom);
	TRAVERSE_PROPOSITION(atom, prop)
		for (int i=0; i<atom->arity; i++)
			N = Cinders__compile_cindered_value_in_term(&(atom->terms[i]), N, &overflowed);
	current_pdef = save_current_pdef;
	if (overflowed) {
		current_sentence = pdef->deferred_from;
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_CinderOverflow),
			"this complicated condition makes use of too many temporary values",
			"and will have to be simplified.");
	}
	return N;
}

#line 88 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
int Cinders__compile_cindered_value_in_term(pcalc_term *pt, int N, int *overflowed) {
	if (pt->function)
		return Cinders__compile_cindered_value_in_term(&(pt->function->fn_of), N, overflowed);
	if (pt->constant) {
		if (Cinders__needs_to_be_cindered(pt->constant)) {
			if (N >= MAX_CINDERS_PER_DEFERRAL) {
				*overflowed = TRUE;
			} else {
				pt->cinder = N++;
				CompileValues__to_code_val(pt->constant);
				current_pdef->cinder_kinds[pt->cinder] = Specifications__to_kind(pt->constant);
			}
		} else {
			pt->cinder = -1;
		}
	}
	return N;
}

#line 111 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
void Cinders__declare(pcalc_prop *prop, pcalc_prop_deferral *pdef) {
	pcalc_prop_deferral *save_current_pdef = current_pdef;
	current_pdef = pdef;
	int N = 0;
	TRAVERSE_VARIABLE(atom);
	TRAVERSE_PROPOSITION(atom, prop)
		for (int i=0; i<atom->arity; i++)
			N = Cinders__cind_declare_in_term(N, &(atom->terms[i]));
	current_pdef = save_current_pdef;
}

#line 122 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
int Cinders__cind_declare_in_term(int N, pcalc_term *pt) {
	if (pt->function)
		return Cinders__cind_declare_in_term(N, &(pt->function->fn_of));
	if ((pt->constant) && (pt->cinder >= 0)) {
		TEMPORARY_TEXT(cinder_name)
		WRITE_TO(cinder_name, "const_%d", N++);
		LocalVariables__new_other_as_symbol(cinder_name);
		DISCARD_TEXT(cinder_name)
	}
	return N;
}

#line 138 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
local_variable *Cinders__find_cinder_var(int v) {
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "const_%d", v);
	local_variable *found = LocalVariables__by_identifier(T);
	DISCARD_TEXT(T)
	return found;
}

#line 152 "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w"
kind *Cinders__kind_of_term(pcalc_term pt) {
	if (pt.variable >= 0) {
		if (pt.term_checked_as_kind) return pt.term_checked_as_kind;
		return K_object;
	}
	if (pt.constant) {
		if (pt.cinder >= 0) {
			if (current_pdef == NULL)
				internal_error("cindered term outside of deferral");
			if (pt.cinder >= MAX_CINDERS_PER_DEFERRAL)
				internal_error("cinder out of range");
			return current_pdef->cinder_kinds[pt.cinder];
		}
		if (Specifications__is_phrasal(pt.constant))
			Dash__check_value(pt.constant, NULL);
		return Specifications__to_kind(pt.constant);
	}
	if (pt.function) return K_object;
	return NULL; 
}

#line 10 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
void DeferredPropositions__compile_comment_about_deferral_reason(int reason) {
	switch(reason) {
		case CONDITION_DEFER:
			EmitCode__comment(TL_IS_6479); break;
		case NOW_ASSERTION_DEFER:
			EmitCode__comment(TL_IS_6480); break;
		case EXTREMAL_DEFER:
			EmitCode__comment(TL_IS_6481); break;
		case LOOP_DOMAIN_DEFER:
			EmitCode__comment(TL_IS_6482); break;
		case LIST_OF_DEFER:
			EmitCode__comment(TL_IS_6483); break;
		case NUMBER_OF_DEFER:
			EmitCode__comment(TL_IS_6484); break;
		case TOTAL_DEFER:
			EmitCode__comment(TL_IS_6485); break;
		case TOTAL_REAL_DEFER:
			EmitCode__comment(TL_IS_6486); break;
		case RANDOM_OF_DEFER:
			EmitCode__comment(TL_IS_6487); break;
		case MULTIPURPOSE_DEFER:
			EmitCode__comment(TL_IS_6488); break;
		default: internal_error("Unknown proposition deferral reason");
	}
}

#line 44 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
void DeferredPropositions__compilation_agent(compilation_subtask *t) {
	pcalc_prop_deferral *pdef = RETRIEVE_POINTER_pcalc_prop_deferral(t->data);
	pcalc_prop_deferral *save_current_pdef = current_pdef;
	current_pdef = pdef;
	DeferredPropositions__compile(pdef);
	current_pdef = save_current_pdef;
}

#line 64 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
void DeferredPropositions__compile(pcalc_prop_deferral *pdef) {
	int ct_locals_problem_thrown = FALSE, negated_quantifier_found = FALSE;
	current_sentence = pdef->deferred_from;
	pcalc_prop *proposition = Propositions__copy(pdef->proposition_to_defer);
	int multipurpose_function = (pdef->reason == MULTIPURPOSE_DEFER)?TRUE:FALSE;
	int reason = CONDITION_DEFER; 

	inter_symbol *reason_s = NULL;
	inter_symbol *var_s[26], *var_ix_s[26];
	local_variable *var_ix_lv[26];
	inter_symbol *qcy_s[MAX_QC_VARIABLES], *qcn_s[MAX_QC_VARIABLES];

	inter_symbol *best_s = NULL;
	inter_symbol *best_with_s = NULL;
	inter_symbol *counter_s = NULL;
	inter_symbol *list_s = NULL;
	inter_symbol *selection_s = NULL;
	inter_symbol *strong_kind_s = NULL;
	inter_symbol *total_s = NULL;
	kind *extremal_domain = K_object;

	inter_symbol *NextOuterLoop_labels[MULTIPURPOSE_DEFER+1];
	for (int r = 0; r < MULTIPURPOSE_DEFER+1; r++) NextOuterLoop_labels[r] = NULL;

	
{
#line 121 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	int changed = FALSE;
	proposition = Simplifications__negated_determiners(proposition, &changed, TRUE);
	if (changed) {
		LOGIF(PREDICATE_CALCULUS, "Simplifications__negated_determiners: $D\n", proposition);
	}

}
#line 88 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	LOGIF(PREDICATE_CALCULUS, "Compiling %n as deferred proposition: %d: reason %d: $D\n",
		pdef->ppd_iname, pdef->allocation_id, pdef->reason, proposition);

	packaging_state save = Functions__begin(pdef->ppd_iname);

	
{
#line 155 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function)
		reason_s = LocalVariables__new_other_as_symbol(TL_IS_6489); 
	else
		Cinders__declare(proposition, pdef); 
	
{
#line 967 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if ((!multipurpose_function) && (pdef->reason == LIST_OF_DEFER)) {
		list_s = LocalVariables__new_other_as_symbol(TL_IS_6504);
		strong_kind_s = LocalVariables__new_other_as_symbol(TL_IS_6505);
	}

}
#line 159 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
{
#line 168 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	int var_states[26];
	Binding__determine_status(proposition, var_states, NULL);
	for (int j=0; j<26; j++)
		if (var_states[j] != UNUSED_VST) {
			TEMPORARY_TEXT(letter_var)
			PUT_TO(letter_var, pcalc_vars[j]);
			var_s[j] = LocalVariables__new_internal_as_symbol(letter_var);
			WRITE_TO(letter_var, "_ix");
			var_ix_lv[j] = LocalVariables__new_internal(letter_var);
			var_ix_s[j] = LocalVariables__declare(var_ix_lv[j]);
			DISCARD_TEXT(letter_var)
		} else {
			var_s[j] = NULL;
			var_ix_s[j] = NULL;
			var_ix_lv[j] = NULL;
		}

}
#line 160 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
{
#line 189 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	int no_extras = 0;
	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, proposition)
		if (pl->element == DOMAIN_OPEN_ATOM) {
			if (no_extras >= MAX_QC_VARIABLES) break;
			TEMPORARY_TEXT(q_var)
			WRITE_TO(q_var, "qcy_%d", no_extras);
			qcy_s[no_extras] = LocalVariables__new_internal_as_symbol(q_var);
			Str__clear(q_var);
			WRITE_TO(q_var, "qcn_%d", no_extras);
			qcn_s[no_extras] = LocalVariables__new_internal_as_symbol(q_var);
			DISCARD_TEXT(q_var)
			no_extras++;
		}

}
#line 161 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
{
#line 934 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function) {
		total_s = LocalVariables__new_internal_as_symbol(TL_IS_6490);
		counter_s = LocalVariables__new_internal_as_symbol(TL_IS_6491);
		selection_s = LocalVariables__new_internal_as_symbol(TL_IS_6492);
		best_s = LocalVariables__new_internal_as_symbol(TL_IS_6493);
		best_with_s = LocalVariables__new_internal_as_symbol(TL_IS_6494);
	} else {
		switch (pdef->reason) {
			case NUMBER_OF_DEFER:
				counter_s = LocalVariables__new_internal_as_symbol(TL_IS_6495);
				break;
			case RANDOM_OF_DEFER:
				counter_s = LocalVariables__new_internal_as_symbol(TL_IS_6496);
				selection_s = LocalVariables__new_internal_as_symbol(TL_IS_6497);
				break;
			case TOTAL_DEFER:
				total_s = LocalVariables__new_internal_as_symbol(TL_IS_6498);
				break;
			case TOTAL_REAL_DEFER:
				total_s = LocalVariables__new_internal_as_symbol(TL_IS_6499);
				break;
			case LIST_OF_DEFER:
				counter_s = LocalVariables__new_internal_as_symbol(TL_IS_6500);
				total_s = LocalVariables__new_internal_as_symbol(TL_IS_6501);
				break;
			case EXTREMAL_DEFER:
				best_s = LocalVariables__new_internal_as_symbol(TL_IS_6502);
				best_with_s = LocalVariables__new_internal_as_symbol(TL_IS_6503);
				break;
		}
	}

}
#line 162 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 95 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
{
#line 211 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			EmitCode__inv(GE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, reason_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, var_s[0]);
					EmitCode__val_symbol(K_value, reason_s);
				EmitCode__up();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, reason_s);
					EmitCode__val_number((inter_ti) CONDITION_DUSAGE);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();

		EmitCode__inv(SWITCH_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, reason_s);
			EmitCode__code();
			EmitCode__down();
				pcalc_prop *safety_copy = Propositions__copy(proposition);
				for (int use = EXTREMAL_DUSAGE; use <= CONDITION_DUSAGE; use++) {
					if (use > EXTREMAL_DUSAGE) proposition = Propositions__copy(safety_copy);
					switch (use) {
						case CONDITION_DUSAGE: reason = CONDITION_DEFER; break;
						case LOOP_DOMAIN_DUSAGE: reason = LOOP_DOMAIN_DEFER; break;
						case LIST_OF_DUSAGE: reason = LIST_OF_DEFER; break;
						case NUMBER_OF_DUSAGE: reason = NUMBER_OF_DEFER; break;
						case RANDOM_OF_DUSAGE: reason = RANDOM_OF_DEFER; break;
						case TOTAL_DUSAGE: reason = TOTAL_DEFER; break;
						case TOTAL_REAL_DUSAGE: reason = TOTAL_REAL_DEFER; break;
						case EXTREMAL_DUSAGE: reason = EXTREMAL_DEFER; break;
					}
					if ((use == TOTAL_REAL_DUSAGE) &&
						(TargetVMs__supports_floating_point(Task__vm()) == FALSE))
						continue;
					EmitCode__inv(CASE_BIP);
					EmitCode__down();
						EmitCode__val_number((inter_ti) use);
						EmitCode__code();
						EmitCode__down();
							DeferredPropositions__compile_comment_about_deferral_reason(reason);
							
{
#line 282 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	property *prn = NULL;
	property *def_prn = NULL;
	int def_prn_sign = 0;
	int OL = EmitCode__level();

	switch(reason) {
		case NOW_ASSERTION_DEFER: break;
		case CONDITION_DEFER: 
{
#line 978 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	;

}
#line 289 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case EXTREMAL_DEFER: 
{
#line 1371 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function) {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					Hierarchy__find(PROPERTY_LOOP_SIGN_HL));
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_s);
					EmitCode__val_iname(K_value,
						Hierarchy__find(MIN_NEGATIVE_NUMBER_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_s);
					EmitCode__val_iname(K_value,
						Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		measurement_definition *mdef =
			RETRIEVE_POINTER_measurement_definition(pdef->defn_ref);
		Measurements__read_property_details(mdef, &def_prn, &def_prn_sign);
		if (def_prn_sign == 1) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, best_s);
				EmitCode__val_iname(K_value,
					Hierarchy__find(MIN_NEGATIVE_NUMBER_HL));
			EmitCode__up();
		} else {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, best_s);
				EmitCode__val_iname(K_value,
					Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
			EmitCode__up();
		}
	}
	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, &extremal_domain);

}
#line 290 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LOOP_DOMAIN_DEFER: 
{
#line 1578 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, var_ix_s[0]);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTDECREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, var_ix_s[0]);
			EmitCode__up();
			
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1591 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, var_s[0]);
		EmitCode__code();
		EmitCode__down();
			
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1600 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
		EmitCode__up();
	EmitCode__up();

	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0], proposition,
		FALSE, FALSE, pdef, NULL);

}
#line 291 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case NUMBER_OF_DEFER: 
{
#line 1002 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, NULL);

}
#line 292 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LIST_OF_DEFER: 
{
#line 1058 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__call(Hierarchy__find(WRITEPVFIELD_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
		EmitCode__val_iname(K_value, Hierarchy__find(LIST_ITEM_KOV_F_HL));
		EmitCode__val_symbol(K_value, strong_kind_s);
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__call(Hierarchy__find(LIST_OF_TY_GETLENGTH_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, list_s);
		EmitCode__up();
	EmitCode__up();

	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, NULL);

}
#line 293 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_DEFER: 
{
#line 1274 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, &extremal_domain);

}
#line 294 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_REAL_DEFER: 
{
#line 1278 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, &extremal_domain);

}
#line 295 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case RANDOM_OF_DEFER: 
{
#line 1174 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, selection_s);
		EmitCode__val_number((inter_ti) -1);
	EmitCode__up();

	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__val_true();
		EmitCode__code();
		EmitCode__down();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
		EmitCode__val_number(0);
	EmitCode__up();

	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, NULL);

}
#line 296 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
	}
	
{
#line 432 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	r_stack_data R_stack[R_STACK_CAPACITY]; int R_sp = 0;
	q_stack_data Q_stack[Q_STACK_CAPACITY]; int Q_sp = 0;
	c_stack_data C_stack[C_STACK_CAPACITY]; int C_sp = 0;
	l_stack_data L_stack[L_STACK_CAPACITY]; int L_sp = 0;

	
{
#line 460 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_sp >= R_STACK_CAPACITY) internal_error("R-stack overflow");
	R_stack[R_sp].reason = reason;
	R_stack[R_sp].parity = TRUE;
	R_sp++;

}
#line 437 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
	
{
#line 514 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	TRAVERSE_VARIABLE(pl);
	int run_of_conditions = 0;
	int no_deferred_callings = 0; 

	TRAVERSE_PROPOSITION(pl, proposition) {
		switch (pl->element) {
			case NEGATION_OPEN_ATOM:
			case NEGATION_CLOSE_ATOM:
				
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 522 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				R_stack[R_sp-1].parity = (R_stack[R_sp-1].parity)?FALSE:TRUE; 
				break;
			case QUANTIFIER_ATOM:
				
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 526 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				if (R_stack[R_sp-1].parity == FALSE) negated_quantifier_found = TRUE;
				quantifier *quant = pl->quant;
				int param = Atoms__get_quantification_parameter(pl);
				if (quant == exists_quantifier)
					
{
#line 753 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (Q_sp > 0) Q_stack[Q_sp-1].existential = TRUE;

}
#line 531 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"

				else
					
{
#line 727 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_stack[R_sp-1].reason == NOW_ASSERTION_DEFER)
		
{
#line 764 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (quant == not_exists_quantifier) {
		R_stack[R_sp-1].parity = (R_stack[R_sp-1].parity)?FALSE:TRUE;
		quant = for_all_quantifier;
	}

}
#line 728 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	Q_stack[Q_sp].quant = quant;
	Q_stack[Q_sp].parameter = param;
	Q_stack[Q_sp].L_stack_level = L_sp;
	Q_stack[Q_sp].C_stack_level = C_sp;
	Q_stack[Q_sp].existential = FALSE;
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, qcy_s[Q_sp]);
		EmitCode__val_number(0);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, qcn_s[Q_sp]);
		EmitCode__val_number(0);
	EmitCode__up();

	Q_sp++;

}
#line 533 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				
{
#line 673 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	int level_back_to = EmitCode__level();
	pl = DeferredPropositions__compile_loop_header(
		pl->terms[0].variable, var_ix_lv[pl->terms[0].variable],
		pl,
		(R_stack[R_sp-1].reason == NOW_ASSERTION_DEFER)?TRUE:FALSE,
		(quant != exists_quantifier)?TRUE:FALSE, pdef, NULL);
	
{
#line 904 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = level_back_to;
	L_sp++;

}
#line 679 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 534 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				break;
			case DOMAIN_OPEN_ATOM:
				
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 537 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				
{
#line 473 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_sp >= R_STACK_CAPACITY) internal_error("R-stack overflow");
	R_stack[R_sp].reason = FILTER_DEFER;
	R_stack[R_sp].parity = TRUE;
	R_sp++;

}
#line 538 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				break;
			case DOMAIN_CLOSE_ATOM:
				
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 541 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				
{
#line 487 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_sp <= 0) internal_error("R stack underflow");
	R_sp--;

	switch(R_stack[R_sp].reason) {
		case FILTER_DEFER:
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				if (Q_sp <= 0) internal_error("Q stack underflow");
				EmitCode__ref_symbol(K_value, qcn_s[Q_sp-1]);
			EmitCode__up();
			break;
		case NOW_ASSERTION_DEFER: break;
		case CONDITION_DEFER: 
{
#line 983 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__rtrue();

}
#line 499 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case EXTREMAL_DEFER: 
{
#line 1431 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function) {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					Hierarchy__find(PROPERTY_LOOP_SIGN_HL));
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(GE_BIP);
					EmitCode__down();
						
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1446 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__val_symbol(K_value, best_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_s);
							
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1454 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_with_s);
							EmitCode__val_symbol(K_value, var_s[0]);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(LE_BIP);
					EmitCode__down();
						
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1470 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__val_symbol(K_value, best_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_s);
							
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1478 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_with_s);
							EmitCode__val_symbol(K_value, var_s[0]);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			if (def_prn_sign == 1) EmitCode__inv(GE_BIP);
			else EmitCode__inv(LE_BIP);
			EmitCode__down();
				
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1495 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				EmitCode__val_symbol(K_value, best_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_s);
					
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1503 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				EmitCode__up();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_with_s);
					EmitCode__val_symbol(K_value, var_s[0]);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 500 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LOOP_DOMAIN_DEFER: 
{
#line 1608 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, var_s[0]);
	EmitCode__up();

}
#line 501 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case NUMBER_OF_DEFER: 
{
#line 1014 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1019 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 502 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LIST_OF_DEFER: 
{
#line 1086 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
			EmitCode__val_symbol(K_value, total_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, total_s);
				EmitCode__inv(PLUS_BIP);
				EmitCode__down();
					EmitCode__inv(TIMES_BIP);
					EmitCode__down();
						EmitCode__val_number(3);
						EmitCode__inv(DIVIDE_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, total_s);
							EmitCode__val_number(2);
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_number(8);
				EmitCode__up();
			EmitCode__up();

			EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, list_s);
				EmitCode__val_symbol(K_value, total_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__call(Hierarchy__find(WRITEPVFIELD_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
		EmitCode__inv(MINUS_BIP);
		EmitCode__down();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, counter_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LIST_ITEM_BASE_HL));
			EmitCode__up();
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__val_symbol(K_value, var_s[0]);
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1141 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 503 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_DEFER: 
{
#line 1289 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, total_s);
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
				EmitCode__val_symbol(K_value, var_s[0]);
				if (multipurpose_function) {
					EmitCode__val_iname(K_value,
						Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				} else {
					prn = RETRIEVE_POINTER_property(pdef->defn_ref);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1310 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 504 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_REAL_DEFER: 
{
#line 1313 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_PLUS_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, total_s);
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
				EmitCode__val_symbol(K_value, var_s[0]);
				if (multipurpose_function) {
					EmitCode__val_iname(K_value,
						Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				} else {
					prn = RETRIEVE_POINTER_property(pdef->defn_ref);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1334 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 505 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case RANDOM_OF_DEFER: 
{
#line 1202 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
			EmitCode__val_symbol(K_value, selection_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, var_s[0]);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1223 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 506 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
	}

}
#line 542 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				break;
			default: {
				if (CreationPredicates__is_calling_up_atom(pl))
					
{
#line 849 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (C_sp >= C_STACK_CAPACITY) internal_error("C-stack overflow");
	C_stack[C_sp].term = pl->terms[0];
	C_stack[C_sp].stash_index = no_deferred_callings++;
	C_sp++;

}
#line 546 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"

				else if (R_stack[R_sp-1].reason == NOW_ASSERTION_DEFER)
					
{
#line 655 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	CompileAtoms__code_to_perform(
		(R_stack[R_sp-1].parity)?NOW_ATOM_TRUE_TASK:NOW_ATOM_FALSE_TASK, pl);

}
#line 548 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"

				else {
					int last_in_run = TRUE, first_in_run = TRUE;
					if (run_of_conditions++ > 0) first_in_run = FALSE;
					pcalc_prop *ex = pl->next;
					while ((ex) && (CreationPredicates__is_calling_up_atom(ex))) ex = ex->next;
					if (ex) {
						switch(ex->element) {
							case NEGATION_OPEN_ATOM:
							case NEGATION_CLOSE_ATOM:
							case QUANTIFIER_ATOM:
							case DOMAIN_OPEN_ATOM:
							case DOMAIN_CLOSE_ATOM:
								last_in_run = TRUE;
								break;
							default:
								last_in_run = FALSE;
								break;
						}
					}
					
{
#line 619 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (first_in_run) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();

		if (R_stack[R_sp-1].parity == FALSE) {
			EmitCode__inv(NOT_BIP);
			EmitCode__down();
		}
	}
	if (last_in_run == FALSE) {
		EmitCode__inv(AND_BIP);
		EmitCode__down();
	}
	CompileAtoms__code_to_perform(TEST_ATOM_TASK, pl);

}
#line 568 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				}
				break;
			}
		}
	}
	
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 574 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 439 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	while (Q_sp > 0) 
{
#line 808 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (Q_sp <= 0) internal_error("Q stack underflow");
	Q_sp--;
	
{
#line 829 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, qcy_s[Q_sp]);
	EmitCode__up();
	if (Q_stack[Q_sp].existential)
		EmitCode__inv(BREAK_BIP);

}
#line 810 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	while (C_sp > Q_stack[Q_sp].C_stack_level)
		
{
#line 886 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (C_sp <= 0) internal_error("C stack underflow");
	C_sp--;
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, LocalParking__callings());
				EmitCode__val_number((inter_ti) C_stack[C_sp].stash_index);
			EmitCode__up();
		EmitCode__up();
		CompileSchemas__compile_term(C_stack[C_sp].term, K_value, TRUE);
	EmitCode__up();

}
#line 813 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	while (L_sp > Q_stack[Q_sp].L_stack_level)
		
{
#line 920 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp <= 0) internal_error("L-stack underflow");
	while (EmitCode__level() > L_stack[L_sp-1].level) EmitCode__up();
	L_sp--;

}
#line 816 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	EmitCode__inv(IF_BIP);
	EmitCode__down();
	Quantifiers__emit_test(Q_stack[Q_sp].quant, Q_stack[Q_sp].parameter, qcy_s[Q_sp], qcn_s[Q_sp]);
	
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 821 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 440 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	while (C_sp > 0) 
{
#line 886 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (C_sp <= 0) internal_error("C stack underflow");
	C_sp--;
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, LocalParking__callings());
				EmitCode__val_number((inter_ti) C_stack[C_sp].stash_index);
			EmitCode__up();
		EmitCode__up();
		CompileSchemas__compile_term(C_stack[C_sp].term, K_value, TRUE);
	EmitCode__up();

}
#line 441 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
	
{
#line 487 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_sp <= 0) internal_error("R stack underflow");
	R_sp--;

	switch(R_stack[R_sp].reason) {
		case FILTER_DEFER:
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				if (Q_sp <= 0) internal_error("Q stack underflow");
				EmitCode__ref_symbol(K_value, qcn_s[Q_sp-1]);
			EmitCode__up();
			break;
		case NOW_ASSERTION_DEFER: break;
		case CONDITION_DEFER: 
{
#line 983 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__rtrue();

}
#line 499 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case EXTREMAL_DEFER: 
{
#line 1431 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function) {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					Hierarchy__find(PROPERTY_LOOP_SIGN_HL));
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(GE_BIP);
					EmitCode__down();
						
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1446 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__val_symbol(K_value, best_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_s);
							
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1454 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_with_s);
							EmitCode__val_symbol(K_value, var_s[0]);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(LE_BIP);
					EmitCode__down();
						
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1470 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__val_symbol(K_value, best_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_s);
							
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1478 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_with_s);
							EmitCode__val_symbol(K_value, var_s[0]);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			if (def_prn_sign == 1) EmitCode__inv(GE_BIP);
			else EmitCode__inv(LE_BIP);
			EmitCode__down();
				
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1495 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				EmitCode__val_symbol(K_value, best_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_s);
					
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1503 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				EmitCode__up();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_with_s);
					EmitCode__val_symbol(K_value, var_s[0]);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 500 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LOOP_DOMAIN_DEFER: 
{
#line 1608 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, var_s[0]);
	EmitCode__up();

}
#line 501 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case NUMBER_OF_DEFER: 
{
#line 1014 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1019 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 502 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LIST_OF_DEFER: 
{
#line 1086 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
			EmitCode__val_symbol(K_value, total_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, total_s);
				EmitCode__inv(PLUS_BIP);
				EmitCode__down();
					EmitCode__inv(TIMES_BIP);
					EmitCode__down();
						EmitCode__val_number(3);
						EmitCode__inv(DIVIDE_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, total_s);
							EmitCode__val_number(2);
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_number(8);
				EmitCode__up();
			EmitCode__up();

			EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, list_s);
				EmitCode__val_symbol(K_value, total_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__call(Hierarchy__find(WRITEPVFIELD_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
		EmitCode__inv(MINUS_BIP);
		EmitCode__down();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, counter_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LIST_ITEM_BASE_HL));
			EmitCode__up();
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__val_symbol(K_value, var_s[0]);
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1141 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 503 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_DEFER: 
{
#line 1289 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, total_s);
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
				EmitCode__val_symbol(K_value, var_s[0]);
				if (multipurpose_function) {
					EmitCode__val_iname(K_value,
						Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				} else {
					prn = RETRIEVE_POINTER_property(pdef->defn_ref);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1310 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 504 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_REAL_DEFER: 
{
#line 1313 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_PLUS_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, total_s);
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
				EmitCode__val_symbol(K_value, var_s[0]);
				if (multipurpose_function) {
					EmitCode__val_iname(K_value,
						Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				} else {
					prn = RETRIEVE_POINTER_property(pdef->defn_ref);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1334 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 505 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case RANDOM_OF_DEFER: 
{
#line 1202 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
			EmitCode__val_symbol(K_value, selection_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, var_s[0]);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1223 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 506 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
	}

}
#line 443 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	while (L_sp > 0) 
{
#line 920 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp <= 0) internal_error("L-stack underflow");
	while (EmitCode__level() > L_stack[L_sp-1].level) EmitCode__up();
	L_sp--;

}
#line 444 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	

	if (R_sp != 0) internal_error("R-stack failure");
	if (Q_sp != 0) internal_error("Q-stack failure");
	if (C_sp != 0) internal_error("C-stack failure");
	if (L_sp != 0) internal_error("L-stack failure");

}
#line 298 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	if ((reason != NOW_ASSERTION_DEFER) && (reason != CONDITION_DEFER)) {
		
{
#line 1034 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__place_label(NextOuterLoop_labels[reason]);

}
#line 301 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
		while (EmitCode__level() > OL) EmitCode__up();
	}

	switch(reason) {
		case NOW_ASSERTION_DEFER: break;
		case CONDITION_DEFER: 
{
#line 988 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__rfalse();

}
#line 307 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case EXTREMAL_DEFER: 
{
#line 1529 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, best_with_s);
	EmitCode__up();

}
#line 308 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LOOP_DOMAIN_DEFER: 
{
#line 1614 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_nothing();
	EmitCode__up();

}
#line 309 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case NUMBER_OF_DEFER: 
{
#line 1048 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, counter_s);
	EmitCode__up();

}
#line 310 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LIST_OF_DEFER: 
{
#line 1149 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
		EmitCode__val_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
	EmitCode__up();

}
#line 311 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_DEFER: 
{
#line 1337 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, total_s);
	EmitCode__up();

}
#line 312 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_REAL_DEFER: 
{
#line 1343 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, total_s);
	EmitCode__up();

}
#line 313 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case RANDOM_OF_DEFER: 
{
#line 1233 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__down();
	EmitCode__down();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(OR_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, counter_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(GE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, selection_s);
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_nothing();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, selection_s);
		EmitCode__inv(RANDOM_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
		EmitCode__up();
	EmitCode__up();

}
#line 314 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
	}

}
#line 261 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
					EmitCode__up();
				}
			EmitCode__up();
		EmitCode__up();
	} else {
		reason = pdef->reason;
		
{
#line 282 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	property *prn = NULL;
	property *def_prn = NULL;
	int def_prn_sign = 0;
	int OL = EmitCode__level();

	switch(reason) {
		case NOW_ASSERTION_DEFER: break;
		case CONDITION_DEFER: 
{
#line 978 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	;

}
#line 289 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case EXTREMAL_DEFER: 
{
#line 1371 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function) {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					Hierarchy__find(PROPERTY_LOOP_SIGN_HL));
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_s);
					EmitCode__val_iname(K_value,
						Hierarchy__find(MIN_NEGATIVE_NUMBER_HL));
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_s);
					EmitCode__val_iname(K_value,
						Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		measurement_definition *mdef =
			RETRIEVE_POINTER_measurement_definition(pdef->defn_ref);
		Measurements__read_property_details(mdef, &def_prn, &def_prn_sign);
		if (def_prn_sign == 1) {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, best_s);
				EmitCode__val_iname(K_value,
					Hierarchy__find(MIN_NEGATIVE_NUMBER_HL));
			EmitCode__up();
		} else {
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, best_s);
				EmitCode__val_iname(K_value,
					Hierarchy__find(MAX_POSITIVE_NUMBER_HL));
			EmitCode__up();
		}
	}
	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, &extremal_domain);

}
#line 290 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LOOP_DOMAIN_DEFER: 
{
#line 1578 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, var_ix_s[0]);
			EmitCode__val_number(0);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(POSTDECREMENT_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, var_ix_s[0]);
			EmitCode__up();
			
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1591 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, var_s[0]);
		EmitCode__code();
		EmitCode__down();
			
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1600 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
		EmitCode__up();
	EmitCode__up();

	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0], proposition,
		FALSE, FALSE, pdef, NULL);

}
#line 291 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case NUMBER_OF_DEFER: 
{
#line 1002 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, NULL);

}
#line 292 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LIST_OF_DEFER: 
{
#line 1058 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__call(Hierarchy__find(WRITEPVFIELD_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
		EmitCode__val_iname(K_value, Hierarchy__find(LIST_ITEM_KOV_F_HL));
		EmitCode__val_symbol(K_value, strong_kind_s);
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__call(Hierarchy__find(LIST_OF_TY_GETLENGTH_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, list_s);
		EmitCode__up();
	EmitCode__up();

	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, NULL);

}
#line 293 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_DEFER: 
{
#line 1274 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, &extremal_domain);

}
#line 294 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_REAL_DEFER: 
{
#line 1278 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, &extremal_domain);

}
#line 295 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case RANDOM_OF_DEFER: 
{
#line 1174 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, selection_s);
		EmitCode__val_number((inter_ti) -1);
	EmitCode__up();

	EmitCode__inv(WHILE_BIP);
	EmitCode__down();
		EmitCode__val_true();
		EmitCode__code();
		EmitCode__down();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
		EmitCode__val_number(0);
	EmitCode__up();

	proposition = DeferredPropositions__compile_loop_header(0, var_ix_lv[0],
		proposition, FALSE, FALSE, pdef, NULL);

}
#line 296 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
	}
	
{
#line 432 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	r_stack_data R_stack[R_STACK_CAPACITY]; int R_sp = 0;
	q_stack_data Q_stack[Q_STACK_CAPACITY]; int Q_sp = 0;
	c_stack_data C_stack[C_STACK_CAPACITY]; int C_sp = 0;
	l_stack_data L_stack[L_STACK_CAPACITY]; int L_sp = 0;

	
{
#line 460 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_sp >= R_STACK_CAPACITY) internal_error("R-stack overflow");
	R_stack[R_sp].reason = reason;
	R_stack[R_sp].parity = TRUE;
	R_sp++;

}
#line 437 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
	
{
#line 514 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	TRAVERSE_VARIABLE(pl);
	int run_of_conditions = 0;
	int no_deferred_callings = 0; 

	TRAVERSE_PROPOSITION(pl, proposition) {
		switch (pl->element) {
			case NEGATION_OPEN_ATOM:
			case NEGATION_CLOSE_ATOM:
				
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 522 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				R_stack[R_sp-1].parity = (R_stack[R_sp-1].parity)?FALSE:TRUE; 
				break;
			case QUANTIFIER_ATOM:
				
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 526 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				if (R_stack[R_sp-1].parity == FALSE) negated_quantifier_found = TRUE;
				quantifier *quant = pl->quant;
				int param = Atoms__get_quantification_parameter(pl);
				if (quant == exists_quantifier)
					
{
#line 753 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (Q_sp > 0) Q_stack[Q_sp-1].existential = TRUE;

}
#line 531 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"

				else
					
{
#line 727 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_stack[R_sp-1].reason == NOW_ASSERTION_DEFER)
		
{
#line 764 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (quant == not_exists_quantifier) {
		R_stack[R_sp-1].parity = (R_stack[R_sp-1].parity)?FALSE:TRUE;
		quant = for_all_quantifier;
	}

}
#line 728 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	Q_stack[Q_sp].quant = quant;
	Q_stack[Q_sp].parameter = param;
	Q_stack[Q_sp].L_stack_level = L_sp;
	Q_stack[Q_sp].C_stack_level = C_sp;
	Q_stack[Q_sp].existential = FALSE;
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, qcy_s[Q_sp]);
		EmitCode__val_number(0);
	EmitCode__up();
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, qcn_s[Q_sp]);
		EmitCode__val_number(0);
	EmitCode__up();

	Q_sp++;

}
#line 533 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				
{
#line 673 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	int level_back_to = EmitCode__level();
	pl = DeferredPropositions__compile_loop_header(
		pl->terms[0].variable, var_ix_lv[pl->terms[0].variable],
		pl,
		(R_stack[R_sp-1].reason == NOW_ASSERTION_DEFER)?TRUE:FALSE,
		(quant != exists_quantifier)?TRUE:FALSE, pdef, NULL);
	
{
#line 904 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = level_back_to;
	L_sp++;

}
#line 679 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 534 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				break;
			case DOMAIN_OPEN_ATOM:
				
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 537 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				
{
#line 473 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_sp >= R_STACK_CAPACITY) internal_error("R-stack overflow");
	R_stack[R_sp].reason = FILTER_DEFER;
	R_stack[R_sp].parity = TRUE;
	R_sp++;

}
#line 538 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				break;
			case DOMAIN_CLOSE_ATOM:
				
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 541 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				
{
#line 487 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_sp <= 0) internal_error("R stack underflow");
	R_sp--;

	switch(R_stack[R_sp].reason) {
		case FILTER_DEFER:
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				if (Q_sp <= 0) internal_error("Q stack underflow");
				EmitCode__ref_symbol(K_value, qcn_s[Q_sp-1]);
			EmitCode__up();
			break;
		case NOW_ASSERTION_DEFER: break;
		case CONDITION_DEFER: 
{
#line 983 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__rtrue();

}
#line 499 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case EXTREMAL_DEFER: 
{
#line 1431 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function) {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					Hierarchy__find(PROPERTY_LOOP_SIGN_HL));
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(GE_BIP);
					EmitCode__down();
						
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1446 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__val_symbol(K_value, best_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_s);
							
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1454 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_with_s);
							EmitCode__val_symbol(K_value, var_s[0]);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(LE_BIP);
					EmitCode__down();
						
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1470 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__val_symbol(K_value, best_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_s);
							
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1478 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_with_s);
							EmitCode__val_symbol(K_value, var_s[0]);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			if (def_prn_sign == 1) EmitCode__inv(GE_BIP);
			else EmitCode__inv(LE_BIP);
			EmitCode__down();
				
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1495 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				EmitCode__val_symbol(K_value, best_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_s);
					
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1503 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				EmitCode__up();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_with_s);
					EmitCode__val_symbol(K_value, var_s[0]);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 500 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LOOP_DOMAIN_DEFER: 
{
#line 1608 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, var_s[0]);
	EmitCode__up();

}
#line 501 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case NUMBER_OF_DEFER: 
{
#line 1014 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1019 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 502 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LIST_OF_DEFER: 
{
#line 1086 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
			EmitCode__val_symbol(K_value, total_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, total_s);
				EmitCode__inv(PLUS_BIP);
				EmitCode__down();
					EmitCode__inv(TIMES_BIP);
					EmitCode__down();
						EmitCode__val_number(3);
						EmitCode__inv(DIVIDE_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, total_s);
							EmitCode__val_number(2);
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_number(8);
				EmitCode__up();
			EmitCode__up();

			EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, list_s);
				EmitCode__val_symbol(K_value, total_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__call(Hierarchy__find(WRITEPVFIELD_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
		EmitCode__inv(MINUS_BIP);
		EmitCode__down();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, counter_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LIST_ITEM_BASE_HL));
			EmitCode__up();
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__val_symbol(K_value, var_s[0]);
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1141 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 503 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_DEFER: 
{
#line 1289 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, total_s);
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
				EmitCode__val_symbol(K_value, var_s[0]);
				if (multipurpose_function) {
					EmitCode__val_iname(K_value,
						Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				} else {
					prn = RETRIEVE_POINTER_property(pdef->defn_ref);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1310 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 504 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_REAL_DEFER: 
{
#line 1313 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_PLUS_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, total_s);
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
				EmitCode__val_symbol(K_value, var_s[0]);
				if (multipurpose_function) {
					EmitCode__val_iname(K_value,
						Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				} else {
					prn = RETRIEVE_POINTER_property(pdef->defn_ref);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1334 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 505 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case RANDOM_OF_DEFER: 
{
#line 1202 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
			EmitCode__val_symbol(K_value, selection_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, var_s[0]);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1223 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 506 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
	}

}
#line 542 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				break;
			default: {
				if (CreationPredicates__is_calling_up_atom(pl))
					
{
#line 849 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (C_sp >= C_STACK_CAPACITY) internal_error("C-stack overflow");
	C_stack[C_sp].term = pl->terms[0];
	C_stack[C_sp].stash_index = no_deferred_callings++;
	C_sp++;

}
#line 546 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"

				else if (R_stack[R_sp-1].reason == NOW_ASSERTION_DEFER)
					
{
#line 655 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	CompileAtoms__code_to_perform(
		(R_stack[R_sp-1].parity)?NOW_ATOM_TRUE_TASK:NOW_ATOM_FALSE_TASK, pl);

}
#line 548 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"

				else {
					int last_in_run = TRUE, first_in_run = TRUE;
					if (run_of_conditions++ > 0) first_in_run = FALSE;
					pcalc_prop *ex = pl->next;
					while ((ex) && (CreationPredicates__is_calling_up_atom(ex))) ex = ex->next;
					if (ex) {
						switch(ex->element) {
							case NEGATION_OPEN_ATOM:
							case NEGATION_CLOSE_ATOM:
							case QUANTIFIER_ATOM:
							case DOMAIN_OPEN_ATOM:
							case DOMAIN_CLOSE_ATOM:
								last_in_run = TRUE;
								break;
							default:
								last_in_run = FALSE;
								break;
						}
					}
					
{
#line 619 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (first_in_run) {
		EmitCode__inv(IF_BIP);
		EmitCode__down();

		if (R_stack[R_sp-1].parity == FALSE) {
			EmitCode__inv(NOT_BIP);
			EmitCode__down();
		}
	}
	if (last_in_run == FALSE) {
		EmitCode__inv(AND_BIP);
		EmitCode__down();
	}
	CompileAtoms__code_to_perform(TEST_ATOM_TASK, pl);

}
#line 568 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				}
				break;
			}
		}
	}
	
{
#line 635 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (run_of_conditions > 0) {
		while (run_of_conditions > 1) { EmitCode__up(); run_of_conditions--; }
		if (R_stack[R_sp-1].parity == FALSE) { EmitCode__up(); }
		run_of_conditions = 0;
		
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 639 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 574 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 439 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	while (Q_sp > 0) 
{
#line 808 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (Q_sp <= 0) internal_error("Q stack underflow");
	Q_sp--;
	
{
#line 829 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, qcy_s[Q_sp]);
	EmitCode__up();
	if (Q_stack[Q_sp].existential)
		EmitCode__inv(BREAK_BIP);

}
#line 810 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	while (C_sp > Q_stack[Q_sp].C_stack_level)
		
{
#line 886 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (C_sp <= 0) internal_error("C stack underflow");
	C_sp--;
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, LocalParking__callings());
				EmitCode__val_number((inter_ti) C_stack[C_sp].stash_index);
			EmitCode__up();
		EmitCode__up();
		CompileSchemas__compile_term(C_stack[C_sp].term, K_value, TRUE);
	EmitCode__up();

}
#line 813 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	while (L_sp > Q_stack[Q_sp].L_stack_level)
		
{
#line 920 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp <= 0) internal_error("L-stack underflow");
	while (EmitCode__level() > L_stack[L_sp-1].level) EmitCode__up();
	L_sp--;

}
#line 816 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	EmitCode__inv(IF_BIP);
	EmitCode__down();
	Quantifiers__emit_test(Q_stack[Q_sp].quant, Q_stack[Q_sp].parameter, qcy_s[Q_sp], qcn_s[Q_sp]);
	
{
#line 911 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp >= L_STACK_CAPACITY) internal_error("L-stack overflow");
	L_stack[L_sp].level = EmitCode__level()-1;
	EmitCode__code();
	EmitCode__down();
	L_sp++;

}
#line 821 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 440 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	while (C_sp > 0) 
{
#line 886 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (C_sp <= 0) internal_error("C stack underflow");
	C_sp--;
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			EmitCode__inv(LOOKUP_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, LocalParking__callings());
				EmitCode__val_number((inter_ti) C_stack[C_sp].stash_index);
			EmitCode__up();
		EmitCode__up();
		CompileSchemas__compile_term(C_stack[C_sp].term, K_value, TRUE);
	EmitCode__up();

}
#line 441 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
	
{
#line 487 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (R_sp <= 0) internal_error("R stack underflow");
	R_sp--;

	switch(R_stack[R_sp].reason) {
		case FILTER_DEFER:
			EmitCode__inv(POSTINCREMENT_BIP);
			EmitCode__down();
				if (Q_sp <= 0) internal_error("Q stack underflow");
				EmitCode__ref_symbol(K_value, qcn_s[Q_sp-1]);
			EmitCode__up();
			break;
		case NOW_ASSERTION_DEFER: break;
		case CONDITION_DEFER: 
{
#line 983 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__rtrue();

}
#line 499 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case EXTREMAL_DEFER: 
{
#line 1431 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (multipurpose_function) {
		EmitCode__inv(IFELSE_BIP);
		EmitCode__down();
			EmitCode__inv(GT_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value,
					Hierarchy__find(PROPERTY_LOOP_SIGN_HL));
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(GE_BIP);
					EmitCode__down();
						
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1446 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__val_symbol(K_value, best_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_s);
							
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1454 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_with_s);
							EmitCode__val_symbol(K_value, var_s[0]);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(IF_BIP);
				EmitCode__down();
					EmitCode__inv(LE_BIP);
					EmitCode__down();
						
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1470 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__val_symbol(K_value, best_s);
					EmitCode__up();
					EmitCode__code();
					EmitCode__down();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_s);
							
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1478 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
						EmitCode__up();
						EmitCode__inv(STORE_BIP);
						EmitCode__down();
							EmitCode__ref_symbol(K_value, best_with_s);
							EmitCode__val_symbol(K_value, var_s[0]);
						EmitCode__up();
					EmitCode__up();
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	} else {
		EmitCode__inv(IF_BIP);
		EmitCode__down();
			if (def_prn_sign == 1) EmitCode__inv(GE_BIP);
			else EmitCode__inv(LE_BIP);
			EmitCode__down();
				
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1495 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				EmitCode__val_symbol(K_value, best_s);
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_s);
					
{
#line 1515 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(PROPERTYVALUE_BIP);
	EmitCode__down();
		EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
		EmitCode__val_symbol(K_value, var_s[0]);
		if (multipurpose_function) {
			EmitCode__val_iname(K_value,
				Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
		} else {
			EmitCode__val_iname(K_value,
				RTProperties__iname(def_prn));
		}
	EmitCode__up();

}
#line 1503 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
				EmitCode__up();
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, best_with_s);
					EmitCode__val_symbol(K_value, var_s[0]);
				EmitCode__up();
			EmitCode__up();
		EmitCode__up();
	}

}
#line 500 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LOOP_DOMAIN_DEFER: 
{
#line 1608 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, var_s[0]);
	EmitCode__up();

}
#line 501 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case NUMBER_OF_DEFER: 
{
#line 1014 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1019 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 502 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LIST_OF_DEFER: 
{
#line 1086 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(GT_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
			EmitCode__val_symbol(K_value, total_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(STORE_BIP);
			EmitCode__down();
				EmitCode__ref_symbol(K_value, total_s);
				EmitCode__inv(PLUS_BIP);
				EmitCode__down();
					EmitCode__inv(TIMES_BIP);
					EmitCode__down();
						EmitCode__val_number(3);
						EmitCode__inv(DIVIDE_BIP);
						EmitCode__down();
							EmitCode__val_symbol(K_value, total_s);
							EmitCode__val_number(2);
						EmitCode__up();
					EmitCode__up();
					EmitCode__val_number(8);
				EmitCode__up();
			EmitCode__up();

			EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
			EmitCode__down();
				EmitCode__val_symbol(K_value, list_s);
				EmitCode__val_symbol(K_value, total_s);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__call(Hierarchy__find(WRITEPVFIELD_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
		EmitCode__inv(MINUS_BIP);
		EmitCode__down();
			EmitCode__inv(PLUS_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, counter_s);
				EmitCode__val_iname(K_value, Hierarchy__find(LIST_ITEM_BASE_HL));
			EmitCode__up();
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__val_symbol(K_value, var_s[0]);
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1141 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 503 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_DEFER: 
{
#line 1289 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__inv(PLUS_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, total_s);
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
				EmitCode__val_symbol(K_value, var_s[0]);
				if (multipurpose_function) {
					EmitCode__val_iname(K_value,
						Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				} else {
					prn = RETRIEVE_POINTER_property(pdef->defn_ref);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1310 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 504 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_REAL_DEFER: 
{
#line 1313 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, total_s);
		EmitCode__call(Hierarchy__find(REAL_NUMBER_TY_PLUS_HL));
		EmitCode__down();
			EmitCode__val_symbol(K_value, total_s);
			EmitCode__inv(PROPERTYVALUE_BIP);
			EmitCode__down();
				EmitCode__val_iname(K_value, RTKindIDs__weak_iname(extremal_domain));
				EmitCode__val_symbol(K_value, var_s[0]);
				if (multipurpose_function) {
					EmitCode__val_iname(K_value,
						Hierarchy__find(PROPERTY_TO_BE_TOTALLED_HL));
				} else {
					prn = RETRIEVE_POINTER_property(pdef->defn_ref);
					EmitCode__val_iname(K_value, RTProperties__iname(prn));
				}
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1334 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 505 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case RANDOM_OF_DEFER: 
{
#line 1202 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(POSTINCREMENT_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(EQ_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
			EmitCode__val_symbol(K_value, selection_s);
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, var_s[0]);
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	
{
#line 1022 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__inv(JUMP_BIP);
	EmitCode__down();
		EmitCode__lab(NextOuterLoop_labels[reason]);
	EmitCode__up();

}
#line 1223 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 506 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
	}

}
#line 443 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	while (L_sp > 0) 
{
#line 920 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (L_sp <= 0) internal_error("L-stack underflow");
	while (EmitCode__level() > L_stack[L_sp-1].level) EmitCode__up();
	L_sp--;

}
#line 444 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	

	if (R_sp != 0) internal_error("R-stack failure");
	if (Q_sp != 0) internal_error("Q-stack failure");
	if (C_sp != 0) internal_error("C-stack failure");
	if (L_sp != 0) internal_error("L-stack failure");

}
#line 298 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	if ((reason != NOW_ASSERTION_DEFER) && (reason != CONDITION_DEFER)) {
		
{
#line 1034 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (NextOuterLoop_labels[reason] == NULL) {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".NextOuterLoop_%d", reason);
		NextOuterLoop_labels[reason] = EmitCode__reserve_label(L);
		DISCARD_TEXT(L)
	}
	EmitCode__place_label(NextOuterLoop_labels[reason]);

}
#line 301 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
		while (EmitCode__level() > OL) EmitCode__up();
	}

	switch(reason) {
		case NOW_ASSERTION_DEFER: break;
		case CONDITION_DEFER: 
{
#line 988 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__rfalse();

}
#line 307 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case EXTREMAL_DEFER: 
{
#line 1529 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, best_with_s);
	EmitCode__up();

}
#line 308 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LOOP_DOMAIN_DEFER: 
{
#line 1614 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_nothing();
	EmitCode__up();

}
#line 309 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case NUMBER_OF_DEFER: 
{
#line 1048 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, counter_s);
	EmitCode__up();

}
#line 310 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case LIST_OF_DEFER: 
{
#line 1149 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__call(Hierarchy__find(LIST_OF_TY_SETLENGTH_HL));
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
		EmitCode__val_symbol(K_value, counter_s);
	EmitCode__up();

	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, list_s);
	EmitCode__up();

}
#line 311 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_DEFER: 
{
#line 1337 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, total_s);
	EmitCode__up();

}
#line 312 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case TOTAL_REAL_DEFER: 
{
#line 1343 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__inv(RETURN_BIP);
	EmitCode__down();
		EmitCode__val_symbol(K_value, total_s);
	EmitCode__up();

}
#line 313 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
		case RANDOM_OF_DEFER: 
{
#line 1233 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	EmitCode__down();
	EmitCode__down();

	EmitCode__inv(IF_BIP);
	EmitCode__down();
		EmitCode__inv(OR_BIP);
		EmitCode__down();
			EmitCode__inv(EQ_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, counter_s);
				EmitCode__val_number(0);
			EmitCode__up();
			EmitCode__inv(GE_BIP);
			EmitCode__down();
				EmitCode__val_symbol(K_value, selection_s);
				EmitCode__val_number(0);
			EmitCode__up();
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			EmitCode__inv(RETURN_BIP);
			EmitCode__down();
				EmitCode__val_nothing();
			EmitCode__up();
		EmitCode__up();
	EmitCode__up();

	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, selection_s);
		EmitCode__inv(RANDOM_BIP);
		EmitCode__down();
			EmitCode__val_symbol(K_value, counter_s);
		EmitCode__up();
	EmitCode__up();

}
#line 314 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
; break;
	}

}
#line 269 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 96 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
{
#line 133 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if ((LocalVariables__are_we_using_table_lookup()) && (!ct_locals_problem_thrown)) {
		ct_locals_problem_thrown = TRUE;
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_CantLookUpTableInDeferred),
			"I am not able to look up table entries in this complicated condition",
			"which seems to involve making a potentially large number of checks in "
			"rather few words (and may perhaps result from a misunderstanding such as "
			"writing the name of a kind where an individual object is intended?).");
	}

}
#line 97 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	
{
#line 148 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if (negated_quantifier_found)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
			"this involves a very complicated negative thought",
			"which I'm not able to untangle. Perhaps you could rephrase this more simply, "
			"or split it into more than one sentence?");

}
#line 98 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	Functions__end(save);

	if (pdef->rtp_iname) 
{
#line 110 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	TEMPORARY_TEXT(COTT)
	if (pdef->deferred_from)
		WRITE_TO(COTT, "%~W", Node__get_text(pdef->deferred_from));
	else
		WRITE_TO(COTT, "not sure where this came from");
	Emit__text_constant(pdef->rtp_iname, COTT);
	DISCARD_TEXT(COTT)

}
#line 102 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
}

#line 1677 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
i6_schema loop_schema;
pcalc_prop *DeferredPropositions__compile_loop_header(int var, local_variable *index_var,
	pcalc_prop *proposition,
	int avoid_parent_optimisation, int grouped, pcalc_prop_deferral *pdef, kind **domain_K) {

	kind *K = NULL;
	pcalc_prop *kind_position = NULL;
	pcalc_term var_term = Terms__new_variable(var);
	pcalc_term second_term = Terms__new_constant(
		Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, index_var));

	int parent_optimised = FALSE;

	
	Calculus__Schemas__modify(&loop_schema, "objectloop (*1 ofclass Object)");

	
{
#line 1728 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	int bl = 0, enabled = FALSE;
	TRAVERSE_VARIABLE(pl);
	TRAVERSE_PROPOSITION(pl, proposition) {
		if (Atoms__is_opener(pl->element)) bl++;
		if (Atoms__is_closer(pl->element)) bl--;
		if (grouped) {
			if (pl->element == DOMAIN_OPEN_ATOM) enabled = TRUE;
			if (pl->element == DOMAIN_CLOSE_ATOM) enabled = FALSE;
			if (bl < 0) break;
			if (enabled == FALSE) continue;
			if (bl != 1) continue;
		} else {
			if (bl < 0) break;
			if (bl > 0) continue;
		}
		
{
#line 1751 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	if ((KindPredicates__is_kind_atom(pl)) && (pl->terms[0].variable == var)) {
		K = KindPredicates__get_kind(pl);
		kind_position = pl_prev;
	}

	if ((avoid_parent_optimisation == FALSE) &&
		(pl->element == PREDICATE_ATOM) && (pl->arity == 2))
		
{
#line 1778 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
	binary_predicate *bp = RETRIEVE_POINTER_binary_predicate(pl->predicate);
	if (bp == R_equality) {
		int chk;
		for (chk=0; chk<=1; chk++) {
			pcalc_func *pf = pl->terms[chk].function;
			if ((pf) && (pf->fn_of.variable == var) &&
				(BinaryPredicates__write_optimised_loop_schema(&loop_schema, pf->bp))) {
				second_term = pl->terms[1-chk];
				parent_optimised = TRUE;
				proposition = Propositions__delete_atom(proposition, pl_prev);
				break;
			}
		}
	} else if ((pl->terms[0].variable == var) &&
		(BinaryPredicates__write_optimised_loop_schema(&loop_schema, bp))) {
		second_term = pl->terms[1];
		parent_optimised = TRUE;
		proposition = Propositions__delete_atom(proposition, pl_prev);
	}

}
#line 1758 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

}
#line 1743 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;
	}

}
#line 1693 "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w"
;

	if ((K) && (parent_optimised == FALSE)) { 
		if (CompileLoops__schema(&loop_schema, K) == FALSE) {
			if (pdef->rtp_iname == NULL)
				pdef->rtp_iname =
					Hierarchy__make_iname_in(RTP_HL, InterNames__location(pdef->ppd_iname));
			Calculus__Schemas__modify(&loop_schema, "if (IssueIterationRTP(%n))",
				pdef->rtp_iname);
		}
		proposition = Propositions__delete_atom(proposition, kind_position);
	}

	CompileSchemas__from_terms_in_void_context(&loop_schema, &var_term, &second_term);
	if (domain_K) {
		if (K == NULL) K = K_object;
		*domain_K = Kinds__weaken(K, K_object);
	}
	return proposition;
}

#line 51 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
void CompileBlocksAndLines__full_definition_body(int statement_count, parse_node *body,
	int allow_implied_newlines) {
	text_provenance last_loc = Provenance__nowhere();
	CompileBlocksAndLines__code_block(statement_count, body, TRUE, allow_implied_newlines, &last_loc);
	if (Provenance__is_somewhere(last_loc)) {
		last_loc = Provenance__nowhere();
		EmitCode__provenance(last_loc);
	}
}

#line 68 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
int CompileBlocksAndLines__code_block(int statement_count, parse_node *block, int top_level,
	int allow_implied_newlines, text_provenance *last_loc) {
	if (block) {
		if (Node__get_type(block) != CODE_BLOCK_NT) internal_error("not a code block");
		int saved_mult = s_value_uncached_NTM->multiplicitous;
		s_value_uncached_NTM->multiplicitous = TRUE;
		int block_size = 0, singleton = FALSE;
		for (parse_node *p = block->down; p; p = p->next) block_size++;
		if ((top_level == FALSE) && (block_size == 1)) singleton = TRUE;
		for (parse_node *p = block->down; p; p = p->next)
			statement_count =
				CompileBlocksAndLines__code_line(statement_count, p, singleton,
					allow_implied_newlines, last_loc);
		s_value_uncached_NTM->multiplicitous = saved_mult;
	}
	return statement_count;
}

#line 101 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
int compiling_single_line_block = FALSE;
int CompileBlocksAndLines__compiling_single_line_block(void) {
	return compiling_single_line_block;
}

#line 110 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
int CompileBlocksAndLines__code_line(int statement_count, parse_node *p, int as_singleton,
	int allow_implied_newlines, text_provenance *last_loc) {
	compiling_single_line_block = as_singleton;
	control_structure_phrase *csp = Node__get_control_structure_used(p);
	parse_node *to_compile = p;
	if (ControlStructures__opens_block(csp)) {
		CodeBlocks__beginning_block_phrase(csp);
		to_compile = p->down;
	}
	statement_count++;
	
{
#line 131 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (Wordings__nonempty(Node__get_text(to_compile))) {
		TEMPORARY_TEXT(C)
		WRITE_TO(C, "[%d: ", statement_count);
		TranscodeText__comment(C, Node__get_text(to_compile));
		WRITE_TO(C, "]");
		EmitCode__comment(C);
		DISCARD_TEXT(C)
	}

}
#line 120 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	
{
#line 141 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	source_location sl = Wordings__location(Node__get_text(to_compile));
	if (sl.file_of_origin) {
		TEMPORARY_TEXT(fname);
		WRITE_TO(fname, "%f", sl.file_of_origin->name);
		text_provenance loc = Provenance__at_file_and_line(fname, sl.line_number);
		DISCARD_TEXT(fname);
		if (Str__ne(loc.textual_filename, last_loc->textual_filename) || loc.line_number != last_loc->line_number) {
			*last_loc = loc;
			EmitCode__provenance(loc);
		}
	}

}
#line 121 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	int L = EmitCode__level();
	
{
#line 159 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (csp == say_CSP) {
		current_sentence = to_compile;
		
{
#line 171 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	for (parse_node *say_node = p->down, *prev_sn = NULL;
		say_node;
		prev_sn = say_node, say_node = say_node->next) {
		SParser__parse_say_term(say_node);
		parse_node *inv = InvocationLists__first_reading(say_node->down);
		if (inv) {
			if (prev_sn) {
				if ((Node__get_say_verb(inv)) ||
					(Node__get_say_adjective(inv)) ||
					((IDTypeData__is_a_say_phrase(Node__get_phrase_invoked(inv))) &&
						(Node__get_phrase_invoked(inv)->type_data.as_say.say_phrase_running_on)))
					Annotations__write_int(prev_sn, suppress_newlines_ANNOT, TRUE);
			}
		}
	}
	
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_number, Hierarchy__find(SAY__P_HL));
		EmitCode__val_number(1);
	EmitCode__up();
	CompileBlocksAndLines__verify_say_node_list(p->down);

}
#line 161 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	}

}
#line 123 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	
{
#line 199 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (Node__get_type(to_compile) == INVOCATION_LIST_SAY_NT) 
{
#line 209 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	int s = allow_implied_newlines;
	if (Annotations__read_int(to_compile, suppress_newlines_ANNOT))
		allow_implied_newlines = FALSE;
	CompileBlocksAndLines__evaluate_invocation(to_compile, TRUE, INTER_VOID_VHMODE,
		allow_implied_newlines);
	allow_implied_newlines = s;

}
#line 199 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if (csp == if_CSP) 
{
#line 274 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (p->down->next->next) EmitCode__inv(IFELSE_BIP);
	else EmitCode__inv(IF_BIP);
	EmitCode__down();
		current_sentence = to_compile;
		CompileBlocksAndLines__evaluate_invocation(to_compile, FALSE, INTER_VAL_VHMODE,
			allow_implied_newlines);

		EmitCode__code();
		EmitCode__down();
			CodeBlocks__open_code_block();
			statement_count = CompileBlocksAndLines__code_block(statement_count,
				p->down->next, FALSE, allow_implied_newlines, last_loc);
		if (p->down->next->next) {
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
			CodeBlocks__divide_code_block();
			statement_count = CompileBlocksAndLines__code_block(statement_count,
				p->down->next->next, FALSE, allow_implied_newlines, last_loc);
		}
			CodeBlocks__close_code_block();
		EmitCode__up();
	EmitCode__up();

}
#line 200 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if (csp == switch_CSP) 
{
#line 316 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	current_sentence = to_compile;
	CompileBlocksAndLines__evaluate_invocation(to_compile, FALSE, INTER_VOID_VHMODE,
		allow_implied_newlines);

	CodeBlocks__open_code_block();

	parse_node *switch_val = CodeBlocks__switch_value();
	kind *switch_kind = Specifications__to_kind(switch_val);
	if (switch_val == NULL) internal_error("no switch value");

	int downs = 0;
	local_variable *sw_lv = NULL;
	inter_symbol *sw_v = NULL;
	int pointery = FALSE;
	if (Kinds__Behaviour__uses_block_values(switch_kind)) pointery = TRUE;

	if (pointery) 
{
#line 414 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	sw_lv = LocalVariables__add_switch_value(K_value);
	sw_v = LocalVariables__declare(sw_lv);
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_symbol(K_value, sw_v);
		CompileValues__to_code_val_of_kind(switch_val, switch_kind);
	EmitCode__up();

}
#line 332 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else 
{
#line 464 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	EmitCode__inv(SWITCH_BIP);
	EmitCode__down();
		CompileValues__to_code_val_of_kind(switch_val, switch_kind);
		EmitCode__code();
		EmitCode__down();

}
#line 333 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

	int c = 0;
	for (parse_node *ow_node = p->down->next->next; ow_node; ow_node = ow_node->next, c++) {
		current_sentence = ow_node;
		CodeBlocks__divide_code_block();

		if (Node__get_control_structure_used(ow_node) == default_case_CSP) {
			if (pointery) 
{
#line 453 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	statement_count = CompileBlocksAndLines__code_block(statement_count, ow_node,
		FALSE, allow_implied_newlines, last_loc);

}
#line 341 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

			else 
{
#line 482 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	EmitCode__inv(DEFAULT_BIP);
	EmitCode__down();
		EmitCode__code();
		EmitCode__down();
			statement_count = CompileBlocksAndLines__code_block(statement_count,
				ow_node, FALSE, allow_implied_newlines, last_loc);
		EmitCode__up();
	EmitCode__up();

}
#line 342 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
		} else {
			if (Preform__parse_nt_against_word_range(s_type_expression_or_value_NTM, Node__get_text(ow_node), NULL, NULL)) {
				parse_node *case_spec = most_recent_result_p;
				case_spec = NonlocalVariables__substitute_constants(case_spec);
				Node__set_evaluation(ow_node, case_spec);
				if (Dash__check_value(case_spec, NULL) != NEVER_MATCH)
					
{
#line 364 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	kind *case_kind = Specifications__to_kind(case_spec);
	instance *I = Rvalues__to_object_instance(case_spec);
	if (I) case_kind = Instances__to_kind(I);
	LOGIF(MATCHING, "(h.3) switch kind is %u, case kind is %u\n", switch_kind, case_kind);
	if ((Node__get_kind_of_value(case_spec) == NULL) && (I == NULL)) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_kind(2, switch_kind);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CaseValueNonConstant));
		Problems__issue_problem_segment(
			"The case %1 is required to be a constant value, rather than "
			"something which has different values at different times: "
			"specifically, it has to be %2.");
		Problems__issue_problem_end();
		case_spec = Rvalues__new_nothing_object_constant();
	} else if (Kinds__compatible(case_kind, switch_kind) != ALWAYS_MATCH) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_kind(2, case_kind);
		Problems__quote_kind(3, switch_kind);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CaseValueMismatch));
		Problems__issue_problem_segment(
			"The case %1 has the wrong kind of value for the possibilities "
			"being chosen from: %2 instead of %3.");
		Problems__issue_problem_end();
		case_spec = Rvalues__new_nothing_object_constant();
	} else {
		if (pointery) 
{
#line 426 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	int final_flag = FALSE;
	if (ow_node->next == NULL) final_flag = TRUE;

	if (final_flag) EmitCode__inv(IF_BIP);
	else EmitCode__inv(IFELSE_BIP);
	EmitCode__down();
		LocalVariables__set_kind(sw_lv, switch_kind);
		parse_node *sw_v = Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, sw_lv);
		pcalc_prop *prop = Propositions__Abstract__to_set_relation(
			R_equality, NULL, sw_v, NULL, case_spec);
		TypecheckPropositions__type_check(prop,
			TypecheckPropositions__tc_no_problem_reporting());
		CompilePropositions__to_test_as_condition(NULL, prop);
		EmitCode__code();
		EmitCode__down();
			statement_count = CompileBlocksAndLines__code_block(statement_count,
				ow_node, FALSE, allow_implied_newlines, last_loc);
		if (final_flag == FALSE) {
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
		}
	downs += 2;

}
#line 389 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

		else 
{
#line 471 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	EmitCode__inv(CASE_BIP);
	EmitCode__down();
		CompileValues__to_code_val_of_kind(case_spec, switch_kind);
		EmitCode__code();
		EmitCode__down();
			statement_count = CompileBlocksAndLines__code_block(statement_count,
				ow_node, FALSE, allow_implied_newlines, last_loc);
		EmitCode__up();
	EmitCode__up();

}
#line 390 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	}

}
#line 349 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

				else
					
{
#line 538 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_CaseValueUnknown),
		"I don't recognise this case value",
		"that is, the value written after the '--'.");

}
#line 351 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
			} else {
				
{
#line 538 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_CaseValueUnknown),
		"I don't recognise this case value",
		"that is, the value written after the '--'.");

}
#line 353 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
			}
		}
	}

	if (pointery) 
{
#line 457 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	while (downs-- > 0) EmitCode__up();
	CodeBlocks__close_code_block();

}
#line 358 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else 
{
#line 492 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	EmitCode__up();
	CodeBlocks__close_code_block();
	EmitCode__up();

}
#line 359 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

	if (problem_count == 0) 
{
#line 499 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	for (parse_node *A = p->down->next->next; A; A = A->next) {
		int dup = FALSE;
		for (parse_node *B = A->next; B; B = B->next)
			if (Rvalues__compare_CONSTANT(
				Node__get_evaluation(A), Node__get_evaluation(B)))
					dup = TRUE;
		if (dup) {
			current_sentence = A;
			Problems__quote_source(1, A);
			Problems__quote_spec(2, Node__get_evaluation(A));
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_CaseValueDuplicated));
			Problems__issue_problem_segment(
				"The case %1 occurs more than once in this 'if' switch.");
			Problems__issue_problem_end();
		}
	}

}
#line 361 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

}
#line 201 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if ((csp != say_CSP) && (csp != instead_CSP)) {
		if (Preform__parse_nt_against_word_range(named_rulebook_outcome_NTM, Node__get_text(to_compile), NULL, NULL))
			
{
#line 217 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	current_sentence = to_compile;
	named_rulebook_outcome *nrbo = most_recent_result_p;
	id_body *being_compiled = Functions__defn_being_compiled();
	if (being_compiled) {
		if (ImperativeDefinitionFamilies__goes_in_rulebooks(being_compiled->head_of_defn)
			== FALSE) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(to_compile));
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_MisplacedRulebookOutcome2));
			Problems__issue_problem_segment(
				"You wrote %1, but this is a rulebook outcome which can only be used within "
				"rulebooks which recognise it. You've used it in a definition which isn't "
				"for use in rulebooks at all, so it must be wrong here.");
			Problems__issue_problem_end();
		}
	}
	rulebook *rb = NULL;
	if (RuleFamily__outcome_restrictions_waived() == FALSE)
		rb = FocusAndOutcome__rulebook_not_supporting(nrbo, Functions__defn_being_compiled());
	if (rb) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(to_compile));
		Problems__quote_wording(3, rb->primary_name);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_MisplacedRulebookOutcome));
		Problems__issue_problem_segment(
			"You wrote %1, but this is a rulebook outcome which can only be used within "
			"rulebooks which recognise it. You've used it in a rule which has to be listed "
			"in the '%3' rulebook, where '%2' doesn't have a meaning.");
		Problems__issue_problem_end();
	}
	RTRulebooks__compile_outcome(nrbo);

}
#line 204 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

		else 
{
#line 518 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	current_sentence = to_compile;
	CompileBlocksAndLines__evaluate_invocation(to_compile, FALSE, INTER_VOID_VHMODE,
		allow_implied_newlines);

}
#line 205 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	}

}
#line 124 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	
{
#line 525 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (csp == if_CSP) 
{
#line 532 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	;

}
#line 525 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if (csp == switch_CSP) 
{
#line 535 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	;

}
#line 526 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if (csp == say_CSP) 
{
#line 546 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	statement_count = CompileBlocksAndLines__code_block(statement_count, p,
		FALSE, allow_implied_newlines, last_loc);

	TEMPORARY_TEXT(SAYL)
	WRITE_TO(SAYL, ".");
	JumpLabels__write(SAYL, TL_IS_6506);
	EmitCode__place_label(EmitCode__reserve_label(SAYL));
	DISCARD_TEXT(SAYL)

	JumpLabels__read_counter(TL_IS_6507, 1);

	TEMPORARY_TEXT(SAYXL)
	WRITE_TO(SAYXL, ".");
	JumpLabels__write(SAYXL, TL_IS_6508);
	EmitCode__place_label(EmitCode__reserve_label(SAYXL));
	DISCARD_TEXT(SAYXL)

	JumpLabels__read_counter(TL_IS_6509, 1);

}
#line 527 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if (csp == instead_CSP) 
{
#line 566 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	EmitCode__rtrue();

}
#line 528 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if (ControlStructures__opens_block(csp)) 
{
#line 569 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	CodeBlocks__open_code_block();
	statement_count = CompileBlocksAndLines__code_block(statement_count, p->down->next,
		FALSE, allow_implied_newlines, last_loc);
	while (EmitCode__level() > L) EmitCode__up();
	CodeBlocks__close_code_block();

}
#line 529 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

}
#line 125 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	compiling_single_line_block = FALSE;
	return statement_count;
}

#line 578 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
void CompileBlocksAndLines__compile_a_now(wording XW) {
	parse_node *cs = NULL;
	if (Preform__parse_nt_against_word_range(s_condition_NTM, XW, NULL, NULL)) cs = most_recent_result_p; else cs = Specifications__new_UNKNOWN(XW);
	LOGIF(MATCHING, "Now cond is $T\n", cs);
	int rv = Dash__check_condition(cs);
	LOGIF(MATCHING, "After Dash, it's $T\n", cs);

	if (Node__is(cs, TEST_PROPOSITION_NT)) {
		if (rv != NEVER_MATCH) {
			pcalc_prop *prop = Specifications__to_proposition(cs);
			if (prop) CompilePropositions__to_make_true(prop);
		}
	} else if (Specifications__is_condition(cs))
		
{
#line 596 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(cs));
	if (Node__is(cs, TEST_VALUE_NT)) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadNow1));
		Problems__issue_problem_segment(
			"You wrote %1, but although '%2' is a condition which it is legal to test "
			"with 'if', 'when', and so forth, it is not something I can arrange to happen "
			"on request. Whether it is true or not depends on current circumstances: so "
			"to make it true, you will need to adjust those circumstances.");
		Problems__issue_problem_end();
	} else if (Node__is(cs, LOGICAL_AND_NT)) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadNow2));
		Problems__issue_problem_segment(
			"You wrote %1, but 'now' does not work with the condition '%2' because it can "
			"only make one wish come true at a time: so it doesn't like the 'and'. Try "
			"rewriting as two 'now's in a row?");
		Problems__issue_problem_end();
	} else {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadNow3));
		Problems__issue_problem_segment(
			"You wrote %1, but '%2'	isn't the sort of condition which can be made to be "
			"true, in the way that 'the ball is on the table' can be made true with a "
			"straightforward movement of one object (the ball).");
		Problems__issue_problem_end();
	}

}
#line 591 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if (rv != NEVER_MATCH) 
{
#line 623 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	LOG("$T\n", current_sentence);
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(cs));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(BelievedImpossible));
	Problems__issue_problem_segment(
		"You wrote %1, but '%2'	isn't a condition, so I can't see how to make it true "
		"from here on.");
	Problems__issue_problem_end();

}
#line 592 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
}

#line 637 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
void CompileBlocksAndLines__evaluate_invocation(parse_node *p, int already_parsed,
	int vhm, int allow_implied_newlines) {
	int initial_problem_count = problem_count;

	LOGIF(EXPRESSIONS, "\n-- -- Evaluating <%W> -- --\n", Node__get_text(p));

	LOGIF(EXPRESSIONS, "(a) Parsing:\n");
	if (already_parsed) {
		parse_node *inv = InvocationLists__first_reading(p->down);
		if ((inv) &&
			(Node__get_phrase_invoked(inv)) &&
			(IDTypeData__is_a_say_phrase(Node__get_phrase_invoked(inv))) &&
			(Node__get_phrase_invoked(inv)->type_data.as_say.say_control_structure == NO_SAY_CS)) {
			EmitCode__call(Hierarchy__find(PARACONTENT_HL));
		}
	} else {
		SParser__parse_void_phrase(p);
	}

	if (initial_problem_count == problem_count) {
		LOGIF(EXPRESSIONS, "(b) Type checking:\n$E", p->down);
		Dash__check_invl(p);
	}

	if (initial_problem_count == problem_count) {
		LOGIF(EXPRESSIONS, "(c) Compilation:\n$E", p->down);
		value_holster VH = Holsters__new(vhm);
		CompileInvocations__list(&VH, p->down, Node__get_text(p), allow_implied_newlines);
	}

	if (initial_problem_count == problem_count) {
		LOGIF(EXPRESSIONS, "-- -- Completed -- --\n");
	} else {
		LOGIF(EXPRESSIONS, "-- -- Failed -- --\n");
	}
}

#line 699 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
void CompileBlocksAndLines__verify_say_node_list(parse_node *say_node_list) {
	int problem_issued = FALSE;
	int it_was_not_worth_adding = TextSubstitutions__is_it_worth_adding();
	TextSubstitutions__it_is_not_worth_adding();

	int SSP_sp = 0;
	int SSP_stack[MAX_COMPLEX_SAY_DEPTH];
	int SSP_stack_otherwised[MAX_COMPLEX_SAY_DEPTH];
	parse_node *SSP_invocations[MAX_COMPLEX_SAY_DEPTH];
	int say_if_nesting = 0;

	for (parse_node *say_node = say_node_list; say_node; say_node = say_node->next) {
		parse_node *invl = say_node->down;
		if (invl) {
			parse_node *inv;
			LOOP_THROUGH_INVOCATION_LIST(inv, invl) {
				id_body *idb = Node__get_phrase_invoked(inv);
				if ((Node__get_phrase_invoked(inv)) &&
					(IDTypeData__is_a_say_phrase(idb)))
					
{
#line 734 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	int say_cs, ssp_tok, ssp_ctok, ssp_pos;
	IDTypeData__get_say_data(&(idb->type_data.as_say), &say_cs, &ssp_tok, &ssp_ctok, &ssp_pos);

	if (ssp_pos == SSP_START) 
{
#line 747 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (SSP_sp >= MAX_COMPLEX_SAY_DEPTH) {
		
{
#line 847 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_SayOverComplex),
			"this is too complex a text substitution",
			"and needs to be simplified. You might find it helpful to define a new text "
			"substitution of your own ('To say fiddly details: ...') and then use it "
			"in this text by including the '[fiddly details]'.");
		problem_issued = TRUE;
	}

}
#line 748 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	} else {
		SSP_invocations[SSP_sp] = inv;
		SSP_stack_otherwised[SSP_sp] = FALSE;
		SSP_stack[SSP_sp++] = ssp_tok;
	}

}
#line 737 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	if (ssp_pos == SSP_MIDDLE) 
{
#line 756 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if ((SSP_sp > 0) && (SSP_stack[SSP_sp-1] != -1) &&
		(compare_words(SSP_stack[SSP_sp-1], ssp_tok))) {
		Annotations__write_int(SSP_invocations[SSP_sp-1], ssp_segment_count_ANNOT,
			Annotations__read_int(SSP_invocations[SSP_sp-1], ssp_segment_count_ANNOT)+1);
		Annotations__write_int(inv, ssp_segment_count_ANNOT,
			Annotations__read_int(SSP_invocations[SSP_sp-1], ssp_segment_count_ANNOT));
	} else 
{
#line 805 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(inv));
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ComplicatedSayStructure));
		Problems__issue_problem_segment(
			"In the text at %1, the text substitution '[%2]' ought to occur as the "
			"middle part of its construction, but it appears to be on its own.");
		CompileBlocksAndLines__add_say_construction_to_error(ssp_tok);
		Problems__issue_problem_end();
		problem_issued = TRUE;
	}

}
#line 762 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

}
#line 738 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	if (ssp_pos == SSP_END) 
{
#line 765 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if ((SSP_sp > 0) && (SSP_stack[SSP_sp-1] != -1) &&
		(compare_words(SSP_stack[SSP_sp-1], ssp_tok))) {
		Annotations__write_int(SSP_invocations[SSP_sp-1], ssp_segment_count_ANNOT,
			Annotations__read_int(SSP_invocations[SSP_sp-1], ssp_segment_count_ANNOT)+1);
		Annotations__write_int(SSP_invocations[SSP_sp-1], ssp_closing_segment_wn_ANNOT, ssp_ctok);
		Annotations__write_int(inv, ssp_segment_count_ANNOT,
			Annotations__read_int(SSP_invocations[SSP_sp-1], ssp_segment_count_ANNOT));
		SSP_sp--;
	} else 
{
#line 819 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(inv));
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ComplicatedSayStructure2));
		Problems__issue_problem_segment(
			"In the text at %1, the text substitution '[%2]' ought to occur as the "
			"ending part of its construction, but it appears to be on its own.");
		CompileBlocksAndLines__add_say_construction_to_error(ssp_tok);
		Problems__issue_problem_end();
		problem_issued = TRUE;
	}

}
#line 773 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

}
#line 739 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

	if (say_cs == IF_SAY_CS) 
{
#line 776 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (say_if_nesting == 0) {
		say_if_nesting++;
		SSP_invocations[SSP_sp] = NULL;
		SSP_stack_otherwised[SSP_sp] = FALSE;
		SSP_stack[SSP_sp++] = -1;
	} else 
{
#line 833 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_SayIfNested),
			"a second '[if ...]' text substitution occurs inside an existing one",
			"which makes this text too complicated. While a single text can contain "
			"more than one '[if ...]', this can only happen if the old if is finished "
			"with an '[end if]' or the new one is written '[otherwise if]'. If you "
			"need more complicated variety than this allows, the best approach is "
			"to define a new text substitution of your own ('To say fiddly details: "
			"...') and then use it in this text by including the '[fiddly details]'.");
		problem_issued = TRUE;
	}

}
#line 781 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

}
#line 741 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	if ((say_cs == OTHERWISE_SAY_CS) || (say_cs == OTHERWISE_IF_SAY_CS))
		
{
#line 784 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (say_if_nesting == 0)
		
{
#line 858 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_SayOtherwiseWithoutIf),
			"an '[otherwise]' text substitution occurs where there appears to be no "
			"[if ...]",
			"which doesn't make sense - there is nothing for it to be otherwise to.");
		problem_issued = TRUE;
	}

}
#line 785 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if (SSP_sp > 0) {
		if (SSP_stack[SSP_sp-1] != -1)
			
{
#line 868 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(inv));
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ComplicatedSayStructure5));
		Problems__issue_problem_segment(
			"In the text at %1, the '[%2]' ought to occur inside an [if ...], but is cut "
			"off because it has been interleaved with a complicated say construction.");
		CompileBlocksAndLines__add_say_construction_to_error(SSP_stack[SSP_sp-1]);
		Problems__issue_problem_end();
		problem_issued = TRUE;
	}

}
#line 788 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
		if (SSP_stack_otherwised[SSP_sp-1])
			
{
#line 882 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TwoSayOtherwises),
			"there's already an (unconditional) \"[otherwise]\" or \"[else]\" in this "
			"text substitution",
			"so it doesn't make sense to follow that with a further one.");
		problem_issued = TRUE;
	}

}
#line 790 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

		if (say_cs == OTHERWISE_SAY_CS) SSP_stack_otherwised[SSP_sp-1] = TRUE;
	}

}
#line 743 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
	if (say_cs == END_IF_SAY_CS) 
{
#line 795 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (say_if_nesting == 0)
		
{
#line 892 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_SayEndIfWithoutSayIf),
			"an '[end if]' text substitution occurs where there appears to be no "
			"[if ...]",
			"which doesn't make sense - there is nothing for it to end.");
		problem_issued = TRUE;
	}

}
#line 796 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else if ((SSP_sp > 0) && (SSP_stack[SSP_sp-1] != -1))
		
{
#line 902 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, Node__get_text(inv));
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ComplicatedSayStructure4));
		Problems__issue_problem_segment(
			"In the text at %1, the '[%2]' is cut off from its [if ...], because it "
			"has been interleaved with a complicated say construction.");
		CompileBlocksAndLines__add_say_construction_to_error(SSP_stack[SSP_sp-1]);
		Problems__issue_problem_end();
		problem_issued = TRUE;
	}

}
#line 798 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"

	else {
		say_if_nesting--;
		SSP_sp--;
	}

}
#line 744 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;

}
#line 718 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
			}
		}
	}
	if (SSP_sp > 0) {
		if ((SSP_sp == 1) && (SSP_stack[0] == -1)) {
			
		} else {
			
{
#line 916 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
	if (problem_issued == FALSE) {
		parse_node *stinv = NULL;
		int i, ssp_tok = -1;
		for (i=0; i<SSP_sp; i++)
			if (SSP_invocations[i]) {
				stinv = SSP_invocations[i];
				ssp_tok = SSP_stack[i];
			}
		if (stinv) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, Node__get_text(stinv));
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_ComplicatedSayStructure3));
			Problems__issue_problem_segment(
				"In the text at %1, the text substitution '[%2]' seems to start a "
				"complicated say construction, but it doesn't have a matching end.");
			if (ssp_tok >= 0) CompileBlocksAndLines__add_say_construction_to_error(ssp_tok);
			Problems__issue_problem_end();
			problem_issued = TRUE;
		}
	}

}
#line 726 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
;
		}
	}
	if (it_was_not_worth_adding) TextSubstitutions__it_is_not_worth_adding();
	else TextSubstitutions__it_is_worth_adding();
}

#line 941 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
void CompileBlocksAndLines__add_say_construction_to_error(int ssp_tok) {
	Problems__issue_problem_segment(" %P(The construction I'm thinking of is '");
	CompileBlocksAndLines__add_scte_list(ssp_tok, SSP_START);
	Problems__issue_problem_segment(" ... ");
	CompileBlocksAndLines__add_scte_list(ssp_tok, SSP_MIDDLE);
	Problems__issue_problem_segment(" ... ");
	CompileBlocksAndLines__add_scte_list(ssp_tok, SSP_END);
	Problems__issue_problem_segment("'.)");
}

#line 951 "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w"
void CompileBlocksAndLines__add_scte_list(int ssp_tok, int list_pos) {
	id_body *idb; int ct = 0;
	LOOP_OVER(idb, id_body) {
		wording W;
		if (IDTypeData__ssp_matches(&(idb->type_data), ssp_tok, list_pos, &W)) {
			Problems__quote_wording(3, W);
			if (ct++ == 0) Problems__issue_problem_segment("[%3]");
			else Problems__issue_problem_segment("/[%3]");
		}
	}
}

#line 11 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
void CompileInvocations__list(value_holster *VH, parse_node *invl, wording W,
		int allow_implied_newlines) {
	
{
#line 34 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	int no_proven = 0, no_unproven = 0, common_token_count = -1, noncanonical = FALSE;
	parse_node *inv;
	LOOP_THROUGH_INVOCATION_LIST(inv, invl) {
		int N = Invocations__get_no_tokens(inv);
		if (common_token_count == -1) common_token_count = N;
		else if (common_token_count != N) noncanonical = TRUE;
		if (Invocations__is_marked_unproven(inv)) {
			no_unproven++;
			if (no_proven > 0) noncanonical = TRUE;
		} else {
			no_proven++;
			if (no_proven > 1) noncanonical = TRUE;
		}
	}
	if (noncanonical) {
		LOOP_THROUGH_INVOCATION_LIST(inv, invl) LOG("$e\n", inv);
		internal_error("invocation list not in canonical form");
	}

}
#line 13 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	
{
#line 57 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	if (VH->vhmode_wanted == INTER_VAL_VHMODE) VH->vhmode_provided = INTER_VAL_VHMODE;
	else VH->vhmode_provided = INTER_VOID_VHMODE;

}
#line 14 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;

	if (InvocationLists__length(invl) > 0) {
		LOGIF(MATCHING, "Compiling from %d invocation(s)\n", InvocationLists__length(invl));
		source_location sl = Lexer__word_location(Wordings__first_wn(W));
		parse_node *first_inv = InvocationLists__first_reading(invl);
		
{
#line 68 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	if (Invocations__is_marked_unproven(first_inv)) {
		
{
#line 84 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	id_body *idb = Node__get_phrase_invoked(first_inv);

	int void_mode = FALSE;
	if (idb->type_data.manner_of_return == DECIDES_NOTHING_MOR) void_mode = TRUE;
	
{
#line 161 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	int N = Invocations__get_no_tokens(first_inv); 
	nonlocal_variable *formal_vars[1000];
	inter_name *formal_var_inames[1000];
	for (int i=0; i<N; i++) {
		formal_vars[i] = TemporaryVariables__formal_parameter(i);
		formal_var_inames[i] = TemporaryVariables__iname_of_formal_parameter(i);
	}
	int total = TemporaryVariables__claim_formal_parameters(N);
	Frames__need_at_least_this_many_formals(total); 
	if (void_mode) 
{
#line 175 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	for (int i=0; i<N; i++)
		
{
#line 255 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, formal_var_inames[i]);
		if (idb->type_data.token_sequence[i].construct == KIND_NAME_IDTC) {
			EmitCode__val_number(0);
		} else {
			parse_node *value =
				Invocations__get_token_as_parsed(first_inv, i);
			kind *to_be_used_as = Specifications__to_kind(
				idb->type_data.token_sequence[i].to_match);
			CompileValues__to_fresh_code_val_of_kind(value, to_be_used_as);
		}
	EmitCode__up();

}
#line 176 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	int pos = 0, if_depth = 0;
	parse_node *inv, *last_inv = NULL;
	LOOP_THROUGH_INVOCATION_LIST(inv, invl) {
		LOGIF(MATCHING, "RC%d: $e\n", pos, inv); pos++;
		last_inv = inv;
		if (if_depth > 0) {
			EmitCode__up();
			EmitCode__code();
			EmitCode__down();
		}
		tokens_packet tokens = CompileInvocations__new_tokens_packet(inv);
		
{
#line 270 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	for (int i=0; i<tokens.tokens_count; i++) {
		nonlocal_variable *nlv = formal_vars[i];
		NonlocalVariables__set_kind(nlv, tokens.token_kinds[i]);
		tokens.token_vals[i] = Lvalues__new_actual_NONLOCAL_VARIABLE(nlv);
	}

}
#line 188 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
		if (Invocations__is_marked_unproven(inv)) {
			EmitCode__inv(IFELSE_BIP);
			EmitCode__down();
			
{
#line 214 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	int check_needed = 0;
	for (int i=0; i<Invocations__get_no_tokens(inv); i++) {
		parse_node *check_against = Invocations__get_token_check_to_do(inv, i);
		if (check_against) check_needed++;
	}
	int check_count = 0;
	for (int i=0; i<Invocations__get_no_tokens(inv); i++) {
		parse_node *check_against = Invocations__get_token_check_to_do(inv, i);
		if (check_against) {
			check_count++;
			if (check_count < check_needed) {
				EmitCode__inv(AND_BIP);
				EmitCode__down();
			}
			
{
#line 238 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	nonlocal_variable *nlv = formal_vars[i];
	parse_node *spec = Lvalues__new_actual_NONLOCAL_VARIABLE(nlv);
	if (Specifications__is_description(check_against)) {
		CompilePropositions__to_test_if_variable_matches(spec, check_against);
	} else if (Specifications__is_value(check_against)) {
		pcalc_prop *prop = Propositions__Abstract__to_set_relation(R_equality,
			NULL, spec, NULL, check_against);
		CompilePropositions__to_test_as_condition(NULL, prop);
	} else {
		LOG("Error on: $T", check_against);
		internal_error("bad check-against in runtime type check");
	}

}
#line 228 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
		}
	}
	if (check_count == 0) internal_error("this should not be marked unproven");
	for (int i = 1; i <= check_count - 1; i++) EmitCode__up();

}
#line 192 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
			EmitCode__code();
			EmitCode__down();
			if_depth++;
		}
		CompileInvocations__single(VH, inv, &sl, &tokens, allow_implied_newlines);
	}
	if (Invocations__is_marked_unproven(last_inv)) {
		EmitCode__up();
		EmitCode__code();
		EmitCode__down();
		
{
#line 277 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	EmitCode__call(Hierarchy__find(ARGUMENTTYPEFAILED_HL));
	EmitCode__down();
		EmitCode__val_number((inter_ti) sl.line_number);
		inform_extension *E = Extensions__corresponding_to(sl.file_of_origin);
		if (E) EmitCode__val_number((inter_ti) E->allocation_id + 1);
	EmitCode__up();

}
#line 203 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	}
	while (if_depth > 0) {
		EmitCode__up(); EmitCode__up();
		if_depth--;
	}

}
#line 170 "inform7/imperative-module/Chapter 5/Compile Invocations.w"

	else 
{
#line 297 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	EmitCode__inv(TERNARYSEQUENTIAL_BIP);
	EmitCode__down();
		
		
{
#line 324 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	int L = EmitCode__level();
	for (int i = N-1; i >= 0; i--) {
		if (i > 0) { EmitCode__inv(PLUS_BIP); EmitCode__down(); }
		
{
#line 255 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_value, formal_var_inames[i]);
		if (idb->type_data.token_sequence[i].construct == KIND_NAME_IDTC) {
			EmitCode__val_number(0);
		} else {
			parse_node *value =
				Invocations__get_token_as_parsed(first_inv, i);
			kind *to_be_used_as = Specifications__to_kind(
				idb->type_data.token_sequence[i].to_match);
			CompileValues__to_fresh_code_val_of_kind(value, to_be_used_as);
		}
	EmitCode__up();

}
#line 327 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	}
	for (int i = N-1; i >= 0; i--) {
		if (i > 0) EmitCode__up();
	}
	if (L != EmitCode__level()) internal_error("misimplemented");

}
#line 300 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
		
		
{
#line 367 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	int L = EmitCode__level();
	int number_unproven = 0, last_is_unproven = TRUE;
	parse_node *inv;
	LOOP_THROUGH_INVOCATION_LIST(inv, invl)
		if (Invocations__is_marked_unproven(inv)) number_unproven++;
		else last_is_unproven = FALSE;
	if (last_is_unproven) {
		EmitCode__inv(OR_BIP);
		EmitCode__down();
	}
	
{
#line 385 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	int L = EmitCode__level();
	int pos = 0;
	LOOP_THROUGH_INVOCATION_LIST(inv, invl) {
		LOGIF(MATCHING, "RC%d: $e\n", pos, inv); pos++;
		if (pos < InvocationLists__length(invl)) {
			EmitCode__inv(OR_BIP);
			EmitCode__down();
		}
		tokens_packet tokens = CompileInvocations__new_tokens_packet(inv);
		
{
#line 270 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	for (int i=0; i<tokens.tokens_count; i++) {
		nonlocal_variable *nlv = formal_vars[i];
		NonlocalVariables__set_kind(nlv, tokens.token_kinds[i]);
		tokens.token_vals[i] = Lvalues__new_actual_NONLOCAL_VARIABLE(nlv);
	}

}
#line 394 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
		
{
#line 402 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	int L = EmitCode__level();
	int ands_made = 0;
	
{
#line 418 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	if (Invocations__is_marked_unproven(inv)) {
		int checks_made = 0;
		for (int i=0; i<Invocations__get_no_tokens(inv); i++) {
			parse_node *check_against = Invocations__get_token_check_to_do(inv, i);
			if (check_against) {
				EmitCode__inv(AND_BIP);
				EmitCode__down(); ands_made++;
				
{
#line 238 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	nonlocal_variable *nlv = formal_vars[i];
	parse_node *spec = Lvalues__new_actual_NONLOCAL_VARIABLE(nlv);
	if (Specifications__is_description(check_against)) {
		CompilePropositions__to_test_if_variable_matches(spec, check_against);
	} else if (Specifications__is_value(check_against)) {
		pcalc_prop *prop = Propositions__Abstract__to_set_relation(R_equality,
			NULL, spec, NULL, check_against);
		CompilePropositions__to_test_as_condition(NULL, prop);
	} else {
		LOG("Error on: $T", check_against);
		internal_error("bad check-against in runtime type check");
	}

}
#line 425 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
				checks_made++;
			}
		}
		if (checks_made == 0) internal_error("this should not be marked unproven");
	}

}
#line 404 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	EmitCode__inv(BITWISEOR_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(FORMAL_RV_HL));
			CompileInvocations__single(VH, inv, &sl, &tokens, allow_implied_newlines);
		EmitCode__up();
		EmitCode__val_number(1);
	EmitCode__up();
	for (int i=0; i<ands_made; i++) EmitCode__up();
	if (L != EmitCode__level()) internal_error("misimplemented");

}
#line 395 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	}
	for (int i = 1; i <= InvocationLists__length(invl) - 1; i++)
		EmitCode__up();
	if (L != EmitCode__level()) internal_error("misimplemented");

}
#line 377 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	if (last_is_unproven) {
		
{
#line 277 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	EmitCode__call(Hierarchy__find(ARGUMENTTYPEFAILED_HL));
	EmitCode__down();
		EmitCode__val_number((inter_ti) sl.line_number);
		inform_extension *E = Extensions__corresponding_to(sl.file_of_origin);
		if (E) EmitCode__val_number((inter_ti) E->allocation_id + 1);
	EmitCode__up();

}
#line 379 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
		EmitCode__up();
	}
	if (L != EmitCode__level()) internal_error("misimplemented");

}
#line 302 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
		
		EmitCode__val_iname(K_value, Hierarchy__find(FORMAL_RV_HL));
	EmitCode__up();

}
#line 171 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	TemporaryVariables__release_formal_parameters(N);

}
#line 88 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;

}
#line 69 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	} else {
		tokens_packet tokens = CompileInvocations__new_tokens_packet(first_inv);
		CompileInvocations__single(VH, first_inv, &sl, &tokens, allow_implied_newlines);
	}

}
#line 20 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	}
}

#line 435 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
void CompileInvocations__single(value_holster *VH, parse_node *inv,
	source_location *where_from, tokens_packet *tokens, int allow_implied_newlines) {
	LOGIF(MATCHING, "Compiling single invocation: $e\n", inv);
	if (Node__get_say_verb(inv)) {
		RTVerbs__ConjugateVerb_invoke_emit(
			Node__get_say_verb(inv),
			Node__get_modal_verb(inv),
			Annotations__read_int(inv, say_verb_negated_ANNOT));
	} else if (Node__get_say_adjective(inv)) {
		RTAdjectives__invoke(Node__get_say_adjective(inv));
	} else {
		
{
#line 455 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	int manner_of_return = DONT_KNOW_MOR;
	int save_self = FALSE;
	if (Invocations__is_marked_to_save_self(inv)) save_self = TRUE;

	if (save_self) {
		EmitCode__inv(PUSH_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(SELF_HL));
		EmitCode__up();
	}

	
{
#line 519 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	id_body *idb = Node__get_phrase_invoked(inv);
	if (IDTypeData__invoked_inline(idb))
		manner_of_return =
			CSIInline__csi_inline(VH, inv, where_from, tokens);
	else
		CallingFunctions__csi_by_call(VH, inv, where_from, tokens);

}
#line 466 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	
{
#line 541 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	if (IDTypeData__is_a_say_phrase(Node__get_phrase_invoked(inv))) {
		if ((Node__get_phrase_invoked(inv)->type_data.as_say.say_phrase_running_on == FALSE) &&
			(allow_implied_newlines) &&
			(tokens->tokens_count > 0) &&
			(Rvalues__is_CONSTANT_of_kind(tokens->token_vals[0], K_text)) &&
			(Word__text_ending_sentence(
				Wordings__first_wn(Node__get_text(tokens->token_vals[0]))))) {
			EmitCode__inv(PRINT_BIP);
			EmitCode__down();
				EmitCode__val_text(TL_IS_6510);
			EmitCode__up();
		}
	}

}
#line 467 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;

	if (save_self) {
		EmitCode__inv(PULL_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SELF_HL));
		EmitCode__up();
	}

	if (manner_of_return != DONT_KNOW_MOR)
		LOGIF(MATCHING, "Single invocation return manner: %d\n", manner_of_return);
	if ((Functions__defn_being_compiled()) && (manner_of_return != DONT_KNOW_MOR))
		
{
#line 486 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
	id_body *current_idb = Functions__defn_being_compiled();
	int manner_expected = current_idb->type_data.manner_of_return;
	if ((manner_of_return != manner_expected) &&
		(manner_expected != DECIDES_NOTHING_AND_RETURNS_MOR)) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_text(2,
			IDTypeData__describe_manner_of_return(manner_of_return, NULL, NULL));
		kind *K = NULL;
		Problems__quote_text(3,
			IDTypeData__describe_manner_of_return(manner_expected,
				&(current_idb->type_data), &K));
		if (K) Problems__quote_kind(4, K);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_WrongEndToPhrase));
		if (K)
			Problems__issue_problem_segment(
				"The line %1 seems to be a way that the phrase you're defining can come "
				"to an end, with %2, but it should always end up with a phrase to "
				"decide %4.");
		else
			Problems__issue_problem_segment(
				"The line %1 seems to be a way that the phrase you're defining can come "
				"to an end, with %2, but it should always end up with %3.");
		Problems__issue_problem_end();
	}

}
#line 479 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;

}
#line 446 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
;
	}
}

#line 586 "inform7/imperative-module/Chapter 5/Compile Invocations.w"
tokens_packet CompileInvocations__new_tokens_packet(parse_node *inv) {
	id_body *idb = Node__get_phrase_invoked(inv);
	tokens_packet tokens;
	tokens.tokens_count = Invocations__get_no_tokens_needed(inv);
	for (int i=0; i<tokens.tokens_count; i++) {
		parse_node *val = Invocations__get_token_as_parsed(inv, i);
		kind *K = Specifications__to_kind(idb->type_data.token_sequence[i].to_match);
		if ((IDTypeData__invoked_inline(idb) == FALSE) &&
			(Kinds__Behaviour__definite(K) == FALSE))
			tokens.token_kinds[i] = Specifications__to_kind(val);
		else
			tokens.token_kinds[i] = K;
		if (idb->type_data.token_sequence[i].construct == KIND_NAME_IDTC)
			tokens.token_vals[i] = Rvalues__new_nothing_object_constant();
		else
			tokens.token_vals[i] = val;
	}
	kind *return_kind = Node__get_kind_resulting(inv);
	if ((return_kind == NULL) && (idb)) return_kind = idb->type_data.return_kind;
	tokens.fn_kind =
		Kinds__function_kind(tokens.tokens_count, tokens.token_kinds, return_kind);
	return tokens;
}

#line 8 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
void CallingFunctions__csi_by_call(value_holster *VH, parse_node *inv,
	source_location *where_from, tokens_packet *tokens) {

	id_body *idb = Node__get_phrase_invoked(inv);

	inter_name *IS = PhraseRequests__complex_request(idb, tokens->fn_kind,
		Node__get_kind_variable_declarations(inv), Node__get_text(inv));
	LOGIF(MATCHING, "Calling function %n with kind %u from $e\n", IS,
		tokens->fn_kind, inv);

	int options_supplied = Invocations__get_phrase_options_bitmap(inv);
	if (Node__get_phrase_options_invoked(inv) == NULL) options_supplied = -1;

	if (VH->vhmode_wanted == INTER_VAL_VHMODE) VH->vhmode_provided = INTER_VAL_VHMODE;
	else VH->vhmode_provided = INTER_VOID_VHMODE;
	CallingFunctions__direct_function_call(tokens, IS, options_supplied);
}

#line 31 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
void CallingFunctions__direct_function_call(tokens_packet *tokens, inter_name *identifier,
	int phrase_options) {
	kind *return_kind = NULL;
	
{
#line 43 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
	kind *K = tokens->fn_kind;
	if (Kinds__get_construct(K) != CON_phrase) internal_error("no function kind");
	Kinds__binary_construction_material(K, NULL, &return_kind);

}
#line 34 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
;

	EmitCode__call(identifier);
	EmitCode__down();
		
{
#line 52 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
	if (Kinds__Behaviour__uses_block_values(return_kind))
		Frames__emit_new_local_value(return_kind);
	for (int k=0; k<tokens->tokens_count; k++)
		CompileValues__to_fresh_code_val_of_kind(tokens->token_vals[k], tokens->token_kinds[k]);
	if (phrase_options != -1)
		EmitCode__val_number((inter_ti) phrase_options);

}
#line 38 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
;
	EmitCode__up();
}

#line 64 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
void CallingFunctions__indirect_function_call(tokens_packet *tokens,
	parse_node *indirect_spec, int lookup_flag) {
	kind *return_kind = NULL;
	
{
#line 43 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
	kind *K = tokens->fn_kind;
	if (Kinds__get_construct(K) != CON_phrase) internal_error("no function kind");
	Kinds__binary_construction_material(K, NULL, &return_kind);

}
#line 67 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
;

	int arity = tokens->tokens_count;
	if (Kinds__Behaviour__uses_block_values(return_kind)) arity++;
	inter_ti BIP = Primitives__BIP_for_indirect_call_returning_value(arity);
	EmitCode__inv(BIP);
	EmitCode__down();
	if (lookup_flag) {
		EmitCode__inv(LOOKUP_BIP);
		EmitCode__down();
			CompileValues__to_code_val(indirect_spec);
			EmitCode__val_number(1);
		EmitCode__up();
	} else {
		CompileValues__to_code_val(indirect_spec);
	}
	int phrase_options = -1;
	
{
#line 52 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
	if (Kinds__Behaviour__uses_block_values(return_kind))
		Frames__emit_new_local_value(return_kind);
	for (int k=0; k<tokens->tokens_count; k++)
		CompileValues__to_fresh_code_val_of_kind(tokens->token_vals[k], tokens->token_kinds[k]);
	if (phrase_options != -1)
		EmitCode__val_number((inter_ti) phrase_options);

}
#line 84 "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w"
;
	EmitCode__up();
}

#line 70 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
int CSIInline__csi_inline(value_holster *VH, parse_node *inv, source_location *where_from,
	tokens_packet *tokens) {
	if (VH->vhmode_wanted == INTER_VAL_VHMODE) VH->vhmode_provided = INTER_VAL_VHMODE;
	else VH->vhmode_provided = INTER_VOID_VHMODE;
	csi_state CSIS;
	id_body *idb = Node__get_phrase_invoked(inv);
	
{
#line 100 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	CSIS.where_from = where_from;
	CSIS.VH = *VH; 
	CSIS.idb = idb;
	CSIS.inv = inv;
	CSIS.tokens = tokens;
	for (int i=0; i<10; i++) CSIS.my_vars[i] = NULL;

}
#line 76 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	
{
#line 140 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	for (int i=0; i<Invocations__get_no_tokens(inv); i++) {
		parse_node *val = tokens->token_vals[i];
		kind *K = Invocations__get_token_variable_kind(inv, i);
		if (K) {
			if (K->construct == CON_INTERMEDIATE) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(PM_DimensionallyImpossibleLetVariable),
					"this variable does not have a kind I can use",
					"since it results from performing arithmetic on other values "
					"in a way which doesn't result in a kind that I recognise.");
				K = K_number;
			}
			local_variable *lvar = LocalVariables__new_let_value(Node__get_text(val), K);
			if (IDTypeData__block_follows(idb) == LOOP_BODY_BLOCK_FOLLOWS)
				CodeBlocks__set_scope_to_block_about_to_open(lvar);
			else
				CodeBlocks__set_scope_to_current_block(lvar);
			tokens->token_vals[i] =
				Lvalues__new_LOCAL_VARIABLE(Node__get_text(val), lvar);
			if (Kinds__Behaviour__uses_block_values(K)) {
				inter_symbol *lvar_s = LocalVariables__declare(lvar);
				EmitCode__inv(STORE_BIP);
				EmitCode__down();
					EmitCode__ref_symbol(K_value, lvar_s);
					Frames__emit_new_local_value(K);
				EmitCode__up();
			}
		}
	}

}
#line 77 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	CSIInline__from_schema(idb->head_of_defn->at,
		CompileImperativeDefn__get_front_schema(idb), &CSIS);
	if (IDTypeData__block_follows(idb)) {
		if (CodeBlocks__attach_back_schema(
			CompileImperativeDefn__get_back_schema(idb), CSIS) == FALSE) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_LoopWithoutBody),
				"there doesn't seem to be any body to this phrase",
				"in the way that a 'repeat', 'if' or 'while' is expected to have.");
		}
	} else {
		
{
#line 175 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	for (int i=0; i<10; i++)
		if (CSIS.my_vars[i])
			LocalVariableSlates__deallocate_I7_local(CSIS.my_vars[i]);

}
#line 89 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	}
	return idb->compilation_data.inline_mor;
}

#line 183 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__csi_inline_back(inter_schema *back, csi_state *CSIS) {
	if (back) CSIInline__from_schema(current_sentence, back, CSIS);
}

#line 202 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__from_schema(parse_node *from, inter_schema *sch, csi_state *CSIS) {
	if (LinkedLists__len(sch->parsing_errors) == 0) {
		EmitInterSchemas__emit(Emit__tree(), &(CSIS->VH), sch,
			IdentifierFinders__common_names_only(),
			&CSIInline__from_schema_token, &CSIInline__from_source_text, CSIS);
		CompileImperativeDefn__issue_schema_errors(from, sch, NULL);
	}
}

#line 216 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__from_schema_token(value_holster *VH,
	inter_schema_token *ist, void *CSIS_s, int prim_cat, text_stream *arg_L) {
	csi_state *CSIS = (csi_state *) CSIS_s; 

	id_body *idb = CSIS->idb;
	parse_node *inv = CSIS->inv;
	tokens_packet *tokens = CSIS->tokens;
	local_variable **my_vars = CSIS->my_vars;

	int C = ist->inline_command;
	if (C != no_ISINC) {
		if (C == primitive_definition_ISINC) 
{
#line 1643 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	switch (ist->inline_subcommand) {
		case repeat_through_ISINSC:
			CompileLoops__through_matches(tokens->token_vals[1],
				Lvalues__get_local_variable_if_any(tokens->token_vals[0]));
			break;
		case repeat_through_list_ISINSC:
			CompileLoops__through_list(tokens->token_vals[1],
				Lvalues__get_local_variable_if_any(tokens->token_vals[0]));
			break;
		case number_of_ISINSC:
			CompilePropositions__to_number_of_matches(tokens->token_vals[0]);
			break;
		case random_of_ISINSC:
			CompilePropositions__to_random_match(tokens->token_vals[0]);
			break;
		case total_of_ISINSC:
			CompilePropositions__to_total_of_matches(
				Rvalues__to_property(tokens->token_vals[0]), tokens->token_vals[1]);
			break;
		case extremal_ISINSC:
			if ((ist->extremal_property_sign != MEASURE_T_EXACTLY) && (ist->extremal_property)) {
				CompilePropositions__to_extremal_match(tokens->token_vals[0],
					ist->extremal_property, ist->extremal_property_sign);
			} else {
				StandardProblems__inline_problem(_p_(PM_InlineExtremal),
				idb, ist->owner->parent_schema->converted_from,
				"In the '{-primitive-definition:extremal...}' command, there should "
				"be a '<' or '>' sign then the name of a property.");
			}
			break;
		case function_application_ISINSC:
			
{
#line 1710 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *fn = tokens->token_vals[0];
	kind *fn_kind = Specifications__to_kind(fn);
	kind *X = NULL, *Y = NULL;
	if (Kinds__get_construct(fn_kind) != CON_phrase) {
		Problems__quote_spec(4, fn);
		StandardProblems__inline_problem(_p_(PM_InlineFunctionApplication),
			idb, ist->owner->parent_schema->converted_from,
			"A function application only makes sense if the first token, "
			"'%4', is a phrase: here it isn't.");
		return;
	}
	Kinds__binary_construction_material(fn_kind, &X, &Y);
	for (int i=1; i<tokens->tokens_count; i++) {
		tokens->token_vals[i-1] = tokens->token_vals[i];
		kind *head = NULL, *tail = NULL;
		Kinds__binary_construction_material(X, &head, &tail);
		X = tail;
		tokens->token_kinds[i-1] = NULL;
		if ((Kinds__Behaviour__uses_block_values(head)) &&
			(Kinds__Behaviour__definite(head)))
			tokens->token_kinds[i-1] = head;
	}
	tokens->tokens_count--;

	CallingFunctions__indirect_function_call(tokens, fn, TRUE);

}
#line 1674 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"

			break;
		case description_application_ISINSC:
			
{
#line 1737 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *fn = tokens->token_vals[1];
	tokens->token_vals[1] = tokens->token_vals[0];
	tokens->token_vals[0] = Rvalues__from_int(-1, EMPTY_WORDING);
	tokens->tokens_count = 2;
	CallingFunctions__indirect_function_call(tokens, fn, FALSE);

}
#line 1677 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"

			break;
		case solve_equation_ISINSC:
			
{
#line 1744 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Rvalues__is_CONSTANT_of_kind(tokens->token_vals[1], K_equation)) {
		EquationSolver__compile_solution(Node__get_text(tokens->token_vals[0]),
			Rvalues__to_equation(tokens->token_vals[1]));
	} else {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_SolvedNameless),
			"only specific named equations can be solved",
			"not equations arrived at by further calculations or choices. (Sorry: "
			"but there would be no safe way to determine when an equation could "
			"be used, because all equations have differing natures and variables.)");
	}

}
#line 1680 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"

			break;
		case switch_ISINSC:
			break;
		case break_ISINSC:
			CodeBlocks__emit_break();
			break;
		case verbose_checking_ISINSC: {
			inchar32_t *what = U"";
			if (tokens->tokens_count > 0) {
				parse_node *aspect = tokens->token_vals[0];
				if (Wordings__nonempty(Node__get_text(aspect))) {
					int aw1 = Wordings__first_wn(Node__get_text(aspect));
					Word__dequote(aw1);
					what = Lexer__word_text(aw1);
				}
			}
			Dash__tracing_phrases(what);
			break;
		}
		default:
			Problems__quote_stream(4, ist->operand);
			StandardProblems__inline_problem(_p_(PM_InlinePrimitive), idb,
				ist->owner->parent_schema->converted_from,
				"I don't know any primitive definition called '%4'.");
			break;
	}
	return;

}
#line 227 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
		
{
#line 786 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_stream(4, ist->operand);
	if (C == new_ISINC)              
{
#line 805 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if (Kinds__Behaviour__uses_block_values(K)) Frames__emit_new_local_value(K);
	else if (K == NULL) 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 808 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"

	else if (DefaultValues__val(K, EMPTY_WORDING, NULL) == FALSE)
		
{
#line 814 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind(2, K);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NoNaturalDefault2));
	Problems__issue_problem_segment(
		"To achieve %1, we'd need to be able to store a default value of the kind '%2', "
		"but there's no natural choice for this.");
	Problems__issue_problem_end();

}
#line 810 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 787 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == new_list_of_ISINC)      
{
#line 834 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	CompilePropositions__to_list_of_matches(tokens->token_vals[0], K);
	return;

}
#line 788 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == printing_routine_ISINC) 
{
#line 854 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if (K) EmitCode__val_iname(K_value, RTKindConstructors__printing_fn_iname(K));
	else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 857 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 789 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == ranger_routine_ISINC)   
{
#line 861 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if ((Kinds__Behaviour__is_built_in(K)) &&
		(Kinds__Behaviour__is_quasinumerical(K)))
		EmitCode__val_iname(K_value, Hierarchy__find(GENERATERANDOMNUMBER_HL));
	else if (K) EmitCode__val_iname(K_value, RTKindConstructors__random_value_fn_iname(K));
	else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 867 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 790 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == indexing_routine_ISINC) 
{
#line 871 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if (K) EmitCode__val_iname(K_value, RTKindConstructors__indexing_fn_iname(K));
	else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 874 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 791 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == next_routine_ISINC)     
{
#line 840 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if (K) EmitCode__val_iname(K_value, RTKindConstructors__increment_fn_iname(K));
	else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 843 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 792 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == previous_routine_ISINC) 
{
#line 847 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if (K) EmitCode__val_iname(K_value, RTKindConstructors__decrement_fn_iname(K));
	else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 850 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 793 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == strong_kind_ISINC)      
{
#line 878 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if (K) RTKindIDs__emit_strong_ID_as_val(K);
	else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 881 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 794 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == weak_kind_ISINC)        
{
#line 885 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if (K) RTKindIDs__emit_weak_ID_as_val(K);
	else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 888 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 795 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == object_kind_ISINC)      
{
#line 892 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand,
		Node__get_kind_variable_declarations(inv));
	if (K) {
		if (Kinds__Behaviour__is_object(K))
			EmitCode__val_iname(K_value, RTKindDeclarations__iname(K));
		else
			EmitCode__val_number(0);
	} else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 899 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 796 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

}
#line 228 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
		
{
#line 913 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (C == backspace_ISINC)   
{
#line 919 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BackspaceWithdrawn));
	Problems__issue_problem_segment(
		"I attempted to compile %1 using its inline definition, but this contained the "
		"invalid annotation '{backspace}', which has been withdrawn. (Inline annotations "
		"are no longer allowed to amend the compilation stream to their left.)");
	Problems__issue_problem_end();
	return;

}
#line 913 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == erase_ISINC)       
{
#line 929 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_EraseWithdrawn));
	Problems__issue_problem_segment(
		"I attempted to compile %1 using its inline definition, but this contained the "
		"invalid annotation '{erase}', which has been withdrawn. (Inline annotations "
		"are no longer allowed to blank out the compilation stream.)");
	Problems__issue_problem_end();
	return;

}
#line 914 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == open_brace_ISINC)  return;
	if (C == close_brace_ISINC) return;

}
#line 229 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
		
{
#line 942 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (C == label_ISINC)               
{
#line 982 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (arg_L != NULL) {
		JumpLabels__write(arg_L, ist->operand);
	} else {
		TEMPORARY_TEXT(L)
		WRITE_TO(L, ".");
		JumpLabels__write(L, ist->operand);
		EmitCode__lab(EmitCode__reserve_label(L));
		DISCARD_TEXT(L)
	}
	return;

}
#line 942 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == counter_ISINC)             
{
#line 996 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	EmitCode__val_number((inter_ti) JumpLabels__read_counter(ist->operand, 0));
	return;

}
#line 943 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == counter_storage_ISINC)     
{
#line 1002 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	EmitCode__val_iname(K_value, JumpLabels__storage_iname(ist->operand));
	return;

}
#line 944 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == counter_up_ISINC)          
{
#line 1008 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	JumpLabels__read_counter(ist->operand, 1);
	return;

}
#line 945 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == counter_down_ISINC)        
{
#line 1015 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	JumpLabels__read_counter(ist->operand, -1);
	return;

}
#line 946 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == counter_makes_array_ISINC) 
{
#line 1053 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	int words_per_count = 1;
	if (Str__len(ist->operand2) > 0) words_per_count = Str__atoi(ist->operand2, 0);
	JumpLabels__allocate_storage(ist->operand, words_per_count);
	return;

}
#line 947 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

}
#line 230 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
		
{
#line 1065 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (C == my_ISINC)                      
{
#line 1082 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	local_variable *lvar = NULL;
	int n = (int) (Str__get_at(ist->operand, 0) - '0');
	if ((Str__get_at(ist->operand, 1) == 0) && (n >= 0) && (n < 10))
		
{
#line 1099 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	lvar = my_vars[n];
	if (lvar == NULL) {
		my_vars[n] = LocalVariables__new_let_value(EMPTY_WORDING, K_number);
		lvar = my_vars[n];
		
{
#line 1142 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = NULL;
	if (Str__len(ist->operand2) > 0)
		K = CSIInline__parse_bracing_operand_as_kind(ist->operand2,
			Node__get_kind_variable_declarations(inv));
	if (K == NULL) K = K_object;
	LocalVariables__set_kind(lvar, K);

}
#line 1103 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
		if (IDTypeData__block_follows(idb))
			CodeBlocks__set_scope_to_block_about_to_open(lvar);
	}

}
#line 1085 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"

	else
		
{
#line 1128 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	lvar = LocalVariables__new_internal(ist->operand);
	
{
#line 1142 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *K = NULL;
	if (Str__len(ist->operand2) > 0)
		K = CSIInline__parse_bracing_operand_as_kind(ist->operand2,
			Node__get_kind_variable_declarations(inv));
	if (K == NULL) K = K_object;
	LocalVariables__set_kind(lvar, K);

}
#line 1129 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

}
#line 1087 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	inter_symbol *lvar_s = LocalVariables__declare(lvar);
	if (prim_cat == REF_PRIM_CAT) EmitCode__ref_symbol(K_value, lvar_s);
	else EmitCode__val_symbol(K_value, lvar_s);
	return;

}
#line 1065 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == unprotect_ISINC)               
{
#line 1166 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *v =
		CSIInline__parse_bracing_operand_as_identifier(ist->operand, idb, tokens, my_vars);
	local_variable *lvar = Lvalues__get_local_variable_if_any(v);

	if (lvar) LocalVariables__unprotect(lvar);
	else 
{
#line 1756 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_stream(4, ist->operand);
	StandardProblems__inline_problem(_p_(PM_InlineNoSuch), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any local variable called '%4'.");

}
#line 1171 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 1066 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == copy_ISINC)                    
{
#line 1279 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	int copy_form = 0;
	parse_node *from = NULL, *to = NULL;
	
{
#line 1312 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	TEMPORARY_TEXT(from_p)

	inchar32_t c = Str__get_first_char(ist->operand2);
	if (c == '+') { copy_form = 1; Str__copy_tail(from_p, ist->operand2, 1); }
	else if (c == '-') { copy_form = -1; Str__copy_tail(from_p, ist->operand2, 1); }
	else Str__copy(from_p, ist->operand2);

	if ((Str__len(from_p) == 0) && (copy_form != 0))
		from = Rvalues__from_int(1, EMPTY_WORDING);
	else if (Str__len(from_p) > 0)
		from = CSIInline__parse_bracing_operand_as_identifier(from_p, idb, tokens, my_vars);

	to = CSIInline__parse_bracing_operand_as_identifier(ist->operand, idb, tokens, my_vars);

	if ((to == NULL) || (from == NULL)) {
		Problems__quote_stream(4, ist->operand);
		Problems__quote_stream(5, ist->operand2);
		StandardProblems__inline_problem(_p_(PM_InlineCopy), idb,
			ist->owner->parent_schema->converted_from,
			"The command to {-copy:...}, which asks to copy '%5' into '%4', has "
			"gone wrong: I couldn't work those out.");
		return;
	}
	DISCARD_TEXT(from_p)

}
#line 1281 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	
{
#line 1342 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	nonlocal_variable *nlv = Lvalues__get_nonlocal_variable_if_any(to);
	if ((nlv) && (NonlocalVariables__must_be_constant(nlv))) return;
	if (nlv) NonlocalVariables__warn_about_change(nlv);

	local_variable *lvar = Lvalues__get_local_variable_if_any(to);
	if ((lvar) && (LocalVariables__protected(lvar))) return;

}
#line 1282 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	pcalc_term pt1 = Terms__new_constant(to);
	pcalc_term pt2 = Terms__new_constant(from);
	kind *K1 = Specifications__to_kind(to);
	kind *K2 = Specifications__to_kind(from);
	node_type_t storage_class = Lvalues__get_storage_form(to);
	if (copy_form != 0) 
{
#line 1352 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Kinds__Behaviour__is_quasinumerical(K1) == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_kind(2, K1);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_CantIncrementKind));
		Problems__issue_problem_segment(
			"To achieve %1, we'd need to be able to add or subtract 1 from a value of "
			"the kind '%2', but there's no good way to do this.");
		Problems__issue_problem_end();
		return;
	}

}
#line 1289 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	TEMPORARY_TEXT(prototype)
	CompileLvalues__interpret_store(prototype, storage_class, K1, K2, copy_form);
	i6_schema *sch = Calculus__Schemas__new("%S;", prototype);
	LOGIF(KIND_CHECKING, "Inline copy: %S\n", prototype);
	CompileSchemas__from_terms_in_val_context(sch, &pt1, &pt2);
	DISCARD_TEXT(prototype)
	return;

}
#line 1067 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == initialise_ISINC)              
{
#line 1218 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *V = CSIInline__parse_bracing_operand_as_identifier(ist->operand,
		idb, tokens, my_vars);
	local_variable *lvar = Lvalues__get_local_variable_if_any(V);
	kind *K = NULL;
	if (Str__len(ist->operand2) > 0)
		K = CSIInline__parse_bracing_operand_as_kind(ist->operand2,
			Node__get_kind_variable_declarations(inv));
	else
		K = Specifications__to_kind(V);

	if (Kinds__Behaviour__uses_block_values(K)) {
		if (CodeBlocks__inside_a_loop_body()) {
			EmitCode__call(Hierarchy__find(COPYPV_HL));
			EmitCode__down();
				inter_symbol *lvar_s = LocalVariables__declare(lvar);
				EmitCode__val_symbol(K_value, lvar_s);
				DefaultValues__val(K, Node__get_text(V), "value");
			EmitCode__up();
		}
	} else {
		int rv = FALSE;
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			inter_symbol *lvar_s = LocalVariables__declare(lvar);
			EmitCode__ref_symbol(K_value, lvar_s);
			rv = DefaultValues__val_allowing_nothing(K, Node__get_text(V), "value");
		EmitCode__up();
		if (rv == FALSE) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_kind(2, K);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NoNaturalDefault));
			Problems__issue_problem_segment(
				"To achieve %1, we'd need to be able to store a default value of "
				"the kind '%2', but there's no natural choice for this.");
			Problems__issue_problem_end();
		}
	}
	return;

}
#line 1068 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == match_right_relation_domain_ISINC) 
{
#line 1382 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *X = CSIInline__parse_bracing_operand_as_kind(ist->operand, Node__get_kind_variable_declarations(inv));
	parse_node *R = CSIInline__parse_bracing_operand_as_identifier(ist->operand2, idb, tokens, my_vars);
	kind *KR = Specifications__to_kind(R);
	if (Kinds__get_construct(KR) == CON_relation) {
		kind *unwanted = NULL; kind *K = NULL;
		Kinds__binary_construction_material(KR, &unwanted, &K);
		
{
#line 1393 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Kinds__conforms_to(K, X) == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_kind(2, X);
		Problems__quote_kind(3, KR);
		Problems__quote_kind(4, K);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RelationDomainWrongKind));
		Problems__issue_problem_segment(
			"You wrote %1, but the kinds here do not quite match: what we "
			"have is %3, and %4 is not necessarily %2.");
		Problems__issue_problem_end();
	}

}
#line 1388 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	}
	return;

}
#line 1069 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == match_left_relation_domain_ISINC)  
{
#line 1371 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *X = CSIInline__parse_bracing_operand_as_kind(ist->operand, Node__get_kind_variable_declarations(inv));
	parse_node *R = CSIInline__parse_bracing_operand_as_identifier(ist->operand2, idb, tokens, my_vars);
	kind *KR = Specifications__to_kind(R);
	if (Kinds__get_construct(KR) == CON_relation) {
		kind *K = NULL; kind *unwanted = NULL;
		Kinds__binary_construction_material(KR, &K, &unwanted);
		
{
#line 1393 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Kinds__conforms_to(K, X) == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_kind(2, X);
		Problems__quote_kind(3, KR);
		Problems__quote_kind(4, K);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RelationDomainWrongKind));
		Problems__issue_problem_segment(
			"You wrote %1, but the kinds here do not quite match: what we "
			"have is %3, and %4 is not necessarily %2.");
		Problems__issue_problem_end();
	}

}
#line 1377 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	}
	return;

}
#line 1070 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == matches_description_ISINC)     
{
#line 1412 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *to_match =
		CSIInline__parse_bracing_operand_as_identifier(ist->operand2, idb, tokens, my_vars);
	parse_node *to_test =
		CSIInline__parse_bracing_operand_as_identifier(ist->operand, idb, tokens, my_vars);
	if ((to_test == NULL) || (to_match == NULL)) {
		Problems__quote_stream(4, ist->operand);
		Problems__quote_stream(5, ist->operand2);
		StandardProblems__inline_problem(_p_(PM_InlineMatchesDescription), idb,
			ist->owner->parent_schema->converted_from,
			"The command {-matches-description:...}, which asks to test whether "
			"'%5' is a valid description for '%4', has gone wrong: I couldn't "
			"work those out.");
	} else {
		CompilePropositions__to_test_if_matches(to_test, to_match);
	}
	return;

}
#line 1071 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == now_matches_description_ISINC) 
{
#line 1433 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *to_test =
		CSIInline__parse_bracing_operand_as_identifier(ist->operand, idb, tokens, my_vars);
	parse_node *to_match =
		CSIInline__parse_bracing_operand_as_identifier(ist->operand2, idb, tokens, my_vars);
	if ((to_test == NULL) || (to_match == NULL)) {
		Problems__quote_stream(4, ist->operand);
		Problems__quote_stream(5, ist->operand2);
		StandardProblems__inline_problem(_p_(PM_InlineNowMatchesDescription),
			idb, ist->owner->parent_schema->converted_from,
			"The command {-now-matches-description:...}, which asks to change '%4' so "
			"that '%5' becomes a valid description of it, has gone wrong: I couldn't "
			"work those out.");
	} else {
		pcalc_prop *prop = SentencePropositions__from_spec(to_match);
		CompilePropositions__to_make_true_about(prop, to_test);
	}
	return;

}
#line 1072 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == arithmetic_operation_ISINC)    
{
#line 1452 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	int op = IDTypeData__arithmetic_operation(idb);
	int binary = TRUE;
	if (Kinds__Dimensions__arithmetic_op_is_unary(op)) binary = FALSE;
	parse_node *X = NULL, *Y = NULL;
	kind *KX = NULL, *KY = NULL;
	
{
#line 1462 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	X = CSIInline__parse_bracing_operand_as_identifier(ist->operand, idb,
		tokens, my_vars);
	KX = Specifications__to_kind(X);
	if (binary) {
		Y = CSIInline__parse_bracing_operand_as_identifier(ist->operand2, idb,
			tokens, my_vars);
		KY = Specifications__to_kind(Y);
	}

}
#line 1457 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	CompileArithmetic__perform_arithmetic_emit(op, NULL, X, NULL, KX, Y, NULL, KY);
	return;

}
#line 1073 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == say_ISINC)                     
{
#line 1478 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *to_say =
		CSIInline__parse_bracing_operand_as_identifier(ist->operand, idb,
			tokens, my_vars);
	if (to_say == NULL) {
		
{
#line 1756 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_stream(4, ist->operand);
	StandardProblems__inline_problem(_p_(PM_InlineNoSuch), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any local variable called '%4'.");

}
#line 1482 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
		return;
	}
	kind *K = CSIInline__parse_bracing_operand_as_kind(ist->operand2,
		Node__get_kind_variable_declarations(inv));

	if (Kinds__eq(K, K_text)) 
{
#line 1500 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	wording SW = Node__get_text(to_say);
	if ((Rvalues__is_CONSTANT_of_kind(to_say, K_text)) &&
		(Wordings__length(SW) == 1) &&
		(Vocabulary__test_flags(Wordings__first_wn(SW), TEXTWITHSUBS_MC) == FALSE)) {
		EmitCode__inv(PRINT_BIP);
		EmitCode__down();
			TEMPORARY_TEXT(T)
			TranscodeText__from_wide_string_for_emission(T,
				Lexer__word_text(Wordings__first_wn(SW)));
			EmitCode__val_text(T);
			DISCARD_TEXT(T)
		EmitCode__up();
	} else {
		kind *K = Specifications__to_kind(to_say);
		EmitCode__call(RTKindConstructors__printing_fn_iname(K));
		EmitCode__down();
			CompileValues__to_code_val_of_kind(to_say, K);
		EmitCode__up();
	}
	return;

}
#line 1488 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (Kinds__eq(K, K_number)) 
{
#line 1524 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	EmitCode__inv(PRINTNUMBER_BIP);
	EmitCode__down();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_number, Hierarchy__find(SAY__N_HL));
			CompileValues__to_code_val_of_kind(to_say, NULL);
		EmitCode__up();
	EmitCode__up();
	return;

}
#line 1489 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (Kinds__eq(K, K_unicode_character)) 
{
#line 1541 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__ref_iname(K_number, Hierarchy__find(UNICODE_TEMP_HL));
		CompileValues__to_code_val_of_kind(to_say, NULL);
	EmitCode__up();
	if (TargetVMs__is_16_bit(Task__vm())) {
		Produce__inv_assembly(Emit__tree(), TL_IS_6513);
		EmitCode__down();
			EmitCode__val_iname(K_number, Hierarchy__find(UNICODE_TEMP_HL));
		EmitCode__up();
	} else {
		Produce__inv_assembly(Emit__tree(), TL_IS_6514);
		EmitCode__down();
			EmitCode__val_iname(K_number, Hierarchy__find(UNICODE_TEMP_HL));
		EmitCode__up();
	}
	return;

}
#line 1490 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (K) {
		EmitCode__call(RTKindConstructors__printing_fn_iname(K));
		EmitCode__down();
			CompileValues__to_code_val_of_kind(to_say, K);
		EmitCode__up();
	} else 
{
#line 903 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	StandardProblems__inline_problem(_p_(PM_InlineNew), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any kind called '%4'.");

}
#line 1496 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	return;

}
#line 1074 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == show_me_ISINC)                 
{
#line 1563 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *to_show =
		CSIInline__parse_bracing_operand_as_identifier(ist->operand, idb, tokens, my_vars);
	if (to_show == NULL) {
		
{
#line 1756 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_stream(4, ist->operand);
	StandardProblems__inline_problem(_p_(PM_InlineNoSuch), idb,
		ist->owner->parent_schema->converted_from,
		"I don't know any local variable called '%4'.");

}
#line 1566 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
		return;
	}
	EmitCode__inv(IFDEBUG_BIP);
	EmitCode__down();
		EmitCode__code();
		EmitCode__down();
			CSIInline__emit_showme(to_show);
		EmitCode__up();
	EmitCode__up();
	return;

}
#line 1075 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

}
#line 231 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
		
{
#line 1583 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (C == segment_count_ISINC)        
{
#line 1592 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	EmitCode__val_number((inter_ti) Annotations__read_int(inv, ssp_segment_count_ANNOT));
	return;

}
#line 1583 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == final_segment_marker_ISINC) 
{
#line 1596 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Annotations__read_int(inv, ssp_closing_segment_wn_ANNOT) == 0) {
		EmitCode__val_iname(K_value, Hierarchy__find(NULL_HL));
	} else {
		TEMPORARY_TEXT(T)
		WRITE_TO(T, "%~W", Wordings__one_word(
			Annotations__read_int(inv, ssp_closing_segment_wn_ANNOT)));
		inter_symbol *T_s = IdentifierFinders__find(Emit__tree(), T,
			IdentifierFinders__common_names_only());
		EmitCode__val_symbol(K_value, T_s);
		DISCARD_TEXT(T)
	}
	return;

}
#line 1584 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == list_together_ISINC)        
{
#line 1613 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (ist->inline_subcommand == unarticled_ISINSC) {
		inter_name *iname = GroupTogether__new(FALSE);
		EmitCode__val_iname(K_value, iname);
	} else if (ist->inline_subcommand == articled_ISINSC) {
		inter_name *iname = GroupTogether__new(TRUE);
		EmitCode__val_iname(K_value, iname);
	} else StandardProblems__inline_problem(_p_(PM_InlineListTogether),
		idb, ist->owner->parent_schema->converted_from,
		"The only legal forms here are {-list-together:articled} and "
		"{-list-together:unarticled}.");
	return;

}
#line 1585 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == rescale_ISINC)              
{
#line 1629 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RescaleWithdrawn));
	Problems__issue_problem_segment(
		"I attempted to compile %1 using its inline definition, "
		"but this contained the invalid annotation '{-rescale:...}', "
		"which has been withdrawn.");
	Problems__issue_problem_end();
	return;

}
#line 1586 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

}
#line 232 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	}

	wording BRW = Feeds__feed_text(ist->bracing);
	
{
#line 297 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	phod_being_parsed = &(idb->type_data.options_data);
	idb_being_parsed = idb;
	if (Preform__parse_nt_against_word_range(inline_bracing_source_text_NTM, BRW, NULL, NULL)) {
		switch (most_recent_result) {
			case OPTS_INSUB: {
				int current_opts = Invocations__get_phrase_options_bitmap(inv);
				EmitCode__val_number((inter_ti) current_opts);
				break;
			}
			case LOCAL_INSUB: {
				local_variable *lvar = most_recent_result_p;
				int tok = LocalVariables__get_parameter_number(lvar);
				if (tok >= 0) 
{
#line 329 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	parse_node *supplied = tokens->token_vals[tok];

	int by_value_not_reference = TRUE;
	int require_to_be_lvalue = FALSE;

	
{
#line 383 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	int valid_annotation = FALSE;
	int C = ist->inline_command;
	if (C == by_reference_ISINC)           
{
#line 422 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	by_value_not_reference = FALSE;
	valid_annotation = TRUE;

}
#line 385 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == by_reference_blank_out_ISINC) 
{
#line 428 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	CompileLvalues__compile_table_reference(VH, supplied, FALSE, TRUE, 0);
	return; 

}
#line 386 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == reference_exists_ISINC)       
{
#line 434 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	CompileLvalues__compile_table_reference(VH, supplied, TRUE, FALSE, 0);
	return; 

}
#line 387 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == lvalue_by_reference_ISINC)    
{
#line 443 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	by_value_not_reference = FALSE;
	valid_annotation = TRUE;
	require_to_be_lvalue = TRUE;

}
#line 388 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == by_value_ISINC)               
{
#line 450 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	by_value_not_reference = TRUE;
	valid_annotation = TRUE;

}
#line 389 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == make_true_ISINC)              
{
#line 457 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	wording XW = Node__get_text(supplied);
	CompileBlocksAndLines__compile_a_now(XW);
	return; 

}
#line 390 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	if (C == box_quotation_text_ISINC)     
{
#line 467 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Rvalues__is_CONSTANT_of_kind(supplied, K_text) == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_spec(2, supplied);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_Misboxed));
		Problems__issue_problem_segment(
			"I attempted to compile %1, but the text '%2' supplied to be a boxed "
			"quotation wasn't a constant piece of text in double-quotes. I'm afraid "
			"that's the only sort of text allowed here.");
		Problems__issue_problem_end();
		return;
	} else {
		value_holster VH = Holsters__new(INTER_VAL_VHMODE);
		BoxQuotations__new(&VH, Node__get_text(supplied));
		Holsters__unholster_to_code_val(Emit__tree(), &VH);
		return; 
	}

}
#line 392 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	if (C == try_action_ISINC)             
{
#line 578 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Rvalues__is_CONSTANT_of_kind(supplied, K_stored_action)) {
		explicit_action *ea = Node__get_constant_explicit_action(supplied);
		CSIInline__compile_try_action(ea, FALSE);
	} else {
		EmitCode__call(Hierarchy__find(STORED_ACTION_TY_TRY_HL));
		EmitCode__down();
			CompileValues__to_code_val_of_kind(supplied, K_stored_action);
		EmitCode__up();
	}
	valid_annotation = TRUE;
	return; 

}
#line 394 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == try_action_silently_ISINC)    
{
#line 591 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Rvalues__is_CONSTANT_of_kind(supplied, K_stored_action)) {
		explicit_action *ea = Node__get_constant_explicit_action(supplied);
		CSIInline__compile_try_action(ea, TRUE);
	} else {
		EmitCode__call(Hierarchy__find(STORED_ACTION_TY_TRY_HL));
		EmitCode__down();
			CompileValues__to_code_val_of_kind(supplied, K_stored_action);
			EmitCode__val_true();
		EmitCode__up();
	}
	valid_annotation = TRUE;
	return; 

}
#line 395 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	if (C == return_value_ISINC)           
{
#line 501 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	int returning_from_rule = FALSE;
	
{
#line 514 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *kind_needed;
	if (returning_from_rule) kind_needed = Rulebooks__kind_from_context();
	else kind_needed = Frames__get_kind_returned();
	kind *kind_supplied = Specifications__to_kind(supplied);
	id_body *current_idb = Functions__defn_being_compiled();
	int mor = IDTypeData__get_mor(&(current_idb->type_data));

	int allow_me = ALWAYS_MATCH;
	if ((kind_needed) && (Kinds__eq(kind_needed, K_nil) == FALSE) &&
		(Kinds__eq(kind_needed, K_void) == FALSE))
		allow_me = Kinds__compatible(kind_supplied, kind_needed);
	else if ((mor == DECIDES_CONDITION_MOR) && (Kinds__eq(kind_supplied, K_truth_state)))
		allow_me = ALWAYS_MATCH;
	else 
{
#line 542 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind_of(2, supplied);
	if (returning_from_rule) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RuleNotAllowedOutcome));
		Problems__issue_problem_segment(
			"You wrote %1 as something to be a successful outcome of a rule, which "
			"has the kind %2; but this is not a rule which is allowed to have a value "
			"as its outcome.");
		Problems__issue_problem_end();
	} else {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RedundantReturnKOV));
		Problems__issue_problem_segment(
			"You wrote %1 as the outcome of a phrase, %2, but in the definition of "
			"something which was not a phrase to decide a value.");
		Problems__issue_problem_end();
	}

}
#line 527 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	if (allow_me == ALWAYS_MATCH) {
		CompileValues__to_fresh_code_val_of_kind(supplied, kind_needed);
	} else if ((allow_me == SOMETIMES_MATCH) && (Kinds__Behaviour__is_object(kind_needed))) {
		EmitCode__call(Hierarchy__find(CHECKKINDRETURNED_HL));
		EmitCode__down();
			CompileValues__to_fresh_code_val_of_kind(supplied, kind_needed);
			EmitCode__val_iname(K_value, RTKindDeclarations__iname(kind_needed));
		EmitCode__up();
	} else 
{
#line 560 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind(2, kind_supplied);
	Problems__quote_kind(3, kind_needed);
	if (returning_from_rule) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RuleOutcomeWrongKind));
		Problems__issue_problem_segment(
			"You wrote %1 as the outcome of a rule which produces a value, but this "
			"was the wrong kind of value: %2 rather than %3.");
		Problems__issue_problem_end();
	} else {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ReturnWrongKind));
		Problems__issue_problem_segment(
			"You wrote %1 as the outcome of a phrase to decide a value, but this was "
			"the wrong kind of value: %2 rather than %3.");
		Problems__issue_problem_end();
	}

}
#line 537 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	return; 

}
#line 502 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

}
#line 397 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == return_value_from_rule_ISINC) 
{
#line 508 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	int returning_from_rule = TRUE;
	
{
#line 514 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind *kind_needed;
	if (returning_from_rule) kind_needed = Rulebooks__kind_from_context();
	else kind_needed = Frames__get_kind_returned();
	kind *kind_supplied = Specifications__to_kind(supplied);
	id_body *current_idb = Functions__defn_being_compiled();
	int mor = IDTypeData__get_mor(&(current_idb->type_data));

	int allow_me = ALWAYS_MATCH;
	if ((kind_needed) && (Kinds__eq(kind_needed, K_nil) == FALSE) &&
		(Kinds__eq(kind_needed, K_void) == FALSE))
		allow_me = Kinds__compatible(kind_supplied, kind_needed);
	else if ((mor == DECIDES_CONDITION_MOR) && (Kinds__eq(kind_supplied, K_truth_state)))
		allow_me = ALWAYS_MATCH;
	else 
{
#line 542 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind_of(2, supplied);
	if (returning_from_rule) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RuleNotAllowedOutcome));
		Problems__issue_problem_segment(
			"You wrote %1 as something to be a successful outcome of a rule, which "
			"has the kind %2; but this is not a rule which is allowed to have a value "
			"as its outcome.");
		Problems__issue_problem_end();
	} else {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RedundantReturnKOV));
		Problems__issue_problem_segment(
			"You wrote %1 as the outcome of a phrase, %2, but in the definition of "
			"something which was not a phrase to decide a value.");
		Problems__issue_problem_end();
	}

}
#line 527 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	if (allow_me == ALWAYS_MATCH) {
		CompileValues__to_fresh_code_val_of_kind(supplied, kind_needed);
	} else if ((allow_me == SOMETIMES_MATCH) && (Kinds__Behaviour__is_object(kind_needed))) {
		EmitCode__call(Hierarchy__find(CHECKKINDRETURNED_HL));
		EmitCode__down();
			CompileValues__to_fresh_code_val_of_kind(supplied, kind_needed);
			EmitCode__val_iname(K_value, RTKindDeclarations__iname(kind_needed));
		EmitCode__up();
	} else 
{
#line 560 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind(2, kind_supplied);
	Problems__quote_kind(3, kind_needed);
	if (returning_from_rule) {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RuleOutcomeWrongKind));
		Problems__issue_problem_segment(
			"You wrote %1 as the outcome of a rule which produces a value, but this "
			"was the wrong kind of value: %2 rather than %3.");
		Problems__issue_problem_end();
	} else {
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ReturnWrongKind));
		Problems__issue_problem_segment(
			"You wrote %1 as the outcome of a phrase to decide a value, but this was "
			"the wrong kind of value: %2 rather than %3.");
		Problems__issue_problem_end();
	}

}
#line 537 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	return; 

}
#line 509 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

}
#line 398 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	if (C == property_holds_block_value_ISINC) 
{
#line 609 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	property *prn = Rvalues__to_property(supplied);
	if ((prn == NULL) || (Properties__is_either_or(prn))) {
		EmitCode__val_false();
	} else {
		kind *K = ValueProperties__kind(prn);
		if (Kinds__Behaviour__uses_block_values(K)) {
			EmitCode__val_true();
		} else {
			EmitCode__val_false();
		}
	}
	return; 

}
#line 400 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == mark_event_used_ISINC)        
{
#line 625 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	PluginCalls__nonstandard_inline_annotation(ist->inline_command, supplied);
	valid_annotation = TRUE;

}
#line 401 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	if (C == rtp_code_ISINC)               
{
#line 629 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Rvalues__is_CONSTANT_of_kind(supplied, K_text) == FALSE) {
		
{
#line 688 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_spec(2, supplied);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NonConstantRTPCode));
	Problems__issue_problem_segment(
		"In %1, a run-time problem must be identified by a literal code in double-quotation "
		"marks: other forms of text, such as '%2', do not count.");
	Problems__issue_problem_end();
	return;

}
#line 630 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	} else {
		wording SW = Node__get_text(supplied);
		if (Wordings__length(SW) == 1) {
			int w1 = Wordings__first_wn(SW);
			inform_extension *E = Extensions__corresponding_to(Lexer__file_of_origin(w1));
			if ((E == NULL) || (E->as_copy->location_if_path == NULL))
				
{
#line 708 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_spec(2, supplied);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RTPOnlyInExtensions));
	Problems__issue_problem_segment(
		"You wrote %1, but run-time problems can only be issued from extensions which "
		"are stored in directory form, not from the main source text of a project or "
		"from an extension stored in a single .i7x file.");
	Problems__issue_problem_end();
	return;

}
#line 637 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"

			else {
				inchar32_t *p = Lexer__word_text(w1);
				TEMPORARY_TEXT(pcode)
				for (; *p; p++) if (*p != '"') PUT_TO(pcode, *p);
				EmitCode__val_text(pcode);
				pathname *P = Pathnames__down(E->as_copy->location_if_path, TL_IS_6511);
				WRITE_TO(pcode, ".md");
				filename *F = Filenames__in(P, pcode);
				if (TextFiles__exists(F) == FALSE) {
					LOG("Looked for RTP text at: %f\n", F);
					
{
#line 698 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_spec(2, supplied);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnrecognisedRTPCode));
	Problems__issue_problem_segment(
		"In %1, a run-time problem must be identified by a literal code in double-quotation "
		"marks: but '%2' does not seem to be one of the RTPs for the current extension.");
	Problems__issue_problem_end();
	return;

}
#line 648 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
				}
				DISCARD_TEXT(pcode)
			}
		} else 
{
#line 698 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_spec(2, supplied);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnrecognisedRTPCode));
	Problems__issue_problem_segment(
		"In %1, a run-time problem must be identified by a literal code in double-quotation "
		"marks: but '%2' does not seem to be one of the RTPs for the current extension.");
	Problems__issue_problem_end();
	return;

}
#line 652 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	}
	return; 

}
#line 403 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (C == rtp_location_ISINC)           
{
#line 657 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (Rvalues__is_CONSTANT_of_kind(supplied, K_text) == FALSE) {
		
{
#line 688 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_spec(2, supplied);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NonConstantRTPCode));
	Problems__issue_problem_segment(
		"In %1, a run-time problem must be identified by a literal code in double-quotation "
		"marks: other forms of text, such as '%2', do not count.");
	Problems__issue_problem_end();
	return;

}
#line 658 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	} else {
		wording SW = Node__get_text(supplied);
		if (Wordings__length(SW) == 1) {
			int w1 = Wordings__first_wn(SW);
			inform_extension *E = Extensions__corresponding_to(Lexer__file_of_origin(w1));
			if ((E == NULL) || (E->as_copy->location_if_path == NULL))
				
{
#line 708 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_spec(2, supplied);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RTPOnlyInExtensions));
	Problems__issue_problem_segment(
		"You wrote %1, but run-time problems can only be issued from extensions which "
		"are stored in directory form, not from the main source text of a project or "
		"from an extension stored in a single .i7x file.");
	Problems__issue_problem_end();
	return;

}
#line 665 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"

			else {
				inchar32_t *p = Lexer__word_text(w1);
				TEMPORARY_TEXT(pcode)
				for (; *p; p++) if (*p != '"') PUT_TO(pcode, *p);
				pathname *P = Pathnames__down(E->as_copy->location_if_path, TL_IS_6512);
				WRITE_TO(pcode, ".md");
				filename *F = Filenames__in(P, pcode);
				if (TextFiles__exists(F) == FALSE) {
					LOG("Looked for RTP text at: %f\n", F);
					
{
#line 698 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_spec(2, supplied);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnrecognisedRTPCode));
	Problems__issue_problem_segment(
		"In %1, a run-time problem must be identified by a literal code in double-quotation "
		"marks: but '%2' does not seem to be one of the RTPs for the current extension.");
	Problems__issue_problem_end();
	return;

}
#line 675 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
				} else {
					Str__clear(pcode);
					CompletionModule__write_RTP_path(pcode, P);
					EmitCode__val_text(pcode);
				}
				DISCARD_TEXT(pcode)
			}
		} else 
{
#line 698 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_spec(2, supplied);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnrecognisedRTPCode));
	Problems__issue_problem_segment(
		"In %1, a run-time problem must be identified by a literal code in double-quotation "
		"marks: but '%2' does not seem to be one of the RTPs for the current extension.");
	Problems__issue_problem_end();
	return;

}
#line 683 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	}
	return; 

}
#line 404 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	if ((C != no_ISINC) && (valid_annotation == FALSE))
		
{
#line 719 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_stream(2, ist->command);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadInlineTag));
	Problems__issue_problem_segment(
		"I attempted to compile %1 using its inline definition, but this contained the "
		"invalid annotation '%2'.");
	Problems__issue_problem_end();
	return;

}
#line 407 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

}
#line 334 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	kind *kind_vars_inline[27];
	
{
#line 347 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	kind_vars_inline[0] = NULL;
	for (int i=1; i<=26; i++) kind_vars_inline[i] = Frames__get_kind_variable(i);
	kind_variable_declaration *kvd = Node__get_kind_variable_declarations(inv);
	for (; kvd; kvd=kvd->next) kind_vars_inline[kvd->kv_number] = kvd->kv_value;

}
#line 336 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	kind **saved = Frames__temporarily_set_kvs(kind_vars_inline);
	int changed = FALSE;
	kind *kind_required =
		Kinds__substitute(IDTypeData__token_kind(&(idb->type_data), tok),
			kind_vars_inline, &changed, FALSE);
	
{
#line 353 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	if (require_to_be_lvalue) {
		nonlocal_variable *nlv = Lvalues__get_nonlocal_variable_if_any(supplied);
		if (((nlv) && (NonlocalVariables__is_constant(nlv))) ||
			(Lvalues__is_lvalue(supplied) == FALSE)) {
			Problems__quote_source(1, current_sentence);
			if (nlv) Problems__quote_wording(2, nlv->name);
			else Problems__quote_spec(2, supplied);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NotAnLvalue));
			Problems__issue_problem_segment(
				"You wrote %1, but that seems to mean changing '%2', which is a constant "
				"and can't be altered.");
			Problems__issue_problem_end();
		}
	}

}
#line 342 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	
{
#line 369 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	LOGIF(MATCHING, "Expanding $P into '%W' with %d, %u%s%s\n",
		supplied, BRW, tok, kind_required,
		changed?" (after kind substitution)":"",
		by_value_not_reference?" (by value)":" (by reference)");
	if (by_value_not_reference) {
		CompileValues__to_fresh_code_val_of_kind(supplied, kind_required);
	} else {
		CompileValues__to_code_val_of_kind(supplied, kind_required);
	}

}
#line 343 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	Frames__temporarily_set_kvs(saved);

}
#line 309 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
				break;
			}
			default: {
				int this_opt = -most_recent_result;
				int current_opts = Invocations__get_phrase_options_bitmap(inv);
				if (current_opts & this_opt)
					EmitCode__val_number(1);
				else
					EmitCode__val_number(0);
				break;
			}
		}
	}

}
#line 236 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
}

#line 239 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
int inline_bracing_source_text_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 257 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
		case 0: *X = OPTS_INSUB;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 258 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
		case 1: *X = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 259 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
		case 2: *X = LOCAL_INSUB;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 260 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
		case 3: 
{
#line 279 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BadInlineExpansion));
	Problems__issue_problem_segment(
		"You wrote %1, but when I looked that phrase up I found that its inline "
		"definition included the bracing {%2}. Text written in braces like this, "
		"in an inline phrase definition, should be one of the following: a name "
		"of one of the tokens in the phrase, or a phrase option, or the text "
		"'phrase options' itself. %PThe ability to write inline phrases is really "
		"intended only for the Standard Rules and a few other low-level system "
		"extensions. A good rule of thumb is: if you can define a phrase without "
		"using I6 insertions, do.");
	Problems__issue_problem_end();
	return FALSE;;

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

#line 310 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
int name_local_to_inline_stack_frame_NTMR(wording W, int *X, void **XP) {

#line 266 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	local_variable *lvar =
		LocalVariables__parse(&(idb_being_parsed->compilation_data.id_stack_frame), W);
	if (lvar) {
		*XP = lvar;;
		return TRUE;
	}
	return FALSE;;
}

#line 731 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__compile_try_action(explicit_action *ea, int silently) {
	if (silently) {
		EmitCode__inv(PUSH_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(KEEP_SILENT_HL));
		EmitCode__up();
		EmitCode__inv(STORE_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(KEEP_SILENT_HL));
			EmitCode__val_number(1);
		EmitCode__up();
		EmitCode__inv(PUSH_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(SAY__P_HL));
		EmitCode__up();
		EmitCode__inv(PUSH_BIP);
		EmitCode__down();
			EmitCode__val_iname(K_value, Hierarchy__find(SAY__PC_HL));
		EmitCode__up();
		EmitCode__call(Hierarchy__find(CLEARPARAGRAPHING_HL));
		EmitCode__down();
			EmitCode__val_true();
		EmitCode__up();
	}
	CompileRvalues__compile_explicit_action(ea, FALSE);
	if (silently) {
		EmitCode__call(Hierarchy__find(DIVIDEPARAGRAPHPOINT_HL));
		EmitCode__inv(PULL_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SAY__PC_HL));
		EmitCode__up();
		EmitCode__inv(PULL_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(SAY__P_HL));
		EmitCode__up();
		EmitCode__call(Hierarchy__find(ADJUSTPARAGRAPHPOINT_HL));
		EmitCode__inv(PULL_BIP);
		EmitCode__down();
			EmitCode__ref_iname(K_value, Hierarchy__find(KEEP_SILENT_HL));
		EmitCode__up();
	}
}

#line 1773 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
parse_node *CSIInline__parse_bracing_operand_as_identifier(text_stream *operand, id_body *idb,
	tokens_packet *tokens, local_variable **my_vars) {
	local_variable *lvar = NULL;
	if ((Str__get_at(operand, 1) == 0) &&
		(Str__get_at(operand, 0) >= '0') && (Str__get_at(operand, 0) <= '9'))
		lvar = my_vars[Str__get_at(operand, 0) - '0'];
	else {
		wording LW = Feeds__feed_text(operand);
		lvar = LocalVariables__parse(&(idb->compilation_data.id_stack_frame), LW);
		if (lvar) {
			int tok = LocalVariables__get_parameter_number(lvar);
			if (tok >= 0) return tokens->token_vals[tok];
		}
		lvar = LocalVariables__find_internal(operand);
	}
	if (lvar) return Lvalues__new_LOCAL_VARIABLE(EMPTY_WORDING, lvar);
	return NULL;
}

#line 1815 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
kind *CSIInline__parse_bracing_operand_as_kind(text_stream *operand,
	kind_variable_declaration *kvd) {
	if (Str__eq_wide_string(operand, U"return-kind"))
		return Frames__get_kind_returned();
	if (Str__eq_wide_string(operand, U"rule-return-kind"))
		return Rulebooks__kind_from_context();
	kind *kind_vars_inline[27];
	for (int i=0; i<27; i++) kind_vars_inline[i] = NULL;
	for (; kvd; kvd=kvd->next) kind_vars_inline[kvd->kv_number] = kvd->kv_value;
	kind **saved = Frames__temporarily_set_kvs(kind_vars_inline);
	wording KW = Feeds__feed_text(operand);

	parse_node *spec = NULL;
	if (Preform__parse_nt_against_word_range(s_type_expression_NTM, KW, NULL, NULL)) spec = most_recent_result_p;
	Frames__temporarily_set_kvs(saved);
	kind *K = Specifications__to_kind(spec);
	return K;
}

#line 1858 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__from_source_text(value_holster *VH, text_stream *p, void *opaque_state,
	int prim_cat) {
	CSIInline__eval_bracket_plus(VH, Feeds__feed_text(p), prim_cat);
}

#line 1867 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__eval_bracket_plus(value_holster *VH, wording LW, int prim_cat) {
	
{
#line 2001 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, LW);
	StandardProblems__handmade_warning(Task__syntax_tree(), _p_(WM_BracketPlus));
	Problems__issue_problem_segment(
		"This project uses the '(+', ..., '+)' notation to write Inform source "
		"text inside of Inform 6 material itself in '(-', ..., '-)' markers. "
		"(Specifically, '(+ %2 +)' is needed when compiling %1.) "
		"This feature is being phased out, and will not work in future releases.");
	Problems__issue_warning_end();

}
#line 1868 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (Preform__parse_nt_against_word_range(property_name_NTM, LW, NULL, NULL)) {
		CSIInline__eval_to_iname(RTProperties__iname(most_recent_result_p), prim_cat);
		return;
	}
	if (Preform__parse_nt_against_word_range(k_kind_NTM, LW, NULL, NULL)) {
		kind *K = most_recent_result_p;
		if (Kinds__Behaviour__is_subkind_of_object(K)) {
			CSIInline__eval_to_iname(RTKindDeclarations__iname(K), prim_cat);
			return;
		}
	}
	if (Preform__parse_nt_against_word_range(instance_of_object_NTM, LW, NULL, NULL)) {
		instance *I = most_recent_result_p;
		CSIInline__eval_to_iname(RTInstances__value_iname(I), prim_cat);
		return;
	}
	adjective *adj = Adjectives__parse(LW);
	if (adj) {
		inter_name *iname = RTAdjectives__guess_a_test_function(adj);
		if (iname)
			CSIInline__eval_to_iname(iname, prim_cat);
		else
			StandardProblems__unlocated_problem(Task__syntax_tree(),
				_p_(BelievedImpossible),
				"You tried to use '(+' and '+)' to expand to the Inter function "
				"defining an adjective, but it was an adjective with no definition.");
		return;
	}
	nonlocal_variable *nlv = NonlocalVariables__parse_global(LW);
	if (nlv) {
		CSIInline__eval_to_iname(RTVariables__iname(nlv), prim_cat);
		return;
	}
	if (prim_cat == REF_PRIM_CAT) {
		StandardProblems__unlocated_problem(Task__syntax_tree(),
			_p_(BelievedImpossible),
			"You tried to use '(+' and '+)' to store or modify something which "
			"I'm unable to alter using code written this way.");
		return;
	}

	parse_node *spec = NULL;
	
{
#line 1993 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	int initial_problem_count = problem_count;
	if (Preform__parse_nt_against_word_range(s_value_NTM, LW, NULL, NULL)) spec = most_recent_result_p;
	else spec = Specifications__new_UNKNOWN(LW);
	if (initial_problem_count < problem_count) return;
	Dash__check_value(spec, NULL);
	if (initial_problem_count < problem_count) return;

}
#line 1911 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;

	CompileValues__to_code_val(spec);
}

#line 1916 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__eval_to_iname(inter_name *iname, int prim_cat) {
	if (prim_cat == REF_PRIM_CAT)
		EmitCode__ref_iname(K_value, iname);
	else
		EmitCode__val_iname(K_value, iname);
}

#line 1927 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__eval_bracket_plus_to_text(text_stream *OUT, wording LW) {
	
{
#line 2001 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, LW);
	StandardProblems__handmade_warning(Task__syntax_tree(), _p_(WM_BracketPlus));
	Problems__issue_problem_segment(
		"This project uses the '(+', ..., '+)' notation to write Inform source "
		"text inside of Inform 6 material itself in '(-', ..., '-)' markers. "
		"(Specifically, '(+ %2 +)' is needed when compiling %1.) "
		"This feature is being phased out, and will not work in future releases.");
	Problems__issue_warning_end();

}
#line 1928 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (Preform__parse_nt_against_word_range(property_name_NTM, LW, NULL, NULL)) {
		WRITE("%n", RTProperties__iname(most_recent_result_p));
		return;
	}
	if (Preform__parse_nt_against_word_range(instance_of_object_NTM, LW, NULL, NULL)) {
		instance *I = most_recent_result_p;
		WRITE("%~I", I);
		return;
	}
	adjective *adj = Adjectives__parse(LW);
	if (adj) {
		inter_name *iname = RTAdjectives__guess_a_test_function(adj);
		if (iname) {
			WRITE("%n", iname);
		} else {
			StandardProblems__unlocated_problem(Task__syntax_tree(), _p_(BelievedImpossible),
				"You tried to use '(+' and '+)' to expand to the Inter function "
				"defining an adjective, but it was an adjective with no definition.");
		}
		return;
	}
	if (Preform__parse_nt_against_word_range(k_kind_NTM, LW, NULL, NULL)) {
		kind *K = most_recent_result_p;
		if (Kinds__Behaviour__is_subkind_of_object(K)) {
			WRITE("%n", RTKindDeclarations__iname(K));
			return;
		}
	}
	nonlocal_variable *nlv = NonlocalVariables__parse_global(LW);
	if (nlv) {
		PUT(URL_SYMBOL_CHAR);
		InterSymbolsTable__write_symbol_URL(OUT,
			InterNames__to_symbol(RTVariables__iname(nlv)));
		PUT(URL_SYMBOL_CHAR);
		return;
	}

	parse_node *spec = NULL;
	
{
#line 1993 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
	int initial_problem_count = problem_count;
	if (Preform__parse_nt_against_word_range(s_value_NTM, LW, NULL, NULL)) spec = most_recent_result_p;
	else spec = Specifications__new_UNKNOWN(LW);
	if (initial_problem_count < problem_count) return;
	Dash__check_value(spec, NULL);
	if (initial_problem_count < problem_count) return;

}
#line 1967 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
;
	if (Specifications__is_phrasal(spec)) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, LW);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_PhraseInBracketsPlus));
		Problems__issue_problem_segment(
			"In %1, you tried to use '(+' and '+)' to expand to a value computed by a "
			"phrase, '%2', but these brackets can only be used with constant values.");
		Problems__issue_problem_end();
		WRITE("0");
		return;
	}

	inter_pair val = CompileValues__to_pair(spec);
	if (InterValuePairs__is_symbolic(val)) {
		PUT(URL_SYMBOL_CHAR);
		inter_symbol *S = InterValuePairs__to_symbol_in(val,
			Emit__current_enclosure()->actual_package);
		InterSymbolsTable__write_symbol_URL(OUT, S);
		PUT(URL_SYMBOL_CHAR);
	} else {
		CodeGen__val_to_text(OUT, Emit__at(), val, Task__vm());
	}
}

#line 2014 "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w"
void CSIInline__emit_showme(parse_node *spec) {
	TEMPORARY_TEXT(OUT)
	if (Node__is(spec, PROPERTY_VALUE_NT))
		spec = Lvalues__underlying_property(spec);
	kind *K = Specifications__to_kind(spec);
	if (Node__is(spec, CONSTANT_NT) == FALSE)
		WRITE("\"%+W\" = ", Node__get_text(spec));
	WRITE("%u: ", K);
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(OUT);
	EmitCode__up();
	DISCARD_TEXT(OUT)

	if (Kinds__get_construct(K) == CON_list_of) {
		EmitCode__call(Hierarchy__find(LIST_OF_TY_SAY_HL));
		EmitCode__down();
			CompileValues__to_code_val(spec);
			EmitCode__val_number(1);
		EmitCode__up();
	} else {
		EmitCode__call(RTKindConstructors__printing_fn_iname(K));
		EmitCode__down();
			CompileValues__to_code_val(spec);
		EmitCode__up();
	}
	EmitCode__inv(PRINT_BIP);
	EmitCode__down();
		EmitCode__val_text(TL_IS_6515);
	EmitCode__up();
}

#line 23 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
void EquationSolver__set_usage_notes(equation *eqn, wording W) {
	eqn->usage_text = W;
}

#line 32 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
void EquationSolver__compile_solution(wording W, equation *eqn) {
	if (Wordings__nonempty(eqn->usage_text))
		Equations__eqn_declare_variables_inner(eqn, eqn->usage_text, TRUE);
	EquationSolver__compile_solution_inner(W, eqn);
	Equations__eqn_remove_temp_variables(eqn);
	eqn->usage_text = EMPTY_WORDING;
}

#line 45 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
void EquationSolver__compile_solution_inner(wording W, equation *eqn) {
	equation_symbol *to_solve = NULL;

	
{
#line 62 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
	if (Wordings__length(W) == 1)
		for (equation_symbol *ev = eqn->symbol_list; ev; ev = ev->next)
			if (Wordings__match_cs(W, ev->name))
				to_solve = ev;

	if (to_solve == NULL) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		Problems__quote_wording(3, eqn->equation_text);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_EquationBadTarget));
		Problems__issue_problem_segment(
			"In %1, you asked to let %2 be given by the equation '%3', but '%2' isn't "
			"a symbol in that equation.");
		Problems__issue_problem_end();
		return;
	}

	if (to_solve->var_const) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		Problems__quote_wording(3, eqn->equation_text);
		Problems__quote_spec(4, to_solve->var_const);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_EquationConstantTarget));
		Problems__issue_problem_segment(
			"In %1, you asked to let %2 be given by the equation '%3', but '%2' isn't "
			"something which can vary freely in that equation - it's been set equal to %4.");
		Problems__issue_problem_end();
		return;
	}

}
#line 48 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
;
	
{
#line 106 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
	if (Equations__eqn_rearrange(eqn, to_solve) == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		Problems__quote_wording(3, eqn->equation_text);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_EquationInsoluble));
		Problems__issue_problem_segment(
			"In %1, you asked to let %2 be given by the equation '%3', but I am unable "
			"to rearrange the equation in any simple way so that it sets '%2' equal to "
			"something else. Maybe you could write a more explicit equation? (You're "
			"certainly better at maths than I am; I can only make easy deductions.)");
		Problems__issue_problem_end();
		return;
	}
	if (Equations__eqn_typecheck(eqn) == FALSE) return;

}
#line 49 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
;
	
{
#line 132 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
	equation_symbol *ev;
	for (ev = eqn->symbol_list; ev; ev = ev->next)
		if (ev->var_const == NULL) {
			ev->local_map = LocalVariables__parse(Frames__current_stack_frame(), ev->name);
			ev->promote_local_to_real = FALSE;
			if (ev->local_map == NULL)
				
{
#line 150 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
	if (ev == to_solve) internal_error("can't find 'let' variable to assign");
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	Problems__quote_wording(3, eqn->equation_text);
	Problems__quote_wording(4, ev->name);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_EquationSymbolMissing));
	Problems__issue_problem_segment(
		"In %1, you asked to let %2 be given by the equation '%3', but I can't see "
		"what to use for '%4'. The usual idea is to set the other variables in the "
		"equation using 'let': so adding 'let %4 be ...' before trying to find '%2' "
		"should work.");
	Problems__issue_problem_end();
	return;

}
#line 138 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"

			else
				
{
#line 174 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
	kind *K = LocalVariables__kind(ev->local_map);
	if (Kinds__eq(K, K_value)) {
		K = ev->var_kind;
		LocalVariables__set_kind(ev->local_map, K);
	}
	if ((Kinds__eq(K, K_number)) &&
		(Kinds__eq(ev->var_kind, K_real_number))) {
		K = K_real_number;
		ev->promote_local_to_real = TRUE;
	}
	if (Kinds__eq(K, ev->var_kind) == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		Problems__quote_wording(3, eqn->equation_text);
		Problems__quote_wording(4, ev->name);
		Problems__quote_kind(5, K);
		Problems__quote_kind(6, ev->var_kind);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_EquationSymbolWrongKOV));
		Problems__issue_problem_segment(
			"In %1, you asked to let %2 be given by the equation '%3', but in that "
			"equation '%4' is supposedly %6 - whereas right here, it seems to be %5. "
			"Perhaps two different quantities have ended up with the same symbol in "
			"the source text?");
		Problems__issue_problem_end();
		return;
	}

}
#line 140 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
;
		}

}
#line 50 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
;

	TEMPORARY_TEXT(C)
	WRITE_TO(C, "Solving %n for '$w'", eqn->compilation_data.eqn_iname, to_solve->name);
	EmitCode__comment(C);
	DISCARD_TEXT(C)
	EquationSolver__compile_enode(eqn, eqn->parsed_equation);
}

#line 205 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
void EquationSolver__compile_enode(equation *eqn, equation_node *tok) {
	int a = 0;
	if (Kinds__FloatingPoint__is_real(tok->gK_before)) a = 1;
	int b = 0;
	if (Kinds__FloatingPoint__is_real(tok->gK_after)) b = 1;
	int f = b - a;
	if (f == 1) Kinds__FloatingPoint__begin_flotation_emit(
		Kinds__FloatingPoint__underlying(tok->gK_before));
	else if (f == -1) Kinds__FloatingPoint__begin_deflotation_emit(
		Kinds__FloatingPoint__underlying(tok->gK_before));
	switch (tok->eqn_type) {
		case SYMBOL_EQN:
			if (tok->leaf_symbol->var_const)
				CompileValues__to_code_val(tok->leaf_symbol->var_const);
			else if (tok->leaf_symbol->local_map) {
				if (tok->leaf_symbol->promote_local_to_real) {
					EmitCode__call(Hierarchy__find(NUMBER_TY_TO_REAL_NUMBER_TY_HL));
					EmitCode__down();
				}
				inter_symbol *tok_s =
					LocalVariables__declare(tok->leaf_symbol->local_map);
				EmitCode__val_symbol(K_value, tok_s);
				if (tok->leaf_symbol->promote_local_to_real)
					EmitCode__up();
			}
			else if (tok->leaf_symbol->function_notated) {
				inter_name *RS = PhraseRequests__simple_request(
					tok->leaf_symbol->function_notated,
					IDTypeData__kind(&(tok->leaf_symbol->function_notated->type_data)));
				EmitCode__val_iname(K_value, RS);
			} else internal_error("uncompilable equation node");
			break;
		case CONSTANT_EQN:
			CompileValues__to_code_val(tok->leaf_constant);
			break;
		case OPERATION_EQN: 
{
#line 252 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
	equation_node *X = tok->enode_operands[0];
	kind *KX = Kinds__FloatingPoint__underlying(X->gK_after);
	equation_node *Y = tok->enode_operands[1];
	kind *KY = (Y)?(Kinds__FloatingPoint__underlying(Y->gK_after)):NULL;
	if (Kinds__FloatingPoint__is_real(X->gK_after)) {
		KX = K_real_number; KY = K_real_number;
	}

	CompileArithmetic__perform_arithmetic_emit(tok->eqn_operation, eqn,
		NULL, X, KX, NULL, Y, KY);

}
#line 240 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
; break;
		default: internal_error("forbidden enode found in parsed equation");
	}
	if (f == 1) Kinds__FloatingPoint__end_flotation_emit(
		Kinds__FloatingPoint__underlying(tok->gK_before));
	else if (f == -1) Kinds__FloatingPoint__end_deflotation_emit(
		Kinds__FloatingPoint__underlying(tok->gK_before));
}

#line 264 "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w"
void EquationSolver__issue_problem_on_root(equation *eqn, equation_node *tok) {
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, eqn->equation_text);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_HardIntegerRoot));
	Problems__issue_problem_segment(
		"In %1, you asked me to solve the equation '%2', but that would have "
		"involved taking a tricky root of a whole number. Using real numbers "
		"that would be easy, but with whole numbers I'm unable to get there.");
	Problems__issue_problem_end();
}

#line 21 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
void CompileArithmetic__perform_arithmetic_emit(int op, equation *eqn,
	parse_node *X, equation_node *EX, kind *KX,
	parse_node *Y, equation_node *EY, kind *KY) {
	int binary = TRUE;
	if (Kinds__Dimensions__arithmetic_op_is_unary(op)) binary = FALSE;
	int use_fp = FALSE, promote_X = FALSE, promote_Y = FALSE, demote_result = FALSE;
	kind *KR = Kinds__Dimensions__arithmetic_on_kinds(KX, KY, op);
	if ((KX) && (KY)) {
		if (((Kinds__FloatingPoint__uses_floating_point(KX)) ||
				(Kinds__FloatingPoint__uses_floating_point(KY)))
			&& (Kinds__FloatingPoint__uses_floating_point(KR) == FALSE)
			&& ((op == TIMES_OPERATION) || (op == DIVIDE_OPERATION)))
			demote_result = TRUE;
	}
	
{
#line 53 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	if (binary) {
		if (Kinds__FloatingPoint__uses_floating_point(KX)) {
			if (Kinds__FloatingPoint__uses_floating_point(KY)) {
				use_fp = TRUE; promote_X = FALSE; promote_Y = FALSE;
			} else {
				use_fp = TRUE; promote_X = FALSE; promote_Y = TRUE;
			}
		} else {
			if (Kinds__FloatingPoint__uses_floating_point(KY)) {
				use_fp = TRUE; promote_X = TRUE; promote_Y = FALSE;
			} else {
				use_fp = FALSE; promote_X = FALSE; promote_Y = FALSE;
			}
		}
	} else {
		if (Kinds__FloatingPoint__uses_floating_point(KX)) {
			use_fp = TRUE; promote_X = FALSE; promote_Y = FALSE;
		} else {
			use_fp = FALSE; promote_X = FALSE; promote_Y = FALSE;
		}
	}

}
#line 35 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
;
	
{
#line 87 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	if ((promote_X) && (Kinds__eq(KX, K_number))) { promote_X = FALSE; KX = K_real_number; }
	if ((promote_Y) && (Kinds__eq(KY, K_number))) { promote_Y = FALSE; KY = K_real_number; }

}
#line 36 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
;

	if (demote_result) Kinds__FloatingPoint__begin_deflotation_emit(KR);
	operand_emission_data oed_X, oed_Y;
	
{
#line 91 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	oed_X = CompileArithmetic__operand_data(X, EX, KX, promote_X, eqn);
	oed_Y = CompileArithmetic__operand_data(Y, EY, KY, promote_Y, eqn);
	if (use_fp == FALSE) {
		switch (op) {
			case TIMES_OPERATION:    oed_X.rescale_multiply_K = KY; break;
			case DIVIDE_OPERATION:   oed_X.rescale_divide_K = KY; break;
			case ROOT_OPERATION:     oed_X.rescale_root = 2; break;
			case CUBEROOT_OPERATION: oed_X.rescale_root = 3; break;
		}
	}

}
#line 40 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
;
	
{
#line 103 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	switch (op) {
		case EQUALS_OPERATION: 
{
#line 129 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	EmitCode__inv(STORE_BIP);
	EmitCode__down();
		EmitCode__reference();
		EmitCode__down();
			CompileArithmetic__compile_operand(&oed_X);
		EmitCode__up();
		CompileArithmetic__compile_operand(&oed_Y);
	EmitCode__up();

}
#line 104 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
; break;
		case POWER_OPERATION: 
{
#line 143 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	if (use_fp) {
		CompileArithmetic__compile_by_schema(op, &oed_X, &oed_Y);
	} else {
		int p = 0;
		if (Y) p = Rvalues__to_int(Y);
		else p = Rvalues__to_int(EY->leaf_constant);
		if (p <= 0) EquationSolver__issue_problem_on_root(eqn, EY);
		else if (p == 1) CompileArithmetic__compile_operand(&oed_X);
		else {
			for (int i=1; i<p; i++) {
				Kinds__Scalings__rescale_multiplication_emit_op(KX, KX);
				EmitCode__inv(TIMES_BIP);
				EmitCode__down();
					CompileArithmetic__compile_operand(&oed_X);
			}
			CompileArithmetic__compile_operand(&oed_X);
			for (int i=1; i<p; i++) {
				EmitCode__up();
				Kinds__Scalings__rescale_multiplication_emit_factor(KX, KX);
			}
		}
	}

}
#line 105 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
; break;
		case IMPLICIT_APPLICATION_OPERATION: 
{
#line 171 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	oed_X.promote_me = FALSE;
	EmitCode__inv(INDIRECT1_BIP);
	EmitCode__down();
		CompileArithmetic__compile_operand(&oed_X);
		CompileArithmetic__compile_operand(&oed_Y);
	EmitCode__up();

}
#line 106 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
; break;
		case PLUS_OPERATION:
		case MINUS_OPERATION:
		case TIMES_OPERATION:
		case DIVIDE_OPERATION:
		case REMAINDER_OPERATION:
		case APPROXIMATE_OPERATION:
		case ROOT_OPERATION:
		case CUBEROOT_OPERATION:
		case NEGATE_OPERATION:
			CompileArithmetic__compile_by_schema(op, &oed_X, &oed_Y);
			break;
		case REALROOT_OPERATION:
			CompileArithmetic__compile_by_schema(ROOT_OPERATION, &oed_X, &oed_Y);
			break;
		default:
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
				"this doesn't seem to be an arithmetic operation",
				"suggesting a problem with some inline definition.");
			break;
	}

}
#line 41 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
;
	if (demote_result) Kinds__FloatingPoint__end_deflotation_emit(KR);
}

#line 192 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
operand_emission_data CompileArithmetic__operand_data(parse_node *X, equation_node *EX,
	kind *KX, int promote_me, equation *eqn) {
	operand_emission_data oed;
	oed.X = X; oed.EX = EX; oed.KX = KX; oed.promote_me = promote_me; oed.eqn = eqn;
	oed.rescale_divide_K = NULL; oed.rescale_multiply_K = NULL; oed.rescale_root = 0;
	return oed;
}

#line 200 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
void CompileArithmetic__compile_by_schema(int op,
	operand_emission_data *oed_X, operand_emission_data *oed_Y) {
	if (oed_X->rescale_multiply_K)
		Kinds__Scalings__rescale_multiplication_emit_op(oed_X->KX, oed_Y->KX);
	TEMPORARY_TEXT(prototype)
	CompileArithmetic__schema(prototype, oed_X->KX, oed_Y->KX, op, TL_IS_6516, TL_IS_6517);
	i6_schema *sch = Calculus__Schemas__new("%S;", prototype);
	CompileSchemas__with_callbacks_in_val_context(sch, oed_X, oed_Y,
		&CompileArithmetic__compile_operand);
	DISCARD_TEXT(prototype)
	if (oed_X->rescale_multiply_K)
		Kinds__Scalings__rescale_multiplication_emit_factor(oed_X->KX, oed_Y->KX);
}

#line 214 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
void CompileArithmetic__compile_operand(void *oed_v) {
	operand_emission_data *oed = (operand_emission_data *) oed_v;
	if (Kinds__Behaviour__uses_block_values(oed->KX)) {
		EmitCode__call(Hierarchy__find(COPYPV_HL));
		EmitCode__down();
			Frames__emit_new_local_value(oed->KX);
	}
	if (oed->promote_me) Kinds__FloatingPoint__begin_flotation_emit(oed->KX);

	if (oed->rescale_divide_K) Kinds__Scalings__rescale_division_emit_op(oed->KX, oed->rescale_divide_K);
	else if (oed->rescale_root) Kinds__Scalings__rescale_root_emit_op(oed->KX, oed->rescale_root);

	if (oed->X) CompileValues__to_code_val_of_kind(oed->X, oed->KX);
	else EquationSolver__compile_enode(oed->eqn, oed->EX);

	if (oed->rescale_divide_K) Kinds__Scalings__rescale_division_emit_factor(oed->KX, oed->rescale_divide_K);
	else if (oed->rescale_root) Kinds__Scalings__rescale_root_emit_factor(oed->KX, oed->rescale_root);

	if (oed->promote_me) Kinds__FloatingPoint__end_flotation_emit(oed->KX);
	if (Kinds__Behaviour__uses_block_values(oed->KX)) {
		EmitCode__up();
	}
}

#line 241 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
void CompileArithmetic__schema(OUTPUT_STREAM, kind *KX, kind *KY,
	int operation, text_stream *X, text_stream *Y) {
	int reducing_modulo_1440 = FALSE;
	#ifdef IF_MODULE
	kind *KT = TimesOfDay__kind();
	if ((KT) && (Kinds__eq(KX, KT))) reducing_modulo_1440 = TRUE;
	#endif
	int modulus = Kinds__Behaviour__get_arithmetic_modulus(KX);
	if (modulus > 0) WRITE("CongruenceClass(");

	text_stream *defn = Kinds__Behaviour__get_arithmetic_schema(operation, KX, KY);
	if (Str__eq(defn, TL_IS_6518)) 
{
#line 266 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	WRITE("0");
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind(2, KX);
	Problems__quote_kind(3, KY);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_ArithmeticImpossible));
	switch (operation) {
		case PLUS_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't add %2 and %3.");
			break;
		case MINUS_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't subtract %2 from %3.");
			break;
		case TIMES_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't multiply %2 and %3.");
			break;
		case DIVIDE_OPERATION:
		case REMAINDER_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't divide %2 by %3.");
			break;
		case APPROXIMATE_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't approximate %2 to %3.");
			break;
		case ROOT_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't take a square root of %2.");
			break;
		case CUBEROOT_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't take a cube root of %2.");
			break;
		case NEGATE_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't negate %2.");
			break;
		default:
			Problems__issue_problem_segment(
				"In '%1', I can't perform this arithmetic operation on %2 and %3.");
			break;
	}
	Problems__issue_problem_end();
	return;

}
#line 252 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
;
	if (Str__len(defn) == 0) {
		if (Kinds__FloatingPoint__uses_floating_point(KX))
			defn = Kinds__Behaviour__get_arithmetic_schema(operation, K_real_number, K_real_number);
		else
			defn = Kinds__Behaviour__get_arithmetic_schema(operation, K_number, K_number);
	}
	if ((Str__len(defn) == 0) || (Str__eq(defn, TL_IS_6519)))
		
{
#line 266 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
	WRITE("0");
	Problems__quote_source(1, current_sentence);
	Problems__quote_kind(2, KX);
	Problems__quote_kind(3, KY);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_ArithmeticImpossible));
	switch (operation) {
		case PLUS_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't add %2 and %3.");
			break;
		case MINUS_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't subtract %2 from %3.");
			break;
		case TIMES_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't multiply %2 and %3.");
			break;
		case DIVIDE_OPERATION:
		case REMAINDER_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't divide %2 by %3.");
			break;
		case APPROXIMATE_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't approximate %2 to %3.");
			break;
		case ROOT_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't take a square root of %2.");
			break;
		case CUBEROOT_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't take a cube root of %2.");
			break;
		case NEGATE_OPERATION:
			Problems__issue_problem_segment(
				"In '%1', I can't negate %2.");
			break;
		default:
			Problems__issue_problem_segment(
				"In '%1', I can't perform this arithmetic operation on %2 and %3.");
			break;
	}
	Problems__issue_problem_end();
	return;

}
#line 260 "inform7/imperative-module/Chapter 5/Compile Arithmetic.w"
;
	WRITE("%S", defn);
	if (modulus > 0) WRITE(", %d)", modulus);
}
