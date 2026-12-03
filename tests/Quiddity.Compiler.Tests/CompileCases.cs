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
/// generated <c>auto.inf</c> (or <c>none</c>). Upstream's recipe goes on to compile and
/// run the story, which needs the Inform 6 compiler, not yet ported.
/// </summary>
public sealed class CompileCases
{
    private static readonly string Corpus = Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "compiles");

    /// <summary>The cases expected to pass, listed in <c>Data/compiles-passing.txt</c> as <c>basic/NAME</c> or <c>cases/NAME</c>.</summary>
    public static TheoryData<string> PassingCases()
    {
        var data = new TheoryData<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "compiles-passing.txt")))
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
        var (expected, actual, _) = Run(name);
        Assert.Equal(expected, actual);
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
        foreach (var set in new[] { "basic", "cases" })
            foreach (var file in Directory.GetFiles(Path.Combine(References, set), "*.txt")
                         .Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal))
                yield return set + "/" + file;
    }

    /// <summary>
    /// The expected and actual transcripts of one case, the actual one ending with the hash
    /// of the <c>auto.inf</c> made; and that file, if one was made.
    /// </summary>
    private static (string Expected, string Actual, string? Auto) Run(string name)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var set = name[..cut];
        var caseName = name[(cut + 1)..];
        var expected = Staging.ReadText(Path.Combine(References, set, caseName + ".txt"));
        var directory = set == "basic" ? "Test Basic" : "Test Cases";
        var (source, basic) = Staging.SourceOf(Staging.ReadText(Path.Combine(Corpus, directory, caseName + ".txt")));
        var project = Staging.MakeProject(Path.Combine(Path.GetTempPath(), "quiddity-compiles", set, caseName), source);
        var args = new List<string>();
        if (basic) args.Add("-basic");
        args.AddRange(Staging.CommonOptions());
        args.AddRange(["-project", Staging.Slashed(project)]);
        var actual = Staging.RunCompiler(args);
        var auto = Path.Combine(project, "Build", "auto.inf");
        var hash = File.Exists(auto) ? Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(auto))) : "none";
        actual += "--- auto.inf sha256 " + hash + "\n";
        return (expected, actual, File.Exists(auto) ? auto : null);
    }
}
