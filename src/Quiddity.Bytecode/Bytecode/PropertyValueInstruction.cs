// Ported from Inform 7, inter/bytecode-module: Chapter 4/The PropertyValue Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The propertyvalue construct (upstream's <c>PropertyValueInstruction::</c>).</summary>
public static class PropertyValueInstruction
{
    public const int PropPvalIfld = Inode.DataIfld + 0;
    public const int OwnerPvalIfld = Inode.DataIfld + 1;
    public const int Val1PvalIfld = Inode.DataIfld + 2;
    public const int Val2PvalIfld = Inode.DataIfld + 3;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.PropertyvalueIst, "propertyvalue");
        InterInstruction.SpecifySyntax(IC, "propertyvalue IDENTIFIER of IDENTIFIER = TOKENS");
        InterInstruction.DataExtentAlways(IC, 4);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Xref = Xref;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? propS, InterSymbol? ownerS, InterPair val,
        uint level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith4DataFields(IBM, InterInstruction.PropertyvalueIst,
            InterSymbolsTable.IdAtBookmark(IBM, propS),
            InterSymbolsTable.IdAtBookmark(IBM, ownerS),
            InterValuePairs.ToWord1(val),
            InterValuePairs.ToWord2(val),
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E) =>
        InterValuePairs.Set(P, Val1PvalIfld,
            InterValuePairs.Transpose(InterValuePairs.Get(P, Val1PvalIfld), grid, gridExtent, ref E));

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.SidField(owner, P, PropPvalIfld, InterInstruction.PropertyIst);
        if (E is not null) return;
        E = VerifyingInter.PoidField(owner, P, OwnerPvalIfld);
    }

    private static void Xref(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E)
    {
        var propS = Property(P);
        var owner = Inode.GetPackage(P);
        E = VerifyingInter.DataPairFields(owner, P, Val1PvalIfld, InterTypes.Unchecked());
        if (E is not null) return;
        var ownerS = Owner(P);

        if (!Permitted(ownerS, propS))
        {
            var err = Str.New();
            P.Tree.Module.Foundation.WriteTo(err, "no permission for '%S' to have this property",
                InterSymbol.Identifier(ownerS));
            E = Inode.Error(P, err, InterSymbol.Identifier(propS));
            return;
        }

        InterNodeList? FL;
        if (TypenameInstruction.Is(ownerS)) FL = TypenameInstruction.PropertiesList(ownerS);
        else FL = InstanceInstruction.PropertiesList(ownerS);
        foreach (var X in InterNodeList.Nodes(FL))
            if (Property(X) == propS)
            {
                E = Inode.Error(P, "duplicate property value", null);
                return;
            }

        InterNodeList.Add(FL, P);
    }

    public static bool Permitted(InterSymbol? owner, InterSymbol? propS)
    {
        if (InstanceInstruction.Is(owner))
        {
            var FL = InstanceInstruction.PermissionsList(owner);
            foreach (var X in InterNodeList.Nodes(FL))
                if (PermissionInstruction.Property(X) == propS)
                    return true;
            owner = InstanceInstruction.Typename(owner);
        }
        while (owner is not null)
        {
            var FL = TypenameInstruction.PermissionsList(owner);
            if (FL is null) InternalErrorException.Raise("no permissions list", "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w", 106);
            foreach (var X in InterNodeList.Nodes(FL))
                if (PermissionInstruction.Property(X) == propS)
                    return true;
            owner = TypenameInstruction.Super(owner);
        }
        return false;
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        TextStream? propName = ilp.Mr.Exp[0], ownerName = ilp.Mr.Exp[1];
        var propS = TextualInter.FindSymbol(IBM, eloc, propName, InterInstruction.PropertyIst, out E);
        if (E is not null) return;
        var ownerS = ParseOwner(eloc, InterBookmark.Scope(IBM), ownerName, out E);
        if (E is not null) return;

        var valType = InterTypes.OfSymbol(propS);
        E = TextualInter.ParsePair(ilp.Line, eloc, IBM, valType, ilp.Mr.Exp[2]!, out var val);
        if (E is not null) return;

        E = New(IBM, propS, ownerS, val, (uint)ilp.IndentLevel, eloc);
    }

    public static InterSymbol? ParseOwner(InterErrorLocation? eloc, InterSymbolsTable? T, TextStream? name,
        out InterErrorMessage? E)
    {
        E = null;
        var symb = InterSymbolsTable.SymbolFromName(T, name);
        if (symb is null)
        {
            E = InterErrors.Quoted(Str.Literal("no such symbol"), name, eloc);
            return null;
        }
        var D = InterSymbol.Definition(symb);
        if (D is null)
        {
            E = InterErrors.Quoted(Str.Literal("undefined symbol"), name, eloc);
            return null;
        }
        if (Inode.Isnt(D, InterInstruction.TypenameIst) && Inode.Isnt(D, InterInstruction.InstanceIst))
        {
            E = InterErrors.Quoted(Str.Literal("owner not an instance or enumerated type"), name, eloc);
            return null;
        }
        return symb;
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        Writers.WriteLiteral(OUT, "propertyvalue ");
        TextualInter.WriteSymbolFrom(OUT, P, PropPvalIfld);
        Writers.WriteLiteral(OUT, " of ");
        TextualInter.WriteSymbolFrom(OUT, P, OwnerPvalIfld);
        Writers.WriteLiteral(OUT, " = ");
        TextualInter.WritePair(OUT, P, Value(P));
    }

    public static InterSymbol? Property(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PropertyvalueIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, PropPvalIfld);
    }

    public static InterSymbol? Owner(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PropertyvalueIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, OwnerPvalIfld);
    }

    public static InterPair Value(InterTreeNode? P)
    {
        if (P is null) return InterValuePairs.Undef();
        if (Inode.Isnt(P, InterInstruction.PropertyvalueIst)) return InterValuePairs.Undef();
        return InterValuePairs.Get(P, Val1PvalIfld);
    }
}
