// Ported from CheapGlk 1.0.6: glk.h, gi_dispa.h and glkstart.h (their types).
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// The dispatch layer's rock for an object or array: <c>gidispatch_rock_t</c>, a union of
/// an integer and a pointer. The program which registers objects decides which it uses.
/// </summary>
public struct DispatchRock
{
    public uint Num;
    public object? Ptr;
}

/// <summary>
/// A Glk object, which the dispatch layer registers: the base of <c>winid_t</c>,
/// <c>strid_t</c>, <c>frefid_t</c> and <c>schanid_t</c>. Each library defines its own
/// subclasses, with its own fields (CheapGlk's <c>window_t</c> and so on).
/// </summary>
public abstract class GlkObject
{
    /// <summary>The rock the dispatch layer gave this object when it was registered.</summary>
    public DispatchRock DispRock;
}

/// <summary><c>winid_t</c>.</summary>
public abstract class GlkWindow : GlkObject;

/// <summary><c>strid_t</c>.</summary>
public abstract class GlkStream : GlkObject;

/// <summary><c>frefid_t</c>.</summary>
public abstract class GlkFileRef : GlkObject;

/// <summary><c>schanid_t</c>.</summary>
public abstract class GlkSoundChannel : GlkObject;

/// <summary><c>event_t</c>.</summary>
public sealed class GlkEvent
{
    public uint Type;
    public GlkWindow? Win;
    public uint Val1, Val2;
}

/// <summary><c>stream_result_t</c>.</summary>
public sealed class StreamResult
{
    public uint ReadCount;
    public uint WriteCount;
}

/// <summary><c>glktimeval_t</c>.</summary>
public sealed class GlkTimeval
{
    public int HighSec;
    public uint LowSec;
    public int Microsec;
}

/// <summary><c>glkdate_t</c>.</summary>
public sealed class GlkDate
{
    public int Year;
    public int Month;
    public int Day;
    public int Weekday;
    public int Hour;
    public int Minute;
    public int Second;
    public int Microsec;
}

/// <summary>
/// Thrown by <c>glk_exit</c>, which in C ends the process: the runner which started the
/// program catches it. <see cref="Code"/> is the process's exit code.
/// </summary>
public sealed class GlkExitException(int code) : Exception("glk_exit")
{
    public int Code { get; } = code;
}

/// <summary><c>glkunix_argumentlist_t</c>: a command-line option a program accepts.</summary>
public sealed record GlkunixArgument(string Name, int ArgType, string Desc);

/// <summary>The <c>glkunix_arg_</c> constants of <c>glkstart.h</c>.</summary>
#pragma warning disable CA1707 // C names, kept for traceability
public static class GlkunixArg
{
    public const int glkunix_arg_End = 0;
    public const int glkunix_arg_ValueFollows = 1;
    public const int glkunix_arg_NoValue = 2;
    public const int glkunix_arg_ValueCanFollow = 3;
    public const int glkunix_arg_NumberValue = 4;
}
#pragma warning restore CA1707

/// <summary><c>glkunix_startup_t</c>: the arguments left for the program.</summary>
public sealed class GlkunixStartup
{
    public int Argc;
    public string[] Argv = [];
}

/// <summary>
/// What a program linked with a Unix Glk library provides (<c>glkstart.h</c>): the options
/// it takes, its startup code, and <c>glk_main</c>. The library's <c>main</c> parses the
/// command line, calls <see cref="StartupCode"/>, then <see cref="GlkMain"/>.
/// </summary>
public interface IGlkUnixProgram
{
    /// <summary><c>glkunix_arguments</c>, without its terminating <c>glkunix_arg_End</c> entry.</summary>
    IReadOnlyList<GlkunixArgument> Arguments { get; }

    /// <summary><c>glkunix_startup_code</c>: false to exit at once.</summary>
    bool StartupCode(GlkunixStartup data);

    /// <summary><c>glk_main</c>.</summary>
    void GlkMain();
}
