// Ported from Inform 7, inter/bytecode-module: Chapter 3/Verifying Inter.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>Checking that instructions are well formed (upstream's <c>VerifyingInter::</c>).</summary>
public static class VerifyingInter
{
    public static InterErrorMessage? Instruction(InterPackage? owner, InterTreeNode P)
    {
        if (Inode.GetVflag(P)) return null;
        Inode.SetVflag(P);
        var E = InterInstruction.GetConstruct(P, out var IC);
        if (E is not null) return E;
        var f = P.Tree.Module.Foundation;

        if (P.W.Extent < IC!.MinExtent || P.W.Extent > IC.MaxExtent)
        {
            var msg = Str.New();
            f.WriteTo(msg, "%S instruction has extent %d words, which is not between %d and %d",
                IC.ConstructName, P.W.Extent, IC.MinExtent, IC.MaxExtent);
            return Inode.Error(P, msg, null);
        }

        if (IC.SymbolDefnField >= 0)
        {
            if (P.W.Extent < IC.SymbolDefnField) return Inode.Error(P, "extent wrong", null);
            var T = InterPackage.Scope(owner);
            var SID = P.W.Instruction[IC.SymbolDefnField];
            var S = InterSymbolsTable.SymbolFromIdNotFollowing(T, SID);
            if (IC.ConstructId == InterInstruction.LocalIst || IC.ConstructId == InterInstruction.LabelIst)
            {
                if (T is null) return Inode.Error(P, "no symbols table in function", null);
                if (S is null) E = Inode.Error(P, "no symbol for local variable ID", null);
                else if (!InterSymbol.IsDefined(S)) InterSymbol.Define(S, P);
                else E = Inode.Error(P, "duplicated local symbol", InterSymbol.Identifier(S));
            }
            else
            {
                // As upstream, the symbol was looked up before falling back to the
                // global scope, so a definition with no owning package finds none.
                if (S is null) E = Inode.Error(P, "no symbol for global definition ID", null);
                else if (Wiring.IsWired(S))
                {
                    var CE = Wiring.CableEnd(S)!;
                    P.Tree.Module.Log("This is $6 but $3 ~~> $3 in $6\n",
                        InterPackage.Container(P), S, CE, InterPackage.Container(CE.DefinitionNode));
                    E = Inode.Error(P, "symbol defined outside its native scope", InterSymbol.Identifier(S));
                }
                else if (InterSymbol.MiscButUndefined(S)) InterSymbol.Define(S, P);
                else E = Inode.Error(P, "duplicated symbol", InterSymbol.Identifier(S));
            }
            if (E is not null) return E;
        }

        return InterInstruction.Verify(owner, IC, P);
    }

    public static InterErrorMessage? SidField(InterPackage? owner, InterTreeNode P, int field, uint construct) =>
        Sid(owner, P, P.W.Instruction[field], construct);

    public static InterErrorMessage? Sid(InterPackage? owner, InterTreeNode P, uint SID, uint construct)
    {
        var T = InterPackage.Scope(owner) ?? Inode.Globals(P);
        var S = InterSymbolsTable.SymbolFromId(T, SID);
        if (S is null) return Inode.Error(P, "no symbol for SID (case 3)", null);
        var D = InterSymbol.Definition(S);
        if (InterSymbol.DefinedElsewhere(S)) return null;
        if (InterSymbol.MiscButUndefined(S)) return null;
        if (construct != InterInstruction.InvalidIst && D is not null && Inode.Isnt(D, construct))
        {
            var err = Str.New();
            P.Tree.Module.Foundation.WriteTo(err, "symbol has type %d not %d: ", Inode.GetConstructId(D), construct);
            InterSymbolsTable.WriteSymbolUrl(err, S);
            return Inode.Error(P, err, InterSymbol.Identifier(S));
        }
        return null;
    }

    public static InterErrorMessage? GsidField(InterTreeNode P, int field, uint construct)
    {
        var GSID = P.W.Instruction[field];
        var S = InterSymbolsTable.SymbolFromId(Inode.Globals(P), GSID);
        if (S is null) return Inode.Error(P, "no global symbol for GSID", null);
        var D = InterSymbol.Definition(S);
        if (InterSymbol.DefinedElsewhere(S)) return null;
        if (InterSymbol.MiscButUndefined(S)) return null;
        if (D is null) return Inode.Error(P, "undefined global symbol", InterSymbol.Identifier(S));
        if (Inode.Isnt(D, construct) && !InterSymbol.DefinedElsewhere(S) && !InterSymbol.MiscButUndefined(S))
            return Inode.Error(P, "global symbol of wrong type", InterSymbol.Identifier(S));
        return null;
    }

    public static InterErrorMessage? PoidField(InterPackage? owner, InterTreeNode P, int field)
    {
        var POID = P.W.Instruction[field];
        var T = InterPackage.Scope(owner) ?? Inode.Globals(P);
        var S = InterSymbolsTable.SymbolFromId(T, POID);
        if (S is null) return Inode.Error(P, "no symbol for property-owner ID", null);
        var D = InterSymbol.Definition(S);
        if (InterSymbol.DefinedElsewhere(S)) return null;
        if (InterSymbol.MiscButUndefined(S)) return null;
        if (D is null) return Inode.Error(P, "undefined property-owner symbol", InterSymbol.Identifier(S));
        if (Inode.Isnt(D, InterInstruction.TypenameIst) && !InterSymbol.DefinedElsewhere(S) &&
            Inode.Isnt(D, InterInstruction.InstanceIst) && !InterSymbol.MiscButUndefined(S))
            return Inode.Error(P, "property-owner symbol of wrong type", InterSymbol.Identifier(S));
        return null;
    }

    public static InterErrorMessage? ConstructorField(InterTreeNode P, int field)
    {
        var ID = P.W.Instruction[field];
        if (!InterTypes.IsValidConstructorCode(ID)) return Inode.Error(P, "unknown type constructor", null);
        return null;
    }

    public static InterErrorMessage? TidField(InterPackage? owner, InterTreeNode P, int field)
    {
        var TID = P.W.Instruction[field];
        if (TID == 0) return null;
        if (InterTypes.IsValidConstructorCode(TID)) return null;
        return Sid(owner, P, TID, InterInstruction.TypenameIst);
    }

    public static InterErrorMessage? TextField(InterPackage? owner, InterTreeNode P, int field) =>
        ResourceField(P, field, InterWarehouse.TextIrsrc, "not a valid text ID");

    public static InterErrorMessage? NodeListField(InterPackage? owner, InterTreeNode P, int field) =>
        ResourceField(P, field, InterWarehouse.NodeListIrsrc, "not a valid node list ID");

    public static InterErrorMessage? SymbolsTableField(InterPackage? owner, InterTreeNode P, int field) =>
        ResourceField(P, field, InterWarehouse.SymbolsTableIrsrc, "not a valid symbols table ID");

    public static InterErrorMessage? PackageField(InterPackage? owner, InterTreeNode P, int field) =>
        ResourceField(P, field, InterWarehouse.PackageRefIrsrc, "not a valid package ID");

    private static InterErrorMessage? ResourceField(InterTreeNode P, int field, uint wanted, string error)
    {
        var ID = P.W.Instruction[field];
        var W = InterTree.Warehouse(Inode.Tree(P)!);
        if (InterWarehouse.KnownTypeCode(W, ID) == wanted) return null;
        return Inode.Error(P, error, null);
    }

    public static InterErrorMessage? DataPairFields(InterPackage? owner, InterTreeNode P, int firstField, InterType type) =>
        InterValuePairs.Verify(owner, P, InterValuePairs.Get(P, firstField), type);
}
