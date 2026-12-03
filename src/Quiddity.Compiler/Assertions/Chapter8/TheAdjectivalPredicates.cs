// Ported from Inform 7, assertions module: Chapter 8/The Adjectival Predicates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public UpFamily? AdjectivalUpFamily; // adjectival_up_family
}

public static partial class AdjectivalPredicates
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("AdjectivalPredicates__start");

    public static UnaryPredicate? NewUp(CompilerModule cm, Adjective? adj, int pos) =>
        throw Seam.NotPorted("AdjectivalPredicates__new_up");

    public static PcalcProp? NewAtom(CompilerModule cm, Adjective? adj, int negated, PcalcTerm t) =>
        throw Seam.NotPorted("AdjectivalPredicates__new_atom");

    public static PcalcProp? NewAtomOnX(CompilerModule cm, Adjective? adj, int negated) =>
        throw Seam.NotPorted("AdjectivalPredicates__new_atom_on_x");

    public static void Log(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        throw Seam.NotPorted("AdjectivalPredicates__log");

    public static void InferKind(CompilerModule cm, UpFamily? self, UnaryPredicate? up, ref Kind? K) =>
        throw Seam.NotPorted("AdjectivalPredicates__infer_kind");

    public static int Typecheck(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("AdjectivalPredicates__typecheck");

    public static void Assert(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? pl) =>
        throw Seam.NotPorted("AdjectivalPredicates__assert");

    public static int Testable(CompilerModule cm, UpFamily? self, UnaryPredicate? up) =>
        throw Seam.NotPorted("AdjectivalPredicates__testable");

    public static int Test(CompilerModule cm, UpFamily? self, UnaryPredicate? up, InferenceSubject? about) =>
        throw Seam.NotPorted("AdjectivalPredicates__test");

    public static void GetSchema(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K) =>
        throw Seam.NotPorted("AdjectivalPredicates__get_schema");

    public static Adjective? ToAdjective(CompilerModule cm, UnaryPredicate? up) =>
        throw Seam.NotPorted("AdjectivalPredicates__to_adjective");

    public static int Parity(CompilerModule cm, UnaryPredicate? up) =>
        throw Seam.NotPorted("AdjectivalPredicates__parity");

    public static void FlipParity(CompilerModule cm, UnaryPredicate? up) =>
        throw Seam.NotPorted("AdjectivalPredicates__flip_parity");
}
