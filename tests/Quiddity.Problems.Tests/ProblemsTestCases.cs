using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Problems.Tests;

/// <summary>
/// Runs upstream's <c>problems-test</c> cases (copied into <c>tests/GoldenMaster/problems-test</c>)
/// as upstream's recipe does, with <c>-test-problems</c>, and compares the output with the
/// blessed results byte for byte.
/// </summary>
public sealed class ProblemsTestCases
{
    private static readonly string Root = Path.Combine(GoldenMaster.Root, "problems-test");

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
        // Standard error is unbuffered, but standard output, writing to a file, is
        // buffered until the tool exits (nothing here fills or flushes the buffer), so
        // the file holds all of standard error and then all of standard output.
        var stdOut = Streams.NewInMemory();
        var stdErr = Streams.NewInMemory();
        var tool = ProblemsTestTool.Start(stdOut, stdErr);
        tool.Load(Path.Combine(Root, "Syntax.preform").Replace(Path.DirectorySeparatorChar, '/'));
        tool.TestProblems(Path.Combine(Root, "Test Cases", name + ".txt").Replace(Path.DirectorySeparatorChar, '/'));

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(Root, "Test Cases", "_Results_Ideal", name + ".txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(stdErr)) + Encoding.UTF8.GetString(Streams.AsUtf8String(stdOut));
        Assert.Equal(expected, actual);
    }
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
