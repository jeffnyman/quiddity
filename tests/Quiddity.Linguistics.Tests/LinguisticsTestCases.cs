using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Linguistics.Tests;

/// <summary>
/// Runs upstream's <c>linguistics-test</c> cases (copied into <c>tests/GoldenMaster/linguistics-test</c>)
/// as upstream's recipes do, and compares the output with the blessed results byte for byte:
/// the cases in <c>Test Cases</c> with <c>-test-CASE</c>, and those in <c>Test Diagrams</c>
/// with <c>-vocabulary</c>, then <c>-diagram</c>, or <c>-raw</c>, <c>-trace</c>,
/// <c>-viability</c> or <c>-surgery</c> according to the end of the case's name.
/// </summary>
public sealed class LinguisticsTestCases
{
    private static readonly string Root = Path.Combine(GoldenMaster.Root, "linguistics-test");

    private static TheoryData<string> CasesIn(string folder)
    {
        var data = new TheoryData<string>();
        foreach (var ideal in Directory.GetFiles(Path.Combine(Root, folder, "_Results_Ideal"), "*.txt").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileNameWithoutExtension(ideal));
        return data;
    }

    public static TheoryData<string> Cases() => CasesIn("Test Cases");

    public static TheoryData<string> Diagrams() => CasesIn("Test Diagrams");

    private static string Slashed(string path) => path.Replace(Path.DirectorySeparatorChar, '/');

    /// <summary>
    /// Upstream's recipe sends standard output and standard error to the same file. Standard
    /// error is unbuffered, but standard output, writing to a file, is buffered until the tool
    /// exits, so the file holds all of standard error and then all of standard output.
    /// </summary>
    private static void Check(string folder, string name, Action<LinguisticsTestTool> run)
    {
        var stdOut = Streams.NewInMemory();
        var stdErr = Streams.NewInMemory();
        var tool = LinguisticsTestTool.Start(stdOut, stdErr);
        tool.Load(Slashed(Path.Combine(Root, "Syntax.preform")));
        run(tool);
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(Root, folder, "_Results_Ideal", name + ".txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(stdErr)) + Encoding.UTF8.GetString(Streams.AsUtf8String(stdOut));
        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesBlessedOutput(string name) =>
        Check("Test Cases", name, tool =>
        {
            var arg = Slashed(Path.Combine(Root, "Test Cases", name + ".txt"));
            switch (name)
            {
                case "articles": tool.Respond(LinguisticsTestTool.TestArticles, arg); break;
                case "pronouns": tool.Respond(LinguisticsTestTool.TestPronouns, arg); break;
                default: throw new ArgumentException("no such test: " + name, nameof(name));
            }
        });

    [Theory]
    [MemberData(nameof(Diagrams))]
    public void MatchesBlessedDiagrams(string name) =>
        Check("Test Diagrams", name, tool =>
        {
            var mode = LinguisticsTestTool.TestDiagrams;
            if (name.EndsWith("-raw", StringComparison.Ordinal)) mode = LinguisticsTestTool.RawDiagrams;
            if (name.EndsWith("-trace", StringComparison.Ordinal)) mode = LinguisticsTestTool.TraceDiagrams;
            if (name.EndsWith("-viability", StringComparison.Ordinal)) mode = LinguisticsTestTool.ViabilityDiagrams;
            if (name.EndsWith("-surgery", StringComparison.Ordinal)) mode = LinguisticsTestTool.Surgery;
            tool.Respond(LinguisticsTestTool.Vocabulary, Slashed(Path.Combine(Root, "vocabulary.txt")));
            tool.Respond(mode, Slashed(Path.Combine(Root, "Test Diagrams", name + ".txt")));
        });
}

/// <summary>Locates the reference corpus in the repository.</summary>
internal static class GoldenMaster
{
    public static string RepositoryRoot { get; } = FindRepositoryRoot();

    public static string Root { get; } = Path.Combine(RepositoryRoot, "tests", "GoldenMaster");

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
