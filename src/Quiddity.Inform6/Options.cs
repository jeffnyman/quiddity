// Ported from Inform 6.45: options.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    // enum optionuse: what platform does this option apply to?
    internal const int OPTUSE_ALL = 0;
    internal const int OPTUSE_ZCODE = 1;
    internal const int OPTUSE_GLULX = 2;
    internal const int OPTUSE_OBSOLETE_I5 = 5;
    internal const int OPTUSE_OBSOLETE_I6 = 6;

    // enum optionlimit: what are the requirements for this option's value?
    internal const int OPTLIM_ANY = 0;
    internal const int OPTLIM_TOMAX = 1;
    internal const int OPTLIM_TOMAXZONLY = 2;
    internal const int OPTLIM_MUL256 = 3;
    internal const int OPTLIM_STR = 4;

    /// <summary>An entry of the catalog, as upstream's initializers (and its DEFAULTVAL macros) make one.</summary>
    private static Optiont Opt(string name, string? desc, int use, int limittype = OPTLIM_ANY, int maxval = 0, int z = 0, int g = 0, string? s = null) =>
        new()
        {
            Name = name,
            Desc = desc,
            Use = use,
            Limit = new Optionlimitt { Limittype = limittype, Maxval = maxval },
            Val = new Platformval { Z = z, G = g, S = s },
        };

    /// <summary>C: <c>SELECTVAL(i)</c>: the appropriate part of a platformval (numeric only).</summary>
    private int SELECTVAL(int i) => GlulxMode != 0 ? Alloptions[i].Val.G : Alloptions[i].Val.Z;

    /// <summary>C: <c>static optiont alloptions[]</c>: the catalog of options, ending with a null name.</summary>
    internal Optiont[] Alloptions =
    [
        Opt("MAX_ABBREVS",
            "  MAX_ABBREVS is the maximum number of declared abbreviations.  It is not \n  allowed to exceed 96 in Z-code. (This is not meaningful in Glulx, where \n  there is no limit on abbreviations.)\n",
            OPTUSE_ZCODE, OPTLIM_TOMAX, 96, 64, 64, null),
        Opt("NUM_ATTR_BYTES",
            "  NUM_ATTR_BYTES is the space used to store attribute flags. Each byte \n  stores eight attributes. In Z-code this is always 6 (only 4 are used in \n  v3 games). In Glulx it can be any number which is a multiple of four, \n  plus three.\n",
            OPTUSE_GLULX, OPTLIM_ANY, 0, 6, 7, null),
        Opt("DICT_WORD_SIZE",
            "  DICT_WORD_SIZE is the number of characters in a dictionary word. In \n  Z-code this is always 6 (only 4 are used in v3 games). In Glulx it \n  can be any number.\n",
            OPTUSE_GLULX, OPTLIM_ANY, 0, 6, 9, null),
        Opt("DICT_CHAR_SIZE",
            "  DICT_CHAR_SIZE is the byte size of one character in the dictionary. \n  (This is only meaningful in Glulx, since Z-code has compressed dictionary \n  words.) It can be either 1 (the default) or 4 (to enable full Unicode \n  input.)\n",
            OPTUSE_GLULX, OPTLIM_TOMAX, 4, 1, 1, null),
        Opt("GRAMMAR_VERSION",
            "  GRAMMAR_VERSION defines the table format for the verb grammar. 2 is \n  the Inform standard. 1 is an older version based on Infocom's format. \n  The default is 1 in Z-code, 2 in Glulx.\n",
            OPTUSE_ALL, OPTLIM_ANY, 0, 1, 2, null),
        Opt("GRAMMAR_META_FLAG",
            "  GRAMMAR_META_FLAG indicates actions which have the 'meta' flag by \n  ensure that their values are <= #largest_meta_action. This allows \n  individual actions to be marked 'meta', rather than relying on dict \n  word flags.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 1, 0, 0, null),
        Opt("MAX_DYNAMIC_STRINGS",
            "  MAX_DYNAMIC_STRINGS is the maximum number of string substitution variables \n  (\"@00\" or \"@(0)\").  It is not allowed to exceed 96 in Z-code.\n",
            OPTUSE_ALL, OPTLIM_TOMAXZONLY, 96, 32, 100, null),
        Opt("HASH_TAB_SIZE",
            "  HASH_TAB_SIZE is the size of the hash tables used for the heaviest \n  symbols banks.\n",
            OPTUSE_ALL, OPTLIM_ANY, 0, 512, 512, null),
        Opt("ZCODE_HEADER_EXT_WORDS",
            "  ZCODE_HEADER_EXT_WORDS is the number of words in the Z-code header \n  extension table (Z-Spec 1.0). The -W switch also sets this. It defaults \n  to 3, but can be set higher. (It can be set lower if no Unicode \n  translation table is created.)\n",
            OPTUSE_ZCODE, OPTLIM_ANY, 0, 3, 3, null),
        Opt("ZCODE_HEADER_FLAGS_1",
            "  ZCODE_HEADER_FLAGS_1 gives bits to set in the Flags 1 byte of the \n  header (address $1).\n",
            OPTUSE_ZCODE, OPTLIM_TOMAX, 255, 0, 0, null),
        Opt("ZCODE_HEADER_FLAGS_1_CLR",
            "  ZCODE_HEADER_FLAGS_1_CLR gives bits to clear in the Flags 1 byte of the \n  header (address $1).\n",
            OPTUSE_ZCODE, OPTLIM_TOMAX, 255, 0, 0, null),
        Opt("ZCODE_HEADER_FLAGS_2",
            "  ZCODE_HEADER_FLAGS_2 gives bits to set in the Flags 2 word of the \n  header (address $10-11).\n",
            OPTUSE_ZCODE, OPTLIM_TOMAX, 65535, 0, 0, null),
        Opt("ZCODE_HEADER_FLAGS_2_CLR",
            "  ZCODE_HEADER_FLAGS_2 gives bits to clear in the Flags 2 word of the \n  header (address $10-11).\n",
            OPTUSE_ZCODE, OPTLIM_TOMAX, 65535, 0, 0, null),
        Opt("ZCODE_HEADER_FLAGS_3",
            "  ZCODE_HEADER_FLAGS_3 is the value to store in the Flags 3 word of the \n  header extension table (Z-Spec 1.1).\n",
            OPTUSE_ZCODE, OPTLIM_TOMAX, 65535, 0, 0, null),
        Opt("ZCODE_FILE_END_PADDING",
            "  ZCODE_FILE_END_PADDING, if set, pads the game file length to a multiple \n  of 512 bytes. (Z-code only.)\n",
            OPTUSE_ZCODE, OPTLIM_ANY, 0, 1, 1, null),
        Opt("ZCODE_LESS_DICT_DATA",
            "  ZCODE_LESS_DICT_DATA, if set, provides each dict word with two data bytes \n  rather than three. (Z-code only.)\n",
            OPTUSE_ZCODE, OPTLIM_ANY, 0, 0, 0, null),
        Opt("ZCODE_MAX_INLINE_STRING",
            "  ZCODE_MAX_INLINE_STRING is the length beyond which string literals cannot \n  be inlined in assembly opcodes. (Z-code only.)\n",
            OPTUSE_ZCODE, OPTLIM_ANY, 0, 32, 32, null),
        Opt("ZCODE_COMPACT_GLOBALS",
            "  ZCODE_COMPACT_GLOBALS, if set, reuses space from unused global variables \n  in the global variables segment. (Z-code only.)\n",
            OPTUSE_ZCODE, OPTLIM_ANY, 0, 0, 0, null),
        Opt("INDIV_PROP_START",
            "  Properties 1 to INDIV_PROP_START-1 are common properties; individual \n  properties are numbered INDIV_PROP_START and up.\n",
            OPTUSE_ALL, OPTLIM_ANY, 0, 64, 256, null),
        Opt("MEMORY_MAP_EXTENSION",
            "  MEMORY_MAP_EXTENSION is the number of bytes (all zeroes) to map into \n  memory after the game file. (Glulx only)\n",
            OPTUSE_GLULX, OPTLIM_MUL256, 0, 0, 0, null),
        Opt("GLULX_OBJECT_EXT_BYTES",
            "  GLULX_OBJECT_EXT_BYTES is an amount of additional space to add to each \n  object record. It is initialized to zero bytes, and the game is free to \n  use it as desired. (This is only meaningful in Glulx, since Z-code \n  specifies the object structure.)\n",
            OPTUSE_GLULX, OPTLIM_ANY, 0, 0, 0, null),
        Opt("MAX_STACK_SIZE",
            "  MAX_STACK_SIZE is the maximum size (in bytes) of the interpreter stack \n  during gameplay. (Glulx only)\n",
            OPTUSE_GLULX, OPTLIM_MUL256, 0, 4096, 4096, null),
        Opt("TRANSCRIPT_FORMAT",
            "  TRANSCRIPT_FORMAT, if set to 1, adjusts the gametext.txt transcript for \n  easier machine processing; each line will be prefixed by its context.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 1, 0, 0, null),
        Opt("WARN_UNUSED_ROUTINES",
            "  WARN_UNUSED_ROUTINES, if set to 2, will display a warning for each \n  routine in the game file which is never called. (This includes \n  routines called only from uncalled routines, etc.) If set to 1, will warn \n  only about functions in game code, not in the system library.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 2, 0, 0, null),
        Opt("OMIT_UNUSED_ROUTINES",
            "  OMIT_UNUSED_ROUTINES, if set to 1, will avoid compiling unused routines \n  into the game file.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 1, 0, 0, null),
        Opt("STRIP_UNREACHABLE_LABELS",
            "  STRIP_UNREACHABLE_LABELS, if set to 1, will skip labels in unreachable \n  statements. Jumping to a skipped label is an error. If 0, all labels \n  will be compiled, at the cost of less optimized code. The default is 1.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 1, 1, 1, null),
        Opt("OMIT_SYMBOL_TABLE",
            "  OMIT_SYMBOL_TABLE, if set to 1, will skip compiling debug symbol names \n  into the game file.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 1, 0, 0, null),
        Opt("DICT_IMPLICIT_SINGULAR",
            "  DICT_IMPLICIT_SINGULAR, if set to 1, will cause dict words in noun \n  context to have the '//s' flag if the '//p' flag is not set.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 1, 0, 0, null),
        Opt("DICT_TRUNCATE_FLAG",
            "  DICT_TRUNCATE_FLAG, if set to 1, will set bit 6 of a dict word if the \n  word is truncated (extends beyond DICT_WORD_SIZE). If 0, bit 6 will be \n  set for verbs (legacy behavior). \n",
            OPTUSE_ALL, OPTLIM_TOMAX, 1, 0, 0, null),
        Opt("LONG_DICT_FLAG_BUG",
            "  LONG_DICT_FLAG_BUG, if set to 0, will fix the old bug which ignores \n  the '//p' flag in long dictionary words. If 1, the buggy behavior is \n  retained.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 1, 1, 1, null),
        Opt("SERIAL",
            "  SERIAL, if set, will be used as the six digit serial number written into \n  the header of the output file.\n",
            OPTUSE_ALL, OPTLIM_TOMAX, 999999, 0, 0, null),
        Opt("ZCHAR_TABLE",
            "  ZCHAR_TABLE, if set, gives characters to be placed in the Unicode \n  translation table. If the first character is '+', the characters are \n  added to the default set instead of replacing the default set. Spaces \n  are ignored. @-escapes are allowed.\n",
            OPTUSE_ZCODE, OPTLIM_STR, 0, 0, 0, null),
        Opt("ZALPHABET",
            "  ZALPHABET, if set, will provide the Z-machine alphabet table. Must be \n  exactly 75 characters (ignoring spaces). @-escapes are allowed.\n",
            OPTUSE_ZCODE, OPTLIM_STR, 0, 0, 0, null),
        Opt("BUFFER_LENGTH", null, OPTUSE_OBSOLETE_I5),
        Opt("MAX_BANK_SIZE", null, OPTUSE_OBSOLETE_I5),
        Opt("BANK_CHUNK_SIZE", null, OPTUSE_OBSOLETE_I5),
        Opt("MAX_OLDEPTH", null, OPTUSE_OBSOLETE_I5),
        Opt("MAX_ROUTINES", null, OPTUSE_OBSOLETE_I5),
        Opt("MAX_GCONSTANTS", null, OPTUSE_OBSOLETE_I5),
        Opt("MAX_FORWARD_REFS", null, OPTUSE_OBSOLETE_I5),
        Opt("STACK_SIZE", null, OPTUSE_OBSOLETE_I5),
        Opt("STACK_LONG_SLOTS", null, OPTUSE_OBSOLETE_I5),
        Opt("STACK_SHORT_LENGTH", null, OPTUSE_OBSOLETE_I5),
        Opt("MAX_QTEXT_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_SYMBOLS", null, OPTUSE_OBSOLETE_I6),
        Opt("SYMBOLS_CHUNK_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_OBJECTS", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_ACTIONS", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_ADJECTIVES", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_DICT_ENTRIES", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_STATIC_DATA", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_PROP_TABLE_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_ARRAYS", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_EXPRESSION_NODES", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_VERBS", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_VERBSPACE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_LABELS", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_LINESPACE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_NUM_STATIC_STRINGS", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_STATIC_STRINGS", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_ZCODE_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_LINK_DATA_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_LOW_STRINGS", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_TRANSCRIPT_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_CLASSES", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_INCLUSION_DEPTH", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_SOURCE_FILES", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_INDIV_PROP_TABLE_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_OBJ_PROP_TABLE_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_OBJ_PROP_COUNT", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_LOCAL_VARIABLES", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_GLOBAL_VARIABLES", null, OPTUSE_OBSOLETE_I6),
        Opt("ALLOC_CHUNK_SIZE", null, OPTUSE_OBSOLETE_I6),
        Opt("MAX_UNICODE_CHARS", null, OPTUSE_OBSOLETE_I6),
        default,
    ];

    /// <summary>
    /// C: <c>static find_option</c>: an option entry by name (including obsolete options),
    /// as its index in <see cref="Alloptions"/>, or -1 where upstream returns NULL.
    /// </summary>
    internal int FindOption(CStr str)
    {
        for (var ix = 0; !Alloptions[ix].Name.IsNull; ix++)
        {
            if (C.Strcmp(str, Alloptions[ix].Name) == 0)
                return ix;
        }
        return -1;
    }

    /// <summary>
    /// C: <c>parse_numeric_setting</c>: parses a decimal number as an int32, returning true
    /// if a valid number was found; otherwise prints a warning and returns false.
    /// </summary>
    internal int ParseNumericSetting(CStr str, CStr label, ref int result)
    {
        var cx = str;
        long val;
        int gotlen;

        result = 0;

        while (cx.Value != 0 && C.Isspace(cx.Value)) cx++;
        val = C.Strtol(cx, out var ex, 10);
        gotlen = ex - cx;
        while (ex.Value != 0 && C.Isspace(ex.Value)) ex++;

        if (ex.Value != 0)
        {
            Printf("Bad numerical setting in $ command \"%s=%s\"\n", label, str);
            return FALSE;
        }

        if (cx.Value == '-')
        {
            if (gotlen > 10)
            {
                val = -999999999;
                Printf("Numerical setting underflowed in $ command \"%s=%s\" (limiting to %ld)\n", label, str, val);
            }
        }
        else
        {
            if (gotlen > 9)
            {
                val = 999999999;
                Printf("Numerical setting overflowed in $ command \"%s=%s\" (limiting to %ld)\n", label, str, val);
            }
        }

        result = unchecked((int)val);
        return TRUE;
    }

    /// <summary>C: <c>static parse_string_setting</c>: returns (in result) a newly allocated string.</summary>
    internal int ParseStringSetting(CStr str, CStr label, ref CStr result)
    {
        CStr sval;
        var cx = str;
        int len;

        while (cx.Value != 0 && C.Isspace(cx.Value)) cx++;
        len = C.Strlen(cx);
        while (len != 0 && C.Isspace(cx[len - 1])) len--;

        if (len == 0)
        {
            Printf("String setting was empty in $ command \"%s=%s\"\n", label, str);
            return FALSE;
        }

        sval = MyMalloc(len + 1, "compiler option string");
        C.Strncpy(sval, cx, len);
        sval[len] = 0;

        result = sval;
        return TRUE;
    }

    /// <summary>C: <c>prepare_compiler_options</c>: called from main(), not once per compile.</summary>
    internal void PrepareCompilerOptions()
    {
        for (var ix = 0; !Alloptions[ix].Name.IsNull; ix++)
            Alloptions[ix].Precedence = DEFAULT_OPTPREC;

        GlulxMode = FALSE; /* initial default */
        ApplyCompilerOptions();
    }

    /// <summary>C: <c>set_compiler_option</c>: sets an option to a value, enforcing its limits.</summary>
    internal void SetCompilerOption(CStr str, CStr rawval, int prec)
    {
        var val = 0;
        var sval = CStr.Null;

        var ix = FindOption(str);
        if (ix < 0)
        {
            Printf("No such compiler setting as \"%s\"\n", str);
            return;
        }
        ref var opt = ref Alloptions[ix];
        if (opt.Use == OPTUSE_OBSOLETE_I5)
        {
            if (NowarningsSwitch == 0)
                Printf("The Inform 5 memory setting \"%s\" has been withdrawn.\n", str);
            return;
        }
        if (opt.Use == OPTUSE_OBSOLETE_I6)
        {
            if (NowarningsSwitch == 0)
                Printf("The Inform 6 memory setting \"%s\" is no longer needed and has been withdrawn.\n", str);
            return;
        }

        if (opt.Limit.Limittype == OPTLIM_STR)
        {
            if (ParseStringSetting(rawval, str, ref sval) == 0)
                return;
        }
        else
        {
            if (ParseNumericSetting(rawval, str, ref val) == 0)
                return;
        }

        if (prec < opt.Precedence)
            return;
        opt.Precedence = prec;

        switch (opt.Limit.Limittype)
        {
            case OPTLIM_TOMAXZONLY:
                if (val < 0)
                    val = 0;
                opt.Val.G = val;
                if (val > opt.Limit.Maxval)
                    val = opt.Limit.Maxval;
                opt.Val.Z = val;
                return;
            case OPTLIM_TOMAX:
                if (val < 0)
                    val = 0;
                if (val > opt.Limit.Maxval)
                    val = opt.Limit.Maxval;
                break;
            case OPTLIM_MUL256:
                if (val < 0)
                    val = 0;
                val = (val + 0xFF) & ~0xFF;
                break;
            default:
                break;
        }

        opt.Val.Z = val;
        opt.Val.G = val;
        opt.Val.S = sval;
    }

    /// <summary>C: <c>list_compiler_options</c>: displays all the options (for $LIST).</summary>
    internal void ListCompilerOptions()
    {
        Printf("+--------------------------------------+\n");
        Printf("|  %25s = %-7s |\n", "Compiler option", "Value");
        Printf("+--------------------------------------+\n");

        for (var ix = 0; !Alloptions[ix].Name.IsNull; ix++)
        {
            var val = SELECTVAL(ix);
            var use = Alloptions[ix].Use;
            if (use == OPTUSE_OBSOLETE_I5 || use == OPTUSE_OBSOLETE_I6)
                continue;
            if (GlulxMode == 0)
            {
                if (use == OPTUSE_GLULX)
                    continue;
            }
            else
            {
                if (use == OPTUSE_ZCODE)
                    continue;
            }
            if (ix == OPT_SERIAL)
                continue;

            if (Alloptions[ix].Limit.Limittype == OPTLIM_STR)
            {
                if (Alloptions[ix].Val.S.IsNull)
                    Printf("|  %25s = not set |\n", Alloptions[ix].Name);
                else
                    Printf("|  %25s = \"%s\" |\n", Alloptions[ix].Name, Alloptions[ix].Val.S);
            }
            else
            {
                Printf("|  %25s = %-7d |\n", Alloptions[ix].Name, val);
            }
        }

        Printf("+--------------------------------------+\n");
    }

    /// <summary>C: <c>explain_compiler_option</c>: displays help for a compiler option.</summary>
    internal void ExplainCompilerOption(CStr str)
    {
        var ix = FindOption(str);
        if (ix < 0)
        {
            Printf("No such compiler setting as \"%s\"\n", str);
            return;
        }
        ref var opt = ref Alloptions[ix];
        if (opt.Use == OPTUSE_OBSOLETE_I5)
        {
            Printf("The Inform 5 memory setting \"%s\" has been withdrawn.\n", str);
            return;
        }
        if (opt.Use == OPTUSE_OBSOLETE_I6)
        {
            Printf("The Inform 6 memory setting \"%s\" is no longer needed and has been withdrawn.\n", str);
            return;
        }
        if (opt.Desc.IsNull)
        {
            Printf("(no documentation)");
            return;
        }

        Printf("\n%s", opt.Desc);
        if (opt.Limit.Limittype == OPTLIM_STR)
        {
            var val = opt.Val.S;
            if (val.IsNull)
                Printf("\n  (currently: not set)\n");
            else
                Printf("\n  (currently: \"%s\")\n", val);
        }
        else if (opt.Val.Z == opt.Val.G)
        {
            Printf("\n  (currently: %d)\n", opt.Val.Z);
        }
        else
        {
            Printf("\n  (currently: %d for Z-code, %d for Glulx)\n", opt.Val.Z, opt.Val.G);
        }
    }

    /// <summary>C: <c>apply_compiler_options</c>: applies the options to the compiler variables.</summary>
    internal void ApplyCompilerOptions()
    {
        MAX_ABBREVS = SELECTVAL(OPT_MAX_ABBREVS);
        NUM_ATTR_BYTES = SELECTVAL(OPT_NUM_ATTR_BYTES);
        DICT_WORD_SIZE = SELECTVAL(OPT_DICT_WORD_SIZE);
        DICT_CHAR_SIZE = SELECTVAL(OPT_DICT_CHAR_SIZE);
        GRAMMAR_META_FLAG = SELECTVAL(OPT_GRAMMAR_META_FLAG);
        MAX_DYNAMIC_STRINGS = SELECTVAL(OPT_MAX_DYNAMIC_STRINGS);
        HASH_TAB_SIZE = SELECTVAL(OPT_HASH_TAB_SIZE);
        ZCODE_HEADER_EXT_WORDS = SELECTVAL(OPT_ZCODE_HEADER_EXT_WORDS);
        ZCODE_HEADER_FLAGS_1_SET = SELECTVAL(OPT_ZCODE_HEADER_FLAGS_1);
        ZCODE_HEADER_FLAGS_1_CLR = SELECTVAL(OPT_ZCODE_HEADER_FLAGS_1_CLR);
        ZCODE_HEADER_FLAGS_2_SET = SELECTVAL(OPT_ZCODE_HEADER_FLAGS_2);
        ZCODE_HEADER_FLAGS_2_CLR = SELECTVAL(OPT_ZCODE_HEADER_FLAGS_2_CLR);
        ZCODE_HEADER_FLAGS_3 = SELECTVAL(OPT_ZCODE_HEADER_FLAGS_3);
        ZCODE_FILE_END_PADDING = SELECTVAL(OPT_ZCODE_FILE_END_PADDING);
        ZCODE_LESS_DICT_DATA = SELECTVAL(OPT_ZCODE_LESS_DICT_DATA);
        ZCODE_MAX_INLINE_STRING = SELECTVAL(OPT_ZCODE_MAX_INLINE_STRING);
        ZCODE_COMPACT_GLOBALS = SELECTVAL(OPT_ZCODE_COMPACT_GLOBALS);
        INDIV_PROP_START = SELECTVAL(OPT_INDIV_PROP_START);
        MEMORY_MAP_EXTENSION = SELECTVAL(OPT_MEMORY_MAP_EXTENSION);
        GLULX_OBJECT_EXT_BYTES = SELECTVAL(OPT_GLULX_OBJECT_EXT_BYTES);
        MAX_STACK_SIZE = SELECTVAL(OPT_MAX_STACK_SIZE);
        TRANSCRIPT_FORMAT = SELECTVAL(OPT_TRANSCRIPT_FORMAT);
        WARN_UNUSED_ROUTINES = SELECTVAL(OPT_WARN_UNUSED_ROUTINES);
        OMIT_UNUSED_ROUTINES = SELECTVAL(OPT_OMIT_UNUSED_ROUTINES);
        STRIP_UNREACHABLE_LABELS = SELECTVAL(OPT_STRIP_UNREACHABLE_LABELS);
        OMIT_SYMBOL_TABLE = SELECTVAL(OPT_OMIT_SYMBOL_TABLE);
        DICT_IMPLICIT_SINGULAR = SELECTVAL(OPT_DICT_IMPLICIT_SINGULAR);
        DICT_TRUNCATE_FLAG = SELECTVAL(OPT_DICT_TRUNCATE_FLAG);
        LONG_DICT_FLAG_BUG = SELECTVAL(OPT_LONG_DICT_FLAG_BUG);

        /* Serial number: only set it if a non-default value has been given. */
        if (Alloptions[OPT_SERIAL].Precedence > DEFAULT_OPTPREC)
        {
            var val = SELECTVAL(OPT_SERIAL);
            C.Sprintf(SerialCodeBuffer, "%06d", val);
            SerialCodeGivenInProgram = TRUE;
        }
    }

    /// <summary>C: <c>get_current_option_value</c>.</summary>
    internal int GetCurrentOptionValue(int optnum) => SELECTVAL(optnum);

    /// <summary>C: <c>get_current_option_string_value</c> (OPTLIM_STR only).</summary>
    internal CStr GetCurrentOptionStringValue(int optnum) => Alloptions[optnum].Val.S;

    /// <summary>C: <c>get_current_option_precedence</c>.</summary>
    internal int GetCurrentOptionPrecedence(int optnum) => Alloptions[optnum].Precedence;

    /// <summary>
    /// C: <c>set_current_option_precedence</c>: sets an option late in compilation; false if
    /// it has already been set with higher precedence.
    /// </summary>
    internal int SetCurrentOptionPrecedence(int optnum, int val)
    {
        if (Alloptions[optnum].Precedence > SRCCODE_OPTPREC)
            return FALSE;

        Alloptions[optnum].Precedence = SRCCODE_OPTPREC;
        if (GlulxMode == 0)
            Alloptions[optnum].Val.Z = val;
        else
            Alloptions[optnum].Val.G = val;

        return TRUE;
    }
}
