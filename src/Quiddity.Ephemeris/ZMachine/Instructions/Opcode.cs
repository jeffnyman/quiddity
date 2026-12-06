// Derived from Rezrov: src/Rezrov.ZMachine/Instructions/Opcode.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine.Instructions;

/// <summary>
/// Every opcode the Z-machine has, by its Inform name.
/// </summary>
/// <remarks>
/// [zm 14] The table lists 119 opcodes. An opcode is identified by its
/// operand count and number, and a few numbers mean different opcodes in
/// different versions. Only the opcodes of Versions 5 and 8 are here:
/// those of earlier versions whose numbers were taken over (sread, pop,
/// 1OP not, and the 0OP save and restore) and the Version 6 opcodes of
/// the windowed screen, pictures, menus, the mouse, and user stacks are
/// left out, and [zm 14.2] decode as illegal.
///
/// The names follow the standard exactly, including the British spelling
/// in set_colour and set_true_colour, so that a reader can find each one
/// in section 15 without translation.
///
/// <see cref="Unknown"/> is for [zm 14.2.1] extended opcodes from EXT:30
/// upward, which an interpreter is to ignore rather than reject.
/// </remarks>
public enum Opcode
{
    Unknown,

    // 2OP
    Je,
    Jl,
    Jg,
    DecChk,
    IncChk,
    Jin,
    Test,
    Or,
    And,
    TestAttr,
    SetAttr,
    ClearAttr,
    Store,
    InsertObj,
    Loadw,
    Loadb,
    GetProp,
    GetPropAddr,
    GetNextProp,
    Add,
    Sub,
    Mul,
    Div,
    Mod,
    Call2s,
    Call2n,
    SetColour,
    Throw,

    // 1OP
    Jz,
    GetSibling,
    GetChild,
    GetParent,
    GetPropLen,
    Inc,
    Dec,
    PrintAddr,
    Call1s,
    RemoveObj,
    PrintObj,
    Ret,
    Jump,
    PrintPaddr,
    Load,
    Not,
    Call1n,

    // 0OP
    Rtrue,
    Rfalse,
    Print,
    PrintRet,
    Nop,
    Save,
    Restore,
    Restart,
    RetPopped,
    Catch,
    Quit,
    NewLine,
    ShowStatus,
    Verify,
    Piracy,

    // VAR
    CallVs,
    Storew,
    Storeb,
    PutProp,
    Aread,
    PrintChar,
    PrintNum,
    Random,
    Push,
    Pull,
    SplitWindow,
    SetWindow,
    CallVs2,
    EraseWindow,
    EraseLine,
    SetCursor,
    GetCursor,
    SetTextStyle,
    BufferMode,
    OutputStream,
    InputStream,
    SoundEffect,
    ReadChar,
    ScanTable,
    CallVn,
    CallVn2,
    Tokenise,
    EncodeText,
    CopyTable,
    PrintTable,
    CheckArgCount,

    // EXT
    LogShift,
    ArtShift,
    SetFont,
    SaveUndo,
    RestoreUndo,
    PrintUnicode,
    CheckUnicode,
    SetTrueColour,
}
