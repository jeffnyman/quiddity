using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Kinds.Tests;

/// <summary>
/// Runs upstream's <c>kinds-test</c> cases (copied into <c>tests/GoldenMaster/kinds-test</c>)
/// as upstream's recipe does: <c>-load</c> of BasicInformKit's Neptune files <c>Macros</c>,
/// <c>Protocols</c>, <c>Core</c> and <c>Punctuation</c>, then <c>-interpret CASE</c>; and
/// compares the output with the blessed results byte for byte.
/// </summary>
public sealed class KindsTestCases
{
    private static readonly string Root = Path.Combine(GoldenMaster.Root, "kinds-test");

    /// <summary>The Neptune files of upstream's recipe, from the snapshot's BasicInformKit.</summary>
    internal static readonly string[] RecipeNeptuneFiles =
        ["Macros.neptune", "Protocols.neptune", "Core.neptune", "Punctuation.neptune"];

    internal static readonly string BasicInformKitKinds = Path.Combine(GoldenMaster.RepositoryRoot, "upstream", "Internal",
        "Extensions", "Graham Nelson", "Basic Inform.i7xd", "Materials", "Inter", "BasicInformKit", "kinds");

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var ideal in Directory.GetFiles(Path.Combine(Root, "Test Cases", "_Results_Ideal"), "*.txt").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileNameWithoutExtension(ideal));
        return data;
    }

    internal static string Slashed(string path) => path.Replace(Path.DirectorySeparatorChar, '/');

    /// <summary>
    /// Upstream's recipe sends standard output and standard error to the same file. Standard
    /// error is unbuffered, but standard output, writing to a file, is buffered until the tool
    /// exits, so the file holds all of standard error and then all of standard output.
    /// </summary>
    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesBlessedOutput(string name)
    {
        var stdOut = Streams.NewInMemory();
        var stdErr = Streams.NewInMemory();
        var tool = KindsTestTool.Start(stdOut, stdErr);
        tool.Load(Slashed(Path.Combine(Root, "Syntax.preform")));
        foreach (var file in RecipeNeptuneFiles)
            tool.Respond(KindsTestTool.LoadClsw, Slashed(Path.Combine(BasicInformKitKinds, file)));
        tool.Respond(KindsTestTool.InterpretClsw, Slashed(Path.Combine(Root, "Test Cases", name + ".txt")));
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
