// Ported from Inform 7, problems module: Chapter 2/Problems, Level 0.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Problems;

/// <summary>
/// Identifies a problem message: upstream's <c>_p_(sigil)</c>, which expands to the
/// sigil's name and the source position (a <c>.w</c> file and line) at which the
/// problem is generated, the arguments upstream calls <c>SIGIL_ARGUMENTS</c>. The
/// position reaches the debugging log, so it is given as upstream's, as data.
/// </summary>
public readonly record struct Sigil(string Name, string File, int Line);

/// <summary>
/// The lowest level of problem handling (upstream's <c>ProblemSigils::</c>): sudden
/// exits, the configuration set at the command line, and sigils.
/// </summary>
public static class ProblemSigils
{
    /// <summary>
    /// Ends the run with an exit code: 0 for success, 1 for failure, 2 for a failure of
    /// the filing system. If a particular problem was required but not issued, the code is
    /// 0, so that the test case of that problem fails. As with every exit in Quiddity, this
    /// throws <see cref="FatalErrorException"/>.
    /// </summary>
    public static void Exit(ProblemsModule m, int code)
    {
        if (m.SigilOfRequiredProblem is not null && !m.SigilOfRequiredProblemFound)
            throw new FatalErrorException(0);
        throw new FatalErrorException(code);
    }

    /// <summary>
    /// Deliberately crashes the process, so that a debugger shows the stack. (Upstream
    /// dereferences a null pointer, crashing with a segmentation fault.)
    /// </summary>
    public static void ForceCrash(ProblemsModule m)
    {
        var f = m.Foundation;
        Streams.Flush(f.StdOut);
        Streams.Flush(f.DebugLog);
        f.WriteTo(f.StdErr, "*** Intentionally crashing to force stack backtrace to console logs ***\n");
        Streams.Flush(f.StdErr);
        Environment.FailFast("crashing intentionally to force a stack backtrace");
    }

    /// <summary>Upstream's response to <c>-require-problem</c>.</summary>
    public static void Require(ProblemsModule m, TextStream? sigil) => m.SigilOfRequiredProblem = Str.Duplicate(sigil);

    /// <summary>Upstream's response to <c>-sigils</c>: each problem's sigil is echoed to standard error.</summary>
    public static void EchoSigils(ProblemsModule m, bool state) => m.EchoProblemMessageSigils = state;

    /// <summary>Upstream's response to <c>-crash-all</c>.</summary>
    public static void CrashOnProblems(ProblemsModule m, bool state) => m.CrashOnAllProblems = state;

    /// <summary>Upstream's <c>ACT_ON_SIGIL</c>: records the sigil of the problem being issued.</summary>
    public static void ActOnSigil(ProblemsModule m, Sigil sigil)
    {
        var f = m.Foundation;
        f.Log("Problem %s issued from %s, line %d\n", sigil.Name, sigil.File, sigil.Line);
        if (m.SigilOfLatestUnlinkedProblem is null) m.SigilOfLatestUnlinkedProblem = Str.New();
        else Str.Clear(m.SigilOfLatestUnlinkedProblem);
        f.WriteTo(m.SigilOfLatestUnlinkedProblem, "%s", sigil.Name);
        if (m.SigilOfLatestProblem is null) m.SigilOfLatestProblem = Str.New();
        else Str.Clear(m.SigilOfLatestProblem);
        f.WriteTo(m.SigilOfLatestProblem, "%s", sigil.Name);
        m.SigilForReport = sigil.Name;
        if (Str.Eq(m.SigilOfRequiredProblem, m.SigilOfLatestProblem))
            m.SigilOfRequiredProblemFound = true;
        if (m.EchoProblemMessageSigils)
        {
            if (Str.GetFirstChar(m.SigilOfLatestProblem) == 'W')
                f.WriteTo(f.StdErr, "Warning__ %S\n", m.SigilOfLatestProblem);
            else
                f.WriteTo(f.StdErr, "Problem__ %S\n", m.SigilOfLatestProblem);
        }
    }
}
