// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Buffers.Binary;

namespace Quiddity;

/// <summary>
/// A story file to play, told apart by its first bytes: Glulx, the Z-machine, or either
/// wrapped in a Blorb (an IFF file of form <c>IFRS</c>, whose resource index names the
/// executable chunk, <c>GLUL</c> or <c>ZCOD</c>).
/// </summary>
internal sealed record StoryFile(StoryFormat Format, byte[] Executable, byte[]? Blorb)
{
    public static StoryFile Read(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (IsBlorb(bytes))
        {
            var (type, executable) = ExecutableChunk(bytes);
            return type switch
            {
                "GLUL" => new StoryFile(StoryFormat.Glulx, executable, bytes),
                "ZCOD" => new StoryFile(StoryFormat.ZMachine, executable, bytes),
                _ => throw new InvalidDataException($"The Blorb's story is of a kind that cannot be played: '{type}'."),
            };
        }
        if (bytes.Length >= 4 && bytes.AsSpan(0, 4).SequenceEqual("Glul"u8)) return new StoryFile(StoryFormat.Glulx, bytes, null);
        if (bytes.Length >= 64 && bytes[0] is >= 1 and <= 8) return new StoryFile(StoryFormat.ZMachine, bytes, null);
        throw new InvalidDataException("This is not a story file: not Glulx, the Z-machine or a Blorb.");
    }

    private static bool IsBlorb(byte[] bytes) =>
        bytes.Length >= 12 && bytes.AsSpan(0, 4).SequenceEqual("FORM"u8) && bytes.AsSpan(8, 4).SequenceEqual("IFRS"u8);

    /// <summary>The executable chunk the resource index names, with its type.</summary>
    private static (string Type, byte[] Data) ExecutableChunk(byte[] bytes)
    {
        var end = (int)Math.Min(bytes.Length, 8L + BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(4)));
        for (var at = 12; at + 8 <= end;)
        {
            var id = System.Text.Encoding.ASCII.GetString(bytes, at, 4);
            var length = (int)BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(at + 4));
            if (id == "RIdx")
            {
                var count = (int)BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(at + 8));
                for (var i = 0; i < count; i++)
                {
                    var entry = at + 12 + 12 * i;
                    if (entry + 12 > bytes.Length) break;
                    if (!bytes.AsSpan(entry, 4).SequenceEqual("Exec"u8)) continue;
                    var start = (int)BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(entry + 8));
                    if (start < 0 || start + 8 > bytes.Length) break;
                    var type = System.Text.Encoding.ASCII.GetString(bytes, start, 4);
                    var size = (int)BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(start + 4));
                    if (size < 0 || start + 8 + size > bytes.Length) break;
                    return (type, bytes.AsSpan(start + 8, size).ToArray());
                }
                break;
            }
            at += 8 + length + (length & 1);
        }
        throw new InvalidDataException("The Blorb holds no story to play.");
    }
}
