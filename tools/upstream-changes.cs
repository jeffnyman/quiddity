#:property PublishAot=false
// Lists what has changed upstream since the snapshot, and which of Quiddity's files port
// each changed part: the first step of updating to a new upstream (see
// docs/upstream-updates.md).
//
// Usage:
//   dotnet run tools/upstream-changes.cs -- [--inform DIR] [--inweb DIR] [--inform6 DIR]
//       [--from REF] [--to REF] [--out FILE]
//
// Each DIR is a git checkout of that repository (ganelson/inform, ganelson/inweb,
// DavidKinder/Inform6). For each one given, the changes are those from the commit recorded
// in upstream/PROVENANCE (or --from REF, with one repository) to REF (by default origin/HEAD,
// so fetch first). Writes a Markdown report to standard output, or to FILE.
//
// A changed literate section (a .w file) is matched to the Quiddity source files whose
// leading comment names its module and its file name, as their headers do ("Ported from
// Inform 7, words module: Chapter 2/Vocabulary.w"); Inform 6's .c and .h files likewise
// ("Ported from Inform 6.45: arrays.c"). A section no file names is listed as unmatched:
// it may not be ported (parts of inweb, say), or its port may be under another name, so
// search for its functions. Everything else is grouped by what it affects: the built-in
// resources, the app resources, the test corpora, and the rest.

using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

var root = FindRoot();
string? informDir = null, inwebDir = null, inform6Dir = null, outFile = null, from = null;
var to = "origin/HEAD";
for (var i = 0; i < args.Length; i++)
{
    string Next() => i + 1 < args.Length ? args[++i] : throw Usage();
    switch (args[i])
    {
        case "--inform": informDir = Next(); break;
        case "--inweb": inwebDir = Next(); break;
        case "--inform6": inform6Dir = Next(); break;
        case "--from": from = Next(); break;
        case "--to": to = Next(); break;
        case "--out": outFile = Next(); break;
        default: throw Usage();
    }
}
var given = new[] { informDir, inwebDir, inform6Dir }.Count(d => d is not null);
if (given == 0 || (from is not null && given > 1)) throw Usage();

var provenance = File.ReadAllLines(Path.Combine(root, "upstream", "PROVENANCE"));
string Pinned(string name) => from ??
    provenance.Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        .FirstOrDefault(p => p.Length == 2 && p[0] == name)?[1]
    ?? throw new InvalidOperationException($"no commit for {name} in upstream/PROVENANCE");

var headers = SourceHeaders(root);
var report = new StringBuilder();
report.Append("# Upstream changes\n\n");
if (informDir is not null) Repository("inform", informDir, Pinned("inform"), ClassifyInform);
if (inwebDir is not null) Repository("inweb", inwebDir, Pinned("inweb"), ClassifyInweb);
if (inform6Dir is not null) Repository("Inform6", inform6Dir, Pinned("Inform6"), ClassifyInform6);

if (outFile is null) Console.Write(report);
else File.WriteAllText(outFile, report.ToString());
return 0;

void Repository(string name, string dir, string from, Func<string, Change> classify)
{
    var target = Git(dir, "rev-parse", "--verify", to + "^{commit}").Trim();
    var commits = Git(dir, "log", "--reverse", "--format=%h %ad %s", "--date=short", $"{from}..{target}")
        .Split('\n', StringSplitOptions.RemoveEmptyEntries);
    report.Append($"## {name}\n\n");
    report.Append($"From `{from[..Math.Min(9, from.Length)]}` (the snapshot) to `{target[..9]}` ({to}): ");
    report.Append($"{commits.Length} commit{(commits.Length == 1 ? "" : "s")}.\n\n");
    if (commits.Length == 0) return;

    var changes = new List<Change>();
    foreach (var line in Git(dir, "diff", "--numstat", "-M", from, target).Split('\n', StringSplitOptions.RemoveEmptyEntries))
    {
        var parts = line.Split('\t');
        var path = RenamedTo(parts[2]);
        var change = classify(path) with { Added = parts[0], Removed = parts[1], Path = parts[2] };
        if (change.Group == Group.Ported && Ports(change).Count == 0) change = change with { Group = Group.Unmatched };
        changes.Add(change);
    }

    foreach (var group in changes.GroupBy(c => c.Group).OrderBy(g => (int)g.Key))
    {
        // The rest, often long, is folded away
        var folded = group.Key == Group.Other;
        report.Append(folded
            ? $"<details><summary>{Title(group.Key)} ({group.Count()})</summary>\n\n"
            : $"### {Title(group.Key)} ({group.Count()})\n\n");
        foreach (var c in group.OrderBy(c => c.Path, StringComparer.Ordinal))
        {
            report.Append($"- `{c.Path}` (+{c.Added} -{c.Removed})");
            if (c.Group == Group.Ported) report.Append(": ").Append(string.Join(", ", Ports(c).Select(p => $"`{p}`")));
            report.Append('\n');
        }
        report.Append(folded ? "\n</details>\n\n" : "\n");
    }

    report.Append("<details><summary>Commits</summary>\n\n");
    foreach (var c in commits) report.Append($"- {c}\n");
    report.Append("\n</details>\n\n");
}

// The Quiddity files whose leading comment names the change's module and file (by its old
// name or its new one, if it was renamed)
List<string> Ports(Change c)
{
    var leaves = new[] { RenamedFrom(c.Path), RenamedTo(c.Path) }.Select(Path.GetFileName).Distinct().ToList();
    return headers
        .Where(h => c.Labels.Any(l => h.Text.Contains(l, StringComparison.Ordinal)) &&
                    leaves.Any(leaf => Regex.IsMatch(h.Text, @"(^|[\s/,(])" + Regex.Escape(leaf!) + @"($|[\s,.;)])")))
        .Select(h => h.File)
        .ToList();
}

Change ClassifyInform(string path)
{
    // A module's literate sections: services/words-module/Chapter 2/Vocabulary.w and so on
    var m = Regex.Match(path, @"^(services|inform7|inter|inbuild)/(\w+)-module/Chapter [^/]+/[^/]+\.w$");
    if (m.Success)
    {
        var module = m.Groups[2].Value;
        var label = m.Groups[1].Value is "inter" or "inbuild"
            ? $"Inform 7, {m.Groups[1].Value}/{module}-module"
            : $"Inform 7, {module} module";
        return new Change(Group.Ported, [label]);
    }
    // The tools' own sections
    m = Regex.Match(path, @"^(inform7|inter|inbuild|inblorb)/Chapter [^/]+/[^/]+\.w$");
    if (m.Success)
        return new Change(Group.Ported, m.Groups[1].Value == "inform7"
            ? ["Inform 7, main module", "Inform 7, inform7:"]
            : [$"Inform 7, {m.Groups[1].Value}:"]);
    if (path.StartsWith("inform6/Inform6/", StringComparison.Ordinal) && Regex.IsMatch(path, @"\.[ch]$"))
        return new Change(Group.Ported, ["Inform 6.45:"]);
    if (path.StartsWith("inform7/Internal/", StringComparison.Ordinal)) return new Change(Group.Internal, []);
    if (path.StartsWith("inter/Pipelines/", StringComparison.Ordinal)) return new Change(Group.Internal, []);
    if (path.StartsWith("resources/", StringComparison.Ordinal)) return new Change(Group.Resources, []);
    if (Regex.IsMatch(path, @"(^|/)Tests/|^services/\w+-test/|^inform6/Tests/")) return new Change(Group.Tests, []);
    if (Regex.IsMatch(path, @"-module/Contents\.w$|^\w+/Contents\.w$")) return new Change(Group.Contents, []);
    return new Change(Group.Other, []);
}

Change ClassifyInweb(string path)
{
    var m = Regex.Match(path, @"^(foundation|literate)-module/Chapter [^/]+/[^/]+\.w$");
    if (m.Success) return new Change(Group.Ported, [$"inweb, {m.Groups[1].Value} module"]);
    if (Regex.IsMatch(path, @"^(foundation|literate)-module/Contents\.w$")) return new Change(Group.Contents, []);
    if (path.StartsWith("foundation-test/", StringComparison.Ordinal)) return new Change(Group.Tests, []);
    return new Change(Group.Other, []);
}

Change ClassifyInform6(string path)
{
    if (Regex.IsMatch(path, @"^[^/]+\.[ch]$")) return new Change(Group.Ported, ["Inform 6.45:"]);
    if (path.StartsWith("Tests/", StringComparison.Ordinal) || path.StartsWith("tests/", StringComparison.Ordinal))
        return new Change(Group.Tests, []);
    return new Change(Group.Other, []);
}

static string Title(Group g) => g switch
{
    Group.Ported => "Ported source",
    Group.Unmatched => "Unmatched source (no Quiddity file names it: unported, or ported under another name)",
    Group.Contents => "Module contents (imports, versions)",
    Group.Internal => "Built-in resources (upstream/Internal, pipelines): kits and output may change",
    Group.Resources => "App resources (upstream/resources)",
    Group.Tests => "Test corpora (tests/GoldenMaster and the recorded outputs)",
    _ => "Other (documentation, build scripts, the tools Quiddity does not port)",
};

// git's numstat names a rename "dir/{old => new}/file" or "old => new"
static string RenamedTo(string path) => RenameSide(path, after: true);
static string RenamedFrom(string path) => RenameSide(path, after: false);
static string RenameSide(string path, bool after)
{
    var m = Regex.Match(path, @"^(.*)\{(.*) => (.*)\}(.*)$");
    if (m.Success) return (m.Groups[1].Value + m.Groups[after ? 3 : 2].Value + m.Groups[4].Value).Replace("//", "/");
    var arrow = path.IndexOf(" => ", StringComparison.Ordinal);
    return arrow < 0 ? path : after ? path[(arrow + 4)..] : path[..arrow];
}

// The leading comment of every C# source file, joined into one line
static List<(string File, string Text)> SourceHeaders(string root)
{
    var list = new List<(string, string)>();
    foreach (var file in Directory.EnumerateFiles(Path.Combine(root, "src"), "*.cs", SearchOption.AllDirectories))
    {
        var rel = Path.GetRelativePath(root, file).Replace('\\', '/');
        if (rel.Contains("/obj/") || rel.Contains("/bin/")) continue;
        var text = new StringBuilder();
        foreach (var line in File.ReadLines(file))
        {
            var t = line.Trim();
            if (!t.StartsWith("//", StringComparison.Ordinal)) break;
            text.Append(t[2..].Trim()).Append(' ');
        }
        list.Add((rel, text.ToString()));
    }
    return list;
}

static string Git(string dir, params string[] gitArgs)
{
    var psi = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
    psi.ArgumentList.Add("-C");
    psi.ArgumentList.Add(dir);
    psi.ArgumentList.Add("-c");
    psi.ArgumentList.Add("core.quotepath=off");
    foreach (var a in gitArgs) psi.ArgumentList.Add(a);
    using var p = Process.Start(psi)!;
    var output = p.StandardOutput.ReadToEnd();
    var error = p.StandardError.ReadToEnd();
    p.WaitForExit();
    if (p.ExitCode != 0) throw new InvalidOperationException($"git {string.Join(' ', gitArgs)} in {dir} failed: {error}");
    return output.Replace("\r\n", "\n");
}

static string FindRoot()
{
    for (var d = Directory.GetCurrentDirectory(); d is not null; d = Path.GetDirectoryName(d))
        if (File.Exists(Path.Combine(d, "upstream", "PROVENANCE"))) return d;
    throw new InvalidOperationException("run this within the Quiddity repository");
}

static Exception Usage()
{
    Console.Error.WriteLine("usage: upstream-changes.cs [--inform DIR] [--inweb DIR] [--inform6 DIR] [--from REF] [--to REF] [--out FILE]");
    Environment.Exit(2);
    return new InvalidOperationException();
}

enum Group { Ported, Unmatched, Contents, Internal, Resources, Tests, Other }

record Change(Group Group, string[] Labels)
{
    public string Path { get; init; } = "";
    public string Added { get; init; } = "";
    public string Removed { get; init; } = "";
}
