namespace Quiddity.Pipeline.Tests;

/// <summary>
/// Runs the cases of upstream's <c>inter/Tests</c> (copied into
/// <c>tests/GoldenMaster/inter</c>) through the <c>inter</c> tool, following the recipes
/// in upstream's <c>inter.intest</c>, and compares the results with the blessed
/// outputs byte for byte. Cases needing stages or generators not yet ported are added
/// as those are ported.
/// </summary>
public sealed class InterTestCases
{
    private static readonly string Corpus = Path.Combine(InterRunner.GoldenMaster, "inter");

    private static string Case(string group, string file) => InterRunner.Slashed(Path.Combine(Corpus, group, file));

    /// <summary>
    /// Upstream's <c>[Valid]</c> recipe: the case is written to binary Inter, that is
    /// read back and written as text, and the text must be the case itself.
    /// </summary>
    [Theory]
    [InlineData("externing")]
    [InlineData("labelling")]
    [InlineData("linkage")]
    [InlineData("list")]
    [InlineData("misc")]
    [InlineData("nesting")]
    [InlineData("packages")]
    [InlineData("predec")]
    [InlineData("typedfunction")]
    [InlineData("typedstruct")]
    public void Valid(string name)
    {
        var scratch = InterRunner.ScratchDirectory();
        var O = Case("Valid", name + ".intert");
        var B = InterRunner.Slashed(Path.Combine(scratch, name + ".interb"));
        var A = InterRunner.Slashed(Path.Combine(scratch, name + ".intert"));

        var (exit, output) = InterRunner.Run(O, "-format=binary", "-o", B);
        Assert.Equal("", output);
        Assert.Equal(0, exit);

        (exit, output) = InterRunner.Run(B, "-format=text", "-o", A);
        Assert.Equal("", output);
        Assert.Equal(0, exit);

        Assert.Equal(InterRunner.ReadText(O), InterRunner.ReadText(A));
    }

    /// <summary>Upstream's <c>[Invalid]</c> recipe: reading the case must fail with the blessed errors.</summary>
    [Theory]
    [InlineData("cantsubkind")]
    [InlineData("duped")]
    [InlineData("dupedvalues")]
    [InlineData("inversion")]
    [InlineData("miscol")]
    [InlineData("misinv")]
    [InlineData("mistype")]
    [InlineData("misvar")]
    [InlineData("oor")]
    [InlineData("typechecking")]
    public void Invalid(string name)
    {
        var (exit, output) = InterRunner.Run(Case("Invalid", name + ".intert"));
        Assert.NotEqual(0, exit);
        var expected = InterRunner.ReadText(Path.Combine(Corpus, "Invalid", "_Results_Ideal", name + ".txt"));
        Assert.Equal(expected, InterRunner.Normalised(output, Path.Combine(Corpus, "Invalid"), "inter/Tests/Invalid/"));
    }

    /// <summary>
    /// Upstream's <c>[General]</c> recipe: the case's pipeline is run on it with
    /// architecture 16d, and the output must match.
    /// </summary>
    [Theory]
    [InlineData("Assim")]
    [InlineData("Cons")]
    [InlineData("EasyRCC")]
    [InlineData("IftrueRCC")]
    [InlineData("New")]
    [InlineData("ObjKind")]
    [InlineData("Predeclared")]
    [InlineData("Prepare")]
    [InlineData("Primitives")]
    [InlineData("Redundancies")]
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
            InterRunner.Normalised(InterRunner.ReadText(A), Path.Combine(Corpus, "General"), "inter/Tests/General/"));
    }

    /// <summary>
    /// Upstream's <c>[Duplex]</c> recipe: a pipeline working on two trees at once, whose
    /// two outputs must match. (See also <see cref="DuplexBinaries"/>.)
    /// </summary>
    [Theory]
    [InlineData("BinOut")]
    [InlineData("BinOutRes")]
    [InlineData("InOut")]
    [InlineData("PluggedInOut")]
    [InlineData("TransposeInOut")]
    public void Duplex(string name)
    {
        var scratch = InterRunner.ScratchDirectory();
        string Out(string file) => InterRunner.Slashed(Path.Combine(scratch, file));
        var (exit, output) = InterRunner.Run(
            "-variable", "*inA=" + Case("Duplex", "_Pairs/" + name + "+A.intert"),
            "-variable", "*inB=" + Case("Duplex", "_Pairs/" + name + "+B.intert"),
            "-variable", "*binA=" + Out(name + "+A.interb"),
            "-variable", "*binB=" + Out(name + "+B.interb"),
            "-variable", "*outA=" + Out(name + "+A.txt"),
            "-variable", "*outB=" + Out(name + "+B.txt"),
            "-pipeline-file", Case("Duplex", name + ".interpipeline"));
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        foreach (var side in new[] { "A", "B" })
        {
            Assert.Equal(InterRunner.ReadText(Path.Combine(Corpus, "Duplex", "_Results_Ideal", name + "+" + side + ".txt")),
                InterRunner.ReadText(Out(name + "+" + side + ".txt")));
        }
    }

    /// <summary>Upstream's <c>[PipelineErrors]</c> recipe: parsing the pipeline must fail with the blessed errors.</summary>
    [Theory]
    [InlineData("Dismal")]
    public void PipelineErrors(string name)
    {
        var (exit, output) = InterRunner.Run(
            "-variable", "*in=" + Case("PipelineErrors", name + ".intert"),
            "-pipeline-file", Case("PipelineErrors", name + ".interpipeline"));
        Assert.NotEqual(0, exit);
        var expected = InterRunner.ReadText(Path.Combine(Corpus, "PipelineErrors", "_Results_Ideal", name + ".txt"));
        Assert.Equal(expected,
            InterRunner.Normalised(output, Path.Combine(Corpus, "PipelineErrors"), "inter/Tests/PipelineErrors/"));
    }
}
