using System.Text;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Words.Tests;

/// <summary>
/// Runs upstream's <c>words-test</c> cases (copied into <c>tests/GoldenMaster/words-test</c>)
/// and compares the output with the blessed results byte for byte, as upstream's test
/// recipes do: <c>Test Cases</c> run with <c>-test-CASE</c>, <c>Test Tokens</c> with
/// <c>-test-tokeniser</c>.
/// </summary>
public sealed class WordsTestCases
{
    private static readonly string Root = Path.Combine(GoldenMaster.Root, "words-test");

    public static TheoryData<string> TokenCases() => CasesIn("Test Tokens");

    private static TheoryData<string> CasesIn(string directory)
    {
        var data = new TheoryData<string>();
        foreach (var ideal in Directory.GetFiles(Path.Combine(Root, directory, "_Results_Ideal"), "*.txt").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileNameWithoutExtension(ideal));
        return data;
    }

    [Fact]
    public void LexerMatchesBlessedOutput() =>
        Check("Test Cases", "lexer", (t, path) => t.TestLexer(path));

    [Fact]
    public void PreformMatchesBlessedOutput() =>
        Check("Test Cases", "preform", (t, path) => t.TestPreform(path, Path.Combine(Root, "Syntax.preform").Replace('\\', '/')));

    [Theory]
    [MemberData(nameof(TokenCases))]
    public void TokeniserMatchesBlessedOutput(string name) =>
        Check("Test Tokens", name, (t, path) => t.TestTokeniser(path));

    private static void Check(string directory, string name, Action<WordsUnitTests, string> test)
    {
        // Upstream's recipe sends standard output and standard error to the same file.
        var output = Streams.NewInMemory();
        var foundation = new FoundationModule(output, output, new ToolIdentity("words-test", "words-test", "", "", ""));
        var grammar = new WordsTestGrammar(foundation);
        var words = new WordsModule(foundation, grammar.Register);
        grammar.Words = words;
        test(new WordsUnitTests(foundation, words, grammar), Path.Combine(Root, directory, name + ".txt").Replace('\\', '/'));

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(Root, directory, "_Results_Ideal", name + ".txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output));
        Assert.Equal(expected, actual);
    }
}

/// <summary>Locates the reference corpus in the repository.</summary>
internal static class GoldenMaster
{
    public static string RepositoryRoot { get; } = FindRepositoryRoot();

    public static string Root { get; } = Path.Combine(RepositoryRoot, "tests", "GoldenMaster");

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
