// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;

namespace Quiddity.Command;

/// <summary>The verbs of the <c>quiddity</c> command, each done with the library as Cosm does it.</summary>
internal static partial class Verbs
{
    // new

    public static int New(IReadOnlyList<string> args, CommandConsole console)
    {
        var a = Arguments.Parse(args, [], ["author", "library"]);
        var given = a.OneTarget() ?? throw new UsageException("The new project or program needs a name.");
        var author = a.Value("author") ?? "";
        var folder = Path.GetDirectoryName(Path.GetFullPath(given, console.WorkingDirectory))!;
        var name = Path.GetFileName(Path.TrimEndingDirectorySeparator(given));
        if (Path.GetExtension(name).ToLowerInvariant() is ".inf" or ".i6")
        {
            Inform6Library? library = a.Value("library")?.ToLowerInvariant() switch
            {
                null or "none" => null,
                "standard" => Inform6Library.Standard,
                "punyinform" or "puny" => Inform6Library.PunyInform,
                var other => throw new UsageException($"There's no library \"{other}\": it can be standard or punyinform."),
            };
            var title = Path.GetFileNameWithoutExtension(name);
            if (Story.ProjectName(title).Length == 0) throw new UsageException($"\"{title}\" has nothing usable in a file's name.");
            var file = Path.Combine(folder, Story.ProjectName(title) + Path.GetExtension(name));
            if (File.Exists(file) || Directory.Exists(file)) return console.Fail($"{Shown(console, file)} already exists.");
            Directory.CreateDirectory(folder);
            File.WriteAllText(file, Inform6Libraries.NewProgram(title, author, library));
            console.Output.WriteLine($"Made {Shown(console, file)}");
            return Program.Succeeded;
        }
        if (a.Has("library")) throw new UsageException("--library is for Inform 6 programs, named NAME.inf.");
        var projectTitle = name.EndsWith(".inform", StringComparison.OrdinalIgnoreCase) ? name[..^".inform".Length] : name;
        if (Story.ProjectName(projectTitle).Length == 0) throw new UsageException($"\"{projectTitle}\" has nothing usable in a folder's name.");
        Directory.CreateDirectory(folder);
        var story = Story.CreateProject(folder, projectTitle, author.Length > 0 ? author : null);
        console.Output.WriteLine($"Made {Shown(console, story.ProjectPath!)}");
        return Program.Succeeded;
    }

    // build, release and check

    public static int Build(IReadOnlyList<string> args, CommandConsole console, CancellationToken cancellationToken)
    {
        var a = Arguments.Parse(args, ["rng", "verbose"], ["format"]);
        var target = Target.Resolve(a.OneTarget(), console.WorkingDirectory, TargetKind.Project, TargetKind.Program);
        if (target.Kind == TargetKind.Program)
        {
            if (a.Has("format") || a.Has("rng")) throw new UsageException("--format and --rng are for projects: give Inform 6 its own switches after \"--\".");
            var built = BuildProgram(target, a, console, cancellationToken);
            if (built.StoryFilePath is null) return Program.StoryFailed;
            console.Output.WriteLine($"Built {Shown(console, built.StoryFilePath)}");
            return Program.Succeeded;
        }
        NoPassedOn(a);
        var options = ProjectSettings.Of(target.Path).Options(console.BaseOptions);
        if (a.Format() is { } format) options = options with { Format = format };
        if (a.Has("rng") && !options.AdditionalArguments.Contains("-rng")) options = options with { AdditionalArguments = [.. options.AdditionalArguments, "-rng"] };
        var result = BuildProject(target, options, a.Has("verbose"), console, cancellationToken);
        if (!result.Succeeded) return Program.StoryFailed;
        console.Output.WriteLine($"Built {Shown(console, StoryFileOf(target, options.Format))}");
        return Program.Succeeded;
    }

    public static int Release(IReadOnlyList<string> args, CommandConsole console, CancellationToken cancellationToken)
    {
        var a = Arguments.Parse(args, ["verbose"], ["format"]);
        NoPassedOn(a);
        var target = Target.Resolve(a.OneTarget(), console.WorkingDirectory, TargetKind.Project);
        var settings = ProjectSettings.Of(target.Path);
        var here = console.WorkingDirectory;
        var options = settings.Options(console.BaseOptions);
        if (a.Format() is { } format) options = options with { Format = format };
        // A release never has predictable random numbers, as the apps release
        options = options with { Release = true, AdditionalArguments = [.. options.AdditionalArguments.Where(x => x != "-rng")] };
        var result = BuildProject(target, options, a.Has("verbose"), console, cancellationToken);
        if (!result.Succeeded) return Program.StoryFailed;
        if (settings.CreateBlorb && CopiedTo(result.Output, here) is { } copied && File.Exists(copied))
        {
            console.Output.WriteLine($"Released {Shown(console, copied)}");
            return Program.Succeeded;
        }
        // Not bound into a Blorb, the story file alone is released, into the same folder
        var z = options.Format == StoryFormat.ZMachine;
        var made = Path.Combine(target.Path, "Build", "output." + (settings.CreateBlorb ? (z ? "zblorb" : "gblorb") : (z ? "z8" : "ulx")));
        var folder = Path.Combine(MaterialsOf(target), "Release");
        Directory.CreateDirectory(folder);
        var released = Path.Combine(folder, target.Name + Path.GetExtension(made));
        File.Copy(made, released, overwrite: true);
        console.Output.WriteLine($"Released {Shown(console, released)}");
        return Program.Succeeded;
    }

    public static int Check(IReadOnlyList<string> args, CommandConsole console, CancellationToken cancellationToken)
    {
        var a = Arguments.Parse(args, [], []);
        var target = Target.Resolve(a.OneTarget(), console.WorkingDirectory, TargetKind.Project, TargetKind.Program);
        CompilationResult result;
        if (target.Kind == TargetKind.Program)
        {
            result = new CompilationContext(console.BaseOptions).CheckInform6(target.Path, a.PassedOn, cancellationToken: cancellationToken);
        }
        else
        {
            NoPassedOn(a);
            var options = ProjectSettings.Of(target.Path).Options(console.BaseOptions with { Index = false });
            using var progress = new ProgressLine(console);
            result = new CompilationContext(options).Compile(Story.FromProject(target.Path), progress, cancellationToken);
        }
        WriteProblems(result.Problems, target, console);
        var problems = result.Problems.Count(p => p.Severity == ProblemSeverity.Problem);
        if (!result.Succeeded && problems == 0) WriteToolOutput(result.Output, console);
        if (result.Succeeded)
            console.Output.WriteLine(result.Problems.Count == 0 ? "No problems." : $"No problems, {Counted(result.Problems.Count, "warning")}.");
        return result.Succeeded ? Program.Succeeded : Program.StoryFailed;
    }

    /// <summary>Builds a project, writing its problems, and, if it failed with none, what the tools printed.</summary>
    private static BuildResult BuildProject(Target target, CompilationOptions options, bool verbose, CommandConsole console,
        CancellationToken cancellationToken)
    {
        BuildResult result;
        using (var progress = new ProgressLine(console))
            result = new CompilationContext(options).Build(Story.FromProject(target.Path), progress, cancellationToken);
        if (verbose) console.Output.Write(result.Output);
        WriteProblems(result.Problems, target, console);
        if (!result.Succeeded && !verbose && !result.Problems.Any(p => p.Severity == ProblemSeverity.Problem))
            WriteToolOutput(result.Output, console);
        return result;
    }

    /// <summary>Builds an Inform 6 program, writing its errors and warnings.</summary>
    private static BuildResult BuildProgram(Target target, Arguments a, CommandConsole console, CancellationToken cancellationToken)
    {
        var result = new CompilationContext(console.BaseOptions).BuildInform6(target.Path, a.PassedOn, cancellationToken: cancellationToken);
        if (a.Has("verbose")) console.Output.Write(result.Output);
        WriteProblems(result.Problems, target, console);
        if (result.StoryFilePath is null && !a.Has("verbose") && !result.Problems.Any(p => p.Severity == ProblemSeverity.Problem))
            WriteToolOutput(result.Output, console);
        return result;
    }

    private static void NoPassedOn(Arguments a)
    {
        if (a.PassedOn.Count > 0) throw new UsageException("Switches after \"--\" are for Inform 6 programs.");
    }

    /// <summary>
    /// Writes problems one to a line, as compilers commonly write them, with each file given from
    /// the current folder: <c>Story.inform/Source/story.ni:6: problem PM_KindAsName: ...</c>.
    /// </summary>
    private static void WriteProblems(IReadOnlyList<Problem> problems, Target target, CommandConsole console)
    {
        foreach (var problem in problems)
        {
            var place = "";
            if (problem.Location is { } at)
            {
                var file = at.File;
                var full = Path.IsPathRooted(file) ? file
                    : target.Kind == TargetKind.Project ? Path.Combine(target.Path, file)
                    : Path.Combine(Path.GetDirectoryName(target.Path)!, file);
                place = (File.Exists(full) ? Shown(console, full) : file) + ":" + at.Line + ": ";
            }
            var kind = problem.Severity == ProblemSeverity.Warning ? "warning" : "problem";
            var code = problem.Code is null ? "" : " " + problem.Code;
            console.Output.WriteLine($"{place}{kind}{code}: {problem.Message.Replace("\n", "\n    ", StringComparison.Ordinal)}");
        }
    }

    /// <summary>What the tools printed, for a failure that gave no problem to explain it.</summary>
    private static void WriteToolOutput(string output, CommandConsole console)
    {
        var text = output.TrimEnd();
        console.Errors.WriteLine(text.Length > 0 ? text : "It failed, and the tools said nothing about why.");
    }

    /// <summary>A path as it's shown: from the current folder if it's within it, or else in full; always with "/".</summary>
    internal static string Shown(CommandConsole console, string path)
    {
        var relative = Path.GetRelativePath(console.WorkingDirectory, path);
        var shown = relative.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(relative) ? path : relative;
        return shown.Replace('\\', '/');
    }

    private static string Counted(int n, string what) => n == 1 ? $"1 {what}" : $"{n} {what}s";

    /// <summary>The story file a build of a project makes.</summary>
    private static string StoryFileOf(Target project, StoryFormat format) =>
        Path.Combine(project.Path, "Build", format == StoryFormat.ZMachine ? "output.z8" : "output.ulx");

    private static string MaterialsOf(Target project) =>
        Path.TrimEndingDirectorySeparator(project.Path)[..^".inform".Length] + ".materials";

    /// <summary>Where inblorb copied the Blorb, as it says in its output (<c>Copy blorb to: [[PATH]]</c>), from the folder the build ran in.</summary>
    private static string? CopiedTo(string output, string from) =>
        CopiedLine().Match(output) is { Success: true } m ? Path.GetFullPath(m.Groups[1].Value, from) : null;

    [GeneratedRegex(@"Copy blorb to: \[\[(.+?)\]\]")]
    private static partial Regex CopiedLine();

    // test

    public static int Test(IReadOnlyList<string> args, CommandConsole console, CancellationToken cancellationToken)
    {
        var a = Arguments.Parse(args, ["accept", "list"], []);
        NoPassedOn(a);
        // The first argument is the project if it names one; the rest are tests
        var names = a.Positional.ToList();
        string? given = null;
        if (names.Count > 0 && Target.Looks(names[0], console.WorkingDirectory))
        {
            given = names[0];
            names.RemoveAt(0);
        }
        var target = Target.Resolve(given, console.WorkingDirectory, TargetKind.Project);
        var tests = ProjectTests.Of(target.Path);
        if (a.Has("list"))
        {
            if (tests.Count == 0) console.Output.WriteLine(NoTests);
            foreach (var test in tests) console.Output.WriteLine($"{test.Name} (line {test.Line + 1} of story.ni)");
            return Program.Succeeded;
        }
        foreach (var name in names)
            if (!tests.Any(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)))
                throw new UsageException($"The project has no test \"{name}\".");
        if (tests.Count == 0)
        {
            console.Output.WriteLine(NoTests);
            return Program.Succeeded;
        }
        var run = names.Count == 0
            ? tests.Select(t => t.Name).ToList()
            : tests.Where(t => names.Any(n => string.Equals(t.Name, n, StringComparison.OrdinalIgnoreCase))).Select(t => t.Name).ToList();

        var options = ProjectSettings.Of(target.Path).Options(console.BaseOptions, forTesting: true);
        var built = BuildProject(target, options, false, console, cancellationToken);
        if (!built.Succeeded || built.StoryFile is null) return Program.StoryFailed;
        var playOptions = ProjectTests.PlayOptions(StoryFileOf(target, options.Format));
        var differ = 0;
        foreach (var name in run)
        {
            console.Progress($"Running test {name}");
            var output = ProjectTests.RunAsync(built.StoryFile, name, playOptions, cancellationToken).GetAwaiter().GetResult();
            console.EndProgress();
            if (a.Has("accept"))
            {
                ProjectTests.Accept(target.Path, name, output);
                console.Output.WriteLine($"test {name}: output accepted as what's expected");
                continue;
            }
            var judged = ProjectTests.Judge(target.Path, name, output);
            switch (judged.Outcome)
            {
                case TestOutcome.Passed:
                    console.Output.WriteLine($"test {name}: passed");
                    break;
                case TestOutcome.Recorded:
                    console.Output.WriteLine($"test {name}: recorded as what's expected, in {Shown(console, judged.ExpectedFile)}");
                    break;
                default:
                    differ++;
                    console.Output.WriteLine($"test {name}: differs from what's expected");
                    foreach (var line in judged.Report.Split('\n')) console.Output.WriteLine("    " + line.TrimEnd('\r'));
                    break;
            }
        }
        if (run.Count > 1 && !a.Has("accept"))
            console.Output.WriteLine(differ == 0 ? $"{run.Count} tests: none differs" : $"{run.Count} tests: {differ} differ{(differ == 1 ? "s" : "")}");
        return differ == 0 ? Program.Succeeded : Program.StoryFailed;
    }

    private const string NoTests = "The project has no tests: a sentence such as Test me with \"north / take ball\". makes one.";

    // play

    public static int Play(IReadOnlyList<string> args, CommandConsole console, CancellationToken cancellationToken)
    {
        var a = Arguments.Parse(args, ["no-status"], ["seed", "transcript", "width"]);
        var target = Target.Resolve(a.OneTarget(), console.WorkingDirectory, TargetKind.Project, TargetKind.Program, TargetKind.StoryFile);
        var seed = a.Number("seed", 0);
        var width = a.Number("width", 20);
        string storyFile;
        switch (target.Kind)
        {
            case TargetKind.Program:
                storyFile = BuildProgram(target, a, console, cancellationToken).StoryFilePath ?? "";
                if (storyFile.Length == 0) return Program.StoryFailed;
                break;
            case TargetKind.Project:
                NoPassedOn(a);
                var options = ProjectSettings.Of(target.Path).Options(console.BaseOptions);
                if (!BuildProject(target, options, false, console, cancellationToken).Succeeded) return Program.StoryFailed;
                storyFile = StoryFileOf(target, options.Format);
                break;
            default:
                NoPassedOn(a);
                storyFile = target.Path;
                break;
        }
        var player = new TerminalPlayer(console, width, !a.Has("no-status"), a.Value("transcript"));
        return player.Play(storyFile, seed, cancellationToken);
    }
}

/// <summary>
/// Shows a build's progress on one line of the terminal, as it goes, and clears it when done.
/// Reported on the thread doing the work, unlike <see cref="Progress{T}"/>, so that nothing
/// is shown after it's cleared.
/// </summary>
internal sealed class ProgressLine(CommandConsole console) : IProgress<CompilationProgress>, IDisposable
{
    private readonly Lock gate = new();
    private bool done;

    public void Report(CompilationProgress value)
    {
        lock (gate)
        {
            if (done) return;
            console.Progress(value.Percent is { } percent ? $"{value.Stage} ({percent}%)" : value.Stage);
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            done = true;
            console.EndProgress();
        }
    }
}
