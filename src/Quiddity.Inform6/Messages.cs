// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;

namespace Quiddity.Inform6;

/// <summary>What kind of message Inform 6 issued.</summary>
public enum Inform6MessageKind
{
    /// <summary>An error: the program is not compiled.</summary>
    Error,

    /// <summary>A warning: the program is compiled, but something in it may not be what was meant.</summary>
    Warning,

    /// <summary>An error which stops the compiler at once, such as a file it cannot open.</summary>
    FatalError,

    /// <summary>An error in the compiler itself, which should never happen.</summary>
    CompilerError,
}

/// <summary>
/// An error or warning as Inform 6 issued it: the message as it prints it, without the
/// place, and the file and line it gives.
/// </summary>
/// <param name="Kind">What kind of message it is.</param>
/// <param name="Text">The message, as printed after "Error:" or "Warning:".</param>
/// <param name="File">The full path of the file it gives, if it gives one.</param>
/// <param name="Line">The line it gives, counting from 1; 0 if none.</param>
public sealed record Inform6Message(Inform6MessageKind Kind, string Text, string? File, int Line);

public sealed partial class Inform6Compiler
{
    /// <summary>
    /// Quiddity's own: called with each error and warning as it is issued, as well as its
    /// being printed, so that a host such as an editor can show where it lies.
    /// </summary>
    public Action<Inform6Message>? MessageIssued { get; set; }

    /// <summary>
    /// Quiddity's own: the text of a source file, given its full path, to compile in place of
    /// the file (as an editor has it, unsaved), or null to read the file. The text is read
    /// as UTF-8.
    /// </summary>
    public Func<string, string?>? SourceText { get; set; }

    /// <summary>
    /// Quiddity's own: the version of the Z-machine compiled for, 3 to 8, as the switches,
    /// the program's <c>!%</c> lines and its <c>Version</c> directive chose it; null when
    /// compiling for Glulx. Read it once <see cref="Run"/> has returned.
    /// </summary>
    public int? ZMachineVersion => GlulxMode != 0 ? null : VersionNumber;

    /// <summary>Opens a source file to read, as <see cref="SourceText"/> gives it or else from the disk.</summary>
    private CFile? OpenSource(CStr name)
    {
        if (SourceText is { } given && FullPathOf(name) is { } path && given(path) is { } text)
        {
            var file = new CFile(new MemoryStream(Encoding.UTF8.GetBytes(text)));
            opened.Add(file);
            return file;
        }
        return Fopen(name, "rb");
    }

    /// <summary>Tells <see cref="MessageIssued"/> of a message, at the place the compiler reports it at.</summary>
    private void Issue(Inform6MessageKind kind, CStr s)
    {
        if (MessageIssued is not { } issued) return;
        // Where print_preamble finds the file
        var j = ErrorReport.FileNumber;
        var p = j <= 0 || j > TotalFiles ? ErrorReport.Source : InputFiles[j - 1].Filename;
        issued(new Inform6Message(kind, Utf8(s), FullPathOf(p), ErrorReport.LineNumber));
    }

    /// <summary>The full path of a file name the compiler has, taken from the working directory; null if it has none.</summary>
    private string? FullPathOf(CStr name)
    {
        if (name.IsNull || Utf8(name) is not { Length: > 0 } path) return null;
        try
        {
            return Path.GetFullPath(Path.IsPathRooted(path) ? path : Path.Combine(WorkingDirectory, path));
        }
        catch (Exception e) when (e is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
    }

    /// <summary>A C string's text, as UTF-8, which is how file names and the text of <see cref="SourceText"/> reach the compiler.</summary>
    private static string Utf8(CStr s) => s.IsNull ? "" : Encoding.UTF8.GetString(s.Span);
}
