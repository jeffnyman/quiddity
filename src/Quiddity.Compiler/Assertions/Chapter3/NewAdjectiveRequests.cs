// Ported from Inform 7, assertions module: Chapter 3/New Adjective Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int NewAdjectiveSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_adjective_sentence_object_NTMC");

    private int NewAdjectiveSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_adjective_sentence_object_unarticled_NTMC");

    private int AdjectiveDefinitionSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("adjective_definition_subject_NTMC");
}

public static partial class NewAdjectiveRequests
{
    public static int NewAdjectiveSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("NewAdjectiveRequests__new_adjective_SMF");
}
