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
    private int SLiteralTimeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = TimesOfDay.ElapsedTimeRvalue(cm, unchecked(-r[1]), w); break;
            case 1: xp = TimesOfDay.ElapsedTimeRvalue(cm, r[1], w); break;
            case 2: xp = Rvalues.FromTime(cm, r[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ElapsedTimeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = unchecked(60 * r[1]); break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: x = unchecked(60 * r[1] + r[2]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ClockTimeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
            case 1:
                {
                    // Vet the time for clock range
                    var timeCycles = unchecked(12 * 60 * r[2]);
                    int t = r[1], timeHours, timeMinutes;
                    if (r[0] == 0) { timeHours = t; timeMinutes = 0; }
                    else { timeHours = t / 60; timeMinutes = t % 60; }
                    if (timeHours == 0 && timeCycles > 0) return 0; // reject for example "0:01 PM"
                    if (timeHours == 12) timeHours = 0; // allow for example "12:01 AM"
                    x = unchecked(timeMinutes + 60 * timeHours + timeCycles);
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AmPmC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int DigitalClockTimeR(Wording w, ref int x, ref object? xp) => ClockTimeWithSeparator(w, ref x, ':');

    private int ContinentalClockTimeR(Wording w, ref int x, ref object? xp) => ClockTimeWithSeparator(w, ref x, 'h');

    // The common body of <digital-clock-time> and <continental-clock-time>.
    private int ClockTimeWithSeparator(Wording w, ref int x, char separator)
    {
        var cm = Module!;
        int timeMinutes, timeHours = 0;
        int ratchet = 0, colons = 0, digits = 0;
        var wd = cm.Words.Lexer.WordText(Wordings.FirstWn(w));
        for (var t = 0; wd[t] != 0; t++)
        {
            if ((t == 1 || t == 2) && wd[t] == separator && wd[t + 1] != 0)
            {
                if (ratchet >= 24) return 0;
                timeHours = ratchet;
                ratchet = 0; digits = 0;
                colons++;
            }
            else if (Characters.IsDigit(wd[t]))
            {
                ratchet = 10 * ratchet + (int)(wd[t] - '0'); digits++;
                if (ratchet >= 60 || digits > 2) return 0;
            }
            else return 0;
        }
        if (colons != 1) return 0;
        timeMinutes = ratchet;
        if (timeHours < 0 || timeHours > 12) return 0;
        if (timeMinutes < 0 || timeMinutes >= 60) return 0;
        x = timeMinutes + timeHours * 60;
        return 1;
    }
}

public static partial class TimesOfDay
{
    public static void Start(CompilerModule cm) =>
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)TimesNewBaseKindNotify);

    public static int TimesNewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "TIME_TY"))
        {
            cm.Values.KTime = newBase;
            return 1;
        }
        if (Str.EqWideString(name, "TIME_PERIOD_TY"))
        {
            cm.Values.KTimePeriod = newBase;
            return 1;
        }
        return 0;
    }

    public static Kind? Kind(CompilerModule cm) => cm.Values.KTime;

    public static Kind? TimePeriod(CompilerModule cm) => cm.Values.KTimePeriod;

    public static ParseNode? ElapsedTimeRvalue(CompilerModule cm, int N, Wording W)
    {
        if (cm.Values.KTimePeriod is not null) return Rvalues.FromTimePeriod(cm, N, W);
        else return Rvalues.FromTime(cm, N, W);
    }
}
