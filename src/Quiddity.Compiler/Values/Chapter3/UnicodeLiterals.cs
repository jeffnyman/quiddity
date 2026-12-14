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
/// <remarks>Upstream allocates these, but nothing loops over them.</remarks>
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

    public UnicodePoint[]? UnicodePoints; // unicode_points
    public int UnicodePointsExtent; // unicode_points_extent
    public int MaxKnownUnicodePoint; // max_known_unicode_point
    public Dict? UnicodeDataLookup; // UnicodeData_lookup
}

public sealed partial class ValuesNonterminals
{
    private int SUnicodeCharacterC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Rvalues.FromUnicode(cm, UnicodeLiterals.Max(cm, r[1]), w); break;
            case 1: xp = Rvalues.FromUnicode(cm, r[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnicodeCharacterNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var N = Str.New();
        cm.Foundation.WriteTo(N, "%W", w);
        for (var i = 0; i < Str.Len(N); i++)
            Str.PutAt(N, i, Characters.ToUpper(Str.GetAt(N, i)));
        var U = UnicodeLiterals.Parse(cm, N);
        if (U >= 0)
        {
            if (TargetVMs.Is16Bit(Task.Vm(cm)) && U >= 0x10000)
            {
                UnicodeLiterals.IssueOutOfRange(cm);
                U = 65;
            }
            x = UnicodeLiterals.Max(cm, U);
            return 1;
        }
        return 0;
    }
}

public static partial class UnicodeLiterals
{
    private const string SourceFile = "inform7/values-module/Chapter 3/Unicode Literals.w";

    public static int Max(CompilerModule cm, int cc)
    {
        if (cc < 0)
        {
            IssueOutOfRange(cm);
            return 65;
        }
        return cc;
    }

    internal static void IssueOutOfRange(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), new Sigil("PM_UnicodeOutOfRange", SourceFile, 52),
            "this character value is beyond the range which the current story " +
            "could handle",
            "which is from 0 to (hexadecimal) FFFF for stories compiled to the " +
            "Z-machine, and otherwise 0 to 1FFFF.");

    public static UnicodePoint? NewCodePoint(CompilerModule cm, int C) => new()
    {
        CodePoint = C,
        Name = null,
        Category = ValuesModule.CnUnicodeCat,
        Tolower = -1,
        Toupper = -1,
        Totitle = -1,
    };

    public static UnicodePoint? CodePoint(CompilerModule cm, int U)
    {
        var vm = cm.Values;
        if (U < 0 || U >= ValuesModule.MaxUnicodeCodePoint) InternalErrorException.Raise("Unicode point out of range", "inform7/values-module/Chapter 3/Unicode Literals.w", 124);
        EnsureData(cm);
        if (U >= vm.UnicodePointsExtent)
        {
            var newExtent = vm.UnicodePointsExtent;
            if (newExtent == 0) newExtent = 1;
            while (newExtent <= U) newExtent = 2 * newExtent;
            var newUnicodePoints = new UnicodePoint[newExtent];
            for (var i = 0; i < vm.UnicodePointsExtent; i++)
                newUnicodePoints[i] = vm.UnicodePoints![i];
            for (var i = vm.UnicodePointsExtent; i < newExtent; i++)
                newUnicodePoints[i] = NewCodePoint(cm, i)!;
            vm.UnicodePoints = newUnicodePoints;
            vm.UnicodePointsExtent = newExtent;
        }
        if (U > vm.MaxKnownUnicodePoint) vm.MaxKnownUnicodePoint = U;
        return vm.UnicodePoints![U];
    }

    public static void EnsureData(CompilerModule cm)
    {
        if (cm.Values.UnicodeDataLookup is null)
        {
            cm.Values.UnicodeDataLookup = Dictionaries.New(65536, false);
            var F = cm.Html.InstalledFiles.Filename(InstalledFiles.UnicodeDataIres);
            TextFiles.Read<object?>(cm.Foundation, F, false, "can't open UnicodeData file", true,
                (text, tfp, state) => ReadLine(cm, text, tfp, state), null, null);
        }
    }

    private static readonly string[] CategoryNames =
    [
        "Cc", "Cf", "Cn", "Co", "Cs", "Ll", "Lm", "Lo", "Lt", "Lu", "Mc", "Me", "Mn", "Nd", "Nl",
        "No", "Pc", "Pd", "Pe", "Pf", "Pi", "Po", "Ps", "Sc", "Sk", "Sm", "So", "Zl", "Zp", "Zs",
    ];

    public static void ReadLine(CompilerModule cm, TextStream? text, TextFilePosition? tfp, object? vm)
    {
        Str.TrimWhiteSpace(text);
        var c0 = Str.GetFirstChar(text);
        if (c0 == 0) return;
        var name = Str.New();
        var category = Str.New();
        var U = new int[16];
        var fieldNumber = 0;
        // Parse the fields
        for (var i = 0; i < Str.Len(text); i++)
        {
            var c = Str.GetAt(text, i);
            if (c == ';') fieldNumber++;
            else switch (fieldNumber)
                {
                    case ValuesModule.CodeValueUnicodeDataField:
                    case ValuesModule.UcMappingUnicodeDataField:
                    case ValuesModule.LcMappingUnicodeDataField:
                    case ValuesModule.TcMappingUnicodeDataField:
                        {
                            var H = -1;
                            if (c >= '0' && c <= '9') H = (int)(c - '0');
                            if (c >= 'A' && c <= 'F') H = (int)(c - 'A' + 10);
                            if (H >= 0) U[fieldNumber] = unchecked(U[fieldNumber] * 16 + H);
                            break;
                        }
                    case ValuesModule.NameUnicodeDataField:
                        Streams.PutC(c, name);
                        break;
                    case ValuesModule.GeneralCategoryUnicodeDataField:
                        Streams.PutC(c, category);
                        break;
                }
        }
        if (fieldNumber > 1 && U[ValuesModule.CodeValueUnicodeDataField] < ValuesModule.MaxUnicodeCodePoint)
        {
            var cat = ValuesModule.CnUnicodeCat;
            // Determine the category code
            var found = false;
            for (var k = 0; k < CategoryNames.Length; k++)
                if (Str.EqWideString(category, CategoryNames[k]))
                {
                    cat = ValuesModule.CcUnicodeCat + k;
                    found = true;
                    break;
                }
            if (!found) cm.Foundation.Log("Unknown category '%S'\n", category);
            var up = CodePoint(cm, U[ValuesModule.CodeValueUnicodeDataField])!;
            // Initialise the unicode point structure
            up.Name = name;
            up.Category = cat;
            up.Tolower = U[ValuesModule.LcMappingUnicodeDataField];
            up.Toupper = U[ValuesModule.UcMappingUnicodeDataField];
            up.Totitle = U[ValuesModule.TcMappingUnicodeDataField];
            // Add to the dictionary of character names
            TextStream? index = null;
            if (cat == ValuesModule.CcUnicodeCat)
            {
                if (U[ValuesModule.CodeValueUnicodeDataField] == 9) index = Str.Literal("TAB");
                if (U[ValuesModule.CodeValueUnicodeDataField] == 10) index = Str.Literal("NEWLINE");
            }
            else
            {
                index = name;
            }
            if (index is not null)
            {
                // As upstream does, the entry is made under the name, not the index.
                Dictionaries.Create(cm.Values.UnicodeDataLookup, name);
                var ulv = new UnicodeLookupValue { CodePoint = U[ValuesModule.CodeValueUnicodeDataField] };
                Dictionaries.WriteValue(cm.Values.UnicodeDataLookup, name, ulv);
            }
        }
    }

    public static int Parse(CompilerModule cm, TextStream? N)
    {
        if (Str.GetAt(N, 0) == 'U' && Str.GetAt(N, 1) == '+')
        {
            var pos = 2;
            var t = 0;
            while (Str.GetAt(N, pos) != 0)
            {
                if (pos > 7) return -1;
                uint c = Str.GetAt(N, pos), d;
                if (c >= '0' && c <= '9') d = c - '0';
                else if (c >= 'a' && c <= 'f') d = c - 'a' + 10;
                else if (c >= 'A' && c <= 'F') d = c - 'A' + 10;
                else return -1;
                if (d >= 16) return -1;
                t = unchecked(t * 16 + (int)d);
                pos++;
            }
            return t;
        }
        else if (Str.Len(N) == 3 && Str.GetAt(N, 0) == '"' && Str.GetAt(N, 2) == '"')
        {
            return (int)Str.GetAt(N, 1);
        }
        else
        {
            EnsureData(cm);
            if (Dictionaries.Find(cm.Values.UnicodeDataLookup, N) is not null)
            {
                var ulv = (UnicodeLookupValue)Dictionaries.ReadValue(cm.Values.UnicodeDataLookup, N)!;
                return ulv.CodePoint;
            }
        }
        return -1;
    }

    public static int Tolower(CompilerModule cm, int C)
    {
        var up = CodePoint(cm, C)!;
        var D = up.Tolower;
        if (D >= 0) return D;
        return C;
    }

    public static int Toupper(CompilerModule cm, int C)
    {
        var up = CodePoint(cm, C)!;
        var D = up.Toupper;
        if (D >= 0) return D;
        return C;
    }

    public static int Totitle(CompilerModule cm, int C)
    {
        var up = CodePoint(cm, C)!;
        var D = up.Totitle;
        if (D >= 0) return D;
        return C;
    }

    public static int Category(CompilerModule cm, int C)
    {
        var up = CodePoint(cm, C)!;
        return up.Category;
    }
}
