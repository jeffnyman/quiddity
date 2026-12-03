// Ported from Inform 7, assertions module: Chapter 3/New Literal Pattern Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>lp_specification</c>.</summary>
public sealed class LpSpecification
{
    public Wording NotationWording;
    public Kind? KindSpecified;
    public int ScaledDir;
    public int ScaleFactor;
    public double ScaleFactorAsDouble;
    public ParseNode? EquivalentValue;
    public double EquivalentValueAsDouble;
    public ParseNode? OffsetValue;
    public double OffsetValueAsDouble;
    public int NumberBase;
    public int UsesRealArithmetic;
    public int NotationOptions;
    public LiteralPatternName? NotationGroups;
    public ParseNode? PartNpList;
}

public sealed partial class AssertionsModule
{
    public const int SingularLpn = 1; // SINGULAR_LPN
    public const int PluralLpn = 2; // PLURAL_LPN
    public const int AbandonLpn = 4; // ABANDON_LPN
    public const int PartsLpc = 1; // PARTS_LPC
    public const int ScalingLpc = 2; // SCALING_LPC
    public const int OffsetLpc = 3; // OFFSET_LPC
    public const int EquivalentLpc = 4; // EQUIVALENT_LPC
    public const int OptionalLso = 1; // OPTIONAL_LSO
    public const int PreambleOptionalLso = 2; // PREAMBLE_OPTIONAL_LSO
    public const int WithLeadingZerosLso = 4; // WITH_LEADING_ZEROS_LSO
    public const int WithoutLeadingZerosLso = 8; // WITHOUT_LEADING_ZEROS_LSO
    public const int MaximumLso = 16; // MAXIMUM_LSO
    public const int MinimumLso = 32; // MINIMUM_LSO
    public const int DigitsTextLso = 64; // DIGITS_TEXT_LSO
    public const int ValuesTextLso = 128; // VALUES_TEXT_LSO
    public const int KindLso = 256; // KIND_LSO
    public const int BaseLso = 512; // BASE_LSO
    public const int BaseMaskLso = 65024; // BASE_MASK_LSO
    public const int MinDigitsLso = 65536; // MIN_DIGITS_LSO
    public const int MinDigitsMaskLso = 8323072; // MIN_DIGITS_MASK_LSO
    public const int MaxDigitsLso = 16777216; // MAX_DIGITS_LSO
    public const int MaxDigitsMaskLso = 2130706432; // MAX_DIGITS_MASK_LSO

    public LpSpecification Glps = new(); // glps
}

public sealed partial class AssertionsNonterminals
{
    private int SpecifiesSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("specifies_sentence_subject_NTMC");

    private int LpGroupListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_group_list_NTMC");

    private int LpGroupTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_group_tail_NTMC");

    private int LpGroupC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_group_NTMC");

    private int SpecifiesSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("specifies_sentence_object_NTMC");

    private int KindSpecifiedWithBaseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("kind_specified_with_base_NTMC");

    private int NumberBaseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("number_base_NTMC");

    private int LpSpecificationTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_specification_tail_NTMC");

    private int ScalingInstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("scaling_instruction_NTMC");

    private int ScalingAmountC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("scaling_amount_NTMC");

    private int LpPartListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_part_list_NTMC");

    private int LpPartC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_part_NTMC");

    private int LpPartOptionListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_part_option_list_NTMC");

    private int LpPartOptionTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_part_option_tail_NTMC");

    private int LpPartOptionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("lp_part_option_NTMC");
}

public static partial class LPRequests
{
    public static int SpecifiesSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("LPRequests__specifies_SMF");

    public static void Initialise(CompilerModule cm, LpSpecification? lps) =>
        throw Seam.NotPorted("LPRequests__initialise");

    public static LiteralPattern? NewList(CompilerModule cm, ParseNode? p, ParseNode? q, LiteralPattern? m) =>
        throw Seam.NotPorted("LPRequests__new_list");

    public static LiteralPatternName? Compose(CompilerModule cm, LiteralPatternName? A, LiteralPatternName? B) =>
        throw Seam.NotPorted("LPRequests__compose");

    public static ParseNode? Mark(CompilerModule cm, ParseNode? A, int N, Kind? K, int MI, int MA, int DT, int VT) =>
        throw Seam.NotPorted("LPRequests__mark");
}
