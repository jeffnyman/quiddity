using System.Text;
using Quiddity.Building;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Bytecode.Tests;

/// <summary>
/// Runs upstream's <c>building-test</c> cases (copied into
/// <c>tests/GoldenMaster/building-test</c>) as upstream's recipe does, with
/// <c>-locale console=utf-8 -test CASE</c>, comparing the output with the blessed
/// results byte for byte.
/// </summary>
public sealed class BuildingTestCases
{
    private static readonly string CasesDirectory =
        Path.Combine(FindRepositoryRoot(), "tests", "GoldenMaster", "building-test", "Test Cases");

    [Theory]
    [InlineData("annotations")]
    [InlineData("exp")]
    [InlineData("schemas")]
    public void MatchesBlessedOutput(string name)
    {
        // Upstream's recipe sends standard output and standard error to the same file.
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, new ToolIdentity("building-test", "building-test", "", "", ""));
        f.Locales.SetLocales("console=utf-8");
        _ = new WordsModule(f);
        var m = new BytecodeModule(f);
        var b = new BuildingModule(m, null);
        var schemas = b.Schemas;

        new BuildingUnitTests(f, m, schemas).Run(Filenames.FromText(Str.Literal(Path.Combine(CasesDirectory, name + ".txt"))));

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(CasesDirectory, "_Results_Ideal", name + ".txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output));
        Assert.Equal(expected, actual);
    }

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
