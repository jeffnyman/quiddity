using Quiddity.Ephemeris.ZMachine.Input;

namespace Quiddity.Ephemeris.ZMachine.Terminal;

/// <summary>
/// Input from standard input, a line at a time, as the dumb-frotz interpreter that
/// upstream's tests use reads it: the screen is dumped before each line is read, a line
/// ending a command is echoed into the screen, single keys are taken from a line one by
/// one (an empty line is the Enter key), and lines may hold backslash escapes.
/// </summary>
/// <remarks>
/// At the end of input, including a last line with no newline, the program exits at once
/// with status 0. A timed read never times out, since no time passes while input is read
/// from a file.
/// </remarks>
internal sealed class TerminalKeyboard : IInput
{
    private static readonly string Help = string.Join(
        "\n",
        [
            "DUMB-FROTZ runtime help:",
            "  General Commands:",
            "    \\help    Show this message.",
            "    \\set     Show the current values of runtime settings.",
            "    \\s       Show the current contents of the whole screen.",
            "    \\d       Discard the part of the input before the cursor.",
            "    \\wN      Advance clock N/10 seconds, possibly causing the current",
            "                and subsequent inputs to timeout.",
            "    \\w       Advance clock by the amount of real time since this input",
            "                started (times the current speed factor).",
            "    \\t       Advance clock just enough to timeout the current input",
            "  Reverse-Video Display Method Settings:",
            "    \\rn   none    \\rc   CAPS    \\rd   doublestrike    \\ru   underline",
            "    \\rbC  show rv blanks as char C (orthogonal to above modes)",
            "  Output Compression Settings:",
            "    \\cn      none: show whole screen before every input.",
            "    \\cm      max: show only lines that have new nonblank characters.",
            "    \\cs      spans: like max, but emit a blank line between each span of",
            "                screen lines shown.",
            "    \\chN     Hide top N lines (orthogonal to above modes).",
            "  Misc Settings:",
            "    \\sfX     Set speed factor to X.  (0 = never timeout automatically).",
            "    \\mp      Toggle use of MORE prompts",
            "    \\ln      Toggle display of line numbers.",
            "    \\lt      Toggle display of the line type identification chars.",
            "    \\vb      Toggle visual bell.",
            "    \\pb      Toggle display of picture outline boxes.",
            "    (Toggle commands can be followed by a 1 or 0 to set value ON or OFF.)",
            "  Character Escapes:",
            "    \\\\  backslash    \\#  backspace    \\[  escape    \\_  return",
            "    \\< \\> \\^ \\.  cursor motion        \\1 ..\\0  f1..f10",
            "    \\D ..\\X   Standard Frotz hotkeys.  Use \\H (help) to see the list.",
            "  Line Type Identification Characters:",
            "    Input lines:",
            "      untimed  timed",
            "      >        T      A regular line-oriented input",
            "      )        t      A single-character input",
            "      }        D      A line input with some input before the cursor.",
            "                         (Use \\d to discard it.)",
            "    Output lines:",
            "      ]     Output line that contains the cursor.",
            "      .     A blank line emitted as part of span compression.",
            "            (blank) Any other output line.",
            "",
        ]);

    private readonly Stream _input;
    private readonly TerminalScreen _screen;
    private readonly TerminalOutput _output;
    private readonly bool _lineNumbers;
    private readonly Queue<ushort> _keys = new();

    public TerminalKeyboard(Stream input, TerminalScreen screen, TerminalOutput output, bool lineNumbers)
    {
        _input = input;
        _screen = screen;
        _output = output;
        _lineNumbers = lineNumbers;
    }

    public bool SupportsTimedInput => true;

    public LineInput ReadLine(LineInputRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var type = request.Initial.Count > 0
            ? (request.Timer is null ? '}' : 'D')
            : (request.Timer is null ? '>' : 'T');
        var typed = ReadCommandLine(type);

        _screen.EchoLine(typed.Select(code => (char)code));

        var text = new List<ushort>(request.Initial);
        text.AddRange(typed);
        return new LineInput(text, 13);
    }

    public ushort ReadKey(InputTimer? timer)
    {
        if (_keys.Count == 0)
        {
            var keys = ReadCommandLine(timer is null ? ')' : 't');

            // An empty line is the Enter key; a line's own end is no key at all.
            if (keys.Count == 0)
            {
                keys.Add(13);
            }

            foreach (var key in keys)
            {
                _keys.Enqueue(key);
            }
        }

        return _keys.Dequeue();
    }

    /// <summary>
    /// Reads a line of standard input for a file name, after whatever the caller printed,
    /// with no escapes; the program exits at the end of input.
    /// </summary>
    public string ReadFileName() => ReadRawLine() ?? throw new TerminalExitException(0);

    // Dumps the screen with the input line's type, then reads a line and carries out its
    // escapes, asking again after a command such as \s.
    private List<ushort> ReadCommandLine(char type)
    {
        while (true)
        {
            _screen.DumpForInput(type);
            var codes = new List<ushort>();
            if (ReadEscapedLine(codes))
            {
                return codes;
            }
        }
    }

    // Reads one line into codes. Returns false if the line was a command, after carrying
    // it out.
    private bool ReadEscapedLine(List<ushort> codes)
    {
        var line = ReadRawLine() ?? throw new TerminalExitException(0);
        switch (line)
        {
            case "\\help":
                _output.Write(Help);
                return false;
            case "\\set":
                _output.Write(Settings());
                return false;
            case "\\s":
                _screen.DumpWholeScreen();
                return false;
        }

        Unescape(line, codes);
        return true;
    }

    // The characters of a line as codes, with its escapes replaced. An unknown escape is
    // reported, and the rest of the line is dropped.
    private void Unescape(string line, List<ushort> codes)
    {
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c != '\\')
            {
                codes.Add(c);
                continue;
            }

            var escape = i + 1 < line.Length ? line[++i] : '\n';
            ushort? code = escape switch
            {
                '\\' => '\\',
                '#' => 8,
                '[' => 27,
                '_' => 13,
                '^' => 129,
                '.' => 130,
                '<' => 131,
                '>' => 132,
                >= '1' and <= '9' => (ushort)(133 + (escape - '1')),
                '0' => 142,
                _ => null,
            };

            if (code is null)
            {
                _output.WriteError("DUMB-FROTZ: unknown escape char: " + escape + "\nEnter \\help to see the list\n");
                return;
            }

            codes.Add(code.Value);
        }
    }

    private string Settings() =>
        "Speed Factor 1\n" +
        "More Prompts OFF\n" +
        "Compression Mode SPANS, hiding top 1 lines\n" +
        "Picture Boxes display ON\n" +
        "Visual Bell ON\n" +
        "[HIGH-PITCHED BEEP]\n" +
        "[LOW-PITCHED BEEP]\n" +
        "Line Numbering " + (_lineNumbers ? "ON" : "OFF") + "\n" +
        "Line-Type display " + (_screen.LineTypes ? "ON" : "OFF") + "\n" +
        "Reverse-Video mode NONE, Blanks reverse to ' ': sample reverse text\n";

    // A line of standard input without its newline, its bytes as ISO 8859-1 characters,
    // or null at the end of input: a last line with no newline does not count.
    private string? ReadRawLine()
    {
        var line = new List<char>();
        while (true)
        {
            var b = _input.ReadByte();
            if (b < 0)
            {
                return null;
            }

            if (b == '\n')
            {
                return new string([.. line]);
            }

            line.Add((char)b);
        }
    }
}
