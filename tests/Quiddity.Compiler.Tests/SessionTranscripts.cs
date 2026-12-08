using System.Text;
using Quiddity.Ephemeris.ZMachine;
using Quiddity.Ephemeris.ZMachine.Execution;
using Quiddity.Ephemeris.ZMachine.Terminal;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Checks a Z-machine story played in a <see cref="PlaySession"/> against the recording of
/// the reference interpreter playing it (see <see cref="PlayCases"/>): the text of the
/// session's main window, the lower window, must be the text of the recording's lower window.
/// </summary>
/// <remarks>
/// <para>
/// The recording is a terminal's dump of the screen, not a stream of text, so it is turned
/// into lines of text first. Each line it prints is a row of the screen: a type character
/// (a space, <c>]</c> for the row with the cursor, or for the row being typed on, the kind
/// of input, such as <c>&gt;</c> for a line), a space, and the row. A dump before input ends
/// with the row being typed on, the prompt, with no newline, so the next dump's first row
/// follows it on the same line, after its own two characters. Every dump begins with row 1,
/// which is the status line, or, with no upper window, the top of the lower window, shown
/// again; and shows only the rows from the first with something new, so blank lines at the
/// start of a turn's text are not shown, and neither is the command typed, which is echoed
/// onto the row of the prompt without being new.
/// </para>
/// <para>
/// So the comparison is of the lines that are not blank, with trailing spaces removed. The
/// session's echo of a command is left out, leaving the prompt as the recording shows it.
/// A line of the recording which the session does not have at that point is passed over if
/// it is the first row of a dump, a row of the upper window as the session drew it, or a
/// line the session printed earlier (row 1 shown again by a dump in the middle of a turn,
/// which comes every 239 lines). Every other line must be the same, in the same order.
/// </para>
/// <para>
/// The session is played with the reference's random numbers (seeded from the same fixed
/// clock), and tells the story what the terminal does about the interpreter and the screen,
/// so that the story behaves the same. What the terminal shows differently is normalized:
/// it shows a character beyond ISO 8859-1 as a question mark, a tab as a space, and the
/// quotation marks « and » the other way round; and it wraps a line longer than its 1000
/// columns, as the session's lines are wrapped here to compare them.
/// </para>
/// <para>
/// A few recordings legitimately differ, and are listed in <see cref="Differing"/>: the
/// terminal shows the screen only at moments, so text which is erased before the next of
/// them, or never followed by one, never reaches a recording.
/// </para>
/// </remarks>
internal static class SessionTranscripts
{
    private const int Width = 1000;
    private const int Height = 240;

    /// <summary>The cases whose recordings do not show all the text a session has, and why.</summary>
    private static readonly Dictionary<string, string> Differing = new(StringComparer.Ordinal)
    {
        // A story of Basic Inform whose main routine returns at once: the terminal drops what
        // it printed, with no newline, since the screen is not shown again
        ["cases-fmt/EmptyLists"] = "text not shown before the story ended",

        // The command echoed as the story restarts is erased with the screen before it is shown
        ["cases-fmt/LBW"] = "text erased by a restart before the screen was shown",

        // A box quotation in the upper window is drawn over rows of the lower window's text,
        // and the recording shows the two run together on one row
        ["cases-fmt/Chapter9"] = "a box quotation drawn over the lower window's text",

        // A line printed in parts, with a wait for a key after each: the terminal shows the
        // row unfinished at the first wait, and the session has only the finished line
        ["examples/Blankness"] = "a line shown unfinished at a wait for a key",
    };

    public static void AssertMatches(string name, string recording, byte[] story, byte[] script, string build, long fixedTime)
    {
        if (Differing.ContainsKey(name)) return;
        var pauses = Play(story, script, build, fixedTime).GetAwaiter().GetResult();
        var (actual, upperRows) = SessionLines(pauses);
        var expected = RecordedLines(recording);

        var seen = new HashSet<string>(StringComparer.Ordinal);
        int i = 0, j = 0;
        while (i < expected.Count)
        {
            var (line, firstRow) = expected[i];
            if (j < actual.Count && line == actual[j])
            {
                seen.Add(actual[j]);
                i++;
                j++;
                continue;
            }
            if (firstRow || upperRows.Contains(line) || seen.Contains(line))
            {
                i++;
                continue;
            }
            Assert.Fail($"The session differs from the recording at its line {j + 1}:\n" +
                        $"recording: {line}\nsession:   {(j < actual.Count ? actual[j] : "(nothing)")}\n" +
                        $"session's lines from there:\n{string.Join("\n", actual.Skip(j).Take(5))}");
        }
        if (j < actual.Count)
            Assert.Fail($"The session has lines the recording does not, from its line {j + 1}:\n" +
                        string.Join("\n", actual.Skip(j).Take(5)));
    }

    /// <summary>
    /// Plays the story with the script as the terminal does: a line for each line requested,
    /// and keys from a line one at a time (an empty line being Return), until the script ends.
    /// </summary>
    private static async Task<List<SessionPause>> Play(byte[] story, byte[] script, string build, long fixedTime)
    {
        var lines = Encoding.Latin1.GetString(script).Split('\n');
        var original = (byte[])story.Clone();
        var options = new PlayOptions
        {
            Width = Width,
            Height = Height,
            WorkingDirectory = build,
            ZMachineOptions = o => new InterpreterOptions
            {
                Random = new TerminalRandom(() => fixedTime),
                Files = o.Files,
                Sound = o.Sound,
                InterpreterNumber = InterpreterNumber.DecSystem20,
                InterpreterVersion = (byte)'F',
                ErrorLevel = ErrorLevel.Never,
                AdjustHeader = header => Describe(header, original),
                ChecksInputBuffers = false,
                PrintsObjectZeroUnchecked = true,
                TranscriptFromStoryFile = false,
            },
        };

        using var session = PlaySession.Open(story, options);
        var pauses = new List<SessionPause>();
        var pause = await session.RunAsync();
        pauses.Add(pause);
        var next = 0;
        var keys = new Queue<int>();

        // The last line, with no newline after it, is not read
        while (pause.Reason == PauseReason.AwaitingInput)
        {
            switch (pause.Requests[0])
            {
                case LineRequest:
                    if (next >= lines.Length - 1) return pauses;
                    session.SendLine(lines[next++]);
                    break;
                case KeyRequest:
                    if (keys.Count == 0)
                    {
                        if (next >= lines.Length - 1) return pauses;
                        var line = lines[next++];
                        if (line.Length == 0) keys.Enqueue('\r');
                        foreach (var c in line) keys.Enqueue(c);
                    }
                    session.SendKey(keys.Dequeue());
                    break;
                default:
                    if (next >= lines.Length - 1) return pauses;
                    session.SendFileName(lines[next++]);
                    break;
            }
            pause = await session.RunAsync();
            pauses.Add(pause);
        }
        return pauses;
    }

    /// <summary>The header as the terminal describes itself and its screen (see <see cref="TerminalRunner"/>).</summary>
    private static void Describe(StoryHeader header, byte[] original)
    {
        header.Flags1 = (Flags1)(original[1] | 0x80);
        header.Flags2 = (Flags2)((ushort)header.Flags2 & 0xFE57);
        header.ScreenHeightLines = Height;
        header.ScreenWidthCharacters = Width & 0xFF;
        header.ScreenWidthUnits = Width & 0xFF;
        header.ScreenHeightUnits = Height;
        header.FontWidthUnits = 1;
        header.FontHeightUnits = 1;
        header.DefaultBackgroundColor = 0;
        header.DefaultForegroundColor = 0;
        header.StandardRevisionMajor = 1;
        header.StandardRevisionMinor = 0;
        var table = (original[0x36] << 8) | original[0x37];
        if (table != 0 && table + 1 < original.Length)
        {
            var count = (original[table] << 8) | original[table + 1];
            for (var index = 4; index <= Math.Min(count, 6); index++)
            {
                var at = table + (2 * index);
                header.WriteExtensionWord(index, (ushort)((original[at] << 8) | original[at + 1]));
            }
        }
    }

    /// <summary>
    /// The lines of the session's main window which are not blank, with its echoes of
    /// commands left out, as the terminal would show them; and every row of the upper window
    /// as it was drawn.
    /// </summary>
    private static (List<string> Lines, HashSet<string> UpperRows) SessionLines(List<SessionPause> pauses)
    {
        var text = new StringBuilder();
        var upper = new Dictionary<int, char[]>();
        var upperRows = new HashSet<string>(StringComparer.Ordinal);
        foreach (var pause in pauses)
        {
            var main = pause.MainWindow;
            foreach (var e in pause.Events)
            {
                switch (e)
                {
                    case TextPrinted printed when printed.Window == main:
                        text.Append(printed.Style.Style == GlkStyle.Input ? "\n" : printed.Text);
                        break;
                    case GridTextWritten written:
                        if (!upper.TryGetValue(written.Y, out var row))
                        {
                            row = new string(' ', Width).ToCharArray();
                            upper[written.Y] = row;
                        }
                        for (var k = 0; k < written.Text.Length && written.X + k < Width; k++) row[written.X + k] = written.Text[k];
                        upperRows.Add(Shown(new string(row)).TrimEnd());
                        break;
                    case WindowCleared cleared when cleared.Window != main:
                        upper.Clear();
                        break;
                }
            }
        }
        var lines = Shown(text.ToString()).Split('\n').SelectMany(Wrapped).Select(l => l.TrimEnd()).Where(l => l.Length > 0).ToList();
        return (lines, upperRows);
    }

    /// <summary>
    /// A line as the terminal wraps it: a word which does not fit on a row starts the next,
    /// a space which falls beyond the end of a row is dropped, and a word longer than a row
    /// is broken where the row ends.
    /// </summary>
    private static IEnumerable<string> Wrapped(string line)
    {
        if (line.Length <= Width) return [line];
        var rows = new List<string>();
        var row = new StringBuilder();
        var word = new StringBuilder();
        foreach (var c in line)
        {
            if (c != ' ')
            {
                word.Append(c);
                continue;
            }
            Place();
            if (row.Length < Width) row.Append(' ');
        }
        Place();
        rows.Add(row.ToString());
        return rows;

        void Place()
        {
            if (row.Length > 0 && row.Length + word.Length > Width) Break();
            foreach (var c in word.ToString())
            {
                if (row.Length >= Width) Break();
                row.Append(c);
            }
            word.Clear();
        }

        void Break()
        {
            rows.Add(row.ToString());
            row.Clear();
        }
    }

    /// <summary>Text as the terminal shows it.</summary>
    private static string Shown(string text)
    {
        var shown = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            shown.Append(c switch
            {
                '\t' => ' ',
                '«' => '»',
                '»' => '«',
                > 'ÿ' => '?',
                _ => c,
            });
        }
        return shown.ToString();
    }

    /// <summary>
    /// The rows of the recording's dumps which are not blank, with trailing spaces removed,
    /// each marked if it is the first row of a dump.
    /// </summary>
    private static List<(string Line, bool FirstRow)> RecordedLines(string recording)
    {
        var start = 0;
        for (var header = 0; header < 2; header++) start = recording.IndexOf('\n', start) + 1;
        var end = recording.LastIndexOf("\n--- exit ", StringComparison.Ordinal);
        var body = recording[start..end];

        var rows = new List<(string Line, bool FirstRow)>();
        var firstRow = true;
        var at = 0;
        while (at + 1 < body.Length)
        {
            var type = body[at];
            var content = at + 2;
            if (type is ' ' or ']')
            {
                var newline = body.IndexOf('\n', content);
                if (newline < 0) newline = body.Length;
                rows.Add((body[Math.Min(content, newline)..newline].TrimEnd(), firstRow));
                firstRow = false;
                at = newline + 1;
                continue;
            }

            // The row typed on: the prompt, then the next dump, which begins with row 1 and
            // its two characters, or is another row typed on, or the end
            var stop = body.IndexOf("  ", content, StringComparison.Ordinal);
            var newlineAfter = body.IndexOf('\n', content);
            if (newlineAfter >= 0 && (stop < 0 || stop > newlineAfter)) stop = -1;
            var prompt = stop < 0 ? (newlineAfter < 0 ? body[content..] : body[content..newlineAfter]) : body[content..stop];
            rows.Add((prompt.TrimEnd(), false));
            firstRow = true;
            if (stop < 0)
            {
                at = newlineAfter < 0 ? body.Length : newlineAfter + 1;
                firstRow = false;
            }
            else
            {
                at = stop;
            }
        }
        return rows.Where(r => r.Line.Length > 0).ToList();
    }
}
