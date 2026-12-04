// Ported from Inform 6.45: verbs.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int grammar_version_number</c></summary>
    internal int GrammarVersionNumber;

    /// <summary>C: <c>int32 grammar_version_symbol</c></summary>
    internal int GrammarVersionSymbol;

    /// <summary>C: <c>int32 grammar_meta_value_symbol</c></summary>
    internal int GrammarMetaValueSymbol;

    /// <summary>C: <c>int no_actions</c></summary>
    internal int NoActions;

    /// <summary>C: <c>int no_fake_actions</c></summary>
    internal int NoFakeActions;

    /// <summary>C: <c>int any_action_symbols</c></summary>
    internal int AnyActionSymbols;

    /// <summary>C: <c>int no_adjectives</c></summary>
    internal int NoAdjectives;

    /// <summary>C: <c>int no_Inform_verbs</c></summary>
    internal int NoInformVerbs;

    /// <summary>C: <c>int no_grammar_token_routines</c></summary>
    internal int NoGrammarTokenRoutines;

    /// <summary>C: <c>static English_verb_t * English_verbs</c></summary>
    internal EnglishVerb[] EnglishVerbs = null!;

    /// <summary>C: <c>static memory_list English_verbs_memlist</c></summary>
    internal MemoryList EnglishVerbsMemlist = new();

    /// <summary>C: <c>static int English_verbs_count</c></summary>
    internal int EnglishVerbsCount;

    /// <summary>C: <c>static char * English_verbs_text</c></summary>
    internal CStr EnglishVerbsText;

    /// <summary>C: <c>static memory_list English_verbs_text_memlist</c></summary>
    internal MemoryList EnglishVerbsTextMemlist = new();

    /// <summary>C: <c>static int English_verbs_text_size</c></summary>
    internal int EnglishVerbsTextSize;

    /// <summary>C: <c>verbt * Inform_verbs</c></summary>
    internal Verbt[] InformVerbs = null!;

    /// <summary>C: <c>static memory_list Inform_verbs_memlist</c></summary>
    internal MemoryList InformVerbsMemlist = new();

    /// <summary>C: <c>uchar * grammar_lines</c></summary>
    internal CStr GrammarLines;

    /// <summary>C: <c>static memory_list grammar_lines_memlist</c></summary>
    internal MemoryList GrammarLinesMemlist = new();

    /// <summary>C: <c>int32 grammar_lines_top</c></summary>
    internal int GrammarLinesTop;

    /// <summary>C: <c>int no_grammar_lines</c></summary>
    internal int NoGrammarLines;

    /// <summary>C: <c>int no_grammar_tokens</c></summary>
    internal int NoGrammarTokens;

    /// <summary>C: <c>actioninfo * actions</c></summary>
    internal Actioninfo[] Actions = null!;

    /// <summary>C: <c>memory_list actions_memlist</c></summary>
    internal MemoryList ActionsMemlist = new();

    /// <summary>C: <c>int32 * grammar_token_routine</c></summary>
    internal int[] GrammarTokenRoutine = null!;

    /// <summary>C: <c>static memory_list grammar_token_routine_memlist</c></summary>
    internal MemoryList GrammarTokenRoutineMemlist = new();

    /// <summary>C: <c>actionsort * sorted_actions</c></summary>
    internal Actionsort[] SortedActions = null!;

    /// <summary>C: <c>int no_meta_actions</c></summary>
    internal int NoMetaActions;

    /// <summary>C: <c>int32 * adjectives</c></summary>
    internal int[] Adjectives = null!;

    /// <summary>C: <c>static memory_list adjectives_memlist</c></summary>
    internal MemoryList AdjectivesMemlist = new();

    /// <summary>C: <c>static uchar * adjective_sort_code</c></summary>
    internal CStr AdjectiveSortCode;

    /// <summary>C: <c>static memory_list adjective_sort_code_memlist</c></summary>
    internal MemoryList AdjectiveSortCodeMemlist = new();

    /// <summary>C: <c>static memory_list action_symname_memlist</c></summary>
    internal MemoryList ActionSymnameMemlist = new();

    /// <summary>C: <c>set_grammar_version</c>: <c>void (int)</c></summary>
    internal void SetGrammarVersion(int val) => throw Seam.NotPorted("verbs.c", "set_grammar_version");

    /// <summary>C: <c>set_grammar_option_constant</c>: <c>int (int, assembly_operand)</c></summary>
    internal int SetGrammarOptionConstant(int optnum, AssemblyOperand AO) => throw Seam.NotPorted("verbs.c", "set_grammar_option_constant");

    /// <summary>C: <c>static list_grammar_line_v1</c>: <c>void (int)</c></summary>
    internal void ListGrammarLineV1(int mark) => throw Seam.NotPorted("verbs.c", "list_grammar_line_v1");

    /// <summary>C: <c>static list_grammar_line_v2</c>: <c>void (int)</c></summary>
    internal void ListGrammarLineV2(int mark) => throw Seam.NotPorted("verbs.c", "list_grammar_line_v2");

    /// <summary>C: <c>static list_grammar_line_v3</c>: <c>void (int)</c></summary>
    internal void ListGrammarLineV3(int mark) => throw Seam.NotPorted("verbs.c", "list_grammar_line_v3");

    /// <summary>C: <c>list_verb_table</c>: <c>void (void)</c></summary>
    internal void ListVerbTable() => throw Seam.NotPorted("verbs.c", "list_verb_table");

    /// <summary>C: <c>list_action_table</c>: <c>void (void)</c></summary>
    internal void ListActionTable() => throw Seam.NotPorted("verbs.c", "list_action_table");

    /// <summary>C: <c>static new_action</c>: <c>void (char *, int)</c></summary>
    internal void NewAction(CStr b, int c) => throw Seam.NotPorted("verbs.c", "new_action");

    /// <summary>C: <c>lowest_fake_action</c>: <c>int (void)</c></summary>
    internal int LowestFakeAction() => throw Seam.NotPorted("verbs.c", "lowest_fake_action");

    /// <summary>C: <c>make_fake_action</c>: <c>void (void)</c></summary>
    internal void MakeFakeAction() => throw Seam.NotPorted("verbs.c", "make_fake_action");

    /// <summary>C: <c>action_of_name</c>: <c>assembly_operand (char *)</c></summary>
    internal AssemblyOperand ActionOfName(CStr name) => throw Seam.NotPorted("verbs.c", "action_of_name");

    /// <summary>C: <c>find_the_actions</c>: <c>void (void)</c></summary>
    internal void FindTheActions() => throw Seam.NotPorted("verbs.c", "find_the_actions");

    /// <summary>C: <c>static make_adjective_v1</c>: <c>int (char *)</c></summary>
    internal int MakeAdjectiveV1(CStr English_word) => throw Seam.NotPorted("verbs.c", "make_adjective_v1");

    /// <summary>C: <c>static make_adjective_v3</c>: <c>int (char *)</c></summary>
    internal int MakeAdjectiveV3(CStr English_word) => throw Seam.NotPorted("verbs.c", "make_adjective_v3");

    /// <summary>C: <c>static make_parsing_routine</c>: <c>int (int32)</c></summary>
    internal int MakeParsingRoutine(int routine_address) => throw Seam.NotPorted("verbs.c", "make_parsing_routine");

    /// <summary>C: <c>static find_verb_entry</c>: <c>int (int)</c></summary>
    internal int FindVerbEntry(int dictword) => throw Seam.NotPorted("verbs.c", "find_verb_entry");

    /// <summary>C: <c>static renumber_verb</c>: <c>int (int, int)</c></summary>
    internal int RenumberVerb(int dictword, int new_number) => throw Seam.NotPorted("verbs.c", "renumber_verb");

    /// <summary>C: <c>static print_verbs_by_number</c>: <c>void (int)</c></summary>
    internal void PrintVerbsByNumber(int num) => throw Seam.NotPorted("verbs.c", "print_verbs_by_number");

    /// <summary>C: <c>static get_existing_verb</c>: <c>int (int *)</c></summary>
    internal int GetExistingVerb(ref int dictref) => throw Seam.NotPorted("verbs.c", "get_existing_verb");

    /// <summary>C: <c>locate_dead_grammar_lines</c>: <c>void (void)</c></summary>
    internal void LocateDeadGrammarLines() => throw Seam.NotPorted("verbs.c", "locate_dead_grammar_lines");

    /// <summary>C: <c>static ensure_grammar_lines_available</c>: <c>void (int, int)</c></summary>
    internal void EnsureGrammarLinesAvailable(int verbnum, int num) => throw Seam.NotPorted("verbs.c", "ensure_grammar_lines_available");

    /// <summary>C: <c>static grammar_line</c>: <c>int (int, int, int)</c></summary>
    internal int GrammarLine(int verbnum, int allmeta, int line) => throw Seam.NotPorted("verbs.c", "grammar_line");

    /// <summary>C: <c>make_verb</c>: <c>void (void)</c></summary>
    internal void MakeVerb() => throw Seam.NotPorted("verbs.c", "make_verb");

    /// <summary>C: <c>extend_verb</c>: <c>void (void)</c></summary>
    internal void ExtendVerb() => throw Seam.NotPorted("verbs.c", "extend_verb");

    /// <summary>C: <c>static do_extend_verb</c>: <c>void (int, int)</c></summary>
    internal void DoExtendVerb(int Inform_verb, int extend_mode) => throw Seam.NotPorted("verbs.c", "do_extend_verb");

    /// <summary>C: <c>sort_actions</c>: <c>void (void)</c></summary>
    internal void SortActions() => throw Seam.NotPorted("verbs.c", "sort_actions");

    /// <summary>C: <c>init_verbs_vars</c>: <c>void (void)</c></summary>
    internal void InitVerbsVars() => throw Seam.NotPorted("verbs.c", "init_verbs_vars");

    /// <summary>C: <c>verbs_begin_pass</c>: <c>void (void)</c></summary>
    internal void VerbsBeginPass() => throw Seam.NotPorted("verbs.c", "verbs_begin_pass");

    /// <summary>C: <c>verbs_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void VerbsAllocateArrays() => throw Seam.NotPorted("verbs.c", "verbs_allocate_arrays");

    /// <summary>C: <c>verbs_free_arrays</c>: <c>void (void)</c></summary>
    internal void VerbsFreeArrays() => throw Seam.NotPorted("verbs.c", "verbs_free_arrays");

}
