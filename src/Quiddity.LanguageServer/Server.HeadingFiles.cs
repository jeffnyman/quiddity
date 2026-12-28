// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.Json.Nodes;

namespace Quiddity.LanguageServer;

/// <summary>
/// Links from the headings of a project's story which say their text is in a file of its own
/// (<c>Chapter 7 - Into the Woods (see "woods.i7")</c>) to that file, in the materials' Source
/// folder; and the same as a definition, for editors which follow definitions rather than links.
/// </summary>
internal sealed partial class Server
{
    /// <summary>The headings naming files in an open document, with the project's materials folder; none if it is not a project's story.</summary>
    private (IReadOnlyList<HeadingFile> Headings, string Materials) HeadingFilesOf(JsonObject? parameters)
    {
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No textDocument.");
        if (Places.PathOf(uri) is not { } path || Places.ProjectOf(path) is not { } project ||
            !Places.PathComparer.Equals(path, Path.GetFullPath(Places.SourceOf(project))))
            return ([], "");
        var materials = Path.Combine(Path.GetDirectoryName(project) ?? "", Path.GetFileNameWithoutExtension(project) + ".materials");
        return (HeadingFiles.In(TextOf(uri)), materials);
    }

    /// <summary>
    /// <c>textDocument/documentLink</c>: a link on the file's name in each heading naming a
    /// file. Its data says what the file begins with if it doesn't exist yet, so that an editor
    /// can make it as upstream requires, beginning with the heading.
    /// </summary>
    private JsonNode DocumentLinks(JsonObject? parameters)
    {
        var (headings, materials) = HeadingFilesOf(parameters);
        var links = new JsonArray();
        foreach (var h in headings)
        {
            var path = HeadingFiles.PathOf(materials, h.File);
            var exists = File.Exists(path);
            links.Add((JsonNode)new JsonObject
            {
                ["range"] = Range(h.Line, h.Start, h.Line, h.Start + h.Length),
                ["target"] = UriFor(path),
                ["tooltip"] = exists ? $"Open {h.File}" : $"Begin {h.File}, with its heading",
                ["data"] = new JsonObject { ["exists"] = exists, ["beginning"] = HeadingFiles.Beginning(h) },
            });
        }
        return links;
    }

    /// <summary>The file a heading at a position names, as a definition's location; null if no heading's file is named there.</summary>
    private JsonNode? HeadingFileDefinition(JsonObject? parameters)
    {
        var line = (int?)parameters?["position"]?["line"] ?? -1;
        var character = (int?)parameters?["position"]?["character"] ?? 0;
        var (headings, materials) = HeadingFilesOf(parameters);
        var h = headings.FirstOrDefault(h => h.Line == line && character >= h.Start && character <= h.Start + h.Length);
        if (h is null) return null;
        return new JsonArray((JsonNode)new JsonObject
        {
            ["uri"] = UriFor(HeadingFiles.PathOf(materials, h.File)),
            ["range"] = Range(0, 0, 0, 0),
        });
    }
}
