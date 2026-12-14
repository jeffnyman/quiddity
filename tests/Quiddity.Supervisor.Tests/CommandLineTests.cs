namespace Quiddity.Supervisor.Tests;

/// <summary>
/// The <c>inbuild</c> tool's command line: the cases in <c>Data/cli-cases.txt</c>, each
/// run in-process and compared with the output (standard output and error together,
/// then the exit code) of the reference build's <c>inbuild</c>, recorded in
/// <c>Data/cli</c> by <c>Data/record-cli.sh</c>. They cover <c>-version</c>,
/// <c>-help</c>, the supervisor's own switches and their errors, the phases and nest
/// lists reported at each verbosity, requirements given to <c>-matching</c>, and the
/// tool's errors for its other switches.
/// </summary>
public sealed class CommandLineTests
{
    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(InbuildRunner.DataDirectory, "cli-cases.txt")))
            if (line.Length > 0 && !line.StartsWith('#'))
                data.Add(line.Split('\t')[0]);
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesReference(string name)
    {
        var line = File.ReadAllLines(Path.Combine(InbuildRunner.DataDirectory, "cli-cases.txt"))
            .First(l => l.Split('\t')[0] == name);
        var args = line.Split('\t').Skip(1)
            .Select(a => a.StartsWith('@') ? InbuildRunner.Slashed(Path.Combine(InbuildRunner.DataDirectory, a[1..])) : a)
            .ToArray();

        var (exit, output) = InbuildRunner.Run(args);

        // Quiddity's own switches, -create and -browser-index (see CHANGES-FROM-UPSTREAM.md), are
        // not in the reference's -help
        output = string.Join('\n', output.Split('\n').Where(l =>
            !l.StartsWith("-create ", StringComparison.Ordinal) && !l.StartsWith("-browser-index ", StringComparison.Ordinal)));
        var actual = InbuildRunner.Normalised(output, InbuildRunner.DataDirectory, "") + $"exit {exit}\n";
        var expected = InbuildRunner.ReadText(Path.Combine(InbuildRunner.DataDirectory, "cli", name + ".txt"));
        Assert.Equal(expected, actual);
    }
}
