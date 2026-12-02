// Ported from inweb, foundation module: Chapter 6/Image Dimensions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>Reading the pixel dimensions of JPEG and PNG images (upstream's <c>ImageFiles::</c>).</summary>
public static class ImageFiles
{
    /// <summary>
    /// Scans the markers of a JPEG file for a start-of-frame segment, which gives the
    /// image's height and width.
    /// </summary>
    public static bool GetJpegDimensions(BinaryFile jpegFile, out uint width, out uint height)
    {
        width = 0;
        height = 0;
        if (!BinaryFiles.ReadInt16(jpegFile, out uint sig)) return false;
        if (sig != 0xFFD8) return false; // the start-of-image marker

        int marker;
        do
        {
            do
            {
                marker = jpegFile.Getc();
                if (marker == -1) return false;
            } while (marker != 0xff); // skip to the next marker

            do
            {
                marker = jpegFile.Getc();
            } while (marker == 0xff); // skip any padding

            if (!BinaryFiles.ReadInt16(jpegFile, out uint length)) return false;

            switch (marker)
            {
                // The start-of-frame markers, in all their variants
                case 0xc0:
                case 0xc1:
                case 0xc2:
                case 0xc3:
                case 0xc5:
                case 0xc6:
                case 0xc7:
                case 0xc9:
                case 0xca:
                case 0xcb:
                case 0xcd:
                case 0xce:
                case 0xcf:
                    if (jpegFile.Getc() == -1) return false; // the sample precision
                    if (!BinaryFiles.ReadInt16(jpegFile, out height)) return false;
                    if (!BinaryFiles.ReadInt16(jpegFile, out width)) return false;
                    return true;
                default:
                    // As C: the unsigned subtraction wraps, then widens to a 64-bit long.
                    if (!jpegFile.Seek(length - 2, SeekOrigin.Current)) return false;
                    break;
            }
        } while (marker != -1);

        return false;
    }

    /// <summary>Reads the width and height from the header chunk of a PNG file.</summary>
    public static bool GetPngDimensions(BinaryFile pngFile, out uint width, out uint height)
    {
        width = 0;
        height = 0;
        if (!BinaryFiles.ReadInt32(pngFile, out uint sig1)) return false;
        if (!BinaryFiles.ReadInt32(pngFile, out uint sig2)) return false;
        if (sig1 != 0x89504e47 || sig2 != 0x0d0a1a0a) return false;

        if (!BinaryFiles.ReadInt32(pngFile, out _)) return false; // the chunk length
        if (!BinaryFiles.ReadInt32(pngFile, out uint type)) return false;

        if (type != 0x49484452) return false; // "IHDR"

        if (!BinaryFiles.ReadInt32(pngFile, out width)) return false;
        if (!BinaryFiles.ReadInt32(pngFile, out height)) return false;
        return true;
    }
}
