// Ported from Inform 7, values module: Chapter 3/Literal Real Numbers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int Pow10Range = 8; // POW10_RANGE

    public int ENotationProblemIssued; // e_notation_problem_issued
    public int PromotingReals; // promoting_reals
}

public sealed partial class ValuesNonterminals
{
    private int SLiteralRealNumberC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_literal_real_number_NTMC");

    private int LiteralRealInDigitsR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("literal_real_in_digits_NTMR");
}

public static partial class LiteralReals
{
    public static int Ismultiplicationsign(CompilerModule cm, uint c) =>
        throw Seam.NotPorted("LiteralReals__ismultiplicationsign");

    public static int ConstructFloat(CompilerModule cm, int signbit, double intv, double fracv, int expo) =>
        throw Seam.NotPorted("LiteralReals__construct_float");

    public static double TenToThe(CompilerModule cm, int expo) =>
        throw Seam.NotPorted("LiteralReals__ten_to_the");

    public static void WrongNotation(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("LiteralReals__wrong_notation");

    public static int Promote(CompilerModule cm) =>
        throw Seam.NotPorted("LiteralReals__promote");

    public static ParseNode? PromoteNumberIfNecessary(CompilerModule cm, ParseNode? value, Kind? to) =>
        throw Seam.NotPorted("LiteralReals__promote_number_if_necessary");
}
