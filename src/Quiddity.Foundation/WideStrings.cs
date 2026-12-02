// Ported from inweb, foundation module: Chapter 4/Wide Strings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// Null-terminated strings of code points (upstream's <c>Wide::</c>, on <c>inchar32_t *</c>).
/// A string here is a span of code points ending at its first zero, or at the end of
/// the span if it has no zero.
/// </summary>
public static partial class Wide
{
    /// <summary>The number of code points before the terminator.</summary>
    public static int Len(ReadOnlySpan<uint> p)
    {
        int l = 0;
        while (l < p.Length && p[l] != 0) l++;
        return l;
    }

    /// <summary>Compares code point by code point, returning -1, 0 or 1.</summary>
    public static int Cmp(ReadOnlySpan<uint> a, ReadOnlySpan<uint> b)
    {
        for (int i = 0; ; i++)
        {
            uint ca = At(a, i), cb = At(b, i);
            if (ca == cb)
            {
                if (ca == 0) return 0;
            }
            else
            {
                return ca > cb ? 1 : -1;
            }
        }
    }

    /// <summary>
    /// Reads a decimal number after any white space and an optional minus sign,
    /// stopping at the first non-digit. As upstream, overflow wraps.
    /// </summary>
    public static int Atoi(ReadOnlySpan<uint> p)
    {
        int val = 0, sign = 1, i = 0;
        while (Characters.IsWhitespace(At(p, i))) i++;
        if (At(p, i) == '-')
        {
            sign = -1;
            i++;
        }
        while (Characters.IsDigit(At(p, i)))
        {
            val = unchecked(val * 10 + (int)(At(p, i) - '0'));
            i++;
        }
        return unchecked(val * sign);
    }

    /// <summary>Copies a string, with its terminator, which must fit.</summary>
    public static void Copy(Span<uint> to, ReadOnlySpan<uint> from)
    {
        for (int i = 0; ; i++)
        {
            to[i] = At(from, i);
            if (to[i] == 0) return;
        }
    }

    private static uint At(ReadOnlySpan<uint> p, int i) => i < p.Length ? p[i] : 0;
}
