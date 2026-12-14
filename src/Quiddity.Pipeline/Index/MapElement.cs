// Ported from Inform 7, inter/index-module: Chapter 3/Map Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>
/// The Map element (Mp) of the index, and its test form (MT), which cue up the
/// spatial map and then give details of each room and object (upstream's
/// <c>MapElement::</c>).
/// </summary>
public static class MapElement
{
    public static void Render(TextStream? OUT, IndexSession session, bool testOnly)
    {
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var suppressPanelChanges = false;
        var LD = Indexing.GetLocalisation(session);
        var fauxSet = Indexing.GetSetOfInstances(session);
        SpatialMap.EstablishSpatialCoordinates(session);
        if (testOnly)
        {
            SpatialMap.PerformMapInternalTest(OUT, session);
            return;
        }
        HtmlMap.RenderMapAsHtml(OUT, session);
        HtmlMap.AddRegionKey(OUT, session);
        IndexBackdropFurther(OUT, null, 0, false, 1, session);

        IndexUtilities.Anchor(OUT, Str.Literal("MDETAILS"), session);
        var unruly = false;

        void StartNewDetailsPanel()
        {
            if (unruly && suppressPanelChanges == false) html.Tag(OUT, "hr");
            unruly = true;
        }

        // Mark parts, directions and kinds as ineligible for listing in the World index
        foreach (var I in fauxSet.Instances)
            if (NoDetailIndex(I) || FauxInstances.IsADirection(I))
                FauxInstances.IncrementIndexingCount(I);

        // Give room details within each region in turn in the World index
        foreach (var reg in fauxSet.Instances)
            if (FauxInstances.IsARegion(reg))
            {
                var subheaded = false;
                FauxInstances.IncrementIndexingCount(reg);
                foreach (var rm in fauxSet.Rooms)
                    if (FauxInstances.RegionOf(rm) == reg)
                    {
                        if (subheaded == false)
                        {
                            StartNewDetailsPanel();
                            // Index the name and super-region of the region
                            var within = FauxInstances.RegionOf(reg);
                            if (within is not null)
                                loc.BoldTT(OUT, LD, Str.Literal("Index.Elements.Mp.RegionInRegion"),
                                    FauxInstances.GetName(reg), FauxInstances.GetName(within));
                            else
                                loc.BoldT(OUT, LD, Str.Literal("Index.Elements.Mp.Region"),
                                    FauxInstances.GetName(reg));
                            IndexBackdropFurther(OUT, reg, 0, false, 2, session);
                            html.Open(OUT, "p");
                            subheaded = true;
                        }
                        HtmlMap.RenderSingleRoomAsHtml(OUT, rm, session);
                        FauxInstances.IncrementIndexingCount(rm);
                    }
            }

        // Give room details for rooms outside any region in the World index
        foreach (var I in fauxSet.Rooms)
            if (FauxInstances.IndexedYet(I) == false)
            {
                StartNewDetailsPanel();
                HtmlMap.RenderSingleRoomAsHtml(OUT, I, session);
            }

        // Give details of everything still unmentioned in the World index
        var outOfPlayCount = 0;
        foreach (var I in fauxSet.Instances)
            if (FauxInstances.IndexedYet(I) == false &&
                FauxInstances.ProgenitorOf(I) is null)
            {
                StartNewDetailsPanel();
                if (++outOfPlayCount == 1)
                {
                    suppressPanelChanges = true;
                    loc.Bold(OUT, LD, Str.Literal("Index.Elements.Mp.NowhereHeading"));
                    html.Tag(OUT, "br");
                }
                Index(OUT, I, 2, false, session);
            }
        suppressPanelChanges = false;
    }

    // ------------------------------------------------------------------------
    // Indexing individual objects

    public static void Index(TextStream? OUT, FauxInstance? I, int depth, bool details, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        if (depth == ChartElement.MaxObjectIndexDepth) InternalErrorException.Raise("MAX_OBJECT_INDEX_DEPTH exceeded", "inter/index-module/Chapter 3/Map Element.w", 108);
        if (I is not null)
        {
            if (depth > session.F.Memory.NumberCreated<FauxInstance>() + 1) return; /* to recover from errors */
            FauxInstances.IncrementIndexingCount(I);
            if (FauxInstances.IsARoom(I)) IndexUtilities.SetRoomBeingIndexed(I, session);
        }

        // Begin the object citation line
        if (details)
        {
            html.OpenIndentedP(OUT, depth, "halftight");
            if (I != IndexUtilities.RoomBeingIndexed(session))
                IndexUtilities.Anchor(OUT, I!.AnchorText, session);
        }
        else
        {
            if (session.Module.IfModulePresent && I is not null) IndexSpatialRelationship(OUT, I, session);
        }
        var xtra = -1;
        if (I is not null) xtra = IndexUtilities.ExtraId(session);
        if (xtra >= 0) IndexUtilities.ExtraLink(OUT, xtra, session);

        // Index the name part of the object citation
        var name = Str.New();
        FauxInstances.WriteName(name, I, session);
        if (Str.Len(name) == 0 && I is not null) FauxInstances.WriteKind(name, I, session);
        if (Str.Len(name) == 0)
        {
            f.WriteTo(OUT, "nameless");
        }
        else
        {
            var embolden = details;
            if (FauxInstances.IsARoom(I)) embolden = true;
            if (embolden) f.WriteTo(OUT, "<b>");
            f.WriteTo(OUT, "%S", name);
            if (embolden) f.WriteTo(OUT, "</b>");
            if (details && I is not null)
            {
                // Elaborate the name of the object being indexed
                f.WriteTo(OUT, ", ");
                var whatever = Str.New();
                FauxInstances.WriteKind(whatever, I, session);
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Mp.KindOf"), whatever);
            }
        }

        if (I is not null)
        {
            // Index the kind attribution part of the object citation
            if (AnnotateDoor(OUT, I, session) == false && AnnotatePlayer(OUT, I, session) == false)
            {
                if (FauxInstances.SpecifyKind(I))
                {
                    f.WriteTo(OUT, " - <i>");
                    FauxInstances.WriteKind(OUT, I, session);
                    f.WriteTo(OUT, "</i>");
                }
            }
        }

        // Index the link icons part of the object citation
        if (FauxInstances.CreatedAt(I) > 0)
            IndexUtilities.Link(OUT, FauxInstances.CreatedAt(I), session);

        // End the object citation line
        if (details) html.Close(OUT, "p");

        if (details)
        {
            // Add a subsidiary paragraph of details about this object
            html.OpenIndentedP(OUT, depth, "tight");
            var material = Metadata.OptionalTextual(I!.Package, Str.Literal("^brief_inferences"));
            f.WriteTo(OUT, "%S", material);
        }
        if (xtra >= 0)
        {
            IndexUtilities.ExtraDivOpen(OUT, xtra, depth + 1, Str.Literal("indexmorebox"), session);
            // Add the chain of kinds
            html.OpenIndentedP(OUT, 1, "tight");
            FauxInstances.WriteKindChain(OUT, I!, session);
            if (FauxInstances.KindSetAt(I) > 0)
                IndexUtilities.Link(OUT, FauxInstances.KindSetAt(I), session);
            f.WriteTo(OUT, " &gt; <b>");
            FauxInstances.WriteName(OUT, I, session);
            f.WriteTo(OUT, "</b>");
            html.Close(OUT, "p");
            // Add the catalogue of specific properties
            var material = Metadata.OptionalTextual(I!.Package, Str.Literal("^specific_inferences"));
            f.WriteTo(OUT, "%S", material);
            // Add details depending on the kind
            AddRoomToWorldIndex(OUT, I, session);
            AddRegionToWorldIndex(OUT, I, session);
            AddToWorldIndex(OUT, I, session);
            IndexUtilities.ExtraDivClose(OUT, Str.Literal("indexmorebox"), session);
        }

        // Recurse the index citation for the object as necessary
        if (session.Module.IfModulePresent) IndexObjectFurther(OUT, I!, depth, details, session);
    }

    public static bool AddRoomToWorldIndex(TextStream? OUT, FauxInstance? O, IndexSession session)
    {
        if (O is not null && FauxInstances.IsARoom(O))
            SpatialMap.IndexRoomConnections(OUT, O, session);
        return false;
    }

    public static bool AddRegionToWorldIndex(TextStream? OUT, FauxInstance? O, IndexSession session)
    {
        if (O is not null && FauxInstances.IsARoom(O))
        {
            var R = FauxInstances.RegionOf(O);
            if (R is not null) HtmlMap.ColourChip(OUT, O, R, FauxInstances.RegionSetAt(O), session);
        }
        return false;
    }

    public static bool AnnotatePlayer(TextStream? OUT, FauxInstance? I, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        if (I == FauxInstances.StartRoom(session))
        {
            session.F.WriteTo(OUT, " - ");
            session.HtmlModule.Localisation.Italic(OUT, LD, Str.Literal("Index.Elements.Mp.RoomWherePlayBegins"));
            session.HtmlModule.DocReferences.Link(OUT, Str.Literal("ROOMPLAYBEGINS"));
            return true;
        }
        return false;
    }

    public static bool AnnotateDoor(TextStream? OUT, FauxInstance? O, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        if (O is not null && FauxInstances.IsADoor(O))
        {
            FauxInstances.GetDoorData(O, out var A, out var B);
            var to = Str.New();
            var X = A;
            if (A == IndexUtilities.RoomBeingIndexed(session)) X = B;
            X ??= FauxInstances.OtherSideOfDoor(O);
            if (X is null) session.F.WriteTo(to, "nowhere");
            else FauxInstances.WriteName(to, X, session);
            session.F.WriteTo(OUT, " - ");
            if (A is not null && B is not null)
                session.HtmlModule.Localisation.ItalicT(OUT, LD, Str.Literal("Index.Elements.Mp.DoorTo"), to);
            else
                session.HtmlModule.Localisation.ItalicT(OUT, LD, Str.Literal("Index.Elements.Mp.OneSidedDoorTo"), to);
            return true;
        }
        return false;
    }

    public static void IndexSpatialRelationship(TextStream? OUT, FauxInstance I, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        TextStream? rel = null;
        var P = FauxInstances.ProgenitorOf(I);
        if (P is not null)
        {
            /* we omit "in" for brevity: that's understood to be the default */
            if (FauxInstances.IsASupporter(P)) rel = Str.Literal("Index.Elements.Mp.BriefOn");
            if (FauxInstances.IsAPerson(P)) rel = Str.Literal("Index.Elements.Mp.BriefCarried");
            if (FauxInstances.IsAPart(I)) rel = Str.Literal("Index.Elements.Mp.BriefPart");
            if (FauxInstances.IsWorn(I)) rel = Str.Literal("Index.Elements.Mp.BriefWorn");
        }
        if (rel is not null)
        {
            session.HtmlModule.Localisation.Italic(OUT, LD, rel);
            session.F.WriteTo(OUT, " ");
        }
    }

    /// <summary>A part is not detailed on the World index page, since it turns up under its owner.</summary>
    public static bool NoDetailIndex(FauxInstance I) => FauxInstances.IsAPart(I);

    /// <summary>Recurses through the contents and parts of an object in the World index.</summary>
    public static void IndexObjectFurther(TextStream? OUT, FauxInstance I, int depth, bool details,
        IndexSession session)
    {
        var fauxSet = Indexing.GetSetOfInstances(session);
        if (depth > session.F.Memory.NumberCreated<FauxInstance>() + 1) return; /* to recover from errors */
        if (FauxInstances.IncorpChild(I) is not null)
        {
            var I2 = FauxInstances.IncorpChild(I);
            while (I2 is not null)
            {
                Index(OUT, I2, depth + 1, details, session);
                I2 = FauxInstances.IncorpSibling(I2);
            }
        }
        if (FauxInstances.Child(I) is not null)
            Index(OUT, FauxInstances.Child(I), depth + 1, details, session);
        if (FauxInstances.IsARoom(I) && FauxInstances.IsADoor(I) == false)
        {
            foreach (var I2 in fauxSet.Instances)
            {
                if (FauxInstances.IsADoor(I2) && FauxInstances.ProgenitorOf(I2) != I)
                {
                    FauxInstances.GetDoorData(I2, out var A, out var B);
                    if (A == I) Index(OUT, I2, depth + 1, details, session);
                    if (B == I) Index(OUT, I2, depth + 1, details, session);
                }
            }
        }
        IndexPlayerFurther(OUT, I, depth, details, session);
        IndexBackdropFurther(OUT, I, depth, details, 0, session);

        if (FauxInstances.Sibling(I) is not null)
            Index(OUT, FauxInstances.Sibling(I), depth, details, session);
    }

    public static bool AddToWorldIndex(TextStream? OUT, FauxInstance? O, IndexSession session)
    {
        var f = session.F;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        if (O is not null && FauxInstances.IsAThing(O))
        {
            session.Html.OpenIndentedP(OUT, 1, "tight");
            var P = FauxInstances.ProgenitorOf(O);
            if (P is not null)
            {
                loc.Italic(OUT, LD, Str.Literal("Index.Elements.Mp.InitialLocation"));
                f.WriteTo(OUT, ": ");
                var rel = Str.Literal("Index.Elements.Mp.In");
                if (FauxInstances.IsASupporter(P)) rel = Str.Literal("Index.Elements.Mp.On");
                if (FauxInstances.IsAPerson(P)) rel = Str.Literal("Index.Elements.Mp.Carried");
                if (FauxInstances.IsAPart(O)) rel = Str.Literal("Index.Elements.Mp.Part");
                if (FauxInstances.IsWorn(O)) rel = Str.Literal("Index.Elements.Mp.Worn");
                var to = Str.New();
                FauxInstances.WriteName(to, P, session);
                loc.RomanT(OUT, LD, rel, to);
                f.WriteTo(OUT, " ");
                var at = FauxInstances.ProgenitorSetAt(O);
                if (at != 0) IndexUtilities.Link(OUT, at, session);
            }
            session.Html.Close(OUT, "p");
        }
        return false;
    }

    public static void IndexPlayerFurther(TextStream? OUT, FauxInstance I, int depth, bool details,
        IndexSession session)
    {
        var yourself = FauxInstances.Yourself(session);
        if (I == FauxInstances.StartRoom(session) && yourself is not null &&
            FauxInstances.IndexedYet(yourself) == false)
            Index(OUT, yourself, depth + 1, details, session);
    }

    public static void IndexBackdropFurther(TextStream? OUT, FauxInstance? loc, int depth, bool details,
        int how, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        var fauxSet = Indexing.GetSetOfInstances(session);
        var discoveries = 0;
        if (loc is not null)
        {
            foreach (var bd in loc.BackdropPresences)
            {
                if (++discoveries == 1) InsertForeMatter(OUT, how, LD, session);
                Index(OUT, bd, depth + 1, details, session);
            }
        }
        else
        {
            foreach (var bd in fauxSet.Backdrops)
                if (FauxInstances.IsEverywhere(bd))
                {
                    if (++discoveries == 1) InsertForeMatter(OUT, how, LD, session);
                    Index(OUT, bd, depth + 1, details, session);
                }
        }
        if (discoveries > 0)
        {
            // Insert after-matter
            switch (how)
            {
                case 1: session.Html.Close(OUT, "p"); session.Html.Tag(OUT, "hr"); session.Html.Open(OUT, "p"); break;
                case 2: break;
            }
        }
    }

    private static void InsertForeMatter(TextStream? OUT, int how, Quiddity.Html.LocalisationDictionary LD,
        IndexSession session)
    {
        switch (how)
        {
            case 1:
                session.Html.Open(OUT, "p");
                session.HtmlModule.Localisation.Bold(OUT, LD, Str.Literal("Index.Elements.Mp.EverywhereHeading"));
                session.Html.Tag(OUT, "br"); break;
            case 2: session.Html.Tag(OUT, "br"); break;
        }
    }
}
