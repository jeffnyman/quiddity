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
    private static readonly string RepositoryRoot = FindRepositoryRoot();

    private static readonly string CasesDirectory =
        Path.Combine(RepositoryRoot, "tests", "GoldenMaster", "inform7", "Test Problems");

    private static readonly string ReferenceDirectory = Path.Combine(AppContext.BaseDirectory, "Data", "problems");

    /// <summary>
    /// The resources, staged as upstream's makefile installs them: <c>upstream/Internal</c>
    /// with the grammar file generated for <c>inform7</c> placed in the English Language
    /// bundle (as <c>upstream/stage.sh</c> does).
    /// </summary>
    private static readonly Lazy<string> Internal = new(StageInternal);

    private static string StageInternal()
    {
        var to = Path.Combine(Path.GetTempPath(), "quiddity-internal-" + Environment.ProcessId);
        if (Directory.Exists(to)) Directory.Delete(to, true);
        CopyTree(Path.Combine(RepositoryRoot, "upstream", "Internal"), to);
        File.Copy(Path.Combine(RepositoryRoot, "upstream", "src", "inform7", "Syntax.preform"),
            Path.Combine(to, "Extensions", "Graham Nelson", "English Language.i7xd", "Materials", "Languages", "English",
                "Syntax.preform"));
        BuildKits(to);
        return to;
    }

    /// <summary>
    /// Builds every kit in the staged resources, as upstream's makefile does before any
    /// test is run, so that no case's output includes the building of a kit. A compilation
    /// builds the kits its project needs, for every architecture: a story with dialogue
    /// needs all of them, once for each word size.
    /// </summary>
    private static void BuildKits(string internalPath)
    {
        var project = Path.Combine(Path.GetTempPath(), "quiddity-kits-" + Environment.ProcessId, "Example.inform");
        if (Directory.Exists(project)) Directory.Delete(project, true);
        Directory.CreateDirectory(Path.Combine(project, "Source"));
        Directory.CreateDirectory(Path.Combine(project, "Build"));
        File.WriteAllText(Path.Combine(project, "Source", "story.ni"),
            "The Lab is a room.\n\nSection 1 (dialogue)\n\n(This is the starting beat.)\n\nNarration: \"Hello.\"\n");
        File.WriteAllText(Path.Combine(project, "uuid.txt"), Uuid + "\n");
        foreach (var format in new[] { "-format=Inform6/32", "-format=Inform6/16" })
        {
            var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory(), Cli.InformTool.Identity)
            { PlatformName = "linux" };
            Cli.InformTool.Run(f, [format, "-no-progress", "-fixtime", "-rng", "-internal", Slashed(internalPath),
                "-no-index", "-project", Slashed(project)]);
        }
    }

    private static void CopyTree(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from)) CopyTree(dir, Path.Combine(to, Path.GetFileName(dir)));
    }

    private const string Uuid = "D3A3A3B6-1C51-4E2A-9F0E-6A4C5B7D8E9F";

    /// <summary>The cases expected to pass, listed in <c>Data/problems-passing.txt</c>.</summary>
    public static TheoryData<string> PassingCases()
    {
        var data = new TheoryData<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "problems-passing.txt")))
        {
            var name = line.Trim();
            if (name.Length > 0 && !name.StartsWith('#')) data.Add(name);
        }
        // A theory must have data: while no case passes, it has one which does nothing.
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
    private static (string Expected, string Actual) Run(string name)
    {
        var reference = ReadText(Path.Combine(ReferenceDirectory, name + ".txt"));
        var expected = reference[..reference.IndexOf("--- last phase\n", StringComparison.Ordinal)];

        var caseText = ReadText(Path.Combine(CasesDirectory, name + ".txt"));
        var basic = false;
        var body = new StringBuilder();
        var inBody = false;
        // As awk prints the lines after the first blank one, each ending in a newline.
        var lines = caseText.Split('\n');
        var count = caseText.EndsWith('\n') ? lines.Length - 1 : lines.Length;
        foreach (var line in lines.Take(count))
        {
            if (inBody) body.Append(line).Append('\n');
            else if (line.Length == 0) inBody = true;
            else if (line.StartsWith("Language:", StringComparison.OrdinalIgnoreCase) &&
                line[9..].Trim().Equals("Basic", StringComparison.OrdinalIgnoreCase)) basic = true;
        }
        var source = body.ToString();

        var work = Path.Combine(Path.GetTempPath(), "quiddity-problems", name);
        if (Directory.Exists(work)) Directory.Delete(work, true);
        var project = Path.Combine(work, "Example.inform");
        Directory.CreateDirectory(Path.Combine(project, "Source"));
        Directory.CreateDirectory(Path.Combine(project, "Build"));
        File.WriteAllBytes(Path.Combine(project, "Source", "story.ni"), Encoding.UTF8.GetBytes(source));
        File.WriteAllText(Path.Combine(project, "uuid.txt"), Uuid + "\n");

        var args = new List<string>();
        if (basic) args.Add("-basic");
        args.AddRange([
            "-format=Inform6/32/no-orig-source-directives", "-no-progress", "-no-resource-checking",
            "-fixtime", "-rng", "-sigils",
            "-internal", Slashed(Internal.Value),
            "-external", Slashed(Path.Combine(RepositoryRoot, "tests", "GoldenMaster", "inform7")),
            "-no-index", "-require-problem", name, "-project", Slashed(project),
        ]);
        var stdout = Streams.NewInMemory();
        var stderr = Streams.NewInMemory();
        var f = new FoundationModule(stdout, stderr, Cli.InformTool.Identity) { PlatformName = "linux" };
        var code = Cli.InformTool.Run(f, args);
        var actual = Utf8(stdout) + "--- stderr\n" + Utf8(stderr) + "--- exit " + code + "\n";
        return (expected, actual);
    }

    private static string Utf8(TextStream s) => Encoding.UTF8.GetString(Streams.AsUtf8String(s));

    private static string Slashed(string path) => path.Replace('\\', '/');

    private static string ReadText(string path) => Encoding.UTF8.GetString(File.ReadAllBytes(path));

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
