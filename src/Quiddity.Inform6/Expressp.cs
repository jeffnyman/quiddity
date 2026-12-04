// Ported from Inform 6.45: expressp.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>static char[103] separators_to_operators</c></summary>
    internal sbyte[] SeparatorsToOperators = new sbyte[103];

    /// <summary>C: <c>static char[7] conditionals_to_operators</c></summary>
    internal sbyte[] ConditionalsToOperators = new sbyte[7];

    /// <summary>C: <c>static char[301] token_type_allowable</c></summary>
    internal sbyte[] TokenTypeAllowable = new sbyte[301];

    /// <summary>C: <c>static token_data current_token</c></summary>
    internal TokenData CurrentToken;

    /// <summary>C: <c>static token_data previous_token</c></summary>
    internal TokenData PreviousToken;

    /// <summary>C: <c>static token_data heldback_token</c></summary>
    internal TokenData HeldbackToken;

    /// <summary>C: <c>static int comma_allowed</c></summary>
    internal int CommaAllowed;

    /// <summary>C: <c>static int arrow_allowed</c></summary>
    internal int ArrowAllowed;

    /// <summary>C: <c>static int superclass_allowed</c></summary>
    internal int SuperclassAllowed;

    /// <summary>C: <c>static int bare_prop_allowed</c></summary>
    internal int BarePropAllowed;

    /// <summary>C: <c>static int array_init_ambiguity</c></summary>
    internal int ArrayInitAmbiguity;

    /// <summary>C: <c>static int action_ambiguity</c></summary>
    internal int ActionAmbiguity;

    /// <summary>C: <c>static int etoken_count</c></summary>
    internal int EtokenCount;

    /// <summary>C: <c>static int inserting_token</c></summary>
    internal int InsertingToken;

    /// <summary>C: <c>static int bracket_level</c></summary>
    internal int BracketLevel;

    /// <summary>C: <c>int[12] system_function_usage</c></summary>
    internal int[] SystemFunctionUsage = new int[12];

    /// <summary>C: <c>const int[49] prec_table</c> (initialized)</summary>
    internal int[] PrecTable = new int[49];

    /// <summary>C: <c>int[45] z_system_constant_list</c> (initialized)</summary>
    internal int[] ZSystemConstantList = new int[45];

    /// <summary>C: <c>int[13] glulx_system_constant_list</c> (initialized)</summary>
    internal int[] GlulxSystemConstantList = new int[13];

    /// <summary>C: <c>expression_tree_node * ET</c></summary>
    internal ExpressionTreeNode[] ET = null!;

    /// <summary>C: <c>static memory_list ET_memlist</c></summary>
    internal MemoryList ETMemlist = new();

    /// <summary>C: <c>static int ET_used</c></summary>
    internal int ETUsed;

    /// <summary>C: <c>static emitterstackinfo * emitter_stack</c></summary>
    internal Emitterstackinfo[] EmitterStack = null!;

    /// <summary>C: <c>static memory_list emitter_stack_memlist</c></summary>
    internal MemoryList EmitterStackMemlist = new();

    /// <summary>C: <c>static int emitter_sp</c></summary>
    internal int EmitterSp;

    /// <summary>C: <c>static int sr_sp</c></summary>
    internal int SrSp;

    /// <summary>C: <c>static token_data * sr_stack</c></summary>
    internal TokenData[] SrStack = null!;

    /// <summary>C: <c>static memory_list sr_stack_memlist</c></summary>
    internal MemoryList SrStackMemlist = new();

    /// <summary>C: <c>static make_lexical_interface_tables</c>: <c>void (void)</c></summary>
    internal void MakeLexicalInterfaceTables() => throw Seam.NotPorted("expressp.c", "make_lexical_interface_tables");

    /// <summary>C: <c>static get_next_etoken</c>: <c>int (void)</c></summary>
    internal int GetNextEtoken() => throw Seam.NotPorted("expressp.c", "get_next_etoken");

    /// <summary>C: <c>static find_prec</c>: <c>int (const token_data *, const token_data *)</c></summary>
    internal int FindPrec(in TokenData a, in TokenData b) => throw Seam.NotPorted("expressp.c", "find_prec");

    /// <summary>C: <c>static check_system_constant_available</c>: <c>void (int)</c></summary>
    internal void CheckSystemConstantAvailable(int t) => throw Seam.NotPorted("expressp.c", "check_system_constant_available");

    /// <summary>C: <c>static value_of_system_constant_z</c>: <c>int32 (int)</c></summary>
    internal int ValueOfSystemConstantZ(int t) => throw Seam.NotPorted("expressp.c", "value_of_system_constant_z");

    /// <summary>C: <c>static value_of_system_constant_g</c>: <c>int32 (int)</c></summary>
    internal int ValueOfSystemConstantG(int t) => throw Seam.NotPorted("expressp.c", "value_of_system_constant_g");

    /// <summary>C: <c>value_of_system_constant</c>: <c>int32 (int)</c></summary>
    internal int ValueOfSystemConstant(int t) => throw Seam.NotPorted("expressp.c", "value_of_system_constant");

    /// <summary>C: <c>name_of_system_constant</c>: <c>char *(int)</c></summary>
    internal CStr NameOfSystemConstant(int t) => throw Seam.NotPorted("expressp.c", "name_of_system_constant");

    /// <summary>C: <c>static evaluate_term</c>: <c>int (const token_data *, assembly_operand *)</c></summary>
    internal int EvaluateTerm(in TokenData t, ref AssemblyOperand o) => throw Seam.NotPorted("expressp.c", "evaluate_term");

    /// <summary>C: <c>clear_expression_space</c>: <c>void (void)</c></summary>
    internal void ClearExpressionSpace() => throw Seam.NotPorted("expressp.c", "clear_expression_space");

    /// <summary>C: <c>static is_property_t</c>: <c>int (int)</c></summary>
    internal int IsPropertyT(int symbol_type) => throw Seam.NotPorted("expressp.c", "is_property_t");

    /// <summary>C: <c>static mark_top_of_emitter_stack</c>: <c>void (int, const token_data *)</c></summary>
    internal void MarkTopOfEmitterStack(int marker, in TokenData t) => throw Seam.NotPorted("expressp.c", "mark_top_of_emitter_stack");

    /// <summary>C: <c>static add_bracket_layer_to_emitter_stack</c>: <c>void (int)</c></summary>
    internal void AddBracketLayerToEmitterStack(int depth) => throw Seam.NotPorted("expressp.c", "add_bracket_layer_to_emitter_stack");

    /// <summary>C: <c>static remove_bracket_layer_from_emitter_stack</c>: <c>void ()</c></summary>
    internal void RemoveBracketLayerFromEmitterStack() => throw Seam.NotPorted("expressp.c", "remove_bracket_layer_from_emitter_stack");

    /// <summary>C: <c>static emit_token</c>: <c>void (const token_data *)</c></summary>
    internal void EmitToken(in TokenData t) => throw Seam.NotPorted("expressp.c", "emit_token");

    /// <summary>C: <c>static show_node</c>: <c>void (int, int, int)</c></summary>
    internal void ShowNode(int n, int depth, int annotate) => throw Seam.NotPorted("expressp.c", "show_node");

    /// <summary>C: <c>show_tree</c>: <c>void (const assembly_operand *, int)</c></summary>
    internal void ShowTree(in AssemblyOperand AO, int annotate) => throw Seam.NotPorted("expressp.c", "show_tree");

    /// <summary>C: <c>static check_property_operator</c>: <c>void (int)</c></summary>
    internal void CheckPropertyOperator(int from_node) => throw Seam.NotPorted("expressp.c", "check_property_operator");

    /// <summary>C: <c>static check_lvalues</c>: <c>void (int)</c></summary>
    internal void CheckLvalues(int from_node) => throw Seam.NotPorted("expressp.c", "check_lvalues");

    /// <summary>C: <c>static negate_condition</c>: <c>void (int)</c></summary>
    internal void NegateCondition(int n) => throw Seam.NotPorted("expressp.c", "negate_condition");

    /// <summary>C: <c>static delete_negations</c>: <c>void (int, int)</c></summary>
    internal void DeleteNegations(int n, int context) => throw Seam.NotPorted("expressp.c", "delete_negations");

    /// <summary>C: <c>static insert_exp_to_cond</c>: <c>void (int, int)</c></summary>
    internal void InsertExpToCond(int n, int context) => throw Seam.NotPorted("expressp.c", "insert_exp_to_cond");

    /// <summary>C: <c>static etoken_num_children</c>: <c>unsigned int (int)</c></summary>
    internal uint EtokenNumChildren(int n) => throw Seam.NotPorted("expressp.c", "etoken_num_children");

    /// <summary>C: <c>static func_args_on_stack</c>: <c>void (int, int)</c></summary>
    internal void FuncArgsOnStack(int n, int context) => throw Seam.NotPorted("expressp.c", "func_args_on_stack");

    /// <summary>C: <c>static check_conditions</c>: <c>assembly_operand (assembly_operand, int)</c></summary>
    internal AssemblyOperand CheckConditions(AssemblyOperand AO, int context) => throw Seam.NotPorted("expressp.c", "check_conditions");

    /// <summary>C: <c>parse_expression</c>: <c>assembly_operand (int)</c></summary>
    internal AssemblyOperand ParseExpression(int context) => throw Seam.NotPorted("expressp.c", "parse_expression");

    /// <summary>C: <c>test_for_incdec</c>: <c>int (assembly_operand)</c></summary>
    internal int TestForIncdec(AssemblyOperand AO) => throw Seam.NotPorted("expressp.c", "test_for_incdec");

    /// <summary>C: <c>test_constant_op_list</c>: <c>int (const assembly_operand *, assembly_operand *, int)</c></summary>
    internal int TestConstantOpList(in AssemblyOperand AO, ref AssemblyOperand ops_found, int max_ops_found) => throw Seam.NotPorted("expressp.c", "test_constant_op_list");

    /// <summary>C: <c>init_expressp_vars</c>: <c>void (void)</c></summary>
    internal void InitExpresspVars() => throw Seam.NotPorted("expressp.c", "init_expressp_vars");

    /// <summary>C: <c>expressp_begin_pass</c>: <c>void (void)</c></summary>
    internal void ExpresspBeginPass() => throw Seam.NotPorted("expressp.c", "expressp_begin_pass");

    /// <summary>C: <c>expressp_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void ExpresspAllocateArrays() => throw Seam.NotPorted("expressp.c", "expressp_allocate_arrays");

    /// <summary>C: <c>expressp_free_arrays</c>: <c>void (void)</c></summary>
    internal void ExpresspFreeArrays() => throw Seam.NotPorted("expressp.c", "expressp_free_arrays");

}
