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

    public void Begin() => Begin(DateTime.Now);

    /// <summary>
    /// Begins as if the run began at <paramref name="present"/>, local time: so that a run
    /// can reproduce one made at another time, as the tests do.
    /// </summary>
    public void Begin(DateTime present)
    {
        Present = present;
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

    // ------------------------------------------------------------------------
    // Stopwatch timings

    /// <summary>
    /// The processor time used so far, in microseconds: upstream's <c>clock()</c>, whose
    /// <c>CLOCKS_PER_SEC</c> is a million on POSIX systems. Tests can replace it.
    /// </summary>
    public Func<long> Clock { get; set; } = () => (long)Environment.CpuUsage.TotalTime.TotalMicroseconds;

    private const int ClocksPerSecond = 1000000;

    /// <summary>
    /// Starts a stopwatch for an event, optionally as a stage within another event,
    /// which must be under way.
    /// </summary>
    public StopwatchTimer StartStopwatch(StopwatchTimer? within, TextStream? name)
    {
        var st = new StopwatchTimer(Str.Duplicate(name));
        st.StartTime = Clock();
        st.EndTime = st.StartTime;
        st.Running = true;
        if (within is not null)
        {
            if (!within.Running) InternalErrorException.Raise("stopwatch started in event not under way", "inweb/foundation-module/Chapter 3/Time.w", 155);
            within.StagesChronological.Add(st);
        }
        return st;
    }

    /// <summary>
    /// Stops a stopwatch, returning the total time it has run, in centiseconds, and
    /// sorting its stages into decreasing order of time taken.
    /// </summary>
    public int StopStopwatch(StopwatchTimer st)
    {
        if (!st.Running) InternalErrorException.Raise("already stopped", "inweb/foundation-module/Chapter 3/Time.w", 166);
        st.Running = false;
        st.EndTime = Clock();
        // As C: each clock reading is cast to a (32-bit) int before subtracting.
        st.TimeTaken += unchecked((int)st.EndTime - (int)st.StartTime) / (ClocksPerSecond / 100);
        if (st.StagesChronological.Count > 0)
        {
            var sorted = new List<StopwatchTimer>(st.StagesChronological);
            // Upstream sorts with qsort, which is not stable; but its comparison can tie
            // only between stages with the same name and time, which print identically
            // apart from their own stages. Those are kept in chronological order here.
            var order = new Dictionary<StopwatchTimer, int>(ReferenceEqualityComparer.Instance);
            for (int i = 0; i < sorted.Count; i++) order[sorted[i]] = i;
            sorted.Sort((a, b) =>
            {
                int c = CompareWatches(a, b);
                return c != 0 ? c : order[a].CompareTo(order[b]);
            });
            st.StagesSorted = sorted;
        }
        return st.TimeTaken;
    }

    /// <summary>Sorts by decreasing time taken, then by event name.</summary>
    private static int CompareWatches(StopwatchTimer st1, StopwatchTimer st2)
    {
        int t1 = st1.TimeTaken, t2 = st2.TimeTaken;
        if (t1 > t2) return -1;
        if (t1 < t2) return 1;
        return Str.Cmp(st1.Event, st2.Event);
    }

    /// <summary>Restarts a stopped stopwatch, so that further time is added to it.</summary>
    public void ResumeStopwatch(StopwatchTimer st)
    {
        if (st.Running) InternalErrorException.Raise("already running", "inweb/foundation-module/Chapter 3/Time.w", 208);
        st.Running = true;
        st.StartTime = Clock();
        st.EndTime = st.StartTime;
    }

    /// <summary>
    /// Writes to the debugging log the share of <paramref name="total"/> taken by the
    /// event and, indented beneath it, by each of its stages, largest first.
    /// </summary>
    public static void LogTiming(FoundationModule f, StopwatchTimer? st, int total)
    {
        if (st is null) return;
        int n = 1000 * st.TimeTaken / total;
        if (n <= 0) return;
        f.Log("%3d.%d%% in %S\n", n / 10, n % 10, st.Event);
        Streams.Indent(f.DebugLog);
        int t = 0, noDetails = 0;
        if (st.StagesSorted is not null)
        {
            foreach (var sst in st.StagesSorted)
            {
                noDetails++;
                t += sst.TimeTaken;
                LogTiming(f, sst, total);
            }
        }
        if (noDetails > 0)
        {
            int m = n - 1000 * t / total;
            if (m > 0) f.Log("%3d.%d%% not specifically accounted for\n", m / 10, m % 10);
        }
        Streams.Outdent(f.DebugLog);
    }
}

/// <summary>A stopwatch timing an event, and perhaps its stages (upstream's <c>stopwatch_timer</c>).</summary>
public sealed class StopwatchTimer(TextStream? eventName)
{
    public bool Running { get; internal set; }

    public TextStream? Event { get; } = eventName;

    /// <summary>The processor clock readings, in <see cref="Time.Clock"/> units.</summary>
    public long StartTime { get; internal set; }

    public long EndTime { get; internal set; }

    /// <summary>The total time run so far, in centiseconds.</summary>
    public int TimeTaken { get; internal set; }

    /// <summary>The stages, in the order they were started.</summary>
    public List<StopwatchTimer> StagesChronological { get; } = [];

    /// <summary>The stages in decreasing order of time taken, once the stopwatch has stopped; else null.</summary>
    public List<StopwatchTimer>? StagesSorted { get; internal set; }
}
