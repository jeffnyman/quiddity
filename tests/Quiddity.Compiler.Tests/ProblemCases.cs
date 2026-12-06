using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Runs the problem test cases of upstream's <c>inform7/Tests/Test Problems</c>
/// (<c>tests/GoldenMaster/inform7/Test Problems</c>) through the compiler in-process, as
/// upstream's <c>Main.delia</c> recipe runs <c>inform7</c>, and compares standard output,
/// standard error and the exit code with those of the reference build's <c>inform7</c>,
/// recorded in <c>Data/problems</c>. Each recording holds the standard output, then
/// <c>--- stderr</c> and the standard error, then <c>--- exit N</c>, then
/// <c>--- last phase</c> and the last phase of compilation the reference build reached
/// (empty if it stopped before compilation began).
/// </summary>
public sealed class ProblemCases
{
    private static readonly string RepositoryRoot = Staging.RepositoryRoot;

    private static readonly string CasesDirectory =
        Path.Combine(RepositoryRoot, "tests", "GoldenMaster", "inform7", "Test Problems");

    private static readonly string ReferenceDirectory = Path.Combine(AppContext.BaseDirectory, "Data", "problems");

    /// <summary>The cases expected to pass, listed in <c>Data/problems-passing.txt</c>.</summary>
    public static TheoryData<string> PassingCases()
    {
        var data = new TheoryData<string>();
        var names = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "problems-passing.txt"))
            .Select(line => line.Trim())
            .Where(name => name.Length > 0 && !name.StartsWith('#'));
        foreach (var name in Shards.Select(names)) data.Add(name);
        // A theory must have data: while no case passes, it has one which does nothing.
        if (data.Count == 0) data.Add("");
        return data;
    }

    [Theory]
    [MemberData(nameof(PassingCases))]
    public void MatchesReference(string name)
    {
        if (name.Length == 0) return;
        var issued = new List<Problems.IssuedProblem>();
        var (expected, actual) = Run(name, cm => cm.ProblemIssued = issued.Add);
        Assert.Equal(expected, actual);
        CheckIssued(actual, issued);
    }

    /// <summary>
    /// The problems reported as they are issued (Quiddity's own: see <c>CHANGES-FROM-UPSTREAM.md</c>)
    /// agree with what was printed: there is one for each problem printed, each one's text
    /// is there, apart from its spacing (the console wraps lines, and drops paragraph
    /// breaks), and their sigils are among those which the run echoes, as
    /// <c>Problem__ PM_...</c>, in the same order. (A sigil can be echoed and the problem
    /// then not issued, as a duplicate.)
    /// </summary>
    private static void CheckIssued(string printed, List<Problems.IssuedProblem> issued)
    {
        var lines = printed.Split('\n');
        var console = WithoutSpacing(printed);
        foreach (var problem in issued)
        {
            Assert.Contains(WithoutSpacing(problem.Text), console, StringComparison.Ordinal);
            Assert.All(problem.References, r => Assert.True(r.Line > 0, problem.Text));
            if (problem.Continues) Assert.Null(problem.Sigil);
        }
        var begun = issued.Where(p => !p.Continues).ToList();
        Assert.Equal(lines.Count(l => l.TrimStart().StartsWith(">--> ", StringComparison.Ordinal)), begun.Count);
        using var echoed = lines
            .Where(l => l.StartsWith("Problem__ ", StringComparison.Ordinal) || l.StartsWith("Warning__ ", StringComparison.Ordinal))
            .Select(l => l[10..])
            .GetEnumerator();
        foreach (var problem in begun.Where(p => p.Sigil is not null))
        {
            var found = false;
            while (!found && echoed.MoveNext()) found = echoed.Current == problem.Sigil;
            Assert.True(found, "sigil not echoed in order: " + problem.Sigil);
        }
    }

    private static string WithoutSpacing(string text) => string.Concat(text.Where(c => c is not (' ' or '\n')));

    /// <summary>
    /// Runs every case and writes which pass to <c>problems-report.txt</c> in the test
    /// output directory. This is slow, and runs only when the environment variable
    /// <c>QUIDDITY_PROBLEMS_REPORT</c> is set; it never fails.
    /// </summary>
    [Fact]
    public void Report()
    {
        if (Environment.GetEnvironmentVariable("QUIDDITY_PROBLEMS_REPORT") is null) return;
        var report = new StringBuilder();
        var passed = 0;
        var all = Directory.GetFiles(ReferenceDirectory, "*.txt").Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal);
        foreach (var name in all)
        {
            string verdict;
            try
            {
                var (expected, actual) = Run(name!);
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
        report.Insert(0, $"{passed} cases pass\n");
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "problems-report.txt"), report.ToString());
    }

    /// <summary>The first line at which two transcripts differ, for the report.</summary>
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

    /// <summary>The expected and actual transcripts of one case, in the recording's format (less the last phase).</summary>
    private static (string Expected, string Actual) Run(string name, Action<CompilerModule>? configure = null)
    {
        var reference = ReadText(Path.Combine(ReferenceDirectory, name + ".txt"));
        var expected = reference[..reference.IndexOf("--- last phase\n", StringComparison.Ordinal)];

        var (source, basic) = Staging.SourceOf(ReadText(Path.Combine(CasesDirectory, name + ".txt")));
        var project = Staging.MakeProject(Path.Combine(Path.GetTempPath(), "quiddity-problems", name), source);
        var args = new List<string>();
        if (basic) args.Add("-basic");
        args.AddRange(Staging.CommonOptions());
        args.AddRange(["-require-problem", name, "-project", Slashed(project)]);
        var actual = Staging.RunCompiler(args, configure);
        return (expected, actual);
    }

    private static string Slashed(string path) => Staging.Slashed(path);

    private static string ReadText(string path) => Staging.ReadText(path);
}
