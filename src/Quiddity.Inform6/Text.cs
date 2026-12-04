// Ported from Inform 6.45: text.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

// "text" : Text translation, the abbreviations optimiser, the dictionary

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>uchar * low_strings</c>: allocated to low_strings_top.</summary>
    internal CStr LowStrings;

    /// <summary>C: <c>int32 low_strings_top</c></summary>
    internal int LowStringsTop;

    /// <summary>C: <c>static memory_list low_strings_memlist</c></summary>
    internal MemoryList LowStringsMemlist = new();

    /// <summary>C: <c>int32 static_strings_extent</c>: number of bytes of static strings made so far.</summary>
    internal int StaticStringsExtent;

    /// <summary>C: <c>uchar * static_strings_area</c>: the static strings area so far.</summary>
    internal CStr StaticStringsArea;

    /// <summary>C: <c>memory_list static_strings_area_memlist</c></summary>
    internal MemoryList StaticStringsAreaMemlist = new();

    /// <summary>C: <c>static char * all_text</c>: the entire text of the game, when it is being recorded.</summary>
    internal CStr AllText;

    /// <summary>C: <c>static memory_list all_text_memlist</c></summary>
    internal MemoryList AllTextMemlist = new();

    /// <summary>C: <c>static int32 all_text_top</c></summary>
    internal int AllTextTop;

    /// <summary>
    /// C: <c>int abbrevs_lookup_table_made</c>: the abbreviations lookup table is constructed
    /// when the first non-abbreviation string is translated: this flag is TRUE after that.
    /// </summary>
    internal int AbbrevsLookupTableMade;

    /// <summary>
    /// C: <c>int[256] abbrevs_lookup</c>: once constructed, abbrevs_lookup[n] is the smallest
    /// number of any abbreviation beginning with ASCII character n, or -1 if none do.
    /// </summary>
    internal int[] AbbrevsLookup = new int[256];

    /// <summary>C: <c>int no_abbreviations</c>: number of abbreviations defined so far.</summary>
    internal int NoAbbreviations;

    // Glulx string compression storage

    /// <summary>C: <c>int no_strings</c>: number of strings in the static strings area.</summary>
    internal int NoStrings;

    /// <summary>C: <c>int no_dynamic_strings</c>: the highest @.. string escape used, plus one.</summary>
    internal int NoDynamicStrings;

    /// <summary>C: <c>int no_unicode_chars</c>: number of distinct Unicode chars used (beyond 0xFF).</summary>
    internal int NoUnicodeChars;

    /// <summary>C: <c>int no_user_strings</c>: number of strings defined in user code (not the veneer).</summary>
    internal int NoUserStrings;

    /// <summary>C: <c>huffentity_t * huff_entities</c>: the characters, abbreviations, @.. escapes and the terminator.</summary>
    internal Huffentity[] HuffEntities = null!;

    /// <summary>
    /// C: <c>static huffentity_t ** hufflist</c>: copy of the list, for sorting. Upstream holds
    /// pointers into <see cref="HuffEntities"/>; here, their indexes in it.
    /// </summary>
    internal int[] Hufflist = null!;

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

    /// <summary>C: <c>int32 compression_table_size</c>: length of the Huffman table, in bytes.</summary>
    internal int CompressionTableSize;

    /// <summary>C: <c>int32 compression_string_size</c>: length of the compressed string data, in bytes.</summary>
    internal int CompressionStringSize;

    /// <summary>
    /// C: <c>int32 * compressed_offsets</c>: the beginning of every string in the game,
    /// relative to the beginning of the Huffman table.
    /// </summary>
    internal int[] CompressedOffsets = null!;

    /// <summary>C: <c>static memory_list compressed_offsets_memlist</c></summary>
    internal MemoryList CompressedOffsetsMemlist = new();

    /// <summary>C: <c>unicode_usage_t * unicode_usage_entries</c></summary>
    internal UnicodeUsage[] UnicodeUsageEntries = null!;

    /// <summary>C: <c>static memory_list unicode_usage_entries_memlist</c></summary>
    internal MemoryList UnicodeUsageEntriesMemlist = new();

    private const int UNICODE_HASH_BUCKETS = 64;

    /// <summary>C: <c>static int[64] unicode_usage_hash</c></summary>
    internal int[] UnicodeUsageHash = new int[64];

    // Abbreviation arrays

    /// <summary>C: <c>abbreviation * abbreviations</c></summary>
    internal Abbreviation[] Abbreviations = null!;

    /// <summary>C: <c>static memory_list abbreviations_memlist</c></summary>
    internal MemoryList AbbreviationsMemlist = new();

    /// <summary>C: <c>static int32 abbreviations_totaltext</c></summary>
    internal int AbbreviationsTotaltext;

    /// <summary>C: <c>static char * abbreviations_text</c>: the text of the abbreviations declared.</summary>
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

    /// <summary>C: <c>int32 total_chars_trans</c>: number of ASCII chars of text in.</summary>
    internal int TotalCharsTrans;

    /// <summary>C: <c>int32 total_bytes_trans</c>: number of bytes of Z-code text out.</summary>
    internal int TotalBytesTrans;

    /// <summary>C: <c>int32 zchars_trans_in_last_string</c>: number of Z-chars in the last string.</summary>
    internal int ZcharsTransInLastString;

    /// <summary>C: <c>static int32 total_zchars_trans</c></summary>
    internal int TotalZcharsTrans;

    /// <summary>C: <c>static int[3] zchars_out_buffer</c>: a buffer of 3 Z-chars, written as a 2-byte word when full.</summary>
    internal int[] ZcharsOutBuffer = new int[3];

    /// <summary>C: <c>static int zob_index</c>: index (0 to 2) into it.</summary>
    internal int ZobIndex;

    /// <summary>C: <c>uchar * translated_text</c>: translated strings until they are moved into the static strings area.</summary>
    internal CStr TranslatedText;

    /// <summary>C: <c>static memory_list translated_text_memlist</c></summary>
    internal MemoryList TranslatedTextMemlist = new();

    /// <summary>C: <c>static char * temp_symbol</c>: temporary symbol name used while processing "@(...)".</summary>
    internal CStr TempSymbol;

    /// <summary>C: <c>static memory_list temp_symbol_memlist</c></summary>
    internal MemoryList TempSymbolMemlist = new();

    /// <summary>C: <c>static int32 text_out_pos</c>: the next position to write translated text to.</summary>
    internal int TextOutPos;

    /// <summary>C: <c>static int32 text_out_limit</c>: the upper limit of text_out_pos (or -1 for none).</summary>
    internal int TextOutLimit;

    /// <summary>C: <c>static int text_out_overflow</c></summary>
    internal int TextOutOverflow;

    // ------------------------------------------------------------------------
    //   Prepare the abbreviations lookup table (used to speed up abbreviation
    //   detection in text translation).  We first bubble-sort the abbrevs into
    //   alphabetical order (this is necessary for the detection algorithm to
    //   to work).
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static make_abbrevs_lookup</c></summary>
    internal void MakeAbbrevsLookup()
    {
        int bubble_sort, j, k;
        CStr p1, p2;
        do
        {
            bubble_sort = FALSE;
            for (j = 0; j < NoAbbreviations; j++)
                for (k = j + 1; k < NoAbbreviations; k++)
                {
                    p1 = AbbreviationText(j);
                    p2 = AbbreviationText(k);
                    if (C.Strcmp(p1, p2) < 0)
                    {
                        var temp = Abbreviations[j];
                        Abbreviations[j] = Abbreviations[k];
                        Abbreviations[k] = temp;
                        bubble_sort = TRUE;
                    }
                }
        } while (bubble_sort != 0);

        for (j = NoAbbreviations - 1; j >= 0; j--)
        {
            p1 = AbbreviationText(j);
            AbbrevsLookup[p1[0]] = j;
            Abbreviations[j].Freq = 0;
        }
        AbbrevsLookupTableMade = TRUE;
    }

    // ------------------------------------------------------------------------
    //   Search the abbreviations lookup table. The return value is -1 if there
    //   is no match. If there is a match, the text to be abbreviated out is
    //   over-written by a string of chars with "ASCII" value 1, and the
    //   abbreviation number is returned. In Glulx, we do not do this
    //   overwriting with 1's.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static try_abbreviations_from</c></summary>
    internal int TryAbbreviationsFrom(CStr text, int i, int from)
    {
        int j, k;
        CStr p;
        byte c;
        c = text[i];
        for (j = from; j < NoAbbreviations; j++)
        {
            p = AbbreviationsText + Abbreviations[j].Textpos;
            if (c != p[0]) break;
            if (text[i + 1] == p[1])
            {
                for (k = 2; p[k] != 0; k++)
                    if (text[i + k] != p[k]) goto NotMatched;
                if (GlulxMode == 0)
                {
                    for (k = 0; p[k] != 0; k++) text[i + k] = 1;
                }
                Abbreviations[j].Freq++;
                return j;
            }
        NotMatched:;
        }
        return -1;
    }

    /// <summary>C: <c>make_abbreviation</c>: create an abbreviation.</summary>
    internal void MakeAbbreviation(CStr text)
    {
        int alen;
        int pos;

        /* If -e mode is off, we won't waste space creating an abbreviation entry. */
        if (EconomySwitch == 0)
            return;

        alen = C.Strlen(text);
        pos = AbbreviationsTotaltext;

        EnsureMemoryListAvailable(AbbreviationsMemlist, NoAbbreviations + 1);
        EnsureMemoryListAvailable(AbbreviationsTextMemlist, pos + alen + 1);

        C.Strcpy(AbbreviationsText + pos, text);
        AbbreviationsTotaltext += alen + 1;

        Abbreviations[NoAbbreviations].Textpos = pos;
        Abbreviations[NoAbbreviations].Textlen = alen;
        Abbreviations[NoAbbreviations].Value = CompileString(text, STRCTX_ABBREV);
        Abbreviations[NoAbbreviations].Freq = 0;

        /*   The quality is the number of Z-chars saved by using this
             abbreviation: note that it takes 2 Z-chars to print it.  */

        Abbreviations[NoAbbreviations].Quality = ZcharsTransInLastString - 2;

        if (Abbreviations[NoAbbreviations].Quality <= 0)
        {
            WarningNamed("Abbreviation does not save any characters:", text);
        }

        NoAbbreviations++;
    }

    /// <summary>
    /// C: <c>abbreviation_text</c>: a pointer to the (uncompressed) abbreviation text, valid
    /// only until the next make_abbreviation() call.
    /// </summary>
    internal CStr AbbreviationText(int num)
    {
        if (num < 0 || num >= NoAbbreviations)
        {
            CompilerError("Invalid abbrev for abbreviation_text()");
            return "";
        }

        return AbbreviationsText + Abbreviations[num].Textpos;
    }

    // ------------------------------------------------------------------------
    //   The front end routine for text translation.
    //   strctx indicates the purpose of the string.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>compile_string</c></summary>
    internal int CompileString(CStr b, int strctx)
    {
        int i, j, k;
        int in_low_memory;

        if (ExecutionNeverReachesHere != 0)
        {
            /* No need to put strings into gametext.txt or the static/low
               strings areas. */
            if (strctx == STRCTX_GAME || strctx == STRCTX_GAMEOPC || strctx == STRCTX_LOWSTRING || strctx == STRCTX_INFIX)
            {
                return 0;
            }
        }

        /* In Z-code, abbreviations go in the low memory pool (0x100). So
           do strings explicitly defined with the Lowstring directive.
           (In Glulx, the in_low_memory flag is ignored.) */
        in_low_memory = (strctx == STRCTX_ABBREV || strctx == STRCTX_LOWSTRING) ? TRUE : FALSE;

        if (GlulxMode == 0 && in_low_memory != 0)
        {
            k = TranslateText(-1, b, strctx);
            if (k < 0)
            {
                Error("text translation failed");
                k = 0;
            }
            EnsureMemoryListAvailable(LowStringsMemlist, LowStringsTop + k);
            C.Memcpy(LowStrings + LowStringsTop, TranslatedText, k);
            j = LowStringsTop;
            LowStringsTop += k;
            return 0x21 + (j / 2);
        }

        if (GlulxMode != 0 && DoneCompression != 0)
            CompilerError("Tried to add a string after compression was done.");

        i = TranslateText(-1, b, strctx);
        if (i < 0)
        {
            Error("text translation failed");
            i = 0;
        }

        /* Insert null bytes as needed to ensure that the next static string
           also occurs at an address expressible as a packed address */

        if (GlulxMode == 0)
        {
            int textalign;
            if (OddevenPackingSwitch != 0)
                textalign = ScaleFactor * 2;
            else
                textalign = ScaleFactor;
            while ((i % textalign) != 0)
            {
                EnsureMemoryListAvailable(TranslatedTextMemlist, i + 2);
                TranslatedText[i++] = 0;
                TranslatedText[i++] = 0;
            }
        }

        j = StaticStringsExtent;

        EnsureMemoryListAvailable(StaticStringsAreaMemlist, StaticStringsExtent + i);
        for (var c = 0; c < i; c++, StaticStringsExtent++)
            StaticStringsArea[StaticStringsExtent] = TranslatedText[c];

        if (GlulxMode == 0)
        {
            return j / ScaleFactor;
        }
        else
        {
            /* The marker value is a one-based string number. (We reserve zero
               to mean "not a string at all". */
            return ++NoStrings;
        }
    }

    // ------------------------------------------------------------------------
    //   Output a single Z-character into the buffer, and flush it if full
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static write_z_char_z</c></summary>
    internal void WriteZCharZ(int i)
    {
        uint j;
        TotalZcharsTrans++;
        ZcharsOutBuffer[ZobIndex++] = i % 32;
        if (ZobIndex != 3) return;
        ZobIndex = 0;
        j = (uint)(ZcharsOutBuffer[0] * 0x0400 + ZcharsOutBuffer[1] * 0x0020
           + ZcharsOutBuffer[2]);

        if (TextOutLimit >= 0)
        {
            if (TextOutPos + 2 > TextOutLimit)
            {
                TextOutOverflow = TRUE;
                return;
            }
        }
        else
        {
            EnsureMemoryListAvailable(TranslatedTextMemlist, TextOutPos + 2);
        }

        TranslatedText[TextOutPos++] = (byte)(j / 256); TranslatedText[TextOutPos++] = (byte)(j % 256);
        TotalBytesTrans += 2;
    }

    /// <summary>C: <c>static write_zscii</c></summary>
    internal void WriteZscii(int zsc)
    {
        int lookup_value, in_alphabet;

        if (zsc == ' ')
        {
            WriteZCharZ(0);
            return;
        }

        if (zsc < 0x100) lookup_value = ZsciiToAlphabetGrid[zsc];

        else lookup_value = -1;

        if (lookup_value >= 0)
        {
            AlphabetUsed[lookup_value] = TRUE;
            in_alphabet = lookup_value / 26;
            if (in_alphabet == 1) WriteZCharZ(4);  /* SHIFT to A1 */
            if (in_alphabet == 2) WriteZCharZ(5);  /* SHIFT to A2 */
            WriteZCharZ(lookup_value % 26 + 6);
        }
        else
        {
            WriteZCharZ(5); WriteZCharZ(6);
            WriteZCharZ(zsc / 32); WriteZCharZ(zsc % 32);
        }
    }

    // ------------------------------------------------------------------------
    //   Finish a Z-coded string, padding out with Z-char 5s if necessary and
    //   setting the "end" bit on the final 2-byte word
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static end_z_chars</c></summary>
    internal void EndZChars()
    {
        ZcharsTransInLastString = TotalZcharsTrans - ZcharsTransInLastString;
        while (ZobIndex != 0) WriteZCharZ(5);
        if (TextOutPos < 2)
        {
            /* Something went wrong. */
            TextOutOverflow = TRUE;
            return;
        }
        TranslatedText[TextOutPos - 2] += 128;
    }

    /// <summary>C: <c>static write_z_char_g</c>: Glulx handles this much more simply; compression is done elsewhere.</summary>
    internal void WriteZCharG(int i)
    {
        if (TextOutLimit >= 0)
        {
            if (TextOutPos + 1 > TextOutLimit)
            {
                TextOutOverflow = TRUE;
                return;
            }
        }
        else
        {
            EnsureMemoryListAvailable(TranslatedTextMemlist, TextOutPos + 1);
        }
        TotalZcharsTrans++;
        TranslatedText[TextOutPos++] = (byte)i;
        TotalBytesTrans++;
    }

    /// <summary>C: <c>static zchar_weight</c>: the weight, in units, of a character handled by the Z-Machine.</summary>
    internal int ZcharWeight(int c)
    {
        int lookup;
        if (c == ' ') return 1;
        lookup = IsoToAlphabetGrid[c];
        if (lookup < 0) return 4;
        if (lookup < 26) return 1;
        return 2;
    }

    /// <summary>Writes "@" and a letter, then the four "digits" A to P of j, in Glulx.</summary>
    private void WriteGlulxEscape(int letter, int j)
    {
        WriteZCharG('@');
        WriteZCharG(letter);
        WriteZCharG('A' + ((j >> 12) & 0x0F));
        WriteZCharG('A' + ((j >> 8) & 0x0F));
        WriteZCharG('A' + ((j >> 4) & 0x0F));
        WriteZCharG('A' + ((j) & 0x0F));
    }

    /// <summary>Reads the symbol or number of an "@(...)" escape, as upstream does in both branches of translate_text.</summary>
    private int ParseDynamicStringEscape(CStr text_in, ref int i)
    {
        int len = 0, digits = 0, j;
        i += 2;
        /* This accepts "12xyz" as a symbol, which it really isn't,
           but that just means it won't be found. */
        while (text_in[i] == '_' || C.Isalnum(text_in[i]))
        {
            var ch = (sbyte)text_in[i++];
            if (C.Isdigit(ch)) digits++;
            EnsureMemoryListAvailable(TempSymbolMemlist, len + 1);
            TempSymbol[len++] = (byte)ch;
        }
        EnsureMemoryListAvailable(TempSymbolMemlist, len + 1);
        TempSymbol[len] = 0;
        j = -1;
        /* We would like to parse temp_symbol as *either* a decimal
           number or a constant symbol. */
        if (text_in[i] != ')' || len == 0)
        {
            Error("'@(...)' abbreviation must contain a symbol");
        }
        else if (digits == len)
        {
            /* all digits; parse as decimal */
            j = C.Atoi(TempSymbol);
        }
        else
        {
            int sym = GetSymbolIndex(TempSymbol);
            if (sym < 0 || (Symbols[sym].Flags & UNKNOWN_SFLAG) != 0 || Symbols[sym].Type != CONSTANT_T || Symbols[sym].Marker != 0)
            {
                ErrorNamed("'@(...)' abbreviation expected a known constant value, but contained", TempSymbol);
            }
            else
            {
                Symbols[sym].Flags |= USED_SFLAG;
                j = Symbols[sym].Value;
            }
        }
        return j;
    }

    // ------------------------------------------------------------------------
    //   The main routine "text.c" provides to the rest of Inform: the text
    //   translator. s_text is the source text and the return value is the
    //   number of bytes translated, stored in translated_text.
    //
    //   If p_limit is >= 0, the text length will not exceed that many bytes.
    //   If the translation tries to overflow this boundary, the return value
    //   will be -1.
    //
    //   Note that the source text may be corrupted by this routine.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>translate_text</c></summary>
    internal int TranslateText(int p_limit, CStr s_text, int strctx)
    {
        int i, j, k, in_alphabet, lookup_value, is_abbreviation;
        int unicode; int zscii;
        CStr text_in;

        if (p_limit >= 0)
        {
            EnsureMemoryListAvailable(TranslatedTextMemlist, p_limit);
        }

        /* For STRCTX_ABBREV, the string being translated is itself an
           abbreviation string, so it can't make use of abbreviations. The
           compiler has historically set this flag for the Lowstring
           directive as well. */
        is_abbreviation = (strctx == STRCTX_ABBREV || strctx == STRCTX_LOWSTRING) ? TRUE : FALSE;

        text_in = s_text;
        TextOutPos = 0;
        TextOutLimit = p_limit;
        TextOutOverflow = FALSE;

        /*  Remember the Z-chars total so that later we can subtract to find the
            number of Z-chars translated on this string                          */

        ZcharsTransInLastString = TotalZcharsTrans;

        /*  Start with the Z-characters output buffer empty                      */

        ZobIndex = 0;

        if (VeneerMode == 0)
        {
            NoUserStrings++;
        }

        /*  If this is the first text translated since the abbreviations were
            declared, and if some were declared, then it's time to make the
            lookup table for abbreviations (except if the text being translated
            is itself the text of an abbreviation currently being defined)     */

        if ((AbbrevsLookupTableMade == 0) && (NoAbbreviations > 0)
            && (is_abbreviation == 0))
            MakeAbbrevsLookup();

        /*  If we're storing the whole game text to memory, then add this text.
            We will put two newlines between each text and four at the very end.
            (The optimise code does a lot of sloppy text[i+2], so the extra
            two newlines past all_text_top are necessary.) */

        if ((is_abbreviation == 0) && (StoreTheText != 0))
        {
            int addlen = C.Strlen(s_text);
            EnsureMemoryListAvailable(AllTextMemlist, AllTextTop + addlen + 5);
            C.Sprintf(AllText + AllTextTop, "%s\n\n\n\n", s_text);
            /* Advance past two newlines. */
            AllTextTop += addlen + 2;
        }

        if (TranscriptSwitch != 0)
        {
            /* Omit veneer strings, unless we're using the new transcript format, which includes everything. */
            if ((VeneerMode == 0) || TRANSCRIPT_FORMAT == 1)
            {
                int label = strctx;
                if (VeneerMode != 0)
                {
                    if (label == STRCTX_GAME)
                        label = STRCTX_VENEER;
                    else if (label == STRCTX_GAMEOPC)
                        label = STRCTX_VENEEROPC;
                }
                WriteToTranscriptFile(s_text, label);
            }
        }

        /* Computing the optimal way to parse strings to insert abbreviations with dynamic programming
           (ref: R.A. Wagner , "Common phrases and minimum-space text storage", Commun. ACM, 16 (3) (1973))
           We compute this optimal way here; it's stored in abbreviations_optimal_parse_schedule */
        if (EconomySwitch != 0)
        {
            CStr q; byte c;
            int l, min_score, from;
            int text_in_length;

            text_in_length = C.Strlen(text_in);
            EnsureMemoryListAvailable(AbbreviationsOptimalParseScheduleMemlist, text_in_length);
            EnsureMemoryListAvailable(AbbreviationsOptimalParseScoresMemlist, text_in_length + 1);

            AbbreviationsOptimalParseScores[text_in_length] = 0;
            for (j = text_in_length - 1; j >= 0; j--)
            {
                /* Initial values: empty schedule, score = just write the letter without abbreviating. */
                AbbreviationsOptimalParseSchedule[j] = -1;
                min_score = ZcharWeight(text_in[j]) + AbbreviationsOptimalParseScores[j + 1];
                /* If there's an abbreviation starting with that letter... */
                if ((from = AbbrevsLookup[text_in[j]]) != -1)
                {
                    c = text_in[j];
                    /* Loop on all abbreviations starting with what is in c. */
                    for (k = from; k < NoAbbreviations; k++)
                    {
                        q = AbbreviationsText + Abbreviations[k].Textpos;
                        if (c != q[0]) break;
                        /* Let's compare; we also keep track of the length of the abbreviation. */
                        for (l = 1; q[l] != 0; l++)
                        {
                            if (text_in[j + l] != q[l]) { goto NotMatched; }
                        }
                        /* We have a match (length l), but is it smaller in size? */
                        if (min_score > 2 + AbbreviationsOptimalParseScores[j + l])
                        {
                            /* It is indeed smaller, so let's write it down in our schedule. */
                            min_score = 2 + AbbreviationsOptimalParseScores[j + l];
                            AbbreviationsOptimalParseSchedule[j] = k;
                        }
                    NotMatched:;
                    }
                }
                /* We gave it our best, this is the smallest we got. */
                AbbreviationsOptimalParseScores[j] = min_score;
            }
        }

        if (GlulxMode == 0)
        {
            /*  The empty string of Z-text is illegal, since it can't carry an end
                bit: so we translate an empty string of ASCII text to just the
                pad character 5.  Printing this causes nothing to appear on screen. */

            if (text_in[0] == 0) WriteZCharZ(5);

            /*  Loop through the characters of the null-terminated input text: note
                that if 1 is written over a character in the input text, it is
                afterwards ignored  */

            for (i = 0; text_in[i] != 0; i++)
            {
                TotalCharsTrans++;

                /*  Contract ".  " into ". " if double-space-removing switch set:
                    likewise "?  " and "!  " if the setting is high enough */

                if ((DoubleSpaceSetting >= 1)
                    && (text_in[i + 1] == ' ') && (text_in[i + 2] == ' '))
                {
                    if (text_in[i] == '.') text_in[i + 2] = 1;
                    if (DoubleSpaceSetting >= 2)
                    {
                        if (text_in[i] == '?') text_in[i + 2] = 1;
                        if (text_in[i] == '!') text_in[i + 2] = 1;
                    }
                }

                /*  Try abbreviations if the economy switch set. Look at the
                    abbreviation schedule to see if we should abbreviate here.
                    If we have already replaced the char by a '1', it means we're
                    in the middle of an abbreviation; don't try to abbreviate then. */
                if ((EconomySwitch != 0) && (is_abbreviation == 0) && text_in[i] != 1 &&
                    ((j = AbbreviationsOptimalParseSchedule[i]) != -1))
                {
                    /* Fill with 1s, which will get ignored by everyone else. */
                    var p = AbbreviationText(j);
                    for (k = 0; p[k] != 0; k++) text_in[i + k] = 1;
                    /* Actually write the abbreviation in the story file. */
                    Abbreviations[j].Freq++;
                    /* Abbreviations run from MAX_DYNAMIC_STRINGS to 96. */
                    j += MAX_DYNAMIC_STRINGS;
                    WriteZCharZ(j / 32 + 1); WriteZCharZ(j % 32);
                }

                /* If Unicode switch set, use text_to_unicode to perform UTF-8
                   decoding */
                if (CharacterSetUnicode != 0 && (text_in[i] & 0x80) != 0)
                {
                    unicode = TextToUnicode(text_in + i);
                    zscii = UnicodeToZscii(unicode);
                    if (zscii != 5) WriteZscii(zscii);
                    else
                    {
                        UnicodeCharError(
                            "Character can only be used if declared in advance as part of 'Zcharacter table':", unicode);
                    }
                    i += TextualFormLength - 1;
                    continue;
                }

                /*  '@' is the escape character in Inform string notation: the various
                    possibilities are:

                        @@decimalnumber  :  write this ZSCII char (0 to 1023)
                        @twodigits or    :  write the abbreviation string with this
                        @(digits)               decimal number
                        @(symbol)        :  write the abbreviation string with this
                                                (constant) value
                        @accentcode      :  this accented character: e.g.,
                                                for @'e write an E-acute
                        @{...}           :  this Unicode char (in hex)          */

                if (text_in[i] == '@')
                {
                    if (text_in[i + 1] == '(')
                    {
                        /*   @(...) (dynamic string)   */
                        j = ParseDynamicStringEscape(text_in, ref i);
                        if (GlulxMode == 0 && j >= 96)
                        {
                            ErrorMaxDynamicStrings(j);
                            j = -1;
                        }
                        if (j >= MAX_DYNAMIC_STRINGS)
                        {
                            ErrorMaxDynamicStrings(j);
                            j = -1;
                        }
                        if (j >= 0)
                        {
                            WriteZCharZ(j / 32 + 1); WriteZCharZ(j % 32);
                        }
                        else
                        {
                            WriteZCharZ(' '); /* error fallback */
                        }
                    }
                    else if (C.Isdigit(text_in[i + 1]))
                    {
                        int d1, d2;

                        /*   @.. (dynamic string)   */

                        d1 = CharacterDigitValue[text_in[i + 1]];
                        d2 = CharacterDigitValue[text_in[i + 2]];
                        if ((d1 == 127) || (d1 >= 10) || (d2 == 127) || (d2 >= 10))
                            Error("'@..' must have two decimal digits");
                        else
                        {
                            if (strctx == STRCTX_ABBREV || strctx == STRCTX_LOWSTRING)
                                Warning("The Z-machine standard does not allow dynamic strings inside an abbreviation or dynamic string.");
                            j = d1 * 10 + d2;
                            if (GlulxMode == 0 && j >= 96)
                            {
                                ErrorMaxDynamicStrings(j);
                                j = -1;
                            }
                            if (j >= MAX_DYNAMIC_STRINGS)
                            {
                                /* Shouldn't get here with two digits */
                                ErrorMaxDynamicStrings(j);
                                j = -1;
                            }
                            i += 2;
                            if (j >= 0)
                            {
                                WriteZCharZ(j / 32 + 1); WriteZCharZ(j % 32);
                            }
                            else
                            {
                                WriteZCharZ(' '); /* error fallback */
                            }
                        }
                    }
                    else
                    {
                        /*   A string escape specifying an unusual character   */
                        /*   Handles @@decimalnumber, @accentcode, @{...}  */

                        unicode = TextToUnicode(text_in + i);
                        zscii = UnicodeToZscii(unicode);
                        /* Prevent ~ and ^ from being translated to double-quote
                           and new-line, as they ordinarily would be */
                        if (zscii == 94)
                        {
                            WriteZCharZ(5); WriteZCharZ(6);
                            WriteZCharZ(94 / 32); WriteZCharZ(94 % 32);
                        }
                        else if (zscii == 126)
                        {
                            WriteZCharZ(5); WriteZCharZ(6);
                            WriteZCharZ(126 / 32); WriteZCharZ(126 % 32);
                        }
                        else if (zscii != 5)
                        {
                            WriteZscii(zscii);
                        }
                        else
                        {
                            UnicodeCharError(
                                "Character can only be used if declared in advance as part of 'Zcharacter table':", unicode);
                        }
                        i += TextualFormLength - 1;
                    }
                }
                else
                {
                    /*  Skip a character which has been over-written with the null
                        value 1 earlier on  */

                    if (text_in[i] != 1)
                    {
                        if (text_in[i] == ' ') WriteZCharZ(0);
                        else
                        {
                            j = text_in[i];
                            lookup_value = IsoToAlphabetGrid[j];
                            if (lookup_value < 0)
                            {
                                /*  The character isn't in the standard alphabets,
                                    so we have to use the ZSCII 4-char sequence */

                                if (lookup_value == -5)
                                {
                                    /*  Character isn't in the ZSCII set at all */

                                    unicode = IsoToUnicode(j);
                                    UnicodeCharError(
                                        "Character can only be used if declared in advance as part of 'Zcharacter table':", unicode);
                                    WriteZscii(0x200 + unicode / 0x100);
                                    WriteZscii(0x300 + unicode % 0x100);
                                }
                                else WriteZscii(-lookup_value);
                            }
                            else
                            {
                                /*  The character is in one of the standard
                                    alphabets: write a SHIFT to temporarily change
                                    alphabet if it isn't in alphabet 0, then write
                                    the Z-char */

                                AlphabetUsed[lookup_value] = TRUE;
                                in_alphabet = lookup_value / 26;
                                if (in_alphabet == 1) WriteZCharZ(4);  /* SHIFT to A1 */
                                if (in_alphabet == 2) WriteZCharZ(5);  /* SHIFT to A2 */
                                WriteZCharZ(lookup_value % 26 + 6);
                            }
                        }
                    }
                }
            }

            /*  Flush the Z-characters output buffer and set the "end" bit  */

            EndZChars();
        }
        else
        {
            /* The text storage here is, of course, temporary. Compression
               will occur when we're finished compiling, so that all the
               clever Huffman stuff will work.
               In the stored text, we use "@@" to indicate @,
               "@0" to indicate a zero byte,
               "@ANNNN" to indicate an abbreviation,
               "@DNNNN" to indicate a dynamic string thing.
               "@UNNNN" to indicate a four-byte Unicode value (0x100 or higher).
               (NNNN is a four-digit hex number using the letters A-P... an
               ugly representation but a convenient one.)
            */

            for (i = 0; text_in[i] != 0; i++)
            {
                /*  Contract ".  " into ". " if double-space-removing switch set:
                    likewise "?  " and "!  " if the setting is high enough. */
                if ((DoubleSpaceSetting >= 1)
                    && (text_in[i + 1] == ' ') && (text_in[i + 2] == ' '))
                {
                    if (text_in[i] == '.'
                        || (DoubleSpaceSetting >= 2
                            && (text_in[i] == '?' || text_in[i] == '!')))
                    {
                        text_in[i + 1] = text_in[i];
                        i++;
                    }
                }

                TotalCharsTrans++;

                /*  Try abbreviations if the economy switch set. We have to be in
                    compression mode too, since the abbreviation mechanism is part
                    of string decompression. */

                if ((EconomySwitch != 0) && (CompressionSwitch != 0) && (is_abbreviation == 0)
                    && ((k = AbbrevsLookup[text_in[i]]) != -1)
                    && ((j = TryAbbreviationsFrom(text_in, i, k)) != -1))
                {
                    var cx = AbbreviationText(j);
                    i += C.Strlen(cx) - 1;
                    WriteGlulxEscape('A', j);
                }
                else if (text_in[i] == '@')
                {
                    if (text_in[i + 1] == '(')
                    {
                        j = ParseDynamicStringEscape(text_in, ref i);
                        if (j >= MAX_DYNAMIC_STRINGS)
                        {
                            ErrorMaxDynamicStrings(j);
                            j = -1;
                        }
                        if (j + 1 >= NoDynamicStrings)
                            NoDynamicStrings = j + 1;
                        if (j >= 0)
                        {
                            WriteGlulxEscape('D', j);
                        }
                        else
                        {
                            WriteZCharG(' '); /* error fallback */
                        }
                    }
                    else if (C.Isdigit(text_in[i + 1]))
                    {
                        int d1, d2;
                        d1 = CharacterDigitValue[text_in[i + 1]];
                        d2 = CharacterDigitValue[text_in[i + 2]];
                        if ((d1 == 127) || (d1 >= 10) || (d2 == 127) || (d2 >= 10))
                        {
                            Error("'@..' must have two decimal digits");
                        }
                        else
                        {
                            if (CompressionSwitch == 0)
                                Warning("'@..' print variable will not work in non-compressed string; substituting '   '.");
                            i += 2;
                            j = d1 * 10 + d2;
                            if (j >= MAX_DYNAMIC_STRINGS)
                            {
                                ErrorMaxDynamicStrings(j);
                                j = -1;
                            }
                            if (j + 1 >= NoDynamicStrings)
                                NoDynamicStrings = j + 1;
                            if (j >= 0)
                            {
                                WriteGlulxEscape('D', j);
                            }
                            else
                            {
                                WriteZCharG(' '); /* error fallback */
                            }
                        }
                    }
                    else
                    {
                        unicode = TextToUnicode(text_in + i);
                        i += TextualFormLength - 1;
                        if (unicode == '@' || unicode == '\0')
                        {
                            WriteZCharG('@');
                            WriteZCharG(unicode != 0 ? '@' : '0');
                        }
                        else if (unicode >= 0 && unicode < 256)
                        {
                            WriteZCharG(unicode);
                        }
                        else
                        {
                            WriteGlulxUnicode(unicode);
                        }
                    }
                }
                else if (text_in[i] == '^')
                    WriteZCharG(0x0A);
                else if (text_in[i] == '~')
                    WriteZCharG('"');
                else if (CharacterSetUnicode != 0)
                {
                    if ((text_in[i] & 0x80) != 0)
                    {
                        unicode = TextToUnicode(text_in + i);
                        i += TextualFormLength - 1;
                        if (unicode >= 0 && unicode < 256)
                        {
                            WriteZCharG(unicode);
                        }
                        else
                        {
                            WriteGlulxUnicode(unicode);
                        }
                    }
                    else
                    {
                        WriteZCharG(text_in[i]);
                    }
                }
                else
                {
                    unicode = IsoToUnicodeGrid[text_in[i]];
                    if (unicode >= 0 && unicode < 256)
                    {
                        WriteZCharG(unicode);
                    }
                    else
                    {
                        WriteGlulxUnicode(unicode);
                    }
                }
            }
            WriteZCharG(0);
            ZcharsTransInLastString = TotalZcharsTrans - ZcharsTransInLastString;
        }

        if (TextOutOverflow != 0)
            return -1;
        else
            return TextOutPos;
    }

    /// <summary>The Glulx handling of a character beyond Latin-1, common to three places in translate_text.</summary>
    private void WriteGlulxUnicode(int unicode)
    {
        if (CompressionSwitch == 0)
        {
            Warning("Unicode characters will not work in non-compressed string; substituting '?'.");
            WriteZCharG('?');
        }
        else
        {
            var j = UnicodeEntityIndex(unicode);
            WriteGlulxEscape('U', j);
        }
    }

    /// <summary>C: <c>static unicode_entity_index</c></summary>
    internal int UnicodeEntityIndex(int unicode)
    {
        int j;
        int buck = unicode % UNICODE_HASH_BUCKETS;

        for (j = UnicodeUsageHash[buck]; j >= 0; j = UnicodeUsageEntries[j].Next)
        {
            if (UnicodeUsageEntries[j].Ch == unicode)
                break;
        }
        if (j < 0)
        {
            EnsureMemoryListAvailable(UnicodeUsageEntriesMemlist, NoUnicodeChars + 1);
            j = NoUnicodeChars++;
            UnicodeUsageEntries[j].Ch = unicode;
            UnicodeUsageEntries[j].Next = UnicodeUsageHash[buck];
            UnicodeUsageHash[buck] = j;
        }

        return j;
    }

    // ------------------------------------------------------------------------
    //   Glulx compression code
    // ------------------------------------------------------------------------

    /// <summary>
    /// Reads the next entity of the not-yet-compressed text in the static strings area, as
    /// the two loops of compress_game_text do: returns false when the escape is not yet
    /// complete (upstream's <c>continue</c>).
    /// </summary>
    private bool NextUncompressedEntity(ref int ix, ref int ch, ref int escapelen, ref int escapetype, ref int escapeval, ref int done)
    {
        ch = StaticStringsArea[ix];
        ix++;
        if (ix > StaticStringsExtent || ch < 0)
            CompilerError("Read too much not-yet-compressed text.");
        if (escapelen == -1)
        {
            escapelen = 0;
            if (ch == '@')
            {
                ch = '@';
            }
            else if (ch == '0')
            {
                ch = '\0';
            }
            else if (ch == 'A' || ch == 'D' || ch == 'U')
            {
                escapelen = 4;
                escapetype = ch;
                escapeval = 0;
                return false;
            }
            else
            {
                CompilerError("Strange @ escape in processed text.");
            }
        }
        else if (escapelen != 0)
        {
            escapeval = (escapeval << 4) | ((ch - 'A') & 0x0F);
            escapelen--;
            if (escapelen == 0)
            {
                if (escapetype == 'A')
                {
                    ch = HuffAbbrevStart + escapeval;
                }
                else if (escapetype == 'D')
                {
                    ch = HuffDynamStart + escapeval;
                }
                else if (escapetype == 'U')
                {
                    ch = HuffUnicodeStart + escapeval;
                }
                else
                {
                    CompilerError("Strange @ escape in processed text.");
                }
            }
            else
                return false;
        }
        else
        {
            if (ch == '@')
            {
                escapelen = -1;
                return false;
            }
            if (ch == 0)
            {
                ch = 256;
                done = TRUE;
            }
        }
        return true;
    }

    /// <summary>C: <c>compress_game_text</c>: the compressor. This uses the usual Huffman compression algorithm.</summary>
    internal void CompressGameText()
    {
        int entities = 0, branchstart, branches;
        int numlive;
        int lx;
        int jx;
        int ch = 0;
        int ix;
        int max_char_set;
        Huffbitlist bits = new();

        if (CompressionSwitch != 0)
        {
            max_char_set = 257 + NoAbbreviations + NoDynamicStrings + NoUnicodeChars;

            HuffEntities = MyCalloc<Huffentity>(Sizeof.huffentity_t, max_char_set * 2 + 1,
                                      "huffman entities")!;
            Hufflist = MyCalloc<int>(Sizeof.void_ptr, max_char_set,
                                 "huffman node list")!;

            /* How many entities have we currently got? Well, 256 plus the
               string-terminator plus Unicode chars plus abbreviations plus
               dynamic strings. */
            entities = 256 + 1;
            HuffUnicodeStart = entities;
            entities += NoUnicodeChars;
            HuffAbbrevStart = entities;
            if (EconomySwitch != 0)
                entities += NoAbbreviations;
            HuffDynamStart = entities;
            entities += NoDynamicStrings;

            if (entities > max_char_set)
                CompilerError("Too many entities for max_char_set");

            /* Characters */
            for (jx = 0; jx < 256; jx++)
            {
                HuffEntities[jx].Type = 2;
                HuffEntities[jx].Count = 0;
                HuffEntities[jx].Ch = (byte)jx;
            }
            /* Terminator */
            HuffEntities[256].Type = 1;
            HuffEntities[256].Count = 0;
            for (jx = 0; jx < NoUnicodeChars; jx++)
            {
                HuffEntities[HuffUnicodeStart + jx].Type = 4;
                HuffEntities[HuffUnicodeStart + jx].Count = 0;
                HuffEntities[HuffUnicodeStart + jx].Val = jx;
            }
            if (EconomySwitch != 0)
            {
                for (jx = 0; jx < NoAbbreviations; jx++)
                {
                    HuffEntities[HuffAbbrevStart + jx].Type = 3;
                    HuffEntities[HuffAbbrevStart + jx].Count = 0;
                    HuffEntities[HuffAbbrevStart + jx].Val = jx;
                }
            }
            for (jx = 0; jx < NoDynamicStrings; jx++)
            {
                HuffEntities[HuffDynamStart + jx].Type = 9;
                HuffEntities[HuffDynamStart + jx].Count = 0;
                HuffEntities[HuffDynamStart + jx].Val = jx;
            }
        }
        else
        {
            /* No compression; use defaults that will make it easy to check
               for errors. */
            NoHuffEntities = 257;
            HuffUnicodeStart = 257;
            HuffAbbrevStart = 257;
            HuffDynamStart = 257 + NoAbbreviations;
            CompressionTableSize = 0;
        }

        if (CompressionSwitch != 0)
        {
            for (lx = 0, ix = 0; lx < NoStrings; lx++)
            {
                int escapelen = 0, escapetype = 0;
                int done = FALSE;
                int escapeval = 0;
                while (done == 0)
                {
                    if (!NextUncompressedEntity(ref ix, ref ch, ref escapelen, ref escapetype, ref escapeval, ref done))
                        continue;
                    HuffEntities[ch].Count++;
                }
            }

            numlive = 0;
            for (jx = 0; jx < entities; jx++)
            {
                if (HuffEntities[jx].Count != 0)
                {
                    Hufflist[numlive] = jx;
                    numlive++;
                }
            }

            branchstart = entities;
            branches = 0;

            while (numlive > 1)
            {
                int best1, best2;
                int best1num, best2num;
                int bran;

                if (HuffEntities[Hufflist[0]].Count < HuffEntities[Hufflist[1]].Count)
                {
                    best1 = 0;
                    best2 = 1;
                }
                else
                {
                    best2 = 0;
                    best1 = 1;
                }

                best1num = HuffEntities[Hufflist[best1]].Count;
                best2num = HuffEntities[Hufflist[best2]].Count;

                for (jx = 2; jx < numlive; jx++)
                {
                    if (HuffEntities[Hufflist[jx]].Count < best1num)
                    {
                        best2 = best1;
                        best2num = best1num;
                        best1 = jx;
                        best1num = HuffEntities[Hufflist[best1]].Count;
                    }
                    else if (HuffEntities[Hufflist[jx]].Count < best2num)
                    {
                        best2 = jx;
                        best2num = HuffEntities[Hufflist[best2]].Count;
                    }
                }

                bran = branchstart + branches;
                branches++;
                HuffEntities[bran].Type = 0;
                HuffEntities[bran].Count = HuffEntities[Hufflist[best1]].Count + HuffEntities[Hufflist[best2]].Count;
                HuffEntities[bran].Branch[0] = Hufflist[best1];
                HuffEntities[bran].Branch[1] = Hufflist[best2];
                Hufflist[best1] = bran;
                if (best2 < numlive - 1)
                {
                    Array.Copy(Hufflist, best2 + 1, Hufflist, best2, (numlive - 1) - best2);
                }
                numlive--;
            }

            HuffEntityRoot = Hufflist[0];

            for (ix = 0; ix < MAXHUFFBYTES; ix++)
                bits.B[ix] = 0;
            CompressionTableSize = 12;

            NoHuffEntities = 0; /* compress_makebits will total this up */
            CompressMakebits(HuffEntityRoot, 0, -1, ref bits);
        }

        /* Now, sadly, we have to compute the size of the string section,
           without actually doing the compression. */
        CompressionStringSize = 0;

        EnsureMemoryListAvailable(CompressedOffsetsMemlist, NoStrings);

        for (lx = 0, ix = 0; lx < NoStrings; lx++)
        {
            int escapelen = 0, escapetype = 0;
            int done = FALSE;
            int escapeval = 0;
            jx = 0;
            CompressedOffsets[lx] = CompressionTableSize + CompressionStringSize;
            CompressionStringSize++; /* for the type byte */
            while (done == 0)
            {
                if (!NextUncompressedEntity(ref ix, ref ch, ref escapelen, ref escapetype, ref escapeval, ref done))
                    continue;

                if (CompressionSwitch != 0)
                {
                    jx += HuffEntities[ch].Depth;
                    CompressionStringSize += jx / 8;
                    jx %= 8;
                }
                else
                {
                    if (ch >= HuffDynamStart)
                    {
                        CompressionStringSize += 3;
                    }
                    else if (ch >= HuffUnicodeStart)
                    {
                        CompilerError("Abbreviation/Unicode in non-compressed string should be impossible.");
                    }
                    else
                        CompressionStringSize += 1;
                }
            }
            if (CompressionSwitch != 0 && jx != 0)
                CompressionStringSize++;
        }

        DoneCompression = TRUE;
    }

    /// <summary>C: <c>static compress_makebits</c></summary>
    internal void CompressMakebits(int entnum, int depth, int prevbit, ref Huffbitlist bits)
    {
        var ent = HuffEntities[entnum];
        CStr cx;

        NoHuffEntities++;
        ent.Addr = CompressionTableSize;
        ent.Depth = depth;
        ent.Bits = new Huffbitlist { B = (byte[])bits.B.Clone() };
        if (depth > 0)
        {
            if (prevbit != 0)
                ent.Bits.B[(depth - 1) / 8] |= (byte)(1 << ((depth - 1) % 8));
        }

        switch (ent.Type)
        {
            case 0:
                CompressionTableSize += 9;
                CompressMakebits(ent.Branch[0], depth + 1, 0, ref ent.Bits);
                CompressMakebits(ent.Branch[1], depth + 1, 1, ref ent.Bits);
                break;
            case 1:
                CompressionTableSize += 1;
                break;
            case 2:
                CompressionTableSize += 2;
                break;
            case 3:
                cx = AbbreviationText(ent.Val);
                CompressionTableSize += 1 + 1 + C.Strlen(cx);
                break;
            case 4:
            case 9:
                CompressionTableSize += 5;
                break;
        }
    }

    // ------------------------------------------------------------------------
    //   The abbreviations optimiser
    //
    //   This is a very complex, memory and time expensive algorithm to
    //   approximately solve the problem of which abbreviation strings would
    //   minimise the total number of Z-chars to which the game text translates.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static char * opttext</c>: the complete game text.</summary>
    internal CStr Opttext;

    /// <summary>C: <c>static int32 opttextlen</c></summary>
    internal int Opttextlen;

    /// <summary>C: <c>static tlb * tlbtab</c>: three-letter blocks (allocated up to no_occs).</summary>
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

    /// <summary>C: <c>static optab * bestyet</c>: high-score entries.</summary>
    internal Optab[] Bestyet = null!;

    /// <summary>C: <c>static optab * bestyet2</c>: the selected entries.</summary>
    internal Optab[] Bestyet2 = null!;

    /// <summary>C: <c>sizeof(tlb)</c> in the reference build.</summary>
    private const int SizeofTlb = 12;

    /// <summary>C: <c>sizeof(optab)</c> in the reference build.</summary>
    private const int SizeofOptab = 32;

    /// <summary>C: <c>sizeof(unicode_usage_t)</c> in the reference build.</summary>
    private const int SizeofUnicodeUsage = 8;

    /// <summary>C: <c>sizeof(dict_tree_node)</c> in the reference build.</summary>
    private const int SizeofDictTreeNode = 12;

    /// <summary>C: <c>static optab_copy</c></summary>
    internal void OptabCopy(ref Optab dest, in Optab src)
    {
        dest.Length = src.Length;
        dest.Popularity = src.Popularity;
        dest.Score = src.Score;
        dest.Location = src.Location;
        if (src.Length + 1 > dest.Textsize)
        {
            int oldsize = dest.Textsize;
            dest.Textsize = (src.Length + 1) * 2;
            MyRealloc(ref dest.Text, oldsize, dest.Textsize, "bestyet2.text");
        }
        C.Strcpy(dest.Text, src.Text);
    }

    /// <summary>C: <c>static int pass_no</c></summary>
    internal int PassNo;

    /// <summary>C: <c>static optimise_pass</c></summary>
    internal void OptimisePass()
    {
        long t1, t2;
        float duration;
        int i;
        int j, j2, k, nl, matches, noflags, score, min, minat = 0, x, scrabble, c;
        for (i = 0; i < MAX_BESTYET; i++) Bestyet[i].Length = 0;
        for (i = 0; i < NoOccs; i++)
        {
            if ((Tlbtab[i].Text[0] != '\n') && (Tlbtab[i].Occurrences != 0))
            {
                if (OptabbrevsTraceSetting >= 2)
                {
                    Printf("Pass %d, %4ld/%ld '%s' (%ld occurrences) ",
                        PassNo, (long)i, (long)NoOccs, new CStr(Tlbtab[i].Text),
                        (long)Tlbtab[i].Occurrences);
                }
                t1 = Time();
                for (j = 0; j < Tlbtab[i].Occurrences; j++)
                {
                    for (j2 = 0; j2 < Tlbtab[i].Occurrences; j2++) Grandflags[j2] = 1;
                    nl = 2; noflags = Tlbtab[i].Occurrences;
                    while (noflags >= 2)
                    {
                        nl++;
                        for (j2 = 0; j2 < nl; j2++)
                            if (Opttext[Grandtable[Tlbtab[i].Intab + j] + j2] == '\n')
                                goto FinishEarly;
                        matches = 0;
                        for (j2 = j; j2 < Tlbtab[i].Occurrences; j2++)
                        {
                            if (Grandflags[j2] == 1)
                            {
                                x = Grandtable[Tlbtab[i].Intab + j2]
                                  - Grandtable[Tlbtab[i].Intab + j];
                                if (((x > -nl) && (x < nl))
                                   || (C.Memcmp(Opttext + Grandtable[Tlbtab[i].Intab + j],
                                              Opttext + Grandtable[Tlbtab[i].Intab + j2],
                                              nl) != 0))
                                { Grandflags[j2] = 0; noflags--; }
                                else matches++;
                            }
                        }
                        scrabble = 0;
                        for (k = 0; k < nl; k++)
                        {
                            scrabble++;
                            c = Opttext[Grandtable[Tlbtab[i].Intab + j + k]];
                            if (c != ' ')
                            {
                                if (IsoToAlphabetGrid[c] < 0)
                                    scrabble += 2;
                                else
                                    if (IsoToAlphabetGrid[c] >= 26)
                                        scrabble++;
                            }
                        }
                        score = (matches - 1) * (scrabble - 2);
                        min = score;
                        for (j2 = 0; j2 < MAX_BESTYET; j2++)
                        {
                            if ((nl == Bestyet[j2].Length)
                                    && (C.Memcmp(Opttext + Bestyet[j2].Location,
                                           Opttext + Grandtable[Tlbtab[i].Intab + j],
                                           nl) == 0))
                            { j2 = MAX_BESTYET; min = score; }
                            else
                            {
                                if (Bestyet[j2].Score < min)
                                {
                                    min = Bestyet[j2].Score; minat = j2;
                                }
                            }
                        }
                        if (min != score)
                        {
                            Bestyet[minat].Score = score;
                            Bestyet[minat].Length = nl;
                            Bestyet[minat].Location = Grandtable[Tlbtab[i].Intab + j];
                            Bestyet[minat].Popularity = matches;
                        }
                    }
                FinishEarly:;
                }
                if (OptabbrevsTraceSetting >= 2)
                {
                    t2 = Time();
                    duration = t2 - t1;
                    Printf(" (%.4f seconds)\n", (double)duration);
                }
            }
        }
    }

    /// <summary>C: <c>static any_overlap</c></summary>
    internal int AnyOverlap(CStr s1, CStr s2)
    {
        int a, b, i, j, flag;
        a = C.Strlen(s1); b = C.Strlen(s2);
        for (i = 1 - b; i < a; i++)
        {
            flag = 0;
            for (j = 0; j < b; j++)
                if ((0 <= i + j) && (i + j <= a - 1))
                    if (s1[i + j] != s2[j]) flag = 1;
            if (flag == 0) return 1;
        }
        return 0;
    }

    /// <summary>C: <c>optimise_abbreviations</c></summary>
    internal void OptimiseAbbreviations()
    {
        int i, j, tcount, max = 0, MAX_GTABLE;
        int j2, selected, available, maxat = 0, nl;

        if (Opttext.IsNull)
            return;

        /* We insist that the first two abbreviations will be ". " and ", ". */
        if (MAX_ABBREVS < 2)
            return;

        /* Note that it's safe to access opttext[opttextlen+2]. There are
           two newlines and a null beyond opttextlen. */

        Printf("Beginning calculation of optimal abbreviations...\n");

        PassNo = 0;

        InitialiseMemoryList<Tlb>(TlbtabMemlist,
            SizeofTlb, 1000, v => Tlbtab = v!,
            "three-letter-blocks buffer");

        NoOccs = 0;

        /* Not sure what the optimal size is for MAX_BESTYET. The original code always created 64 abbreviations and used MAX_BESTYET=256. I'm guessing that 4*MAX_ABBREVS is reasonable. */
        MAX_BESTYET = 4 * MAX_ABBREVS;

        Bestyet = MyCalloc<Optab>(SizeofOptab, MAX_BESTYET, "bestyet")!;
        for (i = 0; i < MAX_BESTYET; i++)
        {
            Bestyet[i].Length = 0;
            Bestyet[i].Popularity = 0;
            Bestyet[i].Score = 0;
            Bestyet[i].Location = 0;
            Bestyet[i].Textsize = 4;
            Bestyet[i].Text = MyMalloc(Bestyet[i].Textsize, "bestyet.text");
        }

        Bestyet2 = MyCalloc<Optab>(SizeofOptab, MAX_ABBREVS, "bestyet2")!;
        for (i = 0; i < MAX_ABBREVS; i++)
        {
            Bestyet2[i].Length = 0;
            Bestyet2[i].Popularity = 0;
            Bestyet2[i].Score = 0;
            Bestyet2[i].Location = 0;
            Bestyet2[i].Textsize = 4;
            Bestyet2[i].Text = MyMalloc(Bestyet2[i].Textsize, "bestyet2.text");
        }

        Bestyet2[0].Text[0] = (byte)'.';
        Bestyet2[0].Text[1] = (byte)' ';
        Bestyet2[0].Text[2] = 0;

        Bestyet2[1].Text[0] = (byte)',';
        Bestyet2[1].Text[1] = (byte)' ';
        Bestyet2[1].Text[2] = 0;

        selected = 2;

        for (i = 0; i < Opttextlen; i++)
        {
            if ((Opttext[i] == '.') && (Opttext[i + 1] == ' ') && (Opttext[i + 2] == ' '))
            {
                Opttext[i] = (byte)'\n'; Opttext[i + 1] = (byte)'\n'; Opttext[i + 2] = (byte)'\n';
                Bestyet2[0].Popularity++;
            }

            if ((Opttext[i] == '.') && (Opttext[i + 1] == ' '))
            {
                Opttext[i] = (byte)'\n'; Opttext[i + 1] = (byte)'\n';
                Bestyet2[0].Popularity++;
            }

            if ((Opttext[i] == ',') && (Opttext[i + 1] == ' '))
            {
                Opttext[i] = (byte)'\n'; Opttext[i + 1] = (byte)'\n';
                Bestyet2[1].Popularity++;
            }
        }

        MAX_GTABLE = Opttextlen + 1;
        Grandtable = MyCalloc<int>(Sizeof.int32, MAX_GTABLE, "grandtable")!;

        var test = new Tlb();
        var testText = new CStr(test.Text);
        for (i = 0, tcount = 0; i < Opttextlen; i++)
        {
            test.Text[0] = Opttext[i];
            test.Text[1] = Opttext[i + 1];
            test.Text[2] = Opttext[i + 2];
            test.Text[3] = 0;
            if ((test.Text[0] == '\n') || (test.Text[1] == '\n') || (test.Text[2] == '\n'))
                goto DontKeep;
            for (j = 0; j < NoOccs; j++)
            {
                if (C.Strcmp(testText, new CStr(Tlbtab[j].Text)) == 0)
                    goto DontKeep;
            }
            test.Occurrences = 0;
            test.Intab = 0;
            for (j = i + 3; j < Opttextlen; j++)
            {
                if ((Opttext[i] == Opttext[j])
                     && (Opttext[i + 1] == Opttext[j + 1])
                     && (Opttext[i + 2] == Opttext[j + 2]))
                {
                    Grandtable[tcount + test.Occurrences] = j;
                    test.Occurrences++;
                    if (tcount + test.Occurrences == MAX_GTABLE)
                    {
                        Printf("All %ld cross-references used\n",
                            (long)MAX_GTABLE);
                        goto Built;
                    }
                }
            }
            if (test.Occurrences >= 2)
            {
                EnsureMemoryListAvailable(TlbtabMemlist, NoOccs + 1);
                Array.Copy(test.Text, Tlbtab[NoOccs].Text, 4);
                Tlbtab[NoOccs].Occurrences = test.Occurrences;
                Tlbtab[NoOccs].Intab = tcount;
                tcount += Tlbtab[NoOccs].Occurrences;
                if (max < Tlbtab[NoOccs].Occurrences)
                    max = Tlbtab[NoOccs].Occurrences;
                NoOccs++;
            }
        DontKeep:;
        }

    Built:
        Grandflags = MyCalloc<int>(Sizeof.@int, max, "grandflags")!;

        if (OptabbrevsTraceSetting >= 1)
        {
            Printf("Cross-reference table (%ld entries) built...\n",
                (long)NoOccs);
        }

        for (i = 0; i < MAX_ABBREVS; i++) Bestyet2[i].Length = 0;
        available = MAX_BESTYET;
        while ((available > 0) && (selected < MAX_ABBREVS))
        {
            PassNo++;
            if (OptabbrevsTraceSetting >= 1)
            {
                Printf("Pass %d\n", PassNo);
            }

            OptimisePass();
            available = 0;
            for (i = 0; i < MAX_BESTYET; i++)
                if (Bestyet[i].Score != 0)
                {
                    available++;
                    nl = Bestyet[i].Length;
                    if (nl + 1 > Bestyet[i].Textsize)
                    {
                        int oldsize = Bestyet[i].Textsize;
                        Bestyet[i].Textsize = (nl + 1) * 2;
                        MyRealloc(ref Bestyet[i].Text, oldsize, Bestyet[i].Textsize, "bestyet.text");
                    }
                    for (j2 = 0; j2 < nl; j2++) Bestyet[i].Text[j2] =
                        Opttext[Bestyet[i].Location + j2];
                    Bestyet[i].Text[nl] = 0;
                }

            do
            {
                max = 0;
                for (i = 0; i < MAX_BESTYET; i++)
                    if (max < Bestyet[i].Score)
                    {
                        max = Bestyet[i].Score;
                        maxat = i;
                    }

                if (max > 0)
                {
                    var testtext = CStr.Alloc(4);
                    OptabCopy(ref Bestyet2[selected++], in Bestyet[maxat]);

                    if (OptabbrevsTraceSetting >= 1)
                    {
                        Printf(
                            "Selection %2ld: '%s' (repeated %ld times, scoring %ld)\n",
                            (long)selected, Bestyet[maxat].Text,
                            (long)Bestyet[maxat].Popularity,
                            (long)Bestyet[maxat].Score);
                    }

                    testtext[0] = Bestyet[maxat].Text[0];
                    testtext[1] = Bestyet[maxat].Text[1];
                    testtext[2] = Bestyet[maxat].Text[2];
                    testtext[3] = 0;

                    for (i = 0; i < NoOccs; i++)
                        if (C.Strcmp(testtext, new CStr(Tlbtab[i].Text)) == 0)
                            break;

                    for (j = 0; j < Tlbtab[i].Occurrences; j++)
                    {
                        if (C.Memcmp(Bestyet[maxat].Text,
                                   Opttext + Grandtable[Tlbtab[i].Intab + j],
                                   Bestyet[maxat].Length) == 0)
                        {
                            for (j2 = 0; j2 < Bestyet[maxat].Length; j2++)
                                Opttext[Grandtable[Tlbtab[i].Intab + j] + j2] = (byte)'\n';
                        }
                    }

                    for (i = 0; i < MAX_BESTYET; i++)
                        if ((Bestyet[i].Score > 0) &&
                            (AnyOverlap(Bestyet[maxat].Text, Bestyet[i].Text) == 1))
                        {
                            Bestyet[i].Score = 0;
                        }
                }
            } while ((max > 0) && (available > 0) && (selected < MAX_ABBREVS));
        }

        Printf("\nChosen abbreviations (in Inform syntax):\n\n");
        for (i = 0; i < selected; i++)
            Printf("Abbreviate \"%s\";\n", Bestyet2[i].Text);

        TextFreeArrays();
    }

    // ------------------------------------------------------------------------
    //   The dictionary manager begins here.
    //
    //   The dictionary is stored as a binary tree, which is kept balanced with
    //   the red-black algorithm. A dictionary table similar to the Z-machine
    //   format is kept: there is a 7-byte header (left blank here to be filled
    //   in at the construct_storyfile() stage in "tables.c") and then a
    //   sequence of records, one per word, in the form
    //
    //        <Z-coded text>    <flags>   <verbnumber>     <adjectivenumber>
    //        4 or 6 bytes       byte        byte             byte
    //
    //   For Glulx, the form is instead:
    //
    //        <tag>  <plain text>    <flags>  <verbnumber>   <adjectivenumber>
    //         $60    DICT_WORD_BYTES short    short          short
    //
    //   These records are stored in "accession order" and only alphabetically
    //   sorted by construct_storyfile() (using the array below).
    // ------------------------------------------------------------------------

    /// <summary>C: <c>uchar * dictionary</c></summary>
    internal CStr Dictionary;

    /// <summary>C: <c>static memory_list dictionary_memlist</c></summary>
    internal MemoryList DictionaryMemlist = new();

    /// <summary>C: <c>int32 dictionary_top</c>: position of the next free record in dictionary.</summary>
    internal int DictionaryTop;

    /// <summary>C: <c>int dict_entries</c>: total number of records entered.</summary>
    internal int DictEntries;

    // The "sort code" of a word is its DICT_WORD_BYTES bytes of encoded text:
    // alphabetic order corresponds to numeric order.

    /// <summary>C: <c>compare_sorts</c></summary>
    internal int CompareSorts(CStr d1, CStr d2)
    {
        int i;
        for (i = 0; i < DICT_WORD_BYTES; i++)
            if (d1[i] != d2[i]) return d1[i] - d2[i];
        /* (since memcmp(d1, d2, DICT_WORD_BYTES); runs into a bug on some Unix
           libraries) */
        return 0;
    }

    /// <summary>C: <c>copy_sorts</c></summary>
    internal void CopySorts(CStr d1, CStr d2)
    {
        int i;
        for (i = 0; i < DICT_WORD_BYTES; i++)
            d1[i] = d2[i];
    }

    /// <summary>C: <c>static memory_list prepared_sort_memlist</c></summary>
    internal MemoryList PreparedSortMemlist = new();

    /// <summary>C: <c>static uchar * prepared_sort</c>: the sort code of the current word.</summary>
    internal CStr PreparedSort;

    /// <summary>C: <c>static int prepared_dictflags_pos</c>: dict flags set by the current word.</summary>
    internal int PreparedDictflagsPos;

    /// <summary>C: <c>static int prepared_dictflags_neg</c>: dict flags *not* set by the word.</summary>
    internal int PreparedDictflagsNeg;

    /// <summary>Reads the "//psn~" flags of a dictionary word, as both versions of dictionary_prepare do.</summary>
    private void ReadDictFlags(CStr dword, ref int j, int truncbug)
    {
        int negflag = FALSE;
        for (j += 2; dword[j] != 0; j++)
        {
            if (truncbug != 0) continue; /* do not set flags */
            switch (dword[j])
            {
                case (byte)'~':
                    if (dword[j + 1] == 0)
                        ErrorNamed("'//~' with no flag character (psn) in dict word", dword);
                    negflag = negflag != 0 ? FALSE : TRUE;
                    break;
                case (byte)'p':
                    if (negflag == 0)
                        PreparedDictflagsPos |= PLURAL_DFLAG;
                    else
                        PreparedDictflagsNeg |= PLURAL_DFLAG;
                    negflag = FALSE;
                    break;
                case (byte)'s':
                    if (negflag == 0)
                        PreparedDictflagsPos |= SING_DFLAG;
                    else
                        PreparedDictflagsNeg |= SING_DFLAG;
                    negflag = FALSE;
                    break;
                case (byte)'n':
                    if (negflag == 0)
                        PreparedDictflagsPos |= NOUN_DFLAG;
                    else
                        PreparedDictflagsNeg |= NOUN_DFLAG;
                    negflag = FALSE;
                    break;
                default:
                    ErrorNamed("Expected flag character (psn~) after '//' in dict word", dword);
                    break;
            }
        }
    }

    /// <summary>C: <c>static dictionary_prepare_z</c> (also used by verbs.c)</summary>
    internal void DictionaryPrepareZ(CStr dword, CStr optresult)
    {
        int i, j, k, k2;
        var wd = new int[13];
        int tot;

        /* A rapid text translation algorithm using only the simplified rules
           applying to the text of dictionary entries: first produce a sequence
           of 6 (v3) or 9 (v4+) Z-characters                                     */

        int dictsize = (VersionNumber == 3) ? 6 : 9;

        /* Flag to set if a dict word is truncated. We only do this if
           DICT_TRUNCATE_FLAG, however. */
        int truncflag = DICT_TRUNCATE_FLAG != 0 ? TRUNC_DFLAG : NONE_DFLAG;

        /* Will be set to suppress dict flags if we're past the size limit.
           But only if LONG_DICT_FLAG_BUG. */
        int truncbug = FALSE;

        PreparedDictflagsPos = 0;
        PreparedDictflagsNeg = 0;

        for (i = 0, j = 0; dword[j] != 0; j++)
        {
            if ((dword[j] == '/') && (dword[j + 1] == '/'))
            {
                /* The rest of the word is dict flags. Run through them. */
                ReadDictFlags(dword, ref j, truncbug);
                break;
            }

            /* LONG_DICT_FLAG_BUG emulates the old behavior where we stop looping
               at dictsize. */
            if (LONG_DICT_FLAG_BUG != 0 && i >= dictsize)
                truncbug = TRUE;

            k = (sbyte)dword[j];
            if (k == '\'')
                WarningNamed("Obsolete usage: use the ^ character for the apostrophe in", dword);
            if (k == '^') k = '\'';
            if (k == '\"') k = '~';

            if (k == '@' || (CharacterSetUnicode != 0 && (k & 0x80) != 0))
            {
                int unicode = TextToUnicode(dword + j);
                if ((unicode < 128) && C.Isupper(unicode)) unicode = C.Tolower(unicode);
                k = UnicodeToZscii(unicode);
                j += TextualFormLength - 1;
                if ((k == 5) || (k >= 0x100))
                {
                    UnicodeCharError(
                       "Character can be printed but not input:", unicode);
                    k = '?';
                }
                k2 = ZsciiToAlphabetGrid[(byte)k];
            }
            else
            {
                if (C.Isupper(k)) k = C.Tolower(k);
                k2 = IsoToAlphabetGrid[(byte)k];
            }

            if (k2 < 0)
            {
                if ((k2 == -5) || (k2 <= -0x100))
                    CharError("Character can be printed but not input:", k);
                else
                {
                    /* Use 4 more Z-chars to encode a ZSCII escape sequence.
                       If the last character can't be written, set TRUNC flag. */
                    if (i < dictsize)
                        wd[i++] = 5;
                    if (i < dictsize)
                        wd[i++] = 6;
                    k2 = -k2;
                    if (i < dictsize)
                        wd[i++] = k2 / 32;
                    if (i < dictsize)
                        wd[i++] = k2 % 32;
                    else
                        PreparedDictflagsPos |= truncflag;
                }
            }
            else
            {
                AlphabetUsed[k2] = TRUE;
                if ((k2 / 26) != 0 && i < dictsize)
                    wd[i++] = 3 + (k2 / 26);            /* Change alphabet for symbols */
                if (i < dictsize)
                    wd[i++] = 6 + (k2 % 26);            /* Write the Z character       */
                else
                    PreparedDictflagsPos |= truncflag;
            }
        }

        if (i > dictsize)
            CompilerError("dict word buffer overflow");

        /* Fill up to the end of the dictionary block with PAD characters
           (for safety, we right-pad to 9 chars even in V3)                      */

        for (; i < 9; i++) wd[i] = 5;

        /* The array of Z-chars is converted to two or three 2-byte blocks       */
        EnsureMemoryListAvailable(PreparedSortMemlist, DICT_WORD_BYTES);

        tot = wd[2] + wd[1] * (1 << 5) + wd[0] * (1 << 10);
        PreparedSort[1] = (byte)(tot % 0x100);
        PreparedSort[0] = (byte)((tot / 0x100) % 0x100);
        tot = wd[5] + wd[4] * (1 << 5) + wd[3] * (1 << 10);
        PreparedSort[3] = (byte)(tot % 0x100);
        PreparedSort[2] = (byte)((tot / 0x100) % 0x100);
        if (VersionNumber == 3)
            tot = 0;
        else
            tot = wd[8] + wd[7] * (1 << 5) + wd[6] * (1 << 10);
        PreparedSort[5] = (byte)(tot % 0x100);
        PreparedSort[4] = (byte)((tot / 0x100) % 0x100);

        /* Set the "end bit" on the 2nd (in v3) or the 3rd (v4+) 2-byte block    */

        if (VersionNumber == 3) PreparedSort[2] += 0x80;
        else PreparedSort[4] += 0x80;

        if (!optresult.IsNull) CopySorts(optresult, PreparedSort);
    }

    /// <summary>C: <c>static dictionary_prepare_g</c> (also used by verbs.c)</summary>
    internal void DictionaryPrepareG(CStr dword, CStr optresult)
    {
        int i, j, k;
        int unicode;

        /* Flag to set if a dict word is truncated. We only do this if
           DICT_TRUNCATE_FLAG, however. */
        int truncflag = DICT_TRUNCATE_FLAG != 0 ? TRUNC_DFLAG : NONE_DFLAG;

        /* Will be set to suppress dict flags if we're past the size limit.
           But only if LONG_DICT_FLAG_BUG. */
        int truncbug = FALSE;

        PreparedDictflagsPos = 0;
        PreparedDictflagsNeg = 0;

        for (i = 0, j = 0; dword[j] != 0; j++)
        {
            if ((dword[j] == '/') && (dword[j + 1] == '/'))
            {
                /* The rest of the word is dict flags. Run through them. */
                ReadDictFlags(dword, ref j, truncbug);
                break;
            }

            /* LONG_DICT_FLAG_BUG emulates the old behavior where we stop looping
               at DICT_WORD_SIZE. */
            if (LONG_DICT_FLAG_BUG != 0 && i >= DICT_WORD_SIZE)
                truncbug = TRUE;

            k = dword[j];
            if (k == '\'')
                WarningNamed("Obsolete usage: use the ^ character for the apostrophe in", dword);
            if (k == '^')
                k = '\'';
            if (k == '~') /* as in iso_to_alphabet_grid */
                k = '\"';

            if (k == '@' || (CharacterSetUnicode != 0 && (k & 0x80) != 0))
            {
                unicode = TextToUnicode(dword + j);
                j += TextualFormLength - 1;
            }
            else
            {
                unicode = IsoToUnicodeGrid[k];
            }

            if (DICT_CHAR_SIZE != 1 || (unicode >= 0 && unicode < 256))
            {
                k = unicode;
            }
            else
            {
                Error("The dictionary cannot contain Unicode characters beyond Latin-1. Define DICT_CHAR_SIZE=4 for a Unicode-compatible dictionary.");
                k = '?';
            }

            if (k >= 'A' && k <= 'Z')
                k += 'a' - 'A';

            EnsureMemoryListAvailable(PreparedSortMemlist, DICT_WORD_BYTES);

            if (DICT_CHAR_SIZE == 1)
            {
                if (i < DICT_WORD_SIZE)
                    PreparedSort[i++] = (byte)k;
                else
                    PreparedDictflagsPos |= truncflag;
            }
            else
            {
                if (i < DICT_WORD_SIZE)
                {
                    PreparedSort[4 * i] = (byte)((k >> 24) & 0xFF);
                    PreparedSort[4 * i + 1] = (byte)((k >> 16) & 0xFF);
                    PreparedSort[4 * i + 2] = (byte)((k >> 8) & 0xFF);
                    PreparedSort[4 * i + 3] = (byte)(k & 0xFF);
                    i++;
                }
                else
                {
                    PreparedDictflagsPos |= truncflag;
                }
            }
        }

        if (i > DICT_WORD_SIZE)
            CompilerError("dict word buffer overflow");

        /* Right-pad with zeroes */
        if (DICT_CHAR_SIZE == 1)
        {
            for (; i < DICT_WORD_SIZE; i++)
                PreparedSort[i] = 0;
        }
        else
        {
            for (; i < DICT_WORD_SIZE; i++)
            {
                PreparedSort[4 * i] = 0;
                PreparedSort[4 * i + 1] = 0;
                PreparedSort[4 * i + 2] = 0;
                PreparedSort[4 * i + 3] = 0;
            }
        }

        if (!optresult.IsNull) CopySorts(optresult, PreparedSort);
    }

    /// <summary>C: <c>dictionary_prepare</c></summary>
    internal void DictionaryPrepare(CStr dword, CStr optresult)
    {
        if (GlulxMode == 0)
            DictionaryPrepareZ(dword, optresult);
        else
            DictionaryPrepareG(dword, optresult);
    }

    // ------------------------------------------------------------------------
    //   The arrays below are all concerned with the problem of alphabetically
    //   sorting the dictionary during the compilation pass. It is not enough
    //   simply to apply qsort to the dictionary at the end of the pass: we need
    //   to ensure that no duplicates are ever created.
    //
    //   dict_sort_codes[n]     the sort code of record n: i.e., of the nth
    //                          word to be entered into the dictionary
    //                          (n is also called the "accession number")
    //
    //   The tree structure encodes an ordering. The special value VACANT means
    //   "no node here": otherwise, node numbers are the same as accession
    //   numbers. Branches are coloured either "black" or "red", to detect
    //   points where the tree is growing asymmetrically.
    // ------------------------------------------------------------------------

    private const sbyte RED = (sbyte)'r';
    private const sbyte BLACK = (sbyte)'b';
    private const int VACANT = -1;

    /// <summary>C: <c>static int root</c></summary>
    internal int Root;

    /// <summary>C: <c>static dict_tree_node * dtree</c>: allocated to dict_entries.</summary>
    internal DictTreeNode[] Dtree = null!;

    /// <summary>C: <c>static memory_list dtree_memlist</c></summary>
    internal MemoryList DtreeMemlist = new();

    /// <summary>C: <c>static uchar * dict_sort_codes</c>: allocated to dict_entries*DICT_WORD_BYTES.</summary>
    internal CStr DictSortCodes;

    /// <summary>C: <c>static memory_list dict_sort_codes_memlist</c></summary>
    internal MemoryList DictSortCodesMemlist = new();

    /// <summary>C: <c>int * final_dict_order</c>: allocated at sort_dictionary() time.</summary>
    internal int[] FinalDictOrder = null!;

    /// <summary>C: <c>static dictionary_begin_pass</c></summary>
    internal void DictionaryBeginPass()
    {
        /*  Leave room for the 7-byte header (added in "tables.c" much later)
            Glulx has a 4-byte header instead. */

        if (GlulxMode == 0)
            DictionaryTop = 7;
        else
            DictionaryTop = 4;

        EnsureMemoryListAvailable(DictionaryMemlist, DictionaryTop);

        Root = VACANT;
        DictEntries = 0;
    }

    /// <summary>C: <c>static int fdo_count</c></summary>
    internal int FdoCount;

    /// <summary>C: <c>static recursively_sort</c></summary>
    internal void RecursivelySort(int node)
    {
        if (Dtree[node].Branch[0] != VACANT)
            RecursivelySort(Dtree[node].Branch[0]);
        FinalDictOrder[node] = FdoCount++;
        if (Dtree[node].Branch[1] != VACANT)
            RecursivelySort(Dtree[node].Branch[1]);
    }

    /// <summary>C: <c>sort_dictionary</c></summary>
    internal void SortDictionary()
    {
        FinalDictOrder = MyCalloc<int>(Sizeof.@int, DictEntries, "final dictionary ordering table")!;

        if (Root != VACANT)
        {
            FdoCount = 0; RecursivelySort(Root);
        }
    }

    /// <summary>C: <c>dictionary_find</c>: if "dword" is in the dictionary, its accession number; if not, -1.</summary>
    internal int DictionaryFind(CStr dword)
    {
        int at = Root, n;

        DictionaryPrepare(dword, CStr.Null);

        while (at != VACANT)
        {
            n = CompareSorts(PreparedSort, DictSortCodes + at * DICT_WORD_BYTES);
            if (n == 0) return at;
            if (n > 0) at = Dtree[at].Branch[1]; else at = Dtree[at].Branch[0];
        }
        return -1;
    }

    /// <summary>
    /// C: <c>dictionary_add</c>: adds "dword" to the dictionary with (flag1,flag2,flag3) as its
    /// data fields; unless it already exists, in which case ORs the data fields with those
    /// flags. Returns the accession number.
    /// </summary>
    internal int DictionaryAdd(CStr dword, int flag1, int flag2, int flag3)
    {
        int n; CStr p;
        int ggfr = 0, gfr = 0, fr = 0, r = 0;
        int ggf = VACANT, gf = VACANT, f = VACANT, at = Root;
        int a, b;
        int res = (VersionNumber == 3) ? 4 : 6;

        /* Fill in prepared_sort and prepared_dictflags. */
        DictionaryPrepare(dword, CStr.Null);

        /* Adjust flag1 according to prepared_dictflags. */
        flag1 &= ~PreparedDictflagsNeg;
        flag1 |= PreparedDictflagsPos;

        if (DICT_IMPLICIT_SINGULAR != 0)
        {
            /* If we have //n but not //p, that implies //s. Unless //s is
               explicitly forbidden. */
            if ((flag1 & NOUN_DFLAG) != 0 && (flag1 & PLURAL_DFLAG) == 0 && (PreparedDictflagsNeg & SING_DFLAG) == 0)
            {
                flag1 |= SING_DFLAG;
            }
        }

        if (Root == VACANT)
        {
            Root = 0; goto CreateEntry;
        }
        while (true)
        {
            n = CompareSorts(PreparedSort, DictSortCodes + at * DICT_WORD_BYTES);
            if (n == 0)
            {
                if (GlulxMode == 0)
                {
                    p = Dictionary + 7 + at * DICT_ENTRY_BYTE_LENGTH + res;
                    p[0] |= (byte)flag1; p[1] |= (byte)flag2;
                    if (ZCODE_LESS_DICT_DATA == 0)
                        p[2] |= (byte)flag3;
                }
                else
                {
                    p = Dictionary + 4 + at * DICT_ENTRY_BYTE_LENGTH + DICT_ENTRY_FLAG_POS;
                    p[0] |= (byte)(flag1 / 256); p[1] |= (byte)(flag1 % 256);
                    p[2] |= (byte)(flag2 / 256); p[3] |= (byte)(flag2 % 256);
                    p[4] |= (byte)(flag3 / 256); p[5] |= (byte)(flag3 % 256);
                }
                return at;
            }
            if (n > 0) r = 1; else r = 0;

            a = Dtree[at].Branch[0]; b = Dtree[at].Branch[1];
            if ((a != VACANT) && (Dtree[a].Colour == RED) &&
                (b != VACANT) && (Dtree[b].Colour == RED))
            {
                Dtree[a].Colour = BLACK;
                Dtree[b].Colour = BLACK;

                Dtree[at].Colour = RED;

                /* A tree rotation may be needed to avoid two red links in a row:
                   in effect we rehang the "gf" subtree from "f".
                   See the Technical Manual for further details. */

                if ((f != VACANT) && (gf != VACANT) && (Dtree[f].Colour == RED))
                {
                    if (fr == gfr)
                    {
                        if (ggf == VACANT) Root = f; else Dtree[ggf].Branch[ggfr] = f;
                        Dtree[gf].Branch[gfr] = Dtree[f].Branch[1 - fr];
                        Dtree[f].Branch[1 - fr] = gf;
                        Dtree[f].Colour = BLACK;
                        Dtree[gf].Colour = RED;
                        gf = ggf; gfr = ggfr;
                    }
                    else
                    {
                        if (ggf == VACANT) Root = at; else Dtree[ggf].Branch[ggfr] = at;
                        Dtree[at].Colour = BLACK;
                        Dtree[gf].Colour = RED;
                        Dtree[f].Branch[fr] = Dtree[at].Branch[gfr];
                        Dtree[gf].Branch[gfr] = Dtree[at].Branch[fr];
                        Dtree[at].Branch[gfr] = f;
                        Dtree[at].Branch[fr] = gf;

                        r = 1 - r; n = at; if (r == fr) at = f; else at = gf;
                        f = n; gf = ggf; fr = 1 - r; gfr = ggfr;
                    }
                }
            }

            if (Dtree[at].Branch[r] == VACANT)
            {
                Dtree[at].Colour = RED;

                if ((f != VACANT) && (gf != VACANT) && (Dtree[f].Colour == RED))
                {
                    if (fr == gfr)
                    {
                        if (ggf == VACANT) Root = f; else Dtree[ggf].Branch[ggfr] = f;
                        Dtree[gf].Branch[gfr] = Dtree[f].Branch[1 - fr];
                        Dtree[f].Branch[1 - fr] = gf;
                        Dtree[f].Colour = BLACK;
                        Dtree[gf].Colour = RED;
                    }
                    else
                    {
                        if (ggf == VACANT) Root = at; else Dtree[ggf].Branch[ggfr] = at;
                        Dtree[at].Colour = BLACK;
                        Dtree[gf].Colour = RED;
                        Dtree[f].Branch[fr] = Dtree[at].Branch[gfr];
                        Dtree[gf].Branch[gfr] = Dtree[at].Branch[fr];
                        Dtree[at].Branch[gfr] = f;
                        Dtree[at].Branch[fr] = gf;

                        r = 1 - r; n = at; if (r == fr) at = f; else at = gf;
                        f = n; gf = ggf;
                    }
                }
                Dtree[at].Branch[r] = DictEntries;
                goto CreateEntry;
            }
            ggf = gf; gf = f; f = at; at = Dtree[at].Branch[r];
            ggfr = gfr; gfr = fr; fr = r;
        }

    CreateEntry:

        EnsureMemoryListAvailable(DtreeMemlist, DictEntries + 1);
        EnsureMemoryListAvailable(DictSortCodesMemlist, (DictEntries + 1) * DICT_WORD_BYTES);

        Dtree[DictEntries].Branch[0] = VACANT;
        Dtree[DictEntries].Branch[1] = VACANT;
        Dtree[DictEntries].Colour = BLACK;

        /*  Address in Inform's own dictionary table to write the record to      */

        if (GlulxMode == 0)
        {
            EnsureMemoryListAvailable(DictionaryMemlist, DictionaryTop + DICT_ENTRY_BYTE_LENGTH);
            p = Dictionary + DICT_ENTRY_BYTE_LENGTH * DictEntries + 7;

            /*  So copy in the 4 (or 6) bytes of Z-coded text and the 3 data
                bytes */

            p[0] = PreparedSort[0]; p[1] = PreparedSort[1];
            p[2] = PreparedSort[2]; p[3] = PreparedSort[3];
            if (VersionNumber > 3)
            {
                p[4] = PreparedSort[4]; p[5] = PreparedSort[5];
            }
            p[res] = (byte)flag1; p[res + 1] = (byte)flag2;
            if (ZCODE_LESS_DICT_DATA == 0) p[res + 2] = (byte)flag3;

            DictionaryTop += DICT_ENTRY_BYTE_LENGTH;
        }
        else
        {
            int i;
            EnsureMemoryListAvailable(DictionaryMemlist, DictionaryTop + DICT_ENTRY_BYTE_LENGTH);
            p = Dictionary + 4 + DICT_ENTRY_BYTE_LENGTH * DictEntries;
            p[0] = 0x60; /* type byte -- dict word */

            p += DICT_CHAR_SIZE;
            for (i = 0; i < DICT_WORD_BYTES; i++)
                p[i] = PreparedSort[i];

            p += DICT_WORD_BYTES;
            p[0] = (byte)(flag1 / 256); p[1] = (byte)(flag1 % 256);
            p[2] = (byte)(flag2 / 256); p[3] = (byte)(flag2 % 256);
            p[4] = (byte)(flag3 / 256); p[5] = (byte)(flag3 % 256);

            DictionaryTop += DICT_ENTRY_BYTE_LENGTH;
        }

        CopySorts(DictSortCodes + DictEntries * DICT_WORD_BYTES, PreparedSort);

        return DictEntries++;
    }

    /// <summary>
    /// C: <c>dictionary_set_verb_number</c>: used for "Verb" and "Extend ... only", to set or
    /// renumber a verb-word to a new Inform verb index. The verb number is inverted (we count
    /// down from $FF/$FFFF) and stored in #dict_par2.
    /// </summary>
    internal void DictionarySetVerbNumber(int dictword, int infverb)
    {
        int flag2 = (GlulxMode != 0) ? (0xffff - infverb) : (0xff - infverb);
        if (dictword >= 0 && dictword < DictEntries)
        {
            CStr p;
            if (GlulxMode == 0)
            {
                int res = (VersionNumber == 3) ? 4 : 6;
                p = Dictionary + 7 + dictword * DICT_ENTRY_BYTE_LENGTH + res;
                p[1] = (byte)flag2;
            }
            else
            {
                p = Dictionary + 4 + dictword * DICT_ENTRY_BYTE_LENGTH + DICT_ENTRY_FLAG_POS;
                p[2] = (byte)(flag2 / 256); p[3] = (byte)(flag2 % 256);
            }
        }
    }

    // ------------------------------------------------------------------------
    //   Tracing code for the dictionary: used by "trace dict" and text
    //   transcription (the "-r" option). All trace text goes to an allocated
    //   buffer (dict_show_buf); the caller decides what to do with it.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static memory_list dict_show_buf_memlist</c></summary>
    internal MemoryList DictShowBufMemlist = new();

    /// <summary>C: <c>static char * dict_show_buf</c></summary>
    internal CStr DictShowBuf;

    /// <summary>C: <c>static int dict_show_len</c>: current length.</summary>
    internal int DictShowLen;

    /// <summary>C: <c>static int dict_show_linelen</c>: length since last newline.</summary>
    internal int DictShowLinelen;

    /// <summary>C: <c>static buf_clear</c>: reset dict_show_buf to empty.</summary>
    internal void BufClear()
    {
        EnsureMemoryListAvailable(DictShowBufMemlist, 1);
        DictShowLen = 0;
        DictShowLinelen = 0;
        DictShowBuf[DictShowLen] = 0;
    }

    /// <summary>C: <c>static buf_put_byte</c>: does *not* null-terminate dict_show_buf.</summary>
    internal void BufPutByte(byte c)
    {
        EnsureMemoryListAvailable(DictShowBufMemlist, DictShowLen + 1);
        DictShowBuf[DictShowLen++] = c;
    }

    /// <summary>C: <c>static buf_put_bytes</c></summary>
    internal void BufPutBytes(CStr str)
    {
        int len = C.Strlen(str);
        EnsureMemoryListAvailable(DictShowBufMemlist, DictShowLen + len);
        C.Memcpy(DictShowBuf + DictShowLen, str, len);
        DictShowLen += len;
    }

    /// <summary>C: <c>static buf_term</c>: null-terminate dict_show_buf.</summary>
    internal void BufTerm()
    {
        EnsureMemoryListAvailable(DictShowBufMemlist, DictShowLen + 1);
        DictShowBuf[DictShowLen] = 0;
    }

    /// <summary>
    /// C: <c>static show_uchar</c>: writes a Unicode character in user-readable form, in the
    /// encoding of the source code. Returns true if it was able to print the character
    /// directly; false if it used an @{XX} escape.
    /// </summary>
    internal int ShowUchar(uint c)
    {
        var buf = CStr.Alloc(16);

        if (c < 0x80)
        {
            /* ASCII always works */
            BufPutByte((byte)c);
            return TRUE;
        }
        if (CharacterSetUnicode != 0)
        {
            /* UTF-8 the character */
            if (c < 0x80)
            {
                BufPutByte((byte)c);
            }
            else if (c < 0x800)
            {
                BufPutByte((byte)(0xC0 | ((c & 0x7C0) >> 6)));
                BufPutByte((byte)(0x80 | (c & 0x03F)));
            }
            else if (c < 0x10000)
            {
                BufPutByte((byte)(0xE0 | ((c & 0xF000) >> 12)));
                BufPutByte((byte)(0x80 | ((c & 0x0FC0) >> 6)));
                BufPutByte((byte)(0x80 | (c & 0x003F)));
            }
            else if (c < 0x200000)
            {
                BufPutByte((byte)(0xF0 | ((c & 0x1C0000) >> 18)));
                BufPutByte((byte)(0x80 | ((c & 0x03F000) >> 12)));
                BufPutByte((byte)(0x80 | ((c & 0x000FC0) >> 6)));
                BufPutByte((byte)(0x80 | (c & 0x00003F)));
            }
            else
            {
                BufPutByte((byte)'?');
            }
            return TRUE;
        }
        if (CharacterSetSetting == 1 && c < 0x100)
        {
            /* Fits in Latin-1 */
            BufPutByte((byte)c);
            return TRUE;
        }
        /* Supporting other character_set_setting is harder; not currently implemented. */

        /* Use the escaped form */
        C.Sprintf(buf, "@{%x}", c);
        BufPutBytes(buf);
        return FALSE;
    }

    /// <summary>
    /// C: <c>static dictword_to_text</c>: decodes a compressed dict word (from within the
    /// dictionary table) into ASCII or the source-code charset. The results argument must
    /// have room for at least 9*7 characters, plus a terminator.
    /// </summary>
    internal void DictwordToText(CStr p, CStr results)
    {
        int i, shift, cc, zchar;
        var encoded_word = new byte[9];
        encoded_word[0] = (byte)((p[0] & 0x7c) / 4);
        encoded_word[1] = (byte)(8 * (p[0] & 0x3) + (p[1] & 0xe0) / 32);
        encoded_word[2] = (byte)(p[1] & 0x1f);
        encoded_word[3] = (byte)((p[2] & 0x7c) / 4);
        encoded_word[4] = (byte)(8 * (p[2] & 0x3) + (p[3] & 0xe0) / 32);
        encoded_word[5] = (byte)(p[3] & 0x1f);
        if (VersionNumber > 3)
        {
            encoded_word[6] = (byte)((p[4] & 0x7c) / 4);
            encoded_word[7] = (byte)(8 * (p[4] & 0x3) + (p[5] & 0xe0) / 32);
            encoded_word[8] = (byte)(p[5] & 0x1f);
        }
        else
        {
            encoded_word[6] = encoded_word[7] = encoded_word[8] = 0;
        }

        shift = 0; cc = 0;
        for (i = 0; i < ((VersionNumber == 3) ? 6 : 9); i++)
        {
            zchar = encoded_word[i];

            if (zchar == 4) shift = 1;
            else
                if (zchar == 5) shift = 2;
                else
                {
                    if ((shift == 2) && (zchar == 6))
                    {
                        zchar = 32 * encoded_word[i + 1] + encoded_word[i + 2];
                        i += 2;
                        if ((zchar >= 32) && (zchar <= 126))
                            results[cc++] = (byte)zchar;
                        else
                        {
                            int len = ZsciiToText(results + cc, zchar);
                            cc += len;
                        }
                    }
                    else
                    {
                        int len = ZsciiToText(results + cc, Alphabet[shift][zchar - 6]);
                        cc += len;
                    }
                    shift = 0;
                }
        }
        results[cc] = 0;
    }

    /// <summary>C: <c>print_dict_word</c>: print a dictionary word to stdout (mostly used by "--trace verbs").</summary>
    internal void PrintDictWord(int node)
    {
        CStr p;
        int cprinted;

        BufClear();

        if (GlulxMode == 0)
        {
            var textual_form = CStr.Alloc(64);
            p = Dictionary + 7 + DICT_ENTRY_BYTE_LENGTH * node;

            DictwordToText(p, textual_form);

            for (cprinted = 0; textual_form[cprinted] != 0; cprinted++)
                ShowUchar(textual_form[cprinted]);
        }
        else
        {
            p = Dictionary + 4 + DICT_ENTRY_BYTE_LENGTH * node;

            for (cprinted = 0; cprinted < DICT_WORD_SIZE; cprinted++)
            {
                uint ch;
                if (DICT_CHAR_SIZE == 1)
                    ch = p[1 + cprinted];
                else
                    ch = (uint)((p[4 * cprinted + 4] << 24) + (p[4 * cprinted + 5] << 16) + (p[4 * cprinted + 6] << 8) + p[4 * cprinted + 7]);
                if (ch == 0)
                    break;
                ShowUchar(ch);
            }
        }

        BufTerm();

        Printf("%s", DictShowBuf);
    }

    /// <summary>The flags shown for a dictionary entry, common to recursively_show_z and _g.</summary>
    private void ShowDictFlags(int flags)
    {
        if ((flags & NOUN_DFLAG) != 0)
            BufPutBytes("noun ");
        else
            BufPutBytes("     ");
        if ((flags & PLURAL_DFLAG) != 0)
            BufPutBytes("p ");
        else
            BufPutBytes("  ");
        if ((flags & SING_DFLAG) != 0)
            BufPutBytes("s ");
        else
            BufPutBytes("  ");
        if (DICT_TRUNCATE_FLAG != 0)
        {
            if ((flags & TRUNC_DFLAG) != 0)
                BufPutBytes("tr ");
            else
                BufPutBytes("   ");
        }
    }

    /// <summary>
    /// C: <c>static recursively_show_z</c>: display one node of the dictionary tree, writing to
    /// dict_show_buf. Called from both show_dictionary() and write_dictionary_to_transcript().
    /// </summary>
    internal void RecursivelyShowZ(int node, int level)
    {
        int i, cprinted, flags; CStr p;
        var buf = CStr.Alloc(64);
        int res = (VersionNumber == 3) ? 4 : 6; /* byte length of encoded text */

        if (Dtree[node].Branch[0] != VACANT)
            RecursivelyShowZ(Dtree[node].Branch[0], level);

        p = Dictionary + 7 + DICT_ENTRY_BYTE_LENGTH * node;

        DictwordToText(p, buf);

        for (cprinted = 0; buf[cprinted] != 0; cprinted++)
            ShowUchar(buf[cprinted]);
        for (; cprinted < 4 + ((VersionNumber == 3) ? 6 : 9); cprinted++)
            BufPutByte((byte)' ');
        DictShowLinelen += cprinted;

        /* Level 1+ is used when printing to stdout, not when writing to the
           transcript file. */
        if (level >= 1)
        {
            if (level >= 2)
            {
                for (i = 0; i < DICT_ENTRY_BYTE_LENGTH; i++)
                {
                    C.Sprintf(buf, "%02x ", p[i]);
                    BufPutBytes(buf);
                }
            }

            flags = p[res];
            ShowDictFlags(flags);
            if ((flags & PREP_DFLAG) != 0)
            {
                if (GrammarVersionNumber == 1)
                {
                    C.Sprintf(buf, "preposition:%d  ", (int)p[res + 2]);
                    BufPutBytes(buf);
                }
                else
                {
                    BufPutBytes("preposition    ");
                }
            }
            if ((flags & META_DFLAG) != 0)
            {
                BufPutBytes("meta");
            }
            if ((flags & VERB_DFLAG) != 0)
            {
                C.Sprintf(buf, "verb:%d  ", (int)p[res + 1]);
                BufPutBytes(buf);
            }

            BufPutByte((byte)'\n');
            DictShowLinelen = 0;
        }

        /* Show five words per line in classic TRANSCRIPT_FORMAT=0; one per line
           in the new TRANSCRIPT_FORMAT=1. (But we don't linebreak after an
           empty line.) */
        if (DictShowLinelen >= 64 || (DictShowLinelen > 0 && TRANSCRIPT_FORMAT == 1))
        {
            BufPutByte((byte)'\n');
            DictShowLinelen = 0;
        }

        if (Dtree[node].Branch[1] != VACANT)
            RecursivelyShowZ(Dtree[node].Branch[1], level);
    }

    /// <summary>C: <c>static recursively_show_g</c>: as recursively_show_z, for Glulx.</summary>
    internal void RecursivelyShowG(int node, int level)
    {
        int i, cprinted;
        CStr p;
        var buf = CStr.Alloc(64);

        if (Dtree[node].Branch[0] != VACANT)
            RecursivelyShowG(Dtree[node].Branch[0], level);

        p = Dictionary + 4 + DICT_ENTRY_BYTE_LENGTH * node;

        for (cprinted = 0; cprinted < DICT_WORD_SIZE; cprinted++)
        {
            uint ch;
            if (DICT_CHAR_SIZE == 1)
                ch = p[1 + cprinted];
            else
                ch = (uint)((p[4 * cprinted + 4] << 24) + (p[4 * cprinted + 5] << 16) + (p[4 * cprinted + 6] << 8) + p[4 * cprinted + 7]);
            if (ch == 0)
                break;
            ShowUchar(ch);
        }
        for (; cprinted < DICT_WORD_SIZE + 4; cprinted++)
            BufPutByte((byte)' ');
        DictShowLinelen += cprinted;

        /* Level 1+ is used when printing to stdout, not when writing to the
           transcript file. */
        if (level >= 1)
        {
            int flagpos = (DICT_CHAR_SIZE == 1) ? (DICT_WORD_SIZE + 1) : (DICT_WORD_BYTES + 4);
            int flags = (p[flagpos + 0] << 8) | p[flagpos + 1];
            int verbnum = (p[flagpos + 2] << 8) | p[flagpos + 3];
            if (level >= 2)
            {
                for (i = 0; i < DICT_ENTRY_BYTE_LENGTH; i++)
                {
                    C.Sprintf(buf, "%02x ", p[i]);
                    BufPutBytes(buf);
                }
            }
            ShowDictFlags(flags);
            if ((flags & PREP_DFLAG) != 0)
                BufPutBytes("preposition    ");
            if ((flags & META_DFLAG) != 0)
                BufPutBytes("meta");
            if ((flags & VERB_DFLAG) != 0)
            {
                C.Sprintf(buf, "verb:%d  ", verbnum);
                BufPutBytes(buf);
            }
            BufPutByte((byte)'\n');
            DictShowLinelen = 0;
        }

        /* Show five words per line in classic TRANSCRIPT_FORMAT=0; one per line
           in the new TRANSCRIPT_FORMAT=1. (But we don't linebreak after an
           empty line.) */
        if (DictShowLinelen >= 64 || (DictShowLinelen > 0 && TRANSCRIPT_FORMAT == 1))
        {
            BufPutByte((byte)'\n');
            DictShowLinelen = 0;
        }

        if (Dtree[node].Branch[1] != VACANT)
            RecursivelyShowG(Dtree[node].Branch[1], level);
    }

    /// <summary>C: <c>static show_alphabet</c></summary>
    internal void ShowAlphabet(int i)
    {
        int j, c; var chartext = CStr.Alloc(8);

        for (j = 0; j < 26; j++)
        {
            if (i == 2 && j == 0)
            {
                Printf("esc"); /* escape for a ten-bit ZSCII code */
                continue;
            }

            c = Alphabet[i][j];

            if (AlphabetUsed[26 * i + j] == 0) Printf("("); else Printf(" ");

            ZsciiToText(chartext, c);
            Printf("%s", chartext);

            if (AlphabetUsed[26 * i + j] == 0) Printf(")"); else Printf(" ");
        }
        Printf("\n");
    }

    /// <summary>
    /// C: <c>show_dictionary</c>. Level 0: show words only. Level 1: show words and flags.
    /// Level 2: also show bytes.
    /// </summary>
    internal void ShowDictionary(int level)
    {
        Printf("Dictionary contains %d entries:\n", DictEntries);

        if (DictEntries != 0)
        {
            BufClear();
            if (GlulxMode == 0)
                RecursivelyShowZ(Root, level);
            else
                RecursivelyShowG(Root, level);
            BufTerm();
            Printf("%s", DictShowBuf);
        }

        if (GlulxMode == 0)
        {
            /* Also print the Z-machine alphabet. This is entries 6-31
               of each alphabet row. (Entries 0-5 are reserved for special
               stuff.)
            */
            Printf("\nZ-machine alphabet entries:\n");
            ShowAlphabet(0);
            ShowAlphabet(1);
            ShowAlphabet(2);
        }
    }

    /// <summary>C: <c>write_dictionary_to_transcript</c></summary>
    internal void WriteDictionaryToTranscript()
    {
        int last, pos;

        WriteToTranscriptFile("", STRCTX_INFO);

        EnsureMemoryListAvailable(DictShowBufMemlist, 80);
        C.Sprintf(DictShowBuf, "[Dictionary contains %d entries:]", DictEntries);
        WriteToTranscriptFile(DictShowBuf, STRCTX_INFO);

        BufClear();

        if (DictEntries != 0)
        {
            if (GlulxMode == 0)
                RecursivelyShowZ(Root, 0);
            else
                RecursivelyShowG(Root, 0);
        }

        BufTerm();

        /* The dictionary text has newlines. We want to break up these
           calls by newline. */

        last = 0;

        while (DictShowBuf[last] != 0)
        {
            pos = last;
            while (DictShowBuf[pos] != 0 && DictShowBuf[pos] != '\n')
            {
                pos++;
            }

            if (DictShowBuf[pos] != 0)
            {
                DictShowBuf[pos] = 0;
                pos++;
            }
            WriteToTranscriptFile(DictShowBuf + last, STRCTX_DICT);

            last = pos;
        }
    }

    /// <summary>C: <c>show_unicode_translation_table</c></summary>
    internal void ShowUnicodeTranslationTable()
    {
        int i, j;
        var buf = CStr.Alloc(64);

        if (GlulxMode != 0)
        {
            Printf("Glulx does not have a Unicode translation table.\n");
            return;
        }

        if (ZsciiDefnModified == 0)
        {
            Printf("The Unicode translation table is not used.\n");
            return;
        }

        Printf("Z-machine Unicode translation table:\n");

        BufClear();

        for (i = 0; i < ZsciiHighWaterMark; i++)
        {
            j = ZsciiToUnicode(155 + i);
            C.Sprintf(buf, "  $%02x: ", 155 + i);
            BufPutBytes(buf);

            /* show_uchar() may show an escape code or the literal character.
               If it showed the literal character, we'll add the escape code
               for good luck. */
            if (ShowUchar((uint)j) != 0)
            {
                C.Sprintf(buf, " @{%x}", j);
                BufPutBytes(buf);
            }
            BufPutByte((byte)'\n');
        }

        BufTerm();
        Printf("%s", DictShowBuf);
    }

    // ========================================================================
    //   Data structure management routines
    // ------------------------------------------------------------------------

    /// <summary>C: <c>init_text_vars</c></summary>
    internal void InitTextVars()
    {
        int j;

        Opttext = CStr.Null;
        Opttextlen = 0;
        Bestyet = null!;
        Bestyet2 = null!;
        Tlbtab = null!;
        Grandtable = null!;
        Grandflags = null!;

        TranslatedText = CStr.Null;
        TempSymbol = CStr.Null;
        AllText = CStr.Null;

        for (j = 0; j < 256; j++) AbbrevsLookup[j] = -1;

        TotalZcharsTrans = 0;
        DictShowLen = 0;
        DictShowLinelen = 0;

        Dictionary = CStr.Null;
        DictionaryTop = 0;
        Dtree = null!;
        FinalDictOrder = null!;
        DictSortCodes = CStr.Null;
        PreparedSort = CStr.Null;
        DictEntries = 0;

        NoUserStrings = 0;

        StaticStringsArea = CStr.Null;
        AbbreviationsOptimalParseSchedule = null!;
        AbbreviationsOptimalParseScores = null!;

        CompressedOffsets = null!;
        HuffEntities = null!;
        Hufflist = null!;
        UnicodeUsageEntries = null!;
    }

    /// <summary>C: <c>text_begin_pass</c></summary>
    internal void TextBeginPass()
    {
        AbbrevsLookupTableMade = FALSE;
        NoAbbreviations = 0;
        AbbreviationsTotaltext = 0;
        TotalCharsTrans = 0; TotalBytesTrans = 0;
        AllTextTop = 0;
        DictionaryBeginPass();
        LowStringsTop = 0;

        StaticStringsExtent = 0;
        NoStrings = 0;
        NoDynamicStrings = 0;
        NoUnicodeChars = 0;
        NoUserStrings = 0;
    }

    // Note: for allocation and deallocation of all_the_text, see inform.c

    /// <summary>C: <c>text_allocate_arrays</c></summary>
    internal void TextAllocateArrays()
    {
        int ix;

        InitialiseMemoryList<byte>(TranslatedTextMemlist,
            Sizeof.uchar, 8000, v => TranslatedText = new CStr(v),
            "translated text holding area");

        InitialiseMemoryList<byte>(TempSymbolMemlist,
            Sizeof.uchar, 32, v => TempSymbol = new CStr(v),
            "temporary symbol name");

        InitialiseMemoryList<byte>(AllTextMemlist,
            Sizeof.uchar, 0, v => AllText = new CStr(v),
            "transcription text for optimise");

        InitialiseMemoryList<byte>(StaticStringsAreaMemlist,
            Sizeof.uchar, 128, v => StaticStringsArea = new CStr(v),
            "static strings area");

        InitialiseMemoryList<byte>(AbbreviationsTextMemlist,
            Sizeof.uchar, 64, v => AbbreviationsText = new CStr(v),
            "abbreviation text");

        InitialiseMemoryList<Abbreviation>(AbbreviationsMemlist,
            Sizeof.abbreviation, 64, v => Abbreviations = v!,
            "abbreviations");

        InitialiseMemoryList<int>(AbbreviationsOptimalParseScheduleMemlist,
            Sizeof.@int, 0, v => AbbreviationsOptimalParseSchedule = v!,
            "abbreviations optimal parse schedule");
        InitialiseMemoryList<int>(AbbreviationsOptimalParseScoresMemlist,
            Sizeof.@int, 0, v => AbbreviationsOptimalParseScores = v!,
            "abbreviations optimal parse scores");

        InitialiseMemoryList<DictTreeNode>(DtreeMemlist,
            SizeofDictTreeNode, 1500, v => Dtree = v!,
            "red-black tree for dictionary");
        InitialiseMemoryList<byte>(DictSortCodesMemlist,
            Sizeof.uchar, 1500 * DICT_WORD_BYTES, v => DictSortCodes = new CStr(v),
            "dictionary sort codes");
        InitialiseMemoryList<byte>(PreparedSortMemlist,
            Sizeof.uchar, DICT_WORD_BYTES, v => PreparedSort = new CStr(v),
            "prepared sort buffer");

        FinalDictOrder = null!; /* will be allocated at sort_dictionary() time */

        /* The exact size will be 7+7*num for z3, 7+9*num for z4+,
           4+DICT_ENTRY_BYTE_LENGTH*num for Glulx. But this is just an initial
           allocation; we don't have to be precise. */
        InitialiseMemoryList<byte>(DictionaryMemlist,
            Sizeof.uchar, 1000 * DICT_ENTRY_BYTE_LENGTH, v => Dictionary = new CStr(v),
            "dictionary");

        InitialiseMemoryList<byte>(LowStringsMemlist,
            Sizeof.uchar, 1024, v => LowStrings = new CStr(v),
            "low (abbreviation) strings");

        InitialiseMemoryList<byte>(DictShowBufMemlist,
            Sizeof.uchar, 16, v => DictShowBuf = new CStr(v),
            "dictionary display buffer");

        HuffEntities = null!;
        Hufflist = null!;
        UnicodeUsageEntries = null!;
        DoneCompression = FALSE;
        CompressionTableSize = 0;
        CompressedOffsets = null!;

        InitialiseMemoryList<UnicodeUsage>(UnicodeUsageEntriesMemlist,
            SizeofUnicodeUsage, 0, v => UnicodeUsageEntries = v!,
            "unicode entity entries");

        /* hufflist and huff_entities will be allocated at compress_game_text() time. */

        /* This hash table is only used in Glulx */
        for (ix = 0; ix < UNICODE_HASH_BUCKETS; ix++)
            UnicodeUsageHash[ix] = -1;

        InitialiseMemoryList<int>(CompressedOffsetsMemlist,
            Sizeof.int32, 0, v => CompressedOffsets = v!,
            "static strings index table");
    }

    /// <summary>C: <c>extract_all_text</c></summary>
    internal void ExtractAllText()
    {
        /* optimise_abbreviations() is called after free_arrays(). Therefore,
           we need to preserve the text transcript where it will not be
           freed up. We do this by copying the pointer to opttext. */
        Opttext = AllText;
        Opttextlen = AllTextTop;

        /* Re-init all_text_memlist. This causes it to forget all about the
           old pointer. Deallocating it in text_free_arrays() will be a no-op. */
        InitialiseMemoryList<byte>(AllTextMemlist,
            Sizeof.uchar, 0, v => AllText = new CStr(v),
            "dummy transcription text");
    }

    /// <summary>C's <c>my_free(&amp;field, ...)</c> for a field holding an array.</summary>
    private void FreeArrayField<T>(ref T[] field, CStr whatfor)
    {
        T[]? t = field;
        MyFree(ref t, whatfor);
        field = t!;
    }

    /// <summary>C: <c>text_free_arrays</c></summary>
    internal void TextFreeArrays()
    {
        DeallocateMemoryList(TranslatedTextMemlist);
        DeallocateMemoryList(TempSymbolMemlist);

        DeallocateMemoryList(AllTextMemlist);

        DeallocateMemoryList(LowStringsMemlist);
        DeallocateMemoryList(DictShowBufMemlist);
        DeallocateMemoryList(AbbreviationsTextMemlist);
        DeallocateMemoryList(AbbreviationsMemlist);

        DeallocateMemoryList(AbbreviationsOptimalParseScheduleMemlist);
        DeallocateMemoryList(AbbreviationsOptimalParseScoresMemlist);

        DeallocateMemoryList(DtreeMemlist);
        DeallocateMemoryList(DictSortCodesMemlist);
        DeallocateMemoryList(PreparedSortMemlist);
        FreeArrayField(ref FinalDictOrder, "final dictionary ordering table");

        DeallocateMemoryList(DictionaryMemlist);

        DeallocateMemoryList(CompressedOffsetsMemlist);
        FreeArrayField(ref Hufflist, "huffman node list");
        FreeArrayField(ref HuffEntities, "huffman entities");

        DeallocateMemoryList(UnicodeUsageEntriesMemlist);

        DeallocateMemoryList(StaticStringsAreaMemlist);
    }

    /// <summary>C: <c>ao_free_arrays</c>: called only after optimise_abbreviations() runs.</summary>
    internal void AoFreeArrays()
    {
        int i;
        Optab[]? bestyet = Bestyet, bestyet2 = Bestyet2;
        if (bestyet is not null)
        {
            for (i = 0; i < MAX_BESTYET; i++)
            {
                MyFree(ref bestyet[i].Text, "bestyet.text");
            }
        }
        if (bestyet2 is not null)
        {
            for (i = 0; i < MAX_ABBREVS; i++)
            {
                MyFree(ref bestyet2[i].Text, "bestyet2.text");
            }
        }

        MyFree(ref Opttext, "stashed transcript for optimisation");
        FreeArrayField(ref Bestyet, "bestyet");
        FreeArrayField(ref Bestyet2, "bestyet2");
        FreeArrayField(ref Grandtable, "grandtable");
        FreeArrayField(ref Grandflags, "grandflags");

        DeallocateMemoryList(TlbtabMemlist);

        /* This was re-inited, so we should re-deallocate it. */
        DeallocateMemoryList(AllTextMemlist);
    }
}
