// Ported from Inform 6.45: symbols.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int no_symbols</c></summary>
    internal int NoSymbols;

    /// <summary>C: <c>int no_named_constants</c></summary>
    internal int NoNamedConstants;

    /// <summary>C: <c>symbolinfo * symbols</c></summary>
    internal Symbolinfo[] Symbols = null!;

    /// <summary>C: <c>static memory_list symbols_memlist</c></summary>
    internal MemoryList SymbolsMemlist = new();

    /// <summary>C: <c>symboldebuginfo * symbol_debug_info</c></summary>
    internal Symboldebuginfo[] SymbolDebugInfo = null!;

    /// <summary>C: <c>static memory_list symbol_debug_info_memlist</c></summary>
    internal MemoryList SymbolDebugInfoMemlist = new();

    /// <summary>C: <c>static char * temp_symbol_buf</c></summary>
    internal CStr TempSymbolBuf;

    /// <summary>C: <c>static memory_list temp_symbol_buf_memlist</c></summary>
    internal MemoryList TempSymbolBufMemlist = new();

    /// <summary>C: <c>static char * symbols_free_space</c></summary>
    internal CStr SymbolsFreeSpace;

    /// <summary>C: <c>static char * symbols_ceiling</c></summary>
    internal CStr SymbolsCeiling;

    /// <summary>C: <c>static char ** symbol_name_space_chunks</c></summary>
    internal CStr[] SymbolNameSpaceChunks = null!;

    /// <summary>C: <c>static int no_symbol_name_space_chunks</c></summary>
    internal int NoSymbolNameSpaceChunks;

    /// <summary>C: <c>static memory_list symbol_name_space_chunks_memlist</c></summary>
    internal MemoryList SymbolNameSpaceChunksMemlist = new();

    /// <summary>C: <c>static value_pair_t * symbol_replacements</c></summary>
    internal ValuePair[] SymbolReplacements = null!;

    /// <summary>C: <c>static int symbol_replacements_count</c></summary>
    internal int SymbolReplacementsCount;

    /// <summary>C: <c>static int symbol_replacements_size</c></summary>
    internal int SymbolReplacementsSize;

    /// <summary>C: <c>static keyvalue_pair_t * symbol_definitions</c> (initialized)</summary>
    internal KeyvaluePair[] SymbolDefinitions = null!;

    /// <summary>C: <c>static int symbol_definitions_count</c> (initialized)</summary>
    internal int SymbolDefinitionsCount;

    /// <summary>C: <c>static int symbol_definitions_size</c> (initialized)</summary>
    internal int SymbolDefinitionsSize;

    /// <summary>C: <c>static int32 * start_of_list</c></summary>
    internal int[] StartOfList = null!;

    /// <summary>C: <c>int[128] case_conversion_grid</c></summary>
    internal int[] CaseConversionGrid = new int[128];

    /// <summary>C: <c>int32 * individual_name_strings</c></summary>
    internal int[] IndividualNameStrings = null!;

    /// <summary>C: <c>int32 * action_name_strings</c></summary>
    internal int[] ActionNameStrings = null!;

    /// <summary>C: <c>int32 * attribute_name_strings</c></summary>
    internal int[] AttributeNameStrings = null!;

    /// <summary>C: <c>int32 * array_name_strings</c></summary>
    internal int[] ArrayNameStrings = null!;

    /// <summary>C: <c>int track_unused_routines</c></summary>
    internal int TrackUnusedRoutines;

    /// <summary>C: <c>int df_dont_note_global_symbols</c></summary>
    internal int DfDontNoteGlobalSymbols;

    /// <summary>C: <c>static int df_tables_closed</c></summary>
    internal int DfTablesClosed;

    /// <summary>C: <c>static df_function_t ** df_functions</c></summary>
    internal DfFunction[][] DfFunctions = null!;

    /// <summary>C: <c>static df_function_t * df_functions_head</c></summary>
    internal DfFunction[] DfFunctionsHead = null!;

    /// <summary>C: <c>static df_function_t * df_functions_tail</c></summary>
    internal DfFunction[] DfFunctionsTail = null!;

    /// <summary>C: <c>static df_function_t * df_iterator</c></summary>
    internal DfFunction[] DfIterator = null!;

    /// <summary>C: <c>static df_function_t ** df_functions_sorted</c></summary>
    internal DfFunction[][] DfFunctionsSorted = null!;

    /// <summary>C: <c>static int df_functions_sorted_count</c></summary>
    internal int DfFunctionsSortedCount;

    /// <summary>C: <c>static df_reference_t ** df_symbol_map</c></summary>
    internal DfReference[][] DfSymbolMap = null!;

    /// <summary>C: <c>static df_function_t * df_current_function</c></summary>
    internal DfFunction[] DfCurrentFunction = null!;

    /// <summary>C: <c>static char * df_current_function_name</c></summary>
    internal CStr DfCurrentFunctionName;

    /// <summary>C: <c>static uint32 df_current_function_addr</c></summary>
    internal uint DfCurrentFunctionAddr;

    /// <summary>C: <c>uint32 df_total_size_before_stripping</c></summary>
    internal uint DfTotalSizeBeforeStripping;

    /// <summary>C: <c>uint32 df_total_size_after_stripping</c></summary>
    internal uint DfTotalSizeAfterStripping;

    /// <summary>C: <c>static init_symbol_banks</c>: <c>void (void)</c></summary>
    internal void InitSymbolBanks() => throw Seam.NotPorted("symbols.c", "init_symbol_banks");

    /// <summary>C: <c>static make_case_conversion_grid</c>: <c>void (void)</c></summary>
    internal void MakeCaseConversionGrid() => throw Seam.NotPorted("symbols.c", "make_case_conversion_grid");

    /// <summary>C: <c>hash_code_from_string</c>: <c>int (char *)</c></summary>
    internal int HashCodeFromString(CStr p) => throw Seam.NotPorted("symbols.c", "hash_code_from_string");

    /// <summary>C: <c>strcmpcis</c>: <c>int (char *, char *)</c></summary>
    internal int Strcmpcis(CStr p, CStr q) => throw Seam.NotPorted("symbols.c", "strcmpcis");

    /// <summary>C: <c>add_config_symbol_definition</c>: <c>void (char *, int32)</c></summary>
    internal void AddConfigSymbolDefinition(CStr symbol, int value) => throw Seam.NotPorted("symbols.c", "add_config_symbol_definition");

    /// <summary>C: <c>get_symbol_index</c>: <c>int (char *)</c></summary>
    internal int GetSymbolIndex(CStr p) => throw Seam.NotPorted("symbols.c", "get_symbol_index");

    /// <summary>C: <c>symbol_index</c>: <c>int (char *, int, int *)</c></summary>
    internal int SymbolIndex(CStr p, int hashcode, ref int created) => throw Seam.NotPorted("symbols.c", "symbol_index");

    /// <summary>C: <c>end_symbol_scope</c>: <c>void (int, int)</c></summary>
    internal void EndSymbolScope(int k, int neveruse) => throw Seam.NotPorted("symbols.c", "end_symbol_scope");

    /// <summary>C: <c>typename</c>: <c>char *(int)</c></summary>
    internal CStr Typename(int type) => throw Seam.NotPorted("symbols.c", "typename");

    /// <summary>C: <c>static describe_flags</c>: <c>void (int)</c></summary>
    internal void DescribeFlags(int flags) => throw Seam.NotPorted("symbols.c", "describe_flags");

    /// <summary>C: <c>describe_symbol</c>: <c>void (int)</c></summary>
    internal void DescribeSymbol(int k) => throw Seam.NotPorted("symbols.c", "describe_symbol");

    /// <summary>C: <c>list_symbols</c>: <c>void (int)</c></summary>
    internal void ListSymbols(int level) => throw Seam.NotPorted("symbols.c", "list_symbols");

    /// <summary>C: <c>check_warn_symbol_type</c>: <c>void (const assembly_operand *, int, int, char *)</c></summary>
    internal void CheckWarnSymbolType(in AssemblyOperand AO, int wanttype, int wanttype2, CStr context) => throw Seam.NotPorted("symbols.c", "check_warn_symbol_type");

    /// <summary>C: <c>check_warn_symbol_has_metaclass</c>: <c>void (const assembly_operand *, char *)</c></summary>
    internal void CheckWarnSymbolHasMetaclass(in AssemblyOperand AO, CStr context) => throw Seam.NotPorted("symbols.c", "check_warn_symbol_has_metaclass");

    /// <summary>C: <c>issue_unused_warnings</c>: <c>void (void)</c></summary>
    internal void IssueUnusedWarnings() => throw Seam.NotPorted("symbols.c", "issue_unused_warnings");

    /// <summary>C: <c>issue_debug_symbol_warnings</c>: <c>void (void)</c></summary>
    internal void IssueDebugSymbolWarnings() => throw Seam.NotPorted("symbols.c", "issue_debug_symbol_warnings");

    /// <summary>C: <c>write_the_identifier_names</c>: <c>void (void)</c></summary>
    internal void WriteTheIdentifierNames() => throw Seam.NotPorted("symbols.c", "write_the_identifier_names");

    /// <summary>C: <c>write_debug_information_for_actions</c>: <c>void (void)</c></summary>
    internal void WriteDebugInformationForActions() => throw Seam.NotPorted("symbols.c", "write_debug_information_for_actions");

    /// <summary>C: <c>static assign_symbol_base</c>: <c>void (int, int32, int)</c></summary>
    internal void AssignSymbolBase(int index, int value, int type) => throw Seam.NotPorted("symbols.c", "assign_symbol_base");

    /// <summary>C: <c>assign_symbol</c>: <c>void (int, int32, int)</c></summary>
    internal void AssignSymbol(int index, int value, int type) => throw Seam.NotPorted("symbols.c", "assign_symbol");

    /// <summary>C: <c>assign_marked_symbol</c>: <c>void (int, int, int32, int)</c></summary>
    internal void AssignMarkedSymbol(int index, int marker, int value, int type) => throw Seam.NotPorted("symbols.c", "assign_marked_symbol");

    /// <summary>C: <c>static emit_debug_information_for_predefined_symbol</c>: <c>void (char *, int32, int32, int)</c></summary>
    internal void EmitDebugInformationForPredefinedSymbol(CStr name, int symbol, int value, int type) => throw Seam.NotPorted("symbols.c", "emit_debug_information_for_predefined_symbol");

    /// <summary>C: <c>static create_symbol</c>: <c>void (char *, int32, int)</c></summary>
    internal void CreateSymbol(CStr p, int value, int type) => throw Seam.NotPorted("symbols.c", "create_symbol");

    /// <summary>C: <c>static create_rsymbol</c>: <c>void (char *, int, int)</c></summary>
    internal void CreateRsymbol(CStr p, int value, int type) => throw Seam.NotPorted("symbols.c", "create_rsymbol");

    /// <summary>C: <c>static stockup_symbols</c>: <c>void (void)</c></summary>
    internal void StockupSymbols() => throw Seam.NotPorted("symbols.c", "stockup_symbols");

    /// <summary>C: <c>add_symbol_replacement_mapping</c>: <c>void (int, int)</c></summary>
    internal void AddSymbolReplacementMapping(int original, int renamed) => throw Seam.NotPorted("symbols.c", "add_symbol_replacement_mapping");

    /// <summary>C: <c>find_symbol_replacement</c>: <c>int (int *)</c></summary>
    internal int FindSymbolReplacement(ref int value) => throw Seam.NotPorted("symbols.c", "find_symbol_replacement");

    /// <summary>C: <c>df_note_function_start</c>: <c>void (char *, uint32, int, brief_location)</c></summary>
    internal void DfNoteFunctionStart(CStr name, uint address, int embedded_flag, BriefLocation source_line) => throw Seam.NotPorted("symbols.c", "df_note_function_start");

    /// <summary>C: <c>df_note_function_end</c>: <c>void (uint32)</c></summary>
    internal void DfNoteFunctionEnd(uint endaddress) => throw Seam.NotPorted("symbols.c", "df_note_function_end");

    /// <summary>C: <c>static df_function_for_address</c>: <c>df_function_t *(uint32)</c></summary>
    internal DfFunction[] DfFunctionForAddress(uint address) => throw Seam.NotPorted("symbols.c", "df_function_for_address");

    /// <summary>C: <c>df_note_function_symbol</c>: <c>void (int)</c></summary>
    internal void DfNoteFunctionSymbol(int symbol) => throw Seam.NotPorted("symbols.c", "df_note_function_symbol");

    /// <summary>C: <c>locate_dead_functions</c>: <c>void (void)</c></summary>
    internal void LocateDeadFunctions() => throw Seam.NotPorted("symbols.c", "locate_dead_functions");

    /// <summary>C: <c>df_stripped_address_for_address</c>: <c>uint32 (uint32)</c></summary>
    internal uint DfStrippedAddressForAddress(uint addr) => throw Seam.NotPorted("symbols.c", "df_stripped_address_for_address");

    /// <summary>C: <c>df_stripped_offset_for_code_offset</c>: <c>uint32 (uint32, int *)</c></summary>
    internal uint DfStrippedOffsetForCodeOffset(uint offset, ref int stripped) => throw Seam.NotPorted("symbols.c", "df_stripped_offset_for_code_offset");

    /// <summary>C: <c>df_prepare_function_iterate</c>: <c>void (void)</c></summary>
    internal void DfPrepareFunctionIterate() => throw Seam.NotPorted("symbols.c", "df_prepare_function_iterate");

    /// <summary>C: <c>df_next_function_iterate</c>: <c>uint32 (int *)</c></summary>
    internal uint DfNextFunctionIterate(ref int funcused) => throw Seam.NotPorted("symbols.c", "df_next_function_iterate");

    /// <summary>C: <c>init_symbols_vars</c>: <c>void (void)</c></summary>
    internal void InitSymbolsVars() => throw Seam.NotPorted("symbols.c", "init_symbols_vars");

    /// <summary>C: <c>symbols_begin_pass</c>: <c>void (void)</c></summary>
    internal void SymbolsBeginPass() => throw Seam.NotPorted("symbols.c", "symbols_begin_pass");

    /// <summary>C: <c>symbols_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void SymbolsAllocateArrays() => throw Seam.NotPorted("symbols.c", "symbols_allocate_arrays");

    /// <summary>C: <c>symbols_free_arrays</c>: <c>void (void)</c></summary>
    internal void SymbolsFreeArrays() => throw Seam.NotPorted("symbols.c", "symbols_free_arrays");

}
