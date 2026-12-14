// Ported from Inform 7, inter/final-module: Chapter 5/C Conditions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>Generating C code to effect conditions (upstream's <c>CConditions::</c>).</summary>
public static class CConditions
{
    public static int InvokePrimitive(CodeGeneration gen, uint bip, InterTreeNode P)
    {
        var OUT = CodeGen.Current(gen);
        switch (bip)
        {
            case Primitives.NotBip:
                CTarget.W(gen, OUT, "(!("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, "))"); break;
            case Primitives.AndBip:
                CTarget.W(gen, OUT, "(("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ") && (");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, "))"); break;
            case Primitives.OrBip:
                CTarget.W(gen, OUT, "(("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ") || (");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, "))"); break;
            case Primitives.PropertyexistsBip:
                CTarget.Data(gen).Objdata.ValueRangesNeeded = true;
                CTarget.Data(gen).Objdata.ValuePropertyHoldersNeeded = true;
                CTarget.W(gen, OUT, "(i7_provides_gprop(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ", ");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ", "); CTarget.VNode(gen, P, 3); CTarget.W(gen, OUT, "))");
                break;
            case Primitives.EqBip:
            case Primitives.NeBip:
            case Primitives.GtBip:
            case Primitives.GeBip:
            case Primitives.LtBip:
            case Primitives.LeBip:
            case Primitives.OfclassBip:
            case Primitives.InBip:
            case Primitives.NotinBip:
                ComparisonR(gen, bip, null, InterTree.FirstChild(P), InterTree.SecondChild(P), 0);
                break;
            case Primitives.PropertyvalueBip:
                ComparisonR(gen, bip, InterTree.FirstChild(P), InterTree.SecondChild(P), InterTree.ThirdChild(P), 0);
                break;
            case Primitives.AlternativeBip:
                InternalErrorException.Raise("misplaced !alternative in Inter tree", "inter/final-module/Chapter 5/C Conditions.w", 51); break;
            default: return CProgramControl.NotApplicable;
        }
        return 0;
    }

    /// <summary>
    /// Compiles a comparison of <paramref name="X"/> with <paramref name="Y"/>, where
    /// <paramref name="Y"/> may be a chain of alternatives, in which case
    /// <paramref name="X"/> is evaluated once into a temporary.
    /// </summary>
    public static void ComparisonR(CodeGeneration gen, uint bip, InterTreeNode? K, InterTreeNode? X, InterTreeNode? Y,
        int depth)
    {
        if (Inode.Is(Y, InterInstruction.InvIst))
        {
            if (InvInstruction.Method(Y) == InvInstruction.PrimitiveInvmeth)
            {
                var prim = InvInstruction.Primitive(Y);
                var ybip = Primitives.ToBip(gen.From, prim);
                if (ybip == Primitives.AlternativeBip)
                {
                    var OUT2 = CodeGen.Current(gen);
                    if (depth == 0)
                    {
                        CTarget.W(gen, OUT2, "(proc->state.tmp[0] = "); Vanilla.Node(gen, X); CTarget.W(gen, OUT2, ", (");
                    }
                    ComparisonR(gen, bip, K, null, InterTree.FirstChild(Y), depth + 1);
                    if (bip == Primitives.NeBip || bip == Primitives.NotinBip) CTarget.W(gen, OUT2, " && ");
                    else CTarget.W(gen, OUT2, " || ");
                    ComparisonR(gen, bip, K, null, InterTree.SecondChild(Y), depth + 1);
                    if (depth == 0) CTarget.W(gen, OUT2, "))");
                    return;
                }
            }
        }
        var OUT = CodeGen.Current(gen);
        var positive = true;
        TextStream? testFn = null, testOperator = null;
        switch (bip)
        {
            case Primitives.OfclassBip: positive = true; testFn = Str.Literal("i7_ofclass"); break;
            case Primitives.InBip: positive = true; testFn = Str.Literal("i7_in"); break;
            case Primitives.NotinBip: positive = false; testFn = Str.Literal("i7_in"); break;
            case Primitives.EqBip: testOperator = Str.Literal("=="); break;
            case Primitives.NeBip: testOperator = Str.Literal("!="); break;
            case Primitives.GtBip: testOperator = Str.Literal(">"); break;
            case Primitives.GeBip: testOperator = Str.Literal(">="); break;
            case Primitives.LtBip: testOperator = Str.Literal("<"); break;
            case Primitives.LeBip: testOperator = Str.Literal("<="); break;
            case Primitives.PropertyvalueBip: break;
            default: InternalErrorException.Raise("unsupported condition", "inter/final-module/Chapter 5/C Conditions.w", 116); break;
        }

        if (bip == Primitives.PropertyvalueBip)
        {
            CTarget.W(gen, OUT, "(i7_read_gprop_value(proc, ");
            Vanilla.Node(gen, K); CTarget.W(gen, OUT, ", ");
            CompileX(gen, OUT, X);
            CTarget.W(gen, OUT, ", ");
            Vanilla.Node(gen, Y);
            CTarget.W(gen, OUT, "))");
        }
        else if (Str.Len(testFn) > 0)
        {
            CTarget.W(gen, OUT, "(%S(proc, ", testFn);
            CompileX(gen, OUT, X);
            CTarget.W(gen, OUT, ", ");
            Vanilla.Node(gen, Y);
            CTarget.W(gen, OUT, ")");
            if (!positive) CTarget.W(gen, OUT, " == 0");
            CTarget.W(gen, OUT, ")");
        }
        else
        {
            CTarget.W(gen, OUT, "(");
            CompileX(gen, OUT, X);
            CTarget.W(gen, OUT, " %S ", testOperator);
            Vanilla.Node(gen, Y);
            CTarget.W(gen, OUT, ")");
        }
    }

    private static void CompileX(CodeGeneration gen, TextStream? OUT, InterTreeNode? X)
    {
        if (X is not null) Vanilla.Node(gen, X);
        else CTarget.W(gen, OUT, "proc->state.tmp[0]");
    }
}
