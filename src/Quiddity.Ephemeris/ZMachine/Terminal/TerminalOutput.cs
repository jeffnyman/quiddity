namespace Quiddity.Ephemeris.ZMachine.Terminal;

/// <summary>
/// Standard output and standard error as a C program writing to files sees them: output
/// is held in blocks of 4096 bytes and written a block at a time, while errors are written
/// at once. When both are captured into one file, as upstream's test recipe captures the
/// dumb-frotz interpreter's, an error therefore lands before whatever output was still
/// held, and that order is reproduced when the same stream is given for both.
/// </summary>
internal sealed class TerminalOutput
{
    private const int BlockSize = 4096;

    private readonly Stream _output;
    private readonly Stream _error;
    private readonly byte[] _block = new byte[BlockSize];
    private int _held;

    public TerminalOutput(Stream output, Stream error)
    {
        _output = output;
        _error = error;
    }

    /// <summary>Writes text to standard output, one byte per character, in ISO 8859-1.</summary>
    public void Write(string text)
    {
        foreach (var c in text)
        {
            _block[_held++] = Latin1(c);
            if (_held == BlockSize)
            {
                _output.Write(_block, 0, BlockSize);
                _held = 0;
            }
        }
    }

    /// <summary>Writes text to standard error at once.</summary>
    public void WriteError(string text)
    {
        var bytes = new byte[text.Length];
        for (var i = 0; i < text.Length; i++)
        {
            bytes[i] = Latin1(text[i]);
        }

        _error.Write(bytes);
        _error.Flush();
    }

    /// <summary>Writes out whatever output is held, as the program's exit does.</summary>
    public void Flush()
    {
        _output.Write(_block, 0, _held);
        _held = 0;
        _output.Flush();
    }

    // A character with no ISO 8859-1 form is shown as a question mark.
    private static byte Latin1(char c) => c <= 0xFF ? (byte)c : (byte)'?';
}

/// <summary>The program ends here with an exit code, as at the end of its input.</summary>
internal sealed class TerminalExitException(int code) : Exception("The terminal program has exited.")
{
    public int Code { get; } = code;
}

/// <summary>A fatal error of the interpreter's own, such as a word too long for its buffer.</summary>
internal sealed class TerminalFatalException(string message) : Exception(message);
