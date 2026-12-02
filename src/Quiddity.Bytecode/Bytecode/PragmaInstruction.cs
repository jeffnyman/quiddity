// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Pragma Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The pragma construct (upstream's <c>PragmaInstruction::</c>).</summary>
public static class PragmaInstruction
{
    public const int TargetPragmaIfld = Inode.DataIfld + 0;
    public const int TextPragmaIfld = Inode.DataIfld + 1;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.PragmaIst, "pragma");
        InterInstruction.SpecifySyntax(IC, "pragma IDENTIFIER TEXT");
        InterInstruction.DataExtentAlways(IC, 2);
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, TextStream? targetName, TextStream? content, uint level,
        InterErrorLocation? eloc)
    {
        var P = Inode.NewWith2DataFields(IBM, InterInstruction.PragmaIst,
            InterWarehouse.CreateTextAt(IBM, targetName),
            InterWarehouse.CreateTextAt(IBM, content),
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E)
    {
        P.W.Instruction[TargetPragmaIfld] = grid[P.W.Instruction[TargetPragmaIfld]];
        P.W.Instruction[TextPragmaIfld] = grid[P.W.Instruction[TextPragmaIfld]];
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TextField(owner, P, TargetPragmaIfld);
        if (E is not null) return;
        E = VerifyingInter.TextField(owner, P, TextPragmaIfld);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var targetName = ilp.Mr.Exp[0];
        var contentToken = ilp.Mr.Exp[1];
        var raw = Str.New();
        E = TextualInter.ParseLiteralText(raw, contentToken, 0, Str.Len(contentToken), eloc);
        if (E is null) E = New(IBM, targetName, raw, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        P.Tree.Module.Foundation.WriteTo(OUT, "pragma %S ", Target(P));
        TextualInter.WriteText(OUT, Content(P));
    }

    public static TextStream? Target(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PragmaIst)) return null;
        return Inode.IdToText(P, P.W.Instruction[TargetPragmaIfld]);
    }

    public static TextStream? Content(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PragmaIst)) return null;
        return Inode.IdToText(P, P.W.Instruction[TextPragmaIfld]);
    }
}
