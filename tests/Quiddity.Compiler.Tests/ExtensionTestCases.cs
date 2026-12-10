using System.Text;
using Quiddity.Foundation;
using Quiddity.Intest;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Tests an extension's examples and test cases as the Inform apps do, with intest in
/// extension mode, and compares everything with what the reference intest did, recorded
/// by <c>tools/intest/capture-extensions.sh</c> in <c>Data/extension-tests/references</c>:
/// for each scenario of <c>scenarios.txt</c> (a test, bless, rebless or curse of one case or
/// all), what intest printed, its exit code, the results page it wrote for the apps, and
/// every blessed transcript (<c>--I.txt</c>) left in the extension afterward. Each runs on
/// a fresh copy of <c>Sample.materials</c>, with the tools in-process
/// (<see cref="IntestPrograms"/>) and the time fixed as the reference's was.
/// </summary>
public sealed class ExtensionTestCases
{
    private static readonly string Data = Path.Combine(AppContext.BaseDirectory, "Data", "extension-tests");

    private const string Extension = "Extensions/Test Author/Widgets-v1.i7xd";

    public static TheoryData<string> Scenarios()
    {
        var data = new TheoryData<string>();
        foreach (var name in ReadScenarios().Keys) data.Add(name);
        return data;
    }

    private static Dictionary<string, (string Action, string Case)> ReadScenarios()
    {
        var scenarios = new Dictionary<string, (string, string)>(StringComparer.Ordinal);
        foreach (var line in File.ReadAllLines(Path.Combine(Data, "scenarios.txt")))
        {
            if (line.Length == 0 || line[0] == '#') continue;
            var words = line.Split(' ', 3);
            scenarios[words[0]] = (words[1], words[2]);
        }
        return scenarios;
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void MatchesReference(string name)
    {
        var (action, testCase) = ReadScenarios()[name];
        var internalDir = Staging.Internal;
        var root = Path.Combine(Path.GetTempPath(), "quiddity-extension-tests", name);
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        Directory.CreateDirectory(Path.Combine(root, "ws"));
        CopyTree(Path.Combine(Data, "Sample.materials"), Path.Combine(root, "Sample.materials"));
        var w = Staging.Slashed(root);
        try
        {
            var output = Streams.NewInMemory();
            var f = new FoundationModule(output, output, IntestModule.Identity) { PlatformName = "linux" };
            _ = new IntestPrograms(f) { FixedTime = CompilationContext.IntestTime };
            var args = new List<string> { $"{w}/Sample.materials/{Extension}", "-internal", internalDir, "-results", $"{w}/Test.html" };
            foreach (var setting in IntestPrograms.Settings) args.AddRange(["-set", setting]);
            args.AddRange(["-workspace", $"{w}/ws", "-threads=4", action, testCase]);
            var exit = IntestModule.Run(f, args);

            string Normalise(string text) => text.Replace(internalDir, "@INTERNAL").Replace(w, "@ROOT");
            var expected = Path.Combine(Data, "references", name);
            var console = System.Text.RegularExpressions.Regex.Replace(Normalise(Staging.Utf8(output)),
                @"\(time taken [0-9]+:[0-9]+", "(time taken 0:00");
            Assert.Equal(Staging.ReadText(Path.Combine(expected, "console.txt")), console);
            Assert.Equal(File.ReadAllText(Path.Combine(expected, "exit.txt")).Trim(), exit.ToString());

            var results = Path.Combine(root, "Test.html");
            var expectedResults = Path.Combine(expected, "results.html");
            Assert.Equal(File.Exists(expectedResults), File.Exists(results));
            if (File.Exists(results))
            {
                var want = Staging.ReadText(expectedResults);
                var got = Normalise(Staging.ReadText(results));
                Assert.True(want == got, Staging.FirstDifference(want, got));
            }

            var ideals = new StringBuilder();
            var materials = Path.Combine(root, "Sample.materials");
            foreach (var file in Directory.GetFiles(materials, "*--I.txt", SearchOption.AllDirectories)
                .Select(p => Staging.Slashed(Path.GetRelativePath(materials, p)))
                .Order(StringComparer.Ordinal))
            {
                ideals.Append("--- ").Append(file).Append('\n');
                ideals.Append(Staging.ReadText(Path.Combine(materials, file))).Append('\n');
            }
            var wantIdeals = Staging.ReadText(Path.Combine(expected, "ideals.txt"));
            Assert.True(wantIdeals == ideals.ToString(), Staging.FirstDifference(wantIdeals, ideals.ToString()));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>The public API, as a host calls it: tests one example, which passes.</summary>
    [Fact]
    public void TestExtensionReportsOnACase()
    {
        var root = Path.Combine(Path.GetTempPath(), "quiddity-extension-tests", "api-" + Guid.NewGuid().ToString("N"));
        CopyTree(Path.Combine(Data, "Sample.materials"), Path.Combine(root, "Sample.materials"));
        try
        {
            var context = new CompilationContext(new CompilationOptions { InternalDirectory = Staging.Internal });
            var result = context.TestExtension(Path.Combine(root, "Sample.materials", Extension), ExtensionTestAction.Test,
                "Gamma");
            Assert.True(result.Succeeded, result.Output);
            Assert.Contains("[1] Gamma played incorrectly", result.Output);
            Assert.NotNull(result.Report);
            Assert.Contains("Discrepancy on turn 2", result.Report);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static void CopyTree(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from)) CopyTree(dir, Path.Combine(to, Path.GetFileName(dir)));
    }
}
