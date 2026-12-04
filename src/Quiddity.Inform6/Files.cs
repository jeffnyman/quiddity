// Ported from Inform 6.45: files.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int total_files</c></summary>
    internal int TotalFiles;

    /// <summary>C: <c>int total_input_files</c></summary>
    internal int TotalInputFiles;

    /// <summary>C: <c>int current_input_file</c></summary>
    internal int CurrentInputFile;

    /// <summary>C: <c>static int current_origsource_file</c></summary>
    internal int CurrentOrigsourceFile;

    /// <summary>C: <c>int32 total_chars_read</c></summary>
    internal int TotalCharsRead;

    /// <summary>C: <c>static int checksum_low_byte</c></summary>
    internal int ChecksumLowByte;

    /// <summary>C: <c>static int checksum_high_byte</c></summary>
    internal int ChecksumHighByte;

    /// <summary>C: <c>static uint32 checksum_long</c></summary>
    internal uint ChecksumLong;

    /// <summary>C: <c>static int checksum_count</c></summary>
    internal int ChecksumCount;

    /// <summary>C: <c>FileId * InputFiles</c> (initialized)</summary>
    internal FileId[] InputFiles = null!;

    /// <summary>C: <c>static memory_list InputFiles_memlist</c></summary>
    internal MemoryList InputFilesMemlist = new();

    /// <summary>C: <c>static debug_backpatch_accumulator object_backpatch_accumulator</c></summary>
    internal DebugBackpatchAccumulator ObjectBackpatchAccumulator = new();

    /// <summary>C: <c>static debug_backpatch_accumulator packed_code_backpatch_accumulator</c></summary>
    internal DebugBackpatchAccumulator PackedCodeBackpatchAccumulator = new();

    /// <summary>C: <c>static debug_backpatch_accumulator code_backpatch_accumulator</c></summary>
    internal DebugBackpatchAccumulator CodeBackpatchAccumulator = new();

    /// <summary>C: <c>static debug_backpatch_accumulator global_backpatch_accumulator</c></summary>
    internal DebugBackpatchAccumulator GlobalBackpatchAccumulator = new();

    /// <summary>C: <c>static debug_backpatch_accumulator array_backpatch_accumulator</c></summary>
    internal DebugBackpatchAccumulator ArrayBackpatchAccumulator = new();

    /// <summary>C: <c>static debug_backpatch_accumulator grammar_backpatch_accumulator</c></summary>
    internal DebugBackpatchAccumulator GrammarBackpatchAccumulator = new();

    /// <summary>C: <c>FILE * sf_handle</c></summary>
    internal CFile SfHandle = null!;

    /// <summary>C: <c>FILE * transcript_file_handle</c></summary>
    internal CFile TranscriptFileHandle = null!;

    /// <summary>C: <c>int transcript_open</c></summary>
    internal int TranscriptOpen;

    /// <summary>C: <c>static FILE * Debug_fp</c></summary>
    internal CFile DebugFp = null!;

    /// <summary>C: <c>static char[64] base_64_digits</c> (initialized)</summary>
    internal sbyte[] Base64Digits = new sbyte[64];

    /// <summary>C: <c>load_sourcefile</c>: <c>void (char *, int)</c></summary>
    internal void LoadSourcefile(CStr filename_given, int same_directory_flag) => throw Seam.NotPorted("files.c", "load_sourcefile");

    /// <summary>C: <c>static close_sourcefile</c>: <c>void (int)</c></summary>
    internal void CloseSourcefile(int file_number) => throw Seam.NotPorted("files.c", "close_sourcefile");

    /// <summary>C: <c>close_all_source</c>: <c>void (void)</c></summary>
    internal void CloseAllSource() => throw Seam.NotPorted("files.c", "close_all_source");

    /// <summary>C: <c>register_orig_sourcefile</c>: <c>int (char *)</c></summary>
    internal int RegisterOrigSourcefile(CStr filename) => throw Seam.NotPorted("files.c", "register_orig_sourcefile");

    /// <summary>C: <c>file_load_chars</c>: <c>int (int, char *, int)</c></summary>
    internal int FileLoadChars(int file_number, CStr buffer, int length) => throw Seam.NotPorted("files.c", "file_load_chars");

    /// <summary>C: <c>static sf_put</c>: <c>void (int)</c></summary>
    internal void SfPut(int c) => throw Seam.NotPorted("files.c", "sf_put");

    /// <summary>C: <c>static output_compression</c>: <c>void (int, uint32 *, int *)</c></summary>
    internal void OutputCompression(int entnum, ref uint size, ref int count) => throw Seam.NotPorted("files.c", "output_compression");

    /// <summary>C: <c>static output_file_z</c>: <c>void (void)</c></summary>
    internal void OutputFileZ() => throw Seam.NotPorted("files.c", "output_file_z");

    /// <summary>C: <c>static output_file_g</c>: <c>void (void)</c></summary>
    internal void OutputFileG() => throw Seam.NotPorted("files.c", "output_file_g");

    /// <summary>C: <c>output_file</c>: <c>void (void)</c></summary>
    internal void OutputFile() => throw Seam.NotPorted("files.c", "output_file");

    /// <summary>C: <c>write_to_transcript_file</c>: <c>void (char *, int)</c></summary>
    internal void WriteToTranscriptFile(CStr text, int linetype) => throw Seam.NotPorted("files.c", "write_to_transcript_file");

    /// <summary>C: <c>open_transcript_file</c>: <c>void (char *)</c></summary>
    internal void OpenTranscriptFile(CStr what_of) => throw Seam.NotPorted("files.c", "open_transcript_file");

    /// <summary>C: <c>abort_transcript_file</c>: <c>void (void)</c></summary>
    internal void AbortTranscriptFile() => throw Seam.NotPorted("files.c", "abort_transcript_file");

    /// <summary>C: <c>close_transcript_file</c>: <c>void (void)</c></summary>
    internal void CloseTranscriptFile() => throw Seam.NotPorted("files.c", "close_transcript_file");

    /// <summary>C: <c>static open_debug_file</c>: <c>void (void)</c></summary>
    internal void OpenDebugFile() => throw Seam.NotPorted("files.c", "open_debug_file");

    /// <summary>C: <c>nullify_debug_file_position</c>: <c>void (maybe_file_position *)</c></summary>
    internal void NullifyDebugFilePosition(ref MaybeFilePosition position) => throw Seam.NotPorted("files.c", "nullify_debug_file_position");

    /// <summary>C: <c>static close_debug_file</c>: <c>void (void)</c></summary>
    internal void CloseDebugFile() => throw Seam.NotPorted("files.c", "close_debug_file");

    /// <summary>C: <c>begin_debug_file</c>: <c>void (void)</c></summary>
    internal void BeginDebugFile() => throw Seam.NotPorted("files.c", "begin_debug_file");

    /// <summary>C: <c>debug_file_printf</c>: <c>void (const char *, ...)</c></summary>
    internal void DebugFilePrintf(CStr format, params object[] args) => throw Seam.NotPorted("files.c", "debug_file_printf");

    /// <summary>C: <c>debug_file_print_with_entities</c>: <c>void (const char *)</c></summary>
    internal void DebugFilePrintWithEntities(CStr @string) => throw Seam.NotPorted("files.c", "debug_file_print_with_entities");

    /// <summary>C: <c>debug_file_print_base_64_triple</c>: <c>void (uchar, uchar, uchar)</c></summary>
    internal void DebugFilePrintBase64Triple(byte first, byte second, byte third) => throw Seam.NotPorted("files.c", "debug_file_print_base_64_triple");

    /// <summary>C: <c>debug_file_print_base_64_pair</c>: <c>void (uchar, uchar)</c></summary>
    internal void DebugFilePrintBase64Pair(byte first, byte second) => throw Seam.NotPorted("files.c", "debug_file_print_base_64_pair");

    /// <summary>C: <c>debug_file_print_base_64_single</c>: <c>void (uchar)</c></summary>
    internal void DebugFilePrintBase64Single(byte first) => throw Seam.NotPorted("files.c", "debug_file_print_base_64_single");

    /// <summary>C: <c>static write_debug_location_internals</c>: <c>void (debug_location)</c></summary>
    internal void WriteDebugLocationInternals(DebugLocation location) => throw Seam.NotPorted("files.c", "write_debug_location_internals");

    /// <summary>C: <c>static write_debug_location_origsource_internals</c>: <c>void (debug_location)</c></summary>
    internal void WriteDebugLocationOrigsourceInternals(DebugLocation location) => throw Seam.NotPorted("files.c", "write_debug_location_origsource_internals");

    /// <summary>C: <c>write_debug_location</c>: <c>void (debug_location)</c></summary>
    internal void WriteDebugLocation(DebugLocation location) => throw Seam.NotPorted("files.c", "write_debug_location");

    /// <summary>C: <c>write_debug_locations</c>: <c>void (debug_locations)</c></summary>
    internal void WriteDebugLocations(DebugLocations locations) => throw Seam.NotPorted("files.c", "write_debug_locations");

    /// <summary>C: <c>write_debug_optional_identifier</c>: <c>void (int32)</c></summary>
    internal void WriteDebugOptionalIdentifier(int symbol_index) => throw Seam.NotPorted("files.c", "write_debug_optional_identifier");

    /// <summary>C: <c>write_debug_symbol_backpatch</c>: <c>void (int32)</c></summary>
    internal void WriteDebugSymbolBackpatch(int symbol_index) => throw Seam.NotPorted("files.c", "write_debug_symbol_backpatch");

    /// <summary>C: <c>write_debug_symbol_optional_backpatch</c>: <c>void (int32)</c></summary>
    internal void WriteDebugSymbolOptionalBackpatch(int symbol_index) => throw Seam.NotPorted("files.c", "write_debug_symbol_optional_backpatch");

    /// <summary>C: <c>static write_debug_backpatch</c>: <c>void (debug_backpatch_accumulator *, int32)</c></summary>
    internal void WriteDebugBackpatch(ref DebugBackpatchAccumulator accumulator, int value) => throw Seam.NotPorted("files.c", "write_debug_backpatch");

    /// <summary>C: <c>write_debug_object_backpatch</c>: <c>void (int32)</c></summary>
    internal void WriteDebugObjectBackpatch(int object_number) => throw Seam.NotPorted("files.c", "write_debug_object_backpatch");

    /// <summary>C: <c>static backpatch_object_address</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchObjectAddress(int index) => throw Seam.NotPorted("files.c", "backpatch_object_address");

    /// <summary>C: <c>write_debug_packed_code_backpatch</c>: <c>void (int32)</c></summary>
    internal void WriteDebugPackedCodeBackpatch(int offset) => throw Seam.NotPorted("files.c", "write_debug_packed_code_backpatch");

    /// <summary>C: <c>static backpatch_packed_code_address</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchPackedCodeAddress(int offset) => throw Seam.NotPorted("files.c", "backpatch_packed_code_address");

    /// <summary>C: <c>write_debug_code_backpatch</c>: <c>void (int32)</c></summary>
    internal void WriteDebugCodeBackpatch(int offset) => throw Seam.NotPorted("files.c", "write_debug_code_backpatch");

    /// <summary>C: <c>static backpatch_code_address</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchCodeAddress(int offset) => throw Seam.NotPorted("files.c", "backpatch_code_address");

    /// <summary>C: <c>write_debug_global_backpatch</c>: <c>void (int32)</c></summary>
    internal void WriteDebugGlobalBackpatch(int offset) => throw Seam.NotPorted("files.c", "write_debug_global_backpatch");

    /// <summary>C: <c>static backpatch_global_address</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchGlobalAddress(int offset) => throw Seam.NotPorted("files.c", "backpatch_global_address");

    /// <summary>C: <c>write_debug_array_backpatch</c>: <c>void (int32)</c></summary>
    internal void WriteDebugArrayBackpatch(int offset) => throw Seam.NotPorted("files.c", "write_debug_array_backpatch");

    /// <summary>C: <c>static backpatch_array_address</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchArrayAddress(int offset) => throw Seam.NotPorted("files.c", "backpatch_array_address");

    /// <summary>C: <c>write_debug_grammar_backpatch</c>: <c>void (int32)</c></summary>
    internal void WriteDebugGrammarBackpatch(int offset) => throw Seam.NotPorted("files.c", "write_debug_grammar_backpatch");

    /// <summary>C: <c>static backpatch_grammar_address</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchGrammarAddress(int offset) => throw Seam.NotPorted("files.c", "backpatch_grammar_address");

    /// <summary>C: <c>begin_writing_debug_sections</c>: <c>void (void)</c></summary>
    internal void BeginWritingDebugSections() => throw Seam.NotPorted("files.c", "begin_writing_debug_sections");

    /// <summary>C: <c>write_debug_section</c>: <c>void (const char *, int32)</c></summary>
    internal void WriteDebugSection(CStr name, int beginning_address) => throw Seam.NotPorted("files.c", "write_debug_section");

    /// <summary>C: <c>end_writing_debug_sections</c>: <c>void (int32)</c></summary>
    internal void EndWritingDebugSections(int end_address) => throw Seam.NotPorted("files.c", "end_writing_debug_sections");

    /// <summary>C: <c>write_debug_undef</c>: <c>void (int32)</c></summary>
    internal void WriteDebugUndef(int symbol_index) => throw Seam.NotPorted("files.c", "write_debug_undef");

    /// <summary>C: <c>static apply_debug_information_backpatches</c>: <c>void (debug_backpatch_accumulator *)</c></summary>
    internal void ApplyDebugInformationBackpatches(ref DebugBackpatchAccumulator accumulator) => throw Seam.NotPorted("files.c", "apply_debug_information_backpatches");

    /// <summary>C: <c>static apply_debug_information_symbol_backpatches</c>: <c>void ()</c></summary>
    internal void ApplyDebugInformationSymbolBackpatches() => throw Seam.NotPorted("files.c", "apply_debug_information_symbol_backpatches");

    /// <summary>C: <c>static write_debug_system_constants</c>: <c>void ()</c></summary>
    internal void WriteDebugSystemConstants() => throw Seam.NotPorted("files.c", "write_debug_system_constants");

    /// <summary>C: <c>end_debug_file</c>: <c>void (void)</c></summary>
    internal void EndDebugFile() => throw Seam.NotPorted("files.c", "end_debug_file");

    /// <summary>C: <c>init_files_vars</c>: <c>void (void)</c></summary>
    internal void InitFilesVars() => throw Seam.NotPorted("files.c", "init_files_vars");

    /// <summary>C: <c>files_begin_prepass</c>: <c>void (void)</c></summary>
    internal void FilesBeginPrepass() => throw Seam.NotPorted("files.c", "files_begin_prepass");

    /// <summary>C: <c>files_begin_pass</c>: <c>void (void)</c></summary>
    internal void FilesBeginPass() => throw Seam.NotPorted("files.c", "files_begin_pass");

    /// <summary>C: <c>static initialise_accumulator</c>: <c>void (debug_backpatch_accumulator *, int32 (*)(int32))</c></summary>
    internal void InitialiseAccumulator(ref DebugBackpatchAccumulator accumulator, Func<int, int> backpatching_function) => throw Seam.NotPorted("files.c", "initialise_accumulator");

    /// <summary>C: <c>files_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void FilesAllocateArrays() => throw Seam.NotPorted("files.c", "files_allocate_arrays");

    /// <summary>C: <c>static tear_down_accumulator</c>: <c>void (debug_backpatch_accumulator *)</c></summary>
    internal void TearDownAccumulator(ref DebugBackpatchAccumulator accumulator) => throw Seam.NotPorted("files.c", "tear_down_accumulator");

    /// <summary>C: <c>files_free_arrays</c>: <c>void (void)</c></summary>
    internal void FilesFreeArrays() => throw Seam.NotPorted("files.c", "files_free_arrays");

}
