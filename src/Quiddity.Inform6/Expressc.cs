// Ported from Inform 6.45: expressc.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int vivc_flag</c></summary>
    internal int VivcFlag;

    /// <summary>C: <c>assembly_operand stack_pointer</c></summary>
    internal AssemblyOperand StackPointer;

    /// <summary>C: <c>assembly_operand temp_var1</c></summary>
    internal AssemblyOperand TempVar1;

    /// <summary>C: <c>assembly_operand temp_var2</c></summary>
    internal AssemblyOperand TempVar2;

    /// <summary>C: <c>assembly_operand temp_var3</c></summary>
    internal AssemblyOperand TempVar3;

    /// <summary>C: <c>assembly_operand temp_var4</c></summary>
    internal AssemblyOperand TempVar4;

    /// <summary>C: <c>assembly_operand zero_operand</c></summary>
    internal AssemblyOperand ZeroOperand;

    /// <summary>C: <c>assembly_operand one_operand</c></summary>
    internal AssemblyOperand OneOperand;

    /// <summary>C: <c>assembly_operand two_operand</c></summary>
    internal AssemblyOperand TwoOperand;

    /// <summary>C: <c>assembly_operand three_operand</c></summary>
    internal AssemblyOperand ThreeOperand;

    /// <summary>C: <c>assembly_operand four_operand</c></summary>
    internal AssemblyOperand FourOperand;

    /// <summary>C: <c>assembly_operand valueless_operand</c></summary>
    internal AssemblyOperand ValuelessOperand;

    /// <summary>C: <c>condclass[8] condclasses</c> (initialized)</summary>
    internal Condclass[] Condclasses = new Condclass[8];

    /// <summary>C: <c>operator[68] operators</c> (initialized)</summary>
    internal Operator[] Operators = new Operator[68];

    /// <summary>C: <c>static make_operands</c>: <c>void (void)</c></summary>
    internal void MakeOperands() => throw Seam.NotPorted("expressc.c", "make_operands");

    /// <summary>C: <c>static annotate_for_conditions</c>: <c>void (int, int, int)</c></summary>
    internal void AnnotateForConditions(int n, int a, int b) => throw Seam.NotPorted("expressc.c", "annotate_for_conditions");

    /// <summary>C: <c>static value_in_void_context_z</c>: <c>void (assembly_operand)</c></summary>
    internal void ValueInVoidContextZ(AssemblyOperand AO) => throw Seam.NotPorted("expressc.c", "value_in_void_context_z");

    /// <summary>C: <c>static write_result_z</c>: <c>void (assembly_operand, assembly_operand)</c></summary>
    internal void WriteResultZ(AssemblyOperand to, AssemblyOperand from) => throw Seam.NotPorted("expressc.c", "write_result_z");

    /// <summary>C: <c>static pop_zm_stack</c>: <c>void (void)</c></summary>
    internal void PopZmStack() => throw Seam.NotPorted("expressc.c", "pop_zm_stack");

    /// <summary>C: <c>static access_memory_z</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void AccessMemoryZ(int oc, AssemblyOperand AO1, AssemblyOperand AO2, AssemblyOperand AO3) => throw Seam.NotPorted("expressc.c", "access_memory_z");

    /// <summary>C: <c>static check_nonzero_at_runtime_z</c>: <c>assembly_operand (assembly_operand, int, int)</c></summary>
    internal AssemblyOperand CheckNonzeroAtRuntimeZ(AssemblyOperand AO1, int error_label, int rte_number) => throw Seam.NotPorted("expressc.c", "check_nonzero_at_runtime_z");

    /// <summary>C: <c>static compile_conditional_z</c>: <c>void (int, assembly_operand, assembly_operand, int, int)</c></summary>
    internal void CompileConditionalZ(int oc, AssemblyOperand AO1, AssemblyOperand AO2, int label, int flag) => throw Seam.NotPorted("expressc.c", "compile_conditional_z");

    /// <summary>C: <c>static try_optimize_expr_z</c>: <c>int (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal int TryOptimizeExprZ(int o_n, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand st) => throw Seam.NotPorted("expressc.c", "try_optimize_expr_z");

    /// <summary>C: <c>static try_optimize_expr_g</c>: <c>int (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal int TryOptimizeExprG(int o_n, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand st) => throw Seam.NotPorted("expressc.c", "try_optimize_expr_g");

    /// <summary>C: <c>static value_in_void_context_g</c>: <c>void (assembly_operand)</c></summary>
    internal void ValueInVoidContextG(AssemblyOperand AO) => throw Seam.NotPorted("expressc.c", "value_in_void_context_g");

    /// <summary>C: <c>static write_result_g</c>: <c>void (assembly_operand, assembly_operand)</c></summary>
    internal void WriteResultG(AssemblyOperand to, AssemblyOperand from) => throw Seam.NotPorted("expressc.c", "write_result_g");

    /// <summary>C: <c>static access_memory_g</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void AccessMemoryG(int oc, AssemblyOperand AO1, AssemblyOperand AO2, AssemblyOperand AO3) => throw Seam.NotPorted("expressc.c", "access_memory_g");

    /// <summary>C: <c>static check_nonzero_at_runtime_g</c>: <c>assembly_operand (assembly_operand, int, int)</c></summary>
    internal AssemblyOperand CheckNonzeroAtRuntimeG(AssemblyOperand AO1, int error_label, int rte_number) => throw Seam.NotPorted("expressc.c", "check_nonzero_at_runtime_g");

    /// <summary>C: <c>static compile_conditional_g</c>: <c>void (condclass *, assembly_operand, assembly_operand, int, int)</c></summary>
    internal void CompileConditionalG(ref Condclass cc, AssemblyOperand AO1, AssemblyOperand AO2, int label, int flag) => throw Seam.NotPorted("expressc.c", "compile_conditional_g");

    /// <summary>C: <c>static value_in_void_context</c>: <c>void (assembly_operand)</c></summary>
    internal void ValueInVoidContext(AssemblyOperand AO) => throw Seam.NotPorted("expressc.c", "value_in_void_context");

    /// <summary>C: <c>check_nonzero_at_runtime</c>: <c>assembly_operand (assembly_operand, int, int)</c></summary>
    internal AssemblyOperand CheckNonzeroAtRuntime(AssemblyOperand AO1, int error_label, int rte_number) => throw Seam.NotPorted("expressc.c", "check_nonzero_at_runtime");

    /// <summary>C: <c>static generate_code_from</c>: <c>void (int, int)</c></summary>
    internal void GenerateCodeFrom(int n, int void_flag) => throw Seam.NotPorted("expressc.c", "generate_code_from");

    /// <summary>C: <c>code_generate</c>: <c>assembly_operand (assembly_operand, int, int)</c></summary>
    internal AssemblyOperand CodeGenerate(AssemblyOperand AO, int context, int label) => throw Seam.NotPorted("expressc.c", "code_generate");

    /// <summary>C: <c>init_expressc_vars</c>: <c>void (void)</c></summary>
    internal void InitExpresscVars() => throw Seam.NotPorted("expressc.c", "init_expressc_vars");

    /// <summary>C: <c>expressc_begin_pass</c>: <c>void (void)</c></summary>
    internal void ExpresscBeginPass() => throw Seam.NotPorted("expressc.c", "expressc_begin_pass");

    /// <summary>C: <c>expressc_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void ExpresscAllocateArrays() => throw Seam.NotPorted("expressc.c", "expressc_allocate_arrays");

    /// <summary>C: <c>expressc_free_arrays</c>: <c>void (void)</c></summary>
    internal void ExpresscFreeArrays() => throw Seam.NotPorted("expressc.c", "expressc_free_arrays");

}
