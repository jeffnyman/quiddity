namespace Quiddity.Supervisor.Tests;

/// <summary>
/// Upstream's <c>inbuild</c> test cases (<c>tests/GoldenMaster/inbuild</c>), run by the
/// recipe in upstream's <c>inbuild/Tests/inbuild.intest</c>: the tool is run with
/// <c>-external inbuild/Tests/Zoo</c> and the case's own arguments, and its output is
/// compared with the blessed output.
/// </summary>
[Collection("Working directory")]
public sealed class InbuildTestCases
{
    private static readonly string Tests = Path.Combine(InbuildRunner.GoldenMaster, "inbuild");

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var file in Directory.GetFiles(Path.Combine(Tests, "Miscellany"), "*.txt").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileNameWithoutExtension(file));
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Miscellany(string name)
    {
        // Upstream's recipe runs from the root of the Inform repository, where the tool
        // finds its resources at inform7/Internal (including the literate notations it
        // needs to read the Zoo's kit) and the Zoo at inbuild/Tests/Zoo.
        var root = Path.Combine(Path.GetTempPath(), "quiddity-inbuild-" + Guid.NewGuid().ToString("N"));
        GenreCases.CopyInternal(root);
        GenreCases.CopyDirectory(Path.Combine(Tests, "Zoo"), Path.Combine(root, "inbuild", "Tests", "Zoo"));
        var caseArgs = InbuildRunner.ReadText(Path.Combine(Tests, "Miscellany", name + ".txt"))
            .Split((char[])[' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries);
        var saved = Environment.CurrentDirectory;
        string output;
        try
        {
            Environment.CurrentDirectory = root;
            (_, output) = InbuildRunner.Run(["-external", "inbuild/Tests/Zoo", .. caseArgs]);
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        Directory.Delete(root, true);

        var expected = InbuildRunner.ReadText(Path.Combine(Tests, "Miscellany", "_Results_Ideal", name + ".txt"));
        Assert.Equal(expected, output);
    }
}
