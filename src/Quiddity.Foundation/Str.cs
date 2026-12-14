// Ported from inweb, foundation module: Chapter 4/String Manipulation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Collections.Concurrent;

namespace Quiddity.Foundation;

/// <summary>A position in a text (upstream's <c>string_position</c>): position 0 is before the first character.</summary>
public record struct StringPosition(TextStream? S, int Index);

/// <summary>
/// String manipulation. A string is a memory <see cref="TextStream"/>; as upstream,
/// every function treats the null stream as empty, and works in code points.
/// </summary>
public static class Str
{
    // ------------------------------------------------------------------------
    // New strings

    public static TextStream New() => Streams.NewInMemory();

    public static TextStream NewWithCapacity(int capacity) => Streams.NewInMemory();

    public static void DisposeOf(TextStream? text)
    {
        if (text is not null) Streams.Close(text);
    }

    /// <summary>A writable copy; duplicating the null stream gives a new empty string.</summary>
    public static TextStream Duplicate(TextStream? e)
    {
        var s = New();
        Streams.Copy(s, e);
        return s;
    }

    /// <summary>A new string holding the given text (upstream's <c>Str::new_from_wide_string</c>).</summary>
    public static TextStream NewFromWideString(string? text)
    {
        var s = New();
        if (text is not null) Streams.WriteWideString(s, text);
        return s;
    }

    public static TextStream NewFromIsoString(ReadOnlySpan<byte> bytes)
    {
        var s = New();
        Streams.WriteIsoString(s, bytes);
        return s;
    }

    public static TextStream NewFromUtf8String(ReadOnlySpan<byte> bytes)
    {
        var s = New();
        Streams.WriteUtf8String(s, bytes);
        return s;
    }

    // ------------------------------------------------------------------------
    // Literals

    private static readonly ConcurrentDictionary<string, TextStream> literals = new(StringComparer.Ordinal);

    /// <summary>
    /// The read-only string for a literal (upstream's <c>I"..."</c>). Every use of the
    /// same literal text returns the same stream, as upstream, so literals may be
    /// compared by reference.
    /// </summary>
    /// <remarks>
    /// This intern pool is the foundation's one piece of process-wide state: its
    /// entries are immutable and identical in every compilation, so sharing them
    /// between compilations cannot change any output.
    /// </remarks>
    public static TextStream Literal(string text) =>
        literals.GetOrAdd(text, static t =>
        {
            var s = NewFromWideString(t);
            Streams.MarkAsReadOnly(s);
            return s;
        });

    // ------------------------------------------------------------------------
    // Converting to other forms

    /// <summary>The text as code points.</summary>
    public static uint[] ToWideString(TextStream? s)
    {
        var n = Len(s);
        var w = new uint[n];
        for (var i = 0; i < n; i++) w[i] = GetAt(s, i);
        return w;
    }

    /// <summary>The leading integer, read as C's <c>atoi</c> reads at most 31 characters from <paramref name="index"/>.</summary>
    public static int Atoi(TextStream? s, int index)
    {
        Span<byte> buffer = stackalloc byte[31];
        var n = 0;
        for (var p = At(s, index); n < 31 && p.Index < Len(s); p = Forward(p))
            buffer[n++] = (byte)Get(p);
        return CLibrary.Atoi(buffer[..n]);
    }

    // ------------------------------------------------------------------------
    // Length and positions

    public static int Len(TextStream? s) => Streams.GetPosition(s);

    public static StringPosition Start(TextStream? s) => new(s, 0);

    /// <summary>A position, clamped to lie between the start and the end.</summary>
    public static StringPosition At(TextStream? s, int i)
    {
        if (i < 0) i = 0;
        if (i > Len(s)) i = Len(s);
        return new(s, i);
    }

    public static StringPosition End(TextStream? s) => new(s, Len(s));

    public static StringPosition Back(StringPosition p) => p.Index > 0 ? p with { Index = p.Index - 1 } : p;

    public static StringPosition Forward(StringPosition p) => p with { Index = p.Index + 1 };

    public static StringPosition Plus(StringPosition p, int increment) => p with { Index = p.Index + increment };

    public static int WidthBetween(StringPosition p1, StringPosition p2)
    {
        if (!ReferenceEquals(p1.S, p2.S)) InternalErrorException.Raise("positions are in different strings", "inweb/foundation-module/Chapter 4/String Manipulation.w", 199);
        return p2.Index - p1.Index;
    }

    public static bool InRange(StringPosition p) => p.Index < Len(p.S);

    public static int Index(StringPosition p) => p.Index;

    // ------------------------------------------------------------------------
    // Characters

    public static uint Get(StringPosition p) =>
        p.S is null || p.Index < 0 ? 0 : Streams.GetCharAtIndex(p.S, p.Index);

    public static uint GetAt(TextStream? s, int index) =>
        s is null || index < 0 ? 0 : Streams.GetCharAtIndex(s, index);

    public static uint GetFirstChar(TextStream? s) => Get(At(s, 0));

    public static uint GetLastChar(TextStream? s)
    {
        var l = Len(s);
        return l == 0 ? 0 : Get(At(s, l - 1));
    }

    /// <summary>Writes a character at a position no later than the end; writing 0 truncates there.</summary>
    public static void Put(StringPosition p, uint c)
    {
        if (p.Index < 0) InternalErrorException.Raise("wrote before start of string", "inweb/foundation-module/Chapter 4/String Manipulation.w", 246);
        if (p.S is null) InternalErrorException.Raise("wrote to null stream", "inweb/foundation-module/Chapter 4/String Manipulation.w", 247);
        var ext = Len(p.S);
        if (p.Index > ext) InternalErrorException.Raise("wrote beyond end of string", "inweb/foundation-module/Chapter 4/String Manipulation.w", 249);
        if (p.Index == ext)
        {
            if (c != 0) Streams.PutC(c, p.S);
            return;
        }
        Streams.PutCharAtIndex(p.S, p.Index, c);
    }

    public static void PutAt(TextStream? s, int index, uint c) => Put(At(s, index), c);

    // ------------------------------------------------------------------------
    // Truncation

    public static void Clear(TextStream? s) => Truncate(s, 0);

    public static void Truncate(TextStream? s, int len)
    {
        if (len < 0) len = 0;
        if (len < Len(s)) Put(At(s, len), 0);
    }

    // ------------------------------------------------------------------------
    // Indentation

    /// <summary>Removes leading white space, returning the number of tab stops it amounted to.</summary>
    public static int RemoveIndentation(TextStream? s, int spacesPerTab)
    {
        int spacesIn = 0, tabStops = 0;
        while (Characters.IsSpaceOrTab(GetFirstChar(s)))
        {
            if (GetFirstChar(s) == '\t')
            {
                spacesIn = 0;
                tabStops++;
            }
            else
            {
                spacesIn++;
                if (spacesIn == spacesPerTab)
                {
                    tabStops++;
                    spacesIn = 0;
                }
            }
            DeleteFirstCharacter(s);
        }
        if (spacesIn > 0)
        {
            var respaced = New();
            while (spacesIn > 0) { Streams.PutC(' ', respaced); spacesIn--; }
            Streams.Copy(respaced, s);
            Clear(s);
            Copy(s, respaced);
        }
        return tabStops;
    }

    public static void RectifyIndentation(TextStream? s, int spacesPerTab)
    {
        var tail = New();
        Streams.Copy(tail, s);
        var n = RemoveIndentation(tail, spacesPerTab);
        Clear(s);
        for (var i = 0; i < n; i++)
            for (var j = 0; j < spacesPerTab; j++) Streams.PutC(' ', s);
        Streams.Copy(s, tail);
    }

    // ------------------------------------------------------------------------
    // Copying

    public static void Concatenate(TextStream? s1, TextStream? s2) => Streams.Copy(s1, s2);

    public static void Copy(TextStream? s1, TextStream? s2)
    {
        if (ReferenceEquals(s1, s2)) return;
        Clear(s1);
        Streams.Copy(s1, s2);
    }

    public static void CopyTail(TextStream? s1, TextStream? s2, int from)
    {
        Clear(s1);
        var l = Len(s2);
        if (from < l)
            for (var p = At(s2, from); p.Index < l; p = Forward(p))
                Streams.PutC(Get(p), s1);
    }

    public static void CopyIsoString(TextStream? s, ReadOnlySpan<byte> bytes)
    {
        Clear(s);
        Streams.WriteIsoString(s, bytes);
    }

    public static void CopyUtf8String(TextStream? s, ReadOnlySpan<byte> bytes)
    {
        Clear(s);
        Streams.WriteUtf8String(s, bytes);
    }

    public static void CopyWideString(TextStream? s, string text)
    {
        Clear(s);
        Streams.WriteWideString(s, text);
    }

    // ------------------------------------------------------------------------
    // Comparisons

    public static bool Eq(TextStream? s1, TextStream? s2) => Cmp(s1, s2) == 0;

    public static bool EqInsensitive(TextStream? s1, TextStream? s2) =>
        Len(s1) == Len(s2) && CmpInsensitive(s1, s2) == 0;

    public static bool Ne(TextStream? s1, TextStream? s2) => Cmp(s1, s2) != 0;

    public static bool NeInsensitive(TextStream? s1, TextStream? s2) =>
        Len(s1) != Len(s2) || CmpInsensitive(s1, s2) != 0;

    /// <summary>A difference suitable for sorting: the first differing code points, else the lengths.</summary>
    public static int Cmp(TextStream? s1, TextStream? s2)
    {
        int l1 = Len(s1), l2 = Len(s2), m = Math.Min(l1, l2);
        for (var i = 0; i < m; i++)
        {
            var d = (int)GetAt(s1, i) - (int)GetAt(s2, i);
            if (d != 0) return d;
        }
        return l1 - l2;
    }

    public static int CmpInsensitive(TextStream? s1, TextStream? s2)
    {
        int l1 = Len(s1), l2 = Len(s2);
        for (var i = 0; i < l1 && i < l2; i++)
        {
            var d = (int)Characters.ToLower(GetAt(s1, i)) - (int)Characters.ToLower(GetAt(s2, i));
            if (d != 0) return d;
        }
        return l1 - l2;
    }

    public static bool PrefixEq(TextStream? s1, TextStream? s2, int n)
    {
        int l1 = Len(s1), l2 = Len(s2);
        if (n > l1 || n > l2) return false;
        for (var i = 0; i < n; i++)
            if (GetAt(s1, i) != GetAt(s2, i)) return false;
        return true;
    }

    public static bool SuffixEq(TextStream? s1, TextStream? s2, int n)
    {
        int l1 = Len(s1), l2 = Len(s2);
        if (n > l1 || n > l2) return false;
        for (var i = 1; i <= n; i++)
            if (GetAt(s1, l1 - i) != GetAt(s2, l2 - i)) return false;
        return true;
    }

    public static bool BeginsWith(TextStream? s1, TextStream? s2) => PrefixEq(s1, s2, Len(s2));

    public static bool EndsWith(TextStream? s1, TextStream? s2) => SuffixEq(s1, s2, Len(s2));

    public static bool PrefixEqInsensitive(TextStream? s1, TextStream? s2, int n)
    {
        int l1 = Len(s1), l2 = Len(s2);
        if (n > l1 || n > l2) return false;
        for (var i = 0; i < n; i++)
            if (Characters.ToLower(GetAt(s1, i)) != Characters.ToLower(GetAt(s2, i))) return false;
        return true;
    }

    public static bool SuffixEqInsensitive(TextStream? s1, TextStream? s2, int n)
    {
        int l1 = Len(s1), l2 = Len(s2);
        if (n > l1 || n > l2) return false;
        for (var i = 1; i <= n; i++)
            if (Characters.ToLower(GetAt(s1, l1 - i)) != Characters.ToLower(GetAt(s2, l2 - i))) return false;
        return true;
    }

    public static bool BeginsWithInsensitive(TextStream? s1, TextStream? s2) => PrefixEqInsensitive(s1, s2, Len(s2));

    public static bool EndsWithInsensitive(TextStream? s1, TextStream? s2) => SuffixEqInsensitive(s1, s2, Len(s2));

    public static bool BeginsWithWideString(TextStream? s, string? prefix)
    {
        var w = Wide.CodePoints(prefix);
        if (w.Length == 0) return true;
        if (s is null) return false;
        for (var i = 0; i < w.Length; i++)
            if (GetAt(s, i) != w[i]) return false;
        return true;
    }

    public static bool EndsWithWideString(TextStream? s, string? suffix)
    {
        var w = Wide.CodePoints(suffix);
        if (w.Length == 0) return true;
        if (s is null) return false;
        var at = Len(s) - w.Length;
        for (var i = 0; i < w.Length; i++)
            if (GetAt(s, at + i) != w[i]) return false;
        return true;
    }

    public static bool EqWideString(TextStream? s1, string? s2)
    {
        if (s2 is null) return Len(s1) == 0;
        var w = Wide.CodePoints(s2);
        if (Len(s1) != w.Length) return false;
        for (var i = 0; i < w.Length; i++)
            if (GetAt(s1, i) != w[i]) return false;
        return true;
    }

    /// <summary>Compares with a narrow C string, each byte as a code point.</summary>
    public static bool EqNarrowString(TextStream? s1, ReadOnlySpan<byte> s2)
    {
        if (Len(s1) != s2.Length) return false;
        for (var i = 0; i < s2.Length; i++)
            if (GetAt(s1, i) != (uint)(sbyte)s2[i]) return false;
        return true;
    }

    public static bool NeWideString(TextStream? s1, string? s2) => !EqWideString(s1, s2);

    // ------------------------------------------------------------------------
    // White space

    public static bool IsWhitespace(TextStream? s)
    {
        for (var i = 0; i < Len(s); i++)
            if (!Characters.IsSpaceOrTab(GetAt(s, i))) return false;
        return true;
    }

    /// <summary>Removes spaces and tabs from both ends.</summary>
    public static void TrimWhiteSpace(TextStream? s)
    {
        int len = Len(s), i = 0, j = 0;
        var f = Start(s);
        for (var p = Start(s); p.Index < Len(p.S); p = Forward(p))
        {
            if (!Characters.IsSpaceOrTab(Get(p))) { f = p; break; }
            i++;
        }
        for (var q = Back(End(s)); q.Index >= 0; q = q with { Index = q.Index - 1 })
        {
            if (!Characters.IsSpaceOrTab(Get(q))) break;
            j++;
        }
        if (i + j > Len(s))
        {
            Truncate(s, 0);
        }
        else
        {
            len -= j;
            Truncate(s, len);
            if (i > 0)
            {
                var p = Start(s);
                uint c;
                do
                {
                    c = Get(f);
                    Put(p, c);
                    p = Forward(p);
                    f = Forward(f);
                } while (c != 0);
                len -= i;
                Truncate(s, len);
            }
        }
    }

    public static bool TrimWhiteSpaceAtEnd(TextStream? s)
    {
        var shortened = false;
        for (var j = Len(s) - 1; j >= 0; j--)
        {
            if (!Characters.IsSpaceOrTab(GetAt(s, j))) break;
            Truncate(s, j);
            shortened = true;
        }
        return shortened;
    }

    public static bool TrimAllWhiteSpaceAtEnd(TextStream? s)
    {
        var shortened = false;
        for (var j = Len(s) - 1; j >= 0; j--)
        {
            if (!Characters.IsBabelWhitespace(GetAt(s, j))) break;
            Truncate(s, j);
            shortened = true;
        }
        return shortened;
    }

    // ------------------------------------------------------------------------
    // Deleting characters

    public static void DeleteFirstCharacter(TextStream? s) => DeleteNthCharacter(s, 0);

    public static void DeleteLastCharacter(TextStream? s)
    {
        if (Len(s) > 0) Truncate(s, Len(s) - 1);
    }

    public static void DeleteNthCharacter(TextStream? s, int n)
    {
        for (var p = At(s, n); p.Index < Len(p.S); p = Forward(p))
            Put(p, Get(Forward(p)));
    }

    public static void DeleteNCharacters(TextStream? s, int n)
    {
        var l = Len(s) - n;
        if (l <= 0)
        {
            Clear(s);
        }
        else
        {
            for (var i = 0; i < l; i++) Put(At(s, i), Get(At(s, i + n)));
            Truncate(s, l);
        }
    }

    // ------------------------------------------------------------------------
    // Substrings

    public static void Substr(TextStream? output, StringPosition from, StringPosition to)
    {
        if (!ReferenceEquals(from.S, to.S)) InternalErrorException.Raise("substr on two different strings", "inweb/foundation-module/Chapter 4/String Manipulation.w", 623);
        for (var i = from.Index; i < to.Index; i++) Streams.PutC(GetAt(from.S, i), output);
    }

    public static bool IncludesCharacter(TextStream? s, uint c)
    {
        for (var i = 0; i < Len(s); i++)
            if (GetAt(s, i) == c) return true;
        return false;
    }

    public static bool IncludesWideStringAt(TextStream? s, string? prefix, int j)
    {
        var w = Wide.CodePoints(prefix);
        if (w.Length == 0) return true;
        if (s is null) return false;
        for (var i = 0; i < w.Length; i++)
            if (GetAt(s, i + j) != w[i]) return false;
        return true;
    }

    public static bool IncludesWideStringAtInsensitive(TextStream? s, string? prefix, int j)
    {
        var w = Wide.CodePoints(prefix);
        if (w.Length == 0) return true;
        if (s is null) return false;
        for (var i = 0; i < w.Length; i++)
            if (Characters.ToLower(GetAt(s, i + j)) != Characters.ToLower(w[i])) return false;
        return true;
    }

    public static bool Includes(TextStream? s, TextStream? t)
    {
        int ls = Len(s), lt = Len(t);
        for (var i = 0; i <= ls - lt; i++)
        {
            var failed = false;
            for (var j = 0; j < lt; j++)
                if (GetAt(s, i + j) != GetAt(t, j)) { failed = true; break; }
            if (!failed) return true;
        }
        return false;
    }

    public static bool IncludesInsensitive(TextStream? s, TextStream? t)
    {
        int ls = Len(s), lt = Len(t);
        for (var i = 0; i <= ls - lt; i++)
        {
            var failed = false;
            for (var j = 0; j < lt; j++)
                if (Characters.ToLower(GetAt(s, i + j)) != Characters.ToLower(GetAt(t, j))) { failed = true; break; }
            if (!failed) return true;
        }
        return false;
    }

    public static bool IncludesAt(TextStream? line, int i, TextStream? pattern)
    {
        if (Len(pattern) == 0) return false;
        if (i < 0) return false;
        if (i + Len(pattern) > Len(line)) return false;
        for (var k = 0; k < Len(pattern); k++)
            if (GetAt(pattern, k) != GetAt(line, i++)) return false;
        return true;
    }
}

/// <summary>Helpers for wide strings: .NET strings standing in for upstream's null-terminated code point arrays.</summary>
public static partial class Wide
{
    /// <summary>The code points of a string (empty for null).</summary>
    public static uint[] CodePoints(string? text)
    {
        if (string.IsNullOrEmpty(text)) return [];
        var list = new List<uint>(text.Length);
        foreach (var rune in text.EnumerateRunes()) list.Add((uint)rune.Value);
        return [.. list];
    }
}
