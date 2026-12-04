// Ported from Inform 6.45: text.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>uchar * low_strings</c></summary>
    internal CStr LowStrings;

    /// <summary>C: <c>int32 low_strings_top</c></summary>
    internal int LowStringsTop;

    /// <summary>C: <c>static memory_list low_strings_memlist</c></summary>
    internal MemoryList LowStringsMemlist = new();

    /// <summary>C: <c>int32 static_strings_extent</c></summary>
    internal int StaticStringsExtent;

    /// <summary>C: <c>uchar * static_strings_area</c></summary>
    internal CStr StaticStringsArea;

    /// <summary>C: <c>memory_list static_strings_area_memlist</c></summary>
    internal MemoryList StaticStringsAreaMemlist = new();

    /// <summary>C: <c>static char * all_text</c></summary>
    internal CStr AllText;

    /// <summary>C: <c>static memory_list all_text_memlist</c></summary>
    internal MemoryList AllTextMemlist = new();

    /// <summary>C: <c>static int32 all_text_top</c></summary>
    internal int AllTextTop;

    /// <summary>C: <c>int abbrevs_lookup_table_made</c></summary>
    internal int AbbrevsLookupTableMade;

    /// <summary>C: <c>int[256] abbrevs_lookup</c></summary>
    internal int[] AbbrevsLookup = new int[256];

    /// <summary>C: <c>int no_abbreviations</c></summary>
    internal int NoAbbreviations;

    /// <summary>C: <c>int no_strings</c></summary>
    internal int NoStrings;

    /// <summary>C: <c>int no_dynamic_strings</c></summary>
    internal int NoDynamicStrings;

    /// <summary>C: <c>int no_unicode_chars</c></summary>
    internal int NoUnicodeChars;

    /// <summary>C: <c>int no_user_strings</c></summary>
    internal int NoUserStrings;

    /// <summary>C: <c>huffentity_t * huff_entities</c></summary>
    internal Huffentity[] HuffEntities = null!;

    /// <summary>C: <c>static huffentity_t ** hufflist</c></summary>
    internal Huffentity[][] Hufflist = null!;

    /// <summary>C: <c>int no_huff_entities</c></summary>
    internal int NoHuffEntities;

    /// <summary>C: <c>int huff_unicode_start</c></summary>
    internal int HuffUnicodeStart;

    /// <summary>C: <c>int huff_abbrev_start</c></summary>
    internal int HuffAbbrevStart;

    /// <summary>C: <c>int huff_dynam_start</c></summary>
    internal int HuffDynamStart;

    /// <summary>C: <c>int huff_entity_root</c></summary>
    internal int HuffEntityRoot;

    /// <summary>C: <c>int done_compression</c></summary>
    internal int DoneCompression;

    /// <summary>C: <c>int32 compression_table_size</c></summary>
    internal int CompressionTableSize;

    /// <summary>C: <c>int32 compression_string_size</c></summary>
    internal int CompressionStringSize;

    /// <summary>C: <c>int32 * compressed_offsets</c></summary>
    internal int[] CompressedOffsets = null!;

    /// <summary>C: <c>static memory_list compressed_offsets_memlist</c></summary>
    internal MemoryList CompressedOffsetsMemlist = new();

    /// <summary>C: <c>unicode_usage_t * unicode_usage_entries</c></summary>
    internal UnicodeUsage[] UnicodeUsageEntries = null!;

    /// <summary>C: <c>static memory_list unicode_usage_entries_memlist</c></summary>
    internal MemoryList UnicodeUsageEntriesMemlist = new();

    /// <summary>C: <c>static int[64] unicode_usage_hash</c></summary>
    internal int[] UnicodeUsageHash = new int[64];

    /// <summary>C: <c>abbreviation * abbreviations</c></summary>
    internal Abbreviation[] Abbreviations = null!;

    /// <summary>C: <c>static memory_list abbreviations_memlist</c></summary>
    internal MemoryList AbbreviationsMemlist = new();

    /// <summary>C: <c>static int32 abbreviations_totaltext</c></summary>
    internal int AbbreviationsTotaltext;

    /// <summary>C: <c>static char * abbreviations_text</c></summary>
    internal CStr AbbreviationsText;

    /// <summary>C: <c>static memory_list abbreviations_text_memlist</c></summary>
    internal MemoryList AbbreviationsTextMemlist = new();

    /// <summary>C: <c>static int * abbreviations_optimal_parse_schedule</c></summary>
    internal int[] AbbreviationsOptimalParseSchedule = null!;

    /// <summary>C: <c>static memory_list abbreviations_optimal_parse_schedule_memlist</c></summary>
    internal MemoryList AbbreviationsOptimalParseScheduleMemlist = new();

    /// <summary>C: <c>static int * abbreviations_optimal_parse_scores</c></summary>
    internal int[] AbbreviationsOptimalParseScores = null!;

    /// <summary>C: <c>static memory_list abbreviations_optimal_parse_scores_memlist</c></summary>
    internal MemoryList AbbreviationsOptimalParseScoresMemlist = new();

    /// <summary>C: <c>int32 total_chars_trans</c></summary>
    internal int TotalCharsTrans;

    /// <summary>C: <c>int32 total_bytes_trans</c></summary>
    internal int TotalBytesTrans;

    /// <summary>C: <c>int32 zchars_trans_in_last_string</c></summary>
    internal int ZcharsTransInLastString;

    /// <summary>C: <c>static int32 total_zchars_trans</c></summary>
    internal int TotalZcharsTrans;

    /// <summary>C: <c>static int[3] zchars_out_buffer</c></summary>
    internal int[] ZcharsOutBuffer = new int[3];

    /// <summary>C: <c>static int zob_index</c></summary>
    internal int ZobIndex;

    /// <summary>C: <c>uchar * translated_text</c></summary>
    internal CStr TranslatedText;

    /// <summary>C: <c>static memory_list translated_text_memlist</c></summary>
    internal MemoryList TranslatedTextMemlist = new();

    /// <summary>C: <c>static char * temp_symbol</c></summary>
    internal CStr TempSymbol;

    /// <summary>C: <c>static memory_list temp_symbol_memlist</c></summary>
    internal MemoryList TempSymbolMemlist = new();

    /// <summary>C: <c>static int32 text_out_pos</c></summary>
    internal int TextOutPos;

    /// <summary>C: <c>static int32 text_out_limit</c></summary>
    internal int TextOutLimit;

    /// <summary>C: <c>static int text_out_overflow</c></summary>
    internal int TextOutOverflow;

    /// <summary>C: <c>static char * opttext</c></summary>
    internal CStr Opttext;

    /// <summary>C: <c>static int32 opttextlen</c></summary>
    internal int Opttextlen;

    /// <summary>C: <c>static tlb * tlbtab</c></summary>
    internal Tlb[] Tlbtab = null!;

    /// <summary>C: <c>static memory_list tlbtab_memlist</c></summary>
    internal MemoryList TlbtabMemlist = new();

    /// <summary>C: <c>static int32 no_occs</c></summary>
    internal int NoOccs;

    /// <summary>C: <c>static int32 * grandtable</c></summary>
    internal int[] Grandtable = null!;

    /// <summary>C: <c>static int32 * grandflags</c></summary>
    internal int[] Grandflags = null!;

    /// <summary>C: <c>static int32 MAX_BESTYET</c></summary>
    internal int MAX_BESTYET;

    /// <summary>C: <c>static optab * bestyet</c></summary>
    internal Optab[] Bestyet = null!;

    /// <summary>C: <c>static optab * bestyet2</c></summary>
    internal Optab[] Bestyet2 = null!;

    /// <summary>C: <c>static int pass_no</c></summary>
    internal int PassNo;

    /// <summary>C: <c>uchar * dictionary</c></summary>
    internal CStr Dictionary;

    /// <summary>C: <c>static memory_list dictionary_memlist</c></summary>
    internal MemoryList DictionaryMemlist = new();

    /// <summary>C: <c>int32 dictionary_top</c></summary>
    internal int DictionaryTop;

    /// <summary>C: <c>int dict_entries</c></summary>
    internal int DictEntries;

    /// <summary>C: <c>static memory_list prepared_sort_memlist</c></summary>
    internal MemoryList PreparedSortMemlist = new();

    /// <summary>C: <c>static uchar * prepared_sort</c></summary>
    internal CStr PreparedSort;

    /// <summary>C: <c>static int prepared_dictflags_pos</c></summary>
    internal int PreparedDictflagsPos;

    /// <summary>C: <c>static int prepared_dictflags_neg</c></summary>
    internal int PreparedDictflagsNeg;

    /// <summary>C: <c>static int root</c></summary>
    internal int Root;

    /// <summary>C: <c>static dict_tree_node * dtree</c></summary>
    internal DictTreeNode[] Dtree = null!;

    /// <summary>C: <c>static memory_list dtree_memlist</c></summary>
    internal MemoryList DtreeMemlist = new();

    /// <summary>C: <c>static uchar * dict_sort_codes</c></summary>
    internal CStr DictSortCodes;

    /// <summary>C: <c>static memory_list dict_sort_codes_memlist</c></summary>
    internal MemoryList DictSortCodesMemlist = new();

    /// <summary>C: <c>int * final_dict_order</c></summary>
    internal int[] FinalDictOrder = null!;

    /// <summary>C: <c>static int fdo_count</c></summary>
    internal int FdoCount;

    /// <summary>C: <c>static memory_list dict_show_buf_memlist</c></summary>
    internal MemoryList DictShowBufMemlist = new();

    /// <summary>C: <c>static char * dict_show_buf</c></summary>
    internal CStr DictShowBuf;

    /// <summary>C: <c>static int dict_show_len</c></summary>
    internal int DictShowLen;

    /// <summary>C: <c>static int dict_show_linelen</c></summary>
    internal int DictShowLinelen;

    /// <summary>C: <c>static make_abbrevs_lookup</c>: <c>void (void)</c></summary>
    internal void MakeAbbrevsLookup() => throw Seam.NotPorted("text.c", "make_abbrevs_lookup");

    /// <summary>C: <c>static try_abbreviations_from</c>: <c>int (uchar *, int, int)</c></summary>
    internal int TryAbbreviationsFrom(CStr text, int i, int from) => throw Seam.NotPorted("text.c", "try_abbreviations_from");

    /// <summary>C: <c>make_abbreviation</c>: <c>void (char *)</c></summary>
    internal void MakeAbbreviation(CStr text) => throw Seam.NotPorted("text.c", "make_abbreviation");

    /// <summary>C: <c>abbreviation_text</c>: <c>char *(int)</c></summary>
    internal CStr AbbreviationText(int num) => throw Seam.NotPorted("text.c", "abbreviation_text");

    /// <summary>C: <c>compile_string</c>: <c>int32 (char *, int)</c></summary>
    internal int CompileString(CStr b, int strctx) => throw Seam.NotPorted("text.c", "compile_string");

    /// <summary>C: <c>static write_z_char_z</c>: <c>void (int)</c></summary>
    internal void WriteZCharZ(int i) => throw Seam.NotPorted("text.c", "write_z_char_z");

    /// <summary>C: <c>static write_zscii</c>: <c>void (int)</c></summary>
    internal void WriteZscii(int zsc) => throw Seam.NotPorted("text.c", "write_zscii");

    /// <summary>C: <c>static end_z_chars</c>: <c>void (void)</c></summary>
    internal void EndZChars() => throw Seam.NotPorted("text.c", "end_z_chars");

    /// <summary>C: <c>static write_z_char_g</c>: <c>void (int)</c></summary>
    internal void WriteZCharG(int i) => throw Seam.NotPorted("text.c", "write_z_char_g");

    /// <summary>C: <c>static zchar_weight</c>: <c>int (int)</c></summary>
    internal int ZcharWeight(int c) => throw Seam.NotPorted("text.c", "zchar_weight");

    /// <summary>C: <c>translate_text</c>: <c>int32 (int32, char *, int)</c></summary>
    internal int TranslateText(int p_limit, CStr s_text, int strctx) => throw Seam.NotPorted("text.c", "translate_text");

    /// <summary>C: <c>static unicode_entity_index</c>: <c>int (int32)</c></summary>
    internal int UnicodeEntityIndex(int unicode) => throw Seam.NotPorted("text.c", "unicode_entity_index");

    /// <summary>C: <c>compress_game_text</c>: <c>void (void)</c></summary>
    internal void CompressGameText() => throw Seam.NotPorted("text.c", "compress_game_text");

    /// <summary>C: <c>static compress_makebits</c>: <c>void (int, int, int, huffbitlist_t *)</c></summary>
    internal void CompressMakebits(int entnum, int depth, int prevbit, ref Huffbitlist bits) => throw Seam.NotPorted("text.c", "compress_makebits");

    /// <summary>C: <c>static optab_copy</c>: <c>void (optab *, const optab *)</c></summary>
    internal void OptabCopy(ref Optab dest, in Optab src) => throw Seam.NotPorted("text.c", "optab_copy");

    /// <summary>C: <c>static optimise_pass</c>: <c>void (void)</c></summary>
    internal void OptimisePass() => throw Seam.NotPorted("text.c", "optimise_pass");

    /// <summary>C: <c>static any_overlap</c>: <c>int (char *, char *)</c></summary>
    internal int AnyOverlap(CStr s1, CStr s2) => throw Seam.NotPorted("text.c", "any_overlap");

    /// <summary>C: <c>optimise_abbreviations</c>: <c>void (void)</c></summary>
    internal void OptimiseAbbreviations() => throw Seam.NotPorted("text.c", "optimise_abbreviations");

    /// <summary>C: <c>compare_sorts</c>: <c>int (uchar *, uchar *)</c></summary>
    internal int CompareSorts(CStr d1, CStr d2) => throw Seam.NotPorted("text.c", "compare_sorts");

    /// <summary>C: <c>copy_sorts</c>: <c>void (uchar *, uchar *)</c></summary>
    internal void CopySorts(CStr d1, CStr d2) => throw Seam.NotPorted("text.c", "copy_sorts");

    /// <summary>C: <c>static dictionary_prepare_z</c>: <c>void (char *, uchar *)</c></summary>
    internal void DictionaryPrepareZ(CStr dword, CStr optresult) => throw Seam.NotPorted("text.c", "dictionary_prepare_z");

    /// <summary>C: <c>static dictionary_prepare_g</c>: <c>void (char *, uchar *)</c></summary>
    internal void DictionaryPrepareG(CStr dword, CStr optresult) => throw Seam.NotPorted("text.c", "dictionary_prepare_g");

    /// <summary>C: <c>dictionary_prepare</c>: <c>void (char *, uchar *)</c></summary>
    internal void DictionaryPrepare(CStr dword, CStr optresult) => throw Seam.NotPorted("text.c", "dictionary_prepare");

    /// <summary>C: <c>static dictionary_begin_pass</c>: <c>void (void)</c></summary>
    internal void DictionaryBeginPass() => throw Seam.NotPorted("text.c", "dictionary_begin_pass");

    /// <summary>C: <c>static recursively_sort</c>: <c>void (int)</c></summary>
    internal void RecursivelySort(int node) => throw Seam.NotPorted("text.c", "recursively_sort");

    /// <summary>C: <c>sort_dictionary</c>: <c>void (void)</c></summary>
    internal void SortDictionary() => throw Seam.NotPorted("text.c", "sort_dictionary");

    /// <summary>C: <c>dictionary_find</c>: <c>int (char *)</c></summary>
    internal int DictionaryFind(CStr dword) => throw Seam.NotPorted("text.c", "dictionary_find");

    /// <summary>C: <c>dictionary_add</c>: <c>int (char *, int, int, int)</c></summary>
    internal int DictionaryAdd(CStr dword, int flag1, int flag2, int flag3) => throw Seam.NotPorted("text.c", "dictionary_add");

    /// <summary>C: <c>dictionary_set_verb_number</c>: <c>void (int, int)</c></summary>
    internal void DictionarySetVerbNumber(int dictword, int infverb) => throw Seam.NotPorted("text.c", "dictionary_set_verb_number");

    /// <summary>C: <c>static buf_clear</c>: <c>void ()</c></summary>
    internal void BufClear() => throw Seam.NotPorted("text.c", "buf_clear");

    /// <summary>C: <c>static buf_put_byte</c>: <c>void (uchar)</c></summary>
    internal void BufPutByte(byte c) => throw Seam.NotPorted("text.c", "buf_put_byte");

    /// <summary>C: <c>static buf_put_bytes</c>: <c>void (char *)</c></summary>
    internal void BufPutBytes(CStr str) => throw Seam.NotPorted("text.c", "buf_put_bytes");

    /// <summary>C: <c>static buf_term</c>: <c>void ()</c></summary>
    internal void BufTerm() => throw Seam.NotPorted("text.c", "buf_term");

    /// <summary>C: <c>static show_uchar</c>: <c>int (uint32)</c></summary>
    internal int ShowUchar(uint c) => throw Seam.NotPorted("text.c", "show_uchar");

    /// <summary>C: <c>static dictword_to_text</c>: <c>void (uchar *, char *)</c></summary>
    internal void DictwordToText(CStr p, CStr results) => throw Seam.NotPorted("text.c", "dictword_to_text");

    /// <summary>C: <c>print_dict_word</c>: <c>void (int)</c></summary>
    internal void PrintDictWord(int node) => throw Seam.NotPorted("text.c", "print_dict_word");

    /// <summary>C: <c>static recursively_show_z</c>: <c>void (int, int)</c></summary>
    internal void RecursivelyShowZ(int node, int level) => throw Seam.NotPorted("text.c", "recursively_show_z");

    /// <summary>C: <c>static recursively_show_g</c>: <c>void (int, int)</c></summary>
    internal void RecursivelyShowG(int node, int level) => throw Seam.NotPorted("text.c", "recursively_show_g");

    /// <summary>C: <c>static show_alphabet</c>: <c>void (int)</c></summary>
    internal void ShowAlphabet(int i) => throw Seam.NotPorted("text.c", "show_alphabet");

    /// <summary>C: <c>show_dictionary</c>: <c>void (int)</c></summary>
    internal void ShowDictionary(int level) => throw Seam.NotPorted("text.c", "show_dictionary");

    /// <summary>C: <c>write_dictionary_to_transcript</c>: <c>void (void)</c></summary>
    internal void WriteDictionaryToTranscript() => throw Seam.NotPorted("text.c", "write_dictionary_to_transcript");

    /// <summary>C: <c>show_unicode_translation_table</c>: <c>void (void)</c></summary>
    internal void ShowUnicodeTranslationTable() => throw Seam.NotPorted("text.c", "show_unicode_translation_table");

    /// <summary>C: <c>init_text_vars</c>: <c>void (void)</c></summary>
    internal void InitTextVars() => throw Seam.NotPorted("text.c", "init_text_vars");

    /// <summary>C: <c>text_begin_pass</c>: <c>void (void)</c></summary>
    internal void TextBeginPass() => throw Seam.NotPorted("text.c", "text_begin_pass");

    /// <summary>C: <c>text_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void TextAllocateArrays() => throw Seam.NotPorted("text.c", "text_allocate_arrays");

    /// <summary>C: <c>extract_all_text</c>: <c>void (void)</c></summary>
    internal void ExtractAllText() => throw Seam.NotPorted("text.c", "extract_all_text");

    /// <summary>C: <c>text_free_arrays</c>: <c>void (void)</c></summary>
    internal void TextFreeArrays() => throw Seam.NotPorted("text.c", "text_free_arrays");

    /// <summary>C: <c>ao_free_arrays</c>: <c>void (void)</c></summary>
    internal void AoFreeArrays() => throw Seam.NotPorted("text.c", "ao_free_arrays");

}
