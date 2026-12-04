// Ported from Inform 6.45: tables.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>uchar * zmachine_paged_memory</c></summary>
    internal CStr ZmachinePagedMemory;

    /// <summary>C: <c>int32 code_offset</c></summary>
    internal int CodeOffset;

    /// <summary>C: <c>int32 actions_offset</c></summary>
    internal int ActionsOffset;

    /// <summary>C: <c>int32 preactions_offset</c></summary>
    internal int PreactionsOffset;

    /// <summary>C: <c>int32 dictionary_offset</c></summary>
    internal int DictionaryOffset;

    /// <summary>C: <c>int32 adjectives_offset</c></summary>
    internal int AdjectivesOffset;

    /// <summary>C: <c>int32 variables_offset</c></summary>
    internal int VariablesOffset;

    /// <summary>C: <c>int32 strings_offset</c></summary>
    internal int StringsOffset;

    /// <summary>C: <c>int32 class_numbers_offset</c></summary>
    internal int ClassNumbersOffset;

    /// <summary>C: <c>int32 individuals_offset</c></summary>
    internal int IndividualsOffset;

    /// <summary>C: <c>int32 identifier_names_offset</c></summary>
    internal int IdentifierNamesOffset;

    /// <summary>C: <c>int32 array_names_offset</c></summary>
    internal int ArrayNamesOffset;

    /// <summary>C: <c>int32 prop_defaults_offset</c></summary>
    internal int PropDefaultsOffset;

    /// <summary>C: <c>int32 prop_values_offset</c></summary>
    internal int PropValuesOffset;

    /// <summary>C: <c>int32 static_memory_offset</c></summary>
    internal int StaticMemoryOffset;

    /// <summary>C: <c>int32 attribute_names_offset</c></summary>
    internal int AttributeNamesOffset;

    /// <summary>C: <c>int32 action_names_offset</c></summary>
    internal int ActionNamesOffset;

    /// <summary>C: <c>int32 fake_action_names_offset</c></summary>
    internal int FakeActionNamesOffset;

    /// <summary>C: <c>int32 routine_names_offset</c></summary>
    internal int RoutineNamesOffset;

    /// <summary>C: <c>int32 constant_names_offset</c></summary>
    internal int ConstantNamesOffset;

    /// <summary>C: <c>int32 routines_array_offset</c></summary>
    internal int RoutinesArrayOffset;

    /// <summary>C: <c>int32 constants_array_offset</c></summary>
    internal int ConstantsArrayOffset;

    /// <summary>C: <c>int32 routine_flags_array_offset</c></summary>
    internal int RoutineFlagsArrayOffset;

    /// <summary>C: <c>int32 global_names_offset</c></summary>
    internal int GlobalNamesOffset;

    /// <summary>C: <c>int32 global_flags_array_offset</c></summary>
    internal int GlobalFlagsArrayOffset;

    /// <summary>C: <c>int32 array_flags_array_offset</c></summary>
    internal int ArrayFlagsArrayOffset;

    /// <summary>C: <c>int32 static_arrays_offset</c></summary>
    internal int StaticArraysOffset;

    /// <summary>C: <c>int32 arrays_offset</c></summary>
    internal int ArraysOffset;

    /// <summary>C: <c>int32 object_tree_offset</c></summary>
    internal int ObjectTreeOffset;

    /// <summary>C: <c>int32 grammar_table_offset</c></summary>
    internal int GrammarTableOffset;

    /// <summary>C: <c>int32 abbreviations_offset</c></summary>
    internal int AbbreviationsOffset;

    /// <summary>C: <c>int32 Out_Size</c></summary>
    internal int OutSize;

    /// <summary>C: <c>int32 Write_Code_At</c></summary>
    internal int WriteCodeAt;

    /// <summary>C: <c>int32 Write_Strings_At</c></summary>
    internal int WriteStringsAt;

    /// <summary>C: <c>int32 RAM_Size</c></summary>
    internal int RAMSize;

    /// <summary>C: <c>int32 Write_RAM_At</c></summary>
    internal int WriteRAMAt;

    /// <summary>C: <c>int zcode_compact_globals_adjustment</c></summary>
    internal int ZcodeCompactGlobalsAdjustment;

    /// <summary>C: <c>int release_number</c></summary>
    internal int ReleaseNumber;

    /// <summary>C: <c>int statusline_flag</c></summary>
    internal int StatuslineFlag;

    /// <summary>C: <c>int serial_code_given_in_program</c> (initialized)</summary>
    internal int SerialCodeGivenInProgram;

    /// <summary>C: <c>char[7] serial_code_buffer</c></summary>
    internal sbyte[] SerialCodeBuffer = new sbyte[7];

    /// <summary>C: <c>int[16] flags2_requirements</c></summary>
    internal int[] Flags2Requirements = new int[16];

    /// <summary>C: <c>static char[64] percentage_buffer</c></summary>
    internal sbyte[] PercentageBuffer = new sbyte[64];

    /// <summary>C: <c>write_serial_number</c>: <c>void (char *)</c></summary>
    internal void WriteSerialNumber(CStr buffer) => throw Seam.NotPorted("tables.c", "write_serial_number");

    /// <summary>C: <c>static show_percentage</c>: <c>char *(int32, int32)</c></summary>
    internal CStr ShowPercentage(int x, int total) => throw Seam.NotPorted("tables.c", "show_percentage");

    /// <summary>C: <c>static version_name</c>: <c>char *(int)</c></summary>
    internal CStr VersionName(int v) => throw Seam.NotPorted("tables.c", "version_name");

    /// <summary>C: <c>static rough_size_of_paged_memory_z</c>: <c>int32 (void)</c></summary>
    internal int RoughSizeOfPagedMemoryZ() => throw Seam.NotPorted("tables.c", "rough_size_of_paged_memory_z");

    /// <summary>C: <c>static rough_size_of_paged_memory_g</c>: <c>int32 (void)</c></summary>
    internal int RoughSizeOfPagedMemoryG() => throw Seam.NotPorted("tables.c", "rough_size_of_paged_memory_g");

    /// <summary>C: <c>static construct_storyfile_z</c>: <c>void (void)</c></summary>
    internal void ConstructStoryfileZ() => throw Seam.NotPorted("tables.c", "construct_storyfile_z");

    /// <summary>C: <c>static construct_storyfile_g</c>: <c>void (void)</c></summary>
    internal void ConstructStoryfileG() => throw Seam.NotPorted("tables.c", "construct_storyfile_g");

    /// <summary>C: <c>static display_frequencies</c>: <c>void ()</c></summary>
    internal void DisplayFrequencies() => throw Seam.NotPorted("tables.c", "display_frequencies");

    /// <summary>C: <c>static display_statistics_z</c>: <c>void ()</c></summary>
    internal void DisplayStatisticsZ() => throw Seam.NotPorted("tables.c", "display_statistics_z");

    /// <summary>C: <c>static display_statistics_g</c>: <c>void ()</c></summary>
    internal void DisplayStatisticsG() => throw Seam.NotPorted("tables.c", "display_statistics_g");

    /// <summary>C: <c>construct_storyfile</c>: <c>void (void)</c></summary>
    internal void ConstructStoryfile() => throw Seam.NotPorted("tables.c", "construct_storyfile");

    /// <summary>C: <c>init_tables_vars</c>: <c>void (void)</c></summary>
    internal void InitTablesVars() => throw Seam.NotPorted("tables.c", "init_tables_vars");

    /// <summary>C: <c>tables_begin_pass</c>: <c>void (void)</c></summary>
    internal void TablesBeginPass() => throw Seam.NotPorted("tables.c", "tables_begin_pass");

    /// <summary>C: <c>tables_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void TablesAllocateArrays() => throw Seam.NotPorted("tables.c", "tables_allocate_arrays");

    /// <summary>C: <c>tables_free_arrays</c>: <c>void (void)</c></summary>
    internal void TablesFreeArrays() => throw Seam.NotPorted("tables.c", "tables_free_arrays");

}
