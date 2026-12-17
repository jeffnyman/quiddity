using System.Security.Cryptography;
using System.Text;
using Quiddity.Ephemeris.ZMachine.Terminal;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Compiles PunyInform's own tests, in <c>Data/punyinform/tests</c>, for Versions 3 and 5
/// with Quiddity's Inform 6 and plays them with Ephemeris, as
/// <c>tools/ephemeris/capture-punyinform.sh</c> did with the reference build's Inform 6 and
/// the dumb-frotz interpreter upstream's tests use: the story file must be the same, and
/// what the interpreter prints and the transcript the game writes must be the same byte for
/// byte as in <c>Data/punyinform/recorded</c>.
/// </summary>
public sealed class PunyInformCases
{
    private const long FixedTime = 1735689600;

    private static readonly string Data = Path.Combine(AppContext.BaseDirectory, "Data", "punyinform");

    // The library from the release the tests come from, not the one upstream/inform6-libraries
    // has now, so that a new release changes nothing here
    private static readonly string Library = Path.Combine(Data, "lib");

    /// <summary>Each recording, as <c>NAME.zV</c> (or a share of them: see <see cref="Shards"/>).</summary>
    public static TheoryData<string> Cases()
    {
        var names = Directory.GetFiles(Path.Combine(Data, "recorded"), "*.txt")
            .Select(Path.GetFileNameWithoutExtension)
            .Order(StringComparer.Ordinal)
            .Cast<string>();
        var data = new TheoryData<string>();
        foreach (var name in Shards.Select(names)) data.Add(name);
        if (data.Count == 0) data.Add("");
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesReference(string name)
    {
        if (name.Length == 0) return;
        var expected = Encoding.Latin1.GetString(File.ReadAllBytes(Path.Combine(Data, "recorded", name + ".txt")));
        var actual = Run(name);

        // Kept beside the test's files, to compare by hand when they differ
        File.WriteAllBytes(Path.Combine(Path.GetTempPath(), "quiddity-punyinform", name, "actual.txt"), Encoding.Latin1.GetBytes(actual));
        Assert.Equal(expected, actual);
    }

    private static string Run(string name)
    {
        var test = name[..name.LastIndexOf('.')];
        var version = name[^1];
        var story = "story.z" + version;

        // The test beside a copy of the library, as the recording made them.
        var work = Path.Combine(Path.GetTempPath(), "quiddity-punyinform", name);
        if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        var tests = Path.Combine(work, "tests");
        var lib = Path.Combine(work, "lib");
        Directory.CreateDirectory(tests);
        Directory.CreateDirectory(lib);
        foreach (var file in Directory.GetFiles(Library, "*.h")) File.Copy(file, Path.Combine(lib, Path.GetFileName(file)));
        foreach (var ext in new[] { ".inf", ".cmd" })
            File.Copy(Path.Combine(Data, "tests", test + ext), Path.Combine(tests, test + ext));

        var text = new StringBuilder("--- inform6\n");
        text.Append(Compile(tests, ["+include_path=../lib", "-v" + version, test + ".inf", story], out var code));
        text.Append("--- exit ").Append(code).Append('\n');
        var storyFile = Path.Combine(tests, story);
        if (!File.Exists(storyFile))
        {
            return text.Append("--- story sha256 none\n").ToString();
        }

        var bytes = File.ReadAllBytes(storyFile);
        text.Append("--- story sha256 ").Append(Convert.ToHexStringLower(SHA256.HashData(bytes))).Append('\n');

        // Played as the reference was: C's time() fixed, standard output and error together.
        var output = new MemoryStream();
        code = TerminalRunner.Run(
            bytes,
            new MemoryStream(File.ReadAllBytes(Path.Combine(tests, test + ".cmd"))),
            output,
            output,
            new TerminalOptions { Width = 1000, Clock = () => FixedTime, WorkingDirectory = tests });
        text.Append("--- play\n").Append(Encoding.Latin1.GetString(output.ToArray()));
        text.Append("\n--- exit ").Append(code).Append("\n--- transcript\n");
        var transcript = Path.Combine(tests, "story.scr");
        if (File.Exists(transcript)) text.Append(Encoding.Latin1.GetString(File.ReadAllBytes(transcript)));
        return text.ToString();
    }

    // Quiddity's Inform 6, on a thread with room for its recursion, at the fixed time.
    private static string Compile(string directory, string[] arguments, out int code)
    {
        var output = new MemoryStream();
        var exit = 0;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var compiler = new Quiddity.Inform6.Inform6Compiler(output, output)
                {
                    WorkingDirectory = directory,
                    Time = () => FixedTime,
                    LocalOffset = _ => 0,
                };
                exit = compiler.Run(arguments);
            }
            catch (Exception e)
            {
                failure = e;
            }
        }, 256 * 1024 * 1024);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new InvalidOperationException("inform6 failed", failure);
        code = exit;
        return Encoding.Latin1.GetString(output.ToArray());
    }
}
