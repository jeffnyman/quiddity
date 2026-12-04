using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;

namespace Quiddity.Inform6.Tests;

/// <summary>
/// Runs the test cases of upstream's Inform 6 (<c>inform6/Tests/Test Cases</c> and
/// <c>inform6/Tests/Test Errors</c>, in <c>tests/GoldenMaster/inform6</c>) through the
/// compiler in-process, as upstream's <c>inform6.intest</c> recipe runs <c>inform6</c>,
/// and compares what it prints and the story file it writes with the reference build's,
/// recorded in <c>Data/cases</c> and <c>Data/errors</c>. Each recording holds the console
/// output (standard output and standard error together), then <c>--- exit N</c>, then
/// <c>--- story sha256</c> and the SHA-256 hash of the story file (or <c>none</c>).
/// </summary>
/// <remarks>
/// The recipe compiles <c>inform6/Tests/SET/CASE.inf</c> to
/// <c>inform6/Tests/SET/_Story_File_Actual/CASE.z8</c> (or <c>.ulx</c> for a case whose
/// name ends <c>-G</c>, with <c>-G</c>), from the root of the Inform repository, with the
/// options in <c>_Settings/CASE.txt</c> instead where that exists. The reference was
/// recorded that way with C's <c>time</c> fixed at <see cref="FixedTime"/> (UTC), which
/// sets the serial number of a story whose source gives none; the tests stage the corpus
/// at the same relative paths and give the compiler the same time.
/// </remarks>
public sealed class Inform6Cases
{
    /// <summary>The time the reference was recorded with: 2025-01-01 00:00:00 UTC.</summary>
    public const long FixedTime = 1735689600;

    private static readonly string RepositoryRoot = FindRepositoryRoot();

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data");

    private static readonly Lazy<string> StagedRoot = new(Stage);

    private static readonly (string Set, string Directory)[] Sets = [("cases", "Test Cases"), ("errors", "Test Errors")];

    /// <summary>The cases expected to pass, listed in <c>Data/passing.txt</c> as <c>SET/NAME</c>.</summary>
    public static TheoryData<string> PassingCases()
    {
        var data = new TheoryData<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(References, "passing.txt")))
        {
            var name = line.Trim();
            if (name.Length > 0 && !name.StartsWith('#')) data.Add(name);
        }
        if (data.Count == 0) data.Add("");
        return data;
    }

    [Theory]
    [MemberData(nameof(PassingCases))]
    public void MatchesReference(string name)
    {
        if (name.Length == 0) return;
        var (expected, actual) = Run(name);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Runs every case and writes which pass to <c>inform6-report.txt</c> in the test output
    /// directory. This runs only when the environment variable
    /// <c>QUIDDITY_INFORM6_REPORT</c> is set (to a filter on case names, or to <c>all</c>);
    /// it never fails.
    /// </summary>
    [Fact]
    public void Report()
    {
        var filter = Environment.GetEnvironmentVariable("QUIDDITY_INFORM6_REPORT");
        if (filter is null) return;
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
                var (expected, actual) = Run(name);
                verdict = expected == actual ? "pass" : "differs" + FirstDifference(expected, actual);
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
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "inform6-report.txt"), report.ToString());
    }

    private static IEnumerable<string> AllCases()
    {
        foreach (var (set, _) in Sets)
            foreach (var file in Directory.GetFiles(Path.Combine(References, set), "*.txt")
                         .Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal))
                yield return set + "/" + file;
    }

    /// <summary>The expected and actual transcripts of one case.</summary>
    private static (string Expected, string Actual) Run(string name)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var set = name[..cut];
        var caseName = name[(cut + 1)..];
        var directory = Sets.First(s => s.Set == set).Directory;
        var expected = ReadBytesAsText(Path.Combine(References, set, caseName + ".txt"));

        var root = StagedRoot.Value;
        var casePath = "inform6/Tests/" + directory;
        var glulx = caseName.EndsWith("-G", StringComparison.Ordinal);
        var options = new List<string>();
        if (glulx) options.Add("-G");
        var settings = Path.Combine(root, casePath, "_Settings", caseName + ".txt");
        if (File.Exists(settings))
            options = [.. ReadBytesAsText(settings).Split((char[])[' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)];
        Directory.CreateDirectory(Path.Combine(root, casePath, "_Story_File_Actual"));
        var story = casePath + "/_Story_File_Actual/" + caseName + (glulx ? ".ulx" : ".z8");
        var storyFull = Path.Combine(root, story);
        if (File.Exists(storyFull)) File.Delete(storyFull);

        var args = new List<string>(options) { casePath + "/" + caseName + ".inf", story };
        var output = new MemoryStream();
        var code = RunCompiler(root, output, args);

        var actual = new StringBuilder(Encoding.Latin1.GetString(output.ToArray()));
        actual.Append("--- exit ").Append(code).Append('\n');
        actual.Append("--- story sha256 ")
            .Append(File.Exists(storyFull) ? Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(storyFull))) : "none")
            .Append('\n');
        return (expected, actual.ToString());
    }

    /// <summary>
    /// Runs one compilation, with standard output and standard error both written to
    /// <paramref name="output"/>, on a thread with a large stack (upstream's parsing is
    /// recursive).
    /// </summary>
    private static int RunCompiler(string root, Stream output, IReadOnlyList<string> args)
    {
        var code = 0;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var compiler = new Inform6Compiler(output, output)
                {
                    WorkingDirectory = root,
                    Time = () => FixedTime,
                    LocalOffset = _ => 0,
                };
                code = compiler.Run(args);
            }
            catch (Exception e)
            {
                failure = e;
            }
        }, 256 * 1024 * 1024);
        thread.Start();
        thread.Join();
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
        return code;
    }

    /// <summary>
    /// Copies the corpus to a fresh directory, at the paths relative to the root of the Inform
    /// repository that the reference's runs used.
    /// </summary>
    private static string Stage()
    {
        var root = Path.Combine(Path.GetTempPath(), "quiddity-inform6-tests", Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture));
        if (Directory.Exists(root)) Directory.Delete(root, true);
        var corpus = Path.Combine(RepositoryRoot, "tests", "GoldenMaster", "inform6");
        foreach (var dir in new[] { "Test Cases", "Test Errors", "include" })
            CopyTree(Path.Combine(corpus, dir), Path.Combine(root, "inform6", "Tests", dir));
        return root;
    }

    private static string ReadBytesAsText(string path) => Encoding.Latin1.GetString(File.ReadAllBytes(path));

    private static string FirstDifference(string expected, string actual)
    {
        var e = expected.Split('\n');
        var a = actual.Split('\n');
        for (var i = 0; i < Math.Max(e.Length, a.Length); i++)
        {
            var el = i < e.Length ? e[i] : "<end>";
            var al = i < a.Length ? a[i] : "<end>";
            if (el != al) return "\tline " + (i + 1) + "\texpected: " + el + "\tactual: " + al;
        }
        return "";
    }

    private static void CopyTree(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from)) CopyTree(dir, Path.Combine(to, Path.GetFileName(dir)));
    }

    private static string FindRepositoryRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                    return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
