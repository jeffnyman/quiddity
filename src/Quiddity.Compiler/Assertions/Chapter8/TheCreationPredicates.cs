// Ported from Inform 7, assertions module: Chapter 8/The Creation Predicates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public UpFamily? CallingUpFamily; // calling_up_family
    public UpFamily? IsAVarUpFamily; // is_a_var_up_family
    public UpFamily? IsAConstUpFamily; // is_a_const_up_family
    public UpFamily? IsAKindUpFamily; // is_a_kind_up_family
    public UnaryPredicate? IsAVarUp; // is_a_var_up
    public UnaryPredicate? IsAConstUp; // is_a_const_up
}

public static partial class CreationPredicates
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("CreationPredicates__start");

    public static int IsCallingUpAtom(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("CreationPredicates__is_calling_up_atom");

    public static Kind? WhatKindOfCalling(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("CreationPredicates__what_kind_of_calling");

    public static PcalcProp? CallingUp(CompilerModule cm, Wording W, PcalcTerm t, Kind? K) =>
        throw Seam.NotPorted("CreationPredicates__calling_up");

    public static Wording GetCallingName(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("CreationPredicates__get_calling_name");

    public static void StockIsAVar(CompilerModule cm, UpFamily? self, int n) =>
        throw Seam.NotPorted("CreationPredicates__stock_is_a_var");

    public static void StockIsAConst(CompilerModule cm, UpFamily? self, int n) =>
        throw Seam.NotPorted("CreationPredicates__stock_is_a_const");

    public static PcalcProp? IsAVarUp(CompilerModule cm, PcalcTerm t) =>
        throw Seam.NotPorted("CreationPredicates__is_a_var_up");

    public static PcalcProp? IsAConstUp(CompilerModule cm, PcalcTerm t) =>
        throw Seam.NotPorted("CreationPredicates__is_a_const_up");

    public static PcalcProp? IsAKindUp(CompilerModule cm, PcalcTerm t, Kind? K) =>
        throw Seam.NotPorted("CreationPredicates__is_a_kind_up");

    public static Kind? WhatKind(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("CreationPredicates__what_kind");

    public static int TypecheckCalling(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("CreationPredicates__typecheck_calling");

    public static int TypecheckIsAVar(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("CreationPredicates__typecheck_is_a_var");

    public static int TypecheckIsAConst(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("CreationPredicates__typecheck_is_a_const");

    public static int TypecheckIsAKind(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("CreationPredicates__typecheck_is_a_kind");

    public static void SchemaCalling(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K) =>
        throw Seam.NotPorted("CreationPredicates__schema_calling");

    public static void LogCalling(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        throw Seam.NotPorted("CreationPredicates__log_calling");

    public static void LogIsAVar(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        throw Seam.NotPorted("CreationPredicates__log_is_a_var");

    public static void LogIsAConst(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        throw Seam.NotPorted("CreationPredicates__log_is_a_const");

    public static void LogIsAKind(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        throw Seam.NotPorted("CreationPredicates__log_is_a_kind");

    public static int ContainsCallings(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("CreationPredicates__contains_callings");
}
