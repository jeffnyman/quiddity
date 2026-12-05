// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Cli;
using Quiddity.Foundation;
using Quiddity.InbuildTool;
using Quiddity.Supervisor;

namespace Quiddity.Embedding;

/// <summary>
/// Runs the Inform 7 toolchain within a program, as a language server or a game engine
/// might: <see cref="Compile"/> translates a story's source text to Inform 6, reporting
/// any problems, and <see cref="Build"/> goes on to a story file, and on release a Blorb,
/// as <c>quiddity-inbuild -build</c> does. Each call is a run of its own, writing nothing
/// to the console, and a context holds nothing but its options, so one context may be used
/// from several threads at once, and several contexts side by side; two runs at once
/// should not use the same project, though they may share the built-in resources.
/// </summary>
public sealed class CompilationContext
{
    /// <summary>A context with the given options, or the defaults.</summary>
    public CompilationContext(CompilationOptions? options = null)
    {
        Options = options ?? new CompilationOptions();
    }

    /// <summary>How this context compiles and builds.</summary>
    public CompilationOptions Options { get; }

    /// <summary>Where <c>inbuild</c> takes itself to be installed, which reaches the commands it prints (for the tests).</summary>
    internal Pathname? PathToInbuild { get; init; }

    /// <summary>Called on the foundation of each run, of the compiler or of <c>inbuild</c>, before it starts (for the tests).</summary>
    internal Action<FoundationModule>? PrepareFoundation { get; init; }

    /// <summary>Called on the tools a build runs within itself (for the tests).</summary>
    internal Action<InProcessTools>? ConfigureTools { get; init; }

    /// <summary>
    /// Translates a story's source text to Inform 6, as <c>quiddity</c> (upstream's
    /// <c>inform7</c>) does with <c>-project</c>. The result carries what was printed,
    /// including any problems, the Inform 6 code if the translation succeeded, and the
    /// report of the run.
    /// </summary>
    public CompilationResult Compile(Story story)
    {
        ArgumentNullException.ThrowIfNull(story);
        using var project = Project.For(story, Options.WorkingDirectory);
        var args = CommonArguments();
        args.Add(Options.Format == StoryFormat.ZMachine ? "-format=Inform6/16" : "-format=Inform6/32");
        if (Options.Release) args.Add("-release");
        args.AddRange(Options.AdditionalArguments);
        args.AddRange(["-project", project.Path]);

        var (f, output) = NewFoundation(InformTool.Identity);
        PrepareFoundation?.Invoke(f);
        var problems = new Problem.Collector(project.WithinProject);
        var code = InformTool.Run(f, args, configure: cm => cm.ProblemIssued = problems.Add);
        var succeeded = code == 0;
        return new CompilationResult
        {
            Succeeded = succeeded,
            ExitCode = code,
            Output = Text(output),
            Problems = problems.Problems,
            InformSix = succeeded ? project.ReadText("Build/auto.inf") : null,
            ProblemsReport = project.ReadText("Build/Problems.html"),
        };
    }

    /// <summary>
    /// Builds a story, as <c>quiddity-inbuild -build</c> does: translating its source text,
    /// compiling the Inform 6 to a story file, and on release binding that into a Blorb
    /// with the project's release materials. The kits the story needs are compiled first,
    /// if they have not been. The build succeeds only if every tool it runs does.
    /// </summary>
    public BuildResult Build(Story story)
    {
        ArgumentNullException.ThrowIfNull(story);
        using var project = Project.For(story, Options.WorkingDirectory);
        var args = CommonArguments();
        if (Options.Format == StoryFormat.ZMachine) args.Add("-format=Inform6/16");
        if (Options.Release) args.Add("-release");
        args.AddRange(Options.AdditionalArguments);
        args.AddRange(["-build", "-project", project.Path]);

        var (f, output) = NewFoundation(InbuildTool.InbuildTool.Identity);
        PrepareFoundation?.Invoke(f);
        var problems = new Problem.Collector(project.WithinProject);
        var succeededTools = new HashSet<string>(StringComparer.Ordinal);
        var failed = false;
        var code = InbuildTool.InbuildTool.Run(f, args, PathToInbuild, configureTools: tools =>
        {
            tools.Completed = (tool, exit) =>
            {
                if (exit == 0) succeededTools.Add(tool);
                else failed = true;
            };
            tools.PrepareCompiler = cm => cm.ProblemIssued = problems.Add;
            ConfigureTools?.Invoke(tools);
        });

        // A project on disk may hold the outputs of an earlier build, so only what a tool
        // made in this one is read
        var translated = succeededTools.Contains("inform7");
        var compiled = succeededTools.Contains("inform6");
        var bound = succeededTools.Contains("inblorb");
        var z = Options.Format == StoryFormat.ZMachine;
        var storyFile = compiled ? project.ReadBytes(z ? "Build/output.z8" : "Build/output.ulx") : null;
        var blorb = bound ? project.ReadBytes(z ? "Build/output.zblorb" : "Build/output.gblorb") : null;
        var succeeded = code == 0 && !failed && storyFile is not null && (!Options.Release || blorb is not null);
        return new BuildResult
        {
            Succeeded = succeeded,
            ExitCode = code,
            Output = Text(output),
            Problems = problems.Problems,
            InformSix = translated ? project.ReadText("Build/auto.inf") : null,
            ProblemsReport = project.ReadText("Build/Problems.html"),
            StoryFile = storyFile,
            Blorb = blorb,
        };
    }

    /// <summary>The arguments every run is given: where the resources are.</summary>
    private List<string> CommonArguments()
    {
        var args = new List<string> { "-internal", InternalDirectory() };
        if (Options.ExternalDirectory is { } external) args.AddRange(["-external", external]);
        return args;
    }

    private string InternalDirectory()
    {
        if (Options.InternalDirectory is { } given) return given;
        var installed = Path.Combine(AppContext.BaseDirectory, "Internal");
        if (!Directory.Exists(installed))
            throw new InvalidOperationException(
                $"Inform's built-in resources were not found at '{installed}': set CompilationOptions.InternalDirectory.");
        return Slashed(installed);
    }

    /// <summary>A foundation for a run, writing both its output streams to one in memory, as a console shows them.</summary>
    private (FoundationModule F, TextStream Output) NewFoundation(ToolIdentity identity)
    {
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, identity) { WorkingDirectory = Options.WorkingDirectory };
        return (f, output);
    }

    private static string Text(TextStream output) => Encoding.UTF8.GetString(Streams.AsUtf8String(output));

    private static string Slashed(string path) => path.Replace('\\', '/');

    /// <summary>The project a run compiles: the story's own, or one made for its source text and removed afterward.</summary>
    private sealed class Project : IDisposable
    {
        private readonly string? workingDirectory;
        private readonly string? temporary;

        private Project(string path, string? workingDirectory, string? temporary)
        {
            Path = path;
            this.workingDirectory = workingDirectory;
            this.temporary = temporary;
        }

        /// <summary>The path of the project, as given to the tools.</summary>
        public string Path { get; }

        public static Project For(Story story, string? workingDirectory)
        {
            if (story.ProjectPath is { } path) return new Project(path, workingDirectory, null);
            var temporary = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "quiddity-" + Guid.NewGuid().ToString("N"));
            var project = System.IO.Path.Combine(temporary, "Story.inform");
            Directory.CreateDirectory(System.IO.Path.Combine(project, "Source"));
            File.WriteAllText(System.IO.Path.Combine(project, "Source", "story.ni"), story.SourceText, new UTF8Encoding(false));
            File.WriteAllText(System.IO.Path.Combine(project, "uuid.txt"), ProjectBundleManager.NewIfid() + "\n");
            return new Project(Slashed(project), workingDirectory, temporary);
        }

        /// <summary>Where a file of the project is on this computer.</summary>
        private string HostPath(string relative)
        {
            var path = System.IO.Path.Combine(Path, relative);
            return workingDirectory is null ? path : System.IO.Path.Combine(workingDirectory, path);
        }

        public string? ReadText(string relative)
        {
            var bytes = ReadBytes(relative);
            return bytes is null ? null : Encoding.UTF8.GetString(bytes);
        }

        /// <summary>
        /// A file named in a problem, relative to the project if it is within it: the compiler
        /// removes the project's path from such names, leaving the slash before the rest.
        /// </summary>
        public string WithinProject(string file) =>
            file.StartsWith('/') && File.Exists(HostPath(file[1..])) ? file[1..] : file;

        public byte[]? ReadBytes(string relative)
        {
            var path = HostPath(relative);
            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }

        public void Dispose()
        {
            if (temporary is null) return;
            try
            {
                Directory.Delete(temporary, true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
