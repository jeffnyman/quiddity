// Ported from Inform 7, runtime module: Chapter 5/Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>bp_compilation_data</c>.</summary>
public sealed class BpCompilationData
{
    public PackageRequest? BpPackage;
    public InterName? DataIname;
    public InterName? HandlerIname;
    public InterName? InitialiserIname;
    public int RecordNeeded;
    public int FastRouteFinding;
    public RelationGuard? Guarding;
}

/// <summary>Upstream's <c>relation_guard</c>.</summary>
public sealed class RelationGuard : Allocated
{
    public BinaryPredicate? Guarding;
    public Kind? CheckL;
    public Kind? CheckR;
    public I6Schema? InnerTest;
    public I6Schema? InnerMakeTrue;
    public I6Schema? InnerMakeFalse;
    public I6Schema? F0;
    public I6Schema? F1;
    public InterName? GuardF0Iname;
    public InterName? GuardF1Iname;
    public InterName? GuardTestIname;
    public InterName? GuardMakeTrueIname;
    public InterName? GuardMakeFalseIname;
}

public sealed partial class RuntimeModule
{
    public int WordCompiled; // word_compiled
    public int BitCounter; // bit_counter
    public int WordsCompiled; // words_compiled
    public int[]? RelationIndices; // relation_indices
}

public static partial class RTRelations
{
    public static void DefBit(CompilerModule cm, int id, uint val) =>
        throw Seam.NotPorted("RTRelations__def_bit");

    public static void CompileGenericConstants(CompilerModule cm) =>
        throw Seam.NotPorted("RTRelations__compile_generic_constants");

    public static BpCompilationData? NewCompilationData(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__package");

    public static void MarkAsNeeded(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__mark_as_needed");

    public static InterName? Iname(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__iname");

    public static InterName? InitialiserIname(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__initialiser_iname");

    public static InterName? HandlerIname(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__handler_iname");

    public static void UseFrf(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__use_frf");

    public static void Guard(CompilerModule cm, BinaryPredicate? bp, RelationGuard? rg) =>
        throw Seam.NotPorted("RTRelations__guard");

    public static int Minimal(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__minimal");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTRelations__compile");

    public static void MetadataAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTRelations__metadata_agent");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTRelations__compilation_agent");

    public static void DefaultValueOfRelationKind(CompilerModule cm, InterName? identifier, Kind? K) =>
        throw Seam.NotPorted("RTRelations__default_value_of_relation_kind");

    public static void BeginBitStream(CompilerModule cm) =>
        throw Seam.NotPorted("RTRelations__begin_bit_stream");

    public static void CompileBit(CompilerModule cm, int b) =>
        throw Seam.NotPorted("RTRelations__compile_bit");

    public static void EndBitStream(CompilerModule cm) =>
        throw Seam.NotPorted("RTRelations__end_bit_stream");

    public static void CompileVtovStorage(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__compile_vtov_storage");

    public static int InfsInDomain(CompilerModule cm, InferenceSubject? infs, BinaryPredicate? bp, int index) =>
        throw Seam.NotPorted("RTRelations__infs_in_domain");

    public static int RelationRange(CompilerModule cm, BinaryPredicate? bp, int index) =>
        throw Seam.NotPorted("RTRelations__relation_range");

    public static void AllocateIndexStorage(CompilerModule cm) =>
        throw Seam.NotPorted("RTRelations__allocate_index_storage");

    public static void SetRelationIndex(CompilerModule cm, InferenceSubject? infs, int i, int v) =>
        throw Seam.NotPorted("RTRelations__set_relation_index");

    public static int GetRelationIndex(CompilerModule cm, InferenceSubject? infs, int i) =>
        throw Seam.NotPorted("RTRelations__get_relation_index");

    public static void FreeIndexStorage(CompilerModule cm) =>
        throw Seam.NotPorted("RTRelations__free_index_storage");

    public static void EquivalenceRelationMakeSingletonPartitions(CompilerModule cm, BinaryPredicate? bp, int domainSize) =>
        throw Seam.NotPorted("RTRelations__equivalence_relation_make_singleton_partitions");

    public static void EquivalenceRelationMergeClasses(CompilerModule cm, BinaryPredicate? bp, int domainSize, int ix1, int ix2) =>
        throw Seam.NotPorted("RTRelations__equivalence_relation_merge_classes");

    public static void EquivalenceRelationAddProperties(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RTRelations__equivalence_relation_add_properties");

    public static int EquivalenceRelationGetClass(CompilerModule cm, BinaryPredicate? bp, int ix) =>
        throw Seam.NotPorted("RTRelations__equivalence_relation_get_class");

    public static void GuardCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTRelations__guard_compilation_agent");

    public static void CompileFunctionToDecide(CompilerModule cm, InterName? rname, Wording W, BpTermDetails par1, BpTermDetails par2) =>
        throw Seam.NotPorted("RTRelations__compile_function_to_decide");

    public static void AddTermAsCallParameter(CompilerModule cm, StackFrame? phsf, BpTermDetails bptd) =>
        throw Seam.NotPorted("RTRelations__add_term_as_call_parameter");
}
