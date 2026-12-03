// Ported from Inform 7, assertions module: Chapter 3/New Activity Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int BareActivitySentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("bare_activity_sentence_object_NTMC");
}

public static partial class ActivityRequests
{
    public static int NewActivitySMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("ActivityRequests__new_activity_SMF");
}
