// Part of Quiddity: the few C standard I/O functions CheapGlk uses, for its port.
// Licensed under the Artistic License 2.0. Adapted from Quiddity.Inform6's CRuntime.cs.

using System.Text;

namespace Quiddity.Ephemeris.CheapGlk;

/// <summary>
/// A C <c>FILE *</c> as CheapGlk uses it: a file opened with <c>fopen</c>, or the process's
/// standard output or input. Files are read and written byte by byte as C stdio does them
/// on Linux, where text and binary modes are the same.
/// </summary>
internal sealed class CFile
{
    private readonly Stream stream;
    private readonly bool owned;
    private bool closed;

    // Standard output is buffered here, and written to the underlying stream by Flush.
    private readonly MemoryStream? outbuf;

    private CFile(Stream stream, bool owned, bool isStdout)
    {
        this.stream = stream;
        this.owned = owned;
        if (isStdout) outbuf = new MemoryStream();
    }

    /// <summary>A FILE for the process's standard output, written through one buffer.</summary>
    public static CFile ForStdout(Stream stdout) => new(stdout, false, true);

    /// <summary>A FILE for the process's standard input.</summary>
    public static CFile ForStdin(Stream stdin) => new(new BufferedStream(stdin), false, false);

    /// <summary>
    /// C's <c>fopen</c>, with <paramref name="path"/> taken relative to
    /// <paramref name="directory"/> unless absolute; null if the file cannot be opened.
    /// Modes are <c>r</c>, <c>w</c>, <c>a</c>, each with an optional <c>+</c> and <c>b</c>.
    /// </summary>
    public static CFile? Open(string directory, string path, string mode)
    {
        if (path.Length == 0) return null;
        string full;
        try
        {
            full = Path.IsPathRooted(path) ? path : Path.Combine(directory, path);
        }
        catch (ArgumentException)
        {
            return null;
        }
        var m = mode.Replace("b", "", StringComparison.Ordinal);
        const FileShare share = FileShare.ReadWrite | FileShare.Delete;
        try
        {
            if (Directory.Exists(full)) return null; // fopen of a directory fails (EISDIR) for writing; reading it fails too
            Stream s = m switch
            {
                "r" => new FileStream(full, FileMode.Open, FileAccess.Read, share),
                "r+" => new FileStream(full, FileMode.Open, FileAccess.ReadWrite, share),
                "w" => new FileStream(full, FileMode.Create, FileAccess.Write, share),
                "w+" => new FileStream(full, FileMode.Create, FileAccess.ReadWrite, share),
                "a" => new FileStream(full, FileMode.Append, FileAccess.Write, share),
                _ => throw new ArgumentException("fopen mode " + mode),
            };
            return new CFile(s, true, false);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException or System.Security.SecurityException)
        {
            return null;
        }
    }

    /// <summary>C's <c>fclose</c>.</summary>
    public void Close()
    {
        if (closed) return;
        closed = true;
        Flush();
        if (owned) stream.Dispose();
    }

    /// <summary>C's <c>fflush</c>: for standard output, writes what is buffered.</summary>
    public void Flush()
    {
        if (outbuf != null)
        {
            if (outbuf.Length > 0)
            {
                stream.Write(outbuf.GetBuffer(), 0, (int)outbuf.Length);
                outbuf.SetLength(0);
            }
            stream.Flush();
        }
        else if (stream.CanWrite)
        {
            stream.Flush();
        }
    }

    /// <summary>C's <c>getc</c>: a byte, or -1 (EOF).</summary>
    public int Getc() => stream.ReadByte();

    /// <summary>C's <c>putc</c>: writes the byte <c>(unsigned char)c</c>.</summary>
    public int Putc(int c)
    {
        if (outbuf != null) outbuf.WriteByte((byte)c);
        else stream.WriteByte((byte)c);
        return (byte)c;
    }

    /// <summary>C's <c>fwrite</c> of bytes.</summary>
    public int Write(ReadOnlySpan<byte> bytes)
    {
        if (outbuf != null) outbuf.Write(bytes);
        else stream.Write(bytes);
        return bytes.Length;
    }

    /// <summary>Writes a string's characters as UTF-8, as printf writes a C string's bytes.</summary>
    public void Puts(string s) => Write(Encoding.UTF8.GetBytes(s));

    /// <summary>C's <c>fread</c> of bytes: returns the number read.</summary>
    public int Read(Span<byte> buffer)
    {
        var total = 0;
        while (total < buffer.Length)
        {
            var n = stream.Read(buffer[total..]);
            if (n == 0) break;
            total += n;
        }
        return total;
    }

    /// <summary>
    /// C's <c>fgets(buf, n, fl)</c>: reads up to n-1 bytes, stopping after a newline, and
    /// ends them with a zero byte. False (C's NULL) if end of input comes before any byte
    /// is read, or if n is not positive; with n == 1, stores just the zero byte.
    /// </summary>
    public bool Fgets(Ptr<byte> buf, int n)
    {
        if (n <= 0) return false;
        var count = 0;
        while (count < n - 1)
        {
            var c = stream.ReadByte();
            if (c < 0)
            {
                if (count == 0) return false;
                break;
            }
            buf[count++] = (byte)c;
            if (c == '\n') break;
        }
        buf[count] = 0;
        return true;
    }

    /// <summary>C's <c>fseek</c>: 0, or -1 if the position would be negative.</summary>
    public int Seek(long offset, int whence)
    {
        long basepos = whence switch
        {
            1 => stream.Position,
            2 => stream.Length,
            _ => 0,
        };
        var target = basepos + offset;
        if (target < 0) return -1;
        stream.Seek(target, SeekOrigin.Begin);
        return 0;
    }

    /// <summary>C's <c>ftell</c>.</summary>
    public long Tell() => stream.Position;
}
