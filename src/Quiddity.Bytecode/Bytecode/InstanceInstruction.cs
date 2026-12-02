// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Instance Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The instance construct (upstream's <c>InstanceInstruction::</c>).</summary>
public static class InstanceInstruction
{
    public const int DefnInstIfld = Inode.DataIfld + 0;
    public const int TypeInstIfld = Inode.DataIfld + 1;
    public const int Val1InstIfld = Inode.DataIfld + 2;
    public const int Val2InstIfld = Inode.DataIfld + 3;
    public const int PropListInstIfld = Inode.DataIfld + 4;
    public const int PermListInstIfld = Inode.DataIfld + 5;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.InstanceIst, "instance");
        InterInstruction.DefinesSymbolInFields(IC, DefnInstIfld, TypeInstIfld);
        InterInstruction.SpecifySyntax(IC, "instance TOKEN TOKENS");
        InterInstruction.DataExtentAlways(IC, 6);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Xref = Xref;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? S, InterSymbol? typenameS, InterPair val,
        uint level, InterErrorLocation? eloc)
    {
        var warehouse = InterBookmark.Warehouse(IBM);
        var pack = InterBookmark.Package(IBM);
        var P = Inode.NewWith6DataFields(IBM, InterInstruction.InstanceIst,
            InterSymbolsTable.IdAtBookmark(IBM, S),
            InterSymbolsTable.IdAtBookmark(IBM, typenameS),
            InterValuePairs.ToWord1(val),
            InterValuePairs.ToWord2(val),
            InterWarehouse.CreateNodeList(warehouse, pack),
            InterWarehouse.CreateNodeList(warehouse, pack),
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E)
    {
        P.W.Instruction[PropListInstIfld] = grid[P.W.Instruction[PropListInstIfld]];
        P.W.Instruction[PermListInstIfld] = grid[P.W.Instruction[PermListInstIfld]];
        InterValuePairs.Set(P, Val1InstIfld,
            InterValuePairs.Transpose(InterValuePairs.Get(P, Val1InstIfld), grid, gridExtent, ref E));
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.SidField(owner, P, TypeInstIfld, InterInstruction.TypenameIst);
        if (E is not null) return;
        E = VerifyingInter.NodeListField(owner, P, PropListInstIfld);
        if (E is not null) return;
        E = VerifyingInter.NodeListField(owner, P, PermListInstIfld);
    }

    private static void Xref(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E)
    {
        var typenameS = InterSymbolsTable.SymbolFromIdAtNode(P, TypeInstIfld);
        var instType = InterTypes.FromTypeName(typenameS);
        if (InterTypes.IsEnumerated(instType))
        {
            if (InterValuePairs.IsUndef(InterValuePairs.Get(P, Val1InstIfld)))
                InterValuePairs.Set(P, Val1InstIfld,
                    InterValuePairs.Number(TypenameInstruction.NextEnumeratedValue(typenameS)));
        }
        else
        {
            E = Inode.Error(P, "not a kind which has instances", null);
            return;
        }
        var owner = Inode.GetPackage(P);
        E = VerifyingInter.DataPairFields(owner, P, Val1InstIfld, instType);
        if (E is not null) return;

        var instanceS = Instance(P);
        TypenameInstruction.NewInstance(typenameS, instanceS);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var typeText = ilp.Mr.Exp[0];
        TextStream? instanceText = ilp.Mr.Exp[1];

        var instType = InterTypes.Unchecked();
        // Parse the type of the instance
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, typeText, "%((%c+)%)"))
                instType = InterTypes.ParseSimple(InterBookmark.Scope(IBM), eloc, mr.Exp[0], out E);
            mr.DisposeOf();
            if (E is not null) return;
        }

        InterSymbol? instanceS;
        var val = InterValuePairs.Undef();
        // Parse the name and value of the instance
        {
            TextStream? valueText = null;
            var mr = new MatchResults();
            if (Regexp.Match(mr, instanceText, "(%i+) = (%c+)"))
            {
                instanceText = mr.Exp[0];
                valueText = mr.Exp[1];
            }
            instanceS = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), instanceText, out E);
            if (E is null && Str.Len(valueText) > 0)
                E = TextualInter.ParsePair(ilp.Line, eloc, IBM, InterTypes.Unchecked(), valueText!, out val);
            mr.DisposeOf();
            if (E is not null) return;
        }

        E = New(IBM, instanceS, InterTypes.TypeName(instType), val, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var instanceS = Instance(P);
        Writers.WriteLiteral(OUT, "instance (");
        TextualInter.WriteSymbolFrom(OUT, P, TypeInstIfld);
        P.Tree.Module.Foundation.WriteTo(OUT, ") %S = ", InterSymbol.Identifier(instanceS));
        TextualInter.WritePair(OUT, P, InterValuePairs.Get(P, Val1InstIfld));
    }

    public static InterSymbol? Instance(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.InstanceIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, DefnInstIfld);
    }

    public static bool Is(InterSymbol? instanceS)
    {
        if (instanceS is null) return false;
        var D = InterSymbol.Definition(instanceS);
        return Inode.Is(D, InterInstruction.InstanceIst);
    }

    public static InterSymbol? Typename(InterSymbol? instanceS) =>
        InterTypes.TypeName(InterTypes.OfSymbol(instanceS));

    public static InterPair EnumeratedValue(InterSymbol? instanceS)
    {
        if (instanceS is null) return InterValuePairs.Undef();
        var D = InterSymbol.Definition(instanceS);
        if (D is null) return InterValuePairs.Undef();
        return InterValuePairs.Get(D, Val1InstIfld);
    }

    public static InterNodeList? PermissionsList(InterSymbol? instanceS)
    {
        if (instanceS is null) return null;
        var D = InterSymbol.Definition(instanceS);
        if (D is null) return null;
        return Inode.IdToFrameList(D, D.W.Instruction[PermListInstIfld]);
    }

    public static InterNodeList? PropertiesList(InterSymbol? instanceS)
    {
        if (instanceS is null) return null;
        var D = InterSymbol.Definition(instanceS);
        if (D is null) return null;
        return Inode.IdToFrameList(D, D.W.Instruction[PropListInstIfld]);
    }
}
