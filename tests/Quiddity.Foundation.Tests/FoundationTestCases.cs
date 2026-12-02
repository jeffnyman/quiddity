using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// Runs upstream's <c>foundation-test</c> cases (copied into
/// <c>tests/GoldenMaster/foundation-test</c>) and compares the output with the
/// blessed results, byte for byte, as upstream's test recipe does.
/// </summary>
public sealed class FoundationTestCases
{
    private static readonly string CasesDirectory =
        Path.Combine(GoldenMaster.Root, "foundation-test", "Test Cases");

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var ideal in Directory.GetFiles(CasesDirectory, "*--I.txt").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileName(ideal)[..^"--I.txt".Length]);
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesBlessedOutput(string name)
    {
        // Upstream's recipe sends standard output and standard error to the same file.
        var output = Streams.NewInMemory();
        var foundation = new FoundationModule(output, output);
        var caseFile = File.ReadAllBytes(Path.Combine(CasesDirectory, name + ".txt"));

        new FoundationUnitTests(foundation).Run(name, caseFile);

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(CasesDirectory, name + "--I.txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output));
        Assert.Equal(expected, actual);
    }
}

/// <summary>
/// Runs upstream's Markdown cases (copied into <c>tests/GoldenMaster/foundation-test/Markdown Cases</c>)
/// through the Markdown test driver, comparing with the blessed results byte for byte.
/// </summary>
public sealed class MarkdownTestCases
{
    private static readonly string CasesDirectory =
        Path.Combine(GoldenMaster.Root, "foundation-test", "Markdown Cases");

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var ideal in Directory.GetFiles(CasesDirectory, "*--I.txt").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileName(ideal)[..^"--I.txt".Length]);
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesBlessedOutput(string name)
    {
        var output = Streams.NewInMemory();
        var foundation = new FoundationModule(output, output, new ToolIdentity("foundation-test", "foundation-test", "", "", ""));
        var caseFile = File.ReadAllBytes(Path.Combine(CasesDirectory, name + ".txt"));

        new MarkdownUnitTests(foundation).Run(caseFile);

        // Where the reference build's output differs from upstream's blessed output (upstream
        // fails its own test there), parity means matching the reference build: see the README.
        var reference = Path.Combine(CasesDirectory, name + "--reference.txt");
        var ideal = File.Exists(reference) ? reference : Path.Combine(CasesDirectory, name + "--I.txt");
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(ideal));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output));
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
