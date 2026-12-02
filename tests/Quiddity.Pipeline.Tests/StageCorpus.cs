using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Pipeline.Tests;

/// <summary>
/// Small kits in <c>Data/stages</c> which exercise the stages that read and assimilate
/// kit source (<c>load-kit-source</c>, <c>parse-insertions</c>,
/// <c>resolve-conditional-compilation</c>, <c>compile-splats</c>) and some linking
/// stages (<c>load-binary-kits</c>, <c>shorten-wiring</c>, <c>detect-indirect-calls</c>,
/// <c>make-identifiers-unique</c>, <c>reconcile-verbs</c>), including their error
/// messages. Each is built with <c>-build-kit</c>, using one of the pipelines in
/// <c>Data/stages/pipelines</c> in place of the tool's own <c>build-kit</c> pipeline,
/// which writes textual Inter; the console output and the Inter must match the
/// reference build's <c>inter</c> run the same way (recorded in <c>Data/stages/expected</c>).
/// </summary>
[Collection("Working directory")]
public sealed class StageCorpus
{
    private static readonly string Stages = Path.Combine(InterRunner.DataDirectory, "stages");

    private static readonly string[] Variants = ["load", "rcc", "assimilate", "link"];

    private static readonly string[] KitNames =
        ["GoodKit", "ErrorKit", "RccKit", "RccErrorKit", "NamespaceKit", "NamespaceErrorKit", "LooseKit"];

    public static TheoryData<string, string, string> Cases()
    {
        var data = new TheoryData<string, string, string>();
        foreach (var variant in Variants)
            foreach (var kit in KitNames)
                foreach (var arch in new[] { "16", "32d" })
                    data.Add(variant, kit, arch);
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesReference(string variant, string kit, string arch)
    {
        var scratch = InterRunner.ScratchDirectory();
        CopyDirectory(Path.Combine(InterRunner.RepositoryRoot, "upstream", "Internal", "Inweb"),
            Path.Combine(scratch, "inform7", "Internal", "Inweb"));
        CopyDirectory(Path.Combine(Stages, kit), Path.Combine(scratch, "kits", kit));

        var saved = Environment.CurrentDirectory;
        int exit;
        string output;
        try
        {
            Environment.CurrentDirectory = scratch;
            var console = Streams.NewInMemory();
            var f = new FoundationModule(console, console, InterTool.InterTool.Identity) { PlatformName = "linux" };
            exit = InterTool.InterTool.Run(f, ["-architecture", arch, "-build-kit", "kits/" + kit],
                Pathnames.FromText(Str.NewFromWideString(InterRunner.Slashed(Path.Combine(Stages, "pipelines", variant)))));
            output = Encoding.UTF8.GetString(Streams.AsUtf8String(console));
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        var stem = Path.Combine(Stages, "expected", variant + "-" + kit + "-" + arch);
        Assert.Equal(InterRunner.ReadText(stem + ".console.txt"), output + "exit " + exit + "\n");
        var produced = Path.Combine(scratch, "kits", kit, "arch-" + arch + ".interb");
        if (File.Exists(stem + ".intert"))
            Assert.Equal(InterRunner.ReadText(stem + ".intert"), InterRunner.ReadText(produced));
        else
            Assert.False(File.Exists(produced));
    }

    private static void CopyDirectory(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from))
            File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from))
            CopyDirectory(dir, Path.Combine(to, Path.GetFileName(dir)));
    }
}
