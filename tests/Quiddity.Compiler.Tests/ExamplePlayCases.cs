using System.Text;
using Quiddity.Ephemeris.ZMachine.Terminal;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Plays the examples of Inform's documentation with Ephemeris, as upstream's
/// <c>Main.delia</c> recipe plays them when <c>intest</c> runs them, and compares what it
/// prints with what the reference interpreters printed, recorded in
/// <c>Data/play/examples</c> by <c>tools/ephemeris/capture-example-play.sh</c>. Each example
/// is compiled in-process as <see cref="ExampleCases"/> compiles it, made into a story file
/// by Inform 6 (as <see cref="CompileCases"/> does), then played with the script the
/// recording names: the example's own <c>CASE--S.txt</c>, or <c>GT.sol</c>, <c>GQ.sol</c>,
/// <c>ZT.sol</c> or <c>ZQ.sol</c> from <c>Internal/Delia</c>. The recordings are those of
/// <see cref="PlayCases"/>: <c>--- vm G</c> or <c>--- vm Z</c>, <c>--- script NAME</c>, the
/// transcript, then a newline and <c>--- exit N</c>. Glulx stories are played by Glulxe and
/// CheapGlk (<c>-u -q</c>), Z-machine stories by <see cref="TerminalRunner"/> (<c>-w
/// 1000</c>) and in a <see cref="PlaySession"/> (see <see cref="SessionTranscripts"/>).
/// </summary>
public sealed class ExamplePlayCases
{
    private static readonly string Examples =
        Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "documentation", "Examples");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "play", "examples");

    private const long FixedTime = 1735689600;

    /// <summary>The examples played by the reference (or a share of them: see <see cref="Shards"/>).</summary>
    public static TheoryData<string> PlayedCases()
    {
        var data = new TheoryData<string>();
        foreach (var name in Shards.Select(PlayedNames())) data.Add(name);
        if (data.Count == 0) data.Add("");
        return data;
    }

    private static IEnumerable<string> PlayedNames()
    {
        if (!Directory.Exists(References)) yield break;
        foreach (var file in Directory.GetFiles(References, "*.txt").Order(StringComparer.Ordinal))
        {
            // Only those played: an example whose story could not be made says "--- no story file"
            var head = File.ReadLines(file).Take(2).ToArray();
            if (head.Length == 2 && head[1].StartsWith("--- script ", StringComparison.Ordinal))
                yield return Path.GetFileNameWithoutExtension(file);
        }
    }

    [Theory]
    [MemberData(nameof(PlayedCases))]
    public void MatchesReference(string name)
    {
        if (name.Length == 0) return;
        var expected = Encoding.Latin1.GetString(File.ReadAllBytes(Path.Combine(References, name + ".txt")));
        var lines = expected.Split('\n');
        var glulx = lines[0] == "--- vm G";
        var scriptName = lines[1]["--- script ".Length..];

        var (_, _, auto) = ExampleCases.Run(name, "quiddity-example-plays");
        Assert.NotNull(auto);
        var build = Path.GetDirectoryName(auto)!;
        CompileCases.RunInform6(build, glulx);
        var story = Path.Combine(build, glulx ? "output.ulx" : "output.z8");
        Assert.True(File.Exists(story), "Inform 6 made no story file");

        var script = File.ReadAllBytes(scriptName.EndsWith("--S.txt", StringComparison.Ordinal)
            ? Path.Combine(Examples, scriptName)
            : Path.Combine(Staging.Internal, "Delia", scriptName));
        if (glulx)
        {
            var (transcript, code) = PlayCases.RunGlulxe(build, ["-u", "-q", "output.ulx"], script);
            var actual = "--- vm G\n--- script " + scriptName + "\n" + transcript + "\n--- exit " + code + "\n";
            Assert.Equal(Staging.ReadText(Path.Combine(References, name + ".txt")), actual);
        }
        else
        {
            // The reference ran with C's time() fixed at 2025-01-01 00:00:00 UTC, which seeds
            // the random numbers, and with its standard error captured along with its output.
            var output = new MemoryStream();
            var storyBytes = File.ReadAllBytes(story);
            var code = TerminalRunner.Run(
                storyBytes,
                new MemoryStream(script),
                output,
                output,
                new TerminalOptions { Width = 1000, Clock = () => FixedTime, WorkingDirectory = build });
            var actual = "--- vm Z\n--- script " + scriptName + "\n" + Encoding.Latin1.GetString(output.ToArray()) +
                         "\n--- exit " + code + "\n";
            Assert.Equal(expected, actual);

            // The same story played in a session (see PlaySession) prints the same text
            SessionTranscripts.AssertMatches("examples/" + name, expected, storyBytes, script, build, FixedTime);
        }
    }
}
