// Ported from Inform 7, inter/final-module: Chapter 5/C Program Control.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// Generating C code to effect loops, branches and the like (upstream's
/// <c>CProgramControl::</c>), and the dispatcher for primitive invocations.
/// </summary>
public static class CProgramControl
{
    /// <summary>
    /// Upstream's <c>NOT_APPLICABLE</c>, returned by a section's primitive compiler for
    /// a primitive it does not handle.
    /// </summary>
    public const int NotApplicable = 2;

    public static void Initialise(CodeGenerator gtr) => gtr.InvokePrimitive = InvokePrimitive;

    /// <summary>
    /// Offers the primitive to each section in turn until one compiles it; the result
    /// is true (1) if the code compiled needs no terminal semicolon.
    /// </summary>
    public static void InvokePrimitive(CodeGenerator gtr, CodeGeneration gen, InterSymbol primName, InterTreeNode P,
        bool voidContext)
    {
        var I = gen.From;
        var bip = Primitives.ToBip(I, primName);

        var r = CReferences.InvokePrimitive(gen, bip, P);
        if (r == NotApplicable) r = CArithmetic.InvokePrimitive(gen, bip, P);
        if (r == NotApplicable) r = CMemoryModel.InvokePrimitive(gen, bip, P);
        if (r == NotApplicable) r = CFunctionModel.InvokePrimitive(gen, bip, P);
        if (r == NotApplicable) r = CObjectModel.InvokePrimitive(gen, bip, P);
        if (r == NotApplicable) r = CInputOutputModel.InvokePrimitive(gen, bip, P);
        if (r == NotApplicable) r = CConditions.InvokePrimitive(gen, bip, P);
        if (r == NotApplicable) r = CompileControlPrimitive(gen, bip, P);
        if (voidContext && r == 0)
        {
            var OUT = CodeGen.Current(gen);
            CTarget.W(gen, OUT, ";\n");
        }
    }

    public static int CompileControlPrimitive(CodeGeneration gen, uint bip, InterTreeNode P)
    {
        var suppressTerminalSemicolon = 0;
        var OUT = CodeGen.Current(gen);
        var I = gen.From;
        switch (bip)
        {
            case Primitives.PushBip:
                CTarget.W(gen, OUT, "i7_push(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.PullBip:
                CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " = i7_pull(proc)"); break;
            case Primitives.IfBip:
                CTarget.W(gen, OUT, "if ("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ") {\n");
                Streams.Indent(OUT); CTarget.VNode(gen, P, 2);
                Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.IfdebugBip:
                CTarget.W(gen, OUT, "#ifdef DEBUG\n"); Streams.Indent(OUT); CTarget.VNode(gen, P, 1);
                Streams.Outdent(OUT); CTarget.W(gen, OUT, "#endif\n");
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.IfstrictBip:
                CTarget.W(gen, OUT, "#ifdef STRICT_MODE\n"); Streams.Indent(OUT); CTarget.VNode(gen, P, 1);
                Streams.Outdent(OUT); CTarget.W(gen, OUT, "#endif\n");
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.IfelseBip:
                CTarget.W(gen, OUT, "if ("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ") {\n");
                Streams.Indent(OUT); CTarget.VNode(gen, P, 2); Streams.Outdent(OUT);
                CTarget.W(gen, OUT, "} else {\n"); Streams.Indent(OUT); CTarget.VNode(gen, P, 3);
                Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.BreakBip: CTarget.W(gen, OUT, "break"); break;
            case Primitives.ContinueBip: CTarget.W(gen, OUT, "continue"); break;
            case Primitives.JumpBip: CTarget.W(gen, OUT, "goto "); CTarget.VNode(gen, P, 1); break;
            case Primitives.QuitBip: CTarget.W(gen, OUT, "i7_benign_exit(proc)"); break;
            case Primitives.RestoreBip: CTarget.W(gen, OUT, "i7_opcode_restore(proc, 0, NULL)"); break;
            case Primitives.ReturnBip: CTarget.W(gen, OUT, "return (i7word_t) "); CTarget.VNode(gen, P, 1); break;
            case Primitives.WhileBip:
                CTarget.W(gen, OUT, "while ("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ") {\n");
                Streams.Indent(OUT); CTarget.VNode(gen, P, 2); Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.DoBip:
                CTarget.W(gen, OUT, "do {"); CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, "} while (!(\n");
                Streams.Indent(OUT); CTarget.VNode(gen, P, 1); Streams.Outdent(OUT); CTarget.W(gen, OUT, "))\n");
                break;
            case Primitives.ForBip:
                {
                    CTarget.W(gen, OUT, "for (");
                    var INIT = InterTree.FirstChild(P);
                    if (!(Inode.Is(INIT, InterInstruction.ValIst) &&
                          InterValuePairs.IsNumber(ValInstruction.Value(INIT)) &&
                          InterValuePairs.ToNumber(ValInstruction.Value(INIT)) == 1))
                        CTarget.VNode(gen, P, 1);
                    CTarget.W(gen, OUT, ";"); CTarget.VNode(gen, P, 2);
                    CTarget.W(gen, OUT, ";");
                    var U = InterTree.ThirdChild(P);
                    if (Inode.Isnt(U, InterInstruction.ValIst))
                        Vanilla.Node(gen, U);
                    CTarget.W(gen, OUT, ") {\n"); Streams.Indent(OUT); CTarget.VNode(gen, P, 4);
                    Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
                    suppressTerminalSemicolon = 1;
                    break;
                }
            case Primitives.ObjectloopBip:
                {
                    var inFlag = false;
                    var U = InterTree.ThirdChild(P);
                    if (Inode.Is(U, InterInstruction.InvIst) &&
                        InvInstruction.Method(U) == InvInstruction.PrimitiveInvmeth)
                    {
                        var prim = InvInstruction.Primitive(U);
                        if (prim is not null && Primitives.ToBip(I, prim) == Primitives.InBip) inFlag = true;
                    }

                    CTarget.W(gen, OUT, "for ("); CTarget.VNode(gen, P, 1);
                    CTarget.W(gen, OUT, " = 1; "); CTarget.VNode(gen, P, 1);
                    CTarget.W(gen, OUT, " < i7_max_objects; "); CTarget.VNode(gen, P, 1);
                    CTarget.W(gen, OUT, "++) ");
                    if (!inFlag)
                    {
                        CTarget.W(gen, OUT, "if (i7_ofclass(proc, "); CTarget.VNode(gen, P, 1);
                        CTarget.W(gen, OUT, ", "); CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")) ");
                    }
                    CTarget.W(gen, OUT, "if (");
                    CTarget.VNode(gen, P, 3);
                    CTarget.W(gen, OUT, ") {\n"); Streams.Indent(OUT); CTarget.VNode(gen, P, 4);
                    Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
                    suppressTerminalSemicolon = 1;
                    break;
                }
            case Primitives.ObjectloopxBip:
                CTarget.W(gen, OUT, "for ("); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, " = 1; "); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, " < i7_max_objects; "); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, "++) ");
                CTarget.W(gen, OUT, "if (i7_ofclass(proc, "); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, ", "); CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")) ");
                CTarget.W(gen, OUT, " {\n"); Streams.Indent(OUT); CTarget.VNode(gen, P, 3);
                Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.SwitchBip:
                CTarget.W(gen, OUT, "switch ("); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, ") {\n"); Streams.Indent(OUT); CTarget.VNode(gen, P, 2);
                Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.CaseBip:
                Caser(gen, InterTree.FirstChild(P));
                Streams.Indent(OUT); CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ";\n");
                CTarget.W(gen, OUT, "break;\n"); Streams.Outdent(OUT);
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.DefaultBip:
                CTarget.W(gen, OUT, "default:\n"); Streams.Indent(OUT); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, ";\n"); CTarget.W(gen, OUT, "break;\n"); Streams.Outdent(OUT);
                suppressTerminalSemicolon = 1;
                break;
            case Primitives.AlternativecaseBip: InternalErrorException.Raise("misplaced !alternativecase", "inter/final-module/Chapter 5/C Program Control.w", 63); break;
            default: InternalErrorException.Raise("unimplemented prim", "inter/final-module/Chapter 5/C Program Control.w", 64); break;
        }
        return suppressTerminalSemicolon;
    }

    /// <summary>Writes the case labels for a case, which may be a chain of alternatives.</summary>
    public static void Caser(CodeGeneration gen, InterTreeNode? X)
    {
        if (Inode.Is(X, InterInstruction.InvIst))
        {
            if (InvInstruction.Method(X) == InvInstruction.PrimitiveInvmeth)
            {
                var prim = InvInstruction.Primitive(X);
                var xbip = Primitives.ToBip(gen.From, prim);
                if (xbip == Primitives.AlternativecaseBip)
                {
                    Caser(gen, InterTree.FirstChild(X));
                    Caser(gen, InterTree.SecondChild(X));
                    return;
                }
            }
        }
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "case ");
        Vanilla.Node(gen, X);
        CTarget.W(gen, OUT, ": ");
    }
}
