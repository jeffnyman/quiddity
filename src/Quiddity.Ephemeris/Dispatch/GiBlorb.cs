// Ported from CheapGlk 1.0.6: gi_blorb.c and gi_blorb.h.
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Dispatch;

/// <summary><c>giblorb_chunkdesc_t</c>: describes one chunk of the Blorb file.</summary>
internal sealed class GiblorbChunkdesc
{
    public uint Type;
    public uint Len;

    /// <summary>Start of chunk header.</summary>
    public uint Startpos;

    /// <summary>Start of data (either startpos or startpos+8).</summary>
    public uint Datpos;

    /// <summary>The chunk's data, if loaded.</summary>
    public Ptr<byte> Ptr;

    /// <summary>
    /// Entry in the auxpict array; -1 if none. This only applies to chunks that represent
    /// resources (currently, only images).
    /// </summary>
    public int Auxdatnum;
}

/// <summary><c>giblorb_resdesc_t</c>: describes one resource in the Blorb file.</summary>
internal sealed class GiblorbResdesc
{
    public uint Usage;
    public uint Resnum;
    public uint Chunknum;
}

/// <summary><c>giblorb_auxpict_t</c>: extra information about an image.</summary>
internal sealed class GiblorbAuxpict
{
    public int Loaded;
    public uint Width;
    public uint Height;
    public Ptr<byte> Alttext;
}

/// <summary>
/// <c>giblorb_map_t</c>: holds the complete description of an open Blorb file. This type is
/// opaque for normal interpreter use.
/// </summary>
public sealed class GiblorbMap
{
    /// <summary>Holds <c>giblorb_Inited_Magic</c> if the map structure is valid.</summary>
    internal uint Inited;
    internal GlkStream? File;

    internal int Numchunks;

    /// <summary>List of chunk descriptors.</summary>
    internal GiblorbChunkdesc[]? Chunks;

    internal int Numresources;

    /// <summary>List of resource descriptors.</summary>
    internal GiblorbResdesc[]? Resources;

    /// <summary>
    /// The descriptors in <see cref="Resources"/>, sorted by usage and resource number.
    /// </summary>
    internal GiblorbResdesc[]? Ressorted;

    internal GiblorbAuxpict[]? Auxpict;
}

/// <summary>
/// <c>giblorb_result_t</c>: the result of loading a chunk. In C, <c>data</c> is a union of
/// <c>ptr</c> (for <c>giblorb_method_Memory</c>) and <c>startpos</c> (for
/// <c>giblorb_method_FilePos</c>); here <see cref="Data"/> has both fields.
/// </summary>
public sealed class GiblorbResult
{
    /// <summary>The chunk number (for use in giblorb_unload_chunk(), etc.)</summary>
    public uint Chunknum;

    public GiblorbResultData Data;

    /// <summary>The length of the data.</summary>
    public uint Length;

    /// <summary>The type of the chunk.</summary>
    public uint Chunktype;
}

/// <summary>The <c>data</c> union of <c>giblorb_result_t</c>.</summary>
public struct GiblorbResultData
{
    /// <summary>A pointer to the data (if you used giblorb_method_Memory).</summary>
    public Ptr<byte> Ptr;

    /// <summary>The position in the file (if you used giblorb_method_FilePos).</summary>
    public uint Startpos;
}

/// <summary><c>giblorb_image_info_t</c>.</summary>
public sealed class GiblorbImageInfo
{
    public uint Chunktype;
    public uint Width;
    public uint Height;
    public Ptr<byte> Alttext;
}

/// <summary>
/// The Blorb layer for Glk (gi_blorb version 1.6.1): reads the resource map of a Blorb file
/// through a Glk stream. The functions that read the file take the Glk library as their
/// first argument.
/// </summary>
#pragma warning disable CA1707 // C names, kept for traceability
public static class GiBlorb
{
    // Error codes (giblorb_err_t is a glui32).
    public const uint giblorb_err_None = 0;
    public const uint giblorb_err_CompileTime = 1;
    public const uint giblorb_err_Alloc = 2;
    public const uint giblorb_err_Read = 3;
    public const uint giblorb_err_NotAMap = 4;
    public const uint giblorb_err_Format = 5;
    public const uint giblorb_err_NotFound = 6;

    // Methods for loading a chunk.
    public const uint giblorb_method_DontLoad = 0;
    public const uint giblorb_method_Memory = 1;
    public const uint giblorb_method_FilePos = 2;

    /// <summary><c>giblorb_make_id</c>.</summary>
    public static uint giblorb_make_id(char c1, char c2, char c3, char c4) =>
        ((uint)c1 << 24) | ((uint)c2 << 16) | ((uint)c3 << 8) | c4;

    /// <summary><c>giblorb_make_id</c>, under the name of a function.</summary>
    public static uint GiblorbMakeId(char c1, char c2, char c3, char c4) => giblorb_make_id(c1, c2, c3, c4);

    // Four-byte constants.
    public const uint giblorb_ID_Exec = ('E' << 24) | ('x' << 16) | ('e' << 8) | 'c';
    public const uint giblorb_ID_Snd = ('S' << 24) | ('n' << 16) | ('d' << 8) | ' ';
    public const uint giblorb_ID_Pict = ('P' << 24) | ('i' << 16) | ('c' << 8) | 't';
    public const uint giblorb_ID_Data = ('D' << 24) | ('a' << 16) | ('t' << 8) | 'a';
    public const uint giblorb_ID_Copyright = ('(' << 24) | ('c' << 16) | (')' << 8) | ' ';
    public const uint giblorb_ID_AUTH = ('A' << 24) | ('U' << 16) | ('T' << 8) | 'H';
    public const uint giblorb_ID_ANNO = ('A' << 24) | ('N' << 16) | ('N' << 8) | 'O';
    public const uint giblorb_ID_TEXT = ('T' << 24) | ('E' << 16) | ('X' << 8) | 'T';
    public const uint giblorb_ID_BINA = ('B' << 24) | ('I' << 16) | ('N' << 8) | 'A';
    public const uint giblorb_ID_JPEG = ('J' << 24) | ('P' << 16) | ('E' << 8) | 'G';
    public const uint giblorb_ID_PNG = ('P' << 24) | ('N' << 16) | ('G' << 8) | ' ';

    // More four-byte constants (gi_blorb.c).
    internal const uint giblorb_ID_FORM = ('F' << 24) | ('O' << 16) | ('R' << 8) | 'M';
    internal const uint giblorb_ID_IFRS = ('I' << 24) | ('F' << 16) | ('R' << 8) | 'S';
    internal const uint giblorb_ID_RIdx = ('R' << 24) | ('I' << 16) | ('d' << 8) | 'x';

    internal const uint giblorb_Inited_Magic = 0xB7012BED;

    /// <summary>The magic macro of endian conversion: <c>giblorb_native4</c>.</summary>
    private static uint GiblorbNative4(Ptr<byte> v) =>
        (((uint)v[3]) & 0x000000ff)
        | (((uint)v[2] << 8) & 0x0000ff00)
        | (((uint)v[1] << 16) & 0x00ff0000)
        | (((uint)v[0] << 24) & 0xff000000);

    // The C keeps a static lib_inited flag and calls giblorb_initialize() once, which does
    // nothing and always succeeds; with no static state allowed, the port drops both.

    /// <summary><c>giblorb_create_map</c>.</summary>
    public static uint GiblorbCreateMap(Glk.Glk glk, GlkStream? file, out GiblorbMap? newmap)
    {
        uint err;
        GiblorbMap map;
        uint readlen;
        uint nextpos, totallength;
        GiblorbChunkdesc[] chunks;
        int chunksSize, numchunks;
        Ptr<byte> buffer = Ptr<byte>.Alloc(16);

        newmap = null;

        // First, chew through the file and index the chunks.

        glk.StreamSetPosition(file, 0, GlkConst.seekmode_Start);

        readlen = glk.GetBufferStream(file, buffer, 12);
        if (readlen != 12)
            return giblorb_err_Read;

        if (GiblorbNative4(buffer + 0) != giblorb_ID_FORM)
            return giblorb_err_Format;
        if (GiblorbNative4(buffer + 8) != giblorb_ID_IFRS)
            return giblorb_err_Format;

        totallength = unchecked(GiblorbNative4(buffer + 4) + 8);
        nextpos = 12;

        chunksSize = 8;
        numchunks = 0;
        chunks = new GiblorbChunkdesc[chunksSize];

        while (nextpos < totallength)
        {
            uint type, len;
            int chunum;
            GiblorbChunkdesc chu;

            glk.StreamSetPosition(file, (int)nextpos, GlkConst.seekmode_Start);

            readlen = glk.GetBufferStream(file, buffer, 8);
            if (readlen != 8)
                return giblorb_err_Read;

            type = GiblorbNative4(buffer + 0);
            len = GiblorbNative4(buffer + 4);

            if (numchunks >= chunksSize)
            {
                chunksSize *= 2;
                Array.Resize(ref chunks, chunksSize);
            }

            chunum = numchunks;
            chu = chunks[chunum] = new GiblorbChunkdesc();
            numchunks++;

            chu.Type = type;
            chu.Startpos = nextpos;
            if (type == giblorb_ID_FORM)
            {
                chu.Datpos = nextpos;
                chu.Len = unchecked(len + 8);
            }
            else
            {
                chu.Datpos = unchecked(nextpos + 8);
                chu.Len = len;
            }
            chu.Ptr = Ptr<byte>.Null;
            chu.Auxdatnum = -1;

            nextpos = unchecked(nextpos + len + 8);
            if ((nextpos & 1) != 0)
                nextpos++;

            if (nextpos > totallength)
                return giblorb_err_Format;
        }

        // The basic IFF structure seems to be ok, and we have a list of chunks. Now we
        // allocate the map structure itself.

        map = new GiblorbMap
        {
            Inited = giblorb_Inited_Magic,
            File = file,
            Chunks = chunks,
            Numchunks = numchunks,
            Resources = null,
            Ressorted = null,
            Numresources = 0,
            Auxpict = null,
        };

        // Now we do everything else involved in loading the Blorb file, such as building
        // resource lists.

        err = GiblorbInitializeMap(glk, map);
        if (err != 0)
        {
            GiblorbDestroyMap(map);
            return err;
        }

        newmap = map;
        return giblorb_err_None;
    }

    /// <summary>
    /// <c>giblorb_initialize_map</c>. It is important that the map structure be kept valid
    /// during this function. If this returns an error, giblorb_destroy_map() will be called.
    /// </summary>
    private static uint GiblorbInitializeMap(Glk.Glk glk, GiblorbMap map)
    {
        int ix, jx;
        GiblorbResult chunkres = new();
        uint err;
        Ptr<byte> ptr;
        uint len;
        uint numres;
        bool gotindex = false;
        int pictcount = 0;

        for (ix = 0; ix < map.Numchunks; ix++)
        {
            GiblorbChunkdesc chu = map.Chunks![ix];

            switch (chu.Type)
            {
                case giblorb_ID_RIdx:
                    // Resource index chunk: build the resource list and sort it.

                    if (gotindex)
                        return giblorb_err_Format; // duplicate index chunk
                    err = GiblorbLoadChunkByNumber(glk, map, giblorb_method_Memory, chunkres, (uint)ix);
                    if (err != 0)
                        return err;

                    ptr = chunkres.Data.Ptr;
                    len = chunkres.Length;
                    numres = GiblorbNative4(ptr + 0);

                    if ((numres & 0xF0000000) != 0)
                        return giblorb_err_Format; // that can't be right

                    if (numres != 0)
                    {
                        int ix2;
                        GiblorbResdesc[] resources;
                        GiblorbResdesc[] ressorted;

                        if (len != numres * 12 + 4)
                            return giblorb_err_Format; // bad length field

                        resources = new GiblorbResdesc[numres];
                        ressorted = new GiblorbResdesc[numres];

                        ix2 = 0;
                        for (jx = 0; jx < numres; jx++)
                        {
                            GiblorbResdesc res = resources[jx] = new GiblorbResdesc();
                            uint respos;

                            res.Usage = GiblorbNative4(ptr + (jx * 12 + 4));
                            res.Resnum = GiblorbNative4(ptr + (jx * 12 + 8));
                            respos = GiblorbNative4(ptr + (jx * 12 + 12));

                            while (ix2 < map.Numchunks
                                && map.Chunks[ix2].Startpos < respos)
                                ix2++;

                            if (ix2 >= map.Numchunks
                                || map.Chunks[ix2].Startpos != respos)
                            {
                                // start pos does not match a real chunk
                                return giblorb_err_Format;
                            }

                            res.Chunknum = (uint)ix2;

                            ressorted[jx] = res;
                        }

                        // Sort a resource list (actually a list of pointers to structures in
                        // map->resources.) This makes it easy to find resources by usage and
                        // resource number.
                        GiblorbQsort(ressorted, 0, (int)numres);

                        map.Numresources = (int)numres;
                        map.Resources = resources;
                        map.Ressorted = ressorted;
                    }

                    GiblorbUnloadChunk(map, (uint)ix);
                    gotindex = true;
                    break;

                case giblorb_ID_JPEG:
                case giblorb_ID_PNG:
                    chu.Auxdatnum = pictcount;
                    pictcount++;
                    break;
            }
        }

        if (pictcount != 0)
        {
            map.Auxpict = new GiblorbAuxpict[pictcount];
            for (ix = 0; ix < pictcount; ix++)
            {
                map.Auxpict[ix] = new GiblorbAuxpict
                {
                    Loaded = 0,
                    Width = 0,
                    Height = 0,
                    Alttext = Ptr<byte>.Null,
                };
            }
        }

        return giblorb_err_None;
    }

    /// <summary><c>giblorb_destroy_map</c>.</summary>
    public static uint GiblorbDestroyMap(GiblorbMap? map)
    {
        int ix;

        if (map is null || map.Chunks is null || map.Inited != giblorb_Inited_Magic)
            return giblorb_err_NotAMap;

        map.Auxpict = null;

        for (ix = 0; ix < map.Numchunks; ix++)
            map.Chunks[ix].Ptr = Ptr<byte>.Null;

        map.Chunks = null;
        map.Numchunks = 0;
        map.Resources = null;
        map.Ressorted = null;
        map.Numresources = 0;
        map.File = null;
        map.Inited = 0;

        return giblorb_err_None;
    }

    // Chunk-handling functions.

    /// <summary><c>giblorb_load_chunk_by_type</c>.</summary>
    public static uint GiblorbLoadChunkByType(Glk.Glk glk, GiblorbMap map, uint method, GiblorbResult res, uint type, uint count)
    {
        int ix;

        for (ix = 0; ix < map.Numchunks; ix++)
        {
            if (map.Chunks![ix].Type == type)
            {
                if (count == 0)
                    break;
                count--;
            }
        }

        if (ix >= map.Numchunks)
            return giblorb_err_NotFound;

        return GiblorbLoadChunkByNumber(glk, map, method, res, (uint)ix);
    }

    /// <summary><c>giblorb_load_chunk_by_number</c>.</summary>
    public static uint GiblorbLoadChunkByNumber(Glk.Glk glk, GiblorbMap map, uint method, GiblorbResult res, uint chunknum)
    {
        GiblorbChunkdesc chu;

        if (chunknum >= map.Numchunks)
            return giblorb_err_NotFound;

        chu = map.Chunks![chunknum];

        switch (method)
        {
            case giblorb_method_DontLoad:
                // do nothing
                break;

            case giblorb_method_FilePos:
                res.Data.Startpos = chu.Datpos;
                break;

            case giblorb_method_Memory:
                if (chu.Ptr.IsNull)
                {
                    uint readlen;
                    Ptr<byte> dat = Ptr<byte>.Alloc((int)chu.Len);

                    glk.StreamSetPosition(map.File, (int)chu.Datpos, GlkConst.seekmode_Start);

                    readlen = glk.GetBufferStream(map.File, dat, chu.Len);
                    if (readlen != chu.Len)
                        return giblorb_err_Read;

                    chu.Ptr = dat;
                }
                res.Data.Ptr = chu.Ptr;
                break;
        }

        res.Chunknum = chunknum;
        res.Length = chu.Len;
        res.Chunktype = chu.Type;

        return giblorb_err_None;
    }

    /// <summary><c>giblorb_load_resource</c>.</summary>
    public static uint GiblorbLoadResource(Glk.Glk glk, GiblorbMap map, uint method, GiblorbResult res, uint usage, uint resnum)
    {
        GiblorbResdesc sample = new() { Usage = usage, Resnum = resnum };
        GiblorbResdesc? found;

        found = GiblorbBsearch(sample, map.Ressorted, map.Numresources);

        if (found is null)
            return giblorb_err_NotFound;

        return GiblorbLoadChunkByNumber(glk, map, method, res, found.Chunknum);
    }

    /// <summary><c>giblorb_unload_chunk</c>.</summary>
    public static uint GiblorbUnloadChunk(GiblorbMap map, uint chunknum)
    {
        GiblorbChunkdesc chu;

        if (chunknum >= map.Numchunks)
            return giblorb_err_NotFound;

        chu = map.Chunks![chunknum];

        if (!chu.Ptr.IsNull)
            chu.Ptr = Ptr<byte>.Null;

        return giblorb_err_None;
    }

    /// <summary><c>giblorb_count_resources</c>: null pointers are not written.</summary>
    public static uint GiblorbCountResources(GiblorbMap map, uint usage, Ptr<uint> num, Ptr<uint> min, Ptr<uint> max)
    {
        int ix;
        int count;
        uint val;
        uint minval, maxval;

        count = 0;
        minval = 0;
        maxval = 0;

        for (ix = 0; ix < map.Numresources; ix++)
        {
            if (map.Resources![ix].Usage == usage)
            {
                val = map.Resources[ix].Resnum;
                if (count == 0)
                {
                    count++;
                    minval = val;
                    maxval = val;
                }
                else
                {
                    count++;
                    if (val < minval)
                        minval = val;
                    if (val > maxval)
                        maxval = val;
                }
            }
        }

        if (!num.IsNull)
            num.Value = (uint)count;
        if (!min.IsNull)
            min.Value = minval;
        if (!max.IsNull)
            max.Value = maxval;

        return giblorb_err_None;
    }

    /// <summary><c>giblorb_load_image_info</c>.</summary>
    public static uint GiblorbLoadImageInfo(Glk.Glk glk, GiblorbMap map, uint resnum, GiblorbImageInfo res)
    {
        GiblorbResdesc sample = new() { Usage = giblorb_ID_Pict, Resnum = resnum };
        GiblorbResdesc? found;
        uint chunknum;
        GiblorbChunkdesc chu;
        GiblorbAuxpict auxpict;

        found = GiblorbBsearch(sample, map.Ressorted, map.Numresources);

        if (found is null)
            return giblorb_err_NotFound;

        chunknum = found.Chunknum;
        if (chunknum >= map.Numchunks)
            return giblorb_err_NotFound;

        chu = map.Chunks![chunknum];
        if (chu.Auxdatnum < 0)
            return giblorb_err_NotFound;

        auxpict = map.Auxpict![chu.Auxdatnum];
        if (auxpict.Loaded == 0)
        {
            GiblorbResult chunkres = new();
            uint err = GiblorbLoadChunkByNumber(glk, map, giblorb_method_Memory, chunkres, chunknum);
            if (err != 0)
                return err;

            if (chu.Type == giblorb_ID_JPEG)
                err = GiblorbImageGetSizeJpeg(chunkres.Data.Ptr, chunkres.Length, auxpict);
            else if (chu.Type == giblorb_ID_PNG)
                err = GiblorbImageGetSizePng(chunkres.Data.Ptr, chunkres.Length, auxpict);
            else
                err = giblorb_err_Format;

            GiblorbUnloadChunk(map, chunknum);

            if (err != 0)
                return err;

            auxpict.Loaded = 1;
        }

        res.Chunktype = chu.Type;
        res.Width = auxpict.Width;
        res.Height = auxpict.Height;
        res.Alttext = auxpict.Alttext;
        return giblorb_err_None;
    }

    private static uint GiblorbImageGetSizeJpeg(Ptr<byte> arr, uint length, GiblorbAuxpict auxpict)
    {
        int pos = 0;
        while ((uint)pos < length)
        {
            byte marker;
            int chunklen;
            if (arr[pos] != 0xFF)
            {
                // error: find_dimensions_jpeg: marker is not 0xFF
                return giblorb_err_Format;
            }
            while (arr[pos] == 0xFF)
                pos += 1;
            marker = arr[pos];
            pos += 1;
            if (marker == 0x01 || (marker >= 0xD0 && marker <= 0xD9))
            {
                // marker type has no data
                continue;
            }
            chunklen = (arr[pos + 0] << 8) | arr[pos + 1];
            if (marker >= 0xC0 && marker <= 0xCF && marker != 0xC8)
            {
                if (chunklen < 7)
                {
                    // error: find_dimensions_jpeg: SOF block is too small
                    return giblorb_err_Format;
                }
                auxpict.Height = (uint)((arr[pos + 3] << 8) | arr[pos + 4]);
                auxpict.Width = (uint)((arr[pos + 5] << 8) | arr[pos + 6]);
                return giblorb_err_None;
            }
            pos += chunklen;
        }

        // error: find_dimensions_jpeg: no SOF marker found
        return giblorb_err_Format;
    }

    private static uint GiblorbImageGetSizePng(Ptr<byte> arr, uint length, GiblorbAuxpict auxpict)
    {
        int pos = 0;
        if (length < 8)
            return giblorb_err_Format;
        if (arr[0] != 0x89 || arr[1] != 'P' || arr[2] != 'N' || arr[3] != 'G')
        {
            // error: find_dimensions_png: PNG signature does not match
            return giblorb_err_Format;
        }
        pos += 8;
        while ((uint)pos < length)
        {
            uint chunklen = GiblorbNative4(arr + pos);
            uint chunktype;
            pos += 4;
            chunktype = GiblorbNative4(arr + pos);
            pos += 4;
            if (chunktype == (('I' << 24) | ('H' << 16) | ('D' << 8) | 'R'))
            {
                auxpict.Width = GiblorbNative4(arr + pos);
                pos += 4;
                auxpict.Height = GiblorbNative4(arr + pos);
                pos += 4;
                return giblorb_err_None;
            }
            // C: int pos += glui32 chunklen, converted back to int.
            pos = unchecked((int)((uint)pos + chunklen));
            pos += 4; // skip CRC
        }

        // error: find_dimensions_png: no PNG header block found
        return giblorb_err_Format;
    }

    // Sorting and searching.

    private static int Sortsplot(GiblorbResdesc v1, GiblorbResdesc v2)
    {
        if (v1.Usage < v2.Usage)
            return -1;
        if (v1.Usage > v2.Usage)
            return 1;
        if (v1.Resnum < v2.Resnum)
            return -1;
        if (v1.Resnum > v2.Resnum)
            return 1;
        return 0;
    }

    /// <summary>
    /// <c>giblorb_qsort</c>, sorting <paramref name="len"/> entries of
    /// <paramref name="list"/> from <paramref name="start"/> (C passes <c>list+start</c>).
    /// </summary>
    private static void GiblorbQsort(GiblorbResdesc[] list, int start, int len)
    {
        int ix, jx, res;
        GiblorbResdesc tmpptr, pivot;

        if (len < 6)
        {
            // The list is short enough for a bubble-sort.
            for (jx = len - 1; jx > 0; jx--)
            {
                for (ix = 0; ix < jx; ix++)
                {
                    res = Sortsplot(list[start + ix], list[start + ix + 1]);
                    if (res > 0)
                    {
                        tmpptr = list[start + ix];
                        list[start + ix] = list[start + ix + 1];
                        list[start + ix + 1] = tmpptr;
                    }
                }
            }
        }
        else
        {
            // Split the list.
            pivot = list[start + len / 2];
            ix = 0;
            jx = len;
            while (true)
            {
                while (ix < jx - 1 && Sortsplot(list[start + ix], pivot) < 0)
                    ix++;
                while (ix < jx - 1 && Sortsplot(list[start + jx - 1], pivot) > 0)
                    jx--;
                if (ix >= jx - 1)
                    break;
                tmpptr = list[start + ix];
                list[start + ix] = list[start + jx - 1];
                list[start + jx - 1] = tmpptr;
            }
            ix++;
            // Sort the halves.
            GiblorbQsort(list, start + 0, ix);
            GiblorbQsort(list, start + ix, len - ix);
        }
    }

    private static GiblorbResdesc? GiblorbBsearch(GiblorbResdesc sample, GiblorbResdesc[]? list, int len)
    {
        int top, bot, val, res;

        bot = 0;
        top = len;

        while (bot < top)
        {
            val = (top + bot) / 2;
            res = Sortsplot(list![val], sample);
            if (res == 0)
                return list[val];
            if (res < 0)
                bot = val + 1;
            else
                top = val;
        }

        return null;
    }
}
#pragma warning restore CA1707
