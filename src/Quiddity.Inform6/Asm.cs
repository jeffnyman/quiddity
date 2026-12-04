// Ported from Inform 6.45: asm.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Inform6.Inform6Compiler.AsmDefs;

namespace Quiddity.Inform6;

/* ------------------------------------------------------------------------- */
/*   "asm" : The Inform assembler                                            */
/* ------------------------------------------------------------------------- */

public sealed partial class Inform6Compiler
{
    /// <summary>The file-local macros of asm.c.</summary>
    internal static class AsmDefs
    {
        /* Flags which can be set */
        public const int St = 1;      /* Store */
        public const int Br = 2;      /* Branch */
        public const int Rf = 4;      /* "Return flag": execution never continues after this
                                         opcode (e.g., is a return or unconditional jump) */
        public const int St2 = 8;     /* Store2 (second-to-last operand is store (Glulx)) */

        /* Codes for any unusual operand assembly rules */
        /* Z-code: */
        public const int VARIAB = 1;  /* First operand expected to be a variable name and
                                         assembled to a short constant: the variable number */
        public const int TEXT = 2;    /* One text operand, to be Z-encoded into the program */
        public const int LABEL = 3;   /* One operand, a label, given as long constant offset */
        public const int CALL = 4;    /* First operand is name of a routine, to be assembled
                                         as long constant (the routine's packed address):
                                         as if the name were prefixed by #r$ */

        /* Glulx: (bit flags for Glulx VM features) */
        public const int GOP_Unicode = 1;       /* uses_unicode_features */
        public const int GOP_MemHeap = 2;       /* uses_memheap_features */
        public const int GOP_Acceleration = 4;  /* uses_acceleration_features */
        public const int GOP_Float = 8;         /* uses_float_features */
        public const int GOP_ExtUndo = 16;      /* uses_extundo_features */
        public const int GOP_Double = 32;       /* uses_double_features */

        /* Codes for the number of operands */
        public const int TWO = 1;      /* 2 (with certain types of operand, compiled as VAR) */
        public const int VAR = 2;      /* 0 to 4 */
        public const int VAR_LONG = 3; /* 0 to 8 */
        public const int ONE = 4;      /* 1 */
        public const int ZERO = 5;     /* 0 */
        public const int EXT = 6;      /* Extended opcode set VAR: 0 to 4 */
        public const int EXT_LONG = 7; /* Extended: 0 to 8 (not used by the canonical opcodes) */

        public const int MAX_TRACE_STRING_LEN = 35;
    }

    /// <summary>C: <c>static uchar * zcode_holding_area</c>: area holding code yet to be transferred to zcode_area.</summary>
    internal CStr ZcodeHoldingArea;

    /// <summary>C: <c>static memory_list zcode_holding_area_memlist</c></summary>
    internal MemoryList ZcodeHoldingAreaMemlist = new();

    /// <summary>C: <c>static uchar * zcode_markers</c>: bytes holding marker values for this code.</summary>
    internal CStr ZcodeMarkers;

    /// <summary>C: <c>static memory_list zcode_markers_memlist</c></summary>
    internal MemoryList ZcodeMarkersMemlist = new();

    /// <summary>C: <c>static int zcode_ha_size</c>: number of bytes in holding area.</summary>
    internal int ZcodeHaSize;

    /// <summary>C: <c>uchar * zcode_area</c>: array to hold assembled code.</summary>
    internal CStr ZcodeArea;

    /// <summary>C: <c>memory_list zcode_area_memlist</c></summary>
    internal MemoryList ZcodeAreaMemlist = new();

    /// <summary>C: <c>int32 zmachine_pc</c>: PC position of assembly (byte offset from start of Z-code area).</summary>
    internal int ZmachinePc;

    /// <summary>C: <c>int32 no_instructions</c></summary>
    internal int NoInstructions;

    /// <summary>C: <c>int execution_never_reaches_here</c> (see EXECSTATE flags).</summary>
    internal int ExecutionNeverReachesHere;

    /// <summary>C: <c>static int next_label</c></summary>
    internal int NextLabel;

    /// <summary>C: <c>static int next_sequence_point</c></summary>
    internal int NextSequencePoint;

    /// <summary>C: <c>int no_sequence_points</c></summary>
    internal int NoSequencePoints;

    /// <summary>C: <c>static int label_moved_error_already_given</c></summary>
    internal int LabelMovedErrorAlreadyGiven;

    /// <summary>C: <c>int sequence_point_follows</c></summary>
    internal int SequencePointFollows;

    /// <summary>C: <c>int uses_unicode_features</c></summary>
    internal int UsesUnicodeFeatures;

    /// <summary>C: <c>int uses_memheap_features</c></summary>
    internal int UsesMemheapFeatures;

    /// <summary>C: <c>int uses_acceleration_features</c></summary>
    internal int UsesAccelerationFeatures;

    /// <summary>C: <c>int uses_float_features</c></summary>
    internal int UsesFloatFeatures;

    /// <summary>C: <c>int uses_extundo_features</c></summary>
    internal int UsesExtundoFeatures;

    /// <summary>C: <c>int uses_double_features</c></summary>
    internal int UsesDoubleFeatures;

    /// <summary>C: <c>debug_location statement_debug_location</c></summary>
    internal DebugLocation StatementDebugLocation;

    /// <summary>C: <c>variableinfo * variables</c>: local variables first, then globals.</summary>
    internal Variableinfo[] Variables = null!;

    /// <summary>C: <c>memory_list variables_memlist</c></summary>
    internal MemoryList VariablesMemlist = new();

    /// <summary>C: <c>assembly_instruction AI</c></summary>
    internal AssemblyInstruction AI = new();

    /// <summary>C: <c>static char[128] opcode_syntax_string</c></summary>
    internal CStr OpcodeSyntaxString = CStr.Alloc(128);

    /// <summary>C: <c>static int routine_symbol</c></summary>
    internal int RoutineSymbol;

    /// <summary>C: <c>static memory_list current_routine_name</c> (a list of chars, with no external pointer).</summary>
    internal MemoryList CurrentRoutineName = new();

    /// <summary>C: <c>static int32 routine_start_pc</c></summary>
    internal int RoutineStartPc;

    /// <summary>C: <c>int32 * named_routine_symbols</c></summary>
    internal int[] NamedRoutineSymbols = null!;

    /// <summary>C: <c>static memory_list named_routine_symbols_memlist</c></summary>
    internal MemoryList NamedRoutineSymbolsMemlist = new();

    /// <summary>C: <c>static labelinfo * labels</c></summary>
    internal Labelinfo[] Labels = null!;

    /// <summary>C: <c>static memory_list labels_memlist</c></summary>
    internal MemoryList LabelsMemlist = new();

    /// <summary>C: <c>static int first_label</c></summary>
    internal int FirstLabel;

    /// <summary>C: <c>static int last_label</c></summary>
    internal int LastLabel;

    /// <summary>C: <c>static int * labeluse</c></summary>
    internal int[] Labeluse = null!;

    /// <summary>C: <c>static memory_list labeluse_memlist</c></summary>
    internal MemoryList LabeluseMemlist = new();

    /// <summary>C: <c>static int labeluse_size</c></summary>
    internal int LabeluseSize;

    /// <summary>C: <c>static sequencepointinfo * sequence_points</c></summary>
    internal Sequencepointinfo[] SequencePoints = null!;

    /// <summary>C: <c>static memory_list sequence_points_memlist</c></summary>
    internal MemoryList SequencePointsMemlist = new();

    private static Opcodez Oz(string name, int version1, int version2, int extension, int code, int flags, int opRules, int flags2Set, int no) =>
        new()
        {
            Name = name,
            Version1 = version1,
            Version2 = version2,
            Extension = extension,
            Code = code,
            Flags = flags,
            OpRules = opRules,
            Flags2Set = flags2Set,
            No = no,
        };

    private static Opcodeg Og(string name, int code, int flags, int opRules, int no) =>
        new() { Name = name, Code = code, Flags = flags, OpRules = opRules, No = no };

    /// <summary>C: <c>static opcodez[120] opcodes_table_z</c></summary>
    internal Opcodez[] OpcodesTableZ =
    [
        /* Opcodes introduced in Version 3 */

        /* 0 */ Oz("je",              3, 0, -1, 0x01,     Br,      0, 0, TWO),
        /* 1 */ Oz("jl",              3, 0, -1, 0x02,     Br,      0, 0, TWO),
        /* 2 */ Oz("jg",              3, 0, -1, 0x03,     Br,      0, 0, TWO),
        /* 3 */ Oz("dec_chk",         3, 0, -1, 0x04,     Br, VARIAB, 0, TWO),
        /* 4 */ Oz("inc_chk",         3, 0, -1, 0x05,     Br, VARIAB, 0, TWO),
        /* 5 */ Oz("jin",             3, 0, -1, 0x06,     Br,      0, 0, TWO),
        /* 6 */ Oz("test",            3, 0, -1, 0x07,     Br,      0, 0, TWO),
        /* 7 */ Oz("or",              3, 0, -1, 0x08,     St,      0, 0, TWO),
        /* 8 */ Oz("and",             3, 0, -1, 0x09,     St,      0, 0, TWO),
        /* 9 */ Oz("test_attr",       3, 0, -1, 0x0A,     Br,      0, 0, TWO),
        /* 10 */ Oz("set_attr",       3, 0, -1, 0x0B,      0,      0, 0, TWO),
        /* 11 */ Oz("clear_attr",     3, 0, -1, 0x0C,      0,      0, 0, TWO),
        /* 12 */ Oz("store",          3, 0, -1, 0x0D,      0, VARIAB, 0, TWO),
        /* 13 */ Oz("insert_obj",     3, 0, -1, 0x0E,      0,      0, 0, TWO),
        /* 14 */ Oz("loadw",          3, 0, -1, 0x0F,     St,      0, 0, TWO),
        /* 15 */ Oz("loadb",          3, 0, -1, 0x10,     St,      0, 0, TWO),
        /* 16 */ Oz("get_prop",       3, 0, -1, 0x11,     St,      0, 0, TWO),
        /* 17 */ Oz("get_prop_addr",  3, 0, -1, 0x12,     St,      0, 0, TWO),
        /* 18 */ Oz("get_next_prop",  3, 0, -1, 0x13,     St,      0, 0, TWO),
        /* 19 */ Oz("add",            3, 0, -1, 0x14,     St,      0, 0, TWO),
        /* 20 */ Oz("sub",            3, 0, -1, 0x15,     St,      0, 0, TWO),
        /* 21 */ Oz("mul",            3, 0, -1, 0x16,     St,      0, 0, TWO),
        /* 22 */ Oz("div",            3, 0, -1, 0x17,     St,      0, 0, TWO),
        /* 23 */ Oz("mod",            3, 0, -1, 0x18,     St,      0, 0, TWO),
        /* 24 */ Oz("call",           3, 0, -1, 0x20,     St,   CALL, 0, VAR),
        /* 25 */ Oz("storew",         3, 0, -1, 0x21,      0,      0, 0, VAR),
        /* 26 */ Oz("storeb",         3, 0, -1, 0x22,      0,      0, 0, VAR),
        /* 27 */ Oz("put_prop",       3, 0, -1, 0x23,      0,      0, 0, VAR),
        /* This is the version of "read" called "sread" internally: */
        /* 28 */ Oz("read",           3, 4, -1, 0x24,      0,      0, 0, VAR),
        /* 29 */ Oz("print_char",     3, 0, -1, 0x25,      0,      0, 0, VAR),
        /* 30 */ Oz("print_num",      3, 0, -1, 0x26,      0,      0, 0, VAR),
        /* 31 */ Oz("random",         3, 0, -1, 0x27,     St,      0, 0, VAR),
        /* 32 */ Oz("push",           3, 0, -1, 0x28,      0,      0, 0, VAR),
        /* 33 */ Oz("pull",           3, 5,  6, 0x29,      0, VARIAB, 0, VAR),
        /* 34 */ Oz("split_window",   3, 0, -1, 0x2A,      0,      0, 0, VAR),
        /* 35 */ Oz("set_window",     3, 0, -1, 0x2B,      0,      0, 0, VAR),
        /* 36 */ Oz("output_stream",  3, 0, -1, 0x33,      0,      0, 0, VAR),
        /* 37 */ Oz("input_stream",   3, 0, -1, 0x34,      0,      0, 0, VAR),
        /* 38 */ Oz("sound_effect",   3, 0, -1, 0x35,      0,      0, 7, VAR),
        /* 39 */ Oz("jz",             3, 0, -1, 0x00,     Br,      0, 0, ONE),
        /* 40 */ Oz("get_sibling",    3, 0, -1, 0x01,  St + Br,    0, 0, ONE),
        /* 41 */ Oz("get_child",      3, 0, -1, 0x02,  St + Br,    0, 0, ONE),
        /* 42 */ Oz("get_parent",     3, 0, -1, 0x03,     St,      0, 0, ONE),
        /* 43 */ Oz("get_prop_len",   3, 0, -1, 0x04,     St,      0, 0, ONE),
        /* 44 */ Oz("inc",            3, 0, -1, 0x05,      0, VARIAB, 0, ONE),
        /* 45 */ Oz("dec",            3, 0, -1, 0x06,      0, VARIAB, 0, ONE),
        /* 46 */ Oz("print_addr",     3, 0, -1, 0x07,      0,      0, 0, ONE),
        /* 47 */ Oz("remove_obj",     3, 0, -1, 0x09,      0,      0, 0, ONE),
        /* 48 */ Oz("print_obj",      3, 0, -1, 0x0A,      0,      0, 0, ONE),
        /* 49 */ Oz("ret",            3, 0, -1, 0x0B,     Rf,      0, 0, ONE),
        /* 50 */ Oz("jump",           3, 0, -1, 0x0C,     Rf,  LABEL, 0, ONE),
        /* 51 */ Oz("print_paddr",    3, 0, -1, 0x0D,      0,      0, 0, ONE),
        /* 52 */ Oz("load",           3, 0, -1, 0x0E,     St, VARIAB, 0, ONE),
        /* 53 */ Oz("not",            3, 3,  0, 0x0F,     St,      0, 0, ONE),
        /* 54 */ Oz("rtrue",          3, 0, -1, 0x00,     Rf,      0, 0, ZERO),
        /* 55 */ Oz("rfalse",         3, 0, -1, 0x01,     Rf,      0, 0, ZERO),
        /* 56 */ Oz("print",          3, 0, -1, 0x02,      0,   TEXT, 0, ZERO),
        /* 57 */ Oz("print_ret",      3, 0, -1, 0x03,     Rf,   TEXT, 0, ZERO),
        /* 58 */ Oz("nop",            3, 0, -1, 0x04,      0,      0, 0, ZERO),
        /* 59 */ Oz("save",           3, 3,  1, 0x05,     Br,      0, 0, ZERO),
        /* 60 */ Oz("restore",        3, 3,  2, 0x06,     Br,      0, 0, ZERO),
        /* 61 */ Oz("restart",        3, 0, -1, 0x07,      0,      0, 0, ZERO),
        /* 62 */ Oz("ret_popped",     3, 0, -1, 0x08,     Rf,      0, 0, ZERO),
        /* 63 */ Oz("pop",            3, 4, -1, 0x09,      0,      0, 0, ZERO),
        /* 64 */ Oz("quit",           3, 0, -1, 0x0A,     Rf,      0, 0, ZERO),
        /* 65 */ Oz("new_line",       3, 0, -1, 0x0B,      0,      0, 0, ZERO),
        /* 66 */ Oz("show_status",    3, 3, -1, 0x0C,      0,      0, 0, ZERO),
        /* 67 */ Oz("verify",         3, 0, -1, 0x0D,     Br,      0, 0, ZERO),

        /* Opcodes introduced in Version 4 */

        /* 68 */ Oz("call_2s",        4, 0, -1, 0x19,     St,   CALL, 0, TWO),
        /* 69 */ Oz("call_vs",        4, 0, -1, 0x20,     St,   CALL, 0, VAR),
        /* This is the version of "read" called "aread" internally: */
        /* 70 */ Oz("read",           5, 0, -1, 0x24,     St,      0, 0, VAR),
        /* 71 */ Oz("call_vs2",       4, 0, -1, 0x2C,     St,   CALL, 0, VAR_LONG),
        /* 72 */ Oz("erase_window",   4, 0, -1, 0x2D,      0,      0, 0, VAR),
        /* 73 */ Oz("erase_line",     4, 0, -1, 0x2E,      0,      0, 0, VAR),
        /* 74 */ Oz("set_cursor",     4, 0, -1, 0x2F,      0,      0, 0, VAR),
        /* 75 */ Oz("get_cursor",     4, 0, -1, 0x30,      0,      0, 0, VAR),
        /* 76 */ Oz("set_text_style", 4, 0, -1, 0x31,      0,      0, 0, VAR),
        /* 77 */ Oz("buffer_mode",    4, 0, -1, 0x32,      0,      0, 0, VAR),
        /* 78 */ Oz("read_char",      4, 0, -1, 0x36,     St,      0, 0, VAR),
        /* 79 */ Oz("scan_table",     4, 0, -1, 0x37,  St + Br,    0, 0, VAR),
        /* 80 */ Oz("call_1s",        4, 0, -1, 0x08,     St,   CALL, 0, ONE),

        /* Opcodes introduced in Version 5 */

        /* 81 */ Oz("call_2n",        5, 0, -1, 0x1a,      0,   CALL, 0, TWO),
        /* 82 */ Oz("set_colour",     5, 0, -1, 0x1b,      0,      0, 6, TWO),
        /* 83 */ Oz("throw",          5, 0, -1, 0x1c,      0,      0, 0, TWO),
        /* 84 */ Oz("call_vn",        5, 0, -1, 0x39,      0,   CALL, 0, VAR),
        /* 85 */ Oz("call_vn2",       5, 0, -1, 0x3a,      0,   CALL, 0, VAR_LONG),
        /* 86 */ Oz("tokenise",       5, 0, -1, 0x3b,      0,      0, 0, VAR),
        /* 87 */ Oz("encode_text",    5, 0, -1, 0x3c,      0,      0, 0, VAR),
        /* 88 */ Oz("copy_table",     5, 0, -1, 0x3d,      0,      0, 0, VAR),
        /* 89 */ Oz("print_table",    5, 0, -1, 0x3e,      0,      0, 0, VAR),
        /* 90 */ Oz("check_arg_count", 5, 0, -1, 0x3f,    Br,      0, 0, VAR),
        /* 91 */ Oz("call_1n",        5, 0, -1, 0x0F,      0,   CALL, 0, ONE),
        /* 92 */ Oz("catch",          5, 0, -1, 0x09,     St,      0, 0, ZERO),
        /* 93 */ Oz("piracy",         5, 0, -1, 0x0F,     Br,      0, 0, ZERO),
        /* 94 */ Oz("log_shift",      5, 0, -1, 0x02,     St,      0, 0, EXT),
        /* 95 */ Oz("art_shift",      5, 0, -1, 0x03,     St,      0, 0, EXT),
        /* 96 */ Oz("set_font",       5, 0, -1, 0x04,     St,      0, 0, EXT),
        /* 97 */ Oz("save_undo",      5, 0, -1, 0x09,     St,      0, 4, EXT),
        /* 98 */ Oz("restore_undo",   5, 0, -1, 0x0A,     St,      0, 4, EXT),

        /* Opcodes introduced in Version 6 */

        /* 99 */  Oz("draw_picture",  6, 6, -1, 0x05,      0,      0, 3, EXT),
        /* 100 */ Oz("picture_data",  6, 6, -1, 0x06,     Br,      0, 3, EXT),
        /* 101 */ Oz("erase_picture", 6, 6, -1, 0x07,      0,      0, 3, EXT),
        /* 102 */ Oz("set_margins",   6, 6, -1, 0x08,      0,      0, 0, EXT),
        /* 103 */ Oz("move_window",   6, 6, -1, 0x10,      0,      0, 0, EXT),
        /* 104 */ Oz("window_size",   6, 6, -1, 0x11,      0,      0, 0, EXT),
        /* 105 */ Oz("window_style",  6, 6, -1, 0x12,      0,      0, 0, EXT),
        /* 106 */ Oz("get_wind_prop", 6, 6, -1, 0x13,     St,      0, 0, EXT),
        /* 107 */ Oz("scroll_window", 6, 6, -1, 0x14,      0,      0, 0, EXT),
        /* 108 */ Oz("pop_stack",     6, 6, -1, 0x15,      0,      0, 0, EXT),
        /* 109 */ Oz("read_mouse",    6, 6, -1, 0x16,      0,      0, 5, EXT),
        /* 110 */ Oz("mouse_window",  6, 6, -1, 0x17,      0,      0, 5, EXT),
        /* 111 */ Oz("push_stack",    6, 6, -1, 0x18,     Br,      0, 0, EXT),
        /* 112 */ Oz("put_wind_prop", 6, 6, -1, 0x19,      0,      0, 0, EXT),
        /* 113 */ Oz("print_form",    6, 6, -1, 0x1a,      0,      0, 0, EXT),
        /* 114 */ Oz("make_menu",     6, 6, -1, 0x1b,     Br,      0, 8, EXT),
        /* 115 */ Oz("picture_table", 6, 6, -1, 0x1c,      0,      0, 3, EXT),

        /* Opcodes introduced in Z-Machine Specification Standard 1.0 */

        /* 116 */ Oz("print_unicode", 5, 0, -1, 0x0b,      0,      0, 0, EXT),
        /* 117 */ Oz("check_unicode", 5, 0, -1, 0x0c,     St,      0, 0, EXT),

        /* Opcodes introduced in Z-Machine Specification Standard 1.1 */

        /* 118 */ Oz("set_true_colour", 5, 0, -1, 0x0d,    0,      0, 0, EXT),
        /* 119 */ Oz("buffer_screen",   6, 6, -1, 0x1d,   St,      0, 0, EXT),
    ];

    /* Subsequent forms for opcodes whose meaning changes with version */

    /// <summary>C: <c>static opcodez[7] extension_table_z</c></summary>
    internal Opcodez[] ExtensionTableZ =
    [
        /* 0 */ Oz("not",             4, 4,  3, 0x0F,     St,      0, 0, ONE),
        /* 1 */ Oz("save",            4, 4,  4, 0x05,     St,      0, 0, ZERO),
        /* 2 */ Oz("restore",         4, 4,  5, 0x06,     St,      0, 0, ZERO),
        /* 3 */ Oz("not",             5, 0, -1, 0x38,     St,      0, 0, VAR),
        /* 4 */ Oz("save",            5, 0, -1, 0x00,     St,      0, 0, EXT),
        /* 5 */ Oz("restore",         5, 0, -1, 0x01,     St,      0, 0, EXT),
        /* 6 */ Oz("pull",            6, 6, -1, 0x29,     St,      0, 0, VAR),
    ];

    /// <summary>C: <c>static opcodez invalid_opcode_z</c></summary>
    internal Opcodez InvalidOpcodeZ = Oz("invalid", 0, 0, -1, 0xff, 0, 0, 0, ZERO);

    /// <summary>C: <c>static opcodez custom_opcode_z</c></summary>
    internal Opcodez CustomOpcodeZ;

    /* Note that this table assumes that all opcodes have at most two
       branch-label or store operands, and that if they exist, they are the
       last operands. Glulx does not actually guarantee this. But it is
       true for all opcodes in the current Glulx spec, so we will assume
       it for now.

       Also note that Inform can only compile branches to constant offsets,
       even though the Glulx machine can handle stack or memory-loaded
       operands in a branch instruction.
    */

    /// <summary>C: <c>static opcodeg[150] opcodes_table_g</c></summary>
    internal Opcodeg[] OpcodesTableG =
    [
        Og("nop",        0x00,  0, 0, 0),
        Og("add",        0x10, St, 0, 3),
        Og("sub",        0x11, St, 0, 3),
        Og("mul",        0x12, St, 0, 3),
        Og("div",        0x13, St, 0, 3),
        Og("mod",        0x14, St, 0, 3),
        Og("neg",        0x15, St, 0, 2),
        Og("bitand",     0x18, St, 0, 3),
        Og("bitor",      0x19, St, 0, 3),
        Og("bitxor",     0x1A, St, 0, 3),
        Og("bitnot",     0x1B, St, 0, 2),
        Og("shiftl",     0x1C, St, 0, 3),
        Og("sshiftr",    0x1D, St, 0, 3),
        Og("ushiftr",    0x1E, St, 0, 3),
        Og("jump",       0x20, Br | Rf, 0, 1),
        Og("jz",         0x22, Br, 0, 2),
        Og("jnz",        0x23, Br, 0, 2),
        Og("jeq",        0x24, Br, 0, 3),
        Og("jne",        0x25, Br, 0, 3),
        Og("jlt",        0x26, Br, 0, 3),
        Og("jge",        0x27, Br, 0, 3),
        Og("jgt",        0x28, Br, 0, 3),
        Og("jle",        0x29, Br, 0, 3),
        Og("jltu",       0x2A, Br, 0, 3),
        Og("jgeu",       0x2B, Br, 0, 3),
        Og("jgtu",       0x2C, Br, 0, 3),
        Og("jleu",       0x2D, Br, 0, 3),
        Og("call",       0x30, St, 0, 3),
        Og("return",     0x31, Rf, 0, 1),
        Og("catch",      0x32, Br | St, 0, 2),
        Og("throw",      0x33, Rf, 0, 2),
        Og("tailcall",   0x34, Rf, 0, 2),
        Og("copy",       0x40, St, 0, 2),
        Og("copys",      0x41, St, 0, 2),
        Og("copyb",      0x42, St, 0, 2),
        Og("sexs",       0x44, St, 0, 2),
        Og("sexb",       0x45, St, 0, 2),
        Og("aload",      0x48, St, 0, 3),
        Og("aloads",     0x49, St, 0, 3),
        Og("aloadb",     0x4A, St, 0, 3),
        Og("aloadbit",   0x4B, St, 0, 3),
        Og("astore",     0x4C,  0, 0, 3),
        Og("astores",    0x4D,  0, 0, 3),
        Og("astoreb",    0x4E,  0, 0, 3),
        Og("astorebit",  0x4F,  0, 0, 3),
        Og("stkcount",   0x50, St, 0, 1),
        Og("stkpeek",    0x51, St, 0, 2),
        Og("stkswap",    0x52,  0, 0, 0),
        Og("stkroll",    0x53,  0, 0, 2),
        Og("stkcopy",    0x54,  0, 0, 1),
        Og("streamchar", 0x70,  0, 0, 1),
        Og("streamnum",  0x71,  0, 0, 1),
        Og("streamstr",  0x72,  0, 0, 1),
        Og("gestalt",    0x0100, St, 0, 3),
        Og("debugtrap",  0x0101, 0, 0, 1),
        Og("getmemsize",     0x0102, St, 0, 1),
        Og("setmemsize",     0x0103, St, 0, 2),
        Og("jumpabs",    0x0104, Rf, 0, 1),
        Og("random",     0x0110, St, 0, 2),
        Og("setrandom",  0x0111,  0, 0, 1),
        Og("quit",       0x0120, Rf, 0, 0),
        Og("verify",     0x0121, St, 0, 1),
        Og("restart",    0x0122,  0, 0, 0),
        Og("save",       0x0123, St, 0, 2),
        Og("restore",    0x0124, St, 0, 2),
        Og("saveundo",   0x0125, St, 0, 1),
        Og("restoreundo",    0x0126, St, 0, 1),
        Og("protect",    0x0127,  0, 0, 2),
        Og("glk",        0x0130, St, 0, 3),
        Og("getstringtbl",   0x0140, St, 0, 1),
        Og("setstringtbl",   0x0141, 0, 0, 1),
        Og("getiosys",   0x0148, St | St2, 0, 2),
        Og("setiosys",   0x0149, 0, 0, 2),
        Og("linearsearch",   0x0150, St, 0, 8),
        Og("binarysearch",   0x0151, St, 0, 8),
        Og("linkedsearch",   0x0152, St, 0, 7),
        Og("callf",      0x0160, St, 0, 2),
        Og("callfi",     0x0161, St, 0, 3),
        Og("callfii",    0x0162, St, 0, 4),
        Og("callfiii",   0x0163, St, 0, 5),
        Og("streamunichar", 0x73,  0, GOP_Unicode, 1),
        Og("mzero",      0x170,  0, GOP_MemHeap, 2),
        Og("mcopy",      0x171,  0, GOP_MemHeap, 3),
        Og("malloc",     0x178,  St, GOP_MemHeap, 2),
        Og("mfree",      0x179,  0, GOP_MemHeap, 1),
        Og("accelfunc",  0x180,  0, GOP_Acceleration, 2),
        Og("accelparam", 0x181,  0, GOP_Acceleration, 2),
        Og("hasundo",    0x128,  St, GOP_ExtUndo, 1),
        Og("discardundo", 0x129,   0, GOP_ExtUndo, 0),
        Og("numtof",     0x190,  St, GOP_Float, 2),
        Og("ftonumz",    0x191,  St, GOP_Float, 2),
        Og("ftonumn",    0x192,  St, GOP_Float, 2),
        Og("ceil",       0x198,  St, GOP_Float, 2),
        Og("floor",      0x199,  St, GOP_Float, 2),
        Og("fadd",       0x1A0,  St, GOP_Float, 3),
        Og("fsub",       0x1A1,  St, GOP_Float, 3),
        Og("fmul",       0x1A2,  St, GOP_Float, 3),
        Og("fdiv",       0x1A3,  St, GOP_Float, 3),
        Og("fmod",       0x1A4,  St | St2, GOP_Float, 4),
        Og("sqrt",       0x1A8,  St, GOP_Float, 2),
        Og("exp",        0x1A9,  St, GOP_Float, 2),
        Og("log",        0x1AA,  St, GOP_Float, 2),
        Og("pow",        0x1AB,  St, GOP_Float, 3),
        Og("sin",        0x1B0,  St, GOP_Float, 2),
        Og("cos",        0x1B1,  St, GOP_Float, 2),
        Og("tan",        0x1B2,  St, GOP_Float, 2),
        Og("asin",       0x1B3,  St, GOP_Float, 2),
        Og("acos",       0x1B4,  St, GOP_Float, 2),
        Og("atan",       0x1B5,  St, GOP_Float, 2),
        Og("atan2",      0x1B6,  St, GOP_Float, 3),
        Og("jfeq",       0x1C0,  Br, GOP_Float, 4),
        Og("jfne",       0x1C1,  Br, GOP_Float, 4),
        Og("jflt",       0x1C2,  Br, GOP_Float, 3),
        Og("jfle",       0x1C3,  Br, GOP_Float, 3),
        Og("jfgt",       0x1C4,  Br, GOP_Float, 3),
        Og("jfge",       0x1C5,  Br, GOP_Float, 3),
        Og("jisnan",     0x1C8,  Br, GOP_Float, 2),
        Og("jisinf",     0x1C9,  Br, GOP_Float, 2),
        Og("numtod",     0x200,  St | St2, GOP_Double, 3),
        Og("dtonumz",    0x201,  St, GOP_Double, 3),
        Og("dtonumn",    0x202,  St, GOP_Double, 3),
        Og("ftod",       0x203,  St | St2, GOP_Double, 3),
        Og("dtof",       0x204,  St, GOP_Double, 3),
        Og("dceil",      0x208,  St | St2, GOP_Double, 4),
        Og("dfloor",     0x209,  St | St2, GOP_Double, 4),
        Og("dadd",       0x210,  St | St2, GOP_Double, 6),
        Og("dsub",       0x211,  St | St2, GOP_Double, 6),
        Og("dmul",       0x212,  St | St2, GOP_Double, 6),
        Og("ddiv",       0x213,  St | St2, GOP_Double, 6),
        Og("dmodr",      0x214,  St | St2, GOP_Double, 6),
        Og("dmodq",      0x215,  St | St2, GOP_Double, 6),
        Og("dsqrt",      0x218,  St | St2, GOP_Double, 4),
        Og("dexp",       0x219,  St | St2, GOP_Double, 4),
        Og("dlog",       0x21A,  St | St2, GOP_Double, 4),
        Og("dpow",       0x21B,  St | St2, GOP_Double, 6),
        Og("dsin",       0x220,  St | St2, GOP_Double, 4),
        Og("dcos",       0x221,  St | St2, GOP_Double, 4),
        Og("dtan",       0x222,  St | St2, GOP_Double, 4),
        Og("dasin",      0x223,  St | St2, GOP_Double, 4),
        Og("dacos",      0x224,  St | St2, GOP_Double, 4),
        Og("datan",      0x225,  St | St2, GOP_Double, 4),
        Og("datan2",     0x226,  St | St2, GOP_Double, 6),
        Og("jdeq",       0x230,  Br, GOP_Double, 7),
        Og("jdne",       0x231,  Br, GOP_Double, 7),
        Og("jdlt",       0x232,  Br, GOP_Double, 5),
        Og("jdle",       0x233,  Br, GOP_Double, 5),
        Og("jdgt",       0x234,  Br, GOP_Double, 5),
        Og("jdge",       0x235,  Br, GOP_Double, 5),
        Og("jdisnan",    0x238,  Br, GOP_Double, 3),
        Og("jdisinf",    0x239,  Br, GOP_Double, 3),
    ];

    /* The opmacros table is used for fake opcodes. The opcode numbers are
       ignored; this table is only used for argument parsing. */

    /// <summary>C: <c>static opcodeg[4] opmacros_table_g</c></summary>
    internal Opcodeg[] OpmacrosTableG =
    [
        Og("pull",   pull_gm,       St, 0, 1),
        Og("push",   push_gm,        0, 0, 1),
        Og("dload",  dload_gm,  St | St2, 0, 3),
        Og("dstore", dstore_gm,      0, 0, 3),
    ];

    /// <summary>C: <c>static opcodeg custom_opcode_g</c></summary>
    internal Opcodeg CustomOpcodeG;

    /* ------------------------------------------------------------------------- */
    /*   Label management                                                        */
    /* ------------------------------------------------------------------------- */

    /* The stripping of unreachable code: as we compile a function, we update
       the execution_never_reaches_here flag to reflect whether the current line
       is reachable (see asm.c for the full explanation). */

    /// <summary>C: <c>alloc_label</c></summary>
    internal int AllocLabel()
    {
        var label = NextLabel++;

        EnsureMemoryListAvailable(LabelsMemlist, label + 1);
        Labels[label].Offset = -1;
        Labels[label].Symbol = -1;
        Labels[label].NeverReaches = 0;
        Labels[label].Prev = -1;
        Labels[label].Next = -1;

        return label;
    }

    /* Set the position of the given label. The offset will be the current
       zmachine_pc, or -1 if the label is definitely unused.

       This adds the label to a linked list (via first_label, last_label),
       which must be in increasing PC order. */

    /// <summary>C: <c>static set_label_offset</c></summary>
    internal void SetLabelOffset(int label, int offset)
    {
        if (label < 0 || label >= NextLabel)
            Fatalerror("Called set_label_offset on unallocated label");

        Labels[label].Offset = offset;
        Labels[label].Symbol = -1;
        Labels[label].NeverReaches = ExecutionNeverReachesHere;

        if (offset < 0)
        {
            /* Mark this label as invalid and don't put it in the linked list. */
            Labels[label].Prev = -1;
            Labels[label].Next = -1;
            Labels[label].NeverReaches = 1;
            return;
        }

        if (LastLabel == -1)
        {
            Labels[label].Prev = -1;
            FirstLabel = label;
        }
        else
        {
            Labels[label].Prev = LastLabel;
            Labels[LastLabel].Next = label;
        }
        LastLabel = label;
        Labels[label].Next = -1;
    }

    /* Increase the counter indicating how many times the given label is
       jumped to. Note that we may do this for labels that aren't yet
       allocated. That's why labeluse[] is a separate array, with a separate
       allocation count (labeluse_size). */

    /// <summary>C: <c>static mark_label_used</c></summary>
    internal void MarkLabelUsed(int label)
    {
        if (label < 0)
            return;

        /* Entries from 0 to labeluse_size have meaningful values.
           If we have to increase labeluse_size, initialize the new
           entries to FALSE. */
        EnsureMemoryListAvailable(LabeluseMemlist, label + 1);
        for (; LabeluseSize < label + 1; LabeluseSize++)
        {
            Labeluse[LabeluseSize] = 0;
        }
        Labeluse[label] += 1;
    }

    /* Decrement the counter. We do this in the transfer_routine phase as
       branches are optimized away. */

    /// <summary>C: <c>static mark_label_unused</c></summary>
    internal void MarkLabelUnused(int label)
    {
        if (label < 0 || label >= NextLabel)
            return;

        if (label >= LabeluseSize || Labeluse[label] == 0)
        {
            CompilerError("Tried to mark never-used label as less used");
            return;
        }

        Labeluse[label] -= 1;
    }

    /* ------------------------------------------------------------------------- */
    /*   Useful tool for building operands                                       */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>set_constant_otv</c></summary>
    internal void SetConstantOtv(ref AssemblyOperand AO, int val)
    {
        AO.Value = val;
        SetConstantOt(ref AO);
    }

    /// <summary>C: <c>set_constant_ot</c></summary>
    internal void SetConstantOt(ref AssemblyOperand AO)
    {
        if (GlulxMode == 0)
        {
            if (AO.Value >= 0 && AO.Value <= 255)
                AO.Type = SHORT_CONSTANT_OT;
            else
                AO.Type = LONG_CONSTANT_OT;
        }
        else
        {
            if (AO.Value == 0)
                AO.Type = ZEROCONSTANT_OT;
            else if (AO.Value >= -0x80 && AO.Value < 0x80)
                AO.Type = BYTECONSTANT_OT;
            else if (AO.Value >= -0x8000 && AO.Value < 0x8000)
                AO.Type = HALFCONSTANT_OT;
            else
                AO.Type = CONSTANT_OT;
        }
    }

    /// <summary>C: <c>is_constant_ot</c></summary>
    internal int IsConstantOt(int otval)
    {
        if (GlulxMode == 0)
        {
            return ((otval == LONG_CONSTANT_OT)
                    || (otval == SHORT_CONSTANT_OT)) ? 1 : 0;
        }
        else
        {
            return ((otval == CONSTANT_OT)
                    || (otval == HALFCONSTANT_OT)
                    || (otval == BYTECONSTANT_OT)
                    || (otval == ZEROCONSTANT_OT)) ? 1 : 0;
        }
    }

    /// <summary>C: <c>is_variable_ot</c></summary>
    internal int IsVariableOt(int otval)
    {
        if (GlulxMode == 0)
        {
            return (otval == VARIABLE_OT) ? 1 : 0;
        }
        else
        {
            return ((otval == LOCALVAR_OT)
                    || (otval == GLOBALVAR_OT)) ? 1 : 0;
        }
    }

    /// <summary>C: <c>operands_identical</c></summary>
    internal int OperandsIdentical(in AssemblyOperand AO1, in AssemblyOperand AO2)
    {
        /* We don't need to check the symindex; that doesn't affect value generation. */
        return (AO1.Value == AO2.Value
            && AO1.Type == AO2.Type
            && AO1.Marker == AO2.Marker) ? 1 : 0;
    }

    /* ------------------------------------------------------------------------- */
    /*   Used in printing assembly traces                                        */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>variable_name</c></summary>
    internal CStr VariableName(int i)
    {
        if (i == 0) return "sp";
        if (i < MAX_LOCAL_VARIABLES) return GetLocalVariableName(i - 1);

        if (GlulxMode == 0)
        {
            if (i == GlobalvZTempVar1) return "TEMP1";
            if (i == GlobalvZTempVar2) return "TEMP2";
            if (i == GlobalvZTempVar3) return "TEMP3";
            if (i == GlobalvZTempVar4) return "TEMP4";
            if (i == GlobalvZSelf) return "self";
            if (i == GlobalvZSender) return "sender";
            if (i == GlobalvZSwVar) return "sw__var";
            if (i >= 256 && i < 286)
            {
                if (i - 256 < NUMBER_SYSTEM_FUNCTIONS) return SystemFunctions.Keywords[i - 256];
                return "<unnamed system function>";
            }
        }
        else
        {
            switch (i - MAX_LOCAL_VARIABLES)
            {
                case 0: return "temp_global";
                case 1: return "temp__global2";
                case 2: return "temp__global3";
                case 3: return "temp__global4";
                case 4: return "self";
                case 5: return "sender";
                case 6: return "sw__var";
                case 7: return "sys__glob0";
                case 8: return "sys__glob1";
                case 9: return "sys__glob2";
                case 10: return "sys_statusline_flag";
            }
        }

        return Symbols[Variables[i].Token].Name;
    }

    /* Print symbolic information about the AO, if there is any. */

    /// <summary>C: <c>static print_operand_annotation</c></summary>
    internal void PrintOperandAnnotation(in AssemblyOperand o)
    {
        var any = false;
        if (o.Marker != 0)
        {
            Printf((!any) ? " (" : ": ");
            any = true;
            Printf("%s", DescribeMv(o.Marker));
            switch (o.Marker)
            {
                case VROUTINE_MV:
                    Printf(": %s", VeneerRoutineName(o.Value));
                    break;
                case INCON_MV:
                    Printf(": %s", NameOfSystemConstant(o.Value));
                    break;
                case DWORD_MV:
                    Printf(": '");
                    PrintDictWord(o.Value);
                    Printf("'");
                    break;
            }
        }
        if (o.Symindex >= 0 && o.Symindex < NoSymbols)
        {
            Printf((!any) ? " (" : ": ");
            any = true;
            Printf("%s", Symbols[o.Symindex].Name);
        }
        if (any) Printf(")");
    }

    /// <summary>C: <c>static print_operand_z</c></summary>
    internal void PrintOperandZ(in AssemblyOperand o, int annotate)
    {
        switch (o.Type)
        {
            case EXPRESSION_OT: Printf("expr_"); break;
            case LONG_CONSTANT_OT: Printf("long_"); break;
            case SHORT_CONSTANT_OT: Printf("short_"); break;
            case VARIABLE_OT:
                if (o.Value == 0) { Printf("sp"); return; }
                Printf("%s", VariableName(o.Value)); return;
            case OMITTED_OT: Printf("<no value>"); return;
        }
        Printf("%d", o.Value);
        if (annotate != 0)
            PrintOperandAnnotation(o);
    }

    /// <summary>C: <c>static print_operand_g</c></summary>
    internal void PrintOperandG(in AssemblyOperand o, int annotate)
    {
        switch (o.Type)
        {
            case EXPRESSION_OT: Printf("expr_"); break;
            case CONSTANT_OT: Printf("long_"); break;
            case HALFCONSTANT_OT: Printf("short_"); break;
            case BYTECONSTANT_OT: Printf("byte_"); break;
            case ZEROCONSTANT_OT: Printf("zero_"); return;
            case DEREFERENCE_OT: Printf("*"); break;
            case GLOBALVAR_OT:
                Printf("global_%d (%s)", o.Value, VariableName(o.Value));
                return;
            case LOCALVAR_OT:
                if (o.Value == 0)
                    Printf("stackptr");
                else
                    Printf("local_%d (%s)", o.Value - 1, VariableName(o.Value));
                return;
            case SYSFUN_OT:
                if (o.Value >= 0 && o.Value < NUMBER_SYSTEM_FUNCTIONS)
                    Printf("%s", SystemFunctions.Keywords[o.Value]);
                else
                    Printf("<unnamed system function>");
                return;
            case OMITTED_OT: Printf("<no value>"); return;
            default: Printf("???_"); break;
        }
        Printf("%d", o.Value);
        if (annotate != 0)
            PrintOperandAnnotation(o);
    }

    /// <summary>C: <c>print_operand</c></summary>
    internal void PrintOperand(in AssemblyOperand o, int annotate)
    {
        if (GlulxMode == 0)
            PrintOperandZ(o, annotate);
        else
            PrintOperandG(o, annotate);
    }

    /* ------------------------------------------------------------------------- */
    /*   Writing bytes to the code area                                          */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>static byteout</c></summary>
    internal void Byteout(int i, int mv)
    {
        EnsureMemoryListAvailable(ZcodeMarkersMemlist, ZcodeHaSize + 1);
        EnsureMemoryListAvailable(ZcodeHoldingAreaMemlist, ZcodeHaSize + 1);
        ZcodeMarkers[ZcodeHaSize] = (byte)mv;
        ZcodeHoldingArea[ZcodeHaSize++] = (byte)i;
        ZmachinePc++;
    }

    /* ------------------------------------------------------------------------- */
    /*   A database of the 115 canonical Infocom opcodes in Versions 3 to 6      */
    /*   And of the however-many-there-are Glulx opcodes                         */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>static internal_number_to_opcode_z</c></summary>
    internal Opcodez InternalNumberToOpcodeZ(int i)
    {
        Opcodez x;
        if (i == -1) return CustomOpcodeZ;
        x = OpcodesTableZ[i];
        if (InstructionSetNumber < x.Version1) return InvalidOpcodeZ;
        if (x.Version2 == 0) return x;
        if (InstructionSetNumber <= x.Version2) return x;
        i = x.Extension;
        if (i < 0) return InvalidOpcodeZ;
        x = ExtensionTableZ[i];
        if (InstructionSetNumber < x.Version1) return InvalidOpcodeZ;
        if (x.Version2 == 0) return x;
        if (InstructionSetNumber <= x.Version2) return x;
        return ExtensionTableZ[x.Extension];
    }

    /// <summary>C: <c>static opcode_name_z</c></summary>
    internal CStr OpcodeNameZ(int i)
    {
        if (i >= 0 && i < MAX_KEYWORD_GROUP_SIZE && !OpcodeNames.Keywords[i].IsNull)
            return OpcodeNames.Keywords[i];
        return "(unnamed)";
    }

    /// <summary>C: <c>static make_opcode_syntax_z</c></summary>
    internal void MakeOpcodeSyntaxZ(Opcodez opco)
    {
        CStr p = "", q = OpcodeSyntaxString;
        /* TODO: opcode_syntax_string[128] is unsafe */
        C.Sprintf(q, "%s", opco.Name);
        switch (opco.No)
        {
            case ONE: p = " <operand>"; break;
            case TWO: p = " <operand1> <operand2>"; break;
            case EXT:
            case VAR: p = " <0 to 4 operands>"; break;
            case VAR_LONG: p = " <0 to 8 operands>"; break;
        }
        switch (opco.OpRules)
        {
            case TEXT: C.Sprintf(q + C.Strlen(q), " <text>"); return;
            case LABEL: C.Sprintf(q + C.Strlen(q), " <label>"); return;
            case VARIAB:
            case CALL:
                if (opco.OpRules == VARIAB)
                    C.Sprintf(q + C.Strlen(q), " <variable>");
                /* Fall through */
                if (opco.OpRules == CALL) C.Sprintf(q + C.Strlen(q), " <routine>");
                switch (opco.No)
                {
                    case ONE: p = ""; break;
                    case TWO: p = " <operand>"; break;
                    case EXT:
                    case VAR: p = " <1 to 4 operands>"; break;
                    case VAR_LONG: p = " <1 to 8 operands>"; break;
                }
                break;
        }
        C.Sprintf(q + C.Strlen(q), "%s", p);
        if ((opco.Flags & St) != 0) C.Sprintf(q + C.Strlen(q), " -> <result-variable>");
        if ((opco.Flags & Br) != 0) C.Sprintf(q + C.Strlen(q), " ?[~]<label>");
    }

    /// <summary>C: <c>static internal_number_to_opcode_g</c></summary>
    internal Opcodeg InternalNumberToOpcodeG(int i)
    {
        Opcodeg x;
        if (i == -1) return CustomOpcodeG;
        x = OpcodesTableG[i];
        return x;
    }

    /// <summary>C: <c>static internal_number_to_opmacro_g</c></summary>
    internal Opcodeg InternalNumberToOpmacroG(int i)
    {
        return OpmacrosTableG[i];
    }

    /// <summary>C: <c>static make_opcode_syntax_g</c></summary>
    internal void MakeOpcodeSyntaxG(Opcodeg opco)
    {
        int ix;
        CStr cx;
        var q = OpcodeSyntaxString;
        /* TODO: opcode_syntax_string[128] is unsafe */

        C.Sprintf(q, "%s", opco.Name);
        C.Sprintf(q + C.Strlen(q), " <%d operand%s", opco.No,
            ((opco.No == 1) ? "" : "s"));
        if (opco.No != 0)
        {
            cx = q + C.Strlen(q);
            C.Strcpy(cx, ": ");
            cx += C.Strlen(cx);
            for (ix = 0; ix < opco.No; ix++)
            {
                if (ix != 0)
                {
                    cx[0] = (byte)' ';
                    cx++;
                }
                if (ix == opco.No - 1)
                {
                    if ((opco.Flags & Br) != 0)
                    {
                        C.Strcpy(cx, "Lb");
                    }
                    else if ((opco.Flags & St) != 0)
                    {
                        C.Strcpy(cx, "S");
                    }
                    else
                    {
                        C.Strcpy(cx, "L");
                    }
                }
                else if (ix == opco.No - 2 && (opco.Flags & Br) != 0 && (opco.Flags & St) != 0)
                {
                    C.Strcpy(cx, "S");
                }
                else if (ix == opco.No - 2 && (opco.Flags & St2) != 0)
                {
                    C.Strcpy(cx, "S");
                }
                else
                {
                    C.Strcpy(cx, "L");
                }
                cx += C.Strlen(cx);
                C.Sprintf(cx, "%d", ix + 1);
                cx += C.Strlen(cx);
            }
        }
        C.Sprintf(q + C.Strlen(q), ">");
    }

    /* ========================================================================= */
    /*   The assembler itself does four things:                                  */
    /*                                                                           */
    /*       assembles instructions                                              */
    /*       sets label N to the current code position                           */
    /*       assembles routine headers                                           */
    /*       assembles routine ends                                              */
    /* ------------------------------------------------------------------------- */

    /* This is for Z-code only. */

    /// <summary>C: <c>static write_operand</c></summary>
    internal void WriteOperand(AssemblyOperand op)
    {
        int j;
        j = op.Value;
        switch (op.Type)
        {
            case LONG_CONSTANT_OT:
                Byteout(j / 256, op.Marker); Byteout(j % 256, 0); return;
            case SHORT_CONSTANT_OT:
                if (op.Marker == 0)
                    Byteout(j, 0);
                else
                    Byteout(j, 0x80 + op.Marker);
                return;
            case VARIABLE_OT:
                Byteout(j, 0); return;
            case CONSTANT_OT:
            case HALFCONSTANT_OT:
            case BYTECONSTANT_OT:
            case ZEROCONSTANT_OT:
            case SYSFUN_OT:
            case DEREFERENCE_OT:
            case LOCALVAR_OT:
            case GLOBALVAR_OT:
                CompilerError("Glulx OT in Z-code assembly operand.");
                return;
        }
    }

    /// <summary>C: <c>assemblez_instruction</c></summary>
    internal void AssemblezInstruction(in AssemblyInstruction AI)
    {
        int operands_pc;
        int start_pc;
        int offset, j, topbits = 0, types_byte1, types_byte2;
        int operand_rules, min = 0, max = 0, no_operands_given, at_seq_point = 0;
        AssemblyOperand o1 = default, o2;
        Opcodez opco;

        if (ExecutionNeverReachesHere != 0)
        {
            if ((ExecutionNeverReachesHere & EXECSTATE_NOWARN) == 0)
            {
                Warning("This statement can never be reached");
                /* only show the warning once */
                ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
            }
            return;
        }

        offset = ZmachinePc;

        NoInstructions++;

        if (VeneerMode != 0) SequencePointFollows = 0;
        if (SequencePointFollows != 0)
        {
            SequencePointFollows = 0; at_seq_point = 1;
            if (DebugfileSwitch != 0)
            {
                EnsureMemoryListAvailable(SequencePointsMemlist, NextSequencePoint + 1);
                SequencePoints[NextSequencePoint].Label = NextLabel;
                SequencePoints[NextSequencePoint].Location =
                    StatementDebugLocation;
                SetLabelOffset(AllocLabel(), ZmachinePc);
            }
            NextSequencePoint++;
        }

        opco = InternalNumberToOpcodeZ(AI.InternalNumber);
        if (opco.Version1 == 0)
        {
            ErrorNamed("Opcode unavailable in this Z-machine version",
                OpcodeNameZ(AI.InternalNumber));
            return;
        }

        operand_rules = opco.OpRules;
        ExecutionNeverReachesHere = ((opco.Flags & Rf) != 0 ? EXECSTATE_UNREACHABLE : EXECSTATE_REACHABLE);

        if (opco.Flags2Set != 0) Flags2Requirements[opco.Flags2Set] = 1;

        no_operands_given = AI.OperandCount;

        if ((opco.No == TWO) && ((no_operands_given == 3) || (no_operands_given == 4)))
            opco.No = VAR;

        /* 1. Write the opcode byte(s) */

        start_pc = ZcodeHaSize;

        switch (opco.No)
        {
            case VAR_LONG: topbits = 0xc0; min = 0; max = 8; break;
            case VAR: topbits = 0xc0; min = 0; max = 4; break;
            case ZERO: topbits = 0xb0; min = 0; max = 0; break;
            case ONE: topbits = 0x80; min = 1; max = 1; break;
            case TWO: topbits = 0x00; min = 2; max = 2; break;
            case EXT:
                topbits = 0x00; min = 0; max = 4;
                Byteout(0xbe, 0); opco.No = VAR; break;
            case EXT_LONG:
                topbits = 0x00; min = 0; max = 8;
                Byteout(0xbe, 0); opco.No = VAR_LONG; break;
        }
        Byteout(opco.Code + topbits, 0);

        operands_pc = ZcodeHaSize;

        /* 2. Dispose of the special rules LABEL and TEXT */

        if (operand_rules == LABEL)
        {
            j = (AI.Operand[0]).Value;
            MarkLabelUsed(j);
            Byteout(j / 256, JUMP_MV); Byteout(j % 256, 0);
            goto Instruction_Done;
        }

        if (operand_rules == TEXT)
        {
            int i;
            j = TranslateText(-1, AI.Text, STRCTX_GAMEOPC);
            if (j < 0)
            {
                Error("text translation failed");
                j = 0;
            }
            EnsureMemoryListAvailable(ZcodeMarkersMemlist, ZcodeHaSize + j);
            EnsureMemoryListAvailable(ZcodeHoldingAreaMemlist, ZcodeHaSize + j);
            for (i = 0; i < j; i++)
            {
                ZcodeHoldingArea[ZcodeHaSize] = TranslatedText[i];
                ZcodeMarkers[ZcodeHaSize] = 0;
                ZcodeHaSize++;
            }
            ZmachinePc += j;
            goto Instruction_Done;
        }

        /* 3. Sort out the operands */

        if ((no_operands_given < min) || (no_operands_given > max))
            goto OpcodeSyntaxError;

        switch (opco.No)
        {
            case VAR:
            case VAR_LONG:
                Byteout(0, 0);
                if (opco.No == VAR_LONG) Byteout(0, 0);
                types_byte1 = 0xff; types_byte2 = 0xff;
                for (j = 0; j < no_operands_given; j++)
                {
                    int multi = 0, mask = 0;
                    switch (j)
                    {
                        case 0: case 4: multi = 0x40; mask = 0xc0; break;
                        case 1: case 5: multi = 0x10; mask = 0x30; break;
                        case 2: case 6: multi = 0x04; mask = 0x0c; break;
                        case 3: case 7: multi = 0x01; mask = 0x03; break;
                    }
                    o1 = AI.Operand[j];
                    WriteOperand(o1);
                    if (j < 4)
                        types_byte1 = (types_byte1 & (~mask)) + o1.Type * multi;
                    else
                        types_byte2 = (types_byte2 & (~mask)) + o1.Type * multi;
                }
                ZcodeHoldingArea[operands_pc] = (byte)types_byte1;
                if (opco.No == VAR_LONG) ZcodeHoldingArea[operands_pc + 1] = (byte)types_byte2;
                break;

            case ONE:
                o1 = AI.Operand[0];
                ZcodeHoldingArea[start_pc] = (byte)(ZcodeHoldingArea[start_pc] + o1.Type * 0x10);
                WriteOperand(o1);
                break;

            case TWO:
                o1 = AI.Operand[0];
                o2 = AI.Operand[1];

                /* Transfer to VAR form if either operand is a long constant */

                if ((o1.Type == LONG_CONSTANT_OT) || (o2.Type == LONG_CONSTANT_OT))
                {
                    ZcodeHoldingArea[start_pc] = (byte)(ZcodeHoldingArea[start_pc] + 0xc0);
                    Byteout(o1.Type * 0x40 + o2.Type * 0x10 + 0x0f, 0);
                }
                else
                {
                    if (o1.Type == VARIABLE_OT) ZcodeHoldingArea[start_pc] = (byte)(ZcodeHoldingArea[start_pc] + 0x40);
                    if (o2.Type == VARIABLE_OT) ZcodeHoldingArea[start_pc] = (byte)(ZcodeHoldingArea[start_pc] + 0x20);
                }
                WriteOperand(o1);
                WriteOperand(o2);
                break;
        }

        /* 4. Assemble a Store destination, if needed */

        if ((AI.StoreVariableNumber) != -1)
        {
            if (AI.StoreVariableNumber >= MAX_LOCAL_VARIABLES + MAX_ZCODE_GLOBAL_VARS)
            {
                goto OpcodeSyntaxError;
            }
            o1.Type = VARIABLE_OT;
            o1.Value = AI.StoreVariableNumber;
            Variables[o1.Value].Usage = 1;
            o1.Marker = 0;

            /*  Note that variable numbers 249 to 255 (i.e. globals 233 to 239)
                are used as scratch workspace, so need no mapping between
                modules and story files: nor do local variables 0 to 15.
                (Modules no longer exist but why drop a good comment.) */
            /*  (If COMPACT_GLOBALS is set, the scratch workspace is moved
                to beginning of the globals area.) */

            if ((o1.Value >= MAX_LOCAL_VARIABLES) && (o1.Value < ZcodeHighestAllowedGlobal))
                o1.Marker = VARIABLE_MV;
            WriteOperand(o1);
        }

        /* 5. Assemble a branch, if needed */

        if (AI.BranchLabelNumber != -1)
        {
            int addr, long_form;
            var branch_on_true = (AI.BranchFlag != 0) ? 1 : 0;
            MarkLabelUsed(AI.BranchLabelNumber);
            switch (AI.BranchLabelNumber)
            {
                case -2:
                    addr = 2; branch_on_true = 0; long_form = 0; break;
                /* branch nowhere, carry on */
                case -3: addr = 0; long_form = 0; break;  /* rfalse on condition */
                case -4: addr = 1; long_form = 0; break;  /* rtrue on condition */
                default:
                    long_form = 1; addr = AI.BranchLabelNumber;
                    break;
            }
            if (addr > 0x7fff) Fatalerror("Too many branch points in routine.");
            if (long_form == 1)
            {
                var marker = BRANCH_MV + (ZmachinePc - offset);
                if (marker >= BRANCHMAX_MV)
                    Fatalerror("Branch instruction too long.");
                Byteout(branch_on_true * 0x80 + addr / 256, marker);
                Byteout(addr % 256, 0);
            }
            else
            {
                Byteout(branch_on_true * 0x80 + 0x40 + (addr & 0x3f), 0);
            }
        }

    Instruction_Done:

        if (AsmTraceLevel > 0)
        {
            int i;
            Printf("%5d  +%05lx %3s %-12s ", ErrorReport.LineNumber,
                ((long)offset),
                (at_seq_point != 0) ? "<*>" : "   ", opco.Name);

            if ((AI.InternalNumber == print_zc)
                || (AI.InternalNumber == print_ret_zc))
            {
                Printf("\"");
                for (i = 0; (AI.Text)[i] != 0 && i < MAX_TRACE_STRING_LEN; i++)
                {
                    if ((AI.Text)[i] == 1)
                    {
                        /* This text has been overwritten with an abbreviation
                           marker. Print "<ABBR>" for the first null character
                           only.
                           (Unimportant bug: two adjacent abbreviations only
                           print one "<ABBR>" flag.) */
                        if (!(i > 0 && (AI.Text)[i - 1] == 1))
                            Printf("<ABBR>");
                        continue;
                    }
                    Printf("%c", (AI.Text)[i]);
                }
                if (i == MAX_TRACE_STRING_LEN) Printf("...");
                Printf("\"");
            }

            for (i = 0; i < AI.OperandCount; i++)
            {
                if ((i == 0) && (opco.OpRules == VARIAB))
                {
                    if ((AI.Operand[0]).Type == VARIABLE_OT)
                    {
                        Printf("["); PrintOperandZ(AI.Operand[i], 1);
                    }
                    else
                        Printf("%s", VariableName((AI.Operand[0]).Value));
                }
                else
                    if ((i == 0) && (opco.OpRules == LABEL))
                    {
                        Printf("L%d", AI.Operand[0].Value);
                    }
                    else PrintOperandZ(AI.Operand[i], 1);
                Printf(" ");
            }
            if (AI.StoreVariableNumber != -1)
            {
                AssemblyOperand AO = default;
                Printf("-> ");
                AO.Type = VARIABLE_OT; AO.Value = AI.StoreVariableNumber;
                PrintOperandZ(AO, 1); Printf(" ");
            }

            switch (AI.BranchLabelNumber)
            {
                case -4:
                    Printf("rtrue if %s", (AI.BranchFlag != 0) ? "TRUE" : "FALSE");
                    break;
                case -3:
                    Printf("rfalse if %s", (AI.BranchFlag != 0) ? "TRUE" : "FALSE");
                    break;
                case -2: Printf("(no branch)"); break;
                case -1: break;
                default:
                    Printf("to L%d if %s", AI.BranchLabelNumber,
                       (AI.BranchFlag != 0) ? "TRUE" : "FALSE"); break;
            }

            if (AsmTraceLevel >= 2)
            {
                for (j = 0; start_pc < ZcodeHaSize;
                     j++, start_pc++)
                {
                    if (j % 16 == 0) Printf("\n                               ");
                    if ((ZcodeMarkers[start_pc] & 0x7f) != 0)
                        Printf("{%s}", DescribeMvShort(ZcodeMarkers[start_pc] & 0x7f));
                    Printf("%02x ", ZcodeHoldingArea[start_pc]);
                }
            }
            Printf("\n");
        }

        return;

    OpcodeSyntaxError:

        MakeOpcodeSyntaxZ(opco);
        ErrorNamed("Assembly mistake: syntax is", OpcodeSyntaxString);
    }

    /// <summary>C: <c>static assembleg_macro</c></summary>
    internal void AssemblegMacro(in AssemblyInstruction AI)
    {
        int ix, no_operands_given;
        Opcodeg opco;
        AssemblyOperand AMO_0, AMO_1, AMO_2;

        /* validate macro syntax first */

        opco = InternalNumberToOpmacroG(AI.InternalNumber);
        no_operands_given = AI.OperandCount;

        if (no_operands_given != opco.No)
            goto OpcodeSyntaxError;

        for (ix = 0; ix < no_operands_given; ix++)
        {
            var type = AI.Operand[ix].Type;
            if ((opco.Flags & St) != 0
                && (((opco.Flags & Br) == 0 && (ix == no_operands_given - 1))
                || ((opco.Flags & Br) != 0 && (ix == no_operands_given - 2))))
            {
                if (IsConstantOt(type) != 0)
                {
                    Error("*** assembly macro tried to store to a constant ***");
                    goto OpcodeSyntaxError;
                }
            }
            if ((opco.Flags & St2) != 0
                && (ix == no_operands_given - 2))
            {
                if (IsConstantOt(type) != 0)
                {
                    Error("*** assembly macro tried to store to a constant ***");
                    goto OpcodeSyntaxError;
                }
            }
        }

        /* Expand the macro.
           The assembleg_() functions overwrite AI, so we need to copy out
           its operands before we call them. */

        switch (opco.Code)
        {
            case pull_gm:   /* @pull STORE */
                AMO_0 = AI.Operand[0];
                AssemblegStore(AMO_0, StackPointer);
                break;

            case push_gm:   /* @push LOAD */
                AMO_0 = AI.Operand[0];
                AssemblegStore(StackPointer, AMO_0);
                break;

            case dload_gm:   /* @dload LOAD STORELO STOREHI */
                AMO_0 = AI.Operand[0];
                AMO_1 = AI.Operand[1];
                AMO_2 = AI.Operand[2];
                if ((AMO_0.Type == LOCALVAR_OT) && (AMO_0.Value == 0))
                {
                    /* addr is on the stack */
                    AssemblegStore(TempVar3, StackPointer);
                    Assembleg3(aload_gc, TempVar3, OneOperand, AMO_1);
                    Assembleg3(aload_gc, TempVar3, ZeroOperand, AMO_2);
                }
                else
                {
                    Assembleg3(aload_gc, AMO_0, OneOperand, AMO_1);
                    Assembleg3(aload_gc, AMO_0, ZeroOperand, AMO_2);
                }
                break;

            case dstore_gm:   /* @dload LOAD LOADHI LOADLO */
                AMO_0 = AI.Operand[0];
                AMO_1 = AI.Operand[1];
                AMO_2 = AI.Operand[2];
                if ((AMO_0.Type == LOCALVAR_OT) && (AMO_0.Value == 0))
                {
                    /* addr is on the stack */
                    AssemblegStore(TempVar3, StackPointer);
                    Assembleg3(astore_gc, TempVar3, ZeroOperand, AMO_1);
                    Assembleg3(astore_gc, TempVar3, OneOperand, AMO_2);
                }
                else
                {
                    Assembleg3(astore_gc, AMO_0, ZeroOperand, AMO_1);
                    Assembleg3(astore_gc, AMO_0, OneOperand, AMO_2);
                }
                break;

            default:
                CompilerError("Invalid Glulx assembly macro");
                break;
        }

        return;

    OpcodeSyntaxError:

        MakeOpcodeSyntaxG(opco);
        ErrorNamed("Assembly mistake: syntax is", OpcodeSyntaxString);
    }

    /// <summary>C: <c>assembleg_instruction</c></summary>
    internal void AssemblegInstruction(in AssemblyInstruction AI)
    {
        int opmodes_pc;
        int start_pc;
        int offset, j;
        int no_operands_given, at_seq_point = 0;
        int ix, k;
        Opcodeg opco;

        if (ExecutionNeverReachesHere != 0)
        {
            if ((ExecutionNeverReachesHere & EXECSTATE_NOWARN) == 0)
            {
                Warning("This statement can never be reached");
                /* only show the warning once */
                ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
            }
            return;
        }

        offset = ZmachinePc;

        NoInstructions++;

        if (VeneerMode != 0) SequencePointFollows = 0;
        if (SequencePointFollows != 0)
        {
            SequencePointFollows = 0; at_seq_point = 1;
            if (DebugfileSwitch != 0)
            {
                EnsureMemoryListAvailable(SequencePointsMemlist, NextSequencePoint + 1);
                SequencePoints[NextSequencePoint].Label = NextLabel;
                SequencePoints[NextSequencePoint].Location =
                    StatementDebugLocation;
                SetLabelOffset(AllocLabel(), ZmachinePc);
            }
            NextSequencePoint++;
        }

        opco = InternalNumberToOpcodeG(AI.InternalNumber);

        ExecutionNeverReachesHere = ((opco.Flags & Rf) != 0 ? EXECSTATE_UNREACHABLE : EXECSTATE_REACHABLE);

        if ((opco.OpRules & GOP_Unicode) != 0)
        {
            UsesUnicodeFeatures = 1;
        }
        if ((opco.OpRules & GOP_MemHeap) != 0)
        {
            UsesMemheapFeatures = 1;
        }
        if ((opco.OpRules & GOP_Acceleration) != 0)
        {
            UsesAccelerationFeatures = 1;
        }
        if ((opco.OpRules & GOP_Float) != 0)
        {
            UsesFloatFeatures = 1;
        }
        if ((opco.OpRules & GOP_ExtUndo) != 0)
        {
            UsesExtundoFeatures = 1;
        }
        if ((opco.OpRules & GOP_Double) != 0)
        {
            UsesDoubleFeatures = 1;
        }

        no_operands_given = AI.OperandCount;

        /* 1. Write the opcode byte(s) */

        start_pc = ZcodeHaSize;

        if (opco.Code < 0x80)
        {
            Byteout(opco.Code, 0);
        }
        else if (opco.Code < 0x4000)
        {
            Byteout(((opco.Code >> 8) & 0xFF) | 0x80, 0);
            Byteout((opco.Code & 0xFF), 0);
        }
        else
        {
            Byteout(((opco.Code >> 24) & 0xFF) | 0xC0, 0);
            Byteout(((opco.Code >> 16) & 0xFF), 0);
            Byteout(((opco.Code >> 8) & 0xFF), 0);
            Byteout(((opco.Code) & 0xFF), 0);
        }

        /* ... and the operand addressing modes. There's one byte for
           every two operands (rounded up). We write zeroes for now;
           when the operands are written, we'll go back and fix them. */

        opmodes_pc = ZcodeHaSize;

        for (ix = 0; ix < opco.No; ix += 2)
        {
            Byteout(0, 0);
        }

        /* 2. Dispose of the special rules */
        /* There aren't any in Glulx. */

        /* 3. Sort out the operands */

        if (no_operands_given != opco.No)
        {
            goto OpcodeSyntaxError;
        }

        for (ix = 0; ix < no_operands_given; ix++)
        {
            var marker = AI.Operand[ix].Marker;
            var type = AI.Operand[ix].Type;
            k = AI.Operand[ix].Value;

            if ((opco.Flags & Br) != 0 && (ix == no_operands_given - 1))
            {
                if (!(marker >= BRANCH_MV && marker < BRANCHMAX_MV))
                {
                    CompilerError("Assembling branch without BRANCH_MV marker");
                    goto OpcodeSyntaxError;
                }
                MarkLabelUsed(k);
                if (k == -2)
                {
                    k = 2; /* branch no-op */
                    type = BYTECONSTANT_OT;
                    marker = 0;
                }
                else if (k == -3)
                {
                    k = 0; /* branch return 0 */
                    type = ZEROCONSTANT_OT;
                    marker = 0;
                }
                else if (k == -4)
                {
                    k = 1; /* branch return 1 */
                    type = BYTECONSTANT_OT;
                    marker = 0;
                }
                else
                {
                    /* branch to label k */
                    j = (ZcodeHaSize - opmodes_pc);
                    j = 2 * j - ix;
                    marker = BRANCH_MV + j;
                    if (!(marker >= BRANCH_MV && marker < BRANCHMAX_MV))
                    {
                        Error("*** branch marker too far from opmode byte ***");
                        goto OpcodeSyntaxError;
                    }
                }
            }
            if ((opco.Flags & St) != 0
                && (((opco.Flags & Br) == 0 && (ix == no_operands_given - 1))
                    || ((opco.Flags & Br) != 0 && (ix == no_operands_given - 2))))
            {
                if (type == BYTECONSTANT_OT || type == HALFCONSTANT_OT
                    || type == CONSTANT_OT)
                {
                    Error("*** instruction tried to store to a constant ***");
                    goto OpcodeSyntaxError;
                }
            }
            if ((opco.Flags & St2) != 0
                && (ix == no_operands_given - 2))
            {
                if (type == BYTECONSTANT_OT || type == HALFCONSTANT_OT
                    || type == CONSTANT_OT)
                {
                    Error("*** instruction tried to store to a constant ***");
                    goto OpcodeSyntaxError;
                }
            }

            if (marker != 0 && (type == HALFCONSTANT_OT
                           || type == BYTECONSTANT_OT
                           || type == ZEROCONSTANT_OT))
            {
                CompilerError("Assembling marker in less than 32-bit constant.");
                /* Actually we should store marker|0x80 for a byte constant,
                   but let's hold off on that. */
            }

            switch (type)
            {
                case LONG_CONSTANT_OT:
                case SHORT_CONSTANT_OT:
                case VARIABLE_OT:
                    j = 0;
                    CompilerError("Z-code OT in Glulx assembly operand.");
                    break;
                case CONSTANT_OT:
                    j = 3;
                    Byteout((k >> 24) & 0xFF, marker);
                    Byteout((k >> 16) & 0xFF, 0);
                    Byteout((k >> 8) & 0xFF, 0);
                    Byteout((k & 0xFF), 0);
                    break;
                case HALFCONSTANT_OT:
                    j = 2;
                    Byteout((k >> 8) & 0xFF, marker);
                    Byteout((k & 0xFF), 0);
                    break;
                case BYTECONSTANT_OT:
                    j = 1;
                    Byteout((k & 0xFF), marker);
                    break;
                case ZEROCONSTANT_OT:
                    j = 0;
                    break;
                case DEREFERENCE_OT:
                    j = 7;
                    Byteout((k >> 24) & 0xFF, marker);
                    Byteout((k >> 16) & 0xFF, 0);
                    Byteout((k >> 8) & 0xFF, 0);
                    Byteout((k & 0xFF), 0);
                    break;
                case GLOBALVAR_OT:
                    /* Global variable -- a constant address. */
                    k -= MAX_LOCAL_VARIABLES;
                    /* (Upstream has a disabled branch here which would write the
                       value as a marker and patch it later.) It's more efficient
                       to write it as a RAM operand, which can be 1, 2, or 4 bytes.
                       Remember that global variables are the very first thing
                       in RAM. */
                    k = k * 4; /* each variable is four bytes */
                    if (k <= 255)
                    {
                        j = 13;
                        Byteout(((k) & 0xFF), 0);
                    }
                    else if (k <= 65535)
                    {
                        j = 14;
                        Byteout(((k) >> 8) & 0xFF, 0);
                        Byteout(((k) & 0xFF), 0);
                    }
                    else
                    {
                        j = 15;
                        Byteout(((k) >> 24) & 0xFF, 0);
                        Byteout(((k) >> 16) & 0xFF, 0);
                        Byteout(((k) >> 8) & 0xFF, 0);
                        Byteout(((k) & 0xFF), 0);
                    }
                    break;
                case LOCALVAR_OT:
                    if (k == 0)
                    {
                        /* Stack-pointer magic variable */
                        j = 8;
                    }
                    else
                    {
                        /* Local variable -- a byte or short offset from the
                           frame pointer. It's an unsigned offset, so we can
                           fit up to long 63 (offset 4*63) in a byte. */
                        if ((k - 1) < 64)
                        {
                            j = 9;
                            Byteout((k - 1) * 4, 0);
                        }
                        else
                        {
                            j = 10;
                            Byteout((((k - 1) * 4) >> 8) & 0xFF, 0);
                            Byteout(((k - 1) * 4) & 0xFF, 0);
                        }
                    }
                    break;
                default:
                    j = 0;
                    break;
            }

            if ((ix & 1) != 0)
                j = (j << 4);
            ZcodeHoldingArea[opmodes_pc + ix / 2] = (byte)(ZcodeHoldingArea[opmodes_pc + ix / 2] | j);
        }

        /* Print assembly trace. */
        if (AsmTraceLevel > 0)
        {
            int i;
            Printf("%5d  +%05lx %3s %-12s ", ErrorReport.LineNumber,
                   ((long)offset),
                   (at_seq_point != 0) ? "<*>" : "   ", opco.Name);
            for (i = 0; i < AI.OperandCount; i++)
            {
                if ((opco.Flags & Br) != 0 && (i == opco.No - 1))
                {
                    if (AI.Operand[i].Value == -4)
                        Printf("to rtrue");
                    else if (AI.Operand[i].Value == -3)
                        Printf("to rfalse");
                    else
                        Printf("to L%d", AI.Operand[i].Value);
                }
                else
                {
                    PrintOperandG(AI.Operand[i], 1);
                }
                Printf(" ");
            }

            if (AsmTraceLevel >= 2)
            {
                for (j = 0;
                     start_pc < ZcodeHaSize;
                     j++, start_pc++)
                {
                    if (j % 16 == 0) Printf("\n                               ");
                    if (ZcodeMarkers[start_pc] != 0)
                        Printf("{%s}", DescribeMvShort(ZcodeMarkers[start_pc]));
                    Printf("%02x", ZcodeHoldingArea[start_pc]);
                    Printf(" ");
                }
            }
            Printf("\n");
        }

        return;

    OpcodeSyntaxError:

        MakeOpcodeSyntaxG(opco);
        ErrorNamed("Assembly mistake: syntax is", OpcodeSyntaxString);
    }

    /* Set up this label at zmachine_pc.
       This resets the execution_never_reaches_here flag, since every label
       is assumed to be reachable.
       However, if STRIP_UNREACHABLE_LABELS and EXECSTATE_ENTIRE are both set,
       that's not true. The entire statement is being skipped, so we can safely
       skip all unused labels within it. */

    /// <summary>C: <c>assemble_label_no</c></summary>
    internal void AssembleLabelNo(int n)
    {
        var inuse = (n >= 0 && n < LabeluseSize && Labeluse[n] != 0);

        if ((!inuse) && (ExecutionNeverReachesHere & EXECSTATE_ENTIRE) != 0 && STRIP_UNREACHABLE_LABELS != 0)
        {
            /* We're not going to compile this label at all. Set a negative
               offset, which will trip an error if this label is jumped to. */
            SetLabelOffset(n, -1);
            return;
        }

        if (AsmTraceLevel > 0)
            Printf("%5d  +%05lx    .L%d\n", ErrorReport.LineNumber,
                ((long)ZmachinePc), n);
        SetLabelOffset(n, ZmachinePc);
        ExecutionNeverReachesHere = EXECSTATE_REACHABLE;
    }

    /* This is the same as assemble_label_no, except we only set up the label
       if there has been a forward branch to it.
       Returns whether the label is created.
       Only use this for labels which never have backwards branches! */

    /// <summary>C: <c>assemble_forward_label_no</c></summary>
    internal int AssembleForwardLabelNo(int n)
    {
        if (n >= 0 && n < LabeluseSize && Labeluse[n] != 0)
        {
            AssembleLabelNo(n);
            return 1;
        }
        else
        {
            /* There were no forward branches to this label and we promise
               there will be no backwards branches to it. Set a negative
               offset, which will trip an error if we break our promise. */
            SetLabelOffset(n, -1);
            return 0;
        }
    }

    /// <summary>C: <c>define_symbol_label</c></summary>
    internal void DefineSymbolLabel(int symbol)
    {
        /* The symbol type should be LABEL_T. */
        var label = Symbols[symbol].Value;
        if (label < 0 || label >= NextLabel)
            Fatalerror("Called define_symbol_label on unallocated label");
        Labels[label].Symbol = symbol;
    }

    /// <summary>The text of <c>current_routine_name</c>.</summary>
    private CStr CurrentRoutineNameText => new((byte[]?)CurrentRoutineName.Data);

    /* The local variables must already be set up; no_locals indicates
       how many exist. */

    /// <summary>C: <c>assemble_routine_header</c></summary>
    internal int AssembleRoutineHeader(int routine_asterisked, CStr name, int embedded_flag, int the_symbol)
    {
        int i, rv;
        var stackargs = false;
        int name_length;

        ExecutionNeverReachesHere = EXECSTATE_REACHABLE;

        EnsureMemoryListAvailable(VariablesMemlist, MAX_LOCAL_VARIABLES);
        for (i = 0; i < MAX_LOCAL_VARIABLES; i++) Variables[i].Usage = 0;

        if (NoLocals >= 1
            && Strcmpcis(GetLocalVariableName(0), "_vararg_count") == 0)
        {
            stackargs = true;
        }

        if (VeneerMode != 0) RoutineStartsLine = BlankBriefLocation;
        else RoutineStartsLine = GetBriefLocation(ref ErrorReport);

        if (AsmTraceLevel > 0)
        {
            Printf("\n%5d  +%05lx  [ %s ", ErrorReport.LineNumber,
                ((long)ZmachinePc), name);
            for (i = 1; i <= NoLocals; i++) Printf("%s ", VariableName(i));
            Printf("\n\n");
        }

        RoutineStartPc = ZmachinePc;

        if (TrackUnusedRoutines != 0)
        {
            /* The name of an embedded function is in a temporary buffer,
               so we shouldn't keep a reference to it. (It is sad that we
               have to know this here.) */
            var funcname = name;
            if (embedded_flag != 0)
                funcname = "<embedded>";

            DfNoteFunctionStart(funcname, (uint)ZmachinePc, embedded_flag,
                                RoutineStartsLine);
        }

        RoutineSymbol = the_symbol;
        name_length = C.Strlen(name) + 1;
        EnsureMemoryListAvailable(CurrentRoutineName, name_length);
        C.Strncpy(CurrentRoutineNameText, name, name_length);

        /*  Update the routine counter                                           */

        NoRoutines++;

        /*  Actually assemble the routine header into the code area; note        */
        /*  Inform doesn't support the setting of local variables to default     */
        /*  values other than 0 in V3 and V4.  (In V5+ the Z-Machine doesn't     */
        /*  provide the possibility in any case.)                                */

        if (GlulxMode == 0)
        {
            if (stackargs)
                Warning("Z-code does not support stack-argument function definitions.");

            Byteout(NoLocals, 0);

            /*  Not the packed address, but the scaled offset from code area start:  */

            rv = ZmachinePc / ScaleFactor;

            if (InstructionSetNumber < 5)
                for (i = 0; i < NoLocals; i++) { Byteout(0, 0); Byteout(0, 0); }

            NextLabel = 0; NextSequencePoint = 0;
            FirstLabel = -1; LastLabel = -1;
            LabeluseSize = 0;

            /*  Compile code to print out text like "a=3, b=4, c=5" when the     */
            /*  function is called, if it's required.                            */

            if ((routine_asterisked != 0) || (DefineINFIXSwitch != 0))
            {
                var fnt = CStr.Alloc(256);
                AssemblyOperand PV = default, RFA = default, CON = default, STP = default, SLF = default;
                int ln, ln2;
                /* TODO: fnt[256] is unsafe */

                ln = AllocLabel();
                ln2 = AllocLabel();

                if (DefineINFIXSwitch != 0)
                {
                    if (embedded_flag != 0)
                    {
                        INITAOTV(ref SLF, VARIABLE_OT, GlobalvZSelf);
                        INITAOTV(ref CON, SHORT_CONSTANT_OT, 0);
                        Assemblez2Branch(test_attr_zc, SLF, CON, ln2, 0);
                    }
                    else
                    {
                        i = NoNamedRoutines++;
                        EnsureMemoryListAvailable(NamedRoutineSymbolsMemlist, NoNamedRoutines);
                        NamedRoutineSymbols[i] = the_symbol;
                        INITAOTV(ref CON, LONG_CONSTANT_OT, i / 8);
                        INITAOTV(ref RFA, LONG_CONSTANT_OT, routine_flags_array_SC);
                        RFA.Marker = INCON_MV;
                        INITAOTV(ref STP, VARIABLE_OT, 0);
                        Assemblez2To(loadb_zc, RFA, CON, STP);
                        INITAOTV(ref CON, SHORT_CONSTANT_OT, (1 << (i % 8)));
                        Assemblez2To(and_zc, STP, CON, STP);
                        Assemblez1Branch(jz_zc, STP, ln2, 1);
                    }
                }
                C.Sprintf(fnt, "[ %s(", name);
                AI.Text = fnt; Assemblez0(print_zc);
                for (i = 1; (i <= 7) && (i <= NoLocals); i++)
                {
                    if (VersionNumber >= 5)
                    {
                        INITAOTV(ref PV, SHORT_CONSTANT_OT, i);
                        Assemblez1Branch(check_arg_count_zc, PV, ln, 0);
                    }
                    C.Sprintf(fnt, "%s%s = ", (i == 1) ? "" : ", ", VariableName(i));
                    AI.Text = fnt; Assemblez0(print_zc);
                    INITAOTV(ref PV, VARIABLE_OT, i);
                    Assemblez1(print_num_zc, PV);
                }
                AssembleLabelNo(ln);
                C.Sprintf(fnt, ") ]^"); AI.Text = fnt;
                Assemblez0(print_zc);
                AI.Text = CStr.Null;
                AssembleLabelNo(ln2);
            }
        }
        else
        {
            rv = ZmachinePc;

            if (stackargs)
                Byteout(0xC0, 0); /* Glulx type byte for function */
            else
                Byteout(0xC1, 0); /* Glulx type byte for function */

            /* Now the locals format list. This is simple; we only use
               four-byte locals. That's a single pair, unless we have more
               than 255 locals, or none at all. */
            i = NoLocals;
            while (i != 0)
            {
                var j = i;
                if (j > 255)
                    j = 255;
                Byteout(4, 0);
                Byteout(j, 0);
                i -= j;
            }
            /* Terminate the list with a (0, 0) pair. */
            Byteout(0, 0);
            Byteout(0, 0);

            if (stackargs)
            {
                /* The top stack value is the number of function arguments. Let's
                   move that into the first local, which is _vararg_count. */
                /* @copy sp _vararg_count; */
                Byteout(0x40, 0); Byteout(0x98, 0); Byteout(0x00, 0);
            }

            NextLabel = 0; NextSequencePoint = 0;
            FirstLabel = -1; LastLabel = -1;
            LabeluseSize = 0;

            if ((routine_asterisked != 0) || (DefineINFIXSwitch != 0))
            {
                int ix;
                var fnt = CStr.Alloc(256);
                AssemblyOperand AO = default, AO2 = default;
                if (DefineINFIXSwitch != 0)
                {
                    /* This isn't supported */
                    if (embedded_flag != 0)
                    {
                    }
                    else
                    {
                        i = NoNamedRoutines++;
                        EnsureMemoryListAvailable(NamedRoutineSymbolsMemlist, NoNamedRoutines);
                        NamedRoutineSymbols[i] = the_symbol;
                    }
                }
                INITAO(ref AO);
                INITAO(ref AO2);
                C.Sprintf(fnt, "[ %s(", name);
                AO.Marker = STRING_MV;
                AO.Type = CONSTANT_OT;
                AO.Value = CompileString(fnt, STRCTX_INFIX);
                Assembleg1(streamstr_gc, AO);

                if (!stackargs)
                {
                    for (ix = 1; ix <= NoLocals; ix++)
                    {
                        C.Sprintf(fnt, "%s%s = ", (ix == 1) ? "" : ", ", VariableName(ix));
                        AO.Marker = STRING_MV;
                        AO.Type = CONSTANT_OT;
                        AO.Value = CompileString(fnt, STRCTX_INFIX);
                        Assembleg1(streamstr_gc, AO);
                        AO.Marker = 0;
                        AO.Type = LOCALVAR_OT;
                        AO.Value = ix;
                        Assembleg1(streamnum_gc, AO);
                    }
                }
                else
                {
                    int lntop, lnbottom;
                    C.Sprintf(fnt, "%s = ", VariableName(1));
                    AO.Marker = STRING_MV;
                    AO.Type = CONSTANT_OT;
                    AO.Value = CompileString(fnt, STRCTX_INFIX);
                    Assembleg1(streamstr_gc, AO);
                    AO.Marker = 0;
                    AO.Type = LOCALVAR_OT;
                    AO.Value = 1;
                    Assembleg1(streamnum_gc, AO);
                    AO2.Type = BYTECONSTANT_OT;
                    AO2.Marker = 0;
                    AO2.Value = ':';
                    Assembleg1(streamchar_gc, AO2);
                    AO2.Type = BYTECONSTANT_OT;
                    AO2.Marker = 0;
                    AO2.Value = ' ';
                    /* for (temp_var4=0 : temp_var4<_vararg_count : temp_var4++) {
                       @streamchar ' ';
                       @stkpeek temp_var4 sp;
                       @stream_num sp;
                       }
                    */
                    AssemblegStore(TempVar4, ZeroOperand);
                    lntop = AllocLabel();
                    lnbottom = AllocLabel();
                    AssembleLabelNo(lntop);
                    Assembleg2Branch(jge_gc, TempVar4, AO, lnbottom); /* AO is _vararg_count */
                    Assembleg1(streamchar_gc, AO2); /* AO2 is space */
                    Assembleg2(stkpeek_gc, TempVar4, StackPointer);
                    Assembleg1(streamnum_gc, StackPointer);
                    Assembleg3(add_gc, TempVar4, OneOperand, TempVar4);
                    Assembleg0Branch(jump_gc, lntop);
                    AssembleLabelNo(lnbottom);
                }

                AO.Marker = STRING_MV;
                AO.Type = CONSTANT_OT;
                AO.Value = CompileString(") ]^", STRCTX_INFIX);
                Assembleg1(streamstr_gc, AO);
            }
        }

        return rv;
    }

    /// <summary>C: <c>assemble_routine_end</c></summary>
    internal void AssembleRoutineEnd(int embedded_flag, DebugLocations locations)
    {
        int i;

        /* No marker is made in the Z-machine's code area to indicate the        */
        /* end of a routine.  Instead, we simply assemble a return opcode if     */
        /* need be (it won't be if the last instruction was, say, a "quit").     */
        /* The return value is true (1) for normal routines, false (0) for       */
        /* embedded routines (e.g. the library uses this for "before"            */
        /* properties).                                                          */

        if (ExecutionNeverReachesHere == 0)
        {
            if (GlulxMode == 0)
            {
                if (embedded_flag != 0) Assemblez0(rfalse_zc);
                else Assemblez0(rtrue_zc);
            }
            else
            {
                AssemblyOperand AO;
                if (embedded_flag != 0)
                    AO = ZeroOperand;
                else
                    AO = OneOperand;
                Assembleg1(return_gc, AO);
            }
        }

        /* Dump the contents of the current routine into longer-term Z-code
           storage                                                               */

        if (GlulxMode == 0)
            TransferRoutineZ();
        else
            TransferRoutineG();

        if (TrackUnusedRoutines != 0)
            DfNoteFunctionEnd((uint)ZmachinePc);

        /* Tell the debugging file about the routine just ended.                 */

        if (DebugfileSwitch != 0)
        {
            var routine_name = CurrentRoutineNameText;
            DebugFilePrintf("<routine>");
            if (embedded_flag != 0)
            {
                DebugFilePrintf
                    ("<identifier artificial=\"true\">%s</identifier>",
                     routine_name);
            }
            else if ((Symbols[RoutineSymbol].Flags & REPLACE_SFLAG) != 0)
            {
                /* The symbol type will be set to ROUTINE_T once the replaced
                   version has been given; if it is already set, we must be dealing
                   with a replacement, and we can use the routine name as-is.
                   Otherwise we look for a rename.  And if that doesn't work, we
                   fall back to an artificial identifier. */
                if (Symbols[RoutineSymbol].Type == ROUTINE_T)
                {
                    /* Optional because there may be further replacements. */
                    WriteDebugOptionalIdentifier(RoutineSymbol);
                }
                else if (FindSymbolReplacement(ref RoutineSymbol) != 0)
                {
                    DebugFilePrintf
                        ("<identifier>%s</identifier>", Symbols[RoutineSymbol].Name);
                }
                else
                {
                    DebugFilePrintf
                        ("<identifier artificial=\"true\">%s (replaced)"
                             + "</identifier>",
                         routine_name);
                }
            }
            else
            {
                DebugFilePrintf("<identifier>%s</identifier>", routine_name);
            }
            DebugFilePrintf("<value>");
            if (GlulxMode != 0)
            {
                WriteDebugCodeBackpatch(RoutineStartPc);
            }
            else
            {
                WriteDebugPackedCodeBackpatch(RoutineStartPc);
            }
            DebugFilePrintf("</value>");
            DebugFilePrintf("<address>");
            WriteDebugCodeBackpatch(RoutineStartPc);
            DebugFilePrintf("</address>");
            DebugFilePrintf
                ("<byte-count>%d</byte-count>", ZmachinePc - RoutineStartPc);
            WriteDebugLocations(locations);
            for (i = 1; i <= NoLocals; ++i)
            {
                DebugFilePrintf("<local-variable>");
                DebugFilePrintf("<identifier>%s</identifier>", VariableName(i));
                if (GlulxMode != 0)
                {
                    DebugFilePrintf
                        ("<frame-offset>%d</frame-offset>", 4 * (i - 1));
                }
                else
                {
                    DebugFilePrintf("<index>%d</index>", i);
                }
                DebugFilePrintf("</local-variable>");
            }
            for (i = 0; i < NextSequencePoint; ++i)
            {
                DebugFilePrintf("<sequence-point>");
                DebugFilePrintf("<address>");
                WriteDebugCodeBackpatch
                    (Labels[SequencePoints[i].Label].Offset);
                DebugFilePrintf("</address>");
                WriteDebugLocation(SequencePoints[i].Location);
                DebugFilePrintf("</sequence-point>");
            }
            DebugFilePrintf("</routine>");
        }

        /* Issue warnings about any local variables not used in the routine. */

        for (i = 1; i <= NoLocals; i++)
            if (Variables[i].Usage == 0)
                DbnuWarning("Local variable", VariableName(i),
                    RoutineStartsLine);

        for (i = 0; i < NextLabel; i++)
        {
            var j = Labels[i].Symbol;
            if (j != -1)
            {
                if ((Symbols[j].Flags & CHANGE_SFLAG) != 0)
                    ErrorNamedAt("Routine contains no such label as",
                        Symbols[j].Name, Symbols[j].Line);
                else
                    if ((Symbols[j].Flags & USED_SFLAG) == 0)
                        DbnuWarning("Label", Symbols[j].Name, Symbols[j].Line);
                Symbols[j].Type = CONSTANT_T;
                Symbols[j].Flags = UNKNOWN_SFLAG;
            }
        }
        NoSequencePoints += NextSequencePoint;
        NextLabel = 0; NextSequencePoint = 0;
        LabeluseSize = 0;
        ExecutionNeverReachesHere = EXECSTATE_REACHABLE;
    }

    /* ------------------------------------------------------------------------- */
    /*   Called when the holding area contains an entire routine of code:        */
    /*   backpatches the labels, issues module markers, then dumps the routine   */
    /*   into longer-term storage.                                               */
    /*                                                                           */
    /*   Note that in the code received, all branches have long form, and their  */
    /*   contents are not an offset but the label numbers they branch to.        */
    /*   Similarly, LABEL operands (those of "jump" instructions) are label      */
    /*   numbers.  So this routine must change the label numbers to offsets,     */
    /*   slimming the code down as it does so to take advantage of short-form    */
    /*   branch operands where possible.                                         */
    /*                                                                           */
    /*   zcode_ha_size is the number of bytes added since the last transfer      */
    /*   call. So we transfer starting at (zmachine_pc - zcode_ha_size). But we  */
    /*   might transfer fewer bytes than that.                                   */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>static transfer_routine_z</c></summary>
    internal void TransferRoutineZ()
    {
        int i, j, pc, new_pc, label, long_form, addr,
              branch_on_true, rstart_pc;
        int adjusted_pc, opcode_at_label;

        adjusted_pc = ZmachinePc - ZcodeHaSize; rstart_pc = adjusted_pc;

        if (AsmTraceLevel >= 3)
        {
            Printf("Backpatching routine at %05lx: initial size %d, %d labels\n",
                 (long)adjusted_pc, ZcodeHaSize, NextLabel);
        }

        /*  (1) Scan through for branches and make short/long decisions in each
                case.  Mark omitted bytes (2nd bytes in branches converted to
                short form) with DELETED_MV.
                We also look for jumps that can be entirely eliminated (because
                they are jumping to the very next instruction). The opcode and
                its operand gets DELETED_MV.
                We also look for jumps that can be eliminated because they
                are jumping to a (one-byte) return opcode. The jump opcode is
                replaced by a copy of the destination opcode; the original
                operand gets DELETED_MV.
                Also branches to an rtrue/rfalse opcode, which can be converted
                to the rtrue/rfalse form of the branch. */

        for (i = 0, pc = adjusted_pc; i < ZcodeHaSize; i++, pc++)
        {
            if (ZcodeMarkers[i] >= BRANCH_MV && ZcodeMarkers[i] < BRANCHMAX_MV)
            {
                int label_offset;
                int branch_opcode = ZcodeHoldingArea[i - (ZcodeMarkers[i] - BRANCH_MV)];
                if (AsmTraceLevel >= 4)
                    Printf("Branch detected at offset %04x (branch opcode %x)\n",
                        pc, branch_opcode);
                j = (256 * ZcodeHoldingArea[i] + ZcodeHoldingArea[i + 1]) & 0x7fff;
                label_offset = Labels[j].Offset - adjusted_pc;
                if (label_offset < 0 || label_offset >= ZcodeHaSize)
                {
                    /* Probably the label was never defined. We'll report
                       that error later. */
                    continue;
                }
                opcode_at_label = ZcodeHoldingArea[label_offset];
                if (AsmTraceLevel >= 4)
                    Printf("...To label %d (opcode %x), which is %d from here\n",
                        j, opcode_at_label, Labels[j].Offset - pc);

                /* Now we have to partially decode branch_opcode. */
                if (VersionNumber >= 5 && branch_opcode == 0xBE)
                    branch_opcode = 0x400; /* EXT, but we're not going to optimize any EXT branches */
                else if (branch_opcode < 0x80)
                    branch_opcode = 0x200 + (branch_opcode & 0x1F); /* TWO-OP */
                else if (branch_opcode < 0xB0)
                    branch_opcode = 0x100 + (branch_opcode & 0x0F); /* ONE-OP */
                else if (branch_opcode < 0xC0)
                    branch_opcode = (branch_opcode & 0x0F); /* ZERO-OP */
                else
                    branch_opcode = 0x200 + (branch_opcode & 0x3F); /* VAR-OP */

                /* (rtrue/rfalse have no operands so they always appear as
                   B0/B1.) */
                if ((opcode_at_label == 0xB0   /* rtrue */
                      || opcode_at_label == 0xB1)  /* rfalse */
                    && (branch_opcode == 0x100   /* jz */
                        || branch_opcode == 0x201   /* je */
                        || branch_opcode == 0x202   /* jl */
                        || branch_opcode == 0x203   /* jg */
                        || branch_opcode == 0x206   /* jin */
                        || branch_opcode == 0x207   /* test */
                        || branch_opcode == 0x20A   /* test_attr */
                        || branch_opcode == 0x101   /* get_sibling */
                        || branch_opcode == 0x102)) /* get_child */
                {
                    if (AsmTraceLevel >= 4) Printf("...Using %s form\n", ((opcode_at_label == 0xB0) ? "rtrue" : "rfalse"));
                    MarkLabelUnused(j);
                    ZcodeMarkers[i + 1] = (byte)((opcode_at_label == 0xB0) ? DELETEDT_MV : DELETEDF_MV);
                }
                else if ((Labels[j].Offset >= pc + 2) && (Labels[j].Offset < pc + 64))
                {
                    if (AsmTraceLevel >= 4) Printf("...Using short form\n");
                    ZcodeMarkers[i + 1] = DELETED_MV;
                }
            }
            else if (ZcodeMarkers[i] == JUMP_MV)
            {
                int label_offset;
                if (AsmTraceLevel >= 4)
                    Printf("Jump detected at offset %04x\n", pc);
                j = (256 * ZcodeHoldingArea[i] + ZcodeHoldingArea[i + 1]) & 0x7fff;
                label_offset = Labels[j].Offset - adjusted_pc;
                if (label_offset < 0 || label_offset >= ZcodeHaSize)
                {
                    /* Probably the label was never defined. We'll report
                       that error later. */
                    continue;
                }
                opcode_at_label = ZcodeHoldingArea[label_offset];
                if (AsmTraceLevel >= 4)
                    Printf("...To label %d (opcode %x), which is %d from here\n",
                        j, opcode_at_label, Labels[j].Offset - pc);
                if (Labels[j].Offset - pc == 2 && i >= 1
                    && ZcodeHoldingArea[i - 1] == 0x8C)
                {  /* jump */
                    if (AsmTraceLevel >= 4) Printf("...Deleting jump\n");
                    /* Do *not* mark the label unused, because we're going
                       to fall through to it.
                       (Pedantically we'd want to mark the label unused and then
                       clear the never_reaches flag. Doing nothing is easier,
                       same result.) */
                    ZcodeMarkers[i - 1] = DELETED_MV;
                    ZcodeMarkers[i] = DELETED_MV;
                    ZcodeMarkers[i + 1] = DELETED_MV;
                }
                else if (opcode_at_label == 0xB0     /* rtrue */
                    || opcode_at_label == 0xB1     /* rfalse */
                    || opcode_at_label == 0xB8)
                {  /* ret_popped */
                    if (AsmTraceLevel >= 4) Printf("...Replacing jump with return opcode\n");
                    MarkLabelUnused(j);
                    ZcodeHoldingArea[i - 1] = (byte)opcode_at_label;
                    ZcodeMarkers[i] = DELETED_MV;
                    ZcodeMarkers[i + 1] = DELETED_MV;
                }
            }
        }

        /*  (1a) Check for any return opcodes which are no longer branched to
                 at all (as a result of step 1), and which also cannot be
                 reached from the previous opcode. These can be deleted.

                 The tricky bit is that several labels can point to the same
                 return opcode. We must check that they're *all* unused.
                 (However, we only need check the never_reaches flag for the
                 first one. Later labels at the same address get marked
                 reachable, but that just means "from the previous label", not
                 from a previous real opcode.)
        */

        if (LastLabel >= 0)
        {
            label = FirstLabel;
            while (label >= 0)
            {
                var origlabel = label;
                var offset = Labels[label].Offset;
                var never_reaches = Labels[label].NeverReaches;
                var totaluse = 0;
                var count = 0;
                /* Advance to the next label at a different address. */
                while (label >= 0 && Labels[label].Offset == offset)
                {
                    if (label < LabeluseSize)
                        totaluse += Labeluse[label];
                    count++;
                    label = Labels[label].Next;
                }
                if (totaluse == 0 && never_reaches != 0)
                {
                    var label_offset = offset - adjusted_pc;
                    if (label_offset < 0 || label_offset >= ZcodeHaSize)
                    {
                        continue;
                    }
                    opcode_at_label = ZcodeHoldingArea[label_offset];
                    if (opcode_at_label == 0xB0     /* rtrue */
                        || opcode_at_label == 0xB1     /* rfalse */
                        || opcode_at_label == 0xB8)
                    {  /* ret_popped */
                        if (AsmTraceLevel >= 4) Printf("Removing unreachable return opcode at %04x (label %d%s)\n", offset, origlabel, (count > 1 ? " etc" : ""));
                        ZcodeMarkers[label_offset] = DELETED_MV;
                    }
                }
            }
        }

        /*  (2) Calculate the new positions of the labels.  Note that since the
                long/short decision was taken on the basis of the old labels,
                and since the new labels are slightly closer together because
                of branch bytes deleted, there may be a few further branch
                optimisations which are possible but which have been missed
                (if two labels move inside the "short" range as a result of
                a previous optimisation).  However, this is acceptably uncommon. */

        if (LastLabel >= 0)
        {
            if (AsmTraceLevel >= 4)
            {
                Printf("Opening label: %d\n", FirstLabel);
                for (i = 0; i < NextLabel; i++)
                {
                    if (Labels[i].Offset < 0)
                    {
                        Printf("Label %d omitted (used=%d%s)\n",
                            i,
                            (i < LabeluseSize ? Labeluse[i] : 0),
                            (Labels[i].NeverReaches != 0 ? ", jo" : ""));
                        continue;
                    }
                    Printf("Label %d offset %04x (used=%d%s) (next->%d, prev->%d)\n",
                        i,
                        Labels[i].Offset,
                        (i < LabeluseSize ? Labeluse[i] : 0),
                        (Labels[i].NeverReaches != 0 ? ", jo" : ""),
                        Labels[i].Next, Labels[i].Prev);
                }
            }

            /* label will advance through the linked list as pc increases. */
            for (i = 0, pc = adjusted_pc, new_pc = adjusted_pc, label = FirstLabel;
                i < ZcodeHaSize; i++, pc++)
            {
                while ((label != -1) && (Labels[label].Offset == pc))
                {
                    if (AsmTraceLevel >= 4)
                        Printf("Position of L%d corrected from %04x to %04x\n",
                            label, Labels[label].Offset, new_pc);
                    Labels[label].Offset = new_pc;
                    label = Labels[label].Next;
                }
                if (ZcodeMarkers[i] != DELETED_MV && ZcodeMarkers[i] != DELETEDT_MV && ZcodeMarkers[i] != DELETEDF_MV) new_pc++;
            }
        }

        /*  (3) As we are transferring, replace the label numbers in branch
                operands with offsets to those labels.  Also issue markers, now
                that we know where they occur in the final Z-code area.          */

        EnsureMemoryListAvailable(ZcodeAreaMemlist, adjusted_pc + ZcodeHaSize);

        for (i = 0, new_pc = adjusted_pc; i < ZcodeHaSize; i++)
        {
            int marker = ZcodeMarkers[i];
            if (marker >= BRANCH_MV && marker < BRANCHMAX_MV)
                marker = BRANCH_MV;
            switch (marker)
            {
                case BRANCH_MV:
                    long_form = 1;
                    if (ZcodeMarkers[i + 1] == DELETEDT_MV)
                    {
                        long_form = 0;
                        addr = 1; /* rtrue */
                        branch_on_true = ((ZcodeHoldingArea[i]) & 0x80);
                    }
                    else if (ZcodeMarkers[i + 1] == DELETEDF_MV)
                    {
                        long_form = 0;
                        addr = 0; /* rfalse */
                        branch_on_true = ((ZcodeHoldingArea[i]) & 0x80);
                    }
                    else
                    {
                        int offset_of_next;
                        if (ZcodeMarkers[i + 1] == DELETED_MV) long_form = 0;

                        j = (256 * ZcodeHoldingArea[i] + ZcodeHoldingArea[i + 1]) & 0x7fff;
                        branch_on_true = ((ZcodeHoldingArea[i]) & 0x80);
                        offset_of_next = new_pc + long_form + 1;

                        if (Labels[j].Offset < 0)
                        {
                            CStr lname = "(anon)";
                            if (Labels[j].Symbol >= 0 && Labels[j].Symbol < NoSymbols)
                                lname = Symbols[Labels[j].Symbol].Name;
                            ErrorNamed("Attempt to jump to an unreachable label", lname);
                            addr = 0;
                        }
                        else
                        {
                            addr = Labels[j].Offset - offset_of_next + 2;
                        }
                    }

                    if (addr < -0x2000 || addr > 0x1fff)
                        ErrorFmt("Branch out of range: routine \"%s\" is too large", CurrentRoutineNameText);
                    if (addr < 0) addr += 0x10000;

                    addr = addr & 0x3fff;
                    if (long_form == 1)
                    {
                        ZcodeHoldingArea[i] = (byte)(branch_on_true + addr / 256);
                        ZcodeHoldingArea[i + 1] = (byte)(addr % 256);
                    }
                    else
                    {
                        if (addr >= 64)
                        {
                            CompilerError("Label out of range for branch");
                            Printf("Addr is %04x\n", addr);
                        }
                        ZcodeHoldingArea[i] = (byte)(branch_on_true + 0x40 + (addr & 0x3f));
                    }
                    ZcodeArea[adjusted_pc++] = ZcodeHoldingArea[i]; new_pc++;
                    break;

                case JUMP_MV:
                    j = 256 * ZcodeHoldingArea[i] + ZcodeHoldingArea[i + 1];
                    if (Labels[j].Offset < 0)
                    {
                        CStr lname = "(anon)";
                        if (Labels[j].Symbol >= 0 && Labels[j].Symbol < NoSymbols)
                            lname = Symbols[Labels[j].Symbol].Name;
                        ErrorNamed("Attempt to jump to an unreachable label", lname);
                        addr = 0;
                    }
                    else
                    {
                        addr = Labels[j].Offset - new_pc;
                    }
                    if (addr < -0x8000 || addr > 0x7fff)
                        ErrorFmt("Jump out of range: routine \"%s\" is too large", CurrentRoutineNameText);
                    if (addr < 0) addr += 0x10000;
                    ZcodeHoldingArea[i] = (byte)(addr / 256);
                    ZcodeHoldingArea[i + 1] = (byte)(addr % 256);
                    ZcodeArea[adjusted_pc++] = ZcodeHoldingArea[i]; new_pc++;
                    break;

                case DELETED_MV:
                case DELETEDT_MV:
                case DELETEDF_MV:
                    break;

                default:
                    switch (ZcodeMarkers[i] & 0x7f)
                    {
                        case NULL_MV: break;
                        case ERROR_MV: break;
                        case VARIABLE_MV:
                        case OBJECT_MV:
                        case IDENT_MV:
                            break;
                        case ACTION_MV:
                            if (GRAMMAR_META_FLAG == 0) break;
                            /* Actions are backpatchable if GRAMMAR_META_FLAG; fall
                               through and create entry */
                            goto default;
                        default:
                            if ((ZcodeMarkers[i] & 0x7f) > LARGEST_BPATCH_MV)
                            {
                                CompilerError("Illegal code backpatch value");
                                Printf("Illegal value of %02x at PC = %04x\n",
                                    ZcodeMarkers[i] & 0x7f, new_pc);
                                break;
                            }

                            if (BpatchTraceSetting >= 2)
                                Printf("BP added: MV %d PC %04x\n", ZcodeMarkers[i], new_pc);

                            EnsureMemoryListAvailable(ZcodeBackpatchTableMemlist, ZcodeBackpatchSize + 3);
                            ZcodeBackpatchTable[ZcodeBackpatchSize++] = (byte)(ZcodeMarkers[i] + 32 * (new_pc / 65536));
                            ZcodeBackpatchTable[ZcodeBackpatchSize++] = (byte)((new_pc / 256) % 256);
                            ZcodeBackpatchTable[ZcodeBackpatchSize++] = (byte)(new_pc % 256);
                            break;
                    }
                    ZcodeArea[adjusted_pc++] = ZcodeHoldingArea[i]; new_pc++;
                    break;
            }
        }

        /* Consistency check */
        if (new_pc - rstart_pc > ZcodeHaSize || adjusted_pc != new_pc)
        {
            Fatalerror("Optimisation increased routine length or failed to match; should not happen");
        }

        if (AsmTraceLevel >= 3)
        {
            Printf("After branch optimisation, routine length is %d bytes\n",
                 new_pc - rstart_pc);
        }

        /*  Insert null bytes if necessary to ensure the next routine address is */
        /*  expressible as a packed address                                      */

        EnsureMemoryListAvailable(ZcodeAreaMemlist, adjusted_pc + 2 * ScaleFactor);

        if (OddevenPackingSwitch != 0)
            while ((adjusted_pc % (ScaleFactor * 2)) != 0) ZcodeArea[adjusted_pc++] = 0;
        else
            while ((adjusted_pc % ScaleFactor) != 0) ZcodeArea[adjusted_pc++] = 0;

        ZmachinePc = adjusted_pc;
        ZcodeHaSize = 0;
    }

    /// <summary>C: <c>static transfer_routine_g</c></summary>
    internal void TransferRoutineG()
    {
        int i, j, pc, new_pc, label, form_len, offset_of_next, addr,
              rstart_pc;
        int adjusted_pc;

        adjusted_pc = ZmachinePc - ZcodeHaSize; rstart_pc = adjusted_pc;

        if (AsmTraceLevel >= 3)
        {
            Printf("Backpatching routine at %05lx: initial size %d, %d labels\n",
                 (long)adjusted_pc, ZcodeHaSize, NextLabel);
        }

        /*  (1) Scan through for branches and make short/long decisions in each
                case.  Mark omitted bytes (bytes 2-4 in branches converted to
                short form) with DELETED_MV.
                We also look for branches that can be entirely eliminated (because
                they are jumping to the very next instruction). The opcode and
                its operand gets DELETED_MV.
                (This doesn't bother with the "replace jump with return"
                optimization that Z-code does. It's harder and Glulx isn't
                generally in need of tight optimization.) */

        for (i = 0, pc = adjusted_pc; i < ZcodeHaSize; i++, pc++)
        {
            if (ZcodeMarkers[i] >= BRANCH_MV && ZcodeMarkers[i] < BRANCHMAX_MV)
            {
                var opmodeoffset = (ZcodeMarkers[i] - BRANCH_MV);
                int opmodebyte;
                if (AsmTraceLevel >= 4)
                    Printf("Branch detected at offset %04x\n", pc);
                j = ((ZcodeHoldingArea[i] << 24)
                     | (ZcodeHoldingArea[i + 1] << 16)
                     | (ZcodeHoldingArea[i + 2] << 8)
                     | (ZcodeHoldingArea[i + 3]));
                offset_of_next = pc + 4;
                addr = (Labels[j].Offset - offset_of_next) + 2;
                opmodebyte = i - ((opmodeoffset + 1) / 2);
                if (AsmTraceLevel >= 4)
                    Printf("...To label %d, which is (%d-2) = %d from here\n",
                           j, addr, Labels[j].Offset - offset_of_next);
                if (addr == 2 && i >= 2 && opmodeoffset == 2 && ZcodeHoldingArea[opmodebyte - 1] == OpcodesTableG[jump_gc].Code)
                {
                    if (AsmTraceLevel >= 4) Printf("...Deleting branch\n");
                    /* Do *not* mark the label unused, because we're going
                       to fall through to it. */
                    ZcodeMarkers[i - 2] = DELETED_MV;
                    ZcodeMarkers[i - 1] = DELETED_MV;
                    ZcodeMarkers[i] = DELETED_MV;
                    ZcodeMarkers[i + 1] = DELETED_MV;
                    ZcodeMarkers[i + 2] = DELETED_MV;
                    ZcodeMarkers[i + 3] = DELETED_MV;
                }
                else if (addr >= -0x80 && addr < 0x80)
                {
                    if (AsmTraceLevel >= 4) Printf("...Byte form\n");
                    ZcodeMarkers[i + 1] = DELETED_MV;
                    ZcodeMarkers[i + 2] = DELETED_MV;
                    ZcodeMarkers[i + 3] = DELETED_MV;
                    if ((opmodeoffset & 1) == 0)
                        ZcodeHoldingArea[opmodebyte] =
                            (byte)((ZcodeHoldingArea[opmodebyte] & 0xF0) | 0x01);
                    else
                        ZcodeHoldingArea[opmodebyte] =
                            (byte)((ZcodeHoldingArea[opmodebyte] & 0x0F) | 0x10);
                }
                else if (addr >= -0x8000 && addr < 0x8000)
                {
                    if (AsmTraceLevel >= 4) Printf("...Short form\n");
                    ZcodeMarkers[i + 2] = DELETED_MV;
                    ZcodeMarkers[i + 3] = DELETED_MV;
                    if ((opmodeoffset & 1) == 0)
                        ZcodeHoldingArea[opmodebyte] =
                            (byte)((ZcodeHoldingArea[opmodebyte] & 0xF0) | 0x02);
                    else
                        ZcodeHoldingArea[opmodebyte] =
                            (byte)((ZcodeHoldingArea[opmodebyte] & 0x0F) | 0x20);
                }
            }
        }

        /*  (2) Calculate the new positions of the labels.  (As in transfer_routine_z.) */
        if (LastLabel >= 0)
        {
            if (AsmTraceLevel >= 4)
            {
                Printf("Opening label: %d\n", FirstLabel);
                for (i = 0; i < NextLabel; i++)
                {
                    if (Labels[i].Offset < 0)
                    {
                        Printf("Label %d omitted (used=%d%s)\n",
                            i,
                            (i < LabeluseSize ? Labeluse[i] : 0),
                            (Labels[i].NeverReaches != 0 ? ", jo" : ""));
                        continue;
                    }
                    Printf("Label %d offset %04x (used=%d%s) (next->%d, prev->%d)\n",
                        i,
                        Labels[i].Offset,
                        (i < LabeluseSize ? Labeluse[i] : 0),
                        (Labels[i].NeverReaches != 0 ? ", jo" : ""),
                        Labels[i].Next, Labels[i].Prev);
                }
            }

            /* label will advance through the linked list as pc increases. */
            for (i = 0, pc = adjusted_pc, new_pc = adjusted_pc, label = FirstLabel;
                 i < ZcodeHaSize;
                 i++, pc++)
            {
                while ((label != -1) && (Labels[label].Offset == pc))
                {
                    if (AsmTraceLevel >= 4)
                        Printf("Position of L%d corrected from %04x to %04x\n",
                               label, Labels[label].Offset, new_pc);
                    Labels[label].Offset = new_pc;
                    label = Labels[label].Next;
                }
                if (ZcodeMarkers[i] != DELETED_MV) new_pc++;
            }
        }

        /*  (3) As we are transferring, replace the label numbers in branch
                operands with offsets to those labels.  Also issue markers, now
                that we know where they occur in the final Z-code area.          */

        EnsureMemoryListAvailable(ZcodeAreaMemlist, adjusted_pc + ZcodeHaSize);

        for (i = 0, new_pc = adjusted_pc; i < ZcodeHaSize; i++)
        {
            if (ZcodeMarkers[i] >= BRANCH_MV && ZcodeMarkers[i] < BRANCHMAX_MV)
            {
                form_len = 4;
                if (ZcodeMarkers[i + 1] == DELETED_MV)
                {
                    form_len = 1;
                }
                else
                {
                    if (ZcodeMarkers[i + 2] == DELETED_MV)
                        form_len = 2;
                }
                j = ((ZcodeHoldingArea[i] << 24)
                     | (ZcodeHoldingArea[i + 1] << 16)
                     | (ZcodeHoldingArea[i + 2] << 8)
                     | (ZcodeHoldingArea[i + 3]));

                /* At the moment, we can safely assume that the branch operand
                   is the end of the opcode, so the next opcode starts right
                   after it. */
                offset_of_next = new_pc + form_len;

                if (Labels[j].Offset < 0)
                {
                    CStr lname = "(anon)";
                    if (Labels[j].Symbol >= 0 && Labels[j].Symbol < NoSymbols)
                        lname = Symbols[Labels[j].Symbol].Name;
                    ErrorNamed("Attempt to jump to an unreachable label", lname);
                    addr = 0;
                }
                else
                {
                    addr = (Labels[j].Offset - offset_of_next) + 2;
                }
                if (AsmTraceLevel >= 4)
                {
                    Printf("Branch at offset %04x: %04x (%s)\n",
                        new_pc, addr, ((form_len == 1) ? "byte" :
                                       ((form_len == 2) ? "short" : "long")));
                }
                if (form_len == 1)
                {
                    if (addr < -0x80 || addr >= 0x80)
                    {
                        Error("*** Label out of range for byte branch ***");
                    }
                    ZcodeHoldingArea[i] = (byte)((addr) & 0xFF);
                }
                else if (form_len == 2)
                {
                    if (addr < -0x8000 || addr >= 0x8000)
                    {
                        Error("*** Label out of range for short branch ***");
                    }
                    ZcodeHoldingArea[i] = (byte)((addr >> 8) & 0xFF);
                    ZcodeHoldingArea[i + 1] = (byte)((addr) & 0xFF);
                }
                else
                {
                    ZcodeHoldingArea[i] = (byte)((addr >> 24) & 0xFF);
                    ZcodeHoldingArea[i + 1] = (byte)((addr >> 16) & 0xFF);
                    ZcodeHoldingArea[i + 2] = (byte)((addr >> 8) & 0xFF);
                    ZcodeHoldingArea[i + 3] = (byte)((addr) & 0xFF);
                }
                ZcodeArea[adjusted_pc++] = ZcodeHoldingArea[i]; new_pc++;
            }
            else if (ZcodeMarkers[i] == JUMP_MV)
            {
                Error("*** No JUMP markers in Glulx ***");
            }
            else if (ZcodeMarkers[i] == DELETED_MV)
            {
                /* skip it */
            }
            else
            {
                switch (ZcodeMarkers[i] & 0x7f)
                {
                    case NULL_MV:
                        break;
                    case ERROR_MV:
                        break;
                    case IDENT_MV:
                        break;
                    case ACTION_MV:
                        if (GRAMMAR_META_FLAG == 0) break;
                        /* Actions are backpatchable if GRAMMAR_META_FLAG; fall
                           through and create entry */
                        goto default;
                    case OBJECT_MV:
                    case VARIABLE_MV:
                    default:
                        if ((ZcodeMarkers[i] & 0x7f) > LARGEST_BPATCH_MV)
                        {
                            Error("*** Illegal code backpatch value ***");
                            Printf("Illegal value of %02x at PC = %04x\n",
                                   ZcodeMarkers[i] & 0x7f, new_pc);
                            break;
                        }
                        /* The backpatch table format for Glulx:
                           First, the marker byte (0..LARGEST_BPATCH_MV).
                           Then a byte indicating the data size to be patched (1, 2, 4).
                           Then the four-byte address (new_pc).
                        */
                        if (BpatchTraceSetting >= 2)
                            Printf("BP added: MV %d size %d PC %04x\n", ZcodeMarkers[i], 4, new_pc);
                        EnsureMemoryListAvailable(ZcodeBackpatchTableMemlist, ZcodeBackpatchSize + 6);
                        ZcodeBackpatchTable[ZcodeBackpatchSize++] = ZcodeMarkers[i];
                        ZcodeBackpatchTable[ZcodeBackpatchSize++] = 4;
                        ZcodeBackpatchTable[ZcodeBackpatchSize++] = (byte)((new_pc >> 24) & 0xFF);
                        ZcodeBackpatchTable[ZcodeBackpatchSize++] = (byte)((new_pc >> 16) & 0xFF);
                        ZcodeBackpatchTable[ZcodeBackpatchSize++] = (byte)((new_pc >> 8) & 0xFF);
                        ZcodeBackpatchTable[ZcodeBackpatchSize++] = (byte)(new_pc & 0xFF);
                        break;
                }
                ZcodeArea[adjusted_pc++] = ZcodeHoldingArea[i]; new_pc++;
            }
        }

        /* Consistency check */
        if (new_pc - rstart_pc > ZcodeHaSize || adjusted_pc != new_pc)
        {
            Fatalerror("Optimisation increased routine length or failed to match; should not happen");
        }

        if (AsmTraceLevel >= 3)
        {
            Printf("After branch optimisation, routine length is %d bytes\n",
                 new_pc - rstart_pc);
        }

        ZmachinePc = adjusted_pc;
        ZcodeHaSize = 0;
    }

    /* ========================================================================= */
    /*   Front ends for the instruction assembler: convenient shorthand forms    */
    /*   used in various code generation routines all over Inform.               */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>assemble_jump</c></summary>
    internal void AssembleJump(int n)
    {
        if (GlulxMode == 0)
            AssemblezJump(n);
        else
            AssemblegJump(n);
    }

    /// <summary>C: <c>assemblez_0</c></summary>
    internal void Assemblez0(int internal_number)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 0;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_0_to</c></summary>
    internal void Assemblez0To(int internal_number, AssemblyOperand o)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 0;
        AI.StoreVariableNumber = o.Value;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_0_branch</c></summary>
    internal void Assemblez0Branch(int internal_number, int label, int flag)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 0;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = label;
        AI.BranchFlag = flag;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_1</c></summary>
    internal void Assemblez1(int internal_number, AssemblyOperand o1)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 1;
        AI.Operand[0] = o1;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_1_to</c></summary>
    internal void Assemblez1To(int internal_number, AssemblyOperand o1, AssemblyOperand st)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 1;
        AI.Operand[0] = o1;
        AI.StoreVariableNumber = st.Value;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_1_branch</c></summary>
    internal void Assemblez1Branch(int internal_number, AssemblyOperand o1, int label, int flag)
    {
        /* Some clever optimizations first. A constant is always or never equal
           to zero. */
        if (o1.Marker == 0 && IsConstantOt(o1.Type) != 0)
        {
            if (internal_number == jz_zc)
            {
                if ((flag != 0 && o1.Value == 0) || (flag == 0 && o1.Value != 0))
                {
                    AssemblezJump(label);
                    return;
                }
                else
                {
                    /* assemble nothing at all! */
                    return;
                }
            }
        }
        AI.InternalNumber = internal_number;
        AI.OperandCount = 1;
        AI.Operand[0] = o1;
        AI.BranchLabelNumber = label;
        AI.StoreVariableNumber = -1;
        AI.BranchFlag = flag;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_2</c></summary>
    internal void Assemblez2(int internal_number, AssemblyOperand o1, AssemblyOperand o2)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 2;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_3</c></summary>
    internal void Assemblez3(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 3;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_3_to</c></summary>
    internal void Assemblez3To(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand st)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 3;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.StoreVariableNumber = st.Value;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_3_branch</c></summary>
    internal void Assemblez3Branch(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, int label, int flag)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 3;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = label;
        AI.BranchFlag = flag;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_4</c></summary>
    internal void Assemblez4(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 4;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.Operand[3] = o4;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_5</c></summary>
    internal void Assemblez5(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand o5)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 5;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.Operand[3] = o4;
        AI.Operand[4] = o5;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_6</c></summary>
    internal void Assemblez6(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand o5, AssemblyOperand o6)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 6;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.Operand[3] = o4;
        AI.Operand[4] = o5;
        AI.Operand[5] = o6;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_4_branch</c></summary>
    internal void Assemblez4Branch(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, int label, int flag)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 4;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.Operand[3] = o4;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = label;
        AI.BranchFlag = flag;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_4_to</c></summary>
    internal void Assemblez4To(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand st)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 4;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.Operand[3] = o4;
        AI.StoreVariableNumber = st.Value;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_5_to</c></summary>
    internal void Assemblez5To(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand o5, AssemblyOperand st)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 5;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.Operand[3] = o4;
        AI.Operand[4] = o5;
        AI.StoreVariableNumber = st.Value;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_2_to</c></summary>
    internal void Assemblez2To(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand st)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 2;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.StoreVariableNumber = st.Value;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_2_branch</c></summary>
    internal void Assemblez2Branch(int internal_number, AssemblyOperand o1, AssemblyOperand o2, int label, int flag)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 2;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.BranchLabelNumber = label;
        AI.StoreVariableNumber = -1;
        AI.BranchFlag = flag;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_objcode</c></summary>
    internal void AssemblezObjcode(int internal_number, AssemblyOperand o1, AssemblyOperand st, int label, int flag)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 1;
        AI.Operand[0] = o1;
        AI.BranchLabelNumber = label;
        AI.StoreVariableNumber = st.Value;
        AI.BranchFlag = flag;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_inc</c></summary>
    internal void AssemblezInc(AssemblyOperand o1)
    {
        var m = 0;
        if ((o1.Value >= MAX_LOCAL_VARIABLES)
            && (o1.Value < ZcodeHighestAllowedGlobal))
            m = VARIABLE_MV;
        AI.InternalNumber = inc_zc;
        AI.OperandCount = 1;
        AI.Operand[0].Value = o1.Value;
        AI.Operand[0].Type = SHORT_CONSTANT_OT;
        AI.Operand[0].Marker = m;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_dec</c></summary>
    internal void AssemblezDec(AssemblyOperand o1)
    {
        var m = 0;
        if ((o1.Value >= MAX_LOCAL_VARIABLES)
            && (o1.Value < ZcodeHighestAllowedGlobal))
            m = VARIABLE_MV;
        AI.InternalNumber = dec_zc;
        AI.OperandCount = 1;
        AI.Operand[0].Value = o1.Value;
        AI.Operand[0].Type = SHORT_CONSTANT_OT;
        AI.Operand[0].Marker = m;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_store</c></summary>
    internal void AssemblezStore(AssemblyOperand o1, AssemblyOperand o2)
    {
        var m = 0;
        if ((o1.Value >= MAX_LOCAL_VARIABLES)
            && (o1.Value < ZcodeHighestAllowedGlobal))
            m = VARIABLE_MV;

        if ((o2.Type == VARIABLE_OT) && (o2.Value == 0))
        {
            /*  Assemble "pull VAR" rather than "store VAR sp",
                saving 1 byte  */

            AI.InternalNumber = pull_zc;
            if (InstructionSetNumber == 6)
            {
                AI.OperandCount = 0;
                AI.StoreVariableNumber = o1.Value;
            }
            else
            {
                AI.OperandCount = 1;
                AI.Operand[0].Value = o1.Value;
                AI.Operand[0].Type = SHORT_CONSTANT_OT;
                AI.Operand[0].Marker = m;
                AI.StoreVariableNumber = -1;
            }
            AI.BranchLabelNumber = -1;
            AssemblezInstruction(AI);
            return;
        }

        if ((o1.Type == VARIABLE_OT) && (o1.Value == 0))
        {
            /*  Assemble "push VAR" rather than "store sp VAR",
                saving 1 byte  */

            AI.InternalNumber = push_zc;
            AI.OperandCount = 1;
            AI.Operand[0] = o2;
            AI.StoreVariableNumber = -1;
            AI.BranchLabelNumber = -1;
            AssemblezInstruction(AI);
            return;
        }
        AI.InternalNumber = store_zc;
        AI.OperandCount = 2;
        AI.Operand[0].Value = o1.Value;
        AI.Operand[0].Type = SHORT_CONSTANT_OT;
        AI.Operand[0].Marker = m;
        AI.Operand[1] = o2;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AssemblezInstruction(AI);
    }

    /// <summary>C: <c>assemblez_jump</c></summary>
    internal void AssemblezJump(int n)
    {
        AssemblyOperand AO = default;
        if (n == -4) Assemblez0(rtrue_zc);
        else if (n == -3) Assemblez0(rfalse_zc);
        else
        {
            INITAOTV(ref AO, LONG_CONSTANT_OT, n);
            Assemblez1(jump_zc, AO);
        }
    }

    /// <summary>C: <c>assembleg_0</c></summary>
    internal void Assembleg0(int internal_number)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 0;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_1</c></summary>
    internal void Assembleg1(int internal_number, AssemblyOperand o1)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 1;
        AI.Operand[0] = o1;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_2</c></summary>
    internal void Assembleg2(int internal_number, AssemblyOperand o1, AssemblyOperand o2)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 2;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_3</c></summary>
    internal void Assembleg3(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 3;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_4</c></summary>
    internal void Assembleg4(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 4;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.Operand[3] = o4;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_5</c></summary>
    internal void Assembleg5(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand o5)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 5;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2] = o3;
        AI.Operand[3] = o4;
        AI.Operand[4] = o5;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_0_branch</c></summary>
    internal void Assembleg0Branch(int internal_number, int label)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 1;
        AI.Operand[0].Type = CONSTANT_OT;
        AI.Operand[0].Value = label;
        AI.Operand[0].Marker = BRANCH_MV;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_1_branch</c></summary>
    internal void Assembleg1Branch(int internal_number, AssemblyOperand o1, int label)
    {
        /* Some clever optimizations first. A constant is always or never equal
           to zero. */
        if (o1.Marker == 0 && IsConstantOt(o1.Type) != 0)
        {
            if ((internal_number == jz_gc && o1.Value == 0)
                || (internal_number == jnz_gc && o1.Value != 0))
            {
                Assembleg0Branch(jump_gc, label);
                return;
            }
            if ((internal_number == jz_gc && o1.Value != 0)
                || (internal_number == jnz_gc && o1.Value == 0))
            {
                /* assemble nothing at all! */
                return;
            }
        }
        AI.InternalNumber = internal_number;
        AI.OperandCount = 2;
        AI.Operand[0] = o1;
        AI.Operand[1].Type = CONSTANT_OT;
        AI.Operand[1].Value = label;
        AI.Operand[1].Marker = BRANCH_MV;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_2_branch</c></summary>
    internal void Assembleg2Branch(int internal_number, AssemblyOperand o1, AssemblyOperand o2, int label)
    {
        AI.InternalNumber = internal_number;
        AI.OperandCount = 3;
        AI.Operand[0] = o1;
        AI.Operand[1] = o2;
        AI.Operand[2].Type = CONSTANT_OT;
        AI.Operand[2].Value = label;
        AI.Operand[2].Marker = BRANCH_MV;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_call_1</c></summary>
    internal void AssemblegCall1(AssemblyOperand oaddr, AssemblyOperand o1, AssemblyOperand odest)
    {
        Assembleg3(callfi_gc, oaddr, o1, odest);
    }

    /// <summary>C: <c>assembleg_call_2</c></summary>
    internal void AssemblegCall2(AssemblyOperand oaddr, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand odest)
    {
        Assembleg4(callfii_gc, oaddr, o1, o2, odest);
    }

    /// <summary>C: <c>assembleg_call_3</c></summary>
    internal void AssemblegCall3(AssemblyOperand oaddr, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand odest)
    {
        Assembleg5(callfiii_gc, oaddr, o1, o2, o3, odest);
    }

    /// <summary>C: <c>assembleg_inc</c></summary>
    internal void AssemblegInc(AssemblyOperand o1)
    {
        AI.InternalNumber = add_gc;
        AI.OperandCount = 3;
        AI.Operand[0] = o1;
        AI.Operand[1] = OneOperand;
        AI.Operand[2] = o1;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_dec</c></summary>
    internal void AssemblegDec(AssemblyOperand o1)
    {
        AI.InternalNumber = sub_gc;
        AI.OperandCount = 3;
        AI.Operand[0] = o1;
        AI.Operand[1] = OneOperand;
        AI.Operand[2] = o1;
        AssemblegInstruction(AI);
    }

    /// <summary>C: <c>assembleg_store</c></summary>
    internal void AssemblegStore(AssemblyOperand o1, AssemblyOperand o2)
    {
        /* Note the order is reversed: "o1 = o2;" */
        Assembleg2(copy_gc, o2, o1);
    }

    /// <summary>C: <c>assembleg_jump</c></summary>
    internal void AssemblegJump(int n)
    {
        if (n == -4)
        {
            Assembleg1(return_gc, OneOperand);
        }
        else if (n == -3)
        {
            Assembleg1(return_gc, ZeroOperand);
        }
        else
        {
            Assembleg0Branch(jump_gc, n);
        }
    }

    /* ========================================================================= */
    /*   Parsing and then calling the assembler for @ (assembly language)        */
    /*   statements                                                              */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>static parse_operand_z</c></summary>
    internal AssemblyOperand ParseOperandZ()
    {
        AssemblyOperand AO;

        AO = ParseExpression(ASSEMBLY_CONTEXT);
        if (AO.Type == EXPRESSION_OT)
        {
            EbfError("variable or constant", "expression");
            AO.Type = SHORT_CONSTANT_OT;
        }
        return AO;
    }

    /// <summary>C: <c>static parse_assembly_z</c></summary>
    internal void ParseAssemblyZ()
    {
        int n, min, max;
        int indirect_addressed, jumplabel_args;
        var error_flag = false;
        Opcodez O;

        AI.OperandCount = 0;
        AI.StoreVariableNumber = -1;
        AI.BranchLabelNumber = -1;
        AI.Text = CStr.Null;

        OpcodeNames.Enabled = 1;
        GetNextToken();
        OpcodeNames.Enabled = 0;

        if (TokenType == DQ_TT)
        {
            int i;
            AI.InternalNumber = -1;

            CustomOpcodeZ.Name = TokenText;
            CustomOpcodeZ.Version1 = InstructionSetNumber;
            CustomOpcodeZ.Version2 = InstructionSetNumber;
            CustomOpcodeZ.Extension = -1;
            CustomOpcodeZ.Flags = 0;
            CustomOpcodeZ.OpRules = 0;
            CustomOpcodeZ.Flags2Set = 0;
            CustomOpcodeZ.No = ZERO;

            for (i = 0; TokenText[i] != 0; i++)
            {
                if (TokenText[i] == ':')
                {
                    TokenText[i++] = 0;
                    break;
                }
            }
            if (TokenText[i] == 0)
                Error("Opcode specification should have form \"VAR:102\"");

            n = -1;
            if (C.Strcmp(TokenText, "0OP") == 0) n = ZERO;
            if (C.Strcmp(TokenText, "1OP") == 0) n = ONE;
            if (C.Strcmp(TokenText, "2OP") == 0) n = TWO;
            if (C.Strcmp(TokenText, "VAR") == 0) n = VAR;
            if (C.Strcmp(TokenText, "EXT") == 0) n = EXT;
            if (C.Strcmp(TokenText, "VAR_LONG") == 0) n = VAR_LONG;
            if (C.Strcmp(TokenText, "EXT_LONG") == 0) n = EXT_LONG;

            if (i > 0) TokenText[i - 1] = (byte)':';

            if (n == -1)
            {
                EbfCurtokenError("Expected 0OP, 1OP, 2OP, VAR, EXT, VAR_LONG or EXT_LONG");
                n = EXT;
            }
            CustomOpcodeZ.No = n;

            CustomOpcodeZ.Code = C.Atoi(TokenText + i);
            while (C.Isdigit(TokenText[i])) i++;

            {
                max = 0; min = 0;
                switch (n)
                {
                    case ZERO: case ONE: max = 16; break;
                    case VAR: case VAR_LONG: min = 32; max = 64; break;
                    case EXT: case EXT_LONG: max = 256; break;
                    case TWO: max = 32; break;
                }
                if ((CustomOpcodeZ.Code < min) || (CustomOpcodeZ.Code >= max))
                {
                    ErrorFmt("For this operand type, opcode number must be in range %d to %d",
                              min, max - 1);
                    CustomOpcodeZ.Code = min;
                }
            }

            while (TokenText[i++] != 0)
            {
                switch (TokenText[i - 1])
                {
                    case (byte)'B': CustomOpcodeZ.Flags |= Br; break;
                    case (byte)'S': CustomOpcodeZ.Flags |= St; break;
                    case (byte)'T': CustomOpcodeZ.OpRules = TEXT; break;
                    case (byte)'I': CustomOpcodeZ.OpRules = VARIAB; break;
                    case (byte)'F':
                        CustomOpcodeZ.Flags2Set = C.Atoi(TokenText + i);
                        while (C.Isdigit(TokenText[i])) i++;
                        break;
                    default:
                        Error("Unknown flag: options are B (branch), S (store), "
                            + "T (text), I (indirect addressing), F** (set this Flags 2 bit)");
                        break;
                }
            }
            O = CustomOpcodeZ;
        }
        else if ((TokenType == SEP_TT) && (TokenValue == ARROW_SEP || TokenValue == DARROW_SEP))
        {
            var start_pc = ZcodeHaSize;
            var bytecount = 0;
            var isword = (TokenValue == DARROW_SEP);
            while (true)
            {
                AssemblyOperand AO;
                /* This isn't the start of a statement, but it's safe to
                   release token texts anyway. */
                ReleaseTokenTexts();
                GetNextToken();
                if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) break;
                PutTokenBack();
                AO = ParseExpression(ARRAY_CONTEXT);
                if (AO.Marker == ERROR_MV)
                {
                    break;
                }
                if (!isword)
                {
                    if (AO.Marker != 0)
                        Error("Entries in code byte arrays must be known constants");
                    if (AO.Value >= 256)
                        Warning("Entry in code byte array not in range 0 to 255");
                }
                if (ExecutionNeverReachesHere != 0)
                {
                    continue;
                }
                if (bytecount == 0 && AsmTraceLevel > 0)
                {
                    Printf("%5d  +%05lx %3s %-12s", ErrorReport.LineNumber,
                        ((long)ZmachinePc), "   ",
                        isword ? "<words>" : "<bytes>");
                }
                if (!isword)
                {
                    Byteout((AO.Value & 0xFF), 0);
                    bytecount++;
                    if (AsmTraceLevel > 0)
                    {
                        Printf(" %02x", (AO.Value & 0xFF));
                    }
                }
                else
                {
                    Byteout(((AO.Value >> 8) & 0xFF), AO.Marker);
                    Byteout((AO.Value & 0xFF), 0);
                    bytecount += 2;
                    if (AsmTraceLevel > 0)
                    {
                        Printf(" ");
                        PrintOperand(AO, 1);
                    }
                }
            }
            if (bytecount > 0 && AsmTraceLevel > 0)
            {
                Printf("\n");
            }
            if (AsmTraceLevel >= 2)
            {
                int j;
                for (j = 0; start_pc < ZcodeHaSize;
                     j++, start_pc++)
                {
                    if (j % 16 == 0) Printf("                               ");
                    if ((ZcodeMarkers[start_pc] & 0x7f) != 0)
                        Printf("{%s}", DescribeMvShort(ZcodeMarkers[start_pc] & 0x7f));
                    Printf("%02x ", ZcodeHoldingArea[start_pc]);
                }
                if (j != 0) Printf("\n");
            }
            return;
        }
        else
        {
            if (TokenType != OPCODE_NAME_TT)
            {
                EbfCurtokenError("an opcode name");
                PanicModeErrorRecovery();
                return;
            }
            AI.InternalNumber = TokenValue;
            O = InternalNumberToOpcodeZ(AI.InternalNumber);
        }

        indirect_addressed = (O.OpRules == VARIAB) ? 1 : 0;
        jumplabel_args = (O.OpRules == LABEL) ? 1 : 0;        /* only @jump */

        if (O.OpRules == TEXT)
        {
            GetNextToken();
            if (TokenType != DQ_TT)
                EbfCurtokenError("literal text in double-quotes");
            AI.Text = TokenText;
            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) return;
            GetNextToken();
            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
            {
                AssemblezInstruction(AI);
                AI.Text = CStr.Null;
                return;
            }
            EbfCurtokenError("semicolon ';' after print string");
            AI.Text = CStr.Null;
            PutTokenBack();
            return;
        }

        ReturnSpAsVariable = 1;
        do
        {
            GetNextToken();

            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) break;

            if ((TokenType == SEP_TT) && (TokenValue == ARROW_SEP))
            {
                if (AI.StoreVariableNumber != -1)
                    Error("Only one '->' store destination can be given");
                GetNextToken();
                if ((TokenType != SYMBOL_TT)
                    && (TokenType != LOCAL_VARIABLE_TT))
                    EbfCurtokenError("variable name or 'sp'");
                n = GlobalvZTempVar1;
                if (TokenType == LOCAL_VARIABLE_TT) n = TokenValue;
                else
                {
                    if (C.Strcmp(TokenText, "sp") == 0) n = 0;
                    else
                    {
                        if (Symbols[TokenValue].Type != GLOBAL_VARIABLE_T)
                            ErrorNamed(
                                "Store '->' destination not 'sp' or a variable:",
                                TokenText);
                        else n = Symbols[TokenValue].Value;
                    }
                }
                AI.StoreVariableNumber = n;
                continue;
            }

            if ((TokenType == SEP_TT) &&
                ((TokenValue == BRANCH_SEP) || (TokenValue == NBRANCH_SEP)))
            {
                if (AI.BranchLabelNumber != -1)
                    Error("Only one '?' branch destination can be given");

                AI.BranchFlag = (TokenValue == BRANCH_SEP) ? 1 : 0;

                OpcodeNames.Enabled = 1;
                GetNextToken();
                OpcodeNames.Enabled = 0;

                n = -2;
                if ((TokenType == OPCODE_NAME_TT)
                    && (TokenValue == rfalse_zc)) n = -3;
                else
                    if ((TokenType == OPCODE_NAME_TT)
                        && (TokenValue == rtrue_zc)) n = -4;
                    else
                    {
                        if (TokenType == SYMBOL_TT)
                        {
                            PutTokenBack();
                            n = ParseLabel();
                        }
                        else
                            EbfCurtokenError("label name after '?' or '?~'");
                    }
                AI.BranchLabelNumber = n;
                continue;
            }

            if (AI.OperandCount == 8)
            {
                Error("No assembly instruction may have more than 8 operands");
                PanicModeErrorRecovery(); break;
            }

            if ((TokenType == SEP_TT) && (TokenValue == OPEN_SQUARE_SEP))
            {
                if (indirect_addressed == 0)
                    Error("This opcode does not use indirect addressing");
                if (AI.OperandCount > 0)
                    Error("Indirect addressing can only be used on the first operand");
                AI.Operand[AI.OperandCount++] = ParseOperandZ();
                GetNextToken();
                if (!((TokenType == SEP_TT) && (TokenValue == CLOSE_SQUARE_SEP)))
                {
                    EbfCurtokenError("']'");
                    PutTokenBack();
                }
            }
            else if (jumplabel_args != 0)
            {
                AssemblyOperand AO = default;
                PutTokenBack();
                INITAOTV(ref AO, LONG_CONSTANT_OT, ParseLabel());
                AI.Operand[AI.OperandCount++] = AO;
            }
            else
            {
                PutTokenBack();
                AI.Operand[AI.OperandCount++] = ParseOperandZ();
                if ((indirect_addressed != 0) && (AI.OperandCount == 1)
                    && (AI.Operand[AI.OperandCount - 1].Type == VARIABLE_OT))
                {
                    AI.Operand[AI.OperandCount - 1].Type = SHORT_CONSTANT_OT;
                    AI.Operand[AI.OperandCount - 1].Marker = VARIABLE_MV;
                }
            }

        } while (true);

        ReturnSpAsVariable = 0;

        if (O.Version1 == 0)
        {
            ErrorNamed("Opcode unavailable in this Z-machine version:",
                OpcodeNameZ(AI.InternalNumber));
            return;
        }

        if (((O.Flags) & Br) != 0)
        {
            if (AI.BranchLabelNumber == -1)
            {
                error_flag = true;
                AI.BranchLabelNumber = -2;
            }
        }
        else
        {
            if (AI.BranchLabelNumber != -1)
            {
                error_flag = true;
                AI.BranchLabelNumber = -1;
            }
        }
        if (((O.Flags) & St) != 0)
        {
            if (AI.StoreVariableNumber == -1)
            {
                if (AI.OperandCount == 0)
                {
                    error_flag = true;
                    AI.StoreVariableNumber = GlobalvZTempVar1;
                }
                else
                {
                    AI.StoreVariableNumber
                        = AI.Operand[--AI.OperandCount].Value;
                    if (AI.Operand[AI.OperandCount].Type != VARIABLE_OT)
                        Error("Store destination (the last operand) is not a variable");
                }
            }
        }
        else
        {
            if (AI.StoreVariableNumber != -1)
            {
                error_flag = true;
                AI.StoreVariableNumber = -1;
            }
        }

        min = 0; max = 0;
        switch (O.No)
        {
            case TWO:
                min = 2; max = 2;
                /* Exception for the V6 set_colour, which can take
                   a third argument, thus forcing it into VAR form: */
                if ((VersionNumber == 6) && (O.Code == 0x1b)) max = 3;
                /* Also an exception for je, which can take from 1
                   argument (useless) to 4 arguments */
                if (O.Code == 0x01) { min = 1; max = 4; }
                break;
            case VAR: min = 0; max = 4; break;
            case VAR_LONG: min = 0; max = 8; break;
            case ONE: min = 1; max = 1; break;
            case ZERO: min = 0; max = 0; break;
            case EXT: min = 0; max = 4; break;
            case EXT_LONG: min = 0; max = 8; break;
        }

        if ((AI.OperandCount >= min) && (AI.OperandCount <= max))
            AssemblezInstruction(AI);
        else error_flag = true;

        if (error_flag)
        {
            MakeOpcodeSyntaxZ(O);
            ErrorNamed("Assembly mistake: syntax is",
                OpcodeSyntaxString);
        }
    }

    /// <summary>C: <c>static parse_operand_g</c></summary>
    internal AssemblyOperand ParseOperandG()
    {
        AssemblyOperand AO;

        AO = ParseExpression(ASSEMBLY_CONTEXT);
        if (AO.Type == EXPRESSION_OT)
        {
            EbfError("variable or constant", "expression");
            AO.Type = CONSTANT_OT;
        }
        return AO;
    }

    /// <summary>C: <c>static parse_assembly_g</c></summary>
    internal void ParseAssemblyG()
    {
        Opcodeg O;
        AssemblyOperand AO = default;
        bool error_flag = false, is_macro = false;

        AI.OperandCount = 0;
        AI.Text = CStr.Null;

        OpcodeNames.Enabled = 1;
        OpcodeMacros.Enabled = 1;
        GetNextToken();
        OpcodeNames.Enabled = 0;
        OpcodeMacros.Enabled = 0;

        if (TokenType == DQ_TT)
        {
            CStr cx;
            bool badflags;

            AI.InternalNumber = -1;

            /* The format is @"FlagsCount:Code". Flags (which are optional)
               can include "S" for store, "SS" for two stores, "B" for branch
               format, "R" if execution never continues after the opcode. The
               Count is the number of arguments (currently limited to 0-9),
               and the Code is a decimal integer representing the opcode
               number.

               So: @"S3:123" for a three-argument opcode (load, load, store)
               whose opcode number is (decimal) 123. Or: @"2:234" for a
               two-argument opcode (load, load) whose number is 234. */

            CustomOpcodeG.Name = TokenText;
            CustomOpcodeG.Flags = 0;
            CustomOpcodeG.OpRules = 0;
            CustomOpcodeG.No = 0;

            badflags = false;

            for (cx = TokenText; cx[0] != 0 && cx[0] != ':'; cx++)
            {
                if (badflags)
                    continue;

                switch (cx[0])
                {
                    case (byte)'S':
                        if ((CustomOpcodeG.Flags & St) != 0)
                            CustomOpcodeG.Flags |= St2;
                        else
                            CustomOpcodeG.Flags |= St;
                        break;
                    case (byte)'B':
                        CustomOpcodeG.Flags |= Br;
                        break;
                    case (byte)'R':
                        CustomOpcodeG.Flags |= Rf;
                        break;
                    default:
                        if (C.Isdigit(cx[0]))
                        {
                            CustomOpcodeG.No = (cx[0]) - '0';
                            break;
                        }
                        badflags = true;
                        Error("Unknown custom opcode flag: options are B (branch), "
                            + "S (store), SS (two stores), R (execution never continues)");
                        break;
                }
            }

            if (cx[0] != ':')
            {
                Error("Custom opcode must have colon");
            }
            else
            {
                cx++;
                if (cx[0] == 0)
                    Error("Custom opcode must have colon followed by opcode number");
                else
                    CustomOpcodeG.Code = C.Atoi(cx);
            }

            O = CustomOpcodeG;
        }
        else if ((TokenType == SEP_TT) && (TokenValue == ARROW_SEP || TokenValue == DARROW_SEP))
        {
            var start_pc = ZcodeHaSize;
            var bytecount = 0;
            var isword = (TokenValue == DARROW_SEP);
            while (true)
            {
                AssemblyOperand AO2;
                /* This isn't the start of a statement, but it's safe to
                   release token texts anyway. */
                ReleaseTokenTexts();
                GetNextToken();
                if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) break;
                PutTokenBack();
                AO2 = ParseExpression(ARRAY_CONTEXT);
                if (AO2.Marker == ERROR_MV)
                {
                    break;
                }
                if (!isword)
                {
                    if (AO2.Marker != 0)
                        Error("Entries in code byte arrays must be known constants");
                    if (AO2.Value >= 256)
                        Warning("Entry in code byte array not in range 0 to 255");
                }
                if (ExecutionNeverReachesHere != 0)
                {
                    continue;
                }
                if (bytecount == 0 && AsmTraceLevel > 0)
                {
                    Printf("%5d  +%05lx %3s %-12s", ErrorReport.LineNumber,
                        ((long)ZmachinePc), "   ",
                        isword ? "<words>" : "<bytes>");
                }
                if (!isword)
                {
                    Byteout((AO2.Value & 0xFF), 0);
                    bytecount++;
                    if (AsmTraceLevel > 0)
                    {
                        Printf(" %02x", (AO2.Value & 0xFF));
                    }
                }
                else
                {
                    Byteout(((AO2.Value >> 24) & 0xFF), AO2.Marker);
                    Byteout(((AO2.Value >> 16) & 0xFF), 0);
                    Byteout(((AO2.Value >> 8) & 0xFF), 0);
                    Byteout((AO2.Value & 0xFF), 0);
                    bytecount += 4;
                    if (AsmTraceLevel > 0)
                    {
                        Printf(" ");
                        PrintOperand(AO2, 1);
                    }
                }
            }
            if (bytecount > 0 && AsmTraceLevel > 0)
            {
                Printf("\n");
            }
            if (AsmTraceLevel >= 2)
            {
                int j;
                for (j = 0; start_pc < ZcodeHaSize;
                     j++, start_pc++)
                {
                    if (j % 16 == 0) Printf("                               ");
                    if (ZcodeMarkers[start_pc] != 0)
                        Printf("{%s}", DescribeMvShort(ZcodeMarkers[start_pc]));
                    Printf("%02x ", ZcodeHoldingArea[start_pc]);
                }
                if (j != 0) Printf("\n");
            }
            return;
        }
        else
        {
            if (TokenType != OPCODE_NAME_TT && TokenType != OPCODE_MACRO_TT)
            {
                EbfCurtokenError("an opcode name");
                PanicModeErrorRecovery();
                return;
            }
            AI.InternalNumber = TokenValue;
            if (TokenType == OPCODE_MACRO_TT)
            {
                O = InternalNumberToOpmacroG(AI.InternalNumber);
                is_macro = true;
            }
            else
                O = InternalNumberToOpcodeG(AI.InternalNumber);
        }

        ReturnSpAsVariable = 1;

        while (true)
        {
            GetNextToken();

            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                break;

            if (AI.OperandCount == 8)
            {
                Error("No assembly instruction may have more than 8 operands");
                PanicModeErrorRecovery();
                break;
            }

            if ((O.Flags & Br) != 0 && (AI.OperandCount == O.No - 1))
            {
                if (!((TokenType == SEP_TT) && (TokenValue == BRANCH_SEP)))
                {
                    error_flag = true;
                    Error("Branch opcode must have '?' label");
                    PutTokenBack();
                }
                AO.Type = CONSTANT_OT;
                AO.Value = ParseLabel();
                AO.Marker = BRANCH_MV;
            }
            else
            {
                PutTokenBack();
                AO = ParseOperandG();
            }

            AI.Operand[AI.OperandCount] = AO;
            AI.OperandCount++;
        }

        ReturnSpAsVariable = 0;

        if (O.No != AI.OperandCount)
        {
            error_flag = true;
        }

        if (!error_flag)
        {
            if (is_macro)
                AssemblegMacro(AI);
            else
                AssemblegInstruction(AI);
        }

        if (error_flag)
        {
            MakeOpcodeSyntaxG(O);
            ErrorNamed("Assembly mistake: syntax is",
                OpcodeSyntaxString);
        }
    }

    /// <summary>C: <c>parse_assembly</c></summary>
    internal void ParseAssembly()
    {
        if (GlulxMode == 0)
            ParseAssemblyZ();
        else
            ParseAssemblyG();
    }

    /* ========================================================================= */
    /*   Data structure management routines                                      */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>init_asm_vars</c></summary>
    internal void InitAsmVars()
    {
        int i;

        for (i = 0; i < 16; i++) Flags2Requirements[i] = 0;

        UsesUnicodeFeatures = 0;
        UsesMemheapFeatures = 0;
        UsesAccelerationFeatures = 0;
        UsesFloatFeatures = 0;
        UsesExtundoFeatures = 0;
        UsesDoubleFeatures = 0;

        Labels = null!;
        SequencePoints = null!;
        SequencePointFollows = 1;
        LabelMovedErrorAlreadyGiven = 0;

        ZcodeArea = CStr.Null;
    }

    /// <summary>C: <c>asm_begin_pass</c></summary>
    internal void AsmBeginPass()
    {
        NoInstructions = 0;
        ZmachinePc = 0;
        NoSequencePoints = 0;
        NextLabel = 0;
        LabeluseSize = 0;
        NextSequencePoint = 0;
        ZcodeHaSize = 0;
        ExecutionNeverReachesHere = EXECSTATE_REACHABLE;
    }

    /// <summary>C: <c>asm_allocate_arrays</c></summary>
    internal void AsmAllocateArrays()
    {
        InitialiseMemoryList<Variableinfo>(VariablesMemlist,
            Sizeof.variableinfo, 200, v => Variables = v!,
            "variables");

        InitialiseMemoryList<Labelinfo>(LabelsMemlist,
            Sizeof.labelinfo, 1000, v => Labels = v!,
            "labels");
        InitialiseMemoryList<int>(LabeluseMemlist,
            Sizeof.@int, 1000, v => Labeluse = v!,
            "labeluse");
        if (DebugfileSwitch != 0)
        {
            InitialiseMemoryList<Sequencepointinfo>(SequencePointsMemlist,
                Sizeof.sequencepointinfo, 1000, v => SequencePoints = v!,
                "sequence points");
        }

        InitialiseMemoryList<byte>(ZcodeHoldingAreaMemlist,
            Sizeof.uchar, 2000, v => ZcodeHoldingArea = new CStr(v),
            "compiled routine code area");
        InitialiseMemoryList<byte>(ZcodeMarkersMemlist,
            Sizeof.uchar, 2000, v => ZcodeMarkers = new CStr(v),
            "compiled routine markers area");

        InitialiseMemoryList<int>(NamedRoutineSymbolsMemlist,
            Sizeof.int32, 1000, v => NamedRoutineSymbols = v!,
            "named routine symbols");

        InitialiseMemoryList<byte>(ZcodeAreaMemlist,
            Sizeof.uchar, 8192, v => ZcodeArea = new CStr(v),
            "code area");

        InitialiseMemoryList<byte>(CurrentRoutineName,
            1 /* sizeof(char) */, 64, null,
            "routine name currently being defined");
    }

    /// <summary>C: <c>asm_free_arrays</c></summary>
    internal void AsmFreeArrays()
    {
        DeallocateMemoryList(VariablesMemlist);

        DeallocateMemoryList(LabelsMemlist);
        if (DebugfileSwitch != 0)
        {
            DeallocateMemoryList(SequencePointsMemlist);
        }

        DeallocateMemoryList(ZcodeHoldingAreaMemlist);
        DeallocateMemoryList(ZcodeMarkersMemlist);

        DeallocateMemoryList(NamedRoutineSymbolsMemlist);
        DeallocateMemoryList(ZcodeAreaMemlist);
        DeallocateMemoryList(CurrentRoutineName);
    }
}
