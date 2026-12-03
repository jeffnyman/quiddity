// Ported from Inform 7, values module: Chapter 3/Unicode Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>unicode_point</c>.</summary>
public sealed class UnicodePoint
{
    public int CodePoint;
    public TextStream? Name;
    public int Category;
    public int Tolower;
    public int Toupper;
    public int Totitle;
}

/// <summary>Upstream's <c>unicode_lookup_value</c>.</summary>
public sealed class UnicodeLookupValue
{
    public int CodePoint;
}

public sealed partial class ValuesModule
{
    public const int MaxUnicodeCodePoint = 131072; // MAX_UNICODE_CODE_POINT
    public const int CcUnicodeCat = 1; // Cc_UNICODE_CAT
    public const int CfUnicodeCat = 2; // Cf_UNICODE_CAT
    public const int CnUnicodeCat = 3; // Cn_UNICODE_CAT
    public const int CoUnicodeCat = 4; // Co_UNICODE_CAT
    public const int CsUnicodeCat = 5; // Cs_UNICODE_CAT
    public const int LlUnicodeCat = 6; // Ll_UNICODE_CAT
    public const int LmUnicodeCat = 7; // Lm_UNICODE_CAT
    public const int LoUnicodeCat = 8; // Lo_UNICODE_CAT
    public const int LtUnicodeCat = 9; // Lt_UNICODE_CAT
    public const int LuUnicodeCat = 10; // Lu_UNICODE_CAT
    public const int McUnicodeCat = 11; // Mc_UNICODE_CAT
    public const int MeUnicodeCat = 12; // Me_UNICODE_CAT
    public const int MnUnicodeCat = 13; // Mn_UNICODE_CAT
    public const int NdUnicodeCat = 14; // Nd_UNICODE_CAT
    public const int NlUnicodeCat = 15; // Nl_UNICODE_CAT
    public const int NoUnicodeCat = 16; // No_UNICODE_CAT
    public const int PcUnicodeCat = 17; // Pc_UNICODE_CAT
    public const int PdUnicodeCat = 18; // Pd_UNICODE_CAT
    public const int PeUnicodeCat = 19; // Pe_UNICODE_CAT
    public const int PfUnicodeCat = 20; // Pf_UNICODE_CAT
    public const int PiUnicodeCat = 21; // Pi_UNICODE_CAT
    public const int PoUnicodeCat = 22; // Po_UNICODE_CAT
    public const int PsUnicodeCat = 23; // Ps_UNICODE_CAT
    public const int ScUnicodeCat = 24; // Sc_UNICODE_CAT
    public const int SkUnicodeCat = 25; // Sk_UNICODE_CAT
    public const int SmUnicodeCat = 26; // Sm_UNICODE_CAT
    public const int SoUnicodeCat = 27; // So_UNICODE_CAT
    public const int ZlUnicodeCat = 28; // Zl_UNICODE_CAT
    public const int ZpUnicodeCat = 29; // Zp_UNICODE_CAT
    public const int ZsUnicodeCat = 30; // Zs_UNICODE_CAT
    public const int CodeValueUnicodeDataField = 0; // CODE_VALUE_UNICODE_DATA_FIELD
    public const int NameUnicodeDataField = 1; // NAME_UNICODE_DATA_FIELD
    public const int GeneralCategoryUnicodeDataField = 2; // GENERAL_CATEGORY_UNICODE_DATA_FIELD
    public const int CombiningClassesUnicodeDataField = 3; // COMBINING_CLASSES_UNICODE_DATA_FIELD
    public const int BidirectionalCategoryUnicodeDataField = 4; // BIDIRECTIONAL_CATEGORY_UNICODE_DATA_FIELD
    public const int DecompositionMappingUnicodeDataField = 5; // DECOMPOSITION_MAPPING_UNICODE_DATA_FIELD
    public const int DecimalDigitValueUnicodeDataField = 6; // DECIMAL_DIGIT_VALUE_UNICODE_DATA_FIELD
    public const int DigitValueUnicodeDataField = 7; // DIGIT_VALUE_UNICODE_DATA_FIELD
    public const int NumericValueUnicodeDataField = 8; // NUMERIC_VALUE_UNICODE_DATA_FIELD
    public const int MirroredUnicodeDataField = 9; // MIRRORED_UNICODE_DATA_FIELD
    public const int OldNameUnicodeDataField = 10; // OLD_NAME_UNICODE_DATA_FIELD
    public const int Iso10646CommentUnicodeDataField = 11; // ISO_10646_COMMENT_UNICODE_DATA_FIELD
    public const int UcMappingUnicodeDataField = 12; // UC_MAPPING_UNICODE_DATA_FIELD
    public const int LcMappingUnicodeDataField = 13; // LC_MAPPING_UNICODE_DATA_FIELD
    public const int TcMappingUnicodeDataField = 14; // TC_MAPPING_UNICODE_DATA_FIELD
    public const int NoDefinedCatValues = 30; // NO_DEFINED_CAT_VALUES

    public UnicodePoint? UnicodePoints; // unicode_points
    public int UnicodePointsExtent; // unicode_points_extent
    public int MaxKnownUnicodePoint; // max_known_unicode_point
    public Dict? UnicodeDataLookup; // UnicodeData_lookup
}

public sealed partial class ValuesNonterminals
{
    private int SUnicodeCharacterC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_unicode_character_NTMC");

    private int UnicodeCharacterNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("unicode_character_name_NTMR");
}

public static partial class UnicodeLiterals
{
    public static int Max(CompilerModule cm, int cc) =>
        throw Seam.NotPorted("UnicodeLiterals__max");

    public static UnicodePoint? NewCodePoint(CompilerModule cm, int C) =>
        throw Seam.NotPorted("UnicodeLiterals__new_code_point");

    public static UnicodePoint? CodePoint(CompilerModule cm, int U) =>
        throw Seam.NotPorted("UnicodeLiterals__code_point");

    public static void EnsureData(CompilerModule cm) =>
        throw Seam.NotPorted("UnicodeLiterals__ensure_data");

    public static void ReadLine(CompilerModule cm, TextStream? text, TextFilePosition? tfp, object? vm) =>
        throw Seam.NotPorted("UnicodeLiterals__read_line");

    public static int Parse(CompilerModule cm, TextStream? N) =>
        throw Seam.NotPorted("UnicodeLiterals__parse");

    public static int Tolower(CompilerModule cm, int C) =>
        throw Seam.NotPorted("UnicodeLiterals__tolower");

    public static int Toupper(CompilerModule cm, int C) =>
        throw Seam.NotPorted("UnicodeLiterals__toupper");

    public static int Totitle(CompilerModule cm, int C) =>
        throw Seam.NotPorted("UnicodeLiterals__totitle");

    public static int Category(CompilerModule cm, int C) =>
        throw Seam.NotPorted("UnicodeLiterals__category");
}
