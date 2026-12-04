// Ported from Inform 6.45: inform.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>static int in_compilation</c></summary>
    internal int InCompilation;

    /// <summary>C: <c>static int no_compilations</c></summary>
    internal int NoCompilations;

    /// <summary>C: <c>int endofpass_flag</c></summary>
    internal int EndofpassFlag;

    /// <summary>C: <c>int version_number</c></summary>
    internal int VersionNumber;

    /// <summary>C: <c>int instruction_set_number</c></summary>
    internal int InstructionSetNumber;

    /// <summary>C: <c>int extend_memory_map</c></summary>
    internal int ExtendMemoryMap;

    /// <summary>C: <c>int32 scale_factor</c></summary>
    internal int ScaleFactor;

    /// <summary>C: <c>int32 length_scale_factor</c></summary>
    internal int LengthScaleFactor;

    /// <summary>C: <c>int32 requested_glulx_version</c></summary>
    internal int RequestedGlulxVersion;

    /// <summary>C: <c>int32 final_glulx_version</c></summary>
    internal int FinalGlulxVersion;

    /// <summary>C: <c>int WORDSIZE</c></summary>
    internal int WORDSIZE;

    /// <summary>C: <c>int32 MAXINTWORD</c></summary>
    internal int MAXINTWORD;

    /// <summary>C: <c>int INDIV_PROP_START</c></summary>
    internal int INDIV_PROP_START;

    /// <summary>C: <c>int OBJECT_BYTE_LENGTH</c></summary>
    internal int OBJECT_BYTE_LENGTH;

    /// <summary>C: <c>int DICT_ENTRY_BYTE_LENGTH</c></summary>
    internal int DICT_ENTRY_BYTE_LENGTH;

    /// <summary>C: <c>int DICT_ENTRY_FLAG_POS</c></summary>
    internal int DICT_ENTRY_FLAG_POS;

    /// <summary>C: <c>int asm_trace_level</c></summary>
    internal int AsmTraceLevel;

    /// <summary>C: <c>int expr_trace_level</c></summary>
    internal int ExprTraceLevel;

    /// <summary>C: <c>int tokens_trace_level</c></summary>
    internal int TokensTraceLevel;

    /// <summary>C: <c>int concise_switch</c></summary>
    internal int ConciseSwitch;

    /// <summary>C: <c>int economy_switch</c></summary>
    internal int EconomySwitch;

    /// <summary>C: <c>int frequencies_setting</c></summary>
    internal int FrequenciesSetting;

    /// <summary>C: <c>int ignore_switches_switch</c></summary>
    internal int IgnoreSwitchesSwitch;

    /// <summary>C: <c>int debugfile_switch</c></summary>
    internal int DebugfileSwitch;

    /// <summary>C: <c>int memout_switch</c></summary>
    internal int MemoutSwitch;

    /// <summary>C: <c>int printprops_switch</c></summary>
    internal int PrintpropsSwitch;

    /// <summary>C: <c>int printactions_switch</c></summary>
    internal int PrintactionsSwitch;

    /// <summary>C: <c>int obsolete_switch</c></summary>
    internal int ObsoleteSwitch;

    /// <summary>C: <c>int transcript_switch</c></summary>
    internal int TranscriptSwitch;

    /// <summary>C: <c>int statistics_switch</c></summary>
    internal int StatisticsSwitch;

    /// <summary>C: <c>int optimise_switch</c></summary>
    internal int OptimiseSwitch;

    /// <summary>C: <c>int version_set_switch</c></summary>
    internal int VersionSetSwitch;

    /// <summary>C: <c>int nowarnings_switch</c></summary>
    internal int NowarningsSwitch;

    /// <summary>C: <c>int errorwarnings_switch</c></summary>
    internal int ErrorwarningsSwitch;

    /// <summary>C: <c>int hash_switch</c></summary>
    internal int HashSwitch;

    /// <summary>C: <c>int memory_map_setting</c></summary>
    internal int MemoryMapSetting;

    /// <summary>C: <c>int oddeven_packing_switch</c></summary>
    internal int OddevenPackingSwitch;

    /// <summary>C: <c>int define_DEBUG_switch</c></summary>
    internal int DefineDEBUGSwitch;

    /// <summary>C: <c>int runtime_error_checking_switch</c></summary>
    internal int RuntimeErrorCheckingSwitch;

    /// <summary>C: <c>int define_INFIX_switch</c></summary>
    internal int DefineINFIXSwitch;

    /// <summary>C: <c>int compression_switch</c></summary>
    internal int CompressionSwitch;

    /// <summary>C: <c>int character_set_setting</c></summary>
    internal int CharacterSetSetting;

    /// <summary>C: <c>int character_set_unicode</c></summary>
    internal int CharacterSetUnicode;

    /// <summary>C: <c>int error_format</c></summary>
    internal int ErrorFormat;

    /// <summary>C: <c>int asm_trace_setting</c></summary>
    internal int AsmTraceSetting;

    /// <summary>C: <c>int bpatch_trace_setting</c></summary>
    internal int BpatchTraceSetting;

    /// <summary>C: <c>int symdef_trace_setting</c></summary>
    internal int SymdefTraceSetting;

    /// <summary>C: <c>int expr_trace_setting</c></summary>
    internal int ExprTraceSetting;

    /// <summary>C: <c>int tokens_trace_setting</c></summary>
    internal int TokensTraceSetting;

    /// <summary>C: <c>int optabbrevs_trace_setting</c></summary>
    internal int OptabbrevsTraceSetting;

    /// <summary>C: <c>int double_space_setting</c></summary>
    internal int DoubleSpaceSetting;

    /// <summary>C: <c>int trace_fns_setting</c></summary>
    internal int TraceFnsSetting;

    /// <summary>C: <c>int files_trace_setting</c></summary>
    internal int FilesTraceSetting;

    /// <summary>C: <c>int list_verbs_setting</c></summary>
    internal int ListVerbsSetting;

    /// <summary>C: <c>int list_dict_setting</c></summary>
    internal int ListDictSetting;

    /// <summary>C: <c>int list_unicode_setting</c></summary>
    internal int ListUnicodeSetting;

    /// <summary>C: <c>int list_objects_setting</c></summary>
    internal int ListObjectsSetting;

    /// <summary>C: <c>int list_symbols_setting</c></summary>
    internal int ListSymbolsSetting;

    /// <summary>C: <c>int store_the_text</c></summary>
    internal int StoreTheText;

    /// <summary>C: <c>static int r_e_c_s_set</c></summary>
    internal int RECSSet;

    /// <summary>C: <c>int glulx_mode</c></summary>
    internal int GlulxMode;

    /// <summary>C: <c>static int cli_files_specified</c></summary>
    internal int CliFilesSpecified;

    /// <summary>C: <c>static int convert_filename_flag</c></summary>
    internal int ConvertFilenameFlag;

    /// <summary>C: <c>char[8192] Source_Name</c></summary>
    internal sbyte[] SourceName = new sbyte[8192];

    /// <summary>C: <c>char[8192] Code_Name</c></summary>
    internal sbyte[] CodeName = new sbyte[8192];

    /// <summary>C: <c>static char * cli_file1</c></summary>
    internal CStr CliFile1;

    /// <summary>C: <c>static char * cli_file2</c></summary>
    internal CStr CliFile2;

    /// <summary>C: <c>static char[8192] Source_Path</c></summary>
    internal sbyte[] SourcePath = new sbyte[8192];

    /// <summary>C: <c>static char[8192] Include_Path</c></summary>
    internal sbyte[] IncludePath = new sbyte[8192];

    /// <summary>C: <c>static char[8192] Code_Path</c></summary>
    internal sbyte[] CodePath = new sbyte[8192];

    /// <summary>C: <c>static char[8192] current_source_path</c></summary>
    internal sbyte[] CurrentSourcePath = new sbyte[8192];

    /// <summary>C: <c>char[8192] Debugging_Name</c></summary>
    internal sbyte[] DebuggingName = new sbyte[8192];

    /// <summary>C: <c>char[8192] Transcript_Name</c></summary>
    internal sbyte[] TranscriptName = new sbyte[8192];

    /// <summary>C: <c>char[8192] Language_Name</c></summary>
    internal sbyte[] LanguageName = new sbyte[8192];

    /// <summary>C: <c>char[8192] Charset_Map</c></summary>
    internal sbyte[] CharsetMap = new sbyte[8192];

    /// <summary>C: <c>static char[8192] ICL_Path</c></summary>
    internal sbyte[] ICLPath = new sbyte[8192];

    /// <summary>C: <c>int output_has_occurred</c></summary>
    internal int OutputHasOccurred;

    /// <summary>C: <c>char[256] banner_line</c></summary>
    internal sbyte[] BannerLine = new sbyte[256];

    /// <summary>C: <c>select_version</c>: <c>void (int)</c></summary>
    internal void SelectVersion(int vn) => throw Seam.NotPorted("inform.c", "select_version");

    /// <summary>C: <c>static select_glulx_version</c>: <c>int (char *)</c></summary>
    internal int SelectGlulxVersion(CStr str) => throw Seam.NotPorted("inform.c", "select_glulx_version");

    /// <summary>C: <c>static set_compile_variables</c>: <c>void ()</c></summary>
    internal void SetCompileVariables() => throw Seam.NotPorted("inform.c", "set_compile_variables");

    /// <summary>C: <c>static reset_switch_settings</c>: <c>void (void)</c></summary>
    internal void ResetSwitchSettings() => throw Seam.NotPorted("inform.c", "reset_switch_settings");

    /// <summary>C: <c>static init_vars</c>: <c>void (void)</c></summary>
    internal void InitVars() => throw Seam.NotPorted("inform.c", "init_vars");

    /// <summary>C: <c>static begin_pass</c>: <c>void (void)</c></summary>
    internal void BeginPass() => throw Seam.NotPorted("inform.c", "begin_pass");

    /// <summary>C: <c>allocate_arrays</c>: <c>void (void)</c></summary>
    internal void AllocateArrays() => throw Seam.NotPorted("inform.c", "allocate_arrays");

    /// <summary>C: <c>free_arrays</c>: <c>void (void)</c></summary>
    internal void FreeArrays() => throw Seam.NotPorted("inform.c", "free_arrays");

    /// <summary>C: <c>static set_path_value</c>: <c>void (char *, char *)</c></summary>
    internal void SetPathValue(CStr path, CStr value) => throw Seam.NotPorted("inform.c", "set_path_value");

    /// <summary>C: <c>static prepend_path_value</c>: <c>void (char *, char *)</c></summary>
    internal void PrependPathValue(CStr path, CStr value) => throw Seam.NotPorted("inform.c", "prepend_path_value");

    /// <summary>C: <c>static set_default_paths</c>: <c>void (void)</c></summary>
    internal void SetDefaultPaths() => throw Seam.NotPorted("inform.c", "set_default_paths");

    /// <summary>C: <c>static set_path_command</c>: <c>void (char *)</c></summary>
    internal void SetPathCommand(CStr command) => throw Seam.NotPorted("inform.c", "set_path_command");

    /// <summary>C: <c>static contains_separator</c>: <c>int (char *)</c></summary>
    internal int ContainsSeparator(CStr name) => throw Seam.NotPorted("inform.c", "contains_separator");

    /// <summary>C: <c>static write_translated_name</c>: <c>int (char *, char *, char *, int, char *)</c></summary>
    internal int WriteTranslatedName(CStr new_name, CStr old_name, CStr prefix_path, int start_pos, CStr extension) => throw Seam.NotPorted("inform.c", "write_translated_name");

    /// <summary>C: <c>static check_extension</c>: <c>char *(char *, char *)</c></summary>
    internal CStr CheckExtension(CStr name, CStr extension) => throw Seam.NotPorted("inform.c", "check_extension");

    /// <summary>C: <c>translate_in_filename</c>: <c>int (int, char *, char *, int, int)</c></summary>
    internal int TranslateInFilename(int last_value, CStr new_name, CStr old_name, int same_directory_flag, int command_line_flag) => throw Seam.NotPorted("inform.c", "translate_in_filename");

    /// <summary>C: <c>static translate_icl_filename</c>: <c>int (int, char *, char *)</c></summary>
    internal int TranslateIclFilename(int last_value, CStr new_name, CStr old_name) => throw Seam.NotPorted("inform.c", "translate_icl_filename");

    /// <summary>C: <c>translate_out_filename</c>: <c>void (char *, char *)</c></summary>
    internal void TranslateOutFilename(CStr new_name, CStr old_name) => throw Seam.NotPorted("inform.c", "translate_out_filename");

    /// <summary>C: <c>static name_or_unset</c>: <c>char *(char *)</c></summary>
    internal CStr NameOrUnset(CStr p) => throw Seam.NotPorted("inform.c", "name_or_unset");

    /// <summary>C: <c>static help_on_filenames</c>: <c>void (void)</c></summary>
    internal void HelpOnFilenames() => throw Seam.NotPorted("inform.c", "help_on_filenames");

    /// <summary>C: <c>static run_pass</c>: <c>void (void)</c></summary>
    internal void RunPass() => throw Seam.NotPorted("inform.c", "run_pass");

    /// <summary>C: <c>static rennab</c>: <c>void (float)</c></summary>
    internal void Rennab(float time_taken) => throw Seam.NotPorted("inform.c", "rennab");

    /// <summary>C: <c>static compile</c>: <c>int (int, char *, char *)</c></summary>
    internal int Compile(int number_of_files_specified, CStr file1, CStr file2) => throw Seam.NotPorted("inform.c", "compile");

    /// <summary>C: <c>static cli_print_help</c>: <c>void (int)</c></summary>
    internal void CliPrintHelp(int help_level) => throw Seam.NotPorted("inform.c", "cli_print_help");

    /// <summary>C: <c>switches</c>: <c>void (char *, int)</c></summary>
    internal void Switches(CStr p, int cmode) => throw Seam.NotPorted("inform.c", "switches");

    /// <summary>C: <c>static is_icl_command</c>: <c>int (char *)</c></summary>
    internal int IsIclCommand(CStr p) => throw Seam.NotPorted("inform.c", "is_icl_command");

    /// <summary>C: <c>static icl_error</c>: <c>void (char *, int)</c></summary>
    internal void IclError(CStr filename, int line) => throw Seam.NotPorted("inform.c", "icl_error");

    /// <summary>C: <c>static icl_header_error</c>: <c>void (char *, int)</c></summary>
    internal void IclHeaderError(CStr filename, int line) => throw Seam.NotPorted("inform.c", "icl_header_error");

    /// <summary>C: <c>static is_icl_whitespace</c>: <c>int (char)</c></summary>
    internal int IsIclWhitespace(sbyte ch) => throw Seam.NotPorted("inform.c", "is_icl_whitespace");

    /// <summary>C: <c>static copy_icl_word</c>: <c>int (char *, char *, int)</c></summary>
    internal int CopyIclWord(CStr from, CStr to, int max) => throw Seam.NotPorted("inform.c", "copy_icl_word");

    /// <summary>C: <c>static execute_icl_header</c>: <c>int (char *)</c></summary>
    internal int ExecuteIclHeader(CStr argname) => throw Seam.NotPorted("inform.c", "execute_icl_header");

    /// <summary>C: <c>static run_icl_file</c>: <c>void (char *, FILE *)</c></summary>
    internal void RunIclFile(CStr filename, CFile command_file) => throw Seam.NotPorted("inform.c", "run_icl_file");

    /// <summary>C: <c>static execute_icl_command</c>: <c>void (char *)</c></summary>
    internal void ExecuteIclCommand(CStr p) => throw Seam.NotPorted("inform.c", "execute_icl_command");

    /// <summary>C: <c>static execute_dashdash_command</c>: <c>int (char *, char *)</c></summary>
    internal int ExecuteDashdashCommand(CStr p, CStr p2) => throw Seam.NotPorted("inform.c", "execute_dashdash_command");

    /// <summary>C: <c>static banner</c>: <c>void (void)</c></summary>
    internal void Banner() => throw Seam.NotPorted("inform.c", "banner");

    /// <summary>C: <c>static read_command_line</c>: <c>void (int, char **)</c></summary>
    internal void ReadCommandLine(int argc, ref CStr argv) => throw Seam.NotPorted("inform.c", "read_command_line");

    /// <summary>C: <c>main</c>: <c>int (int, char **)</c></summary>
    internal int Main(int argc, ref CStr argv) => throw Seam.NotPorted("inform.c", "main");

    /// <summary>C: <c>static sub_main</c>: <c>int (int, char **)</c></summary>
    internal int SubMain(int argc, ref CStr argv) => throw Seam.NotPorted("inform.c", "sub_main");

}
