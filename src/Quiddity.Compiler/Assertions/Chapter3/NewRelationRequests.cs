// Ported from Inform 7, assertions module: Chapter 3/New Relation Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>relation_request_term</c>.</summary>
public sealed class RelationRequestTerm
{
    public Kind? Domain;
    public Wording CALLW;
    public int Unique;
}

/// <summary>Upstream's <c>relation_request</c>.</summary>
public sealed class RelationRequest
{
    public Wording RW;
    public RelationRequestTerm[] Terms = CArrays.New<RelationRequestTerm>(2);
    public Wording CONW;
    public int Frf;
    public int Symmetric;
    public int Equivalence;
}

/// <summary>Upstream's <c>by_function_bp_data</c>.</summary>
public sealed class ByFunctionBpData : Allocated
{
    public Wording ConditionDefnText;
    public InterName? BpByRoutineIname;
}

/// <summary>Upstream's <c>equivalence_bp_data</c>.</summary>
public sealed class EquivalenceBpData : Allocated
{
    public int[]? EquivalencePartition;
}

public sealed partial class AssertionsModule
{
    public const int FrfRbit = 1; // FRF_RBIT
    public const int OneRbit = 2; // ONE_RBIT
    public const int VarRbit = 4; // VAR_RBIT
    public const int AnotherRbit = 8; // ANOTHER_RBIT
    public const int EachotherRbit = 16; // EACHOTHER_RBIT
    public const int GroupsRbit = 32; // GROUPS_RBIT
    public const int WhenRbit = 64; // WHEN_RBIT
    public const int CalledRbit = 128; // CALLED_RBIT
}

public sealed partial class AssertionsNonterminals
{
    private int NewRelationSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_relation_sentence_subject_NTMC");

    private int NewRelationSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_relation_sentence_object_NTMC");

    private int RelatesSentenceLeftObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relates_sentence_left_object_NTMC");

    private int RelatesSentenceRightObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relates_sentence_right_object_NTMC");

    private int RelationTermRightNamedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relation_term_right_named_NTMC");

    private int RelationTermRightC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relation_term_right_NTMC");

    private int RelationTermBasicC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relation_term_basic_NTMC");

    private int RelationStorageConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relation_storage_construction_NTMC");

    private int RelationNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relation_name_formal_NTMC");
}

public static partial class RelationRequests
{
    public static int NewRelationSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("RelationRequests__new_relation_SMF");

    public static Kind? ParseTerm(CompilerModule cm, Wording W, string? side) =>
        throw Seam.NotPorted("RelationRequests__parse_term");

    public static void New(CompilerModule cm, BinaryPredicate? bp, RelationRequest? RR) =>
        throw Seam.NotPorted("RelationRequests__new");

    public static int CheckFiniteRange(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RelationRequests__check_finite_range");

    public static void RegisterName(CompilerModule cm, BinaryPredicate? bp, WordAssemblage sourceName) =>
        throw Seam.NotPorted("RelationRequests__register_name");
}
