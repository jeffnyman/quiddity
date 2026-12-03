// Ported from Inform 7, assertions module: Chapter 3/Define by Table Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int DefinedBySentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("defined_by_sentence_object_NTMC");

    private int DefinedBySentenceObjectInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("defined_by_sentence_object_inner_NTMC");

    private int DefinedBySentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("defined_by_sentence_subject_NTMC");

    private int UnfortunateTableColumnPropertyC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unfortunate_table_column_property_NTMC");
}

public static partial class DefineByTable
{
    public static int DefinedBySMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("DefineByTable__defined_by_SMF");

    public static void KindDefinedByTable(CompilerModule cm, ParseNode? V) =>
        throw Seam.NotPorted("DefineByTable__kind_defined_by_table");
}
