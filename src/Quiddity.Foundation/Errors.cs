// Ported from inweb, foundation module: Chapter 3/Error Messages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// Thrown to end the run after a fatal error has been reported, in place of
/// upstream's <c>exit</c>. The tool's entry point catches it and exits with
/// <see cref="ExitCode"/>.
/// </summary>
public sealed class FatalErrorException(int exitCode) : Exception($"fatal error (exit code {exitCode})")
{
    public int ExitCode { get; } = exitCode;
}

/// <summary>
/// Error messages from a command-line tool (upstream's <c>Errors::</c>), each
/// prefixed with the program's name and written to standard error. Fatal errors
/// end the run with exit code 2; others are counted.
/// </summary>
public sealed class Errors(FoundationModule f)
{
    /// <summary>
    /// If set, called with each message and whether it is fatal before the message is
    /// printed; returning false suppresses the printing.
    /// </summary>
    public Func<TextStream, bool, bool>? Handler { get; set; }

    /// <summary>
    /// If set, called to report an internal error in place of the usual fatal error message,
    /// with the message and the upstream web file and line where it is detected (see
    /// <see cref="InternalErrorException"/>).
    /// </summary>
    public Action<string, string, int>? InternalHandler { get; set; }

    /// <summary>
    /// The number of non-fatal errors issued so far (upstream's <c>problem_count</c>), which
    /// the problems module also counts its problem messages in.
    /// </summary>
    public int ProblemCount { get; set; }

    public bool HaveOccurred => ProblemCount > 0;

    /// <summary>Whether fatal errors should crash, to allow a backtrace in a debugger (the <c>-crash</c> switch).</summary>
    public bool DebuggerMode { get; private set; }

    public void Issue(TextStream message, bool fatality)
    {
        Streams.Flush(f.StdOut);
        var rv = Handler?.Invoke(message, fatality) ?? true;
        if (rv) f.WriteTo(f.StdErr, "%S", message);
        Streams.Flush(f.StdErr);
        if (fatality) Die();
        else ProblemCount++;
    }

    public void Fatal(string message) => IssueFormatted(true, "%s: fatal error: %s\n", f.ProgramName, message);

    /// <summary>A fatal error whose message is a format with one <c>%s</c> for <paramref name="parameter"/>.</summary>
    public void FatalWithCString(string format, string parameter) => FatalWith(format, parameter);

    /// <summary>A fatal error whose message is a format with one <c>%S</c> for <paramref name="parameter"/>.</summary>
    public void FatalWithText(string format, TextStream? parameter) => FatalWith(format, parameter);

    private void FatalWith(string format, object? parameter)
    {
        var erm = Streams.NewInMemory();
        f.WriteTo(erm, "%s: fatal error: ", f.ProgramName);
        f.WriteTo(erm, format, parameter);
        f.WriteTo(erm, "\n");
        Issue(erm, true);
    }

    public void FatalWithFile(string message, Filename? file) =>
        IssueFormatted(true, "%s: fatal error: %s: %f\n", f.ProgramName, message, file);

    public void FatalWithPath(string message, Pathname? path) =>
        IssueFormatted(true, "%s: fatal error: %s: %p\n", f.ProgramName, message, path);

    /// <summary>Reports an internal error and ends the run (upstream's <c>internal_error</c>).</summary>
    public void InternalError(string message, string file = "", int line = 0)
    {
        if (InternalHandler is not null) InternalHandler(message, file, line);
        else FatalWithCString("internal error (%s)", message);
        throw new FatalErrorException(1);
    }

    public void EnterDebuggerMode()
    {
        DebuggerMode = true;
        f.Print("(Debugger mode enabled: will crash on fatal errors)\n");
    }

    /// <summary>Ends the run after a fatal error, with exit code 2.</summary>
    public void Die()
    {
        Streams.Flush(f.DebugLog);
        if (DebuggerMode)
        {
            f.WriteTo(f.StdErr, "(crashing intentionally to allow backtrace)\n");
            Streams.Flush(f.StdErr);
            Environment.FailFast("crashing intentionally to allow backtrace");
        }
        throw new FatalErrorException(2);
    }

    public void Nowhere(string message) => InTextFile(message, null);

    public void InTextFile(string message, TextFilePosition? here) =>
        AtPosition(message, here?.TextFileFilename, here?.LineCount ?? 0);

    public void InTextFileS(TextStream? message, TextFilePosition? here) =>
        AtPositionS(message, here?.TextFileFilename, here?.LineCount ?? 0);

    public void AtPosition(string message, Filename? file, int line)
    {
        var erm = Streams.NewInMemory();
        f.WriteTo(erm, "%s: ", f.ProgramName);
        if (file is not null) f.WriteTo(erm, "%f, line %d: ", file, line);
        f.WriteTo(erm, "%s\n", message);
        Issue(erm, false);
    }

    public void AtPositionS(TextStream? message, Filename? file, int line)
    {
        var erm = Streams.NewInMemory();
        f.WriteTo(erm, "%s: ", f.ProgramName);
        if (file is not null) f.WriteTo(erm, "%f, line %d: ", file, line);
        f.WriteTo(erm, "%S\n", message);
        Issue(erm, false);
    }

    public void WithFile(string message, Filename? file) =>
        IssueFormatted(false, "%s: %f: %s\n", f.ProgramName, file, message);

    /// <summary>A non-fatal error whose message is a format with one <c>%S</c> for <paramref name="text"/>.</summary>
    public void WithText(string format, TextStream? text)
    {
        var erm = Streams.NewInMemory();
        f.WriteTo(erm, "%s: ", f.ProgramName);
        f.WriteTo(erm, format, text);
        f.WriteTo(erm, "\n");
        Issue(erm, false);
    }

    private void IssueFormatted(bool fatality, string format, params ReadOnlySpan<object?> args)
    {
        var erm = Streams.NewInMemory();
        f.WriteTo(erm, format, args);
        Issue(erm, fatality);
    }
}
