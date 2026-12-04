// Ported from Inform 7, inblorb: Chapter 2/Blorb Writer.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>Writing the Blorb file, an IFF file of chunks (upstream's <c>Writer::</c>).</summary>
public sealed partial class InblorbTool
{
    /// <summary>A chunk of the Blorb file, in order of creation (upstream's <c>chunk_metadata</c>).</summary>
    private sealed class ChunkMetadata
    {
        public Filename? ChunkFile;
        public byte[]? DataInMemory;
        public int LengthOfDataInMemory;
        public string ChunkType = "";
        public string? IndexEntry;
        public int ResourceId;
        public int ByteOffset;
        public int Size;
    }

    /// <summary>A description of a resource, for partially sighted or deaf users (upstream's <c>rdes_record</c>).</summary>
    private sealed class RdesRecord
    {
        public int Usage;
        public int ResourceId;

        /// <summary>The description, in ISO Latin-1, as upstream's C string.</summary>
        public byte[] Description = [];
    }

    private int totalSizeOfBlorbChunks;
    private int noIndexedChunks;

    private readonly List<ChunkMetadata> chunks = [];
    private List<int>? soundResource;
    private List<int>? pictResource;
    private List<int>? dataResource;
    private readonly List<RdesRecord> rdesRecords = [];
    private int sizeOfRdesChunk;
    private bool mp3WarningIssued;

    // Big-endian integers

    private static void FourWord(BinaryFile F, int n)
    {
        F.Putc(n / 0x1000000 % 0x100);
        F.Putc(n / 0x10000 % 0x100);
        F.Putc(n / 0x100 % 0x100);
        F.Putc(n % 0x100);
    }

    private static void OneByte(BinaryFile F, int n) => F.Putc(n % 0x100);

    private static void SFourWord(byte[] F, int at, int n)
    {
        F[at] = (byte)(n / 0x1000000 % 0x100);
        F[at + 1] = (byte)(n / 0x10000 % 0x100);
        F[at + 2] = (byte)(n / 0x100 % 0x100);
        F[at + 3] = (byte)(n % 0x100);
    }

    private static void STwoWord(byte[] F, int at, int n)
    {
        F[at] = (byte)(n / 0x100 % 0x100);
        F[at + 1] = (byte)(n % 0x100);
    }

    private static void WriteAscii(BinaryFile F, string s)
    {
        foreach (var c in s) F.Putc(c);
    }

    // Chunks

    /// <summary>
    /// Adds a chunk, whose data is either in a file on disc or, if <paramref name="data"/>
    /// is given, <paramref name="length"/> bytes in memory.
    /// </summary>
    private void AddChunkToBlorb(string id, int resourceNum, Filename? suppliedFilename, string? index,
        byte[]? data, int length)
    {
        if (!ChunkTypeIsLegal(id)) BlorbFatal("tried to complete non-Blorb chunk");
        if (!IndexEntryIsLegal(index)) BlorbFatal("tried to include mis-indexed chunk");

        var current = new ChunkMetadata();
        chunks.Add(current);

        if (data is not null)
        {
            current.DataInMemory = new byte[length];
            current.ChunkFile = null;
            current.LengthOfDataInMemory = length;
            Array.Copy(data, current.DataInMemory, length);
        }
        else
        {
            current.DataInMemory = null;
            current.ChunkFile = suppliedFilename;
            current.LengthOfDataInMemory = -1;
        }

        current.ChunkType = id;
        current.IndexEntry = index;
        if (current.IndexEntry is not null) noIndexedChunks++;
        current.ByteOffset = totalSizeOfBlorbChunks;
        current.ResourceId = resourceNum;

        int size;
        if (data is not null) size = length;
        else size = (int)BinaryFiles.Size(f, suppliedFilename!);
        if (!ChunkTypeIsAlreadyAnIff(current.ChunkType))
            size += 8;
        current.Size = size;

        totalSizeOfBlorbChunks += current.Size;
        if (current.Size % 2 == 1) totalSizeOfBlorbChunks++;

        if (verboseMode)
            f.Print("! Begun chunk %s: fn is <%f> (innate size %d)\n",
                current.ChunkType, current.ChunkFile, current.Size);
    }

    private static readonly string[] LegalBlorbChunkTypes =
    [
        "AUTH", "(c) ", "Fspc", "RelN", "IFmd",
        "JPEG", "PNG ",
        "AIFF", "OGGV", "MIDI", "MOD ",
        "TEXT", "BINA",
        "ZCOD", "GLUL",
        "RDes",
    ];

    private static readonly string[] LegalBlorbIndexEntries = ["Pict", "Snd ", "Exec", "Data"];

    private static bool ChunkTypeIsLegal(string? type) => type is not null && LegalBlorbChunkTypes.Contains(type);

    private static bool IndexEntryIsLegal(string? entry) => entry is null || LegalBlorbIndexEntries.Contains(entry);

    /// <summary>
    /// Whether a resource number has been seen before in the list; if not, it is added.
    /// </summary>
    private static bool ResourceSeen(List<int> L, int value)
    {
        if (L.Contains(value)) return true;
        L.Add(value);
        return false;
    }

    private static bool ChunkTypeIsAlreadyAnIff(string type) => type == "AIFF";

    /// <summary>
    /// The bytes of a text for an <c>AUTH</c> or <c>(c) </c> chunk. Upstream writes the bytes
    /// of the text stream's structure in memory, not its text (a bug, which makes the
    /// chunk's contents vary from run to run); here the text is written in ISO Latin-1,
    /// with the length upstream gives the chunk.
    /// </summary>
    private static byte[] ChunkTextBytes(TextStream? t)
    {
        var L = Str.Len(t);
        var b = new byte[L];
        for (var i = 0; i < L; i++)
        {
            var c = Str.GetAt(t, i);
            b[i] = c < 256 ? (byte)c : (byte)'?';
        }
        return b;
    }

    private void AuthorChunk(TextStream? t)
    {
        if (verboseMode) f.Print("! Author: <%S>\n", t);
        AddChunkToBlorb("AUTH", 0, null, null, ChunkTextBytes(t), Str.Len(t));
    }

    private void CopyrightChunk(TextStream? t)
    {
        if (verboseMode) f.Print("! Copyright declaration: <%S>\n", t);
        AddChunkToBlorb("(c) ", 0, null, null, ChunkTextBytes(t), Str.Len(t));
    }

    private void FrontispieceChunk(int pn)
    {
        if (verboseMode) f.Print("! Frontispiece is image %d\n", pn);
        var data = new byte[4];
        SFourWord(data, 0, pn);
        AddChunkToBlorb("Fspc", 0, null, null, data, 4);
    }

    private void ReleaseChunk(int rn)
    {
        if (verboseMode) f.Print("! Release number is %d\n", rn);
        var data = new byte[2];
        STwoWord(data, 0, rn);
        AddChunkToBlorb("RelN", 0, null, null, data, 2);
    }

    /// <summary>A copy of a text in ISO Latin-1, as upstream's <c>Str::copy_to_ISO_string</c> makes.</summary>
    private static byte[] IsoString(TextStream? alt)
    {
        var bytes = new List<byte>();
        for (var i = 0; i < Str.Len(alt); i++)
        {
            var c = Str.GetAt(alt, i);
            bytes.Add(c < 256 ? (byte)c : (byte)'?');
        }
        // A zero byte ends the C string.
        var z = bytes.IndexOf(0);
        return z < 0 ? [.. bytes] : [.. bytes.GetRange(0, z)];
    }

    private void PictureChunk(int n, Filename fn, TextStream? alt)
    {
        var type = "PNG ";
        var form = Filenames.GuessFormat(fn);
        if (form == FileFormat.Jpeg) type = "JPEG";
        else if (form == FileFormat.Png) type = "PNG ";
        else BlorbError1F("image file has unknown file extension "
            + "(expected e.g. '.png' for PNG, '.jpeg' for JPEG)", fn);

        if (n < 1) BlorbFatal("Picture resource number is less than 1");
        pictResource ??= [];
        if (ResourceSeen(pictResource, n))
            BlorbFatal("Duplicate Picture resource number");

        AddChunkToBlorb(type, n, fn, "Pict", null, 0);
        if (Str.Len(alt) > 0) AddRdesRecord(1, n, IsoString(alt));

        RegisterPicture(n, fn, alt);
        noPicturesIncluded++;
    }

    private void PictureChunkText(TextStream? name, Filename F)
    {
        if (Str.Len(name) == 0)
            f.Print("! Null picture ID, using %d\n", pictureResourceNum);
        else
            f.Print("Constant PICTURE_%S = %d;\n", name, pictureResourceNum);
        pictureResourceNum++;
        PictureChunk(pictureResourceNum, F, Str.Literal(""));
    }

    private void SoundChunk(int n, Filename fn, TextStream? alt)
    {
        var type = "AIFF";
        var form = Filenames.GuessFormat(fn);
        if (form == FileFormat.Ogg) type = "OGGV";
        else if (form == FileFormat.Midi) type = "MIDI";
        else if (form == FileFormat.Mod) type = "MOD ";
        else if (form == FileFormat.Aiff) type = "AIFF";
        else if (form == FileFormat.Mp3)
        {
            if (!mp3WarningIssued)
            {
                mp3WarningIssued = true;
                BlorbWarning(Str.Literal(".mp3 sound file support is new in Blorb"));
            }
            type = "MP3 ";
        }
        else
        {
            BlorbError1F("sound file has unknown file extension "
                + "(expected e.g. '.ogg', '.midi', '.mod', '.mp3' or '.aiff', as appropriate)", fn);
        }

        if (n < 3) BlorbFatal("Sound resource number is less than 3");
        soundResource ??= [];
        if (ResourceSeen(soundResource, n)) BlorbFatal("Duplicate Sound resource number");

        AddChunkToBlorb(type, n, fn, "Snd ", null, 0);
        if (Str.Len(alt) > 0) AddRdesRecord(2, n, IsoString(alt));
        RegisterSound(n, fn, alt);
        noSoundsIncluded++;
    }

    private void SoundChunkText(TextStream? name, Filename F)
    {
        if (Str.Len(name) == 0)
            f.Print("! Null sound ID, using %d\n", soundResourceNum);
        else
            f.Print("Constant SOUND_%S = %d;\n", name, soundResourceNum);
        soundResourceNum++;
        SoundChunk(soundResourceNum, F, Str.Literal(""));
    }

    private void DataChunk(int n, Filename fn, TextStream? format)
    {
        var type = "BINA";
        if (Str.EqInsensitive(format, Str.Literal("BINA"))) type = "BINA";
        else if (Str.EqInsensitive(format, Str.Literal("TEXT"))) type = "TEXT";
        else BlorbFatal("Invalid data file format: not BINA or TEXT");

        if (n < 1) BlorbFatal("Data resource number is less than 1");
        dataResource ??= [];
        if (ResourceSeen(dataResource, n)) BlorbFatal("Duplicate Data resource number");

        AddChunkToBlorb(type, n, fn, "Data", null, 0);
        noDataFilesIncluded++;
    }

    private void DataChunkText(TextStream? name, Filename F, TextStream? format)
    {
        if (Str.Len(name) == 0)
            f.Print("! Null data file ID, using %d\n", dataFileResourceNum);
        else
            f.Print("Constant DATA_%S = %d;\n", name, dataFileResourceNum);
        dataFileResourceNum++;
        DataChunk(dataFileResourceNum, F, format);
    }

    // The RDes chunk

    private void AddRdesRecord(int usage, int n, byte[] alt)
    {
        var rr = new RdesRecord { Usage = usage, ResourceId = n, Description = alt };
        rdesRecords.Add(rr);
        sizeOfRdesChunk += 12 + alt.Length;
    }

    private void RdesChunk()
    {
        if (sizeOfRdesChunk > 0)
        {
            var rdesData = new byte[sizeOfRdesChunk + 9];
            var pos = 4;
            SFourWord(rdesData, 0, rdesRecords.Count);
            foreach (var rr in rdesRecords)
            {
                if (rr.Usage == 1) Encoding.ASCII.GetBytes("Pict").CopyTo(rdesData, pos);
                else if (rr.Usage == 2) Encoding.ASCII.GetBytes("Snd ").CopyTo(rdesData, pos);
                else SFourWord(rdesData, pos, 0);
                SFourWord(rdesData, pos + 4, rr.ResourceId);
                SFourWord(rdesData, pos + 8, rr.Description.Length);
                rr.Description.CopyTo(rdesData, pos + 12);
                pos += 12 + rr.Description.Length;
            }
            if (pos != sizeOfRdesChunk + 4) BlorbFatal("misconstructed rdes");
            AddChunkToBlorb("RDes", 0, null, null, rdesData, pos);
        }
    }

    /// <summary>The alt-text of a resource, or null (upstream's <c>Writer::alt_text_for</c>).</summary>
    private byte[]? AltTextFor(int n)
    {
        foreach (var rr in rdesRecords)
            if (rr.ResourceId == n)
                return rr.Description;
        return null;
    }

    private void ExecutableChunk(Filename fn)
    {
        var type = "ZCOD";
        var form = Filenames.GuessFormat(fn);
        if (form == FileFormat.Glulx) type = "GLUL";
        else if (form == FileFormat.Zcode) type = "ZCOD";
        else BlorbError1F("story file has unknown file extension "
            + "(expected e.g. '.z5' for Z-code, '.ulx' for Glulx)", fn);

        AddChunkToBlorb(type, 0, fn, "Exec", null, 0);
    }

    private void MetadataChunk(Filename fn) => AddChunkToBlorb("IFmd", 0, fn, null, null, 0);

    // Main construction

    private void WriteBlorbFile(Filename? output)
    {
        RdesChunk();
        if (chunks.Count == 0) return;

        var IFF = BinaryFiles.OpenForWriting(f, output!);
        try
        {
            // Calculate the sizes of the whole file and the index chunk
            const int FormHeaderSize = 12;
            const int RIdxHeaderSize = 12;
            const int IndexEntrySize = 12;
            var RIdxSize = RIdxHeaderSize + IndexEntrySize * noIndexedChunks;
            var firstByteAfterIndex = FormHeaderSize + RIdxSize;
            blorbFileSize = firstByteAfterIndex + totalSizeOfBlorbChunks;

            // Write the initial FORM chunk of the IFF file, and then the index
            WriteAscii(IFF, "FORM");
            FourWord(IFF, blorbFileSize - 8);
            WriteAscii(IFF, "IFRS");

            WriteAscii(IFF, "RIdx");
            FourWord(IFF, RIdxSize - 8);
            FourWord(IFF, noIndexedChunks);

            foreach (var chunk in chunks)
                if (chunk.IndexEntry is not null)
                {
                    WriteAscii(IFF, chunk.IndexEntry);
                    FourWord(IFF, chunk.ResourceId);
                    FourWord(IFF, firstByteAfterIndex + chunk.ByteOffset);
                }

            if (verboseMode)
            {
                f.Print("! Chunk table:\n");
                foreach (var chunk in chunks)
                    f.Print("! Chunk %s %06x %s %d <%f>\n",
                        chunk.ChunkType, chunk.Size,
                        chunk.IndexEntry ?? "unindexed",
                        chunk.ResourceId,
                        chunk.ChunkFile);
                f.Print("! End of chunk table\n");
            }

            foreach (var chunk in chunks) WriteTheChunk(IFF, chunk);
        }
        finally
        {
            BinaryFiles.Close(IFF);
        }
    }

    private void WriteTheChunk(BinaryFile IFF, ChunkMetadata chunk)
    {
        int bytesToCopy;
        var type = chunk.ChunkType;
        if (!ChunkTypeIsAlreadyAnIff(type))
        {
            WriteAscii(IFF, type);
            FourWord(IFF, chunk.Size - 8);
            bytesToCopy = chunk.Size - 8;
        }
        else
        {
            bytesToCopy = chunk.Size;
        }

        if (chunk.LengthOfDataInMemory >= 0)
        {
            if (chunk.DataInMemory is not null)
                for (var i = 0; i < bytesToCopy; i++)
                    OneByte(IFF, chunk.DataInMemory[i]);
        }
        else
        {
            var CHUNKSUB = BinaryFiles.OpenForReading(f, chunk.ChunkFile!);
            try
            {
                for (var i = 0; i < bytesToCopy; i++)
                {
                    var j = CHUNKSUB.Getc();
                    if (j == -1) BlorbFatalFs("chunk ran out incomplete", chunk.ChunkFile);
                    OneByte(IFF, j);
                }
            }
            finally
            {
                BinaryFiles.Close(CHUNKSUB);
            }
        }

        if (bytesToCopy % 2 == 1) OneByte(IFF, 0);
    }
}
