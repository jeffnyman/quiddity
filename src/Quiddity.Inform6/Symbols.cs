// Ported from Inform 6.45: symbols.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    // "symbols" : The symbols table; creating stock of reserved words.
    //
    // Each symbol has an index n in the array symbols[], whose entry holds its
    // value, backpatch marker, flags (?_SFLAGS), type (?_T), name (in the case
    // form it was created with), the source line where it was first assigned, and
    // the forward link in the symbol hash table. When generating a debug file (-k),
    // symbol_debug_info[] holds the debug-file positions to backpatch. Comparison
    // is case insensitive. Local variable names are not entered into this table.

    /// <summary>C: <c>int no_symbols</c>: total number of symbols defined</summary>
    internal int NoSymbols;

    /// <summary>C: <c>int no_named_constants</c>: copied into story file</summary>
    internal int NoNamedConstants;

    /// <summary>C: <c>symbolinfo * symbols</c>: allocated up to no_symbols</summary>
    internal Symbolinfo[] Symbols = null!;

    /// <summary>C: <c>static memory_list symbols_memlist</c></summary>
    internal MemoryList SymbolsMemlist = new();

    /// <summary>C: <c>symboldebuginfo * symbol_debug_info</c>: allocated up to no_symbols</summary>
    internal Symboldebuginfo[] SymbolDebugInfo = null!;

    /// <summary>C: <c>static memory_list symbol_debug_info_memlist</c></summary>
    internal MemoryList SymbolDebugInfoMemlist = new();

    /// <summary>C: <c>static char * temp_symbol_buf</c>: used in write_the_identifier_names()</summary>
    internal CStr TempSymbolBuf;

    /// <summary>C: <c>static memory_list temp_symbol_buf_memlist</c></summary>
    internal MemoryList TempSymbolBufMemlist = new();

    // Memory to hold the text of symbol names: allocated as needed in chunks of
    // size SYMBOLS_CHUNK_SIZE (or larger, if needed for an enormous symbol).

    private const int SYMBOLS_CHUNK_SIZE = 4096;

    /// <summary>C: <c>static char * symbols_free_space</c>: next byte free to hold new names</summary>
    internal CStr SymbolsFreeSpace;

    /// <summary>C: <c>static char * symbols_ceiling</c>: the end of the current allocation for names</summary>
    internal CStr SymbolsCeiling;

    /// <summary>C: <c>static char ** symbol_name_space_chunks</c></summary>
    internal CStr[] SymbolNameSpaceChunks = null!;

    /// <summary>C: <c>static int no_symbol_name_space_chunks</c></summary>
    internal int NoSymbolNameSpaceChunks;

    /// <summary>C: <c>static memory_list symbol_name_space_chunks_memlist</c></summary>
    internal MemoryList SymbolNameSpaceChunksMemlist = new();

    // Symbol replacements (used by the "Replace X Y" directive).

    /// <summary>C: <c>static value_pair_t * symbol_replacements</c></summary>
    internal ValuePair[]? SymbolReplacements;

    /// <summary>C: <c>static int symbol_replacements_count</c></summary>
    internal int SymbolReplacementsCount;

    /// <summary>C: <c>static int symbol_replacements_size</c>: calloced size</summary>
    internal int SymbolReplacementsSize;

    // Symbol definitions requested at compile time. These are set up at
    // command-line parse time, not in init_symbols_vars(), and not cleaned up by
    // symbols_free_arrays().

    /// <summary>C: <c>static keyvalue_pair_t * symbol_definitions</c></summary>
    internal KeyvaluePair[]? SymbolDefinitions;

    /// <summary>C: <c>static int symbol_definitions_count</c></summary>
    internal int SymbolDefinitionsCount;

    /// <summary>C: <c>static int symbol_definitions_size</c>: calloced size</summary>
    internal int SymbolDefinitionsSize;

    // sizeof of the types local to symbols.c, in the reference build.
    private const int SizeofValuePair = 8, SizeofKeyvaluePair = 16, SizeofDfFunction = 88, SizeofDfReference = 24;

    // The symbols table is "hash-coded" into a disjoint union of linked lists:
    // each list contains, in alphabetical order, all the symbols which share the
    // same hash code (0 to HASH_TAB_SIZE-1); start_of_list[h] gives the first
    // symbol with hash code h, or -1.

    /// <summary>C: <c>static int32 * start_of_list</c>: allocated array of size HASH_TAB_SIZE</summary>
    internal int[] StartOfList = null!;

    /// <summary>C: <c>static init_symbol_banks</c></summary>
    internal void InitSymbolBanks()
    {
        int i;
        for (i = 0; i < HASH_TAB_SIZE; i++) StartOfList[i] = -1;
    }

    // The hash coding is quite standard; the variable hashcode is expected to
    // overflow a good deal. 30011 is prime.

    /// <summary>
    /// C: <c>int case_conversion_grid[128]</c>. Upstream indexes it with any byte; the
    /// entries from 128 on (outside the array in C) only feed the hash code, whose value
    /// never reaches the output, so here they map each byte to itself.
    /// </summary>
    internal int[] CaseConversionGrid = new int[256];

    /// <summary>C: <c>static make_case_conversion_grid</c></summary>
    internal void MakeCaseConversionGrid()
    {
        // Assumes that A to Z are contiguous in the host OS character set.
        int i;
        for (i = 0; i < 256; i++) CaseConversionGrid[i] = i;
        for (i = 0; i < 26; i++) CaseConversionGrid['A' + i] = 'a' + i;
    }

    /// <summary>C: <c>hash_code_from_string</c></summary>
    internal int HashCodeFromString(CStr p)
    {
        uint hashcode = 0;
        for (; p[0] != 0; p++) hashcode = unchecked(hashcode * 30011 + (uint)CaseConversionGrid[p[0]]);
        return (int)(hashcode % (uint)HASH_TAB_SIZE);
    }

    /// <summary>C: <c>strcmpcis</c>: case insensitive strcmp (on signed chars, as upstream's are)</summary>
    internal int Strcmpcis(CStr p, CStr q)
    {
        int i, j, pc, qc;
        for (i = 0; p[i] != 0; i++)
        {
            pc = (sbyte)p[i]; if (C.Isupper(pc)) pc = C.Tolower(pc);
            qc = (sbyte)q[i]; if (C.Isupper(qc)) qc = C.Tolower(qc);
            j = pc - qc;
            if (j != 0) return j;
        }
        qc = (sbyte)q[i]; if (C.Isupper(qc)) qc = C.Tolower(qc);
        return -qc;
    }

    /// <summary>C: <c>add_config_symbol_definition</c></summary>
    internal void AddConfigSymbolDefinition(CStr symbol, int value)
    {
        CStr str;

        if (SymbolDefinitionsCount == SymbolDefinitionsSize)
        {
            var oldsize = SymbolDefinitionsSize;
            if (SymbolDefinitionsSize == 0)
                SymbolDefinitionsSize = 4;
            else
                SymbolDefinitionsSize *= 2;
            MyRecalloc(ref SymbolDefinitions, SizeofKeyvaluePair, oldsize, SymbolDefinitionsSize, "symbol definition table");
        }

        str = MyMalloc(C.Strlen(symbol) + 1, "symbol name");
        C.Strcpy(str, symbol);

        SymbolDefinitions![SymbolDefinitionsCount].Symbol = str;
        SymbolDefinitions[SymbolDefinitionsCount].Value = value;
        SymbolDefinitionsCount++;
    }

    // ---- Symbol finding, creating, and removing.

    /// <summary>C: <c>get_symbol_index</c></summary>
    internal int GetSymbolIndex(CStr p)
    {
        // Return the index in the symbols array of symbol "p", or -1 if it isn't
        // there. Does not create a new symbol or mark the symbol as used.
        int new_entry, @this;
        CStr r;
        var hashcode = HashCodeFromString(p);

        @this = StartOfList[hashcode];

        do
        {
            if (@this == -1) break;

            r = Symbols[@this].Name;
            new_entry = Strcmpcis(r, p);
            if (new_entry == 0) return @this;
            if (new_entry > 0) break;

            @this = Symbols[@this].NextEntry;
        } while (@this != -1);

        return -1;
    }

    /// <summary>C: <c>symbol_index(p, hashcode, NULL)</c></summary>
    internal int SymbolIndex(CStr p, int hashcode)
    {
        var created = 0;
        return SymbolIndex(p, hashcode, ref created, false);
    }

    /// <summary>C: <c>symbol_index</c></summary>
    internal int SymbolIndex(CStr p, int hashcode, ref int created) => SymbolIndex(p, hashcode, ref created, true);

    private int SymbolIndex(CStr p, int hashcode, ref int created, bool wantCreated)
    {
        // Return the index in the symbols array of symbol "p", creating a new symbol
        // with that name if it isn't already there. This always returns a valid
        // symbol index. The optional created argument receives TRUE if the symbol
        // was newly created. Pass in the hashcode of p if you know it, or -1 if you
        // don't. New symbols are created with flag UNKNOWN_SFLAG, value 0x100 and
        // type CONSTANT_T. The string "p" is undamaged.
        int new_entry, @this, last;
        CStr r;
        int len;

        if (hashcode == -1) hashcode = HashCodeFromString(p);

        @this = StartOfList[hashcode]; last = -1;

        do
        {
            if (@this == -1) break;

            r = Symbols[@this].Name;
            new_entry = Strcmpcis(r, p);
            if (new_entry == 0)
            {
                if (TrackUnusedRoutines != 0)
                    DfNoteFunctionSymbol(@this);
                if (wantCreated) created = FALSE;
                return @this;
            }
            if (new_entry > 0) break;

            last = @this;
            @this = Symbols[@this].NextEntry;
        } while (@this != -1);

        if (SymdefTraceSetting != 0)
            Printf("%s: Encountered symbol %d '%s'\n", CurrentLocationText(), NoSymbols, p);

        EnsureMemoryListAvailable(SymbolsMemlist, NoSymbols + 1);
        if (DebugfileSwitch != 0)
            EnsureMemoryListAvailable(SymbolDebugInfoMemlist, NoSymbols + 1);

        if (last == -1)
        {
            Symbols[NoSymbols].NextEntry = StartOfList[hashcode];
            StartOfList[hashcode] = NoSymbols;
        }
        else
        {
            Symbols[NoSymbols].NextEntry = @this;
            Symbols[last].NextEntry = NoSymbols;
        }

        len = C.Strlen(p);
        if (SymbolsFreeSpace.IsNull || SymbolsFreeSpace + len + 1 >= SymbolsCeiling)
        {
            // Allocate a new chunk whose size is big enough for the current symbol,
            // or SYMBOLS_CHUNK_SIZE, whichever is greater.
            var chunklen = SYMBOLS_CHUNK_SIZE;
            if (chunklen < len + 1)
                chunklen = len + 1;
            SymbolsFreeSpace = MyMalloc(chunklen, "symbol names chunk");
            SymbolsCeiling = SymbolsFreeSpace + chunklen;
            EnsureMemoryListAvailable(SymbolNameSpaceChunksMemlist, NoSymbolNameSpaceChunks + 1);
            SymbolNameSpaceChunks[NoSymbolNameSpaceChunks++] = SymbolsFreeSpace;
        }

        C.Strcpy(SymbolsFreeSpace, p);
        Symbols[NoSymbols].Name = SymbolsFreeSpace;
        SymbolsFreeSpace += len + 1;

        Symbols[NoSymbols].Value = 0x100; // ###-wrong? Would this fix the unbound-symbol-causes-asm-error?
        Symbols[NoSymbols].Flags = UNKNOWN_SFLAG;
        Symbols[NoSymbols].Marker = 0;
        Symbols[NoSymbols].Type = CONSTANT_T;
        Symbols[NoSymbols].Line = GetBriefLocation(ref ErrorReport);
        if (DebugfileSwitch != 0)
        {
            NullifyDebugFilePosition(ref SymbolDebugInfo[NoSymbols].BackpatchPos);
            NullifyDebugFilePosition(ref SymbolDebugInfo[NoSymbols].ReplacementBackpatchPos);
        }

        if (TrackUnusedRoutines != 0)
            DfNoteFunctionSymbol(NoSymbols);
        if (wantCreated) created = TRUE;
        return NoSymbols++;
    }

    /// <summary>C: <c>end_symbol_scope</c></summary>
    internal void EndSymbolScope(int k, int neveruse)
    {
        // Remove the given symbol from the hash table, making it invisible to
        // symbol_index. This is used by the Undef directive and put_token_back().
        // If neveruse is set, it will be flagged as an error if it *is* used. If
        // the symbol is not found in the hash table, this silently does nothing.
        int j;

        Symbols[k].Flags |= UNHASHED_SFLAG;
        if (neveruse != 0)
            Symbols[k].Flags |= DISCARDED_SFLAG;

        j = HashCodeFromString(Symbols[k].Name);
        if (StartOfList[j] == k)
        {
            StartOfList[j] = Symbols[k].NextEntry;
            return;
        }
        j = StartOfList[j];
        while (j != -1)
        {
            if (Symbols[j].NextEntry == k)
            {
                Symbols[j].NextEntry = Symbols[k].NextEntry;
                return;
            }
            j = Symbols[j].NextEntry;
        }
    }

    // ---- Printing diagnostics

    /// <summary>C: <c>typename</c></summary>
    internal CStr Typename(int type) => type switch
    {
        // These are the possible symbol types. Local variables do not reside in the
        // symbol table and actions have their own name-space.
        ROUTINE_T => "Routine",
        LABEL_T => "Label",
        GLOBAL_VARIABLE_T => "Global variable",
        ARRAY_T => "Array",
        STATIC_ARRAY_T => "Static array",
        CONSTANT_T => "Defined constant",
        ATTRIBUTE_T => "Attribute",
        PROPERTY_T => "Property",
        INDIVIDUAL_PROPERTY_T => "Individual property",
        OBJECT_T => "Object",
        CLASS_T => "Class",
        FAKE_ACTION_T => "Fake action",
        // These are not symbol types, but they get printed in errors.
        STRING_REQ_T => "String",
        DICT_WORD_REQ_T => "Dictionary word",
        _ => "(Unknown type)",
    };

    /// <summary>C: <c>static describe_flags</c></summary>
    internal void DescribeFlags(int flags)
    {
        if ((flags & UNKNOWN_SFLAG) != 0) Printf("(?) ");
        if ((flags & REPLACE_SFLAG) != 0) Printf("(Replaced) ");
        if ((flags & USED_SFLAG) != 0) Printf("(used) ");
        if ((flags & DEFCON_SFLAG) != 0) Printf("(Defaulted) ");
        if ((flags & STUB_SFLAG) != 0) Printf("(Stubbed) ");
        if ((flags & UNHASHED_SFLAG) != 0) Printf("(not in hash chain) ");
        if ((flags & DISCARDED_SFLAG) != 0) Printf("(removed, do not use) ");
        if ((flags & ALIASED_SFLAG) != 0) Printf("(aliased) ");
        if ((flags & CHANGE_SFLAG) != 0) Printf("(value will change) ");
        if ((flags & SYSTEM_SFLAG) != 0) Printf("(System) ");
        if ((flags & INSF_SFLAG) != 0) Printf("(created in sys file) ");
        if ((flags & UERROR_SFLAG) != 0) Printf("('Unknown' error issued) ");
        if ((flags & ACTION_SFLAG) != 0) Printf("(Action name) ");
        if ((flags & REDEFINABLE_SFLAG) != 0) Printf("(Redefinable) ");
        if ((flags & STAR_SFLAG) != 0) Printf("(*) ");
    }

    /// <summary>C: <c>describe_symbol</c></summary>
    internal void DescribeSymbol(int k)
    {
        Printf("%4d  %-16s  %2d:%04d  %04x  %s  ",
            k, Symbols[k].Name,
            Symbols[k].Line.FileIndex,
            Symbols[k].Line.LineNumber,
            Symbols[k].Value, Typename(Symbols[k].Type));
        DescribeFlags((int)Symbols[k].Flags);
    }

    /// <summary>C: <c>list_symbols</c></summary>
    internal void ListSymbols(int level)
    {
        int k;
        for (k = 0; k < NoSymbols; k++)
        {
            if (level >= 2 || (Symbols[k].Flags & (SYSTEM_SFLAG + UNKNOWN_SFLAG + INSF_SFLAG)) == 0)
            {
                DescribeSymbol(k); Printf("\n");
            }
        }
    }

    /// <summary>
    /// C: <c>check_warn_symbol_type</c>. Check that the operand is of the given symbol
    /// type (XXX_T). If wanttype2 is nonzero, that's a second allowable type. Generate a
    /// warning if no match.
    /// </summary>
    internal void CheckWarnSymbolType(in AssemblyOperand AO, int wanttype, int wanttype2, CStr context)
    {
        int symtype;

        if (AO.Symindex < 0)
        {
            // This argument is not a symbol; it's a local variable, a literal, or a
            // computed expression. We can recognize and type-check some literals.
            if (AO.Marker == DWORD_MV)
            {
                if (wanttype != DICT_WORD_REQ_T && wanttype2 != DICT_WORD_REQ_T)
                    SymtypeWarning(context, CStr.Null, Typename(DICT_WORD_REQ_T), Typename(wanttype));
            }
            if (AO.Marker == STRING_MV)
            {
                if (wanttype != STRING_REQ_T && wanttype2 != STRING_REQ_T)
                    SymtypeWarning(context, CStr.Null, Typename(STRING_REQ_T), Typename(wanttype));
            }
            return;
        }

        ref var sym = ref Symbols[AO.Symindex];
        symtype = sym.Type;

        if (symtype == GLOBAL_VARIABLE_T)
        {
            // A global variable could have any value. No way to generate a warning.
            return;
        }
        if (symtype == CONSTANT_T)
        {
            // A constant could also have any value. We try inferring its type by
            // looking at the backpatch marker; this only works for objects.
            if (sym.Marker == OBJECT_MV)
                symtype = OBJECT_T;
            else
                return;
        }

        if (!(symtype == wanttype || (wanttype2 != 0 && symtype == wanttype2)))
            SymtypeWarning(context, sym.Name, Typename(symtype), Typename(wanttype));
    }

    /// <summary>
    /// C: <c>check_warn_symbol_has_metaclass</c>. Similar, but we allow any type that has a
    /// metaclass: Object, Class, String, or Routine.
    /// </summary>
    internal void CheckWarnSymbolHasMetaclass(in AssemblyOperand AO, CStr context)
    {
        int symtype;

        if (AO.Symindex < 0)
        {
            if (AO.Marker == DWORD_MV)
                SymtypeWarning(context, CStr.Null, Typename(DICT_WORD_REQ_T), "Object/Class/Routine/String");
            // Strings are good here.
            return;
        }

        ref var sym = ref Symbols[AO.Symindex];
        symtype = sym.Type;

        if (symtype == GLOBAL_VARIABLE_T) return;
        if (symtype == CONSTANT_T)
        {
            if (sym.Marker == OBJECT_MV)
                symtype = OBJECT_T;
            else
                return;
        }

        if (!(symtype == ROUTINE_T || symtype == CLASS_T || symtype == OBJECT_T))
            SymtypeWarning(context, sym.Name, Typename(symtype), "Object/Class/Routine/String");
    }

    /// <summary>C: <c>issue_unused_warnings</c></summary>
    internal void IssueUnusedWarnings()
    {
        int i;

        // Update any ad-hoc variables that might help the library
        if (GlulxMode != 0)
            SetConstantOtv(ref GlobalInitialValue[10], StatuslineFlag);

        // Now back to mark anything necessary as used
        i = GetSymbolIndex("Main");
        if (i >= 0 && (Symbols[i].Flags & UNKNOWN_SFLAG) == 0)
            Symbols[i].Flags |= USED_SFLAG;

        for (i = 0; i < NoSymbols; i++)
        {
            if ((Symbols[i].Flags & (SYSTEM_SFLAG + UNKNOWN_SFLAG + INSF_SFLAG + USED_SFLAG + REPLACE_SFLAG)) == 0
                && Symbols[i].Type != OBJECT_T)
                DbnuWarning(Typename(Symbols[i].Type), Symbols[i].Name, Symbols[i].Line);
            if ((Symbols[i].Flags & DISCARDED_SFLAG) != 0 && (Symbols[i].Flags & USED_SFLAG) != 0)
                ErrorNamedAt("Symbol was removed from the symbol table, but seems to be in use anyway", Symbols[i].Name, Symbols[i].Line);
        }
    }

    /// <summary>C: <c>issue_debug_symbol_warnings</c></summary>
    internal void IssueDebugSymbolWarnings()
    {
        var value = GetSymbolIndex("DEBUG");
        if (value >= 0 && (Symbols[value].Flags & USED_SFLAG) != 0 && (Symbols[value].Flags & UNKNOWN_SFLAG) == 0)
        {
            value = GetSymbolIndex("debug_flag");
            if (value >= 0 && (Symbols[value].Flags & USED_SFLAG) != 0 && (Symbols[value].Flags & UNKNOWN_SFLAG) != 0)
                Warning("DEBUG mode is on, but this story or library does not appear to support it");
        }
    }

    // ---- Arrays used only during story file creation, and not allocated until just
    // before write_the_identifier_names() time.

    /// <summary>C: <c>int32 * individual_name_strings</c>: packed addresses of the names of properties, indexed by property ID</summary>
    internal int[] IndividualNameStrings = null!;

    /// <summary>C: <c>int32 * action_name_strings</c>: ditto for actions and fake actions</summary>
    internal int[] ActionNameStrings = null!;

    /// <summary>C: <c>int32 * attribute_name_strings</c>: ditto for attributes</summary>
    internal int[] AttributeNameStrings = null!;

    /// <summary>C: <c>int32 * array_name_strings</c>: ditto for arrays</summary>
    internal int[] ArrayNameStrings = null!;

    /// <summary>C: <c>static char unknown_attribute[20]</c> in write_the_identifier_names</summary>
    private readonly CStr WriteTheIdentifierNamesUnknownAttribute = CStr.Copy("<unknown attribute>");

    /// <summary>
    /// Copies the names of symbol <paramref name="i"/> and of up to three later symbols of
    /// the same type and value into temp_symbol_buf, separated by slashes.
    /// </summary>
    private void AliasedNames(int i)
    {
        int j, k;
        var sleni = C.Strlen(Symbols[i].Name);
        EnsureMemoryListAvailable(TempSymbolBufMemlist, sleni + 1);
        C.Sprintf(TempSymbolBuf, "%s", Symbols[i].Name);

        for (j = i + 1, k = 0; j < NoSymbols && k < 3; j++)
        {
            if (Symbols[j].Type == Symbols[i].Type && Symbols[j].Value == Symbols[i].Value)
            {
                var slenj = C.Strlen(Symbols[j].Name);
                EnsureMemoryListAvailable(TempSymbolBufMemlist, C.Strlen(TempSymbolBuf) + 1 + slenj + 1);
                C.Sprintf(TempSymbolBuf + C.Strlen(TempSymbolBuf), "/%s", Symbols[j].Name);
                k++;
            }
        }
    }

    /// <summary>Copies a name ending in "Sub" into temp_symbol_buf, without the "Sub".</summary>
    private void ActionName(int i)
    {
        var sleni = C.Strlen(Symbols[i].Name);
        EnsureMemoryListAvailable(TempSymbolBufMemlist, sleni + 1);
        C.Sprintf(TempSymbolBuf, "%s", Symbols[i].Name);
        TempSymbolBuf[C.Strlen(TempSymbolBuf) - 3] = 0;
    }

    /// <summary>C: <c>write_the_identifier_names</c></summary>
    internal void WriteTheIdentifierNames()
    {
        int i, j, t, null_value;

        for (i = 0; i < NoIndividualProperties; i++)
            IndividualNameStrings[i] = 0;

        VeneerMode = TRUE;

        null_value = CompileString(WriteTheIdentifierNamesUnknownAttribute, STRCTX_SYMBOL);
        for (i = 0; i < NUM_ATTR_BYTES * 8; i++) AttributeNameStrings[i] = null_value;

        for (i = 0; i < NoSymbols; i++)
        {
            t = Symbols[i].Type;
            if (t == INDIVIDUAL_PROPERTY_T || t == PROPERTY_T)
            {
                if ((Symbols[i].Flags & ALIASED_SFLAG) != 0)
                {
                    if (IndividualNameStrings[Symbols[i].Value] == 0)
                    {
                        AliasedNames(i);
                        IndividualNameStrings[Symbols[i].Value] = CompileString(TempSymbolBuf, STRCTX_SYMBOL);
                    }
                }
                else
                {
                    IndividualNameStrings[Symbols[i].Value] = CompileString(Symbols[i].Name, STRCTX_SYMBOL);
                }
            }
            if (t == ATTRIBUTE_T)
            {
                if ((Symbols[i].Flags & ALIASED_SFLAG) != 0)
                {
                    if (AttributeNameStrings[Symbols[i].Value] == null_value)
                    {
                        AliasedNames(i);
                        AttributeNameStrings[Symbols[i].Value] = CompileString(TempSymbolBuf, STRCTX_SYMBOL);
                    }
                }
                else
                {
                    AttributeNameStrings[Symbols[i].Value] = CompileString(Symbols[i].Name, STRCTX_SYMBOL);
                }
            }

            if ((Symbols[i].Flags & ACTION_SFLAG) != 0)
            {
                ActionName(i);
                ActionNameStrings[Symbols[i].Value] = CompileString(TempSymbolBuf, STRCTX_SYMBOL);
            }
        }

        for (i = 0; i < NoSymbols; i++)
        {
            if (Symbols[i].Type == FAKE_ACTION_T)
            {
                ActionName(i);
                ActionNameStrings[Symbols[i].Value - LowestFakeAction() + NoActions] = CompileString(TempSymbolBuf, STRCTX_SYMBOL);
            }
        }

        for (j = 0; j < NoArrays; j++)
        {
            i = Arrays[j].Symbol;
            ArrayNameStrings[j] = CompileString(Symbols[i].Name, STRCTX_SYMBOL);
        }

        if (DefineINFIXSwitch != 0)
        {
            for (i = 0; i < NoSymbols; i++)
            {
                if (Symbols[i].Type == GLOBAL_VARIABLE_T)
                    ArrayNameStrings[NoArrays + Symbols[i].Value - 16] = CompileString(Symbols[i].Name, STRCTX_SYMBOL);
            }

            for (i = 0; i < NoNamedRoutines; i++)
                ArrayNameStrings[NoArrays + NoGlobals + i] = CompileString(Symbols[NamedRoutineSymbols[i]].Name, STRCTX_SYMBOL);

            for (i = 0, NoNamedConstants = 0; i < NoSymbols; i++)
            {
                if ((Symbols[i].Type == OBJECT_T || Symbols[i].Type == CLASS_T || Symbols[i].Type == CONSTANT_T)
                    && (Symbols[i].Flags & (UNKNOWN_SFLAG + ACTION_SFLAG)) == 0)
                {
                    ArrayNameStrings[NoArrays + NoGlobals + NoNamedRoutines + NoNamedConstants++] = CompileString(Symbols[i].Name, STRCTX_SYMBOL);
                }
            }
        }

        VeneerMode = FALSE;
    }

    /// <summary>C: <c>write_debug_information_for_actions</c></summary>
    internal void WriteDebugInformationForActions()
    {
        int i, action;

        for (i = 0; i < NoSymbols; i++)
        {
            if ((Symbols[i].Flags & ACTION_SFLAG) != 0)
            {
                ActionName(i);

                action = Symbols[i].Value;
                if (GRAMMAR_META_FLAG != 0)
                    action = SortedActions[action].InternalToExt;

                DebugFilePrintf("<action>");
                DebugFilePrintf("<identifier>##%s</identifier>", TempSymbolBuf);
                DebugFilePrintf("<value>%d</value>", action);
                DebugFilePrintf("</action>");
            }
        }
    }

    // ---- Creating symbols

    /// <summary>C: <c>static assign_symbol_base</c></summary>
    internal void AssignSymbolBase(int index, int value, int type)
    {
        Symbols[index].Value = value;
        Symbols[index].Type = (byte)type;
        if ((Symbols[index].Flags & UNKNOWN_SFLAG) != 0)
        {
            Symbols[index].Flags &= ~(uint)UNKNOWN_SFLAG;
            if (IsSystemfile() != 0) Symbols[index].Flags |= INSF_SFLAG;
            Symbols[index].Line = GetBriefLocation(ref ErrorReport);
        }
    }

    /// <summary>C: <c>assign_symbol</c></summary>
    internal void AssignSymbol(int index, int value, int type)
    {
        AssignSymbolBase(index, value, type);
        Symbols[index].Marker = 0;
        if (SymdefTraceSetting != 0)
            Printf("%s: Defined symbol %d '%s' as %d (%s)\n", CurrentLocationText(), index, Symbols[index].Name, value, Typename(type));
    }

    /// <summary>C: <c>assign_marked_symbol</c></summary>
    internal void AssignMarkedSymbol(int index, int marker, int value, int type)
    {
        AssignSymbolBase(index, value, type);
        Symbols[index].Marker = marker;
        if (SymdefTraceSetting != 0)
            Printf("%s: Defined symbol %d '%s' as %s %d (%s)\n", CurrentLocationText(), index, Symbols[index].Name, DescribeMv(marker), value, Typename(type));
    }

    /// <summary>C: <c>static emit_debug_information_for_predefined_symbol</c></summary>
    internal void EmitDebugInformationForPredefinedSymbol(CStr name, int symbol, int value, int type)
    {
        if (DebugfileSwitch != 0)
        {
            switch (type)
            {
                case CONSTANT_T:
                    DebugFilePrintf("<constant>");
                    DebugFilePrintf("<identifier>%s</identifier>", name);
                    WriteDebugSymbolOptionalBackpatch(symbol);
                    DebugFilePrintf("</constant>");
                    break;
                case GLOBAL_VARIABLE_T:
                    DebugFilePrintf("<global-variable>");
                    DebugFilePrintf("<identifier>%s</identifier>", name);
                    DebugFilePrintf("<address>");
                    WriteDebugGlobalBackpatch(value);
                    DebugFilePrintf("</address>");
                    DebugFilePrintf("</global-variable>");
                    break;
                case OBJECT_T:
                    if (value != 0)
                        CompilerError("Non-nothing object predefined");
                    DebugFilePrintf("<object>");
                    DebugFilePrintf("<identifier>%s</identifier>", name);
                    DebugFilePrintf("<value>0</value>");
                    DebugFilePrintf("</object>");
                    break;
                case ATTRIBUTE_T:
                    DebugFilePrintf("<attribute>");
                    DebugFilePrintf("<identifier>%s</identifier>", name);
                    DebugFilePrintf("<value>%d</value>", value);
                    DebugFilePrintf("</attribute>");
                    break;
                case PROPERTY_T:
                case INDIVIDUAL_PROPERTY_T:
                    DebugFilePrintf("<property>");
                    DebugFilePrintf("<identifier>%s</identifier>", name);
                    DebugFilePrintf("<value>%d</value>", value);
                    DebugFilePrintf("</property>");
                    break;
                default:
                    CompilerError("Unable to emit debug information for predefined symbol");
                    break;
            }
        }
    }

    /// <summary>C: <c>static create_symbol</c></summary>
    internal void CreateSymbol(CStr p, int value, int type)
    {
        var i = SymbolIndex(p, -1);
        if ((Symbols[i].Flags & (UNKNOWN_SFLAG + REDEFINABLE_SFLAG)) == 0)
        {
            // Symbol already defined!
            if (Symbols[i].Value == value && Symbols[i].Type == type)
            {
                // Special case: the symbol was already defined with this same value.
                // We let it pass.
                return;
            }
            else
            {
                EbfSymbolError("new symbol", p, Typename(Symbols[i].Type), Symbols[i].Line);
                return;
            }
        }
        Symbols[i].Value = value; Symbols[i].Type = (byte)type; Symbols[i].Line = BlankBriefLocation;
        // If the symbol already existed with REDEFINABLE_SFLAG, we keep that.
        Symbols[i].Flags = (uint)(USED_SFLAG + SYSTEM_SFLAG) + (Symbols[i].Flags & (uint)REDEFINABLE_SFLAG);
        EmitDebugInformationForPredefinedSymbol(p, i, value, type);
    }

    /// <summary>C: <c>static create_rsymbol</c></summary>
    internal void CreateRsymbol(CStr p, int value, int type)
    {
        // Create a symbol which the user can redefine later. This is only called for
        // a few symbols with known names; they shouldn't collide.
        var i = SymbolIndex(p, -1);
        if ((Symbols[i].Flags & UNKNOWN_SFLAG) == 0)
            CompilerErrorNamed("create_rsymbol called with existing symbol", p);
        Symbols[i].Value = value; Symbols[i].Type = (byte)type; Symbols[i].Line = BlankBriefLocation;
        Symbols[i].Flags = USED_SFLAG + SYSTEM_SFLAG + REDEFINABLE_SFLAG;
        EmitDebugInformationForPredefinedSymbol(p, i, value, type);
    }

    /// <summary>C: <c>static stockup_symbols</c></summary>
    internal void StockupSymbols()
    {
        if (GlulxMode == 0)
            CreateSymbol("TARGET_ZCODE", 0, CONSTANT_T);
        else
            CreateSymbol("TARGET_GLULX", 0, CONSTANT_T);

        CreateSymbol("nothing", 0, OBJECT_T);
        CreateSymbol("name", 1, PROPERTY_T);

        CreateSymbol("true", 1, CONSTANT_T);
        CreateSymbol("false", 0, CONSTANT_T);

        // Glulx defaults to GV2; Z-code to GV1. These may be modified by command-line
        // options, but we haven't applied that change yet.
        CreateRsymbol("Grammar__Version", GrammarVersionNumber, CONSTANT_T);
        GrammarVersionSymbol = GetSymbolIndex("Grammar__Version");

        if (RuntimeErrorCheckingSwitch != 0)
            CreateRsymbol("STRICT_MODE", 0, CONSTANT_T);

        if (DefineDEBUGSwitch != 0)
            CreateRsymbol("DEBUG", 0, CONSTANT_T);

        if (DefineINFIXSwitch != 0)
        {
            CreateRsymbol("INFIX", 0, CONSTANT_T);
            CreateSymbol("infix__watching", 0, ATTRIBUTE_T);
        }

        if (OMIT_SYMBOL_TABLE != 0)
            CreateSymbol("OMIT_SYMBOL_TABLE", 0, CONSTANT_T);

        CreateRsymbol("Grammar_Meta__Value", GRAMMAR_META_FLAG, CONSTANT_T);
        GrammarMetaValueSymbol = GetSymbolIndex("Grammar_Meta__Value");
        if (GRAMMAR_META_FLAG != 0)
            CreateSymbol("GRAMMAR_META_FLAG", 0, CONSTANT_T);

        CreateSymbol("WORDSIZE", WORDSIZE, CONSTANT_T);
        // DICT_ENTRY_BYTES must be REDEFINABLE_SFLAG because the Version directive can change it.
        CreateRsymbol("DICT_ENTRY_BYTES", DICT_ENTRY_BYTE_LENGTH, CONSTANT_T);
        if (GlulxMode == 0)
        {
            CreateSymbol("DICT_WORD_SIZE", VersionNumber == 3 ? 4 : 6, CONSTANT_T);
            CreateSymbol("NUM_ATTR_BYTES", VersionNumber == 3 ? 4 : 6, CONSTANT_T);
        }
        else
        {
            CreateSymbol("DICT_WORD_SIZE", DICT_WORD_SIZE, CONSTANT_T);
            CreateSymbol("DICT_CHAR_SIZE", DICT_CHAR_SIZE, CONSTANT_T);
            if (DICT_CHAR_SIZE != 1)
                CreateSymbol("DICT_IS_UNICODE", 1, CONSTANT_T);
            CreateSymbol("NUM_ATTR_BYTES", NUM_ATTR_BYTES, CONSTANT_T);
            CreateSymbol("GOBJFIELD_CHAIN", GOBJFIELD_CHAIN(), CONSTANT_T);
            CreateSymbol("GOBJFIELD_NAME", GOBJFIELD_NAME(), CONSTANT_T);
            CreateSymbol("GOBJFIELD_PROPTAB", GOBJFIELD_PROPTAB(), CONSTANT_T);
            CreateSymbol("GOBJFIELD_PARENT", GOBJFIELD_PARENT(), CONSTANT_T);
            CreateSymbol("GOBJFIELD_SIBLING", GOBJFIELD_SIBLING(), CONSTANT_T);
            CreateSymbol("GOBJFIELD_CHILD", GOBJFIELD_CHILD(), CONSTANT_T);
            CreateSymbol("GOBJ_EXT_START", 1 + NUM_ATTR_BYTES + 6 * WORDSIZE, CONSTANT_T);
            CreateSymbol("GOBJ_TOTAL_LENGTH", 1 + NUM_ATTR_BYTES + 6 * WORDSIZE + GLULX_OBJECT_EXT_BYTES, CONSTANT_T);
            CreateSymbol("INDIV_PROP_START", INDIV_PROP_START, CONSTANT_T);
        }

        if (GlulxMode == 0)
        {
            CreateSymbol("temp_global", GlobalvZTempVar1, GLOBAL_VARIABLE_T);
            CreateSymbol("temp__global2", GlobalvZTempVar2, GLOBAL_VARIABLE_T);
            CreateSymbol("temp__global3", GlobalvZTempVar3, GLOBAL_VARIABLE_T);
            CreateSymbol("temp__global4", GlobalvZTempVar4, GLOBAL_VARIABLE_T);
            CreateSymbol("self", GlobalvZSelf, GLOBAL_VARIABLE_T);
            CreateSymbol("sender", GlobalvZSender, GLOBAL_VARIABLE_T);
            CreateSymbol("sw__var", GlobalvZSwVar, GLOBAL_VARIABLE_T);

            // These three are always the first three Z-machine globals, which are
            // significant in v3 (but not any later version).
            CreateSymbol("sys__glob0", 16, GLOBAL_VARIABLE_T);
            CreateSymbol("sys__glob1", 17, GLOBAL_VARIABLE_T);
            CreateSymbol("sys__glob2", 18, GLOBAL_VARIABLE_T);

            CreateSymbol("create", 64, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("recreate", 65, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("destroy", 66, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("remaining", 67, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("copy", 68, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("call", 69, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("print", 70, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("print_to_array", 71, INDIVIDUAL_PROPERTY_T);
        }
        else
        {
            // In Glulx, these system globals are entered in order, not down from 255.
            CreateSymbol("temp_global", MAX_LOCAL_VARIABLES + 0, GLOBAL_VARIABLE_T);
            CreateSymbol("temp__global2", MAX_LOCAL_VARIABLES + 1, GLOBAL_VARIABLE_T);
            CreateSymbol("temp__global3", MAX_LOCAL_VARIABLES + 2, GLOBAL_VARIABLE_T);
            CreateSymbol("temp__global4", MAX_LOCAL_VARIABLES + 3, GLOBAL_VARIABLE_T);
            CreateSymbol("self", MAX_LOCAL_VARIABLES + 4, GLOBAL_VARIABLE_T);
            CreateSymbol("sender", MAX_LOCAL_VARIABLES + 5, GLOBAL_VARIABLE_T);
            CreateSymbol("sw__var", MAX_LOCAL_VARIABLES + 6, GLOBAL_VARIABLE_T);

            // These are almost certainly meaningless, and can be removed.
            CreateSymbol("sys__glob0", MAX_LOCAL_VARIABLES + 7, GLOBAL_VARIABLE_T);
            CreateSymbol("sys__glob1", MAX_LOCAL_VARIABLES + 8, GLOBAL_VARIABLE_T);
            CreateSymbol("sys__glob2", MAX_LOCAL_VARIABLES + 9, GLOBAL_VARIABLE_T);

            // value of statusline_flag to be written later
            CreateSymbol("sys_statusline_flag", MAX_LOCAL_VARIABLES + 10, GLOBAL_VARIABLE_T);

            // These are created in order, but not necessarily at a fixed value.
            CreateSymbol("create", INDIV_PROP_START + 0, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("recreate", INDIV_PROP_START + 1, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("destroy", INDIV_PROP_START + 2, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("remaining", INDIV_PROP_START + 3, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("copy", INDIV_PROP_START + 4, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("call", INDIV_PROP_START + 5, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("print", INDIV_PROP_START + 6, INDIVIDUAL_PROPERTY_T);
            CreateSymbol("print_to_array", INDIV_PROP_START + 7, INDIVIDUAL_PROPERTY_T);

            // Floating-point constants. FLOAT_NINFINITY is not -FLOAT_INFINITY, because
            // float negation doesn't work that way; FLOAT_NAN is just one of many
            // possible "not-a-number" values.
            CreateSymbol("FLOAT_INFINITY", 0x7F800000, CONSTANT_T);
            CreateSymbol("FLOAT_NINFINITY", unchecked((int)0xFF800000), CONSTANT_T);
            CreateSymbol("FLOAT_NAN", 0x7FC00000, CONSTANT_T);
            // Same for double constants: each has a high 32-bit word and a low one.
            CreateSymbol("DOUBLE_HI_INFINITY", 0x7FF00000, CONSTANT_T);
            CreateSymbol("DOUBLE_LO_INFINITY", 0x00000000, CONSTANT_T);
            CreateSymbol("DOUBLE_HI_NINFINITY", unchecked((int)0xFFF00000), CONSTANT_T);
            CreateSymbol("DOUBLE_LO_NINFINITY", 0x00000000, CONSTANT_T);
            CreateSymbol("DOUBLE_HI_NAN", 0x7FF80000, CONSTANT_T);
            CreateSymbol("DOUBLE_LO_NAN", 0x00000001, CONSTANT_T);
        }

        if (SymbolDefinitions is not null && SymbolDefinitionsCount != 0)
        {
            int ix;
            for (ix = 0; ix < SymbolDefinitionsCount; ix++)
            {
                var str = SymbolDefinitions[ix].Symbol;
                var val = SymbolDefinitions[ix].Value;
                CreateSymbol(str, val, CONSTANT_T);
            }
        }
    }

    // ---- The symbol replacement table. This is needed only for the "Replace X Y"
    // directive.

    /// <summary>C: <c>add_symbol_replacement_mapping</c></summary>
    internal void AddSymbolReplacementMapping(int original, int renamed)
    {
        int ix;

        if (original == renamed)
        {
            ErrorNamed("A routine cannot be 'Replace'd to itself:", Symbols[original].Name);
            return;
        }

        if (SymbolReplacementsCount == SymbolReplacementsSize)
        {
            var oldsize = SymbolReplacementsSize;
            if (SymbolReplacementsSize == 0)
                SymbolReplacementsSize = 4;
            else
                SymbolReplacementsSize *= 2;
            MyRecalloc(ref SymbolReplacements, SizeofValuePair, oldsize, SymbolReplacementsSize, "symbol replacement table");
        }

        // If the original form is already in our table, report an error. Same goes if
        // the replaced form is already in the table as an original.
        for (ix = 0; ix < SymbolReplacementsCount; ix++)
        {
            if (original == SymbolReplacements![ix].OriginalSymbol)
                ErrorNamed("A routine cannot be 'Replace'd to more than one new name:", Symbols[original].Name);
            if (renamed == SymbolReplacements[ix].OriginalSymbol)
                ErrorNamed("A routine cannot be 'Replace'd to a 'Replace'd name:", Symbols[original].Name);
        }

        SymbolReplacements![SymbolReplacementsCount].OriginalSymbol = original;
        SymbolReplacements[SymbolReplacementsCount].RenamedSymbol = renamed;
        SymbolReplacementsCount++;
    }

    /// <summary>C: <c>find_symbol_replacement</c></summary>
    internal int FindSymbolReplacement(ref int value)
    {
        var changed = FALSE;
        int ix;

        if (SymbolReplacements is null) return FALSE;

        for (ix = 0; ix < SymbolReplacementsCount; ix++)
        {
            if (value == SymbolReplacements[ix].OriginalSymbol)
            {
                value = SymbolReplacements[ix].RenamedSymbol;
                changed = TRUE;
            }
        }

        return changed;
    }

    // ---- The dead-function removal optimization.

    /// <summary>C: <c>int track_unused_routines</c>: set if either WARN_UNUSED_ROUTINES or OMIT_UNUSED_ROUTINES is nonzero</summary>
    internal int TrackUnusedRoutines;

    /// <summary>C: <c>int df_dont_note_global_symbols</c>: temporarily set at times in parsing</summary>
    internal int DfDontNoteGlobalSymbols;

    /// <summary>C: <c>static int df_tables_closed</c>: set at end of compiler pass</summary>
    internal int DfTablesClosed;

    // Bitmask flags for how functions are used:
    private const int DF_USAGE_GLOBAL = 1 << 0;   // In a global variable, array, etc
    private const int DF_USAGE_EMBEDDED = 1 << 1; // An anonymous function in a property
    private const int DF_USAGE_MAIN = 1 << 2;     // Main() or Main__()
    private const int DF_USAGE_FUNCTION = 1 << 3; // Used from another used function

    private const int DF_FUNCTION_HASH_BUCKETS = 1023;

    /// <summary>C: <c>static df_function_t ** df_functions</c>: table of all compiled functions, a hash table</summary>
    internal DfFunction?[]? DfFunctions;

    /// <summary>C: <c>static df_function_t * df_functions_head</c>: all compiled functions in address order; the first stands for the global namespace</summary>
    internal DfFunction? DfFunctionsHead;

    /// <summary>C: <c>static df_function_t * df_functions_tail</c></summary>
    internal DfFunction? DfFunctionsTail;

    /// <summary>C: <c>static df_function_t * df_iterator</c>: used during output_file()</summary>
    internal DfFunction? DfIterator;

    /// <summary>C: <c>static df_function_t ** df_functions_sorted</c>: all compiled functions in address order, made only if needed</summary>
    internal DfFunction?[]? DfFunctionsSorted;

    /// <summary>C: <c>static int df_functions_sorted_count</c></summary>
    internal int DfFunctionsSortedCount;

    private const uint DF_NOT_IN_FUNCTION = 0xFFFFFFFF;
    private const int DF_SYMBOL_HASH_BUCKETS = 4095;

    /// <summary>C: <c>static df_reference_t ** df_symbol_map</c>: what functions reference what other functions</summary>
    internal DfReference?[]? DfSymbolMap;

    /// <summary>C: <c>static df_function_t * df_current_function</c></summary>
    internal DfFunction? DfCurrentFunction;

    /// <summary>C: <c>static char * df_current_function_name</c></summary>
    internal CStr DfCurrentFunctionName;

    /// <summary>C: <c>static uint32 df_current_function_addr</c></summary>
    internal uint DfCurrentFunctionAddr;

    /// <summary>C: <c>uint32 df_total_size_before_stripping</c></summary>
    internal uint DfTotalSizeBeforeStripping;

    /// <summary>C: <c>uint32 df_total_size_after_stripping</c></summary>
    internal uint DfTotalSizeAfterStripping;

    /// <summary>
    /// <c>my_calloc</c> of an array of pointers, which (unlike <see cref="MyCalloc{T}"/>
    /// of a class type) are all null.
    /// </summary>
    private T?[] CallocPointers<T>(int size, int howmany, CStr whatfor) where T : class
    {
        var c = new T?[howmany];
        MallocedBytes += size * howmany;
        if (MemoutSwitch != 0)
            Printf("Allocating %ld bytes: array (%ld entries size %ld) for %s at (%p)\n",
                (long)size * howmany, (long)howmany, (long)size, whatfor, c);
        return c;
    }

    /// <summary><c>my_malloc</c> of one structure of a class type.</summary>
    private T MallocOne<T>(int size, CStr whatfor) where T : class, new()
    {
        var c = new T();
        MallocedBytes += size;
        if (MemoutSwitch != 0)
            Printf("Allocating %ld bytes for %s at (%p)\n", (long)size, whatfor, c);
        return c;
    }

    /// <summary><c>my_free</c> of one structure of a class type.</summary>
    private void FreeOne<T>(ref T? pointer, CStr whatitwas) where T : class
    {
        if (pointer is not null)
        {
            if (MemoutSwitch != 0)
                Printf("Freeing memory for %s at (%p)\n", whatitwas, pointer);
            pointer = null;
        }
    }

    /// <summary>
    /// C: <c>df_note_function_start</c>. When we begin compiling a function, call this to
    /// note that fact. Any symbol referenced from now on will be associated with the function.
    /// </summary>
    internal void DfNoteFunctionStart(CStr name, uint address, int embedded_flag, BriefLocation source_line)
    {
        DfFunction func;
        int bucket;

        if (DfTablesClosed != 0)
            Error("Internal error in stripping: Tried to start a new function after tables were closed.");

        // We retain the name only for debugging output.
        DfCurrentFunctionName = name;
        DfCurrentFunctionAddr = address;

        func = MallocOne<DfFunction>(SizeofDfFunction, "df function entry");
        func.Name = name;
        func.Address = address;
        func.SourceLine = source_line;
        func.Sysfile = address == DF_NOT_IN_FUNCTION || IsSystemfile() != 0 ? 1 : 0;
        // An embedded function is stored in an object property, so we consider it to
        // be used a priori.
        if (embedded_flag != 0)
            func.Usage |= DF_USAGE_EMBEDDED;

        if (DfFunctionsHead is null)
        {
            DfFunctionsHead = func;
            DfFunctionsTail = func;
        }
        else
        {
            DfFunctionsTail!.Funcnext = func;
            DfFunctionsTail = func;
        }

        bucket = (int)(address % DF_FUNCTION_HASH_BUCKETS);
        func.Next = DfFunctions![bucket];
        DfFunctions[bucket] = func;

        DfCurrentFunction = func;
    }

    /// <summary>
    /// C: <c>df_note_function_end</c>. When we're done compiling a function, call this.
    /// Any symbol referenced from now on will be associated with the global namespace.
    /// </summary>
    internal void DfNoteFunctionEnd(uint endaddress)
    {
        DfCurrentFunction!.Length = endaddress - DfCurrentFunction.Address;

        DfCurrentFunctionName = CStr.Null;
        DfCurrentFunctionAddr = DF_NOT_IN_FUNCTION;
        DfCurrentFunction = DfFunctionsHead; // the global namespace
    }

    /// <summary>
    /// C: <c>static df_function_for_address</c>: the function record for a given address
    /// (an offset in zcode_area).
    /// </summary>
    internal DfFunction? DfFunctionForAddress(uint address)
    {
        var bucket = (int)(address % DF_FUNCTION_HASH_BUCKETS);
        for (var func = DfFunctions![bucket]; func is not null; func = func.Next)
        {
            if (func.Address == address)
                return func;
        }
        return null;
    }

    /// <summary>
    /// C: <c>df_note_function_symbol</c>. Whenever a function is referenced, we call this to
    /// note who called it.
    /// </summary>
    internal void DfNoteFunctionSymbol(int symbol)
    {
        int bucket, symtype;
        DfReference? ent;

        // If the compiler pass is over, looking up symbols does not create a global
        // reference.
        if (DfTablesClosed != 0) return;
        // In certain cases during parsing, looking up symbols does not create a
        // global reference.
        if (DfDontNoteGlobalSymbols != 0) return;
        // If we're compiling an unreachable statement, no reference.
        if (ExecutionNeverReachesHere != 0) return;

        // We are only interested in functions, or forward-declared symbols that might
        // turn out to be functions.
        symtype = Symbols[symbol].Type;
        if (symtype != ROUTINE_T && symtype != CONSTANT_T) return;
        if (symtype == CONSTANT_T && (Symbols[symbol].Flags & UNKNOWN_SFLAG) == 0) return;

        bucket = (int)((DfCurrentFunctionAddr ^ (uint)symbol) % DF_SYMBOL_HASH_BUCKETS);
        for (ent = DfSymbolMap![bucket]; ent is not null; ent = ent.Next)
        {
            if (ent.Address == DfCurrentFunctionAddr && ent.Symbol == symbol)
                return;
        }

        // Create a new reference entry in df_symbol_map.
        ent = MallocOne<DfReference>(SizeofDfReference, "df symbol map entry");
        ent.Address = DfCurrentFunctionAddr;
        ent.Symbol = symbol;
        ent.Next = DfSymbolMap[bucket];
        DfSymbolMap[bucket] = ent;

        // Add the reference to the function's entry as well.
        if (DfCurrentFunction is null || DfCurrentFunctionAddr != DfCurrentFunction.Address)
        {
            CompilerError("DF: df_current_function does not match current address.");
            return;
        }
        ent.Refsnext = DfCurrentFunction.Refs;
        DfCurrentFunction.Refs = ent;
    }

    /// <summary>
    /// C: <c>locate_dead_functions</c>. This does the hard work of figuring out what
    /// functions are truly dead. It's called near the end of run_pass() in inform.c.
    /// </summary>
    internal void LocateDeadFunctions()
    {
        DfFunction? func, tofunc;
        DfReference? ent;
        int ix;

        if (TrackUnusedRoutines == 0)
            CompilerError("DF: locate_dead_functions called, but function references have not been mapped");

        DfTablesClosed = TRUE;
        DfCurrentFunction = null;

        // Note that Main__ was tagged as global implicitly during
        // compile_initial_routine(). Main was tagged during issue_unused_warnings().
        // But for the sake of thoroughness, we'll mark them specially.

        ix = GetSymbolIndex("Main__");
        if (ix >= 0 && Symbols[ix].Type == ROUTINE_T)
        {
            var addr = unchecked((uint)(Symbols[ix].Value * (GlulxMode != 0 ? 1 : ScaleFactor)));
            tofunc = DfFunctionForAddress(addr);
            if (tofunc is not null)
                tofunc.Usage |= DF_USAGE_MAIN;
        }
        ix = GetSymbolIndex("Main");
        if (ix >= 0 && Symbols[ix].Type == ROUTINE_T)
        {
            var addr = unchecked((uint)(Symbols[ix].Value * (GlulxMode != 0 ? 1 : ScaleFactor)));
            tofunc = DfFunctionForAddress(addr);
            if (tofunc is not null)
                tofunc.Usage |= DF_USAGE_MAIN;
        }

        // Go through all the functions referenced at the global level; mark them as used.

        func = DfFunctionsHead;
        if (func is null || func.Address != DF_NOT_IN_FUNCTION)
        {
            CompilerError("DF: Global namespace entry is not at the head of the chain.");
            return;
        }

        for (ent = func.Refs; ent is not null; ent = ent.Refsnext)
        {
            uint addr;
            var symbol = ent.Symbol;
            if (Symbols[symbol].Type != ROUTINE_T)
                continue;
            addr = unchecked((uint)(Symbols[symbol].Value * (GlulxMode != 0 ? 1 : ScaleFactor)));
            tofunc = DfFunctionForAddress(addr);
            if (tofunc is null)
            {
                ErrorNamed("Internal error in stripping: global ROUTINE_T symbol is not found in df_function map:", Symbols[symbol].Name);
                continue;
            }
            // A function may be marked here more than once. That's fine.
            tofunc.Usage |= DF_USAGE_GLOBAL;
        }

        // Perform a breadth-first search through functions, starting with the ones
        // that are known to be used at the top level.
        {
            DfFunction? todo, todotail;
            todo = null;
            todotail = null;

            for (func = DfFunctionsHead; func is not null; func = func.Funcnext)
            {
                if (func.Address == DF_NOT_IN_FUNCTION) continue;
                if (func.Usage == 0) continue;
                if (todo is null)
                {
                    todo = func;
                    todotail = func;
                }
                else
                {
                    todotail!.Todonext = func;
                    todotail = func;
                }
            }

            // todo is a linked list of functions which are known to be used. If a
            // function's usage field is nonzero, it must be either be on the todo
            // list or have come off already (in which case processed will be set).

            while (todo is not null)
            {
                // Pop the next function.
                func = todo;
                todo = todo.Todonext;
                if (todo is null)
                    todotail = null;

                if (func.Processed != 0)
                    ErrorNamed("Internal error in stripping: function has been processed twice:", func.Name);

                // Go through the function's symbol references. Any reference to a
                // routine, push it into the todo list (if it isn't there already).
                for (ent = func.Refs; ent is not null; ent = ent.Refsnext)
                {
                    uint addr;
                    var symbol = ent.Symbol;
                    if (Symbols[symbol].Type != ROUTINE_T)
                        continue;
                    addr = unchecked((uint)(Symbols[symbol].Value * (GlulxMode != 0 ? 1 : ScaleFactor)));
                    tofunc = DfFunctionForAddress(addr);
                    if (tofunc is null)
                    {
                        ErrorNamed("Internal error in stripping: function ROUTINE_T symbol is not found in df_function map:", Symbols[symbol].Name);
                        continue;
                    }
                    if (tofunc.Usage != 0)
                        continue;

                    // Not yet known to be used. Add it to the todo list.
                    tofunc.Usage |= DF_USAGE_FUNCTION;
                    if (todo is null)
                    {
                        todo = tofunc;
                        todotail = tofunc;
                    }
                    else
                    {
                        todotail!.Todonext = tofunc;
                        todotail = tofunc;
                    }
                }

                func.Processed = TRUE;
            }
        }

        // Go through all functions; figure out how much space is consumed, with and
        // without useless functions.
        DfTotalSizeBeforeStripping = 0;
        DfTotalSizeAfterStripping = 0;

        for (func = DfFunctionsHead; func is not null; func = func.Funcnext)
        {
            if (func.Address == DF_NOT_IN_FUNCTION) continue;

            if (func.Address != DfTotalSizeBeforeStripping)
                CompilerError("DF: Address gap in function list");

            DfTotalSizeBeforeStripping += func.Length;
            if (func.Usage != 0)
            {
                func.Newaddress = DfTotalSizeAfterStripping;
                DfTotalSizeAfterStripping += func.Length;
            }

            if (GlulxMode == 0 && DfTotalSizeAfterStripping % (uint)ScaleFactor != 0)
                CompilerError("DF: New function address is not aligned");

            if (WARN_UNUSED_ROUTINES != 0 && func.Usage == 0)
            {
                if (func.Sysfile == 0 || WARN_UNUSED_ROUTINES >= 2)
                    UncalledRoutineWarning("Routine", func.Name, func.SourceLine);
            }
        }
    }

    /// <summary>
    /// C: <c>df_stripped_address_for_address</c>. Given an original function address, return
    /// where it winds up after unused-function stripping. Both are offsets, already scaled
    /// by scale_factor. This is used by the backpatching system.
    /// </summary>
    internal uint DfStrippedAddressForAddress(uint addr)
    {
        DfFunction? func;

        if (TrackUnusedRoutines == 0)
            CompilerError("DF: df_stripped_address_for_address called, but function references have not been mapped");

        if (GlulxMode == 0)
            func = DfFunctionForAddress(unchecked(addr * (uint)ScaleFactor));
        else
            func = DfFunctionForAddress(addr);

        if (func is null)
        {
            CompilerError("DF: Unable to find function while backpatching");
            return 0;
        }
        if (func.Usage == 0)
            CompilerError("DF: Tried to backpatch a function address which should be stripped");

        if (GlulxMode == 0)
            return func.Newaddress / (uint)ScaleFactor;
        else
            return func.Newaddress;
    }

    /// <summary>
    /// C: <c>df_stripped_offset_for_code_offset</c>. Given an address in the function area,
    /// return where it winds up after unused-function stripping. If the address turns out to
    /// be in a stripped function, returns 0 (and sets *stripped). The input and output are
    /// offsets, but not scaled. This is only used by the debug-file system.
    /// </summary>
    internal uint DfStrippedOffsetForCodeOffset(uint offset, ref int stripped)
    {
        DfFunction? func;
        int count;
        int beg;
        int end;

        if (TrackUnusedRoutines == 0)
            CompilerError("DF: df_stripped_offset_for_code_offset called, but function references have not been mapped");

        if (DfFunctionsSorted is null)
        {
            // To do this efficiently, we need a binary-searchable table. Fine, we'll
            // make one. Include both used and unused functions.
            for (func = DfFunctionsHead, count = 0; func is not null; func = func.Funcnext)
            {
                if (func.Address == DF_NOT_IN_FUNCTION) continue;
                count++;
            }
            DfFunctionsSortedCount = count;

            DfFunctionsSorted = DfFunctionsSortedCount == 0 ? null
                : CallocPointers<DfFunction>(Sizeof.void_ptr, DfFunctionsSortedCount, "df function sorted table");

            for (func = DfFunctionsHead, count = 0; func is not null; func = func.Funcnext)
            {
                if (func.Address == DF_NOT_IN_FUNCTION) continue;
                DfFunctionsSorted![count] = func;
                count++;
            }
        }

        // Do a binary search. Maintain beg <= res < end, where res is the function
        // containing the desired address.
        beg = 0;
        end = DfFunctionsSortedCount;

        // Set stripped flag until we decide on a non-stripped function.
        stripped = TRUE;

        while (true)
        {
            int @new;
            if (beg >= end)
            {
                Error("DF: offset_for_code_offset: Could not locate address.");
                return 0;
            }
            if (beg + 1 == end)
            {
                func = DfFunctionsSorted![beg]!;
                if (func.Usage == 0)
                    return 0;
                stripped = FALSE;
                return func.Newaddress + (offset - func.Address);
            }
            @new = (beg + end) / 2;
            if (@new <= beg || @new >= end)
                CompilerError("DF: binary search went off the rails");

            func = DfFunctionsSorted![@new]!;
            if (offset >= func.Address)
            {
                if (offset < func.Address + func.Length)
                {
                    // We don't need to loop further; decide here.
                    if (func.Usage == 0)
                        return 0;
                    stripped = FALSE;
                    return func.Newaddress + (offset - func.Address);
                }
                beg = @new;
            }
            else
            {
                end = @new;
            }
        }
    }

    // The output_file() routines in files.c have to run down the list of functions,
    // deciding who is in and who is out: set up with df_prepare_function_iterate(),
    // then repeatedly call df_next_function_iterate().

    /// <summary>C: <c>df_prepare_function_iterate</c></summary>
    internal void DfPrepareFunctionIterate()
    {
        DfIterator = DfFunctionsHead;
        if (DfIterator is null || DfIterator.Address != DF_NOT_IN_FUNCTION)
        {
            CompilerError("DF: Global namespace entry is not at the head of the chain.");
            return;
        }
        if (DfIterator.Funcnext is null || DfIterator.Funcnext.Address != 0)
        {
            CompilerError("DF: First function entry is not second in the chain.");
            return;
        }
    }

    /// <summary>
    /// C: <c>df_next_function_iterate</c>: the end of the next function, and whether the
    /// next function is used (live).
    /// </summary>
    internal uint DfNextFunctionIterate(ref int funcused)
    {
        if (DfIterator is not null)
            DfIterator = DfIterator.Funcnext;
        if (DfIterator is null)
        {
            funcused = TRUE;
            return DfTotalSizeBeforeStripping + 1;
        }
        funcused = DfIterator.Usage != 0 ? 1 : 0;
        return DfIterator.Address + DfIterator.Length;
    }

    // ---- Data structure management routines

    /// <summary>C: <c>init_symbols_vars</c></summary>
    internal void InitSymbolsVars()
    {
        Symbols = null!;
        StartOfList = null!;
        SymbolDebugInfo = null!;
        TempSymbolBuf = CStr.Null;

        SymbolNameSpaceChunks = null!;
        NoSymbolNameSpaceChunks = 0;
        SymbolsFreeSpace = CStr.Null;
        SymbolsCeiling = CStr.Null;

        NoSymbols = 0;

        SymbolReplacements = null;
        SymbolReplacementsCount = 0;
        SymbolReplacementsSize = 0;

        MakeCaseConversionGrid();

        TrackUnusedRoutines = WARN_UNUSED_ROUTINES != 0 || OMIT_UNUSED_ROUTINES != 0 ? 1 : 0;
        DfTablesClosed = FALSE;
        DfSymbolMap = null;
        DfFunctions = null;
        DfFunctionsHead = null;
        DfFunctionsTail = null;
        DfCurrentFunction = null;
        DfFunctionsSorted = null;
        DfFunctionsSortedCount = 0;
    }

    /// <summary>C: <c>symbols_begin_pass</c></summary>
    internal void SymbolsBeginPass()
    {
        DfTotalSizeBeforeStripping = 0;
        DfTotalSizeAfterStripping = 0;
        DfDontNoteGlobalSymbols = FALSE;
        DfIterator = null;
    }

    /// <summary>C: <c>symbols_allocate_arrays</c></summary>
    internal void SymbolsAllocateArrays()
    {
        InitialiseMemoryList<Symbolinfo>(SymbolsMemlist, Sizeof.symbolinfo, 6400, v => Symbols = v!, "symbols");
        if (DebugfileSwitch != 0)
        {
            InitialiseMemoryList<Symboldebuginfo>(SymbolDebugInfoMemlist, Sizeof.symboldebuginfo, 6400, v => SymbolDebugInfo = v!,
                "symbol debug backpatch info");
        }

        InitialiseMemoryList<byte>(TempSymbolBufMemlist, 1, 64, v => TempSymbolBuf = new CStr(v), "temporary symbol name");

        StartOfList = MyCalloc<int>(Sizeof.int32, HASH_TAB_SIZE, "hash code list beginnings")!;

        InitialiseMemoryList<CStr>(SymbolNameSpaceChunksMemlist, Sizeof.char_ptr, 32, v => SymbolNameSpaceChunks = v!,
            "symbol names chunk addresses");

        if (TrackUnusedRoutines != 0)
        {
            DfTablesClosed = FALSE;

            DfSymbolMap = CallocPointers<DfReference>(Sizeof.void_ptr, DF_SYMBOL_HASH_BUCKETS, "df symbol-map hash table");

            DfFunctions = CallocPointers<DfFunction>(Sizeof.void_ptr, DF_FUNCTION_HASH_BUCKETS, "df function hash table");
            DfFunctionsHead = null;
            DfFunctionsTail = null;

            DfFunctionsSorted = null;
            DfFunctionsSortedCount = 0;

            DfNoteFunctionStart("<global namespace>", DF_NOT_IN_FUNCTION, FALSE, BlankBriefLocation);
            DfNoteFunctionEnd(DF_NOT_IN_FUNCTION);
            // Now df_current_function is df_functions_head.
        }

        InitSymbolBanks();
        StockupSymbols();

        // Allocated as needed
        SymbolReplacements = null;

        // Allocated during story file construction, not now
        IndividualNameStrings = null!;
        AttributeNameStrings = null!;
        ActionNameStrings = null!;
        ArrayNameStrings = null!;
    }

    /// <summary>C: <c>symbols_free_arrays</c></summary>
    internal void SymbolsFreeArrays()
    {
        int i;

        for (i = 0; i < NoSymbolNameSpaceChunks; i++)
            MyFree(ref SymbolNameSpaceChunks[i], "symbol names chunk");

        DeallocateMemoryList(SymbolNameSpaceChunksMemlist);

        DeallocateMemoryList(SymbolsMemlist);
        if (DebugfileSwitch != 0)
            DeallocateMemoryList(SymbolDebugInfoMemlist);
        DeallocateMemoryList(TempSymbolBufMemlist);

        int[]? sol = StartOfList;
        MyFree(ref sol, "hash code list beginnings");
        StartOfList = null!;

        if (SymbolReplacements is not null)
            MyFree(ref SymbolReplacements, "symbol replacement table");

        if (DfSymbolMap is not null)
        {
            for (i = 0; i < DF_SYMBOL_HASH_BUCKETS; i++)
            {
                var ent = DfSymbolMap[i];
                while (ent is not null)
                {
                    var next = ent.Next;
                    FreeOne(ref ent, "df symbol map entry");
                    ent = next;
                }
            }
            MyFree(ref DfSymbolMap, "df symbol-map hash table");
        }
        if (DfFunctionsSorted is not null)
        {
            // (Upstream frees df_functions here, under this label, rather than
            // df_functions_sorted, so the function entries below are never freed.)
            MyFree(ref DfFunctions, "df function sorted table");
        }
        if (DfFunctions is not null)
        {
            for (i = 0; i < DF_FUNCTION_HASH_BUCKETS; i++)
            {
                var func = DfFunctions[i];
                while (func is not null)
                {
                    var next = func.Next;
                    FreeOne(ref func, "df function entry");
                    func = next;
                }
            }
            MyFree(ref DfFunctions, "df function hash table");
        }
        DfFunctionsHead = null;
        DfFunctionsTail = null;

        FreeNameStrings(ref IndividualNameStrings, "property name strings");
        FreeNameStrings(ref ActionNameStrings, "action name strings");
        FreeNameStrings(ref AttributeNameStrings, "attribute name strings");
        FreeNameStrings(ref ArrayNameStrings, "array name strings");
    }

    private void FreeNameStrings(ref int[] field, CStr whatitwas)
    {
        if (field is not null)
        {
            int[]? a = field;
            MyFree(ref a, whatitwas);
            field = null!;
        }
    }
}
