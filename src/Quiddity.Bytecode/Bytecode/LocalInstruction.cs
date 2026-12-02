// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Local Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The local construct (upstream's <c>LocalInstruction::</c>).</summary>
public static class LocalInstruction
{
    public const int DefnLocalIfld = Inode.DataIfld + 0;
    public const int TypeLocalIfld = Inode.DataIfld + 1;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.LocalIst, "local");
        InterInstruction.DefinesSymbolInFields(IC, DefnLocalIfld, TypeLocalIfld);
        InterInstruction.SpecifySyntax(IC, "local TOKENS");
        InterInstruction.DataExtentAlways(IC, 2);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        IC.Read = Read;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? variableS, InterType varType, uint level,
        InterErrorLocation? eloc)
    {
        var P = Inode.NewWith2DataFields(IBM, InterInstruction.LocalIst,
            InterSymbolsTable.IdAtBookmark(IBM, variableS),
            InterTypes.ToTidAt(IBM, varType),
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E) =>
        E = VerifyingInter.TidField(owner, P, TypeLocalIfld);

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        TextStream? typeText = null, nameText = ilp.Mr.Exp[0];
        InterSymbol? variableS = null;
        var mr = new MatchResults();
        if (Regexp.Match(mr, nameText, "%((%c+)%) (%c+)"))
        {
            typeText = mr.Exp[0];
            nameText = mr.Exp[1];
        }
        var T = InterBookmark.Scope(IBM);
        var varType = InterTypes.ParseSimple(T, eloc, typeText, out E);
        if (E is null) variableS = TextualInter.NewSymbol(eloc, T, nameText, out E);
        mr.DisposeOf();
        if (E is not null) return;

        InterSymbol.MakeLocal(variableS!);
        SymbolAnnotation.CopySetToSymbol(ilp.Set, variableS!);

        E = New(IBM, variableS, varType, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        Writers.WriteLiteral(OUT, "local ");
        TextualInter.WriteOptionalTypeMarker(OUT, P, TypeLocalIfld);
        P.Tree.Module.Foundation.WriteTo(OUT, "%S", InterSymbol.Identifier(Variable(P)));
    }

    public static InterSymbol? Variable(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.LocalIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, DefnLocalIfld);
    }
}
