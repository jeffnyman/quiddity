// Ported from Inform 7, assertions module: Chapter 4/Assertions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>matrix_entry</c>.</summary>
public sealed class MatrixEntry
{
    public uint RowNodeType;
    public int[] Cases = new int[12];
}

public sealed partial class AssertionsModule
{
    public const int AssertionMatrixDim = 12; // ASSERTION_MATRIX_DIM

    public MatrixEntry[] AssertionMatrix = CArrays.New<MatrixEntry>(12); // assertion_matrix
}

public sealed partial class AssertionsNonterminals
{
    private int SomethingLooseDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("something_loose_diagnosis_NTMC");
}

public static partial class AssertionsAssertions
{
    public static void MakeExistential(CompilerModule cm, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__make_existential");

    public static void MakeAppearance(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Assertions__make_appearance");

    public static int WhichAssertionCase(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__which_assertion_case");

    public static int AllowNodeType(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Assertions__allow_node_type");

    public static void MakeCoupling(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__make_coupling");

    public static void MakeAssertionRecursiveInner(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__make_assertion_recursive_inner");

    public static void IssueValueEquationProblem(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__issue_value_equation_problem");

    public static void InstantiateRelatedCommonNouns(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Assertions__instantiate_related_common_nouns");

    public static void InstantiateRelatedCommonNounsR(CompilerModule cm, ParseNode? from, ParseNode? at) =>
        throw Seam.NotPorted("Assertions__instantiate_related_common_nouns_r");

    public static int IsAdjlist(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Assertions__is_adjlist");
}
