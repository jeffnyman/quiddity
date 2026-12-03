using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Inflections.Tests;

/// <summary>
/// Runs upstream's <c>inflections-test</c> cases (copied into
/// <c>tests/GoldenMaster/inflections-test</c>) as upstream's recipe does, with
/// <c>-test-CASE</c>, and compares the output with the blessed results byte for byte.
/// The declension case reads <c>German.preform</c>, as upstream's <c>Main::load_other</c>
/// does; the others read the tool's <c>Syntax.preform</c>.
/// </summary>
public sealed class InflectionsTestCases
{
    private static readonly string Root = Path.Combine(GoldenMaster.Root, "inflections-test");

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var ideal in Directory.GetFiles(Path.Combine(Root, "Test Cases", "_Results_Ideal"), "*.txt").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileNameWithoutExtension(ideal));
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesBlessedOutput(string name)
    {
        // Upstream's recipe sends standard output and standard error to the same file.
        var output = Streams.NewInMemory();
        var tool = InflectionsTestTool.Start(output);
        tool.Load(Slashed(Path.Combine(Root, name == "declensions" ? "German.preform" : "Syntax.preform")));
        tool.Run(name, Slashed(Path.Combine(Root, "Test Cases", name + ".txt")));

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(Root, "Test Cases", "_Results_Ideal", name + ".txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output));
        Assert.Equal(expected, actual);
    }

    internal static string Slashed(string path) => path.Replace(Path.DirectorySeparatorChar, '/');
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
