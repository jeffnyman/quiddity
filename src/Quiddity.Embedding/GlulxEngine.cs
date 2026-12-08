// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity;

/// <summary>
/// Plays a Glulx story for a <see cref="PlaySession"/> with Ephemeris's Glulxe on its Glk
/// library, being the library's host: what the library tells it becomes the session's
/// events, with Glk's window numbers, and its waits for the player become the session's
/// pauses. The host offers what Glk can ask for: graphics, images among text, hyperlinks,
/// clicks in grid and graphics windows, sounds, timers and every special key. The timer
/// never goes off by itself: the session's host says when it does, with
/// <see cref="PlaySession.SendTimer"/>.
/// </summary>
internal sealed class GlulxEngine : ISessionEngine, IGlkHost
{
    private readonly PlaySession session;
    private readonly GlkLibrary glk;
    private readonly Ephemeris.Glulxe.Glulxe glulxe;
    private readonly string[] arguments;
    private readonly Dictionary<int, WindowKind> kinds = [];
    private readonly Dictionary<int, IReadOnlyList<GlkStyleHint>> hints = [];
    private readonly Dictionary<(int, uint), TextStyle> styles = [];
    private readonly HashSet<int> midLine = [];
    private int width;
    private int height;
    private int? mainWindow;
    private string? typedSoFar;
    private string? fatalError;

    public GlulxEngine(PlaySession session, byte[] story, PlayOptions options)
    {
        this.session = session;
        width = options.Width;
        height = options.Height;
        CellWidth = options.CellWidth;
        CellHeight = options.CellHeight;
        var directory = Path.GetFullPath(options.WorkingDirectory ?? Directory.GetCurrentDirectory());
        var name = "quiddity-story-" + Guid.NewGuid().ToString("N") + ".gblorb";
        var clock = new SessionClock(options.FixedTime, options.TimeZone ?? TimeZoneInfo.Local);
        glk = new GlkLibrary(this, new StoryFileSystem(new DiskGlkFileSystem(directory), name, story), clock);

        var args = new List<string> { "glulxe" };
        if (options.RandomSeed is { } seed)
        {
            var fixedSeed = unchecked((uint)seed);
            args.AddRange(["--rngseed", (fixedSeed == 0 ? 1u : fixedSeed).ToString(CultureInfo.InvariantCulture)]);
        }
        options.GlulxSetup?.Invoke(glk, args);
        args.Add(name);
        arguments = [.. args];

        glulxe = new Ephemeris.Glulxe.Glulxe(glk) { Ticked = session.Checkpoint };
        if (options.FixedTime is { } time) glulxe.Time = () => time;
    }

    public void Run()
    {
        var end = glk.Run(glulxe, arguments);
        if (end != GlkRunEnd.Exited)
            session.Emit(new StoryEnded(EndReason.Error, "The story waited for input without asking for any."));
        else if (glulxe.ExitedCleanly)
            session.Emit(new StoryEnded(EndReason.Quit));
        else
            session.Emit(new StoryEnded(EndReason.Error, fatalError ?? "The story could not be run."));
    }

    public void Flush() => glk.FlushOutput();

    // What the host can do

    public int Width => width;

    public int Height => height;

    public int CellWidth { get; }

    public int CellHeight { get; }

    public bool CanDrawImages(uint wintype) => wintype is wintype_Graphics or wintype_TextBuffer;

    public bool CanReportMouse(uint wintype) => wintype is wintype_Graphics or wintype_TextGrid;

    public bool CanReportHyperlinks(uint wintype) => wintype is wintype_TextBuffer or wintype_TextGrid;

    public bool CanPlaySounds => true;

    public bool SupportsTimers => true;

    public bool CanTypeKey(uint keycode) => Key(keycode) is not null;

    // Windows

    public void WindowOpened(GlkWindowInfo window)
    {
        var kind = Kind(window.Type);
        kinds[window.Id] = kind;
        hints[window.Id] = window.StyleHints;
        if (kind == WindowKind.Buffer && mainWindow is null)
        {
            mainWindow = window.Id;
            session.SetMainWindow(window.Id);
        }
        session.Emit(new WindowOpened(window.Id, kind));
    }

    public void WindowClosed(int windowId)
    {
        kinds.Remove(windowId);
        midLine.Remove(windowId);
        session.Emit(new WindowClosed(windowId));
    }

    public void Arranged(IReadOnlyList<GlkWindowInfo> windows)
    {
        var byId = windows.ToDictionary(w => w.Id);
        session.Emit(new WindowsArranged(windows.Count == 0 ? null : Layout(windows[0], byId)));
    }

    private static WindowLayout Layout(GlkWindowInfo window, Dictionary<int, GlkWindowInfo> byId)
    {
        var layout = new WindowLayout(window.Id, Kind(window.Type), window.Left, window.Top, window.Columns, window.Rows);
        if (window.Split is not { } split) return layout;
        var method = split.Method;
        return layout with
        {
            Split = new WindowSplit(
                (method & winmethod_DirMask) switch
                {
                    winmethod_Left => SplitDirection.Left,
                    winmethod_Right => SplitDirection.Right,
                    winmethod_Above => SplitDirection.Above,
                    _ => SplitDirection.Below,
                },
                (method & winmethod_DivisionMask) == winmethod_Proportional,
                (int)split.Size,
                split.KeyId == 0 ? null : split.KeyId,
                (method & winmethod_BorderMask) == winmethod_Border),
            First = byId.TryGetValue(split.FirstId, out var first) ? Layout(first, byId) : null,
            Second = byId.TryGetValue(split.SecondId, out var second) ? Layout(second, byId) : null,
        };
    }

    private static WindowKind Kind(uint wintype) => wintype switch
    {
        wintype_TextBuffer => WindowKind.Buffer,
        wintype_TextGrid => WindowKind.Grid,
        wintype_Graphics => WindowKind.Graphics,
        wintype_Pair => WindowKind.Pair,
        _ => WindowKind.Blank,
    };

    // Text

    public void Print(int windowId, string text, uint style, uint link)
    {
        if (text.Length == 0) return;

        // Glulxe reports a fatal error in a window, and then exits
        const string fatal = "Glulxe fatal error: ";
        var at = text.IndexOf(fatal, StringComparison.Ordinal);
        if (at >= 0) fatalError = text[(at + fatal.Length)..].TrimEnd('\n');
        if (text[^1] == '\n') midLine.Remove(windowId);
        else midLine.Add(windowId);
        session.Emit(new TextPrinted(windowId, text, StyleOf(windowId, style), Link(link)));
    }

    public void GridWrite(int windowId, int x, int y, string text, uint style, uint link) =>
        session.Emit(new GridTextWritten(windowId, x, y, text, StyleOf(windowId, style), Link(link)));

    public void CursorMoved(int windowId, int x, int y) => session.Emit(new GridCursorMoved(windowId, x, y));

    public void Cleared(int windowId)
    {
        midLine.Remove(windowId);
        session.Emit(new WindowCleared(windowId));
    }

    public void FlowBreak(int windowId) => session.Emit(new FlowBroken(windowId));

    /// <summary>
    /// The look of a style in a window: Glk's usual idea of it (emphasized text italic,
    /// preformatted text and every grid fixed-width, headers and alerts bold), with the
    /// style hints the window was opened with laid over it.
    /// </summary>
    private TextStyle StyleOf(int windowId, uint style)
    {
        if (styles.TryGetValue((windowId, style), out var known)) return known;
        var grid = kinds.GetValueOrDefault(windowId) == WindowKind.Grid;
        var bold = style is style_Header or style_Subheader or style_Alert;
        var italic = style == style_Emphasized;
        var fixedWidth = grid || style == style_Preformatted;
        var reverse = false;
        int? foreground = null, background = null;
        foreach (var hint in hints.GetValueOrDefault(windowId) ?? [])
        {
            if (hint.Style != style) continue;
            switch (hint.Hint)
            {
                case stylehint_Weight:
                    bold = hint.Value > 0;
                    break;
                case stylehint_Oblique:
                    italic = hint.Value != 0;
                    break;
                case stylehint_Proportional:
                    fixedWidth = grid || hint.Value == 0;
                    break;
                case stylehint_ReverseColor:
                    reverse = hint.Value != 0;
                    break;
                case stylehint_TextColor:
                    foreground = hint.Value & 0xFFFFFF;
                    break;
                case stylehint_BackColor:
                    background = hint.Value & 0xFFFFFF;
                    break;
            }
        }
        var result = new TextStyle(style <= style_User2 ? (GlkStyle)style : GlkStyle.Normal, bold, italic, fixedWidth, reverse,
            foreground, background);
        styles[(windowId, style)] = result;
        return result;
    }

    private static int? Link(uint link) => link == 0 ? null : unchecked((int)link);

    // Graphics

    public void ImageDrawn(int windowId, GlkImage image, int x, int y, int width, int height) =>
        session.Emit(new ImageDrawn(windowId, (int)image.Number, null, x, y, width, height));

    public bool ImageInline(int windowId, GlkImage image, uint alignment, int width, int height, uint link)
    {
        var margin = alignment is imagealign_MarginLeft or imagealign_MarginRight;
        if (margin && midLine.Contains(windowId)) return false;
        if (!margin) midLine.Add(windowId);
        var aligned = alignment switch
        {
            imagealign_InlineDown => ImageAlignment.InlineDown,
            imagealign_InlineCenter => ImageAlignment.InlineCenter,
            imagealign_MarginLeft => ImageAlignment.MarginLeft,
            imagealign_MarginRight => ImageAlignment.MarginRight,
            _ => ImageAlignment.InlineUp,
        };
        session.Emit(new ImageDrawn(windowId, (int)image.Number, aligned, 0, 0, width, height, Link(link)));
        return true;
    }

    public void RectFilled(int windowId, uint color, int left, int top, int width, int height) =>
        session.Emit(new RectangleFilled(windowId, left, top, width, height, (int)(color & 0xFFFFFF)));

    public void RectErased(int windowId, int left, int top, int width, int height) =>
        session.Emit(new RectangleFilled(windowId, left, top, width, height, null));

    public void BackgroundColorSet(int windowId, uint color) =>
        session.Emit(new BackgroundColorSet(windowId, (int)(color & 0xFFFFFF)));

    // Sound

    public void ChannelCreated(int channelId, uint volume) =>
        session.Emit(new SoundChannelCreated(channelId, unchecked((int)volume)));

    public void ChannelDestroyed(int channelId) => session.Emit(new SoundChannelDestroyed(channelId));

    public bool PlaySound(int channelId, GlkResource sound, uint repeats) => PlaySound(channelId, sound, repeats, false);

    public bool PlaySound(int channelId, GlkResource sound, uint repeats, bool notify)
    {
        session.Emit(new SoundPlayed(channelId, (int)sound.Number, repeats == uint.MaxValue ? -1 : (int)Math.Min(repeats, int.MaxValue),
            notify));
        return true;
    }

    public void StopSound(int channelId) => session.Emit(new SoundStopped(channelId));

    public void PauseSound(int channelId, bool paused) => session.Emit(new SoundPaused(channelId, paused));

    public void SetVolume(int channelId, uint volume, uint duration) => SetVolume(channelId, volume, duration, false);

    public void SetVolume(int channelId, uint volume, uint duration, bool notify) =>
        session.Emit(new SoundVolumeChanged(channelId, unchecked((int)volume), (int)Math.Min(duration, int.MaxValue), notify));

    // Files, warnings and input

    public string? PromptForFile(uint usage, uint fmode)
    {
        var (kind, suggested) = (usage & fileusage_TypeMask) switch
        {
            fileusage_SavedGame => (FileUsage.SavedGame, "story"),
            fileusage_Transcript => (FileUsage.Transcript, "transcript"),
            fileusage_InputRecord => (FileUsage.InputRecord, "commands"),
            _ => (FileUsage.Data, "data"),
        };
        var request = new FileNameRequest(kind, fmode != filemode_Read, suggested);
        while (true)
        {
            switch (session.WaitForInput([request], null))
            {
                case FileNameAnswer answer:
                    return answer.Name;
                case ResizeAnswer answer:
                    // The story hears of the new size at its next wait
                    width = answer.Width;
                    height = answer.Height;
                    break;
            }
        }
    }

    public string? LineInputCancelled(int windowId)
    {
        var typed = typedSoFar;
        typedSoFar = null;
        return typed;
    }

    public void Warning(string message) => session.Emit(new RuntimeWarning(message));

    public GlkHostEvent WaitForInput(GlkInputRequest request)
    {
        var requests = new List<InputRequest>();
        foreach (var line in request.Lines)
        {
            requests.Add(new LineRequest(line.WindowId, (int)Math.Min(line.MaxLength, int.MaxValue), line.InitialText)
            {
                Terminators = [.. line.Terminators.Select(Key).OfType<SpecialKey>().Where(k => k != SpecialKey.Return).Distinct()],
            });
        }
        foreach (var key in request.Keys) requests.Add(new KeyRequest(key.WindowId));
        foreach (var window in request.MouseWindows) requests.Add(new MouseRequest(window));
        foreach (var window in request.HyperlinkWindows) requests.Add(new HyperlinkRequest(window));
        TimeSpan? timer = request.TimerInterval == 0 ? null : TimeSpan.FromMilliseconds(request.TimerInterval);

        // Waiting for nothing at all could never end, unless a sound might
        if (requests.Count == 0 && timer is null && !session.HasSoundChannels) return GlkHostEvent.InputEnded;

        switch (session.WaitForInput(requests, timer))
        {
            case LineAnswer answer:
                typedSoFar = null;
                return GlkHostEvent.Line(answer.Request.Window, answer.Text,
                    answer.Terminator is { } ending ? KeyCode(ending) : 0);
            case KeyAnswer answer:
                return GlkHostEvent.Key(answer.Request.Window, answer.Key is { } special ? KeyCode(special) : Character(answer.Character!.Value));
            case TimerAnswer answer:
                typedSoFar = answer.TypedSoFar;
                return GlkHostEvent.Timer;
            case HyperlinkAnswer answer:
                return GlkHostEvent.Hyperlink(answer.Request.Window, unchecked((uint)answer.Link));
            case ClickAnswer answer:
                return GlkHostEvent.Mouse(answer.Request.Window, (uint)answer.X, (uint)answer.Y);
            case ResizeAnswer answer:
                width = answer.Width;
                height = answer.Height;
                return GlkHostEvent.Arrange;
            case SoundEndedAnswer answer:
                return GlkHostEvent.SoundEnded(answer.Channel);
            case VolumeChangedAnswer answer:
                return GlkHostEvent.VolumeChanged(answer.Channel);
            case RedrawAnswer:
                return GlkHostEvent.Redraw;
            default:
                throw new InvalidOperationException("The story was given an answer it cannot take.");
        }
    }

    private static uint Character(int c) => c switch
    {
        '\n' or '\r' => keycode_Return,
        '\b' or 0x7F => keycode_Delete,
        0x1B => keycode_Escape,
        '\t' => keycode_Tab,
        _ => (uint)c,
    };

    private static uint KeyCode(SpecialKey key) => key switch
    {
        SpecialKey.Return => keycode_Return,
        SpecialKey.Delete => keycode_Delete,
        SpecialKey.Escape => keycode_Escape,
        SpecialKey.Tab => keycode_Tab,
        SpecialKey.Up => keycode_Up,
        SpecialKey.Down => keycode_Down,
        SpecialKey.Left => keycode_Left,
        SpecialKey.Right => keycode_Right,
        SpecialKey.PageUp => keycode_PageUp,
        SpecialKey.PageDown => keycode_PageDown,
        SpecialKey.Home => keycode_Home,
        SpecialKey.End => keycode_End,
        _ => keycode_Func1 - (uint)(key - SpecialKey.F1),
    };

    private static SpecialKey? Key(uint keycode)
    {
        foreach (var key in Enum.GetValues<SpecialKey>())
            if (KeyCode(key) == keycode)
                return key;
        return null;
    }

    /// <summary>
    /// The story's clock: the time is fixed, if the session's options say so, and its
    /// timestamps stand still, so that the timer goes off only when the session says.
    /// </summary>
    private sealed class SessionClock(long? fixedTime, TimeZoneInfo zone) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() =>
            fixedTime is { } seconds ? DateTimeOffset.FromUnixTimeSeconds(seconds) : base.GetUtcNow();

        public override TimeZoneInfo LocalTimeZone => zone;

        public override long GetTimestamp() => 0;
    }

    /// <summary>The working directory's files, with the story file among them under a name of its own.</summary>
    private sealed class StoryFileSystem(DiskGlkFileSystem disk, string name, byte[] story) : IGlkFileSystem
    {
        public string TemporaryName() => disk.TemporaryName();

        public bool Exists(string file) => file == name || disk.Exists(file);

        public void Delete(string file)
        {
            if (file != name) disk.Delete(file);
        }

        public Stream? Open(string file, uint fmode) =>
            file == name ? (fmode == filemode_Read ? new MemoryStream(story, false) : null) : disk.Open(file, fmode);
    }
}
