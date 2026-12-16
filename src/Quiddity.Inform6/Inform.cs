// Ported from Inform 6.45: inform.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;

namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>#define CMD_BUF_SIZE (256)</c></summary>
    internal const int CMD_BUF_SIZE = 256;

    // ---- Compiler progress

    /// <summary>C: <c>static int in_compilation</c>: set when inside compile().</summary>
    internal int InCompilation;

    /// <summary>C: <c>static int no_compilations</c>: number of times we've entered compile().</summary>
    internal int NoCompilations;

    /// <summary>C: <c>int endofpass_flag</c>: set when an "end" directive is reached.</summary>
    internal int EndofpassFlag;

    // ---- Version control

    /// <summary>C: <c>int version_number</c>: 3 to 8 (Z-code).</summary>
    internal int VersionNumber;

    /// <summary>C: <c>int instruction_set_number</c>: 3 to 6.</summary>
    internal int InstructionSetNumber;

    /// <summary>C: <c>int extend_memory_map</c>: extend using function- and string-offsets.</summary>
    internal int ExtendMemoryMap;

    /// <summary>C: <c>int32 scale_factor</c>: packed address multiplier.</summary>
    internal int ScaleFactor;

    /// <summary>C: <c>int32 length_scale_factor</c>: length-in-header multiplier.</summary>
    internal int LengthScaleFactor;

    /// <summary>C: <c>int32 requested_glulx_version</c>: version requested via -v switch.</summary>
    internal int RequestedGlulxVersion;

    /// <summary>C: <c>int32 final_glulx_version</c>.</summary>
    internal int FinalGlulxVersion;

    /// <summary>C: <c>select_version</c>.</summary>
    internal void SelectVersion(int vn)
    {
        VersionNumber = vn;
        ExtendMemoryMap = FALSE;
        if ((VersionNumber == 6) || (VersionNumber == 7)) ExtendMemoryMap = TRUE;

        ScaleFactor = 4;
        if (VersionNumber == 3) ScaleFactor = 2;
        if (VersionNumber == 8) ScaleFactor = 8;

        LengthScaleFactor = ScaleFactor;
        if ((VersionNumber == 6) || (VersionNumber == 7)) LengthScaleFactor = 8;

        InstructionSetNumber = VersionNumber;
        if ((VersionNumber == 7) || (VersionNumber == 8)) InstructionSetNumber = 5;
    }

    /// <summary>C: <c>static select_glulx_version</c>: parses an "X.Y.Z" style version number.</summary>
    internal int SelectGlulxVersion(CStr str)
    {
        var cx = str;
        int major = 0, minor = 0, patch = 0;

        while (C.Isdigit(cx.Value))
        {
            major = major * 10 + (cx.Value - '0');
            cx++;
        }
        if (cx.Value == '.')
        {
            cx++;
            while (C.Isdigit(cx.Value))
            {
                minor = minor * 10 + (cx.Value - '0');
                cx++;
            }
            if (cx.Value == '.')
            {
                cx++;
                while (C.Isdigit(cx.Value))
                {
                    patch = patch * 10 + (cx.Value - '0');
                    cx++;
                }
            }
        }

        RequestedGlulxVersion = ((major & 0x7FFF) << 16)
            + ((minor & 0xFF) << 8)
            + (patch & 0xFF);
        return cx - str;
    }

    // ---- Target: variables which vary between the Z-machine and Glulx

    /// <summary>C: <c>int WORDSIZE</c>: size of a machine word, 2 or 4.</summary>
    internal int WORDSIZE;

    /// <summary>C: <c>int32 MAXINTWORD</c>: 0x7FFF or 0x7FFFFFFF.</summary>
    internal int MAXINTWORD;

    /// <summary>C: <c>int INDIV_PROP_START</c>: the first individual property number.</summary>
    internal int INDIV_PROP_START;

    /// <summary>C: <c>int OBJECT_BYTE_LENGTH</c>: the length of an object (Glulx).</summary>
    internal int OBJECT_BYTE_LENGTH;

    /// <summary>C: <c>int DICT_ENTRY_BYTE_LENGTH</c>: the total length of a dict entry (Glulx).</summary>
    internal int DICT_ENTRY_BYTE_LENGTH;

    /// <summary>C: <c>int DICT_ENTRY_FLAG_POS</c>: where the flags begin in a dict entry (Glulx).</summary>
    internal int DICT_ENTRY_FLAG_POS;

    /// <summary>C: <c>static set_compile_variables</c>: sets all the compiler's globals, such as WORDSIZE.</summary>
    internal void SetCompileVariables()
    {
        if (GlulxMode == 0)
        {
            WORDSIZE = 2;
            MAXINTWORD = 0x7FFF;

            MAX_LOCAL_VARIABLES = 16; /* including "sp" */
        }
        else
        {
            WORDSIZE = 4;
            MAXINTWORD = 0x7FFFFFFF;
            ScaleFactor = 0; /* It should never even get used in Glulx */

            MAX_LOCAL_VARIABLES = 119; /* including "sp" */
        }

        ApplyCompilerOptions();

        if (GlulxMode == 0)
        {
            if (INDIV_PROP_START != 64)
            {
                INDIV_PROP_START = 64;
                Fatalerror("You cannot change INDIV_PROP_START in Z-code");
            }
            if (DICT_WORD_SIZE != 6)
            {
                DICT_WORD_SIZE = 6;
                Fatalerror("You cannot change DICT_WORD_SIZE in Z-code");
            }
            if (DICT_CHAR_SIZE != 1)
            {
                DICT_CHAR_SIZE = 1;
                Fatalerror("You cannot change DICT_CHAR_SIZE in Z-code");
            }
            if (NUM_ATTR_BYTES != 6)
            {
                NUM_ATTR_BYTES = 6;
                Fatalerror("You cannot change NUM_ATTR_BYTES in Z-code");
            }
        }
        else
        {
            if (INDIV_PROP_START < 256)
            {
                INDIV_PROP_START = 256;
                WarningFmt("INDIV_PROP_START should be at least 256 in Glulx; setting to %d", INDIV_PROP_START);
            }

            if (NUM_ATTR_BYTES % 4 != 3)
            {
                NUM_ATTR_BYTES += 3 - (NUM_ATTR_BYTES % 4);
                WarningFmt("NUM_ATTR_BYTES must be a multiple of four, plus three; increasing to %d", NUM_ATTR_BYTES);
            }

            if (DICT_CHAR_SIZE != 1 && DICT_CHAR_SIZE != 4)
            {
                DICT_CHAR_SIZE = 4;
                WarningFmt("DICT_CHAR_SIZE must be either 1 or 4; setting to %d", DICT_CHAR_SIZE);
            }
        }

        if (MAX_LOCAL_VARIABLES > MAX_KEYWORD_GROUP_SIZE)
        {
            CompilerError("MAX_LOCAL_VARIABLES cannot exceed MAX_KEYWORD_GROUP_SIZE");
            MAX_LOCAL_VARIABLES = MAX_KEYWORD_GROUP_SIZE;
        }

        if (NUM_ATTR_BYTES > MAX_NUM_ATTR_BYTES)
        {
            NUM_ATTR_BYTES = MAX_NUM_ATTR_BYTES;
            WarningFmt("NUM_ATTR_BYTES cannot exceed MAX_NUM_ATTR_BYTES; resetting to %d", MAX_NUM_ATTR_BYTES);
        }

        if (GlulxMode == 0)
        {
            DICT_WORD_BYTES = DICT_WORD_SIZE;
            OBJECT_BYTE_LENGTH = 0;
            DICT_ENTRY_BYTE_LENGTH = ((VersionNumber == 3) ? 7 : 9) - (ZCODE_LESS_DICT_DATA != 0 ? 1 : 0);
            DICT_ENTRY_FLAG_POS = 0;
        }
        else
        {
            OBJECT_BYTE_LENGTH = 1 + NUM_ATTR_BYTES + 6 * 4 + GLULX_OBJECT_EXT_BYTES;
            DICT_WORD_BYTES = DICT_WORD_SIZE * DICT_CHAR_SIZE;
            if (DICT_CHAR_SIZE == 1)
            {
                DICT_ENTRY_BYTE_LENGTH = 7 + DICT_WORD_BYTES;
                DICT_ENTRY_FLAG_POS = 1 + DICT_WORD_BYTES;
            }
            else
            {
                DICT_ENTRY_BYTE_LENGTH = 12 + DICT_WORD_BYTES;
                DICT_ENTRY_FLAG_POS = 4 + DICT_WORD_BYTES;
            }
        }

        if (GlulxMode == 0)
        {
            if (MAX_DYNAMIC_STRINGS == 32 && MAX_ABBREVS != 64)
                MAX_DYNAMIC_STRINGS = 96 - MAX_ABBREVS;
            if (MAX_ABBREVS == 64 && MAX_DYNAMIC_STRINGS != 32)
                MAX_ABBREVS = 96 - MAX_DYNAMIC_STRINGS;
            if (MAX_ABBREVS + MAX_DYNAMIC_STRINGS != 96
                || MAX_ABBREVS < 0
                || MAX_DYNAMIC_STRINGS < 0)
            {
                Warning("MAX_ABBREVS plus MAX_DYNAMIC_STRINGS must be 96 in Z-code; resetting both");
                MAX_DYNAMIC_STRINGS = 32;
                MAX_ABBREVS = 64;
            }
        }
    }

    // ---- Tracery: output control variables

    /// <summary>C: <c>int asm_trace_level</c>.</summary>
    internal int AsmTraceLevel;

    /// <summary>C: <c>int expr_trace_level</c>.</summary>
    internal int ExprTraceLevel;

    /// <summary>C: <c>int tokens_trace_level</c>.</summary>
    internal int TokensTraceLevel;

    // ---- On/off switch variables and other switch settings

    internal int ConciseSwitch;                 /* -c */
    internal int EconomySwitch;                 /* -e */
    internal int FrequenciesSetting;            /* $!FREQ, -f */
    internal int IgnoreSwitchesSwitch;          /* -i */
    internal int DebugfileSwitch;               /* -k */
    internal int MemoutSwitch;                  /* $!MEM */
    internal int PrintpropsSwitch;              /* $!PROPS */
    internal int PrintactionsSwitch;            /* $!ACTIONS */
    internal int ObsoleteSwitch;                /* -q */
    internal int TranscriptSwitch;              /* -r */
    internal int StatisticsSwitch;              /* $!STATS, -s */
    internal int OptimiseSwitch;                /* -u */
    internal int VersionSetSwitch;              /* -v */
    internal int NowarningsSwitch;              /* -w */
    internal int ErrorwarningsSwitch;           /* -w2 */
    internal int HashSwitch;                    /* -x */
    internal int MemoryMapSetting;              /* $!MAP, -z */
    internal int OddevenPackingSwitch;          /* -B */
    internal int DefineDEBUGSwitch;             /* -D */
    internal int RuntimeErrorCheckingSwitch;    /* -S */
    internal int DefineINFIXSwitch;             /* -X */
    internal int CompressionSwitch;             /* set by -H */
    internal int CharacterSetSetting;           /* set by -C0 through -C9 */
    internal int CharacterSetUnicode;           /* set by -Cu */
    internal int ErrorFormat;                   /* set by -E */
    internal int AsmTraceSetting;               /* $!ASM, -a */
    internal int BpatchTraceSetting;            /* $!BPATCH */
    internal int SymdefTraceSetting;            /* $!SYMDEF */
    internal int ExprTraceSetting;              /* $!EXPR */
    internal int TokensTraceSetting;            /* $!TOKENS */
    internal int OptabbrevsTraceSetting;        /* $!FINDABBREVS */
    internal int DoubleSpaceSetting;            /* set by -d: 0, 1 or 2 */
    internal int TraceFnsSetting;               /* $!RUNTIME, -g: 0, 1, 2, or 3 */
    internal int FilesTraceSetting;             /* $!FILES */
    internal int ListVerbsSetting;              /* $!VERBS */
    internal int ListDictSetting;               /* $!DICT */
    internal int ListUnicodeSetting;            /* $!UNICODE */
    internal int ListObjectsSetting;            /* $!OBJECTS */
    internal int ListSymbolsSetting;            /* $!SYMBOLS */
    internal int StoreTheText;                  /* record game text (used by -u) */

    /// <summary>C: <c>static int r_e_c_s_set</c>: has -S been explicitly set?</summary>
    internal int RECSSet;

    /// <summary>C: <c>int glulx_mode</c>: -G.</summary>
    internal int GlulxMode;

    /// <summary>C: <c>static reset_switch_settings</c>.</summary>
    internal void ResetSwitchSettings()
    {
        AsmTraceSetting = 0;
        TokensTraceSetting = 0;
        ExprTraceSetting = 0;
        BpatchTraceSetting = 0;
        SymdefTraceSetting = 0;
        ListVerbsSetting = 0;
        ListDictSetting = 0;
        ListUnicodeSetting = 0;
        ListObjectsSetting = 0;
        ListSymbolsSetting = 0;

        StoreTheText = FALSE;

        ConciseSwitch = FALSE;
        DoubleSpaceSetting = 0;
        EconomySwitch = FALSE;
        FilesTraceSetting = 0;
        FrequenciesSetting = 0;
        TraceFnsSetting = 0;
        IgnoreSwitchesSwitch = FALSE;
        DebugfileSwitch = FALSE;
        MemoutSwitch = 0;
        PrintpropsSwitch = 0;
        PrintactionsSwitch = 0;
        ObsoleteSwitch = FALSE;
        TranscriptSwitch = FALSE;
        StatisticsSwitch = FALSE;
        OptimiseSwitch = FALSE;
        OptabbrevsTraceSetting = 0;
        VersionSetSwitch = FALSE;
        NowarningsSwitch = FALSE;
        ErrorwarningsSwitch = FALSE;
        HashSwitch = FALSE;
        MemoryMapSetting = 0;
        OddevenPackingSwitch = FALSE;
        DefineDEBUGSwitch = FALSE;
        RuntimeErrorCheckingSwitch = TRUE;
        RECSSet = FALSE;
        DefineINFIXSwitch = FALSE;
        ErrorFormat = DEFAULT_ERROR_FORMAT;

        CharacterSetSetting = 1;         /* Default is ISO Latin-1 */
        CharacterSetUnicode = FALSE;

        CompressionSwitch = TRUE;
        GlulxMode = FALSE;
        RequestedGlulxVersion = 0;
        FinalGlulxVersion = 0;

        AsmTraceLevel = 0;
        ExprTraceLevel = 0;
        TokensTraceLevel = 0;
    }

    // ---- Number of files given as command line parameters (0, 1 or 2)

    /// <summary>C: <c>static int cli_files_specified</c>.</summary>
    internal int CliFilesSpecified;

    /// <summary>C: <c>static int convert_filename_flag</c>.</summary>
    internal int ConvertFilenameFlag;

    /// <summary>C: <c>char Source_Name[PATHLEN]</c>: processed name of first input file.</summary>
    internal CStr SourceName = CStr.Alloc(PATHLEN);

    /// <summary>C: <c>char Code_Name[PATHLEN]</c>: processed name of output file.</summary>
    internal CStr CodeName = CStr.Alloc(PATHLEN);

    /// <summary>C: <c>static char *cli_file1</c>: unprocessed (and unsafe to alter).</summary>
    internal CStr CliFile1;

    /// <summary>C: <c>static char *cli_file2</c>.</summary>
    internal CStr CliFile2;

    // ---- Data structure management routines

    /// <summary>C: <c>static init_vars</c>.</summary>
    internal void InitVars()
    {
        InitArraysVars();
        InitAsmVars();
        InitBpatchVars();
        InitCharsVars();
        InitDirectsVars();
        InitErrorsVars();
        InitExpresscVars();
        InitExpresspVars();
        InitFilesVars();
        InitLexerVars();
        InitMemoryVars();
        InitObjectsVars();
        InitStatesVars();
        InitSymbolsVars();
        InitSyntaxVars();
        InitTablesVars();
        InitTextVars();
        InitVeneerVars();
        InitVerbsVars();
    }

    /// <summary>C: <c>static begin_pass</c>.</summary>
    internal void BeginPass()
    {
        ArraysBeginPass();
        AsmBeginPass();
        BpatchBeginPass();
        CharsBeginPass();
        DirectsBeginPass();
        ErrorsBeginPass();
        ExpresscBeginPass();
        ExpresspBeginPass();
        FilesBeginPass();

        EndofpassFlag = FALSE;
        ExprTraceLevel = ExprTraceSetting;
        AsmTraceLevel = AsmTraceSetting;
        TokensTraceLevel = TokensTraceSetting;

        LexerBeginPass();
        MemoryBeginPass();
        ObjectsBeginPass();
        StatesBeginPass();
        SymbolsBeginPass();
        SyntaxBeginPass();
        TablesBeginPass();
        TextBeginPass();
        VeneerBeginPass();
        VerbsBeginPass();

        /*  Compile a Main__ routine (see "veneer.c")  */
        CompileInitialRoutine();

        /*  Make the four metaclasses: Class must be object number 1, so
            it must come first  */
        VeneerMode = TRUE;

        MakeClass("Class");
        MakeClass("Object");
        MakeClass("Routine");
        MakeClass("String");

        VeneerMode = FALSE;
    }

    /// <summary>C: <c>allocate_arrays</c>.</summary>
    internal void AllocateArrays()
    {
        ArraysAllocateArrays();
        AsmAllocateArrays();
        BpatchAllocateArrays();
        CharsAllocateArrays();
        DirectsAllocateArrays();
        ErrorsAllocateArrays();
        ExpresscAllocateArrays();
        ExpresspAllocateArrays();
        FilesAllocateArrays();

        LexerAllocateArrays();
        MemoryAllocateArrays();
        ObjectsAllocateArrays();
        StatesAllocateArrays();
        SymbolsAllocateArrays();
        SyntaxAllocateArrays();
        TablesAllocateArrays();
        TextAllocateArrays();
        VeneerAllocateArrays();
        VerbsAllocateArrays();
    }

    /// <summary>C: <c>free_arrays</c>.</summary>
    internal void FreeArrays()
    {
        ArraysFreeArrays();
        AsmFreeArrays();
        BpatchFreeArrays();
        CharsFreeArrays();
        DirectsFreeArrays();
        ErrorsFreeArrays();
        ExpresscFreeArrays();
        ExpresspFreeArrays();
        FilesFreeArrays();

        LexerFreeArrays();
        MemoryFreeArrays();
        ObjectsFreeArrays();
        StatesFreeArrays();
        SymbolsFreeArrays();
        SyntaxFreeArrays();
        TablesFreeArrays();
        TextFreeArrays();
        VeneerFreeArrays();
        VerbsFreeArrays();
    }

    // ---- Name translation code for filenames

    internal CStr SourcePath = CStr.Alloc(PATHLEN);
    internal CStr IncludePath = CStr.Alloc(PATHLEN);
    internal CStr CodePath = CStr.Alloc(PATHLEN);
    internal CStr CurrentSourcePath = CStr.Alloc(PATHLEN);
    internal CStr DebuggingName = CStr.Alloc(PATHLEN);
    internal CStr TranscriptName = CStr.Alloc(PATHLEN);
    internal CStr LanguageName = CStr.Alloc(PATHLEN);
    internal CStr CharsetMap = CStr.Alloc(PATHLEN);
    internal CStr ICLPath = CStr.Alloc(PATHLEN);

    /// <summary>
    /// C: <c>static set_path_value</c>: sets one of the path buffers to a location, or
    /// comma-separated list of locations.
    /// </summary>
    internal void SetPathValue(CStr path, CStr value)
    {
        int i, j;

        for (i = 0, j = 0; ;)
        {
            if (i >= PATHLEN - 1)
            {
                Printf("A specified path is longer than %d characters.\n", PATHLEN - 1);
                throw new CExit(1);
            }
            if ((value[j] == FN_ALT) || (value[j] == 0))
            {
                if ((value[j] == FN_ALT)
                    && (path != SourcePath) && (path != IncludePath)
                    && (path != ICLPath))
                {
                    Printf("The character '%c' is used to divide entries in a list of possible locations, and can only be used in the Include_Path, Source_Path or ICL_Path variables. Other paths are for output only.\n", FN_ALT);
                    throw new CExit(1);
                }
                if ((path != DebuggingName) && (path != TranscriptName)
                     && (path != LanguageName) && (path != CharsetMap)
                     && (i > 0) && C.Isalnum(path[i - 1])) path[i++] = FN_SEP;
                path[i++] = value[j++];
                if (value[j - 1] == 0) return;
            }
            else path[i++] = value[j++];
        }
    }

    /// <summary>C: <c>static prepend_path_value</c>.</summary>
    internal void PrependPathValue(CStr path, CStr value)
    {
        int i, j;
        var oldlen = C.Strlen(path);
        int newlen;
        var newPath = CStr.Alloc(PATHLEN);

        if ((path != SourcePath) && (path != IncludePath)
            && (path != ICLPath))
        {
            Printf("The character '+' is used to add to a list of possible locations, and can only be used in the Include_Path, Source_Path or ICL_Path variables. Other paths are for output only.\n");
            throw new CExit(1);
        }

        for (i = 0, j = 0; ;)
        {
            if (i >= PATHLEN - 1)
            {
                Printf("A specified path is longer than %d characters.\n", PATHLEN - 1);
                throw new CExit(1);
            }
            if ((value[j] == FN_ALT) || (value[j] == 0))
            {
                if ((path != DebuggingName) && (path != TranscriptName)
                     && (path != LanguageName) && (path != CharsetMap)
                     && (i > 0) && C.Isalnum(newPath[i - 1])) newPath[i++] = FN_SEP;
                newPath[i++] = value[j++];
                if (value[j - 1] == 0)
                {
                    newlen = i - 1;
                    break;
                }
            }
            else newPath[i++] = value[j++];
        }

        if (newlen + 1 + oldlen >= PATHLEN - 1)
        {
            Printf("A specified path is longer than %d characters.\n", PATHLEN - 1);
            throw new CExit(1);
        }

        i = newlen;
        newPath[i++] = FN_ALT;
        for (j = 0; j < oldlen;)
            newPath[i++] = path[j++];
        newPath[i] = 0;

        C.Strcpy(path, newPath);
    }

    /// <summary>C: <c>static set_default_paths</c>.</summary>
    internal void SetDefaultPaths()
    {
        SetPathValue(SourcePath, Source_Directory);
        SetPathValue(IncludePath, Include_Directory);
        SetPathValue(CodePath, Code_Directory);
        SetPathValue(ICLPath, ICL_Directory);
        SetPathValue(DebuggingName, Debugging_File);
        SetPathValue(TranscriptName, Transcript_File);
        SetPathValue(LanguageName, Default_Language);
        SetPathValue(CharsetMap, "");
    }

    /// <summary>
    /// C: <c>static set_path_command</c>: parses a path option which looks like "dir",
    /// "+dir", "pathname=dir", or "+pathname=dir".
    /// </summary>
    internal void SetPathCommand(CStr command)
    {
        int i, j;
        CStr pathToSet;
        var prepend = 0;

        if (command[0] == '+')
        {
            prepend = 1;
            command++;
        }

        for (i = 0; (command[i] != 0) && (command[i] != '='); i++) { }

        pathToSet = IncludePath;

        if (command[i] == '=')
        {
            var pathname = CStr.Alloc(PATHLEN);
            if (i >= PATHLEN) i = PATHLEN - 1;
            for (j = 0; j < i; j++)
            {
                var ch = command[j];
                if (C.Isupper(ch)) ch = (byte)C.Tolower(ch);
                pathname[j] = ch;
            }
            pathname[j] = 0;
            command = command + i + 1;

            pathToSet = CStr.Null;
            if (C.Strcmp(pathname, "source_path") == 0) pathToSet = SourcePath;
            if (C.Strcmp(pathname, "include_path") == 0) pathToSet = IncludePath;
            if (C.Strcmp(pathname, "code_path") == 0) pathToSet = CodePath;
            if (C.Strcmp(pathname, "icl_path") == 0) pathToSet = ICLPath;
            if (C.Strcmp(pathname, "debugging_name") == 0) pathToSet = DebuggingName;
            if (C.Strcmp(pathname, "transcript_name") == 0) pathToSet = TranscriptName;
            if (C.Strcmp(pathname, "language_name") == 0) pathToSet = LanguageName;
            if (C.Strcmp(pathname, "charset_map") == 0) pathToSet = CharsetMap;

            if (pathToSet.IsNull)
            {
                Printf("No such path setting as \"%s\"\n", pathname);
                throw new CExit(1);
            }
        }

        if (prepend == 0)
            SetPathValue(pathToSet, command);
        else
            PrependPathValue(pathToSet, command);
    }

    /// <summary>C: <c>static contains_separator</c>.</summary>
    internal int ContainsSeparator(CStr name)
    {
        for (var i = 0; name[i] != 0; i++)
            if (name[i] == FN_SEP) return 1;
        return 0;
    }

    /// <summary>C: <c>static write_translated_name</c>.</summary>
    internal int WriteTranslatedName(CStr new_name, CStr old_name, CStr prefix_path, int start_pos, CStr extension)
    {
        int x;
        if (C.Strlen(old_name) + C.Strlen(extension) >= PATHLEN)
        {
            Printf("One of your filenames is longer than %d characters.\n", PATHLEN);
            throw new CExit(1);
        }
        if (prefix_path.IsNull)
        {
            C.Sprintf(new_name, "%s%s", old_name, extension);
            return 0;
        }
        C.Strcpy(new_name, prefix_path + start_pos);
        for (x = 0; (new_name[x] != 0) && (new_name[x] != FN_ALT); x++) { }
        if (new_name[x] == 0) start_pos = 0; else start_pos += x + 1;
        if (x + C.Strlen(old_name) + C.Strlen(extension) >= PATHLEN)
        {
            Printf("One of your pathnames is longer than %d characters.\n", PATHLEN);
            throw new CExit(1);
        }
        C.Sprintf(new_name + x, "%s%s", old_name, extension);
        return start_pos;
    }

    /// <summary>C: <c>static check_extension</c> (FILE_EXTENSIONS is defined on Linux).</summary>
    internal CStr CheckExtension(CStr name, CStr extension)
    {
        int i;

        /* If a filename ends in '.', remove the dot and add no file extension: */
        i = C.Strlen(name) - 1;
        if (name[i] == '.') { name[i] = 0; return ""; }

        /* Remove the new extension if it's already got one: */
        for (; (i >= 0) && (name[i] != FN_SEP); i--)
            if (name[i] == '.') return "";
        return extension;
    }

    /// <summary>C: <c>translate_in_filename</c>.</summary>
    internal int TranslateInFilename(int last_value, CStr new_name, CStr old_name, int same_directory_flag, int command_line_flag)
    {
        var prefixPath = CStr.Null;
        CStr extension;
        var addPathFlag = 1;
        int i;

        if ((same_directory_flag == 0)
            && (ContainsSeparator(old_name) == 1)) addPathFlag = 0;

        if (addPathFlag == 1)
        {
            if (command_line_flag == 0)
            {
                /* File is opened as a result of an Include directive */
                if (same_directory_flag == 1)
                    prefixPath = CurrentSourcePath;
                else
                    if (IncludePath[0] != 0) prefixPath = IncludePath;
            }
            /* Main file being opened from the command line */
            else if (SourcePath[0] != 0) prefixPath = SourcePath;
        }

        /* Which file extension is expected? */
        if ((command_line_flag == 1) || (same_directory_flag == 1))
            extension = Source_Extension;
        else
            extension = Include_Extension;

        extension = CheckExtension(old_name, extension);

        last_value = WriteTranslatedName(new_name, old_name, prefixPath, last_value, extension);

        /* Set the "current source path" (for use of Include ">...") */
        if (command_line_flag == 1)
        {
            C.Strcpy(CurrentSourcePath, new_name);
            for (i = C.Strlen(CurrentSourcePath) - 1;
                 (i > 0) && (CurrentSourcePath[i] != FN_SEP); i--) { }

            if (i != 0) CurrentSourcePath[i + 1] = 0; /* Current file in subdir   */
            else CurrentSourcePath[0] = 0;             /* Current file at root dir */
        }

        return last_value;
    }

    /// <summary>C: <c>static translate_icl_filename</c>.</summary>
    internal int TranslateIclFilename(int last_value, CStr new_name, CStr old_name)
    {
        var prefixPath = CStr.Null;
        CStr extension;

        if (ContainsSeparator(old_name) == 0)
            if (ICLPath[0] != 0)
                prefixPath = ICLPath;

        extension = CheckExtension(old_name, ICL_Extension);

        return WriteTranslatedName(new_name, old_name, prefixPath, last_value, extension);
    }

    /// <summary>C: <c>translate_out_filename</c>.</summary>
    internal void TranslateOutFilename(CStr new_name, CStr old_name)
    {
        CStr prefixPath;
        CStr extension = "";
        int i;

        /* If !convert_filename_flag, then the old_name is just the <file2>
           parameter on the Inform command line, which we leave alone. */
        if (ConvertFilenameFlag == 0)
        {
            C.Strcpy(new_name, old_name);
            return;
        }

        /* Remove any pathname or extension in <file1>. */
        if (ContainsSeparator(old_name) == 1)
        {
            for (i = C.Strlen(old_name) - 1; (i > 0) && (old_name[i] != FN_SEP); i--) { }
            if (old_name[i] == FN_SEP) i++;
            old_name += i;
        }
        for (i = C.Strlen(old_name) - 1; (i >= 0) && (old_name[i] != '.'); i--) { }
        if (i >= 0 && old_name[i] == '.') old_name[i] = 0;

        prefixPath = CStr.Null;

        if (GlulxMode == 0)
        {
            switch (VersionNumber)
            {
                case 3: extension = Code_Extension; break;
                case 4: extension = V4Code_Extension; break;
                case 5: extension = V5Code_Extension; break;
                case 6: extension = V6Code_Extension; break;
                case 7: extension = V7Code_Extension; break;
                case 8: extension = V8Code_Extension; break;
            }
        }
        else
        {
            extension = GlulxCode_Extension;
        }
        if (CodePath[0] != 0) prefixPath = CodePath;

        extension = CheckExtension(old_name, extension);

        WriteTranslatedName(new_name, old_name, prefixPath, 0, extension);
    }

    /// <summary>C: <c>static name_or_unset</c>.</summary>
    internal CStr NameOrUnset(CStr p)
    {
        if (p[0] == 0) return "(unset)";
        return p;
    }

    /// <summary>C: <c>static help_on_filenames</c>.</summary>
    internal void HelpOnFilenames()
    {
        var oldName = CStr.Alloc(PATHLEN);
        var newName = CStr.Alloc(PATHLEN);
        int x;

        Printf("Help information on filenames:\n\n");

        Printf(
"The command line can take one of two forms:\n\n  inform [commands...] <file1>\n  inform [commands...] <file1> <file2>\n\nInform translates <file1> into a source file name (see below) for its input.\n<file2> is usually omitted: if so, the output filename is made from <file1>\nby cutting out the name part and translating that (see below).\nIf <file2> is given, however, the output filename is set to just <file2>\n(not altered in any way).\n\n");

        Printf(
"Filenames given in the game source (with commands like Include \"name\")\nare also translated by the rules below.\n\n");

        Printf(
"Rules of translation:\n\nInform translates plain filenames (such as \"xyzzy\") into full pathnames\n(such as \"adventure%cgames%cxyzzy\") according to the following rules.\n\n1. If the name contains a '%c' character (so it's already a pathname), it\n   isn't changed.\n\n", FN_SEP, FN_SEP, FN_SEP);

        Printf(
"   [Exception: when the name is given in an Include command using the >\n   form (such as Include \">prologue\"), the \">\" is replaced by the path\n   of the file doing the inclusion");
        Printf(" and a suitable file extension is added");
        Printf(".]\n\n");

        Printf(
"   Filenames must never contain double-quotation marks \".  To use filenames\n   which contain spaces, write them in double-quotes: for instance,\n\n   \"inform +code_path=\"Jigsaw Final Version\" jigsaw\".\n\n");

        Printf(
"2. The file is looked for at a particular \"path\" (the filename of a\n   directory), depending on what kind of file it is.\n\n       File type              Name                Current setting\n\n       Source code (in)       source_path         %s\n       Include file (in)      include_path        %s\n       Story file (out)       code_path           %s\n",
            NameOrUnset(SourcePath), NameOrUnset(IncludePath),
            NameOrUnset(CodePath));

        Printf(
"       ICL command file (in)  icl_path            %s\n\n",
            NameOrUnset(ICLPath));

        Printf(
"   If the path is unset, then the current working directory is used (so\n   the filename doesn't change): if, for instance, include_path is set to\n   \"backup%coldlib\" then when \"parser\" is included it is looked for at\n   \"backup%coldlib%cparser\".\n\n   The paths can be set or unset on the Inform command line by, eg,\n   \"inform +code_path=finished jigsaw\" or\n   \"inform +include_path= balances\" (which unsets include_path).\n\n",
            FN_SEP, FN_SEP, FN_SEP);

        Printf(
"   The four input path variables can be set to lists of alternative paths\n   separated by '%c' characters: these alternatives are always tried in\n   the order they are specified in, that is, left to right through the text\n   in the path variable.\n\n",
            FN_ALT);
        Printf(
"   If two '+' signs are used (\"inform ++include_path=dir jigsaw\") then\n   the path or paths are added to the existing list.\n\n");
        Printf(
"   (It is an error to give alternatives at all for purely output paths.)\n\n");

        Printf("3. The following file extensions are added:\n\n      Source code:     %s\n      Include files:   %s\n      Story files:     %s (Version 3), %s (v4), %s (v5, the default),\n                       %s (v6), %s (v7), %s (v8), %s (Glulx)\n\n",
            Source_Extension, Include_Extension,
            Code_Extension, V4Code_Extension, V5Code_Extension, V6Code_Extension,
            V7Code_Extension, V8Code_Extension, GlulxCode_Extension);
        Printf("   except that any extension you give (on the command line or in a filename\n   used in a program) will override these.  If you give the null extension\n   \".\" then Inform uses no file extension at all (removing the \".\").\n\n");

        Printf("Names of four individual files can also be set using the same\n  + command notation (though they aren't really pathnames).  These are:\n\n      transcript_name  (text written by -r switch): now \"%s\"\n      debugging_name   (data written by -k switch): now \"%s\"\n      language_name    (library file defining natural language of game):\n                       now \"%s\"\n      charset_map      (file for character set mapping): now \"%s\"\n\n",
            TranscriptName, DebuggingName, LanguageName, CharsetMap);

        TranslateInFilename(0, newName, C.Strdup("rezrov"), 0, 1);
        Printf("Examples: 1. \"inform rezrov\"\n  the source code is read from \"%s\"\n",
            newName);
        ConvertFilenameFlag = TRUE;
        TranslateOutFilename(newName, C.Strdup("rezrov"));
        Printf("  and a story file is compiled to \"%s\".\n\n", newName);

        C.Sprintf(oldName, "demos%cplugh", FN_SEP);
        Printf("2. \"inform %s\"\n", oldName);
        TranslateInFilename(0, newName, oldName, 0, 1);
        Printf("  the source code is read from \"%s\"\n", newName);
        C.Sprintf(oldName, "demos%cplugh", FN_SEP);
        ConvertFilenameFlag = TRUE;
        TranslateOutFilename(newName, oldName);
        Printf("  and a story file is compiled to \"%s\".\n\n", newName);

        Printf("3. \"inform plover my_demo\"\n");
        TranslateInFilename(0, newName, C.Strdup("plover"), 0, 1);
        Printf("  the source code is read from \"%s\"\n", newName);
        ConvertFilenameFlag = FALSE;
        TranslateOutFilename(newName, C.Strdup("my_demo"));
        Printf("  and a story file is compiled to \"%s\".\n\n", newName);

        C.Strcpy(oldName, SourcePath);
        C.Sprintf(newName, "%cnew%cold%crecent%cold%cancient",
            FN_ALT, FN_ALT, FN_SEP, FN_ALT, FN_SEP);
        Printf("4. \"inform +source_path=%s zooge\"\n", newName);
        Printf(
"   Note that four alternative paths are given, the first being the empty\n   path-name (meaning: where you are now).  Inform looks for the source code\n   by trying these four places in turn, stopping when it finds anything:\n\n");

        SetPathValue(SourcePath, newName);
        x = 0;
        do
        {
            x = TranslateInFilename(x, newName, C.Strdup("zooge"), 0, 1);
            Printf("     \"%s\"\n", newName);
        } while (x != 0);
        C.Strcpy(SourcePath, oldName);
    }

    // ---- The compilation pass

    /// <summary>C: <c>static run_pass</c>.</summary>
    internal void RunPass()
    {
        LexerBeginPrepass();
        FilesBeginPrepass();
        LoadSourcefile(SourceName, 0);

        BeginPass();

        ParseProgram(CStr.Null);

        EnsureBuiltinGlobals();
        FindTheActions();
        IssueUnusedWarnings();
        CompileVeneer();

        LexerEndpass();

        IssueDebugSymbolWarnings();

        CloseAllSource();
        if (HashSwitch != 0 && HashPrintedSinceNewline != 0) Printf("\n");

        SortDictionary();
        if (GRAMMAR_META_FLAG != 0)
            SortActions();
        if (TrackUnusedRoutines != 0)
            LocateDeadFunctions();
        LocateDeadGrammarLines();
        ConstructStoryfile();
    }

    /// <summary>C: <c>int output_has_occurred</c>.</summary>
    internal int OutputHasOccurred;

    /// <summary>C: <c>static rennab</c>: the reverse of banner.</summary>
    internal void Rennab(float time_taken)
    {
        var t = NoWarnings + NoSuppressedWarnings;

        if (MemoutSwitch != 0) PrintMemoryUsage();

        if ((NoErrors + t) != 0)
        {
            Printf("Compiled with ");
            if (NoErrors > 0)
            {
                Printf("%d error%s", NoErrors, (NoErrors == 1) ? "" : "s");
                if (t > 0) Printf(" and ");
            }
            if (NoWarnings > 0)
                Printf("%d warning%s", t, (t == 1) ? "" : "s");
            if (NoSuppressedWarnings > 0)
            {
                if (NoWarnings > 0)
                    Printf(" (%d suppressed)", NoSuppressedWarnings);
                else
                    Printf("%d suppressed warning%s", NoSuppressedWarnings,
                        (NoSuppressedWarnings == 1) ? "" : "s");
            }
            if (t != 0 && ErrorwarningsSwitch != 0)
                Printf(" (treated as error%s)", (t == 1) ? "" : "s");
            if (OutputHasOccurred == FALSE) Printf(" (no output)");
            Printf("\n");
        }

        if (NoCompilerErrors > 0) PrintSorryMessage();

        if (StatisticsSwitch != 0)
        {
            /* Print the duration to a sensible number of decimal places.
               (We aim for three significant figures.) */
            if (time_taken >= 10.0)
                Printf("Completed in %.1f seconds\n", (double)time_taken);
            else if (time_taken >= 1.0)
                Printf("Completed in %.2f seconds\n", (double)time_taken);
            else
                Printf("Completed in %.3f seconds\n", (double)time_taken);
        }
    }

    // ---- The compiler abstracted to a routine

    /// <summary>C: <c>static compile</c>.</summary>
    internal int Compile(int number_of_files_specified, CStr file1, CStr file2)
    {
        int status;
        long timeStart, timeEnd;
        float duration;

        InCompilation = TRUE;

        if (ExecuteIclHeader(file1) != 0)
        {
            InCompilation = FALSE;
            return 1;
        }

        SetCompileVariables();

        if (DefineINFIXSwitch != 0 && GlulxMode != 0)
        {
            Printf("Infix (-X) facilities are not available in Glulx: disabling -X switch\n");
            DefineINFIXSwitch = FALSE;
        }

        timeStart = Time();

        NoCompilations++;

        C.Strcpy(SourceName, file1); ConvertFilenameFlag = TRUE;
        C.Strcpy(CodeName, file1);
        if (number_of_files_specified == 2)
        {
            C.Strcpy(CodeName, file2); ConvertFilenameFlag = FALSE;
        }

        InitVars();

        if (DebugfileSwitch != 0) BeginDebugFile();

        AllocateArrays();

        if (TranscriptSwitch != 0) OpenTranscriptFile(SourceName);

        RunPass();

        if (NoErrors == 0) { OutputFile(); OutputHasOccurred = TRUE; }
        else { OutputHasOccurred = FALSE; }

        if (TranscriptSwitch != 0)
        {
            WriteDictionaryToTranscript();
            CloseTranscriptFile();
        }

        if (DebugfileSwitch != 0)
        {
            EndDebugFile();
        }

        if (OptimiseSwitch != 0)
        {
            /* Pull out all_text so that it will not be freed. */
            ExtractAllText();
        }

        ReportSymbols(); // Quiddity's own

        FreeArrays();

        timeEnd = Time();
        duration = timeEnd - timeStart;

        Rennab(duration);

        if (OptimiseSwitch != 0)
        {
            OptimiseAbbreviations();
            AoFreeArrays();
        }

        InCompilation = FALSE;

        status = 0;
        if (NoErrors != 0)
            status = 1;
        if ((NoWarnings + NoSuppressedWarnings) != 0 && ErrorwarningsSwitch != 0)
            status = 1;
        return status;
    }

    // ---- The command line interpreter

    /// <summary>C: <c>static cli_print_help</c>.</summary>
    internal void CliPrintHelp(int help_level)
    {
        Printf(
"\nThis program is a compiler of Infocom format (also called \"Z-machine\")\nstory files, as well as \"Glulx\" story files:\nCopyright (c) Graham Nelson 1993 - 2025.\n\n");

        /* For people typing just "inform", a summary only: */
        if (help_level == 0)
        {
            Printf("Usage: \"inform [commands...] <file1> [<file2>]\"\n\n");

            Printf(
"<file1> is the Inform source file of the game to be compiled. <file2>,\nif given, overrides the filename Inform would normally use for the\ncompiled output.  Try \"inform -h1\" for file-naming conventions.\n\nOne or more words can be supplied as \"commands\". These may be:\n\n  -switches     a list of compiler switches, 1 or 2 letter\n                (see \"inform -h2\" for the full range)\n\n  +dir          set Include_Path to this directory\n  ++dir         add this directory to Include_Path\n  +PATH=dir     change the PATH to this directory\n  ++PATH=dir    add this directory to the PATH\n\n  $...          one of the following configuration commands:\n");

            Printf(
"     $list            list current settings\n     $?SETTING        explain briefly what SETTING is for\n     $SETTING=number  change SETTING to given number\n     $!TRACEOPT       set trace option TRACEOPT\n                      (or $!TRACEOPT=2, 3, etc for more tracing;\n                      $! by itself to list all trace options)\n     $#SYMBOL=number  define SYMBOL as a constant in the story\n\n");

            Printf(
"  (filename)    read in a list of commands (in the format above)\n                from this \"setup file\"\n\n");

            Printf("Alternate command-line formats for the above:\n  --help                 (this page)\n  --path PATH=dir        (set path)\n  --addpath PATH=dir     (add to path)\n  --list                 (list current settings)\n  --helpopt SETTING      (explain setting)\n  --opt SETTING=number   (change setting)\n  --helptrace            (list all trace options)\n  --trace TRACEOPT       (set trace option)\n  --trace TRACEOPT=num   (more tracing)\n  --define SYMBOL=number (define constant)\n  --config filename      (read setup file)\n\n");

            Printf("For example: \"inform -dexs curses\".\n\n");

            Printf(
"For fuller information, see the Inform Designer's Manual.\n");

            return;
        }

        /* The -h1 (filenaming) help information: */
        if (help_level == 1) { HelpOnFilenames(); return; }

        /* The -h2 (switches) help information: */
        Printf("Help on the full list of legal switch commands:\n\n  a   trace assembly-language\n  a2  trace assembly with hex dumps\n  c   more concise error messages\n  d   contract double spaces after full stops in text\n  d2  contract double spaces after exclamation and question marks, too\n  e   economy mode (slower): make use of declared abbreviations\n");

        Printf("  f   frequencies mode: show how useful abbreviations are\n  g   traces calls to all game functions\n  g2  traces calls to all game and library functions\n  g3  traces calls to all functions (including veneer)\n  h   print general help information\n  h1  print help information on filenames and path options\n  h2  print help information on switches (this page)\n");

        Printf("  i   ignore default switches set within the file\n  k   output debugging information to \"%s\"\n",
            DebuggingName);
        Printf("  q   keep quiet about obsolete usages\n  r   record all the text to \"%s\"\n  s   give statistics\n",
            TranscriptName);

        Printf("  u   work out most useful abbreviations (very very slowly)\n  v3  compile to version-3 (\"Standard\"/\"ZIP\") story file\n  v4  compile to version-4 (\"Plus\"/\"EZIP\") story file\n  v5  compile to version-5 (\"Advanced\"/\"XZIP\") story file: the default\n  v6  compile to version-6 (graphical/\"YZIP\") story file\n  v7  compile to version-7 (expanded \"Advanced\") story file\n  v8  compile to version-8 (expanded \"Advanced\") story file\n  w   disable warning messages\n  w2  treat warning messages as errors\n  x   print # for every 100 lines compiled\n  z   print memory map of the virtual machine\n\n");

        Printf("  B   use big memory model (for large V6/V7 files)\n  C0  text character set is plain ASCII only\n  Cu  text character set is UTF-8\n  Cn  text character set is ISO 8859-n (n = 1 to 9)\n      (1 to 4, Latin1 to Latin4; 5, Cyrillic; 6, Arabic;\n       7, Greek; 8, Hebrew; 9, Latin5.  Default is -C1.)\n");
        Printf("  D   insert \"Constant DEBUG;\" automatically\n");
        Printf("  E0  Archimedes-style error messages%s\n",
            (ErrorFormat == 0) ? " (current setting)" : "");
        Printf("  E1  Microsoft-style error messages%s\n",
            (ErrorFormat == 1) ? " (current setting)" : "");
        Printf("  E2  Macintosh MPW-style error messages%s\n",
            (ErrorFormat == 2) ? " (current setting)" : "");
        Printf("  G   compile a Glulx game file\n");
        Printf("  H   use Huffman encoding to compress Glulx strings\n");

        Printf("  S   compile strict error-checking at run-time (on by default)\n");
        Printf("  V   print the version and date of this program\n");
        Printf("  Wn  header extension table is at least n words (n = 3 to 99)\n");
        Printf("  X   compile with INFIX debugging facilities present\n");
        Printf("\n");
    }

    /// <summary>
    /// C: <c>switches</c>: <paramref name="cmode"/> is 0 if the switches list is from a
    /// "Switches" directive and 1 if from a "-switches" command-line or ICL list.
    /// </summary>
    internal void Switches(CStr p, int cmode)
    {
        int i, s = 1, state;

        if (cmode == 1)
        {
            if (p[0] != '-')
            {
                Printf("Ignoring second word which should be a -list of switches.\n");
                return;
            }
        }
        for (i = cmode; p[i] != 0; i += s, s = 1)
        {
            state = TRUE;
            if (p[i] == '~')
            {
                state = FALSE;
                i++;
            }
            switch ((char)p[i])
            {
                case 'a':
                    switch ((char)p[i + 1])
                    {
                        case '1': AsmTraceSetting = 1; s = 2; break;
                        case '2': AsmTraceSetting = 2; s = 2; break;
                        case '3': AsmTraceSetting = 3; s = 2; break;
                        case '4': AsmTraceSetting = 4; s = 2; break;
                        default: AsmTraceSetting = 1; break;
                    }
                    break;
                case 'c': ConciseSwitch = state; break;
                case 'd':
                    switch ((char)p[i + 1])
                    {
                        case '1': DoubleSpaceSetting = 1; s = 2; break;
                        case '2': DoubleSpaceSetting = 2; s = 2; break;
                        default: DoubleSpaceSetting = 1; break;
                    }
                    break;
                case 'e': EconomySwitch = state; break;
                case 'f': FrequenciesSetting = state != 0 ? 1 : 0; break;
                case 'g':
                    switch ((char)p[i + 1])
                    {
                        case '1': TraceFnsSetting = 1; s = 2; break;
                        case '2': TraceFnsSetting = 2; s = 2; break;
                        case '3': TraceFnsSetting = 3; s = 2; break;
                        default: TraceFnsSetting = 1; break;
                    }
                    break;
                case 'h':
                    switch ((char)p[i + 1])
                    {
                        case '1': CliPrintHelp(1); s = 2; break;
                        case '2': CliPrintHelp(2); s = 2; break;
                        case '0': s = 2; CliPrintHelp(0); break; /* Fall through */
                        default: CliPrintHelp(0); break;
                    }
                    break;
                case 'i': IgnoreSwitchesSwitch = state; break;
                case 'k':
                    if (cmode == 0)
                        Error("The switch '-k' can't be set with 'Switches'");
                    else
                        DebugfileSwitch = state;
                    break;
                case 'q': ObsoleteSwitch = state; break;
                case 'r':
                    if (cmode == 0)
                        Error("The switch '-r' can't be set with 'Switches'");
                    else
                        TranscriptSwitch = state;
                    break;
                case 's': StatisticsSwitch = state; break;
                case 'u':
                    if (cmode == 0)
                    {
                        Error("The switch '-u' can't be set with 'Switches'");
                        break;
                    }
                    OptimiseSwitch = state; break;
                case 'v':
                    if (GlulxMode != 0) { s = SelectGlulxVersion(p + i + 1) + 1; break; }
                    if ((cmode == 0) && (VersionSetSwitch != 0)) { s = 2; break; }
                    VersionSetSwitch = TRUE; s = 2;
                    switch ((char)p[i + 1])
                    {
                        case '3': SelectVersion(3); break;
                        case '4': SelectVersion(4); break;
                        case '5': SelectVersion(5); break;
                        case '6': SelectVersion(6); break;
                        case '7': SelectVersion(7); break;
                        case '8': SelectVersion(8); break;
                        default:
                            Printf("-v must be followed by 3 to 8\n");
                            VersionSetSwitch = 0; s = 1;
                            break;
                    }
                    if ((VersionNumber < 5) && (RECSSet == FALSE))
                        RuntimeErrorCheckingSwitch = FALSE;
                    break;
                case 'w':
                    if (p[i + 1] == '2')
                    {
                        s = 2;
                        ErrorwarningsSwitch = state;
                    }
                    else
                    {
                        NowarningsSwitch = state;
                    }
                    break;
                case 'x': HashSwitch = state; break;
                case 'z': MemoryMapSetting = state != 0 ? 1 : 0; break;
                case 'B': OddevenPackingSwitch = state; break;
                case 'C':
                    s = 2;
                    if (p[i + 1] == 'u')
                    {
                        CharacterSetUnicode = TRUE;
                        /* Leave the set_setting on Latin-1, because that
                           matches the first block of Unicode. */
                        CharacterSetSetting = 1;
                    }
                    else
                    {
                        /* p[i+1] is a signed char upstream */
                        CharacterSetSetting = (sbyte)p[i + 1] - '0';
                        if ((CharacterSetSetting < 0)
                            || (CharacterSetSetting > 9))
                        {
                            Printf("-C must be followed by 'u' or 0 to 9. Defaulting to ISO-8859-1.\n");
                            CharacterSetUnicode = FALSE;
                            CharacterSetSetting = 1;
                        }
                    }
                    if (cmode == 0) ChangeCharacterSet();
                    break;
                case 'D': DefineDEBUGSwitch = state; break;
                case 'E':
                    switch ((char)p[i + 1])
                    {
                        case '0': s = 2; ErrorFormat = 0; break;
                        case '1': s = 2; ErrorFormat = 1; break;
                        case '2': s = 2; ErrorFormat = 2; break;
                        default: ErrorFormat = 1; break;
                    }
                    break;
                case 'S':
                    RuntimeErrorCheckingSwitch = state;
                    RECSSet = TRUE; break;
                case 'G':
                    if (cmode == 0)
                        Error("The switch '-G' can't be set with 'Switches'");
                    else if (VersionSetSwitch != 0)
                        Error("The '-G' switch cannot follow the '-v' switch");
                    else
                        GlulxMode = state;
                    break;
                case 'H': CompressionSwitch = state; break;
                case 'V': throw new CExit(0);
                case 'W':
                    if ((p[i + 1] >= '0') && (p[i + 1] <= '9'))
                    {
                        s = 2; ZCODE_HEADER_EXT_WORDS = p[i + 1] - '0';
                        if ((p[i + 2] >= '0') && (p[i + 2] <= '9'))
                        {
                            s = 3; ZCODE_HEADER_EXT_WORDS *= 10;
                            ZCODE_HEADER_EXT_WORDS += p[i + 2] - '0';
                        }
                    }
                    break;
                case 'X': DefineINFIXSwitch = state; break;
                default:
                    Printf("Switch \"-%c\" unknown (try \"inform -h2\" for the list)\n", p[i]);
                    break;
            }
        }

        if (OptimiseSwitch != 0)
        {
            /* store_the_text is equivalent to optimise_switch; -u sets both. */
            StoreTheText = TRUE;
        }
    }

    /// <summary>C: <c>static is_icl_command</c>: whether the string looks like an ICL command.</summary>
    internal int IsIclCommand(CStr p)
    {
        if ((p[0] == '+') || (p[0] == '-') || (p[0] == '$')
            || ((p[0] == '(') && (p[C.Strlen(p) - 1] == ')'))) return TRUE;
        return FALSE;
    }

    /// <summary>C: <c>static icl_error</c>.</summary>
    internal void IclError(CStr filename, int line) =>
        Printf("Error in ICL file '%s', line %d:\n", filename, line);

    /// <summary>C: <c>static icl_header_error</c>.</summary>
    internal void IclHeaderError(CStr filename, int line) =>
        Printf("Error in ICL header of file '%s', line %d:\n", filename, line);

    /// <summary>C: <c>static is_icl_whitespace</c>.</summary>
    internal int IsIclWhitespace(byte ch) =>
        ((ch == ' ') || (ch == TAB_CHARACTER) || (ch == 10) || (ch == 13)) ? 1 : 0;

    /// <summary>
    /// C: <c>static copy_icl_word</c>: copies one token from 'from' to 'to', null-terminated,
    /// returning the number of chars in 'from' read past (possibly 0).
    /// </summary>
    internal int CopyIclWord(CStr from, CStr to, int max)
    {
        int i, j, quotedMode, truncated;

        i = 0; truncated = 0;
        while (IsIclWhitespace(from[i]) != 0) i++;

        if (from[i] == '!')
        {
            while (from[i] != 0) i++;
            to[0] = 0; return i;
        }

        for (quotedMode = FALSE, j = 0; ;)
        {
            if (from[i] == 0) break;
            if (from[i] == 10) break;
            if (from[i] == 13) break;
            if (from[i] == TAB_CHARACTER) break;
            if ((from[i] == ' ') && quotedMode == 0) break;
            if (from[i] == '\"') { quotedMode = quotedMode == 0 ? TRUE : FALSE; i++; }
            else to[j++] = from[i++];
            if (j == max)
            {
                j--;
                truncated = 1;
            }
        }
        to[j] = 0;
        if (truncated == 1)
            Printf("The following parameter has been truncated:\n%s\n", to);
        return i;
    }

    /// <summary>
    /// C: <c>static execute_icl_header</c>: opens a file and runs its initial lines of the
    /// "!% ..." form as ICL commands.
    /// </summary>
    internal int ExecuteIclHeader(CStr argname)
    {
        CFile? commandFile;
        var cliBuff = CStr.Alloc(CMD_BUF_SIZE);
        var fw = CStr.Alloc(CMD_BUF_SIZE);
        var line = 0;
        var errcount = 0;
        int i;
        var filename = CStr.Alloc(PATHLEN);
        var x = 0;

        do
        {
            x = TranslateInFilename(x, filename, argname, 0, 1);
            commandFile = Fopen(filename, "rb");
        } while ((commandFile is null) && (x != 0));

        if (commandFile is null)
        {
            /* Fail silently. The regular compiler will try to open the file
               again, and report the problem. */
            return 0;
        }

        while (!commandFile.Eof)
        {
            if (!Fgets(cliBuff, CMD_BUF_SIZE, commandFile)) break;
            line++;
            if (!(cliBuff[0] == '!' && cliBuff[1] == '%'))
                break;
            /* Right-strip whitespace and optionally one semicolon. */
            i = C.Strlen(cliBuff);
            while (i != 0 && IsIclWhitespace(cliBuff[i - 1]) != 0)
                i--;
            if (i != 0 && cliBuff[i - 1] == ';')
                i--;
            cliBuff[i] = 0;
            /* Look for the first ICL token, same as you'd find in an ICL file. */
            i = CopyIclWord(cliBuff + 2, fw, CMD_BUF_SIZE);
            if (IsIclCommand(fw) != 0)
            {
                ExecuteIclCommand(fw);
                CopyIclWord(cliBuff + 2 + i, fw, CMD_BUF_SIZE);
                if ((fw[0] != 0) && (fw[0] != '!'))
                {
                    IclHeaderError(filename, line);
                    errcount++;
                    Printf("expected comment or nothing but found '%s'\n", fw);
                }
            }
            else
            {
                if (fw[0] != 0)
                {
                    IclHeaderError(filename, line);
                    errcount++;
                    Printf("Expected command or comment but found '%s'\n", fw);
                }
            }
        }
        commandFile.Close();

        return (errcount == 0) ? 0 : 1;
    }

    /// <summary>C: <c>static run_icl_file</c>.</summary>
    internal void RunIclFile(CStr filename, CFile command_file)
    {
        var cliBuff = CStr.Alloc(CMD_BUF_SIZE);
        var fw = CStr.Alloc(CMD_BUF_SIZE);
        int i, x, line = 0;
        Printf("[Running ICL file '%s']\n", filename);

        while (!command_file.Eof)
        {
            if (!Fgets(cliBuff, CMD_BUF_SIZE, command_file)) break;
            line++;
            i = CopyIclWord(cliBuff, fw, CMD_BUF_SIZE);
            if (IsIclCommand(fw) != 0)
            {
                ExecuteIclCommand(fw);
                CopyIclWord(cliBuff + i, fw, CMD_BUF_SIZE);
                if ((fw[0] != 0) && (fw[0] != '!'))
                {
                    IclError(filename, line);
                    Printf("expected comment or nothing but found '%s'\n", fw);
                }
            }
            else
            {
                if (C.Strcmp(fw, "compile") == 0)
                {
                    var storyName = CStr.Alloc(PATHLEN);
                    var codeName = CStr.Alloc(PATHLEN);
                    i += CopyIclWord(cliBuff + i, storyName, PATHLEN);
                    i += CopyIclWord(cliBuff + i, codeName, PATHLEN);

                    if (codeName[0] != 0) x = 2;
                    else if (storyName[0] != 0) x = 1;
                    else x = 0;

                    switch (x)
                    {
                        case 0:
                            IclError(filename, line);
                            Printf("No filename given to 'compile'\n");
                            break;
                        case 1:
                            Printf("[Compiling <%s>]\n", storyName);
                            Compile(x, storyName, codeName);
                            break;
                        case 2:
                            Printf("[Compiling <%s> to <%s>]\n", storyName, codeName);
                            Compile(x, storyName, codeName);
                            CopyIclWord(cliBuff + i, fw, CMD_BUF_SIZE);
                            if (fw[0] != 0)
                            {
                                IclError(filename, line);
                                Printf("Expected comment or nothing but found '%s'\n", fw);
                            }
                            break;
                    }
                }
                else
                    if (fw[0] != 0)
                    {
                        IclError(filename, line);
                        Printf("Expected command or comment but found '%s'\n", fw);
                    }
            }
        }
    }

    /// <summary>
    /// C: <c>static execute_icl_command</c>: only called once the argument has been verified
    /// to be an ICL command.
    /// </summary>
    internal void ExecuteIclCommand(CStr p)
    {
        var filename = CStr.Alloc(PATHLEN);
        var cliBuff = CStr.Alloc(CMD_BUF_SIZE);
        CFile? commandFile;
        int optprec;
        int len;

        switch ((char)p[0])
        {
            case '+': SetPathCommand(p + 1); break;
            case '-': Switches(p, 1); break;
            case '$':
                optprec = InCompilation != 0 ? HEADCOM_OPTPREC : CMDLINE_OPTPREC;
                ExecuteDollarCommand(p + 1, optprec);
                break;
            case '(':
                len = C.Strlen(p);
                if (p[len - 1] != ')')
                {
                    Printf("Error in ICL: (command) missing closing paren\n");
                    break;
                }
                len -= 2; /* omit parens */
                if (len > CMD_BUF_SIZE - 1) len = CMD_BUF_SIZE - 1;
                C.Strncpy(cliBuff, p + 1, len);
                cliBuff[len] = 0;
                {
                    var x = 0;
                    do
                    {
                        x = TranslateIclFilename(x, filename, cliBuff);
                        commandFile = Fopen(filename, "r");
                    } while ((commandFile is null) && (x != 0));
                }
                if (commandFile is null)
                {
                    Printf("Error in ICL: Couldn't open command file '%s'\n", filename);
                    break;
                }
                RunIclFile(filename, commandFile);
                commandFile.Close();
                break;
        }
    }

    /// <summary>
    /// C: <c>static execute_dashdash_command</c>: converts a --command into the equivalent
    /// ICL command; returns TRUE if the following argument <paramref name="p2"/> was consumed.
    /// </summary>
    internal int ExecuteDashdashCommand(CStr p, CStr p2)
    {
        var cliBuff = CStr.Alloc(CMD_BUF_SIZE);
        var consumed2 = FALSE;

        if (C.Strcmp(p, "help") == 0)
        {
            C.Strcpy(cliBuff, "-h");
        }
        else if (C.Strcmp(p, "list") == 0)
        {
            C.Strcpy(cliBuff, "$LIST");
        }
        else if (C.Strcmp(p, "size") == 0)
        {
            consumed2 = TRUE;
            /* We accept these arguments even though they've been withdrawn. */
            if (!(!p2.IsNull && (Strcmpcis(p2, "HUGE") == 0 || Strcmpcis(p2, "LARGE") == 0 || Strcmpcis(p2, "SMALL") == 0)))
            {
                Printf("--size must be followed by \"huge\", \"large\", or \"small\"\n");
                return consumed2;
            }
            C.Snprintf(cliBuff, CMD_BUF_SIZE, "$%s", p2);
        }
        else if (C.Strcmp(p, "opt") == 0)
        {
            consumed2 = TRUE;
            if (p2.IsNull || C.Strchr(p2, '=').IsNull)
            {
                Printf("--opt must be followed by \"setting=number\"\n");
                return consumed2;
            }
            C.Snprintf(cliBuff, CMD_BUF_SIZE, "$%s", p2);
        }
        else if (C.Strcmp(p, "helpopt") == 0)
        {
            consumed2 = TRUE;
            if (p2.IsNull)
            {
                Printf("--helpopt must be followed by \"setting\"\n");
                return consumed2;
            }
            C.Snprintf(cliBuff, CMD_BUF_SIZE, "$?%s", p2);
        }
        else if (C.Strcmp(p, "define") == 0)
        {
            consumed2 = TRUE;
            if (p2.IsNull)
            {
                Printf("--define must be followed by \"symbol=number\"\n");
                return consumed2;
            }
            C.Snprintf(cliBuff, CMD_BUF_SIZE, "$#%s", p2);
        }
        else if (C.Strcmp(p, "path") == 0)
        {
            consumed2 = TRUE;
            if (p2.IsNull || C.Strchr(p2, '=').IsNull)
            {
                Printf("--path must be followed by \"name=path\"\n");
                return consumed2;
            }
            C.Snprintf(cliBuff, CMD_BUF_SIZE, "+%s", p2);
        }
        else if (C.Strcmp(p, "addpath") == 0)
        {
            consumed2 = TRUE;
            if (p2.IsNull || C.Strchr(p2, '=').IsNull)
            {
                Printf("--addpath must be followed by \"name=path\"\n");
                return consumed2;
            }
            C.Snprintf(cliBuff, CMD_BUF_SIZE, "++%s", p2);
        }
        else if (C.Strcmp(p, "config") == 0)
        {
            consumed2 = TRUE;
            if (p2.IsNull)
            {
                Printf("--config must be followed by \"file.icl\"\n");
                return consumed2;
            }
            C.Snprintf(cliBuff, CMD_BUF_SIZE, "(%s)", p2);
        }
        else if (C.Strcmp(p, "trace") == 0)
        {
            consumed2 = TRUE;
            if (p2.IsNull)
            {
                Printf("--trace must be followed by \"traceopt\" or \"traceopt=N\"\n");
                return consumed2;
            }
            C.Snprintf(cliBuff, CMD_BUF_SIZE, "$!%s", p2);
        }
        else if (C.Strcmp(p, "helptrace") == 0)
        {
            C.Strcpy(cliBuff, "$!");
        }
        else
        {
            Printf("Option \"--%s\" unknown (try \"inform -h\")\n", p);
            return FALSE;
        }

        ExecuteIclCommand(cliBuff);
        return consumed2;
    }

    // ---- Opening and closing banners

    /// <summary>C: <c>char banner_line[CMD_BUF_SIZE]</c>: the banner text, also used by files.c.</summary>
    internal CStr BannerLine = CStr.Alloc(CMD_BUF_SIZE);

    /// <summary>C: <c>static banner</c>.</summary>
    internal void Banner()
    {
        int len;
        C.Snprintf(BannerLine, CMD_BUF_SIZE, "Inform %d.%d%d",
            (VNUMBER / 100) % 10, (VNUMBER / 10) % 10, VNUMBER % 10);
        len = C.Strlen(BannerLine);
        C.Snprintf(BannerLine + len, CMD_BUF_SIZE - len, " for %s", MACHINE_STRING);
        len = C.Strlen(BannerLine);
        C.Snprintf(BannerLine + len, CMD_BUF_SIZE - len, " (%s)", RELEASE_DATE);

        Printf("%s\n", BannerLine);
    }

    // ---- Input from the outside world

    /// <summary>C: <c>static read_command_line</c>.</summary>
    internal void ReadCommandLine(int argc, CStr[] argv)
    {
        int i;
        if (argc == 1) Switches("-h", 1);

        for (i = 1, CliFilesSpecified = 0; i < argc; i++)
        {
            if (argv[i][0] == '-' && argv[i][1] == '-')
            {
                var nextarg = CStr.Null;
                int consumed2;
                if (i + 1 < argc) nextarg = argv[i + 1];
                consumed2 = ExecuteDashdashCommand(argv[i] + 2, nextarg);
                if (consumed2 != 0 && i + 1 < argc)
                {
                    i++;
                }
            }
            else if (IsIclCommand(argv[i]) != 0)
            {
                ExecuteIclCommand(argv[i]);
            }
            else
            {
                switch (++CliFilesSpecified)
                {
                    case 1: CliFile1 = argv[i]; break;
                    case 2: CliFile2 = argv[i]; break;
                    default:
                        Printf("Command line error: unknown parameter '%s'\n", argv[i]);
                        return;
                }
            }
        }
    }

    // ---- M A I N

    /// <summary>
    /// Runs the compiler as the <c>inform6</c> program would run with these command-line
    /// arguments (not including the program name), returning its exit code. Arguments are
    /// passed as the bytes of their UTF-8 encoding, as on Linux. Standard output is flushed
    /// before returning.
    /// </summary>
    public int Run(IReadOnlyList<string> args)
    {
        var argv = new CStr[args.Count + 1];
        argv[0] = CStr.Copy("inform6");
        for (var i = 0; i < args.Count; i++)
        {
            var bytes = Encoding.UTF8.GetBytes(args[i]);
            var b = new byte[bytes.Length + 1];
            bytes.CopyTo(b, 0);
            argv[i + 1] = new CStr(b);
        }
        int rcode;
        symbolsReported = false; // Quiddity's own
        try
        {
            rcode = Main(argv.Length, argv);
        }
        catch (CExit e)
        {
            rcode = e.Code;
            ReportSymbols(); // Quiddity's own: what was defined before a fatal error
        }
        finally
        {
            CloseOpenedFiles();
            Stdout.Flush();
            Stderr.Flush();
        }
        return rcode;
    }

    /// <summary>C: <c>main</c>.</summary>
    internal int Main(int argc, CStr[] argv)
    {
        var rcode = SubMain(argc, argv);
        return rcode;
    }

    /// <summary>C: <c>static sub_main</c>: starting up ICL with the command line.</summary>
    internal int SubMain(int argc, CStr[] argv)
    {
        int returnCode;

        Banner();

        PrepareCompilerOptions();
        SetDefaultPaths();
        ResetSwitchSettings(); SelectVersion(5);

        InCompilation = FALSE;
        NoCompilations = 0;
        CliFilesSpecified = 0;
        CliFile1 = "source"; CliFile2 = "output";

        ReadCommandLine(argc, argv);

        if (CliFilesSpecified > 0)
        {
            returnCode = Compile(CliFilesSpecified, CliFile1, CliFile2);

            if (returnCode != 0) return returnCode;
        }

        if (NoCompilations == 0)
            Printf("\n[No compilation requested]\n");
        if (NoCompilations > 1)
            Printf("[%d compilations completed]\n", NoCompilations);

        return 0;
    }
}
