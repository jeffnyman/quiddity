// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using System.Text.Json.Nodes;

namespace Quiddity.LanguageServer;

/// <summary>Go to definition, hover and completion, from the Index as data of each story's last compilation which made one.</summary>
internal sealed partial class Server
{
    private readonly Dictionary<string, StoryDefinitions> definitions = new(Places.PathComparer);

    /// <summary>Keeps what a compilation's index says is defined where, if it wrote an index.</summary>
    private void Learn(Target target, CompilationResult result)
    {
        if (result.IndexData is not { } data) return;
        lock (gate) definitions[target.Key] = new StoryDefinitions(data);
    }

    /// <summary>
    /// What is defined where in a target's story: as its last compilation here found it, or,
    /// for a project not yet compiled here, as the <c>index.json</c> its last build wrote.
    /// </summary>
    private StoryDefinitions? DefinitionsOf(Target target)
    {
        lock (gate)
            if (definitions.TryGetValue(target.Key, out var known)) return known;
        if (target.Project is not { } project) return null;
        var file = Path.Combine(project, "Index", "index.json");
        if (!File.Exists(file) || StoryIndex.Parse(File.ReadAllText(file)) is not { } data) return null;
        var read = new StoryDefinitions(data);
        lock (gate) definitions.TryAdd(target.Key, read);
        return read;
    }

    /// <summary>What is named at a position of a document, and the line it is on; empty if nothing.</summary>
    private (IReadOnlyList<SourceName> Found, Target? Target, int Line) NamedAt(JsonObject? parameters)
    {
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No uri.");
        var line = (int?)parameters?["position"]?["line"] ?? throw new InvalidDataException("No position.");
        var character = (int?)parameters?["position"]?["character"] ?? 0;
        Document document;
        lock (gate)
            document = documents.TryGetValue(uri, out var open) ? open
                : new Document(uri, Places.PathOf(uri), Places.PathOf(uri) is { } p && File.Exists(p) ? File.ReadAllText(p) : "");
        if (TargetOf(document) is not { } target || DefinitionsOf(target) is not { } known) return ([], null, line);
        var lines = Outline.Lines(document.Text);
        if (line < 0 || line >= lines.Length) return ([], target, line);
        return (known.At(lines[line], character), target, line);
    }

    /// <summary>
    /// <c>textDocument/completion</c>: the names and phrases which begin with the words typed
    /// before a position, each replacing those words; phrases as snippets, their values to
    /// be filled in.
    /// </summary>
    private JsonNode? Completions(JsonObject? parameters)
    {
        if (IsInform6Request(parameters)) return Inform6Completions(parameters);
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No uri.");
        var line = (int?)parameters?["position"]?["line"] ?? throw new InvalidDataException("No position.");
        var character = (int?)parameters?["position"]?["character"] ?? 0;
        Document document;
        lock (gate)
            document = documents.TryGetValue(uri, out var open) ? open
                : new Document(uri, Places.PathOf(uri), Places.PathOf(uri) is { } p && File.Exists(p) ? File.ReadAllText(p) : "");
        var items = new JsonArray();
        var lines = Outline.Lines(document.Text);
        if (TargetOf(document) is { } target && DefinitionsOf(target) is { } known && line >= 0 && line < lines.Length)
            foreach (var c in known.Complete(lines[line], character))
            {
                var item = new JsonObject
                {
                    ["label"] = c.Label,
                    ["kind"] = KindOf(c.Item),
                    ["detail"] = StoryDefinitions.Describe(c.Item),
                    ["filterText"] = c.Label,
                    ["textEdit"] = new JsonObject
                    {
                        ["range"] = Range(line, c.Start, line, Math.Min(character, lines[line].Length)),
                        ["newText"] = c.HasBlanks ? SnippetOf(c) : c.Text,
                    },
                };
                if (c.HasBlanks) item["insertTextFormat"] = 2;
                items.Add((JsonNode)item);
            }
        return new JsonObject { ["isIncomplete"] = false, ["items"] = items };
    }

    /// <summary>A completion as a snippet: its words, and each blank a placeholder named by what it stands for ("polish ${1:thing} carefully").</summary>
    private static string SnippetOf(SourceCompletion completion)
    {
        var snippet = new StringBuilder();
        var n = 0;
        foreach (var part in completion.Parts)
        {
            // The characters a snippet would read as markup are escaped
            var text = part.Text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("$", "\\$", StringComparison.Ordinal)
                .Replace("}", "\\}", StringComparison.Ordinal);
            snippet.Append(part.IsBlank ? "${" + ++n + ":" + text + "}" : text);
        }
        return snippet.ToString();
    }

    /// <summary>The protocol's completion item kind which editors show for an item: a class for a kind, a function for a phrase, and so on.</summary>
    private static int KindOf(IIndexedItem item) => item switch
    {
        IndexedKind => 7,
        IndexedInstance => 12,
        IndexedAction or IndexedRule or IndexedRulebook or IndexedSceneEnd => 23,
        IndexedPhrase => 3,
        IndexedScene => 12,
        IndexedTable => 22,
        IndexedVariable => 6,
        IndexedProperty => 10,
        IndexedRelation => 8,
        IndexedTerm { PartOfSpeech: "verb" or "meaningless verb" } => 24,
        _ => 1,
    };

    /// <summary><c>textDocument/definition</c>: where what is named at a position was made.</summary>
    private JsonNode? Definition(JsonObject? parameters)
    {
        if (IsInform6Request(parameters)) return Inform6Definition(parameters);
        var (found, target, _) = NamedAt(parameters);
        var locations = new JsonArray();
        var seen = new HashSet<(string, int)>();
        foreach (var f in found)
            if (UriOfPlace(f.Item.Place, target!) is { } uri && seen.Add((uri, f.Item.Place!.Line)))
                locations.Add((JsonNode)new JsonObject
                {
                    ["uri"] = uri,
                    ["range"] = Range(f.Item.Place!.Line - 1, 0, f.Item.Place.Line - 1, 0),
                });
        return locations.Count == 0 ? null : locations;
    }

    /// <summary><c>textDocument/hover</c>: what is named at a position, and where it was made.</summary>
    private JsonNode? Hover(JsonObject? parameters)
    {
        if (IsInform6Request(parameters)) return Inform6Hover(parameters);
        var (found, target, line) = NamedAt(parameters);
        if (found.Count == 0) return null;
        var text = new StringBuilder();
        foreach (var f in found.DistinctBy(f => (f.Item.Name, StoryDefinitions.Describe(f.Item), f.Item.Place)).Take(4))
        {
            if (text.Length > 0) text.Append("\n\n---\n\n");
            text.Append("**").Append(Escaped(f.Item.Name ?? "")).Append("**: ").Append(Escaped(StoryDefinitions.Describe(f.Item)));
            if (f.Item.Place is { } place)
            {
                var file = UriOfPlace(place, target!) is { } uri && Places.PathOf(uri) is { } path ? Path.GetFileName(path) : place.File;
                text.Append("\n\nMade in ").Append(Escaped(file)).Append(", line ").Append(place.Line).Append('.');
            }
            else if (f.Item is not IndexedProperty)
                text.Append("\n\nMade by Inform's own extensions.");
        }
        return new JsonObject
        {
            ["contents"] = new JsonObject { ["kind"] = "markdown", ["value"] = text.ToString() },
            ["range"] = Range(line, found[0].Start, line, found[0].End),
        };
    }

    /// <summary>Whether a request is about an Inform 6 file, whose names come from Inform 6 rather than the Index.</summary>
    private static bool IsInform6Request(JsonObject? parameters) =>
        (string?)parameters?["textDocument"]?["uri"] is { } uri && Places.PathOf(uri) is { } path && Places.IsInform6Source(path);

    /// <summary>
    /// The URI of a place. A story by itself is compiled in a temporary project, so a place in
    /// that project's source is a place in the story's own document.
    /// </summary>
    private static string? UriOfPlace(IndexedPlace? place, Target target)
    {
        if (place is null) return null;
        if (target.LooseUri is { } loose && Path.GetFileName(place.File).Equals("story.ni", StringComparison.OrdinalIgnoreCase) &&
            Places.ProjectOf(place.File) is not null)
            return loose;
        return Places.UriOf(place.File);
    }

    /// <summary>Text for Markdown, with the characters it would read as markup escaped.</summary>
    private static string Escaped(string text)
    {
        var escaped = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (c is '\\' or '*' or '_' or '`' or '[' or ']' or '<' or '>' or '#' or '|') escaped.Append('\\');
            escaped.Append(c);
        }
        return escaped.ToString();
    }
}
