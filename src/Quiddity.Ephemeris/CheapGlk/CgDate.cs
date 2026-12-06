// Ported from CheapGlk 1.0.6: cgdate.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

// Note: the reference build's glk.h leaves GLK_MODULE_DATETIME undefined, so there this
// whole file compiles to nothing, and the dispatch layer has no date functions to call
// (cggestal.c still answers gestalt_DateTime with TRUE). The functions are ported anyway,
// because the Glk API here is a whole abstract class.
//
// The C library's time functions (timespec_get, gmtime_r, localtime_r, timegm, mktime)
// are emulated below, with 64-bit time_t as on the reference platform, the clock from
// Clock, and the local time zone from TimeZone.

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class CheapGlk
{
    /// <summary>C's <c>struct tm</c>.</summary>
    private struct Tm
    {
        public int tm_sec, tm_min, tm_hour, tm_mday, tm_mon, tm_year, tm_wday, tm_yday, tm_isdst;
    }

    /// <summary>Copy a POSIX tm structure to a glkdate.</summary>
    private static void GliDateFromTm(GlkDate date, ref Tm tm)
    {
        date.Year = unchecked(1900 + tm.tm_year);
        date.Month = unchecked(1 + tm.tm_mon);
        date.Day = tm.tm_mday;
        date.Weekday = tm.tm_wday;
        date.Hour = tm.tm_hour;
        date.Minute = tm.tm_min;
        date.Second = tm.tm_sec;
    }

    /// <summary>
    /// Copy a glkdate to a POSIX tm structure. This is used in the "glk_date_to_..."
    /// functions, which are supposed to normalize the glkdate. We're going to rely on the
    /// mktime() / timegm() functions to do that -- except they don't handle microseconds.
    /// So we'll have to do that normalization here, adjust the tm_sec value, and return
    /// the normalized number of microseconds.
    /// </summary>
    private static int GliDateToTm(GlkDate date, out Tm tm)
    {
        int microsec;

        tm = default;
        tm.tm_year = unchecked(date.Year - 1900);
        tm.tm_mon = unchecked(date.Month - 1);
        tm.tm_mday = date.Day;
        tm.tm_wday = date.Weekday;
        tm.tm_hour = date.Hour;
        tm.tm_min = date.Minute;
        tm.tm_sec = date.Second;
        microsec = date.Microsec;

        if (microsec >= 1000000)
        {
            tm.tm_sec = unchecked(tm.tm_sec + microsec / 1000000);
            microsec = microsec % 1000000;
        }
        else if (microsec < 0)
        {
            microsec = -1 - microsec;
            tm.tm_sec = unchecked(tm.tm_sec - (1 + microsec / 1000000));
            microsec = 999999 - (microsec % 1000000);
        }

        return microsec;
    }

    /// <summary>Convert a Unix timestamp, along with a microseconds value, to a glktimeval.</summary>
    private static void GliTimestampToTime(long timestamp, int microsec, GlkTimeval time)
    {
        // (time_t is 64 bits on the reference platform.)
        time.HighSec = unchecked((int)((timestamp >> 32) & 0xFFFFFFFF));
        time.LowSec = unchecked((uint)(timestamp & 0xFFFFFFFF));
        time.Microsec = microsec;
    }

    /// <summary>Divide a Unix timestamp by a (positive) value.</summary>
    private static int GliSimplifyTime(long timestamp, uint factor)
    {
        // We want to round towards negative infinity, which takes a little bit of fussing.
        if (timestamp >= 0)
            return unchecked((int)(timestamp / factor));
        else
            return unchecked((int)(-1 - ((-1 - timestamp) / factor)));
    }

    /// <summary>C's <c>timespec_get(&amp;ts, TIME_UTC)</c>, from <see cref="Clock"/>.</summary>
    private (long tv_sec, long tv_nsec) TimespecGet()
    {
        var now = Clock().UtcTicks - DateTimeOffset.UnixEpoch.UtcTicks;
        long sec = Math.DivRem(now, TimeSpan.TicksPerSecond, out long rem);
        if (rem < 0)
        {
            sec--;
            rem += TimeSpan.TicksPerSecond;
        }
        return (sec, rem * 100);
    }

    public override void CurrentTime(GlkTimeval? time)
    {
        var ts = TimespecGet();
        GliTimestampToTime(ts.tv_sec, (int)(ts.tv_nsec / 1000), time!);
    }

    public override int CurrentSimpleTime(uint factor)
    {
        if (factor == 0)
        {
            GliStrictWarning("current_simple_time: factor cannot be zero.");
            return 0;
        }

        var ts = TimespecGet();
        return GliSimplifyTime(ts.tv_sec, factor);
    }

    private static long TimevalTimestamp(GlkTimeval time)
    {
        long timestamp = time.LowSec;
        timestamp = unchecked(timestamp + ((long)time.HighSec << 32));
        return timestamp;
    }

    public override void TimeToDateUtc(GlkTimeval? time, GlkDate? date)
    {
        long timestamp = TimevalTimestamp(time!);
        Gmtime(timestamp, out var tm);
        GliDateFromTm(date!, ref tm);
        date!.Microsec = time!.Microsec;
    }

    public override void TimeToDateLocal(GlkTimeval? time, GlkDate? date)
    {
        long timestamp = TimevalTimestamp(time!);
        Localtime(timestamp, out var tm);
        GliDateFromTm(date!, ref tm);
        date!.Microsec = time!.Microsec;
    }

    public override void SimpleTimeToDateUtc(int time, uint factor, GlkDate? date)
    {
        long timestamp = unchecked((long)time * factor);
        Gmtime(timestamp, out var tm);
        GliDateFromTm(date!, ref tm);
        date!.Microsec = 0;
    }

    public override void SimpleTimeToDateLocal(int time, uint factor, GlkDate? date)
    {
        long timestamp = unchecked((long)time * factor);
        Localtime(timestamp, out var tm);
        GliDateFromTm(date!, ref tm);
        date!.Microsec = 0;
    }

    public override void DateToTimeUtc(GlkDate? date, GlkTimeval? time)
    {
        long timestamp;
        int microsec;

        microsec = GliDateToTm(date!, out var tm);
        tm.tm_isdst = 0;
        timestamp = Timegm(ref tm);

        GliTimestampToTime(timestamp, microsec, time!);
    }

    public override void DateToTimeLocal(GlkDate? date, GlkTimeval? time)
    {
        long timestamp;
        int microsec;

        microsec = GliDateToTm(date!, out var tm);
        tm.tm_isdst = -1;
        timestamp = Mktime(ref tm);

        GliTimestampToTime(timestamp, microsec, time!);
    }

    public override int DateToSimpleTimeUtc(GlkDate? date, uint factor)
    {
        long timestamp;

        if (factor == 0)
        {
            GliStrictWarning("date_to_simple_time_utc: factor cannot be zero.");
            return 0;
        }

        GliDateToTm(date!, out var tm);
        tm.tm_isdst = 0;
        timestamp = Timegm(ref tm);

        return GliSimplifyTime(timestamp, factor);
    }

    public override int DateToSimpleTimeLocal(GlkDate? date, uint factor)
    {
        long timestamp;

        if (factor == 0)
        {
            GliStrictWarning("date_to_simple_time_local: factor cannot be zero.");
            return 0;
        }

        GliDateToTm(date!, out var tm);
        tm.tm_isdst = -1;
        timestamp = Mktime(ref tm);

        return GliSimplifyTime(timestamp, factor);
    }

    // The C library's calendar arithmetic (proleptic Gregorian, as glibc's).

    private static long FloorDiv(long a, long b)
    {
        long q = a / b;
        if ((a % b != 0) && ((a < 0) != (b < 0)))
            q--;
        return q;
    }

    /// <summary>Days from 1970-01-01 to the given date (month 1 to 12).</summary>
    private static long DaysFromCivil(long y, long m, long d)
    {
        y -= m <= 2 ? 1 : 0;
        long era = FloorDiv(y, 400);
        long yoe = y - era * 400;
        long doy = (153 * (m + (m > 2 ? -3 : 9)) + 2) / 5 + d - 1;
        long doe = yoe * 365 + yoe / 4 - yoe / 100 + doy;
        return era * 146097 + doe - 719468;
    }

    /// <summary>
    /// C's <c>gmtime_r</c>. (glibc fails, leaving the tm unset, when the year does not fit
    /// in an int; this port then wraps the year.)
    /// </summary>
    private static void Gmtime(long t, out Tm tm)
    {
        tm = default;
        long days = FloorDiv(t, 86400);
        long rem = t - days * 86400;
        tm.tm_hour = (int)(rem / 3600);
        tm.tm_min = (int)(rem % 3600 / 60);
        tm.tm_sec = (int)(rem % 60);
        tm.tm_wday = (int)(((days + 4) % 7 + 7) % 7); // 1970-01-01 was a Thursday

        // civil_from_days
        long z = days + 719468;
        long era = FloorDiv(z, 146097);
        long doe = z - era * 146097;
        long yoe = (doe - doe / 1460 + doe / 36524 - doe / 146096) / 365;
        long y = yoe + era * 400;
        long doy = doe - (365 * yoe + yoe / 4 - yoe / 100);
        long mp = (5 * doy + 2) / 153;
        long d = doy - (153 * mp + 2) / 5 + 1;
        long m = mp < 10 ? mp + 3 : mp - 9;
        if (m <= 2) y++;

        tm.tm_year = unchecked((int)(y - 1900));
        tm.tm_mon = (int)(m - 1);
        tm.tm_mday = (int)d;
        tm.tm_yday = (int)(DaysFromCivil(y, m, d) - DaysFromCivil(y, 1, 1));
        tm.tm_isdst = 0;
    }

    /// <summary>The offset of <see cref="TimeZone"/> from UTC at instant <paramref name="t"/>, in seconds.</summary>
    private long UtcOffsetAt(long t)
    {
        const long minT = -62135596800; // 0001-01-01
        const long maxT = 253402300799; // 9999-12-31
        if (t < minT || t > maxT)
            return (long)TimeZone.BaseUtcOffset.TotalSeconds;
        var instant = DateTimeOffset.FromUnixTimeSeconds(t);
        return (long)TimeZone.GetUtcOffset(instant).TotalSeconds;
    }

    /// <summary>C's <c>localtime_r</c>, in <see cref="TimeZone"/>.</summary>
    private void Localtime(long t, out Tm tm)
    {
        long off = UtcOffsetAt(t);
        Gmtime(unchecked(t + off), out tm);
        tm.tm_isdst = off != (long)TimeZone.BaseUtcOffset.TotalSeconds ? 1 : 0;
    }

    /// <summary>
    /// The timestamp of a broken-down time taken as UTC, with every field normalized as
    /// glibc's mktime does: months beyond 0 to 11 carry into years, and days, hours,
    /// minutes and seconds add linearly.
    /// </summary>
    private static long TmToSeconds(ref Tm tm)
    {
        long mon = tm.tm_mon;
        long year = (long)tm.tm_year + 1900 + FloorDiv(mon, 12);
        mon -= FloorDiv(mon, 12) * 12;
        long days = DaysFromCivil(year, mon + 1, 1) + (tm.tm_mday - 1L);
        return days * 86400 + tm.tm_hour * 3600L + tm.tm_min * 60L + tm.tm_sec;
    }

    /// <summary>C's <c>timegm</c>: normalizes the tm, and returns its timestamp as UTC.</summary>
    private static long Timegm(ref Tm tm)
    {
        long t = TmToSeconds(ref tm);
        Gmtime(t, out tm);
        return t;
    }

    /// <summary>
    /// C's <c>mktime</c>, in <see cref="TimeZone"/>, with tm_isdst -1 (determine whether
    /// summer time applies). glibc finds the instant by successive guesses at the offset;
    /// this does the same. Where the local time is skipped or repeated by a change of
    /// offset, the result may differ from glibc's.
    /// </summary>
    private long Mktime(ref Tm tm)
    {
        long local = TmToSeconds(ref tm);
        long t = local - UtcOffsetAt(local);
        for (int i = 0; i < 4; i++)
        {
            long t2 = local - UtcOffsetAt(t);
            if (t2 == t)
                break;
            t = t2;
        }
        Localtime(t, out tm);
        return t;
    }
}
#pragma warning restore CA1707
