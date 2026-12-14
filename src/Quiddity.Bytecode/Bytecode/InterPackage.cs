// Ported from Inform 7, inter/bytecode-module: Chapter 2/Packages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// A package in an Inter tree (upstream's <c>inter_package</c>), together with
/// upstream's <c>InterPackage::</c> functions. Packages are created through the
/// foundation registry because upstream loops over all of them.
/// </summary>
public sealed class InterPackage : Allocated
{
    public const int RootPackageFlag = 1;
    public const int FunctionBodyPackageFlag = 2;
    public const int LinkagePackageFlag = 4;
    public const int PersistentPackageFlags = 255;
    public const int UsedPackageFlag = 256;
    public const int MarkPackageFlag = 512;

    /// <summary>Upstream's <c>MAX_URL_SYMBOL_NAME_DEPTH</c>.</summary>
    public const int MaxUrlSymbolNameDepth = 512;

    public BytecodeModule Module { get; private set; } = null!;
    public InterTreeNode PackageHead { get; internal set; } = null!;
    public InterSymbolsTable? PackageScope { get; internal set; }

    /// <summary>A bitmap of the <c>*PackageFlag</c> bits.</summary>
    public int PackageFlags { get; internal set; }

    /// <summary>The ID of this package within the warehouse.</summary>
    public uint ResourceId { get; internal set; }

    public static InterPackage New(InterTree I, uint n)
    {
        var pack = I.Module.Foundation.Memory.Create<InterPackage>();
        pack.Module = I.Module;
        pack.PackageHead = null!;
        pack.PackageScope = null;
        pack.PackageFlags = 0;
        pack.ResourceId = n;
        return pack;
    }

    public static uint WarehouseId(InterPackage? pack) => pack?.ResourceId ?? 0;

    public static InterTreeNode? Head(InterPackage? pack)
    {
        if (pack is null) return null;
        if (IsARootPackage(pack)) return null;
        return pack.PackageHead;
    }

    public static InterTree? Tree(InterPackage? pack) => pack?.PackageHead.Tree;

    public static InterPackage? Parent(InterPackage? pack)
    {
        if (pack is not null)
        {
            if (IsARootPackage(pack)) return null;
            var D = Head(pack);
            var P = InterTree.Parent(D);
            if (P is null) return null;
            return PackageInstruction.AtThisHead(P);
        }
        return null;
    }

    public static int Baseline(InterPackage? P)
    {
        if (P is null) return 0;
        if (IsARootPackage(P)) return 0;
        return Inode.GetLevel(Head(P));
    }

    public static TextStream? Name(InterPackage? pack)
    {
        if (pack is not null)
        {
            var S = PackageInstruction.NameSymbol(pack);
            if (S is not null) return InterSymbol.Identifier(S);
        }
        return null;
    }

    public static InterSymbol? Type(InterPackage? pack)
    {
        if (pack is null) return null;
        var D = pack.PackageHead;
        return PackageInstruction.GetTypeOf(Inode.Tree(D)!, D);
    }

    public static void SetScope(InterPackage? P, InterSymbolsTable? T)
    {
        if (P is null) InternalErrorException.Raise("null package", "inter/bytecode-module/Chapter 2/Packages.w", 154);
        P!.PackageScope = T;
        if (T is not null) T.OwningPackage = P;
    }

    public static InterSymbolsTable? Scope(InterPackage? pack) => pack?.PackageScope;

    public static InterSymbol? FindSymbolSlowly(InterPackage? P, TextStream? S)
    {
        var found = InterSymbolsTable.SymbolFromName(Scope(P), S);
        if (found is not null) return found;
        var D = Head(P);
        foreach (var C in InterTree.Children(D))
        {
            if (Inode.Is(C, InterInstruction.PackageIst))
            {
                var Q = PackageInstruction.AtThisHead(C);
                found = FindSymbolSlowly(Q, S);
                if (found is not null) return found;
            }
        }
        return null;
    }

    public static InterPackage? Container(InterTreeNode? P)
    {
        if (P is null) return null;
        var pack = Inode.GetPackage(P);
        if (IsARootPackage(pack)) return null;
        return pack;
    }

    public static InterSymbolsTable? ScopeOf(InterTreeNode? P)
    {
        var pack = Container(P);
        if (pack is not null) return pack.PackageScope;
        return Inode.Globals(P);
    }

    // ------------------------------------------------------------------------
    // Flags

    public static bool GetFlag(InterPackage? P, int f)
    {
        if (P is null) InternalErrorException.Raise("no package", "inter/bytecode-module/Chapter 2/Packages.w", 220);
        return (P!.PackageFlags & f) != 0;
    }

    public static void SetFlag(InterPackage? P, int f)
    {
        if (P is null) InternalErrorException.Raise("no package", "inter/bytecode-module/Chapter 2/Packages.w", 225);
        P!.PackageFlags |= f;
    }

    public static void ClearFlag(InterPackage? P, int f)
    {
        if (P is null) InternalErrorException.Raise("no package", "inter/bytecode-module/Chapter 2/Packages.w", 230);
        if ((P!.PackageFlags & f) != 0) P.PackageFlags -= f;
    }

    public static int GetPersistentFlags(InterPackage? P)
    {
        if (P is null) InternalErrorException.Raise("no package", "inter/bytecode-module/Chapter 2/Packages.w", 239);
        return P!.PackageFlags & PersistentPackageFlags;
    }

    public static void SetPersistentFlags(InterPackage? P, int x)
    {
        if (P is null) InternalErrorException.Raise("no package", "inter/bytecode-module/Chapter 2/Packages.w", 244);
        P!.PackageFlags = (P.PackageFlags & ~PersistentPackageFlags) | (x & PersistentPackageFlags);
    }

    public static bool IsARootPackage(InterPackage? pack) => pack is not null && (pack.PackageFlags & RootPackageFlag) != 0;

    public static void MarkAsARootPackage(InterPackage? pack)
    {
        if (pack is not null) pack.PackageFlags |= RootPackageFlag;
    }

    public static bool IsAFunctionBody(InterPackage? pack) => pack is not null && (pack.PackageFlags & FunctionBodyPackageFlag) != 0;

    public static void MarkAsAFunctionBody(InterPackage? pack)
    {
        if (pack is not null) pack.PackageFlags |= FunctionBodyPackageFlag;
    }

    public static bool IsALinkagePackage(InterPackage? pack) => pack is not null && (pack.PackageFlags & LinkagePackageFlag) != 0;

    public static void MarkAsALinkagePackage(InterPackage? pack)
    {
        if (pack is not null) pack.PackageFlags |= LinkagePackageFlag;
    }

    /// <summary>Clears the mark flag on every package in every tree.</summary>
    public static void UnmarkAll(BytecodeModule m)
    {
        foreach (var pack in m.Foundation.Memory.LoopOver<InterPackage>())
            ClearFlag(pack, MarkPackageFlag);
    }

    // ------------------------------------------------------------------------
    // URLs

    public static void WriteUrl(TextStream? OUT, InterPackage? P)
    {
        if (P is null)
        {
            Writers.WriteLiteral(OUT, "<none>");
            return;
        }
        var f = P.Module.Foundation;
        var chain = new List<InterPackage>();
        while (P is not null)
        {
            if (chain.Count >= MaxUrlSymbolNameDepth) InternalErrorException.Raise("package nesting too deep", "inter/bytecode-module/Chapter 2/Packages.w", 314);
            chain.Add(P);
            P = Parent(P);
        }
        for (var i = chain.Count - 1; i >= 0; i--) f.WriteTo(OUT, "/%S", Name(chain[i]));
    }

    /// <summary>The <c>$6</c> logger.</summary>
    public static void Log(TextStream OUT, InterPackage? pack) => WriteUrl(OUT, pack);

    public static InterPackage? FromName(InterPackage? P, TextStream? name)
    {
        if (P is null) return null;
        if (P == P.PackageHead.Tree.RootPackage)
        {
            if (Str.Eq(name, Str.Literal("main")))
                return LargeScale.MainPackageIfItExists(P.PackageHead.Tree);
        }
        else
        {
            var S = InterSymbolsTable.SymbolFromNameNotFollowing(P.PackageScope, name);
            if (S is not null) return PackageInstruction.AtThisHead(S.DefinitionNode);
        }
        return null;
    }

    public static InterPackage? FromUrl(InterTree I, TextStream? S)
    {
        if (Str.GetFirstChar(S) == '/')
        {
            InterPackage? atP = I.RootPackage;
            var C = Str.New();
            for (var i = 0; i < Str.Len(S); i++)
            {
                var c = Str.GetAt(S, i);
                if (c == '/')
                {
                    if (Str.Len(C) > 0)
                    {
                        atP = FromName(atP, C);
                        if (atP is null) return null;
                    }
                    Str.Clear(C);
                }
                else Streams.PutC(c, C);
            }
            return FromName(atP, C);
        }
        return FromName(I.RootPackage, S);
    }
}
