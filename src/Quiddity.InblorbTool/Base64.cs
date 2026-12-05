// Ported from Inform 7, inblorb: Chapter 3/Base64.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>
/// Base64-encoding a story file (RFC 1113), for in-browser play by a Javascript
/// interpreter (upstream's <c>Base64::</c>).
/// </summary>
public sealed partial class InblorbTool
{
    private const string Rfc1113Table = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=";

    private void Base64Encode(Filename inFilename, Filename outFilename, TextStream? top, TextStream? tail)
    {
        var IN = BinaryFiles.OpenForReading(f, inFilename);
        var TO = Streams.OpenToFile(f, outFilename, TextEncoding.Utf8);
        if (TO is null)
        {
            BinaryFiles.Close(IN);
            BlorbFatalFs("can't open base-64 encoded story file for output", outFilename);
            return;
        }
        Base64EncodeInner(TO, IN, top, tail);
        BinaryFiles.Close(IN);
        Streams.Close(TO);
    }

    private void Base64EncodeInner(TextStream OUT, BinaryFile IN, TextStream? top, TextStream? tail)
    {
        if (top is not null) f.WriteTo(OUT, "%S", top);
        var triplet = new int[3];
        var quartet = new int[4];
        while (true)
        {
            // Read the triplet of binary bytes, storing 0 to 3 in the size read
            var tripletSize = 0;
            triplet[0] = IN.Getc();
            if (triplet[0] != -1)
            {
                tripletSize++;
                triplet[1] = IN.Getc();
                if (triplet[1] != -1)
                {
                    tripletSize++;
                    triplet[2] = IN.Getc();
                    if (triplet[2] != -1)
                        tripletSize++;
                }
            }
            for (var i = tripletSize; i < 3; i++) triplet[i] = 0;
            if (tripletSize == 0) break;

            // Convert triplet to a quartet
            for (var i = 0; i < 4; i++) quartet[i] = 0;
            quartet[0] += (triplet[0] & 0xFC) >> 2;
            quartet[1] += (triplet[0] & 0x03) << 4;
            quartet[1] += (triplet[1] & 0xF0) >> 4;
            quartet[2] += (triplet[1] & 0x0F) << 2;
            quartet[2] += (triplet[2] & 0xC0) >> 6;
            quartet[3] += (triplet[2] & 0x3F) << 0;
            switch (tripletSize)
            {
                case 1: quartet[2] = 64; quartet[3] = 64; break;
                case 2: quartet[3] = 64; break;
            }

            for (var i = 0; i < 4; i++) Streams.PutC(Rfc1113Table[quartet[i]], OUT);
            if (tripletSize < 3) break;
        }
        if (tail is not null) f.WriteTo(OUT, "%S", tail);
    }
}
