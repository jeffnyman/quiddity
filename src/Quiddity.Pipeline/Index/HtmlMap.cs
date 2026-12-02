// Ported from Inform 7, inter/index-module: Chapter 4/Render HTML Map.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>Renders the spatial map of rooms as HTML (upstream's <c>HTMLMap::</c>).</summary>
public static class HtmlMap
{
    // ------------------------------------------------------------------------
    // Building the grids

    private static int RoomGridPos(Vector P, IndexSession session) => Geometry.CuboidIndex(P, session.Calc.Universe);

    private static int IconGridPos(Vector P, int i1, int i2, IndexSession session) =>
        25 * RoomGridPos(P, session) + 5 * i1 + i2;

    /// <summary>An exit leads this way.</summary>
    public const int ExitMapbit = 0x00000001;
    /// <summary>Into a 1-sided door.</summary>
    public const int Door1Mapbit = 0x00000002;
    /// <summary>Into a 2-sided door.</summary>
    public const int Door2Mapbit = 0x00000004;
    public const int ConnectiveBitmap = ExitMapbit + Door1Mapbit + Door2Mapbit;
    /// <summary>Into the room adjacent in space.</summary>
    public const int AdjacentMapbit = 0x00000008;
    /// <summary>Into a room in correct direction.</summary>
    public const int AlignedMapbit = 0x00000010;
    /// <summary>There's a broken exit on ...</summary>
    public const int FadingMapbit = 0x00000020;
    /// <summary>This door should meet the adjacent one.</summary>
    public const int MeetMapbit = 0x00000040;
    /// <summary>There's a door on the diagonal athwart.</summary>
    public const int CrossdoorMapbit = 0x00000080;
    /// <summary>There's a plain exit on ...</summary>
    public const int CrossdotMapbit = 0x00000100;
    public const int LongewMapbit = 0x00000200;
    public const int LongnsMapbit = 0x00000400;
    public const int LongswneMapbit = 0x00000800;
    public const int LongnwseMapbit = 0x00001000;
    public const int OccupiedMapbit = 0x10000000;
    public const int LongsBitmap = LongewMapbit + LongnsMapbit + LongswneMapbit + LongnwseMapbit;

    public static void CalculateMapGrid(IndexSession session)
    {
        var m = session.Module;
        var fauxSet = Indexing.GetSetOfInstances(session);

        // Allocate the three mapping grids
        var sizeNeeded = Geometry.CuboidVolume(session.Calc.Universe);
        m.RoomGrid = new FauxInstance?[sizeNeeded];
        m.IconGrid = new int[25 * sizeNeeded];
        m.ExitGrid = new int[25 * sizeNeeded];
        for (var x = 0; x < 25 * sizeNeeded; x++)
        {
            m.IconGrid[x] = 0;
            m.ExitGrid[x] = -1;
        }

        // Populate the room grid
        foreach (var R in fauxSet.Rooms)
            m.RoomGrid[RoomGridPos(R.Fimd.Position, session)] = R;

        // Populate the icon and exit grids
        foreach (var R in fauxSet.Rooms)
        {
            for (var exit = 0; exit < FauxInstances.NoDirections(session) && exit < FauxInstances.MaxDirections; exit++)
                if (SpatialMap.DirectionIsMappable(exit, session))
                {
                    var T = SpatialMap.RoomExit(R, exit, out var D);
                    if (T is not null || D is not null)
                        FillInGridSquare(R, exit, T, D, fauxSet, session);
                }
        }

        // Apply the remaining nuance bits to the icon grid
        foreach (var R in fauxSet.Rooms)
            m.IconGrid[IconGridPos(R.Fimd.Position, 2, 2, session)] = OccupiedMapbit;

        foreach (var R in fauxSet.Rooms)
        {
            var P = R.Fimd.Position;
            CorrectPair(P, Geometry.SWVector, 0, 4, 4, 0, session);
            CorrectPair(P, Geometry.WVector, 0, 2, 4, 2, session);
            CorrectPair(P, Geometry.NWVector, 0, 0, 4, 4, session);
            CorrectPair(P, Geometry.SVector, 2, 4, 2, 0, session);
            CorrectPair(P, Geometry.NVector, 2, 0, 2, 4, session);
            CorrectPair(P, Geometry.SEVector, 4, 4, 0, 0, session);
            CorrectPair(P, Geometry.EVector, 4, 2, 0, 2, session);
            CorrectPair(P, Geometry.NEVector, 4, 0, 0, 4, session);
        }
    }

    /// <summary>Calculates the low bits of the icon bitmap for one exit of room R.</summary>
    private static void FillInGridSquare(FauxInstance R, int exit, FauxInstance? T, FauxInstance? D,
        FauxInstanceSet fauxSet, IndexSession session)
    {
        var m = session.Module;
        SpatialMap.CellPositionForDirection(exit, out var i1, out var i2, session);
        var bitmap = 0;
        if (D is not null)
        {
            if (T is not null) bitmap |= Door2Mapbit;
            else bitmap |= Door1Mapbit;
        }
        if (T is not null)
        {
            bitmap |= ExitMapbit;
            var E = SpatialMap.DirectionAsVector(exit, session);
            if (Geometry.VecEq(E, Geometry.ZeroVector) == false &&
                SpatialMap.DirectionIsLateral(exit, session))
            {
                // Set the adjacent or aligned bit if the target lies in the correct direction
                var V = Geometry.VecMinus(T.Fimd.Position, R.Fimd.Position);
                for (var lambda = 1; lambda < 10; lambda++)
                    if (Geometry.VecEq(V, Geometry.VecScale(lambda, E)))
                    {
                        if (lambda == 1) bitmap |= AdjacentMapbit;
                        else bitmap |= AlignedMapbit;
                    }
                // Set the fading bit if another room lies where the target ought to be
                var Farend = Geometry.VecPlus(R.Fimd.Position, E);
                foreach (var R2 in fauxSet.Rooms)
                    if (R2 != T && Geometry.VecEq(R2.Fimd.Position, Farend))
                        bitmap |= FadingMapbit;
            }
        }
        m.IconGrid[IconGridPos(R.Fimd.Position, i1, i2, session)] = bitmap;
        m.ExitGrid[IconGridPos(R.Fimd.Position, i1, i2, session)] = exit;
    }

    /// <summary>
    /// Fills in the nuance bits for adjacent icons representing the same exit, for the
    /// neighbour of P at offset D.
    /// </summary>
    public static void CorrectPair(Vector P, Vector D, int fromI1, int fromI2, int toI1, int toI2,
        IndexSession session)
    {
        var icon = session.Module.IconGrid;
        var Q = Geometry.VecPlus(P, D);

        if (Geometry.WithinCuboid(P, session.Calc.Universe) == false) return; /* should never happen */
        if (Geometry.WithinCuboid(Q, session.Calc.Universe) == false) return; /* neighbour outside map */

        var from = icon[IconGridPos(P, fromI1, fromI2, session)];
        var to = icon[IconGridPos(Q, toI1, toI2, session)];

        if (D.X == 0 || D.Y == 0)
        {
            // Apply nuance bits for a rank or file direction
            if (from == to && (from & AdjacentMapbit) != 0 && (from & Door2Mapbit) != 0)
            {
                icon[IconGridPos(P, fromI1, fromI2, session)] |= MeetMapbit;
                icon[IconGridPos(Q, toI1, toI2, session)] |= MeetMapbit;
            }
        }
        else
        {
            // Apply nuance bits for a diagonal direction
            var N = P;
            if (D.X < 0) N.X--;
            if (D.Y < 0) N.Y--;
            CorrectDiagonal(N, true, session);
            CorrectDiagonal(N, false, session);
        }

        if ((from & AlignedMapbit) != 0)
        {
            // Lay out a long roadway towards our destination cell
            while (true)
            {
                P = Geometry.VecPlus(P, D);
                if ((icon[IconGridPos(P, 2, 2, session)] & OccupiedMapbit) != 0) break;
                if (Geometry.VecEq(D, Geometry.EVector) || Geometry.VecEq(D, Geometry.WVector))
                {
                    icon[IconGridPos(P, 0, 2, session)] = ExitMapbit;
                    icon[IconGridPos(P, 2, 2, session)] |= LongewMapbit;
                    icon[IconGridPos(P, 4, 2, session)] = ExitMapbit;
                }
                else if (Geometry.VecEq(D, Geometry.NVector) || Geometry.VecEq(D, Geometry.SVector))
                {
                    icon[IconGridPos(P, 2, 0, session)] = ExitMapbit;
                    icon[IconGridPos(P, 2, 2, session)] |= LongnsMapbit;
                    icon[IconGridPos(P, 2, 4, session)] = ExitMapbit;
                }
                else if (Geometry.VecEq(D, Geometry.SWVector) || Geometry.VecEq(D, Geometry.NEVector))
                {
                    icon[IconGridPos(P, 0, 4, session)] = ExitMapbit;
                    icon[IconGridPos(P, 2, 2, session)] |= LongswneMapbit;
                    icon[IconGridPos(P, 4, 0, session)] = ExitMapbit;
                }
                else if (Geometry.VecEq(D, Geometry.NWVector) || Geometry.VecEq(D, Geometry.SEVector))
                {
                    icon[IconGridPos(P, 0, 0, session)] = ExitMapbit;
                    icon[IconGridPos(P, 2, 2, session)] |= LongnwseMapbit;
                    icon[IconGridPos(P, 4, 4, session)] = ExitMapbit;
                }
            }
        }
    }

    /// <summary>
    /// Sets door and mortice bits in the 2-by-2 box of cells whose bottom left cell is
    /// <paramref name="BL"/>.
    /// </summary>
    public static void CorrectDiagonal(Vector BL, bool SWtoNE, IndexSession session)
    {
        var icon = session.Module.IconGrid;
        int pos00, /* corner icon position of lower cell used by the map connection */
            pos01, /* corner icon position of lower cell not used by the map connection */
            pos10, /* corner icon position of upper cell not used by the map connection */
            pos11; /* corner icon position of upper cell used by the map connection */
        if (SWtoNE)
        {
            pos00 = IconGridPos(BL, 4, 0, session);
            pos01 = IconGridPos(Geometry.VecPlus(BL, Geometry.NVector), 4, 4, session);
            pos10 = IconGridPos(Geometry.VecPlus(BL, Geometry.EVector), 0, 0, session);
            pos11 = IconGridPos(Geometry.VecPlus(BL, Geometry.NEVector), 0, 4, session);
        }
        else
        {
            pos00 = IconGridPos(Geometry.VecPlus(BL, Geometry.EVector), 0, 0, session);
            pos01 = IconGridPos(Geometry.VecPlus(BL, Geometry.NEVector), 0, 4, session);
            pos10 = IconGridPos(BL, 4, 0, session);
            pos11 = IconGridPos(Geometry.VecPlus(BL, Geometry.NVector), 4, 4, session);
        }

        // Set the relevant bits to support a door, if there is one
        {
            int from = icon[pos00], to = icon[pos11];
            if (from == to)
            {
                if ((from & AdjacentMapbit) != 0 && (from & Door2Mapbit) != 0 && (from & MeetMapbit) == 0)
                {
                    if (icon[pos01] == 0 && icon[pos10] == 0)
                    {
                        // Make a large, athwart door from icons in all four cells
                        icon[pos00] |= MeetMapbit;
                        icon[pos11] |= MeetMapbit;
                        icon[pos01] = CrossdoorMapbit;
                        icon[pos10] = CrossdoorMapbit;
                    }
                    else
                    {
                        // Make a small door from icons in just the two used cells
                        icon[pos00] = Door2Mapbit; /* mark the door on the BL half of the exit */
                        icon[pos11] = ExitMapbit; /* with no door on the other half of the exit */
                    }
                }
            }
        }

        // Set the relevant bits to put mortice into the notches in a long diagonal
        {
            int from = icon[pos00], to = icon[pos11];
            if (from == to && (from & ConnectiveBitmap) != 0 &&
                icon[pos01] == 0 && icon[pos10] == 0)
            {
                icon[pos01] = CrossdotMapbit;
                icon[pos10] = CrossdotMapbit;
            }
        }
    }

    // ------------------------------------------------------------------------
    // Nested HTML tables

    private static void IndentForMapTable(TextStream? OUT, IndexSession session)
    {
        session.F.WriteTo(OUT, "\n");
        for (var i = 0; i < session.Module.MapTablesBegun; i++) session.F.WriteTo(OUT, "  ");
    }

    public static void BeginVariableWidthTable(TextStream? OUT, IndexSession session)
    {
        IndentForMapTable(OUT, session);
        session.Module.MapTablesBegun++;
        session.Html.BeginHtmlTable(OUT, null, false, 0, 0, 0, 0, 0);
    }

    public static void BeginMapTable(TextStream? OUT, int width, int height, IndexSession session)
    {
        IndentForMapTable(OUT, session);
        session.Module.MapTablesBegun++;
        session.Html.BeginHtmlTable(OUT, null, false, 0, 0, 0, height, width);
    }

    public static void BeginVariableWidthTableWithBackground(TextStream? OUT, string bgImage, IndexSession session)
    {
        IndentForMapTable(OUT, session);
        session.Module.MapTablesBegun++;
        var img = Str.New();
        session.F.WriteTo(img, "map_icons/%s", bgImage);
        session.Html.BeginHtmlTableBg(OUT, null, false, 0, 0, 0, 0, 0, img);
    }

    public static void EndMapTable(TextStream? OUT, IndexSession session)
    {
        session.Module.MapTablesBegun--;
        IndentForMapTable(OUT, session);
        session.Html.EndHtmlTable(OUT);
        session.F.WriteTo(OUT, "\n");
    }

    // ------------------------------------------------------------------------
    // Icon images

    public static void PlotMapIcon(TextStream? OUT, TextStream? iconName, IndexSession session) =>
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/map_icons/%S.png", iconName);

    public static void PlotMapIconWithTip(TextStream? OUT, TextStream? iconName, TextStream? toolTip,
        IndexSession session) =>
        session.Html.TagWith(OUT, "img", "border=0 src=inform:/map_icons/%S.png %S", iconName, toolTip);

    private static void PlotMapIcon(TextStream? OUT, string iconName, IndexSession session) =>
        PlotMapIcon(OUT, Str.Literal(iconName), session);

    // ------------------------------------------------------------------------
    // Room colours

    public const int NoRegionColours = 20;

    private static readonly string[] SomeMapColours =
    [
        "Pale Green", "Light Blue", "Plum",
        "Light Sea Green", "Light Slate Blue", "Navajo White",
        "Violet Red", "Light Cyan", "Light Coral", "Light Pink",
        "Medium Aquamarine", "Medium Blue", "Medium Orchid",
        "Medium Purple", "Medium Sea Green", "Medium Slate Blue",
        "Medium Spring Green", "Medium Turquoise", "Medium Violet Red",
        "Light Golden Rod Yellow",
    ];

    /// <summary>
    /// Gives the first 20 regions different colours, then repeats the cycle; rooms
    /// take the colour of their region, or light grey.
    /// </summary>
    public static void ComputeRoomColours(IndexSession session)
    {
        var fauxSet = Indexing.GetSetOfInstances(session);
        var regc = 0;
        foreach (var RG in fauxSet.Regions)
            if (RG.Fimd.Colour is null)
            {
                RG.Fimd.Colour = Str.New();
                WriteColourName(RG.Fimd.Colour, SomeMapColours[(regc++) % NoRegionColours]);
            }

        var defaultRoomCol = Str.New();
        WriteColourName(defaultRoomCol, "Light Grey");
        foreach (var R in fauxSet.Rooms)
            if (R.Fimd.Colour is null)
            {
                var reg = FauxInstances.RegionOf(R);
                if (reg is not null)
                    R.Fimd.Colour = Str.Duplicate(reg.Fimd.Colour);
                else
                    R.Fimd.Colour = Str.Duplicate(defaultRoomCol);
            }
    }

    private static void WriteColourName(TextStream S, string name)
    {
        var translated = Quiddity.Foundation.Html.TranslateColourName(name);
        if (translated is not null) Streams.WriteWideString(S, translated);
    }

    // ------------------------------------------------------------------------
    // The major map

    public static void RenderMapAsHtml(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var fauxSet = Indexing.GetSetOfInstances(session);
        CalculateMapGrid(session);
        ComputeRoomColours(session);

        if (FauxInstances.NoRooms(session) >= 2)
        {
            f.WriteTo(OUT, "\n\n");
            html.Comment(OUT, Str.Literal("WORLD WRITE MAP BEGINS"));
            html.Open(OUT, "p");
            f.WriteTo(OUT, "\n");

            // Draw an HTML map for the whole Universe of rooms
            BeginVariableWidthTable(OUT, session);
            for (var z = session.Calc.Universe.Corner1.Z; z >= session.Calc.Universe.Corner0.Z; z--)
            {
                // Draw the rubric row which labels this level of the map
                var levelRubric = Str.New();
                DeviseLevelRubric(z, levelRubric, session);
                html.Open(OUT, "tr"); html.Open(OUT, "td");
                var rounding = 0;
                if (z == session.Calc.Universe.Corner1.Z) rounding = Quiddity.Foundation.Html.RoundBoxTop;
                html.OpenColouredBox(OUT, Str.Literal("indexmorebox"), rounding);
                f.WriteTo(OUT, "<i>%S</i>", levelRubric);
                html.CloseColouredBox(OUT, Str.Literal("indexmorebox"), rounding);
                html.Close(OUT, "td"); html.Close(OUT, "tr");

                // Draw this level of the map
                int yMax = -1000000000, yMin = 1000000000; /* assuming there are fewer than 1 billion rooms */
                foreach (var R in fauxSet.Rooms)
                    if (R.Fimd.Position.Z == z)
                    {
                        if (R.Fimd.Position.Y < yMin) yMin = R.Fimd.Position.Y;
                        if (R.Fimd.Position.Y > yMax) yMax = R.Fimd.Position.Y;
                    }

                if (yMax < yMin) continue;
                f.LogIf(session.Module.SpatialMapDA, "Level %d has rooms with %d <= y <= %d\n", z, yMin, yMax);

                html.Open(OUT, "tr"); html.Open(OUT, "td");
                PlotMapLevel(OUT, session.Calc.Universe.Corner0.X,
                    session.Calc.Universe.Corner1.X, yMin, yMax, z, 1, session);
                html.Close(OUT, "td"); html.Close(OUT, "tr"); f.WriteTo(OUT, "\n");
            }

            // Draw the baseline rubric row which concludes the map
            html.Open(OUT, "tr"); html.Open(OUT, "td");
            html.OpenColouredBox(OUT, Str.Literal("indexmorebox"), Quiddity.Foundation.Html.RoundBoxBottom);
            html.CloseColouredBox(OUT, Str.Literal("indexmorebox"), Quiddity.Foundation.Html.RoundBoxBottom);
            html.Close(OUT, "td"); html.Close(OUT, "tr");
            EndMapTable(OUT, session);

            // Add a paragraph describing how non-standard directions are mapped
            var k = 0;
            foreach (var D in fauxSet.Directions)
            {
                var A = SpatialMap.MappedAsIf(D, session);
                if (A is not null)
                {
                    k++;
                    if (k == 1) { html.Open(OUT, "p"); } else f.WriteTo(OUT, "; ");
                    loc.ItalicTT(OUT, LD, Str.Literal("Index.Elements.Mp.MappingAs"),
                        FauxInstances.GetName(D), FauxInstances.GetName(A));
                }
            }
            if (k > 0) { html.Close(OUT, "p"); }

            html.Close(OUT, "p");
            html.Comment(OUT, Str.Literal("WORLD WRITE MAP ENDS"));
        }
    }

    // ------------------------------------------------------------------------
    // Level rubrics

    public static void DeviseLevelRubric(int z, TextStream? levelRubric, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        var key = Str.Literal("Index.Elements.Mp.DefaultLevel");
        var par = 0;
        switch (session.Calc.Universe.Corner1.Z - session.Calc.Universe.Corner0.Z)
        {
            case 0:
                break;
            case 1:
                if (z == session.Calc.Universe.Corner0.Z) key = Str.Literal("Index.Elements.Mp.LowerLevel");
                if (z == session.Calc.Universe.Corner1.Z) key = Str.Literal("Index.Elements.Mp.UpperLevel");
                break;
            default:
                {
                    var zOffset = z - SpatialMap.BenchmarkLevel(session);
                    switch (zOffset)
                    {
                        case 0: key = Str.Literal("Index.Elements.Mp.StartingLevel"); break;
                        case 1: key = Str.Literal("Index.Elements.Mp.FirstLevelUp"); break;
                        case -1: key = Str.Literal("Index.Elements.Mp.FirstLevelDown"); break;
                        case 2: key = Str.Literal("Index.Elements.Mp.SecondLevelUp"); break;
                        case -2: key = Str.Literal("Index.Elements.Mp.SecondLevelDown"); break;
                        case 3: key = Str.Literal("Index.Elements.Mp.ThirdLevelUp"); break;
                        case -3: key = Str.Literal("Index.Elements.Mp.ThirdLevelDown"); break;
                        default:
                            if (zOffset > 0)
                            {
                                par = zOffset; key = Str.Literal("Index.Elements.Mp.LevelUp");
                            }
                            if (zOffset < 0)
                            {
                                par = -zOffset; key = Str.Literal("Index.Elements.Mp.LevelDown");
                            }
                            break;
                    }
                    break;
                }
        }
        session.HtmlModule.Localisation.RomanI(levelRubric, LD, key, par);
    }

    // ------------------------------------------------------------------------
    // Single-room submaps

    /// <summary>
    /// The "details" portion of the World index for a room: a 1-by-1 submap of the
    /// room, and its indexing details.
    /// </summary>
    public static void RenderSingleRoomAsHtml(TextStream? OUT, FauxInstance R, IndexSession session)
    {
        var html = session.Html;
        session.F.WriteTo(OUT, "\n\n");
        html.Open(OUT, "p");
        IndexUtilities.Anchor(OUT, R.AnchorText, session);
        html.TagWith(OUT, "a", "name=wo_%d", R.AllocationId);
        html.BeginPlainHtmlTable(OUT);
        html.FirstHtmlColumn(OUT, 0);
        var P = R.Fimd.Position;
        PlotMapLevel(OUT, P.X, P.X, P.Y, P.Y, P.Z, 2, session);
        html.NextHtmlColumn(OUT, 0);
        session.F.WriteTo(OUT, "&nbsp;");
        html.NextHtmlColumn(OUT, 0);
        MapElement.Index(OUT, R, 1, false, session);
        html.EndHtmlRow(OUT);
        html.EndHtmlTable(OUT);
        html.Close(OUT, "p");
    }

    // ------------------------------------------------------------------------
    // Plotting a rectangle of the map

    public const int MapCellOuterSize = 13;
    public const int MapCellInnerSize = 27;
    public const int MapCellSize = MapCellOuterSize + MapCellInnerSize + MapCellOuterSize;
    public const int MapDislocationHeight = 19;

    /// <summary>
    /// Plots a rectangular X-Y area of the map at a fixed Z: pass 1 for the main map,
    /// pass 2 for the single-room maps lower down.
    /// </summary>
    public static void PlotMapLevel(TextStream? OUT, int x0, int x1, int y0, int y1, int z,
        int pass, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var m = session.Module;
        if (pass == 1)
            f.LogIf(m.SpatialMapDA, "Plot: [%d, %d] x [%d, %d] x {%d}\n", x0, x1, y0, y1, z);

        var withNumbering = false;
        if (pass == 1 && session.Calc.Universe.Corner1.Z != session.Calc.Universe.Corner0.Z)
            withNumbering = true;

        f.WriteTo(OUT, "\n\n");
        BeginVariableWidthTableWithBackground(OUT, "grid.png", session);
        var justDislocated = false;
        for (var y = y1; y >= y0; y--)
        {
            var c = 0;
            for (var x = x0; x <= x1; x++)
                if (m.RoomGrid[RoomGridPos(Geometry.Vec(x, y, z), session)] is not null)
                    c++;
            if (c == 0)
            {
                if (justDislocated == false)
                {
                    justDislocated = true;
                    RenderDislocationRow(OUT, x0, x1, withNumbering, session);
                }
                continue;
            }
            justDislocated = false;

            // Render the top stripe of the map row
            html.Open(OUT, "tr");
            if (withNumbering) RenderBlankStripe(OUT, session);
            for (var x = x0; x <= x1; x++) RenderTopStripe(OUT, Geometry.Vec(x, y, z), pass, session);
            if (withNumbering) RenderBlankStripe(OUT, session);
            html.Close(OUT, "tr");

            // Render the middle stripe of the map row
            html.Open(OUT, "tr");
            if (withNumbering) RenderNumberingStripe(OUT, y, session);
            for (var x = x0; x <= x1; x++) RenderMiddleStripe(OUT, Geometry.Vec(x, y, z), pass, session);
            if (withNumbering) RenderNumberingStripe(OUT, y, session);
            html.Close(OUT, "tr");

            // Render the bottom stripe of the map row
            html.Open(OUT, "tr");
            if (withNumbering) RenderBlankStripe(OUT, session);
            for (var x = x0; x <= x1; x++) RenderBottomStripe(OUT, Geometry.Vec(x, y, z), pass, session);
            if (withNumbering) RenderBlankStripe(OUT, session);
            html.Close(OUT, "tr");
        }
        EndMapTable(OUT, session);
    }

    private static void RenderDislocationRow(TextStream? OUT, int x0, int x1, bool withNumbering,
        IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        EndMapTable(OUT, session);
        BeginVariableWidthTableWithBackground(OUT, "dislocation.png", session);
        html.Open(OUT, "tr");
        var cells = x1 - x0 + 1;
        if (withNumbering) cells += 2;
        for (var i = 0; i < cells; i++)
        {
            html.Open(OUT, "td"); f.WriteTo(OUT, "\n");
            BeginMapTable(OUT, MapCellSize, MapDislocationHeight, session);
            html.Open(OUT, "tr"); f.WriteTo(OUT, "\n");
            html.Open(OUT, "td"); f.WriteTo(OUT, "\n");
            html.Close(OUT, "td");
            html.Close(OUT, "tr"); f.WriteTo(OUT, "\n");
            EndMapTable(OUT, session);
            f.WriteTo(OUT, "\n");
            html.Close(OUT, "td");
        }
        html.Close(OUT, "tr");
        EndMapTable(OUT, session);
        BeginVariableWidthTableWithBackground(OUT, "grid.png", session);
    }

    private static void ConnectiveDot(TextStream? OUT, Vector P, int i1, int i2, string dot, string spacer,
        IndexSession session)
    {
        if ((session.Module.IconGrid[IconGridPos(P, i1, i2, session)] & ConnectiveBitmap) != 0)
            PlotMapIcon(OUT, dot, session);
        else PlotMapIcon(OUT, spacer, session);
    }

    private static void RenderTopStripe(TextStream? OUT, Vector P, int pass, IndexSession session)
    {
        var html = session.Html;
        html.Open(OUT, "td");
        BeginMapTable(OUT, MapCellSize, MapCellOuterSize, session);
        html.Open(OUT, "tr");
        html.Open(OUT, "td");
        PlotMapCell(OUT, pass, P, 0, 0, 2, session);
        ConnectiveDot(OUT, P, 0, 0, "s_dot", "ns_spacer", session);
        PlotMapCell(OUT, pass, P, 1, 0, 8, session);
        PlotMapCell(OUT, pass, P, 2, 0, 0, session);
        PlotMapCell(OUT, pass, P, 3, 0, -1, session);
        ConnectiveDot(OUT, P, 4, 0, "s_dot", "ns_spacer", session);
        PlotMapCell(OUT, pass, P, 4, 0, 1, session);
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        EndMapTable(OUT, session);
        html.Close(OUT, "td");
    }

    private static void RenderMiddleStripe(TextStream? OUT, Vector P, int pass, IndexSession session)
    {
        var html = session.Html;
        html.Open(OUT, "td");
        BeginMapTable(OUT, MapCellSize, MapCellInnerSize, session);
        html.Open(OUT, "tr");
        html.Open(OUT, "td");
        BeginVariableWidthTable(OUT, session);
        html.Open(OUT, "tr");
        html.Open(OUT, "td");
        ConnectiveDot(OUT, P, 0, 0, "e_dot", "ew_spacer", session);
        html.Tag(OUT, "br");
        PlotMapCell(OUT, pass, P, 0, 1, 11, session);
        html.Tag(OUT, "br");
        PlotMapCell(OUT, pass, P, 0, 2, 7, session);
        html.Tag(OUT, "br");
        PlotMapCell(OUT, pass, P, 0, 3, -1, session);
        html.Tag(OUT, "br");
        ConnectiveDot(OUT, P, 0, 4, "e_dot", "ew_spacer", session);
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        EndMapTable(OUT, session);
        html.Close(OUT, "td");

        // Render the central square for a substantive cell
        html.Open(OUT, "td");
        var bits = session.Module.IconGrid[IconGridPos(P, 2, 2, session)] & LongsBitmap;
        if (bits == 0)
        {
            IndexRoomSquare(OUT, session.Module.RoomGrid[RoomGridPos(P, session)], pass, session);
        }
        else
        {
            var iconName = Str.New();
            session.F.WriteTo(iconName, "long");
            if ((bits & LongewMapbit) != 0) session.F.WriteTo(iconName, "_ew");
            if ((bits & LongnsMapbit) != 0) session.F.WriteTo(iconName, "_ns");
            if ((bits & LongswneMapbit) != 0) session.F.WriteTo(iconName, "_swne");
            if ((bits & LongnwseMapbit) != 0) session.F.WriteTo(iconName, "_nwse");
            PlotMapIcon(OUT, iconName, session);
        }
        html.Close(OUT, "td");

        html.Open(OUT, "td");
        BeginMapTable(OUT, MapCellOuterSize, MapCellInnerSize, session);
        html.Open(OUT, "tr");
        html.Open(OUT, "td");
        ConnectiveDot(OUT, P, 4, 0, "w_dot", "ew_spacer", session);
        html.Tag(OUT, "br");
        PlotMapCell(OUT, pass, P, 4, 1, -1, session);
        html.Tag(OUT, "br");
        PlotMapCell(OUT, pass, P, 4, 2, 6, session);
        html.Tag(OUT, "br");
        PlotMapCell(OUT, pass, P, 4, 3, 10, session);
        html.Tag(OUT, "br");
        ConnectiveDot(OUT, P, 4, 4, "w_dot", "ew_spacer", session);
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        EndMapTable(OUT, session);
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        EndMapTable(OUT, session);
        html.Close(OUT, "td");
    }

    private static void RenderBottomStripe(TextStream? OUT, Vector P, int pass, IndexSession session)
    {
        var html = session.Html;
        html.Open(OUT, "td");
        BeginMapTable(OUT, MapCellSize, MapCellOuterSize, session);
        html.Open(OUT, "tr");
        html.Open(OUT, "td");
        PlotMapCell(OUT, pass, P, 0, 4, 5, session);
        ConnectiveDot(OUT, P, 0, 4, "n_dot", "ns_spacer", session);
        PlotMapCell(OUT, pass, P, 1, 4, -1, session);
        PlotMapCell(OUT, pass, P, 2, 4, 3, session);
        PlotMapCell(OUT, pass, P, 3, 4, 9, session);
        ConnectiveDot(OUT, P, 4, 4, "n_dot", "ns_spacer", session);
        PlotMapCell(OUT, pass, P, 4, 4, 4, session);
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        EndMapTable(OUT, session);
        html.Close(OUT, "td");
    }

    private static void RenderBlankStripe(TextStream? OUT, IndexSession session)
    {
        var html = session.Html;
        html.Open(OUT, "td");
        BeginMapTable(OUT, MapCellSize, MapCellOuterSize, session);
        html.Open(OUT, "tr");
        html.Open(OUT, "td");
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        EndMapTable(OUT, session);
        html.Close(OUT, "td");
    }

    /// <summary>
    /// A row number, with respect to the entire universe rather than the rectangle
    /// being rendered.
    /// </summary>
    private static void RenderNumberingStripe(TextStream? OUT, int y, IndexSession session)
    {
        var html = session.Html;
        html.Open(OUT, "td");
        BeginMapTable(OUT, MapCellSize, MapCellInnerSize, session);
        html.Open(OUT, "tr");
        html.Open(OUT, "td");
        html.Open(OUT, "center");
        html.Open(OUT, "i");
        html.BeginSpan(OUT, Str.Literal("indexmaplevelnumbers"));
        session.F.WriteTo(OUT, "%d", y - session.Calc.Universe.Corner0.Y + 1);
        html.EndSpan(OUT);
        html.Close(OUT, "i");
        html.Close(OUT, "center");
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        EndMapTable(OUT, session);
        html.Close(OUT, "td");
    }

    // ------------------------------------------------------------------------
    // Plotting the eight exterior icons

    public static void PlotMapCell(TextStream? OUT, int pass, Vector P, int i1, int i2, int fauxExit,
        IndexSession session)
    {
        var f = session.F;
        var m = session.Module;
        var LD = Indexing.GetLocalisation(session);
        var loc = session.HtmlModule.Localisation;
        var fauxSet = Indexing.GetSetOfInstances(session);
        var bitmap = m.IconGrid[IconGridPos(P, i1, i2, session)];
        if (pass == 2) bitmap &= ConnectiveBitmap;
        if (bitmap == 0)
        {
            // This map cell is empty
            if (i1 == 1 || i1 == 3) PlotMapIcon(OUT, "blank_ns", session);
            else
            {
                if (i2 == 1 || i2 == 3) PlotMapIcon(OUT, "blank_ew", session);
                else PlotMapIcon(OUT, "blank_square", session);
            }
            return;
        }

        // There's something in this map cell
        var exit = m.ExitGrid[IconGridPos(P, i1, i2, session)];
        var iconName = Str.New();
        var toolTip = Str.New();

        // Compose the icon name for this exit
        var clue = SpatialMap.FindIconLabel(exit, session);
        clue ??= SpatialMap.FindIconLabel(fauxExit, session);
        clue ??= ""; /* should never happen */
        var addendum = "";
        if ((bitmap & Door2Mapbit) != 0)
        {
            addendum = "_door";
            if ((bitmap & MeetMapbit) != 0) addendum = "_door_meet";
        }
        if ((bitmap & Door1Mapbit) != 0) addendum = "_door_blocked";
        if ((bitmap & CrossdoorMapbit) != 0) addendum = "_corner_door";
        if ((bitmap & CrossdotMapbit) != 0) addendum = "_dot";
        if (addendum.Length == 0 && (bitmap & FadingMapbit) != 0) addendum = "_fading";
        f.WriteTo(iconName, "%s_arrow%s", clue, addendum);

        // Compose a tool tip for this exit icon
        var I3 = SpatialMap.RoomExit(m.RoomGrid[RoomGridPos(P, session)], exit, out var D);
        if (I3 is not null || D is not null)
        {
            f.WriteTo(toolTip, "title=\"");
            var directionName = Str.New();
            var doorName = Str.New();
            var destinationName = Str.New();
            foreach (var I in fauxSet.Instances)
                if (I.DirectionIndex == exit)
                {
                    FauxInstances.WriteName(directionName, I, session);
                    break;
                }
            if (D is not null) FauxInstances.WriteName(doorName, D, session);
            if (I3 is not null) FauxInstances.WriteName(destinationName, I3, session);

            if (D is not null)
            {
                if (I3 is not null) loc.WriteTTT(toolTip, LD, Str.Literal("Index.Elements.Mp.ExitThroughTooltip"),
                    directionName, doorName, destinationName);
                else loc.RomanTT(toolTip, LD, Str.Literal("Index.Elements.Mp.ExitBlockedTooltip"),
                    directionName, doorName);
            }
            else
            {
                if (I3 is not null) loc.RomanTT(toolTip, LD, Str.Literal("Index.Elements.Mp.ExitTooltip"),
                    directionName, destinationName);
            }
            f.WriteTo(toolTip, "\"");
        }

        if (Str.Len(toolTip) > 0) PlotMapIconWithTip(OUT, iconName, toolTip, session);
        else PlotMapIcon(OUT, iconName, session);
    }

    // ------------------------------------------------------------------------
    // Plotting the single central square

    public const int RoomBorderSize = 1;
    public const int BRoomBorderSize = 2;

    public static void IndexRoomSquare(TextStream? OUT, FauxInstance? I, int pass, IndexSession session)
    {
        if (I is null) return;
        var f = session.F;
        var html = session.Html;
        var b = RoomBorderSize;
        if (I == FauxInstances.Benchmark(session) && pass == 1) b = BRoomBorderSize;
        html.OpenWith(OUT, "table",
            "border=\"%d\" cellpadding=\"0\" cellspacing=\"0\" " +
            "class=\"indexmaproom\" width=\"%d\" height=\"%d\" title=\"%S\"",
            b, MapCellInnerSize, MapCellInnerSize, FauxInstances.GetName(I));
        html.Open(OUT, "tr");
        html.OpenWith(OUT, "td", "valign=\"middle\" align=\"center\" bgcolor=\"#%S\"", I.Fimd.Colour);
        EnterTextColour(OUT, I, session);

        // Write the text of the abbreviated name of the room
        if (pass == 1)
        {
            html.OpenWith(OUT, "a", "href=#wo_%d style=\"text-decoration: none\"", I.AllocationId);
            EnterTextColour(OUT, I, session);
        }
        if (pass == 1 && I == FauxInstances.Benchmark(session)) html.Open(OUT, "b");
        var abbrev = Str.New();
        f.WriteTo(abbrev, "%S", I.Abbrev);
        for (var i = 0; i < Str.Len(abbrev); i++)
            html.Put(OUT, Str.GetAt(abbrev, i));
        if (pass == 1 && I == FauxInstances.Benchmark(session)) html.Close(OUT, "b");
        if (pass == 1) { ExitTextColour(OUT, I, session); html.Close(OUT, "a"); }

        ExitTextColour(OUT, I, session);
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        html.Close(OUT, "table");
        f.WriteTo(OUT, "\n");
    }

    private static void EnterTextColour(TextStream? OUT, FauxInstance I, IndexSession session)
    {
        if (Str.Len(I.Fimd.TextColour) > 0) session.Html.BeginColour(OUT, I.Fimd.TextColour);
        else session.Html.BeginSpan(OUT, Str.Literal("indexblack"));
    }

    private static void ExitTextColour(TextStream? OUT, FauxInstance I, IndexSession session)
    {
        if (Str.Len(I.Fimd.TextColour) > 0) session.Html.EndColour(OUT);
        else session.Html.EndSpan(OUT);
    }

    // ------------------------------------------------------------------------
    // The colour chip

    /// <summary>The chip shown on the "details" box for a room in the World Index.</summary>
    public static void ColourChip(TextStream? OUT, FauxInstance I, FauxInstance Reg, int at, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        html.OpenWith(OUT, "table",
            "border=\"%d\" cellpadding=\"0\" cellspacing=\"0\" " +
            "bordercolor=\"indexmaproom\" height=\"%d\"",
            RoomBorderSize, MapCellInnerSize);
        html.Open(OUT, "tr");
        html.OpenWith(OUT, "td", "valign=\"middle\" align=\"center\" bgcolor=\"#%S\"", Reg.Fimd.Colour);
        f.WriteTo(OUT, "&nbsp;");
        FauxInstances.WriteName(OUT, Reg, session); f.WriteTo(OUT, " region");
        if (at > 0) IndexUtilities.Link(OUT, at, session);
        f.WriteTo(OUT, "&nbsp;");
        html.Close(OUT, "td");
        html.Close(OUT, "tr");
        html.Close(OUT, "table");
        f.WriteTo(OUT, "\n");
    }

    // ------------------------------------------------------------------------
    // The regions key

    /// <summary>Which rooms belong to which regions; nothing if no rooms are in regions.</summary>
    public static void AddRegionKey(TextStream? OUT, IndexSession session)
    {
        var fauxSet = Indexing.GetSetOfInstances(session);
        var count = 0;
        foreach (var reg in fauxSet.Regions)
            count += AddKeyFor(OUT, reg, session);
        if (count > 0) count += AddKeyFor(OUT, null, session);
        if (count > 0) session.Html.Tag(OUT, "hr");
    }

    public static int AddKeyFor(TextStream? OUT, FauxInstance? reg, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var fauxSet = Indexing.GetSetOfInstances(session);
        var count = 0;
        foreach (var R in fauxSet.Rooms)
        {
            if (FauxInstances.RegionOf(R) == reg)
            {
                if (count++ == 0)
                {
                    // Start the region key table for this region
                    html.Open(OUT, "p");
                    html.BeginPlainHtmlTable(OUT);
                    html.Open(OUT, "tr"); f.WriteTo(OUT, "\n");
                    html.OpenWith(OUT, "td", "width=\"40\" valign=\"middle\" align=\"left\"");
                    IndexRoomSquare(OUT, R, 1, session);
                    html.Close(OUT, "td"); f.WriteTo(OUT, "\n");
                    html.OpenWith(OUT, "td", "valign=\"middle\" align=\"left\"");
                    f.WriteTo(OUT, "<b>");
                    if (reg is not null) f.WriteTo(OUT, "%S", FauxInstances.GetName(reg));
                    else f.WriteTo(OUT, "<i>Not in any region</i>");
                    f.WriteTo(OUT, "</b>: ");
                }
                else
                {
                    f.WriteTo(OUT, ", ");
                }
                f.WriteTo(OUT, "%S", FauxInstances.GetName(R));
            }
        }
        if (count > 0)
        {
            // End the region key table for this region
            html.EndHtmlRow(OUT);
            html.EndHtmlTable(OUT);
            html.Close(OUT, "p");
        }
        return count;
    }
}
