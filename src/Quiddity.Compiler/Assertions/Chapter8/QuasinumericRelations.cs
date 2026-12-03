// Ported from Inform 7, assertions module: Chapter 8/Quasinumeric Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public BinaryPredicate? RNumericallyGreaterThan; // R_numerically_greater_than
    public BinaryPredicate? RNumericallyLessThan; // R_numerically_less_than
    public BinaryPredicate? RNumericallyGreaterThanOrEqualTo; // R_numerically_greater_than_or_equal_to
    public BinaryPredicate? RNumericallyLessThanOrEqualTo; // R_numerically_less_than_or_equal_to
    public BpFamily? QuasinumericBpFamily; // quasinumeric_bp_family
}

public static partial class CalculusQuasinumericRelations
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Calculus__QuasinumericRelations__start");

    public static void Stock(CompilerModule cm, BpFamily? self, int n) =>
        throw Seam.NotPorted("Calculus__QuasinumericRelations__stock");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("Calculus__QuasinumericRelations__typecheck");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("Calculus__QuasinumericRelations__assert");

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("Calculus__QuasinumericRelations__schema");

    public static int DescribeForProblems(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("Calculus__QuasinumericRelations__describe_for_problems");

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("Calculus__QuasinumericRelations__describe_for_index");
}
