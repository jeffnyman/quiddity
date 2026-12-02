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

/// <summary>
/// A pointer to a null-terminated string of code points held in a larger buffer
/// (upstream's <c>inchar32_t *</c>, where pointer identity and in-place changes
/// matter). The default value is the null pointer. Indexing past the end of the
/// buffer reads 0, as memory cleared by <c>calloc</c> would.
/// </summary>
public readonly struct WideText : IEquatable<WideText>
{
    /// <summary>The buffer pointed into, or null for the null pointer.</summary>
    public uint[]? Buffer { get; }

    /// <summary>The position in <see cref="Buffer"/> pointed to.</summary>
    public int Offset { get; }

    public WideText(uint[] buffer, int offset)
    {
        Buffer = buffer;
        Offset = offset;
    }

    /// <summary>A new null-terminated copy of the text, like a C string literal.</summary>
    public static WideText FromString(string text)
    {
        var codes = Wide.CodePoints(text);
        var buffer = new uint[codes.Length + 1];
        codes.CopyTo(buffer, 0);
        return new WideText(buffer, 0);
    }

    /// <summary>Whether this is the null pointer.</summary>
    public bool IsNull => Buffer is null;

    /// <summary>The code point at index <paramref name="i"/> from the pointer.</summary>
    public uint this[int i]
    {
        get
        {
            var j = Offset + i;
            return j >= 0 && j < Buffer!.Length ? Buffer[j] : 0;
        }
    }

    /// <summary>Writes a code point at index <paramref name="i"/> from the pointer.</summary>
    public void Set(int i, uint c) => Buffer![Offset + i] = c;

    /// <summary>The text up to the end of the buffer (its terminator lies within).</summary>
    public ReadOnlySpan<uint> AsSpan() => Buffer is null ? [] : Buffer.AsSpan(Offset);

    /// <summary>The number of code points before the terminator (upstream's <c>Wide::len</c>).</summary>
    public int Length => Wide.Len(AsSpan());

    public static WideText operator +(WideText p, int n) => new(p.Buffer!, p.Offset + n);

    public static WideText operator -(WideText p, int n) => new(p.Buffer!, p.Offset - n);

    public static bool operator ==(WideText a, WideText b) => a.Equals(b);

    public static bool operator !=(WideText a, WideText b) => !a.Equals(b);

    public bool Equals(WideText other) => ReferenceEquals(Buffer, other.Buffer) && Offset == other.Offset;

    public override bool Equals(object? obj) => obj is WideText other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Buffer is null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Buffer), Offset);

    /// <summary>The text as a .NET string (empty for the null pointer).</summary>
    public override string ToString()
    {
        var sb = new System.Text.StringBuilder();
        if (Buffer is null) return "";
        for (var i = 0; this[i] != 0; i++)
            sb.Append(System.Text.Rune.IsValid(this[i]) ? new System.Text.Rune(this[i]).ToString() : "?");
        return sb.ToString();
    }
}
