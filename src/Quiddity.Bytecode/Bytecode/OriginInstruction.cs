// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Origin Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The origin construct (upstream's <c>OriginInstruction::</c>).</summary>
public static class OriginInstruction
{
    public const int DefnOriginIfld = Inode.DataIfld + 0;
    public const int FilenameOriginIfld = Inode.DataIfld + 1;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.OriginIst, "origin");
        InterInstruction.DefinesSymbolInFields(IC, DefnOriginIfld, -1);
        InterInstruction.SpecifySyntax(IC, "origin @IDENTIFIER TEXT");
        InterInstruction.DataExtentAtLeast(IC, 2);
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? origName, TextStream? file, uint level,
        InterErrorLocation? eloc)
    {
        var F = Inode.NewWith2DataFields(IBM, InterInstruction.OriginIst,
            InterSymbolsTable.IdAtBookmark(IBM, origName),
            InterWarehouse.CreateTextAt(IBM, file),
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), F);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(F, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E) =>
        P.W.Instruction[FilenameOriginIfld] = grid[P.W.Instruction[FilenameOriginIfld]];

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TextField(owner, P, FilenameOriginIfld);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var origName = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), ilp.Mr.Exp[0], out E);
        if (E is not null) return;
        E = New(IBM, origName, ilp.Mr.Exp[1], (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var origName = InterSymbolsTable.SymbolFromIdAtNode(P, DefnOriginIfld);
        P.Tree.Module.Foundation.WriteTo(OUT, "origin @%S", InterSymbol.Identifier(origName));
        Writers.WriteLiteral(OUT, " ");
        TextualInter.WriteText(OUT, Filename(P));
    }

    public static TextStream? Filename(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.OriginIst)) return null;
        return Inode.IdToText(P, P.W.Instruction[FilenameOriginIfld]);
    }
}
