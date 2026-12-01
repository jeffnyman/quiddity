// Ported from inweb, foundation module: Chapter 2/Streams.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;

namespace Quiddity.Foundation;

/// <summary>
/// A text stream (upstream's <c>text_stream</c>): either text held in memory as
/// a sequence of Unicode code points, or a file being written in UTF-8 or ISO
/// Latin-1. Memory streams are also the standard string type.
/// </summary>
/// <remarks>
/// Upstream's null stream pointer, an "oubliette" which silently swallows
/// output, is represented by C# <see langword="null"/>: every function in
/// <see cref="Streams"/> and <see cref="Str"/> accepts it, as upstream's do.
/// Upstream grows memory streams by chaining continuation blocks; here a single
/// growable buffer does the same job with the same observable behavior.
/// </remarks>
public sealed class TextStream
{
    internal const int UsesXmlEscapes = 0x00000002;
    internal const int UsesLogEscapes = 0x00000004;
    internal const int IndentPending = 0x00000008;
    internal const int FileEncodingIso = 0x00000010;
    internal const int FileEncodingUtf8 = 0x00000020;
    internal const int UsesI6Escapes = 0x00002000;
    internal const int ReadOnly = 0x00008000;
    internal const int IndentationBase = 0x00010000;
    internal const int IndentationMask = 0x0FFF0000;

    internal int flags;
    internal uint[] memory = [];
    internal int charsWritten;
    internal FileSink? file;
    internal bool closed;

    internal TextStream() { }

    /// <summary>True for a stream held in memory, false for one writing to a file.</summary>
    public bool IsInMemory => file is null;

    /// <summary>State kept by the HTML module for a stream that is an HTML file (upstream's <c>as_HTML</c>).</summary>
    public object? HtmlFileState { get; set; }

    /// <summary>The text of a memory stream, converted to a .NET string (for tests and diagnostics).</summary>
    public override string ToString()
    {
        if (file is not null) return "<file stream>";
        var sb = new StringBuilder(charsWritten);
        for (var i = 0; i < charsWritten; i++)
        {
            var c = memory[i];
            if (c <= 0xFFFF) sb.Append((char)c);
            else if (c <= 0x10FFFF) sb.Append(char.ConvertFromUtf32((int)c));
            else sb.Append('?');
        }
        return sb.ToString();
    }

    internal void Append(uint c)
    {
        if (charsWritten == memory.Length)
            Array.Resize(ref memory, Math.Max(32, memory.Length * 2));
        memory[charsWritten++] = c;
    }
}

/// <summary>The byte-level destination of a file stream.</summary>
internal sealed class FileSink(Stream stream, bool ownsStream)
{
    private readonly BufferedStream buffer = new(stream, 65536);

    public void WriteByte(int b) => buffer.WriteByte((byte)b);

    public void Flush() => buffer.Flush();

    public void Close()
    {
        buffer.Flush();
        if (ownsStream) stream.Dispose();
    }
}
