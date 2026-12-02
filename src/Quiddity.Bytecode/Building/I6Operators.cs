// Ported from Inform 7, inter/building-module: Chapter 2/Inform 6 Operators.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>A row of the operator chart (upstream's <c>i6_operator_metadata</c>).</summary>
public sealed class I6OperatorMetadata(uint bip, int precedence, int prefix, bool rightAssociative, int arity, string notation)
{
    /// <summary>The primitive, which may be a <c>*_XBIP</c> value.</summary>
    public uint BIP { get; } = bip;

    /// <summary>Operators with higher precedence bind more tightly.</summary>
    public int Precedence { get; } = precedence;

    /// <summary>1 for prefix, 0 for suffix, 2 (upstream's <c>NOT_APPLICABLE</c>) for infix.</summary>
    public int Prefix { get; } = prefix;

    public bool RightAssociative { get; } = rightAssociative;

    public int Arity { get; } = arity;

    public TextStream Notation { get; } = Str.Literal(notation);
}

/// <summary>
/// Precedence and notation of Inform 6 operators, regarded as their Inter primitive
/// equivalents (upstream's <c>I6Operators::</c>). The chart never changes, so it is a
/// static table, prepared on first use as upstream prepares it.
/// </summary>
public static class I6Operators
{
    private const int NotApplicable = 2;

    public const int UnprecedentedOperator = 10000;

    // Do not reorder this table without reading NotationToBIP below.
    private static readonly I6OperatorMetadata[] Chart =
    [
        new(Primitives.StoreBip, 1, NotApplicable, false, 2, "="),

        new(Primitives.AndBip, 2, NotApplicable, true, 2, "&&"),
        new(Primitives.OrBip, 2, NotApplicable, true, 2, "||"),
        new(Primitives.NotBip, 2, 1, true, 1, "~~"),

        new(Primitives.EqBip, 3, NotApplicable, true, 2, "=="),
        new(Primitives.GtBip, 3, NotApplicable, true, 2, ">"),
        new(Primitives.GeBip, 3, NotApplicable, true, 2, ">="),
        new(Primitives.LtBip, 3, NotApplicable, true, 2, "<"),
        new(Primitives.LeBip, 3, NotApplicable, true, 2, "<="),
        new(Primitives.NeBip, 3, NotApplicable, true, 2, "~="),
        new(Tokenisation.HasXbip, 3, NotApplicable, true, 2, "has"),
        new(Tokenisation.HasntXbip, 3, NotApplicable, true, 2, "hasnt"),
        new(Primitives.OfclassBip, 3, NotApplicable, true, 2, "ofclass"),
        new(Primitives.PropertyexistsBip, 3, NotApplicable, true, 2, "provides"),
        new(Primitives.InBip, 3, NotApplicable, true, 2, "in"),
        new(Primitives.NotinBip, 3, NotApplicable, true, 2, "notin"),

        new(Primitives.AlternativeBip, 4, NotApplicable, true, 2, "or"),
        new(Primitives.AlternativecaseBip, 4, NotApplicable, true, 2, ""),

        new(Primitives.PlusBip, 5, NotApplicable, true, 2, "+"),
        new(Primitives.MinusBip, 5, NotApplicable, true, 2, "-"),

        new(Primitives.TimesBip, 6, NotApplicable, true, 2, "*"),
        new(Primitives.DivideBip, 6, NotApplicable, true, 2, "/"),
        new(Primitives.ModuloBip, 6, NotApplicable, true, 2, "%"),
        new(Primitives.BitwiseandBip, 6, NotApplicable, true, 2, "&"),
        new(Primitives.BitwiseorBip, 6, NotApplicable, true, 2, "|"),
        new(Primitives.BitwisenotBip, 6, 1, true, 1, "~"),

        new(Primitives.LookupBip, 7, NotApplicable, true, 2, "-->"),
        new(Primitives.LookupbyteBip, 7, NotApplicable, true, 2, "->"),

        new(Primitives.UnaryminusBip, 8, NotApplicable, true, 1, "-"),

        new(Primitives.PostincrementBip, 9, 0, true, 1, "++"),
        new(Primitives.PostdecrementBip, 9, 0, true, 1, "--"),
        new(Primitives.PreincrementBip, 9, 1, true, 1, "++"),
        new(Primitives.PredecrementBip, 9, 1, true, 1, "--"),

        new(Primitives.PropertyarrayBip, 10, NotApplicable, true, 2, ".&"),
        new(Primitives.PropertylengthBip, 10, NotApplicable, true, 2, ".#"),

        new(Primitives.PropertyvalueBip, 12, NotApplicable, true, 2, "."),

        new(Tokenisation.OwnerkindXbip, 13, NotApplicable, true, 2, ">>"),
    ];

    private static readonly int[] Xref = MakeXref(false);
    private static readonly int[] XbipXref = MakeXref(true);

    private static int[] MakeXref(bool xbips)
    {
        var xref = new int[Primitives.MaxBips];
        Array.Fill(xref, -1);
        for (var i = 0; i < Chart.Length; i++)
        {
            if (i >= Primitives.MaxBips) throw new InternalErrorException("MAX_BIPS set too low");
            var BIP = Chart[i].BIP;
            if (BIP >= Tokenisation.LowestXbipValue)
            {
                if (BIP > Tokenisation.HighestXbipValue) throw new InternalErrorException("XBIP value out of range");
                if (xbips) xref[BIP - Tokenisation.LowestXbipValue] = i;
            }
            else
            {
                if (BIP >= Primitives.MaxBips) throw new InternalErrorException("BIP value out of range");
                if (!xbips) xref[BIP] = i;
            }
        }
        return xref;
    }

    public static I6OperatorMetadata? OperatorForBIP(uint BIP)
    {
        if (BIP < Primitives.MaxBips && Xref[BIP] >= 0)
            return Chart[Xref[BIP]];
        if (BIP >= Tokenisation.LowestXbipValue && BIP <= Tokenisation.OwnerkindXbip && XbipXref[BIP - Tokenisation.LowestXbipValue] >= 0)
            return Chart[XbipXref[BIP - Tokenisation.LowestXbipValue]];
        return null;
    }

    public static TextStream I6NotationFor(uint BIP) => OperatorForBIP(BIP)?.Notation ?? Str.Literal("???");

    /// <summary>
    /// The operator with this notation, or 0: the earliest row of the chart wins, which
    /// matters for <c>++</c> and <c>--</c>.
    /// </summary>
    public static uint NotationToBIP(TextStream? T)
    {
        foreach (var row in Chart)
            if (Str.Eq(T, row.Notation)) return row.BIP;
        return 0;
    }

    public static int Arity(uint BIP) => OperatorForBIP(BIP)?.Arity ?? 0;

    /// <summary>1 for a prefix operator, 0 for a postfix one, 2 (<c>NOT_APPLICABLE</c>) otherwise.</summary>
    public static int Prefix(uint BIP) => OperatorForBIP(BIP)?.Prefix ?? NotApplicable;

    public static int Precedence(uint BIP) => OperatorForBIP(BIP)?.Precedence ?? UnprecedentedOperator;

    public static bool RightAssociative(uint BIP) => OperatorForBIP(BIP)?.RightAssociative ?? true;
}
