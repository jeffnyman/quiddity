using System.Text;
using Quiddity.Ephemeris.CheapGlk;
using Quiddity.Ephemeris.ZMachine.Terminal;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Plays the Glulx stories of the compiler's corpus with Ephemeris, as upstream's
/// <c>Main.delia</c> recipe plays them with Glulxe and CheapGlk, and compares what it prints
/// with what the reference interpreter printed, recorded in <c>Data/play</c> by
/// <c>tools/ephemeris/capture-play.sh</c>. Each case is compiled in-process and made into a
/// story file by Inform 6 (as <see cref="CompileCases"/> does), then played with the script
/// the recording names: the case's own <c>CASE--S.txt</c>, or <c>GT.sol</c> or
/// <c>GQ.sol</c> from <c>Internal/Delia</c>. A recording holds <c>--- vm G</c>,
/// <c>--- script NAME</c>, the transcript, then a newline and <c>--- exit N</c>.
/// <para>
/// The Z-machine stories are played the same way, as the recipe plays them with the
/// dumb-frotz interpreter (<c>-w 1000</c>), by <see cref="TerminalRunner"/>: their
/// recordings begin <c>--- vm Z</c>, name <c>ZT.sol</c>, <c>ZQ.sol</c> or the case's own
/// script, and hold standard output and standard error together. Their stories are made
/// by the cases of the <c>-fmt</c> sets, compiled in the format the case asks for. Each is
/// also played in a <see cref="PlaySession"/>, whose main window must hold the text the
/// recording shows (see <see cref="SessionTranscripts"/>).
/// </para>
/// </summary>
public sealed class PlayCases
{
    private static readonly string Corpus = Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7");

    private const long FixedTime = 1735689600;

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "play");

    /// <summary>The Glulx recordings, as <c>SET/NAME</c> (or a share of them: see <see cref="Shards"/>).</summary>
    public static TheoryData<string> GlulxCases()
    {
        var data = new TheoryData<string>();
        foreach (var name in Shards.Select(GlulxNames())) data.Add(name);
        if (data.Count == 0) data.Add("");
        return data;
    }

    private static IEnumerable<string> GlulxNames()
    {
        foreach (var set in new[] { "basic", "cases" })
            foreach (var file in Directory.GetFiles(Path.Combine(References, set), "*.txt").Order(StringComparer.Ordinal))
            {
                // Only those played: a case whose story Inform 6 could not make says "--- no story file"
                var head = File.ReadLines(file).Take(2).ToArray();
                if (head.Length == 2 && head[0] == "--- vm G" && head[1].StartsWith("--- script ", StringComparison.Ordinal))
                    yield return set + "/" + Path.GetFileNameWithoutExtension(file);
            }
    }

    [Theory]
    [MemberData(nameof(GlulxCases))]
    public void MatchesReference(string name)
    {
        if (name.Length == 0) return;
        var (expected, actual) = Play(name);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// The Z-machine recordings, as <c>SET-fmt/NAME</c>, the compile case making the story
    /// (or a share of them: see <see cref="Shards"/>).
    /// </summary>
    public static TheoryData<string> ZMachineCases()
    {
        var data = new TheoryData<string>();
        foreach (var name in Shards.Select(ZMachineNames())) data.Add(name);
        if (data.Count == 0) data.Add("");
        return data;
    }

    private static IEnumerable<string> ZMachineNames()
    {
        foreach (var set in new[] { "basic", "cases" })
            foreach (var file in Directory.GetFiles(Path.Combine(References, set), "*.txt").Order(StringComparer.Ordinal))
            {
                var head = File.ReadLines(file).Take(2).ToArray();
                if (head.Length == 2 && head[0] == "--- vm Z" && head[1].StartsWith("--- script ", StringComparison.Ordinal))
                    yield return set + "-fmt/" + Path.GetFileNameWithoutExtension(file);
            }
    }

    [Theory]
    [MemberData(nameof(ZMachineCases))]
    public void ZMachineMatchesReference(string name)
    {
        if (name.Length == 0) return;
        var (expected, actual, story, script, build) = PlayZMachine(name);
        Assert.Equal(expected, actual);

        // The same story played in a session (see PlaySession) prints the same text
        SessionTranscripts.AssertMatches(name, expected, story, script, build, FixedTime);
    }

    private static (string Expected, string Actual, byte[] Story, byte[] Script, string Build) PlayZMachine(string name)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var set = name[..(cut - "-fmt".Length)];
        var caseName = name[(cut + 1)..];
        var expected = Encoding.Latin1.GetString(File.ReadAllBytes(Path.Combine(References, set, caseName + ".txt")));
        var scriptName = expected.Split('\n')[1]["--- script ".Length..];
        var directory = set == "basic" ? "Test Basic" : "Test Cases";

        var (_, _, auto) = CompileCases.Run(name, "quiddity-plays");
        Assert.NotNull(auto);
        var build = Path.GetDirectoryName(auto)!;
        var story = Path.Combine(build, "output.z8");
        Assert.True(File.Exists(story), "Inform 6 made no story file");

        var script = scriptName.EndsWith("--S.txt", StringComparison.Ordinal)
            ? Path.Combine(Corpus, directory, scriptName)
            : Path.Combine(Staging.Internal, "Delia", scriptName);

        // The reference ran with C's time() fixed at 2025-01-01 00:00:00 UTC, which seeds
        // the random numbers, and with its standard error captured along with its output.
        var output = new MemoryStream();
        var storyBytes = File.ReadAllBytes(story);
        var scriptBytes = File.ReadAllBytes(script);
        var code = TerminalRunner.Run(
            storyBytes,
            new MemoryStream(scriptBytes),
            output,
            output,
            new TerminalOptions { Width = 1000, Clock = () => FixedTime, WorkingDirectory = build });
        var actual = "--- vm Z\n--- script " + scriptName + "\n" + Encoding.Latin1.GetString(output.ToArray()) +
                     "\n--- exit " + code + "\n";
        return (expected, actual, storyBytes, scriptBytes, build);
    }

    private static (string Expected, string Actual) Play(string name)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var set = name[..cut];
        var caseName = name[(cut + 1)..];
        var expected = Staging.ReadText(Path.Combine(References, set, caseName + ".txt"));
        var scriptName = expected.Split('\n')[1]["--- script ".Length..];
        var directory = set == "basic" ? "Test Basic" : "Test Cases";

        var (_, _, auto) = CompileCases.Run(set + "/" + caseName, "quiddity-plays");
        Assert.NotNull(auto);
        var build = Path.GetDirectoryName(auto)!;
        Assert.True(File.Exists(Path.Combine(build, "output.ulx")), "Inform 6 made no story file");

        var script = scriptName.EndsWith("--S.txt", StringComparison.Ordinal)
            ? Path.Combine(Corpus, directory, scriptName)
            : Path.Combine(Staging.Internal, "Delia", scriptName);
        var options = IntOptions(Path.Combine(Corpus, directory, caseName + ".txt"), Path.Combine(Corpus, directory))
            ?? ["-u", "-q"];
        var (transcript, code) = RunGlulxe(build, [.. options, "output.ulx"], File.ReadAllBytes(script));
        var actual = "--- vm G\n--- script " + scriptName + "\n" + transcript + "\n--- exit " + code + "\n";
        return (expected, actual);
    }

    /// <summary>
    /// The interpreter options a case gives in its <c>IntOptions:</c> header line, split as
    /// the shell splits them (with single quotes), and with <c>$PATH</c> standing for the
    /// case's directory; or null if it gives none.
    /// </summary>
    private static List<string>? IntOptions(string caseFile, string caseDirectory)
    {
        foreach (var line in File.ReadLines(caseFile))
        {
            if (line.Length == 0) break;
            if (!line.StartsWith("IntOptions:", StringComparison.Ordinal)) continue;
            var text = line["IntOptions:".Length..].Trim().Replace("$PATH", Staging.Slashed(caseDirectory), StringComparison.Ordinal);
            var words = new List<string>();
            var word = new StringBuilder();
            bool quoted = false, any = false;
            foreach (var c in text)
            {
                if (c == '\'') { quoted = !quoted; any = true; }
                else if (c == ' ' && !quoted)
                {
                    if (any) words.Add(word.ToString());
                    word.Clear();
                    any = false;
                }
                else { word.Append(c); any = true; }
            }
            if (any) words.Add(word.ToString());
            return words;
        }
        return null;
    }

    /// <summary>
    /// Runs Glulxe with CheapGlk in <paramref name="build"/> as the reference's
    /// <c>glulxe</c> program, with <paramref name="input"/> as its standard input, and
    /// returns what it prints and its exit code.
    /// </summary>
    internal static (string Transcript, int Code) RunGlulxe(string build, string[] args, byte[] input)
    {
        var output = new MemoryStream();
        var code = 0;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                // The reference ran with C's time() fixed at 2025-01-01 00:00:00 UTC, in UTC
                var glk = new CheapGlk(output, new MemoryStream(input))
                {
                    WorkingDirectory = build,
                    Clock = () => DateTimeOffset.FromUnixTimeSeconds(FixedTime),
                    TimeZone = TimeZoneInfo.Utc,
                };
                var glulxe = new Quiddity.Ephemeris.Glulxe.Glulxe(glk) { Time = () => FixedTime };
                code = glk.Run(["glulxe", .. args], glulxe);
            }
            catch (Exception e)
            {
                failure = e;
            }
        }, 64 * 1024 * 1024);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new InvalidOperationException("glulxe failed", failure);
        return (Encoding.UTF8.GetString(output.ToArray()), code);
    }
}
