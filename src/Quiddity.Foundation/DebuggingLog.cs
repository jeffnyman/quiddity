// Ported from inweb, foundation module: Chapter 2/Debugging Log.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>One aspect of the program's activity which can be logged or not (upstream's <c>debugging_aspect</c>).</summary>
public sealed class DebuggingAspect
{
    /// <summary>For example <c>memory-usage</c>.</summary>
    public TextStream HyphenatedName { get; } = Str.New();

    /// <summary>For example <c>no-memory-usage</c>.</summary>
    public TextStream NegatedName { get; } = Str.New();

    /// <summary>For example <c>memory usage</c>.</summary>
    public TextStream UnhyphenatedName { get; } = Str.New();

    /// <summary>Whether this aspect is logged.</summary>
    public bool OnOrOff { get; set; }

    /// <summary>Whether it is logged in trace mode (between asterisk sentences, in Inform).</summary>
    public bool Alternate { get; set; }
}

/// <summary>
/// The debugging log (upstream's <c>Log::</c>): the stream <see cref="FoundationModule.DebugLog"/>
/// and the table of aspects which control what is written to it.
/// </summary>
/// <remarks>
/// Aspects are numbered program-wide as upstream numbers them (its <c>*_DA</c>
/// constants), so each module declares its aspects under upstream's numbers.
/// </remarks>
public sealed class DebuggingLog(FoundationModule f)
{
    public const int DebuggingLogInclusionsDA = 0;
    public const int ShellUsageDA = 1;
    public const int MemoryUsageDA = 2;
    public const int TextFilesDA = 3;

    private readonly List<DebuggingAspect> aspects = [];

    /// <summary>The aspects, indexed by number.</summary>
    public IReadOnlyList<DebuggingAspect> Aspects => aspects;

    public void DeclareAspect(int a, string name, bool def, bool alt)
    {
        if (a < 0) InternalErrorException.Raise("aspect out of range", "inweb/foundation-module/Chapter 2/Debugging Log.w", 70);
        while (aspects.Count <= a) aspects.Add(new DebuggingAspect());
        var da = aspects[a];
        Streams.Literal(da.NegatedName, "no-");
        foreach (var rune in name.EnumerateRunes())
        {
            var c = (uint)rune.Value;
            Streams.PutC(c, da.UnhyphenatedName);
            if (Characters.IsSpaceOrTab(c)) c = '-';
            Streams.PutC(c, da.HyphenatedName);
            Streams.PutC(c, da.NegatedName);
        }
        da.OnOrOff = def;
        da.Alternate = alt;
    }

    /// <summary>Where the log will be written when opened.</summary>
    public Filename? DebugLogFilename { get; set; }

    /// <summary>Opens the log file, if a filename is set and no log is open; true if it was opened.</summary>
    public bool Open()
    {
        if (DebugLogFilename is not null && f.DebugLog is null)
        {
            var stream = Streams.OpenToFile(f, DebugLogFilename, TextEncoding.IsoLatin1);
            if (stream is null) return false;
            Begin(stream);
            return true;
        }
        return false;
    }

    /// <summary>Opens a log at a filename other than the usual one.</summary>
    public bool OpenAlternative(Filename file)
    {
        var stream = Streams.OpenToFile(f, file, TextEncoding.IsoLatin1);
        if (stream is null) return false;
        Begin(stream);
        return true;
    }

    private void Begin(TextStream stream)
    {
        f.DebugLog = stream;
        Streams.EnableDebugging(stream);
        f.Log("Debugging log of %s\n", f.ProgramName);
    }

    public void Close()
    {
        if (f.DebugLog is not null)
        {
            ShowDebuggingContents();
            Streams.Close(f.DebugLog);
            f.DebugLog = null;
        }
    }

    private string phase = "";
    private int subheading = 1;

    public void NewPhase(string p, TextStream? q)
    {
        phase = p.Length > 31 ? p[..31] : p;
        f.Log("\n\n-----------------------------------------------------\n");
        f.Log("Phase %s ... %S", p, q);
        f.Log("\n-----------------------------------------------------\n\n");
        Streams.Flush(f.DebugLog);
        subheading = 1;
    }

    public void NewStage(TextStream? p)
    {
        f.Log("\n\n==== Phase %s.%d ... %S ====\n\n", phase, subheading, p);
        subheading++;
        Streams.Flush(f.DebugLog);
    }

    /// <summary>Whether an aspect is being logged; the inclusions aspect always is.</summary>
    public bool AspectSwitchedOn(int aspect)
    {
        var decision = aspect < aspects.Count && aspects[aspect].OnOrOff;
        if (aspect == DebuggingLogInclusionsDA) decision = true;
        if (decision) Streams.Flush(f.DebugLog);
        return decision;
    }

    public void SetAspect(int aspect, bool state) => aspects[aspect].OnOrOff = state;

    public void SetAllAspects(bool newState)
    {
        if (f.DebugLog is not null)
            f.LogIf(DebuggingLogInclusionsDA, "Set debugging aspect: everything -> %s\n", newState ? "TRUE" : "FALSE");
        foreach (var da in aspects) da.OnOrOff = newState;
    }

    /// <summary>
    /// Sets an aspect from its command-line form: a hyphenated name such as
    /// <c>memory-usage</c>, its negation, <c>everything</c>, <c>nothing</c>, or
    /// <c>list</c> to print the aspects.
    /// </summary>
    public bool SetAspectFromCommandLine(TextStream? name, bool giveError)
    {
        var listMode = false;
        if (Str.EqWideString(name, "everything")) { SetAllAspects(true); return true; }
        if (Str.EqWideString(name, "nothing")) { SetAllAspects(false); return true; }
        if (Str.EqWideString(name, "list")) listMode = true;
        foreach (var da in aspects)
        {
            if (Str.Eq(name, da.NegatedName))
            {
                da.OnOrOff = false;
                return true;
            }
            if (Str.Eq(name, da.HyphenatedName) || Str.Eq(name, da.UnhyphenatedName))
            {
                da.OnOrOff = true;
                return true;
            }
            if (listMode && Str.Len(da.HyphenatedName) > 0)
                f.Print("--log %S  (%s)\n", da.HyphenatedName, da.OnOrOff ? "on" : "off");
        }
        if (!listMode && giveError)
            f.Print("No such debugging log aspect as '%S'.\n(Try running -log list for a list of the valid aspects.)\n", name);
        return listMode;
    }

    /// <summary>Enters or leaves trace mode, exchanging each aspect's two settings.</summary>
    public void TracingOn(bool starred, TextStream? heading)
    {
        if (starred) f.Log("\n*** Entering sentence trace mode: %S ***\n", heading);
        else f.Log("\n*** Leaving sentence trace mode: %S ***\n\n", heading);
        foreach (var da in aspects) (da.OnOrOff, da.Alternate) = (da.Alternate, da.OnOrOff);
    }

    public void ShowDebuggingSettingsWithState(bool state)
    {
        var c = 0;
        foreach (var da in aspects)
            if (da.OnOrOff == state)
            {
                c++;
                f.Log("  %S", da.HyphenatedName);
                if (c % 6 == 0) f.Log("\n");
            }
        f.Log(c == 0 ? "  (nothing)\n" : "\n");
    }

    public void ShowDebuggingContents()
    {
        if (!AspectSwitchedOn(DebuggingLogInclusionsDA)) return;
        f.Log("\n\nThat concludes the debugging log from this run.\nIts contents were as follows -\n\n");
        f.Log("Included:\n");
        ShowDebuggingSettingsWithState(true);
        f.Log("Omitted:\n");
        ShowDebuggingSettingsWithState(false);
    }
}
