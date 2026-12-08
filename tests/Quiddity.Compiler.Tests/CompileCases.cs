using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Runs the test cases of upstream's <c>inform7/Tests/Test Basic</c> and
/// <c>inform7/Tests/Test Cases</c> (in <c>tests/GoldenMaster/inform7</c>) through the
/// compiler in-process, as upstream's <c>Main.delia</c> recipe runs <c>inform7</c>, and
/// compares what it prints and the Inform 6 it generates with the reference build's,
/// recorded in <c>Data/compiles/basic</c> and <c>Data/compiles/cases</c>. Each recording
/// holds the standard output, then <c>--- stderr</c> and the standard error, then
/// <c>--- exit N</c>, then <c>--- auto.inf sha256</c> and the SHA-256 hash of the
/// generated <c>auto.inf</c> (or <c>none</c>). These are made with the 32-bit Inform 6
/// format for every case. Upstream's recipe chooses the format from each case's
/// <c>For:</c> line, so the cases for the Z-machine (16-bit Inform 6) and for C are
/// recorded again in that format in <c>Data/compiles/basic-fmt</c> and
/// <c>Data/compiles/cases-fmt</c>, whose recordings begin with a line
/// <c>--- format F</c>. As upstream's recipe does, the <c>auto.inf</c> of each case for
/// Glulx (the 32-bit sets) or the Z-machine (16-bit) is then compiled by Inform 6, and what
/// it prints and the hash of the story file are compared with the reference's, recorded in
/// <c>Data/stories</c> by <c>tools/inform6/capture-auto.sh</c>. Upstream's recipe goes on to
/// play the story in an interpreter: see <see cref="PlayCases"/>.
/// </summary>
public sealed class CompileCases
{
    private static readonly string Corpus = Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "compiles");

    /// <summary>
    /// The cases expected to pass, listed in <c>Data/compiles-passing.txt</c> as
    /// <c>SET/NAME</c>, where the set is <c>basic</c>, <c>cases</c>, <c>basic-fmt</c> or
    /// <c>cases-fmt</c> (or a share of them: see <see cref="Shards"/>).
    /// </summary>
    public static TheoryData<string> PassingCases()
    {
        var data = new TheoryData<string>();
        foreach (var name in Shards.Select(PassingNames())) data.Add(name);
        if (data.Count == 0) data.Add("");
        return data;
    }

    private static IEnumerable<string> PassingNames() =>
        File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "compiles-passing.txt"))
            .Select(line => line.Trim()).Where(name => name.Length > 0 && !name.StartsWith('#'));

    [Theory]
    [MemberData(nameof(PassingCases))]
    public void MatchesReference(string name)
    {
        if (name.Length == 0) return;
        var (expected, actual, _) = Run(name);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Runs sharing a process may be made at once, each with its own working directory, as
    /// a language server or a program embedding the compiler makes them. Here a spread of
    /// the passing cases (every 40th, less any which builds a test kit) is run all at once,
    /// and each run is compared with its recording. With <c>QUIDDITY_TEST_SHARD</c> set, only
    /// the first shard does this.
    /// </summary>
    [Fact]
    public void ConcurrentRunsMatchReference()
    {
        var shard = Environment.GetEnvironmentVariable(Shards.Variable);
        if (!string.IsNullOrEmpty(shard) && !shard.StartsWith("1/", StringComparison.Ordinal)) return;
        var names = PassingNames().Where((_, i) => i % 40 == 0).Where(name => !TouchesTestKits(name)).ToList();
        var failures = new ConcurrentBag<string>();
        Parallel.ForEach(names, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount / 2) },
            name =>
            {
                var (expected, actual, _) = RunCase(name, "quiddity-compiles");
                if (expected != actual) failures.Add(name + Staging.FirstDifference(expected, actual));
            });
        Assert.True(names.Count > 20, "too few cases: " + names.Count);
        Assert.Empty(failures);
    }

    /// <summary>
    /// Runs every case and writes which pass to <c>compiles-report.txt</c> in the test
    /// output directory, keeping the <c>auto.inf</c> of each case whose code differs in
    /// <c>compiles-failures</c> there. This is slow, and runs only when the environment
    /// variable <c>QUIDDITY_COMPILES_REPORT</c> is set (to a filter on case names, or to
    /// <c>all</c>); it never fails.
    /// </summary>
    [Fact]
    public void Report()
    {
        var filter = Environment.GetEnvironmentVariable("QUIDDITY_COMPILES_REPORT");
        if (filter is null) return;
        var failures = Path.Combine(AppContext.BaseDirectory, "compiles-failures");
        if (Directory.Exists(failures)) Directory.Delete(failures, true);
        Directory.CreateDirectory(failures);
        var report = new StringBuilder();
        var passed = 0;
        var total = 0;
        foreach (var name in AllCases())
        {
            if (filter != "all" && !name.Contains(filter, StringComparison.Ordinal)) continue;
            total++;
            string verdict;
            try
            {
                var (expected, actual, auto) = Run(name);
                if (expected == actual) verdict = "pass";
                else
                {
                    verdict = "differs" + Staging.FirstDifference(expected, actual);
                    if (auto is not null)
                        File.Copy(auto, Path.Combine(failures, name.Replace('/', '-') + ".inf"), true);
                }
            }
            catch (Exception e)
            {
                var frame = (e.StackTrace ?? "").Split('\n')
                    .FirstOrDefault(l => l.Contains("Quiddity.", StringComparison.Ordinal))?.Trim();
                verdict = "throws " + e.GetType().Name + ": " + e.Message.Split('\n')[0] + " | " + frame;
            }
            if (verdict == "pass") passed++;
            report.Append(name).Append('\t').Append(verdict).Append('\n');
        }
        report.Insert(0, $"{passed} of {total} cases pass\n");
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "compiles-report.txt"), report.ToString());
    }

    private static IEnumerable<string> AllCases()
    {
        foreach (var set in new[] { "basic", "cases", "basic-fmt", "cases-fmt" })
            foreach (var file in Directory.GetFiles(Path.Combine(References, set), "*.txt")
                         .Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal))
                yield return set + "/" + file;
    }

    /// <summary>
    /// Kits in the test corpus's extensions (such as <c>TestKit</c>) are built when a case
    /// first needs them, and the compiler then prints "(Building ...)". The reference's
    /// recordings were made in two passes: in the first, each such kit was built by the
    /// case using it; in the second (the <c>-fmt</c> sets), it was already built. So that
    /// the result does not depend on the order cases run in, a case whose recording shows
    /// a kit being built first has that kit's binaries removed, and a case of a
    /// <c>-fmt</c> set first has its first-pass counterpart run, if that built kits.
    /// </summary>
    private static void PrepareTestKits(string set, string caseName, string expected, string root)
    {
        foreach (var kit in KitsBuiltIn(expected)) RemoveTestKitBinaries(kit);
        if (FirstPassBuiltKits(set, caseName)) Run(set[..^"-fmt".Length] + "/" + caseName, root);
    }

    /// <summary>Whether a case of a <c>-fmt</c> set has a first-pass counterpart which built kits.</summary>
    private static bool FirstPassBuiltKits(string set, string caseName)
    {
        if (!set.EndsWith("-fmt", StringComparison.Ordinal)) return false;
        var first = Path.Combine(References, set[..^"-fmt".Length], caseName + ".txt");
        return File.Exists(first) && KitsBuiltIn(Staging.ReadText(first)).Count > 0;
    }

    private static List<string> KitsBuiltIn(string transcript)
    {
        const string prefix = "(Building ";
        var kits = new List<string>();
        foreach (var line in transcript.Split('\n'))
        {
            if (!line.StartsWith(prefix, StringComparison.Ordinal)) continue;
            var end = line.IndexOf(" for architecture", StringComparison.Ordinal);
            if (end > prefix.Length && !kits.Contains(line[prefix.Length..end])) kits.Add(line[prefix.Length..end]);
        }
        return kits;
    }

    private static void RemoveTestKitBinaries(string kit)
    {
        var extensions = Path.Combine(Staging.Root, "inform7", "Tests", "Extensions");
        foreach (var dir in Directory.GetDirectories(extensions, kit, SearchOption.AllDirectories))
            foreach (var file in Directory.GetFiles(dir, "*.interb")) File.Delete(file);
    }

    /// <summary>
    /// The expected and actual transcripts of one case, the actual one ending with the hash
    /// of the <c>auto.inf</c> made; and that file, if one was made.
    /// </summary>
    /// <param name="name">The case, as <c>SET/NAME</c>.</param>
    /// <param name="root">
    /// The folder, in the temporary directory, that the case's project is made in: each test
    /// class that compiles cases has its own, so that classes run in parallel never compile
    /// the same case into the same project, or read a project's Build folder while another
    /// is compiling into it. (Within one class, cases run one at a time.)
    /// </param>
    internal static (string Expected, string Actual, string? Auto) Run(string name, string root = "quiddity-compiles")
    {
        // A case which removes test kits' binaries runs alone (see Staging.TestKitsLock)
        if (!TouchesTestKits(name)) return RunCase(name, root);
        Staging.TestKitsLock.EnterWriteLock();
        try
        {
            return RunCase(name, root);
        }
        finally
        {
            Staging.TestKitsLock.ExitWriteLock();
        }
    }

    /// <summary>Whether a case removes test kits' binaries, so as to see them built (see <see cref="PrepareTestKits"/>).</summary>
    private static bool TouchesTestKits(string name)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var transcript = Staging.ReadText(Path.Combine(References, name[..cut], name[(cut + 1)..] + ".txt"));
        return KitsBuiltIn(transcript).Count > 0 || FirstPassBuiltKits(name[..cut], name[(cut + 1)..]);
    }

    private static (string Expected, string Actual, string? Auto) RunCase(string name, string root)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var set = name[..cut];
        var caseName = name[(cut + 1)..];
        var expected = Staging.ReadText(Path.Combine(References, set, caseName + ".txt"));
        string? format = null;
        const string formatLine = "--- format ";
        if (expected.StartsWith(formatLine, StringComparison.Ordinal))
        {
            var end = expected.IndexOf('\n', StringComparison.Ordinal);
            format = expected[formatLine.Length..end];
            expected = expected[(end + 1)..];
        }
        PrepareTestKits(set, caseName, expected, root);
        var directory = set.StartsWith("basic", StringComparison.Ordinal) ? "Test Basic" : "Test Cases";
        var (source, basic) = Staging.SourceOf(Staging.ReadText(Path.Combine(Corpus, directory, caseName + ".txt")));
        var project = Staging.MakeProject(Path.Combine(Path.GetTempPath(), root, set, caseName), source);
        var args = new List<string>();
        if (basic) args.Add("-basic");
        var options = Staging.CommonOptions();
        if (format is not null) options[0] = "-format=" + format;
        args.AddRange(options);
        args.AddRange(["-project", Staging.Slashed(project)]);
        var actual = Staging.RunCompiler(args);
        var auto = Path.Combine(project, "Build", "auto.inf");
        var hash = File.Exists(auto) ? Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(auto))) : "none";
        actual += "--- auto.inf sha256 " + hash + "\n";
        var story = Path.Combine(References, "..", "stories", set, caseName + ".txt");
        if (File.Exists(auto) && File.Exists(story))
        {
            expected += "--- inform6\n" + Staging.ReadText(story);
            actual += "--- inform6\n" + RunInform6(Path.Combine(project, "Build"), format is null || format.Contains("/32", StringComparison.Ordinal));
        }
        return (expected, actual, File.Exists(auto) ? auto : null);
    }

    /// <summary>
    /// The time the reference's Inform 6 was run with (2025-01-01 00:00:00 UTC), through a
    /// shim replacing C's <c>time()</c>; it sets the serial number of the story file.
    /// </summary>
    private const long Inform6Time = 1735689600;

    /// <summary>
    /// Runs Inform 6 on the <c>auto.inf</c> in <paramref name="build"/>, as upstream's
    /// <c>Main.delia</c> recipe does (<c>-E2SDwG</c> for Glulx, <c>-E2SDwv8</c> for the
    /// Z-machine), and returns what it prints, its exit code and the hash of the story file,
    /// in the form of the recordings in <c>Data/stories</c>.
    /// </summary>
    internal static string RunInform6(string build, bool glulx)
    {
        var ext = glulx ? "ulx" : "z8";
        var storyFile = Path.Combine(build, "output." + ext);
        if (File.Exists(storyFile)) File.Delete(storyFile);
        var output = new MemoryStream();
        var code = 0;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var compiler = new Quiddity.Inform6.Inform6Compiler(output, output)
                {
                    WorkingDirectory = build,
                    Time = () => Inform6Time,
                    LocalOffset = _ => 0,
                };
                code = compiler.Run([glulx ? "-E2SDwG" : "-E2SDwv8", "auto.inf", "output." + ext]);
            }
            catch (Exception e)
            {
                failure = e;
            }
        }, 256 * 1024 * 1024);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new InvalidOperationException("inform6 failed", failure);
        var hash = File.Exists(storyFile) ? Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(storyFile))) : "none";
        return Encoding.Latin1.GetString(output.ToArray()) + "--- exit " + code + "\n--- story sha256 " + hash + "\n";
    }
}
