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
    public const long ActionNt = 2147483717; // ACTION_NT
    public const int NoDefinedNcatValues = 9; // NO_DEFINED_NCAT_VALUES
}

public static partial class CoreSyntax
{
    private static SyntaxModule Sx(CompilerModule cm) => cm.Syntax;

    private static T? Get<T>(ParseNode? p, int id) where T : class => Annotations.ReadObject(p, id) as T;

    private static void W(CompilerModule cm, TextStream? OUT, string format, params ReadOnlySpan<object?> args) =>
        cm.Foundation.WriteTo(OUT, format, args);

    private static void NewType(CompilerModule cm, long t, string name, int min, int max, int cat, int flags) =>
        NodeType.New(Sx(cm), (uint)t, Str.Literal(name), min, max, cat, flags);

    public static void CreateNodeTypes(CompilerModule cm)
    {
        const int Inf = NodeType.Infty;
        // Create the assertion nodes
        NewType(cm, CoreModule.DefnContNt, "DEFN_CONT_NT", 0, Inf, NodeType.L2Ncat, NodeType.AssertNflag);
        NewType(cm, CoreModule.AllowedNt, "ALLOWED_NT", 1, 1, Diagrams.L3Ncat, NodeType.AssertNflag);
        NewType(cm, CoreModule.EveryNt, "EVERY_NT", 0, Inf, Diagrams.L3Ncat, NodeType.AssertNflag);
        NewType(cm, CoreModule.AdjectiveNt, "ADJECTIVE_NT", 0, Inf, Diagrams.L3Ncat, NodeType.AssertNflag);
        NewType(cm, CoreModule.PropertycalledNt, "PROPERTYCALLED_NT", 2, 2, Diagrams.L3Ncat, 0);
        NewType(cm, CoreModule.CreatedNt, "CREATED_NT", 0, 0, Diagrams.L3Ncat, 0);
        // Create the code nodes
        NewType(cm, CoreModule.InvocationListNt, "INVOCATION_LIST_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.CodeBlockNt, "CODE_BLOCK_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.InvocationListNt, "INVOCATION_LIST_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.InvocationListSayNt, "INVOCATION_LIST_SAY_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.InvocationNt, "INVOCATION_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.VoidContextNt, "VOID_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.RvalueContextNt, "RVALUE_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.LvalueContextNt, "LVALUE_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.LvalueTrContextNt, "LVALUE_TR_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.SpecificRvalueContextNt, "SPECIFIC_RVALUE_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.MatchingRvalueContextNt, "MATCHING_RVALUE_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.NewLocalContextNt, "NEW_LOCAL_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.LvalueLocalContextNt, "LVALUE_LOCAL_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        NewType(cm, CoreModule.ConditionContextNt, "CONDITION_CONTEXT_NT", 0, Inf, CoreModule.CodeNcat, 0);
        // Create the specification nodes for rvalues
        NewType(cm, CoreModule.ConstantNt, "CONSTANT_NT", 0, 0, CoreModule.RvalueNcat, 0);
        NewType(cm, CoreModule.PhraseToDecideValueNt, "PHRASE_TO_DECIDE_VALUE_NT", 1, 1, CoreModule.RvalueNcat,
            NodeType.PhrasalNflag);
        // Create the specification nodes for lvalues
        NewType(cm, CoreModule.LocalVariableNt, "LOCAL_VARIABLE_NT", 0, 0, CoreModule.LvalueNcat, 0);
        NewType(cm, CoreModule.NonlocalVariableNt, "NONLOCAL_VARIABLE_NT", 0, 0, CoreModule.LvalueNcat, 0);
        NewType(cm, CoreModule.PropertyValueNt, "PROPERTY_VALUE_NT", 2, 2, CoreModule.LvalueNcat, 0);
        NewType(cm, CoreModule.TableEntryNt, "TABLE_ENTRY_NT", 1, 4, CoreModule.LvalueNcat, 0);
        NewType(cm, CoreModule.ListEntryNt, "LIST_ENTRY_NT", 2, 2, CoreModule.LvalueNcat, 0);
        // Create the specification nodes for conditions
        NewType(cm, CoreModule.LogicalNotNt, "LOGICAL_NOT_NT", 1, 1, CoreModule.CondNcat, 0);
        NewType(cm, CoreModule.LogicalTenseNt, "LOGICAL_TENSE_NT", 1, 1, CoreModule.CondNcat, 0);
        NewType(cm, CoreModule.LogicalAndNt, "LOGICAL_AND_NT", 2, 2, CoreModule.CondNcat, 0);
        NewType(cm, CoreModule.LogicalOrNt, "LOGICAL_OR_NT", 2, 2, CoreModule.CondNcat, 0);
        NewType(cm, CoreModule.TestPropositionNt, "TEST_PROPOSITION_NT", 0, 0, CoreModule.CondNcat, 0);
        NewType(cm, CoreModule.TestPhraseOptionNt, "TEST_PHRASE_OPTION_NT", 0, 0, CoreModule.CondNcat, 0);
        NewType(cm, CoreModule.TestValueNt, "TEST_VALUE_NT", 1, 1, CoreModule.CondNcat, 0);
    }

    public static void GrantParentagePermissions(CompilerModule cm)
    {
        var m = Sx(cm);
        NodeType.AllowParentageForCategories(m, NodeType.L2Ncat, CoreModule.CodeNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.CodeNcat, CoreModule.CodeNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.CodeNcat, CoreModule.LvalueNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.CodeNcat, CoreModule.RvalueNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.CodeNcat, CoreModule.CondNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.CodeNcat, NodeType.UnknownNcat);

        NodeType.AllowParentageForCategories(m, CoreModule.CondNcat, CoreModule.CondNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.CondNcat, CoreModule.LvalueNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.CondNcat, CoreModule.RvalueNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.CondNcat, NodeType.UnknownNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.LvalueNcat, CoreModule.CondNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.LvalueNcat, CoreModule.LvalueNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.LvalueNcat, CoreModule.RvalueNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.LvalueNcat, NodeType.UnknownNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.RvalueNcat, CoreModule.CondNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.RvalueNcat, CoreModule.LvalueNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.RvalueNcat, CoreModule.RvalueNcat);
        NodeType.AllowParentageForCategories(m, CoreModule.RvalueNcat, NodeType.UnknownNcat);
    }

    public static int ParentageExceptions(CompilerModule cm, uint tParent, int catParent, uint tChild, int catChild)
    {
        if (tParent == (uint)CoreModule.PhraseToDecideValueNt && tChild == (uint)CoreModule.InvocationListNt) return 1;
        return 0;
    }

    public static int Immutable(CompilerModule cm, uint t)
    {
        if (t == NodeType.UnknownNt) return 0;
        var metadata = NodeType.GetMetadata(Sx(cm), t);
        if (metadata is not null &&
            (metadata.Category == CoreModule.RvalueNcat ||
             metadata.Category == CoreModule.LvalueNcat ||
             metadata.Category == CoreModule.CondNcat)) return 1;
        return 0;
    }

    public static int SecondLevel(CompilerModule cm, uint t)
    {
        var metadata = NodeType.GetMetadata(Sx(cm), t);
        if (metadata is not null && metadata.Category == NodeType.L2Ncat) return 1;
        return 0;
    }

    public static void DeclareAnnotations(CompilerModule cm)
    {
        DeclareUnit(cm);
        DeclareL2Annotations(cm);
        DeclareL3Annotations(cm);
        DeclareCodeAnnotations(cm);
        DeclareSpecAnnotations(cm);
    }

    public static void GrantAnnotationPermissions(CompilerModule cm)
    {
        GrantUnitPermissions(cm);
        GrantL2Permissions(cm);
        GrantL3Permissions(cm);
        GrantCodePermissions(cm);
        GrantSpecPermissions(cm);
    }

    private static void Declare(CompilerModule cm, int id, Action<CompilerModule, TextStream?, ParseNode?> writer) =>
        Annotations.DeclareType(Sx(cm), id, (output, p) => writer(cm, output, p));

    private static void Allow(CompilerModule cm, long t, int annot) => Annotations.Allow(Sx(cm), (uint)t, annot);

    private static void AllowCat(CompilerModule cm, int cat, int annot) => Annotations.AllowForCategory(Sx(cm), cat, annot);

    private static void Flag(CompilerModule cm, TextStream? OUT, ParseNode? p, int annot, string text)
    {
        if (Annotations.ReadInt(p, annot) != 0) W(cm, OUT, text);
    }

    private static void Positive(CompilerModule cm, TextStream? OUT, ParseNode? p, int annot, string text)
    {
        if (Annotations.ReadInt(p, annot) > 0) W(cm, OUT, text);
    }

    public static void DeclareUnit(CompilerModule cm) => Declare(cm, CoreModule.UnitAnnot, WriteUnitANNOT);

    public static void WriteUnitANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var u = Get<CompilationUnit>(p, CoreModule.UnitAnnot);
        if (u is not null) W(cm, OUT, " {unit: %d}", u.AllocationId);
    }

    public static void GrantUnitPermissions(CompilerModule cm)
    {
        AllowCat(cm, NodeType.L1Ncat, CoreModule.UnitAnnot);
        AllowCat(cm, NodeType.L2Ncat, CoreModule.UnitAnnot);
        AllowCat(cm, Diagrams.L3Ncat, CoreModule.UnitAnnot);
    }

    public static void DeclareL2Annotations(CompilerModule cm)
    {
        Declare(cm, CoreModule.BeatDefinedHereAnnot, WriteBeatDefinedHereANNOT);
        Declare(cm, CoreModule.ClassifiedAnnot, WriteClassifiedANNOT);
        Declare(cm, CoreModule.ClearsPronounsAnnot, WriteClearsPronounsANNOT);
        Declare(cm, CoreModule.DialogueBeatClauseAnnot, WriteDialogueBeatClauseANNOT);
        Declare(cm, CoreModule.DialogueLineClauseAnnot, WriteDialogueLineClauseANNOT);
        Declare(cm, CoreModule.DialogueChoiceClauseAnnot, WriteDialogueChoiceClauseANNOT);
        Declare(cm, CoreModule.ImpdefAnnot, WriteImpdefANNOT);
        Declare(cm, CoreModule.ImplicitInCreationOfAnnot, WriteImplicitInCreationOfANNOT);
        Declare(cm, CoreModule.ImplicitnessCountAnnot, WriteImplicitnessCountANNOT);
        Declare(cm, CoreModule.InterpretationOfSubjectAnnot, WriteInterpretationOfSubjectANNOT);
        Declare(cm, CoreModule.VerbProblemIssuedAnnot, WriteVerbProblemIssuedANNOT);
        Declare(cm, CoreModule.YouCanIgnoreAnnot, WriteYouCanIgnoreANNOT);
    }

    public static void WriteBeatDefinedHereANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var db = Get<DialogueBeat>(p, CoreModule.BeatDefinedHereAnnot);
        if (db is not null) W(cm, OUT, " {defines beat: %d}", db.AllocationId);
    }

    public static void WriteClassifiedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.ClassifiedAnnot, " {classified}");

    public static void WriteClearsPronounsANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.ClearsPronounsAnnot, " {clears pronouns}");

    public static void WriteDialogueBeatClauseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.DialogueBeatClauseAnnot) > 0)
        {
            W(cm, OUT, " {beat clause: ");
            DialogueBeats.WriteDbc(cm, OUT, Annotations.ReadInt(p, CoreModule.DialogueBeatClauseAnnot));
            W(cm, OUT, "}");
        }
    }

    public static void WriteDialogueLineClauseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.DialogueLineClauseAnnot) > 0)
        {
            W(cm, OUT, " {line clause: ");
            DialogueLines.WriteDlc(cm, OUT, Annotations.ReadInt(p, CoreModule.DialogueLineClauseAnnot));
            W(cm, OUT, "}");
        }
    }

    public static void WriteDialogueChoiceClauseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.DialogueChoiceClauseAnnot) > 0)
        {
            W(cm, OUT, " {choice clause: ");
            DialogueChoices.WriteDcc(cm, OUT, Annotations.ReadInt(p, CoreModule.DialogueChoiceClauseAnnot));
            W(cm, OUT, "}");
        }
    }

    public static void WriteImpdefANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var id = Get<ImperativeDefn>(p, CoreModule.ImpdefAnnot);
        if (id is not null) W(cm, OUT, " {imperative definition: %d}", id.AllocationId);
    }

    public static void WriteImplicitInCreationOfANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var infs = Get<InferenceSubject>(p, CoreModule.ImplicitInCreationOfAnnot);
        if (infs is not null) W(cm, OUT, " {implicit in creation of: $j}", infs);
    }

    public static void WriteImplicitnessCountANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.ImplicitnessCountAnnot) > 0)
            W(cm, OUT, " {implicitness: %d}", Annotations.ReadInt(p, CoreModule.ImplicitnessCountAnnot));
    }

    public static void WriteInterpretationOfSubjectANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var infs = Get<InferenceSubject>(p, CoreModule.InterpretationOfSubjectAnnot);
        if (infs is not null) W(cm, OUT, " {interpretation of subject: $j}", infs);
    }

    public static void WriteVerbProblemIssuedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.VerbProblemIssuedAnnot, " {verb problem issued}");

    public static void WriteYouCanIgnoreANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.YouCanIgnoreAnnot, " {you can ignore}");

    public static void GrantL2Permissions(CompilerModule cm)
    {
        AllowCat(cm, NodeType.L2Ncat, CoreModule.ClearsPronounsAnnot);
        AllowCat(cm, NodeType.L2Ncat, CoreModule.InterpretationOfSubjectAnnot);
        AllowCat(cm, NodeType.L2Ncat, CoreModule.VerbProblemIssuedAnnot);
        Allow(cm, NodeType.DialogueCueNt, CoreModule.BeatDefinedHereAnnot);
        Allow(cm, Startup.ImperativeNt, CoreModule.ImpdefAnnot);
        Allow(cm, Startup.ImperativeNt, CoreModule.IndentationLevelAnnot);
        Allow(cm, NodeType.SentenceNt, CoreModule.ImplicitInCreationOfAnnot);
        Allow(cm, NodeType.SentenceNt, CoreModule.ImplicitnessCountAnnot);
        Allow(cm, NodeType.SentenceNt, CoreModule.YouCanIgnoreAnnot);
        Allow(cm, NodeType.SentenceNt, CoreModule.ClassifiedAnnot);
        Allow(cm, NodeType.DialogueClauseNt, CoreModule.DialogueBeatClauseAnnot);
        Allow(cm, NodeType.DialogueClauseNt, CoreModule.DialogueLineClauseAnnot);
        Allow(cm, NodeType.DialogueClauseNt, CoreModule.DialogueChoiceClauseAnnot);
    }

    public static void DeclareL3Annotations(CompilerModule cm)
    {
        Declare(cm, CoreModule.CategoryOfI6TranslationAnnot, WriteCategoryOfI6TranslationANNOT);
        Declare(cm, CoreModule.CreationPropositionAnnot, WriteCreationPropositionANNOT);
        Declare(cm, CoreModule.CreationSiteAnnot, WriteCreationSiteANNOT);
        Declare(cm, CoreModule.DefnLanguageAnnot, WriteDefnLanguageANNOT);
        Declare(cm, CoreModule.EvaluationAnnot, WriteEvaluationANNOT);
        Declare(cm, CoreModule.ExplicitGenderMarkerAnnot, WriteExplicitGenderMarkerANNOT);
        Declare(cm, CoreModule.LpeOptionsAnnot, WriteLpeOptionsANNOT);
        Declare(cm, CoreModule.LpeMaxAnnot, WriteLpeMaxANNOT);
        Declare(cm, CoreModule.LpeMinAnnot, WriteLpeMinANNOT);
        Declare(cm, CoreModule.LpeDigitsAnnot, WriteLpeDigitsANNOT);
        Declare(cm, CoreModule.LpeValuesAnnot, WriteLpeValuesANNOT);
        Declare(cm, CoreModule.CorrespondingKindAnnot, WriteCorrespondingKindANNOT);
        Declare(cm, CoreModule.MultiplicityAnnot, WriteMultiplicityANNOT);
        Declare(cm, CoreModule.NewRelationHereAnnot, WriteNewRelationHereANNOT);
        Declare(cm, CoreModule.NowhereAnnot, WriteNowhereANNOT);
        Declare(cm, CoreModule.PredicateAnnot, WritePredicateANNOT);
        Declare(cm, CoreModule.QuantAnnot, WriteQuantANNOT);
        Declare(cm, CoreModule.QuantificationParameterAnnot, WriteQuantificationParameterANNOT);
        Declare(cm, CoreModule.RefinedAnnot, WriteRefinedANNOT);
        Declare(cm, CoreModule.RowAmendableAnnot, WriteRowAmendableANNOT);
        Declare(cm, CoreModule.RulePlacementSenseAnnot, WriteRulePlacementSenseANNOT);
        Declare(cm, CoreModule.SubjectAnnot, WriteSubjectANNOT);
        Declare(cm, CoreModule.TableCellUnspecifiedAnnot, WriteTableCellUnspecifiedANNOT);
        Declare(cm, CoreModule.TurnedAlreadyAnnot, WriteTurnedAlreadyANNOT);
    }

    public static void WriteCategoryOfI6TranslationANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {category: %d}", Annotations.ReadInt(p, CoreModule.CategoryOfI6TranslationAnnot));

    public static void WriteCreationPropositionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var prop = Get<PcalcProp>(p, CoreModule.CreationPropositionAnnot);
        if (prop is not null) W(cm, OUT, " {creation: $D}", prop);
    }

    public static void WriteCreationSiteANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.CreationSiteAnnot, " {created here}");

    public static void WriteDefnLanguageANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var L = Get<InformLanguage>(p, CoreModule.DefnLanguageAnnot);
        if (L is not null) W(cm, OUT, " {language: %J}", L);
    }

    public static void WriteEvaluationANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var e = Get<ParseNode>(p, CoreModule.EvaluationAnnot);
        if (e is not null) W(cm, OUT, " {eval: $P}", e);
    }

    public static void WriteExplicitGenderMarkerANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        W(cm, OUT, " {explicit gender marker: ");
        Lcon.WriteGender(cm.Foundation, OUT, Annotations.ReadInt(p, CoreModule.ExplicitGenderMarkerAnnot));
        W(cm, OUT, "}");
    }

    public static void WriteLpeOptionsANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {lpe options: %04x}", Annotations.ReadInt(p, CoreModule.LpeOptionsAnnot));

    public static void WriteLpeMaxANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {lpe max: %d}", Annotations.ReadInt(p, CoreModule.LpeMaxAnnot));

    public static void WriteLpeMinANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {lpe offset: %d}", Annotations.ReadInt(p, CoreModule.LpeMinAnnot));

    public static void WriteLpeDigitsANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {lpe digits: %W}", Wordings.OneWord(Annotations.ReadInt(p, CoreModule.LpeDigitsAnnot)));

    public static void WriteLpeValuesANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {lpe values: %W}", Wordings.OneWord(Annotations.ReadInt(p, CoreModule.LpeValuesAnnot)));

    public static void WriteCorrespondingKindANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var K = Get<Kind>(p, CoreModule.CorrespondingKindAnnot);
        if (K is not null) W(cm, OUT, " {corresponding to: %u}", K);
    }

    public static void WriteMultiplicityANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.MultiplicityAnnot) != 0)
            W(cm, OUT, " {multiplicity %d}", Annotations.ReadInt(p, CoreModule.MultiplicityAnnot));
    }

    public static void WriteNewRelationHereANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var bp = Get<BinaryPredicate>(p, CoreModule.NewRelationHereAnnot);
        if (bp is not null) W(cm, OUT, " {new relation: %S}", bp.DebuggingLogName);
    }

    public static void WriteNowhereANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.NowhereAnnot, " {nowhere}");

    public static void WritePredicateANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var up = Get<UnaryPredicate>(p, CoreModule.PredicateAnnot);
        if (up is not null)
        {
            W(cm, OUT, " {predicate: ");
            UnaryPredicateFamilies.Log(cm.Calculus, OUT, up);
            W(cm, OUT, "}");
        }
    }

    public static void WriteQuantANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var q = Get<Quantifier>(p, CoreModule.QuantAnnot);
        if (q is not null) W(cm, OUT, " {quantifier: %s}", q.LogText);
    }

    public static void WriteQuantificationParameterANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.QuantificationParameterAnnot) > 0)
            W(cm, OUT, " {quantification parameter: %d}",
                Annotations.ReadInt(p, CoreModule.QuantificationParameterAnnot));
    }

    public static void WriteRefinedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.RefinedAnnot, " {refined}");

    public static void WriteRowAmendableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.RowAmendableAnnot, " {row amendable}");

    public static void WriteRulePlacementSenseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.RulePlacementSenseAnnot) != 0)
            W(cm, OUT, " {rule placement sense: positive}");
        else
            W(cm, OUT, " {rule placement sense: negative}");
    }

    public static void WriteSubjectANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var infs = Get<InferenceSubject>(p, CoreModule.SubjectAnnot);
        if (infs is not null) W(cm, OUT, " {refers: $j}", infs);
    }

    public static void WriteTableCellUnspecifiedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.TableCellUnspecifiedAnnot, " {table cell unspecified}");

    public static void WriteTurnedAlreadyANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.TurnedAlreadyAnnot, " {turned already}");

    public static void GrantL3Permissions(CompilerModule cm)
    {
        AllowCat(cm, Diagrams.L3Ncat, CoreModule.RefinedAnnot);
        AllowCat(cm, Diagrams.L3Ncat, CoreModule.CreationPropositionAnnot);
        AllowCat(cm, Diagrams.L3Ncat, CoreModule.EvaluationAnnot);
        AllowCat(cm, Diagrams.L3Ncat, CoreModule.SubjectAnnot);
        AllowCat(cm, Diagrams.L3Ncat, CoreModule.ExplicitGenderMarkerAnnot);
        Allow(cm, CoreModule.AdjectiveNt, CoreModule.PredicateAnnot);
        Allow(cm, CoreModule.AdjectiveNt, CoreModule.MultiplicityAnnot);
        Allow(cm, Diagrams.VerbNt, CoreModule.CategoryOfI6TranslationAnnot);
        Allow(cm, Diagrams.VerbNt, CoreModule.RulePlacementSenseAnnot);
        Allow(cm, Diagrams.CommonNounNt, CoreModule.CreationSiteAnnot);
        Allow(cm, Diagrams.CommonNounNt, CoreModule.MultiplicityAnnot);
        Allow(cm, Diagrams.CommonNounNt, CoreModule.QuantAnnot);
        Allow(cm, Diagrams.CommonNounNt, CoreModule.QuantificationParameterAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.PredicateAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.CreationSiteAnnot);
        Allow(cm, Diagrams.UnparsedNounNt, CoreModule.DefnLanguageAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.DefnLanguageAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.LpeOptionsAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.LpeMaxAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.LpeMinAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.LpeDigitsAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.LpeValuesAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.CorrespondingKindAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.MultiplicityAnnot);
        Allow(cm, Diagrams.UnparsedNounNt, CoreModule.NewRelationHereAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.NewRelationHereAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.NowhereAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.QuantAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.QuantificationParameterAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.RowAmendableAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.TableCellUnspecifiedAnnot);
        Allow(cm, Diagrams.ProperNounNt, CoreModule.TurnedAlreadyAnnot);
    }

    public static void DeclareCodeAnnotations(CompilerModule cm)
    {
        Declare(cm, CoreModule.ColonBlockCommandAnnot, WriteColonBlockCommandANNOT);
        Declare(cm, CoreModule.ControlStructureUsedAnnot, WriteControlStructureUsedANNOT);
        Declare(cm, CoreModule.EndControlStructureUsedAnnot, WriteEndControlStructureUsedANNOT);
        Declare(cm, CoreModule.EpistemologicalStatusAnnot, WriteEpistemologicalStatusANNOT);
        Declare(cm, CoreModule.FromTextSubstitutionAnnot, WriteFromTextSubstitutionANNOT);
        Declare(cm, CoreModule.IndentationLevelAnnot, WriteIndentationLevelANNOT);
        Declare(cm, CoreModule.KindOfNewVariableAnnot, WriteKindOfNewVariableANNOT);
        Declare(cm, CoreModule.KindRequiredByContextAnnot, WriteKindRequiredByContextANNOT);
        Declare(cm, CoreModule.KindResultingAnnot, WriteKindResultingANNOT);
        Declare(cm, CoreModule.KindVariableDeclarationsAnnot, WriteKindVariableDeclarationsANNOT);
        Declare(cm, CoreModule.ModalVerbAnnot, WriteModalVerbANNOT);
        Declare(cm, CoreModule.PhraseInvokedAnnot, WritePhraseInvokedANNOT);
        Declare(cm, CoreModule.PhraseOptionsInvokedAnnot, WritePhraseOptionsInvokedANNOT);
        Declare(cm, CoreModule.ResultsFromSplittingAnnot, WriteResultsFromSplittingANNOT);
        Declare(cm, CoreModule.SayAdjectiveAnnot, WriteSayAdjectiveANNOT);
        Declare(cm, CoreModule.SayVerbAnnot, WriteSayVerbANNOT);
        // Upstream declares this one with the writer for say_verb_ANNOT.
        Declare(cm, CoreModule.SayVerbNegatedAnnot, WriteSayVerbANNOT);
        Declare(cm, CoreModule.SspClosingSegmentWnAnnot, WriteSspClosingSegmentWnANNOT);
        Declare(cm, CoreModule.SspSegmentCountAnnot, WriteSspSegmentCountANNOT);
        Declare(cm, CoreModule.SuppressNewlinesAnnot, WriteSuppressNewlinesANNOT);
        Declare(cm, CoreModule.TokenAsParsedAnnot, WriteTokenAsParsedANNOT);
        Declare(cm, CoreModule.TokenCheckToDoAnnot, WriteTokenCheckToDoANNOT);
        Declare(cm, CoreModule.TokenToBeParsedAgainstAnnot, WriteTokenToBeParsedAgainstANNOT);
        Declare(cm, CoreModule.UnprovenAnnot, WriteUnprovenANNOT);
    }

    public static void WriteColonBlockCommandANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Positive(cm, OUT, p, CoreModule.ColonBlockCommandAnnot, " {colon_block_command}");

    public static void WriteControlStructureUsedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var csp = Get<ControlStructurePhrase>(p, CoreModule.ControlStructureUsedAnnot);
        if (csp is not null)
        {
            W(cm, OUT, " {control structure: ");
            ControlStructures.Log(cm.Foundation, OUT, csp);
            W(cm, OUT, "}");
        }
    }

    public static void WriteEndControlStructureUsedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var csp = Get<ControlStructurePhrase>(p, CoreModule.EndControlStructureUsedAnnot);
        if (csp is not null)
        {
            W(cm, OUT, " {end control structure: ");
            ControlStructures.Log(cm.Foundation, OUT, csp);
            W(cm, OUT, "}");
        }
    }

    public static void WriteEpistemologicalStatusANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        // Upstream reads from_text_substitution_ANNOT here, not epistemological_status_ANNOT.
        var n = Annotations.ReadInt(p, CoreModule.FromTextSubstitutionAnnot);
        if (n != 0)
        {
            W(cm, OUT, " {epistemological_status: ");
            if ((n & ValuesModule.TestedDashflag) != 0) W(cm, OUT, "t");
            if ((n & ValuesModule.InterestinglyFailedDashflag) != 0) W(cm, OUT, "i");
            if ((n & ValuesModule.GrosslyFailedDashflag) != 0) W(cm, OUT, "g");
            if ((n & ValuesModule.PassedDashflag) != 0) W(cm, OUT, "p");
            if ((n & ValuesModule.UnprovenDashflag) != 0) W(cm, OUT, "u");
            W(cm, OUT, "}");
        }
    }

    public static void WriteFromTextSubstitutionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Positive(cm, OUT, p, CoreModule.FromTextSubstitutionAnnot, " {from text substitution}");

    public static void WriteIndentationLevelANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.IndentationLevelAnnot) > 0)
            W(cm, OUT, " {indent: %d}", Annotations.ReadInt(p, CoreModule.IndentationLevelAnnot));
    }

    public static void WriteKindOfNewVariableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var K = Get<Kind>(p, CoreModule.KindOfNewVariableAnnot);
        if (K is not null) W(cm, OUT, " {new var: %u}", K);
    }

    public static void WriteKindRequiredByContextANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var K = Get<Kind>(p, CoreModule.KindRequiredByContextAnnot);
        if (K is not null) W(cm, OUT, " {required: %u}", K);
    }

    public static void WriteKindResultingANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var K = Get<Kind>(p, CoreModule.KindResultingAnnot);
        if (K is not null) W(cm, OUT, " {resulting: %u}", K);
    }

    public static void WriteKindVariableDeclarationsANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var kvd = Get<KindVariableDeclaration>(p, CoreModule.KindVariableDeclarationsAnnot);
        if (kvd is not null)
        {
            W(cm, OUT, " {kind variable declarations:");
            while (kvd is not null)
            {
                W(cm, OUT, " %c=%u", 'A' + kvd.KvNumber - 1, kvd.KvValue);
                kvd = kvd.Next;
            }
            W(cm, OUT, "}");
        }
    }

    public static void WriteModalVerbANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var vc = Get<VerbConjugation>(p, CoreModule.ModalVerbAnnot);
        if (vc is not null) W(cm, OUT, " {modal verb: %A}", vc.Infinitive);
    }

    public static void WritePhraseInvokedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var idb = Get<IdBody>(p, CoreModule.PhraseInvokedAnnot);
        if (idb is not null) W(cm, OUT, " {phrase invoked: %n}", CompileImperativeDefn.Iname(cm, idb));
    }

    public static void WritePhraseOptionsInvokedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var io = Get<InvocationOptions>(p, CoreModule.PhraseOptionsInvokedAnnot);
        if (io is not null) W(cm, OUT, " {phrase options invoked: %W}", io.OptionsInvokedText);
    }

    public static void WriteResultsFromSplittingANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Positive(cm, OUT, p, CoreModule.ResultsFromSplittingAnnot, " {results_from_splitting}");

    public static void WriteSayAdjectiveANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var adj = Get<Adjective>(p, CoreModule.SayAdjectiveAnnot);
        if (adj is not null)
        {
            W(cm, OUT, " {say adjective: ");
            // Upstream logs the adjective to the debugging log, not to OUT.
            Adjectives.Log(cm.Linguistics, adj);
            W(cm, OUT, "}");
        }
    }

    public static void WriteSayVerbANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var vc = Get<VerbConjugation>(p, CoreModule.SayVerbAnnot);
        if (vc is not null) W(cm, OUT, " {say verb: %A}", vc.Infinitive);
    }

    public static void WriteSayVerbNegatedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Positive(cm, OUT, p, CoreModule.SayVerbNegatedAnnot, " {say verb negated}");

    public static void WriteSspClosingSegmentWnANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var wn = Annotations.ReadInt(p, CoreModule.SspClosingSegmentWnAnnot);
        if (wn > 0) W(cm, OUT, " {ssp closing segment: %W}", Wordings.OneWord(wn));
    }

    public static void WriteSspSegmentCountANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {ssp_segment_count: %d}", Annotations.ReadInt(p, CoreModule.SspSegmentCountAnnot));

    public static void WriteSuppressNewlinesANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Positive(cm, OUT, p, CoreModule.SuppressNewlinesAnnot, " {suppress_newlines}");

    public static void WriteTokenAsParsedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var q = Get<ParseNode>(p, CoreModule.TokenAsParsedAnnot);
        if (q is not null) W(cm, OUT, " {token as parsed: $P}", q);
    }

    public static void WriteTokenCheckToDoANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var q = Get<ParseNode>(p, CoreModule.TokenCheckToDoAnnot);
        if (q is not null) W(cm, OUT, " {token check to do: $P}", q);
    }

    public static void WriteTokenToBeParsedAgainstANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var q = Get<ParseNode>(p, CoreModule.TokenToBeParsedAgainstAnnot);
        if (q is not null) W(cm, OUT, " {token to be parsed against: $P}", q);
    }

    public static void WriteUnprovenANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Positive(cm, OUT, p, CoreModule.UnprovenAnnot, " {unproven}");

    public static void GrantCodePermissions(CompilerModule cm)
    {
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.ColonBlockCommandAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.ControlStructureUsedAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.EndControlStructureUsedAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.EvaluationAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.IndentationLevelAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.KindOfNewVariableAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.KindRequiredByContextAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.ResultsFromSplittingAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.TokenAsParsedAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.TokenCheckToDoAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.TokenToBeParsedAgainstAnnot);
        AllowCat(cm, CoreModule.CodeNcat, CoreModule.VerbProblemIssuedAnnot);
        Allow(cm, CoreModule.InvocationListNt, CoreModule.UnitAnnot);
        Allow(cm, CoreModule.InvocationListNt, CoreModule.FromTextSubstitutionAnnot);
        Allow(cm, CoreModule.InvocationListSayNt, CoreModule.SuppressNewlinesAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.EpistemologicalStatusAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.KindResultingAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.KindVariableDeclarationsAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.ModalVerbAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.PhraseInvokedAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.PhraseOptionsInvokedAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.SayAdjectiveAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.SayVerbAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.SayVerbNegatedAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.SspClosingSegmentWnAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.SspSegmentCountAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.SuppressNewlinesAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.SaveSelfAnnot);
        Allow(cm, CoreModule.InvocationNt, CoreModule.UnprovenAnnot);

        AllowCat(cm, CoreModule.CodeNcat, Startup.ProblemFallsUnderAnnot);
    }

    public static void DeclareSpecAnnotations(CompilerModule cm)
    {
        Declare(cm, CoreModule.ConstantActivityAnnot, WriteConstantActivityANNOT);
        Declare(cm, CoreModule.ConstantBinaryPredicateAnnot, WriteConstantBinaryPredicateANNOT);
        Declare(cm, CoreModule.ConstantConstantPhraseAnnot, WriteConstantConstantPhraseANNOT);
        Declare(cm, CoreModule.ConstantEquationAnnot, WriteConstantEquationANNOT);
        Declare(cm, CoreModule.ConstantInstanceAnnot, WriteConstantInstanceANNOT);
        Declare(cm, CoreModule.ConstantLocalVariableAnnot, WriteConstantLocalVariableANNOT);
        Declare(cm, CoreModule.ConstantNamedRulebookOutcomeAnnot, WriteConstantNamedRulebookOutcomeANNOT);
        Declare(cm, CoreModule.ConstantNonlocalVariableAnnot, WriteConstantNonlocalVariableANNOT);
        Declare(cm, CoreModule.ConstantPropertyAnnot, WriteConstantPropertyANNOT);
        Declare(cm, CoreModule.ConstantRuleAnnot, WriteConstantRuleANNOT);
        Declare(cm, CoreModule.ConstantRulebookAnnot, WriteConstantRulebookANNOT);
        Declare(cm, CoreModule.ConstantTableAnnot, WriteConstantTableANNOT);
        Declare(cm, CoreModule.ConstantTableColumnAnnot, WriteConstantTableColumnANNOT);
        Declare(cm, CoreModule.ConstantTextAnnot, WriteConstantTextANNOT);
        Declare(cm, CoreModule.ConstantUseOptionAnnot, WriteConstantUseOptionANNOT);
        Declare(cm, CoreModule.ConstantVerbFormAnnot, WriteConstantVerbFormANNOT);
        Declare(cm, CoreModule.ConstantVersionNumberAnnot, WriteConstantVersionNumberANNOT);
        Declare(cm, CoreModule.ConditionTenseAnnot, WriteConditionTenseANNOT);
        Declare(cm, CoreModule.ConstantEnumerationAnnot, WriteConstantEnumerationANNOT);
        Declare(cm, CoreModule.ConstantNumberAnnot, WriteConstantNumberANNOT);
        Declare(cm, CoreModule.ConvertedSnAnnot, WriteConvertedSNANNOT);
        Declare(cm, CoreModule.ExplicitInameAnnot, WriteExplicitInameANNOT);
        Declare(cm, CoreModule.ExplicitLiteralAnnot, WriteExplicitLiteralANNOT);
        Declare(cm, CoreModule.IsPhraseOptionAnnot, WriteIsPhraseOptionANNOT);
        Declare(cm, CoreModule.KindOfValueAnnot, WriteKindOfValueANNOT);
        Declare(cm, CoreModule.NothingObjectAnnot, WriteNothingObjectANNOT);
        Declare(cm, CoreModule.PhraseOptionAnnot, WritePhraseOptionANNOT);
        Declare(cm, CoreModule.PropertyNameUsedAsNounAnnot, WritePropertyNameUsedAsNounANNOT);
        Declare(cm, CoreModule.PropositionAnnot, WritePropositionANNOT);
        Declare(cm, CoreModule.RecordAsSelfAnnot, WriteRecordAsSelfANNOT);
        Declare(cm, CoreModule.ResponseCodeAnnot, WriteResponseCodeANNOT);
        Declare(cm, CoreModule.SaveSelfAnnot, WriteSaveSelfANNOT);
        Declare(cm, CoreModule.SelfObjectAnnot, WriteSelfObjectANNOT);
        Declare(cm, CoreModule.TenseMarkerAnnot, WriteTenseMarkerANNOT);
        Declare(cm, CoreModule.TextUnescapedAnnot, WriteTextUnescapedANNOT);
    }

    public static void WriteConstantActivityANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var act = Get<Activity>(p, CoreModule.ConstantActivityAnnot);
        if (act is not null) W(cm, OUT, " {activity: %W}", act.Name);
    }

    public static void WriteConstantBinaryPredicateANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var bp = Get<BinaryPredicate>(p, CoreModule.ConstantBinaryPredicateAnnot);
        if (bp is not null) W(cm, OUT, " {binary_predicate: %S}", bp.DebuggingLogName);
    }

    public static void WriteConstantConstantPhraseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var cphr = Get<ConstantPhrase>(p, CoreModule.ConstantConstantPhraseAnnot);
        if (cphr is not null)
        {
            W(cm, OUT, " {constant phrase:");
            Nouns.Write(cm.Linguistics, OUT, cphr.Name);
            W(cm, OUT, "}");
        }
    }

    public static void WriteConstantEquationANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var eqn = Get<Equation>(p, CoreModule.ConstantEquationAnnot);
        if (eqn is not null) W(cm, OUT, " {equation: %W}", eqn.EquationText);
    }

    public static void WriteConstantInstanceANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var I = Get<Instance>(p, CoreModule.ConstantInstanceAnnot);
        if (I is not null)
        {
            W(cm, OUT, " {instance: ");
            Instances.Write(cm, OUT, I);
            W(cm, OUT, "}");
        }
    }

    public static void WriteConstantLocalVariableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var lvar = Get<LocalVariable>(p, CoreModule.ConstantLocalVariableAnnot);
        if (lvar is not null)
        {
            W(cm, OUT, " {local: ");
            LocalVariables.Write(cm, OUT, lvar);
            W(cm, OUT, " ");
            KindsTextual.Write(cm.Kinds, OUT, LocalVariables.Kind(cm, lvar));
            W(cm, OUT, "}");
        }
    }

    public static void WriteConstantNamedRulebookOutcomeANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var nro = Get<NamedRulebookOutcome>(p, CoreModule.ConstantNamedRulebookOutcomeAnnot);
        if (nro is not null)
        {
            W(cm, OUT, " {named rulebook outcome: ");
            Nouns.Write(cm.Linguistics, OUT, nro.Name);
            W(cm, OUT, "}");
        }
    }

    public static void WriteConstantNonlocalVariableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var q = Get<NonlocalVariable>(p, CoreModule.ConstantNonlocalVariableAnnot);
        if (q is not null)
        {
            W(cm, OUT, " {nonlocal: ");
            NonlocalVariables.Write(cm, OUT, q);
            W(cm, OUT, "}");
        }
    }

    public static void WriteConstantPropertyANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var prn = Get<Property>(p, CoreModule.ConstantPropertyAnnot);
        if (prn is not null) W(cm, OUT, " {property: $Y}", prn);
    }

    public static void WriteConstantRuleANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var R = Get<Rule>(p, CoreModule.ConstantRuleAnnot);
        if (R is not null) W(cm, OUT, " {rule: %W}", R.Name);
    }

    public static void WriteConstantRulebookANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var rb = Get<Rulebook>(p, CoreModule.ConstantRulebookAnnot);
        if (rb is not null) W(cm, OUT, " {rulebook: %W}", rb.PrimaryName);
    }

    public static void WriteConstantTableANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var t = Get<Table>(p, CoreModule.ConstantTableAnnot);
        if (t is not null) W(cm, OUT, " {table: %n}", RTTables.Identifier(cm, t));
    }

    public static void WriteConstantTableColumnANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var tc = Get<TableColumn>(p, CoreModule.ConstantTableColumnAnnot);
        if (tc is not null)
        {
            W(cm, OUT, " {table column: ");
            Nouns.Write(cm.Linguistics, OUT, tc.Name);
            W(cm, OUT, "}");
        }
    }

    public static void WriteConstantTextANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var text = Get<TextStream>(p, CoreModule.ConstantTextAnnot);
        if (text is not null) W(cm, OUT, " {text: '%S'}", text);
    }

    public static void WriteConstantUseOptionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var uo = Get<UseOption>(p, CoreModule.ConstantUseOptionAnnot);
        if (uo is not null) W(cm, OUT, " {use option: %W}", uo.Name);
    }

    public static void WriteConstantVerbFormANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var vf = Get<VerbForm>(p, CoreModule.ConstantVerbFormAnnot);
        if (vf is not null)
        {
            W(cm, OUT, " {verb form: ");
            // Upstream logs the verb form to the debugging log, not to OUT.
            Verbs.LogForm(cm.Linguistics, vf);
            W(cm, OUT, "}");
        }
    }

    public static void WriteConstantVersionNumberANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var H = Get<SemanticVersionNumberHolder>(p, CoreModule.ConstantVersionNumberAnnot);
        if (H is not null) W(cm, OUT, " {version: %v}", H.Version);
    }

    public static void WriteConditionTenseANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var tp = Get<TimePeriod>(p, CoreModule.ConditionTenseAnnot);
        if (tp is not null)
        {
            W(cm, OUT, " {condition tense: ");
            Occurrence.Log(cm.Linguistics, OUT, tp);
            W(cm, OUT, "}");
        }
    }

    public static void WriteConstantEnumerationANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {enumeration: %d}", Annotations.ReadInt(p, CoreModule.ConstantEnumerationAnnot));

    public static void WriteConstantNumberANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {number: %d}", Annotations.ReadInt(p, CoreModule.ConstantNumberAnnot));

    public static void WriteConvertedSNANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.ConvertedSnAnnot, " {converted SN}");

    public static void WriteExplicitInameANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {explicit iname: %n}", Get<InterName>(p, CoreModule.ExplicitInameAnnot));

    public static void WriteExplicitLiteralANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.ExplicitLiteralAnnot, " {explicit literal}");

    public static void WriteIsPhraseOptionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.IsPhraseOptionAnnot, " {is phrase option}");

    public static void WriteKindOfValueANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var K = Get<Kind>(p, CoreModule.KindOfValueAnnot);
        if (K is not null) W(cm, OUT, " {kind: %u}", K);
    }

    public static void WriteNothingObjectANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.NothingObjectAnnot, " {nothing}");

    public static void WritePhraseOptionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (Annotations.ReadInt(p, CoreModule.PhraseOptionAnnot) != 0)
            W(cm, OUT, " {phrase option: %08x}", Annotations.ReadInt(p, CoreModule.PhraseOptionAnnot));
    }

    public static void WritePropertyNameUsedAsNounANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.PropertyNameUsedAsNounAnnot, " {property name used as noun}");

    public static void WritePropositionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var prop = Get<PcalcProp>(p, CoreModule.PropositionAnnot);
        if (prop is not null)
        {
            W(cm, OUT, " {proposition: ");
            Propositions.Write(cm.Calculus, OUT, prop);
            W(cm, OUT, "}");
        }
    }

    public static void WriteRecordAsSelfANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.RecordAsSelfAnnot, " {record as self}");

    public static void WriteResponseCodeANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        W(cm, OUT, " {response code: %c}", 'A' + Annotations.ReadInt(p, CoreModule.ResponseCodeAnnot));

    public static void WriteSaveSelfANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.SaveSelfAnnot, " {save self}");

    public static void WriteSelfObjectANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.SelfObjectAnnot, " {self}");

    public static void WriteTenseMarkerANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var gu = Get<GrammaticalUsage>(p, CoreModule.TenseMarkerAnnot);
        if (gu is not null)
        {
            W(cm, OUT, " {tense marker: ");
            Stock.WriteUsage(cm.Linguistics, OUT, gu,
                Lcon.SenseLcw + Lcon.VoiceLcw + Lcon.TenseLcw + Lcon.PersonLcw + Lcon.NumberLcw);
            W(cm, OUT, "}");
        }
    }

    public static void WriteTextUnescapedANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        Flag(cm, OUT, p, CoreModule.TextUnescapedAnnot, " {text unescaped}");

    public static void GrantSpecPermissions(CompilerModule cm)
    {
        AllowAnnotationToSpecification(cm, Startup.MeaningAnnot);
        AllowAnnotationToSpecification(cm, CoreModule.ConvertedSnAnnot);
        AllowAnnotationToSpecification(cm, Startup.SubjectTermAnnot);
        AllowAnnotationToSpecification(cm, CoreModule.EpistemologicalStatusAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantActivityAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantBinaryPredicateAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantConstantPhraseAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantEnumerationAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantEquationAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantInstanceAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantNamedRulebookOutcomeAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantNumberAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantPropertyAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantRuleAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantRulebookAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantTableAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantTableColumnAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantTextAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantUseOptionAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantVerbFormAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ConstantVersionNumberAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ExplicitLiteralAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.KindOfValueAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.NothingObjectAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.PropertyNameUsedAsNounAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.PropositionAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.ResponseCodeAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.SelfObjectAnnot);
        Allow(cm, CoreModule.ConstantNt, CoreModule.TextUnescapedAnnot);
        Allow(cm, CoreModule.LocalVariableNt, CoreModule.ConstantLocalVariableAnnot);
        Allow(cm, CoreModule.LocalVariableNt, CoreModule.KindOfValueAnnot);
        Allow(cm, CoreModule.LogicalTenseNt, CoreModule.ConditionTenseAnnot);
        Allow(cm, CoreModule.LogicalTenseNt, CoreModule.TenseMarkerAnnot);
        Allow(cm, CoreModule.NonlocalVariableNt, CoreModule.ConstantNonlocalVariableAnnot);
        Allow(cm, CoreModule.NonlocalVariableNt, CoreModule.KindOfValueAnnot);
        Allow(cm, CoreModule.PropertyValueNt, CoreModule.RecordAsSelfAnnot);
        Allow(cm, CoreModule.TestPhraseOptionNt, CoreModule.PhraseOptionAnnot);
        Allow(cm, CoreModule.TestPropositionNt, CoreModule.PropositionAnnot);
        Allow(cm, NodeType.UnknownNt, Startup.PrepositionAnnot);
        Allow(cm, NodeType.UnknownNt, Startup.VerbAnnot);
    }

    public static void AllowAnnotationToSpecification(CompilerModule cm, int annot)
    {
        Allow(cm, NodeType.UnknownNt, annot);
        AllowCat(cm, CoreModule.LvalueNcat, annot);
        AllowCat(cm, CoreModule.RvalueNcat, annot);
        AllowCat(cm, CoreModule.CondNcat, annot);
    }

    public static void CopyAnnotations(CompilerModule cm, ParseNodeAnnotation? to, ParseNodeAnnotation? from)
    {
        if (from!.AnnotationId == CoreModule.PropositionAnnot)
            to!.AnnotationPointer = Propositions.Copy(cm.Calculus, from.AnnotationPointer as PcalcProp);
    }
}
