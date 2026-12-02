namespace Quiddity.Pipeline.Tests;

/// <summary>Test collections which change the process's working directory, and so must run alone.</summary>
[CollectionDefinition("Working directory", DisableParallelization = true)]
public sealed class WorkingDirectoryCollection;

/// <summary>
/// The binary Inter written by upstream's <c>[Duplex]</c> cases which write it, compared
/// byte for byte with the reference build's (recorded in <c>Data/duplex</c>). Binary
/// Inter records the name of the textual file it came from, exactly as given on the
/// command line, so these run as the reference did: from a directory where the cases
/// are at <c>inter/Tests/Duplex</c>, named by relative paths.
/// </summary>
[Collection("Working directory")]
public sealed class DuplexBinaries
{
    [Theory]
    [InlineData("BinOut")]
    [InlineData("BinOutRes")]
    public void MatchReference(string name)
    {
        var scratch = InterRunner.ScratchDirectory();
        var pairs = Path.Combine(scratch, "inter", "Tests", "Duplex", "_Pairs");
        Directory.CreateDirectory(pairs);
        var corpus = Path.Combine(InterRunner.GoldenMaster, "inter", "Duplex");
        foreach (var side in new[] { "A", "B" })
            File.Copy(Path.Combine(corpus, "_Pairs", name + "+" + side + ".intert"),
                Path.Combine(pairs, name + "+" + side + ".intert"));
        File.Copy(Path.Combine(corpus, name + ".interpipeline"),
            Path.Combine(scratch, "inter", "Tests", "Duplex", name + ".interpipeline"));

        var saved = Environment.CurrentDirectory;
        int exit;
        string output;
        try
        {
            Environment.CurrentDirectory = scratch;
            (exit, output) = InterRunner.Run(
                "-variable", "*inA=inter/Tests/Duplex/_Pairs/" + name + "+A.intert",
                "-variable", "*inB=inter/Tests/Duplex/_Pairs/" + name + "+B.intert",
                "-variable", "*binA=" + name + "+A.interb",
                "-variable", "*binB=" + name + "+B.interb",
                "-variable", "*outA=" + name + "+A.txt",
                "-variable", "*outB=" + name + "+B.txt",
                "-pipeline-file", "inter/Tests/Duplex/" + name + ".interpipeline");
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        foreach (var side in new[] { "A", "B" })
            Assert.Equal(File.ReadAllBytes(Path.Combine(InterRunner.DataDirectory, "duplex", name + "+" + side + ".interb")),
                File.ReadAllBytes(Path.Combine(scratch, name + "+" + side + ".interb")));
    }
}
