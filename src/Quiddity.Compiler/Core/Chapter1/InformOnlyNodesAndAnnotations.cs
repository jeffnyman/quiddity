// Ported from Inform 7, core module: Chapter 1/Inform-Only Nodes and Annotations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public const long DefnContNt = 2147483684; // DEFN_CONT_NT
    public const long AllowedNt = 2147483685; // ALLOWED_NT
    public const long EveryNt = 2147483686; // EVERY_NT
    public const long AdjectiveNt = 2147483687; // ADJECTIVE_NT
    public const long PropertycalledNt = 2147483688; // PROPERTYCALLED_NT
    public const long CreatedNt = 2147483689; // CREATED_NT
    public const int CodeNcat = 5; // CODE_NCAT
    public const long InvocationListNt = 2147483690; // INVOCATION_LIST_NT
    public const long CodeBlockNt = 2147483691; // CODE_BLOCK_NT
    public const long InvocationListSayNt = 2147483692; // INVOCATION_LIST_SAY_NT
    public const long InvocationNt = 2147483693; // INVOCATION_NT
    public const long VoidContextNt = 2147483694; // VOID_CONTEXT_NT
    public const long RvalueContextNt = 2147483695; // RVALUE_CONTEXT_NT
    public const long LvalueContextNt = 2147483696; // LVALUE_CONTEXT_NT
    public const long LvalueTrContextNt = 2147483697; // LVALUE_TR_CONTEXT_NT
    public const long SpecificRvalueContextNt = 2147483698; // SPECIFIC_RVALUE_CONTEXT_NT
    public const long MatchingRvalueContextNt = 2147483699; // MATCHING_RVALUE_CONTEXT_NT
    public const long NewLocalContextNt = 2147483700; // NEW_LOCAL_CONTEXT_NT
    public const long LvalueLocalContextNt = 2147483701; // LVALUE_LOCAL_CONTEXT_NT
    public const long ConditionContextNt = 2147483702; // CONDITION_CONTEXT_NT
    public const int RvalueNcat = 6; // RVALUE_NCAT
    public const long ConstantNt = 2147483703; // CONSTANT_NT
    public const long PhraseToDecideValueNt = 2147483704; // PHRASE_TO_DECIDE_VALUE_NT
    public const int LvalueNcat = 7; // LVALUE_NCAT
    public const long LocalVariableNt = 2147483705; // LOCAL_VARIABLE_NT
    public const long NonlocalVariableNt = 2147483706; // NONLOCAL_VARIABLE_NT
    public const long PropertyValueNt = 2147483707; // PROPERTY_VALUE_NT
    public const long TableEntryNt = 2147483708; // TABLE_ENTRY_NT
    public const long ListEntryNt = 2147483709; // LIST_ENTRY_NT
    public const int CondNcat = 8; // COND_NCAT
    public const long LogicalNotNt = 2147483710; // LOGICAL_NOT_NT
    public const long LogicalTenseNt = 2147483711; // LOGICAL_TENSE_NT
    public const long LogicalAndNt = 2147483712; // LOGICAL_AND_NT
    public const long LogicalOrNt = 2147483713; // LOGICAL_OR_NT
    public const long TestPropositionNt = 2147483714; // TEST_PROPOSITION_NT
    public const long TestPhraseOptionNt = 2147483715; // TEST_PHRASE_OPTION_NT
    public const long TestValueNt = 2147483716; // TEST_VALUE_NT
    public const int UnitAnnot = 25; // unit_ANNOT
    public const int BeatDefinedHereAnnot = 26; // beat_defined_here_ANNOT
    public const int ClassifiedAnnot = 27; // classified_ANNOT
    public const int ClearsPronounsAnnot = 28; // clears_pronouns_ANNOT
    public const int DialogueBeatClauseAnnot = 29; // dialogue_beat_clause_ANNOT
    public const int DialogueChoiceClauseAnnot = 30; // dialogue_choice_clause_ANNOT
    public const int DialogueLineClauseAnnot = 31; // dialogue_line_clause_ANNOT
    public const int ImpdefAnnot = 32; // impdef_ANNOT
    public const int ImplicitInCreationOfAnnot = 33; // implicit_in_creation_of_ANNOT
    public const int ImplicitnessCountAnnot = 34; // implicitness_count_ANNOT
    public const int InterpretationOfSubjectAnnot = 35; // interpretation_of_subject_ANNOT
    public const int VerbProblemIssuedAnnot = 36; // verb_problem_issued_ANNOT
    public const int YouCanIgnoreAnnot = 37; // you_can_ignore_ANNOT
    public const int CategoryOfI6TranslationAnnot = 38; // category_of_I6_translation_ANNOT
    public const int CorrespondingKindAnnot = 39; // corresponding_kind_ANNOT
    public const int CreationPropositionAnnot = 40; // creation_proposition_ANNOT
    public const int CreationSiteAnnot = 41; // creation_site_ANNOT
    public const int DefnLanguageAnnot = 42; // defn_language_ANNOT
    public const int EvaluationAnnot = 43; // evaluation_ANNOT
    public const int ExplicitGenderMarkerAnnot = 44; // explicit_gender_marker_ANNOT
    public const int LpeOptionsAnnot = 45; // lpe_options_ANNOT
    public const int LpeMinAnnot = 46; // lpe_min_ANNOT
    public const int LpeMaxAnnot = 47; // lpe_max_ANNOT
    public const int LpeDigitsAnnot = 48; // lpe_digits_ANNOT
    public const int LpeValuesAnnot = 49; // lpe_values_ANNOT
    public const int MultiplicityAnnot = 50; // multiplicity_ANNOT
    public const int NewRelationHereAnnot = 51; // new_relation_here_ANNOT
    public const int NowhereAnnot = 52; // nowhere_ANNOT
    public const int PredicateAnnot = 53; // predicate_ANNOT
    public const int QuantAnnot = 54; // quant_ANNOT
    public const int QuantificationParameterAnnot = 55; // quantification_parameter_ANNOT
    public const int RefinedAnnot = 56; // refined_ANNOT
    public const int RowAmendableAnnot = 57; // row_amendable_ANNOT
    public const int RulePlacementSenseAnnot = 58; // rule_placement_sense_ANNOT
    public const int SubjectAnnot = 59; // subject_ANNOT
    public const int TableCellUnspecifiedAnnot = 60; // table_cell_unspecified_ANNOT
    public const int TurnedAlreadyAnnot = 61; // turned_already_ANNOT
    public const int ColonBlockCommandAnnot = 62; // colon_block_command_ANNOT
    public const int ControlStructureUsedAnnot = 63; // control_structure_used_ANNOT
    public const int EndControlStructureUsedAnnot = 64; // end_control_structure_used_ANNOT
    public const int EpistemologicalStatusAnnot = 65; // epistemological_status_ANNOT
    public const int FromTextSubstitutionAnnot = 66; // from_text_substitution_ANNOT
    public const int IndentationLevelAnnot = 67; // indentation_level_ANNOT
    public const int KindOfNewVariableAnnot = 68; // kind_of_new_variable_ANNOT
    public const int KindRequiredByContextAnnot = 69; // kind_required_by_context_ANNOT
    public const int KindResultingAnnot = 70; // kind_resulting_ANNOT
    public const int KindVariableDeclarationsAnnot = 71; // kind_variable_declarations_ANNOT
    public const int ModalVerbAnnot = 72; // modal_verb_ANNOT
    public const int PhraseInvokedAnnot = 73; // phrase_invoked_ANNOT
    public const int PhraseOptionsInvokedAnnot = 74; // phrase_options_invoked_ANNOT
    public const int ResultsFromSplittingAnnot = 75; // results_from_splitting_ANNOT
    public const int SayAdjectiveAnnot = 76; // say_adjective_ANNOT
    public const int SayVerbAnnot = 77; // say_verb_ANNOT
    public const int SayVerbNegatedAnnot = 78; // say_verb_negated_ANNOT
    public const int SspClosingSegmentWnAnnot = 79; // ssp_closing_segment_wn_ANNOT
    public const int SspSegmentCountAnnot = 80; // ssp_segment_count_ANNOT
    public const int SuppressNewlinesAnnot = 81; // suppress_newlines_ANNOT
    public const int TokenAsParsedAnnot = 82; // token_as_parsed_ANNOT
    public const int TokenCheckToDoAnnot = 83; // token_check_to_do_ANNOT
    public const int TokenToBeParsedAgainstAnnot = 84; // token_to_be_parsed_against_ANNOT
    public const int UnprovenAnnot = 85; // unproven_ANNOT
    public const int ConditionTenseAnnot = 86; // condition_tense_ANNOT
    public const int ConstantActivityAnnot = 87; // constant_activity_ANNOT
    public const int ConstantBinaryPredicateAnnot = 88; // constant_binary_predicate_ANNOT
    public const int ConstantConstantPhraseAnnot = 89; // constant_constant_phrase_ANNOT
    public const int ConstantEnumerationAnnot = 90; // constant_enumeration_ANNOT
    public const int ConstantEquationAnnot = 91; // constant_equation_ANNOT
    public const int ConstantInstanceAnnot = 92; // constant_instance_ANNOT
    public const int ConstantLocalVariableAnnot = 93; // constant_local_variable_ANNOT
    public const int ConstantNamedRulebookOutcomeAnnot = 94; // constant_named_rulebook_outcome_ANNOT
    public const int ConstantNonlocalVariableAnnot = 95; // constant_nonlocal_variable_ANNOT
    public const int ConstantNumberAnnot = 96; // constant_number_ANNOT
    public const int ConstantPropertyAnnot = 97; // constant_property_ANNOT
    public const int ConstantRuleAnnot = 98; // constant_rule_ANNOT
    public const int ConstantRulebookAnnot = 99; // constant_rulebook_ANNOT
    public const int ConstantTableAnnot = 100; // constant_table_ANNOT
    public const int ConstantTableColumnAnnot = 101; // constant_table_column_ANNOT
    public const int ConstantTextAnnot = 102; // constant_text_ANNOT
    public const int ConstantUseOptionAnnot = 103; // constant_use_option_ANNOT
    public const int ConstantVerbFormAnnot = 104; // constant_verb_form_ANNOT
    public const int ConstantVersionNumberAnnot = 105; // constant_version_number_ANNOT
    public const int ConvertedSnAnnot = 106; // converted_SN_ANNOT
    public const int ExplicitInameAnnot = 107; // explicit_iname_ANNOT
    public const int ExplicitLiteralAnnot = 108; // explicit_literal_ANNOT
    public const int IsPhraseOptionAnnot = 109; // is_phrase_option_ANNOT
    public const int KindOfValueAnnot = 110; // kind_of_value_ANNOT
    public const int NothingObjectAnnot = 111; // nothing_object_ANNOT
    public const int PhraseOptionAnnot = 112; // phrase_option_ANNOT
    public const int PropertyNameUsedAsNounAnnot = 113; // property_name_used_as_noun_ANNOT
    public const int PropositionAnnot = 114; // proposition_ANNOT
    public const int RecordAsSelfAnnot = 115; // record_as_self_ANNOT
    public const int ResponseCodeAnnot = 116; // response_code_ANNOT
    public const int SaveSelfAnnot = 117; // save_self_ANNOT
    public const int SelfObjectAnnot = 118; // self_object_ANNOT
    public const int TenseMarkerAnnot = 119; // tense_marker_ANNOT
    public const int TextUnescapedAnnot = 120; // text_unescaped_ANNOT
    public const long ActionNt = 2147483648; // ACTION_NT
    public const int NoDefinedNcatValues = 9; // NO_DEFINED_NCAT_VALUES
}

public static partial class CoreSyntax
{
    public static void CreateNodeTypes(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__create_node_types");

    public static void GrantParentagePermissions(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__grant_parentage_permissions");

    public static int ParentageExceptions(CompilerModule cm, uint tParent, int catParent, uint tChild, int catChild) =>
        throw Seam.NotPorted("CoreSyntax__parentage_exceptions");

    public static int Immutable(CompilerModule cm, uint t) =>
        throw Seam.NotPorted("CoreSyntax__immutable");

    public static int SecondLevel(CompilerModule cm, uint t) =>
        throw Seam.NotPorted("CoreSyntax__second_level");

    public static void DeclareAnnotations(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__declare_annotations");

    public static void GrantAnnotationPermissions(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__grant_annotation_permissions");

    public static void DeclareUnit(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__declare_unit");

    public static void WriteUnitANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_unit_ANNOT");

    public static void GrantUnitPermissions(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__grant_unit_permissions");

    public static void DeclareL2Annotations(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__declare_L2_annotations");

    public static void WriteBeatDefinedHereANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_beat_defined_here_ANNOT");

    public static void WriteClassifiedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_classified_ANNOT");

    public static void WriteClearsPronounsANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_clears_pronouns_ANNOT");

    public static void WriteDialogueBeatClauseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_dialogue_beat_clause_ANNOT");

    public static void WriteDialogueLineClauseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_dialogue_line_clause_ANNOT");

    public static void WriteDialogueChoiceClauseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_dialogue_choice_clause_ANNOT");

    public static void WriteImpdefANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_impdef_ANNOT");

    public static void WriteImplicitInCreationOfANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_implicit_in_creation_of_ANNOT");

    public static void WriteImplicitnessCountANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_implicitness_count_ANNOT");

    public static void WriteInterpretationOfSubjectANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_interpretation_of_subject_ANNOT");

    public static void WriteVerbProblemIssuedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_verb_problem_issued_ANNOT");

    public static void WriteYouCanIgnoreANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_you_can_ignore_ANNOT");

    public static void GrantL2Permissions(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__grant_L2_permissions");

    public static void DeclareL3Annotations(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__declare_L3_annotations");

    public static void WriteCategoryOfI6TranslationANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_category_of_I6_translation_ANNOT");

    public static void WriteCreationPropositionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_creation_proposition_ANNOT");

    public static void WriteCreationSiteANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_creation_site_ANNOT");

    public static void WriteDefnLanguageANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_defn_language_ANNOT");

    public static void WriteEvaluationANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_evaluation_ANNOT");

    public static void WriteExplicitGenderMarkerANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_explicit_gender_marker_ANNOT");

    public static void WriteLpeOptionsANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_lpe_options_ANNOT");

    public static void WriteLpeMaxANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_lpe_max_ANNOT");

    public static void WriteLpeMinANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_lpe_min_ANNOT");

    public static void WriteLpeDigitsANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_lpe_digits_ANNOT");

    public static void WriteLpeValuesANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_lpe_values_ANNOT");

    public static void WriteCorrespondingKindANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_corresponding_kind_ANNOT");

    public static void WriteMultiplicityANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_multiplicity_ANNOT");

    public static void WriteNewRelationHereANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_new_relation_here_ANNOT");

    public static void WriteNowhereANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_nowhere_ANNOT");

    public static void WritePredicateANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_predicate_ANNOT");

    public static void WriteQuantANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_quant_ANNOT");

    public static void WriteQuantificationParameterANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_quantification_parameter_ANNOT");

    public static void WriteRefinedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_refined_ANNOT");

    public static void WriteRowAmendableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_row_amendable_ANNOT");

    public static void WriteRulePlacementSenseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_rule_placement_sense_ANNOT");

    public static void WriteSubjectANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_subject_ANNOT");

    public static void WriteTableCellUnspecifiedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_table_cell_unspecified_ANNOT");

    public static void WriteTurnedAlreadyANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_turned_already_ANNOT");

    public static void GrantL3Permissions(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__grant_L3_permissions");

    public static void DeclareCodeAnnotations(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__declare_code_annotations");

    public static void WriteColonBlockCommandANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_colon_block_command_ANNOT");

    public static void WriteControlStructureUsedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_control_structure_used_ANNOT");

    public static void WriteEndControlStructureUsedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_end_control_structure_used_ANNOT");

    public static void WriteEpistemologicalStatusANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_epistemological_status_ANNOT");

    public static void WriteFromTextSubstitutionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_from_text_substitution_ANNOT");

    public static void WriteIndentationLevelANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_indentation_level_ANNOT");

    public static void WriteKindOfNewVariableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_kind_of_new_variable_ANNOT");

    public static void WriteKindRequiredByContextANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_kind_required_by_context_ANNOT");

    public static void WriteKindResultingANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_kind_resulting_ANNOT");

    public static void WriteKindVariableDeclarationsANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_kind_variable_declarations_ANNOT");

    public static void WriteModalVerbANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_modal_verb_ANNOT");

    public static void WritePhraseInvokedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_phrase_invoked_ANNOT");

    public static void WritePhraseOptionsInvokedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_phrase_options_invoked_ANNOT");

    public static void WriteResultsFromSplittingANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_results_from_splitting_ANNOT");

    public static void WriteSayAdjectiveANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_say_adjective_ANNOT");

    public static void WriteSayVerbANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_say_verb_ANNOT");

    public static void WriteSayVerbNegatedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_say_verb_negated_ANNOT");

    public static void WriteSspClosingSegmentWnANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_ssp_closing_segment_wn_ANNOT");

    public static void WriteSspSegmentCountANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_ssp_segment_count_ANNOT");

    public static void WriteSuppressNewlinesANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_suppress_newlines_ANNOT");

    public static void WriteTokenAsParsedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_token_as_parsed_ANNOT");

    public static void WriteTokenCheckToDoANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_token_check_to_do_ANNOT");

    public static void WriteTokenToBeParsedAgainstANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_token_to_be_parsed_against_ANNOT");

    public static void WriteUnprovenANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_unproven_ANNOT");

    public static void GrantCodePermissions(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__grant_code_permissions");

    public static void DeclareSpecAnnotations(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__declare_spec_annotations");

    public static void WriteConstantActivityANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_activity_ANNOT");

    public static void WriteConstantBinaryPredicateANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_binary_predicate_ANNOT");

    public static void WriteConstantConstantPhraseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_constant_phrase_ANNOT");

    public static void WriteConstantEquationANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_equation_ANNOT");

    public static void WriteConstantInstanceANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_instance_ANNOT");

    public static void WriteConstantLocalVariableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_local_variable_ANNOT");

    public static void WriteConstantNamedRulebookOutcomeANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_named_rulebook_outcome_ANNOT");

    public static void WriteConstantNonlocalVariableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_nonlocal_variable_ANNOT");

    public static void WriteConstantPropertyANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_property_ANNOT");

    public static void WriteConstantRuleANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_rule_ANNOT");

    public static void WriteConstantRulebookANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_rulebook_ANNOT");

    public static void WriteConstantTableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_table_ANNOT");

    public static void WriteConstantTableColumnANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_table_column_ANNOT");

    public static void WriteConstantTextANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_text_ANNOT");

    public static void WriteConstantUseOptionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_use_option_ANNOT");

    public static void WriteConstantVerbFormANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_verb_form_ANNOT");

    public static void WriteConstantVersionNumberANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_version_number_ANNOT");

    public static void WriteConditionTenseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_condition_tense_ANNOT");

    public static void WriteConstantEnumerationANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_enumeration_ANNOT");

    public static void WriteConstantNumberANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_constant_number_ANNOT");

    public static void WriteConvertedSNANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_converted_SN_ANNOT");

    public static void WriteExplicitInameANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_explicit_iname_ANNOT");

    public static void WriteExplicitLiteralANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_explicit_literal_ANNOT");

    public static void WriteIsPhraseOptionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_is_phrase_option_ANNOT");

    public static void WriteKindOfValueANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_kind_of_value_ANNOT");

    public static void WriteNothingObjectANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_nothing_object_ANNOT");

    public static void WritePhraseOptionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_phrase_option_ANNOT");

    public static void WritePropertyNameUsedAsNounANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_property_name_used_as_noun_ANNOT");

    public static void WritePropositionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_proposition_ANNOT");

    public static void WriteRecordAsSelfANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_record_as_self_ANNOT");

    public static void WriteResponseCodeANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_response_code_ANNOT");

    public static void WriteSaveSelfANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_save_self_ANNOT");

    public static void WriteSelfObjectANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_self_object_ANNOT");

    public static void WriteTenseMarkerANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_tense_marker_ANNOT");

    public static void WriteTextUnescapedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("CoreSyntax__write_text_unescaped_ANNOT");

    public static void GrantSpecPermissions(CompilerModule cm) =>
        throw Seam.NotPorted("CoreSyntax__grant_spec_permissions");

    public static void AllowAnnotationToSpecification(CompilerModule cm, int annot) =>
        throw Seam.NotPorted("CoreSyntax__allow_annotation_to_specification");

    public static void CopyAnnotations(CompilerModule cm, ParseNodeAnnotation? to, ParseNodeAnnotation? from) =>
        throw Seam.NotPorted("CoreSyntax__copy_annotations");
}
