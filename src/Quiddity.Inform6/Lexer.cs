// Ported from Inform 6.45: lexer.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int total_source_line_count</c></summary>
    internal int TotalSourceLineCount;

    /// <summary>C: <c>int no_hash_printed_yet</c></summary>
    internal int NoHashPrintedYet;

    /// <summary>C: <c>int hash_printed_since_newline</c></summary>
    internal int HashPrintedSinceNewline;

    /// <summary>C: <c>int dont_enter_into_symbol_table</c></summary>
    internal int DontEnterIntoSymbolTable;

    /// <summary>C: <c>int return_sp_as_variable</c></summary>
    internal int ReturnSpAsVariable;

    /// <summary>C: <c>int next_token_begins_syntax_line</c></summary>
    internal int NextTokenBeginsSyntaxLine;

    /// <summary>C: <c>int32 last_mapped_line</c></summary>
    internal int LastMappedLine;

    /// <summary>C: <c>int token_type</c></summary>
    internal int TokenType;

    /// <summary>C: <c>int32 token_value</c></summary>
    internal int TokenValue;

    /// <summary>C: <c>char * token_text</c></summary>
    internal CStr TokenText;

    /// <summary>C: <c>static debug_locations * first_token_locations</c></summary>
    internal DebugLocations[] FirstTokenLocations = null!;

    /// <summary>C: <c>static debug_locations * last_token_location</c></summary>
    internal DebugLocations[] LastTokenLocation = null!;

    /// <summary>C: <c>static int circle_position</c></summary>
    internal int CirclePosition;

    /// <summary>C: <c>static lexeme_data[6] circle</c></summary>
    internal LexemeData[] Circle = new LexemeData[6];

    /// <summary>C: <c>static lextext * lextexts</c></summary>
    internal Lextext[] Lextexts = null!;

    /// <summary>C: <c>static memory_list lextexts_memlist</c></summary>
    internal MemoryList LextextsMemlist = new();

    /// <summary>C: <c>static int no_lextexts</c></summary>
    internal int NoLextexts;

    /// <summary>C: <c>static int cur_lextexts</c></summary>
    internal int CurLextexts;

    /// <summary>C: <c>static int lex_index</c></summary>
    internal int LexIndex;

    /// <summary>C: <c>static int lex_pos</c></summary>
    internal int LexPos;

    /// <summary>C: <c>static int current</c></summary>
    internal int Current;

    /// <summary>C: <c>static int lookahead</c></summary>
    internal int Lookahead;

    /// <summary>C: <c>static int lookahead2</c></summary>
    internal int Lookahead2;

    /// <summary>C: <c>static int lookahead3</c></summary>
    internal int Lookahead3;

    /// <summary>C: <c>static int pipeline_made</c></summary>
    internal int PipelineMade;

    /// <summary>C: <c>static int (*)(void) get_next_char</c></summary>
    internal Func<int> GetNextChar = null!;

    /// <summary>C: <c>static char * source_to_analyse</c></summary>
    internal CStr SourceToAnalyse;

    /// <summary>C: <c>static int tokens_put_back</c></summary>
    internal int TokensPutBack;

    /// <summary>C: <c>keyword_group opcode_names</c> (initialized)</summary>
    internal KeywordGroup OpcodeNames = new();

    /// <summary>C: <c>static char *[121] opcode_list_z</c> (initialized)</summary>
    internal CStr[] OpcodeListZ = new CStr[121];

    /// <summary>C: <c>static char *[151] opcode_list_g</c> (initialized)</summary>
    internal CStr[] OpcodeListG = new CStr[151];

    /// <summary>C: <c>keyword_group opcode_macros</c> (initialized)</summary>
    internal KeywordGroup OpcodeMacros = new();

    /// <summary>C: <c>static char *[1] opmacro_list_z</c> (initialized)</summary>
    internal CStr[] OpmacroListZ = new CStr[1];

    /// <summary>C: <c>static char *[5] opmacro_list_g</c> (initialized)</summary>
    internal CStr[] OpmacroListG = new CStr[5];

    /// <summary>C: <c>keyword_group directives</c> (initialized)</summary>
    internal KeywordGroup Directives = new();

    /// <summary>C: <c>keyword_group trace_keywords</c> (initialized)</summary>
    internal KeywordGroup TraceKeywords = new();

    /// <summary>C: <c>keyword_group segment_markers</c> (initialized)</summary>
    internal KeywordGroup SegmentMarkers = new();

    /// <summary>C: <c>keyword_group directive_keywords</c> (initialized)</summary>
    internal KeywordGroup DirectiveKeywords = new();

    /// <summary>C: <c>keyword_group misc_keywords</c> (initialized)</summary>
    internal KeywordGroup MiscKeywords = new();

    /// <summary>C: <c>keyword_group statements</c> (initialized)</summary>
    internal KeywordGroup Statements = new();

    /// <summary>C: <c>keyword_group conditions</c> (initialized)</summary>
    internal KeywordGroup Conditions = new();

    /// <summary>C: <c>keyword_group system_functions</c> (initialized)</summary>
    internal KeywordGroup SystemFunctions = new();

    /// <summary>C: <c>keyword_group system_constants</c> (initialized)</summary>
    internal KeywordGroup SystemConstants = new();

    /// <summary>C: <c>keyword_group *[12] keyword_groups</c> (initialized)</summary>
    internal KeywordGroup[] KeywordGroups = Inform6Compiler.NewArray<KeywordGroup>(12);

    /// <summary>C: <c>keyword_group local_variables</c> (initialized)</summary>
    internal KeywordGroup LocalVariables = new();

    /// <summary>C: <c>static int * keywords_hash_table</c></summary>
    internal int[] KeywordsHashTable = null!;

    /// <summary>C: <c>static int * keywords_hash_ends_table</c></summary>
    internal int[] KeywordsHashEndsTable = null!;

    /// <summary>C: <c>static int * keywords_data_table</c></summary>
    internal int[] KeywordsDataTable = null!;

    /// <summary>C: <c>static int * local_variable_hash_table</c></summary>
    internal int[] LocalVariableHashTable = null!;

    /// <summary>C: <c>static int * local_variable_hash_codes</c></summary>
    internal int[] LocalVariableHashCodes = null!;

    /// <summary>C: <c>int no_locals</c></summary>
    internal int NoLocals;

    /// <summary>C: <c>int * local_variable_name_offsets</c></summary>
    internal int[] LocalVariableNameOffsets = null!;

    /// <summary>C: <c>static memory_list local_variable_names_memlist</c></summary>
    internal MemoryList LocalVariableNamesMemlist = new();

    /// <summary>C: <c>static int local_variable_names_usage</c></summary>
    internal int LocalVariableNamesUsage;

    /// <summary>C: <c>static char[128] one_letter_locals</c></summary>
    internal sbyte[] OneLetterLocals = new sbyte[128];

    /// <summary>C: <c>static int[256] tokeniser_grid</c></summary>
    internal int[] TokeniserGrid = new int[256];

    /// <summary>C: <c>static const char[49][4] separators</c> (initialized)</summary>
    internal sbyte[][] Separators = Inform6Compiler.NewArray2<sbyte>(49, 4);

    /// <summary>C: <c>static LexicalBlock NoFileOpen</c> (initialized)</summary>
    internal LexicalBlock NoFileOpen = new();

    /// <summary>C: <c>static LexicalBlock MakingOutput</c> (initialized)</summary>
    internal LexicalBlock MakingOutput = new();

    /// <summary>C: <c>static LexicalBlock StringLB</c> (initialized)</summary>
    internal LexicalBlock StringLB = new();

    /// <summary>C: <c>static LexicalBlock * CurrentLB</c></summary>
    internal LexicalBlock[] CurrentLB = null!;

    /// <summary>C: <c>static debug_location ErrorReport_debug_location</c></summary>
    internal DebugLocation ErrorReportDebugLocation;

    /// <summary>C: <c>brief_location blank_brief_location</c></summary>
    internal BriefLocation BlankBriefLocation;

    /// <summary>C: <c>static Sourcefile * FileStack</c></summary>
    internal Sourcefile[] FileStack = null!;

    /// <summary>C: <c>static memory_list FileStack_memlist</c></summary>
    internal MemoryList FileStackMemlist = new();

    /// <summary>C: <c>static int FileStack_max</c></summary>
    internal int FileStackMax;

    /// <summary>C: <c>static int File_sp</c></summary>
    internal int FileSp;

    /// <summary>C: <c>static Sourcefile * CF</c></summary>
    internal Sourcefile[] CF = null!;

    /// <summary>C: <c>static int last_input_file</c></summary>
    internal int LastInputFile;

    /// <summary>C: <c>static int source_to_analyse_pointer</c></summary>
    internal int SourceToAnalysePointer;

    /// <summary>C: <c>static char[64] veneer_error_title</c></summary>
    internal sbyte[] VeneerErrorTitle = new sbyte[64];

    /// <summary>C: <c>get_token_location</c>: <c>debug_location (void)</c></summary>
    internal DebugLocation GetTokenLocation() => throw Seam.NotPorted("lexer.c", "get_token_location");

    /// <summary>C: <c>get_token_locations</c>: <c>debug_locations (void)</c></summary>
    internal DebugLocations GetTokenLocations() => throw Seam.NotPorted("lexer.c", "get_token_locations");

    /// <summary>C: <c>static set_token_location</c>: <c>void (debug_location)</c></summary>
    internal void SetTokenLocation(DebugLocation location) => throw Seam.NotPorted("lexer.c", "set_token_location");

    /// <summary>C: <c>get_token_location_beginning</c>: <c>debug_location_beginning (void)</c></summary>
    internal DebugLocationBeginning GetTokenLocationBeginning() => throw Seam.NotPorted("lexer.c", "get_token_location_beginning");

    /// <summary>C: <c>static cleanup_token_locations</c>: <c>void (debug_location_beginning *)</c></summary>
    internal void CleanupTokenLocations(ref DebugLocationBeginning beginning) => throw Seam.NotPorted("lexer.c", "cleanup_token_locations");

    /// <summary>C: <c>discard_token_location</c>: <c>void (debug_location_beginning)</c></summary>
    internal void DiscardTokenLocation(DebugLocationBeginning beginning) => throw Seam.NotPorted("lexer.c", "discard_token_location");

    /// <summary>C: <c>get_token_location_end</c>: <c>debug_locations (debug_location_beginning)</c></summary>
    internal DebugLocations GetTokenLocationEnd(DebugLocationBeginning beginning) => throw Seam.NotPorted("lexer.c", "get_token_location_end");

    /// <summary>C: <c>describe_token_triple</c>: <c>void (const char *, int32, int)</c></summary>
    internal void DescribeTokenTriple(CStr text, int value, int type) => throw Seam.NotPorted("lexer.c", "describe_token_triple");

    /// <summary>C: <c>static lexical_context</c>: <c>int (void)</c></summary>
    internal int LexicalContext() => throw Seam.NotPorted("lexer.c", "lexical_context");

    /// <summary>C: <c>static print_context</c>: <c>void (int)</c></summary>
    internal void PrintContext(int c) => throw Seam.NotPorted("lexer.c", "print_context");

    /// <summary>C: <c>static make_keywords_tables</c>: <c>void (void)</c></summary>
    internal void MakeKeywordsTables() => throw Seam.NotPorted("lexer.c", "make_keywords_tables");

    /// <summary>C: <c>clear_local_variables</c>: <c>void (void)</c></summary>
    internal void ClearLocalVariables() => throw Seam.NotPorted("lexer.c", "clear_local_variables");

    /// <summary>C: <c>add_local_variable</c>: <c>void (char *)</c></summary>
    internal void AddLocalVariable(CStr name) => throw Seam.NotPorted("lexer.c", "add_local_variable");

    /// <summary>C: <c>get_local_variable_name</c>: <c>char *(int)</c></summary>
    internal CStr GetLocalVariableName(int index) => throw Seam.NotPorted("lexer.c", "get_local_variable_name");

    /// <summary>C: <c>construct_local_variable_tables</c>: <c>void (void)</c></summary>
    internal void ConstructLocalVariableTables() => throw Seam.NotPorted("lexer.c", "construct_local_variable_tables");

    /// <summary>C: <c>static interpret_identifier</c>: <c>void (char *, int)</c></summary>
    internal void InterpretIdentifier(CStr p, int pos) => throw Seam.NotPorted("lexer.c", "interpret_identifier");

    /// <summary>C: <c>static make_tokeniser_grid</c>: <c>void (void)</c></summary>
    internal void MakeTokeniserGrid() => throw Seam.NotPorted("lexer.c", "make_tokeniser_grid");

    /// <summary>C: <c>declare_systemfile</c>: <c>void (void)</c></summary>
    internal void DeclareSystemfile() => throw Seam.NotPorted("lexer.c", "declare_systemfile");

    /// <summary>C: <c>is_systemfile</c>: <c>int (void)</c></summary>
    internal int IsSystemfile() => throw Seam.NotPorted("lexer.c", "is_systemfile");

    /// <summary>C: <c>set_origsource_location</c>: <c>void (char *, int32, int32)</c></summary>
    internal void SetOrigsourceLocation(CStr source, int line, int charnum) => throw Seam.NotPorted("lexer.c", "set_origsource_location");

    /// <summary>C: <c>get_current_debug_location</c>: <c>debug_location (void)</c></summary>
    internal DebugLocation GetCurrentDebugLocation() => throw Seam.NotPorted("lexer.c", "get_current_debug_location");

    /// <summary>C: <c>report_errors_at_current_line</c>: <c>void (void)</c></summary>
    internal void ReportErrorsAtCurrentLine() => throw Seam.NotPorted("lexer.c", "report_errors_at_current_line");

    /// <summary>C: <c>get_error_report_debug_location</c>: <c>debug_location (void)</c></summary>
    internal DebugLocation GetErrorReportDebugLocation() => throw Seam.NotPorted("lexer.c", "get_error_report_debug_location");

    /// <summary>C: <c>get_current_line_start</c>: <c>int32 (void)</c></summary>
    internal int GetCurrentLineStart() => throw Seam.NotPorted("lexer.c", "get_current_line_start");

    /// <summary>C: <c>get_brief_location</c>: <c>brief_location (ErrorPosition *)</c></summary>
    internal BriefLocation GetBriefLocation(ref ErrorPosition errpos) => throw Seam.NotPorted("lexer.c", "get_brief_location");

    /// <summary>C: <c>export_brief_location</c>: <c>void (brief_location, ErrorPosition *)</c></summary>
    internal void ExportBriefLocation(BriefLocation loc, ref ErrorPosition errpos) => throw Seam.NotPorted("lexer.c", "export_brief_location");

    /// <summary>C: <c>static print_hash</c>: <c>void (void)</c></summary>
    internal void PrintHash() => throw Seam.NotPorted("lexer.c", "print_hash");

    /// <summary>C: <c>static reached_new_line</c>: <c>void (void)</c></summary>
    internal void ReachedNewLine() => throw Seam.NotPorted("lexer.c", "reached_new_line");

    /// <summary>C: <c>static new_syntax_line</c>: <c>void (void)</c></summary>
    internal void NewSyntaxLine() => throw Seam.NotPorted("lexer.c", "new_syntax_line");

    /// <summary>C: <c>static pow10_cheap</c>: <c>double (int)</c></summary>
    internal double Pow10Cheap(int expo) => throw Seam.NotPorted("lexer.c", "pow10_cheap");

    /// <summary>C: <c>static construct_float</c>: <c>int32 (int, double, double, int)</c></summary>
    internal int ConstructFloat(int signbit, double intv, double fracv, int expo) => throw Seam.NotPorted("lexer.c", "construct_float");

    /// <summary>C: <c>static construct_double</c>: <c>int32 (int, int, double, double, int)</c></summary>
    internal int ConstructDouble(int wanthigh, int signbit, double intv, double fracv, int expo) => throw Seam.NotPorted("lexer.c", "construct_double");

    /// <summary>C: <c>static begin_buffering_file</c>: <c>void (int, int)</c></summary>
    internal void BeginBufferingFile(int i, int file_no) => throw Seam.NotPorted("lexer.c", "begin_buffering_file");

    /// <summary>C: <c>static create_char_pipeline</c>: <c>void (void)</c></summary>
    internal void CreateCharPipeline() => throw Seam.NotPorted("lexer.c", "create_char_pipeline");

    /// <summary>C: <c>static get_next_char_from_pipeline</c>: <c>int (void)</c></summary>
    internal int GetNextCharFromPipeline() => throw Seam.NotPorted("lexer.c", "get_next_char_from_pipeline");

    /// <summary>C: <c>static get_next_char_from_string</c>: <c>int (void)</c></summary>
    internal int GetNextCharFromString() => throw Seam.NotPorted("lexer.c", "get_next_char_from_string");

    /// <summary>C: <c>release_token_texts</c>: <c>void (void)</c></summary>
    internal void ReleaseTokenTexts() => throw Seam.NotPorted("lexer.c", "release_token_texts");

    /// <summary>C: <c>put_token_back</c>: <c>void (void)</c></summary>
    internal void PutTokenBack() => throw Seam.NotPorted("lexer.c", "put_token_back");

    /// <summary>C: <c>static lexaddc</c>: <c>void (char)</c></summary>
    internal void Lexaddc(sbyte ch) => throw Seam.NotPorted("lexer.c", "lexaddc");

    /// <summary>C: <c>static lexdelc</c>: <c>void (void)</c></summary>
    internal void Lexdelc() => throw Seam.NotPorted("lexer.c", "lexdelc");

    /// <summary>C: <c>static lexlastc</c>: <c>char (void)</c></summary>
    internal sbyte Lexlastc() => throw Seam.NotPorted("lexer.c", "lexlastc");

    /// <summary>C: <c>static lexadds</c>: <c>void (char *)</c></summary>
    internal void Lexadds(CStr str) => throw Seam.NotPorted("lexer.c", "lexadds");

    /// <summary>C: <c>get_next_token</c>: <c>void (void)</c></summary>
    internal void GetNextToken() => throw Seam.NotPorted("lexer.c", "get_next_token");

    /// <summary>C: <c>restart_lexer</c>: <c>void (char *, char *)</c></summary>
    internal void RestartLexer(CStr lexical_source, CStr name) => throw Seam.NotPorted("lexer.c", "restart_lexer");

    /// <summary>C: <c>init_lexer_vars</c>: <c>void (void)</c></summary>
    internal void InitLexerVars() => throw Seam.NotPorted("lexer.c", "init_lexer_vars");

    /// <summary>C: <c>lexer_begin_prepass</c>: <c>void (void)</c></summary>
    internal void LexerBeginPrepass() => throw Seam.NotPorted("lexer.c", "lexer_begin_prepass");

    /// <summary>C: <c>lexer_begin_pass</c>: <c>void (void)</c></summary>
    internal void LexerBeginPass() => throw Seam.NotPorted("lexer.c", "lexer_begin_pass");

    /// <summary>C: <c>lexer_endpass</c>: <c>void (void)</c></summary>
    internal void LexerEndpass() => throw Seam.NotPorted("lexer.c", "lexer_endpass");

    /// <summary>C: <c>lexer_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void LexerAllocateArrays() => throw Seam.NotPorted("lexer.c", "lexer_allocate_arrays");

    /// <summary>C: <c>lexer_free_arrays</c>: <c>void (void)</c></summary>
    internal void LexerFreeArrays() => throw Seam.NotPorted("lexer.c", "lexer_free_arrays");

}
