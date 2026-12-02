using System.Text;
using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Arch.Tests;

/// <summary>
/// Runs upstream's <c>arch-test</c> cases (copied into <c>tests/GoldenMaster/arch-test</c>)
/// with <c>-test-CASE</c>, as upstream's recipe does, and compares the output with the
/// blessed results byte for byte.
/// </summary>
public sealed class ArchTestCases
{
    private static readonly string CasesDirectory = Path.Combine(GoldenMaster.Root, "arch-test", "Test Cases");

    [Fact]
    public void CompatibilityMatchesBlessedOutput()
    {
        // Upstream's recipe sends standard output and standard error to the same file.
        var output = Streams.NewInMemory();
        var foundation = new FoundationModule(output, output, new ToolIdentity("arch-test", "arch-test", "", "", ""));
        var arch = new ArchModule(foundation);
        new ArchUnitTests(foundation, arch).TestCompatibility(foundation.StdOut);

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(CasesDirectory, "_Results_Ideal", "compatibility.txt")));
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
