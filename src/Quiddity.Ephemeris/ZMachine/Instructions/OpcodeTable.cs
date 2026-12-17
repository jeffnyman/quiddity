// Derived from Rezrov: src/Rezrov.ZMachine/Instructions/OpcodeTable.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine.Instructions;

/// <summary>
/// Section 14's table of opcodes as code: which opcode an operand count
/// and number name in Versions 3, 5 and 8, and what follows its operands.
/// </summary>
/// <remarks>
/// [zm 14] Every row of the table that exists in Version 5 is here, and
/// [zm 1.2.4] Version 8 has exactly the same opcodes. [zm 14.2] An opcode
/// that does not exist in those versions is illegal, and resolves to null
/// so the decoder can refuse it; the interpreter is meant to halt with a
/// message rather than guess.
/// </remarks>
public static class OpcodeTable
{
    /// <summary>
    /// The two VAR opcodes that carry a second byte of operand types.
    /// </summary>
    /// <remarks>
    /// [zm 4.4.3.1] call_vs2 and call_vn2, numbers 12 and 26, are the
    /// only instructions that can have more than four operands.
    /// </remarks>
    public static bool HasSecondTypesByte(OperandCount count, int number) =>
        count == OperandCount.Var && number is 12 or 26;

    /// <summary>
    /// Finds the opcode for an operand count and number, or null if there
    /// is no such opcode in the version.
    /// </summary>
    public static OpcodeInfo? Resolve(InstructionForm form, OperandCount count, int number,
        ZMachineVersion version = ZMachineVersion.V5)
    {
        var early = version == ZMachineVersion.V3;
        if (form == InstructionForm.ExtendedForm)
        {
            return early ? null : Extended(number);
        }

        return count switch
        {
            OperandCount.TwoOp => TwoOp(number, early),
            OperandCount.OneOp => OneOp(number, early),
            OperandCount.ZeroOp => ZeroOp(number, early),
            OperandCount.Var => Var(number, early),
            _ => null,
        };
    }

    // An opcode that [zm 14] does not exist before Version 4 or 5.
    private static OpcodeInfo? Later(bool early, OpcodeInfo info) => early ? null : info;

    private static OpcodeInfo? TwoOp(int number, bool early) => number switch
    {
        // [zm 14] The remarks say 2OP:0 was possibly meant for breakpoints
        // and was never nop, so it stays illegal.
        1 => new(Opcode.Je, "je", Branch: true),
        2 => new(Opcode.Jl, "jl", Branch: true),
        3 => new(Opcode.Jg, "jg", Branch: true),
        4 => new(Opcode.DecChk, "dec_chk", Branch: true),
        5 => new(Opcode.IncChk, "inc_chk", Branch: true),
        6 => new(Opcode.Jin, "jin", Branch: true),
        7 => new(Opcode.Test, "test", Branch: true),
        8 => new(Opcode.Or, "or", Store: true),
        9 => new(Opcode.And, "and", Store: true),
        10 => new(Opcode.TestAttr, "test_attr", Branch: true),
        11 => new(Opcode.SetAttr, "set_attr"),
        12 => new(Opcode.ClearAttr, "clear_attr"),
        13 => new(Opcode.Store, "store"),
        14 => new(Opcode.InsertObj, "insert_obj"),
        15 => new(Opcode.Loadw, "loadw", Store: true),
        16 => new(Opcode.Loadb, "loadb", Store: true),
        17 => new(Opcode.GetProp, "get_prop", Store: true),
        18 => new(Opcode.GetPropAddr, "get_prop_addr", Store: true),
        19 => new(Opcode.GetNextProp, "get_next_prop", Store: true),
        20 => new(Opcode.Add, "add", Store: true),
        21 => new(Opcode.Sub, "sub", Store: true),
        22 => new(Opcode.Mul, "mul", Store: true),
        23 => new(Opcode.Div, "div", Store: true),
        24 => new(Opcode.Mod, "mod", Store: true),
        // [zm 14] From Version 4 or 5, and illegal in Version 3.
        25 => Later(early, new(Opcode.Call2s, "call_2s", Store: true)),
        26 => Later(early, new(Opcode.Call2n, "call_2n")),
        27 => Later(early, new(Opcode.SetColour, "set_colour")),
        28 => Later(early, new(Opcode.Throw, "throw")),
        _ => null,
    };

    private static OpcodeInfo? OneOp(int number, bool early) => number switch
    {
        0 => new(Opcode.Jz, "jz", Branch: true),
        1 => new(Opcode.GetSibling, "get_sibling", Store: true, Branch: true),
        2 => new(Opcode.GetChild, "get_child", Store: true, Branch: true),
        3 => new(Opcode.GetParent, "get_parent", Store: true),
        4 => new(Opcode.GetPropLen, "get_prop_len", Store: true),
        5 => new(Opcode.Inc, "inc"),
        6 => new(Opcode.Dec, "dec"),
        7 => new(Opcode.PrintAddr, "print_addr"),
        8 => Later(early, new(Opcode.Call1s, "call_1s", Store: true)),
        9 => new(Opcode.RemoveObj, "remove_obj"),
        10 => new(Opcode.PrintObj, "print_obj"),
        11 => new(Opcode.Ret, "ret"),

        // [zm op:jump] Not a branch instruction: its operand is a signed
        // offset, so there is no branch data to read.
        12 => new(Opcode.Jump, "jump"),
        13 => new(Opcode.PrintPaddr, "print_paddr"),
        14 => new(Opcode.Load, "load", Store: true),

        // [zm 14] 1OP:15 is not, which stores, through Version 4, and
        // call_1n, which does not, from Version 5.
        15 => early ? new(Opcode.Not, "not", Store: true) : new(Opcode.Call1n, "call_1n"),
        _ => null,
    };

    private static OpcodeInfo? ZeroOp(int number, bool early) => number switch
    {
        0 => new(Opcode.Rtrue, "rtrue"),
        1 => new(Opcode.Rfalse, "rfalse"),
        2 => new(Opcode.Print, "print", Text: true),
        3 => new(Opcode.PrintRet, "print_ret", Text: true),
        4 => new(Opcode.Nop, "nop"),

        // [zm 14] save and restore branch in Version 3, and are illegal
        // from Version 5, where EXT:0 and EXT:1 replace them.
        5 => early ? new(Opcode.Save, "save", Branch: true) : null,
        6 => early ? new(Opcode.Restore, "restore", Branch: true) : null,
        7 => new(Opcode.Restart, "restart"),
        8 => new(Opcode.RetPopped, "ret_popped"),

        // [zm 14] 0OP:9 is pop through Version 4 and catch, which
        // stores, from Version 5.
        9 => early ? new(Opcode.Pop, "pop") : new(Opcode.Catch, "catch", Store: true),
        10 => new(Opcode.Quit, "quit"),
        11 => new(Opcode.NewLine, "new_line"),

        // [zm op:show_status] Version 3 only in theory, but Version 5
        // Release 23 of Wishbringer contains it by accident and the
        // standard asks for a nop there, so it decodes, and does nothing.
        12 => new(Opcode.ShowStatus, "show_status"),
        13 => new(Opcode.Verify, "verify", Branch: true),

        // [zm 14] 0OP:14 is the first byte of an extended opcode, which
        // the decoder handles by form before it gets here.
        15 => Later(early, new(Opcode.Piracy, "piracy", Branch: true)),
        _ => null,
    };

    private static OpcodeInfo? Var(int number, bool early) => number switch
    {
        // [zm 14] The same opcode, named call through Version 3 and
        // call_vs from Version 4.
        0 => early ? new(Opcode.CallVs, "call", Store: true) : new(Opcode.CallVs, "call_vs", Store: true),
        1 => new(Opcode.Storew, "storew"),
        2 => new(Opcode.Storeb, "storeb"),
        3 => new(Opcode.PutProp, "put_prop"),

        // [zm 14] sread through Version 4, and aread, which stores the
        // terminating character, from Version 5.
        4 => early ? new(Opcode.Sread, "sread") : new(Opcode.Aread, "aread", Store: true),
        5 => new(Opcode.PrintChar, "print_char"),
        6 => new(Opcode.PrintNum, "print_num"),
        7 => new(Opcode.Random, "random", Store: true),
        8 => new(Opcode.Push, "push"),

        // [zm 14] pull names its variable as an operand through Version
        // 5, and stores only in Version 6.
        9 => new(Opcode.Pull, "pull"),
        10 => new(Opcode.SplitWindow, "split_window"),
        11 => new(Opcode.SetWindow, "set_window"),
        // [zm 14] VAR:12 to 18 and 22 on are from Version 4 or 5.
        12 => Later(early, new(Opcode.CallVs2, "call_vs2", Store: true)),
        13 => Later(early, new(Opcode.EraseWindow, "erase_window")),
        14 => Later(early, new(Opcode.EraseLine, "erase_line")),
        15 => Later(early, new(Opcode.SetCursor, "set_cursor")),
        16 => Later(early, new(Opcode.GetCursor, "get_cursor")),
        17 => Later(early, new(Opcode.SetTextStyle, "set_text_style")),
        18 => Later(early, new(Opcode.BufferMode, "buffer_mode")),
        19 => new(Opcode.OutputStream, "output_stream"),
        20 => new(Opcode.InputStream, "input_stream"),
        21 => new(Opcode.SoundEffect, "sound_effect"),
        22 => Later(early, new(Opcode.ReadChar, "read_char", Store: true)),
        23 => Later(early, new(Opcode.ScanTable, "scan_table", Store: true, Branch: true)),
        24 => Later(early, new(Opcode.Not, "not", Store: true)),
        25 => Later(early, new(Opcode.CallVn, "call_vn")),
        26 => Later(early, new(Opcode.CallVn2, "call_vn2")),
        27 => Later(early, new(Opcode.Tokenise, "tokenise")),
        28 => Later(early, new(Opcode.EncodeText, "encode_text")),
        29 => Later(early, new(Opcode.CopyTable, "copy_table")),
        30 => Later(early, new(Opcode.PrintTable, "print_table")),
        31 => Later(early, new(Opcode.CheckArgCount, "check_arg_count", Branch: true)),
        _ => null,
    };

    // Extended opcodes, which [zm 14] exist from Version 5. Numbers 5 to
    // 8 and 16 to 29 are Version 6's alone, and illegal here.
    private static OpcodeInfo? Extended(int number) => number switch
    {
        0 => new(Opcode.Save, "save", Store: true),
        1 => new(Opcode.Restore, "restore", Store: true),
        2 => new(Opcode.LogShift, "log_shift", Store: true),
        3 => new(Opcode.ArtShift, "art_shift", Store: true),
        4 => new(Opcode.SetFont, "set_font", Store: true),
        9 => new(Opcode.SaveUndo, "save_undo", Store: true),
        10 => new(Opcode.RestoreUndo, "restore_undo", Store: true),
        11 => new(Opcode.PrintUnicode, "print_unicode"),
        12 => new(Opcode.CheckUnicode, "check_unicode", Store: true),
        13 => new(Opcode.SetTrueColour, "set_true_colour"),

        // [zm 14.2.2] EXT:14 and EXT:15 are reserved.

        // [zm 14.2.1] EXT:30 and up are to be ignored rather than treated
        // as errors. Nothing says whether they store or branch, so they
        // are decoded as if they do neither.
        >= 30 and <= 255 => new(Opcode.Unknown, $"ext_{number}"),
        _ => null,
    };
}
