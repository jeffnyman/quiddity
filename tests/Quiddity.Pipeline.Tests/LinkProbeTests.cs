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
/// The linking stages as the supervisor module runs them, with a list of kits for
/// <c>load-binary-kits</c> to attach, compared with the oracle probe
/// <c>Data/link-probe.c</c>: see the comments there. The kits in <c>Data/link/kits</c>
/// were compiled from the sources in <c>Data/link/src</c> by the reference build's
/// <c>inter</c>; the transcripts are in <c>Data/link/expected</c>.
/// </summary>
[Collection("Working directory")]
public sealed class LinkProbeTests
{
    private static readonly string LinkData = Path.Combine(InterRunner.DataDirectory, "link");

    public static TheoryData<string, string[]> Scenarios() => new()
    {
        { "ok-16", ["16", "kits/MainKit/arch-16.interb", "kits/AKit", "/main/AKit", "kits/BKit", "/main/BKit", "kits/Missing", "/main/Missing"] },
        { "ok-32d", ["32d", "kits/MainKit/arch-32d.interb", "kits/AKit", "/main/AKit", "kits/BKit", "/main/BKit", "kits/Missing", "/main/Missing"] },
        { "clash", ["32d", "kits/MainKit/arch-32d.interb", "kits/ClashKit", "/main/ClashKit"] },
        { "badkeep", ["32d", "kits/BadKeepMainKit/arch-32d.interb", "kits/BadKeepKit", "/main/BadKeepKit"] },
        { "noattach", ["32d", "kits/MainKit/arch-32d.interb", "kits/AKit", "/main/NoSuch"] },
    };

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void MatchesOracle(string name, string[] args)
    {
        var saved = Environment.CurrentDirectory;
        string actual;
        try
        {
            Environment.CurrentDirectory = LinkData;
            actual = Run(args);
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        var expected = InterRunner.ReadText(Path.Combine(LinkData, "expected", name + ".txt"));
        if (expected != actual)
        {
            var e = expected.Split('\n');
            var a = actual.Split('\n');
            for (var i = 0; i < Math.Min(e.Length, a.Length); i++)
                Assert.True(e[i] == a[i], $"line {i + 1} differs:\nexpected: {e[i]}\nactual:   {a[i]}");
            Assert.Equal(e.Length, a.Length);
        }
    }

    /// <summary>Does what the probe's <c>main</c> does, writing to one stream for output, errors and the log.</summary>
    private static string Run(string[] args)
    {
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, InterTool.InterTool.Identity) { PlatformName = "linux" };
        int exit = 0;
        try
        {
            var literate = new LiterateModule(f);
            var arch = new ArchModule(f);
            var bytecode = new BytecodeModule(f);
            var building = new BuildingModule(bytecode);
            var pipeline = new PipelineModule(building, arch, literate);
            _ = new FinalModule(pipeline);
            _ = new IndexModule(pipeline);
            pipeline.SetArchitecture(Str.NewFromWideString(args[0]));

            f.DebugLog = output;
            Streams.EnableDebugging(output);
            f.DebuggingLog.SetAspect(bytecode.InterConnectorsDA, true);

            var D = ParsingPipelines.BasicDictionary(null);
            Str.Copy(Dictionaries.CreateText(D, Str.Literal("*in")), Str.NewFromWideString(args[1]));
            var SS = ParsingPipelines.FromText(pipeline,
                Str.Literal("read <- *in, load-binary-kits, shorten-wiring, detect-indirect-calls, " +
                    "make-identifiers-unique, reconcile-verbs, generate text -> -"), D);
            var reqs = new List<AttachmentInstruction>();
            for (var i = 2; i + 1 < args.Length; i += 2)
                reqs.Add(LoadBinaryKitsStage.NewRequirement(Pathnames.FromText(Str.NewFromWideString(args[i])),
                    Str.NewFromWideString(args[i + 1])));
            RunningPipelines.Run(null, SS, InterTree.New(bytecode), null, reqs, null, false);
        }
        catch (Exception e) when (e is FatalErrorException or InternalErrorException)
        {
            exit = f.ExitCodeFor(e);
        }
        return Encoding.UTF8.GetString(Streams.AsUtf8String(output)) + "exit " + exit + "\n";
    }
}
