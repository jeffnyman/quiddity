// Ported from Inform 7, inter/bytecode-module: Chapter 2/The Warehouse.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// The words of one instruction, as a window onto the room of the warehouse which
/// holds them (upstream's <c>inter_ti *instruction</c> pointer).
/// </summary>
public sealed class InstructionWords(uint[] bytecode, int offset)
{
    public uint this[int i]
    {
        get => bytecode[offset + i];
        set => bytecode[offset + i] = value;
    }
}

/// <summary>
/// The space in the warehouse occupied by one instruction (upstream's
/// <c>warehouse_floor_space</c>): a value, copied as upstream copies it.
/// </summary>
public struct WarehouseFloorSpace
{
    public InterWarehouseRoom InRoom;
    public int Index;
    public int Extent;

    /// <summary>The instruction words, which begin after the preframe.</summary>
    public InstructionWords Instruction;
}

/// <summary>
/// One block of bytecode storage (upstream's <c>inter_warehouse_room</c>). Rooms are
/// created through the foundation registry because their allocation IDs are logged.
/// </summary>
public sealed class InterWarehouseRoom : Allocated
{
    public InterWarehouse OwningWarehouse { get; internal set; } = null!;
    public int RoomUsage { get; internal set; }
    public int RoomCapacity { get; internal set; }
    public uint[] Bytecode { get; internal set; } = [];
    public InterWarehouseRoom? NextRoom { get; internal set; }
}

/// <summary>A resource held in the warehouse (upstream's <c>inter_warehouse_resource</c>).</summary>
public struct InterWarehouseResource
{
    /// <summary>A <see cref="TextStream"/>, <see cref="InterSymbolsTable"/>, <see cref="InterNodeList"/> or <see cref="InterPackage"/>, or null.</summary>
    public object? Res;
    public InterPackage? ResourceOwner;
}

/// <summary>
/// Storage for bytecode and for the resources it refers to by ID (upstream's
/// <c>inter_warehouse</c>), together with upstream's <c>InterWarehouse::</c>
/// functions. As upstream, a run has only one warehouse, shared by all trees, so
/// resource IDs are unique across trees.
/// </summary>
public sealed class InterWarehouse : Allocated
{
    public const uint TextIrsrc = 1;
    public const uint SymbolsTableIrsrc = 2;
    public const uint NodeListIrsrc = 3;
    public const uint PackageRefIrsrc = 4;

    public BytecodeModule Module { get; private set; } = null!;
    public InterWarehouseRoom? FirstRoom { get; internal set; }
    public InterWarehouseRoom? LastRoom { get; internal set; }
    public uint NextFreeResourceId { get; internal set; }
    public InterWarehouseResource[] StoredResources { get; internal set; } = [];
    public uint ResourcesCapacity { get; internal set; }

    public static InterWarehouse New(BytecodeModule m)
    {
        if (m.TheOnlyWarehouse is null)
        {
            var warehouse = m.Foundation.Memory.Create<InterWarehouse>();
            warehouse.Module = m;
            warehouse.FirstRoom = null;
            warehouse.LastRoom = null;
            warehouse.NextFreeResourceId = 1;
            warehouse.StoredResources = [];
            warehouse.ResourcesCapacity = 0;
            m.TheOnlyWarehouse = warehouse;
        }
        return m.TheOnlyWarehouse;
    }

    // ------------------------------------------------------------------------
    // Resources

    public static uint CreateResource(InterWarehouse warehouse)
    {
        if (warehouse.NextFreeResourceId >= warehouse.ResourcesCapacity)
        {
            uint newSize = 128;
            while (newSize < 2 * warehouse.ResourcesCapacity) newSize = 2 * newSize;
            warehouse.Module.LogIf(warehouse.Module.InterMemoryDA,
                "Giving warehouse %d resource list of size %d (up from %d)\n",
                warehouse.AllocationId, newSize, warehouse.ResourcesCapacity);
            var storage = new InterWarehouseResource[newSize];
            Array.Copy(warehouse.StoredResources, storage, warehouse.ResourcesCapacity);
            warehouse.StoredResources = storage;
            warehouse.ResourcesCapacity = newSize;
        }
        var n = warehouse.NextFreeResourceId++;
        warehouse.StoredResources[n].Res = null;
        warehouse.StoredResources[n].ResourceOwner = null;
        return n;
    }

    private static uint TypeCodeOf(object? res) => res switch
    {
        TextStream => TextIrsrc,
        InterSymbolsTable => SymbolsTableIrsrc,
        InterNodeList => NodeListIrsrc,
        InterPackage => PackageRefIrsrc,
        _ => 0,
    };

    public static uint ResourceTypeCode(InterWarehouse warehouse, uint n)
    {
        if (n == 0 || n >= warehouse.NextFreeResourceId) InternalErrorException.Raise("bad resource ID", "inter/bytecode-module/Chapter 2/The Warehouse.w", 128);
        return TypeCodeOf(warehouse.StoredResources[n].Res);
    }

    public static uint KnownTypeCode(InterWarehouse warehouse, uint n)
    {
        if (n == 0 || n >= warehouse.NextFreeResourceId) return 0;
        return TypeCodeOf(warehouse.StoredResources[n].Res);
    }

    public static uint CreateText(InterWarehouse warehouse, InterPackage? owner) =>
        CreateRef(warehouse, Str.New(), owner);

    public static uint CreateTextAt(InterBookmark IBM, TextStream? text)
    {
        var warehouse = InterBookmark.Warehouse(IBM);
        var textId = CreateText(warehouse, InterBookmark.Package(IBM));
        Str.Copy(GetText(warehouse, textId), text);
        return textId;
    }

    public static TextStream? GetText(InterWarehouse warehouse, uint n) => GetRef(warehouse, n) as TextStream;

    public static uint CreateSymbolsTable(InterWarehouse warehouse)
    {
        var n = CreateResource(warehouse);
        var newTable = InterSymbolsTable.New(warehouse.Module, n);
        return CreateRefAt(warehouse, n, newTable, null);
    }

    public static void SetSymbolsTableOwner(InterWarehouse warehouse, uint n, InterPackage? owner)
    {
        if (GetSymbolsTable(warehouse, n) is null) InternalErrorException.Raise("not a symbols table", "inter/bytecode-module/Chapter 2/The Warehouse.w", 187);
        warehouse.StoredResources[n].ResourceOwner = owner;
    }

    public static InterSymbolsTable? GetSymbolsTable(InterWarehouse warehouse, uint n) => GetRef(warehouse, n) as InterSymbolsTable;

    public static uint CreatePackage(InterWarehouse warehouse, InterTree I)
    {
        var n = CreateResource(warehouse);
        var newPack = InterPackage.New(I, n);
        return CreateRefAt(warehouse, n, newPack, newPack);
    }

    public static InterPackage? GetPackage(InterWarehouse warehouse, uint n) => GetRef(warehouse, n) as InterPackage;

    public static uint CreateNodeList(InterWarehouse warehouse, InterPackage? owner) =>
        CreateRef(warehouse, InterNodeList.New(), owner);

    public static InterNodeList? GetNodeList(InterWarehouse warehouse, uint n) => GetRef(warehouse, n) as InterNodeList;

    public static object? GetRef(InterWarehouse warehouse, uint n)
    {
        if (n == 0 || n >= warehouse.NextFreeResourceId) return null;
        return warehouse.StoredResources[n].Res;
    }

    public static uint CreateRef(InterWarehouse warehouse, object? reference, InterPackage? owner)
    {
        var n = CreateResource(warehouse);
        return CreateRefAt(warehouse, n, reference, owner);
    }

    public static uint CreateRefAt(InterWarehouse warehouse, uint n, object? reference, InterPackage? owner)
    {
        warehouse.StoredResources[n].Res = reference;
        warehouse.StoredResources[n].ResourceOwner = owner;
        return n;
    }

    /// <summary>
    /// Upstream's <c>LOOP_OVER_RESOURCE_IDS(n, I)</c>: the resource IDs which belong to
    /// tree <paramref name="I"/>, or to no package at all, in increasing order.
    /// </summary>
    public static IEnumerable<uint> ResourceIds(InterTree I)
    {
        for (uint n = 1; n < I.Housed.NextFreeResourceId; n++)
        {
            var owner = I.Housed.StoredResources[n].ResourceOwner;
            if (owner is null || InterPackage.Tree(owner) == I) yield return n;
        }
    }

    // ------------------------------------------------------------------------
    // Bytecode storage

    public static WarehouseFloorSpace MakeFloorSpace(InterWarehouse warehouse, int n)
    {
        var totalExtent = n + Inode.PreframeSize;
        var IS = warehouse.LastRoom;
        if (IS is null || IS.RoomUsage + totalExtent > IS.RoomCapacity)
        {
            if (IS is not null) IS.RoomCapacity = IS.RoomUsage;
            var newCapacity = 4096;
            if (IS is not null) newCapacity = 2 * IS.RoomCapacity;
            while (totalExtent >= newCapacity) newCapacity = 2 * newCapacity;

            var newRoom = warehouse.Module.Foundation.Memory.Create<InterWarehouseRoom>();
            newRoom.OwningWarehouse = warehouse;
            newRoom.RoomUsage = 0;
            newRoom.RoomCapacity = newCapacity;
            newRoom.Bytecode = new uint[newCapacity];
            warehouse.Module.LogIf(warehouse.Module.InterMemoryDA,
                "Created warehouse room %d with capacity %08x\n", newRoom.AllocationId, newRoom.RoomCapacity);
            if (IS is not null) IS.NextRoom = newRoom;
            else warehouse.FirstRoom = newRoom;
            warehouse.LastRoom = newRoom;
        }

        IS = warehouse.LastRoom!;
        var at = IS.RoomUsage;
        for (var i = 0; i < totalExtent; i++) IS.Bytecode[at + i] = 0;
        IS.Bytecode[at + Inode.PreframeSkipAmount] = (uint)totalExtent;
        IS.RoomUsage += totalExtent;

        var W = new WarehouseFloorSpace { InRoom = IS, Index = at, Instruction = new InstructionWords(IS.Bytecode, at + Inode.PreframeSize) };
        if (at >= 0 && at < IS.RoomUsage)
            W.Extent = (int)IS.Bytecode[at + Inode.PreframeSkipAmount] - Inode.PreframeSize;
        else
            W.Extent = 0;
        return W;
    }

    public static WarehouseFloorSpace EnlargeFloorSpace(WarehouseFloorSpace FW, uint by)
    {
        if (FW.InRoom.NextRoom is not null) InternalErrorException.Raise("too late to extend instruction", "inter/bytecode-module/Chapter 2/The Warehouse.w", 391);

        if (FW.InRoom.RoomUsage + (int)by <= FW.InRoom.RoomCapacity)
        {
            FW.InRoom.Bytecode[FW.Index + Inode.PreframeSkipAmount] += by;
            FW.InRoom.RoomUsage += (int)by;
            FW.Extent += (int)by;
        }
        else
        {
            var newW = MakeFloorSpace(FW.InRoom.OwningWarehouse, FW.Extent + (int)by);

            FW.InRoom.RoomUsage = FW.Index;
            FW.InRoom.RoomCapacity = FW.Index;

            for (var i = 0; i < Inode.PreframeSize; i++)
                if (i != Inode.PreframeSkipAmount)
                    newW.InRoom.Bytecode[newW.Index + i] = FW.InRoom.Bytecode[FW.Index + i];

            for (var i = 0; i < newW.Extent; i++)
                newW.Instruction[i] = i < FW.Extent ? FW.Instruction[i] : 0;

            FW = newW;
        }
        return FW;
    }
}
