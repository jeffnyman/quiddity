// Ported from Inform 7, inter/index-module: Chapter 4/Spatial Map.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>
/// A connected submap: some of the rooms, with the spatial relationships between them,
/// such that any can be reached from any other (upstream's <c>connected_submap</c>).
/// Its allocation ID decides the order in which components are placed, so these are
/// registered.
/// </summary>
public sealed class ConnectedSubmap : Allocated
{
    /// <summary>A double-headed linked list of rooms.</summary>
    public FauxInstance? FirstRoomInSubmap;
    public FauxInstance? LastRoomInSubmap;
    public Cuboid Bounds;
    /// <summary>The current penalty score for bad placement of rooms.</summary>
    public int Heat;
    /// <summary>Already placed within the global map grid?</summary>
    public bool Positioned;
    /// <summary>How many of our rooms occupy each grid position?</summary>
    public int[]? IncidenceCache;
    public int IncidenceCacheSize;
    /// <summary>The bounds of the incidence cache array.</summary>
    public Cuboid IncidenceCacheBounds;
    /// <summary>The number of pairs of rooms which share the same grid location.</summary>
    public int Superpositions;
    public IndexSession ForSession = null!;
    public bool Discarded;

    /// <summary>Upstream's <c>LOOP_OVER_SUBMAP</c>.</summary>
    public IEnumerable<FauxInstance> Rooms()
    {
        for (var R = FirstRoomInSubmap; R is not null; R = R.NextRoomInSubmap)
            yield return R;
    }
}

/// <summary>The calculations for the spatial map of one session (upstream's <c>map_calculation_data</c>).</summary>
public sealed class MapCalculationData
{
    public Cuboid Universe;
    public bool SpatialCoordinatesEstablished;
    public bool PartitionedIntoComponents;
    /// <summary>In order to measure roughly how much work we're doing.</summary>
    public int DrognasSpent;
    public int CutpointSpending;
    public int DivisionSpending;
    public int SlideSpending;
    public int CoolingSpending;
    public int QuenchingSpending;
    public int DiffusionSpending;
    public int RadiationSpending;
    public int ExplosionSpending;
}

/// <summary>
/// Fits the map of the rooms into a cubical grid, preserving distances and angles
/// where possible, and so gives each room approximate coordinates (upstream's
/// <c>SpatialMap::</c>).
/// </summary>
public static class SpatialMap
{
    public static int BenchmarkLevel(IndexSession session)
    {
        var B = FauxInstances.Benchmark(session);
        if (B is null) return 0;
        return B.Fimd.Position.Z;
    }

    private static IEnumerable<ConnectedSubmap> LiveSubmaps(IndexSession session) =>
        Indexing.GetListOfSubmaps(session).Where(sub => sub.Discarded == false);

    public static MapCalculationData FreshData() => new() { Universe = Geometry.EmptyCuboid() };

    // ------------------------------------------------------------------------
    // Grand strategy

    public static void EstablishSpatialCoordinates(IndexSession session)
    {
        if (session.Calc.SpatialCoordinatesEstablished) return;
        var fauxSet = Indexing.GetSetOfInstances(session);
        CreateSpatialRelationshipArrays(fauxSet, session);
        // (2) Partition the set of rooms into component submaps
        CreateMapComponentAround(FauxInstances.Benchmark(session)!, session);
        foreach (var R in fauxSet.Rooms)
            if (R.Fimd.Submap is null)
                CreateMapComponentAround(R, session);
        session.Calc.PartitionedIntoComponents = true;
        PositionRoomsWithinComponents(session);
        PositionComponentsInSpace(session);
        FindUniversalBoundingCuboid(fauxSet, session);
        RemoveBlankLateralPlanes(fauxSet, session);
        FindUniversalBoundingCuboid(fauxSet, session);
        session.Calc.SpatialCoordinatesEstablished = true;
    }

    public static void SetRoomPosition(FauxInstance R, Vector P)
    {
        var O = R.Fimd.Position;
        R.Fimd.Position = P;
        if (R.Fimd.Submap is not null) MoveRoomWithinSubmap(R.Fimd.Submap, O, P);
    }

    public static void SetRoomPositionBreakingCache(FauxInstance R, Vector P) => R.Fimd.Position = P;

    /// <summary>Locks a given exit in place, forbidding it to be distorted.</summary>
    public static void LockExitInPlace(FauxInstance I, int exit, FauxInstance? I2, IndexSession session)
    {
        LockOneExit(I2!, exit, I, session);
        LockOneExit(I, Opposite(exit, session), I2, session);
    }

    public static void LockOneExit(FauxInstance F, int exit, FauxInstance? T, IndexSession session)
    {
        session.F.LogIf(session.Module.SpatialMapDA, "Mapping clue: put %S to the %s of %S\n",
            FauxInstances.GetName(T), UsualInformDirectionName(exit, session),
            FauxInstances.GetName(F));
        F.Fimd.LockExits[exit] = T;
    }

    // ------------------------------------------------------------------------
    // Page directions

    /// <summary>The direction a story direction is mapped as, if not itself.</summary>
    public static FauxInstance? MappedAsIf(FauxInstance I, IndexSession session)
    {
        var fauxSet = Indexing.GetSetOfInstances(session);
        var i = I.DirectionIndex;
        if (session.StoryDirToPageDir[i] == i) return null;
        foreach (var D in fauxSet.Directions)
            if (D.DirectionIndex == session.StoryDirToPageDir[i])
                return D;
        return null;
    }

    public static bool DirectionIsMappable(int storyDirection, IndexSession session)
    {
        if (storyDirection < 0 || storyDirection >= FauxInstances.MaxDirections) return false;
        var pageDirection = session.StoryDirToPageDir[storyDirection];
        if (pageDirection >= 12) return false;
        return true;
    }

    private static int PageDirection(int storyDirection, IndexSession? session) =>
        session is not null ? session.StoryDirToPageDir[storyDirection] : storyDirection;

    public static Vector DirectionAsVector(int storyDirection, IndexSession? session)
    {
        if (storyDirection < 0 || storyDirection >= FauxInstances.MaxDirections)
            return Geometry.ZeroVector;
        return PageDirection(storyDirection, session) switch
        {
            0 => Geometry.NVector,
            1 => Geometry.NEVector,
            2 => Geometry.NWVector,
            3 => Geometry.SVector,
            4 => Geometry.SEVector,
            5 => Geometry.SWVector,
            6 => Geometry.EVector,
            7 => Geometry.WVector,
            8 => Geometry.UVector,
            9 => Geometry.DVector,
            _ => Geometry.ZeroVector,
        };
    }

    public static int Opposite(int storyDirection, IndexSession? session)
    {
        if (storyDirection < 0 || storyDirection >= FauxInstances.MaxDirections) return 0;
        return PageDirection(storyDirection, session) switch
        {
            0 => 3, /* N -- S */
            1 => 5, /* NE -- SW */
            2 => 4, /* NW -- SE */
            3 => 0, /* S -- N */
            4 => 2, /* SE -- NW */
            5 => 1, /* SW -- NE */
            6 => 7, /* E -- W */
            7 => 6, /* W -- E */
            8 => 9, /* UP -- DOWN */
            9 => 8, /* DOWN -- UP */
            10 => 11, /* IN -- OUT */
            11 => 10, /* OUT -- IN */
            _ => 0,
        };
    }

    /// <summary>Rotates a lateral direction clockwise if <paramref name="way"/> is positive, or anticlockwise.</summary>
    public static int RotateDirection(int storyDirection, int way, IndexSession? session)
    {
        if (storyDirection < 0 || storyDirection >= FauxInstances.MaxDirections) return 0;
        var pageDirection = PageDirection(storyDirection, session);
        int N = 1; if (way < 0) N = 7;
        for (var i = 1; i <= N; i++)
        {
            pageDirection = pageDirection switch
            {
                0 => 1, /* N -- NE */
                1 => 6, /* NE -- E */
                2 => 0, /* NW -- N */
                3 => 5, /* S -- SW */
                4 => 3, /* SE -- S */
                5 => 7, /* SW -- W */
                6 => 4, /* E -- SE */
                7 => 2, /* W -- NW */
                _ => -1,
            };
        }
        return pageDirection;
    }

    public static bool DirectionIsLateral(int storyDirection, IndexSession? session) =>
        Geometry.VecLateral(DirectionAsVector(storyDirection, session));

    public static bool DirectionIsAlongLattice(int storyDirection, IndexSession? session)
    {
        var D = DirectionAsVector(storyDirection, session);
        if (Geometry.VecEq(D, Geometry.ZeroVector)) return false;
        return true;
    }

    /// <summary>Where on a room's five-by-five cell grid the HTML map plots an exit.</summary>
    public static void CellPositionForDirection(int storyDirection, out int mx, out int my, IndexSession? session)
    {
        mx = 0; my = 0;
        if (storyDirection < 0 || storyDirection >= FauxInstances.MaxDirections) return;
        switch (PageDirection(storyDirection, session))
        {
            case 0: mx = 2; my = 0; break;
            case 1: mx = 4; my = 0; break;
            case 2: mx = 0; my = 0; break;
            case 3: mx = 2; my = 4; break;
            case 4: mx = 4; my = 4; break;
            case 5: mx = 0; my = 4; break;
            case 6: mx = 4; my = 2; break;
            case 7: mx = 0; my = 2; break;
            case 8: mx = 1; my = 0; break;
            case 9: mx = 3; my = 4; break;
            case 10: mx = 4; my = 3; break;
            case 11: mx = 0; my = 1; break;
        }
    }

    public static string? FindIconLabel(int storyDirection, IndexSession? session)
    {
        if (storyDirection < 0 || storyDirection >= FauxInstances.MaxDirections) return null;
        return PageDirection(storyDirection, session) switch
        {
            0 => "n",
            1 => "ne",
            2 => "nw",
            3 => "s",
            4 => "se",
            5 => "sw",
            6 => "e",
            7 => "w",
            8 => "u",
            9 => "d",
            10 => "in",
            11 => "out",
            _ => null,
        };
    }

    public static string UsualInformDirectionName(int storyDirection, IndexSession? session)
    {
        if (storyDirection < 0 || storyDirection >= FauxInstances.MaxDirections) return "<none>";
        return PageDirection(storyDirection, session) switch
        {
            0 => "north",
            1 => "northeast",
            2 => "northwest",
            3 => "south",
            4 => "southeast",
            5 => "southwest",
            6 => "east",
            7 => "west",
            8 => "up",
            9 => "down",
            10 => "inside",
            11 => "outside",
            _ => "<none>",
        };
    }

    private const int LatticeDirections = 10;

    // ------------------------------------------------------------------------
    // Map reading

    /// <summary>The room an exit leads to, perhaps via a door, which is noted in <paramref name="via"/>.</summary>
    public static FauxInstance? RoomExit(FauxInstance? origin, int dirNum, out FauxInstance? via)
    {
        via = null;
        if (origin is null || FauxInstances.IsARoom(origin) == false ||
            dirNum < 0 || dirNum >= FauxInstances.MaxDirections) return null;
        FauxInstance? ultimateDestination = null;
        var immediateDestination = origin.Fimd.Exits[dirNum];
        if (immediateDestination is not null)
        {
            if (FauxInstances.IsARoom(immediateDestination))
                ultimateDestination = immediateDestination;
            if (FauxInstances.IsADoor(immediateDestination))
            {
                via = immediateDestination;
                FauxInstances.GetDoorData(immediateDestination, out var A, out var B);
                if (A == origin) ultimateDestination = B;
                if (B == origin) ultimateDestination = A;
            }
        }
        return ultimateDestination;
    }

    public static FauxInstance? RoomExit(FauxInstance? origin, int dirNum) => RoomExit(origin, dirNum, out _);

    public static FauxInstance? RoomExitAsIndexed(FauxInstance? origin, int dirNum, IndexSession session)
    {
        for (var j = 0; j < FauxInstances.MaxDirections; j++)
        {
            if (session.StoryDirToPageDir[j] == dirNum)
            {
                var I = RoomExit(origin, j);
                if (I is not null) return I;
            }
        }
        return null;
    }

    /// <summary>(1) Records a symmetric version of the map as spatial relationships.</summary>
    private static void CreateSpatialRelationshipArrays(FauxInstanceSet fauxSet, IndexSession session)
    {
        foreach (var R in fauxSet.Rooms)
        {
            for (var i = 0; i < LatticeDirections; i++)
            {
                var T = RoomExitAsIndexed(R, i, session);
                if (T is not null) ConsiderConnection(R, i, T, session);
            }
        }
    }

    private static void ConsiderConnection(FauxInstance R, int i, FauxInstance T, IndexSession session)
    {
        var back = Opposite(i, session);
        var cw = RotateDirection(back, 1, session); /* clockwise one place */
        var cwcw = RotateDirection(cw, 1, session); /* clockwise twice */
        var ccw = RotateDirection(back, -1, session); /* counterclockwise once */
        var ccwccw = RotateDirection(ccw, -1, session); /* counterclockwise twice */

        var backstep = RoomExitAsIndexed(T, back, session);

        // Average out a pair of 2-way connections which each bend
        if (backstep == R && cwcw >= 0 &&
            RoomExitAsIndexed(T, cwcw, session) == R &&
            RoomExitAsIndexed(T, cw, session) is null &&
            RoomExitAsIndexed(R, Opposite(cwcw, session), session) == T &&
            RoomExitAsIndexed(T, Opposite(cw, session), session) is null)
        {
            FormSpatialRelationship(R, Opposite(cw, session), T, session);
            return;
        }
        if (backstep == R && ccwccw >= 0 &&
            RoomExitAsIndexed(T, ccwccw, session) == R &&
            RoomExitAsIndexed(T, ccw, session) is null &&
            RoomExitAsIndexed(R, Opposite(ccwccw, session), session) == T &&
            RoomExitAsIndexed(T, Opposite(ccw, session), session) is null)
        {
            FormSpatialRelationship(R, Opposite(ccw, session), T, session);
            return;
        }

        // Turn a straightforward 2-way connection into a spatial relationship
        if (backstep == R)
        {
            FormSpatialRelationship(R, i, T, session);
            return;
        }

        // Average out a pair of 1-way connections which suggest a deformed 2-way connection
        if (cwcw >= 0 &&
            RoomExitAsIndexed(T, cwcw, session) == R &&
            RoomExitAsIndexed(T, cw, session) is null &&
            RoomExitAsIndexed(R, Opposite(cwcw, session), session) == T &&
            RoomExitAsIndexed(T, Opposite(cw, session), session) is null)
        {
            FormSpatialRelationship(R, Opposite(cw, session), T, session);
            return;
        }
        if (ccwccw >= 0 &&
            RoomExitAsIndexed(T, ccwccw, session) == R &&
            RoomExitAsIndexed(T, ccw, session) is null &&
            RoomExitAsIndexed(R, Opposite(ccwccw, session), session) == T &&
            RoomExitAsIndexed(T, Opposite(ccw, session), session) is null)
        {
            FormSpatialRelationship(R, Opposite(ccw, session), T, session);
            return;
        }

        // Treat a 1-way connection as 2-way if there are no 2-way connections already
        int twoWays = 0;
        for (var j = 0; j < LatticeDirections; j++)
            if (RoomExitAsIndexed(T, j, session) == R &&
                RoomExitAsIndexed(R, Opposite(j, session), session) == T)
                twoWays++;
        if (twoWays == 0 && backstep is null)
            FormSpatialRelationship(R, i, T, session);
    }

    /// <summary>Spatial relationships are always symmetric, in opposed pairs of directions.</summary>
    public static void FormSpatialRelationship(FauxInstance R, int dir, FauxInstance T, IndexSession session)
    {
        R.Fimd.SpatialRelationship[dir] = T;
        T.Fimd.SpatialRelationship[Opposite(dir, session)] = R;
    }

    /// <summary>A spatial relationship, suppressed between different submaps once components exist.</summary>
    public static FauxInstance? ReadSmap(FauxInstance? from, int dir, IndexSession session)
    {
        if (from is null) InternalErrorException.Raise("tried to read smap at null room", "inter/index-module/Chapter 4/Spatial Map.w", 616);
        session.Calc.DrognasSpent++;
        var to = from!.Fimd.SpatialRelationship[dir];
        if (session.Calc.PartitionedIntoComponents && to is not null &&
            from.Fimd.Submap != to.Fimd.Submap)
            to = null;
        return to;
    }

    public static FauxInstance? ReadSmapCross(FauxInstance? from, int dir, IndexSession session)
    {
        if (from is null) InternalErrorException.Raise("tried to read smap at null room", "inter/index-module/Chapter 4/Spatial Map.w", 627);
        session.Calc.DrognasSpent++;
        return RoomExit(from, dir);
    }

    public static FauxInstance? ReadSlock(FauxInstance? from, int dir, IndexSession session)
    {
        if (from is null) InternalErrorException.Raise("tried to read slock at null room", "inter/index-module/Chapter 4/Spatial Map.w", 638);
        session.Calc.DrognasSpent++;
        return from!.Fimd.LockExits[dir];
    }

    // ------------------------------------------------------------------------
    // Submap construction

    public static ConnectedSubmap NewSubmap(IndexSession session)
    {
        var sub = session.F.Memory.Create<ConnectedSubmap>();
        Indexing.AddSubmap(session, sub);
        sub.Bounds = Geometry.EmptyCuboid();
        sub.FirstRoomInSubmap = null;
        sub.LastRoomInSubmap = null;
        sub.IncidenceCache = null;
        sub.IncidenceCacheBounds = Geometry.EmptyCuboid();
        sub.Superpositions = 0;
        sub.ForSession = session;
        sub.Discarded = false;
        return sub;
    }

    public static void AddRoomToSubmap(FauxInstance R, ConnectedSubmap sub)
    {
        if (sub.LastRoomInSubmap is null)
        {
            sub.LastRoomInSubmap = R;
            sub.FirstRoomInSubmap = R;
        }
        else
        {
            sub.LastRoomInSubmap.NextRoomInSubmap = R;
            sub.LastRoomInSubmap = R;
        }
        R.Fimd.Submap = sub;
        R.NextRoomInSubmap = null;
        AddRoomToCache(sub, R.Fimd.Position, 1);
    }

    /// <summary>The number of rooms at position <paramref name="P"/> within the submap.</summary>
    public static int OccupiedInSubmap(ConnectedSubmap sub, Vector P)
    {
        var i = Geometry.CuboidIndex(P, sub.IncidenceCacheBounds);
        if (i < 0) return 0;
        return sub.IncidenceCache![i];
    }

    public static void MoveRoomWithinSubmap(ConnectedSubmap sub, Vector O, Vector P)
    {
        AddRoomToCache(sub, O, -1);
        AddRoomToCache(sub, P, 1);
    }

    public static void AddRoomToCache(ConnectedSubmap sub, Vector P, int m)
    {
        if (Geometry.WithinCuboid(P, sub.IncidenceCacheBounds) == false)
        {
            // Location P lies outside the current incidence cache
            var oldCuboid = sub.IncidenceCacheBounds;
            var newCuboid = oldCuboid;
            Geometry.ThickenCuboid(ref newCuboid, P, Geometry.Vec(20, 20, 3));
            var extent = Geometry.CuboidVolume(newCuboid);
            var newCache = new int[extent];
            var oldCache = sub.IncidenceCache;
            if (oldCache is not null)
                for (var x = oldCuboid.Corner0.X; x <= oldCuboid.Corner1.X; x++)
                    for (var y = oldCuboid.Corner0.Y; y <= oldCuboid.Corner1.Y; y++)
                        for (var z = oldCuboid.Corner0.Z; z <= oldCuboid.Corner1.Z; z++)
                        {
                            var i0 = Geometry.CuboidIndex(Geometry.Vec(x, y, z), oldCuboid);
                            var t0 = oldCache[i0];
                            if (t0 > 0)
                            {
                                var j = Geometry.CuboidIndex(Geometry.Vec(x, y, z), newCuboid);
                                newCache[j] = t0;
                            }
                        }
            FreeIncidenceCache(sub);
            sub.IncidenceCache = newCache;
            sub.IncidenceCacheSize = extent * sizeof(int);
            sub.IncidenceCacheBounds = newCuboid;
        }

        var i = Geometry.CuboidIndex(P, sub.IncidenceCacheBounds);
        var t = sub.IncidenceCache![i];
        if (t + m < 0) t = -m;
        sub.IncidenceCache[i] = t + m;
        if (m == 1) sub.Superpositions += 2 * t;
        if (m == -1) sub.Superpositions -= 2 * (t - 1);
    }

    public static void FreeIncidenceCache(ConnectedSubmap sub)
    {
        if (sub.IncidenceCache is null) return;
        sub.IncidenceCacheBounds = Geometry.EmptyCuboid();
        sub.IncidenceCache = null;
    }

    public static void EmptySubmap(ConnectedSubmap sub)
    {
        sub.FirstRoomInSubmap = null;
        sub.LastRoomInSubmap = null;
        FreeIncidenceCache(sub);
        sub.Superpositions = 0;
    }

    public static void DestroySubmap(ConnectedSubmap sub)
    {
        FreeIncidenceCache(sub);
        sub.Discarded = true;
    }

    /// <summary>Moves all the rooms in a submap, and the cache with them, by the same vector.</summary>
    public static void MoveComponent(ConnectedSubmap sub, Vector D)
    {
        foreach (var R in sub.Rooms())
            SetRoomPositionBreakingCache(R, Geometry.VecPlus(R.Fimd.Position, D));
        Geometry.CuboidTranslate(ref sub.Bounds, D);
        Geometry.CuboidTranslate(ref sub.IncidenceCacheBounds, D);
    }

    /// <summary>Divides a submap into two, according to the rooms' zone numbers.</summary>
    public static void CreateSubmapsFromZones(ConnectedSubmap sub,
        int Z1Number, ConnectedSubmap Zone1, int Z2Number, ConnectedSubmap Zone2)
    {
        var fauxSet = Indexing.GetSetOfInstances(sub.ForSession);
        foreach (var R in fauxSet.Rooms)
        {
            if (R.Fimd.Zone == Z1Number)
                AddRoomToSubmap(R, Zone1);
            else if (R.Fimd.Zone == Z2Number)
                AddRoomToSubmap(R, Zone2);
            R.Fimd.Zone = 0;
        }
        EmptySubmap(sub);
    }

    public static void CreateZonesFromSubmaps(ConnectedSubmap sub,
        int Z1Number, ConnectedSubmap Zone1, int Z2Number, ConnectedSubmap Zone2)
    {
        var fauxSet = Indexing.GetSetOfInstances(sub.ForSession);
        foreach (var R in fauxSet.Rooms)
        {
            if (R.Fimd.Submap == Zone1)
            {
                AddRoomToSubmap(R, sub);
                R.Fimd.Zone = Z1Number;
            }
            if (R.Fimd.Submap == Zone2)
            {
                AddRoomToSubmap(R, sub);
                R.Fimd.Zone = Z2Number;
            }
        }
    }

    // ------------------------------------------------------------------------
    // Partitioning to component submaps

    public static void CreateMapComponentAround(FauxInstance at, IndexSession session)
    {
        if (at.Fimd.Submap is null)
            AddRoomToSubmap(at, NewSubmap(session));

        for (var i = 0; i < LatticeDirections; i++)
        {
            var lockedTo = ReadSlock(at, i, session);
            if (lockedTo is not null && lockedTo.Fimd.Submap != at.Fimd.Submap)
            {
                AddRoomToSubmap(lockedTo, at.Fimd.Submap!);
                CreateMapComponentAround(lockedTo, session);
            }
            var dest = ReadSmap(at, i, session);
            if (dest is not null && dest.Fimd.Submap != at.Fimd.Submap)
            {
                AddRoomToSubmap(dest, at.Fimd.Submap!);
                CreateMapComponentAround(dest, session);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Movements of single rooms

    public static void TranslateRoom(FauxInstance R, Vector D) =>
        SetRoomPosition(R, Geometry.VecPlus(R.Fimd.Position, D));

    public static void MoveRoomTo(FauxInstance R, Vector P, IndexSession session)
    {
        SetRoomPosition(R, P);
        MoveAnythingLockedTo(R, session);
    }

    public static void MoveAnythingLockedTo(FauxInstance R, IndexSession session)
    {
        var sub = R.Fimd.Submap!;
        foreach (var R2 in sub.Rooms())
            R2.Fimd.Shifted = false;
        MoveAnythingLockedToR(R, session);
    }

    public static void MoveAnythingLockedToR(FauxInstance R, IndexSession session)
    {
        if (R.Fimd.Shifted) return;
        R.Fimd.Shifted = true;
        for (var i = 0; i < LatticeDirections; i++)
        {
            var F = ReadSlock(R, i, session);
            if (F is not null)
            {
                var D = DirectionAsVector(i, session);
                SetRoomPosition(F, Geometry.VecPlus(R.Fimd.Position, D));
                MoveAnythingLockedToR(F, session);
            }
        }
    }

    public static void LockPositionsInSubmap(ConnectedSubmap sub, IndexSession session)
    {
        foreach (var R in sub.Rooms())
            R.Fimd.Shifted = false;
        foreach (var R in sub.Rooms())
            MoveAnythingLockedToR(R, session);
    }

    // ------------------------------------------------------------------------
    // Positioning within components

    /// <summary>(3) Position the rooms within each component.</summary>
    private static void PositionRoomsWithinComponents(IndexSession session)
    {
        var f = session.F;
        var da = session.Module.SpatialMapDA;
        var totalAccuracy = 0;
        foreach (var sub in LiveSubmaps(session).ToList())
        {
            if (sub.Discarded) continue;
            f.LogIf(da, "Laying out component %d\n", sub.AllocationId);
            LockPositionsInSubmap(sub, session); /* O(R) running time */
            EstablishNaturalLengths(sub); /* O(R) running time */
            PositionSubmap(sub);
            totalAccuracy += sub.Heat;
            f.LogIf(da, "Component %d has final heat %d\n", sub.AllocationId, sub.Heat);
        }
        f.LogIf(da, "\nAll components laid out: total heat %d\n\n", totalAccuracy);

        f.LogIf(da, "Cost: cutpoint choosing %d drognas\n", session.Calc.CutpointSpending);
        f.LogIf(da, "Cost: dividing %d drognas\n", session.Calc.DivisionSpending);
        f.LogIf(da, "Cost: sliding %d drognas\n", session.Calc.SlideSpending);
        f.LogIf(da, "Cost: cooling %d drognas\n", session.Calc.CoolingSpending);
        f.LogIf(da, "Cost: quenching %d drognas\n", session.Calc.QuenchingSpending);
        f.LogIf(da, "Cost: diffusion %d drognas\n", session.Calc.DiffusionSpending);
        f.LogIf(da, "Cost: radiation %d drognas\n", session.Calc.RadiationSpending);
        f.LogIf(da, "Cost: explosion %d drognas\n\n", session.Calc.ExplosionSpending);
    }

    /// <summary>Every spatial relationship begins with length 1.</summary>
    public static void EstablishNaturalLengths(ConnectedSubmap sub)
    {
        foreach (var R in sub.Rooms())
            for (var i = 0; i < LatticeDirections; i++)
            {
                if (ReadSmap(R, i, sub.ForSession) is not null)
                    R.Fimd.ExitLengths[i] = 1;
                else
                    R.Fimd.ExitLengths[i] = -1;
            }
    }

    // ------------------------------------------------------------------------
    // Heat

    public const int OverlyingHeat = 20;
    public const int CollisionHeat = 50000;
    public const int FusionPoint = 1000000000;

    public static int HeatSum(int h1, int h2)
    {
        var h = h1 + h2;
        if (h > FusionPoint) return FusionPoint;
        return h;
    }

    public static int FindSubmapHeat(ConnectedSubmap sub)
    {
        var heat = 0;
        sub.Bounds = Geometry.EmptyCuboid();
        foreach (var R in sub.Rooms())
        {
            heat = HeatSum(heat, FindRoomHeat(R, sub.ForSession));
            Geometry.AdjustCuboid(ref sub.Bounds, R.Fimd.Position);
        }

        var collisions = sub.Superpositions;
        while (collisions >= 1000)
        {
            heat = HeatSum(heat, 1000 * CollisionHeat);
            collisions -= 1000;
        }
        heat = HeatSum(heat, collisions * CollisionHeat);
        if (heat == FusionPoint) heat = FusionPoint + sub.Superpositions;
        sub.Heat = heat;
        return heat;
    }

    public static int FindRoomHeat(FauxInstance R, IndexSession session)
    {
        var h = 0;
        for (var i = 0; i < LatticeDirections; i++) h += FindExitHeat(R, i, session);
        return h;
    }

    public const int AngularMultiplier = 50;

    /// <summary>How much geometric distortion an exit has in the current layout.</summary>
    public static int FindExitHeat(FauxInstance from, int exit, IndexSession session)
    {
        session.Calc.DrognasSpent++;

        var to = ReadSmap(from, exit, session);
        if (to is null) return 0; /* if there's no exit this way, there's no heat */

        if (from == to) return 0; /* an exit from a room to itself doesn't show on the map */

        if (DirectionIsAlongLattice(exit, session) == false) return 0; /* IN, OUT generate no heat */

        var D = Geometry.VecMinus(to.Fimd.Position, from.Fimd.Position);

        if (Geometry.VecEq(D, Geometry.ZeroVector)) return CollisionHeat; /* the two rooms have collided! */

        var E = DirectionAsVector(exit, session);
        var distanceDistortion = Geometry.VecLengthSquared(Geometry.VecMinus(E, D));
        if (distanceDistortion == 0) return 0; /* perfect placement */
        var angularDistortion = (int)(AngularMultiplier * Geometry.VecAngularSeparation(E, D));
        var overlyingPenalty = 0;
        if (angularDistortion == 0 && Geometry.VecEq(E, Geometry.ZeroVector) == false)
        {
            var P = from.Fimd.Position;
            var n = 1;
            P = Geometry.VecPlus(P, E);
            while (n++ < 20 && Geometry.VecEq(P, to.Fimd.Position) == false)
            {
                if (OccupiedInSubmap(from.Fimd.Submap!, P) > 0)
                    overlyingPenalty += OverlyingHeat;
                P = Geometry.VecPlus(P, E);
            }
        }
        return angularDistortion + distanceDistortion + overlyingPenalty;
    }

    /// <summary>Whether the destination lies along a multiple of the exit vector from the origin.</summary>
    public static bool ExitAligned(FauxInstance from, int exit, IndexSession session)
    {
        session.Calc.DrognasSpent++;

        var to = ReadSmap(from, exit, session);
        if (to is null) return true; /* at any rate, not misaligned */
        if (from == to) return true; /* ditto */
        if (DirectionIsAlongLattice(exit, session) == false) return true; /* IN, OUT are always aligned */

        var D = Geometry.VecMinus(to.Fimd.Position, from.Fimd.Position);
        if (Geometry.VecEq(D, Geometry.ZeroVector)) return true; /* bad, but not for alignment reasons */

        var E = DirectionAsVector(exit, session);
        var angularDistortion = (int)(AngularMultiplier * Geometry.VecAngularSeparation(E, D));
        if (angularDistortion == 0) return true;
        return false;
    }

    // ------------------------------------------------------------------------
    // Subdividing our submap

    public static void PositionSubmap(ConnectedSubmap sub)
    {
        var session = sub.ForSession;
        var f = session.F;
        var da = session.Module.SpatialMapDA;
        int initialHeat = FindSubmapHeat(sub), initialSpending = session.Calc.DrognasSpent;
        f.LogIf(da, "\nPOSITIONING submap %d: initial heat %d", sub.AllocationId, sub.Heat);
        if (sub.Heat == 0) f.LogIf(da, ": nothing to do");
        if (f.DebuggingLog.AspectSwitchedOn(da))
        {
            var n = 0;
            foreach (var R in sub.Rooms())
            {
                if ((n++) % 8 == 0) f.Log("\n    ");
                f.Log(" %S", FauxInstances.GetName(R));
            }
            f.Log("\n");
        }
        if (sub.Heat > 0)
        {
            CoolSubmap(sub);
            FindSubmapHeat(sub);
            if (sub.Heat > 0)
            {
                AttemptToDivide(sub, session);
                FindSubmapHeat(sub);
            }
            f.LogIf(da, "\nPOSITIONING submap %d done: cooled by %d to %d " +
                "at cost of %d drognas\n\n",
                sub.AllocationId, initialHeat - sub.Heat, sub.Heat,
                session.Calc.DrognasSpent - initialSpending);
        }
    }

    private static void AttemptToDivide(ConnectedSubmap sub, IndexSession session)
    {
        var m = session.Module;
        var f = session.F;
        var da = m.SpatialMapDA;
        int Z1Number = m.UniqueZNumber++, Z2Number = m.UniqueZNumber++;
        var initialSpending = session.Calc.DrognasSpent;
        var found = WorkOutOptimalCutpoint(sub, out var divF1, out var divT1, out var divDir1,
            out var divF2, out var divT2, out var divDir2);
        session.Calc.CutpointSpending += session.Calc.DrognasSpent - initialSpending;
        if (found)
        {
            // Set the zone numbers throughout the two soon-to-be zones
            int Z1Count = 0, Z2Count = 0;
            if (divF2 is not null)
            {
                var predivisionSpending = session.Calc.DrognasSpent;
                DivideIntoZonesTwocut(divF1!, divT1!, divF2, divT2!, Z1Number, Z2Number, session);
                foreach (var R in sub.Rooms())
                {
                    if (R.Fimd.Zone == Z1Number) Z1Count++;
                    if (R.Fimd.Zone == Z2Number) Z2Count++;
                }
                f.LogIf(da, "Making a double cut: %S %s to %S and %S %s to %S at cost %d\n",
                    FauxInstances.GetName(divF1),
                    UsualInformDirectionName(divDir1, session),
                    FauxInstances.GetName(divT1),
                    FauxInstances.GetName(divF2),
                    UsualInformDirectionName(divDir2, session),
                    FauxInstances.GetName(divT2),
                    session.Calc.DrognasSpent - predivisionSpending);
                session.Calc.DivisionSpending += session.Calc.DrognasSpent - predivisionSpending;
            }
            else
            {
                var predivisionSpending = session.Calc.DrognasSpent;
                DivideIntoZonesOnecut(sub, divF1!, divT1!, out Z1Count, out Z2Count, Z1Number, Z2Number, session);
                f.LogIf(da, "Making a single cut: %S %s to %S at cost %d\n",
                    FauxInstances.GetName(divF1),
                    UsualInformDirectionName(divDir1, session),
                    FauxInstances.GetName(divT1),
                    session.Calc.DrognasSpent - predivisionSpending);
                session.Calc.DivisionSpending += session.Calc.DrognasSpent - predivisionSpending;
            }
            f.LogIf(da, "This produces two zones of sizes %d and %d\n", Z1Count, Z2Count);

            // Divide the submap into zones, recurse to position those, then merge back
            var Zone1 = NewSubmap(sub.ForSession);
            var Zone2 = NewSubmap(sub.ForSession);
            CreateSubmapsFromZones(sub, Z1Number, Zone1, Z2Number, Zone2);
            f.LogIf(da, "Zone 1 becomes submap %d; zone 2 becomes submap %d\n",
                Zone1.AllocationId, Zone2.AllocationId);
            Streams.Indent(f.DebugLog);
            PositionSubmap(Zone1);
            PositionSubmap(Zone2);
            Streams.Outdent(f.DebugLog);
            CreateZonesFromSubmaps(sub, Z1Number, Zone1, Z2Number, Zone2);
            f.LogIf(da, "Destroying submaps %d and %d\n", Zone1.AllocationId, Zone2.AllocationId);
            DestroySubmap(Zone1);
            DestroySubmap(Zone2);

            // Slide the two former zones together along the F1-to-T1 line, minimising heat
            var preslideSpending = session.Calc.DrognasSpent;
            var Axis = DirectionAsVector(divDir1, session);

            var worstCaseLength = 0;
            foreach (var _ in sub.Rooms()) worstCaseLength++;
            worstCaseLength--;

            int L, coolestL = 1, coolestTemperature = -1;
            for (L = 1; L <= worstCaseLength; L++)
            {
                SaveComponentPositions(sub);
                DisplaceZone2(sub, divF1!, divT1!, divDir1, Axis, L, Z2Number);
                var h = FindSubmapHeat(sub);
                if (h < coolestTemperature || coolestTemperature == -1)
                {
                    coolestTemperature = h;
                    coolestL = L;
                }
                RestoreComponentPositions(sub);
                if (coolestTemperature >= 0 && coolestTemperature < CollisionHeat &&
                    L == CapOnSlideLengths)
                    break;
            }
            f.LogIf(da, "Optimal axis length for cut-exit is %d (heat %d), at cost %d.\n",
                coolestL, coolestTemperature, session.Calc.DrognasSpent - preslideSpending);
            session.Calc.SlideSpending += session.Calc.DrognasSpent - preslideSpending;
            L = coolestL;
            DisplaceZone2(sub, divF1!, divT1!, divDir1, Axis, L, Z2Number);
            if (FindSubmapHeat(sub) > 0) RadiateSubmap(sub);
        }
        else
        {
            // Position this indivisible component
            if (FindSubmapHeat(sub) > 0)
            {
                QuenchSubmap(sub, null, null);
                if (FindSubmapHeat(sub) > 0)
                {
                    DiffuseSubmap(sub);
                    if (FindSubmapHeat(sub) > 0)
                    {
                        QuenchSubmap(sub, null, null);
                        if (FindSubmapHeat(sub) > 0)
                        {
                            RadiateSubmap(sub);
                            if (FindSubmapHeat(sub) >= CollisionHeat)
                                ExplodeSubmap(sub);
                        }
                    }
                }
            }
        }
    }

    public const int CapOnSlideLengths = 10;

    /// <summary>
    /// Slides the rooms which came from zone 2 so that T1 lies along the axis from F1 at
    /// length <paramref name="L"/>.
    /// </summary>
    private static void DisplaceZone2(ConnectedSubmap sub, FauxInstance divF1, FauxInstance divT1,
        int divDir1, Vector Axis, int L, int Z2Number)
    {
        divF1.Fimd.ExitLengths[divDir1] = L;
        var D = Geometry.VecPlus(
            Geometry.VecScale(L, Axis),
            Geometry.VecMinus(divF1.Fimd.Position, divT1.Fimd.Position));
        foreach (var Z2 in sub.Rooms())
            if (Z2.Fimd.Zone == Z2Number)
                TranslateRoom(Z2, D);
    }

    // ------------------------------------------------------------------------
    // Finding how to divide

    public const int ExplorationRecords = 3;
    public const int BestOnecutEr = 0;
    public const int BestParallelTwocutEr = 1;
    public const int BestTwocutEr = 2;
    public const int ClipboardSize = 3;
    public const int MinOnecutZoneSize = 2;
    public const int MinTwocutZoneSize = 3;

    /// <summary>The workspace for the cutpoint search, shared among all explorers.</summary>
    private sealed class CutpointRecords
    {
        public readonly int[] BestSpread = new int[ExplorationRecords];
        public readonly FauxInstance?[] BestFrom1 = new FauxInstance?[ExplorationRecords];
        public readonly FauxInstance?[] BestTo1 = new FauxInstance?[ExplorationRecords];
        public readonly int[] BestDir1 = new int[ExplorationRecords];
        public readonly FauxInstance?[] BestFrom2 = new FauxInstance?[ExplorationRecords];
        public readonly FauxInstance?[] BestTo2 = new FauxInstance?[ExplorationRecords];
        public readonly int[] BestDir2 = new int[ExplorationRecords];
    }

    /// <summary>A clipboard of contacts made by a team of explorers.</summary>
    private sealed class Clipboard
    {
        public readonly int[] Generation = [-1, -1, -1];
        public readonly FauxInstance?[] From = new FauxInstance?[ClipboardSize];
        public readonly FauxInstance?[] To = new FauxInstance?[ClipboardSize];
        public readonly int[] Dir = [-1, -1, -1];
    }

    public static bool WorkOutOptimalCutpoint(ConnectedSubmap sub,
        out FauxInstance? from, out FauxInstance? to, out int way,
        out FauxInstance? from2, out FauxInstance? to2, out int way2)
    {
        var session = sub.ForSession;
        from = null; to = null; way = -1; from2 = null; to2 = null; way2 = -1;
        FauxInstance? first = null; var size = 0;

        // Find the size of and first room in the submap, and give all rooms generation 0
        foreach (var R in sub.Rooms())
        {
            R.Fimd.Zone = 0; /* i.e., not yet given a generation */
            size++;
            first ??= R;
        }
        if (size == 0) return false;
        first!.Fimd.Zone = 1;

        var records = new CutpointRecords();
        var outer = new Clipboard();
        for (var i = 0; i < ExplorationRecords; i++)
        {
            records.BestSpread[i] = size + 1; /* an impossibly high value */
            records.BestFrom1[i] = null; records.BestTo1[i] = null; records.BestDir1[i] = -1;
            records.BestFrom2[i] = null; records.BestTo2[i] = null; records.BestDir2[i] = -1;
        }

        AssignGenerationCount(first, null, size, records, outer, session);

        // Look at the results and return connections to cut, if any look good enough
        if ((size - records.BestSpread[BestOnecutEr]) / 2 >= MinOnecutZoneSize)
        {
            from = records.BestFrom1[BestOnecutEr];
            to = records.BestTo1[BestOnecutEr];
            way = records.BestDir1[BestOnecutEr];
            return true;
        }
        if ((size - records.BestSpread[BestParallelTwocutEr]) / 2 >= MinTwocutZoneSize)
        {
            from = records.BestFrom1[BestParallelTwocutEr];
            to = records.BestTo1[BestParallelTwocutEr];
            way = records.BestDir1[BestParallelTwocutEr];
            from2 = records.BestFrom2[BestParallelTwocutEr];
            to2 = records.BestTo2[BestParallelTwocutEr];
            way2 = records.BestDir2[BestParallelTwocutEr];
            return true;
        }
        if ((size - records.BestSpread[BestTwocutEr]) / 2 >= MinTwocutZoneSize)
        {
            from = records.BestFrom1[BestTwocutEr];
            to = records.BestTo1[BestTwocutEr];
            way = records.BestDir1[BestTwocutEr];
            from2 = records.BestFrom2[BestTwocutEr];
            to2 = records.BestTo2[BestTwocutEr];
            way2 = records.BestDir2[BestTwocutEr];
            return true;
        }
        return false;
    }

    /// <summary>
    /// Spreads generation counts out through the submap from <paramref name="at"/>,
    /// recording contacts and candidate cuts; returns the number of rooms visited.
    /// </summary>
    private static int AssignGenerationCount(FauxInstance at, FauxInstance? from, int size,
        CutpointRecords records, Clipboard contacts, IndexSession session)
    {
        var f = session.F;
        var roomsVisited = 0;
        var generation = at.Fimd.Zone;
        Streams.Indent(f.DebugLog);
        for (var pass = 0; pass < 2; pass++)
        {
            var lockingToNeighbours = pass == 0;
            for (var i = 0; i < LatticeDirections; i++)
            {
                var T = lockingToNeighbours ? ReadSlock(at, i, session) : ReadSmap(at, i, session);
                if (T is null) continue;

                // Exclude generating this way if we don't need to
                if (T == at || T == from) continue;
                var TGeneration = T.Fimd.Zone;
                if (TGeneration >= generation) continue;
                if (TGeneration > 0 && TGeneration < generation)
                {
                    ContactMade(contacts, TGeneration, at, T, i);
                    continue;
                }

                // Actually generate this way
                var inner = new Clipboard();
                T.Fimd.Zone = generation + 1;
                var roomsExploredInTheBeyond = AssignGenerationCount(T, at, size, records, inner, session);
                roomsVisited += roomsExploredInTheBeyond;

                // Copy interesting items from the returning team's clipboard to ours
                for (var j = 0; j < ClipboardSize; j++)
                {
                    var observedGeneration = inner.Generation[j];
                    if (observedGeneration > 0 && observedGeneration < generation)
                        ContactMade(contacts, observedGeneration, inner.From[j], inner.To[j], inner.Dir[j]);
                }
                if (lockingToNeighbours == false)
                {
                    // Consider this link as a potential cut-position
                    var noContactsFound = 0;
                    for (var j = 0; j < ClipboardSize; j++)
                        if (inner.Generation[j] > 0)
                            noContactsFound++;

                    if (noContactsFound < ClipboardSize)
                    {
                        var spread = size - 2 * roomsExploredInTheBeyond;
                        if (spread < 0) spread = -spread;
                        if (noContactsFound == 0)
                        {
                            // Cutting on this link would disconnect the submap
                            if (spread < records.BestSpread[BestOnecutEr])
                            {
                                records.BestSpread[BestOnecutEr] = spread;
                                records.BestFrom1[BestOnecutEr] = at;
                                records.BestTo1[BestOnecutEr] = T;
                                records.BestDir1[BestOnecutEr] = i;
                            }
                        }
                        else if (noContactsFound == 1)
                        {
                            // Cutting on this link and the contact found would disconnect the submap
                            if (ReadSlock(inner.From[0], inner.Dir[0], session) == inner.To[0]) break;
                            var r = BestTwocutEr;
                            if (inner.Dir[0] == i || inner.Dir[0] == Opposite(i, session))
                                r = BestParallelTwocutEr;
                            if (spread < records.BestSpread[r])
                            {
                                records.BestSpread[r] = spread;
                                records.BestFrom1[r] = at; records.BestTo1[r] = T; records.BestDir1[r] = i;
                                records.BestFrom2[r] = inner.From[0];
                                records.BestTo2[r] = inner.To[0];
                                records.BestDir2[r] = inner.Dir[0];
                            }
                        }
                    }
                }
            }
        }
        Streams.Outdent(f.DebugLog);
        return roomsVisited + 1;
    }

    /// <summary>
    /// Puts a contact onto a clipboard, kept in ascending order of generation, if there
    /// is room or it is interesting enough.
    /// </summary>
    private static void ContactMade(Clipboard contacts, int observedGeneration,
        FauxInstance? observedFrom, FauxInstance? observedTo, int observedDir)
    {
        for (var k = 0; k < ClipboardSize; k++)
            if (contacts.Generation[k] == -1 || observedGeneration <= contacts.Generation[k])
            {
                for (var l = ClipboardSize - 1; l > k; l--)
                {
                    contacts.Generation[l] = contacts.Generation[l - 1];
                    contacts.From[l] = contacts.From[l - 1]; contacts.To[l] = contacts.To[l - 1];
                    contacts.Dir[l] = contacts.Dir[l - 1];
                }
                contacts.Generation[k] = observedGeneration;
                contacts.From[k] = observedFrom; contacts.To[k] = observedTo;
                contacts.Dir[k] = observedDir;
                break;
            }
    }

    // ------------------------------------------------------------------------
    // Zones 1 and 2 for a single cut

    public static bool DivideIntoZonesOnecut(ConnectedSubmap sub, FauxInstance R1, FauxInstance R2,
        out int Z1Count, out int Z2Count, int Z1, int Z2, IndexSession session)
    {
        if (R1 == R2) InternalErrorException.Raise("can't divide", "inter/index-module/Chapter 4/Spatial Map.w", 1737);
        foreach (var R in sub.Rooms()) R.Fimd.Zone = 0;
        R1.Fimd.Zone = Z1; R2.Fimd.Zone = Z2;
        Z1Count = 0; Z2Count = 0;
        var contacts = 0;
        Z1Count = DivideIntoZonesOnecutR(R1, null, R1, R2, ref contacts, session);
        if (contacts > 0) return false;
        Z2Count = DivideIntoZonesOnecutR(R2, null, R2, R1, ref contacts, session);
        foreach (var R in sub.Rooms())
            if (R.Fimd.Zone == 0)
                R.Fimd.Zone = Z1;
        if (R1.Fimd.Zone == Z1 && R2.Fimd.Zone == Z2 && Z1Count > 1 && Z2Count > 1) return true;
        return false;
    }

    public static int DivideIntoZonesOnecutR(FauxInstance at, FauxInstance? from,
        FauxInstance ourCapital, FauxInstance foreignCapital, ref int borders, IndexSession session)
    {
        var roomsVisited = 0;
        var ourZone = at.Fimd.Zone;
        for (var pass = 0; pass < 2; pass++)
            for (var i = 0; i < LatticeDirections; i++)
            {
                var T = pass == 0 ? ReadSlock(at, i, session) : ReadSmap(at, i, session);
                if (T is null) continue;
                // Consider whether to spread the zone to room T
                int TZone = T.Fimd.Zone, foreignZone = foreignCapital.Fimd.Zone;
                if (TZone == ourZone) continue;
                if (at == ourCapital && T == foreignCapital) continue;
                if (at == foreignCapital && T == ourCapital) continue;
                if (TZone == foreignZone) { borders++; continue; }
                T.Fimd.Zone = ourZone;
                roomsVisited +=
                    DivideIntoZonesOnecutR(T, at, ourCapital, foreignCapital, ref borders, session);
            }
        return roomsVisited + 1;
    }

    // ------------------------------------------------------------------------
    // Zones 1 and 2 for a double cut

    public static void DivideIntoZonesTwocut(FauxInstance divF1, FauxInstance divT1,
        FauxInstance otherF, FauxInstance divT2, int Z1, int Z2, IndexSession session)
    {
        var sub = divF1.Fimd.Submap!;
        foreach (var R in sub.Rooms()) R.Fimd.Zone = 0;
        divF1.Fimd.Zone = Z1; divT1.Fimd.Zone = Z2;
        DivideIntoZonesTwocutR(divF1, divF1, divT1, otherF, divT2, session);
        DivideIntoZonesTwocutR(divT1, divF1, divT1, otherF, divT2, session);
    }

    public static void DivideIntoZonesTwocutR(FauxInstance at, FauxInstance notX1,
        FauxInstance notY1, FauxInstance notX2, FauxInstance notY2, IndexSession session)
    {
        var Z = at.Fimd.Zone;
        for (var pass = 0; pass < 2; pass++)
            for (var i = 0; i < LatticeDirections; i++)
            {
                var T = pass == 0 ? ReadSlock(at, i, session) : ReadSmap(at, i, session);
                if (T is null) continue;
                // Consider once again whether to spread the zone to room T
                if (T != at && T.Fimd.Zone == 0)
                {
                    if ((at == notX1 && T == notY1) || (at == notY1 && T == notX1))
                        continue;
                    if ((at == notX2 && T == notY2) || (at == notY2 && T == notX2))
                        continue;
                    T.Fimd.Zone = Z;
                    DivideIntoZonesTwocutR(T, notX1, notY1, notX2, notY2, session);
                }
            }
    }

    // ------------------------------------------------------------------------
    // Tactics

    public static void SaveComponentPositions(ConnectedSubmap sub)
    {
        foreach (var R in sub.Rooms())
            R.Fimd.SavedGridpos = R.Fimd.Position;
    }

    public static void RestoreComponentPositions(ConnectedSubmap sub)
    {
        foreach (var R in sub.Rooms())
            SetRoomPosition(R, R.Fimd.SavedGridpos);
    }

    // ------------------------------------------------------------------------
    // The cooling tactic

    public static void CoolSubmap(ConnectedSubmap sub)
    {
        var session = sub.ForSession;
        var f = session.F;
        var da = session.Module.SpatialMapDA;
        int initialHeat = FindSubmapHeat(sub), initialSpending = session.Calc.DrognasSpent;
        f.LogIf(da, "\nTACTIC: Cooling submap %d: initial heat %d\n", sub.AllocationId, sub.Heat);
        var heatBeforeRound = initialHeat;
        var rounds = 0;
        while (true)
        {
            f.LogIf(da, "Cooling round %d.\n", ++rounds);
            foreach (var R in sub.Rooms()) R.Fimd.Cooled = false;
            SaveComponentPositions(sub);
            foreach (var R in sub.Rooms()) CoolComponentFrom(sub, R);
            FindSubmapHeat(sub);
            if (sub.Heat == 0) break;
            if (sub.Heat >= heatBeforeRound)
            {
                RestoreComponentPositions(sub);
                FindSubmapHeat(sub);
                f.LogIf(da, "Cooling round %d raised heat, so undone.\n", rounds);
                break;
            }
            else
            {
                f.LogIf(da, "Cooling round %d leaves penalty %d.\n", rounds, sub.Heat);
            }
            heatBeforeRound = sub.Heat;
        }
        f.LogIf(da,
            "Cooling submap %d done (%d round(s)): cooled by %d at cost of %d drognas\n\n",
            sub.AllocationId, rounds,
            initialHeat - sub.Heat, session.Calc.DrognasSpent - initialSpending);
        session.Calc.CoolingSpending += session.Calc.DrognasSpent - initialSpending;
    }

    public static void CoolComponentFrom(ConnectedSubmap sub, FauxInstance? R)
    {
        if (R!.Fimd.Cooled) return;
        var session = sub.ForSession;
        R.Fimd.Cooled = true;

        var exitHeats = new int[FauxInstances.MaxDirections];
        var exitRooms = new FauxInstance?[FauxInstances.MaxDirections];
        // Find the exits from this room and their current heats
        for (var i = 0; i < LatticeDirections; i++)
        {
            exitHeats[i] = FindExitHeat(R, i, session);
            exitRooms[i] = ReadSmap(R, i, session);
        }
        // Iteratively cool as many exits as possible
        while (true)
        {
            var exitsCooled = 0;
            for (var i = 0; i < LatticeDirections; i++)
                if (exitHeats[i] > 0)
                {
                    for (var j = 0; j < LatticeDirections; j++)
                        if (exitHeats[j] == 0 && exitRooms[i] == exitRooms[j])
                        {
                            exitHeats[i] = 0; exitsCooled++;
                        }
                    if (exitHeats[i] > 0)
                    {
                        CoolExit(R, i, session);
                        exitHeats[i] = 0; exitsCooled++;
                        CoolComponentFrom(sub, exitRooms[i]);
                        for (var j = 0; j < LatticeDirections; j++)
                            if (exitHeats[j] > 0 && exitRooms[i] == exitRooms[j])
                            {
                                exitHeats[j] = 0; exitsCooled++;
                            }
                    }
                }
            if (exitsCooled == 0) break;
        }
    }

    public static void UndoCoolExit(IndexSession session)
    {
        var m = session.Module;
        MoveRoomTo(m.SavedTo!, m.SavedPosition, session);
        session.F.LogIf(m.SpatialMapWorkingsDA, "Undoing move of %S\n", FauxInstances.GetName(m.SavedTo));
    }

    /// <summary>Moves the destination of an exit to where the exit has heat 0.</summary>
    public static void CoolExit(FauxInstance R, int exit, IndexSession session)
    {
        var m = session.Module;
        var to = ReadSmap(R, exit, session);
        m.SavedTo = to; m.SavedPosition = to!.Fimd.Position;

        var D = DirectionAsVector(exit, session);

        var length = R.Fimd.ExitLengths[exit];
        var N = Geometry.VecPlus(R.Fimd.Position, Geometry.VecScale(length, D));

        if (Geometry.VecEq(to.Fimd.Position, N)) return;

        MoveRoomTo(m.SavedTo!, N, session);
        session.F.LogIf(m.SpatialMapWorkingsDA, "Moving %S %s from %S: now at (%d,%d,%d)\n",
            FauxInstances.GetName(to), FindIconLabel(exit, session),
            FauxInstances.GetName(R), N.X, N.Y, N.Z);
    }

    // ------------------------------------------------------------------------
    // The quenching tactic

    public static void QuenchSubmap(ConnectedSubmap sub, FauxInstance? avoid1, FauxInstance? avoid2)
    {
        var session = sub.ForSession;
        var f = session.F;
        var da = session.Module.SpatialMapDA;
        var dw = session.Module.SpatialMapWorkingsDA;
        int initialHeat = FindSubmapHeat(sub), initialSpending = session.Calc.DrognasSpent;
        f.LogIf(da, "\nTACTIC: Quenching submap %d: initial heat %d\n", sub.AllocationId, sub.Heat);
        int heat = sub.Heat, lastHeat = sub.Heat + 1, rounds = 0;
        while (heat < lastHeat)
        {
            f.LogIf(da, "Quenching round %d begins with heat at %d.\n", ++rounds, heat);
            Streams.Indent(f.DebugLog);
            lastHeat = heat;
            var successes = 0;
            foreach (var R in sub.Rooms())
            {
                for (var i = 0; i < LatticeDirections; i++)
                    if (FindExitHeat(R, i, session) > 0)
                    {
                        // Attempt to quench this heated link
                        var T = ReadSmap(R, i, session);
                        if (T == avoid1 && R == avoid2) continue;
                        if (T == avoid2 && R == avoid1) continue;
                        f.LogIf(dw, "Quenching %S %s to %S.\n",
                            FauxInstances.GetName(R), FindIconLabel(i, session),
                            FauxInstances.GetName(T));
                        CoolExit(R, i, session);
                        var h = FindSubmapHeat(sub);
                        if (h >= heat)
                        {
                            UndoCoolExit(session);
                            f.LogIf(dw, "Undoing: would have resulted in heat %d\n", h);
                        }
                        else
                        {
                            heat = h;
                            f.LogIf(dw, "Accepting: reduces heat to %d\n", h);
                            successes++;
                        }
                    }
            }
            Streams.Outdent(f.DebugLog);
            f.LogIf(da, "Quenching round %d had %d success(es).\n", rounds, successes);
        }
        f.LogIf(da, "Quenching submap %d done: cooled by %d at cost of %d drognas\n",
            sub.AllocationId, initialHeat - sub.Heat,
            session.Calc.DrognasSpent - initialSpending);
        session.Calc.QuenchingSpending += session.Calc.DrognasSpent - initialSpending;
    }

    // ------------------------------------------------------------------------
    // The diffusion tactic

    public static void DiffuseSubmap(ConnectedSubmap sub)
    {
        var session = sub.ForSession;
        var f = session.F;
        var da = session.Module.SpatialMapDA;
        var dw = session.Module.SpatialMapWorkingsDA;
        int initialHeat = FindSubmapHeat(sub), initialSpending = session.Calc.DrognasSpent;
        f.LogIf(da, "\nTACTIC: Diffusing submap %d: initial heat %d\n", sub.AllocationId, sub.Heat);
        int heat = sub.Heat, lastHeat = sub.Heat + 1, rounds = 0;
        while (heat < lastHeat)
        {
            f.LogIf(da, "Diffusion round %d with heat at %d.\n", ++rounds, heat);
            Streams.Indent(f.DebugLog);
            lastHeat = heat;
            foreach (var R in sub.Rooms())
            {
                for (var i = 0; i < LatticeDirections; i++)
                {
                    var T = ReadSmap(R, i, session);
                    if (T is null) continue;
                    // Try diffusion along this link
                    var L = R.Fimd.ExitLengths[i];
                    if (L > -1)
                    {
                        f.LogIf(dw, "Lengthening %S %s to %S to %d.\n",
                            FauxInstances.GetName(R), FindIconLabel(i, session),
                            FauxInstances.GetName(T), L + 1);
                        Streams.Indent(f.DebugLog);
                        SaveComponentPositions(sub);

                        var O = R.Fimd.Position;
                        R.Fimd.ExitLengths[i] = L + 1;
                        CoolExit(R, i, session);
                        var D = Geometry.VecMinus(R.Fimd.Position, O);
                        foreach (var S in sub.Rooms()) S.Fimd.Zone = 1;
                        DiffuseAcross(R, T, session);
                        foreach (var S in sub.Rooms())
                            if (S.Fimd.Zone == 2 && S != R)
                                TranslateRoom(S, D);
                        FindSubmapHeat(sub);

                        if (sub.Heat >= heat)
                        {
                            RestoreComponentPositions(sub);
                            R.Fimd.ExitLengths[i] = L;
                            FindSubmapHeat(sub);
                            f.LogIf(dw, "Lengthening left heat undecreased at %d.\n", sub.Heat);
                            Streams.Outdent(f.DebugLog);
                        }
                        else
                        {
                            f.LogIf(dw, "Lengthening reduced heat to %d.\n", sub.Heat);
                            heat = sub.Heat;
                            Streams.Outdent(f.DebugLog);
                            break;
                        }
                    }
                }
            }
            Streams.Outdent(f.DebugLog);
        }
        f.LogIf(da, "Diffusing submap %d done after %d round(s): " +
            "cooled by %d at cost of %d drognas\n",
            sub.AllocationId, rounds,
            initialHeat - sub.Heat, session.Calc.DrognasSpent - initialSpending);
        session.Calc.DiffusionSpending += session.Calc.DrognasSpent - initialSpending;
    }

    /// <summary>Expands zone 2 to include rooms connected by cold links, except <paramref name="avoiding"/>.</summary>
    public static void DiffuseAcross(FauxInstance at, FauxInstance avoiding, IndexSession session)
    {
        at.Fimd.Zone = 2;
        for (var i = 0; i < LatticeDirections; i++)
        {
            var T = ReadSlock(at, i, session);
            if (T is not null && T.Fimd.Zone == 1) DiffuseAcross(T, avoiding, session);
        }
        for (var i = 0; i < LatticeDirections; i++)
        {
            var T = ReadSmap(at, i, session);
            if (T is not null && T.Fimd.Zone == 1 && T != avoiding &&
                FindExitHeat(at, i, session) == 0)
                DiffuseAcross(T, avoiding, session);
        }
    }

    // ------------------------------------------------------------------------
    // The radiation tactic

    public const int MaxRadiationDistance = 5;

    public static void RadiateSubmap(ConnectedSubmap sub)
    {
        var session = sub.ForSession;
        var f = session.F;
        var da = session.Module.SpatialMapDA;
        var dw = session.Module.SpatialMapWorkingsDA;
        int initialHeat = FindSubmapHeat(sub), initialSpending = session.Calc.DrognasSpent;
        f.LogIf(da, "\nTACTIC: Radiating submap %d: initial heat %d\n", sub.AllocationId, sub.Heat);
        int heat = sub.Heat, lastHeat = sub.Heat + 1, rounds = 0;
        while (heat < lastHeat)
        {
            f.LogIf(da, "Radiation round %d with heat at %d.\n", ++rounds, heat);
            Streams.Indent(f.DebugLog);
            lastHeat = heat;
            foreach (var R in sub.Rooms())
            {
                for (var i = 0; i < LatticeDirections; i++)
                {
                    var T = ReadSmap(R, i, session);
                    if (T is not null && ExitAligned(R, i, sub.ForSession) == false)
                        AttemptToRadiate(sub, R, i, T, ref heat, session);
                }
            }
            Streams.Outdent(f.DebugLog);
        }
        FindSubmapHeat(sub);
        f.LogIf(da, "Radiating submap %d done after %d round(s): " +
            "cooled by %d at cost of %d drognas\n",
            sub.AllocationId, rounds,
            initialHeat - sub.Heat, session.Calc.DrognasSpent - initialSpending);
        session.Calc.RadiationSpending += session.Calc.DrognasSpent - initialSpending;
    }

    /// <summary>Tries translations of the R end of a misaligned link, hoping to align it with the T end.</summary>
    private static void AttemptToRadiate(ConnectedSubmap sub, FauxInstance R, int i, FauxInstance T,
        ref int heat, IndexSession session)
    {
        var f = session.F;
        var dw = session.Module.SpatialMapWorkingsDA;
        f.LogIf(dw, "Map misaligned on %S %s to %S.\n",
            FauxInstances.GetName(R), FindIconLabel(i, session),
            FauxInstances.GetName(T));
        Streams.Indent(f.DebugLog);
        var O = R.Fimd.Position;
        for (var j = 0; j < LatticeDirections; j++)
        {
            var E = DirectionAsVector(j, session);
            for (var L = 1; L <= MaxRadiationDistance; L++)
            {
                var D = Geometry.VecScale(L, E);
                SetRoomPosition(R, Geometry.VecPlus(O, D));
                if (ExitAligned(R, i, sub.ForSession))
                {
                    // Radiation is geometrically possible here
                    f.LogIf(dw, "Aligned at offset %d, %d, %d\n", D.X, D.Y, D.Z);
                    SaveComponentPositions(sub);
                    foreach (var S in sub.Rooms()) S.Fimd.Zone = 1;
                    RadiateAcross(R, T, j, session);
                    foreach (var S in sub.Rooms())
                        if (S.Fimd.Zone == 2 && S != R)
                        {
                            f.LogIf(dw, "Comoving %S\n", FauxInstances.GetName(S));
                            TranslateRoom(S, D);
                        }
                    FindSubmapHeat(sub);
                    if (sub.Heat >= heat)
                    {
                        RestoreComponentPositions(sub);
                        f.LogIf(dw, "Radiating left heat undecreased at %d.\n", sub.Heat);
                    }
                    else
                    {
                        f.LogIf(dw, "Radiating reduced heat to %d.\n", sub.Heat);
                        heat = sub.Heat;
                        goto Escape;
                    }
                }
            }
            SetRoomPosition(R, O);
        }
    Escape:
        Streams.Outdent(f.DebugLog);
    }

    /// <summary>
    /// Moves a clump of R's neighbours along with it, bounded by links in the radiation
    /// direction or its opposite.
    /// </summary>
    public static void RadiateAcross(FauxInstance at, FauxInstance avoiding, int notThisWay, IndexSession session)
    {
        at.Fimd.Zone = 2;
        var notThisWayEither = Opposite(notThisWay, session);
        for (var i = 0; i < LatticeDirections; i++)
        {
            var T = ReadSlock(at, i, session);
            if (T is not null && T.Fimd.Zone == 1)
                RadiateAcross(T, avoiding, notThisWay, session);
        }
        for (var i = 0; i < LatticeDirections; i++)
        {
            var T = ReadSmap(at, i, session);
            if (T is not null && T.Fimd.Zone == 1 && T != avoiding &&
                i != notThisWay && i != notThisWayEither)
                RadiateAcross(T, avoiding, notThisWay, session);
        }
    }

    // ------------------------------------------------------------------------
    // The explosion tactic

    public const int MaxExplosionDistance = 3;

    public static void ExplodeSubmap(ConnectedSubmap sub)
    {
        var session = sub.ForSession;
        var f = session.F;
        var da = session.Module.SpatialMapDA;
        int initialHeat = FindSubmapHeat(sub), initialSpending = session.Calc.DrognasSpent;
        f.LogIf(da, "\nTACTIC: Exploding submap %d: initial heat %d\n", sub.AllocationId, sub.Heat);
        bool keepTrying = true; int moves = 0, explosionDistance = MaxExplosionDistance;
        while (keepTrying)
        {
            keepTrying = false;
            foreach (var R in sub.Rooms())
            {
                var At = R.Fimd.Position;
                if (OccupiedInSubmap(sub, At) >= 2)
                {
                    f.LogIf(da, "Collision: pushing %S away\n", FauxInstances.GetName(R));
                    var coldest = FusionPoint;
                    var Coldest = Geometry.Vec(explosionDistance + 1, 0, 0);
                    for (var x = -explosionDistance; x <= explosionDistance; x++)
                        for (var y = -explosionDistance; y <= explosionDistance; y++)
                        {
                            var V = Geometry.VecPlus(At, Geometry.Vec(x, y, 0));
                            if (V.X != 0 || V.Y != 0)
                            {
                                if (OccupiedInSubmap(sub, V) == 0)
                                {
                                    MoveRoomTo(R, V, session);
                                    var h = FindSubmapHeat(sub);
                                    if (h < coldest) { Coldest = V; coldest = h; }
                                }
                            }
                        }
                    if (coldest < FusionPoint)
                    {
                        MoveRoomTo(R, Geometry.VecPlus(At, Coldest), session);
                        f.LogIf(da, "Moving %S to blank offset (%d,%d,%d) for heat %d\n",
                            FauxInstances.GetName(R), Coldest.X, Coldest.Y, Coldest.Z, coldest);
                    }
                    else
                    {
                        explosionDistance++;
                    }
                    keepTrying = true;
                    moves++;
                    break;
                }
            }
        }
        FindSubmapHeat(sub);
        f.LogIf(da, "Exploding submap %d done after %d move(s): " +
            "cooled by %d at cost of %d drognas\n",
            sub.AllocationId, moves,
            initialHeat - sub.Heat, session.Calc.DrognasSpent - initialSpending);
        session.Calc.ExplosionSpending += session.Calc.DrognasSpent - initialSpending;
    }

    // ------------------------------------------------------------------------
    // Stage 3, positioning the components

    public const int MaxOffset = 1;

    /// <summary>(4) Positions the components, treated as rigid bodies, so that they do not overlap.</summary>
    private static void PositionComponentsInSpace(IndexSession session)
    {
        var f = session.F;
        var da = session.Module.SpatialMapDA;
        var ncom = 0;
        foreach (var _ in LiveSubmaps(session)) ncom++;
        var sorted = new ConnectedSubmap[ncom];

        // Sort the components into decreasing order of size
        foreach (var sub in LiveSubmaps(session)) sub.Positioned = false;
        var k = 0;
        foreach (var sub in LiveSubmaps(session)) sorted[k++] = sub;
        QSort.Sort(sorted, CompareComponents);

        ConnectedSubmap? previousMc = null;
        var drillSquareO = Geometry.ZeroVector;
        var drillSquareAt = Geometry.ZeroVector;
        var drillSquareSide = 0;
        var box = Geometry.EmptyCuboid();

        void PositionThisComponent(ConnectedSubmap sub)
        {
            if (previousMc is not null)
            {
                var xMax = box.Corner1.X - sub.Bounds.Corner0.X + 1;
                if (sub.Bounds.Population == 1 && ComponentIsIsolated(sub))
                {
                    // Use the drill-square strategy to place this component
                    f.LogIf(da, "Component %d (size %d): drill square strategy\n",
                        sub.AllocationId, sub.Bounds.Population);
                    if (drillSquareSide == 0)
                    {
                        drillSquareO = Geometry.Vec(box.Corner1.X + 1, box.Corner0.Y, BenchmarkLevel(session));
                        drillSquareAt = drillSquareO;
                        var N = 0;
                        foreach (var sing in LiveSubmaps(session))
                            if (sing.Bounds.Population == 1 && ComponentIsIsolated(sing))
                                N++;
                        while (drillSquareSide * drillSquareSide < N) drillSquareSide++;
                        if (drillSquareSide * drillSquareSide > N) drillSquareSide--;
                        f.LogIf(da, "Drill square: side %d\n", drillSquareSide);
                    }
                    MoveComponent(sub, Geometry.VecMinus(drillSquareAt, sub.Bounds.Corner0));
                    drillSquareAt = Geometry.VecPlus(drillSquareAt, Geometry.Vec(0, 1, 0));
                    if (drillSquareAt.Y - drillSquareO.Y == drillSquareSide)
                        drillSquareAt = Geometry.VecPlus(drillSquareAt, Geometry.Vec(1, -drillSquareSide, 0));
                }
                else if (ComponentIsAdjoining(sub))
                {
                    // Use the optimised inset strategy to place this component
                    f.LogIf(da, "Component %d (size %d): optimised inset strategy\n",
                        sub.AllocationId, sub.Bounds.Population);
                    FindLinkToPlacedComponents(sub, out var outer, out var inner);
                    var bestOffset = Geometry.Vec(xMax, box.Corner0.Y - sub.Bounds.Corner0.Y,
                        BenchmarkLevel(session) - sub.Bounds.Corner0.Z);
                    if (outer is not null && inner is not null)
                    {
                        var minS = FusionPoint;
                        for (var dx = -MaxOffset; dx <= MaxOffset; dx++)
                            for (var dy = -MaxOffset; dy <= MaxOffset; dy++)
                                for (var dz = -MaxOffset; dz <= MaxOffset; dz++)
                                {
                                    if (dx == 0 && dy == 0 && dz == 0) continue;
                                    var Offset = Geometry.VecPlus(
                                        Geometry.VecMinus(outer.Fimd.Position, inner.Fimd.Position),
                                        Geometry.Vec(dx, dy, dz));
                                    // Try this possible offset component position
                                    MoveComponent(sub, Offset);
                                    var s = FindComponentPlacementHeat(sub);
                                    if (s < minS)
                                    {
                                        minS = s; bestOffset = Offset;
                                    }
                                    MoveComponent(sub, Geometry.VecNegate(Offset));
                                }
                    }
                    MoveComponent(sub, bestOffset);
                }
                else
                {
                    // Use the side-by-side strategy to place this component
                    f.LogIf(da, "Component %d (size %d): side by side strategy\n",
                        sub.AllocationId, sub.Bounds.Population);
                    MoveComponent(sub,
                        Geometry.Vec(xMax, box.Corner0.Y - sub.Bounds.Corner0.Y,
                            BenchmarkLevel(session) - sub.Bounds.Corner0.Z));
                }
            }
            Geometry.MergeCuboid(ref box, sub.Bounds);
            previousMc = sub;
            sub.Positioned = true;
        }

        for (var i = 0; i < ncom; i++)
        {
            var sub = sorted[i];
            if (sub.Positioned == false)
            {
                PositionThisComponent(sub);
                for (var j = ncom - 1; j >= 0; j--)
                {
                    sub = sorted[j];
                    if (sub.Positioned == false && NoLinksToPlacedComponents(sub) == 1)
                        PositionThisComponent(sub);
                }
            }
        }
    }

    /// <summary>
    /// Descending size order, but in order of creation within each size; singletons
    /// are sorted by the order of creation of their regions and rooms.
    /// </summary>
    public static int CompareComponents(ConnectedSubmap mc1, ConnectedSubmap mc2)
    {
        var d = mc2.Bounds.Population - mc1.Bounds.Population;
        if (d != 0) return d;
        if (mc1.Bounds.Population == 1)
        {
            var R1 = mc1.FirstRoomInSubmap;
            var R2 = mc2.FirstRoomInSubmap;
            if (R1 is not null && R2 is not null)
            {
                /* which should always happen, but just in case of an error */
                var reg1 = FauxInstances.RegionOf(R1);
                var reg2 = FauxInstances.RegionOf(R2);
                if (reg1 is not null && reg2 is null) return -1;
                if (reg1 is null && reg2 is not null) return 1;
                if (reg1 is not null)
                {
                    d = reg1.AllocationId - reg2!.AllocationId;
                    if (d != 0) return d;
                }
                d = R1.AllocationId - R2.AllocationId;
                if (d != 0) return d;
            }
        }
        return mc1.AllocationId - mc2.AllocationId;
    }

    public static bool ComponentIsAdjoining(ConnectedSubmap sub) => NoLinksToPlacedComponents(sub) > 0;

    public static bool ComponentIsIsolated(ConnectedSubmap sub) => NoLinksToOtherComponents(sub) == 0;

    public static int FindComponentPlacementHeat(ConnectedSubmap sub)
    {
        foreach (var other in LiveSubmaps(sub.ForSession))
            if (other.Positioned)
            {
                foreach (var R in sub.Rooms())
                    if (OccupiedInSubmap(other, R.Fimd.Position) != 0)
                        return FusionPoint;
            }
        var heat = FindCrossComponentHeat(sub);
        if (heat >= FusionPoint) heat = FusionPoint - 1;
        return heat;
    }

    public static int FindCrossComponentHeat(ConnectedSubmap sub)
    {
        CrossComponentLinks(sub, out _, out _, out var heat, true, wantHeat: true);
        return heat;
    }

    public static void FindLinkToPlacedComponents(ConnectedSubmap sub, out FauxInstance? outer, out FauxInstance? inner) =>
        CrossComponentLinks(sub, out outer, out inner, out _, true, wantHeat: false);

    public static int NoLinksToPlacedComponents(ConnectedSubmap sub) =>
        CrossComponentLinks(sub, out _, out _, out _, true, wantHeat: false);

    public static int NoLinksToOtherComponents(ConnectedSubmap sub) =>
        CrossComponentLinks(sub, out _, out _, out _, false, wantHeat: false);

    /// <summary>
    /// Counts the non-lattice connections (IN and OUT) to other components, or to placed
    /// ones only if <paramref name="posnd"/>; scores how bad they are, and records the
    /// last found.
    /// </summary>
    public static int CrossComponentLinks(ConnectedSubmap sub, out FauxInstance? outer,
        out FauxInstance? inner, out int heat, bool posnd, bool wantHeat)
    {
        var session = sub.ForSession;
        var fauxSet = Indexing.GetSetOfInstances(sub.ForSession);
        var noLinks = 0;
        outer = null; inner = null;
        heat = 0;
        foreach (var R in sub.Rooms())
        {
            for (var d = 10; d < 12; d++)
            {
                var R2 = ReadSmapCross(R, d, session);
                if (R2 is not null && R2.Fimd.Submap != sub)
                {
                    if (posnd == false || R2.Fimd.Submap!.Positioned)
                    {
                        noLinks++;
                        inner = R; outer = R2;
                        if (wantHeat) heat = HeatSum(heat, FindCrossLinkHeat(R, R2, d));
                    }
                }
            }
            foreach (var S in fauxSet.Rooms)
            {
                if (S.Fimd.Submap == sub) continue;
                if (posnd && S.Fimd.Submap!.Positioned == false) continue;
                for (var d = 10; d < 12; d++)
                {
                    var R2 = ReadSmapCross(S, d, session);
                    if (R2 is not null && R2.Fimd.Submap == sub)
                    {
                        noLinks++;
                        outer = S; inner = R2;
                        if (wantHeat) heat = HeatSum(heat, FindCrossLinkHeat(S, R2, d));
                    }
                }
            }
        }
        if (noLinks == 0)
        {
            // Look for van der Waals forces
            if (sub.Bounds.Population == 1)
            {
                var R = sub.FirstRoomInSubmap;
                if (R is not null)
                {
                    /* which should always happen, but just in case of an error */
                    var reg = FauxInstances.RegionOf(R);
                    if (reg is not null)
                    {
                        FauxInstance? closestS = null;
                        var closest = 0;
                        foreach (var S in fauxSet.Rooms)
                            if (S != R && FauxInstances.RegionOf(S) == reg)
                                if (posnd == false || S.Fimd.Submap!.Positioned)
                                {
                                    var diff = 2 * (R.AllocationId - S.AllocationId);
                                    if (diff < 0) diff = 1 - diff;
                                    if (closestS is null || diff < closest)
                                    {
                                        closest = diff; closestS = S;
                                    }
                                }
                        if (closestS is not null)
                        {
                            session.F.LogIf(session.Module.SpatialMapDA, "vdW force between %S and %S\n",
                                FauxInstances.GetName(R), FauxInstances.GetName(closestS));
                            noLinks++;
                            outer = closestS; inner = R;
                            if (wantHeat) heat = HeatSum(heat, FindCrossLinkHeat(closestS, R, 3));
                        }
                    }
                }
            }
        }
        return noLinks;
    }

    public static int FindCrossLinkHeat(FauxInstance? R, FauxInstance? S, int dir)
    {
        if (R is null || S is null) InternalErrorException.Raise("bad room distance", "inter/index-module/Chapter 4/Spatial Map.w", 2699);
        return ComponentMetric(R!.Fimd.Position, S!.Fimd.Position, dir);
    }

    public static int ComponentMetric(Vector P1, Vector P2, int dir)
    {
        var D = Geometry.VecMinus(P1, P2);
        var b = 0;
        if (dir == 10 || dir == 11)
        {
            /* IN and OUT respectively */
            if (D.X > 0) b++;
            if (D.X < 0) b--;
            if (D.Y > 0) b--;
            if (D.Y < 0) b++;
            if (dir == 11) b = -b;
            b += 2;
        }
        if (dir == 3)
        {
            /* SOUTH, the notional direction for van der Waals forces */
            if (D.Y > 0) b++;
            if (D.Y < 0) b--;
            b += 2;
        }
        return 2 * b + D.X * D.X + D.Y * D.Y + 100 * D.Z * D.Z;
    }

    /// <summary>(5) Makes the universe the minimal cuboid containing each room.</summary>
    private static void FindUniversalBoundingCuboid(FauxInstanceSet fauxSet, IndexSession session)
    {
        session.Calc.Universe = Geometry.EmptyCuboid();
        foreach (var R in fauxSet.Rooms)
            Geometry.AdjustCuboid(ref session.Calc.Universe, R.Fimd.Position);
    }

    /// <summary>(6) Removes blank lateral planes, guarding against an infinite loop.</summary>
    private static void RemoveBlankLateralPlanes(FauxInstanceSet fauxSet, IndexSession session)
    {
        var safetyCount = session.F.Memory.NumberCreated<FauxInstance>();
        while (safetyCount-- >= 0)
        {
            int blankZ = 0; var blankPlaneFound = false;
            for (var z = session.Calc.Universe.Corner1.Z - 1;
                z >= session.Calc.Universe.Corner0.Z + 1; z--)
            {
                var occupied = false;
                foreach (var R in fauxSet.Rooms)
                    if (R.Fimd.Position.Z == z) occupied = true;
                if (occupied == false)
                {
                    blankZ = z;
                    blankPlaneFound = true;
                }
            }
            if (blankPlaneFound == false) break;
            foreach (var R in fauxSet.Rooms)
                if (R.Fimd.Position.Z > blankZ)
                    TranslateRoom(R, Geometry.DVector);
        }
    }

    // ------------------------------------------------------------------------
    // Room connections, for the World index

    public static void IndexRoomConnections(TextStream? OUT, FauxInstance R, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var RW = FauxInstances.GetName(R); /* name of the origin room */
        var fauxSet = Indexing.GetSetOfInstances(session);
        foreach (var dir in fauxSet.Directions)
        {
            var i = dir.DirectionIndex;
            var opp = FauxInstances.OppositeDirectionOf(dir);
            var od = opp is not null ? opp.DirectionIndex : -1;
            var S = RoomExit(R, i, out var D);
            if (S is not null || D is not null)
            {
                html.OpenIndentedP(OUT, 1, "tight");
                var icon = "e_arrow";
                if (S is not null && D is not null) icon = "e_arrow_door";
                else if (D is not null) icon = "e_arrow_door_blocked";
                html.TagWith(OUT, "img", "border=0 src=inform:/map_icons/%s.png", icon);
                f.WriteTo(OUT, "&nbsp;");
                FauxInstances.WriteName(OUT, dir, session);
                f.WriteTo(OUT, " to ");
                if (S is not null)
                {
                    FauxInstances.WriteName(OUT, S, session);
                    if (D is not null)
                    {
                        f.WriteTo(OUT, " via ");
                        FauxInstances.WriteName(OUT, D, session);
                    }
                }
                else
                {
                    FauxInstances.WriteName(OUT, D, session);
                    f.WriteTo(OUT, " (a door)");
                }
                if (S is not null && opp is not null)
                {
                    var B = RoomExit(S, od);
                    if (B is null)
                    {
                        f.WriteTo(OUT, " (but ");
                        FauxInstances.WriteName(OUT, opp, session);
                        f.WriteTo(OUT, " from ");
                        FauxInstances.WriteName(OUT, S, session);
                        f.WriteTo(OUT, " is nowhere)");
                    }
                    else if (B != R)
                    {
                        f.WriteTo(OUT, " (but ");
                        FauxInstances.WriteName(OUT, opp, session);
                        f.WriteTo(OUT, " from ");
                        FauxInstances.WriteName(OUT, S, session);
                        f.WriteTo(OUT, " is ");
                        FauxInstances.WriteName(OUT, B, session);
                        f.WriteTo(OUT, ")");
                    }
                }
                var at = R.Fimd.ExitsSetAt[i];
                if (at > 0) IndexUtilities.Link(OUT, at, session);
                html.Close(OUT, "p");
            }
        }
        var k = 0;
        foreach (var dir in fauxSet.Directions)
        {
            var i = dir.DirectionIndex;
            if (RoomExit(R, i) is not null) continue;
            k++;
            if (k == 1)
            {
                html.OpenIndentedP(OUT, 1, "hanging");
                f.WriteTo(OUT, "<i>add:</i> ");
            }
            else
            {
                f.WriteTo(OUT, "; ");
            }
            var TEMP = Str.New();
            var DW = FauxInstances.GetName(dir); /* name of the direction */
            f.WriteTo(TEMP, "%S", DW);
            Str.PutAt(TEMP, 0, Characters.ToUpper(Str.GetAt(TEMP, 0)));
            f.WriteTo(TEMP, " from ");
            if (Str.Len(RW) > 0) f.WriteTo(TEMP, "%S", RW);
            else f.WriteTo(TEMP, "here");
            f.WriteTo(TEMP, " is .[=0x000A=]");
            session.HtmlModule.PasteButtons.PasteText(OUT, TEMP);
            f.WriteTo(OUT, "&nbsp;%S", DW);
        }
        if (k > 0) html.Close(OUT, "p");
    }

    // ------------------------------------------------------------------------
    // Unit testing

    public static void PerformMapInternalTest(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        foreach (var sub in LiveSubmaps(session))
        {
            f.WriteTo(OUT, "Map component %d: extent (%d...%d, %d...%d, %d...%d): population %d\n",
                sub.AllocationId,
                sub.Bounds.Corner0.X, sub.Bounds.Corner1.X,
                sub.Bounds.Corner0.Y, sub.Bounds.Corner1.Y,
                sub.Bounds.Corner0.Z, sub.Bounds.Corner1.Z,
                sub.Bounds.Population);
            foreach (var R in sub.Rooms())
            {
                f.WriteTo(OUT, "%3d, %3d, %3d:   ",
                    R.Fimd.Position.X,
                    R.Fimd.Position.Y,
                    R.Fimd.Position.Z);
                FauxInstances.WriteName(OUT, R, session);
                if (R == FauxInstances.Benchmark(session)) f.WriteTo(OUT, "  (benchmark)");
                f.WriteTo(OUT, "\n");
            }
            f.WriteTo(OUT, "\n");
        }
    }
}
