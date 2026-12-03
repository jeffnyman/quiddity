// Ported from Inform 7, values module: Chapter 3/Literal Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>literal_pattern_token</c>.</summary>
public sealed class LiteralPatternToken
{
    public int NewWordAt;
    public int LptType;
    public uint TokenChar;
    public int TokenWn;
}

/// <summary>Upstream's <c>literal_pattern_element</c>.</summary>
public sealed class LiteralPatternElement
{
    public int ElementIndex;
    public int ElementOffset;
    public int ElementRange;
    public int ElementMultiplier;
    public Wording ElementName;
    public Kind? CorrespondingTo;
    public int IsReal;
    public int PrintWithLeadingZeros;
    public int MinDigits;
    public int MaxDigits;
    public int NumberBase;
    public TextStream? DigitsText;
    public LiteralPatternElementValueSet? Values;
    public int ElementOptional;
    public int PreambleOptional;
}

/// <summary>Upstream's <c>literal_pattern</c>.</summary>
public sealed class LiteralPattern : Allocated
{
    public Kind? KindSpecified;
    public LiteralPattern? NextForThisKind;
    public Wording PrototypeText;
    public ParseNode? WhereSpecified;
    public int NoLpTokens;
    public LiteralPatternToken[] LpTokens = CArrays.New<LiteralPatternToken>(100);
    public int NoLpElements;
    public LiteralPatternElement[] LpElements = CArrays.New<LiteralPatternElement>(8);
    public int NumberSigned;
    public int NumberBase;
    public int PrimaryAlternative;
    public LiteralPattern? NextAlternativeLp;
    public int SingularFormOnly;
    public int PluralFormOnly;
    public ScalingTransformation Scaling;
    public int EquivalentUnit;
    public int Benchmark;
    public int LastResort;
    public int MarkedForPrinting;
    public LiteralPatternCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>literal_pattern_element_value_set</c>.</summary>
public sealed class LiteralPatternElementValueSet : Allocated
{
    public TextStream? Source;
    public int Extent;
    public LiteralPatternElementValuePair? Values;
}

/// <summary>Upstream's <c>literal_pattern_element_value_pair</c>.</summary>
public sealed class LiteralPatternElementValuePair : Allocated
{
    public int ValueEquivalent;
    public TextStream? TextEquivalent;
}

/// <summary>Upstream's <c>literal_pattern_name</c>.</summary>
public sealed class LiteralPatternName : Allocated
{
    public Wording NotationName;
    public LiteralPattern? CanUseThisLp;
    public LiteralPatternName? Next;
    public LiteralPatternName? NextWithRp;
    public int LpnCompiledAlready;
}

/// <summary>Upstream's <c>lpe_notation_pos</c>.</summary>
public sealed class LpeNotationPos
{
    public int Wn;
    public int CharPos;
}

public sealed partial class ValuesModule
{
    public const int MaxElementsPerLiteral = 8; // MAX_ELEMENTS_PER_LITERAL
    public const int MaxTokensPerLiteral = 100; // MAX_TOKENS_PER_LITERAL
    public const int WordLpt = 1; // WORD_LPT
    public const int CharacterLpt = 2; // CHARACTER_LPT
    public const int ElementLpt = 3; // ELEMENT_LPT

    public LiteralPatternElement? ParsingNewElement; // parsing_new_element
    public int PmZMachineOverflow2Issued; // PM_ZMachineOverflow2_issued
    public int WaiveLpOverflows; // waive_lp_overflows
    public int LastLpProblemAt = -1; // last_LP_problem_at
    public double LatestConstructedReal; // latest_constructed_real
}

public sealed partial class ValuesNonterminals
{
    private int LpGroupNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("lp_group_name_NTMR");

    private int SLiteralUnitNotationR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_literal_unit_notation_NTMR");
}

public static partial class LiteralPatterns
{
    public static LiteralPattern? LpNew(CompilerModule cm, Kind? K, Wording W) =>
        throw Seam.NotPorted("LiteralPatterns__lp_new");

    public static LiteralPatternToken? LptNew(CompilerModule cm, int t, int nw) =>
        throw Seam.NotPorted("LiteralPatterns__lpt_new");

    public static LiteralPatternElement? LpeNew(CompilerModule cm, int i, int r, int sgn) =>
        throw Seam.NotPorted("LiteralPatterns__lpe_new");

    public static LiteralPattern? ListAdd(CompilerModule cm, LiteralPattern? listHead, LiteralPattern? newLp, int usingIntegerScaling) =>
        throw Seam.NotPorted("LiteralPatterns__list_add");

    public static LiteralPattern? LpListAddInner(CompilerModule cm, LiteralPattern? listHead, LiteralPattern? newLp) =>
        throw Seam.NotPorted("LiteralPatterns__lp_list_add_inner");

    public static int LpPrecedes(CompilerModule cm, LiteralPattern? A, LiteralPattern? B) =>
        throw Seam.NotPorted("LiteralPatterns__lp_precedes");

    public static LiteralPattern? GetBenchmark(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("LiteralPatterns__get_benchmark");

    public static int ScaleFactor(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("LiteralPatterns__scale_factor");

    public static int FiniteExtent(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("LiteralPatterns__finite_extent");

    public static int AtOptionalBreakPoint(CompilerModule cm, LiteralPattern? lp, int ec, int tc) =>
        throw Seam.NotPorted("LiteralPatterns__at_optional_break_point");

    public static double GetLatestReal(CompilerModule cm) =>
        throw Seam.NotPorted("LiteralPatterns__get_latest_real");

    public static Kind? Match(CompilerModule cm, LiteralPattern? lp, Wording W, ref int found) =>
        throw Seam.NotPorted("LiteralPatterns__match");

    public static int SimpleDigitValue(CompilerModule cm, WideText p, int @base) =>
        throw Seam.NotPorted("LiteralPatterns__simple_digit_value");

    public static int DigitValue(CompilerModule cm, WideText p, int @base, TextStream? digits, LiteralPatternElementValueSet? set, ref int len) =>
        throw Seam.NotPorted("LiteralPatterns__digit_value");

    public static void IndexAll(CompilerModule cm, TextStream? OUT, Kind? K) =>
        throw Seam.NotPorted("LiteralPatterns__index_all");

    public static void IndexLpPossibilities(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, LiteralPattern? benchmarkLp) =>
        throw Seam.NotPorted("LiteralPatterns__index_lp_possibilities");

    public static void IndexLpPossibility(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, LiteralPattern? benchmarkLp) =>
        throw Seam.NotPorted("LiteralPatterns__index_lp_possibility");

    public static void IndexValue(CompilerModule cm, TextStream? OUT, LiteralPattern? lpList, int v) =>
        throw Seam.NotPorted("LiteralPatterns__index_value");

    public static void IndexBenchmarkValue(CompilerModule cm, TextStream? OUT, Kind? K) =>
        throw Seam.NotPorted("LiteralPatterns__index_benchmark_value");

    public static void LpIndexQuantumValue(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, ScalingTransformation sc) =>
        throw Seam.NotPorted("LiteralPatterns__lp_index_quantum_value");

    public static void LpIndexValueSpecific(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, double altValue) =>
        throw Seam.NotPorted("LiteralPatterns__lp_index_value_specific");

    public static void LpIndexValueSpecificInner(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, int v, double realV) =>
        throw Seam.NotPorted("LiteralPatterns__lp_index_value_specific_inner");

    public static void WriteVal(CompilerModule cm, TextStream? OUT, int range, int val, int @base, int lz) =>
        throw Seam.NotPorted("LiteralPatterns__write_val");

    public static LiteralPattern? NewLiteralSpecificationInner(CompilerModule cm, LpSpecification? lps, ParseNode? p, ParseNode? q, LiteralPattern? owner) =>
        throw Seam.NotPorted("LiteralPatterns__new_literal_specification_inner");

    public static LiteralPatternName? NewLpn(CompilerModule cm, Wording W, LiteralPatternName? existing) =>
        throw Seam.NotPorted("LiteralPatterns__new_lpn");

    public static void DefineNamedPhrases(CompilerModule cm) =>
        throw Seam.NotPorted("LiteralPatterns__define_named_phrases");

    public static void DefinePackingPhrases(CompilerModule cm, LiteralPattern? lp, Kind? K) =>
        throw Seam.NotPorted("LiteralPatterns__define_packing_phrases");

    public static void AddLiteralPattern(CompilerModule cm, Kind? K, LiteralPattern? lp) =>
        throw Seam.NotPorted("LiteralPatterns__add_literal_pattern");

    public static LiteralPattern? ListOfLiteralForms(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("LiteralPatterns__list_of_literal_forms");

    public static LiteralPatternElementValueSet? ParseValueSet(CompilerModule cm, TextStream? src) =>
        throw Seam.NotPorted("LiteralPatterns__parse_value_set");

    public static int CompareValueTexts(CompilerModule cm, object? res1, object? res2) =>
        throw Seam.NotPorted("LiteralPatterns__compare_value_texts");

    public static int ElementValueCount(CompilerModule cm, LiteralPatternElementValueSet? set) =>
        throw Seam.NotPorted("LiteralPatterns__element_value_count");

    public static TextStream? ElementValueText(CompilerModule cm, LiteralPatternElementValueSet? set, int val) =>
        throw Seam.NotPorted("LiteralPatterns__element_value_text");

    public static int ElementValueEquivalent(CompilerModule cm, LiteralPatternElementValueSet? set, int val) =>
        throw Seam.NotPorted("LiteralPatterns__element_value_equivalent");

    public static void LogElementValueSet(CompilerModule cm, LiteralPatternElementValueSet? set) =>
        throw Seam.NotPorted("LiteralPatterns__log_element_value_set");

    public static void AfterPass1(CompilerModule cm) =>
        throw Seam.NotPorted("LiteralPatterns__after_pass_1");
}
