// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;

namespace Quiddity.Command;

/// <summary>
/// Plays a story in the terminal with Ephemeris: its main text as plain lines, wrapped to the
/// terminal's width, with the status line (the top row of its first grid window) shown as a
/// line of its own when it changes. Lines are read a line at a time; when the story waits for
/// a key, one key is read. Pictures, sounds and hyperlinks can't be shown, which is said once.
/// <para>
/// Input can be piped. Then the commands are shown as the story echoes them, and play stops at
/// the end of the input.
/// </para>
/// </summary>
internal sealed class TerminalPlayer
{
    private readonly CommandConsole console;
    private readonly TextWriter output;
    private readonly bool showStatus;
    private readonly string? transcriptFile;
    private readonly TextReader input;
    private readonly bool typing;
    private readonly bool styled;
    private readonly Wrapper wrapper;
    private readonly int width;
    private readonly Dictionary<int, List<StringBuilder>> grids = [];
    private readonly HashSet<string> said = [];
    private int? statusWindow;
    private string shownStatus = "";
    private StreamWriter? transcript;

    /// <param name="console">Where to write.</param>
    /// <param name="width">Columns to wrap text at; null for the terminal's width.</param>
    /// <param name="showStatus">Whether to show the status line.</param>
    /// <param name="transcriptFile">A file to write the whole session to, if any.</param>
    public TerminalPlayer(CommandConsole console, int? width, bool showStatus, string? transcriptFile)
    {
        this.console = console;
        output = console.Output;
        input = console.Input;
        typing = console.Typing;
        styled = console.Terminal && Environment.GetEnvironmentVariable("NO_COLOR") is null or "";
        this.showStatus = showStatus;
        this.transcriptFile = transcriptFile;
        this.width = width ?? (console.Terminal ? TerminalWidth() : 80);
        // A terminal wraps at its last column itself, so text is wrapped one short of it
        wrapper = new Wrapper(output, width ?? Math.Max(20, this.width - 1));
    }

    /// <summary>Plays a story file to its end, or to the end of the input; the command's exit code.</summary>
    public int Play(string storyFile, int? seed, CancellationToken cancellationToken)
    {
        var options = new PlayOptions
        {
            RandomSeed = seed,
            Width = width,
            Height = console.Terminal ? TerminalHeight() : 24,
            WorkingDirectory = console.WorkingDirectory,
        };
        using var session = PlaySession.OpenFile(storyFile, options);
        if (transcriptFile is not null)
            transcript = new StreamWriter(Path.GetFullPath(transcriptFile, console.WorkingDirectory), false, new UTF8Encoding(false));
        try
        {
            var pause = session.RunAsync(cancellationToken).GetAwaiter().GetResult();
            while (true)
            {
                Show(pause);
                switch (pause.Reason)
                {
                    case PauseReason.Ended:
                        wrapper.EndLine();
                        if (pause.Ending is { Reason: EndReason.Error } ending)
                        {
                            console.Errors.WriteLine("The story stopped with an error" + (ending.Message is { } m ? ": " + m : "."));
                            return Program.StoryFailed;
                        }
                        return Program.Succeeded;
                    case PauseReason.BudgetExceeded:
                        break;
                    default:
                        if (!Answer(session, pause))
                        {
                            wrapper.EndLine();
                            return Program.Succeeded;
                        }
                        break;
                }
                pause = session.RunAsync(cancellationToken).GetAwaiter().GetResult();
            }
        }
        finally
        {
            output.Flush();
            transcript?.Dispose();
        }
    }

    /// <summary>Shows what the story did: the status line if it changed, and then its text.</summary>
    private void Show(SessionPause pause)
    {
        // The command the story echoes comes before the status line, which shows where it led
        var echo = new StringBuilder();
        var text = new StringBuilder();
        foreach (var e in pause.Events)
        {
            switch (e)
            {
                case WindowOpened { Kind: WindowKind.Grid } opened:
                    grids[opened.Window] = [];
                    statusWindow ??= opened.Window;
                    break;
                case WindowOpened { Kind: WindowKind.Graphics }:
                    Once("Graphics windows can't be shown in a terminal.");
                    break;
                case WindowClosed closed:
                    grids.Remove(closed.Window);
                    if (statusWindow == closed.Window) statusWindow = null;
                    break;
                case WindowCleared cleared when grids.TryGetValue(cleared.Window, out var rows):
                    rows.Clear();
                    break;
                case GridTextWritten written when grids.TryGetValue(written.Window, out var rows):
                    Write(rows, written.X, written.Y, written.Text);
                    break;
                case TextPrinted printed when !grids.ContainsKey(printed.Window):
                    // Typed into the terminal, a command is on the screen already
                    if (printed.Style.Style == GlkStyle.Input && typing) break;
                    (printed.Style.Style == GlkStyle.Input && text.Length == 0 ? echo : text).Append(printed.Text);
                    break;
                case ImageDrawn:
                    Once("Pictures can't be shown in a terminal.");
                    break;
                case SoundPlayed:
                    Once("Sounds can't be played in a terminal.");
                    break;
                case RuntimeWarning warning:
                    console.Errors.WriteLine("[" + warning.Message + "]");
                    break;
            }
        }
        wrapper.Write(echo.ToString());
        if (showStatus && statusWindow is { } status && grids.TryGetValue(status, out var lines))
        {
            var line = lines.Count > 0 ? lines[0].ToString().TrimEnd() : "";
            if (line != shownStatus && line.Trim().Length > 0)
            {
                wrapper.EndLine();
                // In reverse video, the whole width, as the story drew it; otherwise, less the spaces it ends in
                var shown = lines[0].ToString();
                if (shown.Length > width) shown = shown[..width];
                output.WriteLine(styled ? "\u001b[7m" + shown + "\u001b[0m" : shown.TrimEnd());
            }
            shownStatus = line;
        }
        wrapper.Write(text.ToString());
        wrapper.Flush();
        if (transcript is not null)
        {
            transcript.Write(pause.MainWindowText());
            transcript.Flush();
        }
    }

    private static void Write(List<StringBuilder> rows, int x, int y, string text)
    {
        while (rows.Count <= y) rows.Add(new StringBuilder());
        var row = rows[y];
        if (row.Length < x) row.Append(' ', x - row.Length);
        for (var i = 0; i < text.Length; i++)
        {
            if (x + i < row.Length) row[x + i] = text[i];
            else row.Append(text[i]);
        }
    }

    /// <summary>Answers what the story waits for, from the terminal or the piped input; false at the end of the input.</summary>
    private bool Answer(PlaySession session, SessionPause pause)
    {
        if (pause.Timer is not null) Once("Timed events aren't run in a terminal.");
        if (pause.Requests.OfType<LineRequest>().FirstOrDefault() is { } line)
        {
            var typed = input.ReadLine();
            if (typed is null) return false;
            wrapper.InputEnded();
            if (typed.Length > line.MaxLength) typed = typed[..line.MaxLength];
            session.SendLine(typed, line.Window);
            return true;
        }
        if (pause.Requests.OfType<KeyRequest>().FirstOrDefault() is { } key) return ReadKey(session, key);
        if (pause.Requests.OfType<FileNameRequest>().FirstOrDefault() is { } file)
        {
            wrapper.EndLine();
            var what = file.Usage switch
            {
                FileUsage.SavedGame => "saved game",
                FileUsage.Transcript => "transcript",
                FileUsage.InputRecord => "record of commands",
                _ => "data file",
            };
            output.Write($"Name of the {what} to {(file.ForWriting ? "write" : "read")} [{file.DefaultName}]: ");
            output.Flush();
            var name = input.ReadLine();
            if (!typing) output.WriteLine(name);
            session.SendFileName(name?.Trim());
            return name is not null || typing;
        }
        wrapper.EndLine();
        console.Errors.WriteLine("The story is waiting for a click or a hyperlink, which a terminal can't give it.");
        return false;
    }

    private bool ReadKey(PlaySession session, KeyRequest request)
    {
        if (!typing)
        {
            // Piped, a key is the first character of the next line, or Return for an empty one
            var next = input.ReadLine();
            if (next is null) return false;
            if (next.Length == 0) session.SendKey(SpecialKey.Return, request.Window);
            else session.SendKey(char.ConvertToUtf32(next, 0), request.Window);
            return true;
        }
        var pressed = Console.ReadKey(intercept: true);
        wrapper.InputEnded(false);
        SpecialKey? special = pressed.Key switch
        {
            ConsoleKey.Enter => SpecialKey.Return,
            ConsoleKey.Backspace or ConsoleKey.Delete => SpecialKey.Delete,
            ConsoleKey.Escape => SpecialKey.Escape,
            ConsoleKey.Tab => SpecialKey.Tab,
            ConsoleKey.UpArrow => SpecialKey.Up,
            ConsoleKey.DownArrow => SpecialKey.Down,
            ConsoleKey.LeftArrow => SpecialKey.Left,
            ConsoleKey.RightArrow => SpecialKey.Right,
            ConsoleKey.PageUp => SpecialKey.PageUp,
            ConsoleKey.PageDown => SpecialKey.PageDown,
            ConsoleKey.Home => SpecialKey.Home,
            ConsoleKey.End => SpecialKey.End,
            >= ConsoleKey.F1 and <= ConsoleKey.F12 => SpecialKey.F1 + (pressed.Key - ConsoleKey.F1),
            _ => null,
        };
        if (special is { } s) session.SendKey(s, request.Window);
        else session.SendKey(pressed.KeyChar == '\0' ? ' ' : pressed.KeyChar, request.Window);
        return true;
    }

    private void Once(string message)
    {
        if (!said.Add(message)) return;
        wrapper.EndLine();
        console.Errors.WriteLine("[" + message + "]");
    }

    private static int TerminalWidth()
    {
        try
        {
            return Console.WindowWidth >= 20 ? Console.WindowWidth : 80;
        }
        catch (IOException)
        {
            return 80;
        }
    }

    private static int TerminalHeight()
    {
        try
        {
            return Console.WindowHeight >= 5 ? Console.WindowHeight : 24;
        }
        catch (IOException)
        {
            return 24;
        }
    }

    /// <summary>Writes text wrapped at word boundaries to a width, keeping track of the column it has reached.</summary>
    private sealed class Wrapper(TextWriter writer, int width)
    {
        private readonly StringBuilder word = new();
        private int column;

        public void Write(string text)
        {
            foreach (var c in text)
            {
                switch (c)
                {
                    case '\r':
                        break;
                    case '\n':
                        FlushWord();
                        writer.Write('\n');
                        column = 0;
                        break;
                    case ' ':
                        FlushWord();
                        if (column < width)
                        {
                            writer.Write(' ');
                            column++;
                        }
                        break;
                    default:
                        word.Append(c);
                        break;
                }
            }
        }

        public void Flush()
        {
            FlushWord();
            writer.Flush();
        }

        /// <summary>Ends the line written so far, if it has anything on it.</summary>
        public void EndLine()
        {
            FlushWord();
            if (column > 0) writer.Write('\n');
            column = 0;
            writer.Flush();
        }

        /// <summary>Says the player has typed a line, which the terminal ended; or a key, which it didn't echo.</summary>
        public void InputEnded(bool line = true)
        {
            if (line) column = 0;
        }

        private void FlushWord()
        {
            if (word.Length == 0) return;
            if (column > 0 && column + word.Length > width)
            {
                writer.Write('\n');
                column = 0;
            }
            writer.Write(word);
            column += word.Length;
            word.Clear();
        }
    }
}
