// Ported from CheapGlk 1.0.6: gi_dispa.c and gi_dispa.h.
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Dispatch;

/// <summary>
/// <c>gluniversal_t</c>: one argument (or part of one) of a Glk call made through the
/// dispatch layer. In C this is a union; here the integer members (<c>uint</c>, <c>sint</c>,
/// <c>uch</c>, <c>sch</c>, <c>ch</c> and <c>ptrflag</c>) share the one field
/// <see cref="Uint"/>, as they share storage in C, and the pointer members have fields of
/// their own. An array argument is a boxed <see cref="Ptr{T}"/> in <see cref="Array"/>.
/// </summary>
internal struct GlUniversal
{
    /// <summary><c>uint</c> (Iu), and the storage of the other integer members.</summary>
    public uint Uint;

    /// <summary><c>opaqueref</c> (Qa, Qb, Qc...).</summary>
    public GlkObject? Opaqueref;

    /// <summary><c>array</c> (all # arguments): a boxed <c>Ptr&lt;byte&gt;</c>, <c>Ptr&lt;uint&gt;</c>, or pointer to an object array.</summary>
    public object? Array;

    /// <summary><c>charstr</c> (S).</summary>
    public Ptr<byte> Charstr;

    /// <summary><c>unicharstr</c> (U).</summary>
    public Ptr<uint> Unicharstr;

    /// <summary><c>sint</c> (Is).</summary>
    public int Sint
    {
        readonly get => (int)Uint;
        set => Uint = (uint)value;
    }

    /// <summary><c>uch</c> (Cu).</summary>
    public byte Uch
    {
        readonly get => (byte)Uint;
        set => Uint = value;
    }

    /// <summary><c>sch</c> (Cs).</summary>
    public sbyte Sch
    {
        readonly get => (sbyte)Uint;
        set => Uint = (uint)value;
    }

    /// <summary><c>ch</c> (Cn): C's <c>char</c>, which is signed on the reference platform.</summary>
    public sbyte Ch
    {
        readonly get => (sbyte)Uint;
        set => Uint = (uint)value;
    }

    /// <summary><c>ptrflag</c> ([ ... ] or *?): a <c>glui32</c> used as a truth value.</summary>
    public uint Ptrflag
    {
        readonly get => Uint;
        set => Uint = value;
    }
}

/// <summary><c>gidispatch_intconst_t</c>: a named constant (or class).</summary>
public sealed record GidispatchIntconst(string Name, uint Val);

/// <summary>
/// <c>gidispatch_function_t</c>: a Glk function's number and name. (The C entry also holds
/// a pointer to the function; here <see cref="GiDispatch.GidispatchCall"/> calls the
/// library by number, so there is no pointer to keep.)
/// </summary>
public sealed record GidispatchFunction(uint Id, string Name);

/// <summary>
/// The Glk dispatch layer: calls to the Glk API by function number with an array of
/// arguments, as an interpreter makes them for the program it runs. One instance serves
/// one Glk library, the one it was created with.
/// </summary>
#pragma warning disable CA1707 // C names, kept for traceability
public sealed class GiDispatch
{
    // gi_dispa.h: the classes of opaque objects.
    public const uint gidisp_Class_Window = 0;
    public const uint gidisp_Class_Stream = 1;
    public const uint gidisp_Class_Fileref = 2;
    public const uint gidisp_Class_Schannel = 3;

    /// <summary>The Glk library whose functions this layer calls.</summary>
    private readonly Glk.Glk glk;

    public GiDispatch(Glk.Glk glk)
    {
        this.glk = glk;
    }

    /// <summary>
    /// <c>gidispatch_locate_arr</c> hook type of <c>gidispatch_set_autorestore_registry</c>.
    /// </summary>
    public delegate long LocateArr(object array, uint len, string typecode, DispatchRock objrock, out int elemsizeref);

    /// <summary>
    /// <c>gidispatch_restore_arr</c> hook type of <c>gidispatch_set_autorestore_registry</c>.
    /// </summary>
    public delegate DispatchRock RestoreArr(long bufkey, uint len, string typecode, out object? arrayref);

    // The constants in this table must be ordered alphabetically.
    private static readonly GidispatchIntconst[] ClassTable =
    [
        new("fileref", 2),   // "Qc"
        new("schannel", 3),  // "Qd"
        new("stream", 1),    // "Qb"
        new("window", 0),    // "Qa"
    ];

    // The constants in this table must be ordered alphabetically.
    private static readonly GidispatchIntconst[] IntconstantTable =
    [
        new("evtype_Arrange", 5),
        new("evtype_CharInput", 2),
        new("evtype_Hyperlink", 8),
        new("evtype_LineInput", 3),
        new("evtype_MouseInput", 4),
        new("evtype_None", 0),
        new("evtype_Redraw", 6),
        new("evtype_SoundNotify", 7),
        new("evtype_Timer", 1),
        new("evtype_VolumeNotify", 9),

        new("filemode_Read", 0x02),
        new("filemode_ReadWrite", 0x03),
        new("filemode_Write", 0x01),
        new("filemode_WriteAppend", 0x05),

        new("fileusage_BinaryMode", 0x000),
        new("fileusage_Data", 0x00),
        new("fileusage_InputRecord", 0x03),
        new("fileusage_SavedGame", 0x01),
        new("fileusage_TextMode", 0x100),
        new("fileusage_Transcript", 0x02),
        new("fileusage_TypeMask", 0x0f),

        new("gestalt_CharInput", 1),
        new("gestalt_CharOutput", 3),
        new("gestalt_CharOutput_ApproxPrint", 1),
        new("gestalt_CharOutput_CannotPrint", 0),
        new("gestalt_CharOutput_ExactPrint", 2),
        new("gestalt_DateTime", 20),
        new("gestalt_DrawImage", 7),
        new("gestalt_Graphics", 6),
        new("gestalt_GraphicsCharInput", 23),
        new("gestalt_GraphicsTransparency", 14),
        new("gestalt_HyperlinkInput", 12),
        new("gestalt_Hyperlinks", 11),
        new("gestalt_LineInput", 2),
        new("gestalt_LineInputEcho", 17),
        new("gestalt_LineTerminatorKey", 19),
        new("gestalt_LineTerminators", 18),
        new("gestalt_MouseInput", 4),
        new("gestalt_ResourceStream", 22),
        new("gestalt_Sound", 8),
        new("gestalt_Sound2", 21),
        new("gestalt_SoundMusic", 13),
        new("gestalt_SoundNotify", 10),
        new("gestalt_SoundVolume", 9),
        new("gestalt_Timer", 5),
        new("gestalt_Unicode", 15),
        new("gestalt_UnicodeNorm", 16),
        new("gestalt_Version", 0),

        new("imagealign_InlineCenter", 0x03),
        new("imagealign_InlineDown", 0x02),
        new("imagealign_MarginLeft", 0x04),
        new("imagealign_MarginRight", 0x05),
        new("imagealign_InlineUp", 0x01),

        new("keycode_Delete", 0xfffffff9),
        new("keycode_Down", 0xfffffffb),
        new("keycode_End", 0xfffffff3),
        new("keycode_Escape", 0xfffffff8),
        new("keycode_Func1", 0xffffffef),
        new("keycode_Func10", 0xffffffe6),
        new("keycode_Func11", 0xffffffe5),
        new("keycode_Func12", 0xffffffe4),
        new("keycode_Func2", 0xffffffee),
        new("keycode_Func3", 0xffffffed),
        new("keycode_Func4", 0xffffffec),
        new("keycode_Func5", 0xffffffeb),
        new("keycode_Func6", 0xffffffea),
        new("keycode_Func7", 0xffffffe9),
        new("keycode_Func8", 0xffffffe8),
        new("keycode_Func9", 0xffffffe7),
        new("keycode_Home", 0xfffffff4),
        new("keycode_Left", 0xfffffffe),
        new("keycode_MAXVAL", 28),
        new("keycode_PageDown", 0xfffffff5),
        new("keycode_PageUp", 0xfffffff6),
        new("keycode_Return", 0xfffffffa),
        new("keycode_Right", 0xfffffffd),
        new("keycode_Tab", 0xfffffff7),
        new("keycode_Unknown", 0xffffffff),
        new("keycode_Up", 0xfffffffc),

        new("seekmode_Current", 1),
        new("seekmode_End", 2),
        new("seekmode_Start", 0),

        new("style_Alert", 5),
        new("style_BlockQuote", 7),
        new("style_Emphasized", 1),
        new("style_Header", 3),
        new("style_Input", 8),
        new("style_NUMSTYLES", 11),
        new("style_Normal", 0),
        new("style_Note", 6),
        new("style_Preformatted", 2),
        new("style_Subheader", 4),
        new("style_User1", 9),
        new("style_User2", 10),
        new("stylehint_BackColor", 8),
        new("stylehint_Indentation", 0),
        new("stylehint_Justification", 2),
        new("stylehint_NUMHINTS", 10),
        new("stylehint_Oblique", 5),
        new("stylehint_ParaIndentation", 1),
        new("stylehint_Proportional", 6),
        new("stylehint_ReverseColor", 9),
        new("stylehint_Size", 3),
        new("stylehint_TextColor", 7),
        new("stylehint_Weight", 4),
        new("stylehint_just_Centered", 2),
        new("stylehint_just_LeftFlush", 0),
        new("stylehint_just_LeftRight", 1),
        new("stylehint_just_RightFlush", 3),

        new("winmethod_Above", 0x02),
        new("winmethod_Below", 0x03),
        new("winmethod_Border", 0x000),
        new("winmethod_BorderMask", 0x100),
        new("winmethod_DirMask", 0x0f),
        new("winmethod_DivisionMask", 0xf0),
        new("winmethod_Fixed", 0x10),
        new("winmethod_Left", 0x00),
        new("winmethod_NoBorder", 0x100),
        new("winmethod_Proportional", 0x20),
        new("winmethod_Right", 0x01),

        new("wintype_AllTypes", 0),
        new("wintype_Blank", 2),
        new("wintype_Graphics", 5),
        new("wintype_Pair", 1),
        new("wintype_TextBuffer", 3),
        new("wintype_TextGrid", 4),
    ];

    // The functions in this table must be ordered by id. (CheapGlk's glk.h defines every
    // GLK_MODULE_ except GLK_MODULE_DATETIME, so the date and time functions are absent, as
    // in the reference build. The two resource-stream entries come last, out of id order,
    // as they do upstream; GidispatchGetFunctionById's binary search inherits that.)
    private static readonly GidispatchFunction[] FunctionTable =
    [
        new(0x0001, "exit"),
        new(0x0002, "set_interrupt_handler"),
        new(0x0003, "tick"),
        new(0x0004, "gestalt"),
        new(0x0005, "gestalt_ext"),
        new(0x0020, "window_iterate"),
        new(0x0021, "window_get_rock"),
        new(0x0022, "window_get_root"),
        new(0x0023, "window_open"),
        new(0x0024, "window_close"),
        new(0x0025, "window_get_size"),
        new(0x0026, "window_set_arrangement"),
        new(0x0027, "window_get_arrangement"),
        new(0x0028, "window_get_type"),
        new(0x0029, "window_get_parent"),
        new(0x002A, "window_clear"),
        new(0x002B, "window_move_cursor"),
        new(0x002C, "window_get_stream"),
        new(0x002D, "window_set_echo_stream"),
        new(0x002E, "window_get_echo_stream"),
        new(0x002F, "set_window"),
        new(0x0030, "window_get_sibling"),
        new(0x0040, "stream_iterate"),
        new(0x0041, "stream_get_rock"),
        new(0x0042, "stream_open_file"),
        new(0x0043, "stream_open_memory"),
        new(0x0044, "stream_close"),
        new(0x0045, "stream_set_position"),
        new(0x0046, "stream_get_position"),
        new(0x0047, "stream_set_current"),
        new(0x0048, "stream_get_current"),
        new(0x0060, "fileref_create_temp"),
        new(0x0061, "fileref_create_by_name"),
        new(0x0062, "fileref_create_by_prompt"),
        new(0x0063, "fileref_destroy"),
        new(0x0064, "fileref_iterate"),
        new(0x0065, "fileref_get_rock"),
        new(0x0066, "fileref_delete_file"),
        new(0x0067, "fileref_does_file_exist"),
        new(0x0068, "fileref_create_from_fileref"),
        new(0x0080, "put_char"),
        new(0x0081, "put_char_stream"),
        new(0x0082, "put_string"),
        new(0x0083, "put_string_stream"),
        new(0x0084, "put_buffer"),
        new(0x0085, "put_buffer_stream"),
        new(0x0086, "set_style"),
        new(0x0087, "set_style_stream"),
        new(0x0090, "get_char_stream"),
        new(0x0091, "get_line_stream"),
        new(0x0092, "get_buffer_stream"),
        new(0x00A0, "char_to_lower"),
        new(0x00A1, "char_to_upper"),
        new(0x00B0, "stylehint_set"),
        new(0x00B1, "stylehint_clear"),
        new(0x00B2, "style_distinguish"),
        new(0x00B3, "style_measure"),
        new(0x00C0, "select"),
        new(0x00C1, "select_poll"),
        new(0x00D0, "request_line_event"),
        new(0x00D1, "cancel_line_event"),
        new(0x00D2, "request_char_event"),
        new(0x00D3, "cancel_char_event"),
        new(0x00D4, "request_mouse_event"),
        new(0x00D5, "cancel_mouse_event"),
        new(0x00D6, "request_timer_events"),
        // GLK_MODULE_IMAGE
        new(0x00E0, "image_get_info"),
        new(0x00E1, "image_draw"),
        new(0x00E2, "image_draw_scaled"),
        new(0x00E8, "window_flow_break"),
        new(0x00E9, "window_erase_rect"),
        new(0x00EA, "window_fill_rect"),
        new(0x00EB, "window_set_background_color"),
        // GLK_MODULE_SOUND
        new(0x00F0, "schannel_iterate"),
        new(0x00F1, "schannel_get_rock"),
        new(0x00F2, "schannel_create"),
        new(0x00F3, "schannel_destroy"),
        new(0x00F8, "schannel_play"),
        new(0x00F9, "schannel_play_ext"),
        new(0x00FA, "schannel_stop"),
        new(0x00FB, "schannel_set_volume"),
        new(0x00FC, "sound_load_hint"),
        // GLK_MODULE_SOUND2
        new(0x00F4, "schannel_create_ext"),
        new(0x00F7, "schannel_play_multi"),
        new(0x00FD, "schannel_set_volume_ext"),
        new(0x00FE, "schannel_pause"),
        new(0x00FF, "schannel_unpause"),
        // GLK_MODULE_HYPERLINKS
        new(0x0100, "set_hyperlink"),
        new(0x0101, "set_hyperlink_stream"),
        new(0x0102, "request_hyperlink_event"),
        new(0x0103, "cancel_hyperlink_event"),
        // GLK_MODULE_UNICODE
        new(0x0120, "buffer_to_lower_case_uni"),
        new(0x0121, "buffer_to_upper_case_uni"),
        new(0x0122, "buffer_to_title_case_uni"),
        new(0x0128, "put_char_uni"),
        new(0x0129, "put_string_uni"),
        new(0x012A, "put_buffer_uni"),
        new(0x012B, "put_char_stream_uni"),
        new(0x012C, "put_string_stream_uni"),
        new(0x012D, "put_buffer_stream_uni"),
        new(0x0130, "get_char_stream_uni"),
        new(0x0131, "get_buffer_stream_uni"),
        new(0x0132, "get_line_stream_uni"),
        new(0x0138, "stream_open_file_uni"),
        new(0x0139, "stream_open_memory_uni"),
        new(0x0140, "request_char_event_uni"),
        new(0x0141, "request_line_event_uni"),
        // GLK_MODULE_UNICODE_NORM
        new(0x0123, "buffer_canon_decompose_uni"),
        new(0x0124, "buffer_canon_normalize_uni"),
        // GLK_MODULE_LINE_ECHO
        new(0x0150, "set_echo_line_event"),
        // GLK_MODULE_LINE_TERMINATORS
        new(0x0151, "set_terminators_line_event"),
        // GLK_MODULE_RESOURCE_STREAM
        new(0x0049, "stream_open_resource"),
        new(0x013A, "stream_open_resource_uni"),
    ];

    public uint GidispatchCountClasses() => (uint)ClassTable.Length;

    public GidispatchIntconst? GidispatchGetClass(uint index)
    {
        if (index >= ClassTable.Length)
            return null;
        return ClassTable[index];
    }

    public uint GidispatchCountIntconst() => (uint)IntconstantTable.Length;

    public GidispatchIntconst? GidispatchGetIntconst(uint index)
    {
        if (index >= IntconstantTable.Length)
            return null;
        return IntconstantTable[index];
    }

    public uint GidispatchCountFunctions() => (uint)FunctionTable.Length;

    public GidispatchFunction? GidispatchGetFunction(uint index)
    {
        if (index >= FunctionTable.Length)
            return null;
        return FunctionTable[index];
    }

    public GidispatchFunction? GidispatchGetFunctionById(uint id)
    {
        int top, bot, val;
        GidispatchFunction func;

        bot = 0;
        top = FunctionTable.Length;

        while (true)
        {
            val = (top + bot) / 2;
            func = FunctionTable[val];
            if (func.Id == id)
                return func;
            if (bot >= top - 1)
                break;
            if (func.Id < id)
                bot = val + 1;
            else
                top = val;
        }

        return null;
    }

    // The following are part of the Glk library itself in C (cgmisc.c), not of gi_dispa.c;
    // here they set the library's callback fields, as CheapGlk's versions do.

    /// <summary>
    /// <c>gidispatch_set_object_registry</c>: sets the library's object callbacks, then
    /// registers every object that already exists (windows, then streams, then filerefs).
    /// </summary>
    public void GidispatchSetObjectRegistry(Func<object, uint, DispatchRock>? regi, Action<object, uint, DispatchRock>? unregi)
    {
        glk.GliRegisterObj = regi;
        glk.GliUnregisterObj = unregi;

        if (glk.GliRegisterObj is not null)
        {
            // It's now necessary to go through all existing objects, and register them.
            for (GlkWindow? win = glk.WindowIterate(null, Ptr<uint>.Null); win is not null; win = glk.WindowIterate(win, Ptr<uint>.Null))
                win.DispRock = glk.GliRegisterObj(win, gidisp_Class_Window);
            for (GlkStream? str = glk.StreamIterate(null, Ptr<uint>.Null); str is not null; str = glk.StreamIterate(str, Ptr<uint>.Null))
                str.DispRock = glk.GliRegisterObj(str, gidisp_Class_Stream);
            for (GlkFileRef? fref = glk.FilerefIterate(null, Ptr<uint>.Null); fref is not null; fref = glk.FilerefIterate(fref, Ptr<uint>.Null))
                fref.DispRock = glk.GliRegisterObj(fref, gidisp_Class_Fileref);
            // (CheapGlk has no sound channels; a library that has them registers them too.)
            for (GlkSoundChannel? chan = glk.SchannelIterate(null, Ptr<uint>.Null); chan is not null; chan = glk.SchannelIterate(chan, Ptr<uint>.Null))
                chan.DispRock = glk.GliRegisterObj(chan, gidisp_Class_Schannel);
        }
    }

    /// <summary><c>gidispatch_set_retained_registry</c>.</summary>
    public void GidispatchSetRetainedRegistry(Func<object, uint, string, DispatchRock>? regi, Action<object, uint, string, DispatchRock>? unregi)
    {
        glk.GliRegisterArr = regi;
        glk.GliUnregisterArr = unregi;
    }

    /// <summary>
    /// <c>gidispatch_get_objrock</c>: the rock of a window, stream, fileref or sound channel.
    /// (CheapGlk's version knows no sound channels, since it never makes one; a library that
    /// makes them keeps their rocks as it keeps the others.)
    /// </summary>
    public DispatchRock GidispatchGetObjrock(object obj, uint objclass)
    {
        switch (objclass)
        {
            case gidisp_Class_Window:
            case gidisp_Class_Stream:
            case gidisp_Class_Fileref:
            case gidisp_Class_Schannel:
                return ((GlkObject)obj).DispRock;
            default:
                return default;
        }
    }

    /// <summary>
    /// <c>gidispatch_set_autorestore_registry</c>. CheapGlk is not able to serialize its UI
    /// state, so it never autosaves or autorestores, never calls these hooks, and ignores them.
    /// </summary>
    public void GidispatchSetAutorestoreRegistry(LocateArr? locatearr, RestoreArr? restorearr)
    {
    }

    /// <summary>
    /// <c>gidispatch_prototype</c>: the prototype string of a Glk function, or null if it
    /// cannot be called through the dispatch layer.
    /// </summary>
    public string? GidispatchPrototype(uint funcnum)
    {
        switch (funcnum)
        {
            case 0x0001: return "0:"; // exit
            case 0x0002: return null; // set_interrupt_handler: cannot be invoked through dispatch layer
            case 0x0003: return "0:"; // tick
            case 0x0004: return "3IuIu:Iu"; // gestalt
            case 0x0005: return "4IuIu&#Iu:Iu"; // gestalt_ext
            case 0x0020: return "3Qa<Iu:Qa"; // window_iterate
            case 0x0021: return "2Qa:Iu"; // window_get_rock
            case 0x0022: return "1:Qa"; // window_get_root
            case 0x0023: return "6QaIuIuIuIu:Qa"; // window_open
            case 0x0024: return "2Qa<[2IuIu]:"; // window_close
            case 0x0025: return "3Qa<Iu<Iu:"; // window_get_size
            case 0x0026: return "4QaIuIuQa:"; // window_set_arrangement
            case 0x0027: return "4Qa<Iu<Iu<Qa:"; // window_get_arrangement
            case 0x0028: return "2Qa:Iu"; // window_get_type
            case 0x0029: return "2Qa:Qa"; // window_get_parent
            case 0x002A: return "1Qa:"; // window_clear
            case 0x002B: return "3QaIuIu:"; // window_move_cursor
            case 0x002C: return "2Qa:Qb"; // window_get_stream
            case 0x002D: return "2QaQb:"; // window_set_echo_stream
            case 0x002E: return "2Qa:Qb"; // window_get_echo_stream
            case 0x002F: return "1Qa:"; // set_window
            case 0x0030: return "2Qa:Qa"; // window_get_sibling
            case 0x0040: return "3Qb<Iu:Qb"; // stream_iterate
            case 0x0041: return "2Qb:Iu"; // stream_get_rock
            case 0x0042: return "4QcIuIu:Qb"; // stream_open_file
            case 0x0043: return "4&#!CnIuIu:Qb"; // stream_open_memory
            case 0x0044: return "2Qb<[2IuIu]:"; // stream_close
            case 0x0045: return "3QbIsIu:"; // stream_set_position
            case 0x0046: return "2Qb:Iu"; // stream_get_position
            case 0x0047: return "1Qb:"; // stream_set_current
            case 0x0048: return "1:Qb"; // stream_get_current
            case 0x0060: return "3IuIu:Qc"; // fileref_create_temp
            case 0x0061: return "4IuSIu:Qc"; // fileref_create_by_name
            case 0x0062: return "4IuIuIu:Qc"; // fileref_create_by_prompt
            case 0x0063: return "1Qc:"; // fileref_destroy
            case 0x0064: return "3Qc<Iu:Qc"; // fileref_iterate
            case 0x0065: return "2Qc:Iu"; // fileref_get_rock
            case 0x0066: return "1Qc:"; // fileref_delete_file
            case 0x0067: return "2Qc:Iu"; // fileref_does_file_exist
            case 0x0068: return "4IuQcIu:Qc"; // fileref_create_from_fileref
            case 0x0080: return "1Cu:"; // put_char
            case 0x0081: return "2QbCu:"; // put_char_stream
            case 0x0082: return "1S:"; // put_string
            case 0x0083: return "2QbS:"; // put_string_stream
            case 0x0084: return "1>+#Cn:"; // put_buffer
            case 0x0085: return "2Qb>+#Cn:"; // put_buffer_stream
            case 0x0086: return "1Iu:"; // set_style
            case 0x0087: return "2QbIu:"; // set_style_stream
            case 0x0090: return "2Qb:Is"; // get_char_stream
            case 0x0091: return "3Qb<+#Cn:Iu"; // get_line_stream
            case 0x0092: return "3Qb<+#Cn:Iu"; // get_buffer_stream
            case 0x00A0: return "2Cu:Cu"; // char_to_lower
            case 0x00A1: return "2Cu:Cu"; // char_to_upper
            case 0x00B0: return "4IuIuIuIs:"; // stylehint_set
            case 0x00B1: return "3IuIuIu:"; // stylehint_clear
            case 0x00B2: return "4QaIuIu:Iu"; // style_distinguish
            case 0x00B3: return "5QaIuIu<Iu:Iu"; // style_measure
            case 0x00C0: return "1<+[4IuQaIuIu]:"; // select
            case 0x00C1: return "1<+[4IuQaIuIu]:"; // select_poll
            case 0x00D0: return "3Qa&+#!CnIu:"; // request_line_event
            case 0x00D1: return "2Qa<[4IuQaIuIu]:"; // cancel_line_event
            case 0x00D2: return "1Qa:"; // request_char_event
            case 0x00D3: return "1Qa:"; // cancel_char_event
            case 0x00D4: return "1Qa:"; // request_mouse_event
            case 0x00D5: return "1Qa:"; // cancel_mouse_event
            case 0x00D6: return "1Iu:"; // request_timer_events

            // GLK_MODULE_IMAGE
            case 0x00E0: return "4Iu<Iu<Iu:Iu"; // image_get_info
            case 0x00E1: return "5QaIuIsIs:Iu"; // image_draw
            case 0x00E2: return "7QaIuIsIsIuIu:Iu"; // image_draw_scaled
            case 0x00E8: return "1Qa:"; // window_flow_break
            case 0x00E9: return "5QaIsIsIuIu:"; // window_erase_rect
            case 0x00EA: return "6QaIuIsIsIuIu:"; // window_fill_rect
            case 0x00EB: return "2QaIu:"; // window_set_background_color

            // GLK_MODULE_SOUND
            case 0x00F0: return "3Qd<Iu:Qd"; // schannel_iterate
            case 0x00F1: return "2Qd:Iu"; // schannel_get_rock
            case 0x00F2: return "2Iu:Qd"; // schannel_create
            case 0x00F3: return "1Qd:"; // schannel_destroy
            case 0x00F8: return "3QdIu:Iu"; // schannel_play
            case 0x00F9: return "5QdIuIuIu:Iu"; // schannel_play_ext
            case 0x00FA: return "1Qd:"; // schannel_stop
            case 0x00FB: return "2QdIu:"; // schannel_set_volume
            case 0x00FC: return "2IuIu:"; // sound_load_hint

            // GLK_MODULE_SOUND2
            case 0x00F4: return "3IuIu:Qd"; // schannel_create_ext
            case 0x00F7: return "4>+#Qd>+#IuIu:Iu"; // schannel_play_multi
            case 0x00FD: return "4QdIuIuIu:"; // schannel_set_volume_ext
            case 0x00FE: return "1Qd:"; // schannel_pause
            case 0x00FF: return "1Qd:"; // schannel_unpause

            // GLK_MODULE_HYPERLINKS
            case 0x0100: return "1Iu:"; // set_hyperlink
            case 0x0101: return "2QbIu:"; // set_hyperlink_stream
            case 0x0102: return "1Qa:"; // request_hyperlink_event
            case 0x0103: return "1Qa:"; // cancel_hyperlink_event

            // GLK_MODULE_UNICODE
            case 0x0120: return "3&+#IuIu:Iu"; // buffer_to_lower_case_uni
            case 0x0121: return "3&+#IuIu:Iu"; // buffer_to_upper_case_uni
            case 0x0122: return "4&+#IuIuIu:Iu"; // buffer_to_title_case_uni
            case 0x0128: return "1Iu:"; // put_char_uni
            case 0x0129: return "1U:"; // put_string_uni
            case 0x012A: return "1>+#Iu:"; // put_buffer_uni
            case 0x012B: return "2QbIu:"; // put_char_stream_uni
            case 0x012C: return "2QbU:"; // put_string_stream_uni
            case 0x012D: return "2Qb>+#Iu:"; // put_buffer_stream_uni
            case 0x0130: return "2Qb:Is"; // get_char_stream_uni
            case 0x0131: return "3Qb<+#Iu:Iu"; // get_buffer_stream_uni
            case 0x0132: return "3Qb<+#Iu:Iu"; // get_line_stream_uni
            case 0x0138: return "4QcIuIu:Qb"; // stream_open_file_uni
            case 0x0139: return "4&#!IuIuIu:Qb"; // stream_open_memory_uni
            case 0x0140: return "1Qa:"; // request_char_event_uni
            case 0x0141: return "3Qa&+#!IuIu:"; // request_line_event_uni

            // GLK_MODULE_UNICODE_NORM
            case 0x0123: return "3&+#IuIu:Iu"; // buffer_canon_decompose_uni
            case 0x0124: return "3&+#IuIu:Iu"; // buffer_canon_normalize_uni

            // GLK_MODULE_LINE_ECHO
            case 0x0150: return "2QaIu:"; // set_echo_line_event

            // GLK_MODULE_LINE_TERMINATORS
            case 0x0151: return "2Qa>#Iu:"; // set_terminators_line_event

            // GLK_MODULE_DATETIME is not defined by CheapGlk's glk.h, so the date and
            // time functions (0x0160 to 0x016F) have no prototypes here.

            // GLK_MODULE_RESOURCE_STREAM
            case 0x0049: return "3IuIu:Qb"; // stream_open_resource
            case 0x013A: return "3IuIu:Qb"; // stream_open_resource_uni

            default: return null;
        }
    }

    // Helpers for GidispatchCall: C passes the address of an argument slot (for example
    // &arglist[2].uint) for the library to write through; here a one-element array stands
    // in for the slot, and its value is copied back after the call.

    private static Ptr<uint> Cell(uint value) => new([value]);

    private static GlkWindow? Win(GlUniversal u) => (GlkWindow?)u.Opaqueref;
    private static GlkStream? Str(GlUniversal u) => (GlkStream?)u.Opaqueref;
    private static GlkFileRef? Fref(GlUniversal u) => (GlkFileRef?)u.Opaqueref;
    private static GlkSoundChannel? Chan(GlUniversal u) => (GlkSoundChannel?)u.Opaqueref;
    private static Ptr<byte> CArr(GlUniversal u) => (Ptr<byte>)u.Array!;
    private static Ptr<uint> IArr(GlUniversal u) => (Ptr<uint>)u.Array!;

    /// <summary>
    /// <c>gidispatch_call</c>: calls Glk function <paramref name="funcnum"/> with the
    /// arguments in <paramref name="arglist"/>, writing its results back into the list.
    /// </summary>
    internal void GidispatchCall(uint funcnum, uint numargs, GlUniversal[] arglist)
    {
        GlUniversal[] a = arglist;
        switch (funcnum)
        {
            case 0x0001: // exit
                glk.Exit();
                break;
            case 0x0002: // set_interrupt_handler
                // cannot be invoked through dispatch layer
                break;
            case 0x0003: // tick
                glk.Tick();
                break;
            case 0x0004: // gestalt
                a[3].Uint = glk.Gestalt(a[0].Uint, a[1].Uint);
                break;
            case 0x0005: // gestalt_ext
                if (a[2].Ptrflag != 0)
                    a[6].Uint = glk.GestaltExt(a[0].Uint, a[1].Uint, IArr(a[3]), a[4].Uint);
                else
                    a[4].Uint = glk.GestaltExt(a[0].Uint, a[1].Uint, Ptr<uint>.Null, 0);
                break;
            case 0x0020: // window_iterate
                if (a[1].Ptrflag != 0)
                {
                    Ptr<uint> rock = Cell(a[2].Uint);
                    a[4].Opaqueref = glk.WindowIterate(Win(a[0]), rock);
                    a[2].Uint = rock[0];
                }
                else
                {
                    a[3].Opaqueref = glk.WindowIterate(Win(a[0]), Ptr<uint>.Null);
                }
                break;
            case 0x0021: // window_get_rock
                a[2].Uint = glk.WindowGetRock(Win(a[0]));
                break;
            case 0x0022: // window_get_root
                a[1].Opaqueref = glk.WindowGetRoot();
                break;
            case 0x0023: // window_open
                a[6].Opaqueref = glk.WindowOpen(Win(a[0]), a[1].Uint, a[2].Uint, a[3].Uint, a[4].Uint);
                break;
            case 0x0024: // window_close
                if (a[1].Ptrflag != 0)
                {
                    StreamResult dat = new();
                    glk.WindowClose(Win(a[0]), dat);
                    a[2].Uint = dat.ReadCount;
                    a[3].Uint = dat.WriteCount;
                }
                else
                {
                    glk.WindowClose(Win(a[0]), null);
                }
                break;
            case 0x0025: // window_get_size
                {
                    int ix = 1, ix1 = -1, ix2 = -1;
                    Ptr<uint> ptr1, ptr2;
                    if (a[ix].Ptrflag == 0)
                    {
                        ptr1 = Ptr<uint>.Null;
                    }
                    else
                    {
                        ix++;
                        ix1 = ix;
                        ptr1 = Cell(a[ix].Uint);
                    }
                    ix++;
                    if (a[ix].Ptrflag == 0)
                    {
                        ptr2 = Ptr<uint>.Null;
                    }
                    else
                    {
                        ix++;
                        ix2 = ix;
                        ptr2 = Cell(a[ix].Uint);
                    }
                    glk.WindowGetSize(Win(a[0]), ptr1, ptr2);
                    if (ix1 >= 0)
                        a[ix1].Uint = ptr1[0];
                    if (ix2 >= 0)
                        a[ix2].Uint = ptr2[0];
                }
                break;
            case 0x0026: // window_set_arrangement
                glk.WindowSetArrangement(Win(a[0]), a[1].Uint, a[2].Uint, Win(a[3]));
                break;
            case 0x0027: // window_get_arrangement
                {
                    int ix = 1, ix1 = -1, ix2 = -1, ix3 = -1;
                    Ptr<uint> ptr1, ptr2;
                    Ptr<GlkWindow?> ptr3;
                    if (a[ix].Ptrflag == 0)
                    {
                        ptr1 = Ptr<uint>.Null;
                    }
                    else
                    {
                        ix++;
                        ix1 = ix;
                        ptr1 = Cell(a[ix].Uint);
                    }
                    ix++;
                    if (a[ix].Ptrflag == 0)
                    {
                        ptr2 = Ptr<uint>.Null;
                    }
                    else
                    {
                        ix++;
                        ix2 = ix;
                        ptr2 = Cell(a[ix].Uint);
                    }
                    ix++;
                    if (a[ix].Ptrflag == 0)
                    {
                        ptr3 = Ptr<GlkWindow?>.Null;
                    }
                    else
                    {
                        ix++;
                        ix3 = ix;
                        ptr3 = new([Win(a[ix])]);
                    }
                    glk.WindowGetArrangement(Win(a[0]), ptr1, ptr2, ptr3);
                    if (ix1 >= 0)
                        a[ix1].Uint = ptr1[0];
                    if (ix2 >= 0)
                        a[ix2].Uint = ptr2[0];
                    if (ix3 >= 0)
                        a[ix3].Opaqueref = ptr3[0];
                }
                break;
            case 0x0028: // window_get_type
                a[2].Uint = glk.WindowGetType(Win(a[0]));
                break;
            case 0x0029: // window_get_parent
                a[2].Opaqueref = glk.WindowGetParent(Win(a[0]));
                break;
            case 0x002A: // window_clear
                glk.WindowClear(Win(a[0]));
                break;
            case 0x002B: // window_move_cursor
                glk.WindowMoveCursor(Win(a[0]), a[1].Uint, a[2].Uint);
                break;
            case 0x002C: // window_get_stream
                a[2].Opaqueref = glk.WindowGetStream(Win(a[0]));
                break;
            case 0x002D: // window_set_echo_stream
                glk.WindowSetEchoStream(Win(a[0]), Str(a[1]));
                break;
            case 0x002E: // window_get_echo_stream
                a[2].Opaqueref = glk.WindowGetEchoStream(Win(a[0]));
                break;
            case 0x002F: // set_window
                glk.SetWindow(Win(a[0]));
                break;
            case 0x0030: // window_get_sibling
                a[2].Opaqueref = glk.WindowGetSibling(Win(a[0]));
                break;
            case 0x0040: // stream_iterate
                if (a[1].Ptrflag != 0)
                {
                    Ptr<uint> rock = Cell(a[2].Uint);
                    a[4].Opaqueref = glk.StreamIterate(Str(a[0]), rock);
                    a[2].Uint = rock[0];
                }
                else
                {
                    a[3].Opaqueref = glk.StreamIterate(Str(a[0]), Ptr<uint>.Null);
                }
                break;
            case 0x0041: // stream_get_rock
                a[2].Uint = glk.StreamGetRock(Str(a[0]));
                break;
            case 0x0042: // stream_open_file
                a[4].Opaqueref = glk.StreamOpenFile(Fref(a[0]), a[1].Uint, a[2].Uint);
                break;
            case 0x0043: // stream_open_memory
                if (a[0].Ptrflag != 0)
                    a[6].Opaqueref = glk.StreamOpenMemory(CArr(a[1]), a[2].Uint, a[3].Uint, a[4].Uint);
                else
                    a[4].Opaqueref = glk.StreamOpenMemory(Ptr<byte>.Null, 0, a[1].Uint, a[2].Uint);
                break;
            case 0x0044: // stream_close
                if (a[1].Ptrflag != 0)
                {
                    StreamResult dat = new();
                    glk.StreamClose(Str(a[0]), dat);
                    a[2].Uint = dat.ReadCount;
                    a[3].Uint = dat.WriteCount;
                }
                else
                {
                    glk.StreamClose(Str(a[0]), null);
                }
                break;
            case 0x0045: // stream_set_position
                glk.StreamSetPosition(Str(a[0]), a[1].Sint, a[2].Uint);
                break;
            case 0x0046: // stream_get_position
                a[2].Uint = glk.StreamGetPosition(Str(a[0]));
                break;
            case 0x0047: // stream_set_current
                glk.StreamSetCurrent(Str(a[0]));
                break;
            case 0x0048: // stream_get_current
                a[1].Opaqueref = glk.StreamGetCurrent();
                break;
            case 0x0060: // fileref_create_temp
                a[3].Opaqueref = glk.FilerefCreateTemp(a[0].Uint, a[1].Uint);
                break;
            case 0x0061: // fileref_create_by_name
                a[4].Opaqueref = glk.FilerefCreateByName(a[0].Uint, a[1].Charstr, a[2].Uint);
                break;
            case 0x0062: // fileref_create_by_prompt
                a[4].Opaqueref = glk.FilerefCreateByPrompt(a[0].Uint, a[1].Uint, a[2].Uint);
                break;
            case 0x0063: // fileref_destroy
                glk.FilerefDestroy(Fref(a[0]));
                break;
            case 0x0064: // fileref_iterate
                if (a[1].Ptrflag != 0)
                {
                    Ptr<uint> rock = Cell(a[2].Uint);
                    a[4].Opaqueref = glk.FilerefIterate(Fref(a[0]), rock);
                    a[2].Uint = rock[0];
                }
                else
                {
                    a[3].Opaqueref = glk.FilerefIterate(Fref(a[0]), Ptr<uint>.Null);
                }
                break;
            case 0x0065: // fileref_get_rock
                a[2].Uint = glk.FilerefGetRock(Fref(a[0]));
                break;
            case 0x0066: // fileref_delete_file
                glk.FilerefDeleteFile(Fref(a[0]));
                break;
            case 0x0067: // fileref_does_file_exist
                a[2].Uint = glk.FilerefDoesFileExist(Fref(a[0]));
                break;
            case 0x0068: // fileref_create_from_fileref
                a[4].Opaqueref = glk.FilerefCreateFromFileref(a[0].Uint, Fref(a[1]), a[2].Uint);
                break;
            case 0x0080: // put_char
                glk.PutChar(a[0].Uch);
                break;
            case 0x0081: // put_char_stream
                glk.PutCharStream(Str(a[0]), a[1].Uch);
                break;
            case 0x0082: // put_string
                glk.PutString(a[0].Charstr);
                break;
            case 0x0083: // put_string_stream
                glk.PutStringStream(Str(a[0]), a[1].Charstr);
                break;
            case 0x0084: // put_buffer
                if (a[0].Ptrflag != 0)
                    glk.PutBuffer(CArr(a[1]), a[2].Uint);
                else
                    glk.PutBuffer(Ptr<byte>.Null, 0);
                break;
            case 0x0085: // put_buffer_stream
                if (a[1].Ptrflag != 0)
                    glk.PutBufferStream(Str(a[0]), CArr(a[2]), a[3].Uint);
                else
                    glk.PutBufferStream(Str(a[0]), Ptr<byte>.Null, 0);
                break;
            case 0x0086: // set_style
                glk.SetStyle(a[0].Uint);
                break;
            case 0x0087: // set_style_stream
                glk.SetStyleStream(Str(a[0]), a[1].Uint);
                break;
            case 0x0090: // get_char_stream
                a[2].Sint = glk.GetCharStream(Str(a[0]));
                break;
            case 0x0091: // get_line_stream
                if (a[1].Ptrflag != 0)
                    a[5].Uint = glk.GetLineStream(Str(a[0]), CArr(a[2]), a[3].Uint);
                else
                    a[3].Uint = glk.GetLineStream(Str(a[0]), Ptr<byte>.Null, 0);
                break;
            case 0x0092: // get_buffer_stream
                if (a[1].Ptrflag != 0)
                    a[5].Uint = glk.GetBufferStream(Str(a[0]), CArr(a[2]), a[3].Uint);
                else
                    a[3].Uint = glk.GetBufferStream(Str(a[0]), Ptr<byte>.Null, 0);
                break;
            case 0x00A0: // char_to_lower
                a[2].Uch = glk.CharToLower(a[0].Uch);
                break;
            case 0x00A1: // char_to_upper
                a[2].Uch = glk.CharToUpper(a[0].Uch);
                break;
            case 0x00B0: // stylehint_set
                glk.StylehintSet(a[0].Uint, a[1].Uint, a[2].Uint, a[3].Sint);
                break;
            case 0x00B1: // stylehint_clear
                glk.StylehintClear(a[0].Uint, a[1].Uint, a[2].Uint);
                break;
            case 0x00B2: // style_distinguish
                a[4].Uint = glk.StyleDistinguish(Win(a[0]), a[1].Uint, a[2].Uint);
                break;
            case 0x00B3: // style_measure
                if (a[3].Ptrflag != 0)
                {
                    Ptr<uint> result = Cell(a[4].Uint);
                    a[6].Uint = glk.StyleMeasure(Win(a[0]), a[1].Uint, a[2].Uint, result);
                    a[4].Uint = result[0];
                }
                else
                {
                    a[5].Uint = glk.StyleMeasure(Win(a[0]), a[1].Uint, a[2].Uint, Ptr<uint>.Null);
                }
                break;
            case 0x00C0: // select
                if (a[0].Ptrflag != 0)
                {
                    GlkEvent dat = new();
                    glk.Select(dat);
                    a[1].Uint = dat.Type;
                    a[2].Opaqueref = dat.Win;
                    a[3].Uint = dat.Val1;
                    a[4].Uint = dat.Val2;
                }
                else
                {
                    glk.Select(null);
                }
                break;
            case 0x00C1: // select_poll
                if (a[0].Ptrflag != 0)
                {
                    GlkEvent dat = new();
                    glk.SelectPoll(dat);
                    a[1].Uint = dat.Type;
                    a[2].Opaqueref = dat.Win;
                    a[3].Uint = dat.Val1;
                    a[4].Uint = dat.Val2;
                }
                else
                {
                    glk.SelectPoll(null);
                }
                break;
            case 0x00D0: // request_line_event
                if (a[1].Ptrflag != 0)
                    glk.RequestLineEvent(Win(a[0]), CArr(a[2]), a[3].Uint, a[4].Uint);
                else
                    glk.RequestLineEvent(Win(a[0]), Ptr<byte>.Null, 0, a[2].Uint);
                break;
            case 0x00D1: // cancel_line_event
                if (a[1].Ptrflag != 0)
                {
                    GlkEvent dat = new();
                    glk.CancelLineEvent(Win(a[0]), dat);
                    a[2].Uint = dat.Type;
                    a[3].Opaqueref = dat.Win;
                    a[4].Uint = dat.Val1;
                    a[5].Uint = dat.Val2;
                }
                else
                {
                    glk.CancelLineEvent(Win(a[0]), null);
                }
                break;
            case 0x00D2: // request_char_event
                glk.RequestCharEvent(Win(a[0]));
                break;
            case 0x00D3: // cancel_char_event
                glk.CancelCharEvent(Win(a[0]));
                break;
            case 0x00D4: // request_mouse_event
                glk.RequestMouseEvent(Win(a[0]));
                break;
            case 0x00D5: // cancel_mouse_event
                glk.CancelMouseEvent(Win(a[0]));
                break;
            case 0x00D6: // request_timer_events
                glk.RequestTimerEvents(a[0].Uint);
                break;

            // GLK_MODULE_IMAGE
            case 0x00E0: // image_get_info
                {
                    int ix = 1, ix1 = -1, ix2 = -1;
                    Ptr<uint> ptr1, ptr2;
                    if (a[ix].Ptrflag == 0)
                    {
                        ptr1 = Ptr<uint>.Null;
                    }
                    else
                    {
                        ix++;
                        ix1 = ix;
                        ptr1 = Cell(a[ix].Uint);
                    }
                    ix++;
                    if (a[ix].Ptrflag == 0)
                    {
                        ptr2 = Ptr<uint>.Null;
                    }
                    else
                    {
                        ix++;
                        ix2 = ix;
                        ptr2 = Cell(a[ix].Uint);
                    }
                    ix++;
                    ix++;
                    a[ix].Uint = glk.ImageGetInfo(a[0].Uint, ptr1, ptr2);
                    if (ix1 >= 0)
                        a[ix1].Uint = ptr1[0];
                    if (ix2 >= 0)
                        a[ix2].Uint = ptr2[0];
                }
                break;
            case 0x00E1: // image_draw
                a[5].Uint = glk.ImageDraw(Win(a[0]), a[1].Uint, a[2].Sint, a[3].Sint);
                break;
            case 0x00E2: // image_draw_scaled
                a[7].Uint = glk.ImageDrawScaled(Win(a[0]), a[1].Uint, a[2].Sint, a[3].Sint, a[4].Uint, a[5].Uint);
                break;
            case 0x00E8: // window_flow_break
                glk.WindowFlowBreak(Win(a[0]));
                break;
            case 0x00E9: // window_erase_rect
                glk.WindowEraseRect(Win(a[0]), a[1].Sint, a[2].Sint, a[3].Uint, a[4].Uint);
                break;
            case 0x00EA: // window_fill_rect
                glk.WindowFillRect(Win(a[0]), a[1].Uint, a[2].Sint, a[3].Sint, a[4].Uint, a[5].Uint);
                break;
            case 0x00EB: // window_set_background_color
                glk.WindowSetBackgroundColor(Win(a[0]), a[1].Uint);
                break;

            // GLK_MODULE_SOUND
            case 0x00F0: // schannel_iterate
                if (a[1].Ptrflag != 0)
                {
                    Ptr<uint> rock = Cell(a[2].Uint);
                    a[4].Opaqueref = glk.SchannelIterate(Chan(a[0]), rock);
                    a[2].Uint = rock[0];
                }
                else
                {
                    a[3].Opaqueref = glk.SchannelIterate(Chan(a[0]), Ptr<uint>.Null);
                }
                break;
            case 0x00F1: // schannel_get_rock
                a[2].Uint = glk.SchannelGetRock(Chan(a[0]));
                break;
            case 0x00F2: // schannel_create
                a[2].Opaqueref = glk.SchannelCreate(a[0].Uint);
                break;
            case 0x00F3: // schannel_destroy
                glk.SchannelDestroy(Chan(a[0]));
                break;
            case 0x00F8: // schannel_play
                a[3].Uint = glk.SchannelPlay(Chan(a[0]), a[1].Uint);
                break;
            case 0x00F9: // schannel_play_ext
                a[5].Uint = glk.SchannelPlayExt(Chan(a[0]), a[1].Uint, a[2].Uint, a[3].Uint);
                break;
            case 0x00FA: // schannel_stop
                glk.SchannelStop(Chan(a[0]));
                break;
            case 0x00FB: // schannel_set_volume
                glk.SchannelSetVolume(Chan(a[0]), a[1].Uint);
                break;
            case 0x00FC: // sound_load_hint
                glk.SoundLoadHint(a[0].Uint, a[1].Uint);
                break;

            // GLK_MODULE_SOUND2
            case 0x00F4: // schannel_create_ext
                a[3].Opaqueref = glk.SchannelCreateExt(a[0].Uint, a[1].Uint);
                break;
            case 0x00F7: // schannel_play_multi
                if (a[0].Ptrflag != 0 && a[3].Ptrflag != 0)
                    a[8].Uint = glk.SchannelPlayMulti((Ptr<GlkSoundChannel?>)a[1].Array!, a[2].Uint, IArr(a[4]), a[5].Uint, a[6].Uint);
                else if (a[0].Ptrflag != 0)
                    a[6].Uint = glk.SchannelPlayMulti((Ptr<GlkSoundChannel?>)a[1].Array!, a[2].Uint, Ptr<uint>.Null, 0, a[4].Uint);
                else if (a[1].Ptrflag != 0)
                    a[6].Uint = glk.SchannelPlayMulti(Ptr<GlkSoundChannel?>.Null, 0, IArr(a[2]), a[3].Uint, a[4].Uint);
                else
                    a[4].Uint = glk.SchannelPlayMulti(Ptr<GlkSoundChannel?>.Null, 0, Ptr<uint>.Null, 0, a[2].Uint);
                break;
            case 0x00FD: // schannel_set_volume_ext
                glk.SchannelSetVolumeExt(Chan(a[0]), a[1].Uint, a[2].Uint, a[3].Uint);
                break;
            case 0x00FE: // schannel_pause
                glk.SchannelPause(Chan(a[0]));
                break;
            case 0x00FF: // schannel_unpause
                glk.SchannelUnpause(Chan(a[0]));
                break;

            // GLK_MODULE_HYPERLINKS
            case 0x0100: // set_hyperlink
                glk.SetHyperlink(a[0].Uint);
                break;
            case 0x0101: // set_hyperlink_stream
                glk.SetHyperlinkStream(Str(a[0]), a[1].Uint);
                break;
            case 0x0102: // request_hyperlink_event
                glk.RequestHyperlinkEvent(Win(a[0]));
                break;
            case 0x0103: // cancel_hyperlink_event
                glk.CancelHyperlinkEvent(Win(a[0]));
                break;

            // GLK_MODULE_UNICODE
            case 0x0120: // buffer_to_lower_case_uni
                if (a[0].Ptrflag != 0)
                    a[5].Uint = glk.BufferToLowerCaseUni(IArr(a[1]), a[2].Uint, a[3].Uint);
                else
                    a[3].Uint = glk.BufferToLowerCaseUni(Ptr<uint>.Null, 0, a[1].Uint);
                break;
            case 0x0121: // buffer_to_upper_case_uni
                if (a[0].Ptrflag != 0)
                    a[5].Uint = glk.BufferToUpperCaseUni(IArr(a[1]), a[2].Uint, a[3].Uint);
                else
                    a[3].Uint = glk.BufferToUpperCaseUni(Ptr<uint>.Null, 0, a[1].Uint);
                break;
            case 0x0122: // buffer_to_title_case_uni
                if (a[0].Ptrflag != 0)
                    a[6].Uint = glk.BufferToTitleCaseUni(IArr(a[1]), a[2].Uint, a[3].Uint, a[4].Uint);
                else
                    a[4].Uint = glk.BufferToTitleCaseUni(Ptr<uint>.Null, 0, a[1].Uint, a[2].Uint);
                break;
            case 0x0128: // put_char_uni
                glk.PutCharUni(a[0].Uint);
                break;
            case 0x0129: // put_string_uni
                glk.PutStringUni(a[0].Unicharstr);
                break;
            case 0x012A: // put_buffer_uni
                if (a[0].Ptrflag != 0)
                    glk.PutBufferUni(IArr(a[1]), a[2].Uint);
                else
                    glk.PutBufferUni(Ptr<uint>.Null, 0);
                break;
            case 0x012B: // put_char_stream_uni
                glk.PutCharStreamUni(Str(a[0]), a[1].Uint);
                break;
            case 0x012C: // put_string_stream_uni
                glk.PutStringStreamUni(Str(a[0]), a[1].Unicharstr);
                break;
            case 0x012D: // put_buffer_stream_uni
                if (a[1].Ptrflag != 0)
                    glk.PutBufferStreamUni(Str(a[0]), IArr(a[2]), a[3].Uint);
                else
                    glk.PutBufferStreamUni(Str(a[0]), Ptr<uint>.Null, 0);
                break;
            case 0x0130: // get_char_stream_uni
                a[2].Sint = glk.GetCharStreamUni(Str(a[0]));
                break;
            case 0x0131: // get_buffer_stream_uni
                if (a[1].Ptrflag != 0)
                    a[5].Uint = glk.GetBufferStreamUni(Str(a[0]), IArr(a[2]), a[3].Uint);
                else
                    a[3].Uint = glk.GetBufferStreamUni(Str(a[0]), Ptr<uint>.Null, 0);
                break;
            case 0x0132: // get_line_stream_uni
                if (a[1].Ptrflag != 0)
                    a[5].Uint = glk.GetLineStreamUni(Str(a[0]), IArr(a[2]), a[3].Uint);
                else
                    a[3].Uint = glk.GetLineStreamUni(Str(a[0]), Ptr<uint>.Null, 0);
                break;
            case 0x0138: // stream_open_file_uni
                a[4].Opaqueref = glk.StreamOpenFileUni(Fref(a[0]), a[1].Uint, a[2].Uint);
                break;
            case 0x0139: // stream_open_memory_uni
                if (a[0].Ptrflag != 0)
                    a[6].Opaqueref = glk.StreamOpenMemoryUni(IArr(a[1]), a[2].Uint, a[3].Uint, a[4].Uint);
                else
                    a[4].Opaqueref = glk.StreamOpenMemoryUni(Ptr<uint>.Null, 0, a[1].Uint, a[2].Uint);
                break;
            case 0x0140: // request_char_event_uni
                glk.RequestCharEventUni(Win(a[0]));
                break;
            case 0x0141: // request_line_event_uni
                if (a[1].Ptrflag != 0)
                    glk.RequestLineEventUni(Win(a[0]), IArr(a[2]), a[3].Uint, a[4].Uint);
                else
                    glk.RequestLineEventUni(Win(a[0]), Ptr<uint>.Null, 0, a[2].Uint);
                break;

            // GLK_MODULE_UNICODE_NORM
            case 0x0123: // buffer_canon_decompose_uni
                if (a[0].Ptrflag != 0)
                    a[5].Uint = glk.BufferCanonDecomposeUni(IArr(a[1]), a[2].Uint, a[3].Uint);
                else
                    a[3].Uint = glk.BufferCanonDecomposeUni(Ptr<uint>.Null, 0, a[1].Uint);
                break;
            case 0x0124: // buffer_canon_normalize_uni
                if (a[0].Ptrflag != 0)
                    a[5].Uint = glk.BufferCanonNormalizeUni(IArr(a[1]), a[2].Uint, a[3].Uint);
                else
                    a[3].Uint = glk.BufferCanonNormalizeUni(Ptr<uint>.Null, 0, a[1].Uint);
                break;

            // GLK_MODULE_LINE_ECHO
            case 0x0150: // set_echo_line_event
                glk.SetEchoLineEvent(Win(a[0]), a[1].Uint);
                break;

            // GLK_MODULE_LINE_TERMINATORS
            case 0x0151: // set_terminators_line_event
                if (a[1].Ptrflag != 0)
                    glk.SetTerminatorsLineEvent(Win(a[0]), IArr(a[2]), a[3].Uint);
                else
                    glk.SetTerminatorsLineEvent(Win(a[0]), Ptr<uint>.Null, 0);
                break;

            // GLK_MODULE_DATETIME is not defined by CheapGlk's glk.h: no cases here.

            // GLK_MODULE_RESOURCE_STREAM
            case 0x0049: // stream_open_resource
                a[3].Opaqueref = glk.StreamOpenResource(a[0].Uint, a[1].Uint);
                break;
            case 0x013A: // stream_open_resource_uni
                a[3].Opaqueref = glk.StreamOpenResourceUni(a[0].Uint, a[1].Uint);
                break;

            default:
                // do nothing
                break;
        }
    }

    // GI_DISPA_GAME_ID_AVAILABLE

    private Func<Ptr<byte>>? gameIdHook;

    /// <summary>
    /// <c>gidispatch_set_game_id_hook</c>: sets a function for getting a game ID string. The
    /// Glk library may call it when creating files, to put them in a game-specific place.
    /// It returns a null pointer or a zero-terminated string (which the caller copies).
    /// </summary>
    public void GidispatchSetGameIdHook(Func<Ptr<byte>>? hook)
    {
        gameIdHook = hook;
    }

    /// <summary><c>gidispatch_get_game_id</c>: the string may be in a temporary buffer, so copy it.</summary>
    public Ptr<byte> GidispatchGetGameId()
    {
        if (gameIdHook is null)
            return Ptr<byte>.Null;
        return gameIdHook();
    }
}
#pragma warning restore CA1707
