// Ported from Inform 7, inter/bytecode-module: Chapter 3/Inter Value Pairs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>A value as a pair of words: a format and its content (upstream's <c>inter_pair</c>, held by value).</summary>
public struct InterPair
{
    /// <summary>One of the <c>*Ival</c> values in <see cref="InterValuePairs"/>.</summary>
    public uint DataFormat;
    public uint DataContent;
}

/// <summary>Values held in instructions as pairs of words (upstream's <c>InterValuePairs::</c>).</summary>
public static class InterValuePairs
{
    public const uint DecimalIval = 0x10000 + 0;
    public const uint HexIval = 0x10000 + 1;
    public const uint BinaryIval = 0x10000 + 2;
    public const uint SignedIval = 0x10000 + 3;
    public const uint TextualIval = 0x10000 + 4;
    public const uint RealIval = 0x10000 + 5;
    public const uint DwordIval = 0x10000 + 6;
    public const uint PdwordIval = 0x10000 + 7;
    public const uint SymbolicIval = 0x10000 + 8;
    public const uint GlobIval = 0x10000 + 9;
    public const uint UndefIval = 0x10000 + 10;

    // ------------------------------------------------------------------------
    // Numbers

    public static InterPair Number(uint N) => new() { DataFormat = DecimalIval, DataContent = N };

    public static InterPair NumberInBase(uint N, uint b)
    {
        var pair = new InterPair { DataContent = N };
        switch (b)
        {
            case 2: pair.DataFormat = BinaryIval; break;
            case 10: pair.DataFormat = DecimalIval; break;
            case 16: pair.DataFormat = HexIval; break;
            default: InternalErrorException.Raise("only bases 2, 10, 16 are supported", "inter/bytecode-module/Chapter 3/Inter Value Pairs.w", 58); break;
        }
        return pair;
    }

    public static InterPair SignedNumber(int N) => new() { DataFormat = SignedIval, DataContent = unchecked((uint)N) };

    public static InterPair NumberFromI6Notation(TextStream? S, out bool overflowFlag)
    {
        overflowFlag = false;
        int sign = 1, from = 0;
        uint numberBase = 10;
        long overflowPoint = 0x7fffffff;
        if (Str.PrefixEq(S, Str.Literal("-"), 1)) { sign = -1; from = 1; overflowPoint = 0x80000000; }
        if (Str.PrefixEq(S, Str.Literal("$"), 1)) { numberBase = 16; from = 1; overflowPoint = 0x100000000; }
        if (Str.PrefixEq(S, Str.Literal("$$"), 2)) { numberBase = 2; from = 2; overflowPoint = 0x100000000; }
        long N = 0;
        for (var i = 0; i < Str.Len(S); i++)
        {
            if (i < from) continue;
            var c = Str.GetAt(S, i);
            uint d;
            if (c >= 'a' && c <= 'z') d = c - 'a' + 10;
            else if (c >= 'A' && c <= 'Z') d = c - 'A' + 10;
            else if (c >= '0' && c <= '9') d = c - '0';
            else return Undef();
            if (d >= numberBase) return Undef();
            N = unchecked(numberBase * N + d);
            if (N >= overflowPoint || i > 34)
            {
                overflowFlag = true;
                return Undef();
            }
        }
        return Number(unchecked((uint)(sign * N)));
    }

    public static uint ToNumber(InterPair pair) => IsNumber(pair) ? pair.DataContent : 0;

    public static uint ToBase(InterPair pair) => pair.DataFormat switch
    {
        DecimalIval => 10,
        SignedIval => 10,
        HexIval => 16,
        BinaryIval => 2,
        _ => 0,
    };

    public static bool IsNumber(InterPair pair) =>
        pair.DataFormat is DecimalIval or HexIval or BinaryIval or SignedIval;

    public static bool IsOne(InterPair pair) => IsNumber(pair) && pair.DataContent == 1;

    public static bool IsZero(InterPair pair) => IsNumber(pair) && pair.DataContent == 0;

    // ------------------------------------------------------------------------
    // Values stored as text in the warehouse

    private static InterPair InWarehouse(InterBookmark IBM, uint format, Action<TextStream> fill)
    {
        var I = InterBookmark.Tree(IBM)!;
        var pack = InterBookmark.Package(IBM);
        var ID = InterWarehouse.CreateText(InterTree.Warehouse(I), pack);
        fill(InterWarehouse.GetText(InterTree.Warehouse(I), ID)!);
        return new InterPair { DataFormat = format, DataContent = ID };
    }

    private static TextStream? TextIf(InterTree I, InterPair pair, bool test) =>
        test ? InterWarehouse.GetText(InterTree.Warehouse(I), pair.DataContent) : null;

    public static InterPair FromText(InterBookmark IBM, TextStream? text) =>
        InWarehouse(IBM, TextualIval, t => Str.Copy(t, text));

    public static TextStream? ToText(InterTree I, InterPair pair) => TextIf(I, pair, IsText(pair));

    public static bool IsText(InterPair pair) => pair.DataFormat == TextualIval;

    public static InterPair Real(InterBookmark IBM, double g)
    {
        var f = InterBookmark.Tree(IBM)!.Module.Foundation;
        return InWarehouse(IBM, RealIval, t =>
        {
            if (g > 0) f.WriteTo(t, "+");
            f.WriteTo(t, "%g", g);
        });
    }

    public static InterPair RealFromI6Notation(InterBookmark IBM, TextStream? S) =>
        InWarehouse(IBM, RealIval, t =>
        {
            for (var i = 0; i < Str.Len(S); i++)
                if (Str.GetAt(S, i) != '$') Streams.PutC(Str.GetAt(S, i), t);
        });

    public static TextStream? ToTextualReal(InterTree I, InterPair pair) => TextIf(I, pair, IsReal(pair));

    public static bool IsReal(InterPair pair) => pair.DataFormat == RealIval;

    public static InterPair FromSingularDword(InterBookmark IBM, TextStream? word) =>
        InWarehouse(IBM, DwordIval, t => Str.Copy(t, word));

    public static InterPair FromPluralDword(InterBookmark IBM, TextStream? word) =>
        InWarehouse(IBM, PdwordIval, t => Str.Copy(t, word));

    public static TextStream? ToDictionaryWord(InterTree I, InterPair pair) => TextIf(I, pair, IsDword(pair));

    public static bool IsDword(InterPair pair) => pair.DataFormat is DwordIval or PdwordIval;

    public static bool IsSingularDword(InterPair pair) => pair.DataFormat == DwordIval;

    public static bool IsPluralDword(InterPair pair) => pair.DataFormat == PdwordIval;

    public static InterPair Glob(InterBookmark IBM, TextStream? text) =>
        InWarehouse(IBM, GlobIval, t => Str.Copy(t, text));

    public static TextStream? ToGlobText(InterTree I, InterPair pair) => TextIf(I, pair, IsGlob(pair));

    public static bool IsGlob(InterPair pair) => pair.DataFormat == GlobIval;

    // ------------------------------------------------------------------------
    // Symbols

    public static InterPair Symbolic(InterBookmark IBM, InterSymbol? S) => SymbolicIn(InterBookmark.Package(IBM), S);

    public static InterPair SymbolicIn(InterPackage? pack, InterSymbol? S)
    {
        var I = InterPackage.Tree(pack);
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 3/Inter Value Pairs.w", 293);
        return new InterPair { DataFormat = SymbolicIval, DataContent = InterSymbolsTable.IdFromSymbol(I, pack, S) };
    }

    public static InterSymbol? ToSymbol(InterPair pair, InterSymbolsTable? T) =>
        IsSymbolic(pair) ? InterSymbolsTable.SymbolFromId(T, pair.DataContent) : null;

    public static InterSymbol? ToSymbolNotFollowing(InterPair pair, InterSymbolsTable? T) =>
        IsSymbolic(pair) ? InterSymbolsTable.SymbolFromIdNotFollowing(T, pair.DataContent) : null;

    public static InterSymbol? ToSymbolIn(InterPair pair, InterPackage? pack) => ToSymbol(pair, InterPackage.Scope(pack));

    public static InterSymbol? ToSymbolAt(InterPair pair, InterTreeNode P) => ToSymbol(pair, InterPackage.ScopeOf(P));

    public static bool IsSymbolic(InterPair pair) => pair.DataFormat == SymbolicIval;

    // ------------------------------------------------------------------------
    // Undefined values

    public static InterPair Undef() => new() { DataFormat = UndefIval, DataContent = 0 };

    public static bool IsUndef(InterPair pair) => pair.DataFormat == UndefIval;

    // ------------------------------------------------------------------------
    // Pairs in instructions

    public static InterPair Get(InterTreeNode P, int field) =>
        new() { DataFormat = P.W.Instruction[field], DataContent = P.W.Instruction[field + 1] };

    public static void Set(InterTreeNode P, int field, InterPair pair)
    {
        P.W.Instruction[field] = pair.DataFormat;
        P.W.Instruction[field + 1] = pair.DataContent;
    }

    public static uint ToWord1(InterPair pair) => pair.DataFormat;

    public static uint ToWord2(InterPair pair) => pair.DataContent;

    public static InterPair Transpose(InterPair pair, uint[] grid, uint gridExtent, ref InterErrorMessage? E)
    {
        switch (pair.DataFormat)
        {
            case DwordIval:
            case PdwordIval:
            case TextualIval:
            case RealIval:
            case GlobIval:
                pair.DataContent = grid[pair.DataContent];
                break;
        }
        return pair;
    }

    public static InterErrorMessage? Verify(InterPackage? owner, InterTreeNode P, InterPair pair, InterType type)
    {
        var scope = InterPackage.Scope(owner) ?? Inode.Globals(P);
        if (IsNumber(pair))
        {
            long I = unchecked((int)pair.DataContent);
            if (!InterTypes.LiteralIsInRange(I, type)) return Inode.Error(P, "value out of range", null);
            return null;
        }
        switch (pair.DataFormat)
        {
            case SymbolicIval:
                {
                    var symb = InterSymbolsTable.SymbolFromId(scope, pair.DataContent);
                    if (symb is null) return Inode.Error(P, "no such symbol", null);
                    if (InterSymbol.MiscButUndefined(symb)) return null;
                    if (InterSymbol.DefinedElsewhere(symb)) return null;
                    if (!InterTypes.ExpressesValue(symb)) return Inode.Error(P, "nonconstant symbol", InterSymbol.Identifier(symb));
                    var symbolType = InterTypes.OfSymbol(symb);
                    return InterTypes.CanBeUsedAs(symbolType, type, InterSymbol.Identifier(symb), Inode.GetErrorLocation(P));
                }
            case DwordIval:
            case PdwordIval:
            case TextualIval:
            case RealIval:
            case GlobIval:
            case UndefIval:
                return null;
        }
        return Inode.Error(P, "value of unknown category", null);
    }
}
