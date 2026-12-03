// Ported from Inform 7, values module: Chapter 3/Literal Real Numbers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int Pow10Range = 8; // POW10_RANGE
    public int ENotationProblemIssued; // e_notation_problem_issued
    public int PromotingReals; // promoting_reals
}

public sealed partial class ValuesNonterminals
{
    private int SLiteralRealNumberC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Rvalues.FromIEEE754(cm, 0x40490FDB, w); break;
            case 1: xp = Rvalues.FromIEEE754(cm, 0x402DF854, w); break;
            case 2: xp = Rvalues.FromIEEE754(cm, 0x7F800000, w); break;
            case 3: xp = Rvalues.FromIEEE754(cm, 0xFF800000, w); break;
            case 4: xp = Rvalues.FromIEEE754(cm, unchecked((uint)r[1]), w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LiteralRealInDigitsR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var lexer = cm.Words.Lexer;
        if (Wordings.Length(w) != 1 && Wordings.Length(w) != 3) return 0;
        var p = lexer.WordRawText(Wordings.FirstWn(w));
        if (!p.IsNull)
        {
            int expo = 0;
            double intv = 0, fracv = 0;
            int expocount = 0, intcount = 0, fraccount = 0;
            var signbit = 0;
            var distinctive = false; // as a floating-point rather than integer number

            var i = 0;
            // Parse a sign
            if (p[i] == '-') { signbit = 1; i++; }
            else if (p[i] == '+') { signbit = 0; i++; }
            // Parse an integer part
            while (Characters.IsDigit(p[i]))
            {
                intv = 10.0 * intv + (p[i] - '0');
                intcount++;
                i++;
            }
            // Parse a fractional part
            if (p[i] == '.')
            {
                distinctive = true;
                i++;
                var fracpow = 1.0;
                while (Characters.IsDigit(p[i]))
                {
                    fracpow *= 0.1;
                    fracv = fracv + fracpow * (p[i] - '0');
                    fraccount++;
                    i++;
                }
            }
            if (intcount + fraccount > 0)
            {
                if (Wordings.Length(w) > 1 || p[i] != 0)
                {
                    // Parse an exponent
                    var q = p + i;
                    var eNotationUsed = false;
                    if (Wordings.Length(w) > 1)
                    {
                        if (q[0] != 0) return 0;
                        q = lexer.WordRawText(Wordings.FirstWn(w) + 1);
                        if (!(LiteralReals.Ismultiplicationsign(cm, q[0]) != 0 && q[1] == 0)) return 0;
                        q = lexer.WordRawText(Wordings.FirstWn(w) + 2);
                    }
                    else
                    {
                        if (fraccount > 0 && (q[0] == 'e' || q[0] == 'E')) eNotationUsed = true;
                        else if (LiteralReals.Ismultiplicationsign(cm, q[0]) == 0) return 0;
                        q += 1;
                    }
                    if (eNotationUsed)
                    {
                        i = 0;
                    }
                    else
                    {
                        if (!(q[0] == '1' && q[1] == '0' && q[2] == '^')) return 0;
                        i = 3;
                    }
                    var exposign = 0;
                    if (q[i] == '+') i++;
                    else if (q[i] == '-') { exposign = 1; i++; }
                    while (Characters.IsDigit(q[i]))
                    {
                        expo = unchecked(10 * expo + (int)(q[i] - '0'));
                        expocount++;
                        i++;
                    }
                    if (q[i] != 0) return 0;
                    if (expocount == 0) return 0;
                    if (exposign != 0) expo = unchecked(-expo);
                    distinctive = true;
                    if (eNotationUsed && cm.Core.GlobalCompilationSettings.AllowEngineeringNotation == 0)
                        LiteralReals.WrongNotation(cm, w);
                }
                if (distinctive || LiteralReals.Promote(cm) != 0)
                {
                    x = LiteralReals.ConstructFloat(cm, signbit, intv, fracv, expo);
                    return 1;
                }
            }
        }
        return 0;
    }
}

public static partial class LiteralReals
{
    private const string SourceFile = "inform7/values-module/Chapter 3/Literal Real Numbers.w";

    public static int Ismultiplicationsign(CompilerModule cm, uint c)
    {
        if (c == 'x' || c == '*') return 1;
        return 0;
    }

    public static int ConstructFloat(CompilerModule cm, int signbit, double intv, double fracv, int expo)
    {
        var absval = (intv + fracv) * TenToThe(cm, expo);
        var sign = signbit != 0 ? unchecked((int)0x80000000) : 0x0;

        cm.Values.LatestConstructedReal = absval;
        if (signbit != 0) cm.Values.LatestConstructedReal = -absval;

        if (double.IsInfinity(absval)) return sign | 0x7f800000;
        if (double.IsNaN(absval)) return sign | 0x7fc00000;

        var mant = Frexp(absval, out expo);
        // Normalize mantissa to be in the range [1.0, 2.0)
        if (0.5 <= mant && mant < 1.0)
        {
            mant *= 2.0;
            expo--;
        }
        else if (mant == 0.0)
        {
            expo = 0;
        }
        else
        {
            return sign | 0x7f800000;
        }

        if (expo >= 128) return sign | 0x7f800000;
        if (expo < -126)
        {
            // Denormalize mantissa
            mant = Math.ScaleB(mant, 126 + expo);
            expo = 0;
        }
        else if (!(expo == 0 && mant == 0.0))
        {
            // Normalize mantissa
            expo += 127;
            mant -= 1.0;
        }

        // Round mantissa to 23 bits
        var fbits = (int)((mant * 8388608.0) + 0.5);
        if ((fbits >> 23) != 0)
        {
            fbits = 0;
            expo++;
            if (expo >= 255) return sign | 0x7f800000;
        }

        return sign | unchecked(expo << 23) | fbits;
    }

    /// <summary>C's <c>frexp</c>, as the reference platform's C library computes it.</summary>
    private static double Frexp(double x, out int e)
    {
        e = 0;
        if (x == 0.0 || double.IsNaN(x) || double.IsInfinity(x)) return x;
        var bits = BitConverter.DoubleToInt64Bits(x);
        var exp = (int)((bits >> 52) & 0x7FF);
        if (exp == 0)
        {
            // A subnormal number: scale it into the normal range first
            x *= 18014398509481984.0; // 2^54
            bits = BitConverter.DoubleToInt64Bits(x);
            exp = (int)((bits >> 52) & 0x7FF) - 54;
        }
        e = exp - 1022;
        bits = (bits & ~(0x7FFL << 52)) | (1022L << 52);
        return BitConverter.Int64BitsToDouble(bits);
    }

    private static readonly double[] Powers =
    [
        0.00000001, 0.0000001, 0.000001, 0.00001, 0.0001, 0.001, 0.01, 0.1,
        1.0,
        10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0,
    ];

    public static double TenToThe(CompilerModule cm, int expo)
    {
        var res = 1.0;
        if (expo < 0)
            for (; expo < -ValuesModule.Pow10Range; expo += ValuesModule.Pow10Range)
                res *= Powers[0];
        else
            for (; expo > ValuesModule.Pow10Range; expo -= ValuesModule.Pow10Range)
                res *= Powers[ValuesModule.Pow10Range * 2];
        return res * Powers[ValuesModule.Pow10Range + expo];
    }

    public static void WrongNotation(CompilerModule cm, Wording W)
    {
        if (cm.Values.ENotationProblemIssued == 0)
        {
            cm.Values.ENotationProblemIssued = 1;
            var pm = cm.Problems;
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, W);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_WantonEngineering", SourceFile, 216));
            PM.IssueProblemSegment(pm,
                "In %1, you write '%2', which looks to me like the engineering " +
                "notation for a real number - I'm guessing that the 'e' means " +
                "exponent, so for example, 1E+6 means 1000000. Inform writes " +
                "numbers like this as 1 x 10^6, or if you prefer 1.0 x 10^6; " +
                "or you can use a multiplication sign instead of the 'x'.");
            PM.IssueProblemEnd(pm);
        }
    }

    public static int Promote(CompilerModule cm) => cm.Values.PromotingReals;

    public static ParseNode? PromoteNumberIfNecessary(CompilerModule cm, ParseNode? value, Kind? to)
    {
        var s = cm.Values.PromotingReals;
        cm.Values.PromotingReals = 1;
        var from = Specifications.ToKind(cm, value);
        if (KindsOps.Eq(from, cm.Kinds.KNumber) && KindsOps.Eq(to, cm.Kinds.KRealNumber))
        {
            var W = Node.GetText(value);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteralRealNumber, W) != 0)
                value = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        }
        cm.Values.PromotingReals = s;
        return value;
    }
}
