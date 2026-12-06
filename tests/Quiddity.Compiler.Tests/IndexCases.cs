using System.Security.Cryptography;
using System.Text;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Compiles a sample of upstream's test cases (35 of <c>Test Cases</c> and
/// <c>Test Basic</c>, chosen to cover the world model, actions, scenes, kinds, tables,
/// dialogue, extensions and Basic Inform) without <c>-no-index</c>, so that the whole
/// index is written, and compares what the compiler prints and every file it writes in
/// the project (the index, <c>Build/auto.inf</c>, <c>Build/Problems.html</c> and the
/// project's <c>.gitignore</c>) with the reference build's. The recordings in
/// <c>Data/index/basic</c> and <c>Data/index/cases</c> begin with <c>--- format F</c>,
/// the format the case's <c>For:</c> line asks for, and end with <c>--- files</c> and
/// one line for each file: its SHA-256 hash and its path within the project. The full
/// files are not kept.
/// </summary>
/// <remarks>
/// Two of these files record paths: <c>Index/Headings.xml</c> the paths of the source
/// files read, and <c>Release.blurb</c> those of the project, its materials folder and
/// the resources used. The paths of resources are as given with <c>-internal</c>, so the
/// runs give <c>-internal inform7/Internal</c> from the staging root, as the reference's
/// did. The reference's project was at <c>/tmp/qcase/NAME/Example.inform</c>: the
/// directory holding the project made here is replaced by <c>/tmp/qcase/NAME</c> in these
/// two files before they are hashed.
/// </remarks>
public sealed class IndexCases
{
    private static readonly string Corpus = Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "index");

    public static TheoryData<string> AllCases()
    {
        var data = new TheoryData<string>();
        var names = new[] { "basic", "cases" }.SelectMany(set => Directory.GetFiles(Path.Combine(References, set), "*.txt")
            .Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal).Select(file => set + "/" + file));
        foreach (var name in Shards.Select(names)) data.Add(name);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllCases))]
    public void MatchesReference(string name)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var set = name[..cut];
        var caseName = name[(cut + 1)..];
        var expected = Staging.ReadText(Path.Combine(References, set, caseName + ".txt"));
        const string formatLine = "--- format ";
        var end = expected.IndexOf('\n', StringComparison.Ordinal);
        Assert.StartsWith(formatLine, expected, StringComparison.Ordinal);
        var format = expected[formatLine.Length..end];
        expected = expected[(end + 1)..];

        // The reference's recordings here were made after those in Data/compiles, so that
        // kits of the test corpus's extensions built then (as "(Building ...)" shows) were
        // already built: a run is made first, and discarded, to build them in the same way.
        var compiled = Path.Combine(AppContext.BaseDirectory, "Data", "compiles", set, caseName + ".txt");
        const string building = "\n(Building ";
        var warmUp = File.Exists(compiled) &&
            Staging.ReadText(compiled).Contains(building, StringComparison.Ordinal) &&
            !expected.Contains(building, StringComparison.Ordinal);

        var directory = set == "basic" ? "Test Basic" : "Test Cases";
        var (source, basic) = Staging.SourceOf(Staging.ReadText(Path.Combine(Corpus, directory, caseName + ".txt")));
        var project = Staging.MakeProject(Path.Combine(Path.GetTempPath(), "quiddity-index", set, caseName), source);
        var args = new List<string>();
        if (basic) args.Add("-basic");
        foreach (var option in Staging.CommonOptions())
        {
            if (option == "-no-index") continue;
            if (option.StartsWith("-format=", StringComparison.Ordinal)) args.Add("-format=" + format);
            else if (option == Staging.Internal) args.Add("inform7/Internal");
            else args.Add(option);
        }
        // Upstream's recipe gives -log nothing unless the debugging log is to be shown.
        args.AddRange(["-log", "nothing", "-project", Staging.Slashed(project)]);
        if (warmUp)
        {
            Staging.RunCompiler(args);
            project = Staging.MakeProject(Path.GetDirectoryName(project)!, source);
        }
        var actual = new StringBuilder(Staging.RunCompiler(args));
        actual.Append("--- files\n");
        var work = Staging.Slashed(Path.GetDirectoryName(project)!);
        var referenceWork = "/tmp/qcase/" + caseName;
        foreach (var file in Directory.GetFiles(project, "*", SearchOption.AllDirectories)
                     .Select(f => Staging.Slashed(Path.GetRelativePath(project, f)))
                     .Where(f => !f.StartsWith("Source/", StringComparison.Ordinal) && f != "uuid.txt")
                     .Order(StringComparer.Ordinal))
        {
            var bytes = File.ReadAllBytes(Path.Combine(project, file));
            if (file is "Index/Headings.xml" or "Release.blurb")
                bytes = Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(bytes)
                    .Replace(work, referenceWork, StringComparison.Ordinal));
            actual.Append(Convert.ToHexStringLower(SHA256.HashData(bytes))).Append(' ').Append(file).Append('\n');
        }
        Assert.Equal(expected, actual.ToString());
    }
}
