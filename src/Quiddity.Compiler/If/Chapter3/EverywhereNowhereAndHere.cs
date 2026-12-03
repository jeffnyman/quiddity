// Ported from Inform 7, if module: Chapter 3/Everywhere, Nowhere and Here.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public UpFamily? EverywhereUpFamily; // everywhere_up_family
    public UpFamily? NowhereUpFamily; // nowhere_up_family
    public UpFamily? HereUpFamily; // here_up_family
    public UnaryPredicate? EverywhereUp; // everywhere_up
    public UnaryPredicate? NowhereUp; // nowhere_up
    public UnaryPredicate? HereUp; // here_up
}

public static partial class WherePredicates
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("WherePredicates__start");

    public static PcalcProp? EverywhereUp(CompilerModule cm, PcalcTerm t) =>
        throw Seam.NotPorted("WherePredicates__everywhere_up");

    public static PcalcProp? NowhereUp(CompilerModule cm, PcalcTerm t) =>
        throw Seam.NotPorted("WherePredicates__nowhere_up");

    public static PcalcProp? HereUp(CompilerModule cm, PcalcTerm t) =>
        throw Seam.NotPorted("WherePredicates__here_up");

    public static void StockEverywhere(CompilerModule cm, UpFamily? self, int n) =>
        throw Seam.NotPorted("WherePredicates__stock_everywhere");

    public static void StockNowhere(CompilerModule cm, UpFamily? self, int n) =>
        throw Seam.NotPorted("WherePredicates__stock_nowhere");

    public static void StockHere(CompilerModule cm, UpFamily? self, int n) =>
        throw Seam.NotPorted("WherePredicates__stock_here");

    public static int TypecheckEverywhere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("WherePredicates__typecheck_everywhere");

    public static int TypecheckNowhere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("WherePredicates__typecheck_nowhere");

    public static int TypecheckHere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        throw Seam.NotPorted("WherePredicates__typecheck_here");

    public static void AssertEverywhere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? prop) =>
        throw Seam.NotPorted("WherePredicates__assert_everywhere");

    public static void AssertNowhere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? prop) =>
        throw Seam.NotPorted("WherePredicates__assert_nowhere");

    public static void AssertHere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? prop) =>
        throw Seam.NotPorted("WherePredicates__assert_here");

    public static void LogEverywhere(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        throw Seam.NotPorted("WherePredicates__log_everywhere");

    public static void LogNowhere(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        throw Seam.NotPorted("WherePredicates__log_nowhere");

    public static void LogHere(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        throw Seam.NotPorted("WherePredicates__log_here");
}
