// Ported from Inform 7, inter/index-module: Chapter 2/Faux Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// An object instance as the index sees it, cross-referenced to others (upstream's
/// <c>faux_instance</c>). Its allocation ID reaches the HTML, and upstream counts how
/// many have ever been created, so these are registered.
/// </summary>
public sealed class FauxInstance : Allocated
{
    public InterPackage Package = null!;
    /// <summary>How many times it has appeared thus far in the World index.</summary>
    public int IndexAppearances;
    public TextStream? Name;
    public TextStream? PrintedName;
    public TextStream? Abbrev;
    public int DirectionIndex;
    public List<FauxInstance> BackdropPresences { get; } = [];
    public FauxInstance? RegionEnclosing;
    public FauxInstance? NextRoomInSubmap;
    public FauxInstance? OppositeDirection;
    public FauxInstance? ObjectTreeSibling;
    public FauxInstance? ObjectTreeChild;
    public FauxInstance? Progenitor;
    public FauxInstance? IncorpTreeSibling;
    public FauxInstance? IncorpTreeChild;
    public FauxInstance? OtherSide;
    public TextStream? KindText;
    public TextStream? KindChain;
    public TextStream AnchorText = null!;
    public FiMapData Fimd = null!;
}

/// <summary>The data about a faux instance used in making the World map (upstream's <c>fi_map_data</c>).</summary>
public sealed class FiMapData
{
    public ConnectedSubmap? Submap;
    public Vector Position;
    public Vector SavedGridpos;
    public bool Cooled;
    public bool Shifted;
    public int Zone;
    /// <summary>An HTML colour for the room square (rooms only).</summary>
    public TextStream? Colour;
    /// <summary>An HTML colour for text on that square.</summary>
    public TextStream? TextColour;
    public int EpsX, EpsY;
    public FauxInstance? MapConnectionA;
    public FauxInstance? MapConnectionB;
    public int[] ExitLengths = new int[FauxInstances.MaxDirections];
    public FauxInstance?[] SpatialRelationship = new FauxInstance?[FauxInstances.MaxDirections];
    public FauxInstance?[] Exits = new FauxInstance?[FauxInstances.MaxDirections];
    public FauxInstance?[] LockExits = new FauxInstance?[FauxInstances.MaxDirections];
    public int[] ExitsSetAt = new int[FauxInstances.MaxDirections];
    /// <summary>Temporary: used in EPS mapping.</summary>
    public MapParameterScope LocalMapParameters = new();
}

/// <summary>The faux instances made from one tree (upstream's <c>faux_instance_set</c>).</summary>
public sealed class FauxInstanceSet
{
    public int NoDirectionFi;
    public int NoRoomFi;
    public List<FauxInstance> Instances { get; } = [];
    public FauxInstance? StartFauxInstance;
    public FauxInstance? FauxYourself;
    public FauxInstance? FauxBenchmark;
    public List<RubricHolder> Rubrics { get; } = [];

    public IEnumerable<FauxInstance> Rooms => Instances.Where(FauxInstances.IsARoom);
    public IEnumerable<FauxInstance> Doors => Instances.Where(FauxInstances.IsADoor);
    public IEnumerable<FauxInstance> Regions => Instances.Where(FauxInstances.IsARegion);
    public IEnumerable<FauxInstance> Directions => Instances.Where(FauxInstances.IsADirection);
    public IEnumerable<FauxInstance> Backdrops => Instances.Where(FauxInstances.IsABackdrop);
}

/// <summary>
/// Faux instances, which paraphrase the instance packages of an Inter tree with their
/// cross-references, for the more complicated parts of the index (upstream's
/// <c>FauxInstances::</c>).
/// </summary>
public static class FauxInstances
{
    /// <summary>The Standard Rules define only 12, so this is plenty.</summary>
    public const int MaxDirections = 100;

    /// <summary>A faux instance for a package, without its cross-references to others.</summary>
    public static FauxInstance New(InterPackage pack, IndexSession session)
    {
        var I = session.F.Memory.Create<FauxInstance>();
        I.IndexAppearances = 0;
        I.Package = pack;
        I.Name = Str.Duplicate(Metadata.RequiredTextual(pack, Str.Literal("^name")));
        I.PrintedName = Str.Duplicate(Metadata.RequiredTextual(pack, Str.Literal("^printed_name")));
        I.Abbrev = Str.Duplicate(Metadata.RequiredTextual(pack, Str.Literal("^abbreviation")));
        I.KindText = Str.Duplicate(Metadata.RequiredTextual(pack, Str.Literal("^index_kind")));
        I.KindChain = Str.Duplicate(Metadata.RequiredTextual(pack, Str.Literal("^index_kind_chain")));
        I.OtherSide = null;
        I.DirectionIndex = -1;
        I.AnchorText = Str.New();
        session.F.WriteTo(I.AnchorText, "fi%d", I.AllocationId);
        I.Fimd = NewFimd(I, session);
        return I;
    }

    public static FiMapData NewFimd(FauxInstance I, IndexSession session)
    {
        var fimd = new FiMapData
        {
            Submap = null,
            Position = Geometry.Zero(),
            SavedGridpos = Geometry.Zero(),
        };
        for (var i = 0; i < MaxDirections; i++)
        {
            fimd.ExitLengths[i] = 0;
            fimd.Exits[i] = null;
            fimd.LockExits[i] = null;
            fimd.SpatialRelationship[i] = null;
            fimd.ExitsSetAt[i] = -1;
        }
        ConfigureIndexMap.PrepareMapParameterScope(fimd.LocalMapParameters, session);
        return fimd;
    }

    // ------------------------------------------------------------------------
    // Sets

    public static FauxInstanceSet NewEmptySet() => new();

    /// <summary>Makes the fully cross-referenced set of faux instances for the session's tree.</summary>
    public static void MakeFaux(IndexSession session)
    {
        var fauxSet = NewEmptySet();
        session.SetOfInstances = fauxSet;

        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.InstanceNodes, MakeSynopticModuleStage.ModuleOrder);
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.InstanceNodes))
        {
            if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_object")) != 0)
            {
                // Add a faux instance to the set for this object-instance package
                var I = New(pack, session);
                fauxSet.Instances.Add(I);
                if (IsADirection(I)) I.DirectionIndex = fauxSet.NoDirectionFi++;
                if (IsARoom(I)) fauxSet.NoRoomFi++;
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_yourself")) != 0) fauxSet.FauxYourself = I;
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_benchmark_room")) != 0) fauxSet.FauxBenchmark = I;
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_start_room")) != 0) fauxSet.StartFauxInstance = I;
            }
        }
        foreach (var I in fauxSet.Instances)
        {
            var pack = I.Package;
            // Cross-reference spatial relationships
            I.RegionEnclosing = Xref(fauxSet, I.Package, Str.Literal("^region_enclosing"));
            I.ObjectTreeSibling = Xref(fauxSet, I.Package, Str.Literal("^sibling"));
            I.ObjectTreeChild = Xref(fauxSet, I.Package, Str.Literal("^child"));
            I.Progenitor = Xref(fauxSet, I.Package, Str.Literal("^progenitor"));
            I.IncorpTreeSibling = Xref(fauxSet, I.Package, Str.Literal("^incorp_sibling"));
            I.IncorpTreeChild = Xref(fauxSet, I.Package, Str.Literal("^incorp_child"));
            if (IsARoom(I)) CrossReferenceMap(I, pack, fauxSet);
            if (IsABackdrop(I)) CrossReferenceBackdrop(I, pack, fauxSet);
            if (IsADirection(I))
                I.OppositeDirection = Xref(fauxSet, I.Package, Str.Literal("^opposite_direction"));
            if (IsADoor(I))
            {
                I.OtherSide = Xref(fauxSet, I.Package, Str.Literal("^other_side"));
                I.Fimd.MapConnectionA = Xref(fauxSet, I.Package, Str.Literal("^side_a"));
                I.Fimd.MapConnectionB = Xref(fauxSet, I.Package, Str.Literal("^side_b"));
            }
        }

        DecodeHints(session, 1);
    }

    private static void CrossReferenceMap(FauxInstance I, InterPackage pack, FauxInstanceSet fauxSet)
    {
        var P = Metadata.OptionalList(pack, Str.Literal("^map"));
        if (P is null) return;
        for (var i = 0; i < MaxDirections; i++)
        {
            var offset = 2 * i;
            if (offset >= ConstantInstruction.ListLen(P)) break;
            var val = ConstantInstruction.ListEntry(P, offset);
            if (InterValuePairs.IsSymbolic(val))
            {
                var S = InterValuePairs.ToSymbolIn(val, pack);
                if (S is null) InternalErrorException.Raise("malformed map metadata", "inter/index-module/Chapter 2/Faux Instances.w", 226);
                I.Fimd.Exits[i] = SymbolToFauxInstance(fauxSet, S);
            }
            else if (InterValuePairs.IsZero(val) == false)
                InternalErrorException.Raise("malformed map metadata", "inter/index-module/Chapter 2/Faux Instances.w", 229);
            var val2 = ConstantInstruction.ListEntry(P, offset + 1);
            if (InterValuePairs.IsNumber(val2) == false)
                InternalErrorException.Raise("malformed map metadata", "inter/index-module/Chapter 2/Faux Instances.w", 232);
            var N = InterValuePairs.ToNumber(val2);
            if (N != 0) I.Fimd.ExitsSetAt[i] = unchecked((int)N);
        }
    }

    private static void CrossReferenceBackdrop(FauxInstance I, InterPackage pack, FauxInstanceSet fauxSet)
    {
        var P = Metadata.OptionalList(pack, Str.Literal("^backdrop_presences"));
        if (P is null) return;
        for (var i = 0; i < ConstantInstruction.ListLen(P); i++)
        {
            var val = ConstantInstruction.ListEntry(P, i);
            if (InterValuePairs.IsSymbolic(val))
            {
                var S = InterValuePairs.ToSymbolIn(val, pack);
                if (S is null) InternalErrorException.Raise("malformed map metadata", "inter/index-module/Chapter 2/Faux Instances.w", 246);
                var FL = SymbolToFauxInstance(fauxSet, S);
                FL!.BackdropPresences.Add(I);
            }
            else InternalErrorException.Raise("malformed backdrop metadata", "inter/index-module/Chapter 2/Faux Instances.w", 249);
        }
    }

    /// <summary>
    /// The faux instance referred to by the symbol <paramref name="key"/> in a package:
    /// the one made from the package where that symbol is defined.
    /// </summary>
    public static FauxInstance? Xref(FauxInstanceSet fauxSet, InterPackage? pack, TextStream? key) =>
        SymbolToFauxInstance(fauxSet, Metadata.OptionalSymbol(pack, key));

    public static FauxInstance? SymbolToFauxInstance(FauxInstanceSet fauxSet, InterSymbol? S)
    {
        if (S is null) return null;
        var want = InterPackage.Container(S.DefinitionNode);
        foreach (var I in fauxSet.Instances)
            if (I.Package == want)
                return I;
        return null;
    }

    // ------------------------------------------------------------------------
    // Decoding map hints

    /// <summary>
    /// Decodes the mapping hints compiled from sentences like "Index map with X mapped
    /// east of Y": pass 1 when the set is made, pass 2 only after the spatial grid has
    /// been calculated.
    /// </summary>
    public static void DecodeHints(IndexSession session, int pass)
    {
        var fauxSet = Indexing.GetSetOfInstances(session);
        var I = Indexing.GetTree(session);
        var pack = InterPackage.FromUrl(I, Str.Literal("/main/completion/mapping_hints"));
        foreach (var hintPack in InterTree.Subpackages(pack, Str.Literal("_mapping_hint")))
        {
            var from = Xref(fauxSet, hintPack, Str.Literal("^from"));
            var to = Xref(fauxSet, hintPack, Str.Literal("^to"));
            var dir = Xref(fauxSet, hintPack, Str.Literal("^dir"));
            var asDir = Xref(fauxSet, hintPack, Str.Literal("^as_dir"));
            if (dir is not null && asDir is not null)
            {
                // For instance, for "starboard" to be mapped as if "east"
                if (pass == 1) session.StoryDirToPageDir[dir.DirectionIndex] = asDir.DirectionIndex;
                continue;
            }
            if (from is not null && dir is not null)
            {
                // For instance, for the East Room to be mapped east of the Grand Lobby
                if (pass == 1) SpatialMap.LockExitInPlace(from, dir.DirectionIndex, to, session);
                continue;
            }
            var name = Metadata.OptionalTextual(hintPack, Str.Literal("^name"));
            if (Str.Len(name) > 0)
            {
                var scopeLevel = unchecked((int)Metadata.ReadOptionalNumeric(hintPack, Str.Literal("^scope_level")));
                var scopeI = Xref(fauxSet, hintPack, Str.Literal("^scope_instance"));
                var textVal = Metadata.OptionalTextual(hintPack, Str.Literal("^text"));
                var intVal = unchecked((int)Metadata.ReadOptionalNumeric(hintPack, Str.Literal("^number")));
                var isInt = unchecked((int)Metadata.ReadOptionalNumeric(hintPack, Str.Literal("^is_number")));
                if (scopeLevel != 1000000)
                {
                    if (pass == 2)
                    {
                        // A hint setting EPS map parameters relating to levels
                        MapParameterScope? scope = null;
                        foreach (var eml in Indexing.GetListOfEpsMapLevels(session))
                            if (eml.ContainsRooms &&
                                eml.MapLevel - SpatialMap.BenchmarkLevel(session) == scopeLevel)
                                scope = eml.MapParameters;
                        if (scope is not null)
                            ConfigureIndexMap.PutMp(name, scope, scopeI, textVal, intVal, isInt != 0, session);
                    }
                }
                else
                {
                    if (pass == 1)
                        ConfigureIndexMap.PutMp(name, null, scopeI, textVal, intVal, isInt != 0, session);
                }
                continue;
            }
            var annotation = Metadata.OptionalTextual(hintPack, Str.Literal("^annotation"));
            if (Str.Len(annotation) > 0)
            {
                if (pass == 1)
                {
                    var rh = new RubricHolder
                    {
                        Annotation = annotation,
                        PointSize = unchecked((int)Metadata.ReadOptionalNumeric(hintPack, Str.Literal("^point_size"))),
                        Font = Metadata.OptionalTextual(hintPack, Str.Literal("^font")),
                        Colour = Metadata.OptionalTextual(hintPack, Str.Literal("^colour")),
                        AtOffset = unchecked((int)Metadata.ReadOptionalNumeric(hintPack, Str.Literal("^offset"))),
                        OffsetFrom = Xref(fauxSet, hintPack, Str.Literal("^offset_from")),
                    };
                    fauxSet.Rubrics.Add(rh);
                }
                continue;
            }
        }
    }

    // ------------------------------------------------------------------------
    // Instance set properties

    public static FauxInstance? StartRoom(IndexSession session) => Indexing.GetSetOfInstances(session).StartFauxInstance;

    public static FauxInstance? Yourself(IndexSession session) => Indexing.GetSetOfInstances(session).FauxYourself;

    public static FauxInstance? Benchmark(IndexSession session) => Indexing.GetSetOfInstances(session).FauxBenchmark;

    public static int NoDirections(IndexSession session) => Indexing.GetSetOfInstances(session).NoDirectionFi;

    public static int NoRooms(IndexSession session) => Indexing.GetSetOfInstances(session).NoRoomFi;

    // ------------------------------------------------------------------------
    // Individual instance properties

    public static TextStream? GetName(FauxInstance? I) => I?.Name;

    public static void WriteName(TextStream? OUT, FauxInstance? I, IndexSession session) =>
        session.F.WriteTo(OUT, "%S", GetName(I));

    public static void WriteKind(TextStream? OUT, FauxInstance I, IndexSession session) =>
        session.F.WriteTo(OUT, "%S", I.KindText);

    public static void WriteKindChain(TextStream? OUT, FauxInstance I, IndexSession session) =>
        session.F.WriteTo(OUT, "%S", I.KindChain);

    public static FauxInstance? RegionOf(FauxInstance? I) => I?.RegionEnclosing;

    public static FauxInstance? OppositeDirectionOf(FauxInstance? I) => I?.OppositeDirection;

    public static FauxInstance? OtherSideOfDoor(FauxInstance? I) => I?.OtherSide;

    public static FauxInstance? Sibling(FauxInstance? I) => I?.ObjectTreeSibling;

    public static FauxInstance? Child(FauxInstance? I) => I?.ObjectTreeChild;

    public static FauxInstance? ProgenitorOf(FauxInstance? I) => I?.Progenitor;

    public static FauxInstance? IncorpChild(FauxInstance? I) => I?.IncorpTreeChild;

    public static FauxInstance? IncorpSibling(FauxInstance? I) => I?.IncorpTreeSibling;

    private static bool Flag(FauxInstance? I, string key) =>
        I is not null && Metadata.ReadOptionalNumeric(I.Package, Str.Literal(key)) != 0;

    public static bool IsADirection(FauxInstance? I) => Flag(I, "^is_direction");
    public static bool IsARoom(FauxInstance? I) => Flag(I, "^is_room");
    public static bool IsADoor(FauxInstance? I) => Flag(I, "^is_door");
    public static bool IsARegion(FauxInstance? I) => Flag(I, "^is_region");
    public static bool IsABackdrop(FauxInstance? I) => Flag(I, "^is_backdrop");
    public static bool IsAThing(FauxInstance? I) => Flag(I, "^is_thing");
    public static bool IsASupporter(FauxInstance? I) => Flag(I, "^is_supporter");
    public static bool IsAPerson(FauxInstance? I) => Flag(I, "^is_person");
    public static bool IsWorn(FauxInstance? I) => Flag(I, "^is_worn");
    public static bool IsEverywhere(FauxInstance? I) => Flag(I, "^is_everywhere");
    public static bool IsAPart(FauxInstance? I) => Flag(I, "^is_a_part");

    private static int Number(FauxInstance? I, string key) =>
        I is null ? -1 : unchecked((int)Metadata.ReadOptionalNumeric(I.Package, Str.Literal(key)));

    public static int CreatedAt(FauxInstance? I) => Number(I, "^at");
    public static int KindSetAt(FauxInstance? I) => Number(I, "^kind_set_at");
    public static int ProgenitorSetAt(FauxInstance? I) => Number(I, "^progenitor_set_at");
    public static int RegionSetAt(FauxInstance? I) => Number(I, "^region_set_at");

    public static void GetDoorData(FauxInstance door, out FauxInstance? c1, out FauxInstance? c2)
    {
        c1 = door.Fimd.MapConnectionA;
        c2 = door.Fimd.MapConnectionB;
    }

    public static MapParameterScope? GetParameters(FauxInstance? I) => I?.Fimd.LocalMapParameters;

    public static bool SpecifyKind(FauxInstance? I)
    {
        if (I is null) return false;
        if (Str.Eq(I.KindText, Str.Literal("thing"))) return false;
        if (Str.Eq(I.KindText, Str.Literal("room"))) return false;
        return true;
    }

    // ------------------------------------------------------------------------
    // Appearance counts

    public static void IncrementIndexingCount(FauxInstance I) => I.IndexAppearances++;

    public static bool IndexedYet(FauxInstance I) => I.IndexAppearances > 0;
}
