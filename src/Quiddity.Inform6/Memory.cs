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
            Array.Copy(ML.Data, c, Math.Min(ML.Data.Length, ML.Count));
            MallocedBytes += ML.Itemsize * (ML.Count - oldcount);
            if (MemoutSwitch != 0)
                Printf("Increasing allocation from %ld to %ld bytes: array (%ld entries size %ld) for %s was (%p) now (%p)\n",
                    (long)ML.Itemsize * oldcount, (long)ML.Itemsize * ML.Count, (long)ML.Count, (long)ML.Itemsize, ML.Whatfor, ML.Data, c);
        }
        ML.Data = c;
        ML.Ext?.Invoke(ML.Data);
    }

    /// <summary>C: <c>static add_predefined_symbol</c>: <c>void (char *)</c></summary>
    internal void AddPredefinedSymbol(CStr command) => throw Seam.NotPorted("memory.c", "add_predefined_symbol");

    /// <summary>C: <c>static set_trace_option</c>: <c>void (char *)</c></summary>
    internal void SetTraceOption(CStr command) => throw Seam.NotPorted("memory.c", "set_trace_option");

    /// <summary>C: <c>execute_dollar_command</c>: <c>void (char *, int)</c></summary>
    internal void ExecuteDollarCommand(CStr command, int optprec) => throw Seam.NotPorted("memory.c", "execute_dollar_command");

    /// <summary>C: <c>print_memory_usage</c>: <c>void (void)</c></summary>
    internal void PrintMemoryUsage() => throw Seam.NotPorted("memory.c", "print_memory_usage");

    /// <summary>C: <c>init_memory_vars</c>: <c>void (void)</c></summary>
    internal void InitMemoryVars() => throw Seam.NotPorted("memory.c", "init_memory_vars");

    /// <summary>C: <c>memory_begin_pass</c>: <c>void (void)</c></summary>
    internal void MemoryBeginPass() => throw Seam.NotPorted("memory.c", "memory_begin_pass");

    /// <summary>C: <c>memory_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void MemoryAllocateArrays() => throw Seam.NotPorted("memory.c", "memory_allocate_arrays");

    /// <summary>C: <c>memory_free_arrays</c>: <c>void (void)</c></summary>
    internal void MemoryFreeArrays() => throw Seam.NotPorted("memory.c", "memory_free_arrays");

}
