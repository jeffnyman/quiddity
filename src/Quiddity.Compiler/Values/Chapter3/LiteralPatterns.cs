// Ported from Inform 7, values module: Chapter 3/Literal Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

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
    /// <summary>Upstream's array of pairs, of which the first <see cref="Extent"/> are in use.</summary>
    public LiteralPatternElementValuePair[]? Values;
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
    private int LpGroupNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        foreach (var lpn in cm.Foundation.Memory.LoopOver<LiteralPatternName>())
        {
            if (cm.Words.Wordings.Match(lpn.NotationName, w))
            {
                xp = lpn;
                return 1;
            }
        }
        return 0;
    }

    private int SLiteralUnitNotationR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        foreach (var lp in cm.Foundation.Memory.LoopOver<LiteralPattern>())
        {
            var val = 0;
            var K = LiteralPatterns.Match(cm, lp, w, ref val);
            if (K is not null)
            {
                x = val;
                xp = Rvalues.FromEncodedNotation(cm, K, val, w);
                return 1;
            }
        }
        return 0;
    }
}

public static partial class LiteralPatterns
{
    private const string SourceFile = "inform7/values-module/Chapter 3/Literal Patterns.w";

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    // Upstream's LITERAL_FORMS_LOOP.
    private static IEnumerable<LiteralPattern> LiteralForms(CompilerModule cm, Kind? K)
    {
        for (var lp = ListOfLiteralForms(cm, K); lp is not null; lp = lp.NextForThisKind)
            yield return lp;
    }

    public static LiteralPattern? LpNew(CompilerModule cm, Kind? K, Wording W)
    {
        var lp = cm.Foundation.Memory.Create<LiteralPattern>();
        lp.PluralFormOnly = 0;
        lp.SingularFormOnly = 0;
        lp.KindSpecified = K;
        lp.PrototypeText = W;
        lp.NextForThisKind = null;
        lp.PrimaryAlternative = 0;
        lp.NextAlternativeLp = null;
        lp.NoLpElements = 0;
        lp.NoLpTokens = 0;
        lp.NumberSigned = 0;
        lp.NumberBase = 10;
        lp.Scaling = KindsScalings.New(true, KindsScalings.LpScaledAt, 1, 1.0, 0, 0.0);
        lp.EquivalentUnit = 0;
        lp.Benchmark = 0;
        lp.WhereSpecified = cm.Syntax.CurrentSentence;
        lp.CompilationData = RTLiteralPatterns.NewCompilationData(cm, lp)!;
        return lp;
    }

    public static LiteralPatternToken? LptNew(CompilerModule cm, int t, int nw) => new()
    {
        NewWordAt = nw,
        LptType = t,
        TokenChar = 0,
        TokenWn = -1,
    };

    public static LiteralPatternElement? LpeNew(CompilerModule cm, int i, int r, int sgn) => new()
    {
        ElementRange = i == 0 ? -1 : r,
        ElementOffset = 0,
        ElementMultiplier = 1,
        ElementIndex = i,
        ElementName = Wordings.EmptyWording,
        CorrespondingTo = cm.Kinds.KNumber,
        PreambleOptional = 0,
        ElementOptional = 0,
        NumberBase = 10,
        PrintWithLeadingZeros = 0,
        MinDigits = 1,
        MaxDigits = 1000000,
        DigitsText = null,
        Values = null,
    };

    public static LiteralPattern? ListAdd(CompilerModule cm, LiteralPattern? listHead, LiteralPattern? newLp, int usingIntegerScaling)
    {
        var km = cm.Kinds;
        if (listHead is null)
        {
            // Add the new LP to an empty list
            KindsScalings.DetermineM(km, ref newLp!.Scaling, null,
                true, newLp.EquivalentUnit != 0, newLp.PrimaryAlternative != 0);
            listHead = newLp;
        }
        else
        {
            // Add the new LP to a nonempty list
            ScalingTransformation? benchmarkSc = null;
            for (var lp = listHead; lp is not null; lp = lp.NextForThisKind)
                if (lp.Benchmark != 0)
                    benchmarkSc = lp.Scaling;
            var rescaleFactor = KindsScalings.DetermineM(km, ref newLp!.Scaling, benchmarkSc,
                false, newLp.EquivalentUnit != 0, newLp.PrimaryAlternative != 0);
            if (rescaleFactor != 1)
                for (var lp = listHead; lp is not null; lp = lp.NextForThisKind)
                    if (lp != newLp && lp.EquivalentUnit == 0)
                        lp.Scaling = KindsScalings.Enlarge(lp.Scaling, rescaleFactor);
            listHead = LpListAddInner(cm, listHead, newLp);

            if (TargetVMs.Is16Bit(Task.Vm(cm)) && cm.Values.PmZMachineOverflow2Issued == 0)
                for (var lp = listHead; lp is not null; lp = lp.NextForThisKind)
                    if (KindsScalings.Quantum(lp.Scaling) > 32767)
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_ZMachineOverflow2", 276),
                            "you've set up literal specifications needing a range of " +
                            "values too broad to be stored at run-time",
                            "at least with the Settings for this project as they currently are. " +
                            "(Change to Glulx to be allowed to use much larger numbers; " +
                            "or for really enormous values, use real arithmetic.)");
                        cm.Values.PmZMachineOverflow2Issued = 1;
                        break;
                    }
        }

        // Mark the last resort
        {
            LiteralPattern? lastResorter = null;
            for (var lp = listHead; lp is not null; lp = lp.NextForThisKind)
            {
                lp.LastResort = 0;
                if (lp.EquivalentUnit == 0) lastResorter = lp;
            }
            if (lastResorter is not null) lastResorter.LastResort = 1;
        }
        // Automatically make LPs signed if scaling is involved
        {
            var scalingsExist = false;
            for (var lp = listHead; lp is not null; lp = lp.NextForThisKind)
                if (KindsScalings.InvolvesScaleChange(lp.Scaling))
                    scalingsExist = true;
            if (scalingsExist)
                for (var lp = listHead; lp is not null; lp = lp.NextForThisKind)
                    lp.NumberSigned = 1;
        }
        return listHead;
    }

    public static LiteralPattern? LpListAddInner(CompilerModule cm, LiteralPattern? listHead, LiteralPattern? newLp)
    {
        newLp!.NextForThisKind = null;
        if (listHead is null) return newLp;
        LiteralPattern? lp = listHead, lpPrev = null;
        while (lp is not null)
        {
            if (LpPrecedes(cm, newLp, lp) != 0)
            {
                newLp.NextForThisKind = lp;
                if (lpPrev is not null) lpPrev.NextForThisKind = newLp;
                else listHead = newLp;
                return listHead;
            }
            lpPrev = lp;
            lp = lp.NextForThisKind;
        }
        lpPrev!.NextForThisKind = newLp;
        return listHead;
    }

    public static int LpPrecedes(CompilerModule cm, LiteralPattern? A, LiteralPattern? B)
    {
        var s = KindsScalings.Compare(A!.Scaling, B!.Scaling);
        if (s > 0) return 1;
        if (s < 0) return 0;
        if (A.PrimaryAlternative != 0 && B.PrimaryAlternative == 0) return 1;
        if (A.PrimaryAlternative == 0 && B.PrimaryAlternative != 0) return 0;
        if (A.PluralFormOnly != 0 && B.PluralFormOnly == 0) return 1;
        if (A.PluralFormOnly == 0 && B.PluralFormOnly != 0) return 0;
        if (A.SingularFormOnly != 0 && B.SingularFormOnly == 0) return 1;
        if (A.SingularFormOnly == 0 && B.SingularFormOnly != 0) return 0;
        if (A.AllocationId < B.AllocationId) return 1;
        return 0;
    }

    public static LiteralPattern? GetBenchmark(CompilerModule cm, Kind? K)
    {
        foreach (var lp in LiteralForms(cm, K))
            if (lp.Benchmark != 0)
                return lp;
        return null;
    }

    public static int ScaleFactor(CompilerModule cm, Kind? K)
    {
        var benchmarkLp = GetBenchmark(cm, K);
        if (benchmarkLp is not null) return KindsScalings.GetIntegerMultiplier(benchmarkLp.Scaling);
        return 1;
    }

    public static int FiniteExtent(CompilerModule cm, Kind? K)
    {
        foreach (var lp in LiteralForms(cm, K))
        {
            if (lp.NoLpElements > 0)
            {
                long N = 1;
                for (var i = 0; i < lp.NoLpElements; i++)
                {
                    var lpe = lp.LpElements[i];
                    if (lpe.ElementRange <= 0) N = 0;
                    N = unchecked(N * lpe.ElementRange);
                }
                if (N > 0 && N <= 0x7FFFFFFF) return (int)N;
            }
        }
        return 0;
    }

    public static int AtOptionalBreakPoint(CompilerModule cm, LiteralPattern? lp, int ec, int tc)
    {
        if (ec < lp!.NoLpElements &&
            lp.LpElements[ec].ElementOptional != 0 &&
            (lp.LpElements[ec].PreambleOptional != 0 ||
             lp.LpTokens[tc].LptType == ValuesModule.ElementLpt))
            return 1;
        return 0;
    }

    public static double GetLatestReal(CompilerModule cm) => cm.Values.LatestConstructedReal;

    public static Kind? Match(CompilerModule cm, LiteralPattern? lp, Wording W, ref int found)
    {
        var vm = cm.Values;
        var km = cm.Kinds;
        var lexer = cm.Words.Lexer;
        var matchedNumber = 0;
        bool overflow16BitFlag = false, overflow32BitFlag = false;
        LiteralPatternElement? signUsedAt = null, elementOverflowAt = null;

        if (Wordings.Length(W) > Wordings.Length(lp!.PrototypeText)) return null;

        // Try to match the excerpt against the whole prototype or up to an optional break
        {
            int tc, wn = Wordings.FirstWn(W), wpos = -1, ec = 0, matchedScaledown = 1;
            var parsedAsReal = false;
            var wd = lexer.WordText(Wordings.FirstWn(W));
            for (tc = 0; tc < lp.NoLpTokens; tc++)
            {
                if (wn > Wordings.LastWn(W))
                {
                    if (wpos == -1 && AtOptionalBreakPoint(cm, lp, ec, tc) != 0) break;
                    return null;
                }
                switch (lp.LpTokens[tc].LptType)
                {
                    case ValuesModule.WordLpt:
                        // Match a fixed word token within a literal pattern
                        if (wpos >= 0) return null;
                        if (!lexer.CompareWords(wn, lp.LpTokens[tc].TokenWn)) return null;
                        wn++;
                        break;
                    case ValuesModule.CharacterLpt:
                        // Match a character token within a literal pattern
                        if (wpos == -1) { wpos = 0; wd = lexer.WordText(wn); }
                        if (Characters.ToLower(wd[wpos++]) != Characters.ToLower(lp.LpTokens[tc].TokenChar)) return null;
                        if (wd[wpos] == 0) { wn++; wpos = -1; }
                        break;
                    case ValuesModule.ElementLpt:
                        {
                            // Match an element token within a literal pattern
                            var lpe = lp.LpElements[ec++];
                            if (wpos == -1) { wpos = 0; wd = lexer.WordText(wn); }
                            if (wd[wpos] == '-' && lpe.NumberBase == 10) { signUsedAt = lpe; wpos++; }
                            if (KindsFloatingPoint.UsesFloatingPoint(km, lp.KindSpecified))
                            {
                                // Match a real number element token
                                var realBuffer = Str.New();
                                int pointAt = -1, multAt = -1;
                                while (Characters.IsDigit(wd[wpos]) || (wd[wpos] == '.' && pointAt == -1))
                                {
                                    if (wd[wpos] == '.') pointAt = Str.Len(realBuffer);
                                    Streams.PutC(wd[wpos++], realBuffer);
                                }
                                if (Str.Len(realBuffer) == 0 || pointAt == Str.Len(realBuffer) - 1) return null;
                                if (LiteralReals.Ismultiplicationsign(cm, wd[wpos]) != 0)
                                {
                                    multAt = wpos;
                                    Streams.PutC(wd[wpos++], realBuffer);
                                    if (wd[wpos] == '1') Streams.PutC(wd[wpos++], realBuffer); else return null;
                                    if (wd[wpos] == '0') Streams.PutC(wd[wpos++], realBuffer); else return null;
                                    if (wd[wpos] == '^') Streams.PutC(wd[wpos++], realBuffer); else return null;
                                    if (wd[wpos] == '+') Streams.PutC(wd[wpos++], realBuffer);
                                    else if (wd[wpos] == '-') Streams.PutC(wd[wpos++], realBuffer);
                                    while (Characters.IsDigit(wd[wpos]))
                                        Streams.PutC(wd[wpos++], realBuffer);
                                }
                                var RW = cm.Words.Feeds.FeedText(realBuffer);
                                if (pointAt == -1 && multAt == -1)
                                {
                                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.CardinalNumber,
                                            Wordings.FirstWord(RW)) == 0) return null;
                                    matchedNumber = cm.Words.Nonterminals.MostRecentResult;
                                    var sb = 0;
                                    if (matchedNumber < 0) { sb = 1; matchedNumber = unchecked(-matchedNumber); }
                                    matchedNumber = LiteralReals.ConstructFloat(cm, sb, matchedNumber, 0, 0);
                                }
                                else
                                {
                                    if (cm.Words.Preform.ParseNtAgainstWordRange(vm.Nonterminals.LiteralRealInDigits,
                                            Wordings.FirstWord(RW)) == 0) return null;
                                    matchedNumber = cm.Words.Nonterminals.MostRecentResult;
                                }

                                vm.LatestConstructedReal =
                                    KindsScalings.RealQuantaToValue(lp.Scaling, vm.LatestConstructedReal);

                                var signbit = 0;
                                if (vm.LatestConstructedReal < 0)
                                {
                                    vm.LatestConstructedReal = -vm.LatestConstructedReal;
                                    signbit = 1;
                                }
                                matchedNumber = LiteralReals.ConstructFloat(cm, signbit, vm.LatestConstructedReal, 0, 0);
                                parsedAsReal = true;
                            }
                            else
                            {
                                // Match an integer number element token
                                long tot = 0, max32Bit, max16Bit;
                                int digitsFound = 0, pointAt = -1, len = 0;
                                max16Bit = 32767L; if (signUsedAt is not null) max16Bit = 32768L;
                                max32Bit = 2147483647L; if (signUsedAt is not null) max32Bit = 2147483648L;
                                var unusedLen = 0;
                                while (digitsFound < lpe.MaxDigits &&
                                       (DigitValue(cm, wd + wpos, lpe.NumberBase, lpe.DigitsText, lpe.Values, ref unusedLen) >= 0 ||
                                        (wd[wpos] == '.' &&
                                         KindsScalings.GetIntegerMultiplier(lp.Scaling) > 1 &&
                                         pointAt == -1)))
                                {
                                    if (wd[wpos] == '.') { pointAt = digitsFound; wpos++; continue; }
                                    tot = unchecked(lpe.NumberBase * tot +
                                        DigitValue(cm, wd + wpos, lpe.NumberBase, lpe.DigitsText, lpe.Values, ref len));
                                    wpos += len;
                                    if (tot > max16Bit) overflow16BitFlag = true;
                                    if (tot > max32Bit) overflow32BitFlag = true;
                                    digitsFound++;
                                }
                                if (pointAt == 0 || pointAt == digitsFound) return null;
                                if (digitsFound == 0) return null;
                                if (digitsFound < lpe.MinDigits) return null;
                                while (pointAt > 0 && pointAt < digitsFound)
                                {
                                    matchedScaledown = unchecked(matchedScaledown * lpe.NumberBase); pointAt++;
                                }
                                if (lpe.ElementRange != -1)
                                {
                                    if (tot < lpe.ElementOffset || tot >= unchecked(lpe.ElementOffset + lpe.ElementRange))
                                    {
                                        cm.Foundation.Log("Overflow value is %d\n", unchecked((int)tot));
                                        elementOverflowAt = lpe;
                                    }
                                }
                                tot = unchecked(lpe.ElementMultiplier * (tot - lpe.ElementOffset));
                                if (tot > max16Bit) overflow16BitFlag = true;
                                if (tot > max32Bit) overflow32BitFlag = true;
                                tot = unchecked(matchedNumber + tot);
                                if (tot > max16Bit) overflow16BitFlag = true;
                                if (tot > max32Bit) overflow32BitFlag = true;
                                matchedNumber = unchecked((int)tot);
                            }
                            if (wd[wpos] == 0) { wn++; wpos = -1; }
                            break;
                        }
                    default:
                        InternalErrorException.Raise("unknown literal pattern token type", "inform7/values-module/Chapter 3/Literal Patterns.w", 471);
                        break;
                }
            }
            if (wpos >= 0) return null;
            if (wn <= Wordings.LastWn(W)) return null;

            if (!parsedAsReal)
            {
                var sc = KindsScalings.Contract(lp.Scaling, matchedScaledown, out var losesAccuracy);
                matchedNumber = KindsScalings.QuantaToValue(sc, matchedNumber);
                if (losesAccuracy)
                {
                    // Issue a problem for a loss of accuracy
                    var pm = cm.Problems;
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    PM.QuoteWording(pm, 2, W);
                    PM.QuoteWording(pm, 3, lp.PrototypeText);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_LPTooLittleAccuracy", 707));
                    PM.IssueProblemSegment(pm,
                        "In the sentence %1, you use the notation '%2' to write a constant value. " +
                        "But to store that, I would need greater accuracy than this kind of " +
                        "value has - see the Kinds page of the Index for the range it has.");
                    PM.IssueProblemEnd(pm);
                    return null;
                }
                long max16 = 32767L, max32 = 2147483647L, min32 = -2147483648L;
                if (matchedNumber > max16) overflow16BitFlag = true;
                if (matchedNumber > max32) overflow32BitFlag = true;
                if (signUsedAt is not null && !overflow32BitFlag)
                {
                    if (matchedNumber == min32) overflow32BitFlag = true;
                    else matchedNumber = -matchedNumber;
                }
            }
            else
            {
                if (signUsedAt is not null) matchedNumber = unchecked(matchedNumber | (int)0x80000000);
            }
        }

        if (signUsedAt is not null)
        {
            // Check that a sign is allowed here
            if (!KindsFloatingPoint.UsesFloatingPoint(km, lp.KindSpecified))
            {
                if (signUsedAt.ElementIndex != 0)
                {
                    if (vm.LastLpProblemAt == Wordings.FirstWn(W)) return null;
                    vm.LastLpProblemAt = Wordings.FirstWn(W);
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NegationInternal", 633),
                        "a negative number can't be used in the middle of a constant",
                        "and the minus sign makes it look as if that's what you are " +
                        "trying here.");
                    return null;
                }
                if (lp.NumberSigned == 0)
                {
                    if (vm.LastLpProblemAt == Wordings.FirstWn(W)) return null;
                    vm.LastLpProblemAt = Wordings.FirstWn(W);
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NegationForbidden", 641),
                        "the minus sign is not allowed here",
                        "since this is a kind of value which only allows positive " +
                        "values to be written.");
                    return null;
                }
            }
        }

        if (vm.WaiveLpOverflows == 0)
        {
            if (elementOverflowAt is not null)
            {
                // Report a problem because one element in the notation overflows
                var minVal = elementOverflowAt.ElementOffset;
                var maxVal = unchecked(elementOverflowAt.ElementOffset + elementOverflowAt.ElementRange - 1);
                var pm = cm.Problems;
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                PM.QuoteWording(pm, 2, W);
                PM.QuoteWording(pm, 3, lp.PrototypeText);
                PM.QuoteNumber(pm, 4, minVal);
                PM.QuoteNumber(pm, 5, maxVal);
                PM.QuoteText(pm, 6, elementOverflowAt.ElementIndex switch
                {
                    0 => "first",
                    1 => "second",
                    2 => "third",
                    3 => "fourth",
                    4 => "fifth",
                    5 => "sixth",
                    6 => "seventh",
                    7 => "eighth",
                    8 => "ninth",
                    9 => "tenth",
                    _ => "eventual",
                });
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_ElementOverflow", 695));
                PM.IssueProblemSegment(pm,
                    "In the sentence %1, you use the notation '%2' to write a constant value. " +
                    "But the notation was specified as '%3', which means that the %6 numerical " +
                    "part should range between %4 and %5.");
                PM.IssueProblemEnd(pm);
                return null;
            }
            // Report a problem if the literal value overflows the virtual machine
            if (overflow32BitFlag)
            {
                if (vm.LastLpProblemAt == Wordings.FirstWn(W)) return null;
                vm.LastLpProblemAt = Wordings.FirstWn(W);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_EvenOverflow-G", 654),
                    "you use a literal specification to make a value which is too large",
                    "even for a story file compiled with the Glulx setting. (You can " +
                    "see the size limits for each way of writing a value on the Kinds " +
                    "page of the Index.)");
                return null;
            }
            if (overflow16BitFlag && TargetVMs.Is16Bit(Task.Vm(cm)))
            {
                if (vm.LastLpProblemAt == Wordings.FirstWn(W)) return null;
                vm.LastLpProblemAt = Wordings.FirstWn(W);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_ZMachineOverflow", 663),
                    "you use a literal specification to make a value which is too large",
                    "at least with the Settings for this project as they currently are. " +
                    "(Change to Glulx to be allowed to use much larger numbers; " +
                    "meanwhile, you can see the size limits for each way of writing a " +
                    "value on the Kinds page of the Index.)");
                return null;
            }
        }

        found = matchedNumber;
        return lp.KindSpecified;
    }

    public static int SimpleDigitValue(CompilerModule cm, WideText p, int @base)
    {
        var unused = 0;
        return DigitValue(cm, p, @base, null, null, ref unused);
    }

    public static int DigitValue(CompilerModule cm, WideText p, int @base, TextStream? digits, LiteralPatternElementValueSet? set, ref int len)
    {
        if (set is not null)
        {
            for (var i = 0; i < ElementValueCount(cm, set); i++)
            {
                var match = ElementValueText(cm, set, i);
                var fail = false;
                for (var j = 0; j < Str.Len(match); j++)
                    if (Characters.ToLower(Str.GetAt(match, j)) != Characters.ToLower(p[j]))
                    {
                        fail = true;
                        break;
                    }
                if (!fail)
                {
                    len = Str.Len(match);
                    return ElementValueEquivalent(cm, set, i) + 1;
                }
            }
            return -1;
        }
        else if (Str.Len(digits) == 0)
        {
            var c = p[0];
            var r = -1;
            var d = (int)c - '0';
            if (d >= 0 && d < 10) r = d;
            else
            {
                d = (int)c - 'a';
                if (d >= 0 && d < 26) r = d + 10;
                else
                {
                    d = (int)c - 'A';
                    if (d >= 0 && d < 26) r = d + 10; else return -1;
                }
            }
            if (r >= 0 && r < @base)
            {
                len = 1;
                return r;
            }
            return -1;
        }
        else
        {
            var c = p[0];
            if (c != 0)
                for (var i = 0; i < @base; i++)
                    if (Str.GetAt(digits, i) == c)
                    {
                        len = 1;
                        return i;
                    }
            return -1;
        }
    }

    public static void IndexAll(CompilerModule cm, TextStream? OUT, Kind? K)
    {
        var f = cm.Foundation;
        var benchmarkLp = GetBenchmark(cm, K);
        var scalingsExist = false;

        foreach (var lp in LiteralForms(cm, K))
            if (KindsScalings.InvolvesScaleChange(lp.Scaling))
                scalingsExist = true;

        // Index the list of possible LPs for the kind, but only those with primary alternatives
        {
            var first = false;
            foreach (var lp in LiteralForms(cm, K))
                if (lp.PrimaryAlternative != 0 && lp.EquivalentUnit == 0)
                {
                    if (first) f.Html.Tag(OUT, "br");
                    else f.WriteTo(OUT, "<i>Written as:</i>");
                    f.Html.Tag(OUT, "br");
                    if (scalingsExist && benchmarkLp is not null)
                        IndexLpPossibilities(cm, OUT, lp, benchmarkLp);
                    else
                        f.WriteTo(OUT, "%+W", lp.PrototypeText);
                    first = true;
                }
        }
        // Index the list of possible LPs for the kind, but only those with equivalent units
        {
            var first = false;
            foreach (var lp in LiteralForms(cm, K))
                if (lp.PrimaryAlternative != 0 && lp.EquivalentUnit != 0)
                {
                    f.Html.Tag(OUT, "br");
                    if (!first)
                    {
                        f.WriteTo(OUT, "<i>With these equivalent units:</i>");
                        f.Html.Tag(OUT, "br");
                    }
                    IndexLpPossibilities(cm, OUT, lp, benchmarkLp);
                    first = true;
                }
        }
        // Index the possible names for each LP
        {
            var first = false;
            foreach (var lpn in f.Memory.LoopOver<LiteralPatternName>())
                if (Wordings.Nonempty(lpn.NotationName))
                {
                    var done = false;
                    foreach (var lp in LiteralForms(cm, K))
                    {
                        for (var lpn2 = lpn; lpn2 is not null; lpn2 = lpn2.Next)
                            if (lp == lpn2.CanUseThisLp)
                            {
                                if (first) f.WriteTo(OUT, "; ");
                                else
                                {
                                    f.Html.Tag(OUT, "br");
                                    f.WriteTo(OUT, "\n<i>Can be printed back:</i>\n");
                                    f.Html.Tag(OUT, "br");
                                    f.WriteTo(OUT, "\n&nbsp;&nbsp;&nbsp;&nbsp;");
                                }
                                first = true;
                                f.WriteTo(OUT, "%+W", lpn.NotationName);
                                done = true;
                                break;
                            }
                        if (done) break;
                    }
                }
        }
    }

    public static void IndexLpPossibilities(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, LiteralPattern? benchmarkLp)
    {
        var f = cm.Foundation;
        f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;");
        IndexLpPossibility(cm, OUT, lp, benchmarkLp);
        if (lp!.EquivalentUnit != 0)
        {
            f.WriteTo(OUT, " <i>where</i> ");
            LpIndexQuantumValue(cm, OUT, lp, lp.Scaling);
            f.WriteTo(OUT, " = ");
            LpIndexQuantumValue(cm, OUT, benchmarkLp, lp.Scaling);
        }
        else
        {
            if (KindsScalings.Compare(lp.Scaling, benchmarkLp!.Scaling) < 0)
            {
                f.WriteTo(OUT, " <i>where</i> ");
                LpIndexQuantumValue(cm, OUT, lp, benchmarkLp.Scaling);
                f.WriteTo(OUT, " = ");
                LpIndexQuantumValue(cm, OUT, benchmarkLp, benchmarkLp.Scaling);
            }
            if (KindsScalings.Compare(lp.Scaling, benchmarkLp.Scaling) > 0)
            {
                f.WriteTo(OUT, " <i>where</i> ");
                LpIndexQuantumValue(cm, OUT, lp, lp.Scaling);
                f.WriteTo(OUT, " = ");
                LpIndexQuantumValue(cm, OUT, benchmarkLp, lp.Scaling);
            }
        }
    }

    public static void IndexLpPossibility(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, LiteralPattern? benchmarkLp)
    {
        var f = cm.Foundation;
        if (lp == benchmarkLp) f.WriteTo(OUT, "<b>");
        if (lp!.PluralFormOnly != 0)
            LpIndexQuantumValue(cm, OUT, lp, KindsScalings.Enlarge(lp.Scaling, 2));
        else
            LpIndexQuantumValue(cm, OUT, lp, lp.Scaling);
        if (lp == benchmarkLp) f.WriteTo(OUT, "</b>");
        if (lp.NextAlternativeLp is not null)
        {
            f.WriteTo(OUT, " <i>or</i> ");
            IndexLpPossibility(cm, OUT, lp.NextAlternativeLp, benchmarkLp);
        }
    }

    public static void IndexValue(CompilerModule cm, TextStream? OUT, LiteralPattern? lpList, int v)
    {
        LiteralPattern? lpPossibility = null;
        var k = 0;
        for (var lp = lpList; lp is not null; lp = lp.NextForThisKind)
        {
            if (v == 0)
            {
                if (lp.Benchmark != 0)
                {
                    LpIndexValueSpecific(cm, OUT, lp, v);
                    return;
                }
            }
            else
            {
                if (lp.PrimaryAlternative != 0 && lp.EquivalentUnit == 0)
                {
                    if (lpPossibility is null || KindsScalings.Quantum(lp.Scaling) != k)
                    {
                        lpPossibility = lp;
                        k = KindsScalings.Quantum(lp.Scaling);
                    }
                    if (v >= KindsScalings.Quantum(lp.Scaling))
                    {
                        LpIndexValueSpecific(cm, OUT, lp, v);
                        return;
                    }
                }
            }
        }
        if (lpPossibility is not null) LpIndexValueSpecific(cm, OUT, lpPossibility, v);
        else LpIndexValueSpecific(cm, OUT, lpList, v);
    }

    public static void IndexBenchmarkValue(CompilerModule cm, TextStream? OUT, Kind? K)
    {
        foreach (var lp in LiteralForms(cm, K))
            if (lp.Benchmark != 0)
            {
                LpIndexQuantumValue(cm, OUT, lp, lp.Scaling);
                return;
            }
        cm.Foundation.WriteTo(OUT, "1");
    }

    public static void LpIndexQuantumValue(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, ScalingTransformation sc)
    {
        var v = 0;
        var realV = 0.0;
        if (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, lp!.KindSpecified))
            realV = KindsScalings.RealQuantum(sc);
        else
            v = KindsScalings.Quantum(sc);
        LpIndexValueSpecificInner(cm, OUT, lp, v, realV);
    }

    public static void LpIndexValueSpecific(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, double altValue)
    {
        var v = (int)altValue;
        var realV = altValue;
        LpIndexValueSpecificInner(cm, OUT, lp, v, realV);
    }

    public static void LpIndexValueSpecificInner(CompilerModule cm, TextStream? OUT, LiteralPattern? lp, int v, double realV)
    {
        var f = cm.Foundation;
        if (lp is null) { f.WriteTo(OUT, "--"); return; }
        int tc, ec;
        for (tc = 0, ec = 0; tc < lp.NoLpTokens; tc++)
        {
            if (tc > 0 && lp.LpTokens[tc].NewWordAt != 0) f.WriteTo(OUT, " ");
            switch (lp.LpTokens[tc].LptType)
            {
                case ValuesModule.WordLpt:
                    // Index a fixed word token within a literal pattern
                    if (tc > 0) f.WriteTo(OUT, " ");
                    f.WriteTo(OUT, "%<N", lp.LpTokens[tc].TokenWn);
                    break;
                case ValuesModule.CharacterLpt:
                    // Index a character token within a literal pattern
                    f.Html.Put(OUT, lp.LpTokens[tc].TokenChar);
                    break;
                case ValuesModule.ElementLpt:
                    // Index an element token within a literal pattern
                    if (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, lp.KindSpecified))
                    {
                        f.WriteTo(OUT, "%g", KindsScalings.RealValueToQuanta(realV, lp.Scaling));
                    }
                    else
                    {
                        KindsScalings.ValueToQuanta(v, lp.Scaling, out v, out var remainder);
                        var lpe = lp.LpElements[ec];
                        var m = lpe.ElementRange;
                        if (m == 0)
                            WriteVal(cm, OUT, 0, lpe.ElementOffset, lpe.NumberBase, lpe.PrintWithLeadingZeros);
                        else
                            WriteVal(cm, OUT, m, (v / lpe.ElementMultiplier) % m + lpe.ElementOffset,
                                lpe.NumberBase, lpe.PrintWithLeadingZeros);
                        if (ec == 0)
                        {
                            // Index the fractional part of the value
                            int ranger = 1, M = KindsScalings.GetIntegerMultiplier(lp.Scaling);
                            while (M > ranger) ranger = ranger * 10;
                            remainder = remainder * (ranger / M);
                            while (remainder > 0 && (remainder % 10) == 0)
                            {
                                ranger = ranger / 10;
                                remainder = remainder / 10;
                            }
                            if (remainder > 0)
                            {
                                f.WriteTo(OUT, ".");
                                WriteVal(cm, OUT, ranger, remainder, lp.NumberBase, 1);
                            }
                        }
                    }
                    ec++;
                    break;
                default:
                    InternalErrorException.Raise("unknown literal pattern token type", "inform7/values-module/Chapter 3/Literal Patterns.w", 963);
                    break;
            }
        }
    }

    public static void WriteVal(CompilerModule cm, TextStream? OUT, int range, int val, int @base, int lz)
    {
        var f = cm.Foundation;
        if (val < 0) InternalErrorException.Raise("negative val", "inform7/values-module/Chapter 3/Literal Patterns.w", 1013);
        if (@base < 2) InternalErrorException.Raise("impossible number base", "inform7/values-module/Chapter 3/Literal Patterns.w", 1014);
        int d = 1, vc = 0;
        if (val == 0) vc = 1;
        while (d < val) { vc++; d = unchecked(d * @base); }
        if (lz != 0 && range >= 0)
        {
            int d2 = 1, c = 0;
            while (d2 < range) { c++; d2 = unchecked(d2 * @base); }
            for (var i = vc; i < c; i++) f.WriteTo(OUT, "0");
        }
        for (var i = vc; i >= 1; i--)
        {
            var d3 = 1;
            for (var j = 1; j < i; j++) d3 = unchecked(d3 * @base);
            var dval = (val / d3) % @base;
            if (dval < 10) f.WriteTo(OUT, "%d", dval);
            else Streams.PutC((uint)('A' + dval - 10), OUT);
        }
    }

    public static LiteralPattern? NewLiteralSpecificationInner(CompilerModule cm, LpSpecification? lps, ParseNode? p, ParseNode? q, LiteralPattern? owner)
    {
        var km = cm.Kinds;
        var pm = cm.Problems;
        var lexer = cm.Words.Lexer;
        var offset = 0;
        var integerScaling = true;
        var K = lps!.KindSpecified;

        LiteralPattern lp; // what we will create, if all goes well

        if (KindsFloatingPoint.UsesFloatingPoint(km, K)) integerScaling = false;
        if (lps.UsesRealArithmetic != 0 && integerScaling)
        {
            // Issue problem message warning that real arithmetic is needed
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            CoreProblems.QuoteKind(cm, 2, K);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_LPNeedsReal", 1138));
            PM.IssueProblemSegment(pm,
                "In the sentence %1, it looks as if you intend to give a real " +
                "number as a scale factor for values of %2. However, as you've " +
                "defined it here, %2 uses only whole numbers, so this wouldn't " +
                "work. %PYou can probably fix this by making the example " +
                "amount a real number too - say, writing '1.0 rel specifies...' " +
                "instead of '1 rel specifies...'.");
            PM.IssueProblemEnd(pm);
            return owner;
        }

        // Check that the new notation does not overlap with that of any existing LP
        {
            cm.Values.WaiveLpOverflows = 1;
            Kind? K2 = null;
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, lps.NotationWording) != 0)
                K2 = Rvalues.ToKind(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP);
            cm.Values.WaiveLpOverflows = 0;
            if (K2 is not null)
            {
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 2, K2);
                PM.QuoteWording(pm, 3, lps.NotationWording);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_DuplicateUnitSpec", 1125));
                PM.IssueProblemSegment(pm,
                    "In the sentence %1, it looks as if you intend to give a new meaning " +
                    "to expressions like '%3', but this is already something I " +
                    "recognise - specifying %2 - so a more distinctive specification " +
                    "must be chosen.");
                PM.IssueProblemEnd(pm);
                return owner;
            }
        }
        // Check that the kind is acceptable as the owner of a LP
        if (KindsBehaviour.IsBuiltIn(K))
        {
            if (KindsBehaviour.GetIndexPriority(K) == 0)
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPBuiltInKOVHidden", 1152),
                    "you can only specify ways to write new kinds of value",
                    "as created with sentences like 'A weight is a kind of value.', " +
                    "and not the built-in ones like 'number' or 'time'. (This one is " +
                    "a kind used behind the scenes by Inform, so it's reserved " +
                    "for Inform's own use, and you can't do much else with it.)");
            else
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPBuiltInKOV", 1159),
                    "you can only specify ways to write new kinds of value",
                    "as created with sentences like 'A weight is a kind of value.', " +
                    "and not the built-in ones like 'number' or 'time'.");
            return owner;
        }
        if (!KindsBehaviour.ConvertToUnit(km, K))
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPEnumeration", 1166),
                "this is a kind of value which already has named values",
                "so it can't have a basically numerical form as well.");
            return owner;
        }
        // Check that any other value mentioned as an equivalent or scaled equivalent has the right kind
        if (lps.EquivalentValue is not null)
        {
            if (Rvalues.IsCONSTANTOfKind(cm, lps.EquivalentValue, K) != 0)
            {
                lps.ScaledDir = KindsScalings.LpScaledUp;
                lps.ScaleFactor = Rvalues.ToEncodedNotation(cm, lps.EquivalentValue);
            }
            else
            {
                StandardProblems.SentenceProblemWithNote(pm, Task.SyntaxTree(cm), P("PM_BadLPEquivalent", 1084),
                    "the equivalent value needs to be a constant of the same kind " +
                    "of value as you are specifying",
                    "and this seems not to be.",
                    "Note that you can only use notations specified in sentences " +
                    "before the current one.");
            }
        }
        if (lps.OffsetValue is not null)
        {
            if (Rvalues.IsCONSTANTOfKind(cm, lps.OffsetValue, K) != 0)
            {
                offset = Rvalues.ToEncodedNotation(cm, lps.OffsetValue);
            }
            else
            {
                StandardProblems.SentenceProblemWithNote(pm, Task.SyntaxTree(cm), P("PM_BadLPOffset", 1096),
                    "the offset value needs to be a constant of the same kind " +
                    "of value as you are specifying",
                    "and this seems not to be.",
                    "Note that you can only use notations specified in sentences " +
                    "before the current one.");
            }
        }
        // Create the new literal pattern structure
        lp = LpNew(cm, K, lps.NotationWording)!;
        if (lps.EquivalentValue is not null) lps.ScaleFactorAsDouble = lps.EquivalentValueAsDouble;
        if (lps.ScaleFactor <= 0)
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPNonpositiveScaling", 1178),
                "you can only scale by a positive multiple",
                "so something like 'scaled up by -1' is not allowed.");
            lps.ScaleFactor = 1;
        }
        lp.Scaling = KindsScalings.New(integerScaling, lps.ScaledDir,
            lps.ScaleFactor, lps.ScaleFactorAsDouble, offset, lps.OffsetValueAsDouble);
        lp.NumberBase = lps.NumberBase;
        if (owner is null) lp.PrimaryAlternative = 1;
        if (lps.EquivalentValue is not null) lp.EquivalentUnit = 1;
        if ((lps.NotationOptions & AssertionsModule.SingularLpn) != 0) lp.SingularFormOnly = 1;
        if ((lps.NotationOptions & AssertionsModule.PluralLpn) != 0) lp.PluralFormOnly = 1;
        for (var lpn = lps.NotationGroups; lpn is not null; lpn = lpn.NextWithRp)
            lpn.CanUseThisLp = lp;

        // Break down the specification text into tokens and elements
        if (!BreakDownSpecification(cm, lps, lp, ref integerScaling)) return owner;

        // Adopt real arithmetic if this is called for
        if (!integerScaling)
        {
            KindsBehaviour.ConvertToReal(km, K);
            KindsScalings.ConvertToReal(ref lp.Scaling);
        }

        if (ListOfLiteralForms(cm, K) is null) lp.Benchmark = 1;
        AddLiteralPattern(cm, K, lp);

        if (lps.PartNpList is not null)
        {
            if (!WorkThroughParts(cm, lps, lp, K)) return owner;
            // Check that any notes to do with optional elements are mutually compatible
            var optCount = 0;
            for (var i = 0; i < lp.NoLpElements; i++)
                if (lp.LpElements[i].ElementOptional != 0)
                {
                    optCount++;
                    if (i == 0)
                    {
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPFirstOptional", 1590),
                            "the first part is not allowed to be optional",
                            "since it is needed to identify the value.");
                        return owner;
                    }
                }
            if (optCount >= 2)
            {
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPMultipleOptional", 1597),
                    "only one part can be called optional",
                    "since if any part is omitted then so are all subsequent parts.");
                return owner;
            }
            CalculateMultipliers(lp);
            DefinePackingPhrases(cm, lp, K);
        }
        else
        {
            CalculateMultipliers(lp);
        }

        if (cm.Foundation.DebuggingLog.AspectSwitchedOn(ValuesModule.LiteralNotationsDa)) LogInFull(cm, lps, lp, K, p);

        if (owner is null) owner = lp;
        else
        {
            // Add this new alternative to the list belonging to our owner
            var alt = owner;
            while (alt is not null && alt.NextAlternativeLp is not null) alt = alt.NextAlternativeLp;
            alt!.NextAlternativeLp = lp;
        }
        return owner;
    }

    // Upstream's paragraph "Break down the specification text into tokens and elements":
    // false if a problem means that the function should return the owner.
    private static bool BreakDownSpecification(CompilerModule cm, LpSpecification lps, LiteralPattern lp, ref bool integerScaling)
    {
        var pm = cm.Problems;
        var lexer = cm.Words.Lexer;
        int tc = 0, ec = 0;
        var angleEscapedPartsExist = false;
        var NW = lps.NotationWording;
        var realNeeded = false;

        // Upstream's "Add new token to LP"
        bool AddToken(LiteralPatternToken newToken)
        {
            if (tc >= ValuesModule.MaxTokensPerLiteral)
            {
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPTooComplicated", 1410),
                    "that specification is too complicated",
                    "and will have to be shortened.");
                return false;
            }
            lp.LpTokens[tc++] = newToken;
            return true;
        }

        // Upstream's "Make a new element"
        bool MakeElement(int tot, int sgn, bool nextTokenBeginsWord)
        {
            var newElement = LpeNew(cm, ec, tot + 1, sgn)!;
            if (!nextTokenBeginsWord && ec > 0)
                newElement.PrintWithLeadingZeros = 1;
            if (ec >= ValuesModule.MaxElementsPerLiteral)
            {
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPTooManyElements", 1395),
                    "that specification contains too many numerical elements",
                    "and is too complicated for Inform to handle.");
                return false;
            }
            lp.LpElements[ec++] = newElement;
            return true;
        }

        // Upstream's "Compile unescaped notation between from and to"
        bool CompileUnescaped(LpeNotationPos from, LpeNotationPos to)
        {
            if (from.Wn < to.Wn || (from.Wn == to.Wn && from.CharPos <= to.CharPos))
            {
                var NW2 = Wordings.New(from.Wn, to.Wn);
                for (var i = 0; i < Wordings.Length(NW2); i++)
                {
                    var textOfWord = lexer.WordRawText(Wordings.FirstWn(NW2) + i);
                    int startFrom = 0, finishAt = Wide.Len(textOfWord.AsSpan()) - 1;
                    if (i == 0) startFrom = from.CharPos;
                    if (i == Wordings.Length(NW2) - 1) finishAt = to.CharPos;
                    var digitFound = false;
                    for (var j = startFrom; j <= finishAt; j++)
                        if (SimpleDigitValue(cm, textOfWord + j, lp.NumberBase) >= 0)
                            digitFound = true;
                    if (digitFound || startFrom != 0 || finishAt != Wide.Len(textOfWord.AsSpan()) - 1)
                    {
                        // Break up the word into at least one element token, and perhaps also character tokens
                        int sgn = 1, @base = lp.NumberBase;
                        var nextTokenBeginsWord = true;
                        if (startFrom > 0) nextTokenBeginsWord = false;
                        for (var j = startFrom; j <= finishAt; j++)
                        {
                            var tot = 0;
                            bool digitFoundHere = false, pointFound = false;
                            if (textOfWord[j] == '-' &&
                                SimpleDigitValue(cm, textOfWord + j + 1, @base) >= 0 &&
                                ec == 0)
                            {
                                sgn = -1;
                                continue;
                            }
                            while (SimpleDigitValue(cm, textOfWord + (j++), @base) >= 0)
                            {
                                digitFoundHere = true;
                                if (tot > 999999999)
                                {
                                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPElementTooLarge", 1360),
                                        "that specification contains numbers that are too large",
                                        "and would construct values which could not sensibly " +
                                        "be stored at run-time.");
                                    return false;
                                }
                                tot = unchecked(@base * tot + SimpleDigitValue(cm, textOfWord + j - 1, @base));
                            }
                            j--;
                            if (textOfWord[j] == '.' && textOfWord[j + 1] == '0' && ec == 0)
                            {
                                j += 2;
                                pointFound = true;
                            }
                            if (digitFoundHere)
                            {
                                if (!MakeElement(tot, sgn, nextTokenBeginsWord)) return false;
                                lp.LpElements[ec - 1].IsReal = pointFound ? 1 : 0;
                                if (pointFound) realNeeded = true;
                                if (sgn == -1) lp.NumberSigned = 1;
                                var newToken = LptNew(cm, ValuesModule.ElementLpt, nextTokenBeginsWord ? 1 : 0)!;
                                if (!AddToken(newToken)) return false;
                                j--;
                            }
                            else
                            {
                                var newToken = LptNew(cm, ValuesModule.CharacterLpt, nextTokenBeginsWord ? 1 : 0)!;
                                newToken.TokenChar = textOfWord[j];
                                if (!AddToken(newToken)) return false;
                            }
                            sgn = 1;
                            nextTokenBeginsWord = false;
                        }
                    }
                    else
                    {
                        var newToken = LptNew(cm, ValuesModule.WordLpt, 1)!;
                        newToken.TokenWn = Wordings.FirstWn(NW2) + i;
                        if (!AddToken(newToken)) return false;
                    }
                }
            }
            return true;
        }

        // Subdivide the wording around angle-bracket escapes
        var fromPos = new LpeNotationPos { Wn = Wordings.FirstWn(NW), CharPos = 0 };
        for (var i = 0; i < Wordings.Length(NW); i++)
        {
            var quoted = false;
            var text = lexer.WordRawText(Wordings.FirstWn(NW) + i);
            for (var j = 0; text[j] != 0; j++)
                if (text[j] == '"')
                {
                    quoted = !quoted;
                }
                else if (!quoted && text[j] == '<')
                {
                    if (j == 0)
                    {
                        if (i > 0)
                        {
                            var toPos = new LpeNotationPos
                            {
                                Wn = Wordings.FirstWn(NW) + i - 1,
                                CharPos = Wide.Len(lexer.WordRawText(Wordings.FirstWn(NW) + i - 1).AsSpan()) - 1,
                            };
                            if (!CompileUnescaped(fromPos, toPos)) return false;
                        }
                    }
                    else
                    {
                        var toPos = new LpeNotationPos { Wn = Wordings.FirstWn(NW) + i, CharPos = j - 1 };
                        if (!CompileUnescaped(fromPos, toPos)) return false;
                    }
                    var angles = Str.New();
                    var nextTokenBeginsWord = true;
                    if (j > 0) nextTokenBeginsWord = false;
                    var k = j + 1;
                    bool found = false, foundOpen = false;
                    for (; !found && i < Wordings.Length(NW); i++, k = 0)
                    {
                        text = lexer.WordRawText(Wordings.FirstWn(NW) + i);
                        for (; text[k] != 0; k++)
                        {
                            if (text[k] == '"') quoted = !quoted;
                            if (!quoted && text[k] == '>')
                            {
                                found = true;
                                k++;
                                break;
                            }
                            else
                            {
                                if (!quoted && text[k] == '<') foundOpen = true;
                                Streams.PutC(text[k], angles);
                            }
                        }
                        if (found) break;
                        quoted = false;
                        if (i < Wordings.Length(NW)) Streams.PutC(' ', angles);
                    }
                    if (!found || foundOpen)
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1271),
                            "'<' without '>' in a literal specification",
                            "which must mean that the angle brackets do not match.");
                    fromPos.Wn = Wordings.FirstWn(NW) + i;
                    fromPos.CharPos = k;
                    // Act on angle-bracketed escape
                    Str.TrimWhiteSpace(angles);
                    var AW = cm.Words.Feeds.FeedText(angles);
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Words.BasicNonterminals.QuotedText, AW) != 0)
                    {
                        var literalText = lexer.WordRawText(Wordings.FirstWn(AW));
                        for (var x = 1; x < Wide.Len(literalText.AsSpan()) - 1; x++)
                        {
                            var newToken = LptNew(cm, ValuesModule.CharacterLpt, nextTokenBeginsWord ? 1 : 0)!;
                            newToken.TokenChar = literalText[x];
                            if (!AddToken(newToken)) return false;
                            nextTokenBeginsWord = false;
                        }
                    }
                    else
                    {
                        int tot = 1, sgn = 1;
                        if (!MakeElement(tot, sgn, nextTokenBeginsWord)) return false;
                        cm.Values.ParsingNewElement = lp.LpElements[ec - 1];
                        cm.Values.ParsingNewElement.ElementName = AW;
                        var newToken = LptNew(cm, ValuesModule.ElementLpt, nextTokenBeginsWord ? 1 : 0)!;
                        if (!AddToken(newToken)) return false;
                        nextTokenBeginsWord = false;
                        angleEscapedPartsExist = true;
                    }
                    j = k - 1;
                }
        }
        {
            var toPos = new LpeNotationPos
            {
                Wn = Wordings.LastWn(NW),
                CharPos = Wide.Len(lexer.WordRawText(Wordings.LastWn(NW)).AsSpan()) - 1,
            };
            if (!CompileUnescaped(fromPos, toPos)) return false;
        }
        if (realNeeded) integerScaling = false;

        lp.NoLpTokens = tc;
        lp.NoLpElements = ec;
        if (lp.NoLpElements == 0)
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPWithoutElement", 1203),
                "a way to specify a kind of value must involve numbers",
                "so '10kg specifies a weight' is allowed, but not 'tonne " +
                "specifies a weight'.");
            return false;
        }
        if (lps.PartNpList is null && angleEscapedPartsExist)
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1210),
                "since the specification involves parts named in angle brackets " +
                "it must go on to give details such as 'with parts...'",
                "and it appears that it doesn't.");
            return false;
        }
        return true;
    }

    // Upstream's paragraph "Calculate the multipliers for packing the elements into a single integer".
    private static void CalculateMultipliers(LiteralPattern lp)
    {
        for (int i = lp.NoLpElements - 1, m = 1; i >= 0; i--)
        {
            var lpe = lp.LpElements[i];
            lpe.ElementMultiplier = m;
            m = unchecked(m * lpe.ElementRange);
        }
    }

    private static readonly ObjectAnnotation<Kind> CorrespondingKind = new(CoreModule.CorrespondingKindAnnot);

    // Upstream's paragraph "Work through parts text to assign names to the individual elements":
    // false if a problem means that the function should return the owner.
    private static bool WorkThroughParts(CompilerModule cm, LpSpecification lps, LiteralPattern lp, Kind? K)
    {
        var pm = cm.Problems;
        int i;
        ParseNode? p;
        for (i = 0, p = lps.PartNpList; i < lp.NoLpElements && p is not null; i++, p = p.Next)
        {
            var lpe = lp.LpElements[i];
            var sizeNeeded = false;
            if (Wordings.Empty(lpe.ElementName))
            {
                lpe.ElementName = Node.GetText(p);
            }
            else if (!cm.Words.Wordings.Match(lpe.ElementName, Node.GetText(p)))
            {
                LogInFull(cm, lps, lp, K, p);
                cm.Foundation.Log("Here, want %W have %W\n", lpe.ElementName, Node.GetText(p));
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1447),
                    "the part names after 'with' do not exactly match those named " +
                    "in the specification itself",
                    "as they must.");
            }
            else
            {
                sizeNeeded = true;
            }
            var O = Annotations.ReadInt(p, CoreModule.LpeOptionsAnnot);
            if ((O & AssertionsModule.OptionalLso) != 0) lpe.ElementOptional = 1;
            if ((O & AssertionsModule.PreambleOptionalLso) != 0)
            {
                lpe.ElementOptional = 1;
                lpe.PreambleOptional = 1;
            }
            if ((O & AssertionsModule.WithLeadingZerosLso) != 0) lpe.PrintWithLeadingZeros = 1;
            else if ((O & AssertionsModule.WithoutLeadingZerosLso) != 0) lpe.PrintWithLeadingZeros = 0;
            if ((O & AssertionsModule.BaseMaskLso) != 0) lpe.NumberBase = (O & AssertionsModule.BaseMaskLso) / AssertionsModule.BaseLso;
            else lpe.NumberBase = lp.NumberBase;
            if ((O & AssertionsModule.MinDigitsMaskLso) != 0)
                lpe.MinDigits = (O & AssertionsModule.MinDigitsMaskLso) / AssertionsModule.MinDigitsLso;
            if ((O & AssertionsModule.MaxDigitsMaskLso) != 0)
                lpe.MaxDigits = (O & AssertionsModule.MaxDigitsMaskLso) / AssertionsModule.MaxDigitsLso;
            if ((O & AssertionsModule.MaximumLso) != 0)
            {
                lpe.ElementOffset = Annotations.ReadInt(p, CoreModule.LpeMinAnnot);
                lpe.ElementRange = unchecked(Annotations.ReadInt(p, CoreModule.LpeMaxAnnot) - lpe.ElementOffset + 1);
                if ((O & AssertionsModule.MaxDigitsMaskLso) != 0)
                {
                    var n = unchecked(lpe.ElementOffset + lpe.ElementRange - 1);
                    for (var d = 1; d <= lpe.MaxDigits; d++) n = n / lpe.NumberBase;
                    if (n != 0)
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1474),
                            "the maximum value here is greater than would fit in the number of digits",
                            "so that it could not be written down.");
                }
            }
            else
            {
                if ((O & AssertionsModule.MaxDigitsMaskLso) != 0)
                {
                    var n = 1;
                    for (var d = 1; d <= lpe.MaxDigits; d++) n = unchecked(n * lpe.NumberBase);
                    lpe.ElementRange = n;
                }
            }
            if ((O & AssertionsModule.DigitsTextLso) != 0)
            {
                lpe.DigitsText = Str.New();
                cm.Foundation.WriteTo(lpe.DigitsText, "%W",
                    Wordings.OneWord(Annotations.ReadInt(p, CoreModule.LpeDigitsAnnot)));
                Str.DeleteFirstCharacter(lpe.DigitsText);
                Str.DeleteLastCharacter(lpe.DigitsText);
                if (Str.Len(lpe.DigitsText) != lpe.NumberBase)
                {
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1491),
                        "there are the wrong number of digits here",
                        "since we need one different digit character for each possible " +
                        "value, which will be 0 up to the number base minus 1.");
                }
                else
                {
                    // As upstream, the break leaves only the inner loop.
                    for (var a = 0; a < lpe.NumberBase; a++)
                        for (var b = 0; b < lpe.NumberBase; b++)
                            if (a != b &&
                                Str.GetAt(lpe.DigitsText, a) == Str.GetAt(lpe.DigitsText, b))
                            {
                                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1500),
                                    "the digits here contain duplicates",
                                    "and we need one different digit character for each possible " +
                                    "value, which will be 0 up to the number base minus 1.");
                                break;
                            }
                    for (var pos = 0; pos < Str.Len(lpe.DigitsText); pos++)
                    {
                        var ch = Str.GetAt(lpe.DigitsText, pos);
                        if (Characters.IsWhitespace(ch) || ch == ',' || ch == '[' || ch == ']')
                        {
                            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1511),
                                "the digits cannot include square brackets, commas or white space",
                                "such as spaces or tabs.");
                            break;
                        }
                    }
                }
            }
            if ((O & AssertionsModule.ValuesTextLso) != 0)
            {
                if ((O & AssertionsModule.WithLeadingZerosLso) != 0 ||
                    (O & AssertionsModule.WithoutLeadingZerosLso) != 0 ||
                    (O & AssertionsModule.MaximumLso) != 0 ||
                    (O & AssertionsModule.MaxDigitsMaskLso) != 0 ||
                    (O & AssertionsModule.BaseMaskLso) != 0)
                {
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1525),
                        "the list of values cannot be used with those other options",
                        "since number base, leading zeros and digits make no sense, " +
                        "and the range is determined by the number of items in the list.");
                }
                if ((O & AssertionsModule.DigitsTextLso) != 0 && (O & AssertionsModule.ValuesTextLso) != 0)
                {
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1531),
                        "you can't give both a digits text and a values text",
                        "since if the digits are determined then the values follow.");
                }
                var source = Str.New();
                cm.Foundation.WriteTo(source, "%W", Wordings.OneWord(Annotations.ReadInt(p, CoreModule.LpeValuesAnnot)));
                Str.DeleteFirstCharacter(source);
                Str.DeleteLastCharacter(source);
                lpe.Values = ParseValueSet(cm, source);
                if (lpe.Values is not null)
                {
                    lpe.ElementOffset = 1;
                    lpe.ElementRange = ElementValueCount(cm, lpe.Values);
                    lpe.PrintWithLeadingZeros = 0;
                    lpe.MinDigits = 1;
                    lpe.MaxDigits = 1;
                }
            }
            if ((O & AssertionsModule.KindLso) != 0)
            {
                lpe.CorrespondingTo = CorrespondingKind.Get(p);
            }

            if (sizeNeeded &&
                (O & (AssertionsModule.MaxDigitsMaskLso + AssertionsModule.MaximumLso + AssertionsModule.ValuesTextLso)) == 0)
            {
                if (i == 0) lpe.ElementRange = -1;
                else
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("...", 1556),
                        "this has a part with no indication of its possible range",
                        "that is, by saying '0 to N' or 'N digits' or giving a list " +
                        "of possible values.");
            }

            if (i == lp.NoLpElements - 1 && p.Next is not null)
            {
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPTooManyPartNames", 1563),
                    "this gives names for too many parts",
                    "that is, for more parts than there are in the pattern.");
                return false;
            }
            for (var j = 0; j < i; j++)
                if (cm.Words.Wordings.Match(lp.LpElements[i].ElementName, lp.LpElements[j].ElementName))
                    StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPRepeatedPartNames", 1570),
                        "this repeats a part name",
                        "that is, it uses the same name for two different parts " +
                        "of the pattern.");
        }
        if (i > 0 && i != lp.NoLpElements)
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_LPNotAllNamed", 1576),
                "you must supply names for all the parts",
                "if for any");
            return false;
        }
        return true;
    }

    // Upstream's paragraph "Log this literal pattern in full". Its first line logs the text
    // of whichever node p is current where the paragraph is used.
    private static void LogInFull(CompilerModule cm, LpSpecification lps, LiteralPattern lp, Kind? K, ParseNode? p)
    {
        var f = cm.Foundation;
        f.Log("Notation for kind %u\nSpecification: %W\n", K, Node.GetText(p));
        for (var pp = lps.PartNpList; pp is not null; pp = pp.Next)
        {
            f.Log("part: %W (%08x)\n", Node.GetText(pp), Annotations.ReadInt(pp, CoreModule.LpeOptionsAnnot));
        }
        for (int i = 0, ec = 0; i < lp.NoLpTokens; i++)
        {
            var lpt = lp.LpTokens[i];
            f.Log("Token %d ", i);
            if (lpt.NewWordAt != 0) f.Log("(starts word) ");
            switch (lpt.LptType)
            {
                case ValuesModule.WordLpt: f.Log("word %+W\n", Wordings.OneWord(lpt.TokenWn)); break;
                case ValuesModule.CharacterLpt: f.Log("char %c\n", (int)lpt.TokenChar); break;
                case ValuesModule.ElementLpt:
                    {
                        f.Log("element ");
                        var lpe = lp.LpElements[ec];
                        f.Log("(%d) ", lpe.ElementIndex);
                        if (Wordings.Empty(lpe.ElementName)) f.Log("(nameless) ");
                        else f.Log("%W ", lpe.ElementName);
                        if (lpe.MinDigits == lpe.MaxDigits) f.Log("%d digit(s) ", lpe.MinDigits);
                        else if (lpe.MinDigits > 1 || lpe.MaxDigits < 1000000)
                            f.Log("%d to %d digits ", lpe.MinDigits, lpe.MaxDigits);
                        if (lpe.PrintWithLeadingZeros != 0) f.Log("printed with leading zeros ");
                        if (lpe.ElementRange >= 0)
                        {
                            f.Log("range %d to %d ",
                                lpe.ElementOffset, unchecked(lpe.ElementOffset + lpe.ElementRange - 1));
                            if (lpe.ElementOffset != 0)
                                f.Log("stored as %d to %d ", 0, lpe.ElementRange - 1);
                        }
                        else f.Log("range unlimited ");
                        f.Log("(base %d) ", lpe.NumberBase);
                        if (Str.Len(lpe.DigitsText) > 0) f.Log("(digits %S) ", lpe.DigitsText);
                        if (lpe.Values is not null)
                        {
                            f.Log("(values ");
                            LogElementValueSet(cm, lpe.Values);
                            f.Log(") ");
                        }
                        f.Log("= %u ", lpe.CorrespondingTo);
                        f.Log("- multiplier %d\n", lpe.ElementMultiplier);
                        ec++;
                        break;
                    }
            }
        }
        f.Log("\n");
    }

    public static LiteralPatternName? NewLpn(CompilerModule cm, Wording W, LiteralPatternName? existing)
    {
        if (cm.Words.Preform.PreformLookaheadMode) return null;
        var lpn = cm.Foundation.Memory.Create<LiteralPatternName>();
        cm.Foundation.LogIf(ValuesModule.LiteralNotationsDa, "New LP 'in ...' name: %W\n", W);
        lpn.NotationName = W;
        lpn.CanUseThisLp = null;
        lpn.Next = null;
        lpn.NextWithRp = null;
        if (existing is not null)
        {
            while (existing is not null && existing.Next is not null) existing = existing.Next;
            existing!.Next = lpn;
        }
        return lpn;
    }

    public static void DefineNamedPhrases(CompilerModule cm)
    {
        var f = cm.Foundation;
        var feeds = cm.Words.Feeds;
        foreach (var lpn in f.Memory.LoopOver<LiteralPatternName>())
            lpn.LpnCompiledAlready = 0;
        foreach (var lpn in f.Memory.LoopOver<LiteralPatternName>())
        {
            if (Wordings.Nonempty(lpn.NotationName))
            {
                for (var lpn2 = lpn; lpn2 is not null; lpn2 = lpn2.Next)
                    if (lpn2.LpnCompiledAlready == 0)
                    {
                        // Compile the printing phrase for this and perhaps subsequent LPs
                        var K = lpn2.CanUseThisLp!.KindSpecified;
                        f.LogIf(ValuesModule.LiteralNotationsDa, "Inventing printing phrase:\n");
                        var preamble = Str.New();
                        f.WriteTo(preamble, "To say ( val - %u ) %W", K, lpn.NotationName);

                        var id = feeds.Begin();
                        feeds.FeedText(preamble);
                        f.LogIf(ValuesModule.LiteralNotationsDa, "%S:\n", preamble);
                        var XW = feeds.End(id);
                        Sentences.MakeNode(Task.SyntaxTree(cm)!, XW, ':');

                        id = feeds.Begin();
                        var printRuleBuff = Str.New();
                        f.WriteTo(printRuleBuff, " (- {-printing-routine:%u}({val}, %d); -)", K, lpn.AllocationId + 1);
                        feeds.FeedText(printRuleBuff);
                        f.LogIf(ValuesModule.LiteralNotationsDa, "\t%S\n", printRuleBuff);
                        XW = feeds.End(id);
                        Sentences.MakeNode(Task.SyntaxTree(cm)!, XW, '.');

                        for (var lpn3 = lpn2; lpn3 is not null; lpn3 = lpn3.Next)
                            if (KindsOps.Eq(K, lpn3.CanUseThisLp!.KindSpecified))
                                lpn3.LpnCompiledAlready = 1;
                        f.LogIf(ValuesModule.LiteralNotationsDa, "\n");
                    }
            }
        }
        ImperativeSubtrees.AcceptAll(cm);
    }

    public static void DefinePackingPhrases(CompilerModule cm, LiteralPattern? lp, Kind? K)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var feeds = cm.Words.Feeds;
        f.LogIf(ValuesModule.LiteralNotationsDa, "Inventing packing phrases:\n");
        // Define phrases to convert from a packed value to individual parts
        for (var i = 0; i < lp!.NoLpElements; i++)
        {
            var lpe = lp.LpElements[i];

            var id = feeds.Begin();
            var preamble = Str.New();
            f.WriteTo(preamble, "To decide which %u is %W part of ( full - %u ) ",
                lpe.CorrespondingTo, lpe.ElementName, K);
            feeds.FeedText(preamble);
            f.LogIf(ValuesModule.LiteralNotationsDa, "%S:\n", preamble);
            var XW = feeds.End(id);
            Sentences.MakeNode(Task.SyntaxTree(cm)!, XW, ':');

            id = feeds.Begin();
            var printRuleBuff = Str.New();
            f.WriteTo(printRuleBuff, " (- ");
            var offsetAddition = Str.New();
            if (KindsFloatingPoint.UsesFloatingPoint(km, lpe.CorrespondingTo))
            {
                f.WriteTo(printRuleBuff, "NUMBER_TY_to_REAL_NUMBER_TY(");
            }
            if (lpe.ElementOffset != 0)
                f.WriteTo(offsetAddition, " + %d", lpe.ElementOffset);
            if (i == 0)
                f.WriteTo(printRuleBuff, "({full}/%d%S)",
                    lpe.ElementMultiplier, offsetAddition);
            else if (lpe.ElementMultiplier > 1)
                f.WriteTo(printRuleBuff, "(({full}/%d)%%%d%S)",
                    lpe.ElementMultiplier, lpe.ElementRange, offsetAddition);
            else
                f.WriteTo(printRuleBuff, "({full}%%%d%S)",
                    lpe.ElementRange, offsetAddition);
            if (KindsFloatingPoint.UsesFloatingPoint(km, lpe.CorrespondingTo))
            {
                f.WriteTo(printRuleBuff, ")");
            }
            f.WriteTo(printRuleBuff, " -) ");
            feeds.FeedText(printRuleBuff);
            f.LogIf(ValuesModule.LiteralNotationsDa, "\t%S\n", printRuleBuff);
            XW = feeds.End(id);
            if (cm.Words.Wordings.PhrasualLength(XW) >= AssertionsModule.MaxWordsPerPhrase + 5)
                IssueOverlyLongPartNames(cm);
            else
                Sentences.MakeNode(Task.SyntaxTree(cm)!, XW, '.');
        }
        // Define a phrase to convert from numerical parts to a packed value
        if (lp.NoLpElements > 0)
        {
            var id = feeds.Begin();
            var preamble = Str.New();
            f.WriteTo(preamble, "To decide which %u is %u with ", K, K);
            for (var i = 0; i < lp.NoLpElements; i++)
            {
                var lpe = lp.LpElements[i];
                f.WriteTo(preamble, "%W part ( part%d - %u ) ",
                    lpe.ElementName, i, lpe.CorrespondingTo);
            }
            feeds.FeedText(preamble);
            f.LogIf(ValuesModule.LiteralNotationsDa, "%S:\n", preamble);
            var XW = feeds.End(id);
            if (cm.Words.Wordings.PhrasualLength(XW) >= AssertionsModule.MaxWordsPerPhrase + 5)
            {
                IssueOverlyLongPartNames(cm);
            }
            else
            {
                Sentences.MakeNode(Task.SyntaxTree(cm)!, XW, ':');
                id = feeds.Begin();
                var printRuleBuff = Str.New();
                f.WriteTo(printRuleBuff, " (- (");
                for (var i = 0; i < lp.NoLpElements; i++)
                {
                    if (i > 0) f.WriteTo(printRuleBuff, " + ");
                    var lpe = lp.LpElements[i];
                    if (lpe.ElementMultiplier != 1)
                        f.WriteTo(printRuleBuff, "%d*", lpe.ElementMultiplier);
                    if (lpe.ElementRange >= 1)
                    {
                        f.WriteTo(printRuleBuff, "(");
                    }
                    if (lpe.ElementOffset != 0)
                        f.WriteTo(printRuleBuff, "(");
                    if (KindsFloatingPoint.UsesFloatingPoint(km, lpe.CorrespondingTo))
                    {
                        f.WriteTo(printRuleBuff, "REAL_NUMBER_TY_to_NUMBER_TY(");
                    }
                    f.WriteTo(printRuleBuff, "{part%d}", i);
                    if (KindsFloatingPoint.UsesFloatingPoint(km, lpe.CorrespondingTo))
                    {
                        f.WriteTo(printRuleBuff, ")");
                    }
                    if (lpe.ElementOffset != 0)
                        f.WriteTo(printRuleBuff, " - %d)", lpe.ElementOffset);
                    if (lpe.ElementRange >= 1)
                    {
                        f.WriteTo(printRuleBuff, " %% %d)", lpe.ElementRange);
                    }
                }
                f.WriteTo(printRuleBuff, ") -) ");
                feeds.FeedText(printRuleBuff);
                XW = feeds.End(id);
                f.LogIf(ValuesModule.LiteralNotationsDa, "\t%S\n", printRuleBuff);
                Sentences.MakeNode(Task.SyntaxTree(cm)!, XW, '.');
            }
        }
        ImperativeSubtrees.AcceptAll(cm);
        f.LogIf(ValuesModule.LiteralNotationsDa, "\n");
    }

    private static void IssueOverlyLongPartNames(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_LPPartNamesTooLong", 1878),
            "the names for these parts are too long",
            "and will have to be cut down.");

    public static void AddLiteralPattern(CompilerModule cm, Kind? K, LiteralPattern? lp)
    {
        if (K is null) InternalErrorException.Raise("can't add LP to null kind", "inform7/values-module/Chapter 3/Literal Patterns.w", 1890);
        K!.Construct.WaysToWriteLiterals =
            ListAdd(cm, (LiteralPattern?)K.Construct.WaysToWriteLiterals, lp,
                KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, lp!.KindSpecified) ? 1 : 0);
    }

    public static LiteralPattern? ListOfLiteralForms(CompilerModule cm, Kind? K)
    {
        if (K is null) return null;
        return (LiteralPattern?)K.Construct.WaysToWriteLiterals;
    }

    public static LiteralPatternElementValueSet? ParseValueSet(CompilerModule cm, TextStream? src)
    {
        var set = cm.Foundation.Memory.Create<LiteralPatternElementValueSet>();
        set.Source = Str.Duplicate(src);
        set.Extent = 0;
        var capacity = 4;
        set.Values = NewPairs(capacity);
        var err = false;
        var term = Str.New();

        // Upstream's paragraph "Complete term"
        void CompleteTerm()
        {
            if (Str.Len(term) > 0)
            {
                if (set.Extent >= capacity)
                {
                    var oldValues = set.Values!;
                    capacity = 4 * capacity;
                    set.Values = NewPairs(capacity);
                    for (var k = 0; k < set.Extent; k++) set.Values[k] = oldValues[k];
                }
                set.Values![set.Extent].ValueEquivalent = set.Extent;
                set.Values[set.Extent].TextEquivalent = Str.Duplicate(term);
                set.Extent++;
                Str.Clear(term);
            }
        }

        for (int i = 0, state = 1; i < Str.Len(src); i++)
        {
            var c = Str.GetAt(src, i);
            switch (state)
            {
                case 1: // waiting for term
                    if (Characters.IsWhitespace(c)) break;
                    if (c == ',') { err = true; break; }
                    Streams.PutC(c, term);
                    state = 2;
                    break;
                case 2: // reading term
                    if (Characters.IsWhitespace(c)) { CompleteTerm(); state = 3; break; }
                    if (c == ',') { CompleteTerm(); state = 1; break; }
                    Streams.PutC(c, term);
                    break;
                case 3: // waiting for comma
                    if (Characters.IsWhitespace(c)) break;
                    if (c == ',') { state = 1; break; }
                    err = true;
                    Streams.PutC(c, term);
                    state = 2;
                    break;
            }
        }
        CompleteTerm();
        if (err)
        {
            var pm = cm.Problems;
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("...", 1945));
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteStream(pm, 2, src);
            PM.IssueProblemSegment(pm,
                "In the sentence %1, I am unable to work out the set of values '%2', " +
                "which should be a comma-separated list.");
            PM.IssueProblemEnd(pm);
        }
        // qsort over the first set->extent entries, as the reference platform carries it out
        var sorted = new LiteralPatternElementValuePair[set.Extent];
        Array.Copy(set.Values!, sorted, set.Extent);
        QSort.Sort(sorted, (a, b) => CompareValueTexts(cm, a, b));
        Array.Copy(sorted, set.Values!, set.Extent);
        return set;
    }

    private static LiteralPatternElementValuePair[] NewPairs(int capacity)
    {
        var pairs = new LiteralPatternElementValuePair[capacity];
        for (var i = 0; i < capacity; i++)
            pairs[i] = new LiteralPatternElementValuePair { ValueEquivalent = -1, TextEquivalent = null };
        return pairs;
    }

    public static int CompareValueTexts(CompilerModule cm, object? res1, object? res2)
    {
        var e1 = (LiteralPatternElementValuePair)res1!;
        var e2 = (LiteralPatternElementValuePair)res2!;
        var d = Str.Len(e2.TextEquivalent) - Str.Len(e1.TextEquivalent);
        if (d != 0) return d;
        return Str.Cmp(e1.TextEquivalent, e2.TextEquivalent);
    }

    public static int ElementValueCount(CompilerModule cm, LiteralPatternElementValueSet? set)
    {
        if (set is not null) return set.Extent;
        return 0;
    }

    public static TextStream? ElementValueText(CompilerModule cm, LiteralPatternElementValueSet? set, int val)
    {
        if (set is not null && val >= 0 && val < set.Extent) return set.Values![val].TextEquivalent;
        return null;
    }

    public static int ElementValueEquivalent(CompilerModule cm, LiteralPatternElementValueSet? set, int val)
    {
        if (set is not null && val >= 0 && val < set.Extent) return set.Values![val].ValueEquivalent;
        return -1;
    }

    public static void LogElementValueSet(CompilerModule cm, LiteralPatternElementValueSet? set)
    {
        var f = cm.Foundation;
        for (var i = 0; i < set!.Extent; i++)
        {
            if (i > 0) f.Log(", ");
            f.Log("%d = <%S>", set.Values![i].ValueEquivalent, set.Values[i].TextEquivalent);
        }
    }

    public static void AfterPass1(CompilerModule cm)
    {
        var pm = cm.Problems;
        foreach (var lp in cm.Foundation.Memory.LoopOver<LiteralPattern>())
            for (var i = 0; i < lp.NoLpElements; i++)
            {
                cm.Syntax.CurrentSentence = lp.WhereSpecified;
                var lpe = lp.LpElements[i];
                var K = lpe.CorrespondingTo;
                if (K is not null)
                {
                    if (KindsBehaviour.IsQuasinumerical(cm.Kinds, K)) continue;
                    if (RTKindConstructors.IsNonstandardEnumeration(cm, K) != 0)
                    {
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("...", 2032));
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        PM.QuoteWording(pm, 2, lpe.ElementName);
                        CoreProblems.QuoteKind(cm, 3, K);
                        PM.IssueProblemSegment(pm,
                            "In the sentence %1, you say that values of '%2' " +
                            "should correspond to the kind '%3', but the values of " +
                            "that kind are not enumerated in the standard 1, 2, 3, ... way.");
                        PM.IssueProblemEnd(pm);
                        continue;
                    }
                    if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K))
                    {
                        var size = RTKindConstructors.EnumerationSize(cm, K);
                        if (lpe.ElementRange == -1)
                        {
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("...", 2046));
                            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            PM.QuoteWording(pm, 2, lpe.ElementName);
                            CoreProblems.QuoteKind(cm, 3, K);
                            PM.QuoteNumber(pm, 4, size);
                            PM.IssueProblemSegment(pm,
                                "In the sentence %1, you say that values of '%2' " +
                                "should correspond to the kind '%3', but that has " +
                                "only %4 value(s), whereas '%2' is unlimited in size.");
                            PM.IssueProblemEnd(pm);
                            continue;
                        }
                        if (size != lpe.ElementRange)
                        {
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("...", 2059));
                            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            PM.QuoteWording(pm, 2, lpe.ElementName);
                            CoreProblems.QuoteKind(cm, 3, K);
                            PM.QuoteNumber(pm, 4, size);
                            PM.QuoteNumber(pm, 5, lpe.ElementRange);
                            PM.IssueProblemSegment(pm,
                                "In the sentence %1, you say that values of '%2' " +
                                "should correspond to the kind '%3', but that has " +
                                "%4 not %5 value(s). They must correspond exactly in extent.");
                            PM.IssueProblemEnd(pm);
                            continue;
                        }
                        continue;
                    }
                }
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("...", 2075));
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                PM.QuoteWording(pm, 2, lpe.ElementName);
                CoreProblems.QuoteKind(cm, 3, K);
                PM.IssueProblemSegment(pm,
                    "In the sentence %1, you say that values of '%2' " +
                    "should correspond to the kind '%3', but this doesn't make " +
                    "sense since it is not numerical and nor is it an enumeration.");
                PM.IssueProblemEnd(pm);
            }
    }
}
