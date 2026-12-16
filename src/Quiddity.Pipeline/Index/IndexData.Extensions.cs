// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Quiddity.Index;

/// <summary>
/// An extension's declaration of sections for the Index as data: the file
/// <c>Materials/Data/index-sections.json</c> in a directory extension (<c>.i7xd</c>).
/// </summary>
/// <param name="Extension">The extension, as "Title by Author".</param>
/// <param name="Folder">The full path of the extension's folder.</param>
/// <param name="File">The full path of its <c>index-sections.json</c>.</param>
public sealed record IndexDeclaration(string Extension, string Folder, string File);

public static partial class IndexData
{
    /// <summary>The categories of the data an extension's section can show entries of, as <c>index.json</c> names them.</summary>
    private static readonly string[] Categories =
        ["kinds", "instances", "actions", "rulebooks", "rules", "phrases", "scenes", "tables", "variables", "properties", "relations", "lexicon"];

    /// <summary>
    /// Writes <c>index.json</c>, as <see cref="Write(IndexSession)"/> does, with the sections
    /// the extensions the story includes declare for it, if any do: each resolved into
    /// entries of the data, at the end of the file.
    /// </summary>
    public static void Write(IndexSession session, IReadOnlyList<IndexDeclaration> declarations)
    {
        ArgumentNullException.ThrowIfNull(declarations);
        if (declarations.Count == 0)
        {
            Write(session);
            return;
        }
        using var memory = new MemoryStream();
        Write(session, memory);
        var root = JsonNode.Parse(memory.ToArray())!.AsObject();
        root["extensions"] = Sections(root, declarations);
        var F = IndexLocations.Filename(session.Module, Quiddity.Foundation.Str.Literal("index.json"), -1);
        using var stream = File.Create(session.F.HostPath(F));
        using var w = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        root.WriteTo(w);
    }

    /// <summary>
    /// The sections declared, each a title, what it is about, and its entries: each the
    /// category of the data it is in, its place in that category's list, and its name. What
    /// cannot be made of a declaration is said in the extension's <c>problems</c>.
    /// </summary>
    internal static JsonArray Sections(JsonObject data, IReadOnlyList<IndexDeclaration> declarations)
    {
        var parts = new JsonArray();
        foreach (var declaration in declarations)
        {
            var sections = new JsonArray();
            var problems = new JsonArray();
            void Problem(string text) => problems.Add((JsonNode)text);
            JsonNode? given = null;
            try
            {
                given = JsonNode.Parse(File.ReadAllText(declaration.File), documentOptions: new JsonDocumentOptions
                {
                    CommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true,
                });
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
            {
                Problem("It can't be read: " + e.Message);
            }
            if (given is not null)
            {
                if (given["sections"] is not JsonArray declared)
                    Problem("It has no \"sections\": a list of the sections to add.");
                else
                {
                    var n = 0;
                    foreach (var section in declared)
                    {
                        n++;
                        if (section is not JsonObject s || s["title"] is not JsonValue titleValue || !titleValue.TryGetValue(out string? title) || title.Length == 0)
                        {
                            Problem($"Section {n} has no \"title\".");
                            continue;
                        }
                        var entries = new JsonArray();
                        var seen = new HashSet<(string, int)>();
                        foreach (var (category, index) in Selected(data, declaration, title, s["show"], Problem))
                            if (seen.Add((category, index)))
                                entries.Add((JsonNode)new JsonObject
                                {
                                    ["category"] = category,
                                    ["index"] = index,
                                    ["name"] = Label(data[category]![index]!),
                                });
                        sections.Add((JsonNode)new JsonObject
                        {
                            ["title"] = title,
                            ["about"] = s["about"] is JsonValue about && about.TryGetValue(out string? text) ? text : null,
                            ["entries"] = entries,
                        });
                    }
                }
            }
            parts.Add((JsonNode)new JsonObject
            {
                ["extension"] = declaration.Extension,
                ["file"] = declaration.File,
                ["sections"] = sections,
                ["problems"] = problems,
            });
        }
        return parts;
    }

    /// <summary>What a section's <c>show</c> list picks out of the data, in its order.</summary>
    private static IEnumerable<(string Category, int Index)> Selected(JsonObject data, IndexDeclaration declaration, string title,
        JsonNode? show, Action<string> problem)
    {
        if (show is not JsonArray selectors)
        {
            problem($"Section \"{title}\" has no \"show\": a list of what it shows.");
            yield break;
        }
        foreach (var selector in selectors)
        {
            if (selector is not JsonObject o)
            {
                problem($"Section \"{title}\" shows something which isn't an object: {selector?.ToJsonString()}");
                continue;
            }
            var category = Given(o, "category");
            if (category is not null && !Categories.Contains(category))
            {
                problem($"Section \"{title}\" names no category of the Index: \"{category}\". The categories are {string.Join(", ", Categories)}.");
                continue;
            }
            if (Given(o, "instancesOf") is { } kind)
            {
                var kinds = KindsWithin(data, kind);
                foreach (var (item, i) in Entries(data, "instances"))
                    if (Given(item, "kind") is { } k && kinds.Contains(k))
                        yield return ("instances", i);
            }
            else if (Given(o, "kindsOf") is { } superkind)
            {
                var kinds = KindsWithin(data, superkind);
                foreach (var (item, i) in Entries(data, "kinds"))
                    if (Given(item, "name") is { } k && kinds.Contains(k) && !k.Equals(superkind, StringComparison.OrdinalIgnoreCase))
                        yield return ("kinds", i);
            }
            else if (o["madeHere"] is JsonValue here && here.TryGetValue(out bool made) && made)
            {
                var folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(declaration.Folder)) + Path.DirectorySeparatorChar;
                foreach (var c in category is null ? Categories : [category])
                    foreach (var (item, i) in Entries(data, c))
                        if (item["place"]?["file"] is JsonValue file && file.TryGetValue(out string? path) &&
                            Path.GetFullPath(path).StartsWith(folder, OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase))
                            yield return (c, i);
            }
            else if (category is not null && Given(o, "name") is { } name)
            {
                var found = false;
                foreach (var (item, i) in Entries(data, category))
                    if (Label(item) is { } label && label.Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                        yield return (category, i);
                    }
                if (!found) problem($"Section \"{title}\" names nothing in {category} called \"{name}\".");
            }
            else
                problem($"Section \"{title}\" shows something it doesn't say how to find: {o.ToJsonString()}. " +
                    "Each needs \"instancesOf\", \"kindsOf\", \"madeHere\", or a \"category\" and a \"name\".");
        }
    }

    /// <summary>A kind and the kinds of it, by name, in any case.</summary>
    private static HashSet<string> KindsWithin(JsonObject data, string kind)
    {
        var superkinds = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var (item, _) in Entries(data, "kinds"))
            if (Given(item, "name") is { } name) superkinds.TryAdd(name, Given(item, "superkind"));
        var within = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { kind };
        foreach (var name in superkinds.Keys)
        {
            // Up the kinds it is a kind of, as far as they go
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var k = name; k is not null && seen.Add(k); k = superkinds.GetValueOrDefault(k))
                if (k.Equals(kind, StringComparison.OrdinalIgnoreCase))
                {
                    within.Add(name);
                    break;
                }
        }
        return within;
    }

    private static IEnumerable<(JsonObject Item, int Index)> Entries(JsonObject data, string category)
    {
        if (data[category] is not JsonArray list) yield break;
        for (var i = 0; i < list.Count; i++)
            if (list[i] is JsonObject item) yield return (item, i);
    }

    /// <summary>What an entry is called: its name, or a rule's preamble if it has none.</summary>
    private static string? Label(JsonNode item) => Given(item, "name") ?? Given(item, "preamble");

    private static string? Given(JsonNode node, string key) =>
        node[key] is JsonValue value && value.TryGetValue(out string? text) ? text : null;
}
