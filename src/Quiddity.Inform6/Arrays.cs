// Ported from Inform 6.45: arrays.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/* ------------------------------------------------------------------------- */
/*   "arrays" :  Parses array declarations and constructs arrays from them;  */
/*               likewise global variables, which are in some ways a         */
/*               simpler form of the same thing.                             */
/* ------------------------------------------------------------------------- */

public sealed partial class Inform6Compiler
{
    /* ------------------------------------------------------------------------- */
    /*   Arrays defined below:                                                   */
    /*                                                                           */
    /*    uchar  dynamic_array_area[]         Initial values for the bytes of    */
    /*                                        the dynamic array area             */
    /*    uchar  static_array_area[]          Initial values for the bytes of    */
    /*                                        the static array area              */
    /*    int32  global_initial_value[n]      The initialised value of the nth   */
    /*                                        global variable (counting 0 - 239, */
    /*                                        or higher for Glulx)               */
    /*                                                                           */
    /*   The "dynamic array area" is the Z-machine area holding the current      */
    /*   values of the global variables (in 240x2 = 480 bytes) followed by any   */
    /*   (dynamic) arrays which may be defined.                                  */
    /*                                                                           */
    /*   In Glulx, we don't keep the global variables in dynamic_array_area.     */
    /*   Array data starts at the start.                                         */
    /*                                                                           */
    /*   We can also store arrays (but not globals) into static memory (ROM).    */
    /*   The storage for these goes, unsurprisingly, into static_array_area.     */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>uchar * dynamic_array_area</c></summary>
    internal CStr DynamicArrayArea;

    /// <summary>C: <c>memory_list dynamic_array_area_memlist</c></summary>
    internal MemoryList DynamicArrayAreaMemlist = new();

    /// <summary>C: <c>int dynamic_array_area_size</c>: size in bytes.</summary>
    internal int DynamicArrayAreaSize;

    /// <summary>C: <c>assembly_operand * global_initial_value</c>: allocated to no_globals.</summary>
    internal AssemblyOperand[] GlobalInitialValue = null!;

    /// <summary>C: <c>static memory_list global_initial_value_memlist</c></summary>
    internal MemoryList GlobalInitialValueMemlist = new();

    /// <summary>
    /// C: <c>int no_globals</c>: number of global variables used by the programmer
    /// (Inform itself uses the top seven -- but these do not count). In Glulx, Inform
    /// uses the bottom ten.
    /// </summary>
    internal int NoGlobals;

    /// <summary>C: <c>uchar * static_array_area</c></summary>
    internal CStr StaticArrayArea;

    /// <summary>C: <c>memory_list static_array_area_memlist</c></summary>
    internal MemoryList StaticArrayAreaMemlist = new();

    /// <summary>C: <c>int static_array_area_size</c></summary>
    internal int StaticArrayAreaSize;

    /// <summary>C: <c>int no_arrays</c></summary>
    internal int NoArrays;

    /// <summary>C: <c>arrayinfo * arrays</c></summary>
    internal Arrayinfo[] Arrays = null!;

    /// <summary>C: <c>static memory_list arrays_memlist</c></summary>
    internal MemoryList ArraysMemlist = new();

    /// <summary>C: <c>static int array_entry_size</c>: 1 for byte array, 2 for word array (4 in Glulx).</summary>
    internal int ArrayEntrySize;

    /// <summary>
    /// C: <c>static int array_base</c>: offset in dynamic array area of the array being
    /// constructed. During the same time, dynamic_array_area_size is the offset of the
    /// initial entry in the array: so for "table" and "string" arrays, these numbers are
    /// different (by 2 and 1 bytes resp).
    /// </summary>
    internal int ArrayBase;

    /// <summary>C: <c>static memory_list current_array_name</c>: the name of the global or array currently being compiled.</summary>
    internal MemoryList CurrentArrayName = new();

    /* In Z-code, the built-in globals may be numbered differently depending
       on the version and the ZCODE_COMPACT_GLOBALS option. Here we store
       the Z-code global index for each variable.
    */

    /// <summary>C: <c>int globalv_z_temp_var1</c></summary>
    internal int GlobalvZTempVar1;

    /// <summary>C: <c>int globalv_z_temp_var2</c></summary>
    internal int GlobalvZTempVar2;

    /// <summary>C: <c>int globalv_z_temp_var3</c></summary>
    internal int GlobalvZTempVar3;

    /// <summary>C: <c>int globalv_z_temp_var4</c></summary>
    internal int GlobalvZTempVar4;

    /// <summary>C: <c>int globalv_z_sw__var</c></summary>
    internal int GlobalvZSwVar;

    /// <summary>C: <c>int globalv_z_self</c></summary>
    internal int GlobalvZSelf;

    /// <summary>C: <c>int globalv_z_sender</c></summary>
    internal int GlobalvZSender;

    /* The range of global variables available to the user. These will be set
       to avoid globalv_z_temp_var1..globalv_z_sender.
       To make things just a bit confusing, zcode_user_global_start_no is in
       the 0..239 range. zcode_highest_allowed_global, and the values above,
       are shifted by 16. (Remember that variable indexes 0-15 are reserved
       for the stack pointer and locals.)
    */

    /// <summary>C: <c>int zcode_user_global_start_no</c></summary>
    internal int ZcodeUserGlobalStartNo;

    /// <summary>C: <c>int zcode_highest_allowed_global</c></summary>
    internal int ZcodeHighestAllowedGlobal;

    /// <summary>
    /// C: <c>finish_array</c>. Complete the array. Fill in the size field (if it has one)
    /// and advance foo_array_area_size.
    /// </summary>
    internal void FinishArray(int i, int is_static)
    {
        CStr area;
        int area_size;

        if (is_static == 0)
        {
            EnsureMemoryListAvailable(DynamicArrayAreaMemlist, DynamicArrayAreaSize + ArrayBase + 1 * ArrayEntrySize);
            area = DynamicArrayArea;
            area_size = DynamicArrayAreaSize;
        }
        else
        {
            EnsureMemoryListAvailable(StaticArrayAreaMemlist, StaticArrayAreaSize + ArrayBase + 1 * ArrayEntrySize);
            area = StaticArrayArea;
            area_size = StaticArrayAreaSize;
        }

        if (i == 0)
        {
            Error("An array must have at least one entry");
        }

        /*  Write the array size into the 0th byte/word of the array, if it's
            a "table" or "string" array                                          */
        if (GlulxMode == 0)
        {
            if (ArrayBase != area_size)
            {
                if (area_size - ArrayBase == 2)
                {
                    area[ArrayBase] = (byte)(i / 256);
                    area[ArrayBase + 1] = (byte)(i % 256);
                }
                else
                {
                    if (i >= 256)
                        Error("A 'string' array can have at most 256 entries");
                    area[ArrayBase] = (byte)i;
                }
            }
        }
        else
        {
            if (ArrayBase != area_size)
            {
                if (area_size - ArrayBase == 4)
                {
                    area[ArrayBase] = (byte)((i >> 24) & 0xFF);
                    area[ArrayBase + 1] = (byte)((i >> 16) & 0xFF);
                    area[ArrayBase + 2] = (byte)((i >> 8) & 0xFF);
                    area[ArrayBase + 3] = (byte)(i & 0xFF);
                }
                else
                {
                    if (i >= 256)
                        Error("A 'string' array can have at most 256 entries");
                    area[ArrayBase] = (byte)i;
                }
            }
        }

        /*  Move on the static/dynamic array size so that it now points to the
            next available free space  */

        if (is_static == 0)
        {
            DynamicArrayAreaSize += i * ArrayEntrySize;
        }
        else
        {
            StaticArrayAreaSize += i * ArrayEntrySize;
        }
    }

    /// <summary>
    /// C: <c>array_entry</c>. Fill in array entry i (in either the static or dynamic area).
    /// When this is called, foo_array_area_size is the end of the previous array; we're
    /// writing after that.
    /// </summary>
    internal void ArrayEntry(int i, int is_static, AssemblyOperand VAL)
    {
        CStr area;
        int area_size;

        if (is_static == 0)
        {
            EnsureMemoryListAvailable(DynamicArrayAreaMemlist, DynamicArrayAreaSize + (i + 1) * ArrayEntrySize);
            area = DynamicArrayArea;
            area_size = DynamicArrayAreaSize;
        }
        else
        {
            EnsureMemoryListAvailable(StaticArrayAreaMemlist, StaticArrayAreaSize + (i + 1) * ArrayEntrySize);
            area = StaticArrayArea;
            area_size = StaticArrayAreaSize;
        }

        if (GlulxMode == 0)
        {
            /* Array entry i (initial entry has i=0) is set to Z-machine value j */

            if (ArrayEntrySize == 1)
            {
                area[area_size + i] = (byte)(VAL.Value % 256);

                if (VAL.Marker != 0)
                {
                    Error("Entries in byte arrays and strings must be known constants");
                }
                /*  If the entry is too large for a byte array, issue a warning
                    and truncate the value */
                else if (VAL.Value >= 256)
                {
                    Warning("Entry in '->', 'string' or 'buffer' array not in range 0 to 255");
                }
            }
            else
            {
                int addr = area_size + 2 * i;
                area[addr] = (byte)(VAL.Value / 256);
                area[addr + 1] = (byte)(VAL.Value % 256);
                if (VAL.Marker != 0)
                {
                    if (is_static == 0)
                    {
                        BackpatchZmachine(VAL.Marker, DYNAMIC_ARRAY_ZA, addr);
                    }
                    else
                    {
                        BackpatchZmachine(VAL.Marker, STATIC_ARRAY_ZA, addr);
                    }
                }
            }
        }
        else
        {
            /*  Array entry i (initial entry has i=0) is set to value j  */

            if (ArrayEntrySize == 1)
            {
                area[area_size + i] = (byte)(VAL.Value & 0xFF);

                if (VAL.Marker != 0)
                {
                    Error("Entries in byte arrays and strings must be known constants");
                }
                /*  If the entry is too large for a byte array, issue a warning
                    and truncate the value  */
                else if (VAL.Value >= 256)
                {
                    Warning("Entry in '->', 'string' or 'buffer' array not in range 0 to 255");
                }
            }
            else if (ArrayEntrySize == 4)
            {
                int addr = area_size + 4 * i;
                area[addr] = (byte)((VAL.Value >> 24) & 0xFF);
                area[addr + 1] = (byte)((VAL.Value >> 16) & 0xFF);
                area[addr + 2] = (byte)((VAL.Value >> 8) & 0xFF);
                area[addr + 3] = (byte)(VAL.Value & 0xFF);
                if (VAL.Marker != 0)
                {
                    if (is_static == 0)
                    {
                        BackpatchZmachine(VAL.Marker, DYNAMIC_ARRAY_ZA, addr);
                    }
                    else
                    {
                        /* We can't use backpatch_zmachine() because that only applies to RAM. Instead we add an entry to staticarray_backpatch_table.
                           A backpatch entry is five bytes: *_MV followed by the array offset (in static array area). */
                        if (BpatchTraceSetting >= 2)
                            Printf("BP added: MV %d staticarray %04x\n", VAL.Marker, addr);
                        EnsureMemoryListAvailable(StaticarrayBackpatchTableMemlist, StaticarrayBackpatchSize + 5);
                        StaticarrayBackpatchTable[StaticarrayBackpatchSize++] = (byte)VAL.Marker;
                        StaticarrayBackpatchTable[StaticarrayBackpatchSize++] = (byte)((addr >> 24) & 0xFF);
                        StaticarrayBackpatchTable[StaticarrayBackpatchSize++] = (byte)((addr >> 16) & 0xFF);
                        StaticarrayBackpatchTable[StaticarrayBackpatchSize++] = (byte)((addr >> 8) & 0xFF);
                        StaticarrayBackpatchTable[StaticarrayBackpatchSize++] = (byte)(addr & 0xFF);
                    }
                }
            }
            else
            {
                Error("Somehow created an array of shorts");
            }
        }
    }

    /* ------------------------------------------------------------------------- */
    /*   Global and Array directives.                                            */
    /*                                                                           */
    /*      Global <variablename> [ [=] <value> ]                                */
    /*                                                                           */
    /*      Array <arrayname> [static] <array specification>                     */
    /*                                                                           */
    /*   where an array specification is:                                        */
    /*                                                                           */
    /*      | ->       |  <number-of-entries>                                    */
    /*      | -->      |  <entry-1> ... <entry-n>                                */
    /*      | string   |  [ <entry-1> [;] <entry-2> ... <entry-n> ];             */
    /*      | table                                                              */
    /*      | buffer                                                             */
    /*                                                                           */
    /*   The "static" keyword (arrays only) places the array in static memory.   */
    /*                                                                           */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>set_variable_value</c>.</summary>
    internal void SetVariableValue(int i, int v)
    {
        /* This isn't currently called to create a new global, but it has
           been used that way within living memory. So we call ensure. */
        EnsureMemoryListAvailable(GlobalInitialValueMemlist, i + 1);
        SetConstantOtv(ref GlobalInitialValue[i], v);
    }

    /// <summary>C: <c>ensure_builtin_globals</c>.</summary>
    internal void EnsureBuiltinGlobals()
    {
        /* A corner case: in v3 ZCODE_COMPACT_GLOBALS mode, we might not
           have allocated enough globals to hit the "skip ahead 7" point.
           Adjust the global count to ensure that the built-ins are
           reserved.
           In all other cases, this does nothing and can be peacefully
           ignored. */

        if (GlulxMode == 0 && ZCODE_COMPACT_GLOBALS != 0 && VersionNumber <= 3 && NoGlobals < 10)
        {
            NoGlobals = 10;
        }
    }

    /*  There are four ways to initialise arrays:                                */

    private const int UNSPECIFIED_AI = -1;
    private const int NULLS_AI = 0;
    private const int DATA_AI = 1;
    private const int ASCII_AI = 2;
    private const int BRACKET_AI = 3;

    /// <summary>The text held by <c>current_array_name</c>, a memory list of chars.</summary>
    private CStr CurrentArrayNameText => new((byte[]?)CurrentArrayName.Data);

    /// <summary>C: <c>make_global</c>.</summary>
    internal void MakeGlobal()
    {
        int i;
        int name_length;
        AssemblyOperand AO;

        int globalnum;
        int global_symbol;
        int redefining = 0;
        DebugLocationBeginning beginning_debug_location =
            GetTokenLocationBeginning();

        DirectiveKeywords.Enabled = 0;
        GetNextToken();
        i = TokenValue;
        global_symbol = i;

        name_length = C.Strlen(TokenText) + 1;
        EnsureMemoryListAvailable(CurrentArrayName, name_length);
        C.Strncpy(CurrentArrayNameText, TokenText, name_length);

        if ((TokenType == SYMBOL_TT) && (Symbols[i].Type == GLOBAL_VARIABLE_T))
        {
            globalnum = Symbols[i].Value - MAX_LOCAL_VARIABLES;
            redefining = 1;
            goto RedefinitionOfGlobalVar;
        }

        if (TokenType != SYMBOL_TT)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("new global variable name");
            PanicModeErrorRecovery(); return;
        }

        if ((Symbols[i].Flags & UNKNOWN_SFLAG) == 0)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfSymbolError("new global variable name", TokenText, Typename(Symbols[i].Type), Symbols[i].Line);
            PanicModeErrorRecovery(); return;
        }

        if ((Symbols[i].Flags & USED_SFLAG) != 0)
            ErrorNamed("Variable must be defined before use:", TokenText);

        DirectiveKeywords.Enabled = 1;
        GetNextToken();
        DirectiveKeywords.Enabled = 0;
        if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == STATIC_DK))
        {
            Error("Global variables cannot be static");
        }
        else
        {
            PutTokenBack();
        }

        if (GlulxMode == 0 && ZCODE_COMPACT_GLOBALS != 0 && VersionNumber <= 3 && NoGlobals == 3)
        {
            /* Special handling for ZCODE_COMPACT_GLOBALS in z3.
               Because z3 requires that the first three globals contain
               location, turns and score, we've let those be user globals.
               Now we've reached globalv_z_temp_var1, so we skip ahead
               7. */
            NoGlobals += 7;
        }

        if (GlulxMode == 0 && NoGlobals == (233 + ZcodeUserGlobalStartNo))
        {
            DiscardTokenLocation(beginning_debug_location);
            Error("All 233 global variables already declared");
            PanicModeErrorRecovery();
            return;
        }

        globalnum = NoGlobals;

        EnsureMemoryListAvailable(VariablesMemlist, MAX_LOCAL_VARIABLES + NoGlobals + 1);
        Variables[MAX_LOCAL_VARIABLES + NoGlobals].Token = i;
        Variables[MAX_LOCAL_VARIABLES + NoGlobals].Usage = 0;
        AssignSymbol(i, MAX_LOCAL_VARIABLES + NoGlobals, GLOBAL_VARIABLE_T);

        EnsureMemoryListAvailable(GlobalInitialValueMemlist, NoGlobals + 1);
        SetConstantOtv(ref GlobalInitialValue[NoGlobals], 0);
        NoGlobals++;

        DirectiveKeywords.Enabled = 1;

    RedefinitionOfGlobalVar:

        GetNextToken();

        if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
        {
            /* No initial value. (If redefining, we let the previous initial value
               stand.) */
            PutTokenBack();
            if (DebugfileSwitch != 0)
            {
                CStr global_name = CurrentArrayNameText;
                DebugFilePrintf("<global-variable>");
                DebugFilePrintf("<identifier>%s</identifier>", global_name);
                DebugFilePrintf("<address>");
                WriteDebugGlobalBackpatch(Symbols[global_symbol].Value);
                DebugFilePrintf("</address>");
                WriteDebugLocations(GetTokenLocationEnd(beginning_debug_location));
                DebugFilePrintf("</global-variable>");
            }
            return;
        }

        if (((TokenType == SEP_TT) && (TokenValue == ARROW_SEP))
            || ((TokenType == SEP_TT) && (TokenValue == DARROW_SEP))
            || ((TokenType == DIR_KEYWORD_TT) && (TokenValue == STRING_DK))
            || ((TokenType == DIR_KEYWORD_TT) && (TokenValue == TABLE_DK))
            || ((TokenType == DIR_KEYWORD_TT) && (TokenValue == BUFFER_DK)))
        {
            Error("use 'Array' to define arrays, not 'Global'");
            return;
        }

        /* Skip "=" if present. */
        if (!((TokenType == SEP_TT) && (TokenValue == SETEQUALS_SEP)))
            PutTokenBack();

        AO = ParseExpression(CONSTANT_CONTEXT);

        /* globalnum is a uint32 in upstream, compared with a size_t */
        if ((uint)globalnum >= (uint)GlobalInitialValueMemlist.Count)
            CompilerError("Globalnum out of range");

        if (redefining != 0)
        {
            /* We permit a global to be redefined to the exact same value. */
            if (OperandsIdentical(in AO, in GlobalInitialValue[globalnum]) != 0)
            {
                /* The value and backpatch (and debug output) are already
                   set up, so we're done. */
                return;
            }

            /* We permit a zero global to be redefined, because (sigh)
               we can't distinguish "Global g;" from "Global g=0;" after
               the fact. */
            if (IsConstantOt(GlobalInitialValue[globalnum].Type) == 0
                || GlobalInitialValue[globalnum].Value != 0)
            {
                /* Replacing a nonzero value is not allowed. */
                EbfSymbolError("global variable with a different value", Symbols[i].Name, Typename(Symbols[i].Type), Symbols[i].Line);
                return;
            }

            /* Fall through and replace the zero with the new value.
               (Note that we wind up with two debug file entries, which is
               not great. But we need to write out the new initial value
               somehow.) */
        }

        /* This error should have been caught above, but we'll check a different
           way just in case. (Prevents a backpatch error later.) */
        if (GlobalInitialValue[globalnum].Marker != 0)
        {
            Error("A global which has been defined as a non-constant cannot later be redefined");
            return;
        }

        if (GlulxMode == 0)
        {
            if (AO.Marker != 0)
                BackpatchZmachine(AO.Marker, DYNAMIC_ARRAY_ZA, 2 * globalnum);
        }
        else
        {
            if (AO.Marker != 0)
                BackpatchZmachine(AO.Marker, GLOBALVAR_ZA, 4 * globalnum);
        }

        GlobalInitialValue[globalnum] = AO;

        if (DebugfileSwitch != 0)
        {
            CStr global_name = CurrentArrayNameText;
            DebugFilePrintf("<global-variable>");
            DebugFilePrintf("<identifier>%s</identifier>", global_name);
            DebugFilePrintf("<address>");
            WriteDebugGlobalBackpatch(Symbols[global_symbol].Value);
            DebugFilePrintf("</address>");
            WriteDebugLocations(GetTokenLocationEnd(beginning_debug_location));
            DebugFilePrintf("</global-variable>");
        }
    }

    /// <summary>C: <c>make_array</c>.</summary>
    internal void MakeArray()
    {
        int i;
        int name_length;
        int array_type, data_type;
        int is_static = 0;
        AssemblyOperand AO = default;

        int extraspace;

        int global_symbol;
        DebugLocationBeginning beginning_debug_location =
            GetTokenLocationBeginning();

        DirectiveKeywords.Enabled = 0;
        GetNextToken();
        i = TokenValue;
        global_symbol = i;

        name_length = C.Strlen(TokenText) + 1;
        EnsureMemoryListAvailable(CurrentArrayName, name_length);
        C.Strncpy(CurrentArrayNameText, TokenText, name_length);

        if (TokenType != SYMBOL_TT)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("new array name");
            PanicModeErrorRecovery(); return;
        }

        if ((Symbols[i].Flags & UNKNOWN_SFLAG) == 0)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfSymbolError("new array name", TokenText, Typename(Symbols[i].Type), Symbols[i].Line);
            PanicModeErrorRecovery(); return;
        }

        DirectiveKeywords.Enabled = 1;
        GetNextToken();
        DirectiveKeywords.Enabled = 0;
        if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == STATIC_DK))
        {
            is_static = 1;
        }
        else
        {
            PutTokenBack();
        }

        if (is_static == 0)
        {
            AssignSymbol(i, DynamicArrayAreaSize, ARRAY_T);
        }
        else
        {
            AssignSymbol(i, StaticArrayAreaSize, STATIC_ARRAY_T);
        }
        EnsureMemoryListAvailable(ArraysMemlist, NoArrays + 1);
        Arrays[NoArrays].Symbol = i;

        DirectiveKeywords.Enabled = 1;

        GetNextToken();

        if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("array definition");
            PutTokenBack();
            return;
        }

        array_type = BYTE_ARRAY; data_type = UNSPECIFIED_AI;

        /* The keywords "data", "initial", and "initstr" used to be accepted
           here -- but only in a Global directive, not Array. The Global directive
           no longer calls here, so those keywords are now (more) obsolete.
        */

        if ((TokenType == SEP_TT) && (TokenValue == ARROW_SEP))
            array_type = BYTE_ARRAY;
        else if ((TokenType == SEP_TT) && (TokenValue == DARROW_SEP))
            array_type = WORD_ARRAY;
        else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == STRING_DK))
            array_type = STRING_ARRAY;
        else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == TABLE_DK))
            array_type = TABLE_ARRAY;
        else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == BUFFER_DK))
            array_type = BUFFER_ARRAY;
        else
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("'->', '-->', 'string', 'table' or 'buffer'");
            PanicModeErrorRecovery();
            return;
        }

        ArrayEntrySize = 1;
        if ((array_type == WORD_ARRAY) || (array_type == TABLE_ARRAY))
            ArrayEntrySize = WORDSIZE;

        GetNextToken();
        if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
        {
            DiscardTokenLocation(beginning_debug_location);
            Error("No array size or initial values given");
            PutTokenBack();
            return;
        }

        switch (data_type)
        {
            case UNSPECIFIED_AI:
                if ((TokenType == SEP_TT) && (TokenValue == OPEN_SQUARE_SEP))
                    data_type = BRACKET_AI;
                else
                {
                    data_type = NULLS_AI;
                    if (TokenType == DQ_TT) data_type = ASCII_AI;
                    GetNextToken();
                    if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
                        data_type = DATA_AI;
                    PutTokenBack();
                    PutTokenBack();
                }
                break;
            case NULLS_AI: ObsoleteWarning("use '->' instead of 'data'"); break;
            case DATA_AI: ObsoleteWarning("use '->' instead of 'initial'"); break;
            case ASCII_AI: ObsoleteWarning("use '->' instead of 'initstr'"); break;
        }

        /*  Leave room to write the array size in later, if string/table array   */

        extraspace = 0;
        if ((array_type == STRING_ARRAY) || (array_type == TABLE_ARRAY))
            extraspace += ArrayEntrySize;
        if (array_type == BUFFER_ARRAY)
            extraspace += WORDSIZE;

        if (is_static == 0)
        {
            ArrayBase = DynamicArrayAreaSize;
            DynamicArrayAreaSize += extraspace;
        }
        else
        {
            ArrayBase = StaticArrayAreaSize;
            StaticArrayAreaSize += extraspace;
        }

        Arrays[NoArrays].Type = array_type;
        Arrays[NoArrays].Loc = is_static;

        /* Note that, from this point, we must continue through finish_array().
           Exiting this routine on error causes problems. */

        switch (data_type)
        {
            case NULLS_AI:

                AO = ParseExpression(CONSTANT_CONTEXT);

            CalculatedArraySize:

                if (AO.Marker != 0)
                {
                    Error("Array sizes must be known now, not defined later");
                    break;
                }

                if (GlulxMode == 0)
                {
                    if ((AO.Value <= 0) || (AO.Value >= 32768))
                    {
                        Error("An array must have between 1 and 32767 entries");
                        AO.Value = 1;
                    }
                }
                else
                {
                    if (AO.Value <= 0 || (AO.Value & unchecked((int)0x80000000)) != 0)
                    {
                        Error("An array may not have 0 or fewer entries");
                        AO.Value = 1;
                    }
                }

                {
                    for (i = 0; i < AO.Value; i++) ArrayEntry(i, is_static, ZeroOperand);
                }
                break;

            case DATA_AI:

                /*  In this case the array is initialised to the sequence of
                    constant values supplied on the same line                    */

                i = 0;
                do
                {
                    /* This isn't the start of a statement, but it's safe to
                       release token texts anyway. Expressions in an array
                       list are independent of each other. */
                    ReleaseTokenTexts();
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                        break;

                    if ((TokenType == SEP_TT)
                        && ((TokenValue == OPEN_SQUARE_SEP)
                            || (TokenValue == CLOSE_SQUARE_SEP)))
                    {
                        DiscardTokenLocation(beginning_debug_location);
                        Error("Missing ';' to end the initial array values before \"[\" or \"]\"");
                    }
                    PutTokenBack();

                    AO = ParseExpression(ARRAY_CONTEXT);
                    if (AO.Marker == ERROR_MV)
                        break;

                    if (i == 0)
                    {
                        GetNextToken();
                        PutTokenBack();
                        if ((TokenType == SEP_TT)
                            && (TokenValue == SEMICOLON_SEP))
                        {
                            data_type = NULLS_AI;
                            goto CalculatedArraySize;
                        }
                    }

                    ArrayEntry(i, is_static, AO);
                    i++;
                } while (true);
                PutTokenBack();
                break;

            case ASCII_AI:

                /*  In this case the array is initialised to the ASCII values of
                    the characters of a given "quoted string"                    */

                GetNextToken();
                if (TokenType != DQ_TT)
                {
                    EbfCurtokenError("literal text in double-quotes");
                    TokenText = "error";
                }

                {
                    AssemblyOperand chars = default;

                    int j;
                    INITAO(ref chars);
                    for (i = 0, j = 0; TokenText[j] != 0; i++, j += TextualFormLength)
                    {
                        int unicode; int zscii;
                        unicode = TextToUnicode(TokenText + j);
                        if (GlulxMode != 0)
                        {
                            if (ArrayEntrySize == 1 && (unicode < 0 || unicode >= 256))
                            {
                                Error("Unicode characters beyond Latin-1 cannot be used in a byte array");
                            }
                            else
                            {
                                chars.Value = unicode;
                            }
                        }
                        else  /* Z-code */
                        {
                            zscii = UnicodeToZscii(unicode);
                            if ((zscii != 5) && (zscii < 0x100)) chars.Value = zscii;
                            else
                            {
                                UnicodeCharError("Character can only be used if declared in advance as part of 'Zcharacter table':", unicode);
                                chars.Value = '?';
                            }
                        }
                        chars.Marker = 0;
                        SetConstantOt(ref chars);
                        ArrayEntry(i, is_static, chars);
                    }
                }
                break;

            case BRACKET_AI:

                /*  In this case the array is initialised to the sequence of
                    constant values given over a whole range of compiler-lines,
                    between square brackets [ and ]                              */

                i = 0;
                while (true)
                {
                    AssemblyOperand AO1;
                    /* This isn't the start of a statement, but it's safe to
                       release token texts anyway. Expressions in an array
                       list are independent of each other. */
                    ReleaseTokenTexts();
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                        continue;
                    if ((TokenType == SEP_TT) && (TokenValue == CLOSE_SQUARE_SEP))
                        break;
                    if ((TokenType == SEP_TT) && (TokenValue == OPEN_SQUARE_SEP))
                    {   /*  Minimal error recovery: we assume that a ] has
                            been missed, and the programmer is now starting
                            a new routine                                        */

                        EbfCurtokenError("']'");
                        PutTokenBack(); break;
                    }
                    PutTokenBack();
                    AO1 = ParseExpression(ARRAY_CONTEXT);
                    if (AO1.Marker == ERROR_MV)
                        break;
                    ArrayEntry(i, is_static, AO1);
                    i++;
                }
                break;
        }

        FinishArray(i, is_static);

        if (DebugfileSwitch != 0)
        {
            int new_area_size;
            CStr global_name = CurrentArrayNameText;
            DebugFilePrintf("<array>");
            DebugFilePrintf("<identifier>%s</identifier>", global_name);
            DebugFilePrintf("<value>");
            WriteDebugArrayBackpatch(Symbols[global_symbol].Value);
            DebugFilePrintf("</value>");
            new_area_size = (is_static == 0 ? DynamicArrayAreaSize : StaticArrayAreaSize);
            DebugFilePrintf("<byte-count>%d</byte-count>", new_area_size - ArrayBase);
            DebugFilePrintf("<bytes-per-element>%d</bytes-per-element>", ArrayEntrySize);
            DebugFilePrintf("<zeroth-element-holds-length>%s</zeroth-element-holds-length>",
                (array_type == STRING_ARRAY || array_type == TABLE_ARRAY) ? "true" : "false");
            GetNextToken();
            WriteDebugLocations(GetTokenLocationEnd(beginning_debug_location));
            PutTokenBack();
            DebugFilePrintf("</array>");
        }

        if ((array_type == BYTE_ARRAY) || (array_type == WORD_ARRAY)) i--;
        if (array_type == BUFFER_ARRAY) i += WORDSIZE - 1;
        Arrays[NoArrays++].Size = i;
    }

    /// <summary>C: <c>begin_table_array</c>.</summary>
    internal int BeginTableArray()
    {
        /*  The "box" statement needs to be able to construct table
            arrays of strings like this. (Static data, but we create a dynamic
            array for maximum backwards compatibility.) */

        ArrayBase = DynamicArrayAreaSize;
        ArrayEntrySize = WORDSIZE;

        /*  Leave room to write the array size in later                          */

        DynamicArrayAreaSize += ArrayEntrySize;

        return ArrayBase;
    }

    /// <summary>C: <c>begin_word_array</c>.</summary>
    internal int BeginWordArray()
    {
        /*  The "random(a, b, ...)" function needs to be able to construct
            word arrays like this. (Static data, but we create a dynamic
            array for maximum backwards compatibility.) */

        ArrayBase = DynamicArrayAreaSize;
        ArrayEntrySize = WORDSIZE;

        return ArrayBase;
    }

    /* ========================================================================= */
    /*   Data structure management routines                                      */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>init_arrays_vars</c>.</summary>
    internal void InitArraysVars()
    {
        DynamicArrayArea = CStr.Null;
        StaticArrayArea = CStr.Null;
        Arrays = null!;
        GlobalInitialValue = null!;
        Variables = null!;

        if (GlulxMode == 0)
        {
            if (ZCODE_COMPACT_GLOBALS == 0)
            {
                /* The traditional layout for Z-code globals is that the
                   built-ins are numbered from 255 down to 249. User
                   globals run from 16 to 248. */
                GlobalvZTempVar1 = 255;
                GlobalvZTempVar2 = 254;
                GlobalvZTempVar3 = 253;
                GlobalvZTempVar4 = 252;
                GlobalvZSelf = 251;
                GlobalvZSender = 250;
                GlobalvZSwVar = 249;
                ZcodeUserGlobalStartNo = 0;
                ZcodeHighestAllowedGlobal = 249;
            }
            else
            {
                /* In the compact arrangement, the built-ins are numbered
                   16-22... */
                ZcodeHighestAllowedGlobal = 256;
                if (VersionNumber > 3)
                {
                    GlobalvZTempVar1 = 16;
                    GlobalvZTempVar2 = 17;
                    GlobalvZTempVar3 = 18;
                    GlobalvZTempVar4 = 19;
                    GlobalvZSelf = 20;
                    GlobalvZSender = 21;
                    GlobalvZSwVar = 22;
                    ZcodeUserGlobalStartNo = 7;
                }
                else
                {
                    /* ...Except that in version 3, the first three globals are
                       hard-wired to the status line (displaying the location,
                       moves, and score). So the built-ins are 19-25;
                       user globals are 16-18 and then 26+. Yes, it's messy. */
                    GlobalvZTempVar1 = 19;
                    GlobalvZTempVar2 = 20;
                    GlobalvZTempVar3 = 21;
                    GlobalvZTempVar4 = 22;
                    GlobalvZSelf = 23;
                    GlobalvZSender = 24;
                    GlobalvZSwVar = 25;
                    ZcodeUserGlobalStartNo = 0;
                }
            }
        }
        else
        {
            /* These are not used in Glulx. */
            GlobalvZTempVar1 = -1;
            GlobalvZTempVar2 = -1;
            GlobalvZTempVar3 = -1;
            GlobalvZTempVar4 = -1;
            GlobalvZSelf = -1;
            GlobalvZSender = -1;
            GlobalvZSwVar = -1;
            ZcodeUserGlobalStartNo = -1;
            ZcodeHighestAllowedGlobal = -1;
        }
    }

    /// <summary>C: <c>arrays_begin_pass</c>.</summary>
    internal void ArraysBeginPass()
    {
        int ix, totalvar;

        NoArrays = 0;
        if (GlulxMode == 0)
        {
            NoGlobals = ZcodeUserGlobalStartNo;
            /* The compiler-defined globals start at 239 and go down...
               well, they might or might not. We'll just initialize the
               entire globals list. */
            totalvar = MAX_ZCODE_GLOBAL_VARS;
        }
        else
        {
            /* The compiler-defined globals run from 0 to 10. */
            NoGlobals = 11;
            totalvar = NoGlobals;
        }

        EnsureMemoryListAvailable(GlobalInitialValueMemlist, totalvar);
        for (ix = 0; ix < totalvar; ix++)
        {
            SetConstantOtv(ref GlobalInitialValue[ix], 0);
        }

        EnsureMemoryListAvailable(VariablesMemlist, MAX_LOCAL_VARIABLES + totalvar);
        for (ix = 0; ix < MAX_LOCAL_VARIABLES + totalvar; ix++)
        {
            Variables[ix].Token = 0;
            Variables[ix].Usage = 0;
        }

        DynamicArrayAreaSize = 0;

        if (GlulxMode == 0)
        {
            /* This initial segment of dynamic_array_area is never used. It's
               notionally space for the global variables, but that data is
               kept in the global_initial_value array. Nonetheless, all the
               Z-compiler math is set up with the idea that arrays start at
               WORDSIZE * MAX_ZCODE_GLOBAL_VARS, so we need the blank segment.
            */
            DynamicArrayAreaSize = WORDSIZE * MAX_ZCODE_GLOBAL_VARS;
            EnsureMemoryListAvailable(DynamicArrayAreaMemlist, DynamicArrayAreaSize);
            for (ix = 0; ix < WORDSIZE * MAX_ZCODE_GLOBAL_VARS; ix++)
                DynamicArrayArea[ix] = 0;
        }

        StaticArrayAreaSize = 0;
    }

    /// <summary>C: <c>arrays_allocate_arrays</c>.</summary>
    internal void ArraysAllocateArrays()
    {
        InitialiseMemoryList<byte>(DynamicArrayAreaMemlist,
            Sizeof.uchar, 10000, v => DynamicArrayArea = new CStr(v),
            "dynamic array data");
        InitialiseMemoryList<byte>(StaticArrayAreaMemlist,
            Sizeof.uchar, 0, v => StaticArrayArea = new CStr(v),
            "static array data");
        InitialiseMemoryList<Arrayinfo>(ArraysMemlist,
            Sizeof.arrayinfo, 64, v => Arrays = v!,
            "array info");
        InitialiseMemoryList<AssemblyOperand>(GlobalInitialValueMemlist,
            Sizeof.assembly_operand, 200, v => GlobalInitialValue = v!,
            "global variable values");

        InitialiseMemoryList<byte>(CurrentArrayName,
            1, 32, null,
            "array name currently being defined");
    }

    /// <summary>C: <c>arrays_free_arrays</c>.</summary>
    internal void ArraysFreeArrays()
    {
        DeallocateMemoryList(DynamicArrayAreaMemlist);
        DeallocateMemoryList(StaticArrayAreaMemlist);
        DeallocateMemoryList(ArraysMemlist);
        DeallocateMemoryList(GlobalInitialValueMemlist);
        DeallocateMemoryList(CurrentArrayName);
    }
}
