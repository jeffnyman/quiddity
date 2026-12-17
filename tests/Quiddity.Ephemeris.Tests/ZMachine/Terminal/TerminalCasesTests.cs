using System.Globalization;
using System.Text;
using Quiddity.Ephemeris.ZMachine.Terminal;

namespace Quiddity.Ephemeris.Tests.ZMachine.Terminal;

/// <summary>
/// Plays the experiments that specify the terminal's output, made by running the dumb-frotz
/// interpreter upstream's tests use on small stories: <c>Data/terminal/NAME.z8</c> (compiled
/// from <c>NAME.inf</c> by the reference Inform 6 with <c>-v8</c>), or <c>NAME.z3</c> (with
/// <c>-v3</c>) when the name begins <c>v3_</c>, with <c>NAME.in</c> as
/// standard input and the options <c>manifest.txt</c> gives, at the fixed time 1735689600.
/// What it prints to standard output and standard error together, then
/// <c>--- exit N</c>, must be <c>NAME.out</c> byte for byte.
/// </summary>
public sealed class TerminalCasesTests
{
    private const long FixedTime = 1735689600;

    private static readonly string Data = Path.Combine(AppContext.BaseDirectory, "Data", "terminal");

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var name in Manifest().Keys.Order(StringComparer.Ordinal))
        {
            data.Add(name);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesTheRecording(string name)
    {
        var expected = Encoding.Latin1.GetString(File.ReadAllBytes(Path.Combine(Data, name + ".out")));
        Assert.Equal(expected, Play(name, Manifest()[name]));
    }

    private static string Play(string name, string[] arguments)
    {
        var width = 1000;
        var height = 240;
        var lineNumbers = false;
        int? undo = null;
        for (var i = 0; i < arguments.Length; i++)
        {
            switch (arguments[i])
            {
                case "-w":
                    width = int.Parse(arguments[++i], CultureInfo.InvariantCulture);
                    break;
                case "-h":
                    height = int.Parse(arguments[++i], CultureInfo.InvariantCulture);
                    break;
                case "-u":
                    undo = int.Parse(arguments[++i], CultureInfo.InvariantCulture);
                    break;
                case "-R":
                    Assert.Equal("ln", arguments[++i]);
                    lineNumbers = true;
                    break;
                case "-P":
                    break;
                default:
                    Assert.Fail("unknown option " + arguments[i]);
                    break;
            }
        }

        // The experiments name files such as /tmp/x.sav; they are made in a directory of
        // their own, where /tmp exists and nothing else does.
        var files = Path.Combine(Path.GetTempPath(), "quiddity-terminal", name);
        if (Directory.Exists(files))
        {
            Directory.Delete(files, recursive: true);
        }

        Directory.CreateDirectory(Path.Combine(files, "tmp"));

        var output = new MemoryStream();
        var code = TerminalRunner.Run(
            File.ReadAllBytes(Path.Combine(Data, name + (name.StartsWith("v3_", StringComparison.Ordinal) ? ".z3" : ".z8"))),
            new MemoryStream(File.ReadAllBytes(Path.Combine(Data, name + ".in"))),
            output,
            output,
            new TerminalOptions
            {
                Width = width,
                Height = height,
                LineNumbers = lineNumbers,
                UndoLevels = undo,
                Clock = () => FixedTime,
                ResolveFile = file => Path.Combine(files, file.TrimStart('/')),
            });

        return Encoding.Latin1.GetString(output.ToArray()) + "--- exit " + code + "\n";
    }

    // NAME and its options, a line each.
    private static Dictionary<string, string[]> Manifest()
    {
        var cases = new Dictionary<string, string[]>();
        foreach (var line in File.ReadLines(Path.Combine(Data, "manifest.txt")))
        {
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            cases[words[0]] = words[1..];
        }

        return cases;
    }
}
