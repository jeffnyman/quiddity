// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using System.Text.Json.Serialization;

namespace Quiddity;

/// <summary>Why <see cref="PlaySession.RunAsync"/> returned.</summary>
public enum PauseReason
{
    /// <summary>The story is waiting for input: see <see cref="SessionPause.Requests"/>.</summary>
    AwaitingInput,

    /// <summary>
    /// The story ran on for <see cref="PlayOptions.InstructionBudget"/> instructions without
    /// asking for input. <see cref="PlaySession.RunAsync"/> lets it run for another budget.
    /// </summary>
    BudgetExceeded,

    /// <summary>The story has ended: its last event is <see cref="StoryEnded"/>.</summary>
    Ended,
}

/// <summary>
/// A moment at which a story stopped running: what it did since the last such moment, and
/// what it is waiting for.
/// </summary>
/// <param name="Reason">Why it stopped.</param>
/// <param name="Events">What it did since the last pause, in order.</param>
/// <param name="Requests">
/// The input the story is waiting for, any one of which answers it; empty unless
/// <paramref name="Reason"/> is <see cref="PauseReason.AwaitingInput"/>.
/// </param>
/// <param name="Timer">
/// The interval of the story's timer, if it has one running: when it has passed,
/// <see cref="PlaySession.SendTimer"/> answers the pause instead.
/// </param>
/// <param name="MainWindow">The story's main window, the first buffer window it opened, if it has one.</param>
public sealed record SessionPause(PauseReason Reason, IReadOnlyList<SessionEvent> Events,
    IReadOnlyList<InputRequest> Requests, TimeSpan? Timer, int? MainWindow)
{
    /// <summary>How the story ended, if it has.</summary>
    [JsonIgnore]
    public StoryEnded? Ending => Events.OfType<StoryEnded>().LastOrDefault();

    /// <summary>
    /// The text printed into the main window since the last pause, as plain text, as an
    /// IDE's transcript shows it: the story's text, with the player's input echoed, and
    /// without styles, images or the other windows.
    /// </summary>
    public string MainWindowText() => MainWindow is { } window ? WindowText(window) : "";

    /// <summary>The text printed into a buffer window since the last pause, as plain text.</summary>
    /// <param name="window">The window's number.</param>
    public string WindowText(int window)
    {
        var text = new StringBuilder();
        foreach (var e in Events)
            if (e is TextPrinted printed && printed.Window == window)
                text.Append(printed.Text);
        return text.ToString();
    }
}

/// <summary>
/// Input a story is waiting for: answered with the <see cref="PlaySession"/> method each
/// kind names, and then <see cref="PlaySession.RunAsync"/>. They serialize as JSON, each
/// with its kind in the property <c>request</c>.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "request")]
[JsonDerivedType(typeof(LineRequest), "line")]
[JsonDerivedType(typeof(KeyRequest), "key")]
[JsonDerivedType(typeof(HyperlinkRequest), "hyperlink")]
[JsonDerivedType(typeof(MouseRequest), "mouse")]
[JsonDerivedType(typeof(FileNameRequest), "fileName")]
public abstract record InputRequest;

/// <summary>A line of text, typed into a window: answered by <see cref="PlaySession.SendLine(string, int?)"/>.</summary>
/// <param name="Window">The window it is typed into.</param>
/// <param name="MaxLength">The most characters the story can take.</param>
/// <param name="InitialText">Text already in the line, which the player continues or edits.</param>
public sealed record LineRequest(int Window, int MaxLength, string InitialText) : InputRequest
{
    /// <summary>
    /// The keys other than Return which may end the line, given to
    /// <see cref="PlaySession.SendLine(string, SpecialKey, int?)"/>: none, unless the story asks.
    /// </summary>
    public IReadOnlyList<SpecialKey> Terminators { get; init; } = [];

    /// <summary>Whether two requests are the same, comparing their <see cref="Terminators"/> key by key.</summary>
    public bool Equals(LineRequest? other) =>
        other is not null && Window == other.Window && MaxLength == other.MaxLength
        && InitialText == other.InitialText && Terminators.SequenceEqual(other.Terminators);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Window);
        hash.Add(MaxLength);
        hash.Add(InitialText);
        foreach (var key in Terminators) hash.Add(key);
        return hash.ToHashCode();
    }
}

/// <summary>A single key, pressed in a window: answered by <see cref="PlaySession.SendKey(int, int?)"/>.</summary>
/// <param name="Window">The window it is pressed in.</param>
public sealed record KeyRequest(int Window) : InputRequest;

/// <summary>A hyperlink, chosen in a window: answered by <see cref="PlaySession.SendHyperlink"/>.</summary>
/// <param name="Window">The window the hyperlink is in.</param>
public sealed record HyperlinkRequest(int Window) : InputRequest;

/// <summary>A click in a grid or graphics window: answered by <see cref="PlaySession.SendClick"/>.</summary>
/// <param name="Window">The window clicked in.</param>
public sealed record MouseRequest(int Window) : InputRequest;

/// <summary>What a story's file is for.</summary>
public enum FileUsage
{
    /// <summary>A saved game.</summary>
    SavedGame,

    /// <summary>A transcript of the story's text.</summary>
    Transcript,

    /// <summary>A record of the commands typed, to play back later.</summary>
    InputRecord,

    /// <summary>A file of the story's own data.</summary>
    Data,
}

/// <summary>
/// The name of a file the story is to read or write, which the player would be asked for:
/// answered by <see cref="PlaySession.SendFileName"/>. The file is in
/// <see cref="PlayOptions.WorkingDirectory"/>.
/// </summary>
/// <param name="Usage">What the file is for.</param>
/// <param name="ForWriting">Whether the story is to write it, rather than read it.</param>
/// <param name="DefaultName">The name to suggest.</param>
public sealed record FileNameRequest(FileUsage Usage, bool ForWriting, string DefaultName) : InputRequest;

/// <summary>Keys which are not characters.</summary>
public enum SpecialKey
{
    /// <summary>Return, or Enter.</summary>
    Return,

    /// <summary>Delete, or Backspace.</summary>
    Delete,

    /// <summary>Escape.</summary>
    Escape,

    /// <summary>Tab.</summary>
    Tab,

    /// <summary>The up arrow.</summary>
    Up,

    /// <summary>The down arrow.</summary>
    Down,

    /// <summary>The left arrow.</summary>
    Left,

    /// <summary>The right arrow.</summary>
    Right,

    /// <summary>Page Up.</summary>
    PageUp,

    /// <summary>Page Down.</summary>
    PageDown,

    /// <summary>Home.</summary>
    Home,

    /// <summary>End.</summary>
    End,

    /// <summary>Function key 1.</summary>
    F1,

    /// <summary>Function key 2.</summary>
    F2,

    /// <summary>Function key 3.</summary>
    F3,

    /// <summary>Function key 4.</summary>
    F4,

    /// <summary>Function key 5.</summary>
    F5,

    /// <summary>Function key 6.</summary>
    F6,

    /// <summary>Function key 7.</summary>
    F7,

    /// <summary>Function key 8.</summary>
    F8,

    /// <summary>Function key 9.</summary>
    F9,

    /// <summary>Function key 10.</summary>
    F10,

    /// <summary>Function key 11.</summary>
    F11,

    /// <summary>Function key 12.</summary>
    F12,
}

/// <summary>A command played by <see cref="PlaySession.PlayCommandsAsync"/>, and what the story did in answer.</summary>
/// <param name="Command">The command, or null for the story's opening, before any command.</param>
/// <param name="Pause">Where the story stopped after it.</param>
public sealed record SessionTurn(string? Command, SessionPause Pause);
