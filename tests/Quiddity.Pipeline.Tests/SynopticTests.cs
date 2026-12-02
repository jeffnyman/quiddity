using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Final;
using Quiddity.Foundation;
using Quiddity.Index;
using Quiddity.Literate;

namespace Quiddity.Pipeline.Tests;

/// <summary>
/// The synoptic module and the optimising stages (pipeline Chapters 5 and 6), on real
/// stories and against the reference build: see <c>Data/synoptic/regenerate.sh</c>,
/// which records the data.
/// </summary>
/// <remarks>
/// inform7 links its tree in memory, where the requests for <c>/main</c> and its modules
/// already exist, and upstream's tools cannot link a tree read from a file (the
/// synoptic module would be made again, in a new <c>/main_1</c>). So each story's tree,
/// as inform7 has it before linking, is read into a second tree, and its modules are
/// moved into a new one, as linking moves kits; then the synoptic module is made and
/// the tree optimised (<c>Data/synoptic/link.interpipeline</c>). The reference
/// <c>inter</c> runs the same pipeline on the same file, and the textual Inter written
/// after each stage must be identical (the files are compared by SHA-256).
/// </remarks>
public sealed class SynopticTests
{
    private static readonly string Data = Path.Combine(InterRunner.DataDirectory, "synoptic");

    [Theory]
    [InlineData("synoptic")]
    [InlineData("economy")]
    public void Story(string name)
    {
        var scratch = InterRunner.ScratchDirectory();
        var input = Path.Combine(scratch, name + ".interb");
        using (var gz = new GZipStream(File.OpenRead(Path.Combine(Data, name + ".interb.gz")), CompressionMode.Decompress))
        using (var file = File.Create(input))
            gz.CopyTo(file);

        string Out(int n) => InterRunner.Slashed(Path.Combine(scratch, $"{name}-{n}.intert"));
        var (exit, output) = InterRunner.Run("-architecture", "32",
            "-variable", "*in=" + InterRunner.Slashed(input),
            "-variable", "*out1=" + Out(1), "-variable", "*out2=" + Out(2), "-variable", "*out3=" + Out(3),
            "-pipeline-file", InterRunner.Slashed(Path.Combine(Data, "link.interpipeline")));
        Assert.Equal("", output);
        Assert.Equal(0, exit);

        foreach (var line in File.ReadAllLines(Path.Combine(Data, name + ".sha256")))
        {
            var parts = line.Split("  ");
            var actual = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(scratch, parts[1]))));
            Assert.True(parts[0] == actual, $"{parts[1]} differs from the reference (the file is in {scratch})");
        }
    }

    /// <summary>
    /// Text literals have a type which the building module makes afresh in each run, so
    /// they can be made only in memory: this does what <c>Data/synoptic/text-probe.c</c>
    /// does, and compares the tree written with the probe's.
    /// </summary>
    [Fact]
    public void TextLiterals()
    {
        string?[][] literals =
        [
            ["generic", "texts", "beta"],
            ["story", "texts", "alpha"],
            ["story", "texts", "beta"],
            ["generic", "texts", "gamma"],
            ["story", "more", "alpha"],
            ["story", "more", "alpha"],
            ["extra", "texts", ""],
            ["extra", "texts", "Beta"],
            ["story", "texts", "beta"],
        ];

        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, InterTool.InterTool.Identity) { PlatformName = "linux" };
        var literate = new LiterateModule(f);
        var arch = new ArchModule(f);
        var bytecode = new BytecodeModule(f);
        var building = new BuildingModule(bytecode);
        var pipeline = new PipelineModule(building, arch, literate);
        _ = new FinalModule(pipeline);
        _ = new IndexModule(pipeline);
        pipeline.SetArchitecture(Str.Literal("32"));

        var I = InterTree.New(bytecode);
        LargeScale.BeginNewTree(I);
        LargeScale.MakeArchitecturalDefinitions(I, pipeline.GetArchitecture());
        foreach (var lit in literals)
        {
            var R = LargeScale.RequestSubmoduleOf(I,
                LargeScale.ModuleRequest(I, Str.Literal(lit[0]!)),
                LargeScale.RegisterSubmoduleIdentity(building, Str.Literal(lit[1]!)));
            var P = Packaging.Incarnate(R);
            var IBM = InterBookmark.AtEndOfThisPackage(P);
            var S = InterSymbolsTable.CreateWithUniqueName(InterPackage.Scope(P), Str.Literal("lit"));
            Produce.Guard(bytecode, ConstantInstruction.New(IBM, S, LargeScale.TextLiteralType(I),
                InterValuePairs.FromText(IBM, Str.Literal(lit[2]!)),
                (uint)InterBookmark.Baseline(IBM) + 1, null));
        }

        var D = ParsingPipelines.BasicDictionary(null);
        Str.Copy(Dictionaries.CreateText(D, Str.Literal("*in")), Str.Literal("*memory"));
        var SS = ParsingPipelines.FromText(pipeline, Str.Literal("read <- *in, make-synoptic-module, generate text -> -"), D);
        RunningPipelines.Run(null, SS, I, null, [], null, false);
        f.End();

        var expected = InterRunner.ReadText(Path.Combine(Data, "text.intert"));
        Assert.Equal(expected, Encoding.UTF8.GetString(Streams.AsUtf8String(output)));
    }
}
