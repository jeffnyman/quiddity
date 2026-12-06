// Ported from Inform 7, inform7: Chapter 1/Main.w (the program's entry point)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Compiler;
using Quiddity.Compiler.Core;
using Quiddity.Compiler.Main;
using Quiddity.Foundation;

namespace Quiddity.Cli;

/// <summary>
/// The <c>quiddity</c> executable, which stands in for <c>inform7</c> and uses that name
/// in its messages. One call of <see cref="Run"/> is one run of the compiler, with its own
/// <see cref="CompilerModule"/>, so a run can be made in-process, as the tests do.
/// </summary>
public static class InformTool
{
    /// <summary>What the tool says about itself: its name in messages, and its <c>-version</c>.</summary>
    public static readonly ToolIdentity Identity = new("inform7", "inform7", "10.2.0", "Krypton", "");

    /// <summary>Runs the tool from the console, as its executable does.</summary>
    public static int Main(string[] args)
    {
        var f = FoundationModule.ForConsole(Identity, args);
        return Run(f, args);
    }

    /// <summary>
    /// Runs the tool with the given arguments (excluding the program name), writing to
    /// <paramref name="f"/>'s streams, and returns the exit code. Without <c>-internal</c>,
    /// the tool looks for its resources at <c>Internal</c> in its installation, which is
    /// <paramref name="pathToInform7"/> if given, and otherwise as upstream finds it.
    /// <paramref name="configure"/>, if given, is called on the compilation before it starts.
    /// </summary>
    public static int Run(FoundationModule f, IReadOnlyList<string> args, Pathname? pathToInform7 = null,
        Action<CompilerModule>? configure = null)
    {
        // Upstream's parsing recurses deeply on long or very ambiguous text (it relies on
        // the C stack of its platform, 8 MB on the reference's), and .NET frames are larger,
        // so the run is made on a thread with a stack big enough for any case in the corpus.
        var code = 0;
        System.Runtime.ExceptionServices.ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                code = RunOnThisThread(f, args, pathToInform7, configure);
            }
            catch (Exception e)
            {
                failure = System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e);
            }
        }, CompilerStackSize);
        thread.Start();
        thread.Join();
        failure?.Throw();
        return code;
    }

    /// <summary>The stack size of the thread a run is made on: 1 GB, reserved but committed only as used.</summary>
    public const int CompilerStackSize = 1 << 30;

    private static int RunOnThisThread(FoundationModule f, IReadOnlyList<string> args, Pathname? pathToInform7,
        Action<CompilerModule>? configure)
    {
        if (pathToInform7 is not null) f.InstallationPathOverride = pathToInform7;
        var cm = new CompilerModule { Foundation = f };
        configure?.Invoke(cm);
        int code;
        try
        {
            code = MainMain.Entry(cm, args.Count, [.. args]);
        }
        catch (InternalTestsCompleteException)
        {
            code = 0;
        }
        catch (Exception e) when (e is FatalErrorException or InternalErrorException)
        {
            code = f.ExitCodeFor(e);
        }
        finally
        {
            // Upstream never closes the problems report: C's exit flushes it. Here it must be
            // closed explicitly, whether the run ended normally, with an error, or cancelled.
            if (cm.Problems is { ProblemsFileActive: true } problems) Streams.Close(problems.ProblemsFile);
            f.End();
        }
        return code;
    }
}
