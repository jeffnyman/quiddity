// Ported from Inform 6.45: bpatch.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/* ------------------------------------------------------------------------- */
/*   "bpatch" : Keeps track of, and finally acts on, backpatch markers,      */
/*              correcting symbol values not known at compilation time       */
/* ------------------------------------------------------------------------- */

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>uchar * staticarray_backpatch_table</c>: allocated to staticarray_backpatch_size.</summary>
    internal CStr StaticarrayBackpatchTable;

    /// <summary>C: <c>memory_list staticarray_backpatch_table_memlist</c></summary>
    internal MemoryList StaticarrayBackpatchTableMemlist = new();

    /// <summary>C: <c>uchar * zmachine_backpatch_table</c>: allocated to zmachine_backpatch_size.</summary>
    internal CStr ZmachineBackpatchTable;

    /// <summary>C: <c>memory_list zmachine_backpatch_table_memlist</c></summary>
    internal MemoryList ZmachineBackpatchTableMemlist = new();

    /// <summary>C: <c>uchar * zcode_backpatch_table</c>: allocated to zcode_backpatch_size.</summary>
    internal CStr ZcodeBackpatchTable;

    /// <summary>C: <c>memory_list zcode_backpatch_table_memlist</c></summary>
    internal MemoryList ZcodeBackpatchTableMemlist = new();

    /// <summary>C: <c>int32 zcode_backpatch_size</c></summary>
    internal int ZcodeBackpatchSize;

    /// <summary>C: <c>int32 staticarray_backpatch_size</c></summary>
    internal int StaticarrayBackpatchSize;

    /// <summary>C: <c>int32 zmachine_backpatch_size</c></summary>
    internal int ZmachineBackpatchSize;

    /// <summary>C: <c>int backpatch_marker</c></summary>
    internal int BackpatchMarker;

    /// <summary>C: <c>int backpatch_size</c></summary>
    internal int BackpatchSize;

    /// <summary>C: <c>int backpatch_error_flag</c></summary>
    internal int BackpatchErrorFlag;

    /* ------------------------------------------------------------------------- */
    /*   Marker values                                                           */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>describe_mv</c></summary>
    internal CStr DescribeMv(int mval)
    {
        switch (mval)
        {
            case NULL_MV: return "null";

            /*  Marker values used in ordinary story file backpatching  */

            case DWORD_MV: return "dictionary word";
            case STRING_MV: return "string literal";
            case INCON_MV: return "system constant";
            case IROUTINE_MV: return "routine";
            case VROUTINE_MV: return "veneer routine";
            case ARRAY_MV: return "internal array";
            case STATIC_ARRAY_MV: return "internal static array";
            case NO_OBJS_MV: return "the number of objects";
            case INHERIT_MV: return "inherited common p value";
            case INDIVPT_MV: return "indiv prop table address";
            case INHERIT_INDIV_MV: return "inherited indiv p value";
            case MAIN_MV: return "ref to Main";
            case SYMBOL_MV: return "ref to symbol value";

            /*  Additional marker values used in Glulx backpatching
                (IDENT_MV is not really used at all any more) */

            case VARIABLE_MV: return "global variable";
            case IDENT_MV: return "prop identifier number";
            case ACTION_MV: return "action";
            case OBJECT_MV: return "internal object";

            /* Only occurs secondary to another reported error */
            case ERROR_MV: return "error";
        }
        return "** No such MV **";
    }

    /// <summary>C: <c>describe_mv_short</c></summary>
    internal CStr DescribeMvShort(int mval)
    {
        switch (mval)
        {
            case NULL_MV: return "";

            /*  Marker values used in ordinary story file backpatching  */

            case DWORD_MV: return "dict";
            case STRING_MV: return "str";
            case INCON_MV: return "syscon";
            case IROUTINE_MV: return "rtn";
            case VROUTINE_MV: return "vrtn";
            case ARRAY_MV: return "arr";
            case STATIC_ARRAY_MV: return "stat-arr";
            case NO_OBJS_MV: return "obj-count";
            case INHERIT_MV: return "inh-com";
            case INDIVPT_MV: return "indiv-ptab";
            case INHERIT_INDIV_MV: return "inh-indiv";
            case MAIN_MV: return "main";
            case SYMBOL_MV: return "sym";

            /*  Additional marker values used in Glulx backpatching
                (IDENT_MV is not really used at all any more) */

            case VARIABLE_MV: return "glob";
            case IDENT_MV: return "prop";
            case ACTION_MV: return "action";
            case OBJECT_MV: return "obj";

            case JUMP_MV: return "jmp";
            case DELETED_MV: return "del";
            case DELETEDT_MV: return "del-t";
            case DELETEDF_MV: return "del-f";

            /* Only occurs secondary to another reported error */
            case ERROR_MV: return "err";
        }
        if (mval >= BRANCH_MV && mval < BRANCHMAX_MV) return "br";

        return "???";
    }

    /* ------------------------------------------------------------------------- */
    /*   The mending operation                                                   */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>static backpatch_value_z</c>: corrects the quantity "value" according to backpatch_marker.</summary>
    internal int BackpatchValueZ(int value)
    {
        if (BpatchTraceSetting != 0)
            Printf("BP %s applied to %04x giving ",
                DescribeMv(BackpatchMarker), value);

        switch (BackpatchMarker)
        {
            case STRING_MV:
                value += StringsOffset / ScaleFactor; break;
            case ARRAY_MV:
                value += VariablesOffset - ZcodeCompactGlobalsAdjustment; break;
            case STATIC_ARRAY_MV:
                value += StaticArraysOffset; break;
            case IROUTINE_MV:
                if (OMIT_UNUSED_ROUTINES != 0)
                    value = (int)DfStrippedAddressForAddress((uint)value);
                value += CodeOffset / ScaleFactor;
                break;
            case VROUTINE_MV:
                if ((value < 0) || (value >= VENEER_ROUTINES))
                {
                    if (CompilerError
                        ("Backpatch veneer routine number out of range") != 0)
                    {
                        Printf("Illegal BP veneer routine number: %d\n", value);
                        BackpatchErrorFlag = 1;
                    }
                    value = 0;
                    break;
                }
                value = VeneerRoutineAddress[value];
                if (OMIT_UNUSED_ROUTINES != 0)
                    value = (int)DfStrippedAddressForAddress((uint)value);
                value += CodeOffset / ScaleFactor;
                break;
            case NO_OBJS_MV:
                value = NoObjects; break;
            case INCON_MV:
                if ((value < 0) || (value >= NO_SYSTEM_CONSTANTS))
                {
                    if (CompilerError
                        ("Backpatch system constant number out of range") != 0)
                    {
                        Printf("Illegal BP system constant number: %d\n", value);
                        BackpatchErrorFlag = 1;
                    }
                    value = 0;
                    break;
                }
                value = ValueOfSystemConstant(value); break;
            case DWORD_MV:
                value = DictionaryOffset + 7 +
                        FinalDictOrder[value] * (DICT_ENTRY_BYTE_LENGTH);
                break;
            case ACTION_MV:
                if (GRAMMAR_META_FLAG != 0)
                    value = SortedActions[value].InternalToExt;
                break;
            case INHERIT_MV:
                value = 256 * ZmachinePagedMemory[value + PropValuesOffset]
                        + ZmachinePagedMemory[value + PropValuesOffset + 1];
                break;
            case INHERIT_INDIV_MV:
                value = 256 * ZmachinePagedMemory[value
                            + IndividualsOffset]
                        + ZmachinePagedMemory[value
                            + IndividualsOffset + 1];
                break;
            case INDIVPT_MV:
                value += IndividualsOffset;
                break;
            case MAIN_MV:
                value = GetSymbolIndex("Main");
                if (value < 0 || (Symbols[value].Flags & UNKNOWN_SFLAG) != 0)
                {
                    Error("No 'Main' routine has been defined");
                    value = 0;
                    break;
                }
                if (Symbols[value].Type != ROUTINE_T)
                {
                    EbfSymbolError("'Main' routine", Symbols[value].Name, Typename(Symbols[value].Type), Symbols[value].Line);
                    value = 0;
                    break;
                }
                Symbols[value].Flags |= USED_SFLAG;
                value = Symbols[value].Value;
                if (OMIT_UNUSED_ROUTINES != 0)
                    value = (int)DfStrippedAddressForAddress((uint)value);
                value += CodeOffset / ScaleFactor;
                break;
            case SYMBOL_MV:
                if ((value < 0) || (value >= NoSymbols))
                {
                    if (CompilerError("Backpatch symbol number out of range") != 0)
                    {
                        Printf("Illegal BP symbol number: %d\n", value);
                        BackpatchErrorFlag = 1;
                    }
                    value = 0;
                    break;
                }
                if ((Symbols[value].Flags & UNKNOWN_SFLAG) != 0)
                {
                    if ((Symbols[value].Flags & UERROR_SFLAG) == 0)
                    {
                        Symbols[value].Flags |= UERROR_SFLAG;
                        ErrorNamedAt("No such constant as",
                            Symbols[value].Name, Symbols[value].Line);
                    }
                }
                else
                    if ((Symbols[value].Flags & CHANGE_SFLAG) != 0)
                    {
                        Symbols[value].Flags &= ~(uint)CHANGE_SFLAG;
                        BackpatchMarker = (Symbols[value].Marker);
                        if ((BackpatchMarker < 0)
                            || (BackpatchMarker > LARGEST_BPATCH_MV))
                        {
                            CompilerErrorNamed(
                                "Illegal backpatch marker attached to symbol",
                                Symbols[value].Name);
                            BackpatchErrorFlag = 1;
                        }
                        else
                            Symbols[value].Value = BackpatchValueZ((Symbols[value].Value) % 0x10000);
                    }

                Symbols[value].Flags |= USED_SFLAG;
                {
                    int t = Symbols[value].Type;
                    value = Symbols[value].Value;
                    switch (t)
                    {
                        case ROUTINE_T:
                            if (OMIT_UNUSED_ROUTINES != 0)
                                value = (int)DfStrippedAddressForAddress((uint)value);
                            value += CodeOffset / ScaleFactor;
                            break;
                        case ARRAY_T: value += VariablesOffset - ZcodeCompactGlobalsAdjustment; break;
                        case STATIC_ARRAY_T: value += StaticArraysOffset; break;
                    }
                }
                break;
            default:
                if (CompilerError("Illegal backpatch marker") != 0)
                {
                    Printf("Illegal backpatch marker %d value %04x\n",
                        BackpatchMarker, value);
                    BackpatchErrorFlag = 1;
                }
                break;
        }

        if (BpatchTraceSetting != 0) Printf(" %04x\n", value);

        return value;
    }

    /// <summary>C: <c>static backpatch_value_g</c>: corrects the quantity "value" according to backpatch_marker.</summary>
    internal int BackpatchValueG(int value)
    {
        int valaddr;

        if (BpatchTraceSetting != 0)
            Printf("BP %s applied to %04x giving ",
                DescribeMv(BackpatchMarker), value);

        switch (BackpatchMarker)
        {
            case STRING_MV:
                if (value <= 0 || value > NoStrings)
                    CompilerError("Illegal string marker.");
                value = StringsOffset + CompressedOffsets[value - 1]; break;
            case IROUTINE_MV:
                if (OMIT_UNUSED_ROUTINES != 0)
                    value = (int)DfStrippedAddressForAddress((uint)value);
                value += CodeOffset;
                break;
            case ARRAY_MV:
                value += ArraysOffset; break;
            case STATIC_ARRAY_MV:
                value += StaticArraysOffset; break;
            case VARIABLE_MV:
                value = VariablesOffset + (4 * value); break;
            case OBJECT_MV:
                value = ObjectTreeOffset + (OBJECT_BYTE_LENGTH * (value - 1));
                break;
            case VROUTINE_MV:
                if ((value < 0) || (value >= VENEER_ROUTINES))
                {
                    if (CompilerError
                        ("Backpatch veneer routine number out of range") != 0)
                    {
                        Printf("Illegal BP veneer routine number: %d\n", value);
                        BackpatchErrorFlag = 1;
                    }
                    value = 0;
                    break;
                }
                value = VeneerRoutineAddress[value];
                if (OMIT_UNUSED_ROUTINES != 0)
                    value = (int)DfStrippedAddressForAddress((uint)value);
                value += CodeOffset;
                break;
            case NO_OBJS_MV:
                value = NoObjects; break;
            case INCON_MV:
                if ((value < 0) || (value >= NO_SYSTEM_CONSTANTS))
                {
                    if (CompilerError
                        ("Backpatch system constant number out of range") != 0)
                    {
                        Printf("Illegal BP system constant number: %d\n", value);
                        BackpatchErrorFlag = 1;
                    }
                    value = 0;
                    break;
                }
                value = ValueOfSystemConstant(value); break;
            case DWORD_MV:
                value = DictionaryOffset + 4
                  + FinalDictOrder[value] * DICT_ENTRY_BYTE_LENGTH;
                break;
            case ACTION_MV:
                if (GRAMMAR_META_FLAG != 0)
                    value = SortedActions[value].InternalToExt;
                break;
            case INHERIT_MV:
                valaddr = (PropValuesOffset - WriteRAMAt) + value;
                value = (int)ReadInt32(ZmachinePagedMemory + valaddr);
                break;
            case INHERIT_INDIV_MV:
                Error("*** No individual property storage in Glulx ***");
                break;
            case INDIVPT_MV:
                value += IndividualsOffset;
                break;
            case MAIN_MV:
                value = GetSymbolIndex("Main");
                if (value < 0 || (Symbols[value].Flags & UNKNOWN_SFLAG) != 0)
                {
                    Error("No 'Main' routine has been defined");
                    value = 0;
                    break;
                }
                if (Symbols[value].Type != ROUTINE_T)
                {
                    EbfSymbolError("'Main' routine", Symbols[value].Name, Typename(Symbols[value].Type), Symbols[value].Line);
                    value = 0;
                    break;
                }
                Symbols[value].Flags |= USED_SFLAG;
                value = Symbols[value].Value;
                if (OMIT_UNUSED_ROUTINES != 0)
                    value = (int)DfStrippedAddressForAddress((uint)value);
                value += CodeOffset;
                break;
            case SYMBOL_MV:
                if ((value < 0) || (value >= NoSymbols))
                {
                    if (CompilerError("Backpatch symbol number out of range") != 0)
                    {
                        Printf("Illegal BP symbol number: %d\n", value);
                        BackpatchErrorFlag = 1;
                    }
                    value = 0;
                    break;
                }
                if ((Symbols[value].Flags & UNKNOWN_SFLAG) != 0)
                {
                    if ((Symbols[value].Flags & UERROR_SFLAG) == 0)
                    {
                        Symbols[value].Flags |= UERROR_SFLAG;
                        ErrorNamedAt("No such constant as",
                            Symbols[value].Name, Symbols[value].Line);
                    }
                }
                else
                    if ((Symbols[value].Flags & CHANGE_SFLAG) != 0)
                    {
                        Symbols[value].Flags &= ~(uint)CHANGE_SFLAG;
                        BackpatchMarker = Symbols[value].Marker;
                        if ((BackpatchMarker < 0)
                            || (BackpatchMarker > LARGEST_BPATCH_MV))
                        {
                            CompilerErrorNamed(
                                "Illegal backpatch marker attached to symbol",
                                Symbols[value].Name);
                            BackpatchErrorFlag = 1;
                        }
                        else
                            Symbols[value].Value = BackpatchValueG(Symbols[value].Value);
                    }

                Symbols[value].Flags |= USED_SFLAG;
                {
                    int t = Symbols[value].Type;
                    value = Symbols[value].Value;
                    switch (t)
                    {
                        case ROUTINE_T:
                            if (OMIT_UNUSED_ROUTINES != 0)
                                value = (int)DfStrippedAddressForAddress((uint)value);
                            value += CodeOffset;
                            break;
                        case ARRAY_T: value += ArraysOffset; break;
                        case STATIC_ARRAY_T: value += StaticArraysOffset; break;
                        case OBJECT_T:
                        case CLASS_T:
                            value = ObjectTreeOffset +
                              (OBJECT_BYTE_LENGTH * (value - 1));
                            break;
                        case ATTRIBUTE_T:
                            /* value is unchanged */
                            break;
                        case CONSTANT_T:
                        case INDIVIDUAL_PROPERTY_T:
                        case PROPERTY_T:
                            /* value is unchanged */
                            break;
                        default:
                            Error("*** Illegal backpatch marker in forward-declared "
                                + "symbol");
                            break;
                    }
                }
                break;
            default:
                if (CompilerError("Illegal backpatch marker") != 0)
                {
                    Printf("Illegal backpatch marker %d value %04x\n",
                        BackpatchMarker, value);
                    BackpatchErrorFlag = 1;
                }
                break;
        }

        if (BpatchTraceSetting != 0) Printf(" %04x\n", value);

        return value;
    }

    /// <summary>C: <c>backpatch_value</c></summary>
    internal int BackpatchValue(int value)
    {
        if (GlulxMode == 0)
            return BackpatchValueZ(value);
        else
            return BackpatchValueG(value);
    }

    /// <summary>C: <c>static backpatch_zmachine_z</c></summary>
    internal void BackpatchZmachineZ(int mv, int zmachine_area, int offset)
    {
        if (mv == OBJECT_MV) return;
        if (mv == IDENT_MV) return;
        if (mv == ACTION_MV && GRAMMAR_META_FLAG == 0) return;

        if (BpatchTraceSetting >= 2)
            Printf("BP added: MV %d ZA %d Off %04x\n", mv, zmachine_area, offset);

        EnsureMemoryListAvailable(ZmachineBackpatchTableMemlist, ZmachineBackpatchSize + 4);
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)mv;
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)zmachine_area;
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)(offset / 256);
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)(offset % 256);
    }

    /// <summary>C: <c>static backpatch_zmachine_g</c></summary>
    internal void BackpatchZmachineG(int mv, int zmachine_area, int offset)
    {
        if (mv == IDENT_MV) return;
        if (mv == ACTION_MV && GRAMMAR_META_FLAG == 0) return;

        /* The backpatch table format for Glulx:
           First, the marker byte.
           Then, the zmachine area being patched.
           Then the four-byte address.
        */

        if (BpatchTraceSetting >= 2)
            Printf("BP added: MV %d ZA %d Off %06x\n", mv, zmachine_area, offset);

        EnsureMemoryListAvailable(ZmachineBackpatchTableMemlist, ZmachineBackpatchSize + 6);
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)mv;
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)zmachine_area;
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)((offset >> 24) & 0xFF);
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)((offset >> 16) & 0xFF);
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)((offset >> 8) & 0xFF);
        ZmachineBackpatchTable[ZmachineBackpatchSize++] = (byte)((offset) & 0xFF);
    }

    /// <summary>C: <c>backpatch_zmachine</c></summary>
    internal void BackpatchZmachine(int mv, int zmachine_area, int offset)
    {
        if (GlulxMode == 0)
            BackpatchZmachineZ(mv, zmachine_area, offset);
        else
            BackpatchZmachineG(mv, zmachine_area, offset);
    }

    /// <summary>C: <c>backpatch_zmachine_image_z</c></summary>
    internal void BackpatchZmachineImageZ()
    {
        int bm = 0, zmachine_area; int offset, value, addr = 0;
        BackpatchErrorFlag = 0;
        while (bm < ZmachineBackpatchSize)
        {
            BackpatchMarker
                = ZmachineBackpatchTable[bm];
            zmachine_area
                = ZmachineBackpatchTable[bm + 1];
            offset
                = 256 * ZmachineBackpatchTable[bm + 2]
                    + ZmachineBackpatchTable[bm + 3];
            bm += 4;

            switch (zmachine_area)
            {
                case PROP_DEFAULTS_ZA: addr = PropDefaultsOffset; break;
                case PROP_ZA: addr = PropValuesOffset; break;
                case INDIVIDUAL_PROP_ZA: addr = IndividualsOffset; break;
                case DYNAMIC_ARRAY_ZA: addr = VariablesOffset; break;
                case STATIC_ARRAY_ZA: addr = StaticArraysOffset; break;
                default:
                    if (CompilerError("Illegal area to backpatch") != 0)
                        BackpatchErrorFlag = 1;
                    break;
            }
            addr += offset;

            /* If arrays have been moved up, addr must be adjusted for the move */
            if (ZCODE_COMPACT_GLOBALS != 0 && zmachine_area == DYNAMIC_ARRAY_ZA && offset >= 480)
                addr -= ZcodeCompactGlobalsAdjustment;

            value = 256 * ZmachinePagedMemory[addr]
                    + ZmachinePagedMemory[addr + 1];
            value = BackpatchValueZ(value);
            ZmachinePagedMemory[addr] = (byte)(value / 256);
            ZmachinePagedMemory[addr + 1] = (byte)(value % 256);

            if (BackpatchErrorFlag != 0)
            {
                BackpatchErrorFlag = 0;
                Printf("*** MV %d ZA %d Off %04x ***\n",
                    BackpatchMarker, zmachine_area, offset);
            }
        }
    }

    /// <summary>C: <c>backpatch_zmachine_image_g</c></summary>
    internal void BackpatchZmachineImageG()
    {
        int bm = 0, zmachine_area; int offset, value, addr = 0;
        BackpatchErrorFlag = 0;
        while (bm < ZmachineBackpatchSize)
        {
            BackpatchMarker
                = ZmachineBackpatchTable[bm];
            zmachine_area
                = ZmachineBackpatchTable[bm + 1];
            offset = ZmachineBackpatchTable[bm + 2];
            offset = (offset << 8) |
                ZmachineBackpatchTable[bm + 3];
            offset = (offset << 8) |
                ZmachineBackpatchTable[bm + 4];
            offset = (offset << 8) |
                ZmachineBackpatchTable[bm + 5];
            bm += 6;

            switch (zmachine_area)
            {
                case PROP_DEFAULTS_ZA: addr = PropDefaultsOffset + 4; break;
                case PROP_ZA: addr = PropValuesOffset; break;
                case INDIVIDUAL_PROP_ZA: addr = IndividualsOffset; break;
                case DYNAMIC_ARRAY_ZA: addr = ArraysOffset; break;
                case GLOBALVAR_ZA: addr = VariablesOffset; break;
                /* STATIC_ARRAY_ZA is in ROM and therefore not handled here */
                default:
                    if (CompilerError("Illegal area to backpatch") != 0)
                        BackpatchErrorFlag = 1;
                    break;
            }
            addr = addr + offset - WriteRAMAt;

            value = (ZmachinePagedMemory[addr] << 24)
                    | (ZmachinePagedMemory[addr + 1] << 16)
                    | (ZmachinePagedMemory[addr + 2] << 8)
                    | (ZmachinePagedMemory[addr + 3]);
            value = BackpatchValueG(value);
            ZmachinePagedMemory[addr] = (byte)((value >> 24) & 0xFF);
            ZmachinePagedMemory[addr + 1] = (byte)((value >> 16) & 0xFF);
            ZmachinePagedMemory[addr + 2] = (byte)((value >> 8) & 0xFF);
            ZmachinePagedMemory[addr + 3] = (byte)((value) & 0xFF);

            if (BackpatchErrorFlag != 0)
            {
                BackpatchErrorFlag = 0;
                Printf("*** MV %d ZA %d Off %04x ***\n",
                    BackpatchMarker, zmachine_area, offset);
            }
        }
    }

    /* ========================================================================= */
    /*   Data structure management routines                                      */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>init_bpatch_vars</c></summary>
    internal void InitBpatchVars()
    {
        ZcodeBackpatchTable = CStr.Null;
        StaticarrayBackpatchTable = CStr.Null;
        ZmachineBackpatchTable = CStr.Null;
    }

    /// <summary>C: <c>bpatch_begin_pass</c></summary>
    internal void BpatchBeginPass()
    {
        ZcodeBackpatchSize = 0;
        StaticarrayBackpatchSize = 0;
        ZmachineBackpatchSize = 0;
    }

    /// <summary>C: <c>bpatch_allocate_arrays</c></summary>
    internal void BpatchAllocateArrays()
    {
        InitialiseMemoryList<byte>(ZcodeBackpatchTableMemlist,
            Sizeof.uchar, 128, v => ZcodeBackpatchTable = new CStr(v),
            "code backpatch table");
        InitialiseMemoryList<byte>(StaticarrayBackpatchTableMemlist,
            Sizeof.uchar, 128, v => StaticarrayBackpatchTable = new CStr(v),
            "static array backpatch table");
        InitialiseMemoryList<byte>(ZmachineBackpatchTableMemlist,
            Sizeof.uchar, 128, v => ZmachineBackpatchTable = new CStr(v),
            "machine backpatch table");
    }

    /// <summary>C: <c>bpatch_free_arrays</c></summary>
    internal void BpatchFreeArrays()
    {
        DeallocateMemoryList(ZcodeBackpatchTableMemlist);
        DeallocateMemoryList(StaticarrayBackpatchTableMemlist);
        DeallocateMemoryList(ZmachineBackpatchTableMemlist);
    }
}
