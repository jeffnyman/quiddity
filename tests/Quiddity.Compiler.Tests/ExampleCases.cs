using System.Security.Cryptography;
using System.Text;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Runs the examples of Inform's documentation (upstream's
/// <c>resources/Documentation/Examples</c>, in <c>tests/GoldenMaster/documentation/Examples</c>)
/// through the compiler in-process, as upstream's <c>inform7.intest</c> runs them with the
/// <c>Main.delia</c> recipe: the story's source is extracted from the example as
/// <c>intest</c> extracts it (<see cref="ExampleExtractor"/>), and compiled in the format
/// the example's <c>For:</c> asks for (32-bit Inform 6 if it gives none). What the
/// compiler prints and the code it generates are compared with the reference build's,
/// recorded in <c>Data/examples</c>. Each recording begins with <c>--- format F</c> and
/// <c>--- story.ni sha256 H</c>, the hash of the source extracted by upstream's
/// <c>intest -source</c>, then holds the transcript as in <see cref="CompileCases"/>.
/// An example which is not a test case (its <c>For:</c> is <c>Untestable</c>) is
/// recorded as <c>--- untestable ...</c>, and only its (empty) extraction is checked.
/// </summary>
public sealed class ExampleCases
{
    private static readonly string Corpus =
        Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "documentation", "Examples");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "examples");

    /// <summary>
    /// The examples expected to pass, listed in <c>Data/examples-passing.txt</c> (or a share
    /// of them: see <see cref="Shards"/>).
    /// </summary>
    public static TheoryData<string> PassingCases()
    {
        var data = new TheoryData<string>();
        var names = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "examples-passing.txt"))
            .Select(line => line.Trim()).Where(name => name.Length > 0 && !name.StartsWith('#'));
        foreach (var name in Shards.Select(names)) data.Add(name);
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
    /// Runs every example and writes which pass to <c>examples-report.txt</c> in the test
    /// output directory, keeping the <c>auto.inf</c> of each whose code differs in
    /// <c>examples-failures</c> there. Runs only when the environment variable
    /// <c>QUIDDITY_EXAMPLES_REPORT</c> is set (to a filter on names, or to <c>all</c>);
    /// it never fails.
    /// </summary>
    [Fact]
    public void Report()
    {
        var filter = Environment.GetEnvironmentVariable("QUIDDITY_EXAMPLES_REPORT");
        if (filter is null) return;
        var failures = Path.Combine(AppContext.BaseDirectory, "examples-failures");
        if (Directory.Exists(failures)) Directory.Delete(failures, true);
        Directory.CreateDirectory(failures);
        var report = new StringBuilder();
        var passed = 0;
        var total = 0;
        foreach (var name in Directory.GetFiles(References, "*.txt").Select(Path.GetFileNameWithoutExtension)
                     .Order(StringComparer.Ordinal))
        {
            if (filter != "all" && !name!.Contains(filter, StringComparison.Ordinal)) continue;
            total++;
            string verdict;
            try
            {
                var (expected, actual, auto) = Run(name!);
                if (expected == actual) verdict = "pass";
                else
                {
                    verdict = "differs" + Staging.FirstDifference(expected, actual);
                    if (auto is not null) File.Copy(auto, Path.Combine(failures, name + ".inf"), true);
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
        report.Insert(0, $"{passed} of {total} examples pass\n");
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "examples-report.txt"), report.ToString());
    }

    /// <summary>
    /// The format upstream's recipe compiles an example to: from <c>$FOR</c>, which is
    /// the value of the test case's last <c>For</c> pair, or <c>Glulx</c> by default.
    /// </summary>
    public static string FormatFor(List<(string Key, string Value)> pairs)
    {
        var forValue = "Glulx";
        foreach (var (key, value) in pairs)
            if (key.Equals("For", StringComparison.OrdinalIgnoreCase)) forValue = value;
        return forValue switch
        {
            "C" => "C",
            "Glulx" => "Inform6/32/no-orig-source-directives",
            "Z-Machine" => "Inform6/16/no-orig-source-directives",
            _ => forValue,
        };
    }

    /// <summary>
    /// The expected and actual transcripts of one example, each beginning with the format
    /// and the hash of the extracted source; and the <c>auto.inf</c> made, if any.
    /// </summary>
    /// <summary>
    /// Compiles an example as <see cref="MatchesReference"/> does, in a project under the
    /// temporary directory's <paramref name="root"/>, and returns its recording, what was
    /// printed in that form, and the <c>auto.inf</c> made, if one was.
    /// </summary>
    internal static (string Expected, string Actual, string? Auto) Run(string name, string root = "quiddity-examples")
    {
        var expected = Staging.ReadText(Path.Combine(References, name + ".txt"));
        var (source, pairs) = ExampleExtractor.Extract(File.ReadAllBytes(Path.Combine(Corpus, name + ".txt")));
        // intest extracts only from test cases: an example which is not one (such as one whose
        // first paste is not a quoted title) yields nothing.
        if (pairs is null) source = [];
        var sourceHash = Convert.ToHexStringLower(SHA256.HashData(source));
        if (expected.StartsWith("--- untestable", StringComparison.Ordinal))
        {
            var verdict = pairs is null ? expected[..expected.IndexOf('\n', StringComparison.Ordinal)] : "--- a test case";
            return (expected, verdict + "\n--- story.ni sha256 " + sourceHash + "\n", null);
        }
        if (pairs is null) return (expected, "--- not a test case\n", null);
        var format = FormatFor(pairs);
        var project = Staging.MakeProject(Path.Combine(Path.GetTempPath(), root, name),
            Encoding.UTF8.GetString(source));
        var options = Staging.CommonOptions();
        options[0] = "-format=" + format;
        var args = new List<string>(options) { "-project", Staging.Slashed(project) };
        var actual = "--- format " + format + "\n--- story.ni sha256 " + sourceHash + "\n" + Staging.RunCompiler(args);
        var auto = Path.Combine(project, "Build", "auto.inf");
        var hash = File.Exists(auto) ? Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(auto))) : "none";
        actual += "--- auto.inf sha256 " + hash + "\n";
        return (expected, actual, File.Exists(auto) ? auto : null);
    }
}
