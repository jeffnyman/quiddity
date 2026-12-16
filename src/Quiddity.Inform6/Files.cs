// Ported from Inform 6.45: files.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int total_files</c>: number of files so far, including #include and #origsource files.</summary>
    internal int TotalFiles;

    /// <summary>C: <c>int total_input_files</c>: number of source files so far (excludes #origsource).</summary>
    internal int TotalInputFiles;

    /// <summary>C: <c>int current_input_file</c>: most recently-opened source file.</summary>
    internal int CurrentInputFile;

    /// <summary>C: <c>static int current_origsource_file</c>: most recently-used #origsource.</summary>
    internal int CurrentOrigsourceFile;

    /// <summary>C: <c>int32 total_chars_read</c>: characters read in (from all source files).</summary>
    internal int TotalCharsRead;

    /// <summary>C: <c>static int checksum_low_byte</c>: for the Z-machine's "verify" checksum.</summary>
    internal int ChecksumLowByte;

    /// <summary>C: <c>static int checksum_high_byte</c>.</summary>
    internal int ChecksumHighByte;

    /// <summary>C: <c>static uint32 checksum_long</c>: for the Glulx checksum.</summary>
    internal uint ChecksumLong;

    /// <summary>C: <c>static int checksum_count</c>.</summary>
    internal int ChecksumCount;

    /// <summary>C: <c>FileId *InputFiles</c>: ids for all the source files, allocated to total_files.</summary>
    internal FileId[] InputFiles = null!;

    /// <summary>C: <c>static memory_list InputFiles_memlist</c>.</summary>
    internal MemoryList InputFilesMemlist = new();

    /// <summary>C: <c>#define INITIAL_DEBUG_INFORMATION_BACKPATCH_ALLOCATION 65536</c></summary>
    internal const int INITIAL_DEBUG_INFORMATION_BACKPATCH_ALLOCATION = 65536;

    /// <summary>C: <c>sizeof(value_and_backpatch_position)</c> in the reference build.</summary>
    private const int SizeofValueAndBackpatchPosition = 24;

    internal DebugBackpatchAccumulator ObjectBackpatchAccumulator = new();
    internal DebugBackpatchAccumulator PackedCodeBackpatchAccumulator = new();
    internal DebugBackpatchAccumulator CodeBackpatchAccumulator = new();
    internal DebugBackpatchAccumulator GlobalBackpatchAccumulator = new();
    internal DebugBackpatchAccumulator ArrayBackpatchAccumulator = new();
    internal DebugBackpatchAccumulator GrammarBackpatchAccumulator = new();

    // ---- Opening and closing source code files

    /// <summary>
    /// C's <c>realpath</c> on Linux, for a file that exists: the absolute path, with "."
    /// and ".." resolved, relative to <see cref="WorkingDirectory"/>. Symbolic links are not
    /// resolved. On Windows the result is written with "/" separators. Null if the file
    /// does not exist.
    /// </summary>
    private CStr Realpath(CStr name)
    {
        var path = name.ToString();
        var full = Path.GetFullPath(Path.IsPathRooted(path) ? path : Path.Combine(WorkingDirectory, path));
        if (!File.Exists(full) && !Directory.Exists(full)) return CStr.Null;
        return CStr.Copy(full.Replace('\\', '/'));
    }

    /// <summary>C: <c>load_sourcefile</c>: opens a new file of Inform source.</summary>
    internal void LoadSourcefile(CStr filename_given, int same_directory_flag)
    {
        var name = CStr.Alloc(PATHLEN);
        var x = 0;
        CFile? handle;

        EnsureMemoryListAvailable(InputFilesMemlist, TotalFiles + 1);

        do
        {
            x = TranslateInFilename(x, name, filename_given, same_directory_flag,
                (TotalFiles == 0) ? 1 : 0);
            handle = OpenSource(name); // Quiddity's own: Fopen(name, "rb"), or the text an editor has
        } while ((handle is null) && (x != 0));

        InputFiles[TotalFiles].Filename = MyMalloc(C.Strlen(name) + 1, "filename storage");
        C.Strcpy(InputFiles[TotalFiles].Filename, name);

        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<source index=\"%d\">", TotalFiles);
            DebugFilePrintf("<given-path>");
            DebugFilePrintWithEntities(filename_given);
            DebugFilePrintf("</given-path>");
            var absoluteName = Realpath(name);
            if (!absoluteName.IsNull)
            {
                DebugFilePrintf("<resolved-path>");
                DebugFilePrintWithEntities(absoluteName);
                DebugFilePrintf("</resolved-path>");
            }
            DebugFilePrintf("<language>Inform 6</language>");
            DebugFilePrintf("</source>");
        }

        InputFiles[TotalFiles].Handle = handle!;
        if (InputFiles[TotalFiles].Handle is null)
            FatalerrorNamed("Couldn't open source file", name);

        InputFiles[TotalFiles].IsInput = TRUE;
        InputFiles[TotalFiles].InitialBuffering = TRUE;

        if (FilesTraceSetting > 0)
            Printf("Opening file \"%s\"\n", name);

        TotalFiles++;
        TotalInputFiles++;
        CurrentInputFile = TotalFiles;
    }

    /// <summary>C: <c>static close_sourcefile</c>: closes the file, keeping its InputFiles entry.</summary>
    internal void CloseSourcefile(int file_number)
    {
        if (InputFiles[file_number - 1].Handle is null) return;

        if (InputFiles[file_number - 1].Handle.Error)
            FatalerrorNamed("I/O failure: couldn't read from source file",
                InputFiles[file_number - 1].Filename);

        InputFiles[file_number - 1].Handle.Close();

        InputFiles[file_number - 1].Handle = null!;

        if (FilesTraceSetting > 0)
        {
            CStr str = InputFiles[file_number - 1].InitialBuffering != 0 ? " (in initial buffering)" : "";
            Printf("Closing file \"%s\"%s\n", InputFiles[file_number - 1].Filename, str);
        }
    }

    /// <summary>C: <c>close_all_source</c>.</summary>
    internal void CloseAllSource()
    {
        for (var i = 0; i < TotalFiles; i++) CloseSourcefile(i + 1);
    }

    /// <summary>
    /// C: <c>register_orig_sourcefile</c>: registers an #origsource filename in the InputFiles
    /// table, without opening it.
    /// </summary>
    internal int RegisterOrigSourcefile(CStr filename)
    {
        int ix;
        CStr name;

        if (CurrentOrigsourceFile > 0 && CurrentOrigsourceFile <= TotalFiles)
        {
            if (C.Strcmp(filename, InputFiles[CurrentOrigsourceFile - 1].Filename) == 0)
                return CurrentOrigsourceFile;
        }

        for (ix = 0; ix < TotalFiles; ix++)
        {
            if (InputFiles[ix].IsInput != 0)
                continue;
            if (C.Strcmp(filename, InputFiles[ix].Filename) == 0)
            {
                CurrentOrigsourceFile = ix + 1;
                return CurrentOrigsourceFile;
            }
        }

        name = filename; /* no translation */

        EnsureMemoryListAvailable(InputFilesMemlist, TotalFiles + 1);

        InputFiles[TotalFiles].Filename = MyMalloc(C.Strlen(name) + 1, "filename storage");
        C.Strcpy(InputFiles[TotalFiles].Filename, name);

        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<source index=\"%d\">", TotalFiles);
            DebugFilePrintf("<given-path>");
            DebugFilePrintWithEntities(filename);
            DebugFilePrintf("</given-path>");
            DebugFilePrintf("<language>Inform 7</language>");
            DebugFilePrintf("</source>");
        }

        InputFiles[TotalFiles].Handle = null!;
        InputFiles[TotalFiles].IsInput = FALSE;
        InputFiles[TotalFiles].InitialBuffering = FALSE;

        TotalFiles++;
        CurrentOrigsourceFile = TotalFiles;
        return CurrentOrigsourceFile;
    }

    // ---- Feeding source code up into the lexical analyser's buffer

    /// <summary>C: <c>file_load_chars</c>.</summary>
    internal int FileLoadChars(int file_number, CStr buffer, int length)
    {
        int readIn;
        CFile handle;

        if (file_number - 1 > TotalFiles)
        {
            buffer[0] = 0; return 1;
        }

        handle = InputFiles[file_number - 1].Handle;
        if (handle is null)
        {
            buffer[0] = 0; return 1;
        }

        readIn = handle.Read(buffer.Bytes.AsSpan(buffer.Offset, length));
        TotalCharsRead += readIn;

        if (readIn == length) return length;

        CloseSourcefile(file_number);

        if (file_number == 1)
        {
            buffer[readIn] = 0;
            buffer[readIn + 1] = 0;
            buffer[readIn + 2] = 0;
            buffer[readIn + 3] = 0;
        }
        else
        {
            buffer[readIn] = (byte)'\n';
            buffer[readIn + 1] = (byte)' ';
            buffer[readIn + 2] = (byte)' ';
            buffer[readIn + 3] = (byte)' ';
        }

        return -(readIn + 4);
    }

    // ---- Final assembly and output of the story file

    /// <summary>C: <c>FILE *sf_handle</c>.</summary>
    internal CFile SfHandle = null!;

    /// <summary>C: <c>static sf_put</c>: writes a byte of the story file, keeping the checksum.</summary>
    internal void SfPut(int c)
    {
        if (GlulxMode == 0)
        {
            /*  The checksum is the unsigned sum mod 65536 of the bytes in the
                story file from 0x0040 (first byte after header) to the end.     */
            ChecksumLowByte += c;
            if (ChecksumLowByte >= 256)
            {
                ChecksumLowByte -= 256;
                if (++ChecksumHighByte == 256) ChecksumHighByte = 0;
            }
        }
        else
        {
            /*  The checksum is the unsigned 32-bit sum of the entire story file,
                considered as a list of 32-bit words, with the checksum field
                being zero. */
            switch (ChecksumCount)
            {
                case 0:
                    ChecksumLong += ((uint)(c & 0xFF)) << 24;
                    break;
                case 1:
                    ChecksumLong += ((uint)(c & 0xFF)) << 16;
                    break;
                case 2:
                    ChecksumLong += ((uint)(c & 0xFF)) << 8;
                    break;
                case 3:
                    ChecksumLong += (uint)(c & 0xFF);
                    break;
            }

            ChecksumCount = (ChecksumCount + 1) & 3;
        }

        SfHandle.Putc(c);
    }

    /// <summary>C: <c>static output_compression</c>: generates the Glulx compression table (recursively).</summary>
    internal void OutputCompression(int entnum, ref uint size, ref int count)
    {
        var ent = HuffEntities[entnum];
        int val;
        CStr cx;

        SfPut(ent.Type);
        size++;
        count++;

        switch (ent.Type)
        {
            case 0:
                val = WriteStringsAt + HuffEntities[ent.Branch[0]].Addr;
                SfPut((val >> 24) & 0xFF);
                SfPut((val >> 16) & 0xFF);
                SfPut((val >> 8) & 0xFF);
                SfPut(val & 0xFF);
                size += 4;
                val = WriteStringsAt + HuffEntities[ent.Branch[1]].Addr;
                SfPut((val >> 24) & 0xFF);
                SfPut((val >> 16) & 0xFF);
                SfPut((val >> 8) & 0xFF);
                SfPut(val & 0xFF);
                size += 4;
                OutputCompression(ent.Branch[0], ref size, ref count);
                OutputCompression(ent.Branch[1], ref size, ref count);
                break;
            case 1:
                /* no data */
                break;
            case 2:
                SfPut(ent.Ch);
                size += 1;
                break;
            case 3:
                cx = AbbreviationText(ent.Val);
                while (cx.Value != 0)
                {
                    if (cx.Value == '^')
                        SfPut(0x0A);
                    else if (cx.Value == '~')
                        SfPut('"');
                    else
                        SfPut((sbyte)cx.Value);
                    cx++;
                    size += 1;
                }
                SfPut('\0');
                size += 1;
                break;
            case 4:
                val = UnicodeUsageEntries[ent.Val].Ch;
                SfPut((val >> 24) & 0xFF);
                SfPut((val >> 16) & 0xFF);
                SfPut((val >> 8) & 0xFF);
                SfPut(val & 0xFF);
                size += 4;
                break;
            case 9:
                val = AbbreviationsOffset + 4 + ent.Val * 4;
                SfPut((val >> 24) & 0xFF);
                SfPut((val >> 16) & 0xFF);
                SfPut((val >> 8) & 0xFF);
                SfPut(val & 0xFF);
                size += 4;
                break;
        }
    }

    /// <summary>C: <c>static output_file_z</c>.</summary>
    internal void OutputFileZ()
    {
        var newName = CStr.Alloc(PATHLEN);
        int length, blanks = 0, i;
        uint j, offset;
        uint size, codeLength, sizeBeforeCode, nextConsCheck;
        int useFunction;

        /* At this point, construct_storyfile() has just been called. */

        /*  Enter the length information into the header.                        */
        length = WriteStringsAt + StaticStringsExtent;

        /*  Pad to a multiple of the scale factor (2, 4, or 8 bytes). */
        while ((length % LengthScaleFactor) != 0) { length++; blanks++; }
        length = length / LengthScaleFactor;
        ZmachinePagedMemory[26] = (byte)((length & 0xff00) / 0x100);
        ZmachinePagedMemory[27] = (byte)(length & 0xff);

        /*  Pad with zeros to the next multiple of 0.5K. */
        if (ZCODE_FILE_END_PADDING != 0)
        {
            while (((LengthScaleFactor * length) + blanks - 1) % 512 != 511) blanks++;
        }

        TranslateOutFilename(newName, CodeName);

        var sfHandle = Fopen(newName, "wb");
        if (sfHandle is null)
            FatalerrorNamed("Couldn't open output file", newName);
        SfHandle = sfHandle!;

        /*  (1)  Output the paged memory.                                        */
        for (i = 0; i < 64; i++)
            SfHandle.Putc(ZmachinePagedMemory[i]);
        size = 64;
        ChecksumLowByte = 0;
        ChecksumHighByte = 0;

        for (i = 64; i < WriteCodeAt; i++)
        {
            SfPut(ZmachinePagedMemory[i]); size++;
        }

        /*  (2)  Output the compiled code area.                                  */
        if (OMIT_UNUSED_ROUTINES == 0)
        {
            codeLength = (uint)ZmachinePc;
            useFunction = TRUE;
            nextConsCheck = codeLength + 1;
        }
        else
        {
            if ((uint)ZmachinePc != DfTotalSizeBeforeStripping)
                CompilerError("Code size does not match (zmachine_pc and df_total_size).");
            codeLength = DfTotalSizeAfterStripping;
            useFunction = TRUE;
            nextConsCheck = 0;
            DfPrepareFunctionIterate();
        }
        sizeBeforeCode = size;

        j = 0;
        for (i = 0; i < ZcodeBackpatchSize; i = i + 3)
        {
            var longFlag = TRUE;
            offset
                = (uint)(256 * ZcodeBackpatchTable[i + 1]
                  + ZcodeBackpatchTable[i + 2]);
            BackpatchErrorFlag = FALSE;
            BackpatchMarker
                = ZcodeBackpatchTable[i];
            if (BackpatchMarker >= 0x80) longFlag = FALSE;
            BackpatchMarker &= 0x7f;
            offset = offset + (uint)((BackpatchMarker / 32) * 0x10000);
            while (offset + 0x30000 < j)
            {
                offset += 0x40000;
                longFlag = longFlag == 0 ? TRUE : FALSE;
            }
            BackpatchMarker &= 0x1f;

            /* All code up until the next backpatch marker gets flushed out
               as-is. (Unless we're in a stripped-out function.) */
            while (j < offset)
            {
                if (useFunction == 0)
                {
                    while (j < offset && j < nextConsCheck)
                    {
                        j++;
                    }
                }
                else
                {
                    while (j < offset && j < nextConsCheck)
                    {
                        size++;
                        SfPut(ZcodeArea[(int)j]);
                        j++;
                    }
                }
                if (j == nextConsCheck)
                    nextConsCheck = DfNextFunctionIterate(ref useFunction);
            }

            if (longFlag != 0)
            {
                int v = ZcodeArea[(int)j];
                v = 256 * v + ZcodeArea[(int)j + 1];
                j += 2;
                if (useFunction != 0)
                {
                    v = BackpatchValue(v);
                    SfPut(v / 256); SfPut(v % 256);
                    size += 2;
                }
            }
            else
            {
                int v = ZcodeArea[(int)j];
                j++;
                if (useFunction != 0)
                {
                    v = BackpatchValue(v);
                    SfPut(v);
                    size++;
                }
            }

            if (j > nextConsCheck)
                CompilerError("Backpatch appears to straddle function break");

            if (BackpatchErrorFlag != 0)
            {
                Printf("*** %s  zcode offset=%08lx  backpatch offset=%08lx ***\n",
                    (longFlag != 0) ? "long" : "short", (long)j, (long)i);
            }
        }

        /* Flush out the last bit of zcode_area, after the last backpatch marker. */
        offset = (uint)ZmachinePc;
        while (j < offset)
        {
            if (useFunction == 0)
            {
                while (j < offset && j < nextConsCheck)
                {
                    j++;
                }
            }
            else
            {
                while (j < offset && j < nextConsCheck)
                {
                    size++;
                    SfPut(ZcodeArea[(int)j]);
                    j++;
                }
            }
            if (j == nextConsCheck)
                nextConsCheck = DfNextFunctionIterate(ref useFunction);
        }

        if (sizeBeforeCode + codeLength != size)
            CompilerError("Code output length did not match");

        /*  (3)  Output any null bytes (required to reach a packed address)
                 before the strings area.                                        */
        while (size < (uint)WriteStringsAt) { SfPut(0); size++; }

        /*  (4)  Output the static strings area.                                 */
        for (i = 0; i < StaticStringsExtent; i++)
        {
            SfPut(StaticStringsArea[i]);
            size++;
        }

        /*  (6)  Output null bytes at the end.                                   */
        while (blanks > 0) { SfPut(0); blanks--; }

        if (SfHandle.Error)
            Fatalerror("I/O failure: couldn't write to story file");

        SfHandle.Seek(28, C.SEEK_SET);
        SfHandle.Putc(ChecksumHighByte);
        SfHandle.Putc(ChecksumLowByte);

        if (SfHandle.Error)
            Fatalerror("I/O failure: couldn't backtrack on story file for checksum");

        SfHandle.Close();

        /*  Write a copy of the header into the debugging information file. */
        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<story-file-prefix>");
            for (i = 0; i < 63; i += 3)
            {
                if (i == 27)
                {
                    DebugFilePrintBase64Triple(
                        ZmachinePagedMemory[27],
                        (byte)ChecksumHighByte,
                        (byte)ChecksumLowByte);
                }
                else
                {
                    DebugFilePrintBase64Triple(
                        ZmachinePagedMemory[i],
                        ZmachinePagedMemory[i + 1],
                        ZmachinePagedMemory[i + 2]);
                }
            }
            DebugFilePrintBase64Single(ZmachinePagedMemory[63]);
            DebugFilePrintf("</story-file-prefix>");
        }
    }

    /// <summary>C: <c>static output_file_g</c>.</summary>
    internal void OutputFileG()
    {
        var newName = CStr.Alloc(PATHLEN);
        int i;
        uint j, offset;
        uint size, codeLength, sizeBeforeCode, nextConsCheck;
        int useFunction;
        int firstByteOfTriple, secondByteOfTriple, thirdByteOfTriple;

        /* At this point, construct_storyfile() has just been called. */

        TranslateOutFilename(newName, CodeName);

        var sfHandle = Fopen(newName, "wb+");
        if (sfHandle is null)
            FatalerrorNamed("Couldn't open output file", newName);
        SfHandle = sfHandle!;

        ChecksumLong = 0;
        ChecksumCount = 0;

        /* Determine the version number. */
        FinalGlulxVersion = 0x00020000;

        /* Increase for various features the game may have used. */
        if (NoUnicodeChars != 0 || (UsesUnicodeFeatures != 0))
            FinalGlulxVersion = 0x00030000;
        if (UsesMemheapFeatures != 0)
            FinalGlulxVersion = 0x00030100;
        if (UsesAccelerationFeatures != 0)
            FinalGlulxVersion = 0x00030101;
        if (UsesFloatFeatures != 0)
            FinalGlulxVersion = 0x00030102;
        if (UsesDoubleFeatures != 0 || UsesExtundoFeatures != 0)
            FinalGlulxVersion = 0x00030103;

        /* And check if the user has requested a specific version. */
        if (RequestedGlulxVersion != 0)
        {
            if (RequestedGlulxVersion < FinalGlulxVersion)
            {
                WarningFmt("Version 0x%08lx requested, but game features require version 0x%08lx",
                    (long)RequestedGlulxVersion, (long)FinalGlulxVersion);
            }
            else
            {
                FinalGlulxVersion = RequestedGlulxVersion;
            }
        }

        /*  (1)  Output the header. We use sf_put here, instead of fputc,
            because the header is included in the checksum. */

        /* Magic number */
        SfPut('G');
        SfPut('l');
        SfPut('u');
        SfPut('l');
        /* Version number. */
        SfPut(FinalGlulxVersion >> 24);
        SfPut(FinalGlulxVersion >> 16);
        SfPut(FinalGlulxVersion >> 8);
        SfPut(FinalGlulxVersion);
        /* RAMSTART */
        SfPut(WriteRAMAt >> 24);
        SfPut(WriteRAMAt >> 16);
        SfPut(WriteRAMAt >> 8);
        SfPut(WriteRAMAt);
        /* EXTSTART, or game file size */
        SfPut(OutSize >> 24);
        SfPut(OutSize >> 16);
        SfPut(OutSize >> 8);
        SfPut(OutSize);
        /* ENDMEM, which the game file size plus MEMORY_MAP_EXTENSION */
        i = OutSize + MEMORY_MAP_EXTENSION;
        SfPut(i >> 24);
        SfPut(i >> 16);
        SfPut(i >> 8);
        SfPut(i);
        /* STACKSIZE */
        SfPut(MAX_STACK_SIZE >> 24);
        SfPut(MAX_STACK_SIZE >> 16);
        SfPut(MAX_STACK_SIZE >> 8);
        SfPut(MAX_STACK_SIZE);
        /* Initial function to call. */
        SfPut(WriteCodeAt >> 24);
        SfPut(WriteCodeAt >> 16);
        SfPut(WriteCodeAt >> 8);
        SfPut(WriteCodeAt);
        /* String-encoding table. */
        SfPut(WriteStringsAt >> 24);
        SfPut(WriteStringsAt >> 16);
        SfPut(WriteStringsAt >> 8);
        SfPut(WriteStringsAt);
        /* Checksum -- zero for the moment. */
        SfPut(0x00);
        SfPut(0x00);
        SfPut(0x00);
        SfPut(0x00);

        size = GLULX_HEADER_SIZE;

        /*  (1a) Output the eight-byte memory layout identifier. */
        SfPut('I'); SfPut('n'); SfPut('f'); SfPut('o');
        SfPut(0); SfPut(1); SfPut(0); SfPut(0);

        /*  (1b) Output the rest of the Inform-specific data. */

        /* Inform version number */
        SfPut('0' + ((RELEASE_NUMBER / 100) % 10));
        SfPut('.');
        SfPut('0' + ((RELEASE_NUMBER / 10) % 10));
        SfPut('0' + RELEASE_NUMBER % 10);
        /* Glulx back-end version number */
        SfPut('0' + ((GLULX_RELEASE_NUMBER / 100) % 10));
        SfPut('.');
        SfPut('0' + ((GLULX_RELEASE_NUMBER / 10) % 10));
        SfPut('0' + GLULX_RELEASE_NUMBER % 10);
        /* Game release number */
        SfPut((ReleaseNumber >> 8) & 0xFF);
        SfPut(ReleaseNumber & 0xFF);
        /* Game serial number */
        {
            var serialnum = CStr.Alloc(8);
            WriteSerialNumber(serialnum);
            for (i = 0; i < 6; i++)
                SfPut((sbyte)serialnum[i]);
        }
        size += GLULX_STATIC_ROM_SIZE;

        /*  (2)  Output the compiled code area. */
        if (OMIT_UNUSED_ROUTINES == 0)
        {
            codeLength = (uint)ZmachinePc;
            useFunction = TRUE;
            nextConsCheck = codeLength + 1;
        }
        else
        {
            if ((uint)ZmachinePc != DfTotalSizeBeforeStripping)
                CompilerError("Code size does not match (zmachine_pc and df_total_size).");
            codeLength = DfTotalSizeAfterStripping;
            useFunction = TRUE;
            nextConsCheck = 0;
            DfPrepareFunctionIterate();
        }
        sizeBeforeCode = size;

        j = 0;
        for (i = 0; i < ZcodeBackpatchSize; i = i + 6)
        {
            int dataLen;
            int v;
            offset =
                (uint)((ZcodeBackpatchTable[i + 2] << 24)
                | (ZcodeBackpatchTable[i + 3] << 16)
                | (ZcodeBackpatchTable[i + 4] << 8)
                | ZcodeBackpatchTable[i + 5]);
            BackpatchErrorFlag = FALSE;
            BackpatchMarker =
                ZcodeBackpatchTable[i];
            dataLen =
                ZcodeBackpatchTable[i + 1];

            /* All code up until the next backpatch marker gets flushed out
               as-is. (Unless we're in a stripped-out function.) */
            while (j < offset)
            {
                if (useFunction == 0)
                {
                    while (j < offset && j < nextConsCheck)
                    {
                        j++;
                    }
                }
                else
                {
                    while (j < offset && j < nextConsCheck)
                    {
                        size++;
                        SfPut(ZcodeArea[(int)j]);
                        j++;
                    }
                }
                if (j == nextConsCheck)
                    nextConsCheck = DfNextFunctionIterate(ref useFunction);
            }

            /* Write out the converted value of the backpatch marker.
               (Unless we're in a stripped-out function.) */
            switch (dataLen)
            {
                case 4:
                    v = ZcodeArea[(int)j];
                    v = (v << 8) | ZcodeArea[(int)j + 1];
                    v = (v << 8) | ZcodeArea[(int)j + 2];
                    v = (v << 8) | ZcodeArea[(int)j + 3];
                    j += 4;
                    if (useFunction == 0)
                        break;
                    v = BackpatchValue(v);
                    SfPut((v >> 24) & 0xFF);
                    SfPut((v >> 16) & 0xFF);
                    SfPut((v >> 8) & 0xFF);
                    SfPut(v & 0xFF);
                    size += 4;
                    break;

                case 2:
                    v = ZcodeArea[(int)j];
                    v = (v << 8) | ZcodeArea[(int)j + 1];
                    j += 2;
                    if (useFunction == 0)
                        break;
                    v = BackpatchValue(v);
                    if (v >= 0x10000)
                    {
                        Printf("*** backpatch value does not fit ***\n");
                        BackpatchErrorFlag = TRUE;
                    }
                    SfPut((v >> 8) & 0xFF);
                    SfPut(v & 0xFF);
                    size += 2;
                    break;

                case 1:
                    v = ZcodeArea[(int)j];
                    j += 1;
                    if (useFunction == 0)
                        break;
                    v = BackpatchValue(v);
                    if (v >= 0x100)
                    {
                        Printf("*** backpatch value does not fit ***\n");
                        BackpatchErrorFlag = TRUE;
                    }
                    SfPut(v & 0xFF);
                    size += 1;
                    break;

                default:
                    Printf("*** unknown backpatch data len = %d ***\n", dataLen);
                    BackpatchErrorFlag = TRUE;
                    break;
            }

            if (j > nextConsCheck)
                CompilerError("Backpatch appears to straddle function break");

            if (BackpatchErrorFlag != 0)
            {
                Printf("*** %d bytes  zcode offset=%08lx  backpatch offset=%08lx ***\n",
                       dataLen, (long)j, (long)i);
            }
        }

        /* Flush out the last bit of zcode_area, after the last backpatch marker. */
        offset = (uint)ZmachinePc;
        while (j < offset)
        {
            if (useFunction == 0)
            {
                while (j < offset && j < nextConsCheck)
                {
                    j++;
                }
            }
            else
            {
                while (j < offset && j < nextConsCheck)
                {
                    size++;
                    SfPut(ZcodeArea[(int)j]);
                    j++;
                }
            }
            if (j == nextConsCheck)
                nextConsCheck = DfNextFunctionIterate(ref useFunction);
        }

        if (sizeBeforeCode + codeLength != size)
            CompilerError("Code output length did not match");

        /*  (4)  Output the static strings area.                                 */
        {
            int ix, lx;
            int ch, jx, curbyte, bx;
            int depth, checkcount;
            Huffbitlist bits;
            int origsize;

            origsize = (int)size;

            if (CompressionSwitch != 0)
            {
                /* The 12-byte table header. */
                lx = CompressionTableSize;
                SfPut((lx >> 24) & 0xFF);
                SfPut((lx >> 16) & 0xFF);
                SfPut((lx >> 8) & 0xFF);
                SfPut(lx & 0xFF);
                size += 4;
                SfPut((NoHuffEntities >> 24) & 0xFF);
                SfPut((NoHuffEntities >> 16) & 0xFF);
                SfPut((NoHuffEntities >> 8) & 0xFF);
                SfPut(NoHuffEntities & 0xFF);
                size += 4;
                lx = WriteStringsAt + 12;
                SfPut((lx >> 24) & 0xFF);
                SfPut((lx >> 16) & 0xFF);
                SfPut((lx >> 8) & 0xFF);
                SfPut(lx & 0xFF);
                size += 4;

                checkcount = 0;
                OutputCompression(HuffEntityRoot, ref size, ref checkcount);
                if (checkcount != NoHuffEntities)
                    CompilerError("Compression table count mismatch.");
            }

            if ((int)size - origsize != CompressionTableSize)
                CompilerError("Compression table size mismatch.");

            origsize = (int)size;

            for (lx = 0, ix = 0; lx < NoStrings; lx++)
            {
                int escapelen = 0, escapetype = 0;
                var done = FALSE;
                var escapeval = 0;
                if (CompressionSwitch != 0)
                    SfPut(0xE1); /* type byte -- compressed string */
                else
                    SfPut(0xE0); /* type byte -- non-compressed string */
                size++;
                jx = 0;
                curbyte = 0;
                while (done == 0)
                {
                    ch = StaticStringsArea[ix];
                    ix++;
                    if (ix > StaticStringsExtent || ch < 0)
                        CompilerError("Read too much not-yet-compressed text.");

                    if (escapelen == -1)
                    {
                        escapelen = 0;
                        if (ch == '@')
                        {
                            ch = '@';
                        }
                        else if (ch == '0')
                        {
                            ch = '\0';
                        }
                        else if (ch == 'A' || ch == 'D' || ch == 'U')
                        {
                            escapelen = 4;
                            escapetype = ch;
                            escapeval = 0;
                            continue;
                        }
                        else
                        {
                            CompilerError("Strange @ escape in processed text.");
                        }
                    }
                    else if (escapelen != 0)
                    {
                        escapeval = (escapeval << 4) | ((ch - 'A') & 0x0F);
                        escapelen--;
                        if (escapelen == 0)
                        {
                            if (escapetype == 'A')
                            {
                                ch = HuffAbbrevStart + escapeval;
                            }
                            else if (escapetype == 'D')
                            {
                                ch = HuffDynamStart + escapeval;
                            }
                            else if (escapetype == 'U')
                            {
                                ch = HuffUnicodeStart + escapeval;
                            }
                            else
                            {
                                CompilerError("Strange @ escape in processed text.");
                            }
                        }
                        else
                            continue;
                    }
                    else
                    {
                        if (ch == '@')
                        {
                            escapelen = -1;
                            continue;
                        }
                        if (ch == 0)
                        {
                            ch = 256;
                            done = TRUE;
                        }
                    }

                    if (CompressionSwitch != 0)
                    {
                        bits = HuffEntities[ch].Bits;
                        depth = HuffEntities[ch].Depth;
                        for (bx = 0; bx < depth; bx++)
                        {
                            if ((bits.B[bx / 8] & (1 << (bx % 8))) != 0)
                                curbyte |= 1 << jx;
                            jx++;
                            if (jx == 8)
                            {
                                SfPut(curbyte);
                                size++;
                                curbyte = 0;
                                jx = 0;
                            }
                        }
                    }
                    else
                    {
                        if (ch >= HuffDynamStart)
                        {
                            SfPut(' '); SfPut(' '); SfPut(' ');
                            size += 3;
                        }
                        else if (ch >= HuffAbbrevStart)
                        {
                            /* nothing */
                        }
                        else
                        {
                            /* 256, the string terminator, comes out as zero */
                            SfPut(ch & 0xFF);
                            size++;
                        }
                    }
                }
                if (CompressionSwitch != 0 && jx != 0)
                {
                    SfPut(curbyte);
                    size++;
                }
            }

            if ((int)size - origsize != CompressionStringSize)
                CompilerError("Compression string size mismatch.");
        }

        /*  (5)  Output static arrays (if any). */
        {
            /* We have to backpatch entries mentioned in staticarray_backpatch_table. */
            var sizeBeforeArrays = (int)size;
            int val, ix;
            uint jx;
            for (ix = 0, jx = 0; ix < StaticarrayBackpatchSize; ix += 5)
            {
                BackpatchErrorFlag = FALSE;
                BackpatchMarker = StaticarrayBackpatchTable[ix];
                /* datalen is always 4 for array backpatching */
                offset =
                    (uint)((StaticarrayBackpatchTable[ix + 1] << 24)
                    | (StaticarrayBackpatchTable[ix + 2] << 16)
                    | (StaticarrayBackpatchTable[ix + 3] << 8)
                    | StaticarrayBackpatchTable[ix + 4]);
                while (jx < offset)
                {
                    SfPut(StaticArrayArea[(int)jx]);
                    size++;
                    jx++;
                }

                /* Write out the converted value of the backpatch marker. */
                val = StaticArrayArea[(int)jx++];
                val = (val << 8) | StaticArrayArea[(int)jx++];
                val = (val << 8) | StaticArrayArea[(int)jx++];
                val = (val << 8) | StaticArrayArea[(int)jx++];
                val = BackpatchValue(val);
                SfPut((val >> 24) & 0xFF);
                SfPut((val >> 16) & 0xFF);
                SfPut((val >> 8) & 0xFF);
                SfPut(val & 0xFF);
                size += 4;
            }

            /* Flush out the last bit of static_array_area, after the last backpatch marker. */
            offset = (uint)StaticArrayAreaSize;
            while (jx < offset)
            {
                SfPut(StaticArrayArea[(int)jx]);
                size++;
                jx++;
            }

            if (sizeBeforeArrays + StaticArrayAreaSize != (int)size)
                CompilerError("Static array output length did not match");
        }

        /*  (5.5)  Output any null bytes (required to reach a GPAGESIZE address)
                 before RAMSTART. */
        while ((size % GPAGESIZE) != 0) { SfPut(0); size++; }

        /*  (6)  Output RAM. */
        for (i = 0; i < RAMSize; i++)
        {
            SfPut(ZmachinePagedMemory[i]); size++;
        }

        if (SfHandle.Error)
            Fatalerror("I/O failure: couldn't write to story file");

        SfHandle.Seek(32, C.SEEK_SET);
        SfHandle.Putc((int)((ChecksumLong >> 24) & 0xFF));
        SfHandle.Putc((int)((ChecksumLong >> 16) & 0xFF));
        SfHandle.Putc((int)((ChecksumLong >> 8) & 0xFF));
        SfHandle.Putc((int)(ChecksumLong & 0xFF));

        if (SfHandle.Error)
            Fatalerror("I/O failure: couldn't backtrack on story file for checksum");

        /*  Write a copy of the first 64 bytes into the debugging information file. */
        if (DebugfileSwitch != 0)
        {
            SfHandle.Seek(0L, C.SEEK_SET);
            DebugFilePrintf("<story-file-prefix>");
            for (i = 0; i < 63; i += 3)
            {
                firstByteOfTriple = SfHandle.Getc();
                secondByteOfTriple = SfHandle.Getc();
                thirdByteOfTriple = SfHandle.Getc();
                DebugFilePrintBase64Triple(
                    (byte)firstByteOfTriple,
                    (byte)secondByteOfTriple,
                    (byte)thirdByteOfTriple);
            }
            DebugFilePrintBase64Single((byte)SfHandle.Getc());
            DebugFilePrintf("</story-file-prefix>");
        }

        SfHandle.Close();
    }

    /// <summary>C: <c>output_file</c>.</summary>
    internal void OutputFile()
    {
        if (GlulxMode == 0)
            OutputFileZ();
        else
            OutputFileG();
    }

    // ---- Output the text transcript file (only called if there is to be one)

    /// <summary>C: <c>FILE *transcript_file_handle</c>.</summary>
    internal CFile TranscriptFileHandle = null!;

    /// <summary>C: <c>int transcript_open</c>.</summary>
    internal int TranscriptOpen;

    /// <summary>C: <c>write_to_transcript_file</c>.</summary>
    internal void WriteToTranscriptFile(CStr text, int linetype)
    {
        if (TRANSCRIPT_FORMAT == 1)
        {
            var ch = '?';
            switch (linetype)
            {
                case STRCTX_INFO:
                    ch = 'I'; break;
                case STRCTX_GAME:
                    ch = 'G'; break;
                case STRCTX_GAMEOPC:
                    ch = 'H'; break;
                case STRCTX_VENEER:
                    ch = 'V'; break;
                case STRCTX_VENEEROPC:
                    ch = 'W'; break;
                case STRCTX_LOWSTRING:
                    ch = 'L'; break;
                case STRCTX_ABBREV:
                    ch = 'A'; break;
                case STRCTX_DICT:
                    ch = 'D'; break;
                case STRCTX_OBJNAME:
                    ch = 'O'; break;
                case STRCTX_SYMBOL:
                    ch = 'S'; break;
                case STRCTX_INFIX:
                    ch = 'X'; break;
            }
            TranscriptFileHandle.Putc(ch);
            TranscriptFileHandle.Puts(": ");
        }
        TranscriptFileHandle.Puts(text);
        TranscriptFileHandle.Putc('\n');
    }

    /// <summary>C: <c>open_transcript_file</c>.</summary>
    internal void OpenTranscriptFile(CStr what_of)
    {
        var toplineBuffer = CStr.Alloc(256);

        TranscriptFileHandle = Fopen(TranscriptName, "w")!;
        if (TranscriptFileHandle is null)
            FatalerrorNamed("Couldn't open transcript file", TranscriptName);

        TranscriptOpen = TRUE;

        C.Snprintf(toplineBuffer, 256, "Transcript of the text of \"%s\"", what_of);
        WriteToTranscriptFile(toplineBuffer, STRCTX_INFO);
        C.Snprintf(toplineBuffer, 256, "[From %s]", BannerLine);
        WriteToTranscriptFile(toplineBuffer, STRCTX_INFO);
        if (TRANSCRIPT_FORMAT == 1)
        {
            WriteToTranscriptFile("[I:info, G:game text, V:veneer text, L:lowmem string, A:abbreviation, D:dict word, O:object name, S:symbol, X:infix]", STRCTX_INFO);
            if (GlulxMode == 0)
                WriteToTranscriptFile("[H:game text inline in opcode, W:veneer text inline in opcode]", STRCTX_INFO);
        }
        WriteToTranscriptFile("", STRCTX_INFO);
    }

    /// <summary>C: <c>abort_transcript_file</c>.</summary>
    internal void AbortTranscriptFile()
    {
        if (TranscriptSwitch != 0 && TranscriptOpen != 0)
            TranscriptFileHandle.Close();
        TranscriptOpen = FALSE;
    }

    /// <summary>C: <c>close_transcript_file</c>.</summary>
    internal void CloseTranscriptFile()
    {
        var botlineBuffer = CStr.Alloc(256);
        var snBuffer = CStr.Alloc(7);

        WriteToTranscriptFile("", STRCTX_INFO);

        if (GlulxMode == 0)
        {
            C.Snprintf(botlineBuffer, 256, "[Compiled Z-machine version %d]", VersionNumber);
        }
        else
        {
            var major = (FinalGlulxVersion >> 16) & 0xFFFF;
            var minor = (FinalGlulxVersion >> 8) & 0xFF;
            var patch = FinalGlulxVersion & 0xFF;
            C.Snprintf(botlineBuffer, 256, "[Compiled Glulx version %d.%d.%d]", major, minor, patch);
        }
        WriteToTranscriptFile(botlineBuffer, STRCTX_INFO);

        WriteSerialNumber(snBuffer);
        C.Snprintf(botlineBuffer, 256, "[End of transcript: release %d, serial %s]",
            ReleaseNumber, snBuffer);
        WriteToTranscriptFile(botlineBuffer, STRCTX_INFO);
        WriteToTranscriptFile("", STRCTX_INFO);

        if (TranscriptFileHandle.Error)
            Fatalerror("I/O failure: couldn't write to transcript file");
        TranscriptFileHandle.Close();
        TranscriptOpen = FALSE;
    }

    // ---- Access to the debugging information file

    /// <summary>C: <c>static FILE *Debug_fp</c>: handle of debugging info file.</summary>
    internal CFile DebugFp = null!;

    /// <summary>C: <c>static open_debug_file</c>.</summary>
    internal void OpenDebugFile()
    {
        DebugFp = Fopen(DebuggingName, "wb")!;
        if (DebugFp is null)
            FatalerrorNamed("Couldn't open debugging information file", DebuggingName);
    }

    /// <summary>C: <c>nullify_debug_file_position</c>.</summary>
    internal void NullifyDebugFilePosition(ref MaybeFilePosition position) => position.Valid = 0;

    /// <summary>C: <c>static close_debug_file</c>.</summary>
    internal void CloseDebugFile() => DebugFp.Close();

    /// <summary>C: <c>begin_debug_file</c>.</summary>
    internal void BeginDebugFile()
    {
        OpenDebugFile();

        DebugFilePrintf("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        DebugFilePrintf("<inform-story-file version=\"1.0\" ");
        DebugFilePrintf("content-creator=\"Inform\" ");
        DebugFilePrintf("content-creator-version=\"%d.%d%d\">",
             (VNUMBER / 100) % 10,
             (VNUMBER / 10) % 10,
             VNUMBER % 10);
    }

    /// <summary>C: <c>debug_file_printf</c>.</summary>
    internal void DebugFilePrintf(CStr format, params object[] args)
    {
        DebugFp.Printf(format, args);
        if (DebugFp.Error)
            Fatalerror("I/O failure: can't write to debugging information file");
    }

    /// <summary>C: <c>debug_file_print_with_entities</c>.</summary>
    internal void DebugFilePrintWithEntities(CStr @string)
    {
        var index = 0;
        byte character;
        for (character = @string[index]; character != 0; character = @string[++index])
        {
            switch ((char)character)
            {
                case '"':
                    DebugFilePrintf("&quot;");
                    break;
                case '&':
                    DebugFilePrintf("&amp;");
                    break;
                case '\'':
                    DebugFilePrintf("&apos;");
                    break;
                case '<':
                    DebugFilePrintf("&lt;");
                    break;
                case '>':
                    DebugFilePrintf("&gt;");
                    break;
                default:
                    DebugFilePrintf("%c", character);
                    break;
            }
        }
    }

    /// <summary>C: <c>static char base_64_digits[]</c>.</summary>
    internal static ReadOnlySpan<byte> Base64Digits => "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/"u8;

    /// <summary>C: <c>debug_file_print_base_64_triple</c>.</summary>
    internal void DebugFilePrintBase64Triple(byte first, byte second, byte third) =>
        DebugFilePrintf("%c%c%c%c",
             Base64Digits[first >> 2],
             Base64Digits[((first & 3) << 4) | (second >> 4)],
             Base64Digits[((second & 15) << 2) | (third >> 6)],
             Base64Digits[third & 63]);

    /// <summary>C: <c>debug_file_print_base_64_pair</c>.</summary>
    internal void DebugFilePrintBase64Pair(byte first, byte second) =>
        DebugFilePrintf("%c%c%c=",
             Base64Digits[first >> 2],
             Base64Digits[((first & 3) << 4) | (second >> 4)],
             Base64Digits[(second & 15) << 2]);

    /// <summary>C: <c>debug_file_print_base_64_single</c>.</summary>
    internal void DebugFilePrintBase64Single(byte first) =>
        DebugFilePrintf("%c%c==",
             Base64Digits[first >> 2],
             Base64Digits[(first & 3) << 4]);

    /// <summary>C: <c>static write_debug_location_internals</c>.</summary>
    internal void WriteDebugLocationInternals(DebugLocation location)
    {
        DebugFilePrintf("<file-index>%d</file-index>", location.FileIndex - 1);
        DebugFilePrintf("<file-position>%d</file-position>", location.BeginningByteIndex);
        DebugFilePrintf("<line>%d</line>", location.BeginningLineNumber);
        DebugFilePrintf("<character>%d</character>", location.BeginningCharacterNumber);
        if (location.BeginningByteIndex != location.EndByteIndex ||
            location.BeginningLineNumber != location.EndLineNumber ||
            location.BeginningCharacterNumber != location.EndCharacterNumber)
        {
            DebugFilePrintf("<end-file-position>%d</end-file-position>", location.EndByteIndex);
            DebugFilePrintf("<end-line>%d</end-line>", location.EndLineNumber);
            DebugFilePrintf("<end-character>%d</end-character>", location.EndCharacterNumber);
        }
    }

    /// <summary>C: <c>static write_debug_location_origsource_internals</c>.</summary>
    internal void WriteDebugLocationOrigsourceInternals(DebugLocation location)
    {
        DebugFilePrintf("<file-index>%d</file-index>", location.OrigFileIndex - 1);
        if (location.OrigBegLineNumber != 0)
            DebugFilePrintf("<line>%d</line>", location.OrigBegLineNumber);
        if (location.OrigBegCharNumber != 0)
            DebugFilePrintf("<character>%d</character>", location.OrigBegCharNumber);
    }

    /// <summary>C: <c>write_debug_location</c>.</summary>
    internal void WriteDebugLocation(DebugLocation location)
    {
        if (location.FileIndex != 0 && location.FileIndex != 255)
        {
            DebugFilePrintf("<source-code-location>");
            WriteDebugLocationInternals(location);
            DebugFilePrintf("</source-code-location>");
        }
        if (location.OrigFileIndex != 0)
        {
            DebugFilePrintf("<source-code-location>");
            WriteDebugLocationOrigsourceInternals(location);
            DebugFilePrintf("</source-code-location>");
        }
    }

    /// <summary>C: <c>write_debug_locations</c>.</summary>
    internal void WriteDebugLocations(DebugLocations locations)
    {
        if (locations.Next is not null)
        {
            DebugLocations? current = locations;
            uint index = 0;
            for (; current is not null; current = current.Next, ++index)
            {
                DebugFilePrintf("<source-code-location index=\"%d\">", index);
                WriteDebugLocationInternals(current.Location);
                DebugFilePrintf("</source-code-location>");
            }
            if (locations.Location.OrigFileIndex != 0)
            {
                DebugFilePrintf("<source-code-location>");
                WriteDebugLocationOrigsourceInternals(locations.Location);
                DebugFilePrintf("</source-code-location>");
            }
        }
        else
        {
            WriteDebugLocation(locations.Location);
        }
    }

    /// <summary>C: <c>write_debug_optional_identifier</c>.</summary>
    internal void WriteDebugOptionalIdentifier(int symbol_index)
    {
        if (Symbols[symbol_index].Type != ROUTINE_T)
        {
            CompilerError("Attempt to write a replaceable identifier for a non-routine");
        }
        if (SymbolDebugInfo[symbol_index].ReplacementBackpatchPos.Valid != 0)
        {
            DebugFp.Seek(SymbolDebugInfo[symbol_index].ReplacementBackpatchPos.Position, C.SEEK_SET);
            DebugFilePrintf("<identifier artificial=\"true\">%s (superseded replacement)</identifier>",
                Symbols[symbol_index].Name);
            DebugFp.Seek(0L, C.SEEK_END);
        }
        SymbolDebugInfo[symbol_index].ReplacementBackpatchPos.Position = DebugFp.Tell();
        SymbolDebugInfo[symbol_index].ReplacementBackpatchPos.Valid = TRUE;
        DebugFilePrintf("<identifier>%s</identifier>", Symbols[symbol_index].Name);
        /* Space for:       artificial="true" (superseded replacement) */
        DebugFilePrintf("                                           ");
    }

    /// <summary>C: <c>write_debug_symbol_backpatch</c>.</summary>
    internal void WriteDebugSymbolBackpatch(int symbol_index)
    {
        if (SymbolDebugInfo[symbol_index].BackpatchPos.Valid != 0)
        {
            CompilerError("Symbol entry incorrectly reused in debug information file backpatching");
        }
        SymbolDebugInfo[symbol_index].BackpatchPos.Position = DebugFp.Tell();
        SymbolDebugInfo[symbol_index].BackpatchPos.Valid = TRUE;
        /* Reserve space for up to 10 digits plus a negative sign. */
        DebugFilePrintf("*BACKPATCH*");
    }

    /// <summary>C: <c>write_debug_symbol_optional_backpatch</c>.</summary>
    internal void WriteDebugSymbolOptionalBackpatch(int symbol_index)
    {
        if (SymbolDebugInfo[symbol_index].BackpatchPos.Valid != 0)
        {
            CompilerError("Symbol entry incorrectly reused in debug information file backpatching");
        }
        DebugFilePrintf("<value>");
        SymbolDebugInfo[symbol_index].BackpatchPos.Position = DebugFp.Tell();
        SymbolDebugInfo[symbol_index].BackpatchPos.Valid = TRUE;
        DebugFilePrintf("*BACKPATCH*</value>");
    }

    /// <summary>C: <c>static write_debug_backpatch</c>.</summary>
    internal void WriteDebugBackpatch(DebugBackpatchAccumulator accumulator, int value)
    {
        if (accumulator.NumberOfValuesToBackpatch ==
            accumulator.NumberOfAvailableBackpatches)
        {
            ValueAndBackpatchPosition[]? positions = accumulator.ValuesAndBackpatchPositions;
            MyRealloc(ref positions,
                       SizeofValueAndBackpatchPosition *
                           accumulator.NumberOfAvailableBackpatches,
                       2 * SizeofValueAndBackpatchPosition *
                           accumulator.NumberOfAvailableBackpatches,
                       2 * accumulator.NumberOfAvailableBackpatches,
                       "values and debug information backpatch positions");
            accumulator.ValuesAndBackpatchPositions = positions!;
            accumulator.NumberOfAvailableBackpatches *= 2;
        }
        accumulator.ValuesAndBackpatchPositions[accumulator.NumberOfValuesToBackpatch].Value = value;
        accumulator.ValuesAndBackpatchPositions[accumulator.NumberOfValuesToBackpatch].BackpatchPosition = DebugFp.Tell();
        ++accumulator.NumberOfValuesToBackpatch;
        /* Reserve space for up to 10 digits plus a negative sign. */
        DebugFilePrintf("*BACKPATCH*");
    }

    /// <summary>C: <c>write_debug_object_backpatch</c>.</summary>
    internal void WriteDebugObjectBackpatch(int object_number)
    {
        if (GlulxMode != 0)
            WriteDebugBackpatch(ObjectBackpatchAccumulator, object_number - 1);
        else
            DebugFilePrintf("%d", object_number);
    }

    /// <summary>C: <c>static backpatch_object_address</c>.</summary>
    internal int BackpatchObjectAddress(int index) => ObjectTreeOffset + OBJECT_BYTE_LENGTH * index;

    /// <summary>C: <c>write_debug_packed_code_backpatch</c>.</summary>
    internal void WriteDebugPackedCodeBackpatch(int offset) => WriteDebugBackpatch(PackedCodeBackpatchAccumulator, offset);

    /// <summary>C: <c>static backpatch_packed_code_address</c>.</summary>
    internal int BackpatchPackedCodeAddress(int offset)
    {
        if (OMIT_UNUSED_ROUTINES != 0)
        {
            var stripped = 0;
            offset = (int)DfStrippedOffsetForCodeOffset((uint)offset, ref stripped);
            if (stripped != 0)
                return 0;
        }
        return (CodeOffset + offset) / ScaleFactor;
    }

    /// <summary>C: <c>write_debug_code_backpatch</c>.</summary>
    internal void WriteDebugCodeBackpatch(int offset) => WriteDebugBackpatch(CodeBackpatchAccumulator, offset);

    /// <summary>C: <c>static backpatch_code_address</c>.</summary>
    internal int BackpatchCodeAddress(int offset)
    {
        if (OMIT_UNUSED_ROUTINES != 0)
        {
            var stripped = 0;
            offset = (int)DfStrippedOffsetForCodeOffset((uint)offset, ref stripped);
            if (stripped != 0)
                return 0;
        }
        return CodeOffset + offset;
    }

    /// <summary>C: <c>write_debug_global_backpatch</c>.</summary>
    internal void WriteDebugGlobalBackpatch(int offset) => WriteDebugBackpatch(GlobalBackpatchAccumulator, offset);

    /// <summary>C: <c>static backpatch_global_address</c>.</summary>
    internal int BackpatchGlobalAddress(int offset) => VariablesOffset + WORDSIZE * (offset - MAX_LOCAL_VARIABLES);

    /// <summary>C: <c>write_debug_array_backpatch</c>.</summary>
    internal void WriteDebugArrayBackpatch(int offset) => WriteDebugBackpatch(ArrayBackpatchAccumulator, offset);

    /// <summary>C: <c>static backpatch_array_address</c>.</summary>
    internal int BackpatchArrayAddress(int offset) => (GlulxMode != 0 ? ArraysOffset : VariablesOffset) + offset;

    /// <summary>C: <c>write_debug_grammar_backpatch</c>.</summary>
    internal void WriteDebugGrammarBackpatch(int offset) => WriteDebugBackpatch(GrammarBackpatchAccumulator, offset);

    /// <summary>C: <c>static backpatch_grammar_address</c>.</summary>
    internal int BackpatchGrammarAddress(int offset) => GrammarTableOffset + offset;

    /// <summary>C: <c>begin_writing_debug_sections</c>.</summary>
    internal void BeginWritingDebugSections()
    {
        DebugFilePrintf("<story-file-section>");
        DebugFilePrintf("<type>header</type>");
        DebugFilePrintf("<address>0</address>");
    }

    /// <summary>C: <c>write_debug_section</c>.</summary>
    internal void WriteDebugSection(CStr name, int beginning_address)
    {
        DebugFilePrintf("<end-address>%d</end-address>", beginning_address);
        DebugFilePrintf("</story-file-section>");
        DebugFilePrintf("<story-file-section>");
        DebugFilePrintf("<type>");
        DebugFilePrintWithEntities(name);
        DebugFilePrintf("</type>");
        DebugFilePrintf("<address>%d</address>", beginning_address);
    }

    /// <summary>C: <c>end_writing_debug_sections</c>.</summary>
    internal void EndWritingDebugSections(int end_address)
    {
        DebugFilePrintf("<end-address>%d</end-address>", end_address);
        DebugFilePrintf("</story-file-section>");
    }

    /// <summary>C: <c>write_debug_undef</c>.</summary>
    internal void WriteDebugUndef(int symbol_index)
    {
        if (SymbolDebugInfo[symbol_index].BackpatchPos.Valid == 0)
        {
            CompilerError("Attempt to erase debugging information never written or since erased");
        }
        if (Symbols[symbol_index].Type != CONSTANT_T)
        {
            CompilerError("Attempt to erase debugging information for a non-constant because of an #undef");
        }
        DebugFp.Seek(SymbolDebugInfo[symbol_index].BackpatchPos.Position, C.SEEK_SET);
        /* There are 7 characters in ``<value>''. */
        DebugFp.Seek(-7L, C.SEEK_CUR);
        /* Overwrite:      <value>*BACKPATCH*</value> */
        DebugFilePrintf("                          ");
        NullifyDebugFilePosition(ref SymbolDebugInfo[symbol_index].BackpatchPos);
        DebugFp.Seek(0L, C.SEEK_END);
    }

    /// <summary>C: <c>static apply_debug_information_backpatches</c>.</summary>
    internal void ApplyDebugInformationBackpatches(DebugBackpatchAccumulator accumulator)
    {
        int backpatchIndex, backpatchValue;
        for (backpatchIndex = accumulator.NumberOfValuesToBackpatch;
             backpatchIndex-- != 0;)
        {
            DebugFp.Seek(accumulator.ValuesAndBackpatchPositions[backpatchIndex].BackpatchPosition, C.SEEK_SET);
            backpatchValue =
                accumulator.BackpatchingFunction(
                    accumulator.ValuesAndBackpatchPositions[backpatchIndex].Value);
            DebugFilePrintf("%11d", /* Space for up to 10 digits plus a negative sign. */
                backpatchValue);
        }
    }

    /// <summary>C: <c>static apply_debug_information_symbol_backpatches</c>.</summary>
    internal void ApplyDebugInformationSymbolBackpatches()
    {
        int backpatchSymbol;
        for (backpatchSymbol = NoSymbols; backpatchSymbol-- != 0;)
        {
            if (SymbolDebugInfo[backpatchSymbol].BackpatchPos.Valid != 0)
            {
                DebugFp.Seek(SymbolDebugInfo[backpatchSymbol].BackpatchPos.Position, C.SEEK_SET);
                DebugFilePrintf("%11d", Symbols[backpatchSymbol].Value);
            }
        }
    }

    /// <summary>C: <c>static write_debug_system_constants</c>.</summary>
    internal void WriteDebugSystemConstants()
    {
        var systemConstantList =
            GlulxMode != 0 ? GlulxSystemConstantList : ZSystemConstantList;
        var systemConstantIndex = 0;

        /* Store system constants. */
        for (; systemConstantList[systemConstantIndex] != -1;
             ++systemConstantIndex)
        {
            var systemConstant = systemConstantList[systemConstantIndex];
            DebugFilePrintf("<constant>");
            DebugFilePrintf("<identifier>#%s</identifier>",
                 SystemConstants.Keywords[systemConstant]);
            DebugFilePrintf("<value>%d</value>",
                 ValueOfSystemConstant(systemConstant));
            DebugFilePrintf("</constant>");
        }
    }

    /// <summary>C: <c>end_debug_file</c>.</summary>
    internal void EndDebugFile()
    {
        WriteDebugSystemConstants();
        DebugFilePrintf("</inform-story-file>\n");

        if (GlulxMode != 0)
            ApplyDebugInformationBackpatches(ObjectBackpatchAccumulator);
        else
            ApplyDebugInformationBackpatches(PackedCodeBackpatchAccumulator);
        ApplyDebugInformationBackpatches(CodeBackpatchAccumulator);
        ApplyDebugInformationBackpatches(GlobalBackpatchAccumulator);
        ApplyDebugInformationBackpatches(ArrayBackpatchAccumulator);
        ApplyDebugInformationBackpatches(GrammarBackpatchAccumulator);

        ApplyDebugInformationSymbolBackpatches();

        CloseDebugFile();
    }

    // ---- Data structure management routines

    /// <summary>C: <c>init_files_vars</c>.</summary>
    internal void InitFilesVars()
    {
        MallocedBytes = 0;
        ChecksumLowByte = 0; /* Z-code */
        ChecksumHighByte = 0;
        ChecksumLong = 0; /* Glulx */
        ChecksumCount = 0;
        TranscriptOpen = FALSE;
    }

    /// <summary>C: <c>files_begin_prepass</c>.</summary>
    internal void FilesBeginPrepass()
    {
        TotalFiles = 0;
        TotalInputFiles = 0;
        CurrentInputFile = 0;
        CurrentOrigsourceFile = 0;
    }

    /// <summary>C: <c>files_begin_pass</c>.</summary>
    internal void FilesBeginPass() => TotalCharsRead = 0;

    /// <summary>C: <c>static initialise_accumulator</c>.</summary>
    internal void InitialiseAccumulator(DebugBackpatchAccumulator accumulator, Func<int, int> backpatching_function)
    {
        accumulator.NumberOfValuesToBackpatch = 0;
        accumulator.NumberOfAvailableBackpatches =
            INITIAL_DEBUG_INFORMATION_BACKPATCH_ALLOCATION;
        accumulator.ValuesAndBackpatchPositions =
            MyMalloc<ValueAndBackpatchPosition>(
                SizeofValueAndBackpatchPosition * accumulator.NumberOfAvailableBackpatches,
                accumulator.NumberOfAvailableBackpatches,
                "values and debug information backpatch positions")!;
        accumulator.BackpatchingFunction = backpatching_function;
    }

    /// <summary>C: <c>files_allocate_arrays</c>.</summary>
    internal void FilesAllocateArrays()
    {
        InitialiseMemoryList<FileId>(InputFilesMemlist,
            Sizeof.FileId, 16, v => InputFiles = v!,
            "input file storage");
        if (DebugfileSwitch != 0)
        {
            if (GlulxMode != 0)
                InitialiseAccumulator(ObjectBackpatchAccumulator, BackpatchObjectAddress);
            else
                InitialiseAccumulator(PackedCodeBackpatchAccumulator, BackpatchPackedCodeAddress);
            InitialiseAccumulator(CodeBackpatchAccumulator, BackpatchCodeAddress);
            InitialiseAccumulator(GlobalBackpatchAccumulator, BackpatchGlobalAddress);
            InitialiseAccumulator(ArrayBackpatchAccumulator, BackpatchArrayAddress);
            InitialiseAccumulator(GrammarBackpatchAccumulator, BackpatchGrammarAddress);
        }
    }

    /// <summary>C: <c>static tear_down_accumulator</c>.</summary>
    internal void TearDownAccumulator(DebugBackpatchAccumulator accumulator)
    {
        ValueAndBackpatchPosition[]? positions = accumulator.ValuesAndBackpatchPositions;
        MyFree(ref positions, "values and debug information backpatch positions");
        accumulator.ValuesAndBackpatchPositions = positions!;
    }

    /// <summary>C: <c>files_free_arrays</c>.</summary>
    internal void FilesFreeArrays()
    {
        for (var ix = 0; ix < TotalFiles; ix++)
        {
            MyFree(ref InputFiles[ix].Filename, "filename storage");
        }
        DeallocateMemoryList(InputFilesMemlist);

        if (DebugfileSwitch != 0)
        {
            /* Upstream tears down the object accumulator in Z-code and the
               packed-code one in Glulx: the ones that were not set up. */
            if (GlulxMode == 0)
                TearDownAccumulator(ObjectBackpatchAccumulator);
            else
                TearDownAccumulator(PackedCodeBackpatchAccumulator);
            TearDownAccumulator(CodeBackpatchAccumulator);
            TearDownAccumulator(GlobalBackpatchAccumulator);
            TearDownAccumulator(ArrayBackpatchAccumulator);
            TearDownAccumulator(GrammarBackpatchAccumulator);
        }
    }
}
