using System.Globalization;
using System.Text;
using Quiddity.Ephemeris.ZMachine.Screen;

namespace Quiddity.Ephemeris.ZMachine.Terminal;

/// <summary>
/// A screen that reproduces the observed output of the dumb-frotz interpreter that
/// upstream's tests use: the story's text is drawn into a grid of characters, and the grid
/// is shown on standard output only at certain moments, and then only the rows that hold
/// something new.
/// </summary>
/// <remarks>
/// <para>
/// Each cell holds a character, whether it is in reverse video, and whether it is new: a
/// cell becomes new when a character other than a space is written into it and changes
/// what it holds. Rows keep their cells' flags when a window scrolls, and the blank row a
/// scroll brings in at the bottom has every cell flagged, so that what is typed there
/// before the next dump that clears flags is new. Only a flagged cell that is not blank
/// makes its row new. A dump prints rows as lines, each a type character, a space, and
/// the row's text with trailing blanks removed; it then clears every flag, unless it
/// printed nothing but the input line.
/// </para>
/// <para>
/// Before input, row 1 is printed, then every row from the first new row (row 1 never
/// counts) down to the cursor's, the cursor's as the input line: its text up to the
/// cursor, trailing spaces kept, with no newline. With nothing new, only the input line
/// is printed. At other moments (after the lower window has taken one line feed fewer
/// than its height, before a file name is asked for, and at the end) row 1 and the rows
/// from the first new row to the last are printed, or nothing when nothing is new.
/// </para>
/// <para>
/// Text in the lower window is held back a word at a time while buffering is on, and a
/// word still held when the game quits is lost. A word of 199 characters or more is a
/// fatal error. Text is wrapped at word boundaries to the screen's width. A newline in
/// the upper window moves its cursor below the window's last row, and the next character
/// printed scrolls the upper window up a row to make room.
/// </para>
/// <para>
/// A Version 3 story is shown differently: row 1 is the status line and the upper window
/// begins below it, the lower window's cursor begins on the bottom row, giving the upper
/// window lines clears them, and lines are printed without type characters.
/// </para>
/// </remarks>
internal sealed class TerminalScreen : IScreen
{
    /// <summary>The longest word the buffer can hold; one more character is fatal.</summary>
    private const int WordLimit = 199;

    private readonly TerminalOutput _output;
    private readonly bool _lineNumbers;
    private readonly Row[] _rows;
    private readonly List<(char Character, bool Reverse)> _word = [];

    // The rows above the upper window: the status line's, in Version 3.
    private readonly int _top;

    private int _upperLines;
    private int _window;
    private int _lowerRow = 1;
    private int _lowerColumn = 1;
    private int _upperRow = 1;
    private int _upperColumn = 1;
    private bool _buffering = true;
    private int _lineFeeds;

    public TerminalScreen(TerminalOutput output, int width, int height, bool lineNumbers, bool version3 = false)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);

        _output = output;
        _lineNumbers = lineNumbers;
        Width = width;
        Height = height;
        _top = version3 && height > 1 ? 1 : 0;
        LineTypes = !version3;
        _lowerRow = version3 ? height : 1;

        // Rows are counted from 1, so row 0 is unused.
        _rows = new Row[height + 1];
        for (var i = 0; i <= height; i++)
        {
            _rows[i] = new Row(width);
        }
    }

    public int Width { get; }

    public int Height { get; }

    public ScreenCapabilities Capabilities => ScreenCapabilities.None;

    public ScreenColor DefaultForeground => ScreenColor.Black;

    public ScreenColor DefaultBackground => ScreenColor.White;

    /// <summary>
    /// Whether each line begins with its type character and a space: on, except for a
    /// Version 3 story.
    /// </summary>
    public bool LineTypes { get; }

    private bool IsVersion3 => !LineTypes;

    private int LowerHeight => Height - _top - _upperLines;

    private int CursorRow => _window == ScreenModel.Upper ? Math.Clamp(_upperRow + _top, 1, Height) : _lowerRow;

    private int CursorColumn => _window == ScreenModel.Upper ? _upperColumn : _lowerColumn;

    /// <summary>ISO 8859-1 can be shown; anything else comes out as a question mark.</summary>
    public bool CanPrint(char character) => character <= 0xFF;

    public string? ShowZscii(ushort zscii, char? character) => zscii switch
    {
        // A tab is a space, and a sentence space two.
        9 => " ",
        11 => "  ",

        // The quotation marks come out the other way round.
        162 => "\u00AB",
        163 => "\u00BB",

        // An extra character the story does not define.
        >= 155 and <= 251 when character is null => "?",
        _ => null,
    };

    public string ShowControlCharacter(char character) => character switch
    {
        '\t' => " ",
        (char)0x7F => "",
        _ => "?",
    };

    public void Print(string text, TextAttributes attributes)
    {
        var reverse = attributes.Style.HasFlag(TextStyle.ReverseVideo);

        foreach (var c in text)
        {
            if (c == ' ')
            {
                FlushWord();
                PutLowerSpace(reverse);
            }
            else if (_buffering)
            {
                _word.Add((c, reverse));
                if (_word.Count >= WordLimit)
                {
                    throw new TerminalFatalException("Text buffer overflow");
                }
            }
            else
            {
                PutLower(c, reverse, markNew: true);
            }
        }
    }

    public void NewLine()
    {
        FlushWord();
        LineFeed();
    }

    public void EraseLowerWindow(ScreenColor background)
    {
        // Done in WindowErased, which says which windows went.
    }

    public void EraseToEndOfLine(ScreenColor background)
    {
        FlushWord();
        if (_lowerColumn <= Width)
        {
            _rows[_lowerRow].Clear(_lowerColumn);
        }
    }

    public void MorePrompt()
    {
    }

    public void UpdateUpperWindow(ScreenModel model)
    {
    }

    public void WindowSplit(int lines)
    {
        FlushWord();
        _upperLines = Math.Clamp(lines, 0, Height - _top);

        // Only in Version 3 does a split clear the upper window. The lower window's cursor
        // cannot stay inside it.
        if (IsVersion3 && _upperLines > 0)
        {
            ClearRows(_top + 1, _top + _upperLines);
        }

        if (_lowerRow <= _top + _upperLines)
        {
            _lowerRow = Math.Min(_top + _upperLines + 1, Height);
            _lowerColumn = 1;
        }

        if (_upperRow > _upperLines)
        {
            _upperRow = 1;
            _upperColumn = 1;
        }
    }

    /// <summary>The status line, written across row 1.</summary>
    public void StatusLineShown(StatusLine status)
    {
        if (_top == 0)
        {
            return;
        }

        var line = status.Layout(Width);
        for (var column = 1; column <= Width; column++)
        {
            var c = line[column - 1];
            Put(1, column, CanPrint(c) ? c : '?', reverse: true, markNew: true);
        }
    }

    public void WindowSelected(int window)
    {
        FlushWord();
        _window = window;
        if (window == ScreenModel.Upper)
        {
            _upperRow = 1;
            _upperColumn = 1;
        }
    }

    public void UpperCursorMoved(int row, int column)
    {
        _upperRow = row;
        _upperColumn = column;
    }

    public void UpperPrinted(int row, int column, char character, TextAttributes attributes)
    {
        if (_upperLines > 0 && _upperRow > _upperLines)
        {
            ScrollUp(_top + 1, _top + _upperLines);
            _upperRow = _upperLines;
        }

        if (_upperColumn <= Width && _upperRow >= 1 && _upperRow + _top <= Height)
        {
            Put(_upperRow + _top, _upperColumn, character, attributes.Style.HasFlag(TextStyle.ReverseVideo), markNew: true);
        }

        _upperColumn++;
    }

    public void UpperNewLine()
    {
        _upperColumn = 1;
        if (_upperLines > 0 && _upperRow > _upperLines)
        {
            ScrollUp(_top + 1, _top + _upperLines);
        }
        else
        {
            _upperRow++;
        }
    }

    public void WindowErased(int window)
    {
        FlushWord();

        switch (window)
        {
            case -1:
                _upperLines = 0;
                ClearRows(1, Height);
                _window = ScreenModel.Lower;
                _lowerRow = IsVersion3 ? Height : 1;
                _lowerColumn = 1;
                _upperRow = 1;
                _upperColumn = 1;
                break;
            case -2:
                ClearRows(1, Height);
                _lowerRow = Math.Min(_top + _upperLines + 1, Height);
                _lowerColumn = 1;
                break;
            case ScreenModel.Lower:
                ClearRows(_top + _upperLines + 1, Height);
                _lowerRow = Math.Min(_top + _upperLines + 1, Height);
                _lowerColumn = 1;
                break;
            case ScreenModel.Upper:
                ClearRows(_top + 1, _top + _upperLines);
                _upperRow = 1;
                _upperColumn = 1;
                break;
        }
    }

    public void UpperLineErased(int row, int column)
    {
        if (row >= 1 && row + _top <= Height && column <= Width)
        {
            _rows[row + _top].Clear(column);
        }
    }

    public void BufferModeChanged(bool buffering)
    {
        FlushWord();
        _buffering = buffering;
    }

    public (int Row, int Column)? ReportCursor()
    {
        FlushWord();
        return _window == ScreenModel.Upper
            ? (_upperRow, _upperColumn)
            : (_lowerRow - _top - _upperLines, _lowerColumn);
    }

    public void ScreenReset()
    {
        FlushWord();
        _buffering = true;
    }

    /// <summary>The game has quit: a word still held back is lost, and the screen is shown a last time.</summary>
    public void GameEnded()
    {
        _word.Clear();
        Dump();
    }

    /// <summary>Puts any word held back onto the screen.</summary>
    public void FlushWord()
    {
        if (_word.Count == 0)
        {
            return;
        }

        // A word that does not fit on the row moves whole to the next.
        if (_lowerColumn > 1 && _lowerColumn + _word.Count - 1 > Width)
        {
            LineFeed();
        }

        foreach (var (c, reverse) in _word)
        {
            PutLower(c, reverse, markNew: true);
        }

        _word.Clear();
    }

    /// <summary>
    /// Writes what the player typed into the lower window after the prompt, in the case
    /// typed, without marking it new, then ends the line as the Enter key does.
    /// </summary>
    public void EchoLine(IEnumerable<char> typed)
    {
        FlushWord();
        foreach (var c in typed)
        {
            PutLower(c, reverse: false, markNew: false);
        }

        LineFeed();
    }

    /// <summary>
    /// The dump made before input is read: row 1, then the rows from the first new one to
    /// the cursor's, which is printed as the input line, its type character first.
    /// </summary>
    public void DumpForInput(char type)
    {
        FlushWord();
        var (first, _) = NewRows();
        var cursor = CursorRow;
        var text = new StringBuilder();

        if (first != 0)
        {
            AppendLine(text, 1, ' ');
            for (var row = first; row < cursor; row++)
            {
                AppendLine(text, row, ' ');
            }
        }

        // A dump of the input line alone leaves the flags as they are.
        var printedRows = first != 0;

        // The input line: the row up to the cursor, trailing spaces kept, and no newline.
        AppendPrefix(text, cursor, type);
        var row1 = _rows[cursor];
        var end = Math.Min(CursorColumn - 1, Width);
        for (var column = 1; column <= end; column++)
        {
            text.Append(row1.Text[column]);
        }

        _output.Write(text.ToString());
        if (printedRows)
        {
            ClearNew();
        }
        else
        {
            _lineFeeds = 0;
        }
    }

    /// <summary>
    /// Any other dump: row 1, then the rows from the first new one to the last, or nothing
    /// at all when no row but the first has anything new.
    /// </summary>
    public void Dump()
    {
        var (first, last) = NewRows();
        if (first == 0)
        {
            _lineFeeds = 0;
            return;
        }

        var cursor = CursorRow;
        var text = new StringBuilder();
        AppendLine(text, 1, ' ');
        for (var row = first; row <= last; row++)
        {
            AppendLine(text, row, row == cursor ? ']' : ' ');
        }

        _output.Write(text.ToString());
        ClearNew();
    }

    /// <summary>Shows every row of the screen, the cursor's marked, as the <c>\s</c> command does.</summary>
    public void DumpWholeScreen()
    {
        var cursor = CursorRow;
        var text = new StringBuilder();
        for (var row = 1; row <= Height; row++)
        {
            AppendLine(text, row, row == cursor ? ']' : ' ');
        }

        _output.Write(text.ToString());
        ClearNew();
    }

    private void AppendPrefix(StringBuilder text, int row, char type)
    {
        if (_lineNumbers)
        {
            text.Append((row % 100).ToString("D2", CultureInfo.InvariantCulture));
        }

        if (LineTypes)
        {
            text.Append(type).Append(' ');
        }
        else if (_lineNumbers)
        {
            text.Append(' ');
        }
    }

    private void AppendLine(StringBuilder text, int row, char type)
    {
        AppendPrefix(text, row, type);
        var cells = _rows[row].Text;
        var end = Width;
        while (end >= 1 && cells[end] == ' ')
        {
            end--;
        }

        text.Append(cells, 1, end).Append('\n');
    }

    // The first and last rows below row 1 holding a new cell, or 0 and 0 for none.
    private (int First, int Last) NewRows()
    {
        int first = 0, last = 0;
        for (var row = 2; row <= Height; row++)
        {
            if (_rows[row].HasNew())
            {
                if (first == 0)
                {
                    first = row;
                }

                last = row;
            }
        }

        return (first, last);
    }

    private void ClearNew()
    {
        for (var row = 1; row <= Height; row++)
        {
            _rows[row].ClearNew();
        }

        _lineFeeds = 0;
    }

    // A space in the lower window: one that falls past the end of a row is dropped, as
    // are any after it, since they would start the next row.
    private void PutLowerSpace(bool reverse)
    {
        if (_lowerColumn <= Width)
        {
            PutLower(' ', reverse, markNew: true);
        }
    }

    private void PutLower(char c, bool reverse, bool markNew)
    {
        if (_lowerColumn > Width)
        {
            LineFeed();
        }

        Put(_lowerRow, _lowerColumn, c, reverse, markNew);
        _lowerColumn++;
    }

    private void Put(int row, int column, char c, bool reverse, bool markNew)
    {
        var cells = _rows[row];
        if (markNew && c != ' ' && (cells.Text[column] != c || cells.Reverse[column] != reverse))
        {
            cells.MarkNew(column);
        }

        cells.Text[column] = c;
        cells.Reverse[column] = reverse;
    }

    // A line feed in the lower window, which scrolls it at the bottom. Once the window has
    // taken one line feed fewer than its height since the last dump, the screen is dumped.
    private void LineFeed()
    {
        if (_lowerRow < Height)
        {
            _lowerRow++;
        }
        else
        {
            ScrollUp(_top + _upperLines + 1, Height);
        }

        _lowerColumn = 1;
        _lineFeeds++;
        if (_lineFeeds >= Math.Max(LowerHeight - 1, 1))
        {
            Dump();
            _lineFeeds = 0;
        }
    }

    // Moves rows top+1 to bottom up one, with their new flags, and blanks the bottom row,
    // every cell of which is flagged.
    private void ScrollUp(int top, int bottom)
    {
        if (top >= bottom)
        {
            if (top == bottom)
            {
                _rows[top].Clear(1);
                _rows[top].MarkAllNew();
            }

            return;
        }

        var leaving = _rows[top];
        Array.Copy(_rows, top + 1, _rows, top, bottom - top);
        leaving.Clear(1);
        leaving.MarkAllNew();
        _rows[bottom] = leaving;
    }

    private void ClearRows(int top, int bottom)
    {
        for (var row = Math.Max(top, 1); row <= Math.Min(bottom, Height); row++)
        {
            _rows[row].Clear(1);
        }
    }

    /// <summary>One row of the grid, its columns counted from 1.</summary>
    private sealed class Row
    {
        private readonly bool[] _new;
        private bool _anyNew;

        public Row(int width)
        {
            Text = new char[width + 1];
            Reverse = new bool[width + 1];
            _new = new bool[width + 1];
            Array.Fill(Text, ' ');
        }

        public char[] Text { get; }

        public bool[] Reverse { get; }

        public void MarkNew(int column)
        {
            _new[column] = true;
            _anyNew = true;
        }

        public void MarkAllNew()
        {
            Array.Fill(_new, true, 1, _new.Length - 1);
            _anyNew = true;
        }

        // Whether a flagged cell holds something other than a blank.
        public bool HasNew()
        {
            if (!_anyNew)
            {
                return false;
            }

            for (var column = Array.IndexOf(_new, true); column >= 0; column = Array.IndexOf(_new, true, column + 1))
            {
                if (Text[column] != ' ')
                {
                    return true;
                }
            }

            return false;
        }

        public void ClearNew()
        {
            if (_anyNew)
            {
                Array.Clear(_new);
                _anyNew = false;
            }
        }

        // Blanks the row from a column to its end, with nothing there new any more.
        public void Clear(int fromColumn)
        {
            Array.Fill(Text, ' ', fromColumn, Text.Length - fromColumn);
            Array.Clear(Reverse, fromColumn, Reverse.Length - fromColumn);
            Array.Clear(_new, fromColumn, _new.Length - fromColumn);
        }
    }
}
