namespace Quiddity.Pipeline.Tests;

/// <summary>
/// The <c>inter</c> tool's command line: the cases in <c>Data/cli-cases.txt</c>, each
/// run in-process and compared with the output (standard output and error together,
/// then the exit code) of the reference build's <c>inter</c>, recorded in
/// <c>Data/cli</c>. They cover <c>-version</c>, <c>-help</c>, the tables printed by
/// <c>-constructs</c>, <c>-annotations</c> and <c>-primitives</c>, errors in switches
/// and in pipelines, tracing, the read, move, stop, new and generate stages, and
/// running pipelines within pipelines.
/// </summary>
public sealed class CommandLineTests
{
    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(InterRunner.DataDirectory, "cli-cases.txt")))
            if (line.Length > 0 && !line.StartsWith('#'))
                data.Add(line.Split('\t')[0]);
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesReference(string name)
    {
        var line = File.ReadAllLines(Path.Combine(InterRunner.DataDirectory, "cli-cases.txt"))
            .First(l => l.Split('\t')[0] == name);
        var args = line.Split('\t').Skip(1)
            .Select(a => a.StartsWith('@') ? InterRunner.Slashed(Path.Combine(InterRunner.DataDirectory, a[1..])) : a)
            .ToArray();

        var (exit, output) = InterRunner.Run(args);

        var actual = InterRunner.Normalised(output, InterRunner.DataDirectory, "") + $"exit {exit}\n";
        var expected = InterRunner.ReadText(Path.Combine(InterRunner.DataDirectory, "cli", name + ".txt"));
        Assert.Equal(expected, actual);
    }
}
