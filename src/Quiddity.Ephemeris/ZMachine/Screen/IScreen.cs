// Derived from Rezrov: src/Rezrov.ZMachine/Screen/IScreen.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.ZMachine.Input;

namespace Quiddity.Ephemeris.ZMachine.Screen;

/// <summary>
/// What a host provides for the screen model to draw on.
/// </summary>
/// <remarks>
/// The rules of section 8 live in <see cref="ScreenModel"/>, which owns
/// the windows, cursors, styles, and the upper window's contents. What
/// is left for a frontend is small: say how big the screen is and what
/// it can show, take the lower window's text as a stream of styled runs
/// and newlines, and repaint the upper window from the model when told
/// it changed. A host that only writes a stream can ignore the upper
/// window entirely; a terminal or a GUI paints it.
///
/// This is the same division Frotz makes between its common screen code
/// and its os_ layer, with one difference: the upper window's cells are
/// kept here in the model, so no frontend has to keep its own copy.
///
/// The members with bodies are notifications a simple frontend can
/// ignore. A frontend that has to reproduce another interpreter's output
/// exactly hears through them every change the game makes to the screen:
/// splits, the window selected, the upper window's cursor and every
/// character placed there, erasures, the buffering mode, and each wait
/// for input with what was asked for and what came back.
/// </remarks>
public interface IScreen
{
    /// <summary>[zm 8.4] Width in characters.</summary>
    int Width { get; }

    /// <summary>[zm 8.4] Height in lines.</summary>
    int Height { get; }

    ScreenCapabilities Capabilities { get; }

    /// <summary>
    /// [zm 8.3.3] The color text is shown in unless the game asks for
    /// another. An actual color, black to white.
    /// </summary>
    ScreenColor DefaultForeground { get; }

    /// <summary>[zm 8.3.3] The color behind text by default.</summary>
    ScreenColor DefaultBackground { get; }

    /// <summary>
    /// Whether a Unicode character can be shown, for check_unicode.
    /// [zm 3.8.5.4.1] Everything below $0100 must be, at least as a
    /// textual equivalent.
    /// </summary>
    bool CanPrint(char character);

    /// <summary>
    /// Shows a run of text in the lower window at the cursor, in one
    /// set of attributes. The model has already decided where lines
    /// break when it is wrapping.
    /// </summary>
    void Print(string text, TextAttributes attributes);

    /// <summary>
    /// Ends the current line of the lower window, scrolling it if the
    /// frontend is a grid.
    /// </summary>
    void NewLine();

    /// <summary>
    /// Ends the current line because the text ran out of width rather
    /// than because the game ended it. Only called when the model wraps,
    /// that is when <see cref="ScreenCapabilities.WrapsText"/> is
    /// declared.
    /// </summary>
    /// <remarks>
    /// The same break on the screen, and a frontend that only paints
    /// is right to treat it as one, which is why it falls back to
    /// <see cref="NewLine"/>. It is told apart for the sake of a
    /// frontend that keeps the text: a break the game printed belongs
    /// to the text and must survive, while a break the width forced is
    /// a fact about the old width and has to be forgotten before the
    /// text can be laid out again at a new one.
    /// </remarks>
    void WrapLine() => NewLine();

    /// <summary>
    /// [zm 7.2] A space that fell at the right edge and was not drawn,
    /// because the line had no room for it and the next word starts
    /// the next line. Only called when the model wraps.
    /// </summary>
    /// <remarks>
    /// Nothing to paint, so a frontend that only paints ignores it.
    /// A frontend that keeps its text keeps the space: it is part of
    /// what the game said, and only the width it arrived at made it
    /// invisible. Dropped, it would come back as two words run
    /// together the moment the screen was laid out any wider.
    /// </remarks>
    void SwallowedSpace(TextAttributes attributes)
    {
    }

    /// <summary>
    /// [zm 8.7.3.2] Clears the lower window to the background color.
    /// </summary>
    void EraseLowerWindow(ScreenColor background);

    /// <summary>
    /// [zm op:erase_line] Clears from the lower window's cursor to the
    /// end of its line.
    /// </summary>
    void EraseToEndOfLine(ScreenColor background);

    /// <summary>
    /// [zm 8.4.1] Pauses for the player to read a full screen of text.
    /// Called only when <see cref="ScreenCapabilities.PagesText"/> is
    /// declared.
    /// </summary>
    void MorePrompt();

    /// <summary>
    /// The upper window changed, or the model is about to wait for input
    /// or to quit, so a frontend that shows it should repaint from
    /// <paramref name="model"/> now. <see cref="ScreenModel.IsPausing"/>
    /// tells a pause from a repaint in the middle of a turn.
    /// </summary>
    void UpdateUpperWindow(ScreenModel model);

    /// <summary>
    /// [zm op:split_window] The upper window is now
    /// <paramref name="lines"/> lines high, 0 when the screen is unsplit.
    /// Called for every split the game asks for, and for the implicit
    /// one [zm 8.7.2.3.1] a cursor below the split makes.
    /// </summary>
    void WindowSplit(int lines)
    {
    }

    /// <summary>
    /// [zm 8.2] The Version 3 status line, shown above the upper window
    /// whenever the game asks. A screen that draws no status line
    /// ignores it.
    /// </summary>
    void StatusLineShown(StatusLine status)
    {
    }

    /// <summary>
    /// [zm op:set_window] Text now goes to <paramref name="window"/>:
    /// 0 for the lower window, 1 for the upper, whose cursor [zm 8.7.2]
    /// has just gone to the top left.
    /// </summary>
    void WindowSelected(int window)
    {
    }

    /// <summary>
    /// [zm op:set_cursor] The upper window's cursor is now at
    /// <paramref name="row"/> and <paramref name="column"/>, both from 1,
    /// after any correction the model made to a position the game gave
    /// outside the window.
    /// </summary>
    void UpperCursorMoved(int row, int column)
    {
    }

    /// <summary>
    /// [zm 8.6.1.1.1] A character was printed into the upper window's
    /// cell at <paramref name="row"/> and <paramref name="column"/>,
    /// both from 1, overlaying whatever was there. A character that
    /// falls past the right edge is [zm 8.7.3.1] dropped, and is not
    /// reported.
    /// </summary>
    void UpperPrinted(int row, int column, char character, TextAttributes attributes)
    {
    }

    /// <summary>
    /// [zm op:erase_window] The game erased <paramref name="window"/>:
    /// -1 for the whole screen unsplit, -2 for the whole screen as it is
    /// split, 0 for the lower window, or 1 for the upper. Called after
    /// the model has done so, and after <see cref="EraseLowerWindow"/>
    /// where the lower window was among those erased.
    /// </summary>
    void WindowErased(int window)
    {
    }

    /// <summary>
    /// [zm op:erase_line] The upper window's row <paramref name="row"/>
    /// was cleared from <paramref name="column"/> to its end.
    /// </summary>
    void UpperLineErased(int row, int column)
    {
    }

    /// <summary>
    /// [zm op:buffer_mode] Word buffering in the lower window is now on
    /// or off. Matters to a frontend that wraps for itself.
    /// </summary>
    void BufferModeChanged(bool buffering)
    {
    }

    /// <summary>
    /// [zm op:read] The game is about to wait for a line of input: the
    /// model has flushed what it had and the upper window is repainted.
    /// <see cref="LineInputRequest.Initial"/> holds any text left over
    /// from an interrupted read, which the game has already shown.
    /// </summary>
    void LineRequested(LineInputRequest request)
    {
    }

    /// <summary>
    /// [zm op:read] A line of input has been read.
    /// </summary>
    /// <param name="line">The text and the key that ended it.</param>
    /// <param name="fromFile">
    /// True when the line came from a file of commands, in which case the
    /// model has printed it to the lower window itself, since nobody
    /// typed it.
    /// </param>
    void LineRead(LineInput line, bool fromFile)
    {
    }

    /// <summary>
    /// [zm op:read_char] The game is about to wait for a single key.
    /// </summary>
    void KeyRequested(InputTimer? timer)
    {
    }

    /// <summary>
    /// [zm op:read_char] A key has been read: a ZSCII code, or 0 when a
    /// timer's interrupt routine ended the wait.
    /// </summary>
    void KeyRead(ushort key)
    {
    }

    /// <summary>
    /// [zm op:new_line] A newline was printed in the upper window. The
    /// model has moved its own cursor to the start of the next line, or
    /// left it on the last line of the window, which never scrolls.
    /// </summary>
    void UpperNewLine()
    {
    }

    /// <summary>
    /// [zm op:get_cursor] The cursor of the selected window as the game
    /// is to be told it, row and column from 1 relative to the window's
    /// top left, or null to let the model answer with the upper
    /// window's cursor, which it keeps itself.
    /// </summary>
    (int Row, int Column)? ReportCursor() => null;

    /// <summary>
    /// [zm 3.8] What to show for a ZSCII code printed in place of
    /// <paramref name="character"/>, the character the standard and the
    /// story's translation table give it, which is null for a code with
    /// none on output, such as an undefined extra character. Null keeps
    /// the model's own answer: that character, or nothing.
    /// </summary>
    string? ShowZscii(ushort zscii, char? character) => null;

    /// <summary>
    /// [zm op:print_unicode] What to show for a control character the
    /// game asked to print, which has no form of its own: by default a
    /// question mark.
    /// </summary>
    string ShowControlCharacter(char character) => "?";

    /// <summary>
    /// The model has put the screen as it is at the start of a game, at
    /// the start and after a restart: default styles and colors, and
    /// buffering on. The erasure of the whole screen that goes with it
    /// is reported separately.
    /// </summary>
    void ScreenReset()
    {
    }

    /// <summary>
    /// [zm op:quit] The game has ended, and the screen is as it leaves
    /// it.
    /// </summary>
    void GameEnded()
    {
    }
}
