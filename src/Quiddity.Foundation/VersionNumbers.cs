// Ported from inweb, foundation module: Chapter 7/Version Numbers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using System.Runtime.CompilerServices;

namespace Quiddity.Foundation;

/// <summary>Major, minor and patch numbers, held by value as in upstream's C array.</summary>
[InlineArray(VersionNumbers.SemverNumberDepth)]
public struct SemverNumbers
{
    private int element;
}

/// <summary>
/// A semantic version number such as <c>3.1.41-alpha.72.zeta+6Q45</c> (upstream's
/// <c>semantic_version_number</c>). Unspecified components are -1; a "null"
/// version stands for the absence of a version.
/// </summary>
/// <remarks>
/// As in upstream, this is a value type whose prerelease segments and build
/// metadata are shared references: copying a version copies the numbers but not
/// those texts.
/// </remarks>
public struct SemanticVersionNumber
{
    public SemverNumbers VersionNumbers;

    /// <summary>The prerelease segments, for example <c>alpha</c>, <c>72</c>, <c>zeta</c>; or null.</summary>
    public List<TextStream>? PrereleaseSegments;

    public TextStream? BuildMetadata;
}

/// <summary>Parsing, printing and comparing semantic version numbers, following semver 2.0.0.</summary>
public static class VersionNumbers
{
    public const int SemverNumberDepth = 3;

    public static SemanticVersionNumber Null()
    {
        var v = new SemanticVersionNumber();
        for (var i = 0; i < SemverNumberDepth; i++) v.VersionNumbers[i] = -1;
        return v;
    }

    public static bool IsNull(SemanticVersionNumber v)
    {
        for (int i = 0, allow = 1; i < SemverNumberDepth; i++)
        {
            if (v.VersionNumbers[i] < -1) return true;
            if (v.VersionNumbers[i] == -1) allow = 0;
            else if (allow == 0) return true;
        }
        return v.VersionNumbers[0] < 0;
    }

    /// <summary>Writes a version in the abbreviated form in which it was given, or <c>null</c>.</summary>
    public static void ToText(TextStream? output, SemanticVersionNumber v)
    {
        if (IsNull(v)) { Streams.Literal(output, "null"); return; }
        for (var i = 0; i < SemverNumberDepth && v.VersionNumbers[i] >= 0; i++)
        {
            if (i > 0) Streams.PutC('.', output);
            Streams.Literal(output, v.VersionNumbers[i].ToString(CultureInfo.InvariantCulture));
        }
        if (v.PrereleaseSegments is not null)
        {
            var c = 0;
            foreach (var t in v.PrereleaseSegments)
            {
                Streams.PutC(c++ == 0 ? '-' : '.', output);
                Streams.Copy(output, t);
            }
        }
        if (v.BuildMetadata is not null)
        {
            Streams.PutC('+', output);
            Streams.Copy(output, v.BuildMetadata);
        }
    }

    /// <summary>Implements the <c>%v</c> escape.</summary>
    public static void Writer(TextStream stream, string formatString, object? data) =>
        ToText(stream, (SemanticVersionNumber)data!);

    private const int MmpPart = 1;
    private const int PrePart = 2;
    private const int BmPart = 3;

    /// <summary>
    /// Parses a version, returning a null version if the text is malformed in any way.
    /// As well as semver forms such as <c>6</c>, <c>6.1</c> and <c>6.1.0</c>, the old
    /// Inform form <c>N/DDDDDD</c> is accepted and read as <c>N.0.DDDDDD</c>.
    /// </summary>
    public static SemanticVersionNumber FromText(TextStream? t)
    {
        var v = Null();
        int component = 0, val = -1, dotsUsed = 0, slashesUsed = 0, count = 0;
        var part = MmpPart;
        var prerelease = Streams.NewInMemory();
        for (var pos = 0; pos < Str.Len(t); pos++)
        {
            var c = Str.GetAt(t, pos);
            switch (part)
            {
                case MmpPart:
                    if (c == '.') dotsUsed++;
                    if (c == '/') slashesUsed++;
                    if (c is '.' or '/' or '-' or '+')
                    {
                        if (val == -1) return Null();
                        if (component >= SemverNumberDepth) return Null();
                        v.VersionNumbers[component] = val;
                        component++; val = -1; count = 0;
                        if (c == '-') part = PrePart;
                        if (c == '+') part = BmPart;
                    }
                    else if (Characters.IsDigit(c))
                    {
                        var digit = (int)(c - '0');
                        if (val == 0 && slashesUsed == 0) return Null();
                        val = val < 0 ? digit : unchecked(10 * val + digit);
                        count++;
                    }
                    else
                    {
                        return Null();
                    }
                    break;
                case PrePart:
                    if (c == '.')
                    {
                        if (!AddPrerelease(ref v, prerelease)) return Null();
                    }
                    else if (c == '+')
                    {
                        if (!AddPrerelease(ref v, prerelease)) return Null();
                        part = BmPart;
                    }
                    else
                    {
                        Streams.PutC(c, prerelease);
                    }
                    break;
                case BmPart:
                    v.BuildMetadata ??= Str.New();
                    Streams.PutC(c, v.BuildMetadata);
                    break;
            }
        }
        if (part == PrePart && Str.Len(prerelease) > 0 && !AddPrerelease(ref v, prerelease)) return Null();
        if (dotsUsed > 0 && slashesUsed > 0) return Null();
        if (slashesUsed > 0)
        {
            if (component > 1) return Null();
            if (count != 6) return Null();
            v.VersionNumbers[1] = 0;
            component = 2;
        }
        if (part == MmpPart)
        {
            if (val == -1) return Null();
            if (component >= SemverNumberDepth) return Null();
            v.VersionNumbers[component] = val;
        }
        return v;
    }

    private static bool AddPrerelease(ref SemanticVersionNumber v, TextStream prerelease)
    {
        if (Str.Len(prerelease) == 0) return false;
        v.PrereleaseSegments ??= [];
        v.PrereleaseSegments.Add(Str.Duplicate(prerelease));
        Str.Clear(prerelease);
        return true;
    }

    /// <summary>
    /// Semver precedence: major, minor, patch; then a prerelease is lower than a
    /// release; then prerelease segments compared numerically if all digits, else
    /// alphabetically; then the number of segments. Build metadata is disregarded.
    /// </summary>
    public static bool Le(SemanticVersionNumber v1, SemanticVersionNumber v2)
    {
        for (var i = 0; i < SemverNumberDepth; i++)
        {
            int n1 = Floor(v1.VersionNumbers[i]), n2 = Floor(v2.VersionNumbers[i]);
            if (n1 > n2) return false;
            if (n1 < n2) return true;
        }
        var s1 = v1.PrereleaseSegments;
        var s2 = v2.PrereleaseSegments;
        int len1 = s1?.Count ?? 0, len2 = s2?.Count ?? 0;
        if (len1 == 0 && len2 > 0) return false;
        if (len1 > 0 && len2 == 0) return true;
        var i1 = 0;
        var i2 = 0;
        // As upstream, the loop body runs once even when both lists are empty,
        // comparing two absent segments, which compare as equal.
        do
        {
            var t1 = i1 < len1 ? s1![i1] : null;
            var t2 = i2 < len2 ? s2![i2] : null;
            int n1 = StrictAtoi(t1), n2 = StrictAtoi(t2);
            if (n1 >= 0 && n2 >= 0)
            {
                if (n1 < n2) return true;
                if (n1 > n2) return false;
            }
            else if (Str.Ne(t1, t2))
            {
                var c = Str.Cmp(t1, t2);
                if (c < 0) return true;
                if (c > 0) return false;
            }
            i1++;
            i2++;
        } while (i1 < len1 && i2 < len2);
        if (i1 >= len1 && i2 < len2) return true;
        if (i1 < len1 && i2 >= len2) return false;
        return true;
    }

    /// <summary>Reads unspecified major, minor or patch numbers as 0.</summary>
    public static int Floor(int n) => n < 0 ? 0 : n;

    /// <summary>The value of a text of digits only (with no leading zero), or -1.</summary>
    public static int StrictAtoi(TextStream? t)
    {
        for (var i = 0; i < Str.Len(t); i++)
            if (!Characters.IsDigit(Str.GetAt(t, i))) return -1;
        if (Str.GetFirstChar(t) == '0' && Str.Len(t) > 1) return -1;
        return Str.Atoi(t, 0);
    }

    public static bool Eq(SemanticVersionNumber v1, SemanticVersionNumber v2) => Le(v1, v2) && Le(v2, v1);

    public static bool Ne(SemanticVersionNumber v1, SemanticVersionNumber v2) => !Eq(v1, v2);

    public static bool Gt(SemanticVersionNumber v1, SemanticVersionNumber v2) => !Le(v1, v2);

    public static bool Ge(SemanticVersionNumber v1, SemanticVersionNumber v2) => Le(v2, v1);

    public static bool Lt(SemanticVersionNumber v1, SemanticVersionNumber v2) => !Ge(v1, v2);

    /// <summary>A comparison for sorting, following the <c>strcmp</c> convention.</summary>
    public static int Cmp(SemanticVersionNumber v1, SemanticVersionNumber v2)
    {
        if (Eq(v1, v2)) return 0;
        if (Gt(v1, v2)) return 1;
        return -1;
    }
}
