// Ported from inweb, foundation module: Chapter 1/Foundation Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// The foundation module's state for one compilation: what upstream keeps in
/// global variables (the standard streams, the debugging log, the table of format
/// escapes, and the object registry). A <c>CompilationContext</c> owns one of these.
/// </summary>
public sealed class FoundationModule
{
    /// <summary>Starts the foundation, writing standard output and errors to the given streams.</summary>
    public FoundationModule(TextStream stdOut, TextStream stdErr)
    {
        StdOut = stdOut;
        StdErr = stdErr;
        Writers.RegisterWriter('v', VersionNumbers.Writer);
        Writers.RegisterWriter('S', Streams.Writer);
    }

    /// <summary>Starts the foundation with the process's console as standard output and errors, in UTF-8.</summary>
    public static FoundationModule ForConsole() => new(
        Streams.OverStream(Console.OpenStandardOutput(), TextEncoding.Utf8, ownsStream: false),
        Streams.OverStream(Console.OpenStandardError(), TextEncoding.Utf8, ownsStream: false));

    /// <summary>The table of format escapes, used by all formatted output.</summary>
    public Writers Writers { get; } = new();

    /// <summary>The registry of objects in creation order.</summary>
    public Memory Memory { get; } = new();

    /// <summary>Standard output (upstream's <c>STDOUT</c>).</summary>
    public TextStream StdOut { get; }

    /// <summary>Standard error (upstream's <c>STDERR</c>).</summary>
    public TextStream StdErr { get; }

    /// <summary>The debugging log (upstream's <c>DL</c>), or null while no log is open.</summary>
    public TextStream? DebugLog { get; set; }

    /// <summary>Formatted output to a stream (upstream's <c>WRITE_TO</c>).</summary>
    public void WriteTo(TextStream? stream, string format, params ReadOnlySpan<object?> args) =>
        Writers.Printf(stream, format, args);

    /// <summary>Formatted output to standard output (upstream's <c>PRINT</c>).</summary>
    public void Print(string format, params ReadOnlySpan<object?> args) => Writers.Printf(StdOut, format, args);

    /// <summary>Formatted output to the debugging log, if one is open (upstream's <c>LOG</c>).</summary>
    public void Log(string format, params ReadOnlySpan<object?> args) => Writers.Printf(DebugLog, format, args);

    /// <summary>Flushes standard output and errors, as the C library does on exit.</summary>
    public void End()
    {
        Streams.Flush(StdOut);
        Streams.Flush(StdErr);
    }
}
