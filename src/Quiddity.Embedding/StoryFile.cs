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

    /// <summary>
    /// A picture or sound of a Blorb, as its resource index names it, or null if it has no
    /// such resource. A chunk of type <c>FORM</c> (an AIFF sound) is given whole, header and
    /// all, as it is a file in itself; any other chunk is given without its header.
    /// </summary>
    public static StoryResource? Resource(ReadOnlySpan<byte> blorb, ResourceKind kind, int number)
    {
        if (blorb.Length < 12 || !blorb[..4].SequenceEqual("FORM"u8) || !blorb.Slice(8, 4).SequenceEqual("IFRS"u8))
            return null;
        var usage = kind == ResourceKind.Picture ? "Pict"u8 : "Snd "u8;
        var end = (int)Math.Min(blorb.Length, 8L + BinaryPrimitives.ReadUInt32BigEndian(blorb[4..]));
        for (var at = 12; at + 8 <= end;)
        {
            var length = BinaryPrimitives.ReadUInt32BigEndian(blorb[(at + 4)..]);
            if (blorb.Slice(at, 4).SequenceEqual("RIdx"u8))
            {
                var count = BinaryPrimitives.ReadUInt32BigEndian(blorb[(at + 8)..]);
                for (var i = 0L; i < count; i++)
                {
                    var entry = at + 12 + 12 * i;
                    if (entry + 12 > blorb.Length) break;
                    var e = blorb.Slice((int)entry, 12);
                    if (!e[..4].SequenceEqual(usage) || BinaryPrimitives.ReadUInt32BigEndian(e[4..]) != (uint)number) continue;
                    var start = BinaryPrimitives.ReadUInt32BigEndian(e[8..]);
                    if (start + 8L > blorb.Length) return null;
                    var type = System.Text.Encoding.ASCII.GetString(blorb.Slice((int)start, 4));
                    var size = BinaryPrimitives.ReadUInt32BigEndian(blorb[((int)start + 4)..]);
                    if (start + 8L + size > blorb.Length) return null;
                    var data = type == "FORM"
                        ? blorb.Slice((int)start, 8 + (int)size)
                        : blorb.Slice((int)start + 8, (int)size);
                    return new StoryResource(kind, number, type, data.ToArray());
                }
                return null;
            }
            at = (int)Math.Min(int.MaxValue, at + 8L + length + (length & 1));
        }
        return null;
    }

    /// <summary>
    /// Binds a story file and the pictures and sounds a project's <c>manifest.plist</c>
    /// lists into a Blorb, as a release would, so that a story built but not released can
    /// be played with them. Files that are missing, or of a kind a Blorb cannot hold, are
    /// left out.
    /// </summary>
    /// <param name="story">The story file: Glulx or the Z-machine.</param>
    /// <param name="format">Its format.</param>
    /// <param name="resources">The pictures and sounds, by kind and number, with their files' contents.</param>
    public static byte[] Bind(byte[] story, StoryFormat format, IEnumerable<(ResourceKind Kind, int Number, byte[] Data)> resources)
    {
        var chunks = new List<(string Usage, int Number, string Type, byte[] Data)>
        {
            ("Exec", 0, format == StoryFormat.Glulx ? "GLUL" : "ZCOD", story),
        };
        foreach (var (kind, number, data) in resources.OrderBy(r => r.Kind).ThenBy(r => r.Number))
        {
            if (ChunkTypeOf(data) is not { } type) continue;
            if (kind == ResourceKind.Picture ? type is not ("PNG " or "JPEG") : type is not ("OGGV" or "FORM" or "MOD ")) continue;
            chunks.Add((kind == ResourceKind.Picture ? "Pict" : "Snd ", number, type, data));
        }

        // FORM, its length, IFRS; the resource index; then each chunk, padded to an even length
        var index = 12 + 12 * chunks.Count;
        var starts = new List<long>();
        long at = 12 + 8 + index;
        foreach (var chunk in chunks)
        {
            starts.Add(at);
            // A FORM chunk is the whole AIFF file, which has its own header
            var size = chunk.Type == "FORM" ? chunk.Data.Length : 8 + chunk.Data.Length;
            at += size + (size & 1);
        }
        if (at > int.MaxValue) throw new InvalidDataException("The story and its resources are too large for a Blorb.");
        var blorb = new byte[at];
        var span = blorb.AsSpan();
        "FORM"u8.CopyTo(span);
        BinaryPrimitives.WriteUInt32BigEndian(span[4..], (uint)(at - 8));
        "IFRS"u8.CopyTo(span[8..]);
        "RIdx"u8.CopyTo(span[12..]);
        BinaryPrimitives.WriteUInt32BigEndian(span[16..], (uint)(4 + 12 * chunks.Count));
        BinaryPrimitives.WriteUInt32BigEndian(span[20..], (uint)chunks.Count);
        for (var i = 0; i < chunks.Count; i++)
        {
            var (usage, number, type, data) = chunks[i];
            var entry = span[(24 + 12 * i)..];
            System.Text.Encoding.ASCII.GetBytes(usage, entry);
            BinaryPrimitives.WriteUInt32BigEndian(entry[4..], (uint)number);
            BinaryPrimitives.WriteUInt32BigEndian(entry[8..], (uint)starts[i]);
            var chunk = span[(int)starts[i]..];
            if (type == "FORM")
            {
                data.CopyTo(chunk);
                continue;
            }
            System.Text.Encoding.ASCII.GetBytes(type, chunk);
            BinaryPrimitives.WriteUInt32BigEndian(chunk[4..], (uint)data.Length);
            data.CopyTo(chunk[8..]);
        }
        return blorb;
    }

    /// <summary>The Blorb chunk type for a picture or sound file, told by its first bytes, or null.</summary>
    private static string? ChunkTypeOf(byte[] data)
    {
        var d = data.AsSpan();
        if (d.Length >= 8 && d[..8].SequenceEqual((ReadOnlySpan<byte>)[0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A]))
            return "PNG ";
        if (d.Length >= 3 && d[0] == 0xFF && d[1] == 0xD8 && d[2] == 0xFF) return "JPEG";
        if (d.Length >= 4 && d[..4].SequenceEqual("OggS"u8)) return "OGGV";
        // An AIFF file is a FORM of type AIFF, whose length must agree with the file's
        if (d.Length >= 12 && d[..4].SequenceEqual("FORM"u8) && d.Slice(8, 4).SequenceEqual("AIFF"u8)
            && BinaryPrimitives.ReadUInt32BigEndian(d[4..]) + 8L == d.Length)
            return "FORM";
        // A MOD has no magic number at its start; its four-letter signature is at byte 1080
        if (d.Length >= 1084 && d.Slice(1080, 4) is var sig && (sig.SequenceEqual("M.K."u8) || sig.SequenceEqual("M!K!"u8)
            || sig.SequenceEqual("FLT4"u8) || sig.SequenceEqual("4CHN"u8) || sig.SequenceEqual("6CHN"u8) || sig.SequenceEqual("8CHN"u8)))
            return "MOD ";
        return null;
    }

    /// <summary>
    /// The pictures and sounds a project's <c>manifest.plist</c> lists, as Inform writes it
    /// for the apps to play a story built but not released: under the keys <c>Graphics</c>
    /// and <c>Sounds</c>, each a dictionary from resource number to a file's path, relative
    /// to the project's materials folder unless it is absolute.
    /// </summary>
    public static List<(ResourceKind Kind, int Number, string Path)> ManifestResources(string manifest, string materials)
    {
        var found = new List<(ResourceKind, int, string)>();
        var plist = System.Xml.Linq.XDocument.Parse(manifest, System.Xml.Linq.LoadOptions.None);
        var top = plist.Root?.Element("dict");
        if (top is null) return found;
        var items = top.Elements().ToList();
        for (var i = 0; i + 1 < items.Count; i++)
        {
            if (items[i].Name != "key" || items[i + 1].Name != "dict") continue;
            ResourceKind? kind = items[i].Value switch
            {
                "Graphics" => ResourceKind.Picture,
                "Sounds" => ResourceKind.Sound,
                _ => null,
            };
            if (kind is null) continue;
            var entries = items[i + 1].Elements().ToList();
            for (var j = 0; j + 1 < entries.Count; j += 2)
            {
                if (entries[j].Name != "key" || entries[j + 1].Name != "string") continue;
                if (!int.TryParse(entries[j].Value, System.Globalization.NumberStyles.None,
                        System.Globalization.CultureInfo.InvariantCulture, out var number)) continue;
                var path = entries[j + 1].Value;
                found.Add((kind.Value, number, System.IO.Path.IsPathRooted(path) ? path : System.IO.Path.Combine(materials, path)));
            }
        }
        return found;
    }
}
