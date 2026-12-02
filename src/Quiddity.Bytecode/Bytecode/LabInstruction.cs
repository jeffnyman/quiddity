// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Lab Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The lab construct (upstream's <c>LabInstruction::</c>).</summary>
public static class LabInstruction
{
    public const int LabelLabIfld = Inode.DataIfld + 0;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.LabIst, "lab");
        InterInstruction.SpecifySyntax(IC, "lab .IDENTIFIER");
        InterInstruction.DataExtentAlways(IC, 1);
        InterInstruction.AllowInDepthRange(IC, 1, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        IC.Read = Read;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? label, uint level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith1DataField(IBM, InterInstruction.LabIst,
            InterSymbolsTable.IdAtBookmark(IBM, label), eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        var label = LabelSymbol(P);
        if (!InterSymbol.IsLabel(label)) E = Inode.Error(P, "no such label", null);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var labelName = ilp.Mr.Exp[0];
        var labelS = InterSymbolsTable.SymbolFromName(InterBookmark.Scope(IBM), labelName);
        if (labelS is null)
        {
            labelS = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), labelName, out E);
            if (E is not null) return;
            InterSymbol.MakeLabel(labelS!);
        }
        if (!InterSymbol.IsLabel(labelS))
        {
            E = InterErrors.Plain(Str.Literal("not a label"), eloc);
            return;
        }
        E = New(IBM, labelS, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P) =>
        P.Tree.Module.Foundation.WriteTo(OUT, "lab %S", InterSymbol.Identifier(LabelSymbol(P)));

    public static InterSymbol? LabelSymbol(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.LabIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, LabelLabIfld);
    }
}
