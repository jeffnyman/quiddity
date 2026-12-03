// Ported from Inform 7, values module: Chapter 3/Parsing Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesNonterminals
{
    private int SLiteralC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_literal_NTMC");

    private int ResponseLetterR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("response_letter_NTMR");

    private int SLiteralTruthStateC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_literal_truth_state_NTMC");

    private int HexadecimalNumberR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("hexadecimal_number_NTMR");

    private int OctalNumberR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("octal_number_NTMR");

    private int BinaryNumberR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("binary_number_NTMR");
}
