// Ported from inweb, foundation module: Chapter 3/Command Line Arguments.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>The kinds of command-line switch (upstream's <c>*_CLSF</c> values).</summary>
public enum SwitchForm
{
    /// <summary>Does something.</summary>
    Action = 1,
    /// <summary>Sets a flag true.</summary>
    BooleanOn = 2,
    /// <summary>Sets a flag false.</summary>
    BooleanOff = 3,
    /// <summary>Sets an integer: <c>-name=N</c>.</summary>
    Numerical = 4,
    /// <summary>Sets a text: <c>-name=X</c>.</summary>
    Textual = 5,
}

/// <summary>A command-line switch (upstream's <c>command_line_switch</c>).</summary>
public sealed class CommandLineSwitch
{
    public int SwitchId { get; init; }

    /// <summary>For example <c>no-verbose</c>.</summary>
    public required TextStream SwitchName { get; init; }

    /// <summary>The name used to sort <c>-help</c> output: <c>verbose_</c> for <c>no-verbose</c>.</summary>
    public required TextStream SwitchSortName { get; init; }

    public required TextStream HelpText { get; init; }

    /// <summary>1 for a switch alone, 2 for one followed by an argument.</summary>
    public int Valency { get; init; }

    public SwitchForm Form { get; set; }

    public int SwitchGroup { get; init; }

    /// <summary>For booleans: whether this is the default state.</summary>
    public bool ActiveByDefault { get; set; }

    /// <summary>For the negative of a boolean pair: the positive switch.</summary>
    public CommandLineSwitch? Negates { get; set; }
}

/// <summary>A subcommand, such as <c>compile</c>, with its own switches (upstream's <c>command_line_subcommand</c>).</summary>
public sealed class CommandLineSubcommand
{
    public int SubcommandId { get; init; }

    public required TextStream CommandName { get; init; }

    public TextStream? Heading { get; set; }

    internal Dict ClsDictionary { get; } = Dictionaries.New(32, false);

    public List<CommandLineSwitch> ClsList { get; } = [];
}

/// <summary>Called for each switch read: its ID, its numerical or boolean value (or -1), and its argument.</summary>
public delegate void SwitchHandler(int id, int value, TextStream? argument);

/// <summary>Called for each bareword read: its position among the barewords, and its text.</summary>
public delegate void BarewordHandler(int number, TextStream text);

/// <summary>
/// Declaring and reading command-line switches (upstream's <c>CommandLine::</c>).
/// Switches are written <c>-name</c>, <c>-name X</c>, <c>-name=X</c> or
/// <c>-name=N</c>; anything else is a bareword. Further switches can be read from a file.
/// </summary>
/// <remarks>
/// Switch and group IDs are the client's choice, except that the foundation's own
/// switches use the IDs below, and its group is <see cref="FoundationClsg"/>.
/// </remarks>
public sealed class CommandLine
{
    public const int NoClsub = 0;
    public const int NoCommandClsub = 1;

    public const int NoClsg = 0;
    public const int FoundationClsg = 1;

    public const int LogClsw = 0;
    public const int VersionClsw = 1;
    public const int CrashClsw = 2;
    public const int HelpClsw = 3;
    public const int FixtimeClsw = 4;
    public const int AtClsw = 5;
    public const int LocaleClsw = 6;

    private const int BogusClsn = -12345678;

    private readonly FoundationModule f;
    private readonly List<CommandLineSubcommand> subcommands = [];
    private CommandLineSubcommand? current;
    private CommandLineSubcommand? empty;
    private int currentSwitchGroup = -1;
    private readonly SortedDictionary<int, TextStream?> switchGroupNames = [];

    internal CommandLine(FoundationModule f)
    {
        this.f = f;
        BeginGroup(FoundationClsg, null);
        DeclareSwitch(LogClsw, "log", 2, "write the debugging log to include diagnostics on X");
        DeclareSwitch(VersionClsw, "version", 1, "print out version number");
        DeclareBooleanSwitch(CrashClsw, "crash", 1, "intentionally crash on internal errors, for backtracing", false);
        DeclareSwitch(HelpClsw, "help", 1, "print general help information");
        DeclareBooleanSwitch(FixtimeClsw, "fixtime", 1, "pretend the time is 11 a.m. on 28 March 2016 for testing", false);
        DeclareSwitch(AtClsw, "at", 2, "specify that this tool is installed at X");
        DeclareSwitch(LocaleClsw, "locale", 2, "set locales as 'L=E', L being shell or console, E platform, utf-8 or iso-latin1");
        EndGroup();
    }

    // ------------------------------------------------------------------------
    // Subcommands

    private CommandLineSubcommand NewSubcommand(int id, string? name)
    {
        var sub = new CommandLineSubcommand { SubcommandId = id, CommandName = Str.NewFromWideString(name) };
        subcommands.Add(sub);
        return sub;
    }

    private CommandLineSubcommand EmptySubcommand => empty ??= NewSubcommand(NoCommandClsub, null);

    public void BeginSubcommand(int id, string name)
    {
        if (current is not null && current != EmptySubcommand)
            InternalErrorException.Raise("must finish declaring one subcommand before starting another", "inweb/foundation-module/Chapter 3/Command Line Arguments.w", 57);
        current = NewSubcommand(id, name);
    }

    public CommandLineSubcommand CurrentSubcommand => current ??= EmptySubcommand;

    public void DeclareHeading(string heading) => CurrentSubcommand.Heading = Str.NewFromWideString(heading);

    private void AddToCurrentSubcommand(CommandLineSwitch cls)
    {
        var sub = CurrentSubcommand;
        Dictionaries.Create(sub.ClsDictionary, cls.SwitchName);
        Dictionaries.WriteValue(sub.ClsDictionary, cls.SwitchName, cls);
        sub.ClsList.Add(cls);
    }

    private CommandLineSwitch? FindCls(CommandLineSubcommand? context, TextStream? opt)
    {
        context ??= EmptySubcommand;
        if (Dictionaries.Find(context.ClsDictionary, opt) is null) return null;
        return (CommandLineSwitch?)Dictionaries.ReadValue(context.ClsDictionary, opt);
    }

    public void EndSubcommand()
    {
        EndGroup();
        current = EmptySubcommand;
    }

    // ------------------------------------------------------------------------
    // Groups and switches

    public void BeginGroup(int id, TextStream? name)
    {
        currentSwitchGroup = id;
        switchGroupNames[id] = name;
    }

    public void ResumeGroup(int id)
    {
        currentSwitchGroup = id;
        switchGroupNames.TryAdd(id, null);
    }

    public void EndGroup() => currentSwitchGroup = NoClsg;

    public CommandLineSwitch DeclareSwitch(int id, string name, int valency, string help) =>
        DeclareSwitchP(id, Str.NewFromWideString(name), valency, Str.NewFromWideString(help));

    public CommandLineSwitch DeclareSwitchP(int id, TextStream name, int valency, TextStream help)
    {
        if (currentSwitchGroup == -1) currentSwitchGroup = NoClsg;
        var sortName = Str.Duplicate(name);
        if (Str.BeginsWithWideString(name, "no-"))
        {
            Str.DeleteNCharacters(sortName, 3);
            Streams.PutC('_', sortName);
        }
        var cls = new CommandLineSwitch
        {
            SwitchId = id,
            SwitchName = name,
            SwitchSortName = sortName,
            HelpText = help,
            Valency = valency,
            Form = SwitchForm.Action,
            SwitchGroup = currentSwitchGroup,
        };
        AddToCurrentSubcommand(cls);
        return cls;
    }

    /// <summary>Declares a pair of switches such as <c>-destroy-world</c> and <c>-no-destroy-world</c>.</summary>
    public CommandLineSwitch DeclareBooleanSwitch(int id, string name, int valency, string help, bool active)
    {
        var cls = DeclareSwitch(id, name, valency, help);
        var neg = Str.New();
        f.WriteTo(neg, "no-%w", name);
        var negHelp = Str.New();
        f.WriteTo(negHelp, "don't %w", help);
        var negated = DeclareSwitchP(id, neg, valency, negHelp);
        cls.Form = SwitchForm.BooleanOn;
        negated.Form = SwitchForm.BooleanOff;
        negated.Negates = cls;
        if (active) cls.ActiveByDefault = true;
        else negated.ActiveByDefault = true;
        return cls;
    }

    public void DeclareNumericalSwitch(int id, string name, int valency, string help) =>
        DeclareSwitch(id, name, valency, help).Form = SwitchForm.Numerical;

    public void DeclareTextualSwitch(int id, string name, int valency, string help) =>
        DeclareSwitch(id, name, valency, help).Form = SwitchForm.Textual;

    // ------------------------------------------------------------------------
    // Reading

    private sealed class ReaderState
    {
        public CommandLineSubcommand? SubcommandSelected;
        public SwitchHandler? F;
        public BarewordHandler? G;
        public bool Subs;
        public int Nrt;
        public int Counter;
    }

    /// <summary>
    /// Reads the arguments (excluding the program name), then any file named by
    /// <see cref="AlsoReadFile"/>. Returns the ID of the subcommand chosen; or
    /// <see cref="NoClsub"/> if nothing substantive was asked for (only <c>-help</c>,
    /// say), in which case the tool should simply exit; or <see cref="NoCommandClsub"/>.
    /// </summary>
    public int Read(IReadOnlyList<string> args, SwitchHandler? f, BarewordHandler? g)
    {
        var crs = new ReaderState { SubcommandSelected = EmptySubcommand, F = f, G = g };
        ReadArray(crs, args);
        ReadFile(crs);
        if (crs.SubcommandSelected is not null && crs.SubcommandSelected != EmptySubcommand)
            return crs.SubcommandSelected.SubcommandId;
        return crs.Subs ? NoCommandClsub : NoClsub;
    }

    /// <summary>
    /// Reads a single switch <paramref name="opt"/> (without its leading dash), with
    /// <paramref name="arg"/> as its argument if it takes one, as a tool which parses most
    /// of its command line itself does (upstream's <c>CommandLine::read_pair</c>, called with
    /// a reader state of its own). Returns how many words were used, or 0 if
    /// <paramref name="opt"/> is not a switch.
    /// </summary>
    public int ReadPair(TextStream? opt, TextStream? arg, SwitchHandler? f) =>
        ReadPair(new ReaderState { SubcommandSelected = EmptySubcommand, F = f }, opt, arg);

    /// <summary>Applies any <c>-locale</c> switch; this must be done before anything is printed.</summary>
    public static void SetLocale(FoundationModule f, IReadOnlyList<string> args)
    {
        for (var i = 0; i < args.Count - 1; i++)
            if (args[i] == "-locale" && !f.Locales.SetLocales(args[i + 1]))
                f.Errors.Fatal("unrecognised locale");
    }

    private void ReadArray(ReaderState crs, IReadOnlyList<string> args)
    {
        for (var i = 0; i < args.Count; i++)
        {
            var switched = false;
            var p = args[i];
            while (p.StartsWith('-'))
            {
                p = p[1..];
                switched = true;
            }
            var opt = Str.NewFromWideString(p);
            var arg = Str.NewFromWideString(i + 1 < args.Count ? args[i + 1] : "");
            if (switched)
            {
                var n = ReadPair(crs, opt, arg);
                if (n == 0) this.f.Errors.FatalWithText("unknown command line switch: -%S", opt);
                i += n - 1;
            }
            else
            {
                CommandLineSubcommand? found = null;
                if (crs.Counter == 0)
                    foreach (var sub in subcommands)
                        if (Str.Len(sub.CommandName) > 0 && Str.Eq(opt, sub.CommandName)) found = sub;
                if (found is not null)
                {
                    crs.SubcommandSelected = found;
                }
                else if (Str.EqWideString(opt, "help"))
                {
                    foreach (var sub in subcommands)
                        if (Str.Eq(arg, sub.CommandName)) found = sub;
                    if (found is null) this.f.WriteTo(this.f.StdOut, "No such command as '%S'. General help:\n\n", arg);
                    else i++;
                    WriteHelp(this.f.StdOut, found);
                }
                else
                {
                    ReadOne(crs, opt);
                }
            }
            crs.Counter++;
        }
    }

    private Filename? commandLineFile;

    /// <summary>Names a file of further switches, one per line, to read after the arguments.</summary>
    public void AlsoReadFile(Filename? file) => commandLineFile = file;

    private readonly List<TextStream> commandLineLogs = [];

    /// <summary>Records a line for the debugging log, which may not yet be open.</summary>
    public void RecordLog(TextStream line) => commandLineLogs.Add(line);

    /// <summary>Writes the recorded lines to the debugging log.</summary>
    public void PlayBackLog()
    {
        foreach (var line in commandLineLogs) f.Log("%S\n", line);
    }

    private void ReadFile(ReaderState crs)
    {
        var logline = Str.New();
        f.WriteTo(logline, "Reading further switches from file: %f", commandLineFile);
        RecordLog(logline);
        if (commandLineFile is not null)
            TextFiles.Read(f, commandLineFile, false, null, false, ReadFileHelper, null, crs);
        commandLineFile = null;
        var lastline = Str.New();
        f.WriteTo(lastline, "Completed expert settings file");
        RecordLog(lastline);
    }

    /// <summary>
    /// Reads one line of a switches file: blank lines and lines beginning with <c>#</c>
    /// are ignored; otherwise a line is a switch, or a switch and its value.
    /// </summary>
    private void ReadFileHelper(TextStream text, TextFilePosition tfp, ReaderState crs)
    {
        var mr = new MatchResults();
        if (Str.IsWhitespace(text) || Regexp.Match(mr, text, " *#%c*")) return;
        var logline = Str.New();
        f.WriteTo(logline, "line %d: %S", tfp.LineCount, text);
        RecordLog(logline);
        if (Regexp.Match(mr, text, " *-*(%C+) (%c+?) *"))
        {
            var n = ReadPair(crs, mr.Exp[0], mr.Exp[1]);
            if (n == 0) f.Errors.FatalWithText("unknown command line switch: -%S", mr.Exp[0]);
            if (n == 1) f.Errors.FatalWithText("command line switch does not take value: -%S", mr.Exp[0]);
            crs.Counter += 2;
        }
        else if (Regexp.Match(mr, text, " *-*(%C+) *"))
        {
            var n = ReadPair(crs, mr.Exp[0], null);
            if (n == 0) f.Errors.FatalWithText("unknown command line switch: -%S", mr.Exp[0]);
            if (n == 2) f.Errors.FatalWithText("command line switch requires value: -%S", mr.Exp[0]);
        }
        else
        {
            f.Errors.InTextFile("illegible line in expert settings file", tfp);
            f.WriteTo(f.StdErr, "'%S'\n", text);
            crs.Counter += 1;
        }
    }

    private static void ReadOne(ReaderState crs, TextStream opt)
    {
        crs.G?.Invoke(crs.Nrt++, opt);
        crs.Subs = true;
    }

    /// <summary>Reads a switch, allowing <c>-setting=X</c> as equivalent to <c>-setting X</c>; returns its valency, or 0.</summary>
    private int ReadPair(ReaderState crs, TextStream? opt, TextStream? arg)
    {
        var optP = Str.Duplicate(opt);
        var optVal = Str.New();
        var n = BogusClsn;
        var mr = new MatchResults();
        if (Regexp.Match(mr, opt, "(%c+)=(%d+)") || Regexp.Match(mr, opt, "(%c+)=(-%d+)"))
        {
            n = Str.Atoi(mr.Exp[1], 0);
            Str.Copy(optP, mr.Exp[0]);
            Str.Copy(optVal, mr.Exp[1]);
        }
        else if (Regexp.Match(mr, opt, "(%c+)=(%c*)"))
        {
            Str.Copy(optP, mr.Exp[0]);
            Str.Copy(optVal, mr.Exp[1]);
        }
        var substantive = crs.Subs;
        var rv = ReadPairP(crs.SubcommandSelected, optP, optVal, n, arg, crs.F, ref substantive);
        crs.Subs = substantive;
        return rv;
    }

    private int ReadPairP(CommandLineSubcommand? sub, TextStream opt, TextStream optVal, int n,
        TextStream? arg, SwitchHandler? handler, ref bool substantive)
    {
        var cls = FindCls(sub, opt);
        if (cls is null)
        {
            if (sub is not null) cls = FindCls(null, opt);
            if (cls is null || cls.SwitchGroup != FoundationClsg) return 0;
        }
        if (n == BogusClsn && cls.Form == SwitchForm.Numerical)
        {
            f.Errors.FatalWithText("no value N given for -%S=N", opt);
            return cls.Valency;
        }
        if (n != BogusClsn && cls.Form != SwitchForm.Numerical)
        {
            f.Errors.FatalWithText("this is not a numerical setting: -%S", opt);
            return cls.Valency;
        }
        if (cls.Valency > 1 && Str.Len(arg) == 0)
        {
            f.Errors.FatalWithText("no argument X for -%S X", opt);
            return cls.Valency;
        }

        var innocuous = false;
        switch (cls.SwitchId)
        {
            case CrashClsw:
                if (cls.Form == SwitchForm.BooleanOn)
                {
                    f.Errors.EnterDebuggerMode();
                    innocuous = true;
                }
                break;
            case LogClsw:
                if (f.DebuggingLog.DebugLogFilename is null)
                {
                    var itn = Str.NewFromWideString(f.ProgramName);
                    f.DebuggingLog.DebugLogFilename = Filenames.In(Pathnames.FromText(itn), Str.Literal("debug-log.txt"));
                }
                f.DebuggingLog.Open();
                f.DebuggingLog.SetAspectFromCommandLine(arg, true);
                innocuous = true;
                break;
            case VersionClsw:
                f.Print("%s", f.Tool.Title);
                if (f.Tool.SemanticVersion.Length > 0) f.Print(" version %s", f.Tool.SemanticVersion);
                if (f.Tool.VersionName.Length > 0) f.Print(" '%s'", f.Tool.VersionName);
                if (f.Tool.BuildDate.Length > 0) f.Print(" (%s)", f.Tool.BuildDate);
                f.Print("\n");
                innocuous = true;
                break;
            case HelpClsw:
                WriteHelp(f.StdOut, null);
                innocuous = true;
                break;
            case FixtimeClsw:
                if (cls.Form == SwitchForm.BooleanOn) f.Time.Fix();
                break;
            case AtClsw:
                f.InstallationPathOverride = Pathnames.FromText(arg);
                break;
            case LocaleClsw:
                break; // because it was done earlier
            default:
                if (handler is not null)
                {
                    var par = -1;
                    switch (cls.Form)
                    {
                        case SwitchForm.BooleanOn: par = 1; break;
                        case SwitchForm.BooleanOff: par = 0; break;
                        case SwitchForm.Numerical: par = n; break;
                        case SwitchForm.Textual: arg = optVal; break;
                    }
                    handler(cls.SwitchId, par, arg);
                }
                break;
        }
        if (!innocuous) substantive = true;
        return cls.Valency;
    }

    // ------------------------------------------------------------------------
    // Help

    /// <summary>Writes the help text: the subcommands (if any), then the switches, sorted and grouped.</summary>
    public void WriteHelp(TextStream? output, CommandLineSubcommand? helpOn)
    {
        helpOn ??= EmptySubcommand;
        if (helpOn != EmptySubcommand) f.WriteTo(output, "%s %S\n\n", f.ProgramName, helpOn.CommandName);
        if (Str.Len(helpOn.Heading) > 0) f.WriteTo(output, "%S\n\n", helpOn.Heading);
        if (helpOn == EmptySubcommand)
        {
            var ns = 0;
            foreach (var sub in subcommands)
            {
                if (sub == EmptySubcommand) continue;
                ns++;
                if (ns == 1)
                {
                    f.WriteTo(output, "The following subcommands are available:\n\n");
                    Streams.Indent(output);
                }
                f.WriteTo(output, "%s %S\n", f.ProgramName, sub.CommandName);
            }
            if (ns > 0)
            {
                Streams.Outdent(output);
                f.WriteTo(output, "\n");
                f.WriteTo(output, "Use '%s help COMMAND' for more on each command.\n\n", f.ProgramName);
                f.WriteTo(output, "The following options are always available:\n\n");
            }
        }

        var list = new List<CommandLineSwitch>(helpOn.ClsList);
        if (helpOn != EmptySubcommand)
            list.AddRange(EmptySubcommand.ClsList.Where(c => c.SwitchGroup == FoundationClsg));
        if (list.Count == 0) return;
        var max = list.Max(c => Str.Len(c.SwitchName));
        // Upstream sorts with qsort, so ties (sort names equal but for case) keep the
        // order the reference platform's qsort gives them.
        var sorted = list.ToArray();
        QSort.Sort(sorted, static (a, b) => Str.CmpInsensitive(a.SwitchSortName, b.SwitchSortName));
        var table = new List<CommandLineSwitch>(sorted);

        var newParaNeeded = false;
        ShowOptions(output, table, NoClsg, max, ref newParaNeeded);
        foreach (var filter in switchGroupNames.Keys)
            if (filter != NoClsg && filter != FoundationClsg)
                ShowOptions(output, table, filter, max, ref newParaNeeded);
        ShowOptions(output, table, FoundationClsg, max, ref newParaNeeded);
    }

    private void ShowOptions(TextStream? output, List<CommandLineSwitch> table, int filter, int max, ref bool newParaNeeded)
    {
        if (newParaNeeded)
        {
            f.WriteTo(output, "\n");
            newParaNeeded = false;
        }
        foreach (var cls in table)
        {
            if (cls.SwitchGroup != filter) continue;
            if (cls.Form is SwitchForm.BooleanOff or SwitchForm.BooleanOn && cls.ActiveByDefault) continue;
            switchGroupNames.TryGetValue(filter, out var label);
            if (!newParaNeeded)
            {
                if (Str.Len(label) > 0) f.WriteTo(output, "%S:\n", label);
                newParaNeeded = true;
            }
            var line = Streams.NewInMemory();
            if (Str.Len(label) > 0) f.WriteTo(line, "  ");
            f.WriteTo(line, "-%S", cls.SwitchName);
            if (cls.Form == SwitchForm.Numerical) f.WriteTo(line, "=N");
            if (cls.Form == SwitchForm.Textual) f.WriteTo(line, "=X");
            if (cls.Valency > 1) f.WriteTo(line, " X");
            while (Str.Len(line) < max + 7) f.WriteTo(line, " ");
            f.WriteTo(line, "%S", cls.HelpText);
            if (cls.Form == SwitchForm.BooleanOn) f.WriteTo(line, " (default is -no-%S)", cls.SwitchName);
            if (cls.Form == SwitchForm.BooleanOff) f.WriteTo(line, " (default is -%S)", cls.Negates!.SwitchName);
            f.WriteTo(output, "%S\n", line);
        }
    }
}
