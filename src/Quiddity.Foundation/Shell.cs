// Ported from inweb, foundation module: Chapter 3/Shell.w
// (and the Platform::system functions of Chapter 1/POSIX Platforms.w and Windows Platform.w)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace Quiddity.Foundation;

/// <summary>
/// Building shell commands, with filenames and pathnames suitably quoted, and running
/// them (upstream's <c>Shell::</c>). Commands are written for a POSIX shell, as
/// upstream's are, on every platform.
/// </summary>
public sealed class Shell(FoundationModule f)
{
    /// <summary>
    /// The quotation mark put around filenames on this host: upstream's
    /// <c>SHELL_QUOTE_CHARACTER</c>, a double quote on Windows and a single quote elsewhere.
    /// </summary>
    public static uint QuoteCharacter { get; } = OperatingSystem.IsWindows() ? '"' : '\'';

    /// <summary>
    /// The quotation mark used in commands built by this module's own functions (copying,
    /// removing, applying): <see cref="QuoteCharacter"/> unless changed, for example
    /// so that tests see the same commands on every host.
    /// </summary>
    public uint CommandQuoteCharacter { get; set; } = QuoteCharacter;

    /// <summary>Whether commands are echoed to standard output before being run (the <c>Shell::verbose</c> setting).</summary>
    public bool Verbosity { get; private set; }

    /// <summary>
    /// Runs a command and returns its exit code, or -1 if it could not be started. By
    /// default this is the host's <see cref="System(string, string?)"/>, run in the
    /// foundation's working directory; tests can replace it.
    /// </summary>
    public Func<string, int> Executor { get; set; } = command => System(command, f.WorkingDirectory);

    // ------------------------------------------------------------------------
    // Building commands

    public static void QuotePath(TextStream? output, Pathname? p) => QuotePath(output, p, QuoteCharacter);

    public static void QuotePath(TextStream? output, Pathname? p, uint quote)
    {
        var fn = Str.New();
        Pathnames.WriteTo(fn, p);
        QuoteText(output, fn, quote);
    }

    public static void QuoteFile(TextStream? output, Filename? file) => QuoteFile(output, file, QuoteCharacter);

    public static void QuoteFile(TextStream? output, Filename? file, uint quote)
    {
        var fn = Str.New();
        Filenames.WriteTo(fn, file);
        QuoteText(output, fn, quote);
    }

    public static void Plain(TextStream? output, string raw) => Streams.WriteWideString(output, raw);

    public static void PlainText(TextStream? output, TextStream? raw) => Streams.Copy(output, raw);

    public static void QuoteText(TextStream? output, TextStream? raw) => QuoteText(output, raw, QuoteCharacter);

    /// <summary>Writes the text in quotation marks, escaping any quotation mark inside it, followed by a space.</summary>
    public static void QuoteText(TextStream? output, TextStream? raw, uint quote)
    {
        Streams.PutC(quote, output);
        for (int i = 0; i < Str.Len(raw); i++)
        {
            uint c = Str.GetAt(raw, i);
            if (c == quote) Streams.PutC('\\', output);
            Streams.PutC(c, output);
        }
        Streams.PutC(quote, output);
        Streams.PutC(' ', output);
    }

    /// <summary>Runs <paramref name="command"/> with the quoted filename as its argument.</summary>
    public void Apply(string command, Filename? file)
    {
        var cmd = Str.New();
        Plain(cmd, command);
        Plain(cmd, " ");
        QuoteFile(cmd, file, CommandQuoteCharacter);
        Run(cmd);
    }

    public void ApplyS(TextStream? command, Filename? file)
    {
        var cmd = Str.New();
        PlainText(cmd, command);
        Plain(cmd, " ");
        QuoteFile(cmd, file, CommandQuoteCharacter);
        Run(cmd);
    }

    public void Rm(Filename? file) => Apply("rm", file);

    public void Copy(Filename? file, Pathname? to, string options)
    {
        var cmd = Str.New();
        Plain(cmd, "cp ");
        Plain(cmd, options);
        Plain(cmd, " ");
        QuoteFile(cmd, file, CommandQuoteCharacter);
        QuotePath(cmd, to, CommandQuoteCharacter);
        Run(cmd);
    }

    /// <summary>Appends a redirection of both standard output and standard error to the file.</summary>
    public static void Redirect(TextStream? output, Filename? file) => Redirect(output, file, QuoteCharacter);

    public static void Redirect(TextStream? output, Filename? file, uint quote)
    {
        Plain(output, ">");
        QuoteFile(output, file, quote);
        Plain(output, "2>&1");
    }

    // ------------------------------------------------------------------------
    // Running commands

    public void Verbose() => Verbosity = true;

    /// <summary>
    /// Runs the command in <paramref name="command"/>, returning its exit code: zero
    /// for success. A command which cannot be run at all is an internal error. In
    /// debugger mode (<c>-crash</c>), commands are not run.
    /// </summary>
    public int Run(TextStream? command)
    {
        if (Verbosity) f.Print("shell: %S\n", command);
        f.LogIf(DebuggingLog.ShellUsageDA, "shell: %S\n", command);
        if (f.Errors.DebuggerMode)
        {
            f.WriteTo(f.StdOut, "debugger mode suppressing shell command: %S\n", command);
            return 0;
        }
        int rv = Executor(command?.ToString() ?? "");
        if (rv == -1)
        {
            f.WriteTo(f.StdErr, "shell: %S\n", command);
            InternalErrorException.Raise("OS shell error", "inweb/foundation-module/Chapter 3/Shell.w", 122);
        }
        if (rv == 127)
        {
            f.WriteTo(f.StdErr, "shell: %S\n", command);
            InternalErrorException.Raise("Execution of the shell failed", "inweb/foundation-module/Chapter 3/Shell.w", 126);
        }
        return rv;
    }

    /// <summary>
    /// Runs a command through the host's shell and returns its exit code, or -1 if no
    /// process could be started (upstream's <c>Platform::system</c>). On POSIX systems
    /// that is <c>/bin/sh -c</c>. On Windows, as upstream, a command whose first word
    /// contains no folder separator is taken to be a Unix command and given to
    /// <c>sh -c</c> (from MSYS2 or Cygwin), and any other goes to <c>cmd /s /c</c>.
    /// </summary>
    public static int System(string command, string? workingDirectory = null)
    {
        ProcessStartInfo start;
        bool unix = true;
        if (OperatingSystem.IsWindows())
        {
            unix = IsWin32UnixCommand(command);
            if (unix)
            {
                var escaped = new StringBuilder("-c \"");
                foreach (char c in command)
                {
                    if (c is '"' or '\\') escaped.Append('\\');
                    escaped.Append(c);
                }
                escaped.Append('"');
                start = new ProcessStartInfo("sh", escaped.ToString());
            }
            else
            {
                start = new ProcessStartInfo("cmd", "/s /c \"" + command + "\"");
            }
        }
        else
        {
            start = new ProcessStartInfo("/bin/sh");
            start.ArgumentList.Add("-c");
            start.ArgumentList.Add(command);
        }
        start.UseShellExecute = false;
        start.CreateNoWindow = true;
        if (workingDirectory is not null) start.WorkingDirectory = workingDirectory;
        try
        {
            using var process = Process.Start(start);
            if (process is null) return -1;
            process.WaitForExit();
            return process.ExitCode;
        }
        catch (Win32Exception)
        {
            if (unix && OperatingSystem.IsWindows())
                Console.Error.Write("A Unix-like shell \"sh\" (such as that from MSYS2 or Cygwin) must be in the path.\n");
            return -1;
        }
    }

    /// <summary>
    /// Whether the first word of a command (or its first quoted text) contains no folder
    /// separator, in which case upstream's Windows build takes it to be a Unix command.
    /// </summary>
    public static bool IsWin32UnixCommand(string command)
    {
        char stop = ' ';
        int i = 0;
        if (command.Length > 0 && command[0] == '"')
        {
            stop = '"';
            i = 1;
        }
        while (i < command.Length && command[i] != stop)
        {
            if (command[i] is '/' or '\\') return false;
            i++;
        }
        return true;
    }
}
