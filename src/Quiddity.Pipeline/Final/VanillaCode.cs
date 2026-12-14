// Ported from Inform 7, inter/final-module: Chapter 2/Vanilla Code.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>How Vanilla handles the code inside functions (upstream's <c>VanillaCode::</c>).</summary>
public static class VanillaCode
{
    public const int MaxOperandsInInterAssembly = 32;

    /// <summary>
    /// A code block, which sets the "void level": the level in the hierarchy at which
    /// evaluation is in a void context.
    /// </summary>
    public static void Code(CodeGeneration gen, InterTreeNode P)
    {
        var oldLevel = gen.VoidLevel;
        gen.VoidLevel = Inode.GetLevel(P) + 1;
        Vanilla.AllChildren(gen, P);
        gen.VoidLevel = oldLevel;
    }

    public static void Evaluation(CodeGeneration gen, InterTreeNode P) => Vanilla.AllChildren(gen, P);

    public static void Reference(CodeGeneration gen, InterTreeNode P) => Vanilla.AllChildren(gen, P);

    public static void Cast(CodeGeneration gen, InterTreeNode P) => Vanilla.AllChildren(gen, P);

    public static void Label(CodeGeneration gen, InterTreeNode P)
    {
        var labName = LabelInstruction.LabelSymbol(P);
        Generators.PlaceLabel(gen, InterSymbol.Identifier(labName));
    }

    public static void Inv(CodeGeneration gen, InterTreeNode P)
    {
        var voidContext = Inode.GetLevel(P) == gen.VoidLevel;
        switch (InvInstruction.Method(P))
        {
            case InvInstruction.PrimitiveInvmeth:
                {
                    var primitiveS = InvInstruction.Primitive(P);
                    if (primitiveS is null) InternalErrorException.Raise("no primitive", "inter/final-module/Chapter 2/Vanilla Code.w", 65);
                    Generators.InvokePrimitive(gen, primitiveS!, P, voidContext);
                    break;
                }
            case InvInstruction.FunctionInvmeth:
                {
                    var functionS = InvInstruction.Function(P);
                    if (functionS is null) InternalErrorException.Raise("no function", "inter/final-module/Chapter 2/Vanilla Code.w", 70);
                    VanillaFunctions.InvokeFunction(gen, functionS!, P, voidContext);
                    break;
                }
            case InvInstruction.OpcodeInvmeth:
                {
                    var opcodeName = InvInstruction.Opcode(P);
                    var operands = new InterTreeNode[MaxOperandsInInterAssembly];
                    InterTreeNode? label = null;
                    var operandCount = 0;
                    var labelSense = 2; // NOT_APPLICABLE
                                        // Scan the operands
                    foreach (var F in InterTree.Children(P))
                    {
                        if (Inode.Is(F, InterInstruction.AssemblyIst) &&
                            AssemblyInstruction.WhichMarker(F) == AssemblyInstruction.AsmNegAsmmarker)
                        {
                            labelSense = 0;
                            continue;
                        }
                        if (Inode.Is(F, InterInstruction.LabIst))
                        {
                            if (labelSense == 2) labelSense = 1;
                            label = F;
                            continue;
                        }
                        if (operandCount < MaxOperandsInInterAssembly) operands[operandCount++] = F;
                    }
                    Generators.InvokeOpcode(gen, opcodeName, operandCount, operands, label, labelSense);
                    break;
                }
            default:
                InternalErrorException.Raise("unknown invocation method", "inter/final-module/Chapter 2/Vanilla Code.w", 59);
                break;
        }
    }

    /// <summary>
    /// A <c>val</c> or <c>ref</c>: a variable (including the undefined symbol
    /// <c>self</c>), a named constant, or a literal.
    /// </summary>
    public static void ValOrRef(CodeGeneration gen, InterTreeNode P, bool isRef)
    {
        var val = InterValuePairs.Undef();
        if (Inode.Is(P, InterInstruction.ValIst)) val = ValInstruction.Value(P);
        if (Inode.Is(P, InterInstruction.RefIst)) val = RefInstruction.Value(P);
        if (InterValuePairs.IsSymbolic(val))
        {
            var namedS = InterValuePairs.ToSymbolAt(val, P)!;
            if (Str.EqWideString(InterSymbol.Trans(namedS), "self") ||
                Inode.Is(namedS.DefinitionNode, InterInstruction.VariableIst))
                Generators.EvaluateVariable(gen, namedS, isRef);
            else
                Generators.CompileLiteralSymbol(gen, namedS);
        }
        else if (InterValuePairs.IsUndef(val))
        {
            InternalErrorException.Raise("undef val/ref in Inter tree", "inter/final-module/Chapter 2/Vanilla Code.w", 125);
        }
        else
        {
            CodeGen.Pair(gen, P, val);
        }
    }

    public static void Lab(CodeGeneration gen, InterTreeNode P)
    {
        var labelS = LabInstruction.LabelSymbol(P);
        if (labelS is null) InternalErrorException.Raise("unknown label in lab in Inter tree", "inter/final-module/Chapter 2/Vanilla Code.w", 137);
        Generators.EvaluateLabel(gen, InterSymbol.Identifier(labelS));
    }

    public static void Assembly(CodeGeneration gen, InterTreeNode P) =>
        Generators.AssemblyMarker(gen, AssemblyInstruction.WhichMarker(P));

    public static void PlaceProvenance(CodeGeneration gen, InterTreeNode P) =>
        Generators.PlaceProvenance(gen, ProvenanceInstruction.Provenance(P));
}
