// Ported from Inform 7, assertions module: Chapter 8/Adjective Meanings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>adjective_task_data</c>.</summary>
public sealed class AdjectiveTaskData
{
    public int TaskMode;
    public I6Schema? CallToSupportFunction;
    public I6Schema? CodeToPerform;
}

/// <summary>Upstream's <c>adjective_meaning</c>.</summary>
public sealed class AdjectiveMeaning : Allocated
{
    public Adjective? OwningAdjective;
    public AdjectiveDomainData Domain = new();
    public AdjectiveMeaningFamily? Family;
    public object? FamilySpecificData;
    public AdjectiveMeaning? NegatedFrom;
    public Wording IndexingText;
    public ParseNode? DefinedAt;
    public int SchemasPrepared;
    public AdjectiveTaskData[] TaskData = CArrays.New<AdjectiveTaskData>(4);
    public int HasBeenCompiledInSupportFunction;
}

/// <summary>Upstream's <c>adjective_meaning_family</c>.</summary>
public sealed class AdjectiveMeaningFamily : Allocated
{
    public MethodSet? Methods;
    public int DefinitionClaimPriority;
}

public sealed partial class AssertionsModule
{
    public const int NoTaskmode = 1; // NO_TASKMODE
    public const int DirectTaskmode = 2; // DIRECT_TASKMODE
    public const int ViaSupportFunctionTaskmode = 3; // VIA_SUPPORT_FUNCTION_TASKMODE
    public const int ClaimDefinitionSentenceAdjmMtid = 86; // CLAIM_DEFINITION_SENTENCE_ADJM_MTID
    public const int AssertAdjmMtid = 87; // ASSERT_ADJM_MTID
    public const int PrepareSchemasAdjmMtid = 88; // PREPARE_SCHEMAS_ADJM_MTID
    public const int GenerateInSupportFunctionAdjmMtid = 89; // GENERATE_IN_SUPPORT_FUNCTION_ADJM_MTID
    public const int IndexAdjmMtid = 90; // INDEX_ADJM_MTID
    public const int NoDefinedTaskmodeValues = 3; // NO_DEFINED_TASKMODE_VALUES
}

public static partial class AdjectiveMeanings
{
    public static AdjectiveMeaning? New(CompilerModule cm, AdjectiveMeaningFamily? family, object? details, Wording W) =>
        throw Seam.NotPorted("AdjectiveMeanings__new");

    public static AdjectiveMeaning? Negate(CompilerModule cm, AdjectiveMeaning? other) =>
        throw Seam.NotPorted("AdjectiveMeanings__negate");

    public static void InitialiseTaskData(CompilerModule cm, AdjectiveTaskData? atd) =>
        throw Seam.NotPorted("AdjectiveMeanings__initialise_task_data");

    public static void CopyTaskData(CompilerModule cm, AdjectiveTaskData? to, AdjectiveTaskData? from) =>
        throw Seam.NotPorted("AdjectiveMeanings__copy_task_data");

    public static void InitialiseAllTaskData(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeanings__initialise_all_task_data");

    public static void NegateTaskData(CompilerModule cm, AdjectiveMeaning? am, AdjectiveMeaning? other) =>
        throw Seam.NotPorted("AdjectiveMeanings__negate_task_data");

    public static I6Schema? MakeSchema(CompilerModule cm, AdjectiveMeaning? am, int T) =>
        throw Seam.NotPorted("AdjectiveMeanings__make_schema");

    public static void PerformTaskViaFunction(CompilerModule cm, AdjectiveMeaning? am, int T) =>
        throw Seam.NotPorted("AdjectiveMeanings__perform_task_via_function");

    public static I6Schema? GetSchema(CompilerModule cm, AdjectiveMeaning? am, int T) =>
        throw Seam.NotPorted("AdjectiveMeanings__get_schema");

    public static I6Schema? GetSchemaWithoutCall(CompilerModule cm, AdjectiveMeaning? am, int T) =>
        throw Seam.NotPorted("AdjectiveMeanings__get_schema_without_call");

    public static AdjectiveMeaningFamily? NewFamily(CompilerModule cm, int N) =>
        throw Seam.NotPorted("AdjectiveMeanings__new_family");

    public static AdjectiveMeaning? ClaimDefinition(CompilerModule cm, ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW) =>
        throw Seam.NotPorted("AdjectiveMeanings__claim_definition");

    public static int Assert(CompilerModule cm, AdjectiveMeaning? am, InferenceSubject? subj, int parity) =>
        throw Seam.NotPorted("AdjectiveMeanings__assert");

    public static void PrepareSchemas(CompilerModule cm, AdjectiveMeaning? am, int task) =>
        throw Seam.NotPorted("AdjectiveMeanings__prepare_schemas");

    public static int GenerateInSupportFunction(CompilerModule cm, AdjectiveMeaning? am, int T, StackFrame? phsf) =>
        throw Seam.NotPorted("AdjectiveMeanings__generate_in_support_function");

    public static int CanGenerateInSupportFunction(CompilerModule cm, AdjectiveMeaning? am, int T) =>
        throw Seam.NotPorted("AdjectiveMeanings__can_generate_in_support_function");

    public static int NscgInner(CompilerModule cm, AdjectiveMeaning? am, int T, int emitFlag, StackFrame? phsf) =>
        throw Seam.NotPorted("AdjectiveMeanings__nscg_inner");

    public static int NonstandardIndexEntry(CompilerModule cm, TextStream? OUT, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeanings__nonstandard_index_entry");
}
