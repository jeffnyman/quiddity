// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics;
using System.Reflection;
using System.Text.Json.Nodes;

namespace Quiddity.LanguageServer;

/// <summary>
/// Quiddity's language server: Inform 7 for an editor which speaks the Language Server
/// Protocol. It reports the compiler's problems as diagnostics and a source text's headings
/// as its outline, and from the index of the last compilation, which says what is defined
/// where, it offers go to definition, hover and completion.
/// <para>
/// A story in a project (an <c>.inform</c> folder) is compiled when its source is opened and
/// whenever a file of the project is saved, in the project itself, as the Inform apps compile
/// it, so that its <c>Build</c> folder holds what the last compilation made; a project is
/// compiled once at a time, a newer request cancelling an older. A story by itself (a
/// <c>.ni</c> file in no project) is compiled from its text in the editor, saved or not,
/// shortly after each change, in a temporary project of its own. An Inform 6 program (an
/// <c>.inf</c> file in no project) is compiled by Inform 6 in the same way: see
/// <c>Server.Inform6.cs</c>.
/// </para>
/// </summary>
internal sealed partial class Server
{
    private const int ParseError = -32700;
    private const int InvalidRequest = -32600;
    private const int MethodNotFound = -32601;
    private const int InternalError = -32603;
    private const int ServerNotInitialized = -32002;
    private const int RequestCancelled = -32800;

    /// <summary>How long a story by itself waits after a change before it is compiled, in case more follow.</summary>
    internal static TimeSpan TypingPause { get; set; } = TimeSpan.FromMilliseconds(600);

    private readonly Connection connection;
    private readonly Lock gate = new();
    private readonly Dictionary<string, Document> documents = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Compilation> compilations = new(Places.PathComparer);
    private readonly Dictionary<string, HashSet<string>> published = new(Places.PathComparer);
    private readonly Dictionary<string, CancellationTokenSource> pending = new(StringComparer.Ordinal);
    private readonly SemaphoreSlim making = new(1, 1);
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
                    ClosePlays();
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
                case "textDocument/definition":
                    connection.Respond(id, HeadingFileDefinition(parameters) ?? Definition(parameters));
                    return;
                case "textDocument/hover":
                    connection.Respond(id, Hover(parameters));
                    return;
                case "textDocument/documentLink":
                    connection.Respond(id, DocumentLinks(parameters));
                    return;
                case "textDocument/completion":
                    connection.Respond(id, Completions(parameters));
                    return;
                case "quiddity/build":
                    StartBuild(id, parameters);
                    return;
                case "quiddity/documentation":
                    StartDocumentation(id, parameters);
                    return;
                case "quiddity/extension":
                    StartExtensionChange(id, parameters);
                    return;
                case "quiddity/browserIndex":
                    StartBrowserIndex(id, parameters);
                    return;
                case "quiddity/extensionTest":
                    StartExtensionTest(id, parameters);
                    return;
                case "quiddity/test":
                    StartTests(id, parameters);
                    return;
                case "quiddity/play/open":
                    OpenPlay(id, parameters);
                    return;
                case "quiddity/play/send":
                    SendToPlay(id, parameters);
                    return;
                case "quiddity/play/close":
                    ClosePlay(id, parameters);
                    return;
                case "quiddity/play/resource":
                    PlayResource(id, parameters);
                    return;
                case "quiddity/replay":
                    StartReplay(id, parameters);
                    return;
                case "quiddity/matchTranscript":
                    MatchTranscript(id, parameters);
                    return;
                case "quiddity/differences":
                    Differences(id, parameters);
                    return;
                case "$/cancelRequest":
                    CancelRequest(parameters);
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
    /// <c>glulx</c> (the default) or <c>zmachine</c>; and <c>inform6Arguments</c>, the switches
    /// and path settings Inform 6 programs are compiled with.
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
        InitializeInform6(given);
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
            ["definitionProvider"] = true,
            ["hoverProvider"] = true,
            ["completionProvider"] = new JsonObject(),
            ["documentLinkProvider"] = new JsonObject { ["resolveProvider"] = false },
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
        else if (IsInform6Inclusion(document)) RecheckInform6Programs(TypingPause);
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
            {
                if (compilations.Remove(loose.Key, out var running)) running.Cancel();
                definitions.Remove(loose.Key);
            }
            Publish(loose.Key, []);
        }
        // What the programs which include it see is now what is on the disk
        else if (IsInform6Inclusion(document)) RecheckInform6Programs(TimeSpan.Zero);
    }

    private JsonArray DocumentSymbols(JsonObject? parameters)
    {
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No uri.");
        // The outline is of Inform 7's headings, which Inform 6 has none of
        if (Places.PathOf(uri) is { } file && Places.IsInform6Source(file)) return [];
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

    /// <summary>
    /// What compiling a document means: its project, or, for a story by itself or an Inform 6
    /// program, the document alone; null if none of these. An Inform 6 file in a project, such
    /// as the <c>auto.inf</c> a build writes, means nothing.
    /// </summary>
    private static Target? TargetOf(Document document)
    {
        if (document.Path is not { } path) return null;
        if (Places.IsInform6Source(path))
            return Places.IsInform6Program(path) && Places.ProjectOf(path) is null ? new Target(path, null, document.Uri, IsInform6: true) : null;
        if (Places.ProjectOf(path) is { } project) return new Target(project, project, null);
        return Places.IsStorySource(path) ? new Target(path, null, document.Uri) : null;
    }

    /// <summary>
    /// Compiles a target after a pause, once anything compiling it before has stopped,
    /// cancelling that if it is only a check. With <paramref name="work"/>, does that instead:
    /// a build, which is not cancelled by a later compilation, but waited for.
    /// </summary>
    private void Schedule(Target target, TimeSpan delay, Action<CancellationToken>? work = null,
        CancellationTokenSource? cancellation = null)
    {
        lock (gate)
        {
            if (shutDown)
            {
                cancellation?.Cancel();
                work?.Invoke(cancellation?.Token ?? new CancellationToken(true));
                return;
            }
            compilations.TryGetValue(target.Key, out var previous);
            if (previous is { IsBuild: false }) previous.Cancel();
            cancellation ??= new CancellationTokenSource();
            var compilation = new Compilation(cancellation, work is not null);
            compilations[target.Key] = compilation;
            var token = cancellation.Token;
            compilation.Task = Task.Run(async () =>
            {
                if (previous is not null) await previous.Finished().ConfigureAwait(false);
                if (delay > TimeSpan.Zero) await Task.Delay(delay, token).ConfigureAwait(false);
                if (work is not null) work(token);
                else Compile(target, token);
            }).ContinueWith(_ =>
            {
                lock (gate)
                    if (compilations.TryGetValue(target.Key, out var current) && current == compilation)
                        compilations.Remove(target.Key);
                cancellation.Dispose();
            }, TaskScheduler.Default);
        }
    }

    /// <summary>How a target is compiled: for a project, in the format its settings give, if they give one.</summary>
    private CompilationOptions OptionsFor(Target target) =>
        target.Project is { } project && ProjectSettings.Of(project).Format is { } format ? options with { Format = format } : options;

    private void Compile(Target target, CancellationToken cancellationToken)
    {
        if (target.IsInform6)
        {
            CompileInform6(target, cancellationToken);
            return;
        }
        var (story, directory) = target.Project is { } project
            ? (Story.FromProject(project), Path.GetDirectoryName(project))
            : (Story.FromSource(TextOf(target.LooseUri!)), Path.GetDirectoryName(target.Key));
        // With the index, which says what is defined where, for go to definition and hover
        var context = new CompilationContext(OptionsFor(target) with { WorkingDirectory = directory });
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
        Learn(target, result);
        var diagnostics = Diagnostics(target, result);
        Publish(target.Key, diagnostics);
        var count = result.Problems.Count;
        Log(4, $"Compiled {target.Key} in {clock.Elapsed.TotalSeconds:0.0} s: " +
            (count == 0 ? (result.Succeeded ? "no problems" : "it failed") : count == 1 ? "1 problem" : $"{count} problems"));
    }

    /// <summary>
    /// <c>quiddity/build</c>: builds a project, as the Inform apps' Go and Release do, as
    /// <c>inbuild -build</c> does, in the format and with the testing settings of its
    /// <c>Settings.plist</c>. Its params are <c>uri</c>, the project or a file of it, and
    /// <c>release</c>; while it runs, the server sends <c>quiddity/progress</c> notifications
    /// (<c>project</c>, <c>stage</c>, <c>percent</c>). The project's problems are published, and
    /// the result says whether it <c>succeeded</c>, with the paths of the <c>storyFile</c> and
    /// <c>blorb</c> made, the <c>problems</c> found and the <c>output</c> of the tools.
    /// </summary>
    private void StartBuild(JsonNode? id, JsonObject? parameters)
    {
        var release = (bool?)parameters?["release"] ?? false;
        if (ProjectNamed(id, parameters) is not { } project) return;
        var target = new Target(project, project, null);
        var cancellation = Pending(id);
        Schedule(target, TimeSpan.Zero, token => Build(id, target, release, token), cancellation);
    }

    private void Build(JsonNode? id, Target target, bool release, CancellationToken cancellationToken)
    {
        try
        {
            var (result, storyFile, blorb) = BuildProject(target, release, false, cancellationToken);
            connection.Respond(id, new JsonObject
            {
                ["succeeded"] = result.Succeeded,
                ["storyFile"] = storyFile,
                ["blorb"] = blorb,
                ["problems"] = result.Problems.Count,
                ["output"] = result.Output,
            });
        }
        catch (OperationCanceledException)
        {
            connection.RespondWithError(id, RequestCancelled, "The build was cancelled.");
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            connection.RespondWithError(id, InternalError, e.Message);
        }
        finally
        {
            Finished(id);
        }
    }

    /// <summary>
    /// Builds a project as <c>quiddity/build</c> does, sending its progress and publishing its
    /// problems, with predictable random numbers if its settings or <paramref name="predictableRandom"/>
    /// ask for them; with the paths of the story file and Blorb it made, if it made them.
    /// </summary>
    private (BuildResult Result, string? StoryFile, string? Blorb) BuildProject(Target target, bool release,
        bool predictableRandom, CancellationToken cancellationToken)
    {
        var project = target.Project!;
        var settings = ProjectSettings.Of(project);
        var buildOptions = OptionsFor(target) with
        {
            Release = release,
            WorkingDirectory = Path.GetDirectoryName(project),
            AdditionalArguments = settings.PredictableRandom || predictableRandom
                ? [.. options.AdditionalArguments, "-rng"] : options.AdditionalArguments,
        };
        var projectUri = Places.UriOf(project);
        var progress = new Reporter(p => connection.Notify("quiddity/progress", new JsonObject
        {
            ["project"] = projectUri,
            ["stage"] = p.Stage,
            ["percent"] = p.Percent,
        }));
        var clock = Stopwatch.StartNew();
        var result = new CompilationContext(buildOptions).Build(Story.FromProject(project), progress, cancellationToken);
        Learn(target, result);
        Publish(target.Key, Diagnostics(target, result));
        var z = buildOptions.Format == StoryFormat.ZMachine;
        Log(4, $"Built {project} in {clock.Elapsed.TotalSeconds:0.0} s: " + (result.Succeeded ? "it succeeded" : "it failed"));
        return (result,
            result.StoryFile is null ? null : Path.Combine(project, "Build", z ? "output.z8" : "output.ulx"),
            result.Blorb is null ? null : Path.Combine(project, "Build", z ? "output.zblorb" : "output.gblorb"));
    }

    /// <summary>
    /// The project a request's <c>uri</c> names, the project or a file of it; null, having
    /// answered the request with an error, if it names none.
    /// </summary>
    private string? ProjectNamed(JsonNode? id, JsonObject? parameters)
    {
        var uri = (string?)parameters?["uri"] ?? throw new InvalidDataException("No uri.");
        var path = Places.PathOf(uri) ?? throw new InvalidDataException($"Not a file: {uri}.");
        var project = path.EndsWith(".inform", StringComparison.OrdinalIgnoreCase) && Directory.Exists(path)
            ? Path.GetFullPath(path) : Places.ProjectOf(path);
        if (project is null) connection.RespondWithError(id, InvalidRequest, $"{path} is not in an Inform project.");
        return project;
    }

    /// <summary>
    /// <c>quiddity/extension</c>: installs an extension into a project, or uninstalls or
    /// modernises one installed there, as the Inform apps do, in two steps (see
    /// <see cref="CompilationContext.InstallExtension"/>). Its params are <c>uri</c>, the
    /// project or a file of it; <c>action</c>, <c>install</c>, <c>uninstall</c> or
    /// <c>modernise</c>; <c>extension</c>, the path of the extension; and <c>confirmed</c>,
    /// whether to make the change or only report on it. The result says whether inbuild
    /// <c>succeeded</c>, with its <c>report</c>, an HTML page, and its <c>output</c>. Changes
    /// to a project wait for its builds, and its builds for them.
    /// </summary>
    private void StartExtensionChange(JsonNode? id, JsonObject? parameters)
    {
        var action = (string?)parameters?["action"];
        var extension = (string?)parameters?["extension"] ?? throw new InvalidDataException("No extension.");
        var confirmed = (bool?)parameters?["confirmed"] ?? false;
        Func<CompilationContext, Story, ExtensionResult> change = action switch
        {
            "install" => (c, s) => c.InstallExtension(s, extension, confirmed),
            "uninstall" => (c, s) => c.UninstallExtension(s, extension, confirmed),
            "modernise" => (c, s) => c.ModerniseExtension(s, extension, confirmed),
            _ => throw new InvalidDataException($"No such action: {action}."),
        };
        if (ProjectNamed(id, parameters) is not { } project) return;
        var target = new Target(project, project, null);
        Schedule(target, TimeSpan.Zero, token =>
        {
            try
            {
                if (token.IsCancellationRequested)
                {
                    connection.RespondWithError(id, RequestCancelled, "The server is shutting down.");
                    return;
                }
                var context = new CompilationContext(OptionsFor(target) with { WorkingDirectory = Path.GetDirectoryName(project) });
                var result = change(context, Story.FromProject(project));
                Log(4, $"{action} {extension} in {project}{(confirmed ? "" : " (asked)")}: " + (result.Succeeded ? "it succeeded" : "it failed"));
                connection.Respond(id, new JsonObject
                {
                    ["succeeded"] = result.Succeeded,
                    ["report"] = result.Report,
                    ["output"] = result.Output,
                });
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                connection.RespondWithError(id, InternalError, e.Message);
            }
        }, new CancellationTokenSource());
    }

    /// <summary>
    /// <c>quiddity/browserIndex</c>: writes a copy of a built project's Index which any web
    /// browser can show (see <see cref="CompilationContext.WriteBrowserIndex"/>), making the
    /// manuals for browsers first if they have not been, from the sources beside the server.
    /// Its params are <c>uri</c>, the project or a file of it. The result is <c>page</c>, the
    /// path of the copy's front page. A copy waits for the project's builds, and they for it.
    /// </summary>
    private void StartBrowserIndex(JsonNode? id, JsonObject? parameters)
    {
        if (ProjectNamed(id, parameters) is not { } project) return;
        var target = new Target(project, project, null);
        Schedule(target, TimeSpan.Zero, token =>
        {
            try
            {
                if (token.IsCancellationRequested)
                {
                    connection.RespondWithError(id, RequestCancelled, "The server is shutting down.");
                    return;
                }
                var context = new CompilationContext(OptionsFor(target) with { WorkingDirectory = Path.GetDirectoryName(project) });
                var page = context.WriteBrowserIndex(project, ResourcesDirectory);
                Log(4, $"Wrote the Index for browsers of {project}");
                connection.Respond(id, new JsonObject { ["page"] = page });
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                connection.RespondWithError(id, InternalError, e.Message);
            }
        }, new CancellationTokenSource());
    }

    /// <summary>
    /// <c>quiddity/extensionTest</c>: tests, blesses, reblesses or curses the examples and
    /// test cases of an extension in directory format, as the Inform apps do from the
    /// links of its documentation's testing page (see
    /// <see cref="CompilationContext.TestExtension"/>). Its params are <c>uri</c>, the
    /// project whose documentation the links are in; <c>extension</c>, the path of the
    /// <c>.i7xd</c>; <c>command</c>, <c>-test</c>, <c>-bless</c>, <c>-rebless</c> or
    /// <c>-curse</c>, as the links give it; and <c>testCase</c>, a case's name or
    /// <c>all</c>. The result says whether intest <c>succeeded</c>, with its <c>report</c>, an
    /// HTML page, and its <c>output</c>. A run waits for the project's builds, and they for it.
    /// </summary>
    private void StartExtensionTest(JsonNode? id, JsonObject? parameters)
    {
        var extension = (string?)parameters?["extension"] ?? throw new InvalidDataException("No extension.");
        var testCase = (string?)parameters?["testCase"] ?? "all";
        var action = (string?)parameters?["command"] switch
        {
            "-test" or "test" => ExtensionTestAction.Test,
            "-bless" or "bless" => ExtensionTestAction.Bless,
            "-rebless" or "rebless" => ExtensionTestAction.Rebless,
            "-curse" or "curse" => ExtensionTestAction.Curse,
            var other => throw new InvalidDataException($"No such command: {other}."),
        };
        if (ProjectNamed(id, parameters) is not { } project) return;
        var target = new Target(project, project, null);
        Schedule(target, TimeSpan.Zero, token =>
        {
            try
            {
                if (token.IsCancellationRequested)
                {
                    connection.RespondWithError(id, RequestCancelled, "The server is shutting down.");
                    return;
                }
                var context = new CompilationContext(OptionsFor(target) with { WorkingDirectory = Path.GetDirectoryName(project) });
                var result = context.TestExtension(Path.GetFullPath(extension), action, testCase, token);
                Log(4, $"{action} {testCase} of {extension}: exit code {result.ExitCode}");
                connection.Respond(id, new JsonObject
                {
                    ["succeeded"] = result.Succeeded,
                    ["report"] = result.Report,
                    ["output"] = result.Output,
                });
            }
            catch (OperationCanceledException)
            {
                connection.RespondWithError(id, RequestCancelled, "The tests were stopped.");
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                connection.RespondWithError(id, InternalError, e.Message);
            }
        }, new CancellationTokenSource());
    }

    /// <summary>
    /// <c>quiddity/documentation</c>: the manuals, Writing with Inform and The Recipe Book, as
    /// HTML pages in the folder <c>destination</c>, made there from the documentation set
    /// beside the server (<see cref="ResourcesDirectory"/>) if they have not already been
    /// made from it. The result gives the folder of the pages, <c>root</c>, and that of the
    /// images they and a project's Index refer to as <c>inform:/doc_images/...</c> and the
    /// like, <c>imagery</c>.
    /// </summary>
    private void StartDocumentation(JsonNode? id, JsonObject? parameters)
    {
        var destination = (string?)parameters?["destination"] ?? throw new InvalidDataException("No destination.");
        _ = Task.Run(async () =>
        {
            await making.WaitAsync().ConfigureAwait(false);
            try
            {
                connection.Respond(id, MakeDocumentation(Path.GetFullPath(destination)));
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                connection.RespondWithError(id, InternalError, e.Message);
            }
            finally
            {
                making.Release();
            }
        });
    }

    private JsonObject MakeDocumentation(string destination)
    {
        var set = Path.Combine(ResourcesDirectory, "Documentation");
        var imagery = Path.Combine(ResourcesDirectory, "Imagery");
        var manual = Path.Combine(set, "Writing with Inform.md");
        if (!File.Exists(manual))
            throw new InvalidOperationException($"The sources of the manuals were not found beside the server, in {set}.");
        var stamp = Version + " " + File.GetLastWriteTimeUtc(manual).Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var stampFile = Path.Combine(destination, "quiddity-documentation.txt");
        if (!File.Exists(stampFile) || File.ReadAllText(stampFile) != stamp || !File.Exists(Path.Combine(destination, "index.html")))
        {
            var fresh = destination + ".new";
            if (Directory.Exists(fresh)) Directory.Delete(fresh, true);
            Directory.CreateDirectory(fresh);
            var clock = Stopwatch.StartNew();
            var result = new CompilationContext(options).MakeDocumentation(set, fresh);
            if (!result.Succeeded) throw new InvalidOperationException("The manuals could not be made: " + Failure(result.Output));
            File.WriteAllText(Path.Combine(fresh, "quiddity-documentation.txt"), stamp);
            if (Directory.Exists(destination)) Directory.Delete(destination, true);
            Directory.Move(fresh, destination);
            Log(4, $"Made the manuals in {destination} in {clock.Elapsed.TotalSeconds:0.0} s");
        }
        return new JsonObject { ["root"] = destination, ["imagery"] = imagery };
    }

    /// <summary>Where the sources of the manuals are: <c>Resources</c> beside the server, unless the tests say otherwise.</summary>
    internal static string ResourcesDirectory { get; set; } = Path.Combine(AppContext.BaseDirectory, "Resources");

    /// <summary>A request which runs on after it is answered, to be cancelled by <c>$/cancelRequest</c>.</summary>
    private CancellationTokenSource Pending(JsonNode? id)
    {
        var cancellation = new CancellationTokenSource();
        lock (gate) pending[id?.ToJsonString() ?? "null"] = cancellation;
        return cancellation;
    }

    private void Finished(JsonNode? id)
    {
        lock (gate) pending.Remove(id?.ToJsonString() ?? "null");
    }

    private void CancelRequest(JsonObject? parameters)
    {
        CancellationTokenSource? cancellation;
        lock (gate) pending.TryGetValue(parameters?["id"]?.ToJsonString() ?? "null", out cancellation);
        try
        {
            cancellation?.Cancel();
        }
        catch (ObjectDisposedException)
        {
        }
    }

    /// <summary>Reports progress as it is reported, on the thread reporting it.</summary>
    private sealed class Reporter(Action<CompilationProgress> report) : IProgress<CompilationProgress>
    {
        public void Report(CompilationProgress value) => report(value);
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
                ["source"] = target.IsInform6 ? "Inform 6" : "Quiddity",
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
                ["source"] = target.IsInform6 ? "Inform 6" : "Quiddity",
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

    /// <summary>What is compiled: a project, or a story by itself or an Inform 6 program, keyed by its path.</summary>
    private sealed record Target(string Key, string? Project, string? LooseUri, bool IsInform6 = false);

    /// <summary>A compilation, scheduled or running.</summary>
    private sealed class Compilation(CancellationTokenSource cancellation, bool isBuild)
    {
        public Task? Task { get; set; }

        /// <summary>Whether it is a build the editor asked for, which a later compilation waits for rather than cancels.</summary>
        public bool IsBuild => isBuild;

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
