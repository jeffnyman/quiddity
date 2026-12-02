// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Code Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The code construct (upstream's <c>CodeInstruction::</c>).</summary>
public static class CodeInstruction
{
    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.CodeIst, "code");
        InterInstruction.SpecifySyntax(IC, "code");
        InterInstruction.DataExtentAlways(IC, 0);
        InterInstruction.AllowInDepthRange(IC, 0, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        InterInstruction.Permit(IC, InterInstruction.CanHaveChildrenIcup);
        IC.Read = Read;
        IC.Write = Write;
        IC.VerifyChildren = VerifyChildren;
    }

    public static InterErrorMessage? New(InterBookmark IBM, int level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith0DataFields(IBM, InterInstruction.CodeIst, eloc, unchecked((uint)level));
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
                C.W.Instruction[0] != InterInstruction.SplatIst &&
                C.W.Instruction[0] != InterInstruction.EvaluationIst &&
                C.W.Instruction[0] != InterInstruction.LabelIst &&
                C.W.Instruction[0] != InterInstruction.ValIst &&
                C.W.Instruction[0] != InterInstruction.CommentIst &&
                C.W.Instruction[0] != InterInstruction.ProvenanceIst &&
                C.W.Instruction[0] != InterInstruction.NopIst)
            {
                E = Inode.Error(C, "only executable matter can be below a code", null);
                return;
            }
        }
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E) =>
        E = New(IBM, ilp.IndentLevel, eloc);

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P) => Writers.WriteLiteral(OUT, "code");
}
