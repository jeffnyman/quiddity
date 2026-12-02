using System.IO.Compression;
using System.Security.Cryptography;

namespace Quiddity.Pipeline.Tests;

/// <summary>
/// Checks the C generator against the reference build's <c>inter</c>, byte for byte:
/// on upstream's toy cases, and on the final Inter trees of real stories compiled to C
/// by the reference <c>inform7</c> (see <c>Data/c/README.md</c>).
/// </summary>
public sealed class CGeneration
{
    private static readonly string Corpus = Path.Combine(InterRunner.GoldenMaster, "inter");

    private static readonly string CData = Path.Combine(InterRunner.DataDirectory, "c");

    private static string Slashed(params string[] parts) => InterRunner.Slashed(Path.Combine(parts));

    /// <summary>
    /// The C half of upstream's <c>[Toy]</c> recipe: the toy_c pipeline with architecture
    /// 32d. Upstream's blessed outputs are of running the compiled program, so the
    /// generated C is compared with the reference <c>inter</c>'s instead.
    /// </summary>
    [Theory]
    [InlineData("Arrays")]
    [InlineData("Calling")]
    [InlineData("Doubler")]
    [InlineData("Enums")]
    [InlineData("Hello")]
    public void Toy(string name)
    {
        var scratch = InterRunner.ScratchDirectory();
        var A = Slashed(scratch, name + ".c");
        var (exit, output) = InterRunner.Run("-architecture", "32d",
            "-variable", "*in=" + Slashed(Corpus, "Toys", name + ".intert"),
            "-variable", "*out=" + A,
            "-pipeline-file", Slashed(Corpus, "Toys", "_Pipelines", "toy_c.interpipeline"));
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        Assert.Equal(InterRunner.ReadText(Path.Combine(CData, "toys", name + ".c")), InterRunner.ReadText(A));
    }

    /// <summary>
    /// The same, from the toy as the reference <c>inter</c> left it just before code
    /// generation, so that only the C generator is tested.
    /// </summary>
    [Theory]
    [InlineData("Arrays")]
    [InlineData("Calling")]
    [InlineData("Doubler")]
    [InlineData("Enums")]
    [InlineData("Hello")]
    public void AssimilatedToy(string name)
    {
        var scratch = InterRunner.ScratchDirectory();
        var A = Slashed(scratch, name + ".c");
        var (exit, output) = InterRunner.Run("-architecture", "32d",
            "-variable", "*in=" + Slashed(CData, "toys", name + "-assimilated.intert"),
            "-variable", "*out=" + A,
            "-pipeline-file", Slashed(CData, "toys", "generate-c.interpipeline"));
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        Assert.Equal(InterRunner.ReadText(Path.Combine(CData, "toys", name + ".c")), InterRunner.ReadText(A));
    }

    /// <summary>
    /// The final Inter tree of a story turned into C in the given format
    /// (<c>inter -format=F X.intert -o X.c</c>), compared by digest, and with the symbols
    /// header compared in full where the format asks for one.
    /// </summary>
    [Theory]
    [InlineData("story", "story/story.intert.gz", "C", false)]
    [InlineData("DictionaryResolution-C", "c/stories/DictionaryResolution-C.intert.gz", "C", false)]
    [InlineData("Unrandom-C", "c/stories/Unrandom-C.intert.gz", "C/no-main/symbols-header", true)]
    public void Story(string name, string tree, string format, bool symbolsHeader)
    {
        var scratch = InterRunner.ScratchDirectory();
        var input = Slashed(scratch, name + ".intert");
        var A = Slashed(scratch, name + ".c");
        File.WriteAllBytes(input, Gunzip(Path.Combine(InterRunner.DataDirectory, tree)));
        var (exit, output) = InterRunner.Run("-format=" + format, input, "-o", A);
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        var expected = File.ReadAllText(Path.Combine(CData, "stories", name + ".c.sha256")).Trim();
        var actual = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(A)));
        Assert.Equal(expected, actual);
        var header = Path.Combine(scratch, "inform7_symbols.h");
        if (symbolsHeader)
            Assert.Equal(Gunzip(Path.Combine(CData, "stories", name + ".symbols.h.gz")), File.ReadAllBytes(header));
        else
            Assert.False(File.Exists(header));
    }

    /// <summary>An unknown C format option is a fatal error, as with the reference <c>inter</c>.</summary>
    [Fact]
    public void UnknownFormatOption()
    {
        var scratch = InterRunner.ScratchDirectory();
        var (exit, output) = InterRunner.Run("-format=C/bogus", Slashed(Corpus, "Toys", "Hello.intert"),
            "-o", Slashed(scratch, "Hello.c"));
        Assert.Equal("inter: fatal error: Unknown compilation format option\n", output);
        Assert.Equal(2, exit);
    }

    private static byte[] Gunzip(string path)
    {
        using var input = new GZipStream(File.OpenRead(path), CompressionMode.Decompress);
        using var output = new MemoryStream();
        input.CopyTo(output);
        return output.ToArray();
    }
}
