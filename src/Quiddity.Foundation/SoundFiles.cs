// Ported from inweb, foundation module: Chapter 6/Sound Durations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// Reading the durations and other details of AIFF, Ogg Vorbis and MIDI sound files
/// (upstream's <c>SoundFiles::</c>). Durations are in centiseconds.
/// </summary>
public static class SoundFiles
{
    // ------------------------------------------------------------------------
    // AIFF

    public static bool GetAiffDuration(BinaryFile file, out uint duration, out uint bitsPerSecond, out uint channels, out uint sampleRate)
    {
        duration = bitsPerSecond = channels = sampleRate = 0;
        if (!BinaryFiles.ReadInt32(file, out uint sig)) return false;
        if (sig != 0x464F524D) return false; // "FORM"

        if (!BinaryFiles.ReadInt32(file, out _)) return false; // the length of the FORM chunk

        if (!BinaryFiles.ReadInt32(file, out sig)) return false;
        if (sig != 0x41494646) return false; // "AIFF"

        // Find the common chunk, skipping any others
        while (true)
        {
            if (!BinaryFiles.ReadInt32(file, out uint chunkId)) return false;
            if (!BinaryFiles.ReadInt32(file, out uint chunkLength)) return false;

            if (chunkId == 0x434F4D4D) // "COMM"
            {
                if (chunkLength < 18) return false;

                if (!BinaryFiles.ReadInt16(file, out channels)) return false;
                if (!BinaryFiles.ReadInt32(file, out uint numSampleFrames)) return false;
                if (!BinaryFiles.ReadInt16(file, out uint sampleSize)) return false;
                if (!BinaryFiles.ReadFloat80(file, out sampleRate)) return false;

                if (sampleRate == 0) return false;

                duration = (uint)((ulong)numSampleFrames * 100 / sampleRate);
                bitsPerSecond = sampleRate * channels * sampleSize;
                break;
            }
            if (!file.Seek(chunkLength, SeekOrigin.Current)) return false;
        }

        return true;
    }

    // ------------------------------------------------------------------------
    // Ogg Vorbis

    /// <summary>
    /// Reads the Vorbis identification header for the channels, sample rate and nominal
    /// bit rate, then finds the last Ogg page in the final 4K of the file: its granule
    /// position is the number of samples.
    /// </summary>
    public static bool GetOggVorbisDuration(BinaryFile file, out uint duration, out uint bitsPerSecond, out uint channels, out uint sampleRate)
    {
        duration = bitsPerSecond = channels = sampleRate = 0;

        if (!BinaryFiles.ReadInt32(file, out uint sig)) return false;
        if (sig != 0x4F676753) return false; // "OggS"

        if (!BinaryFiles.ReadInt8(file, out uint version)) return false;
        if (version != 0) return false;

        // Skip the header type, granule position, serial number, page sequence and checksum
        if (!file.Seek(21, SeekOrigin.Current)) return false;

        if (!BinaryFiles.ReadInt8(file, out uint numSegments)) return false;

        // Skip the segment table
        if (!file.Seek(numSegments, SeekOrigin.Current)) return false;

        if (!BinaryFiles.ReadInt8(file, out uint packetType)) return false;
        if (packetType != 1) return false; // an identification header

        if (!BinaryFiles.ReadInt32(file, out uint vorbisSig1)) return false;
        if (vorbisSig1 != 0x766F7262) return false; // "vorb"

        if (!BinaryFiles.ReadInt16(file, out uint vorbisSig2)) return false;
        if (vorbisSig2 != 0x6973) return false; // "is"

        if (!BinaryFiles.ReadInt32(file, out version)) return false;
        if (version != 0) return false;

        if (!BinaryFiles.ReadInt8(file, out channels)) return false;

        if (!BinaryFiles.ReadInt32(file, out sampleRate)) return false;
        BinaryFiles.SwapBytes32(ref sampleRate); // little-endian

        // Skip the maximum bit rate
        if (!file.Seek(4, SeekOrigin.Current)) return false;

        if (!BinaryFiles.ReadInt32(file, out bitsPerSecond)) return false;
        BinaryFiles.SwapBytes32(ref bitsPerSecond); // the nominal bit rate, little-endian

        // Upstream tests the pointer pBitsPerSecond against 0 here, which is never true,
        // so a zero bit rate is accepted.

        if (!file.Seek(0, SeekOrigin.End)) return false;
        uint fileLength = (uint)file.Tell();
        uint seekPos = fileLength < 4096 ? 0 : fileLength - 4096;

        // As upstream, the buffer is not cleared between reads, and the signature test
        // looks up to three bytes beyond what was read. (Past the end of upstream's
        // 256-byte buffer, the C behavior is undefined; here those bytes are zero.)
        var buffer = new byte[256 + 3];
        uint lastSig = 0xFFFFFFFF;
        while (seekPos < fileLength)
        {
            if (!file.Seek(seekPos, SeekOrigin.Begin)) return false;
            uint bytesToRead = fileLength - seekPos;
            if (bytesToRead > 256) bytesToRead = 256;
            if (file.Read(buffer.AsSpan(0, (int)bytesToRead)) != bytesToRead) return false;

            for (uint index = 0; index < bytesToRead; index++)
            {
                if (buffer[index] == 0x4F && buffer[index + 1] == 0x67 && buffer[index + 2] == 0x67 && buffer[index + 3] == 0x53)
                    lastSig = seekPos + index;
            }

            // Overlap the reads, in case a signature straddles two of them
            seekPos += 256 - 4;
        }

        if (lastSig == 0xFFFFFFFF) return false;

        if (!file.Seek(lastSig, SeekOrigin.Begin)) return false;
        if (!BinaryFiles.ReadInt32(file, out sig)) return false;
        if (sig != 0x4F676753) return false; // "OggS"

        if (!BinaryFiles.ReadInt8(file, out version)) return false;
        if (version != 0) return false;

        // Skip the header type
        if (!file.Seek(1, SeekOrigin.Current)) return false;

        if (!BinaryFiles.ReadInt64(file, out ulong granulePosition)) return false;
        BinaryFiles.SwapBytes64(ref granulePosition); // little-endian

        duration = (uint)(granulePosition * 100 / sampleRate);

        return true;
    }

    // ------------------------------------------------------------------------
    // MIDI

    /// <summary>
    /// Reads the type and number of tracks of a MIDI file (possibly wrapped in a RIFF
    /// header), then walks the tracks' opening meta-events, as upstream does, to check
    /// that the file is well formed.
    /// </summary>
    public static bool GetMidiInformation(BinaryFile file, out uint type, out uint numTracks)
    {
        type = numTracks = 0;

        if (!BinaryFiles.ReadInt32(file, out uint sig)) return false;

        if (sig == 0x52494646) // "RIFF"
        {
            // Skip the length and "RMID"
            if (!file.Seek(8, SeekOrigin.Current)) return false;
            if (!BinaryFiles.ReadInt32(file, out sig)) return false;
        }

        if (sig != 0x4D546864) return false; // "MThd"

        if (!BinaryFiles.ReadInt32(file, out uint length)) return false;
        if (length < 6) return false;

        if (!BinaryFiles.ReadInt16(file, out type)) return false;
        if (!BinaryFiles.ReadInt16(file, out numTracks)) return false;
        if (!BinaryFiles.ReadInt16(file, out _)) return false; // the pulses per quarter note, or SMPTE timing

        if (!file.Seek(length - 6, SeekOrigin.Current)) return false;

        do
        {
            if (!BinaryFiles.ReadInt32(file, out sig))
            {
                if (file.Eof) return true;
                return false;
            }
            if (!BinaryFiles.ReadInt32(file, out length)) return false;

            uint startOfChunkData = (uint)file.Tell();

            if (sig == 0x4D54726B) // "MTrk"
            {
                while (true)
                {
                    if (!BinaryFiles.ReadVariableLengthInteger(file, out uint clocks)) return false;

                    // Only the events at time zero are read
                    if (clocks > 0) break;

                    if (!BinaryFiles.ReadInt8(file, out uint status)) return false;

                    if (status == 0xF0 || status == 0xF7) // a system exclusive event
                    {
                        if (!BinaryFiles.ReadVariableLengthInteger(file, out uint sysexLength)) return false;
                        if (!file.Seek(sysexLength, SeekOrigin.Current)) return false;
                    }
                    else if (status == 0xFF) // a meta-event
                    {
                        if (!BinaryFiles.ReadInt8(file, out uint nonMidiEvent)) return false;
                        if (!BinaryFiles.ReadVariableLengthInteger(file, out uint nonMidiEventLength)) return false;

                        uint startOfNonMidiData = (uint)file.Tell();

                        switch (nonMidiEvent)
                        {
                            case 0x01: // text
                            case 0x02: // copyright
                            case 0x03: // track name
                            case 0x04: // instrument name
                                // Upstream reads the text into a 257-byte buffer, and fails if
                                // the file ends first; the text itself is not used.
                                if (!SkipBytes(file, nonMidiEventLength)) return false;
                                break;
                        }

                        if (!file.Seek(startOfNonMidiData + nonMidiEventLength, SeekOrigin.Begin)) return false;
                    }
                    else
                    {
                        // A MIDI event: stop reading this track
                        break;
                    }
                }
            }

            if (!file.Seek(startOfChunkData + length, SeekOrigin.Begin)) return false;

            if (file.Eof) return true;

            uint positionInFile = (uint)file.Tell();
            if (positionInFile < startOfChunkData + length) return true;
        } while (true);
    }

    /// <summary>Reads and discards <paramref name="count"/> bytes, failing if the file ends first.</summary>
    private static bool SkipBytes(BinaryFile file, uint count)
    {
        Span<byte> scratch = stackalloc byte[512];
        while (count > 0)
        {
            int n = (int)Math.Min(count, (uint)scratch.Length);
            if (file.Read(scratch[..n]) != n) return false;
            count -= (uint)n;
        }
        return true;
    }
}
