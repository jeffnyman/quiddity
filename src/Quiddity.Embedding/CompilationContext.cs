// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Cli;
using Quiddity.Foundation;
using Quiddity.InbuildTool;
using Quiddity.Supervisor;

namespace Quiddity;

/// <summary>
/// Runs the Inform 7 toolchain within a program, as a language server or a game engine
/// might: <see cref="Compile"/> translates a story's source text to Inform 6, reporting
/// any problems, and <see cref="Build"/> goes on to a story file, and on release a Blorb,
/// as <c>quiddity-inbuild -build</c> does. Each call is a run of its own, writing nothing
/// to the console, and a context holds nothing but its options, so one context may be used
/// from several threads at once, and several contexts side by side; two runs at once
/// should not use the same project, though they may share the built-in resources.
/// </summary>
public sealed partial class CompilationContext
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
    /// report of the run, and the story's index unless <see cref="CompilationOptions.Index"/>
    /// is off.
    /// </summary>
    /// <param name="story">The story to compile.</param>
    /// <param name="progress">Told how far the compilation has got, as it goes.</param>
    /// <param name="cancellationToken">
    /// Cancels the compilation, which then throws <see cref="OperationCanceledException"/>,
    /// leaving behind no open file, and nothing a later run would use: a project on disk
    /// may be left with some of its outputs rewritten, as after a failed compilation.
    /// </param>
    public CompilationResult Compile(Story story, IProgress<CompilationProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(story);
        cancellationToken.ThrowIfCancellationRequested();
        using var project = Project.For(story, Options.WorkingDirectory);
        var args = CommonArguments();
        args.Add(Options.Format == StoryFormat.ZMachine ? "-format=Inform6/16" : "-format=Inform6/32");
        if (Options.Release) args.Add("-release");
        if (!Options.Index) args.Add("-no-index");
        args.AddRange(Options.AdditionalArguments);
        args.AddRange(["-project", project.Path]);

        var (f, output) = NewFoundation(InformTool.Identity, cancellationToken);
        PrepareFoundation?.Invoke(f);
        var problems = new Problem.Collector(project.WithinProject);
        var started = DateTime.UtcNow;
        var code = InformTool.Run(f, args, configure: cm =>
        {
            cm.ProblemIssued = problems.Add;
            if (progress is not null) cm.ProgressReported = (pc, stage) => progress.Report(new CompilationProgress(stage, pc));
        });
        var succeeded = code == 0;
        return new CompilationResult
        {
            Succeeded = succeeded,
            ExitCode = code,
            Output = Text(output),
            Problems = problems.Problems,
            InformSix = succeeded ? project.ReadText("Build/auto.inf") : null,
            ProblemsReport = project.ReadText("Build/Problems.html"),
            Index = succeeded && Options.Index ? project.ReadIndex(started) : null,
        };
    }

    /// <summary>
    /// Builds a story, as <c>quiddity-inbuild -build</c> does: translating its source text,
    /// compiling the Inform 6 to a story file, and on release binding that into a Blorb
    /// with the project's release materials. The kits the story needs are compiled first,
    /// if they have not been. The build succeeds only if every tool it runs does.
    /// </summary>
    /// <param name="story">The story to build.</param>
    /// <param name="progress">Told how far the build has got: each tool as it begins, and the compiler's stages.</param>
    /// <param name="cancellationToken">
    /// Cancels the build, as for <see cref="Compile"/>. A kit being compiled is finished
    /// first, or abandoned before any of it is written.
    /// </param>
    public BuildResult Build(Story story, IProgress<CompilationProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(story);
        cancellationToken.ThrowIfCancellationRequested();
        using var project = Project.For(story, Options.WorkingDirectory);
        var args = CommonArguments();
        if (Options.Format == StoryFormat.ZMachine) args.Add("-format=Inform6/16");
        if (Options.Release) args.Add("-release");
        args.AddRange(Options.AdditionalArguments);
        args.AddRange(["-build", "-project", project.Path]);

        var (f, output) = NewFoundation(InbuildTool.InbuildTool.Identity, cancellationToken);
        PrepareFoundation?.Invoke(f);
        var problems = new Problem.Collector(project.WithinProject);
        var started = DateTime.UtcNow;
        var succeededTools = new HashSet<string>(StringComparer.Ordinal);
        var failed = false;
        var code = InbuildTool.InbuildTool.Run(f, args, PathToInbuild, configureTools: tools =>
        {
            tools.Completed = (tool, exit) =>
            {
                if (exit == 0) succeededTools.Add(tool);
                else failed = true;
            };
            tools.PrepareCompiler = cm =>
            {
                cm.ProblemIssued = problems.Add;
                if (progress is not null) cm.ProgressReported = (pc, stage) => progress.Report(new CompilationProgress(stage, pc));
            };
            if (progress is not null) tools.Starting = (tool, toolArgs) => progress.Report(new CompilationProgress(Beginning(tool, toolArgs), null));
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
            Index = translated ? project.ReadIndex(started) : null,
            StoryFile = storyFile,
            Blorb = blorb,
        };
    }

    /// <summary>What a tool run by a build is beginning to do, for <see cref="CompilationProgress"/>.</summary>
    private static string Beginning(string tool, IReadOnlyList<string> args)
    {
        switch (tool)
        {
            case "inter":
                var kit = args.ToList().IndexOf("-build-kit");
                return kit >= 0 && kit + 1 < args.Count
                    ? "Compiling the kit " + Path.GetFileName(args[kit + 1].TrimEnd('/', '\\'))
                    : "Running inter";
            case "inform7": return "Translating the source text";
            case "inform6": return "Compiling the Inform 6 code";
            case "inblorb": return "Binding the Blorb";
            default: return "Running " + tool;
        }
    }

    /// <summary>
    /// Installs an extension into a project's materials folder, as the Inform apps do
    /// (upstream's <c>inbuild -project P -install X</c>). This is done in two steps: first
    /// unconfirmed, which changes nothing and reports what would be done, and then, if the
    /// author agrees, confirmed. The report is an HTML page.
    /// </summary>
    /// <param name="story">The project, which must be on disk.</param>
    /// <param name="extension">The extension: an <c>.i7x</c> file, an <c>.i7xd</c> directory, or a zip of one.</param>
    /// <param name="confirmed">Whether to make the change, or only report on it.</param>
    public ExtensionResult InstallExtension(Story story, string extension, bool confirmed = false) =>
        ChangeExtension(story, "-install", extension, confirmed);

    /// <summary>
    /// Removes an extension from a project's materials folder (upstream's <c>-uninstall</c>),
    /// in two steps as <see cref="InstallExtension"/> does.
    /// </summary>
    /// <param name="story">The project, which must be on disk.</param>
    /// <param name="extension">The extension, as installed in the project's materials folder.</param>
    /// <param name="confirmed">Whether to make the change, or only report on it.</param>
    public ExtensionResult UninstallExtension(Story story, string extension, bool confirmed = false) =>
        ChangeExtension(story, "-uninstall", extension, confirmed);

    /// <summary>
    /// Converts an extension in a project's materials folder from a single <c>.i7x</c>
    /// file to the directory format <c>.i7xd</c> (upstream's <c>-run-moderniser</c>), in
    /// two steps as <see cref="InstallExtension"/> does.
    /// </summary>
    /// <param name="story">The project, which must be on disk.</param>
    /// <param name="extension">The extension, as installed in the project's materials folder.</param>
    /// <param name="confirmed">Whether to make the change, or only report on it.</param>
    public ExtensionResult ModerniseExtension(Story story, string extension, bool confirmed = false) =>
        ChangeExtension(story, "-run-moderniser", extension, confirmed);

    private ExtensionResult ChangeExtension(Story story, string action, string extension, bool confirmed)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentException.ThrowIfNullOrEmpty(extension);
        if (story.ProjectPath is null)
            throw new ArgumentException("Extensions can be installed only in a project on disk.", nameof(story));
        var report = Path.Combine(Path.GetTempPath(), "quiddity-" + Guid.NewGuid().ToString("N") + ".html");
        try
        {
            var args = CommonArguments();
            args.AddRange(Options.AdditionalArguments);
            args.AddRange(["-project", story.ProjectPath, action, extension, "-results", Slashed(report)]);
            if (confirmed) args.Add("-confirmed");
            var (f, output) = NewFoundation(InbuildTool.InbuildTool.Identity, default);
            PrepareFoundation?.Invoke(f);
            var code = InbuildTool.InbuildTool.Run(f, args, PathToInbuild);
            return new ExtensionResult
            {
                Succeeded = code == 0,
                ExitCode = code,
                Output = Text(output),
                Report = File.Exists(report) ? File.ReadAllText(report) : null,
            };
        }
        finally
        {
            File.Delete(report);
        }
    }

    /// <summary>
    /// Tests the examples and test cases of an extension in directory format, as the
    /// Inform apps do when asked to from the extension's documentation: by running intest
    /// in extension mode, with Inform's own recipes (<c>Internal/Delia</c>). Each case is
    /// compiled, made into a story file and played, all within this process, and its
    /// transcript compared with the one blessed for it (<c>CASE--I.txt</c> beside it), or
    /// blessed, reblessed or cursed instead. The examples are those in the extension's
    /// <c>Documentation/Examples</c>, and the test cases those in <c>Documentation/Tests</c>;
    /// the extension is found where it is, in the materials or nest which holds it.
    /// </summary>
    /// <param name="extension">The extension: an <c>.i7xd</c> directory.</param>
    /// <param name="action">What to do.</param>
    /// <param name="testCase">The case, by name (such as <c>Alpha</c>), or <c>all</c>, <c>examples</c> or <c>cases</c>.</param>
    /// <param name="cancellationToken">Cancels the run between the steps of its cases.</param>
    public ExtensionTestResult TestExtension(string extension, ExtensionTestAction action, string testCase = "all",
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(extension);
        ArgumentException.ThrowIfNullOrEmpty(testCase);
        var scratch = Path.Combine(Path.GetTempPath(), "quiddity-" + Guid.NewGuid().ToString("N"));
        var workspace = Path.Combine(scratch, "Workspace");
        var report = Path.Combine(scratch, "Test.html");
        Directory.CreateDirectory(workspace);
        try
        {
            var args = new List<string>
            {
                Slashed(Path.TrimEndingDirectorySeparator(extension)),
                "-internal", InternalDirectory(), "-results", Slashed(report),
            };
            foreach (var setting in IntestPrograms.Settings) args.AddRange(["-set", setting]);
            args.AddRange(["-workspace", Slashed(workspace), "-threads=" + IntestThreads, "-no-colours"]);
            args.AddRange([action switch
            {
                ExtensionTestAction.Bless => "-bless",
                ExtensionTestAction.Rebless => "-rebless",
                ExtensionTestAction.Curse => "-curse",
                _ => "-test",
            }, testCase]);
            var (f, output) = NewFoundation(Intest.IntestModule.Identity, cancellationToken);
            PrepareFoundation?.Invoke(f);
            _ = new IntestPrograms(f) { FixedTime = IntestTime, PrepareFoundation = PrepareFoundation };
            var code = Intest.IntestModule.Run(f, args);
            return new ExtensionTestResult
            {
                Succeeded = code == 0,
                ExitCode = code,
                Output = Text(output),
                Report = File.Exists(report) ? File.ReadAllText(report) : null,
            };
        }
        finally
        {
            try
            {
                Directory.Delete(scratch, recursive: true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    /// <summary>How many cases <see cref="TestExtension"/> tests at once.</summary>
    private static int IntestThreads => Math.Clamp(Environment.ProcessorCount / 2, 1, 4);

    /// <summary>
    /// The time the stories see when <see cref="TestExtension"/> plays them,
    /// 2025-01-01 00:00:00 UTC, as when Quiddity runs a project's tests, so that a
    /// transcript does not change from one day to the next.
    /// </summary>
    internal const long IntestTime = 1735689600;

    /// <summary>
    /// Makes the manuals the Inform apps show, Writing with Inform and The Recipe Book,
    /// as HTML pages, as upstream's build makes them for the apps (<c>inbuild -document-set
    /// D -document-to T</c>): from the Markdown of a documentation set, such as the
    /// snapshot's <c>upstream/resources/Documentation</c>. The pages refer to their images
    /// as the apps do, as <c>inform:/doc_images/...</c>.
    /// </summary>
    /// <param name="documentationSet">The documentation set: the folder holding <c>Writing with Inform.md</c> and the rest.</param>
    /// <param name="destination">The folder the pages are written into, which must exist.</param>
    public DocumentationResult MakeDocumentation(string documentationSet, string destination)
    {
        ArgumentException.ThrowIfNullOrEmpty(documentationSet);
        ArgumentException.ThrowIfNullOrEmpty(destination);
        var args = CommonArguments();
        args.AddRange(["-document-set", Slashed(documentationSet), "-document-to", Slashed(destination)]);
        var (f, output) = NewFoundation(InbuildTool.InbuildTool.Identity, default);
        PrepareFoundation?.Invoke(f);
        var code = InbuildTool.InbuildTool.Run(f, args, PathToInbuild);
        return new DocumentationResult { Succeeded = code == 0, ExitCode = code, Output = Text(output) };
    }

    /// <summary>
    /// Writes a copy of a built project's Index which any web browser can show, as
    /// <c>quiddity-inbuild -browser-index</c> does, into <c>Browser Index</c> in the project's
    /// materials folder, replacing any copy there; and returns the path of its front page,
    /// <c>index.html</c>. Its images, its links to the source, to the manuals and to
    /// extensions' documentation, and its paste buttons all work in a browser; the
    /// compiler's own Index is unchanged. The manuals it links to are a copy made for
    /// browsers, made the first time they are needed and kept, for every project, in the
    /// user's local application data (<c>Quiddity/Browser Manuals</c>).
    /// </summary>
    /// <param name="project">The project: its <c>.inform</c> folder, which a build has given an Index.</param>
    /// <param name="resources">
    /// The folder holding the sources of the manuals (<c>Documentation</c>, as given to
    /// <see cref="MakeDocumentation"/>) and Inform's images (<c>Imagery</c>), such as the
    /// snapshot's <c>upstream/resources</c>.
    /// </param>
    /// <exception cref="InvalidOperationException">The project has no Index yet, or the manuals could not be made.</exception>
    public string WriteBrowserIndex(string project, string resources) =>
        WriteBrowserIndex(project, resources, InbuildTool.BrowserIndex.ManualsFolder);

    /// <summary>
    /// Writes a copy of a built project's Index for a web browser, as
    /// <see cref="WriteBrowserIndex(string, string)"/> does, with the manuals for browsers kept
    /// in <paramref name="manualsFolder"/> rather than the user's local application data.
    /// </summary>
    /// <param name="project">The project: its <c>.inform</c> folder, which a build has given an Index.</param>
    /// <param name="resources">The folder holding the sources of the manuals and Inform's images.</param>
    /// <param name="manualsFolder">Where the manuals for browsers are kept.</param>
    /// <exception cref="InvalidOperationException">The project has no Index yet, or the manuals could not be made.</exception>
    public string WriteBrowserIndex(string project, string resources, string manualsFolder)
    {
        ArgumentException.ThrowIfNullOrEmpty(project);
        ArgumentException.ThrowIfNullOrEmpty(resources);
        ArgumentException.ThrowIfNullOrEmpty(manualsFolder);
        var bundle = Path.GetFullPath(project).TrimEnd('/', '\\');
        // The materials folder is beside the project, named as it is but ending .materials
        var leaf = Path.GetFileName(bundle);
        var dot = leaf.LastIndexOf('.');
        var materials = Path.Combine(Path.GetDirectoryName(bundle)!, (dot > 0 ? leaf[..dot] : leaf) + ".materials");
        var set = Path.Combine(resources, "Documentation");
        return InbuildTool.BrowserIndex.Write(bundle, materials, Path.GetFullPath(resources), destination =>
        {
            var made = MakeDocumentation(set, destination);
            if (!made.Succeeded) throw new InvalidOperationException("the manuals could not be made: " + made.Output);
        }, manualsFolder);
    }

    /// <summary>
    /// Where the manuals for browsers are kept unless another folder is given: in the user's
    /// local application data, <c>Quiddity/Browser Manuals</c>.
    /// </summary>
    public static string BrowserManualsFolder => InbuildTool.BrowserIndex.ManualsFolder;

    /// <summary>
    /// Makes the manuals, Writing with Inform and The Recipe Book, as pages any web browser
    /// can show, with their images, as the browser Index links to them; and returns the path
    /// of their front page, <c>index.html</c>. They are made the first time they are needed
    /// and kept, in the user's local application data (<c>Quiddity/Browser Manuals</c>)
    /// unless another folder is given, and made again only for a new version of Quiddity.
    /// </summary>
    /// <param name="resources">
    /// The folder holding the sources of the manuals (<c>Documentation</c>) and Inform's
    /// images (<c>Imagery</c>), such as the snapshot's <c>upstream/resources</c>.
    /// </param>
    /// <param name="manualsFolder">Where they are kept, if not in the user's local application data.</param>
    /// <exception cref="InvalidOperationException">The manuals' sources are not in <paramref name="resources"/>, or they could not be made.</exception>
    public string MakeBrowserManuals(string resources, string? manualsFolder = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(resources);
        var set = Path.Combine(resources, "Documentation");
        var folder = InbuildTool.BrowserIndex.Manuals(Path.GetFullPath(resources), destination =>
        {
            var made = MakeDocumentation(set, destination);
            if (!made.Succeeded) throw new InvalidOperationException("the manuals could not be made: " + made.Output);
        }, manualsFolder ?? InbuildTool.BrowserIndex.ManualsFolder)
            ?? throw new InvalidOperationException($"the manuals' sources are not in {resources}");
        return Path.Combine(folder, "index.html");
    }

    /// <summary>The arguments every run is given: where the resources are.</summary>
    private List<string> CommonArguments()
    {
        var args = new List<string> { "-internal", InternalDirectory() };
        if (Options.ExternalDirectory is { } external) args.AddRange(["-external", external]);
        if (Options.LegacyExtensionsDirectory is { } legacy) args.AddRange(["-deprecated-external", legacy]);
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
    private (FoundationModule F, TextStream Output) NewFoundation(ToolIdentity identity, CancellationToken cancellation)
    {
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, identity)
        {
            WorkingDirectory = Options.WorkingDirectory,
            Cancellation = cancellation,
        };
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

        /// <summary>
        /// The files of the project's index written since <paramref name="since"/>, by their
        /// paths within it; null if there are none. (A project on disk may hold an earlier
        /// index, which the compiler's does not wholly replace.)
        /// </summary>
        public IReadOnlyDictionary<string, string>? ReadIndex(DateTime since)
        {
            var index = HostPath("Index");
            if (!Directory.Exists(index)) return null;
            var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var file in Directory.EnumerateFiles(index, "*", SearchOption.AllDirectories))
                if (File.GetLastWriteTimeUtc(file) >= since)
                    files[System.IO.Path.GetRelativePath(index, file).Replace('\\', '/')] = File.ReadAllText(file);
            return files.Count == 0 ? null : files;
        }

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
