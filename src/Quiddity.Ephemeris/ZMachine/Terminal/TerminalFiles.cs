using System.Text;
using Quiddity.Ephemeris.ZMachine.Sound;
using Quiddity.Ephemeris.ZMachine.Streams;

namespace Quiddity.Ephemeris.ZMachine.Terminal;

/// <summary>
/// Files as the dumb-frotz interpreter that upstream's tests use asks for them: the screen
/// is dumped, <c>Please enter a filename [DEFAULT]: </c> is written, and a line of standard
/// input names the file, or the default when empty. Saves and restores share a default,
/// at first <c>story.sav</c> and then the last name given; a transcript's is
/// <c>story.scr</c>.
/// </summary>
internal sealed class TerminalFiles : IFileChooser
{
    private readonly TerminalScreen _screen;
    private readonly TerminalKeyboard _keyboard;
    private readonly TerminalOutput _output;
    private readonly Func<string, string> _resolve;
    private readonly List<IDisposable> _open = [];
    private string _saveName = "story.sav";
    private string _transcriptName = "story.scr";

    public TerminalFiles(TerminalScreen screen, TerminalKeyboard keyboard, TerminalOutput output, Func<string, string> resolve)
    {
        _screen = screen;
        _keyboard = keyboard;
        _output = output;
        _resolve = resolve;
    }

    public TextWriter? OpenTranscript()
    {
        var name = Ask(ref _transcriptName);
        try
        {
            var writer = new TerminalTranscript(new StreamWriter(_resolve(name), append: false, Encoding.Latin1));
            _open.Add(writer);
            return writer;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public TextWriter? OpenCommandRecord() => null;

    public TextReader? OpenCommandFile() => null;

    public Stream? OpenSaveFile()
    {
        var name = Ask(ref _saveName);
        try
        {
            return new FileStream(_resolve(name), FileMode.Create, FileAccess.Write);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public Stream? OpenRestoreFile()
    {
        var name = Ask(ref _saveName);
        try
        {
            return new FileStream(_resolve(name), FileMode.Open, FileAccess.Read);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public Stream? OpenAuxiliaryFile(string name, bool forWriting, bool prompt) => null;

    /// <summary>Closes the transcript, if one was opened.</summary>
    public void Close()
    {
        foreach (var file in _open)
        {
            file.Dispose();
        }

        _open.Clear();
    }

    private string Ask(ref string current)
    {
        _screen.FlushWord();
        _screen.Dump();
        _output.Write("Please enter a filename [" + current + "]: ");
        var name = _keyboard.ReadFileName();
        if (name.Length > 0)
        {
            current = name;
        }

        return current;
    }
}

/// <summary>The two bleeps, written straight to standard output rather than to the screen.</summary>
internal sealed class TerminalSound(TerminalOutput output) : ISound
{
    public void Bleep(int number)
    {
        switch (number)
        {
            case 1:
                output.Write("[HIGH-PITCHED BEEP]\n");
                break;
            case 2:
                output.Write("[LOW-PITCHED BEEP]\n");
                break;
        }
    }
}
