// Ported from Inform 6.45: asm.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>static uchar * zcode_holding_area</c></summary>
    internal CStr ZcodeHoldingArea;

    /// <summary>C: <c>static memory_list zcode_holding_area_memlist</c></summary>
    internal MemoryList ZcodeHoldingAreaMemlist = new();

    /// <summary>C: <c>static uchar * zcode_markers</c></summary>
    internal CStr ZcodeMarkers;

    /// <summary>C: <c>static memory_list zcode_markers_memlist</c></summary>
    internal MemoryList ZcodeMarkersMemlist = new();

    /// <summary>C: <c>static int zcode_ha_size</c></summary>
    internal int ZcodeHaSize;

    /// <summary>C: <c>uchar * zcode_area</c></summary>
    internal CStr ZcodeArea;

    /// <summary>C: <c>memory_list zcode_area_memlist</c></summary>
    internal MemoryList ZcodeAreaMemlist = new();

    /// <summary>C: <c>int32 zmachine_pc</c></summary>
    internal int ZmachinePc;

    /// <summary>C: <c>int32 no_instructions</c></summary>
    internal int NoInstructions;

    /// <summary>C: <c>int execution_never_reaches_here</c></summary>
    internal int ExecutionNeverReachesHere;

    /// <summary>C: <c>static int next_label</c></summary>
    internal int NextLabel;

    /// <summary>C: <c>static int next_sequence_point</c></summary>
    internal int NextSequencePoint;

    /// <summary>C: <c>int no_sequence_points</c></summary>
    internal int NoSequencePoints;

    /// <summary>C: <c>static int label_moved_error_already_given</c></summary>
    internal int LabelMovedErrorAlreadyGiven;

    /// <summary>C: <c>int sequence_point_follows</c></summary>
    internal int SequencePointFollows;

    /// <summary>C: <c>int uses_unicode_features</c></summary>
    internal int UsesUnicodeFeatures;

    /// <summary>C: <c>int uses_memheap_features</c></summary>
    internal int UsesMemheapFeatures;

    /// <summary>C: <c>int uses_acceleration_features</c></summary>
    internal int UsesAccelerationFeatures;

    /// <summary>C: <c>int uses_float_features</c></summary>
    internal int UsesFloatFeatures;

    /// <summary>C: <c>int uses_extundo_features</c></summary>
    internal int UsesExtundoFeatures;

    /// <summary>C: <c>int uses_double_features</c></summary>
    internal int UsesDoubleFeatures;

    /// <summary>C: <c>debug_location statement_debug_location</c></summary>
    internal DebugLocation StatementDebugLocation;

    /// <summary>C: <c>variableinfo * variables</c></summary>
    internal Variableinfo[] Variables = null!;

    /// <summary>C: <c>memory_list variables_memlist</c></summary>
    internal MemoryList VariablesMemlist = new();

    /// <summary>C: <c>assembly_instruction AI</c></summary>
    internal AssemblyInstruction AI = new();

    /// <summary>C: <c>static char[128] opcode_syntax_string</c></summary>
    internal sbyte[] OpcodeSyntaxString = new sbyte[128];

    /// <summary>C: <c>static int routine_symbol</c></summary>
    internal int RoutineSymbol;

    /// <summary>C: <c>static memory_list current_routine_name</c></summary>
    internal MemoryList CurrentRoutineName = new();

    /// <summary>C: <c>static int32 routine_start_pc</c></summary>
    internal int RoutineStartPc;

    /// <summary>C: <c>int32 * named_routine_symbols</c></summary>
    internal int[] NamedRoutineSymbols = null!;

    /// <summary>C: <c>static memory_list named_routine_symbols_memlist</c></summary>
    internal MemoryList NamedRoutineSymbolsMemlist = new();

    /// <summary>C: <c>static labelinfo * labels</c></summary>
    internal Labelinfo[] Labels = null!;

    /// <summary>C: <c>static memory_list labels_memlist</c></summary>
    internal MemoryList LabelsMemlist = new();

    /// <summary>C: <c>static int first_label</c></summary>
    internal int FirstLabel;

    /// <summary>C: <c>static int last_label</c></summary>
    internal int LastLabel;

    /// <summary>C: <c>static int * labeluse</c></summary>
    internal int[] Labeluse = null!;

    /// <summary>C: <c>static memory_list labeluse_memlist</c></summary>
    internal MemoryList LabeluseMemlist = new();

    /// <summary>C: <c>static int labeluse_size</c></summary>
    internal int LabeluseSize;

    /// <summary>C: <c>static sequencepointinfo * sequence_points</c></summary>
    internal Sequencepointinfo[] SequencePoints = null!;

    /// <summary>C: <c>static memory_list sequence_points_memlist</c></summary>
    internal MemoryList SequencePointsMemlist = new();

    /// <summary>C: <c>static opcodez[120] opcodes_table_z</c> (initialized)</summary>
    internal Opcodez[] OpcodesTableZ = new Opcodez[120];

    /// <summary>C: <c>static opcodez[7] extension_table_z</c> (initialized)</summary>
    internal Opcodez[] ExtensionTableZ = new Opcodez[7];

    /// <summary>C: <c>static opcodez invalid_opcode_z</c> (initialized)</summary>
    internal Opcodez InvalidOpcodeZ;

    /// <summary>C: <c>static opcodez custom_opcode_z</c></summary>
    internal Opcodez CustomOpcodeZ;

    /// <summary>C: <c>static opcodeg[150] opcodes_table_g</c> (initialized)</summary>
    internal Opcodeg[] OpcodesTableG = new Opcodeg[150];

    /// <summary>C: <c>static opcodeg[4] opmacros_table_g</c> (initialized)</summary>
    internal Opcodeg[] OpmacrosTableG = new Opcodeg[4];

    /// <summary>C: <c>static opcodeg custom_opcode_g</c></summary>
    internal Opcodeg CustomOpcodeG;

    /// <summary>C: <c>alloc_label</c>: <c>int (void)</c></summary>
    internal int AllocLabel() => throw Seam.NotPorted("asm.c", "alloc_label");

    /// <summary>C: <c>static set_label_offset</c>: <c>void (int, int32)</c></summary>
    internal void SetLabelOffset(int label, int offset) => throw Seam.NotPorted("asm.c", "set_label_offset");

    /// <summary>C: <c>static mark_label_used</c>: <c>void (int)</c></summary>
    internal void MarkLabelUsed(int label) => throw Seam.NotPorted("asm.c", "mark_label_used");

    /// <summary>C: <c>static mark_label_unused</c>: <c>void (int)</c></summary>
    internal void MarkLabelUnused(int label) => throw Seam.NotPorted("asm.c", "mark_label_unused");

    /// <summary>C: <c>set_constant_otv</c>: <c>void (assembly_operand *, int32)</c></summary>
    internal void SetConstantOtv(ref AssemblyOperand AO, int val) => throw Seam.NotPorted("asm.c", "set_constant_otv");

    /// <summary>C: <c>set_constant_ot</c>: <c>void (assembly_operand *)</c></summary>
    internal void SetConstantOt(ref AssemblyOperand AO) => throw Seam.NotPorted("asm.c", "set_constant_ot");

    /// <summary>C: <c>is_constant_ot</c>: <c>int (int)</c></summary>
    internal int IsConstantOt(int otval) => throw Seam.NotPorted("asm.c", "is_constant_ot");

    /// <summary>C: <c>is_variable_ot</c>: <c>int (int)</c></summary>
    internal int IsVariableOt(int otval) => throw Seam.NotPorted("asm.c", "is_variable_ot");

    /// <summary>C: <c>operands_identical</c>: <c>int (const assembly_operand *, const assembly_operand *)</c></summary>
    internal int OperandsIdentical(in AssemblyOperand AO1, in AssemblyOperand AO2) => throw Seam.NotPorted("asm.c", "operands_identical");

    /// <summary>C: <c>variable_name</c>: <c>char *(int32)</c></summary>
    internal CStr VariableName(int i) => throw Seam.NotPorted("asm.c", "variable_name");

    /// <summary>C: <c>static print_operand_annotation</c>: <c>void (const assembly_operand *)</c></summary>
    internal void PrintOperandAnnotation(in AssemblyOperand o) => throw Seam.NotPorted("asm.c", "print_operand_annotation");

    /// <summary>C: <c>static print_operand_z</c>: <c>void (const assembly_operand *, int)</c></summary>
    internal void PrintOperandZ(in AssemblyOperand o, int annotate) => throw Seam.NotPorted("asm.c", "print_operand_z");

    /// <summary>C: <c>static print_operand_g</c>: <c>void (const assembly_operand *, int)</c></summary>
    internal void PrintOperandG(in AssemblyOperand o, int annotate) => throw Seam.NotPorted("asm.c", "print_operand_g");

    /// <summary>C: <c>print_operand</c>: <c>void (const assembly_operand *, int)</c></summary>
    internal void PrintOperand(in AssemblyOperand o, int annotate) => throw Seam.NotPorted("asm.c", "print_operand");

    /// <summary>C: <c>static byteout</c>: <c>void (int32, int)</c></summary>
    internal void Byteout(int i, int mv) => throw Seam.NotPorted("asm.c", "byteout");

    /// <summary>C: <c>static internal_number_to_opcode_z</c>: <c>opcodez (int32)</c></summary>
    internal Opcodez InternalNumberToOpcodeZ(int i) => throw Seam.NotPorted("asm.c", "internal_number_to_opcode_z");

    /// <summary>C: <c>static opcode_name_z</c>: <c>char *(int32)</c></summary>
    internal CStr OpcodeNameZ(int i) => throw Seam.NotPorted("asm.c", "opcode_name_z");

    /// <summary>C: <c>static make_opcode_syntax_z</c>: <c>void (opcodez)</c></summary>
    internal void MakeOpcodeSyntaxZ(Opcodez opco) => throw Seam.NotPorted("asm.c", "make_opcode_syntax_z");

    /// <summary>C: <c>static internal_number_to_opcode_g</c>: <c>opcodeg (int32)</c></summary>
    internal Opcodeg InternalNumberToOpcodeG(int i) => throw Seam.NotPorted("asm.c", "internal_number_to_opcode_g");

    /// <summary>C: <c>static internal_number_to_opmacro_g</c>: <c>opcodeg (int32)</c></summary>
    internal Opcodeg InternalNumberToOpmacroG(int i) => throw Seam.NotPorted("asm.c", "internal_number_to_opmacro_g");

    /// <summary>C: <c>static make_opcode_syntax_g</c>: <c>void (opcodeg)</c></summary>
    internal void MakeOpcodeSyntaxG(Opcodeg opco) => throw Seam.NotPorted("asm.c", "make_opcode_syntax_g");

    /// <summary>C: <c>static write_operand</c>: <c>void (assembly_operand)</c></summary>
    internal void WriteOperand(AssemblyOperand op) => throw Seam.NotPorted("asm.c", "write_operand");

    /// <summary>C: <c>assemblez_instruction</c>: <c>void (const assembly_instruction *)</c></summary>
    internal void AssemblezInstruction(in AssemblyInstruction AI) => throw Seam.NotPorted("asm.c", "assemblez_instruction");

    /// <summary>C: <c>static assembleg_macro</c>: <c>void (const assembly_instruction *)</c></summary>
    internal void AssemblegMacro(in AssemblyInstruction AI) => throw Seam.NotPorted("asm.c", "assembleg_macro");

    /// <summary>C: <c>assembleg_instruction</c>: <c>void (const assembly_instruction *)</c></summary>
    internal void AssemblegInstruction(in AssemblyInstruction AI) => throw Seam.NotPorted("asm.c", "assembleg_instruction");

    /// <summary>C: <c>assemble_label_no</c>: <c>void (int)</c></summary>
    internal void AssembleLabelNo(int n) => throw Seam.NotPorted("asm.c", "assemble_label_no");

    /// <summary>C: <c>assemble_forward_label_no</c>: <c>int (int)</c></summary>
    internal int AssembleForwardLabelNo(int n) => throw Seam.NotPorted("asm.c", "assemble_forward_label_no");

    /// <summary>C: <c>define_symbol_label</c>: <c>void (int)</c></summary>
    internal void DefineSymbolLabel(int symbol) => throw Seam.NotPorted("asm.c", "define_symbol_label");

    /// <summary>C: <c>assemble_routine_header</c>: <c>int32 (int, char *, int, int)</c></summary>
    internal int AssembleRoutineHeader(int routine_asterisked, CStr name, int embedded_flag, int the_symbol) => throw Seam.NotPorted("asm.c", "assemble_routine_header");

    /// <summary>C: <c>assemble_routine_end</c>: <c>void (int, debug_locations)</c></summary>
    internal void AssembleRoutineEnd(int embedded_flag, DebugLocations locations) => throw Seam.NotPorted("asm.c", "assemble_routine_end");

    /// <summary>C: <c>static transfer_routine_z</c>: <c>void (void)</c></summary>
    internal void TransferRoutineZ() => throw Seam.NotPorted("asm.c", "transfer_routine_z");

    /// <summary>C: <c>static transfer_routine_g</c>: <c>void (void)</c></summary>
    internal void TransferRoutineG() => throw Seam.NotPorted("asm.c", "transfer_routine_g");

    /// <summary>C: <c>assemble_jump</c>: <c>void (int)</c></summary>
    internal void AssembleJump(int n) => throw Seam.NotPorted("asm.c", "assemble_jump");

    /// <summary>C: <c>assemblez_0</c>: <c>void (int)</c></summary>
    internal void Assemblez0(int internal_number) => throw Seam.NotPorted("asm.c", "assemblez_0");

    /// <summary>C: <c>assemblez_0_to</c>: <c>void (int, assembly_operand)</c></summary>
    internal void Assemblez0To(int internal_number, AssemblyOperand o) => throw Seam.NotPorted("asm.c", "assemblez_0_to");

    /// <summary>C: <c>assemblez_0_branch</c>: <c>void (int, int, int)</c></summary>
    internal void Assemblez0Branch(int internal_number, int label, int flag) => throw Seam.NotPorted("asm.c", "assemblez_0_branch");

    /// <summary>C: <c>assemblez_1</c>: <c>void (int, assembly_operand)</c></summary>
    internal void Assemblez1(int internal_number, AssemblyOperand o1) => throw Seam.NotPorted("asm.c", "assemblez_1");

    /// <summary>C: <c>assemblez_1_to</c>: <c>void (int, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez1To(int internal_number, AssemblyOperand o1, AssemblyOperand st) => throw Seam.NotPorted("asm.c", "assemblez_1_to");

    /// <summary>C: <c>assemblez_1_branch</c>: <c>void (int, assembly_operand, int, int)</c></summary>
    internal void Assemblez1Branch(int internal_number, AssemblyOperand o1, int label, int flag) => throw Seam.NotPorted("asm.c", "assemblez_1_branch");

    /// <summary>C: <c>assemblez_2</c>: <c>void (int, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez2(int internal_number, AssemblyOperand o1, AssemblyOperand o2) => throw Seam.NotPorted("asm.c", "assemblez_2");

    /// <summary>C: <c>assemblez_3</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez3(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3) => throw Seam.NotPorted("asm.c", "assemblez_3");

    /// <summary>C: <c>assemblez_3_to</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez3To(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand st) => throw Seam.NotPorted("asm.c", "assemblez_3_to");

    /// <summary>C: <c>assemblez_3_branch</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, int, int)</c></summary>
    internal void Assemblez3Branch(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, int label, int flag) => throw Seam.NotPorted("asm.c", "assemblez_3_branch");

    /// <summary>C: <c>assemblez_4</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez4(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4) => throw Seam.NotPorted("asm.c", "assemblez_4");

    /// <summary>C: <c>assemblez_5</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez5(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand o5) => throw Seam.NotPorted("asm.c", "assemblez_5");

    /// <summary>C: <c>assemblez_6</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez6(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand o5, AssemblyOperand o6) => throw Seam.NotPorted("asm.c", "assemblez_6");

    /// <summary>C: <c>assemblez_4_branch</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand, int, int)</c></summary>
    internal void Assemblez4Branch(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, int label, int flag) => throw Seam.NotPorted("asm.c", "assemblez_4_branch");

    /// <summary>C: <c>assemblez_4_to</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez4To(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand st) => throw Seam.NotPorted("asm.c", "assemblez_4_to");

    /// <summary>C: <c>assemblez_5_to</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez5To(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand o5, AssemblyOperand st) => throw Seam.NotPorted("asm.c", "assemblez_5_to");

    /// <summary>C: <c>assemblez_2_to</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assemblez2To(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand st) => throw Seam.NotPorted("asm.c", "assemblez_2_to");

    /// <summary>C: <c>assemblez_2_branch</c>: <c>void (int, assembly_operand, assembly_operand, int, int)</c></summary>
    internal void Assemblez2Branch(int internal_number, AssemblyOperand o1, AssemblyOperand o2, int label, int flag) => throw Seam.NotPorted("asm.c", "assemblez_2_branch");

    /// <summary>C: <c>assemblez_objcode</c>: <c>void (int, assembly_operand, assembly_operand, int, int)</c></summary>
    internal void AssemblezObjcode(int internal_number, AssemblyOperand o1, AssemblyOperand st, int label, int flag) => throw Seam.NotPorted("asm.c", "assemblez_objcode");

    /// <summary>C: <c>assemblez_inc</c>: <c>void (assembly_operand)</c></summary>
    internal void AssemblezInc(AssemblyOperand o1) => throw Seam.NotPorted("asm.c", "assemblez_inc");

    /// <summary>C: <c>assemblez_dec</c>: <c>void (assembly_operand)</c></summary>
    internal void AssemblezDec(AssemblyOperand o1) => throw Seam.NotPorted("asm.c", "assemblez_dec");

    /// <summary>C: <c>assemblez_store</c>: <c>void (assembly_operand, assembly_operand)</c></summary>
    internal void AssemblezStore(AssemblyOperand o1, AssemblyOperand o2) => throw Seam.NotPorted("asm.c", "assemblez_store");

    /// <summary>C: <c>assemblez_jump</c>: <c>void (int)</c></summary>
    internal void AssemblezJump(int n) => throw Seam.NotPorted("asm.c", "assemblez_jump");

    /// <summary>C: <c>assembleg_0</c>: <c>void (int)</c></summary>
    internal void Assembleg0(int internal_number) => throw Seam.NotPorted("asm.c", "assembleg_0");

    /// <summary>C: <c>assembleg_1</c>: <c>void (int, assembly_operand)</c></summary>
    internal void Assembleg1(int internal_number, AssemblyOperand o1) => throw Seam.NotPorted("asm.c", "assembleg_1");

    /// <summary>C: <c>assembleg_2</c>: <c>void (int, assembly_operand, assembly_operand)</c></summary>
    internal void Assembleg2(int internal_number, AssemblyOperand o1, AssemblyOperand o2) => throw Seam.NotPorted("asm.c", "assembleg_2");

    /// <summary>C: <c>assembleg_3</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assembleg3(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3) => throw Seam.NotPorted("asm.c", "assembleg_3");

    /// <summary>C: <c>assembleg_4</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assembleg4(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4) => throw Seam.NotPorted("asm.c", "assembleg_4");

    /// <summary>C: <c>assembleg_5</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void Assembleg5(int internal_number, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand o4, AssemblyOperand o5) => throw Seam.NotPorted("asm.c", "assembleg_5");

    /// <summary>C: <c>assembleg_0_branch</c>: <c>void (int, int)</c></summary>
    internal void Assembleg0Branch(int internal_number, int label) => throw Seam.NotPorted("asm.c", "assembleg_0_branch");

    /// <summary>C: <c>assembleg_1_branch</c>: <c>void (int, assembly_operand, int)</c></summary>
    internal void Assembleg1Branch(int internal_number, AssemblyOperand o1, int label) => throw Seam.NotPorted("asm.c", "assembleg_1_branch");

    /// <summary>C: <c>assembleg_2_branch</c>: <c>void (int, assembly_operand, assembly_operand, int)</c></summary>
    internal void Assembleg2Branch(int internal_number, AssemblyOperand o1, AssemblyOperand o2, int label) => throw Seam.NotPorted("asm.c", "assembleg_2_branch");

    /// <summary>C: <c>assembleg_call_1</c>: <c>void (assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void AssemblegCall1(AssemblyOperand oaddr, AssemblyOperand o1, AssemblyOperand odest) => throw Seam.NotPorted("asm.c", "assembleg_call_1");

    /// <summary>C: <c>assembleg_call_2</c>: <c>void (assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void AssemblegCall2(AssemblyOperand oaddr, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand odest) => throw Seam.NotPorted("asm.c", "assembleg_call_2");

    /// <summary>C: <c>assembleg_call_3</c>: <c>void (assembly_operand, assembly_operand, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void AssemblegCall3(AssemblyOperand oaddr, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand o3, AssemblyOperand odest) => throw Seam.NotPorted("asm.c", "assembleg_call_3");

    /// <summary>C: <c>assembleg_inc</c>: <c>void (assembly_operand)</c></summary>
    internal void AssemblegInc(AssemblyOperand o1) => throw Seam.NotPorted("asm.c", "assembleg_inc");

    /// <summary>C: <c>assembleg_dec</c>: <c>void (assembly_operand)</c></summary>
    internal void AssemblegDec(AssemblyOperand o1) => throw Seam.NotPorted("asm.c", "assembleg_dec");

    /// <summary>C: <c>assembleg_store</c>: <c>void (assembly_operand, assembly_operand)</c></summary>
    internal void AssemblegStore(AssemblyOperand o1, AssemblyOperand o2) => throw Seam.NotPorted("asm.c", "assembleg_store");

    /// <summary>C: <c>assembleg_jump</c>: <c>void (int)</c></summary>
    internal void AssemblegJump(int n) => throw Seam.NotPorted("asm.c", "assembleg_jump");

    /// <summary>C: <c>static parse_operand_z</c>: <c>assembly_operand (void)</c></summary>
    internal AssemblyOperand ParseOperandZ() => throw Seam.NotPorted("asm.c", "parse_operand_z");

    /// <summary>C: <c>static parse_assembly_z</c>: <c>void (void)</c></summary>
    internal void ParseAssemblyZ() => throw Seam.NotPorted("asm.c", "parse_assembly_z");

    /// <summary>C: <c>static parse_operand_g</c>: <c>assembly_operand (void)</c></summary>
    internal AssemblyOperand ParseOperandG() => throw Seam.NotPorted("asm.c", "parse_operand_g");

    /// <summary>C: <c>static parse_assembly_g</c>: <c>void (void)</c></summary>
    internal void ParseAssemblyG() => throw Seam.NotPorted("asm.c", "parse_assembly_g");

    /// <summary>C: <c>parse_assembly</c>: <c>void (void)</c></summary>
    internal void ParseAssembly() => throw Seam.NotPorted("asm.c", "parse_assembly");

    /// <summary>C: <c>init_asm_vars</c>: <c>void (void)</c></summary>
    internal void InitAsmVars() => throw Seam.NotPorted("asm.c", "init_asm_vars");

    /// <summary>C: <c>asm_begin_pass</c>: <c>void (void)</c></summary>
    internal void AsmBeginPass() => throw Seam.NotPorted("asm.c", "asm_begin_pass");

    /// <summary>C: <c>asm_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void AsmAllocateArrays() => throw Seam.NotPorted("asm.c", "asm_allocate_arrays");

    /// <summary>C: <c>asm_free_arrays</c>: <c>void (void)</c></summary>
    internal void AsmFreeArrays() => throw Seam.NotPorted("asm.c", "asm_free_arrays");

}
