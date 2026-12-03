// Ported from Inform 7, if module: Chapter 4/Parse Clauses.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public int ApTestRegisterInitialised; // ap_test_register_initialised
    public ActionPattern?[] ApTestRegister = new ActionPattern?[5]; // ap_test_register
}

public sealed partial class IFNonterminals
{
    private int ActionOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_operand_NTMC");

    private int UnderstandingActionIrregularOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understanding_action_irregular_operand_NTMC");

    private int PerformApTestC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("perform_ap_test_NTMC");

    private int TestApC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("test_ap_NTMC");

    private int TestRegisterC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("test_register_NTMC");
}

public static partial class ParseClauses
{
    public static ActionPattern? ApSeven(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("ParseClauses__ap_seven");

    public static void PerformPatternInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("ParseClauses__perform_pattern_internal_test");

    public static ActionPattern? ReadReg(CompilerModule cm, int r) =>
        throw Seam.NotPorted("ParseClauses__read_reg");

    public static ActionPattern? SetReg(CompilerModule cm, int r, ActionPattern? ap) =>
        throw Seam.NotPorted("ParseClauses__set_reg");
}
