// Ported from Inform 7, inter/final-module: Chapter 5/C Arithmetic.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;

namespace Quiddity.Final;

/// <summary>
/// Integer arithmetic in C (upstream's <c>CArithmetic::</c>). The rest of upstream's
/// section is C library code, shipped in <c>inform7_clib.c</c>.
/// </summary>
public static class CArithmetic
{
    public static int InvokePrimitive(CodeGeneration gen, uint bip, InterTreeNode P)
    {
        var OUT = CodeGen.Current(gen);
        switch (bip)
        {
            case Primitives.BitwiseandBip:
                CTarget.W(gen, OUT, "(("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")&(");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, "))"); break;
            case Primitives.BitwiseorBip:
                CTarget.W(gen, OUT, "(("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")|(");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, "))"); break;
            case Primitives.BitwisenotBip:
                CTarget.W(gen, OUT, "(~("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, "))"); break;
            case Primitives.PlusBip:
                CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " + ");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")"); break;
            case Primitives.MinusBip:
                CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " - ");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")"); break;
            case Primitives.UnaryminusBip:
                CTarget.W(gen, OUT, "(-("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, "))"); break;
            case Primitives.TimesBip:
                CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " * ");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")"); break;
            case Primitives.DivideBip:
                if (CFunctionModel.InsideFunction(gen))
                {
                    CTarget.W(gen, OUT, "i7_div(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ", ");
                    CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")");
                }
                else
                {
                    CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " / ");
                    CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")");
                }
                break;
            case Primitives.ModuloBip:
                if (CFunctionModel.InsideFunction(gen))
                {
                    CTarget.W(gen, OUT, "i7_mod(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ", ");
                    CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")");
                }
                else
                {
                    CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " %% ");
                    CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")");
                }
                break;
            case Primitives.SequentialBip:
                CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ",");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")"); break;
            case Primitives.TernarysequentialBip:
                CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ", ");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ", ");
                CTarget.VNode(gen, P, 3); CTarget.W(gen, OUT, ")"); break;
            case Primitives.RandomBip:
                CTarget.W(gen, OUT, "i7_fn_random(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            default: return CProgramControl.NotApplicable;
        }
        return 0;
    }
}
