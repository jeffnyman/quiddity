// Ported from Inform 6.45: tables.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

// "tables" :  Constructs the story file (the output) up to the end of dynamic
//             memory, gluing together all the required tables.

public sealed partial class Inform6Compiler
{
    /// <summary>
    /// C: <c>uchar * zmachine_paged_memory</c>: where we shall store the story file constructed
    /// (all of paged memory, i.e. all but code and the static strings). In Glulx, it contains
    /// all of RAM.
    /// </summary>
    internal CStr ZmachinePagedMemory;

    // Offsets of various areas in the Z-machine: these are set to nominal values
    // before the compilation pass, and to their calculated final values only when
    // construct_storyfile() happens. Most of the nominal values are 0x800 because
    // this is guaranteed to be assembled as a long constant if it's needed in
    // code. In Glulx, 0x12345 is used instead.

    /// <summary>C: <c>int32 code_offset</c></summary>
    internal int CodeOffset;

    /// <summary>C: <c>int32 actions_offset</c></summary>
    internal int ActionsOffset;

    /// <summary>C: <c>int32 preactions_offset</c></summary>
    internal int PreactionsOffset;

    /// <summary>C: <c>int32 dictionary_offset</c></summary>
    internal int DictionaryOffset;

    /// <summary>C: <c>int32 adjectives_offset</c></summary>
    internal int AdjectivesOffset;

    /// <summary>C: <c>int32 variables_offset</c></summary>
    internal int VariablesOffset;

    /// <summary>C: <c>int32 strings_offset</c></summary>
    internal int StringsOffset;

    /// <summary>C: <c>int32 class_numbers_offset</c></summary>
    internal int ClassNumbersOffset;

    /// <summary>C: <c>int32 individuals_offset</c></summary>
    internal int IndividualsOffset;

    /// <summary>C: <c>int32 identifier_names_offset</c></summary>
    internal int IdentifierNamesOffset;

    /// <summary>C: <c>int32 array_names_offset</c></summary>
    internal int ArrayNamesOffset;

    /// <summary>C: <c>int32 prop_defaults_offset</c></summary>
    internal int PropDefaultsOffset;

    /// <summary>C: <c>int32 prop_values_offset</c></summary>
    internal int PropValuesOffset;

    /// <summary>C: <c>int32 static_memory_offset</c></summary>
    internal int StaticMemoryOffset;

    /// <summary>C: <c>int32 attribute_names_offset</c></summary>
    internal int AttributeNamesOffset;

    /// <summary>C: <c>int32 action_names_offset</c></summary>
    internal int ActionNamesOffset;

    /// <summary>C: <c>int32 fake_action_names_offset</c></summary>
    internal int FakeActionNamesOffset;

    /// <summary>C: <c>int32 routine_names_offset</c></summary>
    internal int RoutineNamesOffset;

    /// <summary>C: <c>int32 constant_names_offset</c></summary>
    internal int ConstantNamesOffset;

    /// <summary>C: <c>int32 routines_array_offset</c></summary>
    internal int RoutinesArrayOffset;

    /// <summary>C: <c>int32 constants_array_offset</c></summary>
    internal int ConstantsArrayOffset;

    /// <summary>C: <c>int32 routine_flags_array_offset</c></summary>
    internal int RoutineFlagsArrayOffset;

    /// <summary>C: <c>int32 global_names_offset</c></summary>
    internal int GlobalNamesOffset;

    /// <summary>C: <c>int32 global_flags_array_offset</c></summary>
    internal int GlobalFlagsArrayOffset;

    /// <summary>C: <c>int32 array_flags_array_offset</c></summary>
    internal int ArrayFlagsArrayOffset;

    /// <summary>C: <c>int32 static_arrays_offset</c></summary>
    internal int StaticArraysOffset;

    /// <summary>C: <c>int32 arrays_offset</c></summary>
    internal int ArraysOffset;

    /// <summary>C: <c>int32 object_tree_offset</c></summary>
    internal int ObjectTreeOffset;

    /// <summary>C: <c>int32 grammar_table_offset</c></summary>
    internal int GrammarTableOffset;

    /// <summary>C: <c>int32 abbreviations_offset</c> (Glulx)</summary>
    internal int AbbreviationsOffset;

    /// <summary>C: <c>int32 Out_Size</c></summary>
    internal int OutSize;

    /// <summary>C: <c>int32 Write_Code_At</c></summary>
    internal int WriteCodeAt;

    /// <summary>C: <c>int32 Write_Strings_At</c></summary>
    internal int WriteStringsAt;

    /// <summary>C: <c>int32 RAM_Size</c> (Glulx)</summary>
    internal int RAMSize;

    /// <summary>C: <c>int32 Write_RAM_At</c> (Glulx)</summary>
    internal int WriteRAMAt;

    /// <summary>C: <c>int zcode_compact_globals_adjustment</c></summary>
    internal int ZcodeCompactGlobalsAdjustment;

    // Story file header settings. (Written to in "directs.c" and "asm.c".)

    /// <summary>C: <c>int release_number</c>: release number game is to have.</summary>
    internal int ReleaseNumber;

    /// <summary>C: <c>int statusline_flag</c>: either TIME_STYLE or SCORE_STYLE.</summary>
    internal int StatuslineFlag;

    /// <summary>C: <c>int serial_code_given_in_program</c>: if TRUE, a Serial directive has specified this 6-digit serial code.</summary>
    internal int SerialCodeGivenInProgram = FALSE;

    /// <summary>C: <c>char serial_code_buffer[7]</c>: (overriding the usual date-stamp).</summary>
    internal CStr SerialCodeBuffer = CStr.Alloc(7);

    /// <summary>
    /// C: <c>int[16] flags2_requirements</c>: which bits in Flags 2 of the header will need to
    /// be set: e.g. if the save_undo / restore_undo opcodes are ever assembled, we have to set
    /// the "games want UNDO" bit. Values are 0 or 1.
    /// </summary>
    internal int[] Flags2Requirements = new int[16];

    // ------------------------------------------------------------------------
    //   Construct story file (up to code area start).
    //
    //   (To understand what follows, you really need to look at the run-time
    //   system's specification, the Z-Machine Standards document.)
    // ------------------------------------------------------------------------

    /// <summary>
    /// C: <c>write_serial_number</c>: a six-digit date, null-terminated (or the serial code
    /// given in the program). The date is taken from <see cref="Time"/> and
    /// <see cref="LocalOffset"/>, standing for C's <c>time(0)</c> and <c>localtime</c>.
    /// </summary>
    internal void WriteSerialNumber(CStr buffer)
    {
        long tt = Time();
        if (SerialCodeGivenInProgram != 0)
        {
            C.Strcpy(buffer, SerialCodeBuffer);
        }
        else
        {
            /* strftime(buffer, 7, "%y%m%d", localtime(&tt)) */
            var local = DateTimeOffset.FromUnixTimeSeconds(tt + LocalOffset(tt));
            C.Sprintf(buffer, "%02d%02d%02d", local.Year % 100, local.Month, local.Day);
        }
    }

    /// <summary>C: <c>static char percentage_buffer[64]</c></summary>
    internal CStr PercentageBuffer = CStr.Alloc(64);

    /// <summary>C: <c>static show_percentage</c></summary>
    internal CStr ShowPercentage(int x, int total)
    {
        if (MemoryMapSetting < 2)
        {
            PercentageBuffer[0] = 0;
        }
        else if (x == 0)
        {
            C.Sprintf(PercentageBuffer, "  ( --- )");
        }
        else if (MemoryMapSetting < 3)
        {
            C.Sprintf(PercentageBuffer, "  (%.1f %%)", (float)x * 100.0 / (float)total);
        }
        else
        {
            C.Sprintf(PercentageBuffer, "  (%.1f %%, %d bytes)", (float)x * 100.0 / (float)total, x);
        }
        return PercentageBuffer;
    }

    /// <summary>C: <c>static version_name</c></summary>
    internal CStr VersionName(int v)
    {
        if (GlulxMode == 0)
        {
            switch (v)
            {
                case 3: return "Standard";
                case 4: return "Plus";
                case 5: return "Advanced";
                case 6: return "Graphical";
                case 7: return "Extended Alternate";
                case 8: return "Extended";
            }
            return "experimental format";
        }
        else
        {
            return "Glulx";
        }
    }

    /// <summary>
    /// C: <c>static rough_size_of_paged_memory_z</c>: a modest over-estimate of the amount of
    /// memory required to store the Z-machine's paged memory area (that is, everything up to
    /// the start of the code area).
    /// </summary>
    internal int RoughSizeOfPagedMemoryZ()
    {
        int total, i;

        total = 64                                                     /* header */
                + 2 + LowStringsTop
                /* low strings pool */
                + 6 * 32;                                 /* abbreviations table */

        total += 8;                                    /* header extension table */
        if (ZCODE_HEADER_EXT_WORDS > 3) total += (ZCODE_HEADER_EXT_WORDS - 3) * 2;

        if (AlphabetModified != 0) total += 78;           /* character set table */

        if (ZsciiDefnModified != 0)                 /* Unicode translation table */
            total += 2 + 2 * ZsciiHighWaterMark;

        total += 2 * ((VersionNumber == 3) ? 31 : 63)  /* property default values */
                + NoObjects * ((VersionNumber == 3) ? 9 : 14) /* object tree table */
                + PropertiesTableSize          /* property values of objects */
                + (NoClasses + 1) * 2
                /* class object numbers table */
                + NoSymbols * 2                      /* names of numerous things */
                + IndividualsLength                  /* tables of prop variables */
                + DynamicArrayAreaSize;                  /* variables and arrays */

        for (i = 0; i < NoInformVerbs; i++)
            total += 2 + 1 +                        /* address of grammar table, */
                     /* number of grammar lines */
                     ((GrammarVersionNumber == 1) ?
                      (8 * InformVerbs[i].Lines) : 0);              /* grammar lines */

        if (GrammarVersionNumber != 1)
            total += GrammarLinesTop;          /* size of grammar lines area */

        total += 2 + 4 * NoAdjectives                        /* adjectives table */
                  + 2 * NoActions                             /* action routines */
                  + 2 * NoGrammarTokenRoutines;   /* general parsing routines */

        total += DictionaryTop                               /* dictionary size */
                 + 0;                                             /* module map */

        total += StaticArrayAreaSize;                          /* static arrays */

        total += ScaleFactor * 0x100           /* maximum null bytes before code */
                + 1000;             /* fudge factor (in case the above is wrong) */

        return total;
    }

    /// <summary>
    /// C: <c>static rough_size_of_paged_memory_g</c>: a modest over-estimate of the amount of
    /// memory required to store the machine's paged memory area (that is, everything past the
    /// start of RAM).
    /// </summary>
    internal int RoughSizeOfPagedMemoryG()
    {
        int total;

        /* No header for us! */
        total = 1000; /* bit of a fudge factor */

        total += NoGlobals * 4; /* global variables */
        total += DynamicArrayAreaSize; /* arrays */

        total += NoObjects * OBJECT_BYTE_LENGTH; /* object tables */
        total += PropertiesTableSize; /* property tables */
        total += NoProperties * 4; /* property defaults table */

        total += 4 + NoClasses * 4; /* class prototype object numbers */

        total += 32; /* address/length of the identifier tables */
        total += NoProperties * 4;
        total += (NoIndividualProperties - INDIV_PROP_START) * 4;
        total += (NUM_ATTR_BYTES * 8) * 4;
        total += (NoActions + NoFakeActions) * 4;
        total += 4 + NoArrays * 4;

        total += 4 + NoInformVerbs * 4; /* index of grammar tables */
        total += GrammarLinesTop; /* grammar tables */

        total += 4 + NoActions * 4; /* actions functions table */

        total += 4;
        total += DictionaryTop;

        while (total % GPAGESIZE != 0)
            total++;

        return total;
    }

    /// <summary>C: <c>static construct_storyfile_z</c></summary>
    internal void ConstructStoryfileZ()
    {
        CStr p;
        int i, j, k, l, mark, objs, strings_length, code_length,
              limit = 0, excess = 0, extend_offset = 0, headerext_length = 0;
        int globals_at = 0, dictionary_at = 0, actions_at = 0, preactions_at = 0,
              abbrevs_at = 0, prop_defaults_at = 0, object_tree_at = 0, object_props_at = 0,
              grammar_table_at = 0, charset_at = 0, headerext_at = 0,
              terminating_chars_at = 0, unicode_at = 0, id_names_length = 0,
              arrays_at, static_arrays_at = 0;
        int flags1, flags2;
        int rough_size;
        int skip_backpatching = FALSE;
        CStr output_called = "story file";

        if (OMIT_SYMBOL_TABLE == 0)
        {
            IndividualNameStrings =
                MyCalloc<int>(Sizeof.int32, NoIndividualProperties,
                          "identifier name strings")!;
            ActionNameStrings =
                MyCalloc<int>(Sizeof.int32, NoActions + NoFakeActions,
                          "action name strings")!;
            AttributeNameStrings =
                MyCalloc<int>(Sizeof.int32, 48,
                          "attribute name strings")!;
            ArrayNameStrings =
                MyCalloc<int>(Sizeof.int32,
                          NoSymbols,
                          "array name strings")!;

            WriteTheIdentifierNames();
        }

        /*  We now know how large the buffer to hold our construction has to be  */

        rough_size = RoughSizeOfPagedMemoryZ();
        ZmachinePagedMemory = MyMalloc(rough_size, "output buffer");

        p = ZmachinePagedMemory;

        /*  In what follows, the "mark" will move upwards in memory: at various
            points its value will be recorded for milestones like
            "dictionary table start".  It begins at 0x40, just after the header  */

        for (mark = 0; mark < 0x40; mark++)
            p[mark] = 0x0;

        /*  ----------------- Low Strings and Abbreviations -------------------- */

        p[mark] = 0x80; p[mark + 1] = 0; mark += 2;     /* Start the low strings pool
                                             with a useful default string, "   " */

        for (i = 0; i < LowStringsTop; mark++, i++)  /* Low strings pool */
            p[0x42 + i] = LowStrings[i];

        abbrevs_at = mark;

        if (MAX_ABBREVS + MAX_DYNAMIC_STRINGS != 96)
            Fatalerror("MAX_ABBREVS + MAX_DYNAMIC_STRINGS is not 96");

        /* Initially all 96 entries are set to "   ". (We store half of 0x40,
           the address of the "   " we wrote above.) */
        for (i = 0; i < 3 * 32; i++)
        {
            p[mark++] = 0; p[mark++] = 0x20;
        }

        /* Entries from 0 to MAX_DYNAMIC_STRINGS (default 32) are "variable
           strings". Write the abbreviations after these. */
        k = abbrevs_at + 2 * MAX_DYNAMIC_STRINGS;
        for (i = 0; i < NoAbbreviations; i++)
        {
            j = Abbreviations[i].Value;
            p[k++] = (byte)(j / 256);
            p[k++] = (byte)(j % 256);
        }

        /*  ------------------- Header extension table ------------------------- */

        headerext_at = mark;
        headerext_length = ZCODE_HEADER_EXT_WORDS;
        if (ZsciiDefnModified != 0)
        {
            /* Need at least 3 words for unicode table address */
            if (headerext_length < 3)
                headerext_length = 3;
        }
        if (ZCODE_HEADER_FLAGS_3 != 0)
        {
            /* Need at least 4 words for the flags-3 field (ZSpec 1.1) */
            if (headerext_length < 4)
                headerext_length = 4;
        }
        p[mark++] = 0; p[mark++] = (byte)headerext_length;
        for (i = 0; i < headerext_length; i++)
        {
            p[mark++] = 0; p[mark++] = 0;
        }

        /*  -------------------- Z-character set table ------------------------- */

        if (AlphabetModified != 0)
        {
            if (VersionNumber < 5)
                Error("The alphabet table may only be modified in Z-machine version 5 and later.");
            charset_at = mark;
            for (i = 0; i < 3; i++) for (j = 0; j < 26; j++)
            {
                if (Alphabet[i][j] == '~') p[mark++] = (byte)'\"';
                else p[mark++] = Alphabet[i][j];
            }
        }

        /*  ------------------ Unicode translation table ----------------------- */

        unicode_at = 0;
        if (ZsciiDefnModified != 0)
        {
            if (VersionNumber < 5)
                Error("The Unicode table may only be used in Z-machine version 5 and later.");
            unicode_at = mark;
            p[mark++] = (byte)ZsciiHighWaterMark;
            for (i = 0; i < ZsciiHighWaterMark; i++)
            {
                j = ZsciiToUnicode(155 + i);
                if (j < 0 || j > 0xFFFF)
                {
                    Error("Z-machine Unicode translation table cannot contain characters beyond $FFFF.");
                }
                p[mark++] = (byte)(j / 256); p[mark++] = (byte)(j % 256);
            }
        }

        /*  -------------------- Objects and Properties ------------------------ */

        /* The object table must be word-aligned. The Z-machine spec does not
           require this, but the RA__Pr() veneer routine does.
        */
        while ((mark % 2) != 0) p[mark++] = 0;

        prop_defaults_at = mark;

        p[mark++] = 0; p[mark++] = 0;

        for (i = 2; i < ((VersionNumber == 3) ? 32 : 64); i++)
        {
            p[mark++] = (byte)(Commonprops[i].DefaultValue / 256);
            p[mark++] = (byte)(Commonprops[i].DefaultValue % 256);
        }

        object_tree_at = mark;

        mark += ((VersionNumber == 3) ? 9 : 14) * NoObjects;

        object_props_at = mark;

        for (i = 0; i < PropertiesTableSize; i++)
            p[mark + i] = PropertiesTable[i];

        for (i = 0, objs = object_tree_at; i < NoObjects; i++)
        {
            if (VersionNumber == 3)
            {
                p[objs] = Objectsz[i].Atts[0];
                p[objs + 1] = Objectsz[i].Atts[1];
                p[objs + 2] = Objectsz[i].Atts[2];
                p[objs + 3] = Objectsz[i].Atts[3];
                p[objs + 4] = (byte)Objectsz[i].Parent;
                p[objs + 5] = (byte)Objectsz[i].Next;
                p[objs + 6] = (byte)Objectsz[i].Child;
                p[objs + 7] = (byte)(mark / 256);
                p[objs + 8] = (byte)(mark % 256);
                objs += 9;
            }
            else
            {
                p[objs] = Objectsz[i].Atts[0];
                p[objs + 1] = Objectsz[i].Atts[1];
                p[objs + 2] = Objectsz[i].Atts[2];
                p[objs + 3] = Objectsz[i].Atts[3];
                p[objs + 4] = Objectsz[i].Atts[4];
                p[objs + 5] = Objectsz[i].Atts[5];
                p[objs + 6] = (byte)(Objectsz[i].Parent / 256);
                p[objs + 7] = (byte)(Objectsz[i].Parent % 256);
                p[objs + 8] = (byte)(Objectsz[i].Next / 256);
                p[objs + 9] = (byte)(Objectsz[i].Next % 256);
                p[objs + 10] = (byte)(Objectsz[i].Child / 256);
                p[objs + 11] = (byte)(Objectsz[i].Child % 256);
                p[objs + 12] = (byte)(mark / 256);
                p[objs + 13] = (byte)(mark % 256);
                objs += 14;
            }
            mark += Objectsz[i].Propsize;
        }

        /*  ----------- Table of Class Prototype Object Numbers ---------------- */

        ClassNumbersOffset = mark;
        for (i = 0; i < NoClasses; i++)
        {
            p[mark++] = (byte)(ClassInfo[i].ObjectNumber / 256);
            p[mark++] = (byte)(ClassInfo[i].ObjectNumber % 256);
        }
        p[mark++] = 0;
        p[mark++] = 0;

        /*  ------------------- Table of Identifier Names ---------------------- */

        IdentifierNamesOffset = mark;

        if (OMIT_SYMBOL_TABLE == 0)
        {
            p[mark++] = (byte)(NoIndividualProperties / 256);
            p[mark++] = (byte)(NoIndividualProperties % 256);
            for (i = 1; i < NoIndividualProperties; i++)
            {
                p[mark++] = (byte)(IndividualNameStrings[i] / 256);
                p[mark++] = (byte)(IndividualNameStrings[i] % 256);
            }

            AttributeNamesOffset = mark;
            for (i = 0; i < 48; i++)
            {
                p[mark++] = (byte)(AttributeNameStrings[i] / 256);
                p[mark++] = (byte)(AttributeNameStrings[i] % 256);
            }

            ActionNamesOffset = mark;
            FakeActionNamesOffset = mark + 2 * NoActions;
            for (i = 0; i < NoActions + NoFakeActions; i++)
            {
                int ax = i;
                if (i < NoActions && GRAMMAR_META_FLAG != 0)
                    ax = SortedActions[i].ExternalToInt;
                j = ActionNameStrings[ax];
                p[mark++] = (byte)(j / 256);
                p[mark++] = (byte)(j % 256);
            }

            ArrayNamesOffset = mark;
            GlobalNamesOffset = mark + 2 * NoArrays;
            RoutineNamesOffset = GlobalNamesOffset + 2 * NoGlobals;
            ConstantNamesOffset = RoutineNamesOffset + 2 * NoNamedRoutines;
            for (i = 0; i < NoArrays + NoGlobals
                        + NoNamedRoutines + NoNamedConstants; i++)
            {
                if ((i == NoArrays) && (DefineINFIXSwitch == FALSE)) break;
                p[mark++] = (byte)(ArrayNameStrings[i] / 256);
                p[mark++] = (byte)(ArrayNameStrings[i] % 256);
            }

            id_names_length = (mark - IdentifierNamesOffset) / 2;
        }
        else
        {
            AttributeNamesOffset = mark;
            ActionNamesOffset = mark;
            FakeActionNamesOffset = mark;
            ArrayNamesOffset = mark;
            GlobalNamesOffset = mark;
            RoutineNamesOffset = mark;
            ConstantNamesOffset = mark;
            id_names_length = 0;
        }

        RoutineFlagsArrayOffset = mark;

        if (DefineINFIXSwitch != 0)
        {
            for (i = 0, k = 1, l = 0; i < NoNamedRoutines; i++)
            {
                if ((Symbols[NamedRoutineSymbols[i]].Flags & STAR_SFLAG) != 0) l = l + k;
                k = k * 2;
                if (k == 256) { p[mark++] = (byte)l; k = 1; l = 0; }
            }
            if (k != 1) p[mark++] = (byte)l;
        }

        /*  ---------------- Table of Indiv Property Values -------------------- */

        IndividualsOffset = mark;
        for (i = 0; i < IndividualsLength; i++)
            p[mark++] = IndividualsTable[i];

        /*  ----------------- Variables and Dynamic Arrays --------------------- */

        globals_at = mark;

        if (ZCODE_COMPACT_GLOBALS != 0)
        {
            for (i = 0; i < NoGlobals; i++)
            {
                j = GlobalInitialValue[i].Value;
                p[mark++] = (byte)(j / 256); p[mark++] = (byte)(j % 256);
            }

            arrays_at = mark;
            for (i = (MAX_ZCODE_GLOBAL_VARS * WORDSIZE); i < DynamicArrayAreaSize; i++)
                p[mark++] = DynamicArrayArea[i];

            /* When arrays move up we need a adjustment value to use when backkpatching */
            ZcodeCompactGlobalsAdjustment = (MAX_ZCODE_GLOBAL_VARS - NoGlobals) * WORDSIZE;
        }
        else
        {
            for (i = 0; i < DynamicArrayAreaSize; i++)
                p[mark++] = DynamicArrayArea[i];

            for (i = 0; i < 240; i++)
            {
                j = GlobalInitialValue[i].Value;
                p[globals_at + i * 2] = (byte)(j / 256); p[globals_at + i * 2 + 1] = (byte)(j % 256);
            }
            arrays_at = globals_at + (MAX_ZCODE_GLOBAL_VARS * WORDSIZE);
            ZcodeCompactGlobalsAdjustment = 0;
        }

        /*  ------------------ Terminating Characters Table -------------------- */

        if (VersionNumber >= 5)
        {
            terminating_chars_at = mark;
            for (i = 0; i < NoTermcs; i++) p[mark++] = (byte)TerminatingCharacters[i];
            p[mark++] = 0;
        }

        /*  ------------------------ Static Memory ----------------------------- */

        /* Ensure that static memory begins at least 480 bytes after the globals.
           There's normally 240 globals, but with ZCODE_COMPACT_GLOBALS it
           might be less. */

        while (mark < globals_at + 480)
            p[mark++] = 0;

        /*  ------------------------ Grammar Table ----------------------------- */

        grammar_table_at = mark;

        mark = mark + NoInformVerbs * 2;

        for (i = 0; i < NoInformVerbs; i++)
        {
            p[grammar_table_at + i * 2] = (byte)(mark / 256);
            p[grammar_table_at + i * 2 + 1] = (byte)(mark % 256);
            if (InformVerbs[i].Used == 0)
            {
                /* This verb was marked unused at locate_dead_grammar_lines()
                   time. Omit the grammar lines. */
                p[mark++] = 0;
                continue;
            }
            p[mark++] = (byte)InformVerbs[i].Lines;
            for (j = 0; j < InformVerbs[i].Lines; j++)
            {
                k = InformVerbs[i].L[j];
                if (GrammarVersionNumber == 1)
                {
                    int m, n;
                    p[mark + 7] = GrammarLines[k + 1];
                    for (m = 1; m <= 6; m++) p[mark + m] = 0;
                    k = k + 2; m = 1; n = 0;
                    while ((GrammarLines[k] != 15) && (m <= 6))
                    {
                        p[mark + m] = GrammarLines[k];
                        if (GrammarLines[k] < 180) n++;
                        m++; k = k + 3;
                    }
                    p[mark] = (byte)n;
                    mark = mark + 8;
                }
                else if (GrammarVersionNumber == 2)
                {
                    int tok;
                    p[mark++] = GrammarLines[k++];
                    p[mark++] = GrammarLines[k++];
                    for (; ; )
                    {
                        tok = GrammarLines[k++];
                        p[mark++] = (byte)tok;
                        if (tok == 15) break;
                        p[mark++] = GrammarLines[k++];
                        p[mark++] = GrammarLines[k++];
                    }
                }
                else if (GrammarVersionNumber == 3)
                {
                    int no_tok, l2;
                    p[mark++] = GrammarLines[k++];
                    p[mark++] = GrammarLines[k++];
                    no_tok = (p[mark - 2] & 0xF8) >> 3;
                    for (l2 = 0; l2 < no_tok; l2++)
                    {
                        p[mark++] = GrammarLines[k++];
                        p[mark++] = GrammarLines[k++];
                    }
                }
                else
                {
                    Error("invalid grammar version for Z-code");
                }
            }
        }

        /*  ------------------- Actions and Preactions -------------------------
            (The term "preactions" is traditional: Inform uses the preactions
            table for a different purpose than Infocom used to.)
            The values are written later, when the Z-code offset is known.
            -------------------------------------------------------------------- */

        actions_at = mark;
        mark += NoActions * 2;

        preactions_at = mark;
        if (GrammarVersionNumber == 1 || GrammarVersionNumber == 3)
            mark += NoGrammarTokenRoutines * 2;

        /*  ----------------------- Adjectives Table --------------------------- */

        if (GrammarVersionNumber == 1)
        {
            p[mark] = 0; p[mark + 1] = (byte)NoAdjectives; mark += 2; /* To assist "infodump" */
            AdjectivesOffset = mark;
            DictionaryOffset = mark + 4 * NoAdjectives;

            for (i = 0; i < NoAdjectives; i++)
            {
                j = FinalDictOrder[Adjectives[NoAdjectives - i - 1]]
                    * DICT_ENTRY_BYTE_LENGTH
                    + DictionaryOffset + 7;
                p[mark++] = (byte)(j / 256); p[mark++] = (byte)(j % 256); p[mark++] = 0;
                p[mark++] = (byte)(256 - NoAdjectives + i);
            }
        }
        else if (GrammarVersionNumber == 2)
        {
            p[mark] = 0; p[mark + 1] = 0; mark += 2;
            AdjectivesOffset = mark;
            DictionaryOffset = mark;
        }
        else if (GrammarVersionNumber == 3)
        {
            p[mark] = 0; p[mark + 1] = (byte)NoAdjectives; mark += 2;
            AdjectivesOffset = mark;       /* adjectives_offset points at start of
                                               data, not at length of table word */
            DictionaryOffset = mark + 2 * NoAdjectives;
            for (i = 0; i < NoAdjectives; i++)
            {
                j = FinalDictOrder[Adjectives[i]]
                    * DICT_ENTRY_BYTE_LENGTH
                    + DictionaryOffset + 7;
                p[mark++] = (byte)(j / 256); p[mark++] = (byte)(j % 256);
            }
        }

        /*  ------------------------- Dictionary ------------------------------- */

        dictionary_at = mark;

        Dictionary[0] = 3; Dictionary[1] = (byte)'.';    /* Non-space characters which */
        Dictionary[2] = (byte)',';                                /* force words apart */
        Dictionary[3] = (byte)'"';

        Dictionary[4] = (byte)DICT_ENTRY_BYTE_LENGTH;          /* Length of each entry */
        Dictionary[5] = (byte)(DictEntries / 256);                 /* Number of entries */
        Dictionary[6] = (byte)(DictEntries % 256);

        for (i = 0; i < 7; i++) p[mark++] = Dictionary[i];

        for (i = 0; i < DictEntries; i++)
        {
            k = 7 + i * DICT_ENTRY_BYTE_LENGTH;
            j = mark + FinalDictOrder[i] * DICT_ENTRY_BYTE_LENGTH;
            for (l = 0; l < DICT_ENTRY_BYTE_LENGTH; l++)
                p[j++] = Dictionary[k++];
        }
        mark += DictEntries * DICT_ENTRY_BYTE_LENGTH;

        /*  ------------------------- Module Map ------------------------------- */

        /* (no longer used) */

        /*  ------------------------ Static Arrays ----------------------------- */

        static_arrays_at = mark;
        for (i = 0; i < StaticArrayAreaSize; i++)
            p[mark++] = StaticArrayArea[i];

        /*  ----------------- A gap before the code area -----------------------
            (so that it will start at an exact packed address and so that all
            routine packed addresses are >= 256, hence long constants)
            -------------------------------------------------------------------- */

        while ((mark % LengthScaleFactor) != 0) p[mark++] = 0;
        while (mark < (ScaleFactor * 0x100)) p[mark++] = 0;
        if (OddevenPackingSwitch != 0)
            while ((mark % (ScaleFactor * 2)) != 0) p[mark++] = 0;

        if (mark > 0x0FFFE)
        {
            Error("This program has overflowed the maximum readable-memory size of the Z-machine format. See the memory map below: the start of the area marked \"above readable memory\" must be brought down to $FFFE or less.");
            MemoryMapSetting = 1;
            /* Backpatching the grammar tables requires us to trust some of the
               addresses we've written into Z-machine memory, but they may have
               been truncated to 16 bits, so we can't do it.                    */
            skip_backpatching = TRUE;
        }

        /*  -------------------------- Code Area -------------------------------
            (From this point on we don't write any higher into the "p" buffer.)
            -------------------------------------------------------------------- */

        if (mark > rough_size)
            CompilerError("Paged size exceeds rough estimate.");

        WriteCodeAt = mark;
        if (OMIT_UNUSED_ROUTINES == 0)
        {
            code_length = ZmachinePc;
        }
        else
        {
            if ((uint)ZmachinePc != DfTotalSizeBeforeStripping)
                CompilerError("Code size does not match (zmachine_pc and df_total_size).");
            code_length = (int)DfTotalSizeAfterStripping;
        }
        mark += code_length;

        /*  ------------------ Another synchronising gap ----------------------- */

        if (OddevenPackingSwitch != 0)
        {
            while ((mark % (ScaleFactor * 2)) != ScaleFactor) mark++;
        }
        else
            while ((mark % ScaleFactor) != 0) mark++;

        /*  ------------------------- Strings Area ----------------------------- */

        WriteStringsAt = mark;
        strings_length = StaticStringsExtent;
        mark += strings_length;

        /*  --------------------- Module Linking Data -------------------------- */

        /* (no longer used) */

        /*  --------------------- Is the file too big? ------------------------- */

        OutSize = mark;

        switch (VersionNumber)
        {
            case 3: excess = OutSize - 0x20000; limit = 128; break;
            case 4:
            case 5: excess = OutSize - 0x40000; limit = 256; break;
            case 6:
            case 7:
            case 8: excess = OutSize - 0x80000; limit = 512; break;
        }

        if (excess > 0)
        {
            FatalerrorFmt(
                "The %s exceeds version-%d limit (%dK) by %d bytes",
                 output_called, VersionNumber, limit, excess);
        }

        /*  --------------------------- Offsets -------------------------------- */

        DictionaryOffset = dictionary_at;
        VariablesOffset = globals_at;
        ArraysOffset = arrays_at;
        ActionsOffset = actions_at;
        PreactionsOffset = preactions_at;
        PropDefaultsOffset = prop_defaults_at;
        PropValuesOffset = object_props_at;
        StaticMemoryOffset = grammar_table_at;
        GrammarTableOffset = grammar_table_at;
        StaticArraysOffset = static_arrays_at;

        if (ExtendMemoryMap != 0)
        {
            extend_offset = 256;
            if (NoObjects + 9 > extend_offset) extend_offset = NoObjects + 9;
            while ((extend_offset % LengthScaleFactor) != 0) extend_offset++;
            /* Not sure why above line is necessary, but oddeven_packing
             * will need extend_offset to be even */
            CodeOffset = extend_offset * ScaleFactor;
            if (OddevenPackingSwitch != 0)
                StringsOffset = CodeOffset + ScaleFactor;
            else
                StringsOffset = CodeOffset + (WriteStringsAt - WriteCodeAt);

            /* With the extended memory model, need to specifically check that we
             * haven't overflowed the packed address range for routines or strings.
             * With the standard memory model, we only need the earlier total size
             * check.
             */
            excess = code_length + CodeOffset - (ScaleFactor * 0x10000);
            if (excess > 0)
            {
                FatalerrorFmt(
                    "The code area limit has been exceeded by %d bytes",
                     excess);
            }

            excess = strings_length + StringsOffset - (ScaleFactor * 0x10000);
            if (excess > 0)
            {
                if (OddevenPackingSwitch != 0)
                    FatalerrorFmt(
                        "The strings area limit has been exceeded by %d bytes",
                         excess);
                else
                    FatalerrorFmt(
                        "The code+strings area limit has been exceeded by %d bytes.  Try running Inform again with -B on the command line.",
                         excess);
            }
        }
        else
        {
            CodeOffset = WriteCodeAt;
            StringsOffset = WriteStringsAt;
        }

        /*  --------------------------- The Header ----------------------------- */

        /* Calculate Flags1 and Flags2. */

        flags1 = StatuslineFlag * 2;        /* Bit 1 of Flags 1: statusline style */
        flags1 &= ~ZCODE_HEADER_FLAGS_1_CLR;
        flags1 |= ZCODE_HEADER_FLAGS_1_SET;

        flags2 = 0;
        for (i = 0, k = 1; i < 16; i++, k = k * 2)  /* Flags 2 as needed for any */
            flags2 += k * Flags2Requirements[i];     /* unusual opcodes assembled */
        flags2 &= ~ZCODE_HEADER_FLAGS_2_CLR;
        flags2 |= ZCODE_HEADER_FLAGS_2_SET;

        for (i = 0; i <= 0x3f; i++) p[i] = 0;             /* Begin with 64 blank bytes */

        p[0] = (byte)VersionNumber;                            /* Version number */
        p[1] = (byte)flags1;                                          /* Flags 1 */
        p[2] = (byte)(ReleaseNumber / 256);
        p[3] = (byte)(ReleaseNumber % 256);                           /* Release */
        p[4] = (byte)(WriteCodeAt / 256);
        p[5] = (byte)(WriteCodeAt % 256);                 /* End of paged memory */
        if (VersionNumber == 6)
        {
            j = CodeOffset / ScaleFactor;           /* Packed address of "Main__" */
            p[6] = (byte)(j / 256); p[7] = (byte)(j % 256);
        }
        else
        {
            j = WriteCodeAt + 1;                     /* Initial PC value (bytes) */
            p[6] = (byte)(j / 256); p[7] = (byte)(j % 256);  /* (first opcode in "Main__") */
        }
        p[8] = (byte)(dictionary_at / 256); p[9] = (byte)(dictionary_at % 256);  /* Dictionary */
        p[10] = (byte)(prop_defaults_at / 256); p[11] = (byte)(prop_defaults_at % 256);  /* Objects */
        p[12] = (byte)(globals_at / 256); p[13] = (byte)(globals_at % 256);  /* Dynamic area */
        p[14] = (byte)(grammar_table_at / 256);
        p[15] = (byte)(grammar_table_at % 256);                       /* Static area */
        p[16] = (byte)(flags2 / 256); p[17] = (byte)(flags2 % 256);   /* Flags 2 */
        WriteSerialNumber(p + 18);         /* Serial number: 6 chars of ASCII */
        p[24] = (byte)(abbrevs_at / 256);
        p[25] = (byte)(abbrevs_at % 256);                 /* Abbreviations table */
        p[26] = 0; p[27] = 0;       /* Length of file to be filled in "files.c" */
        p[28] = 0; p[29] = 0;             /* Checksum to be filled in "files.c" */

        if (ExtendMemoryMap != 0)
        {
            j = (WriteCodeAt - extend_offset * ScaleFactor) / LengthScaleFactor;
            p[40] = (byte)(j / 256); p[41] = (byte)(j % 256);      /* Routines offset */
            if (OddevenPackingSwitch != 0)
                j = (WriteStringsAt - extend_offset * ScaleFactor) / LengthScaleFactor;
            p[42] = (byte)(j / 256); p[43] = (byte)(j % 256);     /* = Strings offset */
        }

        if (VersionNumber >= 5)
        {
            p[46] = (byte)(terminating_chars_at / 256);   /* Terminating characters table */
            p[47] = (byte)(terminating_chars_at % 256);
        }

        if (AlphabetModified != 0)
        {
            j = charset_at;
            p[52] = (byte)(j / 256); p[53] = (byte)(j % 256);
        }           /* Character set table address */

        j = headerext_at;
        p[54] = (byte)(j / 256); p[55] = (byte)(j % 256);   /* Header extension table address */

        p[60] = (byte)('0' + ((RELEASE_NUMBER / 100) % 10));
        p[61] = (byte)'.';
        p[62] = (byte)('0' + ((RELEASE_NUMBER / 10) % 10));
        p[63] = (byte)('0' + RELEASE_NUMBER % 10);

        /*  ------------------------ Header Extension -------------------------- */

        /* The numbering in the spec is a little weird -- it's headerext_length
           words *after* the initial length word. We follow the spec numbering
           in this switch statement, so the count is 1-based. */
        for (i = 1; i <= headerext_length; i++)
        {
            switch (i)
            {
                case 3:
                    j = unicode_at;             /* Unicode translation table address */
                    break;
                case 4:
                    j = ZCODE_HEADER_FLAGS_3;                        /* Flags 3 word */
                    break;
                default:
                    j = 0;
                    break;
            }
            p[headerext_at + 2 * i + 0] = (byte)(j / 256);
            p[headerext_at + 2 * i + 1] = (byte)(j % 256);
        }

        /*  ----------------- The Header: Extras for modules ------------------- */

        /* (no longer used) */

        /*  ---- Backpatch the Z-machine, now that all information is in ------- */

        if (skip_backpatching == 0)
        {
            BackpatchZmachineImageZ();

            /* The symbol name, action, and grammar tables must be backpatched specially. */

            if (OMIT_SYMBOL_TABLE == 0)
            {
                for (i = 1; i < id_names_length; i++)
                {
                    int v = 256 * p[IdentifierNamesOffset + i * 2]
                        + p[IdentifierNamesOffset + i * 2 + 1];
                    if (v != 0) v += StringsOffset / ScaleFactor;
                    p[IdentifierNamesOffset + i * 2] = (byte)(v / 256);
                    p[IdentifierNamesOffset + i * 2 + 1] = (byte)(v % 256);
                }
            }

            mark = actions_at;
            for (i = 0; i < NoActions; i++)
            {
                int ax = i;
                if (GRAMMAR_META_FLAG != 0)
                    ax = SortedActions[i].ExternalToInt;
                j = Actions[ax].ByteOffset;
                if (OMIT_UNUSED_ROUTINES != 0)
                    j = (int)DfStrippedAddressForAddress((uint)j);
                j += CodeOffset / ScaleFactor;
                p[mark++] = (byte)(j / 256); p[mark++] = (byte)(j % 256);
            }

            if (GrammarVersionNumber == 1)
            {
                /* backpatch the grammar routine addresses (in preactions) */
                mark = preactions_at;
                for (i = 0; i < NoGrammarTokenRoutines; i++)
                {
                    j = GrammarTokenRoutine[i];
                    if (OMIT_UNUSED_ROUTINES != 0)
                        j = (int)DfStrippedAddressForAddress((uint)j);
                    j += CodeOffset / ScaleFactor;
                    p[mark++] = (byte)(j / 256); p[mark++] = (byte)(j % 256);
                }
                if (GRAMMAR_META_FLAG != 0)
                {
                    /* backpatch the action numbers */
                    for (l = 0; l < NoInformVerbs; l++)
                    {
                        int linecount;
                        k = grammar_table_at + 2 * l;
                        i = p[k] * 256 + p[k + 1];
                        linecount = p[i++];
                        for (j = 0; j < linecount; j++)
                        {
                            int action = p[i + 7];
                            action = SortedActions[action].InternalToExt;
                            p[i + 7] = (byte)action;
                            i += 8;
                        }
                    }
                }
            }
            else if (GrammarVersionNumber == 3)
            {
                /* backpatch the grammar routine addresses (in preactions) */
                mark = preactions_at;
                for (i = 0; i < NoGrammarTokenRoutines; i++)
                {
                    j = GrammarTokenRoutine[i];
                    if (OMIT_UNUSED_ROUTINES != 0)
                        j = (int)DfStrippedAddressForAddress((uint)j);
                    j += CodeOffset / ScaleFactor;
                    p[mark++] = (byte)(j / 256); p[mark++] = (byte)(j % 256);
                }
                if (GRAMMAR_META_FLAG != 0)
                {
                    /* backpatch the action numbers */
                    for (l = 0; l < NoInformVerbs; l++)
                    {
                        int linecount;
                        k = grammar_table_at + 2 * l;
                        i = p[k] * 256 + p[k + 1];
                        linecount = p[i++];
                        for (j = 0; j < linecount; j++)
                        {
                            int word = p[i] * 256 + p[i + 1];
                            int action = word & 0x03FF;
                            int flags = word & 0x0400;
                            int tokcount = (word >> 11) & 0x1F;
                            if (action >= 0 && action < NoActions)
                            {
                                action = SortedActions[action].InternalToExt;
                                word = flags | action | (tokcount << 11);
                                p[i] = (byte)(word / 256); p[i + 1] = (byte)(word % 256);
                            }
                            i = i + 2 + 2 * tokcount;
                        }
                    }
                }
            }
            else if (GrammarVersionNumber == 2)
            {
                for (l = 0; l < NoInformVerbs; l++)
                {
                    int linecount;
                    k = grammar_table_at + 2 * l;
                    i = p[k] * 256 + p[k + 1];
                    linecount = p[i++];
                    for (j = 0; j < linecount; j++)
                    {
                        if (GRAMMAR_META_FLAG != 0)
                        {
                            /* backpatch the action number */
                            int word = p[i] * 256 + p[i + 1];
                            int action = word & 0x03FF;
                            int flags = word & 0xFC00;
                            if (action >= 0 && action < NoActions)
                            {
                                action = SortedActions[action].InternalToExt;
                                word = flags | action;
                                p[i] = (byte)(word / 256); p[i + 1] = (byte)(word % 256);
                            }
                        }
                        i = i + 2;
                        /* backpatch the grammar routine addresses (in tokens) */
                        while (p[i] != 15)
                        {
                            int topbits = (p[i] / 0x40) & 3;
                            int value = p[i + 1] * 256 + p[i + 2];
                            switch (topbits)
                            {
                                case 1:
                                    value = FinalDictOrder[value]
                                            * DICT_ENTRY_BYTE_LENGTH
                                            + DictionaryOffset + 7;
                                    break;
                                case 2:
                                    if (OMIT_UNUSED_ROUTINES != 0)
                                        value = (int)DfStrippedAddressForAddress((uint)value);
                                    value += CodeOffset / ScaleFactor;
                                    break;
                            }
                            p[i + 1] = (byte)(value / 256); p[i + 2] = (byte)(value % 256);
                            i = i + 3;
                        }
                        i++;
                    }
                }
            }
            else
            {
                FatalerrorFmt(
                    "Invalid grammar version: %d", GrammarVersionNumber);
            }
        }

        /*  ---- From here on, it's all reportage: construction is finished ---- */

        if (DebugfileSwitch != 0)
        {
            WriteDebugInformationForActions();

            BeginWritingDebugSections();
            WriteDebugSection("abbreviations", 64);
            WriteDebugSection("abbreviations table", abbrevs_at);
            WriteDebugSection("header extension", headerext_at);
            if (AlphabetModified != 0)
            {
                WriteDebugSection("alphabets table", charset_at);
            }
            if (ZsciiDefnModified != 0)
            {
                WriteDebugSection("Unicode table", unicode_at);
            }
            WriteDebugSection("property defaults", prop_defaults_at);
            WriteDebugSection("object tree", object_tree_at);
            WriteDebugSection("common properties", object_props_at);
            WriteDebugSection("class numbers", ClassNumbersOffset);
            WriteDebugSection("identifier names", IdentifierNamesOffset);
            WriteDebugSection("individual properties", IndividualsOffset);
            WriteDebugSection("global variables", globals_at);
            WriteDebugSection("array space", globals_at + 480);
            WriteDebugSection("grammar table", grammar_table_at);
            WriteDebugSection("actions table", actions_at);
            WriteDebugSection("parsing routines", preactions_at);
            WriteDebugSection("adjectives table", AdjectivesOffset);
            WriteDebugSection("dictionary", dictionary_at);
            WriteDebugSection("code area", WriteCodeAt);
            WriteDebugSection("strings area", WriteStringsAt);
            EndWritingDebugSections(OutSize);
        }

        if (MemoryMapSetting != 0)
        {
            int addr;
            int globseglen = 480;
            if (ZCODE_COMPACT_GLOBALS != 0)
                globseglen = NoGlobals * WORDSIZE;

            {
                Printf("Dynamic +---------------------+   00000\n");
                Printf("memory  |       header        |   %s\n",
                    ShowPercentage(0x40, OutSize));
                Printf("        +---------------------+   00040\n");
                Printf("        |    abbreviations    |   %s\n",
                    ShowPercentage(abbrevs_at - 0x40, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n", (long)abbrevs_at);
                Printf("        | abbreviations table |   %s\n",
                    ShowPercentage(headerext_at - abbrevs_at, OutSize));
                Printf("        +---------------------+   %05lx\n", (long)headerext_at);
                addr = (AlphabetModified != 0 ? charset_at : (ZsciiDefnModified != 0 ? unicode_at : prop_defaults_at));
                Printf("        |  header extension   |   %s\n",
                    ShowPercentage(addr - headerext_at, OutSize));
                if (AlphabetModified != 0)
                {
                    Printf("        + - - - - - - - - - - +   %05lx\n", (long)charset_at);
                    addr = (ZsciiDefnModified != 0 ? unicode_at : prop_defaults_at);
                    Printf("        |   alphabets table   |   %s\n",
                        ShowPercentage(addr - charset_at, OutSize));
                }
                if (ZsciiDefnModified != 0)
                {
                    Printf("        + - - - - - - - - - - +   %05lx\n", (long)unicode_at);
                    Printf("        |    Unicode table    |   %s\n",
                        ShowPercentage(prop_defaults_at - unicode_at, OutSize));
                }
                Printf("        +---------------------+   %05lx\n",
                                                          (long)prop_defaults_at);
                Printf("        |  property defaults  |   %s\n",
                    ShowPercentage(object_tree_at - prop_defaults_at, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n", (long)object_tree_at);
                Printf("        |       objects       |   %s\n",
                    ShowPercentage(object_props_at - object_tree_at, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n",
                                                          (long)object_props_at);
                Printf("        | object short names, |\n");
                Printf("        | common prop values  |   %s\n",
                    ShowPercentage(ClassNumbersOffset - object_props_at, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n",
                                                          (long)ClassNumbersOffset);
                Printf("        | class numbers table |   %s\n",
                    ShowPercentage(IdentifierNamesOffset - ClassNumbersOffset, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n",
                                                          (long)IdentifierNamesOffset);
                Printf("        | symbol names table  |   %s\n",
                    ShowPercentage(IndividualsOffset - IdentifierNamesOffset, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n",
                                                          (long)IndividualsOffset);
                Printf("        | indiv prop values   |   %s\n",
                    ShowPercentage(globals_at - IndividualsOffset, OutSize));
                Printf("        +---------------------+   %05lx\n", (long)globals_at);
                Printf("        |  global variables   |   %s\n",
                    ShowPercentage(globseglen, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n",
                                                          ((long)globals_at) + globseglen);
                Printf("        |       arrays        |   %s\n",
                    ShowPercentage(grammar_table_at - (globals_at + globseglen), OutSize));
                Printf("        +=====================+   %05lx\n",
                                                          (long)grammar_table_at);
                Printf("Readable|    grammar table    |   %s\n",
                    ShowPercentage(actions_at - grammar_table_at, OutSize));
                Printf("memory  + - - - - - - - - - - +   %05lx\n", (long)actions_at);
                Printf("        |       actions       |   %s\n",
                    ShowPercentage(preactions_at - actions_at, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n", (long)preactions_at);
                Printf("        |   parsing routines  |   %s\n",
                    ShowPercentage(AdjectivesOffset - preactions_at, OutSize));
                Printf("        + - - - - - - - - - - +   %05lx\n",
                                                          (long)AdjectivesOffset);
                Printf("        |     adjectives      |   %s\n",
                    ShowPercentage(dictionary_at - AdjectivesOffset, OutSize));
                Printf("        +---------------------+   %05lx\n", (long)dictionary_at);
                addr = (StaticArrayAreaSize != 0 ? static_arrays_at : WriteCodeAt);
                Printf("        |     dictionary      |   %s\n",
                    ShowPercentage(addr - dictionary_at, OutSize));
                if (StaticArrayAreaSize != 0)
                {
                    Printf("        +---------------------+   %05lx\n", (long)static_arrays_at);
                    Printf("        |    static arrays    |   %s\n",
                        ShowPercentage(WriteCodeAt - static_arrays_at, OutSize));
                }
                Printf("        +=====================+   %05lx\n", (long)WriteCodeAt);
                Printf("Above   |       Z-code        |   %s\n",
                    ShowPercentage(WriteStringsAt - WriteCodeAt, OutSize));
                Printf("readable+---------------------+   %05lx\n",
                                                          (long)WriteStringsAt);
                addr = OutSize;
                Printf("memory  |       strings       |   %s\n",
                    ShowPercentage(addr - WriteStringsAt, OutSize));
                Printf("        +---------------------+   %05lx\n", (long)OutSize);
            }
        }
    }

    /// <summary>C: <c>static construct_storyfile_g</c></summary>
    internal void ConstructStoryfileG()
    {
        CStr p;
        int i, j, k, l, mark, strings_length;
        int globals_at, dictionary_at, actions_at, preactions_at,
              abbrevs_at, prop_defaults_at, object_tree_at, object_props_at,
              grammar_table_at, arrays_at, static_arrays_at;
        int threespaces, code_length;
        int rough_size;

        IndividualNameStrings =
            MyCalloc<int>(Sizeof.int32, NoIndividualProperties,
                "identifier name strings")!;
        ActionNameStrings =
            MyCalloc<int>(Sizeof.int32, NoActions + NoFakeActions,
                "action name strings")!;
        AttributeNameStrings =
            MyCalloc<int>(Sizeof.int32, NUM_ATTR_BYTES * 8,
                "attribute name strings")!;
        ArrayNameStrings =
            MyCalloc<int>(Sizeof.int32,
                NoSymbols,
                "array name strings")!;

        WriteTheIdentifierNames();
        threespaces = CompileString("   ", STRCTX_GAME);

        CompressGameText();

        /*  We now know how large the buffer to hold our construction has to be  */

        rough_size = RoughSizeOfPagedMemoryG();
        ZmachinePagedMemory = MyMalloc(rough_size, "output buffer");

        p = ZmachinePagedMemory;

        /* Ok, our policy here will be to set the *_at values all relative
           to RAM. That's so we can write into zmachine_paged_memory[mark]
           and actually hit what we're aiming at.
           All the *_offset values will be set to true Glulx machine
           addresses. */

        /* To get our bearings, figure out where the strings and code are.
           We start with two words, which conventionally identify the
           memory layout. This is why the code starts eight bytes after
           the header. */
        WriteCodeAt = GLULX_HEADER_SIZE + GLULX_STATIC_ROM_SIZE;
        if (OMIT_UNUSED_ROUTINES == 0)
        {
            code_length = ZmachinePc;
        }
        else
        {
            if ((uint)ZmachinePc != DfTotalSizeBeforeStripping)
                CompilerError("Code size does not match (zmachine_pc and df_total_size).");
            code_length = (int)DfTotalSizeAfterStripping;
        }
        WriteStringsAt = WriteCodeAt + code_length;
        strings_length = CompressionTableSize + CompressionStringSize;

        static_arrays_at = WriteStringsAt + strings_length;

        /* Now figure out where RAM starts. */
        WriteRAMAt = static_arrays_at + StaticArrayAreaSize;
        /* The Write_RAM_At boundary must be a multiple of GPAGESIZE. */
        while (WriteRAMAt % GPAGESIZE != 0)
            WriteRAMAt++;

        /* Now work out all those RAM positions. */
        mark = 0;

        /*  ----------------- Variables and Dynamic Arrays --------------------- */

        globals_at = mark;
        for (i = 0; i < NoGlobals; i++)
        {
            j = GlobalInitialValue[i].Value;
            WriteInt32(p + mark, j);
            mark += 4;
        }

        arrays_at = mark;
        for (i = 0; i < DynamicArrayAreaSize; i++)
            p[mark++] = DynamicArrayArea[i];

        /* -------------------------- Dynamic Strings -------------------------- */

        abbrevs_at = mark;
        WriteInt32(p + mark, NoDynamicStrings);
        mark += 4;
        for (i = 0; i < NoDynamicStrings; i++)
        {
            j = WriteStringsAt + CompressedOffsets[threespaces - 1];
            WriteInt32(p + mark, j);
            mark += 4;
        }

        /*  -------------------- Objects and Properties ------------------------ */

        object_tree_at = mark;

        object_props_at = mark + NoObjects * OBJECT_BYTE_LENGTH;

        for (i = 0; i < NoObjects; i++)
        {
            int objmark = mark;
            p[mark++] = 0x70; /* type byte -- object */
            for (j = 0; j < NUM_ATTR_BYTES; j++)
            {
                p[mark++] = Objectatts[i * NUM_ATTR_BYTES + j];
            }
            for (j = 0; j < 6; j++)
            {
                int val = 0;
                switch (j)
                {
                    case 0: /* next object in the linked list. */
                        if (i == NoObjects - 1)
                            val = 0;
                        else
                            val = WriteRAMAt + objmark + OBJECT_BYTE_LENGTH;
                        break;
                    case 1: /* hardware name address */
                        val = WriteStringsAt + CompressedOffsets[Objectsg[i].Shortname - 1];
                        break;
                    case 2: /* property table address */
                        val = WriteRAMAt + object_props_at + Objectsg[i].Propaddr;
                        break;
                    case 3: /* parent */
                        if (Objectsg[i].Parent == 0)
                            val = 0;
                        else
                            val = WriteRAMAt + object_tree_at +
                                (OBJECT_BYTE_LENGTH * (Objectsg[i].Parent - 1));
                        break;
                    case 4: /* sibling */
                        if (Objectsg[i].Next == 0)
                            val = 0;
                        else
                            val = WriteRAMAt + object_tree_at +
                                (OBJECT_BYTE_LENGTH * (Objectsg[i].Next - 1));
                        break;
                    case 5: /* child */
                        if (Objectsg[i].Child == 0)
                            val = 0;
                        else
                            val = WriteRAMAt + object_tree_at +
                                (OBJECT_BYTE_LENGTH * (Objectsg[i].Child - 1));
                        break;
                }
                p[mark++] = (byte)((val >> 24) & 0xFF);
                p[mark++] = (byte)((val >> 16) & 0xFF);
                p[mark++] = (byte)((val >> 8) & 0xFF);
                p[mark++] = (byte)(val & 0xFF);
            }

            for (j = 0; j < GLULX_OBJECT_EXT_BYTES; j++)
            {
                p[mark++] = 0;
            }
        }

        if (object_props_at != mark)
            Error("*** Object table was impossible length ***");

        for (i = 0; i < PropertiesTableSize; i++)
            p[mark + i] = PropertiesTable[i];

        for (i = 0; i < NoObjects; i++)
        {
            int tableaddr = object_props_at + Objectsg[i].Propaddr;
            int tablelen = (int)ReadInt32(p + tableaddr);
            tableaddr += 4;
            for (j = 0; j < tablelen; j++)
            {
                k = (int)ReadInt32(p + tableaddr + 4);
                k += WriteRAMAt + object_props_at;
                WriteInt32(p + tableaddr + 4, k);
                tableaddr += 10;
            }
        }

        mark += PropertiesTableSize;

        prop_defaults_at = mark;
        for (i = 0; i < NoProperties; i++)
        {
            k = Commonprops[i].DefaultValue;
            WriteInt32(p + mark, k);
            mark += 4;
        }

        /*  ----------- Table of Class Prototype Object Numbers ---------------- */

        ClassNumbersOffset = mark;
        for (i = 0; i < NoClasses; i++)
        {
            j = WriteRAMAt + object_tree_at +
                (OBJECT_BYTE_LENGTH * (ClassInfo[i].ObjectNumber - 1));
            WriteInt32(p + mark, j);
            mark += 4;
        }
        WriteInt32(p + mark, 0);
        mark += 4;

        /* -------------------- Table of Property Names ------------------------

           We try to format this bit with some regularity...
           address of common properties
           number of common properties
           address of indiv properties
           number of indiv properties (counted from INDIV_PROP_START)
           address of attributes
           number of attributes (always NUM_ATTR_BYTES*8)
           address of actions
           number of actions
        */

        if (OMIT_SYMBOL_TABLE == 0)
        {
            IdentifierNamesOffset = mark;
            mark += 32; /* eight pairs of values, to be filled in. */

            WriteInt32(p + IdentifierNamesOffset + 0, WriteRAMAt + mark);
            WriteInt32(p + IdentifierNamesOffset + 4, NoProperties);
            for (i = 0; i < NoProperties; i++)
            {
                j = IndividualNameStrings[i];
                if (j != 0)
                    j = WriteStringsAt + CompressedOffsets[j - 1];
                WriteInt32(p + mark, j);
                mark += 4;
            }

            WriteInt32(p + IdentifierNamesOffset + 8, WriteRAMAt + mark);
            WriteInt32(p + IdentifierNamesOffset + 12,
                       NoIndividualProperties - INDIV_PROP_START);
            for (i = INDIV_PROP_START; i < NoIndividualProperties; i++)
            {
                j = IndividualNameStrings[i];
                if (j != 0)
                    j = WriteStringsAt + CompressedOffsets[j - 1];
                WriteInt32(p + mark, j);
                mark += 4;
            }

            WriteInt32(p + IdentifierNamesOffset + 16, WriteRAMAt + mark);
            WriteInt32(p + IdentifierNamesOffset + 20, NUM_ATTR_BYTES * 8);
            for (i = 0; i < NUM_ATTR_BYTES * 8; i++)
            {
                j = AttributeNameStrings[i];
                if (j != 0)
                    j = WriteStringsAt + CompressedOffsets[j - 1];
                WriteInt32(p + mark, j);
                mark += 4;
            }

            WriteInt32(p + IdentifierNamesOffset + 24, WriteRAMAt + mark);
            WriteInt32(p + IdentifierNamesOffset + 28, NoActions + NoFakeActions);
            ActionNamesOffset = mark;
            FakeActionNamesOffset = mark + 4 * NoActions;
            for (i = 0; i < NoActions + NoFakeActions; i++)
            {
                int ax = i;
                if (i < NoActions && GRAMMAR_META_FLAG != 0)
                    ax = SortedActions[i].ExternalToInt;
                j = ActionNameStrings[ax];
                if (j != 0)
                    j = WriteStringsAt + CompressedOffsets[j - 1];
                WriteInt32(p + mark, j);
                mark += 4;
            }

            ArrayNamesOffset = mark;
            WriteInt32(p + mark, NoArrays);
            mark += 4;
            for (i = 0; i < NoArrays; i++)
            {
                j = ArrayNameStrings[i];
                if (j != 0)
                    j = WriteStringsAt + CompressedOffsets[j - 1];
                WriteInt32(p + mark, j);
                mark += 4;
            }
        }
        else
        {
            IdentifierNamesOffset = mark;
            ActionNamesOffset = mark;
            FakeActionNamesOffset = mark;
            ArrayNamesOffset = mark;
        }

        IndividualsOffset = mark;

        /*  ------------------------ Grammar Table ----------------------------- */

        grammar_table_at = mark;

        WriteInt32(p + mark, NoInformVerbs);
        mark += 4;

        mark += NoInformVerbs * 4;

        for (i = 0; i < NoInformVerbs; i++)
        {
            j = mark + WriteRAMAt;
            WriteInt32(p + (grammar_table_at + 4 + i * 4), j);
            if (InformVerbs[i].Used == 0)
            {
                /* This verb was marked unused at locate_dead_grammar_lines()
                   time. Omit the grammar lines. */
                p[mark++] = 0;
                continue;
            }
            p[mark++] = (byte)InformVerbs[i].Lines;
            for (j = 0; j < InformVerbs[i].Lines; j++)
            {
                int tok;
                k = InformVerbs[i].L[j];
                p[mark++] = GrammarLines[k++];
                p[mark++] = GrammarLines[k++];
                p[mark++] = GrammarLines[k++];
                for (; ; )
                {
                    tok = GrammarLines[k++];
                    p[mark++] = (byte)tok;
                    if (tok == 15) break;
                    p[mark++] = GrammarLines[k++];
                    p[mark++] = GrammarLines[k++];
                    p[mark++] = GrammarLines[k++];
                    p[mark++] = GrammarLines[k++];
                }
            }
        }

        /*  ------------------- Actions and Preactions ------------------------- */

        actions_at = mark;
        WriteInt32(p + mark, NoActions);
        mark += 4;
        mark += NoActions * 4;
        /* Values to be written in later. */

        if (DICT_CHAR_SIZE != 1)
        {
            /* If the dictionary is Unicode, we'd like it to be word-aligned. */
            while (mark % 4 != 0)
                p[mark++] = 0;
        }

        preactions_at = mark;
        AdjectivesOffset = mark;
        DictionaryOffset = mark;

        /*  ------------------------- Dictionary ------------------------------- */

        dictionary_at = mark;

        WriteInt32(Dictionary + 0, DictEntries);
        for (i = 0; i < 4; i++)
            p[mark + i] = Dictionary[i];

        for (i = 0; i < DictEntries; i++)
        {
            k = 4 + i * DICT_ENTRY_BYTE_LENGTH;
            j = mark + 4 + FinalDictOrder[i] * DICT_ENTRY_BYTE_LENGTH;
            for (l = 0; l < DICT_ENTRY_BYTE_LENGTH; l++)
                p[j++] = Dictionary[k++];
        }
        mark += 4 + DictEntries * DICT_ENTRY_BYTE_LENGTH;

        /*  -------------------------- All Data -------------------------------- */

        /* The end-of-RAM boundary must be a multiple of GPAGESIZE. */
        while (mark % GPAGESIZE != 0)
            p[mark++] = 0;

        RAMSize = mark;

        if (RAMSize > rough_size)
            CompilerError("RAM size exceeds rough estimate.");

        OutSize = WriteRAMAt + RAMSize;

        /*  --------------------------- Offsets -------------------------------- */

        DictionaryOffset = WriteRAMAt + dictionary_at;
        VariablesOffset = WriteRAMAt + globals_at;
        ArraysOffset = WriteRAMAt + arrays_at;
        ActionsOffset = WriteRAMAt + actions_at;
        PreactionsOffset = WriteRAMAt + preactions_at;
        PropDefaultsOffset = WriteRAMAt + prop_defaults_at;
        ObjectTreeOffset = WriteRAMAt + object_tree_at;
        PropValuesOffset = WriteRAMAt + object_props_at;
        StaticMemoryOffset = WriteRAMAt + grammar_table_at;
        GrammarTableOffset = WriteRAMAt + grammar_table_at;
        AbbreviationsOffset = WriteRAMAt + abbrevs_at;

        CodeOffset = WriteCodeAt;
        StringsOffset = WriteStringsAt;
        StaticArraysOffset = static_arrays_at;

        /*  --------------------------- The Header ----------------------------- */

        /*  ------ Backpatch the machine, now that all information is in ------- */

        {
            BackpatchZmachineImageG();

            /* The action and grammar tables must be backpatched specially. */

            mark = actions_at + 4;
            for (i = 0; i < NoActions; i++)
            {
                int ax = i;
                if (GRAMMAR_META_FLAG != 0)
                    ax = SortedActions[i].ExternalToInt;
                j = Actions[ax].ByteOffset;
                if (OMIT_UNUSED_ROUTINES != 0)
                    j = (int)DfStrippedAddressForAddress((uint)j);
                j += CodeOffset;
                WriteInt32(p + mark, j);
                mark += 4;
            }

            for (l = 0; l < NoInformVerbs; l++)
            {
                int linecount;
                k = grammar_table_at + 4 + 4 * l;
                i = (p[k] << 24) | (p[k + 1] << 16) | (p[k + 2] << 8) | p[k + 3];
                i -= WriteRAMAt;
                linecount = p[i++];
                for (j = 0; j < linecount; j++)
                {
                    if (GRAMMAR_META_FLAG != 0)
                    {
                        /* backpatch the action number */
                        int action = (p[i + 0] << 8) | p[i + 1];
                        action = SortedActions[action].InternalToExt;
                        p[i + 0] = (byte)((action >> 8) & 0xFF);
                        p[i + 1] = (byte)(action & 0xFF);
                    }
                    i = i + 3;
                    while (p[i] != 15)
                    {
                        int topbits = (p[i] / 0x40) & 3;
                        int value = (p[i + 1] << 24) | (p[i + 2] << 16)
                                       | (p[i + 3] << 8) | p[i + 4];
                        switch (topbits)
                        {
                            case 1:
                                value = DictionaryOffset + 4
                                    + FinalDictOrder[value] * DICT_ENTRY_BYTE_LENGTH;
                                break;
                            case 2:
                                if (OMIT_UNUSED_ROUTINES != 0)
                                    value = (int)DfStrippedAddressForAddress((uint)value);
                                value += CodeOffset;
                                break;
                        }
                        WriteInt32(p + (i + 1), value);
                        i = i + 5;
                    }
                    i++;
                }
            }
        }

        /*  ---- From here on, it's all reportage: construction is finished ---- */

        if (DebugfileSwitch != 0)
        {
            WriteDebugInformationForActions();

            BeginWritingDebugSections();
            WriteDebugSection("memory layout id", GLULX_HEADER_SIZE);
            WriteDebugSection("code area", WriteCodeAt);
            WriteDebugSection("string decoding table", WriteStringsAt);
            WriteDebugSection("strings area",
                                WriteStringsAt + CompressionTableSize);
            WriteDebugSection("static array space", static_arrays_at);
            if (static_arrays_at + StaticArrayAreaSize < WriteRAMAt)
            {
                WriteDebugSection
                    ("zero padding", static_arrays_at + StaticArrayAreaSize);
            }
            if (globals_at != 0)
            {
                CompilerError("Failed assumption that globals are at start of Glulx RAM");
            }
            WriteDebugSection("global variables", WriteRAMAt + globals_at);
            WriteDebugSection("array space", WriteRAMAt + arrays_at);
            WriteDebugSection("abbreviations table", WriteRAMAt + abbrevs_at);
            WriteDebugSection("object tree", WriteRAMAt + object_tree_at);
            WriteDebugSection("common properties",
                                WriteRAMAt + object_props_at);
            WriteDebugSection("property defaults",
                                WriteRAMAt + prop_defaults_at);
            WriteDebugSection("class numbers",
                                WriteRAMAt + ClassNumbersOffset);
            WriteDebugSection("identifier names",
                                WriteRAMAt + IdentifierNamesOffset);
            WriteDebugSection("grammar table", WriteRAMAt + grammar_table_at);
            WriteDebugSection("actions table", WriteRAMAt + actions_at);
            WriteDebugSection("dictionary", WriteRAMAt + dictionary_at);
            if (MEMORY_MAP_EXTENSION != 0)
            {
                WriteDebugSection("zero padding", OutSize);
            }
            EndWritingDebugSections(OutSize + MEMORY_MAP_EXTENSION);
        }

        if (MemoryMapSetting != 0)
        {
            int addr;
            {
                Printf("        +---------------------+   000000\n");
                Printf("Read-   |       header        |   %s\n",
                    ShowPercentage(GLULX_HEADER_SIZE, OutSize));
                Printf(" only   +=====================+   %06lx\n", (long)GLULX_HEADER_SIZE);
                Printf("memory  |  memory layout id   |   %s\n",
                    ShowPercentage(WriteCodeAt - GLULX_HEADER_SIZE, OutSize));
                Printf("        +---------------------+   %06lx\n", (long)WriteCodeAt);
                Printf("        |        code         |   %s\n",
                    ShowPercentage(WriteStringsAt - WriteCodeAt, OutSize));
                Printf("        +---------------------+   %06lx\n",
                    (long)WriteStringsAt);
                Printf("        | string decode table |   %s\n",
                    ShowPercentage(CompressionTableSize, OutSize));
                Printf("        + - - - - - - - - - - +   %06lx\n",
                    (long)WriteStringsAt + CompressionTableSize);
                addr = (StaticArrayAreaSize != 0 ? static_arrays_at : WriteRAMAt + globals_at);
                Printf("        |       strings       |   %s\n",
                    ShowPercentage(addr - (WriteStringsAt + CompressionTableSize), OutSize));
                if (StaticArrayAreaSize != 0)
                {
                    Printf("        +---------------------+   %06lx\n",
                        (long)static_arrays_at);
                    Printf("        |    static arrays    |   %s\n",
                        ShowPercentage(WriteRAMAt + globals_at - static_arrays_at, OutSize));
                }
                Printf("        +=====================+   %06lx\n",
                    (long)(WriteRAMAt + globals_at));
                Printf("Dynamic |  global variables   |   %s\n",
                    ShowPercentage(arrays_at - globals_at, OutSize));
                Printf("memory  + - - - - - - - - - - +   %06lx\n",
                    (long)(WriteRAMAt + arrays_at));
                Printf("        |       arrays        |   %s\n",
                    ShowPercentage(abbrevs_at - arrays_at, OutSize));
                Printf("        +---------------------+   %06lx\n",
                    (long)(WriteRAMAt + abbrevs_at));
                Printf("        | printing variables  |   %s\n",
                    ShowPercentage(object_tree_at - abbrevs_at, OutSize));
                Printf("        +---------------------+   %06lx\n",
                    (long)(WriteRAMAt + object_tree_at));
                Printf("        |       objects       |   %s\n",
                    ShowPercentage(object_props_at - object_tree_at, OutSize));
                Printf("        + - - - - - - - - - - +   %06lx\n",
                    (long)(WriteRAMAt + object_props_at));
                Printf("        |   property values   |   %s\n",
                    ShowPercentage(prop_defaults_at - object_props_at, OutSize));
                Printf("        + - - - - - - - - - - +   %06lx\n",
                    (long)(WriteRAMAt + prop_defaults_at));
                Printf("        |  property defaults  |   %s\n",
                    ShowPercentage(ClassNumbersOffset - prop_defaults_at, OutSize));
                Printf("        + - - - - - - - - - - +   %06lx\n",
                    (long)(WriteRAMAt + ClassNumbersOffset));
                Printf("        | class numbers table |   %s\n",
                    ShowPercentage(IdentifierNamesOffset - ClassNumbersOffset, OutSize));
                Printf("        + - - - - - - - - - - +   %06lx\n",
                    (long)(WriteRAMAt + IdentifierNamesOffset));
                Printf("        |   id names table    |   %s\n",
                    ShowPercentage(grammar_table_at - IdentifierNamesOffset, OutSize));
                Printf("        +---------------------+   %06lx\n",
                    (long)(WriteRAMAt + grammar_table_at));
                Printf("        |    grammar table    |   %s\n",
                    ShowPercentage(actions_at - grammar_table_at, OutSize));
                Printf("        + - - - - - - - - - - +   %06lx\n",
                    (long)(WriteRAMAt + actions_at));
                Printf("        |       actions       |   %s\n",
                    ShowPercentage(DictionaryOffset - (WriteRAMAt + actions_at), OutSize));
                Printf("        +---------------------+   %06lx\n",
                    (long)DictionaryOffset);
                Printf("        |     dictionary      |   %s\n",
                    ShowPercentage(OutSize - DictionaryOffset, OutSize));
                if (MEMORY_MAP_EXTENSION == 0)
                {
                    Printf("        +---------------------+   %06lx\n", (long)OutSize);
                }
                else
                {
                    Printf("        +=====================+   %06lx\n", (long)OutSize);
                    Printf("Runtime |       (empty)       |\n");   /* no percentage */
                    Printf("  extn  +---------------------+   %06lx\n", (long)OutSize + MEMORY_MAP_EXTENSION);
                }
            }
        }
    }

    /// <summary>C's <c>putchar</c>.</summary>
    private void Putchar(int c) => Stdout.Putc(c);

    /// <summary>C: <c>static display_frequencies</c></summary>
    internal void DisplayFrequencies()
    {
        int i, j;

        Printf("How frequently abbreviations were used, and roughly\n");
        Printf("how many bytes they saved:  ('_' denotes spaces)\n");

        for (i = 0; i < NoAbbreviations; i++)
        {
            int saving;
            CStr astr;
            if (GlulxMode == 0)
                saving = 2 * ((Abbreviations[i].Freq - 1) * Abbreviations[i].Quality) / 3;
            else
                saving = (Abbreviations[i].Freq - 1) * Abbreviations[i].Quality;

            astr = AbbreviationText(i);
            /* Print the abbreviation text, left-padded to ten spaces, with
               spaces replaced by underscores. */
            for (j = C.Strlen(astr); j < 10; j++)
            {
                Putchar(' ');
            }
            for (j = 0; astr[j] != 0; j++)
            {
                Putchar(astr[j] == ' ' ? '_' : astr[j]);
            }

            Printf(" %5d/%5d   ", Abbreviations[i].Freq, saving);

            if ((i % 3) == 2) Printf("\n");
        }
        if ((i % 3) != 0) Printf("\n");

        if (NoAbbreviations == 0) Printf("None were declared.\n");
    }

    /// <summary>The "In:" lines of the statistics, common to display_statistics_z and _g.</summary>
    private void DisplayStatisticsIn()
    {
        Printf("In:%3d source code files            %6d syntactic lines\n%6d textual lines              %8ld characters ",
               TotalInputFiles, NoSyntaxLines,
               TotalSourceLineCount, (long)TotalCharsRead);
        if (CharacterSetUnicode != 0) Printf("(UTF-8)\n");
        else if (CharacterSetSetting == 0) Printf("(plain ASCII)\n");
        else
        {
            Printf("(ISO 8859-%d %s)\n", CharacterSetSetting,
                   NameOfIsoSet(CharacterSetSetting));
        }
    }

    /// <summary>C: <c>static display_statistics_z</c></summary>
    internal void DisplayStatisticsZ()
    {
        int k_long, rate;
        CStr k_str = "";
        CStr p = ZmachinePagedMemory;
        CStr output_called = "story file";
        int globcount;
        int limit = 0;

        /* Yeah, we're repeating this calculation from construct_storyfile_z() */
        switch (VersionNumber)
        {
            case 3: limit = 128; break;
            case 4:
            case 5: limit = 256; break;
            case 6:
            case 7:
            case 8: limit = 512; break;
        }

        k_long = OutSize / 1024;
        if ((OutSize - 1024 * k_long) >= 512) { k_long++; k_str = ""; }
        else if ((OutSize - 1024 * k_long) > 0) { k_str = ".5"; }
        if (TotalBytesTrans == 0) rate = 0;
        else rate = TotalBytesTrans * 1000 / TotalCharsTrans;

        {
            DisplayStatisticsIn();

            Printf("Allocated:\n%6d symbols                    %8ld bytes of memory\nOut:   Version %d \"%s\" %s %d.%c%c%c%c%c%c (%ld%sK long):\n",
                   NoSymbols,
                   (long)MallocedBytes,
                   VersionNumber,
                   VersionName(VersionNumber),
                   output_called,
                   ReleaseNumber, p[18], p[19], p[20], p[21], p[22], p[23],
                   (long)k_long, k_str);

            if (VersionNumber <= 3 && ZCODE_COMPACT_GLOBALS != 0)
                globcount = NoGlobals - (7 + ZcodeUserGlobalStartNo);
            else
                globcount = NoGlobals - ZcodeUserGlobalStartNo;

            Printf("%6d classes                      %6d objects\n%6d global vars (maximum 233)    %6d variable/array space\n",
                   NoClasses,
                   NoObjects,
                   globcount,
                   DynamicArrayAreaSize);

            Printf(
                   "%6d verbs                        %6d dictionary entries\n%6d grammar lines (version %d)    %6d grammar tokens (unlimited)\n%6d actions                      %6d attributes (maximum %2d)\n%6d common props (maximum %2d)    %6d individual props (unlimited)\n",
                   NoInformVerbs,
                   DictEntries,
                   NoGrammarLines, GrammarVersionNumber,
                   NoGrammarTokens,
                   NoActions,
                   NoAttributes, (VersionNumber == 3) ? 32 : 48,
                   NoProperties - 3, (VersionNumber == 3) ? 29 : 61,
                   NoIndividualProperties - 64);

            if (TrackUnusedRoutines != 0)
            {
                uint diff = DfTotalSizeBeforeStripping - DfTotalSizeAfterStripping;
                Printf(
                       "%6ld bytes of Z-code              %6ld unused bytes %s (%.1f%%)\n",
                       (long)DfTotalSizeBeforeStripping, (long)diff,
                       (OMIT_UNUSED_ROUTINES != 0 ? "stripped out" : "detected"),
                       (double)(100 * (float)diff / (float)DfTotalSizeBeforeStripping));
            }

            Printf(
                   "%6ld characters used in text      %6ld bytes compressed (rate %d.%3ld)\n%6d abbreviations (maximum %d)   %6d routines (unlimited)\n%6ld instructions of Z-code       %6d sequence points\n%6ld bytes readable memory used (maximum 65536)\n%6ld bytes used in Z-machine      %6ld bytes free in Z-machine\n",
                   (long)TotalCharsTrans,
                   (long)TotalBytesTrans,
                   (TotalCharsTrans > TotalBytesTrans) ? 0 : 1,
                   (long)rate,
                   NoAbbreviations, MAX_ABBREVS,
                   NoRoutines,
                   (long)NoInstructions, NoSequencePoints,
                   (long)WriteCodeAt,
                   (long)OutSize,
                   (long)(limit * 1024L) - (long)OutSize);
        }
    }

    /// <summary>C: <c>static display_statistics_g</c></summary>
    internal void DisplayStatisticsG()
    {
        int k_long, rate;
        CStr k_str = "";
        int limit = 1024 * 1024;
        int strings_length = CompressionTableSize + CompressionStringSize;
        CStr output_called = "story file";

        k_long = OutSize / 1024;
        if ((OutSize - 1024 * k_long) >= 512) { k_long++; k_str = ""; }
        else if ((OutSize - 1024 * k_long) > 0) { k_str = ".5"; }

        if (strings_length == 0) rate = 0;
        else rate = strings_length * 1000 / TotalCharsTrans;

        {
            DisplayStatisticsIn();

            {
                var serialnum = CStr.Alloc(8);
                WriteSerialNumber(serialnum);
                Printf("Allocated:\n%6d symbols                    %8ld bytes of memory\nOut:   %s %s %d.%c%c%c%c%c%c (%ld%sK long):\n",
                       NoSymbols,
                       (long)MallocedBytes,
                       VersionName(VersionNumber),
                       output_called,
                       ReleaseNumber,
                       serialnum[0], serialnum[1], serialnum[2],
                       serialnum[3], serialnum[4], serialnum[5],
                       (long)k_long, k_str);
            }

            Printf("%6d classes                      %6d objects\n%6d global vars                  %6d variable/array space\n",
                   NoClasses,
                   NoObjects,
                   NoGlobals,
                   DynamicArrayAreaSize);

            Printf(
                   "%6d verbs                        %6d dictionary entries\n%6d grammar lines (version %d)    %6d grammar tokens (unlimited)\n%6d actions                      %6d attributes (maximum %2d)\n%6d common props (maximum %3d)   %6d individual props (unlimited)\n",
                   NoInformVerbs,
                   DictEntries,
                   NoGrammarLines, GrammarVersionNumber,
                   NoGrammarTokens,
                   NoActions,
                   NoAttributes, NUM_ATTR_BYTES * 8,
                   NoProperties - 3, INDIV_PROP_START - 3,
                   NoIndividualProperties - INDIV_PROP_START);

            if (TrackUnusedRoutines != 0)
            {
                uint diff = DfTotalSizeBeforeStripping - DfTotalSizeAfterStripping;
                Printf(
                       "%6ld bytes of code                %6ld unused bytes %s (%.1f%%)\n",
                       (long)DfTotalSizeBeforeStripping, (long)diff,
                       (OMIT_UNUSED_ROUTINES != 0 ? "stripped out" : "detected"),
                       (double)(100 * (float)diff / (float)DfTotalSizeBeforeStripping));
            }

            Printf(
                   "%6ld characters used in text      %6ld bytes compressed (rate %d.%3ld)\n%6d abbreviations (maximum %d)   %6d routines (unlimited)\n%6ld instructions of code         %6d sequence points\n%6ld bytes writable memory used   %6ld bytes read-only memory used\n%6ld bytes used in machine    %10ld bytes free in machine\n",
                   (long)TotalCharsTrans,
                   (long)strings_length,
                   (TotalCharsTrans > strings_length) ? 0 : 1,
                   (long)rate,
                   NoAbbreviations, MAX_ABBREVS,
                   NoRoutines,
                   (long)NoInstructions, NoSequencePoints,
                   (long)(OutSize - WriteRAMAt),
                   (long)WriteRAMAt,
                   (long)OutSize,
                   (long)limit * 1024L - (long)OutSize);
        }
    }

    /// <summary>C: <c>construct_storyfile</c></summary>
    internal void ConstructStoryfile()
    {
        if (GlulxMode == 0)
            ConstructStoryfileZ();
        else
            ConstructStoryfileG();

        /* Display all the trace/stats info that came out of compilation.

           (Except for the memory map, which uses a bunch of local variables
           from construct_storyfile_z/g(), so it's easier to do that inside
           that function.)
        */

        if (FrequenciesSetting != 0)
            DisplayFrequencies();

        if (ListSymbolsSetting != 0)
            ListSymbols(ListSymbolsSetting);

        if (ListDictSetting != 0)
            ShowDictionary(ListDictSetting);

        if (ListUnicodeSetting != 0)
            ShowUnicodeTranslationTable();

        if (ListVerbsSetting != 0)
            ListVerbTable();

        if (PrintactionsSwitch != 0)
            ListActionTable();

        if (ListObjectsSetting != 0)
            ListObjectTree();

        if (StatisticsSwitch != 0)
        {
            if (GlulxMode == 0)
                DisplayStatisticsZ();
            else
                DisplayStatisticsG();
        }
    }

    // ========================================================================
    //   Data structure management routines
    // ------------------------------------------------------------------------

    /// <summary>C: <c>init_tables_vars</c></summary>
    internal void InitTablesVars()
    {
        ReleaseNumber = 1;
        StatuslineFlag = SCORE_STYLE;

        ZmachinePagedMemory = CStr.Null;

        if (GlulxMode == 0)
        {
            CodeOffset = 0x800;
            ActionsOffset = 0x800;
            PreactionsOffset = 0x800;
            DictionaryOffset = 0x800;
            AdjectivesOffset = 0x800;
            VariablesOffset = 0;
            StringsOffset = 0xc00;
            IndividualsOffset = 0x800;
            IdentifierNamesOffset = 0x800;
            ClassNumbersOffset = 0x800;
            ArraysOffset = 0x0800;
            StaticArraysOffset = 0x0800;
            ZcodeCompactGlobalsAdjustment = 0;
        }
        else
        {
            CodeOffset = 0x12345;
            ActionsOffset = 0x12345;
            PreactionsOffset = 0x12345;
            DictionaryOffset = 0x12345;
            AdjectivesOffset = 0x12345;
            VariablesOffset = 0x12345;
            ArraysOffset = 0x12345;
            StringsOffset = 0x12345;
            IndividualsOffset = 0x12345;
            IdentifierNamesOffset = 0x12345;
            ClassNumbersOffset = 0x12345;
            StaticArraysOffset = 0x12345;
            ZcodeCompactGlobalsAdjustment = -1;
        }
    }

    /// <summary>C: <c>tables_begin_pass</c></summary>
    internal void TablesBeginPass()
    {
    }

    /// <summary>C: <c>tables_allocate_arrays</c></summary>
    internal void TablesAllocateArrays()
    {
    }

    /// <summary>C: <c>tables_free_arrays</c>: allocation for this array happens in construct_storyfile() above.</summary>
    internal void TablesFreeArrays()
    {
        MyFree(ref ZmachinePagedMemory, "output buffer");
    }
}
