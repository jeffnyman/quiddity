// Ported from Inform 7, inter/final-module: Chapter 5/C Assembly.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// An opcode which the C library supports, or which is used speculatively (upstream's
/// <c>C_supported_opcode</c>).
/// </summary>
public sealed class CSupportedOpcode
{
    /// <summary>The name, including the opening <c>@</c> character.</summary>
    public TextStream Name = null!;

    /// <summary>Which operands, numbered from 1, are stores rather than values.</summary>
    public readonly bool[] StoreThisOperand = new bool[VanillaCode.MaxOperandsInInterAssembly];

    /// <summary>The position of the <c>_vararg_count</c> operand, or -1 if none.</summary>
    public int VarargOperand;

    /// <summary>Not part of the standard supported set.</summary>
    public bool Speculative;
}

/// <summary>
/// Glulx assembly language, compiled to calls to functions in the C library
/// (upstream's <c>CAssembly::</c>).
/// </summary>
public static class CAssembly
{
    /// <summary>Upstream's <c>C_generation_assembly_data</c>.</summary>
    public sealed class Data
    {
        public Dict? OpcodesUsed;
    }

    public static void Initialise(CodeGenerator gtr)
    {
        gtr.InvokeOpcode = InvokeOpcode;
        gtr.AssemblyMarker = AssemblyMarker;
    }

    public static void InitialiseData(CodeGeneration gen) => CTarget.Data(gen).Asmdata.OpcodesUsed = null;

    public static void Begin(CodeGeneration gen) => InitialiseData(gen);

    public static void End(CodeGeneration gen)
    {
    }

    public static CSupportedOpcode NewOpcode(CodeGeneration gen, TextStream? name, int s1, int s2, int va)
    {
        var opc = new CSupportedOpcode
        {
            Speculative = false,
            Name = Str.Duplicate(name),
        };
        if (s1 >= 1) opc.StoreThisOperand[s1] = true;
        if (s2 >= 1) opc.StoreThisOperand[s2] = true;
        opc.VarargOperand = va;
        var D = CTarget.Data(gen).Asmdata.OpcodesUsed;
        Dictionaries.Create(D, name);
        Dictionaries.WriteValue(D, name, opc);
        return opc;
    }

    private static void NewOpcode(CodeGeneration gen, string name, int s1, int s2, int va) =>
        NewOpcode(gen, Str.Literal(name), s1, s2, va);

    public static CSupportedOpcode FindOpcode(CodeGeneration gen, TextStream? name, int operandCount)
    {
        var data = CTarget.Data(gen).Asmdata;
        if (data.OpcodesUsed is null)
        {
            data.OpcodesUsed = Dictionaries.New(256, false);
            StockWithTheStandardSupportedSet(gen);
        }
        CSupportedOpcode opc;
        if (Dictionaries.Find(data.OpcodesUsed, name) is not null)
        {
            opc = (CSupportedOpcode)Dictionaries.ReadValue(data.OpcodesUsed, name)!;
        }
        else
        {
            // Add this to the list as a speculative opcode, predeclaring its function
            opc = NewOpcode(gen, name, -1, -1, -1);
            opc.Speculative = true;
            var saved = CodeGen.Select(gen, CTarget.CPredeclarationsI7cgs);
            var OUT = CodeGen.Current(gen);
            CTarget.W(gen, OUT, "void ");
            CNamespace.MangleOpcode(OUT, name);
            CTarget.W(gen, OUT, "(i7process_t *proc");
            for (var i = 1; i <= operandCount; i++) CTarget.W(gen, OUT, ", i7word_t v%d", i);
            CTarget.W(gen, OUT, ");\n");
            CodeGen.Deselect(gen, saved);
        }
        return opc;
    }

    private static void StockWithTheStandardSupportedSet(CodeGeneration gen)
    {
        NewOpcode(gen, "@acos", 2, -1, -1);
        NewOpcode(gen, "@add", 3, -1, -1);
        NewOpcode(gen, "@aload", 3, -1, -1);
        NewOpcode(gen, "@aloadb", 3, -1, -1);
        NewOpcode(gen, "@aloads", 3, -1, -1);
        NewOpcode(gen, "@asin", 2, -1, -1);
        NewOpcode(gen, "@atan", 2, -1, -1);
        NewOpcode(gen, "@binarysearch", 8, -1, -1);
        NewOpcode(gen, "@call", 3, -1, 2);
        NewOpcode(gen, "@ceil", 2, -1, -1);
        NewOpcode(gen, "@copy", 2, -1, -1);
        NewOpcode(gen, "@cos", 2, -1, -1);
        NewOpcode(gen, "@div", 3, -1, -1);
        NewOpcode(gen, "@exp", 2, -1, -1);
        NewOpcode(gen, "@fadd", 3, -1, -1);
        NewOpcode(gen, "@fdiv", 3, -1, -1);
        NewOpcode(gen, "@floor", 2, -1, -1);
        NewOpcode(gen, "@fmod", 3, 4, -1);
        NewOpcode(gen, "@fmul", 3, -1, -1);
        NewOpcode(gen, "@fsub", 3, -1, -1);
        NewOpcode(gen, "@ftonumn", 2, -1, -1);
        NewOpcode(gen, "@ftonumz", 2, -1, -1);
        NewOpcode(gen, "@gestalt", 3, -1, -1);
        NewOpcode(gen, "@glk", 3, -1, 2);
        NewOpcode(gen, "@hasundo", 1, -1, -1);
        NewOpcode(gen, "@jeq", -1, -1, -1);
        NewOpcode(gen, "@jfeq", -1, -1, -1);
        NewOpcode(gen, "@jfge", -1, -1, -1);
        NewOpcode(gen, "@jflt", -1, -1, -1);
        NewOpcode(gen, "@jisinf", -1, -1, -1);
        NewOpcode(gen, "@jisnan", -1, -1, -1);
        NewOpcode(gen, "@jleu", -1, -1, -1);
        NewOpcode(gen, "@jnz", -1, -1, -1);
        NewOpcode(gen, "@jz", -1, -1, -1);
        NewOpcode(gen, "@log", 2, -1, -1);
        NewOpcode(gen, "@malloc", -1, -1, -1);
        NewOpcode(gen, "@mcopy", -1, -1, -1);
        NewOpcode(gen, "@mzero", -1, -1, -1);
        NewOpcode(gen, "@mfree", -1, -1, -1);
        NewOpcode(gen, "@mod", 3, -1, -1);
        NewOpcode(gen, "@mul", 3, -1, -1);
        NewOpcode(gen, "@neg", 2, -1, -1);
        NewOpcode(gen, "@nop", -1, -1, -1);
        NewOpcode(gen, "@numtof", 2, -1, -1);
        NewOpcode(gen, "@pow", 3, -1, -1);
        NewOpcode(gen, "@quit", -1, -1, -1);
        NewOpcode(gen, "@random", 2, -1, -1);
        NewOpcode(gen, "@restart", -1, -1, -1);
        NewOpcode(gen, "@restore", 2, -1, -1);
        NewOpcode(gen, "@restoreundo", 1, -1, -1);
        NewOpcode(gen, "@return", -1, -1, -1);
        NewOpcode(gen, "@save", 2, -1, -1);
        NewOpcode(gen, "@saveundo", 1, -1, -1);
        NewOpcode(gen, "@setiosys", -1, -1, -1);
        NewOpcode(gen, "@setrandom", -1, -1, -1);
        NewOpcode(gen, "@shiftl", 3, -1, -1);
        NewOpcode(gen, "@sin", 2, -1, -1);
        NewOpcode(gen, "@sqrt", 2, -1, -1);
        NewOpcode(gen, "@streamchar", -1, -1, -1);
        NewOpcode(gen, "@streamnum", -1, -1, -1);
        NewOpcode(gen, "@streamunichar", -1, -1, -1);
        NewOpcode(gen, "@sub", 3, -1, -1);
        NewOpcode(gen, "@tan", 2, -1, -1);
        NewOpcode(gen, "@ushiftr", 3, -1, -1);
        NewOpcode(gen, "@sshiftr", 3, -1, -1);
        NewOpcode(gen, "@verify", 1, -1, -1);
    }

    /// <summary>
    /// Compiles an assembly instruction as a call to the C library's implementation,
    /// as a condition if it is a branch.
    /// </summary>
    public static void InvokeOpcode(CodeGenerator gtr, CodeGeneration gen, TextStream? opcode, int operandCount,
        InterTreeNode[] operands, InterTreeNode? label, int labelSense)
    {
        var opc = FindOpcode(gen, opcode, operandCount);
        var OUT = CodeGen.Current(gen);
        if (labelSense != CProgramControl.NotApplicable) CTarget.W(gen, OUT, "if (");
        var pushStore = new bool[VanillaCode.MaxOperandsInInterAssembly];

        // Invoke the opcode function
        if (Str.Eq(opcode, Str.Literal("@return")))
        {
            CTarget.W(gen, OUT, "return (");
        }
        else
        {
            CNamespace.MangleOpcode(OUT, opcode); CTarget.W(gen, OUT, "(proc");
            if (operandCount > 0) CTarget.W(gen, OUT, ", ");
        }
        for (var operand = 1; operand <= operandCount; operand++)
        {
            if (operand > 1) CTarget.W(gen, OUT, ", ");
            var O = Str.New();
            CodeGen.SelectTemporary(gen, O);
            Vanilla.Node(gen, operands[operand - 1]);
            CodeGen.DeselectTemporary(gen);
            if (opc.StoreThisOperand[operand])
            {
                // Write a store operand
                if (Str.Eq(O, Str.Literal("sp")))
                {
                    CTarget.W(gen, OUT, "&(proc->state.tmp[%d])", operand);
                    pushStore[operand] = true;
                }
                else if (Str.Eq(O, Str.Literal("0")))
                {
                    CTarget.W(gen, OUT, "NULL");
                }
                else
                {
                    CTarget.W(gen, OUT, "&%S", O);
                }
            }
            else
            {
                // Write a value operand
                if (Str.Eq(O, Str.Literal("sp")))
                    CTarget.W(gen, OUT, "i7_pull(proc)");
                else
                    CTarget.W(gen, OUT, "%S", O);
            }
        }
        CTarget.W(gen, OUT, ")");

        if (labelSense != CProgramControl.NotApplicable)
        {
            if (labelSense == 0) CTarget.W(gen, OUT, " == FALSE");
            CTarget.W(gen, OUT, ") goto ");
            if (label is null) InternalErrorException.Raise("no branch label", "inter/final-module/Chapter 5/C Assembly.w", 273);
            Vanilla.Node(gen, label);
        }
        for (var operand = 1; operand <= operandCount; operand++)
            if (pushStore[operand])
                CTarget.W(gen, OUT, "; i7_push(proc, proc->state.tmp[%d])", operand);
        CTarget.W(gen, OUT, ";\n");
    }

    public static void AssemblyMarker(CodeGenerator gtr, CodeGeneration gen, uint marker)
    {
        var OUT = CodeGen.Current(gen);
        switch (marker)
        {
            case AssemblyInstruction.AsmSpAsmmarker:
                CTarget.W(gen, OUT, "sp");
                break;
            default:
                CTarget.W(gen, gen.Module.Foundation.StdErr, "Unsupported assembly marker is '%d'\n", marker);
                InternalErrorException.Raise("unsupported assembly marker in C", "inter/final-module/Chapter 5/C Assembly.w", 359);
                break;
        }
    }
}
