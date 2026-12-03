// Ported from Inform 7, assertions module: Chapter 8/Kind Predicates Revisited.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public int SuppressC14CantChangeKind; // suppress_C14CantChangeKind
}

public static partial class KindPredicatesRevisited
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("KindPredicatesRevisited__start");

    public static int Typecheck(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("KindPredicatesRevisited__typecheck");

    public static void Assert(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? pl) =>
        throw Seam.NotPorted("KindPredicatesRevisited__assert");

    public static void GetSchema(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K) =>
        throw Seam.NotPorted("KindPredicatesRevisited__get_schema");
}
