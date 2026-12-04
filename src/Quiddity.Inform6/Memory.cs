// Ported from Inform 6.45: memory.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


using System.Diagnostics.CodeAnalysis;

namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>size_t malloced_bytes</c> (initialized)</summary>
    internal int MallocedBytes;

    /// <summary>C: <c>int HASH_TAB_SIZE</c></summary>
    internal int HASH_TAB_SIZE;

    /// <summary>C: <c>int MAX_ABBREVS</c></summary>
    internal int MAX_ABBREVS;

    /// <summary>C: <c>int MAX_DYNAMIC_STRINGS</c></summary>
    internal int MAX_DYNAMIC_STRINGS;

    /// <summary>C: <c>int MAX_LOCAL_VARIABLES</c></summary>
    internal int MAX_LOCAL_VARIABLES;

    /// <summary>C: <c>int DICT_WORD_SIZE</c></summary>
    internal int DICT_WORD_SIZE;

    /// <summary>C: <c>int DICT_CHAR_SIZE</c></summary>
    internal int DICT_CHAR_SIZE;

    /// <summary>C: <c>int DICT_WORD_BYTES</c></summary>
    internal int DICT_WORD_BYTES;

    /// <summary>C: <c>int GRAMMAR_META_FLAG</c></summary>
    internal int GRAMMAR_META_FLAG;

    /// <summary>C: <c>int ZCODE_HEADER_EXT_WORDS</c></summary>
    internal int ZCODE_HEADER_EXT_WORDS;

    /// <summary>C: <c>int ZCODE_HEADER_FLAGS_1_SET</c></summary>
    internal int ZCODE_HEADER_FLAGS_1_SET;

    /// <summary>C: <c>int ZCODE_HEADER_FLAGS_1_CLR</c></summary>
    internal int ZCODE_HEADER_FLAGS_1_CLR;

    /// <summary>C: <c>int ZCODE_HEADER_FLAGS_2_SET</c></summary>
    internal int ZCODE_HEADER_FLAGS_2_SET;

    /// <summary>C: <c>int ZCODE_HEADER_FLAGS_2_CLR</c></summary>
    internal int ZCODE_HEADER_FLAGS_2_CLR;

    /// <summary>C: <c>int ZCODE_HEADER_FLAGS_3</c></summary>
    internal int ZCODE_HEADER_FLAGS_3;

    /// <summary>C: <c>int ZCODE_FILE_END_PADDING</c></summary>
    internal int ZCODE_FILE_END_PADDING;

    /// <summary>C: <c>int ZCODE_LESS_DICT_DATA</c></summary>
    internal int ZCODE_LESS_DICT_DATA;

    /// <summary>C: <c>int ZCODE_MAX_INLINE_STRING</c></summary>
    internal int ZCODE_MAX_INLINE_STRING;

    /// <summary>C: <c>int ZCODE_COMPACT_GLOBALS</c></summary>
    internal int ZCODE_COMPACT_GLOBALS;

    /// <summary>C: <c>int NUM_ATTR_BYTES</c></summary>
    internal int NUM_ATTR_BYTES;

    /// <summary>C: <c>int GLULX_OBJECT_EXT_BYTES</c></summary>
    internal int GLULX_OBJECT_EXT_BYTES;

    /// <summary>C: <c>int32 MAX_STACK_SIZE</c></summary>
    internal int MAX_STACK_SIZE;

    /// <summary>C: <c>int32 MEMORY_MAP_EXTENSION</c></summary>
    internal int MEMORY_MAP_EXTENSION;

    /// <summary>C: <c>int WARN_UNUSED_ROUTINES</c></summary>
    internal int WARN_UNUSED_ROUTINES;

    /// <summary>C: <c>int OMIT_UNUSED_ROUTINES</c></summary>
    internal int OMIT_UNUSED_ROUTINES;

    /// <summary>C: <c>int STRIP_UNREACHABLE_LABELS</c></summary>
    internal int STRIP_UNREACHABLE_LABELS;

    /// <summary>C: <c>int OMIT_SYMBOL_TABLE</c></summary>
    internal int OMIT_SYMBOL_TABLE;

    /// <summary>C: <c>int DICT_IMPLICIT_SINGULAR</c></summary>
    internal int DICT_IMPLICIT_SINGULAR;

    /// <summary>C: <c>int DICT_TRUNCATE_FLAG</c></summary>
    internal int DICT_TRUNCATE_FLAG;

    /// <summary>C: <c>int LONG_DICT_FLAG_BUG</c></summary>
    internal int LONG_DICT_FLAG_BUG;

    /// <summary>C: <c>int TRANSCRIPT_FORMAT</c></summary>
    internal int TRANSCRIPT_FORMAT;

    // The allocation functions take, besides upstream's sizes in bytes (which feed
    // malloced_bytes and the -m report), the number of elements of the array made.
    // Upstream's pointer-to-pointer arguments become ref parameters.

    /// <summary>C: <c>my_malloc</c>: a buffer of <paramref name="size"/> bytes.</summary>
    internal CStr MyMalloc(int size, CStr whatfor)
    {
        if (size == 0) return CStr.Null;
        var c = CStr.Alloc(size);
        MallocedBytes += size;
        if (MemoutSwitch != 0)
            Printf("Allocating %ld bytes for %s at (%p)\n", (long)size, whatfor, c.Bytes);
        return c;
    }

    /// <summary>C: <c>my_malloc</c> of <paramref name="count"/> elements making <paramref name="size"/> bytes.</summary>
    internal T[]? MyMalloc<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(int size, int count, CStr whatfor)
    {
        if (size == 0) return null;
        var c = NewArray<T>(count);
        MallocedBytes += size;
        if (MemoutSwitch != 0)
            Printf("Allocating %ld bytes for %s at (%p)\n", (long)size, whatfor, c);
        return c;
    }

    /// <summary>C: <c>my_realloc</c>: <paramref name="count"/> is the new number of elements.</summary>
    internal void MyRealloc<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(ref T[]? pointer, int oldsize, int size, int count, CStr whatfor)
    {
        if (size == 0)
        {
            MyFree(ref pointer, whatfor);
            return;
        }
        var c = Grow(pointer, count);
        MallocedBytes += size - oldsize;
        if (MemoutSwitch != 0)
            Printf("Increasing allocation from %ld to %ld bytes for %s was (%p) now (%p)\n",
                (long)oldsize, (long)size, whatfor, pointer, c);
        pointer = c;
    }

    /// <summary>C: <c>my_realloc</c> of a byte buffer.</summary>
    internal void MyRealloc(ref CStr pointer, int oldsize, int size, CStr whatfor)
    {
        var a = pointer.Bytes;
        MyRealloc(ref a, oldsize, size, size, whatfor);
        pointer = new CStr(a);
    }

    /// <summary>C: <c>my_calloc</c>: <paramref name="howmany"/> zeroed elements of <paramref name="size"/> bytes.</summary>
    internal T[]? MyCalloc<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(int size, int howmany, CStr whatfor)
    {
        if (size * howmany == 0) return null;
        var c = NewArray<T>(howmany);
        MallocedBytes += size * howmany;
        if (MemoutSwitch != 0)
            Printf("Allocating %ld bytes: array (%ld entries size %ld) for %s at (%p)\n",
                (long)size * howmany, (long)howmany, (long)size, whatfor, c);
        return c;
    }

    /// <summary>C: <c>my_recalloc</c>.</summary>
    internal void MyRecalloc<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(ref T[]? pointer, int size, int oldhowmany, int howmany, CStr whatfor)
    {
        if (size * howmany == 0)
        {
            MyFree(ref pointer, whatfor);
            return;
        }
        var c = Grow(pointer, howmany);
        MallocedBytes += size * (howmany - oldhowmany);
        if (MemoutSwitch != 0)
            Printf("Increasing allocation from %ld to %ld bytes: array (%ld entries size %ld) for %s was (%p) now (%p)\n",
                (long)size * oldhowmany, (long)size * howmany, (long)howmany, (long)size, whatfor, pointer, c);
        pointer = c;
    }

    /// <summary>C: <c>my_free</c>.</summary>
    internal void MyFree<T>(ref T[]? pointer, CStr whatitwas)
    {
        if (pointer is not null)
        {
            if (MemoutSwitch != 0)
                Printf("Freeing memory for %s at (%p)\n", whatitwas, pointer);
            pointer = null;
        }
    }

    /// <summary>C: <c>my_free</c> of a byte buffer.</summary>
    internal void MyFree(ref CStr pointer, CStr whatitwas)
    {
        var a = pointer.Bytes;
        MyFree(ref a, whatitwas);
        pointer = CStr.Null;
    }

    private static T[] Grow<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(T[]? old, int count)
    {
        var c = NewArray<T>(count);
        if (old is not null) Array.Copy(old, c, Math.Min(old.Length, count));
        return c;
    }

    /// <summary>
    /// C: <c>initialise_memory_list</c>. <paramref name="extpointer"/> sets the field the list
    /// keeps in step (upstream's <c>void **</c>), or is null.
    /// </summary>
    internal void InitialiseMemoryList<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(MemoryList ML, int itemsize, int initalloc, Action<T[]?>? extpointer, CStr whatfor)
    {
        ML.Whatfor = whatfor;
        ML.Itemsize = itemsize;
        ML.Count = 0;
        ML.Data = null;
        ML.Ext = extpointer is null ? null : a => extpointer((T[]?)a);
        ML.Make = n => NewArray<T>(n);
        if (initalloc != 0)
        {
            ML.Count = initalloc;
            ML.Data = MyCalloc<T>(ML.Itemsize, ML.Count, ML.Whatfor);
            if (ML.Data is null) return;
        }
        ML.Ext?.Invoke(ML.Data);
    }

    /// <summary>C: <c>deallocate_memory_list</c>.</summary>
    internal void DeallocateMemoryList(MemoryList ML)
    {
        ML.Itemsize = 0;
        ML.Count = 0;
        if (ML.Data is not null)
        {
            if (MemoutSwitch != 0)
                Printf("Freeing memory for %s at (%p)\n", ML.Whatfor, ML.Data);
            ML.Data = null;
        }
        ML.Ext?.Invoke(null);
        ML.Ext = null;
    }

    /// <summary>C: <c>ensure_memory_list_available</c>.</summary>
    internal void EnsureMemoryListAvailable(MemoryList ML, int count)
    {
        if (ML.Itemsize == 0)
        {
            CompilerError("memory: attempt to access uninitialized memory_list");
            return;
        }
        if (ML.Count >= count) return;
        var oldcount = ML.Count;
        ML.Count = 2 * count + 8;
        var c = ML.Make!(ML.Count);
        if (ML.Data is null)
        {
            MallocedBytes += ML.Itemsize * ML.Count;
            if (MemoutSwitch != 0)
                Printf("Allocating %ld bytes: array (%ld entries size %ld) for %s at (%p)\n",
                    (long)ML.Itemsize * ML.Count, (long)ML.Count, (long)ML.Itemsize, ML.Whatfor, c);
        }
        else
        {
            Array.Copy(ML.Data, c, Math.Min(ML.Data.Length, c.Length));
            MallocedBytes += ML.Itemsize * (ML.Count - oldcount);
            if (MemoutSwitch != 0)
                Printf("Increasing allocation from %ld to %ld bytes: array (%ld entries size %ld) for %s was (%p) now (%p)\n",
                    (long)ML.Itemsize * oldcount, (long)ML.Itemsize * ML.Count, (long)ML.Count, (long)ML.Itemsize, ML.Whatfor, ML.Data, c);
        }
        ML.Data = c;
        ML.Ext?.Invoke(ML.Data);
    }

    // ---- Memory control from the command line

    /// <summary>C: <c>static add_predefined_symbol</c></summary>
    internal void AddPredefinedSymbol(CStr command)
    {
        int ix;
        var value = 0;
        var valpos = CStr.Null;

        for (ix = 0; command[ix] != 0; ix++)
        {
            if (command[ix] == '=')
            {
                valpos = command + (ix + 1);
                command[ix] = 0;
                break;
            }
        }

        for (ix = 0; command[ix] != 0; ix++)
        {
            if ((ix == 0 && C.Isdigit(command[ix]))
                || !(C.Isalnum(command[ix]) || command[ix] == '_'))
            {
                Printf("Attempt to define invalid symbol: %s\n", command);
                return;
            }
        }

        if (!valpos.IsNull)
        {
            if (ParseNumericSetting(valpos, command, ref value) == 0) return;
        }

        AddConfigSymbolDefinition(command, value);
    }

    /// <summary>C: <c>static set_trace_option</c></summary>
    internal void SetTraceOption(CStr command)
    {
        CStr cx;
        int value;

        // Parse options of the form STRING or STRING=NUM. (The $! has already been
        // eaten.) If the string is null or empty, show help.
        if (command.IsNull || command[0] == 0)
        {
            Printf("The full list of trace options:\n\n");
            Printf("  ACTIONS: show all actions\n");
            Printf("    ACTIONS=2: also list them as they are defined\n");
            Printf("  ASM: trace assembly (same as -a)\n");
            Printf("    ASM=2: also show hex dumps\n");
            Printf("    ASM=3: also show branch optimization info\n");
            Printf("    ASM=4: more verbose branch info\n");
            Printf("  BPATCH: show backpatch results\n");
            Printf("    BPATCH=2: also show markers added\n");
            Printf("  DICT: display the dictionary table\n");
            Printf("    DICT=2: also the byte encoding of entries\n");
            Printf("  EXPR: show expression trees\n");
            Printf("    EXPR=2: more verbose\n");
            Printf("    EXPR=3: even more verbose\n");
            Printf("  FILES: show files opened\n");
            Printf("  FINDABBREVS: show selection decisions during abbreviation optimization\n    (only meaningful with -u)\n");
            Printf("    FINDABBREVS=2: also show three-letter-block decisions\n");
            Printf("  FREQ: show how efficient abbreviations were (same as -f)\n    (only meaningful with -e)\n");
            Printf("  MAP: print memory map of the virtual machine (same as -z)\n");
            Printf("    MAP=2: also show percentage of VM that each segment occupies\n");
            Printf("    MAP=3: also show number of bytes that each segment occupies\n");
            Printf("  MEM: show internal memory allocations\n");
            Printf("  OBJECTS: display the object table\n");
            Printf("  PROPS: show attributes and properties defined\n");
            Printf("  RUNTIME: show game function calls at runtime (same as -g)\n");
            Printf("    RUNTIME=2: also show library calls (not supported in Glulx)\n");
            Printf("    RUNTIME=3: also show veneer calls (not supported in Glulx)\n");
            Printf("  STATS: give compilation statistics (same as -s)\n");
            Printf("  SYMBOLS: display the symbol table\n");
            Printf("    SYMBOLS=2: also show compiler-defined symbols\n");
            Printf("  SYMDEF: show when symbols are noticed and defined\n");
            Printf("  TOKENS: show token lexing\n");
            Printf("    TOKENS=2: also show token types\n");
            Printf("    TOKENS=3: also show lexical context\n");
            Printf("  VERBS: display the verb grammar table\n");
            Printf("  UNICODE: display the Z-machine Unicode translation table\n");
            return;
        }

        for (cx = command; cx[0] != 0 && cx[0] != '='; cx++)
        {
            if (!(cx[0] >= 'A' && cx[0] <= 'Z'))
            {
                Printf("Invalid $! trace command \"%s\"\n", command);
                return;
            }
        }

        value = 1;
        if (cx[0] == '=')
        {
            value = unchecked((int)C.Strtol(cx + 1, out var ex, 10));
            if (ex == cx + 1 || ex[0] != 0 || value < 0)
            {
                Printf("Bad numerical setting in $! trace command \"%s\"\n", command);
                return;
            }
            cx[0] = 0;
        }

        // We accept some reasonable synonyms, including plausible singular/plural confusion.
        if (C.Strcmp(command, "ASSEMBLY") == 0 || C.Strcmp(command, "ASM") == 0)
            AsmTraceSetting = value;
        else if (C.Strcmp(command, "ACTION") == 0 || C.Strcmp(command, "ACTIONS") == 0)
            PrintactionsSwitch = value;
        else if (C.Strcmp(command, "BPATCH") == 0 || C.Strcmp(command, "BACKPATCH") == 0)
            BpatchTraceSetting = value;
        else if (C.Strcmp(command, "DICTIONARY") == 0 || C.Strcmp(command, "DICT") == 0)
            ListDictSetting = value;
        else if (C.Strcmp(command, "EXPR") == 0 || C.Strcmp(command, "EXPRESSION") == 0 || C.Strcmp(command, "EXPRESSIONS") == 0)
            ExprTraceSetting = value;
        else if (C.Strcmp(command, "FILE") == 0 || C.Strcmp(command, "FILES") == 0)
            FilesTraceSetting = value;
        else if (C.Strcmp(command, "FINDABBREV") == 0 || C.Strcmp(command, "FINDABBREVS") == 0)
            OptabbrevsTraceSetting = value;
        else if (C.Strcmp(command, "FREQUENCY") == 0 || C.Strcmp(command, "FREQUENCIES") == 0 || C.Strcmp(command, "FREQ") == 0)
            FrequenciesSetting = value;
        else if (C.Strcmp(command, "MAP") == 0)
            MemoryMapSetting = value;
        else if (C.Strcmp(command, "MEM") == 0 || C.Strcmp(command, "MEMORY") == 0)
            MemoutSwitch = value;
        else if (C.Strcmp(command, "OBJECTS") == 0 || C.Strcmp(command, "OBJECT") == 0 || C.Strcmp(command, "OBJS") == 0 || C.Strcmp(command, "OBJ") == 0)
            ListObjectsSetting = value;
        else if (C.Strcmp(command, "PROP") == 0 || C.Strcmp(command, "PROPERTY") == 0 || C.Strcmp(command, "PROPS") == 0 || C.Strcmp(command, "PROPERTIES") == 0)
            PrintpropsSwitch = value;
        else if (C.Strcmp(command, "RUNTIME") == 0)
            TraceFnsSetting = value;
        else if (C.Strcmp(command, "STATISTICS") == 0 || C.Strcmp(command, "STATS") == 0 || C.Strcmp(command, "STAT") == 0)
            StatisticsSwitch = value;
        else if (C.Strcmp(command, "SYMBOLS") == 0 || C.Strcmp(command, "SYMBOL") == 0)
            ListSymbolsSetting = value;
        else if (C.Strcmp(command, "SYMDEF") == 0 || C.Strcmp(command, "SYMBOLDEF") == 0)
            SymdefTraceSetting = value;
        else if (C.Strcmp(command, "TOKEN") == 0 || C.Strcmp(command, "TOKENS") == 0)
            TokensTraceSetting = value;
        else if (C.Strcmp(command, "VERBS") == 0 || C.Strcmp(command, "VERB") == 0)
            ListVerbsSetting = value;
        else if (C.Strcmp(command, "UNICODE") == 0)
            ListUnicodeSetting = value;
        else
            Printf("Unrecognized $! trace command \"%s\"\n", command);
    }

    /// <summary>
    /// C: <c>execute_dollar_command</c>. Handles a dollar-sign command option: $LIST,
    /// $FOO=VAL, and so on, from the command line, an ICL file, or a header comment
    /// (optprec distinguishes HEADCOM_OPTPREC from CMDLINE_OPTPREC).
    /// </summary>
    internal void ExecuteDollarCommand(CStr command, int optprec)
    {
        int i, k;

        // Upper-case the command, or the part of the command up to the equal sign.
        for (k = 0; command[k] != 0 && command[k] != '='; k++)
        {
            if (C.Islower(command[k]))
                command[k] = (byte)C.Toupper(command[k]);
        }

        if (command[0] == '?') { ExplainCompilerOption(command + 1); return; }
        if (command[0] == '#') { AddPredefinedSymbol(command + 1); return; }
        if (command[0] == '!') { SetTraceOption(command + 1); return; }

        if (C.Strcmp(command, "HUGE") == 0
            || C.Strcmp(command, "LARGE") == 0
            || C.Strcmp(command, "SMALL") == 0)
        {
            if (NowarningsSwitch == 0)
                Printf("The Inform 6 memory size commands (\"SMALL, LARGE, HUGE\") are no longer needed and has been withdrawn.\n");
            return;
        }

        if (C.Strcmp(command, "LIST") == 0)
        {
            ListCompilerOptions();
            return;
        }

        for (i = 0; command[i] != 0; i++)
        {
            if (command[i] == '=')
            {
                command[i] = 0;
                SetCompilerOption(command, command + i + 1, optprec);
                return;
            }
        }
        Printf("No such $ command as \"%s\"\n", command);
    }

    /// <summary>C: <c>print_memory_usage</c></summary>
    internal void PrintMemoryUsage()
    {
        Printf("Properties table used %d\n", PropertiesTableSize);
        Printf("Allocated a total of %ld bytes of memory\n", (long)MallocedBytes);
    }

    // ---- Data structure management routines

    /// <summary>C: <c>init_memory_vars</c></summary>
    internal void InitMemoryVars() => MallocedBytes = 0;

    /// <summary>C: <c>memory_begin_pass</c></summary>
    internal void MemoryBeginPass() { }

    /// <summary>C: <c>memory_allocate_arrays</c></summary>
    internal void MemoryAllocateArrays() { }

    /// <summary>C: <c>memory_free_arrays</c></summary>
    internal void MemoryFreeArrays() { }
}
