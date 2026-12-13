// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Avalonia.Controls;
using Avalonia.Threading;

namespace Quiddity.Cosm;

/// <summary>
/// Plays a story in a browser view, as the VS Code extension's player does, but with the
/// story run here, in a <see cref="PlaySession"/>, rather than by the language server. The
/// view shows the extension's own play pane (see Play/play.html), which draws what the story
/// did from each pause, plays its sounds, and sends back what the player types; this class
/// answers it in the same messages the extension would.
/// <para>
/// As the extension plays a project, the story is played with its clock and random numbers
/// fixed, so that it plays the same way every time, and what is played is recorded, as a
/// Skein records it.
/// </para>
/// </summary>
public sealed class Player : IDisposable
{
    /// <summary>The time a story is told it is when its clock is fixed, as for testing: 2025-01-01 00:00 UTC.</summary>
    public const long FixedTime = 1735689600;

    /// <summary>Options which play a story the same way every time, with its clock and random numbers fixed, as a Skein needs.</summary>
    /// <param name="storyFile">The story file: saved games and transcripts go beside it.</param>
    public static PlayOptions FixedOptions(string storyFile) => new()
    {
        FixedTime = FixedTime,
        RandomSeed = 1,
        WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(storyFile)),
    };

    private readonly NativeWebView view;
    private readonly PageServer server;
    private readonly Func<FileNameRequest, Task<string?>> askForName;
    private PlaySession? session;
    private CancellationTokenSource? turn;
    private TaskCompletionSource<JsonElement?> ready = NewReady();
    private JsonElement? size;
    private bool resizeWhenIdle;
    /// <summary>Whether the story waits for input, as its last pause said: only then can it be answered or resized.</summary>
    private bool awaiting;
    private bool disposed;
    private IPlayRecorder? recorder;
    /// <summary>Whether the story has had its first turn, its opening, which is recorded as such.</summary>
    private bool started;

    /// <param name="view">The view to play in.</param>
    /// <param name="server">The server of the IDE's pages, on which the play pane is mounted as <c>play</c>.</param>
    /// <param name="askForName">Asks the player for the name of a file the story is to read or write, or null for none.</param>
    public Player(NativeWebView view, PageServer server, Func<FileNameRequest, Task<string?>> askForName)
    {
        this.view = view;
        this.server = server;
        this.askForName = askForName;
    }

    /// <summary>Raised on the UI thread when a turn starts or ends: <see cref="IsRunning"/> changes.</summary>
    public event Action? RunningChanged;

    /// <summary>Whether the story is running a turn, which <see cref="Interrupt"/> can stop.</summary>
    public bool IsRunning => turn is not null;

    /// <summary>Whether a story is being played, or has been and has ended.</summary>
    public bool HasStory => session is not null;

    /// <summary>
    /// Plays a story file from its start, ending any story played before: a Glulx or
    /// Z-machine story, or either in a Blorb, with the pictures and sounds of a project's
    /// manifest if it was built but not released (see <see cref="PlaySession.OpenFile"/>).
    /// </summary>
    /// <param name="storyFile">The story file.</param>
    /// <param name="fontSize">The size of the story's text, in pixels.</param>
    /// <param name="dark">Whether to show it in dark colors.</param>
    /// <param name="commands">Commands to play first, as a Skein replays a thread, before play goes on; or none.</param>
    /// <param name="recorder">Told what is played, if anything is to be.</param>
    public async Task StartAsync(string storyFile, double fontSize, bool dark, IReadOnlyList<string>? commands = null,
        IPlayRecorder? recorder = null)
    {
        Close();
        this.recorder = recorder;
        // A fresh page for each story, in the colors and size of the moment
        ready = NewReady();
        var query = string.Create(CultureInfo.InvariantCulture,
            $"play.html?theme={(dark ? "dark" : "light")}&fontSize={fontSize:0.#}");
        view.Navigate(server.Address("play", query));
        size = await ready.Task;
        if (disposed) return;
        var options = FixedOptions(storyFile) with
        {
            Width = Number(size, "width") ?? 80,
            Height = Number(size, "height") ?? 24,
            CellWidth = Number(size, "cellWidth") ?? 1,
            CellHeight = Number(size, "cellHeight") ?? 1,
        };
        Post(new JsonObject { ["type"] = "start" });
        try
        {
            session = await Task.Run(() => PlaySession.OpenFile(storyFile, options));
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException or NotSupportedException)
        {
            Post(new JsonObject { ["type"] = "failed", ["message"] = "The story could not be played: " + e.Message });
            return;
        }
        if (commands is { Count: > 0 })
        {
            await TurnAsync(null, commands);
        }
        else
        {
            await TurnAsync(null);
        }
    }

    /// <summary>Stops a story which runs on without asking for input.</summary>
    public void Interrupt() => turn?.Cancel();

    /// <summary>A message from the play pane, through the page's stand-in for VS Code's messaging.</summary>
    public void Receive(JsonElement message)
    {
        switch (Text(message, "type"))
        {
            case "ready":
                ready.TrySetResult(message.TryGetProperty("size", out var s) ? s.Clone() : null);
                break;
            case "size":
                size = message.TryGetProperty("size", out var newSize) ? newSize.Clone() : null;
                _ = ResizeAsync();
                break;
            case "input" when message.TryGetProperty("input", out var input):
                _ = SendAsync(input.Clone());
                break;
            case "resource":
                GiveResource(Text(message, "kind"), Number(message, "number") ?? 0);
                break;
        }
    }

    private async Task SendAsync(JsonElement input)
    {
        if (session is null || turn is not null) return;
        // A story stopped mid-turn waits for nothing: it can only be let run on
        var kind = Text(input, "kind");
        if (!awaiting && kind != "continue") return;
        int? window = Number(input, "window");
        Action<PlaySession>? answer;
        try
        {
            answer = kind switch
            {
                "line" => s => s.SendLine(Text(input, "text") ?? "", window),
                "key" => Text(input, "key") is { Length: > 0 } key
                    ? key.Length > 1 && Enum.TryParse<SpecialKey>(key, true, out var special)
                        ? s => s.SendKey(special, window)
                        : s => s.SendKey(char.ConvertToUtf32(key, 0), window)
                    : throw new InvalidDataException("No key."),
                "hyperlink" => s => s.SendHyperlink(window ?? 0, Number(input, "link") ?? 0),
                "click" => s => s.SendClick(window ?? 0, Number(input, "x") ?? 0, Number(input, "y") ?? 0),
                "resize" => s => s.Resize(Number(input, "width") ?? 80, Number(input, "height") ?? 24),
                "timer" => s => s.SendTimer(),
                "soundEnded" => s => s.SendSoundEnded(Number(input, "channel") ?? 0),
                "volumeChanged" => s => s.SendVolumeChanged(Number(input, "channel") ?? 0),
                "fileName" => s => s.SendFileName(Text(input, "name")),
                "continue" => null,
                _ => throw new InvalidDataException("No such input."),
            };
        }
        catch (InvalidDataException)
        {
            return;
        }
        await TurnAsync(answer, line: kind == "line" ? Text(input, "text") ?? "" : null);
    }

    /// <summary>
    /// Answers the story, if there is an answer, and runs it until it waits again, showing
    /// what it did; then asks the player for a file's name, if that is what it waits for.
    /// What is played is recorded: the opening, a line typed, or a thread of commands played
    /// from the start, given instead of an answer.
    /// </summary>
    private async Task TurnAsync(Action<PlaySession>? answer, IReadOnlyList<string>? thread = null, string? line = null)
    {
        var opening = answer is null && thread is null && session is not null && !started;
        started = true;
        var playing = session;
        if (playing is null) return;
        var running = new CancellationTokenSource();
        turn = running;
        awaiting = false;
        RunningChanged?.Invoke();
        SessionPause? pause = null;
        try
        {
            var token = running.Token;
            if (thread is not null)
            {
                var turns = await Task.Run(() => playing.PlayCommandsAsync(thread, token), CancellationToken.None);
                // What the story did in all of them, shown at once
                pause = turns[^1].Pause with { Events = [.. turns.SelectMany(t => t.Pause.Events)] };
                if (session == playing) recorder?.Started(turns);
            }
            else
            {
                pause = await Task.Run(() =>
                {
                    answer?.Invoke(playing);
                    return playing.RunAsync(token);
                }, CancellationToken.None);
                if (session == playing && opening) recorder?.Started([new SessionTurn(null, pause)]);
                else if (session == playing && line is not null) recorder?.Played(line, pause.MainWindowText());
            }
        }
        catch (Exception e) when (e is OperationCanceledException || running.IsCancellationRequested)
        {
            if (!disposed && session == playing) Post(new JsonObject { ["type"] = "interrupted" });
        }
        catch (Exception e) when (e is InvalidOperationException or ObjectDisposedException)
        {
            if (!disposed && session == playing)
                Post(new JsonObject { ["type"] = "failed", ["message"] = "The story could not be played: " + e.Message });
        }
        finally
        {
            running.Dispose();
            if (turn == running) turn = null;
            RunningChanged?.Invoke();
        }
        if (pause is null || disposed || session != playing) return;
        awaiting = pause.Reason == PauseReason.AwaitingInput;
        Post(new JsonObject { ["type"] = "pause", ["pause"] = PauseJson(pause) });
        if (pause.Requests.OfType<FileNameRequest>().FirstOrDefault() is { } request)
        {
            var name = await askForName(request);
            if (session == playing) await TurnAsync(s => s.SendFileName(name));
        }
        else if (resizeWhenIdle)
        {
            await ResizeAsync();
        }
    }

    /// <summary>Tells the story the pane's new size, if it waits for input; if it is running, once its turn is over.</summary>
    private async Task ResizeAsync()
    {
        if (session is null || size is null || session.HasEnded) return;
        if (!awaiting && turn is null) return;
        if (turn is not null)
        {
            resizeWhenIdle = true;
            return;
        }
        resizeWhenIdle = false;
        int width = Number(size, "width") ?? 80, height = Number(size, "height") ?? 24;
        await TurnAsync(s => s.Resize(width, height));
    }

    /// <summary>Gives the pane a picture or sound it asks for, or null if the story has none such.</summary>
    private void GiveResource(string? kind, int number)
    {
        var resource = session is null ? null : kind switch
        {
            "picture" => session.GetResource(ResourceKind.Picture, number),
            "sound" => session.GetResource(ResourceKind.Sound, number),
            _ => null,
        };
        Post(new JsonObject
        {
            ["type"] = "resource",
            ["kind"] = kind,
            ["number"] = number,
            ["resource"] = resource is null ? null : new JsonObject
            {
                ["mediaType"] = resource.MediaType,
                ["chunkType"] = resource.ChunkType,
                ["data"] = Convert.ToBase64String(resource.Data.Span),
            },
        });
    }

    /// <summary>Sends the play pane a message, as VS Code would post it to the pane's window.</summary>
    private void Post(JsonObject message)
    {
        var script = "window.postMessage(" + message.ToJsonString() + ", \"*\");";
        Dispatcher.UIThread.Post(async () =>
        {
            try
            {
                await view.InvokeScript(script);
            }
            catch (Exception e) when (e is InvalidOperationException or NotSupportedException)
            {
                // The page has gone, as when another story replaced it
            }
        });
    }

    /// <summary>A pause as the language server gives it to the extension's player.</summary>
    internal static JsonNode PauseJson(SessionPause pause)
    {
        var json = JsonSerializer.SerializeToNode(pause, PlayJson.Default.SessionPause)!.AsObject();
        json.Remove("timer");
        json["timerMilliseconds"] = pause.Timer is { } timer ? (long)timer.TotalMilliseconds : null;
        return json;
    }

    private static TaskCompletionSource<JsonElement?> NewReady() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    private static string? Text(JsonElement? element, string name) =>
        element is { ValueKind: JsonValueKind.Object } e && e.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static int? Number(JsonElement? element, string name) =>
        element is { ValueKind: JsonValueKind.Object } e && e.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number)
            ? (int)Math.Round(number)
            : null;

    private void Close()
    {
        awaiting = false;
        started = false;
        turn?.Cancel();
        session?.Dispose();
        session = null;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        ready.TrySetResult(null);
        Close();
    }
}

/// <summary>Told what a <see cref="Player"/> plays, as a Skein records it.</summary>
public interface IPlayRecorder
{
    /// <summary>The story was started from its beginning: the turns played, its opening first, with no command.</summary>
    void Started(IReadOnlyList<SessionTurn> turns);

    /// <summary>A command was typed, and the story printed this in its main window in reply, the command first.</summary>
    void Played(string command, string printed);
}

/// <summary>The JSON of what a story being played did, exactly as the language server writes it for the play pane.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(SessionPause))]
internal sealed partial class PlayJson : JsonSerializerContext;
