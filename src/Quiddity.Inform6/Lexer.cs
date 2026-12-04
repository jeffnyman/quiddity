// Ported from Inform 6.45: lexer.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    // "lexer" : Lexical analyser

    /// <summary>C: <c>int total_source_line_count</c>: number of source lines so far</summary>
    internal int TotalSourceLineCount;

    /// <summary>C: <c>int no_hash_printed_yet</c>: have not yet printed the first #</summary>
    internal int NoHashPrintedYet;

    /// <summary>C: <c>int hash_printed_since_newline</c>: a hash has been printed since the most recent new-line</summary>
    internal int HashPrintedSinceNewline;

    /// <summary>
    /// C: <c>int dont_enter_into_symbol_table</c>: return names as text (with token type
    /// UQ_TT) and not as entries in the symbol table, when TRUE. If -2, only the keyword
    /// table is searched.
    /// </summary>
    internal int DontEnterIntoSymbolTable;

    /// <summary>C: <c>int return_sp_as_variable</c>: when TRUE, the word "sp" denotes the stack pointer variable</summary>
    internal int ReturnSpAsVariable;

    /// <summary>C: <c>int next_token_begins_syntax_line</c>: when TRUE, start a new syntax line where the next token appears</summary>
    internal int NextTokenBeginsSyntaxLine;

    /// <summary>C: <c>int32 last_mapped_line</c>: last syntax line reported to debugging file</summary>
    internal int LastMappedLine;

    // The lexer's output is a sequence of tokens. Instead of providing lookahead,
    // the lexer has a system where tokens can be read in and then "put back again".
    // These three variables are set to the current token on a call to
    // get_next_token() (but are not changed by a call to put_token_back()).

    /// <summary>C: <c>int token_type</c></summary>
    internal int TokenType;

    /// <summary>C: <c>int32 token_value</c></summary>
    internal int TokenValue;

    /// <summary>
    /// C: <c>char * token_text</c>: points into the writable lexeme text buffer of the
    /// token (a lextext), as upstream's does.
    /// </summary>
    internal CStr TokenText;

    // The head and tail of a singly linked list of the regions of lexical blocks
    // read; vertices are deleted off the front once no longer referenced by
    // pending debug information records.

    /// <summary>C: <c>static debug_locations * first_token_locations</c></summary>
    internal DebugLocations? FirstTokenLocations;

    /// <summary>C: <c>static debug_locations * last_token_location</c></summary>
    internal DebugLocations LastTokenLocation = null!;

    /// <summary>C: <c>get_token_location</c></summary>
    internal DebugLocation GetTokenLocation()
    {
        DebugLocation result;
        ref var location = ref LastTokenLocation.Location;
        result.FileIndex = location.FileIndex;
        result.BeginningByteIndex = location.EndByteIndex;
        result.EndByteIndex = location.EndByteIndex;
        result.BeginningLineNumber = location.EndLineNumber;
        result.EndLineNumber = location.EndLineNumber;
        result.BeginningCharacterNumber = location.EndCharacterNumber;
        result.EndCharacterNumber = location.EndCharacterNumber;
        result.OrigFileIndex = location.OrigFileIndex;
        result.OrigBegLineNumber = location.OrigBegLineNumber;
        result.OrigBegCharNumber = location.OrigBegCharNumber;
        return result;
    }

    /// <summary>C: <c>get_token_locations</c> (a structure returned by value: a new object)</summary>
    internal DebugLocations GetTokenLocations() => new()
    {
        Location = GetTokenLocation(),
        Next = null,
        ReferenceCount = 0,
    };

    /// <summary>C: <c>static set_token_location</c></summary>
    internal void SetTokenLocation(DebugLocation location)
    {
        if (location.FileIndex == LastTokenLocation.Location.FileIndex)
        {
            LastTokenLocation.Location.EndByteIndex = location.EndByteIndex;
            LastTokenLocation.Location.EndLineNumber = location.EndLineNumber;
            LastTokenLocation.Location.EndCharacterNumber = location.EndCharacterNumber;
            LastTokenLocation.Location.OrigFileIndex = location.OrigFileIndex;
            LastTokenLocation.Location.OrigBegLineNumber = location.OrigBegLineNumber;
            LastTokenLocation.Location.OrigBegCharNumber = location.OrigBegCharNumber;
        }
        else
        {
            var successor = MallocOne<DebugLocations>(Sizeof.debug_locations, "debug locations of recent tokens");
            successor.Location = location;
            successor.Next = null;
            successor.ReferenceCount = 0;
            LastTokenLocation.Next = successor;
            LastTokenLocation = successor;
        }
    }

    /// <summary>C: <c>get_token_location_beginning</c></summary>
    internal DebugLocationBeginning GetTokenLocationBeginning()
    {
        DebugLocationBeginning result;
        ++LastTokenLocation.ReferenceCount;
        result.Head = LastTokenLocation;
        result.BeginningByteIndex = LastTokenLocation.Location.EndByteIndex;
        result.BeginningLineNumber = LastTokenLocation.Location.EndLineNumber;
        result.BeginningCharacterNumber = LastTokenLocation.Location.EndCharacterNumber;
        result.OrigFileIndex = LastTokenLocation.Location.OrigFileIndex;
        result.OrigBegLineNumber = LastTokenLocation.Location.OrigBegLineNumber;
        result.OrigBegCharNumber = LastTokenLocation.Location.OrigBegCharNumber;
        return result;
    }

    /// <summary>C: <c>static cleanup_token_locations</c></summary>
    internal void CleanupTokenLocations(ref DebugLocationBeginning beginning) => CleanupTokenLocations(beginning, true);

    /// <summary>C: <c>static cleanup_token_locations</c>, with <paramref name="hasBeginning"/> false for a null argument.</summary>
    private void CleanupTokenLocations(DebugLocationBeginning beginning, bool hasBeginning)
    {
        if (FirstTokenLocations is not null)
        {
            while (FirstTokenLocations is not null && FirstTokenLocations.ReferenceCount == 0)
            {
                DebugLocations? moribund = FirstTokenLocations;
                FirstTokenLocations = moribund.Next;
                var freed = moribund;
                FreeOne(ref moribund, "debug locations of recent tokens");
                if (hasBeginning && (beginning.Head == freed || FirstTokenLocations is null))
                {
                    CompilerError("Records needed by a debug_location_beginning are no longer allocated, perhaps because of an invalid reuse of this or an earlier beginning");
                }
            }
        }
        else
        {
            if (hasBeginning)
                CompilerError("Attempt to use a debug_location_beginning when no token locations are defined");
            else
                CompilerError("Attempt to clean up token locations when no token locations are defined");
        }
    }

    /// <summary>C: <c>discard_token_location</c></summary>
    internal void DiscardTokenLocation(DebugLocationBeginning beginning) => --beginning.Head!.ReferenceCount;

    /// <summary>C: <c>get_token_location_end</c> (a structure returned by value: a new object)</summary>
    internal DebugLocations GetTokenLocationEnd(DebugLocationBeginning beginning)
    {
        var result = new DebugLocations();
        CleanupTokenLocations(beginning, true);
        --beginning.Head!.ReferenceCount;
        // Sometimes we know what we'll read before we switch to the lexical block
        // where we'll read it. In such cases the beginning will be placed in the prior
        // block and last exactly zero bytes there. It's misleading to include such
        // ranges, so we gobble them.
        if (beginning.Head.Location.EndByteIndex == beginning.BeginningByteIndex && beginning.Head.Next is not null)
        {
            beginning.Head = beginning.Head.Next;
            result.Location = beginning.Head.Location;
            result.Location.BeginningByteIndex = 0;
            result.Location.BeginningLineNumber = 1;
            result.Location.BeginningCharacterNumber = 1;
        }
        else
        {
            result.Location = beginning.Head.Location;
            result.Location.BeginningByteIndex = beginning.BeginningByteIndex;
            result.Location.BeginningLineNumber = beginning.BeginningLineNumber;
            result.Location.BeginningCharacterNumber = beginning.BeginningCharacterNumber;
        }

        result.Location.OrigFileIndex = beginning.OrigFileIndex;
        result.Location.OrigBegLineNumber = beginning.OrigBegLineNumber;
        result.Location.OrigBegCharNumber = beginning.OrigBegCharNumber;

        result.Next = beginning.Head.Next;
        result.ReferenceCount = 0;
        return result;
    }

    // In order to be able to put tokens back efficiently, the lexer stores tokens in
    // a "circle": circle_position ranges between 0 and CIRCLE_SIZE-1. Along with each
    // token, we also store the lexical context it was translated under.

    private const int CIRCLE_SIZE = 6;

    /// <summary>C: <c>static int circle_position</c></summary>
    internal int CirclePosition;

    /// <summary>C: <c>static lexeme_data circle[CIRCLE_SIZE]</c></summary>
    internal LexemeData[] Circle = new LexemeData[6];

    // The text of lexemes is kept until the end of the statement (or, for top-level
    // directives, until the end of the directive), when release_token_texts() is
    // called to start over.

    /// <summary>C: <c>static lextext * lextexts</c>: allocated to no_lextexts</summary>
    internal Lextext[] Lextexts = null!;

    /// <summary>C: <c>static memory_list lextexts_memlist</c></summary>
    internal MemoryList LextextsMemlist = new();

    /// <summary>C: <c>static int no_lextexts</c></summary>
    internal int NoLextexts;

    /// <summary>C: <c>static int cur_lextexts</c>: number of lextexts in current use</summary>
    internal int CurLextexts;

    /// <summary>C: <c>static int lex_index</c>: index of lextext being written to</summary>
    internal int LexIndex;

    /// <summary>C: <c>static int lex_pos</c>: current write position in that lextext</summary>
    internal int LexPos;

    // sizeof of the types local to lexer.c, in the reference build.
    private const int SizeofLextext = 16, SizeofSourcefile = 88;

    // The lexer itself needs up to 3 characters of lookahead. Past the end of the
    // stream, we fill in zeros.

    private const int LOOKAHEAD_SIZE = 3;

    /// <summary>C: <c>static int current</c>: the latest character read</summary>
    internal int Current;

    /// <summary>C: <c>static int lookahead</c>: the characters following it (zero means end-of-stream)</summary>
    internal int Lookahead;

    /// <summary>C: <c>static int lookahead2</c></summary>
    internal int Lookahead2;

    /// <summary>C: <c>static int lookahead3</c></summary>
    internal int Lookahead3;

    /// <summary>C: <c>static int pipeline_made</c>: whether the pipeline of characters has been constructed yet (this pass)</summary>
    internal int PipelineMade;

    /// <summary>C: <c>static int (* get_next_char)(void)</c>: the routine reading the stream of characters; end of stream is zero</summary>
    internal Func<int> GetNextChar = null!;

    /// <summary>C: <c>static char * source_to_analyse</c>: NULL for "load from source files", else a string of Inform code</summary>
    internal CStr SourceToAnalyse;

    /// <summary>C: <c>static int tokens_put_back</c>: count of backward moves made from the last-read token</summary>
    internal int TokensPutBack;

    /// <summary>
    /// C: <c>describe_token_triple</c>. Called for both token_data and lexeme_data structs:
    /// prints a description of the text, value and type.
    /// </summary>
    internal void DescribeTokenTriple(CStr text, int value, int type)
    {
        Printf("{ ");

        switch (type)
        {
            // The following token types occur in lexer output:
            case SYMBOL_TT: Printf("symbol "); DescribeSymbol(value); break;
            case NUMBER_TT: Printf("literal number %d", value); break;
            case DQ_TT: Printf("string \"%s\"", text); break;
            case SQ_TT: Printf("string '%s'", text); break;
            case UQ_TT: Printf("barestring %s", text); break;
            case SEP_TT: Printf("separator '%s'", text); break;
            case EOF_TT: Printf("end of file"); break;

            case STATEMENT_TT: Printf("statement name '%s'", text); break;
            case SEGMENT_MARKER_TT: Printf("object segment marker '%s'", text); break;
            case DIRECTIVE_TT: Printf("directive name '%s'", text); break;
            case CND_TT: Printf("textual conditional '%s'", text); break;
            case OPCODE_NAME_TT: Printf("opcode name '%s'", text); break;
            case SYSFUN_TT: Printf("built-in function name '%s'", text); break;
            case LOCAL_VARIABLE_TT: Printf("local variable name '%s'", text); break;
            case MISC_KEYWORD_TT: Printf("statement keyword '%s'", text); break;
            case DIR_KEYWORD_TT: Printf("directive keyword '%s'", text); break;
            case TRACE_KEYWORD_TT: Printf("'trace' keyword '%s'", text); break;
            case SYSTEM_CONSTANT_TT: Printf("system constant name '%s'", text); break;

            // The remaining are etoken types, not set by the lexer
            case OP_TT: Printf("operator '%s'", Operators[value].Description); break;
            case ENDEXP_TT: Printf("end of expression"); break;
            case SUBOPEN_TT: Printf("open bracket"); break;
            case SUBCLOSE_TT: Printf("close bracket"); break;
            case LARGE_NUMBER_TT: Printf("large number: '%s'=%d", text, value); break;
            case SMALL_NUMBER_TT: Printf("small number: '%s'=%d", text, value); break;
            case VARIABLE_TT: Printf("variable '%s'=%d", text, value); break;
            case DICTWORD_TT: Printf("dictionary word '%s'", text); break;
            case ACTION_TT: Printf("action name '%s'", text); break;

            default:
                Printf("** unknown token type %d, text='%s', value=%d **", type, text, value);
                break;
        }
        Printf(" }");
    }

    // All but one of the Inform keywords (most of them opcode names used only by the
    // assembler). (The one left over is "sp", a keyword used in assembly language
    // only.) A "keyword group" is a set of keywords to be searched for. If a match is
    // made on an identifier, the token type becomes that given in the KG and the
    // token value is its index in the KG. The keyword ordering must correspond with
    // the appropriate #define's in "header.h".

    /// <summary>C: <c>#define MAX_KEYWORDS</c>: must exceed the total number of keywords across all groups</summary>
    private const int MAX_KEYWORDS = 500;

    /// <summary>A keyword group initialized as upstream's are: the keywords, then an empty string.</summary>
    private static KeywordGroup MakeKeywordGroup(int changeTokenType, int enabled, int caseSensitive, params string[] keywords)
    {
        var kg = new KeywordGroup { ChangeTokenType = changeTokenType, Enabled = enabled, CaseSensitive = caseSensitive };
        for (var i = 0; i < keywords.Length; i++) kg.Keywords[i] = keywords[i];
        kg.Keywords[keywords.Length] = "";
        return kg;
    }

    private static CStr[] KeywordList(params string[] keywords)
    {
        var list = new CStr[keywords.Length + 1];
        for (var i = 0; i < keywords.Length; i++) list[i] = keywords[i];
        list[keywords.Length] = "";
        return list;
    }

    /// <summary>C: <c>keyword_group opcode_names</c>: the values are filled in when we know which opcode set to use</summary>
    internal KeywordGroup OpcodeNames = MakeKeywordGroup(OPCODE_NAME_TT, FALSE, TRUE);

    /// <summary>C: <c>static char *opcode_list_z[]</c></summary>
    internal CStr[] OpcodeListZ = KeywordList(
        "je", "jl", "jg", "dec_chk", "inc_chk", "jin", "test", "or", "and",
        "test_attr", "set_attr", "clear_attr", "store", "insert_obj", "loadw",
        "loadb", "get_prop", "get_prop_addr", "get_next_prop", "add", "sub",
        "mul", "div", "mod", "call", "storew", "storeb", "put_prop", "sread",
        "print_char", "print_num", "random", "push", "pull", "split_window",
        "set_window", "output_stream", "input_stream", "sound_effect", "jz",
        "get_sibling", "get_child", "get_parent", "get_prop_len", "inc", "dec",
        "print_addr", "remove_obj", "print_obj", "ret", "jump", "print_paddr",
        "load", "not", "rtrue", "rfalse", "print", "print_ret", "nop", "save",
        "restore", "restart", "ret_popped", "pop", "quit", "new_line",
        "show_status", "verify", "call_2s", "call_vs", "aread", "call_vs2",
        "erase_window", "erase_line", "set_cursor", "get_cursor",
        "set_text_style", "buffer_mode", "read_char", "scan_table", "call_1s",
        "call_2n", "set_colour", "throw", "call_vn", "call_vn2", "tokenise",
        "encode_text", "copy_table", "print_table", "check_arg_count", "call_1n",
        "catch", "piracy", "log_shift", "art_shift", "set_font", "save_undo",
        "restore_undo", "draw_picture", "picture_data", "erase_picture",
        "set_margins", "move_window", "window_size", "window_style",
        "get_wind_prop", "scroll_window", "pop_stack", "read_mouse",
        "mouse_window", "push_stack", "put_wind_prop", "print_form",
        "make_menu", "picture_table", "print_unicode", "check_unicode",
        "set_true_colour", "buffer_screen");

    /// <summary>C: <c>static char *opcode_list_g[]</c></summary>
    internal CStr[] OpcodeListG = KeywordList(
        "nop", "add", "sub", "mul", "div", "mod", "neg", "bitand", "bitor",
        "bitxor", "bitnot", "shiftl", "sshiftr", "ushiftr", "jump", "jz",
        "jnz", "jeq", "jne", "jlt", "jge", "jgt", "jle",
        "jltu", "jgeu", "jgtu", "jleu",
        "call", "return",
        "catch", "throw", "tailcall",
        "copy", "copys", "copyb", "sexs", "sexb", "aload",
        "aloads", "aloadb", "aloadbit", "astore", "astores", "astoreb",
        "astorebit", "stkcount", "stkpeek", "stkswap", "stkroll", "stkcopy",
        "streamchar", "streamnum", "streamstr",
        "gestalt", "debugtrap", "getmemsize", "setmemsize", "jumpabs",
        "random", "setrandom", "quit", "verify",
        "restart", "save", "restore", "saveundo", "restoreundo", "protect",
        "glk", "getstringtbl", "setstringtbl", "getiosys", "setiosys",
        "linearsearch", "binarysearch", "linkedsearch",
        "callf", "callfi", "callfii", "callfiii",
        "streamunichar",
        "mzero", "mcopy", "malloc", "mfree",
        "accelfunc", "accelparam",
        "hasundo", "discardundo",
        "numtof", "ftonumz", "ftonumn", "ceil", "floor",
        "fadd", "fsub", "fmul", "fdiv", "fmod",
        "sqrt", "exp", "log", "pow",
        "sin", "cos", "tan", "asin", "acos", "atan", "atan2",
        "jfeq", "jfne", "jflt", "jfle", "jfgt", "jfge", "jisnan", "jisinf",
        "numtod", "dtonumz", "dtonumn", "ftod", "dtof", "dceil", "dfloor",
        "dadd", "dsub", "dmul", "ddiv", "dmodr", "dmodq",
        "dsqrt", "dexp", "dlog", "dpow",
        "dsin", "dcos", "dtan", "dasin", "dacos", "datan", "datan2",
        "jdeq", "jdne", "jdlt", "jdle", "jdgt", "jdge", "jdisnan", "jdisinf");

    /// <summary>C: <c>keyword_group opcode_macros</c></summary>
    internal KeywordGroup OpcodeMacros = MakeKeywordGroup(OPCODE_MACRO_TT, FALSE, TRUE);

    /// <summary>C: <c>static char *opmacro_list_z[]</c></summary>
    internal CStr[] OpmacroListZ = KeywordList();

    /// <summary>C: <c>static char *opmacro_list_g[]</c></summary>
    internal CStr[] OpmacroListG = KeywordList("pull", "push", "dload", "dstore");

    /// <summary>C: <c>keyword_group directives</c></summary>
    internal KeywordGroup Directives = MakeKeywordGroup(DIRECTIVE_TT, FALSE, FALSE,
        "abbreviate", "array", "attribute", "class", "constant",
        "default", "dictionary", "end", "endif", "extend", "fake_action",
        "global", "ifdef", "ifndef", "ifnot", "ifv3", "ifv5", "iftrue",
        "iffalse", "import", "include", "link", "lowstring", "message",
        "nearby", "object", "origsource", "property", "release", "replace",
        "serial", "switches", "statusline", "stub", "system_file", "trace",
        "undef", "verb", "version", "zcharacter");

    /// <summary>C: <c>keyword_group trace_keywords</c></summary>
    internal KeywordGroup TraceKeywords = MakeKeywordGroup(TRACE_KEYWORD_TT, FALSE, TRUE,
        "dictionary", "symbols", "objects", "verbs",
        "assembly", "expressions", "lines", "tokens", "linker",
        "on", "off");

    /// <summary>C: <c>keyword_group segment_markers</c></summary>
    internal KeywordGroup SegmentMarkers = MakeKeywordGroup(SEGMENT_MARKER_TT, FALSE, TRUE,
        "class", "has", "private", "with");

    /// <summary>C: <c>keyword_group directive_keywords</c></summary>
    internal KeywordGroup DirectiveKeywords = MakeKeywordGroup(DIR_KEYWORD_TT, FALSE, TRUE,
        "alias", "long", "additive",
        "score", "time",
        "noun", "held", "multi", "multiheld", "multiexcept",
        "multiinside", "creature", "special", "number", "scope", "topic",
        "reverse", "meta", "only", "replace", "first", "last",
        "string", "table", "buffer", "data", "initial", "initstr",
        "with", "private", "has", "class",
        "error", "fatalerror", "warning",
        "terminating", "static", "individual");

    /// <summary>C: <c>keyword_group misc_keywords</c></summary>
    internal KeywordGroup MiscKeywords = MakeKeywordGroup(MISC_KEYWORD_TT, FALSE, TRUE,
        "char", "name", "the", "a", "an", "The", "number",
        "roman", "reverse", "bold", "underline", "fixed", "on", "off",
        "to", "address", "string", "object", "near", "from", "property", "A");

    /// <summary>C: <c>keyword_group statements</c></summary>
    internal KeywordGroup Statements = MakeKeywordGroup(STATEMENT_TT, FALSE, TRUE,
        "box", "break", "continue", "default", "do", "else", "font", "for",
        "give", "if", "inversion", "jump", "move", "new_line", "objectloop",
        "print", "print_ret", "quit", "read", "remove", "restore", "return",
        "rfalse", "rtrue", "save", "spaces", "string", "style", "switch",
        "until", "while");

    /// <summary>C: <c>keyword_group conditions</c></summary>
    internal KeywordGroup Conditions = MakeKeywordGroup(CND_TT, FALSE, TRUE,
        "has", "hasnt", "in", "notin", "ofclass", "or", "provides");

    /// <summary>C: <c>keyword_group system_functions</c></summary>
    internal KeywordGroup SystemFunctions = MakeKeywordGroup(SYSFUN_TT, FALSE, TRUE,
        "child", "children", "elder", "eldest", "indirect", "parent", "random",
        "sibling", "younger", "youngest", "metaclass", "glk");

    /// <summary>C: <c>keyword_group system_constants</c></summary>
    internal KeywordGroup SystemConstants = MakeKeywordGroup(SYSTEM_CONSTANT_TT, FALSE, TRUE,
        "adjectives_table", "actions_table", "classes_table",
        "identifiers_table", "preactions_table", "version_number",
        "largest_object", "strings_offset", "code_offset",
        "dict_par1", "dict_par2", "dict_par3", "actual_largest_object",
        "static_memory_offset", "array_names_offset", "readable_memory_offset",
        "cpv__start", "cpv__end", "ipv__start", "ipv__end",
        "array__start", "array__end",
        "lowest_attribute_number", "highest_attribute_number",
        "attribute_names_array",
        "lowest_property_number", "highest_property_number",
        "property_names_array",
        "lowest_action_number", "highest_action_number",
        "action_names_array",
        "lowest_fake_action_number", "highest_fake_action_number",
        "fake_action_names_array",
        "lowest_routine_number", "highest_routine_number", "routines_array",
        "routine_names_array", "routine_flags_array",
        "lowest_global_number", "highest_global_number", "globals_array",
        "global_names_array", "global_flags_array",
        "lowest_array_number", "highest_array_number", "arrays_array",
        "array_names_array", "array_flags_array",
        "lowest_constant_number", "highest_constant_number", "constants_array",
        "constant_names_array",
        "lowest_class_number", "highest_class_number", "class_objects_array",
        "lowest_object_number", "highest_object_number",
        "oddeven_packing",
        "grammar_table", "dictionary_table", "dynam_string_table",
        "highest_meta_action_number");

    /// <summary>
    /// C: <c>keyword_group local_variables</c>: these keywords are set to point to
    /// local_variable_names entries when a routine header is parsed.
    /// </summary>
    internal KeywordGroup LocalVariables = MakeKeywordGroup(LOCAL_VARIABLE_TT, FALSE, FALSE);

    /// <summary>C: <c>keyword_group *keyword_groups[12]</c></summary>
    internal KeywordGroup?[] KeywordGroups => keywordGroups ??=
    [
        null, OpcodeNames, Directives, TraceKeywords, SegmentMarkers,
        DirectiveKeywords, MiscKeywords, Statements, Conditions,
        SystemFunctions, SystemConstants, OpcodeMacros,
    ];

    private KeywordGroup?[]? keywordGroups;

    /// <summary>C: <c>static lexical_context</c></summary>
    internal int LexicalContext()
    {
        // The lexical context is a number representing all of the context information
        // in the lexical analyser: the same input text will always translate to the
        // same output tokens whenever the context is the same.
        var c = 0;
        if (OpcodeNames.Enabled != 0) c |= 1;
        if (Directives.Enabled != 0) c |= 2;
        if (TraceKeywords.Enabled != 0) c |= 4;
        if (SegmentMarkers.Enabled != 0) c |= 8;
        if (DirectiveKeywords.Enabled != 0) c |= 16;
        if (MiscKeywords.Enabled != 0) c |= 32;
        if (Statements.Enabled != 0) c |= 64;
        if (Conditions.Enabled != 0) c |= 128;
        if (SystemFunctions.Enabled != 0) c |= 256;
        if (SystemConstants.Enabled != 0) c |= 512;
        if (LocalVariables.Enabled != 0) c |= 1024;

        if (ReturnSpAsVariable != 0) c |= 2048;
        if (DontEnterIntoSymbolTable != 0) c |= 4096;

        return c;
    }

    /// <summary>C: <c>static print_context</c></summary>
    internal void PrintContext(int c)
    {
        if (c < 0)
        {
            Printf("??? ");
            return;
        }
        if ((c & 1) != 0) Printf("OPC ");
        if ((c & 2) != 0) Printf("DIR ");
        if ((c & 4) != 0) Printf("TK ");
        if ((c & 8) != 0) Printf("SEG ");
        if ((c & 16) != 0) Printf("DK ");
        if ((c & 32) != 0) Printf("MK ");
        if ((c & 64) != 0) Printf("STA ");
        if ((c & 128) != 0) Printf("CND ");
        if ((c & 256) != 0) Printf("SFUN ");
        if ((c & 512) != 0) Printf("SCON ");
        if ((c & 1024) != 0) Printf("LV ");
        if ((c & 2048) != 0) Printf("sp ");
        if ((c & 4096) != 0) Printf("dontent ");
    }

    /// <summary>C: <c>static int * keywords_hash_table</c></summary>
    internal int[] KeywordsHashTable = null!;

    /// <summary>C: <c>static int * keywords_hash_ends_table</c></summary>
    internal int[] KeywordsHashEndsTable = null!;

    /// <summary>C: <c>static int * keywords_data_table</c>: triples (group, index, next)</summary>
    internal int[] KeywordsDataTable = null!;

    /// <summary>C: <c>static int * local_variable_hash_table</c></summary>
    internal int[] LocalVariableHashTable = null!;

    /// <summary>C: <c>static int * local_variable_hash_codes</c></summary>
    internal int[] LocalVariableHashCodes = null!;

    // MAX_LOCAL_VARIABLES is the maximum number of local variables for this VM,
    // *including* "sp" (the stack pointer "local"): 16 for Z-code, 119 for Glulx.

    /// <summary>C: <c>int no_locals</c>: the number of local variables in the current routine</summary>
    internal int NoLocals;

    /// <summary>
    /// C: <c>int * local_variable_name_offsets</c>: names of local variables in the current
    /// routine, as positions in local_variable_names_memlist; allocated to MAX_LOCAL_VARIABLES-1.
    /// </summary>
    internal int[] LocalVariableNameOffsets = null!;

    /// <summary>C: <c>static memory_list local_variable_names_memlist</c></summary>
    internal MemoryList LocalVariableNamesMemlist = new();

    /// <summary>C: <c>local_variable_names_memlist.data</c>, kept in step with the list.</summary>
    private byte[]? LocalVariableNamesData;

    /// <summary>C: <c>static int local_variable_names_usage</c>: how much of local_variable_names_memlist is used</summary>
    internal int LocalVariableNamesUsage;

    /// <summary>C: <c>static char one_letter_locals[128]</c></summary>
    internal int[] OneLetterLocals = new int[128];

    /// <summary>C: <c>static make_keywords_tables</c></summary>
    internal void MakeKeywordsTables()
    {
        int i, j, h, tp = 0;
        CStr[] oplist, maclist;

        if (GlulxMode == 0)
        {
            oplist = OpcodeListZ;
            maclist = OpmacroListZ;
        }
        else
        {
            oplist = OpcodeListG;
            maclist = OpmacroListG;
        }

        for (j = 0; oplist[j][0] != 0; j++)
        {
            if (j >= MAX_KEYWORD_GROUP_SIZE)
            {
                // Gotta increase MAX_KEYWORD_GROUP_SIZE
                CompilerError("opcode_list has overflowed opcode_names.keywords");
                break;
            }
            OpcodeNames.Keywords[j] = oplist[j];
        }
        OpcodeNames.Keywords[j] = "";

        for (j = 0; maclist[j][0] != 0; j++)
        {
            if (j >= MAX_KEYWORD_GROUP_SIZE)
            {
                CompilerError("opmacro_list has overflowed opcode_macros.keywords");
                break;
            }
            OpcodeMacros.Keywords[j] = maclist[j];
        }
        OpcodeMacros.Keywords[j] = "";

        for (i = 0; i < HASH_TAB_SIZE; i++)
        {
            KeywordsHashTable[i] = -1;
            KeywordsHashEndsTable[i] = -1;
        }

        for (i = 1; i <= 11; i++)
        {
            var kg = KeywordGroups[i]!;
            for (j = 0; kg.Keywords[j][0] != 0; j++)
            {
                if (tp >= MAX_KEYWORDS)
                {
                    // Gotta increase MAX_KEYWORDS
                    CompilerError("keywords_data_table has overflowed MAX_KEYWORDS");
                    break;
                }
                h = HashCodeFromString(kg.Keywords[j]);
                if (KeywordsHashTable[h] == -1)
                    KeywordsHashTable[h] = tp;
                else
                    KeywordsDataTable[3 * KeywordsHashEndsTable[h] + 2] = tp;
                KeywordsHashEndsTable[h] = tp;
                KeywordsDataTable[3 * tp] = i;
                KeywordsDataTable[3 * tp + 1] = j;
                KeywordsDataTable[3 * tp + 2] = -1;
                tp++;
            }
        }
    }

    /// <summary>C: <c>clear_local_variables</c></summary>
    internal void ClearLocalVariables()
    {
        NoLocals = 0;
        LocalVariableNamesUsage = 0;
    }

    /// <summary>C: <c>add_local_variable</c></summary>
    internal void AddLocalVariable(CStr name)
    {
        int len;

        if (NoLocals >= MAX_LOCAL_VARIABLES - 1)
        {
            // This should have been caught before we got here
            Error("too many local variables");
            return;
        }

        len = C.Strlen(name) + 1;
        EnsureMemoryListAvailable(LocalVariableNamesMemlist, LocalVariableNamesUsage + len);
        LocalVariableNameOffsets[NoLocals++] = LocalVariableNamesUsage;
        C.Strcpy(new CStr(LocalVariableNamesData, LocalVariableNamesUsage), name);
        LocalVariableNamesUsage += len;
    }

    /// <summary>C: <c>get_local_variable_name</c></summary>
    internal CStr GetLocalVariableName(int index)
    {
        if (index < 0 || index >= NoLocals)
            return "???"; // shouldn't happen

        return new CStr(LocalVariableNamesData, LocalVariableNameOffsets[index]);
    }

    /// <summary>
    /// C: <c>construct_local_variable_tables</c>. Look at the strings stored in
    /// local_variable_names (from 0 to no_locals). Set local_variables.keywords to point to
    /// these, and also prepare the hash tables. This must be called after
    /// add_local_variable(), but before we start compiling function code.
    /// </summary>
    internal void ConstructLocalVariableTables()
    {
        int i, h;
        for (i = 0; i < HASH_TAB_SIZE; i++) LocalVariableHashTable[i] = -1;
        for (i = 0; i < 128; i++) OneLetterLocals[i] = MAX_LOCAL_VARIABLES;

        for (i = 0; i < NoLocals; i++)
        {
            var p = new CStr(LocalVariableNamesData, LocalVariableNameOffsets[i]);
            LocalVariables.Keywords[i] = p;
            if (p[1] == 0)
            {
                OneLetterLocals[p[0]] = i;
                if (C.Isupper(p[0])) OneLetterLocals[C.Tolower(p[0])] = i;
                if (C.Islower(p[0])) OneLetterLocals[C.Toupper(p[0])] = i;
            }
            h = HashCodeFromString(p);
            if (LocalVariableHashTable[h] == -1)
                LocalVariableHashTable[h] = i;
            LocalVariableHashCodes[i] = h;
        }
        // Clear the rest.
        for (; i < MAX_LOCAL_VARIABLES - 1; i++)
        {
            LocalVariables.Keywords[i] = "";
            LocalVariableHashCodes[i] = 0;
        }
    }

    /// <summary>C: <c>static interpret_identifier</c></summary>
    internal void InterpretIdentifier(CStr p, int pos)
    {
        int index, hashcode;

        // An identifier is either a keyword or a "symbol", a name which the lexical
        // analyser leaves to higher levels of Inform to understand.

        Circle[pos].Newsymbol = FALSE;

        hashcode = HashCodeFromString(p);

        // If dont_enter_into_symbol_table is true, we skip all keywords (and
        // variables) and just mark the name as an unquoted string. Except that if
        // dont_enter_into_symbol_table is -2, we recognize directive keywords (only).

        if (DontEnterIntoSymbolTable != 0)
        {
            if (DontEnterIntoSymbolTable == -2)
            {
                // This is a simplified version of the keyword-checking loop below.
                index = KeywordsHashTable[hashcode];
                while (index >= 0)
                {
                    var i = 3 * index;
                    var kg = KeywordGroups[KeywordsDataTable[i]]!;
                    if (kg == Directives)
                    {
                        var q = kg.Keywords[KeywordsDataTable[i + 1]];
                        if ((kg.CaseSensitive != 0 && C.Strcmp(p, q) == 0)
                            || (kg.CaseSensitive == 0 && Strcmpcis(p, q) == 0))
                        {
                            Circle[pos].Type = kg.ChangeTokenType;
                            Circle[pos].Value = KeywordsDataTable[i + 1];
                            return;
                        }
                    }
                    index = KeywordsDataTable[i + 2];
                }
            }

            Circle[pos].Type = UQ_TT;
            Circle[pos].Value = 0;
            return;
        }

        // If this is assembly language, perhaps it is "sp"?

        if (ReturnSpAsVariable != 0 && p[0] == 's' && p[1] == 'p' && p[2] == 0)
        {
            Circle[pos].Value = 0; Circle[pos].Type = LOCAL_VARIABLE_TT;
            return;
        }

        // Test for local variables first, quite quickly.

        if (LocalVariables.Enabled != 0)
        {
            if (p[1] == 0)
            {
                index = OneLetterLocals[p[0]];
                if (index < MAX_LOCAL_VARIABLES)
                {
                    Circle[pos].Type = LOCAL_VARIABLE_TT;
                    Circle[pos].Value = index + 1;
                    return;
                }
            }
            index = LocalVariableHashTable[hashcode];
            if (index >= 0)
            {
                for (; index < NoLocals; index++)
                {
                    if (hashcode == LocalVariableHashCodes[index])
                    {
                        var locname = new CStr(LocalVariableNamesData, LocalVariableNameOffsets[index]);
                        if (Strcmpcis(p, locname) == 0)
                        {
                            Circle[pos].Type = LOCAL_VARIABLE_TT;
                            Circle[pos].Value = index + 1;
                            return;
                        }
                    }
                }
            }
        }

        // Now the bulk of the keywords. Note that the lexer doesn't recognise the name
        // of a system function which has been Replaced.

        index = KeywordsHashTable[hashcode];
        while (index >= 0)
        {
            var i = 3 * index;
            var kg = KeywordGroups[KeywordsDataTable[i]]!;
            if (kg.Enabled != 0)
            {
                var q = kg.Keywords[KeywordsDataTable[i + 1]];
                if ((kg.CaseSensitive != 0 && C.Strcmp(p, q) == 0)
                    || (kg.CaseSensitive == 0 && Strcmpcis(p, q) == 0))
                {
                    if (kg != SystemFunctions || SystemFunctionUsage[KeywordsDataTable[i + 1]] != 2)
                    {
                        Circle[pos].Type = kg.ChangeTokenType;
                        Circle[pos].Value = KeywordsDataTable[i + 1];
                        return;
                    }
                }
            }
            index = KeywordsDataTable[i + 2];
        }

        // Search for the name; create it if necessary.

        Circle[pos].Value = SymbolIndex(p, hashcode, ref Circle[pos].Newsymbol);
        Circle[pos].Type = SYMBOL_TT;
    }

    // The tokeniser grid aids a rapid decision about the consequences of a character
    // reached in the buffer. tokeniser_grid[c] is (16*n + m) if c is the first
    // character of separator numbers n, n+1, ..., n+m-1, or certain special values
    // (QUOTE_CODE, etc), or 0 otherwise.

    /// <summary>C: <c>static int tokeniser_grid[256]</c></summary>
    internal int[] TokeniserGrid = new int[256];

    private const int QUOTE_CODE = 1000;
    private const int DQUOTE_CODE = 1001;
    private const int EOF_CODE = 1008;
    private const int RADIX_CODE = 1006;
    private const int DIGIT_CODE = 1005;
    private const int WHITESPACE_CODE = 1009;
    private const int COMMENT_CODE = 1010;
    private const int IDENTIFIER_CODE = 1011;

    /// <summary>
    /// C: <c>static const char separators[NUMBER_SEPARATORS][4]</c>. This list cannot safely
    /// be changed without also changing the header separator #defines: all entries beginning
    /// with the same character must be adjacent, and if X is an initial substring of Y then
    /// X must come before Y.
    /// </summary>
    internal CStr[] Separators =
    [
        "->", "-->", "--", "-", "++", "+", "*", "/", "%",
        "||", "|", "&&", "&", "~~",
        "~=", "~", "==", "=", ">=", ">",
        "<=", "<", "(", ")", ",",
        ".&", ".#", "..&", "..#", "..", ".",
        "::", ":", "@", ";", "[", "]", "{", "}",
        "$", "?~", "?",
        "#a$", "#g$", "#n$", "#r$", "#w$", "##", "#",
    ];

    /// <summary>C: <c>static make_tokeniser_grid</c></summary>
    internal void MakeTokeniserGrid()
    {
        // Construct the grid to the specification above.
        int i, j;

        for (i = 0; i < 256; i++) TokeniserGrid[i] = 0;

        for (i = 0; i < NUMBER_SEPARATORS; i++)
        {
            j = Separators[i][0];
            if (TokeniserGrid[j] == 0)
                TokeniserGrid[j] = i * 16 + 1;
            else TokeniserGrid[j]++;
        }
        TokeniserGrid['\''] = QUOTE_CODE;
        TokeniserGrid['\"'] = DQUOTE_CODE;
        TokeniserGrid[0] = EOF_CODE;
        TokeniserGrid[' '] = WHITESPACE_CODE;
        TokeniserGrid['\n'] = WHITESPACE_CODE;
        TokeniserGrid['\r'] = WHITESPACE_CODE;
        TokeniserGrid['$'] = RADIX_CODE;
        TokeniserGrid['!'] = COMMENT_CODE;

        for (i = '0'; i <= '9'; i++) TokeniserGrid[i] = DIGIT_CODE;
        for (i = 'a'; i <= 'z'; i++) TokeniserGrid[i] = IDENTIFIER_CODE;
        for (i = 'A'; i <= 'Z'; i++) TokeniserGrid[i] = IDENTIFIER_CODE;

        TokeniserGrid['_'] = IDENTIFIER_CODE;
    }

    // Definition of a lexical block: a source file or a string containing text for
    // lexical analysis; an independent source from the point of view of issuing
    // error reports.

    private static LexicalBlock MakeLexicalBlock(CStr filename, int sys_flag) => new()
    {
        Filename = filename,
        MainFlag = FALSE,
        SysFlag = sys_flag,
        SourceLine = 0,
        LineStart = 0,
        CharsRead = 0,
        FileNo = 255,
        OrigSource = CStr.Null,
        OrigFile = 0,
        OrigLine = 0,
        OrigChar = 0,
    };

    /// <summary>C: <c>static LexicalBlock NoFileOpen</c></summary>
    internal LexicalBlock NoFileOpen = MakeLexicalBlock("<before compilation>", FALSE);

    /// <summary>C: <c>static LexicalBlock MakingOutput</c></summary>
    internal LexicalBlock MakingOutput = MakeLexicalBlock("<constructing output>", FALSE);

    /// <summary>C: <c>static LexicalBlock StringLB</c></summary>
    internal LexicalBlock StringLB = MakeLexicalBlock("<veneer routine>", TRUE);

    /// <summary>C: <c>static LexicalBlock * CurrentLB</c>: the current lexical block of input text</summary>
    internal LexicalBlock CurrentLB = null!;

    /// <summary>C: <c>declare_systemfile</c></summary>
    internal void DeclareSystemfile() => CurrentLB.SysFlag = TRUE;

    /// <summary>C: <c>is_systemfile</c></summary>
    internal int IsSystemfile() => CurrentLB.SysFlag != 0 ? 1 : 0;

    /// <summary>C: <c>set_origsource_location</c></summary>
    internal void SetOrigsourceLocation(CStr source, int line, int charnum)
    {
        int file_no;

        if (source.IsNull)
        {
            // Clear the Origsource declaration.
            CurrentLB.OrigFile = 0;
            CurrentLB.OrigSource = CStr.Null;
            CurrentLB.OrigLine = 0;
            CurrentLB.OrigChar = 0;
            return;
        }

        // Get the file number for a new or existing InputFiles entry.
        file_no = RegisterOrigSourcefile(source);

        CurrentLB.OrigFile = file_no;
        CurrentLB.OrigSource = InputFiles[file_no - 1].Filename;
        CurrentLB.OrigLine = line;
        CurrentLB.OrigChar = charnum;
    }

    // Error locations.

    /// <summary>C: <c>get_current_debug_location</c></summary>
    internal DebugLocation GetCurrentDebugLocation()
    {
        DebugLocation result;
        // Assume that all input characters are one byte.
        result.FileIndex = CurrentLB.FileNo;
        result.BeginningByteIndex = CurrentLB.CharsRead - LOOKAHEAD_SIZE;
        result.EndByteIndex = result.BeginningByteIndex;
        result.BeginningLineNumber = CurrentLB.SourceLine;
        result.EndLineNumber = result.BeginningLineNumber;
        result.BeginningCharacterNumber = CurrentLB.CharsRead - CurrentLB.LineStart;
        result.EndCharacterNumber = result.BeginningCharacterNumber;
        result.OrigFileIndex = CurrentLB.OrigFile;
        result.OrigBegLineNumber = CurrentLB.OrigLine;
        result.OrigBegCharNumber = CurrentLB.OrigChar;
        return result;
    }

    /// <summary>C: <c>static debug_location ErrorReport_debug_location</c></summary>
    internal DebugLocation ErrorReportDebugLocation;

    /// <summary>C: <c>report_errors_at_current_line</c></summary>
    internal void ReportErrorsAtCurrentLine()
    {
        ErrorReport.LineNumber = CurrentLB.SourceLine;
        ErrorReport.FileNumber = CurrentLB.FileNo;
        if (ErrorReport.FileNumber == 255)
            ErrorReport.FileNumber = -1;
        ErrorReport.Source = CurrentLB.Filename;
        ErrorReport.MainFlag = CurrentLB.MainFlag;
        if (DebugfileSwitch != 0)
            ErrorReportDebugLocation = GetCurrentDebugLocation();
        ErrorReport.OrigFile = CurrentLB.OrigFile;
        ErrorReport.OrigSource = CurrentLB.OrigSource;
        ErrorReport.OrigLine = CurrentLB.OrigLine;
        ErrorReport.OrigChar = CurrentLB.OrigChar;
    }

    /// <summary>C: <c>get_error_report_debug_location</c></summary>
    internal DebugLocation GetErrorReportDebugLocation() => ErrorReportDebugLocation;

    /// <summary>C: <c>get_current_line_start</c></summary>
    internal int GetCurrentLineStart() => CurrentLB.LineStart;

    /// <summary>C: <c>brief_location blank_brief_location</c></summary>
    internal BriefLocation BlankBriefLocation;

    /// <summary>C: <c>get_brief_location</c></summary>
    internal BriefLocation GetBriefLocation(ref ErrorPosition errpos)
    {
        BriefLocation loc;
        loc.FileIndex = errpos.FileNumber;
        loc.LineNumber = errpos.LineNumber;
        loc.OrigFileIndex = errpos.OrigFile;
        loc.OrigLineNumber = errpos.OrigLine;
        return loc;
    }

    /// <summary>C: <c>export_brief_location</c></summary>
    internal void ExportBriefLocation(BriefLocation loc, ref ErrorPosition errpos)
    {
        if (loc.FileIndex != -1)
        {
            errpos.FileNumber = loc.FileIndex;
            errpos.LineNumber = loc.LineNumber;
            errpos.MainFlag = errpos.FileNumber == 1 ? 1 : 0;
            errpos.OrigSource = CStr.Null;
            errpos.OrigFile = loc.OrigFileIndex;
            errpos.OrigLine = loc.OrigLineNumber;
            errpos.OrigChar = 0;
        }
    }

    // ---- Hash printing and line counting

    /// <summary>C: <c>static print_hash</c></summary>
    internal void PrintHash()
    {
        // Hash-printing is the practice of printing a # character every 100 lines of
        // source code (the -x switch), reassuring the user that progress is being made.
        if (NoHashPrintedYet != 0)
        {
            Printf("::"); NoHashPrintedYet = FALSE;
        }
        Printf("#"); HashPrintedSinceNewline = TRUE;
        Stdout.Flush();
    }

    /// <summary>C: <c>static reached_new_line</c></summary>
    internal void ReachedNewLine()
    {
        // Called to signal that a new line has been reached in the source code
        ForerrorsPointer = 0;

        CurrentLB.SourceLine++;
        CurrentLB.LineStart = CurrentLB.CharsRead;

        TotalSourceLineCount++;

        if (TotalSourceLineCount % 100 == 0)
        {
            if (HashSwitch != 0) PrintHash();
        }
    }

    /// <summary>C: <c>static new_syntax_line</c></summary>
    internal void NewSyntaxLine()
    {
        if (!SourceToAnalyse.IsNull) ForerrorsPointer = 0;
        ReportErrorsAtCurrentLine();
    }

    private const int POW10_RANGE = 8;

    /// <summary>C: <c>static double powers[]</c> in pow10_cheap</summary>
    private static readonly double[] Pow10CheapPowers =
    [
        0.00000001, 0.0000001, 0.000001, 0.00001, 0.0001, 0.001, 0.01, 0.1,
        1.0,
        10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0,
    ];

    /// <summary>C: <c>static pow10_cheap</c>: 10 raised to the expo power, by a lookup table</summary>
    internal double Pow10Cheap(int expo)
    {
        var res = 1.0;

        if (expo < 0)
        {
            for (; expo < -POW10_RANGE; expo += POW10_RANGE)
                res *= Pow10CheapPowers[0];
            return res * Pow10CheapPowers[POW10_RANGE + expo];
        }
        else
        {
            for (; expo > POW10_RANGE; expo -= POW10_RANGE)
                res *= Pow10CheapPowers[POW10_RANGE * 2];
            return res * Pow10CheapPowers[POW10_RANGE + expo];
        }
    }

    /// <summary>C's <c>frexp</c>.</summary>
    private static double Frexp(double x, out int exp)
    {
        if (x == 0.0 || double.IsNaN(x) || double.IsInfinity(x))
        {
            exp = 0;
            return x;
        }
        var bits = BitConverter.DoubleToInt64Bits(x);
        var e = (int)((bits >> 52) & 0x7FF);
        var adjust = 0;
        if (e == 0)
        {
            // Subnormal: normalize first.
            x *= 18014398509481984.0; // 2^54
            bits = BitConverter.DoubleToInt64Bits(x);
            e = (int)((bits >> 52) & 0x7FF);
            adjust = 54;
        }
        exp = e - 1022 - adjust;
        bits = (bits & unchecked((long)0x800FFFFFFFFFFFFFUL)) | (1022L << 52);
        return BitConverter.Int64BitsToDouble(bits);
    }

    /// <summary>
    /// C: <c>static construct_float</c>. Return the IEEE-754 single-precision encoding of a
    /// floating-point number, provided in the pieces it was parsed in:
    /// [+|-] intv "." fracv "e" [+|-]expo.
    /// </summary>
    internal int ConstructFloat(int signbit, double intv, double fracv, int expo)
    {
        var absval = (intv + fracv) * Pow10Cheap(expo);
        var sign = signbit != 0 ? unchecked((int)0x80000000) : 0x0;
        double mant;
        int fbits;

        if (double.IsInfinity(absval))
            return sign | 0x7f800000; // infinity
        if (double.IsNaN(absval))
            return sign | 0x7fc00000;

        mant = Frexp(absval, out expo);

        // Normalize mantissa to be in the range [1.0, 2.0)
        if (0.5 <= mant && mant < 1.0)
        {
            mant *= 2.0;
            expo--;
        }
        else if (mant == 0.0)
        {
            expo = 0;
        }
        else
        {
            return sign | 0x7f800000; // infinity
        }

        if (expo >= 128)
        {
            return sign | 0x7f800000; // infinity
        }
        else if (expo < -126)
        {
            // Denormalized (very small) number
            mant = Math.ScaleB(mant, 126 + expo);
            expo = 0;
        }
        else if (!(expo == 0 && mant == 0.0))
        {
            expo += 127;
            mant -= 1.0; // Get rid of leading 1
        }

        mant *= 8388608.0; // 2^23
        fbits = (int)(mant + 0.5); // round mant to nearest int
        if ((fbits >> 23) != 0)
        {
            // The carry propagated out of a string of 23 1 bits.
            fbits = 0;
            expo++;
            if (expo >= 255)
                return sign | 0x7f800000; // infinity
        }

        // At this point, expo is less than 2^8; fbits is less than 2^23; neither is negative.
        return sign | (expo << 23) | fbits;
    }

    /// <summary>
    /// C: <c>static construct_double</c>. The same, but we return *half* of a 64-bit double,
    /// depending on whether wanthigh is true (high half) or false (low half).
    /// </summary>
    internal int ConstructDouble(int wanthigh, int signbit, double intv, double fracv, int expo)
    {
        var absval = (intv + fracv) * Pow10Cheap(expo);
        var sign = signbit != 0 ? unchecked((int)0x80000000) : 0x0;
        double mant;
        uint fhi, flo;

        if (double.IsInfinity(absval)) goto Infinity;
        if (double.IsNaN(absval)) goto NotANumber;

        mant = Frexp(absval, out expo);

        // Normalize mantissa to be in the range [1.0, 2.0)
        if (0.5 <= mant && mant < 1.0)
        {
            mant *= 2.0;
            expo--;
        }
        else if (mant == 0.0)
        {
            expo = 0;
        }
        else
        {
            goto Infinity;
        }

        if (expo >= 1024)
        {
            goto Infinity;
        }
        else if (expo < -1022)
        {
            // Denormalized (very small) number
            mant = Math.ScaleB(mant, 1022 + expo);
            expo = 0;
        }
        else if (!(expo == 0 && mant == 0.0))
        {
            expo += 1023;
            mant -= 1.0; // Get rid of leading 1
        }

        // fhi receives the high 28 bits; flo the low 24 bits (total 52 bits)
        mant *= 268435456.0;          // 2^28
        fhi = (uint)mant;             // Truncate
        mant -= fhi;
        mant *= 16777216.0;           // 2^24
        flo = (uint)(mant + 0.5);     // Round

        if ((flo >> 24) != 0)
        {
            // The carry propagated out of a string of 24 1 bits.
            flo = 0;
            fhi++;
            if ((fhi >> 28) != 0)
            {
                // And it also propagated out of the next 28 bits.
                fhi = 0;
                expo++;
                if (expo >= 2047) goto Infinity;
            }
        }

        // At this point, expo is less than 2^11; fhi is less than 2^28; flo is less
        // than 2^24; none are negative.
        if (wanthigh != 0)
            return sign | (expo << 20) | (int)(fhi >> 8);
        else
            return unchecked((int)((fhi & 0xFF) << 24) | (int)flo);

    Infinity:
        if (wanthigh != 0)
            return sign | 0x7FF00000;
        else
            return 0x00000000;

    NotANumber:
        if (wanthigh != 0)
            return sign | 0x7FF80000;
        else
            return 0x00000001;
    }

    // Characters are read via a "pipeline" of variables, allowing us to look up to
    // three characters ahead of the current position. There are two possible
    // sources: from the source files being loaded in, and from a string inside
    // Inform (which is where the code for veneer routines comes from).
    //
    // Source 1: from files. file_load_chars(p, size) loads "size" bytes into buffer
    // "p" from the current input file. If the file runs out, then if it was the last
    // source file 4 null characters are placed in the buffer: if it was only an
    // Include file ending, then a '\n' character is placed there followed by three
    // harmless spaces.

    private const int SOURCE_BUFFER_SIZE = 4096; // Typical disc block size

    /// <summary>C: <c>static Sourcefile * FileStack</c>: allocated to FileStack_max</summary>
    internal Sourcefile[] FileStack = null!;

    /// <summary>C: <c>static memory_list FileStack_memlist</c></summary>
    internal MemoryList FileStackMemlist = new();

    /// <summary>C: <c>static int FileStack_max</c>: the highest value that File_sp has reached</summary>
    internal int FileStackMax;

    /// <summary>C: <c>static int File_sp</c>: current stack pointer</summary>
    internal int FileSp;

    /// <summary>C: <c>static Sourcefile * CF</c>: top entry on stack (always equal to FileStack[File_sp-1])</summary>
    internal Sourcefile? CF;

    /// <summary>C: <c>static int last_input_file</c></summary>
    internal int LastInputFile;

    /// <summary>
    /// C: <c>static begin_buffering_file</c>. Set CF and CurrentLB. This does not increment
    /// File_sp; the caller must do that.
    /// </summary>
    internal void BeginBufferingFile(int i, int file_no)
    {
        int j, cnt; CStr p;

        CF = null;
        CurrentLB = null!;

        EnsureMemoryListAvailable(FileStackMemlist, i + 1);
        while (i >= FileStackMax)
            FileStack[FileStackMax++].Buffer = MyMalloc(SOURCE_BUFFER_SIZE + 4, "source file buffer");

        p = FileStack[i].Buffer;

        if (i > 0)
        {
            FileStack[i - 1].La = Lookahead;
            FileStack[i - 1].La2 = Lookahead2;
            FileStack[i - 1].La3 = Lookahead3;
        }

        FileStack[i].FileNo = file_no;
        FileStack[i].Size = FileLoadChars(file_no, p, SOURCE_BUFFER_SIZE);
        // If the file is shorter than SOURCE_BUFFER_SIZE, it's now closed already. We
        // still need to set up the file entry though.

        Lookahead = SourceToIsoGrid[p[0]];
        Lookahead2 = SourceToIsoGrid[p[1]];
        Lookahead3 = SourceToIsoGrid[p[2]];
        FileStack[i].ReadPos = LOOKAHEAD_SIZE;

        if (file_no == 1) FileStack[i].LB.MainFlag = TRUE;
        else FileStack[i].LB.MainFlag = FALSE;
        FileStack[i].LB.SysFlag = FALSE;
        FileStack[i].LB.SourceLine = 1;
        FileStack[i].LB.LineStart = LOOKAHEAD_SIZE;
        FileStack[i].LB.CharsRead = LOOKAHEAD_SIZE;
        FileStack[i].LB.Filename = InputFiles[file_no - 1].Filename;
        FileStack[i].LB.FileNo = file_no;
        FileStack[i].LB.OrigSource = CStr.Null; FileStack[i].LB.OrigFile = 0;
        FileStack[i].LB.OrigLine = 0; FileStack[i].LB.OrigChar = 0;

        InputFiles[file_no - 1].InitialBuffering = FALSE;

        CurrentLB = FileStack[i].LB;
        CF = FileStack[i];

        // Check for recursive inclusion
        cnt = 0;
        for (j = 0; j < i; j++)
        {
            if (C.Strcmp(FileStack[i].LB.Filename, FileStack[j].LB.Filename) == 0)
                cnt++;
        }
        if (cnt == 1)
            WarningNamed("File included more than once", FileStack[j].LB.Filename);
    }

    /// <summary>C: <c>static create_char_pipeline</c></summary>
    internal void CreateCharPipeline()
    {
        FileSp = 0;
        BeginBufferingFile(FileSp++, 1);
        PipelineMade = TRUE;
        LastInputFile = CurrentInputFile;
    }

    /// <summary>C: <c>static get_next_char_from_pipeline</c></summary>
    internal int GetNextCharFromPipeline()
    {
        CStr p;

        while (LastInputFile < CurrentInputFile)
        {
            // An "Include" file must have opened since the last character was read.
            // Perhaps more than one. We run forward through the list and add them to
            // the include stack. But we ignore "Origsource" files (which were never
            // actually opened for reading).
            LastInputFile++;
            if (InputFiles[LastInputFile - 1].IsInput == 0)
                continue;

            BeginBufferingFile(FileSp++, LastInputFile);
        }
        if (LastInputFile != CurrentInputFile)
            CompilerError("last_input_file did not match after Include");

        if (FileSp == 0)
        {
            Lookahead = 0; Lookahead2 = 0; Lookahead3 = 0; return 0;
        }

        if (CF!.ReadPos == CF.Size)
        {
            CF.Size = FileLoadChars(CF.FileNo, CF.Buffer, SOURCE_BUFFER_SIZE);
            CF.ReadPos = 0;
        }
        else if (CF.ReadPos == -CF.Size)
        {
            SetTokenLocation(GetCurrentDebugLocation());
            FileSp--;
            if (FileSp == 0)
            {
                Lookahead = 0; Lookahead2 = 0; Lookahead3 = 0; return 0;
            }
            CF = FileStack[FileSp - 1];
            CurrentLB = FileStack[FileSp - 1].LB;
            Lookahead = CF.La; Lookahead2 = CF.La2; Lookahead3 = CF.La3;
            if (CF.ReadPos == CF.Size)
            {
                CF.Size = FileLoadChars(CF.FileNo, CF.Buffer, SOURCE_BUFFER_SIZE);
                CF.ReadPos = 0;
            }
            SetTokenLocation(GetCurrentDebugLocation());
        }

        p = CF.Buffer;

        Current = Lookahead;
        Lookahead = Lookahead2;
        Lookahead2 = Lookahead3;
        Lookahead3 = SourceToIsoGrid[p[CF.ReadPos++]];

        CurrentLB.CharsRead++;
        if (ForerrorsPointer < FORERRORS_SIZE - 1)
            ForerrorsBuff[ForerrorsPointer++] = (byte)Current;

        // The file is open in binary mode, so we have to do our own newline
        // conversion: all \r (CR) characters become \n (LF), but the line counter
        // doesn't advance for \r if it's followed by \n. (A ctrl-L (formfeed) is
        // also treated as \r, by source_to_iso_grid[].)
        if (Current == '\n')
        {
            ReachedNewLine();
        }
        else if (Current == '\r')
        {
            Current = '\n';
            if (Lookahead != '\n')
                ReachedNewLine();
        }

        return Current;
    }

    // Source 2: from a (null-terminated) string

    /// <summary>C: <c>static int source_to_analyse_pointer</c>: current read position</summary>
    internal int SourceToAnalysePointer;

    /// <summary>C: <c>static get_next_char_from_string</c></summary>
    internal int GetNextCharFromString()
    {
        var p = SourceToAnalyse + SourceToAnalysePointer++;
        Current = SourceToIsoGrid[p[0]];

        if (Current == 0) Lookahead = 0;
        else Lookahead = SourceToIsoGrid[p[1]];
        if (Lookahead == 0) Lookahead2 = 0;
        else Lookahead2 = SourceToIsoGrid[p[2]];
        if (Lookahead2 == 0) Lookahead3 = 0;
        else Lookahead3 = SourceToIsoGrid[p[3]];

        CurrentLB.CharsRead++;
        if (ForerrorsPointer < FORERRORS_SIZE - 1)
            ForerrorsBuff[ForerrorsPointer++] = (byte)Current;

        // We shouldn't have \r when compiling from string (veneer function). If we do,
        // just shove it under the carpet.
        if (Current == '\r') Current = '\n';
        if (Current == '\n') ReachedNewLine();

        return Current;
    }

    // The interface between the lexer and Inform's higher levels:
    //    put_token_back()            (effectively) move the read position back by one token
    //    get_next_token()            copy the token at the current read position into
    //                                the triple (token_type, token_value, token_text)
    //                                and move the read position forward by one
    //    release_token_texts()       discard all the tokens that have been read in,
    //                                except for put-back ones
    //    restart_lexer(source, name) if source is NULL, initialise the lexer to read
    //                                from source files; otherwise, to read from this
    //                                null-terminated string.

    /// <summary>C: <c>release_token_texts</c></summary>
    internal void ReleaseTokenTexts()
    {
        // This is called at the beginning of every (top-level) directive and every
        // statement. It drops all token usage so that the lextexts array can be
        // reused. This should *not* be called within parse_expression().
        int ix;

        TokenText = CStr.Null;

        if (TokensPutBack == 0)
        {
            CurLextexts = 0;
            return;
        }

        // If any tokens have been put back, we have to preserve their text. Move their
        // lextext usage to the head of the lextexts array.
        for (ix = 0; ix < TokensPutBack; ix++)
        {
            int oldpos;
            Lextext temp;
            var pos = CirclePosition - TokensPutBack + 1 + ix;
            if (pos < 0) pos += CIRCLE_SIZE;

            oldpos = Circle[pos].Lextext;
            Circle[pos].Lextext = ix;
            // Swap the entire lextext structure (including size)
            temp = Lextexts[ix];
            Lextexts[ix] = Lextexts[oldpos];
            Lextexts[oldpos] = temp;
        }
        CurLextexts = TokensPutBack;
    }

    /// <summary>C: <c>put_token_back</c></summary>
    internal void PutTokenBack()
    {
        int pos;

        TokensPutBack++;
        pos = CirclePosition - TokensPutBack + 1;
        if (pos < 0) pos += CIRCLE_SIZE;

        if (TokensTraceLevel > 0)
        {
            Printf("<- ");
            if (TokensTraceLevel > 1)
            {
                DescribeToken(in Circle[pos]);
                Printf("\n");
            }
        }

        if (Circle[pos].Type == SYMBOL_TT && Circle[pos].Newsymbol != 0)
        {
            // Remove the symbol from the symbol table. (Or mark it as unreachable
            // anyhow.)
            EndSymbolScope(Circle[pos].Value, TRUE);
            // Remove new-symbol flag, and force reinterpretation next time we see the
            // symbol.
            Circle[pos].Newsymbol = FALSE;
            Circle[pos].Context = -1;
        }

        // The following error, of course, should never happen!
        if (TokensPutBack == CIRCLE_SIZE)
        {
            CompilerError("The lexical analyser has collapsed because of a wrong assumption inside Inform");
            TokensPutBack--;
            return;
        }
    }

    // The get_next_token() code reads characters into the current lextext, which is
    // lextexts[lex_index]. lex_pos is the current number of characters in the
    // lextext; it is not necessarily null-terminated until get_next_token() completes.

    /// <summary>C: <c>static lexaddc</c>: add one character</summary>
    internal void Lexaddc(int ch)
    {
        if (LexPos >= Lextexts[LexIndex].Size)
        {
            var newsize = Lextexts[LexIndex].Size * 2;
            MyRealloc(ref Lextexts[LexIndex].Text, Lextexts[LexIndex].Size, newsize, "one lexeme text");
            Lextexts[LexIndex].Size = newsize;
        }
        Lextexts[LexIndex].Text[LexPos++] = (byte)ch;
    }

    /// <summary>C: <c>static lexdelc</c>: remove the last character and ensure it's null-terminated</summary>
    internal void Lexdelc()
    {
        if (LexPos > 0) LexPos--;
        Lextexts[LexIndex].Text[LexPos] = 0;
    }

    /// <summary>C: <c>static lexlastc</c>: return the last character</summary>
    internal int Lexlastc()
    {
        if (LexPos == 0) return 0;
        return Lextexts[LexIndex].Text[LexPos - 1];
    }

    /// <summary>C: <c>static lexadds</c>: add a string of characters (including the null)</summary>
    internal void Lexadds(CStr str)
    {
        while (str[0] != 0)
        {
            Lexaddc(str[0]);
            str++;
        }
        Lexaddc(0);
    }

    /// <summary>
    /// C: <c>character_digit_value[c]</c>, for any character. Upstream's array has 128
    /// entries, and the reference build reads past its end into the array laid out after
    /// it, <c>zscii_to_iso_grid</c>; this reproduces that.
    /// </summary>
    private int DigitValue(int c) => c < 128 ? CharacterDigitValue[c] : ZsciiToIsoGrid[c - 128];

    private bool ReadNextChar(ref int d)
    {
        d = GetNextChar();
        return true;
    }

    /// <summary>C: <c>get_next_token</c></summary>
    internal void GetNextToken()
    {
        int d, i, j, k, quoted_size, e, radix, context;
        uint n;
        CStr r;
        var floatend = 0;
        var returning_a_put_back_token = TRUE;

        context = LexicalContext();

        if (TokensPutBack > 0)
        {
            i = CirclePosition - TokensPutBack + 1;
            if (i < 0) i += CIRCLE_SIZE;
            TokensPutBack--;
            if (context != Circle[i].Context)
            {
                j = Circle[i].Type;
                if (j == 0 || (j >= 100 && j < 200))
                    InterpretIdentifier(Circle[i].Text, i);
                Circle[i].Context = context;
            }
            goto ReturnBack;
        }
        returning_a_put_back_token = FALSE;

        if (CirclePosition == CIRCLE_SIZE - 1) CirclePosition = 0;
        else CirclePosition++;

        LexIndex = CurLextexts++;
        if (LexIndex >= NoLextexts)
        {
            // fresh lextext block; must init it
            NoLextexts = LexIndex + 1;
            EnsureMemoryListAvailable(LextextsMemlist, NoLextexts);
            Lextexts[LexIndex].Size = 64; // this can grow
            Lextexts[LexIndex].Text = MyMalloc(Lextexts[LexIndex].Size, "one lexeme text");
        }
        LexPos = 0;
        Lextexts[LexIndex].Text[0] = 0; // start with an empty string

        Circle[CirclePosition].Lextext = LexIndex;
        Circle[CirclePosition].Text = CStr.Null; // will fill in later
        Circle[CirclePosition].Value = 0;
        Circle[CirclePosition].Type = 0;
        Circle[CirclePosition].Newsymbol = FALSE;
        Circle[CirclePosition].Context = context;

    StartTokenAgain:
        d = GetNextChar();
        e = TokeniserGrid[d];

        if (NextTokenBeginsSyntaxLine != 0)
        {
            if (e != WHITESPACE_CODE && e != COMMENT_CODE)
            {
                NewSyntaxLine();
                NextTokenBeginsSyntaxLine = FALSE;
            }
        }

        Circle[CirclePosition].Location = GetCurrentDebugLocation();

        switch (e)
        {
            case 0:
                CharError("Illegal character found in source:", d);
                goto StartTokenAgain;

            case WHITESPACE_CODE:
                while (TokeniserGrid[Lookahead] == WHITESPACE_CODE)
                    GetNextChar();
                goto StartTokenAgain;

            case COMMENT_CODE:
                while (Lookahead != '\n' && Lookahead != '\r' && Lookahead != 0)
                    GetNextChar();
                goto StartTokenAgain;

            case EOF_CODE:
                Circle[CirclePosition].Type = EOF_TT;
                Lexadds("<end of file>");
                break;

            case DIGIT_CODE:
                radix = 10;
            ReturnNumber:
                n = 0;
                do
                {
                    n = unchecked(n * (uint)radix + (uint)DigitValue(d));
                    Lexaddc(d);
                } while (DigitValue(Lookahead) < radix && ReadNextChar(ref d));

                Lexaddc(0);
                Circle[CirclePosition].Type = NUMBER_TT;
                Circle[CirclePosition].Value = unchecked((int)n);
                break;

            FloatNumber:
                // When we reach here, d is the sign bit ('+' or '-'). If we're
                // constructing a 32-bit float, floatend is 0; for a 64-bit double,
                // floatend is '>' for high, '<' for low.
                {
                    var expo = 0; double intv = 0, fracv = 0;
                    int expocount = 0, intcount = 0, fraccount = 0;
                    var signbit = d == '-' ? 1 : 0;
                    Lexaddc(d);
                    while (DigitValue(Lookahead) < 10)
                    {
                        intv = 10.0 * intv + DigitValue(Lookahead);
                        intcount++;
                        Lexaddc(Lookahead);
                        GetNextChar();
                    }
                    if (Lookahead == '.')
                    {
                        var fracpow = 1.0;
                        Lexaddc(Lookahead);
                        GetNextChar();
                        while (DigitValue(Lookahead) < 10)
                        {
                            fracpow *= 0.1;
                            fracv = fracv + fracpow * DigitValue(Lookahead);
                            fraccount++;
                            Lexaddc(Lookahead);
                            GetNextChar();
                        }
                    }
                    if (Lookahead == 'e' || Lookahead == 'E')
                    {
                        var exposign = 0;
                        Lexaddc(Lookahead);
                        GetNextChar();
                        if (Lookahead == '+' || Lookahead == '-')
                        {
                            exposign = Lookahead == '-' ? 1 : 0;
                            Lexaddc(Lookahead);
                            GetNextChar();
                        }
                        while (DigitValue(Lookahead) < 10)
                        {
                            expo = unchecked(10 * expo + DigitValue(Lookahead));
                            expocount++;
                            Lexaddc(Lookahead);
                            GetNextChar();
                        }
                        if (expocount == 0)
                            Error("Floating-point literal must have digits after the 'e'");
                        if (exposign != 0) expo = -expo;
                    }
                    if (intcount + fraccount == 0)
                        Error("Floating-point literal must have digits");
                    if (floatend == '>')
                        n = unchecked((uint)ConstructDouble(TRUE, signbit, intv, fracv, expo));
                    else if (floatend == '<')
                        n = unchecked((uint)ConstructDouble(FALSE, signbit, intv, fracv, expo));
                    else
                        n = unchecked((uint)ConstructFloat(signbit, intv, fracv, expo));
                }
                Lexaddc(0);
                Circle[CirclePosition].Type = NUMBER_TT;
                Circle[CirclePosition].Value = unchecked((int)n);
                if (GlulxMode == 0 && DontEnterIntoSymbolTable != -2) Error("Floating-point literals are not available in Z-code");
                break;

            case RADIX_CODE:
                radix = 16; d = GetNextChar();
                if (d == '-' || d == '+')
                {
                    floatend = 0;
                    goto FloatNumber;
                }
                if (d == '<' || d == '>')
                {
                    floatend = d;
                    d = GetNextChar();
                    if (d == '-' || d == '+')
                        goto FloatNumber;
                    Error("Signed number expected after '$<' or '$>'");
                }
                if (d == '$') { d = GetNextChar(); radix = 2; }
                if (DigitValue(d) >= radix)
                {
                    if (radix == 2)
                        Error("Binary number expected after '$$'");
                    else
                        Error("Hexadecimal number expected after '$'");
                }
                goto ReturnNumber;

            case QUOTE_CODE: // Single-quotes: scan a literal string
                quoted_size = 0;
                do
                {
                    e = d; d = GetNextChar(); Lexaddc(d);
                    quoted_size++;
                    if (d == '\'' && e != '@')
                    {
                        if (quoted_size == 1)
                        {
                            d = GetNextChar(); Lexaddc(d);
                            if (d != '\'')
                                Error("No text between quotation marks ''");
                        }
                        break;
                    }
                } while (d != 0);
                if (d == 0) EbfError("'\''", "end of file");
                Lexdelc();
                Circle[CirclePosition].Type = SQ_TT;
                break;

            case DQUOTE_CODE: // Double-quotes: scan a literal string
                do
                {
                    d = GetNextChar(); Lexaddc(d);
                    if (d == '\n')
                    {
                        LexPos--;
                        while (Lexlastc() == ' ') LexPos--;
                        if (Lexlastc() != '^') Lexaddc(' ');
                        while (Lookahead != 0 && TokeniserGrid[Lookahead] == WHITESPACE_CODE)
                            GetNextChar();
                    }
                    else if (d == '\\')
                    {
                        var newline_passed = FALSE;
                        LexPos--;
                        while (Lookahead != 0 && TokeniserGrid[Lookahead] == WHITESPACE_CODE)
                            if ((d = GetNextChar()) == '\n')
                                newline_passed = TRUE;
                        if (newline_passed == 0)
                        {
                            var chb = CStr.Alloc(4);
                            chb[0] = (byte)'\"'; chb[1] = (byte)Lookahead;
                            chb[2] = (byte)'\"'; chb[3] = 0;
                            EbfError("empty rest of line after '\\' in string", chb);
                        }
                    }
                } while (d != 0 && d != '\"');
                if (d == 0) EbfError("'\"'", "end of file");
                Lexdelc();
                Circle[CirclePosition].Type = DQ_TT;
                break;

            case IDENTIFIER_CODE: // Letter or underscore: an identifier
                Lexaddc(d);
                while (TokeniserGrid[Lookahead] == IDENTIFIER_CODE || TokeniserGrid[Lookahead] == DIGIT_CODE)
                    Lexaddc(GetNextChar());

                Lexaddc(0);

                InterpretIdentifier(Lextexts[LexIndex].Text, CirclePosition);
                break;

            default:
                // The character is initial to at least one of the separators
                for (j = e >> 4, k = j + (e & 0x0f); j < k; j++)
                {
                    r = Separators[j];
                    if (r[1] == 0)
                    {
                        Lexaddc(d);
                        Lexaddc(0);
                        goto SeparatorMatched;
                    }
                    else if (r[2] == 0)
                    {
                        if (r[1] == Lookahead)
                        {
                            Lexaddc(d);
                            Lexaddc(GetNextChar());
                            Lexaddc(0);
                            goto SeparatorMatched;
                        }
                    }
                    else
                    {
                        if (r[1] == Lookahead && r[2] == Lookahead2)
                        {
                            Lexaddc(d);
                            Lexaddc(GetNextChar());
                            Lexaddc(GetNextChar());
                            Lexaddc(0);
                            goto SeparatorMatched;
                        }
                    }
                }

                // The following contingency never in fact arises with the current set
                // of separators, but might in future
                Lexaddc(d); Lexaddc(Lookahead); Lexaddc(Lookahead2);
                Lexaddc(0);
                ErrorNamed("Unrecognised combination in source:", Lextexts[LexIndex].Text);
                goto StartTokenAgain;

            SeparatorMatched:
                Circle[CirclePosition].Type = SEP_TT;
                Circle[CirclePosition].Value = j;
                switch (j)
                {
                    case SEMICOLON_SEP: break;
                    case HASHNDOLLAR_SEP:
                    case HASHWDOLLAR_SEP:
                        if (TokeniserGrid[Lookahead] == WHITESPACE_CODE)
                        {
                            ErrorNamed("Character expected after", Lextexts[LexIndex].Text);
                            break;
                        }
                        LexPos--;
                        Lexaddc(GetNextChar());
                        while (TokeniserGrid[Lookahead] == IDENTIFIER_CODE || TokeniserGrid[Lookahead] == DIGIT_CODE)
                            Lexaddc(GetNextChar());
                        Lexaddc(0);
                        break;
                    case HASHADOLLAR_SEP:
                    case HASHGDOLLAR_SEP:
                    case HASHRDOLLAR_SEP:
                    case HASHHASH_SEP:
                        if (TokeniserGrid[Lookahead] != IDENTIFIER_CODE)
                        {
                            ErrorNamed("Alphabetic character expected after", Lextexts[LexIndex].Text);
                            break;
                        }
                        LexPos--;
                        while (TokeniserGrid[Lookahead] == IDENTIFIER_CODE || TokeniserGrid[Lookahead] == DIGIT_CODE)
                            Lexaddc(GetNextChar());
                        Lexaddc(0);
                        break;
                }
                break;
        }

        // We can now assign the text pointer, since the lextext has finished reallocing.
        Circle[CirclePosition].Text = Lextexts[LexIndex].Text;
        i = CirclePosition;

    ReturnBack:
        // We've either parsed a new token or selected a put-back one. i is the
        // circle-position of the token in question. Time to export the token data
        // where higher-level code can find it.
        TokenValue = Circle[i].Value;
        TokenType = Circle[i].Type;
        TokenText = Circle[i].Text;
        if (returning_a_put_back_token == 0)
            SetTokenLocation(Circle[i].Location);

        if (TokensTraceLevel > 0)
        {
            if (TokensTraceLevel == 1)
            {
                Printf("'%s' ", Circle[i].Text);
                if (Circle[i].Type == EOF_TT) Printf("\n");
            }
            else
            {
                Printf("-> "); DescribeToken(in Circle[i]);
                Printf(" ");
                if (TokensTraceLevel > 2)
                {
                    if (Circle[i].Newsymbol != 0) Printf("newsym ");
                    PrintContext(Circle[i].Context);
                }
                Printf("\n");
            }
        }
    }

    /// <summary>C: <c>static char veneer_error_title[64]</c></summary>
    internal CStr VeneerErrorTitle = CStr.Alloc(64);

    /// <summary>C: <c>restart_lexer</c></summary>
    internal void RestartLexer(CStr lexical_source, CStr name)
    {
        int i;
        CirclePosition = 0;
        for (i = 0; i < CIRCLE_SIZE; i++)
        {
            Circle[i].Type = 0;
            Circle[i].Value = 0;
            Circle[i].Newsymbol = FALSE;
            Circle[i].Text = "(if this is ever visible, there is a bug)";
            Circle[i].Lextext = -1;
            Circle[i].Context = 0;
        }

        CurLextexts = 0;
        // But we don't touch no_lextexts; those allocated blocks can be reused
        LexIndex = -1;
        LexPos = -1;

        TokensPutBack = 0;
        ForerrorsPointer = 0;
        DontEnterIntoSymbolTable = FALSE;
        ReturnSpAsVariable = FALSE;
        NextTokenBeginsSyntaxLine = TRUE;

        SourceToAnalyse = lexical_source;

        if (SourceToAnalyse.IsNull)
        {
            GetNextChar = GetNextCharFromPipeline;
            if (PipelineMade == 0) CreateCharPipeline();
            ForerrorsBuff[0] = 0; ForerrorsPointer = 0;
        }
        else
        {
            GetNextChar = GetNextCharFromString;
            SourceToAnalysePointer = 0;
            CurrentLB = StringLB;
            C.Sprintf(VeneerErrorTitle, "<veneer routine '%s'>", name);
            StringLB.Filename = VeneerErrorTitle;

            CurrentLB.SourceLine = 1;
            CurrentLB.LineStart = 0;
            CurrentLB.CharsRead = 0;
        }
    }

    // ---- Data structure management routines

    /// <summary>C: <c>init_lexer_vars</c></summary>
    internal void InitLexerVars()
    {
        FileStack = null!;
        FileStackMax = 0;
        CF = null;
        CurrentLB = null!;

        Lextexts = null!;
        NoLextexts = 0;
        CurLextexts = 0;
        LexIndex = -1;
        LexPos = -1;

        NoLocals = 0;
        LocalVariableNamesUsage = 0;

        BlankBriefLocation.FileIndex = -1;
        BlankBriefLocation.LineNumber = 0;
        BlankBriefLocation.OrigFileIndex = 0;
        BlankBriefLocation.OrigLineNumber = 0;
    }

    /// <summary>C: <c>lexer_begin_prepass</c></summary>
    internal void LexerBeginPrepass()
    {
        TotalSourceLineCount = 0;
        CurrentLB = NoFileOpen;
        ReportErrorsAtCurrentLine();
    }

    /// <summary>C: <c>lexer_begin_pass</c></summary>
    internal void LexerBeginPass()
    {
        NoHashPrintedYet = TRUE;
        HashPrintedSinceNewline = FALSE;

        PipelineMade = FALSE;

        NoLocals = 0;

        RestartLexer(CStr.Null, CStr.Null);
    }

    /// <summary>C: <c>lexer_endpass</c></summary>
    internal void LexerEndpass()
    {
        CurrentLB = MakingOutput;
        ReportErrorsAtCurrentLine();
    }

    /// <summary>C: <c>lexer_allocate_arrays</c></summary>
    internal void LexerAllocateArrays()
    {
        InitialiseMemoryList<Sourcefile>(FileStackMemlist, SizeofSourcefile, 4, v => FileStack = v!, "source file stack");
        FileStackMax = 0;

        InitialiseMemoryList<Lextext>(LextextsMemlist, SizeofLextext, 200, v => Lextexts = v!, "lexeme texts list");
        CurLextexts = 0;

        KeywordsHashTable = MyCalloc<int>(Sizeof.@int, HASH_TAB_SIZE, "keyword hash table")!;
        KeywordsHashEndsTable = MyCalloc<int>(Sizeof.@int, HASH_TAB_SIZE, "keyword hash end table")!;
        KeywordsDataTable = MyCalloc<int>(Sizeof.@int, 3 * MAX_KEYWORDS, "keyword hashing linked list")!;

        InitialiseMemoryList<byte>(LocalVariableNamesMemlist, 1, MAX_LOCAL_VARIABLES * 32, v => LocalVariableNamesData = v,
            "text of local variable names");
        LocalVariableNameOffsets = MyCalloc<int>(Sizeof.@int, MAX_LOCAL_VARIABLES - 1, "offsets of local variable names")!;
        LocalVariableHashTable = MyCalloc<int>(Sizeof.@int, HASH_TAB_SIZE, "local variable hash table")!;
        LocalVariableHashCodes = MyCalloc<int>(Sizeof.@int, MAX_LOCAL_VARIABLES, "local variable hash codes")!;

        MakeTokeniserGrid();
        MakeKeywordsTables();

        var first = MallocOne<DebugLocations>(Sizeof.debug_locations, "debug locations of recent tokens");
        first.Location = default;
        first.Next = null;
        first.ReferenceCount = 0;
        FirstTokenLocations = first;
        LastTokenLocation = first;
    }

    /// <summary>C: <c>lexer_free_arrays</c></summary>
    internal void LexerFreeArrays()
    {
        int ix;
        CF = null;
        CurrentLB = null!;

        for (ix = 0; ix < FileStackMax; ix++)
            MyFree(ref FileStack[ix].Buffer, "source file buffer");
        DeallocateMemoryList(FileStackMemlist);

        for (ix = 0; ix < NoLextexts; ix++)
            MyFree(ref Lextexts[ix].Text, "one lexeme text");
        DeallocateMemoryList(LextextsMemlist);

        FreeIntArray(ref KeywordsHashTable, "keyword hash table");
        FreeIntArray(ref KeywordsHashEndsTable, "keyword hash end table");
        FreeIntArray(ref KeywordsDataTable, "keyword hashing linked list");

        DeallocateMemoryList(LocalVariableNamesMemlist);
        FreeIntArray(ref LocalVariableNameOffsets, "offsets of local variable names");
        FreeIntArray(ref LocalVariableHashTable, "local variable hash table");
        FreeIntArray(ref LocalVariableHashCodes, "local variable hash codes");

        CleanupTokenLocations(default, false);
    }

    private void FreeIntArray(ref int[] field, CStr whatitwas)
    {
        int[]? a = field;
        MyFree(ref a, whatitwas);
        field = null!;
    }
}
