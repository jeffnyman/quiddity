// Ported from Inform 7, assertions module: Chapter 8/Explicit Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>explicit_bp_data</c>.</summary>
public sealed class ExplicitBpData : Allocated
{
    public int FormOfRelation;
    public Property? I6StorageProperty;
    public EquivalenceBpData? EquivData;
    public InterName? V2vBitmapIname;
    public int StoreDynamically;
}

public sealed partial class AssertionsModule
{
    public const int RelationImplicit = -1; // Relation_Implicit
    public const int RelationOtoO = 1; // Relation_OtoO
    public const int RelationOtoV = 2; // Relation_OtoV
    public const int RelationVtoO = 3; // Relation_VtoO
    public const int RelationVtoV = 4; // Relation_VtoV
    public const int RelationSymOtoO = 5; // Relation_Sym_OtoO
    public const int RelationSymVtoV = 6; // Relation_Sym_VtoV
    public const int RelationEquiv = 7; // Relation_Equiv

    public BpFamily? ExplicitBpFamily; // explicit_bp_family
    public BpFamily? ByFunctionBpFamily; // by_function_bp_family
}

public static partial class ExplicitRelations
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ExplicitRelations__start");

    public static int IsExplicitWithRuntimeStorage(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__is_explicit_with_runtime_storage");

    public static int AllowArbitraryAssertions(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__allow_arbitrary_assertions");

    public static void StoreDynamically(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__store_dynamically");

    public static int StoredDynamically(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__stored_dynamically");

    public static int RelatesValuesNotObjects(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__relates_values_not_objects");

    public static BinaryPredicate? MakePairSketchily(CompilerModule cm, WordAssemblage wa) =>
        throw Seam.NotPorted("ExplicitRelations__make_pair_sketchily");

    public static Property? GetI6StorageProperty(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__get_i6_storage_property");

    public static int GetFormOfRelation(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__get_form_of_relation");

    public static string? FormToText(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__form_to_text");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("ExplicitRelations__typecheck");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("ExplicitRelations__assert");

    public static void InferPropertyBasedRelation(CompilerModule cm, BinaryPredicate? bp, InferenceSubject? infs0, InferenceSubject? infs1) =>
        throw Seam.NotPorted("ExplicitRelations__infer_property_based_relation");

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("ExplicitRelations__schema");

    public static int DescribeForProblems(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__describe_for_problems");

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__describe_for_index");

    public static void RELBrDescribeBriefly(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ExplicitRelations__REL_br_describe_briefly");
}
