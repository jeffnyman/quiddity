using System.Text;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Runs the cases of upstream's <c>inform7/Tests/Test Internals</c> (in
/// <c>tests/GoldenMaster/inform7</c>) as upstream's <c>Main.delia</c> recipe runs those
/// marked <c>TestCompilerInternals: Yes</c>: <c>inform7</c> with <c>-test-output</c>,
/// which writes one piece of the compiler's internal data (an element of the index, a
/// map, the result of an internal test) to a file. What the compiler prints and the file
/// it writes are compared with the reference build's, recorded in
/// <c>Data/internals</c>: the standard output, then <c>--- stderr</c> and the standard
/// error, then <c>--- exit N</c>, then <c>--- test output</c> and the file.
/// </summary>
public sealed class InternalsCases
{
    private static readonly string Corpus =
        Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7", "Test Internals");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "internals");

    public static TheoryData<string> AllCases()
    {
        var data = new TheoryData<string>();
        foreach (var file in Shards.Select(Directory.GetFiles(References, "*.txt").Select(Path.GetFileNameWithoutExtension)
                     .Order(StringComparer.Ordinal)!))
            data.Add(file);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllCases))]
    public void MatchesReference(string name)
    {
        var expected = Staging.ReadText(Path.Combine(References, name + ".txt"));
        var actual = Run(name);
        if (expected != actual)
        {
            // Kept for comparison with the recording, in the test output directory.
            var failures = Path.Combine(AppContext.BaseDirectory, "internals-failures");
            Directory.CreateDirectory(failures);
            File.WriteAllText(Path.Combine(failures, name + ".txt"), actual);
        }
        Assert.Equal(expected, actual);
    }

    private static string Run(string name)
    {
        var (source, basic) = Staging.SourceOf(Staging.ReadText(Path.Combine(Corpus, name + ".txt")));
        var project = Staging.MakeProject(Path.Combine(Path.GetTempPath(), "quiddity-internals", name), source);
        var output = Path.Combine(Path.GetDirectoryName(project)!, "actual.txt");
        if (File.Exists(output)) File.Delete(output);
        var args = new List<string>();
        if (basic) args.Add("-basic");
        args.AddRange(Staging.CommonOptions());
        args.AddRange(["-project", Staging.Slashed(project), "-test-output", Staging.Slashed(output)]);
        var actual = new StringBuilder(Staging.RunCompiler(args));
        actual.Append("--- test output\n");
        if (File.Exists(output)) actual.Append(Staging.ReadText(output));
        return actual.ToString();
    }
}
