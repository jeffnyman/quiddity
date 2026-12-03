// Ported from Inform 7, assertions module: Chapter 2/Property Sentences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int ProhibitedPropertyOwnersC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("prohibited_property_owners_NTMC");

    private int ActionNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_name_formal_NTMC");

    private int ActivityNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_name_formal_NTMC");

    private int RulebookNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_name_formal_NTMC");

    private int HasPropertiesCalledSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("has_properties_called_sentence_object_NTMC");

    private int HasPropertyNameTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("has_property_name_tail_NTMC");

    private int HasPropertyNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("has_property_name_NTMC");
}

public static partial class PropertySentences
{
    public static void LookForPropertyCreation(CompilerModule cm, ParseNode? pn) =>
        throw Seam.NotPorted("PropertySentences__look_for_property_creation");
}
