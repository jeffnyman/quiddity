// Ported from Inform 7, assertions module: Chapter 2/Classifying Sentences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int AllowInOptionsFileSmft = 3; // ALLOW_IN_OPTIONS_FILE_SMFT
}

public sealed partial class AssertionsNonterminals
{
    private int NoPrimaryVerbDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("no_primary_verb_diagnosis_NTMC");

    private int NoPrimaryVerbDiagnosisTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("no_primary_verb_diagnosis_tail_NTMC");

    private int AllowOfXC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("allow_of_x_NTMC");

    private int AllowOfYC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("allow_of_y_NTMC");
}

public static partial class Classifying
{
    public static int SentenceIsTextual(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Classifying__sentence_is_textual");

    public static void Sentence(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Classifying__sentence");

    public static int AllowOf(CompilerModule cm, Wording XW, Wording YW) =>
        throw Seam.NotPorted("Classifying__allow_of");

    public static void PerformRefineryInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("Classifying__perform_refinery_internal_test");
}
