// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Comment Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The comment construct (upstream's <c>CommentInstruction::</c>).</summary>
public static class CommentInstruction
{
    public const int TextCommentIfld = Inode.DataIfld + 0;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.CommentIst, "comment");
        InterInstruction.SpecifySyntax(IC, "#ANY");
        InterInstruction.DataExtentAlways(IC, 1);
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Read = Read;
        IC.Write = Write;
        InterInstruction.AllowInDepthRange(IC, 0, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
    }

    public static InterErrorMessage? New(InterBookmark IBM, TextStream? commentary, InterErrorLocation? eloc, uint level)
    {
        var P = Inode.NewWith1DataField(IBM, InterInstruction.CommentIst,
            InterWarehouse.CreateTextAt(IBM, commentary), eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E) =>
        P.W.Instruction[TextCommentIfld] = grid[P.W.Instruction[TextCommentIfld]];

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TextField(owner, P, TextCommentIfld);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var commentary = ilp.Mr.Exp[0];
        E = New(IBM, commentary, eloc, (uint)ilp.IndentLevel);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var S = Inode.IdToText(P, P.W.Instruction[TextCommentIfld]);
        if (Str.Len(S) > 0) P.Tree.Module.Foundation.WriteTo(OUT, "#%S", S);
    }
}
