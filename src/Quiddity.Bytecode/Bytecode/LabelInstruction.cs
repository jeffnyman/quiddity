// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Label Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The label construct (upstream's <c>LabelInstruction::</c>).</summary>
public static class LabelInstruction
{
    public const int DefnLabelIfld = Inode.DataIfld + 0;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.LabelIst, "label");
        InterInstruction.DefinesSymbolInFields(IC, DefnLabelIfld, -1);
        InterInstruction.SpecifySyntax(IC, ".IDENTIFIER");
        InterInstruction.DataExtentAlways(IC, 1);
        InterInstruction.AllowInDepthRange(IC, 0, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        InterInstruction.Permit(IC, InterInstruction.CanHaveChildrenIcup);
        IC.Read = Read;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? labName, uint level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith1DataField(IBM, InterInstruction.LabelIst,
            InterSymbolsTable.IdAtBookmark(IBM, labName), eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        var labName = LabelSymbol(P);
        if (!InterSymbol.IsLabel(labName))
            E = Inode.Error(P, "not a label", labName is not null ? InterSymbol.Identifier(labName) : null);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var labelName = ilp.Mr.Exp[0];
        var labelS = InterSymbolsTable.SymbolFromName(InterBookmark.Scope(IBM), labelName);
        if (labelS is null)
        {
            labelS = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), labelName, out E);
            if (E is not null) return;
        }
        else if (InterSymbol.IsDefined(labelS))
        {
            E = InterErrors.Plain(Str.Literal("label_s defined in function once already"), eloc);
            return;
        }
        InterSymbol.MakeLabel(labelS!);
        E = New(IBM, labelS, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P) =>
        P.Tree.Module.Foundation.WriteTo(OUT, "%S", InterSymbol.Identifier(LabelSymbol(P)));

    public static InterSymbol? LabelSymbol(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.LabelIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, DefnLabelIfld);
    }
}
