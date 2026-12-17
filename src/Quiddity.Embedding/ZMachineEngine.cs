// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Ephemeris.ZMachine.Execution;
using Quiddity.Ephemeris.ZMachine.Input;
using Quiddity.Ephemeris.ZMachine.Screen;
using Quiddity.Ephemeris.ZMachine.Sound;
using Quiddity.Ephemeris.ZMachine.Streams;
using Quiddity.Ephemeris.ZMachine.Text;
using ZStyle = Quiddity.Ephemeris.ZMachine.Screen.TextStyle;

namespace Quiddity;

/// <summary>
/// Plays a Z-machine story (versions 3, 5 and 8) for a <see cref="PlaySession"/> with
/// Ephemeris's interpreter, being its screen, keyboard, files and speaker. The lower window
/// is a buffer window (1), whose text the session is given as the story prints it, without
/// wrapping it; the upper window is a grid window (2) above it, in a pair (3), whose
/// characters the session is given as they are placed. In Version 3 the grid's first row
/// is the status line, in reverse video, and the upper window begins below it. The screen
/// offers colors, bold, italic and a fixed-width font, and timed input.
/// </summary>
internal sealed class ZMachineEngine : ISessionEngine, IScreen, IInput, IFileChooser, ISound
{
    private const int Lower = 1;
    private const int Upper = 2;
    private const int Pair = 3;

    private readonly PlaySession session;
    private readonly Interpreter interpreter;
    private readonly string directory;
    private readonly List<IDisposable> open = [];
    private readonly Dictionary<(TextAttributes, bool), TextStyle> styles = [];
    private readonly StringBuilder text = new();
    private readonly StringBuilder grid = new();
    private TextStyle textStyle = TextStyle.Normal;
    private TextStyle gridStyle = TextStyle.Normal;
    private int gridX;
    private int gridY;
    private int width;
    private int height;
    private int upperLines;
    private int warnings;

    // [zm 8.6.1.1] Version 3's status line, which is the first row of the grid window, the
    // story's upper window being below it; and what it last showed, drawn again when the
    // grid is cleared.
    private readonly int top;
    private string? status;
    private string saveName = "story.sav";

    public ZMachineEngine(PlaySession session, byte[] story, PlayOptions options)
    {
        this.session = session;
        width = options.Width;
        height = options.Height;
        directory = Path.GetFullPath(options.WorkingDirectory ?? Directory.GetCurrentDirectory());
        top = story.Length > 0 && story[0] == 3 ? 1 : 0;

        session.SetMainWindow(Lower);
        session.Emit(new WindowOpened(Lower, WindowKind.Buffer));
        session.Emit(new WindowOpened(Upper, WindowKind.Grid));
        session.Emit(new WindowOpened(Pair, WindowKind.Pair));
        session.Emit(new WindowsArranged(Layout()));

        var settings = new InterpreterOptions
        {
            Random = options.RandomSeed is { } seed ? new RandomGenerator(seed) : new RandomGenerator(),
            Files = this,
            Sound = this,
        };
        settings = options.ZMachineOptions?.Invoke(settings) ?? settings;
        interpreter = Interpreter.Load((byte[])story.Clone(), this, this, settings);
    }

    public void Run()
    {
        try
        {
            while (!interpreter.HasQuit)
            {
                interpreter.Step();
                if (interpreter.RuntimeErrors.Count > warnings) ReportWarnings();
                session.Checkpoint();
            }
            End(EndReason.Quit, null);
        }
        catch (InvalidOperationException e) when (e.Message == GameState.StartingRoutineReturned)
        {
            // The main routine returned, which ends the story as quitting does
            End(EndReason.Quit, null);
        }
        catch (Exception e) when (e is InvalidOperationException or ArgumentException or InvalidDataException
                                      or NotSupportedException or IndexOutOfRangeException)
        {
            End(EndReason.Error, e.Message);
        }
        finally
        {
            foreach (var file in open) file.Dispose();
            open.Clear();
        }
    }

    public void Flush()
    {
        FlushText();
        FlushGrid();
    }

    private void End(EndReason reason, string? message)
    {
        Flush();
        session.Emit(new StoryEnded(reason, message));
    }

    private void ReportWarnings()
    {
        Flush();
        var errors = interpreter.RuntimeErrors;
        while (warnings < errors.Count) session.Emit(new RuntimeWarning(errors[warnings++]));
    }

    private WindowLayout Layout()
    {
        var upper = Math.Min(upperLines + top, height);
        return new WindowLayout(Pair, WindowKind.Pair, 0, 0, width, height)
        {
            Split = new WindowSplit(SplitDirection.Above, false, upper, Upper, false),
            First = new WindowLayout(Upper, WindowKind.Grid, 0, 0, width, upper),
            Second = new WindowLayout(Lower, WindowKind.Buffer, 0, upper, width, height - upper),
        };
    }

    // Output: the lower window's text is gathered into runs of one style, and the upper
    // window's characters into runs along a row, so that a pause carries few events. Only
    // one run is held at a time, which keeps the events in the order the story made them.

    private void Append(string s, TextStyle style)
    {
        FlushGrid();
        if (text.Length > 0 && style != textStyle) FlushText();
        textStyle = style;
        text.Append(s);
    }

    private void FlushText()
    {
        if (text.Length == 0) return;
        session.Emit(new TextPrinted(Lower, text.ToString(), textStyle));
        text.Clear();
    }

    private void FlushGrid()
    {
        if (grid.Length == 0) return;
        session.Emit(new GridTextWritten(Upper, gridX, gridY, grid.ToString(), gridStyle));
        grid.Clear();
    }

    /// <summary>
    /// The style of text in the given attributes: Glk's nearest style, and the colors, where
    /// black on white, the screen's defaults, are the defaults.
    /// </summary>
    private TextStyle StyleOf(TextAttributes attributes, bool inGrid)
    {
        if (styles.TryGetValue((attributes, inGrid), out var style)) return style;
        var z = attributes.Style;
        var bold = z.HasFlag(ZStyle.Bold);
        var italic = z.HasFlag(ZStyle.Italic);
        var fixedPitch = attributes.IsFixedPitch;
        var name = italic ? GlkStyle.Emphasized
            : bold ? GlkStyle.Subheader
            : fixedPitch && !inGrid ? GlkStyle.Preformatted
            : GlkStyle.Normal;
        style = new TextStyle(name, bold, italic, fixedPitch, z.HasFlag(ZStyle.ReverseVideo),
            Color(attributes.Foreground, DefaultForeground), Color(attributes.Background, DefaultBackground));
        styles[(attributes, inGrid)] = style;
        return style;

        static int? Color(ScreenColor color, ScreenColor byDefault)
        {
            if (color == byDefault || !ScreenColors.IsActualColor(color)) return null;
            var t = ScreenColors.ToTrueColor(color);
            int red = t & 0x1F, green = (t >> 5) & 0x1F, blue = (t >> 10) & 0x1F;
            return (Eight(red) << 16) | (Eight(green) << 8) | Eight(blue);

            static int Eight(int five) => (five * 255 + 15) / 31;
        }
    }

    // IScreen

    public int Width => width;

    public int Height => height;

    public ScreenCapabilities Capabilities =>
        ScreenCapabilities.Colors | ScreenCapabilities.Bold | ScreenCapabilities.Italic | ScreenCapabilities.FixedPitch;

    public ScreenColor DefaultForeground => ScreenColor.Black;

    public ScreenColor DefaultBackground => ScreenColor.White;

    public bool CanPrint(char character) => !char.IsSurrogate(character);

    public void Print(string s, TextAttributes attributes) => Append(s, StyleOf(attributes, false));

    public void NewLine() => Append("\n", text.Length > 0 ? textStyle : TextStyle.Normal);

    public void EraseLowerWindow(ScreenColor background)
    {
        // Reported by WindowErased, which says which windows were erased
    }

    public void EraseToEndOfLine(ScreenColor background)
    {
        // A buffer window has no lines to erase
    }

    public void MorePrompt()
    {
        // Never asked for: the screen neither wraps nor pages
    }

    public void UpdateUpperWindow(ScreenModel model)
    {
        // Its characters are reported as they are placed
    }

    public void WindowSplit(int lines)
    {
        Flush();
        upperLines = lines;
        session.Emit(new WindowsArranged(Layout()));

        // [zm 8.6.1.1.2] In Version 3 the upper window is cleared when it is given lines
        if (top > 0 && lines > 0) ClearGrid();
    }

    public void StatusLineShown(StatusLine line)
    {
        Flush();
        status = line.Layout(width);
        DrawStatus();
    }

    // The grid cleared, with the status line drawn again if there is one.
    private void ClearGrid()
    {
        session.Emit(new WindowCleared(Upper));
        DrawStatus();
    }

    private void DrawStatus()
    {
        if (status is not null) session.Emit(new GridTextWritten(Upper, 0, 0, status, new TextStyle(Reverse: true)));
    }

    public void UpperCursorMoved(int row, int column)
    {
        Flush();
        session.Emit(new GridCursorMoved(Upper, column - 1, row - 1 + top));
    }

    public void UpperPrinted(int row, int column, char character, TextAttributes attributes)
    {
        FlushText();
        var style = StyleOf(attributes, true);
        if (grid.Length > 0 && (row - 1 + top != gridY || column - 1 != gridX + grid.Length || style != gridStyle)) FlushGrid();
        if (grid.Length == 0)
        {
            gridX = column - 1;
            gridY = row - 1 + top;
            gridStyle = style;
        }
        grid.Append(character);
    }

    public void WindowErased(int window)
    {
        Flush();
        switch (window)
        {
            case -1:
                ClearGrid();
                session.Emit(new WindowCleared(Lower));
                upperLines = 0;
                session.Emit(new WindowsArranged(Layout()));
                break;
            case -2:
                ClearGrid();
                session.Emit(new WindowCleared(Lower));
                break;
            case ScreenModel.Lower:
                session.Emit(new WindowCleared(Lower));
                break;
            case ScreenModel.Upper:
                ClearGrid();
                break;
        }
    }

    public void UpperLineErased(int row, int column)
    {
        Flush();
        if (column <= width)
            session.Emit(new GridTextWritten(Upper, column - 1, row - 1 + top, new string(' ', width - column + 1), TextStyle.Normal));
    }

    public void GameEnded() => Flush();

    // IInput

    public bool SupportsTimedInput => true;

    public LineInput ReadLine(LineInputRequest request)
    {
        var initial = ToText(request.Initial);
        var window = interpreter.Screen.CurrentWindow == ScreenModel.Upper ? Upper : Lower;
        var line = new LineRequest(window, request.MaxLength, initial) { Terminators = Terminators(request.Terminators) };
        while (true)
        {
            switch (session.WaitForInput([line], request.Timer?.Interval))
            {
                case LineAnswer answer:
                    var typed = answer.Text.Replace("\r", "", StringComparison.Ordinal).Replace("\n", "", StringComparison.Ordinal);
                    var terminator = answer.Terminator is { } ending ? KeyCode(ending) ?? Zscii.Newline : Zscii.Newline;
                    if (window == Lower)
                        Append((typed.StartsWith(initial, StringComparison.Ordinal) ? typed[initial.Length..] : typed)
                            + (terminator == Zscii.Newline ? "\n" : ""), TextStyle.Input);
                    return new LineInput(ToZscii(typed), terminator);
                case TimerAnswer answer when request.Timer!.Interrupt():
                    return new LineInput(ToZscii(answer.TypedSoFar ?? initial), Zscii.Null);
                case ResizeAnswer answer:
                    Resize(answer);
                    break;
            }
        }
    }

    public ushort ReadKey(InputTimer? timer)
    {
        var window = interpreter.Screen.CurrentWindow == ScreenModel.Upper ? Upper : Lower;
        var key = new KeyRequest(window);
        while (true)
        {
            switch (session.WaitForInput([key], timer?.Interval))
            {
                case KeyAnswer answer when ToZscii(answer) is { } code:
                    return code;
                case TimerAnswer when timer!.Interrupt():
                    return Zscii.Null;
                case ResizeAnswer answer:
                    Resize(answer);
                    break;
            }
        }
    }

    /// <summary>The screen is a new size: the story is told in its header, and the session in an arrangement.</summary>
    private void Resize(ResizeAnswer size)
    {
        width = size.Width;
        height = size.Height;
        var header = interpreter.Header;
        header.ScreenHeightLines = (byte)Math.Min(height, 255);
        header.ScreenWidthCharacters = (byte)Math.Min(width, 255);
        header.ScreenWidthUnits = (ushort)Math.Min(width, 255);
        header.ScreenHeightUnits = (ushort)Math.Min(height, 255);
        session.Emit(new WindowsArranged(Layout()));
    }

    private string ToText(IReadOnlyList<ushort> codes)
    {
        var s = new StringBuilder(codes.Count);
        foreach (var code in codes) s.Append(Zscii.ToUnicode(code, interpreter.ExtraCharacters) ?? '?');
        return s.ToString();
    }

    /// <summary>A line as ZSCII: a character with no code is a question mark.</summary>
    private List<ushort> ToZscii(string line)
    {
        var codes = new List<ushort>(line.Length);
        foreach (var c in line)
        {
            if (char.IsLowSurrogate(c)) continue;
            codes.Add(Character(c) ?? '?');
        }
        return codes;
    }

    private ushort? Character(char c) =>
        Zscii.FromUnicode(c, interpreter.ExtraCharacters) is { } code && Zscii.IsDefinedForInput(code) && code != Zscii.Newline
            ? code
            : null;

    /// <summary>
    /// A key as ZSCII: a character with no code is a question mark, and a key the
    /// Z-machine has no code for (Page Up and Down, Home, End) is not given to the story.
    /// </summary>
    private ushort? ToZscii(KeyAnswer answer)
    {
        if (answer.Key is { } key) return KeyCode(key);
        return answer.Character switch
        {
            '\n' or '\r' => Zscii.Newline,
            '\b' or 0x7F => Zscii.Delete,
            0x1B => Zscii.Escape,
            '\t' => Zscii.Space,
            > 0xFFFF => (ushort)'?',
            { } c => Character((char)c) ?? '?',
            _ => null,
        };
    }

    private static ushort? KeyCode(SpecialKey key) => key switch
    {
        SpecialKey.Return => Zscii.Newline,
        SpecialKey.Delete => Zscii.Delete,
        SpecialKey.Escape => Zscii.Escape,
        SpecialKey.Tab => Zscii.Space,
        SpecialKey.Up => Zscii.CursorUp,
        SpecialKey.Down => Zscii.CursorDown,
        SpecialKey.Left => Zscii.CursorLeft,
        SpecialKey.Right => Zscii.CursorRight,
        >= SpecialKey.F1 and <= SpecialKey.F12 => (ushort)(Zscii.F1 + (key - SpecialKey.F1)),
        _ => null,
    };

    /// <summary>The keys besides Return which the story's terminating characters table lets end a line.</summary>
    private static List<SpecialKey> Terminators(TerminatingCharacters table)
    {
        var keys = new List<SpecialKey>();
        foreach (var key in Enum.GetValues<SpecialKey>())
            if (key is not (SpecialKey.Return or SpecialKey.Tab) && KeyCode(key) is { } code && table.IsTerminator(code))
                keys.Add(key);
        return keys;
    }

    // IFileChooser: each file is asked for by name, and is in the working directory

    public TextWriter? OpenTranscript() =>
        Open(Ask(FileUsage.Transcript, true, "story.txt"), path => new StreamWriter(path, false, new UTF8Encoding(false)));

    public TextWriter? OpenCommandRecord() =>
        Open(Ask(FileUsage.InputRecord, true, "commands.rec"), path => new StreamWriter(path, false, new UTF8Encoding(false)));

    public TextReader? OpenCommandFile() =>
        Open(Ask(FileUsage.InputRecord, false, "commands.rec"), path => new StreamReader(path, Encoding.UTF8));

    public Stream? OpenSaveFile()
    {
        var name = Ask(FileUsage.SavedGame, true, saveName);
        if (name is not null) saveName = name;
        return Open(name, path => new FileStream(path, FileMode.Create, FileAccess.Write), track: false);
    }

    public Stream? OpenRestoreFile()
    {
        var name = Ask(FileUsage.SavedGame, false, saveName);
        if (name is not null) saveName = name;
        return Open(name, path => new FileStream(path, FileMode.Open, FileAccess.Read), track: false);
    }

    public Stream? OpenAuxiliaryFile(string name, bool forWriting, bool prompt) =>
        Open(prompt ? Ask(FileUsage.Data, forWriting, name) : name,
            path => forWriting ? new FileStream(path, FileMode.Create, FileAccess.Write) : new FileStream(path, FileMode.Open, FileAccess.Read),
            track: false);

    private string? Ask(FileUsage usage, bool forWriting, string suggested)
    {
        var request = new FileNameRequest(usage, forWriting, suggested);
        while (true)
        {
            switch (session.WaitForInput([request], null))
            {
                case FileNameAnswer answer:
                    return answer.Name;
                case ResizeAnswer answer:
                    Resize(answer);
                    break;
            }
        }
    }

    private T? Open<T>(string? name, Func<string, T> opening, bool track = true) where T : class, IDisposable
    {
        if (name is null) return null;
        try
        {
            var file = opening(Path.Combine(directory, name));
            if (track) open.Add(file);
            return file;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    // ISound

    public void Bleep(int number)
    {
        Flush();
        session.Emit(new BeepSounded(number));
    }
}
