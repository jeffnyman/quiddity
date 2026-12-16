// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Runtime.ExceptionServices;
using System.Text;
using Quiddity.Cli;
using Quiddity.Ephemeris.CheapGlk;
using Quiddity.Ephemeris.ZMachine.Terminal;
using Quiddity.Foundation;
using Quiddity.Inform6;
using Quiddity.Intest;

namespace Quiddity;

/// <summary>
/// Runs the programs intest's recipes call for, in-process, in place of the shell: the
/// Inform 7 compiler (<c>inform7</c>), Inform 6 (<c>inform6</c>), and the interpreters the
/// recipes play stories with, Glulxe with CheapGlk (<c>glulxe</c>) and a dumb terminal for
/// the Z-machine (<c>dumb-frotz</c>), all Quiddity's own. A program is known by the last
/// part of its path, so the reference's tool paths would do as well as the bare names.
/// Any other command goes to the shell executor this replaces. Each run writes to the
/// files its command redirects to, reading the file given as standard input, if any.
/// </summary>
internal sealed class IntestPrograms
{
    /// <summary>The names intest is told to use for the tools (with <c>-set</c>).</summary>
    public static readonly string[] Settings =
    [
        "I7COMPILER = inform7",
        "I6COMPILER = inform6",
        "GINTERPRETER = glulxe",
        "ZINTERPRETER = dumb-frotz",
    ];

    private readonly FoundationModule f;
    private readonly Func<string, int> fallback;

    /// <summary>Takes over <paramref name="f"/>'s shell executor.</summary>
    public IntestPrograms(FoundationModule f)
    {
        this.f = f;
        fallback = f.Shell.Executor;
        f.Shell.Executor = Execute;
    }

    /// <summary>
    /// The time the story files see, in seconds since 1970, or null for the real time.
    /// It also seeds the interpreters' random numbers, where the story does not.
    /// </summary>
    public long? FixedTime { get; init; }

    /// <summary>Called on each compilation of <c>inform7</c> before it starts.</summary>
    public Action<FoundationModule>? PrepareFoundation { get; init; }

    public int Execute(string command)
    {
        var parsed = ShellCommand.Parse(command, (char)Delia.ShellQuoteCharacter);
        var program = Path.GetFileName(parsed.Program.Replace('\\', '/'));
        if (program is not ("inform7" or "inform6" or "glulxe" or "dumb-frotz")) return fallback(command);
        var input = parsed.Input is null ? Stream.Null : new MemoryStream(File.ReadAllBytes(Host(parsed.Input)));
        using var output = parsed.Output is null ? new MemoryStream() : (Stream)File.Create(Host(parsed.Output));
        Stream error = parsed.ErrorToOutput ? output
            : parsed.Error is null ? new MemoryStream() : File.Create(Host(parsed.Error));
        try
        {
            var args = parsed.Arguments.ToList();
            return program switch
            {
                "inform7" => RunInform7(args, output, error),
                "inform6" => OnThread(InProcessToolsStack, () => RunInform6(args, output, error)),
                "glulxe" => OnThread(InProcessToolsStack, () => RunGlulxe(args, input, output)),
                _ => OnThread(InProcessToolsStack, () => RunDumbFrotz(args, input, output, error)),
            };
        }
        finally
        {
            if (error != output) error.Dispose();
        }
    }

    /// <summary>The stack size of the threads Inform 6 and the interpreters run on: Inform 6's parsing is recursive.</summary>
    internal const int InProcessToolsStack = InbuildTool.InProcessTools.Inform6StackSize;

    private string Host(string path) => f.HostPath(path);

    private int RunInform7(List<string> args, Stream output, Stream error)
    {
        var stdout = Streams.OpenToFile(output, TextEncoding.Utf8);
        var stderr = error == output ? stdout : Streams.OpenToFile(error, TextEncoding.Utf8);
        var g = new FoundationModule(stdout, stderr, InformTool.Identity)
        {
            PlatformName = f.PlatformName,
            WorkingDirectory = f.WorkingDirectory,
            Cancellation = f.Cancellation,
        };
        PrepareFoundation?.Invoke(g);
        try
        {
            return InformTool.Run(g, args);
        }
        finally
        {
            Streams.Flush(stdout);
            Streams.Flush(stderr);
        }
    }

    private int RunInform6(List<string> args, Stream output, Stream error)
    {
        var compiler = new Inform6Compiler(output, error);
        if (f.WorkingDirectory is not null) compiler.WorkingDirectory = f.WorkingDirectory;
        compiler.Cancellation = f.Cancellation;
        if (FixedTime is { } time)
        {
            compiler.Time = () => time;
            compiler.LocalOffset = _ => 0;
        }
        return compiler.Run(args);
    }

    private int RunGlulxe(List<string> args, Stream input, Stream output)
    {
        var glk = new CheapGlk(output, input);
        if (f.WorkingDirectory is not null) glk.WorkingDirectory = f.WorkingDirectory;
        var glulxe = new Ephemeris.Glulxe.Glulxe(glk);
        if (FixedTime is { } time)
        {
            glk.Clock = () => DateTimeOffset.FromUnixTimeSeconds(time);
            glk.TimeZone = TimeZoneInfo.Utc;
            glulxe.Time = () => time;
        }
        return glk.Run(["glulxe", .. args], glulxe);
    }

    /// <summary>
    /// The Z-machine's dumb terminal, with dumb-frotz's options as the recipes give them:
    /// <c>-w</c> for the width of the screen, then the story file.
    /// </summary>
    private int RunDumbFrotz(List<string> args, Stream input, Stream output, Stream error)
    {
        var width = 80;
        string? story = null;
        for (var i = 0; i < args.Count; i++)
        {
            if (args[i] == "-w" && i + 1 < args.Count && int.TryParse(args[i + 1], out var w)) { width = w; i++; }
            else if (args[i].StartsWith("-w", StringComparison.Ordinal) && int.TryParse(args[i][2..], out w)) width = w;
            else if (!args[i].StartsWith('-')) story = args[i];
        }
        if (story is null || !File.Exists(Host(story)))
        {
            var message = Encoding.UTF8.GetBytes("dumb-frotz: no story file\n");
            error.Write(message);
            return 1;
        }
        var time = FixedTime;
        return TerminalRunner.Run(File.ReadAllBytes(Host(story)), input, output, error, new TerminalOptions
        {
            Width = width,
            Clock = time is { } t ? () => t : null,
            WorkingDirectory = f.WorkingDirectory,
        });
    }

    internal static int OnThread(int stackSize, Func<int> run)
    {
        var code = 0;
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                code = run();
            }
            catch (Exception e)
            {
                failure = ExceptionDispatchInfo.Capture(e);
            }
        }, stackSize);
        thread.Start();
        thread.Join();
        failure?.Throw();
        return code;
    }
}
