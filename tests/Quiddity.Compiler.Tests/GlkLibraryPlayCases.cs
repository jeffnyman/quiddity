using System.Text;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Plays the Glulx stories that <see cref="PlayCases"/> plays, with the same scripts, the
/// same options and the same fixed clock, but with Glulxe on <see cref="GlkLibrary"/> and a
/// <see cref="TextGlkHost"/> instead of CheapGlk, and checks that what the host writes from
/// the main text buffer window is CheapGlk's transcript in the recording.
/// </summary>
/// <remarks>
/// <para>
/// CheapGlk has one window and refuses every other, so a story played on it has no status
/// line; and it never shows the lines it reads. Two transformations make the comparison
/// meaningful:
/// </para>
/// <list type="bullet">
/// <item>The library echoes each line entered into the window, in the input style, as Glk
/// asks; the host is set not to write those (<see cref="TextGlkHost.ShowInputEcho"/>),
/// which is the only output CheapGlk leaves out.</item>
/// <item>When the script runs out, CheapGlk writes <c>\n&lt;end of input&gt;\n</c> and exits,
/// where the host ends the run without a word; that notice is taken off the recording.</item>
/// </list>
/// <para>
/// The text grid of the status line is kept by the library and not written by the host, so
/// it needs nothing. The cases that still differ, and why, are listed in
/// <c>Data/play-glk-differences.txt</c>; for those the test checks that they still do.
/// </para>
/// <para>
/// Each case is compiled into a project of this class's own (see <see cref="CompileCases.Run"/>).
/// </para>
/// </remarks>
public sealed class GlkLibraryPlayCases
{
    private static readonly string Corpus = Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "play");

    private const long FixedTime = 1735689600;

    private const string EndOfInput = "\n<end of input>\n";

    /// <summary>The Glulx recordings, as <c>SET/NAME</c> (or a share of them: see <see cref="Shards"/>).</summary>
    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var name in Shards.Select(Names())) data.Add(name);
        if (data.Count == 0) data.Add("");
        return data;
    }

    private static IEnumerable<string> Names()
    {
        foreach (var set in new[] { "basic", "cases" })
            foreach (var file in Directory.GetFiles(Path.Combine(References, set), "*.txt").Order(StringComparer.Ordinal))
            {
                var head = File.ReadLines(file).Take(2).ToArray();
                if (head.Length == 2 && head[0] == "--- vm G" && head[1].StartsWith("--- script ", StringComparison.Ordinal))
                    yield return set + "/" + Path.GetFileNameWithoutExtension(file);
            }
    }

    /// <summary>The cases that differ for a reason, from the data file: name, then the reason.</summary>
    private static Dictionary<string, string> Differences()
    {
        var differences = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Data", "play-glk-differences.txt")))
        {
            if (line.Length == 0 || line[0] == '#') continue;
            var colon = line.IndexOf(':', StringComparison.Ordinal);
            differences[line[..colon].Trim()] = line[(colon + 1)..].Trim();
        }

        return differences;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task MatchesCheapGlk(string name)
    {
        if (name.Length == 0) return;
        var (expected, actual, session) = await Play(name);
        if (Differences().TryGetValue(name, out var reason))
        {
            Assert.True(expected != actual, "listed as differing (" + reason + "), but the transcripts match");
        }
        else
        {
            Assert.Equal(expected, actual);
        }

        // The same story played in a session (see PlaySession) prints the same text, but for
        // the stories that print Glk's gestalt answers: a session can do more than a host
        // over a stream of text (timers, graphics, sounds, clicks), and says so
        if (name is "basic/BIP-GlkSupport-G" or "basic/BIP-Gestalts-G")
        {
            Assert.NotEqual(actual, session);
            Assert.Equal(Capabilities(actual), Capabilities(session));
        }
        else
        {
            Assert.Equal(actual, session);
        }
    }

    /// <summary>A transcript with every gestalt answer, true or false, taken out.</summary>
    private static string Capabilities(string transcript) =>
        System.Text.RegularExpressions.Regex.Replace(transcript, @"\b(true|false)\b", "?");

    private static async Task<(string Expected, string Actual, string Session)> Play(string name)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var set = name[..cut];
        var caseName = name[(cut + 1)..];
        var recording = Staging.ReadText(Path.Combine(References, set, caseName + ".txt"));
        var lines = recording.Split('\n');
        var scriptName = lines[1]["--- script ".Length..];
        var directory = set == "basic" ? "Test Basic" : "Test Cases";

        // The transcript is what lies between the two header lines and "\n--- exit N\n".
        var start = lines[0].Length + 1 + lines[1].Length + 1;
        var end = recording.LastIndexOf("\n--- exit ", StringComparison.Ordinal);
        var expected = recording[start..end];
        if (expected.EndsWith(EndOfInput, StringComparison.Ordinal))
            expected = expected[..^EndOfInput.Length];

        var (_, _, auto) = CompileCases.Run(set + "/" + caseName, "quiddity-glk-plays");
        Assert.NotNull(auto);
        var build = Path.GetDirectoryName(auto)!;
        Assert.True(File.Exists(Path.Combine(build, "output.ulx")), "Inform 6 made no story file");

        var script = scriptName.EndsWith("--S.txt", StringComparison.Ordinal)
            ? Path.Combine(Corpus, directory, scriptName)
            : Path.Combine(Staging.Internal, "Delia", scriptName);
        var options = IntOptions(Path.Combine(Corpus, directory, caseName + ".txt"), Path.Combine(Corpus, directory));
        var input = File.ReadAllBytes(script);
        return (expected, Run(build, options, input), await RunSession(build, options, input));
    }

    /// <summary>
    /// Plays the story in <paramref name="build"/> in a <see cref="PlaySession"/>, as
    /// <see cref="Run"/> plays it on a <see cref="TextGlkHost"/>, and returns what that host
    /// would have written: the text printed to text buffer windows, but for the lines echoed
    /// in the input style; a blank line for each such window cleared; and the prompt for each
    /// file name asked for. Each line of <paramref name="input"/> answers a pause as the host
    /// answers it: a line request with the line, a key request with its first character (or
    /// Return), a file name request with the name (or none, for an empty line); and a pause
    /// waiting only for the timer is answered by the timer. The play ends with the input.
    /// </summary>
    private static async Task<string> RunSession(string build, List<string> options, byte[] input)
    {
        var lines = new StringReader(Encoding.UTF8.GetString(input));
        var text = new StringBuilder();
        var buffers = new HashSet<int>();
        var playOptions = new PlayOptions
        {
            FixedTime = FixedTime,
            TimeZone = TimeZoneInfo.Utc,
            WorkingDirectory = build,
            GlulxSetup = (glk, arguments) =>
            {
                for (var i = 0; i < options.Count; i++)
                {
                    var option = options[i];
                    if (option is "-dataresource" or "-dataresourcebin" or "-dataresourcetext" && i + 1 < options.Count)
                    {
                        var value = options[++i];
                        var colon = value.IndexOf(':', StringComparison.Ordinal);
                        glk.AddDataResource(uint.Parse(value[..colon], System.Globalization.CultureInfo.InvariantCulture),
                            File.ReadAllBytes(value[(colon + 1)..]), option != "-dataresourcetext");
                    }
                    else if (!option.StartsWith('-'))
                    {
                        arguments.Add(option);
                    }
                }
            },
        };

        using var session = PlaySession.Open(File.ReadAllBytes(Path.Combine(build, "output.ulx")), playOptions);
        var pause = await session.RunAsync();
        while (true)
        {
            foreach (var e in pause.Events)
            {
                switch (e)
                {
                    case WindowOpened { Kind: WindowKind.Buffer } opened:
                        buffers.Add(opened.Window);
                        break;
                    case TextPrinted printed when printed.Style.Style != GlkStyle.Input:
                        text.Append(printed.Text);
                        break;
                    case WindowCleared cleared when buffers.Contains(cleared.Window):
                        text.Append('\n');
                        break;
                }
            }

            if (pause.Reason != PauseReason.AwaitingInput) break;
            if (pause.Requests.OfType<FileNameRequest>().FirstOrDefault() is { } file)
            {
                text.Append(file.Usage switch
                {
                    FileUsage.SavedGame => "Saved game",
                    FileUsage.Transcript => "Transcript file",
                    FileUsage.InputRecord => "Command record file",
                    _ => "Data file",
                }).Append(file.ForWriting ? " to store: " : " to load: ");
                var name = lines.ReadLine()?.Trim();
                session.SendFileName(string.IsNullOrEmpty(name) ? null : name);
            }
            else if (pause.Requests.OfType<LineRequest>().FirstOrDefault() is { } line)
            {
                if (lines.ReadLine() is not { } typed) break;
                session.SendLine(typed, line.Window);
            }
            else if (pause.Requests.OfType<KeyRequest>().FirstOrDefault() is { } key)
            {
                if (lines.ReadLine() is not { } typed) break;
                if (typed.Length == 0) session.SendKey(SpecialKey.Return, key.Window);
                else session.SendKey(char.ConvertToUtf32(typed, 0), key.Window);
            }
            else if (pause.Timer is not null)
            {
                session.SendTimer();
            }
            else
            {
                break;
            }

            pause = await session.RunAsync();
        }

        return text.ToString();
    }

    /// <summary>
    /// Runs Glulxe on the library in <paramref name="build"/>, with <paramref name="input"/>
    /// as the player's lines, and returns what the host wrote.
    /// </summary>
    private static string Run(string build, List<string> options, byte[] input)
    {
        var output = new StringWriter { NewLine = "\n" };
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var host = new TextGlkHost(output, new StringReader(Encoding.UTF8.GetString(input))) { ShowInputEcho = false };
                var glk = new GlkLibrary(host, new DiskGlkFileSystem(build), new FixedClock(DateTimeOffset.FromUnixTimeSeconds(FixedTime)));

                // CheapGlk's own options (-u, -q) mean nothing here; its data resources are
                // given to the library.
                var arguments = new List<string> { "glulxe" };
                for (var i = 0; i < options.Count; i++)
                {
                    var option = options[i];
                    if (option is "-dataresource" or "-dataresourcebin" or "-dataresourcetext" && i + 1 < options.Count)
                    {
                        var value = options[++i];
                        var colon = value.IndexOf(':', StringComparison.Ordinal);
                        glk.AddDataResource(uint.Parse(value[..colon], System.Globalization.CultureInfo.InvariantCulture),
                            File.ReadAllBytes(value[(colon + 1)..]), option != "-dataresourcetext");
                    }
                    else if (!option.StartsWith('-'))
                    {
                        arguments.Add(option);
                    }
                }

                arguments.Add("output.ulx");
                var glulxe = new Quiddity.Ephemeris.Glulxe.Glulxe(glk) { Time = () => FixedTime };
                glk.Run(glulxe, [.. arguments]);
            }
            catch (Exception e)
            {
                failure = e;
            }
        }, 64 * 1024 * 1024);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new InvalidOperationException("glulxe failed", failure);
        return output.ToString();
    }

    /// <summary>
    /// The interpreter options a case gives in its <c>IntOptions:</c> header line, split as
    /// the shell splits them, with <c>$PATH</c> standing for the case's directory; none if it
    /// gives none.
    /// </summary>
    private static List<string> IntOptions(string caseFile, string caseDirectory)
    {
        var words = new List<string>();
        foreach (var line in File.ReadLines(caseFile))
        {
            if (line.Length == 0) break;
            if (!line.StartsWith("IntOptions:", StringComparison.Ordinal)) continue;
            var text = line["IntOptions:".Length..].Trim().Replace("$PATH", Staging.Slashed(caseDirectory), StringComparison.Ordinal);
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
            break;
        }
        return words;
    }

    /// <summary>A clock fixed at one moment, in universal time, as the reference ran.</summary>
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
