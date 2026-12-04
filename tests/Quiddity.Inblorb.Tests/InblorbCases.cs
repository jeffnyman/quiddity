using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Inblorb.Tests;

/// <summary>
/// Runs <c>inblorb</c> in-process on inputs recorded from the reference build, and compares
/// what it prints, its exit code, and every file it writes, byte for byte, with what the
/// reference's <c>inblorb</c> did. The cases are upstream's (<c>tests/GoldenMaster/inblorb</c>)
/// and a few more in <c>Data/extra</c>, for websites, interpreters, source text,
/// separated resources, errors and <c>-verbose</c> (some with hand-written blurb files); <c>Data/capture.sh</c> records them, following upstream's recipe
/// (<c>inblorb.intest</c>). As in that recipe, the tool runs from the root of a copy of the
/// Inform repository, where <c>inform7/Internal</c> holds the status page's template and
/// the website templates. Where inblorb says the Blorb file should be copied, Quiddity's
/// also copies it (see <c>CHANGES-FROM-UPSTREAM.md</c>), so that file is expected too, as
/// the Inform application would have left it.
/// </summary>
[Collection("Working directory")]
public sealed class InblorbCases
{
    private static readonly string RepositoryRoot = FindRepositoryRoot();

    private static readonly string Cases = Path.Combine(RepositoryRoot, "tests", "Quiddity.Inblorb.Tests", "Data", "cases");

    private static readonly Lazy<string> Root = new(StageRoot);

    /// <summary>The path of the work folder in the reference run, replaced in the inputs.</summary>
    private const string ReferenceWorkPrefix = "/tmp/qblorb/";

    private static readonly string[] TextExtensions =
        [".html", ".htm", ".txt", ".js", ".css", ".xml", ".json", ".blurb", ".iFiction"];

    public static TheoryData<string> CaseNames()
    {
        var data = new TheoryData<string>();
        foreach (var dir in Directory.GetDirectories(Cases).Order(StringComparer.Ordinal))
            data.Add(Path.GetFileName(dir));
        return data;
    }

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void MatchesReference(string name)
    {
        var caseDir = Path.Combine(Cases, name);
        var work = Path.Combine(Root.Value, "work", name);
        var blorbExtension = name.EndsWith("-Z", StringComparison.Ordinal) ? "zblorb" : "gblorb";
        var options = Path.Combine(caseDir, "options");
        string[] args =
        [
            .. File.Exists(options) ? ReadText(options).Split((char[])[' ', '\n'], StringSplitOptions.RemoveEmptyEntries) : [],
            "-fixtime",
            Slashed(Path.Combine(work, "Example.inform", "Release.blurb")),
            Slashed(Path.Combine(work, "Example.inform", "Build", "output." + blorbExtension)),
        ];

        Stage(caseDir, work, name);
        var predecessor = Path.Combine(caseDir, "predecessor");
        if (File.Exists(predecessor))
        {
            // As for a second release: a blorb from a first run is in the release folder.
            Run(args);
            var blorb = File.ReadAllBytes(Path.Combine(work, "Example.inform", "Build", "output." + blorbExtension));
            Stage(caseDir, work, name);
            File.WriteAllBytes(Path.Combine(work, File.ReadAllText(predecessor).Trim()), blorb);
        }
        var before = Hashes(work, null);
        var (exit, stdout, stderr) = Run(args);

        var w = Slashed(work);
        Assert.Equal(ReadText(Path.Combine(caseDir, "exit")).Trim(), exit.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(ReadText(Path.Combine(caseDir, "stdout.txt")), stdout.Replace(w, "@WORK@", StringComparison.Ordinal));
        Assert.Equal(ReadText(Path.Combine(caseDir, "stderr.txt")), stderr.Replace(w, "@WORK@", StringComparison.Ordinal));

        var after = Hashes(work, w);
        var changed = after.Where(kv => !before.TryGetValue(kv.Key, out var h) || h.Raw != kv.Value.Raw)
            .Select(kv => kv.Value.Normalised + "  " + kv.Key).Order(StringComparer.Ordinal).ToList();
        var expected = ReadText(Path.Combine(caseDir, "outputs.txt"))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
        expected.AddRange(CopiedBlorb(stdout, w, blorbExtension, before, after));
        expected.Sort(StringComparer.Ordinal);
        Assert.Equal(expected, changed);
    }

    /// <summary>
    /// The Blorb file which Quiddity's inblorb copies where it says it should be copied
    /// ("Copy blorb to: [[...]]"), as the Inform application would after upstream's run: in
    /// the form of <c>outputs.txt</c>, unless the same file was already there, or its name is
    /// not a legal filename here (when the copy is not made).
    /// </summary>
    private static IEnumerable<string> CopiedBlorb(string stdout, string w, string blorbExtension,
        Dictionary<string, (string Raw, string Normalised)> before, Dictionary<string, (string Raw, string Normalised)> after)
    {
        const string prefix = "Copy blorb to: [[";
        foreach (var line in stdout.Split('\n'))
        {
            if (!line.StartsWith(prefix, StringComparison.Ordinal) || !line.EndsWith("]]", StringComparison.Ordinal)) continue;
            var to = "./" + line[prefix.Length..^2][(w.Length + 1)..];
            // A title such as "Awkward & <Difficult>" makes no legal filename on Windows.
            if (Path.GetFileName(to).IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) continue;
            var blorb = after["./Example.inform/Build/output." + blorbExtension].Raw;
            if (before.TryGetValue(to, out var was) && was.Raw == blorb) continue;
            yield return blorb + "  " + to;
        }
    }

    /// <summary>
    /// Upstream's blessed console output (<c>_Console_Ideal</c>), made on macOS with
    /// standard error ahead of standard output, as the recipe's <c>&gt;$CA 2&gt;&amp;1</c>
    /// gives when standard output is buffered, and with intest's workspace as the work
    /// folder, also matches the recorded output of the upstream cases.
    /// </summary>
    [Theory]
    [InlineData("Audiovisual")]
    [InlineData("Awkward")]
    [InlineData("Fancy")]
    [InlineData("Fancy-Z")]
    [InlineData("Plain")]
    [InlineData("Plain-Z")]
    public void MatchesBlessedConsole(string name)
    {
        var ideal = ReadText(Path.Combine(RepositoryRoot, "tests", "GoldenMaster", "inblorb", "Test Cases", "_Console_Ideal", name + ".txt"))
            .Replace("/Users/gnelson/Natural Inform/intest/Workspace/T0", "@WORK@", StringComparison.Ordinal);
        var caseDir = Path.Combine(Cases, name);
        Assert.Equal(ideal, ReadText(Path.Combine(caseDir, "stderr.txt")) + ReadText(Path.Combine(caseDir, "stdout.txt")));
    }

    [Fact]
    public void Version()
    {
        var (exit, stdout, _) = Run(["-version"]);
        Assert.Equal(0, exit);
        Assert.Equal("inblorb version 4.1 'Duralumin'\n", stdout);
    }

    /// <summary>Extracts a case's input into its work folder, pointing its blurb file there.</summary>
    private static void Stage(string caseDir, string work, string name)
    {
        if (Directory.Exists(work)) Directory.Delete(work, true);
        Directory.CreateDirectory(work);
        ZipFile.ExtractToDirectory(Path.Combine(caseDir, "input.zip"), work);
        var blurb = Path.Combine(work, "Example.inform", "Release.blurb");
        var text = ReadText(blurb).Replace(ReferenceWorkPrefix + name, Slashed(work), StringComparison.Ordinal);
        File.WriteAllBytes(blurb, Encoding.UTF8.GetBytes(text));
    }

    /// <summary>
    /// The SHA-256 of each file in the work folder, by its path as <c>find .</c> writes it;
    /// for text files, also with the work folder's path replaced, as <c>capture.sh</c> does.
    /// </summary>
    private static Dictionary<string, (string Raw, string Normalised)> Hashes(string work, string? w)
    {
        var result = new Dictionary<string, (string, string)>(StringComparer.Ordinal);
        foreach (var file in Directory.GetFiles(work, "*", SearchOption.AllDirectories))
        {
            var key = "./" + Slashed(Path.GetRelativePath(work, file));
            var bytes = File.ReadAllBytes(file);
            var raw = Convert.ToHexStringLower(SHA256.HashData(bytes));
            var normalised = raw;
            if (w is not null && TextExtensions.Any(e => file.EndsWith(e, StringComparison.Ordinal)))
                normalised = Convert.ToHexStringLower(SHA256.HashData(Replace(bytes, Encoding.UTF8.GetBytes(w), "@WORK@"u8.ToArray())));
            result[key] = (raw, normalised);
        }
        return result;
    }

    private static byte[] Replace(byte[] data, byte[] from, byte[] to)
    {
        var output = new List<byte>(data.Length);
        for (var i = 0; i < data.Length;)
        {
            if (i + from.Length <= data.Length && data.AsSpan(i, from.Length).SequenceEqual(from))
            {
                output.AddRange(to);
                i += from.Length;
            }
            else
            {
                output.Add(data[i++]);
            }
        }
        return [.. output];
    }

    /// <summary>Runs the tool from the staged root, as upstream's recipe runs it from the Inform repository.</summary>
    private static (int Exit, string Stdout, string Stderr) Run(string[] args)
    {
        var stdout = Streams.NewInMemory();
        var stderr = Streams.NewInMemory();
        var f = new FoundationModule(stdout, stderr, InblorbTool.InblorbTool.Identity) { PlatformName = "linux" };
        var saved = Environment.CurrentDirectory;
        int code;
        try
        {
            Environment.CurrentDirectory = Root.Value;
            code = InblorbTool.InblorbTool.Run(f, args);
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        return (code, Encoding.UTF8.GetString(Streams.AsUtf8String(stdout)), Encoding.UTF8.GetString(Streams.AsUtf8String(stderr)));
    }

    /// <summary>A temporary root holding the parts of <c>inform7/Internal</c> which inblorb reads.</summary>
    private static string StageRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "quiddity-inblorb-" + Guid.NewGuid().ToString("N"));
        foreach (var part in new[] { "HTML", "Templates", "Miscellany" })
            CopyDirectory(Path.Combine(RepositoryRoot, "upstream", "Internal", part), Path.Combine(root, "inform7", "Internal", part));
        return root;
    }

    private static void CopyDirectory(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from)) CopyDirectory(dir, Path.Combine(to, Path.GetFileName(dir)));
    }

    private static string Slashed(string path) => path.Replace('\\', '/');

    private static string ReadText(string path) => Encoding.UTF8.GetString(File.ReadAllBytes(path));

    /// <summary>
    /// The repository's root: above the test binaries, or else above this source file (when
    /// the binaries are built elsewhere).
    /// </summary>
    private static string FindRepositoryRoot([System.Runtime.CompilerServices.CallerFilePath] string source = "")
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Path.GetDirectoryName(source) ?? "" })
            for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                    return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
