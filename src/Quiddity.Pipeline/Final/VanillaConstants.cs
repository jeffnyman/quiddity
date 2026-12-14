// Ported from Inform 7, inter/final-module: Chapter 2/Vanilla Constants.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>A constant set equal to a text literal, whose declaration is deferred (upstream's <c>text_literal_holder</c>).</summary>
public sealed class TextLiteralHolder
{
    public TextStream? LiteralContent { get; init; }
    public required InterSymbol ConName { get; init; }
}

/// <summary>
/// How Vanilla handles constants, including literal texts, lists and arrays
/// (upstream's <c>VanillaConstants::</c>).
/// </summary>
public static class VanillaConstants
{
    public static void Constant(CodeGeneration gen, InterTreeNode P)
    {
        var conName = InterSymbolsTable.SymbolFromIdAtNode(P, ConstantInstruction.DefnConstIfld);
        if (conName is null)
        {
            InternalErrorException.Raise("no constant", "inter/final-module/Chapter 2/Vanilla Constants.w", 13);
            return;
        }
        if (InterSymbol.IsMetadataKey(conName)) return;
        var S = InterSymbol.Identifier(conName);
        if (SymbolAnnotation.GetB(conName, SymbolAnnotation.FakeActionIann))
        {
            // Declare this constant as a fake action name
            var fa = Str.Duplicate(InterSymbol.Identifier(conName));
            Str.DeleteFirstCharacter(fa);
            Str.DeleteFirstCharacter(fa);
            Generators.NewAction(gen, fa, false, 4096 + gen.FakeActionCount++);
        }
        else if (Str.PrefixEq(S, Str.Literal("##"), 2))
        {
            // Declare this constant as an action name
            var fa = Str.Duplicate(InterSymbol.Identifier(conName));
            Str.DeleteFirstCharacter(fa);
            Str.DeleteFirstCharacter(fa);
            Generators.NewAction(gen, fa, true, gen.TrueActionCount++);
            gen.Actions.Add(fa);
        }
        else if (LargeScale.IsVeneerSymbol(conName))
        {
            // Ignore this constant as part of the veneer
        }
        else if (SymbolAnnotation.GetB(conName, SymbolAnnotation.ObjectIann))
        {
            Generators.PseudoObject(gen, InterSymbol.Trans(conName));
        }
        else if (Str.EqWideString(InterSymbol.Identifier(conName), "UUID_ARRAY"))
        {
            DeclareUuidArray(gen, P);
        }
        else
        {
            var format = ConstantInstruction.ListFormat(P);
            switch (format)
            {
                case ConstantInstruction.ConstListFormatNone:
                    {
                        // Declare this as an explicit constant
                        var val = ConstantInstruction.Constant(P);
                        if (InterValuePairs.IsText(val))
                        {
                            var text = InterValuePairs.ToText(Inode.Tree(P)!, val);
                            DeferDeclaringLiteralText(gen, text, conName);
                        }
                        else
                        {
                            Generators.DeclareConstant(gen, conName, Generators.DataGdcform, null);
                        }
                        break;
                    }
                case ConstantInstruction.ConstListFormatSum:
                case ConstantInstruction.ConstListFormatProduct:
                case ConstantInstruction.ConstListFormatDifference:
                case ConstantInstruction.ConstListFormatQuotient:
                    Generators.DeclareConstant(gen, conName, Generators.ComputedGdcform, null);
                    break;
                default:
                    if (ConstantInstruction.IsAGenuineListFormat(format))
                    {
                        DeclareListConstant(gen, P, conName);
                        break;
                    }
                    InternalErrorException.Raise("ungenerated constant format", "inter/final-module/Chapter 2/Vanilla Constants.w", 37);
                    break;
            }
        }
    }

    private static void DeclareUuidArray(CodeGeneration gen, InterTreeNode P)
    {
        var f = gen.Module.Foundation;
        var val = ConstantInstruction.Constant(P);
        var S = InterValuePairs.ToText(Inode.Tree(P)!, val);
        var saved = new StrongBox<SegmentationPos>();
        var content = Str.New();
        var length = Str.New();
        f.WriteTo(content, "UUID://");
        for (int i = 0, L = Str.Len(S); i < L; i++)
            f.WriteTo(content, "%c", Characters.ToUpper(Str.GetAt(S, i)));
        f.WriteTo(content, "//");
        f.WriteTo(length, "%d", Str.Len(content));

        Generators.BeginArray(gen, Str.Literal("UUID_ARRAY"), null, null, Generators.ByteArrayFormat, -1, saved);
        Generators.ArrayEntry(gen, length, Generators.ByteArrayFormat);
        for (var i = 0; i < Str.Len(content); i++)
        {
            var ch = Str.New();
            f.WriteTo(ch, "'%c'", Str.GetAt(content, i));
            Generators.ArrayEntry(gen, ch, Generators.ByteArrayFormat);
        }
        Generators.EndArray(gen, Generators.ByteArrayFormat, -1, saved);
    }

    /// <summary>
    /// A list constant: one of the four sorts of array (byte or word entries, with or
    /// without a leading count). An array with a single entry giving its extent is
    /// that many blank entries.
    /// </summary>
    private static void DeclareListConstant(CodeGeneration gen, InterTreeNode P, InterSymbol conName)
    {
        int format;
        var lf = ConstantInstruction.ListFormat(P);
        if (ConstantInstruction.IsAByteFormat(lf))
            format = ConstantInstruction.IsABoundedFormat(lf) ? Generators.BufferArrayFormat : Generators.ByteArrayFormat;
        else
            format = ConstantInstruction.IsABoundedFormat(lf) ? Generators.TableArrayFormat : Generators.WordArrayFormat;

        var zeroCount = -1;
        var entryCount = ConstantInstruction.ListLen(P);
        if (ConstantInstruction.IsAByExtentFormat(lf))
        {
            var val = ConstantInstruction.ListEntry(P, 0);
            zeroCount = unchecked((int)ConstantInstruction.Evaluate(InterPackage.ScopeOf(P), val));
        }

        var saved = new StrongBox<SegmentationPos>();
        if (Generators.BeginArray(gen, InterSymbol.Trans(conName), conName, P, format, zeroCount, saved))
        {
            if (zeroCount == -1)
            {
                for (var i = 0; i < entryCount; i++)
                {
                    var entry = Str.New();
                    CodeGen.SelectTemporary(gen, entry);
                    CodeGen.Pair(gen, P, ConstantInstruction.ListEntry(P, i));
                    CodeGen.DeselectTemporary(gen);
                    Generators.ArrayEntry(gen, entry, format);
                }
            }
            Generators.EndArray(gen, format, zeroCount, saved);
        }
    }

    /// <summary>
    /// Writes the value of a constant, for generators to use when declaring one; this
    /// assumes the usual arithmetic operators and brackets can be used in literals.
    /// </summary>
    public static void DefinitionValue(CodeGeneration gen, int form, InterSymbol conName, TextStream? val)
    {
        var f = gen.Module.Foundation;
        var P = conName.DefinitionNode;
        var OUT = CodeGen.Current(gen);
        switch (form)
        {
            case Generators.RawGdcform:
                if (Str.Len(val) > 0) f.WriteTo(OUT, "%S", val);
                else Generators.CompileLiteralNumber(gen, 1, false);
                break;
            case Generators.MangledGdcform:
                if (Str.Len(val) > 0) Generators.Mangle(gen, OUT, val);
                else Generators.CompileLiteralNumber(gen, 1, false);
                break;
            case Generators.DataGdcform:
                CodeGen.Pair(gen, P, ConstantInstruction.Constant(P));
                break;
            case Generators.ComputedGdcform:
                {
                    f.WriteTo(OUT, "(");
                    for (var i = 0; i < ConstantInstruction.ListLen(P); i++)
                    {
                        if (i > 0)
                        {
                            switch (ConstantInstruction.ListFormat(P))
                            {
                                case ConstantInstruction.ConstListFormatSum: f.WriteTo(OUT, " + "); break;
                                case ConstantInstruction.ConstListFormatProduct: f.WriteTo(OUT, " * "); break;
                                case ConstantInstruction.ConstListFormatDifference: f.WriteTo(OUT, " - "); break;
                                case ConstantInstruction.ConstListFormatQuotient: f.WriteTo(OUT, " / "); break;
                            }
                        }
                        var operand = ConstantInstruction.ListEntry(P, i);
                        var bracket = !(InterValuePairs.IsNumber(operand) || InterValuePairs.IsSymbolic(operand));
                        if (bracket) f.WriteTo(OUT, "(");
                        CodeGen.Pair(gen, P, operand);
                        if (bracket) f.WriteTo(OUT, ")");
                    }
                    f.WriteTo(OUT, ")");
                    break;
                }
            case Generators.LiteralTextGdcform:
                Generators.CompileLiteralText(gen, val, false);
                break;
        }
    }

    public static void DeferDeclaringLiteralText(CodeGeneration gen, TextStream? S, InterSymbol conName) =>
        gen.TextLiterals.Add(new TextLiteralHolder { LiteralContent = S, ConName = conName });

    /// <summary>
    /// Declares the deferred text literals in alphabetical order (case-sensitive, by code
    /// point), sorting as upstream's <c>qsort</c> does: equal texts keep their tree order.
    /// </summary>
    public static void DeclareTextLiterals(CodeGeneration gen)
    {
        if (gen.TextLiterals.Count == 0) return;
        var sorted = gen.TextLiterals.ToArray();
        QSort.Sort(sorted, CompareTlh);
        foreach (var tlh in sorted)
            Generators.DeclareConstant(gen, tlh.ConName, Generators.LiteralTextGdcform, tlh.LiteralContent);
    }

    public static int CompareTlh(TextLiteralHolder? e1, TextLiteralHolder? e2)
    {
        if (e1 is null || e2 is null) InternalErrorException.Raise("Disaster while sorting text literals", "inter/final-module/Chapter 2/Vanilla Constants.w", 257);
        return Str.Cmp(e1!.LiteralContent, e2!.LiteralContent);
    }

    // ------------------------------------------------------------------------
    // Real numbers

    /// <summary>
    /// The IEEE-754 single-precision encoding of a real number written in Inter
    /// notation (adapted upstream from Andrew Plotkin's additions to Inform 6).
    /// </summary>
    public static uint TextualRealToUint32(FoundationModule f, TextStream? T)
    {
        var at = 0;
        var lookahead = Str.GetAt(T, at++);
        int expo = 0;
        double intv = 0, fracv = 0;
        int expocount = 0, intcount = 0, fraccount = 0, signbit = 0;
        if (lookahead == '-')
        {
            signbit = 1;
            lookahead = Str.GetAt(T, at++);
        }
        else if (lookahead == '+')
        {
            signbit = 0;
            lookahead = Str.GetAt(T, at++);
        }
        while (CharacterDigitValue(lookahead) < 10)
        {
            intv = 10.0 * intv + CharacterDigitValue(lookahead);
            intcount++;
            lookahead = Str.GetAt(T, at++);
        }
        if (lookahead == '.')
        {
            var fracpow = 1.0;
            lookahead = Str.GetAt(T, at++);
            while (CharacterDigitValue(lookahead) < 10)
            {
                fracpow *= 0.1;
                fracv = fracv + fracpow * CharacterDigitValue(lookahead);
                fraccount++;
                lookahead = Str.GetAt(T, at++);
            }
        }
        if (lookahead == 'e' || lookahead == 'E')
        {
            var exposign = false;
            lookahead = Str.GetAt(T, at++);
            if (lookahead == '+' || lookahead == '-')
            {
                exposign = lookahead == '-';
                lookahead = Str.GetAt(T, at++);
            }
            while (CharacterDigitValue(lookahead) < 10)
            {
                expo = 10 * expo + CharacterDigitValue(lookahead);
                expocount++;
                lookahead = Str.GetAt(T, at++);
            }
            if (expocount == 0)
            {
                f.WriteTo(f.StdErr, "Floating-point literal '%S' must have digits after the 'e'", T);
                InternalErrorException.Raise("bad floating-point literal", "inter/final-module/Chapter 2/Vanilla Constants.w", 316);
            }
            if (exposign) expo = -expo;
        }
        if (intcount + fraccount == 0)
        {
            f.WriteTo(f.StdErr, "Floating-point literal '%S' must have digits", T);
            InternalErrorException.Raise("bad floating-point literal", "inter/final-module/Chapter 2/Vanilla Constants.w", 322);
        }
        return RealComponentsToUint32(signbit, intv, fracv, expo);
    }

    public static int CharacterDigitValue(uint c) => c is >= '0' and <= '9' ? (int)(c - '0') : 10;

    private const int Pow10Range = 8;

    private static readonly double[] Powers =
    [
        0.00000001, 0.0000001, 0.000001, 0.00001, 0.0001, 0.001, 0.01, 0.1,
        1.0,
        10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0,
    ];

    /// <summary>10 to the power <paramref name="expo"/>, without the C library's <c>pow10</c>.</summary>
    public static double Pow10Cheap(int expo)
    {
        var res = 1.0;
        if (expo < 0)
        {
            for (; expo < -Pow10Range; expo += Pow10Range) res *= Powers[0];
            return res * Powers[Pow10Range + expo];
        }
        for (; expo > Pow10Range; expo -= Pow10Range) res *= Powers[Pow10Range * 2];
        return res * Powers[Pow10Range + expo];
    }

    /// <summary>
    /// The IEEE-754 single-precision encoding of a number from its components: infinite
    /// beyond about 3.4e+38, zero below about 1e-45, and NaN if any input is NaN.
    /// </summary>
    public static uint RealComponentsToUint32(int signbit, double intv, double fracv, int expo)
    {
        var absval = (intv + fracv) * Pow10Cheap(expo);
        uint sign = signbit != 0 ? 0x80000000 : 0x0;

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

        if (expo >= 128)
        {
            return sign | 0x7f800000;
        }
        else if (expo < -126)
        {
            // Denormalized (very small) number
            mant = Math.ScaleB(mant, 126 + expo);
            expo = 0;
        }
        else if (!(expo == 0 && mant == 0.0))
        {
            expo += 127;
            mant -= 1.0; // Get rid of leading 1
        }

        mant *= 8388608.0; // 2^23
        var fbits = (uint)(mant + 0.5); // round mant to nearest int
        if ((fbits >> 23) != 0)
        {
            // The carry propagated out of a string of 23 1 bits.
            fbits = 0;
            expo++;
            if (expo >= 255) return sign | 0x7f800000;
        }

        return sign | unchecked((uint)(expo << 23)) | fbits;
    }

    /// <summary>C's <c>frexp</c> for finite values: a mantissa in [0.5, 1) and a power of 2.</summary>
    private static double Frexp(double x, out int e)
    {
        e = 0;
        if (x == 0.0 || double.IsNaN(x) || double.IsInfinity(x)) return x;
        var bits = BitConverter.DoubleToInt64Bits(x);
        var exponent = (int)((bits >> 52) & 0x7FF);
        if (exponent == 0)
        {
            // Subnormal: normalise first.
            x *= 18014398509481984.0; // 2^54
            bits = BitConverter.DoubleToInt64Bits(x);
            exponent = (int)((bits >> 52) & 0x7FF) - 54;
        }
        e = exponent - 1022;
        bits = (bits & unchecked((long)0x800FFFFFFFFFFFFFL)) | (1022L << 52);
        return BitConverter.Int64BitsToDouble(bits);
    }
}
