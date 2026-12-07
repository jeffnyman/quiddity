// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkLibrary.Clock.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// The date and time: the current time as a Unix timestamp, and conversions between
/// timestamps and dates in universal or local time.
/// </summary>
/// <remarks>
/// The clock and the local time zone are the <see cref="TimeProvider"/> the library was
/// given. A timestamp is a signed 64-bit count of seconds since the start of 1970 in
/// universal time, with microseconds beside it; a simple time is that count divided by a
/// factor, rounded toward negative infinity.
/// </remarks>
public sealed partial class GlkLibrary
{
    private const long TicksPerMicrosecond = TimeSpan.TicksPerSecond / 1_000_000;

    public override void CurrentTime(GlkTimeval? time)
    {
        if (time is null)
            return;
        SetTimeval(time, Split(clock.GetUtcNow()));
    }

    public override int CurrentSimpleTime(uint factor)
    {
        if (factor == 0)
        {
            Warn("current_simple_time: factor cannot be zero.");
            return 0;
        }

        return Simplify(Split(clock.GetUtcNow()).Seconds, factor);
    }

    public override void TimeToDateUtc(GlkTimeval? time, GlkDate? date) => TimeToDate(time, date, false);

    public override void TimeToDateLocal(GlkTimeval? time, GlkDate? date) => TimeToDate(time, date, true);

    public override void SimpleTimeToDateUtc(int time, uint factor, GlkDate? date) => SimpleTimeToDate(time, factor, date, false);

    public override void SimpleTimeToDateLocal(int time, uint factor, GlkDate? date) => SimpleTimeToDate(time, factor, date, true);

    public override void DateToTimeUtc(GlkDate? date, GlkTimeval? time) => DateToTime(date, time, false);

    public override void DateToTimeLocal(GlkDate? date, GlkTimeval? time) => DateToTime(date, time, true);

    public override int DateToSimpleTimeUtc(GlkDate? date, uint factor) => DateToSimpleTime(date, factor, false);

    public override int DateToSimpleTimeLocal(GlkDate? date, uint factor) => DateToSimpleTime(date, factor, true);

    /// <summary>
    /// The date of a timestamp, with the microseconds carried over, or every field -1 for a
    /// moment outside the years a date can hold.
    /// </summary>
    private void TimeToDate(GlkTimeval? time, GlkDate? date, bool local)
    {
        if (time is null || date is null)
            return;
        var seconds = ((long)time.HighSec << 32) | time.LowSec;
        SetDate(date, seconds, time.Microsec, local);
    }

    /// <summary>The date of a simple time, the timestamp divided by a factor, with no microseconds.</summary>
    private void SimpleTimeToDate(int time, uint factor, GlkDate? date, bool local)
    {
        if (date is null)
            return;
        SetDate(date, (long)time * factor, 0, local);
    }

    /// <summary>
    /// The timestamp of a date, with every field normalized: a thirteenth month is January of
    /// the next year, a zeroth day the last of the month before, and so on. The weekday is
    /// ignored. A date outside the years a time can hold gives -1 for the seconds.
    /// </summary>
    private void DateToTime(GlkDate? date, GlkTimeval? time, bool local)
    {
        if (date is null || time is null)
            return;
        SetTimeval(time, TryTimestamp(date, local, out var seconds, out var microseconds) ? (seconds, microseconds) : (-1, 0));
    }

    private int DateToSimpleTime(GlkDate? date, uint factor, bool local)
    {
        if (factor == 0)
        {
            Warn("date_to_simple_time: factor cannot be zero.");
            return 0;
        }

        if (date is null || !TryTimestamp(date, local, out var seconds, out _))
            return -1;
        return Simplify(seconds, factor);
    }

    private static void SetTimeval(GlkTimeval time, (long Seconds, int Microseconds) value)
    {
        time.HighSec = (int)(value.Seconds >> 32);
        time.LowSec = unchecked((uint)value.Seconds);
        time.Microsec = value.Microseconds;
    }

    private void SetDate(GlkDate date, long seconds, int microseconds, bool local)
    {
        if (!TryMoment(seconds, microseconds, local, out var moment))
        {
            date.Year = date.Month = date.Day = date.Weekday = -1;
            date.Hour = date.Minute = date.Second = date.Microsec = -1;
            return;
        }

        date.Year = moment.Year;
        date.Month = moment.Month;
        date.Day = moment.Day;
        date.Weekday = (int)moment.DayOfWeek;
        date.Hour = moment.Hour;
        date.Minute = moment.Minute;
        date.Second = moment.Second;
        date.Microsec = (int)(moment.Ticks % TimeSpan.TicksPerSecond / TicksPerMicrosecond);
    }

    // Rounded toward negative infinity.
    private static int Simplify(long seconds, uint factor)
    {
        var quotient = seconds / factor;
        if (seconds < 0 && seconds % factor != 0)
            quotient--;
        return unchecked((int)quotient);
    }

    // A moment as a Unix timestamp and the microseconds beyond it, which for a moment before
    // 1970 means the seconds rounded down and a positive count of microseconds after them.
    private static (long Seconds, int Microseconds) Split(DateTimeOffset moment)
    {
        var ticks = moment.UtcTicks - DateTimeOffset.UnixEpoch.UtcTicks;
        var seconds = ticks / TimeSpan.TicksPerSecond;
        var rest = ticks % TimeSpan.TicksPerSecond;
        if (rest < 0)
        {
            seconds--;
            rest += TimeSpan.TicksPerSecond;
        }

        return (seconds, (int)(rest / TicksPerMicrosecond));
    }

    // The moment a timestamp names, in universal or local time, if it is within the years a
    // date can hold.
    private bool TryMoment(long seconds, int microseconds, bool local, out DateTimeOffset moment)
    {
        // The years 1 to 9999 are what a date can hold, and the seconds are checked first so
        // that the ticks cannot overflow.
        moment = default;
        if (seconds is < -62135596800 or > 253402300799)
            return false;

        var utcTicks = DateTimeOffset.UnixEpoch.UtcTicks + (seconds * TimeSpan.TicksPerSecond) + (microseconds * TicksPerMicrosecond);
        if (utcTicks < DateTime.MinValue.Ticks || utcTicks > DateTime.MaxValue.Ticks)
            return false;

        moment = new DateTimeOffset(utcTicks, TimeSpan.Zero);
        if (!local)
            return true;

        // The zone's offset may carry the moment past either end of time, which is not a date
        // either.
        var offset = clock.LocalTimeZone.GetUtcOffset(moment);
        var wallTicks = utcTicks + offset.Ticks;
        if (wallTicks < DateTime.MinValue.Ticks || wallTicks > DateTime.MaxValue.Ticks)
            return false;

        moment = new DateTimeOffset(wallTicks, offset);
        return true;
    }

    // The fields need not be in their normal ranges: each is added to the start of the year
    // in turn, months first, so that any value of any field normalizes as a calendar would
    // have it.
    private bool TryTimestamp(GlkDate date, bool local, out long seconds, out int microseconds)
    {
        seconds = 0;
        microseconds = 0;
        if (date.Year is < 1 or > 9999)
            return false;

        try
        {
            var wall = new DateTime(date.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)
                .AddMonths(date.Month - 1)
                .AddDays(date.Day - 1)
                .AddHours(date.Hour)
                .AddMinutes(date.Minute)
                .AddSeconds(date.Second)
                .AddTicks(date.Microsec * TicksPerMicrosecond);

            // Local time is read in the zone's offset for that wall clock time.
            var offset = local ? clock.LocalTimeZone.GetUtcOffset(wall) : TimeSpan.Zero;
            (seconds, microseconds) = Split(new DateTimeOffset(wall, offset));
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
    }
}
