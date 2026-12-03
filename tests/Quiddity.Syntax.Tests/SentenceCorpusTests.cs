using System.IO.Compression;
using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Syntax.Tests;

/// <summary>
/// Sentence breaking over real text: stories from upstream's <c>inform7</c> test
/// corpus (<c>Test Cases</c>, <c>Test Problems</c>, <c>Test Basic</c>) and the
/// sources of the built-in extensions, each read by upstream's <c>syntax-test</c>
/// (<c>-test-tree</c>) on the reference build and by the port, comparing the logged
/// trees and error messages byte for byte.
/// </summary>
/// <remarks>
/// A selection of 96 cases is committed in <c>Data/corpus.zip</c>, covering every
/// error message the corpus produces and all its dialogue: for each, the input and the
/// reference output. The whole corpus, 1,716 inputs, is checked by
/// <see cref="WholeCorpus"/> when the environment variable
/// <c>QUIDDITY_SYNTAX_CORPUS</c> names a directory of reference outputs made by
/// <c>Data/corpus.sh</c>, and <c>QUIDDITY_INFORM</c> the Inform repository they were
/// made from.
/// </remarks>
public sealed class SentenceCorpusTests
{
    private static readonly string Archive = Path.Combine(AppContext.BaseDirectory, "Data", "corpus.zip");

    public static TheoryData<string> CommittedCases()
    {
        var data = new TheoryData<string>();
        using var zip = ZipFile.OpenRead(Archive);
        foreach (var entry in zip.Entries.Where(e => e.FullName.StartsWith("expected/", StringComparison.Ordinal))
            .Select(e => Path.GetFileNameWithoutExtension(e.Name)).Order(StringComparer.Ordinal))
            data.Add(entry);
        return data;
    }

    [Theory]
    [MemberData(nameof(CommittedCases))]
    public void CommittedCaseMatchesReference(string name)
    {
        using var zip = ZipFile.OpenRead(Archive);
        var scratch = Path.Combine(Path.GetTempPath(), "quiddity-syntax-corpus", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(scratch);
        try
        {
            // Inputs keep their original names, which messages from the lexer quote.
            var entry = zip.Entries.Single(e => e.FullName.StartsWith("inputs/" + name + "/", StringComparison.Ordinal));
            var input = Path.Combine(scratch, entry.Name);
            entry.ExtractToFile(input);
            using var reader = new StreamReader(zip.GetEntry("expected/" + name + ".txt")!.Open(), new UTF8Encoding(false));
            Assert.Equal(reader.ReadToEnd(), Run(input));
        }
        finally
        {
            Directory.Delete(scratch, true);
        }
    }

    [Fact]
    public void WholeCorpus()
    {
        var corpus = Environment.GetEnvironmentVariable("QUIDDITY_SYNTAX_CORPUS");
        var inform = Environment.GetEnvironmentVariable("QUIDDITY_INFORM");
        if (string.IsNullOrEmpty(corpus) || string.IsNullOrEmpty(inform)) return;
        var failures = new List<string>();
        var count = 0;
        foreach (var line in File.ReadAllLines(Path.Combine(corpus, "MANIFEST")))
        {
            var tab = line.IndexOf('\t', StringComparison.Ordinal);
            var name = line[..tab];
            var input = Path.Combine(inform, line[(tab + 1)..]);
            var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(corpus, name + ".txt")));
            string actual;
            try
            {
                actual = Run(input);
            }
            catch (Exception e)
            {
                actual = "EXCEPTION: " + e.Message;
            }
            if (actual != expected) failures.Add(name);
            count++;
        }
        Assert.True(failures.Count == 0, $"{failures.Count} of {count} differ: " + string.Join(", ", failures.Take(30)));
    }

    /// <summary>Runs <c>syntax-test -test-tree</c> on a file, returning everything it prints.</summary>
    internal static string Run(string input)
    {
        var output = Streams.NewInMemory();
        var tool = SyntaxTestTool.Start(output);
        tool.Load(Path.Combine(GoldenMaster.Root, "syntax-test", "Syntax.preform").Replace(Path.DirectorySeparatorChar, '/'));
        tool.TestTree(input.Replace(Path.DirectorySeparatorChar, '/'));
        return Encoding.UTF8.GetString(Streams.AsUtf8String(output));
    }
}
