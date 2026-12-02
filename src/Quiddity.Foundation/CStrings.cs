// Ported from inweb, foundation module: Chapter 4/C Strings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;

namespace Quiddity.Foundation;

/// <summary>
/// Upstream's utilities for null-terminated C strings (<c>CStrings::</c>). In C# these
/// are .NET strings, or byte arrays where the bytes matter, so the routines for
/// bounded copying and for parking strings in permanent storage are unnecessary.
/// </summary>
public static class CStrings
{
    /// <summary>The longest string upstream's bounded routines allow.</summary>
    public const int MaxStringLength = 8 * 1024;

    /// <summary>The length of a string in bytes, as encoded in UTF-8 (upstream's <c>strlen_unbounded</c>).</summary>
    public static int StrlenUnbounded(string p) => Encoding.UTF8.GetByteCount(p);

    /// <summary>Checks a string length, a fatal error if it overflows.</summary>
    public static int CheckLen(FoundationModule f, int n)
    {
        if (n > MaxStringLength || n < 0) f.Errors.Fatal("String overflow\n");
        return n;
    }

    public static bool Eq(string? a, string? b) => Cmp(a, b) == 0;

    public static bool Ne(string? a, string? b) => Cmp(a, b) != 0;

    /// <summary>
    /// Compares two strings, treating null as the empty string, and returning -1, 0 or 1.
    /// The comparison is by code point, which is the order <c>strcmp</c> gives to UTF-8.
    /// </summary>
    public static int Cmp(string? a, string? b)
    {
        if (string.IsNullOrEmpty(a)) return string.IsNullOrEmpty(b) ? 0 : -1;
        if (string.IsNullOrEmpty(b)) return 1;
        var ea = a.EnumerateRunes();
        var eb = b.EnumerateRunes();
        while (true)
        {
            bool ma = ea.MoveNext(), mb = eb.MoveNext();
            if (!ma) return mb ? -1 : 0;
            if (!mb) return 1;
            int c = ea.Current.Value.CompareTo(eb.Current.Value);
            if (c != 0) return c < 0 ? -1 : 1;
        }
    }

    /// <summary>
    /// Converts bytes in ISO Latin-1 to UTF-8, stopping at the first zero byte if there
    /// is one.
    /// </summary>
    public static byte[] TranscodeIsoStringToUtf8(ReadOnlySpan<byte> p)
    {
        var dest = new List<byte>(p.Length);
        foreach (var b in p)
        {
            if (b == 0) break;
            if (b >= 128)
            {
                dest.Add((byte)(0xC0 + (b >> 6)));
                dest.Add((byte)(0x80 + (b & 0x3f)));
            }
            else
            {
                dest.Add(b);
            }
        }
        return [.. dest];
    }

    /// <summary>Returns at most <paramref name="max"/> - 1 characters of a string (upstream's <c>truncated_strcpy</c>).</summary>
    public static string TruncatedStrcpy(string from, int max) => from.Length <= max - 1 ? from : from[..Math.Max(0, max - 1)];
}
