// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Avalonia.Controls;
using Avalonia.Threading;

namespace Quiddity.Cosm;

/// <summary>
/// Shows a project's Skein, as the VS Code extension's Skein panel does (and the Inform apps
/// before it): a tree of everything played, which grows as the project is played, with the
/// node being played marked. A node can be played to, blessed, labeled, edited, moved,
/// locked or deleted, and every thread played again at once, showing which nodes no longer
/// say what was expected. The view shows the extension's own Skein pane (see
/// Skein/skein.html), which draws the tree and sends back what is done with it; this class
/// answers it in the same messages the extension would, keeping the Skein in the project's
/// Skein.skein with <see cref="Skein"/>, the model the extension's own mirrors.
/// </summary>
public sealed class SkeinPane : IPlayRecorder, IDisposable
{
    private readonly NativeWebView view;
    private readonly PageServer server;
    private readonly Window owner;
    private readonly Func<IReadOnlyList<string>, Task> playThread;
    private readonly Func<Task<string?>> buildStory;
    private readonly Action<string> say;
    private string? projectFolder;
    private Skein skein = Skein.Empty();
    private SkeinNode current;
    private string? shownAs;
    private CancellationTokenSource? playingAll;

    /// <param name="view">The view to show the Skein in.</param>
    /// <param name="server">The server of the IDE's pages, on which the Skein pane is mounted as <c>skein</c>.</param>
    /// <param name="owner">The window its dialogs belong to.</param>
    /// <param name="playThread">Builds the project and plays its story, first playing these commands, recording the play here.</param>
    /// <param name="buildStory">Builds the project, for its story file: null if it did not build.</param>
    /// <param name="say">Says how something went, in a line of the IDE's status.</param>
    public SkeinPane(NativeWebView view, PageServer server, Window owner, Func<IReadOnlyList<string>, Task> playThread,
        Func<Task<string?>> buildStory, Action<string> say)
    {
        this.view = view;
        this.server = server;
        this.owner = owner;
        this.playThread = playThread;
        this.buildStory = buildStory;
        this.say = say;
        current = skein.Root;
    }

    /// <summary>Raised on the UI thread when Play All starts or ends: <see cref="IsPlayingAll"/> changes.</summary>
    public event Action? RunningChanged;

    /// <summary>Whether every thread is being played again, which <see cref="CancelPlayAll"/> can stop.</summary>
    public bool IsPlayingAll => playingAll is not null;

    /// <summary>The Skein shown.</summary>
    public Skein Skein => skein;

    /// <summary>The node of the story being played: where play last went on from.</summary>
    public SkeinNode Current => current;

    /// <summary>Raised on the UI thread whenever the Skein changes, or another is shown.</summary>
    public event Action? SkeinChanged;

    /// <summary>Raised when a node is to be shown in the Transcript, as its context menu asks.</summary>
    public event Action<SkeinNode>? ShowInTranscript;

    /// <summary>Saves the Skein, changed elsewhere (as the Transcript blesses its nodes), and shows it again.</summary>
    public void Save() => Changed();

    /// <summary>Plays a node's thread from the start, then plays on from it.</summary>
    public Task PlayToAsync(SkeinNode node) => playThread(node.Thread);

    /// <summary>Shows the Skein of a project: read from its Skein.skein, or empty if it has none.</summary>
    public void Load(string folder)
    {
        CancelPlayAll();
        projectFolder = folder;
        skein = Skein.Load(folder);
        current = skein.Root;
        Show();
        SkeinChanged?.Invoke();
    }

    /// <summary>Shows the pane in the view, in the colors and size given, if it does not already show it so.</summary>
    public void Open(double fontSize, bool dark)
    {
        var query = string.Create(CultureInfo.InvariantCulture,
            $"skein.html?theme={(dark ? "dark" : "light")}&fontSize={fontSize:0.#}");
        if (query == shownAs) return;
        shownAs = query;
        view.Navigate(server.Address("skein", query));
    }

    /// <summary>A message from the Skein pane, through the page's stand-in for VS Code's messaging.</summary>
    public void Receive(JsonElement message)
    {
        switch (Text(message, "type"))
        {
            case "ready":
                Show();
                break;
            case "action":
                _ = ActAsync(Text(message, "action") ?? "", Text(message, "id") ?? "");
                break;
            case "drop":
                Drop(Text(message, "id") ?? "", Text(message, "target") ?? "",
                    message.TryGetProperty("copy", out var copy) && copy.ValueKind == JsonValueKind.True);
                break;
            case "differences":
                _ = ShowDifferencesAsync(Text(message, "id") ?? "");
                break;
        }
    }

    // Recording play

    /// <summary>Records turns played from the start: the opening, then each command.</summary>
    public void Started(IReadOnlyList<SessionTurn> turns)
    {
        var node = skein.Root;
        foreach (var turn in turns)
        {
            if (turn.Command is not null) node = skein.Child(node, turn.Command);
            node = skein.Played(node, SkeinText.ReplyTo(turn.Command, turn.Pause.MainWindowText()));
        }
        current = node;
        Changed();
    }

    /// <summary>Records a command typed, and what the story printed in its main window in reply, the command first.</summary>
    public void Played(string command, string printed)
    {
        var node = skein.Child(current, command);
        current = skein.Played(node, SkeinText.ReplyTo(command, printed));
        Changed();
    }

    /// <summary>Saves the Skein and shows it again.</summary>
    private void Changed()
    {
        if (projectFolder is not null)
        {
            try
            {
                skein.Save(projectFolder);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                say("The Skein could not be saved: " + e.Message);
            }
        }
        Show();
        SkeinChanged?.Invoke();
    }

    private void Show()
    {
        if (projectFolder is null) return;
        Post(new JsonObject
        {
            ["type"] = "skein",
            ["project"] = projectFolder,
            ["root"] = NodeJson(skein.Root),
            ["current"] = current.Id,
        });
    }

    private JsonObject NodeJson(SkeinNode node)
    {
        var children = new JsonArray();
        foreach (var child in node.Children) children.Add((JsonNode)NodeJson(child));
        return new JsonObject
        {
            ["id"] = node.Id,
            ["command"] = node.Command,
            ["label"] = node.Label,
            ["status"] = node.Status switch
            {
                SkeinNodeStatus.Unplayed => "unplayed",
                SkeinNodeStatus.Unblessed => "unblessed",
                SkeinNodeStatus.Matches => "matches",
                _ => "differs",
            },
            ["result"] = node.Result,
            ["expected"] = node.Expected,
            ["current"] = node == current,
            ["step"] = node.IsStep,
            ["locked"] = Skein.IsLocked(node),
            ["winning"] = node.IsWinning,
            ["children"] = children,
        };
    }

    // Playing every thread again

    /// <summary>
    /// Plays every thread of the Skein again from the start, with what is now built, updating
    /// what each node said, and says how many nodes say what was expected of them.
    /// </summary>
    public async Task PlayAllAsync()
    {
        if (projectFolder is null || playingAll is not null) return;
        var storyFile = await buildStory();
        if (storyFile is null) return;
        var cancellation = new CancellationTokenSource();
        playingAll = cancellation;
        RunningChanged?.Invoke();
        var folder = projectFolder;
        var playing = skein;
        var done = false;
        try
        {
            var story = await File.ReadAllBytesAsync(storyFile, cancellation.Token);
            var options = Player.FixedOptions(storyFile);
            var ends = playing.Leaves.Where(n => n.Parent is not null).ToList();
            List<IReadOnlyList<string>> threads = ends.Count == 0 ? [[]] : [.. ends.Select(n => n.Thread)];
            for (var i = 0; i < threads.Count; i++)
            {
                if (threads.Count > 1) say($"Playing the Skein: thread {i + 1} of {threads.Count}");
                var commands = threads[i];
                var turns = await Task.Run(() => PlaySession.ReplayAsync(story, commands, options, cancellation.Token),
                    cancellation.Token);
                if (playing != skein) return;
                Started(turns);
            }
            done = true;
        }
        catch (OperationCanceledException)
        {
            say("Playing the Skein was stopped.");
        }
        catch (Exception e) when (e is IOException or InvalidDataException or InvalidOperationException or UnauthorizedAccessException)
        {
            say("The Skein could not be played: " + e.Message);
        }
        finally
        {
            cancellation.Dispose();
            if (playingAll == cancellation) playingAll = null;
            RunningChanged?.Invoke();
        }
        if (!done || folder != projectFolder) return;
        int matches = 0, differs = 0;
        foreach (var node in skein.Nodes())
        {
            if (node.Status == SkeinNodeStatus.Matches) matches++;
            else if (node.Status == SkeinNodeStatus.Differs) differs++;
        }
        say(differs == 0
            ? $"Every thread was played: {matches} blessed nodes say what is expected."
            : $"Every thread was played: {differs} of {matches + differs} blessed nodes now say something else.");
    }

    /// <summary>Stops playing every thread again.</summary>
    public void CancelPlayAll() => playingAll?.Cancel();

    // What is done with a node

    private async Task ActAsync(string action, string id)
    {
        var node = skein.Find(id);
        // A step of a test is deleted with its test, as it was played by it
        if (node is not null && action is "delete" or "deleteNode") node = node.CommandNode;
        if (action == "playAll")
        {
            await PlayAllAsync();
            return;
        }
        if (action == "trim")
        {
            await TrimAsync();
            return;
        }
        if (node is null) return;
        switch (action)
        {
            case "play":
                await playThread(node.Thread);
                break;
            case "transcript":
                ShowInTranscript?.Invoke(node);
                break;
            case "bless":
                node.Expected = node.Result;
                Changed();
                break;
            case "blessThread":
                for (var n = node; n is not null; n = n.Parent) n.Expected = n.Result;
                Changed();
                break;
            case "label":
                {
                    if (node.IsStep) return;
                    var label = await AskWindow.TextAsync(owner, "Label this node of the Skein",
                        $"The label of “{node.Command}” (empty for none)", node.Label, true);
                    if (label is null) return;
                    node.Label = label;
                    Changed();
                    break;
                }
            case "edit":
                {
                    if (node.Parent is null || node.IsStep) return;
                    var command = await AskWindow.TextAsync(owner, "Edit this command of the Skein",
                        $"The command to play instead of “{node.Command}”", node.Command, false);
                    if (command is null || command == node.Command) return;
                    if (IsStepOf(current, node)) current = node;
                    skein.Edit(node, command);
                    Changed();
                    break;
                }
            case "insertBefore" or "insertAfter" or "branch":
                {
                    var where = action switch
                    {
                        "insertBefore" => $"before “{node.Command}”",
                        "insertAfter" => $"after “{node.Command}”",
                        _ => $"in a new thread after “{node.Command}”",
                    };
                    var command = await AskWindow.TextAsync(owner, "Add a command to the Skein", "The command to play " + where, "", false);
                    if (command is null) return;
                    var added = action switch
                    {
                        "insertBefore" => skein.InsertBefore(node, command),
                        "insertAfter" => skein.InsertAfter(node, command),
                        _ => skein.Branch(node, command),
                    };
                    if (added is not null) Changed();
                    break;
                }
            case "deleteNode":
                {
                    if (node.Parent is null) return;
                    if (!await AskWindow.ConfirmAsync(owner, "Delete from the Skein",
                            $"Delete “{node.Command}” from the Skein, keeping what follows it?", "Delete"))
                        return;
                    if (current == node || IsStepOf(current, node)) current = node.Parent;
                    skein.RemoveSingle(node);
                    Changed();
                    break;
                }
            case "delete":
                {
                    if (node.Parent is null) return;
                    var count = skein.Nodes(node).Count(n => !n.IsStep);
                    var question = count == 1
                        ? $"Delete “{node.Command}” from the Skein?"
                        : $"Delete “{node.Command}” and the {count - 1} nodes after it from the Skein?";
                    if (!await AskWindow.ConfirmAsync(owner, "Delete from the Skein", question, "Delete")) return;
                    for (var n = current; n is not null; n = n.Parent)
                    {
                        if (n != node) continue;
                        current = node.Parent;
                        break;
                    }
                    skein.Remove(node);
                    Changed();
                    break;
                }
            case "setWinning" or "notWinning":
                // As the Windows app does, each a toggle, though only the one that applies is offered
                if (node.Parent is not null && node.CommandNode.IsWinning == (action == "notWinning"))
                {
                    skein.ToggleWinning(node);
                    Changed();
                }
                break;
            case "lock":
                Skein.Lock(node);
                Changed();
                break;
            case "unlock":
                skein.Unlock(node);
                Changed();
                break;
        }
    }

    private async Task TrimAsync()
    {
        if (!await AskWindow.ConfirmAsync(owner, "Trim the Skein", "Trim the Skein, deleting every node that is not locked?", "Trim",
                "Lock a thread first to keep it. The thread being played is kept too. This cannot be undone."))
            return;
        var deleted = skein.Trim(current);
        Changed();
        say(deleted == 1 ? "Trimmed the Skein: 1 node was deleted." : $"Trimmed the Skein: {deleted} nodes were deleted.");
    }

    /// <summary>Moves a node, or copies it, with what follows it, to follow another, as dragged in the pane.</summary>
    private void Drop(string id, string target, bool copy)
    {
        if (skein.Find(id) is not { } node || skein.Find(target) is not { } to) return;
        var done = copy ? skein.Copy(node, to) : skein.Move(node, to);
        if (done is not null) Changed();
    }

    /// <summary>Whether a node is a step of a test.</summary>
    private static bool IsStepOf(SkeinNode node, SkeinNode test) => node.IsStep && node.CommandNode == test;

    /// <summary>
    /// Marks how a node's latest reply differs from what is expected of it, a word at a time,
    /// as intest shows it, compared as the node's status compares them.
    /// </summary>
    private async Task ShowDifferencesAsync(string id)
    {
        if (skein.Find(id) is not { Result.Length: > 0, Expected.Length: > 0 } node) return;
        var (expected, actual) = SkeinText.Comparable(node.Expected, node.Result);
        var differences = await Task.Run(() => TranscriptMatcher.Differences(expected, actual));
        var pieces = new JsonArray();
        foreach (var d in differences)
            pieces.Add((JsonNode)new JsonObject
            {
                ["kind"] = d.Kind switch
                {
                    DifferenceKind.Removed => "removed",
                    DifferenceKind.Added => "added",
                    _ => "same",
                },
                ["text"] = d.Text,
            });
        Post(new JsonObject { ["type"] = "differences", ["id"] = id, ["pieces"] = pieces });
    }

    /// <summary>Sends the Skein pane a message, as VS Code would post it to the pane's window.</summary>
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
                // The page is not there yet: it asks for the Skein when it is
            }
        });
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    public void Dispose()
    {
        playingAll?.Cancel();
    }
}
