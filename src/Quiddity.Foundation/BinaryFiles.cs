// Ported from inweb, foundation module: Chapter 6/Binary Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// An open binary file: upstream's <c>FILE *</c>, opened in mode <c>"rb"</c> or
/// <c>"wb"</c>. It keeps the C library's semantics where callers depend on them:
/// <see cref="Getc"/> returns -1 at the end, the end-of-file flag is set only by a
/// read which runs out and is cleared by <see cref="Seek"/>, and seeking past the
/// end succeeds.
/// </summary>
public sealed class BinaryFile(Stream stream) : IDisposable
{
    private readonly Stream stream = stream;

    /// <summary>Whether a read has run out of data since the last seek (C's <c>feof</c>).</summary>
    public bool Eof { get; private set; }

    /// <summary>Reads one byte, or returns -1 at the end of the file (C's <c>getc</c>).</summary>
    public int Getc()
    {
        int c = stream.ReadByte();
        if (c < 0) Eof = true;
        return c;
    }

    /// <summary>Writes one byte, returning false on failure (C's <c>putc</c> returning <c>EOF</c>).</summary>
    public bool Putc(int c)
    {
        try
        {
            stream.WriteByte((byte)c);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }

    /// <summary>
    /// Reads up to <c>buffer.Length</c> bytes, returning how many were read (C's
    /// <c>fread</c> of single bytes).
    /// </summary>
    public int Read(Span<byte> buffer)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int n = stream.Read(buffer[total..]);
            if (n == 0)
            {
                Eof = true;
                break;
            }
            total += n;
        }
        return total;
    }

    /// <summary>
    /// Moves the file position, returning false if that is impossible (C's <c>fseek</c>
    /// returning nonzero). A position before the start fails; one past the end succeeds.
    /// </summary>
    public bool Seek(long offset, SeekOrigin origin)
    {
        long target = origin switch
        {
            SeekOrigin.Begin => offset,
            SeekOrigin.Current => stream.Position + offset,
            _ => stream.Length + offset,
        };
        if (target < 0) return false;
        stream.Position = target;
        Eof = false;
        return true;
    }

    /// <summary>The current file position (C's <c>ftell</c>).</summary>
    public long Tell() => stream.Position;

    public void Dispose() => stream.Dispose();
}

/// <summary>
/// Reading and writing big-endian binary files, and computing MD5 hashes
/// (upstream's <c>BinaryFiles::</c>).
/// </summary>
public static class BinaryFiles
{
    // ------------------------------------------------------------------------
    // Big-endian integers

    public static bool ReadInt8(BinaryFile binaryFile, out uint result)
    {
        result = 0;
        int c1 = binaryFile.Getc();
        if (c1 == -1) return false;
        result = (uint)c1;
        return true;
    }

    public static bool ReadInt16(BinaryFile binaryFile, out uint result)
    {
        result = 0;
        int c1 = binaryFile.Getc();
        int c2 = binaryFile.Getc();
        if (c1 == -1 || c2 == -1) return false;
        result = ((uint)c1 << 8) + (uint)c2;
        return true;
    }

    public static bool ReadInt32(BinaryFile binaryFile, out uint result)
    {
        result = 0;
        int c1 = binaryFile.Getc();
        int c2 = binaryFile.Getc();
        int c3 = binaryFile.Getc();
        int c4 = binaryFile.Getc();
        if (c1 == -1 || c2 == -1 || c3 == -1 || c4 == -1) return false;
        result = ((uint)c1 << 24) + ((uint)c2 << 16) + ((uint)c3 << 8) + (uint)c4;
        return true;
    }

    public static bool ReadInt64(BinaryFile binaryFile, out ulong result)
    {
        result = 0;
        Span<int> c = stackalloc int[8];
        bool ok = true;
        for (int i = 0; i < 8; i++)
        {
            c[i] = binaryFile.Getc();
            if (c[i] == -1) ok = false;
        }
        if (!ok) return false;
        for (int i = 0; i < 8; i++) result += (ulong)c[i] << (56 - 8 * i);
        return true;
    }

    public static bool WriteInt32(BinaryFile binaryFile, uint val)
    {
        if (!binaryFile.Putc((int)((val >> 24) & 0xFF))) return false;
        if (!binaryFile.Putc((int)((val >> 16) & 0xFF))) return false;
        if (!binaryFile.Putc((int)((val >> 8) & 0xFF))) return false;
        if (!binaryFile.Putc((int)(val & 0xFF))) return false;
        return true;
    }

    /// <summary>Reverses the byte order of a 32-bit value.</summary>
    public static void SwapBytes32(ref uint value) =>
        value = ((value & 0xff) << 24) + ((value & 0xff00) << 8) + ((value & 0xff0000) >> 8) + ((value & 0xff000000) >> 24);

    /// <summary>Reverses the byte order of a 64-bit value.</summary>
    public static void SwapBytes64(ref ulong value) =>
        value = ((value & 0xff) << 56) + ((value & 0xff00) << 40) + ((value & 0xff0000) << 24) + ((value & 0xff000000) << 8)
            + ((value >> 8) & 0xff000000) + ((value >> 24) & 0xff0000) + ((value >> 40) & 0xff00) + ((value >> 56) & 0xff);

    /// <summary>Reads a MIDI-style variable-length integer: seven bits per byte, top bit set on all but the last.</summary>
    public static bool ReadVariableLengthInteger(BinaryFile binaryFile, out uint result)
    {
        result = 0;
        int c;
        do
        {
            c = binaryFile.Getc();
            if (c == -1) return false;
            result = (result << 7) + ((uint)(byte)c & 0x7F);
        } while (((byte)c & 0x80) != 0);
        return true;
    }

    /// <summary>
    /// Reads an 80-bit extended float, as used for AIFF sample rates, as an unsigned
    /// integer: only the top 32 bits of the mantissa and the low byte of the exponent
    /// are used, as upstream does.
    /// </summary>
    public static bool ReadFloat80(BinaryFile binaryFile, out uint result)
    {
        result = 0;
        int c1 = binaryFile.Getc();
        int c2 = binaryFile.Getc();
        if (c1 == -1 || c2 == -1) return false;
        if (!ReadInt32(binaryFile, out uint mantissa)) return false;

        // Upstream shifts the mantissa right once per count of exp = 30 - c2, down to
        // zero, then rounds by the last bit shifted out. When c2 exceeds 30, exp starts
        // negative and the count runs on (wrapping, as the reference build does) for
        // 2^32 + exp shifts. The same result is computed here without the loop.
        uint shifts = unchecked((uint)(30 - c2));
        if (shifts > 0)
        {
            uint prev = shifts - 1 < 32 ? mantissa >> (int)(shifts - 1) : 0;
            mantissa = shifts < 32 ? mantissa >> (int)shifts : 0;
            if ((prev & 1) != 0) mantissa++;
        }

        result = mantissa;
        return true;
    }

    /// <summary>Reads <paramref name="length"/> bytes, failing if the file holds fewer.</summary>
    public static bool ReadString(BinaryFile binaryFile, out byte[] text, uint length)
    {
        text = new byte[length];
        if (length > 0 && binaryFile.Read(text) != length) return false;
        return true;
    }

    // ------------------------------------------------------------------------
    // Files

    /// <summary>The size of a file in bytes, or -1 if it cannot be opened.</summary>
    public static long Size(FoundationModule f, Filename file)
    {
        var testFile = TryToOpenForReading(f, file);
        if (testFile is null) return -1;
        using (testFile)
        {
            if (!testFile.Seek(0, SeekOrigin.End)) f.Errors.FatalWithFile("fseek failed on linked file", file);
            return testFile.Tell();
        }
    }

    public static BinaryFile OpenForReading(FoundationModule f, Filename file)
    {
        var handle = TryToOpenForReading(f, file);
        if (handle is null) f.Errors.FatalWithFile("unable to read file", file);
        return handle!;
    }

    public static BinaryFile? TryToOpenForReading(FoundationModule f, Filename file) =>
        Filenames.OpenForReading(f, file) is { } stream ? new BinaryFile(stream) : null;

    public static BinaryFile OpenForWriting(FoundationModule f, Filename file)
    {
        var handle = TryToOpenForWriting(f, file);
        if (handle is null) f.Errors.FatalWithFile("unable to write file", file);
        return handle!;
    }

    public static BinaryFile? TryToOpenForWriting(FoundationModule f, Filename file) =>
        Filenames.OpenForWriting(f, file) is { } stream ? new BinaryFile(stream) : null;

    public static void Close(BinaryFile handle) => handle.Dispose();

    /// <summary>
    /// Copies a file byte for byte, returning its size, or -1 on failure if errors are
    /// suppressed; otherwise a failure is fatal.
    /// </summary>
    public static int Copy(FoundationModule f, Filename? from, Filename? to, bool suppressError)
    {
        if (from is null || to is null) f.Errors.Fatal("files confused in copier");

        var fromFile = TryToOpenForReading(f, from!);
        if (fromFile is null)
        {
            if (!suppressError) f.Errors.FatalWithFile("unable to read file", from);
            return -1;
        }
        var toFile = TryToOpenForWriting(f, to!);
        if (toFile is null)
        {
            fromFile.Dispose();
            if (!suppressError) f.Errors.FatalWithFile("unable to write to file", to);
            return -1;
        }

        int size = 0;
        while (true)
        {
            int c = fromFile.Getc();
            if (c == -1) break;
            size++;
            toFile.Putc(c);
        }

        Close(fromFile);
        Close(toFile);
        return size;
    }

    /// <summary>Deletes a file, returning 0 on success and nonzero on failure, as C's <c>remove</c> does.</summary>
    public static int Delete(FoundationModule f, Filename victim) => Platform.DeleteFile(f.HostPath(victim));

    // ------------------------------------------------------------------------
    // MD5 hash computation

    private static readonly uint[] Md5Shifts =
    [
        7, 12, 17, 22, 7, 12, 17, 22, 7, 12, 17, 22, 7, 12, 17, 22,
        5, 9, 14, 20, 5, 9, 14, 20, 5, 9, 14, 20, 5, 9, 14, 20,
        4, 11, 16, 23, 4, 11, 16, 23, 4, 11, 16, 23, 4, 11, 16, 23,
        6, 10, 15, 21, 6, 10, 15, 21, 6, 10, 15, 21, 6, 10, 15, 21,
    ];

    private static readonly uint[] Md5K =
    [
        0xd76aa478, 0xe8c7b756, 0x242070db, 0xc1bdceee,
        0xf57c0faf, 0x4787c62a, 0xa8304613, 0xfd469501,
        0x698098d8, 0x8b44f7af, 0xffff5bb1, 0x895cd7be,
        0x6b901122, 0xfd987193, 0xa679438e, 0x49b40821,
        0xf61e2562, 0xc040b340, 0x265e5a51, 0xe9b6c7aa,
        0xd62f105d, 0x02441453, 0xd8a1e681, 0xe7d3fbc8,
        0x21e1cde6, 0xc33707d6, 0xf4d50d87, 0x455a14ed,
        0xa9e3e905, 0xfcefa3f8, 0x676f02d9, 0x8d2a4c8a,
        0xfffa3942, 0x8771f681, 0x6d9d6122, 0xfde5380c,
        0xa4beea44, 0x4bdecfa9, 0xf6bb4b60, 0xbebfbc70,
        0x289b7ec6, 0xeaa127fa, 0xd4ef3085, 0x04881d05,
        0xd9d4d039, 0xe6db99e5, 0x1fa27cf8, 0xc4ac5665,
        0xf4292244, 0x432aff97, 0xab9423a7, 0xfc93a039,
        0x655b59c3, 0x8f0ccc92, 0xffeff47d, 0x85845dd1,
        0x6fa87e4f, 0xfe2ce6e0, 0xa3014314, 0x4e0811a1,
        0xf7537e82, 0xbd3af235, 0x2ad7d2bb, 0xeb86d391,
    ];

    /// <summary>
    /// Writes the MD5 hash of a file as 32 lower-case hex digits. The optional
    /// <paramref name="mask"/> says which byte positions to treat as if they were zero;
    /// with no mask, the result is the canonical MD5.
    /// </summary>
    public static void Md5(FoundationModule f, TextStream? output, Filename file, Func<ulong, bool>? mask)
    {
        var state = new Md5State();
        var bin = OpenForReading(f, file);
        ulong length = 0;
        while (ReadInt8(bin, out uint b))
        {
            if (mask is not null && mask(length)) b = 0;
            state.ProcessByte(b);
            length++;
        }
        ulong originalLength = length * 8;

        state.ProcessByte(0x80);
        length++;
        while (length % 64 != 56)
        {
            state.ProcessByte(0);
            length++;
        }
        for (int shift = 0; shift < 64; shift += 8) state.ProcessByte((uint)((originalLength >> shift) & 0xFF));

        foreach (var word in (ReadOnlySpan<uint>)[state.A0, state.B0, state.C0, state.D0])
            f.WriteTo(output, "%02x%02x%02x%02x", word % 0x100, (word >> 8) % 0x100, (word >> 16) % 0x100, (word >> 24) % 0x100);

        Close(bin);
    }

    private sealed class Md5State
    {
        public uint A0 = 0x67452301, B0 = 0xefcdab89, C0 = 0x98badcfe, D0 = 0x10325476;
        private readonly uint[] buffer = new uint[64];
        private readonly uint[] m = new uint[16];
        private int bc;

        public void ProcessByte(uint b)
        {
            buffer[bc++] = b % 0x100;
            if (bc < 64) return;
            bc = 0;
            for (int i = 0; i < 16; i++)
                m[i] = buffer[i * 4 + 3] * 0x1000000 + buffer[i * 4 + 2] * 0x10000 + buffer[i * 4 + 1] * 0x100 + buffer[i * 4 + 0];
            uint a = A0, bb = B0, c = C0, d = D0;
            for (uint i = 0; i < 64; i++)
            {
                uint fn, g;
                if (i < 16)
                {
                    fn = (bb & c) | (~bb & d);
                    g = i;
                }
                else if (i < 32)
                {
                    fn = (d & bb) | (~d & c);
                    g = (5 * i + 1) % 16;
                }
                else if (i < 48)
                {
                    fn = bb ^ c ^ d;
                    g = (3 * i + 5) % 16;
                }
                else
                {
                    fn = c ^ (bb | ~d);
                    g = 7 * i % 16;
                }
                fn += a + Md5K[i] + m[g];
                a = d;
                d = c;
                c = bb;
                bb += Rotate(fn, Md5Shifts[i]);
            }
            A0 += a;
            B0 += bb;
            C0 += c;
            D0 += d;
        }
    }

    /// <summary>Rotates a 32-bit value left.</summary>
    public static uint Rotate(uint value, uint shift)
    {
        if ((shift &= 31) == 0) return value;
        return (value << (int)shift) | (value >> (int)(32 - shift));
    }
}
