// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Package Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The package construct (upstream's <c>PackageInstruction::</c>).</summary>
public static class PackageInstruction
{
    public const int DefnPackageIfld = Inode.DataIfld + 0;
    public const int TypePackageIfld = Inode.DataIfld + 1;
    public const int PtypePackageIfld = Inode.DataIfld + 2;
    public const int SymbolsPackageIfld = Inode.DataIfld + 3;
    public const int PidPackageIfld = Inode.DataIfld + 4;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.PackageIst, "package");
        InterInstruction.DefinesSymbolInFields(IC, DefnPackageIfld, TypePackageIfld);
        InterInstruction.SpecifySyntax(IC, "package TOKENS _IDENTIFIER");
        InterInstruction.DataExtentAlways(IC, 5);
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        InterInstruction.Permit(IC, InterInstruction.CanHaveChildrenIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
        IC.VerifyChildren = VerifyChildren;
    }

    public static InterErrorMessage? New(InterBookmark IBM, TextStream? name, InterType type, bool uniquely,
        InterSymbol? ptypeName, uint level, InterErrorLocation? eloc, out InterPackage? created)
    {
        if (uniquely)
        {
            var mutableName = Str.New();
            var f = InterBookmark.Tree(IBM)!.Module.Foundation;
            f.WriteTo(mutableName, "%S", name);
            int N = 1, A = 0;
            while (InterPackage.FromName(InterBookmark.Package(IBM), mutableName) is not null)
            {
                var tail = Str.New();
                f.WriteTo(tail, "_%d", N++);
                if (A > 0) Str.Truncate(mutableName, Str.Len(mutableName) - A);
                A = Str.Len(tail);
                f.WriteTo(mutableName, "%S", tail);
                Str.Truncate(mutableName, 31);
            }
            return NewInner(IBM, mutableName, type, ptypeName, level, eloc, out created);
        }
        return NewInner(IBM, name, type, ptypeName, level, eloc, out created);
    }

    public static InterErrorMessage? NewInner(InterBookmark IBM, TextStream? nameText, InterType type,
        InterSymbol? ptypeName, uint level, InterErrorLocation? eloc, out InterPackage? created)
    {
        created = null;
        var I = InterBookmark.Tree(IBM)!;
        var m = I.Module;
        var warehouse = InterBookmark.Warehouse(IBM);
        var STID = InterWarehouse.CreateSymbolsTable(warehouse);
        var packageName = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), nameText, out var E);
        if (E is not null) return E;
        var P = Inode.NewWith5DataFields(IBM, InterInstruction.PackageIst,
            InterSymbolsTable.IdAtBookmark(IBM, packageName),
            InterTypes.ToTidAt(IBM, type),
            InterSymbolsTable.IdFromSymbol(I, null, ptypeName),
            STID,
            0,
            eloc, level);
        var PID = InterWarehouse.CreatePackage(warehouse, I);
        var pack = InterWarehouse.GetPackage(warehouse, PID)!;
        pack.PackageHead = P;
        P.W.Instruction[PidPackageIfld] = PID;
        InterPackage.SetScope(pack, InterWarehouse.GetSymbolsTable(warehouse, STID));
        InterWarehouse.SetSymbolsTableOwner(warehouse, STID, pack);

        E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);

        LargeScale.NotePackageName(I, pack, nameText);
        if (Str.Eq(InterSymbol.Identifier(ptypeName), Str.Literal("_code"))) InterPackage.MarkAsAFunctionBody(pack);
        if (Str.Eq(InterSymbol.Identifier(ptypeName), Str.Literal("_linkage"))) InterPackage.MarkAsALinkagePackage(pack);

        created = pack;
        m.LogIf(m.InterSymbolsDA, "Package $6 at IBM $5\n", pack, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E)
    {
        P.W.Instruction[PidPackageIfld] = grid[P.W.Instruction[PidPackageIfld]];
        P.W.Instruction[SymbolsPackageIfld] = grid[P.W.Instruction[SymbolsPackageIfld]];
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.SidField(owner, P, DefnPackageIfld, InterInstruction.PackageIst);
        if (E is not null) return;
        E = VerifyingInter.TidField(owner, P, TypePackageIfld);
        if (E is not null) return;
        E = VerifyingInter.GsidField(P, PtypePackageIfld, InterInstruction.PackagetypeIst);
        if (E is not null) return;
        E = VerifyingInter.SymbolsTableField(owner, P, SymbolsPackageIfld);
        if (E is not null) return;
        E = VerifyingInter.PackageField(owner, P, PidPackageIfld);
        if (E is not null) return;

        var pack = Inode.IdToPackage(P, P.W.Instruction[PidPackageIfld]);
        if (pack is not null) pack.PackageHead = P;
        else InternalErrorException.Raise("no package in PID field", "inter/bytecode-module/Chapter 4/The Package Construct.w", 134);
    }

    private static void VerifyChildren(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E)
    {
        if (InterPackage.IsAFunctionBody(AtThisHead(P)))
        {
            foreach (var C in InterTree.Children(P))
            {
                if (C.W.Instruction[0] != InterInstruction.LabelIst &&
                    C.W.Instruction[0] != InterInstruction.LocalIst &&
                    C.W.Instruction[0] != InterInstruction.CodeIst &&
                    C.W.Instruction[0] != InterInstruction.CommentIst)
                {
                    E = Inode.Error(C, "instruction not permitted at the top level", null);
                    return;
                }
            }
        }
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var ptypeName = LargeScale.PackageType(InterBookmark.Tree(IBM)!, ilp.Mr.Exp[1]);
        var type = InterTypes.Unchecked();
        var identifier = ilp.Mr.Exp[0];
        var mr = new MatchResults();
        if (Regexp.Match(mr, identifier, "%((%c+)%) (%c+)"))
        {
            type = InterTypes.ParseSimple(InterBookmark.Scope(IBM), eloc, mr.Exp[0], out E);
            identifier = mr.Exp[1];
        }
        if (E is null)
        {
            E = New(IBM, identifier, type, false, ptypeName, (uint)ilp.IndentLevel, eloc, out var pack);
            if (E is null) InterBookmark.MoveIntoPackage(IBM, pack);
        }
        mr.DisposeOf();
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var f = P.Tree.Module.Foundation;
        var pack = AtThisHead(P);
        var ptypeName = InterSymbolsTable.GlobalSymbolFromIdAtNode(P, PtypePackageIfld);
        Writers.WriteLiteral(OUT, "package ");
        TextualInter.WriteOptionalTypeMarker(OUT, P, TypePackageIfld);
        f.WriteTo(OUT, "%S %S", InterPackage.Name(pack), InterSymbol.Identifier(ptypeName));
    }

    public static InterErrorMessage? WritePlugsAndSockets(TextStream? OUT, InterTreeNode P)
    {
        var pack = AtThisHead(P);
        if (pack is not null)
        {
            var locals = InterPackage.Scope(pack);
            var L = Inode.GetLevel(P) + 1;
            foreach (var S in InterSymbolsTable.Symbols(locals))
                if (InterSymbol.IsPlug(S))
                {
                    PlugInstruction.WriteDeclaration(OUT, S, L);
                    Streams.PutC('\n', OUT);
                }
            foreach (var S in InterSymbolsTable.Symbols(locals))
                if (InterSymbol.IsSocket(S))
                {
                    PlugInstruction.WriteDeclaration(OUT, S, L);
                    Streams.PutC('\n', OUT);
                }
        }
        return null;
    }

    public static bool Is(InterSymbol? packageName)
    {
        if (packageName is null) return false;
        var D = InterSymbol.Definition(packageName);
        if (D is null) return false;
        return !Inode.Isnt(D, InterInstruction.PackageIst);
    }

    public static bool IsFunction(InterSymbol? packageName)
    {
        if (packageName is null) return false;
        var D = InterSymbol.Definition(packageName);
        return InterPackage.IsAFunctionBody(AtThisHead(D));
    }

    public static InterPackage? Which(InterSymbol? packageName)
    {
        if (packageName is null) return null;
        var D = InterSymbol.Definition(packageName);
        if (D is null) return null;
        return Inode.IdToPackage(D, D.W.Instruction[PidPackageIfld]);
    }

    public static InterPackage? AtThisHead(InterTreeNode? D)
    {
        if (D is null) return null;
        if (Inode.Isnt(D, InterInstruction.PackageIst)) return null;
        return Inode.IdToPackage(D, D.W.Instruction[PidPackageIfld]);
    }

    public static InterSymbol? NameSymbol(InterPackage? pack)
    {
        if (pack is null) return null;
        var D = pack.PackageHead;
        return InterSymbolsTable.SymbolFromIdAtNode(D, DefnPackageIfld);
    }

    public static InterSymbol? GetTypeOf(InterTree I, InterTreeNode? P)
    {
        if (Inode.Is(P, InterInstruction.PackageIst))
            return InterSymbolsTable.SymbolFromId(InterTree.GlobalScope(I), P!.W.Instruction[PtypePackageIfld]);
        return null;
    }

    public static void SetType(InterTree I, InterTreeNode P, InterSymbol? ptype)
    {
        if (Inode.Is(P, InterInstruction.PackageIst))
            P.W.Instruction[PtypePackageIfld] = InterSymbolsTable.IdFromSymbol(I, null, ptype);
        else InternalErrorException.Raise("wrote primitive to non-primitive invocation", "inter/bytecode-module/Chapter 4/The Package Construct.w", 269);
    }

    public static void SetNameSymbol(InterPackage? pack, InterSymbol S)
    {
        if (pack is null) InternalErrorException.Raise("no package", "inter/bytecode-module/Chapter 4/The Package Construct.w", 273);
        var D = pack!.PackageHead;
        S.DefinitionNode = D;
        var sPack = InterSymbol.Package(S);
        D.W.Instruction[DefnPackageIfld] = InterSymbolsTable.IdFromSymbolNotCreating(InterPackage.Tree(sPack)!, sPack, S);
    }

    public static void SetDataType(InterPackage? pack, InterType type)
    {
        if (pack is null) InternalErrorException.Raise("no package", "inter/bytecode-module/Chapter 4/The Package Construct.w", 282);
        var D = pack!.PackageHead;
        D.W.Instruction[TypePackageIfld] = InterTypes.ToTid(InterPackage.Scope(InterPackage.Parent(pack)), type);
    }
}
