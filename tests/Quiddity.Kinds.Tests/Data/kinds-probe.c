/* Probe of the kinds module, for behavior which upstream's kinds-test cases do not
 * cover: loading every kit's Neptune files and dumping the full state of every kind
 * constructor, macro, star template and property set; parsing and writing a wide range
 * of kinds; conformance, compatibility, joins and meets over a matrix of kinds;
 * arithmetic on kinds and unit derivations; scalings; promotion to real arithmetic;
 * kind variables and substitution; subkinds and the errors they can cause; the errors
 * of malformed Neptune files; and the transcription of star templates into sentences.
 * The module's debugging log aspects are switched on throughout.
 * KindsProbeTests makes the same calls and compares its output with this probe's
 * transcripts (kinds-oracle-*.txt).
 *
 * The probe includes the reference build's tangled kinds-test.c, with its main renamed,
 * so it runs the module exactly as configured in that tool. Standard output is
 * unbuffered, so that it interleaves with standard error as the test expects.
 * Regenerate on Linux, from this directory:
 *   clang -std=c11 -w -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX \
 *     -DTANGLED='"<reference>/inform/services/kinds-test/Tangled/kinds-test.c"' \
 *     kinds-probe.c -o kinds-probe -lm -pthread
 *   for mode in kits kits16 errors; do
 *     ./kinds-probe <reference>/inform/services/kinds-test/Tangled/Syntax.preform \
 *       <reference>/inform/inform7/Internal/Extensions $mode > kinds-oracle-$mode.txt 2>&1
 *   done */
#define main kinds_test_main
#include TANGLED
#undef main

static text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

static void Heading(const char *s) { PRINT("\n== %s\n", s); }

static text_stream *Name(text_stream *S) { return (S)?S:T("-"); }

static const char *Ext = NULL;

static void LoadKit(const char *ext, const char *kit, const char *file) {
	TEMPORARY_TEXT(P)
	WRITE_TO(P, "%s/Graham Nelson/%s/Materials/Inter/%s/kinds/%s", Ext, ext, kit, file);
	PRINT("-- load %s/%s\n", kit, file);
	NeptuneFiles__load(Filenames__from_text(P));
	DISCARD_TEXT(P)
}

/* Parses text as a kind with <k-kind>, or NULL. */
static kind *K(const char *s) {
	wording W = Feeds__feed_text(T(s));
	if (Preform__parse_nt_against_word_range(k_kind_NTM, W, NULL, NULL))
		return most_recent_result_p;
	return NULL;
}

static void Dimensions(unit_sequence *us) {
	Kinds__Dimensions__logger(STDOUT, us);
}

static void DumpConstructor(kind_constructor *con) {
	PRINT("con %d %S: group %d arity %d variance %d/%d tupling %d/%d\n",
		con->allocation_id, con->explicit_identifier, con->group, con->constructor_arity,
		con->variance[0], con->variance[1], con->tupling[0], con->tupling[1]);
	wording S = KindConstructors__get_name(con, FALSE);
	wording P = KindConstructors__get_name(con, TRUE);
	PRINT("  names <%W> <%W> noun %d cached %d defined %d superkind-set %d\n", S, P,
		(con->dt_tag)?1:0, (con->cached_kind)?1:0,
		(con->where_defined_in_source_text)?1:0, (con->superkind_set_at)?1:0);
	PRINT("  incompletely %d next-free %d ccm %d forbid %d default '%S' coincide %d\n",
		con->is_incompletely_defined, con->next_free_value, con->constant_compilation_method,
		con->forbid_assertion_creation, Name(con->default_value), con->can_coincide_with_property);
	PRINT("  compare '%S' dimensionless %d form ", Name(con->comparison_routine), con->dimensionless);
	Dimensions(&(con->dimensional_form));
	PRINT(" fixed %d relative %S class %d\n", con->dimensional_form_fixed,
		(con->relative_kind)?(con->relative_kind->explicit_identifier):T("-"), con->class_number);
	for (dimensional_rule *dimr = con->dim_rules.multiplications; dimr; dimr = dimr->next)
		PRINT("  times %u = %u\n", dimr->right, dimr->outcome);
	PRINT("  blocks %d/%d/%d exchange %d distinguish '%S' loop '%S'\n",
		con->short_block_size, con->long_block_size, con->flexible_long_block_size,
		con->can_exchange, Name(con->distinguish_function), Name(con->loop_domain_schema));
	kind_constructor_instance *kci;
	LOOP_OVER_LINKED_LIST(kci, kind_constructor_instance, con->instances)
		PRINT("  instance '%S' = '%S' = %d (%d)\n", kci->natural_language_name, kci->identifier,
			kci->value, kci->value_specified);
	PRINT("  say '%S' actions '%S' understand '%S' recognise '%S'\n", Name(con->print_identifier),
		Name(con->ACTIONS_identifier), Name(con->understand_function), Name(con->recognise_function));
	PRINT("  functions '%S' '%S' '%S' '%S' '%S' '%S' '%S' '%S' '%S' '%S' '%S'\n",
		Name(con->create_function), Name(con->cast_function), Name(con->copy_function),
		Name(con->copy_short_block_function), Name(con->quick_copy_function),
		Name(con->destroy_function), Name(con->make_mutable_function), Name(con->hash_function),
		Name(con->long_block_size_function), Name(con->serialise_function),
		Name(con->unserialise_function));
	for (int op=0; op<NO_DEFINED_OPERATION_VALUES; op++) {
		arithmetic_schema *ars;
		LOOP_OVER_LINKED_LIST(ars, arithmetic_schema, con->arithmetic_schemas[op])
			PRINT("  schema %d: '%S' '%S' '%S'\n", op, Name(ars->operands_unparsed[0]),
				Name(ars->operands_unparsed[1]), Name(ars->schema));
	}
	PRINT("  modulus %d spec '%S' index '%S' '%S' '%S' priority %d linguistic %d grey %d doc '%S'\n",
		con->arithmetic_modulus, Name(con->specification_text), Name(con->index_default_value),
		Name(con->index_minimum_value), Name(con->index_maximum_value), con->index_priority,
		con->linguistic, con->indexed_grey_if_empty, Name(con->documentation_reference));
	for (kind_constructor_casting_rule *dtcr = con->first_casting_rule; dtcr;
		dtcr = dtcr->next_casting_rule)
		PRINT("  cast from '%S' %S\n", Name(dtcr->cast_from_kind_unparsed),
			(dtcr->cast_from_kind)?(dtcr->cast_from_kind->explicit_identifier):T("-"));
	for (kind_constructor_instance_rule *dti = con->first_instance_rule; dti;
		dti = dti->next_instance_rule)
		PRINT("  instance of '%S' %S\n", Name(dti->instance_of_this_unparsed),
			(dti->instance_of_this)?(dti->instance_of_this->explicit_identifier):T("-"));
	for (kind_constructor_comparison_schema *dtcs = con->first_comparison_schema; dtcs;
		dtcs = dtcs->next_comparison_schema)
		PRINT("  comparison '%S' '%S'\n", Name(dtcs->comparator_unparsed), Name(dtcs->comparison_schema));
}

static void DumpAll(void) {
	Heading("constructors");
	kind_constructor *con;
	LOOP_OVER(con, kind_constructor) DumpConstructor(con);
	Heading("macros");
	kind_macro_definition *tmd;
	LOOP_OVER(tmd, kind_macro_definition) {
		PRINT("macro %S: %d lines\n", tmd->kind_macro_name, tmd->kind_macro_line_count);
		for (int i=0; i<tmd->kind_macro_line_count; i++) {
			single_kind_command stc = tmd->kind_macro_line[i];
			PRINT("  %s %d %d '%S' '%S' %d\n", stc.which_kind_command->text_of_command,
				stc.boolean_argument, stc.numeric_argument, stc.textual_argument,
				stc.constructor_argument, stc.ccm_argument);
		}
	}
	Heading("templates");
	kind_template_definition *ttd;
	LOOP_OVER(ttd, kind_template_definition)
		PRINT("template %S:\n%S", ttd->template_name, ttd->template_text);
	star_invention *I;
	LOOP_OVER(I, star_invention)
		PRINT("invention %S for %S\n", I->template->template_name, I->apropos->explicit_identifier);
	additional_property_set *set;
	LOOP_OVER(set, additional_property_set) {
		PRINT("properties of %S\n", set->owner_name);
		additional_property *ap;
		LOOP_OVER_LINKED_LIST(ap, additional_property, set->properties)
			PRINT("  %d %S = %S\n", ap->attr, ap->property_name, ap->value_text);
	}
	Heading("familiar");
	kind *familiar[] = { K_value, K_stored_value, K_pointer_value, K_sayable_value,
		K_understandable_value, K_arithmetic_value, K_real_arithmetic_value, K_enumerated_value,
		K_void, K_nil, K_unknown, K_equation, K_grammatical_gender, K_natural_language,
		K_number, K_object, K_abstract_object, K_real_number, K_response, K_snippet, K_table,
		K_text, K_truth_state, K_unicode_character, K_use_option, K_verb, K_version_number,
		K_rulebook_outcome, K_understanding };
	for (int i=0; i<(int) (sizeof(familiar)/sizeof(kind *)); i++)
		PRINT("%d: %u\n", i, familiar[i]);
	kind_constructor *cons[] = { CON_TUPLE_ENTRY, CON_VOID, CON_NIL, CON_UNKNOWN,
		CON_INTERMEDIATE, CON_KIND_VARIABLE, CON_list_of, CON_description, CON_relation,
		CON_rule, CON_rulebook, CON_activity, CON_phrase, CON_property, CON_table_column,
		CON_combination, CON_variable };
	for (int i=0; i<(int) (sizeof(cons)/sizeof(kind_constructor *)); i++)
		PRINT("%d: %S\n", i, (cons[i])?(cons[i]->explicit_identifier):T("-"));
	PRINT("base kinds:");
	kind *B;
	LOOP_OVER_BASE_KINDS(B) PRINT(" %u", B);
	PRINT("\n");
}

static const char *kind_texts[] = {
	"number", "real number", "text", "truth state", "object", "value", "arithmetic value",
	"real arithmetic value", "enumerated value", "sayable value", "understandable value",
	"pointer value", "stored value", "list of numbers", "list of texts", "lists of numbers",
	"list of lists of numbers", "list of values", "list", "relation of numbers",
	"relation of numbers to texts", "relation", "relation of objects to objects",
	"phrase number -> text", "phrase (number, text) -> nothing", "phrase nothing -> number",
	"phrase (number, number, number) -> list of numbers", "phrase number -> (phrase number -> number)",
	"phrase (phrase number -> number) -> number", "phrase value -> value",
	"rule", "rulebook", "number based rule", "text based rulebook producing a number",
	"object-based rulebook", "object based rulebook producing a number",
	"object-based rule producing text", "object-based rule producing a text",
	"object-based rule", "action-based rule", "action-based rulebook", "indexed text",
	"indexed texts", "stored action", "either-or property", "number valued property",
	"property", "truth state valued property", "texts valued table column",
	"table column", "activity on numbers", "activity", "activity on nothing",
	"description of numbers", "description", "combination (number, text)", "number variable",
	"time", "scene", "figure name", "sound name", "external file", "internal file",
	"version number", "unicode character", "use option", "verb", "response", "snippet",
	"action name", "glk window type", "dialogue beat", "the number", "a number",
	"(number)", "((list of (numbers)))", "list of (texts)", "frog", "list of frogs",
	"relation of numbers to", "phrase -> number", "K", "list of K", "value of kind K",
	"objects", "texts", "real numbers", "times", "number based rulebook producing nothing",
	NULL };

static void Kinds_(void) {
	Heading("kinds");
	for (int i=0; kind_texts[i]; i++) {
		kind *X = K(kind_texts[i]);
		PRINT("'%s': ", kind_texts[i]);
		if (X == NULL) { PRINT("no\n"); continue; }
		PRINT("%u / ", X);
		Kinds__Textual__write_plural(STDOUT, X);
		PRINT(" / ");
		Kinds__Textual__write_articled(STDOUT, X);
		PRINT(" / ");
		Kinds__Textual__write_as_HTML(STDOUT, X);
		PRINT("\n  def %d semi %d kok %d qn %d enum %d und %d block %d obj %d sub %d builtin %d neptune %d",
			Kinds__Behaviour__definite(X), Kinds__Behaviour__semidefinite(X),
			Kinds__Behaviour__is_kind_of_kind(X), Kinds__Behaviour__is_quasinumerical(X),
			Kinds__Behaviour__is_an_enumeration(X), Kinds__Behaviour__is_understandable(X),
			Kinds__Behaviour__uses_block_values(X), Kinds__Behaviour__is_object(X),
			Kinds__Behaviour__is_subkind_of_object(X), Kinds__Behaviour__is_built_in(X),
			Kinds__Behaviour__comes_from_Neptune(X));
		PRINT(" id %S cmp %S sb %d lb %d flb %d named %d signed %d fp %d dimless %d derived %d sf %d",
			Name(Kinds__Behaviour__get_identifier(X)), Name(Kinds__Behaviour__get_comparison_routine(X)),
			Kinds__Behaviour__get_short_block_size(X), Kinds__Behaviour__get_long_block_size(X),
			Kinds__Behaviour__get_flexible_long_block_size(X),
			Kinds__Behaviour__has_named_constant_values(X), Kinds__Behaviour__uses_signed_comparisons(X),
			Kinds__FloatingPoint__uses_floating_point(X), Kinds__Dimensions__dimensionless(X),
			Kinds__Dimensions__kind_is_derived(X), Kinds__Behaviour__scale_factor(X));
		PRINT(" arity %d super %u weak %u deref %u\n", Kinds__arity_of_constructor(X),
			Latticework__super(X), Kinds__weaken(X, K_object), Kinds__dereference_properties(X));
		for (int op=0; op<NO_DEFINED_OPERATION_VALUES; op++) {
			text_stream *S = Kinds__Behaviour__get_arithmetic_schema(op, X, X);
			if (S) PRINT("  schema %d: %S\n", op, S);
		}
	}
	Heading("prototypes");
	const char *protos[] = { "K", "list of K", "arithmetic value of kind K",
		"list of arithmetic values of kind K", "phrase K -> L", "value of kind K", NULL };
	for (int i=0; protos[i]; i++) {
		wording W = Feeds__feed_text(T(protos[i]));
		int r = Preform__parse_nt_against_word_range(k_kind_prototype_NTM, W, NULL, NULL);
		PRINT("'%s': %d", protos[i], r);
		if (r) PRINT(" %u", most_recent_result_p);
		PRINT("\n");
		r = Preform__parse_nt_against_word_range(k_kind_as_name_token_NTM, W, NULL, NULL);
		PRINT("  as name token: %d\n", r);
	}
	const char *names[] = { "name of kind of arithmetic value", "name of kind K",
		"name of kind of value K", "(name of kind number)", "name of kind of frog", NULL };
	for (int i=0; names[i]; i++) {
		wording W = Feeds__feed_text(T(names[i]));
		int r = Preform__parse_nt_against_word_range(k_kind_as_name_token_NTM, W, NULL, NULL);
		PRINT("'%s': %d", names[i], r);
		if ((r) && (most_recent_result_p)) PRINT(" %u", most_recent_result_p);
		PRINT("\n");
	}
}

static const char *matrix_texts[] = { "number", "real number", "text", "object", "value",
	"arithmetic value", "sayable value", "list of numbers", "list of values",
	"list of real numbers", "phrase number -> text", "phrase value -> text",
	"relation of numbers to texts", "time", "nothing", "scene", "number based rule", NULL };

static void Matrix(void) {
	Heading("matrix");
	kind *ks[32]; int n = 0;
	for (int i=0; matrix_texts[i]; i++) {
		if (strcmp(matrix_texts[i], "nothing") == 0) ks[n++] = K_nil;
		else ks[n++] = K(matrix_texts[i]);
	}
	for (int i=0; i<n; i++)
		for (int j=0; j<n; j++) {
			PRINT("%u | %u: conf %d compat %d join %u meet %u\n", ks[i], ks[j],
				Kinds__conforms_to(ks[i], ks[j]), Kinds__compatible(ks[i], ks[j]),
				Latticework__join(ks[i], ks[j]), Latticework__meet(ks[i], ks[j]));
		}
}

static void Units(void) {
	Heading("units");
	Log__set_aspect(KIND_CREATIONS_DA, TRUE);
	const char *units[] = { "length", "mass", "duration", "area", "velocity", "force",
		"energy", "angle", "frequency", "temperature", NULL };
	kind *us[16]; int n = 0;
	for (int i=0; units[i]; i++) {
		us[n] = Kinds__new_base(Feeds__feed_text(T(units[i])), K_value);
		PRINT("%s: %d\n", units[i], Kinds__Behaviour__convert_to_unit(us[n]));
		n++;
	}
	kind *L = us[0], *M = us[1], *D = us[2], *A = us[3], *V = us[4], *F = us[5],
		*E = us[6], *ANG = us[7], *FR = us[8], *TEMP = us[9];
	Kinds__Dimensions__dim_set_multiplication(L, L, A);
	Kinds__Dimensions__dim_set_multiplication(V, D, L);
	Kinds__Dimensions__dim_set_multiplication(M, V, F);
	Kinds__Dimensions__dim_set_multiplication(F, L, E);
	Kinds__Dimensions__dim_set_multiplication(L, ANG, L);
	Kinds__Dimensions__dim_set_multiplication(FR, D, K_number);
	Kinds__Dimensions__dim_set_multiplication(L, L, A);
	Kinds__Dimensions__dim_set_multiplication(A, L, E);
	Kinds__Dimensions__dim_set_multiplication(K_text, L, A);
	Kinds__Dimensions__dim_set_multiplication(Kinds__unary_con(CON_list_of, L), L, A);
	Kinds__Dimensions__dim_set_subtraction(TEMP, TEMP, ANG);
	Kinds__Dimensions__dim_set_subtraction(TEMP, L, ANG);
	Log__set_aspect(KIND_CREATIONS_DA, FALSE);
	Kinds__Dimensions__log_unit_analysis();
	kind *ak[] = { K_number, K_real_number, L, M, D, A, V, F, E, ANG, FR, TEMP, K_text, NULL };
	for (int i=0; ak[i]; i++) {
		for (int j=0; ak[j]; j++) {
			PRINT("%u, %u:", ak[i], ak[j]);
			for (int op=0; op<=TOTAL_OPERATION; op++) {
				kind *R = Kinds__Dimensions__arithmetic_on_kinds(ak[i], ak[j], op);
				PRINT(" %u", R);
			}
			PRINT("\n");
		}
		PRINT("%u unary:", ak[i]);
		for (int op=0; op<=TOTAL_OPERATION; op++)
			PRINT(" %u", Kinds__Dimensions__arithmetic_on_kinds(ak[i], NULL, op));
		PRINT("\n");
		for (int nn=1; nn<=3; nn++)
			for (int mm=1; mm<=3; mm++)
				PRINT("  ^%d/%d %u\n", nn, mm, Kinds__Dimensions__to_rational_power(ak[i], nn, mm));
	}
	kind *X = Kinds__Dimensions__arithmetic_on_kinds(V, V, TIMES_OPERATION);
	kind *Y = Kinds__Dimensions__arithmetic_on_kinds(X, M, TIMES_OPERATION);
	kind *Z = Kinds__Dimensions__arithmetic_on_kinds(L, FR, DIVIDE_OPERATION);
	kind *inter[] = { X, Y, Z, Kinds__Dimensions__arithmetic_on_kinds(X, X, TIMES_OPERATION), NULL };
	for (int i=0; inter[i]; i++) {
		PRINT("intermediate %u: ", inter[i]);
		Kinds__Textual__write(T("x"), inter[i]);
		TEMPORARY_TEXT(S)
		Kinds__Textual__write(S, inter[i]);
		PRINT("%S / ", S);
		Kinds__Dimensions__index_unit_sequence(STDOUT, Kinds__Behaviour__get_dimensional_form(inter[i]), TRUE);
		PRINT(" / sf %d eq-self %d eq-%u %d derived %d\n", Kinds__Behaviour__scale_factor(inter[i]),
			Kinds__eq(inter[i], inter[i]), Y, Kinds__eq(inter[i], Y), Kinds__Dimensions__kind_is_derived(inter[i]));
		DISCARD_TEXT(S)
	}
	for (int i=0; ak[i]; i++) {
		PRINT("%u: ", ak[i]);
		Kinds__Dimensions__index_unit_sequence(STDOUT, Kinds__Behaviour__get_dimensional_form(ak[i]), FALSE);
		PRINT(" / ");
		Kinds__Dimensions__index_unit_sequence(STDOUT, Kinds__Behaviour__get_dimensional_form(ak[i]), TRUE);
		PRINT(" / relative %u\n", Kinds__Dimensions__relative_kind(ak[i]));
	}
	int mm[][2] = { {12, 18}, {7, 5}, {1000, 60}, {1, 1}, {360, 1000}, {0, 0} };
	for (int i=0; mm[i][0]; i++)
		PRINT("gcd/lcm %d %d: %d %d\n", mm[i][0], mm[i][1],
			Kinds__Dimensions__gcd(mm[i][0], mm[i][1]), Kinds__Dimensions__lcm(mm[i][0], mm[i][1]));
	PRINT("multiplications:");
	kind *left, *right, *outcome; int wn;
	LOOP_OVER_MULTIPLICATIONS(left, right, outcome, wn)
		PRINT(" %u*%u=%u(%d)", left, right, outcome, wn);
	PRINT("\n");
}

static void Scalings(void) {
	Heading("scalings");
	int modes[] = { LP_SCALED_UP, LP_SCALED_DOWN, LP_SCALED_AT, 0 };
	int ints[] = { 1, 10, 1000, 7, 60 };
	double reals[] = { 1.0, 0.1, 1000.0, 2.5, 1e-7, 123456789.0, 3.0 };
	scaling_transformation bench = Kinds__Scalings__new(TRUE, LP_SCALED_AT, 1000, 1.0, 0, 0.0);
	Kinds__Scalings__determine_M(&bench, NULL, TRUE, FALSE, FALSE);
	Kinds__Scalings__describe(STDOUT, bench); PRINT("\n");
	scaling_transformation rbench = Kinds__Scalings__new(FALSE, LP_SCALED_AT, 1, 1.0, 0, 0.0);
	Kinds__Scalings__determine_M(&rbench, NULL, TRUE, FALSE, FALSE);
	Kinds__Scalings__describe(STDOUT, rbench); PRINT("\n");
	for (int mi=0; mi<4; mi++)
		for (int ii=0; ii<5; ii++) {
			for (int eq=0; eq<2; eq++) {
				scaling_transformation sc = Kinds__Scalings__new(TRUE, modes[mi], ints[ii], 1.0, ii, 0.0);
				int r = Kinds__Scalings__determine_M(&sc, &bench, FALSE, eq, (ii == 2)?TRUE:FALSE);
				Kinds__Scalings__describe(STDOUT, sc);
				int q, rem;
				Kinds__Scalings__value_to_quanta(2643, sc, &q, &rem);
				int lose = FALSE;
				scaling_transformation c = Kinds__Scalings__contract(sc, 3, &lose);
				PRINT(" -> %d; quantum %d q %d r %d enlarge %d contract %d %d cmp %d change %d m %d\n", r,
					Kinds__Scalings__quantum(sc), q, rem,
					Kinds__Scalings__get_integer_multiplier(Kinds__Scalings__enlarge(sc, 4)),
					c.int_M, lose, Kinds__Scalings__compare(sc, bench),
					Kinds__Scalings__involves_scale_change(sc), Kinds__Scalings__get_integer_multiplier(sc));
				Kinds__Scalings__convert_to_real(&sc);
				Kinds__Scalings__describe(STDOUT, sc); PRINT("\n");
			}
		}
	for (int mi=0; mi<4; mi++)
		for (int ri=0; ri<7; ri++) {
			scaling_transformation sc = Kinds__Scalings__new(FALSE, modes[mi], 1, reals[ri], 0, reals[(ri+1)%7]);
			int r = Kinds__Scalings__determine_M(&sc, &rbench, FALSE, (ri % 2)?TRUE:FALSE, FALSE);
			Kinds__Scalings__describe(STDOUT, sc);
			int lose = FALSE;
			scaling_transformation c = Kinds__Scalings__contract(sc, 3, &lose);
			PRINT(" -> %d; rq %g v2q %g enlarge %g contract %g %d cmp %d change %d\n", r,
				Kinds__Scalings__real_quantum(sc), Kinds__Scalings__real_value_to_quanta(12.5, sc),
				Kinds__Scalings__enlarge(sc, 4).real_M, c.real_M, lose,
				Kinds__Scalings__compare(sc, rbench), Kinds__Scalings__involves_scale_change(sc));
		}
	scaling_transformation first = Kinds__Scalings__new(TRUE, LP_SCALED_UP, 10, 1.0, 0, 0.0);
	Kinds__Scalings__determine_M(&first, NULL, TRUE, FALSE, FALSE);
	Kinds__Scalings__describe(STDOUT, first); PRINT("\n");
	scaling_transformation rfirst = Kinds__Scalings__new(FALSE, LP_SCALED_AT, 1, 2.0, 0, 0.0);
	Kinds__Scalings__determine_M(&rfirst, NULL, TRUE, FALSE, FALSE);
	Kinds__Scalings__describe(STDOUT, rfirst); PRINT("\n");
	scaling_transformation twice = Kinds__Scalings__new(TRUE, LP_SCALED_AT, 10, 1.0, 0, 0.0);
	Kinds__Scalings__determine_M(&twice, &bench, FALSE, FALSE, TRUE);
	Kinds__Scalings__describe(STDOUT, twice); PRINT("\n");
}

static void Generalised(void) {
	Heading("generalised kinds");
	kind *ks[] = { K_number, K_real_number, K_text, K("time"), NULL };
	for (int i=0; ks[i]; i++) {
		generalised_kind gK = Kinds__FloatingPoint__new_gk(ks[i]);
		Kinds__FloatingPoint__log_gk(gK); PRINT(" real %d -> ", Kinds__FloatingPoint__is_real(gK));
		generalised_kind R = Kinds__FloatingPoint__to_real(gK);
		Kinds__FloatingPoint__log_gk(R); PRINT(" -> ");
		generalised_kind I = Kinds__FloatingPoint__to_integer(R);
		Kinds__FloatingPoint__log_gk(I); PRINT(" -> ");
		Kinds__FloatingPoint__log_gk(Kinds__FloatingPoint__to_real(I));
		PRINT(" underlying %u int %u real %u\n", Kinds__FloatingPoint__underlying(I),
			Kinds__FloatingPoint__integer_equivalent(ks[i]), Kinds__FloatingPoint__real_equivalent(ks[i]));
	}
}

static void Variables(void) {
	Heading("variables");
	kind *A = Kinds__var_construction(1, NULL);
	kind *Kv = Kinds__var_construction(11, K_arithmetic_value);
	kind *L = Kinds__var_construction(12, NULL);
	kind *LK = Kinds__unary_con(CON_list_of, Kv);
	kind *LL = Kinds__unary_con(CON_list_of, L);
	kind *ph = Kinds__binary_con(CON_phrase,
		Kinds__binary_con(CON_TUPLE_ENTRY, L, K_void), LK);
	kind *things[] = { A, Kv, L, LK, LL, ph, NULL };
	for (int i=0; things[i]; i++) {
		PRINT("%u / ", things[i]); Kinds__Textual__write_plural(STDOUT, things[i]);
		PRINT(" def %d semi %d inv-K %d inv-L %d var %d stip %u\n",
			Kinds__Behaviour__definite(things[i]), Kinds__Behaviour__semidefinite(things[i]),
			Kinds__Behaviour__involves_var(things[i], 11), Kinds__Behaviour__involves_var(things[i], 12),
			Kinds__get_variable_number(things[i]), Kinds__get_variable_stipulation(things[i]));
	}
	kind *tests[] = { K_number, K_text, K_real_number, Kinds__unary_con(CON_list_of, K_number),
		Kinds__unary_con(CON_list_of, K_text), NULL };
	int modes[] = { MATCH_KIND_VARIABLES_AS_SYMBOLS, MATCH_KIND_VARIABLES_INFERRING_VALUES,
		MATCH_KIND_VARIABLES_AS_VALUES, MATCH_KIND_VARIABLES_AS_UNIVERSAL };
	Log__set_aspect(KIND_CHECKING_DA, TRUE);
	for (int mi=0; mi<4; mi++) {
		kind_checker_mode = modes[mi];
		for (int i=0; things[i]; i++)
			for (int j=0; tests[j]; j++) {
				int c1 = Kinds__compatible(tests[j], things[i]);
				int c2 = Kinds__conforms_to(tests[j], things[i]);
				int c3 = Kinds__compatible(things[i], tests[j]);
				PRINT("mode %d: %u vs %u: %d %d %d\n", modes[mi], tests[j], things[i], c1, c2, c3);
			}
		Latticework__show_variables();
	}
	Log__set_aspect(KIND_CHECKING_DA, FALSE);
	kind_checker_mode = MATCH_KIND_VARIABLES_AS_SYMBOLS;
	kind *slate[27];
	for (int i=0; i<27; i++) slate[i] = NULL;
	slate[11] = K_number; slate[12] = K_value;
	for (int i=0; things[i]; i++) {
		int changed = FALSE;
		kind *S = Kinds__substitute(things[i], slate, &changed, FALSE);
		int changed2 = FALSE;
		kind *S2 = Kinds__substitute(things[i], slate, &changed2, TRUE);
		int changed3 = FALSE;
		kind *S3 = Kinds__substitute(things[i], NULL, &changed3, FALSE);
		PRINT("subst %u: %u %d / %u %d / %u %d\n", things[i], S, changed, S2, changed2, S3, changed3);
	}
	kind_variable_declaration *kvd = CREATE(kind_variable_declaration);
	kvd->kv_number = 3; kvd->kv_value = K_text; kvd->next = NULL;
	kind *vals[27];
	Latticework__unpack_kvd(vals, kvd);
	PRINT("unpacked: %u %u\n", vals[3], vals[4]);
	kind *args[] = { K_number, K_text, LK };
	PRINT("function: %u / %u / %u\n", Kinds__function_kind(3, args, K_number),
		Kinds__function_kind(0, args, NULL), Kinds__function_kind(1, args, NULL));
	PRINT("pair: %u\n", Kinds__pair_kind(K_number, K_text));
	PRINT("contains: %d %d\n", Kinds__contains(ph, CON_list_of), Kinds__contains(ph, CON_relation));
	Latticework__show_frame_variables();
}

static void Subkinds(void) {
	Heading("subkinds");
	Log__set_aspect(KIND_CHANGES_DA, TRUE);
	Log__set_aspect(KIND_CREATIONS_DA, TRUE);
	kind *animal = Kinds__new_base(Feeds__feed_text(T("animal")), K_object);
	kind_relationship *KR = CREATE(kind_relationship); KR->sub = animal; KR->super = K_object;
	kind *dog = Kinds__new_base(Feeds__feed_text(T("dog")), animal);
	KR = CREATE(kind_relationship); KR->sub = dog; KR->super = animal;
	kind *colour = Kinds__new_base(Feeds__feed_text(T("colour")), K_value);
	Kinds__Behaviour__convert_to_enumeration(colour);
	kind *nl = Kinds__new_base(Feeds__feed_text(T("natural language")), K_value);
	kind *gg = Kinds__new_base(Feeds__feed_text(T("grammatical gender")), K_value);
	Kinds__Behaviour__convert_to_enumeration(gg);
	kind *ao = Kinds__new_base(Feeds__feed_text(T("abstract object")), K_object);
	PRINT("natural %u gender %u abstract %u latest %u\n", K_natural_language,
		K_grammatical_gender, K_abstract_object, latest_base_kind_of_value);
	kind *ks[] = { animal, dog, colour, nl, gg, ao, NULL };
	for (int i=0; ks[i]; i++) {
		PRINT("%u: super %u obj %d sub %d of-animal %d enum %d named %d next %d next %d uncertain %d\n",
			ks[i], Latticework__super(ks[i]), Kinds__Behaviour__is_object(ks[i]),
			Kinds__Behaviour__is_subkind_of_object(ks[i]),
			Kinds__Behaviour__is_object_of_kind(ks[i], animal),
			Kinds__Behaviour__is_an_enumeration(ks[i]),
			Kinds__Behaviour__has_named_constant_values(ks[i]),
			Kinds__Behaviour__new_enumerated_value(ks[i]),
			Kinds__Behaviour__new_enumerated_value(ks[i]),
			Kinds__Behaviour__is_uncertainly_defined(ks[i]));
		DumpConstructor(ks[i]->construct);
	}
	Kinds__make_subkind(dog, animal);
	Kinds__make_subkind(animal, dog);
	Kinds__make_subkind(dog, dog);
	Kinds__make_subkind(colour, K_number);
	Kinds__make_subkind(colour, K_value);
	Kinds__make_subkind_inner(animal, dog);
	Kinds__make_subkind_inner(dog, dog);
	PRINT("animal is understood: %d; dog conforms: %d %d\n",
		Kinds__Behaviour__is_understandable(animal), Kinds__conforms_to(dog, animal),
		Kinds__compatible(animal, dog));
	PRINT("join %u meet %u join %u meet %u\n", Latticework__join(dog, animal),
		Latticework__meet(dog, animal), Latticework__join(dog, colour), Latticework__meet(dog, colour));
	Log__set_aspect(KIND_CHANGES_DA, FALSE);
	Log__set_aspect(KIND_CREATIONS_DA, FALSE);
	Kinds__Behaviour__set_documentation_reference(dog, T("DOGS"));
	Kinds__Behaviour__set_specification_text(dog, T("A dog."));
	Kinds__Behaviour__set_range_number(dog, 7);
	PRINT("dog: %S %S %d\n", Kinds__Behaviour__get_documentation_reference(dog),
		Kinds__Behaviour__get_specification_text(dog), Kinds__Behaviour__get_range_number(dog));
	Kinds__Behaviour__convert_to_real(K("length"));
	PRINT("length: fp %d\n", Kinds__FloatingPoint__uses_floating_point(K("length")));
}

static void Templates(void) {
	Heading("templates");
	parse_node_tree *T1 = SyntaxTree__new();
	Sentences__break(T1, Feeds__feed_text(T("The cat is here. Section 1 - Cats")));
	StarTemplates__transcribe_all(T1);
	Node__log_tree(STDOUT, T1->root_node);
}

static void Literals(void) {
	Heading("literals");
	const char *lits[] = { "0", "12", "-12", "$FF", "$$1011", "(7)", " 9 ", "1a", "$G",
		"999999999999", "-$10", "( 42 )", "Z", "", "$", "12345678901234567890123456789012345678", NULL };
	for (int i=0; lits[i]; i++) {
		int bad = FALSE;
		int v = KindCommands__parse_literal_number(T(lits[i]), &bad);
		PRINT("'%s': %d %d\n", lits[i], v, bad);
	}
}

static void ParseVariableNames(void) {
	Heading("variable names");
	const char *names[] = { "A", "K", "Z", "a", "k", "Ks", "ks", "AB", "s", "S", "Ss", "", NULL };
	for (int i=0; names[i]; i++) {
		wording W = Feeds__feed_text(T(names[i]));
		vocabulary_entry *ve = (Wordings__nonempty(W))?Lexer__word(Wordings__first_wn(W)):NULL;
		PRINT("'%s': %d %d %d %d flag %d\n", names[i], Kinds__Textual__parse_variable(ve),
			(ve)?Kinds__Textual__parse_kind_variable_name(Vocabulary__get_exemplar(ve, TRUE), FALSE):-1,
			(ve)?Kinds__Textual__parse_kind_variable_name_singular(Vocabulary__get_exemplar(ve, TRUE)):-1,
			(ve)?((Preform__parse_nt_against_word_range(k_formal_variable_NTM, W, NULL, NULL))?most_recent_result:0):-1,
			(ve)?((ve->flags & KIND_FAST_MC)?1:0):-1);
	}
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
	LoadPreform__load(Filenames__from_text(T(argv[1])), NULL);
	Ext = argv[2];
	const char *mode = argv[3];
	DL = STDOUT;
	Streams__enable_debugging(DL);

	if (strcmp(mode, "errors") == 0) {
		Log__set_aspect(KIND_CREATIONS_DA, TRUE);
		LoadKit("Basic Inform.i7xd", "BasicInformKit", "Macros.neptune");
		LoadKit("Basic Inform.i7xd", "BasicInformKit", "Protocols.neptune");
		LoadKit("Basic Inform.i7xd", "BasicInformKit", "Core.neptune");
		LoadKit("Basic Inform.i7xd", "BasicInformKit", "Punctuation.neptune");
		PRINT("-- load bad.neptune\n");
		NeptuneFiles__load(Filenames__from_text(T("bad.neptune")));
		Log__set_aspect(KIND_CREATIONS_DA, FALSE);
		TEMPORARY_TEXT(cmd)
		WRITE_TO(cmd, "  new base WIDGET_TY {");
		NeptuneFiles__read_command(cmd, NULL);
		Str__clear(cmd); WRITE_TO(cmd, "singular: widget");
		NeptuneFiles__read_command(cmd, NULL);
		Str__clear(cmd); WRITE_TO(cmd, "nonsense: widget");
		NeptuneFiles__read_command(cmd, NULL);
		Str__clear(cmd); WRITE_TO(cmd, "}");
		NeptuneFiles__read_command(cmd, NULL);
		Str__clear(cmd); WRITE_TO(cmd, "conforms-to: VALUE_TY");
		NeptuneFiles__read_command(cmd, NULL);
		const char *more[] = { "invention *BAD {", "The <kind> has <nonsense> and <broken",
			"is ignored", "Done.", "}", "}", "new base WOTSIT_TY {", "singular: wotsit",
			"invent-source-text: *BAD", "terms: wonky", "instance: a = B = $Z", "}", NULL };
		for (int i=0; more[i]; i++) {
			Str__clear(cmd); WRITE_TO(cmd, "%s", more[i]);
			NeptuneFiles__read_command(cmd, NULL);
		}
		DISCARD_TEXT(cmd)
		DumpAll();
		Templates();
		Heading("dimension errors");
		kind *L = Kinds__new_base(Feeds__feed_text(T("length")), K_value);
		Kinds__Behaviour__convert_to_unit(L);
		kind *A = Kinds__new_base(Feeds__feed_text(T("area")), K_value);
		Kinds__Behaviour__convert_to_unit(A);
		Kinds__Dimensions__dim_set_multiplication(L, L, A);
		Kinds__Dimensions__dim_set_multiplication(L, L, A);
		Kinds__Dimensions__dim_set_multiplication(L, A, L);
		Kinds__Dimensions__dim_set_multiplication(Kinds__unary_con(CON_list_of, L), L, A);
		Kinds__Dimensions__dim_set_multiplication(K_text, L, A);
		Kinds__Dimensions__dim_set_subtraction(L, A, L);
		Kinds__Dimensions__dim_set_subtraction(K_text, A, L);
		Kinds__Dimensions__dim_set_subtraction(Kinds__unary_con(CON_list_of, L), A, L);
		scaling_transformation sc = Kinds__Scalings__new(TRUE, LP_SCALED_UP, 10, 1.0, 0, 0.0);
		Kinds__Scalings__determine_M(&sc, NULL, TRUE, FALSE, FALSE);
		Kinds__Scalings__determine_M(&sc, &sc, FALSE, FALSE, TRUE);
		Kinds__Scalings__describe(STDOUT, sc); PRINT("\n");
		PRINT("problem count %d\n", problem_count);
		PRINT("-- load missing.neptune\n");
		NeptuneFiles__load(Filenames__from_text(T("missing.neptune")));
		PRINT("not reached\n");
		return 0;
	}

	Log__set_aspect(KIND_CREATIONS_DA, TRUE);
	LoadKit("Basic Inform.i7xd", "BasicInformKit", "Macros.neptune");
	LoadKit("Basic Inform.i7xd", "BasicInformKit", "Protocols.neptune");
	LoadKit("Basic Inform.i7xd", "BasicInformKit", "Core.neptune");
	LoadKit("Basic Inform.i7xd", "BasicInformKit", "Punctuation.neptune");
	LoadKit("Basic Inform.i7xd", "BasicInformKit", "Files.neptune");
	if (strcmp(mode, "kits16") == 0) {
		LoadKit("Basic Inform.i7xd", "Architecture16Kit", "BasicIO.neptune");
	} else {
		LoadKit("Basic Inform.i7xd", "Architecture32Kit", "BasicIO.neptune");
		LoadKit("Basic Inform.i7xd", "Architecture32Kit", "Glk.neptune");
		LoadKit("Basic Inform.i7xd", "Architecture32Kit", "VersionNumbers.neptune");
	}
	LoadKit("Standard Rules.i7xd", "WorldModelKit", "Actions.neptune");
	LoadKit("Standard Rules.i7xd", "WorldModelKit", "Figures.neptune");
	LoadKit("Standard Rules.i7xd", "WorldModelKit", "Scenes.neptune");
	LoadKit("Standard Rules.i7xd", "WorldModelKit", "Sounds.neptune");
	LoadKit("Standard Rules.i7xd", "WorldModelKit", "Times.neptune");
	LoadKit("Standard Rules.i7xd", "CommandParserKit", "Parsing.neptune");
	LoadKit("Standard Rules.i7xd", "DialogueKit", "Dialogue.neptune");
	Log__set_aspect(KIND_CREATIONS_DA, FALSE);
	DumpAll();
	if (strcmp(mode, "kits16") == 0) { Templates(); return 0; }
	Kinds_();
	Matrix();
	Units();
	Scalings();
	Generalised();
	Variables();
	Subkinds();
	Templates();
	Literals();
	ParseVariableNames();
	PRINT("\nstatistics: %d %d %d\n", no_base_kinds_created, no_intermediate_kinds_created,
		no_constructed_kinds_created);
	return 0;
}
