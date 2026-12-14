// Ported from inweb, foundation module: Chapter 7/Version Number Ranges.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>The kinds of end an interval of versions can have.</summary>
public enum RangeEndType
{
    Closed = 1,
    Open = 2,
    Infinite = 3,
    Empty = 4,
}

/// <summary>One end of a <see cref="SemverRange"/>; the value matters only for closed and open ends.</summary>
public struct RangeEnd
{
    public RangeEndType EndType;
    public SemanticVersionNumber EndValue;
}

/// <summary>An interval of versions, such as <c>[2,6)</c> (upstream's <c>semver_range</c>).</summary>
public sealed class SemverRange
{
    public RangeEnd Lower;
    public RangeEnd Upper;
}

/// <summary>Ranges of acceptable version numbers.</summary>
public static class VersionNumberRanges
{
    /// <summary>Writes a range using <c>[</c> and <c>]</c> for closed ends, <c>(</c> and <c>)</c> for open ones.</summary>
    public static void WriteRange(TextStream? output, SemverRange? r)
    {
        if (r is null) InternalErrorException.Raise("no range", "inweb/foundation-module/Chapter 7/Version Number Ranges.w", 39);
        switch (r!.Lower.EndType)
        {
            case RangeEndType.Closed:
                Streams.PutC('[', output); VersionNumbers.ToText(output, r.Lower.EndValue); Streams.PutC(',', output);
                break;
            case RangeEndType.Open:
                Streams.PutC('(', output); VersionNumbers.ToText(output, r.Lower.EndValue); Streams.PutC(',', output);
                break;
            case RangeEndType.Infinite:
                Streams.Literal(output, "(-infty,");
                break;
            case RangeEndType.Empty:
                Streams.Literal(output, "empty");
                break;
        }
        switch (r.Upper.EndType)
        {
            case RangeEndType.Closed:
                VersionNumbers.ToText(output, r.Upper.EndValue); Streams.PutC(']', output);
                break;
            case RangeEndType.Open:
                VersionNumbers.ToText(output, r.Upper.EndValue); Streams.PutC(')', output);
                break;
            case RangeEndType.Infinite:
                Streams.Literal(output, "infty)");
                break;
        }
    }

    /// <summary>The range of every version.</summary>
    public static SemverRange AnyRange() => new()
    {
        Lower = new RangeEnd { EndType = RangeEndType.Infinite, EndValue = VersionNumbers.Null() },
        Upper = new RangeEnd { EndType = RangeEndType.Infinite, EndValue = VersionNumbers.Null() },
    };

    public static bool IsAnyRange(SemverRange? r) =>
        r is null || (r.Lower.EndType == RangeEndType.Infinite && r.Upper.EndType == RangeEndType.Infinite);

    /// <summary>
    /// The versions compatible with <paramref name="v"/>: at least <paramref name="v"/>,
    /// with the same major version, so for 2.1.7 the range <c>[2.1.7,3-A)</c>.
    /// </summary>
    public static SemverRange CompatibilityRange(SemanticVersionNumber v)
    {
        var r = AnyRange();
        if (!VersionNumbers.IsNull(v))
        {
            r.Lower.EndType = RangeEndType.Closed;
            r.Lower.EndValue = v;
            r.Upper.EndType = RangeEndType.Open;
            var w = VersionNumbers.Null();
            w.VersionNumbers[0] = v.VersionNumbers[0] + 1;
            w.PrereleaseSegments = [Str.Literal("A")];
            r.Upper.EndValue = w;
        }
        return r;
    }

    public static SemverRange AtLeastRange(SemanticVersionNumber v)
    {
        var r = AnyRange();
        r.Lower.EndType = RangeEndType.Closed;
        r.Lower.EndValue = v;
        return r;
    }

    public static SemverRange AtMostRange(SemanticVersionNumber v)
    {
        var r = AnyRange();
        r.Upper.EndType = RangeEndType.Closed;
        r.Upper.EndValue = v;
        return r;
    }

    public static bool VersionGeEnd(SemanticVersionNumber v, RangeEnd e) => e.EndType switch
    {
        RangeEndType.Closed => !VersionNumbers.IsNull(v) && VersionNumbers.Ge(v, e.EndValue),
        RangeEndType.Open => !VersionNumbers.IsNull(v) && VersionNumbers.Gt(v, e.EndValue),
        RangeEndType.Infinite => true,
        _ => false,
    };

    public static bool VersionLeEnd(SemanticVersionNumber v, RangeEnd e) => e.EndType switch
    {
        RangeEndType.Closed => !VersionNumbers.IsNull(v) && VersionNumbers.Le(v, e.EndValue),
        RangeEndType.Open => !VersionNumbers.IsNull(v) && VersionNumbers.Lt(v, e.EndValue),
        RangeEndType.Infinite => true,
        _ => false,
    };

    public static bool InRange(SemanticVersionNumber v, SemverRange? r) =>
        r is null || (VersionGeEnd(v, r.Lower) && VersionLeEnd(v, r.Upper));

    /// <summary>1 if end <paramref name="e1"/> is the stricter, -1 if <paramref name="e2"/> is, 0 if equally strict.</summary>
    public static int Stricter(RangeEnd e1, RangeEnd e2, bool lower)
    {
        if (e1.EndType == RangeEndType.Empty && e2.EndType == RangeEndType.Empty) return 0;
        if (e1.EndType == RangeEndType.Empty) return 1;
        if (e2.EndType == RangeEndType.Empty) return -1;
        if (e1.EndType == RangeEndType.Infinite && e2.EndType == RangeEndType.Infinite) return 0;
        if (e1.EndType == RangeEndType.Infinite) return -1;
        if (e2.EndType == RangeEndType.Infinite) return 1;
        var c = VersionNumbers.Cmp(e1.EndValue, e2.EndValue);
        if (c != 0) return lower ? c : -c;
        if (e1.EndType == e2.EndType) return 0;
        if (e1.EndType == RangeEndType.Closed) return -1;
        return 1;
    }

    /// <summary>Narrows <paramref name="r1"/> to its intersection with <paramref name="r2"/>; true if it changed.</summary>
    public static bool IntersectRange(SemverRange r1, SemverRange r2)
    {
        var lc = Stricter(r1.Lower, r2.Lower, true);
        var uc = Stricter(r1.Upper, r2.Upper, false);
        if (lc >= 0 && uc >= 0) return false;
        if (lc < 0) r1.Lower = r2.Lower;
        if (uc < 0) r1.Upper = r2.Upper;
        if (r1.Lower.EndType == RangeEndType.Empty)
        {
            r1.Upper.EndType = RangeEndType.Empty;
        }
        else if (r1.Upper.EndType == RangeEndType.Empty)
        {
            r1.Lower.EndType = RangeEndType.Empty;
        }
        else if (r1.Lower.EndType != RangeEndType.Infinite && r1.Upper.EndType != RangeEndType.Infinite)
        {
            var c = VersionNumbers.Cmp(r1.Lower.EndValue, r1.Upper.EndValue);
            if (c > 0 || (c == 0 && (r1.Lower.EndType == RangeEndType.Open || r1.Upper.EndType == RangeEndType.Open)))
            {
                r1.Lower.EndType = RangeEndType.Empty;
                r1.Upper.EndType = RangeEndType.Empty;
            }
        }
        return true;
    }
}
