using System.Text.RegularExpressions;

namespace Quiddity.Supervisor.Tests;

/// <summary>
/// Quiddity's own additions to <c>inbuild</c> (see <c>CHANGES-FROM-UPSTREAM.md</c>), which
/// have no reference output: <c>-create</c>, which makes a new project, and the IFIDs
/// it and a build give to projects without one.
/// </summary>
[Collection("Working directory")]
public sealed partial class NewProjectTests
{
    /// <summary>The form of an IFID which Quiddity makes: a version 4 UUID, in capitals.</summary>
    [GeneratedRegex("^[0-9A-F]{8}-[0-9A-F]{4}-4[0-9A-F]{3}-[89AB][0-9A-F]{3}-[0-9A-F]{12}$")]
    private static partial Regex IfidForm();

    [Fact]
    public void NewIfidsAreVersion4UuidsInCapitals()
    {
        var a = ProjectBundleManager.NewIfid();
        var b = ProjectBundleManager.NewIfid();
        Assert.Matches(IfidForm(), a);
        Assert.Matches(IfidForm(), b);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void CreateMakesAProject()
    {
        InTemporaryDirectory(() =>
        {
            var (exit, output) = InbuildRunner.Run("-create", "Lantern Hill.inform");
            Assert.Equal(0, exit);
            var ifid = File.ReadAllText("Lantern Hill.inform/uuid.txt");
            Assert.EndsWith("\n", ifid, StringComparison.Ordinal);
            Assert.Matches(IfidForm(), ifid.TrimEnd('\n'));
            Assert.Equal("\"Lantern Hill\" by \"Anonymous\"\n\nThe Example Location is a room.\n",
                File.ReadAllText("Lantern Hill.inform/Source/story.ni"));
            Assert.Equal(
                $"Gave the project 'Lantern Hill.inform' a new IFID, {ifid.TrimEnd('\n')}, in its 'uuid.txt' file\n" +
                "Created the project 'Lantern Hill.inform': its source text is in 'Lantern Hill.inform/Source/story.ni'\n",
                output);

            // The new project is well formed: inspecting it finds no errors
            (exit, output) = InbuildRunner.Run("-inspect", "-project", "Lantern Hill.inform");
            Assert.Equal(0, exit);
            Assert.DoesNotContain("error", output, StringComparison.Ordinal);
        });
    }

    [Theory]
    [InlineData("Lantern", "inbuild: a project's name must end '.inform', as in 'Hello.inform': 'Lantern'\n")]
    [InlineData(".inform", "inbuild: a project's name must end '.inform', as in 'Hello.inform': '.inform'\n")]
    [InlineData("Existing.inform", "inbuild: there is already something at 'Existing.inform'\n")]
    public void CreateRefuses(string name, string message)
    {
        InTemporaryDirectory(() =>
        {
            Directory.CreateDirectory("Existing.inform");
            var (exit, output) = InbuildRunner.Run("-create", name);
            Assert.Equal(1, exit);
            Assert.Equal(message, output);
            Assert.False(Directory.Exists(name) && name != "Existing.inform");
            Assert.Empty(Directory.GetFileSystemEntries("Existing.inform"));
        });
    }

    private static void InTemporaryDirectory(Action action)
    {
        var directory = Path.Combine(Path.GetTempPath(), "quiddity-new-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var saved = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = directory;
            action();
        }
        finally
        {
            Environment.CurrentDirectory = saved;
            Directory.Delete(directory, true);
        }
    }
}
