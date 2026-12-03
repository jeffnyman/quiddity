// Ported from Inform 7, values module: Chapter 3/Times of Day.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public Kind? KTime; // K_time
    public Kind? KTimePeriod; // K_time_period
}

public sealed partial class ValuesNonterminals
{
    private int SLiteralTimeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_literal_time_NTMC");

    private int ElapsedTimeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("elapsed_time_NTMC");

    private int ClockTimeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("clock_time_NTMC");

    private int AmPmC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("am_pm_NTMC");

    private int DigitalClockTimeR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("digital_clock_time_NTMR");

    private int ContinentalClockTimeR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("continental_clock_time_NTMR");
}

public static partial class TimesOfDay
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("TimesOfDay__start");

    public static int TimesNewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("TimesOfDay__times_new_base_kind_notify");

    public static Kind? Kind(CompilerModule cm) =>
        throw Seam.NotPorted("TimesOfDay__kind");

    public static Kind? TimePeriod(CompilerModule cm) =>
        throw Seam.NotPorted("TimesOfDay__time_period");

    public static ParseNode? ElapsedTimeRvalue(CompilerModule cm, int N, Wording W) =>
        throw Seam.NotPorted("TimesOfDay__elapsed_time_rvalue");
}
