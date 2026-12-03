// Ported from Inform 7, values module: Chapter 3/Parsing Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesNonterminals
{
    private int SLiteralC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Rvalues.FromInt(cm, r[1], w); break;
            case 1: xp = Rvalues.FromInt(cm, unchecked(-r[1]), w); break;
            case 2: xp = Rvalues.FromInt(cm, r[1], w); break;
            case 3: xp = Rvalues.FromInt(cm, r[1], w); break;
            case 4: xp = Rvalues.FromInt(cm, r[1], w); break;
            case 5: xp = Rvalues.FromWording(cm, w); break;
            case 6: xp = Rvalues.FromWording(cm, w); break;
            case 7:
            case 8:
            case 9:
            case 10:
            case 11:
            case 12:
            case 13:
            case 14:
                x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ResponseLetterR(Wording w, ref int x, ref object? xp)
    {
        var p = Module!.Words.Lexer.WordRawText(Wordings.FirstWn(w));
        if (!p.IsNull && p[0] >= 'A' && p[0] <= 'Z' && p[1] == 0)
        {
            x = (int)(p[0] - 'A');
            return 1;
        }
        return 0;
    }

    private int SLiteralTruthStateC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Rvalues.FromBoolean(cm, 0, w); break;
            case 1: xp = Rvalues.FromBoolean(cm, 1, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int HexadecimalNumberR(Wording w, ref int x, ref object? xp) => NumberInBase(w, ref x, 16);

    private int OctalNumberR(Wording w, ref int x, ref object? xp) => NumberInBase(w, ref x, 8);

    private int BinaryNumberR(Wording w, ref int x, ref object? xp) => NumberInBase(w, ref x, 2);

    // Upstream's paragraph "Parse a literal in this number base", with unsigned arithmetic.
    private int NumberInBase(Wording w, ref int x, uint @base)
    {
        var p = Module!.Words.Lexer.WordRawText(Wordings.FirstWn(w));
        var i = 0;
        uint t = 0;
        while (p[i] != 0)
        {
            uint c = p[i], d;
            if (c >= '0' && c <= '9') d = c - '0';
            else if (c >= 'a' && c <= 'f') d = c - 'a' + 10;
            else if (c >= 'A' && c <= 'F') d = c - 'A' + 10;
            else return 0;
            if (d >= @base) return 0;
            t = unchecked(t * @base + d);
            i++;
        }
        x = unchecked((int)t);
        return 1;
    }
}
