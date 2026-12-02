using System.IO.Compression;

namespace Quiddity.Pipeline.Tests;

/// <summary>
/// Checks the Inform 6 generator against the reference build's <c>inter</c>, byte for
/// byte. The cases are upstream's <c>inter/Tests</c> cases which generate Inform 6, and
/// the final Inter trees of real stories compiled by the reference <c>inform7</c> (see
/// <c>Data/i6/README.md</c>).
/// </summary>
public sealed class Inform6Generation
{
    private static readonly string Corpus = Path.Combine(InterRunner.GoldenMaster, "inter");

    private static readonly string I6Data = Path.Combine(InterRunner.DataDirectory, "i6");

    private static string Case(string group, string file) => InterRunner.Slashed(Path.Combine(Corpus, group, file));

    /// <summary>
    /// Upstream's <c>[General]</c> recipe for the cases whose pipelines end by
    /// generating Inform 6: architecture 16d, and the blessed output.
    /// </summary>
    [Theory]
    [InlineData("Cons")]
    [InlineData("ObjKind")]
    [InlineData("Predeclared")]
    [InlineData("Primitives")]
    [InlineData("SimpleKind")]
    [InlineData("SimpleRoutines")]
    public void General(string name)
    {
        var scratch = InterRunner.ScratchDirectory();
        var A = InterRunner.Slashed(Path.Combine(scratch, name + ".txt"));
        var (exit, output) = InterRunner.Run("-architecture", "16d",
            "-variable", "*in=" + Case("General", name + ".intert"),
            "-variable", "*out=" + A,
            "-pipeline-file", Case("General", "_Pipelines/" + name + ".interpipeline"));
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        Assert.Equal(InterRunner.ReadText(Path.Combine(Corpus, "General", "_Results_Ideal", name + ".txt")),
            InterRunner.ReadText(A));
    }

    /// <summary>
    /// The Inform 6 half of upstream's <c>[Toy]</c> recipe: the toy_i6 pipeline with
    /// architecture 32d. Upstream's blessed outputs are of running the compiled story,
    /// so the generated Inform 6 is compared with the reference <c>inter</c>'s instead.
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
        var A = InterRunner.Slashed(Path.Combine(scratch, name + ".txt"));
        var (exit, output) = InterRunner.Run("-architecture", "32d",
            "-variable", "*in=" + Case("Toys", name + ".intert"),
            "-variable", "*out=" + A,
            "-pipeline-file", Case("Toys", "_Pipelines/toy_i6.interpipeline"));
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        Assert.Equal(InterRunner.ReadText(Path.Combine(I6Data, "toys", name + ".inf")), InterRunner.ReadText(A));
    }

    /// <summary>
    /// The final Inter tree of a story, as the reference <c>inform7</c> wrote it, turned
    /// into Inform 6 in the given format (<c>inter -format=F X.intert -o X.inf</c>).
    /// </summary>
    [Theory]
    [InlineData("story", "story/story.intert.gz", "Inform6/32")]
    [InlineData("probe16d", "i6/stories/probe16d.intert.gz", "Inform6/16d")]
    [InlineData("unicode32d", "i6/stories/unicode32d.intert.gz", "Inform6/32d")]
    [InlineData("basic16", "i6/stories/basic16.intert.gz", "Inform6/16")]
    [InlineData("dialogue32", "i6/stories/dialogue32.intert.gz", "Inform6/32")]
    [InlineData("extras32", "i6/stories/extras32.intert.gz", "Inform6/32")]
    public void Story(string name, string tree, string format)
    {
        var scratch = InterRunner.ScratchDirectory();
        var input = InterRunner.Slashed(Path.Combine(scratch, name + ".intert"));
        var A = InterRunner.Slashed(Path.Combine(scratch, name + ".inf"));
        File.WriteAllBytes(input, Gunzip(Path.Combine(InterRunner.DataDirectory, tree)));
        var (exit, output) = InterRunner.Run("-format=" + format, input, "-o", A);
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        var expected = System.Text.Encoding.UTF8.GetString(Gunzip(Path.Combine(I6Data, "stories", name + ".inf.gz")));
        var actual = InterRunner.ReadText(A);
        if (expected != actual) Assert.Fail(FirstDifference(expected, actual));
    }

    /// <summary>
    /// The Inform 6 generator's format options, given in <c>-format</c>, on the toy
    /// <c>Hello</c> (generated without its usual pipeline).
    /// </summary>
    [Theory]
    [InlineData("opt1", "Inform6/32d")]
    [InlineData("opt2", "Inform6/32d/no-omit-unused-routines/no-orig-source-directives")]
    [InlineData("opt3", "Inform6/16/omit-unused-routines/orig-source-directives")]
    public void FormatOptions(string name, string format)
    {
        var scratch = InterRunner.ScratchDirectory();
        var A = InterRunner.Slashed(Path.Combine(scratch, name + ".inf"));
        var (exit, output) = InterRunner.Run("-format=" + format, Case("Toys", "Hello.intert"), "-o", A);
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        Assert.Equal(InterRunner.ReadText(Path.Combine(I6Data, "options", name + ".inf")), InterRunner.ReadText(A));
    }

    /// <summary>An unknown format option is a fatal error, once the output file has been opened.</summary>
    [Fact]
    public void UnknownFormatOption()
    {
        var scratch = InterRunner.ScratchDirectory();
        var A = InterRunner.Slashed(Path.Combine(scratch, "opt4.inf"));
        var (exit, output) = InterRunner.Run("-format=Inform6/32/frobnicate", Case("Toys", "Hello.intert"), "-o", A);
        Assert.Equal(InterRunner.ReadText(Path.Combine(I6Data, "options", "opt4.txt")), output);
        Assert.Equal(2, exit);
        Assert.Equal("", InterRunner.ReadText(A));
    }

    private static byte[] Gunzip(string path)
    {
        using var input = new GZipStream(File.OpenRead(path), CompressionMode.Decompress);
        using var output = new MemoryStream();
        input.CopyTo(output);
        return output.ToArray();
    }

    /// <summary>The first differing line of two long outputs, rather than both in full.</summary>
    private static string FirstDifference(string expected, string actual)
    {
        var e = expected.Split('\n');
        var a = actual.Split('\n');
        for (var i = 0; i < Math.Min(e.Length, a.Length); i++)
            if (e[i] != a[i])
                return $"line {i + 1}:\n  expected: {e[i]}\n  actual:   {a[i]}";
        return $"lengths differ: expected {e.Length} lines, actual {a.Length}";
    }
}
