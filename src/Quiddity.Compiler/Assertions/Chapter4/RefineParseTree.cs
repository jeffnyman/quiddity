// Ported from Inform 7, assertions module: Chapter 4/Refine Parse Tree.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int ForbidCreation = 0; // FORBID_CREATION
    public const int AllowCreation = 1; // ALLOW_CREATION
    public const int MandateCreation = 2; // MANDATE_CREATION

    public int ForbidNowhere; // forbid_nowhere
}

public sealed partial class AssertionsNonterminals
{
    private int AssertionNpAsValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("assertion_np_as_value_NTMC");
}

public static partial class Refiner
{
    public static void GiveSubjectToNoun(CompilerModule cm, ParseNode? p, InferenceSubject? infs) =>
        throw Seam.NotPorted("Refiner__give_subject_to_noun");

    public static void GiveSpecToNoun(CompilerModule cm, ParseNode? p, ParseNode? eval) =>
        throw Seam.NotPorted("Refiner__give_spec_to_noun");

    public static void ApplyDescription(CompilerModule cm, ParseNode? p, ParseNode? desc) =>
        throw Seam.NotPorted("Refiner__apply_description");

    public static void CopyNounDetails(CompilerModule cm, ParseNode? pTo, ParseNode? pFrom) =>
        throw Seam.NotPorted("Refiner__copy_noun_details");

    public static int TurnPlayerToYourself(CompilerModule cm, ParseNode? pn) =>
        throw Seam.NotPorted("Refiner__turn_player_to_yourself");

    public static void PnMakeAdjective(CompilerModule cm, ParseNode? p, UnaryPredicate? ale, ParseNode? spec) =>
        throw Seam.NotPorted("Refiner__pn_make_adjective");

    public static int NominaliseAdjective(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Refiner__nominalise_adjective");

    public static void RefineFromSimpleDescription(CompilerModule cm, ParseNode? p, ParseNode? desc) =>
        throw Seam.NotPorted("Refiner__refine_from_simple_description");

    public static int RefineCoupling(CompilerModule cm, ParseNode? px, ParseNode? py, int logging) =>
        throw Seam.NotPorted("Refiner__refine_coupling");

    public static void Refine(CompilerModule cm, ParseNode? p, int creationRule) =>
        throw Seam.NotPorted("Refiner__refine");

    public static void RefineParseTreeInner(CompilerModule cm, ParseNode? p, int creationRule) =>
        throw Seam.NotPorted("Refiner__refine_parse_tree_inner");

    public static void PerformAndSurgery(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Refiner__perform_and_surgery");

    public static void PerformWithSurgery(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Refiner__perform_with_surgery");

    public static void UnWith(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Refiner__un_with");
}
