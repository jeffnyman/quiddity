using System.Security.Cryptography;
using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Supervisor.Tests;

/// <summary>
/// Documentation, the extension website, the installer and stand-alone Markdown pages
/// (supervisor Chapter 7) through the <c>inbuild</c> command line, compared with the
/// reference build's <c>inbuild</c> run the same way (see the recording scripts in
/// <c>Data/documentation</c>): standard output and the exit code, and a SHA-256
/// manifest of every file the run writes. Each run is made in a fixture directory
/// holding <c>Internal</c> (the repository's <c>upstream/Internal</c>), <c>sets</c>,
/// <c>Ext</c> (upstream's test extensions), <c>Legacy/Extensions</c> (another copy of
/// them, as a legacy external area) and <c>Zoo</c> (<c>inbuild</c>'s test nest).
/// </summary>
public sealed class DocumentationTests
{
    private static readonly string Documentation = Path.Combine(InbuildRunner.DataDirectory, "documentation");

    private static readonly string Expected = Path.Combine(Documentation, "expected");

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(Documentation, "cases.txt")))
            if (line.Length > 0 && !line.StartsWith('#'))
                data.Add(line.Split('\t')[0]);
        return data;
    }

    /// <summary>The documentation-set and Markdown cases (<c>cases.txt</c>).</summary>
    [Theory]
    [MemberData(nameof(Cases))]
    public void DocumentationCase(string name)
    {
        var line = File.ReadAllLines(Path.Combine(Documentation, "cases.txt")).First(l => l.Split('\t')[0] == name);
        var args = line.Split('\t').Skip(1)
            .Select(a => a == "OUT" ? "out/" + name : a.Replace("OUT/", "out/" + name + "/")).ToArray();
        var fix = MakeFixture();
        var outDir = Path.Combine(fix, "out", name);
        Directory.CreateDirectory(outDir);
        var output = RunIn(fix, args);
        Compare(name, output, Manifest(outDir, ""), Path.Combine(Expected, name));
    }

    public static TheoryData<int> Extensions()
    {
        var data = new TheoryData<int>();
        var n = File.ReadAllLines(Path.Combine(Documentation, "extensions.txt")).Count(l => l.Length > 0);
        for (var i = 1; i <= n; i++) data.Add(i);
        return data;
    }

    /// <summary>Documenting each extension in <c>extensions.txt</c> with <c>-document</c>.</summary>
    [Theory]
    [MemberData(nameof(Extensions))]
    public void ExtensionDocumentation(int n)
    {
        var path = File.ReadAllLines(Path.Combine(Documentation, "extensions.txt"))[n - 1];
        var k = n.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        var fix = MakeFixture();
        var outDir = Path.Combine(fix, "out", k);
        Directory.CreateDirectory(outDir);
        var output = RunIn(fix, ["-internal", "Internal", "-document", "-document-to", "out/" + k, path]);
        Compare(path, output, Manifest(outDir, ""), Path.Combine(Expected, "extensions", k));
    }

    /// <summary>
    /// The installer, uninstaller and moderniser (<c>installer-steps.txt</c>), run in
    /// order on one project, each step compared with its report and the project's
    /// materials folder as they then are.
    /// </summary>
    [Fact]
    public void InstallerSteps()
    {
        var fix = MakeFixture();
        var source = Path.Combine(fix, "Projects", "Demo.inform", "Source");
        Directory.CreateDirectory(source);
        File.WriteAllText(Path.Combine(source, "story.ni"),
            "Include Basic Screen Effects by Emily Short.\nInclude Rideable Vehicles by Graham Nelson.\n" +
            "Include version 9 of Basic Help Menu by Emily Short.\nInclude Nonexistent Thing by Nobody.\n\n" +
            "The Lab is a room.\n");
        File.WriteAllText(Path.Combine(fix, "Projects", "Demo.inform", "uuid.txt"),
            "12345678-1234-1234-1234-123456789ABC\n");
        var failures = new List<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(Documentation, "installer-steps.txt")))
        {
            if (line.Length == 0) continue;
            var parts = line.Split('\t');
            var k = parts[0];
            string[] args =
            [
                "-internal", "Internal", "-external", "Legacy", "-fixtime", "-project", "Projects/Demo.inform",
                parts[1], parts[2], "-results", "r" + k + ".html", .. parts.Skip(3),
            ];
            var output = RunIn(fix, args);
            var manifest = new StringBuilder();
            var report = Path.Combine(fix, "r" + k + ".html");
            if (File.Exists(report)) manifest.Append(Hash(report)).Append("  report.html\n");
            var materials = Path.Combine(fix, "Projects", "Demo.materials");
            if (Directory.Exists(materials)) manifest.Append(Manifest(materials, "materials/"));
            var stem = Path.Combine(Expected, "installer", k);
            if (InbuildRunner.ReadText(stem + ".txt") != output ||
                InbuildRunner.ReadText(stem + ".sha256") != manifest.ToString())
            {
                failures.Add(line);
                Dump("installer-" + k, output, manifest.ToString());
            }
        }
        Assert.Empty(failures);
    }

    public static TheoryData<string> Resources()
    {
        var data = new TheoryData<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(Documentation, "resources.txt")))
            if (line.Length > 0 && !line.StartsWith('#'))
                data.Add(line.Split('\t')[0]);
        return data;
    }

    /// <summary>
    /// The Inform apps' own pages (<c>resources.txt</c>), built from the snapshot's
    /// <c>upstream/resources</c> as upstream's makefile builds them: the manuals Writing
    /// with Inform and The Recipe Book, the Outcome Pages, and the Advice pages for each
    /// platform. The manuals' cross-references must also be those of <c>Internal/HTML</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(Resources))]
    public void ResourceCase(string name)
    {
        var line = File.ReadAllLines(Path.Combine(Documentation, "resources.txt")).First(l => l.Split('\t')[0] == name);
        var args = line.Split('\t').Skip(1).Select(a => a == "OUT" ? "out/" + name : a).ToArray();
        var fix = Path.Combine(Path.GetTempPath(), "quiddity-resources-" + Guid.NewGuid().ToString("N"));
        var upstream = Path.Combine(InbuildRunner.RepositoryRoot, "upstream");
        try
        {
            CopyTree(Path.Combine(upstream, "Internal"), Path.Combine(fix, "Internal"));
            foreach (var set in new[] { "Documentation", "Outcome Pages" })
                CopyTree(Path.Combine(upstream, "resources", set), Path.Combine(fix, "resources", set));
            var outDir = Path.Combine(fix, "out", name);
            Directory.CreateDirectory(outDir);
            var output = RunIn(fix, args);
            Compare(name, output, Manifest(outDir, ""), Path.Combine(Expected, "resources", name));
            if (name == "manual")
                Assert.Equal(File.ReadAllBytes(Path.Combine(upstream, "Internal", "HTML", "xrefs.txt")),
                    File.ReadAllBytes(Path.Combine(outDir, "xrefs.txt")));
        }
        finally
        {
            Directory.Delete(fix, true);
        }
    }

    /// <summary>
    /// A divergence: modernising an extension whose documentation has consecutive
    /// examples. Upstream's converter leaves each example file but the last unflushed
    /// when it opens the next, and documents the new directory before they reach the
    /// disk, so those examples appear without titles; Quiddity writes them first.
    /// </summary>
    [Fact]
    public void ModernisedExamplesAreDocumentedWhole()
    {
        var fix = MakeFixture();
        var source = Path.Combine(fix, "Projects", "Demo.inform", "Source");
        Directory.CreateDirectory(source);
        File.WriteAllText(Path.Combine(source, "story.ni"), "The Lab is a room.\n");
        File.WriteAllText(Path.Combine(fix, "Projects", "Demo.inform", "uuid.txt"), "12345678-1234-1234-1234-123456789ABC\n");
        string[] common = ["-internal", "Internal", "-fixtime", "-project", "Projects/Demo.inform"];
        RunIn(fix, [.. common, "-install", "Ext/Emily Short/Locksmith.i7x", "-results", "r1.html", "-confirmed"]);
        RunIn(fix, [.. common, "-run-moderniser", "Projects/Demo.materials/Extensions/Emily Short/Locksmith-v14.i7x",
            "-results", "r2.html", "-confirmed"]);
        var page = File.ReadAllText(Path.Combine(fix, "Projects", "Demo.materials", "Extensions", "Reserved",
            "Documentation", "Emily Short", "Locksmith-v14", "index.html"));
        Assert.Contains("<span class=\"markdowncontent\">Latches</span>", page);
        Assert.Contains("<span class=\"markdowncontent\">Tobacco</span>", page);
    }

    // ------------------------------------------------------------------------

    private static string RunIn(string directory, string[] args)
    {
        var (exit, output) = InbuildRunner.RunIn(directory, args);
        return output + "exit " + exit + "\n";
    }

    private static void Compare(string what, string output, string manifest, string stem)
    {
        var expectedOutput = InbuildRunner.ReadText(stem + ".txt");
        var expectedManifest = InbuildRunner.ReadText(stem + ".sha256");
        if (expectedOutput != output || expectedManifest != manifest)
            Dump(Path.GetFileName(stem), output, manifest);
        Assert.Equal(expectedOutput, output);
        Assert.True(expectedManifest == manifest, $"{what}: files differ\n--- expected\n{expectedManifest}--- actual\n{manifest}");
    }

    private static void Dump(string name, string output, string manifest)
    {
        var dump = Path.Combine(Path.GetTempPath(), "quiddity-documentation-actual");
        Directory.CreateDirectory(dump);
        File.WriteAllText(Path.Combine(dump, name + ".txt"), output);
        File.WriteAllText(Path.Combine(dump, name + ".sha256"), manifest);
    }

    /// <summary>A fresh fixture directory, as the recording scripts lay it out.</summary>
    private static string MakeFixture()
    {
        var fix = Path.Combine(Path.GetTempPath(), "quiddity-documentation-" + Guid.NewGuid().ToString("N"));
        CopyTree(Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "Internal"), Path.Combine(fix, "Internal"));
        CopyTree(Path.Combine(Documentation, "sets"), Path.Combine(fix, "sets"));
        CopyTree(Path.Combine(Documentation, "Ext"), Path.Combine(fix, "Ext"));
        CopyTree(Path.Combine(Documentation, "Ext"), Path.Combine(fix, "Legacy", "Extensions"));
        CopyTree(Path.Combine(InbuildRunner.GoldenMaster, "inbuild", "Zoo"), Path.Combine(fix, "Zoo"));
        return fix;
    }

    private static void CopyTree(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from)) CopyTree(dir, Path.Combine(to, Path.GetFileName(dir)));
    }

    /// <summary>
    /// The lines <c>HASH  PATH</c> for every file under a directory, in the byte order of
    /// their UTF-8 paths, as <c>find | LC_ALL=C sort</c> lists them.
    /// </summary>
    private static string Manifest(string root, string prefix)
    {
        var files = Directory.GetFiles(root, "*", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'))
            .OrderBy(f => Encoding.UTF8.GetBytes(f), ByteOrder.Instance)
            .ToList();
        var sb = new StringBuilder();
        foreach (var f in files) sb.Append(Hash(Path.Combine(root, f))).Append("  ").Append(prefix).Append(f).Append('\n');
        return sb.ToString();
    }

    private static string Hash(string file) => Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(file)));

    private sealed class ByteOrder : IComparer<byte[]>
    {
        public static readonly ByteOrder Instance = new();

        public int Compare(byte[]? x, byte[]? y) => x.AsSpan().SequenceCompareTo(y);
    }
}
