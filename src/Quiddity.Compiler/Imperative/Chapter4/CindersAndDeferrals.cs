// Ported from Inform 7, imperative module: Chapter 4/Cinders and Deferrals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public PcalcPropDeferral? CurrentPdef; // current_pdef
}

public static partial class Cinders
{
    public static int NeedsToBeCindered(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Cinders__needs_to_be_cindered");

    public static int Count(CompilerModule cm, PcalcProp? prop, PcalcPropDeferral? pdef) =>
        throw Seam.NotPorted("Cinders__count");

    public static int CountInTerm(CompilerModule cm, ref PcalcTerm pt, int N) =>
        throw Seam.NotPorted("Cinders__count_in_term");

    public static int CompileCinderedValues(CompilerModule cm, PcalcProp? prop, PcalcPropDeferral? pdef) =>
        throw Seam.NotPorted("Cinders__compile_cindered_values");

    public static int CompileCinderedValueInTerm(CompilerModule cm, ref PcalcTerm pt, int N, ref int overflowed) =>
        throw Seam.NotPorted("Cinders__compile_cindered_value_in_term");

    public static void Declare(CompilerModule cm, PcalcProp? prop, PcalcPropDeferral? pdef) =>
        throw Seam.NotPorted("Cinders__declare");

    public static int CindDeclareInTerm(CompilerModule cm, int N, ref PcalcTerm pt) =>
        throw Seam.NotPorted("Cinders__cind_declare_in_term");

    public static LocalVariable? FindCinderVar(CompilerModule cm, int v) =>
        throw Seam.NotPorted("Cinders__find_cinder_var");

    public static Kind? KindOfTerm(CompilerModule cm, PcalcTerm pt) =>
        throw Seam.NotPorted("Cinders__kind_of_term");
}
