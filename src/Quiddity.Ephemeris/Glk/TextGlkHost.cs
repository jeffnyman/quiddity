// Derived from Rezrov: src/Rezrov.Glulx/Glk/IGlkDisplay.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using System.Globalization;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// A host over a <see cref="TextWriter"/> and a <see cref="TextReader"/>: one stream of text
/// out, lines of text in. What is printed to text buffer windows is written out, with the
/// lines the player typed echoed into them; text grids (such as a status line) are kept by
/// the library but not shown; nothing is drawn or played.
/// </summary>
/// <remarks>
/// A line is read for a line request; for a key, a line is read and its first character
/// taken, or return for an empty line. A file prompt is written out, and its answer read as
/// a line. If <paramref name="hasPointer"/> is set, a line <c>[click X,Y]</c> clicks a window
/// waiting for a click, and a line <c>[link N]</c> selects a hyperlink in a window waiting for
/// one. When the input ends, the run ends.
/// </remarks>
/// <param name="writer">Where text buffer output goes.</param>
/// <param name="reader">Where lines come from, or null for none at all.</param>
/// <param name="width">The display's width in characters.</param>
/// <param name="height">The display's height in lines.</param>
/// <param name="hasPointer">Whether clicks and hyperlinks can be given as lines.</param>
public class TextGlkHost(TextWriter writer, TextReader? reader = null, int width = 80, int height = 24, bool hasPointer = false) : IGlkHost
{
    private readonly TextReader reader = reader ?? TextReader.Null;
    private readonly Dictionary<int, uint> types = [];

    /// <summary>
    /// Whether the lines the player typed, which the library echoes into the window in the
    /// input style, are written out (as they are by default).
    /// </summary>
    public bool ShowInputEcho { get; set; } = true;

    /// <inheritdoc/>
    public int Width { get; set; } = width;

    /// <inheritdoc/>
    public int Height { get; set; } = height;

    /// <summary>The warnings the library gave, in order.</summary>
    public List<string> Warnings { get; } = [];

    /// <inheritdoc/>
    public bool CanReportMouse(uint wintype) => hasPointer && wintype is wintype_TextGrid;

    /// <inheritdoc/>
    public bool CanReportHyperlinks(uint wintype) => hasPointer && wintype is wintype_TextBuffer or wintype_TextGrid;

    /// <inheritdoc/>
    public virtual void WindowOpened(GlkWindowInfo window)
    {
        ArgumentNullException.ThrowIfNull(window);
        types[window.Id] = window.Type;
    }

    /// <inheritdoc/>
    public virtual void WindowClosed(int windowId) => types.Remove(windowId);

    /// <inheritdoc/>
    public virtual void Print(int windowId, string text, uint style, uint link)
    {
        if (style == style_Input && !ShowInputEcho)
            return;
        writer.Write(text);
    }

    /// <summary>A cleared text buffer is, on a stream of text, a blank line.</summary>
    public virtual void Cleared(int windowId)
    {
        if (types.TryGetValue(windowId, out var type) && type == wintype_TextBuffer)
            writer.Write('\n');
    }

    /// <inheritdoc/>
    public void Warning(string message) => Warnings.Add(message);

    /// <summary>Writes the prompt, and reads the name as a line.</summary>
    public virtual string? PromptForFile(uint usage, uint fmode)
    {
        var kind = (usage & fileusage_TypeMask) switch
        {
            fileusage_SavedGame => "Saved game",
            fileusage_Transcript => "Transcript file",
            fileusage_InputRecord => "Command record file",
            _ => "Data file",
        };
        writer.Write(kind + (fmode == filemode_Read ? " to load: " : " to store: "));
        writer.Flush();
        var answer = reader.ReadLine()?.Trim();
        return string.IsNullOrEmpty(answer) ? null : answer;
    }

    /// <inheritdoc/>
    public virtual GlkHostEvent WaitForInput(GlkInputRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        writer.Flush();

        // A line of text can go to one window only, so the first window asking gets it.
        if (request.Lines.Count > 0)
        {
            var line = reader.ReadLine();
            if (line is null)
                return GlkHostEvent.InputEnded;
            return Pointer(line, request) ?? GlkHostEvent.Line(request.Lines[0].WindowId, line);
        }

        // A key is a line too, on a stream of text: its first character, or return for an
        // empty line.
        if (request.Keys.Count > 0)
        {
            var line = reader.ReadLine();
            if (line is null)
                return GlkHostEvent.InputEnded;
            if (Pointer(line, request) is { } pointed)
                return pointed;
            var key = line.Length == 0 ? keycode_Return : (uint)char.ConvertToUtf32(line, 0);
            return GlkHostEvent.Key(request.Keys[0].WindowId, key);
        }

        // Nothing to type into, but a window may be waiting to be touched.
        while (request.MouseWindows.Count > 0 || request.HyperlinkWindows.Count > 0)
        {
            var line = reader.ReadLine();
            if (line is null)
                return GlkHostEvent.InputEnded;
            if (Pointer(line, request) is { } touched)
                return touched;
        }

        // A stream of text has no time of its own: the timer, when it is all there is to
        // wait for, is due at once.
        return request.TimerInterval != 0 ? GlkHostEvent.Timer : GlkHostEvent.InputEnded;
    }

    /// <summary>
    /// A line that clicks a window or selects a hyperlink rather than being typed: a line of
    /// either shape with nothing waiting for it, and every other line, is typed as it stands.
    /// </summary>
    private GlkHostEvent? Pointer(string line, GlkInputRequest request)
    {
        if (!hasPointer || line.Length < 3 || line[0] != '[' || line[^1] != ']')
            return null;

        var inside = line[1..^1];
        if (inside.StartsWith("click ", StringComparison.Ordinal) && request.MouseWindows.Count > 0)
        {
            var at = inside[6..].Split(',');
            if (at.Length == 2
                && uint.TryParse(at[0], NumberStyles.None, CultureInfo.InvariantCulture, out var x)
                && uint.TryParse(at[1], NumberStyles.None, CultureInfo.InvariantCulture, out var y))
            {
                return GlkHostEvent.Mouse(request.MouseWindows[0], x, y);
            }
        }

        if (inside.StartsWith("link ", StringComparison.Ordinal) && request.HyperlinkWindows.Count > 0
            && uint.TryParse(inside[5..], NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value != 0)
        {
            return GlkHostEvent.Hyperlink(request.HyperlinkWindows[0], value);
        }

        return null;
    }
}
