// Derived from Rezrov: tests/Rezrov.Tests/GlkDateTimeTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Tests.Glk.GlkTesting;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>The date and time functions, on a clock and time zone the test sets.</summary>
public class GlkDateTimeTests
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.CreateCustomTimeZone("test", TimeSpan.FromHours(-5), "test", "test");

    [Fact]
    public void TheCurrentTimeIsTheClocksInSecondsAndMicroseconds()
    {
        var clock = new ManualClock(DateTimeOffset.FromUnixTimeSeconds(1735689600).AddTicks(1234567));
        var (glk, _) = Library(clock: clock);
        var now = new GlkTimeval();

        glk.CurrentTime(now);

        Assert.Equal((0, 1735689600u, 123456), (now.HighSec, now.LowSec, now.Microsec));
        Assert.Equal(1735689600 / 60, glk.CurrentSimpleTime(60));
    }

    [Fact]
    public void ATimeBecomesADateInUniversalOrLocalTime()
    {
        var (glk, _) = Library(clock: new ManualClock(zone: Zone));
        var time = new GlkTimeval { LowSec = 1735689600, Microsec = 5 };
        var date = new GlkDate();

        glk.TimeToDateUtc(time, date);
        Assert.Equal((2025, 1, 1, 3, 0, 0, 0, 5), Fields(date));

        glk.TimeToDateLocal(time, date);
        Assert.Equal((2024, 12, 31, 2, 19, 0, 0, 5), Fields(date));

        glk.SimpleTimeToDateUtc(-1, 86400, date);
        Assert.Equal((1969, 12, 31, 3, 0, 0, 0, 0), Fields(date));
    }

    [Fact]
    public void ADateOutOfRangeNormalizesAsACalendarWould()
    {
        var (glk, _) = Library(clock: new ManualClock(zone: Zone));
        var date = new GlkDate { Year = 2024, Month = 13, Day = 0, Hour = 24, Minute = 0, Second = 0 };
        var time = new GlkTimeval();

        // The thirteenth month is January of 2025, its zeroth day the last of December, and
        // its twenty-fourth hour midnight of January 1st.
        glk.DateToTimeUtc(date, time);
        Assert.Equal(1735689600u, time.LowSec);

        glk.DateToTimeLocal(date, time);
        Assert.Equal(1735689600u + (5 * 3600), time.LowSec);
        Assert.Equal(-1, glk.DateToSimpleTimeUtc(new GlkDate { Year = 0 }, 1));
        Assert.Equal(1735689600 / 3600, glk.DateToSimpleTimeUtc(date, 3600));
    }

    [Fact]
    public void ASimpleTimeRoundsTowardNegativeInfinity()
    {
        var (glk, _) = Library(clock: new ManualClock(DateTimeOffset.FromUnixTimeSeconds(-90)));

        Assert.Equal(-2, glk.CurrentSimpleTime(60));
    }

    private static (int, int, int, int, int, int, int, int) Fields(GlkDate d) =>
        (d.Year, d.Month, d.Day, d.Weekday, d.Hour, d.Minute, d.Second, d.Microsec);
}
