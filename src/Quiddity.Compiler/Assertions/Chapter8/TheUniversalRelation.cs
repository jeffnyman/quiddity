// Ported from Inform 7, assertions module: Chapter 8/The Universal Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public BinaryPredicate? RUniversal; // R_universal
    public BinaryPredicate? RMeaning; // R_meaning
    public BpFamily? UniversalBpFamily; // universal_bp_family
}

public static partial class RelationsUniversal
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Relations__Universal__start");

    public static void Stock(CompilerModule cm, BpFamily? self, int n) =>
        throw Seam.NotPorted("Relations__Universal__stock");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("Relations__Universal__typecheck");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("Relations__Universal__assert");

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("Relations__Universal__schema");

    public static int DescribeForProblems(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("Relations__Universal__describe_for_problems");
}
