using System.Text;
using Quiddity.Ephemeris.ZMachine.Streams;

namespace Quiddity.Ephemeris.ZMachine.Terminal;

/// <summary>
/// A transcript as the dumb-frotz interpreter that upstream's tests use writes it: word
/// wrapped at 80 columns, whatever the width of the screen. A word that would pass column
/// 80 begins a new line, and the spaces before it are dropped; a word longer than a line
/// is cut at 80. Spaces before the player's input are kept if they fit, and the input
/// wraps as words do.
/// </summary>
internal sealed class TerminalTranscript : TextWriter, ITranscriptInput
{
    private const int Width = 80;

    private readonly TextWriter _file;
    private readonly StringBuilder _word = new();
    private int _column;
    private int _spaces;

    public TerminalTranscript(TextWriter file) => _file = file;

    public override Encoding Encoding => _file.Encoding;

    public override void Write(char value)
    {
        switch (value)
        {
            case '\n':
                FinishLine();
                _file.Write('\n');
                _column = 0;
                break;
            case ' ':
                FinishWord();
                _spaces++;
                break;
            default:
                _word.Append(value);
                break;
        }
    }

    public void BeginInput() => FinishLine();

    public override void Flush()
    {
        FinishLine();
        _file.Flush();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            FinishLine();
            _file.Dispose();
        }

        base.Dispose(disposing);
    }

    // The word so far, and the spaces after it if they fit.
    private void FinishLine()
    {
        FinishWord();
        if (_column + _spaces <= Width)
        {
            _file.Write(new string(' ', _spaces));
            _column += _spaces;
        }

        _spaces = 0;
    }

    private void FinishWord()
    {
        if (_word.Length == 0)
        {
            return;
        }

        var word = _word.ToString();
        _word.Clear();
        if (_column + _spaces + word.Length <= Width)
        {
            _file.Write(new string(' ', _spaces));
            _file.Write(word);
            _column += _spaces + word.Length;
            _spaces = 0;
            return;
        }

        _spaces = 0;
        if (_column > 0)
        {
            _file.Write('\n');
            _column = 0;
        }

        while (word.Length > Width)
        {
            _file.Write(word[..Width]);
            _file.Write('\n');
            word = word[Width..];
        }

        _file.Write(word);
        _column = word.Length;
    }
}
