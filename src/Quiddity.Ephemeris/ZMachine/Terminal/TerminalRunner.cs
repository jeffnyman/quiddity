using Quiddity.Ephemeris.ZMachine.Execution;
using Quiddity.Ephemeris.ZMachine.Saves;

namespace Quiddity.Ephemeris.ZMachine.Terminal;

/// <summary>
/// How <see cref="TerminalRunner.Run"/> plays a story. The defaults are those of
/// upstream's test recipe, which runs the dumb-frotz interpreter with <c>-w 1000</c>.
/// </summary>
public sealed class TerminalOptions
{
    /// <summary>The screen's width in characters, where text wraps (<c>-w</c>).</summary>
    public int Width { get; init; } = 1000;

    /// <summary>The screen's height in rows (<c>-h</c>).</summary>
    public int Height { get; init; } = 240;

    /// <summary>
    /// Whether each line shown starts with its row's number, modulo 100, in two digits
    /// (<c>-R ln</c>), which shows where on the screen it was.
    /// </summary>
    public bool LineNumbers { get; init; }

    /// <summary>
    /// The Unix time in seconds, which seeds the random numbers. The system clock when not
    /// given.
    /// </summary>
    public Func<long>? Clock { get; init; }

    /// <summary>The random generator's starting state instead of the clock's (<c>-s</c>).</summary>
    public uint? Seed { get; init; }

    /// <summary>
    /// How many states undo keeps (<c>-u</c>). <see cref="UndoHistory.MaxStates"/> when not
    /// given.
    /// </summary>
    public int? UndoLevels { get; init; }

    /// <summary>
    /// The directory that file names typed for saves, restores and transcripts are relative
    /// to. The current directory when not given.
    /// </summary>
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// Turns a file name as typed into the path to open, in place of combining it with
    /// <see cref="WorkingDirectory"/>.
    /// </summary>
    public Func<string, string>? ResolveFile { get; init; }
}

/// <summary>
/// Plays a Version 3, 5 or 8 story file as a terminal program, reproducing the observed output
/// of the dumb-frotz interpreter that upstream's tests play Z-machine stories with:
/// commands from standard input, the screen as text on standard output.
/// </summary>
/// <remarks>
/// The story sees interpreter number 1 and version F, a screen of <see cref="TerminalOptions.Height"/>
/// rows whose width bytes hold <see cref="TerminalOptions.Width"/> modulo 256, Flags 1 with
/// bit 7 set and otherwise its own, Flags 2 without pictures, mouse, sound and menus, and
/// standard revision 1.0. Input is lower-cased but not cut to the buffer's length. Fatal
/// errors are written to standard error as <c>\nFatal error: MESSAGE\n</c> and end the
/// program with status 1; the end of the game or of input ends it with status 0.
/// </remarks>
public static class TerminalRunner
{
    /// <summary>The interpreter number the story is told, a DECSystem-20's.</summary>
    private const InterpreterNumber Number = InterpreterNumber.DecSystem20;

    private const byte Version = (byte)'F';

    /// <summary>Plays <paramref name="story"/> to its end or to the end of the input.</summary>
    /// <param name="story">The story file.</param>
    /// <param name="stdin">The commands, a line each.</param>
    /// <param name="stdout">Where the screen is shown.</param>
    /// <param name="stderr">
    /// Where errors go. Given the same stream as <paramref name="stdout"/>, the two are
    /// interleaved as when a C program's output to a file is captured with its errors.
    /// </param>
    /// <param name="options">How to play it, or null for the recipe's defaults.</param>
    /// <returns>The exit status: 0, or 1 after a fatal error.</returns>
    public static int Run(byte[] story, Stream stdin, Stream stdout, Stream stderr, TerminalOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(stdin);
        ArgumentNullException.ThrowIfNull(stdout);
        ArgumentNullException.ThrowIfNull(stderr);
        options ??= new TerminalOptions();

        var clock = options.Clock ?? (() => DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        var directory = options.WorkingDirectory ?? Directory.GetCurrentDirectory();
        var resolve = options.ResolveFile ?? (name => Path.Combine(directory, name));

        var output = new TerminalOutput(stdout, stderr);
        var version3 = story.Length > 0 && story[0] == 3;
        var screen = new TerminalScreen(output, options.Width, options.Height, options.LineNumbers, version3);
        var keyboard = new TerminalKeyboard(stdin, screen, output, options.LineNumbers);
        var files = new TerminalFiles(screen, keyboard, output, resolve);
        var random = options.Seed is { } seed ? new TerminalRandom(clock, seed) : new TerminalRandom(clock);

        try
        {
            if (options.LineNumbers)
            {
                output.Write("Line numbering ON\n");
            }

            // In Version 3 a story with bit 0 of Flags 1 set is refused, as the test
            // interpreter refuses it.
            if (version3 && story.Length > 1 && (story[1] & 1) != 0)
            {
                throw new TerminalFatalException("Byte swapped story file");
            }

            var memory = (byte[])story.Clone();
            var original = (byte[])story.Clone();
            var interpreter = Interpreter.Load(memory, screen, keyboard, new InterpreterOptions
            {
                Random = random,
                Files = files,
                Sound = new TerminalSound(output),
                InterpreterNumber = Number,
                InterpreterVersion = Version,
                ErrorLevel = ErrorLevel.Never,
                AdjustHeader = header => Describe(header, original, options.Width, options.Height),
                UndoLevels = options.UndoLevels ?? UndoHistory.MaxStates,
                ChecksInputBuffers = false,
                PrintsObjectZeroUnchecked = true,
                NamesUnnamedObjects = true,
                TranscriptFromStoryFile = false,
            });

            try
            {
                interpreter.Run();
            }
            catch (InvalidOperationException e) when (e.Message == GameState.StartingRoutineReturned)
            {
                // The main routine returned, which ends the program as quitting does.
                screen.GameEnded();
            }

            return 0;
        }
        catch (TerminalExitException e)
        {
            return e.Code;
        }
        catch (TerminalFatalException e)
        {
            output.WriteError("\nFatal error: " + e.Message + "\n");
            return 1;
        }
        catch (Exception e) when (e is InvalidOperationException or ArgumentException or InvalidDataException
                                      or NotSupportedException or IndexOutOfRangeException)
        {
            output.WriteError("\nFatal error: " + Message(e) + "\n");
            return 1;
        }
        finally
        {
            files.Close();
            output.Flush();
        }
    }

    // The header fields the story is told, written over the interpreter's own. In Version
    // 3 only Flags 1 and 2 and the standard's revision; the fields that came later are left
    // as the story has them.
    private static void Describe(StoryHeader header, byte[] original, int width, int height)
    {
        if (header.IsVersion3)
        {
            header.Flags1Versions1To3 = (Flags1Versions1To3)(original[1] | 0x20);
            header.Flags2 = (Flags2)((ushort)header.Flags2 & 0xFFE7);
            header.StandardRevisionMajor = 1;
            header.StandardRevisionMinor = 0;
            return;
        }

        header.Flags1 = (Flags1)(original[1] | 0x80);
        header.Flags2 = (Flags2)((ushort)header.Flags2 & 0xFE57);
        header.ScreenHeightLines = (byte)Math.Min(height, 255);
        header.ScreenWidthCharacters = (byte)(width & 0xFF);
        header.ScreenWidthUnits = (ushort)(width & 0xFF);
        header.ScreenHeightUnits = (ushort)height;
        header.FontWidthUnits = 1;
        header.FontHeightUnits = 1;
        header.DefaultBackgroundColor = 0;
        header.DefaultForegroundColor = 0;
        header.StandardRevisionMajor = 1;
        header.StandardRevisionMinor = 0;

        // The header extension is left as the story has it.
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

    // An interpreter error without the address and instruction it names.
    private static string Message(Exception e)
    {
        var message = e.Message;
        if (message.StartsWith("At ", StringComparison.Ordinal))
        {
            var cut = message.IndexOf(": ", StringComparison.Ordinal);
            if (cut > 0)
            {
                message = message[(cut + 2)..];
            }
        }

        return message.TrimEnd('.');
    }
}
