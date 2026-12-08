// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Quiddity.LanguageServer;

/// <summary>Playing stories, with Quiddity's interpreter, Ephemeris, and testing them.</summary>
internal sealed partial class Server
{
    /// <summary>The time a story under test is told it is: 2025-01-01, as in the tests of Quiddity itself.</summary>
    private const long TestTime = 1735689600;

    /// <summary>The answer of <c>continue</c>: none, so that an interrupted story runs on.</summary>
    private static readonly Action<PlaySession> RunOn = static _ => { };

    private readonly Dictionary<int, Play> plays = [];
    private int lastPlay;

    /// <summary>A story being played: its session, and the turn being played, one at a time.</summary>
    private sealed class Play(PlaySession session) : IDisposable
    {
        public PlaySession Session { get; } = session;
        public SemaphoreSlim Turn { get; } = new(1, 1);

        public void Dispose()
        {
            Session.Dispose();
            Turn.Dispose();
        }
    }

    /// <summary>
    /// <c>quiddity/play/open</c>: starts playing a story file, a Glulx or Z-machine story or
    /// either in a Blorb. Its params are <c>storyFile</c>, and optionally <c>seed</c> for
    /// its random numbers, <c>width</c> and <c>height</c>, the screen in characters, and
    /// <c>cellWidth</c> and <c>cellHeight</c>, the size of a character in pixels, which a
    /// Glulx story's graphics windows and pictures are measured in. A story built in a
    /// project but not released is played with the pictures and sounds its manifest lists
    /// (see <see cref="PlaySession.OpenFile"/>). The
    /// story is run until it waits for input, and the result gives the <c>session</c>, the
    /// <c>format</c>, <c>glulx</c> or <c>zmachine</c>, and the <c>pause</c>: what the story
    /// did, and the input it waits for (see <see cref="SessionPause"/>, as JSON).
    /// <para>
    /// Given <c>fixed</c>, the story's clock and random numbers are fixed, as for testing, so
    /// that it plays the same way every time, as a Skein needs. Given <c>commands</c>, it
    /// plays them first, as a Skein replays a thread, and the result also gives the
    /// <c>turns</c>, the <c>command</c> and <c>transcript</c> of each, the opening first, with
    /// no command; the pause then holds what the story did in all of them.
    /// </para>
    /// </summary>
    private void OpenPlay(JsonNode? id, JsonObject? parameters)
    {
        var storyFile = (string?)parameters?["storyFile"] ?? throw new InvalidDataException("No storyFile.");
        var path = Path.GetFullPath(storyFile);
        var isFixed = (bool?)parameters?["fixed"] ?? false;
        var commands = (parameters?["commands"] as JsonArray)?.Select(c => (string?)c ?? "").ToList();
        var options = new PlayOptions
        {
            FixedTime = isFixed ? TestTime : null,
            RandomSeed = (int?)parameters?["seed"] ?? (isFixed ? 1 : null),
            Width = (int?)parameters?["width"] ?? 80,
            Height = (int?)parameters?["height"] ?? 24,
            CellWidth = (int?)parameters?["cellWidth"] ?? 1,
            CellHeight = (int?)parameters?["cellHeight"] ?? 1,
            WorkingDirectory = Path.GetDirectoryName(path),
        };
        var session = PlaySession.OpenFile(path, options);
        var play = new Play(session);
        int number;
        lock (gate)
        {
            if (shutDown)
            {
                play.Dispose();
                connection.RespondWithError(id, InvalidRequest, "The server is shutting down.");
                return;
            }
            number = ++lastPlay;
            plays[number] = play;
        }
        Log(4, $"Playing {path} as session {number}");
        RunTurn(id, play, async (s, token) =>
        {
            JsonObject result;
            if (commands is null)
            {
                result = new JsonObject { ["pause"] = PauseJson(await s.RunAsync(token).ConfigureAwait(false)) };
            }
            else
            {
                var turns = await s.PlayCommandsAsync(commands, token).ConfigureAwait(false);
                var last = turns[^1].Pause;
                var all = last with { Events = [.. turns.SelectMany(t => t.Pause.Events)] };
                result = new JsonObject { ["pause"] = PauseJson(all), ["turns"] = TurnsJson(turns) };
            }
            result["session"] = number;
            result["format"] = session.Format == StoryFormat.ZMachine ? "zmachine" : "glulx";
            return result;
        });
    }

    /// <summary>
    /// <c>quiddity/play/send</c>: answers what a story being played waits for, and runs it
    /// until it waits again. Its params are <c>session</c> and <c>input</c>: one of
    /// <c>{"kind": "line", "text", "window"?}</c>, <c>{"kind": "key", "key", "window"?}</c>
    /// (a character, or a special key such as <c>return</c> or <c>up</c>),
    /// <c>{"kind": "hyperlink", "window", "link"}</c>, <c>{"kind": "click", "window", "x",
    /// "y"}</c> (a column and row in a grid window, pixels in a graphics window),
    /// <c>{"kind": "timer"}</c>, <c>{"kind": "fileName", "name"}</c> (null for none),
    /// <c>{"kind": "soundEnded", "channel"}</c> and <c>{"kind": "volumeChanged", "channel"}</c>
    /// (a sound played to its end, or a change of volume over a time made, as the story asked
    /// to be told),
    /// <c>{"kind": "resize", "width", "height"}</c> (the screen's new size in characters,
    /// after which the story waits for the same input again) or <c>{"kind": "continue"}</c>,
    /// to let a story interrupted run on. The result gives the <c>pause</c>.
    /// </summary>
    private void SendToPlay(JsonNode? id, JsonObject? parameters)
    {
        var play = PlayNamed(parameters);
        var input = parameters?["input"] as JsonObject ?? throw new InvalidDataException("No input.");
        var window = (int?)input["window"];
        Action<PlaySession> answer = (string?)input["kind"] switch
        {
            "line" => s => s.SendLine((string?)input["text"] ?? "", window),
            "key" => (string?)input["key"] is { Length: > 0 } key
                ? Enum.TryParse<SpecialKey>(key, true, out var special) && key.Length > 1
                    ? s => s.SendKey(special, window)
                    : s => s.SendKey(char.ConvertToUtf32(key, 0), window)
                : throw new InvalidDataException("No key."),
            "hyperlink" => s => s.SendHyperlink(window ?? throw new InvalidDataException("No window."),
                (int?)input["link"] ?? throw new InvalidDataException("No link.")),
            "click" => s => s.SendClick(window ?? throw new InvalidDataException("No window."),
                (int?)input["x"] ?? throw new InvalidDataException("No x."),
                (int?)input["y"] ?? throw new InvalidDataException("No y.")),
            "resize" => s => s.Resize((int?)input["width"] ?? throw new InvalidDataException("No width."),
                (int?)input["height"] ?? throw new InvalidDataException("No height.")),
            "timer" => s => s.SendTimer(),
            "soundEnded" => s => s.SendSoundEnded((int?)input["channel"] ?? throw new InvalidDataException("No channel.")),
            "volumeChanged" => s => s.SendVolumeChanged((int?)input["channel"] ?? throw new InvalidDataException("No channel.")),
            "fileName" => s => s.SendFileName((string?)input["name"]),
            "continue" => RunOn,
            var kind => throw new InvalidDataException($"No such input: {kind}."),
        };
        RunTurn(id, play, async (s, token) =>
        {
            answer(s);
            return new JsonObject { ["pause"] = PauseJson(await s.RunAsync(token).ConfigureAwait(false)) };
        });
    }

    /// <summary>
    /// <c>quiddity/play/resource</c>: a picture or sound of a story being played, as its
    /// events name them. Its params are <c>session</c>, <c>kind</c> (<c>picture</c> or
    /// <c>sound</c>) and <c>number</c>. The result gives the <c>mediaType</c>, such as
    /// <c>image/png</c>, the Blorb <c>chunkType</c>, and the file's <c>data</c> in base64;
    /// or is null if the story has no such resource.
    /// </summary>
    private void PlayResource(JsonNode? id, JsonObject? parameters)
    {
        var play = PlayNamed(parameters);
        var kind = (string?)parameters?["kind"] switch
        {
            "picture" => ResourceKind.Picture,
            "sound" => ResourceKind.Sound,
            var other => throw new InvalidDataException($"No such kind of resource: {other}."),
        };
        var number = (int?)parameters?["number"] ?? throw new InvalidDataException("No number.");
        var resource = play.Session.GetResource(kind, number);
        connection.Respond(id, resource is null ? null : new JsonObject
        {
            ["mediaType"] = resource.MediaType,
            ["chunkType"] = resource.ChunkType,
            ["data"] = Convert.ToBase64String(resource.Data.Span),
        });
    }

    /// <summary><c>quiddity/play/close</c>: stops playing a story. Its param is <c>session</c>.</summary>
    private void ClosePlay(JsonNode? id, JsonObject? parameters)
    {
        var number = (int?)parameters?["session"] ?? throw new InvalidDataException("No session.");
        Play? play;
        lock (gate)
            if (plays.Remove(number, out play))
                Log(4, $"Stopped playing session {number}");
        play?.Dispose();
        connection.Respond(id, null);
    }

    private Play PlayNamed(JsonObject? parameters)
    {
        var number = (int?)parameters?["session"] ?? throw new InvalidDataException("No session.");
        lock (gate)
            return plays.TryGetValue(number, out var play) ? play : throw new InvalidDataException($"No session {number}.");
    }

    /// <summary>
    /// Plays a turn of a story, one at a time, answering the request with what it gives. A
    /// turn can be cancelled, which interrupts the story where it is; <c>continue</c> runs it on.
    /// </summary>
    private void RunTurn(JsonNode? id, Play play, Func<PlaySession, CancellationToken, Task<JsonObject>> turn)
    {
        var cancellation = Pending(id);
        _ = Task.Run(async () =>
        {
            await play.Turn.WaitAsync().ConfigureAwait(false);
            try
            {
                connection.Respond(id, await turn(play.Session, cancellation.Token).ConfigureAwait(false));
            }
            catch (OperationCanceledException)
            {
                connection.RespondWithError(id, RequestCancelled, "The story was interrupted.");
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                connection.RespondWithError(id, InternalError, e.Message);
            }
            finally
            {
                play.Turn.Release();
                Finished(id);
                cancellation.Dispose();
            }
        });
    }

    /// <summary>A pause as JSON, with its timer's interval in milliseconds.</summary>
    internal static JsonNode PauseJson(SessionPause pause)
    {
        var json = JsonSerializer.SerializeToNode(pause, PlayJson.Default.SessionPause)!.AsObject();
        json.Remove("timer");
        json["timerMilliseconds"] = pause.Timer is { } timer ? (long)timer.TotalMilliseconds : null;
        return json;
    }

    /// <summary>The turns a story played, as <c>command</c> (null for the opening) and <c>transcript</c>.</summary>
    private static JsonArray TurnsJson(IReadOnlyList<SessionTurn> turns)
    {
        var json = new JsonArray();
        foreach (var turn in turns)
            json.Add((JsonNode)new JsonObject
            {
                ["command"] = turn.Command,
                ["transcript"] = turn.Pause.MainWindowText(),
                ["ended"] = turn.Pause.Reason == PauseReason.Ended,
            });
        return json;
    }

    /// <summary>
    /// <c>quiddity/replay</c>: plays a thread of commands from a story's start, with its clock
    /// and random numbers fixed, as a Skein replays a thread, in a session of its own. Its
    /// params are <c>storyFile</c> and <c>commands</c>; the result gives the <c>turns</c>, as
    /// <c>quiddity/play/open</c> does. It can be cancelled.
    /// </summary>
    private void StartReplay(JsonNode? id, JsonObject? parameters)
    {
        var storyFile = Path.GetFullPath((string?)parameters?["storyFile"] ?? throw new InvalidDataException("No storyFile."));
        var commands = (parameters?["commands"] as JsonArray ?? throw new InvalidDataException("No commands."))
            .Select(c => (string?)c ?? "").ToList();
        var cancellation = Pending(id);
        _ = Task.Run(async () =>
        {
            try
            {
                var turns = await PlaySession.ReplayAsync(await File.ReadAllBytesAsync(storyFile, cancellation.Token).ConfigureAwait(false),
                    commands, new PlayOptions { FixedTime = TestTime, RandomSeed = 1, WorkingDirectory = Path.GetDirectoryName(storyFile) },
                    cancellation.Token).ConfigureAwait(false);
                connection.Respond(id, new JsonObject { ["turns"] = TurnsJson(turns) });
            }
            catch (OperationCanceledException)
            {
                connection.RespondWithError(id, RequestCancelled, "The replay was cancelled.");
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                connection.RespondWithError(id, InternalError, e.Message);
            }
            finally
            {
                Finished(id);
                cancellation.Dispose();
            }
        });
    }

    private void ClosePlays()
    {
        List<Play> all;
        lock (gate)
        {
            all = [.. plays.Values];
            plays.Clear();
        }
        foreach (var play in all) play.Dispose();
    }

    /// <summary>
    /// <c>quiddity/test</c>: runs a project's tests, its "Test ... with" scripts, as the
    /// Inform apps' "test" command does: builds the project, with predictable random numbers,
    /// and plays each script from the story's start, with the clock and random numbers fixed.
    /// Its params are <c>uri</c>, the project or a file of it, and <c>tests</c>, the names of
    /// the scripts. The result says whether the build <c>succeeded</c>, with its
    /// <c>problems</c> and <c>output</c>, and gives each test's <c>name</c> and
    /// <c>transcript</c>: what the story printed in reply to <c>test NAME</c>.
    /// </summary>
    private void StartTests(JsonNode? id, JsonObject? parameters)
    {
        var names = (parameters?["tests"] as JsonArray ?? throw new InvalidDataException("No tests."))
            .Select(n => (string?)n ?? throw new InvalidDataException("A test with no name.")).ToList();
        if (ProjectNamed(id, parameters) is not { } project) return;
        var target = new Target(project, project, null);
        var cancellation = Pending(id);
        Schedule(target, TimeSpan.Zero, token =>
        {
            try
            {
                token.ThrowIfCancellationRequested();
                var (built, storyFile, _) = BuildProject(target, false, true, token);
                var response = new JsonObject
                {
                    ["succeeded"] = built.Succeeded && storyFile is not null,
                    ["problems"] = built.Problems.Count,
                    ["output"] = built.Output,
                    ["storyFile"] = storyFile,
                };
                var results = new JsonArray();
                if (storyFile is not null)
                {
                    var story = File.ReadAllBytes(storyFile);
                    foreach (var name in names)
                    {
                        var turns = PlaySession.ReplayAsync(story, ["test " + name],
                            new PlayOptions { FixedTime = TestTime, RandomSeed = 1, WorkingDirectory = Path.GetDirectoryName(storyFile) },
                            token).GetAwaiter().GetResult();
                        results.Add((JsonNode)new JsonObject
                        {
                            ["name"] = name,
                            ["transcript"] = turns.Count > 1 ? turns[1].Pause.MainWindowText() : "",
                            ["ended"] = turns[^1].Pause.Reason == PauseReason.Ended,
                        });
                    }
                }
                response["tests"] = results;
                connection.Respond(id, response);
            }
            catch (OperationCanceledException)
            {
                connection.RespondWithError(id, RequestCancelled, "The tests were cancelled.");
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                connection.RespondWithError(id, InternalError, e.Message);
            }
            finally
            {
                Finished(id);
            }
        }, cancellation);
    }
}

/// <summary>The JSON of what a story being played did, for an editor to show: properties in camel case, kinds and enumerations by their names in C# (<c>AwaitingInput</c>).</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(SessionPause))]
internal sealed partial class PlayJson : JsonSerializerContext;
