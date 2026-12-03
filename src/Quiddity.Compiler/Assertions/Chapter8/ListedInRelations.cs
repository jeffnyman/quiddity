// Ported from Inform 7, assertions module: Chapter 8/Listed-In Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public BpFamily? ListedInBpFamily; // listed_in_bp_family
}

public static partial class TablesRelations
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Tables__Relations__start");

    public static BinaryPredicate? MakeListedInPredicate(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("Tables__Relations__make_listed_in_predicate");

    public static void SupplyKindForListedInTc(CompilerModule cm, BinaryPredicate? bp, Kind? K) =>
        throw Seam.NotPorted("Tables__Relations__supply_kind_for_listed_in_tc");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("Tables__Relations__typecheck");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("Tables__Relations__assert");

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("Tables__Relations__schema");

    public static int DescribeForProblems(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("Tables__Relations__describe_for_problems");
}
