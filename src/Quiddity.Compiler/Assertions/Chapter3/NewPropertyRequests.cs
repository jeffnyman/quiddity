// Ported from Inform 7, assertions module: Chapter 3/New Property Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int EitherSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("either_sentence_object_NTMC");

    private int ForbiddenPropertyOwnersC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("forbidden_property_owners_NTMC");

    private int CanBeSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("can_be_sentence_object_NTMC");

    private int ConditionNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("condition_name_NTMC");

    private int ConditionNameInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("condition_name_inner_NTMC");

    private int ConditionNameInnermostC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("condition_name_innermost_NTMC");
}

public static partial class NewPropertyRequests
{
    public static int EitherSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("NewPropertyRequests__either_SMF");

    public static int OptionalEitherSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("NewPropertyRequests__optional_either_SMF");

    public static void DeclarePropertyCanBe(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("NewPropertyRequests__declare_property_can_be");

    public static int ListLength(CompilerModule cm, ParseNode? P) =>
        throw Seam.NotPorted("NewPropertyRequests__list_length");
}
