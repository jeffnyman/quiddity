// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Reflection;
using System.Text;

namespace Quiddity.Command;

/// <summary>
/// The <c>quiddity</c> command: <c>quiddity VERB [TARGET] [OPTIONS]</c>, a verb for each thing
/// an author does (making, building, releasing, playing, testing and checking a story), each
/// done with the library as Cosm does it. Given upstream's flags instead of a verb (its first
/// argument begins with a dash), it is the compiler, exactly as upstream's <c>inform7</c>.
/// See <c>docs/architecture/command-line.md</c>.
/// </summary>
public static class Program
{
    /// <summary>The command did what it was asked.</summary>
    public const int Succeeded = 0;

    /// <summary>The story has problems, or a test differs from what is expected.</summary>
    public const int StoryFailed = 1;

    /// <summary>The command was wrong: an unknown verb or option, or a missing target.</summary>
    public const int Misused = 2;

    /// <summary>Something failed that isn't the story's fault: a file that can't be read, say.</summary>
    public const int Broke = 3;

    /// <summary>Runs the command from the console.</summary>
    public static int Main(string[] args)
    {
        if (args.Length > 0 && args[0].StartsWith('-') && args[0] is not ("--help" or "-h" or "--version"))
            return Cli.InformTool.Main(args);
        Console.OutputEncoding = new UTF8Encoding(false);
        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            // The first Ctrl+C stops what's running, as cleanly as it can; a second ends the program
            if (cancellation.IsCancellationRequested) return;
            e.Cancel = true;
            cancellation.Cancel();
        };
        var console = new CommandConsole(Console.Out, Console.Error, Directory.GetCurrentDirectory(), new CompilationOptions())
        {
            Input = Console.In,
            Typing = !Console.IsInputRedirected,
            Terminal = !Console.IsOutputRedirected,
        };
        return Run(args, console, cancellation.Token);
    }

    /// <summary>Runs the command with these arguments (excluding the program's name), as the console says.</summary>
    internal static int Run(IReadOnlyList<string> args, CommandConsole console, CancellationToken cancellationToken = default)
    {
        var (output, errors) = (console.Output, console.Errors);
        if (args.Count == 0 || args[0] is "help" or "--help" or "-h")
        {
            if (args.Count > 1) return Help(args[1], output, errors);
            output.Write(Usage);
            return args.Count == 0 ? Misused : Succeeded;
        }
        if (args[0] == "--version")
        {
            output.WriteLine("quiddity " + Version);
            return Succeeded;
        }
        var verb = args[0];
        var rest = args.Skip(1).ToList();
        if (rest.Contains("--help") || rest.Contains("-h")) return Help(verb, output, errors);
        try
        {
            return verb switch
            {
                "new" => Verbs.New(rest, console),
                "build" => Verbs.Build(rest, console, cancellationToken),
                "release" => Verbs.Release(rest, console, cancellationToken),
                "check" => Verbs.Check(rest, console, cancellationToken),
                "test" => Verbs.Test(rest, console, cancellationToken),
                "play" => Verbs.Play(rest, console, cancellationToken),
                "extension" => Verbs.Extension(rest, console, cancellationToken),
                "index" => Verbs.Index(rest, console),
                "docs" => Verbs.Docs(rest, console),
                _ => console.Misuse($"There's no verb \"{verb}\". Try \"quiddity help\"."),
            };
        }
        catch (UsageException e)
        {
            return console.Misuse(e.Message + $" Try \"quiddity help {verb}\".");
        }
        catch (OperationCanceledException)
        {
            errors.WriteLine("Stopped.");
            return Broke;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or NotSupportedException)
        {
            errors.WriteLine("quiddity: " + e.Message);
            return Broke;
        }
    }

    private static int Help(string verb, TextWriter output, TextWriter errors)
    {
        if (VerbHelp.TryGetValue(verb, out var text))
        {
            output.Write(text);
            return Succeeded;
        }
        errors.WriteLine($"quiddity: there's no verb \"{verb}\". Try \"quiddity help\".");
        return Misused;
    }

    /// <summary>The version of Quiddity, from its release's tag.</summary>
    internal static string Version =>
        typeof(Program).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "?";

    private const string Usage = """
        Usage: quiddity VERB [TARGET] [OPTIONS]

        Verbs:
          new       Make an Inform 7 project or an Inform 6 program
          build     Build a project or program to a story file
          release   Build a project for release
          play      Play a project, program or story file in the terminal
          test      Run a project's tests
          check     Report problems without making a story file
          extension Install, uninstall, modernize or test an extension
          index     Write a project's Index for a web browser
          docs      Open the manuals in a web browser

        TARGET is an Inform 7 project (Story.inform, its .materials folder, or a folder
        inside it) or an Inform 6 program (Story.inf). Without one, it's the project the
        current folder is in, or the only project in the current folder.

        "quiddity help VERB" says more about a verb. "quiddity --version" gives the version.
        Given upstream's flags instead of a verb (quiddity -source story.ni ...), quiddity is
        the compiler, as upstream's inform7.

        """;

    private static readonly Dictionary<string, string> VerbHelp = new(StringComparer.Ordinal)
    {
        ["new"] = """
            Usage: quiddity new NAME[.inform] [--author NAME]
                   quiddity new NAME.inf [--library standard|punyinform] [--author NAME]

            Makes a new Inform 7 project, NAME.inform, or with .inf, a new Inform 6 program.
            NAME is the story's title, and the project or program is named after it.

              --author NAME   The story's author
              --library LIB   For a program: use the Inform 6 Library (standard) or
                              PunyInform (punyinform). Without it, the program uses none.

            """,
        ["build"] = """
            Usage: quiddity build [TARGET] [--format glulx|zmachine] [--rng] [--verbose]
                   quiddity build PROGRAM.inf [--verbose] [-- INFORM6 SWITCHES]

            Builds a project's story file in its Build folder, as its Settings.plist asks,
            or an Inform 6 program's story file beside it.

              --format FORMAT   Glulx or the Z-machine, for this build only
              --rng             Make random numbers predictable, for this build only
              --verbose         Print everything the tools printed
              -- SWITCHES       For a program: Inform 6's own switches, such as -v3

            """,
        ["release"] = """
            Usage: quiddity release [TARGET] [--format glulx|zmachine] [--verbose]

            Builds a project for release, into the Release folder in its .materials folder:
            the Blorb, and whatever the source's release instructions ask for, or the story
            file alone if the project doesn't make a Blorb.

              --format FORMAT   Glulx or the Z-machine, for this release only
              --verbose         Print everything the tools printed

            """,
        ["play"] = """
            Usage: quiddity play [TARGET | STORYFILE] [--seed N] [--transcript FILE]
                                 [--width N] [--no-status] [-- INFORM6 SWITCHES]

            Plays a story in the terminal. A project or program is built first. A story file
            can be Glulx or the Z-machine (versions 3, 5 and 8), or a Blorb of either.
            Commands can be piped in: quiddity play Story.inform < walkthrough.txt

              --seed N           Make the story's random numbers repeatable
              --transcript FILE  Write the whole session, commands included, to FILE
              --width N          Wrap text at N columns, rather than the terminal's width
              --no-status        Don't show the status line
              -- SWITCHES        For a program: Inform 6's own switches, such as -v3

            """,
        ["test"] = """
            Usage: quiddity test [TARGET] [NAME ...] [--accept] [--list]

            Runs a project's tests, made by sentences such as: Test me with "north / take ball".
            Each test's output is compared with what's expected of it, in the .materials
            folder's Tests/NAME.txt, which Cosm and VS Code use too. A test's first run
            records what's expected.

              NAME ...   Run only these tests
              --accept   Make each test's latest output what's expected of it
              --list     List the tests without running them

            """,
        ["extension"] = """
            Usage: quiddity extension install EXTENSION [TARGET] [--yes]
                   quiddity extension uninstall EXTENSION [TARGET] [--yes]
                   quiddity extension modernize EXTENSION [TARGET] [--yes]
                   quiddity extension test EXTENSION [CASE] [--bless | --rebless | --curse]

            Changes the extensions installed in a project's .materials folder, as the Inform
            apps do: says what would be done, asks whether to go ahead, and does it.

              install     Install an extension (an .i7x file, an .i7xd folder, or a zip of one)
              uninstall   Remove an extension from the project
              modernize   Convert an .i7x extension to the folder format, .i7xd
              test        Test an .i7xd extension's examples and test cases, as intest does:
                          all of them, or one CASE (or "examples" or "cases")

            An installed EXTENSION can be given by its path or by its name, as "Title by
            Author". Where a case's transcript differs from what's expected of it, the words
            expected are marked [-like this-], and the words it printed instead {+like this+}.

              --yes       Go ahead without asking
              --bless     Record each case's transcript as what's expected of it
              --rebless   Record it again, for cases that already have one
              --curse     Forget what's expected of each case

            """,
        ["index"] = """
            Usage: quiddity index --browser [TARGET] [--no-open]

            Writes a copy of a built project's Index that any web browser can show, into
            Browser Index in its .materials folder, and opens it. Its pictures, its links to
            the source and to the manuals, and its paste buttons all work, and its Explore
            page searches everything the story made and draws its map.

              --browser   Write the Index for a web browser
              --no-open   Don't open it

            """,
        ["docs"] = """
            Usage: quiddity docs [--no-open]

            Opens the manuals, Writing with Inform and The Recipe Book, in a web browser.
            They're made the first time, which takes a few seconds, and kept.

              --no-open   Don't open them: just say where they are

            """,
        ["check"] = """
            Usage: quiddity check [TARGET] [-- INFORM6 SWITCHES]

            Reports a project's problems, or an Inform 6 program's errors and warnings,
            without making a story file.

              -- SWITCHES   For a program: Inform 6's own switches, such as -v3

            """,
    };
}

/// <summary>A command that was wrong: an unknown option, say, or a missing value.</summary>
internal sealed class UsageException(string message) : Exception(message);

/// <summary>
/// Where the command runs: where it writes its results, and its messages and progress; the
/// folder it's run in; the options builds begin from; and where a story's input comes from.
/// </summary>
internal sealed class CommandConsole(TextWriter output, TextWriter errors, string workingDirectory, CompilationOptions baseOptions)
{
    public TextWriter Output { get; } = output;

    public TextWriter Errors { get; } = errors;

    /// <summary>The folder the command is run in, from which targets are found and paths are shown.</summary>
    public string WorkingDirectory { get; } = workingDirectory;

    /// <summary>The options every build and check begins from, run in <see cref="WorkingDirectory"/>.</summary>
    public CompilationOptions BaseOptions { get; } = baseOptions with { WorkingDirectory = workingDirectory };

    /// <summary>Where a story's input comes from.</summary>
    public TextReader Input { get; init; } = TextReader.Null;

    /// <summary>Whether the input is typed at the terminal, rather than piped: keys are then read one at a time.</summary>
    public bool Typing { get; init; }

    /// <summary>Where the sources of the manuals and Inform's images are: Resources beside the program.</summary>
    public string ResourcesDirectory { get; init; } = Path.Combine(AppContext.BaseDirectory, "Resources");

    /// <summary>Where the manuals for browsers are kept, shared with Cosm and the language server.</summary>
    public string ManualsFolder { get; init; } = CompilationContext.BrowserManualsFolder;

    /// <summary>Opens a page in the web browser.</summary>
    public Action<string> Open { get; init; } = OpenInBrowser;

    private static void OpenInBrowser(string page)
    {
        try
        {
            using var _ = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(page) { UseShellExecute = true });
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            Console.Error.WriteLine($"quiddity: couldn't open a web browser ({e.Message}).");
        }
    }

    /// <summary>Whether the output goes to a terminal, which can show reverse video.</summary>
    public bool Terminal { get; init; }

    /// <summary>Whether progress can be shown: only when messages go to a terminal, and the command is run from one.</summary>
    public bool ShowsProgress => ReferenceEquals(Errors, Console.Error) && !Console.IsErrorRedirected;

    /// <summary>Says the command was wrong; its exit code.</summary>
    public int Misuse(string message)
    {
        Errors.WriteLine("quiddity: " + message);
        return Program.Misused;
    }

    /// <summary>Says something failed that isn't the story's fault; its exit code.</summary>
    public int Fail(string message)
    {
        Errors.WriteLine("quiddity: " + message);
        return Program.Broke;
    }

    private int progressWidth;

    /// <summary>Shows how far something has got, on one line, rewritten each time.</summary>
    public void Progress(string text)
    {
        if (!ShowsProgress) return;
        var width = Math.Max(20, SafeWidth() - 1);
        if (text.Length > width) text = text[..width];
        Errors.Write("\r" + text.PadRight(progressWidth));
        progressWidth = text.Length;
    }

    /// <summary>Clears the line of progress, if any is shown.</summary>
    public void EndProgress()
    {
        if (progressWidth == 0) return;
        Errors.Write("\r" + new string(' ', progressWidth) + "\r");
        progressWidth = 0;
    }

    private static int SafeWidth()
    {
        try
        {
            return Console.WindowWidth > 0 ? Console.WindowWidth : 80;
        }
        catch (IOException)
        {
            return 80;
        }
    }
}
