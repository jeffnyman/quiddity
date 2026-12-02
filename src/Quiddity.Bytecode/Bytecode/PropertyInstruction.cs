// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Property Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The property construct (upstream's <c>PropertyInstruction::</c>).</summary>
public static class PropertyInstruction
{
    public const int DefnPropIfld = Inode.DataIfld + 0;
    public const int TypePropIfld = Inode.DataIfld + 1;
    public const int PermListPropIfld = Inode.DataIfld + 2;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.PropertyIst, "property");
        InterInstruction.DefinesSymbolInFields(IC, DefnPropIfld, TypePropIfld);
        InterInstruction.SpecifySyntax(IC, "property TOKENS");
        InterInstruction.DataExtentAlways(IC, 3);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? propS, InterType propType, uint level,
        InterErrorLocation? eloc)
    {
        var pack = InterBookmark.Package(IBM);
        var warehouse = InterBookmark.Warehouse(IBM);
        var P = Inode.NewWith3DataFields(IBM, InterInstruction.PropertyIst,
            InterSymbolsTable.IdAtBookmark(IBM, propS),
            InterTypes.ToTidAt(IBM, propType),
            InterWarehouse.CreateNodeList(warehouse, pack),
            eloc, level);
        var E = VerifyingInter.Instruction(pack, P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E) =>
        P.W.Instruction[PermListPropIfld] = grid[P.W.Instruction[PermListPropIfld]];

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TidField(owner, P, TypePropIfld);
        if (E is not null) return;
        E = VerifyingInter.NodeListField(owner, P, PermListPropIfld);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        TextStream? typeText = null, nameText = ilp.Mr.Exp[0];
        var mr = new MatchResults();
        if (Regexp.Match(mr, nameText, "%((%c+)%) (%c+)"))
        {
            typeText = mr.Exp[0];
            nameText = mr.Exp[1];
        }
        var scope = InterBookmark.Scope(IBM);
        var propName = TextualInter.NewSymbol(eloc, scope, nameText, out E);
        var propType = InterTypes.Unchecked();
        if (E is null) propType = InterTypes.ParseSimple(scope, eloc, typeText, out E);
        mr.DisposeOf();
        if (E is not null) return;

        SymbolAnnotation.CopySetToSymbol(ilp.Set, propName!);
        E = New(IBM, propName, propType, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var propName = InterSymbolsTable.SymbolFromIdAtNode(P, DefnPropIfld);
        Writers.WriteLiteral(OUT, "property ");
        TextualInter.WriteOptionalTypeMarker(OUT, P, TypePropIfld);
        P.Tree.Module.Foundation.WriteTo(OUT, "%S", InterSymbol.Identifier(propName));
    }

    public static InterSymbol? Property(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PropertyIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, DefnPropIfld);
    }

    public static uint PermissionsList(InterSymbol? propName)
    {
        if (propName is null) return 0;
        var D = InterSymbol.Definition(propName);
        if (D is null) return 0;
        return D.W.Instruction[PermListPropIfld];
    }
}
