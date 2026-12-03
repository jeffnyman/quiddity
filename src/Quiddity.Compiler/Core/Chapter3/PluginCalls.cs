// Ported from Inform 7, core module: Chapter 3/Plugin Calls.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public const int ProductionLinePlug = 1; // PRODUCTION_LINE_PLUG
    public const int ActOnSpecialNpsPlug = 2; // ACT_ON_SPECIAL_NPS_PLUG
    public const int DetectBodysnatchingPlug = 3; // DETECT_BODYSNATCHING_PLUG
    public const int InterveneInAssertionPlug = 4; // INTERVENE_IN_ASSERTION_PLUG
    public const int CreationPlug = 5; // CREATION_PLUG
    public const int UnusualPropertyValuePlug = 6; // UNUSUAL_PROPERTY_VALUE_PLUG
    public const int IrregularGenitiveInAssemblyPlug = 7; // IRREGULAR_GENITIVE_IN_ASSEMBLY_PLUG
    public const int MakeSpecialMeaningsPlug = 8; // MAKE_SPECIAL_MEANINGS_PLUG
    public const int OfferedPropertyPlug = 9; // OFFERED_PROPERTY_PLUG
    public const int OfferedSpecificationPlug = 10; // OFFERED_SPECIFICATION_PLUG
    public const int RefineImplicitNounPlug = 11; // REFINE_IMPLICIT_NOUN_PLUG
    public const int NewAssertionNotifyPlug = 12; // NEW_ASSERTION_NOTIFY_PLUG
    public const int TypecheckEqualityPlug = 13; // TYPECHECK_EQUALITY_PLUG
    public const int VariableValueNotifyPlug = 14; // VARIABLE_VALUE_NOTIFY_PLUG
    public const int NewRuleDefnNotifyPlug = 15; // NEW_RULE_DEFN_NOTIFY_PLUG
    public const int NewRcdNotifyPlug = 16; // NEW_RCD_NOTIFY_PLUG
    public const int CompareConstantPlug = 17; // COMPARE_CONSTANT_PLUG
    public const int CompileConstantPlug = 18; // COMPILE_CONSTANT_PLUG
    public const int CompileConditionPlug = 19; // COMPILE_CONDITION_PLUG
    public const int MoreSpecificPlug = 20; // MORE_SPECIFIC_PLUG
    public const int ParseCompositeNqsPlug = 21; // PARSE_COMPOSITE_NQS_PLUG
    public const int CompleteModelPlug = 22; // COMPLETE_MODEL_PLUG
    public const int CreateInferenceSubjectsPlug = 23; // CREATE_INFERENCE_SUBJECTS_PLUG
    public const int DefaultAppearancePlug = 24; // DEFAULT_APPEARANCE_PLUG
    public const int InferenceDrawnNotifyPlug = 25; // INFERENCE_DRAWN_NOTIFY_PLUG
    public const int NameToEarlyInfsPlug = 26; // NAME_TO_EARLY_INFS_PLUG
    public const int NewBaseKindNotifyPlug = 27; // NEW_BASE_KIND_NOTIFY_PLUG
    public const int NewInstanceNotifyPlug = 28; // NEW_INSTANCE_NOTIFY_PLUG
    public const int NewPermissionNotifyPlug = 29; // NEW_PERMISSION_NOTIFY_PLUG
    public const int NewActivityNotifyPlug = 30; // NEW_ACTIVITY_NOTIFY_PLUG
    public const int NewPropertyNotifyPlug = 31; // NEW_PROPERTY_NOTIFY_PLUG
    public const int NewSubjectNotifyPlug = 32; // NEW_SUBJECT_NOTIFY_PLUG
    public const int NewVariableNotifyPlug = 33; // NEW_VARIABLE_NOTIFY_PLUG
    public const int SetKindNotifyPlug = 34; // SET_KIND_NOTIFY_PLUG
    public const int SetSubkindNotifyPlug = 35; // SET_SUBKIND_NOTIFY_PLUG
    public const int PlaceRulePlug = 36; // PLACE_RULE_PLUG
    public const int RulePlacementNotifyPlug = 37; // RULE_PLACEMENT_NOTIFY_PLUG
    public const int CompileTestHeadPlug = 38; // COMPILE_TEST_HEAD_PLUG
    public const int CompileTestTailPlug = 39; // COMPILE_TEST_TAIL_PLUG
    public const int InlineAnnotationPlug = 40; // INLINE_ANNOTATION_PLUG
    public const int NewActionNotifyPlug = 41; // NEW_ACTION_NOTIFY_PLUG
    public const int DivertApClausePlug = 42; // DIVERT_AP_CLAUSE_PLUG
    public const int WriteApClauseIdPlug = 43; // WRITE_AP_CLAUSE_ID_PLUG
    public const int AspectOfApClauseIdPlug = 44; // ASPECT_OF_AP_CLAUSE_ID_PLUG
    public const int CompareApSpecificityPlug = 45; // COMPARE_AP_SPECIFICITY_PLUG
    public const int NewApClausePlug = 46; // NEW_AP_CLAUSE_PLUG
    public const int ParseApClausePlug = 47; // PARSE_AP_CLAUSE_PLUG
    public const int ValidateApClausePlug = 48; // VALIDATE_AP_CLAUSE_PLUG
    public const int ActOnAnlEntryOptionsPlug = 49; // ACT_ON_ANL_ENTRY_OPTIONS_PLUG
    public const int SetPatternMatchRequirementsPlug = 50; // SET_PATTERN_MATCH_REQUIREMENTS_PLUG
    public const int CompilePatternMatchClausePlug = 51; // COMPILE_PATTERN_MATCH_CLAUSE_PLUG
    public const int NoDefinedPlugValues = 51; // NO_DEFINED_PLUG_VALUES

    public List<object>?[] PluginRulebooks = new List<object>?[52]; // plugin_rulebooks
}

public sealed partial class CoreNonterminals
{
    private int LanguageElementR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("language_element_NTMR");
}

public static partial class PluginCalls
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("PluginCalls__start");

    public static void Plug(CompilerModule cm, int code, Delegate? R) =>
        throw Seam.NotPorted("PluginCalls__plug");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? timer) =>
        throw Seam.NotPorted("PluginCalls__production_line");

    public static int ActOnSpecialNPs(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("PluginCalls__act_on_special_NPs");

    public static int DetectBodysnatching(CompilerModule cm, InferenceSubject? body, ref int snatcher, ref InferenceSubject? counterpart) =>
        throw Seam.NotPorted("PluginCalls__detect_bodysnatching");

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("PluginCalls__intervene_in_assertion");

    public static int Creation(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("PluginCalls__creation");

    public static int UnusualPropertyValue(CompilerModule cm, ParseNode? py) =>
        throw Seam.NotPorted("PluginCalls__unusual_property_value");

    public static int IrregularGenitive(CompilerModule cm, InferenceSubject? owner, TextStream? genitive, ref int propriety) =>
        throw Seam.NotPorted("PluginCalls__irregular_genitive");

    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("PluginCalls__make_special_meanings");

    public static int OfferedProperty(CompilerModule cm, Kind? K, ParseNode? owner, ParseNode? what) =>
        throw Seam.NotPorted("PluginCalls__offered_property");

    public static int OfferedSpecification(CompilerModule cm, ParseNode? owner, Wording W) =>
        throw Seam.NotPorted("PluginCalls__offered_specification");

    public static int RefineImplicitNoun(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("PluginCalls__refine_implicit_noun");

    public static int NewAssertionNotify(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("PluginCalls__new_assertion_notify");

    public static int TypecheckEquality(CompilerModule cm, Kind? K1, Kind? K2) =>
        throw Seam.NotPorted("PluginCalls__typecheck_equality");

    public static int VariableSetWarning(CompilerModule cm, NonlocalVariable? q, ParseNode? val) =>
        throw Seam.NotPorted("PluginCalls__variable_set_warning");

    public static int NewRuleDefnNotify(CompilerModule cm, ImperativeDefn? id, RuleFamilyData? rfd) =>
        throw Seam.NotPorted("PluginCalls__new_rule_defn_notify");

    public static int NewRcdNotify(CompilerModule cm, IdRuntimeContextData? rcd) =>
        throw Seam.NotPorted("PluginCalls__new_rcd_notify");

    public static int CompareConstant(CompilerModule cm, ParseNode? c1, ParseNode? c2, ref int rv) =>
        throw Seam.NotPorted("PluginCalls__compare_constant");

    public static int CompileConstant(CompilerModule cm, ValueHolster? VH, Kind? K, ParseNode? spec) =>
        throw Seam.NotPorted("PluginCalls__compile_constant");

    public static int CompileCondition(CompilerModule cm, ValueHolster? VH, ParseNode? spec) =>
        throw Seam.NotPorted("PluginCalls__compile_condition");

    public static int MoreSpecific(CompilerModule cm, Instance? I1, Instance? I2) =>
        throw Seam.NotPorted("PluginCalls__more_specific");

    public static int ParseCompositeNQs(CompilerModule cm, ref Wording W, ref Wording DW, ref Quantifier? quantifierUsed, ref Kind? someKind) =>
        throw Seam.NotPorted("PluginCalls__parse_composite_NQs");

    public static int CompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("PluginCalls__complete_model");

    public static int CreateInferenceSubjects(CompilerModule cm) =>
        throw Seam.NotPorted("PluginCalls__create_inference_subjects");

    public static int DefaultAppearance(CompilerModule cm, InferenceSubject? infs, ParseNode? txt) =>
        throw Seam.NotPorted("PluginCalls__default_appearance");

    public static int InferenceDrawn(CompilerModule cm, Inference? I, InferenceSubject? subj) =>
        throw Seam.NotPorted("PluginCalls__inference_drawn");

    public static int NameToEarlyInfs(CompilerModule cm, Wording W, ref InferenceSubject? infs) =>
        throw Seam.NotPorted("PluginCalls__name_to_early_infs");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? K, Kind? super, TextStream? d, Wording W) =>
        throw Seam.NotPorted("PluginCalls__new_base_kind_notify");

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? nc) =>
        throw Seam.NotPorted("PluginCalls__new_named_instance_notify");

    public static int NewPermissionNotify(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("PluginCalls__new_permission_notify");

    public static int NewActivityNotify(CompilerModule cm, Activity? act) =>
        throw Seam.NotPorted("PluginCalls__new_activity_notify");

    public static int NewPropertyNotify(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("PluginCalls__new_property_notify");

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("PluginCalls__new_subject_notify");

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? q) =>
        throw Seam.NotPorted("PluginCalls__new_variable_notify");

    public static int SetKindNotify(CompilerModule cm, Instance? I, Kind? k) =>
        throw Seam.NotPorted("PluginCalls__set_kind_notify");

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super) =>
        throw Seam.NotPorted("PluginCalls__set_subkind_notify");

    public static int PlaceRule(CompilerModule cm, Rule? R, Rulebook? originalOwner, ref Rulebook? newOwner) =>
        throw Seam.NotPorted("PluginCalls__place_rule");

    public static int RulePlacementNotify(CompilerModule cm, Rule? R, Rulebook? originalOwner, int side, Rule? refRule) =>
        throw Seam.NotPorted("PluginCalls__rule_placement_notify");

    public static int CompileTestHead(CompilerModule cm, IdBody? idb, Rule? R, ref int tests) =>
        throw Seam.NotPorted("PluginCalls__compile_test_head");

    public static int CompileTestTail(CompilerModule cm, IdBody? idb, Rule? R) =>
        throw Seam.NotPorted("PluginCalls__compile_test_tail");

    public static int NonstandardInlineAnnotation(CompilerModule cm, int annot, ParseNode? supplied) =>
        throw Seam.NotPorted("PluginCalls__nonstandard_inline_annotation");

    public static int NewActionNotify(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("PluginCalls__new_action_notify");

    public static int DivertAPClauseID(CompilerModule cm, SharedVariable? stv, ref int id) =>
        throw Seam.NotPorted("PluginCalls__divert_AP_clause_ID");

    public static int WriteAPClauseID(CompilerModule cm, TextStream? OUT, int C) =>
        throw Seam.NotPorted("PluginCalls__write_AP_clause_ID");

    public static int AspectOfAPClauseID(CompilerModule cm, int C, ref int A) =>
        throw Seam.NotPorted("PluginCalls__aspect_of_AP_clause_ID");

    public static int CompareAPSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2, ref int rv, ref int ignoreIn) =>
        throw Seam.NotPorted("PluginCalls__compare_AP_specificity");

    public static int NewActionVariableClause(CompilerModule cm, ActionPattern? ap, ApClause? apoc) =>
        throw Seam.NotPorted("PluginCalls__new_action_variable_clause");

    public static int ParseAPClause(CompilerModule cm, ActionName? an, AnlClause? c, ref int bits) =>
        throw Seam.NotPorted("PluginCalls__parse_AP_clause");

    public static int ValidateAPClause(CompilerModule cm, ActionName? an, AnlClause? c, ref int outcome) =>
        throw Seam.NotPorted("PluginCalls__validate_AP_clause");

    public static int ActOnANLEntryOptions(CompilerModule cm, AnlEntry? entry, int entryOptions, ref int fail) =>
        throw Seam.NotPorted("PluginCalls__act_on_ANL_entry_options");

    public static int SetPatternMatchRequirements(CompilerModule cm, ActionPattern? ap, ref int cpm, ref int needed, ref ApClause? neededApoc) =>
        throw Seam.NotPorted("PluginCalls__set_pattern_match_requirements");

    public static int CompilePatternMatchClause(CompilerModule cm, ActionPattern? ap, int cpmc) =>
        throw Seam.NotPorted("PluginCalls__compile_pattern_match_clause");
}
