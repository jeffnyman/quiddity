using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Intest.Tests;

/// <summary>
/// Runs each comparison of the corpus in <c>Data/cases.tsv</c> (made by
/// <c>tools/intest/corpus.py</c>) as <c>tools/intest/probe.c</c> runs it with intest's own
/// code, and checks that what is printed is what intest printed, as recorded in
/// <c>Data/references</c> by <c>tools/intest/capture.sh</c>: every playthrough and problem
/// capture of the compiler's tests against its blessed ideal, mutations of those ideals,
/// hand-made texts for the Differ, and Skein files.
/// </summary>
public sealed class IntestCases
{
    private static readonly string Root = FindRepositoryRoot();

    private static readonly string Data = Path.Combine(Root, "tests", "Quiddity.Intest.Tests", "Data");

    private static readonly string CompilerData = Path.Combine(Root, "tests", "Quiddity.Compiler.Tests", "Data");

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx"))) return dir.FullName;
        throw new InvalidOperationException("The repository was not found.");
    }

    private static readonly Lazy<Dictionary<string, string[]>> Cases = new(() =>
        File.ReadAllLines(Path.Combine(Data, "cases.tsv"))
            .Where(l => l.Length > 0)
            .Select(l => l.Split('\t'))
            .ToDictionary(c => c[0], StringComparer.Ordinal));

    /// <summary>The comparisons, grouped by the first part of their names, so that each group is one test.</summary>
    public static TheoryData<string> Groups()
    {
        var data = new TheoryData<string>();
        foreach (var g in Cases.Value.Keys.Select(GroupOf).Distinct().Order(StringComparer.Ordinal)) data.Add(g);
        return data;
    }

    private static string GroupOf(string id)
    {
        foreach (var prefix in new[] { "play-basic", "play-cases", "problems", "edge-diff-platform", "edge-diff",
                     "diff-platform", "diff", "glulxe-cle", "glulxe", "frotz-cle", "frotz", "problem", "i6",
                     "plain", "platform", "skein" })
            if (id.StartsWith(prefix + "-", StringComparison.Ordinal)) return prefix;
        return id;
    }

    [Theory]
    [MemberData(nameof(Groups))]
    public void MatchesIntest(string group)
    {
        var failures = new List<string>();
        var count = 0;
        foreach (var (id, c) in Cases.Value)
        {
            if (GroupOf(id) != group) continue;
            count++;
            var expected = File.ReadAllText(Path.Combine(Data, "references", id + ".txt"), Encoding.UTF8);
            var actual = Run(id, c[1], c[2], c[3]);
            if (actual != expected) failures.Add(id + FirstDifference(expected, actual));
        }
        Assert.True(count > 0);
        Assert.True(failures.Count == 0,
            $"{failures.Count} of {count} differ from intest:\n" + string.Join("\n", failures.Take(20)));
    }

    private static string FirstDifference(string expected, string actual)
    {
        var i = 0;
        while (i < expected.Length && i < actual.Length && expected[i] == actual[i]) i++;
        string Near(string s) => s.Substring(Math.Max(0, i - 40), Math.Min(s.Length, i + 40) - Math.Max(0, i - 40))
            .Replace("\n", "\\n");
        return $" at {i}: expected \"{Near(expected)}\", got \"{Near(actual)}\"";
    }

    /// <summary>The input of a comparison, made as <c>tools/intest/inputs.py</c> makes it.</summary>
    private static byte[] Input(string spec)
    {
        if (spec.StartsWith("play:", StringComparison.Ordinal))
        {
            var text = File.ReadAllBytes(Path.Combine(CompilerData, "play", spec[5..] + ".txt"));
            var start = Array.IndexOf(text, (byte)'\n', Array.IndexOf(text, (byte)'\n') + 1) + 1;
            var end = LastIndexOf(text, "\n--- exit "u8);
            return text[start..end];
        }
        if (spec.StartsWith("problems:", StringComparison.Ordinal))
        {
            var lines = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(CompilerData, "problems", spec[9..] + ".txt")))
                .Split('\n').ToList();
            var stderrAt = lines.IndexOf("--- stderr");
            var exitAt = lines.FindIndex(stderrAt, l => l.StartsWith("--- exit", StringComparison.Ordinal));
            var output = lines[..stderrAt];
            var errors = lines[(stderrAt + 1)..exitAt];
            var at = output.IndexOf("Inform 7 has finished.");
            if (at < 0) at = output.Count;
            output.InsertRange(at, errors);
            return Encoding.UTF8.GetBytes(string.Join("\n", output) + "\n");
        }
        return File.ReadAllBytes(Path.Combine(Root, spec));
    }

    private static int LastIndexOf(byte[] text, ReadOnlySpan<byte> what) => text.AsSpan().LastIndexOf(what);

    private static (SkeinFormat Format, bool Cle) FormatOf(string mode) => mode switch
    {
        "glulxe" => (SkeinFormat.DumbGlulxe, false),
        "glulxe-cle" => (SkeinFormat.DumbGlulxe, true),
        "frotz" => (SkeinFormat.DumbFrotz, false),
        "frotz-cle" => (SkeinFormat.DumbFrotz, true),
        "problem" => (SkeinFormat.I7Output, false),
        "problem-cle" => (SkeinFormat.I7Output, true),
        "i6" => (SkeinFormat.I6Output, false),
        "skein" => (SkeinFormat.I7Skein, false),
        _ => (SkeinFormat.Plain, false),
    };

    /// <summary>What <c>tools/intest/probe.c</c> prints for a comparison.</summary>
    private static string Run(string id, string mode, string actualSpec, string idealSpec)
    {
        var f = new FoundationModule(Str.New(), Str.New());
        var differ = new Differ(f);
        var skeins = new Skeins(f, differ);
        var output = Str.New();
        if (mode.StartsWith("skein:", StringComparison.Ordinal))
        {
            skeins.TestI7Skein(output, Filenames.FromText(Str.Literal(Path.Combine(Root, actualSpec))),
                Str.Literal(mode[6..]));
            return output.ToString();
        }
        var a = Input(actualSpec);
        var i = mode == "skein" ? a : Input(idealSpec);
        if (mode.StartsWith("diff", StringComparison.Ordinal))
        {
            var aText = Lines(a);
            var iText = Lines(i);
            var dr = differ.Diff(iText, aText, mode == "diff-platform");
            f.WriteTo(output, "--- edits %d\n", dr.Edits.Count);
            differ.ColourUsage = false;
            f.WriteTo(output, "--- text\n");
            differ.PrintResults(output, dr, aText);
            f.WriteTo(output, "\n--- colour\n");
            differ.ColourUsage = true;
            differ.PrintResults(output, dr, aText);
            f.WriteTo(output, "\n--- html\n");
            differ.PrintResultsAsHtml(output, dr, aText);
            return output.ToString();
        }
        var (format, cle) = FormatOf(mode);
        var problems = mode.StartsWith("problem", StringComparison.Ordinal);
        var variance = mode is "platform" or "i6";
        var dump = mode == "skein" || !(id.StartsWith("play-", StringComparison.Ordinal) || id.StartsWith("problems-", StringComparison.Ordinal));
        for (var pass = 0; pass < 3; pass++)
        {
            var actual = skeins.Read(a, format, cle, null, true);
            var ideal = skeins.Read(i, format, cle, null, false);
            differ.ColourUsage = pass == 1;
            f.WriteTo(output, "--- %s\n", pass == 0 ? "text" : pass == 1 ? "colour" : "html");
            var rv = skeins.Compare(output, actual, ideal, problems, variance, pass == 2);
            f.WriteTo(output, "--- rv %d\n", rv);
            if (dump && pass == 0)
            {
                f.WriteTo(output, "--- actual\n");
                Dump(f, skeins, output, actual);
                f.WriteTo(output, "--- ideal\n");
                Dump(f, skeins, output, ideal);
            }
        }
        return output.ToString();
    }

    /// <summary>A file's lines, each with a newline, as <c>TextFiles::write_file_contents</c> gives them.</summary>
    private static TextStream Lines(byte[] contents)
    {
        var text = Str.New();
        TextFiles.Read(contents, false, static (line, _, o) =>
        {
            Streams.Copy(o, line);
            Streams.PutC('\n', o);
        }, null, text);
        return text;
    }

    private static void Dump(FoundationModule f, Skeins skeins, TextStream output, SkeinNode? sk)
    {
        var n = 1;
        for (; sk is not null; sk = sk.Down, n++)
        {
            f.WriteTo(output, "[%d] ", n);
            skeins.WriteNodeLabel(output, sk);
            f.WriteTo(output, " (format %d)\n", (int)sk.FromFormat);
            f.WriteTo(output, "%S", sk.Text);
            f.WriteTo(output, "[end]\n");
        }
    }
}
