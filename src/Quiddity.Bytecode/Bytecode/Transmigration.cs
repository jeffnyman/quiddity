// Ported from Inform 7, inter/bytecode-module: Chapter 2/Transmigration.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>A symbol's cached equivalent during a transmigration (upstream's <c>transmigration_data</c>, held by value).</summary>
public struct TransmigrationData
{
    public int ValidOnWhichTransmigration;
    public InterSymbol? CachedEquivalent;
}

/// <summary>Moving a package from one tree to another (upstream's <c>Transmigration::</c>).</summary>
public static class Transmigration
{
    private sealed class TransmigrationDetails
    {
        public InterPackage Migrant = null!;
        public InterTree OriginTree = null!;
        public InterTree DestinationTree = null!;
        public InterPackage? Origin;
        public InterPackage Destination = null!;
        public InterBookmark DeletionPoint = null!;
        public InterBookmark InsertionPoint = null!;
        public InterBookmark PrimitivesPoint = null!;
        public InterBookmark PtypesPoint = null!;
    }

    public static void Move(InterPackage migrant, InterPackage destination, bool tidyOrigin)
    {
        var P = migrant;
        while (P is not null) P = InterPackage.Parent(P)!;

        var det = new TransmigrationDetails
        {
            Migrant = migrant,
            Origin = InterPackage.Parent(migrant),
            Destination = destination,
            OriginTree = InterPackage.Tree(migrant)!,
            DestinationTree = InterPackage.Tree(destination)!,
            DeletionPoint = InterBookmark.AfterThisNode(migrant.PackageHead),
            InsertionPoint = InterBookmark.AtEndOfThisPackage(destination),
        };
        InterTreeNode? prims = null;
        foreach (var F in InterTree.Children(destination.PackageHead.Tree.RootNode))
            if (Inode.Is(F, InterInstruction.PrimitiveIst)) prims = F;
        if (prims is null) InternalErrorException.Raise("destination has no primitives", "inter/bytecode-module/Chapter 2/Transmigration.w", 87);
        det.PrimitivesPoint = InterBookmark.AfterThisNode(prims);
        InterTreeNode? ptypes = null;
        foreach (var F in InterTree.Children(destination.PackageHead.Tree.RootNode))
            if (Inode.Is(F, InterInstruction.PackagetypeIst)) ptypes = F;
        if (ptypes is null) InternalErrorException.Raise("destination has no package types", "inter/bytecode-module/Chapter 2/Transmigration.w", 93);
        det.PtypesPoint = InterBookmark.AfterThisNode(ptypes);

        Comment(det.DeletionPoint, InterPackage.Baseline(migrant), Str.Literal("Transmigration removed"), InterPackage.Name(migrant));
        Comment(det.InsertionPoint, InterPackage.Baseline(destination) + 1, Str.Literal("Transmigration inserted"), InterPackage.Name(migrant));

        var migrantName = Str.Duplicate(InterPackage.Name(migrant));
        var OS = InterSymbolsTable.SymbolFromNameNotFollowing(InterPackage.Parent(migrant)!.PackageScope, migrantName);
        if (OS is not null) InterSymbolsTable.RemoveSymbol(OS);

        NodePlacement.MoveToMovingBookmark(migrant.PackageHead, det.InsertionPoint);
        migrant.PackageHead.Tree = det.DestinationTree;
        migrant.PackageHead.Package = destination;

        var NS = InterSymbolsTable.SymbolFromNameCreating(destination.PackageScope, migrantName);
        PackageInstruction.SetNameSymbol(migrant, NS);

        if (InterPackage.Container(migrant.PackageHead) != destination)
            InternalErrorException.Raise("transmigration did not take the migrant to the right place", "inter/bytecode-module/Chapter 2/Transmigration.w", 134);
        var S = PackageInstruction.NameSymbol(migrant);
        if (NS != S) InternalErrorException.Raise("transmigration of head node and symbol failed", "inter/bytecode-module/Chapter 2/Transmigration.w", 136);

        InterTree.Traverse(det.DestinationTree, CorrectMigrant, det, migrant, 0);
        if (tidyOrigin)
            InterTree.Traverse(det.OriginTree, CorrectOrigin, det, null, 0);

        var m = det.OriginTree.Module;
        var originConnectors = LargeScale.ConnectorsPackageIfItExists(det.OriginTree);
        if (originConnectors is not null)
        {
            var T = InterPackage.Scope(originConnectors);
            foreach (var socketSymbol in InterSymbolsTable.Symbols(T))
            {
                if (!InterSymbol.IsSocket(socketSymbol)) continue;
                var target = Wiring.CableEnd(socketSymbol)!;
                if (!SymbolAnnotation.GetB(target, SymbolAnnotation.PrivateIann) &&
                    InterSymbol.DefinedInside(target, migrant))
                {
                    var identifier = Str.New();
                    m.Foundation.WriteTo(identifier, "%S", InterSymbol.Identifier(socketSymbol));
                    m.LogIf(m.InterConnectorsDA, "Origin offers socket $3 ~~> $3 in migrant\n", socketSymbol, target);
                    var equivalent = Wiring.FindSocket(det.DestinationTree, identifier);
                    if (equivalent is not null)
                    {
                        var eTarget = Wiring.CableEnd(equivalent)!;
                        if (!InterSymbol.IsDefined(eTarget))
                        {
                            m.LogIf(m.InterConnectorsDA, "Co-opted undefined socket $3 ~~> $3\n", equivalent, eTarget);
                            Wiring.WireTo(equivalent, target);
                            Wiring.WireTo(eTarget, target);
                        }
                        else
                        {
                            m.LogIf(m.InterConnectorsDA,
                                "There is already a socket %S ~~> $3\nWe use this rather than continue with %S ~~> $3\n",
                                identifier, eTarget, identifier, target);
                        }
                    }
                    else
                    {
                        Wiring.Socket(det.DestinationTree, identifier, socketSymbol);
                    }
                }
            }
        }
    }

    private static void Comment(InterBookmark IBM, int level, TextStream action, TextStream? content)
    {
        var C = Str.New();
        InterBookmark.Tree(IBM)!.Module.Foundation.WriteTo(C, "%S %S here", action, content);
        CommentInstruction.New(IBM, C, null, (uint)level);
    }

    private static void CorrectMigrant(InterTree I, InterTreeNode P, object? state)
    {
        var det = (TransmigrationDetails)state!;
        if (Inode.Is(P, InterInstruction.ProvenanceIst))
            ProvenanceInstruction.Migrate(P, det.DestinationTree);
        var primitive = InvInstruction.Primitive(P);
        P.Tree = I;
        if (primitive is not null)
        {
            var equivalentPrimitive = KnownEquivalent(primitive);
            if (equivalentPrimitive is null)
            {
                equivalentPrimitive = InterSymbolsTable.SymbolFromName(
                    InterTree.GlobalScope(det.DestinationTree), InterSymbol.Identifier(primitive));
                if (equivalentPrimitive is null)
                {
                    equivalentPrimitive = InterSymbolsTable.SymbolFromNameCreating(
                        InterTree.GlobalScope(det.DestinationTree), InterSymbol.Identifier(primitive));
                    var oldD = primitive.DefinitionNode!;
                    var D = Inode.NewWith2DataFields(det.PrimitivesPoint, InterInstruction.PrimitiveIst,
                        InterSymbolsTable.IdFromSymbol(det.DestinationTree, null, equivalentPrimitive),
                        oldD.W.Instruction[PrimitiveInstruction.BipPrimIfld],
                        null, 0);
                    for (var i = PrimitiveInstruction.SignaturePrimIfld; i < oldD.W.Extent; i++)
                    {
                        Inode.ExtendInstructionBy(D, 1);
                        D.W.Instruction[i] = oldD.W.Instruction[i];
                    }
                    var E = VerifyingInter.Instruction(InterBookmark.Package(det.PrimitivesPoint), D);
                    if (E is not null)
                    {
                        InterErrors.Issue(I.Module, E);
                        equivalentPrimitive = null;
                    }
                    else NodePlacement.MoveToMovingBookmark(D, det.PrimitivesPoint);
                }
                LearnEquivalent(primitive, equivalentPrimitive);
            }
            if (equivalentPrimitive is not null)
                InvInstruction.WritePrimitive(det.DestinationTree, P, equivalentPrimitive);
        }
        if (Inode.Is(P, InterInstruction.PackageIst))
        {
            var pack = PackageInstruction.AtThisHead(P)!;
            if (InterPackage.IsALinkagePackage(pack))
                InternalErrorException.Raise("tried to transmigrate /main, /main/connectors or /", "inter/bytecode-module/Chapter 2/Transmigration.w", 297);

            var originalPtype = PackageInstruction.GetTypeOf(det.OriginTree, P)!;
            var equivalentPtype = KnownEquivalent(originalPtype);
            if (equivalentPtype is null)
            {
                equivalentPtype = InterSymbolsTable.SymbolFromName(
                    InterTree.GlobalScope(det.DestinationTree), InterSymbol.Identifier(originalPtype));
                if (equivalentPtype is null)
                {
                    equivalentPtype = InterSymbolsTable.SymbolFromNameCreating(
                        InterTree.GlobalScope(det.DestinationTree), InterSymbol.Identifier(originalPtype));
                    var D = Inode.NewWith1DataField(det.PtypesPoint, InterInstruction.PackagetypeIst,
                        InterSymbolsTable.IdFromSymbol(det.DestinationTree, null, equivalentPtype), null, 0);
                    var E = VerifyingInter.Instruction(InterBookmark.Package(det.PtypesPoint), D);
                    if (E is not null)
                    {
                        InterErrors.Issue(I.Module, E);
                        equivalentPtype = null;
                    }
                    else NodePlacement.MoveToMovingBookmark(D, det.PtypesPoint);
                }
                LearnEquivalent(originalPtype, equivalentPtype);
            }
            PackageInstruction.SetType(det.DestinationTree, P, equivalentPtype);

            var T = InterPackage.Scope(pack);
            if (T is null) InternalErrorException.Raise("package with no symbols", "inter/bytecode-module/Chapter 2/Transmigration.w", 336);
            foreach (var S in InterSymbolsTable.Symbols(T))
            {
                if (!Wiring.IsWired(S)) continue;
                var target = Wiring.CableEnd(S)!;
                var targetPackage = InterSymbol.Package(target);
                if (targetPackage == LargeScale.ArchitecturePackage(InterPackage.Tree(targetPackage)!))
                {
                    var equivalent = KnownEquivalent(target);
                    if (equivalent is null)
                    {
                        equivalent = LargeScale.FindArchitecturalSymbol(det.DestinationTree, InterSymbol.Identifier(target));
                        LearnEquivalent(target, equivalent);
                    }
                    Wiring.WireTo(S, equivalent);
                }
                else if (InterSymbol.IsPlug(target))
                {
                    var equivalent = KnownEquivalent(target);
                    if (equivalent is null)
                    {
                        var N = Wiring.WiredToName(target);
                        equivalent = Wiring.Plug(det.DestinationTree, N);
                        LearnEquivalent(target, equivalent);
                    }
                    Wiring.WireTo(S, equivalent);
                }
                else if (!InterSymbol.DefinedInside(S, det.Migrant))
                {
                    var equivalent = KnownEquivalent(target);
                    if (equivalent is null)
                    {
                        equivalent = Wiring.Plug(det.DestinationTree, InterSymbol.Identifier(target));
                        LearnEquivalent(target, equivalent);
                    }
                    Wiring.WireTo(S, equivalent);
                }
            }
        }
    }

    private static void CorrectOrigin(InterTree I, InterTreeNode P, object? state)
    {
        var det = (TransmigrationDetails)state!;
        if (!Inode.Is(P, InterInstruction.PackageIst)) return;
        var pack = PackageInstruction.AtThisHead(P);
        if (InterPackage.IsALinkagePackage(pack)) return;
        var T = InterPackage.Scope(pack);
        foreach (var S in InterSymbolsTable.Symbols(T))
        {
            if (!Wiring.IsWired(S)) continue;
            var target = Wiring.CableEnd(S)!;
            if (InterSymbol.DefinedInside(target, det.Migrant))
            {
                var equivalent = KnownEquivalent(target);
                if (equivalent is null)
                {
                    equivalent = Wiring.Plug(det.OriginTree, InterSymbol.Identifier(S));
                    LearnEquivalent(target, equivalent);
                }
                Wiring.WireTo(S, equivalent);
            }
        }
    }

    public static TransmigrationData NewTransmigrationData(InterSymbol S) => new() { ValidOnWhichTransmigration = 0, CachedEquivalent = null };

    public static void BeginCacheSession(BytecodeModule m) => ++m.CurrentTransmigrationCount;

    public static void LearnEquivalent(InterSymbol S, InterSymbol? V)
    {
        S.TransmigrationInfo.CachedEquivalent = V;
        S.TransmigrationInfo.ValidOnWhichTransmigration = S.OwningTable.Module.CurrentTransmigrationCount;
    }

    public static InterSymbol? KnownEquivalent(InterSymbol S) =>
        S.TransmigrationInfo.ValidOnWhichTransmigration == S.OwningTable.Module.CurrentTransmigrationCount
            ? S.TransmigrationInfo.CachedEquivalent
            : null;
}
