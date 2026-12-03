// Ported from Inform 7, assertions module: Chapter 3/Pluralisation Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int PluralSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("plural_sentence_subject_NTMC");
}

public static partial class Plurals
{
    public static int PluralSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Plurals__plural_SMF");
}
