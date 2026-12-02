// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Permission Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The permission construct (upstream's <c>PermissionInstruction::</c>).</summary>
public static class PermissionInstruction
{
    public const int PropPermIfld = Inode.DataIfld + 0;
    public const int OwnerPermIfld = Inode.DataIfld + 1;
    public const int StoragePermIfld = Inode.DataIfld + 2;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.PermissionIst, "permission");
        InterInstruction.SpecifySyntax(IC, "permission for IDENTIFIER to have IDENTIFIER OPTIONALIDENTIFIER");
        InterInstruction.DataExtentAlways(IC, 3);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        IC.Read = Read;
        IC.Verify = Verify;
        IC.Xref = Xref;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? propS, InterSymbol? ownerS,
        InterSymbol? storageS, uint level, InterErrorLocation? eloc)
    {
        uint SID = 0;
        if (storageS is not null) SID = InterSymbolsTable.IdAtBookmark(IBM, storageS);
        var P = Inode.NewWith3DataFields(IBM, InterInstruction.PermissionIst,
            InterSymbolsTable.IdAtBookmark(IBM, propS),
            InterSymbolsTable.IdAtBookmark(IBM, ownerS),
            SID,
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.SidField(owner, P, PropPermIfld, InterInstruction.PropertyIst);
        if (E is not null) return;
        E = VerifyingInter.PoidField(owner, P, OwnerPermIfld);
        if (E is not null) return;
        if (P.W.Instruction[StoragePermIfld] != 0)
            E = VerifyingInter.SidField(owner, P, StoragePermIfld, InterInstruction.ConstantIst);
    }

    private static void Xref(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E)
    {
        var propS = InterSymbolsTable.SymbolFromIdAtNode(P, PropPermIfld);
        var ownerS = InterSymbolsTable.SymbolFromIdAtNode(P, OwnerPermIfld);

        InterNodeList? FL;
        if (TypenameInstruction.Is(ownerS))
        {
            if (!InterTypes.IsEnumerated(InterTypes.FromTypeName(ownerS)))
            {
                E = Inode.Error(P, "property permission for non-enumerated kind", null);
                return;
            }
            FL = TypenameInstruction.PermissionsList(ownerS);
        }
        else if (InstanceInstruction.Is(ownerS))
        {
            FL = InstanceInstruction.PermissionsList(ownerS);
        }
        else
        {
            E = Inode.Error(P, "property permission for impossible owner", null);
            return;
        }
        if (FL is null)
        {
            E = Inode.Error(P, "property permission for owner without list", null);
            return;
        }
        foreach (var X in InterNodeList.Nodes(FL))
            if (InterSymbolsTable.SymbolFromIdAtNode(X, PropPermIfld) == propS)
            {
                E = Inode.Error(P, "duplicate permission", InterSymbol.Identifier(propS));
                return;
            }
        InterNodeList.Add(FL, P);

        FL = Inode.IdToFrameList(P, PropertyInstruction.PermissionsList(propS));
        if (FL is null)
        {
            E = Inode.Error(P, "property permission for property without list", null);
            return;
        }
        InterNodeList.Add(FL, P);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var ownerName = ilp.Mr.Exp[0];
        var propName = ilp.Mr.Exp[1];
        var storageName = ilp.Mr.Exp[2];

        var propS = TextualInter.FindSymbol(IBM, eloc, propName, InterInstruction.PropertyIst, out E);
        if (E is not null) return;
        var ownerS = PropertyValueInstruction.ParseOwner(eloc, InterBookmark.Scope(IBM), ownerName, out E);
        if (E is not null) return;
        InterSymbol? store = null;
        if (Str.Len(storageName) > 0)
        {
            store = TextualInter.FindSymbol(IBM, eloc, storageName, InterInstruction.ConstantIst, out E);
            if (E is not null) return;
        }

        E = New(IBM, propS, ownerS, store, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        Writers.WriteLiteral(OUT, "permission for ");
        TextualInter.WriteSymbolFrom(OUT, P, OwnerPermIfld);
        Writers.WriteLiteral(OUT, " to have ");
        TextualInter.WriteSymbolFrom(OUT, P, PropPermIfld);
        if (Storage(P) is not null)
        {
            Writers.WriteLiteral(OUT, " ");
            TextualInter.WriteSymbolFrom(OUT, P, StoragePermIfld);
        }
    }

    public static InterSymbol? Property(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PermissionIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, PropPermIfld);
    }

    public static InterSymbol? Owner(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PermissionIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, OwnerPermIfld);
    }

    public static InterSymbol? Storage(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PermissionIst)) return null;
        if (P.W.Instruction[StoragePermIfld] == 0) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, StoragePermIfld);
    }
}
