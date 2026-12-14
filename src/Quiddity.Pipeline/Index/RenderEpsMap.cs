// Ported from Inform 7, inter/index-module: Chapter 4/Render EPS Map.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>Renders the spatial map of rooms as an EPS (Encapsulated PostScript) file (upstream's <c>RenderEPSMap::</c>).</summary>
public static class RenderEpsMap
{
    public static void RenderMapAsEps(Filename? F, TextStream? FAlt, IndexSession session)
    {
        SpatialMap.EstablishSpatialCoordinates(session);
        HtmlMap.ComputeRoomColours(session);
        PrepareEpsLevels(session);

        // Open a stream and write the EPS map to it
        var OUT = FAlt;
        if (FAlt is null)
        {
            OUT = Streams.OpenToFile(session.Module.Foundation, F!, TextEncoding.IsoLatin1);
            if (OUT is null) session.Module.Fatal("Can't open index file", "can't open index file", F!);
        }
        var fauxSet = Indexing.GetSetOfInstances(session);
        PlotTheMap(OUT, fauxSet, session);
        PlotRubrics(OUT, fauxSet, session);
        if (FAlt is null) Streams.Close(OUT);
    }

    private static void PrepareEpsLevels(IndexSession session)
    {
        var fauxSet = Indexing.GetSetOfInstances(session);

        // Create the main EPS map super-level
        var mainEml = session.F.Memory.Create<EpsMapLevel>();
        Indexing.AddEpsMapLevels(session, mainEml);
        mainEml.Width = ConfigureIndexMap.GetIntMp(Str.Literal("minimum-map-width"), null, session);
        mainEml.ActualHeight = 0;
        mainEml.TitlingPointSize = ConfigureIndexMap.GetIntMp(Str.Literal("title-size"), null, session);
        mainEml.Titling = Str.New();
        session.F.WriteTo(mainEml.Titling, "%S", ConfigureIndexMap.GetTextMp(Str.Literal("title"), null, session));
        mainEml.ContainsTitling = true;
        mainEml.ContainsRooms = false;
        ConfigureIndexMap.PrepareMapParameterScope(mainEml.MapParameters, session);

        for (var z = session.Calc.Universe.Corner1.Z; z >= session.Calc.Universe.Corner0.Z; z--)
        {
            // Create an EPS map level for this z-slice
            var eml = session.F.Memory.Create<EpsMapLevel>();
            Indexing.AddEpsMapLevels(session, eml);
            eml.ContainsRooms = true;
            eml.MapLevel = z;

            eml.YMax = -100000; eml.YMin = 100000;
            foreach (var R in fauxSet.Rooms)
                if (R.Fimd.Position.Z == z)
                {
                    if (R.Fimd.Position.Y < eml.YMin) eml.YMin = R.Fimd.Position.Y;
                    if (R.Fimd.Position.Y > eml.YMax) eml.YMax = R.Fimd.Position.Y;
                }

            Str.Clear(eml.Titling);
            HtmlMap.DeviseLevelRubric(z, eml.Titling, session);

            eml.ContainsTitling = Str.Len(eml.Titling) != 0;

            ConfigureIndexMap.PrepareMapParameterScope(eml.MapParameters, session);
            ConfigureIndexMap.PutTextMp(Str.Literal("subtitle"), eml.MapParameters, eml.Titling, session);

            foreach (var R in fauxSet.Rooms)
                if (R.Fimd.Position.Z == z)
                    FauxInstances.GetParameters(R)!.WiderScope = eml.MapParameters;
        }

        FauxInstances.DecodeHints(session, 2);
        if (session.ChangedGlobalRoomColour == false)
        {
            // Inherit EPS room colours from those used in the World Index
            foreach (var R in fauxSet.Rooms)
                ConfigureIndexMap.PutTextMp(Str.Literal("room-colour"), FauxInstances.GetParameters(R),
                    R.Fimd.Colour, session);
        }
    }

    private static int GetInt(string name, MapParameterScope? scope, IndexSession session) =>
        ConfigureIndexMap.GetIntMp(Str.Literal(name), scope, session);

    private static TextStream? GetText(string name, MapParameterScope? scope, IndexSession session) =>
        ConfigureIndexMap.GetTextMp(Str.Literal(name), scope, session);

    private static void PlotTheMap(TextStream? OUT, FauxInstanceSet fauxSet, IndexSession session)
    {
        var f = session.F;
        int border = GetInt("border-size", null, session),
            vskip = GetInt("vertical-spacing", null, session);

        // Compute the dimensions of the EPS map
        int totalChunkHeight = 0, maxChunkWidth = 0;
        foreach (var eml in session.F.Memory.LoopBackwardsOver<EpsMapLevel>())
        {
            var levelScope = eml.MapParameters;
            var mapunit = GetInt("grid-size", levelScope, session);
            var p = GetInt("title-size", levelScope, session);
            if (eml.ContainsRooms)
                p = GetInt("subtitle-size", levelScope, session);
            eml.TitlingPointSize = p;
            eml.Width = (session.Calc.Universe.Corner1.X - session.Calc.Universe.Corner0.X + 2) * mapunit;
            if (eml.AllocationId == 0) eml.ActualHeight = 0;
            else eml.ActualHeight = (eml.YMax - eml.YMin + 1) * mapunit;
            eml.EpsOrigin = totalChunkHeight + border;
            eml.Height = eml.ActualHeight + vskip;
            if (eml.ContainsRooms) eml.Height += vskip;
            if (eml.ContainsTitling) eml.Height += eml.TitlingPointSize + vskip;
            totalChunkHeight += eml.Height;
            if (maxChunkWidth < eml.Width) maxChunkWidth = eml.Width;
        }
        var blh = totalChunkHeight; /* total height of the EPS map area (not counting border) */
        var blw = maxChunkWidth; /* total width of the EPS map area (not counting border) */
        int boundingBoxWidth = blw + 2 * border, boundingBoxHeight = blh + 2 * border;

        EpsCompileHeader(OUT, boundingBoxWidth, boundingBoxHeight,
            GetText("title-font", null, session), GetInt("title-size", null, session), session);

        if (GetInt("map-outline", null, session) != 0)
        {
            // Draw a big rectangular outline around the entire EPS map
            f.WriteTo(OUT, "newpath %% Ruled outline outer box of map\n");
            EpsCompileRectangularPath(OUT, border, border, border + blw, border + blh, session);
            f.WriteTo(OUT, "stroke\n");
        }

        foreach (var eml in Indexing.GetListOfEpsMapLevels(session))
        {
            var levelScope = eml.MapParameters;
            var mapunit = GetInt("grid-size", levelScope, session);
            if (eml.ContainsRooms == false)
                if (GetInt("map-outline", null, session) != 0)
                {
                    // Draw an intermediate strut in the big rectangular outline
                    f.WriteTo(OUT, "newpath %% Ruled horizontal line\n");
                    EpsCompileHorizontalLinePath(OUT, border, blw + border, eml.EpsOrigin, session);
                    f.WriteTo(OUT, "stroke\n");
                }
            if (eml.ContainsTitling)
                DrawTitle(OUT, eml, levelScope, border, vskip, session);
            if (eml.ContainsRooms)
            {
                foreach (var R in fauxSet.Rooms)
                    if (R.Fimd.Position.Z == eml.MapLevel)
                        EstablishEpsCoordinates(R, eml, mapunit, border, vskip, session);
                foreach (var R in fauxSet.Rooms)
                    if (R.Fimd.Position.Z == eml.MapLevel)
                        DrawConnections(OUT, R, levelScope, mapunit, session);
                foreach (var R in fauxSet.Rooms)
                    if (R.Fimd.Position.Z == eml.MapLevel)
                        DrawRoomBox(OUT, R, levelScope, mapunit, session);
            }
        }
    }

    private static void DrawTitle(TextStream? OUT, EpsMapLevel eml, MapParameterScope levelScope,
        int border, int vskip, IndexSession session)
    {
        var y = eml.EpsOrigin + vskip + eml.ActualHeight;
        if (eml.ContainsRooms)
        {
            if (GetInt("monochrome", levelScope, session) != 0)
                EpsCompileSetGreyscale(OUT, 0, session);
            else
                EpsCompileSetColour(OUT, GetText("subtitle-colour", levelScope, session), session);
            PlotStreamAt(OUT, GetText("subtitle", levelScope, session), null, 128,
                GetText("subtitle-font", levelScope, session),
                border * 2, y + vskip, GetInt("subtitle-size", levelScope, session), false, false, session);
        }
        else
        {
            if (GetInt("monochrome", levelScope, session) != 0)
                EpsCompileSetGreyscale(OUT, 0, session);
            else EpsCompileSetColour(OUT, GetText("title-colour", levelScope, session), session);
            PlotStreamAt(OUT, GetText("title", null, session), null, 128,
                GetText("title-font", levelScope, session),
                border * 2, y + 2 * vskip, GetInt("title-size", levelScope, session), false, true, session);
        }
    }

    private static void EstablishEpsCoordinates(FauxInstance R, EpsMapLevel eml, int mapunit,
        int border, int vskip, IndexSession session)
    {
        var roomScope = FauxInstances.GetParameters(R);
        var bx = R.Fimd.Position.X - session.Calc.Universe.Corner0.X;
        var by = R.Fimd.Position.Y - eml.YMin;
        var offs = GetInt("room-offset", roomScope, session);
        int xpart = offs % 10000, ypart = offs / 10000;
        while (xpart > 5000) xpart -= 10000;
        while (xpart < -5000) xpart += 10000;

        bx = bx * mapunit + border + mapunit / 2;
        by = by * mapunit + eml.EpsOrigin + vskip + mapunit / 2;

        bx += xpart * mapunit / 100;
        by += ypart * mapunit / 100;

        R.Fimd.EpsX = bx;
        R.Fimd.EpsY = by;
    }

    private static void DrawConnections(TextStream? OUT, FauxInstance R, MapParameterScope levelScope,
        int mapunit, IndexSession session)
    {
        var roomScope = FauxInstances.GetParameters(R);
        EpsCompileLineWidthSetting(OUT, GetInt("route-thickness", roomScope, session), session);

        var bx = R.Fimd.EpsX;
        var by = R.Fimd.EpsY;
        var boxsize = GetInt("room-size", roomScope, session) / 2;
        var RStiffness = GetInt("route-stiffness", roomScope, session);
        for (var dir = 0; dir < FauxInstances.NoDirections(session) && dir < FauxInstances.MaxDirections; dir++)
        {
            var T = SpatialMap.RoomExit(R, dir);
            var exit = session.StoryDirToPageDir[dir];
            if (FauxInstances.IsARoom(T))
            {
                // Draw a single map connection as an EPS arrow
                var TStiffness = GetInt("route-stiffness", FauxInstances.GetParameters(T), session);
                if (GetInt("monochrome", levelScope, session) != 0)
                    EpsCompileSetGreyscale(OUT, 0, session);
                else
                    EpsCompileSetColour(OUT, GetText("route-colour", levelScope, session), session);
                if (T!.Fimd.Position.Z == R.Fimd.Position.Z &&
                    SpatialMap.RoomExit(T, SpatialMap.Opposite(dir, session)) == R)
                {
                    // Draw a two-ended arrow for a two-way horizontal connection, just once
                    if (R.AllocationId <= T.AllocationId)
                        EpsCompileBezierCurve(OUT,
                            RStiffness * mapunit, TStiffness * mapunit,
                            bx, by, exit,
                            T.Fimd.EpsX, T.Fimd.EpsY, SpatialMap.Opposite(exit, session), session);
                }
                else
                {
                    // Draw a one-way arrow for a distant or off-level connection
                    var scaled = 1;
                    var E = SpatialMap.DirectionAsVector(exit, session);
                    switch (exit)
                    {
                        case 8: E = ConfigureIndexMap.UVectorEps; scaled = 2; break;
                        case 9: E = ConfigureIndexMap.DVectorEps; scaled = 2; break;
                        case 10: E = ConfigureIndexMap.InVectorEps; scaled = 2; break;
                        case 11: E = ConfigureIndexMap.OutVectorEps; scaled = 2; break;
                    }
                    EpsCompileDashedArrow(OUT, boxsize / scaled, E, bx, by, session);
                    PlotTextAt(OUT, null, T,
                        GetInt("annotation-length", null, session),
                        GetText("annotation-font", null, session),
                        bx + E.X * boxsize * 6 / scaled / 5, by + E.Y * boxsize * 6 / scaled / 5,
                        GetInt("annotation-size", null, session),
                        true, true, session);
                }
            }
        }
        EpsCompileLineWidthUnsetting(OUT, session);
    }

    private static void DrawRoomBox(TextStream? OUT, FauxInstance R, MapParameterScope levelScope,
        int mapunit, IndexSession session)
    {
        var f = session.F;
        var roomScope = FauxInstances.GetParameters(R);
        var bx = R.Fimd.EpsX;
        var by = R.Fimd.EpsY;
        var boxsize = GetInt("room-size", roomScope, session) / 2;

        // Draw the filled box for the room
        f.WriteTo(OUT, "newpath %% Room interior\n");
        if (GetInt("monochrome", roomScope, session) != 0)
            EpsCompileSetGreyscale(OUT, 75, session);
        else EpsCompileSetColour(OUT, GetText("room-colour", roomScope, session), session);
        EpsCompileRoomBoundaryPath(OUT, bx, by, boxsize, GetText("room-shape", roomScope, session), session);
        f.WriteTo(OUT, "fill\n\n");

        // Draw the outline of the box for the room
        if (GetInt("room-outline", roomScope, session) != 0)
        {
            EpsCompileLineWidthSetting(OUT, GetInt("room-outline-thickness", roomScope, session), session);
            f.WriteTo(OUT, "newpath %% Room outline\n");
            if (GetInt("monochrome", levelScope, session) != 0)
                EpsCompileSetGreyscale(OUT, 0, session);
            else EpsCompileSetColour(OUT, GetText("room-outline-colour", roomScope, session), session);
            EpsCompileRoomBoundaryPath(OUT, bx, by, boxsize, GetText("room-shape", roomScope, session), session);
            f.WriteTo(OUT, "stroke\n");
            EpsCompileLineWidthUnsetting(OUT, session);
        }

        // Write in the name of the room
        var offs = GetInt("room-name-offset", roomScope, session);
        int xpart = offs % 10000, ypart = offs / 10000;
        while (xpart > 5000) xpart -= 10000;
        while (xpart < -5000) xpart += 10000;
        bx += xpart * mapunit / 100;
        by += ypart * mapunit / 100;

        if (GetInt("monochrome", levelScope, session) != 0)
            EpsCompileSetGreyscale(OUT, 0, session);
        else EpsCompileSetColour(OUT, GetText("room-name-colour", roomScope, session), session);
        var legend = GetText("room-name", roomScope, session);
        FauxInstance? roomToName = null;
        if (Str.Len(legend) == 0) { roomToName = R; legend = null; }
        PlotTextAt(OUT, legend, roomToName,
            GetInt("room-name-length", roomScope, session),
            GetText("room-name-font", roomScope, session),
            bx, by, GetInt("room-name-size", roomScope, session),
            true, true, session);
    }

    private static void PlotRubrics(TextStream? OUT, FauxInstanceSet fauxSet, IndexSession session)
    {
        foreach (var rh in fauxSet.Rubrics)
        {
            int bx = 0, by = 0;
            int xpart = rh.AtOffset % 10000, ypart = rh.AtOffset / 10000;
            var mapunit = GetInt("grid-size", null, session);
            while (xpart > 5000) xpart -= 10000;
            while (xpart < -5000) xpart += 10000;
            if (GetInt("monochrome", null, session) != 0)
                EpsCompileSetGreyscale(OUT, 0, session);
            else EpsCompileSetColour(OUT, rh.Colour, session);
            var O = rh.OffsetFrom;
            if (O is not null)
            {
                bx = O.Fimd.EpsX;
                by = O.Fimd.EpsY;
            }
            bx += xpart * mapunit / 100; by += ypart * mapunit / 100;
            PlotTextAt(OUT, rh.Annotation, null, 128, rh.Font, bx, by,
                rh.PointSize, true, true, session); /* centred both horizontally and vertically */
        }
    }

    // ------------------------------------------------------------------------
    // Writing text in EPS

    public const int MaxEpsTextLength = 1000;
    public const int MaxEpsAbbreviatedLength = MaxEpsTextLength;

    public static void PlotTextAt(TextStream? OUT, TextStream? textToPlot, FauxInstance? I,
        int abbrevTo, TextStream? font, int x, int y, int pointsize, bool centreH, bool centreV,
        IndexSession session)
    {
        var txt = Str.New();
        if (textToPlot is not null)
        {
            session.F.WriteTo(txt, "%S", textToPlot);
        }
        else if (I is not null)
        {
            // Try taking the name from the printed name property of the room
            if (Str.Len(I.PrintedName) > 0)
                session.F.WriteTo(txt, "%S", I.PrintedName);
            // If that fails, try taking the name from its source text name
            if (Str.Len(txt) == 0)
            {
                var N = FauxInstances.GetName(I);
                if (Str.Len(N) != 0) return;
                session.F.WriteTo(txt, "%S", N);
            }
        }
        else return;
        PlotStreamAt(OUT, txt, I, abbrevTo, font, x, y, pointsize, centreH, centreV, session);
    }

    public static void PlotStreamAt(TextStream? OUT, TextStream? textToPlot, FauxInstance? I,
        int abbrevTo, TextStream? font, int x, int y, int pointsize, bool centreH, bool centreV,
        IndexSession session)
    {
        var txt = Str.New();
        Str.Copy(txt, textToPlot);

        // Abbreviate the text to be printed by stripping dispensable letters
        if (abbrevTo > MaxEpsAbbreviatedLength) abbrevTo = MaxEpsAbbreviatedLength;
        while (Str.Len(txt) > abbrevTo)
        {
            var j = FindDispensable(txt);
            if (j < 0)
            {
                Str.Truncate(txt, abbrevTo);
                break;
            }
            Str.DeleteNthCharacter(txt, j);
        }
        EpsCompileText(OUT, txt, x, y, font, pointsize, centreH, centreV, session);
    }

    /// <summary>
    /// The position of the last lower-case vowel, or failing that of the last space, the
    /// last lower-case letter, or the last character which is not an upper-case letter;
    /// or -1 if there is none.
    /// </summary>
    private static int FindDispensable(TextStream txt)
    {
        int j;
        for (j = Str.Len(txt) - 1; j >= 0; j--)
            if (Characters.Vowel(Str.GetAt(txt, j))) return j;
        for (j = Str.Len(txt) - 1; j >= 0; j--)
            if (Str.GetAt(txt, j) == ' ') return j;
        for (j = Str.Len(txt) - 1; j >= 0; j--)
            if (Characters.IsLower(Str.GetAt(txt, j))) return j;
        for (j = Str.Len(txt) - 1; j >= 0; j--)
            if (Characters.IsUpper(Str.GetAt(txt, j)) == false) return j;
        return -1;
    }

    // ------------------------------------------------------------------------
    // EPS header

    public static void EpsCompileHeader(TextStream? OUT, int boundingBoxWidth, int boundingBoxHeight,
        TextStream? defaultFont, int defaultPointSize, IndexSession session)
    {
        var f = session.F;
        f.WriteTo(OUT, "%%!PS-Adobe EPSF-3.0\n");
        f.WriteTo(OUT, "%%%%BoundingBox: 0 0 %d %d\n", boundingBoxWidth, boundingBoxHeight);
        f.WriteTo(OUT, "%%%%IncludeFont: %S\n", defaultFont);
        f.WriteTo(OUT, "/%S findfont %d scalefont setfont\n", defaultFont, defaultPointSize);
    }

    // ------------------------------------------------------------------------
    // Circles and rectangles

    public static void EpsCompileCircularPath(TextStream? OUT, int x0, int y0, int radius, IndexSession session)
    {
        var f = session.F;
        f.WriteTo(OUT, "%d %d moveto %% rightmost point\n", x0 + radius, y0);
        f.WriteTo(OUT, "%d %d %d %d %d arc %% full circle traced anticlockwise\n",
            x0, y0, radius, 0, 360);
        f.WriteTo(OUT, "closepath\n");
    }

    public static void EpsCompileRectangularPath(TextStream? OUT, int x0, int y0, int x1, int y1,
        IndexSession session)
    {
        var f = session.F;
        f.WriteTo(OUT, "%d %d moveto %% bottom left corner\n", x0, y0);
        f.WriteTo(OUT, "%d %d lineto %% bottom side\n", x1, y0);
        f.WriteTo(OUT, "%d %d lineto %% right side\n", x1, y1);
        f.WriteTo(OUT, "%d %d lineto %% top side\n", x0, y1);
        f.WriteTo(OUT, "closepath\n");
    }

    public static void EpsCompileRoomBoundaryPath(TextStream? OUT, int bx, int by, int boxsize,
        TextStream? shape, IndexSession session)
    {
        if (Str.Cmp(shape, Str.Literal("square")) == 0)
            EpsCompileRectangularPath(OUT, bx - boxsize, by - boxsize, bx + boxsize, by + boxsize, session);
        else if (Str.Cmp(shape, Str.Literal("rectangle")) == 0)
            EpsCompileRectangularPath(OUT, bx - 2 * boxsize, by - boxsize, bx + 2 * boxsize, by + boxsize, session);
        else if (Str.Cmp(shape, Str.Literal("circle")) == 0)
            EpsCompileCircularPath(OUT, bx, by, boxsize, session);
        else
            EpsCompileRectangularPath(OUT, bx - boxsize, by - boxsize, bx + boxsize, by + boxsize, session);
    }

    // ------------------------------------------------------------------------
    // Straight lines, dashed arrows and Bezier curves

    public static void EpsCompileHorizontalLinePath(TextStream? OUT, int x0, int x1, int y, IndexSession session)
    {
        var f = session.F;
        f.WriteTo(OUT, "%d %d moveto %% LHS\n", x0, y);
        f.WriteTo(OUT, "%d %d lineto %% RHS\n", x1, y);
        f.WriteTo(OUT, "closepath\n");
    }

    public static void EpsCompileDashedArrow(TextStream? OUT, int length, Vector Dir, int x0, int y0,
        IndexSession session)
    {
        var f = session.F;
        f.WriteTo(OUT, "[2 1] 0 setdash %% dashed line for arrow\n");
        f.WriteTo(OUT, "%d %d moveto %% room centre\n", x0, y0);
        f.WriteTo(OUT, "%d %d rlineto %% arrow out\n", Dir.X * length, Dir.Y * length);
        f.WriteTo(OUT, "stroke\n");
        f.WriteTo(OUT, "[] 0 setdash %% back to normal solid lines\n");
    }

    public static void EpsCompileBezierCurve(TextStream? OUT, int stiffness0, int stiffness1,
        int x0, int y0, int exit0, int x1, int y1, int exit1, IndexSession session)
    {
        var E = SpatialMap.DirectionAsVector(exit0, session);
        int cx1 = x0 + E.X * stiffness0 / 100, cy1 = y0 + E.Y * stiffness0 / 100;
        E = SpatialMap.DirectionAsVector(exit1, session);
        int cx2 = x1 + E.X * stiffness1 / 100, cy2 = y1 + E.Y * stiffness1 / 100;
        var f = session.F;
        f.WriteTo(OUT, "%d %d moveto %% start of Bezier curve\n", x0, y0);
        f.WriteTo(OUT, "%d %d %d %d %d %d curveto %% control points 1, 2 and end\n",
            cx1, cy1, cx2, cy2, x1, y1);
        f.WriteTo(OUT, "stroke\n");
    }

    // ------------------------------------------------------------------------
    // Line thickness

    public static void EpsCompileLineWidthSetting(TextStream? OUT, int newWidth, IndexSession session)
    {
        session.F.WriteTo(OUT, "currentlinewidth %% Push old line width onto stack\n");
        session.F.WriteTo(OUT, "%d setlinewidth\n", newWidth);
    }

    public static void EpsCompileLineWidthUnsetting(TextStream? OUT, IndexSession session) =>
        session.F.WriteTo(OUT, "setlinewidth %% Pull old line width from stack\n");

    // ------------------------------------------------------------------------
    // Text

    public static void EpsCompileText(TextStream? OUT, TextStream? text, int x, int y, TextStream? font,
        int pointsize, bool centreH, bool centreV, IndexSession session)
    {
        var f = session.F;
        f.WriteTo(OUT, "/%S findfont %d scalefont setfont\n", font, pointsize);
        f.WriteTo(OUT, "newpath (%S)\n", text);
        if (centreH) f.WriteTo(OUT, "dup stringwidth add 2 div %d exch sub %% = X centre-offset\n", x);
        else f.WriteTo(OUT, "%d %% = X\n", x);
        if (centreV) f.WriteTo(OUT, "%d %d 2 div sub %% = Y centre-offset\n", y, pointsize);
        else f.WriteTo(OUT, "%d %% = Y\n", y);
        f.WriteTo(OUT, "moveto show\n");
    }

    // ------------------------------------------------------------------------
    // RGB colours

    /// <summary>Converts an HTML colour <c>RRGGBB</c> to an EPS <c>R G B setrgbcolor</c>.</summary>
    public static void EpsCompileSetColour(TextStream? OUT, TextStream? htmlcolour, IndexSession session)
    {
        if (Str.Len(htmlcolour) != 6)
        {
            session.F.WriteTo(session.F.StdErr, "Colour '%S'\n", htmlcolour);
            InternalErrorException.Raise("Improper HTML colour", "inter/index-module/Chapter 4/Render EPS Map.w", 558);
        }
        ChooseColourBeam(OUT, Str.GetAt(htmlcolour, 0), Str.GetAt(htmlcolour, 1), session);
        ChooseColourBeam(OUT, Str.GetAt(htmlcolour, 2), Str.GetAt(htmlcolour, 3), session);
        ChooseColourBeam(OUT, Str.GetAt(htmlcolour, 4), Str.GetAt(htmlcolour, 5), session);
        session.F.WriteTo(OUT, "setrgbcolor %% From HTML colour %S\n", htmlcolour);
    }

    public static void ChooseColourBeam(TextStream? OUT, uint hex1, uint hex2, IndexSession session)
    {
        var k = HexToInt(hex1) * 16 + HexToInt(hex2);
        session.F.WriteTo(OUT, "%.6g ", (double)(float)k / 255.0);
    }

    public static int HexToInt(uint hex)
    {
        switch (hex)
        {
            case '0': return 0;
            case '1': return 1;
            case '2': return 2;
            case '3': return 3;
            case '4': return 4;
            case '5': return 5;
            case '6': return 6;
            case '7': return 7;
            case '8': return 8;
            case '9': return 9;
            case 'a': case 'A': return 10;
            case 'b': case 'B': return 11;
            case 'c': case 'C': return 12;
            case 'd': case 'D': return 13;
            case 'e': case 'E': return 14;
            case 'f': case 'F': return 15;
            default: InternalErrorException.Raise("Improper character in HTML colour", "inter/index-module/Chapter 4/Render EPS Map.w", 589); break;
        }
        return 0;
    }

    /// <summary>
    /// Sets a greyscale, with only one beam. Upstream's format <c>%0.02f</c> is not an
    /// escape its formatter knows (it is read as a filename), so its output there is
    /// undefined; Quiddity writes the fraction with two decimal places, as intended.
    /// </summary>
    public static void EpsCompileSetGreyscale(TextStream? OUT, int N, IndexSession session)
    {
        var fraction = ((float)N / 100).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        session.F.WriteTo(OUT, "%s setgray %% greyscale %d/100ths of white\n", fraction, N);
    }
}
