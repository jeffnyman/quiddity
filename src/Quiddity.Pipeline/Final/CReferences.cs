// Ported from Inform 7, inter/final-module: Chapter 5/C References.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// How changes are made to storage referred to by Inter references, in C
/// (upstream's <c>CReferences::</c>).
/// </summary>
public static class CReferences
{
    /// <summary>
    /// Returns <see cref="CProgramControl.NotApplicable"/> if the primitive is not one
    /// which stores to a reference, and otherwise compiles it and returns 0.
    /// </summary>
    public static int InvokePrimitive(CodeGeneration gen, uint bip, InterTreeNode P)
    {
        var OUT = CodeGen.Current(gen);
        TextStream? storeForm;
        switch (bip)
        {
            case Primitives.StoreBip: storeForm = Str.Literal("i7_lvalue_SET"); break;
            case Primitives.PreincrementBip: storeForm = Str.Literal("i7_lvalue_PREINC"); break;
            case Primitives.PostincrementBip: storeForm = Str.Literal("i7_lvalue_POSTINC"); break;
            case Primitives.PredecrementBip: storeForm = Str.Literal("i7_lvalue_PREDEC"); break;
            case Primitives.PostdecrementBip: storeForm = Str.Literal("i7_lvalue_POSTDEC"); break;
            case Primitives.SetbitBip: storeForm = Str.Literal("i7_lvalue_SETBIT"); break;
            case Primitives.ClearbitBip: storeForm = Str.Literal("i7_lvalue_CLEARBIT"); break;
            default: return CProgramControl.NotApplicable;
        }
        CompileStorage(gen, OUT, bip, P, storeForm);
        return 0;
    }

    private static void CompileStorage(CodeGeneration gen, TextStream? OUT, uint bip, InterTreeNode P,
        TextStream storeForm)
    {
        var refNode = InterTree.FirstChild(P);
        var storageRef = InterTree.FirstChild(P);
        if (Inode.GetConstructId(storageRef) == InterInstruction.ReferenceIst)
            storageRef = InterTree.FirstChild(storageRef);
        var valSupplied = bip == Primitives.StoreBip || bip == Primitives.SetbitBip || bip == Primitives.ClearbitBip;
        if (ReferenceInstruction.NodeIsRefTo(gen.From, refNode, Primitives.LookupBip))
        {
            CTarget.W(gen, OUT, "(");
            CTarget.W(gen, OUT, "i7_change_word(proc, ");
            Vanilla.Node(gen, InterTree.FirstChild(storageRef)); CTarget.W(gen, OUT, ", ");
            Vanilla.Node(gen, InterTree.SecondChild(storageRef)); CTarget.W(gen, OUT, ", ");
            if (valSupplied) CTarget.VNode(gen, P, 2); else CTarget.W(gen, OUT, "0");
            CTarget.W(gen, OUT, ", %S", storeForm);
            CTarget.W(gen, OUT, "))");
        }
        else if (ReferenceInstruction.NodeIsRefTo(gen.From, refNode, Primitives.LookupbyteBip))
        {
            CTarget.W(gen, OUT, "(");
            CTarget.W(gen, OUT, "i7_change_byte(proc, ");
            Vanilla.Node(gen, InterTree.FirstChild(storageRef)); CTarget.W(gen, OUT, " + ");
            Vanilla.Node(gen, InterTree.SecondChild(storageRef)); CTarget.W(gen, OUT, ", ");
            if (valSupplied) CTarget.VNode(gen, P, 2); else CTarget.W(gen, OUT, "0");
            CTarget.W(gen, OUT, ", %S", storeForm);
            CTarget.W(gen, OUT, "))");
        }
        else if (ReferenceInstruction.NodeIsRefTo(gen.From, refNode, Primitives.PropertyvalueBip))
        {
            CTarget.W(gen, OUT, "(");
            CTarget.W(gen, OUT, "i7_change_gprop_value(proc, ");
            Vanilla.Node(gen, InterTree.FirstChild(storageRef)); CTarget.W(gen, OUT, ", ");
            Vanilla.Node(gen, InterTree.SecondChild(storageRef)); CTarget.W(gen, OUT, ", ");
            Vanilla.Node(gen, InterTree.ThirdChild(storageRef)); CTarget.W(gen, OUT, ", ");
            if (valSupplied) CTarget.VNode(gen, P, 2); else CTarget.W(gen, OUT, "0");
            CTarget.W(gen, OUT, ", %S", storeForm);
            CTarget.W(gen, OUT, "))");
        }
        else
        {
            switch (bip)
            {
                case Primitives.PreincrementBip:
                    CTarget.W(gen, OUT, "++("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
                case Primitives.PostincrementBip:
                    CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")++"); break;
                case Primitives.PredecrementBip:
                    CTarget.W(gen, OUT, "--("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
                case Primitives.PostdecrementBip:
                    CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")--"); break;
                case Primitives.StoreBip:
                    CTarget.W(gen, OUT, "("); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " = ");
                    CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")"); break;
                case Primitives.SetbitBip:
                    CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " = "); CTarget.VNode(gen, P, 1);
                    CTarget.W(gen, OUT, " | "); CTarget.VNode(gen, P, 2); break;
                case Primitives.ClearbitBip:
                    CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, " = "); CTarget.VNode(gen, P, 1);
                    CTarget.W(gen, OUT, " &~ ("); CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")"); break;
            }
        }
    }
}
