// Ported from Inform 7, assertions module: Chapter 8/The Equality Relation Revisited.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public static partial class EqualityDetails
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("EqualityDetails__start");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("EqualityDetails__typecheck");

    public static int BothTermsOfSameConstruction(CompilerModule cm, Kind? k0, Kind? k1, KindConstructor? cons) =>
        throw Seam.NotPorted("EqualityDetails__both_terms_of_same_construction");

    public static int TypecheckEmpty(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("EqualityDetails__typecheck_empty");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("EqualityDetails__assert");

    public static int AssertEmpty(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("EqualityDetails__assert_empty");

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("EqualityDetails__schema");

    public static int SchemaEmpty(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("EqualityDetails__schema_empty");
}
