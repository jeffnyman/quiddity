// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Typename Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The typename construct (upstream's <c>TypenameInstruction::</c>).</summary>
public static class TypenameInstruction
{
    public const int DefnTypenameIfld = Inode.DataIfld + 0;
    public const int EnumRangeTypenameIfld = Inode.DataIfld + 1;
    public const int NoInstancesTypenameIfld = Inode.DataIfld + 2;
    public const int SuperTypenameIfld = Inode.DataIfld + 3;
    public const int PermListTypenameIfld = Inode.DataIfld + 4;
    public const int PlistTypenameIfld = Inode.DataIfld + 5;
    public const int ConstructorTypenameIfld = Inode.DataIfld + 6;
    public const int OperandsTypenameIfld = Inode.DataIfld + 7;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.TypenameIst, "typename");
        InterInstruction.DefinesSymbolInFields(IC, DefnTypenameIfld, -1);
        InterInstruction.SpecifySyntax(IC, "typename IDENTIFIER TOKEN TOKENS");
        InterInstruction.DataExtentAtLeast(IC, 7);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? typenameS, uint constructor,
        InterSymbol? superS, int arity, IReadOnlyList<uint>? operands, uint level, InterErrorLocation? eloc)
    {
        uint superSid = 0;
        if (superS is not null) superSid = InterSymbolsTable.IdAtBookmark(IBM, superS);
        var pack = InterBookmark.Package(IBM);
        var warehouse = InterBookmark.Warehouse(IBM);
        var P = Inode.NewWith7DataFields(IBM, InterInstruction.TypenameIst,
            InterSymbolsTable.IdAtBookmark(IBM, typenameS),
            0,
            0,
            superSid,
            InterWarehouse.CreateNodeList(warehouse, pack),
            InterWarehouse.CreateNodeList(warehouse, pack),
            constructor,
            eloc, level);
        if (arity > 0)
        {
            Inode.ExtendInstructionBy(P, (uint)arity);
            for (var i = 0; i < arity; i++)
                P.W.Instruction[OperandsTypenameIfld + i] = operands![i];
        }
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E)
    {
        P.W.Instruction[PermListTypenameIfld] = grid[P.W.Instruction[PermListTypenameIfld]];
        P.W.Instruction[PlistTypenameIfld] = grid[P.W.Instruction[PlistTypenameIfld]];
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        var typenameS = Typename(P);
        if (P.W.Instruction[EnumRangeTypenameIfld] > 0 &&
            !InterTypes.IsEnumerated(InterTypes.FromTypeName(typenameS)))
        {
            E = Inode.Error(P, "spurious extent in non-enumeration", null);
            return;
        }
        if (P.W.Instruction[SuperTypenameIfld] != 0)
        {
            E = VerifyingInter.SidField(owner, P, SuperTypenameIfld, InterInstruction.TypenameIst);
            if (E is not null) return;
            var superS = Super(typenameS);
            if (!InterTypes.IsEnumerated(InterTypes.FromTypeName(superS)))
            {
                E = Inode.Error(P, "subtype of nonenumerated type", null);
                return;
            }
        }
        E = VerifyingInter.NodeListField(owner, P, PermListTypenameIfld);
        if (E is not null) return;
        E = VerifyingInter.NodeListField(owner, P, PlistTypenameIfld);
        if (E is not null) return;
        E = VerifyingInter.ConstructorField(P, ConstructorTypenameIfld);
        if (E is not null) return;
        var type = InterTypes.FromConstructorCode(Constructor(typenameS));
        var arity = P.W.Extent - OperandsTypenameIfld;
        for (var i = 0; i < arity; i++)
        {
            E = VerifyingInter.TidField(owner, P, OperandsTypenameIfld + i);
            if (E is not null) return;
        }
        if (!InterTypes.ArityIsPossible(type, arity))
        {
            var err = Str.New();
            P.Tree.Module.Foundation.WriteTo(err, "typename definition has arity %d, which is impossible for ", arity);
            InterTypes.WriteType(err, type);
            E = Inode.Error(P, err, null);
        }
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var typenameText = ilp.Mr.Exp[0];
        var operatorText = ilp.Mr.Exp[1];
        var defnText = ilp.Mr.Exp[2];
        var symb = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), typenameText, out E);
        if (E is not null) return;

        var parsedDescription = new InterSemisimpleTypeDescription();
        InterTypes.InitialiseIsstd(parsedDescription);
        InterSymbol? superS = null;

        if (Str.Eq(operatorText, Str.Literal("<=")))
        {
            superS = TextualInter.FindSymbol(IBM, eloc, defnText, InterInstruction.TypenameIst, out E);
            if (E is null && !InterTypes.IsEnumerated(InterTypes.FromTypeName(superS)))
            {
                E = InterErrors.Quoted(Str.Literal("not a type which can have subtypes"), defnText, eloc);
                return;
            }
            parsedDescription.ConstructorCode = InterTypes.EnumItconc;
            parsedDescription.OperandTids.Clear();
        }
        else if (Str.Eq(operatorText, Str.Literal("=")))
        {
            E = InterTypes.ParseSemisimple(ilp.Mr.Exp[2], InterBookmark.Scope(IBM), eloc, parsedDescription);
        }
        else
        {
            E = InterErrors.Quoted(Str.Literal("expected '=' or '<='"), operatorText, eloc);
        }

        if (E is null)
            E = New(IBM, symb, parsedDescription.ConstructorCode, superS, parsedDescription.Arity,
                parsedDescription.OperandTids, (uint)ilp.IndentLevel, eloc);
        InterTypes.DisposeOfIsstd(parsedDescription);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var typenameS = Typename(P);
        P.Tree.Module.Foundation.WriteTo(OUT, "typename %S ", InterSymbol.Identifier(typenameS));
        var super = Super(typenameS);
        if (super is not null)
        {
            Writers.WriteLiteral(OUT, "<= ");
            TextualInter.WriteSymbolFrom(OUT, P, SuperTypenameIfld);
        }
        else
        {
            Writers.WriteLiteral(OUT, "= ");
            InterTypes.WriteTypenameDefinition(OUT, typenameS!);
        }
    }

    public static InterSymbol? Typename(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.TypenameIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, DefnTypenameIfld);
    }

    public static InterSymbol? Super(InterSymbol? typenameS)
    {
        if (typenameS is null) return null;
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(D, SuperTypenameIfld);
    }

    public static InterNodeList? PermissionsList(InterSymbol? typenameS)
    {
        if (typenameS is null) return null;
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return null;
        return Inode.IdToFrameList(D, D.W.Instruction[PermListTypenameIfld]);
    }

    public static InterNodeList? PropertiesList(InterSymbol? typenameS)
    {
        if (typenameS is null) return null;
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return null;
        return Inode.IdToFrameList(D, D.W.Instruction[PlistTypenameIfld]);
    }

    public static uint Constructor(InterSymbol? typenameS)
    {
        if (typenameS is null) return InterTypes.UncheckedItconc;
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return InterTypes.UncheckedItconc;
        return D.W.Instruction[ConstructorTypenameIfld];
    }

    public static int Arity(InterSymbol? typenameS)
    {
        if (typenameS is null) return 0;
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return 0;
        return D.W.Extent - OperandsTypenameIfld;
    }

    public static InterType OperandType(InterSymbol? typenameS, int i)
    {
        if (typenameS is null) return InterTypes.Unchecked();
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return InterTypes.Unchecked();
        if (i >= D.W.Extent - OperandsTypenameIfld) return InterTypes.Unchecked();
        var TID = D.W.Instruction[OperandsTypenameIfld + i];
        var T = InterPackage.ScopeOf(D);
        return InterTypes.FromTid(T, TID);
    }

    public static uint NextEnumeratedValue(InterSymbol? typenameS)
    {
        if (typenameS is null) return 0;
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return 0;
        return ++D.W.Instruction[EnumRangeTypenameIfld];
    }

    public static void NewInstance(InterSymbol? typenameS, InterSymbol? instName)
    {
        if (typenameS is null) return;
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return;
        D.W.Instruction[NoInstancesTypenameIfld]++;
        var S = Super(typenameS);
        if (S is not null) NewInstance(S, instName);
    }

    public static int InstanceCount(InterSymbol? typenameS)
    {
        if (typenameS is null) return 0;
        var D = InterSymbol.Definition(typenameS);
        if (D is null) return 0;
        return unchecked((int)D.W.Instruction[NoInstancesTypenameIfld]);
    }

    public static bool Is(InterSymbol? typenameS)
    {
        if (typenameS is null) return false;
        var D = InterSymbol.Definition(typenameS);
        return Inode.Is(D, InterInstruction.TypenameIst);
    }

    public static bool IsA(InterSymbol? typename1S, InterSymbol? typename2S)
    {
        var type1 = InterTypes.FromTypeName(typename1S);
        var type2 = InterTypes.FromTypeName(typename2S);
        if (InterTypes.IsUnchecked(type1) || InterTypes.IsUnchecked(type2)) return true;
        while (typename1S is not null)
        {
            if (typename1S == typename2S) return true;
            typename1S = Super(typename1S);
        }
        return false;
    }
}
