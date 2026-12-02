// Ported from Inform 7, inter/bytecode-module: Chapter 4/The PackageType Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The packagetype construct (upstream's <c>PackageTypeInstruction::</c>).</summary>
public static class PackageTypeInstruction
{
    public const int DefnPtypeIfld = Inode.DataIfld + 0;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.PackagetypeIst, "packagetype");
        InterInstruction.DefinesSymbolInFields(IC, DefnPtypeIfld, -1);
        InterInstruction.SpecifySyntax(IC, "packagetype _IDENTIFIER");
        InterInstruction.DataExtentAlways(IC, 1);
        IC.Read = Read;
        IC.Write = Write;
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? ptype, uint level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith1DataField(IBM, InterInstruction.PackagetypeIst,
            InterSymbolsTable.IdAtBookmark(IBM, ptype), eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var ptypeName = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), ilp.Mr.Exp[0], out E);
        if (E is not null) return;
        E = New(IBM, ptypeName, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var ptypeName = InterSymbolsTable.SymbolFromIdAtNode(P, DefnPtypeIfld);
        P.Tree.Module.Foundation.WriteTo(OUT, "packagetype %S", InterSymbol.Identifier(ptypeName));
    }
}
