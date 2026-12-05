using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Supervisor.Tests;

/// <summary>
/// Runs the <c>inbuild</c> tool in-process, as upstream's test recipes run it, with
/// standard output and standard error going to the same place (<c>&gt;$A 2&gt;&amp;1</c>).
/// </summary>
internal static class InbuildRunner
{
    public static readonly string RepositoryRoot = FindRepositoryRoot();

    public static readonly string GoldenMaster = Path.Combine(RepositoryRoot, "tests", "GoldenMaster");

    public static readonly string DataDirectory = Path.Combine(RepositoryRoot, "tests", "Quiddity.Supervisor.Tests", "Data");

    /// <summary>
    /// Runs the tool, as if installed at <c>inbuild</c> (relative to the working
    /// directory), with shell commands quoted as on the reference platform.
    /// </summary>
    public static (int Exit, string Output) Run(params string[] args) => RunIn(null, args);

    /// <summary>Runs the tool as <see cref="Run"/> does, with relative paths taken from <paramref name="workingDirectory"/>.</summary>
    public static (int Exit, string Output) RunIn(string? workingDirectory, params string[] args)
    {
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, InbuildTool.InbuildTool.Identity)
        {
            PlatformName = "linux",
            WorkingDirectory = workingDirectory,
        };
        f.Shell.CommandQuoteCharacter = '\'';
        var code = InbuildTool.InbuildTool.Run(f, args, Pathnames.FromText(Str.Literal("inbuild")));
        return (code, Encoding.UTF8.GetString(Streams.AsUtf8String(output)));
    }

    /// <summary>A path written with <c>/</c>, as Quiddity writes paths.</summary>
    public static string Slashed(string path) => path.Replace('\\', '/');

    /// <summary>
    /// Output with the absolute path of a directory, as the tests give it, replaced by
    /// the relative path upstream's recipes give.
    /// </summary>
    public static string Normalised(string output, string directory, string relative) =>
        output.Replace(Slashed(directory) + "/", relative);

    public static string ReadText(string path) => Encoding.UTF8.GetString(File.ReadAllBytes(path));

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
