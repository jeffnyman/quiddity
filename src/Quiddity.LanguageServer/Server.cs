// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics;
using System.Reflection;
using System.Text.Json.Nodes;

namespace Quiddity.LanguageServer;

/// <summary>
/// Quiddity's language server: Inform 7 for an editor which speaks the Language Server
/// Protocol. It reports the compiler's problems as diagnostics and a source text's headings
/// as its outline.
/// <para>
/// A story in a project (an <c>.inform</c> folder) is compiled when its source is opened and
/// whenever a file of the project is saved, in the project itself, as the Inform apps compile
/// it, so that its <c>Build</c> folder holds what the last compilation made; a project is
/// compiled once at a time, a newer request cancelling an older. A story by itself (a
/// <c>.ni</c> file in no project) is compiled from its text in the editor, saved or not,
/// shortly after each change, in a temporary project of its own.
/// </para>
/// </summary>
internal sealed class Server
{
    private const int ParseError = -32700;
    private const int InvalidRequest = -32600;
    private const int MethodNotFound = -32601;
    private const int InternalError = -32603;
    private const int ServerNotInitialized = -32002;

    /// <summary>How long a story by itself waits after a change before it is compiled, in case more follow.</summary>
    internal static TimeSpan TypingPause { get; set; } = TimeSpan.FromMilliseconds(600);

    private readonly Connection connection;
    private readonly Lock gate = new();
    private readonly Dictionary<string, Document> documents = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Compilation> compilations = new(Places.PathComparer);
    private readonly Dictionary<string, HashSet<string>> published = new(Places.PathComparer);
    private CompilationOptions options;
    private bool initialized;
    private bool shutDown;

    /// <param name="input">The messages from the editor.</param>
    /// <param name="output">The messages to it.</param>
    /// <param name="options">
    /// How stories are compiled, before the editor's own initialization options are applied: by
    /// default, for Glulx, with the built-in resources installed beside this program.
    /// </param>
    public Server(Stream input, Stream output, CompilationOptions? options = null)
    {
        connection = new Connection(input, output);
        this.options = options ?? new CompilationOptions();
    }

    /// <summary>The server's version, as built.</summary>
    public static string Version =>
        typeof(Server).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion is { } v
            ? v.Split('+')[0] : "0.0.0";

    /// <summary>Serves until the editor says to exit, or the input ends: 0 if it was shut down first, as the protocol asks, and 1 if not.</summary>
    public int Run()
    {
        try
        {
            while (true)
            {
                JsonObject? message;
                try
                {
                    message = connection.Read();
                }
                catch (Exception e) when (e is System.Text.Json.JsonException)
                {
                    connection.RespondWithError(null, ParseError, e.Message);
                    continue;
                }
                if (message is null) return shutDown ? 0 : 1;
                var method = (string?)message["method"];
                if (method == "exit") return shutDown ? 0 : 1;
                Handle(message, method);
            }
        }
        finally
        {
            lock (gate)
                foreach (var c in compilations.Values) c.Cancel();
        }
    }

    private void Handle(JsonObject message, string? method)
    {
        var id = message["id"];
        var isRequest = message.ContainsKey("id");
        var parameters = message["params"] as JsonObject;
        if (method is null)
        {
            if (isRequest) connection.RespondWithError(id, InvalidRequest, "A request without a method.");
            return; // a response to a request of the server's, which sends none
        }
        try
        {
            if (!initialized && method != "initialize")
            {
                if (isRequest) connection.RespondWithError(id, ServerNotInitialized, "The server has not been initialized.");
                return;
            }
            switch (method)
            {
                case "initialize":
                    Initialize(parameters);
                    connection.Respond(id, Capabilities());
                    return;
                case "shutdown":
                    shutDown = true;
                    lock (gate)
                        foreach (var c in compilations.Values) c.Cancel();
                    connection.Respond(id, null);
                    return;
                case "textDocument/didOpen":
                    Opened(parameters);
                    return;
                case "textDocument/didChange":
                    Changed(parameters);
                    return;
                case "textDocument/didSave":
                    Saved(parameters);
                    return;
                case "textDocument/didClose":
                    Closed(parameters);
                    return;
                case "textDocument/documentSymbol":
                    connection.Respond(id, DocumentSymbols(parameters));
                    return;
                default:
                    if (isRequest) connection.RespondWithError(id, MethodNotFound, $"The server does not offer '{method}'.");
                    return; // notifications the server does not need, such as initialized and $/cancelRequest
            }
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            if (isRequest) connection.RespondWithError(id, InternalError, e.Message);
            else Log(1, $"{method}: {e.Message}");
        }
    }

    /// <summary>
    /// Takes the editor's initialization options, all optional: <c>internalDirectory</c> and
    /// <c>externalDirectory</c>, as for <see cref="CompilationOptions"/>, and <c>format</c>,
    /// <c>glulx</c> (the default) or <c>zmachine</c>.
    /// </summary>
    private void Initialize(JsonObject? parameters)
    {
        initialized = true;
        if (parameters?["initializationOptions"] is not JsonObject given) return;
        if ((string?)given["internalDirectory"] is { Length: > 0 } internalDirectory)
            options = options with { InternalDirectory = internalDirectory };
        if ((string?)given["externalDirectory"] is { Length: > 0 } externalDirectory)
            options = options with { ExternalDirectory = externalDirectory };
        if ((string?)given["format"] is { } format)
            options = options with
            {
                Format = format.Equals("zmachine", StringComparison.OrdinalIgnoreCase) ? StoryFormat.ZMachine : StoryFormat.Glulx,
            };
    }

    private static JsonObject Capabilities() => new()
    {
        ["capabilities"] = new JsonObject
        {
            ["textDocumentSync"] = new JsonObject
            {
                ["openClose"] = true,
                ["change"] = 1, // the whole text, on each change
                ["save"] = new JsonObject { ["includeText"] = false },
            },
            ["documentSymbolProvider"] = true,
        },
        ["serverInfo"] = new JsonObject { ["name"] = "quiddity-lsp", ["version"] = Version },
    };

    private void Opened(JsonObject? parameters)
    {
        var item = parameters?["textDocument"] as JsonObject ?? throw new InvalidDataException("No textDocument.");
        var uri = (string?)item["uri"] ?? throw new InvalidDataException("No uri.");
        var document = new Document(uri, Places.PathOf(uri), (string?)item["text"] ?? "");
        lock (gate) documents[uri] = document;
        if (TargetOf(document) is not { } target) return;
        bool compiled;
        lock (gate) compiled = published.ContainsKey(target.Key) || compilations.ContainsKey(target.Key);
        if (!compiled) Schedule(target, TimeSpan.Zero);
    }

    private void Changed(JsonObject? parameters)
    {
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No uri.");
        if (parameters?["contentChanges"] is not JsonArray changes || changes.Count == 0) return;
        Document document;
        lock (gate)
        {
            if (!documents.TryGetValue(uri, out var old)) return;
            document = old with { Text = (string?)changes[^1]?["text"] ?? "" };
            documents[uri] = document;
        }
        if (TargetOf(document) is { Project: null } loose) Schedule(loose, TypingPause);
    }

    private void Saved(JsonObject? parameters)
    {
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No uri.");
        Document document;
        lock (gate)
            document = documents.TryGetValue(uri, out var open) ? open : new Document(uri, Places.PathOf(uri), "");
        if (TargetOf(document) is { Project: not null } target) Schedule(target, TimeSpan.Zero);
    }

    private void Closed(JsonObject? parameters)
    {
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No uri.");
        Document? document;
        lock (gate)
        {
            if (!documents.Remove(uri, out document)) return;
        }
        // A story by itself has nothing to show once closed; a project's problems stay
        if (TargetOf(document) is { Project: null } loose)
        {
            lock (gate)
                if (compilations.Remove(loose.Key, out var running)) running.Cancel();
            Publish(loose.Key, []);
        }
    }

    private JsonArray DocumentSymbols(JsonObject? parameters)
    {
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No uri.");
        string text;
        lock (gate)
            text = documents.TryGetValue(uri, out var open) ? open.Text
                : Places.PathOf(uri) is { } path && File.Exists(path) ? File.ReadAllText(path) : "";
        var lines = Outline.Lines(text);
        return Symbols(Outline.Of(text), lines);
    }

    private static JsonArray Symbols(IReadOnlyList<OutlineItem> items, string[] lines)
    {
        var symbols = new JsonArray();
        foreach (var h in items)
        {
            var start = lines[h.Line].Length - lines[h.Line].TrimStart().Length;
            symbols.Add((JsonNode)new JsonObject
            {
                ["name"] = h.Text,
                // The protocol's symbol kinds which editors show for these: a namespace for a
                // heading, a struct for a table, a function for a phrase, an event for a rule
                ["kind"] = h.Kind switch { OutlineKind.Heading => 3, OutlineKind.Table => 23, OutlineKind.Phrase => 12, _ => 24 },
                ["range"] = Range(h.Line, 0, h.LastLine, lines[h.LastLine].Length),
                ["selectionRange"] = Range(h.Line, start, h.Line, lines[h.Line].Length),
                ["children"] = Symbols(h.Children, lines),
            });
        }
        return symbols;
    }

    /// <summary>What compiling a document means: its project, or, for a story by itself, the document alone; null if neither.</summary>
    private static Target? TargetOf(Document document)
    {
        if (document.Path is not { } path) return null;
        if (Places.ProjectOf(path) is { } project) return new Target(project, project, null);
        return Places.IsStorySource(path) ? new Target(path, null, document.Uri) : null;
    }

    /// <summary>Compiles a target after a pause, once anything compiling it before has stopped, cancelling that.</summary>
    private void Schedule(Target target, TimeSpan delay)
    {
        lock (gate)
        {
            if (shutDown) return;
            compilations.TryGetValue(target.Key, out var previous);
            previous?.Cancel();
            var cancellation = new CancellationTokenSource();
            var compilation = new Compilation(cancellation);
            compilations[target.Key] = compilation;
            compilation.Task = Task.Run(async () =>
            {
                if (previous is not null) await previous.Finished().ConfigureAwait(false);
                if (delay > TimeSpan.Zero) await Task.Delay(delay, cancellation.Token).ConfigureAwait(false);
                Compile(target, cancellation.Token);
            }, cancellation.Token).ContinueWith(_ =>
            {
                lock (gate)
                    if (compilations.TryGetValue(target.Key, out var current) && current == compilation)
                        compilations.Remove(target.Key);
                cancellation.Dispose();
            }, TaskScheduler.Default);
        }
    }

    private void Compile(Target target, CancellationToken cancellationToken)
    {
        var (story, directory) = target.Project is { } project
            ? (Story.FromProject(project), Path.GetDirectoryName(project))
            : (Story.FromSource(TextOf(target.LooseUri!)), Path.GetDirectoryName(target.Key));
        var context = new CompilationContext(options with { Index = false, WorkingDirectory = directory });
        var clock = Stopwatch.StartNew();
        CompilationResult result;
        try
        {
            result = context.Compile(story, cancellationToken: cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            Log(1, $"Compiling {target.Key} failed: {e.Message}");
            return;
        }
        if (cancellationToken.IsCancellationRequested) return;
        var diagnostics = Diagnostics(target, result);
        Publish(target.Key, diagnostics);
        var count = result.Problems.Count;
        Log(4, $"Compiled {target.Key} in {clock.Elapsed.TotalSeconds:0.0} s: " +
            (count == 0 ? (result.Succeeded ? "no problems" : "it failed") : count == 1 ? "1 problem" : $"{count} problems"));
    }

    private string TextOf(string uri)
    {
        lock (gate) return documents.TryGetValue(uri, out var open) ? open.Text : "";
    }

    /// <summary>A compilation's problems, as diagnostics for each file they lie in.</summary>
    private Dictionary<string, JsonArray> Diagnostics(Target target, CompilationResult result)
    {
        var source = target.LooseUri ?? UriFor(Places.SourceOf(target.Project!));
        var byUri = new Dictionary<string, JsonArray>(StringComparer.Ordinal) { [source] = [] };
        var lines = new Dictionary<string, string[]>(StringComparer.Ordinal);

        string[] LinesOf(string uri)
        {
            if (lines.TryGetValue(uri, out var known)) return known;
            string text;
            lock (gate)
                text = documents.TryGetValue(uri, out var open) ? open.Text
                    : Places.PathOf(uri) is { } path && File.Exists(path) ? File.ReadAllText(path) : "";
            return lines[uri] = Outline.Lines(text);
        }

        JsonObject LineRange(string uri, int line)
        {
            var text = LinesOf(uri);
            var n = Math.Clamp(line - 1, 0, text.Length - 1);
            var start = text[n].Length - text[n].TrimStart().Length;
            return Range(n, start, n, text[n].Length);
        }

        foreach (var problem in result.Problems)
        {
            var at = problem.Location is { } l && UriOfProblemFile(target, l.File) is { } u ? (u, l.Line) : (source, 1);
            var related = new JsonArray();
            foreach (var other in problem.Locations.Skip(problem.Location is null ? 0 : 1))
                if (UriOfProblemFile(target, other.File) is { } otherUri)
                    related.Add((JsonNode)new JsonObject
                    {
                        ["location"] = new JsonObject { ["uri"] = otherUri, ["range"] = LineRange(otherUri, other.Line) },
                        ["message"] = $"{other.Description}, line {other.Line}",
                    });
            var diagnostic = new JsonObject
            {
                ["range"] = LineRange(at.Item1, at.Item2),
                ["severity"] = problem.Severity == ProblemSeverity.Warning ? 2 : 1,
                ["source"] = "Quiddity",
                ["message"] = problem.Message,
            };
            if (problem.Code is { } code) diagnostic["code"] = code;
            if (related.Count > 0) diagnostic["relatedInformation"] = related;
            if (!byUri.TryGetValue(at.Item1, out var list)) byUri[at.Item1] = list = [];
            list.Add((JsonNode)diagnostic);
        }

        // A failure the compiler did not report as a problem, such as a missing extension
        if (!result.Succeeded && result.Problems.Count == 0)
            byUri[source].Add((JsonNode)new JsonObject
            {
                ["range"] = LineRange(source, 1),
                ["severity"] = 1,
                ["source"] = "Quiddity",
                ["message"] = Failure(result.Output),
            });
        return byUri;
    }

    /// <summary>What a run which failed without problems printed, without its progress.</summary>
    private static string Failure(string output)
    {
        var lines = Outline.Lines(output).Select(l => l.Trim())
            .Where(l => l.Length > 0 && !l.StartsWith("++", StringComparison.Ordinal) && !l.StartsWith("Inform 7", StringComparison.Ordinal));
        var text = string.Join("\n", lines);
        return text.Length > 0 ? text : "The source text could not be compiled.";
    }

    /// <summary>The URI of a file a problem names, if it can be found.</summary>
    private string? UriOfProblemFile(Target target, string file)
    {
        if (target.Project is null && file == "Source/story.ni") return target.LooseUri;
        var candidates = new List<string>();
        if (Path.IsPathRooted(file)) candidates.Add(file);
        else if (target.Project is { } project)
        {
            candidates.Add(Path.Combine(project, file));
            if (Path.GetDirectoryName(project) is { } parent) candidates.Add(Path.Combine(parent, file));
        }
        foreach (var candidate in candidates)
            if (File.Exists(candidate)) return UriFor(candidate);
        return null;
    }

    /// <summary>The URI of a file: the one the editor opened it by, if it is open, so that the two agree.</summary>
    private string UriFor(string path)
    {
        var full = Path.GetFullPath(path);
        lock (gate)
            foreach (var d in documents.Values)
                if (d.Path is { } open && Places.PathComparer.Equals(open, full)) return d.Uri;
        return Places.UriOf(full);
    }

    /// <summary>Publishes a target's diagnostics, clearing those of files which now have none.</summary>
    private void Publish(string key, Dictionary<string, JsonArray> diagnostics)
    {
        HashSet<string> cleared;
        lock (gate)
        {
            cleared = published.TryGetValue(key, out var before) ? before : [];
            cleared.ExceptWith(diagnostics.Keys);
            if (diagnostics.Count == 0) published.Remove(key);
            else published[key] = [.. diagnostics.Keys];
        }
        foreach (var uri in cleared) diagnostics[uri] = [];
        foreach (var (uri, list) in diagnostics)
            connection.Notify("textDocument/publishDiagnostics", new JsonObject { ["uri"] = uri, ["diagnostics"] = list });
    }

    /// <summary>Writes to the editor's log: 1 an error, 4 a log message.</summary>
    private void Log(int type, string message) =>
        connection.Notify("window/logMessage", new JsonObject { ["type"] = type, ["message"] = message });

    private static JsonObject Range(int startLine, int startCharacter, int endLine, int endCharacter) => new()
    {
        ["start"] = new JsonObject { ["line"] = startLine, ["character"] = startCharacter },
        ["end"] = new JsonObject { ["line"] = endLine, ["character"] = endCharacter },
    };

    /// <summary>A document open in the editor.</summary>
    private sealed record Document(string Uri, string? Path, string Text);

    /// <summary>What is compiled: a project, or a story by itself, keyed by its path.</summary>
    private sealed record Target(string Key, string? Project, string? LooseUri);

    /// <summary>A compilation, scheduled or running.</summary>
    private sealed class Compilation(CancellationTokenSource cancellation)
    {
        public Task? Task { get; set; }

        public void Cancel()
        {
            try
            {
                cancellation.Cancel();
            }
            catch (ObjectDisposedException)
            {
            }
        }

        /// <summary>Waits for it to stop, however it ends.</summary>
        public async Task Finished()
        {
            if (Task is { } t)
                await t.ContinueWith(_ => { }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default)
                    .ConfigureAwait(false);
        }
    }
}
