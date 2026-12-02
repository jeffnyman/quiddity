// Ported from inweb, foundation module: Chapter 3/Time.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>The feasts which Inform observes.</summary>
public enum Feast
{
    Christmas = 1,
    Easter = 2,
    None = 3,
}

/// <summary>The time of day at which the run began, which can be fixed for testing (upstream's <c>Time::</c>).</summary>
public sealed class Time
{
    public Time() => Begin();

    /// <summary>The local date and time at which the run began, or the fixed time.</summary>
    public DateTime Present { get; private set; }

    /// <summary>Whether the time has been fixed by <c>-fixtime</c>.</summary>
    public bool Fixed { get; private set; }

    public void Begin()
    {
        Present = DateTime.Now;
        Fixed = false;
    }

    /// <summary>
    /// Fixes the time for testing, at 11 a.m. local time. Upstream's comment says
    /// 28 March 2016, Inform's birthday, but its code sets the C month number 3, which
    /// is April; this reproduces the code.
    /// </summary>
    public void Fix()
    {
        Present = new DateTime(2016, 4, 28, 11, 0, 0, DateTimeKind.Local);
        Fixed = true;
    }

    /// <summary>The date of Easter Sunday in a year, by J.-M. Oudin's algorithm.</summary>
    public static void Easter(int year, out int d, out int m)
    {
        int c, y, k, i, n, j, l;
        y = year;
        c = y / 100;
        n = y - 19 * (y / 19);
        k = (c - 17) / 25;
        i = c - c / 4 - (c - k) / 3 + 19 * n + 15;
        i -= 30 * (i / 30);
        i -= (i / 28) * (1 - (i / 28) * (29 / (i + 1)) * ((21 - n) / 11));
        j = y + y / 4 + i + 2 - c + c / 4;
        j -= 7 * (j / 7);
        l = i - j;
        m = 3 + (l + 40) / 44;
        d = l + 28 - 31 * (m / 4);
    }

    /// <summary>
    /// Whether the season's merry. As upstream, the call to <see cref="Easter"/> passes
    /// its day and month in the opposite order to its parameters, and this is reproduced.
    /// </summary>
    public Feast CurrentFeast()
    {
        var thisMonth = Present.Month;
        var thisDay = Present.Day;
        var thisYear = Present.Year;
        Easter(thisYear, out var m, out var d);
        if (thisMonth == m && thisDay >= d - 2 && thisDay <= d + 1) return Feast.Easter;
        if (thisYear == 2018 && thisMonth == 3 && thisDay >= 30) return Feast.Easter;
        if (thisMonth == 12 && thisDay >= 25) return Feast.Christmas;
        return Feast.None;
    }
}
