// The sizes of Inform 6's types in the reference build (x86-64 Linux, clang), as C's sizeof
// gives them. They feed the memory accounting (malloced_bytes and the -m report).
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/// <summary>C: <c>sizeof</c> of each type, recorded from the reference build.</summary>
internal static class Sizeof
{
    public const int optionindex_e = 4;
    public const int memory_list = 40;
    public const int brief_location = 16;
    public const int assembly_operand = 16;
    public const int variableinfo = 8;
    public const int verbt = 40;
    public const int actioninfo = 12;
    public const int actionsort = 8;
    public const int classinfo = 12;
    public const int commonpropinfo = 12;
    public const int prop = 516;
    public const int fpropt = 33040;
    public const int objecttz = 28;
    public const int propg = 20;
    public const int fproptg = 160;
    public const int objecttg = 28;
    public const int abbreviation = 20;
    public const int maybe_file_position = 24;
    public const int debug_location = 40;
    public const int debug_locations = 56;
    public const int debug_location_beginning = 32;
    public const int keyword_group = 1296;
    public const int lexeme_data = 72;
    public const int token_data = 32;
    public const int symbolinfo = 48;
    public const int symboldebuginfo = 48;
    public const int arrayinfo = 16;
    public const int labelinfo = 20;
    public const int sequencepointinfo = 44;
    public const int FileId = 24;
    public const int ErrorPosition = 48;
    public const int assembly_instruction = 160;
    public const int expression_tree_node = 52;
    public const int @operator = 48;
    public const int huffbitlist_t = 4;
    public const int huffentity_t = 28;
    public const int int32 = 4;
    public const int uint32 = 4;
    public const int uchar = 1;
    public const int @int = 4;
    public const int @long = 8;
    public const int size_t = 8;
    public const int char_ptr = 8;
    public const int void_ptr = 8;
    public const int fpos_t = 16;
}
