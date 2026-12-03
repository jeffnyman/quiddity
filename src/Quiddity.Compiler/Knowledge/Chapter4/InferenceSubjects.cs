// Ported from Inform 7, knowledge module: Chapter 4/Inference Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>inference_subject_family</c>.</summary>
public sealed class InferenceSubjectFamily : Allocated
{
    public MethodSet? Methods;
}

/// <summary>Upstream's <c>inference_subject</c>.</summary>
public sealed class InferenceSubject : Allocated
{
    public InferenceSubject? BroaderThan;
    public InferenceSubjectFamily? InfsFamily;
    public object? Represents;
    public object?[] AdditionalDataForFeatures = new object?[32];
    public List<object>? InfList;
    public List<object>? ImpList;
    public List<PropertyPermission>? PermissionsList;
    public AssembliesData Assemblies = new();
    public NonlocalVariable? AliasVariable;
    public ParseNode? InfsCreatedAt;
    public string? InfsNameInLog;
}

public sealed partial class KnowledgeModule
{
    public const int GetNameTextInfsMtid = 91; // GET_NAME_TEXT_INFS_MTID
    public const int GetDefaultCertaintyInfsMtid = 92; // GET_DEFAULT_CERTAINTY_INFS_MTID
    public const int NewPermissionGrantedInfsMtid = 93; // NEW_PERMISSION_GRANTED_INFS_MTID
    public const int MakeAdjConstDomainInfsMtid = 94; // MAKE_ADJ_CONST_DOMAIN_INFS_MTID
    public const int CompleteModelInfsMtid = 95; // COMPLETE_MODEL_INFS_MTID
    public const int CheckModelInfsMtid = 96; // CHECK_MODEL_INFS_MTID
    public const int EmitElementInfsMtid = 97; // EMIT_ELEMENT_INFS_MTID
    public const int EmitAllInfsMtid = 98; // EMIT_ALL_INFS_MTID
    public const int EmitOneInfsMtid = 99; // EMIT_ONE_INFS_MTID

    public InferenceSubject? ModelWorld; // model_world
    public InferenceSubject? GlobalVariables; // global_variables
    public InferenceSubject? GlobalConstants; // global_constants
    public InferenceSubject? Relations; // relations
    public InferenceSubjectFamily? FundamentalsFamily; // fundamentals_family
    public int NoRoots; // no_roots
}

public static partial class InferenceSubjects
{
    public static InferenceSubjectFamily? NewFamily(CompilerModule cm) =>
        throw Seam.NotPorted("InferenceSubjects__new_family");

    public static InferenceSubjectFamily? Fundamentals(CompilerModule cm) =>
        throw Seam.NotPorted("InferenceSubjects__fundamentals");

    public static int FundamentalCertainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__fundamental_certainty");

    public static InferenceSubject? NewFundamental(CompilerModule cm, InferenceSubject? from, string? logName) =>
        throw Seam.NotPorted("InferenceSubjects__new_fundamental");

    public static void MakeBuiltIn(CompilerModule cm) =>
        throw Seam.NotPorted("InferenceSubjects__make_built_in");

    public static InferenceSubject? New(CompilerModule cm, InferenceSubject? from, InferenceSubjectFamily? family, object? gp, string? logName) =>
        throw Seam.NotPorted("InferenceSubjects__new");

    public static void InfsInitialise(CompilerModule cm, InferenceSubject? infs, object? gp, InferenceSubjectFamily? family, InferenceSubject? from, string? logName) =>
        throw Seam.NotPorted("InferenceSubjects__infs_initialise");

    public static void AliasToNonlocalVariable(CompilerModule cm, InferenceSubject? infs, NonlocalVariable? q) =>
        throw Seam.NotPorted("InferenceSubjects__alias_to_nonlocal_variable");

    public static int AliasedButDiverted(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__aliased_but_diverted");

    public static InferenceSubject? Divert(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__divert");

    public static int IsWithin(CompilerModule cm, InferenceSubject? smaller, InferenceSubject? larger) =>
        throw Seam.NotPorted("InferenceSubjects__is_within");

    public static int IsStrictlyWithin(CompilerModule cm, InferenceSubject? subj, InferenceSubject? larger) =>
        throw Seam.NotPorted("InferenceSubjects__is_strictly_within");

    public static InferenceSubject? NarrowestBroaderSubject(CompilerModule cm, InferenceSubject? narrow) =>
        throw Seam.NotPorted("InferenceSubjects__narrowest_broader_subject");

    public static void FallsWithin(CompilerModule cm, InferenceSubject? narrow, InferenceSubject? broad) =>
        throw Seam.NotPorted("InferenceSubjects__falls_within");

    public static ParseNode? WhereCreated(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__where_created");

    public static AssembliesData? GetAssembliesData(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__get_assemblies_data");

    public static List<object>? GetInferences(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__get_inferences");

    public static List<object>? GetImplications(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__get_implications");

    public static List<object>? GetPermissions(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__get_permissions");

    public static InferenceSubject? FromSpecification(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("InferenceSubjects__from_specification");

    public static ParseNode? AsConstant(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__as_constant");

    public static int IsAnObject(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__is_an_object");

    public static int IsAKindOfObject(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__is_a_kind_of_object");

    public static void Log(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__log");

    public static void LogKnowledgeAbout(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__log_knowledge_about");

    public static void LogInfsHierarchy(CompilerModule cm) =>
        throw Seam.NotPorted("InferenceSubjects__log_infs_hierarchy");

    public static void LogSubjectsHierarchically(CompilerModule cm, InferenceSubject? infs, int count) =>
        throw Seam.NotPorted("InferenceSubjects__log_subjects_hierarchically");

    public static Wording GetNameText(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__get_name_text");

    public static int GetDefaultCertainty(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__get_default_certainty");

    public static void NewPermissionGranted(CompilerModule cm, InferenceSubject? infs, PropertyPermission? pp) =>
        throw Seam.NotPorted("InferenceSubjects__new_permission_granted");

    public static void MakeAdjConstDomain(CompilerModule cm, InferenceSubject? infs, Instance? nc, Property? prn) =>
        throw Seam.NotPorted("InferenceSubjects__make_adj_const_domain");

    public static void CompleteModel(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__complete_model");

    public static void CheckModel(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InferenceSubjects__check_model");

    public static void EmitElementOfCondition(CompilerModule cm, InferenceSubject? infs, InterSymbol? t0S) =>
        throw Seam.NotPorted("InferenceSubjects__emit_element_of_condition");

    public static void EmitAll(CompilerModule cm) =>
        throw Seam.NotPorted("InferenceSubjects__emit_all");
}
