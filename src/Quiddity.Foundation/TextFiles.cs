// Ported from inweb, foundation module: Chapter 4/Text Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Globalization;

namespace Quiddity.Foundation;

/// <summary>How the UTF-8 reader treats characters beyond ASCII (upstream's <c>*_UFBHM</c> values).</summary>
public enum UnicodeHandling
{
    /// <summary>Return every character as its code point.</summary>
    None = 1,
    /// <summary>Simplify typographic characters, and escape anything not in ZSCII as <c>[unicode N]</c>.</summary>
    Zscii = 2,
    /// <summary>Simplify typographic characters (smart quotes, dashes, special spaces) to ASCII.</summary>
    Unicode = 3,
}

/// <summary>
/// State for the UTF-8 reader: in ZSCII mode, the rest of a <c>[unicode N]</c>
/// escape still to be returned (upstream's <c>unicode_file_buffer</c>).
/// </summary>
public struct UnicodeFileBuffer
{
    internal string? pending;
    internal int counter;
    internal UnicodeHandling mode;

    public static UnicodeFileBuffer Create() => new() { counter = -1, mode = UnicodeHandling.None };

    public static UnicodeFileBuffer CreateFiltered(UnicodeHandling mode) => new() { counter = -1, mode = mode };
}

/// <summary>A position in a text file being read (upstream's <c>text_file_position</c>).</summary>
public sealed class TextFilePosition
{
    internal ByteReader? handle;
    internal UnicodeFileBuffer ufb = UnicodeFileBuffer.Create();

    /// <summary>The file being read, if known.</summary>
    public Filename? TextFileFilename { get; set; }

    /// <summary>The line being read, counting from 1.</summary>
    public int LineCount { get; set; }

    /// <summary>The byte offset at which the line after the latest terminator begins.</summary>
    public int LinePosition { get; set; }

    internal uint skipTerminator;

    /// <summary>Whether the reader is still interested in the rest of the file.</summary>
    public bool ActivelyScanning { get; set; }

    public TextFilePosition Clone() => (TextFilePosition)MemberwiseClone();
}

/// <summary>Reading text files one line at a time.</summary>
public static class TextFiles
{
    /// <summary>A position in no file at all.</summary>
    public static TextFilePosition Nowhere() => new();

    /// <summary>A position at the given line of a file, for error messages.</summary>
    public static TextFilePosition At(Filename? f, int line) => new() { TextFileFilename = f, LineCount = line };

    public static int GetLineCount(TextFilePosition? tfp) => tfp?.LineCount ?? 0;

    public static Filename? GetFilename(TextFilePosition? tfp) => tfp?.TextFileFilename;

    /// <summary>Whether a file (not a directory) exists at this filename.</summary>
    public static bool Exists(FoundationModule foundation, Filename f)
    {
        if (Platform.DirectoryExists(foundation.HostPath(f))) return false;
        using var handle = Filenames.OpenForReading(foundation, f);
        return handle is not null;
    }

    /// <summary>
    /// Reads a text file line by line. If it cannot be opened: with no
    /// <paramref name="message"/>, nothing happens; otherwise the message is issued as
    /// an error, fatal if <paramref name="serious"/>. Returns the resulting line count.
    /// </summary>
    public static int Read<TState>(FoundationModule f, Filename file, bool escapeOddities, string? message, bool serious,
        Action<TextStream, TextFilePosition, TState> iterator, TextFilePosition? startAt, TState state)
    {
        byte[] contents;
        using (var handle = Filenames.OpenForReading(f, file))
        {
            if (handle is null)
            {
                if (message is null) return 0;
                if (serious) f.Errors.FatalWithFile(message, file);
                else f.Errors.WithFile(message, file);
                return 0;
            }
            using var buffer = new MemoryStream();
            handle.CopyTo(buffer);
            contents = buffer.ToArray();
        }
        return Read(contents, escapeOddities, iterator, startAt, state, file);
    }

    /// <summary>Copies a text file into a stream, line by line; returns the number of lines (0 if there is no file).</summary>
    public static int WriteFileContents(FoundationModule f, TextStream? output, Filename file) =>
        Read(f, file, false, null, false, static (text, tfp, o) =>
        {
            Streams.Copy(o, text);
            Streams.PutC('\n', o);
        }, null, output);

    /// <summary>The end-of-file marker, chosen to fit in a code point variable (upstream's <c>CH32EOF</c>).</summary>
    public const uint EndOfFile = 0xFFFFFFFFu;

    /// <summary>
    /// Reads the lines of a file's contents, delimited by any of LF, CR, LF CR or
    /// CR LF (the last line need not be terminated), and sends each to the iterator.
    /// Returns the line count that results.
    /// </summary>
    public static int Read<TState>(byte[] contents, bool escapeOddities,
        Action<TextStream, TextFilePosition, TState> iterator, TextFilePosition? startAt, TState state,
        Filename? file = null)
    {
        // As upstream, resuming from a saved position also resumes its decoder state.
        var tfp = startAt?.Clone() ?? new TextFilePosition
        {
            LineCount = 1,
            LinePosition = 0,
            skipTerminator = 'X',
            ufb = escapeOddities ? UnicodeFileBuffer.CreateFiltered(UnicodeHandling.Unicode) : UnicodeFileBuffer.Create(),
        };
        tfp.handle = new ByteReader(contents) { Position = startAt is null ? 0 : tfp.LinePosition };
        tfp.ActivelyScanning = true;
        tfp.TextFileFilename = file;

        var line = Streams.NewInMemory();
        var i = 0;
        uint c = ' ';
        while (c != EndOfFile && tfp.ActivelyScanning)
        {
            c = Utf8FGetC(tfp.handle, ref tfp.ufb);
            if (c == EndOfFile || c == 0x0A || c == 0x0D)
            {
                Str.PutAt(line, i, 0);
                if (i > 0 || c != tfp.skipTerminator)
                {
                    iterator(line, tfp, state);
                    tfp.LineCount++;
                    if (c == 0x0A) tfp.skipTerminator = 0x0D;
                    if (c == 0x0D) tfp.skipTerminator = 0x0A;
                }
                else
                {
                    tfp.skipTerminator = 'X';
                }
                tfp.LinePosition = tfp.handle.Position;
                i = 0;
            }
            else
            {
                Str.PutAt(line, i++, c);
            }
        }
        if (i > 0 && tfp.ActivelyScanning)
        {
            iterator(line, tfp, state);
            tfp.LineCount++;
        }
        return tfp.LineCount;
    }

    /// <summary>Called by an iterator to stop reading the rest of the file.</summary>
    public static void LoseInterest(TextFilePosition tfp) => tfp.ActivelyScanning = false;

    /// <summary>
    /// Reads one character from UTF-8 input. Malformed sequences come out as <c>?</c>;
    /// the byte-order mark 0xFEFF is returned as itself, and the end as <see cref="EndOfFile"/>.
    /// </summary>
    internal static uint Utf8FGetC(ByteReader from, ref UnicodeFileBuffer ufb)
    {
        if (ufb.counter >= 0)
        {
            if (ufb.counter >= ufb.pending!.Length) ufb.counter = -1;
            else return ufb.pending[ufb.counter++];
        }
        var c = from.Read();
        if (c < 0) return EndOfFile;
        if (c < 0x80) return (uint)c;

        int conts;
        if (c < 0xC0) return '?';
        if (c < 0xE0) { c &= 0x1F; conts = 1; }
        else if (c < 0xF0) { c &= 0xF; conts = 2; }
        else if (c < 0xF8) { c &= 0x7; conts = 3; }
        else if (c < 0xFC) { c &= 0x3; conts = 4; }
        else { c &= 0x1; conts = 5; }
        while (conts > 0)
        {
            var d = from.Read();
            if (d < 0) return '?';
            c = (c << 6) + (d & 0x3F);
            conts--;
        }

        if (c == 0xFEFF) return (uint)c;
        if (ufb.mode != UnicodeHandling.None)
        {
            if (c == 0x85) return 0x0D; // NEL, or "next line"
            if (c == 0xA0) return ' '; // non-breaking space
            if (c == 0xD7) return 'x'; // multiplication sign, for scientific notation
            if (c is >= 0x2000 and <= 0x200A) return ' '; // space variants
            if (c is >= 0x2010 and <= 0x2014) return '-'; // rules and dashes
            if (c is >= 0x2018 and <= 0x2019) return '\''; // smart single quotes
            if (c is >= 0x201C and <= 0x201D) return '"'; // smart double quotes
            if (c is >= 0x2028 and <= 0x2029) return 0x0D; // fancy newlines
        }
        if (ufb.mode == UnicodeHandling.Zscii)
        {
            if (c is 0xA1 or 0xA3 or 0xBF) return (uint)c; // pound sign, inverted ! and ?
            if (c is >= 0xC0 and <= 0xFF && c is not (0xD0 or 0xF0 or 0xDE or 0xFE or 0xF7))
                return (uint)c; // accented letters, but not eths, thorns or the division sign
            ufb.pending = string.Create(CultureInfo.InvariantCulture, $"[unicode {c}]");
            ufb.counter = 1;
            return '[';
        }
        return (uint)c;
    }
}

/// <summary>
/// Reads the characters of UTF-8 file contents one at a time, as upstream's
/// <c>TextFiles::utf8_fgetc</c> does on an open file with a filtered buffer.
/// </summary>
public sealed class Utf8CharacterReader(byte[] contents, UnicodeHandling mode)
{
    private readonly ByteReader reader = new(contents);
    private UnicodeFileBuffer ufb = UnicodeFileBuffer.CreateFiltered(mode);

    /// <summary>The next character, or <see cref="TextFiles.EndOfFile"/>.</summary>
    public uint Next() => TextFiles.Utf8FGetC(reader, ref ufb);
}
