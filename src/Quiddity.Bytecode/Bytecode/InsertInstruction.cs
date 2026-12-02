// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Insert Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The insert construct (upstream's <c>InsertInstruction::</c>).</summary>
public static class InsertInstruction
{
    public const int TextInsertIfld = Inode.DataIfld + 0;
    public const int ReplacingInsertIfld = Inode.DataIfld + 1;
    public const int ProvenancefileInsertIfld = Inode.DataIfld + 2;
    public const int ProvenancelineInsertIfld = Inode.DataIfld + 3;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.InsertIst, "insert");
        InterInstruction.SpecifySyntax(IC, "insert TEXT TEXT TEXT NUMBER");
        InterInstruction.DataExtentAlways(IC, 4);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, TextStream? text, TextStream? replacing,
        Filename? file, uint lineNumber, uint level, InterErrorLocation? eloc)
    {
        var f = InterBookmark.Tree(IBM)!.Module.Foundation;
        var fileAsText = Str.New();
        if (file is not null) f.WriteTo(fileAsText, "%f", file);
        var warehouse = InterBookmark.Warehouse(IBM);
        var pack = InterBookmark.Package(IBM);
        var ID = InterWarehouse.CreateText(warehouse, pack);
        Str.Copy(InterWarehouse.GetText(warehouse, ID), text);
        var RID = InterWarehouse.CreateText(warehouse, pack);
        Str.Copy(InterWarehouse.GetText(warehouse, RID), replacing);
        var FID = InterWarehouse.CreateText(warehouse, pack);
        Str.Copy(InterWarehouse.GetText(warehouse, FID), fileAsText);
        var P = Inode.NewWith4DataFields(IBM, InterInstruction.InsertIst, ID, RID, FID, lineNumber, eloc, level);
        var E = VerifyingInter.Instruction(pack, P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E) =>
        P.W.Instruction[TextInsertIfld] = grid[P.W.Instruction[TextInsertIfld]];

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TextField(owner, P, TextInsertIfld);
        if (E is not null) return;
        E = VerifyingInter.TextField(owner, P, ReplacingInsertIfld);
        if (E is not null) return;
        E = VerifyingInter.TextField(owner, P, ProvenancefileInsertIfld);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var rq = ilp.Mr.Exp[0];
        var repq = ilp.Mr.Exp[1];
        var fn = ilp.Mr.Exp[2];
        var lc = ilp.Mr.Exp[3];
        var raw = Str.New();
        var replacing = Str.New();
        var fileAsText = Str.New();
        E = TextualInter.ParseLiteralText(raw, rq, 0, Str.Len(rq), eloc);
        if (E is null) E = TextualInter.ParseLiteralText(replacing, repq, 0, Str.Len(repq), eloc);
        if (E is null) E = TextualInter.ParseLiteralText(fileAsText, fn, 0, Str.Len(fn), eloc);
        if (E is null)
        {
            Filename? F = null;
            if (Str.Len(fileAsText) > 0) F = Filenames.FromText(fileAsText);
            uint lineNumber = 0;
            if (Str.Len(lc) > 0) lineNumber = unchecked((uint)Str.Atoi(lc, 0));
            E = New(IBM, raw, replacing, F, lineNumber, (uint)ilp.IndentLevel, eloc);
        }
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var insertion = Insertion(P);
        var replacing = Replacing(P);
        Writers.WriteLiteral(OUT, "insert ");
        TextualInter.WriteText(OUT, insertion);
        Writers.WriteLiteral(OUT, " ");
        TextualInter.WriteText(OUT, replacing);
        Writers.WriteLiteral(OUT, " ");
        global::Quiddity.Bytecode.Provenance.Write(P.Tree.Module.Foundation, OUT, Provenance(P));
    }

    public static TextStream? Insertion(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.InsertIst)) return null;
        return Inode.IdToText(P, P.W.Instruction[TextInsertIfld]);
    }

    public static TextStream? Replacing(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.InsertIst)) return null;
        return Inode.IdToText(P, P.W.Instruction[ReplacingInsertIfld]);
    }

    public static TextProvenance Provenance(InterTreeNode? P)
    {
        if (P is null) return global::Quiddity.Bytecode.Provenance.Nowhere();
        if (Inode.Isnt(P, InterInstruction.InsertIst)) return global::Quiddity.Bytecode.Provenance.Nowhere();
        return global::Quiddity.Bytecode.Provenance.AtFileAndLine(
            Inode.IdToText(P, P.W.Instruction[ProvenancefileInsertIfld]),
            unchecked((int)P.W.Instruction[ProvenancelineInsertIfld]));
    }
}
