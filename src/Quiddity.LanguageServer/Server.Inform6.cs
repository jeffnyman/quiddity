// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics;
using System.Text.Json.Nodes;

namespace Quiddity.LanguageServer;

/// <summary>
/// Inform 6 programs: an <c>.inf</c> file in no Inform 7 project is compiled by Inform 6 as it
/// would be from the program's own folder, from the text in the editor, saved or not,
/// shortly after each change, and its errors and warnings are shown where they lie, in the
/// program or in the files it includes. A change to an included file (<c>.h</c>,
/// <c>.i6</c> or <c>.i6h</c>) compiles again every program open in the editor, since any of them may
/// include it.
/// </summary>
internal sealed partial class Server
{
    /// <summary>The switches and path settings Inform 6 is given, before the program, from the editor's options.</summary>
    private IReadOnlyList<string> inform6Arguments = [];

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
}
