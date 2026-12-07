using System.Text;
using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>Helpers for the tests of <see cref="GlkLibrary"/>.</summary>
internal static class GlkTesting
{
    /// <summary>A library on a recording host, with files in memory and a clock the test sets.</summary>
    public static (GlkLibrary Glk, RecordingHost Host) Library(int width = 40, int height = 10, bool capable = false, ManualClock? clock = null, MemoryGlkFileSystem? files = null)
    {
        var host = new RecordingHost(width, height, capable);
        return (new GlkLibrary(host, files ?? new MemoryGlkFileSystem(), clock ?? new ManualClock()), host);
    }

    /// <summary>A C string: Latin-1 bytes and a terminating zero.</summary>
    public static Ptr<byte> C(string s)
    {
        var bytes = new byte[s.Length + 1];
        Encoding.Latin1.GetBytes(s, 0, s.Length, bytes, 0);
        return new Ptr<byte>(bytes);
    }

    /// <summary>A zero-terminated array of code points.</summary>
    public static Ptr<uint> U(string s)
    {
        var runes = s.EnumerateRunes().Select(r => (uint)r.Value).ToList();
        runes.Add(0);
        return new Ptr<uint>([.. runes]);
    }

    /// <summary>The id the host knows a window by.</summary>
    public static int Id(GlkWindow? window) => ((LibraryWindow)window!).Id;

    /// <summary>The size the story is told a window is.</summary>
    public static (uint Width, uint Height) Size(this GlkLibrary glk, GlkWindow? window)
    {
        var w = new Ptr<uint>(new uint[1]);
        var h = new Ptr<uint>(new uint[1]);
        glk.WindowGetSize(window, w, h);
        return (w.Value, h.Value);
    }

    /// <summary>Opens the first window, a text buffer.</summary>
    public static GlkWindow OpenMain(this GlkLibrary glk, uint rock = 1) => glk.WindowOpen(null, 0, 0, wintype_TextBuffer, rock)!;

    /// <summary>Prints a string to the current stream.</summary>
    public static void Print(this GlkLibrary glk, string s) => glk.PutString(C(s));

    /// <summary>The event select returns.</summary>
    public static GlkEvent Select(this GlkLibrary glk)
    {
        var ev = new GlkEvent();
        glk.Select(ev);
        return ev;
    }
}

/// <summary>A clock a test sets by hand, in a time zone it chooses.</summary>
internal sealed class ManualClock(DateTimeOffset? start = null, TimeZoneInfo? zone = null) : TimeProvider
{
    private DateTimeOffset now = start ?? new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => now;

    public override TimeZoneInfo LocalTimeZone => zone ?? TimeZoneInfo.Utc;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => now.UtcTicks;

    public void Advance(TimeSpan by) => now += by;
}
