using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Pipeline.Tests;

/// <summary>
/// Runs the <c>inter</c> tool in-process, as upstream's test recipes run it, with
/// standard output and standard error going to the same place (<c>&gt;$A 2&gt;&amp;1</c>).
/// </summary>
internal static class InterRunner
{
    public static readonly string RepositoryRoot = FindRepositoryRoot();

    public static readonly string GoldenMaster = Path.Combine(RepositoryRoot, "tests", "GoldenMaster");

    public static readonly string DataDirectory = Path.Combine(RepositoryRoot, "tests", "Quiddity.Pipeline.Tests", "Data");

    /// <summary>Where the tool's own pipelines are (upstream's <c>inter/Pipelines</c>, beside its executable).</summary>
    public static readonly string PathToInter = Path.Combine(RepositoryRoot, "upstream", "src", "inter");

    public static (int Exit, string Output) Run(params string[] args) => RunIn(null, args);

    /// <summary>Runs the tool as <see cref="Run"/> does, with relative paths taken from <paramref name="workingDirectory"/>.</summary>
    public static (int Exit, string Output) RunIn(string? workingDirectory, params string[] args)
    {
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, InterTool.InterTool.Identity)
        {
            PlatformName = "linux",
            WorkingDirectory = workingDirectory,
        };
        var code = InterTool.InterTool.Run(f, args, Pathnames.FromText(Str.NewFromWideString(Slashed(PathToInter))));
        return (code, Encoding.UTF8.GetString(Streams.AsUtf8String(output)));
    }

    /// <summary>A path written with <c>/</c>, as Quiddity writes paths.</summary>
    public static string Slashed(string path) => path.Replace('\\', '/');

    /// <summary>
    /// Output with the absolute path of a directory, as the tests give it, replaced by
    /// the relative path upstream's recipes give (the only difference the harness
    /// ignores: the reference outputs were recorded with relative paths).
    /// </summary>
    public static string Normalised(string output, string directory, string relative) =>
        output.Replace(Slashed(directory) + "/", relative);

    /// <summary>A new, empty directory for a test's output files.</summary>
    public static string ScratchDirectory()
    {
        var dir = Path.Combine(Path.GetTempPath(), "quiddity-pipeline-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    public static string ReadText(string path) => Encoding.UTF8.GetString(File.ReadAllBytes(path));

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
