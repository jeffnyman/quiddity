// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

namespace Quiddity.LanguageServer;

/// <summary>
/// Inform 6 programs: an <c>.inf</c> file in no Inform 7 project is compiled by Inform 6 as it
/// would be from the program's own folder, from the text in the editor, saved or not,
/// shortly after each change, and its errors and warnings are shown where they lie, in the
/// program or in the files it includes. A change to an included file (<c>.h</c>,
/// <c>.i6</c> or <c>.i6h</c>) compiles again every program open in the editor, since any of them may
/// include it.
///
/// Go to definition, hover and completion in a program, or in a file it includes, come from
/// the names Inform 6 found it defining when it last compiled the program.
/// </summary>
internal sealed partial class Server
{
    /// <summary>The switches and path settings Inform 6 is given, before the program, from the editor's options.</summary>
    private IReadOnlyList<string> inform6Arguments = [];

    /// <summary>The names each Inform 6 program defines, by its path, as its last compilation which read it found them.</summary>
    private readonly Dictionary<string, Inform6Definitions> inform6Definitions = new(Places.PathComparer);

    /// <summary>Takes the editor's <c>inform6Arguments</c>, an array of strings, if it gave them.</summary>
    private void InitializeInform6(JsonObject given)
    {
        if (given["inform6Arguments"] is JsonArray arguments)
            inform6Arguments = [.. arguments.Select(a => (string?)a).OfType<string>().Where(a => a.Length > 0)];
    }

    /// <summary>Compiles again, after a pause, each Inform 6 program open in the editor: for a change to a file they may include.</summary>
    private void RecheckInform6Programs(TimeSpan delay)
    {
        List<Target> programs;
        lock (gate) programs = [.. documents.Values.Select(TargetOf).OfType<Target>().Where(t => t.IsInform6)];
        foreach (var program in programs.DistinctBy(t => t.Key, Places.PathComparer)) Schedule(program, delay);
    }

    /// <summary>Whether a document is an Inform 6 file included by programs, rather than a program, in no Inform 7 project.</summary>
    private static bool IsInform6Inclusion(Document document) =>
        document.Path is { } path && Places.IsInform6Source(path) && !Places.IsInform6Program(path) && Places.ProjectOf(path) is null;

    private void CompileInform6(Target target, CancellationToken cancellationToken)
    {
        var clock = Stopwatch.StartNew();
        CompilationResult result;
        try
        {
            result = new CompilationContext(options).CheckInform6(target.Key, inform6Arguments, OpenText, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            Log(1, $"Compiling {target.Key} with Inform 6 failed: {e.Message}");
            return;
        }
        if (cancellationToken.IsCancellationRequested) return;
        if (result.Inform6Definitions is { } names)
            lock (gate) inform6Definitions[target.Key] = names;
        Publish(target.Key, Diagnostics(target, result));
        var errors = result.Problems.Count(p => p.Severity == ProblemSeverity.Problem);
        var warnings = result.Problems.Count - errors;
        Log(4, $"Compiled {target.Key} with Inform 6 in {clock.Elapsed.TotalSeconds:0.0} s: " +
            (result.Problems.Count == 0 ? (result.Succeeded ? "no errors" : "it failed")
                : $"{errors} {(errors == 1 ? "error" : "errors")}, {warnings} {(warnings == 1 ? "warning" : "warnings")}"));
    }

    /// <summary>The text of a file as the editor has it, if it is open there; null if not.</summary>
    private string? OpenText(string path)
    {
        lock (gate)
            foreach (var d in documents.Values)
                if (d.Path is { } open && Places.PathComparer.Equals(open, path)) return d.Text;
        return null;
    }

    /// <summary>
    /// The names known in an Inform 6 file: its own, for a program; for a file a program
    /// includes, those of the program which last read it.
    /// </summary>
    private Inform6Definitions? Inform6DefinitionsOf(string path)
    {
        lock (gate)
        {
            if (inform6Definitions.TryGetValue(path, out var own)) return own;
            return inform6Definitions.Values.LastOrDefault(d => d.Files.Contains(path, Places.PathComparer));
        }
    }

    /// <summary>The line of an Inform 6 file a request is about, the character in it, and the names known there; null if none are.</summary>
    private (string Line, int LineNumber, int Character, Inform6Definitions Known)? Inform6Position(JsonObject? parameters)
    {
        var uri = (string?)parameters?["textDocument"]?["uri"] ?? throw new InvalidDataException("No uri.");
        var number = (int?)parameters?["position"]?["line"] ?? throw new InvalidDataException("No position.");
        var character = (int?)parameters?["position"]?["character"] ?? 0;
        if (Places.PathOf(uri) is not { } path || Inform6DefinitionsOf(path) is not { } known) return null;
        var text = OpenText(path) ?? (File.Exists(path) ? File.ReadAllText(path) : "");
        var lines = Outline.Lines(text);
        if (number < 0 || number >= lines.Length) return null;
        return (lines[number], number, character, known);
    }

    /// <summary><c>textDocument/definition</c> in an Inform 6 file: where the name at a position was defined.</summary>
    private JsonNode? Inform6Definition(JsonObject? parameters)
    {
        if (Inform6Position(parameters) is not var (line, _, character, known)) return null;
        var locations = new JsonArray();
        foreach (var n in known.At(line, character))
            locations.Add((JsonNode)new JsonObject
            {
                ["uri"] = Places.UriOf(n.Definition.Place.File),
                ["range"] = Range(n.Definition.Place.Line - 1, 0, n.Definition.Place.Line - 1, 0),
            });
        return locations.Count == 0 ? null : locations;
    }

    /// <summary><c>textDocument/hover</c> in an Inform 6 file: what the name at a position is, where it was defined, and the line defining it.</summary>
    private JsonNode? Inform6Hover(JsonObject? parameters)
    {
        if (Inform6Position(parameters) is not var (line, number, character, known)) return null;
        var found = known.At(line, character);
        if (found.Count == 0) return null;
        var text = new StringBuilder();
        foreach (var n in found)
        {
            if (text.Length > 0) text.Append("\n\n---\n\n");
            text.Append("**").Append(Escaped(n.Definition.Name)).Append("**: ").Append(Escaped(Inform6Definitions.Describe(n.Definition)))
                .Append("\n\nDefined in ").Append(Escaped(Path.GetFileName(n.Definition.Place.File))).Append(", line ").Append(n.Definition.Place.Line).Append('.');
            if (DefiningLine(n.Definition) is { Length: > 0 } defining)
                text.Append("\n\n```inform6\n").Append(defining).Append("\n```");
        }
        return new JsonObject
        {
            ["contents"] = new JsonObject { ["kind"] = "markdown", ["value"] = text.ToString() },
            ["range"] = Range(number, found[0].Start, number, found[0].End),
        };
    }

    /// <summary>The line a name was defined on, trimmed, as the editor has its file or else from the disk; null if it cannot be read.</summary>
    private string? DefiningLine(Inform6Definition symbol)
    {
        string? text;
        try
        {
            text = OpenText(symbol.Place.File) ?? (File.Exists(symbol.Place.File) ? File.ReadAllText(symbol.Place.File) : null);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
        if (text is null) return null;
        var lines = Outline.Lines(text);
        if (symbol.Place.Line < 1 || symbol.Place.Line > lines.Length) return null;
        var line = lines[symbol.Place.Line - 1].Trim();
        // A fence in the line would end the block
        return line.Contains("```", StringComparison.Ordinal) ? null : line;
    }

    /// <summary><c>textDocument/completion</c> in an Inform 6 file: the names which begin with what is typed of one.</summary>
    private JsonNode? Inform6Completions(JsonObject? parameters)
    {
        var items = new JsonArray();
        if (Inform6Position(parameters) is var (line, number, character, known))
            foreach (var c in known.Complete(line, character))
                items.Add((JsonNode)new JsonObject
                {
                    ["label"] = c.Definition.Name,
                    ["kind"] = KindOf(c.Definition.Kind),
                    ["detail"] = Inform6Definitions.Describe(c.Definition),
                    ["textEdit"] = new JsonObject
                    {
                        ["range"] = Range(number, c.Start, number, Math.Min(character, line.Length)),
                        ["newText"] = c.Definition.Name,
                    },
                });
        return new JsonObject { ["isIncomplete"] = false, ["items"] = items };
    }

    /// <summary>The protocol's completion item kind which editors show for a kind of Inform 6 name.</summary>
    private static int KindOf(Inform6DefinitionKind kind) => kind switch
    {
        Inform6DefinitionKind.Routine => 3,
        Inform6DefinitionKind.GlobalVariable or Inform6DefinitionKind.Array or Inform6DefinitionKind.StaticArray => 6,
        Inform6DefinitionKind.Constant => 21,
        Inform6DefinitionKind.Attribute => 20,
        Inform6DefinitionKind.Property or Inform6DefinitionKind.IndividualProperty => 10,
        Inform6DefinitionKind.Object => 12,
        Inform6DefinitionKind.Class => 7,
        Inform6DefinitionKind.Action or Inform6DefinitionKind.FakeAction => 23,
        _ => 1,
    };
}
