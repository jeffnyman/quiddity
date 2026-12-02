// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Reference Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The reference construct (upstream's <c>ReferenceInstruction::</c>).</summary>
public static class ReferenceInstruction
{
    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.ReferenceIst, "reference");
        InterInstruction.SpecifySyntax(IC, "reference");
        InterInstruction.DataExtentAlways(IC, 0);
        InterInstruction.AllowInDepthRange(IC, 1, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        InterInstruction.Permit(IC, InterInstruction.CanHaveChildrenIcup);
        IC.Read = Read;
        IC.Write = Write;
        IC.VerifyChildren = VerifyChildren;
    }

    public static InterErrorMessage? New(InterBookmark IBM, int level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith0DataFields(IBM, InterInstruction.ReferenceIst, eloc, unchecked((uint)level));
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void VerifyChildren(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E)
    {
        foreach (var C in InterTree.Children(P))
        {
            if (C.W.Instruction[0] != InterInstruction.InvIst &&
                C.W.Instruction[0] != InterInstruction.RefIst &&
                C.W.Instruction[0] != InterInstruction.SplatIst &&
                C.W.Instruction[0] != InterInstruction.ValIst &&
                C.W.Instruction[0] != InterInstruction.LabelIst)
            {
                E = Inode.Error(C, "instruction cannot be referenced", null);
                return;
            }
        }
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E) =>
        E = New(IBM, ilp.IndentLevel, eloc);

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P) => Writers.WriteLiteral(OUT, "reference");

    public static bool NodeIsRefTo(InterTree I, InterTreeNode? P, uint seekBip)
    {
        var reffed = false;
        while (Inode.Is(P, InterInstruction.ReferenceIst))
        {
            P = InterTree.FirstChild(P);
            reffed = true;
        }
        if (Inode.Is(P, InterInstruction.InvIst) && InvInstruction.Method(P) == InvInstruction.PrimitiveInvmeth)
        {
            var prim = InvInstruction.Primitive(P);
            var bip = Building.Primitives.ToBip(I, prim);
            if (bip == seekBip && reffed) return true;
        }
        return false;
    }
}
